using System.Buffers.Binary;
using System.Text;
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

public sealed class Godkarmachine : Boss, IBackgroundScrollSource
{
    internal const string Sheet = "X3.Godkarmachine";
    internal const string ShotSheet = Sheet + ".Shot";
    internal const string Bit = Sheet + ".Bit", Byte = Sheet + ".Byte";
    internal const int Intro = 0x3FE0C5;
    private static byte[] scripts, intro;
    private static readonly string[] lines = new string[3];
    private EntityReference<Dialogue> dialogue;
    private EntityReference<GodkarmachineShot> left, right;
    private EntityReference<GodkarmachinePart> hook, fist;
    private int message;
    private bool guard;
    public GodkarmachineControl Control { get; private set; } = new();
    public Vector Room { get; private set; }
    public override bool ControlsDoorIntroduction => true;
    public override bool OwnsWeaponCollisionPass => true;
    public bool ControlsBackground => Alive && !MarkedToRemove;
    public bool BackgroundVisible => Control.Phase >= FusionPhase.Reveal && (!Invincible || (Engine.FrameCounter & 1) == 0);
    public bool UpperBackgroundOverTerrain => true;
    public bool RepeatHorizontally => false;
    public Vector BackgroundCameraPosition => Room + (-1792, -256 + 138 - Control.Y.Floor());

    [Precache(PerLevel = true)]
    internal static void Precache()
    {
        intro = Engine.PrecacheObjectBank("Objects/X3/BitAndByte.bin", [Sheet + ".0", Sheet + ".1", Bit, Byte],
            157, 9, 0x40 + 139 + 145 + 200, maxHeight: 88);
        scripts = Engine.PrecacheObjectBank("Objects/X3/Godkarmachine.bin", [Sheet, ShotSheet], 169, 44, 0xFE, 64);
        Engine.PrecacheEntityAssets<Dialogue>();
        Engine.PrecacheEntityAssets<GodkarmachinePart>();
        Engine.PrecacheEntityAssets<GodkarmachineShot>();
        Engine.PrecacheNativeSoundContext(OriginalGame.X3);
        Engine.PrecacheNativeMusic(OriginalGame.X3, 0x22);
        int cursor = 0x40;
        for (int i = 0; i < lines.Length; i++)
        {
            lines[i] = Decode(intro, ref cursor);
            Engine.PrecacheDialogue(lines[i]);
        }
    }

    // English messages $4A-$4C. Strip portrait, delay and speaker commands,
    // retaining the ROM's text, hard line breaks and page boundaries.
    internal static string Decode(byte[] data, ref int cursor)
    {
        var pages = new List<string>();
        var page = new StringBuilder();
        while (cursor < data.Length)
        {
            int code = data[cursor++];
            if (code is 0x81 or 0x82)
            {
                if (page.Length > 0) pages.Add(page.ToString().Trim());
                if (code == 0x82) return string.Join("\n---\n", pages);
                page.Clear();
            }
            else if (code == 0x80)
            {
                if (page.Length > 0 && page[^1] != '\n') page.Append('\n');
            }
            else if (code == 0x89) cursor += 2;
            else if (code is 0x86 or 0x87 or 0x88 or 0x8B) cursor++;
            else if (code is >= 32 and < 127) page.Append((char)code);
        }
        throw new InvalidDataException("Unterminated Bit and Byte message.");
    }

    internal static int Read(int address, bool single)
    {
        var s = address >= Intro ? intro.AsSpan(address - Intro) : scripts.AsSpan(address - GodkarmachineControl.Scripts);
        return single ? s[0] : BinaryPrimitives.ReadUInt16LittleEndian(s);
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
        dialogue = null;
        hook = fist = null;
        left = right = null;
        Room = new(Origin.X.Floor() & ~255, Origin.Y.Floor() & ~255);
        PlaceWithoutCollision(Room + (156, 138));
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        Visible = Animating = HealthHUD.Visible = false;
        HitResponse = HitResponse.IGNORE;
        var player = Engine.Player;
        player.InputLocked = player.Invincible = true;
        player.StopMoving();
        message = Engine.BitDestroyed ? 1 : Engine.ByteDestroyed ? 0 : 2;
        if (message != 1) GodkarmachinePart.Attach(this, FusionPart.Bit);
        if (message != 0) GodkarmachinePart.Attach(this, FusionPart.Byte);
    }

    protected override void DoPhysics() { }
    protected override void OnPlayBossBattleOST()
    {
        if (Consts.ENABLE_OST) Engine.PlayNativeMusic(SoundGame, 0x22);
    }

    protected override Box GetHitbox() => guard ? new(-24, 18, 88, 52) : new(-16, -24, 32, 48);
    protected override Box GetCollisionBox() => GetHitbox();
    internal void Cue(byte sound) => Engine.PlayNativeSound(SoundGame, sound, "Godkarmachine",
        GetType().FullName, channelIndex: sound == 0x15 ? 0 : null);

    internal bool Holding => Engine.Player?.CaptureOwner == this;
    internal bool Returning => fist?.Target is not { Spawning: true } and not { Alive: true, Returning: false };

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
            tracking: Active(left?.Target) || Active(right?.Target),
            firstReady: hook?.Target is { Ready: true },
            returned: !Active(hook?.Target) && !Active(fist?.Target));
        if (previous != Control.Phase)
        {
            if (Control.Phase == FusionPhase.Dialogue && Engine.Entities.TryCreate<Dialogue>(out dialogue))
            {
                var d = dialogue.Target;
                d.Text = lines[message];
                d.StartSilent = false;
                d.UseCameraCoordinates = true;
                d.PanelBounds = new Box(24, 12, 208, 100);
                d.Spawn();
            }
            if (previous == FusionPhase.Dialogue) { dialogue?.Target?.Kill(); dialogue = null; }
            if (Control.Phase == FusionPhase.Filling) HealthHUD.Visible = true;
            if (Control.Phase == FusionPhase.Aim && previous == FusionPhase.Idle)
                GodkarmachinePart.Attach(this, FusionPart.Cannon);
        }
        Visible = Control.Phase >= FusionPhase.Flash;
        if (Control.Phase < FusionPhase.Reveal) return;
        PlaceWithoutCollision(Room + (156, Control.Y));
        SetCurrentAnimationByName("Original", Control.Pose);
        Animating = false;
        if (Control.Phase == FusionPhase.Reveal)
        {
            float level = System.Math.Max(0, (Control.Timer - 62) / 8) / 32f;
            FadingControl.FadingColor = Color.White;
            FadingControl.FadingLevel = new Vector4(level, level, level, 0);
        }
        if (fill != Control.Fill)
        {
            InitializeHealth(Control.Fill);
            Cue(0x15);
        }
        if (!Control.Fighting) return;
        if (step.Start)
        {
            HitResponse = HitResponse.ACCEPT;
            OnStartBattle();
        }
        if (step.Charge) Cue(0x46);
        if (step.Wave) GodkarmachineShot.Fire(this, FusionShot.Wave, Origin);
        if (step.Impact) { Cue(0x48); Engine.BeginX3ImpactShake(false, 30); }
        if (step.Launch)
        {
            left = GodkarmachineShot.Fire(this, FusionShot.Left, Origin - (28, -4));
            right = GodkarmachineShot.Fire(this, FusionShot.Right, Origin + (24, 0));
        }
        if (step.Grab) hook = GodkarmachinePart.Attach(this, FusionPart.Hook);
        if (step.Punch)
        {
            fist = GodkarmachinePart.Attach(this, FusionPart.Fist);
            if (fist is null) player.ReleaseCaptureIntoFall(this);
        }
        if (!player.IsCaptured)
        {
            var victim = player.MountedVehicle ?? player;
            if (X3BusterControl.Intersects(Hitbox, victim.Hitbox) ||
                X3BusterControl.Intersects(Origin + new Box(-24, 18, 88, 52), victim.Hitbox))
                Hurt(victim, 8);
        }
        if (!CheckFirstX3Weapon())
        {
            guard = true;
            HitResponse = HitResponse.REFLECT;
            try { CheckFirstX3Weapon(); }
            finally { guard = false; HitResponse = HitResponse.ACCEPT; }
        }

        static bool Active(Entity e) => e is { Spawning: true } or { Alive: true, MarkedToRemove: false };
    }

    public override void Render(IRenderTarget target)
    {
        if (Control.Phase != FusionPhase.Flash) base.Render(target);
        else
        {
            float scale = (float)Engine.DrawScale;
            float center = (float)(Room.X + 176 - Engine.Camera.LeftTop.X) * scale;
            Engine.FillRectangle(new XSharp.Math.Geometry.RectangleF(center - Control.FlashRadius * scale, 0,
                2 * Control.FlashRadius * scale, (float)Engine.StageSize.Y), Color.White);
        }
    }

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        if (!Control.Fighting) return false;
        if (NeonTiger.Column(attacker) is byte column && GodkarmachineControl.Damage(column) is 0 or 128)
        {
            if (GodkarmachineControl.Damage(column) == 128 && attacker is Weapon weapon)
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
        damage > 0 && NeonTiger.Column(attacker) is byte column ? GodkarmachineControl.Damage(column) :
            base.GetWeaponDamage(attacker, damage);

    protected override void OnDeath()
    {
        dialogue?.Target?.Kill();
        Engine.Player?.ReleaseCaptureIntoFall(this);
        base.OnDeath();
    }

    protected override void OnDying()
    {
        Engine.Player?.ReleaseCapture(this, Vector.NULL_VECTOR);
        Control.Defeat();
        HitResponse = HitResponse.IGNORE;
        base.OnDying();
    }
}
