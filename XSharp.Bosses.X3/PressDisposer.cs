using System.Buffers.Binary;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X3;

/// <summary>X3 $5A. The moving body is BG2. Only its attachments and shots use OBJ.</summary>
public sealed class PressDisposer : Boss, IBackgroundScrollSource, IBackgroundFloodSource
{
    internal const string Sheet = "X3.PressDisposer";
    internal const string ShotSheet = Sheet + ".Shot";
    internal const int Scripts = 0x3FA765;
    private static byte[] scripts;
    public int SurfaceY { get; internal set; }
    public Vector? FloodOrigin => SurfaceY > 0 && !Exploding ? Room + (0, SurfaceY) : null;
    private bool shield, flooded;
    private EntityReference<PressDisposerShot> cargo;
    public PressDisposerControl Control { get; private set; } = new();
    public Vector Room { get; private set; }
    public override bool ControlsDoorIntroduction => true;
    public override bool OwnsWeaponCollisionPass => true;
    public bool ControlsBackground => Alive && !MarkedToRemove;
    // $13:CCE3 toggles BG2 on each visit until +$34 = 1 at $13:CD13.
    protected override X3DefeatSchedule X3Defeat => new(1 + 30 + 1);
    public bool BackgroundVisible => Control.Phase == PressPhase.Defeated ? X3DefeatBackgroundVisible :
        !Invincible || (Engine.FrameCounter & 1) == 0;
    public bool UpperBackgroundOverTerrain => true;
    public bool RepeatHorizontally => false;
    public Vector BackgroundCameraPosition => Room + (-1792, -256 - Control.Offset);

    [Precache]
    internal static void Precache()
    {
        scripts = Engine.PrecacheObjectBank("Objects/X3/PressDisposer.bin", [Sheet, ShotSheet], 149, 54, 0x11F);
        Engine.PrecacheEntityAssets<PressDisposerPart>();
        Engine.PrecacheEntityAssets<PressDisposerShot>();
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
        SpriteSheetName = Sheet;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
        InvincibilityFrames = 60;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Control = new();
        flooded = false;
        SurfaceY = 0;
        cargo = null;
        Room = new(Origin.X.Floor() & ~255, Origin.Y.Floor() & ~255);
        PlaceWithoutCollision(Room + (208, 64));
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        Visible = Animating = false;
        HitResponse = HitResponse.IGNORE;
        var player = Engine.Player;
        player.InputLocked = player.Invincible = true;
        player.StopMoving();
        foreach (var part in Enum.GetValues<PressPart>())
            PressDisposerPart.Attach(this, part);
    }

    protected override void DoPhysics() { }
    protected override void OnPlayBossBattleOST()
    {
        if (Consts.ENABLE_OST) Engine.PlayNativeMusic(SoundGame, 0x1A);
    }

    protected override Box GetHitbox() => shield ? new(-26, -2, 52, 48) : new(-24, -32, 16, 16);
    protected override Box GetCollisionBox() => GetHitbox();

    internal void Cue(byte sound) =>
        Engine.PlayNativeSound(SoundGame, sound, "Press Disposer", GetType().FullName, channelIndex: sound == 0x15 ? 0 : null);

    protected override void OnThink()
    {
        bool dying = Exploding;
        // $13:CCC5 runs map program $0D on the first defeat visit,
        // before $13:CCE6 toggles BG2. The lethal scan keeps the old floor.
        if (dying && ExplodingFrameCounter == 0) Convey(false);
        base.OnThink();
        if (dying)
        {
            if (!Exploding) KillOnNextFrame();
            return;
        }
        if (Engine.Player is not { Alive: true, Dying: false } player) return;
        int fill = Control.Fill;
        bool nozzle = NozzleOpen, tether = TetherOpen, conveyor = Control.ConveyorActive;
        var tip = Room + Control.Tip + Control.TipVelocity;
        bool contact = Control.Tether == TetherPhase.Extending &&
            X3BusterControl.Intersects(tip + new Box(-10, -14, 20, 28), player.Hitbox);
        var load = cargo?.Target;
        var step = Control.Advance(player.Origin - Room, contact,
            canHold: Control.Holding ? player.CaptureOwner == this : player.CanBeCapturedBy(this),
            cargoX: load is { Alive: true, MarkedToRemove: false, IsCargo: true } ? (load.Origin.X - Room.X).Floor() : null,
            flooded: flooded);
        if (fill != Control.Fill)
        {
            // Boss.OnSpawn queues the HUD. Its deferred activation restores
            // Visible=false, so show it when the first fill tick arrives.
            HealthHUD.Visible = true;
            InitializeHealth(Control.Fill);
            Cue(0x15);
        }
        if (Control.Phase == PressPhase.Filling) return;
        if (conveyor != Control.ConveyorActive) Convey(Control.ConveyorActive);
        if (step.Start)
        {
            HitResponse = HitResponse.ACCEPT;
            OnStartBattle();
        }
        PlaceWithoutCollision(Room + (208, 64 + Control.Offset));
        if (NozzleOpen != nozzle) SetNozzle(NozzleOpen);
        if (TetherOpen != tether) SetTether(TetherOpen);
        if (step.Impact)
        {
            Cue(0x49);
            Engine.BeginX3ImpactShake(false, 60);
        }
        if (step.Launch && PressDisposerShot.Fire(this, PressShot.Nozzle) != null) Cue(0x42);
        if (step.Flood && PressDisposerShot.Fire(this, PressShot.Flood) == null) FinishFlood();
        if (step.Drop && PressDisposerShot.Fire(this, PressShot.Cargo) is { } shot)
            cargo = Engine.Entities.GetReferenceTo(shot);
        if (step.Extend) Cue(0x30);
        if (step.Release) player.ReleaseCapture(this, Vector.NULL_VECTOR);
        if (Control.Holding && (player.CaptureOwner == this || player.TryCapture(this)))
            player.SetCapturedPose(this, Room + Control.Tip, false, false);

        if (!player.IsCaptured)
        {
            var victim = player.MountedVehicle ?? player;
            if ((Control.Phase == PressPhase.Descending || step.Impact) &&
                X3BusterControl.Intersects(Origin + new Box(-48, -16, 96, 48), victim.Hitbox))
                Hurt(victim, 32);
            else if (X3BusterControl.Intersects(Hitbox, victim.Hitbox)) Hurt(victim, 6);
        }
        if (!CheckFirstX3Weapon())
        {
            shield = true;
            HitResponse = HitResponse.REFLECT;
            try { CheckFirstX3Weapon(); }
            finally { shield = false; HitResponse = HitResponse.ACCEPT; }
        }
    }

    internal void FinishFlood()
    {
        flooded = true;
        SurfaceY = 176;
    }

    private bool NozzleOpen => Control.Nozzle is NozzlePhase.Broken or NozzlePhase.Outward or NozzlePhase.Inward or NozzlePhase.BetweenShots;
    private bool TetherOpen => Control.Tether != TetherPhase.Hidden;

    // $13:CF6B and $13:CFE6. Patch local cells only, leaving repeated scene templates intact.
    private void Convey(bool active)
    {
        for (int i = 0; i < 14; i++)
        {
            int id = active ? i == 0 ? 0x2A9 : i == 13 ? 0x2AF : 0x2AA :
                i == 0 ? 0x2A : i == 13 ? 0x2C : 0x2B;
            Engine.World.ForegroundLayout.SetMapLocal(Room + (24 + 16 * i, 200) + Consts.WORLD_OFFSET,
                Engine.ResolveLevelMap("ForegroundTilemap", id));
        }
    }

    private void SetNozzle(bool open) => BackgroundPatch(144, 48, 4, open ?
        [0, 0, 0x2E0, 0x2E1, 0, 0, 0x2C3, 0x26C] : [0x2C0, 0x2C1, 0x25B, 0x25C, 0x2D0, 0x2D1, 0x26B, 0x26C]);

    private void SetTether(bool open) => BackgroundPatch(208, 16, 2, open ?
        [0x2C2, 0x23E, 0x2D2, 0x2D3, 0x2E2, 0x2E3] : [0x23D, 0x23E, 0x24D, 0x24E, 0x25D, 0x25E]);

    private void BackgroundPatch(int x, int y, int width, ReadOnlySpan<int> ids)
    {
        var start = Room + (x - 1792, y - 256) + Consts.WORLD_OFFSET;
        for (int i = 0; i < ids.Length; i++)
            Engine.World.BackgroundLayout.SetMapLocal(start + (i % width * 16, i / width * 16),
                Engine.ResolveLevelMap("BackgroundTilemap", ids[i], true));
    }

    internal static bool AcceptDamage(Sprite attacker, ref FixedSingle damage)
    {
        if (NeonTiger.Column(attacker) is not byte column) return true;
        int response = PressDisposerControl.Damage(column);
        if (response is not (0 or 128)) return true;
        if (response == 128 && attacker is Weapon weapon)
        {
            weapon.ReflectionSoundGame = OriginalGame.X3;
            weapon.Reflect();
        }
        damage = 0;
        return false;
    }

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage) =>
        !IgnoreShots && (shield || AcceptDamage(attacker, ref damage)) && base.OnTakeDamage(attacker, ref damage);

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage) =>
        damage > 0 && NeonTiger.Column(attacker) is byte column ? PressDisposerControl.Damage(column) :
            base.GetWeaponDamage(attacker, damage);

    protected override void OnDying()
    {
        Engine.Player?.ReleaseCapture(this, Vector.NULL_VECTOR);
        if (NozzleOpen) SetNozzle(false);
        if (TetherOpen) SetTether(false);
        Control.Defeat();
        HitResponse = HitResponse.IGNORE;
        BeginDefeatMusicFade(1); // $13:C83E precedes the worker's F6/03.
        base.OnDying();
    }
}
