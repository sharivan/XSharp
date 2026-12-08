// Generated from the supported X1 USA ROM; see extract_x1_raybit_source.py.
using System;
namespace XSharp.Gameplay.X1;
public static class X1RayBitData
{
    public const int AnimationTable=0xAFDA04;
    private static readonly byte[] Script=Convert.FromHexString("0C001A002500300041004900080100080101080002088003FDFF080002080001088000FDFF0E0104080005088005FDFF020006020007030008030009058009FDFF02000A02800BFAFF080200088000FAFF");
    public static int Read(int address,bool single)
    {
        int index=address-AnimationTable;
        if(index<0 || index+(single?0:1)>=Script.Length)throw new ArgumentOutOfRangeException(nameof(address));
        return Script[index]|(single?0:Script[index+1]<<8);
    }
}
