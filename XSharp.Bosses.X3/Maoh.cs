using System.Buffers.Binary;
using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Engine.Levels;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X3;

/// <summary>X3 stage 00 boss. BG2 supplies the face and chassis. The
/// vulnerable eye and both arms are separate objects in bank $45.</summary>
public sealed class Maoh : Boss, IMaohBattle, ICameraShakeSource
{
    internal const string Sheet = "X3.Maoh";
    internal const int Scripts = 0x3FACB1;
    private static byte[] scripts;
    private NativeSpriteAnimation animation = new();
    private SteppedShakeControl shake = new();
    private EntityReference<X3CameraBoundsController> cameraLimits;
    private EntityReference<ParallaxPlane> plane;
    private EntityReference<BackgroundFollow> follow;
    private EntityReference<MaohArm>[] parts = new EntityReference<MaohArm>[8];
    private Vector background;
    private int setup, recovery;
    private bool departing, completed;
    private IMaohStage? Room => Engine.Entities.OfType<IMaohStage>().SingleOrDefault();

    public MaohControl Control { get; private set; } = new();
    public bool CameraShakeActive => shake.Active;
    public Vector CameraShakeOffset => new(0, shake.Offset);
    public Vector GetBackgroundShakeOffset(Vector foreground) => new(0, foreground.Y / 2);
    public override bool ControlsDoorIntroduction => true;
    public override bool OwnsWeaponCollisionPass => true;
    protected override byte? OriginalObjectQueue => 6;
    public override byte? OriginalObjectPriority => 2;
    public override byte? OriginalObjectPalette => 4;
    protected override int? DamageFlashTicks => recovery;
    protected override X3DefeatSchedule X3Defeat => new(2, 250);

    [Precache]
    internal static void Precache()
    {
        scripts = Engine.PrecacheObjectBank("Objects/X3/Maoh.bin", [Sheet], 201, 19, 0x89,
            dynamicTileCount: 0, maxHeight: 72, indexedSheetCount: 1);
        Engine.PrecacheEntityAssets<MaohArm>();
        Engine.PrecacheEntityAssets<MaohDebris>();
        Engine.PrecacheNativeSoundContext(OriginalGame.X3);
        Engine.PrecacheNativeMusic(OriginalGame.X3, 0x1A);
    }

    internal static int Read(int address, bool single)
    {
        var bytes = scripts.AsSpan(address - Scripts);
        return single ? bytes[0] : BinaryPrimitives.ReadUInt16LittleEndian(bytes);
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpawnFacedToPlayer = false;
        SpriteSheetName = PaletteName = Sheet;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
        InvincibilityFrames = 60;
    }

    public override void Spawn()
    {
        // Camera marker 93 reserves $0D18 during the crossing. Keep the
        // actor dormant until the closing door dispatches its first visit.
        if (SpawnOnNear)
        {
            Unplace();
            if (CameraEventSlotAddress != 0 && !Engine.BossBattle) return;
        }
        base.Spawn();
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        Visible = Animating = HealthHUD.Visible = departing = completed = false;
        HitResponse = HitResponse.IGNORE;
        ContactDamage = recovery = 0;
        Control = new();
        animation = new();
        shake = new();
        Array.Clear(parts);
        var limits = Engine.Entities.OfType<X3CameraBoundsController>().FirstOrDefault();
        cameraLimits = limits == null ? null : Engine.Entities.GetReferenceTo(limits);
        var parallax = Engine.Entities.OfType<ParallaxPlane>().SingleOrDefault(p => p.BackgroundRisePixels > 0);
        plane = parallax == null ? null : Engine.Entities.GetReferenceTo(parallax);
        background = parallax?.BackgroundOffset ?? default;
        var outside = Engine.Entities.OfType<BackgroundFollow>().FirstOrDefault(p => p.ControlsBackground);
        follow = outside == null ? null : Engine.Entities.GetReferenceTo(outside);
        setup = 3;
        if (Room is { } scene) scene.BeginApproach();
        else Engine.Player.InputLocked = Engine.Player.Invincible = true;
    }

    protected override void DoPhysics() { }
    protected override Box GetHitbox() => new(-16, -16, 32, 32);
    protected override Box GetCollisionBox() => GetHitbox();
    protected override void OnPlayBossBattleOST()
    {
        if (Consts.ENABLE_OST) Engine.PlayNativeMusic(SoundGame, 0x1A);
    }

    private void Cue(byte command) =>
        Engine.PlayNativeSound(SoundGame, command, "Maoh", GetType().FullName, channelIndex: command == 0x15 ? 0 : null);

    private void Construct()
    {
        // $02:EF5C then $02:EF75. The first free record is the right fist.
        ReadOnlySpan<int> order = [1, 0, 2, 3, 4, 5, 6, 7];
        for (int i = 0; i < order.Length; i++)
        {
            if (!CameraEventSpawner.TryCreateX3Enemy(Origin, out MaohArm arm)) break;
            parts[i] = Engine.Entities.GetReferenceTo(arm);
            arm.Attach(this, order[i]);
        }
    }

    private void CloseEntrance()
    {
        const int left = MaohControl.Home - 128;
        if (Engine.NoCameraConstraints || Engine.Camera.NoConstraints) return;
        if (cameraLimits?.Target?.TryRequestMinimumX(left) == true) return;
        var bounds = Engine.CameraConstraintsBox;
        if (bounds.Left < left && bounds.Right >= left + Engine.Camera.Width)
            Engine.CameraConstraintsBox = new Box(left, bounds.Top, bounds.Right - left, bounds.Height);
    }

    protected override void OnThink()
    {
        bool dying = Exploding;
        base.OnThink();
        // The display keeps the near edge in place through the very
        // last defeat pass. It can advance again on Zero's first visit.
        if (dying) CloseEntrance();
        if (departing) return;
        shake.Advance();
        if (dying)
        {
            // $00:96F6 publishes palette phase 4 one pass before
            // $1EA4 returns to the normal plane.
            if (ExplodingFrameCounter == X3Defeat.PaletteVisit + 370 && plane?.Target is { } parallax)
            {
                parallax.BackgroundOffset = background;
                parallax.RestoreBackground();
            }
            foreach (var part in parts)
                part?.Target?.Separate(ExplodingFrameCounter - X3Defeat.HideVisit);
            return;
        }
        if (Engine.Player is not { Alive: true, Dying: false } player) return;
        // Place the parts one pass before their first update, so the
        // children are live on $02:EF5C's visit in either allocation mode.
        if (setup > 1)
        {
            if (--setup == 1) Construct();
            return;
        }

        var camera = Engine.WorldCameraLeftTop;
        var bg = plane?.Target;
        var prior = Control.State;
        int fill = Control.Fill;
        var scene = prior == MaohControl.Phase.Waiting ? Room : null;
        int scroll = (scene is { UsesBossPlane: false } ? follow?.Target?.BackgroundCameraPosition :
            bg?.BackgroundCameraPosition)?.X.Floor() ?? 0;
        var step = Control.Advance(player.Origin, camera.X.Floor(), scroll,
            setup == 0 && (scene?.RoomReady ?? true), player.X3LogicCounter, NextRandom);
        if (setup == 1)
        {
            // The first body visit initializes the unprojected receiver.
            // $02:E876 submits the eye on the next one.
            setup = 0;
            animation.Set(Scripts, 2, Read);
            PlaceWithoutCollision(new Vector(MaohControl.Home, Control.Y));
            AdvanceParts();
            return;
        }
        Visible = true;
        if (step.Shake) BeginPulse(128);
        if (step.Cue != 0) Cue(step.Cue);
        if (prior != Control.State && Control.State == MaohControl.Phase.Filling)
        {
            HealthHUD.Visible = true;
            animation.Set(Scripts, 3, Read);
        }
        if (fill != Control.Fill) InitializeHealth(Control.Fill);
        if (step.Start)
        {
            animation.Set(Scripts, 4, Read);
            OnStartBattle();
            Room?.EndApproach();
        }
        if (bg != null && prior >= MaohControl.Phase.Choosing)
            bg.BackgroundOffset = background + (0, Control.Lift);
        PlaceWithoutCollision(Control.Origin);
        animation.Advance(0x3F0000, Read);
        SetCurrentAnimationByName("Original", animation.Frame);
        Animating = false;
        HitResponse = Control.AcceptsShots ? HitResponse.ACCEPT : HitResponse.IGNORE;
        if (Control.AcceptsShots)
        {
            // $02:E8C7 runs only for actions $08..$0E. The one dispatch
            // back to $06 lets the door's pending region take effect.
            CloseEntrance();
            if (recovery != 0) recovery--;
            CheckFirstX3Weapon();
            if (Exploding) return;
        }
        AdvanceParts();
    }

    private void AdvanceParts()
    {
        foreach (var part in parts)
            if (part?.Target is { Alive: true, MarkedToRemove: false } arm)
                arm.Advance(this);
    }

    private static byte NextRandom() => (byte)Engine.RNG.NextValue();

    internal static CollisionData Material(int x, int y) =>
        Engine.World.ForegroundLayout.GetMapFrom(new Vector(x, y) + Consts.WORLD_OFFSET)?.CollisionData ?? CollisionData.NONE;

    private void BeginPulse(byte duration)
    {
        shake.Begin(duration, 2, 1);
        shake.Advance(); // The request visit already consumes the first tick.
    }

    internal void Impact()
    {
        Cue(0x49);
        BeginPulse(30);
    }

    internal static void BreakFloor(int x, int y)
    {
        var layout = Engine.World.ForegroundLayout;
        MaohFloor.Break(x, y,
            (px, py) => layout.GetMapFrom(new Vector(px, py) + Consts.WORLD_OFFSET)?.ID ?? 0,
            (px, py, id) => layout.SetMapLocal(new Vector(px, py) + Consts.WORLD_OFFSET, Engine.ResolveLevelMap("ForegroundTilemap", id)));
    }

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        if (IgnoreShots || Exploding || departing || !Control.AcceptsShots) return false;
        int response = NeonTiger.Column(attacker) is byte column ? MaohControl.Response(recovery > 0 ? 1 : 16, column) : -1;
        if (response is 0 or 128)
        {
            if (attacker is Weapon weapon)
            {
                if (response == 128)
                {
                    weapon.ReflectionSoundGame = SoundGame;
                    weapon.Reflect();
                }
                else NotifyBlockedWeapon(weapon);
            }
            damage = 0;
            return false;
        }
        return recovery <= 0 && base.OnTakeDamage(attacker, ref damage);
    }

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage) =>
        damage > 0 && NeonTiger.Column(attacker) is byte column ? MaohControl.Response(16, column) :
            base.GetWeaponDamage(attacker, damage);

    protected override void OnDamaged(Sprite attacker, FixedSingle damage)
    {
        recovery = 60;
        base.OnDamaged(attacker, damage);
    }

    protected override void OnDying()
    {
        recovery = 0;
        HitResponse = HitResponse.IGNORE;
        foreach (var part in parts) part?.Target?.Disarm();
        base.OnDying();
    }

    protected override void NotifyDefeated()
    {
        if (departing) return;
        departing = true;
        HealthHUD.Visible = false;
        if (Room is { } room) room.BeginDeparture();
        else CompleteDeparture();
    }

    public void CompleteDeparture()
    {
        if (!departing || completed || MarkedToRemove) return;
        completed = true;
        base.NotifyDefeated();
        KillOnNextFrame();
    }
}
