// Generated from the supported X1 USA ROM by tools/parity/extract_x1_snow_shooter_source.py.
using System;
namespace XSharp.Gameplay.X1;
public static class X1SnowShooterData
{
    public const int AnimationTable = 0xAFDAE8;
    private static readonly byte[] Octants = Convert.FromHexString("00010203040000000807060504000000100F0E0D0C00000008090A0B0C000000001F1E1D1C00000018191A1B1C00000010111213140000001817161514000000");
    private static readonly byte[] Speeds = Convert.FromHexString("000000027C00F001E400C901330199016901690199013301C901E400F0017C0000020000F00184FFC9011CFF9901CDFE690197FE330167FEE40037FE7C0010FE000000FE84FF10FE1CFF37FECDFE67FE97FE97FE67FECDFE37FE1CFF10FE84FF00FE000010FE7C0037FEE40067FE330197FE6901CDFE99011CFFC90184FFF001");
    private static readonly byte[] Script = Convert.FromHexString("060029002E00080000090001080002080003050004060005070006050007060008050009068008FDFF088000FDFF08800AFDFF");
    public static byte Octant(int index) => Octants[index];
    public static short Horizontal(byte angle) => unchecked((short)(Read(0x86EE37+angle*4,false)<<1));
    public static short Upward(byte angle) => unchecked((short)(Read(0x86EE39+angle*4,false)<<1));
    public static int Read(int address, bool single)
    {
        byte Get(int a) => a >= AnimationTable && a < AnimationTable+Script.Length ? Script[a-AnimationTable]
            : a >= 0x86EE37 && a < 0x86EE37+Speeds.Length ? Speeds[a-0x86EE37]
            : throw new ArgumentOutOfRangeException(nameof(address));
        return Get(address) | (single ? 0 : Get(address+1)<<8);
    }
}
