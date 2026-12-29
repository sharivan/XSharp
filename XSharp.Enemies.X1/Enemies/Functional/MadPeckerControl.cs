using XSharp.Enemies.Common.Native;

namespace XSharp.Enemies.X1;

internal readonly record struct MadPeckerStep(bool CreateChild = false, CreeperLaunchSpeed LaunchSpeed = CreeperLaunchSpeed.Fast,
    bool ReleaseChild = false, bool CheckCamera = false);

/// <summary>Direct C# adaptation of X1 USA $82:A84F..A934 and proximity helper $82:A951..A988.
/// Child allocation, population and RNG are explicit host inputs. No generic attack clock is used.</summary>
[XSharp.Serialization.Serializable]
internal sealed class MadPeckerControl
{
    private const byte CooldownTicks = 60;

    internal byte Mode
    {
        get; private set;
    }
    internal byte Substate
    {
        get; private set;
    }
    internal byte Timer
    {
        get; private set;
    }
    internal NativeSpriteAnimation Animation { get; private set; } = new();

    internal void Reset()
    {
        Mode = 2;
        Substate = Timer = 0;
        Animation = new();
        Animation.Set(MadPeckerData.AnimationTable, 0, MadPeckerData.Read);
    }

    // $82:A7F4 schedules destruction after the current state and weapon pass.
    internal void BeginDestruction() => Mode = 8;

    internal MadPeckerStep Step(bool playerNearInFront, int childCount, bool canAllocate, Func<ushort> nextRandom)
    {
        Animation.Advance(0xAF0000, MadPeckerData.Read);
        bool mayAttack = playerNearInFront && childCount < 6; // $A983 CPY #0C counts two bytes per child.
        switch (Mode)
        {
            case 2:
                if (mayAttack)
                    BeginAttack();
                return new(CheckCamera: true);
            case 4:
                bool create = false;
                var launchSpeed = CreeperLaunchSpeed.Fast;
                if (Substate == 0)
                {
                    Timer--;
                    if (Timer != 0)
                        return default;
                    Substate = 1;
                    if (!canAllocate)
                    {
                        Mode = 6;
                        Substate = 0;
                        Timer = CooldownTicks;
                        return default; // $A893 returns before the animation release test.
                    }
                    // $A89C draws only after allocation succeeds; both choices use the low RNG nibble.
                    launchSpeed = Creeper.DecodeLaunchSpeed((byte) MadPeckerData.Read(0x86CB4A + (nextRandom() & 15), true));
                    create = true;
                }
                if (Animation.Flags == 0)
                    return new(CreateChild: create, LaunchSpeed: launchSpeed);
                Mode = 6;
                Timer = CooldownTicks;
                return new(CreateChild: create, LaunchSpeed: launchSpeed, ReleaseChild: true);
            case 6:
                if (!mayAttack)
                    Timer = CooldownTicks;
                Timer--;
                if (Timer == 0)
                {
                    // A rejected draw at $A918 branches to $A906 and decrements the reload at $A90A immediately.
                    if (MadPeckerData.Read(0x86CB4A + (nextRandom() & 15), true) != 0)
                        Timer = CooldownTicks - 1;
                    else
                        BeginAttack();
                }
                return new(CheckCamera: true);
            default:
                throw new InvalidOperationException("Unknown Mad Pecker native state.");
        }
    }

    private void BeginAttack()
    {
        Mode = 4;
        Substate = 0;
        Timer = 18;
        Animation.Set(MadPeckerData.AnimationTable, 1, MadPeckerData.Read);
    }
}
