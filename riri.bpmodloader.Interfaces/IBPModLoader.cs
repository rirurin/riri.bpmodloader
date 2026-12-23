namespace riri.bpmodloader.Interfaces;

public interface IBPModLoader
{
    /// <summary>
    /// Add a C# method that will be called when UsingModActor is executed in your blueprint
    /// </summary>
    /// <param name="modId">The ID for the mod (the folder name within `/Game/Mods`)</param>
    /// <param name="function">Method to call</param>
    public void AddModActorListener(string modId, Action<nint> function);
    /// <summary>
    /// Removes a C# method from being called when UsingModActor is executed in your blueprint
    /// </summary>
    /// <param name="modId">The ID for the mod (the folder name within `/Game/Mods`)</param>
    /// <param name="function">Method to remove</param>
    public void RemoveModActorListener(string modId, Action<nint> function);
    /// <summary>
    /// Register a ModActor with a custom path to the mod loader
    /// </summary>
    /// <param name="modId">The mod ID to assign to it</param>
    /// <param name="path">The path for the ModActor asset</param>
    /// <param name="function">C# method that will be called when UsingModActor is called in your blueprint</param>
    public void AddModActorWithCustomPath(string modId, string path, Action<nint>? function);
}