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
using XSharp.Enemies.Common.Native;
using XSharp.Gameplay.X1;
using XSharp.Gameplay.X2;
using XSharp.Enemies.X1;
using static XSharp.Bosses.X1.StingChameleonControl;

namespace XSharp.Bosses.X1;

public sealed class Chameleon : Boss, StingChameleonControl.IFrame, ICameraShakeSource, IX1ChameleonSubscreen
{
    public bool Fortress { get; set; }
    public override byte? OriginalObjectPalette => PaletteName == "flashingPalette" ? (byte)0 : (byte)5;
    public override OriginalGame SoundGame => OriginalGame.X1;
    public override bool ControlsDoorIntroduction => true;
    public override bool OwnsWeaponCollisionPass => true;
    protected override bool UseX1DefeatSequence => Engine.Player?.Physics is StrictMegaManXPhysicsProfile;
    public override bool IsDoorRematchAt(Vector cameraLeftTop) => Fortress && Control?.State == Phase.Admission &&
        cameraLeftTop == Origin - new Vector(208, 64);

    internal StingChameleonControl Control { get; private set; }
    internal byte Pose => animation.Frame;
    private NativeSpriteAnimation animation = new();
    private int selector = -1, ticks, shade;
    private byte pendingDamage;
    private bool cutter;
    private X1HorizontalShakeControl shake = new();
    public Vector CameraShakeOffset => new(shake.Offset, 0);

    // $88:8573..8588 removes BG2 from the main screen and selects
    // a separate authored copy of each room for the cloak.
    public bool ControlsBackground => Control is { State: > Phase.Admission and < Phase.Defeat };
    public bool BackgroundVisible => false;
    public bool RepeatHorizontally => false;
    public Vector BackgroundCameraPosition => new(0, Fortress ? 256 : 512);
    public bool UsesSubscreen => Control?.UsesSubscreen == true;
    public bool BlackPalette => shade == 0;
    public byte DistortionPhase => Control?.DistortionPhase ?? 0;

    [Precache]
    internal static void Precache()
    {
        ChameleonAtlas.Precache(Engine);
        Engine.PrecacheEntityAssets<ChameleonShot>();
        Engine.PrecacheEntityAssets<X1BossSmoke>();
        Engine.PrecacheNativeSoundContext(OriginalGame.X1);
        Engine.PrecacheNativeMusic(OriginalGame.X1, 0x2E, 0x1E);
        if (Engine.CurrentStage == 11)
        {
            Engine.PrecacheEntityAssets<X1FortressMusicReturn>();
            Engine.PrecacheNativeMusic(OriginalGame.X1, 0x1C);
        }
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpawnFacedToPlayer = false;
        SpriteSheetName = PaletteName = ChameleonAtlas.Sheet;
        SetAnimationNames("Body");
        InitialAnimationName = "Body";
    }

    protected override void OnSpawn()
    {
        PaletteName = ChameleonAtlas.Sheet;
        base.OnSpawn();
        Control = new(Origin.X.Floor(), Origin.Y.Floor());
        animation = new();
        shake = new();
        selector = -1;
        shade = pendingDamage = 0;
        cutter = false;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        Visible = Animating = HealthHUD.Visible = false;
        HitResponse = HitResponse.IGNORE;
        ContactDamage = 4;
    }

    protected override void DoPhysics() { }
    protected override void OnPlayBossBattleOST() { }
    protected override Box GetHitbox() => ChameleonContact.Body(Pose);
    protected override Box GetCollisionBox() => new(Vector.NULL_VECTOR, (-16, -29), (16, 17));

    private void PlayCue(byte command) => Engine.PlayNativeSound(SoundGame, command, "Sting Chameleon",
        GetType().FullName, "Common", channelIndex: command == 0x0C ? 0 : null);

    internal void SpikeCue(byte command)
    {
        shake.Begin(8, 3, 1);
        PlayCue(command);
    }

    internal static Vector Position(int x, int y) =>
        new(FixedSingle.FromRawValue(x << 8), FixedSingle.FromRawValue(y << 8));

    private Input ResolveMotion(Input input)
    {
        var state = Control.State;
        bool gravity = state is Phase.EntryFall or Phase.Fall or Phase.RainJump or Phase.VolleyJump or Phase.Recoil;
        if (!gravity && state != Phase.Pursuit && !(state == Phase.Diagonal && Control.Timer != 1))
            return input;
        short up = (short)(Control.Upward - (gravity ? Control.Gravity : 0));
        var moved = Position(Control.RawX + Control.Horizontal, Control.RawY - up);
        var t = X1EnemyTerrain.Resolve(moved, (ushort)Control.X, (ushort)Control.Y, up, 0, 255,
            Control.FacingRight, new(0, -6, 16, 23, 8),
            p => (byte)(Engine.World.ForegroundLayout.GetMapFrom(new Vector(p.X, p.Y) + Consts.WORLD_OFFSET)
                ?.CollisionData ?? CollisionData.NONE));
        return input with { Grounded = (t.Contact & 4) != 0, Blocked = t.Contact != 0,
            ResolvedX = t.Origin.X.RawValue >> 8, ResolvedY = t.Origin.Y.RawValue >> 8 };
    }

    protected override void OnX1DefeatBody(bool holding, bool submit)
    {
        // $88:8D20 checks the new step before $88:8D26 advances selector 21.
        if (!submit || Control?.State != Phase.Defeat) return;
        Control.Step(new(0, 0), RandomByte);
        SyncPose();
        SetCurrentAnimationByName("Body", Pose);
        Animating = false;
    }

    protected override void OnThink()
    {
        shake.Advance();
        bool dying = Exploding;
        base.OnThink();
        if (dying)
        {
            if (Exploding)
            {
                if (UseX1DefeatSequence) return;
                animation.Advance(0xAF0000, ChameleonAtlas.Read);
                SetCurrentAnimationByName("Body", Pose);
                Animating = false;
            }
            else
            {
                Control.Step(new(0, 0, DefeatComplete: true), RandomByte);
                if (Fortress && Consts.ENABLE_OST) X1FortressMusicReturn.Start(0x1C);
                KillOnNextFrame();
            }
            return;
        }

        var player = Engine.Player;
        if (player is not { Alive: true } || Fortress && Engine.Boss != this) return;
        var before = Control.State;
        bool cleared = !Fortress && before == Phase.Admission && Engine.GameManager?.Context is CampaignContext campaign &&
            (campaign.DefeatedMavericks.TryGetValue(SoundGame, out var stages) && stages.Contains(2) ||
             Engine.HasNativeStageExitWeapon(SoundGame, 2));
        var camera = Engine.Camera.LeftTop;
        var target = player.MountedVehicle ?? player;
        var box = target.Hitbox;
        var center = box.Center - player.Origin;
        bool odd = (Engine.FrameCounter & 1) != 0;
        int hp = Control.Health;
        var input = new Input(player.Origin.X.Floor(), player.Origin.Y.Floor(), camera.X.Floor(), camera.Y.Floor(),
            new PlayerBox(center.X.Floor(), center.Y.Floor(), box.Width.Floor() / 2, box.Height.Floor() / 2),
            OddFrame: odd, PlayerAlive: !player.Dying, AlreadyCleared: cleared, Refight: Fortress,
            FreeProjectileSlots: before is Phase.Rain or Phase.Volley ? ChameleonShot.Available() : 0);
        var result = Control.Step(ResolveMotion(input), RandomByte, this);
        var state = Control.State;
        if (state == Phase.Removed)
        {
            EndPlacedIntroduction();
            NotifyDefeated();
            KillOnNextFrame();
            return;
        }
        if (result.LockPlayer)
        {
            player.InputLocked = player.Invincible = true;
            player.StopMoving();
            if (Consts.ENABLE_OST) Engine.PlayNativeMusic(SoundGame, 0x2E);
        }
        if (state == Phase.Delay) return;
        if (state != before && state is Phase.Appear or Phase.CloakWait or Phase.RevealForVolley
            or Phase.RevealForTongue or Phase.RevealToFall) PlayCue(0x76);
        if (Control.ScriptTicks == 0 && state is Phase.GroundTongue or Phase.AirTongue)
            PlayCue(0x7C);
        if (before == Phase.ResumePose && state == Phase.Release && Consts.ENABLE_OST)
            Engine.PlayNativeMusic(SoundGame, 0x1E);
        if (result.ReleasePlayer) OnStartBattle();
        if (Health != Control.Health) InitializeHealth(Control.Health);
        if (Control.Health > hp)
        {
            HealthHUD.Visible = true;
            PlayCue(0x0C);
        }
        else if (Control.Health < hp) PlayCue(0x13);

        if (before < Phase.Choose || result.BeginDefeat) SyncMotion();
        if (before is Phase.RevealForVolley or Phase.RevealForTongue or Phase.RevealToFall ||
            before == Phase.Appear && odd) shade = System.Math.Min(31, shade + 1);
        if (before == Phase.Fade && odd) shade = System.Math.Max(0, shade - 1);
        // A black, opaque palette remains a mask for additive BG2.
        Visible = shade != 0 || UsesSubscreen;
        PaletteName = !result.BeginDefeat && Control.HitTimer > 0 && (Control.HitTimer & 3) == 0 && !Control.Hidden
            ? "flashingPalette" : ChameleonAtlas.Shade(shade, state == Phase.Fade);
        SetCurrentAnimationByName("Body", Pose);
        Animating = false;

        if (result.BeginDefeat)
        {
            Die();
            return;
        }
        if (result.BodyContact && !player.NoClip && X2BusterControl.Intersects(Hitbox, target.Hitbox))
            Hurt(target, ContactDamage);
    }

    private static byte RandomByte() => (byte)Engine.RNG.NextAccumulatorValue();

    private void SyncMotion()
    {
        Direction = Control.FacingRight ? Direction.RIGHT : Direction.LEFT;
        PlaceWithoutCollision(Position(Control.RawX, Control.RawY));
        Velocity = Position(Control.Horizontal, -Control.Upward);
        SyncPose();
    }

    private void SyncPose()
    {
        if (selector != Control.Script || ticks > Control.ScriptTicks)
        {
            selector = Control.Script;
            animation.Set(ChameleonAtlas.Scripts, selector, ChameleonAtlas.Read);
            ticks = 0;
        }
        while (ticks < Control.ScriptTicks)
        {
            animation.Advance(0xAF0000, ChameleonAtlas.Read);
            ticks++;
        }
    }

    Input IFrame.AfterMotion(in Input input, in Result result, bool checkWeapons)
    {
        SyncMotion();
        if (result.ShotAttempts > 0)
        {
            ChameleonShot.Emit(this, result.Shots);
            if (Control.State == Phase.Volley) PlayCue(0x79);
        }
        var player = Engine.Player;
        var target = player.MountedVehicle ?? player;
        if (result.TongueContact > 0 && !player.NoClip && X2BusterControl.Intersects(
            Origin + ChameleonContact.Tongue(Control.Airborne, result.TongueContact, Control.FacingRight), target.Hitbox))
            Hurt(target, ContactDamage);
        HitResponse = checkWeapons ? HitResponse.ACCEPT : HitResponse.IGNORE;
        if (checkWeapons && pendingDamage == 0 && !player.Dying) CheckOriginalWeapons(stopAfterContact: true);
        var resolved = input with { WeaponDamage = pendingDamage, BoomerangCutter = cutter, PlayerAlive = !player.Dying };
        pendingDamage = 0;
        cutter = false;
        return resolved;
    }

    public override bool PlayNativeDamageSound(Sprite attacker, FixedSingle damage) => true;

    private static int Column(Sprite attacker) =>
        attacker is INativeWeaponAttack { WeaponGame: OriginalGame.X1, UsesOriginalWeaponDamage: true,
            NativeWeaponIndex: < 30 } native ? native.NativeWeaponIndex : -1;

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        if (Exploding || IgnoreShots || Control.State < Phase.Choose || Control.Hidden || pendingDamage != 0) return false;
        if (Control.HitTimer > 0 && Column(attacker) != 0x1B)
        {
            if (attacker is Weapon shot) NotifyBlockedWeapon(shot);
            damage = 0;
            return false;
        }
        return base.OnTakeDamage(attacker, ref damage);
    }

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage) =>
        damage > 0 && Column(attacker) is >= 0 and var column
            ? ChameleonContact.Damage[column] : base.GetWeaponDamage(attacker, damage);

    protected override void OnDamaged(Sprite attacker, FixedSingle damage)
    {
        if (damage <= 0) return;
        int column = Column(attacker);
        cutter = column is 0x0D or 0x16;
        pendingDamage = (byte)(column == 0x1B ? 127 : Control.Health - Health.Floor());
    }

    protected override bool OnBreak() => false;
}
