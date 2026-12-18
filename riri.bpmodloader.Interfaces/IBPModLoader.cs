namespace riri.bpmodloader.Interfaces;

public interface IBPModLoader
{
    public void AddModActorListener(string modId, Action<nint> function);
    public void RemoveModActorListener(string modId, Action<nint> function);
}