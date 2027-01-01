using System.Buffers.Binary;
using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Parity;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X3FrostSubmissionOrderTests
{
    private sealed class FrostOrderFact : FactAttribute
    {
        public FrostOrderFact()
        {
            if (!File.Exists(MoviePath) || !File.Exists(ClockPath("continuous")) ||
                !File.Exists(ClockPath("visits")) || !File.Exists(ClockPath("pause")) ||
                !File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")))
                Skip = "Set XSHARP_TEST_MOVIES, XSHARP_TEST_X3_CLOCK and XSHARP_TEST_ROM_X3 for the private replay and CPU export.";
        }
    }

    private static string MoviePath => Path.Combine(Environment.GetEnvironmentVariable("XSHARP_TEST_MOVIES") ?? "", "Frost Shield.bk2");
    private static string ClockPath(string part) => Path.Combine(Environment.GetEnvironmentVariable("XSHARP_TEST_X3_CLOCK") ?? "", "Frost Shield", part + ".jsonl");

    // $03:8EB3, then the fixed armor and player, then $03:8EF9.
    // The armor layers are part of XSharp's player sprite in this check.
    private static IEnumerable<ushort> Submissions(byte[] memory)
    {
        for (int group = 0; group < 6; group++)
        {
            if (group == 3 && memory[0x9E6] != 0) yield return 0x09D8;
            for (int n = 0; n < memory[0xE8 + group]; n++)
                yield return BinaryPrimitives.ReadUInt16LittleEndian(memory.AsSpan(0x700 + group * 64 + n * 2));
        }
    }

    private readonly record struct Actor(ushort Slot, Sprite Sprite);

    // Trimmed XSharp animations store a sequence step rather than the
    // sheet's SNES image number. Only map the sequences used by this run.
    private static Cx4SpriteRecord Geometry(Sprite sprite)
    {
        int frame = sprite.CurrentAnimation?.CurrentFrame ?? 0;
        ReadOnlySpan<byte> explosion = [5, 6, 6, 5, 5, 5, 7, 7, 7, 8, 8, 8, 9, 9, 9, 10, 10, 10, 11, 11, 13, 13];
        ReadOnlySpan<byte> health = [7, 8, 8, 9, 9, 8, 8, 7];
        var (sheet, image) = sprite switch
        {
            Player player => (0, (int)player.X3Followers.Arms.Pose.Image!.Value),
            ChargingEffect particles => (0x6F, particles.NativeParticleImage),
            EarthCommanderSprite => (9, frame),
            Crablaster or CrablasterShot or CrablasterShellPiece => (0x20, frame),
            X3FrostShieldWeapon or X3FrostFragment => (0x10, frame),
            X3SmallExplosionEffect => (8, explosion[frame]),
            X3DashDust => (0x17, frame switch { 0 => 3, 4 => 4, 9 => 5, 14 => 6, 17 => 7, 20 => 31,
                _ => throw new InvalidDataException("Unexpected dash dust step.") }),
            X3GroundDashSpark spark => (spark.Sheet, spark.Image),
            BigHealthRecover { CurrentAnimation.Name: "BigHealthRecoverDropping" } => (0x12, 2),
            SmallHealthRecover { CurrentAnimation.Name: "SmallHealthRecoverDropping" } => (0x12, 6),
            SmallHealthRecover { CurrentAnimation.Name: "SmallHealthRecoverIdle" } => (0x12, health[frame]),
            _ => throw new InvalidDataException($"Unreviewed OBJ {sprite.GetType()}.")
        };
        bool right = sprite.Direction == Direction.RIGHT && sprite is not (Item or X3SmallExplosionEffect);
        int flags = (right ? 64 : 0) | (sprite.UpsideDown ? 128 : 0);
        return new((byte)sheet, (byte)image, (byte)flags, (ushort)sprite.Origin.Y.Floor());
    }

    private static IEnumerable<(ushort Slot, Cx4SpriteRecord Record)> Project(Actor[] actors)
    {
        foreach (var (slot, sprite) in actors)
        {
            if (sprite is Player player)
            {
                var armor = player.X3Followers;
                foreach (var part in new[] { armor.Body, armor.Legs, armor.Arms })
                {
                    if (part.Submitted)
                        yield return (part.Address, new(part.Sheet, part.Pose.Image!.Value,
                            (byte)(part.Pose.Attributes & 0xC0), (ushort)part.Pose.Y));
                }
            }
            yield return (slot, Geometry(sprite));
        }
    }

    internal static byte Event(Sprite sprite) => sprite switch
    {
        Player => 0,
        ChargingEffect => 1,
        EarthCommander => 6,
        EarthCommanderRotor rotor => rotor.NativeProjectileId,
        EarthCommanderArc arc => arc.NativeProjectileId,
        Crablaster => 0x11,
        CrablasterShot shot => shot.NativeProjectileId,
        CrablasterShellPiece => 0x2B,
        X3FrostShieldWeapon shield => shield.NativeWeaponIndex,
        X3FrostFragment => 0x37,
        X3SmallExplosionEffect or Item => 2,
        X3DashDust => 0x31,
        X3GroundDashSpark => 0x0B,
        _ => throw new InvalidDataException($"Unreviewed OBJ event {sprite.GetType()}.")
    };

    private static int[] CheckDeviceWork(int sample, byte[] image, BaseEngine game, Actor[] actors, byte[] memory, byte[] ram)
    {
        ushort camera = (ushort)game.Camera.Top.Floor();
        Assert.Equal(camera, BinaryPrimitives.ReadUInt16LittleEndian(memory.AsSpan(0x1E60)));
        // The export precedes both HUD calls. $03:9194 reserves 16
        // entries for life mode zero before the lists reach the CX4.
        Assert.Equal(0, memory[0xE4]);
        Assert.Equal(0, memory[0x1F22]);
        const int reserved = 16;
        // $04:8090 precedes the fixed-slot pass, even while X blinks.
        // This movie has no later Tornado Fang rewrite of the player pose.
        var armor = game.Player.X3Followers;
        void Pose(int address, byte? imageIndex, bool? pending)
        {
            Assert.True(imageIndex.HasValue && pending.HasValue);
            byte value = (byte)(imageIndex.Value | (pending.Value ? 128 : 0));
            Assert.True(memory[address] == value,
                $"Sample {sample} / ${address:X4}. Expected ${memory[address]:X2}, observed ${value:X2}.");
            ram[address] = value;
        }
        Pose(0x09EF, armor.TransferImage, armor.PlayerPending);
        foreach (var part in armor.Active)
            Pose(part.Address + 23, part.Pose.Image, part.Pose.Pending);
        var submitted = Project(actors).ToArray();
        var measured = new Cx4SpriteRecord[submitted.Length];
        for (int index = 0; index < submitted.Length; index++)
        {
            var (slot, actual) = submitted[index];
            measured[index] = new(memory[slot + 22], (byte)(memory[slot + 23] & 127), (byte)(memory[slot + 17] & 0xC0),
                BinaryPrimitives.ReadUInt16LittleEndian(memory.AsSpan(slot + 8)));
            Assert.True(measured[index] == actual, $"Sample {sample} / ${slot:X4}. Expected {measured[index]}, observed {actual}.");
        }
        var work = Cx4SpriteWork.Measure(image, camera, reserved, submitted.Select(item => item.Record).ToArray());
        Assert.Equal(Cx4SpriteWork.Measure(image, camera, reserved, measured), work);
        if (sample is 722 or 733)
            Assert.Equal(sample == 722 ? 7948 : 8899, work.DeviceCycles);

        var queues = actors.Where(item => item.Sprite != game.Player)
            .ToDictionary(item => item.Slot, item => item.Sprite.ReleasedQueue!.Value);
        foreach (var (slot, selector) in queues)
            Assert.True(memory[slot + 18] == selector,
                $"Sample {sample} / ${slot:X4}. Expected selector {memory[slot + 18]}, observed {selector}.");
        ram.AsSpan(0x700, 6 * 64).Clear();
        ram.AsSpan(0xE8, 6).Clear();
        ram[0xE4] = ram[0x9E6] = ram[0xAE8] = ram[0xB08] = ram[0xB28] = 0;
        foreach (var (slot, sprite) in actors)
            ram[slot + 10] = Event(sprite);
        foreach (var (slot, record) in submitted)
        {
            Assert.Equal(memory[slot + 10], ram[slot + 10]);
            if (slot == 0x9D8) ram[0x9E6] = 1;
            else if (slot < 0xB48) ram[slot] = ram[slot + 14] = 1;
            else
            {
                int group = Sprite.ObjectDrawGroup(queues[slot])!.Value;
                int list = group < Sprite.PlayerDrawGroup ? group : group - 1;
                int at = 0x700 + 64 * list + 2 * ram[0xE8 + list]++;
                BinaryPrimitives.WriteUInt16LittleEndian(ram.AsSpan(at), slot);
            }
            BinaryPrimitives.WriteUInt16LittleEndian(ram.AsSpan(slot + 8), record.Y);
            ram[slot + 17] = (byte)((ram[slot + 17] & 63) | record.Flags);
            ram[slot + 22] = record.Group;
            ram[slot + 23] = (byte)((ram[slot + 23] & 128) | record.Frame);
        }
        return submitted.Select(entry => (int)entry.Slot).ToArray();
    }

    private static IEnumerable<Actor> FrontToBack(BaseEngine game, Dictionary<Sprite, BaseEngine.MovieDraw> queues)
    {
        game.ObserveMovieDrawQueues(queues);
        var pools = game.Entities.OfType<SnesObjectPoolController>()
            .Where(p => p.BelongsToGame(OriginalGame.X3) && p.StartAddress is >= 0xB48 and < 0x1D18).ToArray();
        foreach (var (sprite, entry) in queues.OrderByDescending(pair => pair.Value.Order))
        {
            if (!sprite.Alive || !sprite.Visible || entry.Group != "actors") continue;
            if (sprite == game.Player)
            {
                Assert.Equal(0, entry.Layer);
                yield return new(0x09D8, sprite);
                continue;
            }
            foreach (var pool in pools)
            {
                if (!pool.Pool.TryGetOwnedSlot(sprite.Index, out var record)) continue;
                Assert.Equal(0, entry.Layer);
                yield return new(record.Address, sprite);
            }
        }
    }

    [FrostOrderFact]
    public void ManagedActorsMatchTheSixQueuesOnTheWayToTheFirstInterruption()
    {
        byte[] image = File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        var movie = Bk2MovieFile.Read(MoviePath);
        using var stage = new PackagedStage(true);
        stage.LoadMovie(MovieSceneTrace.RequireStartup(movie));
        var game = stage.Game;
        MovieSceneTrace.WaitForStand(game, 1200);
        game.Demo.StartPartialPlayback(movie);
        try
        {
            var queues = new Dictionary<Sprite, BaseEngine.MovieDraw>();
            int emitted = 0;
            X3TaskClockCaptureTests.CheckFrostVideoTasks(movie, image, game, (sample, observed, projection) =>
            {
                game.AdvanceMovieLogic();
                Assert.Equal(sample, game.Demo.Position);
                ushort[] expected = Submissions(observed).ToArray();
                var actors = FrontToBack(game, queues).ToArray();
                ushort[] actual = actors.Select(actor => actor.Slot).ToArray();
                Assert.True(expected.SequenceEqual(actual),
                    $"Sample {sample}. Expected {string.Join(',', expected.Select(slot => slot.ToString("X4")))}. " +
                    $"Observed {string.Join(',', actual.Select(slot => slot.ToString("X4")))}.");
                int[] indices = CheckDeviceWork(sample, image, game, actors, observed, projection);
                emitted += indices.Length;
                return indices;
            });
            Assert.Equal(5220, emitted);
        }
        finally
        {
            game.Demo.StopPlayback();
        }
    }
}

public sealed partial class X3TaskClockCaptureTests
{
    private sealed partial class FrostDisplayState(byte[] initial, SnesBusterChargeControl.State initialCharge)
    {
        private readonly byte[] energies = initial[0x1FBA..0x1FCC];
        private byte[] planes = initial[0x1E58..0x1ED8];
        private int health = initial[0x9FF] & 127;
        private int previousX = Word(initial, 0x9DD), previousY = Word(initial, 0x9E0);

        private static ushort Word(byte[] ram, int at) => BinaryPrimitives.ReadUInt16LittleEndian(ram.AsSpan(at));
        private static void Put(byte[] ram, int at, int value) =>
            BinaryPrimitives.WriteUInt16LittleEndian(ram.AsSpan(at), (ushort)value);

        public int Movements { get; private set; }
        public int Held { get; private set; }

        private readonly ushort table = Word(initial, 0xA09);
        private byte pose = initial[0xA7C];
        private byte selection = initial[0xA0B];

        public int PoseUploads { get; private set; }
        public int WeaponLists { get; private set; }
        public int Packets { get; private set; }
        public int PayloadBytes { get; private set; }

        private int stagePalette = initial[0x1F1A];
        private readonly Dictionary<ushort, int> paletteFrames = new();
        public int FullPalettes { get; private set; }
        public int PartialPalettes { get; private set; }
        public int SimultaneousPalettes { get; private set; }

        // Only the two restored $33 programs are active on this route.
        // The weapon selector makes three partial requests. The NMI
        // handles a coincident full-palette request first and clears both.
        public (byte Palette, ushort Flags) ProjectPalettes(BaseEngine game, byte[] ram, TaskInput row)
        {
            byte previous = (byte)stagePalette;
            int full = 0;
            stagePalette = game.Palette;
            foreach (var cycle in game.Entities.OfType<PaletteAnimation>())
            {
                if (!cycle.Alive || cycle.UseControllerSlot || cycle.CameraEventSlotAddress is < 0x1818 or >= 0x1D18)
                    continue;
                ushort slot = cycle.CameraEventSlotAddress;
                if (paletteFrames.TryGetValue(slot, out int prior) && prior != cycle.AnimationFrame)
                    full++;
                paletteFrames[slot] = cycle.AnimationFrame;
            }
            var charge = game.Player.NativeBusterChargeState;
            bool blink = previousCharge.PaletteLevel != 0 && charge.PaletteLevel != 0 &&
                previousCharge.PaletteIndex != charge.PaletteIndex;
            previousCharge = charge;
            int part = selection != game.X3ChargeSelection ? 3 : blink ? 1 : 0;
            ushort flags = (ushort)(full | part << 8);
            if (previous != stagePalette) full++;
            Assert.True((row.Memory[0x1F1A], row.Memory[0xA1], row.Memory[0xA2]) == (stagePalette, full, part),
                $"Task {row.Sample}. Expected palette {row.Memory[0x1F1A]} / {row.Memory[0xA1]},{row.Memory[0xA2]}, observed {stagePalette} / {full},{part}.");
            ram[0x1F1A] = (byte)stagePalette;
            ram[0xA1] = (byte)full;
            ram[0xA2] = (byte)part;
            if (full != 0) FullPalettes++;
            if (part != 0) PartialPalettes++;
            if (full != 0 && part != 0) SimultaneousPalettes++;
            return (previous, flags);
        }

        public void ProjectUploads(BaseEngine game, byte[] image, byte[] ram, TaskInput row)
        {
            var queue = new X3ObjectUploadQueue();
            var bank06 = image.AsSpan(6 * 0x8000, 0x8000);
            if (selection != game.X3ChargeSelection)
            {
                selection = game.X3ChargeSelection;
                queue.AppendRequest(bank06, (byte)(0x3E + selection));
                WeaponLists++;
            }
            byte next = game.Player.X3Followers.TransferImage!.Value;
            Assert.Equal(Word(row.Memory, 0xA09), table);
            if (new X3PlayerPoseGate((byte)table, (byte)table, next, pose).Requested)
            {
                queue.AppendPose(image.AsSpan(5 * 0x8000, 0x8000), table, next);
                pose = next;
                PoseUploads++;
            }
            foreach (var shield in game.Entities.OfType<X3FrostShieldWeapon>())
            {
                if (!shield.Alive || shield.GraphicsRequest is not byte request) continue;
                queue.AppendRequest(bank06, request);
                WeaponLists++;
            }

            // Start empty. Only the consumer's length words are needed.
            ram.AsSpan(0x500, 256).Clear();
            queue.WriteLengths(ram);
            Assert.True(row.Memory[0xA4] == queue.Cursor,
                $"Task {row.Sample}. Expected upload cursor {row.Memory[0xA4]}, observed {queue.Cursor}.");
            for (int i = 0; i < queue.Cursor; i += 8)
            {
                ushort size = Word(ram, 0x503 + i);
                Assert.Equal(Word(row.Memory, 0x503 + i), size);
                PayloadBytes += size;
                Packets++;
            }
        }

        public CameraInput? Project(BaseEngine game, TaskInput row, byte[] ram, ushort pad, ushort previous)
        {
            int sample = row.Sample;
            Put(ram, 0xA8, pad);
            Put(ram, 0xAA, previous);
            Put(ram, 0xAC, pad & ~previous);
            Assert.Equal(row.Memory[0xA8..0xAE], ram[0xA8..0xAE]);
            var player = game.Player;
            void Assign(int at, int value)
            {
                Assert.True(row.Memory[at] == value, $"Task {sample} / ${at:X4}. Expected {row.Memory[at]}, observed {value}.");
                ram[at] = (byte)value;
            }
            Assign(0x9CB, player.X3TaskCounter);
            Assign(0x9CC, player.X3LogicCounter);
            int hp = player.Health.Floor();
            Assign(0x9FF, hp | (health == hp ? 0 : 128));
            health = hp;
            Assign(0x1FD2, game.HealthCapacity.Floor());
            Assign(0x1F22, 0);
            int selection = game.X3ChargeSelection;
            Assign(0xA0B, selection);
            Assign(0x1F23, selection == 0 ? 6 : 0);
            if (game.SelectedSpecialWeapon is { } weapon)
            {
                int energy = 64 | (game.GetWeaponEnergy(weapon.Id) >> 8);
                Assign(0x1FBA + selection, energy | ((energies[selection] & 127) == energy ? 0 : 128));
                energies[selection] = (byte)energy;
            }

            Assign(0x1F2B, game.Freezing ? 1 : 0);
            Assign(0x1F4F, game.Freezing ? 127 : 0);
            return UpdateCamera(game, row, ram, hp);
        }

        private CameraInput? UpdateCamera(BaseEngine game, TaskInput row, byte[] ram, int hp)
        {
            var player = game.Player;
            int sample = row.Sample;
            // $DA08 skips both cameras on contact. The next accepted
            // visit still uses the player position from before the pickup.
            int x = player.Origin.X.Floor(), y = player.Origin.Y.Floor();
            Put(ram, 0x9DD, x);
            Put(ram, 0x9E0, y);
            Put(ram, 0x9FA, previousX);
            Put(ram, 0x9FC, previousY);
            planes.CopyTo(ram, 0x1E58);
            CameraInput? camera = row.CameraVisit;
            Assert.Equal(game.Freezing, camera == null);
            if (camera != null)
            {
                Assert.Equal((camera.X, camera.Y, camera.PreviousX, camera.PreviousY),
                    ((ushort)x, (ushort)y, (ushort)previousX, (ushort)previousY));
                Assert.True(planes.SequenceEqual(camera.Planes), $"Task {sample}. Camera state changed off the main scan.");
                camera = camera with { X = (ushort)x, Y = (ushort)y, PreviousX = (ushort)previousX,
                    PreviousY = (ushort)previousY, Health = (byte)hp, Planes = planes };
                X3CameraVisitClock.Advance(ram);
                planes = ram[0x1E58..0x1ED8];
                (previousX, previousY) = (x, y);
                Movements++;
            }
            else Held++;
            Assert.Equal((game.Camera.Left.Floor(), game.Camera.Top.Floor()),
                ((int)Word(planes, 5), (int)Word(planes, 8)));
            Assert.Equal(row.Memory[0x1E58..0x1ED8], planes);
            int cursor = X3CameraStripClock.FromOrdinaryScan(ram).QueueBytes;
            Assert.Equal(Word(row.Memory, 0xA6), cursor);
            Put(ram, 0xA6, cursor);
            return camera;
        }
    }

    // Ordinary gameplay after the pause. Supply only the scheduler words
    // and guard bytes read on this route. Every inactive task, optional
    // transfer and secondary controller starts clear and is checked below.
    private static byte[] NormalTask(byte[] initial, TaskInput row, byte video)
    {
        byte[] ram = new byte[8192];
        ram[0x30] = 3;
        ram[0x9CE] = 0xFF;
        ram[0x9CF] = video;
        foreach (int at in new[] { 0x36, 0x37, 0xC3, 0x13C, 0x13D, 0xA56, 0x1FAE })
            ram[at] = initial[at];
        foreach (int at in new[] { 0x30, 0x36, 0x37, 0x40, 0x50, 0x60, 0x70, 0x80, 0xA0, 0xA3, 0xA5, 0xAE,
            0xAF, 0xC3, 0xC4, 0x13C, 0x13D, 0x9CE, 0x9CF, 0x9D0, 0x9D1, 0x9D5, 0xA56, 0x1F36, 0x1F5D,
            0x1F63, 0x1F67, 0x1F69, 0x1F6A, 0x1F6B, 0x1F6C, 0x1FAE })
            Assert.True(row.Memory[at] == ram[at],
                $"Task {row.Sample} / ${at:X4}. Expected {row.Memory[at]}, supplied {ram[at]}.");
        return ram;
    }

    // Carry the pause phase, camera and input through the first interrupted
    // task. The clock still needs measured actor work before the camera.
    // The game only receives the BK2, never a predicted or captured state.
    internal static void CheckFrostVideoTasks(DemoMovie movie, byte[] image, BaseEngine game,
        Func<int, byte[], byte[], int[]> projectActors)
    {
        byte[] initial = movie.BizHawk!.LowRam.ToArray();
        var display = new FrostDisplayState(initial, game.Player.NativeBusterChargeState);
        using var queue = new FrostCommandQueue(game, initial);
        var events = new FrostEventSlots(movie.BizHawk.InitialX3EventLinks.Span);
        // $00:CB35 restores both fixed-slot gates at the end of the
        // saved wait. Snapshot these actors after the return, before
        // the first active dispatch. Neither slot starts visible.
        var armor = game.Player.X3Followers;
        Assert.Equal((0, 0, 1, 1), ((int)initial[0xAF6], (int)initial[0xB36],
            (int)initial[0x1EFB], (int)initial[0x1EFD]));
        for (int n = 0; n <= 12; ++n)
        {
            if (n != 0) game.AdvanceMovieLogic();
            Assert.Equal(n, game.Demo.Position);
            byte gate = n < initial[0x31] ? (byte)0 : (byte)1;
            Assert.Equal((gate, gate), (armor.Arms.Pose.DrawGate, armor.Legs.Pose.DrawGate));
        }
        var actors = new FrostActorWalk(game, image, initial, movie.BizHawk.InitialX3PauseEffects);
        var terrain = new FrostTerrainContacts(game, image);
        var clock = X3PauseReturnTests.AfterPause(image);
        var anchors = Read("Frost Shield", "visits.jsonl").Where(r => r.Sample <= 733).ToDictionary(r => r.Sample);
        ushort Joy(int n) => (ushort)X2OpeningCapture.Joy(movie[n]);
        byte[] bindings = movie.BizHawk.InitialX3ControlBindings.ToArray();
        Assert.Equal(6, bindings.Length);
        display.FinishMenuInput(Joy, bindings);
        int sample = 13;
        int lastResidual = 0, totalResidual = 0;
        int finalCalls = 0, finalFront = 0, finalServices = 0;
        int AdditionalWork() => actors.ArcClocks + actors.MarkerClocks + actors.CrabClocks +
            actors.BreakClocks + actors.LaunchClocks;
        byte video = unchecked((byte)(initial[0x9CF] + sample));
        foreach (var row in Read("Frost Shield", "continuous.jsonl"))
        {
            Assert.Equal(sample, row.Sample);
            byte[] ram = NormalTask(initial, row, video);
            int priorServices = AdditionalWork();
            byte audioCursor = queue.Cursor;
            int[] slots = projectActors(sample, row.Memory, ram);
            queue.Project(row, ram);
            var charge = display.ChargeVisit(game);
            var camera = display.Project(game, row, ram, Joy(sample - 1), Joy(sample - 2));
            if (camera != null) Assert.Null(row.Restricted);
            var sweep = camera?.Sweep ?? row.Restricted;
            Assert.NotNull(sweep);
            sweep = display.ProjectInput(sweep, game, Joy(sample - 1), bindings, row.Memory);
            sweep = actors.Project(camera, sweep, terrain, Joy(sample - 1), row.Memory, ram[0x9FF], audioCursor);
            sweep = display.ProjectPlayer(sweep, game, image, charge);
            sweep = display.ProjectActions(sweep, game, actors, ram);
            sweep = display.ProjectPlayerDispatch(sweep, game, actors);
            var (palette, flags) = display.ProjectPalettes(game, ram, row);
            sweep = actors.ProjectMarkers(sweep, ram, palette, flags);
            if (camera != null) camera = camera with { Sweep = sweep };
            var restricted = row.Restricted == null ? null : sweep;
            display.ProjectUploads(game, image, ram, row);
            Assert.Equal(row.First, Joy(sample));
            Assert.Equal(row.Second, Joy(sample + 1));
            byte[] links = events.Project(game, row, ram);
            var input = row with
            {
                Memory = ram, Links = links, CameraVisit = camera, Restricted = restricted,
                First = Joy(sample), Second = Joy(sample + 1)
            };
            long start = clock.MasterCycles;
            var result = Run(input, clock, image, out int remainder);
            if (remainder != 0) lastResidual = sample;
            totalResidual += remainder;
            // The suffix still uses the companion clock. No unpriced
            // actor work may be supplied in any of these sweeps.
            if (sample >= 664)
            {
                Assert.Equal(0, remainder);
                Assert.Null(sweep.Idle);
                Assert.Null(sweep.Windups);
                Assert.Null(sweep.Recovery);
                finalCalls += sweep.Wrappers!.Calls.Length;
                finalFront += input.Front;
                finalServices += AdditionalWork() - priorServices;
            }
            video = result.Task.NormalHandler.VideoCounter;
            Assert.Equal(slots, result.Records.Select(call => call.Slot));
            Assert.Equal(sample == 733, result.Task.DiscardedPost.HasValue);
            if (anchors.Remove(sample, out var anchor))
            {
                Assert.Equal((anchor.Start, anchor.Next, anchor.Held),
                    (start, clock.MasterCycles, result.Task.DiscardedPost.HasValue));
                var vector = result.Task.Acknowledgement.Interrupt ?? result.Task.NormalInterrupt;
                Assert.Equal((anchor.Pc, anchor.Stack, anchor.Vector - 62),
                    (vector.ResumePc, vector.StackPointer, vector.AcceptedAt));
                var command = result.Command!.Value;
                Assert.Equal((anchor.Pages, anchor.Reads, anchor.Poll + 36),
                    (command.PageReads, command.CommandReads, command.FinalStrobe));
            }
            if (result.Task.DiscardedPost.HasValue) break;
            sample++;
        }
        Assert.Equal((178, 5, 431, 181568), (display.PoseUploads, display.WeaponLists, display.Packets, display.PayloadBytes));
        Assert.Equal((181, 26, 12), (display.FullPalettes, display.PartialPalettes, display.SimultaneousPalettes));
        Assert.Equal(62727, events.Checks);
        Assert.Equal((711, 7757), (actors.Sweeps, actors.Calls));
        Assert.InRange(lastResidual, 0, 663);
        Assert.InRange(totalResidual, 0, 870718);
        Assert.Equal((811, 12342858, 168422), (finalCalls, finalFront, finalServices));
        Assert.Equal((3122, 5518), (actors.Moves, actors.Checks));
        Assert.Equal((721, 721, 209, 649), (display.ChargeVisits, display.PoseGates, actors.Steering, actors.Flicker));
        Assert.Equal((4510, 678), (actors.Ticks, actors.PlayerTicks));
        Assert.Equal((657, 8, 445840), (actors.FragmentTicks, actors.FragmentRetirements, actors.FragmentClocks));
        Assert.Equal((20, 10880), (actors.FixedRecoveryTicks, actors.FixedRecoveryClocks));
        Assert.Equal((51, 63618), (actors.ParticleVisits, actors.ParticleClocks));
        Assert.Equal((424, 2, 421972), (actors.ShieldVisits, actors.ShieldBursts, actors.ShieldClocks));
        Assert.Equal((108, 239416), (actors.ArcVisits, actors.ArcClocks));
        Assert.Equal((745, 587750), (actors.MarkerVisits, actors.MarkerClocks));
        Assert.Equal((79, 116834), (actors.CrabVisits, actors.CrabClocks));
        Assert.Equal((2, 42920, 16, 50256),
            (actors.BreakVisits, actors.BreakClocks, actors.LaunchVisits, actors.LaunchClocks));
        Assert.Equal((180, 122018), (actors.RotorVisits, actors.RotorClocks));
        Assert.Equal((146, 409384), (actors.CommanderVisits, actors.CommanderClocks));
        Assert.Equal((80, 141266), (actors.ItemVisits, actors.ItemClocks));
        Assert.Equal((1248, 400032), (actors.DustVisits, actors.DustClocks));
        Assert.Equal((136, 60132), (actors.SparkVisits, actors.SparkClocks));
        Assert.Equal((2451786, 630818), (display.MovementClocks, display.TapClocks));
        Assert.Equal((514, 197, 229, 99), (display.PrepareCalls, display.TapCalls, display.WalkCalls, display.DashCalls));
        Assert.Equal((2733656, 649300, 1821552), (display.PrepassClocks, display.ShoulderClocks, display.TailClocks));
        Assert.Equal((712, 1442, 2451310), (actors.PlatformVisits, actors.ProgramVisits, actors.EnvironmentClocks));
        Assert.Equal((712, 712), (actors.VehicleVisits, actors.AnchorVisits));
        Assert.Equal((712, 333216), (actors.PlayerPostVisits, actors.PlayerPostClocks));
        Assert.Equal((1422, 88, 788704), (actors.ArmorTicks, actors.ArmorRebinds, actors.ArmorClocks));
        Assert.Equal((2098110, 34, 2), (display.InputClocks, display.InputEdges, display.ActorRandomChanges));
        Assert.Equal((1206, 361, 392), (actors.Pairs, actors.Scans, actors.WeaponChecks));
        Assert.Equal((1410, 4765, 2673), (terrain.Contacts, terrain.Indexed, terrain.Direct));
        Assert.Equal((36, 36), (queue.Requests, queue.Accepted));
        Assert.Empty(anchors);
        Assert.Equal((733, 712, 9), (sample, display.Movements, display.Held));
    }
}
