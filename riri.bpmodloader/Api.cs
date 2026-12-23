using System.Runtime.InteropServices;
using Reloaded.Mod.Interfaces;
using riri.bpmodloader.Interfaces;
using riri.modutils.StateManagement;
using RyoTune.Reloaded;
using UE.Toolkit.Core.Types.Unreal.Common.FunctionDecl;
using UE.Toolkit.Core.Types.Unreal.Factories.Interfaces;
using UE.Toolkit.Core.Types.Unreal.UE5_4_4;

namespace riri.bpmodloader;

// ReSharper disable once ClassNeverInstantiated.Global
public class Api : ModuleBase<ModLoaderContext>, IBPModLoader
{
    private Dictionary<string, List<string>> ReloadedToBPMods = [];

    private void LinkBPModToReloadedMod(string reloadedId, string bpId)
    {
        ReloadedToBPMods.TryAdd(reloadedId, []);
        // BP IDs must be unique already
        ReloadedToBPMods[reloadedId].Add(bpId);
    }
    
    private Dictionary<string, ModActorBase> ModActors = [];

    public override void Load()
    {
        base.Load();
        Context.ModLoader!.AddOrReplaceController<IBPModLoader>(Context.Mod, this);
    }

    public override void Unload()
    {
        base.Unload();
        Context.ModLoader!.RemoveController<IBPModLoader>();
    }

    private string[] TryGetDirectories(string filePath)
        => Path.Exists(filePath) ? Directory.GetDirectories(filePath) : [];

    public override void OnModLoading(IMod mod, IModConfig modConfig)
    {
        base.OnModLoading(mod, modConfig);
        if (!modConfig.ModDependencies.Contains(Context.ModId)) return;
        var essentialsFolder = Path.Join(
            Context.ModLoader!.GetDirectoryForModId(modConfig.ModId),
            "UnrealEssentials"
        );
        if (!Path.Exists(essentialsFolder)) return;
        var modFolders = TryGetDirectories(essentialsFolder).SelectMany(gameFolder =>
            TryGetDirectories(Path.Join(gameFolder, "Content", "Mods"))).ToList();
        foreach (var modFolder in modFolders)
        {
            var modName = Path.GetFileName(modFolder);
            if (ModActors.ContainsKey(modName))
            {
                Log.Warning($"A mod with the name {modName} already exists");
                continue;
            }
            foreach (var fileName in Enum.GetValues<ModActorFilename>())
            {
                if (!Path.Exists(Path.Join(modFolder, $"{fileName}.uasset"))) continue;
                var newModActor = new ModActor(modName, fileName);
                ModActors.Add(modName, newModActor);
                LinkBPModToReloadedMod(modConfig.ModId, modName);
                Log.Information($"Added blueprint mod \"{modName}\"");
                break;
            }
        }   
    }

    private bool bTryCreateLibrary;
    private bool bCreateLibrarySuccess;

    private const string ModLoaderPath = "/Script/BPModLoader";
    
    [StructLayout(LayoutKind.Sequential)]
    private struct UObject;
    
    [StructLayout(LayoutKind.Sequential)]
    private struct UBlueprintFunctionLibrary;
    
    [StructLayout(LayoutKind.Explicit, Size = 0x28)]
    private struct UBPModLoaderLib;
    
    private bool TryCreateBlueprintMethod<TType>(Delegate func)
    {
        if (!Context.UnrealClasses.AddBlueprintMethod<TType>(func))
        {
            Log.Error($"Could not create {typeof(TType).Name}::{func.Method.Name}");
            return false;
        }
        return true;
    }

    public unsafe void TryCreateBPModLoaderLibrary()
    {
        if (bTryCreateLibrary) return;
        bTryCreateLibrary = true;
        if (!Context.UnrealClasses.CreatePackage(ModLoaderPath, out _))
        {
            Log.Error($"Could not create package \"{ModLoaderPath}\"");
            return;
        }
        if (
            !Context.UnrealClasses.GetClassInfoFromClass<UBlueprintFunctionLibrary>(out var blueprintLib) ||
            !Context.UnrealClasses.GetClassInfoFromClass<UObject>(out var uobj))
        {
            Log.Error($"Could not retrieve the super/within classes for {nameof(UBPModLoaderLib)}");
            return;
        }
        if (!Context.UnrealClasses.CreateClass<UBPModLoaderLib>(
                ModLoaderPath, 
                _ => { },
                blueprintLib!, 
                uobj!, 
                out _))
        {
            Log.Error($"Could not create {nameof(UBPModLoaderLib)} class");
            return;
        }
        if (!TryCreateBlueprintMethod<UBPModLoaderLib>(UsingModActor)) return;
        if (!TryCreateBlueprintMethod<UBPModLoaderLib>(LogVerbose)) return;
        if (!TryCreateBlueprintMethod<UBPModLoaderLib>(LogDebug)) return;
        if (!TryCreateBlueprintMethod<UBPModLoaderLib>(LogInformation)) return;
        if (!TryCreateBlueprintMethod<UBPModLoaderLib>(LogWarning)) return;
        if (!TryCreateBlueprintMethod<UBPModLoaderLib>(LogError)) return;
        Context.UnrealClasses.RegisterBlueprintMethods();
        bCreateLibrarySuccess = true;
    }


    public override void OnModLoaderInitialized()
    {
        base.OnModLoaderInitialized();
        Context.UnrealState.OnGameEngineTick += (_, _, _) => TryCreateBPModLoaderLibrary();
        Context.UnrealState.OnPostLoadMap += (_, ctx) =>
        {
            TryCreateBPModLoaderLibrary();
            if (!bCreateLibrarySuccess) return;
            var world = Context.UnrealFactory.CreateUEngine(ctx.GetWorld());
            foreach (var modActor in ModActors.Values)
            {
                var modActorPath = modActor.GetObjectPath();
                var modActorClass = Context.UnrealSpawning.LoadObject(modActorPath);
                if (modActorClass == null)
                {
                    Log.Error($"Could not load mod \"{modActor.ModId}\". Tried file path: \"{modActorPath}\"");
                    continue;
                }
                var actor = Context.UnrealSpawning.SpawnActor(modActor.GetUObjectName(), 
                    Context.UnrealFactory.CreateUClass(modActorClass.Ptr), world);
                Log.Information($"Created ModActor for {modActor.ModId} @ 0x{actor?.Ptr ?? nint.Zero:x}");
            }
        };
    }

    [UFunction(PropertyFunction.Static)]
    private unsafe void UsingModActor(IUObject ModActor)
    {
        var objName = ModActor.NamePrivate.ToString();
        var keyName = objName.Length > 9 ? objName[..^9] : objName;
        if (!ModActors.TryGetValue(keyName, out var modActor))
        {
            Log.Error($"No mod actor exists with the name \"{objName}\"");
            return;
        }
        modActor.ModActorListener?.Invoke(ModActor.Ptr);
    }
    
    [UFunction(PropertyFunction.Static)]
    private void LogVerbose(FString text) => Log.Verbose(text.ToString());
    
    [UFunction(PropertyFunction.Static)]
    private void LogDebug(FString text) => Log.Debug(text.ToString());
    
    [UFunction(PropertyFunction.Static)]
    private void LogInformation(FString text) => Log.Information(text.ToString());
    
    [UFunction(PropertyFunction.Static)]
    private void LogWarning(FString text) => Log.Warning(text.ToString());
    
    [UFunction(PropertyFunction.Static)]
    private void LogError(FString text) => Log.Error(text.ToString());

    public void AddModActorListener(string modId, Action<nint> function)
    {
        if (!ModActors.TryGetValue(modId, out var actor)) return;
        actor.ModActorListener += function;
    }
    
    public void RemoveModActorListener(string modId, Action<nint> function)
    {
        if (!ModActors.TryGetValue(modId, out var actor)) return;
        actor.ModActorListener -= function;
    }

    public void AddModActorWithCustomPath(string modId, string path, Action<nint>? function)
    {
        var newMod = new ModActorCustomPath(modId, path);
        newMod.ModActorListener = function;
        ModActors.Add(modId, newMod);
    }
}