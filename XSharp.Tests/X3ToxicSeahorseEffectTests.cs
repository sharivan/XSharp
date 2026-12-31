using XSharp.Bosses.X3;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Tools.Enemies;
using Xunit;
using Acid = XSharp.Bosses.X3.ToxicSeahorseProjectileControl;
using Body = XSharp.Bosses.X3.ToxicSeahorseControl;
using Effect = XSharp.Bosses.X3.ToxicSeahorseEffectControl;
using Kind = XSharp.Bosses.X3.ToxicSeahorseProjectileControl.EffectKind;

namespace XSharp.Tests;

public sealed class X3ToxicSeahorseEffectTests
{
    private static readonly Vector Center = new(6272, 1152);
    private static readonly Vector Camera = new(6144, 1024);
    private static byte NoDraw() => throw new InvalidOperationException("Unexpected effect RNG draw.");

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void SplashAdvancesOnAdmissionAndRetiresOnThePreviousMarker(bool floor)
    {
        var splash = new Effect();
        splash.Initialize(new(Kind.Splash, Center, true, floor), 1, NoDraw);
        Assert.Equal(floor, splash.Flipped);
        Assert.False(splash.FacingRight);
        foreach (int expected in new[] { 7, 7, 8, 8, 8, 9 })
        {
            splash.Advance(Camera, NoDraw);
            Assert.True(splash.Active && splash.Visible);
            Assert.Equal(expected, splash.Image);
            Assert.Equal(Center, splash.Origin);
        }
        splash.Advance(Camera, NoDraw);
        Assert.False(splash.Active);
        Assert.False(splash.Visible);
    }

    [Fact]
    public void SprayConsumesOneDrawAtAllocationAndMovesOnlyAfterInitialization()
    {
        var spray = new Effect();
        int rolls = 0;
        spray.Initialize(new(Kind.Spray, Center, false), 0, () => { rolls++; return 128; });
        Assert.Equal(1, rolls);
        Assert.Equal(new Vector(0, -1.5), spray.Velocity);
        spray.Advance(Camera, NoDraw);
        Assert.Equal(Center, spray.Origin);
        Assert.False(spray.Visible);
        spray = BossSnapshot.Restore(spray);
        for (int i = 1; i <= 24; i++)
        {
            spray.Advance(Camera, NoDraw);
            Assert.True(spray.Active);
            Assert.True(spray.Visible);
            Assert.Equal(i - 1, spray.Image);
            Assert.Equal(Center + (0, -1.5 * i), spray.Origin);
        }
        spray.Advance(Camera, NoDraw);
        Assert.False(spray.Active);
        Assert.False(spray.Visible);
        Assert.Equal(Center + (0, -36), spray.Origin);
    }

    [Theory]
    [InlineData(Kind.Fragments, 0)]
    [InlineData(Kind.FrozenFragments, 1)]
    public void FragmentReadsTwoDrawsOnDispatchAndBlinksBySlot(Kind kind, int slot)
    {
        var part = new Effect();
        part.Initialize(new(kind, Center, true), slot, NoDraw);
        var rolls = new Queue<byte>(new byte[] { 0, 6 });
        part.Advance(Camera, rolls.Dequeue);
        Assert.Empty(rolls);
        Assert.Equal(Center, part.Origin);
        Assert.Equal(new Vector(-2, -2.5), part.Velocity);
        Assert.False(part.Visible);
        part.Advance(Camera, NoDraw);
        Assert.Equal(slot == 0, part.Visible);
        Assert.Equal(new Vector(-2, FixedSingle.FromSubpixels(-592)), part.Velocity);
        var restored = BossSnapshot.Restore(part);
        restored.Advance(Camera, NoDraw);
        Assert.Equal(slot == 1, restored.Visible);
        restored.Advance(Camera + (400, 0), NoDraw);
        Assert.False(restored.Active);
    }

    [Fact]
    public void HostDebitKeepsNonNativeDamageAndAConfirmedColumnStillProducesItsOwnReaction()
    {
        var acid = new Acid(new Body.Shot(Center, false, false, false));
        var room = new Acid.Input(Camera, 6230);
        static Acid.Contact Clear(Vector position, Vector speed, int radius) => new(position);
        acid.Advance(room, Clear);
        var result = acid.Advance(room, Clear, _ => -1, acceptedDamage: () => 6);
        Assert.Equal(10, acid.Health);
        Assert.Equal(0x20, result.HitCue);
        var effects = new List<Acid.Effect>();
        acid.Advance(room, Clear, _ => 0x0D, effect: effects.Add, acceptedDamage: () => 1);
        Assert.Equal(9, acid.Health);
        Assert.Equal(Acid.Phase.Retiring, acid.State);
        Assert.Equal(4, effects.Count);
        Assert.All(effects, item => Assert.Equal(Kind.FrozenFragments, item.Kind));
    }

    private sealed class SourceFactAttribute : FactAttribute
    {
        public SourceFactAttribute()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")))
                Skip = "Set XSHARP_TEST_ROM_X3 for the acid effect routines.";
        }
    }

    [SourceFact]
    public void NativeEffectGroupsAndSpeedTablesMatchTheSupportedRevision()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        Assert.Equal("B226F7EC59283B05C1E276E2F433893F45027CAC", rom.Sha1);
        Assert.Equal(0x02F263, rom.Number(0x80F600, 3));
        Assert.Equal(0x02FD2B, rom.Number(0x80F67D, 3));
        Assert.Equal(0x17, rom.Number(0x06D913));
        Assert.Equal(0x3FA97E, rom.Number(0x3F8000 + 0x17 * 3, 3));
        Assert.Equal(24, Enumerable.Range(0, 6).Sum(i => rom.Number(0x3FA98E + i * 3)));
        Assert.Equal(0x80, rom.Number(0x3FA9A1));
        for (byte i = 0; i < 16; i += 2)
        {
            var fragment = new Effect();
            fragment.Initialize(new(Kind.Fragments, Center, false), 0, NoDraw);
            fragment.Advance(Camera, () => i);
            var vx = unchecked((short)rom.Number(0x06DAE6 + i, 2));
            var vy = unchecked((short)rom.Number(0x06DAF6 + i, 2));
            Assert.Equal(new Vector(FixedSingle.FromSubpixels(vx), FixedSingle.FromSubpixels(-vy)), fragment.Velocity);
        }
    }
}

[Collection("Engine singleton")]
public sealed class X3ToxicSeahorseImpactTests
{
    [Fact]
    public void PairSubmitsTheFloorSplashAndThreeRisingParticlesInTheSmallEffectPass()
    {
        using var stage = new PackagedStage(true, keepFrames: true, nativeCameraBounds: true);
        stage.LoadX3(4, 2, levelTest: true);
        var game = stage.Game;
        for (int i = 0; i < 1000 && !game.Entities.OfType<ToxicSeahorse>().Any(b => b.Alive && b.Control.Mode == 2); i++)
            stage.Tick(game.Camera.Left < 6144 ? Keys.RIGHT : Keys.NONE);
        var boss = Assert.Single(game.Entities.OfType<ToxicSeahorse>(), b => b.Alive && b.Control.Mode == 2);
        Assert.Equal(new Vector(6144, 1024), game.Camera.LeftTop);
        // The first member starts at the captured throw point. It turns at
        // the left wall before reaching the floor eighteen visits later.
        Assert.True(ToxicSeahorseProjectile.Launch(boss, new Body.Shot(new Vector(6174, 1152), false, true, false)));
        var orb = Assert.Single(game.Entities.OfType<ToxicSeahorseProjectile>());
        for (int i = 0; i < 4; i++) stage.Tick();
        Assert.Equal(new Vector(6169.0625, 1152.75), orb.Origin);
        Assert.Equal(new Vector(3.9375, 0.5), orb.Velocity);
        Assert.True(orb.Control.FacingRight);
        for (int i = 0; i < 17; i++) stage.Tick();
        Assert.Equal(new Vector(6227.5, 1199.5), orb.Origin);
        Assert.Empty(game.Entities.OfType<ToxicSeahorseEffect>().Where(e => e.Alive && e.Control.Effect == Kind.Splash));
        stage.Tick();
        Assert.Equal(new Vector(6230.375, 1206.5), orb.Origin);
        Assert.Equal(new Vector(1.3125, -4.5), orb.Velocity);
        Assert.Equal(Acid.Phase.PrepareBounce, orb.Control.State);
        var impact = game.Entities.OfType<ToxicSeahorseEffect>().Where(e => e.Alive && e.Origin.Y >= 1211).ToArray();
        var splash = Assert.Single(impact, e => e.Control.Effect == Kind.Splash);
        var drops = impact.Where(e => e.Control.Effect == Kind.Spray).OrderBy(e => e.Origin.X.Floor()).ToArray();
        Assert.Equal(3, drops.Length);
        Assert.Equal(new Vector(6230, 1211), splash.Origin.RoundToFloor());
        Assert.True(splash.Visible);
        Assert.Equal((byte)5, splash.OriginalObjectPalette);
        Assert.Equal((byte)3, splash.OriginalObjectPriority);
        Assert.Equal(1211, splash.CurrentAnimation.DrawBox.Bottom.Floor());
        Assert.True(splash.CurrentAnimation.Flipped);
        Assert.Equal(7, splash.CurrentAnimation.CurrentFrame);
        for (int i = 0; i < drops.Length; i++)
        {
            var drop = drops[i];
            Assert.False(drop.Visible);
            Assert.Equal(new Vector(6226 + 4 * i, 1215), drop.Origin.RoundToFloor());
            Assert.Equal("X3DefeatEffects", drop.SpriteSheetName);
            Assert.Equal("X3DefeatEffects", drop.PaletteName);
            Assert.Equal("Smoke", drop.CurrentAnimation.Name);
            Assert.Equal((byte)2, drop.OriginalObjectPalette);
            Assert.Equal((byte)2, drop.OriginalObjectPriority);
        }

        var origin = drops.Select(e => e.Origin).ToArray();
        for (int tick = 1; tick <= 24; tick++)
        {
            stage.Tick();
            if (tick < 6)
            {
                Assert.True(splash.Visible);
                Assert.Equal(7 + (tick + 1) / 3, splash.CurrentAnimation.CurrentFrame);
            }
            else Assert.True(!splash.Alive || splash.MarkedToRemove);
            for (int i = 0; i < drops.Length; i++)
            {
                var drop = drops[i];
                Assert.True(drop.Alive && drop.Visible);
                Assert.Equal(tick - 1, drop.CurrentAnimation.CurrentFrame);
                if (tick == 1)
                {
                    Assert.Equal(drop.Origin.Y.Floor() - 4, drop.CurrentAnimation.DrawBox.Top.Floor());
                    Assert.True(drop.CurrentAnimation.DrawBox.Bottom >= 1216);
                }
                Assert.Equal(origin[i] + drop.Control.Velocity * tick, drop.Origin);
            }
        }
        stage.Tick();
        Assert.All(drops, drop => Assert.True(!drop.Alive || drop.MarkedToRemove));
    }
}
