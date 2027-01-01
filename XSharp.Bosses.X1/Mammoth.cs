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
using XSharp.Enemies.X1;
using Phase = XSharp.Bosses.X1.MammothPhase;

namespace XSharp.Bosses.X1;

public sealed class Mammoth : Boss, IMammothFrame, ICameraShakeSource
{
    public bool Fortress { get; set; }
    public override OriginalGame SoundGame => OriginalGame.X1;
    public override bool ControlsDoorIntroduction => true;

    private int? approachScreenX;
    public override (int ScreenX, int MaxStep)? IntroductionCameraFocus =>
        Control?.Phase != Phase.Entrance || approachScreenX is not int focus ? null :
        Control.Step == 8 ? (Engine.Camera.Width.Floor() / 2, 2) : (focus, 8);

    public override bool OwnsWeaponCollisionPass => true;
    protected override bool IsX1Maverick => true;
    protected override byte? OriginalObjectQueue => 6;

    public override bool IsDoorRematchAt(Vector cameraLeftTop) => Fortress && Control.Phase == Phase.Waiting &&
        cameraLeftTop == Origin - new Vector(255, 160);

    internal FlameMammothControl Control { get; private set; }
    internal byte Pose => animation.Frame;
    // Child priority 1 observes the counter after the body's final scatter (tick 313).
    // The ordinary defeat fades alpha instead of ending OBJ submission.
    internal bool RetireAttachedTrunk => Control?.Phase == Phase.Defeat &&
        (UseX1DefeatSequence ? ExplodingFrameCounter >= 314 : FadingControl.FadingLevel.W >= 1);
    internal bool LastTrunkHold => UseX1DefeatSequence && Exploding && ExplodingFrameCounter == 1;
    private NativeSpriteAnimation animation = new();
    private X1HorizontalShakeControl shake = new();
    public Vector CameraShakeOffset => new(0, shake.Offset);
    private EntityReference<MammothTrunk> trunk;
    private int roomLeft, floorY, stun;
    private byte? pending;
    private int customDamage;
    private bool drawn;

    [Precache]
    internal static void Precache()
    {
        MammothAtlas.Precache(Engine);
        Engine.PrecacheEntityAssets<MammothShot>();
        Engine.PrecacheEntityAssets<MammothTrunk>();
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
        SpriteSheetName = PaletteName = MammothAtlas.Sheet;
        SetAnimationNames("Body");
        InitialAnimationName = "Body";
    }

    protected override void OnSpawn()
    {
        PaletteName = MammothAtlas.Sheet;
        base.OnSpawn();
        approachScreenX = null;
        roomLeft = Origin.X.Floor() - 255;
        floorY = Origin.Y.Floor() + 32;
        Control = new((ushort)Origin.X.Floor(), (ushort)Origin.Y.Floor(), Fortress);
        animation = new();
        shake = new();
        trunk = null;
        pending = null;
        customDamage = stun = 0;
        drawn = false;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        Visible = Animating = HealthHUD.Visible = false;
        HitResponse = HitResponse.IGNORE;
        ContactDamage = 4;
    }

    protected override void DoPhysics() { }
    protected override void OnPlayBossBattleOST() { }
    protected override Box GetHitbox() => new(Vector.NULL_VECTOR, (-19, -26), (19, 32));
    protected override Box GetCollisionBox() => GetHitbox();

    internal void PlayCue(byte command) => Engine.PlayNativeSound(SoundGame, command, "Flame Mammoth",
        GetType().FullName, "Common", channelIndex: command == 0x0C ? 0 : null);

    internal static Vector Offset(int x, int y) =>
        new(FixedSingle.FromRawValue(x << 8), FixedSingle.FromRawValue(y << 8));

    internal static byte RandomByte() => (byte)Engine.RNG.NextAccumulatorValue();

    protected override void OnThink()
    {
        shake.Advance();
        bool dying = Exploding;
        base.OnThink();
        if (dying)
        {
            if (!Exploding)
            {
                Control.Advance(new(0, 0, DefeatComplete: true));
                if (Fortress && Consts.ENABLE_OST) X1FortressMusicReturn.Start(0x1C);
                KillOnNextFrame();
            }
            return;
        }

        var player = Engine.Player;
        if (player is not { Alive: true } || Fortress && Engine.Boss != this) return;
        if (stun > 0 && (--stun == 0 || player.NoClip || player.GodMode || player.TakingDamage))
            ReleaseStun();

        var phase = Control.Phase;
        int step = Control.Step, hp = Control.Health;
        bool cleared = phase == Phase.Waiting && !Fortress && Engine.GameManager?.Context is CampaignContext campaign &&
            (campaign.DefeatedMavericks.TryGetValue(SoundGame, out var stages) && stages.Contains(4) ||
             Engine.HasNativeStageExitWeapon(SoundGame, 4));
        if (phase == Phase.Waiting && step == 0 && !cleared && trunk is null)
            trunk = MammothTrunk.Attach(this);
        var bounds = Engine.CameraConstraintsBox;
        var oil = phase == Phase.Combat ? MammothShot.OilSlots(this) : default;
        bool mayShoot = phase == Phase.Combat && step == 2 && Control.Attack is MammothAttack.Fire or MammothAttack.Oil;
        var input = new MammothInput((ushort)player.Origin.X.Floor(), (ushort)(player.Origin.Y - Engine.Camera.LeftTop.Y).Floor(),
            TrunkSlotBusy: trunk is null, PreviouslyCleared: cleared, ShotSlotBusy: mayShoot && !MammothShot.Available,
            PlayerGrounded: player.Landed, PlayerDead: player.Dying,
            StunBlocked: player.NoClip || player.GodMode || player.InputLocked || player.TakingDamage,
            ActiveOil: oil.Count, FirstSlotOilX: oil.First, LeftEdge: (ushort)bounds.Left.Floor(),
            RightEdge: (ushort)bounds.Right.Floor(), Frame: this);
        var result = Control.Advance(input, RandomByte);
        if (Control.Phase == Phase.Removed)
        {
            EndPlacedIntroduction();
            NotifyDefeated();
            KillOnNextFrame();
            return;
        }
        if (result.SpawnTrunk)
        {
            // $87:91F3 requests the same $1E wait as the closing door.
            // Transfer the lock without clearing the saved controller speed.
            player.BeginEncounterHold(this);
            player.InputLocked = player.Invincible = false;
            if (Consts.ENABLE_OST) Engine.PlayNativeMusic(SoundGame, 0x2E);
            // The closing door has already resolved the floor on handoff.
            return;
        }
        // The enemy pass precedes $81:9D5D. At $87:9287 the distance
        // gate suppresses the floor pass on this same tick through HP fill.
        if ((phase == Phase.Waiting || phase == Phase.Entrance && step < 4) &&
            !result.LockPlayer && player.IsEncounterHeldBy(this) &&
            !player.TryAdvanceEncounterConveyor(this, Direction.RIGHT))
        {
            // A custom arena can omit the belt or block the way. Let the
            // player approach manually.
            player.EndEncounterHold(this);
        }
        if (phase == Phase.Waiting) return;
        if (phase == Phase.Entrance && step == 0)
        {
            // $87:924C captures the integer offset before this tick's belt
            // displacement. $87:92C4 recentres at two pixels once HP is full.
            approachScreenX = input.PlayerX - Engine.Camera.LeftTop.X.Floor();
            Engine.SetCameraConstraints(Engine.CameraConstraintsOrigin, Engine.CameraConstraints.ToArray(),
                new CameraConstraintRequest(roomLeft, roomLeft + 368, bounds.Top, bounds.Bottom, CameraConstraintEdges.All));
        }
        if (result.LockPlayer)
        {
            player.InputLocked = player.Invincible = true;
            if (!player.IsEncounterHeldBy(this)) player.StopMoving();
        }
        if (Health != Control.Health) InitializeHealth(Control.Health);
        if (Control.Health > hp)
        {
            HealthHUD.Visible = true;
            PlayCue(0x0C);
        }
        if (result.ReleasePlayer)
        {
            // $87:92EA reopens the collision pass before normal input resumes.
            if (Engine.UpdatePlayerPhysicsBeforeActors)
                player.TryAdvanceEncounterConveyor(this, Direction.RIGHT);
            player.EndEncounterHold(this);
            if (Consts.ENABLE_OST) Engine.PlayNativeMusic(SoundGame, 0x1E);
            OnStartBattle();
        }
        if (phase != Phase.Combat) SyncMotion();
        // $87:9345 faces the player after the weapon scan. $87:934F returns
        // without queueing the selected pose until the first $87:965E visit.
        bool impact = result.StartDefeat && UseX1DefeatSequence;
        if (impact) Direction = Control.Right ? Direction.RIGHT : Direction.LEFT;
        if (result.TrunkAnimation.HasValue)
            animation.Set(MammothAtlas.Scripts, Control.Animation, MammothAtlas.Read);
        else if (phase == Phase.Combat || phase == Phase.Entrance && step == 4)
            animation.Advance(0xAF0000, MammothAtlas.Read);
        Visible = !impact;
        SetCurrentAnimationByName("Body", Pose);
        Animating = false;
        PaletteName = result.Blink ? "flashingPalette" : MammothAtlas.Sheet;
        bool wasDrawn = drawn;
        var view = Origin - Engine.Camera.LeftTop;
        // X1 $82:80B4 sets the draw flag with margins around the native viewport.
        drawn = view.X >= -32 && view.X < Engine.Camera.BoundingBox.Width + 32 &&
            view.Y >= -16 && view.Y < Engine.Camera.BoundingBox.Height + 16;
        trunk?.Target?.Follow(result.TrunkAnimation, result.DetachTrunk);
        if (result.Spawn is { } shot) MammothShot.Launch(this, shot);
        if (result.Shake != 0)
        {
            shake.Begin(result.Shake, 3, 1);
            PlayCue(0x4D);
        }
        if (result.Stun != 0)
        {
            player.BeginEncounterHold(this);
            stun = result.Stun;
        }
        if (phase == Phase.Combat && Control.Attack == MammothAttack.Reverse && step == 2 && Control.Step == 4)
            PlayCue(0xA1);
        if (result.StageScript is byte script)
        {
            var maps = MammothBelts.Maps(Fortress, script);
            for (int i = 0; i < maps.Length; i++)
                Engine.World.ForegroundLayout.SetMapLocal(new Vector(roomLeft + 16 + 16 * i, floorY) + Consts.WORLD_OFFSET,
                    Engine.ResolveLevelMap("ForegroundTilemap", maps[i]));
        }
        if (Control.Health < hp) PlayCue(0x13);
        if (result.StartDefeat)
        {
            ReleaseStun();
            MammothShot.Clear(this);
            // Die freezes subsequent actors immediately, including the falling
            // trunk which should finish the current pass on the lethal hit.
            if (UseX1DefeatSequence && trunk?.Target is { Alive: true, Detached: true } falling)
                falling.AdvanceFall();
            Die();
            return;
        }
        if (result.ContactCheck && wasDrawn && !player.NoClip)
        {
            var target = player.MountedVehicle ?? player;
            if (IntersectsHitboxes(target)) Hurt(target, ContactDamage);
        }
    }

    protected override void OnX1DefeatBody(bool holding, bool submit)
    {
        // The child still gets one normal pass before the restricted sweep.
        if (holding && Engine.FreezingSpritesFrameCounter == 1)
            trunk?.Target?.AdvanceBeforeHold();
    }

    private void ReleaseStun()
    {
        Engine.Player?.EndEncounterHold(this);
        stun = 0;
    }

    private void SyncMotion()
    {
        Direction = Control.Right ? Direction.RIGHT : Direction.LEFT;
        PlaceWithoutCollision(Offset(Control.X256, Control.Y256));
        Velocity = Offset(Control.Horizontal, -Control.Upward);
    }

    internal static MammothTerrain Terrain(Vector old, int x, int y, short upward, bool airborne, bool right, X1TerrainCollider shape)
    {
        var t = X1EnemyTerrain.Resolve(Offset(x, y), (ushort)old.X.Floor(), (ushort)old.Y.Floor(),
            upward, 0, airborne ? (byte)255 : (byte)0, right, shape, p => (byte)(Engine.World.ForegroundLayout.GetMapFrom(
                new Vector(p.X, p.Y) + Consts.WORLD_OFFSET)?.CollisionData ?? CollisionData.NONE));
        return new((t.Contact & 4) != 0, (t.Contact & 3) != 0, (t.Contact & 8) != 0,
            t.Origin.X.RawValue >> 8, t.Origin.Y.RawValue >> 8);
    }

    MammothTerrain IMammothFrame.Probe(FlameMammothControl body)
    {
        bool jumping = body.Phase == Phase.Combat && body.Attack == MammothAttack.Jump && body.Step is 4 or 6;
        return Terrain(Origin, body.X256, body.Y256, jumping ? body.Upward : (short)0, jumping,
            body.Right, new(0, 3, 19, 29, 6));
    }

    MammothInput IMammothFrame.AfterMotion(MammothInput input)
    {
        SyncMotion();
        HitResponse = HitResponse.ACCEPT;
        if (drawn && pending == null && customDamage == 0 && !input.PlayerDead) CheckOriginalWeapons(stopAfterContact: true);
        var resolved = input with { WeaponColumn = pending, CustomDamage = customDamage };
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
        if (Exploding || IgnoreShots || Control.Phase != Phase.Combat || pending != null || customDamage != 0) return false;
        if (Control.HitClock > 0 && Column(attacker) != 27)
        {
            if (attacker is Weapon shot) NotifyBlockedWeapon(shot);
            damage = 0;
            return false;
        }
        return base.OnTakeDamage(attacker, ref damage);
    }

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage) =>
        damage > 0 && Column(attacker) is byte column
            ? FlameMammothControl.Damage(column, Control.HitClock != 0) : base.GetWeaponDamage(attacker, damage);

    protected override void OnDamaged(Sprite attacker, FixedSingle damage)
    {
        if (damage <= 0) return;
        pending = Column(attacker);
        if (!pending.HasValue) customDamage = Control.Health - Health.Floor();
    }

    protected override bool OnBreak() => false;

    protected override void OnDeath()
    {
        ReleaseStun();
        MammothShot.Clear(this);
        trunk?.Target?.Kill();
        base.OnDeath();
    }
}
