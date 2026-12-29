using System.Reflection;
using Moq;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Engine.Levels;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using XSharp.Objects.X2;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private SpriteSheet InstallMountedPilot(ArmorParts parts)
    {
        var session = new DemoGameManager("chaser", new LevelDefinition("test", () => new MemoryStream()));
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine, session);
        session.Context.ArmorEquipment = ArmorLoadout.FromParts(parts, OriginalGame.X2);
        T Field<T>(string name) => (T)typeof(BaseEngine)
            .GetField(name, BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!;
        var sheets = Field<List<SpriteSheet>>("spriteSheets");
        var pilot = new PilotSheet();
        var sequence = pilot.AddFrameSquence("Original");
        for (int i = 0; i < 25; i++)
            sequence.AddFrame(new Box(0, 0, 48, 48), Box.EMPTY_BOX, 1, i == 0);
        Field<Dictionary<string, int>>("spriteSheetsByName")["X2.RideChaserPilot"] = sheets.Count;
        sheets.Add(pilot);
        engine.DrawScale = 1;
        return pilot;
    }

    private void CheckMountedLayers(Probe player, SpriteSheet pilot, PlayerPoseOverlay expected)
    {
        int?[] images = [expected.Base, expected.Arms, expected.Legs, expected.Body];
        var layers = images.Where(index => index != null).Select(index => pilot.GetFrame(index!.Value).Texture).ToArray();
        var calls = Mock.Get(engine).Invocations;
        calls.Clear();
        player.DrawPose();
        var draws = calls.Where(call => call.Method.Name == nameof(BaseEngine.RenderSprite)).ToArray();
        Assert.Equal(layers.Length, draws.Length);
        for (int i = 0; i < draws.Length; i++)
        {
            Assert.Same(layers[i], draws[i].Arguments[0]);
            var matrix = Assert.IsType<XSharp.Math.Geometry.Matrix>(draws[i].Arguments[4]);
            Assert.Equal(player.Direction == Direction.RIGHT ? 1f : -1f, matrix.M11);
        }
    }

    [Theory]
    [InlineData(15, false)]
    [InlineData(15, true)]
    [InlineData(68, false)]
    [InlineData(68, true)]
    public void MountedXTurnsAheadOfTheHullAndKeepsTheChosenEquipment(int entry, bool full)
    {
        var (player, vehicle) = ChaserArena(entry);
        using var pilot = InstallMountedPilot(full ? (ArmorParts)15 : ArmorParts.None);
        for (int tick = 0; tick <= 77; tick++)
        {
            VisitChaser(vehicle, player, tick, tick >= 20 ? Keys.LEFT : Keys.NONE);
            if (tick < 2)
            {
                Assert.Null(engine.SelectPlayerPoseEffect(player));
                continue;
            }
            Assert.Same(vehicle, player.MountedVehicle);
            Assert.True(player.Visible);
            Assert.InRange(vehicle.CurrentAnimation.CurrentFrame, 0, 10);
            Assert.Equal<byte?>(4, vehicle.ReleasedQueue);
            Assert.Equal(Direction.RIGHT, vehicle.DefaultDirection);
            Assert.Equal(tick < 46 ? Direction.RIGHT : Direction.LEFT, player.Direction);
            Assert.Equal(tick < 70 ? Direction.RIGHT : Direction.LEFT, vehicle.Direction);
            Assert.Equal(vehicle.PixelOrigin, player.PixelOrigin);
            int image = tick switch
            {
                >= 29 and < 37 or >= 52 and < 60 => 107,
                >= 37 and < 52 => 108,
                >= 77 when entry == 68 => 106,
                _ => 104
            };
            int remaining = tick switch
            {
                < 23 => 8 - (tick - 1) % 8,
                < 29 => 29 - tick,
                < 37 => 37 - tick,
                < 46 => 46 - tick,
                < 52 => 52 - tick,
                < 60 => 60 - tick,
                < 69 => 69 - tick,
                < 70 => 78 - tick,
                _ when entry == 68 => 8 - (tick - 69) % 8,
                _ => 78 - tick
            };
            var cell = player.X2ScenePresentation;
            Assert.True(cell.HasValue);
            Assert.Equal(image, cell.Value.Image);
            Assert.Equal(remaining, cell.Value.Ticks);
            var selected = engine.SelectPlayerPoseEffect(player);
            Assert.True(selected.HasValue);
            Assert.Same(vehicle, selected.Value.Owner);
            int n = image - 104;
            var expected = new PlayerPoseOverlay("X2.RideChaserPilot", n + (full ? 5 : 0),
                full ? 10 + n : null, full ? 15 + n : null, full ? 20 + n : null);
            Assert.Equal(expected, selected.Value.Frames);
            CheckMountedLayers(player, pilot, expected);
            Assert.Equal(selected, engine.SelectPlayerPoseEffect(player));
            Assert.Equal(cell, player.X2ScenePresentation);
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void MountedXUsesTheSameLayersWhenFiringAndReleasesThemOnEjection(bool limited)
    {
        var (player, vehicle) = ChaserArena();
        using var pilot = InstallMountedPilot(ArmorParts.Body | ArmorParts.Legs);
        engine.UseOriginalObjectSlots = limited;
        for (int tick = 0; tick < 22; tick++) VisitChaser(vehicle, player, tick);
        VisitChaser(vehicle, player, 22, Keys.SHOT, Keys.SHOT);
        Assert.Equal(3, vehicle.CurrentAnimation.CurrentFrame);
        CheckMountedLayers(player, pilot, new PlayerPoseOverlay("X2.RideChaserPilot", 0, null, 15, 20));
        Assert.Equal(new PlayerPoseOverlay("X2.RideChaserPilot", 0, null, 15, 20),
            engine.SelectPlayerPoseEffect(player)!.Value.Frames);
        VisitChaser(vehicle, player, 23, Keys.UP, Keys.JUMP);
        Assert.Null(player.MountedVehicle);
        Assert.True(player.Visible);
        Assert.False(player.InputLocked);
        Assert.Null(engine.SelectPlayerPoseEffect(player));
        Assert.Null(player.X2ScenePresentation);
        Assert.InRange(vehicle.CurrentAnimation.CurrentFrame, 0, 10);
    }

    [Theory]
    [InlineData(ArmorParts.Helmet, true)]
    [InlineData(ArmorParts.Body, false)]
    [InlineData(ArmorParts.Arms, true)]
    [InlineData(ArmorParts.Legs, false)]
    public void MountedXJumpsWithIndependentPartsEvenWhenFiring(ArmorParts part, bool shot)
    {
        var (player, vehicle) = ChaserArena();
        using var pilot = InstallMountedPilot(part);
        for (int tick = 0; tick < 22; tick++) VisitChaser(vehicle, player, tick);
        for (int tick = 22; tick <= 40; tick++)
        {
            Keys edge = tick != 22 ? Keys.NONE : shot ? Keys.JUMP | Keys.SHOT : Keys.JUMP;
            VisitChaser(vehicle, player, tick, edge, edge);
            int n = tick < 29 ? 1 : tick < 37 ? 2 : 0;
            var cell = player.X2ScenePresentation;
            Assert.True(cell.HasValue);
            Assert.Equal(104 + n, cell.Value.Image);
            Assert.Equal(8 - (tick - 21) % 8, cell.Value.Ticks);
            var expected = new PlayerPoseOverlay("X2.RideChaserPilot",
                part == ArmorParts.Helmet ? 5 + n : n, part == ArmorParts.Arms ? 10 + n : null,
                part == ArmorParts.Legs ? 15 + n : null, part == ArmorParts.Body ? 20 + n : null);
            Assert.Equal(expected, engine.SelectPlayerPoseEffect(player)!.Value.Frames);
            CheckMountedLayers(player, pilot, expected);
        }
    }
}
