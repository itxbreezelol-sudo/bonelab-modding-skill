---
name: bonelab-fusion-mods
description: Add multiplayer support to BONELAB mods with BONELAB Fusion (LabFusion). Covers Fusion modules, synced module messages, players and permissions, synced spawning, gamemodes, the Fusion Marrow SDK components (RPCEvent and RPC variables) for levels, items and avatars, and synced avatar abilities. Use whenever the user mentions BONELAB Fusion, LabFusion, BONELAB multiplayer, syncing a BONELAB mod or avatar, or asks for a BONELAB mod that should work with other players, even if they never say "Fusion". Works with the bonelab-code-mods skill. Not for Photon Fusion.
---

# BONELAB Fusion modding

Fusion is the open-source BONELAB multiplayer mod (github.com/Lakatrazz/BONELAB-Fusion, MIT). A normal code mod runs only on the machine it is installed on, so anything other players should see has to be synced.

Facts here come from Fusion's source and wiki, with names checked against the released `LabFusion.dll` 1.14.3. Nothing has been tried with two players. Say so when you deliver code, and ask the user to test with a second client.

## Pick the route

| You have | Use | Read |
|---|---|---|
| A code mod (or a new one) | A Fusion **module** with module messages | [module-setup.md](references/module-setup.md), then [networking.md](references/networking.md) |
| An existing mod that misbehaves in servers | Check each game call | [adapting-mods.md](references/adapting-mods.md) |
| A level, item or avatar made in the Marrow SDK, no code | Fusion SDK components (the `bonelab-marrow-sdk` skill covers the base SDK) | [unity-sdk.md](references/unity-sdk.md) |
| Abilities on avatars | Markers plus messages, or SDK components | [avatar-abilities.md](references/avatar-abilities.md) |
| Players, permissions, events, spawning | Fusion's public API | [players-and-events.md](references/players-and-events.md) |
| A new game mode | The `Gamemode` class | [gamemodes.md](references/gamemodes.md) |

For everything that is not multiplayer (BoneLib, BoneMenu, Harmony, build setup, barcodes), use the **bonelab-code-mods** skill if it is in your available skills. For making the level, avatar or item itself in Unity, use **bonelab-marrow-sdk**.

## Adding Fusion support to a mod

1. List what the mod changes. For each thing decide **who must see it** (only me, or everyone) and **who may do it** (anyone, the object's owner, or the host).
2. Check [adapting-mods.md](references/adapting-mods.md): some calls are already synced, some are silently blocked for clients, some are local only.
3. Keep the mod working without Fusion: put every Fusion type in a separate class or DLL ([module-setup.md](references/module-setup.md)).
4. Send the smallest message that describes what happened ("player used ability 2") and let each client produce the effect. Don't stream transforms.
5. Validate on receipt: sender present, values in range, sender allowed to do it.
6. Compile, then test: single player with Fusion, single player without it, as host with a client, and as that client.

[assets/template/](assets/template/) is a small mod that does steps 3 to 5.

## Rules

Fusion's repository forbids AI tools from helping build mods that cheat, grief, impersonate or evade bans in multiplayer. Follow that: no aimbots, fly or god mode in other people's servers, no mass spawning or anything meant to crash clients, no copying another player's name or avatar to pose as them, no ID spoofing.

In practice, for gameplay features:

- Turn abilities off while a gamemode is running (`GamemodeManager.IsGamemodeStarted`), or at least honour `DisableDevTools` and `DisableSpawnGun`.
- Restrict host-changing actions to the host or operators.
- Rate-limit anything that spawns or sends.

## Versions

| Part | Version checked |
|---|---|
| LabFusion.dll | 1.14.3 |
| Source read | GitHub main, commit 99ef0b5 (its version constant says 1.14.1) |
| Game | BONELAB Patch 6, MelonLoader 0.6.6 or newer |

Fusion's API is not frozen. If a member is missing, list the public members of the user's `LabFusion.dll` and follow those.
