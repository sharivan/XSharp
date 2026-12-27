using System.Buffers.Binary;
using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using InputKeys = XSharp.Engine.Keys;

internal static class HeldChargeMovieSmoke
{
    private static PropertyInfo PlayerProperty(string name) =>
        typeof(Player).GetProperty(name, BindingFlags.Instance | BindingFlags.NonPublic) ??
            throw new MissingMemberException(nameof(Player), name);

    // Read the presentation chosen by the renderer independently of the
    // controller. On a request tick they deliberately disagree.
    private static readonly PropertyInfo Air = PlayerProperty("AirPresentation");
    private static readonly PropertyInfo Wall = PlayerProperty("WallSlidePresentation");
    private static readonly MethodInfo WallSide = typeof(Player)
        .GetMethod("WallAtlasDirection", BindingFlags.Instance | BindingFlags.NonPublic)!;
    private static readonly PropertyInfo Walk = PlayerProperty("WalkingPresentationIndex");
    private static readonly PropertyInfo WalkTimer = PlayerProperty("WalkingPresentationTicks");
    private static readonly PropertyInfo Arm = PlayerProperty("NativeArmFiringState");
    private static readonly PropertyInfo AirDash = PlayerProperty("ArmorAirDashState");
    private static readonly PropertyInfo Command = PlayerProperty("CommandDashSnapshot");
    private static readonly PropertyInfo Parser = Command.PropertyType.GetProperty("Parser")!;
    private static readonly PropertyInfo CommandActive = Command.PropertyType.GetProperty("Active")!;
    private static readonly PropertyInfo CommandUpward = Command.PropertyType.GetProperty("Upward")!;
    private static readonly PropertyInfo CommandStarted = Command.PropertyType.GetProperty("Started")!;
    private static readonly FieldInfo AirSpeed = typeof(Player)
        .GetField("baseHSpeed", BindingFlags.Instance | BindingFlags.NonPublic)!;
    private static readonly PropertyInfo ArmRequest = PlayerProperty("PendingX3ArmRequest");
    private static readonly FieldInfo ShotAge = typeof(Player)
        .GetField("shotFrameCounter", BindingFlags.Instance | BindingFlags.NonPublic)!;
    private static readonly MethodInfo ArmorPose = typeof(Player)
        .GetMethod("TryGetNativeArmorPose", BindingFlags.Instance | BindingFlags.NonPublic)!;
    private static readonly PropertyInfo ArmorImage = ArmorPose.GetParameters()[0].ParameterType
        .GetElementType()!.GetProperty("Image")!;
    private static readonly PropertyInfo ArmorUpward = ArmorImage.DeclaringType!.GetProperty("Upward")!;

    private static InputKeys X3ActionKeys(int pad) =>
        ((pad & 0x0800) != 0 ? InputKeys.UP : 0) | ((pad & 0x0400) != 0 ? InputKeys.DOWN : 0) |
        ((pad & 0x0200) != 0 ? InputKeys.LEFT : 0) | ((pad & 0x0100) != 0 ? InputKeys.RIGHT : 0) |
        ((pad & 0x8000) != 0 ? InputKeys.JUMP : 0) | ((pad & 0x4000) != 0 ? InputKeys.SHOT : 0) |
        ((pad & 0x0080) != 0 ? InputKeys.DASH : 0);

    private static bool IsAirDash(byte action) => action is 0x54 or 0x56 or 0x68 or 0x6A;

    internal static (int Image, int? Ticks)? MovementPose(Player x, out bool upward)
    {
        upward = false;
        object?[] args = [null];
        if ((bool)ArmorPose.Invoke(x, args)!)
        {
            var firing = (SnesArmFiringControl.State)Arm.GetValue(x)!;
            upward = (bool)ArmorUpward.GetValue(args[0])!;
            return ((byte)ArmorImage.GetValue(args[0])!, firing.Active ? firing.Remaining : null);
        }
        if (x.HorizontalDashPresentation is { } dash)
            return (dash.Image, dash.Ticks);
        if ((x.MovementRequestPresentation ?? (Player.X1RequestPose?)Wall.GetValue(x)) is { } request)
            return (request.Image, null);
        if (Air.GetValue(x) is Player.X1AirPose air)
            return (air.Image, air.Ticks);
        if (Walk.GetValue(x) is int index && WalkTimer.GetValue(x) is byte ticks)
        {
            ReadOnlySpan<int> offsets = [0, 1, 3, 6, 9, 12, 14, 16, 19, 22];
            int cell = offsets.IndexOf(index);
            if (cell >= 0 && x.CurrentAnimationName is "Walking" or "ShootWalking")
                return ((x.CurrentAnimationName == "ShootWalking" ? 0x0D : 3) + cell, ticks);
        }
        if (x.CurrentAnimationName == "PreWalking")
            return (0x51, null);
        return null;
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
        bool neonRoute = start.Game == OriginalGame.X3 && Word(0x9EC) == 0xCEC9;
        bool climbRoute = start.Game == OriginalGame.X3 && Word(0x9EC) == 0xCEBD;
        bool checkRandom = heartRoute || neonRoute || climbRoute;
        int samples = Word(0x9EC) switch
        {
            0xA4D1 => 283, // Moth, through the first eight fragments and the following task hold
            0xCEC3 => 482, // Catfish, complete Heart Tank input stream plus the initial snapshot
            0xCEBD => 1364, // Catfish, complete climb through the body capsule dialogue and return to idle
            0xCEC9 => 702, // Catfish, complete Neons input stream plus the initial snapshot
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

        (int Address, SnesObjectPoolController Controller) ShotSlot(Weapon weapon)
        {
            foreach (var controller in engine.Entities.OfType<SnesObjectPoolController>())
                if (controller.StartAddress == 0x10D8 && controller.Pool.TryGetOwnedSlot(weapon.Index, out var slot))
                    return (slot.Address, controller);
            throw new InvalidDataException($"Missing weapon slot for {weapon.Index} at {frame}.");
        }

        void CheckImportedGunners()
        {
            var guns = engine.Entities.OfType<XSharp.Enemies.X3.HeadGunner>()
                .Where(g => (g.Alive || g.Spawning) && !g.MarkedToRemove).ToArray();
            var pool = engine.Entities.OfType<SnesObjectPoolController>()
                .SingleOrDefault(p => p.StartAddress == 0x0D18)?.Pool;
            int count = 0;
            for (int address = 0x0D18; address < 0x10D8; address += 64)
            {
                if (sample[address] != 1 || sample[address + 10] != 0x18) continue;
                count++;
                var gun = guns.SingleOrDefault(g => pool != null && pool.TryGetOwnedSlot(g.Index, out var slot) &&
                    slot.Address == address);
                if (gun == null)
                {
                    Check(false, "gunner owner", $"{address:X4}");
                    continue;
                }
                var origin = new Vector(FixedSingle.FromPixelsAndSubPixels(Word(address + 5), sample[address + 4]),
                    FixedSingle.FromPixelsAndSubPixels(Word(address + 8), sample[address + 7]));
                bool retiring = sample[address + 1] == 4;
                Check(gun.Alive && !gun.Spawning && gun.Origin == origin &&
                    gun.Direction == ((sample[address + 0x11] & 64) == 0 ? Direction.LEFT : Direction.RIGHT) &&
                    gun.Health == sample[address + 0x27] && gun.ContactDamage == sample[address + 0x26],
                    "gunner body", $"{address:X4} {gun.Origin} {gun.Direction}, HP={gun.Health}");
                Check(((IX3WeaponTarget)gun).Submitted == (sample[address + 14] != 0) &&
                    (retiring ? !gun.Visible && !gun.CheckTouchingEntities : gun.ActionCode == sample[address + 2]) &&
                    gun.AttackTicks == sample[address + 0x35] && gun.RemainingRounds == sample[address + 0x37] &&
                    gun.AnimationFrame == (sample[address + 0x17] & 127) && gun.AnimationTicks == sample[address + 0x13],
                    "gunner control", $"{address:X4} action={gun.ActionCode}, attack={gun.AttackTicks}, " +
                    $"pose={gun.AnimationFrame}/{gun.AnimationTicks}, submitted={((IX3WeaponTarget)gun).Submitted}");
            }
            Check(guns.Length == count, "gunner count", $"{guns.Length} vs {count}");
        }

        void CheckEnemyAmmo()
        {
            var drops = engine.Entities.OfType<BigAmmoRecover>()
                .Where(d => (d.Alive || d.Spawning) && !d.MarkedToRemove).ToArray();
            var pool = engine.Entities.OfType<SnesObjectPoolController>()
                .SingleOrDefault(p => p.StartAddress == 0x1518)?.Pool;
            int count = 0;
            for (int address = 0x1518; address < 0x1818; address += 48)
            {
                if (sample[address + 10] != 1 || sample[address + 11] != 0) continue;
                if (sample[address] == 0)
                {
                    // This unused slot bridges the end of Neons and the next
                    // recording's Heart Tank allocation. Retained fields only.
                    ReadOnlySpan<byte> vacant = pool == null ? default : pool.VacantRecord((address - 0x1518) / 48);
                    Check(vacant.Length == 48 && vacant.Slice(4, 6).SequenceEqual(sample.AsSpan(address + 4, 6)) &&
                        vacant.Slice(26, 4).SequenceEqual(sample.AsSpan(address + 26, 4)) &&
                        vacant[0x27] == sample[address + 0x27] && vacant[0x2B] == sample[address + 0x2B],
                        "ammo residue", $"{address:X4} expected Y+{sample[address + 7]:X2}, VY={Word(address + 28):X4}");
                    continue;
                }
                count++;
                var drop = drops.SingleOrDefault(d => pool != null && pool.TryGetOwnedSlot(d.Index, out var slot) &&
                    slot.Address == address);
                if (drop == null)
                {
                    Check(false, "ammo slot", $"{address:X4}");
                    continue;
                }
                var origin = new Vector(FixedSingle.FromPixelsAndSubPixels(Word(address + 5), sample[address + 4]),
                    FixedSingle.FromPixelsAndSubPixels(Word(address + 8), sample[address + 7]));
                var velocity = new Vector(FixedSingle.FromSubpixels((short)Word(address + 26)),
                    FixedSingle.FromSubpixels(-(short)Word(address + 28)));
                Check(drop.Origin == origin && drop.Velocity == velocity, "ammo motion",
                    $"{address:X4} {drop.Origin}/{drop.Velocity} vs {origin}/{velocity}");
                bool pending = sample[address + 1] == 0;
                Check(drop.Spawning == pending && drop.Collected == (sample[address + 2] == 6) &&
                    drop.Visible == ((sample[address + 14] & 128) != 0), "ammo state",
                    $"{address:X4} pending={drop.Spawning}, collected={drop.Collected}, visible={drop.Visible}");
                if (pending || drop.Spawning) continue;
                // The native four-entry script and the host sequence both hold each image for two ticks.
                int entry = (Word(address + 0x14) - 0x8554) / 3;
                int cursor = 2 * entry + 2 - sample[address + 0x13];
                Check(drop.CurrentAnimation.CurrentFrame == cursor, "ammo pulse",
                    $"{address:X4} {drop.CurrentAnimation.CurrentFrame} vs {cursor}");
            }
            Check(drops.Length == count, "ammo count", $"{drops.Length} vs {count}");
        }

        void CheckX3Shots(Weapon[] active)
        {
            int count = sample[0xA0D];
            int charged = active.Count(w => w is X3ArmOrbWeapon or NativeX3Buster { WeaponId: 1 or 3 });
            Check(active.Length == count && sample[0xA55] == charged,
                "buster counts", $"{active.Length}/{charged} vs {count}/{sample[0xA55]}");
            var seen = new HashSet<int>();
            foreach (var weapon in active)
            {
                var (address, slots) = ShotSlot(weapon);
                Check(seen.Add(address) && sample[address] == 1, "arm occupancy", $"{address:X4}");
                var origin = new Vector(FixedSingle.FromPixelsAndSubPixels(Word(address + 5), sample[address + 4]),
                    FixedSingle.FromPixelsAndSubPixels(Word(address + 8), sample[address + 7]));
                var speed = new Vector(FixedSingle.FromSubpixels((short)Word(address + 26)),
                    FixedSingle.FromSubpixels(-(short)Word(address + 28)));
                Check(weapon.Origin == origin, "arm position", $"{address:X4} {weapon.Origin} vs {origin}");
                if (weapon is NativeX3Buster buster)
                {
                    var shot = buster.OriginalState;
                    Check(shot.Id is 0 or 1 or 3 or 6 && sample[address + 10] == shot.Id &&
                        shot.Routine == sample[address + 1] && shot.State == sample[address + 2] &&
                        shot.Substate == sample[address + 3] && shot.CanDamage == (sample[address + 0x30] == 0),
                        "buster state", $"{address:X4} {shot}");
                    // Only the full shot keeps its predecessor's velocity until flight.
                    if (shot.Id is 0 or 1 or 6 || sample[address + 2] == 2 && sample[address + 3] == 1)
                        Check(buster.Velocity == speed, "buster speed", $"{buster.Velocity} vs {speed}");
                    bool visible = (sample[address + 14] & 128) != 0;
                    Check(buster.Visible == visible, "buster visibility", $"{address:X4} {buster.Visible} vs {visible}");
                    // $01:8974 draws selector zero on reservation. The slot still
                    // holds its preceding hitbox until $01:8A49 on the next visit.
                    int hitbox = shot.Id == 1 && shot.State == 0 && shot.Substate == 0
                        ? slots.Pool.ReadRetainedWord(weapon.Index, 0x20) : shot.HitboxAddress;
                    // A flight leaving the viewport clears +0E on the last
                    // visit but still has a live slot and a valid pattern.
                    if (visible || sample[address + 1] == 8)
                        Check(hitbox == Word(address + 0x20) && shot.AnimationScript == Word(address + 0x14) &&
                            shot.AnimationRemaining == sample[address + 0x13] && shot.AnimationFlags == sample[address + 15] &&
                            shot.AnimationFrame == (sample[address + 0x17] & 127), "buster pose", $"{shot}, +20={hitbox:X4} vs {Word(address + 0x20):X4}");
                    else
                        Check(shot.State == 0 && shot.Substate == 0 && shot.AnimationScript == 0,
                            "buster reservation", $"{shot}");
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
            // A second shot can reserve the adjacent slot while the first still shows its impact.
            for (int address = 0x10D8; address < 0x1318; address += 0x40)
                Check(seen.Contains(address) == (sample[address] != 0), "weapon slots", $"{address:X4}");
        }

        void CheckX3AirInput(Player x, byte previousAction, bool previousShot, SnesArmFiringControl.State firing)
        {
            const InputKeys mask = InputKeys.MOVEMENT_KEYS | InputKeys.DASH | InputKeys.JUMP | InputKeys.SHOT;
            var held = X3ActionKeys(Word(0xA0E));
            var pressed = X3ActionKeys(Word(0xA12));
            Check(x.PhysicalKeys == movie[frame - 1] && (x.Keys & mask) == held &&
                (x.Keys & ~x.LastKeys & mask) == pressed, "air input",
                $"{x.PhysicalKeys}, {x.Keys & mask}/{x.Keys & ~x.LastKeys & mask} vs {movie[frame - 1]}, {held}/{pressed}");
            var command = Command.GetValue(x)!;
            var parser = (CommandDashControl.State)Parser.GetValue(command)!;
            var direction = sample[0xA2C] == 2 ? X3ActionKeys(sample[0xA2B] << 8) : InputKeys.NONE;
            Check(parser.Direction == direction && parser.Remaining == sample[0xA29], "command window",
                $"{parser} vs {direction}/{sample[0xA29]}");

            byte action = sample[0x9DA];
            if (action == 0x6A && sample[0x9DB] == 1 || action == 8 && previousAction == 0x6A)
            {
                // $04:8BCA decrements +4E before testing horizontal steering.
                // The exit tick keeps the current cell without advancing it.
                var recovery = (ArmorAirDashControl.State)AirDash.GetValue(x)!;
                int age = (action == 8 ? 7 : 8) - recovery.RecoveryRemaining;
                Check(recovery.Upward && recovery.RecoveryRemaining == sample[0xA26] &&
                    age is >= 0 and <= 7 && Word(0x9EC) == 0xD25F + 3 * (age / 3) && sample[0x9EB] == 3 - age % 3,
                    "upward recovery", $"{recovery} vs {Word(0x9EC):X4}/{sample[0x9EB]}, +4E={sample[0xA26]}");
            }
            if (IsAirDash(action))
            {
                var dash = (ArmorAirDashControl.State)AirDash.GetValue(x)!;
                bool upward = action is 0x68 or 0x6A;
                bool active = action is 0x54 or 0x68;
                Check(dash.Upward == upward && dash.Initialized == (sample[0x9DB] == 1) &&
                    dash.Timer == sample[0xA2A], "air dash", $"{dash} vs {action:X2}/{sample[0x9DB]} timer {sample[0xA2A]}");
                if (active)
                {
                    // +7E bit 6 distinguishes a button dash from a matching second direction edge.
                    bool tapped = (sample[0xA56] & 0x40) == 0;
                    Check((bool)CommandActive.GetValue(command)! == tapped &&
                        (bool)CommandUpward.GetValue(command)! == (tapped && upward) &&
                        (bool)CommandStarted.GetValue(command)! == (tapped && previousAction != action),
                        "dash origin", $"{command} vs tapped={tapped}, upward={upward}");
                    if (upward)
                        Check(Word(0x9EC) == 0xD248 + 3 * dash.AnimationEntry && dash.AnimationRemaining == sample[0x9EB],
                            "upward dash script", $"{dash.AnimationEntry}/{dash.AnimationRemaining} vs {Word(0x9EC):X4}/{sample[0x9EB]}");
                }
            }
            else if (action is 0x4E or 0x50 && sample[0x9DB] == 0 && IsAirDash(previousAction))
            {
                // The first shot consumes a Y release, the stored shot a new Y press.
                // Both carry B's fresh edge into the deferred air selector.
                bool second = action == 0x50;
                Check(x.PressedJump && (second ? x.PressedShot : previousShot && !x.PressingShot) &&
                    firing.UpwardDash == (previousAction is 0x68 or 0x6A) &&
                    firing.PendingSelector == (second ? 73 : 67) + (sample[0x9E7] & 7) &&
                    Word(0x9F4) == 0x553 && (FixedSingle)AirSpeed.GetValue(x)! == FixedSingle.FromSubpixels(Word(0xA34)),
                    "Neon jump", $"{firing}, jump={x.PressedJump}, shot={x.PressingShot}, air speed={AirSpeed.GetValue(x)}");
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
                int address = ShotSlot(wheel).Address;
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
            byte previousAction = sample[0x9DA];
            bool previousGunTimer = sample[0xA28] != 0xFF;
            bool previousShot = (Word(0xA0E) & 0x4000) != 0;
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

            if (checkRandom)
                Check(engine.RNG.Value == Word(0x9D6), "RNG", $"{engine.RNG.Value:X4} vs {Word(0x9D6):X4}");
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
                Check(x.X3TaskCounter == sample[0x9CB] && x.X3LogicCounter == sample[0x9CC], "clocks",
                    $"{x.X3TaskCounter:X2}/{x.X3LogicCounter:X2} vs {sample[0x9CB]:X2}/{sample[0x9CC]:X2}");
                LevelAnimationSmoke.CheckCatfishDashDust(engine, sample, frame);
                LevelAnimationSmoke.CheckCatfishGroundSpark(engine, sample, frame);
                LevelAnimationSmoke.CheckCatfishWallKickFlash(engine, sample, frame);
                LevelAnimationSmoke.CheckCatfishMovementDust(engine, sample, frame);
                LevelAnimationSmoke.CheckCatfishLifts(engine, sample, frame);
                if (neonRoute)
                {
                    CheckImportedGunners();
                    LevelAnimationSmoke.CheckCatfishNeonEnemies(engine, sample, frame);
                }
                if (neonRoute || heartRoute) CheckEnemyAmmo();
                // +$50 belongs to ordinary firing poses. A stored arm script
                // has its own clock, so compare from activation through expiry.
                if (sample[0xA28] != 0xFF || previousGunTimer)
                {
                    int ticks = x.Shooting ? Consts.SHOT_DURATION - (int)ShotAge.GetValue(x)! : 0xFF;
                    Check(ticks == sample[0xA28], "gun timer", $"{ticks} vs {sample[0xA28]}");
                }
                if (sample[0x9DA] is 0 or 0x56 or 0x6A ||
                    sample[0x9DA] == 8 && previousAction is 0x56 or 0x6A)
                    Check(x.WalkingResumeUpdatesRemaining == sample[0xA27], "walk resume",
                        $"{x.WalkingResumeUpdatesRemaining} vs {sample[0xA27]}");
                // A pickup can refill a non-selected weapon instantly.
                if ((Word(0x1FC9) & 0x4000) != 0)
                    Check(engine.GetWeaponEnergy(BaseEngine.TornadoFangWeaponId) == (Word(0x1FC9) & 0x3FFF), "Tornado Fang energy",
                        $"{engine.GetWeaponEnergy(BaseEngine.TornadoFangWeaponId)} vs {Word(0x1FC9) & 0x3FFF}");
                var firing = (SnesArmFiringControl.State)Arm.GetValue(x)!;
                if (frame > 0 && !engine.Demo.TaskHeld && !previousFreeze &&
                    (sample[0x9DA] is 6 or 8 or 0x4E or 0x50 || IsAirDash(sample[0x9DA])))
                    CheckX3AirInput(x, previousAction, previousShot, firing);
                if (sample[0x9DA] is 0x4E or 0x50)
                {
                    bool second = sample[0x9DA] == 0x50;
                    Check(firing is { Active: true, Air: true } && firing.Second == second && firing.Script == Word(0x9EC) &&
                        firing.Emitted == (sample[second ? 0xA67 : 0xA66] == 0), "arm script", $"{firing}");
                }
                else
                    Check(!firing.Active, "arm recovery", $"{firing}");
                var request = (byte)ArmRequest.GetValue(x)!;
                Check(request == sample[0xA31], "stock request", $"{request} vs {sample[0xA31]}");
                CheckX3Shots(active);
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
            // Walking to idle holds the outgoing walk cell for $00/00.
            // The idle animation itself starts on the next visit.
            bool idleRequest = start.Game == OriginalGame.X3 && sample[0x9DA] == 0 && sample[0x9DB] == 0;
            bool controller = sample[0x9DA] switch
            {
                0 when idleRequest => x.Standing && x.MovementRequestPresentation != null,
                0 => x.Standing && sample[0x9DB] == 2,
                2 => x.PreWalking,
                4 => x.WalkingOnly,
                6 => x.State is PlayerState.JUMP or PlayerState.GOING_UP,
                8 => x.Falling,
                0x10 => x.WallJumping && sample[0x9DB] == (x.WallJumpAge == 1 ? 0 : x.WallJumpAge < 6 ? 2 : 4),
                0x12 => x.WallSliding && ((sample[0x9DB] == 0) == (Wall.GetValue(x) == null)),
                0x14 => x.Dashing,
                0x18 => heartRoute && previousFreeze && x.Falling && sample[0x9DB] == 0,
                0x1E => climbRoute && sample[0x9DB] == 4 && x.Standing,
                0x20 => x.PostDashing,
                0x4E or 0x50 => x.Falling && ((SnesArmFiringControl.State)Arm.GetValue(x)!) is { Active: true, Air: true } shot &&
                    shot.Second == (sample[0x9DA] == 0x50) && sample[0x9DB] == (shot.PendingSelector == 0 ? 2 : 0),
                0x54 or 0x68 => x.AirDashing,
                0x56 or 0x6A => x.RecoveringAirDash,
                _ => false
            };
            Check(controller, "controller", $"{x.State} vs {sample[0x9DA]:X2}/{sample[0x9DB]:X2}");
            if (climbRoute && sample[0x9DA] == 0x1E)
            {
                // The capsule owns a separate idle script during the dialogue.
                // Its release is requested after the last grounded player visit.
                var capsule = engine.Entities.OfType<ArmorCapsule>().SingleOrDefault(c =>
                    c.Alive && !c.MarkedToRemove && c.Game == OriginalGame.X3 &&
                    c.Sequence == X3CapsuleSequence.Body && c.ControlsPlayer(x));
                Check(capsule?.WaitState is { Animation: 0, Phase: X3PlayerWaitControl.Phase.Grounded or
                    X3PlayerWaitControl.Phase.Releasing } wait && wait.Remaining == sample[0x9EB] &&
                    Word(0x9EC) == 0xCEBD + 3 * wait.Entry && capsule.WaitImage == (sample[0x9EF] & 127),
                    "capsule wait", $"{capsule?.WaitState}, image {capsule?.WaitImage} vs {Word(0x9EC):X4}/{sample[0x9EB]} image {sample[0x9EF] & 127}");
                if (!engine.Demo.TaskHeld)
                    Check(x.PhysicalKeys == movie[frame - 1], "capsule input", $"{x.PhysicalKeys} vs {movie[frame - 1]}");
                continue;
            }
            if (sample[0x9DA] != 0 || idleRequest)
            {
                if (MovementPose(x, out bool upward) is not { } movement)
                {
                    // Keep the first differences in every field even if a later
                    // controller diverges into a row with no movement image.
                    Check(false, "unrecognized pose", $"{x.State}/{x.CurrentAnimationName} vs {sample[0x9EF] & 127}");
                    continue;
                }
                if (start.Game == OriginalGame.X3)
                    Check(upward == (sample[0x9EE] is 0x33 or 0x34), "movement sheet",
                        $"upward={upward} vs {sample[0x9EE]:X2}");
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
        Check(engine.Demo.Mode == DemoMode.Completed, "end", $"expected playback completion, got {engine.Demo.Mode}");
        if (frame != samples || mismatches.Count != 0)
            throw new InvalidDataException($"Compared {frame}/{samples} samples. " + string.Join(" | ", mismatches.Values));
        Console.WriteLine($"Matched {frame} initial snapshots including charge, weapon, palette, pose, HP, motion and camera.");
        return 0;
    }
}
