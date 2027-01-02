using System.Buffers.Binary;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X3;

/// <summary>$48/01 prepares the last three room palettes before the boss door closes.</summary>
public sealed class DoctorDopplerStaging : Sprite
{
    [Precache]
    internal static void Precache() { }

    protected override Box GetHitbox() => Box.EMPTY_BOX;
    protected override void DoPhysics() { }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Visible = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        CheckTouchingEntities = KillOnOffscreen = false;
        if (Engine.Boss is DoctorDoppler doctor) doctor.PrepareBackground();
    }

    protected override void OnThink()
    {
        base.OnThink();
        var camera = Engine.WorldCameraLeftTop;
        if (unchecked((ushort)(Origin.X.Floor() - camera.X.Floor() + 64)) >= 384 ||
            unchecked((ushort)(Origin.Y.Floor() - camera.Y.Floor() + 64)) >= 352)
            Kill();
    }
}

/// <summary>X3 $48/00. The room owns the arrival and reply, including its
/// second graphics bank. Combat and the small-object pass use different slots.</summary>
public sealed class DoctorDoppler : Boss, IStagePaletteFlash
{
    internal const string Sheet = "X3.DoctorDoppler", ShotSheet = Sheet + ".Shot";
    private const string EscapeSheet = Sheet + ".Escape";
    private static byte[] body, escape;
    private EntityReference<X3CapsuleDialogueHUD> dialogue;
    private bool prepared, firstVisit;
    private int transfer, colorDistance, colorGrants;
    public DoctorDopplerControl Control { get; private set; } = new();
    public DoctorDopplerSceneControl Scene { get; private set; } = new();
    internal ushort EffectOwner => CameraEventSlotAddress == 0 ? (ushort)0x0D18 : CameraEventSlotAddress;
    public bool Defeated => Scene.Phase >= DopplerScene.Fall;
    public StagePaletteFlashStep Flash { get; private set; }
    public override byte? OriginalObjectPalette => 4;
    public override bool ControlsDoorIntroduction => true;
    public override bool PlayStageClearMusic => false;
    public override bool OwnsWeaponCollisionPass => true;

    [Precache(PerLevel = true)]
    internal static void Precache()
    {
        body = Engine.PrecacheObjectBank("Objects/X3/DoctorDoppler.bin", [Sheet, ShotSheet, Sheet + ".Auxiliary"],
            164, 75, 0x268 + 636, dynamicTileCount: 64, maxHeight: 128, indexedSheetCount: 3, maxWidth: 256);
        escape = Engine.PrecacheObjectBank("Objects/X3/DopplerEscape.bin", [EscapeSheet],
            76, 9, 0x4F + 601, dynamicTileCount: 0, maxHeight: 128, indexedSheetCount: 1, maxWidth: 256);
        Engine.PrecacheEntityAssets<X3CapsuleDialogueHUD>();
        Engine.PrecacheEntityAssets<DoctorDopplerShot>();
        Engine.PrecacheEntityAssets<DoctorDopplerEffect>();
        Engine.PrecacheEntityAssets<DoctorDopplerTrail>();
        Engine.PrecacheNativeSoundContext(OriginalGame.X3);
        Engine.PrecacheNativeMusic(OriginalGame.X3, 0x22);
    }

    internal static int Read(int address, bool single)
    {
        var bytes = address >= DoctorDopplerSceneControl.EscapeScripts
            ? escape.AsSpan(address - DoctorDopplerSceneControl.EscapeScripts)
            : body.AsSpan(address - DoctorDopplerControl.Scripts);
        return single ? bytes[0] : BinaryPrimitives.ReadUInt16LittleEndian(bytes);
    }

    internal void PrepareBackground()
    {
        if (Scene.Phase != DopplerScene.WaitForRoom) return;
        prepared = true;
        Flash = new(0, StagePaletteDirection.FromBlack);
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpawnFacedToPlayer = false;
        SpriteSheetName = PaletteName = Sheet;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
        InvincibilityFrames = 96;
    }

    protected override void OnSpawn()
    {
        SpriteSheetName = PaletteName = Sheet;
        base.OnSpawn();
        Scene = new();
        Control = new();
        dialogue = null;
        firstVisit = true;
        transfer = 0;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        HitResponse = HitResponse.IGNORE;
        Visible = Animating = HealthHUD.Visible = false;
        LockPlayer();
    }

    protected override void DoPhysics() { }
    protected override void OnPlayBossBattleOST()
    {
        if (Consts.ENABLE_OST) Engine.PlayNativeMusic(SoundGame, 0x22);
    }
    protected override Box GetHitbox() => new(-18, -24, 36, 48);
    protected override Box GetCollisionBox() => GetHitbox();

    private static void LockPlayer()
    {
        var player = Engine.Player;
        player.InputLocked = player.Invincible = true;
        player.StopMoving();
    }

    private static DopplerContact Resolve(Vector proposed, Vector velocity)
    {
        var hit = X3FlatTerrain.Probe(proposed, velocity, 18, 24, 4, true, MaterialAt);
        return new(hit.Position, hit.Flags);

        static CollisionData MaterialAt(int x, int y) =>
            Engine.World.ForegroundLayout.GetMapFrom(new Vector(x, y) + Consts.WORLD_OFFSET)
                ?.CollisionData ?? CollisionData.NONE;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.Player is not { Alive: true, Dying: false } player || Scene.Phase == DopplerScene.Complete) return;
        if (Scene.Phase == DopplerScene.Combat)
        {
            Combat();
            return;
        }

        // $13:D612 arms the room wait. The following entry samples the
        // camera only after the scroll is over.
        if (firstVisit) { firstVisit = false; return; }
        var window = dialogue?.Target;
        var signals = window?.DialogueSignals ?? default;
        var speech = new DopplerSpeech(window?.Spawning == true || signals.Printing,
            signals.AdvanceSpeech, window?.TextState?.Visible == 1, signals.Mouth);
        var previous = Scene.Phase;
        int previousHealth = Scene.Health;
        bool canFade = previous is DopplerScene.FadeIn or DopplerScene.FadeBack ||
            previous == DopplerScene.Smoke && Scene.Timer == 0;
        bool loading = transfer != 0;
        if (loading) transfer--;
        var request = Scene.Advance(speech, colorGrants > colorDistance, loading, Resolve, Read);
        if (previous == DopplerScene.Fall) PlaceWithoutCollision(Scene.Origin);
        if (Scene.Smoke) DoctorDopplerTrail.Emit(this);
        if (previous == DopplerScene.Fill && Scene.Health > previousHealth)
        {
            InitializeHealth(Scene.Health);
            Engine.PlayNativeSound(SoundGame, 0x15, "Doctor Doppler", GetType().FullName, channelIndex: 0);
        }
        if (Scene.Phase == DopplerScene.Fill) HealthHUD.Visible = true;

        switch (request)
        {
            case DopplerSceneRequest.StartFade:
                PlaceWithoutCollision(Engine.WorldCameraLeftTop.RoundToFloor() + (208, 168));
                Direction = Direction.LEFT;
                StartFade(StagePaletteDirection.FromBlack);
                break;
            case DopplerSceneRequest.Speak:
            case DopplerSceneRequest.Answer:
                Speak(request == DopplerSceneRequest.Answer);
                break;
            case DopplerSceneRequest.Lens:
                DoctorDopplerEffect.Start(this, DopplerEffect.Lens);
                break;
            case DopplerSceneRequest.StartCombat:
                Control = new(Origin);
                HitResponse = HitResponse.ACCEPT;
                Invincible = false;
                OnStartBattle();
                break;
            case DopplerSceneRequest.BeginDefeat:
                // $13:DA78..DA7C requests F6,01 as the white flash starts.
                BeginDefeatMusicFade(1);
                Direction = player.Origin.X.Floor() < Origin.X.Floor() ? Direction.LEFT : Direction.RIGHT;
                player.Direction = Direction == Direction.RIGHT ? Direction.LEFT : Direction.RIGHT;
                StartFade(StagePaletteDirection.ToWhite);
                break;
            case DopplerSceneRequest.LoadEscape:
                // The first of the five $00:B1FC grants for set $11
                // runs at the end of this update.
                transfer = 4;
                break;
            case DopplerSceneRequest.ChangeSheet:
                SpriteSheetName = PaletteName = EscapeSheet;
                if (Animations["Escape"] == null)
                    Animations.Create("Original", Vector.NULL_VECTOR, 1, 1).Name = "Escape";
                StartFade(StagePaletteDirection.FromWhite);
                break;
            case DopplerSceneRequest.Finish:
                Flash = default;
                // Keep the final dialogue pose until the stage unloads.
                Present(true, Scene.Pose);
                NotifyDefeated();
                return;
        }
        if (canFade && previous == Scene.Phase && (player.X3TaskCounter & 7) == 0)
        {
            colorGrants++;
            // $02:E016 consumes one additional pass to confirm equality.
            Flash = colorGrants > colorDistance && Flash.Direction != StagePaletteDirection.ToWhite
                ? default : new(System.Math.Min(colorDistance, colorGrants), Flash.Direction, Flash.Background);
        }
        Present(Scene.Submitted, Scene.Pose);
    }

    private void StartFade(StagePaletteDirection mode)
    {
        colorGrants = 0;
        Flash = new(0, mode, Background: mode != StagePaletteDirection.FromBlack || prepared);
        if (mode == StagePaletteDirection.FromBlack)
        {
            int background = prepared ? System.Math.Max(
                StagePaletteFlash.FromBlackDistance(Engine.ForegroundPalette, 80, 48),
                StagePaletteFlash.FromBlackDistance(Engine.BackgroundPalette, 80, 48)) : 0;
            colorDistance = System.Math.Max(background,
                StagePaletteFlash.FromBlackDistance(Engine.GetPaletteByName(Sheet), 0, 16));
            return;
        }
        int stage = System.Math.Max(StagePaletteFlash.Distance(Engine.ForegroundPalette, 16, 112),
            StagePaletteFlash.Distance(Engine.BackgroundPalette, 16, 112));
        int parts = System.Math.Max(StagePaletteFlash.Distance(Engine.GetPaletteByName(PaletteName), 0, 16),
            StagePaletteFlash.Distance(Engine.GetPaletteByName(ShotSheet), 0, 16));
        colorDistance = System.Math.Max(stage, parts);
    }

    private void Present(bool submitted, int pose)
    {
        Visible = submitted;
        if (!submitted) return;
        SetCurrentAnimationByName(Scene.Phase >= DopplerScene.FadeBack ? "Escape" : "Original", pose);
        Animating = false;
    }

    private void Speak(bool reply)
    {
        dialogue = null;
        if (!Engine.Entities.TryCreate<X3CapsuleDialogueHUD>(out dialogue)) return;
        var hud = dialogue.Target;
        hud.InitialMessageId = reply ? (byte)0x1E : (byte)0x1D;
        hud.SetSceneMessage(reply ? escape.AsSpan(0x4F) : body.AsSpan(0x268));
        hud.Spawn();
    }

    private void Combat()
    {
        var player = Engine.Player;
        var action = Control.Advance(player.Origin, Health.Floor(), Engine.OutstandingX3Weapons != 0,
            player.X3LogicCounter, Resolve, Read);
        PlaceWithoutCollision(Control.Origin);
        Direction = Control.Right ? Direction.RIGHT : Direction.LEFT;
        if (Health != Control.Health) InitializeHealth(Control.Health);
        switch (action)
        {
            case DopplerRequest.Aim: DoctorDopplerShot.Fire(this, false); break;
            case DopplerRequest.Link: DoctorDopplerShot.Fire(this, true); break;
            case DopplerRequest.Absorb: DoctorDopplerEffect.Start(this, DopplerEffect.Absorption); break;
            case DopplerRequest.Lift: DoctorDopplerEffect.Start(this, DopplerEffect.Thruster); break;
            case DopplerRequest.Impact: Engine.BeginX3ImpactShake(true, 60); break;
        }
        Present(true, Control.Pose);
        // $13:D773 submits before receiving damage. A successful hit
        // prevents the contact with the player or their ride on this pass.
        CheckFirstX3Weapon();
        if (Defeated || Health != Control.Health) return;
        var victim = player.MountedVehicle ?? player;
        if (X3BusterControl.Intersects(Hitbox, victim.Hitbox)) Hurt(victim, 6);
    }

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        if (Scene.Phase != DopplerScene.Combat) return false;
        if (NeonTiger.Column(attacker) is byte column && Damage(column) is 0 or 128)
        {
            if (Damage(column) == 128 && attacker is Weapon weapon)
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
        damage > 0 && NeonTiger.Column(attacker) is byte column
            ? Damage(column) : base.GetWeaponDamage(attacker, damage);

    internal static int Damage(int column) => column switch
    {
        2 => 16, 3 or 0x12 or 0x19 or 0x1D or 0x20 or 0x22 => 2,
        4 => 8, 5 => 4, 7 or 0x1A or 0x1F => 3, 0x10 => 5,
        0x0C or 0x15 or 0x25 => 0, 0x1E => 128, _ => 1
    };

    protected override bool OnBreak()
    {
        if (Scene.Phase != DopplerScene.Combat) return false;
        Scene.Defeat(Origin, Control.InFlight, Control.Timer, Read);
        HitResponse = HitResponse.IGNORE;
        Velocity = Vector.NULL_VECTOR;
        HealthHUD.Visible = false;
        LockPlayer();
        return false;
    }
}
