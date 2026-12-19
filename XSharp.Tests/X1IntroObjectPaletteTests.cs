using Moq;
using XSharp.Engine;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Enemies.BombBeen;
using XSharp.Engine.Entities.Enemies.GunVolt;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using Xunit;
using Highway = XSharp.Enemies.X1;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Fact]
    public void X1IntroObjectPaletteTracksTheDamageFlashAndReturnsToTheAssignedBank()
    {
        (Enemy actor, byte bank)[] cases =
        [
            (new Spiky(), 4), (new Jamminger(), 5), (new BombBeen(), 6),
            (new Highway.BallDeVoux(), 5), (new Highway.Crusher(), 5), (new Highway.CrusherHead(), 5),
            (new Highway.RoadAttackerPassenger(), 4)
        ];
        foreach (var (actor, bank) in cases)
        {
            Assert.Equal((byte?)bank, actor.OriginalObjectPalette);
            actor.PaletteName = "flashingPalette";
            Assert.Equal((byte?)0, actor.OriginalObjectPalette);
            actor.PaletteName = "normal";
            Assert.Equal((byte?)bank, actor.OriginalObjectPalette);
        }
    }

    [Fact]
    public void X1IntroObjectPaletteFollowsTheResourceSelectorAndNotASpawnCoordinate()
    {
        var gun = new GunVolt();
        void SetBank(int bank) => typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentResourceState))!
            .SetValue(engine, new LevelResourceState(bank, 0, 0));
        SetBank(1);
        Assert.Equal((byte?)5, gun.OriginalObjectPalette);
        gun.PaletteName = "flashingPalette";
        Assert.Equal((byte?)0, gun.OriginalObjectPalette);
        gun.PaletteName = "GunVoltPalette";
        SetBank(3);
        Assert.Equal((byte?)4, gun.OriginalObjectPalette);
        SetBank(9);
        Assert.Null(gun.OriginalObjectPalette);
        SetBank(1);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, (ushort)8);
        Assert.Null(gun.OriginalObjectPalette);
        Assert.Null(new Spiky().OriginalObjectPalette);
        Assert.Null(new Jamminger().OriginalObjectPalette);
        Assert.Null(new BombBeen().OriginalObjectPalette);
        Assert.Null(new BombBeenBomb().OriginalObjectPalette);
        Assert.Null(new Highway.BallDeVoux().OriginalObjectPalette);
    }

    [Fact]
    public void X1IntroObjectPaletteSplitsTrafficAssembliesAndExemptsTheBombBlast()
    {
        var bomb = new BombBeenBomb { PaletteName = "bombBeenPalette" };
        Assert.Equal((byte?)6, bomb.OriginalObjectPalette);
        bomb.PaletteName = BombBeen.BlastSheet;
        Assert.Equal((byte?)2, bomb.OriginalObjectPalette);
        var car = new Highway.HighwayCar();
        foreach (var model in Enum.GetValues<Highway.HighwayCarModel>())
        {
            car.Model = model;
            Assert.Equal((byte?)(5 + (int)model), car.OriginalObjectPalette);
        }
        Assert.Equal((byte?)5, new Highway.CrusherChain().OriginalObjectPalette);
        Assert.Equal((byte?)5, new Highway.CrusherBurst().OriginalObjectPalette);
        Assert.Equal((byte?)5, new Highway.CrusherDebris().OriginalObjectPalette);
        Assert.Equal((byte?)7, new Highway.HighwayCollapse().OriginalObjectPalette);
        Assert.Equal((byte?)4, new Highway.RoadAttackerDebris().OriginalObjectPalette);
        Assert.Equal((byte?)5, new Highway.RoadAttackerClamp().OriginalObjectPalette);
        Assert.Equal((byte?)0, new Highway.RoadAttackerShot().OriginalObjectPalette);
    }

    [Fact]
    public void X1IntroObjectPalettePairsTheCarBodyWithTheWheelsIncludingDamage()
    {
        Prepare(typeof(Highway.RoadAttacker));
        var palettes = Get<List<Palette>>("precachedPalettes");
        var normal = palettes[0] = new Mock<Palette>().Object;
        var flash = new Mock<Palette>().Object;
        Get<Dictionary<string, int>>("precachedPalettesByName")["flashingPalette"] = palettes.Count;
        palettes.Add(flash);
        var driver = Spawn(typeof(Highway.RoadAttacker));
        var body = Assert.Single(engine.Entities.OfType<Highway.RoadAttackerBody>());
        Assert.Equal((byte?)4, body.OriginalObjectPalette);
        Assert.Same(normal, body.Palette);
        driver.PaletteName = "flashingPalette";
        Assert.Equal((byte?)0, body.OriginalObjectPalette);
        Assert.Same(flash, body.Palette);
        driver.PaletteName = Highway.RoadAttacker.Data.Key;
        Assert.Equal((byte?)4, body.OriginalObjectPalette);
        Assert.Same(normal, body.Palette);
    }
}
