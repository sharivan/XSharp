"""Retain Spiky shell/slope/bare-wheel code and original animation metadata."""
import argparse,hashlib,json
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2]
SHA1="449A00631208FBCC8D58209E66D0D488674B7FB1"
SPANS=[(0x829BCB,0x829F4B,"Body15, shellHP2 to exposedHP1, slope acceleration, wall hop, friction, delayed explosion/drop and initial facing."),
 (0x849AAB,0x849B03,"Raw terrain slope classification with byte CPX/BPL and facing/velocity-dependent inversion."),
 (0x8490A0,0x849111,"Root tile query at corrected origin plus retained slot29/2A offsets."),
 (0x828174,0x82823E,"Signed8.8 quadrant acceleration, gravity-first and constant movement."),
 (0x86CA2B,0x86CA3F,"Shell/exposed combat boxes and shared terrain descriptor."),
 (0x86BB9A,0x86BB9E,"Slope category inversion1,0,3,2."),
 (0x86EFD7,0x86EFF5,"Native standard receiver row3."),
 (0xAFB37D,0xAFB42B,"Seven original animation selectors, including28 referenced images.")]
TEMPLATE="""// Generated from the supported X1 USA ROM; see extract_x1_spiky_source.py.
using System;
namespace XSharp.Gameplay.X1;
public static class X1SpikyData
{
    public const int AnimationTable = 0xAFB37D;
    private static readonly byte[] Script = Convert.FromHexString("@script@");
    private static readonly byte[] Grades = Convert.FromHexString("@grades@");
    public static byte ReverseGrade(byte grade) => Grades[grade];
    public static int Read(int address, bool single)
    {
        int index = address-AnimationTable;
        if(index<0 || index+(single?0:1)>=Script.Length)throw new ArgumentOutOfRangeException(nameof(address));
        return Script[index]|(single?0:Script[index+1]<<8);
    }
}
"""
def extract(data):
 if len(data)%32768==512:data=data[512:]
 if hashlib.sha1(data).hexdigest().upper()!=SHA1:raise ValueError("Unsupported X1 ROM")
 def read(a,n):
  i=((a>>16)&127)*32768+(a&32767);return data[i:i+n]
 return dict(schema=1,romSha1=SHA1,actor="Spiky",entry="829BCB",source=[dict(address=f"{a:06X}",bytes=read(a,b-a).hex(" ").upper(),sha256=hashlib.sha256(read(a,b-a)).hexdigest().upper(),interpretation=note) for a,b,note in SPANS],
  script=read(0xAFB37D,174).hex().upper(),grades=read(0x86BB9A,4).hex().upper(),
  behavior=dict(shellHP=2,bareHP=1,contactDamage=2,resistanceRow=3,rollHorizontal=384,rollUpward=-1024,hopUpward=1536,hopGravity=192,friction=5,groundDeathDelay=3,
   slopes="Classify raw below code; slopes use03/06 and two animation advances per admitted update. Flat/jump use one. Slopes retain a byte mode and accelerate by03/04; compare the horizontal high byte with04 rather than clamping the full velocity.",
   exposed="Flag01 admits friction/motion. No contact or terminal80 schedules death after3 updates. Fatal damage schedules1 update. A nonfloor contact can run two movement helpers with direction-dependent vertical acceleration.",
   terrain="Retain last probe offsets after collision, then query that position at corrected origin. Raw3F schedules death without a drop.",
   sound="No dedicated action queue; destruction uses shared explosion23 and drop row1."),
  art=dict(graphics=0x1F,assembly=0x22,palette=0x3E,frames=28,selectors=7,excluded="Unused assembly entries28..30 reference unrelated/unloaded tiles; reviewed selectors use only0..27."),
  limits=["No new original-game movie/PPU/acoustic comparison.","Full native slot/task/contact ordering, inherited scratch state and lag remain precision work."])
def render(d):return TEMPLATE.replace("@script@",d['script']).replace("@grades@",d['grades'])
def main():
 p=argparse.ArgumentParser(description=__doc__);p.add_argument('--rom',type=Path,required=True);p.add_argument('--check',action='store_true');a=p.parse_args();d=extract(a.rom.read_bytes())
 for path,text in [(ROOT/'docs/enemies/native/spiky-source.json',json.dumps(d,indent=2)+'\n'),(ROOT/'XSharpShared/Engine/Enemies/X1/X1SpikyData.g.cs',render(d))]:
  if a.check:
   if path.read_text(encoding='utf-8-sig')!=text:raise ValueError('Stale Spiky output: '+str(path))
  else:path.write_text(text,encoding='utf-8')
 print('Verified Spiky source/data' if a.check else 'Extracted Spiky source/data')
if __name__=='__main__':main()
