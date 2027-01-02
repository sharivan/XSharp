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
using Body = XSharp.Bosses.X1.SparkMandrillControl;
using Contact = XSharp.Bosses.X1.MandrillContact;
using Phase = XSharp.Bosses.X1.SparkMandrillState;

namespace XSharp.Bosses.X1;

public sealed class Mandrill : Boss, IMandrillFrame, ICameraShakeSource, IX1DefeatRows
{
    public bool Fortress { get; set; }
    protected override byte? OriginalObjectQueue => 4;
    public override OriginalGame SoundGame => OriginalGame.X1;
    public override bool ControlsDoorIntroduction => true;
    public override bool FadeBackdropWithBackground => base.FadeBackdropWithBackground || Control.State is Phase.FadeIn or Phase.Reveal;
    public override bool OwnsWeaponCollisionPass => true;
    protected override bool IsX1Maverick => true;
    protected override bool UsesX1DefeatBody => true;

    // Assembly $91, image 5. Count even transparent OBJ columns.
    // The coordinates are relative to the held body, in output rows.
    int IX1DefeatRows.TileCount(int y) => Pose != 5 ? 0 : (y - PixelOrigin.Y.Floor()) switch
    {
        < -44 => 0, < -36 => 1, < -35 => 2, < -32 => 3,
        < -31 => 6, < -28 => 8, < -27 => 6, < -23 => 5,
        < -19 => 6, < -18 => 9, < -15 => 11, < -3 => 10,
        < -2 => 9, < -1 => 10, < 0 => 12, < 1 => 13,
        < 5 => 11, < 6 => 9, < 7 => 6, < 8 => 8, < 31 => 4, _ => 0
    };

    // Door coordinates are words. The reused enemy slot can retain a
    // fraction on either axis without changing the placement's room.
    public override bool IsDoorRematchAt(Vector cameraLeftTop) => Fortress && Control.State == Phase.Admission &&
        cameraLeftTop == Origin.RoundToFloor() - new Vector(208, 72);

    internal Body Control { get; private set; } = new();
    internal byte Pose => animation.Frame;
    private NativeSpriteAnimation animation = new();
    private X1HorizontalShakeControl horizontal = new(), vertical = new();
    public Vector CameraShakeOffset => new(horizontal.Offset, vertical.Offset);
    private int lastProbeX;
    private byte pendingDamage, pendingColumn;
    private bool illuminated;

    [Precache]
    internal static void Precache()
    {
        MandrillAtlas.Precache(Engine);
        Engine.PrecacheEntityAssets<MandrillShot>();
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
        SpriteSheetName = PaletteName = MandrillAtlas.Sheet;
        SetAnimationNames("Body");
        InitialAnimationName = "Body";
    }

    protected override void OnSpawn()
    {
        PaletteName = MandrillAtlas.Sheet;
        base.OnSpawn();
        Control = new(Fortress ? SparkMandrillEncounter.FortressRefight : SparkMandrillEncounter.PowerPlant,
            Origin.X.RawValue >> 8, Origin.Y.RawValue >> 8);
        animation = new();
        horizontal = new();
        vertical = new();
        lastProbeX = pendingDamage = pendingColumn = 0;
        illuminated = false;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        Visible = Animating = HealthHUD.Visible = false;
        HitResponse = HitResponse.IGNORE;
        ContactDamage = 0;
    }

    protected override void DoPhysics() { }
    protected override void OnPlayBossBattleOST() { }
    protected override Box GetHitbox() => Contact.Body(Pose);
    protected override Box GetCollisionBox() => Contact.Rectangle(0, 0, 18, 29);

    internal static CollisionData MaterialAt(int x, int y) =>
        Engine.World.ForegroundLayout.GetMapFrom(new Vector(x, y) + Consts.WORLD_OFFSET)?.CollisionData ?? CollisionData.NONE;

    internal void PlayCue(byte command) => Engine.PlayNativeSound(SoundGame, command, "Spark Mandrill",
        GetType().FullName, "Common", channelIndex: command == 0x0C ? 0 : null);

    protected override void OnX1DefeatBody(bool holding, bool submit)
    {
        // $88:A353 advances before testing the visibility cutoff, even under $1F15.
        if (Control.State != Phase.Defeat) return;
        // $1428 and $1468 have already submitted their arcs on the
        // lethal visit. The first restricted pass clears both slots.
        if (holding && Engine.FreezingSpritesFrameCounter == 1 && UseX1DefeatSequence)
            MandrillShot.Clear(this);
        Control.Advance(new(0) { Frame = this });
        if (!submit) return;
        SetCurrentAnimationByName("Body", Pose);
        Animating = false;
    }

    private void SetEntranceLighting(int brightness)
    {
        // $88:9BEE switches $2131 from $AF to $9F at the reveal marker.
        // The pulses are exempt until then. Bit 5 selects the backdrop
        // before the switch, including the gaps in the power plant ceiling.
        byte amount = (byte)(brightness << 3);
        Engine.World.ForegroundLayout.FadingControl.SetRgbSubtraction(amount);
        Engine.World.BackgroundLayout.FadingControl.SetRgbSubtraction(amount);
        FadingControl.SetRgbSubtraction(Control.State == Phase.FadeOut ? amount : (byte)0);
        illuminated = amount != 0;
    }

    [XSharp.Serialization.NamedSnapshotOnly] private long doorVisit = -1;

    protected override void OnDoorRematchStarted()
    {
        doorVisit = Engine.FrameCounter;
        AdvanceEncounter();
    }

    protected override void OnThink()
    {
        horizontal.Advance();
        vertical.Advance();
        bool dying = Exploding;
        base.OnThink();
        if (dying)
        {
            if (!Exploding)
            {
                Control.Advance(new(0) { DefeatFinished = true });
                if (Fortress && Consts.ENABLE_OST) X1FortressMusicReturn.Start(0x1C);
                KillOnNextFrame();
            }
            return;
        }

        if (Engine.FrameCounter != doorVisit)
            AdvanceEncounter();
    }

    private void AdvanceEncounter()
    {
        var player = Engine.Player;
        if (player is not { Alive: true } || player.Dying || Fortress && Engine.Boss != this) return;
        var before = Control.State;
        int px = player.Origin.X.Floor(), x = Control.X >> 8, y = Control.Y >> 8;
        int sign = px >= x ? 1 : -1;
        bool dash = before == Phase.DashStart;
        bool cleared = before == Phase.Admission && !Fortress && Engine.GameManager?.Context is CampaignContext campaign &&
            (campaign.DefeatedMavericks.TryGetValue(SoundGame, out var stages) && stages.Contains(6) ||
             Engine.HasNativeStageExitWeapon(SoundGame, 6));

        var input = new SparkMandrillInput(px)
        {
            Frame = this,
            StageCleared = cleared,
            OddFrame = (player.X1LogicCounter & 1) != 0,
            BeforeAdvance = animation.Flags,
            DischargeProbe = before == Phase.DischargeStart ? (byte)MaterialAt(x + lastProbeX, y + sign * 22) : (byte)0,
            Ahead34 = dash ? (byte)MaterialAt(x + sign * 34, y) : (byte)0,
            Ahead50 = dash ? (byte)MaterialAt(x + sign * 50, y) : (byte)0,
            Ahead56 = dash ? (byte)MaterialAt(x + sign * 56, y) : (byte)0,
            FreeProjectileSlots = before == Phase.DischargeWindup ? MandrillShot.Available(false) : (byte)0,
            FreeEffectSlots = before == Phase.Thaw ? MandrillShot.Available(true) : (byte)0,
            PlayerCanStagger = before == Phase.Impact && player.X1ImpactSide && !player.X1StaggerBlocked
        };
        if (dash) lastProbeX = sign * (input.Ahead34 >= 0x34 ? 34 : input.Ahead50 >= 0x34 ? 50 : 56);
        int hp = Control.Health;
        var step = Control.Advance(input);
        if (Control.State == Phase.Removed)
        {
            EndPlacedIntroduction();
            NotifyDefeated();
            KillOnNextFrame();
            return;
        }
        if (step.LockPlayer)
        {
            // $84:9FEB hands off the door wait. Start the idle script
            // on the next player visit, after the outgoing cell.
            player.BeginX1DoorWait(this);
            bool held = player.IsEncounterHeldBy(this);
            player.InputLocked = player.Invincible = !held;
            if (!held) player.StopMoving();
            if (Consts.ENABLE_OST) Engine.PlayNativeMusic(SoundGame, 0x2E);
        }
        if (Control.Brightness != 0 || illuminated)
            SetEntranceLighting(Control.Brightness);
        if (Control.State == Phase.FadeIn) return;
        if (step.SelectedAnimation && (before <= Phase.Ready || Control.State == Phase.Defeat))
            SelectPose();
        if (Health != Control.Health) InitializeHealth(Control.Health);
        // $88:9CFA assigns the empty meter when the roar starts.
        // $88:9D15 increments it later on odd logic visits only.
        if (Control.State == Phase.Roar && before != Phase.Roar)
            HealthHUD.Visible = true;
        if (Control.Health > hp)
            PlayCue(0x0C);
        if (step.UnlockPlayer)
        {
            ReleasePlayer();
            if (Consts.ENABLE_OST) Engine.PlayNativeMusic(SoundGame, 0x1E);
            OnStartBattle();
        }
        if (step.HorizontalShake > 0) horizontal.Begin((byte)step.HorizontalShake, 3, 1);
        if (step.VerticalShake > 0) vertical.Begin((byte)step.VerticalShake, 3, 1);
        if (step.HorizontalShake > 0) horizontal.Advance();
        if (step.VerticalShake > 0) vertical.Advance();
        if (step.VerticalShake == 30) PlayCue(0x4D);
        if (step.StaggerDuration != 0)
            player.RequestX1Stagger(this, step.StaggerDuration);

        SyncPosition();
        Visible = before != Phase.FadeIn;
        SetCurrentAnimationByName("Body", Pose);
        Animating = false;
        PaletteName = Control.State is Phase.Frozen or Phase.FreezeFall or Phase.Thaw ? MandrillAtlas.IcePalette :
            Control.State != Phase.ThawRecovery && Control.HitTimer > 0 && (Control.HitTimer & 3) == 0
                ? "flashingPalette" : Control.State == Phase.DischargeRelease && animation.Flags == 1
                    ? MandrillAtlas.ReleasePalette : MandrillAtlas.Sheet;
        if (Control.Health < hp) PlayCue(0x13);
        if (Control.State == Phase.Defeat)
        {
            ReleasePlayer();
            if (!UseX1DefeatSequence)
                MandrillShot.Clear(this);
            Die();
            return;
        }
        if (step.CheckBodyContact)
        {
            ContactDamage = Body.ContactDamage;
            var target = player.MountedVehicle ?? player;
            for (int i = 0; i < target.HitboxPartCount; i++)
            {
                if (!X2BusterControl.Intersects(Hitbox, target.GetHitboxPart(i))) continue;
                Hurt(target, ContactDamage);
                break;
            }
        }
    }

    private void SyncPosition()
    {
        PlaceWithoutCollision(Contact.Position(Control.X, Control.Y));
        Direction = Control.FacingRight ? Direction.RIGHT : Direction.LEFT;
        Velocity = Contact.Position(Control.VelocityX, -Control.VelocityY);
    }

    private void SelectPose() => animation.Set(MandrillAtlas.Scripts, Control.Animation, MandrillAtlas.Read);
    byte IMandrillFrame.Draw() => (byte)Engine.RNG.NextValue();

    byte IMandrillFrame.AdvanceAnimation(byte selector, bool restart)
    {
        if (restart) SelectPose();
        animation.Advance(0xAF0000, MandrillAtlas.Read);
        return animation.Flags;
    }

    SparkMandrillContact IMandrillFrame.Sweep()
    {
        // $88:9FC7..9FCB forces a side probe even without a stride.
        int previousX = Origin.X.RawValue >> 8;
        if (Control.State == Phase.Traverse)
            previousX += Control.FacingRight ? -256 : 256;
        return Contact.Resolve(Control.X, Control.Y, previousX, Origin.Y.RawValue >> 8, Control.VelocityY,
            Control.Airborne, Control.FacingRight, Contact.Collider(Control.State, animation.Flags), MaterialAt, out lastProbeX);
    }

    SparkMandrillInput IMandrillFrame.CheckHits(in SparkMandrillInput input, in SparkMandrillStep step)
    {
        // Recoil initializes and advances selector 1 in one dispatch.
        if (step.SelectedAnimation && Control.State != Phase.Recoil) SelectPose();
        SyncPosition();
        if (step.SparkCount > 0) MandrillShot.Discharge(this, step);
        if (Control.State == Phase.ThawRecovery && Control.Timer == 30)
        {
            MandrillShot.Shatter(this, step.IceFragmentCount);
            PlayCue(0x4C);
        }
        var player = Engine.Player;
        if (step.CheckPunchContact && !player.NoClip && X2BusterControl.Intersects(
            Origin + Contact.Fist(Control.FacingRight), player.Hitbox))
            Hurt(player, Body.ContactDamage);
        HitResponse = HitResponse.ACCEPT;
        if (pendingDamage == 0 && !player.Dying) CheckOriginalWeapons(stopAfterContact: true);
        var resolved = input with { AcceptedDamage = pendingDamage, WeaponColumn = pendingColumn, PlayerDefeated = player.Dying };
        pendingDamage = pendingColumn = 0;
        return resolved;
    }

    public override bool PlayNativeDamageSound(Sprite attacker, FixedSingle damage) => true;

    private static int Column(Sprite attacker) =>
        attacker is INativeWeaponAttack { WeaponGame: OriginalGame.X1, UsesOriginalWeaponDamage: true,
            NativeWeaponIndex: < 30 } native ? native.NativeWeaponIndex : -1;

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        if (Exploding || IgnoreShots || Control.State <= Phase.Ready || pendingDamage != 0) return false;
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
            ? Contact.Damage[column] : base.GetWeaponDamage(attacker, damage);

    protected override void OnDamaged(Sprite attacker, FixedSingle damage)
    {
        if (damage <= 0) return;
        pendingColumn = unchecked((byte)Column(attacker));
        pendingDamage = (byte)(pendingColumn == 0x1B ? 127 : Control.Health - Health.Floor());
    }

    protected override bool OnBreak() => false;

    private void ReleasePlayer()
    {
        Engine.Player?.EndEncounterHold(this);
    }

    protected override void OnDeath()
    {
        ReleasePlayer();
        MandrillShot.Clear(this);
        if (illuminated) SetEntranceLighting(0);
        base.OnDeath();
    }
}
