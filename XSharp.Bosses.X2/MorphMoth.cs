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
using XSharp.Engine.Levels;
using XSharp.Engine.Parity;
using Event = XSharp.Bosses.X2.MorphMothControl.Event;
using Body = XSharp.Bosses.X2.MorphMothControl;
using Phase = XSharp.Bosses.X2.MorphMothControl.Phase;
using Timeline = XSharp.Bosses.X2.MorphMothAnimation;
using Contact = XSharp.Bosses.X2.MorphMothContact;

namespace XSharp.Bosses.X2;

public sealed class MorphMoth : X2Maverick, ICameraShakeSource, IX2BeamSource, XSharp.Serialization.ISerializableListener
{
    public override byte RematchCheckpoint => 2;
    private const string Overlay = "Overlay-5A";
    private bool outside, ray, hideWings;
    private byte beamColor, nextBeamColor;
    private int wingAge, wingScript;
    private SteppedShakeControl shakeX = new(), shakeY = new();
    public Vector CameraShakeOffset => new(shakeX.Offset, shakeY.Offset);
    public int AnimationAge { get; private set; }
    private Body.Hit? pendingHit;
    internal MorphMothThread Thread { get; private set; } = new();
    private int Group => Control.Adult ? 0x50 : 0x4E;
    public Body Control { get; private set; } = new();
    public override bool ControlsDoorIntroduction => !FortressRoom;
    public override bool OwnsWeaponCollisionPass => true;
    protected override bool UsesSingleHitFlash => false;

    // $29:8820 and $03:EAC9 select palette 4 for both adult parts.
    // Queue 6 (wings) draws behind 4 (body) in this composite sprite.
    // $29:8F74 applies the beam to their pixels inside window one.
    public override byte? OriginalObjectPalette => Control is { Adult: true } ? (byte)4 : base.OriginalObjectPalette;
    public override byte? OriginalObjectPriority => Control is { Adult: true } ? (byte)2 : base.OriginalObjectPriority;
    protected override byte? OriginalObjectQueue => Control is { Adult: true } ? (byte)4 : base.OriginalObjectQueue;
    public override OriginalGame SoundGame => OriginalGame.X2;

    // Older named saves counted elapsed visits on this actor. Keep the
    // original field identity for those records, including the first visit.
    [XSharp.Serialization.NamedSnapshotOnly] private int defeatDelay = -1;

    void XSharp.Serialization.ISerializableListener.OnSerialized(XSharp.Serialization.Serializer serializer) { }

    void XSharp.Serialization.ISerializableListener.OnDeserialized(XSharp.Serialization.Serializer serializer)
    {
        if (defeatDelay >= 0 && (Control?.State is Phase.DeathFall or Phase.DeathWait))
            RestoreX2Opening(defeatDelay, motionFirst: true);
        defeatDelay = -1;
    }

    [Precache]
    internal static void Precache()
    {
        MorphMothAtlas.Precache(Engine);
        Engine.PrecacheEntityAssets<MorphMothShot>();
        Engine.PrecacheEntityAssets<MorphMothLink>();
        if (Engine.Content.SilentX2ExplosionType is { } explosion)
            Engine.PrecacheEntityAssets(explosion);
        Engine.PrecacheNativeSoundContext(OriginalGame.X2);
        Engine.PrecacheNativeSoundContext(OriginalGame.X2, Overlay);
        Engine.PrecacheNativeMusic(OriginalGame.X2, 0x27, 0x1A);
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpawnFacedToPlayer = false;
        SpriteSheetName = MorphMothAtlas.Sheet;
        PaletteName = MorphMothAtlas.Palette(0x4E);
        MultiAnimation = true;
        SetAnimationNames((MorphMothAtlas.Sequence(0x4E), 1), (MorphMothAtlas.Sequence(0x50), 2));
    }

    protected override void OnSpawn()
    {
        PaletteName = MorphMothAtlas.Palette(0x4E);
        base.OnSpawn();
        bool cleared = Engine.GameManager?.Context is CampaignContext campaign &&
            (campaign.DefeatedMavericks.TryGetValue(SoundGame, out var stages) && stages.Contains(1) ||
             Engine.HasNativeStageExitWeapon(SoundGame, 1));
        Control.Initialize((ushort)Origin.X.Floor(), (ushort)Origin.Y.Floor(), FortressRoom, cleared);
        Thread = new();
        shakeX = new();
        shakeY = new();
        AnimationAge = wingAge = wingScript = 0;
        ray = hideWings = false;
        beamColor = nextBeamColor = 0;
        pendingHit = null;
        outside = true;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        Visible = Animating = HealthHUD.Visible = false;
        HitResponse = HitResponse.IGNORE;
        ContactDamage = 0;
    }

    protected override void DoPhysics() { }
    protected override void OnPlayBossBattleOST() { }
    protected override Box GetHitbox() => Contact.Hitbox(Control.Adult, Control.Shape);
    protected override Box GetCollisionBox() => Contact.CollisionBox(Control.Adult, Control.Shape);

    internal static Vector FromQ8(int horizontal, int vertical) =>
        new(FixedSingle.FromRawValue(horizontal << 8), FixedSingle.FromRawValue(vertical << 8));

    internal static CollisionData MaterialAt(int x, int y) =>
        Engine.World.ForegroundLayout.GetMapFrom(new Vector(x, y) + Consts.WORLD_OFFSET)
            ?.CollisionData ?? CollisionData.NONE;

    internal static ushort Draw() => (ushort)Engine.RNG.NextValue();
    internal void AdjustScale(int delta) => Control.AdjustScale(delta);
    internal void PlayCue(byte command) => Engine.PlayNativeSound(SoundGame, command, "Morph Moth",
        GetType().FullName, command >= 0x70 ? Overlay : "Common", channelIndex: command == 0x15 ? 0 : null);

    protected override void OnThink()
    {
        if (AwaitFortressAdmission()) return;
        bool exploding = Exploding;
        base.OnThink();
        if (exploding && !Exploding)
        {
            Control.Advance(new() { DeathComplete = true }, Handle);
            KillOnNextFrame();
            return;
        }

        var player = Engine.Player;
        if (player is not { Alive: true, Dying: false } || player.Health <= 0) return;
        shakeX.Advance();
        shakeY.Advance();
        int frame = (int)Engine.FrameCounter;
        int x = player.Origin.X.Floor(), y = player.Origin.Y.Floor();
        var previous = Control.State;
        var input = Thread.Apply(Control, new Body.Inputs
        {
            Frame = frame, PlayerX = (ushort)x, PlayerY = (ushort)y,
            Loading = FortressRoom && Engine.X2ObjectGraphicsBusy,
            Contacts = Control.LastContact,
            ResolveTerrain = static body => MorphMothTerrain.Resolve(body, MaterialAt),
            ResolveHit = ResolveHit, ResolvePlayer = ResolvePlayer,
            NextRandom = static () => (byte)Draw(),
            ScriptEnded = Timeline.Terminal(Group, Control.Script, AnimationAge),
            OnScreen = !outside,
            AimAngle = (ushort)(X2Cx4Geometry.Heading(x - (Control.X >> 8), y - (Control.Y >> 8)) & 511),
            BeamBlocked = player.IsDamageImmune,
            // $29:8D1A continues the shared task DURING the fall. Landing
            // only changes which local handler consumes +$33 = 1.
            DeathMotionEnabled = X2MotionReleased,
            DeathBurst = Exploding && X2DefeatStatus >= 5
        });
        bool wasAdult = Control.Adult;
        Control.Advance(input, Handle);
        if (wasAdult != Control.Adult) RefreshObjectOrder();
        if (Control.State == Phase.Inactive) return;
        if (!Control.Adult)
        {
            Thread.Advance(Control, frame, MaterialAt);
            MorphMothLink.Sync(this);
        }
        if (Health != Control.Health) InitializeHealth(Control.Health);
        SyncPosition();
        var camera = Engine.Camera.LeftTop;
        outside = OverdriveOstrich.IsOutside(Origin.X.Floor() - camera.X.Floor(), Origin.Y.Floor() - camera.Y.Floor());
        HitResponse = !outside && Control.State is >= Phase.StartSwing and < Phase.StartDeath ? HitResponse.ACCEPT : HitResponse.IGNORE;
        if (Control.State == Phase.DeathFinish)
        {
            Animations[1].Visible = false;
            return;
        }

        Visible = !outside && Control.State is not (Phase.LoadCocoon or Phase.RequestMoth or Phase.LoadMoth);
        PaletteName = Control.State < Phase.StartDeath && Control.Recovery > 0 && !Control.Burning && (frame & 2) != 0
            ? MorphMothAtlas.HitPalette : MorphMothAtlas.Palette(Group);
        var cocoon = Animations[0];
        var wings = Animations[1];
        var body = Animations[2];
        cocoon.Animating = body.Animating = wings.Animating = false;
        cocoon.Visible = !Control.Adult;
        // $29:8955 skips the body submission at $29:8941. The wing
        // actor is independent. $29:8CCB submits the new body next visit.
        body.Visible = Control.Adult && Control.State != Phase.StartDeath;
        wings.Visible = false;
        if (!Control.Adult)
        {
            cocoon.CurrentFrame = Timeline.Pose(Group, Control.Script, AnimationAge);
            cocoon.Rotation = (FixedSingle)(((Control.Angle >> 8) - 128) * System.Math.PI / 256);
            cocoon.Scale = Control.Scale == 0 ? 1 : (FixedSingle)4096 / Control.Scale;
        }
        else if (Control.State >= Phase.StartFlight)
        {
            body.CurrentFrame = Timeline.Pose(Group, Control.Script, AnimationAge);
            if (previous == Phase.Fold && Control.State == Phase.Dive) hideWings = true;
            wings.Visible = !hideWings;
            wingAge = Timeline.Advance(Group, wingScript, wingAge);
            wings.CurrentFrame = Timeline.Pose(Group, wingScript, wingAge);
        }
    }

    private void Handle(Body.Signal signal)
    {
        Thread.Handle(Control, signal);
        switch (signal.Kind)
        {
            case Event.Skip:
                EndPlacedIntroduction();
                NotifyDefeated();
                KillOnNextFrame();
                break;
            case Event.Begin:
                if (Control.Rematch)
                    X2BossRoom.SetRoom(new Box(1024, 1280, 256, 224));
                Engine.Player.InputLocked = Engine.Player.Invincible = true;
                Engine.Player.StopMoving();
                if (Consts.ENABLE_OST) Engine.PlayNativeMusic(SoundGame, 0x27);
                break;
            case Event.AttachHealthBar:
                HealthHUD.Visible = true;
                break;
            case Event.StartFight:
                if (Consts.ENABLE_OST) Engine.PlayNativeMusic(SoundGame, 0x1A);
                OnStartBattle();
                break;
            case Event.Script: AnimationAge = 0; break;
            case Event.AdvanceScript: AnimationAge = Timeline.Advance(Group, Control.Script, AnimationAge); break;
            case Event.Sound: PlayCue((byte)signal.Value); break;
            case Event.ShakeX: shakeX.Begin((byte)signal.Value, 2, 1); break;
            case Event.ShakeY: shakeY.Begin((byte)signal.Value, 2, 1); break;
            case Event.Shed:
            case Event.SpinShot:
            case Event.Scatter:
            case Event.SplitShell:
                MorphMothShot.Launch(this, signal);
                break;
            case Event.RoofPair:
                var layout = Engine.World.ForegroundLayout;
                MorphMothTerrain.OpenRoofPair(Control.Rematch, signal.Value,
                    (x, y, id) => layout.SetMapLocal(new Vector(x, y), layout.GetMapByID(id)),
                    (x, y) => Engine.SpawnSilentX2Explosion(new Vector(x, y)));
                break;
            case Event.AttachWings:
                // $29:8834 opens the ceiling above the cocoon. The short
                // reload uses the same controller in a different column.
                X2BossRoom.SetRoom(Control.Rematch
                    ? new Box(1024, 1024, 256, 480)
                    : new Box(5120, 1568, 256, 448));
                break;
            case Event.WingPose:
                wingScript = signal.Value & 127;
                wingAge = 0;
                hideWings = false;
                break;
            case Event.StartRay:
            case Event.RefreshRay:
                // $29:8F74 indexes the seven RGB triples at $06:D64F.
                // $29:8C41 resets the cursor *after* the first register write.
                ray = true;
                beamColor = nextBeamColor;
                nextBeamColor = signal.Kind == Event.StartRay ? (byte)0 : (byte)((beamColor + 1) % 7);
                break;
            case Event.StopRay: ray = false; break;
            case Event.HitPlayer: Hurt(Engine.Player, signal.Value); break;
            case Event.BeginDeath: Die(); break;
        }
    }

    private void SyncPosition()
    {
        PlaceWithoutCollision(FromQ8(Control.X, Control.Y));
        Direction = Control.Adult && Control.Right ? Direction.RIGHT : Direction.LEFT;
        Velocity = Control.State is Phase.StartDeath or >= Phase.DeathWait
            ? Vector.NULL_VECTOR : FromQ8(Control.Horizontal, -Control.Upward);
        ContactDamage = Control.State >= Phase.StartDeath ? 0 : Contact.ContactDamage(Control.Adult);
    }

    private void ResolvePlayer()
    {
        SyncPosition();
        var victim = Engine.Player.MountedVehicle ?? Engine.Player;
        if (!outside && Contact.Overlaps(Control.Adult, Control.Shape, Control.Right, Origin, victim.Hitbox))
            Hurt(victim, ContactDamage);
    }

    private Body.Hit? ResolveHit()
    {
        SyncPosition();
        if (pendingHit == null && Contact.CanScanWeapons(!outside, false, Control.Health))
        {
            HitResponse = HitResponse.ACCEPT;
            SnesObjectPoolController.FirstX2PlayerWeapon(this, includeOtherWeapons: true)?.Hit(this);
        }
        var hit = pendingHit;
        pendingHit = null;
        return hit;
    }

    public X2Beam? ActiveBeam => ray && Alive && !MarkedToRemove && Visible
        ? new X2Beam(Origin.X.Floor() + (Control.Right ? 6 : -20), Origin.Y.Floor() + 6,
            Control.Angle, beamColor + 1)
        : null;

    internal static byte Column(Sprite attacker) =>
        attacker is INativeWeaponAttack { WeaponGame: OriginalGame.X2, UsesOriginalWeaponDamage: true,
            NativeWeaponIndex: < Contact.ColumnCount } native ? native.NativeWeaponIndex : byte.MaxValue;

    private byte? Response(Sprite attacker) => Contact.ResolveHit(Control.WeaponDamageRow, Column(attacker)) is { } hit
        ? hit.Reflected ? Contact.Reflect : hit.Damage : Control.WeaponDamageRow switch { 0 => Contact.Reflect, 5 => (byte)0, _ => null };

    // X2 receiver $16, columns $00 and $06 both remove one HP.
    protected override bool DashPelletBonus => false;

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        if (IgnoreShots || Exploding || pendingHit != null || Control.State is < Phase.StartSwing or >= Phase.StartDeath)
            return false;
        byte? response = Response(attacker);
        if (response is not (0 or Contact.Reflect)) return base.OnTakeDamage(attacker, ref damage);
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
            pendingHit = new((byte)System.Math.Min(127, damage.Floor()), Contact.IsWeakness(Column(attacker)))
                { FacingRight = X2HitFacesRight(attacker) };
    }

    // Finish the current contact pass before starting the shared victory sequence.
    protected override bool OnBreak() => false;
    protected override bool ExplosionFinished => ExplodingFrameCounter >= X2CompletionWrite;
    protected override void OnDying()
    {
        base.OnDying();
        ClearChildren();
    }

    private void ClearChildren()
    {
        foreach (var shot in Engine.Entities.OfType<MorphMothShot>().ToArray())
            if (shot.Owner == this && !shot.MarkedToRemove) shot.Kill();
    }

    protected override void OnDeath()
    {
        ClearChildren();
        base.OnDeath();
    }
}
