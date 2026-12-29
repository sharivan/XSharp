using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>Event $30 in X3/07. The room's object-set splitter starts the encounter.</summary>
public sealed partial class HellCrusher : Enemy, IX3WeaponTarget, IPlayerControlSource, IStageMusicEffect, IX3RoomDefeatSource
{
    // $3C:A0A1 submits the main assembly to the last OBJ list.
    protected override byte? OriginalObjectQueue => 8;
    public override byte? OriginalObjectPriority => 2;
    public override byte? OriginalObjectPalette => 4;

    public enum Phase
    {
        Waiting, Loading, Breaching, Entering, Idle, Charge, Recover, BackUp,
        Raise, Lift, Slide, Lower, Fold, Defeat
    }

    public Phase Action { get; private set; }
    public int Impacts { get; private set; }
    public Vector BasePosition { get; private set; }
    internal bool ClearingParts => defeatTick < 0 || MarkedToRemove;
    [XSharp.Serialization.NamedSnapshotOnly]
    private Vector raisedArmPosition;
    internal Vector ArmPosition => raised ? raisedArmPosition : PixelOrigin - (2, 0);
    private Vector room;
    private int ticks, age, defeatTick, nextBurst, flash;
    private int baseTimer, armAge, retractAge;
    private enum Track { Attached, Windup, Outbound, Hold, Return, Align }
    private Track tracks;
    private bool ownsInput, horizontalReady, verticalReady, armFired, raised;
    private Box previousBounds, arena;
    private bool ownsCamera;
    private EntityReference<X3CameraBoundsController> cameraControl;
    private EntityReference<HellCrusherDrill> side, top;
    private X3PlayerWaitControl impactWait;
    [XSharp.Serialization.NamedSnapshotOnly] private X3RoomDefeat roomDefeat = new();
    int? IX3RoomDefeatSource.DefeatPaletteTick => X3RoomDefeat.PaletteTick(defeatTick);
    float IStageMusicEffect.StageMusicGain => roomDefeat.MusicGain;
    void IStageMusicEffect.AdvanceAudioFrame() => roomDefeat.AdvanceAudioFrame();
    private EntityReference<Player> waitingPlayer;

    public override OriginalGame SoundGame => OriginalGame.X3;
    protected override bool AutomaticallyRetireOffscreen => Action == Phase.Waiting;
    public override bool OwnsPlayerCollisionPass => true;
    public override bool OwnsWeaponCollisionPass => true;
    protected override bool UsesSingleHitFlash => false;
    bool IX3WeaponTarget.ActiveForTargeting => Action is >= Phase.Idle and < Phase.Defeat && Visible;
    bool IX3WeaponTarget.Submitted => Visible;

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = PaletteName = nameof(HellCrusher);
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Action = Phase.Waiting;
        Impacts = age = ticks = defeatTick = flash = armAge = retractAge = baseTimer = 0;
        tracks = Track.Attached;
        TreadPose = 0;
        side = top = null;
        impactWait = null;
        waitingPlayer = null;
        ownsInput = ownsCamera = armFired = raised = horizontalReady = verticalReady = false;
        Visible = Animating = CheckTouchingEntities = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        Health = 32;
        ContactDamage = 2;
        HitResponse = HitResponse.IGNORE;
        Velocity = Vector.NULL_VECTOR;
        // The camera can scroll vertically within this scene. The wall belongs to the room.
        room = PixelOrigin - (128, 128);
    }

    protected override Box GetHitbox() => new(-29, -28, 54, 48);
    protected override Box GetCollisionBox() => new(-48, -33, 74, 72);
    public override FixedSingle GetGravity() => 0;
    protected override void DoPhysics() { }

    private void Set(Phase phase, int delay = 0)
    {
        // $3C:A100 leaves the final cab image up during the entrance wait.
        if (phase == Phase.Idle)
            BodyPose = Action == Phase.Entering ? age / 2 % 2 : 0;
        Action = phase;
        age = 0;
        ticks = delay;
    }

    private void LockInput()
    {
        if (Engine.Player is not { InputLocked: false } player) return;
        ownsInput = true;
        player.InputLocked = true;
    }

    private void ReleaseInput()
    {
        if (ownsInput && Engine.Player is { CrossingBossDoor: false } player) player.InputLocked = false;
        ownsInput = false;
    }

    protected override void OnDeath()
    {
        roomDefeat.Release(this);
        ReleaseInput();
        if (ownsCamera)
        {
            if (cameraControl?.Target is { Alive: true } controller)
                controller.TrySetSceneBounds(previousBounds, out _);
            else if (Engine.CameraConstraintsBox == arena)
                Engine.CameraConstraintsBox = previousBounds;
        }
        cameraControl = null;
        ownsCamera = false;
        base.OnDeath();
    }

    private void Attach(bool arm)
    {
        Vector at = arm ? Origin - (2, 0) : BasePosition;
        if (!CameraEventSpawner.TryCreateX3Enemy(at, out HellCrusherPart part)) return;
        part.IsArm = arm;
        if (arm) part.Layer = 1; // $3C:A131 writes $39 (OBJ3).
        part.Owner = Engine.Entities.GetReferenceTo(this);
        part.Spawn();
    }

    private void Enter()
    {
        switch (Action)
        {
            case Phase.Waiting:
                if (Engine.ObjectTile != 10 || Engine.Player is not { CrossingBossDoor: false }) return;
                previousBounds = Engine.CameraConstraintsBox;
                // $3C:A03A saves the horizontal limits. Leave the vertical
                // range supplied by the door and the camera profile intact.
                arena = new Box(room.X, previousBounds.Top, Engine.Camera.Width, previousBounds.Height);
                var controller = Engine.Entities.OfType<X3CameraBoundsController>().FirstOrDefault(c => c.Alive);
                if (controller != null && controller.TrySetSceneBounds(arena, out var requested))
                {
                    previousBounds = requested;
                    cameraControl = Engine.Entities.GetReferenceTo(controller);
                }
                else Engine.CameraConstraintsBox = arena;
                ownsCamera = true;
                LockInput();
                KillOnOffscreen = false;
                // Older packages omit this actor-only set. The sheet is already
                // precached, so those packages can keep the current map layers.
                var set = Engine.CurrentResourceState with { ObjectTile = 9 };
                if (Engine.CurrentLevelPackage?.AvailableResourceStates.Contains(set) == true)
                    Engine.ObjectTile = 9;
                Set(Phase.Loading);
                break;
            case Phase.Loading:
                // Only the integer coordinates are replaced. The fractional
                // bytes belong to the reused enemy slot, not the room.
                Origin += room + (384, 144) - PixelOrigin;
                BasePosition = PixelOrigin + (0, 32);
                Attach(true);
                Attach(false);
                Set(Phase.Breaching, 10);
                break;
            case Phase.Breaching:
                if (--ticks != 0) return;
                Impact();
                if (++Impacts < 6) ticks = 10;
                else
                {
                    Velocity = (-2.25, 0);
                    Set(Phase.Entering);
                }
                break;
            case Phase.Entering:
                Origin += Velocity;
                var previous = BasePosition;
                BasePosition = PixelOrigin + (0, 32);
                UpdateTreads(previous);
                if (PixelOrigin.X >= room.X + 144) return;
                ReleaseInput();
                Set(Phase.Idle, 60);
                HitResponse = HitResponse.ACCEPT;
                CheckTouchingEntities = true;
                break;
        }
    }

    // $3C:A73B consumes the pairs at $06:C4AA and $06:C4B6 in reverse order.
    private void Impact()
    {
        ReadOnlySpan<int> rows = [136, 152, 120, 168, 104, 184];
        ReadOnlySpan<int> maps = [0x2D, 0x2D, 0x195, 0x2D, 0x196, 0x2D];
        HellCrusherDebris.Burst(room);
        Engine.BeginX3ImpactShake(horizontal: true);
        var wall = room + (248, rows[Impacts]);
        if (Engine.CurrentGame == OriginalGame.X3 && Engine.CurrentStage == 7 &&
            Engine.World.ForegroundLayout.GetSceneFrom(wall) != null)
            Engine.World.ForegroundLayout.SetMapLocal(wall, Engine.ResolveLevelMap("ForegroundTilemap", maps[Impacts]));
    }

    protected override void OnThink()
    {
        base.OnThink();
        // $3C:A1EF and $3C:A5C0 overwrite the exit trigger's maximum
        // scroll before the camera consumes it, including during defeat.
        if (ownsCamera)
        {
            if (cameraControl?.Target is { Alive: true } controller)
                controller.TrySetSceneBounds(arena, out _);
            else Engine.CameraConstraintsBox = arena;
        }
        age++;
        if (Action < Phase.Idle)
        {
            Visible = Action == Phase.Entering && X3ProjectileSlots.InDrawWindow(Origin);
            Enter();
            if (Visible) Pose();
            return;
        }
        if (Action == Phase.Defeat)
        {
            AdvanceDefeat();
            return;
        }

        Visible = X3ProjectileSlots.InDrawWindow(Origin);
        if (flash > 0)
        {
            byte clock = Engine.Player?.X3LogicCounter ?? unchecked((byte) Engine.FrameCounter);
            PaletteName = --flash > 0 && (clock & 2) == 0 ? "flashingPalette" : nameof(HellCrusher);
        }
        AdvanceBody();
        AdvanceArm();
        var previous = BasePosition;
        AdvanceTracks();
        UpdateTreads(previous);
        Pose();
        if (Visible)
        {
            var before = Health;
            CheckFirstX3Weapon();
            if (Health != before || Action == Phase.Defeat) return;
            X3EnemyContact.CheckPlayer(this, Hitbox);
        }
        UpdateImpactWait();
    }

    private static bool CanWait(Player player) => player is { Alive: true, MarkedToRemove: false,
        Dying: false, TakingDamage: false, GodMode: false, NoClip: false, IsCaptured: false,
        MountedVehicle: null, PlayerSpawning: false, Teleporting: false, CrossingBossDoor: false,
        InputLocked: false } && player.Health > 0;

    // $3C:A884 tests horizontal duration, not the visible camera offset.
    // $12 requests $1E on the next player pass. Grounding alone does not
    // release this wait. Unlike the entry sequence, X must still fall.
    private void UpdateImpactWait()
    {
        var player = Engine.Player;
        if (impactWait?.Active == true)
        {
            if (!ControlsPlayer(player)) impactWait.Cancel();
            else if (!Engine.X3HorizontalImpactActive) impactWait.RequestRelease();
            return;
        }
        if (player?.WallSliding != true || !CanWait(player) || !Engine.X3HorizontalImpactActive) return;
        waitingPlayer = Engine.Entities.GetReferenceTo(player);
        impactWait = new();
    }

    public bool ControlsPlayer(Player player) => roomDefeat.ControlsPlayer(player) || impactWait?.Active == true &&
        waitingPlayer?.Target == player && CanWait(player);

    public PlayerControlFrame AdvancePlayerControl(Player player) => roomDefeat.ControlsPlayer(player)
        ? roomDefeat.AdvancePlayerControl(player) : impactWait.AdvancePlayer(player);

    // $3C:A780. The X comparison is signed. The two ranges are half-open.
    private void ChooseAttack()
    {
        var delta = (Engine.Player?.PixelOrigin ?? PixelOrigin) - PixelOrigin;
        if (delta.X > 0)
        {
            Velocity = (2.5, 0);
            Set(Phase.BackUp);
        }
        else if (delta.Y < -54 || delta.Y >= 54) Raise();
        else if (delta.X >= -96)
        {
            horizontalReady = armFired = false;
            armAge = retractAge = 0;
            Velocity = Vector.NULL_VECTOR;
            Set(Phase.Charge);
        }
        else
        {
            Velocity = (-2.5, 0);
            Set(Phase.Recover);
        }
    }

    private void Raise()
    {
        Velocity = Vector.NULL_VECTOR;
        PlayNativeSound(0x30, "Raise drill");
        verticalReady = false;
        Set(Phase.Raise);
    }

    private void AdvanceBody()
    {
        switch (Action)
        {
            case Phase.Idle:
                if (--ticks == 0) ChooseAttack();
                break;
            case Phase.BackUp:
                Origin += Velocity;
                if (PixelOrigin.X < room.X + 208) break;
                Origin = new Vector(room.X + 208 + Origin.X - PixelOrigin.X, Origin.Y);
                Raise();
                break;
            case Phase.Recover:
                var sweep = X3ProjectileTerrain.Probe(Engine.World.ForegroundLayout,
                    Origin, Origin + Velocity, GetCollisionBox(), 4, false, 0);
                Origin = new Vector(sweep.Position.X, Origin.Y);
                if (Velocity.X < 0 && (sweep.Flags & 2) != 0)
                {
                    Engine.BeginX3ImpactShake(horizontal: true, duration: 60);
                    Velocity = (1, 0);
                }
                else if (Velocity.X > 0 && PixelOrigin.X >= room.X + 144)
                    Set(Phase.Idle, 60);
                break;
            case Phase.Charge:
                if (retractAge >= 19) Set(Phase.Idle, 1);
                break;
            case Phase.Raise:
                if (age == 33) Launch(vertical: true);
                if (age >= 34 && verticalReady)
                {
                    // The ceiling signal is consumed here. Folding requires the
                    // second signal, sent only when the drill returns to its muzzle.
                    verticalReady = false;
                    Velocity = (0, FixedSingle.FromSubpixels(-304));
                    Set(Phase.Lift);
                }
                break;
            case Phase.Lift:
                // $3C:A428 starts the attack before $A42C/$A431 can copy the
                // new coordinates. Keep the last follow position until reset.
                var previousArm = ArmPosition;
                Origin += Velocity;
                if (PixelOrigin.Y >= room.Y + 80) break;
                Origin = new Vector(Origin.X, room.Y + 80 + Origin.Y - PixelOrigin.Y);
                tracks = Track.Windup;
                baseTimer = 96;
                armAge = retractAge = 0;
                armFired = horizontalReady = false;
                raisedArmPosition = previousArm;
                raised = true;
                Set(Phase.Slide);
                break;
            case Phase.Slide:
                if (tracks != Track.Attached) return;
                Velocity = (0, FixedSingle.FromSubpixels(304));
                Set(Phase.Lower);
                break;
            case Phase.Lower:
                if (PixelOrigin.Y < room.Y + 144)
                {
                    Origin += Velocity;
                    if (PixelOrigin.Y < room.Y + 144) break;
                    Origin = new Vector(Origin.X, room.Y + 144 + Origin.Y - PixelOrigin.Y);
                    PlayNativeSound(0x32, "Lower drill");
                    if (top?.Target is not { Alive: true }) verticalReady = true;
                }
                else if (verticalReady)
                {
                    PlayNativeSound(0x32, "Retract drill");
                    Set(Phase.Fold);
                }
                break;
            case Phase.Fold:
                if (age >= 33) Set(Phase.Idle, 1);
                break;
        }
    }

    private void Launch(bool vertical)
    {
        PlayNativeSound(0x34, "Launch drill");
        if (vertical) verticalReady = false;
        else armFired = true;
        Vector muzzle = vertical ? PixelOrigin + (-19, -50) : ArmPosition + (-15, 11);
        if (X3ProjectileSlots.TryCreate(muzzle, out HellCrusherDrill drill))
        {
            drill.Owner = Engine.Entities.GetReferenceTo(this);
            drill.Vertical = vertical;
            if (!vertical) drill.Layer = 1;
            if (vertical) top = Engine.Entities.GetReferenceTo(drill);
            else side = Engine.Entities.GetReferenceTo(drill);
            drill.Spawn();
        }
        // $3C:A8E7 branches straight to the return on a full $1318 bank.
        // The animation marker is spent. No drill exists to signal the arm.
        else if (SnesObjectPoolController.X3EnemyProjectiles(Engine) is not { Pool.HasFree: false })
            Signal(vertical); // Host entity limit, outside the native pool.
    }

    // $06:F375 has six absolute thresholds for the original room at Y = $0500.
    internal int VerticalLinkY(int index) => room.Y.Floor() + 99 - 16 * index;

    internal bool WaitingForDrill => Action == Phase.Lower && PixelOrigin.Y >= room.Y + 144;

    // $39:B511 skips lift, slide and descent. The return still has to signal the fold.
    internal void AbortLift()
    {
        if (Action == Phase.Raise) Set(Phase.Lower);
    }

    internal void Signal(bool vertical)
    {
        if (vertical) verticalReady = true;
        else horizontalReady = true;
    }

    private void AdvanceArm()
    {
        if (Action is not (Phase.Charge or Phase.Slide) && !raised) return;
        // The arm reads the previous animation marker before advancing its script.
        if (++armAge == 20 && !armFired) Launch(vertical: false);
        if (!horizontalReady || !armFired) return;
        if (++retractAge == 1) PlayNativeSound(0x32, "Retract arm");
        if (retractAge >= 19 && tracks == Track.Attached) raised = false;
    }

    // $3C:A763 advances one phase per changed integer X, even if
    // the base moves several pixels. A stopped belt keeps its phase.
    private void UpdateTreads(Vector previous)
    {
        int delta = previous.X.Floor() - BasePosition.X.Floor();
        if (delta != 0) TreadPose = (TreadPose + (delta > 0 ? 1 : 2)) % 3;
    }

    private void AdvanceTracks()
    {
        switch (tracks)
        {
            case Track.Attached:
                BasePosition = new Vector(PixelOrigin.X, BasePosition.Y);
                break;
            case Track.Windup:
                if (age != 0 && --baseTimer == 0) tracks = Track.Outbound;
                break;
            case Track.Outbound:
                var sweep = X3ProjectileTerrain.Probe(Engine.World.ForegroundLayout,
                    BasePosition, BasePosition - (3, 0), new Box(-36, -16, 72, 32), 4, false, 0);
                BasePosition = new Vector(sweep.Position.X, BasePosition.Y);
                if ((sweep.Flags & 2) == 0) break;
                Engine.BeginX3ImpactShake(horizontal: true, duration: 60);
                baseTimer = 120;
                tracks = Track.Hold;
                break;
            case Track.Hold:
                if (--baseTimer == 0) tracks = Track.Return;
                break;
            case Track.Return:
                BasePosition += (3, 0);
                if (BasePosition.X < room.X + 208) break;
                BasePosition = new Vector(room.X + 208, BasePosition.Y);
                tracks = Track.Align;
                break;
            case Track.Align:
                BasePosition -= (1.5, 0);
                if (BasePosition.X.Floor() <= PixelOrigin.X) tracks = Track.Attached;
                break;
        }
    }

    // $06:E855. Column $02 is direct saber contact. The airborne guard
    // and special reactions of Neon Tiger do not belong to this actor.
    private static ReadOnlySpan<byte> DamageTable =>
    [
        1, 1, 16, 2, 8, 4, 1, 1, 1, 1, 2, 128, 0, 1, 128, 1, 1, 1, 1,
        4, 128, 0, 2, 128, 1, 2, 3, 1, 128, 2, 128, 3, 2, 1, 2, 1, 1, 0
    ];

    private static int Reaction(Sprite attacker, FixedSingle damage) =>
        damage > 0 && attacker is INativeWeaponAttack { UsesOriginalWeaponDamage: true,
            WeaponGame: OriginalGame.X3, NativeWeaponIndex: var column } && column < DamageTable.Length
            ? DamageTable[column] : -1;

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage) =>
        Reaction(attacker, damage) switch
        {
            -1 => base.GetWeaponDamage(attacker, damage),
            0x80 => 0,
            var amount => amount
        };

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        if (IgnoreShots) return false;
        int reaction = Reaction(attacker, damage);
        if (reaction is not (0 or 0x80)) return base.OnTakeDamage(attacker, ref damage);
        if (reaction == 0x80 && attacker is Weapon weapon)
        {
            weapon.ReflectionSoundGame = OriginalGame.X3;
            weapon.Reflect();
        }
        damage = 0;
        return false;
    }

    protected override void OnTakeDamagePost(Sprite attacker, FixedSingle damage)
    {
        base.OnTakeDamagePost(attacker, damage);
        if (damage <= 0) return;
        if (Health > 0)
        {
            flash = 96;
            PlayNativeSound(0x21, "Hell Crusher hit");
            return;
        }
        // $3C:A5D4 releases a pending impact restraint on defeat.
        impactWait?.RequestRelease();
        Set(Phase.Defeat);
        CheckTouchingEntities = false;
        HitResponse = HitResponse.IGNORE;
        PaletteName = nameof(HellCrusher);
        Velocity = Vector.NULL_VECTOR;
        nextBurst = defeatTick = 1;
    }

    protected override bool OnBreak() => defeatTick <= 0 && base.OnBreak();
    protected override void OnExplode() { }
    protected override void DropItems() { }

    private void AdvanceDefeat()
    {
        roomDefeat.Update(this, defeatTick);
        EmitX3RoomDefeatSmoke(X3RoomDefeat.Schedule, defeatTick, driftRight: true);
        var state = X3RoomDefeat.Advance(ref defeatTick, ref nextBurst, out int radius);
        if (radius > 0) EmitX3RoomDestructionBurst(1 - radius, 2 * radius - 1);
        if (state == X3RoomDefeat.Step.Hide)
        {
            Visible = false;
            PlayNativeSound(0x29, "Room defeat");
            side?.Target?.Kill();
            top?.Target?.Kill();
        }
        if (state != X3RoomDefeat.Step.Done) return;
        roomDefeat.Release(this, 0x1F);
        Unplace();
        Break();
    }
}
