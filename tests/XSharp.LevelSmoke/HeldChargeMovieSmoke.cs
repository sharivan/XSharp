using System.Buffers.Binary;
using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

internal static class HeldChargeMovieSmoke
{
    private static PropertyInfo PlayerProperty(string name) =>
        typeof(Player).GetProperty(name, BindingFlags.Instance | BindingFlags.NonPublic) ??
            throw new MissingMemberException(nameof(Player), name);

    // Read the presentation chosen by the renderer independently of the
    // controller. On a request tick they deliberately disagree.
    private static readonly PropertyInfo Dash = PlayerProperty("HorizontalDashPresentation");
    private static readonly PropertyInfo Air = PlayerProperty("AirPresentation");
    private static readonly PropertyInfo Wall = PlayerProperty("WallSlidePresentation");
    private static readonly MethodInfo WallSide = typeof(Player)
        .GetMethod("WallAtlasDirection", BindingFlags.Instance | BindingFlags.NonPublic)!;
    private static readonly PropertyInfo Walk = PlayerProperty("WalkingPresentationIndex");
    private static readonly PropertyInfo WalkTimer = PlayerProperty("WalkingPresentationTicks");
    private static readonly PropertyInfo Arm = PlayerProperty("NativeArmFiringState");
    private static readonly MethodInfo ArmorPose = typeof(Player)
        .GetMethod("TryGetNativeArmorPose", BindingFlags.Instance | BindingFlags.NonPublic)!;
    private static readonly PropertyInfo ArmorImage = ArmorPose.GetParameters()[0].ParameterType
        .GetElementType()!.GetProperty("Image")!;

    private static (int Image, int? Ticks) MovementPose(Player x)
    {
        object?[] args = [null];
        if ((bool)ArmorPose.Invoke(x, args)!)
        {
            var firing = (SnesArmFiringControl.State)Arm.GetValue(x)!;
            return ((byte)ArmorImage.GetValue(args[0])!, firing.Active ? firing.Remaining : null);
        }
        if (Dash.GetValue(x) is ValueTuple<OriginalGame, byte, string> dash)
            return (dash.Item2, null);
        if ((x.MovementRequestPresentation ?? (Player.X1RequestPose?)Wall.GetValue(x)) is { } request)
            return (request.Image, null);
        if (Air.GetValue(x) is Player.X1AirPose air)
            return (air.Image, air.Ticks);
        if (Walk.GetValue(x) is int index && WalkTimer.GetValue(x) is byte ticks)
        {
            ReadOnlySpan<int> offsets = [0, 1, 3, 6, 9, 12, 14, 16, 19, 22];
            int cell = offsets.IndexOf(index);
            if (cell >= 0 && x.CurrentAnimationName == "Walking")
                return (3 + cell, ticks);
        }
        if (x.CurrentAnimationName == "PreWalking")
            return (0x51, null);
        throw new InvalidDataException($"Unrecognized movement pose {x.State}/{x.CurrentAnimationName}.");
    }

    public static int Run(BaseEngine engine, string folder)
    {
        for (int i = 0; i < 1200 && engine.Player is not { Alive: true, State: PlayerState.STAND }; i++)
            BaseEngine.RunSingleFrame();

        var movie = Bk2MovieFile.Read(Path.Combine(folder, "source.bk2"));
        var start = movie.BizHawk ?? throw new InvalidDataException("Missing initial savestate.");
        using var scene = File.OpenRead(Path.Combine(folder, "scene-memory.bin"));
        byte[] sample = new byte[8192];
        var playerColors = new XSharp.Graphics.Color[16];
        scene.ReadExactly(sample);
        if (!start.LowRam.Span.SequenceEqual(sample))
            throw new InvalidDataException("The reference and BK2 disagree at frame zero.");
        scene.Position = 0;
        var charge = PlayerProperty("NativeBusterChargeState");
        var mismatches = new Dictionary<string, string>();
        int Word(int offset) => BinaryPrimitives.ReadUInt16LittleEndian(sample.AsSpan(offset));
        bool heartRoute = start.Game == OriginalGame.X3 && Word(0x9EC) == 0xCEC3;
        int samples = Word(0x9EC) switch
        {
            0xA4D1 => 283, // Moth, through the first eight fragments and the following task hold
            0xCEC3 => 209, // Catfish, Heart Tank contact, hold, re-entry and next slide
            0xCEBD => 456, // Catfish, both shots, wall jumps and the following dash jump
            0xCEC9 => 82,  // Catfish, idle blink, dash jump and interrupted wall kick
            _ => throw new InvalidDataException("Unexpected starting position in the idle animation.")
        };
        if (start.Game == OriginalGame.X2)
        {
            string source = Path.Combine(folder, "source.bk2");
            string clock = Path.Combine(folder, "scene-memory.bin");
            engine.Console.Enqueue($"playdemo \"{source}\" partial --clock \"{clock}\" --inputs {samples - 1}");
            engine.Console.AdvanceFrame();
            if (engine.Demo.Mode != DemoMode.Playback || engine.Demo.CapturedHolds != 3)
                throw new InvalidDataException("Moth requires a paired prefix with three observed task holds.");
        }
        else
        {
            engine.Demo.StartPartialPlayback(movie, scene);
            scene.Position = 0;
        }
        int frame = 0;
        void Check(bool match, string field, string detail)
        {
            if (!match)
                mismatches.TryAdd(field, $"{field} at {frame}: {detail}");
        }

        int ShotAddress(Weapon weapon)
        {
            foreach (var controller in engine.Entities.OfType<SnesObjectPoolController>())
                if (controller.StartAddress == 0x10D8 && controller.Pool.TryGetOwnedSlot(weapon.Index, out var slot))
                    return slot.Address;
            throw new InvalidDataException($"Missing weapon slot for {weapon.Index} at {frame}.");
        }

        void CheckArmShots(Weapon[] active)
        {
            int count = sample[0xA0D];
            Check(active.Length == count && sample[0xA55] == count,
                "arm count", $"{active.Length} vs {count}");
            var seen = new HashSet<int>();
            foreach (var weapon in active)
            {
                int address = ShotAddress(weapon);
                Check(seen.Add(address) && sample[address] == 1, "arm occupancy", $"{address:X4}");
                var origin = new Vector(FixedSingle.FromPixelsAndSubPixels(Word(address + 5), sample[address + 4]),
                    FixedSingle.FromPixelsAndSubPixels(Word(address + 8), sample[address + 7]));
                var speed = new Vector(FixedSingle.FromSubpixels((short)Word(address + 26)),
                    FixedSingle.FromSubpixels(-(short)Word(address + 28)));
                Check(weapon.Origin == origin, "arm position", $"{address:X4} {weapon.Origin} vs {origin}");
                if (weapon is NativeX3Buster buster)
                {
                    var shot = buster.OriginalState;
                    Check(address == 0x10D8 && shot.Id == 3 && sample[address + 10] == shot.Id &&
                        shot.Routine == sample[address + 1] && shot.State == sample[address + 2] &&
                        shot.Substate == sample[address + 3] && shot.CanDamage == (sample[address + 0x30] == 0),
                        "second arm state", $"{address:X4} {shot}");
                    // The firing pass still reads the gun. The reused slot retains the
                    // carrier's velocity until flight and its pattern until initialization.
                    if (sample[address + 2] == 2 && sample[address + 3] == 1)
                        Check(buster.Velocity == speed, "second arm speed", $"{buster.Velocity} vs {speed}");
                    bool visible = (sample[address + 14] & 128) != 0;
                    Check(buster.Visible == visible, "second arm visibility", $"{address:X4} {buster.Visible} vs {visible}");
                    // A flight leaving the viewport clears +0E on the last
                    // visit but still has a live slot and a valid pattern.
                    if (visible || sample[address + 1] == 8)
                        Check(shot.HitboxAddress == Word(address + 0x20) && shot.AnimationScript == Word(address + 0x14) &&
                            shot.AnimationRemaining == sample[address + 0x13] && shot.AnimationFlags == sample[address + 15] &&
                            shot.AnimationFrame == (sample[address + 0x17] & 127), "second arm pose", $"{shot}");
                    else
                        Check(shot.State == 0 && shot.Substate == 0 && shot.AnimationScript == 0,
                            "second arm reservation", $"{shot}");
                    continue;
                }
                if (weapon is not X3ArmOrbWeapon orb)
                {
                    Check(false, "arm actor", weapon.GetType().Name);
                    continue;
                }
                var state = orb.OriginalState;
                int variant = state.Variant;
                Check(address == 0x10D8 + (variant == 0 ? 0 : 4 - variant) * 64 &&
                    sample[address + 10] == 0x1D && sample[address + 11] == variant,
                    "arm slot", $"{address:X4} variant {variant}");
                Check(orb.Velocity == speed, "arm speed", $"{address:X4} {orb.Velocity} vs {speed}");
                Check(state.Routine == sample[address + 1] && state.State == sample[address + 2] &&
                    state.Substate == sample[address + 3] && state.RenderClass == sample[address + 0x12] &&
                    state.Sheet == sample[address + 0x16] && (state.DamageFlags == 0) == (sample[address + 0x30] == 0),
                    "arm state", $"{address:X4} {state}");
                // The carrier supplies collision and acceleration. Only its orbiters advance a pattern.
                if (variant == 0)
                    Check(state.AccelerationTimer == sample[address + 0x38], "core timer", $"{state.AccelerationTimer}");
                else
                    Check(state.PatternIndex == sample[address + 0x37] && state.PatternTimer == sample[address + 0x38] &&
                        state.AnimationRemaining == sample[address + 0x13] && state.AnimationScript == Word(address + 0x14) &&
                        state.AnimationFrame == (sample[address + 0x17] & 127) && state.AnimationFlags == sample[address + 15],
                        "orb pose", $"{address:X4} {state}");
            }
        }

        void CheckWheel(Weapon[] active)
        {
            int count = sample[0xA0D];
            Check(active.Length == count && count == (frame < 281 ? 1 : 9), "weapon count", $"{active.Length} vs {count}");
            var seen = new HashSet<int>();
            foreach (var weapon in active)
            {
                if (weapon is not X2SpinWheelWeapon { Charged: true } wheel)
                {
                    Check(false, "weapon actor", weapon.GetType().Name);
                    continue;
                }
                int address = ShotAddress(wheel);
                int fragment = wheel.FragmentNumber;
                var actual = wheel.ChargedState;
                if (!seen.Add(address) || address != 0x10D8 + (fragment == 0 ? 0 : 9 - fragment) * 64 ||
                    sample[address] != 1 || sample[address + 10] != 0x13 || sample[address + 11] != fragment)
                {
                    Check(false, "weapon slot", $"fragment {fragment} in {address:X4}");
                    continue;
                }
                int expectedX = (Word(address + 5) << 8) | sample[address + 4];
                int expectedY = (Word(address + 8) << 8) | sample[address + 7];
                Check(actual.X == expectedX && actual.Y == expectedY && wheel.Origin ==
                    new Vector(FixedSingle.FromSubpixels(expectedX), FixedSingle.FromSubpixels(expectedY)),
                    "wheel position", $"{address:X4} ({actual.X},{actual.Y}) vs ({expectedX},{expectedY})");
                Check(actual.Vx == (short)Word(address + 0x1A) && actual.Vy == (short)Word(address + 0x1C),
                    "wheel velocity", $"{address:X4} ({actual.Vx},{actual.Vy})");
                Check(actual.Alive && actual.Fragment == fragment && actual.Routine == sample[address + 1] &&
                    actual.Phase == sample[address + 3] && actual.CanDamage == (sample[address + 0x30] == 0),
                    "wheel controller", $"{address:X4} {actual}");
                int image = sample[address + 0x17] & 127;
                Check(actual.Script == Word(address + 0x14) && actual.Remaining == sample[address + 0x13] &&
                    actual.Visible == ((sample[address + 14] & 128) != 0) && wheel.Visible == actual.Visible &&
                    wheel.CurrentAnimation.CurrentFrame == image, "wheel pose", $"{address:X4} {actual}, frame {wheel.CurrentAnimation.CurrentFrame} vs {image}");
            }
        }

        // Compare the initial hold through movement. No later sample is
        // supplied to the player, camera, palette or animation controllers.
        for (; frame < samples && frame <= movie.FrameCount; frame++)
        {
            bool previousFreeze = engine.Freezing;
            byte previousTask = sample[0x9CB];
            scene.ReadExactly(sample);
            bool released = (Word(0xA0E) & 0x4000) == 0;
            if (frame > 0)
            {
                long before = engine.FrameCounter;
                BaseEngine.RunSingleFrame();
                bool held = previousTask == sample[0x9CB];
                Check(engine.Demo.TaskHeld == held && engine.FrameCounter == before + (held ? 0 : 1),
                    "task", $"held={engine.Demo.TaskHeld} vs {held}, elapsed={engine.FrameCounter - before}");
            }

            Check(engine.Demo.Position == frame, "input", $"{engine.Demo.Position} vs {frame}");
            var x = engine.Player;
            Check(x.PressingShot == !released, "fire input", $"held={x.PressingShot} vs {Word(0xA0E):X4}");
            var position = new Vector(FixedSingle.FromPixelsAndSubPixels(Word(0x9DD), sample[0x9DC]),
                FixedSingle.FromPixelsAndSubPixels(Word(0x9E0), sample[0x9DF]));
            var velocity = new Vector(FixedSingle.FromSubpixels((short)Word(0x9F2)),
                FixedSingle.FromSubpixels(-(short)Word(0x9F4)));
            var camera = new Vector(Word(0x1E5D), Word(0x1E60));
            var state = (SnesBusterChargeControl.State)charge.GetValue(x)!;
            var expected = new SnesBusterChargeControl.State(sample[0xA2F], sample[0xA30], sample[0xA33],
                sample[0xA32], sample[0xA5A], sample[0xA66], sample[0xA67], start.Game == OriginalGame.X3 ? sample[0xA8F] : (byte)0);
            string? weapon = sample[0xA0B] switch
            {
                0 => null,
                2 when start.Game == OriginalGame.X2 => BaseEngine.CrystalHunterWeaponId,
                8 when start.Game == OriginalGame.X2 => BaseEngine.SpinWheelWeaponId,
                12 when start.Game == OriginalGame.X2 => BaseEngine.StrikeChainWeaponId,
                16 when start.Game == OriginalGame.X2 => BaseEngine.SpeedBurnerWeaponId,
                16 when start.Game == OriginalGame.X3 => BaseEngine.TornadoFangWeaponId,
                _ => throw new InvalidDataException("Unexpected initial weapon.")
            };
            Check(engine.SelectedSpecialWeapon?.Id == weapon, "weapon", $"{engine.SelectedSpecialWeapon?.Id} vs {weapon}");
            Check(state == expected, "charge", $"{state} vs {expected}");
            x.Palette.CopyColors(playerColors);
            for (int c = 1; c < 16; c++)
            {
                // X3's native palette exchanges indices 1 and 13 relative to the X1/X2 atlas.
                int slot = start.Game == OriginalGame.X3 ? c switch { 1 => 13, 13 => 1, _ => c } : c;
                var color = playerColors[slot];
                int bgr = (color.R >> 3) | (color.G >> 3) << 5 | (color.B >> 3) << 10;
                Check(bgr == Word(0x420 + c * 2), "player palette",
                    $"{x.PaletteName} color {c}: {bgr:X4} vs {Word(0x420 + c * 2):X4}");
            }
            var active = engine.Entities.OfType<Weapon>().Where(w => w.Alive && !w.MarkedToRemove).ToArray();
            if (start.Game == OriginalGame.X3)
            {
                if (weapon == BaseEngine.TornadoFangWeaponId)
                    Check(engine.GetWeaponEnergy(weapon) == (Word(0x1FC9) & 0x3FFF), "Tornado Fang energy",
                        $"{engine.GetWeaponEnergy(weapon)} vs {Word(0x1FC9) & 0x3FFF}");
                var firing = (SnesArmFiringControl.State)Arm.GetValue(x)!;
                if (sample[0x9DA] is 0x4E or 0x50)
                {
                    bool second = sample[0x9DA] == 0x50;
                    Check(firing is { Active: true, Air: true } && firing.Second == second && firing.Script == Word(0x9EC) &&
                        firing.Emitted == (sample[second ? 0xA67 : 0xA66] == 0), "arm script", $"{firing}");
                }
                else
                    Check(!firing.Active, "arm recovery", $"{firing}");
                CheckArmShots(active);
                if (heartRoute)
                {
                    Check(engine.Freezing == (sample[0x1F28] != 0), "item hold",
                        $"held={engine.Freezing} vs {sample[0x1F28]}");
                    Check(engine.HealthCapacity == sample[0x1FD2], "capacity",
                        $"{engine.HealthCapacity} vs {sample[0x1FD2]}");
                    var pool = engine.Entities.OfType<SnesObjectPoolController>()
                        .SingleOrDefault(p => p.StartAddress == 0x1518);
                    var heart = engine.Entities.OfType<HeartTank>().SingleOrDefault(h =>
                        (h.Alive || h.Spawning) && !h.MarkedToRemove);
                    bool occupied = sample[0x1518] != 0 && sample[0x1522] == 0x0B;
                    Check((heart != null) == occupied, "heart presence", $"occupied={heart != null} vs {occupied}");
                    if (occupied && heart != null)
                    {
                        Check(pool != null && pool.Pool.TryGetOwnedSlot(heart.Index, out var slot) &&
                            slot.Address == 0x1518, "heart slot", $"expected $1518 for {heart.Index}");
                        var expectedOrigin = new Vector(FixedSingle.FromPixelsAndSubPixels(Word(0x151D), sample[0x151C]),
                            FixedSingle.FromPixelsAndSubPixels(Word(0x1520), sample[0x151F]));
                        Check(heart.Origin == expectedOrigin, "heart position", $"{heart.Origin} vs {expectedOrigin}");
                        if (sample[0x1519] != 0)
                        {
                            Check(heart.Alive && heart.Visible == ((sample[0x1526] & 128) != 0),
                                "heart draw", $"alive={heart.Alive}, visible={heart.Visible} vs {sample[0x1526]:X2}");
                            var speed = new Vector(FixedSingle.FromSubpixels((short)Word(0x1532)),
                                FixedSingle.FromSubpixels(-(short)Word(0x1534)));
                            Check(heart.Velocity == speed, "heart speed", $"{heart.Velocity} vs {speed}");
                            Check(heart.Collected == (sample[0x151A] == 6), "heart contact",
                                $"collected={heart.Collected} vs {sample[0x151A]:X2}");
                        }
                    }
                }
            }
            else
                Check(x.Shooting == released && (active.Length != 0) == released && (sample[0xA55] != 0) == released,
                    "shot", $"shooting={x.Shooting}, {active.Length} active");
            if (start.Game == OriginalGame.X2 && engine.SelectedSpecialWeapon is { Id: BaseEngine.SpinWheelWeaponId } spin)
            {
                int energy = engine.GetWeaponEnergy(spin.Id);
                int expectedEnergy = (Word(0x1FC0) & 0x3FFF) * spin.EnergyUnitsPerPoint / 256;
                Check(energy == expectedEnergy, "energy", $"{energy} vs {expectedEnergy}");
            }
            if (start.Game == OriginalGame.X2 && released)
                CheckWheel(active);
            Check(x.Origin == position, "position", $"{x.Origin} vs {position}");
            Check(x.Velocity == velocity, "velocity", $"{x.Velocity} vs {velocity}");
            Check(engine.Camera.LeftTop == camera, "camera", $"{engine.Camera.LeftTop} vs {camera}");
            var facing = x.Direction;
            if ((x.MovementRequestPresentation ?? (Player.X1RequestPose?)Wall.GetValue(x)) is { } cell &&
                WallSide.Invoke(x, [cell]) is Direction side)
            {
                // The second and third cells in the shared row already face away from the wall.
                facing = cell.Index == 0 ? side : side.Oposite();
            }
            Check(facing == ((sample[0x9E9] & 64) == 0 ? Direction.LEFT : Direction.RIGHT)
                && x.Health == (sample[0x9FF] & 127), "player", $"{x.State} {facing} {x.Health}");
            bool controller = sample[0x9DA] switch
            {
                0 => x.Standing && sample[0x9DB] == 2,
                2 => x.PreWalking,
                4 => x.WalkingOnly,
                6 => x.State is PlayerState.JUMP or PlayerState.GOING_UP,
                8 => x.Falling,
                0x10 => x.WallJumping && sample[0x9DB] == (x.WallJumpAge == 1 ? 0 : x.WallJumpAge < 6 ? 2 : 4),
                0x12 => x.WallSliding && ((sample[0x9DB] == 0) == (Wall.GetValue(x) == null)),
                0x14 => x.Dashing,
                0x18 => heartRoute && previousFreeze && x.Falling && sample[0x9DB] == 0,
                0x20 => x.PostDashing,
                0x4E => x.Falling && sample[0x9DB] == 2 && ((SnesArmFiringControl.State)Arm.GetValue(x)!).Active,
                0x50 => x.Falling && ((SnesArmFiringControl.State)Arm.GetValue(x)!) is { Active: true, Second: true } shot &&
                    sample[0x9DB] == (shot.PendingSelector == 0 ? 2 : 0),
                0x54 => x.AirDashing,
                0x56 => x.RecoveringAirDash,
                _ => false
            };
            Check(controller, "controller", $"{x.State} vs {sample[0x9DA]:X2}/{sample[0x9DB]:X2}");
            if (sample[0x9DA] != 0)
            {
                var movement = MovementPose(x);
                Check(movement.Image == (sample[0x9EF] & 127), "movement pose",
                    $"{x.State} image {movement.Image} vs {sample[0x9EF] & 127}");
                if (movement.Ticks is int remaining)
                    Check(remaining == sample[0x9EB], "movement clock", $"{remaining} vs {sample[0x9EB]}");
                continue;
            }
            int shown = x.CurrentAnimation.CurrentFrame;
            int end = Word(0x9EC) switch
            {
                0xA4D1 or 0xCEBD => 80,
                0xCEC0 => 84,
                0xCEC3 => 92,
                0xCEC6 => 96,
                0xCEC9 => 144,
                0xCECC => 148,
                0xCECF => 152,
                0xCED2 => 156,
                0xCED5 => 160,
                0xCED8 => 164,
                _ => throw new InvalidDataException("Unexpected idle cursor.")
            };
            Check(shown == end - sample[0x9EB], "idle clock", $"{shown} vs {end - sample[0x9EB]}");
            int image = shown switch
            {
                < 80 or >= 96 and < 144 or >= 156 and < 160 => 0,
                >= 84 and < 92 or >= 148 and < 152 or >= 164 and < 168 => 2,
                _ => 1
            };
            Check(x.CurrentAnimationName == "Stand" && image == (sample[0x9EF] & 127),
                "pose", $"{x.CurrentAnimationName} {shown} (image {image}) vs {sample[0x9EF] & 127}");
        }
        if (start.Game == OriginalGame.X2)
            Check(engine.Demo.Mode == DemoMode.Completed, "end", $"expected prefix completion, got {engine.Demo.Mode}");
        if (frame != samples || mismatches.Count != 0)
            throw new InvalidDataException($"Compared {frame}/{samples} samples. " + string.Join(" | ", mismatches.Values));
        Console.WriteLine($"Matched {frame} initial snapshots including charge, weapon, palette, pose, HP, motion and camera.");
        return 0;
    }
}
