using System.ComponentModel;
using riri.bpmodloader.Template.Configuration;
using RyoTune.Reloaded;

namespace riri.bpmodloader.Configuration;

public class Config : Configurable<Config>
{
    [DisplayName("Log Level")]
    [Category("Debug")]
    [DefaultValue(LogLevel.Information)]
    public LogLevel LogLevel { get; set; } = LogLevel.Information;
}

/// <summary>
/// Allows you to override certain aspects of the configuration creation process (e.g. create multiple configurations).
/// Override elements in <see cref="ConfiguratorMixinBase"/> for finer control.
/// </summary>
public class ConfiguratorMixin : ConfiguratorMixinBase
{
    // 
}