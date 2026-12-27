using XSharp.Engine.Content;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Weapons;

[NativeSoundGame(OriginalGame.X3)]
public sealed class X3CrossShotWeapon : X3BusterWeapon
{
    [Precache]
    internal new static void Precache()
    {
        var sheet = Engine.CreateSpriteSheet("X3 Native Cross Buster", true, true);
        sheet.CurrentTexture = Engine.CreateImageTextureFromAsset("Sprites.X.X3CrossBuster.png");
        for (int image = 0; image < 8; image++)
            sheet.AddFrame(new Box(image * 64 + 31, 31, image * 64, 0, 64, 64), Box.EMPTY_BOX);
        sheet.ReleaseCurrentTexture();
    }
    internal static int? NativePresentationImage(X3CrossShotState state)
    {
        if (state.Routine == 10 || state == default)
            return -1;
        if (state.Routine is not (2 or 6))
            return null;
        if (state.Variant == 0 && state.Sheet == 84 && state.AnimationFrame is >= 6 and <= 9)
            return state.AnimationFrame - 6;
        if (state.Variant is >= 1 and <= 4 && state.Sheet == 58 && (state.AnimationFrame & 127) < 2)
            return (state.Variant <= 2 ? 4 : 6) + (state.AnimationFrame & 127);
        return null;
    }
    protected override void RenderAnimation(IRenderTarget target, Animation animation)
    {
        if (NativePresentationImage(OriginalState) is { } image)
        {
            if (image >= 0)
                animation.Render(target, Engine.GetSpriteSheetByName("X3 Native Cross Buster").GetFrame(image));
            return;
        }
        base.RenderAnimation(target, animation);
    }
    private X3CrossShotControl control = new();
    public Player PlayerOwner
    {
        get => (Player) Shooter; set => Shooter = value;
    }
    public byte Variant
    {
        get; set;
    }
    public bool FacingRight
    {
        get; set;
    }
    public override BusterProfile Profile => BusterProfile.X3;
    protected override PlayerWeaponKind Kind => PlayerWeaponKind.Charged;
    public override byte NativeWeaponIndex => Variant == 0 ? (byte) 31 : (byte) 32;
    public override string ImpactPart => Variant == 0 ? "" : "second";
    public override WeaponAttackIdentity AttackIdentity=>new("buster","cross");
    public X3CrossShotState OriginalState => control.OriginalState;
    protected override FixedSingle GetBaseDamage()
    {
        return X3BusterDamageData.Common(NativeWeaponIndex);
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpriteSheetName = "X Weapons";
    }
    protected override void OnSpawn()
    {
        base.OnSpawn();
        Direction = FacingRight ? Direction.RIGHT : Direction.LEFT;
        ReflectionSoundGame = OriginalGame.X3;
        DefaultDirection = Direction.RIGHT;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        KillOnOffscreen = false;
        control.Initialize(Variant, FacingRight, Origin);
        PublishHitbox(Variant == 0 ? (ushort)0xBB98 : (ushort)0xBB9C);
        Sync();
    }
    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        Sync();
    }
    protected override void OnThink()
    {
        base.OnThink();
        if (FrameCounter != 0)
        {
            control.Step(Engine.Camera.Left.Floor(), Engine.Camera.Top.Floor(), unchecked((byte) Engine.FrameCounter));
            if (control.TrailRequested && control.OriginalState.Routine == 2)
            {
                Engine.EmitX3BusterTrail(this, unchecked((byte) (OriginalState.Timer - 1)), true, control.Origin);
            }
        }
        Sync();
        if (!control.Alive)
            Kill();
    }
    private void Sync()
    {
        Origin = control.Origin;
        Velocity = control.Velocity;
        SlotContactInhibitor = OriginalState.DamageFlags;
        Damage = control.CanDamage ? BaseDamage : 0;
        string name = Variant == 0 ? "X3/CrossCore" : "X3/CrossRay";
        if (CurrentAnimation?.Name != name)
            SetCurrentAnimationByName(name, 0);
        Animating = false;
    }
    protected override Box GetHitbox()
    {
        return control.Hitbox;
    }

    public override bool CanHit(Enemies.Enemy enemy)
    {
        return Damage > 0 && X3BusterControl.Intersects(Hitbox, enemy.Hitbox);
    }

    protected override void DoPhysics()
    {
    }
    public override void Reflect()
    {
        control.Reflect();
        SlotContactInhibitor = OriginalState.DamageFlags;
        Damage = 0;
        PlayReflectionSound();
    }
    protected override void OnHit(Enemies.Enemy enemy, FixedSingle damage)
    {
        if (!control.CanDamage)
            return;
        base.OnHit(enemy, damage);
        control.Hit(enemy.Health <= damage, X3BusterControl.ContactPoint(enemy.Hitbox, Hitbox, Origin));
        SlotContactInhibitor = OriginalState.DamageFlags;
        if (!control.CanDamage)
            Damage = 0;
    }
    protected override void OnDeath()
    {
        Engine.RefreshChargedBusterOwnership(PlayerOwner, this);
        base.OnDeath();
    }
}
