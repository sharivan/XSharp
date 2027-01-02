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
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Enemies.Common.Native;
using XSharp.Gameplay.X1;
using XSharp.Enemies.X1;
using static XSharp.Bosses.X1.LaunchOctopusControl;

namespace XSharp.Bosses.X1;

public sealed class Octopus : Boss, LaunchOctopusControl.IFrame
{
    public bool Fortress { get; set; }
    public override OriginalGame SoundGame => OriginalGame.X1;
    public override bool ControlsDoorIntroduction => true;
    public override bool OwnsWeaponCollisionPass => true;
    protected override bool IsX1Maverick => true;
    protected override byte? OriginalObjectQueue => 4;
    public override bool IsDoorRematchAt(Vector cameraLeftTop) => Fortress && Control?.State == Phase.Admission &&
        cameraLeftTop == Origin.RoundToFloor() - new Vector(192, 0);

    internal LaunchOctopusControl Control { get; private set; }
    internal byte Pose => animation.Frame;
    private NativeSpriteAnimation animation = new(), saved;
    private byte? pending;
    private int customDamage;
    private Keys previousKeys;
    private bool fired;

    [Precache]
    internal static void Precache()
    {
        OctopusAtlas.Precache(Engine);
        Engine.PrecacheEntityAssets<OctopusShot>();
        Engine.PrecacheEntityAssets<OctopusFragment>();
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
        SpriteSheetName = PaletteName = OctopusAtlas.Sheet;
        SetAnimationNames("Body");
        InitialAnimationName = "Body";
    }

    protected override void OnSpawn()
    {
        PaletteName = OctopusAtlas.Sheet;
        base.OnSpawn();
        Control = new((ushort)Origin.X.Floor(), (ushort)Origin.Y.Floor());
        animation = new();
        saved = null;
        previousKeys = Keys.NONE;
        pending = null;
        customDamage = 0;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        Visible = Animating = HealthHUD.Visible = false;
        HitResponse = HitResponse.IGNORE;
        ContactDamage = 4;
    }

    protected override void DoPhysics() { }
    protected override void OnPlayBossBattleOST() { }
    protected override Box GetHitbox() => new(Vector.NULL_VECTOR, (-12, -22), (12, 16));
    protected override Box GetCollisionBox() => new(Vector.NULL_VECTOR, (-12, -20),
        (12, Control?.ExtendedCollider == true ? 42 : 26));

    internal void PlayCue(byte command) => Engine.PlayNativeSound(SoundGame, command, "Launch Octopus",
        GetType().FullName, "Common", channelIndex: command == 0x0C ? 0 : null);

    internal static Vector Offset(int x, int y) =>
        new(FixedSingle.FromRawValue(x << 8), FixedSingle.FromRawValue(y << 8));

    // $81:C7AB writes only the integer words at $0BAD and $0BB0.
    // The player keeps both fractions, even on the final hold before release.
    internal static Vector HeldPosition(Vector player, ushort x, ushort y) =>
        new Vector(x, y + 32) + (player - player.RoundToFloor());

    protected override void OnX1DefeatBody(bool holding, bool submit)
    {
        // $81:C9E3 skips only the clock during the restricted pass.
        if (holding || Control?.State != Phase.Defeat) return;
        var effects = Control.Advance(new(0, Defeat: new(false, true, submit)) { Frame = this });
        if ((effects & Effects.Draw) == 0) return;
        SetCurrentAnimationByName("Body", Pose);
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
                Control.Advance(new(0, Defeat: new(true, false, false)));
                if (Fortress && Consts.ENABLE_OST) X1FortressMusicReturn.Start(0x1C);
                KillOnNextFrame();
            }
            return;
        }

        var player = Engine.Player;
        if (player is not { Alive: true } || Fortress && Engine.Boss != this) return;
        bool cleared = !Fortress && Control.State == Phase.Admission && Control.Step == 0 &&
            Engine.GameManager?.Context is CampaignContext campaign &&
            (campaign.DefeatedMavericks.TryGetValue(SoundGame, out var stages) && stages.Contains(1) ||
             Engine.HasNativeStageExitWeapon(SoundGame, 1));
        int hp = Control.Health;
        var pressed = player.PhysicalKeys & ~previousKeys & ~Keys.START;
        previousKeys = player.PhysicalKeys;
        bool cancel = player.CaptureOwner != this || player.GodMode || player.NoClip || player.Dying;
        var input = new Input((ushort)player.Origin.X.Floor(), (ushort)player.Origin.Y.Floor(),
            (byte)player.Health.Floor(), EscapeInput: pressed != 0, AlreadyCleared: cleared,
            Rematch: Fortress, CancelCapture: cancel) { Frame = this };
        // Hold at the position before the release lift, including the final drain update.
        if (Control.DrainClock != 0 && !cancel)
            player.SetCapturedPose(this, HeldPosition(player.Origin, Control.X, Control.Y), false, false);

        fired = false;
        var effects = Control.Advance(input, Probe, Allocate);
        if (fired) PlayCue(0x1E);
        if (Control.State == Phase.Removed)
        {
            EndPlacedIntroduction();
            NotifyDefeated();
            KillOnNextFrame();
            return;
        }
        if ((effects & Effects.LockPlayer) != 0)
        {
            player.InputLocked = player.Invincible = true;
            player.StopMoving();
            if (Consts.ENABLE_OST) Engine.PlayNativeMusic(SoundGame, 0x2E);
        }
        if ((effects & Effects.Draw) == 0) return;
        // The combat receiver already synchronized the collider before the weapon scan.
        if (Control.State == Phase.Entrance || (effects & Effects.UnlockPlayer) != 0) SyncMotion();
        if ((effects & Effects.FillHealth) != 0)
        {
            HealthHUD.Visible = true;
            PlayCue(0x0C);
        }
        if ((effects & Effects.UnlockPlayer) != 0)
        {
            if (Consts.ENABLE_OST) Engine.PlayNativeMusic(SoundGame, 0x1E);
            OnStartBattle();
        }

        if ((effects & Effects.LoseArms) != 0) saved = null;
        if ((effects & Effects.ResumeAnimation) != 0 && saved != null)
        {
            animation = saved;
            saved = null;
        }
        Visible = true;
        SetCurrentAnimationByName("Body", Pose);
        Animating = false;
        PaletteName = (effects & Effects.HidePalette) != 0 ? "flashingPalette" :
            Control.Selector != 9 ? OctopusAtlas.Sheet : (animation.Flags & 127) switch
            {
                1 => OctopusAtlas.Drain1, 2 => OctopusAtlas.Drain2, _ => OctopusAtlas.Sheet
            };

        if ((effects & Effects.Capture) != 0 && player.TryCapture(this))
            player.ShowCapturedHurtPose(this);
        if ((effects & Effects.DrainOne) != 0 && player.DamageCaptured(this, 1)) PlayCue(0x4F);
        if (Health != Control.Health) InitializeHealth(Control.Health);
        if (Control.Health < hp && ((effects & Effects.SaveAnimation) != 0 || (effects & Effects.StartDefeat) != 0))
            PlayCue(0x13);
        if ((effects & (Effects.Release | Effects.FinishingHit | Effects.StartDefeat)) != 0)
            player.ReleaseCaptureIntoFall(this);
        if ((effects & Effects.StartDefeat) != 0)
        {
            Die();
            return;
        }
        if ((effects & Effects.FinishingHit) != 0) Hurt(player, 2);
        else if ((effects & (Effects.CheckContact | Effects.Release)) == Effects.CheckContact && !player.NoClip)
        {
            var target = player.MountedVehicle ?? player;
            if (IntersectsHitboxes(target)) Hurt(target, ContactDamage);
        }
    }

    private bool Allocate(Child child)
    {
        if (child.Kind == ChildKind.ArmFragment) return OctopusFragment.Emit(this, child.Index);
        if (child.Kind == ChildKind.HomingMissile && child.Index == 3) PlayCue(0x1E);
        if (!OctopusShot.Launch(this, child)) return false;
        fired |= child.Kind == ChildKind.Torpedo;
        return true;
    }

    private void SyncMotion()
    {
        Direction = Control.Right ? Direction.RIGHT : Direction.LEFT;
        PlaceWithoutCollision(Offset(Control.XSubpixels, Control.YSubpixels));
        Velocity = Offset(Control.Horizontal, -Control.Upward);
    }

    private Terrain Probe(LaunchOctopusControl body)
    {
        var t = X1EnemyTerrain.Resolve(Offset(body.XSubpixels, body.YSubpixels),
            (ushort)Origin.X.Floor(), (ushort)Origin.Y.Floor(), body.Upward, 0, 255, body.Right,
            body.ExtendedCollider ? new(0, 11, 12, 31, 6) : new(0, 3, 12, 23, 6),
            p => (byte)(Engine.World.ForegroundLayout.GetMapFrom(new Vector(p.X, p.Y) + Consts.WORLD_OFFSET)
                ?.CollisionData ?? CollisionData.NONE));
        return new((t.Contact & 4) != 0, (t.Contact & 8) != 0, t.Origin.X.RawValue >> 8, t.Origin.Y.RawValue >> 8);
    }

    byte IFrame.RandomByte() => (byte)Engine.RNG.NextAccumulatorValue();

    void IFrame.Select(byte selector, bool save)
    {
        if (save)
        {
            saved = animation;
            animation = new();
        }
        animation.Set(OctopusAtlas.Scripts, selector, OctopusAtlas.Read);
    }

    Input IFrame.Animate(Input input)
    {
        bool entered = animation.Remaining == 1;
        animation.Advance(0xAF0000, OctopusAtlas.Read);
        return input with { Marker = animation.Flags, NewPose = entered };
    }

    bool IFrame.CanCapture()
    {
        SyncMotion();
        var player = Engine.Player;
        return player.CanBeCapturedBy(this) && !player.IsDamageImmune && !player.TakingDamage && IntersectsHitboxes(player);
    }

    Input IFrame.AfterMotion(Input input)
    {
        SyncMotion();
        HitResponse = HitResponse.ACCEPT;
        if (pending == null && customDamage == 0 && !Engine.Player.Dying) CheckOriginalWeapons(stopAfterContact: true);
        var resolved = input with { WeaponIndex = pending, CustomDamage = customDamage };
        pending = null;
        customDamage = 0;
        return resolved;
    }

    public override bool PlayNativeDamageSound(Sprite attacker, FixedSingle damage) => true;

    private static byte? Column(Sprite attacker) =>
        attacker is INativeWeaponAttack { WeaponGame: OriginalGame.X1, UsesOriginalWeaponDamage: true,
            NativeWeaponIndex: < 30 } native ? native.NativeWeaponIndex : null;

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        if (Exploding || IgnoreShots || Control.State != Phase.Battle || pending != null || customDamage != 0) return false;
        var index = Column(attacker);
        if (Control.ExtendedCollider && index is not (27 or 28))
        {
            if (attacker is Weapon weapon)
            {
                weapon.ReflectionSoundGame = SoundGame;
                weapon.Reflect();
            }
            damage = 0;
            return false;
        }
        if (!Control.ExtendedCollider && Control.Recovery > 0 && index != 27)
        {
            if (attacker is Weapon shot) NotifyBlockedWeapon(shot);
            damage = 0;
            return false;
        }
        return base.OnTakeDamage(attacker, ref damage);
    }

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage) =>
        damage > 0 && Column(attacker) is byte column
            ? Control.WeaponDamage(column) : base.GetWeaponDamage(attacker, damage);

    protected override void OnDamaged(Sprite attacker, FixedSingle damage)
    {
        if (damage <= 0) return;
        pending = Column(attacker);
        if (!pending.HasValue) customDamage = Control.Health - Health.Floor();
    }

    protected override bool OnBreak() => false;

    protected override void OnDeath()
    {
        Engine.Player?.ReleaseCaptureIntoFall(this);
        base.OnDeath();
    }
}
