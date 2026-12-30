using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>$3C:CA25. The body owns the room until the defeat routine
/// widens the camera. The fixed actor can remain after that handoff.</summary>
public sealed class Rex : ProjectionActor, IX3WeaponTarget
{
    internal const string Sheet = "X3.Rex";
    private static byte[] motion, terrain, companion;
    private EntityReference<RexGate> gate;
    private EntityReference<RexPartner> partner;
    private EntityReference<X3CameraBoundsController> cameraControl;
    private Box previousBounds, arena;
    private bool ownsBounds, received;
    private long initialized;
    public RexControl Control { get; private set; } = new();
    public int Countdown { get; private set; }
    internal ushort Record => CameraEventSlotAddress;
    internal bool Restricted => partner?.Target is { Alive: true, MarkedToRemove: false } actor &&
        actor.Control.RestrictEnemies;
    public override OriginalGame SoundGame => OriginalGame.X3;
    public override byte? OriginalObjectPriority => 2;
    // $3C:CB25 uses $02:DF64. $CB68 forces the hit palette on contact.
    private bool Flashing => Health > 0 && (received || Control.Flash > 0 &&
        ((Engine.Player?.X3LogicCounter ?? (byte)Engine.FrameCounter) & 2) == 0);

    public override byte? OriginalObjectPalette => Flashing ? (byte)0 : (byte)4;

    public override Palette Palette
    {
        get => Flashing ? Engine.GetPaletteByName("flashingPalette") ?? base.Palette : base.Palette;
        set => base.Palette = value;
    }

    protected override byte? OriginalObjectQueue => 6;
    protected override bool UsesSingleHitFlash => false;
    bool IX3WeaponTarget.ActiveForTargeting => CheckTouchingEntities;
    bool IX3WeaponTarget.Submitted => Visible;

    [Precache(PerLevel = true)]
    internal static void Precache()
    {
        var assembly = typeof(Rex).Assembly;
        motion = Engine.PrecacheObjectBank("Objects/X3/Rex.bin", [Sheet], 215, 33, 250 + 32, 0, 128, 1, 128, assembly);
        terrain = Engine.PrecacheObjectBank("Objects/X3/RexGate.bin", [RexGate.Sheet], 64, 7, 41, 0, 128, 1, 128, assembly);
        companion = Engine.PrecacheObjectBank("Objects/X3/RexPartner.bin", [RexPartner.Sheet],
            0, 21, 0x28F + 125 + 292, 64, 128, 1, 128, assembly);
        Engine.PrecacheEntityAssets<RexGate>();
        Engine.PrecacheEntityAssets<RexPartner>();
        Engine.PrecacheEntityAssets<RexShot>();
        Engine.PrecacheEntityAssets<RexAttachment>();
        Engine.PrecacheNativeSoundContext(OriginalGame.X3);
    }

    internal static int Read(int address, bool single)
    {
        (byte[] data, int offset) = address switch
        {
            >= RexControl.Scripts and < RexControl.Scripts + 250 => (motion, address - RexControl.Scripts),
            >= 0x06F0A9 and < 0x06F0C9 => (motion, 250 + address - 0x06F0A9),
            >= RexGate.Scripts and < RexGate.Scripts + 41 => (terrain, address - RexGate.Scripts),
            >= RexPartnerControl.Scripts and < RexPartnerControl.Scripts + 0x28F =>
                (companion, address - RexPartnerControl.Scripts),
            _ => throw new ArgumentOutOfRangeException(nameof(address))
        };
        return single ? data[offset] : data[offset] | data[offset + 1] << 8;
    }

    internal static ReadOnlySpan<byte> Message(byte id) => id switch
    {
        0x48 => companion.AsSpan(0x28F, 125),
        0x49 => companion.AsSpan(0x28F + 125, 292),
        _ => throw new ArgumentOutOfRangeException(nameof(id))
    };

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = PaletteName = Sheet;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override Box GetHitbox() => new((0, -6), (-28, -38), (28, 38));

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Control = new();
        ownsBounds = received = false;
        cameraControl = null;
        partner = null;
        gate = null;
        Countdown = 0;
        if (motion is not { Length: 282 } || terrain is not { Length: 41 } || companion is not { Length: 1072 })
        {
            Kill();
            return;
        }
        Health = 32;
        ContactDamage = 8;
        CanGoOutOfMapBounds = true;
        // The event may be admitted while the entrance door still owns
        // the player. $3C:CA41 samples the camera on the first active
        // enemy pass, immediately before $CA96 takes control of X.
        initialized = -1;
        if (Engine.Player is not { CrossingBossDoor: true }) StartRoom();
    }

    private void StartRoom()
    {
        previousBounds = Engine.CameraConstraintsBox;
        initialized = Engine.FrameCounter;
        Control.Start(Engine.Camera.LeftTop, Origin - PixelOrigin, Read);
        PlaceWithoutCollision(Control.Origin);
        SetCurrentAnimationByName("Original", Control.Image);
        RexAttachment.Allocate(this);
        if (RexGate.Allocate(this) is { } wall)
            gate = Engine.Entities.GetReferenceTo(wall);
    }

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        // TryLockSceneInput needs a published owner. The first movement
        // and the partner handoff both follow this same setup visit.
        if (initialized >= 0) BeginProjection();
    }

    internal void Publish(int count) => Countdown = count;
    internal void ResumeControl() => ReleasePlayer();

    private void Constrain()
    {
        if (!ownsBounds)
        {
            var camera = Engine.Camera;
            // $3C:CB29 writes only the rightmost camera X. Preserve
            // the vertical interval and an authored left limit.
            if (previousBounds.Width < camera.Width || previousBounds.Left > 0xA60) return;
            arena = new Box(previousBounds.Left, previousBounds.Top,
                0xA60 + camera.Width - previousBounds.Left, previousBounds.Height);
            var controller = Engine.Entities.OfType<X3CameraBoundsController>().FirstOrDefault(c => c.Alive);
            if (controller != null && controller.TrySetSceneBounds(arena, out var saved))
            {
                cameraControl = Engine.Entities.GetReferenceTo(controller);
                previousBounds = saved;
            }
            else Engine.CameraConstraintsBox = arena;
            ownsBounds = true;
        }
        else if (cameraControl?.Target is { } native)
            native.TrySetSceneBounds(arena, out _);
        else Engine.CameraConstraintsBox = arena;
    }

    private void Restore(bool widen)
    {
        if (!ownsBounds) return;
        ownsBounds = false;
        var next = widen ? new Box(previousBounds.Left, previousBounds.Top,
            previousBounds.Width + 256, previousBounds.Height) : previousBounds;
        if (cameraControl?.Target is { } controller)
            controller.TrySetSceneBounds(next, out _);
        else if (Engine.CameraConstraintsBox == arena)
            Engine.CameraConstraintsBox = next;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (initialized < 0)
        {
            if (Engine.Player is not { Alive: true, Dying: false, CrossingBossDoor: false, InputLocked: false }) return;
            StartRoom();
            BeginProjection();
            return;
        }
        if (initialized == Engine.FrameCounter || Restricted) return;
        if (Control.Phase == RexPhase.Combat)
        {
            Constrain();
            X3EnemyContact.ResolvePlatform(this, new(0, -6, 28, 38), out _);
        }
        received = false;
        var camera = Engine.Camera;
        int x = Engine.Player?.Origin.X.Floor() ?? 0;
        bool scan = Control.BeginPass(camera.Left.Floor(), x, Countdown,
            Engine.X3ZeroUnavailable, false, Read);
        if (Control.SendPartner)
        {
            partner = RexPartner.Allocate(this, gate);
            if (partner is null) ReleasePlayer();
        }
        if (Control.Returning) ReleasePlayer();
        if (Control.Phase == RexPhase.Released)
        {
            Restore(widen: true);
            ReleasePlayer();
            Kill();
            return;
        }
        PlaceWithoutCollision(Control.Origin);
        Velocity = (Control.Velocity, 0);
        if (Control.MovementCommand != 0)
            PlayNativeSound((byte)Control.MovementCommand, "REX-2000 movement");
        if (Control.Shot != RexShotKind.None) RexShot.Allocate(this, Control.Shot);
        if (Control.RequestBurst) EmitX3DestructionBurst(-31, -31, 63, 0);
        CheckTouchingEntities = scan;
        HitResponse = scan ? HitResponse.ACCEPT : HitResponse.IGNORE;
        if (scan)
        {
            CheckFirstX3Weapon();
            if (Control.FinishPass(Countdown, received, Health <= 0, Read))
                X3EnemyContact.CheckPlayer(this, Hitbox);
            if (Control.Phase == RexPhase.Defeat)
            {
                BeginProjection();
                CheckTouchingEntities = false;
                HitResponse = HitResponse.IGNORE;
            }
        }
        Visible = Control.Submit && X3ProjectileSlots.InDrawWindow(Origin);
        if (Visible) SetCurrentAnimationByName("Original", Control.Image);
        Animating = false;
    }

    protected override void OnDeath()
    {
        Restore(widen: false);
        base.OnDeath();
    }

    protected override bool OnBreak() => false;

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        if (!CheckTouchingEntities) return false;
        var row = Control.Flash == 0 ? X3EnemyDamageData.Receiver02 : X3EnemyDamageData.Receiver01;
        if (attacker is INativeWeaponAttack { UsesOriginalWeaponDamage: true,
            WeaponGame: OriginalGame.X3, NativeWeaponIndex: var column } && column < row.Length)
        {
            if (row[column] == 0x80 && attacker is Weapon reflected)
            {
                reflected.ReflectionSoundGame = OriginalGame.X3;
                reflected.Reflect();
                return false;
            }
            if (row[column] == 0)
            {
                if (attacker is Weapon blocked) NotifyBlockedWeapon(blocked);
                return false;
            }
        }
        return Control.Flash == 0 && base.OnTakeDamage(attacker, ref damage);
    }

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage) =>
        X3EnemyDamage.TryReceiver02(attacker, damage, out var value) ? value : base.GetWeaponDamage(attacker, damage);

    protected override void OnTakeDamagePost(Sprite attacker, FixedSingle damage)
    {
        base.OnTakeDamagePost(attacker, damage);
        received = damage > 0;
        if (received && Health > 0) PlayNativeSound(0x21, "REX-2000 hit");
    }
}
