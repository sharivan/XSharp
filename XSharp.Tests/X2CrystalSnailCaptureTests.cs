using System.Reflection;
using XSharp.Bosses.X2;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Math.Fixed;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using Xunit;
using Probe = XSharp.Tests.LadderGapPhysicsTests.Probe;
using Phase = XSharp.Bosses.X2.CrystalSnailProjectile.Phase;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private (Probe Player, CrystalSnailShot[] Shots) PrepareSnailVolley(bool left, bool wall = false)
    {
        PrepareEventSpawning();
        engine.PlayerProfile = PlayerProfile.X2;
        engine.UpdatePlayerPhysicsBeforeActors = engine.UseOriginalObjectSlots = true;
        if (wall) X2EncounterTerrain("06", new Box(5376, 512, 256, 256));
        var player = PrepareX2Captive();
        player.Visible = true;
        player.Walk(left ? Direction.LEFT : Direction.RIGHT);
        PrepareFacingSprite<BossHealthHUD>("HP", "Boss", 1);
        PrepareFacingSprite<CrystalSnailShot>(CrystalSnailAtlas.Sheet, "Shot", 20);
        var sheet = Get<List<SpriteSheet>>("spriteSheets").Last();
        sheet.AddFrameSquence("Body").AddFrame(new Box(0, 0, 32, 34), Consts.HITBOX);
        Get<Dictionary<string, int>>("precachedPalettesByName")[CrystalSnailAtlas.Sheet] = 0;
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[typeof(CrystalSnail).AssemblyQualifiedName!] =
            new PrecacheAction(typeof(CrystalSnail)) { Called = true };
        var boss = engine.Entities.Create<CrystalSnail>().Target;
        boss.Alive = true;
        var post = typeof(CrystalSnailShot).GetMethod("Handle", BindingFlags.NonPublic | BindingFlags.Static)!
            .CreateDelegate<Action<CrystalSnail, CrystalSnailControl.Output>>();
        if (wall)
            post(boss, new() { Shots = new((ushort)(left ? 5448 : 5560), 640, left, 3, 2, 1) });
        else
            post(boss, new() { Shots = new((ushort)(left ? 95 : 105), 186, left, 3, 2, 1) });
        engine.CompleteGameplaySpawns();
        var shots = engine.Entities.OfType<CrystalSnailShot>().ToArray();
        Assert.Equal(3, shots.Length);
        return (player, shots);
    }

    private static void AdvanceSnailVolley(CrystalSnailShot[] shots)
    {
        foreach (var shot in shots)
        {
            if (!shot.Alive || shot.MarkedToRemove) continue;
            shot.PreThink();
            shot.DoFrame();
            shot.PostThink();
        }
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void X2CrystalSnailKeepsXVisibleInsideTheCrystalAndLeavesSiblingShotsInFlight(bool left)
    {
        var (player, shots) = PrepareSnailVolley(left);
        AdvanceSnailVolley(shots);
        Assert.All(shots, shot => Assert.Equal(Phase.Flight, shot.Projectile!.State));
        Assert.False(player.IsCaptured);
        AdvanceSnailVolley(shots);
        var crystal = Assert.Single(shots, shot => shot.Projectile!.Holding);
        Assert.Same(shots[0], crystal);
        Assert.Same(crystal, player.CaptureOwner);
        Assert.Equal("Walking", player.CurrentAnimationName);
        var direction = left ? Direction.LEFT : Direction.RIGHT;
        for (int turn = 1; turn <= 18; turn++)
        {
            player.Tick(Keys.NONE, true);
            AdvanceSnailVolley(shots);
            Assert.True(player.Visible && crystal.Visible, $"Captured player or trap absent on turn {turn}");
            Assert.Equal(direction, player.Direction);
            Assert.Equal(direction, crystal.Direction);
            Assert.All(shots.Skip(1), other => Assert.Equal(Phase.Flight, other.Projectile!.State));
            if (turn >= 10)
            {
                Assert.Equal("TakingDamage", player.CurrentAnimationName);
                Assert.Equal(4, player.CurrentAnimation.CurrentFrame);
                Assert.False(player.TakingDamage);
            }
        }
        crystal.Kill();
        Assert.False(player.IsCaptured);
        Assert.True(player.Visible && player.Falling);
        Assert.Null(player.X2CapturePresentation);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X2CrystalSnailDisplaysThePublishedAngleThroughAllFiveLandings(bool rematch)
    {
        PrepareEventSpawning();
        PrepareFacingSprite<BossHealthHUD>("HP", "Boss", 1);
        PrepareFacingSprite<CrystalSnail>(CrystalSnailAtlas.Sheet, "Body", 52);
        Get<Dictionary<string, int>>("precachedPalettesByName")[CrystalSnailAtlas.Sheet] = 0;
        var actor = engine.Entities.Create<CrystalSnail>().Target;
        actor.Spawn();
        engine.CompleteGameplaySpawns();
        var sync = typeof(CrystalSnail).GetMethod("SyncBody", BindingFlags.NonPublic | BindingFlags.Instance)!
            .CreateDelegate<Action>(actor);
        var body = actor.Control;
        var room = new CrystalSnailControl.Input(104, 100, 0, Rematch: rematch, Grounded: true);
        int displayed = 0;
        for (int turn = 0; turn < 650 && body.State != CrystalSnailControl.Phase.Bounce; turn++)
        {
            var before = body.Angle;
            body.Advance(room, () => throw new InvalidOperationException());
            if (!body.ShellAnimation) continue;
            // $07:BE4C publishes the assembled page. The rate subtraction
            // at $BE58 is for the next batch, including the alignment batch.
            if (body.Angle != before)
                displayed = body.State == CrystalSnailControl.Phase.Bounce ? 0 : before;
            sync();
            Assert.Equal(CrystalSnailAnimation.Rotation(displayed), actor.CurrentAnimation.Rotation);
            Assert.Equal(50, actor.CurrentAnimation.CurrentFrame);
            Assert.Equal(Vector.NULL_VECTOR, actor.CurrentAnimation.Offset);
        }
        Assert.Equal(CrystalSnailControl.Phase.Bounce, body.State);
        Assert.Equal(504, body.Angle);
        for (int left = 4; left >= 0; left--)
        {
            Assert.Equal(0x73, body.Advance(room, () => throw new InvalidOperationException()).Cue);
            sync();
            Assert.Equal(left, body.BouncesLeft);
            Assert.Equal(CrystalSnailAnimation.Rotation(0), actor.CurrentAnimation.Rotation);
            Assert.Equal(50, actor.CurrentAnimation.CurrentFrame);
        }
    }

    [Fact]
    public void X2CrystalSnailHasBothShellPagesForTheRotationProgram()
    {
        using var stream = typeof(CrystalSnail).Assembly.GetManifestResourceStream("Objects/X2/CrystalSnailShell.bin");
        Assert.NotNull(stream);
        Assert.Equal(2 * 0x480, stream.Length);
        var pages = new byte[stream.Length];
        stream.ReadExactly(pages);
        for (int page = 0; page < 2; page++)
        {
            var points = Enumerable.Range(0, 48 * 48)
                .Where(i => (pages[page * 0x480 + (i >> 1)] >> (4 * (i & 1)) & 15) != 0).ToArray();
            Assert.Equal(page == 0 ? 950 : 1088, points.Length);
            Assert.Equal((1, 38), (points.Min(i => i % 48), points.Max(i => i % 48)));
            Assert.Equal((7, page == 0 ? 38 : 47), (points.First() / 48, points.Last() / 48));
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X2CrystalSnailTrailMovesOnTheSecondVisitAndReusesBothFractions(bool right)
    {
        PrepareEventSpawning();
        engine.UseOriginalObjectSlots = true;
        PrepareFacingSprite<BossHealthHUD>("HP", "Boss", 1);
        PrepareFacingSprite<CrystalSnailShot>(CrystalSnailAtlas.Sheet, "Body", 52);
        Get<List<SpriteSheet>>("spriteSheets").Last().AddFrameSquence("Shot")
            .AddFrame(new Box(0, 0, 32, 34), Consts.HITBOX);
        Get<Dictionary<string, int>>("precachedPalettesByName")[CrystalSnailAtlas.Sheet] = 0;
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[typeof(CrystalSnail).AssemblyQualifiedName!] =
            new PrecacheAction(typeof(CrystalSnail)) { Called = true };
        var boss = engine.Entities.Create<CrystalSnail>().Target;
        boss.Alive = true;
        boss.Control.ApplyTerrain(new(5584 << 8, 681 << 8, 0, 0));
        typeof(CrystalSnailControl).GetProperty(nameof(CrystalSnailControl.Angle))!.SetValue(boss.Control, 184);
        typeof(CrystalSnailControl).GetProperty(nameof(CrystalSnailControl.SpinRate))!.SetValue(boss.Control, 24);
        typeof(CrystalSnailControl).GetProperty(nameof(CrystalSnailControl.Right))!.SetValue(boss.Control, right);
        var post = typeof(CrystalSnailShot).GetMethod("Handle", BindingFlags.NonPublic | BindingFlags.Static)!
            .CreateDelegate<Action<CrystalSnail, CrystalSnailControl.Output>>();
        int speed = right ? -284 : 284;
        for (int pass = 0; pass < 2; pass++)
        {
            post(boss, new() { Requests = CrystalSnailControl.Request.ShellTrail });
            engine.CompleteGameplaySpawns();
            var trail = Assert.Single(engine.Entities.OfType<CrystalSnailShot>(), e => e.Alive && !e.MarkedToRemove);
            int x = (5584 << 8) + (pass * speed * 8 & 255);
            int y = (681 << 8) + pass * 184;
            for (int turn = 1; turn <= 10; turn++)
            {
                if (turn > 1) AdvanceSnailVolley([trail]);
                if (turn == 10)
                {
                    Assert.True(!trail.Alive || trail.MarkedToRemove);
                    break;
                }
                Assert.Equal(turn != 1, trail.Visible);
                Assert.Equal((speed, -425), ((trail.Velocity.X * 256).Floor(), (trail.Velocity.Y * 256).Floor()));
                if (turn == 1) continue;
                x += speed;
                y -= 425;
                Assert.Equal((x, y), (trail.Origin.X.RawValue >> 8, trail.Origin.Y.RawValue >> 8));
                Assert.Equal(CrystalSnailAnimation.Pose(false, 19, turn - 1), trail.CurrentAnimation.CurrentFrame);
            }
            if (trail.MarkedToRemove) FinishRemoval(trail);
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X2CrystalSnailDetachedShellInheritsOnlyVacatedSlotFractions(bool recycled)
    {
        PrepareEventSpawning();
        engine.UseOriginalObjectSlots = true;
        PrepareFacingSprite<BossHealthHUD>("HP", "Boss", 1);
        PrepareFacingSprite<CrystalSnailShell>(CrystalSnailAtlas.Sheet, "Body", 52);
        Get<Dictionary<string, int>>("precachedPalettesByName")[CrystalSnailAtlas.Sheet] = 0;
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[typeof(CrystalSnail).AssemblyQualifiedName!] =
            new PrecacheAction(typeof(CrystalSnail)) { Called = true };
        var boss = engine.Entities.Create<CrystalSnail>().Target;
        boss.Alive = true;
        boss.Control.ApplyTerrain(new((5552 << 8) + 31, (681 << 8) + 76, 0, 0));
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1318, 64, 8).Pool;
        if (recycled)
        {
            Assert.True(pool.TryAllocate(boss.Index, out var slot));
            Assert.Equal(0x1318, slot.Address);
            pool.Release(boss.Index, new Vector(FixedSingle.FromSubpixels(81), FixedSingle.FromSubpixels(192)));
        }
        var detach = typeof(CrystalSnailShell).GetMethod("SpawnFor", BindingFlags.NonPublic | BindingFlags.Static)!
            .CreateDelegate<Func<CrystalSnail, EntityReference<CrystalSnailShell>>>();
        var actor = detach(boss).Target;
        engine.CompleteGameplaySpawns();
        var control = (CrystalSnailShellControl)typeof(CrystalSnailShell)
            .GetField("control", BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(actor)!;
        int fx = recycled ? 81 : 0, fy = recycled ? 192 : 0;
        Assert.Equal((5552 << 8) + fx, control.Position.X);
        Assert.Equal((681 << 8) + fy, control.Position.Y);
        Assert.Equal((control.Position.X, control.Position.Y),
            (actor.Origin.X.RawValue >> 8, actor.Origin.Y.RawValue >> 8));

        static CollisionData Arena(int x, int y) => x < 5392 || x >= 5616 || y < 528 || y >= 704
            ? (CollisionData)0x3B : CollisionData.NONE;
        for (int turn = 0; turn <= 13; turn++)
        {
            control.Advance(Arena);
            if (turn < 13) Assert.Equal((681 << 8) + fy, control.Position.Y);
            if (turn == 12) Assert.True(control.Shake);
        }
        Assert.Equal(recycled ? 678 << 8 : (677 << 8) + 64, control.Position.Y);
        Assert.Equal(960, control.Position.Upward);
        for (int turn = 14; turn <= 44; turn++) control.Advance(Arena);
        Assert.Equal((685 << 8) + fy, control.Position.Y);
        Assert.False(control.Status.Landed);
        control.Advance(Arena);
        Assert.Equal((686 << 8) + ((fy + 64) & 255), control.Position.Y);
        Assert.True(control.Status.Landed);
        Assert.Equal(-1088, control.Position.Upward);
        control.Advance(Arena);
        Assert.Equal((684 << 8) + ((fy + 64) & 255), control.Position.Y);
        Assert.False(control.Status.Landed);
        Assert.Equal(512, control.Position.Upward);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X2CrystalSnailKeepsThePublishedPlumeForOneCompleteBatch(bool right)
    {
        PrepareEventSpawning();
        PrepareFacingSprite<BossHealthHUD>("HP", "Boss", 1);
        PrepareFacingSprite<CrystalSnail>(CrystalSnailAtlas.Sheet, "Body", 52);
        Get<Dictionary<string, int>>("precachedPalettesByName")[CrystalSnailAtlas.Sheet] = 0;
        var actor = engine.Entities.Create<CrystalSnail>().Target;
        actor.Spawn();
        engine.CompleteGameplaySpawns();
        var sync = typeof(CrystalSnail).GetMethod("SyncBody", BindingFlags.NonPublic | BindingFlags.Instance)!
            .CreateDelegate<Action>(actor);
        var body = actor.Control;
        var room = new CrystalSnailControl.Input((ushort)(right ? 300 : 100), 100, 0, Grounded: true);
        for (int tick = 0; tick < 1000 && body.State != CrystalSnailControl.Phase.Idle; tick++)
            body.Advance(room, () => throw new InvalidOperationException());
        Assert.Equal(CrystalSnailControl.Phase.Idle, body.State);
        var input = room with { ForceRush = true, Grounded = false };
        for (int tick = 0; tick < 100 && body.State != CrystalSnailControl.Phase.Dive; tick++)
            body.Advance(input, () => 0);
        Assert.Equal(CrystalSnailControl.Phase.Dive, body.State);
        // Start a fresh three-band batch, matching the source probe.
        typeof(CrystalSnailControl).GetField("spinPart", BindingFlags.NonPublic | BindingFlags.Instance)!
            .SetValue(body, 0);
        for (int tick = 0; tick < 7; tick++)
        {
            body.Advance(input, () => 0);
            sync();
            Assert.Equal(right, body.Right);
            Assert.Equal(tick is >= 3 and <= 5 ? 51 : 50, actor.CurrentAnimation.CurrentFrame);
            Assert.Equal(tick < 3 ? 0 : tick < 6 ? 511 : 508, body.Angle);
            var angle = CrystalSnailAnimation.Rotation(tick < 6 ? 0 : 511);
            Assert.Equal(right ? -angle : angle, actor.CurrentAnimation.Rotation);
        }
    }

    [Theory]
    [InlineData(false, 13)]
    [InlineData(false, 14)]
    [InlineData(false, 15)]
    [InlineData(false, 16)]
    [InlineData(true, 13)]
    [InlineData(true, 14)]
    [InlineData(true, 15)]
    [InlineData(true, 16)]
    public void X2CrystalSnailChecksCaptureBeforeClippingEitherWall(bool right, int gap)
    {
        using var graphics = new StageGraphics(engine);
        var (player, shots) = PrepareSnailVolley(right, wall: true);
        var westOrEast = shots[0];
        var shot = westOrEast.Projectile!;
        for (int turn = 0; turn < 32; turn++)
            AdvanceSnailVolley([westOrEast]);
        Assert.Equal(Phase.Flight, shot.State);
        Assert.Equal(right ? 5603 : 5405, shot.X >> 8);
        // The shot travels five more pixels before the side probes clip
        // two on the left or three on the right. At gaps 15 and 16 only
        // the corrected box intersects, too late to start the trap.
        player.Origin = (right ? 5608 - gap : 5400 + gap, 641);
        AdvanceSnailVolley([westOrEast]);
        Assert.Equal(right ? 5605 : 5402, shot.X >> 8);
        Assert.Equal(gap <= 14, player.IsCaptured);
        Assert.Equal(gap <= 14 ? Phase.Capture : Phase.Flight, shot.State);
        Assert.Equal(gap <= 14, player.CaptureOwner == westOrEast);
    }
}
