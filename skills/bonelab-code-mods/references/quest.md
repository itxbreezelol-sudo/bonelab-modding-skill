# Quest (Android)

Standalone Quest runs code mods through **LemonLoader**, an Android port of MelonLoader. The latest release found when this was written is 0.6.5.1 (March 2025), based on MelonLoader 0.6.5, arm64 only. Patching tools and folder layouts change often, so check the LemonLoader project and its wiki (github.com/LemonLoader/MelonLoader) and a current BONELAB guide for installation steps. None of this file has been tested on a headset.

## Contents
- What differs from PC
- Before you install
- Deploying with adb
- Logs
- Performance
- Porting checklist
- Problems specific to Quest

## What differs from PC

| Topic | On Quest |
|---|---|
| Code | Same C#, usually the same DLL, if it uses no Windows-only APIs |
| Compile | Against PC proxies; if a member differs, build against proxies pulled from the headset |
| Win32 | No `DllImport` of Windows libraries, no `System.Windows.*`, no keyboard or mouse |
| Paths | Don't hardcode; use `MelonEnvironment.UserDataDirectory` (`MelonLoader.Utils`) |
| Asset bundles | Must be built for Android; ship both and pick with `HelperMethods.IsAndroid()` |
| Object comparison | Collection `Contains`/`IndexOf` on game objects can fail; use `ContainsIl2Cpp`, `IndexOfIl2Cpp`, `RemoveIl2Cpp` or compare `.Pointer` |
| Saving | The app is often killed, not quit; save preferences when they change |
| Performance | The main constraint |

```csharp
using System.IO;
using BoneLib;
using MelonLoader.Utils;

string folder = Path.Combine(MelonEnvironment.UserDataDirectory, "MyMod");
Directory.CreateDirectory(folder);
string bundle = HelperMethods.IsAndroid() ? "mymod.android.bundle" : "mymod.bundle";
```

## Before you install

- Developer mode enabled on the headset, and USB debugging allowed for the computer.
- Android platform tools (`adb`) on the computer.
- Patching modifies the installed app. Back up saves first, expect to re-patch after a game update, and know that reinstalling removes app data.

```powershell
adb devices
```

The headset must show as `device`, not `unauthorized`.

## Deploying with adb

```powershell
adb shell ls /sdcard/MelonLoader/
```

```powershell
adb push .\bin\Release\net6\MyBonelabMod.dll /sdcard/MelonLoader/com.StressLevelZero.BONELAB/Mods/
```

Confirm the directory exists first: the layout depends on the loader version. LemonLoader 0.6.5 keeps its data under `/sdcard/MelonLoader/com.StressLevelZero.BONELAB/`.

Restart the game completely after copying:

```powershell
adb shell am force-stop com.StressLevelZero.BONELAB
```

To build against the headset's own proxies, first find where the loader put them, then pull the folder that command reports (do not commit the files):

```powershell
adb shell find /sdcard -name Il2CppSLZ.Marrow.dll
```

```powershell
adb pull "<folder from the previous command>" .\quest-assemblies
```

If nothing is found, the files may be in the app's private storage, which `adb` can't read on an unrooted headset.

## Logs

```powershell
adb logcat -s MelonLoader
```

If that shows nothing, run `adb logcat` unfiltered and search for your mod's name or `Exception`. Clear before reproducing:

```powershell
adb logcat -c
```

The loader may also write log files under its data directory. Find them, then pull the folder reported:

```powershell
adb shell find /sdcard/MelonLoader -name "*.log"
```

```powershell
adb pull "<folder from the previous command>" .\quest-logs
```

## Performance

At 72 to 90 Hz a whole frame is about 11 to 14 ms for the entire game, and Quest is already busy.

| Costly | Do instead |
|---|---|
| Per-frame allocations (LINQ, strings, new lists) | Preallocate |
| Scene searches each frame | Cache on level load |
| Many spawned rigidbodies or NPCs | Cap counts; despawn old ones |
| Raycasts every frame | Every few frames, or on demand |
| Logging in hot paths | Log state changes only |
| Real-time lights and particles | Keep very few; no shadows |
| Large textures in bundles | Compress and downscale |

Test with the headset on, in a busy level, not only in an empty one.

## Porting checklist

- [ ] No Windows-only APIs or native Windows DLLs
- [ ] No `KeyCode` or mouse input
- [ ] No hardcoded paths
- [ ] Android asset bundle included and selected
- [ ] Collection operations on game objects use the `Il2Cpp` helpers
- [ ] Preferences saved on change
- [ ] Spawn counts capped
- [ ] Tested on the headset, or the README says it is untested on Quest

## Problems specific to Quest

| Symptom | Check |
|---|---|
| Mod not listed in the log | Wrong folder, or LemonLoader not actually patched in |
| `MissingMethodException` only on Quest | Proxies differ; build against headset proxies |
| Invisible or pink objects | Bundle built for Windows, or shader not SLZ-URP |
| Settings reset after restart | Not saved on change |
| Frame drops after a while | Spawned objects accumulating, or a growing list |
| Game closes on level load | A cached object from the old level, or out of memory |

Content pallets (levels, avatars) use a different location from code mods: `Android/data/com.StressLevelZero.BONELAB/files/Mods`. Packing them is covered by the `bonelab-marrow-sdk` skill, if it is available.
