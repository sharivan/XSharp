"""Retain revision-pinned Hadouken, Shoryuken and X3 saber code for their ports."""
import argparse
import hashlib
import json
from pathlib import Path

SOURCES = {
    "X1": ("ShittyDash.mmx", "449A00631208FBCC8D58209E66D0D488674B7FB1", [
        (0x81A058, 0x81A10A, "Hadouken parser: held Down, Down+forward, forward; each reload20 decimal. DEC/reset does not skip the current comparison. Final accepts fresh or released Shot. Admission: +8D/+7D/+33 zero, exact HP20h, ownership1F7E/80, action00/02/04/0A. Facing is read live from69/40."),
        (0x81900D, 0x819051, "Player action42: select4F, wait old terminal marker, select50 and allocate weapon04; AF cue only for default buster. Complete terminal returns through95CC. No projectile allocation at initial command recognition."),
        (0x81A10A, 0x81A11D, "Hadouken weapon-slot allocation: failure does not retry or roll back the player's action; success increments shot count and assigns id04."),
        (0x838DAF, 0x838EA8, "Hadouken weapon04. Native init at player integer X+/-25 and Y-3; spriteAB. Delayed motion setup then +/-0400 horizontal speed; independent impact/removal branches. Dynamic art residency, collision/damage and complete host adaptation still need review."),
        (0x86BEAC, 0x86BEB0, "Hadouken weapon contact rectangle used by its body initializer."),
        (0x86EF7D, 0x86EF9B, "Ordinary receiver03 weapon damage row. Hadouken column04 is20h; individual target resistance rows retain their own value."),
        (0x85A963, 0x85A96D, "Two Hadouken resident uploads: rawADFCE0 length100h toVRAM6200 and ADFDE0 lengthE0h to6300 (word destinations). Retained Snes9x VRAM confirms both source spans."),
        (0x8094F0, 0x809528, "Stage Select preparation clears old inventory/progress then sets D1=2/D2=0/D3=0. The route helper marks only introductory completion after this reset."),
        (0x809550, 0x80957D, "Stage Select initialization increments D3 and performs transfer waits before testing1F9B. The frame-boundary intro-completion setup is restricted to D1=2/D2=0/D3=0 or1."),
        (0x87CA86, 0x87CAC8, "Hadouken capsule stage3: five-attempt saturating counter, composite all-inventory check, flag1F7C/40 and HP20h; ordinary parts use another admission path."),
    ]),
    "X2": ("BestGame.mmx", "637079014421563283CDED6AEAA0604597B2E33C", [
        (0x08C52E, 0x08C5E7, "Shoryuken parser: held forward, Down, Down+forward. Same20-decimal reload/expiry and Shot press-or-release recognition; ownership1FB1/80 and action00/02/04/0A/14. Request action42 and set7E/01 before clearing parser7F."),
        (0x08B43A, 0x08B522, "Shoryuken action42: animations81/82/83/84; inhibit/invulnerability requests; signed X speed0661, upward speed08B3, vertical deceleration54 and horizontal deceleration4A. Once X speed changes sign it is cleared, together with horizontal acceleration. Falling uses terminal clamp and final old terminal marker clears the lock. Calls018000/008707 are graphics/presentation services, not assumed sound commands."),
        (0x00D919, 0x00D957, "Signed movement helpers subtract+1E from up-positive VY, then subtract/add+1F from VX before24-bit XY integration. Shoryuken's word4A54 is two distinct axis accelerations, not a single gravity word."),
        (0x018C34, 0x018CCC, "Weapon04 follows player while action42 and nonzero HP; native global frame parity controls damage admission and intermittent child effects. Complete collision damage semantics and effect visuals still need review."),
        (0x29930B, 0x29933C, "Shoryuken capsule stage0B: reject existing ownership, require composite inventory maskFF and HP20h. It is not an ordinary arm capsule."),
    ]),
    "X3": ("ZeroIsJegue.mmx", "B226F7EC59283B05C1E276E2F433893F45027CAC", [
        (0x04AC46, 0x04AD76, "Saber ownership is1FB2/80. Without arm upgrade, release of full charge can store saber1 in+B7; upgraded maximum charge also populates+B7. Exact buster/vehicle/character gates remain distinct."),
        (0x04AECA, 0x04AF13, "Stored saber admission: fresh Shot, +B7 nonzero, normal/buster weapon selection, no conflicting projectile/attack; clear stored saber before choosing ground5C or air5E. Wall paths use weapon request20 instead."),
        (0x0494EA, 0x04956B, "Ground action5C: uses alternate base sheets33/34, allows Jump and support loss, fires at animation marker through9CDC. A native player controller remains required; this is not a generic pickup weapon."),
        (0x049CDC, 0x049CF7, "Saber allocation helper: weapon id02, subtype selects X/Zero; consumes+B7 and restores charge palette. Retained native data is a source-boundary description, not an entity subid property."),
        (0x04A68A, 0x04A6D4, "X saber pose chooses native base sheet33/34 and arm-part sheet35; Zero uses4B. Gameplay pose and DMA residency require separate prepared assets."),
    ]),
}


def extract(root):
    games=[]
    for game,(name,sha1,ranges) in SOURCES.items():
        rom=(root/name).read_bytes()
        if hashlib.sha1(rom).hexdigest().upper()!=sha1: raise ValueError("Unsupported "+game+" revision")
        spans=[]
        for start,end,note in ranges:
            offset=(start>>16&127)*32768+(start&32767);raw=rom[offset:offset+end-start]
            if len(raw)!=end-start:raise ValueError("Truncated native source")
            spans.append(dict(address=f"{start:06X}",bytes=raw.hex().upper(),sha256=hashlib.sha256(raw).hexdigest().upper(),interpretation=note))
        games.append(dict(game=game,romSha1=sha1,source=spans))
    return dict(schema=1,scope="Static source receipts for three secret techniques. Command parsing is ported separately; complete attacks, acquisition scenes and original runtime parity are not asserted by this record.",games=games)


def hadouken_data(root):
    rom=(root/"ShittyDash.mmx").read_bytes()
    def read(a,n):
        offset=(a>>16&127)*32768+(a&32767)
        return rom[offset:offset+n]
    def num(a,n):return int.from_bytes(read(a,n),"little")
    scripts=[]
    for name,assembly,selector in [("Prepare",0,0x4F),("Release",0,0x50),("Flight",0xAB,0),("Impact",0xAB,1)]:
        table=num(0xAFA000+assembly*3,3)
        address=(table&0xFF0000)|((table+num(table+selector*2,2))&65535)
        seen={};entries=[]
        while address not in seen:
            if len(entries)>64:raise ValueError("Unbounded Hadouken script")
            seen[address]=len(entries)
            duration,flags,image=read(address,3)
            if not duration:raise ValueError("Zero Hadouken animation duration")
            entries.append(dict(address=f"{address:06X}",duration=duration,flags=flags,image=image))
            address+=3
            if flags&128:address=(address&0xFF0000)|((address+int.from_bytes(read(address,2),"little",signed=True))&65535)
        scripts.append(dict(name=name,assembly=assembly,selector=selector,entries=entries,loop=seen[address]))
    data=dict(scripts=scripts,offsetX=num(0x838DDC,2),offsetY=int.from_bytes(read(0x838DF0,2),"little",signed=True),
        speed=num(0x838E34,2),hitbox=list(read(0x86BEAC,4)))
    lines=["// Generated by tools/parity/extract_secret_techniques.py; do not edit.",
        "namespace XSharp.Engine.Players;", "", "internal static class X1HadoukenData", "{",
        "    internal readonly record struct Entry(byte Duration, byte Flags, byte Image);"]
    for script in scripts:
        lines.append("    internal static readonly Entry[] "+script["name"]+" = ["+", ".join(
            f'new({e["duration"]}, 0x{e["flags"]:02X}, {e["image"]})'for e in script["entries"])+"];")
        lines.append(f'    internal const int {script["name"]}Loop = {script["loop"]};')
    for key in ["offsetX","offsetY","speed"]:lines.append(f'    internal const int {key[0].upper()+key[1:]} = {data[key]};')
    lines += ["    internal static readonly byte[] Hitbox = ["+", ".join(map(str,data["hitbox"]))+"];","}",""]
    return data,"\n".join(lines)


def main():
    p=argparse.ArgumentParser(description=__doc__);p.add_argument("--rom-root",type=Path,default=Path("XSharp/Assets/ROMs"));p.add_argument("--check",action="store_true");a=p.parse_args()
    data=extract(a.rom_root);hadouken,code=hadouken_data(a.rom_root);data["hadouken"]=hadouken
    outputs={Path("docs/parity/secret-techniques-source.json"):json.dumps(data,indent=2)+"\n",
        Path("XSharp/Engine/Players/X1HadoukenData.g.cs"):code}
    for path,text in outputs.items():
        if a.check:
            if path.read_text(encoding="utf-8")!=text:raise ValueError("Stale technique source: "+str(path))
        else:path.write_text(text,encoding="utf-8")
    print("Verified" if a.check else "Extracted","trilogy secret-technique source")

if __name__=="__main__":main()
