# Making an existing mod behave in a server

Based on Fusion's source and its Script Compatibility wiki page. Confirm with two players.

## Already synced for you

| Thing | Note |
|---|---|
| Gun firing; magazine insert, eject, claim | |
| Holsters and ammo pouches | |
| Grabbing and the physics of synced objects | |
| `CrateSpawner` spawns, destructibles, NPC (PuppetMaster) death | |
| Constrainer, flying gun, buttons and circuit actuators | |
| Avatar changes | Servers can restrict custom avatars by permission level |
| BONELAB spawn gun, flashlight, key, random object, board generator | |

Don't send your own message for these, or it happens twice.

## Silently blocked

| Call | In a server |
|---|---|
| `SceneStreamer.Load`, `SceneStreamer.Reload` on a **client** | Does nothing |
| Despawning a synced object you don't own (and you aren't the host) | Does nothing |
| Despawning a player | Prevented |

So a level-warp button must check, and tell the player:

```csharp
using Il2CppSLZ.Marrow.SceneStreaming;
using Il2CppSLZ.Marrow.Warehouse;
using LabFusion.Network;

public static class Travel
{
    public static bool Load(string level, string loading)
    {
        if (NetworkInfo.HasServer && !NetworkInfo.IsHost) return false; // only the host picks the level
        SceneStreamer.Load(new Barcode(level), new Barcode(loading));
        return true;
    }
}
```

## Local only

| Change | Fix |
|---|---|
| `HelperMethods.SpawnCrate`, `AssetSpawner.Spawn` | Use `NetworkAssetSpawner` ([players-and-events.md](players-and-events.md)) |
| `Physics.gravity`, time scale | Leave local, or have the host send it to everyone and say so in the UI |
| Ammo count, BoneMenu settings, notifications | Local by nature |
| Lights, particles, sounds you create | Send a message; each client creates its own |
| Stat or component tweaks on objects | Each client must apply them |
| `brain.DealDamage` on an NPC someone else owns | Likely doesn't stick (not verified); check ownership or ask the owner |

## The usual mod features

| Feature | Under Fusion |
|---|---|
| Fire rate on a held gun | Applies to your gun |
| Infinite ammo | Works, but it is an advantage: off during gamemodes |
| NPC kill counter | Counts what your machine sees die |
| Zap or damage at range | Off in other people's servers |
| Spawn-and-throw, wave spawner | Synced spawning with a cap and cooldown; waves for host or operators only |
| Gravity toggle | Affects only your physics and looks odd to others |
| Teleport | `LocalPlayer.TeleportToPosition` |
| Favourite avatar | Already synced |

## Gating a feature

```csharp
using LabFusion.Network;
using LabFusion.SDK.Gamemodes;

public static class Gate
{
    public static bool CheatsAllowed()
    {
        if (!NetworkInfo.HasServer) return true;
        if (GamemodeManager.IsGamemodeStarted) return false;
        return NetworkInfo.IsHost;
    }
}
```

Put this behind the bridge in [module-setup.md](module-setup.md) so the mod still loads without Fusion. Loosen the last line to operators, or to a host-sent setting, if the feature is harmless.
