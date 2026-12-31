"""B58. Verify the stage 04 pillar in private X2 USA Stag Final Climb captures.

Only numeric observations are published. Keep all three BizHawk worktrees private.
"""
import argparse
from collections import Counter
import csv
from dataclasses import replace
from hashlib import sha256
import json
import os
from pathlib import Path
from struct import unpack
import subprocess

import linux_movie_audit as audit
from linux_movie_audit import digest, require
from linux_x2_water import private, rgb5, u16, SIZES
import native_obj_order as obj
import native_object_programs as programs
from native_probe import Probe
import native_x2_stag_vents as vents

DEST = audit.ROOT / "docs/parity/cloud-reviews/b58-stag-pillar"
HOST = "79557df3ad0057453b814c19d0a5fc44f185ef4f"
PILLAR = 0x1518
SPANS = ((843, 1021), (1106, 1143), (2401, 2504))
# Include two leading and trailing samples around every queue run.
WINDOWS = tuple((a-2, b+2) for a, b in SPANS)
FRAMES = tuple(i for a, b in WINDOWS for i in range(a, b+1))
VIEWS = {"normal": None, "background": "11110000", "objects": "00001111"}
SAVE = """
local function dump(i,dom,n)
 local stream=assert(io.open(out..i.."-"..dom..".bin","wb"))
 local bytes=memory.read_bytes_as_array(0,n,dom)
 local base=bytes[0]~=nil and 0 or 1
 for p=base,n+base-1,256 do
  stream:write(string.char(table.unpack(bytes,p,math.min(p+255,n+base-1))))
 end
 stream:close()
end
"""


def script(folder, view):
    source = audit.render(folder, "X2", "normal")
    flags = VIEWS[view]
    planes = "" if flags is None else "emu.setrenderplanes(" + ",".join(
        "true" if char == "1" else "false" for char in flags) + ")\n"
    where = " or ".join(f"(i>={a} and i<={b})" for a, b in WINDOWS)
    for old, new in (("local LAST = 60", f"local LAST = {FRAMES[-1]}"),
                     ("local function sample(i)", SAVE+planes+"local function sample(i)"),
                     (" file:write(i)", f' if not ({where}) then return end\n file:write(i)'),
                     (" client.screenshot", (""" dump(i,"WRAM",8192)
 dump(i,"CGRAM",512)
 dump(i,"OAM",544)
 dump(i,"VRAM",65536)
""" if view == "normal" else "")+" client.screenshot")):
        require(source.count(old) == 1, "Review Linux Lua observer")
        source = source.replace(old, new)
    return source


def capture(root, view, emulator, movie, rom, firmware, timeout=600):
    ref = vents.reference()
    require(digest(movie) == ref["movie_sha256"] and
            audit.inspect(movie, rom, firmware) == ("X2", vents.LAST), "Check private movie or hardware")
    folder = private(root/view)
    audit.capture(folder, emulator, movie, rom, firmware, "X2", "normal", timeout,
                  script_text=script(folder, view), x11_shm=False)


ACTOR = obj.Submission(PILLAR, 4, 2544, 1632, 0x28, 0x52, 0, 0x48)
LIVE = frozenset(i for a, b in SPANS for i in range(a, b+1))
SHAPE = "B34313A1552C618BDBBA0EE89CD264C1A7A70D0CE34304A3F213BA6C4AC48737"
HOST_TEST = "XSharp.Tests/X2StagPillarTests.cs"


def fingerprint(raw):
    return sha256(raw).hexdigest().upper()


def room(image):
    """Rebuild the scattered pages from the three stage programs that request $58."""
    data = programs.catalogue("X2", image)
    worker, _ = programs.streams.probe("X2", image, 0x58, base=0)
    require(worker.x == 768 and obj.address("X2", image, ACTOR) == 0x1083EF, "Pillar program changed")
    inputs = []
    for selector, address in enumerate(("2A:B7F9", "2A:B812", "2A:B83D"), 1):
        require(data["stages"][4]["selectors"][selector] == address, "Different stage selector")
        task, sets = programs.probe_set("X2", image, data, 4, selector)
        require((task.byte(0x7F8258), task.byte(0x7F8358)) == (0x48, 0x28), "Pillar mapping changed")
        scatter = []
        vram = bytearray(65536)
        for _, group in sets:
            for row in group:
                mode, target, size, offset, bank = unpack("<BHHHB", row)
                start, end = target*2, target*2+size
                if offset >= 768:
                    require(not any(start < a+384 and end > a for a in (0xC900, 0xCB00)), "Overwritten tile")
                    continue
                require((bank, mode) == (127, 128) and offset+size <= 768, "Unexpected scatter descriptor")
                scatter.append((target, size, offset))
                vram[start:end] = bytes(worker.byte(0x7F0000+n) for n in range(offset, offset+size))
        require(scatter == [(0x6480, 384, 0), (0x6580, 384, 384)], "Unexpected transfer ranges")
        palette = bytes(task.byte(0x480+i) for i in range(32))
        require(palette == vents.asm.read(image, 0x05BA20, 32), "Different OBJ4 row")
        inputs.append((bytes(vram), palette))
    require(len(set(inputs)) == 1, "Different selector results")
    return inputs[0]


def frame_hash(image, vram, palette):
    """Compare to the pinned engine test in its original little-endian ARGB layout."""
    parts = obj.project("X2", image, [replace(ACTOR, x=16, y=96)], (0, 0), 16)
    require(len(parts) == 22, "Changed pillar assembly")
    seen = set()
    colors = bytearray(32*176*4)
    opaque = 0
    for part in parts:
        e = part.entry
        for y in range(e.y, e.y+e.side):
            for x in range(e.x, e.x+e.side):
                require(0 <= x < 32 and 0 <= y < 176 and (x, y) not in seen, "Unexpected pivot or overlap")
                seen.add((x, y))
                index = obj.ink(e, vram, x, y)
                if not index:
                    continue
                require(0xC1 <= index <= 0xCF, "Different palette")
                c = u16(palette, 2*(index-0xC0))
                argb = 0xFF000000 | (c & 31) << 19 | (c >> 5 & 31) << 11 | (c >> 10 & 31) << 3
                pos = 4*(y*32+x)
                colors[pos:pos+4] = argb.to_bytes(4, "little")
                opaque += 1
    require(len(seen) == 32*176 and opaque == 5405 and fingerprint(colors) == SHAPE, "Different host frame")
    return SHAPE


def camera(low):
    return u16(low, 0x1E5D), u16(low, 0x1E60)


def admitted(low):
    x, y = camera(low)
    return -96 <= ACTOR.x-x < 352 and -80 <= ACTOR.y-y < 304


def eligible(memory):
    """Test both camera samples independently, including all negative controls."""
    d = PILLAR
    slots = [(i, k) for i, low in enumerate(memory) for k in range(0x1518, 0x1818, 48)
             if low[k] and low[k+10] == 0x12]
    require(slots == [(i, d) for i in (*range(797, 1250), *range(2390, 2597))], "Changed pillar admissions")
    edges = []
    for i, _ in slots:
        w = memory[i]
        require(w[d+2] == 0 and w[d+14] == (0x81 if i in LIVE else 0) and
                admitted(memory[i-1]) == (i in LIVE), "Changed wait or draw gate")
        if admitted(w) != (i in LIVE):
            edges.append([i, ACTOR.y-camera(memory[i-1])[1], ACTOR.y-camera(w)[1], int(i in LIVE)])
        if i in LIVE:
            require((w[d+1], w[d+17], w[d+18], w[d+22], w[d+23], w[d+24]) == (2, 40, 4, 82, 128, 72)
                    and (u16(w, d+5), u16(w, d+8), u16(w, 0x7C0)) == (2544, 1632, d),
                    "Different queue or pillar geometry")
    return edges


def dispatch(image, memory):
    """Run each ordinary camera visit against the previous low-memory sample."""
    calls = Counter()
    for i in range(1, len(memory)):
        p, w = memory[i-1], memory[i]
        d = PILLAR
        if not (w[d] and w[d+10] == 0x12 and w[d+1] == 2 and p[d+1] == 2):
            continue
        cpu = Probe(image, db=6, d=d)
        cpu._ram = vents.Frame(p)
        cpu.put(0xEB, 0)
        cpu.put(0x7C0, 0, 2)
        cpu.run(0xD834, limit=50)
        queued = i in LIVE
        require(not p[0x9CE] and cpu.byte(d+14) == w[d+14] and cpu.byte(0xEB) == int(queued)
                and cpu.word(0x7C0) == (d if queued else 0) and (0xD8E6 in cpu.trace) == queued,
                f"Camera dispatch mismatch at {i}")
        calls["accepted" if queued else "rejected"] += 1
    return dict(calls)


def inspect(root):
    reference = vents.reference()
    source = json.loads((vents.BASE/"cloud-reviews/linux-wram.json").read_bytes())
    warnings = {}
    for view in VIEWS:
        folder = private(root/view)
        portable = folder/"emulator"
        movie = folder/"recording.bk2"
        require(audit.inspect(movie, folder/"source.sfc", portable/"Firmware/SNES_cx4.rom") == ("X2", vents.LAST)
                and digest(movie) == reference["movie_sha256"] and
                digest(portable/"EmuHawk.exe") == source["emuhawkSha256"] and
                digest(portable/"dll/bsnes.wbx.zst") == source["waterboxFileSha256"], "Different build or recording")
        require((folder/"read.lua").read_text(encoding="utf-8") == script(folder, view), "Different Lua observer")
        proof = (folder/"runtime.txt").read_text(encoding="utf-8").splitlines()
        needed = ("version 2.11 Lua 5.4", "image SNES "+audit.REVISIONS["X2"].upper(),
                  f"movie true true {vents.LAST} PLAY true", "core BSNESv115+ BSNESv115+",
                  f"verified {FRAMES[-1]+1} normal false 100 true 0")
        require(all(line in proof for line in needed), "Incomplete playback")
        warnings[view] = audit.playback_checks(folder, "normal", "X2")
    for name, fields in (("frames.csv", audit.FIELDS),
                         ("domains.csv", ["frame", *[f"{key}:{n}" for key, n in SIZES.items()]])):
        raw = (root/"normal"/name).read_bytes()
        require(all((root/k/name).read_bytes() == raw for k in VIEWS), "Changing layers changed "+name)
        rows = list(csv.reader(raw.decode("ascii").splitlines()))
        require(rows[0] == fields and all(len(row) == len(fields) for row in rows) and
                tuple(int(row[0]) for row in rows[1:]) == FRAMES, "Bad display range")
    return warnings, {int(row[0]): dict(zip(SIZES, row[1:], strict=True)) for row in rows[1:]}


def pixels(folder, i):
    from PIL import Image

    with Image.open(folder/f"native-{i}.png") as picture:
        require(picture.size == (256, 224), "Unexpected video size")
        return picture.convert("RGB")


def read_display(root, i, low, checksums, vram, palette):
    domains = {}
    for key in ("WRAM", "CGRAM", "VRAM", "OAM"):
        raw = (root/"normal"/f"{i}-{key}.bin").read_bytes()
        if key == "WRAM":
            require(raw == low, f"Different low WRAM at {i}")
        else:
            require(len(raw) == SIZES[key] and fingerprint(raw) == checksums[key], f"Different {key} at {i}")
        domains[key] = raw
    v, c = domains["VRAM"], domains["CGRAM"]
    require(c[384:416] == palette and all(v[a:a+384] == vram[a:a+384] for a in (0xC900, 0xCB00)),
            f"Different tile or OBJ4 input at {i}")
    return obj.unpack(domains["OAM"]), v, c


def visible_slots(entries):
    # $F0 hides stale records in this movie. Do not treat their surviving attributes as draws.
    return [e for e in entries if e.side == 16 and e.attr in (0x28, 0x68)
            and e.tile in range(0x48, 0x54, 2) and e.y < 224]



def sample(root, image, memory, i, checksums, vram, palette):
    """Match every displayed cell from the preceding CPU visit, then test each opaque point."""
    entries, v, c = read_display(root, i, memory[i], checksums, vram, palette)
    shown = visible_slots(entries)
    normal, background, objects = (pixels(root/name, i) for name in VIEWS)
    colors = background.getcolors(256*224)
    black = sum(n for n, rgb in colors if rgb5(rgb) == 0)
    details = dict(display=i, bgColors=len(colors), black=black, cells=len(shown))
    if i-1 not in LIVE:
        require(not shown, f"Unexpected pillar on boundary display {i}")
        return details
    previous = memory[i-1]
    left, top = camera(previous)
    require(shown and shown[0].slot >= 16, f"Missing pillar at display {i}")
    predicted = obj.project("X2", image, [ACTOR], (left, top), shown[0].slot)
    require(shown == [p.entry for p in predicted], f"OAM projection mismatch at {i}")
    normal, background, objects = normal.load(), background.load(), objects.load()
    rows = {}
    counts = Counter()
    point = None
    for e in shown:
        for y in range(e.y, min(e.y+e.side, 224)):
            if y not in rows:
                active = [t for t in entries if (y-t.y) & 255 < t.side]
                require(len(active) <= 32 and sum(t.side//8 for t in active) <= 34, "Unsupported line budget")
                rows[y] = active
            for x in range(max(e.x, 0), min(e.x+e.side, 256)):
                key = obj.ink(e, v, x, y)
                if not key:
                    continue
                counts["opaque"] += 1
                hits = [(t.slot, ink) for t in rows[y] if t.x <= x < t.x+t.side and (ink := obj.ink(t, v, x, y))]
                counts["overlap"] += int(len(hits) > 1)
                counts["covered"] += int(hits[0][0] != e.slot)
                bg = rgb5(background[x, y])
                actual = rgb5(normal[x, y])
                expected = u16(c, key*2)
                require(rgb5(objects[x, y]) == u16(c, 2*hits[0][1]), f"OBJ mismatch at {i}, {x}, {y}")
                if actual == expected:
                    counts["same" if actual == bg else "different"] += 1
                    if point is None and actual != bg:
                        point = [x, y, e.slot, key, expected, bg]
                else:
                    counts["masked" if actual == bg else "other"] += 1
    return dict(**details, **counts, x=ACTOR.x-left, y=ACTOR.y-top, slot=shown[0].slot, point=point)


def summarize(samples):
    require(tuple(row["display"] for row in samples) == FRAMES, "Incomplete display observations")
    by_frame = {row["display"]: row for row in samples}
    spans = []
    for a, z in SPANS:
        run = [by_frame[t+1] for t in range(a, z+1)]
        bounds = {k: [min(row[k] for row in run), max(row[k] for row in run)] for k in
                  ("cells", "slot", "x", "y", "opaque", "bgColors")}
        sums = {k: sum(row.get(k, 0) for row in run) for k in
                ("cells", "opaque", "different", "same", "overlap", "covered", "masked", "other")}
        spans.append(dict(first=a+1, last=z+1, bounds=bounds, totals=sums))
    marks = [by_frame[t] for a, z in SPANS for t in (a+1, z+1)]
    return dict(spans=spans, markers=marks, black=sum(row["black"] for row in samples),
                bgColors=[min(row["bgColors"] for row in samples), max(row["bgColors"] for row in samples)],
                displays=len(samples), drawn=sum(bool(row["cells"]) for row in samples),
                trace=fingerprint(json.dumps(samples, sort_keys=True).encode("ascii")))


def study(root, scenes, image):
    require(private(root).is_dir() and private(scenes).is_dir(), "Supply both private directories")
    memory = vents.samples(scenes)
    edges = eligible(memory)
    warnings, hashes = inspect(root)
    vram, palette = room(image)
    shape = frame_hash(image, vram, palette)
    rows = [sample(root, image, memory, i, hashes[i], vram, palette) for i in FRAMES]
    return dict(shape=shape, warnings=warnings, edges=edges, calls=dispatch(image, memory), **summarize(rows))



def verify(data):
    require(data["shape"] == SHAPE, "Wrong host digest")
    require(data["calls"] == {"accepted": 321, "rejected": 333} and
            data["edges"] == [[842, 307, 303, 0], [1021, 301, 305, 1],
                              [1105, 307, 303, 0], [1143, 300, 304, 1],
                              [2400, 307, 301, 0], [2504, 302, 305, 1]], "Wrong camera clock")
    require(data["black"] == 0 and data["bgColors"] == [19, 35] and
            (data["displays"], data["drawn"]) == (len(FRAMES), len(LIVE)), "Wrong background or view count")
    require(set(data["warnings"]) == set(VIEWS) and len(data["trace"]) == 64, "Incomplete capture evidence")
    for r, (first, last), cells, count in zip(data["spans"], SPANS, (1810, 212, 606),
                                               (352107, 15604, 72024), strict=True):
        t = r["totals"]
        require((r["first"], r["last"]) == (first+1, last+1) and t["cells"] == cells
                and t["opaque"] == t["different"] == count and not any(
                    t[name] for name in ("same", "masked", "covered", "overlap", "other")), "Wrong pixel tally")
    for row, i in zip(data["markers"], (t+1 for span in SPANS for t in span), strict=True):
        x, y, slot, index, word, bg = row["point"]
        require(row["display"] == i and 0 <= x < 256 and 0 <= y < 224 and 0xC1 <= index <= 0xCF
                and 16 <= row["slot"] <= slot < row["slot"]+row["cells"] <= 128 and
                word != bg and row["different"] == row["opaque"], "Different boundary witness")


def render(data):
    verify(data)
    url = f"https://github.com/sharivan/XSharp/blob/{HOST}"
    actor = url + "/XSharp/Engine/Entities/Objects/X2SinkingPlatform.cs"
    totals = [r["totals"] for r in data["spans"]]
    n = sum(t["different"] for t in totals)
    sprite_count = sum(t["cells"] for t in totals)
    table = []
    for r in data["spans"]:
        bound = r["bounds"]
        table.append(f"| {r['first']}–{r['last']} | {r['last']-r['first']+1} | "
                     f"{bound['x'][0]} to {bound['x'][1]} | {bound['y'][0]} to {bound['y'][1]} | "
                     f"{bound['slot'][0]}–{bound['slot'][1]} | {r['totals']['cells']:,} | "
                     f"{bound['opaque'][0]}–{bound['opaque'][1]} | {r['totals']['opaque']:,} |")
    edges = "\n".join(f"| {t} | {old} | {new} | {'yes' if yes else 'no'} | {t+1} |"
                      for t, old, new, yes in data["edges"])
    markers = []
    for r in data["markers"]:
        x, y, slot, index, word, bg = r["point"]
        markers.append(f"| {r['display']} | ({r['x']}, {r['y']}) | {r['opaque']} | ({x}, {y}) | "
                       f"{slot} | `${index:02X}` | `${word:04X}` | `${bg:04X}` |")
    warnings = ", ".join(f"{view} {entry['waterboxHashMismatch']}/{entry['x11BadMatch']}"
                         for view, entry in sorted(data["warnings"].items()))
    return f"""# B58 · X2 Stag pillar at the left edge

**The pillar is visible even when its origin is outside the screen.**
In [Stag Final Climb](../stag-final-climb-source.json) the last pillar,
stage 04 event 67, contributes {n:,} opaque pixels over {data['drawn']}
displays. Every one matches the OBJ-only view and differs from the
background-only view. The latter uses {data['bgColors'][0]}–{data['bgColors'][1]}
colors per display and has zero black pixels across all {data['displays']}
samples. The movie passes this pillar twice without triggering a descent.

At display 2402 its origin is (−9, 295). Clipping leaves **163 pixels**.
A test that discards an off-screen origin would lose this entire sample.
This is a check for the host renderer. No host failure was demonstrated.

## What to compare

Display 0 is the saved state. The unmodified movie supplies inputs.
Coordinates are 256 × 224 buffer positions, with Y increasing downward.
The first OAM column gives the range of first physical slots occupied by
the pillar. Counts sum opaque screen coordinates once per display.

| Displays | Count | Origin X | Origin Y | First OAM | Total OBJs | Pixels per display | Pixels |
|---|---:|---:|---:|---:|---:|---:|---:|
{chr(10).join(table)}

The {sprite_count:,} matching physical OBJs have priority 2 and use OBJ4.
At every measured pillar pixel, the search over all 128 records finds
exactly one opaque candidate. There is no observed rider overlap here.
The first and last displays of each interval give six checks. Colors are
BGR555 words reconstructed from the screenshots and checked against
CGRAM for the pillar. The BG column uses an independent replay with all
four OBJ priorities disabled.

| Display | Origin | Pixels | Screen point | OAM | Index | Pillar | BG |
|---:|---|---:|---|---:|---|---|---|
{chr(10).join(markers)}

## Camera timing

Across the 3,488 low-WRAM samples, slot `$1518` holds selector `$12`
on 797–1249 and 2390–2596. Its contact substate at `+$02` stays zero.
The two allocations, two initializations and two transitions to release
leave 654 consecutive active pairs. The isolated CPU test starts at
`$00:D834` on each pair with the preceding sample, D=`$1518`, DBR=`$06`,
M8/X8, decimal clear and queue 4 empty. It accepts {data['calls']['accepted']}
and rejects {data['calls']['rejected']}. All markers match the recording.
Each accepted visit has `+$0E = $81` and `$1518` at `$07C0`. A stale
queue word can remain after rejection, so checking the pointer alone
would be insufficient.

The gate checks the camera **before** scrolling. The new camera places
the accepted parts on the following display. Replacing the first camera
with the second changes exactly these six decisions.

| CPU visit | Y before scroll | Y after scroll | Accepted | Display checked |
|---:|---:|---:|---|---:|
{edges}

The [platform routine](../native-code/x2/x2-pool-f59a-12.md) starts the
actor at (2544, 1544) plus 88 on Y. The rectangle covers −96 through 351
on X and −80 through 303 on Y. The observed queue index is 4. The
indirect word at `$00:D893` selects `$00:D8DA`. A full queue would
suppress the pointer write. No such loss occurred in this sample.

```text
ROM     SNES      M  X  Instruction        Role
015F80  02:DF80   8  8  LDA $7F8258       Read the tile bias for resource $58.
015FF3  02:DFF3   8  8  JML $00D834       Enter the camera gate from the active path.
005848  00:D848  16  8  SBC $1E60         Subtract camera top after SEC and LDA $08.
00584F  00:D84F  16  8  CMP #$0180        Compare the Y delta plus $50.
005852  00:D852  16  8  BCC $00:D87E      Carry clear accepts the shifted range.
0058E6  00:D8E6  16  8  STA $07C0,X       Store D at twice the previous count.
```

## Art and host

Stage 04 selectors 1, 2 and 3 start at `$2A:B7F9`, `$2A:B812` and
`$2A:B83D`. All produce the same 768 bytes from resource `$58`, sent
in two 384-byte runs to VRAM words `$6480` and `$6580`. The attribute
at `$7F:8358` is `$28` and the bias at `$7F:8258` is `$48`.
Group `$52` pose zero points to `$10:83EF` (file `$0803EF`). Its 22
parts occupy 32 × 176 around pivot (16, 96), with 5,405 opaque points.
Both runs and OBJ4 from `$05:BA20` (file `$02BA20`) agree with every
sampled VRAM and CGRAM pair, including the 12 boundary controls.

The in-memory ARGB digest agrees with the
[host frame test]({url}/{HOST_TEST}#L36-L48) at `{HOST[:9]}`.
Its [gate]({actor}#L236-L243) has the same bounds. Check the
[animation lookup]({actor}#L54-L79), [draw request]({actor}#L189-L193)
and final clipping with the examples above. The native actor requests
queue 4. This [host class]({actor}#L12-L34) specifies palette 4 and
inherits the [default queue]({url}/XSharp/Engine/Entities/Sprite.cs#L146-L151),
which yields null for X2. This is a source difference. Its visible
effect on a rider remains open. Windows, contact during descent, the
other seven pillars, the reported lava view and sound remain untested.

## Reproduction

The [observer](../../../tools/parity/linux_x2_stag_pillar.py) uses
Linux BizHawk 2.11, Lua 5.4, Xvfb, muted audio, the movie's BSNESv115+
core and three new private processes. Normal, BG-only and OBJ-only
playbacks agree on the sampled frame logs and WRAM, VRAM, CGRAM, OAM
and APURAM hashes. Low WRAM also matches [the earlier run](linux-wram.json).
The [numeric receipt](b58-stag-pillar.json) records a digest of the
per-display counts and the six boundary points. The logs report
Waterbox MemoryBlock hash warnings / X11 BadMatch warnings per run
({warnings}). Each process completed the full requested prefix.
This comparison establishes repeatability on the pinned build.

Run from the repository root with Pillow. With neither private path
set, the generator checks the report against the numeric receipt.
To collect a new set, supply both paths below and add `--capture`,
`--emulator /path/to/EmuHawk.exe` and `--cx4 /path/to/firmware`.
Use the private [low-WRAM run](../../../tools/parity/linux_wram_reference.py)
for `XSHARP_TEST_SCENE_DIR`, a fresh non-Git directory for
`XSHARP_TEST_X2_STAG_PILLAR` and the unheadered USA ROM for
`XSHARP_TEST_ROM_X2`. The optional `--check-host` reads the pinned Git
object. Use `--write` to regenerate the files.

```sh
python -B tools/parity/linux_x2_stag_pillar.py --private "$XSHARP_TEST_X2_STAG_PILLAR" --scenes "$XSHARP_TEST_SCENE_DIR" --check-host
python -B tools/parity/test_x2_stag_pillar.py -v
```
"""


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    for name in ("private", "scenes", "emulator", "cx4"):
        parser.add_argument("--"+name, type=Path)
    parser.add_argument("--capture", action="store_true")
    parser.add_argument("--write", action="store_true")
    parser.add_argument("--check-host", action="store_true")
    args = parser.parse_args()
    receipt = DEST.with_suffix(".json")
    report = DEST.with_suffix(".md")
    require(bool(args.private) == bool(args.scenes), "Use --private and --scenes together")
    if args.check_host:
        source = subprocess.check_output(["git", "show", f"{HOST}:{HOST_TEST}"], cwd=audit.ROOT, text=True)
        require(SHAPE in source and "(16, 96, 32, 176)" in source, "Different host frame test")
    if args.capture:
        require(args.private and args.emulator and args.cx4 and os.environ.get("XSHARP_TEST_ROM_X2"),
                "Provide --private, --scenes, --emulator, --cx4 and XSHARP_TEST_ROM_X2")
        folder = private(args.private)
        folder.mkdir(mode=0o700, parents=True, exist_ok=False)
        archive = private(args.scenes)/Path(vents.MOVIE).stem/"recording.bk2"
        for view in VIEWS:
            capture(folder, view, args.emulator.resolve(), archive, Path(os.environ["XSHARP_TEST_ROM_X2"]),
                    args.cx4.resolve())
    data = (study(args.private, args.scenes, vents.asm.load_game("X2")) if args.private
            else json.loads(receipt.read_bytes()))
    content = render(data)
    raw = json.dumps(data, indent=2, sort_keys=True)+"\n"
    if args.write:
        if args.private:
            receipt.write_text(raw, encoding="utf-8")
        report.write_text(content, encoding="utf-8")
    else:
        require(report.read_text(encoding="utf-8") == content and receipt.read_text(encoding="utf-8") == raw,
                "Regenerate B58 with --write")
    print(f"B58 X2: {data['drawn']} pillar displays, {data['displays']} samples per view")


if __name__ == "__main__":
    main()
