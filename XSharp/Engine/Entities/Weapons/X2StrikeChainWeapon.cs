using System;
using System.Linq;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Engine.Sound;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Weapons;

[NativeSoundGame(OriginalGame.X2)]
public sealed class X2StrikeChainWeapon : X2SpecialWeapon, INativeWeaponAttack, IX2StrikeChainWorld, IPlayerUpdateObserver,IPlayerFiringPoseSource
{
    [Precache] internal new static void Precache()
    {
        Engine.PrecacheStrikeChainArt();
        Engine.PrecacheEntityAssets<Effects.X2StrikeChainSegment>();
    }
    private X2StrikeChainControl control = new();
    private EntityReference<Item> carriedItem;
    private int playerPreviousX;
    private long initializedFrame;
    public bool Charged { get; set; }
    public Direction InitialDirection { get; set; }
    public OriginalGame WeaponGame => OriginalGame.X2;
    public byte NativeWeaponIndex => Charged ? (byte)0x15 : (byte)0x0C;
    public override WeaponAttackIdentity AttackIdentity=>new("strike_chain",Charged?"charged":"normal");
    public X2StrikeChainControl Control => control;
    public bool HoldsFiringPose(Player player)=>player==PlayerOwner&&control.Alive&&
        (Engine.AllowSimultaneousWeaponFamilies || Engine.SelectedSpecialWeapon?.Id==BaseEngine.StrikeChainWeaponId)&&!player.Dying&&!player.TakingDamage&&
        !player.TeleportSequenceActive&&!player.CrossingBossDoor&&!player.NoClip&&!player.IsCaptured;
    public override bool InitializeInCurrentUpdate => true;
    protected override FixedSingle GetBaseDamage() => Charged ? 4 : 2;
    protected override void OnCreate() { base.OnCreate(); SpriteSheetName = BaseEngine.StrikeChainSheet; SetAnimationNames("Original"); }
    protected override void OnSpawn()
    {
        base.OnSpawn(); initializedFrame = Engine.FrameCounter;
        DefaultDirection = Direction.LEFT; Direction = InitialDirection; Layer = PlayerOwner.Layer;
        KillOnOffscreen = false; CheckCollisionWithWorld = true; CheckCollisionWithSolidSprites = false; AutoAdjustOnTheFloor = false;
        ReflectionSoundGame = OriginalGame.X2;
        playerPreviousX = PlayerOwner.Origin.X.Floor();
        control.Begin(LaunchOrigin(Direction), Direction == Direction.RIGHT, Charged, WeaponSlot.FractionX, WeaponSlot.FractionY);
        if (control.SoundRequested is { } cue) PlayCue(cue);
        Sync();
    }
    protected override void OnPostSpawn() { base.OnPostSpawn(); Sync(); }
    public void BeforePlayerUpdate(Player player) { if (player == PlayerOwner) playerPreviousX = player.Origin.X.Floor(); }
    public void AfterPlayerMotion(Player player) { }
    protected override void OnThink()
    {
        base.OnThink();
        if (PlayerOwner == null || !PlayerOwner.Alive || PlayerOwner.MarkedToRemove || (!Engine.AllowSimultaneousWeaponFamilies && Engine.SelectedSpecialWeapon?.Id != BaseEngine.StrikeChainWeaponId))
        { control.Cancel(this); Kill(); return; }
        if (initializedFrame != Engine.FrameCounter)
        {
            control.Step(this);
            if (control.EnergyDebit != 0) Engine.DebitStrikeChain(control.EnergyDebit);
            if (control.SoundRequested is { } cue) PlayCue(cue);
            if (control.CreateRopeRequested) Engine.EmitStrikeChainLinks(this);
        }
        Sync(); playerPreviousX = PlayerOwner.Origin.X.Floor();
        if (!control.Alive) Kill();
    }
    private void Sync()
    {
        Origin = control.Origin; Velocity = control.Velocity; Damage = control.CanDamage ? BaseDamage : 0;
        Visible = control.Visible; SetCurrentAnimationByName("Original", control.Image); Animating = false; PaletteName = BaseEngine.StrikeChainSheet;
    }
    private void PlayCue(byte cue) => Engine.PlayNativeSound(OriginalGame.X2, cue, "Strike Chain", GetType().FullName);
    // $06:B790 and $06:BA17 are the receiver boxes. Both forms use
    // the same $06:A068 descriptor for the terrain probe.
    protected override Box GetHitbox() => Charged
        ? new Box(Vector.NULL_VECTOR, (-8, -8), (8, 8)) : GetCollisionBox();
    protected override Box GetCollisionBox() => new(Vector.NULL_VECTOR, (-5, -5), (5, 5));
    public override bool CanHit(Enemy enemy)
    {
        if (!control.CanDamage) return false;
        var tip = Hitbox;
        for (int i = 0; i < enemy.HitboxPartCount; i++)
            if (X2BusterControl.Intersects(tip, enemy.GetHitboxPart(i))) return true;
        return false;
    }
    protected override bool CheckTouching(Entity entity) => entity is Enemy enemy
        ? !enemy.OwnsWeaponCollisionPass && CanHit(enemy) : base.CheckTouching(entity);
    protected override void OnStartTouch(Entity entity) { if (entity is Enemy enemy && CanHit(enemy)) Hit(enemy); }
    protected override void OnTouching(Entity entity) { if (entity is Enemy enemy && CanHit(enemy)) Hit(enemy); }
    protected override void OnHit(Enemy enemy, FixedSingle damage)
    {
        if (!control.CanDamage) return;
        base.OnHit(enemy, damage);
        if (!enemy.Invincible && damage > 0 && enemy.Health <= damage)
            control.HitLethal();
        else
            control.Hit();
        Damage = 0;
    }
    public override void Reflect()
    {
        if (!control.CanDamage) return;
        control.Hit(true);
        Damage = 0;
        PlayReflectionSound();
    }
    void IX2StrikeChainWorld.DropItem(Vector origin) => Engine.DropStrikeChainItem(origin);
    protected override void DoPhysics() { }
    X2StrikeChainPlayer IX2StrikeChainWorld.Player
    {
        get
        {
            var player = PlayerOwner;
            // The authored player atlas exposes its current muzzle. The native
            // controller consumes integer pairs, independent of atlas coordinates.
            var gun = player.SpecialWeaponGunOrigin.RoundToFloor() - player.Origin.RoundToFloor();
            bool invalid = player.Dying || player.TakingDamage || player.PlayerSpawning || player.TeleportSequenceActive ||
                player.CrossingBossDoor || player.NoClip || player.IsCaptured || player.MountedVehicle != null ||
                player.PreLadderClimbing || player.TopLadderClimbing || player.TopLadderDescending || player.VictoryPosing;
            var facing = player.WallSliding ? player.Direction.Oposite() : player.Direction;
            return new(player.Origin, playerPreviousX, gun, facing == Direction.RIGHT,
                player.PressingShot, invalid, player.BlockedLeft, player.BlockedRight);
        }
    }
    X2StrikeChainContact IX2StrikeChainWorld.Probe(Vector position, Vector velocity)
    {
        Origin = position;
        var collider = WorldCollider;
        byte flags = (byte)((collider.BlockedRight ? 1 : 0) | (collider.BlockedLeft ? 2 : 0) |
            (collider.Landed ? 4 : 0) | (collider.BlockedUp ? 8 : 0));
        var point = position + (velocity.X < 0 ? -5 : 5, 0) + Consts.WORLD_OFFSET;
        var layout = Engine.World.ForegroundLayout;
        byte material = point.X < 0 || point.Y < 0 || point.X >= layout.Width || point.Y >= layout.Height ? (byte)0 :
            (byte)((int)(layout.GetMapFrom(point)?.CollisionData ?? CollisionData.NONE) & 127);
        return new(position, flags, material, position.X.Floor(), position.Y.Floor());
    }
    bool IX2StrikeChainWorld.TryGrab(Vector position)
    {
        if (carriedItem?.Target is { Alive: true, Collected: false }) return false;
        var box = GetHitbox() + position;
        foreach (var item in Engine.Entities.OfType<Item>())
            if (item is SmallHealthRecover or BigHealthRecover or SmallAmmoRecover or BigAmmoRecover or LifeUp &&
                item.Alive && !item.MarkedToRemove && !item.Collected && X2BusterControl.Intersects(box, item.Hitbox) && item.TryAttachCollector(this))
            { carriedItem = Engine.Entities.GetReferenceTo(item); return true; }
        return false;
    }
    void IX2StrikeChainWorld.Carry(Vector position)
    {
        if (carriedItem?.Target is { Alive: true, Collected: false } item)
            item.Origin = new(FixedSingle.FromSubpixels((position.X.Floor() << 8) | ((item.Origin.X.RawValue >> 8) & 255)),
                FixedSingle.FromSubpixels((position.Y.Floor() << 8) | ((item.Origin.Y.RawValue >> 8) & 255)));
    }
    void IX2StrikeChainWorld.Release() { carriedItem?.Target?.ReleaseCollector(this); carriedItem = null; }
    void IX2StrikeChainWorld.PullPlayer(Vector position) => PlayerOwner.PlaceFromExternalController(this, position);
    void IX2StrikeChainWorld.StopPlayerFall() => PlayerOwner.Velocity = (PlayerOwner.Velocity.X, 0);
    protected override void OnDeath() { control.Cancel(this); ((IX2StrikeChainWorld)this).Release(); base.OnDeath(); }
}
