using System.Reflection;
using XSharp.Bosses.X3;
using XSharp.Engine;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;
using Xunit;
using Kind = XSharp.Bosses.X3.BlastHornetControl.ShotKind;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(Kind.Volley)]
    [InlineData(Kind.Bee)]
    [InlineData(Kind.Tracker)]
    public void FrostShieldInterceptsHornetShotsAndAccountsForEachSlotOnce(Kind kind)
    {
        var (shield, advance) = FormShield(true);
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        var actions = (Dictionary<string, PrecacheAction>)typeof(BaseEngine)
            .GetField("precacheActions", flags)!.GetValue(engine)!;
        foreach (var type in new[] { typeof(BlastHornet), typeof(BossHealthHUD), typeof(BlastHornetProjectile) })
            actions[type.AssemblyQualifiedName!] = new PrecacheAction(type) { Called = true };

        var sheet = new Sheet();
        foreach (string name in new[] { "Volley", "Tracker", "Bee" })
            sheet.AddFrameSquence(name).AddFrame(new Box(0, 0, 12, 12), Box.EMPTY_BOX, 1, true);
        var sheets = (List<SpriteSheet>)typeof(BaseEngine).GetField("spriteSheets", flags)!.GetValue(engine)!;
        var names = (Dictionary<string, int>)typeof(BaseEngine).GetField("spriteSheetsByName", flags)!.GetValue(engine)!;
        names["X3.BlastHornet"] = sheets.Count;
        sheets.Add(sheet);

        var body = engine.Entities.Create<BlastHornet>().Target;
        body.Alive = true;
        var group = body.Projectiles;
        group.Launch(body, new(kind, shield.Origin, 1, 1, 0));
        var shot = Assert.Single(engine.Entities.OfType<BlastHornetProjectile>());
        shot.NotifySpawn();
        shot.PostSpawn();
        Assert.Equal(0, shot.ContactDamage.Floor());
        Assert.False(shield.CanHit(shot));
        var later = Incoming(shield.Origin, 100, 1); // Priority 0 follows the Hornet slot at -1.

        advance();
        Assert.True(shot.MarkedToRemove);
        Assert.False(later.MarkedToRemove);
        Assert.Equal(kind == Kind.Tracker, group.TrackerExpired);
        Assert.False(group.TrackerLocked);
        Assert.Equal(kind == Kind.Bee ? 1 : 0, group.Prepare(default, 8).ReturnedBees);

        shot.Kill();
        advance();
        Assert.True(later.MarkedToRemove);
        Assert.Equal(0, group.Prepare(default, 8).ReturnedBees);
    }
}
