using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Engine.Levels;
using XSharp.Gameplay.X2;
using XSharp.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Body = XSharp.Bosses.X2.CrystalSnailControl;
using Phase = XSharp.Bosses.X2.CrystalSnailControl.Phase;
using Request = XSharp.Bosses.X2.CrystalSnailControl.Request;
using Contact = XSharp.Bosses.X2.CrystalSnailContact;

namespace XSharp.Bosses.X2;

public sealed class CrystalSnail : X2Maverick, ICrystalTimeSource, ICameraShakeSource, INativeRecoilContact
{
    // $08:D969 posts the reaction after the player pass. At equal
    // integer X the hit comes from the right, regardless of subpixels.
    OriginalGame INativeRecoilContact.RecoilGame => OriginalGame.X2;
    bool INativeRecoilContact.DefersPlayerRecoil => true;
    bool INativeRecoilContact.UsesPreTerrainContact(Player player) => true;

    public override byte RematchCheckpoint => 7;
    private const string Overlay = "Overlay-5F";
    private EntityReference<CrystalSnailShell>? shell;
    private CrystalSnailShellControl? virtualShell;
    private SteppedShakeControl shake = new();
    public Vector CameraShakeOffset => new(shake.Offset, 0);
    private bool grounded, wall, ceiling, flight;
    private bool armorPass, armorPush;
    private Body.Hit? pendingHit;

    public Body Control { get; private set; } = new();
    public CrystalSnailShell? DetachedShell => shell?.Target;
    public bool HoldNextPlayerPass { get; private set; }
    public X2CrystalHunterWarpControl? Distortion => Control.SlowTicks > 0 ?
        Engine.Entities.OfType<CrystalSnailShot>().FirstOrDefault(s =>
            s.Alive && !s.MarkedToRemove && s.Distortion?.Active == true)?.Distortion : null;
    protected override byte? OriginalObjectQueue => 2;
    public override bool ControlsDoorIntroduction => !FortressRoom;
    public override bool OwnsWeaponCollisionPass => true;
    public override OriginalGame SoundGame => OriginalGame.X2;

    [Precache]
    internal static void Precache()
    {
        CrystalSnailAtlas.Precache(Engine);
        Engine.PrecacheEntityAssets<CrystalSnailShot>();
        Engine.PrecacheEntityAssets<CrystalSnailShell>();
        Engine.PrecacheNativeSoundContext(OriginalGame.X2);
        Engine.PrecacheNativeSoundContext(OriginalGame.X2, Overlay);
        Engine.PrecacheNativeMusic(OriginalGame.X2, 0x27, 0x1A);
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpawnFacedToPlayer = false;
        SpriteSheetName = PaletteName = CrystalSnailAtlas.Sheet;
        if (SpriteSheet?.ContainsFrameSequence(CrystalSnailAtlas.Retained) == true)
            SetAnimationNames("Body", CrystalSnailAtlas.Retained);
        else
            SetAnimationNames("Body");
        InitialAnimationName = "Body";
    }

    protected override void OnSpawn()
    {
        PaletteName = CrystalSnailAtlas.Sheet;
        base.OnSpawn();
        Control = new();
        shake = new();
        shell = null;
        virtualShell = null;
        pendingHit = null;
        HoldNextPlayerPass = armorPush = armorPass = grounded = wall = ceiling = flight = false;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        Visible = Animating = HealthHUD.Visible = false;
        HitResponse = HitResponse.IGNORE;
        ContactDamage = 0;
    }

    protected override void DoPhysics() { }
    protected override void OnPlayBossBattleOST() { }
    protected override Box GetHitbox() => Contact.Hitbox(armorPass || Control.Sheltered, Control.Sheltered);
    protected override Box GetCollisionBox() => Contact.CollisionBox(Control);

    internal static Vector FromQ8(int horizontal, int vertical) =>
        new(FixedSingle.FromRawValue(horizontal << 8), FixedSingle.FromRawValue(vertical << 8));

    internal static CollisionData MaterialAt(int x, int y) =>
        Engine.World.ForegroundLayout.GetMapFrom(new Vector(x, y) + Consts.WORLD_OFFSET)
            ?.CollisionData ?? CollisionData.NONE;

    private static byte Draw() => (byte)Engine.RNG.NextValue();

    internal void PlayCue(byte command) => Engine.PlayNativeSound(SoundGame, command, "Crystal Snail",
        GetType().FullName, command >= 0x70 ? Overlay : "Common", channelIndex: command == 0x15 ? 0 : null);

    protected override void OnThink()
    {
        if (AwaitFortressAdmission()) return;
        bool dying = X2Dying;
        base.OnThink();
        if (dying)
        {
            if (!X2Dying)
            {
                Control.Advance(new(0, 0, 0, DefeatFinished: true), Draw);
                KillOnNextFrame();
            }
            return;
        }
        var player = Engine.Player;
        if (player == null) return;
        var camera = Engine.Camera.LeftTop;
        var before = Control.Position;
        var previous = Control.State;
        bool cleared = previous == Phase.Admission && Engine.GameManager?.Context is CampaignContext campaign &&
            (campaign.DefeatedMavericks.TryGetValue(SoundGame, out var stages) && stages.Contains(6) ||
             Engine.HasNativeStageExitWeapon(SoundGame, 6));
        bool fired = previous is Phase.Idle or Phase.Hide && Engine.Entities.OfType<Weapon>().Any(w =>
            w.Shooter == player && !w.MarkedToRemove && (w.Spawning || w.Alive && w.SpawnFrame == Engine.FrameCounter));
        byte clock = unchecked((byte)ILogicClockSource.GetTick(this));
        var input = new Body.Input((ushort)player.Origin.X.Floor(), (ushort)player.Origin.Y.Floor(),
            clock, grounded, wall, ceiling, WeaponSpawned: fired,
            ForceRush: player.CaptureOwner is CrystalSnailShot, Detached: DetachedShell?.Status ?? virtualShell?.Status,
            PlayerDown: !player.Alive || player.Dying || player.Health <= 0, AlreadyCleared: cleared,
            Rematch: FortressRoom, RoomBusy: Engine.X2ObjectGraphicsBusy,
            CameraX: (ushort)camera.X.Floor(), CameraY: (ushort)camera.Y.Floor());
        var actions = Control.Advance(input, Draw, ResolveContacts);
        bool Has(Request signal) => (actions.Requests & signal) != 0;

        HoldNextPlayerPass = Has(Request.SlowWorld) && !Has(Request.BeginDefeat);
        if (Has(Request.SkipCleared))
        {
            EndPlacedIntroduction();
            NotifyDefeated();
            KillOnNextFrame();
            return;
        }
        if (Has(Request.BeginRoom))
        {
            if (!FortressRoom) Engine.NotifyX2ObjectGraphicsRequest(8);
            player.InputLocked = player.Invincible = true;
            player.StopMoving();
            if (Consts.ENABLE_OST) Engine.PlayNativeMusic(SoundGame, 0x27);
        }

        if (Control.Animation < 0) return;
        if (Has(Request.SweepTerrain))
        {
            var result = CrystalSnailTerrain.Resolve(Control, before, MaterialAt, flight, previous);
            (grounded, wall, ceiling, flight) = (result.Grounded, result.Wall, result.Ceiling, result.Flight);
            Control.ApplyTerrain(result.Corrected);
        }
        if (Health != Control.Health) InitializeHealth(Control.Health);
        if (Control.State == Phase.Fill) HealthHUD.Visible = true;
        if (Has(Request.BeginFight))
        {
            if (Consts.ENABLE_OST) Engine.PlayNativeMusic(SoundGame, 0x1A);
            OnStartBattle();
        }
        SyncBody();
        if (Has(Request.WallImpact))
        {
            pendingHit = null;
            armorPush = false;
            shake.Begin(30, 3, 1);
        }
        shake.Advance();
        if (actions.Cue != 0) PlayCue(actions.Cue);
        if (actions.SecondCue != 0) PlayCue(actions.SecondCue);
        if (Has(Request.StartSlowTime)) PlayCue(0x44);
        if (Has(Request.SlowPulse)) PlayCue(0x45);
        if (Has(Request.SpawnShell))
        {
            shell = CrystalSnailShell.SpawnFor(this);
            if (shell is null) virtualShell = CrystalSnailShellControl.At(Control.Position, Control.Right);
        }
        if (Has(Request.RemoveShell)) RemoveShell();
        if (virtualShell != null)
            for (int cues = virtualShell.Advance(MaterialAt); cues > 0; cues--) PlayCue(0x73);
        CrystalSnailShot.Handle(this, actions);
        if (Has(Request.BeginDefeat))
        {
            ClearChildren();
            Die();
        }
    }

    private void SyncBody()
    {
        var position = Control.Position;
        PlaceWithoutCollision(FromQ8(position.X, position.Y));
        Direction = Control.Right ? Direction.RIGHT : Direction.LEFT;
        Velocity = Control.State == Phase.Defeat ? Vector.NULL_VECTOR : FromQ8(position.Horizontal, -position.Upward);
        ContactDamage = Control.State is >= Phase.Idle and < Phase.Defeat ? 4 : 0;
        HitResponse = ContactDamage == 0 ? HitResponse.IGNORE : HitResponse.ACCEPT;
        Visible = true;
        string body = CrystalSnailAtlas.HasRetainedTile(Engine, SpriteSheet, Control.DisplayPose)
            ? CrystalSnailAtlas.Retained : "Body";
        SetCurrentAnimationByName(body, Control.DisplayPose);
        var rotation = Control.ShellAnimation && !CrystalSnailShellPixels.Available(SpriteSheet)
            ? CrystalSnailAnimation.Rotation(Control.PublishedAngle) : 0;
        CurrentAnimation.Rotation = Control.Right ? -rotation : rotation;
        Animating = false;
        PaletteName = Control.State != Phase.Defeat && Control.HurtTicks > 0 && (ILogicClockSource.GetTick(this) & 2) != 0
            ? "flashingPalette" : CrystalSnailAtlas.Sheet;
    }

    protected override void RenderAnimation(IRenderTarget target, Animation animation)
    {
        if (Control.ShellAnimation)
            CrystalSnailShellPixels.Present(animation.SpriteSheet, animation.CurrentFrame, Control.DisplayedShell);
        base.RenderAnimation(target, animation);
    }

    private Body.Contact ResolveContacts()
    {
        // $07:B5E8 probes armor first. The facing bit changes only after the sweep.
        PlaceWithoutCollision(FromQ8(Control.Position.X, Control.Position.Y));
        if (!Control.Separated) TestReceiver(true);
        if (!Control.Sheltered) TestReceiver(false);
        var result = new Body.Contact(pendingHit, armorPush);
        pendingHit = null;
        armorPush = false;
        return result;
    }

    private void TestReceiver(bool armor)
    {
        armorPass = armor;
        var player = Engine.Player;
        var target = player.MountedVehicle ?? player;
        if (Contact.Overlaps(Control, armor, target.Hitbox, Direction == Direction.RIGHT))
            Hurt(target, Contact.Damage(armor, Control.Sheltered));
        if (pendingHit == null)
        {
            foreach (var entity in Engine.Entities)
            {
                if (entity is not Weapon { Alive: true, MarkedToRemove: false } shot ||
                    shot.Shooter != player || !shot.CanHit(this)) continue;
                shot.Hit(this);
                break;
            }
        }
        armorPass = false;
    }

    private static byte Column(Sprite attacker) =>
        attacker is INativeWeaponAttack { WeaponGame: OriginalGame.X2, UsesOriginalWeaponDamage: true,
            NativeWeaponIndex: < Contact.ColumnCount } native ? native.NativeWeaponIndex : byte.MaxValue;

    private byte? Response(Sprite attacker)
    {
        if (armorPass || Control.Sheltered) return Contact.Reflect;
        byte column = Column(attacker);
        return column < Contact.ColumnCount ? Contact.Response(Control.HurtTicks == 0 ? 7 : 5, column) :
            Control.HurtTicks > 0 ? (byte)0 : null;
    }

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        if (IgnoreShots || Exploding || pendingHit != null || Control.State < Phase.Idle) return false;
        byte? response = Response(attacker);
        if (response is not (0 or Contact.Reflect)) return base.OnTakeDamage(attacker, ref damage);
        if (response == Contact.Reflect && (armorPass || Control.Sheltered)) armorPush = true;
        if (attacker is Weapon weapon)
        {
            if (response == Contact.Reflect)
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
        damage > 0 && Response(attacker) is byte code ? code == Contact.Reflect ? 0 : code :
            base.GetWeaponDamage(attacker, damage);

    protected override void OnDamaged(Sprite attacker, FixedSingle damage)
    {
        if (damage > 0)
            pendingHit = new((byte)(Control.Health - Health.Floor()), Contact.DislodgesShell(Column(attacker)))
                { FacingRight = X2HitFacesRight(attacker) };
    }

    protected override bool OnBreak() => false;

    private void RemoveShell()
    {
        if (DetachedShell is { MarkedToRemove: false } active) active.Kill();
        shell = null;
        virtualShell = null;
    }

    private void ClearChildren()
    {
        HoldNextPlayerPass = false;
        RemoveShell();
        CrystalSnailShot.Clear(this);
    }

    protected override void OnDeath()
    {
        ClearChildren();
        base.OnDeath();
    }
}
