using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using static XSharp.Engine.Entities.Enemies.Bosses.ChillPenguin.ChillPenguin;

namespace XSharp.Engine.Entities.Enemies.Bosses.ChillPenguin;

public enum PenguinLeverState
{
    SHOWING,
    IDLE,
    PULLED,
    HIDING
}

public class PenguinLever : Sprite, IFSMEntity<PenguinLeverState>, IMovieActorState
{
    #region Precache
    [Precache]
    internal static void Precache()
    {
        Engine.CallPrecacheAction<ChillPenguin>();
    }
    #endregion

    private int showingFrameCounter;
    [XSharp.Serialization.NamedSnapshotOnly] private ushort bossSlot;
    [XSharp.Serialization.NamedSnapshotOnly] private byte queue;
    [XSharp.Serialization.NamedSnapshotOnly] private long initializedFrame;
    [XSharp.Serialization.NamedSnapshotOnly] private Direction requestedFacing;
    [XSharp.Serialization.NamedSnapshotOnly] private bool pendingWithdrawal;
    [field: XSharp.Serialization.NamedSnapshotOnly] internal int StormTicks { get; private set; }

    internal bool PullRequested => requestedFacing != Direction.NONE;
    internal int TravelTicks => State switch
    {
        PenguinLeverState.SHOWING => PENGUIN_LEVER_MOVING_FRAMES - showingFrameCounter,
        PenguinLeverState.HIDING => 32 - showingFrameCounter,
        _ => 0
    };
    internal int ItemPhase => Spawning ? 0 : State switch
    {
        PenguinLeverState.SHOWING => 2,
        PenguinLeverState.IDLE => 4,
        PenguinLeverState.PULLED => 6,
        _ => 8
    };

    internal bool Slotted => CameraEventSlotAddress != 0;
    // $80:D329 visits the item bank before $80:D508 visits Penguin.
    // A request made by the boss therefore survives until the next pass.
    public override int ControllerPriority => Slotted ? -1 : base.ControllerPriority;
    protected override byte? OriginalObjectQueue => Slotted ? queue : base.OriginalObjectQueue;
    public override byte? OriginalObjectPalette => Slotted ? (byte)4 : base.OriginalObjectPalette;
    public override byte? OriginalObjectPriority => Slotted ? (byte)2 : base.OriginalObjectPriority;

    object IMovieActorState.DescribeMovieActor() => !Slotted ? null : new
    {
        phase = ItemPhase, bossLink = bossSlot, travelTicks = TravelTicks,
        PullRequested, stormDirection = Direction == Direction.RIGHT, StormTicks, queue,
        // $87:EF92 selects this single cell but never advances it.
        image = CurrentAnimation is { Name: "Lever", CurrentFrame: 0 } ? 23 : (int?)null,
        cursor = 0xD0A1, flags = 128, remaining = 4
    };

    internal void SpawnForBoss(ushort boss, Vector fallback)
    {
        if (!Engine.UseOriginalObjectSlots || Engine.CurrentGame != OriginalGame.X1 ||
            Engine.PlayerPhysics is not StrictMegaManXPhysicsProfile)
        {
            Origin = fallback;
            Spawn();
            return;
        }

        // $81:B5CC writes only the selector and owner. Position, the
        // parameter and the submission queue survive the previous item.
        var slots = SnesObjectPoolController.GetOrCreate(Engine, 0x1628, 48, 16);
        if (!slots.TryReserveUntilDeath(this, out var slot))
            return;
        CameraEventSlotAddress = slot.Address;
        bossSlot = boss;
        var pool = slots.Pool;
        queue = pool.ReadRetainedByte(Index, 0x12);
        Origin = slot.ApplyFractions((pool.ReadRetainedWord(Index, 5), pool.ReadRetainedWord(Index, 8)));
        pool.WriteRetainedByte(Index, 10, 0x12);
        pool.WriteRetainedWord(Index, 12, boss);
        Visible = false;
        Spawn();
    }

    internal void RequestPull(Direction facing)
    {
        if (Slotted && Alive && State == PenguinLeverState.IDLE)
            requestedFacing = facing;
    }

    public PenguinLeverState State
    {
        get;
        set;
    } = PenguinLeverState.IDLE;

    public PenguinLever()
    {
        SpriteSheetName = "ChillPenguin";

        SetAnimationNames("Lever");
    }

    public override FixedSingle GetGravity()
    {
        return 0;
    }

    protected override Box GetHitbox()
    {
        return PENGUIN_LEVER_HITBOX;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();

        CheckCollisionWithWorld = false;
        if (Slotted)
        {
            // The boss has already placed the room. The lever samples
            // the foreground camera on its own first visit.
            var camera = Engine.WorldCameraLeftTop;
            Origin = (FixedSingle.FromPixelsAndSubPixels(camera.X.Floor() + 128, (byte)(Origin.X.RawValue >> 8)),
                FixedSingle.FromPixelsAndSubPixels(camera.Y.Floor() + 12, (byte)(Origin.Y.RawValue >> 8)));
            State = PenguinLeverState.IDLE;
            Direction = Direction.LEFT;
            requestedFacing = Direction.NONE;
            pendingWithdrawal = false;
            StormTicks = 0;
            initializedFrame = Engine.FrameCounter;
            SetCurrentAnimationByName("Lever", 0);
            Animating = false;
            Visible = InX1Viewport();
        }

        Show();
    }

    public void Show()
    {
        if (State == PenguinLeverState.IDLE)
        {
            showingFrameCounter = 0;
            State = PenguinLeverState.SHOWING;
        }
    }

    internal void ObserveDefeat()
    {
        if (!Slotted || !Alive || State is not (PenguinLeverState.IDLE or PenguinLeverState.PULLED))
            return;
        // $87:F0F5 tests +$27 only after the ordinary pull/countdown.
        // The storm bytes survive until $87:F075 releases this record.
        AdvanceStorm();
        Hide();
    }

    private void AdvanceStorm()
    {
        if (State == PenguinLeverState.IDLE && PullRequested)
        {
            Direction = requestedFacing;
            requestedFacing = Direction.NONE;
            State = PenguinLeverState.PULLED;
            StormTicks = PENGUIN_MIST_FRAMES;
        }
        else if (State == PenguinLeverState.PULLED && --StormTicks == 0)
            State = PenguinLeverState.IDLE;
    }

    public void Hide()
    {
        if (Slotted)
        {
            showingFrameCounter = 0;
            requestedFacing = Direction.NONE;
            State = PenguinLeverState.HIDING;
            pendingWithdrawal = Engine.FreezingSprites;
        }
        else if (State == PenguinLeverState.IDLE)
        {
            showingFrameCounter = 0;
            State = PenguinLeverState.HIDING;
        }
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Slotted && (Engine.Paused || Engine.FrameCounter == initializedFrame))
            return;

        switch (State)
        {
            case PenguinLeverState.SHOWING:
                showingFrameCounter++;
                Origin += Vector.DOWN_VECTOR;
                if (showingFrameCounter == PENGUIN_LEVER_MOVING_FRAMES)
                    State = PenguinLeverState.IDLE;

                break;

            case PenguinLeverState.IDLE when Slotted:
            case PenguinLeverState.PULLED when Slotted:
                AdvanceStorm();
                break;

            case PenguinLeverState.HIDING:
                // The release callback finishes the restricted item pass.
                // $87:F069 first integrates the lift on the following visit.
                if (Slotted && pendingWithdrawal)
                {
                    pendingWithdrawal = false;
                    break;
                }
                showingFrameCounter++;
                Origin += Vector.UP_VECTOR;
                if (Slotted)
                {
                    if (TravelTicks == 0)
                    {
                        StormTicks = 0;
                        Kill();
                        return;
                    }
                }
                else if (showingFrameCounter == PENGUIN_LEVER_MOVING_FRAMES)
                    State = PenguinLeverState.IDLE;

                break;
        }
        if (Slotted)
            Visible = InX1Viewport();
    }
}