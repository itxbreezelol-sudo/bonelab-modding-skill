# BONELAB Modding Skill

![Stop your AI from inventing BONELAB APIs: a ragdoll mannequin labelled with BoneLib and Fusion members](docs/og-image.png)

Three skills for [Claude Code](https://claude.com/claude-code) and Codex that teach your coding agent how to make BONELAB mods and content without making things up.

AI agents are bad at BONELAB modding for a simple reason: most of what's online is out of date. Old tutorials use `SLZ.*` namespaces and a BoneMenu API that no longer exists, so the agent writes code that looks right and fails on the first build. These skills give it a reference checked against BoneLib 3.2.2, mods that work, templates that build, and the Marrow SDK's real workflow for levels and avatars. They also tell the agent to say "I couldn't verify this" instead of inventing a method name.

**Site:** https://itxbreezelol-sudo.github.io/bonelab-modding-skill/

| Skill | Use it for | Wakes up on |
|---|---|---|
| [`bonelab-code-mods`](skills/bonelab-code-mods) | Writing, building and debugging C# mods for PCVR and Quest | BONELAB, BoneLib, BoneMenu, MelonLoader, barcodes, spawning, guns, NPCs |
| [`bonelab-fusion-mods`](skills/bonelab-fusion-mods) | Making a mod work for everyone in a Fusion server | Fusion, LabFusion, BONELAB multiplayer, syncing a mod or avatar |
| [`bonelab-marrow-sdk`](skills/bonelab-marrow-sdk) | Making levels, avatars and zones in Unity and packing them for PC and Quest | Marrow SDK, pallets, crates, Asset Warehouse, Zone Links, Pack Pallet, custom avatars |

Install all three. The code skill hands multiplayer questions to the Fusion skill and level or avatar questions to the Marrow SDK skill. The Marrow SDK skill uses your Unity MCP and Blender MCP servers when they're connected, and tells you when it does.

## Install

Clone the repo, then copy everything in `skills/` into your agent's skills directory.

Windows (PowerShell), for Claude Code:

```powershell
git clone https://github.com/itxbreezelol-sudo/bonelab-modding-skill.git
New-Item -ItemType Directory -Force "$HOME\.claude\skills" | Out-Null
Copy-Item -Recurse -Force bonelab-modding-skill\skills\* "$HOME\.claude\skills\"
```

macOS or Linux:

```sh
git clone https://github.com/itxbreezelol-sudo/bonelab-modding-skill.git
mkdir -p ~/.claude/skills
cp -r bonelab-modding-skill/skills/* ~/.claude/skills/
```

For Codex, use `.codex` in place of `.claude`. Want fewer skills? Copy just those folders. Start a new session afterwards, because skills are read when a session starts.

If you want the agent to build mods for you, set `BONELAB_DIR` to your game folder. The game has to have been launched once with MelonLoader so the proxy assemblies exist.

## Using it

Ask for a mod and mention what it's about. Something like:

> Make a BONELAB mod that doubles gun fire rate while I hold the trigger, with a BoneMenu toggle.

> Now make it work for everyone in a Fusion server, and only let the host turn it on.

## What's inside

**`skills/bonelab-code-mods`** (12 reference files, one template)

| Path | What it covers |
|---|---|
| `SKILL.md` | The entry point: workflow, a small working mod, and the rules that prevent most bugs |
| `references/setup-build.md` | Tools, project setup, building, Thunderstore packaging |
| `references/melonloader-il2cpp.md` | Entry point, IL2CPP rules, custom components, coroutines, Harmony |
| `references/bonelib-api.md` | Events, player references, spawning, notifications, audio |
| `references/bonemenu.md` | In-game menu pages, toggles, sliders, dialogs |
| `references/recipes.md` | Full example mods: spawning, ammo, NPCs, gravity, avatars, levels, waves |
| `references/barcodes.md` | Item, gun, NPC, avatar and level barcodes |
| `references/marrow-runtime.md` | `RigManager`, `Gun`, `AssetSpawner`, `SceneStreamer` and friends |
| `references/avatars.md`, `avatar-abilities.md` | Switching and detecting avatars from code, and the marker-based ability mod |
| `references/quest.md` | Quest and Android differences |
| `references/fusion.md` | A short fallback for when the Fusion skill isn't installed |
| `references/troubleshooting.md` | When a mod doesn't load, crashes, or does nothing |
| `assets/template/` | A fire-rate mod with preferences, a menu page and a csproj that checks your game folder |

**`skills/bonelab-marrow-sdk`** (9 reference files)

| Path | What it covers |
|---|---|
| `SKILL.md` | Which kind of mod you're making, the rules that prevent most bugs, and when to read the live docs |
| `references/project-setup.md` | Unity, the SLZ registry, first launch, what each SDK version added |
| `references/pallets-and-crates.md` | Pallets, crates, data cards, barcodes, dependencies |
| `references/spawners.md` | Crate Spawners, manual spawning, features with no official page |
| `references/levels.md` | Level crates, the Player Marker, build order, Scene Chunks |
| `references/zones.md` | Zone Links, Zone Events, level loading, music and ambience |
| `references/avatars.md` | Import settings, the Avatar component, stats, sounds, abilities |
| `references/packing-and-sharing.md` | Packing, PC and Quest install, repositories, the dev console, a pre-pack checklist |
| `references/troubleshooting.md` | Content that's missing, invisible or broken |
| `references/unity-and-blender-mcp.md` | Working through a Unity or Blender MCP server, and saying so |

**`skills/bonelab-fusion-mods`** (7 reference files, one template)

| Path | What it covers |
|---|---|
| `SKILL.md` | Which route to take, the steps for adding Fusion support, and the rules |
| `references/module-setup.md` | Fusion modules, keeping Fusion optional, Quest and LemonLoader |
| `references/networking.md` | Messages, routes, validating input, late joiners, the `[Rpc]` attribute |
| `references/players-and-events.md` | Players, permissions, events, synced spawning |
| `references/adapting-mods.md` | What's already synced, silently blocked, or local only |
| `references/gamemodes.md` | Writing a custom gamemode |
| `references/unity-sdk.md` | Fusion's Marrow SDK components, no code |
| `references/avatar-abilities.md` | Synced avatar abilities, two ways |
| `assets/template/` | A "wave" button everyone in the server sees, which still works alone when Fusion is missing |

## Limits

- It can't compile anything without your game. The proxy DLLs come from your own install and none are included.
- Game classes are only listed where they were checked. For everything else the skills send the agent to ILSpy or dnSpy.
- It's written against Patch 6, BoneLib 3.2.2, Marrow SDK 1.2.1 and LabFusion 1.14.3 (December 2026). If your DLLs disagree with the text, trust the DLLs.
- The Marrow SDK skill summarises SLZ's official docs and changelog (SDK 1.2.1). It hasn't been run in Unity or in the game, and a few features (fixtures, circuits) have no official how-to, so it lists them without steps.
- Nothing in the Fusion skill has been tried with two players. Names were checked against `LabFusion.dll` 1.14.3, but test with a second client.
- The Fusion skill won't help build cheats. Fusion's repository forbids AI tools from helping with mods that cheat, grief, impersonate players or evade bans, and the skill follows that.

## License and credits

MIT, see [LICENSE](LICENSE). The skill text and templates are original work.

This is an unofficial community project. It isn't made by, endorsed by or connected to Stress Level Zero. BONELAB and the Marrow SDK belong to them. The Marrow notes here are summaries that link back to the [official docs](https://github.com/StressLevelZero/MarrowSDK), and no game files or SLZ artwork are included.

It builds on the work of the [BoneLib](https://github.com/yowchap/BoneLib), [MelonLoader](https://github.com/LavaGang/MelonLoader) and [BONELAB Fusion](https://github.com/Lakatrazz/BONELAB-Fusion) teams.

Found something wrong or out of date? Open an issue. A report with the game patch and BoneLib version is the most useful kind.
