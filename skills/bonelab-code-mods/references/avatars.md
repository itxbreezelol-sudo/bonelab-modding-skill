# Avatars from code

Controlling and detecting avatars from a C# mod. **Making** an avatar (Unity, import settings, the Avatar component, stats, sounds, packing) is content work for the Marrow SDK. **If a skill named `bonelab-marrow-sdk` appears in your available skills, load it with the Skill tool** for that. Without it, fetch the official docs at `https://raw.githubusercontent.com/StressLevelZero/MarrowSDK/main/Docs/Avatars.md` and say the answer comes from them.

## Contents
- Avatars from code
- Avatar events in detail
- Abilities
- Sources

## Avatars from code

`Avatar` is `Il2CppSLZ.VRMK.Avatar`. Vanilla barcodes are in `BoneLib.CommonBarcodes.Avatars` (see [barcodes.md](barcodes.md)); a custom avatar uses its own barcode string.

**React to an avatar change:**

```csharp
Hooking.OnSwitchAvatarPostfix += avatar =>
{
    if (avatar != null) LoggerInstance.Msg($"Now wearing {HelperMethods.GetCleanObjectName(avatar.name)}");
};
```

This fires for any rig that switches. For the local player only, compare `avatar.Pointer` with `Player.Avatar.Pointer` after checking `Player.RigManager != null`.

**Switch the player's avatar by barcode:**

```csharp
if (Player.RigManager != null)
{
    Player.RigManager.SwapAvatarCrate(
        new Barcode(CommonBarcodes.Avatars.Strong), true, (Il2CppSystem.Action<bool>)null);
}
```

`SwapAvatarCrate` returns a `UniTask<bool>`, so reference `MelonLoader\Il2CppAssemblies\Il2CppUniTask.dll`. The meaning of the `bool` argument is not verified; check it in ILSpy.

**Change stats.** The members below come from the community mod [AvatarStatsLoader](https://github.com/FirEmerald/AvatarStatsLoader) (MIT), not from official docs. Confirm them in ILSpy.

- Stat fields: `_agility`, `_strengthUpper`, `_strengthLower`, `_vitality`, `_speed`, `_intelligence`
- Mass fields: `_massChest`, `_massPelvis`, `_massHead`, `_massArm`, `_massLeg`, `_massTotal` (total = chest + pelvis + head + 2 × (arm + leg))
- The game computes them in `ComputeBaseStats()` and `ComputeMass(float normalizeTo82)`; override after with a postfix
- That mod applies changes to the current avatar with `Player.RigManager.SwapAvatar(avatar)`, because reloading the crate recomputes the originals

```csharp
using HarmonyLib;
using Il2CppSLZ.VRMK;

[HarmonyPatch(typeof(Avatar), "ComputeBaseStats")]
internal static class FasterAvatarPatch
{
    private static void Postfix(Avatar __instance)
    {
        __instance._speed *= 1.5f; // every rig's avatar, NPC rigs included
    }
}
```

## Avatar events in detail

BoneLib's `OnSwitchAvatarPrefix` and `OnSwitchAvatarPostfix` are a prefix and a postfix on `RigManager.SwitchAvatar`. The handler receives only the new `Avatar`, so in multiplayer it also runs for other players' rigs. To act on your own avatar only, you can compare with the live one in the postfix. **Untested:** this works only if `RigManager.avatar` already holds the new avatar when the postfix runs. Log both pointers on one switch to confirm before relying on it, or the filter will silently reject everything:

```csharp
Hooking.OnSwitchAvatarPostfix += avatar =>
{
    if (avatar == null || Player.RigManager == null) return;
    if (avatar.Pointer != Player.Avatar.Pointer) return; // someone else's rig
    LoggerInstance.Msg($"Now wearing {HelperMethods.GetCleanObjectName(avatar.name)}");
};
```

A level load may or may not raise the event for the starting avatar; test it, and if you need the initial one, also read `Player.Avatar` in `OnLevelLoaded`.

Changing stats on the avatar object changes that instance only. Switching away and back builds a new one, so reapply from the event, and keep the original values if the feature can be turned off.

A complete "favourite avatar" mod is in [recipes.md](recipes.md).

## Abilities

To give an avatar powers beyond its stats, see [avatar-abilities.md](avatar-abilities.md).

## Sources

- Community: [AvatarStatsLoader](https://github.com/FirEmerald/AvatarStatsLoader) (MIT) for the stat and mass field names; Avatar Extender for hand-set stats.
- Official avatar-making docs: github.com/StressLevelZero/MarrowSDK, `Docs/Avatars.md` and `Docs/AvatarScript.md`.
