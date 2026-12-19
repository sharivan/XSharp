using System.Reflection;
using XSharp.Bosses.X3;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Players;
using XSharp.Engine.Content;
using Xunit;

namespace XSharp.Tests;

public class X3HornetEncounterTests
{
    [Fact]
    public void TheAttachedSaberPayloadUsesTheContactRowEvenAfterImmunityStarts()
    {
        var hornet = new BlastHornet();
        var sword = new X3SaberWeapon { Wave = true };
        Assert.Equal(8, hornet.ResolvePersistentWeaponDamage(sword, 48));

        // The attacker's OnHurt runs after the victim installs its flash row.
        for (int i = 0; i < 400 && hornet.Control.State < BlastHornetControl.Phase.Rise; i++)
            hornet.Control.Advance(default);
        Assert.Equal(BlastHornetControl.Phase.Rise, hornet.Control.State);
        hornet.Control.Advance(default(BlastHornetControl.Input) with { Damage = 8 });
        Assert.Equal(1, hornet.Control.Receiver);
        var attached = new X3SaberBeamControl();
        attached.Initialize((0, 0), true);
        attached.Hit(false);
        typeof(X3SaberWeapon).GetField("beam", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(sword, attached);
        Assert.Equal(4, hornet.ResolvePersistentWeaponDamage(sword, 4));
        Assert.Equal(0, hornet.ResolvePersistentWeaponDamage(new X3SaberWeapon(), 10));
    }

    [Fact]
    public void TheStageDoorBossBelongsToTheOptionalX3Module()
    {
        var content = new EnemyContentRegistry();
        content.RegisterModule(new Enemies.X3.X3EnemiesModule());
        Assert.Null(content.GetDefaultActorType(OriginalGame.X3, 0x53));
        content.RegisterModule(new X3BossesModule());
        Assert.Equal("XSharp.Bosses.X3.BlastHornet", content.GetDefaultActorType(OriginalGame.X3, 0x53)?.FullName);
    }
}
