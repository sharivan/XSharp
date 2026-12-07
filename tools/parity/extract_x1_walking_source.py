"""Retain X1 walking source and the consecutive Iceless ladder/walking clip."""
import argparse
import json
from pathlib import Path
from extract_x1_ladder_source import ROOT,extract,fixture

SPANS=[(0x8182F2,41,'Idle initializes standing speed/pointers before its control checks'),
       (0x81831B,125,'Idle reads held direction, requests02/00 without moving, and uses4F only for a quick restart'),
       (0x8183A1,98,'Pre-walk initializes timer5; four0100 steps precede the stationary full-walk request'),
       (0x81840C,117,'Full walking selects0178; release/blocked/support checks precede motion'),
       (0x819576,18,'Held Left clears facing69; Right sets40; no generic extra stationary turn'),
       (0x8195CC,22,'Idle request clears state/substate; full-walk release supplies counter10 before calling it')]

if __name__=='__main__':
    parser=argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--rom',type=Path,required=True)
    parser.add_argument('--revision-rom',type=Path)
    args=parser.parse_args()
    offsets={a:5 if a<0x818500 else 10 for a,_,_ in SPANS}
    receipt=extract(args.rom,args.revision_rom,SPANS,offsets,(5,10))
    receipt['sourceOrdering']='Current held direction requests pre-walk without motion; initializer starts timer5; zero timer requests full walk without motion while retaining VX; following update initializes0178'
    for name,value in [('walking-source.json',receipt),('walking-fixture.json',fixture(80))]:
        (ROOT/'docs/parity/iceless'/name).write_text(json.dumps(value,indent=2)+'\n',encoding='utf-8')
    print('Retained X1 walking source and81-state Iceless fixture.')
