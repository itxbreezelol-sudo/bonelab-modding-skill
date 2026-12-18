# Marrow runtime (game classes from code)

Marrow is Stress Level Zero's VR engine layer. Members in the "verified" tables are ones the released BoneLib 3.2.2 DLL or its source calls or patches, so the game exposes them under these names. That proves the name, not every detail of what it does. Anything else: confirm in ILSpy first.

## Contents
- Namespaces
- The player rig
- Verified members: rig and hands
- Verified members: health and damage
- Verified members: guns, ammo, NPCs
- Verified members: grips, impacts, destructibles
- Verified members: content, spawning, levels
- Verified members: audio and UI
- Patch targets BoneLib already uses
- Recipes
- Content model and barcodes
- Exploring unknown classes

## Namespaces

| Namespace | Contains |
|---|---|
| `Il2CppSLZ.Marrow` | `RigManager`, `PhysicsRig`, `ControllerRig`, `Hand`, `Grip`, `Gun`, `AmmoInventory`, `Health`, `ImpactSFX`, `ObjectDestructible` |
| `Il2CppSLZ.Marrow.Warehouse` | `AssetWarehouse`, `Barcode`, crate and crate-reference types |
| `Il2CppSLZ.Marrow.Pool` | `AssetSpawner` |
| `Il2CppSLZ.Marrow.Data` | `Spawnable` |
| `Il2CppSLZ.Marrow.SceneStreaming` | `SceneStreamer`, `StreamSession`, `StreamStatus` |
| `Il2CppSLZ.Marrow.Utilities` | `MarrowGame` |
| `Il2CppSLZ.Marrow.Audio` | `Audio3dManager` |
| `Il2CppSLZ.Marrow.AI` / `.PuppetMasta` / `.Combat` | NPC brain, NPC behaviour, `Attack` |
| `Il2CppSLZ.Bonelab` | BONELAB-specific code: `UIRig`, `TutorialRig`, `HeadTitles`, `PreferencesPanelView` |
| `Il2CppSLZ.VRMK` | `Avatar` |

## The player rig

`RigManager` is the root that ties the player together:

| Part | Role |
|---|---|
| `ControllerRig` (`OpenControllerRig` on real hardware) | Input: headset and controllers |
| `RemapRig` (`remapHeptaRig`) | Maps the player's proportions onto the avatar; also turning |
| `PhysicsRig` (`physicsRig`) | The physical body that collides with the world, including the hands |
| `ArtRig` (`PhysicsRig.artOutput`) | What the visible avatar follows |
| `Avatar` (`avatar`) | The current character model and its stats |

Move or push the player through the physics rig, never by setting an avatar bone or the head transform: physics will override it the next step.

## Verified members: rig and hands

| Member | Type / signature |
|---|---|
| `RigManager.physicsRig` | `PhysicsRig` |
| `RigManager.ControllerRig` | `ControllerRig` |
| `RigManager.remapHeptaRig` | `RemapRig` |
| `RigManager.avatar` | `Avatar` |
| `RigManager.SwitchAvatar(Avatar)` | patched by BoneLib |
| `RigManager.SwapAvatarCrate(Barcode, bool, Il2CppSystem.Action<bool>)` | returns `UniTask<bool>` |
| `PhysicsRig.leftHand` / `rightHand` | `Hand` |
| `PhysicsRig.artOutput` | `ArtRig` |
| `Rig.m_head` | `Transform` |
| `ControllerRig.leftController` / `rightController` | `BaseController` |
| `OpenControllerRig.quickmenuEnabled` | `bool` (BoneLib forces it true every frame) |
| `RemapRig.SetTwist(float)` | rotate the player |
| `Hand.m_CurrentAttachedGO` | held `GameObject` |
| `Hand.AttachObject(GameObject)` / `DetachObject` | patched by BoneLib |

## Verified members: health and damage

| Member | Notes |
|---|---|
| `Player_Health.TAKEDAMAGE(float damage)` | player hurt |
| `Player_Health.ApplyKillDamage` | lethal damage |
| `Player_Health.Death` | died |
| `Player_Health.LifeSavingDamgeDealt` | saved from death (spelled that way) |
| `Health._rigManager` | owning `RigManager` |
| `Attack.damage` | `new Attack { damage = 50f }` |

A prefix on `Player_Health.TAKEDAMAGE` is the obvious place for a damage multiplier or god mode. Whether skipping or scaling there is enough (other damage paths may exist) is not verified; test falls, bullets, melee and fire separately.

## Verified members: guns, ammo, NPCs

| Member | Signature |
|---|---|
| `Gun.roundsPerMinute`, `roundsPerSecond`, `fireDuration` | `float`, settable |
| `Gun.OnFire` | patchable |
| `AmmoInventory.Instance` | static |
| `AmmoInventory.lightAmmoGroup`, `mediumAmmoGroup`, `heavyAmmoGroup` | `AmmoGroup` |
| `AmmoInventory.AddCartridge(AmmoGroup, int)` | add reserve ammo |
| `AIBrain.behaviour` | `BehaviourBaseNav` |
| `BehaviourBaseNav.health` | `SubBehaviourHealth` |
| `BehaviourBaseNav.KillStart` / `KillEnd` | patched by BoneLib |
| `SubBehaviourHealth.TakeDamage(int, Attack)` | returns `float` |
| `AIBrain.OnDeath` / `OnResurrection` | patched by BoneLib |

## Verified members: grips, impacts, destructibles

These appear in BoneLib because it builds interactive objects in code. They are settable properties.

| Type | Members |
|---|---|
| `Grip` | `isThrowable`, `gripOptions` (`InteractionOptions`), `priority`, `minBreakForce`, `maxBreakForce`, `defaultGripDistance`, `gripDistanceSqr`, `handleAmplifyCurve`; `OnAttachedToHand(Hand)`, `OnDetachedFromHand(Hand)` |
| `BoxGrip` | `canBeFaceGrabbed`, `canBeEdgeGrabbed`, `canBeCornerGrabbed`, `canBeSandwichedGrabbed`, `enabledFaces`, `enabledEdges`, `enabledCorners`, hand poses and radii |
| `TargetGrip` | `rotationLimit`, `rotationPriorityBuffer` |
| `ImpactProperties` | `decalType`, `megaPascalModifier` |
| `ImpactSFX` | `impactSoft`, `impactHard` (clip arrays), `minVelocity`, `velocityClipSplit`, `pitchMod`, `jointBreakVolume`, `bluntDamageMult` |
| `ObjectDestructible` | `maxHealth`, `reqHitCount`, `damageFromAttack`, `damageFromImpact`, `attackMod`, `modImpact`, `modTypeDamage`, `thrImpact`, `explosiveForceOnDestruct`, `perBloodied`, `blasterScale`, `feetDamageMult` |

```csharp
var destructible = target.GetComponentInParent<ObjectDestructible>();
if (destructible != null)
{
    destructible.maxHealth = 1f;
    destructible.reqHitCount = 1;
}
```

Changing `maxHealth` on an already-spawned object may not reset its current health.

## Verified members: content, spawning, levels

| Member | Signature |
|---|---|
| `new Barcode(string)`; `barcode.ID` | crate identity |
| `new SpawnableCrateReference(string barcode)` | |
| `new LevelCrateReference(Barcode)` | |
| `reference.Barcode`, `crate.Barcode`, `crate.Title` | |
| `new Spawnable { crateRef = reference }` | |
| `AssetSpawner.Register(Spawnable)` | static |
| `AssetSpawner.Spawn(Spawnable, Vector3, Quaternion, Il2CppSystem.Nullable<Vector3> scale, Transform parent, bool ignorePolicy, Il2CppSystem.Nullable<int> groupId, Il2CppSystem.Action<GameObject> spawn, Il2CppSystem.Action<GameObject> despawn)` | static |
| `AssetWarehouse.ready` | static `bool` |
| `AssetWarehouse.OnReady(Il2CppSystem.Action)` | static |
| `MarrowGame.RegisterOnReadyAction(Il2CppSystem.Action)` | static |
| `SceneStreamer.Session.Level` | current `LevelCrate` |
| `SceneStreamer.Session.Status` | `StreamStatus` (e.g. `LOADING`) |
| `SceneStreamer.Load(Barcode level, Barcode loadingScreen)` | static |
| `PlayerMarker.OnPlayerSpawned(GameObject)` | patched by BoneLib |

Call `AssetSpawner.Spawn` yourself only when you need a parent transform or a spawn group; otherwise `HelperMethods.SpawnCrate` does it.

## Verified members: audio and UI

| Member | Notes |
|---|---|
| `Audio3dManager.Play2dOneShot(clip or clips, group, Nullable<float> volume, Nullable<float> pitch)` | static |
| `Audio3dManager.PlayAtPoint(clip or clips, position, group, float, float, Nullable<float>, Nullable<float>, Nullable<float>)` | static; use BoneLib's `Audio.PlayAtPoint` |
| `Audio3dManager.audio_Master`, `audio_Music`, `audio_SFX` | static `float` setters |
| `Audio3dManager.SetLowPassFilter(float)` | |
| `UIRig.Instance`, `UIRig.popUpMenu.preferencesPanelView` | the preferences panel |
| `PreferencesPanelView.pages`, `defaultPage`, `PAGESELECT(int)` | how BoneMenu injects its page |
| `TutorialRig.Instance.headTitles` | `HeadTitles` |
| `HeadTitles.CUSTOMDISPLAY(...)` | the popup behind BoneLib notifications |

Don't modify `PreferencesPanelView.pages` yourself: BoneMenu replaces that array, and a second mod resizing it can break the menu.

## Patch targets BoneLib already uses

Before writing a patch, check this list: a BoneLib event is safer than your own patch on the same method.

`RigManager.SwitchAvatar` / `OnDestroy` · `Gun.OnFire` · `Hand.AttachObject` / `DetachObject` · `Grip.OnAttachedToHand` / `OnDetachedFromHand` · `UIRig.Awake` · `AIBrain.OnDeath` / `OnResurrection` · `BehaviourBaseNav.KillStart` / `KillEnd` · `PlayerMarker.OnPlayerSpawned` · `Player_Health.TAKEDAMAGE` / `ApplyKillDamage` / `Death` / `LifeSavingDamgeDealt`

See the event table in [bonelib-api.md](bonelib-api.md).

## Recipes

**Load a level:**

```csharp
SceneStreamer.Load(
    new Barcode(CommonBarcodes.Maps.BLHub),
    new Barcode(CommonBarcodes.Maps.LoadDefault));
```

**Change avatar:**

```csharp
Player.RigManager.SwapAvatarCrate(new Barcode(CommonBarcodes.Avatars.Strong), true, (Il2CppSystem.Action<bool>)null);
```

It returns a `UniTask<bool>`, so the project also needs a reference to `Il2CppUniTask.dll`. The meaning of the `bool` argument is not verified here; check the parameter name in the proxy.

**Refill ammo:**

```csharp
AmmoInventory inv = AmmoInventory.Instance;
if (inv != null) inv.AddCartridge(inv.mediumAmmoGroup, 500);
```

**Damage an NPC:**

```csharp
AIBrain brain = target.GetComponentInParent<AIBrain>();
if (brain != null) brain.DealDamage(50f);
```

**Know the current level at any time:**

```csharp
string title = SceneStreamer.Session.Level.Title;
```

More complete examples: [recipes.md](recipes.md).

## Content model and barcodes

This is the short version. Making pallets, crates and data cards in Unity is covered by the `bonelab-marrow-sdk` skill.

A **pallet** is a mod package. It holds **crates** (spawnable, avatar, level) and **data cards** (BoneTags, Mono Discs, ...). Each has a unique **barcode** string, which is how code refers to it. Modded content uses barcodes like `Author.PalletName.Spawnable.ItemName`; vanilla ones are in [barcodes.md](barcodes.md). A barcode only resolves if that pallet is installed, and only after the Asset Warehouse is ready.

## Exploring unknown classes

Not verified here: controller buttons and sticks (on `BaseController`), player health values, force and movement tuning on `PhysicsRig` / `RemapRig`, avatar stats, NPC AI state, inventory slots, magazines.

To find them:

1. Open the type you already hold in ILSpy and read its properties.
2. Search both `Il2CppSLZ.Marrow.dll` and `Assembly-CSharp.dll` for the noun you need.
3. Confirm at runtime by logging the value while you do the action in game:

```csharp
GameObject held = Player.GetObjectInHand(Player.RightHand);
if (held != null) LoggerInstance.Msg($"held: {held.name}");
```

Say plainly when your code depends on a name you could not check.
