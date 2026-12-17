# Sending data between players

## Contents
- How messages travel
- Data classes
- Routes and channels
- A complete message
- Validating input
- Late joiners
- The [Rpc] attribute

## How messages travel

The host acts as the server. A client's message goes to the host, which relays it. Host-side checks only run if the **host also has your mod**; without it the host relays the message unchecked.

`received.Sender` is the sender's `SmallID`. On the host, Fusion compares it with the sender's platform ID and drops mismatches. It is nullable, so check `HasValue`.

## Data classes

```csharp
using LabFusion.Network.Serialization;

public class AbilityData : INetSerializable
{
    public int Ability;
    public float Strength;
    public string Note;

    public int? GetSize() => sizeof(int) + sizeof(float) + Note.GetSize();

    public void Serialize(INetSerializer serializer)
    {
        serializer.SerializeValue(ref Ability);
        serializer.SerializeValue(ref Strength);
        serializer.SerializeValue(ref Note);
    }
}
```

- One method writes and reads, so the order can't drift.
- `GetSize` must be at least what you write. Returning null uses a 4096-byte buffer.
- `serializer.IsReader` tells you the direction if you need it.
- Send small facts (ids, barcodes, a position), not Unity objects.

## Routes and channels

`MessageRelay.RelayModule<THandler, TData>(data, route)`; common routes are in `CommonMessageRoutes`.

| Route | Goes to |
|---|---|
| `ReliableToClients` | Everyone, **including you** |
| `ReliableToOtherClients` | Everyone but you |
| `ReliableToServer` | The host only |
| `UnreliableToClients`, `UnreliableToOtherClients` | Same, may be dropped |
| `new MessageRoute(smallId, NetworkChannel.Reliable)` | One player |

Reliable for events that must happen; unreliable for frequent updates where the next one replaces the last.

With `ToClients`, don't also run the effect right away, or it happens twice on your machine.

## A complete message

```csharp
using LabFusion.Entities;
using LabFusion.Network;
using LabFusion.Network.Serialization;
using LabFusion.SDK.Modules;
using MelonLoader;

public class UseData : INetSerializable
{
    public int Ability;
    public int? GetSize() => sizeof(int);
    public void Serialize(INetSerializer serializer) => serializer.SerializeValue(ref Ability);
}

public class UseMessage : ModuleMessageHandler
{
    protected override void OnHandleMessage(ReceivedMessage received)
    {
        if (!received.Sender.HasValue) return;

        var data = received.ReadData<UseData>();
        if (data.Ability < 0 || data.Ability > 3) return;

        if (!NetworkPlayerManager.TryGetPlayer(received.Sender.Value, out NetworkPlayer player) || !player.HasRig)
            return;

        MelonLogger.Msg($"{player.Username} used ability {data.Ability}");
    }

    public static bool Send(int ability)
    {
        if (!NetworkInfo.HasServer) return false;

        MessageRelay.RelayModule<UseMessage, UseData>(
            new UseData { Ability = ability }, CommonMessageRoutes.ReliableToClients);
        return true;
    }
}
```

A handler that touches the scene can carry `[Net.DelayWhileTargetLoading]` (run after loading) or `[Net.SkipHandleWhileLoading]` (drop while loading). Both are nested in `LabFusion.Network.Net`.

## Validating input

Treat every message as untrusted: anyone can run a modified build.

- Check the sender exists and is allowed: `received.Sender == PlayerIDManager.HostSmallID` for host-only commands, or their permission level.
- Range-check numbers, cap string lengths, reject unknown ids.
- Only spawn or load barcodes from a list you control.
- Rate-limit per sender.

A handler may override `OnPreRelayMessage` to make the host refuse to relay. **In the current source the sender is not passed into that method for module messages**, so use it only for content checks and check the sender in `OnHandleMessage`.

```csharp
using LabFusion.Network;
using LabFusion.SDK.Modules;
using LabFusion.Player;

public class HostCommandMessage : ModuleMessageHandler
{
    protected override void OnHandleMessage(ReceivedMessage received)
    {
        if (received.Sender != PlayerIDManager.HostSmallID) return;
        // host-only effect here
    }
}
```

## Late joiners

Messages are not replayed. If your mod has lasting state, have the host send the current value to each joiner:

```csharp
using LabFusion.Network;
using LabFusion.Network.Serialization;
using LabFusion.Player;
using LabFusion.SDK.Modules;
using LabFusion.Utilities;

public class StateData : INetSerializable
{
    public bool Enabled;
    public int? GetSize() => sizeof(bool);
    public void Serialize(INetSerializer serializer) => serializer.SerializeValue(ref Enabled);
}

public class StateMessage : ModuleMessageHandler
{
    public static bool Enabled;

    protected override void OnHandleMessage(ReceivedMessage received)
    {
        if (received.Sender != PlayerIDManager.HostSmallID) return;
        Enabled = received.ReadData<StateData>().Enabled;
    }

    public static void HookJoins()
    {
        MultiplayerHooking.OnPlayerJoined += player =>
        {
            if (!NetworkInfo.IsHost) return;
            MessageRelay.RelayModule<StateMessage, StateData>(
                new StateData { Enabled = Enabled },
                new MessageRoute(player.SmallID, NetworkChannel.Reliable));
        };
    }
}
```

The joiner may still be loading when this arrives, so add `[Net.DelayWhileTargetLoading]` if the handler needs the scene.

## The [Rpc] attribute

`LabFusion.RPC.RpcAttribute` turns a method call into a network call. It is public but not in the wiki, so prefer module messages.

```csharp
using LabFusion.RPC;
using MelonLoader;

public static class Calls
{
    [Rpc]
    public static void Announce(string text) => MelonLogger.Msg(text);

    public static void Register() => RpcManager.LoadRpcs(System.Reflection.Assembly.GetExecutingAssembly());
}
```

Behaviour from the source:

- You must call `RpcManager.LoadRpcs` for your assembly.
- Methods must be static and return void.
- **With no server the method does not run at all**, so it can't double as single-player code.
- Your own call is swallowed; it runs when the relayed copy comes back.
- The receiver gets no sender id, so you can't check who called. Never use it for anything a stranger shouldn't trigger.
