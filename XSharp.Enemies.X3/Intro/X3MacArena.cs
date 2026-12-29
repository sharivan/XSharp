using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>Stage 00, $62/01. The link from the hanger stays valid
/// through the entire destruction routine, including the last burst.</summary>
internal sealed class X3MacArena : Enemy, INativeRecoilContact, IX3WeaponTarget
{
    private EntityReference<X3RescueScene>? owner;
    private long issued;
    private bool hit, destroying;
    internal X3MacBattleControl Body { get; private set; } = new();
    internal int Destruction { get; private set; }
    internal bool Active => !destroying && Body.Phase >= X3MacBattleControl.Stage.Rest;

    public override OriginalGame SoundGame => OriginalGame.X3;
    public OriginalGame RecoilGame => OriginalGame.X3;
    public bool DefersPlayerRecoil => true;
    public override bool OwnsWeaponCollisionPass => true;
    public override bool OwnsPlayerCollisionPass => true;
    bool IX3WeaponTarget.ActiveForTargeting => Active;
    bool IX3WeaponTarget.Submitted => Visible;
    public override byte? OriginalObjectPriority => 2;
    public override byte? OriginalObjectPalette => Body.Flash > 0 && !Body.RestorePalette ? (byte)0 : (byte)4;
    protected override byte? OriginalObjectQueue => 6;
    protected override bool AutomaticallyRetireOffscreen => false;
    public override bool InitializeInCurrentUpdate => true;
    protected override bool UsesSingleHitFlash => false;
    public override FixedSingle GetGravity() => 0;

    [Precache]
    internal static void Precache() => Engine.CallPrecacheAction<X3MacBattleShot>();

    internal void Start(X3RescueScene scene)
    {
        owner = Engine.Entities.GetReferenceTo(scene);
        issued = Engine.FrameCounter;
        Spawn();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        Direction = DefaultDirection = Direction.LEFT;
        SpawnFacedToPlayer = false;
        SpriteSheetName = PaletteName = Mac.Sheet;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        CanGoOutOfMapBounds = true;
        Animating = hit = destroying = false;
        CheckTouchingEntities = true;
        InitializeHealth(32);
        ContactDamage = 2;
        HitResponse = HitResponse.IGNORE;
        Body = new();
        Body.Start(Origin, Mac.Read);
        Destruction = 0;
        Layer = 0;
        Present();
    }

    protected override Box GetHitbox() => X3MacBattleControl.Shape;
    protected override Box GetCollisionBox() => GetHitbox();
    protected override void DoPhysics() { }
    protected override void DropItems() { }

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage) =>
        X3EnemyDamage.TryReceiver03(attacker, damage, out byte value) ? value : base.GetWeaponDamage(attacker, damage);

    protected override void OnDamaged(Sprite attacker, FixedSingle damage)
    {
        base.OnDamaged(attacker, damage);
        if (damage <= 0 || Health <= 0) return;
        hit = true;
        Body.Hit();
        Invincible = true;
    }

    protected override bool OnBreak()
    {
        // $08:BB8E changes dispatch without freeing the enemy record.
        if (!destroying)
        {
            destroying = true;
            Destruction = 180;
            CheckTouchingEntities = false;
            ContactDamage = 0;
            HitResponse = HitResponse.IGNORE;
        }
        return false;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (owner?.Target is not { Alive: true, MarkedToRemove: false } scene || Engine.Player is not { Alive: true } player)
        {
            Kill();
            return;
        }
        if (issued == Engine.FrameCounter) return;
        if (destroying)
        {
            if (Destruction == 0)
            {
                Kill();
                return;
            }
            EmitX3DestructionBurst(0, 0, 31, 7);
            Destruction--;
            Present();
            return;
        }
        Body.BeginPass(player.X3LogicCounter);
        Invincible = Body.Flash != 0;
        hit = false;
        if (Active && Visible)
        {
            CheckFirstX3Weapon();
            if (destroying || MarkedToRemove) return;
            if (!hit) X3EnemyContact.CheckPlayer(this, Hitbox);
        }
        Body.Advance(player.Origin, Engine.World.ForegroundLayout, () => (ushort)Engine.RNG.NextValue(), Mac.Read);
        PlaceWithoutCollision(Body.Origin);
        Velocity = Body.Velocity;
        Direction = Body.Right ? Direction.RIGHT : Direction.LEFT;
        if (Body.Launch is { } shot) X3MacBattleShot.Fire(shot);
        if (Body.Release)
        {
            HitResponse = HitResponse.ACCEPT;
            scene.AllowMovement();
        }
        Present();
    }

    private void Present()
    {
        Visible = X3ProjectileSlots.InDrawWindow(Origin);
        PaletteName = Body.Flash > 0 && !Body.RestorePalette ? "flashingPalette" : Mac.Sheet;
        if (Visible && SpriteSheet?.GetFrameSequence("Original") != null)
            SetCurrentAnimationByName("Original", destroying ? 21 : Body.Pose);
        Animating = false;
    }
}
