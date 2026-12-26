using System.Reflection;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Players;
using XSharp.Engine.Sound;

internal static class BusterProfileSmoke
{
    internal static int Run(BaseEngine engine)
    {
        var profile = engine.PlayerBuster;
        if (profile.SourceGame == OriginalGame.X2)
            X2BusterArtSmoke.Verify(engine);
        var common = engine.CommonAudio;
        var playerProfile = engine.PlayerProfile;
        var physics = engine.PlayerPhysics;
        if (profile.SourceGame == null || !engine.HasNativeSoundAssets(profile.SourceGame.Value))
            throw new InvalidOperationException("Select --buster-profile with XSHARP_BUSTER=x1/x2/x3 and installed native assets.");
        int cached = ((System.Collections.ICollection) typeof(BaseEngine).GetField("precachedSounds", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!).Count;
        var cues = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += cues.Add;
        engine.Player.ShootLemon();
        BaseEngine.RunSingleFrame();
        engine.Player.ShootSemiCharged();
        BaseEngine.RunSingleFrame();
        engine.Player.ShootCharged();
        BaseEngine.RunSingleFrame();
        var shots = cues.Where(c => c.Action.StartsWith("Buster ")).ToArray();
        if (shots.Length != 3 || shots.Any(c => c.Game != profile.SourceGame || c.ChannelIndex != 1) ||
            !new byte[] { 1, 4, profile.SourceGame == OriginalGame.X1 ? (byte) 2 : (byte) 5 }.SequenceEqual(shots.Select(c => c.Command)))
            throw new InvalidOperationException("Profile shots lost their source bank or initialization cue.");
        using var saved = new MemoryStream();
        using (var writer = new BinaryWriter(saved, System.Text.Encoding.UTF8, true))
            engine.Serialize(writer);
        string[] before = engine.Entities.OfType<BusterWeapon>().Where(s => s.Alive).Select(s => s.CurrentAnimation.Name).ToArray();
        bool x2 = profile is MegaManX2BusterProfile;
        if (x2 && (!before.Contains("X2/SemiChargedShotNative") || !before.Contains("X2/ChargedShotNative")))
            throw new InvalidOperationException("Unarmored X2 charges did not use both native sequences.");
        var expected = new List<string>();
        for (int i = 0; i < 4; i++)
        {
            BaseEngine.RunSingleFrame();
            if (x2) expected.Add(ChargeState());
        }
        // Simulate a host that selected another profile before restoring the state.
        // Use the loading scope so this also exercises the real profile setters.
        using ((IDisposable)typeof(BaseEngine).GetMethod("BeginAssetPrecache",
            BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(engine, null)!)
        {
            engine.PlayerProfile = PlayerProfile.Custom;
            engine.PlayerBuster = BusterProfile.Custom;
            engine.CommonAudio = CommonAudioProfile.Custom;
        }
        saved.Position = 0;
        using (var reader = new BinaryReader(saved, System.Text.Encoding.UTF8, true))
            engine.Deserialize(reader);
        string[] restored = engine.Entities.OfType<BusterWeapon>().Where(s => s.Alive).Select(s => s.CurrentAnimation.Name).ToArray();
        if (engine.PlayerProfile != playerProfile || engine.PlayerPhysics != physics || engine.Player.Physics != physics || engine.PlayerBuster != profile || engine.CommonAudio != common || !before.SequenceEqual(restored) || cues.Count(c => c.Action.StartsWith("Buster ")) != 3)
            throw new InvalidOperationException("Restoring the profile or shot state changed art or replayed firing audio.");
        foreach (string expectedFrame in expected)
        {
            BaseEngine.RunSingleFrame();
            if (ChargeState() != expectedFrame)
                throw new InvalidOperationException("Restored X2 buster diverged during preparation.");
        }
        if (((System.Collections.ICollection) typeof(BaseEngine).GetField("precachedSounds", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!).Count != cached)
            throw new InvalidOperationException("Buster actions loaded uncached assets.");
        Console.WriteLine(JsonSerializer.Serialize(new
        {
            playerProfile = playerProfile.Name,
            physics = physics.Name,
            busterProfile = profile.Name,
            stage = engine.CurrentGame.ToString(),
            source = profile.SourceGame.ToString(),
            shots = 3,
            cached,
            stateRoundTrip = true
        }));
        return 0;

        string ChargeState() => string.Join('|', engine.Entities.OfType<X2StoredBuster>()
            .Where(s => s.Alive).OrderBy(s => s.Index)
            .Select(s => $"{s.Index} {s.OriginalState} {s.Origin} {s.Velocity} {s.Visible} {s.CurrentAnimation.CurrentFrame} {s.Damage}"));
    }
}
