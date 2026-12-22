using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Body = XSharp.Bosses.X3.BlastHornetControl;
using Contact = XSharp.Bosses.X3.BlastHornetContact;
using Phase = XSharp.Bosses.X3.BlastHornetControl.Phase;

namespace XSharp.Bosses.X3;

public sealed class BlastHornet : Boss
{
    internal const string Overlay = "Overlay-58";

    protected override string DamageFlashPaletteName => BlastHornetAtlas.Sheet + ".Hit";

    protected override int? DamageFlashTicks => Control.FlashTicks;

    [Precache]
    internal static void Precache()
    {
        BlastHornetAtlas.Precache(Engine);
        Engine.PrecacheEntityAssets<BlastHornetProjectile>();
        Engine.PrecacheNativeSoundContext(OriginalGame.X3);
        Engine.PrecacheNativeSoundContext(OriginalGame.X3, Overlay);
        Engine.PrecacheNativeMusic(OriginalGame.X3, 0x27, 0x1A);
    }

    public Body Control { get; private set; } = new(default);
    public BlastHornetProjectiles Projectiles { get; private set; } = new();
    public override bool ControlsDoorIntroduction => true;
    public override bool OwnsWeaponCollisionPass => true;
    private bool split, landedOnFloor, wings;
    private int wingAge;
    private EntityReference<X3GravityWellWeapon>? gravityField;

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpawnFacedToPlayer = false;
        SpriteSheetName = PaletteName = BlastHornetAtlas.Sheet;
        SetAnimationNames("Body", "Wings");
        InitialAnimationName = "Body";
    }

    protected override void OnSpawn()
    {
        PaletteName = BlastHornetAtlas.Sheet;
        base.OnSpawn();
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        Visible = Animating = HealthHUD.Visible = false;
        HitResponse = HitResponse.IGNORE;
        ContactDamage = 0;
        Control = new(Origin);
        Projectiles = new();
        split = landedOnFloor = wings = false;
        wingAge = -1;
        gravityField = null;
    }

    protected override void DoPhysics() { }
    protected override void OnPlayBossBattleOST() { }
    protected override Box GetHitbox() => Contact.WeaponHitbox(split, false);
    protected override Box GetCollisionBox() => GetHitbox();

    private static byte Draw() => (byte)Engine.RNG.NextValue();

    protected override void OnThink()
    {
        bool exploding = Exploding;
        base.OnThink();
        var player = Engine.Player;
        if (exploding)
        {
            if (!Exploding)
            {
                Control.Advance(default(Body.Input) with { DefeatComplete = true });
                Control.Advance(default);
                KillOnNextFrame();
            }
            return;
        }
        if (player is not { Alive: true, Dying: false } || player.Health <= 0) return;
        int clock = (int)Engine.FrameCounter;
        if (Control.Gravity.Active && !AdvanceGravity(clock))
        {
            Present();
            return;
        }

        // $39:A0FB takes control on the first defeat update, before the fall.
        if (Control.State == Phase.Defeat && LockPlayerOnDefeat)
        {
            player.InputLocked = player.Invincible = true;
            player.StopMoving();
        }

        var input = new Body.Input(Engine.WorldCameraLeftTop, player.Origin, clock, Level: Engine.CurrentStage,
            AlreadyCleared: Control.State == Phase.Waiting && Engine.GameManager?.Context is CampaignContext campaign &&
                (campaign.DefeatedMavericks.TryGetValue(SoundGame, out var cleared) && cleared.Contains(1) ||
                 Engine.HasNativeStageExitWeapon(SoundGame, 1)),
            EffectSlotFree: Engine.Entities.Count < Consts.MAX_ENTITIES, Draw: Draw);
        if (Control.State is Phase.Dive or Phase.Fall)
        {
            bool fall = Control.State == Phase.Fall;
            var movement = Control.Velocity;
            if (fall) movement += (0, FixedSingle.FromSubpixels(64));
            var contact = Probe(Control.Origin + movement, movement);
            input = input with { Contact = fall ? contact.Floor : contact.Any, CorrectedOrigin = contact.Position };
        }

        bool initializing = Control.State == Phase.Loading;
        var result = Control.Advance(Projectiles.Prepare(input), ResolveContacts);
        if (result.Remove)
        {
            EndPlacedIntroduction();
            NotifyDefeated();
            KillOnNextFrame();
            return;
        }
        if (result.StartEncounter)
        {
            player.InputLocked = player.Invincible = true;
            player.StopMoving();
            if (Consts.ENABLE_OST) Engine.PlayNativeMusic(SoundGame, 0x27);
        }
        if (result.SpawnEntryEffect)
        {
            wings = true;
            wingAge = 0;
        }
        if (Control.State == Phase.Fill || result.ReleasePlayer)
        {
            InitializeHealth(Control.Health);
            HealthHUD.Visible = true;
        }
        if (result.FillPulse) Cue(0x15);
        if (result.ReleasePlayer)
        {
            OnStartBattle();
            if (Consts.ENABLE_OST) Engine.PlayNativeMusic(SoundGame, 0x1A);
        }
        Projectiles.Launch(this, result.Shots);
        Present(initializing);
        if (Control.State == Phase.Explosions) Die();
    }

    private void Cue(byte command)
    {
        if (command != 0)
            Engine.PlayNativeSound(SoundGame, command, "Blast Hornet", GetType().FullName,
                "Common", channelIndex: command == 0x15 ? 0 : null);
    }

    private void SyncPosition()
    {
        PlaceWithoutCollision(Control.Origin);
        Direction = Control.FacingRight ? Direction.RIGHT : Direction.LEFT;
        Velocity = Control.Velocity;
        ContactDamage = Control.ContactDamage;
    }

    private void Present(bool initializing = false)
    {
        SyncPosition();
        // $39:9D28 and $02:E77A initialize the two scripts without drawing them.
        Visible = !initializing && Control.State >= Phase.Delay &&
            X3ProjectileWindow.Contains(Origin, Engine.WorldCameraLeftTop);
        HitResponse = InCombat && !Control.Gravity.Active ? HitResponse.ACCEPT : HitResponse.IGNORE;
        if (initializing || Control.State < Phase.Delay) return;
        SetCurrentAnimationByName("Body", BlastHornetPose.BodyFrame(Control.Animation, Control.AnimationAge));
        Animating = false;
        if (wings)
        {
            if (Control.State < Phase.Defeat) wingAge = (wingAge + 1) % 3;
            Animations["Wings"].CurrentFrame = BlastHornetPose.WingFrame(wingAge, Control.State >= Phase.Defeat);
        }
    }

    protected override void RenderAnimation(IRenderTarget target, Animation animation)
    {
        // The two interrupted poses already include the horizontal wings.
        if (wings && Control.State < Phase.Explosions && animation.CurrentFrame is not (25 or 26))
        {
            var wing = Animations["Wings"];
            bool visible = wing.Visible;
            try
            {
                wing.Visible = true;
                wing.Render(target);
            }
            finally { wing.Visible = visible; }
        }
        base.RenderAnimation(target, animation);
    }

    private bool InCombat => Control.State is >= Phase.Rise and < Phase.Defeat;

    private BlastHornetTerrain.Contact Probe(Vector next, Vector movement)
    {
        var result = BlastHornetTerrain.Probe(next, movement, split, Control.FacingRight, landedOnFloor, MaterialAt);
        landedOnFloor |= result.Floor;
        return result;
    }

    private static CollisionData MaterialAt(int x, int y) =>
        Engine.World.ForegroundLayout.GetMapFrom(new Vector(x, y) + Consts.WORLD_OFFSET)
            ?.CollisionData ?? CollisionData.NONE;

    protected override bool TryBindGravityField(Sprite source, bool charged)
    {
        if (source is not X3GravityWellWeapon field || !InCombat || !Control.Gravity.TryBind(Control.Receiver, charged))
            return false;
        gravityField = Engine.Entities.GetReferenceTo(field);
        return true;
    }

    private bool AdvanceGravity(int clock)
    {
        var field = gravityField?.Target;
        bool active = field is { Alive: true, MarkedToRemove: false } && (field.Charged || field.FieldActive);
        var result = Control.AdvanceGravity(clock, active, active && field.Charged && field.FieldActive, GravityFloor);
        if (Health != result.Health) InitializeHealth(result.Health);
        Cue(result.Cue);
        if (!Control.Gravity.Active) gravityField = null;
        return result.Transition == BlastHornetGravityControl.Transition.Resume;
    }

    private Vector? GravityFloor(Vector next)
    {
        var hit = Probe(next, new Vector(0, 8));
        return hit.Floor ? hit.Position : null;
    }

    private void ResolveContacts()
    {
        SyncPosition();
        if (!Visible) return;
        HitResponse = HitResponse.ACCEPT;
        var player = Engine.Player;
        var before = Health;
        foreach (var actor in Engine.Entities)
        {
            if (actor is not Weapon { Alive: true, MarkedToRemove: false } shot || shot.Shooter != player)
                continue;
            if (shot is INativeWeaponAttack { WeaponGame: OriginalGame.X3 } weapon)
            {
                if (Contact.StopsWeaponScan(weapon.NativeWeaponIndex)) break;
                if (!landedOnFloor && Contact.SkipsWeapon(weapon.NativeWeaponIndex)) continue;
            }
            if (!shot.CanHit(this)) continue;
            shot.Hit(this);
            break;
        }
        if (Health != before) return;

        // $39:9E0F changes the descriptor only when the player pass runs.
        split = Contact.UsesSplitHitbox(Control.Animation);
        var victim = player.MountedVehicle ?? player;
        if (ContactDamage > 0 && Contact.OverlapsPlayer(Origin, Control.Animation, Control.FacingRight, victim.Hitbox))
            Hurt(victim, ContactDamage);
    }

    private byte? Response(Sprite attacker) =>
        attacker is INativeWeaponAttack { WeaponGame: OriginalGame.X3, UsesOriginalWeaponDamage: true,
            NativeWeaponIndex: < Contact.ColumnCount } attack ? Contact.Response(Control.Receiver, attack.NativeWeaponIndex) :
            Control.Receiver == 1 ? (byte)0 : null;

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        if (IgnoreShots || Exploding || !InCombat || Control.Gravity.Active) return false;
        if (Response(attacker) is byte code && code is 0 or Contact.Reflect)
        {
            if (attacker is Weapon weapon)
            {
                if (code == Contact.Reflect)
                {
                    weapon.ReflectionSoundGame = SoundGame;
                    weapon.Reflect();
                }
                else NotifyBlockedWeapon(weapon);
            }
            damage = 0;
            return false;
        }
        return base.OnTakeDamage(attacker, ref damage);
    }

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage)
    {
        // $04:CF7B latches column 05 from the accepted beam's receiver.
        // OnHurt asks for it after OnDamaged has installed the flash row.
        if (attacker is X3SaberWeapon { NativeWeaponIndex: 5 })
            return base.GetWeaponDamage(attacker, damage);
        if (damage > 0 && Response(attacker) is byte code)
            return code == Contact.Reflect ? 0 : code;
        return base.GetWeaponDamage(attacker, damage);
    }

    protected override void OnDamaged(Sprite attacker, FixedSingle damage)
    {
        if (damage <= 0) return;
        Control.TakeHit(Health.Floor());
        if (Health > 0)
        {
            Cue(0x21);
            MakeBlinking(60);
        }
    }

    // $39:A110 waits for the body to fall and land before starting the explosion.
    protected override bool OnBreak() => false;

    protected override void OnDeath()
    {
        Projectiles.Interrupt(this);
        base.OnDeath();
    }
}
