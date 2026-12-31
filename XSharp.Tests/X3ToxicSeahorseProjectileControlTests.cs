using System.Security.Cryptography;
using XSharp.Engine.Parity;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Tools.Enemies;
using Xunit;
using Body = XSharp.Bosses.X3.ToxicSeahorseControl;
using Orb = XSharp.Bosses.X3.ToxicSeahorseProjectileControl;
using State = XSharp.Bosses.X3.ToxicSeahorseProjectileControl.Phase;

namespace XSharp.Tests;

public sealed class X3ToxicSeahorseProjectileControlTests
{
    private static readonly Vector Center = new(6272, 1152);
    private static readonly Orb.Input Room = new((6144, 1024), 6240, FreeProjectiles: 8);
    private static Orb.Contact Clear(Vector point, Vector speed, int radius) => new(point);
    private static Orb.Contact Floor(Vector point, Vector speed, int radius) => new(point, 4);
    private static Orb.Contact Side(Vector point, Vector speed, int radius) => new(point, 2);
    private static Orb.Contact Unexpected(Vector point, Vector speed, int radius) =>
        throw new InvalidOperationException("No terrain probe expected.");

    private sealed class SourceFactAttribute : FactAttribute
    {
        public SourceFactAttribute()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")))
                Skip = "Set XSHARP_TEST_ROM_X3 for the hostile acid projectile routines.";
        }
    }

    [SourceFact]
    public void SlotsScriptsDescriptorsAndProjectileReceiverMatchTheReference()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        Assert.Equal("B226F7EC59283B05C1E276E2F433893F45027CAC", rom.Sha1);
        Assert.Equal(0x39A559, rom.Number(0x80F9E9, 3));
        Assert.Equal(0x1318, rom.Number(0x00DC5C, 2));
        Assert.Equal(0x40, rom.Number(0x00DC71, 2));
        Assert.Equal(0x1518, rom.Number(0x00DC74, 2));
        Assert.Equal(4, rom.Number(0x06B7FD));
        Assert.Equal(9, rom.Number(0x06EF66));
        Assert.Equal(0x3FB8A0, rom.Number(0x3F8000 + Orb.Group * 3, 3));
        string Hash(int address, int count) => Convert.ToHexString(SHA256.HashData(rom.Read(address, count)));
        Assert.Equal("73798EA825CC79A02DE41F72155852E3207A5E9F259B53B428E188228CB4E90A", Hash(0x39A559, 1323));
        Assert.Equal("65EE183CE1778B07F8A70AA0EEBC47F8B96E6E0248E6184926AFFDEB22AEB4A4", Hash(0x06EF50, 36));
        Assert.Equal("E19D9CBD8F7A57A6DACF907BEA1C5CC22158C0DD02F3F7991D5CA73D982B55DE", Hash(0x3FB8A0, 56));
        Assert.Equal("FC1F9F572DBDDE7BF520DDB365DB2D42F08F80C12DAFE50ED94762043DEBAFF7", Hash(0x06E18E, 128));
        Assert.Equal("028BBA20D2D12960360682E7D5EA15A82638F92B3EFAB9024106985726013779", Hash(0x13E9DC, 139));
        for (int column = 0; column < 38; column++)
            Assert.Equal(rom.Number(0x06E55D + column), Orb.DamageFor(column));
    }

    [Theory]
    [InlineData(0x00, true)]
    [InlineData(0x2F, true)]
    [InlineData(0x30, false)]
    [InlineData(0x80, false)]
    public void ReusedFractionCanCarryThePairedOrbPastTheLastLemonPixel(byte fraction, bool intercept)
    {
        // $13:EA21 replaces the integer position. Three horizontal updates
        // add 11 + 208/256 pixels. The next carry changes the $04:CC5C result.
        var slot = new SnesObjectSlot(0x1358, fraction, 0);
        var orb = new Orb(new Body.Shot(slot.ApplyFractions(Center), true, true, true));
        var lemon = X3WeaponHitboxes.At(0xB7FB, true) + (Center - (2, 0));
        orb.Advance(Room, Unexpected);
        orb.Advance(Room, Clear);
        orb.Advance(Room, Clear);
        orb.Advance(Room, Clear, p =>
        {
            int r = p.Radius;
            var box = new Box(-r, -r, 2 * r, 2 * r) + p.Origin;
            return X3BusterControl.Intersects(lemon, box) ? 0 : null;
        });
        Assert.Equal(Center.X + FixedSingle.FromSubpixels(11 * 256 + 208 + fraction), orb.Origin.X);
        Assert.Equal(intercept ? 13 : 16, orb.Health);
    }

    private static Orb Waiting(bool right)
    {
        var orb = new Orb(new Body.Shot(Center, right, false, false));
        Assert.Equal((16, 4, 2, 9, 2), (orb.Health, orb.ContactDamage, orb.Receiver, orb.Radius, orb.SideInset));
        Assert.False(orb.Visible);
        for (int i = 0; i < 12; i++)
        {
            Assert.Equal((State.Charging, 1, i / 3), (orb.State, orb.Script, orb.Image));
            orb.Advance(Room with { OwnerSubstep = 6 }, Unexpected);
        }
        Assert.Equal((State.Charging, 4, 12), (orb.State, orb.Image, orb.Age));
        orb.Advance(Room with { OwnerSubstep = 6 }, Unexpected);
        Assert.Equal((State.Waiting, 2, 4, 1), (orb.State, orb.Script, orb.Image, orb.Age));
        return orb;
    }

    [Theory]
    [InlineData(true, false)]
    [InlineData(false, true)]
    public void SingleWaitsForReleaseThenRicochetsBeforeSplittingAtTheCeiling(bool right, bool stagger)
    {
        var orb = Waiting(right);
        orb.Advance(Room, Unexpected);
        Assert.Equal(State.Waiting, orb.State);
        orb.Advance(stagger ? Room with { OwnerAction = Body.Move.Stagger } : Room with { OwnerSubstep = 6 }, Unexpected);
        int sign = right ? 1 : -1;
        Assert.Equal((State.Launched, Center, new Vector(sign * 2, 0), 5, 1),
            (orb.State, orb.Origin, orb.Velocity, orb.Image, orb.Age));
        var wall = orb.Advance(Room with { FreeProjectiles = 1 }, Side);
        Assert.Equal(Center + (sign * 2, 0), orb.Origin);
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(-496 * sign), FixedSingle.FromSubpixels(-124)), orb.Velocity);
        Assert.Equal(1, wall.Count);
        Assert.Equal(new Orb.Child(orb.Origin, !right, 0), wall.DropletAt(0));
        Assert.Throws<ArgumentOutOfRangeException>(() => wall.DropletAt(1));

        var restored = BossSnapshot.Restore(orb);
        var effects = new List<Orb.Effect>();
        Orb.Result Split(Orb p) => p.Advance(Room, (point, speed, radius) => new(point, 10), effect: effects.Add);
        var ceiling = Split(orb);
        Assert.Equal(State.Retiring, orb.State);
        Assert.Equal(4, ceiling.Count);
        for (int i = 0; i < ceiling.Count; i++)
            Assert.Equal(new Orb.Child(orb.Origin.RoundToFloor(), !right, i + 2), ceiling.DropletAt(i));
        Assert.Equal(new Orb.Effect(Orb.EffectKind.Splash, orb.Origin.RoundToFloor() + (0, -4), !right), Assert.Single(effects));
        Assert.Equal(ceiling, Split(restored));
        orb.Advance(Room, Unexpected);
        Assert.Equal(State.Retired, orb.State);
    }

    [Fact]
    public void FullPoolSuppressesBothSplitRequestsButStillRetiresTheParent()
    {
        var orb = Waiting(true);
        var full = Room with { FreeProjectiles = 0, OwnerSubstep = 6 };
        orb.Advance(full, Unexpected);
        Assert.Equal(0, orb.Advance(full, Side).Count);
        Assert.Equal(State.Launched, orb.State);
        Assert.Equal(0, orb.Advance(full, (p, v, r) => new(p, 8)).Count);
        Assert.Equal(State.Retiring, orb.State);
    }

    [Fact]
    public void DropletsUseSignedTableDragAndCurrentVisibilityEvenOnTheFloor()
    {
        int[] speeds = [-2, -3, -2, -3, 2, 3];
        for (int i = 0; i < speeds.Length; i++)
        foreach (bool right in new[] { false, true })
        {
            var p = new Orb(new Orb.Child(Center, right, i));
            Assert.Equal((2, 2, 3, 4, 1), (p.Health, p.ContactDamage, p.Receiver, p.Radius, p.SideInset));
            int speed = speeds[i] * (right ? -1 : 1);
            p.Advance(Room, Side, _ => throw new InvalidOperationException());
            Assert.Equal(Center + (speed, 0.25), p.Origin);
            Assert.Equal(new Vector(speed - System.Math.Sign(speed) / 16.0, 0.25), p.Velocity);
            int hits = 0;
            p.Advance(Room, Floor, touch: _ => ++hits != 0);
            Assert.Equal((1, State.Retiring), (hits, p.State));
            p.Advance(Room, Unexpected);
            Assert.Equal(State.Retired, p.State);
        }
    }

    private static Orb Pair(bool second, bool right = false)
    {
        var p = new Orb(new Body.Shot(Center, right, true, second));
        Assert.Equal((3, 5, 6), (p.Script, p.Image, p.CyclesLeft));
        p.Advance(Room, Unexpected);
        Assert.Equal((State.Falling, new Vector(right ? 4 : -4, 0), 2, 1), (p.State, p.Velocity, p.Script, p.Age));
        return p;
    }

    [Fact]
    public void FallingPairAdvancesAnimationTwiceAndFirstIndexRetainsItsHorizontalRebound()
    {
        var p = Pair(false);
        p.Advance(Room, Clear);
        Assert.Equal(Center + (-4, 0.25), p.Origin);
        Assert.Equal((new Vector(-3.9375, 0.25), 3), (p.Velocity, p.Age));
        var effects = new List<Orb.Effect>();
        p.Advance(Room, Side, effect: effects.Add);
        Assert.Equal((new Vector(3.9375, 0.5), true, 3), (p.Velocity, p.FacingRight, effects.Count));
        Assert.Equal(p.Origin.RoundToFloor() + (0, 9), effects[0].Origin);
        effects.Clear();
        p.Advance(Room, (point, v, r) => new(point, 5), effect: effects.Add);
        Assert.Equal((State.PrepareBounce, new Vector(1.3125, -4.5), 7), (p.State, p.Velocity, p.Age));
        Assert.Equal(4, effects.Count);
        var bottom = p.Origin.RoundToFloor() + (0, 9);
        Assert.Equal(new[] { bottom, bottom + (4, 0), bottom - (4, 0) },
            effects.Take(3).Select(effect => effect.Origin));
        Assert.Equal(Orb.EffectKind.Splash, effects[3].Kind);
        Assert.Equal(p.Origin.RoundToFloor() + (0, 5), effects[3].Origin);
        var point = p.Origin;
        p.Advance(Room, Unexpected);
        Assert.Equal(point, p.Origin);
        p.Advance(Room, Floor);
        Assert.Equal(State.ResetBounce, p.State);
        p.Advance(Room, Unexpected);
        p.Advance(Room, Unexpected);
        Assert.False(p.FacingRight);
        Assert.Equal(new Vector(1.3125, -4.5), p.Velocity);
        p.Advance(Room, Side);
        Assert.Equal(State.Retiring, p.State);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void AscendingWallSprayInheritsTheAbsoluteUpperProbeAndIsClipped(bool second)
    {
        var orb = Pair(second, true);
        orb.Advance(Room, Floor);
        orb.Advance(Room, Unexpected);
        var effects = new List<Orb.Effect>();
        orb.Advance(Room, Side, effect: effects.Add);
        int y = orb.Origin.Y.Floor();
        Assert.Equal(3, effects.Count);
        foreach (var effect in effects)
        {
            Assert.Equal(y + y - 9, effect.Origin.Y.Floor());
            var spray = new XSharp.Bosses.X3.ToxicSeahorseEffectControl();
            spray.Initialize(effect, 0, () => 0);
            for (int i = 0; i < 25; i++)
            {
                spray.Advance(Room.Camera, () => throw new InvalidOperationException());
                Assert.True(spray.Active);
                Assert.False(spray.Visible);
            }
        }
    }

    [Theory]
    [InlineData(1198, -16)]
    [InlineData(1214, 16)]
    [InlineData(1206, -24)]
    public void PlayerSprayUsesSignedInclusiveVerticalOverlap(int victimCenter, int dy)
    {
        var orb = new Orb(new Body.Shot(new Vector(6181, 1206), false, true, true));
        var room = Room with { Victim = new Box(6160, victimCenter - 14, 12, 28) };
        orb.Advance(room, Unexpected);
        var effects = new List<Orb.Effect>();
        orb.Advance(room, Clear, touch: _ => true, effect: effects.Add);
        Assert.Equal(State.Retiring, orb.State);
        Assert.Equal(3, effects.Count);
        Assert.All(effects, effect => Assert.Equal(1206 + dy, effect.Origin.Y.Floor()));
    }

    [Fact]
    public void SecondOrbAimsAtEqualityReversesOnWallsAndExpiresAfterSixMoreLandings()
    {
        var p = Pair(true);
        p.Advance(Room, Floor);
        for (int i = 0; i < 6; i++)
        {
            var input = Room with { PlayerX = p.Origin.X.Floor() };
            p.Advance(input, Unexpected);
            Assert.Equal(new Vector(1.5, -4.5), p.Velocity);
            p.Advance(input, Side);
            Assert.Equal(new Vector(-1.5, -4.25), p.Velocity);
            p.Advance(input, Floor);
            Assert.Equal(State.ResetBounce, p.State);
            Assert.Equal(6 - i, p.CyclesLeft);
            p.Advance(input, Unexpected);
            Assert.Equal(5 - i, p.CyclesLeft);
        }
        Assert.Equal(State.Retiring, p.State);
    }

    [Theory]
    [InlineData(0, 13, 0)]
    [InlineData(2, 0, 4)]
    [InlineData(4, 0, 4)]
    [InlineData(5, 12, 4)]
    [InlineData(13, 1, 4)]
    [InlineData(22, 1, 4)]
    [InlineData(33, 7, 4)]
    public void WeaponHitPrecedesTouchAndSpecialColumnsCanBreakSurvivingOrbs(int column, int hp, int debris)
    {
        var p = Pair(false);
        int touches = 0;
        var effects = new List<Orb.Effect>();
        var hit = p.Advance(Room, Clear, _ => column, _ => { touches++; return false; }, effects.Add);
        Assert.Equal(hp, p.Health);
        Assert.Equal(debris, effects.Count);
        Assert.Equal(hp > 0 ? 0x20 : 0, hit.HitCue);
        Assert.Equal(debris == 0 ? 1 : 0, touches);
        Assert.All(effects, e => Assert.Equal(column is 13 or 22 or 33 ?
            Orb.EffectKind.FrozenFragments : Orb.EffectKind.Fragments, e.Kind));
    }

    [Fact]
    public void FallingUsesNewVisibilityAndSuccessfulPlayerContactRetiresThePair()
    {
        var p = Pair(true);
        var distant = Room with { Camera = Vector.NULL_VECTOR };
        int tests = 0;
        p.Advance(distant, Clear, _ => { tests++; return null; });
        Assert.False(p.Visible);
        Assert.Equal(0, tests);
        var effects = new List<Orb.Effect>();
        p.Advance(Room, Clear, _ => { tests++; return null; }, _ => true, effects.Add);
        Assert.Equal(1, tests);
        Assert.Equal(State.Retiring, p.State);
        Assert.Equal(3, effects.Count);
    }

    [Fact]
    public void DefeatTestsCleanupSubstepBeforeDispatchAndRetiresOnTheFollowingUpdate()
    {
        var active = Waiting(false);
        var falling = Pair(true);
        var effects = new List<Orb.Effect>();
        foreach (var shot in new[] { active, falling })
        {
            shot.Advance(Room with { OwnerMode = 4 }, Unexpected, effect: effects.Add);
            Assert.Equal(State.Retiring, shot.State);
            shot.Advance(Room, Unexpected, effect: effects.Add);
            Assert.Equal(State.Retired, shot.State);
        }
        Assert.Equal(Orb.EffectKind.Cleanup, Assert.Single(effects).Kind);
    }
}
