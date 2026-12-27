using System.Linq;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Graphics;
using XSharp.Engine.Parity;
using XSharp.Engine.Players;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Gameplay.X2;

namespace XSharp.Engine.Entities.Weapons;

[NativeSoundGame(OriginalGame.X1)]
public sealed class X1BoomerangCutterWeapon : Weapon, INativeWeaponAttack
{
    [Precache] internal new static void Precache() => Engine.PrecacheBoomerangCutterArt();

    private X1BoomerangCutterControl control = new();
    private EntityReference<Item> cargo;
    private long initializedFrame;
    public SnesObjectSlot NativeSlot { get; set; }
    public Player PlayerOwner { get => (Player)Shooter; set => Shooter = value; }
    public Direction InitialDirection { get; set; }
    public int HeadingOffset { get; set; }
    public bool Charged { get; set; }
    public OriginalGame WeaponGame => OriginalGame.X1;
    public byte NativeWeaponIndex => Charged ? (byte)22 : (byte)13;
    public override WeaponAttackIdentity AttackIdentity => new(BaseEngine.BoomerangCutterWeaponId, Charged ? "charged" : "normal");
    public override bool InitializeInCurrentUpdate => true;
    internal Vector TrailPosition => control.TrailPosition;
    internal byte TrailImage => control.TrailImage;
    protected override FixedSingle GetBaseDamage() => X1EnemyDamageData.Common[NativeWeaponIndex];

    protected override void OnCreate()
    {
        base.OnCreate();
        SpriteSheetName = BaseEngine.BoomerangCutterSheet;
        SetAnimationNames("Original");
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        initializedFrame = Engine.FrameCounter;
        DefaultDirection = Direction.LEFT;
        Direction = InitialDirection;
        Layer = PlayerOwner.Layer;
        KillOnOffscreen = CheckCollisionWithSolidSprites = CheckCollisionWithWorld = false;
        ReflectionSoundGame = OriginalGame.X1;
        control.Begin(Origin, Direction == Direction.RIGHT, Charged, HeadingOffset, NativeSlot);
        Sync();
    }

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        Sync();
        if (Charged) Engine.SpawnCutterTrail(this);
    }

    protected override void OnThink()
    {
        base.OnThink();
        // Actions 4 (reflection) and 8 (surviving target) retire before
        // the next motion, catch or item scan. Keep the slot until then.
        if (Damage <= 0 || PlayerOwner is not { Alive: true, Dying: false } player) { Kill(); return; }
        if (initializedFrame == Engine.FrameCounter) return;
        // $82:8456 returns immediately after arming the turn. Only dispatch
        // through $82:8479 reaches the post-movement player check at $84B0.
        bool returning = control.Returning;
        control.Step(player.Origin);
        Sync();
        if (!Charged)
        {
            if (returning && player.Health > 0 && cargo is null && X2BusterControl.Intersects(Hitbox, player.Hitbox))
            {
                const string id = BaseEngine.BoomerangCutterWeaponId;
                if (!control.HitTarget)
                    Engine.TrySetWeaponEnergy(id, System.Math.Min(28 * 256, Engine.GetWeaponEnergy(id) + X1BoomerangCutterData.BaseCost));
                Kill();
                return;
            }
            CarryItem();
        }
        var camera = Engine.Camera;
        int x = Origin.X.Floor() - camera.Left.Floor(), y = Origin.Y.Floor() - camera.Top.Floor();
        if (x < -64 || x >= camera.Width.Floor() + 64 || y < -64 || y >= camera.Height.Floor() + 64)
            Kill();
    }

    private void CarryItem()
    {
        if (cargo is not null)
        {
            if (cargo.Target is { Alive: true, MarkedToRemove: false, Collected: false } item)
                item.Origin = Origin.RoundToFloor() + (item.Origin - item.Origin.RoundToFloor());
            else
            {
                cargo.Target?.ReleaseCollector(this);
                cargo = null;
            }
            return;
        }
        // $84:AC63 gathers IDs 01,02,04,05,0B. $82:855A scans from the end.
        foreach (var candidate in Engine.Entities.OfType<Item>().Reverse())
            if (candidate is SmallHealthRecover or BigHealthRecover or SmallAmmoRecover or BigAmmoRecover or LifeUp or SubTankItem or HeartTank &&
                candidate.Alive && !candidate.MarkedToRemove && !candidate.Collected &&
                X2BusterControl.Intersects(Hitbox, candidate.Hitbox) && candidate.TryAttachCollector(this))
            {
                cargo = Engine.Entities.GetReferenceTo(candidate);
                break;
            }
    }

    private void Sync()
    {
        Origin = control.Origin;
        Velocity = control.Velocity;
        Visible = Engine.X1WeaponView.Contains(Origin);
        SetCurrentAnimationByName("Original", (Charged ? 9 : 0) + control.Image);
        PaletteName = BaseEngine.BoomerangCutterSheet;
        Animating = false;
    }

    protected override Box GetHitbox()
    {
        int radius = Charged ? 16 : 7;
        return new(Vector.NULL_VECTOR, (-radius, -radius), (radius, radius));
    }

    protected override void DoPhysics() { }
    protected override void OnHit(Enemy enemy, FixedSingle damage)
    {
        base.OnHit(enemy, damage);
        // $84:9E69..9E9D selects action 6 only for a lethal subtraction.
        // Enemy notifies us with the resolved damage and pre-hit health.
        if (!enemy.Invincible && damage > 0 && damage >= enemy.Health)
            control.Contact(); // $82:8421 resumes the same phase without a refund.
        else
            Damage = 0;
    }
    public override void Reflect()
    {
        Damage = 0;
        PlayReflectionSound();
    }
    protected override void OnDeath()
    {
        cargo?.Target?.ReleaseCollector(this);
        cargo = null;
        base.OnDeath();
    }
}
