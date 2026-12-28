using XSharp.Engine.Content;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Engine.Sound;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Weapons;

[NativeSoundGame(OriginalGame.X3)]
public sealed class X3GravityWellWeapon : X3SpecialWeapon, INativeWeaponAttack, IGravityWellField, IPlayerFiringPoseSource
{
    [Precache] internal new static void Precache() => Engine.PrecacheGravityWellArt();

    private X3GravityWellControl control = new();
    private long initializedFrame;
    private int castTicks;
    public Player PlayerOwner { get => (Player)Shooter; set => Shooter = value; }
    public bool Charged { get; set; }
    public Direction InitialDirection { get; set; }
    public OriginalGame WeaponGame => OriginalGame.X3;
    public byte NativeWeaponIndex => Charged ? (byte)0x15 : (byte)0x0C;
    public override WeaponAttackIdentity AttackIdentity => new(BaseEngine.GravityWellWeaponId, Charged ? "charged" : "normal");
    public override bool InitializeInCurrentUpdate => true;
    public bool FieldActive => control.Routine == 2 && control.Phase == 4 && (Charged || control.Visible);
    internal byte Phase => control.Phase;
    internal int Timer => control.Timer;

    public bool HoldsFiringPose(Player player) => Charged && control.Routine == 2 && Phase == 0 &&
        CanUseArm(player, BaseEngine.GravityWellWeaponId);

    protected override void OnCreate()
    {
        base.OnCreate();
        SpriteSheetName = BaseEngine.GravityWellSheet;
        SetAnimationNames("Original");
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        initializedFrame = Engine.FrameCounter;
        DefaultDirection = Direction.LEFT;
        Direction = InitialDirection;
        Layer = PlayerOwner.Layer;
        KillOnOffscreen = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = AutoAdjustOnTheFloor = false;
        // $04:A255, selectors $23 (ground) and $24 (air), up to the first bit-6 marker.
        castTicks = Charged && PlayerOwner.Landed ? 36 : 25;
        if (!Charged)
            (Origin, Direction) = PlayerOwner.X3WeaponLaunch(Origin, Direction);
        control.Begin(Origin, Direction == Direction.RIGHT, Charged, Sample(PlayerOwner));
        Sync();
    }

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        // Restore the controller position after the creation parameters are reapplied.
        Sync();
    }

    private X3GravityWellControl.Input Sample(Player player)
    {
        var camera = Engine.Camera;
        bool pending = false;
        if (Charged && Phase == 4 && Timer == 1)
            foreach (var entity in Engine.Entities)
                if (entity is Enemy enemy && enemy.HoldsGravityWell(this) ||
                    entity is X3GravityWellPlatform platform && platform.HoldsGravityWell(this))
                {
                    pending = true;
                    break;
                }
        return new(player.Origin, unchecked((int)Engine.FrameCounter), camera.Left.Floor(), camera.Top.Floor(),
            camera.Width.Floor(), camera.Height.Floor(), Phase == 8 && X2BusterControl.Intersects(Hitbox, player.Hitbox),
            HoldsFiringPose(player), castTicks == 0, Engine.PlayerArmorEquipment.Arms?.Game == OriginalGame.X3, pending);
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (PlayerOwner is not { Alive: true, Dying: false } player) { Kill(); return; }
        if (initializedFrame == Engine.FrameCounter) return;
        if (Charged && Phase == 0 && castTicks > 0) castTicks--;
        control.Step(Sample(player));
        if (!control.Alive) { Kill(); return; }
        Sync();
        if (control.Sound is byte cue)
            Engine.PlayNativeSound(OriginalGame.X3, cue, "Gravity Well", GetType().FullName);
        if (control.ParticleRequested) Engine.EmitGravityParticle(control.ParticleHalf, Layer);
        if (control.CaptureDelay == 0) return;
        foreach (var entity in Engine.Entities)
            if (entity is Enemy enemy)
                enemy.BindGravityWell(this, Charged, control.CaptureDelay);
            else if (entity is X3GravityWellPlatform platform)
                platform.BindGravityWell(this);
    }

    private void Sync()
    {
        // $01:A4D6 swaps the pointer on expansion. $01:A540 restores it
        // when the vortex finishes closing. The charged actor owns neither field.
        if (!Charged)
            PublishWeaponRecord(Phase is 4 or 6 ? (ushort)0xB9E5 : (ushort)0xB9E0,
                Phase is 4 or 6 ? (byte)Timer : null);
        Origin = control.Origin;
        Velocity = control.Velocity;
        Visible = control.Visible;
        SetCurrentAnimationByName("Original", control.Image);
        Animating = false;
    }

    // The generic contact pass must never interpret a reaction code as HP loss.
    protected override FixedSingle GetBaseDamage() => 0;
    protected override Box GetHitbox() => new((0, 0), (-8, -8), (8, 8));
    protected override Box GetCollisionBox() => GetHitbox();
    protected override void DoPhysics() { }
}
