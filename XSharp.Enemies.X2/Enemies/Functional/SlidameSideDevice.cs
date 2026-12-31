using XSharp.Enemies.Common;
using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>X2 large actor 06. The two devices lay a trail, wait for each
/// other, then retract and release their linked field effects.</summary>
internal sealed class SlidameSideDevice : OriginalAnimatedEnemy
{
    private enum Phase
    {
        Outward, Waiting, Inward, Finished, Dismantling, Ruined
    }
    private const int PauseUpdates = 40;
    private const int TrailInterval = 4;
    private const int RetractInterval = 16;
    private const int TrailCapacity = 40;
    private const int FieldCapacity = 16;

    public EntityReference<Slidame> Body
    {
        get; set;
    }
    public bool Right
    {
        get; set;
    }
    public override EnemyDefinition Definition => Slidame.Data;
    public override int ControllerPriority => (Body?.Target?.ControllerPriority ?? 0) + 1;

    private Phase phase;
    private int timer;
    private int initialReturnTimer;
    private bool allocationStopped;
    private long lastActiveFrame;
    private byte destructionTimer;
    private bool fieldStopRequested;
    private List<EntityReference<SlidameField>> fields = [];

    internal int Generation
    {
        get; private set;
    }
    internal bool Waiting => phase == Phase.Waiting;
    internal bool Returning => phase == Phase.Inward;
    internal bool Finished => phase == Phase.Finished;
    internal bool Ruined => phase == Phase.Ruined;
    internal bool Dismantling => phase is Phase.Dismantling or Phase.Ruined;
    internal int DestructionGeneration
    {
        get; private set;
    }
    internal bool TrailCanAdvanceDuringDestruction => destructionTimer == 0;
    internal bool FieldStopped
    {
        get; private set;
    }
    internal bool StopSignaled => allocationStopped || FieldStopped;
    internal short ReturnSpeed => (short) (Right ? -0x80 : 0x80);

    [Precache]
    internal static void Precache()
    {
    }

    protected override void InitializeOriginalControl()
    {
        SlidameArt.UsePalette(this);
        phase = Phase.Outward;
        timer = TrailInterval - 1;
        Generation = 0;
        DestructionGeneration = 0;
        destructionTimer = 0;
        fieldStopRequested = false;
        lastActiveFrame = -1;
        FieldStopped = allocationStopped = false;
        fields.Clear();
        Health = 1;
        ContactDamage = 0;
        Invincible = true;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        CheckTouchingEntities = false;
        KillOnOffscreen = false;
        Direction = Right ? Direction.RIGHT : Direction.LEFT;
        SetOriginalAnimation(5);
    }

    protected override void ThinkOriginalControl()
    {
        var body = Body?.Target is { Alive: true, MarkedToRemove: false } active ? active : null;
        if (Ruined || Finished && !Visible)
        {
            if (fieldStopRequested)
                FieldStopped = true;
            if (body == null || body.RestoringTerrain)
                Kill();
            return;
        }
        if (phase == Phase.Dismantling)
        {
            // The side stays in phase 0A until the trail generations are
            // exhausted, even after the owner's slot has been released.
            if (fieldStopRequested)
                FieldStopped = true;
            Dismantle();
            return;
        }
        if (body == null)
        {
            Kill();
            return;
        }
        if (body.Fractured || body.RestoringTerrain)
        {
            // $01:B15E dispatches the current routine before checking the
            // body state, so the first teardown update still advances it once.
            if (lastActiveFrame != Engine.FrameCounter)
                AdvanceActive(body);
            Dismantle();
            return;
        }
        if (!body.EncounterActive)
        {
            if (Finished && body.KeepsFinishedSides)
            {
                Visible = false;
                return;
            }
            Kill();
            return;
        }

        AdvanceActive(body);
    }

    private void AdvanceActive(Slidame body)
    {
        lastActiveFrame = Engine.FrameCounter;
        switch (phase)
        {
            case Phase.Outward:
                SlideOutward();
                break;
            case Phase.Waiting:
                if (body.SidesReady && --timer == 0)
                {
                    phase = Phase.Inward;
                    timer = initialReturnTimer;
                    SetOriginalAnimation(7);
                    Velocity = (FixedSingle.FromSubpixels(ReturnSpeed), 0);
                    if (!allocationStopped)
                        ReleaseFields(body);
                }
                break;
            case Phase.Inward:
                SlideInward();
                break;
        }

        AdvanceOriginalAnimation();
    }

    private void Dismantle()
    {
        if (phase == Phase.Dismantling)
            AdvanceOriginalAnimation();
        phase = Phase.Dismantling;
        destructionTimer = unchecked((byte) (destructionTimer + 1));
        if ((destructionTimer & 3) != 0)
            return;
        if (++DestructionGeneration <= Generation)
            return;

        // $01:B1AA fires when the counter advances past the last trail generation.
        destructionTimer |= 0x80;
        Slidame.EmitDestruction(Origin, Direction, device: true);
        phase = Phase.Ruined;
        Visible = false;
    }

    private void SlideOutward()
    {
        short speed = (short) (Right ? 0x200 : -0x200);
        bool solid = CollisionAt(PixelOrigin) == (byte) CollisionData.SOLID;
        if (!solid && ++timer == TrailInterval)
        {
            if (SpawnTrail())
                timer = 0;
            else
                solid = allocationStopped = true;
        }
        if (!solid)
        {
            MoveOriginal(speed, 0);
            return;
        }

        // $01:B260 retains the subphase for the first retract interval.
        initialReturnTimer = (timer + 1) * TrailInterval + 1;
        timer = PauseUpdates;
        phase = Phase.Waiting;
        SetOriginalAnimation(6);
    }

    private bool SpawnTrail()
    {
        if (Engine.Entities.Count >= Consts.MAX_ENTITIES - 1)
            return false;
        var pool = SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 0x20, TrailCapacity).Pool;
        if (!pool.HasFree)
            return false;
        SlidameTrail trail = Engine.Entities.Create<SlidameTrail>();
        if (!pool.TryAllocate(trail.Index, out var slot))
            throw new InvalidOperationException("The checked Slidame trail slot became unavailable.");
        trail.Owner = Engine.Entities.GetReferenceTo(this);
        trail.Generation = ++Generation;
        trail.Origin = slot.ApplyFractions(PixelOrigin + (Right ? -6 : 8, 0));
        trail.Spawn();
        return true;
    }

    private void SlideInward()
    {
        byte update = Engine.Entities.OfType<X2ActorDispatcher>().FirstOrDefault()?.CurrentLogicCounter
            ?? unchecked((byte) Engine.FrameCounter);
        if (!FieldStopped && !allocationStopped && (update & 15) == 0)
        {
            bool intro = Engine.CurrentStage == 0;
            PlayNativeSound(intro ? (byte) 0x71 : (byte) 0x72, "Slidame field movement",
                context: intro ? "Song-19" : "Song-29");
        }

        if (Generation == 0)
        {
            phase = Phase.Finished;
            SetOriginalAnimation(6);
            return;
        }

        if (--timer == 0)
        {
            Generation--;
            timer = RetractInterval;
        }
        MoveOriginal(ReturnSpeed, 0);
    }

    // $06:BF3D supplies the initial segment positions for each side/variant.
    private static readonly (int Type, int X, int Y)[][] FieldOffsets =
    [
        [(0, 0, 8), (1, 16, 136), (2, 16, 280)], [(0, 0, 8), (1, -16, 136), (2, -16, 280)],
        [(3, 0, 16), (4, 16, 112), (5, 16, 240), (16, 16, 368)], [(3, 0, 16), (4, -16, 112), (5, -16, 240), (16, -16, 368)],
        [(7, 0, 24), (8, 16, 120), (4, 32, 248), (9, 32, 344), (10, 16, 440)],
        [(7, 0, 24), (11, -16, 120), (5, 0, 248), (12, 0, 344), (13, -16, 440)],
        [(3, 0, 24), (3, 32, 88), (6, 32, 184), (6, 32, 312), (16, 32, 440)],
        [(3, 0, 24), (3, -32, 88), (6, -32, 184), (6, -32, 312), (16, -32, 440)],
        [(11, 0, 56), (17, -16, 184), (18, -16, 280), (19, 0, 376), (20, 16, 472)],
        [(7, 0, 24), (21, -32, 88), (8, -48, 184), (22, -48, 280), (10, -32, 376), (22, -16, 472)]
    ];

    // $06:BF25 offsets the shared stopping line for three side variants.
    private static readonly int[] TargetOffsets = [0, 0, 0, 0, 16, 0, 0, 0, 0, -32];

    private void ReleaseFields(Slidame body)
    {
        int index = body.Variant * 2 + (Right ? 1 : 0);
        int halfTile = Right ? 8 : -8;
        int targetX = body.Origin.X.Floor() + TargetOffsets[index] + halfTile;
        foreach ((int type, int x, int y) in FieldOffsets[index])
        {
            if (Engine.Entities.Count >= Consts.MAX_ENTITIES - 1)
                break;
            var pool = SnesObjectPoolController.GetOrCreate(Engine, 0x1518, 0x30, FieldCapacity).Pool;
            if (!pool.HasFree)
                break;
            var field = Engine.Entities.Create<SlidameField>();
            if (!pool.TryAllocate(field.Target.Index, out var slot))
                throw new InvalidOperationException("The checked Slidame field slot became unavailable.");
            int gridX = (Origin.X.Floor() + x + (Right ? 0 : 15)) & ~15;
            field.Target.Origin = slot.ApplyFractions(new Vector(gridX, Origin.Y.Floor() + y));
            field.Target.Owner = Engine.Entities.GetReferenceTo(this);
            field.Target.FieldType = type;
            field.Target.StartOffset = halfTile;
            field.Target.EndX = targetX;
            field.Target.Spawn();
            fields.Add(field);
        }
    }

    internal bool BlocksRise => fields.Exists(static reference =>
        reference.Target is { Alive: true, MarkedToRemove: false, BlocksRise: true });

    internal bool AdvanceFields(Player? player, ref Direction contacts)
    {
        bool signaled = false;
        foreach (var reference in fields)
        {
            if (reference.Target is not { Alive: true, MarkedToRemove: false } field)
                continue;
            if (field.Step(FieldStopped, ReturnSpeed, player, ref contacts) || FieldStopped)
            {
                FieldStopped = true;
                signaled = true;
            }
        }
        return signaled;
    }

    internal void AdvanceDamagedFields(Player? player, ref Direction contacts)
    {
        // $01:D71A compares each field with the unshifted device target.
        // Within 24 pixels it resets the side's timer to FF and clears bit
        // 7 of its stop flags. The subsequent device update wraps FF to zero.
        foreach (var reference in fields)
        {
            if (reference.Target is not { Alive: true, MarkedToRemove: false } field)
                continue;
            bool advance = !FieldStopped && (destructionTimer == 0 || (destructionTimer & 0x80) != 0 || fieldStopRequested);
            if (destructionTimer != 0 && field.IsNearDeviceTarget)
            {
                destructionTimer = byte.MaxValue;
                fieldStopRequested = false;
                advance = true;
            }
            else if (!advance)
            {
                fieldStopRequested = true;
            }

            if (field.Step(FieldStopped || !advance, ReturnSpeed, player, ref contacts) && advance)
            {
                FieldStopped = true;
                fieldStopRequested = true;
            }
        }
    }

    internal void ClearFieldStop()
    {
        FieldStopped = allocationStopped = false;
    }

    internal void RemoveFields()
    {
        foreach (var field in fields)
            field.Target?.Kill();
        fields.Clear();
    }
}

/// <summary>Small object 07. Only the segment with the current generation moves.</summary>
internal sealed class SlidameTrail : OriginalAnimatedEnemy
{
    public EntityReference<SlidameSideDevice> Owner
    {
        get; set;
    }
    public int Generation
    {
        get; set;
    }
    public override EnemyDefinition Definition => Slidame.Data;
    public override bool UpdateAfterCamera => true;
    public override bool InitializeInCurrentUpdate => true;
    private bool waiting;
    private bool returning;
    private bool breaking;

    [Precache]
    internal static void Precache()
    {
    }

    protected override void InitializeOriginalControl()
    {
        SlidameArt.UsePalette(this);
        waiting = returning = breaking = false;
        ContactDamage = 0;
        Invincible = true;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        CheckTouchingEntities = false;
        KillOnOffscreen = false;
        var owner = Owner.Target;
        Direction = owner.Direction;
        SetOriginalAnimation(8);
        MoveOriginal((short) (owner.Right ? 0x200 : -0x200), 0);
    }

    protected override void ThinkOriginalControl()
    {
        if (Owner?.Target is not { Alive: true, MarkedToRemove: false } owner)
        {
            Kill();
            return;
        }
        if (owner.Dismantling)
        {
            if (returning && !waiting && !breaking && owner.TrailCanAdvanceDuringDestruction && owner.Generation == Generation)
                MoveOriginal(owner.ReturnSpeed, 0);
            Dismantle(owner.DestructionGeneration);
            return;
        }
        if (owner.Finished)
        {
            Kill();
            return;
        }
        if (owner.Waiting)
            waiting = true;
        if (owner.Returning && !returning)
        {
            waiting = true;
            returning = true;
            // $01:E9E4 enters phase 06 and still runs the script at $01:E9E6.
            SetOriginalAnimation(9);
        }
        else if (returning)
        {
            if (owner.Generation < Generation)
            {
                Kill();
                return;
            }
            // $01:E9FD selects the current joint. Only the following
            // visit to phase 08 integrates its half-pixel velocity.
            if (owner.Generation == Generation)
            {
                if (!waiting)
                    MoveOriginal(owner.ReturnSpeed, 0);
                waiting = false;
            }
        }
        else if (!waiting && owner.Generation == Generation)
            MoveOriginal((short) (owner.Right ? 0x200 : -0x200), 0);
        else
            waiting = true;
        AdvanceOriginalAnimation();
    }

    private void Dismantle(int destructionGeneration)
    {
        if (destructionGeneration == Generation)
        {
            // $01:E95D refreshes animation 0C and queues 23 each time the
            // counter matches, until the side progresses to the next segment.
            Engine.PlayCommonSound(CommonAudioAction.EnemyExplosion, OriginalGame.X2,
                "Slidame trail destruction", typeof(SlidameTrail).FullName);
            SetOriginalAnimation(12);
            breaking = true;
            return;
        }
        if (breaking)
        {
            AdvanceOriginalAnimation();
            if ((OriginalAnimation.Flags & 0x80) != 0)
                Kill();
        }
    }

    protected override void OnDeath()
    {
        SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 0x20, 40).Pool.Release(Index, Origin);
        base.OnDeath();
    }
}

/// <summary>Large effect 03. Crosses the stage a half tile at a time, updating
/// placed terrain and reporting an arrival at its stopping line.</summary>
internal sealed class SlidameField : Sprite, IPlayerSolidContactSource
{
    public EntityReference<SlidameSideDevice> Owner
    {
        get; set;
    }
    public int StartOffset
    {
        get; set;
    }
    public int EndX
    {
        get; set;
    }
    public int FieldType
    {
        get; set;
    }
    private bool initialized;
    private bool stopped;
    private bool usesOriginalMaps;
    private bool contactVisible;
    [XSharp.Serialization.NamedSnapshotOnly] private Direction blocking, wall;
    [XSharp.Serialization.NamedSnapshotOnly] private int lastColumnX = int.MinValue;

    internal bool BlocksRise => (blocking & Direction.UP) != 0;

    public PlayerSolidContact GetPlayerSolidContact(Player player) =>
        Owner?.Target is { Alive: true, MarkedToRemove: false } ? new(blocking, wall) : default;

    internal bool IsNearDeviceTarget
    {
        get
        {
            int deviceTarget = EndX - StartOffset;
            int distance = unchecked((short) (deviceTarget - PixelOrigin.X.Floor()));
            return System.Math.Abs(distance) < 24;
        }
    }

    [Precache]
    internal static void Precache()
    {
    }

    protected override void OnCreateResources()
    {
        // The factory assigns FieldType after OnCreate. Choose the bank once
        // the release record is available and before building the animation.
        string name = SlidameArt.Sheet(FieldType);
        if (!ResourcesCreated && Engine.GetSpriteSheetByName(name)?.GetFrameSequence("Original") != null)
        {
            DefaultDirection = Direction.LEFT;
            SpriteSheetName = name;
            PaletteName = name;
            SetAnimationNames("Original");
            InitialAnimationName = "Original";
        }
        base.OnCreateResources();
    }

    protected override void DoPhysics()
    {
        // The large effect scan owns the half-pixel integration in Step.
    }

    protected override Box GetHitbox()
    {
        return Box.EMPTY_BOX;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = CheckTouchingEntities = false;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        CollisionData = CollisionData.NONE;
        Direction = StartOffset < 0 ? Direction.RIGHT : Direction.LEFT;
        if (CurrentAnimation != null)
            SetCurrentAnimationByName("Original", SlidameArt.Pose(FieldType));
        Animating = Visible = false;
        usesOriginalMaps = SlidameTerrain.UsesOriginalMaps(Engine, FieldType);
    }

    protected override void OnThink()
    {
        if (Owner?.Target is not { Alive: true, MarkedToRemove: false })
            Kill();
    }

    internal bool Step(bool sideStopped, short returnSpeed, Player? player, ref Direction contacts)
    {
        if (!initialized)
        {
            Origin += (StartOffset, 0);
            PlaceTerrain();
            initialized = true;
        }
        // $01:D780 tests the previous draw request, then resolves contact before motion.
        blocking = wall = Direction.NONE;
        if (usesOriginalMaps && contactVisible && player != null && player.Health > 0)
        {
            contacts |= SlidameFieldContact.Resolve(FieldType, StartOffset > 0, Origin, player.Origin, player.Hitbox,
                out var offset, out blocking, out wall);
            if (offset != Vector.NULL_VECTOR)
                player.Origin += offset;
        }
        if (!stopped && !sideStopped)
        {
            Origin += (FixedSingle.FromSubpixels(returnSpeed), 0);
            if ((Origin.X.Floor() & 15) == 8)
                PlaceTerrain();
        }
        stopped |= Origin.X.Floor() == EndX;
        if (Engine.Camera is { } camera)
        {
            Vector relative = PixelOrigin - camera.LeftTop.RoundToFloor();
            contactVisible = relative.X >= -96 && relative.X < 352 && relative.Y >= -80 && relative.Y < 304;
        }
        Visible = contactVisible && CurrentAnimation != null;
        return stopped;
    }

    private void PlaceTerrain()
    {
        if (!usesOriginalMaps)
            return;
        int x = PixelOrigin.X.Floor();
        SlidameTerrain.PlaceColumn(Engine, FieldType, PixelOrigin, lastColumnX == x);
        lastColumnX = x;
    }

    protected override void OnDeath()
    {
        SnesObjectPoolController.GetOrCreate(Engine, 0x1518, 0x30, 16).Pool.Release(Index, Origin);
        base.OnDeath();
    }
}
