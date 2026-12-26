using XSharp.Bosses.X3;
using XSharp.Engine;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Fact]
    public void PressDisposerRestoresTheFourteenFloorCellsOnTheFirstDefeatVisitOnly()
    {
        Floor();
        Target();
        PrepareFacingSprite<BossHealthHUD>("HP", "Boss", 1);
        PrepareFacingSprite<PressDisposer>("X3.PressDisposer", "Original", 1);
        PrepareFacingSprite<PressDisposerPart>("X3.PressDisposer.Flood", "Original", 1);
        Set("precachedSoundsByName", new Dictionary<string, int>());
        var boss = engine.Entities.Create<PressDisposer>().Target;
        boss.Spawn();
        boss.NotifySpawn();
        boss.PostSpawn();
        boss.LockPlayerOnDefeat = false;
        for (int i = 0; i < 94; i++) boss.Control.Advance(new(48, 174));
        Assert.True(boss.Control.ConveyorActive);

        // X3 USA $13:C81A and $13:CCC5. Start with program $0C already
        // applied, before any flooding. The impact leaves the belt in place.
        var layout = engine.World.ForegroundLayout;
        while (layout.GetMapByID(0x2AF) == null) layout.AddMap();
        Vector Cell(int i) => boss.Room + (24 + 16 * i, 200) + Consts.WORLD_OFFSET;
        int[] belt = [0x2A9, 0x2AA, 0x2AA, 0x2AA, 0x2AA, 0x2AA, 0x2AA,
                      0x2AA, 0x2AA, 0x2AA, 0x2AA, 0x2AA, 0x2AA, 0x2AF];
        for (int i = 0; i < belt.Length; i++)
            layout.SetMapLocal(Cell(i), layout.GetMapByID(belt[i]));
        var left = layout.GetMapFrom(Cell(-1));
        var right = layout.GetMapFrom(Cell(14));

        boss.Die();
        Assert.Equal(PressPhase.Defeated, boss.Control.Phase);
        Assert.Equal(0, boss.ExplodingFrameCounter);
        Assert.True(boss.BackgroundVisible);
        for (int i = 0; i < belt.Length; i++)
            Assert.Same(layout.GetMapByID(belt[i]), layout.GetMapFrom(Cell(i)));

        // $13:CCC7 runs program $0D before $13:CCE6 toggles BG2.
        StepGansekiCarrier(boss);
        Assert.Equal(1, boss.ExplodingFrameCounter);
        Assert.False(boss.BackgroundVisible);
        for (int i = 0; i < belt.Length; i++)
            Assert.Same(layout.GetMapByID(i == 0 ? 0x2A : i == 13 ? 0x2C : 0x2B), layout.GetMapFrom(Cell(i)));
        Assert.Same(left, layout.GetMapFrom(Cell(-1)));
        Assert.Same(right, layout.GetMapFrom(Cell(14)));

        // The delay handler at $13:CCF8 must not replay the map change.
        var replacement = layout.AddMap();
        layout.SetMapLocal(Cell(7), replacement);
        StepGansekiCarrier(boss);
        Assert.Equal(2, boss.ExplodingFrameCounter);
        Assert.True(boss.BackgroundVisible);
        Assert.Same(replacement, layout.GetMapFrom(Cell(7)));
    }
}
