"""Compose ten original Item Tracer images from labelled ROM/OAM/CGRAM/VRAM."""
import argparse
import csv
import hashlib
import json
from pathlib import Path
from extract_player_armor_pose_map import native_pixels
from extract_x3_barrier import png

def main():
    p=argparse.ArgumentParser(description=__doc__);p.add_argument('--rom',type=Path,required=True);p.add_argument('--capture',type=Path,required=True);p.add_argument('--check',action='store_true');args=p.parse_args()
    rom=args.rom.read_bytes()
    if hashlib.sha1(rom).hexdigest().upper()!='637079014421563283CDED6AEAA0604597B2E33C':raise ValueError('Unsupported X2 ROM')
    rows=list(csv.DictReader((args.capture/'item-tracer-poses.csv').open()));width=10*64;pixels=bytearray(width*64*4);frames=[]
    for image in range(10):
        row=next(r for r in rows if int(r['sheet'])==147 and int(r['image'])==image)
        indexed,assemblies,hashes=native_pixels(rom,row,args.capture)
        cgram=(args.capture/(row['name']+'-CGRAM.bin')).read_bytes();palette=(128+((int(row['attributes'])>>1)&7)*16)*2
        for (x,y),index in indexed.items():
            if not -31<=x<33 or not -31<=y<33:raise ValueError('Tracer exceeds pivot cell')
            word=int.from_bytes(cgram[palette+index*2:palette+index*2+2],'little')
            color=bytes([((word>>s)&31)*8 for s in(0,5,10)]+[255])
            at=((y+31)*width+image*64+x+31)*4;pixels[at:at+4]=color
        frames.append(dict(image=image,capture=row,assemblies=assemblies,ppuSha256=hashes,opaquePixels=len(indexed),paletteBytes=cgram[palette:palette+32].hex().upper()))
    output=png(width,64,pixels)
    receipt=dict(schema=1,game='X2',weapon=2,sheet=147,pngSha256=hashlib.sha256(output).hexdigest().upper(),frames=frames)
    root=Path(__file__).resolve().parents[2]
    for path,data in [(root/'XSharp/Assets/Sprites/X/X2ItemTracer.png',output),(root/'docs/parity/armor-poses/x2-item-tracer.json',(json.dumps(receipt,indent=2)+'\n').encode())]:
        if args.check:
            if path.read_bytes()!=data:raise ValueError(f'Stale asset: {path}')
        else:path.write_bytes(data)
    print('Verified'if args.check else'Extracted','ten X2 Item Tracer images')

if __name__=='__main__':main()
