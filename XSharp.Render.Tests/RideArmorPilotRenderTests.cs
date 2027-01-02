#nullable enable
using System.Drawing;
using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Engine.Stages;
using XSharp.Math.Fixed.Geometry;
using XSharp.Objects.X2;
using Xunit;
using static XSharp.Render.Tests.StageRenderProbe;

namespace XSharp.Render.Tests;

public sealed partial class RideArmorPilotRenderTests
{
    // Use the final gameplay layer so the normal actor list, water and HUD
    // cannot occlude a bad pixel. Rendering still uses the real host and sheets.
    public sealed class ActorPass : Entity, IRenderable
    {
        protected override bool ContactsEnabledByDefault => false;
        protected override Box GetHitbox() => Box.EMPTY_BOX;
        public Action<IRenderTarget>? Draw { get; set; }
        public void Render(IRenderTarget target) => Draw?.Invoke(target);
    }

    [HostTheory]
    [InlineData("dx9", OriginalGame.X3)]
    [InlineData("direct3d11", OriginalGame.X3)]
    [InlineData("opengl", OriginalGame.X3)]
    [InlineData("dx9", OriginalGame.X2)]
    [InlineData("direct3d11", OriginalGame.X2)]
    [InlineData("opengl", OriginalGame.X2)]
    public void MountedPilotMatchesTheAtlasBehindTheCockpitAndLeavesWithX(string driver, OriginalGame game)
    {
        bool rabbit = game == OriginalGame.X2;
        CheckStage(driver, game.ToString(), rabbit ? "06" : "01", rabbit ? PlayerProfile.X2 : PlayerProfile.X3,
            (engine, probe) =>
            {
                using var stream = Assembly.Load("XSharp.Assets.Common").GetManifestResourceStream("Sprites.X.ArmorAtlas.png");
                Assert.NotNull(stream);
                using var atlas = new Bitmap(stream);
                var player = engine.Player;
                player.NoClip = false;
                // The priming frames include READY and the stage fade. In X3
                // the landing animation can still own the player at this point.
                for (int i = 0; i < 120 && !player.Standing; i++)
                    BaseEngine.RunSingleFrame();
                Assert.True(player.Standing, $"Stage did not yield player control: {player.State}.");
                // X2/06 has the Rabbit event at (1088,872) with solid floor under
                // its right-hand placement. X3/01 precaches all station models.
                Vector origin = rabbit ? new(1120, 868) : new(1712.75, 432.125);
                engine.Camera.SetOrigin(origin, false);
                player.Origin = origin;
                var layout = engine.Stage.Gameplay!;
                layout.UpdatesEnabled = false;
                probe.IsolateWorld();
                foreach (var layer in layout.Layers)
                    layer.Visible = false;
                layout.AddLayer("cockpit", LayoutLayerKind.Actors, layout.Tiles);
                var pass = engine.Entities.Create<ActorPass>().Target;
                layout.Attach(pass, "cockpit");
                pass.Spawn();
                Sprite armor = rabbit
                    ? engine.Entities.Create<RabbitRideArmor>(new { Origin = origin }).Target
                    : engine.Entities.Create<ChimeraRideArmor>(new { Origin = origin }).Target;
                armor.Spawn();
                engine.CompleteGameplaySpawns();

                long tick = engine.FrameCounter;
                int[] background = Read(_ => { });
                if (armor is RabbitRideArmor x2)
                {
                    // Admit the real sensor and boarding script without advancing
                    // unrelated enemies or allowing the level marker to spawn twice.
                    BoardRabbit(x2);
                    Assert.Equal(0, x2.Control.Image);
                    Assert.Same(player, x2.Rider);
                    Verify("Rabbit", 241, 248);
                    Assert.Null(x2.Rider);
                }
                else
                {
                    var x3 = (ChimeraRideArmor)armor;
                    foreach (var (model, blue, helmet) in new[]
                    {
                        (RideArmorModels.Chimera, 235, 244),
                        (RideArmorModels.Kangaroo, 223, 232),
                        (RideArmorModels.Hawk, 167, 176),
                        (RideArmorModels.Frog, 220, 229)
                    })
                    {
                        Assert.True(x3.DeployAtStation(player, model, origin));
                        Assert.Equal(model.ToString(), x3.CurrentAnimationName);
                        Assert.Equal(0, x3.PilotImage);
                        Verify(model.ToString(), blue, helmet);
                        Assert.Null(x3.Rider);
                        Assert.Null(x3.PilotImage);
                    }
                }

                VerifyActions(engine, armor, origin, atlas, background, Read, Pair);

                var normal = engine.GetPaletteByName("x1NormalPalette");
                var shared = new XSharp.Graphics.Color[normal.Count];
                normal.CopyColors(shared);
                Assert.Equal(32, normal.Count);
                Assert.Equal(Player.PALETTE, shared);
                Assert.Equal(XSharp.Graphics.Color.Transparent, normal.GetColor(16));

                int[] Read(Action<IRenderTarget> draw)
                {
                    pass.Draw = draw;
                    BaseEngine.RunSingleFrame();
                    Assert.Equal(tick, engine.FrameCounter);
                    int[] pixels = probe.ReadStage();
                    int width = (int)engine.StageSize.X, height = (int)engine.StageSize.Y;
                    var rgb = new int[256 * 224];
                    for (int y = 0; y < 224; y++)
                    for (int x = 0; x < 256; x++)
                        rgb[y * 256 + x] = pixels[((2 * y + 1) * height / 448) * width + (2 * x + 1) * width / 512] & 0xFFFFFF;
                    return rgb;
                }

                void Pair(IRenderTarget target)
                {
                    armor.Render(target);
                    player.Render(target);
                }

                void Verify(string model, int bluePixels, int helmetPixels)
                {
                    Assert.Same(armor, player.MountedVehicle);
                    Assert.False(player.Visible);
                    Assert.Equal(0, armor.CurrentAnimation.CurrentFrame);
                    var anchor = engine.WorldVectorToScreen(armor.PixelOrigin, false);
                    var idle = rabbit ? new PilotCrop(355, 22, -9, -37) : new PilotCrop(355, 22, -12, -35);
                    var bare = new Dictionary<Direction, int[]>();
                    foreach (var facing in new[] { Direction.LEFT, Direction.RIGHT })
                    {
                        armor.Direction = facing;
                        // The animation draws just the vehicle, bypassing both
                        // the X3 Render and the X2 RenderAnimation pilot hooks.
                        int[] chassis = bare[facing] = Read(armor.CurrentAnimation.Render);
                        foreach (var (equipment, visible, brown) in Loadouts(game, model, bluePixels, helmetPixels))
                        {
                            engine.EquipArmor(equipment);
                            var expected = Composite(atlas, chassis, background, (int)anchor.X, (int)anchor.Y,
                                idle, facing, equipment, visible, pilotInFront: rabbit);
                            var actual = Read(Pair);
                            Check(expected, actual, $"{model} {facing} {equipment}");
                            // X2 OBJ1 color 1 is absent from the shared palette.
                            // Count the helmet, arm and body pixels independently
                            // of the normal whites used elsewhere in the cell.
                            int dark = 0;
                            for (int i = 0; i < actual.Length; i++)
                                if (actual[i] != chassis[i] && actual[i] == 0x702008) dark++;
                            Assert.Equal(brown, dark);
                        }
                    }

                    player.DismountVehicle((0, -5));
                    Assert.Null(player.MountedVehicle);
                    Assert.True(player.Visible);
                    Assert.Equal(PlayerState.JUMP, player.State);
                    // Separate the ejected player from the vehicle while gameplay
                    // is frozen. The restored jump must extend below X's origin
                    // and be taller than any 19-row cockpit crop.
                    player.Origin = armor.PixelOrigin + (64, -24);
                    var foot = engine.WorldVectorToScreen(player.PixelOrigin, false);
                    foreach (var (facing, chassis) in bare)
                    {
                        armor.Direction = facing;
                        Check(chassis, Read(armor.Render), $"{model} {facing} after dismount");
                        int[] pair = Read(Pair);
                        int top = 224, bottom = -1;
                        for (int i = 0; i < pair.Length; i++)
                        {
                            if (pair[i] == chassis[i]) continue;
                            int x = i % 256, y = i / 256;
                            if (System.Math.Abs(x - foot.X) > 32 || System.Math.Abs(y - foot.Y) > 32)
                                Assert.Fail($"{model} left a detached fragment at ({x},{y}).");
                            top = System.Math.Min(top, y);
                            bottom = System.Math.Max(bottom, y);
                        }
                        Assert.True(bottom > foot.Y && bottom - top + 1 > 19,
                            $"{model} did not restore the full player after dismount, rows {top}..{bottom}.");
                    }
                }
            });
    }

    private static IEnumerable<(ArmorLoadout Equipment, int Visible, int Brown)> Loadouts(
        OriginalGame game, string model, int bluePixels, int helmetPixels)
    {
        // Choose the palette by the source of each part, even in an X3 vehicle.
        if (model == nameof(RideArmorModels.Chimera))
        {
            var x1 = new ArmorPartEquipment(OriginalGame.X1);
            var x2 = new ArmorPartEquipment(OriginalGame.X2);
            yield return (new ArmorLoadout { Helmet = x1, Arms = x2 }, 238, 8);
            yield return (new ArmorLoadout { Helmet = x2, Arms = x1 }, 242, 5);
            yield return (new ArmorLoadout { Helmet = x2, Arms = x2, Body = x2 }, 250, 17);
        }

        var native = new ArmorPartEquipment(game);
        bool rabbit = game == OriginalGame.X2;
        yield return (ArmorLoadout.Empty, bluePixels, 0);
        yield return (new ArmorLoadout { Arms = native }, bluePixels, rabbit ? 9 : 0);
        yield return (new ArmorLoadout { Helmet = native }, helmetPixels, rabbit ? 5 : 0);
        yield return (new ArmorLoadout { Helmet = native, Arms = native }, helmetPixels, rabbit ? 14 : 0);
        if (rabbit)
            yield return (new ArmorLoadout { Helmet = native, Arms = native, Body = native, Legs = native }, 256, 18);
    }

    // $0D:A5AD (X3) and $0D:A3C7 (X2) place the pilot head. Record the
    // source X and width in the right-facing atlas, then the top-left pixel
    // relative to the vehicle origin. Include the extra row for tall helmets.
    private readonly record struct PilotCrop(int Left, int Width, int OffsetX, int OffsetY, bool ShiftShoulders = false);

    private static int[] Composite(Bitmap atlas, int[] chassis, int[] background, int anchorX, int anchorY,
        PilotCrop crop, Direction facing, ArmorLoadout equipment, int expectedVisible,
        IReadOnlyDictionary<int, int>? palette = null, bool pilotInFront = false, bool countExposedOnly = false,
        int rabbitPunch = -1)
    {
        static int Column(ArmorPartEquipment? part) => part?.Game switch
        {
            OriginalGame.X2 => 473,
            OriginalGame.X3 => 946,
            _ => 0
        };

        Color Read(ArmorParts part, int x, int y, int column, int top)
        {
            if (rabbitPunch >= 0)
            {
                (x, y) = BaseEngine.RabbitPunchSource(rabbitPunch, part, x, y - 1);
                y++;
                if ((uint)x >= crop.Width || (uint)y >= 19) return Color.Transparent;
            }
            var color = atlas.GetPixel(crop.Left + x + column, top + y);
            // Rabbit OBJ1 uses $98 at the arm edge and $9D for both highlights.
            if (part == ArmorParts.Arms && column == 473 && crop.Left is 306 or 330 or 355 && x == 2 && y == 18)
                return Color.FromArgb(0, 64, 240);
            if (pilotInFront && (part == ArmorParts.None || column == 473) &&
                color.ToArgb() == Color.FromArgb(224, 224, 224).ToArgb())
                return Color.FromArgb(240, 240, 240);
            return color;
        }

        int[] expected = (int[])chassis.Clone();
        int visible = 0;
        for (int y = 0; y < 19; y++)
        for (int x = 0; x < crop.Width; x++)
        {
            int dx = x + crop.OffsetX;
            int px = anchorX + (facing == Direction.RIGHT ? dx : -dx - 1);
            int py = anchorY + y + crop.OffsetY;
            int pixel = py * 256 + px;
            bool exposed = chassis[pixel] == background[pixel];
            if (!pilotInFront && !exposed) continue;
            var color = Read(equipment.Helmet == null ? ArmorParts.None : ArmorParts.Helmet,
                x, y, Column(equipment.Helmet), equipment.Helmet == null ? 305 : 674);
            // X3 $6C/$6D images 25 and 46 sit one column closer to the
            // back of the helmet. Mirror the finished composition. The first
            // three arm columns belong to the stationary part of the cell.
            if (equipment.Arms is { } arms)
            {
                bool shift = crop.ShiftShoulders && arms.Game == OriginalGame.X3;
                int ax = shift ? x + 1 : x;
                if (ax < crop.Width && (!shift || ax >= 3))
                {
                    var arm = Read(ArmorParts.Arms, ax, y, Column(arms), 1043);
                    if (arm.A != 0) color = arm;
                }
            }
            if (equipment.Body is { } body)
            {
                int bx = crop.ShiftShoulders && body.Game == OriginalGame.X3 ? x + 1 : x;
                if (bx < crop.Width)
                {
                    var chest = Read(ArmorParts.Body, bx, y, Column(body), 1781);
                    if (chest.A != 0) color = chest;
                }
            }
            if (color.A == 0) continue;
            int rgb = color.ToArgb() & 0xFFFFFF;
            expected[pixel] = palette == null ? rgb : palette[rgb];
            if (exposed || !countExposedOnly) visible++;
        }
        if (visible != expectedVisible)
            Assert.Fail($"{crop} {facing} expected {expectedVisible} visible pixels, got {visible}.");
        return expected;
    }

    private static void Check(int[] expected, int[] actual, string context)
    {
        for (int i = 0; i < expected.Length; i++)
            if (expected[i] != actual[i])
                Assert.Fail($"{context} at ({i % 256},{i / 256}) expected {expected[i]:X6}, got {actual[i]:X6}.");
    }
}
