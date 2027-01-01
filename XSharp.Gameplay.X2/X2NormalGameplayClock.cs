using System.Buffers.Binary;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Parity;
using XSharp.Engine.Players;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Gameplay.X2;

public enum X2NormalGameplayPhase : byte
{
    Waiting, Retained, Discarded, Player, Terrain, Camera, Actors, Faulted, HeldActors
}

public readonly record struct X2NormalDisplayResult(X2SpriteCommandResult Sprites,
    IReadOnlyList<X2GraphicsTriggerVisit> Triggers, long DecoderEntry, long? NmiEntry,
    long NmiDuration, bool Discarded)
{
    /// <summary>Separate from decoder service. No tile or object transfers are consumed here.</summary>
    public X2BlockedSpriteNmi? BlockedNmi { get; init; }
    internal (byte Offset, byte Units)? SubmittedQueue { get; init; }

    /// <summary>CPU arrivals at $CF49, $DC50 and $D25A respectively, including any prior refresh.</summary>
    public long ArmorEntry { get; init; }
    public long EventScanEntry { get; init; }
    public long HudEntry { get; init; }
    // $CF4E, $D36D, $7E:2680 and $D2AA on the same physical clock.
    internal long PostMain { get; init; }
    internal long ListsEntry { get; init; }
    internal long CommandEntry { get; init; }
    internal long CommandReturn { get; init; }
    /// <summary>Arrival at $812B before testing the decoder slot.</summary>
    public long SlotAcknowledgement { get; init; }
}

/// <summary>
/// Optional X2 USA normal gameplay caller. Starts at $80F8 and owns the
/// physical clock, pad history, seed, player, cameras and upload queues.
/// The host advances other actors only for a non-null BeginDisplay result.
/// Supply their live handler work and sprite records, never a display count.
/// The ordinary planners' preconditions apply, including inactive slots
/// two through five, fixed tracking mode, supported event scans and
/// dry terrain contacts. An unsupported path invalidates this run instead of estimating.
/// </summary>
[Serializable]
public sealed partial class X2NormalGameplayClock
{
    private byte[] bindings;
    private ushort previousX, previousY, previousCameraX, previousCameraY;
    private byte activeArmor, pendingArmor;
    [XSharp.Serialization.NamedSnapshotOnly] private short backgroundOffsetX, backgroundOffsetY;

    public SnesNtscCpuClock Clock { get; private set; }
    public X2ObjectGraphicsLoader Loader { get; private set; }
    public X2CameraTileQueue Tiles { get; private set; }
    public X2NormalGameplayPhase Phase { get; private set; }
    public ushort Held { get; private set; }
    public ushort Pressed { get; private set; }
    public ushort Seed { get; private set; }
    public byte LogicCounter { get; private set; }
    [field: XSharp.Serialization.NamedSnapshotOnly]
    public byte Checkpoint { get; private set; }
    internal byte? SelectedEnergy => selectedEnergy;
    public X2PlayerDispatchState Player { get; private set; }
    public ushort CameraX { get; private set; }
    public ushort CameraY { get; private set; }
    public ushort BackgroundX { get; private set; }
    public ushort BackgroundY { get; private set; }

    private ushort X => (ushort) (Player.Motion.XRaw >> 8);
    private ushort Y => (ushort) (Player.Motion.YRaw >> 8);

    public X2NormalGameplayClock(SnesNtscCpuClock clock, X2ObjectGraphicsLoader loader, X2CameraTileQueue tiles,
        ReadOnlySpan<byte> bindings, ushort previousHeld, ushort seed, byte logicCounter,
        X2PlayerDispatchState player, ushort cameraX, ushort cameraY, ushort backgroundX, ushort backgroundY)
    {
        ArgumentNullException.ThrowIfNull(clock);
        ArgumentNullException.ThrowIfNull(loader);
        ArgumentNullException.ThrowIfNull(tiles);
        if (bindings.Length != 6)
            throw new ArgumentException("Expected six X2 control masks.", nameof(bindings));
        if (loader.DecoderBoundary != X2GraphicsDispatchBoundary.BetweenPasses)
            throw new ArgumentException("Begin at a completed X2 scheduler pass.", nameof(loader));
        Clock = clock;
        Loader = loader;
        Tiles = tiles;
        this.bindings = bindings.ToArray();
        Held = previousHeld;
        Seed = seed;
        LogicCounter = logicCounter;
        Player = player;
        CameraX = cameraX;
        CameraY = cameraY;
        BackgroundX = backgroundX;
        BackgroundY = backgroundY;
        Phase = loader.DisplaySignalPending ? X2NormalGameplayPhase.Retained : X2NormalGameplayPhase.Waiting;
    }

    // Enter after teleport. The first fixed pass already initialized
    // these followers. A later sheet switch can invalidate that copy.
    internal X2NormalGameplayClock(SnesNtscCpuClock clock, X2ObjectGraphicsLoader loader, X2CameraTileQueue tiles,
        ReadOnlySpan<byte> bindings, ushort previousHeld, ushort seed, byte logicCounter,
        X2PlayerDispatchState player, ushort cameraX, ushort cameraY, ushort backgroundX, ushort backgroundY,
        X2SpawnDispatch spawn)
        : this(clock, loader, tiles, bindings, previousHeld, seed, logicCounter,
            player, cameraX, cameraY, backgroundX, backgroundY)
    {
        activeArmor = spawn.ArmorSlots;
    }

    /// <summary>
    /// One-time import of the preceding player and camera state. Supply the
    /// live clock, object tasks and queues separately at the next $80F8.
    /// No reference to the memory or the supplied control masks is retained.
    /// </summary>
    public static X2NormalGameplayClock FromInitialState(SnesNtscCpuClock clock, X2ObjectGraphicsLoader loader,
        X2CameraTileQueue tiles, ReadOnlySpan<byte> memory, ReadOnlySpan<byte> bindings) =>
        Import(clock, loader, tiles, memory, bindings, preserveArm: false);

    /// <summary>Continue the saved $8100 wait to the first $CE75. Only an
    /// idle scheduler with empty pending queues can start without external
    /// resource tasks. No prior player or task pass is replayed.</summary>
    internal static X2NormalGameplayClock ResumePlayer(BizHawkStart start, ushort pad,
        ReadOnlySpan<byte> bindings, out X2MainAdmission admission)
    {
        if (start.Game != OriginalGame.X2 || start.InitialMasterCycles is not long master ||
            start.InitialX2LoadClocks is not int remaining || !start.PlayerInitialized)
            throw new NotSupportedException("Expected a live X2 player during the scheduler load.");
        var ram = start.LowRam.Span;
        if (!ram[0xD0..].StartsWith<byte>([2, 4, 4]) || ram[0x30] != 2 || ram[0x31] != 1 ||
            ram[0x9CE] != 0 || ram[0x9D0] != 0 || ram[0x9D3] != ram[0x9D4] ||
            ram[0x1F24] != 0 || ram[0x1F32] >= 128 || ram[0x1F37] != 0 || ram[0x1F38] != 0 ||
            ram[0xF5] != 0 || ram[0xA1..0xA8].ContainsAnyExcept((byte)0))
            throw new NotSupportedException("Expected a normal X2 post with empty upload and sound queues.");
        for (int slot = 0x40; slot <= 0x90; slot += 16)
            if (ram[slot] != 0)
                throw new NotSupportedException("A live X2 worker requires its scheduler state.");

        var clock = SnesNtscCpuClock.FromNonInterlacedPowerOn(master);
        var game = Import(clock, new(), new(), ram, bindings, preserveArm: true);
        admission = X2NormalPlayerAdmission.Resume(clock, game.Loader, remaining, pad, game.Held, game.Seed, bindings);
        game.Accept(admission);
        return game;
    }

    private static X2NormalGameplayClock Import(SnesNtscCpuClock clock, X2ObjectGraphicsLoader loader,
        X2CameraTileQueue tiles, ReadOnlySpan<byte> memory, ReadOnlySpan<byte> bindings, bool preserveArm)
    {
        if (memory.Length != X2SceneMemory.BytesPerFrame)
            throw new ArgumentException("Expected the first 8 KiB of X2 work RAM.", nameof(memory));

        static ushort Word(ReadOnlySpan<byte> data, int i) => BinaryPrimitives.ReadUInt16LittleEndian(data[i..]);
        static short Signed(ReadOnlySpan<byte> data, int i) => BinaryPrimitives.ReadInt16LittleEndian(data[i..]);
        static int Position(ReadOnlySpan<byte> data, int i) => data[i] | Word(data, i + 1) << 8;
        var p = memory[X2SceneMemory.PlayerAddress..];
        var player = new X2PlayerDispatchState(
            new(Position(p, 4), Position(p, 7), Signed(p, 26), Signed(p, 28), Signed(p, 0x5C), Signed(p, 0x5F),
                p[30], Signed(p, 0x79)),
            new(p[0x7F], p[0x80], p[0x54], p[0x51], p[0x52], p[0x75], p[0x4E], p[0x4F], p[0x53]),
            new(p[19], p[15], p[23], Word(p, 20)), p[0xA4],
            p[2], p[3], Word(p, 0x20), p[17], p[0x2B], p[0x2E], p[0x55], p[0x87], p[0x2D],
            new(p[0x77], p[0x81], Signed(p, 0x61), p[0x56], Word(memory, 0x1F40), (p[0x70] & 1) != 0),
            Ladder: new(p[0x86], p[0x64]))
        {
            Contact2C = p[0x2C], DamageGate8A = p[0x8A]
        }.WithEquipment(memory[0x1FD0]);
        var armed = player with
        {
            Shot = new(p[0x50], p[0x57], p[0x58], p[0x35]),
            Arm = new(p[0x7E], p[0x8F], p[0xA5], p[0x69], p[0x33], p[0x5B])
            {
                Charged7D = p[0x7D], PaletteCountdown5A = p[0x5A], PaletteSelector82 = p[0x82],
                Stock8E = p[0x8E]
            }
        };
        if (preserveArm || player.Mode is 0x1E or 0x4E or 0x50 || p[0xA3] == 0x9E ||
            armed.MovingWithSecondArm || armed.ResumingArmCharge ||
            armed is { Arm.Weapon33: 0x10, Shot.Timer50: 255 } ||
            player.Mode is 8 or 0x54 && p[0x8E] == 0 && p[0x8F] == 2 && p[0x58] == 0)
            player = armed;
        var armor = X2SpriteArmor.Read(memory, beforeCopy: true);
        return new(clock, loader, tiles, bindings, Word(p, 0x36), Word(memory, X2SceneMemory.SeedAddress),
            memory[0x9CC], player, Word(memory, 0x1E5D), Word(memory, 0x1E60), Word(memory, 0x1E9D), Word(memory, 0x1EA0))
        {
            // $00:E645..E64D installs these signed additions independently
            // from the current BG2 coordinates. Both survive a scheduler return.
            backgroundOffsetX = Signed(memory, 0x1EA2),
            backgroundOffsetY = Signed(memory, 0x1EA4),
            Checkpoint = memory[0x1FB4],
            lockedFall = new(p[0x6E], p[0x73], p[0xA3], p[0xA2], p[0x5E], p[0x6A]),
            weaponStock = memory.Slice(0x1FB9, 21).ToArray(),
            selectedWeapon = player.Arm.Weapon33,
            selectedEnergy = player.Arm.Weapon33 is > 0 and <= 20 ? memory[0x1FB9 + player.Arm.Weapon33] : null,
            activeArmor = armor.ActiveMask,
            pendingArmor = armor.PendingMask
        };
    }

    /// <summary>
    /// Consume one display sample. A pending $09CE resumes without a second
    /// NMI. If a blocked NMI or a discarded decoder post spent a display
    /// inside the preceding pass, return null without sampling
    /// the pad, advancing the clock, stepping any actor or drawing RNG.
    /// </summary>
    public X2MainAdmission? BeginDisplay(ushort rawPad, X2NmiAudioState audio = default)
    {
        if (Phase == X2NormalGameplayPhase.Discarded)
        {
            // Skip the blocked display. A later normal post may already
            // have suspended slot six before the host regained control.
            Phase = Loader.DisplaySignalPending ? X2NormalGameplayPhase.Retained : X2NormalGameplayPhase.Waiting;
            return null;
        }
        if (Phase is not (X2NormalGameplayPhase.Waiting or X2NormalGameplayPhase.Retained) ||
            (Phase == X2NormalGameplayPhase.Retained) != Loader.DisplaySignalPending)
            throw new InvalidOperationException("Finish the current X2 gameplay pass before the next display.");
        Phase = X2NormalGameplayPhase.Faulted;
        var admitted = X2NormalPlayerAdmission.Run(Clock, Loader, rawPad, Held, Seed, bindings, Tiles.Sizes, audio);
        Accept(admitted);
        return admitted;
    }

    private void Accept(X2MainAdmission admitted)
    {
        if (admitted.NmiEntry.HasValue)
            Tiles.Clear();
        Held = admitted.Controller.Held;
        Pressed = admitted.Controller.Pressed;
        Seed = admitted.Controller.Seed;
        Phase = X2NormalGameplayPhase.Player;
    }

    /// <summary>
    /// $CE75..CEA8. The returned sprite transfers are already queued. The
    /// host uses newly occupied slots to initialize the corresponding actors.
    /// </summary>
    public X2PlayerDispatchWork DispatchPlayer(ulong smallSlots, Func<ushort, ushort, byte> readTile,
        bool canStartDashShot = false, ushort? weaponSlots = null) =>
        DispatchPlayerCore(smallSlots, readTile, canStartDashShot, weaponSlots, null);

    internal X2PlayerDispatchWork DispatchChargingPlayer(ulong smallSlots,
        Func<ushort, ushort, byte> readTile, X2BusterChargeControl charge, bool armUpgrade)
    {
        ArgumentNullException.ThrowIfNull(charge);
        return DispatchPlayerCore(smallSlots, readTile, false, null, charge, armUpgrade);
    }

    internal X2PlayerDispatchWork DispatchSelectedWeapon(ulong smallSlots, Func<ushort, ushort, byte> readTile,
        bool armUpgrade, ReadOnlySpan<byte> bank06, ushort weaponSlots, X2ChargeParticleTask particle)
    {
        if (bank06.Length != 0x8000 || weaponStock.Length != 21)
            throw new ArgumentException("A live X2 inventory and bank $06 are required.");
        return DispatchEntrySelection(smallSlots, readTile, armUpgrade, weaponSlots, particle, bank06);
    }

    internal X2PlayerDispatchWork DispatchEntrySelection(ulong smallSlots, Func<ushort, ushort, byte> readTile,
        bool armUpgrade, ushort weaponSlots, X2ChargeParticleTask particle, ReadOnlySpan<byte> bank06 = default)
    {
        if (weaponStock.Length != 21)
            throw new NotSupportedException("The X2 selector needs the live weapon inventory.");
        var work = DispatchPlayerCore(smallSlots, readTile, false, weaponSlots, null, armUpgrade, bank06,
            selectWeapon: true);
        if (work.ChargeParticleRequested)
            Player = Player with { Arm = Player.Arm with { TriggerA5 = particle.Request(Player.Arm.TriggerA5) } };
        return work;
    }

    private X2PlayerDispatchWork DispatchPlayerCore(ulong smallSlots, Func<ushort, ushort, byte> readTile,
        bool canStartDashShot, ushort? weaponSlots, X2BusterChargeControl? charge, bool armUpgrade = false,
        ReadOnlySpan<byte> selectionBank = default, bool selectWeapon = false)
    {
        Start(X2NormalGameplayPhase.Player);
        bool held = heldSubstateA6.HasValue && lockedFall.Lock6E != 0;
        if (!held)
        {
            previousX = X;
            previousY = Y;
        }
        Charge(held ? X2MainActorWorkPlanner.HeartEntryMasterCycles : X2MainActorWorkPlanner.NormalEntryMasterCycles);
        LogicCounter = unchecked((byte)(LogicCounter + 1)); // $CE8C before $CEA4.
        var input = new X2PlayerDispatchInput(Held, Pressed, LogicCounter, smallSlots, Seed,
            canStartDashShot, weaponSlots);
        X2PlayerDispatchWork work;
        if (heldSubstateA6 is byte saved)
        {
            if (charge != null)
                throw new NotSupportedException("The X2 heart pause expects an existing arm charge.");
            if (held)
                work = X2PlayerDispatchWorkPlanner.MeasureHeartPause(Player, input, ref lockedFall, heldLowHealth);
            else
            {
                work = X2PlayerDispatchWorkPlanner.RestoreHeartFall(Player, input, readTile, lockedFall, saved);
                heldSubstateA6 = null;
                lockedFall = lockedFall with { ActionA3 = 0 };
            }
        }
        else if (selectWeapon)
        {
            ushort inventory = 0;
            for (int slot = 1; slot <= 10; slot++)
                if ((weaponStock[2 * slot] & 64) != 0)
                    inventory |= (ushort)(1 << slot);
            if (selectedWeapon != Player.Arm.Weapon33)
                throw new InvalidOperationException("The selected weapon and player disagree.");
            work = Player.Shot.ChargeMode58 == 0 && (Held & 0x4000) == 0
                ? X2PlayerDispatchWorkPlanner.MeasureIdleWeapon(Player, input, readTile,
                    Loader.Queue, selectionBank, inventory, armUpgrade)
                : X2PlayerDispatchWorkPlanner.MeasureHeldWeapon(Player, input, readTile,
                    Loader.Queue, selectionBank, inventory, armUpgrade);
            selectedWeapon = work.Player.Arm.Weapon33;
            selectedEnergy = selectedWeapon == 0 ? null : weaponStock[selectedWeapon];
        }
        else
            work = charge == null
                ? X2PlayerDispatchWorkPlanner.MeasureNormal(Player, input, readTile)
                : MeasureEntryCharge(input, readTile, charge, armUpgrade);
        Charge(work.IntrinsicMasterCycles);
        if (work.WallDust is X2WallSlideParticle particle)
            Seed = particle.Seed;
        if (charge == null) Loader.Queue.Append(work.Transfers);
        Loader.Queue.ApplyArmDisplay(work.ArmDisplay, work.ArmRequest is { First: false });
        if (work.RefreshArmor)
            pendingArmor = activeArmor;
        Player = work.Player;
        Phase = X2NormalGameplayPhase.Terrain;
        return work;
    }

    /// <summary>
    /// Dispatch the airborne arm action and its two weapon pools. Supply
    /// the returned handler spans to ResolvePlayer and merge its sprite
    /// queues with the other actors in slot order before CompleteDisplay.
    /// </summary>
    public X2ArmFlightWork DispatchAirborneBuster(X2AirborneBusterTask task, ulong smallSlots,
        Func<ushort, ushort, byte> readTile, ReadOnlySpan<byte> bank05 = default, ushort resourceBase = 0) =>
        DispatchAirborneBuster(task, smallSlots, readTile, out _, bank05, resourceBase);

    /// <summary>Also return the player's dispatch so the small-object
    /// owner can account for an air-dash spark before camera placement.</summary>
    public X2ArmFlightWork DispatchAirborneBuster(X2AirborneBusterTask task, ulong smallSlots,
        Func<ushort, ushort, byte> readTile, out X2PlayerDispatchWork dispatch,
        ReadOnlySpan<byte> bank05 = default, ushort resourceBase = 0)
    {
        ArgumentNullException.ThrowIfNull(task);
        dispatch = DispatchPlayer(smallSlots, readTile, weaponSlots: task.WeaponMask);
        Phase = X2NormalGameplayPhase.Faulted;
        var flight = task.Visit(dispatch, CameraX, CameraY, Loader.Queue,
            bank05.IsEmpty ? X2PlayerGraphicsData.Bank05 : bank05, resourceBase);
        Player = flight.Player;
        Phase = X2NormalGameplayPhase.Terrain;
        return flight;
    }

    /// <summary>Admit a sole charge effect between the weapon and terrain
    /// passes. The $0B48 scan includes the retiring visit on button release.</summary>
    public X2LatePlayerWork ResolveChargingPlayer(byte floorState2F, byte skip64,
        Func<ushort, ushort, byte> readTile, X2ChargeParticleTask particle,
        SnesBusterChargeControl.State charge, byte health, bool arms) =>
        ResolveChargingPlayer(floorState2F, skip64, readTile, particle, charge, health, arms, []);

    public X2LatePlayerWork ResolveChargingPlayer(byte floorState2F, byte skip64,
        Func<ushort, ushort, byte> readTile, X2ChargeParticleTask particle,
        SnesBusterChargeControl.State charge, byte health, bool arms, ReadOnlySpan<int> pool0D18,
        ReadOnlySpan<int> pool10D8 = default) =>
        ResolveChargingPlayer(floorState2F, skip64, readTile, particle, charge, health, arms, pool0D18, pool10D8, []);

    internal X2LatePlayerWork ResolveChargingPlayer(byte floorState2F, byte skip64,
        Func<ushort, ushort, byte> readTile, X2ChargeParticleTask particle,
        SnesBusterChargeControl.State charge, byte health, bool arms, ReadOnlySpan<int> pool0D18,
        ReadOnlySpan<int> pool10D8, ReadOnlySpan<int> pool1518, ReadOnlySpan<int> pool1318 = default)
    {
        VisitChargeParticle(particle, charge, health, arms);
        return ResolvePlayer(floorState2F, skip64, readTile, pool10D8: pool10D8,
            pool0B48: particle.HandlerMasterCycles == 0 ? [] : [particle.HandlerMasterCycles],
            pool0D18: pool0D18, pool1518: pool1518, pool1318: pool1318);
    }

    internal void VisitChargeParticle(X2ChargeParticleTask particle, SnesBusterChargeControl.State charge,
        byte health, bool arms)
    {
        ArgumentNullException.ThrowIfNull(particle);
        if (Phase != X2NormalGameplayPhase.Terrain)
            throw new InvalidOperationException("Expected the X2 effect pass before terrain.");
        var trigger = particle.Visit(Player.Arm.TriggerA5, charge, health, arms,
            (ushort)(Player.Motion.XRaw >> 8), (ushort)(Player.Motion.YRaw >> 8), Player.Flags11, CameraX, CameraY);
        Player = Player with { Arm = Player.Arm with { TriggerA5 = trigger } };
    }

    // $29:D298 updates the player's gravity for the next movement visit.
    internal void SetFieldGravity(byte gravity)
    {
        if (Phase != X2NormalGameplayPhase.Actors || gravity is not (32 or 64 or 128))
            throw new InvalidOperationException("Expected a magnetic field gravity in the X2 actor pass.");
        Player = Player with { Motion = Player.Motion with { GravityY = gravity } };
    }

    /// <summary>
    /// $CEA8..CF26, including the five active-handler scans. Handles
    /// flat floor landings and ordinary side contact while rising.
    /// </summary>
    public X2LatePlayerWork ResolvePlayer(byte floorState2F, byte skip64, Func<ushort, ushort, byte> readTile,
        ReadOnlySpan<int> pool10D8 = default, ReadOnlySpan<int> pool0B48 = default, ReadOnlySpan<int> pool1318 = default,
        ReadOnlySpan<int> pool1518 = default, ReadOnlySpan<int> pool0D18 = default)
    {
        Start(X2NormalGameplayPhase.Terrain);
        Charge(X2MainActorWorkPlanner.BetweenPlayerCalls(pool10D8, pool0B48, pool1318, pool1518, pool0D18));
        return ResolveTerrain(floorState2F, skip64, readTile);
    }

    private X2LatePlayerWork ResolveTerrain(byte floorState2F, byte skip64, Func<ushort, ushort, byte> readTile)
    {
        // $CEC0, $D01F and $D15D store the most recent collision byte
        // for each axis. These offsets are the two supported $CD5E boxes.
        ArgumentNullException.ThrowIfNull(readTile);
        byte slope = Player.Slope2E, sideTile = Player.SideTile2D;
        bool dry = false;
        byte Sample(ushort x, ushort y)
        {
            byte tile = readTile(x, y);
            if (unchecked((short) (y - Y)) is -1 or -10 or 8)
                sideTile = tile;
            else
            {
                slope = tile;
                // $D0C4/$D22A restore both dry-air constants. A wall
                // slide initializes its own velocity with zero gravity.
                if ((tile & 63) is 0 or 0x0F or 0x10)
                    dry = true;
                if ((tile & 63) is 0x0D or 0x0E)
                    throw new NotSupportedException("Water changes the X2 terrain motion profile.");
            }
            return tile;
        }
        bool launch = Player.Mode == 6 && Player.Substate == 0;
        var work = X2LatePlayerWorkPlanner.Measure(previousX, previousY, X, Y, Player.Motion.VelocityY,
            Player.Flags11, launch ? (byte) 8 : floorState2F, skip64, Player.Descriptor20, Sample);
        byte contacts = work.Contacts2B ?? Player.Contacts2B;
        // A jump can reach the floor on the visit where its vertical
        // speed changes sign. The airborne Burner uses a short box.
        bool airborne = Player.Mode == 8 || Player is { Mode: 6, Substate: 2, Motion.VelocityY: < 0 } ||
            Player is { Mode: 0x5E, Substate: 1, Descriptor20: 0xB045,
                Shot.Active35: 1, Arm: { Weapon33: 0x10, Charged7D: 1 } };
        bool landing = airborne && Player.Contacts2B == 0 && contacts == 4 && Player.Motion.VelocityY <= 0;
        bool rising = Player.Mode == 6 && !launch && Player.Motion.VelocityY > 0 &&
            (contacts == 0 || contacts == ((Player.Flags11 & 0x40) != 0 ? 1 : 2));
        bool slide = Player.Mode == 0x12 && contacts == (Player.Timers.StepTime == 0x40 ||
            Player.Substate == 0 && (Player.Flags11 & 0x40) != 0 ? 1 : 2);
        bool lostSlide = Player.Mode == 0x12 && Player.Substate == 2 && contacts == 0;
        bool fallSide = Player.Mode == 8 && Player.Substate == 2 && Player.Motion.VelocityY <= 0 &&
            Player.Motion.VelocityX != 0 && Player.Contacts2B == 0 && contacts == (Player.Motion.VelocityX > 0 ? 1 : 2);
        bool kick = Player.Mode == 0x10 && Player.Substate == 0 && contacts == 0;
        // $9B17 tests the ceiling before moving. A side hit alone
        // keeps the kick velocity and facing, even on the opposite wall.
        bool kickSide = Player.Mode == 0x10 && Player.Substate == 4 && Player.Motion.VelocityY > 0 &&
            Player.Motion.VelocityX != 0 && (contacts == 0 || contacts == (Player.Motion.VelocityX > 0 ? 1 : 2));
        bool ceiling = (Player is { Mode: 0x10, Substate: 4 } or { Mode: 6, Substate: 2 }) &&
            Player.Motion.VelocityY > 0 &&
            Player.Contacts2B == 0 && contacts == 8;
        bool clearCeiling = Player.Mode == 8 && Player.Substate == 0 && Player.Contacts2B == 8 && contacts == 0;
        // A walking player can reach a wall and follow the slope on
        // the same sweep. Coming to rest removes just the side bit.
        bool groundSide = floorState2F == 0 && (
            Player is { Mode: 4, Substate: 2, Contacts2B: 4 } && Player.Motion.VelocityX != 0 &&
                contacts == (Player.Motion.VelocityX > 0 ? 5 : 6) ||
            Player is { Mode: 0, Substate: 0, Contacts2B: 5 or 6 } && contacts == 4 && work.X == X);
        bool lateral = rising || slide || fallSide || kickSide || groundSide;
        // A grounded sweep follows the center height and may return to
        // flat terrain. Speed and subpixel position survive both changes.
        bool trackFloor = (groundSide || contacts == 4 && Player.Contacts2B == 4) && floorState2F == 0 &&
            (slope is >= 1 and <= 12 || Player.Slope2E is >= 1 and <= 12);
        bool walkOff = Player is { Mode: 4, Substate: 2, Contacts2B: 4 } && floorState2F == 0 && contacts == 0;
        if ((work.X != X && !lateral) || (work.Y != Y && !landing && !ceiling && !trackFloor) ||
            (!landing && !walkOff && !lateral && !lostSlide && !kick && !ceiling && !clearCeiling &&
                contacts != (launch ? 0 : Player.Contacts2B)))
            throw new NotSupportedException("Unreviewed X2 terrain contact or correction.");

        // $CF7D, $D0DC and $D242 write integer words only. Speed stays
        // live through contact. $D5A9 clears drift on landing.
        var motion = Player.Motion;
        motion = motion with { XRaw = (work.X << 8) | (motion.XRaw & 255),
            YRaw = (work.Y << 8) | (motion.YRaw & 255),
            GravityY = dry ? (byte) 64 : motion.GravityY, TerminalY = dry ? (short) -1408 : motion.TerminalY,
            SurfaceDrift = (contacts & 4) != 0 ? (short) 0 : motion.SurfaceDrift };
        Player = Player with { Motion = motion, Contacts2B = contacts, SideTile2D = sideTile, Slope2E = slope };
        Charge(work.IntrinsicMasterCycles);
        Charge(X2MainActorWorkPlanner.AfterLatePlayerMasterCycles);
        Phase = X2NormalGameplayPhase.Camera;
        return work;
    }

    /// <summary>$CF26..CF2F. Advance the supplied bounds and post each layer's tile work once.</summary>
    public X2ForegroundCameraWork TrackCamera(X2CameraBoundsControl bounds) => TrackCamera(bounds, null);

    /// <summary>Supply an anchor only while the direct background routine is active.</summary>
    public X2ForegroundCameraWork TrackCamera(X2CameraBoundsControl bounds, X2BackgroundAnchor? anchor)
    {
        Start(X2NormalGameplayPhase.Camera);
        previousCameraX = CameraX;
        previousCameraY = CameraY;
        var foreground = X2TrackingCameraWorkPlanner.AppendForeground(Tiles, bounds,
            CameraX, CameraY, X, Y, previousX, previousY);
        // $E0B0/$E0CC overwrite the integer word after the weapon
        // pass. Keep the fraction, velocity and already submitted aura.
        if (foreground.PlayerX != X)
            Player = Player with
            {
                Motion = Player.Motion with { XRaw = (foreground.PlayerX << 8) | (Player.Motion.XRaw & 255) }
            };
        Charge(foreground.IntrinsicMasterCycles);
        Charge(anchor?.AdjustmentMasterCycles ?? X2TrackingCameraWorkPlanner.NoBackgroundAdjustmentMasterCycles);
        var background = anchor is { } direct
            ? Tiles.AppendDirectBackground(BackgroundX, BackgroundY, foreground.X, foreground.Y, direct)
            : Tiles.AppendHalfSpeedBackground(BackgroundX, BackgroundY,
                foreground.X, foreground.Y, backgroundOffsetX, backgroundOffsetY);
        Charge(background.IntrinsicMasterCycles);
        CameraX = foreground.X;
        CameraY = foreground.Y;
        BackgroundX = background.X;
        BackgroundY = background.Y;
        bounds.CompleteUpdate(CameraX, CameraY, X, Y, previousX, previousY);
        Phase = X2NormalGameplayPhase.Actors;
        return foreground;
    }

    /// <summary>Actor RNG draw. The corresponding handler work includes its CPU cost.</summary>
    public ushort NextRandom()
    {
        if (Phase is not (X2NormalGameplayPhase.Terrain or X2NormalGameplayPhase.Actors))
            throw new InvalidOperationException("Expected an admitted X2 actor visit.");
        return Seed = X2NormalPlayerAdmission.NextSeed(Seed);
    }

    /// <summary>
    /// $CF2F..80F8. The host supplies the small actors' intrinsic handler
    /// work, current triggers and priority lists in dispatch order. Returned
    /// visits describe trigger state changes for the host. Object and palette
    /// requests are already applied. During a heart pause, pass only
    /// handlers that keep running and specify how many hidden owners
    /// skip submission. Triggers with ordinary headers stay unchanged.
    /// The $1F4F acquisition byte can remain set after the actor lock clears.
    /// NmiEntry and NmiDuration describe only
    /// normal decoder service. A blocked sprite NMI leaves the queues intact.
    /// Supply the six $E8..ED counts to locate an interrupt in a nonempty
    /// priority list. They exclude the fixed slots and X and follow the
    /// two spans. The imported slots follow this visit's live player pose.
    /// Supply the complete $1518..1817 bank after the item pass to check
    /// live links or allocate a placed extra life. Consume a nonempty
    /// placements.ItemSlots before the next item pass.
    /// </summary>
    public X2NormalDisplayResult CompleteDisplay(ReadOnlySpan<byte> image, byte stage,
        ReadOnlySpan<int> smallHandlers, ReadOnlySpan<X2GraphicsTrigger> triggers,
        byte life, byte maximumLife, bool visible,
        ReadOnlySpan<X2Cx4SpriteRecord> beforePlayer, ReadOnlySpan<X2Cx4SpriteRecord> afterPlayer,
        bool previousResident, bool commandResident, ushort validationWord = 0, X2NmiAudioState audio = default,
        bool requireNewObjectList = false, X2TriggerPlacementBuffer? placements = null,
        ReadOnlySpan<ushort> permanentItemLinks = default, ReadOnlySpan<ushort> enemyLinks = default,
        ReadOnlySpan<byte> priorityCounts = default, ReadOnlySpan<byte> itemSlots = default,
        int heldHiddenSmall = 0, byte acquisition = 0)
    {
        bool held = Phase == X2NormalGameplayPhase.HeldActors;
        Start(held ? X2NormalGameplayPhase.HeldActors : X2NormalGameplayPhase.Actors);
        X2GraphicsTriggerVisit[] visits;
        if (held)
        {
            if (triggers.Length > 16)
                throw new ArgumentOutOfRangeException(nameof(triggers));
            Charge(X2MainActorWorkPlanner.HeartPauseSmallPools(smallHandlers, heldHiddenSmall));
            visits = new X2GraphicsTriggerVisit[triggers.Length];
            for (int i = 0; i < triggers.Length; i++)
                visits[i] = new(0, false, triggers[i].Side) { Held = true };
        }
        else
        {
            if (heldHiddenSmall != 0)
                throw new ArgumentException("Hidden owners need the held scan.", nameof(heldHiddenSmall));
            Charge(X2GraphicsTriggerWorkPlanner.NormalPoolSelectionMasterCycles);
            Charge(X2SmallObjectWorkPlanner.ScanNormal(smallHandlers));
            Charge(X2GraphicsTriggerWorkPlanner.NormalPoolSelectionMasterCycles);
            visits = VisitTriggers(image, stage, triggers, placements?.EntryLocks);
            Charge(X2GraphicsTriggerWorkPlanner.ScanNormal(visits));
        }
        if (requireNewObjectList && Loader.Phase != X2ObjectGraphicsPhase.Requested)
            throw new NotSupportedException("A pending X2 object list must be restored before its visit.");

        // $DB4B releases retired triggers. Collected permanent pickups
        // use $DB5C instead and keep their placement occupied.
        if (permanentItemLinks.Length > 16)
            throw new ArgumentOutOfRangeException(nameof(permanentItemLinks));
        if (enemyLinks.Length > 15)
            throw new ArgumentOutOfRangeException(nameof(enemyLinks));
        Span<ushort> links = stackalloc ushort[16 + 16 + 15];
        permanentItemLinks.CopyTo(links);
        enemyLinks.CopyTo(links[permanentItemLinks.Length..]);
        int linked = permanentItemLinks.Length + enemyLinks.Length;
        for (int i = 0; i < triggers.Length; i++)
        {
            if (visits[i].Retired)
                placements?.Release(triggers[i].Slot);
            else if (triggers[i].Linked && triggers[i].PlacementAddress != 0)
                links[linked++] = triggers[i].PlacementAddress;
        }

        Span<X2Cx4SpriteRecord> records = stackalloc X2Cx4SpriteRecord[64];
        int count = ComposeRecords(visible, beforePlayer, afterPlayer, records, out var armor);
        var spriteTiming = new X2GraphicsInterruptTiming(Clock);
        var preparation = new X2SpritePreparationClock(spriteTiming, armor: armor);
        long armorEntry = Clock.MasterCycles;
        var arrivals = preparation.BeforeLists(previousCameraX, previousCameraY, CameraX, CameraY, life, maximumLife,
            image.Length >= 0x2A * 0x8000 ? image.Slice(0x29 * 0x8000, 0x8000) : default, stage, links[..linked], placements,
            afterTriggers: true, pause: X2SpriteCommandWorkPlanner.PauseGate(acquisition, Player.Arm.Active7E,
                life, (byte) (Pressed >> 8)),
            itemSlots: itemSlots, selectedEnergy: selectedEnergy);
        // $D5D1 redraws the equipped weapon bar and clears its dirty bit.
        // Unselected stocks keep their flag until their own first redraw.
        if (selectedEnergy is byte energy)
            selectedEnergy = weaponStock[selectedWeapon] = (byte)(energy & 127);
        pendingArmor = 0;
        preparation.Run(beforePlayer.Length, visible, afterPlayer.Length, priorityCounts);
        bool stageEntry = Player.Mode == 0x22 || placements?.Columns != null;
        var work = image.IsEmpty && stageEntry && count != 0
            ? X2Cx4SpriteWork.StageEntry(CameraY, records[..count])
            : X2Cx4SpriteWork.Measure(image, CameraY, 16, records[..count]);
        long commandEntry = Clock.MasterCycles;
        var sprites = X2SpriteCommandClock.RunPrepared(spriteTiming, work, previousResident, commandResident);
        long commandReturn = Clock.MasterCycles;
        preparation.ReturnToSlotOne(knownCleanup: true, continueScan: true);
        var slotOne = Loader.Phase;
        var transfer = image.IsEmpty && placements?.Columns != null && slotOne != X2ObjectGraphicsPhase.Inactive
            ? Loader.VisitPrepared(X2EntryObjectLoads.Read(Loader.Stage, Loader.LoadSet), validationWord)
            : Loader.Visit(image, validationWord);
        preparation.ScanToDecoder(slotOne, transfer);

        var timing = new X2GraphicsDecodeClock(Loader, spriteTiming);
        timing.SetNextNmi(Tiles.Sizes, audio);
        long acknowledgement = Clock.MasterCycles;
        timing.Dispatch();
        long entry = Clock.MasterCycles;
        bool discarded = spriteTiming.Count != 0;
        while (Loader.DecoderBoundary != X2GraphicsDispatchBoundary.BetweenPasses)
            discarded |= timing.Advance().DiscardedDisplaySignal;
        if (spriteTiming.Count + timing.NmiCount > 1 &&
            !(spriteTiming.Count == 1 && timing.NmiCount == 1 && Loader.DisplaySignalPending))
            throw new NotSupportedException("Multiple interrupted displays require an extended X2 pass.");
        if (timing.NmiCount != 0)
            Tiles.Clear();
        Phase = discarded ? X2NormalGameplayPhase.Discarded :
            Loader.DisplaySignalPending ? X2NormalGameplayPhase.Retained : X2NormalGameplayPhase.Waiting;
        return new(sprites, visits, entry, timing.NmiCount == 0 ? null : timing.LastNmiEntry,
            timing.LastHandler.ElapsedMasterCycles, discarded)
        {
            SubmittedQueue = timing.SubmittedQueue,
            BlockedNmi = preparation.Interruption,
            SlotAcknowledgement = acknowledgement,
            ArmorEntry = armorEntry,
            PostMain = arrivals.PostMain,
            ListsEntry = arrivals.Lists,
            CommandEntry = commandEntry,
            CommandReturn = commandReturn,
            EventScanEntry = arrivals.EventScan,
            HudEntry = arrivals.Hud
        };
    }

    // $D36D visits $E8..EA, body, legs, arms, X and then $EB..ED.
    // Each list is already in owner order. Sorting by the $11 field
    // would lose that order when two actors share an OBJ priority.
    internal int ComposeRecords(bool visible, ReadOnlySpan<X2Cx4SpriteRecord> beforePlayer,
        ReadOnlySpan<X2Cx4SpriteRecord> afterPlayer, Span<X2Cx4SpriteRecord> records, out X2SpriteArmor armor)
    {
        // $08:B97C also writes X's own group. The helmet sheet has
        // different component counts from the unarmored sheet.
        byte group = Player.HelmetEquipped ? (byte)0x18 : (byte)0;
        X2Cx4SpriteRecord? player = visible
            ? new(group, Player.Animation.FrameFlags, Player.Flags11, Y) { OwnerAddress = X2SceneMemory.PlayerAddress, X = X }
            : null;
        armor = X2SpriteArmor.Follow(activeArmor, pendingArmor, player);
        int count = checked(beforePlayer.Length + afterPlayer.Length + armor.RecordCount + (visible ? 1 : 0));
        if (count > 64)
            throw new ArgumentException("The X2 record buffer holds at most 64 slots.");
        beforePlayer.CopyTo(records);
        armor.CopyTo(records[beforePlayer.Length..]);
        if (player.HasValue)
            records[beforePlayer.Length + armor.RecordCount] = player.Value;
        afterPlayer.CopyTo(records[(count - afterPlayer.Length)..]);
        return count;
    }

    private X2GraphicsTriggerVisit[] VisitTriggers(ReadOnlySpan<byte> image, byte stage,
        ReadOnlySpan<X2GraphicsTrigger> triggers, X2EntryCameraLock?[]? entryLocks)
    {
        if (triggers.Length > 16)
            throw new ArgumentOutOfRangeException(nameof(triggers));
        var visits = new X2GraphicsTriggerVisit[triggers.Length];
        var view = new X2TriggerView(stage, X, Y, CameraX, CameraY);
        for (int i = 0; i < triggers.Length; i++)
        {
            var actor = triggers[i];
            X2GraphicsTriggerVisit visit;
            if (!image.IsEmpty)
                visit = X2GraphicsTriggerWorkPlanner.Visit(actor, view with { Checkpoint = Checkpoint },
                    image.Slice(2 * 0x8000, 0x8000), image.Slice(6 * 0x8000, 0x8000), Loader.Queue);
            else if (actor.Id is 0x15 or 0x18 && entryLocks != null)
                visit = X2GraphicsTriggerWorkPlanner.Visit(actor, view, [], []);
            else if (entryLocks != null && actor.Slot < entryLocks.Length && entryLocks[actor.Slot] is { } gate)
                visit = gate.Visit(actor, view);
            else throw new NotSupportedException("An X2 trigger needs its stage metadata.");
            if (visit.CheckpointWrite is byte checkpoint) Checkpoint = checkpoint;
            if (visit.LoadSet is byte set)
                Loader.Request(stage, set);
            visits[i] = visit;
        }
        return visits;
    }

    private void Start(X2NormalGameplayPhase phase)
    {
        if (Phase != phase)
            throw new InvalidOperationException($"Expected X2 gameplay phase {phase}.");
        Phase = X2NormalGameplayPhase.Faulted;
    }

    private void Charge(int work)
    {
        if (Clock.AdvanceCpuWork(work).VBlankEdges != 0)
            throw new NotSupportedException("Unmodeled X2 interrupt in ordinary main or slot-one work.");
    }
}
