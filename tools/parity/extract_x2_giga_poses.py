"""Export exact indexed X2 Giga poses, validating ROM assemblies against native OAM.

Use a normal no-helmet capture and a --giga-pose-armor 15 capture. The
PNG uses Player.PALETTE's index encoding, not the temporary attack flash colors.
No background/screenshot pixels or guessed authored-atlas crops are used.
"""
import argparse
import csv
import hashlib
import json
from pathlib import Path

from extract_player_armor_pose_map import load_atlas, native_pixels, REVISIONS
from extract_x3_barrier import png


def extract(repo, rom, base_capture, equipped_capture):
    if hashlib.sha1(rom).hexdigest().upper() != REVISIONS["X2"]:
        raise ValueError("Unsupported X2 revision")
    rows = []
    for folder, base in ((base_capture, True), (equipped_capture, False)):
        for row in csv.DictReader((folder / "giga-poses.csv").open()):
            if base and int(row['sheet']) != 0:
                raise ValueError("Base capture must use the original no-helmet sheet0")
            row = dict(row)
            role = 'blue' if base else {24:'helmet',93:'arms',94:'body',95:'legs'}.get(int(row['sheet']))
            if role is None:
                raise ValueError("Unexpected equipped assembly")
            rows.append((folder, role, row))
    roles = ['blue','helmet','arms','legs','body']
    width, height = 5 * 64, 5 * 64
    rgba = bytearray(width * height * 4)
    palette = {index:bytes(color) for color,index in load_atlas(repo)[3].items()}
    palette[0] = bytes(4)
    frames = []
    seen = set()
    for folder,role,row in rows:
        image = int(row['image'])
        if not 99 <= image <= 103 or (role,image) in seen:
            raise ValueError("Duplicate or invalid Giga image")
        seen.add((role,image))
        pixels, assemblies, hashes = native_pixels(rom,row,folder)
        left, top = (image - 99) * 64, roles.index(role) * 64
        # OAM is already mirrored into the observed right-facing pose. Keep
        # the same pivot for every layer, including fully transparent regions.
        for (x,y),index in pixels.items():
            if not (-32 <= x < 32 and -32 <= y < 32):
                raise ValueError("Native assembly exceeds the 64px canvas")
            at = ((top+y+32)*width+left+x+32)*4
            rgba[at:at+4] = palette[index]
        frames.append(dict(role=role,image=image,capture=row,assemblies=assemblies,
            ppuSha256=hashes,sourceBox=[left,top,64,64],pivot=[32,32],opaquePixels=len(pixels)))
    if len(seen)!=25:
        raise ValueError("Expected five complete base/helmet/arm/leg/body pose sets")
    encoded=png(width,height,rgba)
    receipt=dict(schema=1,game='X2',romSha1=REVISIONS['X2'],
        method='ROM assemblies validated as consecutive native OAM draws; indexed VRAM pixels encoded in Player.PALETTE.',
        atlasSha256=hashlib.sha256(encoded).hexdigest(),frames=frames)
    return encoded, json.dumps(receipt,indent=2)+'\n'


def main():
    p=argparse.ArgumentParser(description=__doc__)
    p.add_argument('--rom',type=Path,required=True)
    p.add_argument('--base-capture',type=Path,required=True)
    p.add_argument('--equipped-capture',type=Path,required=True)
    p.add_argument('--check',action='store_true')
    args=p.parse_args();repo=Path(__file__).resolve().parents[2]
    encoded,receipt=extract(repo,args.rom.read_bytes(),args.base_capture,args.equipped_capture)
    outputs=[(repo/'XSharp/Assets/Sprites/X/X2GigaCrush.png',encoded),
             (repo/'docs/parity/armor-poses/x2-giga-crush-extracted.json',receipt.encode())]
    for path,data in outputs:
        if args.check:
            if path.read_bytes()!=data:raise ValueError('Stale output: '+str(path))
        else:path.write_bytes(data)
    print('Verified' if args.check else 'Extracted','25 exact Giga pose layers')


if __name__=='__main__':main()
