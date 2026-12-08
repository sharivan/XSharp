"""Retain the reviewed X1 Snowball controller, shared helpers and small-pool dust binding."""
import argparse
import hashlib
import json
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
SHA1 = "449A00631208FBCC8D58209E66D0D488674B7FB1"
SPANS = [
    (0x87E037, 0x87E23A, "Enemy54: one-sided initialization, grounded growth, falling/rolling, deferred breakup and allocation/RNG order."),
    (0x86D439, 0x86D457, "Three independent combat+terrain descriptors, ten bytes each."),
    (0x82827D, 0x8282AC, "Common enemy initializer: resistance row3, initial direction/graphics flags and standard collision flags."),
    (0x828174, 0x82823E, "Signed8.8 accelerate/move helpers; Snowball calls174 for rolling and1E8 for falling."),
    (0x848EEA, 0x848F52, "Three-byte animation clock and explicit selector initialization."),
    (0x849086, 0x8490A0, "Seed recurrence and full accumulator; XBA preserves a B byte different from the stored seed high byte."),
    (0x82806E, 0x8280DF, "Separate retirement64-pixel and display32x16-pixel bounds."),
    (0x8282D3, 0x8282ED, "First-free allocation of31 small slots1928..1CE8, before any random draws."),
    (0x80F3EF, 0x80F3F1, "Small-pool10 dispatch pointer (not an enemy-pool actor)."),
    (0x80F4A7, 0x80F4AC, "Small-pool10 wrapper calls82:ED9E."),
    (0x82ED9E, 0x82EE19, "Small-pool10 initialization, four-mode dispatch table and mode0 terminal animation/removal."),
    (0x86DDBD, 0x86DDC1, "Program27 parameters in data bank86: graphics85, sheet8B, selector7, layer0."),
    (0xAFDC46, 0xAFDC93, "Sheet8B: eight selector offsets, three rolling programs, four debris loops and the dust terminal program."),
]

def extract(data):
    if len(data) % 32768 == 512:
        data = data[512:]
    if hashlib.sha1(data).hexdigest().upper() != SHA1:
        raise ValueError("Unsupported X1 revision")
    def read(address, size):
        offset = ((address >> 16) & 127) * 32768 + (address & 32767)
        value = data[offset:offset + size]
        if len(value) != size:
            raise ValueError("Truncated Snowball source")
        return value
    expected = {
        0x87E097: "A5 34 C9 1C", 0x87E0AB: "C2 21 A5 08 E9 03 00",
        0x87E0C7: "C2 21 A5 08 E9 07 00", 0x87E102: "A9 04 85 01 64 02 6B",
        0x87E1D0: "22 D3 82 82 D0 58", 0x87E1E3: "22 86 90 84 A9 00 EB 29 03",
        0x80F3EF: "A7 F4", 0x80F4A7: "22 9E ED 82 60", 0x86DDBD: "85 8B 07 00",
        0x82EDDF: "A5 0F 10 04 5C 98 83 82 22 EA 8E 84",
        0xAFDC8B: "08 00 0D 7F 80 0D FD FF",
    }
    for address, value in expected.items():
        if read(address, len(bytes.fromhex(value))) != bytes.fromhex(value):
            raise ValueError(f"Reviewed Snowball source changed at{address:06X}")
    return dict(schema=1, game="X1", actor="Snowball", enemyId=0x54, romSha1=SHA1,
        source=[dict(address=f"{start:06X}", length=end-start, bytes=read(start,end-start).hex(" ").upper(),
                     sha256=hashlib.sha256(read(start,end-start)).hexdigest().upper(), interpretation=meaning)
                for start,end,meaning in SPANS],
        state=dict(primaryPhase=dict(address="01", values=[0,2,4]), motionPhase=dict(address="02", values=[0,2]),
                   originInteger=["05","08"], originFraction=["04","07"], horizontal="1A", upward="1C", gravity="1E",
                   acceleration="1F", contact="2B", below="2F", side="30", growth="33", groundedUpdates="34"),
        behavior=dict(initialHorizontal=-128, gravity=64, horizontalAcceleration=12, groundedUpdatesToGrow=28,
            growthYSubtract=[4,8], contactDamageBySize=[1,2,3], health=4,
            fallClamp="F800/F840 before gravity; resulting downward magnitude alternates8 and8.25.",
            rollingClamp="FC00/FC18 before acceleration0C; horizontal magnitudes cycle1036/1012/1024 subpixels.",
            growthOrder="Only grounded updates increment34. Resize updates initialize the next script and skip motion/animation advance, then resolve terrain.",
            landingOrder="Move using falling speed, inspect the preceding terrain contact, then stop or half-bounce; command57 requires strictly more than3 pixels/update downward.",
            wallOrder="Contact bit2 sets primary phase4 and returns without drawing; the next admitted update emits debris and removes the body.",
            combat="Core enemy/weapon hooks retain native4HP, size contact1/2/3 and full resistance row3. Complete native combat admission/scheduling is not claimed here."),
        dust=dict(pool="small", objectId=0x10, program=0x27, wrapper="80F4A7", entry="82ED9E", parameterAddress="86DDBD",
            graphics=0x85, assembly=0x8B, selector=7, drawnUpdates=8, removalUpdate=9, consumesRandom=False,
            binding="The parameter table is in data bank86, not program bank82. Mode0 checks old terminal flags before advancing the script. Initialization does not draw."),
        debris=dict(pool="small", objectId=0x2B, variants=[0x48,0x49,0x4A,0x4B], randomDrawsPerSuccessfulAllocation=3,
            attempts="6+2*(growthCounter&3); stop at the first failed reservation; no RNG on failure.",
            random="First draw takes B&3 for variant. Second takes A16&07FF, shifts right, and negates if the discarded bit was set. Third takes A16&03FF plus0200.",
            rendering="Four original debris frames; caller gravity40; actor2B bounds before motion and native slot-parity flicker. Integer spawn coordinates currently clear recycled-slot fractions."),
        architecture=dict(controller="XSharpShared/Engine/Enemies/X1/X1SnowballControl.cs",
            terrain="XSharpShared/Engine/Enemies/X1/X1EnemyTerrain.cs", adapter="XSharp/Engine/Entities/Enemies/Snowball/Snowball.cs",
            optionalNativeSlots="31 for reviewed small-pool users when UseOriginalObjectSlots is enabled; otherwise engine capacity. This is not yet a complete original pool scheduler.",
            modularization="The existing Snowball host/art remain legacy Core content; the new controller/terrain are host-independent. Moving all legacy X1 content into optional assemblies remains separate work."),
        remaining=["No new original-emulator Snowball body/helper trajectory or rendered/acoustic capture was taken.",
            "Existing enemy-terrain native capture fixtures remain the collision reference; current Snowball body integration tests are functional, not full original replay proof.",
            "Complete native actor scheduling, generic combat timing, all other small-pool occupants and recycled-slot position fractions remain outside this milestone."])

def main():
    p=argparse.ArgumentParser(description=__doc__);p.add_argument("--rom",type=Path,required=True);p.add_argument("--check",action="store_true");a=p.parse_args()
    text=json.dumps(extract(a.rom.read_bytes()),indent=2)+"\n"
    target=ROOT/"docs/enemies/native/snowball-controller-source.json"
    if a.check:
        if target.read_text(encoding="utf-8-sig")!=text:raise ValueError("Stale Snowball controller source receipt")
    else:target.write_text(text,encoding="utf-8")
    print("Verified X1 Snowball controller and helper source" if a.check else "Extracted X1 Snowball controller and helper source")

if __name__=="__main__":main()
