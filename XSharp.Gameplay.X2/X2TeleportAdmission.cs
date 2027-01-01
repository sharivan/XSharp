using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Gameplay.X2;

/// <summary>Carry the first $CEA8 return through teleport. Foreground contacts come from the loaded gameplay map.</summary>
internal sealed class X2TeleportAdmission : IX2StageAdmission
{
    private readonly X2TeleportPlayer player;
    private readonly X2CameraBoundsControl bounds = new();
    private readonly Func<ushort, ushort, byte> tile;
    private readonly byte stage, equipment;
    private readonly X2CameraPlacementStream? columns;
    private readonly BaseEngine engine;
    private readonly X2EntryMovement movement;
    private readonly X2ActorGraphics? initialScrap;
    internal X2EntryActors Actors => movement.Actors;
    internal X2ChargeParticleTask Particle => movement.Particle;
    internal ReadOnlySpan<byte> Items => movement.Items;
    internal byte Lives => movement.Lives;
    internal X2HeartInventory Inventory => movement.Inventory;
    internal byte Acquisition => movement.Acquisition;
    internal X2CrystalHunterTask? Crystal => movement.Crystal;
    internal X2ImpactSparkTask? Impact => movement.Impact;
    internal X2AirborneBurnerTask? Burner => movement.Burner;
    internal X2ArmFlightWork? Flight => movement.Flight;
    internal ReadOnlySpan<byte> SmallFractions => movement.SmallFractions;
    internal X2PendingEnemy? PendingEnemy { get; private set; }
    private ushort occupiedTriggers;
    private X2GraphicsTrigger[] triggers = [];
    private readonly X2EntryCameraLock?[] gates = new X2EntryCameraLock?[16];
    internal X2TracerPlacement? Marker { get; private set; }
    internal X2EntryMagneticField? Field { get; private set; }
    internal X2EntryPalette? Palette { get; private set; }
    internal X2EntryCameraLock? Gate(int slot) => gates[slot];
    internal ReadOnlySpan<X2GraphicsTrigger> Triggers => triggers;
    private X2NmiAudioState audio;

    internal X2NormalGameplayClock Clock { get; }
    internal X2NormalDisplayResult Display { get; private set; }
    public bool Held { get; private set; }
    public byte? TaskCounter { get; private set; }
    // A blocked NMI interrupted the preceding task before $812B. The held
    // display resumes and clears that post without a new admission.
    public bool? DisplayPostPending => !Held && Display.BlockedNmi.HasValue;
    internal long Vector { get; private set; }
    internal long? Admission { get; private set; }
    internal long? ControllerEntry { get; private set; }

    private X2TeleportAdmission(BaseEngine engine, BizHawkStart start, X2ReadyAdmission ready,
        X2MainControllerWork input, ushort inventory, X2SpawnDispatch spawn)
    {
        this.engine = engine;
        // READY already counted the first player admission.
        TaskCounter = ready.TaskCounter;
        Vector = ready.Vector;
        Admission = ready.Admission;
        ControllerEntry = ready.ControllerEntry;
        var ram = start.LowRam.Span;
        stage = (byte)start.Stage;
        equipment = ram[0x1FD0];
        columns = X2CameraPlacementStream.Read(engine.CurrentLevelPackage);
        // $DACB tests the whole header. A nonzero high byte excludes
        // a slot without scheduling the corresponding trigger.
        for (int slot = 0; slot < 16; ++slot)
        {
            int address = 0x1D18 + 16 * slot;
            if (ram[address] != 0)
                throw new NotSupportedException("The X2 entrance requires an empty trigger pool.");
            if (ram[address + 1] != 0) occupiedTriggers |= (ushort)(1 << slot);
        }
        // The ordinary READY actor releases its small slot. A stale
        // second header in the incoming pool would also affect $F1C6.
        for (int address = 0x1818; address < 0x1D18; address += 32)
            if (ram[address + 1] != 0)
                throw new NotSupportedException("Stale X2 small-object headers require a duplicate scan.");
        movement = new(ram);
        initialScrap = X2EntryMagneticField.InitialScrap(ram);
        player = new(spawn, inventory, (ushort)(start.PlayerX256 >> 8), start.PlayerY256, ram[0xA3C]);
        // READY installed normal tracking speed and targets after the
        // saved transfer. Only the two rectangles precede installation.
        bounds.Initialize(X2SceneMemory.DecodeCameraLimits(ram), X2SceneMemory.DecodeRequestedCameraLimits(ram));
        tile = (x, y) => (byte)(engine.World.ForegroundLayout.GetMapFrom(
            new Vector(x, y) + Consts.WORLD_OFFSET)?.CollisionData ?? 0);
        Clock = X2NormalGameplayClock.FromSpawn(ready, input, spawn, player, ram, start.InitialX2ControlBindings.Span, tile);
        if ((input.Pressed & 0x30) != 0)
            audio = new(true, true, 3);
    }

    internal static X2TeleportAdmission? Start(BaseEngine engine, BizHawkStart start, X2ReadyAdmission ready,
        X2MainControllerWork input, ushort inventory, X2SpawnDispatch spawn)
    {
        if (!engine.UseOriginalObjectSlots || engine.PlayerProfile.SourceGame != OriginalGame.X2)
            return null;
        try
        {
            var entry = new X2TeleportAdmission(engine, start, ready, input, inventory, spawn);
            return entry.Finish() ? entry : null;
        }
        catch (NotSupportedException)
        {
            return null;
        }
    }

    public bool Advance(Keys pad)
    {
        try
        {
            var next = Clock.BeginDisplay(X2NormalPlayerAdmission.Pad(pad), audio);
            Held = !next.HasValue;
            // A retained post already ran its vector inside the decoder.
            // A discarded display may instead finish a preempted sprite pass.
            Vector = next?.NmiEntry ?? (Held ? Display.BlockedNmi?.Entry : null) ?? Display.NmiEntry
                ?? throw new NotSupportedException("Missing X2 stage display interrupt.");
            Admission = next?.Admission;
            ControllerEntry = Held ? null : Clock.Clock.MasterCycles;
            if (Held) return true;
            unchecked { TaskCounter++; }
            PendingEnemy = null;
            if (player.Action != 0x22)
            {
                audio = movement.Dispatch(Clock, player, tile, equipment);
                return Finish();
            }
            byte step = player.Step, phase = player.Charge.Phase;
            Clock.DispatchTeleport(player, [], tile, Particle, Inventory.Health, equipment);
            // Only pending port work affects the following interrupt.
            audio = step == 0 ? new(true, true, 0x10)
                : phase == 2 && player.Charge.Phase == 4 ? new(true, true, 2)
                : (Clock.Pressed & 0x30) != 0 ? new(true, true, 3) : default;
            return Finish();
        }
        catch (NotSupportedException)
        {
            // A new attack, menu or unreviewed actor path ends coverage.
            return false;
        }
    }

    private bool Finish()
    {
        bool paused = Clock.Phase == X2NormalGameplayPhase.HeldActors;
        int hidden = 0;
        if (!paused) Clock.TrackCamera(bounds);
        else
        {
            // The negative palette actor still runs. The invisible marker
            // and residual fragments keep their slots without a dispatch.
            ulong held = (Field?.Active?.Fragments ?? 0) | (Marker is { } owner ? 1UL << owner.Slot : 0);
            if (movement.Occupied != ((Palette?.Occupied ?? 0) | held)) return false;
            hidden = System.Numerics.BitOperations.PopCount(held);
        }
        Span<int> small = stackalloc int[40];
        Span<X2Cx4SpriteRecord> sprites = stackalloc X2Cx4SpriteRecord[64];
        Span<X2Cx4SpriteRecord> behind = stackalloc X2Cx4SpriteRecord[48];
        Span<byte> counts = stackalloc byte[6];
        counts.Clear();
        int handlers = 0, count = 0, sparks = 0, rear = 0;
        if (Palette is { } palette)
            small[handlers++] = palette.Visit(Clock.Loader.Queue, (ushort)(Clock.Player.Motion.XRaw >> 8),
                (ushort)(Clock.Player.Motion.YRaw >> 8), Inventory.Health);
        if (!paused && Marker is { } marker)
        {
            small[handlers++] = X2SmallObjectWorkPlanner.ItemTracerMarker(marker.X, marker.Y, Clock.CameraX,
                Clock.CameraY, true, out bool retired);
            if (retired)
            {
                movement.Occupied &= ~(1UL << marker.Slot);
                Marker = null;
            }
        }
        if (Impact != null)
        {
            small[handlers++] = movement.VisitImpact(Clock, out var spark);
            if (spark.HasValue) sprites[count++] = spark.Value;
            counts[0] = (byte)count;
        }
        if (Crystal?.Sprite is { } crystal) sprites[count++] = crystal;
        if (Burner?.Sprite is { } flame) sprites[count++] = flame;
        if (movement.Pickup is { } pickup) sprites[count++] = pickup;
        if (Flight is { } arm)
        {
            arm.PriorityCounts.CopyTo(counts);
            arm.BeforePlayer[..counts[1]].CopyTo(sprites[count..]);
            count += counts[1];
            arm.AfterPlayer.CopyTo(behind);
            rear = arm.AfterPlayer.Length;
        }
        if (Actors.Disk?.Shield is { } shield) sprites[count++] = shield;
        Span<X2Cx4SpriteRecord> chips = stackalloc X2Cx4SpriteRecord[6];
        int fragments = 0;
        if (movement.Active)
        {
            handlers += Actors.VisitSupports(Clock, small[handlers..], behind[rear..], out int added);
            rear += added;
            counts[3] += (byte)added;
            handlers += movement.VisitBurst(Clock, small[handlers..], chips, out fragments);
            if (Actors.Burst?.Flash is { } flash) sprites[count++] = flash;
            handlers += movement.VisitEffects(Clock, small[handlers..], sprites, ref count, out sparks);
        }
        if (!paused && Field is { } field)
        {
            handlers += field.Visit(Clock, Actors, ref movement.Occupied, movement.SmallFractions,
                Inventory.Health, initialScrap, small[handlers..], behind[rear..], out int submitted);
            rear += submitted;
            counts[3] += (byte)submitted;
            if (field.Owner.Retired && field.Active!.Fragments == 0) Field = null;
        }
        // $E9 receives the pickup, arm, shield and dust in this order. $EA receives the fixed
        // charge and Disk Boy before small-pool sparks.
        int front = count - sparks;
        var guard = Actors.Disk?.Body;
        int extra = counts[2] + fragments + (Particle.Submitted ? 1 : 0) + (guard.HasValue ? 1 : 0);
        sprites.Slice(front, sparks).CopyTo(sprites[(front + extra)..]);
        count = front;
        if (Flight is { } shot)
        {
            shot.BeforePlayer[counts[1]..].CopyTo(sprites[count..]);
            count += counts[2];
        }
        if (Particle.Submitted) sprites[count++] = Particle.Sprite;
        if (guard.HasValue) sprites[count++] = guard.Value;
        chips[..fragments].CopyTo(sprites[count..]);
        count += fragments + sparks;
        counts[1] = (byte)(front - counts[0]);
        counts[2] = (byte)(count - front);
        Span<ushort> links = stackalloc ushort[3];
        int linked = 0;
        if (Palette != null) links[linked++] = Palette.Placement.PlacementAddress;
        if (Marker.HasValue) links[linked++] = Marker.Value.PlacementAddress;
        if (Field is { Owner.Retired: false }) links[linked++] = Field.Owner.PlacementAddress;
        var placements = new X2TriggerPlacementBuffer(occupiedTriggers, Actors.Occupied, true, movement.Occupied,
            links[..linked])
        {
            Columns = columns,
            CollectMagneticFields = true,
            EntryLocks = gates
        };
        Display = Clock.CompleteDisplay([], stage, small[..handlers], triggers, Inventory.Health, Inventory.Capacity, true,
            sprites[..count], behind[..rear], previousResident: true, commandResident: true, placements: placements,
            enemyLinks: Actors.Links, priorityCounts: counts, itemSlots: Items, audio: audio,
            heldHiddenSmall: hidden, acquisition: Acquisition);
        if (!placements.ItemSlots.IsEmpty)
        {
            if (Flight == null && Crystal == null && Burner == null) return false;
            placements.ItemSlots.CopyTo(movement.Items);
        }
        int retained = 0;
        for (int i = 0; i < triggers.Length; ++i)
        {
            var actor = triggers[i];
            var visit = Display.Triggers[i];
            if (visit.BoundWrites != 0)
                bounds.Request(gates[actor.Slot]!.Value.Apply(bounds.Requested));
            if (visit.Retired) gates[actor.Slot] = null;
            else triggers[retained++] = visit.Retain(actor);
        }
        occupiedTriggers = placements.OccupiedSlots;
        if (retained != triggers.Length || placements.Added.Count != 0)
        {
            // New placements run on the following scan in physical slot order.
            Array.Resize(ref triggers, retained + placements.Added.Count);
            foreach (var actor in placements.Added)
            {
                if (actor.Id == 0)
                {
                    gates[actor.Slot] = X2EntryCameraLock.Read(engine, stage, actor);
                    if (gates[actor.Slot] == null) return false;
                }
                else if (actor.Id is not (0x15 or 0x18)) return false;
                triggers[retained++] = actor;
            }
            Array.Sort(triggers, static (left, right) => left.Slot.CompareTo(right.Slot));
        }
        if (placements.Fields.Count != 0)
        {
            if (Field != null || placements.Fields.Count != 1) return false;
            Field = X2EntryMagneticField.Read(engine, stage, placements.Fields[0]);
            if (Field == null) return false;
            movement.Occupied = placements.OccupiedSmall!.Value;
        }
        if (placements.Markers.Count != 0)
        {
            if (Marker.HasValue || placements.Markers.Count != 1) return false;
            Marker = placements.Markers[0];
            movement.Occupied = placements.OccupiedSmall!.Value;
        }
        if (placements.Observers.Count != 0 || placements.AddedEnemies.Count != 0) return false;
        foreach (var placement in placements.PendingEnemies)
        {
            if (!movement.Active) return false;
            Actors.Place(placement);
            PendingEnemy ??= placement;
        }
        if (placements.Palettes.Count != 0)
        {
            if (Palette != null || placements.Palettes.Count != 1 || movement.Active) return false;
            Palette = X2EntryPalette.Read(engine, stage, placements.Palettes[0]);
            if (Palette == null) return false;
            movement.Occupied = Palette.Occupied;
        }
        return true;
    }
}
