// The only file that touches LabFusion types. Never call into it when Fusion is missing.
using LabFusion.Entities;
using LabFusion.Network;
using LabFusion.Network.Serialization;
using LabFusion.SDK.Modules;

namespace MyFusionMod
{
    internal static class FusionBridge
    {
        public static void Load()
        {
            ModuleManager.RegisterModule<MyModule>();
            Mod.SendWave = Send;
        }

        private static bool Send()
        {
            if (!NetworkInfo.HasServer) return false;

            MessageRelay.RelayModule<WaveMessage, WaveData>(new WaveData(), CommonMessageRoutes.ReliableToClients);
            return true;
        }
    }

    public class MyModule : Module
    {
        public override string Name => "MyFusionMod";
        public override string Author => "YourName";
        public override System.Version Version => new(1, 0, 0);

        protected override void OnModuleRegistered() => ModuleMessageManager.RegisterHandler<WaveMessage>();
    }

    // A wave carries no data: the sender id says who did it.
    public class WaveData : INetSerializable
    {
        public int? GetSize() => 0;
        public void Serialize(INetSerializer serializer) { }
    }

    public class WaveMessage : ModuleMessageHandler
    {
        private static readonly System.Collections.Generic.Dictionary<byte, System.DateTime> _last = new();

        protected override void OnHandleMessage(ReceivedMessage received)
        {
            if (!received.Sender.HasValue) return;
            byte sender = received.Sender.Value;

            var now = System.DateTime.UtcNow;
            if (_last.TryGetValue(sender, out var last) && (now - last).TotalSeconds < 2) return;
            _last[sender] = now;

            if (NetworkPlayerManager.TryGetPlayer(sender, out NetworkPlayer player))
                Mod.ShowWave(player.Username);
        }
    }
}
