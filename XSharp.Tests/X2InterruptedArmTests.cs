using System.Globalization;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Nodes;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Games;
using XSharp.Engine.Players;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private static int[][] ReadX2ArmVisits(string directory, string scenario)
    {
        string path = Path.Combine(NativeLevelAnimationTests.Root, "docs", "parity", directory, "native.csv");
        return File.ReadLines(path).Where(row => row.StartsWith(scenario + ",", StringComparison.Ordinal))
            .Select(row => row.Split(',').Skip(1).Select(value => int.Parse(value, CultureInfo.InvariantCulture)).ToArray()).ToArray();
    }

    private Probe PrepareX2InterruptedArm(bool second, int wall, byte tier = 2, string profile = "x2")
    {
        var player = PrepareEquippedX3Arms(profile);
        player.ApplyConsolePhysics(PlayerPhysicsProfile.MegaManX2);
        engine.EquipArmor(ArmorParts.Legs, null);
        engine.EquipArmor(ArmorParts.Arms, new(OriginalGame.X2));
        if (wall != 0)
            engine.World.ForegroundLayout.AddMap((wall == 1 ? 112 : 144, 192), CollisionData.SOLID);
        player.ClearFloorContact();
        player.Fall();
        player.Origin = (136, 192);
        player.Velocity = Vector.NULL_VECTOR;
        player.Direction = Direction.RIGHT;
        player.RestoreNativeBusterCharge(new(0, 0, 0, 0, 0, second ? (byte)0 : tier, tier));
        var control = new X2ArmFiringControl();
        control.Begin(second, true);
        player.RestoreNativeArmFiring(control.Snapshot);
        return player;
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public void X2InterruptedArmTransfersAnUnspentLevelOneStockToTheNextWallUpdate(bool second, bool kick)
    {
        var player = PrepareX2InterruptedArm(second, 1, 1);
        player.Tick(Keys.NONE, true);
        player.ResolvedWallContact = Direction.LEFT;
        player.Tick(kick ? Keys.JUMP : Keys.LEFT, true);
        Assert.Equal(kick ? PlayerState.WALL_JUMP : PlayerState.WALL_SLIDE, player.State);
        Assert.False(player.NativeArmFiringState.Active);
        Assert.Equal(0, player.NativeBusterChargeState.FirstStored);
        Assert.Equal(second ? 0 : 1, player.NativeBusterChargeState.SecondStored);
        Assert.Empty(engine.Entities.OfType<BusterWeapon>());
        player.Tick(Keys.NONE, true);
        if (second)
        {
            var purple = Assert.Single(engine.Entities.OfType<X2PurpleBuster>(), shot => shot.Variant == 0);
            Assert.Equal(kick ? 54 : 48, purple.PoseIndex);
        }
        else
        {
            var first = Assert.Single(engine.Entities.OfType<X2StoredBuster>());
            Assert.Equal(3, first.WeaponId);
            Assert.Equal(kick ? 54 : 48, first.PoseIndex);
        }
        Assert.Equal(1, player.shots);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X2InterruptedArmRequestIsConsumedOnceAndSaveRestoreRejectsContradictions(bool second)
    {
        var player = PrepareX2InterruptedArm(second, 2);
        player.Tick(Keys.NONE, true);
        player.Tick(Keys.JUMP, true);
        Assert.Equal(1, player.WallJumpAge);
        const BindingFlags flags = BindingFlags.NonPublic | BindingFlags.Instance;
        var capture = typeof(BaseEngine).GetMethod("CapturePlayerBusterRuntime", flags)!;
        var restore = typeof(BaseEngine).GetMethod("RestorePlayerBusterRuntime", flags)!;
        string json = (string)capture.Invoke(engine, null)!;
        using var document = JsonDocument.Parse(json);
        Assert.Equal(second ? 6 : 8, document.RootElement.GetProperty("PendingX2ArmRequest").GetByte());
        Assert.False(document.RootElement.TryGetProperty("PendingX3ArmRequest", out _));
        restore.Invoke(engine, [null]);
        Assert.Null(capture.Invoke(engine, null));
        restore.Invoke(engine, [json]);
        foreach (string key in new[] { "PendingX2ArmRequest", "FirstStored", "PendingX3ArmRequest" })
        {
            var invalid = JsonNode.Parse(json)!;
            invalid[key] = 1;
            Assert.IsType<InvalidDataException>(Assert.Throws<TargetInvocationException>(() =>
                restore.Invoke(engine, [invalid.ToJsonString()])).InnerException);
            Assert.Equal(json, capture.Invoke(engine, null));
        }
        player.shots = engine.PlayerBuster.MaximumShots;
        player.Tick(Keys.JUMP, true);
        player.shots = 0;
        player.Tick(Keys.JUMP, true);
        Assert.Empty(engine.Entities.OfType<BusterWeapon>());
        Assert.DoesNotContain("PendingX2ArmRequest", capture.Invoke(engine, null) as string ?? "");
        restore.Invoke(engine, [json]);
        engine.EquipArmor(ArmorParts.Arms, null);
        Assert.DoesNotContain("PendingX2ArmRequest", capture.Invoke(engine, null) as string ?? "");
        Assert.IsType<InvalidDataException>(Assert.Throws<TargetInvocationException>(() =>
            restore.Invoke(engine, [json])).InnerException);
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public void X2InterruptedArmEmptyOrSpentStockPreservesTheLeftProbeWithoutAnExtraShot(bool second, bool spent)
    {
        var player = PrepareX2InterruptedArm(second, 1);
        player.Tick(Keys.NONE, true);
        if (spent)
            player.RestoreNativeArmFiring(player.NativeArmFiringState with { Emitted = true });
        else
            player.RestoreNativeBusterCharge(default);
        var stock = player.NativeBusterChargeState;
        player.Tick(Keys.JUMP, true);
        Assert.Equal(1, player.WallJumpAge);
        Assert.Equal(0, player.WalkingResumeUpdatesRemaining);
        Assert.Equal(stock.FirstStored, player.NativeBusterChargeState.FirstStored);
        Assert.Equal(stock.SecondStored, player.NativeBusterChargeState.SecondStored);
        player.Tick(Keys.JUMP, true);
        Assert.Equal(Direction.LEFT, player.Direction);
        Assert.Empty(engine.Entities.OfType<BusterWeapon>());
    }

    [Theory]
    [InlineData("x2", true)]
    [InlineData("x3", false)]
    [InlineData("custom", false)]
    public void X2InterruptedArmJumpNeedsAFreshEdgeAndTheX2Profile(string profile, bool held)
    {
        var player = PrepareX2InterruptedArm(false, 1, profile: profile);
        player.Tick(Keys.NONE, true);
        if (held)
            player.PushKeys(Keys.JUMP);
        player.Tick(Keys.JUMP, true);
        Assert.True(player.NativeArmFiringState.Active);
        Assert.Equal(0, player.WallJumpAge);
        Assert.Equal(2, player.NativeBusterChargeState.FirstStored);
        Assert.Empty(engine.Entities.OfType<BusterWeapon>());
    }

    [Theory]
    [InlineData(0, 0, 1)]
    [InlineData(0, 1, 0)]
    [InlineData(0, 1, 1)]
    [InlineData(0, 2, 1)]
    [InlineData(1, 0, 1)]
    [InlineData(1, 1, 0)]
    [InlineData(1, 1, 1)]
    [InlineData(1, 2, 1)]
    public void X2InterruptedArmMatchesAllNineVisitsOfTheNativeWallKick(int stock, int wall, int jump)
    {
        var player = PrepareX2InterruptedArm(stock == 1, wall);
        var rows = ReadX2ArmVisits("native-arm-kick", $"armkick-{stock}-{wall}-{jump}");
        Assert.Equal(9, rows.Length);
        for (int t = 0; t < rows.Length; t++)
        {
            player.Tick(t != 0 && jump != 0 ? Keys.JUMP : Keys.NONE, true);
            var charge = player.NativeBusterChargeState;
            var active = player.NativeArmFiringState;
            var first = engine.Entities.OfType<X2StoredBuster>().SingleOrDefault();
            var purple = engine.Entities.OfType<X2PurpleBuster>().SingleOrDefault(shot => shot.Variant == 0);
            int action = active.Active ? active.Second ? 80 : 78 : player.State == PlayerState.WALL_JUMP ? 16 : 0;
            var row = rows[t];
            Assert.Equal(row[0], t);
            Assert.Equal(row[8], action);
            Assert.Equal(row[1], player.Origin.X.RawValue >> 8);
            Assert.Equal(row[2], player.Origin.Y.RawValue >> 8);
            Assert.Equal(row[3], player.Velocity.X.RawValue >> 8);
            Assert.Equal(row[4], player.Velocity.Y.RawValue >> 8);
            Assert.Equal(row[5], player.Direction == Direction.RIGHT ? 64 : 0);
            Assert.Equal(row[6], charge.FirstStored);
            Assert.Equal(row[7], charge.SecondStored);
            if (active.Active)
            {
                Assert.Equal(row[9], active.Script);
                Assert.Equal(row[10], active.Remaining);
            }
            Assert.Equal(row[11], first?.WeaponId ?? (purple == null ? 0 : 29));
            Assert.Equal(row[12], first?.PoseIndex ?? purple?.PoseIndex ?? 0);
        }
    }

    [Theory]
    [InlineData(-1, -1)]
    [InlineData(-1, 0)]
    [InlineData(-1, 1)]
    [InlineData(1, -1)]
    [InlineData(1, 0)]
    [InlineData(1, 1)]
    public void X2InterruptedArmDirectSecondShotRetainsTheIncomingSpeedAndFacing(int incoming, int steer)
    {
        var player = PrepareX2InterruptedArm(true, 0, 1);
        player.RestoreNativeArmFiring(default);
        player.Direction = incoming < 0 ? Direction.LEFT : Direction.RIGHT;
        var direction = player.Direction;
        var origin = player.Origin;
        player.Velocity = (FixedSingle.FromSubpixels(incoming * 376), FixedSingle.FromSubpixels(64));
        var steering = steer < 0 ? Keys.LEFT : steer > 0 ? Keys.RIGHT : Keys.NONE;
        player.Tick(Keys.SHOT | steering, true);
        Assert.True(player.NativeArmFiringState is { Active: true, Second: true, Air: true });
        Assert.Equal(direction, player.Direction);
        Assert.Equal(origin, player.Origin);
        Assert.Equal(incoming * 376, player.Velocity.X.RawValue >> 8);
        Assert.Equal(64, player.Velocity.Y.RawValue >> 8);
        player.Tick(steering, true);
        Assert.Equal(steer == 0 ? direction : steer < 0 ? Direction.LEFT : Direction.RIGHT, player.Direction);
        Assert.Equal(steer * 376, player.Velocity.X.RawValue >> 8);
        Assert.Equal(128, player.Velocity.Y.RawValue >> 8);
        Assert.Equal(origin + player.Velocity, player.Origin);
    }

    [Theory]
    [InlineData(-1, -1)]
    [InlineData(-1, 0)]
    [InlineData(-1, 1)]
    [InlineData(1, -1)]
    [InlineData(1, 0)]
    [InlineData(1, 1)]
    public void X2InterruptedArmKickKeepsTheNewSpeedWhileItsFacingIsRestored(int incoming, int steer)
    {
        var player = PrepareX2InterruptedArm(true, incoming < 0 ? 1 : 2);
        player.Direction = incoming < 0 ? Direction.LEFT : Direction.RIGHT;
        player.Velocity = (FixedSingle.FromSubpixels(incoming * 376), FixedSingle.FromSubpixels(64));
        var origin = player.Origin;
        player.Tick(Keys.NONE, true);
        Assert.Equal(incoming * 376, player.Velocity.X.RawValue >> 8);
        var steering = steer < 0 ? Keys.LEFT : steer > 0 ? Keys.RIGHT : Keys.NONE;
        var selected = (steer == 0 ? incoming : steer) < 0 ? Direction.LEFT : Direction.RIGHT;
        for (int t = 1; t <= 3; t++)
        {
            player.Tick(Keys.JUMP | steering, true);
            Assert.Equal(PlayerState.WALL_JUMP, player.State);
            Assert.Equal(origin, player.Origin);
            Assert.Equal(steer * 376, player.Velocity.X.RawValue >> 8);
            Assert.Equal(64, player.Velocity.Y.RawValue >> 8);
            Assert.Equal(t == 1 ? selected : Direction.RIGHT, player.Direction);
        }
    }

    [Theory]
    [InlineData(0, 0, 0)]
    [InlineData(0, 0, 1)]
    [InlineData(0, 0, 2)]
    [InlineData(0, 1, 0)]
    [InlineData(0, 1, 1)]
    [InlineData(0, 1, 2)]
    [InlineData(1, 0, 0)]
    [InlineData(1, 0, 1)]
    [InlineData(1, 0, 2)]
    [InlineData(1, 1, 0)]
    [InlineData(1, 1, 1)]
    [InlineData(1, 1, 2)]
    public void X2InterruptedArmShaftApproachesMatchStockActionsMovementAndLaunch(int stock, int left, int mode)
    {
        var rows = ReadX2ArmVisits("native-arm-shaft", $"armshaft-{stock}-{left}-{mode}");
        Assert.Equal(24, rows.Length);
        var player = PrepareEquippedX3Arms("x2");
        player.ApplyConsolePhysics(PlayerPhysicsProfile.MegaManX2);
        engine.EquipArmor(ArmorParts.Legs, null);
        engine.EquipArmor(ArmorParts.Arms, new(OriginalGame.X2));
        // Translate the first shaft into the local collision fixture.
        const int dy = 640;
        for (int y = 208; y < 320; y += 16)
        {
            engine.World.ForegroundLayout.AddMap((80, y), CollisionData.SOLID);
            engine.World.ForegroundLayout.AddMap((160, y), CollisionData.SOLID);
        }
        for (int x = 80; x <= 160; x += 16)
            engine.World.ForegroundLayout.AddMap((x, 320), CollisionData.SOLID);
        player.Origin = (128, 943 - dy);
        player.Direction = Direction.RIGHT;
        player.ConfirmFloorContact();
        Assert.True(engine.UpdatePlayerPhysicsBeforeActors);

        // Hold for a level-one stock. The second-shot route releases at rest
        // and waits 43 visits before moving. Mode 0 starts two ticks later,
        // mode 1 kicks, and mode 2 holds the side instead of pressing Jump.
        int start = stock == 0 ? -141 : -198;
        Keys side = left == 1 ? Keys.LEFT : Keys.RIGHT;
        bool launched = false;
        var differences = new List<string>();
        for (int t = start; t <= 8; t++)
        {
            Keys input = t < start + 141 || t == 0 && stock == 1 ? Keys.SHOT : Keys.NONE;
            if (t < 0 && t >= (mode == 0 ? -12 : -14))
                input |= side | (t < -1 ? Keys.JUMP : Keys.NONE);
            if (t >= 0)
                input |= mode == 2 ? side : t != 0 ? Keys.JUMP : Keys.NONE;
            player.Tick(input, true);
            if (t < -15) continue;

            var row = rows[t + 15];
            var charge = player.NativeBusterChargeState;
            var active = player.NativeArmFiringState;
            var first = stock == 0 ? engine.Entities.OfType<X2StoredBuster>().SingleOrDefault() : null;
            var purple = engine.Entities.OfType<X2PurpleBuster>().SingleOrDefault(shot => shot.Variant == 0);
            byte pose = first?.PoseIndex ?? purple?.PoseIndex ?? 0;
            int action = active.Active ? active.Second ? 80 : 78 : player.WallJumping ? 16 : player.WallSliding ? 18 : 0;
            Assert.Equal(t, row[0]);
            Assert.Equal(row[1], player.Origin.X.RawValue >> 8);
            Assert.Equal(row[2], (player.Origin.Y.RawValue >> 8) + dy * 256);
            var expected = (row[3], row[4], row[5]);
            var observed = (player.Velocity.X.RawValue >> 8, player.Velocity.Y.RawValue >> 8,
                player.Direction == Direction.RIGHT ? 64 : 0);
            if (observed != expected)
                differences.Add($"Visit {t}, expected (VX, VY, facing) {expected}, got {observed}");
            Assert.Equal(row[6], charge.FirstStored);
            Assert.Equal(row[7], charge.SecondStored);
            Assert.Equal(row[8], action);
            Assert.Equal(row[11], first?.WeaponId ?? (purple == null ? 0 : 29));
            Assert.Equal(row[12], pose);
            if (launched || (first ?? (BusterWeapon?)purple) is not { } shot) continue;
            launched = true;
            Assert.NotNull(shot.InitialDirection);
            bool right = shot.InitialDirection == Direction.RIGHT;
            Assert.Equal(row[22], right ? 64 : 0);
            // The weapon resolves its final gun socket after player movement.
            var muzzle = X2ArmBusterControl.GunOrigin(player.ArmAttachmentOrigin, pose, right, shot.Origin);
            Assert.Equal(row[20], muzzle.X.Floor());
            Assert.Equal(row[21], muzzle.Y.Floor() + dy);
        }
        Assert.True(launched);
        Assert.Empty(differences);
    }
}
