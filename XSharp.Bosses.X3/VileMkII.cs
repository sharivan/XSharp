using System;
using System.Buffers.Binary;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Math.Geometry;

namespace XSharp.Bosses.X3;

public sealed class VileMkII : Boss, IStagePaletteFlash
{
    internal const string Armor = "X3.Vile.Armor", Rider = "X3.Vile.Rider", Pilot = "X3.Vile.Pilot";
    internal const string Kangaroo = "X3.Vile.Kangaroo", FortressRider = "X3.Vile.FortressRider";
    private static byte[] armor, pilot, kangaroo, fortressRider;
    // $07:956A, $05:A92D and $05:AC19 request $1A, $1B and $1C.
    // Keep each terminator and the native page, speaker and delay commands.
    private const int Challenge = 0x2F8, Farewell = Challenge + 244, Introduction = Farewell + 101;
    private int lastColumn;
    private EntityReference<BossDoor> exitDoor;
    private EntityReference<X3CapsuleDialogueHUD> dialogue;
    public VileMkIIControl Control { get; private set; } = new();
    public int WhiteSteps => Control.WhiteSteps;
    // After the message clears, $05:A953 handles flags before $A978 can
    // run. The fortress controller owns the final 30 before opening its door.
    protected override X3DefeatSchedule X3Defeat => new(2, ExitDelay: Control.Fortress ? 0 : 30);
    public override byte? OriginalObjectPalette => 4;
    public Vector Room { get; private set; }
    public override bool ControlsDoorIntroduction => true;
    public override bool OwnsWeaponCollisionPass => true;

    [Precache(PerLevel = true)]
    internal static void Precache()
    {
        armor = Engine.PrecacheObjectBank("Objects/X3/VileArmor.bin",
            [Armor, Rider, Armor + ".Shot"], 175, 43 + 45, Introduction + 166,
            dynamicTileCount: 64, maxHeight: 64, indexedSheetCount: 2);
        pilot = Engine.PrecacheObjectBank("Objects/X3/VilePilot.bin",
            [Pilot, Pilot + ".Shot"], 169, 16 + 29, 0x191,
            dynamicTileCount: 64, maxHeight: 64, indexedSheetCount: 1);
        Engine.PrecacheEntityAssets<X3CapsuleDialogueHUD>();
        Engine.PrecacheEntityAssets<VileArmorPart>();
        Engine.PrecacheEntityAssets<VileMkIIShot>();
        Engine.PrecacheEntityAssets<VileFlameTrail>();
        Engine.PrecacheEntityAssets<VilePulseOrb>();
        Engine.PrecacheNativeSoundContext(OriginalGame.X3);
        // The stage presets $17 and $2C leave the $60 effects resident.
        Engine.PrecacheNativeSoundContext(OriginalGame.X3, "Overlay-60");
        Engine.PrecacheNativeMusic(OriginalGame.X3, 0x22);
        if (Engine.CurrentStage == 9)
        {
            kangaroo = Engine.PrecacheObjectBank("Objects/X3/VileKangaroo.bin", [Kangaroo], 128, 6, 0xBB);
            fortressRider = Engine.PrecacheObjectBank("Objects/X3/VileRider.bin", [FortressRider], 112, 10, 0x11B);
            Engine.PrecacheNativeMusic(OriginalGame.X3, 0x1A);
            Engine.PrecacheNativeMusic(OriginalGame.X3, 0x2C);
        }
    }

    internal static int Read(int address, bool single)
    {
        var bytes = address >= VileMkIIControl.KangarooScript ? kangaroo.AsSpan(address - VileMkIIControl.KangarooScript)
            : address < VileMkIIControl.PilotScript ? fortressRider.AsSpan(address - VileMkIIControl.RiderScript)
            : address >= VileMkIIControl.ArmorScript ? armor.AsSpan(address - VileMkIIControl.ArmorScript)
            : pilot.AsSpan(address - VileMkIIControl.PilotScript);
        return single ? bytes[0] : BinaryPrimitives.ReadUInt16LittleEndian(bytes);
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpawnFacedToPlayer = false;
        SpriteSheetName = Pilot;
        PaletteName = Pilot;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
        InvincibilityFrames = 60;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Control = Engine.CurrentStage == 9 ? VileMkIIControl.InFortress() : new();
        lastColumn = -1;
        exitDoor = null;
        Room = new(Origin.X.Floor() & ~255, Origin.Y.Floor() & ~255);
        if (Control.Fortress)
        {
            var door = Engine.Entities.OfType<BossDoor>().FirstOrDefault(d => d.Origin == Room + (248, 55));
            if (door != null)
            {
                door.Lock();
                exitDoor = Engine.Entities.GetReferenceTo(door);
            }
        }
        PlaceWithoutCollision(Room + (Control.X, Control.Y));
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        Visible = Animating = HealthHUD.Visible = false;
        HitResponse = HitResponse.IGNORE;
        LockPlayer();
        VileArmorPart.Attach(this, false);
        VileArmorPart.Attach(this, true);
    }

    private static void LockPlayer()
    {
        var player = Engine.Player;
        player.InputLocked = player.Invincible = true;
        player.StopMoving();
    }

    protected override void DoPhysics() { }
    protected override void OnPlayBossBattleOST()
    {
        if (Consts.ENABLE_OST) Engine.PlayNativeMusic(SoundGame, Control.Fortress ? (byte)0x1A : (byte)0x22);
    }

    protected override Box GetHitbox() => Control.Pilot ? new(-18, -24, 36, 48) :
        Control.Fortress ? new(-32, -32, 64, 64) : new(-28, -24, 56, 64);
    protected override Box GetCollisionBox() => GetHitbox();

    protected override void OnThink()
    {
        bool dying = Exploding;
        base.OnThink();
        if (dying)
        {
            if (!Exploding && !Control.Fortress) KillOnNextFrame();
            return;
        }
        if (Engine.Player is not { Alive: true, Dying: false } player) return;

        var previous = Control.Phase;
        // $05:AF56 runs this before every wait, including the final handoff.
        if (previous == VilePhase.Wreck)
            EmitX3DestructionBurst(-16, -16, 0x24, 7);
        int fill = Control.Fill;
        var session = Engine.GameManager?.Context;
        var step = Control.Advance(player.Origin - Room, static () => (byte)Engine.RNG.NextValue(), Read,
            speaking: dialogue?.Target is { Spawning: true } or { Alive: true, MarkedToRemove: false },
            snared: player.CaptureOwner == this, canGrab: player.CaptureOwner == this || player.CanBeCapturedBy(this),
            taskClock: player.X3TaskCounter, logicClock: player.X3LogicCounter,
            fortressIntroductionSeen: (session?.X3BossIntroductions & X3BossIntroduction.VileFortress) ==
                X3BossIntroduction.VileFortress);
        if (previous != Control.Phase)
        {
            // $07:9563 sets the latch before allocating $1A. The other
            // armor in stage 14 and the departure message have no such gate.
            if (Control.Fortress && Control.Phase == VilePhase.Dialogue && session != null)
                session.X3BossIntroductions |= X3BossIntroduction.VileFortress;
            if ((Control.Phase == VilePhase.Dialogue || Control.Phase == VilePhase.Departure && Control.Destroyed)
                && Engine.Entities.TryCreate<X3CapsuleDialogueHUD>(out dialogue))
            {
                var d = dialogue.Target;
                d.InitialMessageId = Control.Destroyed ? (byte)0x1B : Control.Fortress ? (byte)0x1A : (byte)0x1C;
                d.SetSceneMessage(Control.Destroyed ? armor.AsSpan(Farewell, Introduction - Farewell) :
                    Control.Fortress ? armor.AsSpan(Challenge, Farewell - Challenge) : armor.AsSpan(Introduction));
                d.Spawn();
            }
            if (Control.Phase == VilePhase.Explosion)
            {
                dialogue?.Target?.Kill();
                dialogue = null;
                Die();
                return;
            }
            if (Control.Phase == VilePhase.Exit)
            {
                OpenEscape();
                return;
            }
            if (previous == VilePhase.Dialogue) { dialogue?.Target?.Kill(); dialogue = null; }
            if (Control.Phase is VilePhase.Fill or VilePhase.PilotFill) HealthHUD.Visible = true;
        }
        PlaceWithoutCollision(Room + (Control.X, Control.Y));
        // $07:96D2 decrements the wreck's own timer before the smoke
        // test. $04:D6FB takes its sound clock from the room, but the
        // coordinates are relative to the stationary armor, not the rider.
        if (Control.WreckTimer > 0 && (Control.WreckTimer & 7) == 0)
        {
            var delta = Room + Control.WreckPosition - Origin;
            EmitX3DestructionBurst(delta.X.Floor() - 7, delta.Y.Floor(), 31, 0);
        }
        Direction = Control.Right ? Direction.RIGHT : Direction.LEFT;
        Visible = Control.StandingPilot || Control.Pilot && !(Control.Destroyed && Control.Phase == VilePhase.Departure && Control.Timer > 0);
        if (Visible)
        {
            bool idle = Control.StandingPilot || Control.Phase == VilePhase.Departure || Control.Phase == VilePhase.Retreat && Control.Timer != 0;
            SetCurrentAnimationByName("Original", idle ? 0 : Control.Pose);
            Animating = false;
        }
        if (fill != Control.Fill) InitializeHealth(Control.Fill);
        if (step.Sound != 0)
            Engine.PlayNativeSound(SoundGame, step.Sound, "Vile Mk-II", GetType().FullName,
                step.Sound == 0x70 ? "Overlay-60" : "Common", channelIndex: step.Sound == 0x15 ? 0 : null);
        if (!Control.Fighting) return;
        if (step.Start)
        {
            Invincible = false;
            if (!Control.Pilot) OnStartBattle();
            else
            {
                player.InputLocked = player.Invincible = false;
                if (!Control.Fortress)
                {
                    StopDefeatMusic();
                    OnPlayBossBattleOST();
                }
            }
        }
        HitResponse = Control.Protected ? HitResponse.REFLECT : HitResponse.ACCEPT;
        if (step.Attack != VileAttack.None) VileMkIIShot.Fire(this, step.Attack, step.Attack == VileAttack.Snare ? -1 : step.Index);
        if (step.Shake) Engine.BeginX3ImpactShake(false, 50);
        if (Control.Holding && (player.CaptureOwner == this || player.TryCapture(this)))
            player.SetCapturedPose(this, Origin + (Control.Facing * 18, -24), false, false);
        if (step.Strike && player.CaptureOwner == this)
        {
            player.DamageCaptured(this, 4);
            if (!Control.Holding) player.ReleaseCaptureIntoFall(this);
        }
        if (!player.IsCaptured && !step.Strike)
        {
            var victim = player.MountedVehicle ?? player;
            if (Control.RamContact && X3BusterControl.Intersects(
                new Box(Origin.X + Control.Facing * 36 - 16, Origin.Y, 32, 28), victim.Hitbox))
                Hurt(victim, 8);
            else if (X3BusterControl.Intersects(Hitbox, victim.Hitbox))
                Hurt(victim, Control.Pilot || Control.Fortress ? 4 : 6);
        }
        CheckFirstX3Weapon();
    }

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        if (!Control.Fighting || Control.Protected) return false;
        lastColumn = NeonTiger.Column(attacker) ?? byte.MaxValue;
        if (lastColumn != byte.MaxValue)
        {
            int response = VileMkIIControl.Damage(Control.Pilot || Control.Fortress, lastColumn);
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
        }
        return base.OnTakeDamage(attacker, ref damage);
    }

    // The first armor has its own 1/2/3 row. The pilot and fortress use 1/1/2.
    protected override byte? BusterResponse(byte column) =>
        column is 1 or 3 ? (byte)VileMkIIControl.Damage(Control.Pilot || Control.Fortress, column) :
            base.BusterResponse(column);

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage) =>
        damage > 0 && NeonTiger.Column(attacker) is byte column ? VileMkIIControl.Damage(Control.Pilot || Control.Fortress, column) :
            base.GetWeaponDamage(attacker, damage);

    protected override bool OnBreak()
    {
        if (!Control.Fighting) return false;
        if (Control.Pilot)
        {
            Engine.Player?.ReleaseCaptureIntoFall(this);
            Control.FinishPilot(lastColumn);
            BeginDefeatMusicFade(1); // $05:A584, before the farewell.
        }
        else if (Control.Fortress) Control.BreakArmor(Read);
        else
        {
            int stage = System.Math.Max(StagePaletteFlash.Distance(Engine.ForegroundPalette, 16, 112),
                StagePaletteFlash.Distance(Engine.BackgroundPalette, 16, 112));
            int parts = System.Math.Max(StagePaletteFlash.Distance(Engine.GetPaletteByName(Armor), 0, 16),
                StagePaletteFlash.Distance(Engine.GetPaletteByName(Rider), 0, 16));
            Control.BreakArmor(Read, stage, parts);
            BeginDefeatMusicFade(1); // $05:ACB5 fades the armor's track only.
        }
        // $05:ACB1 / $05:A8E7 restore the body independently of the worker.
        Blinking = false;
        HitResponse = HitResponse.IGNORE;
        HealthHUD.Visible = false;
        LockPlayer();
        return false;
    }

    protected override void NotifyDefeated()
    {
        if (!Control.Fortress) { base.NotifyDefeated(); return; }
        Visible = false;
        Control.FinishExplosion();
    }

    private void OpenEscape()
    {
        var layout = Engine.World.ForegroundLayout;
        VileMkIIControl.OpenFortressPassage(Room,
            cue => Engine.PlayNativeSound(SoundGame, cue, "Vile escape", GetType().FullName),
            Engine.EmitX3SmallExplosion,
            (point, map) => layout.SetMapLocal(point, Engine.ResolveLevelMap("ForegroundTilemap", map)));
        exitDoor?.Target?.OpenPassage((0, -20), (13, 14));
        if (Engine.GameManager != null) Engine.GameManager.Context.VileDestroyed = Control.Destroyed;
        Engine.FinishBossEncounter(this);
        if (Consts.ENABLE_OST) Engine.PlayNativeMusic(SoundGame, 0x2C);
        Kill();
    }

    protected override void OnDeath()
    {
        dialogue?.Target?.Kill();
        Engine.Player?.ReleaseCaptureIntoFall(this);
        base.OnDeath();
    }

    protected override void OnDying()
    {
        Engine.Player?.ReleaseCaptureIntoFall(this);
        if (!Control.Fortress) Control.Defeat();
        HitResponse = HitResponse.IGNORE;
        base.OnDying();
    }
}

public sealed class VileArmorPart : Sprite
{
    public override byte? OriginalObjectPalette => rider ? (byte)5 : (byte)4;
    private EntityReference<VileMkII> owner;
    private bool rider;

    [Precache]
    internal static void Precache() { }

    internal static void Attach(VileMkII boss, bool rider)
    {
        if (!Engine.Entities.TryCreate<VileArmorPart>(out var reference)) return;
        var part = reference.Target;
        part.owner = Engine.Entities.GetReferenceTo(boss);
        part.rider = rider;
        part.SpriteSheetName = boss.Control.Fortress
            ? (rider ? VileMkII.FortressRider : VileMkII.Kangaroo)
            : (rider ? VileMkII.Rider : VileMkII.Armor);
        if (!boss.Control.Fortress) part.PaletteName = part.SpriteSheetName;
        part.Origin = boss.Origin;
        part.Spawn();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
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
        if (owner?.Target is not { Alive: true, MarkedToRemove: false, Control.Pilot: false } boss)
        {
            Kill();
            return;
        }
        var c = boss.Control;
        bool wreck = !rider && c.Fortress && c.Phase is VilePhase.Eject or VilePhase.Land or VilePhase.Reload;
        if (wreck && c.WreckTimer == 0 || rider && c.StandingPilot) { Kill(); return; }
        PlaceWithoutCollision(wreck ? boss.Room + c.WreckPosition : boss.Origin);
        Direction = wreck ? (c.WreckRight ? Direction.RIGHT : Direction.LEFT) : boss.Direction;
        int pose = rider ? c.Rider : c.Pose;
        SetCurrentAnimationByName("Original", c.Fortress ? VileMkIIControl.VehicleFrame(pose) : pose);
        Visible = c.Phase != VilePhase.Arrival || c.Timer == 0;
        if (wreck) Visible = (c.WreckTimer & (c.WreckTimer < 20 ? 3 : 1)) == 0;
        Animating = false;
        float brightness = c.Phase == VilePhase.Wreck ? 0 :
            c.ShieldLit ? 0.6f : boss.Invincible && (Engine.FrameCounter & 2) == 0 ? 1 : 0;
        FadingControl.FadingColor = Color.White;
        FadingControl.FadingLevel = new Vector4(brightness, brightness, brightness, 0);
    }
}
