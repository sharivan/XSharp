"""Retain X1 final-position ceiling probes and the Iceless ledge-clearance case."""
import argparse
import gzip
import hashlib
import json
from pathlib import Path
from extract_x1_ladder_source import ROOT,extract,fixture,load

SPANS=[(0x8491CE,13,'Collision phase tests horizontal contact then vertical contact after the controller has moved both axes'),
       (0x8491F5,74,'Ceiling probes use current integer X/Y at center, left and right'),
       (0x849542,21,'Solid ceiling corrects integer Y only, preserving the fractional byte'),
       (0x86A552,10,'X1 collision record: center00/FF, half-width07, half-height11, side inset08'),
       (0x8184BC,29,'Jump consumes preceding ceiling contact and requests fall before movement when helmet interaction does not retain the jump')]

if __name__=='__main__':
    parser=argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--rom',type=Path,required=True)
    parser.add_argument('--revision-rom',type=Path)
    args=parser.parse_args()
    if load(args.rom)[1]!='449A00631208FBCC8D58209E66D0D488674B7FB1':parser.error('--rom must be X1 USA1.0')
    if args.revision_rom and load(args.revision_rom)[1]!='C65216760BA99178100A10D98457CF11496C2097':parser.error('--revision-rom must be X1 USA Rev1')
    offsets={a:5 if a>>16==0x81 else 0 for a,_,_ in SPANS}
    receipt=extract(args.rom,args.revision_rom,SPANS,offsets,(5,10),{0x8184BC:[(22,3,5)]})
    receipt['reviewedOperandRelocations']=[dict(address='8184D1',opcode='22',operandOffset=22,width=3,revisionDelta=5)]
    receipt['sourceOrdering']='Move both axes; resolve horizontal and current-position ceiling probes; consume retained ceiling contact on the following controller update'
    scene=gzip.decompress((ROOT/'docs/parity/iceless/native/scene.bin.gz').read_bytes())
    meta=json.loads((ROOT/'docs/parity/iceless/native/metadata.json').read_text(encoding='utf-8-sig'))
    assert hashlib.sha256(scene).hexdigest().upper()==meta['scene_sha256']
    receipt['nativeSideFlags']=[dict(frame=f,flags=scene[f*8192+0xBA8+0x2B],ceiling=bool(scene[f*8192+0xBA8+0x2B]&8))for f in range(197,207)]
    data=fixture(219,848);data['frames']=data['frames'][197:]
    data['scope']='Native frames197..219; current-position ceiling clearance and subsequent wall kick, initialized once from the captured rising jump'
    for name,value in [('ceiling-source.json',receipt),('ceiling-fixture.json',data)]:
        (ROOT/'docs/parity/iceless'/name).write_text(json.dumps(value,indent=2)+'\n',encoding='utf-8')
    print('Retained X1 ceiling source and23-state Iceless fixture.')
