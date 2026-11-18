using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Enemies.Common;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>Slidame waits for X, then rises to the placement's encounter height.</summary>
public sealed class Slidame : ContentEnemy
{
    // Native anchors share X with their event positions. Store the displacement so
    // the same variants work at arbitrary positions in authored levels.
    private static readonly int[] RiseDistance = [278, 406, 462, 462, 558];
    private static readonly FixedSingle RiseSpeed = FixedSingle.FromSubpixels(0x02A0);

    private enum Phase { Waiting, Rising, AtAnchor, Departing, Fractured }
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
    private FixedSingle anchorY;
    private FixedSingle anchorX;
    private long departureFrame;
    private long fractureFrame;
    private bool restoreOffscreenCull;
    private EntityReference<SlidameSideDevice>? left;
    private EntityReference<SlidameSideDevice>? right;
    internal bool SidesReady { get; private set; }
    internal int Variant => Subtype < RiseDistance.Length ? Subtype : 0;
    internal bool EncounterActive => phase == Phase.AtAnchor && !MarkedToRemove;
    internal bool Fractured => phase == Phase.Fractured && !MarkedToRemove;
    internal long FractureAge => Engine.FrameCounter - fractureFrame + 1;

    public static EnemyDefinition Data { get; } = new(typeof(Slidame),
        new(EnemyMotion.Fly, EnemyAttack.None, EnemyDefense.Normal, Health: 1, Damage: 2,
            Speed: 2.625, Range: 96, Period: 1, Active: 1, JumpSpeed: 0, ShotSpeed: 1, Solid: true),
        nativeAnimation: true);
    public override EnemyDefinition Definition => Data;
    public override int ControllerAge => controllerAge;

    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
        Engine.PrecacheEntityAssets<SlidameSideDevice>();
        Engine.PrecacheEntityAssets<SlidameTrail>();
        Engine.PrecacheEntityAssets<X2EnemyExplosion>();
        Engine.PrecacheEntityAssets<X2EnemyDebris>();
        Engine.PrecacheNativeSoundContext(OriginalGame.X2, "Song-19");
        Engine.PrecacheNativeSoundContext(OriginalGame.X2, "Song-29");
    }

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        Origin = PixelOrigin;
        Velocity = Vector.NULL_VECTOR;
        phase = Phase.Waiting;
        controllerAge = 0;
        anchorY = (Origin.Y.Floor() - RiseDistance[Variant]) & ~1;
        anchorX = Origin.X;
        left = right = null;
        SidesReady = false;
        restoreOffscreenCull = false;
    }

    protected override void UpdateController()
    {
        controllerAge++;
        if (phase == Phase.Rising)
        {
            Velocity = (0, -RiseSpeed);
            return;
        }

        if (phase == Phase.AtAnchor)
        {
            AdvanceEncounter();
            return;
        }
        if (phase == Phase.Fractured)
        {
            AdvanceFracturedEncounter();
            return;
        }
        if (phase == Phase.Departing)
        {
            if (!InDepartureWindow()) Kill();
            return;
        }
        if (Engine.Player is not { Alive: true, Dying: false } player)
            return;

        // $01:AEFA checks strict integer-coordinate bounds and arms the next update.
        Vector delta = player.PixelOrigin - PixelOrigin;
        if (delta.X.Abs >= 96 || delta.Y.Abs >= 64) return;
        phase = Phase.Rising;
        // The encounter can rise above the ordinary sprite culling area.
        restoreOffscreenCull = KillOnOffscreen;
        KillOnOffscreen = false;
        CurrentAnimationName = "Move";
    }

    protected override void DoPhysics()
    {
        bool rose = phase == Phase.Rising && Velocity.Y == -RiseSpeed;
        base.DoPhysics();
        if (!rose || System.Math.Abs(Origin.Y.Floor() - anchorY.Floor()) >= 4) return;

        // $01:AF6B clears both fractional bytes after the post-motion tolerance check.
        Origin = (Origin.X.Floor(), anchorY);
        phase = Phase.AtAnchor;
        CurrentAnimationName = "Idle";
        if (Engine.Entities.Count > Consts.MAX_ENTITIES - 2) { Kill(); return; }
        left = SpawnSide(false);
        right = SpawnSide(true);
    }

    protected override void OnDeath()
    {
        if (restoreOffscreenCull) KillOnOffscreen = true;
        base.OnDeath();
    }

    protected override bool OnBreak()
    {
        if (phase == Phase.Fractured) return false;
        bool anchored = phase == Phase.AtAnchor;
        phase = Phase.Fractured;
        fractureFrame = Engine.FrameCounter;
        Visible = false;
        Invincible = true;
        CollisionData = CollisionData.NONE;
        CheckTouchingEntities = false;
        KillOnOffscreen = false;
        if (Health != 0) Health = 0;
        EmitDestruction(Origin, Direction, device: false, anchored: anchored);
        return false;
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

        // Large effect 03 updates before the body and its side devices.
        var player = ContactPlayer();
        Direction contacts = Direction.NONE;
        bool leftSignaled = a.AdvanceFields(player, ref contacts);
        bool rightSignaled = b.AdvanceFields(player, ref contacts);
        if (leftSignaled && rightSignaled)
            PlayNativeSound(0x5D, "Slidame field closure");

        if (a.FieldStopped != b.FieldStopped)
        {
            a.ClearFieldStop();
            b.ClearFieldStop();
        }

        ApplyCrush(player, contacts, a.FieldStopped, b.FieldStopped);

        SidesReady |= a.Waiting && b.Waiting;
        if (a.Finished && b.Finished)
        {
            var drift = Drift[(Engine.RNG.NextValue() & 0x3C) >> 2];
            Velocity = (FixedSingle.FromSubpixels(drift.X), FixedSingle.FromSubpixels(-drift.Up));
            departureFrame = Engine.FrameCounter;
            phase = Phase.Departing;
        }
    }

    private static Player? ContactPlayer()
        => Engine.Player is { Alive: true, Dying: false, NoClip: false, Teleporting: false, PlayerSpawning: false } player
            ? player : null;

    private static void ApplyCrush(Player? player, Direction contacts, bool leftStopped, bool rightStopped)
    {
        // $01:ADB0..ADEF consumes the horizontal contacts once per update.
        if (player == null || !SlidameFieldContact.Crushes(contacts,
            player.OnLadderOnly || player.TopLadderClimbing || player.TopLadderDescending, leftStopped, rightStopped)) return;

        // $08:DBE4 applies the damage directly, bypassing ordinary hit invulnerability.
        int damage = Engine.PlayerArmorParts.HasFlag(ArmorParts.Body) ? 48 : 50;
        player.Health = FixedSingle.Max(0, player.Health - damage);
    }

    private void AdvanceFracturedEncounter()
    {
        var player = ContactPlayer();
        Direction contacts = Direction.NONE;
        var a = left?.Target;
        var b = right?.Target;
        if (a is { Alive: true } && b is { Alive: true })
        {
            if (FractureAge == 1)
            {
                a.AdvanceFields(player, ref contacts);
                b.AdvanceFields(player, ref contacts);
            }
            else
            {
                a.AdvanceDamagedFields(player, ref contacts);
                b.AdvanceDamagedFields(player, ref contacts);
            }
            ApplyCrush(player, contacts, a.FieldStopped, b.FieldStopped);
            if (!a.Ruined || !b.Ruined) return;
        }
        if (Engine.Camera is not {} camera || Engine.Player is not {} target) return;
        int height = LeaveHeights[Variant];
        if (unchecked((ushort)(anchorX.Floor() - camera.Left.Floor() + 128)) >= 512
            || unchecked((ushort)(anchorY.Floor() - target.PixelOrigin.Y.Floor() + height)) >= 224 + height * 2)
            Kill();
    }

    private bool InDepartureWindow()
    {
        if (Engine.Camera == null) return true;
        Vector relative = Origin - (Engine.Camera.Left.Floor(), Engine.Camera.Top.Floor());
        return relative.X >= -64 && relative.X < 320 && relative.Y >= -64 && relative.Y < 288;
    }

    // Phase 06 does not call the motion helper. The 8.8 rise velocity is still
    // stored and later consulted by the stage departure path.
    protected override Vector IntegratePhysicsVelocity(bool landed, bool blockedUp)
        => phase is Phase.AtAnchor or Phase.Fractured || MarkedToRemove || phase == Phase.Departing && Engine.FrameCounter == departureFrame
            ? Vector.NULL_VECTOR : base.IntegratePhysicsVelocity(landed, blockedUp);
}
