// Generated from pinned X1 USA by extract_x1_lift_cannon_source.py.
using System;
namespace XSharp.Gameplay.X1;
public static class X1LiftCannonData
{
    public const int AnimationTable=0xAFDCE0;
    public const int SmokeTable=0xAFAE30;
    private static readonly byte[] Data0=Convert.FromHexString("1E002C005800630068006D00720077007C008A00B600C100C600CB00D600080102080003080200088001F4FF200300010104040304200300080001080002080003080000080001200302010205040305200302208002FDFF080002050005058005FDFF088000FDFF088002FDFF088006FDFF088007FDFF088008FDFF08010B08000C08020908800AF4FF20030901010D04030D20030908000A08000B08000C08000908000A20030B01020E04030E20030B20800BFDFF08000B05000E05800EFDFF088009FDFF08800BFDFF080300050004058004FDFF080200080001080102088003F4FF");
    private static readonly byte[] Data1=Convert.FromHexString("1000");
    private static readonly byte[] Data2=Convert.FromHexString("06000305000405000503000603000702001F02801FFDFF");
    private static readonly byte[] Data3=Convert.FromHexString("00000E0B0000000E0B0000000505000000110600000011060000180F690000180F69");
    private static readonly byte[] Data4=Convert.FromHexString("020406052008040208080101060604040800060101030A0804050A7F1001");
    public static int Read(int address,bool single)=>Byte(address)|(single?0:Byte(address+1)<<8);
    private static byte Byte(int a)
    {
        if(a>=0xAFDCE0 && a<0xAFDCE0+Data0.Length)return Data0[a-0xAFDCE0];
        if(a>=0xAFAE30 && a<0xAFAE30+Data1.Length)return Data1[a-0xAFAE30];
        if(a>=0xAFAE40 && a<0xAFAE40+Data2.Length)return Data2[a-0xAFAE40];
        if(a>=0x86D4BA && a<0x86D4BA+Data3.Length)return Data3[a-0x86D4BA];
        if(a>=0x86EF7D && a<0x86EF7D+Data4.Length)return Data4[a-0x86EF7D];
        throw new ArgumentOutOfRangeException(nameof(a));
    }
}
