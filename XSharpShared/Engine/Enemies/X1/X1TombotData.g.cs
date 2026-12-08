// Generated from the supported X1 USA ROM; see docs/enemies/native/tombot-source.json.
using System;
namespace XSharp.Gameplay.X1;
public static class X1TombotData
{
    public const int AnimationTable = 0xAFCE65;
    public const int DustAnimationTable = 0xAFAE30;
    private static readonly byte[] Octants = Convert.FromHexString("00010203040000000807060504000000100F0E0D0C00000008090A0B0C000000001F1E1D1C00000018191A1B1C00000010111213140000001817161514000000");
    private static readonly byte[] Speeds = Convert.FromHexString("000000027C00F001E400C901330199016901690199013301C901E400F0017C0000020000F00184FFC9011CFF9901CDFE690197FE330167FEE40037FE7C0010FE000000FE84FF10FE1CFF37FECDFE67FE97FE97FE67FECDFE37FE1CFF10FE84FF00FE000010FE7C0037FEE40067FE330197FE6901CDFE99011CFFC90184FFF001");
    private static readonly byte[] Script = Convert.FromHexString("10001500260058006600740079007E00108000FDFF010000010001010002010003018004F1FF01000501000601000701000801000901000A01000B01000C01000D01000E01000F010010010011010012010013018114FDFF010005010006010007018008F4FF01000D01000E01000F018010F4FF028015FDFF028016FDFF048017FDFF");
    private static readonly byte[] DustPointers = Convert.FromHexString("10002700");
    private static readonly byte[] DustScript = Convert.FromHexString("06000305000405000503000603000702001F02801FFDFF050000020001028002FDFF");
    public static byte Octant(int index) => Octants[index];
    public static short Horizontal(byte angle) => (short)((short)Read(0x86EE37+angle*4,false)>>1);
    public static short Upward(byte angle) => (short)((short)Read(0x86EE39+angle*4,false)>>1);
    public static int Read(int address,bool single)
    {
        byte Get(int a) => a>=AnimationTable && a<AnimationTable+Script.Length ? Script[a-AnimationTable]
            : a>=0x86EE37 && a<0x86EE37+Speeds.Length ? Speeds[a-0x86EE37]
            : a>=DustAnimationTable && a<DustAnimationTable+DustPointers.Length ? DustPointers[a-DustAnimationTable]
            : a>=0xAFAE40 && a<0xAFAE40+DustScript.Length ? DustScript[a-0xAFAE40]
            : throw new ArgumentOutOfRangeException(nameof(address));
        return Get(address)|(single?0:Get(address+1)<<8);
    }
}
