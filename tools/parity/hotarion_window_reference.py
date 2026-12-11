"""Isolated execution of X1's actual87:A7F6 rasterizer for offline regression fixtures.

Only its used 65816 instructions are implemented. Unknown opcodes fail. This is
not a SNES emulator and supplies no scheduler, PPU behavior or game services.
"""
import argparse
import base64
import json
from pathlib import Path
from extract_x1_hotarion_source import ROOT, SHA1, extract


def execute(data, state):
    extract(data)  # Pinned revision/header validation before reading instructions.
    if len(data)%32768==512:data=data[512:]
    ram=bytearray(0x20000);a=x=y=0;pc=0x87A7F6;m=ix=True;c=z=n=False
    def rb(addr):
        if addr<0x20000:return ram[addr]
        if addr>>16==0x7F:return ram[0x10000+(addr&65535)]
        o=((addr>>16)&127)*32768+(addr&32767);return data[o]
    def wb(addr,v):
        if addr>>16==0x7F:addr=0x10000+(addr&65535)
        if not 0<=addr<len(ram):raise ValueError(f'Unexpected write {addr:06X}')
        ram[addr]=v&255
    def read(addr,small):return rb(addr) if small else rb(addr)|(rb(addr+1)<<8)
    def write(addr,v,small):
        wb(addr,v)
        if not small:wb(addr+1,v>>8)
    for off,value in state.items():write(0x1000+int(off),value,int(off) not in (0x34,0x36))
    ram[2]=state[0x3B]
    def fetch(size):
        nonlocal pc
        v=sum(rb(pc+i)<<(i*8) for i in range(size));pc+=size;return v
    def flags(v,small):
        nonlocal z,n
        v&=255 if small else 65535;z=v==0;n=bool(v&(128 if small else 32768))
    def load(v):
        nonlocal a
        a=(a&0xFF00|v&255) if m else v&65535;flags(a,m)
    for _ in range(15000):
        at=pc;op=fetch(1);mask=255 if m else 65535
        if op==0x60:break
        if op in (0xC2,0xE2):
            bits=fetch(1)
            if bits&0x20:m=op==0xE2
            if bits&0x10:
                ix=op==0xE2
                if ix:x&=255;y&=255
        elif op==0xA0:y=fetch(1 if ix else 2);flags(y,ix)
        elif op==0xA2:x=fetch(1 if ix else 2);flags(x,ix)
        elif op==0xA9:load(fetch(1 if m else 2))
        elif op==0xA5:load(read(0x1000+fetch(1),m))
        elif op==0xB9:load(read(0x860000|((fetch(2)+y)&65535),m))
        elif op==0x85:write(0x1000+fetch(1),a,m)
        elif op==0x9F:write(fetch(3)+x,a,m)
        elif op in (0xC6,0xCE,0xE6):
            addr=fetch(2) if op==0xCE else 0x1000+fetch(1);v=(read(addr,m)+(1 if op==0xE6 else -1))&mask;write(addr,v,m);flags(v,m)
        elif op in (0xE8,0xC8):
            if op==0xE8:x=(x+1)&(255 if ix else 65535);flags(x,ix)
            else:y=(y+1)&(255 if ix else 65535);flags(y,ix)
        elif op in (0xE4,0xE0):
            v=read(0x1000+fetch(1),ix) if op==0xE4 else fetch(1 if ix else 2);c=x>=v;flags(x-v,ix)
        elif op==0xC9:
            v=fetch(1 if m else 2);c=(a&mask)>=v;flags((a&mask)-v,m)
        elif op in (0x65,0xE5,0xE9):
            v=fetch(1 if m else 2) if op==0xE9 else read(0x1000+fetch(1),m);value=(a&mask)+(v if op==0x65 else v^mask)+int(c);c=value>mask;load(value&mask)
        elif op==0x18:c=False
        elif op==0x38:c=True
        elif op in (0xD0,0xF0,0x90,0x10,0x30):
            delta=fetch(1);take={0xD0:not z,0xF0:z,0x90:not c,0x10:not n,0x30:n}[op]
            if take:pc+=(delta if delta<128 else delta-256)
        elif op==0x4C:pc=0x870000|fetch(2)
        else:raise ValueError(f'Unsupported opcode {op:02X} at{at:06X}')
    else:raise ValueError('Native rasterizer did not return')
    return dict(left=base64.b64encode(ram[0x1D000:0x1D000+234]).decode(),
                right=base64.b64encode(ram[0x1D0FF:0x1D0FF+234]).decode(),
                radius=ram[0x103E],clipped=ram[0x1038])

def fixtures(data):
    rows=[]
    for right in (False,True):
        for top in (-100,-24,0,76,224,276):
            for closing in (False,True):
                clipped=(255-(top&255)+1)&255 if top<0 else 0
                state={0x34:128,0x36:top&65535,0x38:clipped,0x39:int(top<0),0x3B:19 if closing else 49,0x3E:0 if closing else 12,0x1F:48 if closing else 0,0x03:int(closing),0x0B:int(right)}
                rows.append(dict(rightFacing=right,top=top,closing=closing,state={str(k):v for k,v in state.items()},**execute(data,state)))
    return dict(romSha1=SHA1,entry='87A7F6',scope='Actual opcode execution of the isolated window rasterizer; controlled scratch contexts, not full-game PPU or activation parity.',cases=rows)

if __name__=='__main__':
    p=argparse.ArgumentParser(description=__doc__);p.add_argument('--rom',type=Path,required=True);p.add_argument('--check',action='store_true');a=p.parse_args()
    text=json.dumps(fixtures(a.rom.read_bytes()),indent=2)+'\n';path=ROOT/'docs/enemies/native/hotarion-window-fixtures.json'
    if a.check:
        if path.read_text(encoding='utf-8-sig')!=text:raise ValueError('Stale window fixture')
    else:path.write_text(text,encoding='utf-8')
    print('Verified native Hotarion window fixtures' if a.check else 'Generated native Hotarion window fixtures')
