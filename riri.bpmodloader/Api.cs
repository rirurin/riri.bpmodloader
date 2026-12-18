using System.Runtime.InteropServices;
using Reloaded.Mod.Interfaces;
using riri.bpmodloader.Interfaces;
using riri.modutils.StateManagement;
using RyoTune.Reloaded;
using UE.Toolkit.Core.Types.Unreal.Common.FunctionDecl;
using UE.Toolkit.Core.Types.Unreal.Factories.Interfaces;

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
    
    private Dictionary<string, ModActor> ModActors = [];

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

    public override void OnModLoading(IMod mod, IModConfig modConfig)
    {
        base.OnModLoading(mod, modConfig);
        if (!modConfig.ModDependencies.Contains(Context.ModId)) return;
        var essentialsFolder = Path.Join(
            Context.ModLoader!.GetDirectoryForModId(modConfig.ModId),
            "UnrealEssentials"
        );
        if (!Path.Exists(essentialsFolder)) return;
        var modFolders = Directory.GetDirectories(essentialsFolder).SelectMany(gameFolder =>
            Directory.GetDirectories(Path.Join(gameFolder, "Content", "Mods"))).ToList();
        foreach (var modFolder in modFolders)
        {
            var modName = Path.GetFileName(modFolder);
            if (ModActors.ContainsKey(modName))
            {
                Log.Warning($"A mod with the name {modName} already exists");
                continue;
            }
            foreach (var candidate in Enum.GetValues<ModActorFilename>())
            {
                if (!Path.Exists(Path.Join(modFolder, $"{candidate}.uasset"))) continue;
                var newModActor = new ModActor(modName, candidate);
                ModActors.Add(modName, newModActor);
                LinkBPModToReloadedMod(modConfig.ModId, modName);
                Log.Information($"Added blueprint mod \"{modName}\"");
                break;
            }
        }
    }

    private bool bCreatedActors;

    private const string ModLoaderPath = "/Script/BPModLoader";
    
    [StructLayout(LayoutKind.Sequential)]
    private struct UObject;
    
    [StructLayout(LayoutKind.Sequential)]
    private struct UBlueprintFunctionLibrary;
    
    [StructLayout(LayoutKind.Explicit, Size = 0x28)]
    private struct UBPModLoaderLib;

    public unsafe bool TryCreateBPModLoaderLibrary()
    {
        if (!Context.UnrealClasses.CreatePackage(ModLoaderPath, out _))
        {
            Log.Error($"Could not create package \"{ModLoaderPath}\"");
            return false;
        }
        if (
            !Context.UnrealClasses.GetClassInfoFromClass<UBlueprintFunctionLibrary>(out var blueprintLib) ||
            !Context.UnrealClasses.GetClassInfoFromClass<UObject>(out var uobj))
        {
            Log.Error("Could not retrieve the super/within classes for UBPModLoaderLib");
            return false;
        }
        if (!Context.UnrealClasses.CreateClass<UBPModLoaderLib>(ModLoaderPath, _ => { },
                blueprintLib!, uobj!, out _))
        {
            Log.Error("Could not create UBPModLoaderLib class");
            return false;
        }
        if (!Context.UnrealClasses.AddBlueprintMethod<UBPModLoaderLib>(UsingModActor))
        {
            Log.Error("Could not create UBPModLoaderLib::UsingModActor function");
            return false;
        }
        Context.UnrealClasses.RegisterBlueprintMethods();
        return true;
    }

    public override void OnModLoaderInitialized()
    {
        base.OnModLoaderInitialized();
        Context.UnrealState.OnGameEngineTick += (_, _, _) =>
        {
            if (!Context.UnrealState.GetCurrentPlayWorld(out var currWorld)) return;
            if (!bCreatedActors)
            {
                bCreatedActors = true;
                if (!TryCreateBPModLoaderLibrary()) return;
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
                        Context.UnrealFactory.CreateUClass(modActorClass.Ptr), currWorld!);
                    Log.Information($"Created ModActor for {modActor.ModId} @ 0x{actor?.Ptr ?? nint.Zero:x}");
                }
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
        modActor!.ModActorListener?.Invoke(ModActor.Ptr);
    }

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
}