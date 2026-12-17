# Multiplayer (BONELAB Fusion)

**First: if a skill named `bonelab-fusion-mods` is in your available skills, load it with the Skill tool and follow it.** It has the full module, networking, gamemode, SDK and avatar guidance. Use this page only when that skill is not available.

## What changes in a server

| Your code | Effect |
|---|---|
| Spawning with `HelperMethods.SpawnCrate` | Only you see the object |
| `SceneStreamer.Load` as a client | Nothing happens; only the host picks the level |
| Lights, sounds, gravity, ammo, stats | Local to you |
| Gun firing, grabbing, avatar changes, crate spawners | Already synced |
| BoneLib events | Fire for other players' rigs too; compare pointers |

## Minimum support

- Say in the README whether the mod is synced.
- Disable anything that gives an advantage or changes the level while in someone else's server.
- For real syncing, write a Fusion module: a `LabFusion.SDK.Modules.Module` registered with `ModuleManager.RegisterModule<T>()`, with `ModuleMessageHandler` classes sent through `MessageRelay.RelayModule`. Docs: github.com/Lakatrazz/BONELAB-Fusion/wiki/Modules. Keep Fusion types in a separate class so the mod still loads without it.
- Don't build cheats, griefing, impersonation or ban-evasion features; Fusion's repository forbids it.
