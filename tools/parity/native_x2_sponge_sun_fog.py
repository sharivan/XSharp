"""B207. Wire Sponge sun, fog and automatic return at one pedestal in X2 USA."""
import argparse
from collections import Counter
from hashlib import sha256
import json
from pathlib import Path

import annotated_routines as asm
from linux_movie_audit import require
from managed_clock_control import run_control
from managed_field_symbols import SYMBOL_CHECK, documents
from native_probe import Probe, X
import native_resource_streams as streams
import native_x2_wire_seed as wire
from test_x2_croaker_weather import markers as enemy_markers
from test_x2_weather_commands import PUBLIC
from test_x2_weather_orbs import BODY, REFRESH, SMALL, admit, advance, cross, fork, launch, markers, ring, table
from test_x2_weather_rows import data

DEST = asm.ROOT / "docs/parity/cloud-reviews/b207-sponge-sun-fog"
REVISION = "ce0f310a6cdcdf87e155493f6df2f85840e8997f"
SOURCES = ("XSharp.Gameplay.X2/WeatherSelectionController.cs", "XSharp.Gameplay.X2/X2WeatherTransition.cs",
           "XSharp.Gameplay.X2/X2WeatherCommands.cs", "XSharp.Gameplay.X2/X2WeatherSelection.cs",
           "XSharp/Engine/X2StormColor.cs")
VISITS = 881


def digest(rows):
    return sha256(json.dumps(rows, sort_keys=True, separators=(",", ":")).encode("ascii")).hexdigest()


def word(blob, at):
    return blob[at] | blob[at+1] << 8


def header(pointer):
    return (bytes([0xA0])+pointer.to_bytes(2, "little"))*7+bytes(2)


def recording(root):
    """Check the low-WRAM staging/published lists on either side of each NMI."""
    ref = wire.reference(wire.BASIC)
    frames = wire.slope.frames(Path(root), ref)
    slot = wire.OWNER
    held, opening, closing = [], [], []
    count = bright = shown = 0
    for t in range(1, len(frames)):
        old, new = frames[t-1:t+1]
        active = new[slot+2] == 2
        if active:
            count += 1
            intensity = 12-new[slot+30]
            bright += intensity == 12
            require(tuple(new[a] & 31 for a in (0xCB, 0xCC, 0xCD)) ==
                    (intensity, intensity, intensity//2), "Captured fixed color changed")
            require([new[a] for a in (0xC1, 0xC2, 0xC7, 0xC9, 0xCA, 0xCE, 0xCF, 0xB4)] ==
                    [19, 0, 0, 0, 19, 10, 9, 15], "Different solar screen settings")
            page = 68*(1-new[slot+15])
            for start, pointer in ((0x966, 0xD044), (0x986, 0xD0CC)):
                require(new[start:start+23] == header(pointer+page), "Different staging list")
        require(new[0xC4] == (48 if old[slot+2] == 2 else 0), "Display mask handoff")
        if active and not new[0xC4]:
            opening.append(t)
        if new[0xC4]:
            shown += 1
            if not active:
                closing.append(t)
            frozen = new[0x09CB] == old[0x09CB]
            if frozen:
                held.append(t)
            for at in (0x916, 0x936):
                start = at if frozen else at+0x50
                require(new[at:at+23] == old[start:start+23], "Different published list")
    return dict(samples=len(frames), sunny=count, bright=bright, enabled=shown, opening=opening,
                closing=closing, held=held, sha256=ref["scene_sha256"])


def fog_source(image):
    """Run the two resource workers and reduce the first BG3 page to 224 local rows."""
    q = Probe(image, db=6)
    q.put(0x1FAD, 2)
    selectors = []
    q.run(0x009DA9, stop={0x009DCC}, hooks={0x00AFB6: lambda c: selectors.append(c.y), 0x00815F: lambda c: None})
    require(selectors == [32, 104, 110] and q.byte(0xC1) == 19, "Different stage resource requests")
    pages = []
    for selector, address, key, source, size, destination in (
            (0x68, 0x06F9BB, 0x86, 0x26DD1C, 4096, 0x8800),
            (0x6E, 0x06F9CD, 0x2A, 0x1FAB2B, 1024, 0x8000)):
        pointer = int.from_bytes(asm.read(image, 0x06F831+selector, 2), "little")
        listing = asm.read(image, address, 6)
        require(0x060000+pointer == address and
                (listing[0], word(listing, 1), word(listing, 3), listing[5]) == (key, size, destination, 255),
                "Different stage page")
        require(streams.descriptor("X2", image, key)[1:] == (source, size), "Different stream")
        worker, _ = streams.probe("X2", image, key)
        pages.append(data(worker, 0x7F0000, size))
    grid, chars = pages
    maps = [word(grid, k) for k in range(0, 2048, 2)]
    require(all((m & 0x3C00) == 0x2800 and (m & 1023) < 48 for m in maps), "Unexpected map family")

    def index(x, y):
        tile = maps[32*(y >> 3)+(x >> 3)]
        row = (y & 7) ^ (7 if tile & 0x8000 else 0)
        bit = (x & 7) ^ (0 if tile & 0x4000 else 7)
        planes = word(chars, (tile & 1023)*16+row*2) >> bit
        return (planes & 1) | ((planes >> 7) & 2)

    rows = [bytes(index(x, y) for x in range(256)) for y in range(1, 225)]
    flips = Counter(m >> 14 for m in maps)
    require([flips[i] for i in range(4)] == [833, 167, 22, 2], "Changed tile orientation")
    return rows


def stage(image):
    # The original camera crossings also seed owner position. Keep the camera
    # fixed thereafter, with a half-speed BG2 and the ordinary outdoor shadows.
    p = admit(table(image), markers(image), 0)
    p.d, p.db = 0, 0
    p.run(0x00801A, stop={0x008047}, limit=5200)
    p.d, p.db = 0, 6
    for address, value in ((0x1E9D, 296), (0xB5, 592), (0xB7, 736), (0xB9, 296), (0xBB, 368)):
        p.put(address, value, 2)
    for address, value in ((0xB4, 15), (0xC1, 19), (0xC3, 0xB1), (0xC8, 128), (0xCE, 10), (0xCF, 9)):
        p.put(address, value)
    p.put(0xCB, 0xE0E0E0, 3)
    return p


def publish(p):
    """Only the palette request, port shadows, channel programming and normal publish path."""
    old = (p.d, p.db, p.p, p.a, p.x, p.y)
    p.d, p.db = 0, 0
    p.p &= ~X
    p.run(0x7E2079, stop={0x7E213D}, limit=1000)
    regs = [(a, v) for a, v in p.writes if 0x2100 <= a < 0x4400]
    fixed = [v & 31 for a, v in regs if a == 0x2132]
    palette = (0x420B, 1) in regs
    if palette:
        require(all(entry in regs for entry in ((0x2121, 0), (0x4301, 0x22), (0x4302, 0),
                                                (0x4303, 3), (0x4305, 0), (0x4306, 2))), "Palette DMA request")
    p.run(0x7E2156, limit=1200)
    emitted = [(a, v) for a, v in p.writes if 0x4300 <= a < 0x4400]
    p.run(0x7E2314, limit=400)
    gates = [(a, v) for a, v in p.writes if a in (0x420C, 0x2100, 0x212C, 0x212D)]
    require(gates == [(a, p.byte(s)) for a, s in ((0x420C, 0xC4), (0x2100, 0xB4), (0x212C, 0xC1), (0x212D, 0xC2))],
            "Different publish path")
    p.d, p.db, p.p, p.a, p.x, p.y = old
    mask = p.byte(0xC4)
    require(mask in (0, 32, 48), "Unrelated channel enabled")
    entries = ((5, 13, 0x0916, 0xD044), (4, 15, 0x0936, 0xD0CC)) if mask == 48 else (
        ((5, 17, 0x0916, 0xD044),) if mask == 32 else ())
    program, offsets = [], []
    for channel, port, src, pool in entries:
        program.extend((0x4300+16*channel+i, v) for i, v in zip(
            (0, 1, 2, 3, 4, 7), (0x42, port, src & 255, 9, 0, 0x7F), strict=True))
        start = pool+68*(1-p.byte(SMALL+15))
        require(data(p, src, 23) == header(start), "Unexpected published HDMA page")
        offsets.append([p.word(0x7F0000+start+2*i) for i in range(32)])
    require(emitted == program, "Different indirect channel descriptors")
    require(len(fixed) == 3 and all((port, p.byte(source)) in regs for port, source in
            ((0x2105, 0xCF), (0x2109, 0xCE), (0x210C, 0xC7), (0x2130, 0xC9), (0x2131, 0xCA))),
            "Changed color math")
    return mask, fixed, palette, offsets


def channels(p, phase, mask, offsets, age, waves):
    """Reconstruct all 32 line values independently from ROM tables and current counters."""
    sun, distant, mist = waves
    seq = [(phase+y) % 32 for y in range(32)]
    if mask == 48:
        shift = p.byte(SMALL+30)
        foreground = [592+sun[i] for i in seq]
        background = [296+(distant[i] >> shift) for i in seq]
        require(offsets == [foreground, background], "Sun scroll")
    if mask == 32:
        require(p.word(SMALL+4) == 0x8000+32*(age+1) and p.word(0xBF) == 0, "Fog displacement")
        base = 296+p.byte(SMALL+5)
        require(offsets == [[(base+mist[i]) & 255 for i in seq]], "Fog scroll")


def shift_misses(rows, offsets, alt, colors):
    # Compare the same 256 hardware indices after two horizontal shifts. For
    # equal palette entries, index differences need not affect the operand.
    dots = visible = 0
    for y, line in enumerate(rows):
        delta = (alt[y & 31]-offsets[y & 31]) & 255
        if delta:
            shifted = line[delta:]+line[:delta]
            count = sum(a != b for a, b in zip(line, shifted))
            dots += count
            if len(set(colors)) == 3:
                visible += count
            elif len(set(colors)) == 2:
                visible += sum(colors[a-1] != colors[b-1] for a, b in zip(line, shifted))
    return dots, visible


def fog_colors(image, age):
    # Entry/exit publish before the 12 component bytes change. The first
    # decrement is one visit after exit starts, owing to the retained divider.
    target = asm.read(image, 0x06E9C9, 12)
    rgb = [max(0, min(age//2, v)-max(0, (age-470)//2)) for v in target]
    return [rgb[i] | rgb[i+1] << 5 | rgb[i+2] << 10 for i in (0, 3, 6)]


def managed(build):
    request = list(documents(build, SOURCES, revision=REVISION))
    lines = run_control(Path(build), PROGRAM, request, x2_gameplay=True)
    rows = [list(map(int, x.split())) for x in lines]
    require(len(rows) == VISITS and all(len(r) == 8 for r in rows), "Missing managed observations")
    return rows


PROGRAM = r"""#nullable disable
using XSharp.Engine;
using XSharp.Gameplay.X2;
""" + SYMBOL_CHECK + r"""
_ = hidden;
_ = tests;
var owner = new WeatherSelectionController();
var field = typeof(WeatherSelectionController).GetField("transition", instance);
var weather = (X2WeatherTransition)field.GetValue(owner);
weather.SeedRain(176);
for (int t = 0; t <= 880; t++)
{
    if (t == 96) owner.RequestClimate(10);
    if (!X2WeatherSelection.TrySelect(695, 854, () => 0, out byte candidate, out byte region)
        || candidate != 2 || region != 6)
        throw new InvalidDataException("Selection changed");
    weather.Advance(region, candidate, (byte)t, () => true);
    int display = ((IX2StormDisplay)owner).StormFrame.HasValue ? 1 : 0;
    Console.WriteLine($"{owner.AppliedWeather} {weather.Action} {weather.Phase} {weather.Hold} {weather.Toggle} {weather.RowTimer} {weather.RefreshBudget} {display}");
}
"""


def branch(p, event, t):
    """Probe a fresh admission at marker 7, with no changes to the weather run."""
    q = fork(p)
    cross(q, event)
    require((q.word(0x0D58), q.byte(0x0D62), q.word(0x0D64)) == (1, 0x17, 0xFA25),
            "No Croaker at the marker")
    for address in (0x1E5D, 0x1E60, 0x1E7A, 0x1E7C):
        q.put(address, p.word(address), 2)
    route, _ = advance(q, t)
    require(route.index(0x07A65E) < route.index(0x00D008), "Changed admission order")
    veto = 0x07A665 in route
    require(veto == (p.byte(0x1F53) == 2) and q.byte(0x0D58) == q.byte(0x7EFA25) == int(not veto),
            "Different admission")
    return [t, p.byte(0x1F53), q.byte(0x1F53), int(not veto)]


def study(image):
    p = stage(image)
    surface = fog_source(image)
    histogram = Counter(b"".join(surface))
    require(histogram[0] == 0, "Unexpected transparent fog")
    event = enemy_markers(image)[0][1]
    require((event.index, event.x, event.y) == (7, 656, 884), "Different adjacent marker")
    waves = [asm.read(image, start, 32) for start in (0x06E9A9, 0x06E989, 0x06E969)]
    state, changes, tests, graphics, uploads, lights, pending = [], [], [], [], [], [], []
    misses, mask_counts = [], Counter()
    last, last_light, last_queue = None, None, None
    for t in range(VISITS):
        if t in (22, 142, 226, 227, 726, 727, 728, 810, 811):
            tests.append(branch(p, event, t))
        if t == 96:
            require(launch(p, image, 2) == 7, "Expected ordinary Crystal Hunter")
        phase = p.word(SMALL+12) if t not in (21, 226, 810) else 0
        tr, choices = advance(p, t, capture=True)
        require(choices == [(2, 6)] and (0x04993D in tr) == (t == 96), "Unexpected selector or contact")
        if t == 96:
            require(tr.index(0x04993D) < tr.index(0x07FD27) < tr.index(0x00D008)
                    and (p.byte(0x1F2F), p.byte(BODY+57), p.word(REFRESH)) == (7, 60, 599),
                    "Changed weapon request")
        mask, fixed, palette, offsets = publish(p)
        age = t-226
        channels(p, phase, mask, offsets, age, waves)
        mask_counts[mask] += 1
        if 0x07FDA2 in tr:
            require(palette, "Missing full CGRAM request")
            uploads.append(t)
        colors = [p.word(0x0312+2*i) for i in range(3)]
        if mask == 32:
            require((p.byte(0xC2), p.byte(0xC9), p.byte(0xCA), p.byte(0xCE), p.byte(0xC7)) ==
                    (4, 2, 19, 10, 0) and phase == age//3, "Unexpected fog setup or divider")
            require(colors == fog_colors(image, age), f"Different fog ramp at {t}")
            # Only change the divider used after the initial three visits.
            delayed = 0 if age < 3 else 1+(age-3)//5
            other = [(296+p.byte(SMALL+5)+waves[2][(i+delayed) & 31]) & 255 for i in range(32)]
            misses.append([t, *shift_misses(surface, offsets[0], other, colors)])
        elif mask == 48:
            intensity = 12-p.byte(SMALL+30)
            require((p.byte(0xC2), p.byte(0xC9), p.byte(0xCA)) == (0, 0, 19)
                    and fixed == [intensity, intensity, intensity//2], "Unexpected sun brightness")
        if t == 726:
            require(not mask and 0x07FD21 in tr and 0x07FE46 in tr and not any(colors)
                    and p.byte(0xC2) == 4, "Missing final fog row calculation")
        state.append([p.byte(0x1F53), p.byte(SMALL+2), p.byte(SMALL+3), p.byte(SMALL+31),
                      p.byte(SMALL+15), p.word(SMALL+20), p.word(REFRESH)])
        signature = [*state[-1][:3], mask]
        if signature != last:
            changes.append([t, *signature, state[-1][3], p.byte(PUBLIC)])
            last = signature
        if p.byte(0xB4) != last_light:
            lights.append([t, p.byte(0xB4)])
            last_light = p.byte(0xB4)
        queue = list(ring(p))
        if queue != last_queue:
            pending.append([t, queue])
            last_queue = queue
        graphics.append([fixed, p.byte(0xB4), p.byte(0xC1), p.byte(0xC2), p.byte(0xC9), p.byte(0xCA),
                         mask, colors, offsets])
    require(len(misses) == 500 and [r[0] for r in misses] == list(range(226, 726)), "Fog length")
    out = dict(rom=asm.REVISIONS["X2"], states=digest(state), graphics=digest(graphics), changes=changes,
               brightness=lights, queue=pending, croaker=tests, uploads=uploads,
               maskCounts=[mask_counts[k] for k in (0, 48, 32)], pixels=[histogram[k] for k in range(4)],
               misses=dict(digest=digest(misses), dots=sum(r[1] for r in misses), colors=sum(r[2] for r in misses),
                           rows=sum(r[1] != 0 for r in misses), colored=sum(r[2] != 0 for r in misses),
                           first=next(r for r in misses if r[1]), firstColor=next(r for r in misses if r[2]),
                           peak=max(misses, key=lambda r: r[2])))
    return out, state


def compare(native, host):
    require(len(native) == len(host) == VISITS, "Weather record length")
    different = [[t for t, (a, b) in enumerate(zip(native, host, strict=True)) if a[i] != b[i]] for i in range(7)]
    return dict(revision=REVISION, visits=len(host), digest=digest(host),
                columns=[len(ts) for ts in different], display=sum(h[7] for h in host),
                first=[[ts[0], native[ts[0]][i], host[ts[0]][i]] if ts else []
                       for i, ts in enumerate(different)])


def verify(doc):
    n, m, r = doc["native"], doc["managed"], doc["recording"]
    require(n["rom"] == asm.REVISIONS["X2"] and m["revision"] == REVISION and
            m["visits"] == VISITS, "Wrong X2 or build revision")
    require(n["queue"] == [[0, [0, 2]], [96, [0, 2, 4, 10]], [695, [0, 2, 4, 10, 6, 2]]],
            "Queue sequence")
    require([row[0] for row in n["changes"]] ==
            [0, 20, 21, 69, 96, 141, 142, 165, 225, 226, 256, 695, 726, 727, 787, 809, 810, 857]
            and n["maskCounts"] == [190, 191, 500], "Transition timing")
    require(n["brightness"] == [[0, 15]]+[[144+4*i, 14-i] for i in range(6)]
            +[[788+4*i, 10+i] for i in range(6)] and
            n["uploads"] == list(range(226, 257, 2))+list(range(696, 727, 2)), "Palette and brightness")
    require(n["pixels"] == [0, 8940, 7857, 40547] and sum(n["pixels"]) == 256*224, "Fog pixels")
    counts = n["misses"]
    require((counts["dots"], counts["colors"], counts["rows"], counts["colored"]) ==
            (4344051, 4275724, 477, 464), "Divider projection")
    require(m["columns"] == [0, 0, 0, 0, 1, 399, 0] and m["first"][4:6] == [[726, 1, 0], [228, 3, 5]]
            and m["display"] == 0, "Managed transition")
    require((r["samples"], r["enabled"], r["bright"]) == (6843, 604, 232)
            and r["held"] == [2006, 2567, 2577, 2587, 2606, 2819, 2845], "Private display cadence")
    require(digest(doc) ==
            "5d7fd2c4375927e0ee1fae82d97280c87b8001470357778047727208a4767963", "Changed B207 observation")


def read():
    doc = json.loads(DEST.with_suffix(".json").read_bytes())
    verify(doc)
    return doc


def render(doc):
    verify(doc)
    n, m, r = doc["native"], doc["managed"], doc["recording"]
    misses = n["misses"]
    table_rows = [
        f"| {t} | {action} / {phase} | {public} | {light} | {hold} | ${mask:02X} |"
        for t, light, action, phase, mask, hold, public in n["changes"]]
    return f"""# X2 B207 | Sun to fog and back at the same Wire Sponge pedestal

**Sun adds a warm fixed color and shifts two backgrounds horizontally.
Fog adds a scrolling BG3 pattern while brightness is reduced.** In this
test the weather owner agrees with the managed transition on the applied
weather and every phase across {m['visits']} visits. Its fog row timer first differs on
visit 228. The managed display getter submits neither scene in this run.

The [R60 report](https://github.com/sharivan/XSharp/blob/{REVISION}/docs/parity/cloud-reviews/field-reports-2026-12-29.md#r60-sponge-sun-and-fog-b207)
uses the names sun and fog. Here they describe the measured warm color
and moving secondary pattern. The [results](b207-sponge-sun-fog.json)
use X2 USA SHA-1 `{n['rom']}`.
All visits, command codes, coordinates and counts below are decimal unless
marked with a dollar sign.

## One round trip

A controlled crossing admits the original stage $02 owner at marker 3
($29:DAE5, 128,944), then the pedestal at marker 8 ($29:DB0C, 720,848).
X stays at (695,854), foreground camera (592,736), BG2 X=296. The starting
random word is $0D37. The automatic selector chooses 2 in region 6 every
visit. X=577..1312 and Y < 1024 select this band. One prepared
ordinary Crystal Hunter request on visit 96 produces weapon 7 at $08:B711.
The actual weapon and receiver visits queue 10 before the small-slot visit.
The sequence changes from [0,2] to [0,2,4,10]. The refresh clock reads
599 after the hit visit. Its expiry on 695 appends 6 and 2 without a
second shot, a new owner or a camera change.

| Visit | Action / phase | $7F:CDA3 | $1F53 | Hold | $420C |
| ---: | ---: | ---: | ---: | ---: | ---: |
{chr(10).join(table_rows)}

Rows mark changes to action, phase, light or HDMA mask. The hold is the
remaining count after that visit. A zero timer alone cannot bypass a
transition. For example the fog result stays active for 500 HDMA visits
226..725. Its stable hold starts decrementing on 256. The hold stays at zero from 275 through
694 while the automatic refresh counts down. At 726 the row builder runs once more
after disabling the descriptor. The sub screen still selects BG3 with zero
palette contribution. At 727 the owner applies the return bridge.

On entry, bridge 4 steps INIDISP from 15 down to 9 every fourth logic
count, at 144..164. The reverse bridge 6 restores 10..15 at 788..808.
The first and second solar submissions span 21..140 and 810..880, the
latter cut off by this test. Their initial row divider is three, then five.
The 12-step fixed-color ramp runs on the low two bits of $09CC being zero.
The first reaches full strength on 68 and unlocks on 69.

## Where the scroll data goes

The [row service](../native-code/x2/x2-service-07fe93.md) builds 33 words
and a zero sentinel per page. Check the actual B-bus destination of each
channel. In this setup $1E9D is BG2 **X**. The second sun stream changes
$210F (BG2HOFS). A vertical change would require $2110. No active weather
channel in this run selects a vertical scroll port.

| Effect | Channel and destination | Published list | First page | Sample at line phase i |
| --- | --- | --- | --- | --- |
| Sun | 5 → $210D | $00:0916 | $7F:D044 | $1E5D + table $06:E9A9[i] |
| Sun | 4 → $210F | $00:0936 | $7F:D0CC | $1E9D + (table $06:E989[i] shifted right by +$1E) |
| Fog | 5 → $2111 | $00:0916 | $7F:D044 | low byte of floor($1E5D / 2) + slot byte +$05 + table $06:E969[i] |

Each active channel uses indirect mode $42. Seven headers $A0 repeat
the same 32-word group over 224 lines. The phase is (line + slot word
+$0C) modulo 32 before the timer update. Page one starts $44 bytes later.
The ordinary path copies staging $0952..09A1 to $0902..0951. It programs
HDMAEN and checks all channel addresses on every visit. The ROM source of
the publication at $7E:2314 is $08:8314, file $040314.

In the sun, 16 of 32 BG1 lines move by one pixel. The BG2 table contains
nine zeros, fourteen ones and nine twos before attenuation. The two-pixel
values appear at full strength only. Fixed RGB in five-bit units is
(k, k, floor(k/2)), where k=12 minus the remaining transition count.
TM/TS are $13/$00 and CGWSEL/CGADSUB are $00/$13. This adds up to (12,12,6)
to eligible main-screen color channels, with saturation.

## Fog source and timing

The [storm study](https://github.com/sharivan/XSharp/blob/{REVISION}/docs/parity/cloud-reviews/x2-storm-rain.md)
uses the second map page for rain. Fog uses the first page. In the tested
setup BGMODE=$09, BG3SC=$0A, BG34NBA=0 and vertical scroll is zero.
TM/TS are $13/$04 and CGWSEL/CGADSUB are $02/$13. BG3 contributes to
eligible BG1, BG2 and OBJ palettes 4..7 on the main screen. Main OBJ
palettes 0..3 and the backdrop are ineligible. Brightness is 9.

| Stage list | Resource | Source and file offset | Output |
| --- | --- | --- | --- |
| $68 via $06:F9BB | $86 | $26:DD1C / $135D1C | 4096 bytes, map beginning at VRAM word $0800 |
| $6E via $06:F9CD | $2A | $1F:AB2B / $0FAB2B | 1024 bytes, characters beginning at VRAM word $0000 |

The stage call sites are observed with the queue and wait calls stubbed.
The two resource workers then run separately. All 1,024 cells of the
first map page use palette 2, priority high and character IDs below 48.
The orientation counts are 833 ordinary, 167 horizontal, 22 vertical and
two with both flips. Decode the 2bpp planes and sample visible lines
1..224. Horizontal wrap preserves the counts for each 256-pixel row.

| CGRAM index | Dots per 256 × 224 operand | Peak BGR555 |
| ---: | ---: | ---: |
| 9 | {n["pixels"][1]:,} | $3D8E |
| 10 | {n["pixels"][2]:,} | $354C |
| 11 | {n["pixels"][3]:,} | $312B |

Every sampled index is opaque. The fourth packed word has no corresponding
nonzero 2bpp index in this palette. The owner adds $20 to the fractional
position at +$04 before each build. The retained initial word $8000 gives
a one-pixel step every eight visits. The wave ranges from 0 to 20.
The divider at +$14 starts at three and reloads **three** at $07:FE8E.

On 226, 228, …, 256, then 696, 698, …, 726, $07:FDA2 packs the prior
component values at $0312..0319. Entry uses the limits at $06:E9C9.
The first and last rising samples are black and full intensity. The peak
words and the falling ramp are checked at every enabled visit. The
relocated palette service requests $0200 bytes from $0300 to $2122 on
all 32 packing visits. Other callers may request full palette transfers too.

## Instruction checkpoints

The [owner](../native-code/x2/x2-pool-f653-19.md), [packing service](../native-code/x2/x2-shared-07fda2.md)
and [NMI](../native-code/x2/x2-interrupts.md) supply the longer listings.
The CPU enters the ordinary scans M8/X8, DB=$06. D selects actor $0D18
during the weapon response and $1818 for the weather owner. The relocated
color service uses D=0 and M8/X16. Register widths below apply at entry
to each selected instruction.

```text
Bus     File     M  X  Instruction       Role
04:993D  02193D   8  8  JSL $07FD27       Append the translated request before owner dispatch.
07:F8AA  03F8AA   8  8  STA $00CA         Select the solar main-screen color targets.
07:FEC2  03FEC2  16 16  STA $7FD044,X     Write the unattenuated BG1 scroll.
07:FEE6  03FEE6  16 16  STA $7FD0CC,X     Write the attenuated BG2 scroll.
07:F9D8  03F9D8   8  8  DEC $00B4         Dim the bridge on qualified visits.
07:FC58  03FC58  16 16  STA $1A           Set +32/256 pixel drift.
07:FDCD  03FDCD  16  8  STA $0300,Y       Write one packed color before updating the channels.
07:FE76  03FE76  16 16  STA $7FD044,X     Store BG3 horizontal offset reduced to eight bits.
07:FE8E  03FE8E  16 16  STA $14           Reload three when DEC expires.
07:FD21  03FD21   8  8  STZ $08DF         Disable channel five before the final row builder.
07:FA65  03FA65   8  8  INC $00B4         Restore display brightness on the return bridge.
```

## Enemy and recording controls

Forking the same state for fresh Croaker admissions at marker 7 (656,884)
puts the actor in $0D58 and its ledger byte at $7E:FA25. $07:A65E reads
the previous light before $00:D008. The actor enters on 226 but the same
admission is vetoed on 227. It still fails on 726 and 727 and succeeds on
728. This tests nine separate admissions. It says nothing about removing
an enemy already alive when the weather changes.

The private [Basic Movements receipt](p04-wire-weather.md) independently
checks the sun shadows. Of {r['samples']:,} samples, {r['sunny']} show action 2 and all satisfy the RGB
and page rules. {r['bright']} have full warmth. The four first active samples
{', '.join(map(str, r['opening']))} still have the previous mask. The four
exit samples {', '.join(map(str, r['closing']))} still enable both channels.
On {r['enabled']-len(r['held'])} published samples the live lists match the prior staging lists.
On {', '.join(map(str, r['held']))} the early clock repeats and
the old published lists survive. These are low WRAM observations. The
recording never requests fog. The table above names owner visits and the
corresponding ordinary publication requests, without counting held displays.

## Engine handoff

The .NET 9 run pins `{REVISION}`, checks assembly
and portable symbols against five source documents and uses the actual
`X2WeatherSelection`, `WeatherSelectionController` and `X2WeatherTransition`
core with a request injected on visit 96. Applied weather, action, phase,
hold and refresh agree on every visit. The controller's `IX2StormDisplay`
getter yields no frames. It is gated by `MovesAir` for action 8.

* `X2WeatherCommands.cs` reloads five for both actions. At 228 the ROM
  reloads 3 and the host reloads 5. They disagree on {m["columns"][5]} row timer observations.
* At 726 the host skips the final page toggle when its action changes to 6.
  The ROM toggles once after disabling the channel. The next phase resets
  it, so a visible difference from this toggle alone remains unproved.
* A separate projection changes **only** the fog divider to five after the
  first three visits. It changes {misses["dots"]:,} BG3 indices in {misses["rows"]} submissions.
  Differing color operands begin on {misses["firstColor"][0]} and total {misses["colors"]:,} over {misses["colored"]} submissions.
  The first changed indices at {misses["first"][0]} still select identical colors. The largest
  difference is {misses["peak"][2]:,} color operands on visit {misses["peak"][0]}.

For implementation, track both horizontal sun streams, the dimming bridges,
the fog accumulator and divider, the palette before each component change,
and the publication boundary. Keep the linked projectile wind tied to
action 8. The projection covers the secondary color operand before
main-screen addition and global brightness. No final composed image,
hardware DMA completion, input route or Windows frame timing is certified.

## Regeneration

In `tools/parity` run `python -B native_x2_sponge_sun_fog.py --verify`.
Add `--rom` to use `XSHARP_TEST_ROM_X2` and add
`--scene-dir "$XSHARP_TEST_SCENE_DIR"` to read the checked low-WRAM series.
Use `--rom --build "$XSHARP_TEST_X2_PIPE_BUILD"` with the trusted Release
net9.0 test directory for the revision above to repeat the managed comparison.
For a fresh record combine all three inputs with `--write` in place of
`--verify`. Run `python -B -m unittest -v test_x2_sponge_sun_fog` for
counterexamples and optional live checks. The report records counts and
hashes only. ROM graphics, playback data and private memory stay local.
"""


def main():
    cli = argparse.ArgumentParser(description=__doc__)
    mode = cli.add_mutually_exclusive_group(required=True)
    mode.add_argument("--write", action="store_true")
    mode.add_argument("--verify", action="store_true")
    cli.add_argument("--rom", action="store_true")
    cli.add_argument("--scene-dir", type=Path)
    cli.add_argument("--build", type=Path)
    args = cli.parse_args()
    if args.build and not args.rom:
        cli.error("--build compares the native states and requires --rom")
    if args.write and not (args.rom and args.scene_dir and args.build):
        cli.error("--write requires --rom, --scene-dir and --build")
    doc = {} if args.write else read()
    if args.rom:
        doc["native"], rows = study(asm.load_game("X2"))
        if args.build:
            doc["managed"] = compare(rows, managed(args.build))
    if args.scene_dir:
        doc["recording"] = recording(args.scene_dir)
    body = render(doc)
    for extension, text in ((".json", json.dumps(doc, sort_keys=True, indent=2)+"\n"), (".md", body)):
        path = DEST.with_suffix(extension)
        if args.write:
            path.write_text(text, encoding="utf-8")
        else:
            require(path.read_text(encoding="utf-8") == text, f"Out of date {path.name}")
    print(f"B207 verified. CPU {args.rom}, managed {bool(args.build)}, recording {bool(args.scene_dir)}.")


if __name__ == "__main__":
    main()
