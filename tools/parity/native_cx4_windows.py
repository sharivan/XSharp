"""Connect CX4 page 04 to the X2 and X3 window writers, without storing a rendered buffer."""
import argparse
import json
from hashlib import sha256
from math import pi, tan
from pathlib import Path

import annotated_routines as asm
from native_cx4_bridge import SynchronousMath, Call
from native_cx4_segments import FIRMWARE, SegmentProbe, data_rom, signed


DEST = asm.ROOT/'docs/parity/native-cx4-windows'


class Tangent:
    """Independent fixed-point positive tangent. Data ROM accesses outside the quarter wave fail."""
    def __getitem__(self, addr):
        i = addr-0x300
        if not 0 <= i < 128:
            raise ValueError(f"Unexpected tangent address {addr:03X}")
        return 65536 if i == 64 else int(tan(pi*i/256)*65536)


def slope(angle):
    angle &= 255
    index = 255-angle if angle >= 128 else angle
    n = Tangent()[0x300+index]
    return (-n if angle >= 128 else n) >> 8


def edges(args):
    """Return raw left and right window positions before the host chooses rows."""
    origin, camera, source, anchor, low, high, width = args
    if min(args) < 0 or max(args) > 65535 or max(origin, camera, source, anchor) > 8191:
        raise ValueError("Expected word inputs and bounded map coordinates")
    a = signed(source << 8)
    b = signed(a+width)
    left, right = slope(low), slope(high)
    delta = anchor-camera
    result = [(255, 0)]*256
    if delta > 223:
        return result
    # The pre-scroll loop counts through zero, as do both the prefix and the body.
    advance = 1-delta if delta < 0 else 0
    start = 0 if delta <= 0 else delta+1
    count = 224 if delta < 0 else 225-delta
    for k in range(advance+count):
        a = max(0, signed(a+left))
        b = max(0, signed(b+right))
        row = start+k-advance
        if row < 0 or row >= 223:
            continue
        if (a <= origin << 8 and b <= origin << 8) or (a > origin << 8 and a >= (origin+256) << 8):
            continue
        result[row] = max(0, min(255, (a >> 8)-origin)), max(0, min(255, (b >> 8)-origin))
    return result


class Window(SynchronousMath):
    def __init__(self, image, firmware=None):
        super().__init__(image, firmware if firmware is not None else Tangent())
        self.commands = []

    def execute(self, p, pc):
        if (self.page, pc) != (2, 0x22):
            return super().execute(p, pc)
        if len(self.pages) != 2 or not set(range(0x7F80, 0x7F95)) <= self.loaded:
            raise ValueError("Missing window inputs")
        d = self.core
        args = tuple(d.gpr[:7])
        d.hits.clear()
        d.decisions.clear()
        d.stores.clear()
        d.run(0x0222, limit=180000)
        if d.stack or d.pending is not None or d.bus or d.reads or set(d.stores) != set(range(0x800, 0xA00)):
            raise ValueError("Unexpected window accesses")
        actual = list(zip(d.data[0x800:0x900], d.data[0x900:0xA00]))
        expected = edges(args)
        if actual != expected:
            diff = next((i, a, b) for i, (a, b) in enumerate(zip(actual, expected)) if a != b)
            raise ValueError(f"First window mismatch {args} at {diff}")
        self.calls.append(Call(2, pc, args, tuple(d.gpr[:5]), sum(d.hits.values())))
        self.commands.append(actual)
        for i in range(0x800, 0xA00):
            p.put(0x6000+i, d.data[i])
        for i, val in enumerate(d.gpr):
            p.put(0x7F80+3*i, val, 3)
        self.loaded.clear()
        self.pages.clear()


HAZARD, PARENT = 0x1318, 0x0D18


def pair(p, base, row):
    return p.byte(base+row), p.byte(base+256+row)


def skip_driver(_):
    """Stop at the driver boundary. Preserve the caller's order of effects."""


def ready_hazard(image, x, y, *, armor=0, camera=(512, 768)):
    from native_cx4_bridge import cpu
    p = cpu("X3", image, HAZARD)
    for addr, value in ((0x1E5D, camera[0]), (0x1E60, camera[1]), (0x09DD, x), (0x09E0, y)):
        p.put(addr, value, 2)
    for addr, value in ((HAZARD, 65), (HAZARD+10, 45), (PARENT, 1), (PARENT+10, 95),
                        (0x09FF, 63), (0x1FD1, armor)):
        p.put(addr, value)
    for _ in range(2):
        p.run(0x058B2E, limit=3000)
    if (p.byte(HAZARD+1), p.byte(HAZARD+2)) != (2, 0):
        raise ValueError("Unexpected projectile setup")
    for tick in range(62):
        p.d = PARENT
        p.run(0x059D4C, hooks={0x01802B: skip_driver})
        p.d = HAZARD
        p.run(0x058B2E)
        if (p.byte(HAZARD+2), p.byte(0x1F58)) != ((2, 1) if tick == 61 else (0, 0)):
            raise ValueError("Unexpected request delay")
    if p.byte(0x0D09) != (9 if (y & 255) < 96 else 15):
        raise ValueError("Unexpected selector")
    return p


def hazard(image, dx, dy, *, firmware=None, armor=0, camera=(512, 768), start=0):
    p = ready_hazard(image, camera[0]+dx, camera[1]+dy, armor=armor, camera=camera)
    row = p.byte(0x09E0)
    x = p.byte(0x09DD)
    selector = p.byte(0x0D09)
    traces = []
    with Window(image, firmware).attach(p) as device:
        while len(traces) < 268:
            tick = len(traces)
            clock = (start+tick) & 255
            p.put(0x09CC, clock)
            left, right = pair(p, 0x7FE000, row)
            odd = pair(p, 0x7FE200, row)
            hp = p.byte(0x09FF)
            p.run(0x058B2E, limit=3000, hooks={0x01802B: skip_driver})
            if len(device.commands) != tick+1 or 0x058D69 not in p.trace:
                raise ValueError("Missing window submission")
            expected_drain = tick > 0 and not clock & (15 if armor & 4 else 7) and left < x <= right
            if hp-int(expected_drain) != p.byte(0x09FF):
                raise ValueError(f"Unexpected hazard drain on {tick}")
            base = 0x7FE000+(clock & 1)*512
            results = device.commands[-1]
            sample = results[200:100:-1] if selector == 9 else results[:226]
            staged = [pair(p, base, i) for i in range(256)]
            if staged != sample+[(255, 0)]*(256-len(sample)):
                raise ValueError(f"Unexpected window stage on {tick}")
            stamps = [tick, p.byte(HAZARD+2), p.byte(HAZARD+53), p.byte(HAZARD+58), clock,
                      left, right, *odd, *staged[row], hp, p.byte(0x09FF)]
            traces.append(stamps)
            if p.byte(HAZARD+2) == 10:
                break
        else:
            raise ValueError("Window lifetime exceeded")
    p.run(0x058B2E, limit=3000)
    if p.byte(0x1F58) != 129 or p.byte(HAZARD+2) or p.byte(0x08ED) or p.byte(0x08F4):
        raise ValueError("Missing cleanup")
    p.d = PARENT
    p.run(0x059D4C)
    if (p.byte(PARENT+2), p.byte(PARENT+3), p.byte(PARENT+57)) != (0, 0, 60):
        raise ValueError("Acknowledgement did not reach the owner")
    return traces


def visible(rows):
    return [i for i, (left, right) in enumerate(rows) if left <= right]


def verify_stage(p, base, rows):
    if [pair(p, base, i) for i in range(256)] != rows+[(255, 0)]*(256-len(rows)):
        raise ValueError("The staged window differs from the selected device rows")


def sweep(image, *, checkpoint=False, firmware=None, count=194):
    """Enter at the CP0 actor or CP5 checkpoint helper. Freeze the initiating scroll for controls."""
    from native_probe import Probe
    d = 0x1518
    addr = 0x08D53F if checkpoint else 0x01E5D5
    p = Probe(image, db=0)
    p.run(0x008016, stop=(0x008047,), limit=6000)
    p.put(0x7F5E, 0)
    p.put(0xC3, 0x81)
    if checkpoint:
        p.put(0xB9, 511, 2)
        p.put(0xBB, 124, 2)
        clock, first = 0x9CB, 3
        for _ in range(2):
            p.run(addr, limit=2500)
    else:
        p.d = d
        p.put(0x95D, 0xA800, 2)
        p.put(0x95F, 0x7F)
        p.put(0x960, 0x1100, 2)
        clock, first = 0x9CC, 0xB5
        for a, n in ((0x1E9D, 896), (0x1EA0, 1024), (0x1E5D, 2816), (0x1E60, 1024),
                     (0x09DD, 2931), (0x09E0, 1199), (d+5, 3072), (d+8, 1120), (d+12, 0xFA34)):
            p.put(a, n, 2)
        for a, n in ((0x7EFA34, 1), (d, 1), (d+10, 9), (0x09FF, 16), (0x1F18, 1), (0x1FB5, 1)):
            p.put(a, n)
        for offset in (-2, -1):
            p.put(clock, first+offset)
            p.run(addr, limit=2500)
        if (p.byte(d+1), p.byte(0x1F56), p.byte(d+38), p.byte(d+39), p.word(d+40), p.word(d+42),
                p.byte(d+44), p.word(d+45), p.byte(d+47)) != (4, 1, 0, 255, 1152, 1120, 1, 96, 0):
            raise ValueError("The Intro controller no longer starts at the captured parameters")
    measurements = []
    with Window(image, firmware).attach(p) as device:
        for step in range(count):
            counter = (first+step) & 255
            p.put(clock, counter)
            p.run(addr, limit=2800)
            call = device.calls[-1]
            if len(device.calls) != step+1:
                raise ValueError("Expected one window request")
            raw = device.commands[-1]
            selected = raw[192:0:-1] if checkpoint else raw[192:96:-1]
            base = 0x7FE000+512*(counter & 1)
            verify_stage(p, base, selected)
            if checkpoint:
                if (p.word(0x973), p.word(0x977)) != (base & 65535, (base+256) & 65535):
                    raise ValueError("Window control words selected different pages")
            else:
                count_bytes = 8 if counter & 1 else 14
                template = 0x06D817 if counter & 1 else 0x06D809
                if bytes(p.byte(0x95C+i) for i in range(count_bytes)) != asm.read(image, template, count_bytes):
                    raise ValueError("Wrong Intro template")
            if step < 3:
                saved = p.d, p.db
                p.d = p.db = 0
                p.run(0x7E2156)
                if p.byte(0xC4) != (0 if checkpoint and step == 0 else 0x18 if checkpoint else 0x0C):
                    raise ValueError(f"Channel mask {p.byte(0xC4)}")
                p.run(0x7E2314, stop=(0x7E232B,))
                if p.byte(0xC4):
                    if p.trace.count(0x7E2326) != 80 or any(p.byte(0x902+i) != p.byte(0x952+i) for i in range(80)):
                        raise ValueError("Incomplete NMI publication")
                p.d, p.db = saved
            inside = visible(raw)
            rows = visible(selected)
            right = len(selected)
            measurements.append([step+1, counter, p.byte(d+38), signed(p.byte(d+39), 8),
                                 *call.args, len(inside), len(rows), rows[0] if rows else right,
                                 rows[-1] if rows else -1, p.byte(d+47), p.byte(0x8E6), p.byte(0x8ED),
                                 p.word(0x973 if checkpoint else 0x95D), p.word(0x977 if checkpoint else 0x964),
                                 p.word(0x923 if checkpoint else 0x90D) if step < 3 else None,
                                 p.word(0x927 if checkpoint else 0x914) if step < 3 else None])
    return measurements



# Origin X, scroll Y, source X/Y, two folded angles and horizontal bias in 1/256 pixel.
def cases():
    for delta in (-224, -2, -1, 0, 1, 2, 95, 190, 221, 222, 223, 224, 225):
        yield 256, 224, 380, 224+delta, 240, 16, 0
    for x in (0, 255, 256, 257, 511, 512, 513):
        for width in (0, 1, 255, 256):
            yield 256, 224, x, 224, 0, 0, width
    for a in (0, 1, 16, 32, 64, 96, 110, 111, 112, 126, 127, 128, 129, 160, 192, 224, 239, 254, 255):
        yield 0, 0, 126, 94, a, a, 256
        yield 128, 123, 251, 247, (a-16) & 65535, a+16, 0


def direct(image, firmware=None):
    chip = SegmentProbe(image, firmware if firmware is not None else Tangent())
    result = []
    for vector in cases():
        chip.gpr[:] = list(vector)+[0]*9
        chip.data[0x800:0xA00] = bytes([0x5A])*512
        chip.stores.clear()
        before = chip.hits.copy()
        chip.run(0x0222, limit=180000)
        rows = list(zip(chip.data[0x800:0x900], chip.data[0x900:0xA00]))
        if (edges(vector) != rows or set(chip.stores) != set(range(0x800, 0xA00))
                or any(row != (255, 0) for row in rows[223:])):
            raise ValueError(f"Different window sweep for {vector}")
        delta = vector[3]-vector[1]
        visits = chip.hits-before
        loops = [visits[pc] for pc in (0x041A, 0x0487, 0x0432, 0x046F)]
        want = [1-delta if delta < 0 else 0, min(224, delta+1) if delta > 0 else 0,
                224 if delta < 0 else 225-delta if delta <= 223 else 0, 33]
        if loops != want:
            raise ValueError(f"Different loop counts for {vector}")
        result.append([list(vector), loops, len(visible(rows)), sha256(chip.data[0x800:0xA00]).hexdigest()])
    if chip.reads or chip.bus or chip.stack or chip.pending is not None:
        raise ValueError("Unexpected inputs or return state")
    visits = {f"{pc >> 8:02X}:{pc & 255:02X}": n for pc, n in sorted(chip.hits.items())}
    branches = {f"{pc >> 8:02X}:{pc & 255:02X}": [chip.decisions[pc, f] for f in (False, True)]
                for pc in sorted(set(pc for pc, flag in chip.decisions))}
    return dict(trials=result, visits=visits, branches=branches)


def stamp(rows):
    return sha256(json.dumps(rows, separators=(",", ":"), allow_nan=False).encode()).hexdigest()


def changes(rows, k):
    return [[r[0], r[k]] for i, r in enumerate(rows) if i == 0 or r[k] != rows[i-1][k]]


def digest_sweep(rows):
    return dict(visits=len(rows), sha256=stamp(rows),
                turns=changes(rows, 3),
                computed=[r[0] for k, r in enumerate(rows) if not k or bool(r[11]) != bool(rows[k-1][11])],
                staged=[r[0] for k, r in enumerate(rows) if not k or bool(r[12]) != bool(rows[k-1][12])],
                samples=[r for r in rows if r[0] in (1, 2, 3, 4, 54, 55, 65, 66, 97, 128, 129, 139, 140, 194)])


def digest_hazard(rows):
    choices = [0, 8, 16, 48, 56, 95, 96, 215, 216, 224, 232, 239, 240, 248, 262, 263, 264]
    return dict(visits=len(rows), sha256=stamp(rows), phases=changes(rows, 1),
                drains=[r[0] for r in rows if r[-2] != r[-1]],
                samples=[r for r in rows if r[0] in choices])


HAZARDS = ((36, 50, 0, 0), (36, 50, 4, 0), (64, 180, 0, 0), (64, 180, 4, 1))


def catalogue(images, firmware=None):
    if firmware is not None and any(firmware[i] != Tangent()[i] for i in range(0x300, 0x380)):
        raise ValueError("Unexpected tangent quarter wave")
    reference = direct(images["X2"], firmware)
    if direct(images["X3"], firmware) != reference:
        raise ValueError("Different results on the two cartridge programs")
    return dict(images={k: asm.REVISIONS[k] for k in ("X2", "X3")}, cx4Sha1=FIRMWARE,
                direct=reference,
                intro=digest_sweep(sweep(images["X3"], firmware=firmware)),
                checkpoint=digest_sweep(sweep(images["X3"], checkpoint=True, firmware=firmware)),
                hazard=[dict(player=[x, y], armor=a, start=b, **digest_hazard(
                    hazard(images["X3"], x, y, armor=a, start=b, firmware=firmware)))
                    for x, y, a, b in HAZARDS])


def documents(report):
    direct_result = report["direct"]
    conditionals = direct_result["branches"]
    cp, intro = report["checkpoint"], report["intro"]
    first, second, third = intro["samples"][:3]
    hazard_rows = report["hazard"]
    example, = [r for r in hazard_rows[0]["samples"] if r[0] == 240]
    lines = [
        "# CX4 command 22 and the two window edges", "",
        "A hit on X3 stage 13 can depend on an older window than the one last submitted to the screen. "
        "The player test reads the even pair before the host publishes its current results. "
        "The X2 searchlight uses the same device routine for the two display boundaries and "
        "a separate heading test for acquisition.", "",
        "[Page 04](../native-cx4-programs/program.md#page-04) · [Measurements](windows.json) · "
        "[Sea Canthller replay](movie.md) · [Probe](../../../tools/parity/native_cx4_windows.py)", "",
        "## X3 stage 13", "",
        "Use the [projectile and parent listings](../native-code/x3/x3-pool-f8d8-2d.md). "
        "The controlled parent at D=0D18 hex enters `05:9D4C` with substep zero. The initialized projectile "
        "at D=1318 hex runs `05:8B2E`. Both use DBR 06, M8/X8. Player Y below 96 in the low byte "
        "selects 0A hex, otherwise 0E. Sixty-one more parent visits turn the request into 09 or 0F and set "
        "`$1F58`. The projectile observes the grant and sets +02 to 2. Count t0 at the following visit, "
        "when it stores the origin and issues its first command.", "",
        "Keep the camera at (512, 768) and supply the player offsets below in pixels. The player starts at "
        "63 HP. The first clock selects buffer parity. Bit 2 of `$1FD1` changes the drain mask from 7 "
        "to 15. At a matching clock the CPU requires left < low X ≤ right. It indexes the bounds by "
        "the low byte of player Y. All these trials leave more than one health unit before a hit. "
        "The final-unit damage handler is outside this comparison.", "",
        "| Player offset | First clock | Mask | Growth | Hold | Closing | Width zero | First / last drain | HP lost |",
        "| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |"]
    for row in hazard_rows:
        phases = dict((s, t) for t, s in row["phases"])
        drains = row["drains"]
        lines.append(f'| {tuple(row["player"])} | {row["start"]} | {15 if row["armor"] else 7} | '
                     f'{phases[4]} | {phases[6]} | {phases[8]} | {phases[10]} | '
                     f'{drains[0]} / {drains[-1]} | {len(drains)} |')
    lines.extend(["",
        "The phase columns give the first visit ending in each substate. Growth increments width on even "
        "clock values. Reaching 48 loads 120 hold visits. Closing decrements every visit. The first zero "
        "still issues a command. The following cleanup disables the two descriptors, resets both buffer "
        "pairs and sets the acknowledgement sign. The parent then leaves substep 4 with a fresh delay 60.", "",
        "### Why t240 matters", "",
        f"With X=36 and row 50 the old even pair is ({example[5]}, {example[6]}), the odd pair is "
        f"({example[7]}, {example[8]}) and the new even pair is ({example[9]}, {example[10]}). "
        f"HP goes from {example[11]} to {example[12]}. Only the old even pair includes X=36. "
        "`05:8D88` and `05:8D91` read `$7F:E000,X` and `$7F:E100,X`. The width decrement at "
        "`05:8C66` and the window publication at `05:8CBF` follow the drain. A single current rectangle "
        "would miss this change.", "",
        "Selector 09 stores (camera X + 132, camera Y + 100). It copies 100 pairs from rows 200 down "
        "through 101. Selector 0F uses 116 for the Y offset and copies rows 0 through 225 in order. "
        "Both center the angle at C0 hex and mask each endpoint to a byte. The output goes to "
        "E000/E100 on even ticks and E200/E300 on odd ticks in bank 7F.", "",
        "## X3 opening windows", "",
        "The [opening flight](../native-code/x3/x3-shared-049672.md) and its "
        "[player control](../../../tools/parity/test_x3_intro_flight.py) reach the first "
        "[type 0 ID 09 controller](../native-code/x3/x3-pool-f49b-09.md) at t1970 after the READY reference. "
        "Right was supplied after release at t1824. Its first command is reached at t1972. "
        "The isolated continuation repeats the two setup visits then keeps the initial scroll fixed. "
        "Later visits in this experiment are controlled inputs.", "",
        "D=1518 hex, DBR 06, M8/X8. The foreground scroll is (2816, 1024), the background scroll "
        "is (896, 1024), and the source tuple is (1152, 1120). The argument builder uses the background. "
        "The first angle becomes 255. Endpoint words are 239 and 271. In this setup the Intro "
        "copies source rows 192 down through 97.", "",
        "| Active visit | Clock | First staged pointer | Second staged pointer | First NMI pointer | Second NMI pointer |",
        "| ---: | ---: | ---: | ---: | ---: | ---: |"])
    for r in (first, second, third):
        lines.append(f"| {r[0]} | {r[1]:02X} | {r[18]:04X} | {r[19]:04X} | {r[20]:04X} | {r[21]:04X} |")
    lines.extend(["",
        "The first odd copy at `01:E81B` transfers eight bytes. Only the first byte of the second "
        "seven-byte descriptor changes. Its pointer word at `$0964` retains zero. The even branch copies "
        "all fourteen bytes and publishes E100 hex for the second pointer. The next odd transfer retains "
        "that word even as the right-hand data goes to E300. The test runs the actual `7E:2156` descriptor "
        "and `7E:2314` copy paths on each of these three visits. The observed NMI words are `$090D` and "
        "`$0914`. No pixel effect is inferred.", "",
        "### Checkpoint 5", "",
        "The [checkpoint helper](../native-code/x3/x3-shared-08d53f.md) takes two setup visits before "
        "the first command. It uses `$09CB` for parity, copies 192 pairs in descending order from row 192 "
        "through 1 and replaces both pointer words each time. This probe keeps the starting working X at 511 "
        "and the scroll Y at 124. Its anchor is (911, 220). Count only submissions from one. A row is "
        "called nonempty when its left byte is no greater than its right byte. This does not test the "
        "PPU mask or visible pixels.", "",
        f'The first nonempty device rows appear on submission {cp["computed"][1]}. The copied range '
        f'first includes one on {cp["staged"][1]}. It becomes empty again on {cp["staged"][2]}, '
        f'while the full result remains nonempty through {cp["computed"][2]-1}.', "",
        "## Device arithmetic", "",
        "Both program images place command 22 at SNES `02:8444`, file `010444`. With page 02 selected "
        "through `$7F4D–4E` the host writes 22 hex to `$7F4F`. The jump reaches `04:00` at `02:8800`, "
        "file `010800`. The two cartridges share this page. X1 has no CX4.", "",
        "| Register | Host port | Use |", "| --- | --- | --- |",
        "| R0 | 7F80 | X scroll in pixels, saved in R14 |",
        "| R1 | 7F83 | Y scroll in pixels |",
        "| R2 | 7F86 | X source, shifted left by eight into R12 |",
        "| R3 | 7F89 | Y source. Subtract R1 for the vertical offset |",
        "| R4 / R5 | 7F8C / 7F8F | Low angle bytes for the left and right slopes |",
        "| R6 | 7F92 | Right start bias in subpixels, added to form R13 |", "",
        "The callers clear the extension byte of each 24-bit register. `02:D9` folds an angle byte "
        "in the upper half to 255 minus that byte, then negates the 24-bit tangent. `04:05` and "
        "`04:09` shift each signed result right by eight. These two steps are stored in R8 and R9. "
        "Both accumulators advance before the first write. Negative sums clamp to zero. Subtract the "
        "scroll from the integer parts and clip each endpoint to 0 through 255. If the left position "
        "reaches the far boundary, or both lie at or left of the near boundary, `04:94` writes (255, 0).", "",
        "The height difference h is source minus scroll. C after `04:16` is set when there was no "
        "borrow. Several counters end when subtraction first sets N, so an initial value of zero "
        "still executes once. The last loop always overwrites rows 223 through 255 with (255, 0).", "",
        "| h | Advances before output | Leading disabled rows | Body iterations before final overwrite |",
        "| --- | ---: | ---: | ---: |",
        "| Negative | 1 − h | 0 | 224 |", "| Zero | 0 | 0 | 225 |",
        "| 1 through 223 | 0 | h + 1 | 225 − h |", "| At least 224 | 0 | 224 | 0 |", "",
        "## Verification", "",
        f'Each of {len(direct_result["trials"])} independent controls compares all 512 output bytes '
        f'in both games. The direct calls reached all 155 page 04 words and both outcomes at '
        f'{sum(all(v) for v in conditionals.values())} of {len(conditionals)} conditional sites across '
        "the command entry, lookup and output paths.",
        "The host replay completes the command synchronously. The probes set scroll, clock and player "
        "inputs explicitly, intercept the sound driver and exclude rendering, busy timing and a complete stage.", "",
        "In `windows.json` a direct row records the seven inputs, loop counts in the order advance, prefix, "
        "body, tail, the nonempty count and the digest of both pages. Each opening sample gives visit, "
        "clock, angle, turn, seven arguments, device and staged counts, first and last staged row, "
        "latch, two channel enables, two staged pointers and the two NMI pointers when probed. Hazard "
        "samples give visit, phase, half width, hold count, clock, previous even pair, previous odd pair, "
        "fresh pair and HP before and after. Digests include every visit.", "",
        "Configure the private USA X2 and X3 images. Run `python -B tools/parity/native_cx4_windows.py`. "
        "Optionally pass `--cx4` with the private data ROM. The default computes the bounded quarter "
        "wave independently. Add `--write` to regenerate this report and its hashes.", ""])
    return {"README.md": "\n".join(lines), "windows.json": json.dumps(report, indent=2)+"\n"}


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--cx4", type=Path, help="private CX4 data ROM")
    parser.add_argument("--write", action="store_true")
    args = parser.parse_args()
    images = {game: asm.load_game(game) for game in ("X2", "X3")}
    data = catalogue(images, data_rom(args.cx4) if args.cx4 else None)
    asm.verify(documents(data), DEST, args.write)
    print(f'Verified {len(data["direct"]["trials"])} window controls per game and six X3 traces')


if __name__ == "__main__":
    main()
