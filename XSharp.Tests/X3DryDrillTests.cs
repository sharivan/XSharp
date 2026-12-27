using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Games;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(512, true)]
    [InlineData(1, false)]
    [InlineData(769, true)]
    public void X3DryDrillStopsRefreshingOnlyAfterItsFinalSustainDebit(int available, bool animate)
    {
        engine.PlayerProfile = PlayerProfile.X3;
        PrepareTornadoFang();
        engine.EquipArmor(ArmorParts.Arms, new(OriginalGame.X3));
        using var sheet = X2LadderSheet();
        engine.PlayerPhysics = PlayerPhysicsProfile.MegaManX3;
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManX3, Keys.SHOT);
        Set("player", engine.Entities.GetReferenceTo<Player>(player));
        Assert.True(engine.TryFireSelectedWeapon(player, true));
        var shot = Assert.Single(FangShots());
        shot.CreateResources();
        shot.NotifySpawn();
        shot.PostSpawn();
        const BindingFlags flags = BindingFlags.NonPublic | BindingFlags.Instance;
        typeof(X3TornadoFangWeapon).GetField("initializedFrame", flags)!.SetValue(shot, -1L);
        var think = typeof(X3TornadoFangWeapon).GetMethod("OnThink", flags)!;
        const string id = BaseEngine.TornadoFangWeaponId;
        Assert.True(engine.TrySetWeaponEnergy(id, available));
        for (int age = 2; age <= 64; age++)
        {
            player.Tick(Keys.SHOT, animate);
            think.Invoke(shot, null);
            Assert.True(player.Shooting);
            Assert.Equal(age, shot.ChargedState.Age);
        }

        // Tornado Fang 1883. An accepted age-64 update still resets
        // +$50, even when the debit leaves no energy for the next pass.
        bool dry = available <= 768;
        Assert.Equal(dry ? 0 : 1, engine.GetWeaponEnergy(id));
        Assert.True(shot.ChargedState.Attached);
        player.ClearFloorContact();
        player.Origin = (128, 150);
        player.Fall();
        for (int tick = 1; tick <= 16; tick++)
        {
            player.Tick(Keys.SHOT, animate);
            Assert.True(player.Shooting);
            if (tick == 1)
                Assert.True(shot.ChargedState.Attached);
            if (!shot.MarkedToRemove)
                think.Invoke(shot, null);
            Assert.Equal(!dry, shot.ChargedState.Attached);
        }
        Assert.True(player.AirPresentation is { Image: 36, Ticks: 4 });
        player.Tick(Keys.SHOT, animate);
        Assert.Equal(!dry, player.Shooting);
        Assert.Equal(dry ? (byte)27 : (byte)36, player.AirPresentation?.Image);
        Assert.Equal((byte)3, player.AirPresentation?.Ticks);
    }
}
