using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Games;
using XSharp.Engine.Levels;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using Xunit;
using Octopus = XSharp.Bosses.X1.Octopus;
using OctopusEffects = XSharp.Bosses.X1.LaunchOctopusControl.Effects;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    public sealed class CaptureSource : Entity
    {
        internal void Prepare()
        {
            Alive = true;
        }

        protected override Box GetHitbox()
        {
            return Box.EMPTY_BOX;
        }
    }
    private CaptureSource Captor()
    {
        var owner = engine.Entities.Create<CaptureSource>().Target;
        owner.Prepare();
        return owner;
    }
    private Probe CapturePlayer()
    {
        var player = engine.Entities.Create<Probe>(new
        {
            Origin = new Vector(128, 64)
        }).Target;
        player.Prepare(PlayerPhysicsProfile.Legacy);
        player.EnableDamage();
        player.Origin = (128, 64);
        player.Visible = true;
        return player;
    }

    [Theory]
    [InlineData(32, 481, 15)]
    [InlineData(1, 32, 0)]
    public void OctopusWritesOnlyWholePixelsThroughTheLastHold(int hp, int visits, int drains)
    {
        var owner = Captor();
        var player = CapturePlayer();
        var boss = X1LaunchOctopusControlTests.Descend();
        var fractions = Octopus.Offset(17, 233);
        player.Origin += fractions;
        var original = player.Origin;
        Assert.True(boss.Advance(new(300, 400, PlayerHealth: (byte)hp, CanCapture: true)).HasFlag(OctopusEffects.Capture));
        Assert.True(player.TryCapture(owner));
        Assert.Equal(original, player.Origin);
        var expected = new Vector(boss.X, boss.Y + 32) + fractions;
        Assert.Equal(Octopus.Offset(32785, 37097), Octopus.HeldPosition(original, 128, 112));
        int paid = 0;
        for (int visit = 1; visit <= visits; visit++)
        {
            var target = Octopus.HeldPosition(player.Origin, boss.X, boss.Y);
            Assert.True(player.SetCapturedPose(owner, target, false, false));
            Assert.Equal(expected, player.Origin);
            var effects = boss.Advance(new(300, PlayerHealth: (byte)hp));
            Assert.Equal(visit == visits && hp == 1, effects.HasFlag(OctopusEffects.FinishingHit));
            Assert.Equal(visit == visits && hp > 1, effects.HasFlag(OctopusEffects.Release));
            if (effects.HasFlag(OctopusEffects.DrainOne))
            {
                hp--;
                paid++;
            }
        }
        Assert.Equal(drains, paid);
        Assert.True(player.ReleaseCaptureIntoFall(owner));
        Assert.Equal(expected, player.Origin);
    }

    [Fact]
    public void CaptureKeepsPhysicalInputButSuppressesPlayerMotionAndOtherCollisionControllers()
    {
        var owner = Captor();
        var player = CapturePlayer();
        player.Velocity = (2, -3);
        Assert.True(player.TryCapture(owner));
        for (int i = 0; i < 10; i++)
            player.Tick(Keys.RIGHT | Keys.JUMP | Keys.DASH);
        Assert.Equal(new Vector(128, 64), player.Origin);
        Assert.Equal(Vector.NULL_VECTOR, player.Velocity);
        Assert.Equal(Keys.RIGHT | Keys.JUMP | Keys.DASH, player.Keys);
        Assert.True(player.IsCaptured);
        Assert.Same(owner, player.CaptureOwner);
        Assert.True(player.Static);
        Assert.False(player.InputLocked);
        Assert.False(player.CheckCollisionWithWorld);
        Assert.False(player.CheckCollisionWithSolidSprites);
        Assert.False(player.CheckTouchingEntities);
        Assert.True(player.SetCapturedPose(owner, (160, 96), hidden: true, allowWeapons: false));
        Assert.Equal(new Vector(160, 96), player.Origin);
        Assert.False(player.Visible);
    }

    [Fact]
    public void OnlyTheCurrentCaptorCanRepositionOrReleaseAndReleaseRestoresPriorFlagsAndVelocity()
    {
        var owner = Captor();
        var intruder = Captor();
        var player = CapturePlayer();
        player.Velocity = (2, -3);
        bool world = player.CheckCollisionWithWorld, solids = player.CheckCollisionWithSolidSprites, touching = player.CheckTouchingEntities;
        Assert.False(player.TryCapture(player));
        Assert.True(player.TryCapture(owner));
        Assert.False(player.TryCapture(intruder));
        Assert.False(player.SetCapturedPose(intruder, (999, 999), true, true));
        Assert.False(player.ReleaseCapture(intruder));
        player.SetCapturedPose(owner, (160, 96), true, true);
        Assert.True(player.ReleaseCapture(owner));
        Assert.False(player.IsCaptured);
        Assert.Null(player.CaptureOwner);
        Assert.Equal(new Vector(160, 96), player.Origin);
        Assert.Equal(new Vector(2, -3), player.Velocity);
        Assert.True(player.Visible);
        Assert.False(player.Static);
        Assert.True(player.Animating);
        Assert.Equal(world, player.CheckCollisionWithWorld);
        Assert.Equal(solids, player.CheckCollisionWithSolidSprites);
        Assert.Equal(touching, player.CheckTouchingEntities);
    }

    [Fact]
    public void OwnerRemovalAndDebugNoClipCannotLeaveThePlayerHeldOrHidden()
    {
        var owner = Captor();
        var player = CapturePlayer();
        Assert.True(player.TryCapture(owner));
        player.SetCapturedPose(owner, player.Origin, true, false);
        owner.Kill();
        player.Tick(Keys.NONE);
        Assert.False(player.IsCaptured);
        Assert.True(player.Visible);
        Assert.False(player.Static);
        var second = Captor();
        Assert.True(player.TryCapture(second));
        player.SetCapturedPose(second, player.Origin, true, false);
        player.NoClip = true;
        player.Tick(Keys.NONE);
        Assert.False(player.IsCaptured);
        Assert.True(player.Visible);
        Assert.False(player.Static);
        Assert.True(player.NoClip);
    }

    [Fact]
    public void ANewSpawnAndDeathReleaseCapturedOwnership()
    {
        var owner = Captor();
        var player = CapturePlayer();
        Assert.True(player.TryCapture(owner));
        player.SetCapturedPose(owner, player.Origin, true, false);
        player.BeginTeleport(0);
        Assert.False(player.IsCaptured);
        Assert.True(player.Visible);
        Assert.False(player.Static);
        player = CapturePlayer();
        Assert.True(player.TryCapture(owner));
        player.SetCapturedPose(owner, player.Origin, true, false);
        player.Die();
        Assert.False(player.IsCaptured);
        Assert.True(player.Dying);
        Assert.False(player.Static);
    }

    [Fact]
    public void CaptureOwnershipDoesNotConsumeRandomnessOrAllocateGameplayEntities()
    {
        var random = new XSharp.Engine.RNG(1);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.RNG))!.SetValue(engine, random);
        var owner = Captor();
        var player = CapturePlayer();
        int count = engine.Entities.Count;
        var seed = random.Value;
        Assert.True(player.TryCapture(owner));
        player.SetCapturedPose(owner, (160, 96), true, true);
        player.ReleaseCapture(owner);
        Assert.Equal(seed, random.Value);
        Assert.Equal(count, engine.Entities.Count);
    }

    [Fact]
    public void CaptorMayEnableTheExistingSpecialWeaponControllerWithoutUnlockingMovement()
    {
        var level = LevelDefinition.FromFile(Path.GetFullPath("unused-capture-fixture.xlevel"));
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine, new LevelTestGameManager(level));
        int shots = 0;
        engine.RegisterSpecialWeapon(new SpecialWeaponDefinition("capture-test", "Capture test", 4, 1), _ => { shots++; return true; });
        Assert.True(engine.TryUnlockWeapon("capture-test"));
        Assert.True(engine.TrySelectWeapon("capture-test"));
        var owner = Captor();
        var player = CapturePlayer();
        Assert.True(player.TryCapture(owner));
        player.Tick(Keys.SHOT);
        Assert.Equal(0, shots);
        player.Tick(Keys.NONE);
        player.SetCapturedPose(owner, (160, 96), true, true);
        player.Tick(Keys.SHOT | Keys.RIGHT | Keys.JUMP);
        Assert.Equal(1, shots);
        Assert.Equal(3, engine.GetWeaponEnergy("capture-test"));
        Assert.Equal(new Vector(160, 96), player.Origin);
        Assert.True(player.IsCaptured);
        Assert.False(player.Visible);
    }
}
