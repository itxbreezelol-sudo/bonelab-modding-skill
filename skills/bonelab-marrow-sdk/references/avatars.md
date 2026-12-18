# Making avatars

Building a BONELAB avatar in Unity with the Marrow SDK. Official sources: `Docs/Avatars.md`, `Docs/AvatarScript.md` and the screenshots under `Docs/Images/Avatar/`, SDK 1.2.1. Controlling avatars from a C# mod is covered by the `bonelab-code-mods` skill.

## Contents
- Tools and project
- Model requirements and Blender prep
- Unity import settings (exact)
- Materials
- Prefab and Avatar component (every field)
- Stats and size
- Custom sounds
- Crate, pack, install, test
- Common problems
- Abilities
- Sources

## Tools and project

- Unity **2021.3.16f1** with Android Build Support (SDK, NDK, OpenJDK) and Windows Build Support (IL2CPP).
- A **3D Core** project (not URP template), SLZ scoped registry, Marrow SDK package. Steps: [project-setup.md](project-setup.md).
- Blender (or Maya) for rig fixes.
- BONELAB installed, so the SDK can find the *BONELAB Content* pallet.

Guides from 2022 say to use a URP project, Unity 2021.3.5f1 and git package URLs. That is outdated.

## Model requirements and Blender prep

- Humanoid rig (Unity Mecanim) in a **T-pose**.
- Two eye bones, **or** none plus an *Eye Center Override*.
- Every Mecanim bone is required, even ones Unity calls optional, **except** the ones the official pictures mark optional: upper chest, eyes, jaw, and the middle and little fingers.

In Blender:

1. Pose Mode: move the rig and confirm the mesh follows (weight paint).
2. Show bone axes: *Object Data Properties* (the armature's data tab) → *Axes* on, *Display As* **Octahedral**. Hand and finger axes must match the arm bones' convention, whatever your software's axis convention is. If the arm has +Z pointing down, the fingers and thumb should too; if +Y runs from shoulder to fingertips on the arm, it should on the hand and fingers. The thumb may be flexed out and turned a little, but its axes should still follow the rest. Inconsistent axes give mangled fingers in game, and can only be fixed in the 3D software, not in Unity.
3. Limbs more than 45° off a T-pose can come out sideways, and A-pose models are likely to have problems. If Blender doesn't open the model in a T-pose, rework the armature or use a T-pose tool.
4. Apply scale so everything can stay 1,1,1 in Unity. Unity copes with *small* scale changes, and only on the prefab root; large ones cause unexpected behaviour.
5. Hands with very unusual proportions look odd with BONELAB's hand poses.
6. Re-rig messy VRChat/game rips (Rigify, Mixamo). Extra chains such as ears or tails have been reported to crash on avatar switch (broken physics); remove them if that happens.
7. FBX export: *Apply Scaling* = `FBX All`, **uncheck** *Add Leaf Bones*.

## Unity import settings (exact)

One folder per FBX. In the FBX inspector:

**Model tab**

| Setting | Value |
|---|---|
| Scale Factor | 1 |
| Convert Units | On (turn off if the size is wrong against a 1 m cube) |
| Import BlendShapes | On |
| Sort Hierarchy By Name | On |
| Weld Vertices | On |
| Legacy Blend Shape Normals | On |
| Import Visibility, Cameras, Lights; Bake Axis Conversion; Preserve Hierarchy | Off |
| Mesh Compression | Low |
| Read/Write, Generate Colliders, Keep Quads, Swap UVs, Generate Lightmap UVs | Off |
| Optimize Mesh | Everything |
| Normals / Tangents | Import / Calculate Mikktspace |

**Rig tab:** Animation Type **Humanoid** · Avatar Definition *Create From This Model* · Skin Weights *Standard (4 Bones)* · Strip Bones on · Optimize Game Objects off. Use *Configure* to fix bone mapping by hand.

**Animation tab:** Import Constraints off · Import Animation off.

**Materials tab:** Material Creation Mode *None* (recommended), then assign your own.

## Materials

- Use SLZ or URP shaders, normally `Universal Render Pipeline/Lit`. Other shaders are the usual reason an avatar previews in the Body Mall but is invisible or won't activate.
- To extract embedded textures, set Location to *Use External Materials (Legacy)* and accept *Fix Now* for normal maps.
- Delete unused materials and textures; embedded ones bloat the build and add shader variants.
- Remove scripts left in VRChat, VRoid or SFM models.

## Prefab and Avatar component (every field)

1. Drag the FBX into the scene, reset the transform to 0,0,0, drag it back to Project as a **Prefab Variant**, open the prefab.
2. Edit the prefab. Scene-object changes need **Overrides → Apply**, because the crate only reads the prefab.
3. *Add Component* → **Avatar**.

| Field | Fill with |
|---|---|
| Avatar Animator | The prefab's Animator (required) |
| Eye Center Override | Empty child at the prefab root, between the eyes near the face surface. Required without eye bones |
| Eye Offset | Slide until the green dot (player viewpoint) is clear of the head mesh |
| Body Meshes | Body SkinnedMeshRenderers, at least one (required) |
| Head Meshes | Separate head/face renderers, so they can be hidden from your own view |
| Hair Meshes | Separate hair renderers |
| Sound Effects | See Custom sounds |
| Advanced → Marrow Bones: Wrist Left / Right | Required. The hand bones work if there are no wrist bones |
| Advanced → Neck 2, Scapula Left/Right, Carpal Left/Right | Optional extra bones for better deformation |
| Advanced → Twist Bones (upper arm, forearm, upper thigh, left/right) | Optional, if the rig has twist bones |

`Docs/AvatarScript.md` (still a stub) lists the required settings as the **Animator**, **Head Offset**, **Neck Radius** and **Eye Offset**, with *Eye Center Override* as an override. It also lists the "hourglass" chest values the gizmo should wrap around the chest, stomach and thighs: sternum, chest, waist and hips ellipse values in Z and negative Z, and chest, waist and hips ellipse X.

4. **Edit Body:** drag the gizmo dots until the ellipses hug the mesh, head to hips, arms and legs. The *Head Top* value marks the top of the head.
5. **Edit Soft Body:** adjust the breast soft-body handles if the model needs them.
6. A red dot in Scene view means a required bone, wrist field or eye override is missing.

The official `AvatarScript.md` is still a stub, so fields it doesn't explain are best learned from the screenshots and by testing.

## Stats and size

BONELAB derives stats from the avatar's proportions (the body gizmos); the SDK publishes no formula.

| Stat | Effect (community description) |
|---|---|
| Speed | Top running speed |
| Agility | Acceleration and turning |
| Strength (upper) | Holding and arm force |
| Strength (lower) | Legs, jump height |
| Vitality | Damage taken |
| Intelligence | No gameplay effect |
| Height, Mass | From the model and gizmos |

SLZ recommended about **1 to 4 m** tall (2022). Very small or large avatars may show no preview.

To set stats by hand, use a mod: [Avatar Extender](https://etithespir.it/bonelab/avatarextender/) (an *Avatar Stat Driver* component added in Unity; players need the mod, and in Fusion so does everyone including the host) or AvatarStatsLoader (players edit stats in a menu or JSON).

There is no official polygon or texture limit in these docs. For Quest, keep triangles, material count and texture sizes low and test on the headset.

## Custom sounds

Import `.wav`, `.ogg` or `.mp3`. *Create → MarrowSDK → Audio Variance Data*, one asset per event, several clips each so they vary. Assign them under **Sound Effects**:

Footstep Walk · Footstep Jog · High Fall On Feet · Jump Effort · Small Pain · Big Pain · Dying · Dead · Recovery

## Crate, pack, install, test

1. Asset Warehouse (*Stress Level Zero → Void Tools → Asset Warehouse*) → create or select your pallet.
2. *Add Crate* → **Avatar Crate** → title, and the prefab as Asset Reference.
3. *Generate Packed Assets* for the preview mesh.
4. *Pack Pallet* → PC and/or Quest. Quest needs its own pack.
5. Copy the `Author.PalletName` folder to the content `Mods` folder (paths and the Quest steps are in [packing-and-sharing.md](packing-and-sharing.md)).
6. In game, load a map other than the main menu, hold B or Y → *Avatars*. The avatar menu must be unlocked in your save, or developer tools enabled.
7. Check in game: fingers, eye height, clipping when looking down, arm reach, crouch, sounds. Repack, then `aw.reload` in the developer console.

Sharing is covered in [packing-and-sharing.md](packing-and-sharing.md). Before packing, apply every prefab override: only the prefab asset is read, not the object in your scene.

## Common problems

| Symptom | Fix |
|---|---|
| Fingers twisted or shredded | Bone axes inconsistent; fix in Blender and re-export |
| Arms or legs sideways | Rest pose too far from T-pose |
| Invisible, or won't switch to it | Unsupported shader; use URP Lit |
| No preview in the menu | Run Generate Packed Assets; check extreme size |
| Crash on switching to it | Extra or broken bones (ears, tails), bad scale |
| Red dot in Scene view | Missing required bone, wrist field or Eye Center Override |
| Camera inside the head | Increase Eye Offset |
| Changes don't show in game | Prefab overrides not applied, or old pallet still installed |
| BONELAB Content missing from External Pallets | Re-set the game install location in the SDK |
| Works on PC, not Quest | Pack for Quest; reduce polygons and textures |

## Abilities

An avatar is content: it cannot carry your C#. An ability comes from one of three places. None of the recipes here have been tried in game.

| Route | Players need | Can do | Limits |
|---|---|---|---|
| Stats | The avatar | Strength, speed, mass, size | Only what the avatar system has (see Stats and size) |
| UltEvents inside the avatar | The avatar (works on Quest) | What the game lets UltEvents call: toggle objects, sounds, particles | No custom code; some calls are restricted |
| A code mod that reads markers | The avatar and the mod | Anything a mod can do | PC, or Quest with LemonLoader |

**Stats only.** Running fast or hitting hard are avatar stats, set by the Avatar script in the SDK. No scripting.

**UltEvents inside the avatar.** UltEvents ships with the Marrow SDK. Put the effect (particle system, audio source, light) in a child object, add an UltEvents event source that fires when you want, and point it at `GameObject.SetActive`, `ParticleSystem.Play` or `AudioSource.Play`. **Not verified:** which event-source components BONELAB ships and runs on avatars, and which calls its security rules allow (1.2.1 tightened them). Build the smallest test first, a sound on one trigger, before designing around it. Community ability avatars break across game updates more often than plain ones.

**Markers for a code mod (authoring side).** The reliable route for real behaviour: add **empty child objects** to the avatar prefab with agreed names such as `Ability.Glow`, `Ability.InfiniteAmmo` or `Ability.Shockwave`, and a code mod looks for them on whatever avatar is worn. In Unity: right-click the avatar root, *Create Empty*, give it the exact name, leave it enabled, and pack. No scripts go into the pallet. The mod that reads them is in the `bonelab-code-mods` skill (`references/avatar-abilities.md`); load it if it is available.

**Multiplayer.** Other players run their own game, so these effects exist only for you. **If a skill named `bonelab-fusion-mods` appears in your available skills, load it** and use its `references/avatar-abilities.md` and `references/unity-sdk.md`: Fusion's `RPCEvent` components sync UltEvent abilities placed on the avatar without a code mod.

## Sources

- Official: github.com/StressLevelZero/MarrowSDK, `Docs/Avatars.md`, `Docs/AvatarScript.md`, `Docs/Images/Avatar/`. The docs also link a step-by-step custom avatar import video.
- Community: AvatarStatsLoader and Avatar Extender (stats), Road to VR, 26 Sep 2022 (stats and height), Steam guide 3535513513, July 2025, and 2869759914, 2022 (both flagged as removed by Steam; used only for gotchas).
