using System;
using System.Linq;
using XSharp.Enemies.Common.Native;
using XSharp.Enemies.X1;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Engine.World;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Enemies.Minibosses.ThunderSlimer;

public sealed class ThunderSlimer : Enemy
{
    public ThunderSlimerControl Control { get; private set; } = new();
    private NativeSpriteAnimation animation = new();
    private Box limits;
    private Vector cameraOrigin;
    private Vector[] extensions;
    private bool ownsCamera, outage;
    private int previousHealth;
    public override OriginalGame SoundGame => OriginalGame.X1;
    protected override bool AutomaticallyRetireOffscreen => false;
    public override bool ReflectCrystalHunter => true;

    [Precache]
    new internal static void Precache()
    {
        Engine.PrecacheSlimer();
        Engine.PrecacheNativeSoundContext(OriginalGame.X1);
        Engine.PrecacheEntityAssets<SlimerProjectile>();
        Engine.PrecacheEntityAssets<SlimerSpark>();
        Engine.PrecacheEntityAssets<SlimerFragment>();
        Engine.PrecacheEntityAssets<SnesObjectPoolController>();
        Engine.PrecacheEntityAssets<ExplosionEffect>();
    }

    public override byte? OriginalObjectPriority => 2;
    public override byte? OriginalObjectPalette => 4;

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = MirrorAnimationFromDirection = false;
        SpriteSheetName = BaseEngine.SlimerSheet;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        Visible = Animating = false;
        Health = previousHealth = 48;
        HitResponse = HitResponse.IGNORE;
        ContactDamage = 0;
        outage = Engine.HasStageWeapon("storm_tornado");
        Control.Initialize(Origin);
        animation.Set(BaseEngine.SlimerAnimations, 0, Engine.ReadSlimerAnimation);
    }

    protected override Box GetHitbox() => new(-28, -24, 56, 48);
    protected override void DoPhysics() { }

    private void LockRoom(Player player)
    {
        limits = Engine.CameraConstraintsBox;
        cameraOrigin = Engine.CameraConstraintsOrigin;
        extensions = Engine.CameraConstraints.ToArray();
        ownsCamera = true;
        Engine.SetCameraConstraints((3072, 768), Array.Empty<Vector>(),
            new CameraConstraintRequest(3072, 3072 + Engine.Camera.Width, 768, 768 + Engine.Camera.Height, CameraConstraintEdges.All));
        player.BeginEncounterHold(this);
    }

    private void ReleaseRoom()
    {
        // $84:B38A resumes ordinary half-speed BG2 tracking on cleanup.
        foreach (var follow in Engine.Entities.OfType<BackgroundFollow>())
            follow.ReleaseHeldAnchor(this);
        if (!ownsCamera) return;
        ownsCamera = false;
        Engine.Player?.EndEncounterHold(this);
        Engine.SetCameraConstraints(cameraOrigin, extensions,
            new CameraConstraintRequest(limits.Left, limits.Right, limits.Top, limits.Bottom, CameraConstraintEdges.All));
    }

    // $84:C169..C1AF. The three strips close in sequence. The exit is
    // one vertical strip. $84:A462 spawns particles rather than writing maps.
    private static void Patch(int index)
    {
        var layout = Engine.World.ForegroundLayout;
        void Write(int x, int y, int id) =>
            layout.SetMapLocal(new Vector(x, y) + Consts.WORLD_OFFSET, Engine.ResolveLevelMap("ForegroundTilemap", id));
        if (index != 3)
        {
            Write(index >= 4 ? 2896 : 3072, 912 + 16 * (index & 3), 0xC6);
            return;
        }
        for (int i = 0; i < 3; i++)
        {
            Write(3312, 912 + i * 16, i == 0 ? 0x84 : 0x8A);
            Engine.CreateExplosionEffect((3320, 912 + i * 16), ExplosionEffectSound.NONE);
        }
    }

    private static int RandomByte() => (byte)Engine.RNG.NextAccumulatorValue();
    internal static byte Material(X1TerrainSample p) =>
        (byte)(Engine.World.ForegroundLayout.GetMapFrom(new Vector(p.X, p.Y) + Consts.WORLD_OFFSET)?.CollisionData ?? 0);
    internal static void Sound(int cue) =>
        Engine.PlayNativeSound(OriginalGame.X1, (byte)cue, "Thunder Slimer", typeof(ThunderSlimer).FullName, "Common");

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.Player is not { Alive: true } player) return;
        var before = Control.Phase;
        int clock = player.X1LogicCounter;
        var step = Control.Advance(new(player.Origin.X.Floor(), Engine.Camera.Left.Floor() == 3072,
            outage, Health < 24, player.IsCaptured, (byte)clock), RandomByte, Material);
        if (step.Map >= 0) Patch(step.Map);
        if (step.Sound >= 0) Sound(step.Sound);
        if (before != SlimerPhase.Camera && Control.Phase == SlimerPhase.Camera) LockRoom(player);
        if (before == SlimerPhase.SealRoom && Control.Active) player.EndEncounterHold(this);
        if (Control.Phase == SlimerPhase.Removed)
        {
            ReleaseRoom();
            Kill();
            return;
        }
        if (Control.Phase == SlimerPhase.SealApproach) return;
        PlaceWithoutCollision(Control.Origin);
        Velocity = Control.Velocity;
        if (step.Pose >= 0) animation.Set(BaseEngine.SlimerAnimations, step.Pose, Engine.ReadSlimerAnimation);
        else if (Control.Phase != SlimerPhase.Dying) animation.Advance(0xAF0000, Engine.ReadSlimerAnimation);
        SetCurrentAnimationByName("Original", animation.Frame);
        Animating = false;
        Visible = !Control.Exploding || step.Sound == 0x21 || (clock & 1) != 0;
        // $84:AEA1 installs the contact descriptor during setup.
        // +$30 still inhibits weapon responses through the room seal.
        ContactDamage = Control.Phase == SlimerPhase.Dying ? 0 : 5;
        HitResponse = Control.Active ? HitResponse.ACCEPT : HitResponse.IGNORE;
        if (step.Spark) SlimerSpark.Emit(Origin);
        if (step.Lightning) SlimerProjectile.Emit(this, -1, outage);
        if (Control.Exploding && (clock & 3) == 0)
        {
            // $84:B791 continues through the long wait. The scatter
            // consumes three draws and posts sound even if the bank is full.
            var center = Origin.RoundToFloor();
            if ((clock & 7) == 0)
            {
                Sound(0x93 + (RandomByte() & 3));
                Engine.CreateExplosionEffect(center + ((RandomByte() & 63) - 32, (RandomByte() & 63) - 32),
                    ExplosionEffectSound.NONE);
            }
            SlimerFragment.Emit(center);
        }

        // $84:B636 bypasses the HP comparison on zero. Otherwise the
        // subtraction is unsigned and wraps through the low byte.
        if (Control.Phase != SlimerPhase.Dying && (clock & 63) == 0)
        {
            int hp = Health.Floor() & 127;
            if (((RandomByte() & 3) == 0 || unchecked((byte)(previousHealth - hp)) >= 3) &&
                !Engine.Entities.OfType<SlimerProjectile>().Any(p => p.Shooter == this && p.Goo && (p.Alive || p.Spawning)))
                for (int i = 3; i >= 0; i--)
                    if (!SlimerProjectile.Emit(this, i, outage)) break;
            previousHealth = hp;
        }

        if (Control.Phase != SlimerPhase.Dying && Engine.CurrentGame == OriginalGame.X1 &&
            BackgroundLayout.FindScroll() is BackgroundFollow follow &&
            ReferenceEquals(Engine.EntityLayout(this), Engine.EntityLayout(follow)))
            follow.PublishHeldAnchor(this, (72, 1112));
    }

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage)
    {
        if (damage <= 0) return 0;
        if (attacker is INativeWeaponAttack { UsesOriginalWeaponDamage: true, WeaponGame: OriginalGame.X1, NativeWeaponIndex: < 30 } attack)
            return Damage(Control.DamageRow, attack.NativeWeaponIndex);
        return Control.HurtTicks > 0 ? 0 : base.GetWeaponDamage(attacker, damage);
    }

    internal static int Damage(int row, int column)
    {
        // $86:F08B on arrival, $86:EF9B while flashing, $86:EFD7 afterwards.
        ReadOnlySpan<byte> initial = [1,2,3,3,32,2,2,1,1,1,1,1,1,1,3,1,2,0,2,2,2,2,2,4,1,1,1,127,1,1];
        return row == 10 ? initial[column] : row == 5 ? column == 27 ? 127 : 0 : X1EnemyDamageData.Standard[column];
    }

    protected override void OnDamaged(Sprite attacker, FixedSingle damage)
    {
        base.OnDamaged(attacker, damage);
        if (Health == 0) BeginDeath();
        else if (damage > 0) Control.Hit();
    }

    private void BeginDeath()
    {
        Control.Defeat();
        HitResponse = HitResponse.IGNORE;
        ContactDamage = 0;
    }

    protected override bool OnBreak()
    {
        BeginDeath();
        return false;
    }

    protected override void OnDeath()
    {
        ReleaseRoom();
        base.OnDeath();
    }
}
