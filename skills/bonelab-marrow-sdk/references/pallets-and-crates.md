# Pallets, crates and data cards

From the official `Docs/PalletsAndCrates.md`, `BoneTags.md`, `MonoDiscs.md` and `Spawnables.md`, SDK 1.2.1.

## Contents
- The structure
- Create a pallet
- Crates
- Data cards
- External pallets and dependencies
- Barcodes
- Using your pallet from code

## The structure

Marrow content is organised into **pallets**. A pallet holds one or more **crates** (the physical content) and any number of **data cards** (digital content). A pallet is the unit you pack, install and share.

| Item | Is |
|---|---|
| Level crate | A Unity scene, or several (see [levels.md](levels.md)) |
| Spawnable crate | A physical object with at least one rigidbody: a weapon, an NPC, a destructible box |
| Avatar crate | A rigged humanoid player model ([avatars.md](avatars.md)) |
| BoneTag data card | A reference to the player or to items, used by zone activators and to organise crates |
| Mono Disc data card | A reference to a music or ambience track |

## Create a pallet

Open the Asset Warehouse (the upper-left toolbar button, or *Stress Level Zero → Asset Warehouse*), click **Create Pallet+**, fill in **Pallet Title** and **Pallet Author**, then **Create**. Do this first when starting a project. Then select the pallet and use its inspector to add crates (*Create Level Crate*, *Add Crate*) and data cards.

Barcodes and the packed folder name both contain the author and the pallet name, so choose them before anyone installs your content.

## Crates

Each crate holds exactly one object. In the pallet's inspector:

- **Level:** *Create Level Crate*, set the title. Defaults generate a scene from the Marrow Scene Template. *Custom Scene* uses your own `.unity` file.
- **Avatar:** *Add Crate*, choose **Avatar Crate**, give a title, set the prefab as the Asset Reference, then *Generate Packed Assets* for the menu preview.
- **Spawnable:** you place existing ones with a Crate Spawner; the public SDK can't make new ones ([spawners.md](spawners.md)).

## Data cards

- **BoneTag:** a reference to things like the Player, which is the default activator for a Zone Link. Custom BoneTags are added to the Asset Warehouse from the pallet's inspector. Zones read them as activators ([zones.md](zones.md)).
- **Mono Disc:** a track for Zone Music or Zone Ambience. Custom Mono Discs are added the same way. The BONELAB Content pallet already has the whole soundtrack.

## External pallets and dependencies

An **external pallet** lets a project refer to another pallet's content as a dependency without containing the files. The BONELAB Content pallet is the usual one: it gives your levels the vanilla spawnables, avatars and sounds. Add others with the **Add Pallet Dependency** button on your pallet. Your pallet then depends on them, so anyone installing it needs them too.

If a pallet you depend on isn't installed in game, its content is simply missing. Say so in your description.

## Barcodes

Every crate and data card has a unique **barcode** string, and that is how code and other pallets refer to it. Content from a pallet made in the SDK looks like `Author.PalletName.Spawnable.ItemName` or `Author.PalletName.Level.MyArena`. A barcode resolves only while its pallet is installed, and only after the Asset Warehouse is ready. Copy the exact string from the crate's inspector instead of typing it. Vanilla barcodes are in the `bonelab-code-mods` skill's `references/barcodes.md`.

## Using your pallet from code

A pallet cannot run your C#, but a code mod can use it: spawn its items by barcode, detect its levels and avatars, and cope when it's missing. That is code-mod work. **If a skill named `bonelab-code-mods` appears in your available skills, load it with the Skill tool.** The short version: `HelperMethods.SpawnCrate(barcode, position, Quaternion.identity, Vector3.one)` spawns an item (pass rotation and scale explicitly: the C# defaults are all zero and give an invisible item), and `Hooking.OnLevelLoaded` hands over `info.barcode` for your level. Declare the pallet as a dependency in the mod's README.
