using XSharp.Enemies.Common;
using XSharp.Enemies.Common.Native;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;

namespace XSharp.Enemies.X3;

/// <summary>Directional alarm sensor. The alarm's stage-wide effect is owned by stage logic.</summary>
public sealed class Trapper : OriginalAnimatedEnemy, IX3LegacyPlacement
{
    void ISerializableListener.OnDeserialized(Serializer serializer) =>
        IX3LegacyPlacement.Restore(this, GetConfigurationValue<object?>, SetConfigurationValue<object>);

    public static EnemyDefinition Data
    {
        get;
    } = new(typeof(Trapper),
        new(EnemyMotion.Stationary, EnemyAttack.None, EnemyDefense.Armored,
            Health: 5, Damage: 1, Speed: 0, Range: 128, Period: 128, Active: 48, JumpSpeed: 4, ShotSpeed: 3), nativeAnimation: true)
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

    /// <summary>Latched from detection until the next scan begins.</summary>
    public bool AlarmTriggered
    {
        get; private set;
    }
    public int ScanAngle { get; private set; }
    public int ActionCode { get; private set; }
    public int ScanTicks { get; private set; }
    public int AlarmSteps { get; private set; }
    public int AnimationTicks => OriginalAnimation.Remaining;
    public ushort AnimationAddress => OriginalAnimation.ScriptAddress;
    public bool Retiring { get; private set; }
    protected override bool AutomaticallyRetireOffscreen => false;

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

    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
        Engine.CallPrecacheAction<TrapperLight>();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
    }

    protected override void InitializeOriginalControl()
    {
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        Retiring = false;
        BeginScan();
        // $05:BE0C needs the linked scanner. A missed alarm flash or a
        // dropped beam segment during a scan does not destroy its owner.
        if (AlarmDuration != 0 && !TrapperLight.Emit(this, TrapperLight.Kind.Scanner))
            StartRetirement();
    }

    private void BeginScan()
    {
        ScanAngle = 16;
        ActionCode = AlarmSteps = 0;
        ScanTicks = 30;
        AlarmTriggered = false;
        SetOriginalAnimation(1);
    }

    private void StartRetirement()
    {
        Retiring = true;
        Visible = CheckTouchingEntities = false;
    }

    private void CloseSensor(int updates)
    {
        ActionCode = 0x12;
        ScanAngle = 16;
        ScanTicks = updates;
        SetOriginalAnimation(0);
    }

    protected override void ThinkOriginalControl()
    {
        if (Retiring)
        {
            RetireForProximity();
            return;
        }
        // The streamed reservation runs $05:BDD1 before the first scan.
        if (SpawnOnCameraColumn && ControllerAge == 1)
        {
            Visible = false;
            return;
        }
        if (SpawnOnCameraColumn && ControllerAge == 2) Visible = true;
        if (X3EnemyVisibility.BeginRetirement(this, Engine.Camera, 32))
        {
            StartRetirement();
            return;
        }
        if (ActionCode == 0x10)
        {
            // $05:BF52 emits one segment per update, including the last.
            TrapperLight.Emit(this, TrapperLight.Kind.Segment);
            if (++AlarmSteps >= AlarmDuration)
                CloseSensor(150);
            CheckBeamContact();
        }
        else if (ActionCode != 0x12 && AlarmDuration != 0 && DetectPlayer(DetectionRange))
        {
            // $05:BE74 bypasses the animation tick on this dispatch.
            TrapperLight.Emit(this, TrapperLight.Kind.Flash);
            PlayNativeSound(0x2E, "Trapper alarm");
            AlarmTriggered = true;
            AlarmSteps = 0;
            ActionCode = 0x10;
            return;
        }
        else if (--ScanTicks == 0)
            AdvanceScan();

        AdvanceOriginalAnimation();
    }

    // $05:BE84. Each direction change selects a separate beam script,
    // even when the angle is held at its previous value.
    private void AdvanceScan()
    {
        switch (ActionCode)
        {
            case 0:
                ActionCode = 2;
                ScanTicks = 11;
                break;
            case 2:
            case 8:
                ScanAngle += ActionCode == 2 ? 1 : -1;
                if (ScanAngle is > 13 and < 19)
                {
                    ScanTicks = 18;
                    break;
                }
                ScanAngle = ActionCode == 2 ? 18 : 14;
                ActionCode += 2;
                ScanTicks = 60;
                break;
            case 4:
            case 0x0A:
                ActionCode += 2;
                ScanTicks = 11;
                break;
            case 6:
            case 0x0C:
                ScanAngle += ActionCode == 6 ? -1 : 1;
                if (ScanAngle == (ActionCode == 6 ? 15 : 17))
                {
                    ScanAngle = 16;
                    ActionCode += 2;
                    ScanTicks = ActionCode == 8 ? 9 : 60;
                }
                else
                    ScanTicks = ScanAngle == 16 ? 9 : 12;
                break;
            case 0x0E:
                CloseSensor(96);
                break;
            case 0x12:
                BeginScan();
                break;
        }
    }

    // $06:C638 offsets the normal contact center one pixel up.
    protected override Box GetHitbox() => new((0, UpsideDown ? 1 : -1), (-11, -7), (11, 7));

    // $05:C0D2 uses a separate angular check after emitting each segment.
    // The final dispatch has already reset the sensor to center.
    private void CheckBeamContact()
    {
        if (!CheckTouchingEntities || Engine.Player is not { Alive: true, Dying: false, CheckTouchingEntities: true } player)
            return;

        int angle = AimAtPlayer(player);
        if ((UpsideDown ? angle ^ 0x0E : angle) != ScanAngle)
            return;

        // $06:C642 selects a square by max(steps - 2, 0). The beam
        // never enlarges the sensor's receiver for player weapons.
        int radius = 24 + 16 * System.Math.Max(AlarmSteps - 2, 0);
        var contact = new Box(Origin, (-radius, -radius), (radius, radius));
        if (player.IntersectsHitbox(contact))
            OnContactDamage(player);
    }

    private int AimAtPlayer(Player player) =>
        NativeAim32.Select(unchecked((ushort)Origin.X.Floor()), unchecked((ushort)Origin.Y.Floor()),
            unchecked((ushort)player.Origin.X.Floor()), unchecked((ushort)player.Origin.Y.Floor()),
            static index => OctantCodes[index]);

    private bool DetectPlayer(int range)
    {
        if (Engine.Player is not { Alive: true, Dying: false } player)
            return false;

        int x = Origin.X.Floor(), y = Origin.Y.Floor();
        int playerX = player.Origin.X.Floor(), playerY = player.Origin.Y.Floor();
        int dx = playerX - x, dy = playerY - y;
        if (dx < -range || dx >= range || dy < -range || dy >= range || (UpsideDown ? dy > 0 : dy <= 0))
            return false;

        int angle = AimAtPlayer(player);
        int expected = UpsideDown ? (16 - ScanAngle) & 31 : ScanAngle;
        return angle == expected;
    }
}
