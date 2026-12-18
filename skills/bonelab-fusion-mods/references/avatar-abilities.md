# Synced avatar abilities

Two routes. Both are worked out from Fusion's source and are untested in game. Building the avatar is covered by the bonelab-marrow-sdk skill (`references/avatars.md` there), and the single-player code by the bonelab-code-mods skill (`references/avatar-abilities.md` there).

## Route A: Fusion SDK components on the avatar (no code)

Each time a player changes avatar, Fusion scans the new avatar for its synced components and registers them under that player's network entity (`NetworkPlayer.RegisterDynamicComponents`). So `RPCEvent`, the `RPC*` variables and `OwnershipEvents` placed **inside the avatar prefab** sync per player, with the wearer as owner.

1. In the avatar prefab add an enabled child, for example `AbilitySync`.
2. Add `RPCEvent`: ToClients, Reliable, **Requires ownership on**, so only the wearer triggers it.
3. Add an `UltEventHolder` with the visible effect (enable a particle child, play a sound) and assign it to "On event received".
4. Add something that calls `RPCEvent.Invoke()`. This needs an UltEvents event source on the avatar, such as a trigger or lifecycle event component from the UltEvents package. Which of those the game ships and runs on avatars is **not verified**: test that first with a plain sound.
5. Keep effect objects disabled and enable them from the holder; never disable the object carrying `RPCEvent`.
6. Pack the avatar. Every player needs it installed to see the effect.

`Invoke()` does nothing in single player. See [unity-sdk.md](unity-sdk.md).

## Route B: a code mod reads markers, messages sync the use

The avatar author adds empty child objects named for abilities (`Ability.Glow`, `Ability.Shockwave`). The mod finds them on any rig's avatar.

- **Passive abilities** (glow, trail): every client sees every avatar, so each client applies them from the markers. No messages needed.
- **Active abilities** (shockwave): the wearer detects the gesture and sends the marker name. Receivers check that the sender's avatar really has that marker, then play the effect on the sender's rig.

```csharp
using Il2CppSLZ.Marrow;
using LabFusion.Entities;
using LabFusion.Network;
using LabFusion.Network.Serialization;
using LabFusion.SDK.Gamemodes;
using LabFusion.SDK.Modules;
using UnityEngine;

public class AbilityUseData : INetSerializable
{
    public string Marker;
    public int? GetSize() => Marker.GetSize();
    public void Serialize(INetSerializer serializer) => serializer.SerializeValue(ref Marker);
}

public class AbilityUseMessage : ModuleMessageHandler
{
    // Set by the mod: plays the effect for that rig.
    public static System.Action<RigManager, string> Play;

    protected override void OnHandleMessage(ReceivedMessage received)
    {
        if (!received.Sender.HasValue || GamemodeManager.IsGamemodeStarted) return;
        if (!NetworkPlayerManager.TryGetPlayer(received.Sender.Value, out NetworkPlayer player) || !player.HasRig) return;

        string marker = received.ReadData<AbilityUseData>().Marker;
        if (marker == null || marker.Length > 64 || !HasMarker(player.RigRefs.RigManager, marker)) return;

        Play?.Invoke(player.RigRefs.RigManager, marker);
    }

    public static bool Send(string marker)
    {
        if (!NetworkInfo.HasServer) return false; // single player: play it directly

        MessageRelay.RelayModule<AbilityUseMessage, AbilityUseData>(
            new AbilityUseData { Marker = marker }, CommonMessageRoutes.ReliableToClients);
        return true;
    }

    private static bool HasMarker(RigManager rig, string marker)
    {
        if (rig == null || rig.avatar == null) return false;

        var children = rig.avatar.GetComponentsInChildren<Transform>(true);
        for (int i = 0; i < children.Length; i++)
            if (children[i].name == marker) return true;

        return false;
    }
}
```

Add a cooldown per sender before shipping. Anything that moves or damages a player should be applied by that player's own machine, and only when the server allows it.
