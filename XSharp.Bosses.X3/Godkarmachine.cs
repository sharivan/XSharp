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

namespace XSharp.Bosses.X3;

public sealed class Godkarmachine : Boss, IBackgroundScrollSource, IX3PlayerWaitPose, IPlayerSolidContactSource
{
    private PlayerSolidContact baseContact;
    public PlayerSolidContact GetPlayerSolidContact(Player player) =>
        Alive && !MarkedToRemove && Control.Fighting && player == Engine.Player ? baseContact : default;

    internal const string Sheet = "X3.Godkarmachine";
    internal const string ShotSheet = Sheet + ".Shot";
    internal const string Bit = Sheet + ".Bit", Byte = Sheet + ".Byte";
    internal const int Intro = 0x3FE0C5;
    private static byte[] scripts, intro;
    // English messages $4A-$4C follow the 64-byte introduction script table.
    private const int BitOnly = 0x40, ByteOnly = BitOnly + 139, Both = ByteOnly + 145;
    private EntityReference<X3CapsuleDialogueHUD> dialogue;
    private EntityReference<GodkarmachineShot> left, right;
    private EntityReference<GodkarmachinePart> bit, bite, hook, fist;
    protected override byte? OriginalObjectQueue => 6;
    private int message;
    [XSharp.Serialization.NamedSnapshotOnly] private X3PlayerWaitControl playerWait;
    public byte? PlayerWaitImage => playerWait?.Waiting == true && !Control.Fighting ? playerWait.Image : null;
    // $07:8AB9 locks the room, $8AE3 requests program $0D, then
    // $8AEC sees $0040 busy for 17 more visits before allocation.
    private const int EntryVisits = 2 + 17 + 1;
    [XSharp.Serialization.NamedSnapshotOnly] private int entryRemaining;
    [XSharp.Serialization.NamedSnapshotOnly] private Color[] roomColors;
    private bool guard, hitPalette;
    internal FixedSingle PalmSlotY { get; set; }
    internal FixedSingle FistSlotY { get; set; }
    public GodkarmachineControl Control { get; private set; } = new();
    public Vector Room { get; private set; }
    public override bool ControlsDoorIntroduction => true;
    public override bool OwnsWeaponCollisionPass => true;
    public override bool PausesX3PaletteCycles => Control.HoldStageColors;
    public bool ControlsBackground => Alive && !MarkedToRemove;
    // $05:921A decrements on setup. Two separate dispatches ($9230,
    // $9236) follow. $925D takes positive +$34 into the final 30-count.
    protected override X3DefeatSchedule X3Defeat => new(30 + 2 + 1, ExitDelay: 30, ExitFromHide: true);
    // $05:8F92 changes only OBJ bits. BG2 is still submitted on every
    // recovery visit. Hold the last OBJ row when actor dispatch is frozen.
    public bool BackgroundVisible => Control.Phase >= FusionPhase.Reveal &&
        (Control.Phase != FusionPhase.Defeated || ExplodingFrameCounter < X3Defeat.HideVisit);
    protected override bool UsesSingleHitFlash => false;
    public override byte? OriginalObjectPalette => hitPalette ? (byte)0 : (byte)4;
    public override Palette Palette
    {
        get => hitPalette ? Engine.GetPaletteByName("flashingPalette") ?? base.Palette : base.Palette;
        set => base.Palette = value;
    }
    public bool UpperBackgroundOverTerrain => true;
    public bool RepeatHorizontally => false;
    public Vector BackgroundCameraPosition => Room + (-1792, -256 + Control.LowerBodyOffset + 138 - Control.Y.Floor());

    [Precache(PerLevel = true)]
    internal static void Precache()
    {
        intro = Engine.PrecacheObjectBank("Objects/X3/BitAndByte.bin", [Sheet + ".0", Sheet + ".1", Bit, Byte],
            157, 9, Both + 200, 0, maxHeight: 88, indexedSheetCount: 4);
        foreach (string officer in new[] { Bit, Byte })
        {
            if (Engine.GetPaletteByName(officer) is not { } source) continue;
            var colors = new Color[16];
            source.CopyColors(colors);
            Engine.PrecachePalette(officer + ".Merge", colors, raiseExceptionIfNameAlreadyExists: false);
        }
        scripts = Engine.PrecacheObjectBank("Objects/X3/Godkarmachine.bin", [Sheet, ShotSheet],
            169, 44, 0xFE, 64, maxHeight: 64, indexedSheetCount: 1);
        Engine.PrecacheEntityAssets<X3CapsuleDialogueHUD>();
        Engine.PrecacheEntityAssets<GodkarmachinePart>();
        Engine.PrecacheEntityAssets<GodkarmachineShot>();
        Engine.PrecacheNativeSoundContext(OriginalGame.X3);
        Engine.PrecacheNativeMusic(OriginalGame.X3, 0x22);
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
        SpriteSheetName = PaletteName = Sheet;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
        InvincibilityFrames = 60;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Control = new();
        playerWait = new();
        hitPalette = false;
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
        roomColors = null;
        bit = bite = null;
        entryRemaining = EntryVisits;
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
    internal bool Throwing => fist?.Target is { Alive: true, MarkedToRemove: false, Throwing: true };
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
        // The door and the encounter already own motion. $04:B90F reads
        // the active text task and its visibility and mouth bytes when
        // advancing the waiting player's animation, even on Bit's pages.
        // The setup visit requests $1E after the player's turn. It starts next visit.
        if (entryRemaining != EntryVisits && !Control.Fighting && playerWait != null)
        {
            bool talk = dialogue?.Target?.TextState is { Visible: 2, Mouth: 0 };
            playerWait.Advance(new(true, 0, 0, 0, AlternateIdle: talk));
        }
        if (entryRemaining > 0)
        {
            if (--entryRemaining == 0)
            {
                // $07:8B1D saves the shared BG colors before the dialogue.
                // Palette programs keep running until $07:8BD5.
                if (Engine.ForegroundPalette is { Capacity: >= 128 } palette)
                {
                    roomColors = new Color[128];
                    palette.CopyColors(roomColors);
                }
                if (message != 1) bit = GodkarmachinePart.Attach(this, FusionPart.Bit);
                if (message != 0) bite = GodkarmachinePart.Attach(this, FusionPart.Byte);
            }
            return;
        }
        var previous = Control.Phase;
        int fill = Control.Fill;
        var step = Control.Advance(player.Origin - Room, static () => (byte)Engine.RNG.NextValue(), Read,
            // $07:8BC8 reads the print flag, which clears before the window task retires.
            speaking: dialogue?.Target is { Spawning: true } or { Alive: true, MarkedToRemove: false, DialogueSignals.Printing: true },
            tracking: Active(left?.Target) || Active(right?.Target),
            firstReady: hook?.Target is { Ready: true },
            // Either hand can set bit 7 of $7FCD90 before $05:91B5.
            returned: !Active(hook?.Target) || previous == FusionPhase.Returning && fist?.Target is { MarkedToRemove: true });
        if (previous != Control.Phase)
        {
            if (Control.Phase == FusionPhase.Dialogue && Engine.Entities.TryCreate<X3CapsuleDialogueHUD>(out dialogue))
            {
                var d = dialogue.Target;
                d.InitialMessageId = (byte)(0x4A + message);
                d.SetSceneMessage(message == 0 ? intro.AsSpan(BitOnly, ByteOnly - BitOnly) :
                    message == 1 ? intro.AsSpan(ByteOnly, Both - ByteOnly) : intro.AsSpan(Both));
                d.Spawn();
            }
            if (previous == FusionPhase.Dialogue) { dialogue?.Target?.Kill(); dialogue = null; }
            if (Control.Phase == FusionPhase.Reveal && roomColors != null)
            {
                // $02:E1FD restores colors $11..$7F from the saved table,
                // leaving the counters of the paused effects untouched.
                var destination = roomColors.AsSpan(17);
                Engine.ForegroundPalette.SetColors(17, destination);
                if (Engine.BackgroundPalette != Engine.ForegroundPalette)
                    Engine.BackgroundPalette?.SetColors(17, destination);
                roomColors = null;
            }
            if (Control.Phase == FusionPhase.Filling) HealthHUD.Visible = true;
            if (Control.Phase == FusionPhase.Aim && previous == FusionPhase.Idle)
                GodkarmachinePart.Attach(this, FusionPart.Cannon);
        }
        // $45/00 runs before $45/01 and $45/02 in the original actor list.
        // Both must observe the same movement and palette visit even when
        // one of their engine slots precedes the boss slot.
        if (previous < FusionPhase.Reveal)
        {
            var text = dialogue?.Target?.TextState;
            bit?.Target?.PresentOfficer(this, text?.Visible == 2, text?.Mouth ?? 0);
            bite?.Target?.PresentOfficer(this, text?.Visible == 1, text?.Mouth ?? 0);
        }
        Visible = Control.DisplayRadius.HasValue || Control.Phase >= FusionPhase.Reveal;
        if (Control.Phase < FusionPhase.Reveal) return;
        var previousBase = Origin + (20, 44);
        PlaceWithoutCollision(Room + (156, Control.Y));
        SetCurrentAnimationByName("Original", Control.Pose);
        Animating = false;
        if (Control.Phase == FusionPhase.Reveal)
            SetRevealWhite(Control.RevealWhite);
        if (fill != Control.Fill)
        {
            InitializeHealth(Control.Fill);
            Cue(0x15);
        }
        if (!Control.Fighting) return;
        hitPalette = Invincible && (player.X3LogicCounter & 2) == 0;
        if (step.Start)
        {
            // $05:98CA leaves its last step in +$1C. The two $43
            // followers reuse the officers' records after the merge.
            PalmSlotY = Control.ArrivalStep;
            FistSlotY = message == 2 ? Control.ArrivalStep : FixedSingle.ZERO;
            HitResponse = HitResponse.ACCEPT;
            // $05:8F83 releases action $1E before the battle cue. The
            // ordinary stand clock has kept ticking behind the wait pose.
            if (playerWait?.Waiting == true)
            {
                playerWait.RequestRelease();
                playerWait.AdvancePlayer(player);
            }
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
        // $05:8F9F tests weapons first. Only actual damage skips the
        // torso's contact pass. A reflected or ignored shot does not.
        var previousHealth = Health;
        bool touched = CheckFirstX3Weapon();
        if (!Control.Fighting || Health <= 0) return;
        var victim = player.MountedVehicle ?? player;
        bool torso = Health == previousHealth && X3BusterControl.Intersects(Hitbox, victim.Hitbox);

        // $32:F3FB is a separate follower. It remains solid and dangerous
        // during the owner's hit response, until the defeat suspends it.
        if (!touched)
        {
            guard = true;
            HitResponse = HitResponse.REFLECT;
            try { CheckFirstX3Weapon(); }
            finally { guard = false; HitResponse = HitResponse.ACCEPT; }
        }
        bool lower = X3BusterControl.Intersects(Origin + new Box(-24, 18, 88, 52), victim.Hitbox);
        baseContact = X3BossPlatform.Resolve(previousBase, Origin + (20, 44), 44, 26);
        if (!player.IsCaptured && (torso || lower || baseContact.BlockingSides != Direction.NONE))
            Hurt(victim, 8);

        static bool Active(Entity e) => e is { Spawning: true } or { Alive: true, MarkedToRemove: false };
    }

    // $05:8E65 restores BG1, BG2 and the boss together, leaving X and
    // the HUD untouched. Never apply the reveal to the entire screen.
    private void SetRevealWhite(int component)
    {
        // $02:E016 moves each component one step toward its own target.
        // Starting at $7FFF this is max(target, 31 - steps), per channel.
        byte minimum = (byte)((component << 3) | (component >> 2));
        var world = Engine.World;
        world.ForegroundLayout.FadingControl.SetRgbMinimum(minimum);
        world.BackgroundLayout.FadingControl.SetRgbMinimum(minimum);
        FadingControl.SetRgbMinimum(minimum);
    }

    public override void Render(IRenderTarget target)
    {
        if (Control.DisplayRadius is not int radius)
        {
            base.Render(target);
            return;
        }

        float scale = (float)Engine.DrawScale;
        float center = (float)(Room.X + 176 - Engine.Camera.LeftTop.X) * scale;
        void Band(int halfWidth, float y, float height) =>
            Engine.FillRectangle(new XSharp.Math.Geometry.RectangleF(center - halfWidth * scale, y,
                (2 * halfWidth + 1) * scale, height), Color.White);

        // The first column starts partway down the screen. Later writes
        // leave the previous window above the new one until saturation.
        float split = Control.WindowWriteLine(playerWait) * scale;
        if (split > 0 && Control.Phase == FusionPhase.Flash)
            Band(Control.FlashRadius, 0, split);
        Band(radius, split, (float)Engine.StageSize.Y - split);
    }

    protected override void OnDamaged(Sprite attacker, FixedSingle damage)
    {
        base.OnDamaged(attacker, damage);
        hitPalette = Health > 0 && !Exploding;
    }

    protected override void OnEndInvincibility()
    {
        hitPalette = false;
        base.OnEndInvincibility();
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
        if (Control.Phase == FusionPhase.Reveal && FadingControl.FadingLevel.X > 0)
            SetRevealWhite(0);
        Engine.Player?.ReleaseCaptureIntoFall(this);
        base.OnDeath();
    }

    protected override void OnDying()
    {
        Engine.Player?.ReleaseCapture(this, Vector.NULL_VECTOR);
        hitPalette = false;
        Control.Defeat();
        HitResponse = HitResponse.IGNORE;
        BeginDefeatMusicFade(1); // $05:8FD1 precedes the worker's F6/03.
        base.OnDying();
    }
}
