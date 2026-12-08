"""Retain reviewed X1 Ray Bit body51, projectile22 and source-driven animation data."""
import argparse,hashlib,json
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2]
SHA1="449A00631208FBCC8D58209E66D0D488674B7FB1"
SPANS=[(8902151, 8902748, 'Ray Bit body51: state dispatch, prejump/turn/shot markers,128-pixel patrol, gravity, mask03 choice and projectile22 emission.'), (8882357, 8882536, 'Projectile22: body-origin muzzle, old negative marker, signed18/-20 arm shift, cue33,64 lifetime and63 active moves.'), (8687750, 8687776, 'Native RNG: commit16-bit seed while retaining the full accumulator; choice masks only low03.'), (8888020, 8888050, 'Unsigned integer face-player helper; equal coordinates face right.'), (8552936, 8553085, 'Gravity-first8.8 and constant-velocity motion helpers.'), (8836088, 8836108, 'Combat box(0,-1,12,11) and terrain(0,-1,12,11,13); projectile combat(0,0,7,7).'), (11524612, 11524693, 'All six sprite85 animation programs.'), (8452055, 8452057, 'Enemy-projectile dispatcher entry22.'), (8553275, 8553330, 'First-free eight projectile slots1428..1628.')]
TEMPLATE='// Generated from the supported X1 USA ROM; see extract_x1_raybit_source.py.\nusing System;\nnamespace XSharp.Gameplay.X1;\npublic static class X1RayBitData\n{\n    public const int AnimationTable=0xAFDA04;\n    private static readonly byte[] Script=Convert.FromHexString("@Script@");\n    public static int Read(int address,bool single)\n    {\n        int index=address-AnimationTable;\n        if(index<0 || index+(single?0:1)>=Script.Length)throw new ArgumentOutOfRangeException(nameof(address));\n        return Script[index]|(single?0:Script[index+1]<<8);\n    }\n}\n'
def extract(data):
 if len(data)%32768==512:data=data[512:]
 if hashlib.sha1(data).hexdigest().upper()!=SHA1:raise ValueError('Unsupported X1 ROM')
 def read(a,n):
  p=((a>>16)&127)*32768+(a&32767);return data[p:p+n]
 return dict(schema=1,romSha1=SHA1,actor='Ray Bit',bodyEntry='87D607',projectileEntry='8788B5',
  source=[dict(address=f'{a:06X}',bytes=read(a,b-a).hex(' ').upper(),sha256=hashlib.sha256(read(a,b-a)).hexdigest().upper(),interpretation=note) for a,b,note in SPANS],
  script=read(0xAFDA04,0x51).hex().upper(),
  body=dict(health=4,contactDamage=4,resistanceRow=1,firstMove=27,initialUpward=1024,horizontal=384,gravity=64,patrolDistance=128,landingWait=30,
   choice='One native RNG call when choice00 expires. Mask03 zero selects shooting; nonzero selects jumping, with shooting forced after more than three counted jump choices. Initial jump is forced and makes no RNG call.',
   ordering='RNG selection falls through to prejump initialization even if it chooses shooting. Marker01 advances without decrementing the standing timer. Marker80 enters airborne motion on the following update. Wall contact byte-clears only low VX.'),
  projectile=dict(poolStart=0x1428,capacity=8,slotSize=64,initialSelector=3,activeSelector=4,armUpdate=11,integerArmOffset=[18,-20],velocity=576,lifetime=64,movingUpdates=63,soundCommand=0x33,
   ordering='Muzzle starts at body integer origin. On old marker80 select4, add directed18 X and subtract20 Y; queue33 without moving. The next update decrements lifetime before contact/motion. Muzzle can exist outside display bounds; active display failure retires.'),
  art=dict(graphics=0x7E,assembly=0x85,palette=0x168,frames=12,selectors=6),
  limits=['No new original-emulator movie/PPU/acoustic comparison.','Optional pool covers registered users rather than complete native occupancy/lag scheduling.','Native OAM priority, inherited slot attributes and contact scheduling remain fine-parity work.'])
def render(d):return TEMPLATE.replace('@Script@',d['script'])
def main():
 p=argparse.ArgumentParser(description=__doc__);p.add_argument('--rom',type=Path,required=True);p.add_argument('--check',action='store_true');a=p.parse_args();d=extract(a.rom.read_bytes())
 for path,text in [(ROOT/'docs/enemies/native/raybit-source.json',json.dumps(d,indent=2)+'\n'),(ROOT/'XSharpShared/Engine/Enemies/X1/X1RayBitData.g.cs',render(d))]:
  if a.check:
   if path.read_text(encoding='utf-8-sig')!=text:raise ValueError('Stale Ray Bit output: '+str(path))
  else:path.write_text(text,encoding='utf-8')
 print('Verified Ray Bit source/data' if a.check else 'Extracted Ray Bit source/data')
if __name__=='__main__':main()
