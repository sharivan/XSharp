using XSharp.Engine.Content;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Graphics;

namespace XSharp.Engine.Entities.Effects;

public partial class ChargingEffect : SpriteEffect
{
    #region StaticFields
    public static readonly Color[] CHARGE_EFFECT_PALETTE =
    [
        Color.Transparent, // 0
        new Color(136, 248, 248, 255), // 1
        new Color(248, 224, 112, 255), // 2
        new Color(248, 248, 248, 255), // 3
        new Color(240, 176, 56, 255), // 4
        new Color(240, 144, 96, 255) // 5
    ];

    public static readonly Color[] CHARGE_LEVEL_1_PALETTE =
        [
        Color.Transparent, // 0
        new Color(248, 248, 248, 255), // 1
        new Color(232, 224, 64, 255), // 2
        new Color(240, 104, 192, 255), // 3
        new Color(160, 240, 240, 255), // 4
        new Color(80, 216, 240, 255), // 5
        new Color(24, 128, 224, 255), // 6
        new Color(0, 184, 248, 255), // 7
        new Color(0, 144, 240, 255), // 8
        new Color(32, 104, 240, 255), // 9
        new Color(248, 176, 128, 255), // 10
        new Color(184, 96, 72, 255), // 11
        new Color(128, 64, 32, 255), // 12
        new Color(248, 248, 248, 255), // 13
        new Color(176, 176, 176, 255), // 14
        new Color(24, 80, 224, 255) // 15
        ];

    public static readonly Color[] CHARGE_LEVEL_2_PALETTE =
    [
        Color.Transparent, // 0
        new Color(248, 248, 248, 255), // 1
        new Color(232, 224, 64, 255), // 2
        new Color(240, 104, 192, 255), // 3
        new Color(224, 224, 248, 255), // 4
        new Color(200, 176, 248, 255), // 5
        new Color(152, 136, 240, 255), // 6
        new Color(176, 168, 248, 255), // 7
        new Color(176, 136, 248, 255), // 8
        new Color(136, 112, 232, 255), // 9
        new Color(248, 176, 128, 255), // 10
        new Color(184, 96, 72, 255), // 11
        new Color(128, 64, 32, 255), // 12
        new Color(248, 248, 248, 255), // 13
        new Color(176, 176, 176, 255), // 14
        new Color(144, 0, 216, 255) // 15
    ];
    // X3 native palette program0144, $8C:A5A0 (SNES five-bit expansion).
    // Authored atlas indices1/13 correspond to native13/1 respectively.
    public static readonly Color[] CHARGE_LEVEL_4_PALETTE =
    [
        Color.Transparent, new(248,208,152,255), new(232,224,64,255), new(240,64,16,255),
        new(248,208,152,255), new(240,160,120,255), new(224,136,40,255), new(248,168,40,255),
        new(224,136,40,255), new(224,72,32,255), new(248,176,128,255), new(184,96,72,255),
        new(128,64,32,255), new(224,224,224,255), new(240,160,120,255), new(136,0,0,255)
    ];
    #endregion

    #region Precache
    [Precache]
    new internal static void Precache()
    {
        Engine.PrecachePalette("chargeLevel1Palette", CHARGE_LEVEL_1_PALETTE);
        Engine.PrecachePalette("chargeLevel2Palette", CHARGE_LEVEL_2_PALETTE);
        Engine.PrecachePalette("chargeLevel4Palette", CHARGE_LEVEL_4_PALETTE);
        Engine.PrecachePalette("chargingEffectPalette", CHARGE_EFFECT_PALETTE);

        var xChargingEffectsSpriteSheet = Engine.CreateSpriteSheet("X Charging Effects", true, false);

        var sequence = xChargingEffectsSpriteSheet.AddFrameSquence("ChargingLevel1");
        Engine.AddChargingEffectFrames(sequence, 1);

        sequence = xChargingEffectsSpriteSheet.AddFrameSquence("ChargingLevel2");
        Engine.AddChargingEffectFrames(sequence, 2);
        foreach (var game in new[] { OriginalGame.X1, OriginalGame.X2, OriginalGame.X3 })
        {
            var sheet = Engine.CreateSpriteSheet(game + " Native Charge Particles", true, true);
            sheet.CurrentTexture = Engine.CreateImageTextureFromAsset("Sprites.X." + game + "ChargeParticles.png");
            for (int stage = 0; stage < 3; stage++)
                for (int image = 0; image < NativeChargeParticles.Images; image++)
                    sheet.AddFrame(new XSharp.Math.Fixed.Geometry.Box(image * 64 + 31, stage * 64 + 31,
                        image * 64, stage * 64, 64, 64), XSharp.Math.Fixed.Geometry.Box.EMPTY_BOX);
            sheet.ReleaseCurrentTexture();
        }
    }
    #endregion


    private bool soundPlayed;

    private EntityReference<Player> charger;
    [XSharp.Serialization.NotSerializable]
    private bool chargeSoundCaptured;
    [field: XSharp.Serialization.NotSerializable]
    private OriginalGame? SoundGame
    {
        get => chargeSoundCaptured ? field : Charger?.NativeChargeSoundGame;
        set;
    }
    private OriginalGame? NativeGame => SoundGame;
    public override bool InitializeInCurrentUpdate => Charger?.UsesNativeCharge == true || Charger?.UsesX1Charge == true;
    // X2 $80:D107 and X3 $00:DC13 visit the twelve effects in address order.
    public override int ControllerPriority => HasX2ParticleSlot || HasX3ParticleSlot
        ? 1000 + (CameraEventSlotAddress - 0x0B48) / 32 : base.ControllerPriority;

    protected override byte? OriginalObjectQueue => HasX2ParticleSlot || HasX3ParticleSlot ? (byte)2 : base.OriginalObjectQueue;
    protected override int? ObjectSubmissionIndex => HasX2ParticleSlot ? x2ParticleSlot.Address :
        HasX3ParticleSlot ? X3SubmissionOrder(x3ParticleSlot.Address) : base.ObjectSubmissionIndex;

    public byte NativeParticleImage => NativeChargeParticles.Image(FrameCounter + initialParticlePhase);
    internal int NativeParticleStage
    {
        get; private set;
    }

    internal void UpdateNativePresentation()
    {
        if (NativeGame is not { } game)
            return;
        NativeParticleStage = HasX3ParticleSlot ? x3Particle.Stage :
            game == OriginalGame.X1 ? NativeChargeParticles.StageX1(NativeParticleStage, Charger.X1BusterChargeState,
            Charger.X1ChargeArms, Charger.OriginalX1ChargeRules)
            : NativeChargeParticles.Stage(game, NativeParticleStage, Charger.NativeBusterChargeState);
        PaletteName = null; // The source sprites carry their own RGBA palettes.
        Animating = false; // Native presentation reads simulation age, never the render clock.
    }

    protected override void RenderAnimation(IRenderTarget target, Animation animation)
    {
        if (NativeGame is { } game)
        {
            if (NativeParticleStage > 0 && (game == OriginalGame.X1 ? Charger.X1BusterChargeState.Phase : Charger.NativeBusterChargeState.Phase) >= 4)
                animation.Render(target, Engine.GetSpriteSheetByName(game + " Native Charge Particles")
                    .GetFrame((NativeParticleStage - 1) * NativeChargeParticles.Images + NativeParticleImage));
            return;
        }
        base.RenderAnimation(target, animation);
    }

    // X1 $81:A209 copies the integrated player coordinates into the particle
    // slot before the map collision pass at $80:D268 pushes X out of the floor.
    // X2 $2A:C1C5 copies both integrated words before terrain pushout.
    // The slot's fractional bytes survive every visit, including birth.
    private XSharp.Math.Fixed.Geometry.Vector NativeOrigin =>
        HasX2ParticleSlot ? X2ParticleOrigin :
        HasX3ParticleSlot ? X3ParticleOrigin :
        (NativeGame == OriginalGame.X1 && Charger.Physics is StrictMegaManXPhysicsProfile
            ? Charger.ArmAttachmentOrigin : Charger.Origin).RoundToFloor();

    private Direction ParticleFacing(Player owner) => HasX3ParticleSlot ? owner.X3AttachmentFacing : owner.Direction;

    public Player Charger
    {
        get => charger;
        set
        {
            charger = value;
            if (value != null)
            {
                Origin = HasX2ParticleSlot || HasX3ParticleSlot ? NativeOrigin :
                    value.UsesNativeCharge || value.UsesX1Charge ? value.Origin.RoundToFloor() : value.Hitbox.Center;
                Direction = ParticleFacing(value);
            }
        }
    }

    public int Level
    {
        get => NativeParticleStage;

        set
        {
            if (value is < 1 or > 2)
                return;

            NativeParticleStage = value;
            if (CurrentAnimation != null)
                CurrentAnimationIndex = NativeParticleStage - 1;
        }
    }

    public ChargingEffect()
    {
        SpriteSheetName = "X Charging Effects";
        PaletteName = "chargingEffectPalette";

        SetAnimationNames("ChargingLevel1", "ChargingLevel2");
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();

        Origin = NativeGame.HasValue ? NativeOrigin : Charger.Hitbox.Center;
        // The original dispatchers sample the player directly. Parenting would
        // also apply subsequent fractional displacement to the shared slot.
        if (!HasX2ParticleSlot && !HasX3ParticleSlot) Parent = Charger;
        Direction = ParticleFacing(Charger);

        SoundGame = Charger.NativeChargeSoundGame;
        chargeSoundCaptured = true;

        if (HasX3ParticleSlot)
        {
            if (!BeginX3Particle())
            {
                Kill();
                return;
            }
            SubmitX3Particle();
        }
        if (NativeGame.HasValue)
            UpdateNativePresentation();
        else
            Level = NativeParticleStage is 1 or 2 ? NativeParticleStage : 1;
    }

    protected override void OnThink()
    {
        // $2A:C185 releases the slot during this pass, before the next
        // gameplay update can ask for another player effect.
        if (HasX2ParticleSlot && (Charger is not { Alive: true, MarkedToRemove: false } owner ||
            owner.Health <= 0 || owner.NativeBusterChargeState.Phase < 4))
        {
            Kill();
            return;
        }

        if (HasX3ParticleSlot && !AdvanceX3Particle())
        {
            Kill();
            return;
        }

        bool native = SoundGame.HasValue;
        if (!soundPlayed && !native)
        {
            Engine.StartLegacyBusterChargeSound();
            soundPlayed = true;
        }

        base.OnThink();
    }

    protected override void OnPostThink()
    {
        base.OnPostThink();
        if (NativeGame.HasValue && Charger != null)
        {
            Origin = NativeOrigin;
            Direction = ParticleFacing(Charger);
            if (HasX3ParticleSlot) SubmitX3Particle();
        }
    }

    protected override void OnDeath()
    {
        var sourceGame = SoundGame;
        if (sourceGame is { } game)
            Engine.StopNativeChargeSound(game);
        else
            Engine.StopSound(2, "X Charge");
        base.OnDeath();
        x2ParticleSlot = default;
        x3ParticleSlot = default;
        x3Particle = default;
        x3ChargePool = null;
        x3Imported = false;
        initialParticlePhase = 0;
    }
}
