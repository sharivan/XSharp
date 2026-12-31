using XSharp.Enemies.Common.Native;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Engine.Parity;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;

namespace XSharp.Engine.Entities.Objects;

/// <summary>Catfish's $37 platform. The actor survives offscreen and shares
/// the weapon's capture scan with enemies, but has its own reaction 5.</summary>
public sealed class X3GravityWellPlatform : Sprite, IPlayerSolidContactSource
{
    private enum Motion { Rest, Rising, Hold, Returning }
    [NamedSnapshotOnly] private Vector restingOrigin;
    [NamedSnapshotOnly] private int homeY;
    [NamedSnapshotOnly] private Vector restingVelocity;
    [NamedSnapshotOnly] private bool initialized;
    [NamedSnapshotOnly] private bool suspended;
    [NamedSnapshotOnly] private EntityReference<Player> rider;
    [NamedSnapshotOnly] private Direction blockedFace;
    [NamedSnapshotOnly] private EntityReference<X3GravityWellWeapon> field;
    [NamedSnapshotOnly] private Motion motion;
    [NamedSnapshotOnly] private int hold;
    [NamedSnapshotOnly] private NativeSpriteAnimation script = new();

    // An imported owner that we cannot restore still prevents a later
    // camera crossing from starting a second, stationary instance.
    [field: NamedSnapshotOnly]
    internal bool UnresolvedImportedOwner { get; set; }

    [Precache]
    internal static void Precache() => Engine.PrecacheGravityPlatform();

    public override bool CanSpawnFromProximity() =>
        !UnresolvedImportedOwner && base.CanSpawnFromProximity();

    // $01:CBC1 selects list 6. $CBE7, $CC24 and $CC5A all submit
    // the same enemy slot before the movement for that state.
    protected override byte? OriginalObjectQueue => 6;
    protected override int? ObjectSubmissionIndex => X3SubmissionOrder(CameraEventSlotAddress);
    public override byte? OriginalObjectPriority => 2;

    protected override bool ContactsEnabledByDefault => false;
    protected override bool AutomaticallyRetireOffscreen => false;

    protected override void OnCreate()
    {
        base.OnCreate();
        SpriteSheetName = nameof(X3GravityWellPlatform);
        MirrorAnimationFromDirection = false;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Static = Invincible = true;
        Visible = !UseX3CameraEventSlot;
        Animating = KillOnOffscreen = false;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        restingOrigin = Origin;
        homeY = restingOrigin.Y.Floor();
        restingVelocity = Vector.NULL_VECTOR;
        initialized = suspended = false;
        rider = null;
        blockedFace = Direction.NONE;
        field = null;
        hold = 0;
        motion = Motion.Rest;
        SelectLight(0);
    }

    private void SelectLight(int selector) =>
        script.Set(BaseEngine.GravityPlatformAnimations, selector, Engine.ReadGravityPlatformAnimation);

    internal (ushort Cursor, byte Remaining, byte Frame) Light =>
        (script.ScriptAddress, script.Remaining, script.Frame);

    internal void ResumeStationary(ushort cursor, byte ticks, byte image, bool submitted)
    {
        // The imported 02/00 record already completed $01:CBBB..CBE6.
        restingOrigin = Origin;
        homeY = restingOrigin.Y.Floor();
        initialized = true;
        Visible = submitted;
        if (ticks == 0) return;

        // Walk the idle list only. +17 holds the assembly ID. The flags
        // for the loop at the last cell belong to the script entry itself.
        var candidate = new NativeSpriteAnimation();
        candidate.Set(BaseEngine.GravityPlatformAnimations, 0, Engine.ReadGravityPlatformAnimation);
        while (candidate.ScriptAddress < cursor && (candidate.Flags & 128) == 0)
        {
            if (candidate.Remaining == 0) return;
            for (int i = candidate.Remaining; i > 0; i--)
                candidate.Advance(0x3F0000, Engine.ReadGravityPlatformAnimation);
        }
        if (candidate.ScriptAddress != cursor || candidate.Frame != (image & 127) || ticks > candidate.Remaining)
            return;
        while (candidate.Remaining > ticks)
            candidate.Advance(0x3F0000, Engine.ReadGravityPlatformAnimation);
        script = candidate;
        SetCurrentAnimationByName("Original", script.Frame);
        Animating = false;
    }

    public PlayerSolidContact GetPlayerSolidContact(Player player)
    {
        if (player == null) return default;
        if (rider?.Target == player) return new(Direction.DOWN);
        return ReferenceEquals(Engine.Player, player) ? new(blockedFace) : default;
    }

    internal void BindGravityWell(X3GravityWellWeapon source)
    {
        // Only charged column $15 on row $11 yields response 5. The
        // ordinary mode also includes the descending substate ($01:A5D6).
        if (!Alive || MarkedToRemove || !initialized || suspended || !source.Charged ||
            motion is Motion.Rising or Motion.Hold ||
            !ReferenceEquals(Engine.EntityLayout(this), Engine.EntityLayout(source))) return;
        field = Engine.Entities.GetReferenceTo(source);
        motion = Motion.Rising;
    }

    internal bool HoldsGravityWell(X3GravityWellWeapon source) =>
        Alive && !MarkedToRemove && motion == Motion.Rising && field?.Target == source &&
        homeY - Origin.Y.Floor() < 192;

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.Paused) return;
        rider = null;
        blockedFace = Direction.NONE;
        if (suspended || UseX3CameraEventSlot && CameraEventSlotAddress == 0) return;
        if (motion == Motion.Rest && (Origin != restingOrigin || Velocity != restingVelocity))
        {
            suspended = true;
            return;
        }
        // A sandbox can disable the original slot pool after spawning
        // the deck. Only the native path waits for $02:D636 submission.
        if (!UseX3CameraEventSlot)
            Visible = true;
        if (!initialized)
            initialized = true;
        else
        {
            // $01:CC5A requests $02:D636 with the pre-movement
            // coordinates. $CC5E advances even outside the draw window.
            if (UseX3CameraEventSlot)
                Visible = X3VerticalLiftControl.CanDraw(Origin.X.Floor() - Engine.Camera.Left.Floor(),
                    Origin.Y.Floor() - Engine.Camera.Top.Floor());
            script.Advance(0x3F0000, Engine.ReadGravityPlatformAnimation);
            MovePlatform();
        }
        SetCurrentAnimationByName("Original", script.Frame);
        Animating = false;
    }

    private void MovePlatform()
    {
        switch (motion)
        {
            case Motion.Rest:
                ResolveRider();
                break;
            case Motion.Rising:
                // $02:DD54 changes next dispatch, then returns to $01:CBF3.
                if (field?.Target is not { Alive: true, MarkedToRemove: false, FieldActive: true })
                {
                    field = null;
                    motion = Motion.Hold;
                }
                if (hold == 0)
                {
                    SelectLight(1);
                    Velocity = (0, FixedSingle.FromSubpixels(-192));
                    hold = 60;
                    break;
                }
                // $01:CC0D calls the rider helper before integrating. The
                // contact correction on the next visit catches the rider up.
                ResolveRider();
                if (homeY - Origin.Y.Floor() < 192)
                    Origin += Velocity;
                break;
            case Motion.Hold:
                ResolveRider();
                if (--hold == 0)
                {
                    SelectLight(0);
                    Velocity = (0, FixedSingle.FromSubpixels(224));
                    motion = Motion.Returning;
                }
                break;
            case Motion.Returning:
                // $01:CC81 carries the integer Y delta, then resolves terrain.
                ResolveRider();
                int y = Origin.Y.Floor();
                Origin += Velocity;
                if (rider?.Target is { } player) player.Origin += (0, Origin.Y.Floor() - y);
                LandOnTerrain();
                break;
        }
    }

    private void LandOnTerrain()
    {
        int x = Origin.X.Floor(), y = Origin.Y.Floor() + 20;
        bool Solid(int column) => Engine.World.ForegroundLayout.GetMapFrom(
            new Vector(column, y) + Consts.WORLD_OFFSET)?.CollisionData.IsSolidBlock() == true;
        // $04:C17B uses the second $C5D4 rectangle. Check center first and
        // retain the subpixel when snapping to the solid terrain below it.
        if (!Solid(x) && !Solid(x - 32) && !Solid(x + 32)) return;
        Origin += (0, 3 - (y & 15));
        // $01:CC9C only clears the substate. Preserve $1C and the original
        // height cap at +$36 for another charged field.
        restingVelocity = Velocity;
        motion = Motion.Rest;
        restingOrigin = Origin;
    }

    private void ResolveRider()
    {
        if (Engine.Player is not { Alive: true, MarkedToRemove: false, Dying: false, NoClip: false,
                PlayerSpawning: false, IsCaptured: false, MountedVehicle: null, CheckCollisionWithSolidSprites: true } player ||
            player.Health <= 0 || !ReferenceEquals(Engine.EntityLayout(this), Engine.EntityLayout(player)))
            return;

        // $01:CC73 -> $01:CCBB presets $80, then $04:BFAE uses $06:C5D4.
        // Only the top branch at $04:C01E sets the actor's support bit.
        int x = player.Origin.X.Floor(), y = player.Origin.Y.Floor();
        var box = player.Hitbox;
        var target = new X3CapsuleCollisionControl.Rectangle(
            (short)(box.Center.X.Floor() - x), (short)(box.Center.Y.Floor() - y),
            (byte)(box.Width.Floor() / 2), (byte)(box.Height.Floor() / 2));
        var overlap = X3CapsuleCollisionControl.Intersect(
            unchecked((ushort)Origin.X.Floor()), unchecked((ushort)Origin.Y.Floor()), new(0, 0, 32, 16),
            unchecked((ushort)x), unchecked((ushort)y), target);
        var step = X3CapsuleCollisionControl.Resolve(overlap, suppressCrush: true);
        // $04:BFAE also corrects the sides and underside. These contacts
        // block movement without granting wall jumps or a ride on the next
        // lift step. Preserve both fractional bytes and the player's speed.
        if (step.DeltaX != 0 || step.DeltaY != 0)
            player.Origin += (step.DeltaX, step.DeltaY);
        if (step.Rider) rider = Engine.Entities.GetReferenceTo(player);
        else blockedFace = step.PlayerFlags switch
        {
            1 => Direction.RIGHT, 2 => Direction.LEFT, 8 => Direction.UP, _ => Direction.NONE
        };
    }
}
