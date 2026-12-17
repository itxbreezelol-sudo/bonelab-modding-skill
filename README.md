# BONELAB code mods skill

![Stop your AI from inventing BONELAB APIs: a ragdoll mannequin labelled with BoneLib Player members](docs/og-image.png)

A skill for [Claude Code](https://claude.com/claude-code) and Codex that teaches your coding agent how to write BONELAB mods without making things up.

AI agents are bad at BONELAB modding for a simple reason: most of what's online is out of date. Old tutorials use `SLZ.*` namespaces and a BoneMenu API that no longer exists, so the agent writes code that looks right and fails on the first build. This skill gives it a reference that was checked against BoneLib 3.2.2, a set of mods that work, and a project template that builds. It also tells the agent to say "I couldn't verify this" instead of inventing a method name.

**Site:** https://itxbreezelol-sudo.github.io/bonelab-code-mods-skill/

## Install

Clone the repo, then copy the `bonelab-code-mods` folder into your agent's skills directory.

Windows (PowerShell), for Claude Code:

```powershell
git clone https://github.com/itxbreezelol-sudo/bonelab-code-mods-skill.git
New-Item -ItemType Directory -Force "$HOME\.claude\skills" | Out-Null
Copy-Item -Recurse -Force bonelab-code-mods-skill\bonelab-code-mods "$HOME\.claude\skills\"
```

macOS or Linux:

```sh
git clone https://github.com/itxbreezelol-sudo/bonelab-code-mods-skill.git
mkdir -p ~/.claude/skills
cp -r bonelab-code-mods-skill/bonelab-code-mods ~/.claude/skills/
```

For Codex, use `.codex` in place of `.claude`. Start a new session afterwards, because skills are read when a session starts.

If you want the agent to build mods for you, set `BONELAB_DIR` to your game folder. The game has to have been launched once with MelonLoader so the proxy assemblies exist.

## Using it

Ask for a mod and mention BONELAB, BoneLib or MelonLoader. That's enough to load the skill. Something like:

> Make a BONELAB mod that doubles gun fire rate while I hold the trigger, with a BoneMenu toggle.

## What's inside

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
| `references/avatars.md`, `avatar-abilities.md` | Avatars from Unity and from code, plus abilities |
| `references/marrow-sdk.md` | Content mods: pallets, crates, packing, the dev console |
| `references/quest.md` | Quest and Android differences |
| `references/fusion.md` | A short fallback for BONELAB Fusion multiplayer |
| `references/troubleshooting.md` | When a mod doesn't load, crashes, or does nothing |
| `assets/template/` | A fire-rate mod with preferences, a menu page and a csproj that checks your game folder |

## Limits

- It can't compile anything without your game. The proxy DLLs come from your own install and none are included.
- Game classes are only listed where they were checked. For everything else the skill sends the agent to ILSpy or dnSpy.
- It's written against Patch 6, BoneLib 3.2.2 and Marrow SDK 1.2.1 (December 2026). If your DLLs disagree with the text, trust the DLLs.
- Multiplayer coverage is basic. A dedicated Fusion skill will do better if you have one.

## License and credits

MIT, see [LICENSE](LICENSE). The skill text and template are original work.

This is an unofficial community project. It isn't made by, endorsed by or connected to Stress Level Zero. BONELAB and the Marrow SDK belong to them. The Marrow notes here are summaries that link back to the [official docs](https://github.com/StressLevelZero/MarrowSDK), and no game files or SLZ artwork are included.

It builds on the work of the [BoneLib](https://github.com/yowchap/BoneLib) and [MelonLoader](https://github.com/LavaGang/MelonLoader) teams.

Found something wrong or out of date? Open an issue. A report with the game patch and BoneLib version is the most useful kind.
