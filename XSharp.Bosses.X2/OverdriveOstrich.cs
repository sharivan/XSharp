using System.Linq;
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
using Body = XSharp.Bosses.X2.OverdriveOstrichControl;

namespace XSharp.Bosses.X2;

public sealed class OverdriveOstrich : X2Maverick, IX2OstrichArena
{
    public override byte RematchCheckpoint => 8;
    // $08:E818, $F160 and $F2C9 all submit through list 4. This
    // orders both projections and the body behind X in either room.
    protected override byte? OriginalObjectQueue => 4;
    // $08:E7F1 selects mode two on admission. The approach passes
    // above BG2 and behind BG1 until the primary body takes over.
    bool IX2OstrichArena.InterleaveMaps => !Rematch && Control.Mode >= Body.State.Approach;
    public override byte? OriginalObjectPriority => !Rematch && Runner is { Active: true }
        ? (byte)0 : base.OriginalObjectPriority;
    private const string Overlay = "Overlay-5E";

    [Precache]
    internal static void Precache()
    {
        OverdriveAtlas.Precache(Engine);
        Engine.PrecacheEntityAssets<OverdriveBlade>();
        Engine.PrecacheEntityAssets<OverdriveIce>();
        Engine.PrecacheNativeSoundContext(OriginalGame.X2);
        Engine.PrecacheNativeSoundContext(OriginalGame.X2, Overlay);
        Engine.PrecacheNativeMusic(OriginalGame.X2, 0x27, 0x1A);
    }

    public Body Control { get; private set; } = new();
    public OverdriveRunnerControl Runner { get; private set; } = new();
    public bool Rematch { get; set; }
    public override bool TakesCrystalHunterDamageWithoutCapture => true;
    public override bool OwnsWeaponCollisionPass => true;
    protected override bool UsesSingleHitFlash => false;
    private bool outside;
    private int carryTicks, carrySpeed;
    private string ownedTrack;

    private bool OwnsMusic => ownedTrack != null &&
        Engine.GetSoundChannelByIndex(3)?.Stream.Source?.Names.Contains(ownedTrack) == true;

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpawnFacedToPlayer = false;
        SpriteSheetName = PaletteName = OverdriveAtlas.Sheet;
        SetAnimationNames("Body", "Runner");
        InitialAnimationName = "Body";
    }

    protected override void OnSpawn()
    {
        PaletteName = OverdriveAtlas.Sheet;
        base.OnSpawn();
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        Visible = Animating = false;
        HitResponse = HitResponse.IGNORE;
        ContactDamage = 4;
        HealthHUD.Visible = false;
        Control.Initialize(Origin, Rematch);
        Runner = new();
        outside = true;
        carryTicks = 0;
        ownedTrack = null;
    }

    protected override void DoPhysics() { } // The body owns both integration and terrain resolution.

    protected override Box GetHitbox() => Control?.Shape switch
    {
        Body.Posture.Running => new(-29, -6, 40, 40),
        Body.Posture.Airborne => new(-17, -33, 42, 58),
        _ => new(-11, -26, 26, 60)
    };

    protected override Box GetCollisionBox() => Control?.Shape switch
    {
        Body.Posture.Running => new(-22, -8, 44, 42),
        Body.Posture.Airborne => new(-27, -33, 54, 58),
        _ => new(-12, -26, 30, 60)
    };

    protected override void OnThink()
    {
        bool dying = X2Dying;
        base.OnThink();
        if (dying)
        {
            // $08:F08D steps the hurt animation before $2A:BFCB, including
            // the opening wait. Group $49 script 21 changes image at tick 5.
            Control.Advance(default(Body.Input) with { DefeatComplete = !X2Dying }, Terrain, NextRandom);
            if (X2Dying) SyncBody();
            else KillOnNextFrame();
            return;
        }

        var player = Engine.Player;
        if (player is not { Alive: true } || player.Health <= 0 || player.Dying) return;

        var camera = Engine.Camera.LeftTop;
        var input = new Body.Input(player.Origin.X.Floor(), player.Origin.Y.Floor(),
            camera.X.Floor(), camera.Y.Floor(), (int)Engine.FrameCounter, Grounded: player.Landed,
            PlayerBusy: player.InputLocked, MusicEnabled: Consts.ENABLE_OST, Outside: outside,
            GraphicsBusy: Control.Mode == Body.State.AwaitRoom && Engine.X2ObjectGraphicsBusy,
            RoomBusy: Control.Mode == Body.State.AwaitRoom && Engine.X2GraphicsTransfersPending,
            AlreadyCleared: Control.Mode == Body.State.AwaitRoom && Engine.GameManager?.Context is CampaignContext campaign &&
                (campaign.DefeatedMavericks.TryGetValue(SoundGame, out var cleared) && cleared.Contains(7) ||
                 Engine.HasNativeStageExitWeapon(SoundGame, 7)));

        if (Control.Mode == Body.State.AwaitPlayer)
        {
            // $08:E722 reads the previous contact. During the rocket
            // fall X first touches down in $1E/02, then stands in $1E/04.
            if (!player.Landed || player.Falling || player.NoClip || player.InputLocked || player.PlayerSpawning ||
                // $08:E72A skips the idle-action check only in stage $07.
                // The last beam visit requests idle but retains its downward
                // speed. $08:E722 still sees the preceding clear contact.
                player.CrossingBossDoor || Rematch && (!player.Standing || player.Velocity.Y > 0) ||
                !TryBeginPlacedEncounter(Rematch))
                return;
        }

        // During this rematch the primary slot ($0D18) precedes both
        // projections ($0D58 and $0D98). It reads their handoff next visit.
        bool opening = Rematch && Control.Mode == Body.State.Approach;
        if (opening)
            input = input with { ApproachResult = Runner.CompletedHandoff };
        else if (Runner.Active)
        {
            input = input with { ApproachResult = Runner.Advance(input) };
            PlayCue(Runner.Sound);
        }
        var result = Control.Advance(input, Terrain, NextRandom, ResolveContacts);
        switch (result.Room)
        {
            case Body.Request.LockPlayer:
                // $08:E740 requests group zero before the room-ready checks.
                // The rematch keeps its own load set.
                if (!Rematch && Engine.CurrentGame == OriginalGame.X2 && Engine.CurrentStage == 7 &&
                    Engine.CurrentLevelPackage?.AvailableResourceStates.Contains(Engine.CurrentResourceState with { ObjectTile = 0 }) == true)
                    Engine.ObjectTile = 0;
                player.InputLocked = true;
                player.Invincible = true;
                player.StopMoving();
                break;
            case Body.Request.LoadIntro:
                // $08:E74E..E77C waits for the room and checks prior completion
                // before choosing the arena restart. Keep the live camera and tiles.
                if (!Rematch && Engine.CurrentGame == OriginalGame.X2 && Engine.CurrentStage == 7 &&
                    Engine.Checkpoints.Count > 3)
                    Engine.RecordRespawnCheckpoint(Engine.Checkpoints[3]);
                break;
            case Body.Request.FinishStage:
                EndPlacedIntroduction();
                NotifyDefeated();
                KillOnNextFrame();
                return;
            case Body.Request.StartBattle:
                // $08:E91A..E961 releases the entrance lock before the
                // camera pass. $1E84/$1E86 also widen the tracking window.
                if (Engine.CurrentGame == OriginalGame.X2 && Engine.CurrentStage == (Rematch ? 12 : 7))
                {
                    X2BossRoom.Control?.SetHorizontalTargets(64, 192);
                    X2BossRoom.SetRoom(Rematch ? new Box(0, 1816, 4096, 224) : new Box(4096, 792, 3840, 224));
                }
                OnStartBattle();
                break;
        }

        if (result.Music != 0 && Engine.PlayNativeMusic(SoundGame, (byte)result.Music))
            ownedTrack = $"Native/X2/Music/{result.Music:X2}";
        PlayCue(result.Sound);

        if (result.CrystalImpact)
            OverdriveIce.Emit(this, result.CrystalOrigin, shatter: false);
        switch (result.Spawn)
        {
            case Body.Emission.IceShards:
                OverdriveIce.Emit(this, result.SpawnOrigin, shatter: true);
                break;
            case Body.Emission.OpeningRunner:
            case Body.Emission.ReturningRunner:
                Runner.Initialize(result);
                break;
            case Body.Emission.SingleBlade:
            case Body.Emission.FiveBlades:
                int count = result.Spawn == Body.Emission.SingleBlade ? 1 : 5;
                for (int i = 0; i < count; i++)
                {
                    OverdriveBlade blade = Engine.Entities.Create<OverdriveBlade>();
                    if (blade == null) break;
                    blade.Launch(this, result, i);
                }
                break;
        }
        if (Rematch && Control.Mode == Body.State.Approach && Runner.Active)
        {
            // $08:F160 and $08:F2C9 each run in the pass that allocated
            // the corresponding role. Role 04 overlaps role 02 briefly.
            Runner.Advance(input, admitChildImmediately: true);
            PlayCue(Runner.Sound);
        }
        if (Control.Mode is Body.State.Fill or Body.State.Hold || result.Room == Body.Request.StartBattle)
        {
            InitializeHealth(Control.Health);
            HealthHUD.Visible = Control.Mode == Body.State.Fill || Control.Health != 0;
        }

        // The approach and the primary body are mutually exclusive. Keep the
        // controller's position independent from the projection of the runner.
        if (Runner.Active)
        {
            bool trail = Rematch && Control.Mode == Body.State.Approach && Runner.TrailVisible;
            Visible = trail || Runner.Visible;
            if (Visible)
            {
                PlaceWithoutCollision(trail ? Runner.TrailOrigin : Runner.Origin);
                Velocity = trail ? Vector.NULL_VECTOR : Runner.Velocity;
                Direction = Runner.Right ? Direction.RIGHT : Direction.LEFT;
                int image = trail ? OverdriveAtlas.RunnerIndex(0x4B, Runner.TrailFrame, 0)
                    : OverdriveAtlas.RunnerIndex(Runner.Group, Runner.Frame, Runner.Scale);
                SetCurrentAnimationByName("Runner", image);
                Animating = false;
            }
            outside = true;
        }
        else
        {
            SyncBody();
            outside = IsOutside(Origin.X.Floor() - input.CameraLeft, Origin.Y.Floor() - input.CameraTop);
            Visible = Control.Mode is >= Body.State.Fall and not (Body.State.Leave or Body.State.Return or Body.State.Finished) && !outside;
        }
        HitResponse = Visible && Control.Mode is >= Body.State.Decide and < Body.State.Dying && !Runner.Active
            ? HitResponse.ACCEPT : HitResponse.IGNORE;
    }

    protected override void OnPlayBossBattleOST() { } // $08:E97C supplies the X2 request.

    private void PlayCue(int command)
    {
        if (command == 0) return;
        Engine.PlayNativeSound(SoundGame, (byte)command, "Overdrive Ostrich", GetType().FullName,
            command >= 0x70 ? Overlay : "Common", channelIndex: command == 0x15 ? 0 : null);
    }

    private void SyncBody()
    {
        PlaceWithoutCollision(Control.Origin);
        Direction = Control.Right ? Direction.RIGHT : Direction.LEFT;
        Velocity = Control.Mode == Body.State.Dying ? Vector.NULL_VECTOR : Control.Velocity;
        SetCurrentAnimationByName("Body", Control.Frame);
        PaletteName = Control.DisplayTint switch
        {
            Body.Tint.Ice when Engine.GetPaletteByName(OverdriveIce.Frozen) != null => OverdriveIce.Frozen,
            Body.Tint.Flash => "flashingPalette",
            _ => OverdriveAtlas.Sheet
        };
        Animating = false;
    }

    private static byte NextRandom() => (byte)Engine.RNG.NextValue();

    // $00:D859 updates the admission byte consumed on the following tick.
    public static bool IsOutside(int dx, int dy) =>
        unchecked((ushort)(dx + 32)) >= 320 || unchecked((ushort)(dy + 16)) >= 256;

    private void ResolveContacts()
    {
        SyncBody();
        var player = Engine.Player;
        if (!outside && !Runner.Active)
        {
            HitResponse = HitResponse.ACCEPT;
            if (IntersectsHitboxes(player))
            {
                var health = player.Health;
                Hurt(player, ContactDamage);
                if (player.Health < health && Control.Mode is Body.State.Run or Body.State.Hop &&
                    Control.Step >= 6 && Control.Right == (Origin.X < player.Origin.X))
                {
                    carryTicks = 32;
                    carrySpeed = (short)(Control.Horizontal + (Control.Horizontal >> 1)) >> 8;
                }
            }

            if (player.Health <= 0 || player.Dying) return;
            foreach (var actor in Engine.Entities)
            {
                if (actor is not Weapon { Alive: true, MarkedToRemove: false } shot ||
                    shot.Shooter != player || !shot.CanHit(this)) continue;
                shot.Hit(this);
                break;
            }
        }
        if (carryTicks > 0 && player.Health > 0 && !player.GodMode && !player.NoClip)
        {
            carryTicks--;
            player.Origin += (carrySpeed, -3);
        }
        else carryTicks = 0;
    }

    private Body.Terrain Terrain(Vector proposed) =>
        OverdriveTerrain.Resolve(proposed, Control.Velocity, Control.Shape,
            Control.Right, Control.HopInFlight, MaterialAt);

    private static CollisionData MaterialAt(int x, int y) =>
        Engine.World.ForegroundLayout.GetMapFrom(new Vector(x, y) + Consts.WORLD_OFFSET)
            ?.CollisionData ?? CollisionData.NONE;

    public static byte Response(int row, int index)
    {
        // $06:F456, $06:F430, $06:F5F7. A reflected shot has its own response.
        if (row == 0) return 0x80;
        if (row == 5) return index switch { 4 => 8, 7 => 0x80, 29 => 1, _ => 0 };
        ReadOnlySpan<byte> ordinary =
        [
            1, 1, 1, 2, 16, 2, 2, 3, 1, 2, 1, 1, 1, 1, 1, 1, 1, 1, 1,
            1, 1, 1, 1, 1, 2, 1, 1, 2, 1, 2, 2, 2, 2, 2, 2, 1, 7, 127
        ];
        return ordinary[index];
    }

    private byte? Response(Sprite attacker) =>
        attacker is INativeWeaponAttack { WeaponGame: OriginalGame.X2, UsesOriginalWeaponDamage: true, NativeWeaponIndex: < 38 } attack
            ? Response(Control.ReceiverRow, attack.NativeWeaponIndex)
            : Control.ReceiverRow == 0 ? (byte)0x80 : Control.ReceiverRow == 5 ? (byte)0 : null;

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        if (IgnoreShots || Exploding) return false;
        if (Response(attacker) == 0x80)
        {
            if (attacker is Weapon weapon)
            {
                weapon.ReflectionSoundGame = SoundGame;
                weapon.Reflect();
            }
            damage = 0;
            return false;
        }
        return base.OnTakeDamage(attacker, ref damage);
    }

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage)
    {
        if (damage > 0 && Response(attacker) is byte code)
            return code == 0x80 ? 0 : code;
        return base.GetWeaponDamage(attacker, damage);
    }

    protected override void OnDamaged(Sprite attacker, FixedSingle damage)
    {
        if (damage <= 0) return;
        Control.AcceptHit(new(Health.Floor(), X2HitFacesRight(attacker), attacker is X2CrystalHunterWeapon));
        // $08:DB0B followed by $08:E9EF. Both target SPC voice 6.
        // The boss command has priority $28 over the weapon's $24.
        if (attacker is INativeWeaponAttack { WeaponGame: OriginalGame.X2, UsesOriginalWeaponDamage: true })
            Engine.ReportSupersededNativeSound(SoundGame, 0x20, 0x21, "Weapon impact", GetType().FullName);
        PlayCue(0x21);
    }

    protected override void OnDeath()
    {
        if (OwnsMusic) Engine.GetSoundChannelByIndex(3).Stop();
        base.OnDeath();
    }
}
