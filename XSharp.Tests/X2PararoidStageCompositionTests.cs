using System.Runtime.InteropServices;
using System.Security.Cryptography;
using Moq;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Graphics;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X2PararoidStageCompositionTests
{
    [Fact]
    public void TheOppositePlateStaysInFrontOfTheRearArmWhenTheChassisTurns()
    {
        using var stage = new PackagedStage(true, keepFrames: true, nativeCameraBounds: true);
        // Wait one color interval to break the glass on the other frame.
        EnterRoom(stage, delay: 8);
        for (int age = 0; age <= 264; age++)
        {
            stage.Tick(age switch
            {
                < 22 => Keys.NONE,
                < 105 => Keys.RIGHT,
                <= 127 => Keys.RIGHT | Keys.JUMP,
                _ => Keys.RIGHT
            });
            if (age is 0 or 264)
                CheckAssembly(stage.Game, Center(stage.Game), age);
        }
    }

    private static PararoidS38CenterVisual Center(BaseEngine game) =>
        Assert.Single(game.Entities.OfType<PararoidS38CenterVisual>().Where(s => s.Alive && s.Visible));

    private static void RecordShots(BaseEngine game, BinaryWriter output)
    {
        var pool = game.X2WeaponPool().Pool;
        var shots = game.Entities.OfType<BusterLemon>().Where(p => p.Alive).Select(shot =>
        {
            Assert.True(pool.TryGetOwnedSlot(shot.Index, out var slot));
            return (slot.Address, Shot: shot);
        }).OrderBy(p => p.Address).ToArray();
        output.Write((byte)shots.Length);
        foreach (var (address, shot) in shots)
        {
            output.Write((ushort)address);
            output.Write((ushort)shot.Origin.X.Floor());
            output.Write((ushort)shot.Origin.Y.Floor());
            output.Write((byte)(shot.Origin.X.RawValue >> 8));
            output.Write(shot.X2OriginalState!.Value.Routine);
        }
    }

    private static void RecordEffects(BaseEngine game, BinaryWriter writer)
    {
        // linux_x2_pararoid_floor.small_records includes hidden visits and
        // subpixel residue from the previous owner of each small slot.
        var effects = game.Entities.OfType<Sprite>()
            .Where(s => s.Alive && !s.MarkedToRemove && s is PararoidS38Debris or PararoidS38Dust)
            .Select(s => (Actor: s, Slot: s is PararoidS38Debris piece
                ? piece.NativeSlotAddress : ((PararoidS38Dust)s).NativeSlotAddress))
            .OrderBy(e => e.Slot).ToArray();
        writer.Write(game.RNG.Value);
        writer.Write((byte)effects.Length);
        foreach (var (actor, slot) in effects)
        {
            byte kind = actor is PararoidS38Dust ? (byte)0x16 :
                actor.SpriteSheetName == PararoidS38Debris.Sheet ? (byte)0x2B : (byte)0x37;
            writer.Write(slot);
            writer.Write(kind);
            writer.Write(actor.Origin.X.RawValue >> 8);
            writer.Write(actor.Origin.Y.RawValue >> 8);
            writer.Write((byte)(actor.CurrentAnimation.CurrentFrame + (kind == 0x2B ? 47 : 0)));
            writer.Write(actor.Visible);
            writer.Write(actor.Direction == Direction.RIGHT);
            writer.Write(actor.ReleasedQueue ?? byte.MaxValue);
            Assert.Equal(0, actor.ObjectPlane);
            Assert.False(actor.CheckTouchingEntities);
            Assert.False(actor.CheckCollisionWithWorld);
        }
    }

    private static void EnterRoom(PackagedStage stage, BinaryWriter? approach = null, BinaryWriter? effects = null, int delay = 0)
    {
        stage.LoadX2(1, 1);
        var game = stage.Game;
        game.StageSize = (256, 224);
        game.DrawScale = 1;
        // The checkpoint capture carries the two counters from the previous
        // stage visit. From READY onward the engine owns every advance.
        game.Camera.X2RetryClock = 33;
        game.RNG.UpdateSeed(0xC236);
        bool settled = false;
        int[]? retained = null;
        int[] GlassColors() => Enumerable.Range(71, 7)
            .Select(i => game.World.ForegroundLayout.Palette.GetColor(i).ToBgra()).ToArray();
        for (int tick = 0; tick < 1700; tick++)
        {
            // The first controllable update after the checkpoint is
            // producer 1277. It accepts the first shot one tick into the
            // ten-on, twelve-off cycle. Carry the spent slots into the room.
            var input = delay > 0 && tick < 305 + delay ? Keys.NONE : Keys.RIGHT;
            if (approach != null && tick >= 305 && (tick - 304) % 22 < 10)
                input |= Keys.SHOT;
            stage.Tick(input);
            if (approach != null && tick is >= 305 and <= 473)
                RecordShots(game, approach);
            int producer = tick + 972 - delay;
            // Delaying the first movement changes the arrival, not the
            // color clock. $00:D008 writes $8112 one visit after setup.
            int elapsed = tick + 972 - 1081;
            if (elapsed >= 0 && producer <= 1655)
            {
                var glass = Assert.Single(game.Entities.OfType<PaletteAnimation>(),
                    p => p.Alive && p.Program == "animations/palette-1E.json");
                Assert.Equal(elapsed / 8 % 2, glass.AnimationFrame);
                Assert.Equal(8 - elapsed % 8, glass.Remaining);
            }
            if (effects != null && producer >= 1277)
                RecordEffects(game, effects);
            if (producer is >= 1390 and <= 1437)
                Assert.Equal(2722 + 2 * (producer - 1390), game.Camera.Left.Floor());
            if (producer == 1655)
            {
                var palette = Assert.Single(game.Entities.OfType<PaletteAnimation>(),
                    p => p.Alive && p.Program == "animations/palette-1E.json");
                Assert.Equal(0x1818, (int)palette.CameraEventSlotAddress);
                Assert.Equal(delay == 0 ? 1 : 0, palette.AnimationFrame);
                retained = GlassColors();
                Assert.Equal(delay == 0 ? 0xFFC8D8C0u : 0xFFE0E8E0u, unchecked((uint)retained[0]));
            }
            if (producer >= 1656)
            {
                Assert.DoesNotContain(game.Entities.OfType<PaletteAnimation>(),
                    p => p.Alive && !p.MarkedToRemove && p.Program == "animations/palette-1E.json");
                Assert.Equal(retained, GlassColors());
            }
            var insect = game.Entities.OfType<PararoidS38>().FirstOrDefault(s => s.Alive);
            if (!settled && insect is { Visible: true } &&
                insect.Assembly?.Opening.Phase == PararoidS38OpeningPhase.Settling)
            {
                CheckLanding(game, insect);
                settled = true;
            }
            // All seven parts are already present during the camera pan.
            if (settled && !game.Player.InputLocked && game.Entities.OfType<PararoidS38CenterVisual>().Any(s => s.Alive && s.Visible))
            {
                Assert.Equal(1775, producer);
                return;
            }
        }
        Assert.Fail("The first S-38 encounter did not release control.");
    }

    [Fact]
    public void TheAssembledChassisDrawsBothArmsInOrderDuringItsRiseAndFirstAttacks()
    {
        using var stage = new PackagedStage(true, keepFrames: true, nativeCameraBounds: true);
        using var approach = new MemoryStream();
        using var approachWriter = new BinaryWriter(approach);
        using var effects = new MemoryStream();
        using var effectWriter = new BinaryWriter(effects);
        EnterRoom(stage, approachWriter, effectWriter);
        Assert.Equal("4326AE10567C3A242F614B8C84327C36FF688BC8C5B164B16BD1E1E63E2B5D3B",
            Convert.ToHexString(SHA256.HashData(approach.ToArray())));
        var game = stage.Game;
        var pool = game.X2WeaponPool().Pool;
        Assert.Equal(0xC0, pool.VacantRecord(0)[4]);
        Assert.Equal(0x80, pool.VacantRecord(1)[4]);
        var start = game.Camera.LeftTop; // The stage scroll has a separate impact shake.
        using var combat = new MemoryStream();
        using var shotWriter = new BinaryWriter(combat);
        using var projected = new MemoryStream();
        using var projectedPlayer = new MemoryStream();
        using var screenWriter = new BinaryWriter(projected);
        using var screenPlayer = new BinaryWriter(projectedPlayer);
        using var parts = new MemoryStream();
        using var player = new MemoryStream();
        using var bodyWriter = new BinaryWriter(parts);
        using var playerWriter = new BinaryWriter(player);
        var dustPoses = new HashSet<int>();
        // linux_x2_pararoid_floor.py. Producers 1776..2269 after control returns.
        for (int age = 0; age < 494; age++)
        {
            var buttons = (game.Player.PixelOrigin.X - game.Camera.Left).Floor() < 74 ? Keys.RIGHT : Keys.NONE;
            if ((age + 16) % 22 < 10)
                buttons |= Keys.SHOT;
            stage.Tick(buttons);
            RecordShots(game, shotWriter);
            RecordEffects(game, effectWriter);
            int shake = age is >= 377 and <= 405 && (age & 1) != 0 ? 2 : 0;
            Assert.Equal(start, game.Camera.LeftTop);
            // A headless update defers sampling until the first effect or draw.
            var view = game.EffectCameraLeftTop;
            Assert.Equal(shake, (view.Y - start.Y).Floor());
            Assert.Equal(shake, (game.Camera.EventScroll.Y - start.Y).Floor());
            Assert.Equal(shake / 2, game.BackgroundShakeOffset.Y.Floor());
            var center = Center(game);
            var (actors, draws, calls, _, layer, inks) = Observe(game, center, Direction.LEFT);
            if (dustPoses.Count < 6)
                CheckDust(game, calls, dustPoses);
            bodyWriter.Write((center.PixelOrigin.X - start.X).Floor());
            bodyWriter.Write((center.PixelOrigin.Y - start.Y).Floor());
            var image = Indices(center, game, inks);
            bodyWriter.Write(image);
            screenWriter.Write((center.PixelOrigin.X - view.X).Floor());
            screenWriter.Write((center.PixelOrigin.Y - view.Y).Floor());
            screenWriter.Write(image);
            screenPlayer.Write((game.Player.PixelOrigin.X - view.X).Floor());
            screenPlayer.Write((game.Player.PixelOrigin.Y - view.Y).Floor());
            screenPlayer.Write(game.Player.Health.Floor());
            playerWriter.Write((game.Player.PixelOrigin.X - start.X).Floor());
            playerWriter.Write((game.Player.PixelOrigin.Y - start.Y).Floor());
            playerWriter.Write(game.Player.Health.Floor());

            if (age is >= 199 and <= 244)
            {
                bool hit = age is 200 or 222 or 243;
                Assert.Equal(hit, center.PaletteName == "flashingPalette");
                foreach (var part in actors.Where(p => p != center))
                    Assert.NotEqual("flashingPalette", part.PaletteName);
                Assert.Same(center.Palette, draws[3].Arguments[1]);
                if (hit)
                    for (int i = 1; i <= 15; i++)
                        Assert.Equal(new Color(256 - 8 * i, 248, 248, 255), center.Palette.GetColor(i));
            }
            if (age == 222)
            {
                // At (221,174) both sheets use ink 15. Only the chest
                // flashes, so the arm must still win in its normal row.
                const int p = 174 * 256 + 221;
                var arm = X2IndexedActorPlane.Compose(game, draws[4])[p];
                var chest = X2IndexedActorPlane.Compose(game, draws[3])[p];
                Assert.Equal(new Color(32, 32, 40, 255).ToBgra(), arm);
                Assert.Equal(new Color(136, 248, 248, 255).ToBgra(), chest);
                Assert.Equal(arm, layer[p]);
                Assert.Equal(0, Foreground(game, layer)[p]);
            }
            if (age is 370 or 483)
            {
                // Chest over the far arm at 2146. Near arm over the chest at 2259.
                var (front, back, x, y) = age == 370 ? (3, 1, 116, 129) : (4, 3, 156, 101);
                int p = y * 256 + x;
                int winner = X2IndexedActorPlane.Compose(game, draws[front])[p];
                int hidden = X2IndexedActorPlane.Compose(game, draws[back])[p];
                Assert.NotEqual(0, hidden);
                Assert.NotEqual(0, winner);
                Assert.NotEqual(hidden, winner);
                Assert.Equal(center.Palette.GetColor(age == 370 ? 4 : 15).ToBgra(), winner);
                Assert.Equal(center.Palette.GetColor(age == 370 ? 15 : 14).ToBgra(), hidden);
                Assert.Equal(winner, layer[p]);
                Assert.Equal(0, Foreground(game, layer)[p]);
            }
        }
        Assert.Equal("935728FEA68E9EB2B8E0DBF75536E3D535F0C62F6BD746EA003C8A46E663616E",
            Convert.ToHexString(SHA256.HashData(combat.ToArray())));
        Assert.Equal(6, dustPoses.Count);
        Assert.Equal("8557C5FB785B9171043B0D09C7A4F1F0AB66C503A38658C443A946F07C605164",
            Convert.ToHexString(SHA256.HashData(effects.ToArray())));
        Assert.Equal("6499246C7E4E514220360AA72560ACA9AB3A2467655ED92EE51ADEE366ECC276",
            Convert.ToHexString(SHA256.HashData(projected.ToArray())));
        Assert.Equal("65853F109EEF2D0F613875B1A58683FF83F672B1A334C12312079BD2EC88F6BC",
            Convert.ToHexString(SHA256.HashData(projectedPlayer.ToArray())));
        Assert.Equal("90655B94050ED28F66BE3A990F63C54FE2E6179A0AE09D82DDCEDE7E61707068",
            Convert.ToHexString(SHA256.HashData(parts.ToArray())));
        Assert.Equal("9F31E3BC498B57944CCC67A4DC77A22253B2A0F03C072B5F4F25D0A728309FF1",
            Convert.ToHexString(SHA256.HashData(player.ToArray())));
    }

    private static ITexture Cell(Sprite actor)
    {
        var animation = actor.CurrentAnimation;
        return actor.SpriteSheet.GetFrameSequence(animation.FrameSequenceName)[animation.CurrentFrame].Texture;
    }

    private static void CheckDust(BaseEngine game, IInvocation[] calls, HashSet<int> checkedPoses)
    {
        // Compare one actual draw of each pose against the same upper maps
        // used for the chassis and the original OBJ2/BG1 priority split.
        foreach (var dust in game.Entities.OfType<PararoidS38Dust>())
        {
            if (!dust.Alive || dust.MarkedToRemove || !dust.Visible) continue;
            int pose = dust.CurrentAnimation.CurrentFrame;
            if (!checkedPoses.Add(pose)) continue;
            var texture = Cell(dust);
            int left = dust.Origin.X.Floor() - (pose < 44 ? 8 : 3);
            var call = calls.First(c => ReferenceEquals(c.Arguments[0], texture) &&
                ((Box)c.Arguments[3]).Left.Floor() == left);
            var pixels = X2IndexedActorPlane.Compose(game, call);
            var high = Foreground(game, pixels);
            int[] exposed = Enumerable.Range(0, pixels.Length).Where(i => pixels[i] != 0 && high[i] == 0).ToArray();
            (int Count, int Top, int Bottom)[] expected =
                [(21, 186, 190), (32, 185, 190), (14, 185, 190), (1, 190, 190), (3, 188, 190), (1, 188, 188)];
            Assert.InRange(pose, 41, 46);
            Assert.NotEmpty(exposed);
            Assert.Equal(expected[pose - 41], (exposed.Length, exposed[0] / 256, exposed[^1] / 256));
        }
    }

    private static void CheckLanding(BaseEngine game, PararoidS38 insect)
    {
        var mock = Mock.Get(game);
        mock.Invocations.Clear();
        game.DrawWorldActors(insect.ObjectPlane);
        var texture = Cell(insect);
        var draw = Assert.Single(mock.Invocations, c => c.Method.Name == nameof(BaseEngine.RenderSprite)
            && ReferenceEquals(c.Arguments[0], texture));
        var pixels = X2IndexedActorPlane.Compose(game, draw);
        Assert.Equal(401, pixels.Count(p => p != 0));
        Assert.Equal(18, Foreground(game, pixels).Count(p => p != 0));
    }

    private static (Sprite[] Parts, IInvocation[] Draws, IInvocation[] Calls, int Split, int[] Layer, byte[] Inks)
        Observe(BaseEngine game, PararoidS38CenterVisual center, Direction facing)
    {
        var sides = game.Entities.OfType<PararoidS38Part>().Where(p => p.Alive).ToDictionary(p => p.Motion.Subtype);
        var limbs = game.Entities.OfType<PararoidS38Limb>().Where(p => p.Alive).ToDictionary(p => p.Motion.Subtype);
        Sprite[] parts = [limbs[10], limbs[8], sides[4], center, limbs[6], sides[2], limbs[0]];
        var queue = new Dictionary<Sprite, BaseEngine.MovieDraw>();
        game.ObserveMovieDrawQueues(queue);
        Assert.Equal(parts, parts.OrderBy(p => queue[p].Order));
        foreach (var part in parts)
        {
            Assert.True(part.Visible);
            Assert.Equal(facing, part.Direction);
            Assert.Equal((byte)4, part.ReleasedQueue);
            Assert.Equal(0, part.ObjectPlane);
        }
        var mock = Mock.Get(game);
        mock.Invocations.Clear();
        game.DrawWorldActors(0);
        int split = mock.Invocations.Count(c => c.Method.Name == nameof(BaseEngine.RenderSprite));
        game.DrawWorldActors(1);
        var calls = mock.Invocations.Where(c => c.Method.Name == nameof(BaseEngine.RenderSprite)).ToArray();
        var textures = parts.Select(Cell).ToArray();
        var draws = calls.Where(c => textures.Contains(c.Arguments[0])).ToArray();
        Assert.Equal(textures, draws.Select(c => (ITexture)c.Arguments[0]));
        var inks = new byte[256 * 224];
        return (parts, draws, calls, split, X2IndexedActorPlane.Compose(game, draws, inks), inks);
    }

    private static void CheckAssembly(BaseEngine game, PararoidS38CenterVisual center, int age)
    {
        var (parts, draws, calls, split, partsOnly, inks) = Observe(game, center, age == 0 ? Direction.LEFT : Direction.RIGHT);
        var arm = X2IndexedActorPlane.Compose(game, draws[1]);
        var plate = X2IndexedActorPlane.Compose(game, draws[2]);
        var below = X2IndexedActorPlane.Compose(game, calls[..split]);
        var high = Foreground(game, partsOnly);
        var above = X2IndexedActorPlane.Compose(game, calls[split..]);
        var frame = Indices(center, game, inks);
        string expected = age == 0
            ? "7BACF1455D8B69D602E37E06BD97C5D761114133FBD62989FFDD681F3B62123E"
            : "57F7161B7B324F3AD44555B022CB9E2BA6E0ACEA458FA64052848FEF611618DB";
        Assert.Equal(expected, Convert.ToHexString(SHA256.HashData(frame)));
        // The two poses put the far plate over the arm. Compare a visible
        // point with distinct colors after both actor passes and the high tiles.
        int witness = age == 0 ? 188 * 256 + 183 : 151 * 256 + 230;
        Assert.Equal(parts[1].Palette.GetColor(15).ToBgra(), arm[witness]);
        Assert.Equal(parts[2].Palette.GetColor(age == 0 ? 14 : 2).ToBgra(), plate[witness]);
        Assert.NotEqual(arm[witness], plate[witness]);
        Assert.Equal(plate[witness], partsOnly[witness]);
        Assert.Equal(plate[witness], below[witness]);
        Assert.Equal(0, high[witness]);
        Assert.Equal(0, above[witness]);

        int overlap = 0, visible = 0;
        for (int i = 0; i < plate.Length; i++)
        {
            if (plate[i] == 0 || arm[i] == 0 || plate[i] == arm[i] || partsOnly[i] != plate[i])
                continue;
            overlap++;
            if (high[i] == 0 && above[i] == 0 && below[i] == plate[i]) visible++;
        }
        Assert.Equal(age == 0 ? (50, 4) : (33, 33), (overlap, visible));
    }

    private static byte[] Indices(PararoidS38CenterVisual center, BaseEngine game, byte[] partsOnly)
    {
        // Keep the actual facing and translate
        // the seven submissions to a fixed window around the chassis pivot.
        int x = (center.PixelOrigin.X - game.Camera.Left).Floor();
        int y = (center.PixelOrigin.Y - game.Camera.Top).Floor();
        var frame = new byte[128 * 128];
        for (int i = 0; i < partsOnly.Length; i++)
        {
            if (partsOnly[i] == 0) continue;
            int u = i % 256 - x + 64;
            int v = i / 256 - y + 64;
            Assert.InRange(u, 0, 127);
            Assert.InRange(v, 0, 127);
            frame[v * 128 + u] = partsOnly[i];
        }
        return frame;
    }

    // The foreground's high cells are drawn between the two actor passes.
    // The level atlas has already applied both flips and the palette bank.
    private static int[] Foreground(BaseEngine game, int[] actors)
    {
        var grid = game.World.ForegroundLayout;
        var atlas = grid.Tilemap;
        Assert.True(grid.Visible && grid.UpLayerVisible);
        Assert.Equal((512, 512, Format.L8), (atlas.Width, atlas.Height, atlas.Format));
        int[] upper = new int[actors.Length];
        var data = atlas.LockRectangle();
        try
        {
            for (int i = 0; i < actors.Length; i++)
            {
                if (actors[i] == 0) continue;
                int x = i % 256 + game.Camera.Left.Floor();
                int y = i / 256 + game.Camera.Top.Floor();
                var map = grid.GetMapFrom((x, y));
                int u = (x - Consts.WORLD_OFFSET.X.Floor()) & 15;
                int v = (y - Consts.WORLD_OFFSET.Y.Floor()) & 15;
                if (map == null || !map[v >> 3, u >> 3].UpLayer) continue;
                Assert.InRange((int)map.ID, 0, 1023);
                int row = map.ID / 32 * 16 + v;
                int col = map.ID % 32 * 16 + u;
                int index = Marshal.ReadByte(data.DataPointer + row * data.Pitch + col);
                var color = grid.Palette.GetColor(index);
                if (color.A != 0) upper[i] = color.ToBgra();
            }
        }
        finally { atlas.UnlockRectangle(); }
        return upper;
    }
}
