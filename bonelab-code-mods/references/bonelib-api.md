# BoneLib 3.2.2 API

Checked against the source at github.com/yowchap/BoneLib (main, version 3.2.2) and the metadata of the released `BoneLib.dll`. Behaviour notes come from reading that source, not from in-game testing. BoneMenu is in [bonemenu.md](bonemenu.md); barcode constants are in [barcodes.md](barcodes.md); full worked examples are in [recipes.md](recipes.md).

## Contents
- What BoneLib does for you (and to you)
- Hooking: subscribing
- Hooking: every event, what triggers it, how to filter it
- LevelInfo and level lifecycle
- Player
- HelperMethods: spawning
- HelperMethods: assets and utilities
- Extensions
- Notifications
- Audio
- GameLayers
- ModPref, SafeActions, BuildInfo
- BoneLib's own preferences

## What BoneLib does for you (and to you)

On startup BoneLib creates its Harmony hooks, builds the BoneMenu root page, loads its notification icons, and registers itself early (`MelonPriority` -1000000) so it is ready before your mod. Two side effects matter:

- While the player rig exists, BoneLib sets `Player.ControllerRig.quickmenuEnabled = true` **every frame**. A mod that tries to disable the quick menu by setting that flag will be overridden.
- Its events are ordinary C# events, shared by every installed mod. Your handler may run before or after another mod's.

## Hooking: subscribing

```csharp
using BoneLib;
using Il2CppSLZ.Marrow;
using MelonLoader;

public class EventMod : MelonMod
{
    public override void OnInitializeMelon()
    {
        Hooking.OnLevelLoaded += OnLevelLoaded;
        Hooking.OnPostFireGun += OnShot;
    }

    public override void OnDeinitializeMelon()
    {
        Hooking.OnLevelLoaded -= OnLevelLoaded;
        Hooking.OnPostFireGun -= OnShot;
    }

    private void OnLevelLoaded(LevelInfo info) => LoggerInstance.Msg(info.title);
    private void OnShot(Gun gun) => LoggerInstance.Msg(gun.name);
}
```

Subscribe once, in `OnInitializeMelon`. Subscribing inside a level-load handler adds another copy on every level, so the effect stacks. To turn a feature off, keep the subscription and check a flag at the top of the handler.

Each subscriber is invoked in its own `try/catch`: an exception is logged under your mod's logger and the other subscribers still run. The exception does not tell you it happened on screen, so read the log.

## Hooking: every event

| Event | Handler parameters | Hooked game method (postfix unless noted) |
|---|---|---|
| `OnMarrowGameStarted` | none | `MarrowGame.RegisterOnReadyAction` callback |
| `OnWarehouseReady` | none | `AssetWarehouse.OnReady` callback |
| `OnLevelLoading` | `LevelInfo` | BONELAB loading screen start; once per unload |
| `OnLevelLoaded` | `LevelInfo` | `PlayerMarker.OnPlayerSpawned` |
| `OnLevelUnloaded` | none | `RigManager.OnDestroy` |
| `OnUIRigCreated` | none | `UIRig.Awake` |
| `OnSwitchAvatarPrefix` | `Avatar` | `RigManager.SwitchAvatar` (prefix) |
| `OnSwitchAvatarPostfix` | `Avatar` | `RigManager.SwitchAvatar` |
| `OnPlayerDamageReceived` | `RigManager`, `float` | `Player_Health.TAKEDAMAGE` |
| `OnPlayerDeathImminent` | `RigManager` | `Player_Health.ApplyKillDamage` |
| `OnPlayerDeath` | `RigManager` | `Player_Health.Death` |
| `OnPlayerResurrected` | `RigManager` | `Player_Health.LifeSavingDamgeDealt` (the game's spelling) |
| `OnGrabObject` | `GameObject`, `Hand` | `Hand.AttachObject` |
| `OnReleaseObject` | `Hand` | `Hand.DetachObject` |
| `OnGripAttached` | `Grip`, `Hand` | `Grip.OnAttachedToHand` |
| `OnGripDetached` | `Grip`, `Hand` | `Grip.OnDetachedFromHand` |
| `OnPreFireGun` | `Gun` | `Gun.OnFire` (prefix) |
| `OnPostFireGun` | `Gun` | `Gun.OnFire` |
| `OnNPCBrainDie` | `AIBrain` | `AIBrain.OnDeath` |
| `OnNPCBrainResurrected` | `AIBrain` | `AIBrain.OnResurrection` |
| `OnNPCKillStart` | `BehaviourBaseNav` | `BehaviourBaseNav.KillStart` |
| `OnNPCKillEnd` | `BehaviourBaseNav` | `BehaviourBaseNav.KillEnd` |

Types: `Avatar` is `Il2CppSLZ.VRMK.Avatar`; `RigManager`, `Hand`, `Grip`, `Gun` are in `Il2CppSLZ.Marrow`; `AIBrain` is in `Il2CppSLZ.Marrow.AI`; `BehaviourBaseNav` is in `Il2CppSLZ.Marrow.PuppetMasta`.

The hooks are on the classes, so they fire for **every instance**, not only the local player: guns held by NPCs, other players' hands and rigs in Fusion multiplayer, and so on. Filter by comparing native pointers:

```csharp
private static bool IsLocalHand(Hand hand) =>
    hand != null && Player.HandsExist &&
    (hand.Pointer == Player.LeftHand.Pointer || hand.Pointer == Player.RightHand.Pointer);

private static bool IsLocalRig(RigManager rig) =>
    rig != null && Player.RigManager != null && rig.Pointer == Player.RigManager.Pointer;

private static bool IsGunInMyHands(Gun gun)
{
    if (gun == null || !Player.HandsExist) return false;
    Gun left = Player.GetComponentInHand<Gun>(Player.LeftHand);
    Gun right = Player.GetComponentInHand<Gun>(Player.RightHand);
    return (left != null && left.Pointer == gun.Pointer) || (right != null && right.Pointer == gun.Pointer);
}
```

Cost: `OnPostFireGun`, `OnGripAttached` and `OnGrabObject` can fire many times a second. Don't log, notify, search the scene or allocate inside them.

Patch helper for your own hooks:

```csharp
Hooking.CreateHook(MethodInfo original, MethodInfo hook, bool isPrefix = false);
```

It patches with your mod's own Harmony instance and, if BoneLib is not initialised yet, queues the hook until it is.

## LevelInfo and level lifecycle

`LevelInfo` has three fields: `string title`, `string barcode`, `LevelCrateReference levelReference`.

Order for one level change:

1. The old rig is destroyed: `OnLevelUnloaded`.
2. Loading screen: `OnLevelLoading` (info describes the level being loaded).
3. The Player Marker spawns the player: BoneLib finds the rig, fills `Player.*`, then fires `OnLevelLoaded`.
4. `OnUIRigCreated` fires when the UI rig wakes. Don't assume its order relative to step 3.

`OnLevelUnloaded` runs from `RigManager.OnDestroy`, so another player's rig leaving in multiplayer also raises it. If your cleanup must only happen on real level changes, check `HelperMethods.IsLoading()` or compare your cached rig.

## Player

Static. Filled on level load; **not cleared on unload**.

| Member | Type | Filled from |
|---|---|---|
| `RigManager` | `RigManager` | found in the scene |
| `PhysicsRig` | `PhysicsRig` | `RigManager.physicsRig` |
| `ControllerRig` | `OpenControllerRig` | `RigManager.ControllerRig` |
| `RemapRig` | `RemapRig` | `RigManager.remapHeptaRig` |
| `UIRig` | `UIRig` (`Il2CppSLZ.Bonelab`) | `UIRig.Instance` |
| `Avatar` | `Il2CppSLZ.VRMK.Avatar` | `RigManager.avatar`, read live (throws if `RigManager` is null) |
| `LeftHand`, `RightHand` | `Hand` | the physics rig |
| `HandsExist` | `bool` | both hands non-null |
| `LeftController`, `RightController` | `BaseController` | the controller rig |
| `ControllersExist` | `bool` | both controllers non-null |
| `Head` | `Transform` | `PhysicsRig.m_head` |
| `Chest` | `Transform` | never assigned in 3.2.2, so always null |

```csharp
PhysicsRig Player.GetPhysicsRig();      // finds one if not cached
T Player.GetComponentInHand<T>(Hand hand) where T : Component;  // parents first, then children
GameObject Player.GetObjectInHand(Hand hand);   // null if the hand is null or empty
void Player.RotatePlayer(float degrees);        // + clockwise, - counterclockwise
```

```csharp
Gun gun = Player.GetComponentInHand<Gun>(Player.RightHand);
if (gun != null) gun.SetRpm(1200f);

GameObject held = Player.GetObjectInHand(Player.LeftHand);
string label = held != null ? HelperMethods.GetCleanObjectName(held.name) : "nothing";

Player.RotatePlayer(45f);
```

## HelperMethods: spawning

```csharp
void SpawnCrate(string barcode, Vector3 position,
    Quaternion rotation = default, Vector3 scale = default, bool ignorePolicy = false,
    Action<GameObject> spawnAction = null, Action<GameObject> despawnAction = null);
// same again with SpawnableCrateReference as the first parameter
```

The method registers a `Spawnable` for the crate and calls `AssetSpawner.Spawn` with no parent and no group. Points to get right:

- **Always pass `Quaternion.identity` and `Vector3.one`** (or your own). The C# `default` values are all zeros and are passed straight to the spawner.
- **It is asynchronous and returns nothing.** The only handle to the object is the `spawnAction` argument.
- `despawnAction` runs when the pooled object is despawned.
- Objects are pooled, so the same `GameObject` can come back later as a different spawn. Don't keep a long-lived reference and assume it is still yours.

```csharp
Vector3 pos = Player.Head.position + Player.Head.forward;
HelperMethods.SpawnCrate(CommonBarcodes.Guns.M1911, pos, Quaternion.identity, Vector3.one, false,
    go => LoggerInstance.Msg($"spawned {go.name}"));
```

## HelperMethods: assets and utilities

| Method | Behaviour |
|---|---|
| `bool IsAndroid()` | True on Quest (MelonLoader platform value for Android) |
| `bool IsLoading()` | `SceneStreamer.Session.Status == StreamStatus.LOADING` |
| `string GetCleanObjectName(string)` | Removes `[24]`, `(1)` and `(Clone)`, then trims |
| `bool CheckIfAssemblyLoaded(string name)` | Case-insensitive match on assembly name; use for optional dependencies |
| `AssetBundle LoadEmbeddedAssetBundle(Assembly, string resourceName)` | Needs the **exact** resource name; returns null otherwise |
| `T LoadPersistentAsset<T>(this AssetBundle, string name)` | Loads, sets `HideFlags.DontUnloadUnusedAsset`, returns null if missing |
| `byte[] GetResourceBytes(Assembly, string)` | First embedded resource whose name **contains** the string; null if none |
| `ContainsIl2Cpp`, `RemoveIl2Cpp`, `IndexOfIl2Cpp` | Extension methods on managed collections; compare by `Pointer` off Windows |

Embedded resource names are `RootNamespace.Folder.File.ext`. In the project file:

```xml
<ItemGroup>
  <EmbeddedResource Include="Resources\mymod.bundle" />
  <EmbeddedResource Include="Resources\mymod.android.bundle" />
</ItemGroup>
```

Asset bundles are platform-specific, so ship one for Windows and one for Android, as BoneLib itself does:

```csharp
var assembly = System.Reflection.Assembly.GetExecutingAssembly();
string name = HelperMethods.IsAndroid()
    ? "MyMod.Resources.mymod.android.bundle"
    : "MyMod.Resources.mymod.bundle";

AssetBundle bundle = HelperMethods.LoadEmbeddedAssetBundle(assembly, name);
if (bundle != null)
{
    Texture2D icon = bundle.LoadPersistentAsset<Texture2D>("Assets/icon.png");
}
```

Without `DontUnloadUnusedAsset` (which `LoadPersistentAsset` sets), Unity can unload your asset on a level change and the next use fails.

## Extensions

| Method | What it does |
|---|---|
| `gun.SetRpm(float rpm)` | Sets `roundsPerMinute = rpm`, `roundsPerSecond = rpm / 60`, `fireDuration = 60 / rpm`. Never pass 0 |
| `brain.DealDamage(float damage)` | Calls `brain.behaviour.health.TakeDamage(1, new Attack { damage = damage })`; does nothing if any link is null |
| `list.GetRandom()` | Random element of a `System.Collections.Generic.List<T>`; throws on an empty list |
| `action.InvokeActionSafe(...)` | Per-subscriber `try/catch` invoke |

`SetRpm` changes that one gun instance. A newly spawned gun has its own values, so reapply on grab.

## Notifications

`using BoneLib.Notifications;`

```csharp
Notifier.Send(new Notification
{
    Title = "My Mod",
    Message = "Super jump enabled",
    Type = NotificationType.Success,
    ShowTitleOnPopup = true,
    PopupLength = 3f
});
```

| Field | Default | Notes |
|---|---|---|
| `Title` | empty | Shown only if `ShowTitleOnPopup` is true; otherwise the popup says "New Notification" |
| `Message` | empty | Always set it |
| `Type` | `Information` | `Information`, `Warning`, `Error`, `Success`, `CustomIcon` |
| `CustomIcon` | null | `Texture2D`, used only with `NotificationType.CustomIcon`; set it, or there is nothing to draw |
| `ShowTitleOnPopup` | false | |
| `PopupLength` | 2 seconds | |

Behaviour: notifications go into a queue and are shown one at a time through the game's tutorial head titles. Nothing is shown while loading or before the player rig exists; queued ones appear afterwards. Sending many in a burst means the last ones appear much later, so don't send from a per-shot event.

Text: a plain string converts implicitly and has rich text tags stripped. To keep tags or set a colour:

```csharp
var title = new NotificationText("<b>Alert</b>", Color.red, true);
```

## Audio

```csharp
Audio.Play2DOneShot(AudioClip clip, AudioMixerGroup group, float volume = 1f, float pitch = 1f);
Audio.PlayAtPoint(AudioClip clip, Vector3 position, AudioMixerGroup group,
    float volume = 1f, float pitch = 1f, float spatialBlend = 1f);
// both also accept AudioClip[] and pick one at random
Audio.SetMuffle(float muffle);          // 1 = clear, near 0 = muffled
Audio.SetMasterVolume(int); Audio.SetMusicVolume(int); Audio.SetSFXVolume(int);
Audio.SpawnAudioPlayer(Vector3 position = default, Action<GameObject> callback = null);
```

These wrap the game's `Audio3dManager`. `SetMuffle` sets a low-pass filter at `muffle * 22000` Hz and uses a reference BoneLib only fills when the UI rig is created, so calling it before that throws. The volume setters write the player's volume values; restore what you change.

| Mixer group | Use for |
|---|---|
| `Audio.SoftInteraction`, `HardInteraction`, `Impact` | Object sounds |
| `Audio.Gunshot`, `BulletImpact`, `Shell` | Weapons |
| `Audio.Footsteps`, `NPCVocals`, `Ambience` | World |
| `Audio.DiegeticMusic`, `NonDiegeticMusic` | Music in the world / in the background |
| `Audio.UI`, `InHead` | Menu clicks and head-locked sounds |

Pick the right group so the player's volume sliders affect your sound.

## GameLayers

Values are **bit masks** (`1 << layer`), ready for raycasts and `LayerMask`. They are not layer indices, so never assign one to `gameObject.layer`.

| Name | Bit | Name | Bit |
|---|---|---|---|
| `DEFAULT` | 0 | `SOCKET` | 18 |
| `TRANSPARENT_FX` | 1 | `PLUG` | 19 |
| `IGNORE_RAYCAST` | 2 | `PLAYER_AND_NPC` | 21 |
| `OBSERVER_TRIGGER` | 3 | `FEET_ONLY` | 23 |
| `WATER` | 4 | `FEET` | 24 |
| `UI` | 5 | `NO_FOOTBALL` | 25 |
| `FIXTURE` | 6 | `ENTITY_TRACKER` | 26 |
| `PLAYER` | 8 | `BEING_TRACKER` | 27 |
| `NO_COLLIDE` | 9 | `OBSERVER_TRACKER` | 28 |
| `DYNAMIC` | 10 | `ENTITY_TRIGGER` | 29 |
| `ENEMY_COLLIDERS` | 12 | `BEING_TRIGGER` | 30 |
| `INTERACTABLE` | 15 | `BACKGROUND` | 31 |
| `DECAVERSE`, `DECIVERSE` | 16, 17 | | |

```csharp
int mask = (int)(GameLayers.DEFAULT | GameLayers.DYNAMIC | GameLayers.ENEMY_COLLIDERS);
if (Physics.Raycast(Player.Head.position, Player.Head.forward, out RaycastHit hit, 30f, mask))
    LoggerInstance.Msg(hit.collider.name);
```

## ModPref, SafeActions, BuildInfo

```csharp
ModPref<T>(MelonPreferences_Category category, string identifier, T default_value,
    string display_name = null, string description = null, bool is_hidden = false,
    bool dont_save_default = false, ValueValidator validator = null);
```

`ModPref<T>` wraps a preference entry. Read it directly as a `T`; write through `.entry.Value`, then save the category.

```csharp
var category = MelonPreferences.CreateCategory("MyMod");
var force = new ModPref<float>(category, "Force", 1f);
float current = force;          // implicit read
force.entry.Value = 2f;         // write
category.SaveToFile(false);
```

`SafeActions.InvokeActionSafe(action, args...)` invokes each subscriber in its own `try/catch`, for up to five arguments. Use it when your mod raises events that other mods subscribe to.

`BoneLib.BuildInfo.Version` is the BoneLib version string, useful in a startup log line.

The other public types (`PopupBoxManager`, `HeadNotificationData`, `HandNotificationData`, the `BoneMenu.UI` classes) are BoneLib internals or toys. Prefer the APIs above.

## BoneLib's own preferences

In `UserData\MelonPreferences.cfg`, section `[BoneLib]`:

| Key | Values | Effect |
|---|---|---|
| `LoggingMode` | `NORMAL`, `DEBUG` | `DEBUG` logs every hook as it is created and other internals. Turn on while developing |
| `SkipIntro` | `true`, `false` | Skip the game's intro and go to the menu, which shortens each test run |
