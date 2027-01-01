using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void DiskBoyAndShieldApplyNativeFacingToTheirOffsetHitboxesOnce(bool right)
    {
        Prepare(typeof(DiskBoy08));
        var player = Target();
        player.Origin = (right ? 150 : 40, 100);
        var body = (DiskBoy08) Spawn(typeof(DiskBoy08));
        CompleteDiskSpawns();
        var shield = Assert.Single(engine.Entities.OfType<DiskBoyShield>());
        Assert.Equal(body.Origin.X + (right ? 1 : -1), body.Hitbox.Center.X);
        Assert.Equal(shield.Origin.X + (right ? 15 : -15), shield.Hitbox.Center.X);
    }
    [Fact]
    public void CrystalHunterBreaksTheShieldWithoutCapturingItOrDamagingTheOwner()
    {
        Prepare(typeof(DiskBoy08));
        Target().Origin = (-200, 100);
        var body = (DiskBoy08) Spawn(typeof(DiskBoy08));
        CompleteDiskSpawns();
        TickDisk();
        TickDisk();
        var shield = Assert.Single(engine.Entities.OfType<DiskBoyShield>());
        var shot = new X2CrystalHunterWeapon { Alive = true, Damage = 1 };
        Assert.Equal((byte)1, DiskBoy08.NativeDamage(shot, 0x06F5D1));
        shot.Hit(shield);
        TickDisk();
        Assert.Equal((byte)0, body.OriginalState.ShieldCondition);
        Assert.False(shield.IsCrystallized);
        Assert.Equal(16, body.Health.Floor());
        Assert.Equal(0, shield.ContactDamage.Floor());
    }

    [Fact]
    public void DiskBoyShieldReflectsNormalShotsThenBreaksAndReattachesWithoutAnExplosion()
    {
        Prepare(typeof(DiskBoy08));
        var player = Target();
        player.Origin = (-200, 100);
        var body = (DiskBoy08) Spawn(typeof(DiskBoy08));
        CompleteDiskSpawns();
        TickDisk();
        TickDisk();
        var shield = Assert.Single(engine.Entities.OfType<DiskBoyShield>());
        var sounds = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += sounds.Add;
        var shot = DiskDamageProbe(0);
        shot.Hit(shield);
        Assert.Equal(1, shot.Reflections);
        Assert.Equal(1, (int) shield.Health);
        string originalPalette = shield.PaletteName;
        shot = DiskDamageProbe(3);
        shot.Hit(shield);
        Assert.Equal(originalPalette, shield.PaletteName);
        Assert.Equal(1, shot.Hits);
        Assert.Equal((FixedSingle) 8, shot.LastDamage);
        TickDisk();
        Assert.Equal((byte) 0, body.OriginalState.ShieldCondition);
        Assert.Single(sounds, s => s.Command == 0x3E && s.Source == typeof(DiskBoyShield).FullName);
        var shieldFrames = new HashSet<int>();
        for (int i = 0; i < 200 && (body.OriginalState.ShieldCondition != 1 || shield.Motion.State != 0); i++)
        {
            TickDisk();
            int frame = shield.CurrentAnimation.CurrentFrame;
            shieldFrames.Add(frame);
            Assert.Equal(shield.Motion.Animation.Frame, frame);
            Assert.InRange(frame, 16, 21);
            Assert.InRange(shield.CurrentAnimation.CurrentFrameBoundingBox.Width.Floor(), 1, 32);
            Assert.InRange(shield.CurrentAnimation.CurrentFrameBoundingBox.Height.Floor(), 1, 32);
        }
        Assert.Contains(16, shieldFrames);
        Assert.Contains(21, shieldFrames);
        Assert.Equal((byte) 1, body.OriginalState.ShieldCondition);
        Assert.Equal((byte) 0, shield.Motion.State);
        Assert.Equal(1, (int) shield.Health);
        Assert.False(shield.MarkedToRemove);
        Assert.Empty(engine.Entities.OfType<X2EnemyExplosion>());
    }
    [Fact]
    public void DiskBoyDeathAllocatesNineOwnFragmentsWithNativeFlipThenVelocityRngOrder()
    {
        Prepare(typeof(DiskBoy08));
        Target();
        var body = (DiskBoy08) Spawn(typeof(DiskBoy08));
        CompleteDiskSpawns();
        body.SmallHealthDropOdd = body.SmallAmmoDropOdd = body.BigHealthDropOdd = body.BigAmmoDropOdd = body.LifeUpDropOdd = 0;
        body.NothingDropOdd = 100;
        var expected = new RNG(engine.RNG.Value);
        for (int i = 0; i < 9; i++)
            expected.NextValue();
        body.Break();
        Assert.Equal(expected.Value, engine.RNG.Value);
        for (int i = 0; i < 18; i++)
            expected.NextValue();
        CompleteDiskSpawns();
        Assert.Equal(expected.Value, engine.RNG.Value);
        var parts = engine.Entities.OfType<DiskBoyFragment>().ToArray();
        Assert.Equal(9, parts.Length);
        Assert.Equal(new[] { 25, 26, 26, 27, 27, 28, 28, 29, 29 }, parts.Select(p => p.CurrentAnimation.CurrentFrame).Order());
        Assert.All(parts, p => Assert.Equal(DiskBoy08.Data.Key, p.SpriteSheetName));
        Assert.Single(engine.Entities.OfType<X2EnemyExplosion>());
        Assert.True(body.MarkedToRemove);
        Assert.All(engine.Entities.OfType<DiskBoyShield>(), s => Assert.True(s.MarkedToRemove));
    }
    private void CompleteDiskSpawns()
    {
        foreach (var entity in engine.Entities.Where(e => e.Spawning && !e.MarkedToRemove).ToArray())
        {
            if (entity is Sprite sprite)
                sprite.CreateResources();
            entity.NotifySpawn();
            entity.PostSpawn();
        }
    }
    private void TickDisk()
    {
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, engine.FrameCounter + 1);
        var actors = engine.Entities.Where(e => e.Alive && !e.Spawning && !e.MarkedToRemove && e != engine.Player && e != engine.Camera)
            .OrderBy(e => e.ControllerPriority).ToArray();
        foreach (var actor in actors)
        {
            actor.PreThink();
            actor.DoFrame();
            actor.PostThink();
        }
        CompleteDiskSpawns();
    }
    private DiskProbe DiskDamageProbe(byte index)
    {
        var actions = Get<Dictionary<string, PrecacheAction>>("precacheActions");
        actions[typeof(DiskProbe).AssemblyQualifiedName!] = new PrecacheAction(typeof(DiskProbe)) { Called = true };
        var result = engine.Entities.Create<DiskProbe>().Target;
        result.Alive = true;
        result.Damage = 1;
        result.IndexValue = index;
        return result;
    }
    private sealed class DiskProbe : Weapon, INativeWeaponAttack
    {
        public byte IndexValue; public int Reflections, Hits; public FixedSingle LastDamage;
        public OriginalGame WeaponGame => OriginalGame.X2; public byte NativeWeaponIndex => IndexValue;
        public override void Reflect()
        {
            Reflections++;
            Damage = 0;
        }
        protected override Box GetHitbox()
        {
            return new(-4, -4, 8, 8);
        }

        protected override void OnHit(Enemy enemy, FixedSingle damage)
        {
            Hits++;
            LastDamage = damage;
        }
    }
}
