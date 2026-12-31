using System.Buffers.Binary;
using System.Globalization;
using System.Security.Cryptography;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Demos;
using XSharp.Engine.Parity;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class X2AirborneSearchTests
{
    [CartridgeFact]
    public void FieldsCountOtherLiveOwnersAndRetireAtThePlayerMargin()
    {
        var bank = BootstrapGraphicsSource.ReadImage().AsSpan(6 * 32768, 32768);
        var queue = new X2GraphicsTransferQueue();
        foreach (var (otherFields, clocks) in new[] { (1UL, 8964), (3UL, 9156) })
        {
            var duplicate = new X2MagneticFieldTask(3, 0, 896, 928, 0xFA3E);
            Assert.Equal(clocks, X2MainActorWorkPlanner.LongHandler(
                duplicate.Visit(15, 8 | otherFields, 772, 788, bank, queue)));
            Assert.True(duplicate.Retired);
            Assert.False(queue.PalettePending);
        }

        for (byte id = 0; id < 4; id++)
        {
            var row = bank.Slice(0x69D9 + 9 * id, 9);
            int left = BinaryPrimitives.ReadUInt16LittleEndian(row[1..]) - 192;
            int right = BinaryPrimitives.ReadUInt16LittleEndian(row[3..]) + 192;
            int top = BinaryPrimitives.ReadUInt16LittleEndian(row[5..]);
            int bottom = BinaryPrimitives.ReadUInt16LittleEndian(row[7..]);
            foreach (var (x, y, cost) in new[] { (left - 1, top, 2154), (right, top, 2240),
                (left, top - 1, 2342), (right - 1, bottom, 2404) })
            {
                queue = new();
                var field = new X2MagneticFieldTask(3, id, 896, 928, 0xFA3E);
                Assert.Equal(8864, X2MainActorWorkPlanner.LongHandler(field.Visit(15, 8, 0, 0, bank, queue)));
                Assert.Equal((2, id == 0 ? 0 : 4, 10, 1), ((int)field.Routine, (int)field.Mode,
                    (int)field.Remaining, (int)field.EmissionDelay));
                Assert.False(queue.PalettePending);
                Assert.Equal(cost, X2MainActorWorkPlanner.LongHandler(
                    field.Visit(15, 8, (ushort)x, (ushort)y, bank, queue)));
                Assert.True(queue.PalettePending);
                Assert.True(field.Retired);
                Assert.Equal(0, field.Routine);
            }
        }
    }

    internal sealed class Approach
    {
        internal Dictionary<int, SnesObjectSlot> RetiredBodies { get; init; } = [];
        internal readonly HangedReploidMotion Surviving = new((643, 880));
        private readonly HangedReploidMotion front = new((661, 864));
        private readonly DiskBoyMotion boy = new((720, 896), 576);
        private readonly DiskBoyShieldMotion shield;
        private bool shieldReceiver;
        private bool boyReceiver = true;
        private bool retiring;
        internal bool DiskBoyRetired { get; private set; }
        internal bool SurvivorRetired { get; private set; }
        internal required int DiskSlot { get; init; }
        internal required int ShieldSlot { get; init; }
        internal required int SurvivorSlot { get; init; }
        internal int DiskMask => (1 << DiskSlot) | (1 << ShieldSlot);
        internal int SurvivorMask => 1 << SurvivorSlot;
        internal required ActorPages Pages { get; init; }
        internal required X2ActorGraphics ReploidPage { get; init; }
        internal required X2ActorGraphics DiskPage { get; init; }
        private readonly X2BusterControl buster = new();
        private readonly X2DebrisMotion[] fragments = new X2DebrisMotion[6];
        private bool visible = true;
        internal ushort Seed { get; private set; } = 0x6BAA;

        internal static CollisionData Material(Vector v) => (CollisionData)Tile((ushort)v.X.Floor(), (ushort)v.Y.Floor());
        private ushort Draw() => Seed = X2NormalPlayerAdmission.NextSeed(Seed);

        internal Approach(HangedReploidMotion survivor, DiskBoyMotion active, DiskBoyShieldMotion guard,
            bool guardReceiver, X2DebrisMotion[] pieces, ushort seed)
        {
            Assert.Equal(6, pieces.Length);
            Surviving = survivor;
            boy = active;
            shield = guard;
            shieldReceiver = guardReceiver;
            fragments = pieces;
            Seed = seed;
        }

        internal Approach(bool retainedFractions)
        {
            shield = new(boy.Origin, boy.Facing);
            // Explicit decision bands before the player join. The wait
            // outside the boy's 128-pixel band consumes no random draw.
            for (int i = 0; i < 34; i++)
            {
                int playerX = i < 14 ? 576 : i < 28 ? 586 : 612;
                front.Advance(playerX, Material);
                Surviving.Advance(playerX, Material);
                if (i >= 3) DiskBoy(playerX);
            }
            Assert.Equal(0x6BAA, Seed);
            FirstShot(retainedFractions);
            Assert.Equal((644, 927 * 256 + 128, 4, 4), (Surviving.Origin.X.Floor(),
                Surviving.Origin.Y.RawValue >> 8, (int)Surviving.State, (int)Surviving.Step));
            Assert.Equal((6, 2, 135), ((int)boy.State, (int)boy.Step, -(boy.Velocity.Y.RawValue >> 8)));
            Assert.Equal(0x7015, Seed);
        }

        private void DiskBoy(int playerX) => Assert.Equal(0, AdvanceDiskBoy(playerX));

        private byte AdvanceDiskBoy(int playerX, Func<ushort>? draw = null, byte floorState = 8)
        {
            byte sound = boy.Advance(playerX, 0, floorState, draw ?? Draw, Material);
            Assert.Equal(0, shield.Advance(new(boy.Origin, boy.Facing, boy.Animation.Flags,
                boy.ShieldCondition, boy.ShieldVisible, true)));
            return sound;
        }

        private void FirstShot(bool retainedFractions)
        {
            int playerX = 159011;
            int playerY = 223521;
            int velocity = 1363;
            int defeat = 0;
            for (int visit = 1; visit <= 47; visit++)
            {
                Draw();
                // The first double-shot action moves right until the
                // player lets go. Only the approach through contact needs
                // his position. Both later AI decisions are in the near band.
                if (visit <= 15)
                {
                    playerX += 376;
                    velocity -= 64;
                    playerY -= velocity;
                }
                var player = new Vector(playerX >> 8, playerY >> 8);
                if (visit == 8)
                {
                    var gun = X2BusterControl.GunOrigin(player, 0x78, true);
                    buster.Initialize(3, 0x78, true, gun + new Vector(0.5, 0.25));
                }
                else if (buster.Alive)
                    buster.Step(player, 493, 760);
                DiskBoy(playerX >> 8);

                if (defeat == 0)
                {
                    front.Advance(playerX >> 8, Material, checkHangingShots: origin =>
                    {
                        if (!buster.CanDamage) return;
                        var zone = HangedReploid.SelectHitZone(buster.Origin + buster.Hitbox, origin, front.State, front.Step);
                        if (zone == HangedReploidHitZone.None) return;
                        Assert.Equal(HangedReploidHitZone.Support, zone);
                        Assert.Equal(9, visit);
                        front.QueueHit(zone);
                        buster.Hit(true, buster.Origin);
                    });
                    var receiver = front.Origin + new Box(-5, -16, 10, 32);
                    if (front.Released && buster.CanDamage &&
                        X2BusterControl.Intersects(buster.Origin + buster.Hitbox, receiver))
                    {
                        Assert.Equal(8, front.Health);
                        Assert.Equal(14, visit);
                        buster.Hit(true, buster.Origin);
                        defeat = 1;
                    }
                }
                else if (defeat == 1)
                {
                    Assert.Equal(0, HangedReploid.SelectRowZeroDrop((byte)Draw()));
                    Assert.Equal(0x79B9, Seed);
                    defeat = 2;
                }
                else if (defeat == 2)
                {
                    for (int i = 0; i < fragments.Length; i++)
                    {
                        fragments[i] = new();
                        var slot = new SnesObjectSlot((ushort)(0x1858 + i * 32), 0,
                            (byte)(retainedFractions && i < 5 ? 64 : 0));
                        fragments[i].Initialize(slot.ApplyFractions(front.Origin), (byte)(0x99 - i), Draw);
                    }
                    Assert.Equal(0x2F44, Seed);
                    defeat = 3;
                }
                else
                {
                    foreach (var piece in fragments)
                        Assert.True(piece.Step(493, 760));
                }
                Surviving.Advance(playerX >> 8, Material);
                if (visit == 29) Assert.Equal(0xCB27, Seed);
            }
            Assert.Equal(3, defeat);
        }

        internal int[] Enemies(X2ArmFlightWork flight, ushort cx, ushort cy, ReadOnlySpan<byte> bank,
            List<X2Cx4SpriteRecord> before, List<X2Cx4SpriteRecord> after, byte[] queues, int[]? row,
            Func<ushort> draw, byte floorState, out byte sound)
        {
            // The body checks its lifetime before drawing a random
            // number, testing the floor or updating either position.
            sound = 0;
            if (DiskBoyRetired)
                return [];
            if (shield.Finished)
            {
                var release = X2DiskBoyHopWork.Retire(linked: true);
                DiskBoyRetired = true;
                return [release.BodyMasterCycles, release.ShieldMasterCycles];
            }
            if (X2DiskBoyHopWork.BeginRetirement((ushort)boy.Origin.X.Floor(), (ushort)boy.Origin.Y.Floor(),
                cx, cy) is { } departure)
            {
                Assert.True(SurvivorRetired);
                Assert.Equal(0, shield.Advance(new(boy.Origin, boy.Facing, boy.Animation.Flags,
                    boy.ShieldCondition, boy.ShieldVisible, false)));
                Assert.True(shield.Finished);
                Assert.False(shield.Visible);
                return [departure.BodyMasterCycles, departure.ShieldMasterCycles];
            }

            int playerX = flight.Player.Motion.XRaw >> 8;
            byte previousStep = boy.Step;
            byte timer = boy.Timer;
            bool hadShield = shield.Visible;
            var old = boy.Animation;
            var prior = new X2PlayerAnimationState(old.Remaining, old.Flags,
                (byte)(old.Frame | 128), (ushort)old.ScriptAddress);
            int yBefore = boy.Origin.Y.RawValue >> 8;
            bool guarding = boy.State == 2;
            sound = AdvanceDiskBoy(playerX, draw, floorState);
            Assert.Equal(boy.State == 2, shield.Visible);
            ushort x = (ushort)boy.Origin.X.Floor();
            int y = boy.Origin.Y.RawValue >> 8;
            short vy = (short)-(boy.Velocity.Y.RawValue >> 8);
            X2DiskBoyHopWork owner;
            if (guarding && boy.State == 6)
            {
                Assert.Equal(0, sound);
                Assert.Equal(1287, vy);
                Assert.Equal(yBefore, y);
                var jump = X2DiskBoyGuardWork.StartHop(x, (ushort)(y >> 8), false, boyReceiver, cx, cy,
                    timer, boy.ProximityBand, bank, flight.Player, flight.Weapons);
                owner = new(jump.HandlerMasterCycles, X2DiskBoyHopWork.HiddenShieldMasterCycles, jump.Sprite);
            }
            else if (boy.Step == 6 || previousStep == 6 || boy.State == 2)
            {
                X2DiskBoyGuardWork recovery;
                if (previousStep == 2 && boy.State == 2)
                {
                    Assert.Equal(0, sound);
                    Assert.Equal(timer - 1, boy.Timer);
                    recovery = X2DiskBoyGuardWork.Guard(x, (ushort)(y >> 8), false, boyReceiver, cx, cy,
                        timer, prior, bank, flight.Player, flight.Weapons);
                }
                else if (previousStep == 4)
                {
                    Assert.Equal(9, sound);
                    recovery = X2DiskBoyHopWork.Land(x, yBefore - vy, vy, false, true, 0, cx, cy,
                        flight.Player, flight.Weapons, Tile, bank, out ushort snapped);
                    Assert.Equal((snapped << 8) | ((yBefore - vy) & 255), y);
                }
                else
                {
                    Assert.Equal(6, previousStep);
                    Assert.Equal(0, sound);
                    recovery = X2DiskBoyHopWork.Recover(x, (ushort)(y >> 8), false, true, cx, cy,
                        flight.Player, flight.Weapons, prior, bank);
                }
                var frame = boy.Animation;
                Assert.Equal(recovery.Animation, new(frame.Remaining, frame.Flags,
                    (byte)(frame.Frame | 128), (ushort)frame.ScriptAddress));
                int shieldWork = X2DiskBoyHopWork.HiddenShieldMasterCycles;
                if (shield.Visible)
                {
                    Assert.Equal(2, boy.Step);
                    if (!hadShield) Assert.Equal(59, boy.Timer);
                    Assert.Equal(boy.Origin.RoundToFloor(), shield.Origin.RoundToFloor());
                    var guard = shield.Animation;
                    var follow = X2DiskBoyGuardWork.Follow(x, (ushort)(y >> 8), false, shieldReceiver, cx, cy,
                        new(guard.Remaining, guard.Flags, (byte)(guard.Frame | 128), (ushort)guard.ScriptAddress),
                        flight.Player, flight.Weapons);
                    shieldWork = follow.HandlerMasterCycles;
                    shieldReceiver = follow.Sprite.HasValue;
                    if (follow.Sprite is { } guardSprite)
                    {
                        before.Insert(queues[0] + queues[1], DiskPage.Pose(guardSprite).InEnemySlot(ShieldSlot));
                        queues[1]++;
                    }
                }
                owner = new(recovery.HandlerMasterCycles, shieldWork, recovery.Sprite);
            }
            else
            {
                Assert.Equal(0, sound);
                Assert.Equal(6, boy.State);
                owner = X2DiskBoyHopWork.Measure(x, y, vy, false, boyReceiver, 0, cx, cy,
                    flight.Player, flight.Weapons, Tile);
            }
            boyReceiver = owner.Sprite.HasValue;
            if (owner.Sprite is { } diskSprite)
            {
                before.Add(DiskPage.Pose(diskSprite).InEnemySlot(DiskSlot));
                queues[2]++;
            }
            if (retiring)
            {
                retiring = false;
                SurvivorRetired = true;
                return [owner.BodyMasterCycles, X2ReploidWork.Retire(linked: true), owner.ShieldMasterCycles];
            }
            if (SurvivorRetired)
                return [owner.BodyMasterCycles, owner.ShieldMasterCycles];
            var script = Surviving.Animation;
            Assert.Equal(4, Surviving.State);
            var pose = new X2PlayerAnimationState(script.Remaining, script.Flags,
                (byte)(script.Frame | 128), (ushort)script.ScriptAddress);
            var origin = Surviving.Origin;
            X2ReploidWork waiting;
            if (Surviving.Step == 10)
            {
                waiting = CheckJump(Surviving, visible, cx, cy, pose, bank, flight.Player, flight.Weapons, Tile);
                if (Surviving.Step == 12)
                {
                    Assert.Equal(0, sound);
                    sound = 9;
                }
            }
            else
            {
                var speed = Surviving.Velocity;
                waiting = X2ReploidWork.PrepareHop(Surviving.Step, (ushort)origin.X.Floor(),
                    (ushort)origin.Y.Floor(), Surviving.Facing == Direction.RIGHT, visible, cx, cy, pose, bank,
                    flight.Player, flight.Weapons, out byte step, out bool right,
                    hop: Surviving.Hop, wait: Surviving.Wait);
                byte cue = Surviving.Advance(playerX, Material);
                if (step == 10)
                {
                    Assert.Equal(8, cue);
                    Assert.Equal(0, sound);
                    Assert.Equal(3932, waiting.HandlerMasterCycles);
                    sound = cue;
                }
                else Assert.Equal(0, cue);
                Assert.Equal((origin, step, right), (Surviving.Origin, Surviving.Step, Surviving.Facing == Direction.RIGHT));
                Assert.Equal(waiting.Animation, Pose(Surviving));
                if (step is 8 or 10)
                {
                    bool high = Surviving.Hop == 10;
                    Assert.Equal(((right ? 1 : -1) * (high ? 768 : 384), high ? -896 : -512),
                        (Surviving.Velocity.X.RawValue >> 8, Surviving.Velocity.Y.RawValue >> 8));
                }
                else Assert.Equal(speed, Surviving.Velocity);
            }
            retiring = waiting.Retiring;
            visible = waiting.Sprite.HasValue;
            if (waiting.Sprite is { } sprite)
            {
                after.Insert(queues[3], ReploidPage.Pose(sprite).InEnemySlot(SurvivorSlot));
                queues[3]++;
            }
            if (row is not null)
                Assert.Equal(row[13..20], new int[] { owner.BodyMasterCycles, owner.ShieldMasterCycles,
                    waiting.HandlerMasterCycles, script.ScriptAddress, script.Remaining, script.Frame | 128, script.Flags });
            Assert.Equal(waiting.Animation, new(script.Remaining, script.Flags,
                (byte)(script.Frame | 128), (ushort)script.ScriptAddress));
            return [owner.BodyMasterCycles, waiting.HandlerMasterCycles, owner.ShieldMasterCycles];
        }

        internal int[] Fragments(ushort cx, ushort cy, ReadOnlySpan<byte> bank, List<X2Cx4SpriteRecord> before,
            byte[] queues, int visit, int[][] expected, ushort first, ref ulong occupied, Span<byte> fractionsY)
        {
            int[] handlers = new int[fragments.Length];
            int count = 0;
            for (int i = 0; i < fragments.Length; i++)
            {
                ushort slot = (ushort)(first + i * 32);
                ulong mask = 1UL << ((slot - 0x1818) / 32);
                if ((occupied & mask) == 0)
                {
                    Assert.True(visit * fragments.Length >= expected.Length);
                    continue;
                }
                var piece = fragments[i];
                int? release = X2ReploidWork.FragmentRetirement((ushort)piece.Origin.X.Floor(),
                    (ushort)piece.Origin.Y.Floor(), cx, cy);
                if (release is int retirement)
                {
                    Assert.True(visit * fragments.Length >= expected.Length);
                    var previous = (piece.Origin, piece.VelocityX, piece.VelocityY);
                    Assert.False(piece.Step(cx, cy));
                    Assert.Equal(previous, (piece.Origin, piece.VelocityX, piece.VelocityY));
                    handlers[count++] = retirement;
                    fractionsY[(slot - 0x1818) / 32] = (byte)((piece.Origin.Y.RawValue >> 8) & 255);
                    occupied &= ~mask;
                    continue;
                }
                var anim = piece.Animation;
                var pose = new X2PlayerAnimationState(anim.Remaining, anim.Flags,
                    (byte)(anim.Frame | 128), anim.ScriptAddress);
                Assert.True(piece.Step(cx, cy));
                int x = piece.Origin.X.RawValue >> 8, y = piece.Origin.Y.RawValue >> 8;
                var work = X2ReploidWork.Fragment(slot, piece.Counter, x, y, piece.VelocityX,
                    piece.VelocityY, false, cx, cy, pose, bank);
                Assert.Equal(piece.RequestsDraw(slot, cx, cy), work.Sprite.HasValue);
                if (work.Sprite is { } sprite)
                {
                    queues[2]++;
                    before.Add(ReploidPage.Pose(sprite));
                }
                handlers[count++] = work.HandlerMasterCycles;
                Assert.Equal(new X2PlayerAnimationState(anim.Remaining, anim.Flags,
                    (byte)(anim.Frame | 128), anim.ScriptAddress), work.Animation);
                int reference = visit * fragments.Length + i;
                if (reference < expected.Length)
                    Assert.Equal(expected[reference], new int[] { visit + 48, slot, work.HandlerMasterCycles,
                        piece.Counter, x, y, piece.VelocityX, piece.VelocityY, anim.ScriptAddress, anim.Remaining,
                        anim.Frame | 128, anim.Flags, work.Sprite.HasValue ? 1 : 0 });
            }
            return handlers[..count];
        }
    }


    [CartridgeFact]
    public void FromFirstShotDamageThroughSecondLaunch() => RunApproach(false);

    [CartridgeFact]
    public void TheFirstTeleportAdmitsPaletteBeforeTheTwoSupportOwners() => RunApproach(true);

    [CartridgeFact]
    public void TheStoredShotInterruptsTheColumnAndTheLaterTaskReturn() => RunApproach(true, stored: true);

    private static void RunApproach(bool entryPalette, bool stored = false)
    {
        var image = BootstrapGraphicsSource.ReadImage();
        var loader = new X2ObjectGraphicsLoader();
        var pages = new ActorPages(1, 0, 0x84); // Completed CP0 in the isolated control.
        var encounter = new Approach(stored)
        {
            DiskSlot = 0, SurvivorSlot = 2, ShieldSlot = 3,
            Pages = pages, ReploidPage = pages.Reploid(image, loader), DiskPage = pages.DiskBoy(image, loader)
        };
        var ram = Initial(clearFractions: stored);
        const int p = 0x9D8;
        void Word(int address, ushort value) => BinaryPrimitives.WriteUInt16LittleEndian(ram.AsSpan(address), value);
        Word(p + 0x20, 0xB045);
        Word(0x1E60, 723);
        Word(0x1EA0, 361);
        Word(0x9D6, encounter.Seed);
        ram[p + 0x2F] = 8;
        ram[p + 0x57] = 1;
        ram[p + 0x55] = ram[p + 0x80] = 16;
        ram[p + 0xA5] = ram[p + 0x81] = 2;
        ram[p + 0x52] = 3;
        ram[p + 0x53] = 1;
        X2PaletteUploadTask? palette = null;
        if (entryPalette)
        {
            // The CP0 preload and READY miss (128,896). In the CPU
            // control, teleport dispatch 37 admits $FA07, 38 scans for
            // duplicates, and 39 makes the first write. Carry its clock
            // through the active player samples 189..475 inclusive.
            ram[0x9CC] = unchecked((byte)(475 - 189 + 1));
            palette = new(0x20);
            var priorQueue = new X2GraphicsTransferQueue();
            for (int pass = 39; pass <= 475 - 189 + 1; pass++)
                palette.Visit(priorQueue, image.AsSpan(5 * 32768, 32768), image.AsSpan(6 * 32768, 32768),
                    1, 128, 776, 16);
            Assert.Equal((0x812E, 4), ((int)palette.Instruction, (int)palette.Remaining));
        }
        ulong occupied = entryPalette ? 0xFFu : 0x7Fu;
        if (stored)
            X2StoredArmPaletteTests.SetStoredArm(ram);
        var task = new X2AirborneBusterTask(ram);
        loader.PostDisplaySignal();
        var clock = stored ? X2StoredArmPaletteTests.FinishPreviousPass(loader, image) : new SnesNtscCpuClock(1364, 0, 1);
        var game = X2NormalGameplayClock.FromInitialState(clock, loader, new(), ram, [0x40, 0x80, 0x20, 8, 4, 1]);
        var bounds = new X2CameraBoundsControl();
        var limits = entryPalette ? new X2CameraLimits(0, 2048, 512, 760) : new(0, 6000, 0, 2000);
        bounds.Initialize(limits, limits);
        var items = new byte[0x300];
        // The scan at X = 545 has already admitted marker $FA25,
        // the Y splitter at $FA2A and the second camera gate at $FA2F.
        X2GraphicsTrigger[] triggers =
        [
            new(0x18, 0xC0, 2, 0, 816, 784, true, 0xFA2A, 0),
            new(0, 2, 2, 0, 800, 800, true, 0xFA2F, 1)
        ];
        VerifyWindow(game, task, bounds, image, encounter, occupied, triggers, items,
            palette, entryPalette, stored, null, new((byte)(entryPalette ? 1 : 0), 816, 768, 0xFA25));
    }

    // The isolated timing control supplies the original phase at the
    // preceding scheduler clear. The entrance supplies live actors and
    // queues without importing a phase, seed, pad or player at this boundary.
    internal static void VerifyWindow(X2NormalGameplayClock game, X2AirborneBusterTask task,
        X2CameraBoundsControl bounds, byte[] image, Approach encounter, ulong occupied,
        X2GraphicsTrigger[] triggers, byte[] items, X2PaletteUploadTask? palette, bool entryPalette,
        bool stored, DemoMovie? inputs, X2TracerPlacement tracer, int cursor = 0, byte lives = 0,
        X2HeartInventory inventory = default)
    {
        var clock = game.Clock;
        var loader = game.Loader;
        ushort firstFragment = entryPalette ? (ushort)0x1858 : (ushort)0x1838;
        var bank = image.AsSpan(0x2F * 0x8000, 0x8000);
        static int[][] Read(string suffix) =>
            File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Armor", "x2-moth-" + suffix + ".csv"))
                .Skip(1).Select(line => line.Split(',').Select(n => int.Parse(n, CultureInfo.InvariantCulture)).ToArray()).ToArray();
        var prefix = entryPalette ? "approach-entry-" : "approach-";
        var rows = Read(prefix + "main");
        var pieces = Read(prefix + "fragments");
        var charge = stored ? Read("stored-work") : null;
        var uploads = File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Armor",
            "x2-moth-approach-entry-uploads.csv")).Skip(1).ToArray();
        Assert.Equal(14, rows.Length);
        Assert.Equal(rows.Length, uploads.Length);
        Assert.Equal(6 * rows.Length, pieces.Length);

        X2ActorGraphics hangingPage = default;
        using var lists = new SpriteLists();
        using var arrivals = new BinaryWriter(new MemoryStream());
        using var clocks = new BinaryWriter(new MemoryStream());
        using var state = new BinaryWriter(new MemoryStream());
        var observed = new List<int[]> { Snapshot(game.Player, true) };
        var waits = new List<int>();
        X2NmiAudioState audio = default;
        byte life = stored ? (byte)26 : (byte)16;
        int admitted = 0;
        if (inputs != null) Assert.Equal(475, cursor);
        ushort Pad() => inputs == null ? (ushort)0xC100 : X2NormalPlayerAdmission.Pad(inputs[cursor++]);
        var effects = new X2NormalStageTasks.DashEffect?[40];
        var fractionsY = new byte[40];
        ulong sparkSlots = 0, fieldSlots = 0;
        X2MagneticFieldTask? field = null;
        ushort enemySlots = (ushort)(encounter.DiskMask | encounter.SurvivorMask);
        X2PendingEnemy? pending = null;
        X2ChargeParticleTask? chargeParticle = null;
        X2ReploidWork? hanging = null;
        HangedReploidMotion? hangingMotion = null;
        bool alerted = false;
        X2ReploidSupport? support = null;
        ulong supportSlots = 0;
        byte floorState = 8;
        byte acquisition = 0;
        int displays = inputs is null ? 16 : inputs.FrameCount - cursor;
        for (int display = 1; display <= displays; display++)
        {
            // The cartridge reference is only an assertion. Drive each
            // caller from the previous visit and the held input alone.
            var prior = (game.Player, game.Seed, game.LogicCounter, clock.MasterCycles);
            if (game.BeginDisplay(Pad(), audio) == null)
            {
                Assert.Equal(prior, (game.Player, game.Seed, game.LogicCounter, clock.MasterCycles));
                waits.Add(display);
                observed.Add(Snapshot(game.Player, false));
                continue;
            }
            int index = admitted++;
            var row = index < rows.Length ? rows[index] : null;
            if (stored && row is not null)
            {
                var control = charge![index];
                Assert.Equal(row[0], control[0]);
                row[1] = control[1];
                row[2] = control[2];
                row[13] = control[3];
                // Five vacant debris slots retained a quarter pixel.
                for (int i = 0; i < 5; i++)
                    pieces[index * 6 + i][5] += 64;
            }
            var timeline = new SnesNtscCpuClock(clock.MasterCycles, clock.HorizontalMasterCycles,
                clock.Scanline, clock.OddField);
            var work = game.DispatchAirborneBuster(task, occupied | sparkSlots | fieldSlots | supportSlots, Tile, out var move);
            X2NormalStageTasks.AllocateEffects(prior.Player, move, effects, fractionsY);
            sparkSlots = move.SmallSlots & ~(occupied | fieldSlots | supportSlots);
            if (stored)
                audio = work.Display.NotifyStoredShot ? new(true, true, 7) :
                    work.Launch.HasValue ? new(true, true, work.Launch.Value.Sound) :
                    prior.Player.Mode != 0x54 && work.Player.Mode == 0x54 ? new(true, true, 10) :
                    // $08:998F and $08:9C81 use the same queue on a landing and dash.
                    prior.Player.Mode == 8 && work.Player.Mode is 4 or 10 ? new(true, true, 9) :
                    prior.Player.Mode != 0x14 && work.Player.Mode == 0x14 ||
                    prior.Player.Mode == 0 && work.Player.Mode == 0x20 ? new(true, true, 10) :
                    // $08:983B, $08:9BB5 and $08:9AA3 post directly to $00:8549.
                    prior.Player is { Mode: 0x12, Substate: 0 } ? new(true, true, 0x12) :
                    prior.Player is { Mode: 6 or 0x10, Substate: 0 } ? new(true, true, 8) : default;
            long dispatched = clock.MasterCycles;
            if (row is not null)
            {
                Assert.Equal(row[3], game.Seed);
                var dispatch = new SnesNtscCpuClock(timeline.MasterCycles, timeline.HorizontalMasterCycles,
                    timeline.Scanline, timeline.OddField);
                dispatch.AdvanceCpuWork(row[2] + X2MainActorWorkPlanner.NormalEntryMasterCycles);
                Assert.Equal(dispatch.MasterCycles, clock.MasterCycles);
            }
            var counts = work.PriorityCounts.ToArray();
            var before = work.BeforePlayer.ToArray().ToList();
            var after = work.AfterPlayer.ToArray().ToList();
            int[] handlers = [];
            X2PlacedHeartWork? grant = null;
            if (items[0] != 0 && items[10] == 0x0B)
            {
                var graphics = X2PlacedHeartWork.Graphics(loader, image.AsSpan(6 * 32768, 32768));
                var item = X2PlacedHeartWork.Visit(items.AsSpan(0, 48), bank,
                    game.CameraX, game.CameraY, work.Player, inventory with { Health = life }, Tile, graphics);
                handlers = [item.HandlerMasterCycles];
                Assert.False(item.ReleasePlacement);
                acquisition = item.Acquisition ?? acquisition;
                if (item.PausesActors || item.HeldOnEntry)
                {
                    grant = item;
                    if (!item.HeldOnEntry)
                    {
                        Assert.Equal(0xB6, inventory.Owned);
                        Assert.Equal(0xB7, item.Owned);
                        Assert.Equal(13426, item.HandlerMasterCycles);
                        Assert.Equal((byte)0x19, item.SoundRequest);
                        inventory = inventory with { Owned = item.Owned };
                    }
                }
                if (item.SoundRequest is byte command)
                {
                    Assert.False(audio.Pending);
                    audio = new(true, true, command);
                }
                Assert.Equal(inventory.Owned, item.Owned);
                if (item.Sprite is { } heart)
                {
                    counts[1]++;
                    before.Insert(0, heart with { OwnerAddress = 0x1518 });
                }
            }
            else if (items[0] != 0)
            {
                var item = X2PlacedLifeWork.Visit(items.AsSpan(0, 48), bank,
                    game.CameraX, game.CameraY, work.Player, life, Tile, lives);
                if (item.UpdatedLives is { } received)
                {
                    Assert.Equal(2, lives);
                    Assert.Equal(3, received);
                    Assert.NotNull(item.Sprite);
                    lives = received;
                }
                if (item.SoundRequest is { } cue)
                {
                    Assert.Equal(0x1A, cue);
                    Assert.False(audio.Pending);
                    audio = new(true, true, cue);
                }
                handlers = [item.HandlerMasterCycles];
                if (item.Sprite is { } sprite)
                {
                    counts[1]++;
                    before.Insert(0, sprite with { OwnerAddress = 0x1518 });
                }
            }
            if (move.ChargeParticleRequested)
            {
                Assert.Null(chargeParticle);
                chargeParticle = task.BeginChargeParticle(move);
                Assert.Equal(0x0B48, chargeParticle.Address);
                Assert.False(audio.Pending);
                audio = new(true, true, 2);
            }
            if (chargeParticle is not null)
            {
                var player = work.Player;
                Assert.Equal(player.Arm.TriggerA5, chargeParticle.Visit(player.Arm.TriggerA5, player.ArmCharge,
                    life, true, (ushort)(player.Motion.XRaw >> 8), (ushort)(player.Motion.YRaw >> 8),
                    player.Flags11, game.CameraX, game.CameraY));
                Assert.True(work.EffectHandlers.IsEmpty);
                if (chargeParticle.Submitted)
                {
                    counts[2]++;
                    before.Add(chargeParticle.Sprite);
                }
            }
            if (cursor is >= 532 and <= 562)
                CheckWeaponScan(cursor, task, work);
            if (cursor is >= 536 and <= 686)
                CheckWallVisit(cursor, move);
            if (move.HeldByHeart)
            {
                Assert.Equal(prior.Player.Motion, work.Player.Motion);
                Assert.Equal(0x18, work.Player.Mode);
                Assert.Equal(133, work.Player.Shot.Charge57);
                Assert.Null(work.Launch);
            }
            if (cursor == 776)
            {
                Assert.Equal(152012, work.Player.Motion.YRaw);
                Assert.Equal(134, work.Player.Shot.Charge57);
            }
            var enemies = encounter.Enemies(work, game.CameraX, game.CameraY, bank,
                before, after, counts, row, game.NextRandom, floorState, out byte sound);
            if (encounter.SurvivorRetired)
                enemySlots &= (ushort)~encounter.SurvivorMask;
            if (encounter.DiskBoyRetired)
                enemySlots &= (ushort)~encounter.DiskMask;
            if (pending is { } body)
            {
                if (hanging is { Retiring: true })
                {
                    hanging = new X2ReploidWork(X2ReploidWork.Retire(linked: true), hanging.Value.Animation, null);
                    enemySlots &= (ushort)~(1 << body.Slot);
                    pending = null;
                }
                else if (hanging is null)
                {
                    var reused = encounter.RetiredBodies[body.Slot];
                    Assert.Equal(new SnesObjectSlot(0x0D58, 0, 128), reused);
                    hangingMotion = new(reused.ApplyFractions((body.X, body.Y)));
                    hangingPage = encounter.Pages.Reploid(image, loader);
                    hanging = X2ReploidWork.Initialize(bank);
                }
                else if (hangingMotion!.Step == 2)
                {
                    Assert.Null(support);
                    hanging = CheckFall(hangingMotion, hanging.Value, game, work, bank);
                }
                else if (hangingMotion.Step == 4 && hangingMotion.State == 4)
                {
                    Assert.Null(support);
                    var origin = hangingMotion.Origin;
                    hanging = X2ReploidWork.Landing((ushort)origin.X.Floor(), (ushort)origin.Y.Floor(),
                        hangingMotion.Facing == Direction.RIGHT, hanging.Value.Sprite.HasValue,
                        game.CameraX, game.CameraY, hanging.Value.Animation, bank, work.Player, work.Weapons);
                    Assert.Equal(0, hangingMotion.Advance(work.Player.Motion.XRaw >> 8, Approach.Material));
                    Assert.Equal(origin, hangingMotion.Origin);
                    Assert.Equal(hanging.Value.Animation, Pose(hangingMotion));
                }
                else if (hangingMotion.State == 4)
                {
                    Assert.NotNull(support);
                    hanging = CheckSupportRelease(task, work, game, hangingMotion, hanging.Value,
                        support.Value, ref supportSlots, bank);
                    support = null;
                }
                else if (support is null)
                {
                    ulong busy = occupied | sparkSlots | fieldSlots;
                    hanging = X2ReploidWork.RequestSupport(body.X, body.Y, game.CameraX, game.CameraY,
                        hanging.Value.Animation, bank, ref busy, out support);
                    Assert.Equal(0, hangingMotion.Advance(work.Player.Motion.XRaw >> 8, Approach.Material,
                        supportAvailable: support.HasValue));
                    if (support is { } anchor)
                        supportSlots = anchor.Mask;
                }
                else
                {
                    var anchor = support.Value;
                    hanging = CheckSatelliteImpact(hangingMotion, task, work, game, bank,
                        hanging.Value, ref anchor, ref alerted);
                    support = anchor;
                }
                enemies = [enemies[0], hanging.Value.HandlerMasterCycles, .. enemies.AsSpan(1)];
                if (hanging.Value.Sprite is { } bodySprite)
                {
                    after.Insert(work.PriorityCounts[3], hangingPage.Pose(bodySprite).InEnemySlot(body.Slot));
                    counts[3]++;
                }
            }
            if (sound != 0)
            {
                Assert.False(audio.Pending);
                audio = new(true, true, sound);
            }
            // $BA5B and $BA31 clear the reach flag on slides and
            // landings. A direct kick from a fall retains +$2F.
            if (work.Player.Mode == 0x12 || prior.Player.Mode == 8 && work.Player.Mode is 4 or 10)
                floorState = 0;
            else if (work.Player.Mode == 8 && prior.Player.Mode != 8)
                floorState = 8;
            int[] effectHandlers = chargeParticle is null ? work.EffectHandlers.ToArray() : [chargeParticle.HandlerMasterCycles];
            bool held = grant is { PausesActors: true };
            if (grant is { } pickup)
            {
                Assert.Empty(enemies);
                Assert.Equal(0UL, sparkSlots | fieldSlots | supportSlots);
                var late = game.ResolveHeartGrant(pickup, inventory, work.WeaponHandlers, effectHandlers, floorState, Tile);
                Assert.Equal(!held, late.HasValue);
                if (pickup.Award is { } awarded)
                {
                    Assert.Equal((byte)0x15, pickup.SoundRequest);
                    inventory = awarded with { Health = (byte)(awarded.Health & 127) };
                    life = inventory.Health;
                }
            }
            else
                game.ResolvePlayer(floorState, 0, Tile, work.WeaponHandlers, effectHandlers,
                    pool1518: handlers, pool0D18: enemies);
            if (cursor == 776)
                Assert.Equal(151500, game.Player.Motion.YRaw);
            long resolved = held ? 0 : clock.MasterCycles;
            if (!held)
                game.TrackCamera(bounds);
            long tracked = clock.MasterCycles;
            // A dash spark can take a former debris slot. It is visited
            // before the remaining pieces, in ascending pool order.
            var sparks = new int[effects.Length];
            var draws = new X2Cx4SpriteRecord[effects.Length];
            int submissions = 0;
            int sparksVisited = X2NormalStageTasks.VisitEffects(game, effects, fractionsY, ref sparkSlots,
                sparks, draws, ref submissions, out int drawn);
            // Dust joins $E9 behind pickups, sparks and wall effects
            // join $EA behind the charge particle.
            int dust = submissions - drawn;
            before.InsertRange(counts[0] + counts[1], draws[..dust]);
            before.AddRange(draws[dust..submissions]);
            counts[1] += (byte)dust;
            counts[2] += (byte)drawn;
            int fieldWork = 0;
            if (field is not null)
            {
                fieldWork = field.Visit(occupied | sparkSlots | fieldSlots, fieldSlots,
                    (ushort)(game.Player.Motion.XRaw >> 8), (ushort)(game.Player.Motion.YRaw >> 8),
                    image.AsSpan(6 * 32768, 32768), loader.Queue);
                if (field.Retired)
                {
                    field = null;
                    fieldSlots = 0;
                }
            }
            var small = encounter.Fragments(game.CameraX, game.CameraY, bank, before, counts, index,
                pieces, firstFragment, ref occupied, fractionsY);
            int[] handlersAfterTracking;
            if (held)
            {
                // Only the palette actor has bit 7. The invisible marker
                // is still occupied and reads +$0E without running.
                Assert.Empty(small);
                handlersAfterTracking = [];
            }
            else
            {
                int marker = X2SmallObjectWorkPlanner.ItemTracerMarker(tracer.X, tracer.Y, game.CameraX, game.CameraY, true, out bool retired);
                Assert.False(retired);
                handlersAfterTracking = fieldWork == 0
                    ? [marker, .. sparks.AsSpan(0, sparksVisited), .. small]
                    : [marker, .. sparks.AsSpan(0, sparksVisited), fieldWork, .. small];
            }
            if (support is { } rope)
            {
                Assert.Equal(0, sparksVisited);
                Assert.Equal(0, fieldWork);
                Assert.Empty(small);
                var visit = X2ReploidWork.VisitSupport(ref rope, game.CameraX, game.CameraY, bank);
                support = rope;
                handlersAfterTracking = [.. handlersAfterTracking, visit.HandlerMasterCycles];
                if (visit.Sprite is { } supportSprite)
                {
                    Assert.Equal(1886, X2MainActorWorkPlanner.LongHandler(visit.HandlerMasterCycles));
                    after.Add(hangingPage.Pose(supportSprite));
                    counts[3]++;
                }
            }
            if (palette is not null)
            {
                var update = palette.Visit(loader.Queue, image.AsSpan(5 * 32768, 32768),
                    image.AsSpan(6 * 32768, 32768), 1, (ushort)(game.Player.Motion.XRaw >> 8),
                    (ushort)(game.Player.Motion.YRaw >> 8), life);
                handlersAfterTracking = [update.IntrinsicMasterCycles, .. handlersAfterTracking];
                if (row is not null)
                    Assert.Equal(row[27..31], new int[] { update.IntrinsicMasterCycles, palette.Instruction,
                        palette.Remaining, update.Posted ? 1 : 0 });
            }
            if (charge is not null && row is not null)
            {
                var arm = game.Player.Arm;
                Assert.Equal(charge[index][4..], new int[] { game.LogicCounter, game.Player.Timers.Sequence,
                    game.Player.Timers.SequenceTime, arm.PaletteTimer5B, arm.PaletteCountdown5A, arm.PaletteSelector82,
                    arm.Stock8F, loader.Queue.PalettePending ? 1 : 0, loader.Queue.PlayerPaletteRequests, audio.Command });
            }
            // The vertical sweep can revisit a marker claimed during the entrance.
            // Retain its link even when the small pool skips its handler.
            Assert.NotEqual(0UL, occupied & (1UL << tracer.Slot));
            var placements = new X2TriggerPlacementBuffer((ushort)((1 << triggers.Length) - 1), enemySlots, true,
                occupied | sparkSlots | fieldSlots | supportSlots, field is null
                    ? [tracer.PlacementAddress] : [tracer.PlacementAddress, field.PlacementAddress])
            {
                CollectMagneticFields = true
            };
            // Capture the two pending queues before the normal NMI can
            // drain them. Palette state has its own comparison above.
            if (row is not null)
                Assert.Equal(uploads[index], Uploads(index + 48, loader.Queue, game.Tiles));
            var front = before.ToArray();
            var behind = after.ToArray();
            if (inputs is not null)
            {
                lists.Append(game, front, behind, counts);
                if (index == rows.Length - 1)
                    lists.Check(14, 156, "DFF8337C1ADA2AEEF1AE21B125A38CDBAC4BE6C4DDAFC128B093741C424BDF60");
            }
            var result = game.CompleteDisplay(image, 1, handlersAfterTracking, triggers, life, life, true, front, behind,
                true, true, audio: audio, placements: placements, priorityCounts: counts, itemSlots: items,
                heldHiddenSmall: held ? 1 : 0, acquisition: acquisition);
            Assert.Empty(placements.Markers);
            Assert.Equal(triggers.Length, result.Triggers.Count);
            for (int i = 0; i < triggers.Length; i++)
            {
                var visit = result.Triggers[i];
                Assert.False(visit.Retired);
                Assert.Equal(held, visit.Held);
                // $02:EF4D and $02:EF43 share the same horizontal range.
                // Their Y ranges select different writes after tracking.
                var actor = triggers[i];
                bool aligned = game.Player.Motion.XRaw >> 8 is >= 800 and < 832;
                int py = game.Player.Motion.YRaw >> 8;
                bool lower = aligned && actor.PlacementAddress == 0xFA2F && py is >= 800 and < 960;
                bool upper = aligned && actor.PlacementAddress == 0xFA20 && py is >= 640 and < 704;
                Assert.Equal(lower ? 2 : upper ? 1 : 0, visit.BoundWrites);
                if (lower || upper)
                {
                    var request = X2GraphicsTriggerWorkPlanner.ReadCameraRequest(actor, 1,
                        image.AsSpan(2 * 32768, 32768), bounds.Requested);
                    Assert.Equal(lower ? bounds.Requested with { MinY = 512, MaxY = 760 }
                        : bounds.Requested with { MaxX = 768 }, request);
                    bounds.Request(request);
                }
                triggers[i] = visit.Retain(actor);
            }
            if (placements.PendingEnemies.Count != 0)
            {
                Assert.Null(pending);
                pending = Assert.Single(placements.PendingEnemies);
                Assert.Equal(new X2PendingEnemy(1, 0x11, 0, 928, 848, 0xFA43), pending.Value);
                enemySlots = placements.OccupiedEnemies.Value;
                Assert.Equal(0b1111, enemySlots);
            }
            if (placements.Fields.Count != 0)
            {
                Assert.Null(field);
                field = Assert.Single(placements.Fields);
                fieldSlots = 1UL << field.Slot;
            }
            if (!placements.ItemSlots.IsEmpty)
            {
                placements.ItemSlots.CopyTo(items);
                if (items[10] == 4)
                {
                    var gate = Assert.Single(placements.Added);
                    Assert.Equal(0xFA39, gate.PlacementAddress);
                    Assert.Equal(2, gate.Slot);
                    triggers = [.. triggers, gate];
                }
                else
                {
                    Assert.Equal(0x0B, items[10]);
                    Assert.Equal(0xFA4D, items[12] | items[13] << 8);
                    Assert.Equal(220, items[7]);
                    Assert.Equal(4, items[0x2B]);
                    Assert.Empty(placements.Added);
                }
            }
            else if (placements.Added.Count != 0)
            {
                var gate = Assert.Single(placements.Added);
                Assert.Equal(new X2GraphicsTrigger(0, 1, 0, 0, 800, 640, true, 0xFA20, 3), gate);
                triggers = [.. triggers, gate];
            }

            if (row is null)
            {
                Assert.Null(result.BlockedNmi);
                if (index == rows.Length)
                    observed.Add(Snapshot(game.Player, true));
                clocks.Write(timeline.MasterCycles);
                clocks.Write(dispatched);
                if (!held) clocks.Write(resolved);
                clocks.Write(tracked);
                clocks.Write(result.ArmorEntry);
                clocks.Write(result.EventScanEntry);
                clocks.Write(result.HudEntry);
                clocks.Write(result.SlotAcknowledgement);
                WriteState(state, game, occupied | sparkSlots | fieldSlots | supportSlots);
                if (cursor is 529 or 530 or 531 or 535 or 544 or 549 or 554 or 555 or 556 or 557
                    or 562 or 573 or 574 or 575 or 584 or 593 or 594 or 597 or 605 or 606 or 607
                    or 608 or 612 or 613 or 614 or 623 or 624 or 625 or 626 or 627 or 685 or 686
                    or 687 or 766 or 770 or 774 or 775 or 776
                    or 777 or 780 or 782 or 810 or 811 or 813 or 819 or 820 or 840 or 842 or 844 or 873)
                    CheckNeonsPrefix(cursor, clocks, state);
                continue;
            }

            Assert.Equal(unchecked((byte)(row[0] + (stored ? 127 : entryPalette ? 240 : 34))), game.LogicCounter);
            Assert.Equal(row[4..9], new int[] { game.Player.Descriptor20, game.Player.Shot.Charge57,
                game.Player.Arm.TriggerA5, game.Player.Motion.XRaw, game.Player.Motion.YRaw });
            Assert.Equal(row[9..13], new int[] { game.CameraX, game.CameraY, game.BackgroundX, game.BackgroundY });
            Assert.Equal(row[20..26], counts.Select(n => (int)n));
            arrivals.Write(timeline.MasterCycles);
            arrivals.Write(result.ArmorEntry);
            arrivals.Write(result.EventScanEntry);
            arrivals.Write(result.HudEntry);
            arrivals.Write(result.SlotAcknowledgement);
            timeline.AdvanceCpuWork(row[1]);
            Assert.Equal(timeline.MasterCycles, result.ArmorEntry);
            // Observe after scheduling. The controlled seed and the continuous
            // entry must reach the same phase with the stored shot.
            var beam = ((int)timeline.Scanline, (int)timeline.HorizontalMasterCycles);
            if (stored)
            {
                switch (index)
                {
                    case 3:
                        Assert.Equal((126, 998), beam);
                        Assert.Equal(2399528186L, result.ArmorEntry);
                        break;
                    case 7:
                        Assert.Equal((214, 1306), beam);
                        Assert.Equal(2401077990L, result.ArmorEntry);
                        Assert.Equal(new X2BlockedSpriteNmi(2401091800L, 5312, 0xDD18, 0x19), result.BlockedNmi);
                        break;
                    case 13:
                        Assert.Equal((169, 354), beam);
                        Assert.Equal(2403517222L, result.ArmorEntry);
                        Assert.Equal(new X2BlockedSpriteNmi(2403593372L, 5378, 0x817E, null), result.BlockedNmi);
                        break;
                }
                if (index is not (7 or 13))
                    Assert.Null(result.BlockedNmi);
            }
            else switch (index)
            {
                case 3:
                    Assert.Equal(entryPalette ? (122, 494) : (119, 1334), beam);
                    Assert.Null(result.BlockedNmi);
                    break;
                case 7:
                    Assert.Equal(entryPalette ? (210, 722) : (209, 706), beam);
                    Assert.True(result.BlockedNmi!.Value.Entry >= result.HudEntry);
                    break;
                case 13:
                    Assert.Equal(entryPalette ? (169, 320) : (168, 264), beam);
                    Assert.Equal((ushort)(entryPalette ? 0x817C : 0x811A), result.BlockedNmi!.Value.Continuation);
                    break;
            }
            timeline.AdvanceCpuWork(796 + 2 * 740 + 42 + 46); // Two fixed slots, $CF4E, $9902.
            Assert.Equal(timeline.MasterCycles, result.EventScanEntry);
            timeline.AdvanceCpuWork(row[26] + 46 + 158 + 46); // Scan, pause check, call to HUD.
            if (stored && index == 7)
                Assert.Equal(2401100926L, result.HudEntry); // The scan was interrupted before HUD.
            else
                Assert.Equal(timeline.MasterCycles, result.HudEntry);
            observed.Add(Snapshot(game.Player, true));
            if (index == rows.Length - 1)
                Assert.Equal((12, 0x36), (loader.LoadSet, (int)loader.Resource));
        }
        Assert.Equal(displays - waits.Count, admitted);
        if (stored)
        {
            // BSNES pre-instruction clock digest, five Int64 values per
            // admission. The interrupted tasks finish on the next display.
            arrivals.BaseStream.Position = 0;
            Assert.Equal("A012FD99F164FAB091CC90D5EE01EF493366766A311396BB1CE05BF3201C98BD",
                Convert.ToHexString(SHA256.HashData(arrivals.BaseStream)));
        }
        Assert.Equal(new[] { 9, 16 }, waits);
        if (inputs is null)
        {
            Assert.NotNull(game.BeginDisplay(Pad()));
            // One more player admission. Stop before advancing the weapon pool.
            var next = game.DispatchPlayer(occupied, Tile, weaponSlots: task.WeaponMask);
            observed.Add(Snapshot(next.Player, true));
        }
        else
        {
            // Compare the observed boundaries and 54 selected state bytes.
            // The heart grant skips $CF26 until the release call.
            Assert.Equal(917, cursor);
            Assert.Equal(3, lives);
            Assert.Equal(0, acquisition);
            Assert.Equal(28, life);
            Assert.Equal(28, inventory.Capacity);
            Assert.Equal(0xB7, inventory.Owned);
            Assert.Equal(new byte[4], items[..4]);
            Assert.Equal(167884, game.Player.Motion.YRaw);
            Assert.Equal(74, items[7]);
            Assert.Equal(4, items[0x2B]);
            Assert.Equal(599, items[8] | items[9] << 8);
            Assert.Equal(-55, (short)(items[28] | items[29] << 8));
            Assert.Equal((112, 40, 56, 7), ((int)items[24], (int)items[17], (int)items[22], (int)items[19]));
            CheckNeonsPrefix(cursor, clocks, state);
            lists.Check(426, 2480, "36D83835B967156C209CC95E8745D4A3956B123CE274F13905977F6B6368CE7B");
            Assert.Null(support);
        }
        var reference = File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Armor", "neons.csv"))
            .Skip(1).Select(line => line.Split(',')).Where(f => f[0] == "x2" && f[1] == "474" &&
                int.Parse(f[2], CultureInfo.InvariantCulture) is >= 475 and <= 492).ToArray();
        Assert.Equal(reference.Length, observed.Count);
        for (int i = 0; i < reference.Length; i++)
        {
            var row = reference[i];
            Assert.Equal("...R..YB....", row[3]);
            Assert.Equal(475 + i, int.Parse(row[2], CultureInfo.InvariantCulture));
            Assert.Equal(row.Skip(4).Select(n => int.Parse(n, CultureInfo.InvariantCulture)), observed[i]);
        }

        static void WriteState(BinaryWriter writer, X2NormalGameplayClock game, ulong slots)
        {
            var p = game.Player;
            writer.Write(p.Mode);
            writer.Write(p.Substate);
            writer.Write(p.Motion.XRaw);
            writer.Write(p.Motion.YRaw);
            writer.Write(p.Motion.VelocityX);
            writer.Write(p.Motion.VelocityY);
            writer.Write(p.Motion.AirSpeed);
            writer.Write(p.Descriptor20);
            writer.Write(p.Flags11);
            writer.Write(p.Animation.ScriptAddress);
            writer.Write(p.Animation.Remaining);
            writer.Write(p.Animation.Flags);
            writer.Write(p.Animation.FrameFlags);
            writer.Write(p.CachedFrame);
            writer.Write(p.Shot.Timer50);
            writer.Write(p.Shot.Charge57);
            writer.Write(p.Shot.ChargeMode58);
            writer.Write(p.Shot.Active35);
            writer.Write(p.Arm.Stock8F);
            writer.Write(p.Arm.TriggerA5);
            writer.Write(p.Arm.Charged7D);
            writer.Write(p.Arm.Active7E);
            writer.Write(p.Timers.DashTime);
            writer.Write(p.DashBoost55);
            writer.Write(game.CameraX);
            writer.Write(game.CameraY);
            writer.Write(game.BackgroundX);
            writer.Write(game.BackgroundY);
            writer.Write(game.Seed);
            writer.Write(game.LogicCounter);
            writer.Write(slots);
        }

        static string Uploads(int visit, X2GraphicsTransferQueue queue, X2CameraTileQueue tiles)
        {
            var raw = new byte[8 * queue.Transfers.Length];
            for (int i = 0; i < queue.Transfers.Length; i++)
            {
                var transfer = queue.Transfers[i];
                var record = raw.AsSpan(8 * i, 8);
                record[0] = transfer.VramIncrement;
                BinaryPrimitives.WriteUInt16LittleEndian(record[1..], transfer.DestinationWord);
                BinaryPrimitives.WriteUInt16LittleEndian(record[3..], transfer.ByteCount);
                BinaryPrimitives.WriteUInt16LittleEndian(record[5..], (ushort)transfer.SourceAddress);
                record[7] = (byte)(transfer.SourceAddress >> 16);
            }
            return string.Create(CultureInfo.InvariantCulture,
                $"{visit},{queue.UsedUnits},{tiles.QueueBytes},{Convert.ToHexString(tiles.Sizes)},{Convert.ToHexString(raw)}");
        }

        static int[] Snapshot(X2PlayerDispatchState p, bool advanced) =>
            [p.Mode, p.Substate, p.Motion.XRaw, p.Motion.YRaw, p.Motion.VelocityX, p.Motion.VelocityY,
             advanced ? 1 : 0, p.Animation.ScriptAddress, p.Animation.Remaining];
    }
}
