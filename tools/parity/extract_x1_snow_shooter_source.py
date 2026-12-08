"""Revision-pinned X1 Snow Shooter body, aiming, projectile23 and native resource bindings."""
import argparse
import hashlib
import json
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2]
SHA1="449A00631208FBCC8D58209E66D0D488674B7FB1"
SPANS=[(0x87DE93,0x87E037,"Body53: primary state dispatch, initial20/retry90 counters, stored integer aim,48-update windup and projectile allocation."),
 (0x879ED4,0x879EF2,"Unsigned integer horizontal facing helper; equal coordinates face right."),
 (0x84A07C,0x84A108,"Integer32-direction selection, native word wrap and octant lookup."),
 (0x878968,0x8789BF,"Enemy-projectile23: HP2/contact2, descriptorC3A2, palette/script, cue34, lifetime64 before contact/movement and draw-bound removal."),
 (0x82833B,0x828372,"Success flags and first-free allocation in eight64-byte projectile slots1428..1628."),
 (0x82806E,0x8280DF,"Retirement64 pixels; draw bounds32 horizontal/16 vertical. The body temporarily offsets Y by32 only while checking draw visibility."),
 (0x86D42F,0x86D434,"Body combat box: center(0,32), half-width7 and half-height17."),
 (0x86C3A2,0x86C3A7,"Projectile combat box: center(0,-16), half-width/height5."),
 (0x86BB5A,0x86BB9A,"Original octant ratio lookup."),(0x86EE37,0x86EEB7,"Thirty-two signed8.8 velocity pairs, doubled by the body before emission."),
 (0xAFDAE8,0xAFDB1B,"Sheet88: windup selector0, idle selector1 and projectile selector2.")]

def extract(data):
 if len(data)%32768==512:data=data[512:]
 if hashlib.sha1(data).hexdigest().upper()!=SHA1:raise ValueError("Unsupported X1 revision")
 def read(a,n):
  p=((a>>16)&127)*32768+(a&32767);result=data[p:p+n]
  if len(result)!=n:raise ValueError("Truncated source")
  return result
 expected={0x87DF26:"A9 14 85 33",0x87DF49:"A9 30 85 33",0x87DFB8:"A9 5A 85 33",0x878999:"85 38 A9 34 22 A2 88 80",0x86C3A2:"00 F0 05 05 00"}
 for address,text in expected.items():
  if read(address,len(bytes.fromhex(text)))!=bytes.fromhex(text):raise ValueError(f"Unreviewed source at{address:06X}")
 return dict(schema=1,game="X1",actor="Snow Shooter",enemyId=0x53,romSha1=SHA1,
  source=[dict(address=f"{a:06X}",length=b-a,bytes=read(a,b-a).hex(" ").upper(),sha256=hashlib.sha256(read(a,b-a)).hexdigest().upper(),interpretation=note) for a,b,note in SPANS],
  tables={name:read(a,n).hex().upper() for name,a,n in [("Octants",0x86BB5A,64),("Speeds",0x86EE37,128),("Script",0xAFDAE8,51)]},
  body=dict(health=8,contactDamage=3,resistanceRow=1,initialCounter=20,retryCounter=90,windupCounter=48,
   rightCone=[4,12],leftCone=[20,28],coneUpperExclusive=True,
   aim="Counter20 is sampled once before the19 remaining idle updates and48 windup updates. Facing follows X only above20. The stored velocity does not retarget on release.",
   firstShotAfterInitialization=68,subsequentInterval=138,drawYOffset=32,explosionAndDropYOffset=32,
   retirement="Stored origin for64-pixel bounds; temporary Y+32 only for draw visibility, not an artwork shift."),
  projectile=dict(pool="enemy-projectile",objectId=0x23,entry="878968",nativePoolStart=0x1428,slotSize=64,nativeCapacity=8,
   storedOriginOffset=[0,16],hitboxOffset=[0,-16],hitboxHalfSize=[5,5],health=2,contactDamage=2,
   soundCommand=0x34,soundCall="87899D",initialLifetime=64,movingUpdates=63,
   order="Initialization checks visibility and queues34 without moving. Later updates decrement64 before contact/movement; reaching zero removes without moving. Offscreen draw failure also retires.",
   allocation="Reserve before spawning. Failure resets the body to idle/retry90 without a launch cue or RNG. Optional native slots retain recycled coordinate fractions."),
  art=dict(graphics=0x81,assembly=0x88,palette=0x16C,frameCount=11,selectors=3),
  architecture="Shared controller plus shared integer aim/script clocks; legacy Core host and art retained. Old public Common helper identities are forwarded to Shared.",
  limits=["No new original-emulator whole-body/projectile movie, pixel or acoustic comparison.","The optional pool covers its registered users, not a complete native actor/lag scheduler.","Generic engine combat/drop admission remains outside this controller port; reviewed HP/contact/resistance and explosion/drop origin are retained."])

TEMPLATE='// Generated from the supported X1 USA ROM by tools/parity/extract_x1_snow_shooter_source.py.\nusing System;\nnamespace XSharp.Gameplay.X1;\npublic static class X1SnowShooterData\n{\n    public const int AnimationTable = 0xAFDAE8;\n    private static readonly byte[] Octants = Convert.FromHexString("@Octants@");\n    private static readonly byte[] Speeds = Convert.FromHexString("@Speeds@");\n    private static readonly byte[] Script = Convert.FromHexString("@Script@");\n    public static byte Octant(int index) => Octants[index];\n    public static short Horizontal(byte angle) => unchecked((short)(Read(0x86EE37+angle*4,false)<<1));\n    public static short Upward(byte angle) => unchecked((short)(Read(0x86EE39+angle*4,false)<<1));\n    public static int Read(int address, bool single)\n    {\n        byte Get(int a) => a >= AnimationTable && a < AnimationTable+Script.Length ? Script[a-AnimationTable]\n            : a >= 0x86EE37 && a < 0x86EE37+Speeds.Length ? Speeds[a-0x86EE37]\n            : throw new ArgumentOutOfRangeException(nameof(address));\n        return Get(address) | (single ? 0 : Get(address+1)<<8);\n    }\n}\n'

def render(data):
 result=TEMPLATE
 for name,value in data["tables"].items():result=result.replace("@"+name+"@",value)
 return result

def main():
 p=argparse.ArgumentParser(description=__doc__);p.add_argument("--rom",type=Path,required=True);p.add_argument("--check",action="store_true");a=p.parse_args();d=extract(a.rom.read_bytes())
 outputs=[(ROOT/"docs/enemies/native/snow-shooter-source.json",json.dumps(d,indent=2)+"\n"),(ROOT/"XSharpShared/Engine/Enemies/X1/X1SnowShooterData.g.cs",render(d))]
 for path,text in outputs:
  if a.check:
   if path.read_text(encoding="utf-8-sig")!=text:raise ValueError("Stale output: "+str(path))
  else:path.write_text(text,encoding="utf-8")
 print("Verified X1 Snow Shooter source/data" if a.check else "Extracted X1 Snow Shooter source/data")

if __name__=="__main__":main()
