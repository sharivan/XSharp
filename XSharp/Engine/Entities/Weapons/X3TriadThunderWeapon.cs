using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Engine.Levels;
using XSharp.Engine.Players;
using XSharp.Engine.Sound;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Weapons;

[NativeSoundGame(OriginalGame.X3)]
public sealed class X3TriadThunderWeapon : X3SpecialWeapon, INativeWeaponAttack, ICameraShakeSource
{
    [Precache] internal new static void Precache() => Engine.PrecacheTriadThunderArt();

    private X3TriadNode node;
    private X3TriadArc arc;
    private X3TriadField field;
    private X3TriadGround ground;
    private SteppedShakeControl shake;
    private EntityReference<X3TriadThunderWeapon> leader;
    private EntityReference<X3TriadThunderWeapon> firstSatellite, secondSatellite;
    private long initializedFrame;
    private int castTicks;
    private bool started;
    [XSharp.Serialization.NamedSnapshotOnly]
    private bool interrupted;
    public Player PlayerOwner { get => (Player)Shooter; set => Shooter = value; }
    public X3TriadThunderWeapon Leader { get => leader; set => leader = Engine.Entities.GetReferenceTo(value); }
    public byte Actor { get; set; }
    public int PartIndex { get; set; }
    public bool FlippedShot { get; set; }
    public bool Charged => Actor is 0x12 or 0x0F;
    internal X3TriadCastPose? CastPose => Actor == 0x12 && this.field?.Routine == 2 && !MarkedToRemove
        ? started ? X3TriadCastPose.At(castTicks) : new X3TriadCastPose(27, 0)
        : null;
    public bool Casting => CastPose.HasValue;
    internal bool WaitingForFloor => !started && Casting;
    public bool CameraShakeActive => shake?.Active == true;
    public Vector CameraShakeOffset => shake?.Offset is > 0 ? new(0, 3) : Vector.NULL_VECTOR;
    public OriginalGame WeaponGame => OriginalGame.X3;
    public byte NativeWeaponIndex => Actor;
    public override string ImpactPart => Actor switch { 0x0F => "ground", 0x1B => "arc", _ => "" };
    public override WeaponAttackIdentity AttackIdentity => new(BaseEngine.TriadThunderWeaponId, Charged ? "charged" : "normal");
    public override bool InitializeInCurrentUpdate => true;

    protected override void OnCreate()
    {
        base.OnCreate();
        SpriteSheetName = BaseEngine.TriadThunderSheet;
        SetAnimationNames("Original");
    }

    internal void AttachSatellite(X3TriadThunderWeapon child)
    {
        if (child.PartIndex == 1) firstSatellite = Engine.Entities.GetReferenceTo(child);
        else secondSatellite = Engine.Entities.GetReferenceTo(child);
    }

    // $01:9C8B tests bit 7 of all three nodes. Spent nodes retain it
    // during their randomized delay, even after disabling damage.
    private static bool Linked(X3TriadThunderWeapon part) =>
        part is { Actor: 9, Alive: true, MarkedToRemove: false } && part.node is { Routine: 2, SlotFlags: >= 0x80 };

    private X3TriadNode.Input Sample()
    {
        var camera = Engine.Camera;
        var player = PlayerOwner;
        var anchor = Actor == 9 ? this : Leader;
        var root = anchor?.PartIndex == 0 ? anchor : anchor?.Leader;
        bool linked = Linked(root) && Linked(root.firstSatellite) && Linked(root.secondSatellite);
        return new(player.Origin, player.PressingShot, linked,
            root?.node?.Restarted == true, !player.TakingDamage && Engine.SelectedSpecialWeapon?.Id == BaseEngine.TriadThunderWeaponId,
            false, camera.Left.Floor(), camera.Top.Floor(), camera.Width.Floor(), camera.Height.Floor());
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        initializedFrame = Engine.FrameCounter;
        interrupted = false;
        Layer = PlayerOwner.Layer;
        KillOnOffscreen = CheckCollisionWithSolidSprites = AutoAdjustOnTheFloor = false;
        CheckCollisionWithWorld = Actor == 0x0F;
        DefaultDirection = Direction = Direction.LEFT;
        Damage = 0;
        Visible = false;
        switch (Actor)
        {
            case 9:
                node = new();
                node.Begin(PartIndex, Sample(), NativeSlot);
                Play(node.Sound);
                break;
            case 0x1B:
                arc = new();
                arc.Begin(PartIndex & 3, PartIndex >= 16, FlippedShot, Sample(), NativeSlot, RetainedHitbox);
                Play(arc.Sound);
                break;
            case 0x12:
                field = new();
                shake = new();
                started = PlayerOwner.Landed;
                field.Begin();
                Play(field.Sound);
                break;
            case 0x0F:
                ground = new();
                ground.Begin(PartIndex == 2);
                break;
        }
        Sync();
    }

    protected override void OnPostSpawn() { base.OnPostSpawn(); Sync(); }

    private void Play(byte? sound)
    {
        if (sound is byte cue) Engine.PlayNativeSound(OriginalGame.X3, cue, "Triad Thunder", GetType().FullName);
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (initializedFrame == Engine.FrameCounter) return;
        if (PlayerOwner is not { Alive: true, Dying: false } player) { Kill(); return; }
        var camera = Engine.Camera;
        bool response = interrupted;
        interrupted = false;
        switch (Actor)
        {
            case 9:
                node.Step(Sample(), Engine.RNG, Engine.DebitTriadRepeat, response);
                if (node.Routine == 0) { Kill(); return; }
                if (node.ArcRequested is int index)
                    Engine.SpawnTriadPart(player, 0x1B, index, this, node.Flipped);
                break;
            case 0x1B:
                arc.Step(Sample(), response);
                if (arc.ScatterRequested) Engine.ScatterTriadArc(arc, Layer);
                if (arc.Routine == 0) { Kill(); return; }
                break;
            case 0x12:
                // $04:A2DA checks wind before testing the floor in the air phase.
                bool interrupted = !started && player.InUpdraft;
                if (started) castTicks++;
                else started = player.Landed;
                var pose = CastPose;
                bool valid = !interrupted && pose.HasValue && CanUseArm(player, BaseEngine.TriadThunderWeaponId);
                if (response) field.Interrupt();
                field.Step(valid, pose?.Flags == 0x20, camera.Center);
                Play(field.Sound);
                if (field.Routine == 0) { Kill(); return; }
                if (field.ShakeRequested) shake.Begin(6, 1, 1);
                shake.Advance();
                break;
            case 0x0F:
                if (response)
                {
                    // $01:B40C handles modes 4, 6 and 8 alike. It queues
                    // retirement without closing a lethal shot's gate.
                    ground.End();
                    Visible = false;
                    return;
                }
                var parent = Leader;
                bool release = parent?.CastPose?.Flags == 0x40;
                // $01:B2E0 resolves the 4x4 probe immediately. Sweep down from
                // X to the requested Y+16 so Move starts outside solid terrain.
                if (ground.Phase == 2 && release) Origin = player.PixelOrigin;
                ground.Step(new(player.Origin, parent?.Casting == true, release,
                    camera.Left.Floor(), camera.Top.Floor(), camera.Width.Floor(), camera.Height.Floor()), Resolve, Material);
                if (ground.Routine == 0) { Kill(); return; }
                break;
        }
        Sync();
    }

    private void Sync()
    {
        if (field != null)
        {
            PublishWeaponRecord(0xBA72, null);
            Origin = field.Released && field.CanDamage ? field.Origin : PlayerOwner.PixelOrigin;
            Damage = field.CanDamage ? BaseDamage : 0;
            Visible = false;
            return;
        }
        if (ground != null) PublishWeaponRecord(0xBA76, null);
        else if (node != null) PublishWeaponRecord(0xB93C, node.SlotFlags);
        else if (arc != null) PublishWeaponRecord(arc.HitboxAddress, 0);
        if (ground is { Phase: < 4 })
        {
            Origin = ground.Phase == 2 ? ground.Origin : PlayerOwner.PixelOrigin;
            Damage = 0;
            Visible = false;
            return;
        }
        Origin = node?.Origin ?? arc?.Origin ?? ground.Origin;
        Velocity = node?.Velocity ?? arc?.Velocity ?? ground.Velocity;
        Visible = node?.Visible ?? arc?.Visible ?? ground.Visible;
        Damage = (node?.CanDamage ?? arc?.CanDamage ?? ground.CanDamage) ? BaseDamage : 0;
        SetCurrentAnimationByName("Original", node?.Image ?? arc?.Image ?? ground.Image);
        Animating = false;
        CurrentAnimation.Mirrored = arc?.Mirror == true;
        CurrentAnimation.Flipped = arc?.Flip == true;
    }

    private X3TriadGround.Terrain Resolve(Vector requested, Box box)
    {
        var collider = WorldCollider;
        Origin += Move(collider, requested - Origin, true, false);
        return new(Origin, (byte)((collider.BlockedLeft ? 1 : 0) | (collider.BlockedRight ? 2 : 0) |
            (collider.Landed ? 4 : 0) | (collider.BlockedUp ? 8 : 0)));
    }

    private static byte Material(Vector position)
    {
        var layout = Engine.World.ForegroundLayout;
        var p = position + Consts.WORLD_OFFSET;
        return p.X < 0 || p.Y < 0 || p.X >= layout.Width || p.Y >= layout.Height ? (byte)0 :
            (byte)((int)(layout.GetMapFrom(p)?.CollisionData ?? CollisionData.NONE) & 127);
    }

    protected override FixedSingle GetBaseDamage() => X3BusterDamageData.Common(NativeWeaponIndex);
    protected override Box GetHitbox() => arc?.Hitbox ?? field?.Hitbox ?? ground?.Hitbox ?? new Box((0, 0), (-13, -15), (13, 15));
    protected override Box GetCollisionBox() => Actor == 0x0F ? new((0, 0), (-2, -2), (2, 2)) : GetHitbox();
    // $04:CC5C rejects a missing descriptor before any overlap.
    // A point inside a receiver is not a valid hitbox.
    public override bool CanHit(Enemy enemy) => Damage > 0 && arc?.HitboxAddress != 0 &&
        (Actor != 0x12 || !enemy.IgnoresTriadThunderField) && X2BusterControl.Intersects(Hitbox, enemy.Hitbox);
    protected override void OnStartTouch(Entity entity) { if (entity is Enemy enemy && CanHit(enemy)) Hit(enemy); }
    protected override void OnTouching(Entity entity) { if (entity is Enemy enemy && CanHit(enemy)) Hit(enemy); }
    protected override void OnHit(Enemy enemy, FixedSingle damage)
    {
        base.OnHit(enemy, damage);
        // $04:CF4E closes a surviving receiver's shot immediately.
        // $04:CF60 leaves the next receiver eligible in the same sweep.
        if (damage > 0 && !enemy.Invincible && damage >= enemy.Health)
        {
            if (ground != null) interrupted = true;
            return;
        }
        interrupted = true;
        Damage = 0;
    }

    public override void Reflect()
    {
        interrupted = true;
        // The $12 column bypasses $04:CFFE for the rest of this scan.
        if (field == null) Damage = 0;
    }

    protected override void DoPhysics() { }
}
