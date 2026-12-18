# Zones, events, level loading, music and ambience

From the official `Docs/Zones.md`, `ZoneLinks.md`, `ZoneEvents.md`, `ZoneLoadLevel.md`, `ZoneLinkItems.md`, `ZoneMusic.md`, `ZoneAmbience.md` and `UltEvents.md`, SDK 1.2.1.

## Contents
- What a zone is
- Activator tags
- Zone Links
- Zone Events
- Zone Load Level
- Music and ambience
- UltEvents

## What a zone is

A zone is a trigger volume. What it does depends on the components you add to it:

| Component | Does |
|---|---|
| **Zone Link** | Tracks the player and entities in its bounds and passes events to its linked neighbours |
| **Zone Events** | Runs actions (UltEvents) on enter and exit |
| **Zone Load Level** | Changes level when an activator enters |
| **Zone Link Items** (Zone Music, Zone Ambience, Zone Chunk Loader, `ZoneAggro`) | Listen to the Zone Link's events. The base class handles `OnEnter/Exit`, `OnPrimaryEnter/Exit` and `OnSecondaryEnter/Exit`, and isn't normally used on its own |

A **Primary** event is a valid activator, such as the player, entering or leaving the zone itself. Every zone linked to it then gets a **Secondary** event. This is what stops enemies and items popping in and out in front of the player.

## Activator tags

Zone Links, Zone Events and Zone Load Level all use **Activator Tags** as permissions. An activator is a BoneTag data card, a crate, or both, combined with AND or OR.

- **Zone Links default to the Player**, so enemies or items passing through do nothing.
- **Zone Events default to empty.** Set an activator or the zone never fires.
- A Zone Event with no BoneTags, the operator *AND* and an *MK18 Holosight* spawnable listed under Crates only fires when that item enters.
- A Zone Load Level with the Player as activator can send the player back to the BONELAB hub at the end of a boss fight.

## Zone Links

Click in the Scene view, press **Spacebar** for Unity's Overlays menu, and pick the **Zone Creation and Linking** overlay.

**Required practice: unique names.** Every zone with a Zone Link needs its own name. The tools name zones after the geometry that made them, which avoids duplicates.

**Best practice: Zone Inset.** The inset shrinks a new zone a little so it doesn't poke through walls and floors and trigger unintended enters and exits. Set it before creating zones.

Creating:

| Tool | Makes |
|---|---|
| *Geo Bounds* | One zone per selected piece of geometry, sized to its bounds |
| *Geo Dimensions* | One zone around all selected geometry |
| *Encapsulate Children* | One zone around each selected parent's child geometry |
| *Default Zone* | A 1×1×1 zone at the selected object, for use with the editing tools |

Editing (the overlay switches to Edit mode when a zone is selected):

| Tool | Does |
|---|---|
| *Fit to Neighbors* | Casts rays from the zone's transform and expands until it hits static geometry or a neighbouring Zone Link. Place the transform so the rays hit what should limit it |
| *Manual Collider* | Turns on Unity's usual collider editing |
| *Split by Axis* | Splits in half along an axis, leaving two zones |
| *Expand by Axis* | Grows along an axis until it hits geometry or a zone |
| *Reset Size by Axis* | Resets that axis to 1 m |

Linking:

- **Link by line of sight.** Zones the player can see from the current one should be linked, so nothing pops in or out. Remember the Nimbus Gun: the player can reach odd places and see further than you expect.
- Linking changes to **Link mode** with handles: a zone shows its current links, with a handle to break each, and an *Add Link* handle on unlinked zones. With several zones selected, the handles add or remove links with all of them.
- *Add Links to Selected* links all the selected zones to each other and leaves other links alone. *Overwrite Links with Selected* replaces each selected zone's link list so they link only to each other.
- Toggle **Zonelab Mode** while linking: only zones are pickable in the Scene view, and unselected zones are outlined in yellow.

## Zone Events

*GameObject → MarrowSDK → Zone Event* creates a box-collider trigger with the Zone and Zone Events components. Three listeners:

| Listener | Fires |
|---|---|
| On Zone Enter | Every time a valid activator enters |
| On Zone Enter OneShot | Only the first valid entry; re-entering does nothing |
| On Zone Exit | When a valid activator leaves |

Each listener can run several actions. Examples from the docs:

- Call `SpawnSpawnable()` on a Crate Spawner set to Manual Mode ([spawners.md](spawners.md)).
- Enable a light for a "red alert" when a tripwire is crossed.
- Count down audibly, then play an explosion effect, enable a damage volume and apply a knockback force.
- Set a public value on a script, for example unlocking a door elsewhere.
- Force a configurable joint to break so a rickety bridge crumbles.

## Zone Load Level

Triggers a level change when a valid activator enters the collider volume.

- **Level**: any Level Crate in the Asset Warehouse.
- **Load Screen Level**: the area the player sees while loading. Keep it small, visually simple, low in assets and **walled in so the player can't fall**, and show some sign of progress. The external BONELAB Core pallet (available once your game install is set) includes the *Load Default* and *Load Mod* level crates for this.

## Music and ambience

Both are Zone Link Items. Select a Zone Link, open its **Zone Music and Ambience Utils** foldout and use the *Add* buttons: that creates the child with typical defaults. *Connect Orphaned Child* is for the rare case where a music or ambience component lost its Zone Link. Leave *Event Type* on **Primary** in most cases.

| | Zone Music | Zone Ambience |
|---|---|---|
| Clip fields | *Clip Main* (`.wav`, `.ogg`, `.mp3`) or a Mono Disc in *Track*; optional *Clip Intro* or *Intro Track* played the first time only | *Clip Main* or a Mono Disc in *Ambient Track* |
| Looping | Set under *Looping Options* | Always loops |
| Defaults | *Only Trigger Once*, *Play On Enter* | Plays until another ambience triggers, even after the player leaves |
| Extras | *Stop On Enter/Exit* | *Audio Reverb Data*; several templates ship with the SDK, from small metal rooms to big concrete ones |

- Custom Mono Discs: select the pallet in the Asset Warehouse and choose *Add Mono Disc*. The vanilla soundtrack is available as Mono Discs from the BONELAB Content pallet.
- Custom reverb: *Assets → Create → Stress Level Zero → Audio Reverb Data*. These are created in the pallet's root folder. Unity's own Reverb Zones become unnecessary.
- **Put music and ambience on every zone.** Listing the same track on other zones, with *Loop* on and no *Play/Stop* boxes ticked, keeps the track playing without a restart.
- For silence, add an ambience where you want it, give it a valid track and set *Volume* to 0.
- **Trigger Only Once also limits the stop options.** If *Zone On* plays music every visit but *Zone Off*, which stops it, has *Trigger Only Once* on, then later visits only stop it once and the music may play forever. Keep the two settings consistent.
- If nothing triggers other music and no music has *Stop On Enter/Exit*, the most recent music keeps playing after the player leaves the zone that started it.

## UltEvents

Zone Events are powered by UltEvents: persistent event callbacks you set up in the inspector, calling methods and setting properties on components without code. SDK 1.2.1 uses UltEvents 3. Full docs are at `https://kybernetik.com.au/ultevents/docs/`. The official page says BONELAB-specific examples are still to come, and community examples live in the Lava Gang Discord.

The call menu is long. Two tips from the docs: the properties for a component such as `UnityEngine.Light` also appear under *Selected GameObject and its Components → Light*, and under *Display Options → Base Types* ticking *Individual Sub Menus*, *Group Sub Menu* and *Group Root Type* shortens the list.

1.2.1 tightened what UltEvents may call for security. If an action does nothing in game, a restricted call is one possible reason; build the smallest possible test first before designing around one.
