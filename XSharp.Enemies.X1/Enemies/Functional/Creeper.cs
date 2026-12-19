using XSharp.Enemies.Common;
using XSharp.Enemies.Common.Native;
using XSharp.Enemies.X1.Native;
using XSharp.Engine;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;

namespace XSharp.Enemies.X1;

public enum CreeperLaunchSpeed { Fast, Medium, Slow, Unsupported }

/// <summary>The caterpillar expelled by Mad Pecker (original object 1F).
/// The object procedures are generated from X1 USA $82:A9D1..AACF.
/// Collision, activation, damage and drops remain XSharp services; this is not full SNES parity.</summary>
public sealed class Creeper : ContentEnemy, INativeObjectHost, IX1LegacyPlacement
{
    public static EnemyDefinition Data { get; } = new(typeof(Creeper), new(EnemyMotion.Patrol, Health: 1, Damage: 1, Speed: 0.5), nativeAnimation: true)
    {
        PlacementParameters = (source, origin) => new { Origin = origin, LaunchSpeed = DecodeLaunchSpeed(source) }
    };

    internal static CreeperLaunchSpeed DecodeLaunchSpeed(ushort source) => source switch
    {
        0 => CreeperLaunchSpeed.Fast,
        1 => CreeperLaunchSpeed.Medium,
        2 => CreeperLaunchSpeed.Slow,
        _ => CreeperLaunchSpeed.Unsupported
    };

    public CreeperLaunchSpeed LaunchSpeed
    {
        get => GetConfigurationValue(nameof(LaunchSpeed), CreeperLaunchSpeed.Fast);
        set => SetConfigurationValue(nameof(LaunchSpeed), value);
    }

    private void RestorePlacement() =>
        IX1LegacyPlacement.Restore(this, GetConfigurationValue<object?>, SetConfigurationValue<object>);

    void ISerializableListener.OnDeserialized(Serializer serializer) => RestorePlacement();

    public override EnemyDefinition Definition => Data;
    public override bool UsesGenericController => false;
    private NativeObjectCpu cpu = new();
    private int age;
    public bool HeldByParent
    {
        get; set;
    }
    public bool? NativeSpawnFacingRight
    {
        get; set;
    }
    public override int ControllerAge => age;
    public CreeperNativeState NativeState => new(cpu.Slot[1], (short) cpu.Read(0x1A, false), (short) cpu.Read(0x1C, false),
        cpu.Slot[0x11], cpu.Slot[0x13], (ushort) cpu.Read(0x14, false), (byte) (cpu.Slot[0x17] & 127));
    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SetAnimationNames("Idle", "Move", "Attack", "Original");
    }
    protected override void OnSpawn()
    {
        RestorePlacement();
        base.OnSpawn();
        age = 0;
        cpu = new();
        cpu.Slot[0] = 1;
        cpu.Slot[0x0A] = 0x1F;
        // Only the generated CPU adapter needs the table index at slot 0B.
        cpu.Slot[0x0B] = LaunchSpeed switch
        {
            CreeperLaunchSpeed.Fast => 0,
            CreeperLaunchSpeed.Medium => 1,
            CreeperLaunchSpeed.Slow => 2,
            _ => throw new ArgumentOutOfRangeException(nameof(LaunchSpeed))
        };
        cpu.Slot[0x11] = (NativeSpawnFacingRight ?? Direction == Direction.RIGHT) ? (byte) 0x40 : (byte) 0;
        SyncPosition();
        CreeperCode.Initialize(cpu, this);
        cpu.Slot[1] = HeldByParent ? (byte) 2 : (byte) 4;
        Health = cpu.Slot[0x27];
        ContactDamage = cpu.Slot[0x26];
        SyncPresentation();
    }

    protected override void UpdateController()
    {
        age++;
        SyncPosition();
        if (cpu.Slot[1] == 2)
            return; // The native parent, not a timer on the child, decides when to release it.
        if (cpu.Slot[1] == 4)
            CreeperCode.Airborne(cpu, this);
        else if (cpu.Slot[1] == 6)
            CreeperCode.Grounded(cpu, this);
        else
            throw new InvalidOperationException("Unreviewed Creeper state.");
        SyncPresentation();
    }

    public void ReleaseFromParent(Vector origin)
    {
        HeldByParent = false;
        Origin = origin;
        // A release during the same frame as allocation also precedes NotifySpawn.
        // OnSpawn reads HeldByParent again and initializes the released mode correctly.
        if (Alive && !Spawning)
        {
            cpu.Slot[1] = 4;
            SyncPosition();
        }
    }

    // Movement runs at the native call site, before its contact-dependent branches.
    // Suppress Sprite's later integration so the same frame never moves twice.
    protected override void DoPhysics()
    {
    }
    protected override bool ClearHorizontalVelocityOnBlockedMotion => false;
    protected override Vector IntegratePhysicsVelocity(bool landed, bool blockedUp)
    {
        return Velocity;
    }

    public override FixedSingle GetGravity()
    {
        return 0;
    }

    private void SyncPosition()
    {
        cpu.Write(5, Origin.X.Floor(), false);
        cpu.Write(8, Origin.Y.Floor(), false);
    }
    private void SyncPresentation()
    {
        Velocity = (FixedSingle.FromSubpixels((short) cpu.Read(0x1A, false)), FixedSingle.FromSubpixels(-(short) cpu.Read(0x1C, false)));
        Direction = (cpu.Slot[0x11] & 0x40) == 0 ? Direction.LEFT : Direction.RIGHT;
        SetCurrentAnimationByName("Original", cpu.Slot[0x17] & 127);
        Animating = false;
    }

    int INativeObjectHost.ReadData(int address, bool byteWidth)
    {
        int playerX = Engine.Player?.Origin.X.Floor() ?? Origin.X.Floor();
        return address switch
        {
            0x860BAD when byteWidth => playerX & 255,
            0x860BAE when byteWidth => (playerX >> 8) & 255,
            _ => throw new InvalidOperationException($"Unmapped Creeper read ${address:X6}.")
        };
    }

    void INativeObjectHost.Call(int address, NativeObjectCpu state)
    {
        if (!ReferenceEquals(state, cpu))
            throw new InvalidOperationException("Wrong native object context.");
        switch (address)
        {
            case 0x82827D: // Shared initialization: resources are owned by the optional content module.
                cpu.Slot[1] = 2;
                cpu.Slot[0x28] = 3;
                cpu.Slot[0x16] = 0x2C;
                cpu.Write(0x1A, 0, false);
                cpu.Write(0x1C, 0, false);
                cpu.Write(0x1E, 0, false);
                break;
            case 0x848F07:
                SetNativeAnimation(cpu.Accumulator);
                break;
            case 0x848EEA:
                AdvanceNativeAnimation();
                break;
            case 0x8281E8:
                cpu.Write(0x1C, cpu.Read(0x1C, false) - cpu.Slot[0x1E], false);
                MoveNative(true);
                break;
            case 0x82823E:
                MoveNative(false);
                break;
            case 0x8491BE:
                cpu.Slot[0x2B] = (byte) ((BlockedLeft ? 1 : 0) | (BlockedRight ? 2 : 0) | (Landed ? 4 : 0));
                break;
            case 0x82806E:
                // Same integer camera window as the native helper, using the host's camera.
                cpu.Carry = KillOnOffscreen && ((ushort) (Origin.X.Floor() - Engine.Camera.Left.Floor() + 64) >= 384 ||
                    (ushort) (Origin.Y.Floor() - Engine.Camera.Top.Floor() + 64) >= 352);
                break;
            case 0x828398:
                cpu.Slot[0] = 0;
                Kill();
                break;
            default:
                throw new InvalidOperationException($"Unmapped Creeper service ${address:X6}.");
        }
    }
    private void MoveNative(bool vertical)
    {
        Velocity = (FixedSingle.FromSubpixels((short) cpu.Read(0x1A, false)),
            vertical ? FixedSingle.FromSubpixels(-(short) cpu.Read(0x1C, false)) : 0);
        base.DoPhysics();
        SyncPosition();
    }
    private int Rom(int address, bool byteWidth = true)
    {
        return CreeperCode.ReadData(this, address, byteWidth);
    }

    private void SetNativeAnimation(int selector)
    {
        int pointer = 0xB90F + Rom(0xAFB90F + (selector & 255) * 2, false);
        ReadAnimationFrame(pointer);
    }
    private void AdvanceNativeAnimation()
    {
        cpu.Slot[0x13]--;
        if (cpu.Slot[0x13] != 0)
            return;
        int pointer = cpu.Read(0x14, false) + 3;
        if ((cpu.Slot[0x0F] & 128) != 0)
            pointer = (ushort) (pointer + (short) Rom(0xAF0000 | pointer, false));
        ReadAnimationFrame(pointer);
    }
    private void ReadAnimationFrame(int pointer)
    {
        cpu.Write(0x14, pointer, false);
        cpu.Slot[0x13] = (byte) Rom(0xAF0000 | pointer);
        cpu.Slot[0x0F] = (byte) Rom(0xAF0000 | (pointer + 1));
        cpu.Slot[0x17] = (byte) (Rom(0xAF0000 | (pointer + 2)) | 128);
    }
}

public readonly record struct CreeperNativeState(byte Mode, short VelocityX, short VelocityY, byte Flags,
    byte AnimationRemaining, ushort AnimationScript, byte Frame);
