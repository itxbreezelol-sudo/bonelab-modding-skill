// Starter mod: while enabled, any gun you grab gets a custom fire rate.
// Shows the usual pieces: preferences, BoneMenu, a BoneLib event, filtering to
// the local player, and a notification.

using BoneLib;
using BoneLib.BoneMenu;
using BoneLib.Notifications;
using Il2CppSLZ.Marrow;
using MelonLoader;
using UnityEngine;

[assembly: MelonInfo(typeof(MyBonelabMod.Mod), "MyBonelabMod", "1.0.0", "YourName")]
[assembly: MelonGame("Stress Level Zero", "BONELAB")]

namespace MyBonelabMod
{
    public class Mod : MelonMod
    {
        private MelonPreferences_Category _category;
        private MelonPreferences_Entry<bool> _enabled;
        private MelonPreferences_Entry<float> _rpm;

        public override void OnInitializeMelon()
        {
            _category = MelonPreferences.CreateCategory("MyBonelabMod");
            _enabled = _category.CreateEntry("Enabled", true);
            _rpm = _category.CreateEntry("Rpm", 900f);

            BuildMenu();
            Hooking.OnGripAttached += OnGripAttached;
        }

        private void BuildMenu()
        {
            Page page = Page.Root.CreatePage("My Mod", Color.cyan);

            page.CreateBool("Enabled", Color.white, _enabled.Value, value =>
            {
                _enabled.Value = value;
                _category.SaveToFile(false);
            });

            // start, increment, min, max
            page.CreateFloat("Fire rate (RPM)", Color.white, _rpm.Value, 100f, 100f, 3000f, value =>
            {
                _rpm.Value = value;
                _category.SaveToFile(false);
            });

            page.CreateFunction("Apply to held guns", Color.green, () =>
            {
                bool left = ApplyTo(Player.LeftHand);
                bool right = ApplyTo(Player.RightHand);
                if (left || right) NotifyApplied();
            });
        }

        private void OnGripAttached(Grip grip, Hand hand)
        {
            if (_enabled.Value && IsLocalHand(hand))
                ApplyTo(hand);
        }

        // Grip events can come from any Hand (e.g. other players in Fusion),
        // so compare native pointers.
        private static bool IsLocalHand(Hand hand)
        {
            if (hand == null || !Player.HandsExist) return false;
            return hand.Pointer == Player.LeftHand.Pointer || hand.Pointer == Player.RightHand.Pointer;
        }

        private bool ApplyTo(Hand hand)
        {
            if (hand == null) return false;

            Gun gun = Player.GetComponentInHand<Gun>(hand);
            if (gun == null) return false;

            gun.SetRpm(_rpm.Value);
            return true;
        }

        // Only from the menu button: grips attach too often to notify on each.
        private void NotifyApplied()
        {
            Notifier.Send(new Notification
            {
                Title = "My Mod",
                Message = $"Fire rate set to {_rpm.Value:0} RPM",
                ShowTitleOnPopup = true,
                Type = NotificationType.Success,
                PopupLength = 1.5f
            });
        }
    }
}
