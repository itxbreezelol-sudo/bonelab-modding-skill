# Recipes: complete feature mods

Each block is a whole mod file. They use only members listed in [bonelib-api.md](bonelib-api.md) and [marrow-runtime.md](marrow-runtime.md) plus standard Unity API. They compile against stand-in game files and have **not** been tried in game, so test each one before calling it working.

Rename the namespace and `MelonInfo` strings when you copy one. Keep one `MelonInfo` per assembly.

**These recipes are single-player.** In a BONELAB Fusion server some do nothing for clients and some are local only; see [fusion.md](fusion.md).

## Contents
- Spawn and throw
- Ammo refill while shooting
- NPC kill counter
- Zap what you look at
- Low gravity toggle
- Favourite avatar on every level
- Level picker with confirmation
- Wave spawner with cleanup
- Following light (custom component)

Project references needed beyond the template: `UnityEngine.PhysicsModule` (already there) and, for the avatar recipe, `Il2CppUniTask`.

## Spawn and throw

A menu button spawns a crowbar in front of you and throws it forward.

```csharp
using BoneLib;
using BoneLib.BoneMenu;
using MelonLoader;
using UnityEngine;

[assembly: MelonInfo(typeof(ThrowMod.Mod), "ThrowMod", "1.0.0", "YourName")]
[assembly: MelonGame("Stress Level Zero", "BONELAB")]

namespace ThrowMod
{
    public class Mod : MelonMod
    {
        private float _speed = 12f;

        public override void OnInitializeMelon()
        {
            Page page = Page.Root.CreatePage("Thrower", Color.yellow);
            page.CreateFloat("Speed", Color.white, _speed, 2f, 2f, 40f, v => _speed = v);
            page.CreateFunction("Throw crowbar", Color.green, Throw);
        }

        private void Throw()
        {
            Transform head = Player.Head;
            if (head == null) return;

            Vector3 direction = head.forward;
            HelperMethods.SpawnCrate(
                CommonBarcodes.Melee.Crowbar,
                head.position + direction,
                Quaternion.identity,
                Vector3.one,
                false,
                go =>
                {
                    Rigidbody body = go.GetComponentInChildren<Rigidbody>();
                    if (body != null) body.velocity = direction * _speed;
                });
        }
    }
}
```

## Ammo refill while shooting

Only shots from the player's own guns add reserve ammo.

```csharp
using BoneLib;
using BoneLib.BoneMenu;
using Il2CppSLZ.Marrow;
using MelonLoader;
using UnityEngine;

[assembly: MelonInfo(typeof(RefillMod.Mod), "RefillMod", "1.0.0", "YourName")]
[assembly: MelonGame("Stress Level Zero", "BONELAB")]

namespace RefillMod
{
    public class Mod : MelonMod
    {
        private MelonPreferences_Category _category;
        private MelonPreferences_Entry<bool> _enabled;

        public override void OnInitializeMelon()
        {
            _category = MelonPreferences.CreateCategory("RefillMod");
            _enabled = _category.CreateEntry("Enabled", false);

            Page page = Page.Root.CreatePage("Refill", Color.green);
            page.CreateBool("Refill while shooting", Color.white, _enabled.Value, v =>
            {
                _enabled.Value = v;
                _category.SaveToFile(false);
            });

            Hooking.OnPostFireGun += OnShot;
        }

        private void OnShot(Gun gun)
        {
            if (!_enabled.Value || !IsMine(gun)) return;

            AmmoInventory inv = AmmoInventory.Instance;
            if (inv == null) return;

            inv.AddCartridge(inv.lightAmmoGroup, 1);
            inv.AddCartridge(inv.mediumAmmoGroup, 1);
            inv.AddCartridge(inv.heavyAmmoGroup, 1);
        }

        private static bool IsMine(Gun gun)
        {
            if (gun == null || !Player.HandsExist) return false;
            Gun left = Player.GetComponentInHand<Gun>(Player.LeftHand);
            Gun right = Player.GetComponentInHand<Gun>(Player.RightHand);
            return (left != null && left.Pointer == gun.Pointer)
                || (right != null && right.Pointer == gun.Pointer);
        }
    }
}
```

## NPC kill counter

```csharp
using BoneLib;
using BoneLib.Notifications;
using Il2CppSLZ.Marrow.AI;
using MelonLoader;

[assembly: MelonInfo(typeof(CounterMod.Mod), "CounterMod", "1.0.0", "YourName")]
[assembly: MelonGame("Stress Level Zero", "BONELAB")]

namespace CounterMod
{
    public class Mod : MelonMod
    {
        private int _deaths;

        public override void OnInitializeMelon()
        {
            Hooking.OnNPCBrainDie += OnDeath;
            Hooking.OnLevelLoaded += info => _deaths = 0;
        }

        private void OnDeath(AIBrain brain)
        {
            _deaths++;
            if (_deaths % 5 != 0) return; // don't flood the notification queue

            Notifier.Send(new Notification
            {
                Title = "Kill counter",
                Message = $"{_deaths} NPCs down",
                ShowTitleOnPopup = true,
                PopupLength = 2f
            });
        }
    }
}
```

This counts every NPC death in the level, whoever caused it.

## Zap what you look at

Damages the NPC in front of your head.

```csharp
using BoneLib;
using BoneLib.BoneMenu;
using Il2CppSLZ.Marrow.AI;
using MelonLoader;
using UnityEngine;

[assembly: MelonInfo(typeof(ZapMod.Mod), "ZapMod", "1.0.0", "YourName")]
[assembly: MelonGame("Stress Level Zero", "BONELAB")]

namespace ZapMod
{
    public class Mod : MelonMod
    {
        public override void OnInitializeMelon()
        {
            Page page = Page.Root.CreatePage("Zap", Color.red);
            page.CreateFunction("Zap what I look at", Color.white, Zap);
        }

        private void Zap()
        {
            Transform head = Player.Head;
            if (head == null) return;

            int mask = (int)(GameLayers.ENEMY_COLLIDERS | GameLayers.DEFAULT);
            if (!Physics.Raycast(head.position, head.forward, out RaycastHit hit, 50f, mask)) return;

            AIBrain brain = hit.collider.GetComponentInParent<AIBrain>();
            if (brain == null)
            {
                LoggerInstance.Msg($"Hit {hit.collider.name}, no AIBrain above it");
                return;
            }

            brain.DealDamage(100f);
        }
    }
}
```

Where `AIBrain` sits in an NPC's hierarchy is not verified. If the log shows colliders with no brain above them, walk up to the root and search its children.

## Low gravity toggle

Saves the original value and restores it when switched off or when the mod unloads.

```csharp
using BoneLib;
using BoneLib.BoneMenu;
using MelonLoader;
using UnityEngine;

[assembly: MelonInfo(typeof(GravityMod.Mod), "GravityMod", "1.0.0", "YourName")]
[assembly: MelonGame("Stress Level Zero", "BONELAB")]

namespace GravityMod
{
    public class Mod : MelonMod
    {
        private Vector3 _original;
        private bool _active;
        private float _scale = 0.3f;

        public override void OnInitializeMelon()
        {
            Page page = Page.Root.CreatePage("Gravity", Color.blue);
            page.CreateBool("Low gravity", Color.white, false, Set);
            page.CreateFloat("Strength", Color.white, _scale, 0.1f, 0.1f, 1f, v =>
            {
                _scale = v;
                if (_active) Physics.gravity = _original * _scale;
            });

            Hooking.OnLevelLoaded += info =>
            {
                if (_active) Physics.gravity = _original * _scale;
            };
        }

        public override void OnDeinitializeMelon() => Set(false);

        private void Set(bool on)
        {
            if (on == _active) return;
            if (on) _original = Physics.gravity;
            _active = on;
            Physics.gravity = on ? _original * _scale : _original;
        }
    }
}
```

Levels or the game can set gravity themselves, which is why it is reapplied on load.

## Favourite avatar on every level

```csharp
using BoneLib;
using BoneLib.BoneMenu;
using Il2CppSLZ.Marrow.Warehouse;
using MelonLoader;
using System.Collections;
using UnityEngine;

[assembly: MelonInfo(typeof(FavAvatarMod.Mod), "FavAvatarMod", "1.0.0", "YourName")]
[assembly: MelonGame("Stress Level Zero", "BONELAB")]

namespace FavAvatarMod
{
    public class Mod : MelonMod
    {
        private MelonPreferences_Category _category;
        private MelonPreferences_Entry<string> _barcode;
        private object _pending;

        public override void OnInitializeMelon()
        {
            _category = MelonPreferences.CreateCategory("FavAvatarMod");
            _barcode = _category.CreateEntry("Barcode", "");

            Page page = Page.Root.CreatePage("Favourite avatar", Color.magenta);
            page.CreateFunction("Use Strong", Color.white, () => Choose(CommonBarcodes.Avatars.Strong));
            page.CreateFunction("Use Fast", Color.white, () => Choose(CommonBarcodes.Avatars.Fast));
            page.CreateFunction("Off", Color.red, () => Choose(""));

            Hooking.OnLevelLoaded += info => _pending = MelonCoroutines.Start(Apply());
            Hooking.OnLevelUnloaded += Cancel;
        }

        private void Choose(string barcode)
        {
            _barcode.Value = barcode;
            _category.SaveToFile(false);
        }

        private IEnumerator Apply()
        {
            yield return new WaitForSeconds(2f); // let the level finish setting up the player
            if (Player.RigManager == null || string.IsNullOrEmpty(_barcode.Value)) yield break;

            Player.RigManager.SwapAvatarCrate(new Barcode(_barcode.Value), true,
                (Il2CppSystem.Action<bool>)null);
        }

        private void Cancel()
        {
            if (_pending != null) MelonCoroutines.Stop(_pending);
            _pending = null;
        }
    }
}
```

The two-second wait is a guess that needs testing. Levels with a locked avatar may override the change.

## Level picker with confirmation

```csharp
using BoneLib;
using BoneLib.BoneMenu;
using Il2CppSLZ.Marrow.SceneStreaming;
using Il2CppSLZ.Marrow.Warehouse;
using MelonLoader;
using UnityEngine;

[assembly: MelonInfo(typeof(WarpMod.Mod), "WarpMod", "1.0.0", "YourName")]
[assembly: MelonGame("Stress Level Zero", "BONELAB")]

namespace WarpMod
{
    public class Mod : MelonMod
    {
        public override void OnInitializeMelon()
        {
            Page page = Page.Root.CreatePage("Warp", Color.cyan);
            Add(page, "BONELAB Hub", CommonBarcodes.Maps.BLHub);
            Add(page, "Museum Basement", CommonBarcodes.Maps.MuseumBasement);
            Add(page, "Gun Range", CommonBarcodes.Maps.GunRange);
            Add(page, "Baseline", CommonBarcodes.Maps.Baseline);
        }

        private static void Add(Page page, string title, string barcode)
        {
            page.CreateFunction(title, Color.white, () =>
                Menu.DisplayDialog("Travel?", $"Load {title}? Unsaved progress is lost.",
                    Dialog.QuestionIcon,
                    confirmAction: () => SceneStreamer.Load(
                        new Barcode(barcode),
                        new Barcode(CommonBarcodes.Maps.LoadDefault)),
                    denyAction: () => { }));
        }
    }
}
```

## Wave spawner with cleanup

Spawns NPCs on a timer until stopped or the level changes.

```csharp
using BoneLib;
using BoneLib.BoneMenu;
using MelonLoader;
using System.Collections;
using UnityEngine;

[assembly: MelonInfo(typeof(WaveMod.Mod), "WaveMod", "1.0.0", "YourName")]
[assembly: MelonGame("Stress Level Zero", "BONELAB")]

namespace WaveMod
{
    public class Mod : MelonMod
    {
        private object _waves;
        private int _size = 2;

        public override void OnInitializeMelon()
        {
            Page page = Page.Root.CreatePage("Waves", Color.red);
            page.CreateInt("Per wave", Color.white, _size, 1, 1, 6, v => _size = v);
            page.CreateFunction("Start", Color.green, Begin);
            page.CreateFunction("Stop", Color.yellow, End);
            Hooking.OnLevelUnloaded += End;
        }

        private void Begin()
        {
            End();
            _waves = MelonCoroutines.Start(Run());
        }

        private void End()
        {
            if (_waves != null) MelonCoroutines.Stop(_waves);
            _waves = null;
        }

        private IEnumerator Run()
        {
            var wait = new WaitForSeconds(20f);
            for (int wave = 0; wave < 10; wave++) // a cap keeps the level playable
            {
                Transform head = Player.Head;
                if (head == null) yield break;

                for (int i = 0; i < _size; i++)
                {
                    Vector3 pos = head.position + head.forward * 6f + head.right * (i - _size / 2f);
                    HelperMethods.SpawnCrate(CommonBarcodes.NPCs.EarlyExitZombie, pos,
                        Quaternion.identity, Vector3.one);
                }
                yield return wait;
            }
        }
    }
}
```

Spawn positions are not checked for walls or floor. Raycast down and forward before spawning if that matters.

## Following light (custom component)

```csharp
using System;
using BoneLib;
using BoneLib.BoneMenu;
using MelonLoader;
using UnityEngine;

[assembly: MelonInfo(typeof(LampMod.Mod), "LampMod", "1.0.0", "YourName")]
[assembly: MelonGame("Stress Level Zero", "BONELAB")]

namespace LampMod
{
    [RegisterTypeInIl2Cpp]
    public class FollowHead : MonoBehaviour
    {
        public FollowHead(IntPtr ptr) : base(ptr) { }

        private void LateUpdate()
        {
            Transform head = Player.Head;
            if (head != null) transform.position = head.position + head.forward * 0.3f;
        }
    }

    public class Mod : MelonMod
    {
        private GameObject _lamp;

        public override void OnInitializeMelon()
        {
            Page page = Page.Root.CreatePage("Head lamp", Color.white);
            page.CreateBool("On", Color.white, false, Set);
            Hooking.OnLevelUnloaded += () => _lamp = null; // the scene destroyed it
        }

        private void Set(bool on)
        {
            if (!on)
            {
                if (_lamp != null) UnityEngine.Object.Destroy(_lamp);
                _lamp = null;
                return;
            }

            if (_lamp != null) return;
            _lamp = new GameObject("HeadLamp");
            Light light = _lamp.AddComponent<Light>();
            light.range = 12f;
            light.intensity = 1.5f;
            _lamp.AddComponent<FollowHead>();
        }
    }
}
```

After a level change the toggle still shows "On" while the lamp is gone; press it twice, or recreate the lamp in `OnLevelLoaded`.
