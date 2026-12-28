using XSharp.Engine.Content;
using XSharp.Engine.Graphics;
using XSharp.Engine.Levels;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Objects;

/// <summary>The bounded form owns a type-zero record and can resume an imported slot.</summary>
internal sealed class X2SinkingPlatform : X2StagPillar { }

/// <summary>X2 stage four, type zero $12. Both slot policies use $02:DF75.</summary>
internal class X2StagPillar : Sprite, IPlayerSolidContactSource, ICameraShakeSource
{
    private const string Sheet = "X2 Stag Pillar";
    private const int LavaSurface = 0x06B0;
    internal enum PlatformPhase { Pending, Waiting, ContactUnresolved, Releasing, Holding, Descending }

    internal const int SetupOffset = 88;
    internal PlatformPhase Phase { get; private set; }
    internal int PeriodicTicks { get; private set; }
    internal Vector StoredVelocity { get; private set; }
    internal bool DrawRequested { get; private set; }
    internal int Remaining { get; private set; }
    private Direction contact;
    private SteppedShakeControl shake = new();

    public override byte? OriginalObjectPalette => 4;
    public bool CameraShakeActive => shake.Active;
    public Vector CameraShakeOffset => new(shake.Offset, 0);
    public PlayerSolidContact GetPlayerSolidContact(Player player) => new(contact);

    protected override bool ContactsEnabledByDefault => false;
    protected override bool AutomaticallyRetireOffscreen => false;
    protected override Box GetHitbox() => Box.EMPTY_BOX;

    [Precache]
    internal static void Precache()
    {
        const string path = "Objects/X2/StagPillar.bin";
        Engine.PrecacheNativeSoundContext(OriginalGame.X2, "Song-16");
        if (Engine.AssetExistsForPrecache(path))
            Engine.PrecacheObjectBank(path, [Sheet], 28, 1, 0, maxHeight: 176);
    }

    internal static void PlaceNative(BaseEngine engine, Vector origin)
    {
        if (engine.CurrentGame != OriginalGame.X2) return;
        if (engine.UseOriginalObjectSlots)
            engine.Entities.Create<X2SinkingPlatform>(new { Origin = origin }).Target.Place();
        else
            engine.Entities.Create<X2StagPillar>(new { Origin = origin }).Target.Place();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        MirrorAnimationFromDirection = false;
        if (Engine.GetSpriteSheetByName(Sheet)?.GetFrameSequence("Original") == null) return;
        SpriteSheetName = Sheet;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = Animating = false;
        CheckCollisionWithSolidSprites = CheckCollisionWithWorld = CheckTouchingEntities = false;
        if (CameraEventSlotAddress == 0)
        {
            Phase = PlatformPhase.Pending;
            StoredVelocity = Vector.NULL_VECTOR;
            DrawRequested = false;
        }
        Velocity = StoredVelocity;
        contact = Direction.NONE;
        shake.Begin(0, 3, 1);
        Remaining = 0;
        Visible = DrawRequested && CurrentAnimation != null;
    }

    protected override void DoPhysics() { }

    protected override bool RestorePropertyOnSpawn(string name) =>
        !(name == nameof(Origin) && CameraEventSlotAddress != 0) && base.RestorePropertyOnSpawn(name);

    internal static SnesObjectPoolController StageObjects(BaseEngine engine) =>
        SnesObjectPoolController.GetOrCreate(engine, 0x1518, 48, 16);

    internal bool TryReserve(Vector position)
    {
        if (!Engine.UseOriginalObjectSlots || Engine.CurrentGame != OriginalGame.X2)
            return false;
        var objects = StageObjects(Engine);
        if (!objects.TryReserveUntilDeath(this, out var slot))
            return false;
        CameraEventSlotAddress = slot.Address;
        AdoptSlot(objects, slot.ApplyFractions(position), PlatformPhase.Pending, 0, false);
        return true;
    }

    internal void AdoptSlot(SnesObjectPoolController objects, Vector position, PlatformPhase phase,
        int periodicTicks, bool drawRequested)
    {
        Origin = position;
        StoredVelocity = objects.RetainedVelocity(this);
        Phase = phase;
        PeriodicTicks = periodicTicks;
        DrawRequested = drawRequested;
    }

    // $02:E0B4 samples the real shared sequence on setup and on expiry.
    private void ReloadPeriod() => PeriodicTicks = (Engine.RNG.NextValue() & 127) + 64;

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.FreezingSprites)
        {
            // The restricted pass only retests previously submitted records.
            DrawRequested = DrawRequested && InSubmissionWindow();
            Visible = DrawRequested && CurrentAnimation != null;
            return;
        }
        Visible = DrawRequested = false;
        contact = Direction.NONE;
        shake.Advance();
        if (Phase == PlatformPhase.Releasing)
        {
            // $02:E05A clears the lifecycle words on a separate type-zero
            // pass. The last countdown is still present in the vacant slot.
            if (CameraEventSlotAddress != 0)
                StageObjects(Engine).Pool.WriteRetainedByte(Index, 47, (byte)PeriodicTicks);
            RetireForProximity();
            return;
        }
        if (Phase == PlatformPhase.Pending)
        {
            // $02:DF80 preserves both fractions. These words survive release
            // and may be observed by a subsequent health item before setup.
            Origin += new Vector(0, SetupOffset);
            StoredVelocity = Velocity = Vector.NULL_VECTOR;
            if (CameraEventSlotAddress != 0)
            {
                var pool = StageObjects(Engine).Pool;
                pool.WriteRetainedWord(Index, 26, 0);
                pool.WriteRetainedWord(Index, 28, 0);
            }
            ReloadPeriod();
            Phase = PlatformPhase.Waiting;
            return;
        }

        if (Engine.Player is not { } player) return;
        int dx = player.Origin.X.Floor() - Origin.X.Floor();
        int dy = player.Origin.Y.Floor() - Origin.Y.Floor();
        // $02:E0C0 tests whole player deltas before the periodic decrement.
        if (System.Math.Abs(dx) >= 384 || System.Math.Abs(dy) >= 384)
        {
            Phase = PlatformPhase.Releasing;
            return;
        }
        if (Phase == PlatformPhase.ContactUnresolved)
        {
            if (player.SpriteCollider == null) return;
            Phase = PlatformPhase.Waiting;
        }
        if (--PeriodicTicks == 0)
        {
            Engine.PlayNativeSound(OriginalGame.X2, 0x70, "Pillar pulse", nameof(X2StagPillar), "Song-16");
            ReloadPeriod();
        }

        // $06:E6BA is centered six pixels above the anchor. Keep the
        // unresolved marker for a replay without a player collider.
        if (Phase == PlatformPhase.Waiting && !player.CheckCollisionWithSolidSprites && Overlaps(player) &&
            player.SpriteCollider == null)
        {
            Phase = PlatformPhase.ContactUnresolved;
            return;
        }
        contact = X2MovingSolid.Probe(player, Origin + (0, -6), 16, 90, out var push, out _);
        if (contact != Direction.NONE) player.Origin += push;
        // The second probe at $02:DFDA includes side contact after the
        // first correction. Either contribution enables $08:CD2E.
        bool carry = contact == Direction.DOWN ||
            player is { Alive: true, Dying: false, MarkedToRemove: false, NoClip: false, CheckCollisionWithSolidSprites: true }
            && Overlaps(player);
        var before = PixelOrigin;
        MovePillar(carry);
        if (carry) player.Origin += PixelOrigin - before;
        DrawRequested = InSubmissionWindow();
        Visible = DrawRequested && CurrentAnimation != null;
    }

    private bool Overlaps(Player player) =>
        System.Math.Abs(player.Origin.X.Floor() - Origin.X.Floor()) <= 22 &&
        System.Math.Abs(player.Origin.Y.Floor() + (player.Dashing ? 5 : -1) - Origin.Y.Floor() + 6)
            <= 90 + (player.Dashing ? 8 : 14);

    private void MovePillar(bool contactNow)
    {
        switch (Phase)
        {
            case PlatformPhase.Waiting:
                if (!contactNow) return;
                Remaining = 10;
                Phase = PlatformPhase.Holding;
                return;
            case PlatformPhase.Holding:
                if (Remaining != 0)
                {
                    Remaining--;
                    return;
                }
                StoredVelocity = Velocity = (0, 1);
                Remaining = (LavaSurface + 96 - Origin.Y.Floor()) & 255;
                shake.Begin((byte)Remaining, 3, 1);
                Phase = PlatformPhase.Descending;
                return;
            case PlatformPhase.Descending:
                if (Remaining == 0)
                {
                    Phase = PlatformPhase.Releasing;
                    return;
                }
                if ((--Remaining & 63) == 0)
                    Engine.PlayNativeSound(OriginalGame.X2, 0x71, "Pillar descent", nameof(X2StagPillar), "Song-16");
                Origin += StoredVelocity;
                if ((ILogicClockSource.GetTick(this) & 1) != 0)
                    IX2DustEmitter.RequestPillarDust(this, new Vector(Origin.X, LavaSurface));
                return;
        }
    }

    // $00:D834 queues the object using the camera before this update's
    // scroll. The request flag is independent of rendering and queue space.
    private bool InSubmissionWindow()
    {
        int dx = Origin.X.Floor() - Engine.Camera.Left.Floor();
        int dy = Origin.Y.Floor() - Engine.Camera.Top.Floor();
        return dx is >= -96 and < 352 && dy is >= -80 and < 304;
    }
}
