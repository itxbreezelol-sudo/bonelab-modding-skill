// "Wave" button: tells everyone in the server. Works alone when Fusion is missing.
// No LabFusion types in this file.
using System.Runtime.CompilerServices;
using BoneLib.BoneMenu;
using BoneLib.Notifications;
using MelonLoader;
using UnityEngine;

[assembly: MelonInfo(typeof(MyFusionMod.Mod), "MyFusionMod", "1.0.0", "YourName")]
[assembly: MelonGame("Stress Level Zero", "BONELAB")]
[assembly: MelonOptionalDependencies("LabFusion")]

namespace MyFusionMod
{
    public class Mod : MelonMod
    {
        // Filled in by FusionBridge. Returns false when there is no server.
        public static System.Func<bool> SendWave;

        public override void OnInitializeMelon()
        {
            if (FindMelon("LabFusion", "Lakatrazz") != null) LoadFusion();

            Page page = Page.Root.CreatePage("Wave", Color.cyan);
            page.CreateFunction("Wave at everyone", Color.white, () =>
            {
                if (SendWave == null || !SendWave()) ShowWave("You");
            });
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void LoadFusion() => FusionBridge.Load();

        public static void ShowWave(string who) => Notifier.Send(new Notification
        {
            Title = "Wave",
            Message = $"{who} waved",
            ShowTitleOnPopup = true,
            PopupLength = 2f
        });
    }
}
