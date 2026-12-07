"""Retain X1 ground-jump request/control and the Iceless dash-jump transition."""
import argparse
import json
from pathlib import Path
from extract_x1_ladder_source import ROOT,extract,fixture,load

SPANS=[(0x8195E2,118,'Jump request selects06/00 and vector table; accepted dash stores0375 air speed without moving'),
       (0x818440,6,'Full walking calls the jump request then dispatches06 initialization immediately'),
       (0x81848C,22,'Jump initialization selects06/02, held horizontal direction and jump animation/sound'),
       (0x8184D9,59,'Jump control clears VX, reapplies held horizontal direction, checks ascent/Jump release, then integrates motion'),
       (0x86B9C3,6,'DB86 six-byte jump vector: VX0000, VY0553, AY40')]

if __name__=='__main__':
    parser=argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--rom',type=Path,required=True)
    parser.add_argument('--revision-rom',type=Path)
    args=parser.parse_args()
    if load(args.rom)[1]!="449A00631208FBCC8D58209E66D0D488674B7FB1":
        parser.error("--rom must be X1 USA1.0; provide USA Rev1 with --revision-rom")
    if args.revision_rom and load(args.revision_rom)[1]!="C65216760BA99178100A10D98457CF11496C2097":
        parser.error("--revision-rom must be X1 USA Rev1")
    offsets={a:10 if a==0x8195E2 else 5 if a>>16==0x81 else 0 for a,_,_ in SPANS}
    # The jump request also reads the relocated bank81 inline address constant.
    # This is a reviewed24-bit LDA operand, not a local JSR/JMP.
    receipt=extract(args.rom,args.revision_rom,SPANS,offsets,(5,10),{0x8195E2:[(33,3,10)]})
    receipt['reviewedOperandRelocations']=[dict(address='819602',opcode='AF',operandOffset=33,width=3,revisionDelta=10)]
    receipt['sourceOrdering']='Jump request selects velocity without moving; next update initializes jump control, reads held direction and applies gravity/motion'
    data=fixture(120);data['frames']=data['frames'][111:]
    data['scope']='Native frames111..120, initialized once in the captured dash state; no trajectory corrections'
    for name,value in [('ground-jump-source.json',receipt),('ground-jump-fixture.json',data)]:
        (ROOT/'docs/parity/iceless'/name).write_text(json.dumps(value,indent=2)+'\n',encoding='utf-8')
    print('Retained X1 ground-jump source and10-state Iceless fixture.')
