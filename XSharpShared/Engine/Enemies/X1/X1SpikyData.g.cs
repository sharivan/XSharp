// Generated from the supported X1 USA ROM; see extract_x1_spiky_source.py.
using System;
namespace XSharp.Gameplay.X1;
public static class X1SpikyData
{
    public const int AnimationTable = 0xAFB37D;
    private static readonly byte[] Script = Convert.FromHexString("10001B0029004900660071008E00AE00030000030001038002F7FF040003030000040004108000F4FF03010003010503010603010703010903010803010603010713010A03800AFDFF03000005000C04000B04000D03000E03000F030000030010038011E5FF030012030013038014F7FF03000005001504001604001703001803001903000003001A03801BE5FF03000003000C03000B03000D03000E04000F040000050010050011058000E2FF");
    private static readonly byte[] Grades = Convert.FromHexString("01000302");
    public static byte ReverseGrade(byte grade) => Grades[grade];
    public static int Read(int address, bool single)
    {
        int index = address-AnimationTable;
        if(index<0 || index+(single?0:1)>=Script.Length)throw new ArgumentOutOfRangeException(nameof(address));
        return Script[index]|(single?0:Script[index+1]<<8);
    }
}
