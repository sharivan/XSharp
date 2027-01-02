"""B68. Compare Rabbit and rider OBJ ownership with the X2 USA CPU and CX4.

Use --write to replace the numeric report. Never export the tile pages or OAM.
"""

import argparse
from collections import Counter
from dataclasses import dataclass
from struct import unpack
from types import SimpleNamespace

import annotated_routines as asm
from linux_movie_audit import require
import native_obj_order as obj
import native_object_programs as programs
from native_sprite_assemblies import parts
from native_x2_moth_parts import Allocation, game, opening
from native_object_pixels import opaque_points
from test_x2_bank03_rabbit import ARMOR, placed, step
from test_x2_slidame_contact import fork, Watch

DEST = asm.ROOT / "docs/parity/cloud-reviews/b68-rabbit-cockpit.md"
HOST = "79557df3ad0057453b814c19d0a5fc44f185ef4f"
X, ARMS, BODY, LEGS = 0x09D8, 0x0AE8, 0x0B08, 0x0B28
SAMPLES = (32, 40, 48, 60, 62, 65, 66, 71, 77, 84, 90, 96, 102, 109)
LOADOUTS = (0, 1, 2, 3, 15)
NAMES = {0: "Blue", 1: "Helmet", 2: "Arms", 3: "Helmet and arms", 15: "Full"}


@dataclass(frozen=True)
class Result:
    image: int
    origin: tuple
    head: tuple
    visible: int
    overlap: int
    different: int
    brown: int
    masked_brown: int
    owners: tuple
    example: tuple

    @property
    def masked(self):
        return self.visible - self.overlap


def chassis(image):
    """Resolve stage 06 set zero, executing the resource worker for key $25 only."""
    data = programs.catalogue("X2", image)
    task, batches = programs.probe_set("X2", image, data, 6, 0)
    base = task.word(0x7F804A)
    require((base, task.byte(0x7F8225), task.byte(0x7F8325)) == (1024, 0, 0x2B),
            "Changed Rabbit resource binding")
    require(bytes(task.byte(0x4A0+i) for i in range(32)) == asm.read(image, 0x05BB80, 32),
            "Expected OBJ5 palette")
    worker, _ = programs.streams.probe("X2", image, 0x25, base=base)
    require(worker.x == base+7008, "Unexpected Rabbit worker size")
    vram, valid = bytearray(65536), bytearray(65536)
    # A later descriptor invalidates overwritten bytes even for an omitted resource.
    for _, batch in batches:
        for row in batch:
            mode, dest, size, start, bank = unpack("<BHHHB", row)
            begin, end = dest*2, dest*2+size
            require((mode, bank) == (128, 127) and end <= 65536, "Unexpected scatter format")
            if base <= start and start+size <= worker.x:
                vram[begin:end] = bytes(worker.byte(0x7F0000+i) for i in range(start, start+size))
                valid[begin:end] = bytes([1])*size
            else:
                require(start+size <= base or start >= worker.x, "Partial resource")
                valid[begin:end] = bytes(size)
    require(sum(valid) == 6656, "Missing or overwritten Rabbit tiles")
    return task, vram, valid


def upload(p, vram, valid):
    """Model completion of this visit's DMA descriptors, without timing the NMI."""
    requests = []
    for a in range(0x500, 0x500+p.byte(0xA4), 8):
        source = p.word(a+5) | p.byte(a+7) << 16
        dest = p.word(a+1)
        size = p.word(a+3)
        requests.append((p.byte(a), source, dest, size))
    if requests:
        page = 0x2CB5A0 if p.byte(X+23) & 127 in (9, 10, 11, 16, 17, 18) else 0x2CB0A0
        require(requests == [(128, page, 0x6000, 512), (128, page+512, 0x6100, 512),
                             (128, page+1024, 0x6200, 256)], "Unexpected pilot transfers")
    for _, source, dest, size in requests:
        vram[2*dest:2*dest+size] = asm.read(p.image, source, size)
        valid[2*dest:2*dest+size] = bytes([1])*size
    return bool(requests)


def packed(p, ready, equipment):
    """Observe X on each real encoder entry. Check source order before projecting."""
    q = fork(ready)
    q._ram = p._ram.copy()
    slots = []
    q.trace = Watch(lambda pc: slots.append(q.x) if pc == 0xD42A else None)
    q.run(0xD25A, stop={0xD29D}, limit=12000)
    expected = [slot for bit, slot in ((4, BODY), (8, LEGS), (2, ARMS)) if equipment & bit]
    expected.extend([X, ARMOR])
    require(slots == expected and q.word(0x6627) == 64, "Changed fixed or vehicle order")
    groups = []
    for i, slot in enumerate(slots):
        b = 0x6220+16*i
        actor = obj.Submission(slot, 0x7C0 if slot == ARMOR else "fixed",
                               q.word(slot+5), q.word(slot+8), q.byte(slot+17),
                               q.byte(slot+22), q.byte(slot+23) & 127, q.byte(slot+24))
        require((q.word(b), q.word(b+2), q.byte(b+4), q.byte(b+5), q.byte(b+6),
                 q.word(b+7) | q.byte(b+9) << 16) ==
                (actor.x, actor.y, actor.attr & 63, actor.bias, actor.attr & 192,
                 obj.address("X2", p.image, actor)), "Different CPU command")
        groups.append(actor)
    attempted = sum(len(list(parts("X2", p.image, obj.address("X2", p.image, g)))) for g in groups)
    device = Allocation(p.image, None)
    counts = device.measure(q, SimpleNamespace(count=len(slots), parts=attempted), slots)
    camera = q.word(0x6621), q.word(0x6623)
    projected = obj.project("X2", p.image, groups, camera, 16)
    actual = obj.unpack(bytes(device.data[:544]))
    require(sum(row[2] for row in counts) == len(projected) == attempted and
            all(item.entry == actual[item.entry.slot] for item in projected),
            "CX4 count, geometry or attributes differ from the independent projection")
    return projected, (groups[-1].x-camera[0], groups[-1].y-camera[1])


def measure(p, ready, equipment, vram, valid):
    projected, origin = packed(p, ready, equipment)
    pixels = opaque_points(projected, vram, valid)
    owners = Counter()
    overlap = different = brown = masked_brown = 0
    pairs = []
    for (px, py), hits in pixels.items():
        top, color = hits[0]
        if top.owner == ARMOR:
            continue
        owners[top.owner] += 1
        require(color >> 4 == 9 and top.entry.priority == 2, "Unexpected pilot attributes")
        brown += color == 0x91
        chassis_hit = next(((part, c) for part, c in hits if part.owner == ARMOR), None)
        if chassis_hit:
            other, behind = chassis_hit
            require(behind >> 4 == 13 and other.entry.priority == 2, "Unexpected chassis attributes")
            overlap += 1
            if p.word(0x300+2*color) != p.word(0x300+2*behind):
                different += 1
                pairs.append((py-origin[1], px-origin[0], top.entry.slot, other.entry.slot, color, behind))
        else:
            masked_brown += color == 0x91
    require(pairs and not owners[LEGS], "Expected an overlap without visible legs")
    head, = [a.entry for a in projected if a.owner == X and a.entry.side == 16]
    return Result(p.byte(X+23), origin, (head.x+8-origin[0], head.y-origin[1]),
                  owners.total(), overlap, different, brown, masked_brown,
                  tuple(owners[k] for k in (BODY, LEGS, ARMS, X)), min(pairs))


def visits(image, resources, ready, equipment, right, *, samples=SAMPLES, controls=None, observe=measure):
    task, initial, loaded = resources
    vram, valid = initial.copy(), loaded.copy()
    p = placed(image, dx=0 if right else -1)
    p.put(0x09DD, p.word(ARMOR+5), 2)
    p.put(0x1FD0, equipment)
    for a in (0x7F8225, 0x7F8325, *range(0x4A0, 0x4C0)):
        p.put(a, task.byte(a))
    p.d = X
    p.run(0x089573, stop={0x08957F})
    p.run(0x08C335)
    turn = 0x40 if right else 0
    for t in range(samples[-1]+1):
        for a in range(0xE8, 0xEE):
            p.put(a, 0)
        if t == 32:
            p.put(X, 0x0201, 2)
        held, pressed = controls(t) if controls else ((0x100 if right else 0x200) if t >= 65 else 0, 0)
        step(p, t, held, pressed)
        if t < 32:
            require(not p.byte(ARMOR+16) & 64, "Early mount")
            continue
        require(p.pc == 0xCE9F and 0xD8DA in p.trace and opening.requests(p) == ((0x7C0, ARMOR),)
                and p.byte(ARMOR+18) == 4 and p.word(0xD893) == 0xD8DA, "Expected queue four")
        p.run(0xCE9F, stop={0xCEA8}, limit=8000)
        require(p.pc == 0xCEA8 and 0x08B3A4 in p.trace and p.word(X+49) == 0x9B46,
                "Missing rider pass")
        p.run(0xCF80)
        require(bytes(p.byte(0x420+i) for i in range(32)) == asm.read(image, 0x05B100, 32),
                "Expected OBJ1 palette")
        sent = upload(p, vram, valid)
        require(t != 32 or sent, "Missing pilot page on mount")
        for slot, group, enabled in ((ARMOR, 30, True), (X, 0x6A+(equipment & 1), True),
                                     (ARMS, 108, equipment & 2), (BODY, 109, equipment & 4),
                                     (LEGS, 110, equipment & 8)):
            require(bool(p.byte(slot)) == bool(enabled), "Unexpected active slots")
            if enabled:
                require((p.word(slot+5), p.word(slot+8), p.byte(slot+17), p.byte(slot+22),
                         p.byte(slot+23) & 127) == (p.word(ARMOR+5), p.word(ARMOR+8),
                         (0x2B if slot == ARMOR else 0x22) | turn, group, p.byte(ARMOR+23) & 127),
                        "Slot, pose or orientation mismatch")
        if t in samples:
            yield t, observe(p, ready, equipment, vram, valid)


def study(image):
    resources = chassis(image)
    ready = game.cx.Ready(image)
    require(asm.read(image, 0x08804B, 6) == bytes.fromhex("9C 02 21 9C 03 21"),
            "Check OAM rotation before using physical order")
    return {(mask, right, t): result for mask in LOADOUTS for right in (True, False)
            for t, result in visits(image, resources, ready, mask, right)}


def verify(rows):
    require(set(rows) == {(m, r, t) for m in LOADOUTS for r in (True, False) for t in SAMPLES},
            "Incomplete cockpit sample matrix")
    for (mask, right, t), item in rows.items():
        mirror = rows[mask, not right, t]
        require((item.head[0], item.head[1], item.owners, item.image, item.overlap, item.brown,
                 item.masked_brown) == (-mirror.head[0], mirror.head[1], mirror.owners,
                 mirror.image, mirror.overlap, mirror.brown, mirror.masked_brown), "Facing mismatch")
        require(item.visible == sum(item.owners) and item.overlap == item.different > 0 and
                item.example[2] < item.example[3], "Ownership or color disagreement")
        require(item.image == rows[0, right, t].image and item.origin == rows[0, right, t].origin,
                "Equipment affected the chassis")
    # The reference build's idle image test has four native X2 equipment cases.
    for mask, count, brown in ((0, 125, 0), (1, 132, 4), (2, 125, 1), (3, 132, 5)):
        a = rows[mask, True, 62]
        require((a.masked, a.masked_brown) == (count, brown), "Unexpected host mask control")


SITES = (
    (0x038778, 8, 8, "Publish $6A or $6B according to the helmet bit."),
    (0x0387A2, 16, 16, "Store $9B46 for the mounted player transfer list."),
    (0x038102, 8, 8, "Submit the Rabbit on an eligible blink visit."),
    (0x00D886, 8, 8, "Read selector $04 with D=$0CC8."),
    (0x00D88C, 8, 8, "The word at $00:D893 selects $00:D8DA."),
    (0x00D8E6, 16, 8, "Append the direct page to the fourth queue."),
    (0x018305, 8, 8, "With carry clear, add the mounted base $6C to the part ordinal."),
    (0x018311, 8, 8, "Mirror the player's image after the player pass."),
    (0x00D294, 8, 16, "Encode the active body, legs and arms."),
    (0x00D297, 8, 16, "Append the visible pilot."),
    (0x00D29A, 8, 16, "Only now read the Rabbit queue."),
    (0x08804E, 8, 16, "At $7E:204E clear OAM priority rotation before upload."),
)


def render(image, rows):
    verify(rows)
    code = []
    for bus, m, x, comment in SITES:
        op = asm.decode(image, bus, m, x)
        code.append(f"{asm.offset(bus):06X}  {asm.label(bus)}  {m:2} {x:2}  "
                    f"{op.mnemonic + ' ' + op.operand:<17} ; {comment}")
    idle = []
    for mask in LOADOUTS:
        a = rows[mask, True, 62]
        owners = " / ".join(map(str, a.owners))
        idle.append(f"| {NAMES[mask]} | {owners} | {a.visible} | {a.overlap} | {a.masked} | "
                    f"{a.brown} / {a.masked_brown} |")
    poses = []
    for t in SAMPLES:
        a, b = rows[15, True, t], rows[0, True, t]
        poses.append(f"| {t} | {a.image} | {a.origin[0]} | {a.head[0]}, {a.head[1]} | "
                     f"{b.visible} / {b.overlap} | {a.visible} / {a.overlap} |")
    full = rows[15, True, 62]
    dy, dx, front, back, color, other = full.example
    host = f"https://github.com/sharivan/XSharp/blob/{HOST}"
    return f"""# B68 · X2 Rabbit cockpit and pilot order

In the controlled Crystal Snail room, **the pilot wins the overlap with the
vehicle**. At idle, replacing that rule with an opaque chassis mask removes
{full.overlap} of the {full.visible} fully equipped pilot pixels. The first
difference is which layer supplies a dot. Neither a helmet shift nor a new
animation clock is needed to produce it.

## One dot to compare

For stage 06 event 11, right-facing, all four parts, take visit 62 with
the Rabbit and pilot on image 0 at camera-relative {full.origin}. At OAM
coordinate ({full.origin[0]+dx}, {full.origin[1]+dy}), offset ({dx}, {dy}),
slot {front} carries pilot color `${color:02X}` and slot {back} carries
chassis color `${other:02X}`. These are CGRAM indices. Both OBJs have
priority 2. The [upload path](../native-code/x2/x2-service-7e2043.md)
clears rotation. The first opaque slot wins before comparison with BG.
The two palette words differ here and at every measured overlap.

The [vehicle call order]({host}/XSharp.Objects.X2/RabbitRideArmor.Visual.cs#L49-L56)
draws X first, then the chassis. Its [render test]({host}/XSharp.Render.Tests/RideArmorPilotRenderTests.cs#L223-L244)
skips every pilot pixel already occupied by the chassis. The four
[expected idle counts]({host}/XSharp.Render.Tests/RideArmorPilotRenderTests.cs#L76-L84)
and [equipment controls]({host}/XSharp.Render.Tests/RideArmorPilotRenderTests.cs#L211-L215)
for blue, helmet, arms and both agree with that reversed order on native
tiles. The full set is an additional native control. This compares the
source contract at `{HOST[:9]}`. No Windows renderer was run here.

## Idle ownership

Each row applies to both directions. Counts cover opaque pilot pixels
after resolving conflicts among X's own layers. The mask column keeps
only those outside the opaque hull. The final pair counts the dark OBJ1
color at index `$91` under the two orders.

| Equipment | Body / legs / arms / base | Pilot first | Overlap | Hull mask | Dark, pilot / mask |
| --- | ---: | ---: | ---: | ---: | ---: |
{chr(10).join(idle)}

The legs slot produces a record when equipped but contributes no winning
dot in these samples. Inspect the [internal layer order]({host}/XSharp/Engine/Entities/PlayerRideArmorPilot.cs#L22-L25)
separately from the final chassis call.

## Boarding and first walk cycle

The head coordinate is the horizontal center and top of the main 16 by
16 helmet piece relative to the vehicle. Left negates the horizontal
offset. The blue head is one pixel lower. Y of the vehicle is 124.
Pixel pairs give total pilot dots and the subset contested by the hull.
They agree between facings. The sampled clock counts singleton visits
starting at zero. These are CPU submissions, not movie frame numbers.

| Visit | Image | Right origin X | Helmet offset | Blue / overlap | Full / overlap |
| ---: | ---: | ---: | ---: | ---: | ---: |
{chr(10).join(poses)}

## Source and scope

X2 USA SHA-1 `{asm.REVISIONS['X2']}`. Use the [stage 06 placement](../native-code/x2/x2-shared-038128.md)
at `$29:E975`. Choose initial player X equal to event X for right or
one pixel left for left. Align X to the emerging singleton, retain
the mapped floor and enable player phase 2 at visit 32. Initialize
attributes at `$08:9573` through the write to +$A2 and seed equipment
at `$08:C335`. Each visit runs the singleton, then [the rider](../native-code/x2/x2-shared-08b3a4.md),
then [the fixed parts](../native-code/x2/x2-service-08b97c.md).
Hold the facing direction from visit 65. With no hurt timer or competing
actors, `$00:CE92` reaches `$00:CEA8` and `$00:CF80` returns with byte
registers. The actors use DBR $06 and their own direct pages.
The [packet builder](../native-code/x2/x2-service-00d25a.md) uses D=0.

Selected instructions in call order, with headerless offsets and
accumulator and index widths on entry.

```asm
; File   Bus       M  X  Instruction
{chr(10).join(code)}
```

* Stage 06 set zero binds resource $25 at `$2A:B98D`. The scatter list at
  `$2A:FCEA` sends 7,008 bytes. The next resource replaces the last
  352 bytes from VRAM byte $FA00. Only the 6,656 retained bytes are
  eligible here. Missing referenced tiles fail the check.
* The [pose writer](../native-code/x2/x2-service-08c9b8.md) uses
  `$05:9B46` for the mounted pilot. The three requests at boarding
  copy 512, 512 and 256 bytes from `$2C:B0A0` onward to VRAM words
  $6000, $6100 and $6200. The palette sources for OBJ1 and OBJ5
  are `$05:B100` and `$05:BB80`. Player and Rabbit attributes are
  $22 and $2B facing left, $62 and $6B facing right.
* For {len(rows)} samples, compare each encoder address, group, image, flip,
  coordinate, tile bias and resolved pointer against the CPU output.
  The [CX4 command](../../../tools/parity/native_x2_moth_parts.py)
  reserves 16 slots in this fixture. Its resulting entries must match
  the independent [projection](../../../tools/parity/native_obj_order.py).
  The opacity check rejects scanline overload among these actors.
* Transfers are assumed complete before evaluating their corresponding
  poses. The test excludes HUD pixels, other actors, actual NMI delay,
  backgrounds and color math. Validate against a live shaft capture
  before assigning the reported screenshot to this particular cause.
  X1 and X3 have separate vehicle and pilot paths.

From XSharp with `XSHARP_TEST_ROM_X2` set, run
`python -B tools/parity/native_x2_rabbit_cockpit.py --write` to regenerate,
or omit `--write` to verify. Run the
[regression](../../../tools/parity/test_x2_rabbit_cockpit.py) separately.
"""


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--write", action="store_true")
    args = parser.parse_args()
    image = asm.load_game("X2")
    rows = study(image)
    report = render(image, rows)
    if args.write:
        DEST.write_text(report, encoding="utf-8", newline="\n")
    else:
        require(DEST.read_text(encoding="utf-8") == report, f"Stale {DEST.name}")
    print(f"B68 confirmed {len(rows)} controlled X2 cockpit comparisons")


if __name__ == "__main__":
    main()
