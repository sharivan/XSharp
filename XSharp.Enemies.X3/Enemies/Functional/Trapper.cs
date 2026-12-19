using XSharp.Enemies.Common;
using XSharp.Enemies.Common.Native;
using XSharp.Engine.Graphics;
using XSharp.Serialization;

namespace XSharp.Enemies.X3;

/// <summary>Directional alarm sensor. The alarm's stage-wide effect is owned by stage logic.</summary>
public sealed class Trapper : ContentEnemy, IX3LegacyPlacement
{
    void ISerializableListener.OnDeserialized(Serializer serializer) =>
        IX3LegacyPlacement.Restore(this, GetConfigurationValue<object?>, SetConfigurationValue<object>);

    public static EnemyDefinition Data
    {
        get;
    } = new(typeof(Trapper),
        new(EnemyMotion.Stationary, EnemyAttack.None, EnemyDefense.Armored,
            Health: 5, Damage: 1, Speed: 0, Range: 128, Period: 128, Active: 48, JumpSpeed: 4, ShotSpeed: 3))
    {
        // $05:BDE1 selects the vertical flip. The remaining bits index $06:C6A9.
        PlacementParameters = (source, origin) => new
        {
            Origin = origin,
            UpsideDown = (source & 0x80) != 0,
            DetectionRange = (source & 0x7F) switch { 0 => 128, 1 => 96, 2 => 64, _ => 0 }
        }
    };
    public override EnemyDefinition Definition => Data;
    public override bool UsesGenericController => false;
    public override int ControllerAge => controllerAge;

    /// <summary>Latched from detection until the next scan begins.</summary>
    public bool AlarmTriggered
    {
        get; private set;
    }
    public int ScanAngle => Scan[scanPhase].Angle;

    // $05:BEA1..BFA3. Each outer turn waits 60 updates and reloads 11
    // before moving inward. The first center crossing waits 9 twice.
    private static readonly (int Angle, int Updates)[] Scan =
    [
        (16, 30 + 11), (17, 18), (18, 18 + 60 + 11), (17, 12), (16, 9 + 9),
        (15, 18), (14, 18 + 60 + 11), (15, 12), (16, 9 + 60)
    ];

    public int DetectionRange
    {
        get => GetConfigurationValue(nameof(DetectionRange), 128);
        set => SetConfigurationValue(nameof(DetectionRange), value);
    }

    // $06:C6A6 pairs each supported range with its alarm duration.
    // Unknown placements still sweep but cannot trigger an alarm.
    public int AlarmDuration => DetectionRange switch { 128 => 8, 96 => 6, 64 => 4, _ => 0 };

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
        controllerAge = 0;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        BeginScan();
    }

    private void BeginScan()
    {
        scanPhase = 0;
        remaining = Scan[0].Updates;
        closed = AlarmTriggered = false;
        CurrentAnimationName = "Move";
    }

    private void CloseSensor(int updates)
    {
        closed = true;
        scanPhase = 0;
        remaining = updates;
        CurrentAnimationName = "Idle";
    }

    protected override void UpdateController()
    {
        controllerAge++;
        if (closed)
        {
            if (--remaining == 0)
                BeginScan();
            return;
        }

        if (AlarmTriggered)
        {
            // $05:BF52..BF7C ends the alarm at the placement-specific count.
            if (--remaining == 0)
                CloseSensor(150);
            return;
        }

        int duration = AlarmDuration;
        if (duration != 0 && DetectPlayer(DetectionRange))
        {
            // $05:BE74..BE83 sends the cue even when its stage effect allocation fails.
            AlarmTriggered = true;
            remaining = duration;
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
            // $05:BF3B..BF51 closes for 96 updates after a missed sweep.
            CloseSensor(96);
        }
    }

    private bool DetectPlayer(int range)
    {
        if (Engine.Player is not { Alive: true, Dying: false } player)
            return false;

        int x = Origin.X.Floor(), y = Origin.Y.Floor();
        int playerX = player.Origin.X.Floor(), playerY = player.Origin.Y.Floor();
        int dx = playerX - x, dy = playerY - y;
        if (dx < -range || dx >= range || dy < -range || dy >= range || (UpsideDown ? dy > 0 : dy <= 0))
            return false;

        int angle = NativeAim32.Select(unchecked((ushort) x), unchecked((ushort) y),
            unchecked((ushort) playerX), unchecked((ushort) playerY), static index => OctantCodes[index]);
        int expected = UpsideDown ? (16 - ScanAngle) & 31 : ScanAngle;
        return angle == expected;
    }
}
