namespace riri.bpmodloader;

public enum ModActorFilename
{
    ModActor,
    BP_ModActor
}

public class ModActor(string modId, ModActorFilename filename)
{
    public string ModId { get; } = modId;
    public ModActorFilename Filename { get; } = filename;
    public string? ModAuthor { get; set; }
    public string? ModDescription { get; set; }
    public string? ModVersion { get; set; }
    public List<string> ModButtons { get; } = [];
    public Action<nint>? ModActorListener { get; set; }

    public string GetObjectPath()
        => $"/Game/Mods/{modId}/{Filename}.{Filename}_C";

    public string GetUObjectName() => $"{ModId}.ModActor";
}