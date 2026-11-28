"""Extract X2 USA Giga Crush source ranges and byte-indexed lookup window."""
import argparse
import hashlib
import json
from pathlib import Path

SHA1="637079014421563283CDED6AEAA0604597B2E33C"
SPANS=[(0x089E21,0x08A1B6,"Player state58 phases, ascent, presentation clocks, freeze/restore and fall exit."),
 (0x08A1B6,0x08A5DC,"Attack allocation, RNG ambient pairs, integer circle/window raster and saved PPU/DMA state."),
 (0x019C7A,0x019CCF,"Weapon0F: initialize at integer camera center, 120 updates, alternating damage flag, delayed cleanup."),
 (0x08D979,0x08D9CF,"Body04 mitigation; only attacker DP>=1318 (projectile pool) charges energy. Enemy bodies below1318 do not charge it. Per-projectile byte ID indexes B0E6; saturation requests sound18."),
 (0x08B888,0x08B92E,"Indexed ammo/cost and Giga full1C00 admission; generic cost halving with helmet/body05 still empties Giga's oversized3800 cost."),
 (0x00D0A0,0x00D107,"Nine-slot weapon dispatcher and its freeze counters; delayed initialization is distinct from allocation."),
 (0x00DB02,0x00DB1B,"Reserve a free weapon slot before the ammo admission helper; allocation failure must not spend energy."),
 (0x01832A,0x01844B,"Small actor00: four mirrored Player-following flares, marker-driven retirement, and subtype80..82 accelerating random stars."),
 (0x00D107,0x00D14D,"Twelve small slots B48..CA8; header bit80 keeps Giga flares/stars updating during the dispatcher freeze."),
 (0x00D834,0x00D884,"Wide/narrow small-effect culling and previous-frame draw admission."),
 (0x00D957,0x00D974,"Vertical acceleration before signed24-bit XY motion for Giga stars."),
 (0x08CB42,0x08CB5C,"Shared original RNG seed09D6; one call selects each star subtype, two more initialize its screen-relative position."),
 (0x06B041,0x06B045,"Random low2-bit star subtype lookup80/81/82/82."),
 (0x06B586,0x06B598,"Four flare flip attributes, four signed XY offsets and three initial star upward speeds."),
 (0x06AFFA,0x06B041,"Three HDMA window configurations and five indirect/direct window tables."),
 (0x0880FF,0x08812D,"PPU shadow mapping: C5/C6 -> W12SEL/W34SEL; C8 -> WOBJSEL; C9/CA -> CGWSEL/CGADSUB; CB/CC/CD -> fixed RGB."),
 (0x00F27D,0x00F294,"Stage inventory initialization: body04 owns resource1FCB with flag40 and empty fractional energy."),
 (0x01D2B0,0x01D2E0,"Ammo pickup rejects selected index zero or >=12h, which includes Giga; it tries the ordinary autofill path instead."),
 (0x01D31A,0x01D356,"Ordinary ammo refill adds0100 raw units per four-update tick, retaining fractions."),
 (0x01D397,0x01D3ED,"Autofill visits owned weapon indices02..10h and excludes Giga index12h."),
 (0x06B7CE,0x06B7D2,"Giga weapon0F collision box: zero offset, half width/height127."),
 (0x06F40A,0x06F430,"Common damage row: Giga weapon column0F; other receivers choose their own native row.")]

def extract(rom):
    if hashlib.sha1(rom).hexdigest().upper()!=SHA1:raise ValueError("Unsupported X2 revision")
    def read(a,n):
        p=(a>>16&127)*32768+(a&32767);b=rom[p:p+n]
        if len(b)!=n:raise ValueError("Truncated source")
        return b
    # The instruction masks its index to a byte, so retain the entire reachable
    # ROM window. This does not identify every following word as a semantic
    # projectile entry; unused IDs can index adjacent native data.
    window=read(0x06B0E6,512)
    def overflow(end):
        values=[]
        for count in range(1,257):
            value=read(end-count,1)[0];values.append(value)
            if value==0:return values
        raise ValueError('Window overflow has no reviewed terminating zero')
    table=int.from_bytes(read(0x2FA000+0x83*3,3),'little');animations=[]
    for selector in range(5):
        address=(table&0xFF0000)|((table+int.from_bytes(read(table+selector*2,2),'little'))&65535)
        first=address;seen={};entries=[]
        while address not in seen:
            if len(entries)>128:raise ValueError('Ambient animation budget exceeded')
            seen[address]=len(entries);entry=list(read(address,3));entries.append(entry);address+=3
            if entry[1]&128:address=(address&0xFF0000)|((address+int.from_bytes(read(address,2),'little',signed=True))&65535)
        animations.append(dict(selector=selector,address=first,entries=entries,loop=seen[address]))
    return dict(schema=1,romSha1=SHA1,scope="Static code and CPU-update protocol; runtime host/presentation integration is separate.",
        chargeLookupAddress="06B0E6",chargeLookupWindow=window.hex().upper(),
        ambientAnimations=animations,ambientSubtypes=list(read(0x06B041,4)),
        flareAttributes=list(read(0x06B586,4)),flareOffsets=list(read(0x06B58A,8)),
        starSpeeds=[int.from_bytes(read(0x06B592+i*2,2),'little') for i in range(3)],
        windowConfigs=list(read(0x06AFFA,21)),windowTables=list(read(0x06B00F,50)),
        windowOverflowOuter=overflow(0x80BA00),windowOverflowInner=overflow(0x80CC40),
        commonDamage=read(0x06F40A+15,1)[0],
        source=[dict(address=f"{a:06X}",bytes=read(a,b-a).hex().upper(),interpretation=note) for a,b,note in SPANS])

def main():
    p=argparse.ArgumentParser(description=__doc__);p.add_argument('--rom',type=Path,required=True);p.add_argument('--check',action='store_true');a=p.parse_args()
    d=extract(a.rom.read_bytes());window=bytes.fromhex(d['chargeLookupWindow'])
    code='// Generated by tools/parity/extract_x2_giga_crush.py; do not edit.\nnamespace XSharp.Gameplay.X2;\ninternal static class X2GigaCrushData\n{\n'
    code+='    internal static readonly ushort[] Charge = ['+', '.join(str(int.from_bytes(window[i:i+2],'little')) for i in range(0,512,2))+'];\n'
    code+=f"    internal const byte CommonDamage = {d['commonDamage']};\n"
    code+='    internal static NativeAnimationScript AmbientAnimation(byte selector) => selector switch\n    {\n'
    for anim in d['ambientAnimations']:
        entries=', '.join(f'new({t}, {f}, {i})' for t,f,i in anim['entries'])
        code+=f"        {anim['selector']} => new(0x{anim['address']&65535:04X}, [{entries}], {anim['loop']}),\n"
    code+='        _ => throw new System.ArgumentOutOfRangeException(nameof(selector))\n    };\n'
    for name,key,kind in [('AmbientSubtypes','ambientSubtypes','byte'),('FlareAttributes','flareAttributes','byte'),('FlareOffsets','flareOffsets','byte'),('StarSpeeds','starSpeeds','short'),('WindowConfigs','windowConfigs','byte'),('WindowTables','windowTables','byte')]:
        code+=f"    internal static readonly {kind}[] {name} = [{', '.join(map(str,d[key]))}];\n"
    for name,key in [('WindowOverflowOuter','windowOverflowOuter'),('WindowOverflowInner','windowOverflowInner')]:
        code+=f"    internal static readonly byte[] {name} = [{', '.join(map(str,d[key]))}];\n"
    code+='}\n'
    for path,text in [(Path('docs/parity/x2-giga-crush-source.json'),json.dumps(d,indent=2)+'\n'),(Path('XSharpShared/Engine/Players/X2/X2GigaCrushData.g.cs'),code)]:
        if a.check:
            if path.read_text()!=text:raise ValueError('Stale output: '+str(path))
        else:path.write_text(text)
    print('Verified' if a.check else 'Extracted','X2 Giga Crush source')

if __name__=='__main__':main()
