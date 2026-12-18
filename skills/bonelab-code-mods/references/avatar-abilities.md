# Giving avatars abilities

An avatar is content: it cannot carry your C#. A code mod gives it abilities by **reading markers** on the avatar being worn, which this file covers. The two code-free routes belong to the Marrow SDK skill. **If a skill named `bonelab-marrow-sdk` appears in your available skills, load it with the Skill tool** for them. None of the recipes here have been tried in game.

| Route | Players need | Where it lives |
|---|---|---|
| Stats only (strength, speed, mass, size) | The avatar | `bonelab-marrow-sdk`, `references/avatars.md` |
| UltEvents inside the avatar (toggle objects, sounds, particles) | The avatar; works on Quest | `bonelab-marrow-sdk`, `references/avatars.md` |
| **A code mod that reads markers** | The avatar and your mod | this file; PC, or Quest with LemonLoader |

## Contents
- The marker approach
- The ability mod
- Making it work in multiplayer

## The marker approach

The reliable route when you want real behaviour. The avatar author adds **empty child objects** to the avatar prefab with agreed names; the mod looks for them on whatever avatar you wear. No scripts go into the pallet, and one mod serves any number of avatars.

| Marker name | Ability in the mod below |
|---|---|
| `Ability.Glow` | A light that follows the avatar |
| `Ability.InfiniteAmmo` | Reserve ammo refills |
| `Ability.Shockwave` | Raise both hands above your head to damage nearby NPCs |

For the author: in Unity, right-click the avatar root, *Create Empty*, give it the exact name, leave it enabled, and pack the avatar. Making and packing the avatar is covered in the Marrow SDK skill.

## The ability mod

It checks the worn avatar twice a second instead of relying on an event, so it also catches the avatar you start a level with.

```csharp
using System.Collections;
using BoneLib;
using Il2CppSLZ.Marrow;
using Il2CppSLZ.Marrow.AI;
using MelonLoader;
using UnityEngine;

[assembly: MelonInfo(typeof(AvatarAbilities.Mod), "AvatarAbilities", "1.0.0", "YourName")]
[assembly: MelonGame("Stress Level Zero", "BONELAB")]

namespace AvatarAbilities
{
    public class Mod : MelonMod
    {
        private System.IntPtr _avatar;
        private bool _glow, _ammo, _shockwave, _armed = true;
        private float _nextShockwave;
        private GameObject _light;

        public override void OnInitializeMelon()
        {
            MelonCoroutines.Start(Watch());
            Hooking.OnLevelUnloaded += () => { _avatar = System.IntPtr.Zero; _light = null; };
        }

        private IEnumerator Watch()
        {
            var wait = new WaitForSeconds(0.5f);
            while (true)
            {
                yield return wait;
                if (Player.RigManager == null) continue;

                var avatar = Player.RigManager.avatar;
                if (avatar == null || avatar.Pointer == _avatar) continue;
                _avatar = avatar.Pointer;
                Apply(avatar.transform);
            }
        }

        private void Apply(Transform root)
        {
            _glow = _ammo = _shockwave = false;
            var children = root.GetComponentsInChildren<Transform>(true);
            for (int i = 0; i < children.Length; i++)
            {
                switch (children[i].name)
                {
                    case "Ability.Glow": _glow = true; break;
                    case "Ability.InfiniteAmmo": _ammo = true; break;
                    case "Ability.Shockwave": _shockwave = true; break;
                }
            }

            if (_light != null) Object.Destroy(_light);
            _light = null;
            if (_glow)
            {
                _light = new GameObject("AbilityGlow");
                Light light = _light.AddComponent<Light>();
                light.range = 6f;
                light.intensity = 2f;
            }
        }

        public override void OnUpdate()
        {
            Transform head = Player.Head;
            if (head == null || !Player.HandsExist) return;

            if (_light != null) _light.transform.position = head.position;

            if (_ammo && Time.frameCount % 120 == 0)
            {
                AmmoInventory inv = AmmoInventory.Instance;
                if (inv != null)
                {
                    inv.AddCartridge(inv.lightAmmoGroup, 10);
                    inv.AddCartridge(inv.mediumAmmoGroup, 10);
                    inv.AddCartridge(inv.heavyAmmoGroup, 10);
                }
            }

            if (!_shockwave) return;

            float top = head.position.y + 0.15f;
            bool raised = Player.LeftHand.transform.position.y > top && Player.RightHand.transform.position.y > top;
            if (!raised) { _armed = true; return; }
            if (!_armed || Time.time < _nextShockwave) return;

            _armed = false;
            _nextShockwave = Time.time + 3f;
            Shockwave(head.position);
        }

        private void Shockwave(Vector3 center)
        {
            var hits = Physics.OverlapSphere(center, 5f, (int)GameLayers.ENEMY_COLLIDERS);
            var done = new System.Collections.Generic.HashSet<System.IntPtr>();
            for (int i = 0; i < hits.Length; i++)
            {
                AIBrain brain = hits[i].GetComponentInParent<AIBrain>();
                if (brain != null && done.Add(brain.Pointer)) brain.DealDamage(40f);
            }
        }
    }
}
```

Project references beyond the template: none, `UnityEngine.PhysicsModule` is already there.

Things to check in game: that the hand transforms follow your hands as expected, the height margin for the gesture, and whether the `AIBrain` is above the colliders hit (see the zap recipe in [recipes.md](recipes.md)).

Variations: react to grips with `Hooking.OnGripAttached` (check the hand is yours), add a BoneMenu button as a second trigger, or keep a per-barcode table if you can't edit the avatar.

## Making it work in multiplayer

Other players run their own copy of the game, so your light and shockwave exist only for you. For BONELAB Fusion:

**If a skill named `bonelab-fusion-mods` is in your available skills, load it with the Skill tool** and use its `references/avatar-abilities.md`: it syncs markers-based abilities with module messages, and also covers Fusion's `RPCEvent` components that sync UltEvent abilities placed on the avatar without any code mod.

Without that skill, follow [fusion.md](fusion.md). In short: apply passive visual abilities on every player's rig from the markers, send a message for active ones, and turn damage or ammo abilities off in gamemodes and other people's servers.
