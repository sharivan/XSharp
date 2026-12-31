"""B61. Compare X2 Morgun's published tail, weapon contacts and the next display.

Only summary counts and selected point coordinates are written to the repository.
All BizHawk runs and the input recording must stay outside Git.
"""
import argparse
from collections import Counter
import csv
from dataclasses import replace
import json
import os
from pathlib import Path
from struct import unpack

import linux_x2_stag_pillar as display
from linux_movie_audit import require, digest
import native_obj_order as obj
import native_x2_stag_actors as actors

audit, vents = display.audit, display.vents
word, rgb5 = display.u16, display.rgb5
DEST = audit.ROOT / "docs/parity/cloud-reviews/b61-morgun-display"
WINDOWS = ((220, 469), (680, 785), (1280, 1331), (1479, 1544),
           (1695, 1768), (1862, 1923), (2016, 2057))
FRAMES = tuple(i for a, b in WINDOWS for i in range(a, b+1))


def lua_windows(windows):
    return " or ".join(f"(i>={a} and i<={b})" for a, b in windows)


def script(folder, view):
    source = display.script(folder, view)
    for old, new in ((f"local LAST = {display.FRAMES[-1]}", f"local LAST = {FRAMES[-1]}"),
                     (lua_windows(display.WINDOWS), lua_windows(WINDOWS))):
        require(source.count(old) == 1, "Review Stag observer")
        source = source.replace(old, new)
    return source


def capture(root, view, emulator, movie, rom, firmware, timeout=900):
    require(digest(movie) == vents.reference()["movie_sha256"] and
            audit.inspect(movie, rom, firmware) == ("X2", vents.LAST), "Check private movie or hardware")
    folder = display.private(root/view)
    audit.capture(folder, emulator, movie, rom, firmware, "X2", "normal", timeout,
                  script_text=script(folder, view), x11_shm=False)



HITS = ((467, 0x0E98), (1329, 0x0ED8), (1542, 0x0ED8),
        (1766, 0x0E98), (1921, 0x0E18), (2055, 0x0E58))
FIRES = ((261, 0x0F58, 0x0E98), (421, 0x0E98, 0x0E58), (721, 0x0DD8, 0x0E58), (1310, 0x0ED8, 0x0E58))
SHOT = 0x10D8


def inspect(root):
    """Check the recording, the observer and all sampled domains before looking at pictures."""
    source = json.loads((vents.BASE/"cloud-reviews/linux-wram.json").read_bytes())
    warnings = {}
    for view in display.VIEWS:
        folder = display.private(root/view)
        portable, archive = folder/"emulator", folder/"recording.bk2"
        require(audit.inspect(archive, folder/"source.sfc", portable/"Firmware/SNES_cx4.rom") ==
                ("X2", vents.LAST) and digest(archive) == vents.reference()["movie_sha256"]
                and digest(portable/"EmuHawk.exe") == source["emuhawkSha256"]
                and digest(portable/"dll/bsnes.wbx.zst") == source["waterboxFileSha256"],
                "Different recording or playback build")
        require((folder/"read.lua").read_text(encoding="utf-8") == script(folder, view), "Unexpected observer")
        proof = (folder/"runtime.txt").read_text(encoding="utf-8").splitlines()
        needed = ("version 2.11 Lua 5.4", "image SNES "+audit.REVISIONS["X2"].upper(),
                  f"movie true true {vents.LAST} PLAY true", "core BSNESv115+ BSNESv115+",
                  f"verified {FRAMES[-1]+1} normal false 100 true 0")
        require(all(line in proof for line in needed), "Incomplete capture")
        warnings[view] = audit.playback_checks(folder, "normal", "X2")
    for name, fields in (("frames.csv", audit.FIELDS),
                         ("domains.csv", ["frame", *[f"{k}:{n}" for k, n in display.SIZES.items()]])):
        raw = (root/"normal"/name).read_bytes()
        require(all((root/key/name).read_bytes() == raw for key in display.VIEWS), "Plane change altered "+name)
        rows = list(csv.reader(raw.decode("ascii").splitlines()))
        require(rows[0] == fields and all(len(row) == len(fields) for row in rows) and
                tuple(int(row[0]) for row in rows[1:]) == FRAMES, "Different sampling interval")
    return warnings, {int(row[0]): dict(zip(display.SIZES, row[1:], strict=True)) for row in rows[1:]}


def record(image, low, d, tail=False):
    packed = vents.asm.read(image, 0x06C7F7 + (low[d+15] & 15), 1)[0]
    return 0xC84B + 5*(packed >> 4) if tail else 0xC805 + 10*(packed & 15)


def bounds(image, low, d, ptr):
    x, y, rx, ry = unpack("bbBB", vents.asm.read(image, 0x060000+ptr, 4))
    return word(low, d+5) + (-x if low[d+17] & 64 else x), word(low, d+8)+y, rx, ry


def margin(first, second):
    x, y, rx, ry = first
    a, b, u, v = second
    return [rx+u-abs(x-a), ry+v-abs(y-b)]


def inside(shape, x, y):
    return abs(x-shape[0]) <= shape[2] and abs(y-shape[1]) <= shape[3]


def morguns(w):
    return [d for d in vents.ACTORS if w[d] and w[d+10] == 31]


def contacts(image, scenes, memory):
    """Use the previous CPU fixture. Attach the incoming and outgoing selectors to the same visit."""
    cpu = actors.Dispatch(image, actors.setup(image, scenes))
    active = {}
    counts = Counter()
    impacts = []
    for j, before in enumerate(memory[:-1]):
        if before[0x09CE]:
            continue
        i, w = j+1, memory[j+1]
        for d in morguns(before):
            require(i in FRAMES, "Missing Morgun visit")
            result = cpu.call(before, d)
            require(result == w[d:d+64], f"Different actor at {i}")
            if not cpu.trace.body:
                continue
            incoming, outgoing = record(image, before, d), record(image, w, d, True)
            require(cpu.trace.body == [incoming, word(w, d+5), word(w, d+8), 0], "Different body latch")
            counts["contacts"] += 1
            counts["moved"] += int(any(word(before, d+k) != word(w, d+k) for k in (5, 8)))
            counts["changedPose"] += int((w[d+23] ^ before[d+23]) & 127 != 0)
            counts["changedBody"] += int(incoming != record(image, w, d))
            counts["changedTail"] += int(outgoing != record(image, before, d, True))
            if not cpu.trace.hit:
                require(w[d+59] == 1 and word(w, d+32) == outgoing and 0x02BC85 in cpu.trace,
                        "Different tail publication")
                active[i, d] = [incoming, outgoing]
                continue
            hit = cpu.trace.hit
            require(hit[0] == SHOT and hit[2:5] == [word(w, SHOT+k) for k in (32, 5, 8)] and
                    w[d+59] == 0 and word(w, d+32) == incoming and 0x02BC85 not in cpu.trace and
                    w[d+1] == 4 and w[d+14] == 1, "Hit did not suppress the tail")
            shot = bounds(image, w, SHOT, hit[2])
            overlap = margin(bounds(image, w, d, incoming), shot)
            control = margin(bounds(image, w, d, outgoing), shot)
            require(min(overlap) >= 0, "Native weapon hit outside the body")
            impacts.append(dict(t=i, d=d, marker=vents.marker(w, d), body=incoming, shot=hit[2],
                                overlap=overlap, substitutedTail=control))
    require(tuple((r["t"], r["d"]) for r in impacts) == HITS, "Different contact visits")
    return active, dict(counts), impacts


def load(root, i, low, hashes):
    raw = {}
    for key in ("WRAM", "OAM", "VRAM", "CGRAM"):
        value = (root/"normal"/f"{i}-{key}.bin").read_bytes()
        if key == "WRAM":
            require(value == low, f"Different working memory at {i}")
        else:
            require(len(value) == display.SIZES[key] and display.fingerprint(value) == hashes[key],
                    f"Different {key} dump at {i}")
        raw[key] = value
    return obj.unpack(raw["OAM"]), raw["VRAM"], raw["CGRAM"]


def locate(image, w, d, entries):
    """Find the unique contiguous physical match for a full predicted assembly, if present."""
    actor = obj.Submission(d, w[d+18], word(w, d+5), word(w, d+8), w[d+17], w[d+22],
                           w[d+23] & 127, w[d+24])
    expected = obj.project("X2", image, [actor], display.camera(w), 0)
    if not expected:
        return ()
    matches = [e.slot for e in entries if e.slot >= 16 and e.slot+len(expected) <= 128 and
               e == replace(expected[0].entry, slot=e.slot) and
               all(entries[e.slot+k] == replace(p.entry, slot=e.slot+k) for k, p in enumerate(expected))]
    require(len(matches) <= 1, "Ambiguous OAM match")
    if not matches:
        return None
    return entries[matches[0]:matches[0]+len(expected)]


def ink(entries, vram):
    out = {}
    for e in entries:
        for dy in range(e.side):
            y = (e.y+dy) & 255
            if y >= 224:
                continue
            for x in range(max(0, e.x), min(256, e.x+e.side)):
                color = obj.ink(e, vram, x, y)
                if color:
                    out.setdefault((x, y), (e.slot, color))
    return out


def points(entries, vram, cgram, layers, silhouette, pose, body, tail, camera):
    normal, background, objects = layers
    ysets = {}
    counts = Counter()
    counts["opaque"] = len(silhouette)
    for (x, y), (slot, key) in silhouette.items():
        if y not in ysets:
            active = [e for e in entries if (y-e.y) & 255 < e.side]
            require(len(active) <= 32 and sum(e.side//8 for e in active) <= 34, "Check line budget")
            ysets[y] = active
        front = next((e.slot, value) for e in ysets[y] if e.x <= x < e.x+e.side and
                     (value := obj.ink(e, vram, x, y)))
        require(front[0] <= slot and rgb5(objects[x, y]) == word(cgram, 2*front[1]), "Different OBJ output")
        if front[0] != slot:
            counts["covered"] += 1
        elif rgb5(normal[x, y]) != word(cgram, 2*key):
            require(normal[x, y] == background[x, y], "Unexplained color change")
            counts["background"] += 1
        else:
            counts["winner"] += 1
            counts["distinct"] += int(rgb5(normal[x, y]) != rgb5(background[x, y]))
        wx, wy = x+camera[0], y+camera[1]
        in_body, in_tail = inside(body, wx, wy), inside(tail, wx, wy)
        counts["body"] += int(in_body)
        counts["tail"] += int(in_tail)
        counts["neither"] += int(not in_body and not in_tail)
    return [pose, *[counts[k] for k in ("opaque", "body", "tail", "neither", "covered",
                                         "background", "winner", "distinct")]]



def source(memory, i):
    """Display i normally shows the command of i-1. Retain the previous command on an actual hold."""
    j = i-1
    if memory[j][0x9CE]:
        j -= 1
    if memory[j-1][0x9CE]:
        require(all(memory[j][d:d+64] == memory[j-1][d:d+64] for d in morguns(memory[j])),
                "Actor changed during hold")
        j -= 1
    return j


def inspect_actors(root, image, memory, hashes, active):
    rows = []
    waits = []
    totals = Counter()
    points_by_marker = Counter()
    effects = {(t+k, d): SHOT for t, d in HITS for k in (0, 1)}
    effects.update({(t+k, d): g for t, d, g in FIRES for k in range(3)})
    witnesses = {}
    overlaps = []
    for i in FRAMES:
        j = source(memory, i)
        w = memory[j]
        entries, vram, cgram = load(root, i, memory[i], hashes[i])
        if memory[i-1][0x9CE]:
            require(i-1 in hashes and hashes[i]["OAM"] == hashes[i-1]["OAM"], "Missing OAM hold")
            waits.append(i)
        layers = None
        for d in morguns(w):
            if w[d+14] != 129:
                continue
            mask = locate(image, w, d, entries)
            require(mask is not None and (j, d) in active, f"Missing live command at {i}")
            silhouette = ink(mask, vram)
            if layers is None:
                layers = [display.pixels(root/name, i).load() for name in display.VIEWS]
            body, tail = [bounds(image, w, d, ptr) for ptr in active[j, d]]
            result = points(entries, vram, cgram, layers, silhouette, w[d+23] & 127, body, tail, display.camera(w))
            rows.append([i, j, d, *active[j, d], len(mask), *result])
            for key, value in zip(("opaque", "body", "tail", "neither", "covered", "background",
                                   "winner", "distinct"), result[1:], strict=True):
                totals[key] += value
            totals["parts"] += len(mask)
            totals["empty"] += int(not silhouette)
            points_by_marker[vents.marker(w, d)] += result[7]
        for (tick, d), other in effects.items():
            if tick != i:
                continue
            first = locate(image, w, d, entries)
            second = locate(image, w, other, entries)
            if other == SHOT and (i-1, d) in HITS:
                require(first is None, "Dead Morgun still submitted")
            else:
                require(first, "Missing live Morgun")
            if w[other+14] == 129:
                require(second is not None, f"Missing second command at {i}")
            else:
                require(not second, f"Unexpected command at {i}")
            one, two = ink(first or (), vram), ink(second or (), vram)
            shared = one.keys() & two.keys()
            front = sum(one[p][0] < two[p][0] for p in shared)
            witnesses[i, d] = [len(one), len(two), len(shared), front]
            if shared:
                require(layers and front == len(shared), "Different winner at observed overlap")
                normal, background, objects = layers
                visible = 0
                for p in shared:
                    first_word = word(cgram, 2*one[p][1])
                    require(first_word == rgb5(objects[p]) and first_word != word(cgram, 2*two[p][1])
                            and first_word != rgb5(background[p]), "Ambiguous shared color")
                    visible += int(rgb5(normal[p]) == first_word)
                p = min(shared)
                overlaps.append([i, len(shared), visible, *p, *one[p], *two[p],
                                 rgb5(objects[p]), rgb5(background[p]), rgb5(normal[p])])
    totals["actors"] = len(rows)
    totals["pictures"] = len({r[0] for r in rows})
    return dict(totals=dict(totals), holds=waits, overlaps=overlaps,
                markers=sorted([k, n] for k, n in points_by_marker.items()),
                trace=display.fingerprint(json.dumps(rows).encode("ascii"))), witnesses


def study(root, scenes, image):
    warnings, hashes = inspect(root)
    memory = vents.samples(display.private(scenes))
    active, clocks, hits = contacts(image, scenes, memory)
    visibility, witnesses = inspect_actors(root, image, memory, hashes, active)
    for hit in hits:
        hit["screens"] = [witnesses[hit["t"]+n, hit["d"]] for n in (0, 1)]
    fire = []
    for t, d, g in FIRES:
        # Slot order determines whether the gas saw the prior or newly published tail.
        j = t-int(d > g)
        w = memory[j]
        primary, tail = active[j, d]
        require(tail == word(w, d+32) and w[d+59] == 1 and word(memory[t], g+32) == vents.GAS and
                word(memory[t+1], g+32) == vents.FIRE, "Wrong gas handoff")
        target = bounds(image, memory[t], g, vents.GAS)
        shape = bounds(image, w, d, tail)
        overlap = margin(shape, target)
        control = margin(bounds(image, w, d, primary), target)
        require(min(overlap) >= 0, "Expected inclusive tail contact")
        fire.append(dict(t=t, d=d, pipe=g, marker=vents.marker(w, d), source=j, body=primary, tail=tail,
                         overlap=overlap, substitutedBody=control,
                         screens=[witnesses[t+n, d] for n in range(3)]))
    return dict(frames=len(FRAMES), clocks=clocks, hits=hits, fires=fire, warnings=warnings, **visibility)



def verify(data):
    require(data["frames"] == len(FRAMES) == 652 and set(data["warnings"]) == set(display.VIEWS)
            and data["holds"] == [254, 763, 768, 1323, 1328, 2041], "Unexpected display clock")
    require(data["clocks"] == dict(contacts=684, moved=466, changedPose=224, changedBody=31, changedTail=43),
            "Different marker cadence")
    t = data["totals"]
    require(t["winner"] == t["distinct"] == sum(n for _, n in data["markers"]) and t["covered"] == 0 and
            t["winner"]+t["background"] == t["opaque"] == 282007 and t["parts"] == 5363 and
            t["pictures"] == t["actors"] == 564 and t["empty"] == 15, "Changed visibility counts")
    require([(r["t"], r["d"]) for r in data["hits"]] == list(HITS) and
            [(r["t"], r["d"], r["pipe"]) for r in data["fires"]] == list(FIRES), "Missing event")
    for hit in data["hits"]:
        before, after = hit["screens"]
        require(before[0] > 0 and after[1] > 0 and after[0] == before[2] == after[2] == 0
                and min(hit["overlap"]) >= 0 and (min(hit["substitutedTail"]) >= 0) == (hit["t"] == 1542),
                "Unexpected weapon contact")
    for fire in data["fires"]:
        require(fire["source"] == fire["t"]-int(fire["d"] > fire["pipe"]) and
                min(fire["overlap"]) >= 0 and (min(fire["substitutedBody"]) >= 0) == (fire["t"] > 421)
                and fire["screens"][1][1] == 0, "Unexpected gas contact")
    require([row[:3] for row in data["overlaps"]] == [[721, 15, 15], [723, 26, 25], [1312, 1, 1]],
            "Unexpected overlap counts")
    for i, _, _, x, y, m, a, g, b, obj5, bg5, normal in data["overlaps"]:
        require(0 <= x < 256 and 0 <= y < 224 and 16 <= m < g < 128 and a != b and obj5 != bg5 and
                normal == (bg5 if i == 723 else obj5), "Wrong visible layer")


def render(data):
    verify(data)
    s = data["totals"]
    c = data["clocks"]
    host = f"https://github.com/sharivan/XSharp/blob/{display.HOST}"
    enemies = host + "/XSharp.Enemies.X2/Enemies/Functional"
    shots = []
    for r in data["hits"]:
        one, two = r["screens"]
        dx, dy = r["overlap"]
        shots.append(f"| {r['t']} | {r['marker']} | `${r['body']:04X}` | `${r['shot']:04X}` | "
                     f"{dx}, {dy} | {one[0]} | {one[1]} → {two[1]} |")
    pipes = []
    for r in data["fires"]:
        first, _, last = r["screens"]
        dx, dy = r["overlap"]
        pipes.append(f"| {r['t']} | {r['marker']} | {r['source']} | `${r['tail']:04X}` | "
                     f"{dx}, {dy} | {first[0]} / {first[1]} | {first[2]} | {last[2]} |")
    layers = []
    for i, shared, visible, x, y, actor, key, pipe, other, word_a, word_b, seen in data["overlaps"]:
        layers.append(f"| {i} | {visible} / {shared} | ({x}, {y}) | {actor} / `${key:02X}` | "
                      f"{pipe} / `${other:02X}` | `${word_a:04X}` | `${word_b:04X}` | `${seen:04X}` |")
    warnings = ", ".join(f"{key} {v['waterboxHashMismatch']}/{v['x11BadMatch']}"
                         for key, v in sorted(data["warnings"].items()))
    return f"""# B61 · X2 Morgun, collision timing and visible layers

In [Stag Final Climb](../stag-final-climb-source.json), **none of the
six lethal contacts has a shared opaque pixel between Morgun and the
winning shot on that display**. The shot moves or changes its descriptor
before the weapon check. The picture still shows an earlier command.
By the next display Morgun is gone. The six contacts all pass the
integer rectangle test, including a horizontal tie at visit 1766.

## Weapon contacts

A visit numbered *t* ends at the low-WRAM sample with index *t*.
The last two columns count opaque in-bounds points in the two OBJ
assemblies before selecting their winners against other layers.
Morgun counts are on display *t*. Shot counts show *t* and *t+1*.
The two margins are summed half-extents minus absolute center separation
on X and Y. Zero is a hit. Pointers in the tables use bank `$06`.

| Visit | Marker | Body | Shot | X, Y margins | Morgun | Shot now → next |
|---:|---:|---|---|---|---:|---:|
{chr(10).join(shots)}

At 1766 the right-facing body has center X=2748 and radius 10.
The shot has center X=2714 and radius 24. Both meet at X=2738.
At 2055 the charge changes from `$B688` to `$B68C` without moving
its origin. The incoming body `$C823` leaves two pixels of vertical
margin. Substituting the outgoing tail would miss by 34. Across the six
hits, that substitution passes only at 1542. It is a geometric control.
The actual negative result suppresses tail publication in all six.

## Ignition and delay

The source column identifies the update whose tail the pipe sees.
Only at 721 does the actor precede the pipe in slot order. The shared
columns count actual opaque points common to both screen assemblies.
All four gas scans succeed. Replacing the tail with its source visit's
primary body misses at 261 and 421.

| Visit | Marker | Source | Tail | X, Y margins | Morgun / gas | Shared at t | Shared at t+2 |
|---:|---:|---:|---|---|---:|---:|---:|
{chr(10).join(pipes)}

At 421 the three gas cells begin at OAM Y=245 and do not reach a
visible row. At 1310 there is no gas submission in the displayed
command. On all four ignition visits the pipe still holds `$CDD8`.
It installs `$CDDD` on the next visit. None of the four displays at
*t+1* has visible gas pixels. The first fire command reaches *t+2*.

## Which layer wins

At 721, all 15 shared points take Morgun's color. At 723 the lower
slot still wins all 26 OBJ contests. The full image uses the background
at one of those points. The table gives a sample on each display with
overlap, physical slot / CGRAM index and the observed BGR555 colors.
The second sprite is gas at 721 and fire at 723 and 1312.

| Display | Morgun visible / shared | Point | Morgun | Pipe | OBJ only | BG only | Full |
|---:|---:|---|---|---|---|---|---|
{chr(10).join(layers)}

Across {s['pictures']} eligible displays, {s['parts']:,} matched cells yield
{s['opaque']:,} opaque Morgun points. {s['empty']} of the eligible displays
have no in-bounds ink. No other OBJ covers an opaque Morgun point.
Backgrounds cover {s['background']:,}, leaving {s['winner']:,} points
distinct from the BG-only view. As a diagnostic, project the two contact
rectangles at the command's world origin and count integer screen points
with both edges included. {s['body']:,} lie in the primary body,
{s['tail']:,} in the published tail and {s['neither']:,} in neither.
The first two counts can overlap. This compares geometry to art without
treating opaque pixels as a collision mask.

## Native path and host

The [actor probe](p04-stag-actors.md) supplies a replay from the
preceding low-memory sample and the [pipe study](p04-stag-vents.md)
sets out the four original ignitions. This experiment pairs them with
new display captures. In {c['contacts']} calls reaching the weapon check,
the integer position changes {c['moved']} times and the pose changes
{c['changedPose']} times. Replacing the incoming marker with the
outgoing one changes the primary descriptor {c['changedBody']} times.
Reversing that substitution for the tail lookup changes the candidate
{c['changedTail']} times, including visits where publication is suppressed.

The [Morgun listing](../native-code/x2/x2-actor-morgun.md) uses
`$06:C7F7 + (marker & 15)`. The low nibble selects ten-byte records at
`$06:C805`. The high nibble selects five-byte records at `$06:C84B`.
Use the first four bytes as signed X and Y offsets then unsigned radii.
Mirror X with flag `$40`. The pointer at D+`$20` changes from the body
to the tail after a surviving contact, with D+`$3B` set to one.
The [pipe](../native-code/x2/x2-shared-02cb81.md) can consume this
pointer even when its own image is absent. Selected instructions below
use headerless offsets, DBR `$06`, M8/X8 and the current actor in D.

```text
ROM     SNES     Instruction        Role
013986  02:B986  JSR $BC62          Latch the incoming body.
01398B  02:B98B  JSR ($B9BC,X)      Advance movement and the script.
01398E  02:B98E  JSL $08D752        Check the player at the new position.
013992  02:B992  JSL $08D79A        Check weapons with the latched body.
013998  02:B998  BMI $02:B9AD       A negative result bypasses publication.
01399E  02:B99E  JSR $BC85          Select the outgoing tail.
0139A1  02:B9A1  JML $00D859        Enter the display path.
014B85  02:CB85  JSL $08D7D5        Scan candidates from the pipe slot.
014BA3  02:CBA3  STA $33            Queue ignition for the next visit.
```

At `{display.HOST[:9]}` the [host body latch]({enemies}/Morgun.cs#L76-L81)
and [two boxes]({enemies}/Morgun.cs#L112-L126) implement separate
incoming body and terrain descriptors. The
[buster comparison]({host}/XSharpShared/Engine/Players/X2/X2BusterControl.cs#L118-L124)
includes equality, as required at 1766. The
[pipe]({enemies}/GasPipe.cs#L127-L150) queries the current
[tail]({enemies}/Morgun.cs#L359-L372) with fixed-point
[box edges]({host}/XSharpShared/Math/Fixed/Geometry/Box.cs#L882-L899).
Check which slot has advanced at the time of that query, especially
at 421. The data does not establish a missed live host contact.
No Windows render or unrecorded player approach was tested.

## Reproduce

[The receipt](b61-morgun-display.json) contains counts, contact
margins, selected points and a digest of per-display observations.
[The observer](../../../tools/parity/linux_x2_morgun_display.py)
uses three muted Linux BizHawk 2.11 processes with Xvfb, Lua 5.4 and
the movie's BSNESv115+ core. All {data['frames']} sampled displays agree
on WRAM, VRAM, CGRAM, OAM, APURAM and the frame logs across all three
views. Display 0 is the initial state. Use command *t−1* on display *t*,
except that displays {', '.join(map(str, data['holds']))} repeat the
previous OAM. The marker, actor position and camera of the matched
command drive the projection. The observer checks all 128 OAM records,
the line budgets at the tested points, and isolated and composed RGB5.
The logs report Waterbox MemoryBlock / X11 BadMatch warnings by view
({warnings}). All three processes completed the requested prefix.

Use Python 3.14 with Pillow. Set `XSHARP_TEST_ROM_X2` to the private
USA revision, `XSHARP_TEST_SCENE_DIR` to the existing [scene
directory](../../../tools/parity/linux_wram_reference.py) and
`XSHARP_TEST_X2_MORGUN` to the private captures. For a fresh directory
add `--capture --emulator /path/to/EmuHawk.exe --cx4 /path/to/firmware`.
Omit both path arguments for an offline check. Add `--write` to
regenerate the report.

```sh
python -B tools/parity/linux_x2_morgun_display.py --private "$XSHARP_TEST_X2_MORGUN" --scenes "$XSHARP_TEST_SCENE_DIR"
python -B tools/parity/test_x2_morgun_display.py -v
```
"""


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    for name in ("private", "scenes", "emulator", "cx4"):
        parser.add_argument("--"+name, type=Path)
    parser.add_argument("--capture", action="store_true")
    parser.add_argument("--write", action="store_true")
    args = parser.parse_args()
    receipt, report = DEST.with_suffix(".json"), DEST.with_suffix(".md")
    require(bool(args.private) == bool(args.scenes), "Use --private and --scenes together")
    if args.capture:
        require(args.private and args.emulator and args.cx4 and os.environ.get("XSHARP_TEST_ROM_X2"),
                "Provide --private, --scenes, --emulator, --cx4 and XSHARP_TEST_ROM_X2")
        folder = display.private(args.private)
        folder.mkdir(mode=0o700, parents=True, exist_ok=False)
        movie = display.private(args.scenes)/Path(vents.MOVIE).stem/"recording.bk2"
        for view in display.VIEWS:
            capture(folder, view, args.emulator.resolve(), movie, Path(os.environ["XSHARP_TEST_ROM_X2"]),
                    args.cx4.resolve())
    data = (study(args.private, args.scenes, vents.asm.load_game("X2")) if args.private
            else json.loads(receipt.read_bytes()))
    content = render(data)
    raw = json.dumps(data, sort_keys=True, indent=2)+"\n"
    if args.write:
        if args.private:
            receipt.write_text(raw, encoding="utf-8")
        report.write_text(content, encoding="utf-8")
    else:
        require(report.read_text(encoding="utf-8") == content and receipt.read_text(encoding="utf-8") == raw,
                "Regenerate B61 with --write")
    print(f"B61 X2: {data['frames']} displays per view, {len(data['hits'])} hits, {len(data['fires'])} ignitions")


if __name__ == "__main__":
    main()
