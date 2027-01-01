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
    private readonly X2ChargeParticleTask particle;
    private readonly X2CameraBoundsControl bounds = new();
    private readonly Func<ushort, ushort, byte> tile;
    private readonly byte stage, capacity, equipment;
    private readonly X2CameraPlacementStream? columns;
    private readonly BaseEngine engine;
    private readonly X2EntryMovement movement;
    internal X2EntryActors Actors => movement.Actors;
    internal X2ArmFlightWork? Flight => movement.Flight;
    internal ReadOnlySpan<byte> SmallFractions => movement.SmallFractions;
    internal X2PendingEnemy? PendingEnemy { get; private set; }
    private ushort occupiedTriggers;
    private X2GraphicsTrigger[] locks = [];
    internal X2EntryPalette? Palette { get; private set; }
    internal X2EntryCameraLock? EntryLock { get; private set; }
    internal ReadOnlySpan<X2GraphicsTrigger> Locks => locks;
    private X2NmiAudioState audio;

    internal X2NormalGameplayClock Clock { get; }
    internal X2NormalDisplayResult Display { get; private set; }
    public bool Held { get; private set; }

    private X2TeleportAdmission(BaseEngine engine, BizHawkStart start, X2ReadyAdmission ready,
        X2MainControllerWork input, ushort inventory, X2SpawnDispatch spawn)
    {
        this.engine = engine;
        var ram = start.LowRam.Span;
        stage = (byte)start.Stage;
        capacity = (byte)start.HealthCapacity;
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
        player = new(spawn, inventory, (ushort)(start.PlayerX256 >> 8), start.PlayerY256, ram[0xA3C]);
        particle = movement.Arm.CreateChargeParticle();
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
            Held = Clock.BeginDisplay(X2NormalPlayerAdmission.Pad(pad), audio) == null;
            if (Held) return true;
            PendingEnemy = null;
            if (player.Action != 0x22)
            {
                audio = movement.Dispatch(Clock, player, particle, tile, capacity, (equipment & 2) != 0);
                return Finish();
            }
            byte step = player.Step, phase = player.Charge.Phase;
            Clock.DispatchTeleport(player, [], tile, particle, capacity, equipment);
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
        Clock.TrackCamera(bounds);
        Span<int> small = stackalloc int[52];
        Span<X2Cx4SpriteRecord> sprites = stackalloc X2Cx4SpriteRecord[64];
        Span<X2Cx4SpriteRecord> behind = stackalloc X2Cx4SpriteRecord[48];
        Span<byte> counts = stackalloc byte[6];
        counts.Clear();
        int handlers = 0, count = 0, sparks = 0, rear = 0;
        if (Palette is { } palette)
            small[handlers++] = palette.Visit(Clock.Loader.Queue, (ushort)(Clock.Player.Motion.XRaw >> 8),
                (ushort)(Clock.Player.Motion.YRaw >> 8), capacity);
        if (Flight is { } arm)
        {
            arm.PriorityCounts.CopyTo(counts);
            count = counts[1];
            arm.BeforePlayer[..count].CopyTo(sprites);
            arm.AfterPlayer.CopyTo(behind);
            rear = arm.AfterPlayer.Length;
        }
        if (Actors.Disk?.Shield is { } shield) sprites[count++] = shield;
        if (movement.Active)
        {
            handlers += Actors.VisitSupports(Clock, small[handlers..], behind[rear..], out int added);
            rear += added;
            counts[3] += (byte)added;
            handlers += movement.VisitEffects(Clock, small[handlers..], sprites, ref count, out sparks);
        }
        if (Flight is { } flight)
        {
            flight.EffectHandlers.CopyTo(small[handlers..]);
            handlers += flight.EffectHandlers.Length;
        }
        // $E9 receives the shield before dust. $EA receives the fixed
        // charge and Disk Boy before small-pool sparks.
        int front = count - sparks;
        var guard = Actors.Disk?.Body;
        int extra = counts[2] + (particle.Submitted ? 1 : 0) + (guard.HasValue ? 1 : 0);
        sprites.Slice(front, sparks).CopyTo(sprites[(front + extra)..]);
        count = front;
        if (Flight is { } shot)
        {
            shot.BeforePlayer[counts[1]..].CopyTo(sprites[count..]);
            count += counts[2];
        }
        if (particle.Submitted) sprites[count++] = particle.Sprite;
        if (guard.HasValue) sprites[count++] = guard.Value;
        count += sparks;
        counts[1] = (byte)front;
        counts[2] = (byte)(count - front);
        var placements = new X2TriggerPlacementBuffer(occupiedTriggers, Actors.Occupied, true, movement.Occupied,
            Palette == null ? [] : [Palette.Placement.PlacementAddress])
        {
            Columns = columns,
            EntryLock = EntryLock
        };
        Display = Clock.CompleteDisplay([], stage, small[..handlers], locks, capacity, capacity, true,
            sprites[..count], behind[..rear], previousResident: true, commandResident: true, placements: placements,
            enemyLinks: Actors.Links, priorityCounts: counts);
        if (EntryLock is { } gate)
        {
            var visit = Display.Triggers[0];
            if (visit.BoundWrites != 0) bounds.Request(gate.Apply(bounds.Requested));
            if (visit.Retired)
            {
                EntryLock = null;
                locks = [];
            }
            else locks[0] = visit.Retain(locks[0]);
        }
        occupiedTriggers = placements.OccupiedSlots;
        if (placements.Added.Count != 0)
        {
            // A newly allocated lock first runs on the next actor visit.
            if (EntryLock != null || placements.Added.Count != 1) return false;
            locks = [placements.Added[0]];
            EntryLock = X2EntryCameraLock.Read(engine, stage, locks[0]);
            if (EntryLock == null) return false;
        }
        if (placements.Markers.Count != 0 || placements.Observers.Count != 0 ||
            placements.AddedEnemies.Count != 0) return false;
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
