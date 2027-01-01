using XSharp.Enemies.Common;
using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;

namespace XSharp.Enemies.X2;

/// <summary>The five field layouts in native table order, from the bottom of stage 09 upward after Intro.</summary>
public enum SlidameLayout : byte
{
    Intro, StageNineBottom, StageNineLower, StageNineUpper, StageNineTop, Fallback
}

/// <summary>Slidame waits for X, then rises to the placement's encounter height.</summary>
public sealed class Slidame : ContentEnemy, IX2LegacyPlacement, IX2PlayerTerrainField
{
    void ISerializableListener.OnDeserialized(Serializer serializer) =>
        IX2LegacyPlacement.Restore(this, serializer, GetConfigurationValue<object?>, SetConfigurationValue<object>);

    // Native anchors share X with their event positions. Store the displacement so
    // the same variants work at arbitrary positions in authored levels.
    private static readonly int[] RiseDistance = [278, 406, 462, 462, 558];
    private static readonly FixedSingle RiseSpeed = FixedSingle.FromSubpixels(0x02A0);

    private enum Phase
    {
        Waiting, Rising, AtAnchor, Departing, Fractured, Parked, Restoring, Leaving
    }
    private static readonly int[] LeaveHeights = [528, 592, 656, 672, 736];

    // $06:BB59, indexed by (the next random byte & $3C) / 4.
    private static readonly (short X, short Up)[] Drift =
    [
        (0, 672), (336, 580), (474, 474), (580, 336),
        (0, 672), (336, 580), (474, 474), (580, 336),
        (-672, 0), (-580, 336), (-474, 474), (-336, 580),
        (-672, 0), (-580, 336), (-474, 474), (-336, 580)
    ];

    private Phase phase;
    private int controllerAge;
    [NamedSnapshotOnly] private NativeSpriteAnimation bodyAnimation = new();
    private FixedSingle anchorY;
    private FixedSingle anchorX;
    // Holds the departure update in phase 08 and the reset cursor in phase 0C.
    // Both values are exclusive to their phase, so older actor states keep their field layout.
    private long departureProgress;
    private long fractureFrame;
    private bool restoreOffscreenCull;
    [XSharp.Serialization.NotSerializable]
    private bool? nativeExit;
    [XSharp.Serialization.NotSerializable]
    private long? advancedFieldsFrame;
    private EntityReference<SlidameSideDevice>? left;
    private EntityReference<SlidameSideDevice>? right;
    internal bool SidesReady
    {
        get; private set;
    }
    public SlidameLayout EncounterLayout
    {
        get => GetConfigurationValue(nameof(EncounterLayout), SlidameLayout.Intro);
        set => SetConfigurationValue(nameof(EncounterLayout), value);
    }

    // An unknown placement borrows the Intro motion and field rows. It must
    // never select the Intro terrain reset, even at the original coordinates.
    private bool HasNativeLayout => (int) EncounterLayout < RiseDistance.Length;
    internal int Variant => HasNativeLayout ? (int) EncounterLayout : 0;
    internal bool DrawArmMount => phase is Phase.Rising or Phase.Departing;
    internal bool EncounterActive => phase == Phase.AtAnchor && !MarkedToRemove;
    internal bool RestoringTerrain => phase == Phase.Restoring;
    internal bool Fractured => !MarkedToRemove &&
        (phase == Phase.Fractured || Health == 0 && (phase is Phase.Restoring or Phase.Leaving));
    internal bool KeepsFinishedSides => (phase is Phase.Departing or Phase.Parked) && UsesNativeExit;
    private bool UsesNativeExit => nativeExit ??= HasNativeLayout &&
        SlidameTerrain.UsesNativeExit(Engine, Variant, (anchorX, anchorY + RiseDistance[Variant]));

    public static EnemyDefinition Data
    {
        get;
    } = new(typeof(Slidame),
        new(EnemyMotion.Fly, EnemyAttack.None, EnemyDefense.Normal, Health: 1, Damage: 2,
            Speed: 2.625, Range: 96, Period: 1, Active: 1, JumpSpeed: 0, ShotSpeed: 1),
        nativeAnimation: true)
    {
        PlacementParameters = (source, origin) => new
        {
            Origin = origin,
            EncounterLayout = source < RiseDistance.Length ? (SlidameLayout) source : SlidameLayout.Fallback
        }
    };
    public override EnemyDefinition Definition => Data;
    public override bool UsesGenericController => false;
    public override int ControllerAge => controllerAge;

    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
        SlidameArt.Precache();
        Engine.PrecacheEntityAssets<SlidameAttachment>();
        Engine.PrecacheEntityAssets<SlidameField>();
        Engine.PrecacheEntityAssets<SlidameSideDevice>();
        Engine.PrecacheEntityAssets<SlidameTrail>();
        Engine.PrecacheEntityAssets<X2EnemyExplosion>();
        Engine.PrecacheEntityAssets<X2EnemyDebris>();
        SlidameTerrain.PrecacheExit();
        Engine.PrecacheNativeSoundContext(OriginalGame.X2, "Song-19");
        Engine.PrecacheNativeSoundContext(OriginalGame.X2, "Song-29");
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SetAnimationNames("Idle", "Move", "Attack", "Original");
    }

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        SlidameArt.UsePalette(this);
        Animating = false;
        bodyAnimation = new();
        SelectBodyScript(1);
        Origin = PixelOrigin;
        Velocity = Vector.NULL_VECTOR;
        phase = Phase.Waiting;
        controllerAge = 0;
        anchorY = (Origin.Y.Floor() - RiseDistance[Variant]) & ~1;
        anchorX = Origin.X;
        nativeExit = null;
        left = right = null;
        SidesReady = false;
        restoreOffscreenCull = false;
    }

    private void SelectBodyScript(int selector)
    {
        var script = Data.Art.OriginalAnimation;
        bodyAnimation.Set(script.Table, selector, script.Read);
    }

    // Keep the logical Idle/Move names for the editor and existing saves.
    // The body clock continues through the anchor and the return of the arms.
    internal int BodyPose => bodyAnimation.Frame;

    protected override void RenderAnimation(IRenderTarget target, Animation animation)
    {
        Animation original = GetAnimationByName("Original");
        if (Engine.Editing || original == null)
        {
            base.RenderAnimation(target, animation);
            return;
        }
        original.Visible = animation.Visible;
        original.CurrentFrame = BodyPose;
        original.Render(target);
    }

    protected override void UpdateController()
    {
        if (controllerAge++ == 0 && !SlidameAttachment.SpawnPair(this))
        {
            Kill();
            return;
        }
        UpdateBody();
        if (Visible && !MarkedToRemove)
        {
            var script = Data.Art.OriginalAnimation;
            bodyAnimation.Advance(script.Table & 0xFF0000, script.Read);
        }
    }

    bool IX2PlayerTerrainField.ActiveBeforeTerrain => EncounterActive || KeepsFinishedSides;

    bool IX2PlayerTerrainField.BlocksRise =>
        left?.Target is { Alive: true, MarkedToRemove: false, BlocksRise: true } ||
        right?.Target is { Alive: true, MarkedToRemove: false, BlocksRise: true };

    // $00:D9CC integrates first. Both moving and stopped fields push at
    // $01:D822 before $08:D0E6 corrects the player against the ceiling.
    void IX2PlayerTerrainField.AdvanceBeforeTerrain(Player player)
    {
        if (!Alive || MarkedToRemove || player != ContactPlayer() || advancedFieldsFrame == Engine.FrameCounter)
            return;
        if (KeepsFinishedSides)
            AdvanceStoppedFields(player);
        else if (EncounterActive && left?.Target is { Alive: true, MarkedToRemove: false } a &&
            right?.Target is { Alive: true, MarkedToRemove: false } b)
            AdvanceMovingFields(player, a, b);
        else
            return;
        advancedFieldsFrame = Engine.FrameCounter;
    }

    private void AdvanceStoppedFields(Player? player)
    {
        Direction unused = Direction.NONE;
        left?.Target?.AdvanceFields(player, ref unused);
        right?.Target?.AdvanceFields(player, ref unused);
    }

    private void UpdateBody()
    {
        if (phase == Phase.Rising)
        {
            Velocity = (0, -RiseSpeed);
            return;
        }

        if (phase == Phase.AtAnchor)
        {
            AdvanceEncounter();
            if (UsesNativeExit)
                TryBeginTerrainReset();
            return;
        }
        if (phase == Phase.Fractured)
        {
            AdvanceFracturedEncounter();
            return;
        }
        // $01:D7EC still runs both contact passes on the stopped fields
        // while the linked body departs or waits for the reset threshold.
        if (KeepsFinishedSides)
        {
            if (advancedFieldsFrame != Engine.FrameCounter)
                AdvanceStoppedFields(ContactPlayer());
            advancedFieldsFrame = null;
        }
        if (phase == Phase.Departing)
        {
            if (!UsesNativeExit)
            {
                if (!InDepartureWindow())
                    Kill();
                return;
            }
            if (!InNativeRemovalWindow())
            {
                phase = Phase.Parked;
                HideBody();
                return;
            }
            Origin += Velocity;
            TryBeginTerrainReset();
            return;
        }
        if (phase == Phase.Parked)
        {
            TryBeginTerrainReset();
            return;
        }
        if (phase is Phase.Restoring or Phase.Leaving)
        {
            AdvanceTerrainReset();
            return;
        }
        if (Engine.Player is not { Alive: true, Dying: false } player)
            return;

        // $01:AEFA checks strict integer-coordinate bounds and arms the next update.
        Vector delta = player.PixelOrigin - PixelOrigin;
        if (delta.X.Abs >= 96 || delta.Y.Abs >= 64)
            return;
        phase = Phase.Rising;
        SelectBodyScript(2);
        // The encounter can rise above the ordinary sprite culling area.
        restoreOffscreenCull = KillOnOffscreen;
        KillOnOffscreen = false;
        CurrentAnimationName = "Move";
    }

    protected override void DoPhysics()
    {
        // These native phases add the stored velocity themselves after running their map/exit logic.
        if (phase is Phase.Parked or Phase.Restoring or Phase.Leaving || phase == Phase.Departing && UsesNativeExit)
            return;
        bool rose = phase == Phase.Rising && Velocity.Y == -RiseSpeed;
        base.DoPhysics();
        if (phase is not (Phase.Waiting or Phase.Rising))
            return;

        if (rose && System.Math.Abs(Origin.Y.Floor() - anchorY.Floor()) < 4)
        {
            // $01:AF6B clears both fractional bytes after the post-motion tolerance check.
            Origin = (Origin.X.Floor(), anchorY);
            phase = Phase.AtAnchor;
            CurrentAnimationName = "Idle";
        }

        // $01:AF3E, AF68 and AF83 all jump to B01B. Check after the rise
        // and possible snap, before object 05 can observe the anchored phase.
        if (UsesNativeExit)
            TryBeginTerrainReset();
        if (phase != Phase.AtAnchor)
            return;

        if (Engine.Entities.Count > Consts.MAX_ENTITIES - 2)
        {
            Kill();
            return;
        }
        left = SpawnSide(false);
        right = SpawnSide(true);
    }

    protected override void OnDeath()
    {
        if (restoreOffscreenCull)
            KillOnOffscreen = true;
        base.OnDeath();
    }

    protected override bool OnBreak()
    {
        if (Fractured)
            return false;
        bool anchored = phase == Phase.AtAnchor;
        phase = Phase.Fractured;
        fractureFrame = Engine.FrameCounter;
        HideBody();
        if (Health != 0)
            Health = 0;
        EmitDestruction(Origin, Direction, device: false, anchored: anchored);
        // $01:AD88 calls $08:DFF5 with row two. Roll even when the
        // field bank is full, before the small objects draw velocities.
        byte roll = (byte)Engine.RNG.NextValue();
        if (roll >= 190) Item.DropX2Health(Engine, PixelOrigin, large: roll >= 232);
        return false;
    }

    private void HideBody()
    {
        Visible = false;
        Invincible = true;
        CollisionData = CollisionData.NONE;
        CheckTouchingEntities = false;
        KillOnOffscreen = false;
    }

    internal static void EmitDestruction(Vector origin, Direction direction, bool device, bool anchored = false)
    {
        if (Engine.Entities.Count >= Consts.MAX_ENTITIES)
        {
            Engine.PlayCommonSound(XSharp.Engine.Players.CommonAudioAction.EnemyExplosion, OriginalGame.X2,
                "Enemy explosion", typeof(X2EnemyExplosion).FullName);
            return;
        }
        var dispatcher = X2EnemyFactories.EnsureDispatcher(Engine);
        dispatcher.SpawnExplosion(origin);
        dispatcher.QueueSlidameFragments(origin, direction, device, anchored);
    }

    private EntityReference<SlidameSideDevice> SpawnSide(bool isRight)
    {
        var side = Engine.Entities.Create<SlidameSideDevice>();
        side.Target.Body = Engine.Entities.GetReferenceTo(this);
        side.Target.Right = isRight;
        side.Target.Origin = Origin + (isRight ? 14 : -16, 5);
        side.Target.Spawn();
        return side;
    }

    private void AdvanceEncounter()
    {
        if (left?.Target is not { Alive: true, MarkedToRemove: false } a ||
            right?.Target is not { Alive: true, MarkedToRemove: false } b)
            return;

        if (advancedFieldsFrame != Engine.FrameCounter)
            AdvanceMovingFields(ContactPlayer(), a, b);
        advancedFieldsFrame = null;

        SidesReady |= a.Waiting && b.Waiting;
        if (a.Finished && b.Finished)
        {
            SelectDrift();
            departureProgress = Engine.FrameCounter;
            phase = Phase.Departing;
        }
    }

    private void AdvanceMovingFields(Player? player, SlidameSideDevice a, SlidameSideDevice b)
    {
        // Large effect 03 updates before the body and its side devices.
        Direction contacts = Direction.NONE;
        bool leftSignaled = a.AdvanceFields(player, ref contacts);
        bool rightSignaled = b.AdvanceFields(player, ref contacts);
        if (leftSignaled && rightSignaled)
            PlayNativeSound(0x5D, "Slidame field closure");

        // $01:AFAC..AFC9 clears a one-sided stop even when it originated
        // from a failed trail reservation at $01:B252.
        if (a.StopSignaled != b.StopSignaled)
        {
            a.ClearFieldStop();
            b.ClearFieldStop();
        }

        ApplyCrush(player, contacts, a.FieldStopped, b.FieldStopped);
    }

    private static Player? ContactPlayer()
    {
        return Engine.Player is { Alive: true, Dying: false, NoClip: false, Teleporting: false, PlayerSpawning: false } player
                ? player : null;
    }

    private static void ApplyCrush(Player? player, Direction contacts, bool leftStopped, bool rightStopped)
    {
        // $01:ADB0..ADEF consumes the horizontal contacts once per update.
        if (player == null || !SlidameFieldContact.Crushes(contacts,
            player.OnLadderOnly || player.TopLadderClimbing || player.TopLadderDescending, leftStopped, rightStopped))
            return;

        // $08:DBE4 applies the damage directly, bypassing ordinary hit invulnerability.
        int damage = Engine.PlayerArmorParts.HasFlag(ArmorParts.Body) ? 48 : 50;
        player.Health = FixedSingle.Max(0, player.Health - damage);
    }

    private void AdvanceFracturedEncounter()
    {
        bool dismantling = AdvanceTeardownFields(Engine.FrameCounter == fractureFrame);
        if (UsesNativeExit)
            TryBeginTerrainReset();
        else if (!dismantling && OutsideEncounterWindow())
            Kill();
    }

    private bool AdvanceTeardownFields(bool firstUpdate)
    {
        var player = ContactPlayer();
        Direction contacts = Direction.NONE;
        var a = left?.Target;
        var b = right?.Target;
        if (a is { Alive: true } && b is { Alive: true })
        {
            if (firstUpdate)
            {
                if (advancedFieldsFrame == Engine.FrameCounter) return !a.Ruined || !b.Ruined;
                a.AdvanceFields(player, ref contacts);
                b.AdvanceFields(player, ref contacts);
            }
            else
            {
                a.AdvanceDamagedFields(player, ref contacts);
                b.AdvanceDamagedFields(player, ref contacts);
            }
            ApplyCrush(player, contacts, a.FieldStopped, b.FieldStopped);
            return !a.Ruined || !b.Ruined;
        }
        return false;
    }

    private bool OutsideEncounterWindow()
    {
        if (Engine.Camera is not { } camera || Engine.Player is not { } target)
            return false;
        int height = LeaveHeights[Variant];
        return unchecked((ushort) (anchorX.Floor() - camera.Left.Floor() + 128)) >= 512
            || unchecked((ushort) (anchorY.Floor() - target.PixelOrigin.Y.Floor() + height)) >= 224 + height * 2;
    }

    private void TryBeginTerrainReset()
    {
        if (!OutsideEncounterWindow())
            return;
        phase = Phase.Restoring;
        departureProgress = 0;
        HideBody();
        // $01:B029 tests the high bytes of the native right/up velocities.
        if (Velocity.X >= 0 && Velocity.X < 1 && Velocity.Y <= 0 && Velocity.Y > -1)
            SelectDrift();
    }

    private void SelectDrift()
    {
        var drift = Drift[(Engine.RNG.NextValue() & 0x3C) >> 2];
        Velocity = (FixedSingle.FromSubpixels(drift.X), FixedSingle.FromSubpixels(-drift.Up));
    }

    private void AdvanceTerrainReset()
    {
        if (phase == Phase.Restoring)
        {
            if (departureProgress == 0)
            {
                // $01:D696 runs the field update once before consuming the
                // reset flag, ahead of the body's first map command.
                AdvanceTeardownFields(firstUpdate: false);
                left?.Target?.RemoveFields();
                right?.Target?.RemoveFields();
            }
            if (!SlidameTerrain.RestoreNextGroup(Engine, Variant, (int) departureProgress))
            {
                phase = Phase.Leaving;
                return;
            }
            departureProgress++;
        }
        else if (!InNativeRemovalWindow())
        {
            Kill();
            return;
        }
        Origin += Velocity;
    }

    private bool InNativeRemovalWindow()
    {
        if (Engine.Camera is not { } camera)
            return true;
        return unchecked((ushort) (PixelOrigin.X.Floor() - camera.Left.Floor() + 64)) < 384
            && unchecked((ushort) (PixelOrigin.Y.Floor() - camera.Top.Floor() + 64)) < 352;
    }

    private bool InDepartureWindow()
    {
        if (Engine.Camera == null)
            return true;
        Vector relative = Origin - (Engine.Camera.Left.Floor(), Engine.Camera.Top.Floor());
        return relative.X >= -64 && relative.X < 320 && relative.Y >= -64 && relative.Y < 288;
    }

    // Phase 06 does not call the motion helper. The 8.8 rise velocity is still
    // stored and later consulted by the stage departure path.
    protected override Vector IntegratePhysicsVelocity(bool landed, bool blockedUp)
    {
        return phase is Phase.AtAnchor or Phase.Fractured || MarkedToRemove || phase == Phase.Departing && Engine.FrameCounter == departureProgress
                ? Vector.NULL_VECTOR : base.IntegratePhysicsVelocity(landed, blockedUp);
    }
}
