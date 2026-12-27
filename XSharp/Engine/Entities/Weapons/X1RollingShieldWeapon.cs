using XSharp.Engine.Content;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Engine.Parity;
using XSharp.Engine.Players;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Weapons;

[NativeSoundGame(OriginalGame.X1)]
public sealed class X1RollingShieldWeapon : Weapon, INativeWeaponAttack
{
    [Precache] internal new static void Precache() => Engine.PrecacheRollingShieldArt();

    private X1RollingShieldControl control = new();
    private long initializedFrame;
    public SnesObjectSlot NativeSlot { get; set; }
    public Player PlayerOwner { get => (Player)Shooter; set => Shooter = value; }
    public Direction InitialDirection { get; set; }
    public bool Charged { get; set; }
    public OriginalGame WeaponGame => OriginalGame.X1;
    public byte NativeWeaponIndex => Charged ? (byte)18 : (byte)9;
    public override WeaponAttackIdentity AttackIdentity => new(BaseEngine.RollingShieldWeaponId, Charged ? "charged" : "normal");
    public override bool InitializeInCurrentUpdate => true;
    protected override FixedSingle GetBaseDamage() => X1EnemyDamageData.Common[NativeWeaponIndex];

    protected override void OnCreate()
    {
        base.OnCreate();
        SpriteSheetName = BaseEngine.RollingShieldSheet;
        SetAnimationNames("Original");
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        initializedFrame = Engine.FrameCounter;
        DefaultDirection = Direction.LEFT;
        Direction = InitialDirection;
        Layer = PlayerOwner.Layer;
        KillOnOffscreen = CheckCollisionWithSolidSprites = false;
        CheckCollisionWithWorld = !Charged;
        ReflectionSoundGame = OriginalGame.X1;
        if (!Charged || NativeSlot.Address != 0) Origin = NativeSlot.ApplyFractions(Origin);
        control.BeginSlot(Charged, Direction == Direction.RIGHT);
        Sync();
    }

    protected override void OnPostSpawn() { base.OnPostSpawn(); Sync(); }

    protected override void OnThink()
    {
        base.OnThink();
        if (PlayerOwner is not { Alive: true } player || !Charged && player.Dying) { Kill(); return; }
        if (Engine.FrameCounter == initializedFrame) return;
        bool inView = true;
        if (Charged)
        {
            control.Visit(false, false);
            if (control.Active && (player.X1LogicCounter & 15) == 0)
                Engine.PlayNativeSound(OriginalGame.X1, X1RollingShieldData.PulseSound, "Rolling Shield", "Player");
            if (player.CaptureBlocksWeaponInput || player.MountedVehicle != null || player.NoClip || player.Dying || player.Health <= 0)
                control.RequestEnd();
            // $83:9CF5 checks the old center. $83:9DC5 copies only integer
            // coordinates afterward, even when the blinking slot was skipped.
            inView = Engine.X1WeaponView.Contains(Origin);
            Origin = NativeSlot.Address != 0 ? NativeSlot.ApplyFractions(player.Origin) : player.Origin;
        }
        else
        {
            // $83:941C calls the centered small-effect helper before release.
            // Offscreen retirement enters at $83:9420 and omits that call.
            if (control.ImpactPending) Engine.SpawnX1ImpactExplosion(Origin.RoundToFloor());
            var collider = WorldCollider;
            bool wall = control.Velocity.X < 0 ? collider.BlockedLeft : collider.BlockedRight;
            if (control.Visit(wall, collider.Landed))
            {
                Velocity = control.Velocity;
                Direction = Velocity.X < 0 ? Direction.LEFT : Direction.RIGHT;
                Origin += Move(collider, Velocity, true, true);
            }
            if (!Engine.X1WeaponView.Contains(Origin)) control.End();
        }
        if (control.Finished) { Kill(); return; }
        Sync(inView);
    }

    private void Sync(bool inView = true)
    {
        Damage = control.CanHit ? BaseDamage : 0;
        Visible = control.DrawRequested && inView && (!Charged || !control.Active || (PlayerOwner.X1LogicCounter & 1) == 0);
        SetCurrentAnimationByName("Original", control.Image);
        string name = BaseEngine.RollingShieldPalettes[control.DrawPalette];
        if (PaletteName != name)
            PaletteName = Engine.GetPaletteByName(name) != null ? name : BaseEngine.RollingShieldSheet;
        Animating = false;
    }

    protected override void RenderAnimation(IRenderTarget target, Animation animation)
    {
        var pieces = SpriteSheet.GetFrameSequence(X1RollingShieldPresentation.Pieces);
        if (pieces == null)
        {
            base.RenderAnimation(target, animation);
            return;
        }
        var origin = animation.DrawOrigin;
        var point = Engine.WorldVectorToScreen(origin, false);
        int width = Engine.Camera.Width.Floor(), height = Engine.Camera.Height.Floor();
        bool previousFlip = animation.Flipped;
        try
        {
            foreach (var part in X1RollingShieldPresentation.Frame(control.Image, Direction == Direction.RIGHT))
            {
                if (!Engine.Editing && !X1SpritePieces.Submitted((int)point.X + part.X, (int)point.Y + part.Y, width, height))
                    continue;
                animation.Flipped = part.Flip;
                animation.Render(target, pieces[part.Crop], origin + (part.CenterX, part.CenterY),
                    part.Mirror ? Direction.RIGHT : Direction.LEFT);
            }
        }
        finally { animation.Flipped = previousFlip; }
    }

    protected override Box GetHitbox()
    {
        int radius = Charged ? 24 : 17;
        return new(Vector.NULL_VECTOR, (-radius, -radius), (radius, radius));
    }

    protected override Box GetCollisionBox() => new(Vector.NULL_VECTOR, (-4, -13), (4, 13));
    protected override void DoPhysics() { }

    protected override void OnHit(Enemy enemy, FixedSingle damage)
    {
        base.OnHit(enemy, damage);
        if (Charged && !enemy.Invincible && damage >= enemy.Health) return;
        control.RequestEnd();
        Damage = 0;
    }

    public override void Reflect()
    {
        control.RequestEnd();
        Damage = 0;
        PlayReflectionSound();
    }
}
