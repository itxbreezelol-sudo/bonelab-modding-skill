# Marrow SDK (content mods)

Summarised from the official docs at github.com/StressLevelZero/MarrowSDK (`Docs/` and `CHANGELOG.md`), SDK 1.2.1. The SDK is for **content**: levels, avatars, data cards. It does not compile C# into the game; for behaviour you need a code mod, or UltEvents inside the content. Fetch the live docs before relying on details.

## Contents
- Project setup
- Pallets, crates, data cards
- Spawnables and Crate Spawners
- Levels
- Zones, zone links, zone events, level loading
- Music and ambience
- Scene Chunks
- What recent SDK versions added
- Packing and installing
- Sharing and mod repositories
- Developer mode console
- UltEvents
- Avatars
- Code mods and content together
- Doc links

## Project setup

1. Install Unity Hub, then Unity **2021.3.16f1** (`unityhub://2021.3.16f1`) with *Android Build Support* (including *Android SDK & NDK Tools* and *OpenJDK*) and *Windows Build Support (IL2CPP)*.
2. Create a new **3D Core** project. Not 3D (URP).
3. *Window → Package Manager → gear → Advanced Project Settings* → add a scoped registry:
   - Name: `SLZ`
   - URL: `https://registry.stresslevelzero.com`
   - Scopes: `com.stresslevelzero`, `com.unity.render-pipelines`, `com.unity.shadergraph`
4. In Package Manager choose *My Registries* and install **Marrow SDK** (it brings all three SLZ packages).
5. The *Getting Started* window detects your BONELAB install and adds the external **BONELAB Content** pallet.

Only SLZ-URP compatible shaders render correctly in game.

## Pallets, crates, data cards

Open the **Asset Warehouse** (toolbar button, or *Stress Level Zero → Asset Warehouse*) → *Create Pallet+* → title and author → add crates from the pallet's inspector.

| Item | Is |
|---|---|
| Level crate | A Unity scene (or several) |
| Spawnable crate | Physical object with at least one rigidbody |
| Avatar crate | Rigged humanoid player model |
| BoneTag data card | A reference to the player or items, used by zones |
| Mono Disc data card | A music or ambience track |

**External pallets** let a project refer to content it doesn't contain, such as vanilla items, without copying the files. The pallet then depends on them.

## Spawnables and Crate Spawners

The public SDK does **not** support creating custom spawnables. You place existing ones with a `CrateSpawner`. Community tools such as Marrow-ExtendedSDK fill gaps but are unofficial and can break on SDK updates.

Two ways to add one:

1. Drag the crate from the Asset Warehouse into the Scene view. For fixtures, drag the fixture itself.
2. *GameObject → MarrowSDK → Crate Spawner*, then pick the *Spawnable Crate Reference*.

Then make the spawner a **child of the zone** that should spawn it. Turn on Gizmos to see spawners. For manual spawning, set *Manual Mode* and call `SpawnSpawnable()` from a Zone Event.

## Levels

*Create Level Crate* with defaults generates a scene from the Marrow Scene Template with lighting, light probes, reflection probes, zones, baked volumetric fog and the Player Marker. *Custom Scene* uses your own `.unity` file.

- Each level needs exactly one **Player Marker**; only its position is used as the spawn point.
- Build geometry in Blender or with ProBuilder, and give it colliders.
- Small arenas work as one scene; large campaigns should use Scene Chunks.

Build order that avoids rework:

1. Blockout with primitives, and check scale in the headset early.
2. Colliders.
3. Player Marker.
4. Zones and links.
5. Crate Spawners.
6. Lighting and probes, then bake.
7. Music, ambience, events.
8. Pack and test on each target platform.

## Zones, zone links, zone events, level loading

A zone is a trigger volume. What it does depends on the components added.

**Zone Link** tracks the player and entities and passes events to linked neighbours. Entering a zone is a *Primary* event for it and a *Secondary* one for linked zones, which keeps enemies and items from popping in and out in view.

- Create with the *Zone Creation and Linking* overlay (spacebar in the Scene view). Tools: *Geo Bounds* (one zone per selected piece), *Geo Dimensions* (one around all), *Encapsulate Children*, *Default Zone* (1×1×1).
- Edit with *Fit to Neighbors*, *Manual Collider*, *Split by Axis*, *Expand by Axis*, *Reset Size*.
- Names must be unique. Use *Zone Inset* so volumes don't poke through walls.
- Link zones by **line of sight**, remembering the Nimbus Gun lets the player reach odd places.
- *Zonelab Mode* makes only zones pickable while linking.

**Zone Event** (*GameObject → MarrowSDK → Zone Event*) runs UltEvents:

| Listener | When |
|---|---|
| On Zone Enter | Every valid entry |
| On Zone Enter OneShot | First valid entry only |
| On Zone Exit | A valid activator leaves |

Examples: spawn from a manual Crate Spawner, switch on an alarm light, start a countdown and explosion, unlock a door, break a joint.

**Zone Load Level** changes level when an activator enters. Set the destination level and a load-screen level; the external BONELAB Core pallet provides *Load Default* and *Load Mod*. Keep your own load screen small and walled so the player can't fall.

**Activators** are BoneTags and/or crates combined with AND/OR. Zone Links default to the Player; **Zone Events default to empty**, so set one or nothing triggers.

## Music and ambience

Both are Zone Link Items; add them from the Zone Link's *Zone Music and Ambience Utils* foldout.

| | Zone Music | Zone Ambience |
|---|---|---|
| Clip fields | *Clip Main* or a Mono Disc *Track*; optional intro | *Clip Main* or *Ambient Track* |
| Looping | Set under *Looping Options* | Always loops |
| Defaults | *Only Trigger Once*, *Play On Enter* | Plays until another ambience triggers |
| Extras | Stop on enter/exit | *Audio Reverb Data* presets (replaces Unity Reverb Zones) |

- Put music and ambience on every zone; listing the same track keeps it playing without a restart.
- For silence, add an ambience with a valid track and volume 0.
- *Trigger Only Once* also limits stop actions, which can leave music playing forever on a second visit.

Custom reverb: *Assets → Create → Stress Level Zero → Audio Reverb Data*.

## Scene Chunks

Enable *Multi Scene* on the level crate to stream parts of a level.

| Put in | Contents |
|---|---|
| Root persistent scene (always loaded) | Player Marker, Scene Chunks, Zones, music and ambience, Crate Spawners, sky, directional light, light probes, post processing |
| Chunk scenes | Static geometry, baked lights, reflection probes, reverb, volumetrics |

- **Zone Culler** lists on a chunk say where it is culled; **Zone Chunk Loaders** say which chunks load while a zone is active. Include everything in line of sight.
- A spawner inside a chunk scene despawns its entity when the chunk unloads and respawns it on reload. Spawners in the persistent scene freeze their entities instead. Keep spawners in the persistent scene.

## What recent SDK versions added

| Version | Added |
|---|---|
| 1.2.1 | UltEvents 3 with field access, helper and data-holder scripts, security fixes; fixed `assetwarehouse.load` / `reload` |
| 1.2.0 | Fixtures (buttons, switch, lever, slider, airlock door), EntityPose, Circuits and circuit nodes, drag and drop from the warehouse |
| 1.1.0 | ImpactProperties and SurfaceDataCard, ZoneAggro, SpawnForce, level utilities for probes and volumetrics |

Custom spawnables remain listed as unsupported.

## Packing and installing

Select the pallet → *Pack Pallet* → *Pack for PC* or *Pack for Quest*. Output is a folder named `Author.PalletName`. After a PC pack, the inspector offers *Install for BONELAB on PC*.

| Platform | Copy the folder to |
|---|---|
| PC | `%USERPROFILE%\AppData\LocalLow\Stress Level Zero\BONELAB\Mods` |
| Quest | `Android/data/com.StressLevelZero.BONELAB/files/Mods` |

```powershell
adb push .\Author.PalletName /sdcard/Android/data/com.StressLevelZero.BONELAB/files/Mods/
```

These are **not** the game-directory `Mods` folder where code DLLs go. In game, hold B (or Y) for the menu: *Levels*, *Avatars*, or the Utility Gun for spawnables.

## Sharing and mod repositories

To share, zip the `Author.PalletName` folder itself, keeping its structure, and upload it (mod.io is the common host). Pack separately for PC and Quest.

A **mod repository** is a name, description and list of mods, each with per-platform targets (`pc`, `oculus-quest`). Make one with *Stress Level Zero → Marrow → Mod Repository Editor*. Players add URLs, one per line, to `repositories.txt` in the `BONELAB` folder that holds `Mods` (LocalLow on PC, the app's `files` folder on Quest), or with `repo.add` in the console; then reopen the mod menu and check *Mods → Settings → Repos*.

## Developer mode console

Enable in game: *Mods → Settings → Developer Mode*. It starts a **local** WebSocket server.

- PC: `ws://127.0.0.1:50152/console`
- Quest: `ws://<headset IP>:50152/console` (headset Wi-Fi settings → Advanced)

In Unity: *Stress Level Zero → Void Tools → DevMode* → Connect. The address must start with `ws://`.

| Command | Does |
|---|---|
| `assetwarehouse.reload` / `aw.reload` | Reload pallets (repack and copy first) |
| `level.reload` | Reload the current level |
| `repo.add <url>`, `repo.del <url>`, `repo.delete <url>`, `repo.list` | Manage repositories |
| `volume master\|music\|sfx <n>` | Get or set volume |
| `help` | List commands |

Turn it off when you are not developing, since anyone on the network could reach the Quest server.

## UltEvents

UltEvents lets inspector events call methods and set properties on components without code, and is how Zone Events act. Full docs: kybernetik.com.au/ultevents. SDK 1.2.1 uses UltEvents 3.

## Avatars

Full walkthrough, troubleshooting and the code side: [avatars.md](avatars.md).

## Code mods and content together

A content pallet can't run your C#, but a code mod can use a pallet:

- Spawn pallet items by barcode with `HelperMethods.SpawnCrate`.
- React to your level with `Hooking.OnLevelLoaded` and compare `info.barcode`.
- Declare the dependency in your README; the code mod must cope when the pallet is missing.

```csharp
Hooking.OnLevelLoaded += info =>
{
    if (info.barcode != "Author.PalletName.Level.MyArena") return;
    LoggerInstance.Msg("My arena loaded");
};
```

Read the real barcode from the crate's inspector.

## Doc links

Base: `https://github.com/StressLevelZero/MarrowSDK/blob/main/Docs/`
`ProjectSetup.md` · `PalletsAndCrates.md` · `Spawnables.md` · `Avatars.md` · `AvatarScript.md` · `Levels.md` · `SceneChunks.md` · `Zones.md` · `ZoneLinks.md` · `ZoneEvents.md` · `ZoneLoadLevel.md` · `ZoneLinkItems.md` · `ZoneMusic.md` · `ZoneAmbience.md` · `PlayerMarker.md` · `BoneTags.md` · `MonoDiscs.md` · `BuildPallet.md` · `SharingPackedContent.md` · `ModRepositories.md` · `DeveloperMode.md` · `UltEvents.md`
