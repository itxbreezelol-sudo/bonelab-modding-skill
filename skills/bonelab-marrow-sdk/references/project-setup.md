# Project setup

From the official `Docs/ProjectSetup.md`, `Docs/Home.md` and `CHANGELOG.md`, SDK 1.2.1. Fetch the live pages if the user's SDK is newer.

## Contents
- Requirements
- Steps
- First launch and the game install
- Project validation
- What each SDK version added
- Moving an old project to the current SDK
- Setup problems

## Requirements

- **Unity Hub**, then Unity **2021.3.16f1**. The link `unityhub://2021.3.16f1` opens it straight in Hub.
- Modules, all three: *Android Build Support* with its sub-items *Android SDK & NDK Tools* and *OpenJDK*, and *Windows Build Support (IL2CPP)*. Quest packs are built with the Android module.
- Basic Unity knowledge.
- A copy of BONELAB on the same machine, so the SDK can find it and offer the vanilla content.

Only **SLZ-URP compatible shaders** render properly in game.

## Steps

1. Create a new project with the **3D Core** template. Do not choose 3D (URP); the docs call this out as a change from older SDK versions, and many old guides still say URP.
2. *Window → Package Manager → gear icon → Advanced Project Settings*, then add a scoped registry. Use the copy button next to each line in the official page, since typing them is where mistakes happen.

   | Field | Value |
   |---|---|
   | Name | `SLZ` |
   | URL | `https://registry.stresslevelzero.com` |
   | Scopes | `com.stresslevelzero`, `com.unity.render-pipelines`, `com.unity.shadergraph` (three separate entries) |

3. Save. In Package Manager switch the list to **My Registries**, pick **Marrow SDK** under Stress Level Zero, and install. It brings in all three SLZ packages and takes a while. No manual verification step is needed afterwards.

Official video guides exist for setup and for the Getting Started window; links are on `Docs/Home.md`.

## First launch and the game install

Until you have created a pallet, the editor shows a **Getting Started** window. It checks that the SDK found your BONELAB install folder on its own. If it didn't, the **Game Install Locator** in that window offers several ways to point at it.

Once the install is set, the Asset Warehouse gets two **external pallets**:

- **BONELAB Content**: every vanilla level, avatar and spawnable, plus the full soundtrack and several ambient sounds as Mono Discs. Use them in your own levels without copying files.
- The Zone Load Level page also names an external **BONELAB Core** pallet with the *Load Default* and *Load Mod* level crates, used as loading screens ([zones.md](zones.md)). The docs don't say whether it is separate from BONELAB Content, so look in the Asset Warehouse.

The Asset Warehouse button is in the upper left of the Unity window, or *Stress Level Zero → Asset Warehouse*. A working flow from there: create a pallet, select it, add a Level Crate ([levels.md](levels.md)).

## Project validation

**Marrow Project Validation** runs on its own; it is no longer a manual step. The changelog lists rules for URP quality settings, shader import, normal map encoding and lightmap encoding. If a project setting changes by itself, this is the likely reason. Fixing the reported setting is better than fighting it.

The SDK also sets the project's layers to the Marrow layers (fixed in 1.1.0).

## What each SDK version added

| Version | Added |
|---|---|
| 0.6.0 | Zones and Zone Links, Zone Events, Zone Load Level, Zone Music and Ambience, Zone Chunk Loader, Zone Culler, Scene Chunks, data cards (BoneTag, MonoDisc), pallet dependencies, `CrateSpawner` (replaces `SpawnableCratePlacer`), the Zone Creation and Linking overlay, `AudioReverbData` (use instead of Unity Reverb Zones), the Asset Warehouse Reload button, the Getting Started window, scoped-registry install, Unity 2021.3.16f1 |
| 1.1.0 | `ImpactProperties`, `SurfaceDataCard` and `SurfaceDataPainter`, `ZoneAggro`, `SpawnForce`, an experimental Level Utilities window for reflection probes, light probes and volumetrics, a better pallet inspector; fixed black skybox, project layers and the `CrateSpawner` title |
| 1.2.0 | Fixtures (Backlot buttons, switch, lever, slider, airlock door), `EntityPose`, Circuits and circuit nodes, drag and drop from the Asset Warehouse into the scene |
| 1.2.1 | UltEvents 3 (field access, helper scripts, data holders, `InvokeIf`), security fixes to UltEvents, fixed the `assetwarehouse.load` and `reload` console commands, fixed the SampleScene GUID reference |

The changelog lists **custom spawnables as unsupported** as a known issue through 1.2.0, and `Docs/Spawnables.md` still says so for 1.2.1.

## Moving an old project to the current SDK

The 0.6.0 notes say to remove all existing SDK and URP packages in Package Manager before installing through the scoped registry, and to delete external pallets that were imported by hand. External pallets are now added to the pallet with the **Add Pallet Dependency** button. If the project still uses the old 3D (URP) template and Unity 2021.3.5f1, a fresh 3D Core project with the assets moved across is probably the cleanest fix. That is a suggestion, not something the docs state.

## Setup problems

| Symptom | Fix |
|---|---|
| Marrow SDK isn't in Package Manager | The list isn't set to *My Registries*, or a registry line has a typo; re-paste with the copy buttons |
| *BONELAB Content* pallet is missing | The game install wasn't found; set it again in the Getting Started window's Game Install Locator |
| Materials render wrong | The shader isn't SLZ-URP compatible |
| Quest pack fails to build | The Android modules (SDK, NDK, OpenJDK) weren't installed with this Unity version |
| Settings changed on their own | Project Validation applying its rules |
