using System.Buffers.Binary;
using System.Security.Cryptography;
using Moq;
using XSharp.Bosses.X3;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

public sealed partial class DopplerSigmaLayerTests
{
    private sealed record ContactRange(int First, int Last, string Coverage, string Colors);
    private sealed record ContactReference(ContactRange[] Windows, string[] Layers);

    [FinalRoom]
    [InlineData(false)]
    [InlineData(true)]
    public void ContactTransfersRetainTheFiveArmorListsAndRejectMixedSets(bool banks)
    {
        using var stage = new PackagedStage(true, keepFrames: true, nativeCameraBounds: true) { IncludePlayerBanks = banks };
        var game = stage.Game;
        CapturedFight(stage, 3);
        PreviousSlot(game, 4, 0, 0);
        var player = game.Player;
        var original = game.PlayerArmorEquipment;
        var session = game.GameManager.Context;
        var saved = session.ArmorEquipment;
        var part = new ArmorPartEquipment(OriginalGame.X3);
        var full = new ArmorLoadout { Helmet = part, Arms = part, Legs = part, Body = part };
        var mixed = full with { Legs = new ArmorPartEquipment(OriginalGame.X2) };
        var expected = Read<ContactReference>("player").Layers;
        using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        int sample = 0;
        for (int t = 1; t <= 179; t++)
        {
            stage.Tick(WallRoute(t, 49));
            if (t is not (149 or 150 or 179)) continue;
            var mock = Mock.Get(game);
            foreach (var equipment in new[] { original, full, mixed })
            {
                // Change only the render inputs. Re-equipping arms in the
                // session cancels charging and resets the measured flash.
                session.ArmorEquipment = equipment;
                Assert.Equal(t == 179, player.PaletteName == "flashingPalette");
                bool native = banks && equipment != mixed;
                mock.Invocations.Clear();
                Assert.Equal(native, game.RenderX3ContactPose(player.CurrentAnimation, null!, t != 149, Direction.RIGHT));
                var draws = mock.Invocations.Where(c => c.Method.Name == nameof(BaseEngine.RenderSprite)).ToArray();
                Assert.Equal(native ? equipment == full ? 4 : 1 : 0, draws.Length);
                foreach (var draw in draws)
                {
                    var texture = Assert.IsType<LevelReaderTests.MemoryTexture>(draw.Arguments[0]);
                    for (int y = 0; y < 64; y++)
                        hash.AppendData(texture.Bytes, texture.Pitch * y, 64);
                }
            }
            session.ArmorEquipment = saved;
            if (banks) Assert.Equal(expected[sample++], Convert.ToHexString(hash.GetHashAndReset()));
        }
        Assert.Equal(banks ? 3 : 0, sample);
    }

    [FinalRoom]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public void MissileContactPreservesPlayerPoseAndOrderThroughTheFlash(bool slots, bool banks)
    {
        using var stage = new PackagedStage(slots, keepFrames: true, nativeCameraBounds: true) { IncludePlayerBanks = banks };
        var game = stage.Game;
        CapturedFight(stage, 3);
        if (slots) PreviousSlot(game, 4, 0, 0);
        var player = game.Player;
        var expected = Read<ContactReference>("player");
        for (int t = 1; t < 143; t++) stage.Tick(WallRoute(t, 49));
        var shot = Assert.Single(game.Entities.OfType<DopplerSigmaShot>(), s => s.Alive && s.Kind == 6);
        var art = shot.SpriteSheet.GetFrameSequence("Original")[29].Texture;
        var sequence = game.GetSpriteSheetByName("X3DefeatEffects").GetFrameSequence("Explosion");
        var textures = Enumerable.Range(0, sequence.Count).Select(i => sequence[i].Texture).ToHashSet();
        using var coverage = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        using var colors = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        int visit = 143;
        foreach (var span in expected.Windows)
        {
            Assert.Equal(visit, span.First);
            while (visit <= span.Last)
            {
                stage.TickAndRender(WallRoute(visit, 49));
                // Keep the real submission order. X covers the missile and
                // the burst covers both, including eight pixels of X on t149.
                var draws = Mock.Get(game).Invocations.Where(c => c.Method.Name == nameof(BaseEngine.RenderSprite) &&
                    (ReferenceEquals(c.Arguments[0], art) || textures.Contains(c.Arguments[0]) ||
                    ReferenceEquals(c.Arguments[1], player.Palette))).ToArray();
                Assert.Equal(visit < 149 ? 2 : visit < 180 ? 3 : 1, draws.Length);
                if (visit < 180)
                {
                    Assert.Same(art, draws[0].Arguments[0]);
                    Assert.Same(player.Palette, draws[1].Arguments[1]);
                }
                if (visit >= 149) Assert.True(textures.Contains(draws[^1].Arguments[0]));
                byte[] mask = new byte[256 * 224], ink = new byte[2 * mask.Length];
                foreach (var draw in draws)
                {
                    var plane = new byte[mask.Length];
                    X2IndexedActorPlane.Compose(game, [draw], plane);
                    var palette = Assert.IsAssignableFrom<Palette>(draw.Arguments[1]);
                    if (ReferenceEquals(palette, player.Palette))
                        Assert.Equal(visit <= 149 ? 515 : 548, plane.Count(i => i != 0));
                    for (int p = 0; p < plane.Length; p++)
                    {
                        if (plane[p] == 0) continue;
                        mask[p] = 1;
                        var color = palette.GetColor(plane[p]);
                        int bgr = (color.R >> 3) | (color.G >> 3) << 5 | (color.B >> 3) << 10;
                        BinaryPrimitives.WriteUInt16LittleEndian(ink.AsSpan(2 * p), (ushort)(0x8000 | bgr));
                    }
                }
                coverage.AppendData(mask);
                colors.AppendData(ink);
                visit++;
            }
            Assert.Equal(span.Coverage, Convert.ToHexString(coverage.GetHashAndReset()));
            // The legacy atlas differs at one face pixel and interchanges the
            // two white slots on the last display. Test its geometry above.
            string actual = Convert.ToHexString(colors.GetHashAndReset());
            if (banks || span.First is 150 or 180) Assert.Equal(span.Colors, actual);
        }
        Assert.Equal(181, visit);
    }
}
