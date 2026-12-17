# MyBonelabMod

Changes the fire rate of guns you pick up. A starting point: rename it and replace the feature.

## Requirements

- BONELAB (PC) with MelonLoader, launched once
- BoneLib in `<game>\Mods`
- .NET SDK 6 or newer

## Build

Set `BONELAB_DIR` to your BONELAB folder (the one holding the exe), close the game, then:

    dotnet build -c Release

The DLL is copied to `<game>\Mods` automatically. If the build says MelonLoader was not found, `BONELAB_DIR` is wrong or the game has not been run with MelonLoader yet.

## Use

Open the preferences panel in game, choose BoneMenu, then **My Mod**.

| Setting | Default | Meaning |
|---|---|---|
| Enabled | on | Apply the fire rate to guns as you grab them |
| Fire rate (RPM) | 900 | 100 to 3000, in steps of 100 |
| Apply to held guns | button | Apply now to what you are holding |

Settings are saved in `UserData\MelonPreferences.cfg` under `[MyBonelabMod]`.

Turning the mod off does not restore guns already changed; respawn them.

## Files

| File | Purpose |
|---|---|
| `Mod.cs` | The mod: preferences, menu, grip event, notification |
| `MyBonelabMod.csproj` | References, game folder check, copy step |
| `manifest.json` | Thunderstore package data |

## Before publishing

1. Rename the project, namespace, class, `MelonInfo` strings and `manifest.json` name together.
2. Add `icon.png` (256x256) and put the DLL under `Mods/` in the zip.
3. Test a level change and a game restart.
