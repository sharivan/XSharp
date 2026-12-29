using XSharp.Bosses.X3;
using XSharp.Engine;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void KurageilClawReflectsANormalPelletThroughTheLastDockingVisit(bool right)
    {
        engine.PlayerProfile = PlayerProfile.X3;
        engine.PlayerBuster = BusterProfile.X3;
        PrepareBusterSheet();
        PrepareSlidameDestruction();
        var sounds = Get<Dictionary<string, int>>("precachedSoundsByName");
        sounds["Small Hit"] = sounds["Enemy Helmet Hit"] = 0;
        var player = Target();
        player.Direction = right ? Direction.LEFT : Direction.RIGHT;
        var claw = new VoltKurageilShot { Alive = true, Health = 6 };
        claw.Control.Start(KurageilShot.Returning, right, new(right ? 4640 : 4576, 564), 0, right ? 19 : 13);
        for (int move = 1; move <= 132; move++)
        {
            claw.Control.Advance(default, (byte)move, static p => p.Y.Floor() >= 704);
            if (move is not (1 or 46 or 47 or 92 or 93 or 131 or 132)) continue;
            var pellet = engine.Entities.Create<NativeX3Buster>(new
            {
                PlayerOwner = player, WeaponId = (byte)0, OverrideProfile = BusterProfile.X3, Origin = new Vector(128, 100)
            }).Target;
            pellet.Spawn();
            StartArmWeapon(pellet);
            for (int i = 0; i < 3 && pellet.Damage == 0; i++)
            {
                pellet.PreThink();
                pellet.DoFrame();
            }
            Assert.Equal(2, pellet.OriginalState.Routine);
            // $04:CB74 sees the post-motion center. Pixel 14 touches,
            // while the adjacent center on either side misses.
            claw.Origin = pellet.Origin + (right ? -15 : 15, 0);
            Assert.False(pellet.CanHit(claw));
            claw.Origin = pellet.Origin + (right ? -14 : 14, 0);
            Assert.True(pellet.CanHit(claw));
            pellet.Hit(claw);
            Assert.Equal(6, claw.Health.Floor());
            Assert.Equal(4, pellet.OriginalState.Routine);
            Assert.Equal(0, pellet.Damage.Floor());
            Assert.False(pellet.CanHit(claw));
            pellet.Kill();
        }
    }
}
