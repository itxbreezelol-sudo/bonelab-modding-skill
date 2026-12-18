# Spawners, items and fixtures

From the official `Docs/Spawnables.md`, `Zones.md` and `CHANGELOG.md`, SDK 1.2.1.

## Contents
- What you can and can't do
- Place a Crate Spawner
- Manual spawning
- Spawners and Scene Chunks
- Features with no official page

## What you can and can't do

Spawnable crates are physical objects with at least one rigidbody, placed in a level by a **`CrateSpawner`** component. The BONELAB Content external pallet ([pallets-and-crates.md](pallets-and-crates.md)) gives you every vanilla spawnable, including weapons and enemy NPCs.

**Custom spawnables are not supported** by the public SDK, in every release so far. Community tools such as Marrow-ExtendedSDK fill gaps, but they are unofficial and can break whenever the SDK updates. Say that when a user asks to import their own gun or prop.

## Place a Crate Spawner

Turn on **Gizmos** in the Scene view, or you won't see spawners properly.

**Method 1: drag and drop.** Open the Asset Warehouse, find the crate (the search box at the top works across pallets), and drag it into the Scene view. Unity creates a GameObject with a `CrateSpawner` and the crate already set. If the item is a **fixture**, drag the fixture itself and not the spawnable crate for it, so it is fully set up.

**Method 2: the menu.** *GameObject → MarrowSDK → Crate Spawner*, then use the circle button next to *Spawnable Crate Reference* to pick the crate.

Then, with either method, make the spawner a **child of the zone that should spawn it**. That is the documented best practice. By default a spawner fires on its own when its linked zone is activated.

## Manual spawning

To stop a spawner firing automatically, set it to **Manual Mode** and trigger it from a Zone Event:

1. Select the spawner and tick *Manual Mode*.
2. Make a Zone Event with the activator you want (a tripwire for the Player, say) ([zones.md](zones.md)).
3. Under *On Zone Enter*, add the spawner and choose the method `SpawnSpawnable()`.

The spawner now fires only when the Zone Event is triggered, not when the player enters the zone the spawner sits in. A Zone Event can also list a *crate* as its activator. The docs' example is a zone that only activates when an MK18 Holosight enters it.

## Spawners and Scene Chunks

In a multi-scene level, a spawner inside a chunk scene despawns what it spawned the instant that chunk streams out, wherever the entity is, and spawns a new one when the chunk streams back in. A spawner in the **Root Persistent Scene** freezes its entities instead when their chunk is culled. Keep spawners in the root scene ([levels.md](levels.md)).

## Features with no official page

The changelog lists these, but the public docs have no how-to for them. Don't invent field names or steps. Look at the components under *Add Component → MarrowSDK* in the user's project, ask them what the inspector shows, and say the details are unverified.

| Feature | Added | What the changelog says |
|---|---|---|
| Fixtures | 1.2.0 | A data card representing spawnables pinned to the world. Backlot fixtures: buttons, switch, lever, slider, airlock door |
| Circuits and circuit nodes | 1.2.0 | The wiring that connects fixtures. Nodes: Add, Multiply, Remap, Value, FlipFlip (spelled that way in the changelog; check the real name in the component menu), Xor |
| `EntityPose` | 1.2.0 | A data card that holds pose data for an entity |
| `ImpactProperties`, `SurfaceDataCard`, `SurfaceDataPainter` | 1.1.0 | Physical properties on environment surfaces, and a tool to visualise and apply the data cards |
| `SpawnForce` | 1.1.0 | Initial force on a spawnable ("let those crablets fly") |
| `ZoneAggro` | 1.1.0 | A Zone Link Item that alerts enemies of the player |
