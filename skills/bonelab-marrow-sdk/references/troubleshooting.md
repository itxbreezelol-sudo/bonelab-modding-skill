# Troubleshooting content mods

Each row pairs a symptom with a likely cause. Most come from the official docs and the SDK changelog; a few are reasoned from them and are labelled "likely". Avatar-specific problems are in [avatars.md](avatars.md). If the cause isn't here, check the live docs and say what you tried.

## Contents
- Install and setup
- Content doesn't appear in game
- Levels
- Spawners
- Zones and events
- Music and ambience
- Quest
- Console

## Install and setup

| Symptom | Likely cause | Fix |
|---|---|---|
| Marrow SDK missing from Package Manager | Not on *My Registries*, or a registry line mistyped | Re-add the SLZ scoped registry with the copy buttons ([project-setup.md](project-setup.md)) |
| *BONELAB Content* external pallet missing | Game install not found | Set it in the Getting Started window's Game Install Locator |
| Project setting changed on its own | Marrow Project Validation | Accept the rule; it runs automatically |
| Skybox renders black, or layers look missing, or a spawner's title won't change | An SDK older than 1.1.0 | Update the SDK |

## Content doesn't appear in game

| Symptom | Likely cause | Fix |
|---|---|---|
| Nothing from the pallet is listed | Copied to the game folder, or into the wrong place | Use the content `Mods` folder under `LocalLow` (PC) or the app's `files\Mods` (Quest), and copy the whole `AuthorName.PalletName` folder |
| New content or changes not showing | Old pallet still installed, not repacked, or no reload | Repack, copy again, then `aw.reload` or restart |
| Avatar not in the list | Avatar menu locked in the save | Unlock it, or enable developer tools |
| Works on PC, not Quest | PC pack on Quest | Pack for Quest; it is a separate pack |
| Content that depends on another pallet is incomplete | That pallet isn't installed | Install the dependency; state it in the listing |

## Levels

| Symptom | Likely cause | Fix |
|---|---|---|
| Player spawns in the wrong place or in the void | No Player Marker, more than one, or the marker is in the wrong spot | Exactly one, positioned where the player should start |
| Player falls through the world | No colliders on the geometry | Add colliders ([levels.md](levels.md)) |
| Lighting looks flat or wrong | Probes or fog not set up | Start from the Marrow Scene Template defaults, or try the experimental Level Utilities window |
| Player falls out of the loading screen | Load screen level isn't walled in | Use a small walled level; *Load Default* and *Load Mod* from the BONELAB Core pallet are made for this |

## Spawners

| Symptom | Likely cause | Fix |
|---|---|---|
| Enemy or item never appears | Spawner isn't a child of a linked zone, or Manual Mode is on with nothing calling `SpawnSpawnable()` | Reparent it under the zone, or wire a Zone Event |
| Spawner invisible in Scene view | Gizmos off | Turn on Gizmos |
| Fixture doesn't work | The spawnable crate was dragged in instead of the fixture | Drag the fixture itself from the Asset Warehouse |
| Enemies vanish suddenly in a chunked level | The spawner is in a chunk scene | Move it to the Root Persistent Scene ([spawners.md](spawners.md)) |
| Wanted a custom item | Custom spawnables are unsupported | Use vanilla items, or say that unofficial tools carry risk |

## Zones and events

| Symptom | Likely cause | Fix |
|---|---|---|
| Zone Event never fires | Activator is empty (the Zone Event default) | Add the Player BoneTag or a crate as an activator |
| Items and enemies pop in or out | Zones not linked by line of sight | Add links, remembering the Nimbus Gun |
| Zone triggers when the player is near a wall | Zone pokes through geometry | Use Zone Inset, or *Fit to Neighbors* |
| Two zones confuse each other | Duplicate zone names | Rename them |
| An UltEvent action does nothing | Possibly a call restricted since 1.2.1, or the method isn't exposed | Test the smallest action first (enable an object, play a sound) |
| Existing zones don't load chunks | They predate the Scene Chunk | Add a Zone Chunk Loader by hand to each ([levels.md](levels.md)) |

## Music and ambience

| Symptom | Likely cause | Fix |
|---|---|---|
| Music never stops, or plays again forever | *Trigger Only Once* is on for the stop zone but off for the play zone | Make the settings consistent ([zones.md](zones.md)) |
| Music restarts at every zone | The tracks differ, or *Play On Enter* resets it | List the same track with Loop on and no Play/Stop boxes ticked |
| Ambience can't be turned off | Ambience loops until another one triggers | Add an ambience with a valid track and volume 0 |
| Reverb zones do nothing | Unity Reverb Zones aren't used | Use *Audio Reverb Data* on a Zone Ambience |

## Quest

| Symptom | Likely cause | Fix |
|---|---|---|
| Can't see the headset's folders | *Allow Files* not accepted | Accept the prompt in the headset every time it's plugged in |
| Pack for Quest won't build | Android modules missing in Unity | Install Android SDK, NDK and OpenJDK ([project-setup.md](project-setup.md)) |
| Heavy content stutters | Too many triangles, materials or large textures | Reduce them; the docs set no limit, so test on the headset |

## Console

| Symptom | Likely cause | Fix |
|---|---|---|
| DevMode window won't connect | Wrong scheme or address, or Developer Mode is off in game | Address must start with `ws://`; check Mods → Settings → Developer Mode |
| Can't connect to the Quest | Wrong headset IP, or the app isn't foregrounded | Read the IP in the headset's Wi-Fi advanced settings; keep the game in front |
| `aw.reload` loads nothing new | Not repacked or not copied first | Pack, copy, then reload |
| `assetwarehouse.load` or `reload` misbehaves | SDK older than 1.2.1 | Update the SDK |
