# Custom gamemodes

A gamemode is a class deriving from `LabFusion.SDK.Gamemodes.Gamemode`. The host runs the rules; clients follow. Compiled against 1.14.3, not played.

```csharp
using LabFusion.Network;
using LabFusion.Player;
using LabFusion.SDK.Gamemodes;
using LabFusion.SDK.Modules;
using MelonLoader;

public class TagLite : Gamemode
{
    public override string Title => "Tag Lite";
    public override string Author => "Author";
    public override string Description => "A minimal gamemode.";

    public override bool DisableDevTools => true;
    public override bool DisableSpawnGun => true;

    public override void OnGamemodeStarted() => MelonLogger.Msg("started");
    public override void OnGamemodeStopped() => MelonLogger.Msg("stopped");

    protected override void OnPlayerJoined(PlayerID playerId) { }
    protected override void OnPlayerLeft(PlayerID playerId) { }

    protected override void OnUpdate()
    {
        if (!IsStarted || !NetworkInfo.IsHost) return;
        // host-only rules
    }
}

public class ModeModule : Module
{
    public override string Name => "Tag Lite";
    protected override void OnModuleRegistered() => GamemodeRegistration.RegisterGamemode<TagLite>();
}
```

Register `ModeModule` through your Fusion bridge ([module-setup.md](module-setup.md)).

- Shared state goes in `Metadata`; only the host can set it, and everyone receives `OnMetadataChanged`.
- `Barcode` defaults to `Author.Title`; changing either makes it a different mode.
- Read Fusion's built-in modes (`LabFusion/src/SDK/Gamemodes/Built In`) before writing teams or scoring: `TeamManager`, `ScoreKeeper`, round timers and music already exist.
- Restore every override (`LocalAvatar.HeightOverride`, `LocalHealth.VitalityOverride` and friends) in `OnGamemodeStopped`.
