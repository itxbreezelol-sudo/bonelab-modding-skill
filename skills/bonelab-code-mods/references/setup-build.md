# Setup, build and release

## Contents
- Requirements
- Installing the game side (PC)
- Environment variable
- Folder layout
- Project file explained
- Adding more references
- Build and test loop
- Reading the game's API
- Logs
- Versioning and compatibility
- Thunderstore package
- Release checklist

## Requirements

| Need | Why |
|---|---|
| BONELAB (Steam or Oculus PC) | The game and its assemblies |
| MelonLoader, **launched once** | Generates `MelonLoader\Il2CppAssemblies` |
| BoneLib in `<game>\Mods\BoneLib.dll` | Referenced and required at runtime |
| .NET SDK 6 or newer | Mods target `net6` |
| ILSpy or dnSpy | Browsing the proxy DLLs |
| Visual Studio 2022 (optional) | MelonLoader has a VSIX mod template |

## Installing the game side (PC)

The easy route is a mod manager (r2modman or Thunderstore Mod Manager): installing `BoneLib` pulls MelonLoader with it. Launch the game from the manager once.

Manual route: run the MelonLoader installer on the BONELAB exe, choosing the version BoneLib depends on (0.6.6 for BoneLib 3.2.2), launch once, then put `BoneLib.dll` (and `BoneLib.xml` for editor tooltips) into `<game>\Mods`.

The first launch with MelonLoader takes noticeably longer while proxies are generated.

Check it worked:

```powershell
Test-Path "$env:BONELAB_DIR\MelonLoader\Il2CppAssemblies\Il2CppSLZ.Marrow.dll"
```

```powershell
Get-ChildItem "$env:BONELAB_DIR\Mods"
```

## Environment variable

The template (like BoneLib's own project) finds the game through `BONELAB_DIR`, the folder containing the exe, without a trailing slash:

```powershell
[System.Environment]::SetEnvironmentVariable('BONELAB_DIR', 'C:\Program Files (x86)\Steam\steamapps\common\BONELAB', 'User')
```

Open a new terminal (and restart the IDE) afterwards. With a mod manager, MelonLoader lives in the manager's profile folder, so point `BONELAB_DIR` at the folder that actually contains `MelonLoader\` and `Mods\`.

## Folder layout

```
<game>\
  MelonLoader\
    net6\                  loader libraries (MelonLoader, 0Harmony, Il2CppInterop)
    Il2CppAssemblies\      generated game and Unity proxies
    Latest.log
  Mods\                    your DLL and BoneLib.dll
  Plugins\                 MelonLoader plugins (not mods)
  UserData\                MelonPreferences.cfg
  UserLibs\                extra libraries mods depend on
```

A third-party NuGet or helper DLL your mod needs at runtime goes in `UserLibs`, not `Mods`.

Content mods (avatars, levels, packed pallets) use a different `Mods` folder: `%USERPROFILE%\AppData\LocalLow\Stress Level Zero\BONELAB\Mods` on PC. A pallet dropped in the game folder's `Mods`, or a DLL dropped in `LocalLow`, does nothing. Making that content is the `bonelab-marrow-sdk` skill's job.

## Project file explained

See [../assets/template/MyBonelabMod.csproj](../assets/template/MyBonelabMod.csproj).

| Part | Purpose |
|---|---|
| `TargetFramework net6` | What MelonLoader runs for IL2CPP games |
| `<Reference ... HintPath>` | Compile against the DLLs on this machine |
| `Private="false"` | Don't copy game DLLs next to your mod |
| `CheckGameDir` target | Fail early with a clear message when `BONELAB_DIR` is wrong |
| `CopyToMods` target | Copy the built DLL into the game after a successful build |

| Assembly | Folder under `$(BONELAB_DIR)` |
|---|---|
| `MelonLoader`, `0Harmony`, `Il2CppInterop.Runtime`, `Il2CppInterop.Common` | `MelonLoader\net6` |
| `Assembly-CSharp`, `Il2Cppmscorlib`, `Il2CppSLZ.Marrow`, `Il2CppUniTask`, `UnityEngine.*` | `MelonLoader\Il2CppAssemblies` |
| `BoneLib` | `Mods` |

## Adding more references

Add a reference only when the compiler asks for it. BoneLib's own project uses these, which are the usual ones:

| You use | Reference |
|---|---|
| `Rigidbody`, `Physics`, colliders | `UnityEngine.PhysicsModule` |
| `AudioClip`, `AudioSource`, mixer groups | `UnityEngine.AudioModule` |
| `AssetBundle` | `UnityEngine.AssetBundleModule` |
| `Button`, `Image` | `UnityEngine.UI`, `UnityEngine.UIModule` |
| `TextMeshPro` | `Unity.TextMeshPro` |
| `Texture2D.LoadImage` | `UnityEngine.ImageConversionModule` |
| Methods returning `UniTask` (avatar swap) | `Il2CppUniTask` |
| `Il2CppSystem.*` types not in mscorlib | `Il2CppSystem` |
| JSON | `Newtonsoft.Json` from `MelonLoader\net6` |

```xml
<ItemGroup>
  <Reference Include="Il2CppUniTask" HintPath="$(Game)\Il2CppUniTask.dll" Private="false" />
  <Reference Include="UnityEngine.AudioModule" HintPath="$(Game)\UnityEngine.AudioModule.dll" Private="false" />
</ItemGroup>
```

## Build and test loop

```powershell
dotnet build -c Release
```

Close the game first, since a loaded DLL is locked. Then launch, watch the console, and confirm your mod's name in the load list.

To shorten the loop: set `SkipIntro = true` and `LoggingMode = "DEBUG"` under `[BoneLib]` in `UserData\MelonPreferences.cfg`, and test in a small level.

New mod from the template:

1. Copy `assets/template/` to a new folder.
2. Rename the `.csproj`, the namespace, the class, the `MelonInfo` strings and the `manifest.json` name together.
3. Build once before changing behaviour, to prove the setup works.

## Reading the game's API

Open `MelonLoader\Il2CppAssemblies\Il2CppSLZ.Marrow.dll` (core VR, rig, guns, spawning) and `Assembly-CSharp.dll` (BONELAB-specific code) in ILSpy or dnSpy. Method bodies are interop stubs, so you see names and signatures, not logic.

```powershell
ilspycmd "$env:BONELAB_DIR\MelonLoader\Il2CppAssemblies\Il2CppSLZ.Marrow.dll" -t Il2CppSLZ.Marrow.Gun
```

Finding a member: search the type you already hold (from `Player.*` or an event argument), then follow property types. Verify parameter **names**, not only types, before writing a Harmony patch.

## Logs

| File | Contents |
|---|---|
| `MelonLoader\Latest.log` | The current or last run |
| `MelonLoader\Logs\` | Older runs |
| `%USERPROFILE%\AppData\LocalLow\Stress Level Zero\BONELAB\Player.log` | Unity's own log, useful for native errors |

```powershell
Select-String -Path "$env:BONELAB_DIR\MelonLoader\Latest.log" -Pattern "Exception|Error" -Context 0,6
```

## Versioning and compatibility

- A game update changes the proxies. Rebuild after every update, and expect renamed members.
- Delete `MelonLoader\Il2CppAssemblies` and relaunch if proxies look stale after an update.
- Use semantic versions; keep `MelonInfo` and `manifest.json` equal.
- Match MelonLoader to what the current BoneLib package depends on rather than taking the newest.

## Thunderstore package

A zip with these files at its root:

```
manifest.json
README.md
icon.png          256x256
Mods/YourMod.dll
```

```json
{
  "name": "MyBonelabMod",
  "version_number": "1.0.0",
  "description": "One sentence, under 250 characters.",
  "website_url": "",
  "dependencies": ["bonelib-BoneLib-3.2.2", "LavaGang-MelonLoader-0.6.6"]
}
```

- `name` takes letters, digits and underscores, and cannot be changed after publishing without becoming a new package.
- Check dependency strings against the current Thunderstore pages (BoneLib has been listed under more than one team name).
- Do not ship BoneLib, MelonLoader or any game DLL.
- BoneLib is GPL-3.0: copying its source into your mod puts your mod under that license. Referencing the DLL is how mods normally use it.

```powershell
Compress-Archive -Path manifest.json,README.md,icon.png,Mods -DestinationPath MyBonelabMod-1.0.0.zip -Force
```

mod.io is mainly used for content pallets; code mods are distributed through Thunderstore.

## Release checklist

- [ ] Version bumped in `MelonInfo` and `manifest.json`
- [ ] Built in Release against the current game version
- [ ] Tested: fresh install, level change, death, avatar switch, game restart (settings persist)
- [ ] Features off by default if they change difficulty
- [ ] No per-frame log spam
- [ ] README lists requirements, menu location and every setting
- [ ] Says whether Quest is supported and tested
