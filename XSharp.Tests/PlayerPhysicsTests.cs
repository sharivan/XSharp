using Moq;
using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

[assembly: CollectionBehavior(DisableTestParallelization = true)]

namespace XSharp.Tests;

public class PlayerPhysicsTests
{
    private sealed class PlayerProbe : Player
    {
        internal Box Collision => GetCollisionBox();
    }

    [Theory]
    [InlineData(null, "legacy")]
    [InlineData("", "legacy")]
    [InlineData(" Legacy ", "legacy")]
    [InlineData(" Common ", "common")]
    [InlineData("X1", "x1")]
    [InlineData("X1-Strict", "x1-strict")]
    [InlineData(" x2 ", "x2")]
    [InlineData("x3", "x3")]
    public void NamesResolveToCanonicalPresets(string? input, string expected)
    {
        var profile = PlayerPhysicsProfile.FromName(input!);
        Assert.Equal(expected, profile.Name);
        profile.Validate();
    }

    [Theory]
    [InlineData("x4")]
    [InlineData("megaman")]
    [InlineData("2")]
    public void UnknownProfilesFailBeforeEngineInitialization(string input)
    {
        Assert.Throws<ArgumentException>(() => PlayerPhysicsProfile.FromName(input));
    }

    [Theory]
    [InlineData("x1", typeof(MegaManXPhysicsProfile))]
    [InlineData("x2", typeof(MegaManX2PhysicsProfile))]
    [InlineData("x3", typeof(MegaManX3PhysicsProfile))]
    public void GameProfilesDeriveDirectlyFromSharedDefaults(string name, Type type)
    {
        var profile = PlayerPhysicsProfile.FromName(name);
        Assert.IsType(type, profile);
        Assert.Equal(typeof(PlayerPhysicsProfile), type.BaseType);
        Assert.Equal(PlayerPhysicsProfile.Common.WaterGravity, profile.WaterGravity);
        Assert.Equal(PlayerPhysicsProfile.Common.LadderSpeed, profile.LadderSpeed);
        var customized = profile with
        {
            Gravity = 1
        };
        Assert.IsType(type, customized);
        Assert.Equal((FixedSingle) 1, customized.Gravity);
        Assert.Equal(profile.WalkingSpeed, customized.WalkingSpeed);
        Assert.NotEqual(customized.Gravity, profile.Gravity);
        customized.Validate();
    }

    [Theory]
    [InlineData("common")]
    [InlineData("legacy")]
    [InlineData("x1")]
    [InlineData("x2")]
    [InlineData("x3")]
    public void SelectingXPhysicsDoesNotEnableOriginalHardwareLimits(string name)
    {
        var engine = new Mock<BaseEngine>().Object;
        engine.PlayerPhysics = PlayerPhysicsProfile.FromName(name);
        Assert.False(engine.UseOriginalObjectSlots);
        engine.UseOriginalObjectSlots = true;
        engine.PlayerPhysics = PlayerPhysicsProfile.Common;
        Assert.True(engine.UseOriginalObjectSlots);
    }

    [Theory]
    [InlineData("common")]
    [InlineData("legacy")]
    [InlineData("x1")]
    [InlineData("x2")]
    [InlineData("x3")]
    public void EngineProfilesKeepHeldDashGroundJumpsEnabledByDefault(string name)
    {
        var profile = PlayerPhysicsProfile.FromName(name);
        Assert.True(profile.AllowHeldDashGroundJumps);
        Assert.False((profile with
        {
            AllowHeldDashGroundJumps = false
        }).AllowHeldDashGroundJumps);
        Assert.True(profile.AllowHeldDashGroundJumps);
    }

    [Fact]
    public void X2UsesOriginalFixedPointBaseParameters()
    {
        // X2 USA SHA1 637079014421563283CDED6AEAA0604597B2E33C.
        // ROM file 0187E0 contains walk 0178, dash 0375, jump 0553.
        // ROM file 01881A sets the gravity byte to 40.
        var profile = PlayerPhysicsProfile.MegaManX2;
        Assert.Equal(FixedSingle.FromSubpixels(0x178), profile.WalkingSpeed);
        Assert.Equal(FixedSingle.FromSubpixels(0x375), profile.DashSpeed);
        Assert.Equal(FixedSingle.FromSubpixels(0x553), profile.JumpSpeed);
        Assert.Equal(FixedSingle.FromSubpixels(0x40), profile.Gravity);
        Assert.Equal((FixedSingle) 24, profile.TopLadderDescendOffset);
        Assert.Equal(Consts.LADDER_MOVE_OFFSET, profile.LadderMoveOffset);
        Assert.Equal(7, profile.LadderMountDuration);
    }

    [Theory]
    [InlineData("legacy", false, false, 0)]
    [InlineData("x1", false, false, 0)]
    [InlineData("x1-strict", true, true, 0)]
    [InlineData("x2", true, true, 6)]
    [InlineData("x3", false, false, 0)]
    public void PresetsSelectOnlyTheirReviewedWalkingAndLandingPolicies(string name, bool walking, bool landing, int slideSnap)
    {
        var profile = PlayerPhysicsProfile.FromName(name);
        Assert.Equal(walking, profile.UseOriginalWalkingStopTiming);
        Assert.Equal(landing, profile.UseOriginalLandingTiming);
        Assert.Equal(slideSnap, profile.WallSlideFloorSnapDistance);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(16)]
    public void WallSlideFloorProbeMustStayInsideOneCollisionCell(int distance)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => (PlayerPhysicsProfile.MegaManX2 with
        {
            WallSlideFloorSnapDistance = distance
        }).Validate());
    }

    [Fact]
    public void LegacyPreservesExistingMovementParameters()
    {
        var profile = PlayerPhysicsProfile.Legacy;
        Assert.Equal(Consts.GRAVITY, profile.Gravity);
        Assert.Equal(Consts.UNDERWATER_GRAVITY, profile.WaterGravity);
        Assert.Equal(Consts.TERMINAL_DOWNWARD_SPEED, profile.MaximumFallSpeed);
        Assert.Equal(Consts.UNDERWATER_TERMINAL_DOWNWARD_SPEED, profile.WaterMaximumFallSpeed);
        Assert.Equal(Consts.WALKING_SPEED, profile.WalkingSpeed);
        Assert.Equal(Consts.PRE_WALKING_SPEED, profile.PreWalkingSpeed);
        Assert.Equal(Consts.DASH_SPEED, profile.DashSpeed);
        Assert.Equal(Consts.INITIAL_UPWARD_SPEED_FROM_JUMP, profile.JumpSpeed);
        Assert.Equal(Consts.INITIAL_UPWARD_SPEED_FROM_SLOPE_JUMP_1, profile.SlopeJumpSpeed1);
        Assert.Equal(Consts.INITIAL_UPWARD_SPEED_FROM_SLOPE_JUMP_2, profile.SlopeJumpSpeed2);
        Assert.Equal(Consts.SLOPE_DOWNWARD_WALKING_SPEED_1, profile.SlopeWalkingSpeed1);
        Assert.Equal(Consts.SLOPE_DOWNWARD_WALKING_SPEED_2, profile.SlopeWalkingSpeed2);
        Assert.Equal(Consts.DASH_DURATION, profile.DashDuration);
        Assert.Equal(Consts.WALL_JUMP_DURATION, profile.WallJumpDuration);
        Assert.Equal(Consts.LADDER_CLIMB_SPEED, profile.LadderSpeed);
        Assert.Equal(Consts.WALL_SLIDE_SPEED, profile.WallSlideSpeed);
        Assert.Equal(Consts.COLLISION_BOX, profile.CollisionBox);
        Assert.Equal(Consts.PAUSE_AFTER_WALKING_SPEED_ENDS, profile.PauseAfterWalkingAnimation);
    }

    [Fact]
    public void PresetsExposeReviewedPrewalkTransitionAndGameCollisionWidths()
    {
        Assert.False(PlayerPhysicsProfile.MegaManX.PauseAfterWalkingAnimation);
        Assert.True(PlayerPhysicsProfile.MegaManXStrict.PauseAfterWalkingAnimation);
        Assert.True(PlayerPhysicsProfile.MegaManX2.PauseAfterWalkingAnimation);
        Assert.True(PlayerPhysicsProfile.MegaManX3.PauseAfterWalkingAnimation);
        Assert.Equal(14, (int) PlayerPhysicsProfile.MegaManX.CollisionBox.Width);
        Assert.Equal(12, (int) PlayerPhysicsProfile.MegaManX2.CollisionBox.Width);
    }

    [Fact]
    public void PlayerUsesCapturedProfileForGravityFallSpeedCollisionWalkingAndJumping()
    {
        var profile = PlayerPhysicsProfile.Legacy with
        {
            Name = "custom",
            Gravity = FixedSingle.FromSubpixels(17),
            MaximumFallSpeed = 9,
            WalkingSpeed = 2,
            JumpSpeed = 7,
            CollisionBox = ((0, 0), (-4, -10), (4, 10))
        };
        var player = new PlayerProbe();
        player.CapturePhysics(profile);
        Assert.Equal(profile.Gravity, player.GetGravity());
        Assert.Equal(profile.MaximumFallSpeed, player.TerminalDownwardSpeed);
        Assert.Equal(profile.CollisionBox, player.Collision);
        Assert.Equal(profile.WalkingSpeed, InvokeSpeed(player, "GetWalkingSpeed"));
        Assert.Equal(profile.JumpSpeed, InvokeSpeed(player, "GetInitialJumpSpeed"));
    }

    [Theory]
    [InlineData(PlayerState.LADDER)]
    [InlineData(PlayerState.WALL_SLIDE)]
    [InlineData(PlayerState.DYING)]
    public void GravityRemainsSuppressedDuringExistingSpecialStates(PlayerState state)
    {
        var player = new Player();
        player.CapturePhysics(PlayerPhysicsProfile.Legacy with
        {
            Gravity = 1
        });
        typeof(Player).GetField("state", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(player, state);
        Assert.Equal(FixedSingle.ZERO, player.GetGravity());
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(6, 0)]
    [InlineData(7, 64)]
    [InlineData(14, 64)]
    public void WallJumpGravityResumesAtOriginalStateBoundary(int frame, int expectedSubpixels)
    {
        var player = new Player();
        typeof(Player).GetProperty(nameof(Player.WallJumping))!.SetValue(player, true);
        typeof(Player).GetField("wallJumpFrameCounter", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(player, frame);
        Assert.Equal(FixedSingle.FromSubpixels(expectedSubpixels), player.GetGravity());
    }

    [Fact]
    public void SelectingNextProfileDoesNotChangeCurrentPlayersSnapshot()
    {
        var engine = new Mock<BaseEngine>().Object;
        engine.PlayerPhysics = PlayerPhysicsProfile.MegaManX;
        var player = new PlayerProbe();
        player.CapturePhysics(engine.PlayerPhysics);
        engine.PlayerPhysics = PlayerPhysicsProfile.MegaManX2;
        Assert.Same(PlayerPhysicsProfile.MegaManX, player.Physics);
        Assert.Equal(14, (int) player.Collision.Width);
        player.CapturePhysics(engine.PlayerPhysics);
        Assert.Same(PlayerPhysicsProfile.MegaManX2, player.Physics);
        Assert.Equal(12, (int) player.Collision.Width);
    }

    [Fact]
    public void InvalidConfigurationKeepsPreviouslySelectedProfile()
    {
        var engine = new Mock<BaseEngine>().Object;
        var previous = engine.PlayerPhysics;
        Assert.Throws<ArgumentOutOfRangeException>(() => engine.PlayerPhysics = previous with { MovementInputLatency = Consts.KEY_BUFFER_COUNT - 1 });
        Assert.Same(previous, engine.PlayerPhysics);
        Assert.Throws<ArgumentNullException>(() => engine.PlayerPhysics = null!);
        Assert.Same(previous, engine.PlayerPhysics);
    }

    [Fact]
    public void EngineReadsProfileFromEnvironment()
    {
        string? previous = Environment.GetEnvironmentVariable("XSHARP_PHYSICS");
        try
        {
            Environment.SetEnvironmentVariable("XSHARP_PHYSICS", "x2");
            Assert.Same(PlayerPhysicsProfile.MegaManX2, new Mock<BaseEngine>().Object.PlayerPhysics);
        }
        finally
        {
            Environment.SetEnvironmentVariable("XSHARP_PHYSICS", previous);
        }
    }

    [Fact]
    public void InvalidProfilesFailBeforeChangingThePlayer()
    {
        var player = new Player();
        var invalid = new[]
        {
            PlayerPhysicsProfile.Legacy with { Gravity = 0 },
            PlayerPhysicsProfile.Legacy with { WalkingSpeed = -1 },
            PlayerPhysicsProfile.Legacy with { TopLadderDescendOffset = 0 },
            PlayerPhysicsProfile.Legacy with { TopLadderDescendOffset = -1 },
            PlayerPhysicsProfile.Legacy with { DashDuration = 0 },
            PlayerPhysicsProfile.Legacy with { LadderMountDuration = 0 },
            PlayerPhysicsProfile.Legacy with { WallJumpDuration = 6 },
            PlayerPhysicsProfile.Legacy with { MovementInputLatency = -1 },
            PlayerPhysicsProfile.Legacy with { AirMovementInputLatency = -1 },
            PlayerPhysicsProfile.Legacy with { LadderMovementInputLatency = Consts.KEY_BUFFER_COUNT - 1 },
            PlayerPhysicsProfile.Legacy with { LadderDescentInputLatency = -1 },
            PlayerPhysicsProfile.Legacy with { LadderDescentInputLatency = Consts.KEY_BUFFER_COUNT - 1 },
            PlayerPhysicsProfile.Legacy with { SideCollisionLegsHeight = -1 },
            PlayerPhysicsProfile.Legacy with { SideCollisionHeadHeight = 34 },
            PlayerPhysicsProfile.Legacy with { WalkingSpeedPreservationFrames = -1 },
            PlayerPhysicsProfile.Legacy with { LandingDuration = 0 },
            PlayerPhysicsProfile.Legacy with { CollisionBox = Box.EMPTY_BOX }
        };
        foreach (var profile in invalid)
        {
            Assert.ThrowsAny<ArgumentException>(() => player.CapturePhysics(profile));
            Assert.Same(PlayerPhysicsProfile.Legacy, player.Physics);
        }
    }

    [Fact]
    public void RuntimeProfileDoesNotChangeLegacyPositionalSaveStateFields()
    {
        var field = typeof(Player).GetFields(BindingFlags.Instance | BindingFlags.NonPublic)
            .Single(field => field.FieldType == typeof(PlayerPhysicsProfile));
        Assert.NotNull(field.GetCustomAttribute<XSharp.Serialization.NotSerializableAttribute>());
        var restored = (Player) System.Runtime.CompilerServices.RuntimeHelpers.GetUninitializedObject(typeof(Player));
        Assert.Same(PlayerPhysicsProfile.Legacy, restored.Physics);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(Consts.KEY_BUFFER_COUNT - 2)]
    public void MovementInputsReadTheSelectedLatencyIncludingLastValidSlot(int latency)
    {
        var player = new Player();
        player.CapturePhysics(PlayerPhysicsProfile.Legacy with
        {
            MovementInputLatency = latency
        });
        var keys = (Keys[]) typeof(Player).GetField("keyBuffer", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(player)!;
        keys[latency] = Keys.LEFT;
        keys[latency + 1] = Keys.RIGHT;
        Assert.True(player.PressingLeft);
        Assert.False(player.WasPressingLeft);
        Assert.True(player.WasPressingRight);
        Assert.False(player.PressingRight);
    }

    [Theory]
    [InlineData("spawning")]
    [InlineData("teleporting")]
    public void TeleportStatesUseSelectedSpeedAndSuppressGravity(string field)
    {
        var player = new Player();
        player.CapturePhysics(PlayerPhysicsProfile.Legacy with
        {
            TeleportSpeed = 11,
            Gravity = 1
        });
        typeof(Player).GetField(field, BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(player, true);
        Assert.Equal((FixedSingle) 11, player.TerminalDownwardSpeed);
        Assert.Equal(FixedSingle.ZERO, player.GetGravity());
    }

    [Fact]
    public void WallSlideUsesSelectedMaximumSpeed()
    {
        var player = new Player();
        player.CapturePhysics(PlayerPhysicsProfile.Legacy with
        {
            WallSlideSpeed = 3
        });
        typeof(Player).GetField("state", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(player, PlayerState.WALL_SLIDE);
        Assert.Equal((FixedSingle) 3, player.TerminalDownwardSpeed);
    }

    private static FixedSingle InvokeSpeed(Player player, string method)
    {
        return (FixedSingle) typeof(Player).GetMethod(method, BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(player, null)!;
    }
}
