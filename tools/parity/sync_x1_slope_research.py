"""Synchronize the single revision-pinned X1 slope catalog with HunterBaseStudio."""
import argparse
import hashlib
import json
from pathlib import Path

ROOT=Path(__file__).resolve().parents[2]


def sync(studio,apply=False):
    studio=Path(studio).resolve()
    if not (studio/'HunterBaseStudio.sln').is_file() or not (studio/'.git').exists():
        raise ValueError('Expected a HunterBaseStudio Git checkout')
    source=ROOT/'MegaEDXCore/Research/mmx1-slope-contact.json'
    raw=source.read_bytes();data=json.loads(raw)
    if (data['schema']!='mmx1-slope-contact-research-v1' or
        data['romSha1']!='449A00631208FBCC8D58209E66D0D488674B7FB1' or
        data['secondRevisionSha1']!='C65216760BA99178100A10D98457CF11496C2097' or
        not data['retainedSpansEqualAcrossRevisions']):
        raise ValueError('Unverified X1 slope source revisions')
    target=studio/'src/HunterBaseStudio.Games.Mmx1/Research/mmx1-slope-contact.json'
    if target.is_symlink() or not target.resolve().is_relative_to(studio):
        raise ValueError('Research target escapes the checkout or is a link')
    if apply:
        target.parent.mkdir(parents=True,exist_ok=True)
        target.write_bytes(raw)
    if not target.is_file() or target.read_bytes()!=raw:
        raise ValueError('X1 slope research metadata differs')
    print('MATCH mmx1-slope-contact.json SHA256='+hashlib.sha256(raw).hexdigest().upper())


if __name__=='__main__':
    parser=argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--studio',type=Path,required=True)
    parser.add_argument('--apply',action='store_true')
    args=parser.parse_args();sync(args.studio,args.apply)
