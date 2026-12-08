"""Extract reviewed Jamminger body, aim/motion helpers and animation tables."""
import argparse,hashlib,json
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2]
SHA1="449A00631208FBCC8D58209E66D0D488674B7FB1"
SPANS=[(0x83DD67,0x83DF7F,"Body36 states,32-update quadrant deceleration,30 wait,12/60 contact reaction and160 horizontal escape."),
 (0x848EEA,0x848F07,"Common animation advance invoked after every state and an additional time by leaving."),
 (0x84A07C,0x84A108,"Integer32-sector player aim wrapper and selector; data bank86."),
 (0x828174,0x82823E,"Quadrant acceleration and signed8.8 movement helpers; vertical velocity is stored upward."),
 (0x82825D,0x82827D,"Vertical-only motion preserves stored horizontal velocity."),
 (0x86EFD7,0x86EFF5,"Standard receiver3, thirty incoming weapon columns."),
 (0x86D0C2,0x86D0C7,"Combat descriptor(1,4,11,9),receiver row3."),
 (0x86BB5A,0x86BB9A,"Aim octant lookup."),(0x86EE37,0x86EEB7,"32 signed8.8 direction vectors."),
 (0xAFCA9C,0xAFCAC2,"Two original animation selectors and ten image indices.")]
TEMPLATE="""// Generated from the supported X1 USA ROM; see extract_x1_jamminger_source.py.
using System;
namespace XSharp.Gameplay.X1;
public static class X1JammingerData
{
    public const int AnimationTable = 0xAFCA9C;
    private static readonly byte[] Octants = Convert.FromHexString("@octants@");
    private static readonly byte[] Speeds = Convert.FromHexString("@speeds@");
    private static readonly byte[] Script = Convert.FromHexString("@script@");
    public static byte Octant(int index) => Octants[index];
    public static short Horizontal(byte angle) => (short) Read(0x86EE37 + angle * 4, false);
    public static short Upward(byte angle) => (short) Read(0x86EE39 + angle * 4, false);
    public static int Read(int address, bool single)
    {
        byte Get(int a) => a >= AnimationTable && a < AnimationTable + Script.Length ? Script[a-AnimationTable]
            : a >= 0x86EE37 && a < 0x86EE37 + Speeds.Length ? Speeds[a-0x86EE37]
            : throw new ArgumentOutOfRangeException(nameof(address));
        return Get(address) | (single ? 0 : Get(address+1) << 8);
    }
}
"""
def extract(data):
 if len(data)%32768==512:data=data[512:]
 if hashlib.sha1(data).hexdigest().upper()!=SHA1:raise ValueError("Unsupported X1 ROM")
 def read(a,n):
  i=((a>>16)&127)*32768+(a&32767);return data[i:i+n]
 return dict(schema=1,romSha1=SHA1,actor="Jamminger",entry="83DD67",
  source=[dict(address=f"{a:06X}",bytes=read(a,b-a).hex(" ").upper(),sha256=hashlib.sha256(read(a,b-a)).hexdigest().upper(),interpretation=note) for a,b,note in SPANS],
  octants=read(0x86BB5A,64).hex().upper(),speeds=read(0x86EE37,128).hex().upper(),script=read(0xAFCA9C,38).hex().upper(),
  behavior=dict(health=2,contactDamage=1,resistanceRow=3,fastMultiplier="v + arithmetic(v >>1)",nearDistance=64,deceleration=32,wait=30,slowMultiplier="arithmetic(v >>1)",laughEscape=12,laughWait=60,homeDistance=160,
   contact="Only deceleration and slow pursuit react to successful contact recorded after the previous state dispatch. Initial pursuit and waiting ignore this latch.",
   movement="Table aim is recalculated each initial pursuit update; near test follows motion. Deceleration subtracts unsigned byte magnitudes in four quadrants. Laughter/escape only apply Y, retaining VX. Leaving advances animation twice.",
   initialization="Root animation advances once after selector0 initialization; subtype is not interpreted by this body routine."),
  art=dict(graphics=0x58,assembly=0x59,palette=0x114,frames=10,selectors=2),
  limits=["No new original-game movie/PPU capture.","Complete original slot occupancy, contact ordering, lag and inherited scratch attributes remain precision work."])
def render(d):
 s=TEMPLATE
 for k in ["octants","speeds","script"]:s=s.replace("@"+k+"@",d[k])
 return s
def main():
 p=argparse.ArgumentParser(description=__doc__);p.add_argument("--rom",type=Path,required=True);p.add_argument("--check",action="store_true");a=p.parse_args();d=extract(a.rom.read_bytes())
 for path,text in [(ROOT/"docs/enemies/native/jamminger-source.json",json.dumps(d,indent=2)+"\n"),(ROOT/"XSharpShared/Engine/Enemies/X1/X1JammingerData.g.cs",render(d))]:
  if a.check:
   if path.read_text(encoding="utf-8-sig")!=text:raise ValueError("Stale Jamminger artifact: "+str(path))
  else:path.write_text(text,encoding="utf-8")
 print("Verified Jamminger source/data" if a.check else "Extracted Jamminger source/data")
if __name__=="__main__":main()
