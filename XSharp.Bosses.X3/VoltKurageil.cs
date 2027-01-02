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

/// <summary>Doppler II, stream 11. The core occupies BG2 and the ports use OBJ.</summary>
public sealed class VoltKurageil : Boss, IBackgroundScrollSource, IStagePaletteFlash
{
    internal const string Sheet = "X3.VoltKurageil", Parts = Sheet + ".Parts";
    private static byte[] scripts;
    private bool returned;
    public VoltKurageilControl Control { get; private set; } = new();
    public Vector Room { get; private set; }
    // $3C:B637 saves the 128 background colors. $3C:BE8F drives
    // $02:E016 until black, then restores the palette after the walk.
    public StagePaletteFlashStep Flash => !Alive ? default : Control.Phase switch
    {
        KurageilPhase.Entrance => new(System.Math.Min(31, 32 - Control.Timer), StagePaletteDirection.ToBlack),
        KurageilPhase.Approach => new(31, StagePaletteDirection.ToBlack),
        KurageilPhase.Transition => new(System.Math.Max(0, Control.Timer - 1), StagePaletteDirection.ToBlack),
        _ => default
    };
    public override bool ControlsDoorIntroduction => true;
    public override bool OwnsWeaponCollisionPass => true;
    public bool ControlsBackground => Alive && !MarkedToRemove;
    // The encounter replaces the ordinary scenery page at $5800.
    public bool BackgroundVisible => false;
    protected override bool UsesX3BackgroundPage => true;
    // $3C:BBDF seeds 30 and $3C:BBE7 toggles the core on every visit.
    protected override X3DefeatSchedule X3Defeat => new(1 + 30 + 1);
    public bool RepeatHorizontally => false;
    public Vector BackgroundCameraPosition => Engine.Camera.LeftTop - Origin + (128, 107);

    [Precache(PerLevel = true)]
    internal static void Precache()
    {
        const int page = 32 + 150 * 32;
        byte[] bank = Engine.PrecacheObjectBank("Objects/X3/VoltKurageil.bin", [Parts],
            207, 78, page + 2048 + 0x480, maxHeight: 128);
        scripts = bank[^0x480..];
        var pages = VoltKurageilControl.BackgroundPages(bank.AsSpan(page, 2048), scripts.AsSpan(0x18C));
        Engine.PrecacheBackgroundPages(Sheet, bank, 0x1AD, 150, pages, 128, 107, indexed: true);
        Engine.PrecacheEntityAssets<KurageilAttachment>();
        Engine.PrecacheEntityAssets<VoltKurageilShot>();
        Engine.PrecacheNativeSoundContext(OriginalGame.X3);
        Engine.PrecacheNativeMusic(OriginalGame.X3, 0x27, 0x1A);
    }

    internal static int Read(int address, bool single)
    {
        var bytes = scripts.AsSpan(address - VoltKurageilControl.Script);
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

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Control = VoltKurageilControl.EnterChamber();
        returned = false;
        Room = new(Origin.X.Floor() & ~255, Origin.Y.Floor() & ~255);
        PlaceWithoutCollision(Room + Control.Position(KurageilPort.None));
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        Visible = Animating = HealthHUD.Visible = false;
        HitResponse = HitResponse.IGNORE;
        var player = Engine.Player;
        player.InputLocked = player.Invincible = true;
        player.StopMoving();
        // $3C:B627. This boss owns the entrance and therefore bypasses
        // the shared door cue. $3C:B7B0 selects battle only after fill.
        if (Consts.ENABLE_OST) Engine.PlayNativeMusic(SoundGame, 0x27);
    }

    protected override void DoPhysics() { }
    protected override void OnPlayBossBattleOST()
    {
        if (Consts.ENABLE_OST) Engine.PlayNativeMusic(SoundGame, 0x1A);
    }

    protected override Box GetHitbox() => new(-48, -40, 96, 80);
    protected override Box GetCollisionBox() => GetHitbox();

    internal void NotifyReturn() => returned = true;

    protected override void OnThink()
    {
        bool dying = Exploding;
        base.OnThink();
        if (dying)
        {
            Visible = Exploding && X3DefeatBackgroundVisible;
            if (!Exploding) KillOnNextFrame();
            return;
        }
        if (Engine.Player is not { Alive: true, Dying: false } player) return;

        var previous = Control.Phase;
        int fill = Control.Fill;
        if (previous == KurageilPhase.Approach && player.ScriptedWalking) return;
        var step = Control.Advance(player.Origin - Room, Read, returned);
        if (previous == KurageilPhase.Entrance)
        {
            if (Control.Phase == KurageilPhase.Approach)
                player.WalkTo(new(Room.X + 249, player.Origin.Y), null);
            return;
        }
        if (previous == KurageilPhase.Approach)
        {
            if (Control.Phase == previous) return;
            player.Origin = new(Room.X + 248, player.Origin.Y);
            player.StopMoving();
            foreach (var port in Enum.GetValues<KurageilPort>())
                if (port != KurageilPort.None) KurageilAttachment.Attach(this, port);
        }
        PlaceWithoutCollision(Room + Control.Position(KurageilPort.None));
        Visible = !Invincible || (Engine.FrameCounter & 1) == 0;
        if (step.Patch is int patch)
        {
            SetCurrentAnimationByName("Original", patch < 5 ? patch + 1 : 0);
            Animating = false;
        }
        if (previous == KurageilPhase.Transition && Control.Phase == KurageilPhase.Fill)
            HealthHUD.Visible = true;
        if (Control.Fill != fill) InitializeHealth(Control.Fill);
        // $3C:B792 and $3C:B932 write the requested camera minimum
        // ($1E78). Keep the room trigger's other three edges intact.
        var top = Room.Y + 200;
        if (Control.Fill > 0 && Engine.CameraConstraintsBox.Top != top)
            Engine.SetCameraConstraints(Room, [], new CameraConstraintRequest(0, 0, top, 0, CameraConstraintEdges.Top));
        if (step.Sound != 0)
            Engine.PlayNativeSound(SoundGame, step.Sound, "Volt Kurageil", GetType().FullName,
                channelIndex: step.Sound == 0x15 ? 0 : null);
        if (step.Started)
        {
            Invincible = false;
            HitResponse = HitResponse.ACCEPT;
            OnStartBattle();
        }
        if (!Control.Fighting) return;
        if (step.Shot != KurageilShot.None)
        {
            returned = false;
            var origin = Room + Control.Position(Control.Port);
            int aim = BlastHornetControl.Aim(origin, player.Origin);
            if (step.Shot == KurageilShot.Spiral)
                for (int i = 0; i < 3; i++) VoltKurageilShot.Fire(this, origin, step.Shot, i, aim);
            else if (!VoltKurageilShot.Fire(this, origin, step.Shot, step.Index, aim))
                returned = step.Shot == KurageilShot.Returning;
        }
        var victim = player.MountedVehicle ?? player;
        if (X3BusterControl.Intersects(Hitbox, victim.Hitbox)) Hurt(victim, 6);
        CheckFirstX3Weapon();
    }

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        if (!Control.Fighting) return false;
        int response = NeonTiger.Column(attacker) is byte column ? VoltKurageilControl.Damage(column) : -1;
        if (response is 0 or 128)
        {
            if (response == 128 && attacker is Weapon weapon)
            {
                weapon.ReflectionSoundGame = SoundGame;
                weapon.Reflect();
            }
            damage = 0;
            return false;
        }
        return base.OnTakeDamage(attacker, ref damage);
    }

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage) =>
        damage > 0 && NeonTiger.Column(attacker) is byte column ? VoltKurageilControl.Damage(column) :
            base.GetWeaponDamage(attacker, damage);

    protected override void OnDying()
    {
        Control.Defeat();
        HitResponse = HitResponse.IGNORE;
        SetCurrentAnimationByName("Original", 0);
        Animating = false;
        Visible = true;
        base.OnDying();
    }
}

public sealed class KurageilAttachment : Sprite
{
    private EntityReference<VoltKurageil> owner;
    public KurageilPort Port { get; private set; }

    [Precache]
    internal static void Precache() { }

    internal static void Attach(VoltKurageil boss, KurageilPort port)
    {
        if (!Engine.Entities.TryCreate<KurageilAttachment>(out var reference)) return;
        var part = reference.Target;
        part.owner = Engine.Entities.GetReferenceTo(boss);
        part.Port = port;
        part.Origin = boss.Room + boss.Control.Position(port);
        part.Spawn();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = VoltKurageil.Parts;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = KillOnOffscreen = false;
        Visible = Animating = false;
    }

    protected override void DoPhysics() { }
    protected override void OnThink()
    {
        base.OnThink();
        if (owner?.Target is not { Alive: true, MarkedToRemove: false, Exploding: false } boss)
        {
            Kill();
            return;
        }
        PlaceWithoutCollision(boss.Room + boss.Control.Position(Port));
        Direction = Port is KurageilPort.UpperRight or KurageilPort.LowerRight ? Direction.RIGHT : Direction.LEFT;
        Visible = boss.Control.SubmittedPort == Port;
        if (!Visible) return;
        SetCurrentAnimationByName("Original", boss.Control.SubmittedFrame + (Port >= KurageilPort.LowerLeft ? 19 : 0));
        Animating = false;
    }
}
