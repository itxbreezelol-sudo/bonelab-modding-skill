# Giving avatars abilities

An avatar is content: it cannot carry your C#. An ability therefore comes from one of three places. None of the recipes here have been tried in game.

## Contents
- Choosing a route
- Route 1: stats only
- Route 2: UltEvents inside the avatar
- Route 3: a code mod that reads markers
- The ability mod
- Making it work in multiplayer

## Choosing a route

| Route | Players need | Can do | Limits |
|---|---|---|---|
| Stats | The avatar | Strength, speed, mass, size | Only what the avatar system has ([avatars.md](avatars.md)) |
| UltEvents | The avatar (works on Quest) | What the game lets UltEvents call: toggle objects, sounds, particles | No custom code; some calls are restricted |
| Code mod | The avatar and your mod | Anything a mod can do | PC, or Quest with LemonLoader |

## Route 1: stats only

"Abilities" like running fast or hitting hard are avatar stats, set on the Avatar script in the SDK. See [avatars.md](avatars.md). No scripting at all.

## Route 2: UltEvents inside the avatar

UltEvents (included in the Marrow SDK; docs at kybernetik.com.au/ultevents) lets a component in the prefab call methods on other objects without code. The pattern:

1. Put the effect (particle system, audio source, light) in a child object of the avatar.
2. Add an UltEvents event source that fires on the moment you want (the plugin ships components for triggers, collisions and lifecycle).
3. Point the event at the effect: `GameObject.SetActive`, `ParticleSystem.Play`, `AudioSource.Play`.

**Not verified:** which event source components BONELAB ships and runs on avatars, and which calls its security rules allow (Marrow SDK 1.2.1 tightened them). Build the smallest possible test first, a sound on one trigger, before designing around it. Community ability avatars exist but break across game updates more often than plain ones.

## Route 3: a code mod that reads markers

The reliable route when you want real behaviour. The avatar author adds **empty child objects** to the avatar prefab with agreed names; the mod looks for them on whatever avatar you wear. No scripts go into the pallet, and one mod serves any number of avatars.

| Marker name | Ability in the mod below |
|---|---|
| `Ability.Glow` | A light that follows the avatar |
| `Ability.InfiniteAmmo` | Reserve ammo refills |
| `Ability.Shockwave` | Raise both hands above your head to damage nearby NPCs |

In Unity: right-click the avatar root, *Create Empty*, give it the exact name, leave it enabled, pack the avatar.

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
