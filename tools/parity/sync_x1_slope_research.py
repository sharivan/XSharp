"""Synchronize a revision-pinned X1 research catalog with HunterBaseStudio."""
import argparse
import hashlib
import json
from pathlib import Path

ROOT=Path(__file__).resolve().parents[2]


def sync(studio,apply=False,catalog="slopes"):
    studio=Path(studio).resolve()
    if not (studio/'HunterBaseStudio.sln').is_file() or not (studio/'.git').exists():
        raise ValueError('Expected a HunterBaseStudio Git checkout')
    names={"slopes":"mmx1-slope-contact.json","item-drops":"mmx1-item-drops.json","axemax":"mmx1-axemax.json","basic-buster":"mmx1-basic-buster.json"}
    if catalog not in names:raise ValueError('Unrecognized research catalog')
    name=names[catalog]
    source=ROOT/'MegaEDXCore/Research'/name
    raw=source.read_bytes();data=json.loads(raw)
    if catalog=="slopes":
        if (data['schema']!='mmx1-slope-contact-research-v1' or
            data['romSha1']!='449A00631208FBCC8D58209E66D0D488674B7FB1' or
            data['secondRevisionSha1']!='C65216760BA99178100A10D98457CF11496C2097' or
            not data['retainedSpansEqualAcrossRevisions']):
            raise ValueError('Unverified X1 slope source revisions')
    elif catalog=="basic-buster":
        if data['schema']!='mmx1-basic-buster-source-v1' or data['romSha1']!='449A00631208FBCC8D58209E66D0D488674B7FB1':
            raise ValueError('Unverified ordinary X1 buster source revision')
    elif (data['schema']!=('mmx1-axemax-research-v1' if catalog=='axemax' else 'mmx1-item-drop-research-v1') or
          [v['romSha1'] for v in data['variants']]!=['449A00631208FBCC8D58209E66D0D488674B7FB1','C65216760BA99178100A10D98457CF11496C2097']):
        raise ValueError('Unverified X1 item-drop source revisions')
    target=studio/'src/HunterBaseStudio.Games.Mmx1/Research'/name
    if target.is_symlink() or not target.resolve().is_relative_to(studio):
        raise ValueError('Research target escapes the checkout or is a link')
    if apply:
        target.parent.mkdir(parents=True,exist_ok=True)
        target.write_bytes(raw)
    if not target.is_file() or target.read_bytes()!=raw:
        raise ValueError('X1 research metadata differs')
    print('MATCH '+name+' SHA256='+hashlib.sha256(raw).hexdigest().upper())


if __name__=='__main__':
    parser=argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--studio',type=Path,required=True)
    parser.add_argument('--apply',action='store_true')
    parser.add_argument('--catalog',choices=['slopes','item-drops','axemax','basic-buster'],default='slopes')
    args=parser.parse_args();sync(args.studio,args.apply,args.catalog)
