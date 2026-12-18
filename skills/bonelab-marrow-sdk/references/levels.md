# Levels and Scene Chunks

From the official `Docs/Levels.md`, `PalletsAndCrates.md`, `PlayerMarker.md`, `SceneChunks.md` and `CHANGELOG.md`, SDK 1.2.1.

## Contents
- Create a level crate
- The Player Marker
- Geometry and colliders
- Build order
- Single scene or Scene Chunks
- Scene Chunks in detail
- Learning resources

## Create a level crate

Select your working pallet in the Asset Warehouse, click **Create Level Crate** in its inspector and set the **Level Title**.

- **Defaults** generate a scene from the Marrow Scene Template: lighting, light probes, reflection probes, zones, baked volumetric fog and a Player Marker. This is the best starting point.
- **Custom Scene** in the drop-down lets you use your own `.unity` file instead, and then you set the *Scene* field.
- **Multi Scene** (in the crate's inspector afterwards) turns on Scene Chunk streaming.

An experimental **Level Utilities** window (added in 1.1.0) can create reflection probes, light probes and volumetrics for you. Check the results; the tool is marked experimental.

A level's mood comes mostly from its lighting, music and ambience. Zone Music and Zone Ambience are Zone Link Items ([zones.md](zones.md)); use *Audio Reverb Data* from Zone Ambience instead of Unity's Reverb Zones.

## The Player Marker

Every level needs **exactly one**. It sets where the player spawns, and only the position of its Transform is used.

1. *GameObject → Create Empty*.
2. Add the **Player Marker** component.
3. Move it to the spawn position.

## Geometry and colliders

Build geometry in Blender or any 3D tool, or directly in Unity with ProBuilder, and give it **colliders**. Without them the player falls through. SLZ's own video series covers Blender geometry and colliders, and there are primer videos for Blender and for ProBuilder (links under Learning resources).

Check scale in the headset early, since a level that looks right on a monitor can feel wrong in VR.

## Build order

A sequence that avoids rework:

1. Blockout with primitives, and check scale in the headset.
2. Colliders.
3. Player Marker.
4. Zones and zone links ([zones.md](zones.md)).
5. Crate Spawners ([spawners.md](spawners.md)).
6. Lighting and probes, then bake.
7. Music, ambience and zone events.
8. Pack and test on each target platform ([packing-and-sharing.md](packing-and-sharing.md)).

## Single scene or Scene Chunks

Arena-style or small levels work fine as **one scene**. SLZ's own Big Anomaly, Street Puncher and Sprint Bridge are single-scene levels. A campaign-style level with large amounts of detail over a big area should use **Scene Chunks**, which stream additive scenes in and out around the player for better fidelity and performance. Ascent is a Multi Scene level. The docs call Scene Chunks an advanced topic that may need experimentation.

## Scene Chunks in detail

Turn on **Multi Scene** on the level crate. The level is then split into:

| Put in | Contents |
|---|---|
| **Root Persistent Scene** (always loaded) | Player Marker, Scene Chunks, Zones, Zone Music and Ambience, Crate Spawners, post processing, the sky, the directional light, light probes, anything globally visible |
| **Chunk scenes** (additive, streamed) | Static geometry, baked lights, reflection probes, reverb, baked volumetrics |

How the pieces fit:

- A **Scene Chunk** has a *Scene Layers* list holding its scene or scenes.
- **Zone Cullers**, listed on the Scene Chunk, say which areas are culled when that chunk streams out. Entities tracked by those zones are frozen, and geometry and lighting are hidden.
- A **Zone Chunk Loader** on a zone lists the chunks that should be loaded while that zone is active. Include the zone's own chunk and every chunk in line of sight, so neighbours load before the player sees them.
- Once a Scene Chunk exists in the level, the zone creation tools add a Zone Chunk Loader to every **new** zone. Zones you made earlier need one added by hand.
- Selecting a Scene Chunk shows a contextual overlay at the lower right of the Scene view; its **Add/Rem ZoneCullers** toggle gives handles for adding cullers quickly.
- With a Zone Chunk Loader selected, lock the inspector and use the component's buttons to **Add** to or **Overwrite** its Chunks list.
- Light probe data is shared across scenes that are baked together, so probe groups spread over scenes still aggregate.
- The system is aggressive: even an object's physics state is frozen and stored when it streams out.

**Spawner placement decides what happens to enemies and items:**

| Spawner lives in | When its chunk is culled | When the chunk streams back in |
|---|---|---|
| A chunk scene | Its spawned entity is despawned at once, wherever it is in the level | A new entity spawns |
| The Root Persistent Scene | The entity is frozen. If it has already moved into another chunk it stays active | Resumes |

This is why enemies "suddenly disappear" in chunked levels: keep spawners in the root scene.

## Learning resources

All linked from the official docs:

- SLZ level designer HappyGoCrazee's *Best Practices for Level Creation* on mod.io: `https://mod.io/g/bonelab/r/best-practices-for-level-creation`
- The Zone tutorial video playlist and the Workflow Recommendations and Blender Geometry and Colliders videos, both linked from `Docs/Levels.md`.
- The Blender Primer and ProBuilder Primer videos for people new to level building (same page).
- Scene Chunks tutorial video, linked from `Docs/SceneChunks.md`.
