using System.Buffers.Binary;
using System.Security.Cryptography;
using Moq;
using XSharp.Engine;
using XSharp.Engine.Entities.Effects;
using XSharp.Graphics;
using Xunit;

namespace XSharp.Tests;

public sealed partial class DopplerSigmaLayerTests
{
    private sealed record ChargeReference(string States, string Overlap, string Gauge, string Output, LiftWindow[] Windows);

    [FinalRoom]
    [InlineData(true)]
    [InlineData(false)]
    public void ChargeParticlesCoverThePlayerUntilReleaseAndRespectTheHighPlanes(bool banks)
    {
        using var stage = new PackagedStage(true, keepFrames: true, nativeCameraBounds: true) { IncludePlayerBanks = banks };
        var game = stage.Game;
        using var page = new LiftPageScan(game);
        CapturedFight(stage, 3);
        RestoreLiftSlots(game);
        RestoreLiftLights(game);
        var particles = game.GetSpriteSheetByName("X3 Native Charge Particles");
        var frames = Enumerable.Range(0, particles.FrameCount).Select(i => particles.GetFrame(i).Texture).ToList();
        var hp = game.GetSpriteSheetByName("HP");
        var gauge = Enumerable.Range(0, hp.FrameCount).Select(i => hp.GetFrame(i).Texture).ToHashSet();
        var reference = Read<ChargeReference>("particles");
        using var states = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        using var contacts = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        using var hud = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        using var display = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        using var coverage = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        using var colors = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        Span<byte> entry = stackalloc byte[6];
        for (int t = 1; t <= 185; t++)
        {
            page.Begin();
            stage.TickAndRender(WallRoute(t, 20));
            var calls = Mock.Get(game).Invocations.Where(i => i.Method.Name == nameof(BaseEngine.RenderSprite)).ToArray();
            var draws = calls.Where(i => frames.Contains((ITexture)i.Arguments[0])).ToArray();
            if (t < 21 || t == 185)
            {
                Assert.Empty(draws);
                continue;
            }
            var player = Assert.Single(calls, c => ReferenceEquals(c.Arguments[1], game.Player.Palette));
            var draw = Assert.Single(draws);
            Assert.True(Array.IndexOf(calls, player) < Array.IndexOf(calls, draw));
            var charge = Assert.Single(game.Entities.OfType<ChargingEffect>(), c => c.Alive && c.HasX3ParticleSlot);
            Assert.Equal(0x0B48, charge.CameraEventSlotAddress);
            Assert.Equal((byte)2, charge.OriginalObjectPriority);
            BinaryPrimitives.WriteUInt16LittleEndian(entry, (ushort)charge.Origin.X.Floor());
            BinaryPrimitives.WriteUInt16LittleEndian(entry[2..], (ushort)charge.Origin.Y.Floor());
            entry[4] = (byte)frames.IndexOf((ITexture)draw.Arguments[0]);
            entry[5] = charge.OriginalObjectPalette!.Value;
            states.AppendData(entry);

            // OAM and the actor list are continuous. VRAM and native pixels
            // were sampled in seven shorter windows before release.
            var span = reference.Windows.SingleOrDefault(w => w.First <= t && t <= w.Last);
            if (span == null) continue;
            var shared = new byte[256 * 224];
            var mask = new byte[shared.Length];
            var ink = new byte[2 * mask.Length];
            var priority = new byte[mask.Length];
            DrawLiftObject(game.WorldCameraLeftTop, player, shared, ink, priority, 2);
            Array.Clear(ink);
            Array.Clear(priority);
            DrawLiftObject(game.WorldCameraLeftTop, draw, mask, ink, priority, 2);
            for (int p = 0; p < shared.Length; p++) shared[p] &= mask[p];
            contacts.AppendData(shared);
            coverage.AppendData(mask);
            colors.AppendData(ink);
            page.Append(game, calls, draw, priority, ink);
            // The player gauge is submitted after both maps. Its repeated
            // empty and full segments still have independently opaque pixels.
            Array.Clear(shared);
            foreach (var bar in calls.Where(i => gauge.Contains((ITexture)i.Arguments[0])))
            {
                Assert.True(Array.IndexOf(calls, bar) > Array.IndexOf(calls, draw));
                var sprite = (ITexture)bar.Arguments[0];
                Assert.Equal(1, (int)bar.Arguments[5]);
                for (int r = 0; r < (int)bar.Arguments[6]; r++)
                    DrawLiftObject(game.WorldCameraLeftTop - (0, r * sprite.Height), bar, shared, ink, priority, 3);
            }
            for (int p = 0; p < shared.Length; p++)
            {
                if (mask[p] != 0) continue;
                shared[p] = ink[2 * p] = ink[2 * p + 1] = 0;
            }
            hud.AppendData(shared);
            display.AppendData(ink);
            if (t != span.Last) continue;
            Assert.Equal(span.Coverage, Convert.ToHexString(coverage.GetHashAndReset()));
            Assert.Equal(span.Colors, Convert.ToHexString(colors.GetHashAndReset()));
            page.Compare(span, true);
        }
        Assert.Equal(reference.Gauge, Convert.ToHexString(hud.GetHashAndReset()));
        Assert.Equal(reference.Output, Convert.ToHexString(display.GetHashAndReset()));
        Assert.Equal(reference.States, Convert.ToHexString(states.GetHashAndReset()));
        Assert.Equal(reference.Overlap, Convert.ToHexString(contacts.GetHashAndReset()));
    }
}
