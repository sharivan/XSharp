"""Extract revision-pinned armor code receipts; no emulator or copyrighted assets are distributed.

Run from the repository root:
  python tools/parity/extract_armor_source.py --rom-dir XSharp/Assets/ROMs
These are statically reviewed byte ranges, not an automatic 65816 transpilation.
"""
import argparse
import hashlib
import json
from pathlib import Path

SOURCES = {
    "X1": ("ShittyDash.mmx", "449A00631208FBCC8D58209E66D0D488674B7FB1", [
        (0x8194A5, 0x819536, "Common special-weapon emission: whole-point resource admission, subtract base06:BA92 and additional charged06:BAA4 separately, saturating at zero. This routine does not read armor1F99 and has no armor cost discount."),
        (0x86BA92, 0x86BAB6, "X1 common base and additional charged energy cost tables, indexed by equipped weapon byte."),
        (0x81A1B5, 0x81A21E, "X1 charge-particle actor01: initialize sheet6F, palette0 and animation0; retain the image clock across countdown50 -> sheet70/palette2 and arms/countdown01 -> sheet71/palette3. Copy integer player XY and facing/priority; retire when player charge phase becomes zero."),
        (0x819712, 0x819789, "Command dash: boots08/control-lock gates; fresh Left/Right mask03 arms +53/+54 with timer0C at+51. Matching fresh edge is tested before DEC. Rejected/opposite edges do not reload the timer. Accepted wall/ground requests return before decrement; ground request clears button-origin latch7E/40. Ground state admission00/02/04/0A and facing obstruction query."),
        (0x819D1A, 0x819D3D, "Dash continuation: command origin requires held forward direction from69/40; button origin requires held Dash and rejects the opposite direction. Native Left/Right bits02/01."),
        (0x8184BC, 0x81851D, "Rising jump head contact calls9E97. Successful helmet break enters substate04, timer02 and camera shake0F without clearing VY; impact and two following countdown updates hold the existing animation and do not move."),
        (0x8198F2, 0x81992A, "Boot wall-jump helper: armor08, signed side probe+29 and Y+08; increment placed map, refresh, request sound23, allocate debris."),
        (0x819E97, 0x819F08, "Helmet01 probes X+08 thenX-08 atY-13hex. Each collision3C replaces that placed map by its successor, refreshes it and requests sound23. Return flag04 indicates at least one break."),
        (0x849129, 0x849144, "Breakable map replacement increments the16-bit placed map index at7E2000, not a pixel tile or transparent slot."),
        (0x849A24, 0x849AAD, "Wall jump side test adds08 to the seven-pixel collision half width; the footward probe admits3C with overflow, which requests the boot break."),
        (0x8499A0, 0x8499AF, "Wall-kick headroom exception: collision3C is admitted only with helmet01. Other solid ceiling kinds retain the blocking carry result."),
        (0x819F08, 0x819FAF, "Head/boot debris helper: up to5 actors2B, abort on first failed small-slot allocation. Each successful actor consumes3 RNG calls: stage*4 plus low2 bits selects subid, then independent AND000C indices select VX/VY. Head/boot placement offsets differ."),
        (0x86BADA, 0x86BB0E, "Debris subid table:13 stage groups of4 random variants. Following bytes BB0E belong to weapon sound routing, not debris."),
        (0x86CE69, 0x86CE7F, "Debris velocity lookup bytes: VX baseCE69, VY baseCE71; independent RNG masks000C select offsets0/4/8/12 (not contiguous word indices). Native VY is positive upward."),
        (0x819789, 0x8197C8, "Dash request checks armor bit 08 before accepting input; boots required."),
        (0x849D3C, 0x849D4B, "Body armor bit 04: LSR damage; increment if carry (odd damage rounds upward)."),
        (0x8197C8, 0x8198F2, "X1 charge dispatcher: countdown B4, visible charge at96, ordinary full tier tests the pre-decrement50 value, arm tier tests post-decrement01. Entry into phase04 falls through for a second decrement. Charged/dead gates precede palette; control lock follows palette. Sound03 starts,17 stops."),
        (0x86BA71, 0x86BA7D, "DB06 charge request table indexed by +5B: 00/04/08/02/01. Request-to-actor table begins BA76; request04 maps to projectile02, request08 to03, request02 to01. These are X1 request IDs, not X2 projectile IDs."),
        (0x8194A5, 0x8194CE, "X1 buster request-to-projectile conversion: request>>1 indexes DB06 BA76. Basic lemon can become projectile06 through the dash latch."),
        (0x819FFA, 0x81A02D, "X1 shot sound routing: request02 uses sound04, request08 sound02; upgraded request04 indexes DB06 BB0F and uses sound05."),
        (0x86BB0E, 0x86BB18, "DB06 default/upgraded weapon sound table: buster01/05, followed by special-weapon commands."),
    ]),
    "X2": ("BestGame.mmx", "637079014421563283CDED6AEAA0604597B2E33C", [
        (0x08B888, 0x08B902, "Common emission subtracts base06:AF28 first, halved by helmet+body mask05; request04 then subtracts additional06:AF3E, halved by helmet01 alone. The charged table is an additional cost, not the complete charge price. Base admission requires a nonzero whole-point field."),
        (0x08E2BA, 0x08E2C9, "Actor-side resource helper halves its supplied debit only with helmet+body mask05, including Strike Chain impact costs. It is separate from the helmet-only additional charge discount."),
        (0x06AF28, 0x06AF54, "X2 base and additional charged energy words. Spin Wheel selection08:0100+0200; Strike Chain selection0C:0080+0000."),
        (0x08B33B,0x08B362,"Ladder movement selects signed0178 from held Up/Down, then mask0A (arms+boots) doubles stored VY with ASL. No chip flag is involved; the following collision/shooting gates still own whether that speed moves the player."),
        (0x08BAE7, 0x08BB65, "Command dash: control-lock gate, fresh horizontal mask03, first edge stores direction and timer0C. Waiting tests a matching fresh edge before decrement; success keeps the timer. Ground or boot-gated air request clears button-origin7E/40. Walking/falling wall admission instead loads ten-update buffer56."),
        (0x08BB65, 0x08BB8C, "Boots bit 08 gates airborne dash states 06/08; reject when velocity equals 0375."),
        (0x089634, 0x08968A, "Player state table: 14 -> 9C70 (ground dash), 54 -> 9D04 (air dash)."),
        (0x089D04, 0x089D85, "Horizontal air dash: +1D=FF retains VY low byte, +5C=0375, +1A=+/-0375. Horizontal-only motion, timer 10 decrements after movement and exits on signed underflow."),
        (0x089DD2, 0x089E21, "Air-dash recovery: clear both velocities on entry; decrement eight-update timer; vertical-only gravity motion on first seven updates; horizontal input or expiry requests falling without movement."),
        (0x08C2ED, 0x08C310, "Button-started dash continues with Dash held and without the opposite horizontal direction; double-tap continuation follows a distinct input branch."),
        (0x08BBD1, 0x08BE74, "X2 charge protocol: palette/second-press handler first, charged-shot gate, counter14/50/8C/C8, two stored slots, ground/air routing and retained-shot sound07."),
        (0x08A7BA, 0x08A89D, "X2 ground first/second charge states4A/4C: selectors29/2F (buffered23), fresh Jump before support query, flag40 emits and flag10 accepts second-shot buffering."),
        (0x08AD75, 0x08AD8F, "X2 charge-state Jump: preserve animation subphase, +2F=08, gravity40, upward velocity0553, then reset air speed through C669."),
        (0x08ADAC, 0x08B0AD, "X2 air charge states4E/50 and emission helpers: first weapon from DB06 AFF4, second from AFF7, stored slots cleared independently, shared sound06."),
        (0x08BD9A, 0x08BDC6, "X2 release classification includes air dash54/56 among ground charge routes. Wall jump10 and wall slide12 return the distinct overflow flag; they must not enter the airborne full-body firing script."),
        (0x089BD1, 0x089BE8, "X2 wall slide requests animation18+6F; shooting helper receives base18. Its phase0/1/2 gives gun-byte indices48/50/52, not standing or wall-jump indices."),
        (0x08B775, 0x08B78D, "X2 generic shot writes (animation base plus low flag phase)*2 to weapon+3C, which indexes the gun-offset table."),
        (0x08C669, 0x08C673, "X2 charge jump/support-loss helper resets stored horizontal speed to0178, independently of observed VX on the transition update."),
        (0x08BE18, 0x08BE74, "X2 palette clock: XOR02 pairs a charge program with normal; stored second slot with empty first slot requests sound07 every16 updates of09CC."),
        (0x06AF88, 0x06AF90, "X2 player palette program pairs: 0136/0000 and0138/0000. Index0 is highlighted; index2 is normal, not the reverse."),
        (0x0898AB, 0x0898CD, "X2 fall entry: ordinary route reloads velocities through BE74; flag87 bit04 skips that reload, consumes the bit and selects animation4F. Native arm flight and its fall continuation must not use unconditional apex normalization."),
        (0x08BE74, 0x08BE9B, "X2 ordinary state velocity initialization: index state*3 into DB06 AE5D, load signed facing VX, VY and gravity; distinct from gravity-only continuation."),
        (0x06AFF4, 0x06AFFA, "X2 DB06 stored-shot tables: first 00/01/03; second 00/1D/1D. The X3 green-core-first ordering must not be reused for X2."),
        (0x08D979, 0x08D9CF, "Body bit 04 gates Giga Crush energy accumulation and calls DA15 for mitigation."),
        (0x08DA15, 0x08DA28, "DEC damage; minimum one; decrement once more when result >= 05."),
    ]),
    "X3": ("ZeroIsJegue.mmx", "B226F7EC59283B05C1E276E2F433893F45027CAC", [
        (0x049F96,0x049FBB,"Same ladder combination as X2: signed0178, armor mask0A must contain both arms and boots, then ASL VY. Enhancement flags do not multiply the result again."),
        (0x04A8C8, 0x04A95B, "Command dash parser: fresh direction mask0B; Up08 is retained only when it is the sole fresh direction, otherwise mask03. Same 0C timer and match-before-decrement protocol as X1/X2. Ground requests require a horizontal stored direction. Air request selects68 for stored Up,54 otherwise; clears button-origin7E/40."),
        (0x04B55A, 0x04B586, "Up-command dash continuation requires held Up08, without the horizontal opposite-direction test. Horizontal command continuation requires held forward direction; button-origin continuation requires held Dash and rejects held opposite horizontal input."),
        (0x04AA46, 0x04AB61, "Hyper Charge dispatcher +BE: whole-point high byte zero cancels mode; initial activation requires full resource. Ready mode tests HELD Shot, not a fresh edge. First/second stock emptiness returns active mode to ready without requiring another full bar."),
        (0x04A55A, 0x04A5D9, "Weapon emission cost: selected12 uses0400 from DB06 B364; normal head+body mask05 halves it. Any positive14-bit remainder admits allocation, with subtraction saturating at zero. Dispatcher separately rejects subpoint-only energy before input."),
        (0x06B364, 0x06B366, "Hyper Charge per-emission cost0400 (little endian)."),
        (0x04CD6A, 0x04CDDE, "Accepted signed-positive damage reaches arm-chip resource BEFORE body mitigation. Chip20, X-only and inactive-mode gates; add damage*0040 to lower14-bit resource, clamp1C00. Partial refill cue0E; reaching full requests18 instead of ordinary hurt cue."),
        (0x04B0A5, 0x04B0C5, "Leaving selected weapon12 clears Hyper mode, active/full flags, both stored shots and common charge palette/sound state. Returning with a partial bar does not restart activation."),
        (0x04B0C5, 0x04B104, "Entering a selected Hyper weapon clears the common charge dispatcher, palette program/timer and palette level. Menu restore separately preserves the stock bytes and queues mode06."),
        (0x009FA4, 0x009FCB, "Native X3 menu restore: if the selected weapon is12 and saved mode was active, restore all three stock bytes and queue Hyper phase06. AA/AB phase06 waits in native ladder state22, then reinitializes palette/sound while preserving stocks and partial energy."),
        (0x0184CD, 0x01851D, "The common buster charge-particle actor explicitly retires when selected weapon is12; Hyper Charge uses Player palette and native charge sound without that particle actor."),
        (0x04823C, 0x048244, "Helmet recovery is called before the player state dispatcher, after the general weapon/input handlers."),
        (0x04A9E0, 0x04AA46, "Helmet chip10: reject Zero (+B6), any held input (+36/+37), or non-idle state. Initialize +BF to0134 and decrement on entry; at expiry reload00B4. Increment HP first, otherwise first owned reserve80..8D. Both request sound16 and effect07/subid01, even on the final reserve point."),
        (0x04B6A7, 0x04B6C3, "Recovery notification allocates small effect07/subid01. Allocation failure does not roll back HP/reserve increments or sound16."),
        (0x018851, 0x0188D2, "Effect07/subid01: cancel for Zero/death; init sheet64 selector00 without drawing. Thereafter follow integer Player XY, copy facing/render-class flags, advance/draw through terminal marker, then remove on the following update."),
        (0x04CE3C, 0x04CE8F, "Body bit 04: halve damage, then barrier flags at 1FFF subtract one/two; minimum one. Body chip tested at 1FD7 bit 40."),
        (0x04AF13, 0x04AF67, "X3 palette clock and stored-second sound07: empty first, nonempty second/saber, living X,09CC mod16==0. The sound is not X2-only."),
        (0x04ADEB, 0x04AE1F, "X3 charge release classification: ground routes clear overflow; wall jump10 and wall slide12 set overflow; unsupported states remain distinct."),
        (0x04AE5F, 0x04AEAD, "X3 stored second wall shot retains wall state, consumes only8F and requests wall-slide selector1F or wall-jump selector22 instead of ground/air full-body charge states."),
        (0x3FD033, 0x3FD041, "X3 wall-slide shooting selector1F: image44/45/46 with six-update phases00/41/C2. Wall-jump selector22 uses a different image family47/48."),
        (0x06B3B4, 0x06B3C4, "X3 palette program pairs: 0136/0000,0144/0000,013A/0000,0138/0000. Max arm charge uses red program0144; the zero companion restores normal colors."),
        (0x8CA5A0, 0x8CA5C0, "Sixteen BGR555 colors for X3 program0144: max-charge player red palette. Color0 remains transparent for sprite composition."),
        (0x048680, 0x0486CD, "Hurt recovery calls barrier allocation at the animation marker or directional interruption; this is not an every-update allocator."),
        (0x04874E, 0x048783, "Additional hurt-recovery exit calls the same barrier allocator after its animation marker."),
        (0x0487F6, 0x048836, "Barrier requests80/20 allocate effect04 and set40/10, respectively; a matching existing allocation clears requestsA0. Failure retains the request."),
        (0x018671, 0x01873D, "Barrier effect04: sprite65, formation then normal/enhanced selectors1/2, lifetime012C, render every third loop update; normal requires request80, enhanced ignores request20 after initialization. Cleanup clears F0."),
        (0x3FD84D, 0x3FD880, "Barrier animation table and selectors0/1/2: formation 2x5 with terminal marker, normal/enhanced 3x4 loops."),
        (0x0482D0, 0x0482F8, "Idle initialization resets chip usage (+C2 bit 01), loads its image and returns before testing fresh Jump. This entry must finish before a one-frame preparation Jump."),
        (0x00A223, 0x00A25B, "Stage-entry scanner resource gate: reject1FE1/02, stage0, zero06:8935 stage-table entry, missing helmet1FD1/01, or nonzero checkpoint1F18. Accepted path queues resource lists98 thenCE; this is separate from the stage-select helmet indicator controller."),
        (0x068935, 0x068951, "DB06 stage-entry resource selectors: primary14 bytes are9A/9C/9E/A0/A2/A4/A6/A8/00/00/00/00/00/00; the separate stage0 rejection leaves nonzero indices1..7. Do not assume all eight Maverick stages pass this gate. Secondary14 entries supply ordinary stage resources. B47A reads resource pointers throughDB06, not code bank00."),
        (0x0384B1, 0x0386E9, "Stage-select helmet indicator: helmet01 gates independent actor0DD8. Selection changes clear substates, schedule four resource updates47..44, then rotate heart/tank/armor status with16-update dwell. Heart bits use1FD4; tank bits use1FD7; armor/chip bits use1FD1/1FD7. This is called from00:C446 and does not describe the stage-entry map animation."),
        (0x04A55A, 0x04A5D9, "Special-weapon energy spend: mask05 (helmet+body) halves base cost at06:B352 withLSR; positive remaining energy admits spending and underflow clamps to zero. Charge request04 subtracts extra06:B368 cost, halved by helmet01 alone. These are two distinct discounts; custom pay-on-press weapons do not inherit them automatically."),
        (0x06B352, 0x06B37E, "Special-weapon basic and additional charged cost words; indexed by equipped weapon byte0A0B. Additional table startsB368. Units are native fractional resource units, not whole HUD points."),
        (0x04A95B, 0x04A994, "X-only air-dash admission. Boots bit 08 and jump/fall state required; +5C=0375 consumes the enhanced-boots opportunity (+1FD7/80, +C2/01), before the facing-side collision query."),
        (0x04A994, 0x04A9E0, "Fresh Dash accepts a grounded request first; otherwise airborne request chooses upward 68 when Up is held, horizontal 54 otherwise."),
        (0x048AB6, 0x048B30, "X3 horizontal dash: 10 timer, +5C/+1A=0375, retained VY low byte, horizontal-only motion."),
        (0x048B7A, 0x048BCA, "Horizontal/upward recovery clears velocity, counts eight updates and resumes falling without movement on expiry or horizontal input."),
        (0x048C05, 0x048C73, "Upward dash 68: 20 timer; ceiling admission, velocity from pre-animation flags at 06:B346, vertical-only motion. Flag40 requests Common0A and effect03 before animation advancement."),
        (0x06B346, 0x06B366, "Upward velocity table: low animation flag nibble indexes signed 8.8 displacement; reached entries 0..5=0078 and 6=0500."),
        (0x3FD248, 0x3FD25F, "Sprite33/34 animation20: durations 3,3,3,8,2,2,2; flags 00,01,02,03,44,05,86. Terminal entry loops to itself."),
    ]),
}


def extract(rom_dir):
    games = {}
    for game, (name, sha1, spans) in SOURCES.items():
        rom = (rom_dir / name).read_bytes()
        actual = hashlib.sha1(rom).hexdigest().upper()
        if actual != sha1:
            raise ValueError(f"{game}: unsupported ROM revision ({actual})")
        ranges = []
        for start, end, interpretation in spans:
            offset = ((start >> 16) & 0x7f) * 0x8000 + (start & 0x7fff)
            data = rom[offset:offset + end - start]
            if len(data) != end - start:
                raise ValueError(f"{game}: truncated code range")
            ranges.append({"address": f"{start:06X}", "length": len(data),
                           "bytes": data.hex().upper(), "sha256": hashlib.sha256(data).hexdigest().upper(),
                           "interpretation": interpretation})
        games[game] = {"romSha1": sha1, "ranges": ranges}
    return {"schema": 1, "method": "Static original-ROM code review; no live armor parity claim.",
            "limitations": ["X3 barrier damage/recovery/lifetime protocol is implemented; capture methodology and scoped coverage are documented in player-armors.md.",
                            "X1/X2/X3 command parsing and X2/X3 command-air continuation have scoped native traces; full-stage physics equivalence and complete native OAM remain separate work.",
                            "X3 equipped arms/Neon Jump have scoped runtime/source comparisons documented in player-armors.md. X2 equipped arms are integrated with source-backed projectile and scoped Player comparisons.",
                            "Armor atlas layers, X1 arm-wave runtime and X3 charged/fused art are integrated. Full special-pose OAM, X1 gun/particle/contact presentation, Giga Crush, other chip effects and capsules remain separate work."],
            "games": games}


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--rom-dir", type=Path, required=True)
    parser.add_argument("--output", type=Path, default=Path("docs/parity/player-armor-source.json"))
    parser.add_argument("--check", action="store_true", help="Verify existing receipt without modifying it")
    args = parser.parse_args()
    receipt = extract(args.rom_dir)
    text = json.dumps(receipt, indent=2) + "\n"
    if args.check:
        if json.loads(args.output.read_text(encoding="utf-8")) != receipt:
            raise SystemExit("Armor source receipt differs from original ROM bytes/review.")
    else:
        args.output.parent.mkdir(parents=True, exist_ok=True)
        args.output.write_text(text, encoding="utf-8")
    print("Verified X1/X2/X3 armor source receipts." if args.check else str(args.output))


if __name__ == "__main__":
    main()
