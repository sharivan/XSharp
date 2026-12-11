"""Retain pinned Hotarion body, window scan conversion and small30 trail source."""
import argparse
import base64
import hashlib
import json
from pathlib import Path

ROOT=Path(__file__).resolve().parents[2]
SHA1='449A00631208FBCC8D58209E66D0D488674B7FB1'
SPANS=[(0x87A45F,0x87A9DF,'Body, two window lanes, motion, collapse, HDMA geometry and small30 emission'),
       (0x88EA33,0x88EA64,'Small30 lifetime, animation, gravity and alternating visibility'),
       (0x8281E8,0x82823E,'Signed8.8 acceleration before movement'),
       (0x879ED4,0x879EF2,'Initial facing from integer player X'),
       (0x84A1D0,0x84A207,'Same-ID admission count excluding current body'),
       (0x86D0C6,0x86D336,'Contact box, HDMA descriptors, contour and adjacent indexed bytes used by clipped scans'),
       (0x80F53B,0x80F540,'Small30 trampoline; distinct from regular enemy30'),
       (0x86EF37,0x86EF41,'Resistance row pointer table; row1 selects86EF7D'),
       (0x86EF7D,0x86EF9B,'Receiver row1: normal2, semi4, charged6'),
       (0x849E10,0x849E53,'Native resistance index comes from28, not render class12')]

def extract(data):
    if len(data)%32768==512:data=data[512:]
    if hashlib.sha1(data).hexdigest().upper()!=SHA1:raise ValueError('Unsupported X1 ROM')
    def read(a,n):
        o=((a>>16)&127)*32768+(a&32767);return data[o:o+n]
    def number(a,n):return int.from_bytes(read(a,n),'little')
    table=number(0xAFA000+0x56*3,3)
    retained=dict(zip(range(table,table+4),read(table,4)));seen=set()
    for selector in range(2):
        p=(table&0xFF0000)|((table+number(table+selector*2,2))&65535)
        while p not in seen:
            seen.add(p)
            if len(seen)>1024:raise ValueError('Unbounded animation')
            b=read(p,3);retained.update(zip(range(p,p+3),b));p+=3
            if b[1]&128:
                retained.update(zip(range(p,p+2),read(p,2)));break
    segments=[]
    for a in sorted(retained):
        if not segments or a!=segments[-1]['address']+len(segments[-1]['raw']):segments.append(dict(address=a,raw=bytearray()))
        segments[-1]['raw'].append(retained[a])
    segments=[dict(address=s['address'],bytes=s['raw'].hex().upper()) for s in segments]
    return dict(schema=1,actor='Hotarion',game='X1',romSha1=SHA1,table=table,segments=segments,
                tables=[dict(address=0x86D0C6,bytes=read(0x86D0C6,4).hex().upper()),dict(address=0x86D136,bytes=read(0x86D136,512).hex().upper()),dict(address=0x86EF7D,bytes=read(0x86EF7D,30).hex().upper())],
                spans=[dict(address=f'{a:06X}',length=b-a,bytes=read(a,b-a).hex(' ').upper(),sha256=hashlib.sha256(read(a,b-a)).hexdigest().upper(),meaning=meaning) for a,b,meaning in SPANS],
                placement='Native placement byte is overwritten with facing state; no packed runtime property is needed.',
                emission='Small30 afterimage every third flight update. Cosmetic, no attack or RNG; selector1, upward0100, gravity10, lifetime1E.',
                audio='Common33 on every light-entry attempt; common23 once at weapon death before drop row1.',
                limitations=['Source-derived functional control is not complete original movie/PPU/audio parity.','Native CGADSUB layer/fixed-color composition requires separate presentation verification.'])

def render(d):
    segments=d['segments']+d['tables'];lines=['// Generated from pinned X1 USA by extract_x1_hotarion_source.py.','using System;','namespace XSharp.Gameplay.X1;','public static class X1HotarionData','{',f'    public const int AnimationTable=0x{d["table"]:06X};']
    for i,s in enumerate(segments):lines.append(f'    private static readonly byte[] Data{i}=Convert.FromHexString("{s["bytes"]}");')
    lines+=['    public static int Read(int address,bool single)=>Byte(address)|(single?0:Byte(address+1)<<8);','    private static byte Byte(int address)','    {']
    for i,s in enumerate(segments):lines.append(f'        if(address>=0x{s["address"]:06X} && address<0x{s["address"]:06X}+Data{i}.Length)return Data{i}[address-0x{s["address"]:06X}];')
    return '\n'.join(lines+['        throw new ArgumentOutOfRangeException(nameof(address));','    }','}'])+'\n'

def main():
    p=argparse.ArgumentParser(description=__doc__);p.add_argument('--rom',type=Path,required=True);p.add_argument('--check',action='store_true');a=p.parse_args();d=extract(a.rom.read_bytes())
    sidecar=dict(RomSha1=SHA1,Table=d['table'],Segments=[dict(Address=s['address'],Bytes=base64.b64encode(bytes.fromhex(s['bytes'])).decode()) for s in d['segments']])
    outputs=[('docs/enemies/native/hotarion-controller-source.json',json.dumps(d,indent=2)+'\n'),('XSharpShared/Engine/Enemies/X1/X1HotarionData.g.cs',render(d)),('XSharp.Enemies.X1/Assets/Enemies/Hotarion.animations.json',json.dumps(sidecar,indent=2)+'\n')]
    for name,text in outputs:
        path=ROOT/name
        if a.check:
            if path.read_text(encoding='utf-8-sig')!=text:raise ValueError('Stale output: '+name)
        else:path.write_text(text,encoding='utf-8')
    print('Verified Hotarion source' if a.check else 'Extracted Hotarion source')
if __name__=='__main__':main()
