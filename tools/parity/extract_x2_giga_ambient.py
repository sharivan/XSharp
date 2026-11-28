"""Export the nine Giga small-actor images from labelled native OAM/VRAM."""
import argparse
import csv
import hashlib
import json
from pathlib import Path
from extract_player_armor_pose_map import native_pixels, REVISIONS
from extract_x3_barrier import png


def extract(rom, capture):
    if hashlib.sha1(rom).hexdigest().upper()!=REVISIONS['X2']:raise ValueError('Unsupported X2 revision')
    rows=list(csv.DictReader((capture/'giga-ambient-poses.csv').open()))
    if sorted(int(row['image']) for row in rows)!=list(range(9)):raise ValueError('Expected each of nine native images once')
    size=256;pivot=128;width=9*size;rgba=bytearray(width*size*4);frames=[]
    for row in sorted(rows,key=lambda row:int(row['image'])):
        if int(row['attributes'])!=0x36 or int(row['sheet'])!=0x83:raise ValueError('Expected unmirrored native sheet83/palette3')
        pixels,assemblies,hashes=native_pixels(rom,row,capture)
        cgram=(capture/(row['name']+'-CGRAM.bin')).read_bytes();palette=cgram[352:384];image=int(row['image'])
        for (x,y),index in pixels.items():
            if not(-pivot<=x<size-pivot and -pivot<=y<size-pivot):raise ValueError('Effect exceeds its native canvas')
            word=int.from_bytes(palette[index*2:index*2+2],'little')
            at=((y+pivot)*width+image*size+x+pivot)*4
            rgba[at:at+4]=bytes([((word>>shift)&31)*8 for shift in (0,5,10)]+[255])
        frames.append(dict(image=image,capture=row,assemblies=assemblies,ppuSha256=hashes,palette=palette.hex().upper(),opaquePixels=len(pixels)))
    encoded=png(width,size,rgba)
    receipt=dict(schema=1,game='X2',romSha1=REVISIONS['X2'],atlasSha256=hashlib.sha256(encoded).hexdigest(),
        method='Each ROM sheet83 assembly is validated against consecutive native OAM before VRAM/CGRAM composition.',frames=frames)
    return encoded,(json.dumps(receipt,indent=2)+'\n').encode()


def main():
    p=argparse.ArgumentParser(description=__doc__);p.add_argument('--rom',type=Path,required=True);p.add_argument('--capture',type=Path,required=True);p.add_argument('--check',action='store_true');a=p.parse_args()
    root=Path(__file__).resolve().parents[2];image,receipt=extract(a.rom.read_bytes(),a.capture)
    for path,data in [(root/'XSharp/Assets/Sprites/X/X2GigaAmbient.png',image),(root/'docs/parity/armor-poses/x2-giga-ambient.json',receipt)]:
        if a.check:
            if path.read_bytes()!=data:raise ValueError('Stale output: '+str(path))
        else:path.write_bytes(data)
    print('Verified' if a.check else 'Extracted','nine native Giga small-actor images')


if __name__=='__main__':main()
