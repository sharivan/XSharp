"""Retain revision-pinned Hadouken, Shoryuken and X3 saber code for their ports."""
import argparse
import hashlib
import json
from pathlib import Path

SOURCES = {
    "X1": ("ShittyDash.mmx", "449A00631208FBCC8D58209E66D0D488674B7FB1", [
        (0x81A058, 0x81A10A, "Hadouken parser: held Down, Down+forward, forward; each reload20 decimal. DEC/reset does not skip the current comparison. Final accepts fresh or released Shot. Admission: +8D/+7D/+33 zero, exact HP20h, ownership1F7E/80, action00/02/04/0A. Facing is read live from69/40."),
        (0x8182A1, 0x8182B9, "X1 player dispatch: accepted action0A enters85F6 landing, not an airborne jump. The ordinary jump is06 at8481 and is excluded by Hadouken admission."),
        (0x8185F6, 0x81861F, "Action0A initializes the four-update landing phase, selects landing animation7 and requests landing sound07."),
        (0x81900D, 0x819051, "Player action42: select4F, wait old terminal marker, select50 and allocate weapon04; AF cue only for default buster. Complete terminal returns through95CC. No projectile allocation at initial command recognition."),
        (0x8195CC, 0x8195D7, "Hadouken completion requests idle00/substate00 and clears55/2F, retaining velocity on this update."),
        (0x8182F2, 0x81831B, "Following idle entry resets retained horizontal speed to0178 and initializes motion before selecting the normal pose. Input handling resumes after that initialization."),
        (0x81992A, 0x819950, "Motion initialization reads state00's zero horizontal/upward speeds and gravity40 from86:B9B1; source facing determines horizontal sign."),
        (0x86B9B1, 0x86B9B6, "Idle motion data: zero horizontal/upward velocity, gravity40."),
        (0x81A10A, 0x81A11D, "Hadouken weapon-slot allocation: failure does not retry or roll back the player's action; success increments shot count and assigns id04."),
        (0x838DAF, 0x838EA8, "Hadouken weapon04. Native init at player integer X+/-25 and Y-3; spriteAB. Delayed motion setup then +/-0400 horizontal speed; independent impact/removal branches. Dynamic art residency, collision/damage and complete host adaptation still need review."),
        (0x86BEAC, 0x86BEB0, "Hadouken weapon contact rectangle used by its body initializer."),
        (0x86EF7D, 0x86EF9B, "Ordinary receiver03 weapon damage row. Hadouken column04 is20h; individual target resistance rows retain their own value."),
        (0x85A963, 0x85A96D, "Two Hadouken resident uploads: rawADFCE0 length100h toVRAM6200 and ADFDE0 lengthE0h to6300 (word destinations). Retained Snes9x VRAM confirms both source spans."),
        (0x8094F0, 0x809528, "Stage Select preparation clears old inventory/progress then sets D1=2/D2=0/D3=0. The route helper marks only introductory completion after this reset."),
        (0x809550, 0x80957D, "Stage Select initialization increments D3 and performs transfer waits before testing1F9B. The frame-boundary intro-completion setup is restricted to D1=2/D2=0/D3=0 or1."),
        (0x87CA86, 0x87CAC8, "Hadouken capsule stage3: five-attempt saturating counter, composite all-inventory check, flag1F7C/40 and HP20h; ordinary parts use another admission path."),
        (0x80F26F, 0x80F296, "Password inventory reconstruction identifies1F9C as the eight heart flags: popcount*2+10h becomes capacity1F9A. The next packed boss-completion byte equalFF sets1F7C/40. Thus Hadouken's1F99 AND1F9C tests armor/reserves and hearts, with boss completion checked independently."),
        (0x87D099, 0x87D0F1, "Acquisition overlay actor4E advances animation, then flag40 commits the armor ownership bit and dispatches its part handler. For arms on stage3, D0D2 sets Hadouken ownership1F7E/80 instead of initializing the ordinary arm upgrade animation. This is not Dr. Light's hologram actor5C."),
    ]),
    "X2": ("BestGame.mmx", "637079014421563283CDED6AEAA0604597B2E33C", [
        (0x08C52E, 0x08C5E7, "Shoryuken parser: held forward, Down, Down+forward. Same20-decimal reload/expiry and Shot press-or-release recognition; ownership1FB1/80 and action00/02/04/0A/14. Request action42 and set7E/01 before clearing parser7F."),
        (0x089634, 0x08964A, "X2 player dispatch: action0A enters9979 landing; extra accepted14 enters9C70 ground dash. Wall slide12 and airborne06/08 are not accepted."),
        (0x089979, 0x08999B, "Landing action0A selects animation7, four-update timer and sound09."),
        (0x089C70, 0x089CA2, "Ground dash action14 initializes the native dash speed0375 and animation13; this is not wall state12."),
        (0x08B43A, 0x08B522, "Shoryuken action42: animations81/82/83/84; inhibit/invulnerability requests; signed X speed0661, upward speed08B3, vertical deceleration54 and horizontal deceleration4A. Once X speed changes sign it is cleared, together with horizontal acceleration. Falling uses terminal clamp and final old terminal marker clears the lock. Calls018000/008707 are graphics/presentation services, not assumed sound commands."),
        (0x00D919, 0x00D957, "Signed movement helpers subtract+1E from up-positive VY, then subtract/add+1F from VX before24-bit XY integration. Shoryuken's word4A54 is two distinct axis accelerations, not a single gravity word."),
        (0x018C34, 0x018CCC, "Weapon04 follows player while action42, nonzero HP and up-positive VY nonnegative. 09F5 is player+1D, the velocity high byte, not animation flags. Native global frame parity controls damage admission and intermittent child effects. Counts +7D charged ownership until delayed cleanup."),
        (0x018CCC, 0x018D1C, "Small actor09:32-update lifetime tied to player+A5/10; initialize opposite horizontal velocity -(0100+RNG.low), zero vertical velocity, gravity08 and RNG-selected static image3/4. Two RNG draws only on successful allocation; no animation advance in subsequent updates."),
        (0x06967E, 0x069680, "Graphics service008707/Y1A indexes DB06 table9664 and points to976F; this bank is part of the source context."),
        (0x06976F, 0x06977F, "Raw flame uploads:0140 bytes from2C:BBE0 toVRAM6280,0100 from2C:BD20 to6380; FFFF terminator."),
        (0x29930B, 0x29933C, "Shoryuken capsule stage0B: reject existing ownership, require composite inventory maskFF and HP20h. It is not an ordinary arm capsule."),
        (0x29D721, 0x29D7E4, "Capsule reward lookup: stage0B falls back to index4/mask02 if HP is not20h. The preceding full-inventory test guarantees that arm bit is already owned, so this fallback rejects too."),
    ]),
    "X3": ("ZeroIsJegue.mmx", "B226F7EC59283B05C1E276E2F433893F45027CAC", [
        (0x04AC46, 0x04AD76, "Saber ownership is1FB2/80. Without arm upgrade, release of full charge can store saber1 in+B7; upgraded maximum charge also populates+B7. Exact buster/vehicle/character gates remain distinct."),
        (0x04AECA, 0x04AF13, "Stored saber admission: fresh Shot, +B7 nonzero, normal/buster weapon selection, no conflicting projectile/attack; clear stored saber before choosing ground5C or air5E. Wall paths use weapon request20 instead."),
        (0x0494EA, 0x04956B, "Ground action5C: entry falls through to the ground handler. Fresh Jump OR lost support with buster selection reaches9539 and9871, requesting upward0553 even without a Jump edge. Air entry defers its first motion; held Jump is checked there, creating the wider Saber Neon window."),
        (0x049CDC, 0x049CF7, "Saber allocation helper: weapon id02, subtype selects X/Zero; consumes+B7 and restores charge palette. Retained native data is a source-boundary description, not an entity subid property."),
        (0x04A68A, 0x04A6D4, "X saber pose chooses native base sheet33/34 and arm-part sheet35; Zero uses4B. Gameplay pose and DMA residency require separate prepared assets."),
        (0x049B2F, 0x049C31, "Air saber action5E: initialization selects33/34 and selector0E+resume phase, sets grounded/air sword-family offset1F44=7. Landing resumes ground5C at old animation low nibble. Air control supports variable jump, ceiling cancellation and normal horizontal control before advancing its own script."),
        (0x04AD88, 0x04ADAC, "Second stored buster consumption keeps the existing palette clock when+B7 is nonzero. Consuming the saber itself usesAD9C and clears the palette clock independently."),
        (0x04AEBD, 0x04AF13, "Full saber admission entry: X requires1FB2/80; reject AC/20 held latch, pending second shot8F or request59, input lock6E, absent fresh Shot edge, absentB7 or non-buster selection. Charged/attack locks7D/AA setAC/20 without consumingB7. Ground5C/air5E; wall/ladder classify as request20 throughADEB, resolved by deferred ground action."),
        (0x04A363, 0x04A371, "Shot request20 is consumed without allocating a normal projectile; sets deferred actionB8=8."),
        (0x04A600, 0x04A618, "Deferred B8 subtracts2 and indexes the A60E jump table. Value8 selects fourth wordA881, the ground saber5C request, not an in-place melee entity."),
        (0x04AF13, 0x04AF67, "Saber blink uses palette program08/0A from resource13A, independent of the stored buster's04/0C programs. Stored-ready voice07 requires level1, no first stock, some second stock or B7, nonzero HP and global low nibble zero."),
        (0x0184E0, 0x01851D, "Native charge-particle actor retires for common charge phase0C, even though the stored saber palette still blinks. It also rejects Hyper Charge weapon12 and dead players."),
        (0x018CC2, 0x018E3A, "Weapon02 melee saber: sprite4F for X; voice46 on normal-player initialization; tracks ground5C/air5E and integer player position. Old terminal marker with remaining1 retires before draw. Script flag10 disables damage; low nibble selects one of four ground/air rectangles. With arms, a changed old flag40 allocates beam04 at X+/-32; allocation failure does not retry the same marker."),
        (0x018E3A, 0x018FA2, "Beam04: raw/resident sprite4F, script0E, VX+/-0800 and boxB85F. Surviving receiver routine08 converts to weapon05 attached feedback with fourteen-update wait and four terminal cycles; lethal routine06 resumes flight. Reflection routine04 retires/spawns shared actor10/type02 using upload24."),
        (0x04CF38, 0x04CFA3, "Positive receiver damage: surviving contact requests weapon routine08, lethal contact routine06. For beam04 a surviving target copies next-column05 damage to receiver33, sets its hurt timer30=44 and binds the weapon target38. Thus attachment is not restricted to a special negative-entry receiver."),
        (0x02DE04, 0x02DE3B, "Common hurt receiver for beam04: HP bit40 subtracts stored33 damage independently of the ordinary hurt countdown, clears that bit by storing low-six-bit HP, and resets countdown to20. Attached effect terminalC0 requests that bit; its fourth terminal clears damage33 before receiver update, so only the first three cycles subtract stored damage."),
        (0x06B817, 0x06B837, "Four four-byte melee rectangles for ground and air. Native dx is mirrored when facing right; dy remains signed."),
        (0x06B85F, 0x06B867, "Beam rectangle and melee raw-upload table pointers. Melee/beam use05:E5EE; Zero uses another table."),
        (0x06B26C, 0x06B26E, "Player saber raw-upload table05:D334. Base33, helmet34, arm35, body36 and leg37 OAM assemblies have matching alternate saber poses."),
        (0x04ADEB, 0x04AE38, "Release classifiers: ground00/02/04/0A/14/20, horizontal air dash54/56 and upward68/6A clear overflow; wall10/12 set overflow. Air06/08/24/26/28/2A useAE1F. Both dash families therefore request ground saber5C viaAF07/A881 before the support-loss jump."),
        (0x049871, 0x049885, "Ground saber transition helper writes2F=08, vertical acceleration1E=40, upward speed1C=0553, thenB905 resets retained horizontal speed5C=0178."),
        (0x04A873, 0x04A89D, "Deferred state request helpers. A881 requests ground saber5C; A896 requests air saber5E. Each tail-callsB900, preserving existing velocity."),
        (0x04B900, 0x04B90F, "B900 writes action and clears its substate without changing velocity. B905 writes retained horizontal speed0178 independently."),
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
    shoryuken,shoryuken_code=shoryuken_data(a.rom_root);data["shoryuken"]=shoryuken
    saber,saber_code=saber_data(a.rom_root);data["saber"]=saber
    outputs={Path("docs/parity/secret-techniques-source.json"):json.dumps(data,indent=2)+"\n",
        Path("XSharp/Engine/Players/X1HadoukenData.g.cs"):code,
        Path("XSharp/Engine/Players/X2ShoryukenData.g.cs"):shoryuken_code,
        Path("XSharp/Engine/Players/X3SaberData.g.cs"):saber_code}
    for path,text in outputs.items():
        if a.check:
            if path.read_text(encoding="utf-8")!=text:raise ValueError("Stale technique source: "+str(path))
        else:path.write_text(text,encoding="utf-8")
    print("Verified" if a.check else "Extracted","trilogy secret-technique source")

def shoryuken_data(root):
    rom=(root/"BestGame.mmx").read_bytes()
    def read(a,n):return rom[(a>>16&127)*32768+(a&32767):(a>>16&127)*32768+(a&32767)+n]
    def num(a,n):return int.from_bytes(read(a,n),"little")
    scripts=[]
    for name,assembly,selector in [("Prepare",0,0x81),("Rise",0,0x82),("Fall",0,0x83),("Land",0,0x84),("Flame",0x40,0),("Trail1",0x40,1),("Trail2",0x40,2)]:
        table=num(0x2FA000+assembly*3,3);address=(table&0xFF0000)|((table+num(table+selector*2,2))&65535)
        seen={};entries=[]
        while address not in seen:
            if len(entries)>64:raise ValueError("Unbounded Shoryuken script")
            seen[address]=len(entries);duration,flags,image=read(address,3)
            if not duration:raise ValueError("Zero Shoryuken duration")
            entries.append(dict(address=f"{address:06X}",duration=duration,flags=flags,image=image));address+=3
            if flags&128:address=(address&0xFF0000)|((address+int.from_bytes(read(address,2),"little",signed=True))&65535)
        scripts.append(dict(name=name,assembly=assembly,selector=selector,entries=entries,loop=seen[address]))
    data=dict(scripts=scripts,initialVx=num(0x08B476,2),initialVy=num(0x08B482,2),verticalDeceleration=num(0x08B487,1),horizontalDeceleration=num(0x08B488,1),hitbox=list(read(0x06B690,4)),commonDamage=num(0x06F40A+4,1))
    lines=["// Generated by tools/parity/extract_secret_techniques.py; do not edit.","namespace XSharp.Engine.Players;","","internal static class X2ShoryukenData","{","    internal readonly record struct Entry(byte Duration, byte Flags, byte Image);"]
    for script in scripts:
        lines.append("    internal static readonly Entry[] "+script["name"]+" = ["+", ".join(f'new({e["duration"]}, 0x{e["flags"]:02X}, {e["image"]})'for e in script["entries"])+"];")
        lines.append(f'    internal const int {script["name"]}Loop = {script["loop"]};')
    for key in ["initialVx","initialVy","verticalDeceleration","horizontalDeceleration","commonDamage"]:
        lines.append(f'    internal const int {key[0].upper()+key[1:]} = {data[key]};')
    lines += ["    internal static readonly byte[] Hitbox = ["+", ".join(map(str,data["hitbox"]))+"];","}",""]
    return data,"\n".join(lines)


def saber_data(root):
    rom=(root/"ZeroIsJegue.mmx").read_bytes()
    def read(a,n):
        p=(a>>16&127)*32768+(a&32767);return rom[p:p+n]
    def num(a,n):return int.from_bytes(read(a,n),"little")
    scripts=[]
    for assembly,count in [(0x33,28),(0x4F,17)]:
        table=num(0x3F8000+assembly*3,3)
        for selector in range(count):
            address=(table&0xFF0000)|((table+num(table+selector*2,2))&65535);seen={};entries=[]
            while address not in seen:
                if len(entries)>64:raise ValueError("Unbounded saber script")
                seen[address]=len(entries);duration,flags,image=read(address,3)
                if not duration:raise ValueError("Zero saber duration")
                entries.append(dict(address=f"{address:06X}",duration=duration,flags=flags,image=image));address+=3
                if flags&128:address=(address&0xFF0000)|((address+int.from_bytes(read(address,2),"little",signed=True))&65535)
            scripts.append(dict(assembly=assembly,selector=selector,entries=entries,loop=seen[address]))
    data=dict(scripts=scripts,groundHitboxes=list(read(0x06B817,16)),airHitboxes=list(read(0x06B827,16)),beamHitbox=list(read(0x06B85F,4)),meleeDamage=num(0x06E537+2,1),beamDamage=num(0x06E537+4,1),attachedDamage=num(0x06E537+5,1))
    lines=["// Generated by tools/parity/extract_secret_techniques.py; do not edit.","namespace XSharp.Engine.Players;","","internal static class X3SaberData","{",
        "    internal readonly record struct Entry(byte Duration, byte Flags, byte Image);",
        "    internal sealed record Script(Entry[] Entries, int Loop);",
        "    internal static Script Get(bool weapon, byte selector) => (weapon, selector) switch","    {"]
    for script in scripts:
        entries=", ".join(f'new({e["duration"]}, 0x{e["flags"]:02X}, {e["image"]})'for e in script["entries"])
        lines.append(f'        ({str(script["assembly"]==0x4F).lower()}, {script["selector"]}) => new([{entries}], {script["loop"]}),')
    lines += ['        _ => throw new System.ArgumentOutOfRangeException(nameof(selector))','    };']
    for key in ['groundHitboxes','airHitboxes','beamHitbox']:
        lines.append('    internal static readonly byte[] '+key[0].upper()+key[1:]+' = ['+', '.join(map(str,data[key]))+'];')
    for key in ['meleeDamage','beamDamage','attachedDamage']:lines.append(f'    internal const int {key[0].upper()+key[1:]} = {data[key]};')
    return data,'\n'.join(lines+['}',''])


if __name__=="__main__":main()
