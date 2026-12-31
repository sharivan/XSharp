"""D-Rex in X1 USA. Keep object colors, background programs and the hit timer separate.

Run the native handlers, shadow OAM writer and display publisher in private CPU
fixtures. Only counts and identifiers leave the probe. No graphics are written.
"""
import argparse
from collections import Counter
from copy import copy, deepcopy
from functools import lru_cache

import annotated_routines as asm
import native_stage_palettes as palettes
import native_x1_flooded_pools as layers
import native_x1_oam_order as oam
import native_x1_stage_composition as video
from test_x1_stage_admission import _publish
from test_x1_fortress_victory import B, RIGHT as HEAD, REX_SHOT, FRONTIERS, STOP, _launch, _room, _scan, select

DEST = asm.ROOT / "docs/parity/cloud-reviews/b347-drex-planes.md"
ENGINE = "79557df3ad0057453b814c19d0a5fc44f185ef4f"
PRIMARY, SECONDARY = 0x1428, 0x1468
NORMAL, WHITE, CHARGE = 0x85F0A0, 0x85B7E0, 0x85F0C0
SAMPLES = (0, 16, 17, 33, 34, 35, 89, 100, 200, 245, 832, 833, 834, 864, 865,
           895, 926, 952, 958, 988, 989, 1000, 1022)
HITS = (246, 247, 248, 249, 305, 306, 307)


def require(ok, message):
    if not ok:
        raise ValueError(message)


def _bytes(cpu, at, size=32):
    return bytes(cpu.byte(at + i) for i in range(size))


def _stage(image):
    """Event 85 changes the stage row on the right side. Event 87 requests set B both ways."""
    events = layers._records(image, 11)
    require([(r.address, r.kind, r.selector, r.parameter) for r in events[85:88:2]] ==
            [(0x85A54D, 2, 0x17, 1), (0x85A55D, 2, 0x15, 0xBB)], "Unexpected room requests")
    spec = palettes.GAMES["X1"]
    req = palettes.resolve(image, spec, 11, 1, False)
    require(req.transfers == ((NORMAL, 0x3A0),), "Wrong room palette")
    colors = palettes.Reader(image, spec, 11, False)
    colors.put(spec.selector, 1)
    colors.check(spec.loader, 1, req)
    p = _room(image, 11)
    for addr, value in colors.writes:
        if 0x3A0 <= addr & 65535 < 0x3C0:
            p.put(addr, value)
    graphics = oam.ObjResource(image, 11, 11, 0x98)
    graphics.seed(p)
    require(p.byte(0x7F8398) == 0x29 and _bytes(p, 0x480, 96) == asm.read(image, 0x85CAC0, 96),
            "Set B no longer stages OBJ 4, 5 and 6 together")
    p.put(0xC0, 0x17)
    return p, graphics


def _lower(image):
    """Count actual opaque, high-priority BG2 pixels in the scene around the pivot."""
    front, back = (layers.Layer(image, 11, plane) for plane in (False, True))
    chars, resource = layers._characters(image, 11, layers.jobs.catalogue("X1", image),
                                        layers.tiles.catalogue("X1", image), layers._patterns(image))
    require(back.grid[2:4] == [1, 0], "Changed BG2 scene placement")
    pixels = {}
    for y in range(256):
        for x in range(512, 1024):
            word, _ = back.descriptor(x, y)
            ink = layers._ink(chars, word, x, y)
            if ink:
                require(word >> 10 & 15 == 13, "Expected BG2 high, palette 5")
                pixels[x, y] = ink
    require(pixels, "Empty jaw")
    # At the resting camera point, $FFFF is signed -1. SNES BG line
    # counting and a host viewport can differ by a line. Check both.
    counts = []
    for line in (0, 1):
        values = Counter()
        for x, y in pixels:
            fx, fy = 4352 + x - 530, 512 + y + 1 - line
            word, _ = front.descriptor(fx, fy)
            values["high" if word & 8192 else "low"] += bool(layers._ink(chars, word, fx, fy))
        counts.append((values["low"], values["high"]))
    xs, ys = zip(*pixels)
    differing = {}
    for source in (WHITE, CHARGE):
        base, alt = (asm.read(image, addr, 32) for addr in (NORMAL, source))
        differing[source] = sum(base[2*i:2*i+2] != alt[2*i:2*i+2] for i in pixels.values())
    return dict(bounds=(min(xs), min(ys), max(xs), max(ys)), count=len(pixels), overlaps=counts,
                center=back.descriptor(722, 152), changes=differing, resource=resource)


def _shot(graphics, q, parts):
    """Compare an OBJ 5 shot against a control using just the first 16 colors of the set."""
    if not parts:
        return 0, 0
    require(all((part.palette, part.priority) == (5, 2) for part in parts), "Wrong blast attributes")
    # ObjResource normally restricts callers to the first row. The set
    # here staged all three, verified against their sources in _stage.
    view = copy(graphics)
    view.palette = 5
    visible = {}
    for part in parts:
        for point, color in view.sample(part):
            visible.setdefault(point, color)
    changed = sum(q.word(0x300 + 2*i) != q.word(0x300 + 2*(i-16)) for i in visible.values())
    return len(visible), changed


def _display(p, graphics, t):
    """Run the two publishers on copies so only selected observations need to be displayed."""
    q = deepcopy(p)
    select(q, 0)
    packed = oam.pack(q)
    oam.cross_check(q, packed)
    head = packed.parts(HEAD)
    require(not packed.parts(B), "Lower actor submitted an OBJ")
    require(all((part.palette, part.priority) == ((q.byte(HEAD+17) >> 1) & 7, 3) for part in head),
            "Unexpected head OAM")
    shots = []
    for addr in (PRIMARY, SECONDARY):
        pieces = packed.parts(addr)
        if pieces:
            shots.append((addr, q.byte(addr+2), q.byte(addr+23) & 127, len(pieces), *_shot(graphics, q, pieces)))
    scroll = q.word(0xB8), q.word(0xBA)
    require(scroll == (q.word(0x1E8D), q.word(0x1E90)), "Scroll shadow mismatch")
    tm = q.byte(0xC0)
    _publish(q)
    for port, value in zip((0x210F, 0x2110), scroll):
        require(video._port(q, port) == [value & 255, value >> 8], "BG2 publication mismatch")
    require(video._port(q, 0x212C) == [tm], "Screen enable mismatch")
    return dict(t=t, screen=tm, scroll=scroll, position=(p.word(B+5), p.word(B+8)),
                head=(p.byte(HEAD+17), p.byte(HEAD+23) & 127, len(head)), shots=shots)


def _follow_up(p, t):
    """A separate centered pellet on each copy. Preserve the receiver's timer, row and HP."""
    q = deepcopy(p)
    hp = q.byte(HEAD+39)
    _launch(q, HEAD, q.word(HEAD+5)-1, q.word(HEAD+8)-4, 0xD59D, hp=hp)
    _scan(q, t)
    require(0x849E10 in q.trace, "Pellet did not reach the receiver")
    return (hp & 127) - (q.byte(HEAD+39) & 127), q.byte(HEAD+53), q.byte(HEAD+40)


def _hit(p, graphics):
    _launch(p, *REX_SHOT, hp=12)
    samples, repeat, sources = {}, {}, []
    for t in range(246, 308):
        if t in (247, 248, 305, 306, 307):
            repeat[t] = _follow_up(p, t)
        _scan(p, t)
        calls = [pc for pc in p.trace if pc in (0x88BD71, 0x88BD90)]
        source = {(): None, (0x88BD71,): NORMAL, (0x88BD90,): WHITE}[tuple(calls)]
        writes = [addr & 65535 for addr, _ in p.writes if 0x300 <= addr & 65535 < 0x500]
        require(writes == (list(range(0x3A0, 0x3C0)) if source else []), "Wrong destination")
        require(_bytes(p, 0x3A0) == asm.read(p.image, source or NORMAL, 32), "Unexpected BG palette 5 colors")
        sources.append(source)
        if t in HITS:
            record = _display(p, graphics, t)
            samples[t] = (p.byte(HEAD+39) & 127, p.byte(HEAD+40), p.byte(HEAD+53),
                          *record["head"], source)
    return samples, repeat, sources


def _defeat(p, graphics):
    """Observe both actors with the same full small-effect pool as the original timing fixture."""
    _launch(p, *REX_SHOT)
    ending = {}
    unchanged = 0
    for t in range(246, 738):
        _scan(p, t)
        if 289 <= t <= 543:
            require(0x84A4C6 in p.trace, "Missing burst request")
            require(_bytes(p, 0x3A0) == asm.read(p.image, NORMAL, 32) and
                    _bytes(p, 0x480, 96) == asm.read(p.image, 0x85CAC0, 96), "Component colors changed")
            require((p.byte(HEAD+17), p.byte(HEAD+23), p.byte(0xCA)) == (0x39, 0x98, 0),
                    "Burst appearance changed")
            unchanged += 1
        if t in (246, 287, 288, 292, 543, 544, 551, 561, 735, 736, 737):
            row = _display(p, graphics, t)
            require(row["scroll"] == (530, 65535), "Unexpected ending scroll")
            ending[t] = (*row["head"], row["screen"], p.byte(0xCA), p.byte(0xAA1))
    return ending, unchanged


@lru_cache(maxsize=1)
def describe(image):
    p, graphics = _stage(image)
    samples, selectors, row_changes = {}, [], []
    for t in range(max(SAMPLES) + 1):
        select(p, 0)
        p.put(0xB9C, t)
        for addr in (0xA3, 0xA5, 0xA6, 0x1F25, 0xBD4, *range(0xE7, 0xEE)):
            p.put(addr, 0)
        p.run(0x80D24D, stop=(STOP, *FRONTIERS), limit=30000,
              hooks={0x8087B0: lambda cpu: selectors.append((t, cpu.a & 255))})
        require(p.pc == STOP and (p.s, p.db, p.m, p.ix) == (0x1FF, 0x86, 8, 8), "Incomplete actor pass")
        if 0x88BD84 in p.trace or 0x88BD71 in p.trace:
            source = CHARGE if 0x88BD84 in p.trace else NORMAL
            require(_bytes(p, 0x3A0) == asm.read(image, source, 32), "Wrong volley color program")
            row_changes.append((t, source))
        if t == 245:
            hits, repeat, sources = _hit(deepcopy(p), graphics)
            ending, unchanged = _defeat(deepcopy(p), graphics)
        if t in SAMPLES:
            samples[t] = _display(p, graphics, t)
    # The last secondary image is cut off by the left edge. Repeat just
    # the OAM pass on a copy at screen center to compare the whole crop.
    centered = deepcopy(p)
    select(centered, 0)
    for offset, coord in ((5, 4352 + 128), (8, 512 + 112)):
        centered.put(SECONDARY + offset, coord)
        centered.put(SECONDARY + offset + 1, coord >> 8)
    parts = oam.pack(centered).parts(SECONDARY)
    crop = (p.word(SECONDARY + 5) - 4352, p.word(SECONDARY + 8) - 512,
            len(parts), *_shot(graphics, centered, parts))
    return dict(lower=_lower(image), samples=samples, hits=hits, repeat=repeat, sources=sources, crop=crop,
                selectors=selectors, row_changes=row_changes, ending=ending, unchanged=unchanged)


def render(report):
    room = report["samples"]
    jaw = report["lower"]
    engine = f"https://github.com/sharivan/XSharp/blob/{ENGINE}"
    actor = engine + "/XSharp.Bosses.X1"
    cues = report["selectors"]
    anchors = (0x85A565, 0x86B0EB, 0x88BF48, 0x88C2FB, 0x80D55D, 0x88B689, 0x88B761, 0x88BD97,
               0x828011, 0x88BDB4, 0x80D6BD, 0x88BC30, 0x8083D9)
    addresses = "\n".join(f"| `{asm.label(at)}` | `{asm.offset(at):06X}` | {meaning} |"
                          for at, meaning in zip(anchors, (
                              "Stage 11 placement 88", "Stage 11 object set 11", "Lower jaw",
                              "Save old scroll and publish D", "Consume the lower jaw anchor", "Upper jaw",
                              "Hit reaction", "Charging alternation", "Background palette loader",
                              "Both hostile projectile records", "OAM writer", "Final light ramp",
                              "Ordinary display publisher"), strict=True))
    rows = []
    for t in (0, 16, 17, 33, 34, 35, 89, 100, 200, 245):
        r = room[t]
        x, y = r["scroll"]
        rows.append(f'| {t} | `${r["screen"]:02X}` | {x} | {y if y < 32768 else y-65536} | '
                    f'{r["position"][0]}, {r["position"][1]} | {r["head"][2]} |')
    hits = []
    for t, (hp, receiver, timer, attr, pose, pieces, source) in report["hits"].items():
        program = f'`${asm.label(source)}`' if source else "unchanged"
        hits.append(f"| {t} | {hp} | {receiver} | {timer} | `${attr:02X}` | {pose} | {pieces} | {program} |")
    shots = []
    for t, sample in room.items():
        for slot, phase, image, count, pixels, changes in sample["shots"]:
            shots.append(f"| {t} | `${slot:04X}` | `${phase:02X}` | {image} | {count} | {pixels} | {changes} |")
    defeat = [f"| {t} | {pose} | {parts} | `${tm:02X}` | `${math:02X}` | {hdma} |"
              for t, (_, pose, parts, tm, math, hdma) in report["ending"].items()]
    return f"""# B346–350 · D-Rex's lower jaw, hit feedback and blast colors

X1 USA 1.0, SHA-1 `{asm.REVISIONS['X1']}`. Stage 11 places the
[lower jaw](../native-code/x1/x1-actor-62.md) at (4576,640). It moves a BG2
scene. The [head](../native-code/x1/x1-actor-61.md) and both
[blast records](../native-code/x1/x1-pool-f793-2a.md) use OBJ. The ordinary
head, charging head and blast use **three distinct rows** from one load.

Here t0 is the first actor pass. The camera is fixed at (4352,512).
The [room fixture](../../../tools/parity/test_x1_fortress_victory.py) supplies
a stationary player, seed `$1234` and a full small-effect bank. The no-hit
control runs from `$80:D24D` to `$80:D2A0`. Two copies after t245 take a
real pellet centered at (4543,635) with 12 HP or 1 HP supplied to the head.
Those copies use the ordinary enemy scan from `$80:D267`. Times are admitted
CPU passes. Display requests and prepared pixels do not establish live timing.

## B346 and B347 · Which plane to inspect

On the right of event 85 the stage loader uses selector 1, which copies
`$85:F0A0` to background row 5 at `$03A0`. Event 87 requests set 11 in both
directions. The probe seeds those verified loads and main-screen mask
`$17`. The two setup sweeps explicitly disable BG2 at `$88:BFA9`.
`$88:BFD9` restores bit 1 **before** the first active anchor update.

| t | $212C | BG2 X | BG2 Y | Lower X, Y | Head OAM pieces |
| ---: | --- | ---: | ---: | --- | ---: |
{chr(10).join(rows)}

The actor writes its slot `$0E68` to `$1F2E` after saving the old scroll in
`$1EAA/$1EAC`. With M16 and X16, `$80:D55D` computes each component as
pivot + camera − integer actor position. The pivot is (722,152) at offsets
`+$12/+$14`. The routine clears the slot pointer. `$80:DF13` and `$80:DF18`
publish the new words to `$B8/$BA`. The display pass sends both bytes of each
word to `$210F/$2110`. The resting Y is `$FFFF`, or −1.

In the two BG2 scene columns spanning X 512–1023 on row zero, only scene 1
in column 2 contributes ink. Stage resource `${jaw['resource']}` gives
**{jaw['count']:,} opaque pixels** within X {jaw['bounds'][0]}–{jaw['bounds'][2]},
Y {jaw['bounds'][1]}–{jaw['bounds'][3]}. All are high-priority palette 5.
The pivot reads `${jaw['center'][0]:04X}` at `${asm.label(jaw['center'][1])}`.
At the resting scroll every one covers low BG1, none covers high BG1, for
both tested line origins. In mode `$09` BG2 high beats BG1 low. This test
excludes sprites, BG3, windows and shake. Check scene column 2 directly
before trying to change the already matching active scroll formula in
[DRexRoom]({actor}/DRexRoom.cs#L42-L49). A two-column repeat would read
column zero. The controller requests no repeat. The actual Windows draw is open.

The CPU command boundary receives `${cues[0][1]:02X}` at t{cues[0][0]}
and `${cues[1][1]:02X}` at t{cues[1][0]} from `$88:C041` and `$88:C10C`.
The fixture substitutes the command sink at `$80:87B0`. Audible playback
and track ownership are outside this check.

## B348 · Head first, background next

The normal actor scan uses M8, X8 and DBR `$86`. Set 11 places `$29` at
`$7F:8398`. With D = `$0EA8`, the [head listing](../native-code/x1/x1-actor-61.md)
has these separate operations.

```asm
88:B6BC  LDA $7F8398    ; Load the placement metadata.
88:B6C0  ORA #$30       ; Select OBJ priority 3.
88:B6C2  STA $11        ; Live attribute $39, OBJ row 4.
88:B6C4  STA $36        ; Saved value for even counts and expiry.
88:B774  LDA #$0E       ; Accepted nonlethal hit, after row 5 selection.
88:B776  TRB $11        ; Clear palette bits, leaving priority and tile page.
88:B7A7  LDA $35        ; Remaining count after the decrement.
88:B7A9  LSR A          ; Carry receives the low bit.
88:B7AA  BCC $B7B3      ; Even restores $36. Odd selects the light row.
```

| t | HP | Damage row | +$35 | +$11 | Image | Head pieces | BG palette 5 source written |
| ---: | ---: | ---: | ---: | --- | ---: | ---: | --- |
{chr(10).join(hits)}

The damage row `+$28` is independent of both color selectors. A second
centered pellet on independent copies removes no HP at t247, t248, t305
or t306. At t306 the receiver still sees row 5 **before** the counter
reaches zero. At t307 it removes one HP and reloads 60. The table above
continues without that extra pellet. `$88:BD90` passes byte Y = `$A4` and
`$88:BD71` passes word Y = `$019C` to the
[palette loader](../native-code/x1/x1-service-828011.md). The row change
affects {jaw['changes'][WHITE]:,} of the {jaw['count']:,} opaque jaw pixels
before any other layer is applied.

## B349 · Release-time palette control

Object set 11 uses graphics `$98` and palette selector `$01DA` with
displacement 64. Its descriptor at `$86:880B` transfers **48 words**.
OBJ 4 starts at `$85:CAC0`, OBJ 5 at `$85:CAE0`, OBJ 6 at `$85:CB00`.
On the uninterrupted volley, `$88:BD97` alternates head `$3D` on odd
passes and `$39` on even passes. BG palette 5 alternates `$85:F0C0`
and `$85:F0A0` on t833–952, changing {jaw['changes'][CHARGE]:,} lower pixels.
This is distinct from the hit reaction. Each projectile overwrites its
inherited attribute with `$EB` at `$88:BDD1`. Every sampled shot piece
uses OBJ 5, priority 2, through the [OAM writer](../native-code/x1/x1-service-8280b4.md).

| t | Slot | Phase | Image | Pieces | Opaque pixels | Changed with OBJ 4 |
| ---: | --- | --- | ---: | ---: | ---: | ---: |
{chr(10).join(shots)}

The comparison keeps the first opaque piece per pixel within each
projectile and changes only the color row. It excludes inter-actor overlap.
At [XSharp `{ENGINE[:9]}`]({engine}/build/X1FortressActors.targets#L9-L11)
the group uses the same palette selector, but
[the build task]({engine}/build/X1ActorResources.targets#L74-L75)
copies only 32 bytes. [The art comparison]({engine}/XSharp.Tests/X1OceanArtTests.cs#L57-L69)
also uses the first row. [DRexShot]({actor}/DRexShot.cs#L20-L23) labels
the projectile 5, which alone cannot supply the second row's colors.
[DRexHead]({actor}/DRexHead.cs#L24-L28) reports 5 or 0 and the
[charging step]({actor}/Controllers/DRexHeadControl.cs#L373-L380)
uses the Flash flag. Compare the resource bytes and row selection separately.
This is a source comparison against the pinned revision, without a host run.

## B350 · Lethal control

| t | Head image | Head pieces | $212C | $2131 | $0AA1 |
| ---: | ---: | ---: | --- | --- | ---: |
{chr(10).join(defeat)}

During the {report['unchanged']} head burst passes t289–543 the head retains
`$39`, image 24. The three loaded OBJ rows and BG palette 5 retain their
initial values. The later `$3F` enables additive color math. The
[strip producer test](../../../tools/parity/test_x1_strip_flash.py) follows
the scanline buffer. A single [layout fade]({actor}/DRexRoom.cs#L246-L253)
does not describe that spatial distribution. The last head submission
precedes BG2 removal. The experiment cannot rule out another scheduler
task darkening the body while bursts run. The free-slot explosion colors,
full display order and visible defeat remain open.

## Source locations and reproduction

| X1 bus | Headerless file | Role |
| --- | --- | --- |
{addresses}

Use the X1 ROM path from [the routine index](../native-code/README.md).
Run `python -B tools/parity/native_x1_drex_planes.py --write` to regenerate,
omit `--write` to verify and run `python -B tools/parity/test_x1_drex_planes.py`
for the regression cases. These selectors and rows are specific to X1.
No X2 or X3 behavior is inferred.
"""


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--write", action="store_true")
    args = parser.parse_args()
    content = render(describe(asm.load_game("X1")))
    if args.write:
        DEST.write_text(content, encoding="utf-8")
    elif DEST.read_text(encoding="utf-8") != content:
        raise SystemExit(f"Stale report: {DEST}")
    print("Checked X1 D-Rex planes, receiver timing and projectile palette selection.")
