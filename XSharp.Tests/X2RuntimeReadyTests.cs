using System.Buffers.Binary;
using XSharp.Engine;
using XSharp.Engine.Demos;
using XSharp.Engine.Parity;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X2RuntimeReadyTests
{
    [BizHawkCaptureTheory("XSHARP_TEST_X2_CAPTURES")]
    [InlineData("Moth Stage (begin with neons)")]
    public void PairedClockStaysSeparateAndCancellationDropsThePendingHardware(string name)
    {
        string folder = Path.Combine(Environment.GetEnvironmentVariable("XSHARP_TEST_X2_CAPTURES")!, name);
        var movie = Bk2MovieFile.Read(Path.Combine(folder, "source.bk2"));
        using var capture = File.OpenRead(Path.Combine(folder, "scene-memory.bin"));
        var start = MovieSceneTrace.RequireStartup(movie);
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        stage.LoadMovie(start);
        var game = stage.Game;
        MovieSceneTrace.WaitForStand(game, 1200);
        game.Demo.StartPartialPlayback(movie, capture);
        try
        {
            Assert.Null(game.Demo.X2ReadyAdmission);
            Assert.Equal(2, game.Demo.CapturedHolds);
            Assert.Null(game.Demo.X2DisplayPost);
            Assert.Null(game.Demo.X2TaskCounter);
            game.AdvanceMovieLogic();
        }
        finally
        {
            game.Demo.StopPlayback();
        }
        // Cancelling READY begins the ordinary teleport. A second
        // partial import must wait for the same standing precondition.
        MovieSceneTrace.WaitForStand(game, 1200);
        game.Demo.StartPartialPlayback(movie);
        try
        {
            Assert.NotNull(game.Demo.X2ReadyAdmission);
            Assert.True(game.Demo.X2DisplayPost);
            Assert.Equal(0, game.Demo.CapturedHolds);
            game.AdvanceMovieLogic();
        }
        finally
        {
            game.Demo.StopPlayback();
        }
        Assert.Null(game.Demo.X2ReadyAdmission);
        Assert.Null(game.Demo.X2DisplayPost);
    }

    [BizHawkCaptureTheory("XSHARP_TEST_X2_CAPTURES")]
    [InlineData("Moth Stage (slope jumps)")]
    public void GroundVelocityAndStoredControlMagnitudeRemainSeparate(string name)
    {
        string folder = Path.Combine(Environment.GetEnvironmentVariable("XSHARP_TEST_X2_CAPTURES")!, name);
        var movie = Bk2MovieFile.Read(Path.Combine(folder, "source.bk2"));
        var start = MovieSceneTrace.RequireStartup(movie);
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        stage.LoadMovie(start);
        var game = stage.Game;
        MovieSceneTrace.WaitForStand(game, 1200);
        game.Demo.StartPartialPlayback(movie);
        try
        {
            using var capture = File.OpenRead(Path.Combine(folder, "scene-memory.bin"));
            byte[] ram = new byte[8192];
            for (int display = 0; display <= movie.FrameCount; display++)
            {
                if (display != 0)
                    game.AdvanceMovieLogic();
                capture.ReadExactly(ram);
                var slot = ram.AsSpan(start.PlayerSlot);
                Assert.Equal(2, slot[1]);
                Assert.Equal((display, (int)BinaryPrimitives.ReadUInt16LittleEndian(slot[0x5C..])),
                    (display, game.Player.MagneticResistance));
            }
        }
        finally
        {
            game.Demo.StopPlayback();
        }
    }

    [BizHawkCaptureTheory("XSHARP_TEST_MOVIES")]
    [InlineData("Moth Stage (begin with neons)", null, 2295702470L, 288, 917)]
    [InlineData("Moth Stage (begin with burner)", "item_tracer", 2295723112L, 287, 797)]
    [InlineData("Moth Stage (slope jumps)", null, null, 0, 0)]
    public void OnlyAnUnassistedBlockedStartResumesTheTransfer(
        string name, string? weapon, long? playerReturn, int firstEnemy, int through)
    {
        var movie = Bk2MovieFile.Read(Path.Combine(Environment.GetEnvironmentVariable("XSHARP_TEST_MOVIES")!, name + ".bk2"));
        var start = MovieSceneTrace.RequireStartup(movie);
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        stage.LoadMovie(start);
        var game = stage.Game;
        MovieSceneTrace.WaitForStand(game, 1200);
        game.Demo.StartPartialPlayback(movie);
        try
        {
            Assert.Equal((int)game.HealthCapacity, (int)game.HP.Capacity);
            Assert.Equal(game.Player.Health, game.HP.Value);
            if (!playerReturn.HasValue)
            {
                Assert.True(start.PlayerInitialized);
                Assert.Null(game.Demo.X2DisplayPost);
                Assert.Null(game.Demo.X2TaskCounter);
                Assert.Null(game.Demo.X2StageAdmission);
                Assert.Null(game.Demo.X2ReadyAdmission);
                game.AdvanceMovieLogic();
                Assert.True(game.Demo.PlayerDispatched);
                return;
            }

            var clock = Assert.IsType<X2ReadyAdmission>(game.Demo.X2ReadyAdmission);
            var entrance = game.Demo.X2ReadyAdmission!;
            Assert.Equal(24, entrance.FirstPost);
            Assert.Equal(23, entrance.InitialPostRelease);
            var savedScroll = new Vector(BinaryPrimitives.ReadUInt16LittleEndian(start.LowRam.Span[0x1E7A..]),
                BinaryPrimitives.ReadUInt16LittleEndian(start.LowRam.Span[0x1E7C..]));
            Assert.Equal(savedScroll, game.Camera.PreviousScroll);
            byte initialTasks = start.LowRam.Span[0x9CB];
            Assert.Equal(initialTasks, game.Demo.X2TaskCounter);
            Assert.True(game.Demo.X2DisplayPost);
            Assert.Equal(188, game.Demo.ReadyRemaining);
            var callbacks = new List<(int Display, int Address, long Ticks, int Return)>();
            for (int display = 1; display <= 189; display++)
            {
                game.AdvanceMovieLogic();
                Assert.Equal(display, game.Demo.Position);
                Assert.Equal(188 - display, game.Demo.ReadyRemaining);
                Assert.Equal(display < 23, game.Demo.X2DisplayPost);
                Assert.Equal(savedScroll, game.Camera.PreviousScroll);
                Assert.Equal(unchecked((byte)(initialTasks + System.Math.Max(0, display - 23))), game.Demo.X2TaskCounter);
                Assert.Equal(display == 189, game.Demo.PlayerDispatched);
                Assert.Equal(display == 189, clock.PlayerRequested);
                if (display < 24)
                {
                    Assert.Equal(0, clock.Admission);
                    continue;
                }
                callbacks.Add((display, 0x7E2000, clock.Vector, clock.ReturnAddress));
                callbacks.Add((display, 0x8105, clock.Admission, 0));
                if (clock.PlayerRequested)
                {
                    callbacks.Add((display, 0xCEA4, clock.PlayerCall, 0));
                    break;
                }
                Assert.Equal(clock.Ready, game.Demo.X2Opening);
                callbacks.Add((display, 0xD36D, clock.Lists, 0));
                callbacks.Add((display, 0x7E2680, clock.Command, 0));
                callbacks.Add((display, 0xD2AA, clock.Restored, 0));
                callbacks.Add((display, 0x812B, clock.ClearPost, 0));
            }
            Assert.Equal(2295685302L, clock.PlayerCall);
            Assert.True(clock.PlayerDispatched);
            Assert.Equal(playerReturn.Value, clock.PlayerReturn);
            Assert.Equal(weapon, game.SelectedSpecialWeapon?.Id);
            callbacks.Add((189, 0xCEA8, clock.PlayerReturn, 0));
            Assert.Equal(994, callbacks.Count);
            X2ReadyAdmissionTests.CheckCallbacks(name, callbacks, includeReturn: true);
            CheckStage(game, start, clock, name, firstEnemy, through);
            Assert.Equal(0, game.Demo.CapturedHolds);
        }
        finally
        {
            game.Demo.StopPlayback();
            Assert.Null(game.Demo.X2DisplayPost);
            Assert.Null(game.Demo.X2TaskCounter);
            Assert.Null(game.Demo.X2ReadyAdmission);
            Assert.Null(game.Demo.X2StageAdmission);
        }
    }

    private static void CheckStage(BaseEngine game, BizHawkStart start, X2ReadyAdmission ready, string name,
        int firstEnemy, int through)
    {
        var stage = Assert.IsType<X2TeleportAdmission>(game.Demo.X2StageAdmission);
        var clock = stage.Clock;
        Assert.Same(ready.Clock, clock.Clock);
        using var scene = Environment.GetEnvironmentVariable("XSHARP_TEST_X2_CAPTURES") is { Length: > 0 } rootPath
            ? File.OpenRead(Path.Combine(rootPath, name, "scene-memory.bin")) : null;
        var arrivals = new List<(int Display, int Address, long Ticks)>();
        bool burner = name == "Moth Stage (begin with burner)";
        int held = 0;
        for (int display = 189; display <= through; ++display)
        {
            var prior = (clock.Player, clock.Seed, clock.LogicCounter, clock.Clock.MasterCycles);
            if (display != 189) game.AdvanceMovieLogic();
            if (display == 190) Assert.Equal(-2, game.Demo.ReadyRemaining);
            Assert.Equal(display, game.Demo.Position);
            Assert.Same(stage, game.Demo.X2StageAdmission);
            Assert.Equal(!burner && display is 483 or 490, game.Demo.X2DisplayPost);
            Assert.Equal(stage.TaskCounter, game.Demo.X2TaskCounter);
            Assert.Equal((display, (int)clock.Player.Motion.AirSpeed), (display, game.Player.MagneticResistance));
            Assert.Equal(!burner && display is 484 or 491, game.Demo.TaskHeld);
            if (game.Demo.TaskHeld)
            {
                ++held;
                Assert.Equal(prior, (clock.Player, clock.Seed, clock.LogicCounter, clock.Clock.MasterCycles));
            }
            if (!burner && display is 483 or 490)
                Assert.Equal(X2NormalGameplayPhase.Discarded, clock.Phase);
            else if (burner || display >= 491)
                Assert.Equal(clock.Loader.DisplaySignalPending ? X2NormalGameplayPhase.Retained :
                    X2NormalGameplayPhase.Waiting, clock.Phase);
            else Assert.Equal(X2NormalGameplayPhase.Waiting, clock.Phase);
            Assert.Equal(unchecked((byte)(start.LowRam.Span[0x9CC] + display - 188 - held)), clock.LogicCounter);
            Assert.Equal(clock.Player.Motion.XRaw << 8, game.Player.Origin.X.RawValue);
            Assert.Equal(clock.Player.Motion.YRaw << 8, game.Player.Origin.Y.RawValue);
            Assert.Equal(clock.CameraX, game.Camera.Left.Floor());
            Assert.Equal(clock.CameraY, game.Camera.Top.Floor());
            Assert.Equal(burner ? display is > 210 and < 587 or >= 768 : display is > 210 and < 669 or >= 840,
                clock.CameraY != start.CameraY);
            int marker = burner ? 408 : 467;
            if (display >= marker)
            {
                Assert.Equal(new X2TracerPlacement((byte)(burner ? 2 : 1), 816, 768, 0xFA25), stage.Marker);
                int third = burner ? 423 : 482;
                int fourth = burner ? 489 : 553;
                int heart = burner ? 563 : 623;
                int pickup = burner ? 610 : 686;
                Assert.Equal(display >= fourth ? 4 : display >= third ? 3 : 2, stage.Triggers.Length);
                if (display >= third)
                    Assert.Equal(0xFA39, stage.Triggers[2].PlacementAddress);
                if (display >= fourth)
                {
                    Assert.Equal(0xFA20, stage.Triggers[3].PlacementAddress);
                    Assert.Equal(display == fourth ? 0 : 2, stage.Triggers[3].Routine);
                    Assert.Equal(new X2EntryCameraLock(800, 640, 832, 704, null, null, MaxX: 768), stage.Gate(3));
                }
                if (display >= (burner ? 456 : 482))
                {
                    Assert.Equal(display < heart ? 0xFA34 : 0xFA4D,
                        BinaryPrimitives.ReadUInt16LittleEndian(stage.Items[12..]));
                    Assert.Equal(display < heart ? 4 : 0x0B, stage.Items[10]);
                }
                Assert.Equal(0xFA2A, stage.Triggers[0].PlacementAddress);
                Assert.Equal(0xFA2F, stage.Triggers[1].PlacementAddress);
                Assert.Equal(new X2EntryCameraLock(800, 800, 832, 960, 512, 760), stage.Gate(1));
                bool paused = display >= pickup && display < pickup + 89;
                Assert.All(stage.Display.Triggers, visit => Assert.Equal(paused, visit.Held));
                if (paused)
                    Assert.All(stage.Display.Triggers, visit => Assert.Null(visit.CameraScratch));
                else if (display > marker)
                    Assert.Equal(0xEF4D, stage.Display.Triggers[1].CameraScratch!.Value.Pointer);
                if (display >= heart)
                {
                    Assert.Equal(display >= pickup && display <= pickup + 89 ? 6 : 0, stage.Acquisition);
                    Assert.Equal(display < pickup ? 0xB6 : 0xB7, stage.Inventory.Owned);
                    Assert.Equal(display < pickup + 84 ? 26 : display < pickup + 88 ? 27 : 28, stage.Inventory.Capacity);
                    Assert.Equal(stage.Inventory.Capacity, stage.Inventory.Health);
                    Assert.Equal(paused, (stage.Items[0] & 0x80) != 0);
                }
            }
            else if (display < 221 || clock.CameraX > 224)
                Assert.Empty(stage.Triggers.ToArray());
            else
            {
                Assert.Equal(new X2EntryCameraLock(96, 864, 160, 960, 512, 760), stage.Gate(0));
                var actor = Assert.Single(stage.Triggers.ToArray());
                Assert.Equal((0, 0xFA02), ((int)actor.Slot, (int)actor.PlacementAddress));
                Assert.Equal(display == 221 ? 0 : 2, actor.Routine);
                if (display == 221)
                {
                    Assert.Empty(stage.Display.Triggers);
                    Assert.Equal((96, 864), ((int)actor.X, (int)actor.Y));
                }
                else
                {
                    var visit = Assert.Single(stage.Display.Triggers);
                    Assert.False(visit.Retired);
                    bool inside = (clock.Player.Motion.XRaw >> 8) is >= 96 and < 160 &&
                        (clock.Player.Motion.YRaw >> 8) is >= 864 and < 960;
                    Assert.Equal(inside ? 2 : 0, visit.BoundWrites);
                    Assert.Equal(0xEF38, visit.CameraScratch!.Value.Pointer);
                }
            }
            if (display < 225)
                Assert.Null(stage.Palette);
            else
            {
                var palette = Assert.IsType<X2EntryPalette>(stage.Palette);
                Assert.Equal(new X2PalettePlacement(0, 0x20, 128, 896, 0xFA07), palette.Placement);
                if (display < 227) Assert.Equal(0, palette.Task.Instruction);
                if (display == 227) Assert.Equal((0x8128, 12), ((int)palette.Task.Instruction, (int)palette.Task.Remaining));
            }
            if (display <= 257) Assert.Equal(display < 257 ? 0x22 : 0, clock.Player.Mode);
            if (display == 258)
            {
                Assert.Equal(0xA4D1, clock.Player.Animation.ScriptAddress);
                Assert.Equal(80, clock.Player.Animation.Remaining);
                Assert.Equal(clock.Player.Animation.Remaining, game.Player.X2MovementRequestTicks);
            }
            if (!burner && display is 450 or 499)
            {
                Assert.True(game.Player.TryGetNativeArmorPose(out var armPose, out var remaining));
                Assert.Equal(display == 450 ? 94 : 98, armPose.Image);
                Assert.Equal(255, clock.Player.Animation.Remaining);
                Assert.Equal(clock.Player.Animation.Remaining, remaining);
            }
            if (!burner && display is 811 or 812)
            {
                Assert.Equal(display == 811 ? 0xA614 : 0xA622, clock.Player.Animation.ScriptAddress);
                Assert.Equal(display == 811 ? "PreDashing" : "PostDashing", game.Player.HorizontalDashPresentation?.Sequence);
                Assert.Equal(2, clock.Player.Animation.Remaining);
                Assert.Equal(clock.Player.Animation.Remaining, game.Player.HorizontalDashPresentation?.Ticks);
            }
            if (display < firstEnemy) Assert.Null(stage.PendingEnemy);
            if (display == firstEnemy)
                Assert.Equal(new X2PendingEnemy(0, 0x11, 0, 373, 872, 0xFA0C), stage.PendingEnemy);
            if (display == firstEnemy + 1)
            {
                var body = Assert.IsType<X2EntryReploid>(stage.Actors[0]);
                Assert.False(body.Pending);
                Assert.Null(body.Support);
                Assert.Null(body.Body);
            }
            if (display == firstEnemy + 2)
            {
                var body = Assert.IsType<X2EntryReploid>(stage.Actors[0]);
                Assert.Equal(2, body.Action);
                Assert.Equal(1, body.Support!.Value.Slot);
                Assert.Equal(8, body.Support.Value.Timer);
            }
            if (burner && display is >= 340 and <= 367)
            {
                bool active = display is >= 341 and < 367;
                Assert.Equal(active, stage.Burner?.Active == true);
                Assert.Equal(display is >= 341 and < 366, stage.Burner?.Sprite.HasValue == true);
                Assert.Equal(display == 340 ? 0x5C : 0x5A, clock.SelectedEnergy!.Value);
                Assert.Equal(active ? 1 : 0, clock.Player.Shot.Active35);
                Assert.Equal(active ? 1 : 0, clock.Player.Arm.Charged7D);
                Assert.Equal(display switch { < 342 => 6, < 366 => 0x5E, 366 => 0x56, _ => 8 }, clock.Player.Mode);
                if (display == 367)
                    Assert.Equal(0x10D8, stage.Burner!.ReleasedSlot.Address);
            }
            if (burner && display is >= 368 and <= 400)
            {
                Assert.Equal(display switch { < 377 => 16, < 379 => 12, < 395 => 0, _ => 2 },
                    clock.Player.Arm.Weapon33);
                Assert.Equal(display < 394 ? 8 : 0x54, clock.Player.Mode);
                Assert.Equal(0, clock.Player.Shot.Active35);
                if (display >= 382)
                {
                    var guard = Assert.IsType<X2EntryDiskBoy>(stage.Actors.Disk);
                    Assert.Equal(new X2PendingEnemy(0, 0x49, 0, 720, 896, 0xFA1B), guard.Placement);
                    Assert.Equal(display == 382 ? -1 : 3, guard.ShieldSlot);
                    if (display >= 384) Assert.Equal(59 - (display - 384), guard.Timer);
                }
            }
            if (burner && display is >= 401 and <= 418)
            {
                var guard = Assert.IsType<X2EntryDiskBoy>(stage.Actors.Disk);
                var crystal = Assert.IsType<X2CrystalHunterTask>(stage.Crystal);
                Assert.Equal(0x5B, clock.SelectedEnergy!.Value);
                Assert.Equal(display < 403, crystal.Weapon.HasValue);
                Assert.Equal(display < 403 ? 1 : 0, clock.Player.Shot.Active35);
                Assert.Equal(display >= 402, guard.ShieldLost);
                Assert.Equal(display == 401 ? 42 : 41, guard.Timer);
                Assert.Equal(display is >= 403 and < 410, stage.Impact != null);
                if (display >= 403)
                {
                    Assert.Equal((ushort)708, guard.Shield!.Value.X);
                    Assert.Equal(0x480 - (display - 403) * 0x18, guard.ShieldUpward);
                }
            }
            if (burner && display is >= 419 and <= 505)
            {
                var guard = Assert.IsType<X2EntryDiskBoy>(stage.Actors.Disk);
                var crystal = Assert.IsType<X2CrystalHunterTask>(stage.Crystal);
                Assert.Equal(0x5A, clock.SelectedEnergy!.Value);
                Assert.Equal(0, crystal.TargetSlot);
                Assert.Equal(display >= 420, crystal.Captured);
                Assert.True(crystal.Weapon!.Value.InhibitContact);
                Assert.Equal(display >= 420, guard.Frozen);
                Assert.Equal(display == 420, guard.ShieldPendingRemoval);
                Assert.Equal(display > 420 ? -1 : 3, guard.ShieldSlot);
                Assert.Equal(41, guard.Timer);
                Assert.Equal(display < 438 ? 1 : 0, clock.Player.Shot.Active35);
                if (display >= 438)
                    Assert.Equal(CrystalHunterPhase.Settled, crystal.State.Phase);
            }
            if (burner && display is >= 606 and <= 717)
            {
                var flame = Assert.IsType<X2AirborneBurnerTask>(stage.Burner);
                bool active = display is >= 607 and <= 716;
                Assert.Equal(active, flame.Active);
                Assert.Equal(display is >= 607 and <= 715, flame.Sprite.HasValue);
                Assert.Equal(display == 606 ? 0x5A : 0x58, clock.SelectedEnergy!.Value);
                Assert.Equal(active ? 1 : 0, clock.Player.Shot.Active35);
                Assert.Equal(active ? 1 : 0, clock.Player.Arm.Charged7D);
                Assert.Equal(display switch
                {
                    < 608 => 0x10,
                    < 611 => 0x5E,
                    < 700 => 0x18,
                    < 716 => 0x5E,
                    716 => 0x20,
                    _ => 6
                }, clock.Player.Mode);
                if (display is >= 611 and <= 699)
                {
                    Assert.Equal(0, flame.HandlerMasterCycles);
                    Assert.False(flame.CanDamage);
                    Assert.Equal(1, flame.Carrier!.Value.Remaining);
                    Assert.Equal(2, flame.Carrier.Value.Image);
                    Assert.Equal(display == 699, (clock.Player.Arm.TriggerA5 & 128) != 0);
                }
                if (display == 700)
                {
                    Assert.True(flame.CanDamage);
                    Assert.Equal(1, clock.Player.Substate);
                    Assert.Equal(0, clock.Player.Arm.TriggerA5 & 128);
                }
                if (display == 717)
                    Assert.Equal(0x10D8, flame.ReleasedSlot.Address);
            }
            if (!burner && display is >= 396 and < 607)
            {
                var guard = Assert.IsType<X2EntryDiskBoy>(stage.Actors.Disk);
                Assert.Equal(new X2PendingEnemy(0, 0x49, 0, 720, 896, 0xFA1B), guard.Placement);
                Assert.Equal(display == 396 ? -1 : 3, guard.ShieldSlot);
                Assert.Equal(display == 606, guard.Retiring);
                if (display == 606)
                {
                    Assert.Equal(9, stage.Actors.Occupied);
                    Assert.Equal(0xFA1B, Assert.Single(stage.Actors.Links.ToArray()));
                    Assert.Equal((867 << 8) | 0x8F, guard.YRaw);
                    Assert.Null(guard.Body);
                }
                if (display == 397)
                {
                    Assert.Null(guard.Shield);
                    Assert.Null(guard.Body);
                }
                if (display == 398) Assert.Equal(59, guard.Timer);
                if (display is >= 457 and < 513 or >= 572)
                {
                    Assert.True(guard.Hopping);
                    Assert.Null(guard.Shield);
                    if (display is 457 or 572) Assert.Equal(0x507, guard.Upward);
                    Assert.Equal(display == 497, guard.Landed);
                    Assert.Equal(display is >= 497 and < 513, guard.Recovering);
                    if (display is >= 497 and < 513)
                    {
                        Assert.Equal((893 << 8) | 0x36, guard.YRaw);
                        Assert.Equal(-1145, guard.Upward);
                        Assert.Equal(display < 501 ? 0xF2FE : 0xF301, guard.Pose.ScriptAddress);
                    }
                }
                if (display is >= 513 and < 572)
                {
                    Assert.False(guard.Hopping);
                    Assert.False(guard.Recovering);
                    Assert.False(guard.Landed);
                    Assert.Equal(59 - (display - 513), guard.Timer);
                    ushort? visibleY = display < 569 ? (ushort)893 : null;
                    Assert.Equal(visibleY, guard.Body?.Y);
                    Assert.Equal(visibleY, guard.Shield?.Y);
                }
            }
            if (burner && display == 506)
            {
                var crystal = Assert.IsType<X2CrystalHunterTask>(stage.Crystal);
                Assert.Equal(0, crystal.ReleasedBodySlot);
                Assert.Null(crystal.Weapon);
            }
            if (display >= (burner ? 506 : 607)) Assert.Null(stage.Actors.Disk);
            if (!burner && display >= 607)
            {
                Assert.Empty(stage.Actors.Links.ToArray());
                Assert.Equal(0, stage.Actors.Occupied);
            }
            int life = burner ? 553 : 613;
            if (display >= life - 1 && display <= life + 1)
            {
                Assert.Equal(display < life ? 2 : 3, stage.Lives);
                Assert.Equal((display - life) switch { -1 => 2, 0 => 4, _ => 0 }, stage.Items[1]);
            }
            if (!burner && display is >= 506 and <= 515)
            {
                Assert.Equal(0, clock.Loader.LoadSet);
                Assert.Equal(display < 510 ? 0x36 : display < 513 ? 0x3A : 0x11, clock.Loader.Resource);
            }
            if (!burner && display is 515 or 516)
            {
                var turning = Assert.IsType<X2EntryReploid>(stage.Actors[2]);
                Assert.Equal(display == 515 ? 6 : 8, turning.Step);
                Assert.Equal(0, turning.Cue);
                Assert.Equal(display == 515 ? 0xADC3 : 0xADC8, turning.Pose.ScriptAddress);
                Assert.Equal(644 << 8, turning.XRaw);
            }
            int fieldEntry = burner ? 453 : 517;
            if (display == fieldEntry || display == fieldEntry + 1)
            {
                var field = Assert.IsType<X2EntryMagneticField>(stage.Field);
                Assert.Equal((3, 0xFA3E), ((int)field.Owner.Slot, (int)field.Owner.PlacementAddress));
                Assert.Equal(display == fieldEntry ? 0 : 2, field.Owner.Routine);
                Assert.Equal(burner ? 0x40 : 0x10, stage.SmallFractions[field.Owner.Slot]);
            }
            else if (burner && display is >= 455 and < 722)
            {
                var field = Assert.IsType<X2SteadyMagneticField>(stage.Field!.Active);
                bool retired = display >= 482;
                Assert.Equal(retired, field.Owner.Retired);
                Assert.Equal(retired ? (int?)null : 3, field.GraphicsSlot);
                Assert.Equal(retired ? (int?)null : 4, field.PaletteSlot);
                Assert.Equal(!retired, (stage.Actors.Occupied & 8) != 0);
                ulong pieces = display >= 456 ? 1UL << 5 : 0;
                if (display is >= 461 and < 572) pieces |= 1UL << 6;
                Assert.Equal(pieces, field.Fragments);
            }
            else Assert.Null(stage.Field);
            if (!burner && display is 530 or 531)
            {
                var hit = Assert.IsType<X2EntryReploid>(stage.Actors[1]);
                Assert.Equal(4, hit.Action);
                Assert.Equal(display == 530 ? 0 : 2, hit.Step);
                Assert.Equal(display == 530, hit.Support.HasValue);
                var flight = Assert.IsType<X2ArmFlightWork>(stage.Flight);
                var shot = Assert.Single(flight.Weapons.ToArray(), w => w.Address == 0x1158);
                Assert.Equal(1, shot.Variant);
                Assert.False(shot.Submitted);
                Assert.Equal(2, flight.Player.Shot.Active35);
                Assert.Equal(2, flight.Player.Arm.Charged7D);
            }
            if (!burner && display == 531)
            {
                var jumping = Assert.IsType<X2EntryReploid>(stage.Actors[2]);
                Assert.Equal(8, jumping.Cue);
                Assert.Equal(10, jumping.Step);
                Assert.Equal(644 << 8, jumping.XRaw);
            }
            if (!burner && display == 428)
            {
                Assert.Equal(0x4E, clock.Player.Mode);
                Assert.Equal(2, clock.Player.Arm.Stock8E);
                Assert.Equal(2, clock.Player.Arm.Stock8F);
                Assert.Null(stage.Flight);
            }
            if (!burner && display is 437 or 442)
            {
                var shot = Assert.Single(Assert.IsType<X2ArmFlightWork>(stage.Flight).Weapons.ToArray());
                Assert.Equal(0x10D8, shot.Address);
                Assert.NotNull(shot.PrimaryHitbox);
                var hit = Assert.IsType<X2EntryReploid>(stage.Actors[1]);
                Assert.Equal(display == 442, hit.Exploding);
                Assert.Equal(display == 437, hit.Support.HasValue);
            }
            if (!burner && display == 443)
            {
                Assert.Equal(0x79B9, clock.Seed);
                var burst = Assert.IsType<X2EntryBurst>(stage.Actors.Burst);
                Assert.Equal(0x1838, burst.Flash!.Value.OwnerAddress);
                Assert.True(burst.Pieces.IsEmpty);
                Assert.True(stage.Actors[1]!.Retiring);
            }
            if (!burner && display == 444)
            {
                Assert.Null(stage.Actors[1]);
                Assert.Equal(0x2F44, clock.Seed);
                var pieces = stage.Actors.Burst!.Pieces;
                Assert.Equal(6, pieces.Length);
                for (int i = 0; i < pieces.Length; ++i)
                {
                    Assert.Equal(i + 2, pieces[i].Slot);
                    Assert.Equal(i < 5 ? 0x40 : 0, pieces[i].YRaw & 255);
                }
            }
            if (scene != null) CheckActors(stage, scene, display);
            arrivals.Add((display, 0x7E2000, stage.Vector));
            if (game.Demo.TaskHeld)
            {
                Assert.Null(stage.Admission);
                Assert.Null(stage.ControllerEntry);
            }
            else
            {
                arrivals.Add((display, 0x8105, stage.Admission!.Value));
                arrivals.Add((display, 0xCE75, stage.ControllerEntry!.Value));
            }
            // On a blocked post the same pass spans two displays. Only
            // those sites after the actual vector belong to its continuation.
            void Site(int address, long tick)
            {
                bool resumed = stage.Display.BlockedNmi is { } nmi && tick > nmi.Entry;
                if (resumed == game.Demo.TaskHeld)
                    arrivals.Add((display, address, tick));
            }
            Site(0xCF49, stage.Display.ArmorEntry);
            Site(0xCF4E, stage.Display.PostMain);
            Site(0xDC50, stage.Display.EventScanEntry);
            Site(0xD25A, stage.Display.HudEntry);
            Site(0xD36D, stage.Display.ListsEntry);
            Site(0x7E2680, stage.Display.CommandEntry);
            Site(0xD2AA, stage.Display.CommandReturn);
            Site(0x812B, stage.Display.SlotAcknowledgement);
            if (game.Demo.TaskHeld) continue;
            if (!burner && display == 483)
            {
                Assert.Equal(3, stage.Flight!.Weapons.Length);
                Assert.Equal(new X2BlockedSpriteNmi(2401091800L, 5312, 0xDD18, 0x19), stage.Display.BlockedNmi);
            }
            else if (!burner && display == 490)
            {
                Assert.Equal(new X2BlockedSpriteNmi(2403593372L, 5378, 0x817E, null), stage.Display.BlockedNmi);
                Assert.Equal(12, clock.Loader.LoadSet);
                Assert.Equal(0x36, clock.Loader.Resource);
            }
            else Assert.Null(stage.Display.BlockedNmi);
        }
        Assert.Equal(game.Demo.FrameCount, through);
        Assert.Equal(DemoMode.Completed, game.Demo.Mode);
        Assert.False(game.Demo.TaskHeld);
        Assert.NotEqual(start.CameraY, game.Camera.Top.Floor());
        Assert.Equal(burner ? 0 : 2, held);
        int visits = through - 188 - held;
        Assert.Equal(3 * visits, arrivals.Count(row => row.Address is 0xCF49 or 0xD25A or 0x812B));
        Assert.Equal(11 * visits + held, arrivals.Count);
        if (Environment.GetEnvironmentVariable("XSHARP_TEST_X2_TASKS") is not { Length: > 0 } root) return;
        var observed = File.ReadLines(Path.Combine(root, name, "tasks.csv")).Skip(1)
            .Select(line => line.Split(','))
            .Select(f => (Display: int.Parse(f[0]), Address: int.Parse(f[1]), Ticks: long.Parse(f[2])))
            .TakeWhile(row => row.Display <= through)
            .Where(row => row.Display >= 189 && row.Address is 0x7E2000 or 0x8105 or 0xCE75 or 0xCF49 or 0xCF4E
                or 0xDC50 or 0xD25A or 0xD36D or 0x7E2680 or 0xD2AA or 0x812B);
        Assert.Equal(arrivals, observed);
    }

    private static void CheckActors(X2TeleportAdmission stage, Stream scene, int display)
    {
        static ushort Word(ReadOnlySpan<byte> slot, int index) =>
            BinaryPrimitives.ReadUInt16LittleEndian(slot[index..]);

        static void Pose(ReadOnlySpan<byte> slot, X2PlayerAnimationState pose)
        {
            Assert.Equal(slot[15], pose.Flags);
            Assert.Equal(slot[19], pose.Remaining);
            Assert.Equal(Word(slot, 20), pose.ScriptAddress);
            Assert.Equal(slot[23], pose.FrameFlags);
        }

        Span<byte> ram = stackalloc byte[8192];
        scene.Position = display * ram.Length;
        scene.ReadExactly(ram);
        Assert.Equal(ram[0x9CE], stage.DisplayPostPending!.Value ? 0xFF : 0);
        Assert.Equal(ram[0x9CB], stage.TaskCounter);
        Assert.Equal(ram[0x9CC], stage.Clock.LogicCounter);
        Assert.Equal(Word(ram, 0x1E5D), stage.Clock.CameraX);
        Assert.Equal(Word(ram, 0x1E60), stage.Clock.CameraY);
        Assert.Equal(Word(ram, X2SceneMemory.SeedAddress), stage.Clock.Seed);
        var player = ram[X2SceneMemory.PlayerAddress..];
        Assert.Equal((Word(player, 5) << 8) | player[4], stage.Clock.Player.Motion.XRaw);
        Assert.Equal((Word(player, 8) << 8) | player[7], stage.Clock.Player.Motion.YRaw);
        Assert.Equal(player[2], stage.Clock.Player.Mode);
        Assert.Equal(player[3], stage.Clock.Player.Substate);
        var clock = stage.Clock;
        var state = clock.Player;
        Assert.Equal((ram[0x1FD0] & 1) != 0, state.HelmetEquipped);
        Assert.Equal((ram[0x1FD0] & 8) != 0, state.AirDashEquipped);
        Assert.Equal((ram[0x1FD0] & 0x0A) == 0x0A, state.Ladder.FastClimb);
        Assert.Equal(Word(player, 0x36), clock.Held);
        Assert.Equal(Word(player, 0x3A), clock.Pressed);
        Assert.Equal(Word(ram, 0x1E9D), clock.BackgroundX);
        Assert.Equal(Word(ram, 0x1EA0), clock.BackgroundY);
        Assert.Equal(ram[0x1FB4], clock.Checkpoint);
        Pose(player, state.Animation);
        Assert.Equal(player[0xA4], state.CachedFrame);
        Assert.Equal(Word(player, 0x20), state.Descriptor20);
        Assert.Equal(player[0x11], state.Flags11);
        Assert.Equal(unchecked((short)Word(player, 0x1A)), state.Motion.VelocityX);
        Assert.Equal(unchecked((short)Word(player, 0x1C)), state.Motion.VelocityY);
        Assert.Equal(player[0x1E], state.Motion.GravityY);
        Assert.Equal(unchecked((short)Word(player, 0x5C)), state.Motion.AirSpeed);
        Assert.Equal(unchecked((short)Word(player, 0x5F)), state.Motion.TerminalY);
        Assert.Equal(unchecked((short)Word(player, 0x79)), state.Motion.SurfaceDrift);
        Assert.Equal(new X2PlayerDispatchTimers(player[0x7F], player[0x80], player[0x54], player[0x51],
            player[0x52], player[0x75], player[0x4E], player[0x4F], player[0x53]), state.Timers);
        Assert.Equal(player[0x64], state.Ladder.Skip64);
        Assert.Equal(player[0x86], state.Ladder.Offset86);
        Assert.Equal(player[0x2B], state.Contacts2B);
        Assert.Equal(player[0x2C], state.Contact2C);
        Assert.Equal(player[0x2D], state.SideTile2D);
        Assert.Equal(player[0x2E], state.Slope2E);
        Assert.Equal(player[0x55], state.DashBoost55);
        Assert.Equal(player[0x87], state.FallFlags87);
        Assert.Equal(player[0x8A], state.DamageGate8A);
        Assert.Equal(new X2JumpShotState(player[0x50], player[0x57], player[0x58], player[0x35]), state.Shot);
        Assert.Equal(player[0x33], state.Arm.Weapon33);
        Assert.Equal(player[0x5A], state.Arm.PaletteCountdown5A);
        Assert.Equal(player[0x5B], state.Arm.PaletteTimer5B);
        Assert.Equal(player[0x69], state.Arm.Direction69);
        Assert.Equal(player[0x7D], state.Arm.Charged7D);
        Assert.Equal(player[0x7E], state.Arm.Active7E);
        Assert.Equal(player[0x82], state.Arm.PaletteSelector82);
        Assert.Equal(player[0x8E], state.Arm.Stock8E);
        Assert.Equal(player[0x8F], state.Arm.Stock8F);
        Assert.Equal(player[0xA5], state.Arm.TriggerA5);
        Assert.Equal(new X2PlayerWallState(player[0x77], player[0x81], unchecked((short)Word(player, 0x61)),
            player[0x56], Word(ram, 0x1F40), (player[0x70] & 1) != 0), state.Wall);
        byte selected = player[0x33];
        Assert.Equal(selected == 0 ? (byte?)null : ram[0x1FB9 + selected], stage.Clock.SelectedEnergy);
        var weapon = ram.Slice(0x10D8, 64);
        if (weapon[0] != 0 && weapon[10] == 0x17)
        {
            var burner = Assert.IsType<X2AirborneBurnerTask>(stage.Burner);
            var carried = burner.Carrier!.Value;
            Assert.Equal(0x10D8, carried.Address);
            Assert.Equal((Word(weapon, 5) << 8) | weapon[4], carried.XRaw);
            Assert.Equal((Word(weapon, 8) << 8) | weapon[7], carried.YRaw);
            Assert.Equal((weapon[14] & 128) != 0, carried.Submitted);
            Assert.Equal(weapon[17], carried.Flags);
            Assert.Equal(weapon[19], carried.Remaining);
            Assert.Equal(weapon[22], carried.Group);
            Assert.Equal(weapon[23] & 127, carried.Image);
            Assert.Equal(weapon[24], carried.TilePage);
            Assert.Equal(weapon[48] == 0, burner.CanDamage);
            Assert.Equal(weapon[48] != 0, carried.InhibitContact);
        }
        else Assert.Null(stage.Burner?.Carrier);
        if (weapon[0] != 0 && weapon[10] == 7)
        {
            var crystal = Assert.IsType<X2CrystalHunterTask>(stage.Crystal);
            var shot = crystal.Weapon!.Value;
            Assert.Equal(0x10D8, shot.Address);
            Assert.Equal((Word(weapon, 5) << 8) | weapon[4], shot.XRaw);
            Assert.Equal((Word(weapon, 8) << 8) | weapon[7], shot.YRaw);
            Assert.Equal((weapon[14] & 128) != 0, shot.Submitted);
            Assert.Equal(weapon[17], shot.Flags);
            Assert.Equal(weapon[19], shot.Remaining);
            Assert.Equal(weapon[22], shot.Group);
            Assert.Equal(weapon[23] & 127, shot.Image);
            Assert.Equal(Word(weapon, 20), crystal.State.Script);
            Assert.Equal(weapon[48] != 0, shot.InhibitContact);
        }
        else Assert.Null(stage.Crystal?.Weapon);
        if (stage.Impact is { } impact)
        {
            var spark = ram.Slice(0x1818 + 32 * impact.Slot, 32);
            Assert.Equal(9, spark[10]);
            Assert.Equal(1, spark[11]);
            Assert.Equal((spark[14] & 128) != 0, impact.Sprite.HasValue);
            if (impact.Sprite is { } draw)
            {
                Assert.Equal(Word(spark, 5), draw.X);
                Assert.Equal(Word(spark, 8), draw.Y);
                Assert.Equal(spark[22], draw.Group);
                Assert.Equal(spark[23] & 127, draw.Frame);
            }
        }
        if (stage.Field?.Active is { } field)
        {
            if (!field.Owner.Retired && field.Owner.Routine != 0)
                Assert.Equal(ram[0x1818 + field.Owner.Slot * 32 + 17], field.Delay);
            if (field.GraphicsSlot is int graphicsSlot)
            {
                var graphics = ram.Slice(0xD18 + 64 * graphicsSlot, 64);
                Assert.Equal(1, graphics[0]);
                Assert.Equal(2, graphics[10]);
                Assert.Equal(7, graphics[11]);
                Assert.Equal(graphics[1] == 2, field.Animation.HasValue);
                if (field.Animation is { } pose) Pose(graphics, pose);
            }
            if (field.PaletteSlot is int paletteSlot)
            {
                var palette = ram.Slice(0x1818 + 32 * paletteSlot, 32);
                Assert.Equal(0x81, palette[0]);
                Assert.Equal(0x33, palette[10]);
                Assert.Equal(0x1C, palette[11]);
                if (palette[1] == 4)
                {
                    Assert.Equal(palette[19], field.Palette!.Remaining);
                    Assert.Equal(Word(palette, 20), field.Palette.Instruction);
                }
            }
            for (int i = 0; i < 40; ++i)
            {
                var piece = ram.Slice(0x1818 + 32 * i, 32);
                bool live = piece[0] != 0 && piece[10] == 0x1A;
                Assert.Equal(live, (field.Fragments & (1UL << i)) != 0);
                if (!live) continue;
                var fragment = field.Fragment(i);
                Assert.Equal(Word(piece, 5), fragment.X);
                Assert.Equal(Word(piece, 8), fragment.Y);
                Assert.Equal(piece[7], stage.SmallFractions[i]);
                Assert.Equal(unchecked((short)Word(piece, 28)), fragment.Speed);
                Assert.Equal(unchecked((short)Word(piece, 30)), fragment.Target);
            }
        }
        var effect = ram.Slice(0x0B48, 32);
        Assert.Equal(effect[0] != 0 && effect[10] == 1, stage.Particle.Active);
        if (stage.Particle.Active)
        {
            var particle = stage.Particle;
            Assert.Equal(0x0B48, particle.Address);
            Assert.Equal((Word(effect, 5) << 8) | effect[4], particle.Origin.X.RawValue >> 8);
            Assert.Equal((Word(effect, 8) << 8) | effect[7], particle.Origin.Y.RawValue >> 8);
            Assert.Equal((effect[14] & 128) != 0, particle.Submitted);
            Assert.Equal(effect[17], particle.Flags11);
            Assert.Equal(effect[22], particle.Group);
            Assert.Equal(effect[23] & 127, particle.Image);
        }
        Assert.Equal(ram[0x1FB3], stage.Lives);
        Assert.Equal(ram[0x1F4F], stage.Acquisition);
        Assert.Equal(ram[0x9FF], stage.Inventory.Health);
        Assert.Equal(ram[0x1FD1], stage.Inventory.Capacity);
        Assert.Equal(ram[0x1FD3], stage.Inventory.Owned);
        Assert.Equal(ram[0x1F1D] != 0, stage.Inventory.PickupBlocked);
        Assert.Equal(ram[0x1518], stage.Items[0]);
        if (stage.Items[0] != 0)
        {
            var item = ram.Slice(0x1518, 48);
            Assert.Equal(item.ToArray(), stage.Items[..48].ToArray());
        }
        for (int i = 0; i < 15; ++i)
        {
            var row = ram.Slice(0x0D18 + 64 * i, 64);
            if (row[0] == 0 || row[10] != 0x11)
            {
                Assert.Null(stage.Actors[i]);
                continue;
            }
            var actor = Assert.IsType<X2EntryReploid>(stage.Actors[i]);
            Assert.Equal(Word(row, 12), actor.Placement.PlacementAddress);
            Assert.Equal((Word(row, 5) << 8) | row[4], actor.XRaw);
            Assert.Equal((Word(row, 8) << 8) | row[7], actor.YRaw);
            Assert.Equal(row[1] == 0, actor.Pending);
            if (actor.Pending) continue;
            Assert.Equal(row[1] == 4, actor.Retiring || actor.Exploding);
            Assert.Equal(row[2], actor.Action);
            Assert.Equal(row[3], actor.Step);
            Assert.Equal((row[14] & 128) != 0, actor.Body.HasValue);
            Pose(row, actor.Pose);
            int address = Word(row, 54);
            if (address == 0)
            {
                Assert.Null(actor.Support);
                continue;
            }
            var part = Assert.IsType<X2ReploidSupport>(actor.Support);
            Assert.Equal(address, 0x1818 + 32 * part.Slot);
            var child = ram.Slice(address, 32);
            Assert.Equal(0x0F, child[10]);
            Assert.Equal(Word(child, 5), part.X);
            Assert.Equal(child[7], stage.SmallFractions[part.Slot]);
            Assert.Equal(Word(child, 8), part.Y);
            Assert.Equal(child[31], part.Timer);
            Pose(child, part.Animation);
        }

        if (stage.Actors.Burst is { } burst)
        {
            if (burst.FlashSlot >= 0)
            {
                var flash = ram.Slice(0x1818 + 32 * burst.FlashSlot, 32);
                Assert.Equal(2, flash[10]);
                Pose(flash, burst.FlashPose!.Value);
                var light = burst.Flash!.Value;
                Assert.Equal(Word(flash, 5), light.X);
                Assert.Equal(Word(flash, 8), light.Y);
                Assert.Equal(flash[17], light.Flags);
            }
            foreach (var piece in burst.Pieces)
            {
                var part = ram.Slice(0x1818 + 32 * piece.Slot, 32);
                Assert.Equal(0x2B, part[10]);
                Assert.Equal((Word(part, 5) << 8) | part[4], piece.XRaw);
                Assert.Equal((Word(part, 8) << 8) | part[7], piece.YRaw);
                Assert.Equal(part[16], piece.Counter);
                Assert.Equal(unchecked((short)Word(part, 26)), piece.SpeedX);
                Assert.Equal(unchecked((short)Word(part, 28)), piece.SpeedY);
                Pose(part, piece.Pose);
            }
        }

        if (stage.Flight is { } flight)
        {
            foreach (var part in flight.Weapons)
            {
                var live = ram.Slice(part.Address, 64);
                if (part.Released)
                {
                    Assert.Equal(0, Word(live, 0));
                    continue;
                }
                Assert.Equal((Word(live, 5) << 8) | live[4], part.XRaw);
                Assert.Equal((Word(live, 8) << 8) | live[7], part.YRaw);
                Assert.Equal(live[18], part.Selector);
                Assert.Equal(live[19], part.Remaining);
                Assert.Equal(live[22], part.Group);
                Assert.Equal(live[23], part.Image);
                Assert.Equal((live[14] & 128) != 0, part.Submitted);
            }
        }

        if (stage.Actors.Disk is not { } guard) return;
        var owner = ram.Slice(0x0D18 + 64 * guard.Placement.Slot, 64);
        Assert.Equal(0x49, owner[10]);
        Assert.Equal(Word(owner, 12), guard.Placement.PlacementAddress);
        Assert.Equal((Word(owner, 5) << 8) | owner[4], guard.XRaw);
        Assert.Equal((Word(owner, 8) << 8) | owner[7], guard.YRaw);
        if (owner[1] == 0) return;
        Assert.Equal(owner[1] == 4, guard.Retiring);
        Assert.Equal(owner[53], guard.Timer);
        Assert.Equal(owner[2] == 6, guard.Hopping);
        if (guard.Hopping)
        {
            Assert.Equal(unchecked((short)Word(owner, 28)), guard.Upward);
            Assert.Equal(guard.Recovering ? 6 : guard.Upward >= 0 ? 2 : 4, owner[3]);
        }
        Pose(owner, guard.Pose);
        Assert.Equal((owner[14] & 128) != 0, guard.Body.HasValue);
        Assert.Equal(owner[1] == 6, guard.Frozen);
        if (guard.ShieldSlot < 0)
        {
            Assert.True(guard.Frozen);
            Assert.Null(guard.Shield);
            return;
        }
        var shield = ram.Slice(0x0D18 + 64 * guard.ShieldSlot, 64);
        Assert.Equal(guard.Frozen && shield[1] == 4, guard.ShieldPendingRemoval);
        Assert.Equal(0x4A, shield[10]);
        Pose(shield, guard.ShieldPose);
        if (guard.ShieldLost && shield[3] == 2)
        {
            Assert.Equal((Word(shield, 8) << 8) | shield[7], guard.ShieldYRaw);
            Assert.Equal(unchecked((short)Word(shield, 28)), guard.ShieldUpward);
        }
        Assert.Equal((shield[14] & 128) != 0, guard.Shield.HasValue);
        if (guard.Shield is { } sprite)
        {
            Assert.Equal(Word(shield, 5), sprite.X);
            Assert.Equal(Word(shield, 8), sprite.Y);
        }
    }
}
