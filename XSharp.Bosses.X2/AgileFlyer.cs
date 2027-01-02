using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Engine.Levels;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Phase = XSharp.Bosses.X2.AgileFlyerPhase;

namespace XSharp.Bosses.X2;

/// <summary>Counter Hunter Stage III, type 3 $59/00. Only the hull has
/// a door event. The other $59 records belong to this encounter.</summary>
public sealed class AgileFlyer : Boss, IBackgroundScrollSource, ICameraShakeSource
{
    private EntityReference<AgileFlyerArm>? left, right;
    private EntityReference<AgileFlyerSatellite>? satellite;
    private EntityReference<X2CapsuleDialogueHUD>? dialogue;
    private SteppedShakeControl shakeX = new(), shakeY = new();
    private Box previous, room;
    private bool reserved;
    private FixedSingle yFraction;

    public AgileFlyerControl Control { get; private set; } = new();
    public AgileFlyerArm? LeftArm => left?.Target;
    public AgileFlyerArm? RightArm => right?.Target;
    public AgileFlyerSatellite? Satellite => satellite?.Target;
    public ushort NativeSlot { get; private set; }
    public override bool ControlsDoorIntroduction => true;
    public override bool OwnsWeaponCollisionPass => true;
    public override bool OwnsPlayerCollisionPass => true;
    public override OriginalGame SoundGame => OriginalGame.X2;
    public bool ControlsBackground => reserved;
    public bool BackgroundVisible => Control.Phase >= Phase.Descending && !HideDefeatBody;
    public (int Red, int Green, int Blue) BackgroundAddition =>
        Control.Flash > 0 && (ILogicClockSource.GetTick(this) & 2) != 0 ? (31, 31, 31) :
        Control.Action == AgileFlyerAction.Charge ? (Control.Brightness, 0, 0) :
        (Control.Brightness, Control.Brightness, Control.Brightness);
    public bool UpperBackgroundOverTerrain => BackgroundVisible;
    // Mode 1 resolves OBJ2 first. Opaque high BG2 cells hide those
    // winners, including the two extended arms, but leave OBJ3 above.
    public bool UpperBackgroundOverActors => BackgroundVisible;
    public bool RepeatHorizontally => false;
    public Vector BackgroundCameraPosition =>
        AgileFlyerArt.Pivot + Engine.Camera.LeftTop.RoundToFloor() - PixelOrigin;
    public bool CameraShakeActive => shakeX.Active || shakeY.Active;
    public Vector CameraShakeOffset => new(shakeX.Offset, shakeY.Offset);

    [Precache]
    internal static void Precache()
    {
        AgileFlyerArt.Precache(Engine);
        Engine.PrecacheEntityAssets<AgileFlyerArm>();
        Engine.PrecacheEntityAssets<AgileFlyerShot>();
        Engine.PrecacheEntityAssets<AgileFlyerSatellite>();
        Engine.PrecacheEntityAssets<AgileFlyerBurst>();
        Engine.PrecacheNativeSoundContext(OriginalGame.X2);
        Engine.PrecacheNativeSoundContext(OriginalGame.X2, "Overlay-62");
        Engine.PrecacheNativeMusic(OriginalGame.X2, 0x26, 0x1B);
        X2FortressDialogue.Precache(Engine);
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        DefaultDirection = Direction.LEFT;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Control = new();
        shakeX = new();
        shakeY = new();
        reserved = false;
        NativeSlot = 0;
        room = previous = Box.EMPTY_BOX;
        left = right = null;
        satellite = null;
        dialogue = null;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        Visible = Animating = HealthHUD.Visible = false;
        HitResponse = HitResponse.IGNORE;
        ContactDamage = 0;
    }

    private void PinCamera()
    {
        room = new Box(3072, Control.Top, Engine.Camera.Width, Engine.Camera.Height);
        X2BossRoom.SetRoom(room);
    }

    private bool LinkArm(ref EntityReference<AgileFlyerArm>? link, bool mirrored)
    {
        if (link?.Target is not { } arm)
        {
            if (!Engine.Entities.TryCreate<AgileFlyerArm>(out link)) return false;
            arm = link.Target;
            arm.Attach(this, mirrored);
            arm.Spawn();
        }
        return arm.Reserve();
    }

    private bool LaunchSatellite()
    {
        if (!Engine.Entities.TryCreate<AgileFlyerSatellite>(out var created)) return false;
        var task = created.Target;
        if (!task.Reserve(this))
        {
            // Entity.Kill ignores dormant instances. Cancel the pending
            // spawn before the first actor visit so no factory entry leaks.
            task.Spawn();
            task.Kill();
            return false;
        }
        satellite = created;
        task.Spawn();
        return true;
    }

    internal void PlayCue(byte command) => Engine.PlayNativeSound(SoundGame, command, "Agile Flyer",
        GetType().FullName, command >= 0x70 ? "Overlay-62" : "Common", channelIndex: command == 0x15 ? 0 : null);

    internal void Impact(bool vertical)
    {
        // $08:DF87 and $08:DFA9 use independent axes, both X=3, Y=1.
        (vertical ? shakeY : shakeX).Begin(30, 3, 1);
        PlayCue(vertical ? (byte)0x34 : (byte)0x22);
    }

    internal void StartShock() => shakeX.Begin(60, 3, 1);

    private void Publish()
    {
        PlaceWithoutCollision((FixedSingle.FromSubpixels(Control.X256), Control.Y + yFraction));
        Velocity = (FixedSingle.FromSubpixels(Control.VelocityX), 0);
    }

    protected override void OnThink()
    {
        bool shared = X2Dying;
        base.OnThink();
        shakeX.Advance();
        shakeY.Advance();
        if (shared)
        {
            if (!X2Dying) KillOnNextFrame();
            return;
        }
        if (Engine.Player is not { Alive: true, Dying: false } player) return;
        if (Control.Phase < Phase.Active)
        {
            Intro(player);
            return;
        }
        if (Control.Phase == Phase.Active)
            Fight(player);
        else
            Defeat();

        if (Control.Phase is Phase.Defeat or Phase.Dialogue) return;
        LeftArm?.Visit(this, player);
        RightArm?.Visit(this, player);
        Satellite?.Visit(this, player);
    }

    private void Intro(Player player)
    {
        var phase = Control.Phase;
        if (!reserved)
        {
            if (!X2FortressSlots.ReserveActor(Engine, this, out var slot)) return;
            reserved = true;
            NativeSlot = slot.Address;
            var fraction = slot.ApplyFractions(Vector.NULL_VECTOR);
            Control.InitializeFraction(fraction.X.RawValue >> 8);
            yFraction = fraction.Y;
            previous = X2BossRoom.Requested;
            PinCamera();
            player.InputLocked = player.Invincible = true;
            if (Consts.ENABLE_OST) Engine.PlayNativeMusic(SoundGame, 0x26);
        }
        if (phase == Phase.Linking && (!LinkArm(ref left, false) || !LinkArm(ref right, true)))
            return;
        Control.Intro((ILogicClockSource.GetTick(this) & 1) != 0);
        Publish();
        if (Control.Phase == Phase.Filling)
        {
            HealthHUD.Visible = true;
            if (Control.Health > Health)
            {
                InitializeHealth(Control.Health);
                PlayCue(0x15);
            }
        }
        else if (Control.Phase == Phase.Active)
        {
            if (Consts.ENABLE_OST) Engine.PlayNativeMusic(SoundGame, 0x1B);
            HitResponse = HitResponse.ACCEPT;
            ContactDamage = 4;
            OnStartBattle();
        }
    }

    private void Fight(Player player)
    {
        if (Control.Y - player.Origin.Y.Floor() >= 128)
            player.Origin += (0, Control.Y - 128 - player.Origin.Y.Floor());
        int previousTop = Control.Top;
        Control.Advance(player.Origin.X.Floor(), MagnaCentipede.Draw, LaunchSatellite,
            route => AgileFlyerShot.Launch(this, 6, PixelOrigin, false, route),
            (selector, x, y) => AgileFlyerArt.Patch(Engine, selector, x, y),
            () => Impact(false), MagnaCentipede.MaterialAt);
        if (Control.Top != previousTop) PinCamera();
        Publish();
        var target = player.MountedVehicle ?? player;
        if (IntersectsHitboxes(target)) Hurt(target, ContactDamage);
        SnesObjectPoolController.FirstX2PlayerWeapon(this, includeOtherWeapons: true)?.Hit(this);
        if (Health < Control.Health) PlayCue(0x21);
        Control.FinishContact(Health.Floor());
        if (Control.Phase == Phase.Defeat) Die();
    }

    // $15:F4C0..F4FE precedes the shared $2A:BFCB opening. The first
    // side acknowledgement is sufficient, even when the other side still
    // owns a visible retirement burst.
    private void Defeat()
    {
        var phase = Control.Phase;
        if (phase == Phase.Defeat && Control.Timer == 0)
            Engine.FreezeSprites(30, this);
        Control.Defeat(X2FortressDialogue.Open(dialogue));
        if (phase == Phase.Defeat && Control.Phase == Phase.Dialogue)
        {
            Engine.UnfreezeSprites();
            dialogue = X2FortressDialogue.Request(Engine, 0x38);
        }
        if (Control.Phase == Phase.Victory) BeginX2Opening();
    }

    public static byte Response(int receiver, int column)
    {
        if ((uint)column >= 38) return 0;
        return receiver switch
        {
            0 or 5 => WireSpongeContact.Response(receiver, column),
            0x1E => column switch
            {
                0 or 1 or 2 or 4 or 6 or 15 or 29 => 1,
                3 or 13 or 22 => 2,
                _ => 0x80
            },
            _ => throw new ArgumentOutOfRangeException(nameof(receiver))
        };
    }

    private byte? WeaponResponse(Sprite attacker) =>
        attacker is INativeWeaponAttack { WeaponGame: OriginalGame.X2, UsesOriginalWeaponDamage: true,
            NativeWeaponIndex: < 38 } weapon ? Response(Control.Receiver, weapon.NativeWeaponIndex) :
        Control.Receiver == 5 ? (byte)0 : Control.Receiver == 0 ? (byte)0x80 : null;

    // X2 receiver $1E, columns $00 and $06 both remove one HP.
    protected override bool DashPelletBonus => false;

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        if (IgnoreShots || Exploding || Control.Phase != Phase.Active) return false;
        byte? code = WeaponResponse(attacker);
        if (code is not (0 or 0x80)) return base.OnTakeDamage(attacker, ref damage);
        if (attacker is Weapon weapon)
        {
            if (code == 0x80)
            {
                weapon.ReflectionSoundGame = SoundGame;
                weapon.Reflect();
            }
            else NotifyBlockedWeapon(weapon);
        }
        damage = 0;
        return false;
    }

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage) =>
        damage > 0 && WeaponResponse(attacker) is byte value ? value : base.GetWeaponDamage(attacker, damage);

    public override bool PlayNativeDamageSound(Sprite attacker, FixedSingle damage) => true;
    protected override void OnDamaged(Sprite attacker, FixedSingle damage) { }
    protected override void OnDying() { }
    protected override void OnPlayBossBattleOST() { }
    protected override void DoPhysics() { }
    protected override bool OnBreak() => false;
    protected override Box GetHitbox() => new(-40, -20, 80, 40);
    protected override Box GetCollisionBox() => GetHitbox();

    protected override void OnDeath()
    {
        LeftArm?.Kill();
        RightArm?.Kill();
        Satellite?.Kill();
        foreach (var shot in Engine.Entities.OfType<AgileFlyerShot>().Where(s => s.Owner == this).ToArray())
            shot.Kill();
        dialogue?.Target?.Kill();
        if (room != Box.EMPTY_BOX && previous != Box.EMPTY_BOX &&
            X2BossRoom.Requested == room)
            X2BossRoom.SetRoom(previous);
        if (Control.Phase < Phase.Active) X2BossRoom.CancelEntry(this);
        reserved = false;
        base.OnDeath();
    }
}
