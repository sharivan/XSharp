using XSharp.Enemies.Common;
using XSharp.Enemies.Common.Native;
using XSharp.Engine.Graphics;

namespace XSharp.Enemies.X3;

/// <summary>Directional alarm sensor. The alarm's stage-wide effect is owned by stage logic.</summary>
public sealed class Trapper : ContentEnemy
{
    public static EnemyDefinition Data
    {
        get;
    } = new(typeof(Trapper),
        new(EnemyMotion.Stationary, EnemyAttack.None, EnemyDefense.Armored,
            Health: 5, Damage: 1, Speed: 0, Range: 128, Period: 128, Active: 48, JumpSpeed: 4, ShotSpeed: 3));
    public override EnemyDefinition Definition => Data;
    public override bool UsesGenericController => false;
    public override int ControllerAge => controllerAge;

    /// <summary>Latched for this activation after the sensor detects the player.</summary>
    public bool AlarmTriggered
    {
        get; private set;
    }
    public int ScanAngle => Scan[scanPhase].Angle;

    // $05:BEA1..BF3A: center delay, then a sweep and return on each side.
    private static readonly (int Angle, int Updates)[] Scan =
    [
        (16, 41), (17, 18), (18, 78), (17, 12), (16, 9),
        (15, 18), (14, 78), (15, 12), (16, 69)
    ];
    private static ReadOnlySpan<byte> OctantCodes =>
    [
        0, 1, 2, 3, 4, 0, 0, 0, 8, 7, 6, 5, 4, 0, 0, 0,
        16, 15, 14, 13, 12, 0, 0, 0, 8, 9, 10, 11, 12, 0, 0, 0,
        0, 31, 30, 29, 28, 0, 0, 0, 24, 25, 26, 27, 28, 0, 0, 0,
        16, 17, 18, 19, 20, 0, 0, 0, 24, 23, 22, 21, 20, 0, 0, 0
    ];
    private int controllerAge;
    private int scanPhase;
    private int remaining;
    private bool closed;

    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
    }

    protected override void OnSpawn()
    {
        SpawnFacedToPlayer = false;
        base.OnSpawn();
        // $05:BDE1 copies subtype bit 7 into the vertical flip.
        UpsideDown = (Subtype & 0x80) != 0;
        controllerAge = scanPhase = 0;
        remaining = Scan[0].Updates;
        closed = AlarmTriggered = false;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        CurrentAnimationName = "Move";
    }

    protected override void UpdateController()
    {
        controllerAge++;
        if (closed || AlarmTriggered)
            return;
        if (DetectPlayer())
        {
            // $05:BE74..BE83 sends the cue even when its stage effect allocation fails.
            AlarmTriggered = true;
            CurrentAnimationName = "Attack";
            PlayNativeSound(0x2E, "Trapper alarm");
            return;
        }

        if (--remaining != 0)
            return;
        if (scanPhase + 1 < Scan.Length)
        {
            scanPhase++;
            remaining = Scan[scanPhase].Updates;
        }
        else
        {
            closed = true;
            CurrentAnimationName = "Idle";
        }
    }

    private bool DetectPlayer()
    {
        if (Engine.Player is not { Alive: true, Dying: false } player)
            return false;

        // $06:C6A9 gives the three placement ranges. Bit 7 reverses the scan.
        int range = (Subtype & 0x7F) switch
        {
            0 => 128,
            1 => 96,
            2 => 64,
            _ => 0
        };
        int x = Origin.X.Floor(), y = Origin.Y.Floor();
        int playerX = player.Origin.X.Floor(), playerY = player.Origin.Y.Floor();
        int dx = playerX - x, dy = playerY - y;
        bool reversed = (Subtype & 0x80) != 0;
        if (dx < -range || dx >= range || dy < -range || dy >= range || (reversed ? dy > 0 : dy <= 0))
            return false;

        int angle = NativeAim32.Select(unchecked((ushort) x), unchecked((ushort) y),
            unchecked((ushort) playerX), unchecked((ushort) playerY), static index => OctantCodes[index]);
        int expected = reversed ? (16 - ScanAngle) & 31 : ScanAngle;
        return angle == expected;
    }
}
