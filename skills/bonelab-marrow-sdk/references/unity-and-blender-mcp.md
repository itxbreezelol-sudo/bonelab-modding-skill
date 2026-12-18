# Working through the Unity and Blender MCP servers

The Marrow SDK lives inside a Unity project, and avatars start in Blender. If your agent has a **Unity MCP** or **Blender MCP** server connected, prefer it over giving the user a list of clicks: you can read the real project, make the change, and check the result.

## Contents
- Tell the user when you use one
- Detect what is connected
- Unity MCP
- Blender MCP
- What not to do

## Tell the user when you use one

Say, in the reply, which server you used and what it did: "Read the Unity console and project info through the Unity MCP; changed nothing" or "Added a Crate Spawner under zone `Hall_02` through the Unity MCP". Separate what you did to their project from what you only read, and say which steps still need them (for example anything in a window the MCP can't reach). If no MCP is connected, say so once and give menu steps from the other references instead.

Ask before anything that is hard to undo or slow: adding the SLZ registry to the project, installing or updating the Marrow SDK package, packing a pallet, deleting assets.

## Detect what is connected

Look in your tool list for Unity tools (names such as `manage_scene`, `manage_gameobject`, `manage_components`, `manage_prefabs`, `read_console`, `unity_reflect`) and Blender tools (`get_scene_info`, `execute_blender_code`, `look`). If the agent has a skill for either (`unity-mcp-skill`, `blender-3d`), load it for tool detail; this file only covers what is specific to BONELAB content. If a server is configured but not reachable, tell the user what the error said instead of silently falling back.

## Unity MCP

**Start by reading, not changing.**

1. Pin the right editor: list the Unity instances and set the active one before any other call.
2. Read the project: Unity version (must be **2021.3.16f1**), render pipeline template, installed packages. Look for the Marrow SDK package and the SLZ scoped registry ([project-setup.md](project-setup.md)). Report the SDK version, because these references are written for 1.2.1.
3. Read the console. Fix compile errors before adding anything.

**Never invent Marrow component names or fields.** The docs name only some of them, and 1.2.x changes things. Before adding a component, confirm the type exists in the project (the reflection and search tools, or the component list), read its serialized fields, and set only fields you have seen. After each change, read the field back and read the console. Say plainly when a field is one you could not confirm.

What suits the MCP well:

| Job | How |
|---|---|
| Check a level against [the pre-pack checklist](packing-and-sharing.md) | Find objects by component: count Player Markers (must be exactly one), list Crate Spawners and whether each sits under a zone, list Zone Events with empty activators |
| Place spawners and zones | Create the GameObject, add the component, set the reference, parent it under the zone ([spawners.md](spawners.md)) |
| Fix a prefab before packing | Open the prefab, edit it, save it. Never leave the change as an unapplied override on a scene object ([avatars.md](avatars.md)) |
| Avatar import settings | Set the FBX import values from the [exact settings table](avatars.md), then reimport and check the rig tab shows Humanoid |
| Find why something is pink or invisible | List material shaders on the avatar and flag any that aren't SLZ-URP compatible |

Things the MCP may not reach: the Asset Warehouse window, the Zone Creation and Linking overlay, the Avatar gizmo editing, *Pack Pallet*. If a menu item exists, read the menu list first; otherwise hand those steps to the user with exact names.

**Play mode in the Unity editor is not BONELAB.** It does not run zones, spawning or the Marrow game logic the way the game does, so a clean play-mode run proves nothing about the content. Test in the game.

## Blender MCP

Use it to prepare avatar models before export ([avatars.md](avatars.md)): rig, T-pose, bone axes, scale, FBX export.

- Run `get_scene_info` first and use `look` to see the model, rather than guessing.
- Work in small steps and print what you need. Don't hardcode enum identifiers; read the valid ones from Blender (for example the FBX exporter's scale options) because they differ between versions.
- The checks that matter, from the official avatar notes: **T-pose** (limbs more than 45° off a T-pose can end up sideways), **consistent bone axes** on arm, hand and finger bones, **scale applied** so it can stay 1,1,1 in Unity, no stray extra bones (ears, tails, rig rips from other games), and FBX export with *Apply Scaling* set to `FBX All` and *Add Leaf Bones* **off**.
- Don't fix a mangled-finger problem in Unity. It can only be fixed in the 3D software.

A read-only helper that prints the bone axes of the arm and finger bones so you can compare them within one side. It was written for this skill and **has not been run against Blender yet**, so treat the first run as a test:

```python
import bpy

KEYS = ("upperarm", "upper_arm", "forearm", "lowerarm", "hand",
        "thumb", "index", "middle", "ring", "pinky", "little")

for ob in bpy.data.objects:
    if ob.type != 'ARMATURE':
        continue
    print(ob.name, "scale", tuple(round(v, 4) for v in ob.scale), "bones", len(ob.data.bones))
    for b in ob.data.bones:
        if any(k in b.name.lower() for k in KEYS):
            m = b.matrix_local.to_3x3()
            y, z = m.col[1], m.col[2]
            print(f"{b.name:30s} Y=({y.x:+.2f},{y.y:+.2f},{y.z:+.2f}) Z=({z.x:+.2f},{z.y:+.2f},{z.z:+.2f})")
```

Compare left with left: mirrored sides flip signs by design. Along one arm, the Y and Z axes of the hand and each finger should point the way the forearm's do, apart from a slightly turned thumb.

## What not to do

- Don't claim a Unity or Blender change worked without reading the result back.
- Don't change the user's project settings, layers or Project Validation results to silence a warning.
- Don't treat a clean Unity console as proof the pallet works in game.
- Don't pack, install into the game folder or enable Developer Mode without telling the user.
