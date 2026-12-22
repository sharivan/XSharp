using System.Reflection;
using XSharp.Enemies.X3;
using XSharp.Engine.Graphics;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(-32, true)]
    [InlineData(-33, false)]
    [InlineData(255, true)]
    [InlineData(256, false)]
    public void SaberTracksAnActorWithoutNativeSubmissionBeforeScroll(int relativeY, bool inside)
    {
        var player = PrepareSaberSlots(1);
        var actions = (Dictionary<string, PrecacheAction>)typeof(BaseEngine).GetField("precacheActions",
            BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!;
        var type = typeof(GravityTargetProbe);
        actions[type.AssemblyQualifiedName!] = new(type) { Called = true };
        var target = engine.Entities.Create<GravityTargetProbe>().Target;
        target.Prepare();
        target.Health = 32;
        target.Visible = false;
        target.KillOnOffscreen = false;
        Assert.True(engine.SpawnSaberWeapon(player, true, (96, 100), Direction.RIGHT));
        var wave = Assert.Single(engine.Entities.OfType<X3SaberWeapon>());
        wave.NotifySpawn();
        wave.PostSpawn();
        wave.HurtAfterAcceptedContact(target, 8);
        Assert.Equal(5, wave.NativeWeaponIndex);
        for (int i = 0; i < 14; i++) AdvanceSpecialSlot(wave);
        engine.Camera.Top = 100.5;
        target.Origin = (160.75, 100.75 + relativeY);
        target.PreThink();
        target.DoFrame();
        engine.Camera.Top = target.Origin.Y + (inside ? 33 : 32);
        AdvanceSpecialSlot(wave);
        Assert.Equal(inside, wave.Visible);
        Assert.Equal(24, target.Health.Floor());
        if (inside) Assert.Equal(target.PixelOrigin + new Vector(0.25, 0.75), wave.Origin);
        AdvanceSpecialSlot(wave);
        Assert.Equal(inside ? 0 : 1, engine.X3WeaponPool().Pool.FreeCount);
    }

    [Theory]
    [InlineData(14, false)]
    [InlineData(14, true)]
    [InlineData(27, false)]
    [InlineData(27, true)]
    public void SaberAttachmentReadsTheLastGunnerSubmissionBeforeCameraScroll(int tick, bool submitted)
    {
        var player = PrepareDrillReceiver(typeof(HeadGunner), HeadGunner.Data, typeof(HeadGunnerShot));
        PrepareSaberSheet();
        engine.Camera.Size = (256, 224);
        engine.Camera.LeftTop = (0, 0);
        var gunner = engine.Entities.Create<HeadGunner>(new { Origin = new Vector(180, 100) }).Target;
        gunner.Spawn();
        gunner.CreateResources();
        gunner.NotifySpawn();
        gunner.PostSpawn();
        // An ordinary 18 HP gunner would die on contact. Keep the receiver
        // alive to isolate +0E from the lethal branch of $04:CF38.
        gunner.Health = 60;
        void DispatchTarget()
        {
            gunner.PreThink();
            gunner.DoFrame();
            gunner.PostThink();
        }
        DispatchTarget();
        var wave = engine.Entities.Create<X3SaberWeapon>(new
        {
            PlayerOwner = player, Wave = true, InitialDirection = Direction.RIGHT, Origin = player.Origin
        }).Target;
        wave.Spawn();
        wave.NotifySpawn();
        wave.PostSpawn();
        wave.Hit(gunner);
        Assert.Equal(5, wave.NativeWeaponIndex);
        int health = gunner.Health.Floor();
        for (int i = 0; i < tick; i++) AdvanceSpecialSlot(wave);
        // $07:C4FE stops submitting at -33, but $07:C502 does not release until -65.
        engine.Camera.Top = gunner.Origin.Y + (submitted ? 32 : 33);
        DispatchTarget();
        Assert.True(gunner.Alive && !gunner.MarkedToRemove);
        engine.Camera.Top = gunner.Origin.Y + (submitted ? 33 : 32);
        AdvanceSpecialSlot(wave);
        Assert.Equal(submitted, wave.Visible);
        Assert.Equal(health - (submitted && tick == 27 ? 4 : 0), gunner.Health.Floor());
        if (submitted) Assert.Equal(gunner.PixelOrigin, wave.Origin);
        else Assert.True(wave.MarkedToRemove || !wave.Alive);
    }
}
