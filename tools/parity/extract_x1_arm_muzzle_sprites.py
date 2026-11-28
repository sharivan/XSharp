"""Extract the six visible X1 weapon1D images from existing validated PPU data."""
import argparse
import csv
import hashlib
import json
from pathlib import Path
from extract_player_armor_pose_map import native_pixels
from extract_x3_barrier import png

SHA1="449A00631208FBCC8D58209E66D0D488674B7FB1"


def compose(rom,capture):
    if hashlib.sha1(rom).hexdigest().upper()!=SHA1:raise ValueError("Unsupported X1 ROM")
    rows=list(csv.DictReader((capture/"muzzle-poses.csv").open()));width=6*128;pixels=bytearray(width*128*4);frames=[]
    for image in range(1,7):
        row=next(r for r in rows if int(r["sheet"])==84 and int(r["image"])==image and int(r["attributes"])&64)
        indexed,assemblies,hashes=native_pixels(rom,row,capture,x1=True)
        cgram=(capture/(row["name"]+"-CGRAM.bin")).read_bytes();palette=(128+((int(row["attributes"])>>1)&7)*16)*2
        for (x,y),index in indexed.items():
            if not -63<=x<65 or not -63<=y<65:raise ValueError("Muzzle exceeds its pivot cell")
            word=int.from_bytes(cgram[palette+index*2:palette+index*2+2],"little")
            color=bytes([((word>>shift)&31)*8 for shift in(0,5,10)]+[255])
            at=((y+63)*width+(image-1)*128+x+63)*4;pixels[at:at+4]=color
        frames.append(dict(image=image,capture=row,assemblies=assemblies,ppuSha256=hashes,opaquePixels=len(indexed),paletteBytes=cgram[palette:palette+32].hex().upper()))
    output=png(width,128,pixels)
    return output,dict(schema=1,game="X1",weapon=29,romSha1=SHA1,pngSha256=hashlib.sha256(output).hexdigest().upper(),
        method="Existing precharged Gun Volt experiment; six consecutive ROM-matched sprite54 OAM images colored from captured CGRAM.",frames=frames)


def main():
    p=argparse.ArgumentParser(description=__doc__);p.add_argument("--rom",type=Path,required=True);p.add_argument("--capture",type=Path,required=True);p.add_argument("--check",action="store_true");args=p.parse_args()
    root=Path(__file__).resolve().parents[2];image,receipt=compose(args.rom.read_bytes(),args.capture)
    for path,data in [(root/"XSharp/Assets/Sprites/X/X1ArmMuzzle.png",image),
                      (root/"docs/parity/armor-poses/x1-arm-muzzle.json",(json.dumps(receipt,indent=2)+"\n").encode())]:
        if args.check:
            if path.read_bytes()!=data:raise ValueError(f"Stale muzzle asset: {path}")
        else:path.write_bytes(data)
    print("Verified"if args.check else"Extracted","six X1 arm muzzle images")


if __name__=="__main__":main()
