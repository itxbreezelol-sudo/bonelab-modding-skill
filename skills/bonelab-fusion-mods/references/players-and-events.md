# Players, events, permissions, spawning

## Is there a server

`LabFusion.Network.NetworkInfo`: `HasServer` (in a server), `IsHost` (you host it), `IsClient` (you joined someone else's). All are false in single player.

## Fusion events

`LabFusion.Utilities.MultiplayerHooking`:

| Event | Argument |
|---|---|
| `OnStartedServer`, `OnJoinedServer`, `OnDisconnected` | none |
| `OnPlayerJoined`, `OnPlayerLeft` | `PlayerID` |
| `OnPlayerAction` | player, action type, other player |
| `OnMainSceneInitialized`, `OnLoadingBegin`, `OnTargetLevelLoaded` | none |
| `OnUpdate`, `OnFixedUpdate`, `OnLateUpdate` | none |

```csharp
using LabFusion.Utilities;
using MelonLoader;

public static class Watch
{
    private static int _points;

    public static void Hook()
    {
        MultiplayerHooking.OnDisconnected += () => _points = 0;
        MultiplayerHooking.OnPlayerLeft += player => MelonLogger.Msg($"left: {player.SmallID}");
    }
}
```

Reset networked state on `OnDisconnected`, or it leaks into single player.

## Players

| Type | Use |
|---|---|
| `LabFusion.Player.PlayerID` | Identity: `SmallID` (per server, 0 is the host), `PlatformID`, `IsMe`, `IsHost` |
| `LabFusion.Player.PlayerIDManager` | `LocalID`, `LocalSmallID`, `HostSmallID`, `PlayerCount`, `GetPlayerID(id)` |
| `LabFusion.Entities.NetworkPlayer` | A player in the scene: `Username`, `PlayerID`, `HasRig`, `RigRefs.RigManager`; all in `NetworkPlayer.Players` |
| `LabFusion.Entities.NetworkPlayerManager` | `TryGetPlayer(smallId or rig, out player)`, `HasExternalPlayer(rig)` |

Key lasting data by `PlatformID`; `SmallID` is reused when people leave.

```csharp
using LabFusion.Entities;
using MelonLoader;

public static class Roster
{
    public static void Print()
    {
        foreach (NetworkPlayer player in NetworkPlayer.Players)
        {
            if (!player.HasRig) continue;
            MelonLogger.Msg($"{player.Username} at {player.RigRefs.RigManager.transform.position}");
        }
    }
}
```

`Username` is chosen by the player: treat it as untrusted text.

## Telling your rig from others

BoneLib events and Harmony patches fire for every rig, hand and gun, including other players' copies.

```csharp
using Il2CppSLZ.Marrow;
using LabFusion.Entities;

public static class Filter
{
    public static bool IsSomeoneElse(RigManager rig) =>
        rig != null && NetworkPlayerManager.HasExternalPlayer(rig);
}
```

## Permissions

Levels are `GUEST`, `DEFAULT`, `OPERATOR`, `OWNER` (`LabFusion.Representation.PermissionLevel`).

```csharp
using LabFusion.Network;
using LabFusion.Player;
using LabFusion.Representation;

public static class Allowed
{
    public static bool IsOperator(PlayerID id) =>
        id != null &&
        id.TryGetPermissionLevel(out PermissionLevel level) &&
        FusionPermissions.HasSufficientPermissions(level, PermissionLevel.OPERATOR);
}
```

## Local player helpers

| Member | Does |
|---|---|
| `LocalPlayer.TeleportToPosition(position)` | Moves your rig properly |
| `LocalPlayer.TeleportToCheckpoint()`, `ReleaseGrips()`, `ClearConstraints()` | |
| `LocalAvatar.AvatarBarcode`, `AvatarHeight`, `AvatarMass` | Your current avatar |
| `LocalAvatar.OnAvatarChanged` | `(Avatar avatar, string barcode)` |
| `LocalAvatar.SwapAvatarCrate(barcode)` | Change avatar |
| `LocalAvatar.HeightOverride`, `AvatarOverride` | Force values; set back to null afterwards |

The override properties are what gamemodes use. Leaving them set keeps the player stuck with your value.

## Synced spawning

`HelperMethods.SpawnCrate` and `AssetSpawner.Spawn` spawn on your machine only. Ask Fusion instead:

```csharp
using Il2CppSLZ.Marrow.Data;
using Il2CppSLZ.Marrow.Warehouse;
using LabFusion.Network;
using LabFusion.RPC;
using UnityEngine;

public static class Spawn
{
    public static bool Synced(string barcode, Vector3 position)
    {
        if (!NetworkInfo.HasServer) return false; // spawn normally instead

        NetworkAssetSpawner.Spawn(new NetworkAssetSpawner.SpawnRequestInfo
        {
            Spawnable = new Spawnable { crateRef = new SpawnableCrateReference(barcode) },
            Position = position,
            Rotation = Quaternion.identity,
            SpawnEffect = true,
            SpawnCallback = info =>
            {
                GameObject spawned = info.Spawned; // exists on your machine now
            }
        });
        return true;
    }
}
```

The request goes to the host, which rejects blacklisted items and ones tagged single player only. Your callback runs when the spawn comes back. `info.Entity` is the network entity (`ID`, `IsOwner`, `OwnerID`).
