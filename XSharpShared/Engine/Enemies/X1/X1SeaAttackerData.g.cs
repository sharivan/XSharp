// Generated from supported X1 USA by extract_x1_sea_attacker_source.py.
using System;
namespace XSharp.Gameplay.X1;
public static class X1SeaAttackerData
{
    public const int AnimationTable = 0xAFB9A7;
    private static readonly byte[] Script = Convert.FromHexString("080010001E002900040000048001FAFF0A0002040000040003048004F4FF020005020006028007F7FF02000802000902000A02000B02000C02800DEEFF");
    private static readonly byte[] Geometry = Convert.FromHexString("F0FFD0FF90FFE0FFA8FF00020006000E0004000B02FC07130000000808");
    public static int Read(int address,bool single) => Byte(address) | (single ? 0 : Byte(address+1)<<8);
    private static byte Byte(int address)
    {
        if(address>=0xAFB9A7 && address<0xAFB9A7+Script.Length)return Script[address-0xAFB9A7];
        if(address>=0x86CB10 && address<0x86CB10+Geometry.Length)return Geometry[address-0x86CB10];
        throw new ArgumentOutOfRangeException(nameof(address));
    }
}
