namespace riri.bpmodloader;

public enum ModActorFilename
{
    ModActor,
    // To avoid creating duplicate mod actors if you're also using UE4SS
    BP_ModActor
}

public abstract class ModActorBase(string modId)
{
    public string ModId { get; } = modId;
    public string? ModAuthor { get; set; }
    public string? ModDescription { get; set; }
    public string? ModVersion { get; set; }
    public List<string> ModButtons { get; } = [];
    public Action<nint>? ModActorListener { get; set; }

    public abstract string GetObjectPath();
    public virtual string GetUObjectName() => $"{ModId}.ModActor";
}

public class ModActor(string modId, ModActorFilename filename) : ModActorBase(modId)
{
    private ModActorFilename Filename { get; } = filename;

    public override string GetObjectPath()
        => $"/Game/Mods/{modId}/{Filename}.{Filename}_C";
}

public class ModActorCustomPath(string modId, string path) : ModActorBase(modId)
{
    private string Path { get; } = path;

    public override string GetObjectPath() => Path;
}