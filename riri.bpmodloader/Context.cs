using Reloaded.Hooks.Definitions;
using Reloaded.Mod.Interfaces;
using riri.modutils.ContextRyoTune;
using riri.yamlscans.ReloadedII;
using UE.Toolkit.Core.Types.Unreal.Factories;
using UE.Toolkit.Interfaces;

namespace riri.bpmodloader;

public class ModLoaderContext : RyoTuneContext
{
    public IUnrealObjects UnrealObjects { get; }
    public IUnrealClasses UnrealClasses { get; }
    public IUnrealFactory UnrealFactory { get; }
    public IUnrealState UnrealState { get; }
    public IUnrealSpawning UnrealSpawning { get; }
    public IReloadedHooks Hooks { get; }
    
    public ModLoaderContext(IModConfig modConfig, IModLoader modLoader, ILogger log, IConfigurable userConfig,
        IMod mod, IReloadedHooks hooks) : base(modConfig, modLoader, log, userConfig, mod, null, null)
    {
        UnrealObjects = YamlScans.GetDependency<IUnrealObjects>();
        UnrealClasses = YamlScans.GetDependency<IUnrealClasses>();
        UnrealFactory = YamlScans.GetDependency<IUnrealFactory>();
        UnrealState = YamlScans.GetDependency<IUnrealState>();
        UnrealSpawning = YamlScans.GetDependency<IUnrealSpawning>();
        Hooks = hooks;
    }
}