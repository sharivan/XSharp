using System.Buffers.Binary;
using System.Security.Cryptography;
using Moq;
using XSharp.Bosses.X3;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Graphics;
using XSharp.Math.Fixed.Geometry;
using Xunit;
using Matrix = XSharp.Math.Geometry.Matrix;

namespace XSharp.Tests;

public sealed partial class DopplerSigmaLayerTests
{
    private static void DrawLiftObject(Vector camera, IInvocation draw, byte[] mask, byte[] ink, byte[] priority, byte level)
    {
        var texture = Assert.IsType<LevelReaderTests.MemoryTexture>(draw.Arguments[0]);
        var palette = draw.Arguments[1] as Palette;
        var box = Assert.IsType<Box>(draw.Arguments[3]);
        var matrix = Assert.IsType<Matrix>(draw.Arguments[4]);
        Assert.Equal(palette == null ? Format.A8R8G8B8 : Format.L8, texture.Format);
        float scale = (float)BaseEngine.Engine.DrawScale;
        Assert.Equal(scale, System.Math.Abs(matrix.M11));
        Assert.Equal(scale, matrix.M22);
        Assert.Equal((0f, 0f, 0f), (matrix.M12, matrix.M21, matrix.M42));
        int left = (box.Left - camera.X).Floor(), top = (box.Top - camera.Y).Floor();
        for (int v = 0; v < texture.Height; v++)
        for (int u = 0; u < texture.Width; u++)
        {
            int x = matrix.M11 < 0 ? (int)(matrix.M41 / scale) - (left + u) - 1 : left + u;
            int y = top + v;
            if ((uint)x >= 256 || (uint)y >= 224) continue;
            int bgr;
            if (palette != null)
            {
                byte index = texture.Bytes[texture.Pitch * v + u];
                if (index == 0) continue;
                var color = palette.GetColor(index);
                bgr = (color.R >> 3) | (color.G >> 3) << 5 | (color.B >> 3) << 10;
            }
            else
            {
                var bgra = texture.Bytes.AsSpan(texture.Pitch * v + 4 * u, 4);
                if (bgra[3] == 0) continue;
                Assert.Equal(255, bgra[3]);
                bgr = (bgra[2] >> 3) | (bgra[1] >> 3) << 5 | (bgra[0] >> 3) << 10;
            }
            int p = y * 256 + x;
            mask[p] = 1;
            priority[p] = level;
            BinaryPrimitives.WriteUInt16LittleEndian(ink.AsSpan(2 * p), (ushort)(0x8000 | bgr));
        }
    }

    private static PaletteAnimation RestoreLiftLights(BaseEngine game)
    {
        // The abbreviated Cap fight also shortens the foreground cycle.
        // Import the recorded $1838 cursor once, alongside the slot history.
        var lights = Assert.Single(game.Entities.OfType<PaletteAnimation>(),
            p => p.Alive && p.Program == "animations/palette-4B.json");
        Assert.True(lights.MatchesClock(1, 3, 0x3A, 3));
        lights.RestoreClock(1, 3, pending: false);
        return lights;
    }

    [FinalRoom]
    [InlineData(false, 1)]
    [InlineData(true, 1)]
    [InlineData(true, 4)]
    public void LiftShotComposesThePlayerAndAllFourObjectTypes(bool banks, int scale)
    {
        using var stage = new PackagedStage(true, keepFrames: true, nativeCameraBounds: true) { IncludePlayerBanks = banks };
        var game = stage.Game;
        using var page = new LiftPageScan(game);
        var body = CapturedFight(stage, 3);
        RestoreLiftSlots(game);
        game.DrawScale = scale;
        game.StageSize = (256 * scale, 224 * scale);
        var lights = RestoreLiftLights(game);
        var expected = Read<LiftReference>("trails");
        for (int t = 1; t < 182; t++) stage.Tick(WallRoute(t, 20));
        var shot = Assert.Single(game.Entities.OfType<DopplerSigmaShot>(), s => s.Alive && s.Kind == 6);
        var missile = shot.SpriteSheet.GetFrameSequence("Original")[29].Texture;
        var burst = game.GetSpriteSheetByName("X3DefeatEffects").GetFrameSequence("Explosion");
        var impact = Enumerable.Range(0, burst.Count).Select(i => burst[i].Texture).ToHashSet();
        var shotArt = game.GetSpriteSheetByName("X3 Native Charged Buster");
        var buster = Enumerable.Range(0, shotArt.FrameCount).Select(i => shotArt.GetFrame(i).Texture).ToHashSet();
        var trailArt = game.GetSpriteSheetByName("X3 Native Buster Trail");
        var trail = Enumerable.Range(0, trailArt.FrameCount).Select(i => trailArt.GetFrame(i).Texture).ToHashSet();
        using var coverage = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        using var colors = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        int visit = 182;
        foreach (var span in expected.Windows)
        {
            Assert.Equal(visit, span.First);
            for (; visit <= span.Last; visit++)
            {
                if (visit == 190) body.Health = 1;
                page.Begin();
                stage.TickAndRender(WallRoute(visit, 20));
                Assert.Equal(((1 + (visit + 3) / 6) % 3, 6 - (visit + 3) % 6),
                    (lights.AnimationFrame, lights.Remaining));
                // The room shakes during these visits. The screen-space
                // comparison must keep the submitted world offset.
                var pixels = new byte[256 * 224];
                var ink = new byte[pixels.Length * 2];
                var order = new List<char>();
                var priority = new byte[pixels.Length];
                var calls = Mock.Get(game).Invocations.Where(i => i.Method.Name == nameof(BaseEngine.RenderSprite)).ToArray();
                IInvocation? lastSelected = null;
                foreach (var draw in calls)
                {
                    object texture = draw.Arguments[0];
                    char tag = ReferenceEquals(texture, missile) ? 'M' : impact.Contains(texture) ? 'I' :
                        buster.Contains(texture) ? 'B' : trail.Contains(texture) ? 'T' :
                        ReferenceEquals(draw.Arguments[1], game.Player.Palette) ? 'X' : '-';
                    if (tag == '-') continue;
                    order.Add(tag);
                    DrawLiftObject(game.WorldCameraLeftTop, draw, pixels, ink, priority, tag == 'M' ? (byte)3 : (byte)2);
                    lastSelected = draw;
                }
                int count = visit <= 218 ? System.Math.Clamp((visit - 185) / 4, 0, 8) : order.Count(c => c == 'T');
                Assert.Equal((visit <= 190 ? "MX" : "X") + new string('T', count) +
                    (visit is >= 191 and <= 212 ? "I" : "") + (visit is >= 186 and <= 217 ? "B" : ""),
                    new string(order.ToArray()));
                coverage.AppendData(pixels);
                colors.AppendData(ink);
                page.Append(game, calls, lastSelected!, priority, ink);
            }
            Assert.Equal(span.Coverage, Convert.ToHexString(coverage.GetHashAndReset()));
            string actual = Convert.ToHexString(colors.GetHashAndReset());
            bool exactColors = banks || span.Last <= 185 || span.First >= 219;
            if (exactColors) Assert.Equal(span.Colors, actual);
            page.Compare(span, exactColors);
        }
        Assert.Equal(226, visit);
    }

    [FinalRoom]
    [InlineData(false)]
    [InlineData(true)]
    public void LiftFallPosesRetainAllArmorListsAndDeclineMixedEquipment(bool banks)
    {
        using var stage = new PackagedStage(true, keepFrames: true, nativeCameraBounds: true) { IncludePlayerBanks = banks };
        var game = stage.Game;
        CapturedFight(stage, 3);
        var original = game.PlayerArmorEquipment;
        var session = game.GameManager.Context;
        var saved = session.ArmorEquipment;
        var part = new ArmorPartEquipment(OriginalGame.X3);
        var full = new ArmorLoadout { Helmet = part, Arms = part, Legs = part, Body = part };
        var mixed = full with { Arms = new ArmorPartEquipment(OriginalGame.X2) };
        var expected = Read<ContactReference>("trails").Layers;
        var animation = game.Player.CurrentAnimation;
        int i = 0;
        using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        foreach (byte image in new byte[] { 26, 35, 36, 27 })
        {
            var mock = Mock.Get(game);
            foreach (var equipment in new[] { original, full, mixed })
            {
                session.ArmorEquipment = equipment;
                bool native = banks && equipment != mixed;
                mock.Invocations.Clear();
                Assert.Equal(native, game.RenderX3FallPose(animation, null!, image));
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
            if (banks) Assert.Equal(expected[i++], Convert.ToHexString(hash.GetHashAndReset()));
        }
        Assert.False(game.RenderX3FallPose(animation, null!, 25));
        Assert.False(game.RenderX3FallPose(animation, null!, 34));
    }
}
