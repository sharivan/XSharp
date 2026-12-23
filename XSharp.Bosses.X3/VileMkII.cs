using System.Buffers.Binary;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Math.Geometry;

namespace XSharp.Bosses.X3;

public sealed class VileMkII : Boss
{
    internal const string Armor = "X3.Vile.Armor", Rider = "X3.Vile.Rider", Pilot = "X3.Vile.Pilot";
    private static byte[] armor, pilot;
    private static string introduction;
    private EntityReference<Dialogue> dialogue;
    public VileMkIIControl Control { get; private set; } = new();
    public Vector Room { get; private set; }
    public override bool ControlsDoorIntroduction => true;
    public override bool OwnsWeaponCollisionPass => true;

    [Precache(PerLevel = true)]
    internal static void Precache()
    {
        armor = Engine.PrecacheObjectBank("Objects/X3/VileArmor.bin",
            [Armor, Rider, Armor + ".Shot"], 175, 43 + 45, 0x2F8 + 244 + 101 + 166, 64);
        pilot = Engine.PrecacheObjectBank("Objects/X3/VilePilot.bin",
            [Pilot, Pilot + ".Shot"], 169, 16 + 29, 0x191, 64);
        Engine.PrecacheEntityAssets<Dialogue>();
        Engine.PrecacheEntityAssets<VileArmorPart>();
        Engine.PrecacheEntityAssets<VileMkIIShot>();
        Engine.PrecacheEntityAssets<VileFlameTrail>();
        Engine.PrecacheNativeSoundContext(OriginalGame.X3);
        Engine.PrecacheNativeMusic(OriginalGame.X3, 0x22);
        int cursor = 0x2F8 + 244 + 101;
        introduction = DopplerDialogue.Decode(armor, ref cursor);
        Engine.PrecacheDialogue(introduction);
    }

    internal static int Read(int address, bool single)
    {
        var bytes = address >= VileMkIIControl.ArmorScript ? armor.AsSpan(address - VileMkIIControl.ArmorScript)
            : pilot.AsSpan(address - VileMkIIControl.PilotScript);
        return single ? bytes[0] : BinaryPrimitives.ReadUInt16LittleEndian(bytes);
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpawnFacedToPlayer = false;
        SpriteSheetName = Pilot;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
        InvincibilityFrames = 60;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Control = new();
        Room = new(Origin.X.Floor() & ~255, Origin.Y.Floor() & ~255);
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
        if (Consts.ENABLE_OST) Engine.PlayNativeMusic(SoundGame, 0x22);
    }

    protected override Box GetHitbox() => Control.Pilot ? new(-18, -24, 36, 48) : new(-28, -24, 56, 64);
    protected override Box GetCollisionBox() => GetHitbox();

    protected override void OnThink()
    {
        bool dying = Exploding;
        base.OnThink();
        if (dying)
        {
            if (!Exploding) KillOnNextFrame();
            return;
        }
        if (Engine.Player is not { Alive: true, Dying: false } player) return;

        var previous = Control.Phase;
        int fill = Control.Fill;
        var step = Control.Advance(player.Origin - Room, static () => (byte)Engine.RNG.NextValue(), Read,
            speaking: dialogue?.Target is { Spawning: true } or { Active: true },
            snared: player.CaptureOwner == this, canGrab: player.CaptureOwner == this || player.CanBeCapturedBy(this));
        if (previous != Control.Phase)
        {
            if (Control.Phase == VilePhase.Dialogue && Engine.Entities.TryCreate<Dialogue>(out dialogue))
            {
                var d = dialogue.Target;
                d.Text = introduction;
                d.StartSilent = false;
                d.UseCameraCoordinates = true;
                d.PanelBounds = new Box(24, 12, 208, 110);
                d.Spawn();
            }
            if (previous == VilePhase.Dialogue) { dialogue?.Target?.Kill(); dialogue = null; }
            if (Control.Phase is VilePhase.Fill or VilePhase.PilotFill) HealthHUD.Visible = true;
            if (previous == VilePhase.Pursue && Control.Phase == VilePhase.Idle) player.ReleaseCaptureIntoFall(this);
        }
        PlaceWithoutCollision(Room + (Control.X, Control.Y));
        Direction = Control.Right ? Direction.RIGHT : Direction.LEFT;
        Visible = Control.Pilot;
        if (Visible)
        {
            SetCurrentAnimationByName("Original", Control.Pose);
            Animating = false;
            if (Control.Phase == VilePhase.Change)
            {
                float level = System.Math.Max(0, (Control.Timer - 30) / 8) / 32f;
                FadingControl.FadingColor = Color.White;
                FadingControl.FadingLevel = new Vector4(level, level, level, 0);
            }
        }
        if (fill != Control.Fill) InitializeHealth(Control.Fill);
        if (step.Sound != 0)
            Engine.PlayNativeSound(SoundGame, step.Sound, "Vile Mk-II", GetType().FullName,
                channelIndex: step.Sound == 0x15 ? 0 : null);
        if (!Control.Fighting) return;
        if (step.Start)
        {
            Invincible = false;
            if (!Control.Pilot) OnStartBattle();
            else
            {
                player.InputLocked = player.Invincible = false;
                OnPlayBossBattleOST();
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
                Hurt(victim, Control.Pilot ? 4 : 6);
        }
        CheckFirstX3Weapon();
    }

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        if (!Control.Fighting || Control.Protected) return false;
        if (NeonTiger.Column(attacker) is byte column)
        {
            int response = VileMkIIControl.Damage(Control.Pilot, column);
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

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage) =>
        damage > 0 && NeonTiger.Column(attacker) is byte column ? VileMkIIControl.Damage(Control.Pilot, column) :
            base.GetWeaponDamage(attacker, damage);

    protected override bool OnBreak()
    {
        if (!Control.Fighting) return false;
        if (Control.Pilot) return base.OnBreak();
        Control.BreakArmor(Read);
        HitResponse = HitResponse.IGNORE;
        HealthHUD.Visible = false;
        LockPlayer();
        Engine.StopBossBattleOST();
        return false;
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
        Control.Defeat();
        HitResponse = HitResponse.IGNORE;
        base.OnDying();
    }
}

public sealed class VileArmorPart : Sprite
{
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
        part.SpriteSheetName = rider ? VileMkII.Rider : VileMkII.Armor;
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
        PlaceWithoutCollision(boss.Origin);
        Direction = boss.Direction;
        var c = boss.Control;
        SetCurrentAnimationByName("Original", rider ? c.Rider : c.Pose);
        Visible = c.Phase != VilePhase.Arrival || c.Timer == 0;
        Animating = false;
        float brightness = c.Phase == VilePhase.Wreck ? 1 - c.Timer / 256f :
            c.Protected && (Engine.FrameCounter & 2) != 0 ? 0.6f : boss.Invincible && (Engine.FrameCounter & 2) == 0 ? 1 : 0;
        FadingControl.FadingColor = Color.White;
        FadingControl.FadingLevel = new Vector4(brightness, brightness, brightness, 0);
    }
}
