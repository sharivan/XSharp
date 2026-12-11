"""Retain revision-pinned X1 item-drop and Ray Bit contact/death source."""
import argparse
import hashlib
import json
from pathlib import Path

ROOT=Path(__file__).resolve().parents[2]
USA='449A00631208FBCC8D58209E66D0D488674B7FB1'
REV1='C65216760BA99178100A10D98457CF11496C2097'
SCHEMA='mmx1-item-drop-research-v1'
OUT=ROOT/'MegaEDXCore/Research/mmx1-item-drops.json'

def extract_variant(path):
    data=Path(path).read_bytes()
    if len(data)%32768==512:data=data[512:]
    digest=hashlib.sha1(data).hexdigest().upper()
    if digest not in (USA,REV1):raise ValueError('Unsupported X1 source revision')
    selector=0x84A37F if digest==USA else 0x84A384
    entries=[
        ('Drops.Selector',selector,24,'Code','M8 argument/index arithmetic, one RNG call and subtractive selection before allocation'),
        ('Drops.RngAdvance',0x849086,26,'Code','Commit the seed and return the native accumulator'),
        ('RayBit.Entry',0x87D607,66,'Code','Advance AI, check player weapons, explosion/drop, player contact and viewport retirement'),
        ('RayBit.FatalWeaponHit',0x87D61C,12,'Code','Explosion, drop argument1, then retirement; helper targets differ by revision'),
        ('Drops.Weights.Sparse',0x86BB9F,8,'Data','Argument0 byte weights'),
        ('Drops.Weights.Standard',0x86BBA7,8,'Data','Argument1 byte weights used by Ray Bit and other reviewed bodies'),
        ('Drops.Weights.HealthOnly',0x86BBB7,8,'Data','Argument3 byte weights'),
        ('Drops.Weights.ProjectileOverflow',0x86BC97,8,'Data','ArgumentFF byte-index wrap; preserve these unnormalized bytes')]
    symbols=[]
    for name,address,length,kind,description in entries:
        offset=((address>>16)&127)*32768+(address&32767)
        raw=data[offset:offset+length]
        if len(raw)!=length:raise ValueError('Truncated source')
        symbols.append(dict(name=name,address=f'{address>>16:02X}:{address&65535:04X}',kind=kind,length=length,
            description=description,bytes=raw.hex().upper(),sha256=hashlib.sha256(raw).hexdigest().upper()))
    by={s['name']:bytes.fromhex(s['bytes']) for s in symbols}
    if not by['Drops.Selector'].startswith(bytes.fromhex('0A0A0A3AAA22869084')):raise ValueError('Changed drop RNG dispatch')
    if int.from_bytes(by['RayBit.FatalWeaponHit'][7:10],'little')!=selector:raise ValueError('Changed Ray Bit drop helper')
    if by['RayBit.FatalWeaponHit'][4:6]!=bytes.fromhex('A901'):raise ValueError('Changed Ray Bit drop row')
    return dict(romSha1=digest,symbols=symbols)

def build(usa,rev1):
    variants=[extract_variant(usa),extract_variant(rev1)]
    if [v['romSha1'] for v in variants]!=[USA,REV1]:raise ValueError('Expected USA1.0 then USA Rev1')
    for name in ['Drops.RngAdvance','Drops.Weights.Sparse','Drops.Weights.Standard','Drops.Weights.HealthOnly','Drops.Weights.ProjectileOverflow']:
        a,b=[next(s['bytes'] for s in v['symbols'] if s['name']==name) for v in variants]
        if a!=b:raise ValueError('Unreviewed revision change: '+name)
    return dict(schema=SCHEMA,scope='Reviewed X1 drop selection/RNG and Ray Bit contact ordering; not complete item movement or scene parity',
        semanticOrder=['None','SmallHealth','BigHealth','SmallAmmo','BigAmmo','Life'],variants=variants)

if __name__=='__main__':
    parser=argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--rom',type=Path,required=True)
    parser.add_argument('--rev1',type=Path,required=True)
    parser.add_argument('--check',action='store_true')
    args=parser.parse_args()
    raw=(json.dumps(build(args.rom,args.rev1),indent=2)+'\n').encode('utf-8')
    if args.check:
        if OUT.read_bytes()!=raw:raise ValueError('Changed canonical drop research')
    else:OUT.write_bytes(raw)
    print('X1 drop research: two revisions, eight symbols each; '+hashlib.sha256(raw).hexdigest().upper())
