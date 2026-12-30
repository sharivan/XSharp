using System.Buffers.Binary;
using XSharp.Engine.Parity;
using XSharp.Engine.Players;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Gameplay.X2;

/// <summary>Live state at the enemy pass, after the player and before the camera.</summary>
public readonly record struct X2LockedFallOwner(ushort X, ushort Y, bool GraphicsBusy,
    X2BackgroundAnchor UnregisteredBackground);

/// <summary>The actor supplies its own dispatch work and any registration for this visit.</summary>
public readonly record struct X2LockedFallVisit(int IntrinsicMasterCycles, X2BackgroundAnchor? Background = null);

/// <summary>Arrivals around camera dispatch and uploads posted before NMI ($A1/$A2/$A6).</summary>
public readonly record struct X2LockedFallPass(X2NormalStagePass Stage, long CameraEntry, long CameraReturn,
    bool PalettePending, byte PlayerPaletteRequests, int TileQueueBytes);

/// <summary>
/// X2 USA locked fall with one gate owner in the enemy pool, optional charge
/// particle, palette tasks and camera triggers. The supplied gameplay
/// clock already owns the running graphics loader and its interrupt
/// phase. The host advances its actor once in the callback, never from
/// a display count. Use named snapshots for a mid-fall save. Neither the initial RAM
/// image nor the callback are retained.
/// </summary>
[Serializable]
public sealed partial class X2LockedFallStageTasks
{
    private readonly X2CameraBoundsControl bounds = new();
    private readonly X2PaletteUploadTask[] palettes;
    private readonly ushort[] paletteLinks;
    private readonly ushort[] enemyLinks;
    private readonly byte stage, life, maximumLife, floorState, skip;
    private readonly bool visible;
    private readonly ulong occupiedSmall;
    private readonly ushort occupiedEnemies;
    private ushort occupiedTriggers, previousX, previousY;
    private X2GraphicsTrigger[] triggers;

    public X2NormalGameplayClock Gameplay { get; }
    public X2ChargeParticleTask Particle { get; }
    public SnesBusterChargeControl.State Charge => new(Gameplay.Player.Shot.Charge57,
        Gameplay.Player.Shot.ChargeMode58, Gameplay.Player.Arm.PaletteTimer5B,
        Gameplay.Player.Arm.PaletteCountdown5A, Gameplay.Player.Arm.PaletteSelector82);
    public ReadOnlySpan<X2PaletteUploadTask> Palettes => palettes;
    public ReadOnlySpan<X2GraphicsTrigger> Triggers => triggers;
    public bool Faulted { get; private set; }

    public X2LockedFallStageTasks(X2NormalGameplayClock gameplay, ReadOnlySpan<byte> memory)
        : this(gameplay, memory, atPalette: false) { }

    private X2LockedFallStageTasks(X2NormalGameplayClock gameplay, ReadOnlySpan<byte> memory, bool atPalette)
    {
        ArgumentNullException.ThrowIfNull(gameplay);
        if (memory.Length != X2SceneMemory.BytesPerFrame)
            throw new ArgumentException("Expected 8 KiB of initial X2 work RAM.", nameof(memory));
        const int p = X2SceneMemory.PlayerAddress;
        if (gameplay.Phase is not (X2NormalGameplayPhase.Waiting or X2NormalGameplayPhase.Retained) ||
            memory[0xD0] != 2 || memory[0xD1] != 4 || memory[0xD2] != 4 ||
            memory[0x1F22] != 0 || memory[0x1F23] != 4 || memory[0x1F32] >= 128 ||
            Word(memory, 0x30) != (atPalette ? 3 : 0x0102) ||
            memory[0x1F24..0x1F2D].ContainsAnyExcept((byte) 0) ||
            memory[p + 1] != 2 || memory[p + 0x6E] != 0x80 || memory[p + 0x27] == 0 ||
            (memory[0x1FD0] & 2) != 0)
            throw new NotSupportedException("Expected a locked fall with a live HUD and unupgraded arms.");

        Gameplay = gameplay;
        stage = memory[0x1FAD];
        if (gameplay.Loader.Stage != stage || gameplay.Loader.Phase == X2ObjectGraphicsPhase.Inactive ||
            gameplay.Loader.LoadSet != memory[0x1F18] ||
            gameplay.LogicCounter != memory[0x9CC] || gameplay.Seed != Word(memory, 0x9D6))
            throw new ArgumentException("The current object task and gameplay state must belong to the same pass.");
        bounds.ImportInitialState(memory);
        previousX = Word(memory, 0x1EBA);
        previousY = Word(memory, 0x1EBC);
        life = memory[p + 0x27];
        maximumLife = memory[0x1FD1];
        visible = memory[p + 14] != 0;
        floorState = memory[p + 0x2F];
        skip = memory[p + 0x64];
        if (Charge != new SnesBusterChargeControl.State(memory[p + 0x57], memory[p + 0x58], memory[p + 0x5B],
            memory[p + 0x5A], memory[p + 0x82]))
            throw new ArgumentException("The buster state does not match the supplied gameplay pass.");
        Particle = X2ChargeParticleTask.FromInitialState(memory);

        var effects = new List<X2PaletteUploadTask>();
        var links = new List<ushort>();
        var gates = new List<X2GraphicsTrigger>();
        int owner = 0;
        foreach (var pool in X2SceneMemory.Pools)
        {
            // The clock and the particle already own the leading pools.
            if (pool.Start is p or 0x0AE8 or 0x0B48)
                continue;
            for (int a = pool.Start; a < pool.End; a += pool.Stride)
            {
                if (Word(memory, a) == 0)
                    continue;
                int slot = (a - pool.Start) / pool.Stride;
                if (pool.Start == 0x0D18) occupiedEnemies |= (ushort) (1 << slot);
                if (pool.Start == 0x1818) occupiedSmall |= 1UL << slot;
                if (pool.Start == 0x1D18) occupiedTriggers |= (ushort) (1 << slot);
                if (memory[a] == 0)
                    continue;
                byte id = memory[a + 10], parameter = memory[a + 11], routine = memory[a + 1];
                ushort link = Word(memory, a + 12);
                switch (pool.Start)
                {
                    case 0x0D18 when id == 0x0E && routine == 2 && owner == 0:
                        owner = a;
                        break;
                    case 0x1818 when id == 0x33 && routine is 2 or 4:
                        effects.Add(routine == 2 ? new(parameter) :
                            new(parameter, Word(memory, a + 20), memory[a + 19]));
                        if (link != 0) links.Add(link);
                        break;
                    case 0x1D18 when routine == 2:
                        gates.Add(new(id, parameter, routine, memory[a + 2], Word(memory, a + 5),
                            Word(memory, a + 8), link != 0, link, (byte) slot));
                        break;
                    default:
                        throw new NotSupportedException($"Unsupported X2 actor 0x{id:X2} at 0x{a:X4}.");
                }
            }
        }
        if (owner == 0)
            throw new NotSupportedException("A locked fall requires its live gate owner.");

        ownerSlot = (byte) ((owner - 0xD18) / 64);
        ushort placement = Word(memory, owner + 12);
        enemyLinks = placement != 0 ? [placement] : [];
        palettes = effects.ToArray();
        paletteLinks = links.ToArray();
        triggers = gates.ToArray();
    }

    /// <summary>
    /// Consume one display request. A null result means the previous
    /// dispatch already used this display. The owner runs before slot one.
    /// The client must leave this path before assembly or a new admission.
    /// </summary>
    public X2LockedFallPass? Advance(ReadOnlySpan<byte> image, ushort rawPad,
        Func<ushort, ushort, byte> readTile, Func<X2LockedFallOwner, X2LockedFallVisit> visitOwner,
        bool previousResident, bool commandResident)
    {
        if (Faulted)
            throw new InvalidOperationException("This X2 locked fall encountered an unsupported path.");
        ArgumentNullException.ThrowIfNull(readTile);
        ArgumentNullException.ThrowIfNull(visitOwner);
        if (image.Length < 0x30 * 0x8000 || image.Length % 0x8000 != 0)
            throw new ArgumentException("Supply the headerless X2 image including bank 2F.", nameof(image));

        Faulted = true;
        var admission = Gameplay.BeginDisplay(rawPad);
        if (!admission.HasValue)
        {
            Faulted = false;
            return null;
        }

        long entry = Gameplay.Clock.MasterCycles;
        // The player is the single saved charge state. Both consumers must
        // reach the same timer and selector before advancing the effects.
        var charge = new X2BusterChargeControl();
        charge.Restore(Charge);
        Gameplay.DispatchLockedFall(occupiedSmall, life, maximumLife, charge);
        if (Charge != charge.Snapshot)
            throw new InvalidOperationException("X2 arm display and charge diverged during the locked fall.");
        ushort x = (ushort) (Gameplay.Player.Motion.XRaw >> 8);
        ushort y = (ushort) (Gameplay.Player.Motion.YRaw >> 8);
        var actor = visitOwner(new(x, y, Gameplay.Loader.Phase != X2ObjectGraphicsPhase.Inactive,
            X2BackgroundAnchor.Retain(previousX, previousY)));
        Gameplay.ResolveChargingPlayer(floorState, skip, readTile, Particle, charge.Snapshot,
            life, false, [actor.IntrinsicMasterCycles]);
        var tail = FinishDisplay(image, actor.Background, previousResident, commandResident);
        return new X2LockedFallPass(new(admission.Value, entry, tail.Display), tail.CameraEntry, tail.CameraReturn,
            tail.PalettePending, tail.PlayerPaletteRequests, tail.TileQueueBytes);
    }

    private X2LockedFallTail FinishDisplay(ReadOnlySpan<byte> image, X2BackgroundAnchor? anchor,
        bool previousResident, bool commandResident)
    {
        ushort x = (ushort) (Gameplay.Player.Motion.XRaw >> 8);
        ushort y = (ushort) (Gameplay.Player.Motion.YRaw >> 8);
        previousX = Gameplay.BackgroundX;
        previousY = Gameplay.BackgroundY;
        long cameraEntry = Gameplay.Clock.MasterCycles;
        Gameplay.TrackCamera(bounds, anchor);
        long cameraReturn = Gameplay.Clock.MasterCycles;

        Span<int> handlers = stackalloc int[palettes.Length];
        for (int i = 0; i < handlers.Length; i++)
            handlers[i] = palettes[i].Visit(Gameplay.Loader.Queue, image.Slice(5 * 0x8000, 0x8000),
                image.Slice(6 * 0x8000, 0x8000), stage, x, y, life).IntrinsicMasterCycles;

        var placements = new X2TriggerPlacementBuffer(occupiedTriggers, occupiedEnemies, true,
            occupiedSmall, paletteLinks);
        byte count = Particle.Submitted ? (byte) 1 : (byte) 0;
        var queue = Gameplay.Loader.Queue;
        bool palettePending = queue.PalettePending;
        byte playerPalette = queue.PlayerPaletteRequests;
        int tileBytes = Gameplay.Tiles.QueueBytes;
        var display = Gameplay.CompleteDisplay(image, stage, handlers, triggers, life, maximumLife, visible,
            Particle.Submitted ? [Particle.Sprite] : [], [], previousResident, commandResident,
            placements: placements, enemyLinks: enemyLinks, priorityCounts: [0, count, 0, 0, 0, 0]);
        if (placements.AllocationCount != 0)
            throw new NotSupportedException("A new placement requires the next X2 actor pass.");

        int retained = 0;
        for (int i = 0; i < triggers.Length; i++)
        {
            var trigger = triggers[i];
            var visit = display.Triggers[i];
            if (visit.BoundWrites != 0)
                bounds.Request(X2GraphicsTriggerWorkPlanner.ReadCameraRequest(trigger, stage,
                    image.Slice(2 * 0x8000, 0x8000), bounds.Requested));
            if (!visit.Retired)
                triggers[retained++] = visit.Retain(trigger);
        }
        if (retained != triggers.Length)
            Array.Resize(ref triggers, retained);
        occupiedTriggers = placements.OccupiedSlots;
        Faulted = false;
        return new X2LockedFallTail(display, cameraEntry, cameraReturn,
            palettePending, playerPalette, tileBytes);
    }

    private static ushort Word(ReadOnlySpan<byte> memory, int offset) =>
        BinaryPrimitives.ReadUInt16LittleEndian(memory[offset..]);
}
