# Troubleshooting

Start with `MelonLoader\Latest.log`. Find the **first** error; later ones are usually fallout.

## Contents
- Triage
- Setup and build errors
- Mod doesn't load
- Exceptions while running
- Events and patches
- Spawning, assets, menu, notifications
- Crashes
- Narrowing it down
- Diagnostic code
- What to ask for when helping someone

## Triage

| Question | If no |
|---|---|
| Does MelonLoader itself start (console appears)? | Fix the loader install |
| Is your mod in the loaded-mods list? | See "Mod doesn't load" |
| Does your `OnInitializeMelon` log line appear? | Exception during load; read above it |
| Does your event or button handler log? | Subscription or menu wiring |
| Does the game call succeed? | Wrong member, object or timing |

## Setup and build errors

| Error | Cause and fix |
|---|---|
| `The type or namespace 'Il2CppSLZ' could not be found` | `BONELAB_DIR` unset or wrong, or the game never ran with MelonLoader |
| `The type or namespace 'SLZ' could not be found` | Pre-Patch-6 code; rename to `Il2CppSLZ.*` and recheck each member |
| `'MenuManager' does not exist` / `MenuCategory` | BoneMenu 2.x code; see [bonemenu.md](bonemenu.md) |
| `'X' does not contain a definition for 'Y'` | Guessed or outdated name; look it up in ILSpy |
| `The type 'Il2CppObjectBase' is defined in an assembly that is not referenced` | Add `Il2CppInterop.Runtime` and `Il2Cppmscorlib` |
| `UniTask` defined in an unreferenced assembly | Add `Il2CppUniTask` |
| `Object` is an ambiguous reference | Write `UnityEngine.Object` |
| `Avatar` or `Random` is ambiguous | Use the full name or a `using` alias |
| Cannot convert `System.Action` to `Il2CppSystem.Action` | Make a `System.Action` first, then convert: `(Il2CppSystem.Action)new System.Action(() => { })` |
| Post-build copy fails | Game still running and holding the DLL |

## Mod doesn't load

- DLL must be in `Mods`, not `Plugins`, and not the LocalLow content `Mods` folder.
- Missing `MelonInfo` or `MelonGame`, or misspelled `MelonGame` strings.
- `typeof(...)` in `MelonInfo` doesn't point at the `MelonMod` class.
- BoneLib missing or older than the one you built against.
- Wrong target framework (must be `net6`).
- A dependency DLL missing from `UserLibs`.
- Built for a different game version than installed.

## Exceptions while running

| Symptom | Likely cause |
|---|---|
| `NullReferenceException` at startup | `Player.*` used before a level loaded |
| Works once, breaks after a level change | Cached object from the old level |
| `ObjectCollectedException` | Holding an IL2CPP object that was collected or destroyed |
| `MissingMethodException` / `TypeLoadException` | Built against a different BoneLib or game version |
| `InvalidCastException` or wrong values | C# cast on a proxy; use `TryCast<T>()` |
| `AddComponent` fails or returns null | Type not registered, or no `IntPtr` constructor |
| "Exception while invoking hook callback!" | Your BoneLib event handler threw; the stack follows |

## Events and patches

| Symptom | Likely cause |
|---|---|
| Effect happens several times per action | Subscribed again on every level load |
| Effect applies to NPCs or other players | Events fire for every instance; compare pointers |
| `OnLevelUnloaded` fires without a level change | Another `RigManager` was destroyed (multiplayer) |
| Harmony patch never runs | Inlined method, wrong overload, or the game uses another path |
| Patch error about a parameter not found | Parameter name doesn't match the original |
| Patch error "ambiguous match" | Add the argument type array |

## Spawning, assets, menu, notifications

| Symptom | Likely cause |
|---|---|
| Spawned item invisible | Scale left as `default` (zero); pass `Vector3.one` |
| Nothing spawns | Wrong barcode, pallet not installed, or before the warehouse is ready |
| `LoadEmbeddedAssetBundle` returns null | Resource name not exact, or file not marked `EmbeddedResource` |
| Asset works until the next level | Use `LoadPersistentAsset` |
| Menu value changes but nothing happens | Setting `Value` doesn't run the callback |
| Dialog invisible | `DialogData` without colours |
| Notification late or missing | Queued behind others, or no player rig yet |
| Quick menu setting keeps reverting | BoneLib re-enables it every frame |
| `Audio.SetMuffle` throws | Called before the UI rig existed |
| Fire rate effect vanishes | Applies per gun instance; reapply on grab |

## Crashes

A game crash with no managed stack trace is native. Usual causes: passing `null` where IL2CPP expects an object or nullable, touching a destroyed object, a custom component without the `IntPtr` constructor, a wrong native hook signature. Check Unity's `Player.log` and the newest MelonLoader log **before** relaunching.

## Narrowing it down

1. Remove other mods; keep BoneLib and yours.
2. Log at the top of each suspect method to find the last line reached.
3. Comment out half the feature and rebuild.
4. Try the game's own levels before modded ones.
5. After a game update, delete `MelonLoader\Il2CppAssemblies` and let it regenerate.

## Diagnostic code

```csharp
using BoneLib;
using MelonLoader;

public class Diagnostics : MelonMod
{
    public override void OnInitializeMelon()
    {
        LoggerInstance.Msg($"BoneLib {BoneLib.BuildInfo.Version}, android={HelperMethods.IsAndroid()}");
        Hooking.OnLevelLoaded += info =>
            LoggerInstance.Msg($"loaded '{info.title}' [{info.barcode}] hands={Player.HandsExist}");
        Hooking.OnLevelUnloaded += () => LoggerInstance.Msg("unloaded");
    }
}
```

Wrap a suspect call to see exactly what fails:

```csharp
try
{
    Player.RotatePlayer(90f);
}
catch (System.Exception e)
{
    LoggerInstance.Error(e.ToString());
}
```

## What to ask for when helping someone

The full `Latest.log`, PC or Quest, game version, BoneLib and MelonLoader versions, the list of installed mods, the exact steps, and the relevant source.
