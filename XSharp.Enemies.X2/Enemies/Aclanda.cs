using XSharp.Enemies.X2;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Engine.Parity;
using XSharp.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Enemies;

public readonly record struct AclandaOriginalState(byte Part, byte Routine, byte Attack, byte Substate, byte Timer,
    bool HeadLost, byte AnimationRemaining, byte AnimationFlags, byte AnimationFrame, ushort AnimationScript);

/// <summary>X2 event 5B, with separately damageable body and head sharing the translated attack protocol.</summary>
public sealed class Aclanda : Enemy, IX2PlacedEnemy
{
    // Body initialization $29:AEAB selects row3, Crystal Hunter response80.
    public override bool ReflectCrystalHunter => true;
    private static readonly Color[] PaletteColors =
    [
        Color.Transparent, new(248,184,0,255), new(216,112,0,255), new(168,64,0,255),
        new(72,144,224,255), new(56,104,168,255), new(48,64,112,255), new(176,176,160,255),
        new(128,128,112,255), new(96,80,80,255), new(248,160,248,255), new(176,88,176,255),
        new(0,248,88,255), new(0,144,32,255), new(248,248,248,255), new(56,40,40,255)
    ];

    [Precache]
    internal static void Precache()
    {
        Engine.PrecacheEntityAssets<Items.SmallHealthRecover>();
        Engine.PrecacheEntityAssets<Items.BigHealthRecover>();
        var palette = Engine.PrecachePalette("aclandaPalette", PaletteColors);
        var sheet = Engine.CreateSpriteSheet("Aclanda", true, true);
        sheet.CurrentTexture = Engine.CreateImageTextureFromEmbeddedResource(typeof(Aclanda).Assembly, "Sprites.Enemies.X2.aclanda-native.png");
        sheet.CurrentPalette = palette;
        var sequence = sheet.AddFrameSquence("Original");
        foreach (var frame in AclandaSpriteFrames.Frames)
            sequence.AddFrame(frame.OriginX, frame.OriginY, frame.Left, frame.Top, frame.Width, frame.Height);
        sheet.ReleaseCurrentTexture();
    }

    private AclandaBody body = new();
    private AclandaHead head = new();
    private EntityReference<Aclanda> bodyOwner;
    private SnesObjectSlot nativeSlot;
    private bool checkingWeapons, pendingDeath;
    public bool FacesRight
    {
        get; set;
    }
    public byte OriginalDropKind
    {
        get; private set;
    }
    public bool IsHead
    {
        get; private set;
    }
    public ushort NativeSlotAddress => nativeSlot.Address;
    public override int ControllerPriority => nativeSlot.Address == 0 ? 0 : (nativeSlot.Address - 0xD18) / 64;
    public ushort PlacementX
    {
        get; private set;
    }
    public ushort PlacementY
    {
        get; private set;
    }
    public Aclanda BodyOwner
    {
        get => bodyOwner; set => bodyOwner = Engine.Entities.GetReferenceTo(value);
    }
    Sprite IX2PlacedEnemy.Actor => this;
    bool IX2PlacedEnemy.UsesNativeStreaming => !IsHead;
    void IX2PlacedEnemy.AssignNativeSlot(SnesObjectSlot slot)
    {
        nativeSlot = slot;
        // Camera admission and the head copy at $29:AEE8/$AEED write
        // integer words only. A pending birth already exposes these bytes.
        if (slot.Address != 0) Origin = slot.ApplyFractions(Origin);
    }

    public AclandaOriginalState OriginalState => IsHead
        ? new(2, pendingDeath ? (byte) 4 : (byte) 2, head.Attack, head.Substate, 0, false,
            head.Animation.Remaining, head.Animation.Flags, head.Animation.Frame, head.Animation.ScriptAddress)
        : new(0, pendingDeath ? (byte) 4 : (byte) 2, (byte) body.Attack, body.Substate, body.Timer, body.HeadLost,
            body.Animation.Remaining, body.Animation.Flags, body.Animation.Frame, body.Animation.ScriptAddress);

    protected override bool HasProximityPlacement => base.HasProximityPlacement || !IsHead;

    public override bool IsInSpawnArea(VectorKind kind)
    {
        return false;
    }

    public override void Place(bool respawnable = false, Direction spawnOnlyOnDirection = Direction.BOTH)
    {
        PlacementX = (ushort) Origin.X.Floor();
        PlacementY = (ushort) Origin.Y.Floor();
        // Native destruction uses DB5C without clearing the event; offscreen uses DB4B.
        base.Place(respawnable, spawnOnlyOnDirection);
        SpawnOnNear = X2ActorDispatcher.SharesCameraScan(Engine);
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        SpriteSheetName = "Aclanda";
        PaletteName = "aclandaPalette";
        SetAnimationNames("Original");
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Origin = nativeSlot.ApplyFractions(Origin);
        DefaultDirection = Direction.LEFT;
        // The native body copies its facing flags to the new head at $29:AEDF.
        if (IsHead)
            Direction = BodyOwner?.Direction ?? DefaultDirection;
        else
            Direction = FacesRight ? Direction.RIGHT : Direction.LEFT;
        Health = IsHead ? 24 : 48;
        ContactDamage = IsHead ? 2 : 4;
        CheckCollisionWithWorld = false;
        CheckCollisionWithSolidSprites = false;
        KillOnOffscreen = false;
        pendingDeath = false;
        checkingWeapons = false;
        OriginalDropKind = 0;
        if (IsHead)
            head.Reset();
        else
        {
            body.Reset();
            var dispatcher = Engine.Entities.OfType<X2ActorDispatcher>().Single();
            if (dispatcher.HasFreeEnemySlot)
            {
                Aclanda child = Engine.Entities.Create<Aclanda>(new
                {
                    Origin = new Vector(Origin.X.Floor(), Origin.Y.Floor()),
                    BodyOwner = this
                });
                child.IsHead = true;
                if (dispatcher.AllocateEnemySlot(child))
                    child.Spawn();
            }
        }
        SyncVisual();
    }

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        // Entity placement restores its startup origin after OnSpawn. Apply the
        // allocator's retained fractional bytes after that restoration as well.
        Origin = nativeSlot.ApplyFractions(Origin);
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (pendingDeath)
        {
            if (IsHead && BodyOwner is { } owner)
                owner.body.LoseHead();
            var dispatcher = Engine.Entities.OfType<X2ActorDispatcher>().Single();
            dispatcher.QueueAclandaFragments(Origin, Direction, IsHead);
            // Only the body has an explosion and a class-four item attempt.
            if (!IsHead)
            {
                dispatcher.SpawnExplosion(Origin);
                OriginalDropKind = X2RowFourDrop.Spawn(Engine, Origin);
            }
            Kill();
            return;
        }
        var player = Engine.Player;
        if (IsHead)
        {
            var owner = BodyOwner;
            if (owner == null || !owner.Alive || owner.MarkedToRemove)
            {
                Kill();
                return;
            }
            bool ballistic = head.Substate == 6;
            var shot = head.Step(owner.body, Origin.X.Floor(), Origin.Y.Floor(), player?.Origin.X.Floor() ?? 0,
                player?.Origin.Y.Floor() ?? 0, Direction == Direction.RIGHT);
            if (shot is { } request)
            {
                bool allocated = Engine.Entities.OfType<X2ActorDispatcher>().Single().SpawnAclandaProjectile(this, AclandaProjectileKind.BallisticHead,
                    Origin + new Vector(request.OffsetX, request.OffsetY), request.Velocity);
                if (allocated && ballistic)
                    PlayNativeSound(0x13, "Aclanda ballistic head shot"); // $29B303; short shot is silent.
            }
            if (owner.Health <= 0)
                pendingDeath = true;
        }
        else
        {
            var shot = body.Step(Origin.X.Floor(), player?.Origin.X.Floor() ?? 0, Direction == Direction.RIGHT, Engine.RNG.NextValue);
            if (shot is { } request)
                Engine.Entities.OfType<X2ActorDispatcher>().Single().SpawnAclandaProjectile(this, request.Kind,
                    Origin + new Vector(request.OffsetX, request.OffsetY), Vector.NULL_VECTOR);
            if (X2ActorCulling.IsOutsideCamera(Origin.X.Floor(), Origin.Y.Floor(),
                Engine.Camera.Left.Floor(), Engine.Camera.Top.Floor()))
            {
                RetireForProximity();
                return;
            }
        }
        SyncVisual();
        checkingWeapons = true;
        try
        {
            foreach (var weapon in Engine.Entities.OfType<Weapon>())
                if (weapon.Alive && !weapon.MarkedToRemove && weapon.Shooter == player && weapon.Damage > 0 &&
                    weapon.CanHit(this))
                {
                    weapon.Hit(this);
                    break;
                }
        }
        finally { checkingWeapons = false; }
    }

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        return (attacker is not Weapon || checkingWeapons) && base.OnTakeDamage(attacker, ref damage);
    }

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage)
    {
        // $29:AEAB and $29:B174 select different rows on the two actors.
        var row = IsHead ? X2CommonDamage.ClassTwo : X2CommonDamage.ClassThree;
        return X2CommonDamage.Resolve(row, attacker, damage) ?? attacker switch
        {
            BusterLemon lemon => lemon.DashLemon ? 5 : 3,
            BusterSemiCharged => 5,
            BusterCharged => 8,
            _ => base.GetWeaponDamage(attacker, damage)
        };
    }

    protected override bool OnBreak()
    {
        pendingDeath = true;
        return false;
    }
    protected override void OnDeath()
    {
        Engine.Entities.OfType<X2ActorDispatcher>().Single().ReleaseEnemySlot(this);
        base.OnDeath();
    }

    private void SyncVisual()
    {
        SetCurrentAnimationByName("Original", IsHead ? head.Animation.Frame : body.Animation.Frame);
        Animating = false;
    }

    protected override void DoPhysics()
    {
    }
    protected override Box GetHitbox()
    {
        return IsHead ? ((15, -27), (-3, -16), (3, 16)) : ((-1, -5), (-20, -13), (20, 13));
    }
}
