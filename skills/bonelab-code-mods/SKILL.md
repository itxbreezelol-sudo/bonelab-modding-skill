---
name: bonelab-code-mods
description: Write, build, debug and ship C# code mods for BONELAB (Patch 6, IL2CPP) using MelonLoader, BoneLib and the Marrow runtime, for PCVR and Quest. Includes verified BoneLib 3.2.2 API, BoneMenu, Harmony patching, spawnable barcodes, and a ready project template. Use this skill whenever the user mentions BONELAB or Bonelab mods, code mods, BoneLib, BoneMenu, MelonLoader or LemonLoader for BONELAB, Il2CppSLZ types, the Marrow runtime classes, barcodes, spawning things in BONELAB, or wants a mod that changes guns, avatars, NPCs, the player rig or anything else in that game, even if they never say "C#". For multiplayer (BONELAB Fusion) support, also use the bonelab-fusion-mods skill when it is available. For making levels, avatars or placed items in Unity with the Marrow SDK (pallets, crates, packing), use the bonelab-marrow-sdk skill instead.
---

# BONELAB C# code mods

A BONELAB code mod is a .NET 6 class library that MelonLoader loads into the game. The game is IL2CPP, so you call it through generated proxy assemblies (`Il2Cpp*`). BoneLib sits on top and gives you events, player references, spawning and the in-game menu.

Two kinds of "BONELAB mod" exist. Be sure which one the user means:

| Kind | Made with | Output | Read |
|---|---|---|---|
| **Code mod** (behaviour: menus, cheats, mechanics) | C# + MelonLoader | `.dll` in the game's `Mods` folder | most of this skill |
| **Content mod** (levels, avatars, placed items) | Unity + Marrow SDK | packed pallet in the LocalLow `Mods` folder | the `bonelab-marrow-sdk` skill, see [below](#content-mods-use-the-marrow-sdk-skill) |

## Where to look

| Task | Reference |
|---|---|
| Install tools, set up a project, build, package for Thunderstore | [setup-build.md](references/setup-build.md) |
| Mod entry point, IL2CPP rules, custom components, coroutines, Harmony | [melonloader-il2cpp.md](references/melonloader-il2cpp.md) |
| Events, player references, spawning, notifications, audio | [bonelib-api.md](references/bonelib-api.md) |
| In-game menu pages, toggles, sliders, dialogs | [bonemenu.md](references/bonemenu.md) |
| Complete example mods to copy (spawning, ammo, NPCs, gravity, avatars, levels, waves) | [recipes.md](references/recipes.md) |
| Abilities on avatars, with a mod that reads markers | [avatar-abilities.md](references/avatar-abilities.md) |
| Multiplayer with BONELAB Fusion | the `bonelab-fusion-mods` skill, else [fusion.md](references/fusion.md) |
| Item, gun, NPC, avatar and level barcodes | [barcodes.md](references/barcodes.md) |
| Game classes (`RigManager`, `Gun`, `AssetSpawner`, `SceneStreamer`) | [marrow-runtime.md](references/marrow-runtime.md) |
| Avatars: switching or detecting one from code | [avatars.md](references/avatars.md) |
| Levels, avatars, pallets and packing in Unity (Marrow SDK) | the `bonelab-marrow-sdk` skill |
| Quest / Android | [quest.md](references/quest.md) |
| Mod doesn't load, crashes, or does nothing | [troubleshooting.md](references/troubleshooting.md) |

## Workflow

1. **Find out the target.** PCVR, Quest or both, and whether the game with MelonLoader is installed on this machine. Check the `BONELAB_DIR` environment variable and `<game>\MelonLoader\Il2CppAssemblies`. Without those assemblies nothing compiles; say so instead of claiming a build works.
2. **Start from the template** in [assets/template/](assets/template/). Copy it, then rename the namespace, class, assembly and `MelonInfo` strings together.
3. **Write the feature** using the references and, where one fits, a recipe. Prefer a BoneLib event over a hand-written Harmony patch, because BoneLib already handles hooking and isolates exceptions between mods.
4. **Check every game member you call.** BoneLib's API is documented here. Game (`Il2CppSLZ.*`) members are only listed where verified; for anything else, open the proxy DLL in ILSpy or dnSpy and confirm the name and signature first. The proxy is the only authority, and invented member names are the most common way these mods fail to compile.
5. **Build** with `dotnet build -c Release`, copy the DLL to `Mods`, launch, and read `MelonLoader\Latest.log`.
6. **Report honestly**: what compiled, what was tested in-game, and what was not.

## Smallest working mod

```csharp
using BoneLib;
using BoneLib.BoneMenu;
using MelonLoader;
using UnityEngine;

[assembly: MelonInfo(typeof(HelloBonelab.Mod), "HelloBonelab", "1.0.0", "YourName")]
[assembly: MelonGame("Stress Level Zero", "BONELAB")]

namespace HelloBonelab
{
    public class Mod : MelonMod
    {
        public override void OnInitializeMelon()
        {
            Hooking.OnLevelLoaded += info => LoggerInstance.Msg($"Loaded {info.title}");

            Page page = Page.Root.CreatePage("Hello", Color.cyan);
            page.CreateFunction("Spawn crowbar", Color.white, SpawnCrowbar);
        }

        private void SpawnCrowbar()
        {
            Transform head = Player.Head;
            if (head == null) return;

            HelperMethods.SpawnCrate(
                CommonBarcodes.Melee.Crowbar,
                head.position + head.forward,
                Quaternion.identity,
                Vector3.one);
        }
    }
}
```

## Content mods: use the Marrow SDK skill

A level, avatar or placed item is content made in Unity, not C#. **If a skill named `bonelab-marrow-sdk` appears in your available skills, load it with the Skill tool** whenever the request is about building levels, importing avatars, pallets and crates, zones, music, or packing and installing content. This skill still handles a code mod that uses that content (spawning by barcode, reacting to your level or avatar). If the Marrow SDK skill isn't installed, fetch the official docs from `https://raw.githubusercontent.com/StressLevelZero/MarrowSDK/main/` (`CHANGELOG.md`, `Docs/Home.md`, then the page for the task) and say you are relying on them.

Note that content and code use **different `Mods` folders**: content packs go in `AppData\LocalLow\Stress Level Zero\BONELAB\Mods` (PC) or `Android/data/com.StressLevelZero.BONELAB/files/Mods` (Quest); code DLLs go in `Mods` inside the game folder.

## Multiplayer: use the Fusion skill

**If a skill named `bonelab-fusion-mods` appears in your available skills, load it with the Skill tool** whenever the request mentions Fusion, multiplayer, servers, friends or syncing, or asks for something other players should see. Use both skills together: this one for the mod itself, that one for full Fusion support. If it is not there, use [fusion.md](references/fusion.md).

When the user hasn't said anything about multiplayer and the feature is something others would see, ask or note in your answer that the mod is single-player only.

## From a request to a mod

Turn the request into four answers before writing code. They decide which references to read.

| Question | Examples | Where |
|---|---|---|
| What triggers it? | Menu button, BoneLib event, every frame, Harmony patch | [bonelib-api.md](references/bonelib-api.md) |
| What does it act on? | Held item, the player rig, NPCs, level, spawned object | [marrow-runtime.md](references/marrow-runtime.md) |
| Who is affected? | Only the local player, or every instance | pointer filters in [bonelib-api.md](references/bonelib-api.md) |
| How is it undone? | Toggle off, level change, mod unload | [recipes.md](references/recipes.md) |

Start from the closest recipe when one fits.

## Rules that prevent most bugs

- **Level events come from BoneLib.** Use `Hooking.OnLevelLoaded`, not `OnSceneWasLoaded`. The player rig does not exist yet when the Unity scene callbacks fire.
- **Player references go stale.** `Player.*` is set on level load and is not nulled on unload. Drop cached objects in `Hooking.OnLevelUnloaded` and null-check before use.
- **Pass rotation and scale to `SpawnCrate`.** The C# defaults are an all-zero quaternion and an all-zero vector. Give `Quaternion.identity` and `Vector3.one`.
- **Current namespaces start with `Il2CppSLZ`** (`Il2CppSLZ.Marrow`, `Il2CppSLZ.Bonelab`, `Il2CppSLZ.VRMK`). Code using `SLZ.*`, `MenuManager.CreateCategory` or `MenuCategory` targets old game patches or old BoneLib and will not compile. Many online tutorials still show it.
- **Use `Cast<T>()` / `TryCast<T>()`**, not C# casts or `is`, on game objects.
- **Injected components need an `IntPtr` constructor** and must be registered before use.
- **Keep per-frame code cheap**, especially on Quest. Cache references; no `FindObjectOfType`, LINQ or string building in `OnUpdate`.
- **Events fire for every instance.** NPC guns and other players' hands raise them too; compare `.Pointer` with the local player's.
- **Subscribe once.** A subscription inside a level-load handler stacks on every level.
- **Restore what you change** (gravity, volume, avatar settings) when the feature is switched off.
- **Save preferences when they change.** MelonLoader otherwise writes them only on quit, which a Quest app often never does cleanly.

## Versions this was written against (December 2026)

BoneLib 3.2.2 (13 Aug 2026), which declares a dependency on MelonLoader 0.6.6 · LemonLoader 0.6.5.1 for Quest. The Marrow SDK versions are in the `bonelab-marrow-sdk` skill. Desktop MelonLoader has newer releases (0.7.x); match whatever the current BoneLib package depends on rather than assuming newest is best. If the user's versions differ, trust their DLLs over this text.
