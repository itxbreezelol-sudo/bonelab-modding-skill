# Fusion Marrow SDK (no code)

For levels, spawnables and avatars made in Unity with the Marrow SDK. Fusion publishes an extra Unity package with its latest GitHub release (wiki page "Marrow SDK"); import it into your Marrow SDK project. Logic is wired with UltEvents. Setting up that project, pallets, zones, packing and the rest of the base SDK are the **bonelab-marrow-sdk** skill's job; load it if it is available.

The component names below exist in LabFusion.dll 1.14.3. None were tried in Unity or in game.

## Components

| Component | Purpose | Members to call from UltEvents |
|---|---|---|
| `RPCEvent` | Run an UltEvent on other players | `Invoke()` |
| `RPCBool`, `RPCInt`, `RPCFloat`, `RPCString`, `RPCVector3` | Synced values with an "on changed" holder | `SetValue`, `GetLatestValue` |
| `ServerEvents` | Joined or left a server | server info getters |
| `PlayerEvents` | Player loaded, unloaded, all loaded, died | `GetLocalPlayerID`, `GetHostID`, `GetPlayerUsername` |
| `OwnershipEvents` | Gained or lost ownership of an object | `IsOwner`, `TakeOwnership`, `GetOwner` |
| `GamemodeEvents`, `GamemodeMarker`, `GamemodeDropper`, `Gamemode*Settings` | Make a map work with gamemodes | |
| `AnimatorSyncer` | Keep an animator in step | |
| `VoiceProxy` | Play a player's voice from an object | |
| `AvatarCosmeticPoint`, `CosmeticRoot`, `RigPoint` | Cosmetics | |
| `DeathTrigger`, `Desyncer` | Level utilities | |

## RPCEvent settings

| Field | Choices |
|---|---|
| Relay type | ToServer (host only), ToClients (everyone), ToOtherClients |
| Channel | Reliable for events, Unreliable for frequent effects |
| Requires ownership | Only the object's owner can send; for scene objects the owner is the host |
| On event received | The `UltEventHolder` that does the work |

## Rules that avoid desync

- **Never put RPC components on disabled GameObjects.** They register on `Awake`. Disable a child instead.
- **`Invoke()` returns false outside a server**, so nothing happens in single player. If the effect should also work solo, call the holder directly in that case (`ServerEvents` tells you whether there is a server).
- Variables are for state (a door is open), events for moments (a bang). Variables are sent to late joiners; events are not.
- Scene components are matched between players by hierarchy path and names, so don't rename or re-parent them at runtime.
- No per-frame RPCs.
- The game restricts some UltEvent calls for security (Marrow SDK 1.2.1). If a call does nothing in game, that may be why.

## Recipe: a synced button

1. Place a button fixture or your own trigger in a zone.
2. Add an enabled, empty child with `RPCEvent`: ToClients, Reliable, ownership off.
3. Add an `UltEventHolder` for the effect (open door, play sound) and assign it to "On event received".
4. From the button's event, call `RPCEvent.Invoke()`.
5. Pack, install on two clients, test as host and as client.
