using XSharp.Enemies.Common;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>X2 event 05. The stationary anchor owns five links and the object 07 claw.</summary>
public sealed class MechaArm : ContentEnemy
{
    private enum Phase { Waiting, Tracking, Carrying, Releasing }

    private const int LinkCount = 5;
    private const int Vertical = 32;
    private readonly int[] angles = new int[LinkCount];
    private readonly int[] timers = new int[LinkCount];
    private int clawAngle, clawTimer, selector, selectorAge, age;
    private int linkBend;
    private Vector clawOffset;
    private bool armed;
    private Phase phase;
    private EntityReference<Scrambler>? carried;

    public override int ControllerPriority => Engine.CurrentStage == 0 ? 120 : base.ControllerPriority;

    // The six signed commands in $07:8C17 only reach angles 14..50.
    // $06:E755 and $06:C069 differ in their radii and the left horizontal sample.
    private static readonly (int X, int Y)[] LinkOffsets =
    [
        (0, 14), (1, 13), (2, 13), (4, 13), (5, 12), (6, 12), (7, 11), (8, 10), (9, 9),
        (10, 8), (11, 7), (12, 6), (12, 5), (13, 4), (13, 2), (13, 1), (13, 0), (13, -1), (13, -2)
    ];
    private static readonly (int X, int Y)[] ClawOffsets =
    [
        (0, 8), (0, 7), (1, 7), (2, 7), (3, 7), (3, 7), (4, 6), (5, 6), (5, 5),
        (6, 5), (6, 4), (7, 3), (7, 3), (7, 2), (7, 1), (7, 0), (7, 0), (7, 0), (7, -1)
    ];

    public static EnemyDefinition Data { get; } = new(typeof(MechaArm),
        new(EnemyMotion.Extend, EnemyAttack.None, EnemyDefense.Armored, Health: 127, Damage: 0, Range: 48),
        nativeAnimation: true)
    {
        PlacementParameters = (source, origin) => new { Origin = origin, CarriesLeft = (source & 255) != 0 }
    };

    public override EnemyDefinition Definition => Data;
    public override bool UsesGenericController => false;
    public override bool ReflectCrystalHunter => true;
    public override byte? OriginalObjectPalette => Engine.CurrentStage == 9 ? (byte)4 : (byte)7;
    public override int ControllerAge => age;
    public bool CarriesLeft { get; set; }
    internal int HoldRemaining { get; private set; }
    private Vector ClawOrigin => PixelOrigin + clawOffset;
    private int DestinationX => PixelOrigin.X.Floor() + (CarriesLeft ? -80 : 80);

    [Precache]
    internal static void Precache()
    {
        // Keep the palette and all 21 assemblies together. The host may
        // mount an override or use the module's own indexed bank.
        Engine.PrecacheNativeSoundContext(OriginalGame.X2);
        Engine.PrecacheObjectBank("Objects/X2/MechaArm.bin", [Data.Key], 34, 21, 0, 0, 64, 1, 96,
            typeof(MechaArm).Assembly);
        if (Engine.GetSpriteSheetByName(Data.Key) == null)
            EnemyDefinition.Precache(Data);
        // $07:8D8D requests $73. Only the stage overlays supply this
        // entry, and the Intro and Counter Hunter I upload different banks.
        Engine.PrecacheNativeSoundContext(OriginalGame.X2, "Song-19");
        Engine.PrecacheNativeSoundContext(OriginalGame.X2, "Song-29");
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        MultiAnimation = true;
        SetAnimationNames(("Original", LinkCount + 1));
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        Velocity = Vector.NULL_VECTOR;
        Direction = Direction.LEFT;
        Animating = false;
        phase = Phase.Waiting;
        age = HoldRemaining = selector = selectorAge = 0;
        clawAngle = Vertical;
        linkBend = 0;
        clawTimer = 3;
        armed = false;
        for (int i = 0; i < LinkCount; i++)
        {
            angles[i] = Vertical;
            // $07:8B44 allocates on the anchor's first update. The small
            // dispatcher initializes the delay (4..8) on the next pass.
            timers[i] = 6 + i;
        }
        ApplyPose();
    }

    protected override void UpdateController()
    {
        age++;
        var player = Engine.Player;
        bool ownsPlayer = player?.CaptureOwner == this;
        if (ownsPlayer && (player is not { Alive: true, Dying: false } || player.Health <= 0))
        {
            ReleasePlayer();
            ownsPlayer = false;
        }
        if (carried?.Target is not { Alive: true, MarkedToRemove: false, OnConveyor: true }) ReleaseBody();
        if ((phase is Phase.Carrying or Phase.Releasing) && !ownsPlayer && carried is null)
            ResetGrip();

        // $07:8B08 returns even when the last hold tick reaches zero. Steering
        // resumes on the next update. The hand tests the previous tip position.
        bool paused = HoldRemaining > 0;
        if (paused)
            HoldRemaining--;
        int target = phase switch
        {
            Phase.Tracking when carried?.Target is { } candidate => candidate.PixelOrigin.X.Floor(),
            Phase.Tracking when player != null => player.PixelOrigin.X.Floor(),
            Phase.Carrying or Phase.Releasing => DestinationX,
            _ => PixelOrigin.X.Floor()
        };
        int bend = System.Math.Clamp((target - PixelOrigin.X.Floor()) * 8, -768, 768);
        // $01:E753 consumes the last anchor command in the small-object
        // pass. The claw then reads those positions before the next pass.
        if (!paused)
        {
            AdvanceLinks(linkBend);
            linkBend = bend;
        }

        switch (phase)
        {
            case Phase.Waiting:
                if (selectorAge == 8)
                    Select(0);
                if (armed && clawAngle == Vertical && AcquireTarget(player))
                {
                    phase = Phase.Tracking;
                    Select(1);
                }
                else if (--clawTimer == 0)
                {
                    clawTimer = 3;
                    if (clawAngle == Vertical)
                        armed = true;
                    else
                        TurnClaw(bend);
                }
                break;

            case Phase.Tracking:
                if (!ownsPlayer && !AcquireTarget(player))
                {
                    ReleasePlayer();
                    ResetGrip();
                    break;
                }
                if (ownsPlayer || TryGrip(player))
                {
                    phase = Phase.Carrying;
                    HoldRemaining = 50;
                    Select(2);
                    PlayNativeSound(0x73, "Mecha Arm grip", Engine.CurrentStage == 9 ? "Song-29" : "Song-19");
                }
                else
                    TurnClaw(bend);
                break;

            case Phase.Carrying:
                if (HoldRemaining == 0 && System.Math.Abs(ClawOrigin.X.Floor() - DestinationX) < 24)
                {
                    phase = Phase.Releasing;
                    if (carried?.Target is { } body) body.Gripped = false;
                }
                else
                {
                    PlaceTarget(player);
                    if (HoldRemaining == 0 && !paused)
                        TurnClaw(bend);
                }
                break;

            case Phase.Releasing:
                PlaceTarget(player);
                TurnClaw(bend);
                ReleasePlayer();
                ResetGrip();
                Select(1);
                break;
        }

        selectorAge = System.Math.Min(8, selectorAge + 1);
        ApplyPose();
        UpdatePartition();

        // $07:8F38 also runs after the new position is committed. Contact on
        // the acquisition update can latch the player before the grip cue.
        if (phase == Phase.Tracking && player?.CaptureOwner != this)
            TryGrip(player);
    }

    // $07:8E7D always probes X first, then the last matching $13 slot first.
    private bool AcquireTarget(Player? player)
    {
        if (carried?.Target is { Gripped: true, Alive: true, MarkedToRemove: false }) return true;
        if (InRange(player))
        {
            ReleaseBody();
            return true;
        }
        Scrambler? next = null;
        if (Engine.CurrentStage == 0)
        {
            foreach (var candidate in Engine.Entities.OfType<Scrambler>())
            {
                if (candidate is not { Alive: true, ReadyForClaw: true, MarkedToRemove: false }) continue;
                var delta = candidate.PixelOrigin - ClawOrigin;
                if (delta.X.Abs < 48 && delta.Y.Abs < 48 &&
                    (next == null || candidate.ControllerPriority >= next.ControllerPriority)) next = candidate;
            }
        }
        if (next != carried?.Target)
        {
            ReleaseBody();
            if (next != null)
            {
                carried = Engine.Entities.GetReferenceTo(next);
                next.Targeted = true;
            }
        }
        return next != null;
    }

    private void ReleaseBody()
    {
        if (carried?.Target is { } body) body.Gripped = body.Targeted = false;
        carried = null;
    }

    private bool InRange(Player? player)
    {
        if (player is not { Alive: true, Dying: false })
            return false;
        var delta = player.PixelOrigin - ClawOrigin;
        return delta.X.Abs < 48 && delta.Y.Abs < 48;
    }

    private bool TryGrip(Player? player)
    {
        if (carried?.Target is { } body)
        {
            if (body.Gripped) return true;
            var area = body.Hitbox.RoundOriginToFloor();
            var point = ClawOrigin;
            if (!armed || point.X + 2 < area.Left || point.X - 2 > area.Right ||
                point.Y + 1 < area.Top || point.Y - 9 > area.Bottom) return false;
            body.Gripped = true;
            return true;
        }
        if (!armed || player == null || player.Invincible || player.TakingDamage || !player.CanBeCapturedBy(this))
            return false;
        // $08:D865 accepts touching edges as well as penetration.
        var box = player.Hitbox.RoundOriginToFloor();
        var tip = ClawOrigin;
        if (tip.X + 2 < box.Left || tip.X - 2 > box.Right ||
            tip.Y + 1 < box.Top || tip.Y - 9 > box.Bottom || !player.TryCapture(this))
            return false;
        player.RequestX2CapturePose(this);
        return true;
    }

    private void PlaceTarget(Player? player)
    {
        if (carried?.Target is { } body)
        {
            body.Origin += ClawOrigin + (0, 8) - body.PixelOrigin;
            body.Velocity = Vector.NULL_VECTOR;
        }
        else player?.SetCapturedPose(this, ClawOrigin + (0, 8), false, false);
    }

    private void ReleasePlayer()
    {
        ReleaseBody();
        // $07:8DFE zeros both speed words before $08:DC3C requests falling.
        Engine.Player?.ReleaseCaptureIntoFall(this);
    }

    private void ResetGrip()
    {
        phase = Phase.Waiting;
        armed = false;
        HoldRemaining = 0;
        clawTimer = 3;
        Select(0);
    }

    private void AdvanceLinks(int bend)
    {
        // The first link reads command word 1, not 0. Each subsequent word
        // subtracts the same signed 8.8 bend again before taking its high byte.
        for (int i = 0; i < LinkCount; i++)
        {
            if (--timers[i] != 0)
                continue;
            timers[i] = 3;
            int goal = ((Vertical << 8) - bend * (i + 2)) >> 8;
            angles[i] += System.Math.Sign(goal - angles[i]);
        }
    }

    private void TurnClaw(int bend)
    {
        int goal = ((Vertical << 8) - bend * 6) >> 8;
        clawAngle += System.Math.Sign(goal - clawAngle);
    }

    private static Vector Offset(int angle, (int X, int Y)[] table)
    {
        var (x, y) = table[System.Math.Abs(angle - Vertical)];
        if (angle > Vertical)
            x = angle == 48 ? -x - 1 : -x;
        return (x, y);
    }

    private void Select(int value)
    {
        selector = value;
        selectorAge = 0;
    }

    private void ApplyPose()
    {
        Vector offset = Vector.NULL_VECTOR;
        for (int i = 0; i < LinkCount; i++)
        {
            offset += Offset(angles[i], LinkOffsets);
            var link = GetAnimation(i + 1);
            link.Offset = offset;
            link.Visible = true;
            link.CurrentFrame = 5 + (angles[i] >> 2);
        }
        clawOffset = offset + Offset(clawAngle, ClawOffsets) + (0, 12);
        CurrentAnimation.Offset = clawOffset;
        // $2F:A6E4 selectors 1/2 start on frame 1. The initial update
        // consumes one tick and the terminal marker holds the last pose.
        CurrentAnimation.CurrentFrame = selector switch
        {
            0 => 0,
            _ when selectorAge < 4 => 1,
            1 => selectorAge < 8 ? 3 : 2,
            _ => selectorAge < 8 ? 4 : 1
        };
    }

    protected override Box GetHitbox() => clawOffset + new Box(-2, -9, 4, 10);
    protected override Box GetCollisionBox() => GetHitbox();
    public override FixedSingle GetGravity() => 0;
    protected override void DoPhysics() { }

    protected override void OnDeath()
    {
        ReleasePlayer();
        base.OnDeath();
    }
}
