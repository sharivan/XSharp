using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Enemies.X3;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private X3SaberWeapon ReservedSaber(Player player, bool wave)
    {
        if (!Get<Dictionary<string, int>>("spriteSheetsByName").ContainsKey(BaseEngine.SaberWeaponSheet))
            PrepareFacingSprite<X3SaberWeapon>(BaseEngine.SaberWeaponSheet, "Original", 32);
        var shot = engine.Entities.Create<X3SaberWeapon>().Target;
        shot.PlayerOwner = player;
        shot.Wave = wave;
        shot.Origin = (16, 16);
        shot.SpawnInSlot(engine.X3WeaponPool());
        return shot;
    }

    [Theory]
    [InlineData(false, false, 111, true)]
    [InlineData(true, false, 111, true)]
    [InlineData(true, false, 112, false)]
    [InlineData(false, true, 111, true)]
    [InlineData(true, true, 111, true)]
    public void WalkBlasterSeesMeleeAndWaveBeforeTheWeaponPass(bool slots, bool wave, int range, bool crouches)
    {
        engine.UseOriginalObjectSlots = slots;
        var body = SpawnWalkBlaster(100 + range);
        var shot = ReservedSaber(engine.Player, wave);
        Assert.True(shot.Spawning);
        Assert.Equal(wave, shot.BlocksWeaponSwitch);
        Assert.Equal(wave, engine.HasSwitchBlockingPlayerShot);
        TickWalkBlaster(body);
        Assert.Equal(crouches ? 0 : 17, body.CurrentAnimation.CurrentFrame);
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public void TombortSeesTheSwordBeforeTheSeparateWave(bool slots, bool wave)
    {
        engine.UseOriginalObjectSlots = slots;
        Prepare(typeof(Tombort));
        var player = Target();
        var body = (Tombort)Spawn(typeof(Tombort));
        engine.RNG.UpdateSeed(1);
        ReservedSaber(player, wave);
        TickTombort(body, 96);
        Assert.Equal(new Vector(100, 100), body.Origin);
        TickTombort(body);
        Assert.Equal(19, body.CurrentAnimation.CurrentFrame);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void OwnershipAndRetirementControlTheCountIndependentlyOfPoolOccupancy(bool slots)
    {
        engine.UseOriginalObjectSlots = slots;
        var player = Target();
        if (slots) Assert.True(engine.X3WeaponPool().Pool.TryAllocate(401, out _));
        Assert.Equal(0, engine.OutstandingX3Weapons);
        var shortBlade = ReservedSaber(player, false);
        Assert.Equal(1, engine.OutstandingX3Weapons);
        Assert.False(engine.HasSwitchBlockingPlayerShot);
        var wave = ReservedSaber(player, true);
        Assert.Equal(2, engine.OutstandingX3Weapons);
        Assert.True(engine.HasSwitchBlockingPlayerShot);
        shortBlade.Kill();
        Assert.True(shortBlade.MarkedToRemove);
        Assert.Equal(1, engine.OutstandingX3Weapons);
        Assert.True(engine.HasSwitchBlockingPlayerShot);
        Target();
        Assert.Equal(0, engine.OutstandingX3Weapons);
        Assert.False(engine.HasSwitchBlockingPlayerShot);
        Assert.True(wave.Spawning);
    }
}
