using System.Reflection;
using Reloaded.Mod.Interfaces;
using riri.modutils.StateManagement;

namespace riri.bpmodloader;

public class Runtime : ModuleRuntime<ModLoaderContext>
{
    public Runtime(ModLoaderContext context) : base(context) {}

    public Runtime(ModLoaderContext context, Assembly assembly) : base(context, assembly) {}

    public override void OnModLoading(IMod mod, IModConfig modConfig)
    {
        base.OnModLoading(mod, modConfig);
        if (!modConfig.ModDependencies.Contains(Context.ModConfig!.ModId)) return;
        var modDir = Context.ModLoader!.GetDirectoryForModId(modConfig.ModId);
    }
}