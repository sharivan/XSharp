"""Retain the X1 Lift Cannon platform, gun, column and actual hostile/small children."""
import argparse
import base64
import hashlib
import json
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2]
SHA1='449A00631208FBCC8D58209E66D0D488674B7FB1'
SPANS=[(0x87E547,0x87E7D4,'Regular58 destructible head, source animation gates, two hostile projectiles and two small09'),
       (0x87E7D4,0x87EB09,'Regular59 platform, vertical targets, pause, head-loss fall and ninety-update rider recovery'),
       (0x87EB09,0x87EBFE,'Regular5A primary solid column and one secondary decorative segment'),
       (0x83A652,0x83A6B4,'Hostile13 horizontal lifetime96, copied art selector5, contact2; no source firing cue'),
       (0x83AE3F,0x83AE81,'Hostile27 diagonal constant motion, lifetime96, contact2 and independent culling'),
       (0x81EFF1,0x81F05B,'Small09 subtype0: fixed common smoke, end-marker retirement, no action sound'),
       (0x80F3E1,0x80F3E3,'Small09 dispatcher entry'),(0x80F484,0x80F489,'Small09 trampoline'),
       (0x86D4BA,0x86D4DC,'Separate gun, shot, platform and tall column descriptors'),
       (0x86EF37,0x86EF41,'Resistance row pointers'),(0x86EF7D,0x86EF9B,'Gun receiver row1'),
       (0x86EFB9,0x86EFD7,'Platform/column row0; no normal death branch'),
       (0x82808F,0x8280DF,'Large96/80 and ordinary32/16 display bounds'),
       (0x82823E,0x82827D,'Constant XY and Y-only fixed-point movement'),
       (0x82C70E,0x82C72D,'Native rider integer displacement')]

def extract(data):
    if len(data)%32768==512:data=data[512:]
    if hashlib.sha1(data).hexdigest().upper()!=SHA1:raise ValueError('Unsupported X1 ROM')
    def read(a,n):o=((a>>16)&127)*32768+(a&32767);return data[o:o+n]
    def programs(group,count):
        t=int.from_bytes(read(0xAFA000+group*3,3),'little')
        kept=dict(zip(range(t,t+count*2),read(t,count*2)));seen=set()
        for sel in range(count):
            p=(t&0xff0000)|((t+int.from_bytes(read(t+sel*2,2),'little'))&65535)
            while p not in seen:
                seen.add(p)
                if len(seen)>4096:raise ValueError('Unbounded animation')
                b=read(p,3);kept.update(zip(range(p,p+3),b));p+=3
                if b[1]&128:kept.update(zip(range(p,p+2),read(p,2)));break
        segments=[]
        for a in sorted(kept):
            if not segments or a!=segments[-1]['address']+len(segments[-1]['raw']):segments.append(dict(address=a,raw=bytearray()))
            segments[-1]['raw'].append(kept[a])
        return dict(table=t,segments=[dict(address=s['address'],bytes=s['raw'].hex().upper()) for s in segments])
    return dict(schema=1,game='X1',actor='LiftCannon',romSha1=SHA1,body=programs(0x8D,15),smoke=programs(0x17,1),
                tables=[dict(address=0x86D4BA,bytes=read(0x86D4BA,34).hex().upper()),dict(address=0x86EF7D,bytes=read(0x86EF7D,30).hex().upper())],
                spans=[dict(address=f'{a:06X}',length=b-a,bytes=read(a,b-a).hex(' ').upper(),sha256=hashlib.sha256(read(a,b-a)).hexdigest().upper(),meaning=m) for a,b,m in SPANS],
                placement='No platform behavior reads native0B. Import discards unused placement bits.',
                audio='Gun weapon death uses common23. Head firing, hostile13/27 and small09 have no direct action queue; no generic shot cue is added.',
                limits=['Source-derived functional controllers are not full original movie/PPU/contact scheduling parity.','Global regular-pool occupancy, retained regular-slot fields and exact player pushout require separate precision work.'])

def render(d):
    segments=d['body']['segments']+d['smoke']['segments']+d['tables']
    lines=['// Generated from pinned X1 USA by extract_x1_lift_cannon_source.py.','using System;','namespace XSharp.Gameplay.X1;','public static class X1LiftCannonData','{',f'    public const int AnimationTable=0x{d["body"]["table"]:06X};',f'    public const int SmokeTable=0x{d["smoke"]["table"]:06X};']
    for i,s in enumerate(segments):lines.append(f'    private static readonly byte[] Data{i}=Convert.FromHexString("{s["bytes"]}");')
    lines+=['    public static int Read(int address,bool single)=>Byte(address)|(single?0:Byte(address+1)<<8);','    private static byte Byte(int a)','    {']
    for i,s in enumerate(segments):lines.append(f'        if(a>=0x{s["address"]:06X} && a<0x{s["address"]:06X}+Data{i}.Length)return Data{i}[a-0x{s["address"]:06X}];')
    return '\n'.join(lines+['        throw new ArgumentOutOfRangeException(nameof(a));','    }','}'])+'\n'

if __name__=='__main__':
    p=argparse.ArgumentParser(description=__doc__);p.add_argument('--rom',type=Path,required=True);p.add_argument('--check',action='store_true');a=p.parse_args();d=extract(a.rom.read_bytes())
    sidecar=dict(RomSha1=SHA1,Table=d['body']['table'],Segments=[dict(Address=s['address'],Bytes=base64.b64encode(bytes.fromhex(s['bytes'])).decode()) for s in d['body']['segments']])
    for name,text in [('docs/enemies/native/lift-cannon-controller-source.json',json.dumps(d,indent=2)+'\n'),('XSharpShared/Engine/Enemies/X1/X1LiftCannonData.g.cs',render(d)),('XSharp.Enemies.X1/Assets/Enemies/LiftCannon.animations.json',json.dumps(sidecar,indent=2)+'\n')]:
        path=ROOT/name
        if a.check:
            if path.read_text(encoding='utf-8-sig')!=text:raise ValueError('Stale output: '+name)
        else:path.write_text(text,encoding='utf-8')
    print('Verified Lift Cannon source' if a.check else 'Extracted Lift Cannon source')
