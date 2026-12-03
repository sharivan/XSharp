using System.Reflection;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Games;
using XSharp.Engine.Players;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed.Geometry;

internal static class X1CapsuleOverlaySmoke
{
    internal static int Run(BaseEngine engine, string? capture)
    {
        static void Require(bool test, string message) { if (!test) throw new InvalidOperationException(message); }
        void Mute() { for (int i = 0; i < 8; i++) if (engine.GetSoundChannelByIndex(i) is NAudioSoundChannel sound) sound.Muted = true; }
        int Cached(string field) => ((System.Collections.ICollection)typeof(BaseEngine).GetField(field, BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(engine)!).Count;
        Mute(); engine.Player.NoClip = true; engine.Player.InputLocked = true; engine.Player.Invincible = true;
        engine.Player.Origin = engine.Camera.Origin + new Vector(0, 40);
        engine.EquipArmor(ArmorLoadout.Empty);
        string inventory = engine.GameManager.CaptureState();
        int sounds = Cached("precachedSounds"), sheets = Cached("spriteSheets"), frames = 0;
        bool restored = false;
        var cues = new List<NativeSoundRequest>(); engine.NativeSoundRequested += cues.Add;
        foreach (var reward in Enum.GetValues<X1CapsuleReward>())
        {
            Run(reward, false);
            Run(reward, true);
        }
        Require(restored, "X1 overlay missed its engine save/restore check.");
        Require(cues.Count(c => c.Source == typeof(X1ArmorCapsuleOverlayEffect).FullName && c.Command == 0x44) == 5, "Wrong number of incoming overlay cues.");
        Require(sounds == Cached("precachedSounds") && sheets == Cached("spriteSheets"), "X1 overlays loaded late assets.");
        Require(engine.ROMPath == null, "X1 overlay read a runtime ROM.");
        Console.WriteLine(JsonSerializer.Serialize(new { x1CapsuleOverlays = true, fourParts = true, hadoukenMarker = true,
            inboundAndOutbound = true, frames, saveContinuation = restored, noLateAssets = true, noRom = true, muted = true }));
        return 0;

        void Run(X1CapsuleReward reward, bool outbound)
        {
            engine.GameManager.RestoreState(inventory);
            var effect = engine.Entities.Create<X1ArmorCapsuleOverlayEffect>(new { PlayerOwner = engine.Player, Reward = reward, Outbound = outbound }).Target;
            effect.Spawn(); bool granted = false; int updates = 0;
            string Observe() => JsonSerializer.Serialize(new { effect.ControlState, effect.SpriteSheetName,
                X = effect.Origin.X.RawValue, Y = effect.Origin.Y.RawValue, effect.Direction,
                effect.CurrentAnimationIndex, engine.RNG.Value, engine.PlayerHasHadouken, engine.PlayerArmorEquipment });
            while ((effect.Alive || effect.Spawning) && updates++ < 180)
            {
                BaseEngine.RunSingleFrame();
                if (!effect.Alive) continue;
                if (effect.Visible) frames++;
                bool nowGranted = reward == X1CapsuleReward.Hadouken ? engine.PlayerHasHadouken : engine.PlayerArmorParts != ArmorParts.None;
                if (nowGranted && !granted)
                    Require(!outbound && effect.ControlState is { Phase: X1ArmorCapsuleOverlayControl.Phase.Animate }, "Reward occurred outside the incoming marker.");
                granted |= nowGranted;
                if (!restored && reward == X1CapsuleReward.Hadouken && effect.ControlState is { Entry: 10 })
                {
                    string before = Observe(); int index = effect.Index;
                    using var saved = new MemoryStream();
                    using (var writer = new BinaryWriter(saved, System.Text.Encoding.UTF8, true)) engine.Serialize(writer);
                    for (int i = 0; i < 8; i++) BaseEngine.RunSingleFrame();
                    string expected = Observe();
                    saved.Position = 0; using (var reader = new BinaryReader(saved, System.Text.Encoding.UTF8, true)) engine.Deserialize(reader);
                    Mute(); effect = engine.Entities.OfType<X1ArmorCapsuleOverlayEffect>().Single(e => e.Index == index);
                    Require(before == Observe(), "X1 overlay state changed during restoration.");
                    for (int i = 0; i < 8; i++) BaseEngine.RunSingleFrame();
                    Require(expected == Observe(), "X1 overlay continuation diverged."); restored = true;
                }
                if (capture != null && reward == X1CapsuleReward.Body && !outbound && effect.ControlState is { Entry: 28 })
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(capture))!);
                    using var surface = ((DX9Engine)engine).Device.GetRenderTarget(0);
                    SharpDX.Direct3D9.Surface.ToFile(surface, capture, SharpDX.Direct3D9.ImageFileFormat.Png);
                    capture = null;
                }
            }
            Require(updates < 180 && granted == !outbound, "X1 overlay did not retire or granted the wrong reward.");
            if (reward == X1CapsuleReward.Hadouken) Require(engine.PlayerArmorParts == ArmorParts.None, "Hadouken incorrectly equipped arms.");
            BaseEngine.RunSingleFrame();
        }
    }
}
