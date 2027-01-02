using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Engine.Levels;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Phase = XSharp.Bosses.X2.ViolenControl.Phase;

namespace XSharp.Bosses.X2;

/// <summary>Violen requests his own weapon. The fortress door and
/// the roaming owner have separate entry and departure sequences.</summary>
public sealed class Violen : Boss, ICameraShakeSource
{
    // $29:A301 loads bank $60. $5A is the actor selector, not its sound bank.
    private const string Overlay = "Overlay-60";

    [XSharp.Serialization.NamedSnapshotOnly] private EntityReference<X2HunterEncounter>? hunterOwner;
    internal X2HunterEncounter? HunterOwner => hunterOwner?.Target;
    public override bool InitializeInCurrentUpdate =>
        HunterOwner is { } parent && (NativeSlot == 0 || NativeSlot > parent.NativeSlot);

    internal bool BindHunter(X2HunterEncounter parent)
    {
        if (!X2FortressSlots.ReserveActor(Engine, this, out var slot)) return false;
        hunterOwner = Engine.Entities.GetReferenceTo(parent);
        NativeSlot = slot.Address;
        return true;
    }

    private EntityReference<ViolenWeapon>? weapon;
    private EntityReference<X2CapsuleDialogueHUD>? dialogue;
    private SteppedShakeControl shake = new();
    private Vector room;
    private bool sideShake;

    public ViolenControl Control { get; private set; } = new();
    public ViolenWeapon? WeaponPart => weapon?.Target;
    public ushort NativeSlot { get; private set; }
    // $5A/00 precedes X, the flail and its seven links in both rooms.
    protected override byte? OriginalObjectQueue => 2;
    public override bool ControlsDoorIntroduction => true;
    public override bool OwnsWeaponCollisionPass => true;
    public override bool OwnsPlayerCollisionPass => true;
    public override OriginalGame SoundGame => OriginalGame.X2;
    public bool CameraShakeActive => shake.Active;
    public Vector CameraShakeOffset => sideShake ? new(shake.Offset, 0) : new(0, shake.Offset);

    [Precache]
    internal static void Precache()
    {
        ViolenRoom.Precache(Engine);
        Engine.PrecacheEntityAssets<ViolenWeapon>();
        Engine.PrecacheEntityAssets<ViolenEffect>();
        Engine.PrecacheEntityAssets<ViolenVolley>();
        X2FortressDialogue.Precache(Engine);
        Engine.PrecacheNativeSoundContext(OriginalGame.X2);
        Engine.PrecacheNativeSoundContext(OriginalGame.X2, Overlay);
        Engine.PrecacheNativeMusic(OriginalGame.X2, 0x26, 0x1B);
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpawnFacedToPlayer = false;
        SpriteSheetName = PaletteName = ViolenRoom.Body;
        SetAnimationNames(ViolenRoom.Sequence);
        InitialAnimationName = ViolenRoom.Sequence;
    }

    protected override void OnSpawn()
    {
        PaletteName = ViolenRoom.Body;
        base.OnSpawn();
        Control = new();
        shake = new();
        if (hunterOwner is null) NativeSlot = 0;
        weapon = null;
        dialogue = null;
        room = new Vector(PixelOrigin.X.Floor() & ~255, PixelOrigin.Y.Floor() & ~255);
        CanGoOutOfMapBounds = true;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        Visible = Animating = HealthHUD.Visible = false;
        HitResponse = HitResponse.IGNORE;
        ContactDamage = 0;
        if (InitializeInCurrentUpdate && Engine.Player is { Alive: true } player) Enter(player);
    }

    protected override void DoPhysics() { }
    protected override void OnPlayBossBattleOST()
    {
        if (Consts.ENABLE_OST) Engine.PlayNativeMusic(SoundGame, 0x1B);
    }
    protected override Box GetHitbox() => new(-15, -16, 30, 42);
    protected override Box GetCollisionBox() => GetHitbox();
    protected override bool OnBreak() => false;
    protected override void OnDamaged(Sprite attacker, FixedSingle damage) { }
    protected override void OnDying() { }
    public override bool PlayNativeDamageSound(Sprite attacker, FixedSingle damage) => true;

    private byte? Response(Sprite attacker) =>
        attacker is INativeWeaponAttack { WeaponGame: OriginalGame.X2, UsesOriginalWeaponDamage: true } weapon
            ? ViolenRoom.Response(Control.Receiver, weapon.NativeWeaponIndex)
            : Control.Invulnerable ? (byte)0 : null;

    // X2 receiver $1F, columns $00 and $06 both remove one HP.
    protected override bool DashPelletBonus => false;

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        if (IgnoreShots || Exploding || !Control.Scanning) return false;
        byte? response = Response(attacker);
        if (response is not (0 or 0x80)) return base.OnTakeDamage(attacker, ref damage);
        if (attacker is Weapon shot)
        {
            if (response == 0x80)
            {
                shot.ReflectionSoundGame = SoundGame;
                shot.Reflect();
            }
            else NotifyBlockedWeapon(shot);
        }
        damage = 0;
        return false;
    }

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage) =>
        damage > 0 && Response(attacker) is byte code ? code : base.GetWeaponDamage(attacker, damage);

    private void PlayCue(byte command) => Engine.PlayNativeSound(SoundGame, command, "Violen",
        GetType().FullName, command >= 0x70 ? Overlay : "Common", channelIndex: command == 0x15 ? 0 : null);

    private void Enter(Player player)
    {
        if (NativeSlot == 0 && hunterOwner is null)
        {
            if (!X2FortressSlots.ReserveActor(Engine, this, out var slot)) return;
            NativeSlot = slot.Address;
        }

        if (weapon is null)
        {
            if (!Engine.Entities.TryCreate<ViolenWeapon>(out weapon, new { Origin })) return;
            weapon.Target.Spawn();
        }
        if (!weapon.Target.Attach(this)) return;

        if (HunterOwner is { } source)
        {
            Control.EnterHunterRoom(PixelOrigin.X.Floor(), PixelOrigin.Y.Floor(), source.FirstMeeting(X2Hunter.Violen));
            Publish();
            return;
        }

        player.StopMoving();
        player.InputLocked = player.Invincible = true;
        Control.Enter(PixelOrigin.X.Floor(), PixelOrigin.Y.Floor());
        if (Consts.ENABLE_OST) Engine.PlayNativeMusic(SoundGame, 0x26);
        Publish();
    }

    private static CollisionData MaterialAt(int x, int y) =>
        Engine.World.ForegroundLayout.GetMapFrom(new Vector(x, y) + Consts.WORLD_OFFSET)?.CollisionData ?? CollisionData.NONE;

    private void Edit(int index) => ViolenRoom.Edit(Engine, room, index);

    private void Publish()
    {
        PlaceWithoutCollision(new Vector(FixedSingle.FromSubpixels(Control.X256), FixedSingle.FromSubpixels(Control.Y256)));
        Direction = Control.FacingRight ? Direction.RIGHT : Direction.LEFT;
        Velocity = new Vector(FixedSingle.FromSubpixels(Control.Horizontal), FixedSingle.FromSubpixels(-Control.Upward));
        Visible = true;
        SetCurrentAnimationByName(ViolenRoom.Sequence, Control.Pose);
        Animating = false;
        PaletteName = Control.Flash > 0 && (ILogicClockSource.GetTick(this) & 2) != 0
            ? "flashingPalette" : ViolenRoom.Body;
    }

    protected override void OnThink()
    {
        bool shared = X2Dying;
        base.OnThink();
        shake.Advance();
        if (shared)
        {
            if (!X2Dying)
            {
                Control.FinishDefeat();
                KillOnNextFrame();
            }
            return;
        }

        if (hunterOwner is not null && HunterOwner is not { Alive: true, MarkedToRemove: false })
        {
            Kill();
            return;
        }
        if (Engine.Player is not { Alive: true } player) return;
        var previous = Control.State;
        if (previous == Phase.Entry)
        {
            Enter(player);
            return;
        }
        int health = Control.Health;
        var output = Control.Advance(new(player.Origin.X.Floor(), player.Origin.Y.Floor(),
            static () => (byte)Engine.RNG.NextValue(), MaterialAt)
        {
            EditMaps = Edit,
            PlayerDead = player.Dying || player.Health <= 0,
            PlayerGrounded = player.Landed,
            WasVisible = HunterOwner == null ||
                X2HunterBody.WithinCamera(PixelOrigin - Engine.Camera.LeftTop.RoundToFloor()),
            MessageOpen = HunterOwner?.Printing ?? X2FortressDialogue.Open(dialogue)
        });
        if (HunterOwner is { } source)
        {
            if (output.HunterMessage is byte id) source.Say(id);
            if (output.Freeze)
            {
                source.HoldPlayer();
                FreezeX2Defeat();
            }
            if (output.Release) source.ResumeWait();
            if (output.Recovered) source.Recover(X2Hunter.Violen);
            if (output.RetireWeapon)
            {
                WeaponPart?.Retire();
                weapon = null;
            }
            if (output.RetireBody)
            {
                Visible = HealthHUD.Visible = false;
                Kill();
                return;
            }
            if (previous is Phase.Lethal or Phase.Frozen && !output.Release) return;
        }
        else if (previous >= Phase.Lethal)
        {
            if (output.Freeze) FreezeX2DefeatMotion();
            if (output.Release)
            {
                Engine.UnfreezeSprites();
                WeaponPart?.Retire();
                weapon = null;
            }
            if (output.Message) dialogue = X2FortressDialogue.Request(Engine, 0x39);
            if (output.Defeat) BeginX2Opening();
            return;
        }

        Publish();
        if (previous == Phase.Fill)
        {
            HealthHUD.Visible = true;
            if (health < Control.Health)
            {
                InitializeHealth(Control.Health);
                PlayCue(0x15);
            }
            if (output.StartFight)
            {
                if (HunterOwner is { } parent) parent.StartFight();
                else OnStartBattle();
            }
        }
        if (output.ChangeBlocks) PlayCue(0x70);
        if (output.Shot is int variant && ViolenVolley.Launch(this, variant)) PlayCue(0x71);
        if (previous == Phase.Fight)
        {
            HitResponse = HitResponse.ACCEPT;
            ContactDamage = 3;
            SnesObjectPoolController.FirstX2PlayerWeapon(this, includeOtherWeapons: true)?.Hit(this);
            if (Control.Health > Health && Control.ReceiveAppliedDamage(Control.Health - Health.Floor()))
            {
                PlayCue(0x21);
                if (Control.State == Phase.Lethal)
                {
                    Die();
                    return;
                }
            }
            if (IntersectsHitboxes(player)) Hurt(player, ContactDamage);
        }
        WeaponPart?.Publish(this, player);

        if (output.ShakeFloor || output.HorizontalImpact || output.VerticalImpact)
        {
            sideShake = output.HorizontalImpact;
            shake.Begin(30, 3, 1);
        }
        if (output.VerticalImpact) Impact();
        if (output.HorizontalImpact) Impact();
    }

    private void Impact()
    {
        PlayCue(0x22);
        ViolenEffect.Impact(this);
    }

    protected override void OnDeath()
    {
        if (Control.State < Phase.Fight) X2BossRoom.CancelEntry(this);
        WeaponPart?.Retire();
        dialogue?.Target?.Kill();
        foreach (var shot in Engine.Entities.OfType<ViolenVolley>().Where(s => s.Owner == this).ToArray())
            shot.Kill();
        base.OnDeath();
    }
}
