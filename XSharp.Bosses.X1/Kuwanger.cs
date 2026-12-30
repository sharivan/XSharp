using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Engine.Levels;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Body = XSharp.Bosses.X1.BoomerKuwangerControl;
using Contact = XSharp.Bosses.X1.KuwangerContact;
using Phase = XSharp.Bosses.X1.KuwangerPhase;
using Signal = XSharp.Bosses.X1.KuwangerEvent;

namespace XSharp.Bosses.X1;

public sealed class Kuwanger : Boss
{
    public bool Fortress { get; set; }
    public override OriginalGame SoundGame => OriginalGame.X1;
    public override bool ControlsDoorIntroduction => true;
    public override bool OwnsWeaponCollisionPass => true;
    protected override bool IsX1Maverick => true;

    // $87:8A8B admits the placed actor. $84:AAD3 skips the cleared-stage
    // lookup in a fortress. The horizontal door scroll can finish at different
    // heights after the shaft, while the event stays in the same scene.
    public override bool IsDoorRematchAt(Vector cameraLeftTop) =>
        Fortress && Control.Phase == Phase.Admission && cameraLeftTop.X.Floor() == Control.X - 128 &&
        cameraLeftTop.Y.Floor() / Consts.SCENE_SIZE == Control.Y / Consts.SCENE_SIZE;

    internal Body Control { get; private set; } = new(0, 0);
    private KuwangerCapture capture = new();
    private (int Amount, bool Right, bool Extended)? pending;
    private bool admitted;

    [Precache]
    internal static void Precache()
    {
        KuwangerAtlas.Precache(Engine);
        Engine.PrecacheEntityAssets<KuwangerShot>();
        Engine.PrecacheEntityAssets<X1BossSmoke>();
        Engine.PrecacheNativeSoundContext(OriginalGame.X1);
        Engine.PrecacheNativeMusic(OriginalGame.X1, 0x2E, 0x1E);
        if (Engine.CurrentStage == 9)
        {
            Engine.PrecacheEntityAssets<X1FortressMusicReturn>();
            Engine.PrecacheNativeMusic(OriginalGame.X1, 0x1A);
        }
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpawnFacedToPlayer = false;
        SpriteSheetName = PaletteName = KuwangerAtlas.Sheet;
        SetAnimationNames("Body");
        InitialAnimationName = "Body";
    }

    protected override void OnSpawn()
    {
        PaletteName = KuwangerAtlas.Sheet;
        base.OnSpawn();
        Control = new(Origin.X.Floor(), Origin.Y.Floor());
        capture = new();
        admitted = !Fortress;
        pending = null;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        Visible = Animating = HealthHUD.Visible = false;
        HitResponse = HitResponse.IGNORE;
        ContactDamage = 0;
    }

    protected override void DoPhysics() { }
    protected override void OnPlayBossBattleOST() { }
    protected override Box GetHitbox() => Contact.Hitbox;
    protected override Box GetCollisionBox() => Contact.CollisionBox;

    internal static Vector FromQ8(int horizontal, int vertical) =>
        new(FixedSingle.FromRawValue(horizontal << 8), FixedSingle.FromRawValue(vertical << 8));

    internal static CollisionData MaterialAt(int x, int y) =>
        Engine.World.ForegroundLayout.GetMapFrom(new Vector(x, y) + Consts.WORLD_OFFSET)?.CollisionData ?? CollisionData.NONE;

    internal void PlayCue(byte command) => Engine.PlayNativeSound(SoundGame, command, "Boomer Kuwanger",
        GetType().FullName, "Common", channelIndex: command == 0x0C ? 0 : null);

    internal void ShakeCeiling() => Engine.BeginBeeBladerImpactShake(landing: false);

    protected override void OnX1DefeatBody(bool holding, bool submit)
    {
        // $87:909D gates the pose tick on $1F15, before the phase-$14 test.
        if (holding || Control?.Phase != Phase.Defeat) return;
        Control.Advance(default, Engine.RNG.NextValue);
        if (!submit) return;
        SetCurrentAnimationByName("Body", KuwangerAnimation.Pose(Control.Animation, Control.AnimationAge));
        Animating = false;
    }

    protected override void OnThink()
    {
        bool dying = Exploding;
        base.OnThink();
        if (dying)
        {
            if (!Exploding)
            {
                Control.Advance(default(KuwangerInput) with { DefeatFinished = true }, Engine.RNG.NextValue);
                if (Fortress && Consts.ENABLE_OST)
                    X1FortressMusicReturn.Start();
                KillOnNextFrame();
            }
            return;
        }

        var player = Engine.Player;
        if (player is not { Alive: true } || player.Dying) return;
        var camera = Engine.Camera.LeftTop;
        if (!admitted)
        {
            if (player.CrossingBossDoor || player.PlayerSpawning || player.InputLocked ||
                !IsDoorRematchAt(camera) || Engine.Boss != this && !TryBeginPlacedEncounter(true)) return;
            admitted = true;
        }
        var before = Control.Phase;
        bool cleared = before == Phase.Admission && Control.Timer == 60 && !Fortress &&
            Engine.GameManager?.Context is CampaignContext campaign &&
            (campaign.DefeatedMavericks.TryGetValue(SoundGame, out var stages) && stages.Contains(7) ||
             Engine.HasNativeStageExitWeapon(SoundGame, 7));
        var input = new KuwangerInput(player.Origin.X.Floor(), player.Origin.Y.Floor(),
            camera.X.Floor(), OddFrame: (Engine.FrameCounter & 1) != 0,
            WallX: Contact.WallX(Control, MaterialAt), Cleared: cleared, Fortress: Fortress,
            HornSlotFree: before != Phase.Throw || Control.AnimationAge != 37 || KuwangerShot.HornSlotFree,
            CanHitHidden: Engine.SelectedSpecialWeapon?.Id == "homing_torpedo");
        var events = Control.Advance(capture.Prepare(this, player, input), Engine.RNG.NextValue, ResolveWeapons);
        if ((events & Signal.SkipClearedRoom) != 0)
        {
            EndPlacedIntroduction();
            NotifyDefeated();
            KillOnNextFrame();
            return;
        }
        if ((events & Signal.LockPlayer) != 0)
        {
            player.InputLocked = player.Invincible = true;
            player.StopMoving();
            if (Consts.ENABLE_OST) Engine.PlayNativeMusic(SoundGame, 0x2E);
        }
        if (Control.Phase <= Phase.Arrival) return;
        if (Health != Control.Health) InitializeHealth(Control.Health);
        if ((events & Signal.ChargeHealth) != 0)
        {
            HealthHUD.Visible = true;
            PlayCue(0x0C);
        }
        if ((events & Signal.UnlockPlayer) != 0)
        {
            if (Consts.ENABLE_OST) Engine.PlayNativeMusic(SoundGame, 0x1E);
            OnStartBattle();
        }
        if (before == Phase.StartDash) PlayCue(0x53);
        if (before == Phase.StartWarp || before == Phase.Warp && Control.Phase == Phase.FadeIn) PlayCue(0x50);
        if ((events & Signal.Hit) != 0) PlayCue(0x13);

        SyncPosition();
        SetCurrentAnimationByName("Body", KuwangerAnimation.Pose(Control.Animation, Control.AnimationAge));
        Animating = false;
        // $87:8CC5 submits the terminal pose before the normal flicker test.
        Visible = (Control.Flicker & 1) == 0 || UseX1DefeatSequence && (events & Signal.StartDefeat) != 0;
        PaletteName = Control.Invulnerability > 0 && (Control.Invulnerability & 3) == 0
            ? "flashingPalette" : KuwangerAtlas.Sheet;
        HitResponse = Control.Phase >= Phase.StartDash && (!Control.Hidden || input.CanHitHidden)
            ? HitResponse.ACCEPT : HitResponse.IGNORE;
        KuwangerShot.Handle(this, events);
        if ((events & Signal.StartDefeat) != 0)
        {
            ClearChildren();
            Die();
            return;
        }
        capture.Handle(this, player, events);
        ContactDamage = Control.CanTouch ? Body.ContactDamage : 0;
        if (ContactDamage > 0 && !player.IsCaptured && (events & (Signal.GrabPlayer | Signal.CeilingHit)) == 0)
        {
            var target = player.MountedVehicle ?? player;
            if (IntersectsHitboxes(target)) Hurt(target, ContactDamage);
        }
    }

    private void SyncPosition()
    {
        PlaceWithoutCollision(new Vector(Control.X, Control.Y));
        Direction = Control.FacingRight ? Direction.RIGHT : Direction.LEFT;
        Velocity = FromQ8(Control.Horizontal, -Control.Upward);
    }

    private KuwangerInput ResolveWeapons(KuwangerInput input)
    {
        SyncPosition();
        HitResponse = HitResponse.ACCEPT;
        if (pending == null) CheckOriginalWeapons();
        if (pending is not { } hit) return input;
        pending = null;
        return input with { Damage = hit.Amount, HitFromRight = hit.Right, ExtendedHurt = hit.Extended };
    }

    public override bool PlayNativeDamageSound(Sprite attacker, FixedSingle damage) => true;

    private static int Column(Sprite attacker) =>
        attacker is INativeWeaponAttack { WeaponGame: OriginalGame.X1, UsesOriginalWeaponDamage: true,
            NativeWeaponIndex: < Contact.ColumnCount } native ? native.NativeWeaponIndex : -1;

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        if (Exploding || IgnoreShots || Control.Phase <= Phase.Ready || pending != null) return false;
        if (Control.Invulnerability > 0 && Contact.Response(5, Column(attacker)) == 0)
        {
            if (attacker is Weapon shot) NotifyBlockedWeapon(shot);
            damage = 0;
            return false;
        }
        return base.OnTakeDamage(attacker, ref damage);
    }

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage) =>
        damage > 0 && Column(attacker) is >= 0 and var column
            ? Contact.Response(Control.Invulnerability == 0 ? 13 : 5, column)
            : base.GetWeaponDamage(attacker, damage);

    protected override void OnDamaged(Sprite attacker, FixedSingle damage)
    {
        if (damage <= 0) return;
        int column = Column(attacker);
        pending = (column == 0x1B ? 127 : Control.Health - Health.Floor(),
            Contact.FromRight(attacker.Velocity.X.RawValue, attacker.Origin.X.Floor(), Control.X),
            Contact.ExtendedHurt(column));
    }

    protected override bool OnBreak() => false;

    private void ClearChildren()
    {
        capture.Clear(this, Engine.Player);
        KuwangerShot.Clear(this);
    }

    protected override void OnDeath()
    {
        ClearChildren();
        base.OnDeath();
    }
}
