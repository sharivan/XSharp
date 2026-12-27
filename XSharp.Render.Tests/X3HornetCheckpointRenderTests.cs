#nullable enable
using System.Buffers.Binary;
using System.Security.Cryptography;
using XSharp.Engine;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Entities.Triggers;
using XSharp.Engine.Players;
using XSharp.Engine.World;
using XSharp.Math.Fixed.Geometry;
using Xunit;
using static XSharp.Render.Tests.StageRenderProbe;

namespace XSharp.Render.Tests;

public sealed class X3HornetCheckpointRenderTests
{
    // X3/01, CPU visits from test_x3_stage01_checkpoint at 0a765fea.
    // The CPU supplies the tile and palette references. The samples below
    // independently check the submitted XSharp stage before window scaling.
    [HostTheory]
    [InlineData("dx9", 10)]
    [InlineData("direct3d11", 10)]
    [InlineData("opengl", 10)]
    [InlineData("dx9", 12)]
    [InlineData("direct3d11", 12)]
    [InlineData("opengl", 12)]
    [InlineData("dx9", 5)]
    [InlineData("direct3d11", 5)]
    [InlineData("opengl", 5)]
    public void HornetExitSeparatesPaletteSelectionDisplayAndRespawn(string driver, int remaining) =>
        CheckStage(driver, "X3", "01", PlayerProfile.X3, (engine, probe) =>
        {
            var entrance = engine.Entities.OfType<PaletteAnimation>()
                .Where(p => p.Alive && p.Origin.X == 384).OrderBy(p => p.Program).ToArray();
            Assert.Equal(3, entrance.Length);

            // Use the entering camera columns for events 39, 43, 45 and 46–50.
            // RoomDoorSmoke covers walking the doors. Here we control the
            // subpixel positions and let the real selectors update both layers.
            Step(2432, 2640, 3);
            Step(2560, 2704, 3);
            Assert.Equal(1, engine.Palette);
            Step(2624, 2848, 3);
            Step(2688, 2920, 3);
            Step(2816, 2920, 24);
            var next = WaitingProgram();

            // f6f97931, linux-x3-checkpoint.json. The two controller routes
            // freeze the same programs at different phases. Keep the original
            // controlled CPU sample (10) as a third independent set of inputs.
            bool walk = remaining == 12;
            int phase = walk ? 7 : 6;
            int[] before = walk ? [0x0088, 0x0554, 0x0088, 0x092D] : [0x04CA, 0x0D2D, 0x04CA, 0x0D90];
            int[] after = [0x0D90, 0x4630, 0x3E10, 0x1D08];
            for (int i = 0; i < 128 && (entrance[1].AnimationFrame, entrance[1].Remaining) != (phase, remaining + 1); i++)
                Step(2816, 2920);

            double first = remaining switch
            {
                12 => 2942 + 54 / 256d,   // walk 6652
                5 => 2941 + 246 / 256d,   // dash 6643
                _ => 2942 + 14 / 256d     // CPU 1603
            };
            const double step = 376 / 256d;
            Passage(first, 1, 0, before);
            Passage(first + step, 1, 0, before);
            Passage(first + 2 * step, 2, walk ? 1 : 0, before);
            var pending = ReadPlanes();
            Passage(first + 3 * step, 2, 1, after);
            var committed = ReadPlanes();
            Assert.Equal(48, Changed(pending.Front, committed.Front));
            Assert.Equal(55168, Changed(pending.Back, committed.Back));

            Step(2816, 2943);
            Assert.Equal((1, 1), (engine.Palette, engine.CurrentCheckpoint.Point));
            int front = Bgr555(unchecked((int)engine.ForegroundPalette.GetColor(28).ToBgra()));
            int back = Bgr555(unchecked((int)engine.BackgroundPalette.GetColor(65).ToBgra()));
            Passage(2944, 2, 1, [front, back]);
            Passage(2944, 2, 1, after);
            Step(2944, 3071);
            Assert.Equal(0, next.Remaining);
            Step(2944, 3072);
            Assert.Equal((0, 16), (next.AnimationFrame, next.Remaining));

            // Independent checkpoint load. Only 06 is admitted on this route.
            engine.NoCameraConstraints = false;
            engine.LoadLevel(engine.CurrentLevelDefinition, 1);
            for (int i = 0; i < 300; i++) BaseEngine.RunSingleFrame();
            Assert.True(engine.Player.Landed);
            Assert.Equal(2880, engine.Player.Origin.X.Floor());
            Assert.DoesNotContain(engine.Entities.OfType<PaletteAnimation>(), p => p.Alive && p.Origin.X == 384);
            _ = WaitingProgram();
            CheckScene(2, 1, after);

            engine.NoCameraConstraints = true;
            engine.Camera.FocusOn = null!;
            engine.Player.GodMode = engine.Player.NoClip = true;
            var marker = engine.Entities.OfType<ChangeDynamicPropertyTrigger>().Single(p =>
                p.Alive && p.Property == DynamicProperty.PALETTE && p.Origin.X == 2944);
            int requests = 0;
            marker.OnForward += (_, _) => requests++;
            Step(2816, 2942 + 192 / 256d);
            Assert.Equal(0, requests);
            Step(2816, 2944 + 56 / 256d); // t86, list 2 requested again
            Assert.Equal(1, requests);
            CheckScene(2, 1, after);

            void Step(int left, double x, int count = 1)
            {
                engine.Camera.SetOrigin((left + 128, 1408), false);
                engine.Player.Origin = new Vector(x, 1439);
                engine.Player.Velocity = default;
                for (int i = 0; i < count; i++) BaseEngine.RunSingleFrame();
                Assert.Equal(new Vector(x, 1439), engine.Player.Origin);
            }

            PaletteAnimation WaitingProgram()
            {
                var program = engine.Entities.OfType<PaletteAnimation>().Single(p => p.Alive && p.Origin.X == 2944);
                Assert.Equal("animations/palette-06.json", program.Program);
                Assert.Equal((0, 0), (program.AnimationFrame, program.Remaining));
                return program;
            }

            void Passage(double x, int palette, int checkpoint, int[] visible)
            {
                Step(2816, x);
                Assert.Equal(new[] { phase % 4, phase, phase % 4 }, entrance.Select(p => p.AnimationFrame));
                Assert.All(entrance, p => Assert.True(p.Alive && p.Remaining == remaining));
                Assert.Equal(0, next.Remaining);
                CheckScene(palette, checkpoint, visible);
            }

            void CheckScene(int palette, int checkpoint, int[] visible)
            {
                Assert.Equal((5, 0, palette), (engine.ObjectTile, engine.BackgroundTile, engine.Palette));
                Assert.Equal(checkpoint, engine.CurrentCheckpoint.Point);
                Assert.Equal(new Vector(2816, 1280), engine.WorldCameraLeftTop);
                var follow = Assert.Single(engine.Entities.OfType<BackgroundFollow>());
                Assert.Equal(new Vector(896, 608), follow.BackgroundCameraPosition);
                Assert.Equal(new Vector(-512, -32), follow.Offset);
                var foreground = engine.World.ForegroundLayout;
                // The CPU addresses the tile grid. XSharp locates each scene at
                // grid * 256 + WORLD_OFFSET, including the first row at Y = -1.
                var fg = new Vector(2911, 1404) + Consts.WORLD_OFFSET;
                var bg = new Vector(984, 644) + Consts.WORLD_OFFSET;
                CheckTile(foreground.GetMapFrom(fg), 2911, 1404,
                    engine.ResolveLevelMap("ForegroundTilemap", 0x0CC).ID, 0x269D, 0x1C);
                CheckTile(engine.World.BackgroundLayout.GetMapFrom(bg), 984, 644,
                    engine.ResolveLevelMap("BackgroundTilemap", 0x3A5, true).ID, 0x1365, 0x41);

                int[] expected = palette == 1 ? before : after;
                foreach (var bank in new[] { engine.ForegroundPalette, engine.BackgroundPalette })
                {
                    int Word(int i) => Bgr555(unchecked((int)bank.GetColor(i).ToBgra()));
                    Assert.Equal(expected, new[] { 28, 65, 108, 110 }.Select(Word));
                    if (palette == 1 && walk) continue;

                    // Fixture fingerprints for (5,0,1) at phase 2/6/2 and (5,0,2).
                    // Zero transparent slots before hashing. Raw WRAM includes
                    // seven bank starts whose colors the level package discards.
                    var bytes = new byte[224];
                    for (int i = 16; i < 128; i++)
                        if ((i & 15) != 0)
                            BinaryPrimitives.WriteUInt16LittleEndian(bytes.AsSpan(2 * (i - 16)), (ushort)Word(i));
                    Assert.Equal(palette == 1
                        ? "D222BDFC043598831B6B467B3CCCF9D3CE394DDA58BAD746FF0A6617427039B7"
                        : "D9BFB6723FC8B5A53735ECEED6385053B958BA8A06F2E7E1BA3AE39D36F0C01F",
                        Convert.ToHexString(SHA256.HashData(bytes)));
                }

                // BG1 $269D, color $1C, projects to (95,123). The following
                // scanline uses $17, a useful control unchanged by event 46.
                var pixels = probe.ReadStage();
                Assert.Equal(visible[0], Sample(pixels, fg - engine.WorldCameraLeftTop));
                Assert.Equal(0x6338, Sample(pixels, new Vector(95, 124)));
                Assert.Equal(0x4AB5, Sample(pixels, new Vector(88, 35)));
                var gameplay = engine.Stage.Gameplay!;
                var origin = engine.Camera.Origin;
                long tick = engine.FrameCounter;
                Assert.True(foreground.Visible && gameplay.UpdatesEnabled);
                try
                {
                    gameplay.UpdatesEnabled = false;
                    // Also present the CPU's exact (95,124) coordinate with
                    // the same grid origin on both sides of the projection.
                    engine.Camera.SetOrigin(origin + Consts.WORLD_OFFSET, false);
                    BaseEngine.RunSingleFrame();
                    Assert.Equal(visible[0], Sample(probe.ReadStage(), new Vector(95, 124)));

                    // Restore the camera and isolate BG2 $1365, color $41.
                    engine.Camera.SetOrigin(origin, false);
                    foreground.Visible = false;
                    BaseEngine.RunSingleFrame();
                    Assert.Equal(tick, engine.FrameCounter);
                    Assert.Equal(visible[1], Sample(probe.ReadStage(), bg - follow.BackgroundCameraPosition));
                }
                finally
                {
                    engine.Camera.SetOrigin(origin, false);
                    foreground.Visible = true;
                    gameplay.UpdatesEnabled = true;
                }
            }

            // Both snapshots have the same scroll and map. Remove object and
            // HUD coverage without advancing the logical palette or its upload.
            (int[] Front, int[] Back) ReadPlanes()
            {
                var game = engine.Stage.Gameplay!;
                var actors = game.Layers.Single(l => l.Name == "actors");
                var hud = game.Layers.Single(l => l.Name == "hud");
                var world = engine.World;
                long tick = engine.FrameCounter;
                try
                {
                    game.UpdatesEnabled = actors.Visible = hud.Visible = false;
                    world.BackgroundLayout.Visible = false;
                    BaseEngine.RunSingleFrame();
                    int[] front = ReadNative();
                    world.BackgroundLayout.Visible = true;
                    world.ForegroundLayout.Visible = false;
                    BaseEngine.RunSingleFrame();
                    Assert.Equal(tick, engine.FrameCounter);
                    return (front, ReadNative());
                }
                finally
                {
                    world.ForegroundLayout.Visible = world.BackgroundLayout.Visible = true;
                    game.UpdatesEnabled = actors.Visible = hud.Visible = true;
                }
            }

            int[] ReadNative()
            {
                int[] pixels = probe.ReadStage(), colors = new int[256 * 224];
                for (int i = 0; i < colors.Length; i++)
                    colors[i] = Sample(pixels, new Vector(i % 256, i / 256));
                return colors;
            }

            static int Changed(int[] a, int[] b) => a.Zip(b).Count(pair => pair.First != pair.Second);

            int Sample(int[] pixels, Vector point)
            {
                int width = (int)engine.StageSize.X, height = (int)engine.StageSize.Y;
                int px = (2 * point.X.Floor() + 1) * width / 512, py = (2 * point.Y.Floor() + 1) * height / 448;
                return Bgr555(pixels[py * width + px]);
            }
        });

    private static void CheckTile(Map map, int x, int y, int mapId, int descriptor, int colorIndex)
    {
        Assert.Equal(mapId, map.ID);
        // Atlas IDs are compacted. Check the priority, bank, flips and exact
        // color index of the source texel without assuming a native tile ID.
        var cell = map[(y >> 3) & 1, (x >> 3) & 1];
        Assert.Equal((descriptor & 0x2000) != 0, cell.UpLayer);
        Assert.Equal((descriptor >> 10) & 7, cell.Palette);
        Assert.False(cell.Mirrored || cell.Flipped);
        Assert.Equal(colorIndex, cell.Palette * 16 + cell.Tile.Data[(y & 7) * 8 + (x & 7)]);
    }

    private static int Bgr555(int bgra) => (bgra >> 19 & 31) | (bgra >> 11 & 31) << 5 | (bgra >> 3 & 31) << 10;
}
