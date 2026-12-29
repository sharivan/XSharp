using System.Buffers.Binary;
using XSharp.Engine.Parity;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Gameplay.X2;

public readonly record struct X2NormalStagePass(X2MainAdmission Admission, long MainEntry, X2NormalDisplayResult Display)
{
    public IReadOnlyList<byte> PickupCommands { get; init; } = Array.Empty<byte>();
}

/// <summary>
/// Optional normal X2 stage workload with steady background actors. Imports
/// one low-WRAM state at $80F8 and the separate weather queue. Subsequent
/// calls use live controls, terrain and task state. No source memory, ROM
/// image, elapsed timing observations or input sequence is retained.
/// </summary>
[Serializable]
public sealed partial class X2NormalStageTasks
{
    [Serializable]
    private sealed class SmallTask
    {
        public byte Id;
        public X2PaletteUploadTask? Palette;
    }

    private X2CameraBoundsControl bounds = new();
    private X2SupportedHealthPickup[] pickups;
    private ushort[] pickupLinks;
    private SmallTask[] small;
    private X2GraphicsTrigger[] triggers;
    private X2ScriverTask[] scrivers = [];
    private bool canStartDashShot;
    private byte shotFractionX, shotFractionY;
    private ushort occupiedEnemies, dormantLink;
    private byte? initialCompletedSet;
    private byte initialLastResource;
    private ulong occupied;
    private ushort occupiedTriggers;
    private bool weatherLink, dormant, visible, needsReplacement;
    private byte stage, life, maximumLife, floorState;

    public X2NormalGameplayClock Gameplay { get; private set; }
    public X2SteadyWeatherState Weather { get; private set; }
    public ReadOnlySpan<X2SupportedHealthPickup> Pickups => pickups;
    public ReadOnlySpan<X2GraphicsTrigger> Triggers => triggers;
    public ReadOnlySpan<X2ScriverTask> Scrivers => scrivers;
    public X2DashBusterTask? Buster { get; private set; }
    public uint SubTanks { get; private set; }
    public byte FloorState => floorState;
    public X2CameraLimits CameraLimits => bounds.Effective;
    public X2CameraLimits RequestedCameraLimits => bounds.Requested;
    public bool Faulted { get; private set; }

    /// <summary>
    /// Normal live HUD, a matching general transfer queue, no initial post,
    /// one steady weather owner, optional dormant actor, supported pickups,
    /// palette and gravity tasks, and supported triggers.
    /// </summary>
    public X2NormalStageTasks(SnesNtscCpuClock clock, ReadOnlySpan<byte> memory,
        ReadOnlySpan<byte> bindings, X2SteadyWeatherState weather, X2ObjectGraphicsLoader? loader = null)
    {
        if (memory.Length != X2SceneMemory.BytesPerFrame)
            throw new ArgumentException("Expected 8 KiB of initial X2 work RAM.", nameof(memory));
        const int p = X2SceneMemory.PlayerAddress;
        if (memory[0xD0] != 2 || memory[0xD1] != 4 || memory[0xD2] != 4 ||
            memory[0x1F22] != 0 || memory[0x1F23] != 4 || memory[0x1F32] >= 128 ||
            memory[0x30] != 2 || memory[0x31] != 1 || memory[0x9CE] != 0 ||
            memory[p + 1] != 2 || memory[p + 0x50] != 255 || memory[p + 0x6F] != 0x49 ||
            memory[p + 16] != 255 || Word(memory, p + 0x31) != 0x9609 ||
            memory[p + 0x64] != (memory[p + 2] == 0x2A && memory[p + 3] == 1 ? 1 : 0))
            throw new NotSupportedException("Expected the normal unarmed X2 player, HUD and scheduler.");
        ReadOnlySpan<int> clear = [0x50, 0x60, 0x70, 0x80, 0x90, 0xA1, 0xA3, 0xA6, 0xA7,
            0x1F1D, 0x1F1F, 0x1F20, 0x1F35, 0x1F36, 0x1F37, 0x1F42, 0x1F60, 0x1F69, 0x1F6A, 0x1F6C,
            p + 0x16, p + 0x18, p + 0x2C, p + 0x6C, p + 0x6E, p + 0x73, p + 0x9C, p + 0x9D,
            p + 0x9E, p + 0x9F, p + 0xA7, p + 0xA8];
        foreach (int address in clear)
            if (memory[address] != 0)
                throw new NotSupportedException($"Unsupported initial X2 work at 0x{address:X4}.");
        if (memory[0x1F24..0x1F2D].ContainsAnyExcept((byte) 0))
            throw new NotSupportedException("Initial actor dispatch is paused or overridden.");

        loader ??= new();
        if (loader.DecoderBusy || loader.DisplaySignalPending || loader.Queue.PalettePending ||
            memory[0xA4] != loader.Queue.Transfers.Length * 8 || memory[0x1F38] != loader.Queue.UsedUnits)
            throw new NotSupportedException("The supplied X2 queues disagree with the initial state.");
        for (int i = 0; i < loader.Queue.Transfers.Length; i++)
            if (Word(memory, 0x503 + 8 * i) != loader.Queue.Transfers[i].ByteCount)
                throw new NotSupportedException("Unexpected initial X2 transfer length.");
        // A suspended slot one without its original list is usable only
        // if a live splitter supersedes it before the very next visit.
        if (memory[0x40] != 0 && loader.Phase == X2ObjectGraphicsPhase.Inactive)
        {
            if (memory[0x40] != 2 || memory[0x41] != 1)
                throw new NotSupportedException("The active X2 object list is required.");
            needsReplacement = true;
        }
        Gameplay = X2NormalGameplayClock.FromInitialState(clock, loader, new(), memory, bindings);
        bounds.ImportInitialState(memory);
        if (bounds.TransitionStep != 2)
            throw new NotSupportedException("Expected the normal X2 camera transition step.");
        stage = memory[0x1FAD];
        if (memory[0x40] == 0 && loader.Phase == X2ObjectGraphicsPhase.Inactive)
        {
            initialCompletedSet = memory[0x1F18];
            initialLastResource = memory[0x98];
        }
        // $B6E7 requires capacity, an ordinary buster and the first
        // free $DB02 slot. +57 is stale until $BC19 clears it on press.
        canStartDashShot = memory[p + 0x33] == 0 && memory[p + 0x35] == 0 &&
            memory[p + 0x3D] == 0 && memory[p + 0x58] == 0 && memory[p + 0x59] == 0 &&
            memory[p + 0x5B] == 0 && memory[p + 0x63] == 0 && memory[p + 0x67] != 0 &&
            memory[p + 0x7C] == 0 && memory[p + 0x7D] == 0 && memory[p + 0x87] == 0 &&
            (memory[0x1FD0] & 2) == 0 && memory[0x1F1E] == 0 && memory[0x1F45] == 0 &&
            Word(memory, 0x10D8) == 0 && Word(memory, 0x10DA) == 0;
        shotFractionX = memory[0x10DC];
        shotFractionY = memory[0x10DF];
        life = memory[p + 0x27];
        maximumLife = memory[0x1FD1];
        SubTanks = BinaryPrimitives.ReadUInt32LittleEndian(memory[0x1FB6..]);
        floorState = memory[p + 0x2F];
        visible = memory[p + 14] != 0;
        Weather = weather;

        var items = new List<X2SupportedHealthPickup>();
        var links = new List<ushort>();
        var actors = new List<SmallTask>();
        var gates = new List<X2GraphicsTrigger>();
        int owner = 0, link = 0;
        foreach (var pool in X2SceneMemory.Pools)
        {
            // The gameplay clock has already validated and imported the
            // player and the class-zero armor slots at $CF80.
            if (pool.Start is p or 0x0AE8) continue;
            for (int a = pool.Start; a < pool.End; a += pool.Stride)
            {
                if (pool.Start == 0x1818)
                {
                    int slot = (a - 0x1818) / 32;
                    fractionsY[slot] = memory[a + 7];
                    if (Word(memory, a) != 0) occupied |= 1UL << slot;
                }
                if (pool.Start == 0x0D18 && Word(memory, a) != 0)
                    occupiedEnemies |= (ushort) (1 << ((a - 0x0D18) / 64));
                if (pool.Start == 0x1D18 && Word(memory, a) != 0)
                    occupiedTriggers |= (ushort) (1 << ((a - 0x1D18) / 16));
                if (memory[a] == 0) continue;
                byte id = memory[a + 10], parameter = memory[a + 11], routine = memory[a + 1];
                switch (pool.Start)
                {
                    case 0x0D18 when !dormant && id == 0x2B:
                        dormant = true;
                        dormantLink = Word(memory, a + 12);
                        break;
                    case 0x1318 when !weatherLink && id == 0x19:
                        weatherLink = true;
                        link = Word(memory, a + 0x37);
                        break;
                    case 0x1518 when id == 2 && parameter == 0x80 &&
                        ((routine == 2 && memory[a + 2] == 4 && memory[a + 3] == 1) ||
                         (routine == 2 && memory[a + 2] == 6 && memory[a + 3] == 6 && memory[a + 0x26] is >= 1 and <= 4) ||
                         (routine == 4 && memory[a + 2] == 6 && memory[a + 3] == 0)) && memory[a + 18] == 0 &&
                        memory[a + 22] == 0x12 && memory[a + 29] >= 128 &&
                        Word(memory, a + 0x20) == 0xE278 && memory[a + 0x28] == 0 && memory[a + 0x2F] == 0:
                        items.Add(new(Word(memory, a + 5), Word(memory, a + 8), memory[a + 17], memory[a + 19],
                            memory[a + 15], memory[a + 23], Word(memory, a + 20),
                            memory[a + 3] == 6 ? memory[a + 0x26] : (byte) 0, routine == 4));
                        if (Word(memory, a + 12) != 0) links.Add(Word(memory, a + 12));
                        break;
                    case 0x1818 when routine == 1 && ((id is 0x31 or 0x10 && parameter == 0) ||
                        (id == 0x0B && parameter is 1 or 2)):
                        ImportEffect(memory, a);
                        break;
                    case 0x1818 when id == 0x33 && routine == 4:
                        actors.Add(new() { Id = id, Palette = new(parameter, Word(memory, a + 20), memory[a + 19]) });
                        break;
                    case 0x1818 when id == 0x21 && routine == 1:
                        actors.Add(new() { Id = id });
                        break;
                    case 0x1818 when owner == 0 && id == 0x19 && routine == 2 &&
                        parameter == weather.DesiredMode && memory[a + 2] == weather.Mode &&
                        memory[a + 3] == 4 && memory[a + 16] == weather.Region && memory[a + 31] == weather.Delay:
                        owner = a;
                        actors.Add(new() { Id = id });
                        break;
                    case 0x1D18 when routine == 2 || (routine == 0 && id is 0 or 0x15 or 0x17 or 0x18 or 0x1A):
                        gates.Add(new(id, parameter, routine, memory[a + 2], Word(memory, a + 5),
                            Word(memory, a + 8), Word(memory, a + 12) != 0, Word(memory, a + 12),
                            (byte) ((a - 0x1D18) / 16)));
                        break;
                    default:
                        throw new NotSupportedException($"Unmodeled X2 actor 0x{id:X2} at 0x{a:X4}.");
                }
            }
        }
        if (owner == 0 || (weatherLink && link != owner))
            throw new NotSupportedException("The X2 weather queue has no matching owner.");
        pickups = items.ToArray();
        pickupLinks = links.ToArray();
        small = actors.ToArray();
        triggers = gates.ToArray();
    }

    /// <summary>
    /// Consume one pad sample. A null result means the preceding pass
    /// already spent this display in interrupt or decoder work.
    /// </summary>
    public X2NormalStagePass? Advance(ReadOnlySpan<byte> image, ushort rawPad,
        Func<ushort, ushort, byte> readTile, bool previousResident, bool commandResident)
    {
        if (Faulted)
            throw new InvalidOperationException("This X2 stage workload encountered an unsupported path.");
        if (image.Length < 0x30 * 0x8000 || image.Length % 0x8000 != 0)
            throw new ArgumentException("Supply the headerless X2 image including bank 2F.", nameof(image));
        ArgumentNullException.ThrowIfNull(readTile);
        Faulted = true;
        var admission = Gameplay.BeginDisplay(rawPad);
        if (!admission.HasValue)
        {
            Faulted = false;
            return null;
        }

        long entry = Gameplay.Clock.MasterCycles;
        var before = Gameplay.Player;
        var control = Gameplay.DispatchPlayer(occupied, readTile, canStartDashShot);
        AllocateEffects(before, control);
        var player = control.Player;
        ushort x = (ushort) (player.Motion.XRaw >> 8), y = (ushort) (player.Motion.YRaw >> 8);
        Span<int> items = stackalloc int[pickups.Length];
        Span<X2Cx4SpriteRecord> sprites = stackalloc X2Cx4SpriteRecord[64];
        int spriteCount = 0, kept = 0;
        int shotClocks = 0;
        if (control.FiredPose.HasValue)
        {
            Buster = new(shotFractionX, shotFractionY);
            canStartDashShot = false;
        }
        if (Buster != null)
        {
            var shot = Buster.Visit(control, Gameplay.CameraX, Gameplay.CameraY);
            shotClocks = shot.HandlerMasterCycles;
            sprites[spriteCount++] = shot.Sprite;
        }
        List<byte>? commands = null;
        for (int i = 0; i < pickups.Length; i++)
        {
            var item = pickups[i].Visit(image.Slice(0x2F * 0x8000, 0x8000), Gameplay.CameraX, Gameplay.CameraY,
                x, y, player.Flags11, player.Descriptor20, readTile,
                (life & 127) == maximumLife ? SubTanks : null);
            items[i] = item.HandlerMasterCycles;
            if (item.Queued) sprites[spriteCount++] = item.Sprite;
            if (!item.Retired) pickups[kept++] = item.State;
            if (item.SubTanks is uint tanks) SubTanks = tanks;
            if (item.Command is byte command)
            {
                commands ??= [];
                commands.Add(command);
                if (item.SecondCommand is byte second) commands.Add(second);
            }
        }
        if (kept != pickups.Length) Array.Resize(ref pickups, kept);
        if ((player.Mode == 6 && (player.Substate == 0 || before.Mode == 4)) || (player.Mode == 8 && before.Mode != 8))
            floorState = 8; // $B9CC on launch or $BA2E on entry into free fall.
        if (player.Mode == 0x12)
            floorState = 0; // $BA5B before the first slide displacement.
        Span<int> enemies = stackalloc int[15];
        Span<ushort> enemyLinks = stackalloc ushort[15];
        Span<X2Cx4SpriteRecord> afterPlayer = stackalloc X2Cx4SpriteRecord[15];
        int enemyCount = 0, linkCount = 0, afterCount = 0;
        if (dormant)
        {
            enemies[enemyCount++] = X2MainActorWorkPlanner.DormantObject2B(x);
            if (dormantLink != 0) enemyLinks[linkCount++] = dormantLink;
        }
        foreach (var actor in scrivers)
        {
            var graphics = actor.Mode == 0
                ? X2ScriverGraphics.Resolve(image, Gameplay.Loader, stage, initialCompletedSet, initialLastResource)
                : default;
            var step = actor.Visit(image.Slice(0x2F * 0x8000, 0x8000), graphics, Gameplay.CameraX, Gameplay.CameraY,
                x, player.Flags11, player.Descriptor20, readTile, y, Buster);
            enemies[enemyCount++] = step.HandlerMasterCycles;
            enemyLinks[linkCount++] = actor.PlacementAddress;
            if (step.Sprite.HasValue) afterPlayer[afterCount++] = step.Sprite.Value;
        }
        Gameplay.ResolvePlayer(floorState, player.Ladder.Skip64, readTile,
            pool10D8: shotClocks == 0 ? [] : [shotClocks],
            pool1318: weatherLink ? [X2MainActorWorkPlanner.IdleWeatherLink(true, 0x19, Weather.Mode)] : [],
            pool1518: items, pool0D18: enemies[..enemyCount]);
        player = Gameplay.Player;
        if ((player.Contacts2B & 4) != 0)
            floorState = 0; // $D265.
        x = (ushort) (player.Motion.XRaw >> 8);
        y = (ushort) (player.Motion.YRaw >> 8);
        ushort previousX = Gameplay.CameraX, previousY = Gameplay.CameraY;
        Gameplay.TrackCamera(bounds);
        var placements = previousY != Gameplay.CameraY || previousX >> 5 != Gameplay.CameraX >> 5
            ? new X2TriggerPlacementBuffer(occupiedTriggers, occupiedEnemies) : null;

        Span<int> handlers = stackalloc int[40];
        for (int i = 0; i < small.Length; i++)
        {
            var task = small[i];
            if (task.Palette != null)
                handlers[i] = task.Palette.Visit(Gameplay.Loader.Queue, image.Slice(5 * 0x8000, 0x8000),
                    image.Slice(6 * 0x8000, 0x8000), stage, x, y, life).IntrinsicMasterCycles;
            else if (task.Id == 0x21)
            {
                if (x >= 0x1780)
                    throw new NotSupportedException("Gravity controller retirement requires another path.");
                handlers[i] = X2SmallObjectWorkPlanner.GravityControl(1, x, false);
            }
            else
            {
                if (!X2WeatherSelection.TrySelect(x, y, Gameplay.NextRandom, out byte candidate, out byte region))
                    throw new NotSupportedException("X2 weather selection exceeded the region table.");
                var work = X2SmallObjectWorkPlanner.Weather(Weather, region, candidate, x, y, player.Mode);
                handlers[i] = work.IntrinsicMasterCycles;
                Weather = Weather with { Timer = work.NextTimer };
            }
        }
        int active = small.Length + VisitEffects(handlers[small.Length..], sprites, ref spriteCount, out int sparkCount);
        // $E9 holds the shot, pickups, dash dust and rising particles.
        // $EA holds sparks and wall effects. Reviewed enemies use $EB.
        var result = Gameplay.CompleteDisplay(image, stage, handlers[..active], triggers, life, maximumLife,
            visible, sprites[..spriteCount], afterPlayer[..afterCount], previousResident, commandResident,
            requireNewObjectList: needsReplacement, placements: placements, permanentItemLinks: pickupLinks,
            enemyLinks: enemyLinks[..linkCount],
            priorityCounts: [0, (byte) (spriteCount - sparkCount), (byte) sparkCount, (byte) afterCount, 0, 0]);
        needsReplacement = false;
        int retained = 0;
        for (int i = 0; i < triggers.Length; i++)
        {
            var actor = triggers[i];
            var visit = result.Triggers[i];
            // $EB77 applies commands before $EB99 tests the lifetime.
            if (visit.BoundWrites != 0)
                bounds.Request(X2GraphicsTriggerWorkPlanner.ReadCameraRequest(actor, stage,
                    image.Slice(2 * 0x8000, 0x8000), bounds.Requested));
            if (visit.Retired)
            {
                occupiedTriggers ^= (ushort) (1 << actor.Slot);
                continue;
            }
            triggers[retained++] = actor with { Routine = 2, Side = visit.Side };
        }
        if (retained != triggers.Length) Array.Resize(ref triggers, retained);
        // $DC50 runs after this pass's $D05E. Dispatch new actors only
        // on the next pass and keep $1D18 slot order when reusing holes.
        if (placements != null && placements.Added.Count != 0)
        {
            occupiedTriggers = placements.OccupiedSlots;
            triggers = [.. triggers, .. placements.Added];
            Array.Sort(triggers, static (a, b) => a.Slot.CompareTo(b.Slot));
        }
        if (placements != null && placements.AddedEnemies.Count != 0)
        {
            occupiedEnemies = placements.OccupiedEnemies.GetValueOrDefault();
            scrivers = [.. scrivers, .. placements.AddedEnemies];
            Array.Sort(scrivers, static (a, b) => a.Slot.CompareTo(b.Slot));
        }
        Faulted = false;
        return new X2NormalStagePass(admission.Value, entry, result)
        {
            PickupCommands = commands is null ? Array.Empty<byte>() : commands
        };
    }

    private static ushort Word(ReadOnlySpan<byte> memory, int offset) =>
        BinaryPrimitives.ReadUInt16LittleEndian(memory[offset..]);
}
