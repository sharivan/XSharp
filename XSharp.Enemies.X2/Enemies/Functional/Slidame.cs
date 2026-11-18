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

    private enum Phase { Waiting, Rising, AtAnchor }

    private Phase phase;
    private int controllerAge;
    private FixedSingle anchorY;

    public static EnemyDefinition Data { get; } = new(typeof(Slidame),
        new(EnemyMotion.Fly, EnemyAttack.None, EnemyDefense.Normal, Health: 1, Damage: 2,
            Speed: 2.625, Range: 96, Period: 1, Active: 1, JumpSpeed: 0, ShotSpeed: 1, Solid: true));
    public override EnemyDefinition Definition => Data;
    public override int ControllerAge => controllerAge;

    [Precache] internal static void Precache() => EnemyDefinition.Precache(Data);

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        Origin = PixelOrigin;
        Velocity = Vector.NULL_VECTOR;
        phase = Phase.Waiting;
        controllerAge = 0;
        int variant = Subtype < RiseDistance.Length ? Subtype : 0;
        anchorY = (Origin.Y.Floor() - RiseDistance[variant]) & ~1;
    }

    protected override void UpdateController()
    {
        controllerAge++;
        if (phase == Phase.Rising)
        {
            Velocity = (0, -RiseSpeed);
            return;
        }

        if (phase != Phase.Waiting || Engine.Player is not { Alive: true, Dying: false } player)
            return;

        // $01:AEFA checks strict integer-coordinate bounds and arms the next update.
        Vector delta = player.PixelOrigin - PixelOrigin;
        if (delta.X.Abs >= 96 || delta.Y.Abs >= 64) return;
        phase = Phase.Rising;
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
    }

    // Phase 06 does not call the motion helper. The 8.8 rise velocity is still
    // stored and later consulted by the stage departure path.
    protected override Vector IntegratePhysicsVelocity(bool landed, bool blockedUp)
        => phase == Phase.AtAnchor ? Vector.NULL_VECTOR : base.IntegratePhysicsVelocity(landed, blockedUp);
}
