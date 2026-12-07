"""Retain X1 wall-slide/kick timing and the first Iceless wall transition."""
import argparse
import json
from pathlib import Path
from extract_x1_ladder_source import ROOT,extract,fixture,load

SPANS=[(0x8185B4,17,'Fall checks held direction against preceding side contact before requesting slide'),
       (0x819699,32,'Slide request changes12/00 and clears dash/terrain latches without replacing selected velocities'),
       (0x81883D,45,'Slide initializer selects vector, eight-update hold, original facing and stored descent speed'),
       (0x8188BC,72,'Slide tests old floor/side contact, then consumes eight VY-zero updates before moving without acceleration'),
       (0x819687,18,'Kick request changes10/00 and retains opposite wall-facing direction'),
       (0x81871B,42,'Kick initializer starts four-count preparation and selects facing/animation'),
       (0x818745,75,'Preparation consumes through zero, then selects jump impulse and walking/dash horizontal speed without displacement'),
       (0x8187FC,40,'Active kick consumes eight-count timer before its zero update requests jump/fall without displacement'),
       (0x819978,24,'Held direction selects horizontal speed without an additional stationary turn'),
       (0x86B9E1,12,'DB86 kick and slide vectors: VX0178/VY0553/AY40; VX0100/VYFE00/AY0')]

if __name__=='__main__':
    parser=argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--rom',type=Path,required=True)
    parser.add_argument('--revision-rom',type=Path)
    args=parser.parse_args()
    if load(args.rom)[1]!='449A00631208FBCC8D58209E66D0D488674B7FB1':parser.error('--rom must be X1 USA1.0')
    if args.revision_rom and load(args.revision_rom)[1]!='C65216760BA99178100A10D98457CF11496C2097':parser.error('--revision-rom must be X1 USA Rev1')
    receipt=extract(args.rom,args.revision_rom,SPANS)
    receipt['sourceOrdering']='Preceding side contact requests slide before ordinary motion; slide starts8-update hold next tick; kick retains request speed then prepares impulse on update6, moves on7..13 and requests jump without displacement on14'
    data=fixture(142,960);data['frames']=data['frames'][120:]
    data['scope']='Native frames120..142, initialized once in the captured rising-jump state; collision cells include the wall above the initial platform'
    for name,value in [('wall-source.json',receipt),('wall-fixture.json',data)]:
        (ROOT/'docs/parity/iceless'/name).write_text(json.dumps(value,indent=2)+'\n',encoding='utf-8')
    print('Retained X1 wall source and23-state Iceless fixture.')
