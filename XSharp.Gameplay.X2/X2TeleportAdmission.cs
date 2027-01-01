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
        particle = new(ram);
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
            if (PendingEnemy.HasValue) return false;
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
        Span<int> small = stackalloc int[40];
        Span<X2Cx4SpriteRecord> sprites = stackalloc X2Cx4SpriteRecord[64];
        int handlers = 0, count = 0, sparks = 0;
        if (Palette is { } palette)
            small[handlers++] = palette.Visit(Clock.Loader.Queue, (ushort)(Clock.Player.Motion.XRaw >> 8),
                (ushort)(Clock.Player.Motion.YRaw >> 8), capacity);
        if (movement.Active)
            handlers += movement.VisitEffects(Clock, small[handlers..], sprites, ref count, out sparks);
        // Dust is in $E9. $EA visits the charge in $0B48 before any
        // spark placed in the small pool on this same update.
        int front = count - sparks;
        if (particle.Submitted)
        {
            sprites.Slice(front, sparks).CopyTo(sprites[(front + 1)..]);
            sprites[front] = particle.Sprite;
            ++count;
        }
        var placements = new X2TriggerPlacementBuffer(occupiedTriggers, movement.EnemyHeaders, true, movement.Occupied,
            Palette == null ? [] : [Palette.Placement.PlacementAddress])
        {
            Columns = columns,
            EntryLock = EntryLock
        };
        Display = Clock.CompleteDisplay([], stage, small[..handlers], locks, capacity, capacity, true,
            sprites[..count], [], previousResident: true, commandResident: true, placements: placements,
            priorityCounts: [0, (byte)front, (byte)(count - front), 0, 0, 0]);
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
            placements.AddedEnemies.Count != 0 || placements.PendingEnemies.Count > 1) return false;
        if (placements.PendingEnemies.Count == 1) PendingEnemy = placements.PendingEnemies[0];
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
