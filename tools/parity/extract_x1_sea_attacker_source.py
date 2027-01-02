"""Retain X1 Sea Attacker body, native type2/0F emitter and their data."""
import argparse,hashlib,json
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2]
SHA1='449A00631208FBCC8D58209E66D0D488674B7FB1'
SPANS=[(0x82A189,0x82A33A,'Body1C: rise,60-update transformation, home-distance128 exit and damage/death.'),
 (0x82FB6D,0x82FCA9,'Type2/0F emitter: proximity128, RNG admission,36-update preparation, grouped allocation and retirement.'),
 (0x80F5B0,0x80F5F6,'Type2 handler directory; index0F resolves to80:F641.'),
 (0x80F641,0x80F646,'Type2/0F stub calls82:FB6D.'),
 (0x828321,0x82833C,'Regular enemy allocation;15 slots at0E68..1227.'),
 (0x82823E,0x82827D,'Independent signed8.8 X and upward-Y movement helpers.'),
 (0x82806E,0x8280E2,'Retirement64 and visibility32/16.'),
 (0x87A3EC,0x87A438,'Horizontal home-distance test; optional bit80 reads caller-supplied vertical scratch.'),
 (0x86CB10,0x86CB2D,'Rise offsets, initial upward speeds and both combat boxes.'),
 (0x83FD7B,0x83FE44,'Type 2 event $17 changes the palette. Its dispatch table is separate from the small effects.'),
 (0x84A4AB,0x84A4C3,'Shared destruction queues sound23 before visual allocation.'),
 (0x86E47B,0x86E47F,'Emitter proximity thresholds128.'),
 (0x86EFD7,0x86EFF5,'Standard damage row3.'),
 (0x86BBA7,0x86BBAF,'Drop argument1 weights.')]
def extract(data):
 if len(data)%32768==512:data=data[512:]
 if hashlib.sha1(data).hexdigest().upper()!=SHA1:raise ValueError('Unsupported X1 ROM')
 def read(a,n):
  i=((a>>16)&127)*32768+(a&32767);return data[i:i+n]
 def word(a):return int.from_bytes(read(a,2),'little')
 table=int.from_bytes(read(0xAFA000+45*3,3),'little');bank=table&0xFF0000
 retained={a:b for a,b in zip(range(table,table+8),read(table,8))};seen=set();entries=[]
 for selector in range(4):
  ptr=bank|((table+word(table+selector*2))&65535);entries.append(ptr)
  while ptr not in seen:
   seen.add(ptr);chunk=read(ptr,3)
   retained.update({ptr+i:b for i,b in enumerate(chunk)});ptr+=3
   if chunk[1]&128:
    more=read(ptr,2);retained.update({ptr+i:b for i,b in enumerate(more)})
    ptr=bank|((ptr+int.from_bytes(more,'little',signed=True))&65535)
 start=min(retained);end=max(retained)+1
 assert len(retained)==end-start
 tables=dict(script=dict(address=start,bytes=read(start,end-start).hex().upper()),geometry=dict(address=0x86CB10,bytes=read(0x86CB10,29).hex().upper()))
 placements=[]
 for level in range(13):
  ptr=0x850000|word(0x8582C2+level*2);previous=255;block=read(ptr,1)[0];ptr+=1
  while previous!=block:
   previous=block
   while True:
    b=read(ptr,7);ptr+=7;x=int.from_bytes(b[5:7],'little')
    if b[0]&3==2 and b[3]==15:placements.append(dict(level=level,x=x&8191,y=int.from_bytes(b[1:3],'little'),extendedRise=b[4]!=0,nativeSubtype=b[4]))
    if x&32768:break
   block=read(ptr,1)[0];ptr+=1
 return dict(schema=1,game='X1',romSha1=SHA1,actor='SeaAttacker',auditStatus='Body/emitter reviewed: no own action cue; shared destruction23; rising effect $17/$01',body='82A189',emitter='82FB6D',event=dict(type=2,id=15),
  source=[dict(address=f'{a:06X}',length=b-a,bytes=read(a,b-a).hex(' ').upper(),sha256=hashlib.sha256(read(a,b-a)).hexdigest().upper(),interpretation=note) for a,b,note in SPANS],
  animationTable=table,entries=entries,tables=tables,placements=placements,
  meanings=dict(extendedRise='Native zero/nonzero subtype selects3/2 children and the alternate rise table; all five native placements use0 or1.',
   riseBand='The emitter writes child33 as4/2/0 or2/0. Public RiseBand names these three source-table positions.',
   body='HP2/contact2, fixed-point rise for8 moves, wait20 then transform40, turn toward X and travel horizontally4 pixels/update; home distance128 starts downward6-pixel exit.',
   risingBubble='$82:FC7E allocates type 1 effect $17/$01 in the $1928 pool. $80:F3FD selects $82:EE62. The bubble moves up one pixel per visit while visible in water.',
   emitter='Only horizontal proximity128 gates the idle timer. RNG low4>=13 bypasses the decrementing three-roll admission. Preparation36, then spawn next update; allocation failure still rearms60.'),
  limits=['Functional source-derived controls; no new original-game movie or PPU comparison.','Noncanonical subtype bit80 depends on global vertical scratch not initialized by this body; it is not offered as a working placement option.','Complete native task/effect occupancy, contact ordering and dynamic-palette timing remain precision work.'])
def render(d):
 lines=['// Generated from supported X1 USA by extract_x1_sea_attacker_source.py.','using System;','namespace XSharp.Gameplay.X1;','public static class X1SeaAttackerData','{',f'    public const int AnimationTable = 0x{d["animationTable"]:06X};']
 for k,v in d['tables'].items():lines.append(f'    private static readonly byte[] {k.title()} = Convert.FromHexString("{v["bytes"]}");')
 lines+=['    public static int Read(int address,bool single) => Byte(address) | (single ? 0 : Byte(address+1)<<8);','    private static byte Byte(int address)','    {']
 for k,v in d['tables'].items():lines.append(f'        if(address>=0x{v["address"]:06X} && address<0x{v["address"]:06X}+{k.title()}.Length)return {k.title()}[address-0x{v["address"]:06X}];')
 lines+=['        throw new ArgumentOutOfRangeException(nameof(address));','    }','}']
 return '\n'.join(lines)+'\n'
def main():
 p=argparse.ArgumentParser(description=__doc__);p.add_argument('--rom',type=Path,required=True);p.add_argument('--check',action='store_true');a=p.parse_args();d=extract(a.rom.read_bytes())
 for file,text in [(ROOT/'docs/enemies/native/sea-attacker-source.json',json.dumps(d,indent=2)+'\n'),(ROOT/'XSharpShared/Engine/Enemies/X1/X1SeaAttackerData.g.cs',render(d))]:
  if a.check:
   if file.read_text(encoding='utf-8-sig')!=text:raise ValueError('Stale Sea Attacker output: '+str(file))
  else:file.write_text(text,encoding='utf-8')
 print('Verified Sea Attacker source' if a.check else 'Extracted Sea Attacker source')
if __name__=='__main__':main()
