# riri.bpmodloader

A little [UE Toolkit](https://github.com/RyoTune/UE.Toolkit) based Blueprint mod loader for UE4/UE5. Toolkit 1.11.0 or higher is needed for this!

## Usage

This works as a (mostly) drop in replacement for the blueprint mod loader in UE4SS. If you have an Actor blueprint called `ModActor` within a mod directory (`/Game/Mods/[ModName]/ModActor.uasset`), then it will be automatically loaded by the mod loader.

Mod functionality can be controlled with C# code in your Reloaded mod, similar to Lua for a UE4SS mod.

Some differences are that UE Toolkit has no equivalent of `RegisterCustomEvent`, so passing a ModActor object into your C# code will require calling the `UsingModActor` function from the BPModLoader plugin in your Blueprint, and using `IBPModLoader.AddModActorListener` in your C# code (this is available with `riri.bpmodloader.Interfaces` on Nuget). Logging functions are also available that will write a message into the Reloaded log.

To use the custom functions in your Unreal project, add BPModLoader to your project's Plugins folder.