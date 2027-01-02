using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Math.Geometry;

namespace XSharp.Engine.Entities.Enemies.Bosses;

public delegate void BossDefeatedEvent(Boss boss, Player killer);

/// <summary>Prepares the shared fortress encounter tracks only for their consumers.</summary>
public abstract class FortressBoss : Boss
{
    public override bool UsesSigmaBossMusic => true;

    internal static void PrecacheIntroduction()
    {
        Engine.PrecacheSound("Sigma Boss Intro", @"OST\X1\05 - Sigma Intro 1.mp3");
    }

    [Precache]
    internal static void PrecacheFortressMusic()
    {
        PrecacheIntroduction();
        Engine.PrecacheSound("Sigma Boss Battle", @"OST\X1\06 - Sigma Boss Battle.mp3");
    }
}

public abstract partial class Boss : Enemy, IStageMusicEffect
{
    protected override byte NativeDamageCommand => XSharp.Engine.Players.CommonAudioProfile.BossHit(SoundGame);
    #region StaticFields
    // The interval between each position is five frames.
    private static readonly Vector[] EXPLOSION_ORIGIN_OFFSETS =
    [
        (-28, 10), // 0
        (16, -36),
        (-11, 21),
        (-25, -8),
        (29, -28),
        (-27, 6),
        (-18, -22),
        (-15, -8),
        (-27, -34),
        (-10, -36),
        (-22, 4), // 10
        (5, -33),
        (14, 2),
        (-4, 17),
        (5, -9),
        (26, 8),
        (30, -38),
        (8, -34),
        (-12, -25),
        (-14, -21),
        (28, -12), // 20
        (-2, -30),
        (1, -8),
        (16, -18),
        (9, -29),
        (21, 17),
        (-20, -34),
        (-14, -7),
        (-12, 5),
        (29, 8),
        (-21, -7), // 30 - Blink for two frames, step two frames, blink for more two frames, step two frames and finally blink for more two frames
        (25, 11),
        (-4, 0),
        (-11, -14), // 33 - Start fade out the tilemaps white and boss to black here. Fade out take 60 frames.
        (7, -17),
        (-27, 15),
        (-30, 12),
        (25, -5),
        (5, 4),
        (-30, -29),
        (10, -33), // 40
        (15, -9),
        (-19, 24),
        (22, 24),
        (-19, -30), // 44 - Pause fade out here
        (0, -32),
        (-29, 12),
        (-23, -24),
        (-1, -15),
        (3, 8),
        (-17, 17), // 50
        (-3, 5),
        (6, 8),
        (27, -18),
        (18, 24),
        (-9, 16),
        (-19, -7),
        (-17, 3),
        (-15, 17),
        (-19, 14),
        (-9, -17), // 60
        (25, -35),
        (4, -27),
        (-3, 23),
        (-9, 13),
        (14, -38),
        (-23, -11),
        (-17, 16),
        (-26, -3),
        (24, -38),
        (4, -27), // 70
        (-15, -15), // 71 - Boss start fading to transparent here and take 30 frames
        (17, -38),
        (3, -11),
        (28, 7),
        (29, 16),
        (32, -28),
        (13, -9),
        (-18, -35) // 78
        // Fading back from white start before 30 frames
    ];

    public const int BOSS_HP = 32;
    public const int DEFAULT_BOSS_INVINCIBILITY_TIME = 68;
    public static readonly FixedSingle BOSS_HP_LEFT = 233;
    #endregion

    #region Precache
    // The victory bank depends on the incoming game. A host can change games
    // without rebuilding its sound cache or its derived boss actions.
    [Precache(PerLevel = true)]
    new internal static void Precache()
    {
        Engine.PrecacheSound("Boss Intro", @"OST\X1\19 - Boss Intro.mp3");
        Engine.PrecacheSound("Boss Battle", @"OST\X1\20 - Boss Battle.mp3");
        Engine.PrecacheVictorySound();
        Engine.PrecacheSound("Boss Explosion", @"X1\Boss Explosion.wav");
        Engine.PrecacheSound("Boss Final Explode", @"X1\Boss Final Explode.wav");
    }
    #endregion

    public event BossDefeatedEvent BossDefeatedEvent;

    /// <summary>Selects the shared X1 fortress/Vile tracks for room entry and health-fill completion.</summary>
    public virtual bool UsesSigmaBossMusic => false;

    /// <summary>The body starts its own introduction and music on admission by the door.</summary>
    public virtual bool ControlsDoorIntroduction => false;
    public virtual bool FadeBackdropWithBackground => Exploding && UseX1DefeatSequence;
    public virtual bool PlayStageClearMusic => true;
    public virtual bool PausesX3PaletteCycles => false;

    /// <summary>Optional player screen X and horizontal step while this
    /// encounter owns the introduction. The map's focus bounds take precedence.</summary>
    public virtual (int ScreenX, int MaxStep)? IntroductionCameraFocus => null;

    internal virtual int IntroSpawnDelay => 64;

    private EntityReference<BossHealthHUD> healthHUD;
    private string bossPaletteName;

    public BossHealthHUD HealthHUD => healthHUD;

    public bool HealthFilling
    {
        get;
        private set;
    }

    public int HealthFillingFrameCounter
    {
        get;
        private set;
    }

    public FixedSingle MaxHealth
    {
        get;
        protected set;
    }

    public int InvincibilityFrames
    {
        get;
        protected set;
    } = DEFAULT_BOSS_INVINCIBILITY_TIME;

    public bool Exploding
    {
        get;
        private set;
    }

    public int ExplodingFrameCounter
    {
        get;
        private set;
    }

    public bool LockPlayerOnDefeat
    {
        get;
        set;
    } = true;

    protected Boss()
    {
    }

    protected override void OnCreate()
    {
        base.OnCreate();

        healthHUD = Engine.Entities.Create<BossHealthHUD>(new
        {
            Boss = this,
            Visible = false
        });
    }

    // X3 $02:DF64 tests bit 1 of $09CC before decrementing $37.
    // A hit first clears the OBJ palette bits unconditionally. Expiry restores $38.
    internal static bool X3FlashVisible(int remaining, bool justHit, byte clock) =>
        justHit || remaining > 0 && (clock & 2) == 0;

    // The controller owns the native recovery timer. Weakness reactions may
    // extend or shorten it independently of Sprite's ordinary blink duration.
    protected virtual int? DamageFlashTicks => null;
    protected override bool UsesSingleHitFlash => DamageFlashTicks == null;
    protected virtual string DamageFlashPaletteName => "flashingPalette";

    public override Palette Palette
    {
        get
        {
            if (DamageFlashTicks is not int remaining || Exploding || Health <= 0)
                return base.Palette;
            // Some profiles complete PostThink before presentation.
            bool justHit = Blinking && BlinkAge <= (Engine.UpdatePlayerPhysicsBeforeActors ? 1 : 0);
            byte clock = Engine.Player?.X3LogicCounter ?? unchecked((byte)Engine.FrameCounter);
            return X3FlashVisible(remaining, justHit, clock)
                ? Engine.GetPaletteByName(DamageFlashPaletteName) ?? base.Palette
                : base.Palette;
        }
        set => base.Palette = value;
    }

    protected override void OnBlink(int frameCounter)
    {
        if (!UsesSingleHitFlash)
        {
            if (Exploding) Blinking = false;
            return;
        }
        if (!Exploding)
        {
            if (frameCounter % 2 == 0)
                PaletteName = PaletteName != "flashingPalette" ? "flashingPalette" : bossPaletteName;
        }
        else
        {
            Blinking = false;
            PaletteName = bossPaletteName;
        }
    }

    protected override void OnEndBlinking()
    {
        if (UsesSingleHitFlash) PaletteName = bossPaletteName;
    }

    protected override void OnDamaged(Sprite attacker, FixedSingle damage)
    {
        if (!Engine.HasCommonSound(XSharp.Engine.Players.CommonAudioAction.BossDamage, SoundGame, NativeDamageCommand))
            Engine.PlaySound(2, "Big Hit", true);
        else if (attacker is not Weapon && attacker is not INativeWeaponAttack && Health > 0)
            Engine.PlayCommonSound(XSharp.Engine.Players.CommonAudioAction.BossDamage, SoundGame, "Nonlethal weapon damage", GetType().FullName, NativeDamageCommand);
        if (Health <= 0) return;
        MakeInvincible(InvincibilityFrames);

        if (!Exploding)
            MakeBlinking(InvincibilityFrames);
    }

    // Mixed and custom profiles may bypass the controller's native weapon table.
    // The exposed Mavericks in X2 ($06:F3A4) and X3 ($06:E4A5) take 1/1/2
    // from columns 00/01/03. The controller still owns flash and guard states.
    protected virtual bool DashPelletBonus => SoundGame != XSharp.Engine.Content.OriginalGame.X3;

    protected virtual byte? BusterResponse(byte column) => column switch
    {
        0 => 1,
        1 when SoundGame != XSharp.Engine.Content.OriginalGame.X1 => 1,
        3 when SoundGame != XSharp.Engine.Content.OriginalGame.X1 => 2,
        6 => DashPelletBonus ? (byte)2 : (byte)1,
        _ => null
    };

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        if (Exploding)
            return false;

        if (attacker is IBusterAttack buster)
        {
            if (damage <= 0)
                return false;
            byte? response = BusterResponse(buster.NativeWeaponIndex);
            if (response == 0x80)
            {
                if (attacker is Weapon shot)
                {
                    shot.ReflectionSoundGame = SoundGame;
                    shot.Reflect();
                }
                damage = 0;
                return false;
            }
            // Keep the legacy X1 and upgraded-shot defaults for unmapped columns.
            if (!response.HasValue && attacker is BusterWeapon legacy)
                damage = legacy.BusterKind switch
                {
                    XSharp.Engine.Content.PlayerWeaponKind.SemiCharged => 2,
                    XSharp.Engine.Content.PlayerWeaponKind.Charged => 3,
                    _ => damage
                };
        }

        return base.OnTakeDamage(attacker, ref damage);
    }

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage)
    {
        if (damage > 0 && attacker is IBusterAttack shot && BusterResponse(shot.NativeWeaponIndex) is byte response)
            return response == 0x80 ? 0 : response;

        // The weapon's outgoing row describes common enemies. Use the reviewed
        // X3 Maverick receiver policy for a saber hitting a boss, including a
        // cross-game host such as Penguin. Individual boss overrides remain free
        // to implement their own immunity/resistance phases.
        return damage > 0 && attacker is X3SaberWeapon saber
            ? XSharp.Engine.Players.X3SaberDamageData.StandardBoss(saber.NativeWeaponIndex)
            : base.GetWeaponDamage(attacker, damage);
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();

        Health = 0;
        MaxHealth = BOSS_HP;
        HealthFilling = false;
        KillOnOffscreen = false;
        bossPaletteName = PaletteName;
        Exploding = false;
        ExplodingFrameCounter = 0;
        defeatMusic = null;
        x2Opening = 0;
        ResetX3Defeat();

        HealthHUD.Spawn();
    }

    protected override void OnDeath()
    {
        StopDefeatMusic();
        HealthHUD.Kill();

        base.OnDeath();
    }

    protected override void OnThink()
    {
        base.OnThink();

        if (HealthFilling)
        {
            bool nativeFill = Engine.HasNativeSoundAssets(SoundGame);
            bool x1Fill = SoundGame == XSharp.Engine.Content.OriginalGame.X1;
            if (HealthFillingFrameCounter % 2 == 0)
            {
                // X1 $81:B5E5 queues 0C before HP++; X2 $02:CD42 and X3 $07:BDBD
                // queue 15 after HP++. All three use alternate updates. Keep the host fill channel.
                if (nativeFill && x1Fill)
                    Engine.PlayNativeSound(SoundGame, 0x0C, "Boss health fill tick", GetType().FullName, channelIndex: 0);
                Health++;
                if (nativeFill && !x1Fill)
                    Engine.PlayNativeSound(SoundGame, 0x15, "Boss health fill tick", GetType().FullName, channelIndex: 0);

                if (Health == MaxHealth)
                {
                    HealthFilling = false;
                    OnHealthFilled();
                }
            }

            if (!nativeFill)
                Engine.PlaySound(0, "X Life Gain");

            HealthFillingFrameCounter++;
        }
        else if (x2Opening != 0)
            AdvanceX2Opening();
        else if (Exploding)
        {
            bool x1 = UseX1DefeatSequence;
            bool mixedLoop = !UsesX2Defeat && !UsesX3Defeat;
            if (x1)
                AdvanceX1Explosions();
            else if (UsesX2Defeat)
                AdvanceX2Defeat();
            else if (UsesX3Defeat)
                AdvanceX3Defeat();
            else if (ExplodingFrameCounter % 5 == 0)
            {
                int index = ExplodingFrameCounter / 5;
                if (index < EXPLOSION_ORIGIN_OFFSETS.Length)
                {
                    Vector offset = EXPLOSION_ORIGIN_OFFSETS[index];
                    Engine.CreateExplosionEffect(Origin + offset, ExplosionEffectSound.NONE);
                }
            }

            if (mixedLoop)
                AdvanceDefeatFading(x1, ExplodingFrameCounter);

            if (ExplosionFinished)
                FinishExplosion();
            else if (UsesX1DefeatBody)
                AdvanceX1DefeatBody(holding: false);

            ExplodingFrameCounter++;
            if (mixedLoop && ExplodingFrameCounter == (x1 ? 314 : EXPLOSION_ORIGIN_OFFSETS.Length * 5))
                PlayExplosionEnd();
        }
    }

    internal bool UsesX2Defeat => !UseX1DefeatSequence && SoundGame == XSharp.Engine.Content.OriginalGame.X2;

    // The X2 renderer currently presents the colors sampled by this body
    // visit. The task's subsequent buffer write does not date the scanout.
    internal int DefeatPaletteTick => UsesX3Defeat ? X3DefeatPaletteTick : ExplodingFrameCounter - 1;

    // The encounter reads $0058 after the base update increments the counter.
    protected byte X2DefeatStatus => X2DefeatPalette.Status(ExplodingFrameCounter - 1);

    // $2A:C02C stops submitting the X2 body at status five. Keep the
    // same cut-off for a body drawn on the background plane.
    protected bool HideDefeatBody => UsesX2Defeat && X2DefeatStatus >= 5 || UsesX3Defeat && HideX3DefeatBody;

    public override void Render(IRenderTarget target)
    {
        if (Exploding && HideDefeatBody)
            return;
        base.Render(target);
    }

    private void AdvanceX1DefeatFading(int tick)
    {
        var palette = new X1DefeatPalette(tick);
        if (tick is >= 120 and < 132)
        {
            Engine.FadingControl.FadingLevel = palette.Flash ? new Vector4(1, 1, 1, 0) : Vector4.Zero;
            Engine.FadingControl.FadingColor = new Color(248, 248, 248, 255);
        }

        var foreground = Engine.World.ForegroundLayout.FadingControl;
        var background = Engine.World.BackgroundLayout.FadingControl;
        byte amount = (byte)(palette.MapLevel << 3);
        if (tick == 0 || tick is >= 132 and <= 192)
        {
            // $84:A6EE biases red once. $84:A855 and $84:A8B0 brighten
            // the map and darken the biased body independently.
            byte red = (byte)System.Math.Min(248, 56 + amount);
            foreground.SetRgbAddSubtract(red, amount, amount, 0);
            background.SetRgbAddSubtract(red, amount, amount, 0);
            FadingControl.SetRgbAddSubtract(56, 0, 0, amount);
        }
        else if (tick is >= 283 and <= 313)
        {
            int channel = palette.BossRise << 3;
            FadingControl.Flags = FadingFlags.COLORS;
            FadingControl.FadingLevel = new Vector4(1, 1, 1, 0);
            FadingControl.FadingColor = new Color(channel, channel, channel, 255);
        }
        else if (tick is >= 353 and <= 413)
        {
            foreground.SetRgbMinimum(amount);
            background.SetRgbMinimum(amount);
        }
    }

    private void AdvanceDefeatFading(bool x1, int tick)
    {
        if (x1)
        {
            AdvanceX1DefeatFading(tick);
            return;
        }
        const int flashStart = 150;
        if (tick >= flashStart && tick < flashStart + 12)
        {
            int frame = tick - flashStart;
            if (frame % 4 is 0 or 1)
            {
                Engine.FadingControl.FadingLevel = new Vector4(1, 1, 1, 0);
                Engine.FadingControl.FadingColor = Color.White;
            }
            else
            {
                Engine.FadingControl.FadingLevel = Vector4.Zero;
            }
        }
        else if (tick is >= 165 and < 225)
        {
            float fadingLevel = (tick - 165) / 59f;

            var level = new Vector4(fadingLevel, fadingLevel, fadingLevel, 0);

            Engine.World.ForegroundLayout.FadingControl.FadingLevel = level;
            Engine.World.ForegroundLayout.FadingControl.FadingColor = Color.White;

            Engine.World.BackgroundLayout.FadingControl.FadingLevel = level;
            Engine.World.BackgroundLayout.FadingControl.FadingColor = Color.White;

            FadingControl.FadingLevel = new Vector4(fadingLevel, fadingLevel, fadingLevel, 0);
            FadingControl.FadingColor = Color.Black;
        }
        else if (tick is >= 355 and < 385)
        {
            float fadingLevel = (tick - 355) / 29f;
            FadingControl.FadingLevel = new Vector4(1, 1, 1, fadingLevel);
            FadingControl.FadingColor = Color.Transparent;
        }
        else if (tick is >= 390 and < 422)
        {
            float fadingLevel = 1 - (tick - 390) / 31f;
            var level = new Vector4(fadingLevel, fadingLevel, fadingLevel, 0);

            Engine.World.ForegroundLayout.FadingControl.FadingLevel = level;
            Engine.World.ForegroundLayout.FadingControl.FadingColor = Color.White;

            Engine.World.BackgroundLayout.FadingControl.FadingLevel = level;
            Engine.World.BackgroundLayout.FadingControl.FadingColor = Color.White;
        }
    }

    // $84:A956 enters step $14 on the final scatter (effect tick 313).
    // Callers test the updated step. Their clocks can keep running after
    // submission stops. The terminal return retires without a pose tick.
    internal void AdvanceX1DefeatBody(bool holding)
    {
        // $84:A6C6 saves the player action on the first restricted
        // visit, after the hit that selected the defeat controller.
        if (holding && LockPlayerOnDefeat && UseX1DefeatSequence)
            Engine.Player?.BeginX1BossHold();
        bool submit = holding || ExplodingFrameCounter < 313;
        OnX1DefeatBody(holding, submit);
        Visible = submit;
    }

    protected virtual void OnX1DefeatBody(bool holding, bool submit) { }

    private void AdvanceX1Explosions()
    {
        int tick = ExplodingFrameCounter;
        // $84:A762 restores player control briefly before requesting wait.
        // $84:9FB2 also advances the generator once.
        if (tick == 0 && Engine.Player.Health > 0)
            Engine.RNG.NextValue();

        // $84:AA85 and $84:A4C9 share the global four-update gate.
        // $84:A95A still attempts scatter on the final palette change.
        if (tick > 313 || !Engine.Player.X1FourTickBoundary)
            return;
        Vector center = Origin.RoundToFloor();
        // $84:A836 also tries smoke on the waits between the 31 changes.
        bool checkSmoke = tick < 132 || (tick < 192 && (tick & 1) != 0);
        if (checkSmoke && Engine.FindFreeX1SmallEffectSlot(31) is { } slot)
        {
            X1BossSmoke smoke = Engine.Entities.Create<X1BossSmoke>();
            if (smoke != null)
            {
                int dx = SignedHalf(Engine.RNG.NextValue() & 31);
                int dy = SignedHalf(Engine.RNG.NextValue() & 15);
                smoke.Origin = center + (dx, dy);
                smoke.NativeSlot = slot;
                // Both defeat effects inherit the player's OBJ plane. Their
                // queues then put smoke ($FF) ahead of the burst ($00).
                smoke.Layer = Engine.Player.Layer;
                // $84:AAB9/$84:AACD copy only the integer words. The
                // native $09/$80 drift starts from the previous slot fractions.
                Engine.RetainX1SmallEffectPosition(smoke, slot);
                smoke.DriftRight = Direction == Direction.LEFT;
                smoke.Spawn();
            }
        }

        // $84:AA6D uses a 64x64 square beginning at (-31,-31).
        // The first draw selects the sound, even with a mixed explosion loop.
        Engine.RNG.NextValue();
        int x = (Engine.RNG.NextValue() & 63) - 31;
        int y = (Engine.RNG.NextValue() & 63) - 31;
        Engine.CreateExplosionEffect(center + (x, y), ExplosionEffectSound.NONE);

        static int SignedHalf(int n) => (n & 1) == 0 ? n >> 1 : -(n >> 1);
    }

    protected virtual void OnPlayBossBattleOST()
    {
        if (UsesSigmaBossMusic)
            Engine.PlaySigmaBossBatleOST();
        else
            Engine.PlayBossBatleOST();
    }

    // A fortress can have several room bosses before the stage's final occupant.
    // Only the actor already placed in the destination may claim this closing door.
    public virtual bool IsDoorRematchAt(Vector cameraLeftTop) => false;

    // A placed boss may already have had its regular pass when the last
    // door panel closes. The admission visit belongs to this same tick.
    protected internal virtual void OnDoorRematchStarted() { }

    protected bool TryBeginPlacedEncounter(bool rematch = false) => Engine.TryBeginPlacedBoss(this, rematch);

    protected void EndPlacedIntroduction() => Engine.FinishBossIntroduction();

    protected virtual void NotifyDefeated() => BossDefeatedEvent?.Invoke(this, Engine.Player);

    // Some actors poll their final latch after movement in their own update.
    protected void FinishExplosion()
    {
        if (!Exploding) return;
        // KillOnNextFrame leaves the actor drawable on the victory update.
        // Preserve a suppressed body before releasing the effect and notifying the room.
        if (HideDefeatBody)
            Visible = false;
        Exploding = false;
        if (holdingDefeatedPlayer)
        {
            holdingDefeatedPlayer = false;
            Engine.Player.ForcedState = PlayerState.NONE;
        }
        NotifyDefeated();
        if (UseX1DefeatSequence)
            RetireX1DefeatBody();
    }

    protected virtual void RetireX1DefeatBody() => KillOnNextFrame();

    protected virtual bool ExplosionFinished =>
        UsesX2Defeat ? ExplodingFrameCounter >= X2CompletionPoll :
        UsesX3Defeat ? X3DefeatFinished :
        ExplodingFrameCounter >= (UseX1DefeatSequence ? 443 : 78 * 5 + 32 + 2 * 60);

    protected virtual void PlayExplosionLoop() => Engine.PlayBossExplosionLoop();

    protected virtual void PlayExplosionEnd() => Engine.PlayBossExplosionEnd();

    protected virtual void OnHealthFilled() => OnStartBattle();

    protected virtual void OnStartBattle()
    {
        Engine.FinishBossIntroduction();
        Engine.Player.InputLocked = false;
        Engine.Player.Invincible = false;

        OnPlayBossBattleOST();
    }

    protected void StartHealthFilling()
    {
        HealthHUD.Visible = true;
        HealthFilling = true;
        HealthFillingFrameCounter = 0;
    }

    protected override bool OnBreak()
    {
        Die();
        return false;
    }

    // The eight stage bosses share the $84:A66D hold in both physics
    // profiles. Only the strict profile borrows X's native action slot,
    // pose clocks and scatter sequence.
    protected virtual bool IsX1Maverick => false;
    protected internal virtual bool UseX1DefeatSequence => IsX1Maverick && Engine.Player?.Physics is StrictMegaManXPhysicsProfile;

    // The actor may retain its native animation without borrowing the player's action slot.
    protected internal virtual bool UsesX1DefeatBody => UseX1DefeatSequence;

    // A mid-stage refight temporarily borrows the room slot from the dormant final boss.
    [field: XSharp.Serialization.NamedSnapshotOnly]
    internal EntityReference<Boss> SuspendedBoss { get; set; }
    private bool holdingDefeatedPlayer;

    protected virtual void OnDying()
    {
        if (UsesX2Defeat)
        {
            BeginX2Opening();
            return;
        }
        if (UsesX3Defeat)
        {
            BeginX3Dying();
            return;
        }
        // The stage bosses already requested $13 on the lethal visit.
        // Only the freeze callback starts $21 after 60 restricted visits.
        if (IsX1Maverick || UseX1DefeatSequence) return;
        Engine.StopAllSounds();
        Explode();
    }

    protected virtual bool KeepVelocityOnDefeat => false;

    // A room-specific destruction controller may own both the freeze
    // callback and the point at which the battle track starts fading.
    protected virtual bool ControlsDefeatEffects => false;

    public void Die()
    {
        // Zero HP already excludes additional hits. Scripted defeats may leave HP.
        Invincible = Health > 0;
        if (!KeepVelocityOnDefeat)
            Velocity = Vector.NULL_VECTOR;
        if (!ControlsDefeatEffects)
        {
            if (IsX1Maverick || UseX1DefeatSequence)
                Engine.GetSoundChannelByIndex(3)?.StopStream();
            else
                Engine.StopBossBattleOST();
        }
        if (LockPlayerOnDefeat && Engine.Player is { Alive: true } player)
            player.BeginBossDefeatHold(UseX1DefeatSequence, UsesX2Defeat);
        if (UsesX2Defeat)
            PrepareX2Defeat();
        else if (!UsesX3Defeat && !ControlsDefeatEffects)
            Engine.FreezeSprites(60, Explode);

        OnDying();
    }

    public virtual void Explode()
    {
        if (Alive && !Exploding)
        {
            if (LockPlayerOnDefeat)
            {
                var player = Engine.Player;
                if (UseX1DefeatSequence)
                    player.EndX1BossHold();
                player.Invincible = true;
                player.InputLocked = true;
                player.Blinking = false;
                if (!player.ContinueShoryukenOnDefeat())
                {
                    if (UseX1DefeatSequence && player.Landed && player.ForcedState == PlayerState.NONE)
                    {
                        holdingDefeatedPlayer = true;
                        player.ForcedState = PlayerState.STAND;
                    }
                    else
                        player.StopMoving();
                }
            }

            Exploding = true;
            ExplodingFrameCounter = 0;
            if (UsesX2Defeat)
                StartX2Defeat();
            else if (UsesX3Defeat)
                StartX3Defeat();
            else
                PlayExplosionLoop();
        }
    }
}
