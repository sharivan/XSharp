using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Engine.Levels;
using XSharp.Engine.Parity;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Phase = XSharp.Bosses.X2.SergesTankPhase;

namespace XSharp.Bosses.X2;

/// <summary>The door admits $61. The pilot ($63) owns the gauge, physical
/// receiver and stage completion. The hull owns the moving BG2 page.</summary>
public sealed class SergesTank : Boss, IBackgroundScrollSource, ICameraShakeSource, IPlayerControlSource, IPlayerPoseEffect
{
    private const string Overlay = "Overlay-61";
    private const int PilotSlot = 11, CabinSlot = 12;
    private EntityReference<SergesTankPart>[] parts = new EntityReference<SergesTankPart>[13];
    private EntityReference<X2CapsuleDialogueHUD>? dialogue;
    private SteppedShakeControl shake = new();
    [XSharp.Serialization.NamedSnapshotOnly] private X2PlayerWaitControl? arrival;
    private int admitted;
    private bool loading, fixedCamera, splitParity;
    private FixedSingle pilotFractionX;
    private Box room, previous;

    public SergesTankControl Control { get; private set; } = new();
    public ushort NativeSlot { get; private set; }
    public bool Assembled => admitted == parts.Length;
    public override bool ControlsDoorIntroduction => true;
    public override bool OwnsWeaponCollisionPass => true;
    public override bool OwnsPlayerCollisionPass => true;
    public override OriginalGame SoundGame => OriginalGame.X2;
    public bool ControlsBackground => Assembled;
    public bool BackgroundVisible => Assembled && Control.Phase != Phase.Waiting;
    public bool RepeatHorizontally => false;
    public bool UpperBackgroundOverTerrain => BackgroundVisible;
    public Vector BackgroundCameraPosition => SergesTankArt.Pivot + Engine.Camera.LeftTop.RoundToFloor() -
        new Vector(Control.HullX, Control.HullY);
    public bool CameraShakeActive => shake.Active;
    public Vector CameraShakeOffset => new(0, shake.Offset);

    [Precache]
    internal static void Precache()
    {
        SergesTankArt.Precache(Engine);
        X2PlayerWaitAdapter.Precache(Engine);
        Engine.PrecacheEntityAssets<SergesTankPart>();
        Engine.PrecacheEntityAssets<SergesTankShot>();
        Engine.PrecacheEntityAssets<SergesTankFragment>();
        Engine.PrecacheNativeSoundContext(OriginalGame.X2);
        Engine.PrecacheNativeSoundContext(OriginalGame.X2, Overlay);
        Engine.PrecacheNativeMusic(OriginalGame.X2, 0x26, 0x1B);
        X2FortressDialogue.Precache(Engine);
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpawnFacedToPlayer = false;
        SpriteSheetName = PaletteName = SergesTankArt.Pilot;
        SetAnimationNames(SergesTankArt.Sequence);
        InitialAnimationName = SergesTankArt.Sequence;
    }

    protected override void OnSpawn()
    {
        PaletteName = SergesTankArt.Pilot;
        base.OnSpawn();
        Control = new();
        shake = new();
        admitted = NativeSlot = 0;
        arrival = null;
        dialogue = null;
        Array.Clear(parts);
        loading = fixedCamera = splitParity = false;
        room = previous = Box.EMPTY_BOX;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        Visible = Animating = HealthHUD.Visible = false;
        HitResponse = HitResponse.IGNORE;
        ContactDamage = 0;
    }

    private bool ControlsArrival(Player player) => arrival != null && Engine.Boss == this &&
        Engine.BossIntroducing && player.InputLocked && player == Engine.Player &&
        player.Alive && !player.Dying && !player.NoClip && !player.IsCaptured && !player.Teleporting;

    bool IPlayerControlSource.ControlsPlayer(Player player) => ControlsArrival(player);
    PlayerControlFrame IPlayerControlSource.AdvancePlayerControl(Player player) =>
        X2PlayerWaitAdapter.Advance(player, arrival!);
    PlayerPoseOverlay? IPlayerPoseEffect.GetPlayerPose(Player player) =>
        ControlsArrival(player) ? X2PlayerWaitAdapter.SelectPose(Engine, arrival!) : null;

    protected override void DoPhysics() { }
    protected override void OnPlayBossBattleOST() { }
    protected override bool OnBreak() => false;
    protected override Box GetHitbox() => new(-10, -34, 26, 26);
    protected override Box GetCollisionBox() => new(-19, -34, 38, 64);
    protected override void OnDamaged(Sprite attacker, FixedSingle damage) { }
    public override bool PlayNativeDamageSound(Sprite attacker, FixedSingle damage) => true;
    private int Receiver => Control.Flash > 0 ? 5 : 9;
    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        if (IgnoreShots || Exploding || Control.Phase != Phase.Exposed) return false;
        byte? response = SergesTankContact.Response(Receiver, attacker);
        if (response is not (0 or 0x80)) return base.OnTakeDamage(attacker, ref damage);
        if (attacker is Weapon weapon)
        {
            if (response == 0x80)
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
        damage > 0 && SergesTankContact.Response(Receiver, attacker) is byte code
            ? code : base.GetWeaponDamage(attacker, damage);

    // The common opening is delayed until the second freeze. $02:D05B,
    // dialogue, fall and landing must complete before $02:D126.
    protected override void OnDying() { }

    private void SetBounds(bool pinned)
    {
        const int stop = SergesTankControl.CameraStop;
        if (!pinned) previous = X2BossRoom.Requested;
        int left = pinned ? stop : 2560;
        room = new Box(left, previous.Top, stop - left + Engine.Camera.Width, previous.Height);
        X2BossRoom.SetRoom(room);
        fixedCamera = pinned;
    }

    internal void PinCamera()
    {
        if (!fixedCamera) SetBounds(true);
    }

    // Starter slots are allocated in their own native banks. The original
    // setup assumes success. Under pressure keep a hidden prefix and retry
    // the outstanding role without manufacturing a slot or skipping a gun.
    private bool Assemble()
    {
        while (!Assembled)
        {
            if (admitted == PilotSlot)
            {
                if (!X2FortressSlots.ReserveActor(Engine, this, out var pilotSlot)) return false;
                NativeSlot = pilotSlot.Address;
                var fraction = pilotSlot.ApplyFractions(Vector.NULL_VECTOR);
                pilotFractionX = fraction.X;
                Control.SetPilotFraction(fraction.Y.RawValue >> 8);
            }
            else
            {
                if (parts[admitted]?.Target is not { } part)
                {
                    if (!Engine.Entities.TryCreate<SergesTankPart>(out var created)) return false;
                    parts[admitted] = created;
                    part = created.Target;
                    part.Attach(this, admitted);
                    part.Spawn();
                }
                if (!part.Reserve()) return false;
            }
            admitted++;
        }
        SetBounds(false);
        return true;
    }

    internal void PlayCue(byte cue) => Engine.PlayNativeSound(SoundGame, cue, "Serges Tank",
        GetType().FullName, cue >= 0x70 ? Overlay : "Common", channelIndex: cue == 0x15 ? 0 : null);

    internal int NextSplitSet() => (splitParity = !splitParity) ? 1 : 0;

    protected override void OnThink()
    {
        bool shared = X2Dying;
        base.OnThink();
        shake.Advance();
        if (shared)
        {
            if (!X2Dying) KillOnNextFrame();
            return;
        }
        if (Engine.Player is not { Alive: true, Dying: false } player) return;
        if (!loading)
        {
            // The door held X for the crossing. X must be free to reach the
            // moving platforms before the intro's camera equality test.
            loading = true;
            player.InputLocked = player.Invincible = player.Blinking = false;
            if (Consts.ENABLE_OST) Engine.PlayNativeMusic(SoundGame, 0x26);
            return;
        }
        if (!Assembled && !Assemble()) return;

        var phase = Control.Phase;
        bool held = phase == Phase.Defeat;
        if (!held)
        {
            for (int i = 0; i < 4; i++) parts[i]?.Target?.AdvanceSupport(this, player);
            int signal = Control.Signal;
            bool moving = Control.TreadsMoving;
            Control.AdvanceHull(Engine.Camera.Left.Floor());
            if (phase == Phase.Waiting && Control.Phase == Phase.Approaching)
            {
                // $03:D25A posts $1E after X's visit. Its first dispatch
                // samples support, then gravity continues until landing.
                arrival = new();
                player.InputLocked = player.Invincible = true;
            }
            if (signal < 3 && Control.Signal == 3)
            {
                for (int edit = 4; edit <= 6; edit++) SergesTankArt.Patch(Engine, edit);
                shake.Begin(128, 2, 1);
            }
            else if (!moving && Control.TreadsMoving && phase != Phase.Waiting)
                shake.Begin(128, 2, 1);
            for (int i = 4; i < PilotSlot; i++) parts[i]?.Target?.AdvanceBody(this, player);
        }

        if (phase < Phase.Defeat)
            AdvancePilot(player, phase);
        else
            AdvanceDefeat(phase);
        if (!held) parts[CabinSlot]?.Target?.AdvanceBody(this, player);
    }

    private void AdvancePilot(Player player, Phase phase)
    {
        int previousHealth = Control.Health;
        bool fire = Control.AdvancePilot(player.Origin.Y.Floor());
        PublishPilot();

        if (fire && SergesTankShot.Launch(this, 8, PixelOrigin + (3, 10)))
            PlayCue(0x74);
        if (Control.Phase == Phase.Filling)
        {
            HealthHUD.Visible = true;
            if (previousHealth < Control.Health)
            {
                InitializeHealth(Control.Health);
                PlayCue(0x15);
            }
        }
        if (phase == Phase.Filling && Control.Phase == Phase.Cannons)
        {
            if (Consts.ENABLE_OST) Engine.PlayNativeMusic(SoundGame, 0x1B);
            arrival = null;
            OnStartBattle();
        }

        // The action-zero transition into phase four has no receiver pass.
        if (phase != Phase.Exposed) return;
        ContactDamage = 4;
        HitResponse = HitResponse.ACCEPT;
        if (IntersectsHitboxes(player)) Hurt(player, ContactDamage);
        SnesObjectPoolController.FirstX2PlayerWeapon(this, includeOtherWeapons: true)?.Hit(this);
        if (Control.Health > Health) PlayCue(0x21);
        Control.FinishPilotVisit(Health.Floor());
        if (Control.Phase == Phase.Defeat)
        {
            Die();
            return;
        }
        PaletteName = Control.Flash > 0 && (ILogicClockSource.GetTick(this) & 2) != 0
            ? "flashingPalette" : SergesTankArt.Pilot;
    }

    private void PublishPilot()
    {
        PlaceWithoutCollision(new Vector(Control.PilotX + pilotFractionX, FixedSingle.FromSubpixels(Control.PilotY256)));
        Velocity = (0, FixedSingle.FromSubpixels(Control.VelocityY));
        Visible = true;
        SetCurrentAnimationByName(SergesTankArt.Sequence, SergesTankArt.Pose(Control.Sequence, Control.AnimationAge));
        Animating = false;
    }

    private void AdvanceDefeat(Phase phase)
    {
        if (phase == Phase.Defeat && Control.Delay == 60) FreezeX2DefeatMotion();
        if (phase == Phase.Falling && Control.VelocityY == 0)
        {
            SergesTankPart.Explosion(PixelOrigin);
            SergesTankFragment.Scatter(this, PixelOrigin, [0x30, 0x30, 0x30, 0x31]);
        }
        Control.AdvanceDefeat(X2FortressDialogue.Open(dialogue),
            static (x, y) => (int)MagnaCentipede.MaterialAt(x, y));
        if (phase == Phase.Defeat && Control.Phase == Phase.Dialogue)
        {
            Engine.UnfreezeSprites();
            dialogue = X2FortressDialogue.Request(Engine, 0x3A);
        }
        if (phase == Phase.Landed && Control.Phase == Phase.Exit) shake.Begin(96, 3, 1);
        if (Control.Phase == Phase.Victory) BeginX2Opening();
        PublishPilot();
    }

    protected override void OnDeath()
    {
        foreach (var link in parts) link?.Target?.Kill();
        foreach (var shot in Engine.Entities.OfType<SergesTankShot>().Where(s => s.Owner == this).ToArray())
            shot.Kill();
        foreach (var piece in Engine.Entities.OfType<SergesTankFragment>().Where(s => s.Owner == this).ToArray())
            piece.Kill();
        if (dialogue?.Target is { InitialMessageId: 0x3A } hud) hud.Kill();
        if (room != Box.EMPTY_BOX && previous != Box.EMPTY_BOX && X2BossRoom.Requested == room)
            X2BossRoom.SetRoom(previous);
        if (Control.Phase < Phase.Cannons) X2BossRoom.CancelEntry(this);
        base.OnDeath();
    }
}
