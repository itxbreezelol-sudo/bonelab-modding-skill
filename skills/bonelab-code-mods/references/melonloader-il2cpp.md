# MelonLoader and IL2CPP

Sources: MelonLoader wiki (melonwiki.xyz: Quick Start, Attributes, Il2Cpp differences, Method Patching, Melon Preferences) and the Harmony documentation (harmony.pardeike.net).

## Contents
- How a mod is loaded
- Assembly attributes
- Lifecycle callbacks
- MelonEvents
- Logging
- Preferences
- Coroutines
- IL2CPP basics: proxies and casting
- Collections, arrays, strings, nullables
- Object lifetime and null checks
- Delegates and game events
- Custom components
- Harmony patching: attributes
- Harmony patching: injected parameters
- Harmony patching: manual, and limits
- Performance

## How a mod is loaded

MelonLoader reads every DLL in `<game>\Mods`, looks for the `MelonInfo` assembly attribute, checks `MelonGame`, creates one instance of the class named there, and calls its callbacks. BONELAB is compiled with IL2CPP, so there is no managed game code to link against: MelonLoader generates **proxy assemblies** in `MelonLoader\Il2CppAssemblies` on first launch, and Il2CppInterop forwards your calls to the native code.

## Assembly attributes

```csharp
using MelonLoader;

[assembly: MelonInfo(typeof(MyMod.Mod), "My Mod", "1.0.0", "Author", "https://optional.link")]
[assembly: MelonGame("Stress Level Zero", "BONELAB")]

namespace MyMod { public class Mod : MelonMod { } }
```

`MelonInfo` and `MelonGame` are required. `MelonInfo` takes the mod class, name, version (semver), author and an optional download link.

| Optional attribute | Effect |
|---|---|
| `MelonOptionalDependencies("OtherMod")` | Don't fail if that assembly is missing |
| `MelonAdditionalDependencies("OtherMod")` | Require an assembly you don't reference directly |
| `MelonIncompatibleAssemblies("OtherMod")` | Declare a conflict |
| `MelonPriority(100)` | Load order; lower number loads earlier, default 0, BoneLib uses -1000000 |
| `MelonColor(...)`, `MelonAuthorColor(...)` | Console colours |
| `MelonPlatform(...)`, `MelonPlatformDomain(...)` | Restrict platform or runtime |
| `VerifyLoaderVersion(0, 6, 0, true)` | Require a minimum MelonLoader version |
| `HarmonyDontPatchAll` | Stop automatic attribute patching |

## Lifecycle callbacks

| Method | When | Use for |
|---|---|---|
| `OnEarlyInitializeMelon()` | Registration, before support modules may be ready | Nothing that touches Unity or the game |
| `OnInitializeMelon()` | MelonLoader fully initialised | Preferences, menu, BoneLib subscriptions |
| `OnLateInitializeMelon()` | After Unity's first `Start` messages | Work that needs started objects |
| `OnUpdate()` | Every frame | Input polling, timers. Keep tiny |
| `OnFixedUpdate()` | Every physics step | Forces and other physics |
| `OnLateUpdate()` | After all `OnUpdate` | Following transforms |
| `OnSceneWasLoaded(int, string)`, `OnSceneWasInitialized`, `OnSceneWasUnloaded` | Unity scenes | Prefer BoneLib's level events |
| `OnGUI()` | IMGUI events | Flat-screen only; useless in the headset |
| `OnPreferencesSaved()`, `OnPreferencesLoaded()` | Config written or read | React to external edits |
| `OnDeinitializeMelon()` | Mod unregistered, and before the game closes | Undo changes, stop coroutines |
| `OnApplicationQuit()` | Game told to close | Final cleanup |

`OnApplicationStart` appears in old examples and is obsolete.

## MelonEvents

The same moments are available as events in `MelonLoader.MelonEvents`, with a priority argument, and they unsubscribe themselves if your mod is deinitialised:

```csharp
MelonEvents.OnUpdate.Subscribe(Tick, 100);   // higher number = runs later
MelonEvents.OnUpdate.Unsubscribe(Tick);

static void Tick() { }
```

This lets you add a per-frame callback only while a feature is on, instead of checking a flag every frame.

## Logging

Inside the mod class: `LoggerInstance.Msg(...)`, `.Warning(...)`, `.Error(...)`. From static code or another class:

```csharp
Melon<Mod>.Logger.Msg("from a static method");
```

Output goes to the console window and `MelonLoader\Latest.log`. Log once per event, not once per frame.

## Preferences

```csharp
private MelonPreferences_Category _category;
private MelonPreferences_Entry<bool> _enabled;
private MelonPreferences_Entry<float> _strength;

public override void OnInitializeMelon()
{
    _category = MelonPreferences.CreateCategory("MyMod");
    _enabled = _category.CreateEntry("Enabled", true);
    _strength = _category.CreateEntry("Strength", 1f);
}

private void SetEnabled(bool value)
{
    _enabled.Value = value;
    _category.SaveToFile(false); // false = don't log
}
```

- Stored in `UserData/MelonPreferences.cfg`. `CreateCategory` returns the existing category if there is one.
- Entry types must be serialisable by Tomlet (bools, numbers, strings, enums and simple types).
- Values are saved automatically on quit; save explicitly when they change, because a Quest app is often just killed.
- `_strength.OnEntryValueChanged.Subscribe((oldValue, newValue) => { });` fires whenever the value is **set**, even to the same value.
- A separate file for large mods:

```csharp
_category.SetFilePath("UserData/MyMod.cfg");  // also loads that file
_category.SaveToFile(false);
```

Create entries before building the menu so the menu shows saved values.

## Coroutines

`MelonMod` is not a `MonoBehaviour` and IL2CPP cannot run a managed `IEnumerator` with `StartCoroutine`, so use `MelonCoroutines`:

```csharp
object token = MelonCoroutines.Start(Countdown());
MelonCoroutines.Stop(token);

private System.Collections.IEnumerator Countdown()
{
    yield return new WaitForSeconds(3f);
    LoggerInstance.Msg("done");
}
```

- `yield return null` waits one frame.
- A coroutine outlives level changes. Keep the token, stop it in `OnLevelUnloaded`, and null-check your objects after every `yield`.
- A repeating task is a `while` loop with a `WaitForSeconds`, which is far cheaper than a timer in `OnUpdate`.
- Create the `WaitForSeconds` once outside the loop to avoid an allocation per iteration.

## IL2CPP basics: proxies and casting

A proxy object is a managed wrapper around a native pointer. Consequences:

| Do | Not | Because |
|---|---|---|
| `obj.TryCast<T>()` (null if wrong) or `obj.Cast<T>()` (throws) | `obj as T`, `(T)obj`, `obj is T` | C# casts only see the wrapper's managed type |
| `Il2CppType.Of<T>()` when a method wants a type object | `typeof(T)` | `typeof` gives the managed type |
| `a.Pointer == b.Pointer` when in doubt | `ReferenceEquals(a, b)` | Two wrappers can point at one object |
| `component.GetComponent<T>()` | | Generic methods work normally |

Game **fields** appear as C# properties on the proxy. Method bodies in the proxies are stubs, so you see signatures, not logic.

## Collections, arrays, strings, nullables

- Game lists are `Il2CppSystem.Collections.Generic.List<T>`. LINQ does not work on them; loop with `for (int i = 0; i < list.Count; i++)`.
- Game arrays are `Il2CppReferenceArray<T>` (objects) or `Il2CppStructArray<T>` (value types). `new Il2CppReferenceArray<T>(length)` creates one, and managed arrays convert implicitly to them.
- Most game methods taking `System.String` take a normal `string`; where the signature says `Il2CppSystem.String`, cast: `(Il2CppSystem.String)"text"`.
- Nullable parameters are `Il2CppSystem.Nullable<T>`:

```csharp
var scale = new Il2CppSystem.Nullable<Vector3>(Vector3.one);
var noGroup = new Il2CppSystem.Nullable<int>();   // "no value"
```

Passing a plain C# `null` for one of these can crash the game.

## Object lifetime and null checks

- Unity's overloaded `==` makes a destroyed object compare equal to `null`. `?.` and `??` skip that overload, so for Unity objects write `if (obj != null)`.
- A level change destroys scene objects. Drop cached references in `Hooking.OnLevelUnloaded`.
- To keep your own object across levels, `Object.DontDestroyOnLoad(go)`; for assets, set `hideFlags = HideFlags.DontUnloadUnusedAsset`.
- A managed delegate you hand to the game should be kept in a field while the game may call it.

## Delegates and game events

Game methods take `Il2CppSystem.Action`. Wrap a managed delegate:

```csharp
component.AddAction(new System.Action<Component>(c => LoggerInstance.Msg(c.name)));
```

C# `+=` does not work on a game's event. Call the generated `add_X` / `remove_X` methods:

```csharp
thing.add_onSomething(new System.Action<int>(OnSomething));
thing.remove_onSomething(new System.Action<int>(OnSomething));
```

If IL2CPP stripped `add_`/`remove_`, combine the delegate field yourself with `CombineImpl`. `component` and `thing` above are placeholders. UnityEvents take a wrapped action the same way: `button.onClick.AddListener(new System.Action(() => { }));`.

BoneLib's own `Hooking` events are ordinary C# events, so `+=` is right for those.

## Custom components

```csharp
using System;
using MelonLoader;
using UnityEngine;

[RegisterTypeInIl2Cpp]
public class Spinner : MonoBehaviour
{
    public Spinner(IntPtr ptr) : base(ptr) { }

    public float speed = 90f;

    private void Update() => transform.Rotate(0f, speed * Time.deltaTime, 0f);
}

// usage
// var spinner = gameObject.AddComponent<Spinner>();
// spinner.speed = 180f;
```

Rules from the wiki:

1. Inherit from a non-abstract IL2CPP class.
2. Have a constructor taking `IntPtr` that passes it to the base.
3. Register before first use: `[RegisterTypeInIl2Cpp]` **or** `ClassInjector.RegisterTypeInIl2Cpp<Spinner>()`. The attribute also registers parent types of yours.
4. Components are created by `AddComponent`, not `new`. (Only plain injected objects you construct yourself need the `ClassInjector.DerivedConstructorPointer` constructor.)

Limits:

- Virtual methods can't be overridden.
- Only instance methods and a few field types are visible to IL2CPP; properties, events and static members are not.
- Put `[HideFromIl2Cpp]` (from `Il2CppInterop.Runtime.Attributes`) on methods with managed-only parameter or return types.
- A field the game must see is declared as `Il2CppValueField<T>` (from `Il2CppInterop.Runtime.InteropTypes.Fields`) and read through `.Value`. Plain fields like `speed` above work from your own C# code.
- To implement a game interface: `[RegisterTypeInIl2CppWithInterfaces(typeof(ISomething))]`.

## Harmony patching: attributes

MelonLoader uses HarmonyX and applies attribute patches in your assembly automatically; don't call `PatchAll()`.

```csharp
using HarmonyLib;
using Il2CppSLZ.Marrow;

[HarmonyPatch(typeof(Gun), nameof(Gun.OnFire))]
internal static class GunFirePatch
{
    private static void Postfix(Gun __instance)
    {
        // runs after every shot, from any gun, including NPC guns
    }
}
```

| Patch method | Runs | Can do |
|---|---|---|
| `Prefix` | Before the original | Change arguments (`ref`), return `false` to skip the original |
| `Postfix` | After | Read or change the result (`ref __result`) |
| `Finalizer` | Even when the original throws | Observe or swallow the exception |

Overloads need the argument types: `[HarmonyPatch(typeof(T), "Name", new[] { typeof(int) })]`.

Skipping the original with a prefix is the most fragile thing you can do: the game and other mods expect it to run. Prefer changing arguments or results.

## Harmony patching: injected parameters

| Parameter name | Gives you |
|---|---|
| `__instance` | The object (absent for static methods) |
| `__result` (`ref` to change) | Return value |
| same name as the original's parameter, or `__0`, `__1` | That argument; add `ref` to change it |
| `__state` | Pass a value from your prefix to your postfix in the same class |
| `__runOriginal` | Whether the original ran |
| `__originalMethod` | The patched `MethodBase` |

Parameter names must match the proxy exactly, or patching fails with an error naming the parameter. `___field` injection is for real private fields; on IL2CPP proxies, use `__instance.fieldName`.

```csharp
using HarmonyLib;
using Il2CppSLZ.Marrow;

[HarmonyPatch(typeof(AmmoInventory), nameof(AmmoInventory.AddCartridge))]
internal static class DoubleAmmoPatch
{
    // __1 is the second argument: the cartridge count
    private static void Prefix(ref int __1) => __1 *= 2;
}
```

Every patch on a game method in this example style depends on the signature being right; confirm in ILSpy.

## Harmony patching: manual, and limits

Manual patching chooses the target at runtime:

```csharp
var original = typeof(Gun).GetMethod(nameof(Gun.OnFire));
var postfix = typeof(Mod).GetMethod(nameof(AfterFire),
    System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic);
HarmonyInstance.Patch(original, postfix: new HarmonyMethod(postfix));
```

Or use BoneLib's `Hooking.CreateHook(original, hook, isPrefix)`. MelonLoader unpatches your patches automatically if the mod is deinitialised.

Limits:

- **Transpilers don't work** on IL2CPP: there is no IL to rewrite.
- Small methods may be inlined by the IL2CPP compiler; a patch on them never runs. Patch a caller.
- Calls that stay inside native code can bypass a patch.
- Native hooks (`NativeHook<T>`) exist for methods Harmony can't reach. They work with raw pointers; a mistake crashes the game, so use them last.
- Wrap patch bodies in `try/catch` when they touch objects that may be missing.

## Performance

| Avoid in per-frame or per-shot code | Instead |
|---|---|
| `FindObjectOfType`, `GameObject.Find` | Cache on level load |
| `GetComponent` on the same object each frame | Cache the component |
| LINQ, `new` lists, string interpolation | Preallocate; build strings only when shown |
| Logging | Log on state changes |
| An `OnUpdate` that mostly does nothing | A coroutine, a BoneLib event, or `MelonEvents` subscribe while active |
