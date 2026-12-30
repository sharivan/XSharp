using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private sealed class BubbleReceiver : Enemy
    {
        protected override Box GetHitbox() => new(-8, -8, 16, 16);
        public override bool PlayNativeDamageSound(Sprite attacker, FixedSingle damage) => true;
    }

    private X2BubbleSplashWeapon FireContactBubble(bool charged)
    {
        Set("soundChannels", Enumerable.Range(0, 8).Select(_ => SilentDrillChannel()).ToList());
        Set("precachedSounds", new List<PrecachedSound> { new("Enemy Helmet Hit", "fixture") });
        Set("precachedSoundsByName", new Dictionary<string, int> { ["Enemy Helmet Hit"] = 0 });
        var player = PrepareX2MovingLaunch(BaseEngine.BubbleSplashWeaponId);
        T Field<T>(string name) => (T)typeof(BaseEngine).GetField(name,
            BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!;
        var vapor = new Sheet();
        vapor.AddFrameSquence("Original").AddFrame(new Box(0, 0, 16, 16), Box.EMPTY_BOX, 1, true);
        var sheets = Field<List<SpriteSheet>>("spriteSheets");
        Field<Dictionary<string, int>>("spriteSheetsByName")[BaseEngine.WaterVaporSheet] = sheets.Count;
        sheets.Add(vapor);
        var actions = Field<Dictionary<string, PrecacheAction>>("precacheActions");
        actions[typeof(X2WaterVaporEffect).AssemblyQualifiedName!] = new(typeof(X2WaterVaporEffect)) { Called = true };
        if (charged) Assert.False(engine.ReplenishBubble(player));
        else Assert.True(engine.TryFireSelectedWeapon(player, false));
        var shot = Assert.Single(engine.Entities.OfType<X2BubbleSplashWeapon>());
        CompleteX2LaunchMotion(player, shot);
        Assert.Equal(charged, shot.Charged);
        Assert.False(shot.Emitter);
        return shot;
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void BubbleDefersItsBurstAndCanReachANeighborAfterALethalHit(bool charged)
    {
        var shot = FireContactBubble(charged);
        var next = new BubbleReceiver { Origin = shot.Origin, Health = 9 };
        int damage = charged ? 5 : 2;
        Assert.True(shot.CanHit(next));
        shot.NotifyHit(new BubbleReceiver { Health = 2 }, damage);
        Assert.Empty(engine.Entities.OfType<X2WaterVaporEffect>());
        Assert.True(shot.CanHit(next));
        shot.NotifyHit(next, damage);
        Assert.False(shot.CanHit(next));
        var origin = shot.Origin;
        AdvanceSpecialSlot(shot);
        Assert.Equal(origin, shot.Origin);
        Assert.False(shot.CanHit(next));
        Assert.Equal(charged ? 0 : 1, engine.Entities.OfType<X2WaterVaporEffect>().Count());
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void BubbleBurstRemainsEligibleUntilItHitsASurvivor(bool charged)
    {
        var shot = FireContactBubble(charged);
        var target = new BubbleReceiver { Origin = shot.Origin, Health = 2 };
        var origin = shot.Origin;
        for (int n = 0; n < 3; n++)
        {
            Assert.True(shot.CanHit(target));
            shot.NotifyHit(target, charged ? 5 : 2);
            for (int i = 0; i < 20; i++)
            {
                AdvanceSpecialSlot(shot);
                Assert.True(shot.CanHit(target));
                Assert.Equal(origin, shot.Origin);
            }
        }
        shot.NotifyHit(target, 0);
        Assert.False(shot.CanHit(target));
        AdvanceSpecialSlot(shot);
        Assert.False(shot.CanHit(target));
    }

    [Theory]
    [InlineData(false, 37)]
    [InlineData(true, 44)]
    public void ADeadlyBubbleStillScansBeforeItsRemoval(bool charged, int last)
    {
        var shot = FireContactBubble(charged);
        var target = new BubbleReceiver { Origin = shot.Origin, Health = 2 };
        shot.NotifyHit(target, charged ? 5 : 2);
        for (int age = 1; age <= last; age++)
        {
            AdvanceSpecialSlot(shot);
            Assert.False(shot.MarkedToRemove);
            Assert.True(shot.CanHit(target));
        }
        AdvanceSpecialSlot(shot);
        Assert.True(shot.MarkedToRemove);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void AReflectedBubbleCannotHitDuringItsBurst(bool charged)
    {
        var shot = FireContactBubble(charged);
        shot.Reflect();
        Assert.Equal(0, shot.Damage);
        Assert.Empty(engine.Entities.OfType<X2WaterVaporEffect>());
        AdvanceSpecialSlot(shot);
        Assert.Equal(0, shot.Damage);
        Assert.Equal(charged ? 0 : 1, engine.Entities.OfType<X2WaterVaporEffect>().Count());
    }
}
