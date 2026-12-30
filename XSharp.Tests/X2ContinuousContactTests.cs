using System.Reflection;
using XSharp.Enemies.X2;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Players;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class X2ContinuousContactTests
{
    private sealed class Receiver : Enemy
    {
        protected override Box GetHitbox() => new(-9, -9, 18, 18);
        public override bool PlayNativeDamageSound(XSharp.Engine.Entities.Sprite attacker, FixedSingle damage) => true;
    }

    private static NativeSpecialWeaponArt Art(string family, byte selector)
    {
        using var stream = typeof(X2ContinuousContactTests).Assembly.GetManifestResourceStream($"Weapons/X2/{family}.bin");
        return new NativeSpecialWeaponArt(stream!, OriginalGame.X2, selector);
    }

    private static FieldInfo Controller(Weapon shot) =>
        shot.GetType().GetField("control", BindingFlags.Instance | BindingFlags.NonPublic)!;

    internal static X2ScriptedWeapon Launch(int selector, bool charged)
    {
        X2ScriptedWeapon shot;
        switch (selector)
        {
            case 10:
                shot = new X2SonicSlicerWeapon();
                var slicer = new X2SonicSlicerControl();
                slicer.Begin(Art("SonicSlicer", 10), (100, 100), true, charged, 1, 0, 0);
                Controller(shot).SetValue(shot, slicer);
                break;
            case 14:
                shot = new X2MagnetMineWeapon();
                var mine = new X2MagnetMineControl();
                mine.Begin(Art("MagnetMine", 14), (100, 100), true, charged, 0, 0);
                Controller(shot).SetValue(shot, mine);
                break;
            default:
                shot = new X2SilkShotWeapon();
                var silk = new X2SilkShotControl();
                var art = Art("SilkShot", 6);
                silk.Begin(art, (100, 100), true, charged, 1, charged, 0, 0, false, 0, 0, () => 0);
                silk.Step(art, new((100, 100), Vector.NULL_VECTOR, true, false), 0, 0, 0, (_, _) => 0, () => 0);
                Assert.True(silk.CanDamage);
                Controller(shot).SetValue(shot, silk);
                break;
        }
        shot.Charged = charged;
        shot.Member = 1;
        shot.Damage = shot.BaseDamage;
        return shot;
    }

    internal static (int Routine, bool CanDamage) State(Weapon shot) => Controller(shot).GetValue(shot) switch
    {
        X2SonicSlicerControl s => (s.Routine, s.CanDamage),
        X2MagnetMineControl m => (m.Routine, m.CanDamage),
        X2SilkShotControl f => (f.Routine, f.CanDamage),
        _ => throw new InvalidOperationException()
    };

    private static int DamageFor(Enemy receiver, Weapon shot) =>
        (int)(FixedSingle)receiver.GetType().GetMethod("GetWeaponDamage",
            BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(receiver, [shot, shot.BaseDamage])!;

    [Theory]
    [InlineData(10, false, 4, 4)]
    [InlineData(10, true, 1, 1)]
    [InlineData(14, false, 5, 1)]
    [InlineData(14, true, 5, 1)]
    [InlineData(6, false, 15, 3)]
    [InlineData(6, true, 30, 6)]
    public void OnlyLethalHitsLetTheWeaponReachTheNextBody(int selector, bool charged, int damage, int classOne)
    {
        var next = new Receiver { Health = damage + 1 };
        var shot = Launch(selector, charged);
        Assert.Equal(damage, DamageFor(new SoleSolar(), shot));
        Assert.Equal(damage, DamageFor(new JellySeeker(), shot));
        Assert.Equal(classOne, DamageFor(new Tiranos(), shot));
        Assert.True(shot.CanHit(next));
        shot.NotifyHit(new Receiver { Health = damage }, damage);
        Assert.Equal((6, true), State(shot));
        Assert.True(shot.CanHit(next));
        shot.NotifyHit(new Receiver { Health = 1 }, damage);
        Assert.True(shot.CanHit(next));
        shot.NotifyHit(next, damage);
        Assert.Equal((8, false), State(shot));
        Assert.False(shot.CanHit(next));
        Assert.Equal(0, shot.Damage);

        var stopped = Launch(selector, charged);
        stopped.NotifyHit(next, 0);
        Assert.Equal((8, false), State(stopped));
        Assert.False(stopped.CanHit(next));

        var blocked = Launch(selector, charged);
        blocked.NotifyHit(new Receiver { Health = 1, Invincible = true }, damage);
        Assert.Equal((8, false), State(blocked));
        Assert.False(blocked.CanHit(next));
    }

    [Fact]
    public void ChargedSlicerMayHitOnConsecutiveVisitsWithoutRestartingTheBurst()
    {
        var shot = Launch(10, true);
        var art = Art("SonicSlicer", 10);
        var field = Controller(shot);
        var s = (X2SonicSlicerControl)field.GetValue(shot)!;
        for (int i = 0; i < 31; i++) s.Step(art, 0, 0, (_, _) => 0);
        Assert.Equal(4, s.Phase);
        // $01:A658 toggles the inhibit after every response. The initial
        // expansion resets it once, independently of the flight substate.
        for (int age = 63; age <= 81; age++)
        {
            Assert.Equal(age is <= 70 or 72 or 73 or 75 or 77 or 79, s.CanDamage);
            if (age is <= 70 or 72 or 73)
            {
                field.SetValue(shot, s);
                shot.Damage = shot.BaseDamage;
                shot.NotifyHit(new Receiver { Health = age <= 70 ? 71 - age : 74 - age }, 1);
                s = (X2SonicSlicerControl)field.GetValue(shot)!;
                Assert.Equal(age is 70 or 73 ? 6 : 8, s.Routine);
                Assert.Equal(0, s.Phase);
                Assert.Equal(age is 70 or 73 ? 0 : 1, s.ScanBlock);
                Assert.Equal(age == 63 ? 20 : 28, s.Hitbox.Width.Floor());
            }
            if (age == 81) break;
            s.Step(art, 0, 0, (_, _) => 0);
            Assert.Equal(age == 63 ? 0x3E : 0, s.Cue);
        }
        Assert.Equal((10, 10), ((int)s.Routine, (int)s.ScanBlock));
    }

    internal static X2MagnetMineWeapon AttachedMine(int age)
    {
        var shot = (X2MagnetMineWeapon)Launch(14, false);
        var art = Art("MagnetMine", 14);
        var mine = (X2MagnetMineControl)Controller(shot).GetValue(shot)!;
        for (int t = 1; t <= age; t++)
            mine.Step(art, 0, 0, t, false, false, _ => true, (_, _) => 0, _ => false);
        Assert.Equal(2, mine.Phase);
        Assert.Equal(age == 2 ? 2 : 4, mine.Attachment);
        Controller(shot).SetValue(shot, mine);
        return shot;
    }

    [Theory]
    [InlineData(2, 0)]
    [InlineData(2, 4)]
    [InlineData(2, 5)]
    [InlineData(13, 0)]
    [InlineData(13, 4)]
    [InlineData(13, 5)]
    public void OnlyAnAcceptedLastPointPreservesBothMineSubstates(int age, int damage)
    {
        var shot = AttachedMine(age);
        shot.NotifyHit(new Receiver { Health = 5 }, damage);
        var mine = (X2MagnetMineControl)Controller(shot).GetValue(shot)!;
        int previousAttachment = age == 2 ? 2 : 4;
        Assert.Equal(damage == 5 ? 2 : 0, mine.Phase);
        Assert.Equal(damage == 5 ? previousAttachment : 0, mine.Attachment);
        Assert.Equal(age == 13, mine.Released);
    }

    [Fact]
    public void AnExplodingMineRetainsItsClockAndScansOnItsLastEvenVisit()
    {
        var shot = Launch(14, false);
        var art = Art("MagnetMine", 14);
        shot.NotifyHit(new Receiver { Health = 8 }, 5);
        var field = Controller(shot);
        var mine = (X2MagnetMineControl)field.GetValue(shot)!;
        for (int age = 1; age <= 24; age++)
        {
            mine.Step(art, 0, 0, age, false, false, _ => false, (_, _) => 0, _ => false);
            Assert.Equal(age % 2 == 0, mine.CanDamage);
            Assert.Equal(2, mine.Phase);
            Assert.Equal(age == 1 ? 0x23 : 0, mine.Cue);
            Assert.Equal(age == 24, mine.Chain);
            if (age != 2) continue;
            field.SetValue(shot, mine);
            shot.Damage = shot.BaseDamage;
            shot.NotifyHit(new Receiver { Health = 3 }, 5);
            mine = (X2MagnetMineControl)field.GetValue(shot)!;
            Assert.Equal(6, mine.Routine);
        }
        Assert.Equal(10, mine.Routine);
        mine.Step(art, 0, 0, 25, false, false, _ => false, (_, _) => 0, _ => false);
        Assert.False(mine.CanDamage);
    }

    [Theory]
    [InlineData(10, false)]
    [InlineData(10, true)]
    [InlineData(14, false)]
    [InlineData(14, true)]
    [InlineData(6, false)]
    [InlineData(6, true)]
    public void AChainedMineChangesTheActionWithoutClosingTheReceiverScan(int selector, bool charged)
    {
        var shot = Launch(selector, charged);
        shot.OnMineChain();
        Assert.Equal((8, true), State(shot));
        shot.NotifyHit(new Receiver { Health = 8 }, 1);
        Assert.Equal((8, false), State(shot));
    }

    private static T Restore<T>(T control, bool named)
    {
        using var bytes = new MemoryStream();
        using var serializer = new XSharp.Serialization.BinarySerializer(bytes) { MemberMetadata = named };
        serializer.WriteObject(control);
        bytes.Position = 0;
        return Assert.IsType<T>(serializer.ReadObject());
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void SlicerBurstResumesWithoutAnotherExpansionAfterLoad(bool named)
    {
        var shot = Launch(10, true);
        shot.NotifyHit(new Receiver { Health = 8 }, 1);
        var control = (X2SonicSlicerControl)Controller(shot).GetValue(shot)!;
        var art = Art("SonicSlicer", 10);
        control.Step(art, 0, 0, (_, _) => 0);
        var resumed = Restore(control, named);
        Assert.Equal(28, resumed.Hitbox.Width.Floor());
        resumed.Step(art, 0, 0, (_, _) => 0);
        Assert.Equal(0, resumed.Cue);
        Assert.False(resumed.CanDamage);
    }

    [Fact]
    public void SilkInhibitIsNamedOnlyAndHeldDebrisRemainsHarmlessInBothFormats()
    {
        var field = typeof(X2SilkShotControl).GetField("scanBlocked", BindingFlags.NonPublic | BindingFlags.Instance);
        Assert.NotNull(field);
        Assert.True(field.IsDefined(typeof(XSharp.Serialization.NamedSnapshotOnlyAttribute), false));

        var art = Art("SilkShot", 6);
        var silk = new X2SilkShotControl();
        silk.Begin(art, (100, 100), true, true, 1, true, 0, 0, false, 0, 0, () => 0);
        Assert.False(Restore(silk, false).CanDamage);
        Assert.False(Restore(silk, true).CanDamage);

        var shot = Launch(6, true);
        shot.NotifyHit(new Receiver { Health = 31 }, 30);
        silk = (X2SilkShotControl)Controller(shot).GetValue(shot)!;
        silk.Step(art, default, 1, 0, 0, (_, _) => 0, () => 0);
        Assert.False(Restore(silk, true).CanDamage);
    }

    [Fact]
    public void OffscreenRemovalStillPermitsTheLastScanOfAnUnblockedSlot()
    {
        var slicer = new X2SonicSlicerControl();
        var blade = Art("SonicSlicer", 10);
        slicer.Begin(blade, (500, 500), true, true, 1, 0, 0);
        for (int n = 0; n < 60 && slicer.Routine == 2; n++)
            slicer.Step(blade, 0, 0, (_, _) => 0);
        var bladeShot = new X2SonicSlicerWeapon { Charged = true };
        Controller(bladeShot).SetValue(bladeShot, slicer);
        bladeShot.OnMineChain();
        Assert.Equal((10, true), State(bladeShot));
        slicer.Step(blade, 0, 0, (_, _) => 0);
        Assert.False(slicer.CanDamage);

        var silk = new X2SilkShotControl();
        var shard = Art("SilkShot", 6);
        silk.Begin(shard, (500, 500), true, false, 1, false, 0, 0, false, 0, 0, () => 0);
        Assert.False(silk.CanDamage);
        silk.Step(shard, default, 1, 0, 0, (_, _) => 0, () => 0);
        var fragment = new X2SilkShotWeapon();
        Controller(fragment).SetValue(fragment, silk);
        fragment.OnMineChain();
        Assert.Equal((10, true), State(fragment));
        silk.Step(shard, default, 2, 0, 0, (_, _) => 0, () => 0);
        Assert.False(silk.CanDamage);
    }
}

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(10, false)]
    [InlineData(10, true)]
    [InlineData(14, false)]
    [InlineData(14, true)]
    [InlineData(6, false)]
    [InlineData(6, true)]
    public void ReflectedSpecialWeaponStopsBeforeTheNextReceiver(int selector, bool charged)
    {
        Set("soundChannels", Enumerable.Range(0, 8).Select(_ => SilentDrillChannel()).ToList());
        Set("precachedSounds", new List<PrecachedSound> { new("Enemy Helmet Hit", "fixture") });
        Set("precachedSoundsByName", new Dictionary<string, int> { ["Enemy Helmet Hit"] = 0 });
        var shot = selector == 14 && !charged ? X2ContinuousContactTests.AttachedMine(2)
            : X2ContinuousContactTests.Launch(selector, charged);
        shot.ReflectionSoundGame = OriginalGame.X2;
        shot.Reflect();
        Assert.Equal((4, false), X2ContinuousContactTests.State(shot));
        Assert.Equal(0, shot.Damage);
        if (selector == 14 && !charged)
        {
            var mine = (X2MagnetMineControl)shot.GetType().GetField("control",
                BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(shot)!;
            Assert.Equal(0, mine.Phase);
            Assert.Equal(2, mine.Attachment);
        }
    }
}
