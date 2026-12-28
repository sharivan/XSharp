using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private RideArmorStation SpawnRideArmorDeck(Sprite body)
    {
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        var actions = (Dictionary<string, PrecacheAction>)typeof(BaseEngine).GetField("precacheActions", flags)!.GetValue(engine)!;
        foreach (var type in new[] { typeof(RideArmorStation), typeof(ScreenShake) })
            actions[type.AssemblyQualifiedName!] = new(type) { Called = true };
        var sheets = (List<SpriteSheet>)typeof(BaseEngine).GetField("spriteSheets", flags)!.GetValue(engine)!;
        var names = (Dictionary<string, int>)typeof(BaseEngine).GetField("spriteSheetsByName", flags)!.GetValue(engine)!;
        var sheet = new Sheet();
        sheet.AddFrameSquence("Original").AddFrame(new Box(0, 0, 8, 8), Box.EMPTY_BOX, 1, true);
        names[nameof(RideArmorStation)] = sheets.Count;
        sheets.Add(sheet);
        var station = engine.Entities.Create<RideArmorStation>().Target;
        station.Origin = (body.Origin.X, body.Hitbox.Bottom + 8);
        station.Spawn();
        station.CreateResources();
        station.NotifySpawn();
        station.PostSpawn();
        station.CheckTouchingEntities = false;
        return station;
    }

    private static void DockTick(RideArmorStation station, Player player, Keys keys = Keys.NONE, int count = 1)
    {
        for (int t = 0; t < count; t++)
        {
            player.PushKeys(keys);
            station.PreThink();
            station.DoFrame();
            station.PostThink();
        }
    }

    private ScreenShake StartDockShake()
    {
        var pulse = engine.Entities.Create<ScreenShake>().Target;
        pulse.Spawn();
        pulse.NotifySpawn();
        pulse.PostSpawn();
        pulse.StartShake();
        Assert.True(pulse.CameraShakeActive);
        return pulse;
    }

    [Theory]
    [InlineData(RideArmorModels.Frog)]
    [InlineData(RideArmorModels.Hawk)]
    [InlineData(RideArmorModels.Kangaroo)]
    public void X3RideArmorStationClearsTheMountedRowOnOpening(RideArmorModels model)
    {
        var (player, armor, _) = PrepareRideArmorExit(model);
        engine.GameManager.Context.RideArmors = RideArmorModels.Chimera | model;
        var station = SpawnRideArmorDeck(armor);
        Assert.Equal(model, station.Selection);
        DockTick(station, player);
        Assert.Equal(StationPhase.Centering, station.Phase);
        var pulse = StartDockShake();
        DockTick(station, player, count: 21);
        Assert.Equal((StationPhase.Centering, model), (station.Phase, station.Selection));
        pulse.StopShake();
        DockTick(station, player);
        Assert.Equal((StationPhase.PreparingWindow, model), (station.Phase, station.Selection));
        DockTick(station, player);
        Assert.Equal((StationPhase.Opening, RideArmorModels.Chimera), (station.Phase, station.Selection));
        DockTick(station, player, Keys.DOWN, 52);
        Assert.Equal((StationPhase.Selecting, RideArmorModels.Chimera), (station.Phase, station.Selection));
        DockTick(station, player, Keys.DOWN);
        Assert.Equal(RideArmorModels.Chimera, station.Selection);
        DockTick(station, player);
        DockTick(station, player, Keys.DOWN);
        Assert.Equal(model, station.Selection);
        Assert.Same(armor, player.MountedVehicle);
    }

    [Fact]
    public void X3RideArmorStationStartsOnChimeraAfterCancelAndReentry()
    {
        var player = PrepareFrostShield();
        PrepareRideArmorSprites();
        player.CapturePhysics(PlayerPhysicsProfile.MegaManX3);
        player.SetStandState(Direction.RIGHT);
        engine.GameManager.Context.RideArmors = RideArmorModels.Chimera | RideArmorModels.Frog;
        var station = SpawnRideArmorDeck(player);
        DockTick(station, player, count: 55);
        Assert.Equal(StationPhase.Selecting, station.Phase);
        DockTick(station, player, Keys.DOWN);
        DockTick(station, player, Keys.JUMP);
        DockTick(station, player, count: 52);
        Assert.Equal((StationPhase.WaitingForExit, RideArmorModels.Frog), (station.Phase, station.Selection));
        player.Origin += (80, 0);
        DockTick(station, player);
        Assert.Equal(StationPhase.Ready, station.Phase);
        player.Origin -= (80, 0);
        DockTick(station, player);
        Assert.Equal((StationPhase.Centering, RideArmorModels.Frog), (station.Phase, station.Selection));
        StartDockShake();
        DockTick(station, player);
        Assert.Equal((StationPhase.PreparingWindow, RideArmorModels.Frog), (station.Phase, station.Selection));
        DockTick(station, player);
        Assert.Equal((StationPhase.Opening, RideArmorModels.Chimera), (station.Phase, station.Selection));
        DockTick(station, player, count: 52);
        Assert.Equal((StationPhase.Selecting, RideArmorModels.Chimera), (station.Phase, station.Selection));
    }
}
