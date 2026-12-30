"""P04, B57 and B61. Resolve the other enemy slots in X2 Stag Final Climb."""

import argparse
from collections import Counter
from hashlib import sha1
import json
from pathlib import Path

from linux_movie_audit import require
from native_probe import Probe
import native_x2_stag_vents as vents

DEST = Path(__file__).resolve().parents[2] / "docs/parity/cloud-reviews/p04-stag-actors"
ACTORS, word, marker = vents.ACTORS, vents.word, vents.marker
CONTROL, MORGUN, BEETRON, PIPE = 0x02, 0x1F, 0x22, 0x30
SHOT = 0x10D8
IDENTITIES = (CONTROL, MORGUN, BEETRON, PIPE)


def occupied(data):
    return [(d, data[d+10]) for d in ACTORS if data[d]]


def duplicate(low):
    slots = [d for d, kind in occupied(low) if kind == CONTROL and not low[d+1]]
    require(len(slots) <= 1 and all(word(low, d+10) == 0x0402 and marker(low, d) == 81 for d in slots),
            "Unexpected duplicate key or concurrent placement")
    return slots[0] if slots else 0


def observed(memory):
    """Census each sampled occupation, including the saved state and the last pending Beetron."""
    require(len(memory) == vents.LAST+1, "Incomplete recording")
    counts, holds, heads, gaps = (Counter() for _ in range(4))
    ranges, live = [], {}
    for i, low in enumerate(memory):
        d = 0x0D58
        require(low[d] and low[d+10] == BEETRON and marker(low, d) == 45 and
                tuple(low[d+1:d+4]) == (0, 4, 0) and (word(low, d+5), word(low, d+8)) == (1688, 1536) and
                (word(low, d+54), word(low, d+56)) == (0x1A18, 0x1A38) and
                all(low[s] and low[s+10] == 0x10 for s in (0x1A18, 0x1A38)), "Changed Beetron or links")
        require(not any(low[k] for k in (0x1F25, 0x1F26, 0x1F27, 0x1F28, 0x1F35)),
                "Different weapon or enemy scheduler mode")
        pending = duplicate(low)
        if pending:
            gaps[pending] += 1
        now = dict(occupied(low))
        if i:
            before = memory[i-1]
            if before[0x09CE]:
                for slot, kind in occupied(before):
                    holds[kind] += 1
                    require(before[slot:slot+64] == low[slot:slot+64], "Changed held enemy")
            else:
                require(low[0x0A05] != 0x33, "Beetron trigger material observed")
                heads[low[0x0A03] & 3] += 1
        for slot in tuple(live):
            if now.get(slot) != MORGUN:
                live.pop(slot)[3] = i
        for slot, kind in now.items():
            require(kind in IDENTITIES, "Unknown enemy")
            counts[kind] += 1
            if kind == MORGUN:
                if slot not in live:
                    require(low[slot+1] == 0, "Missing Morgun setup")
                    entry = [marker(low, slot), slot, i, None]
                    ranges.append(entry)
                    live[slot] = entry
                require(marker(low, slot) == live[slot][0], "Replaced occupied Morgun marker")
    require(not live and occupied(memory[-1]) == [(0x0D58, BEETRON)], "Unexpected endpoint")
    return dict(occupied=[counts[k] for k in IDENTITIES], held=[holds[k] for k in IDENTITIES],
                links=[heads[k] for k in range(4)], duplicates=[gaps[d] for d in (0x0DD8, 0x0E98)],
                spans=ranges)


class ActorRAM(vents.Frame):
    def __init__(self, low, region):
        super().__init__(low)
        self.region = region

    def get(self, key, default=0):
        if key in self:
            return self[key]
        if key in self.region:
            return self.region[key]
        return super().get(key, default)


def setup(image, root):
    """Use a fresh stage directory and the checked save's two-byte control and object lookups."""
    import native_x2_moth_receiver as rx
    from native_x2_moth_modes import WRAM
    from test_x2_beetron_walls import stage

    require(sha1(image).hexdigest() == vents.asm.REVISIONS["X2"], "Different X2 revision")
    high = {k: b for k, b in stage(image)._ram.items() if k >= 0x7E2000}
    source = vents.reference()
    saved = rx.read_verified_state(root / Path(source["movie"]).stem / "recording.bk2", source["movie_sha256"])
    cells = {0x7F81FE, 0x7F81FF}
    for kind in IDENTITIES[:3]:
        index = vents.asm.read(image, 0x06A34E+2*(kind-1), 1)[0]
        cells.update((0x7F8200+index, 0x7F8300+index))
    indexes = {a: divmod(WRAM+a-0x7E0000, rx.PAGE) for a in cells}
    pages = rx.pages(saved, {index for index, _ in indexes.values()})
    high.update({a: pages[index][off] for a, (index, off) in indexes.items()})
    return high


class Decisions(list):
    def __init__(self, p):
        super().__init__()
        self.p = p

    def clear(self):
        super().clear()
        self.hit = []
        self.body = []

    def append(self, pc):
        p = self.p
        if pc == 0x02B992:
            d = p.d
            self.body = [p.word(d+32), p.word(d+5), p.word(d+8), p.byte(d+59)]
        if pc == 0x08DAD4:
            s = p.x
            require(not self.hit and s in range(SHOT, 0x1318, 64), "Unexpected weapon winner")
            self.hit = [s, p.byte(s+10), p.word(s+32), p.word(s+5), p.word(s+8), p.y, p.byte(0x06F3A4+p.y)]
        super().append(pc)


class Dispatch(Probe):
    def __init__(self, image, high):
        super().__init__(image, db=6)
        self.region = high
        self.trace = Decisions(self)

    def reset(self, previous):
        self._ram = ActorRAM(previous, self.region)
        self.db, self.d, self.p, self.s = 6, 0, 0x34, 0x01FF
        self.a = self.x = self.y = 0
        for a in (0x09CB, 0x09CC):
            self.put(a, previous[a]+1)

    def block(self, d):
        return bytes(self.byte(d+j) for j in range(64))

    def call(self, previous, d, *, rng=True, weapons=True, shape=None):
        """Use the prior low sample and no writes from any other independent trial."""
        self.reset(previous)
        if previous[d+10] == MORGUN:
            if rng:
                self.run(0x08CB42)
            if weapons:
                for a in (0xE9, 0xA4, 0x1F38):
                    self.put(a, 0)
                self.run(0xCEAB, stop=(0xCEBD,), limit=6500)
                require(0xD0A0 in self.trace and self.pc == 0xCEBD, "Missing weapon prepass")
            if shape is not None:
                self.put(SHOT+32, shape)
        self.d = d
        self.run(0xD211, limit=6500)
        require(self.s == 0x01FF and 0xD225 in self.trace, "Wrong actor entry or return")
        return self.block(d)

    def camera(self, before, after):
        """Recheck the release and reuse separately. Only the camera endpoint comes from the later sample."""
        prior, pending = duplicate(before), duplicate(after)
        if prior:
            require(self.call(before, prior)[0] == 0 and 0x01ACDE in self.trace, "Not a direct release")
        else:
            self.reset(before)
        for start, width, count in ((0x0D18, 64, 15), (0x1518, 48, 16),
                                    (0x1818, 32, 40), (0x1D18, 16, 16)):
            for d in range(start, start+width*count, width):
                link = self.word(d+12)
                if self.byte(d) and 0xFA02 <= link <= 0xFE00 and (link-0xFA02) % 5 == 0:
                    self.put(0x7E0000+link, 1)
        self.db, self.d, self.p, self.s = 6, 0, 0x34, 0x01FF
        for a, prev in ((0x1E5D, 0x1E7A), (0x1E60, 0x1E7C)):
            require(word(before, a) == word(after, prev), "Different camera predecessor")
            self.put(prev, word(before, a), 2)
            self.put(a, word(after, a), 2)
        self.run(0xDC50, limit=50000)
        for d in {prior, pending} - {0}:
            require(self.block(d) == after[d:d+64], "Changed post-camera occupant")
        return [prior, pending, word(before, 0x1E60), word(after, 0x1E60), self.trace.count(0xDD92)]


def signature(data):
    return [data[1], word(data, 32), data[39], data[59]]


def impact(p, before, d, i):
    """Repeat the contact at the same body and compare two weapon-order controls."""
    t = p.trace
    event = dict(display=i, marker=marker(before, d), slot=d, body=t.body, hit=t.hit)
    event["orientation"] = [p.byte(s+k) & (64 if k == 17 else 255) for s in (d, SHOT) for k in (17, 4, 7)]
    require(event["orientation"] == [before[s+k] & (64 if k == 17 else 255) for s in (d, SHOT) for k in (17, 4, 7)],
            "Changed facing or fractions")
    require(t.hit and 0x02B9AD in t and 0x02BC85 not in t and p.byte(d+39) == 128 and not p.byte(d+59),
            "Unconfirmed lethal contact")
    old = p.call(before, d, weapons=False)
    require(not t.hit and t.body == event["body"] and 0x02BC85 in t, "Weapon order control changed")
    event["before"] = signature(old)
    if event["hit"][1] == 3:
        event["shape"] = []
        for shape in (0x88, 0x8C):
            case = p.call(before, d, shape=shape)
            require(t.body == event["body"] and [p.word(SHOT+5), p.word(SHOT+8)] == event["hit"][3:5],
                    "Shot or Morgun moved between controls")
            event["shape"].append([shape, *signature(case), bool(t.hit)])
    return event


def evidence(image, root):
    memory = vents.samples(root)
    census = observed(memory)
    p = Dispatch(image, setup(image, root))
    totals = Counter()
    calls = Counter()
    rng, hits, camera, exit_rows, transfer = [], [], [], [], []
    for i, (before, after) in enumerate(zip(memory, memory[1:]), 1):
        if before[0x09CE]:
            continue
        prior = duplicate(before)
        if prior or duplicate(after):
            camera.append([i, *p.camera(before, after)])
        for d, kind in occupied(before):
            if kind == PIPE:
                continue
            result = p.call(before, d)
            calls[kind] += 1
            t = p.trace
            totals["instructions"] += len(t)
            if d == prior:
                require(result[0] == 0 and 0x01ACDE in t, "Duplicate was not released")
                totals["duplicates"] += 1
                continue
            require(result == after[d:d+64], f"Different slot D={d:04X} at {i}")
            if kind == BEETRON:
                require(0x07D170 in t and 0x07D17E in t and 0x07D17F not in t, "Unexpected Beetron launch")
                totals["material"] += int(0x07D177 in t)
            elif kind == CONTROL:
                require(marker(before, d) == 39, "Unexpected controller marker")
                totals["timer"] += int(0x01AD2D in t)
                if 0x08C9DF in t:
                    transfer.append(i)
                if i >= 3240:
                    exit_rows.append([i, word(before, 0x1E5D), word(after, 0x1E5D), *result[:2], result[19]])
            else:
                require(kind == MORGUN, "Unexpected enemy")
                totals["published"] += int(0x02BC85 in t)
                if t.hit:
                    hits.append(impact(p, before, d, i))
                elif 0x02BC0F in t:
                    require(t.count(0x08CB42) == 1, "Unexpected setup random sequence")
                    alt = p.call(before, d, rng=False)
                    diff = [j for j, (x, y) in enumerate(zip(result, alt)) if x != y]
                    require(diff in ([], [54]), "RNG control changed another field")
                    rng.append([i, marker(before, d), result[54], alt[54]])
    return dict(observed=census, visits=[calls[k] for k in IDENTITIES[:3]], counts=dict(totals),
                transfer=[len(transfer), transfer[0], transfer[-1]], camera=camera, exit=exit_rows, rng=rng, hits=hits)


def verify(data):
    source = data["observed"]
    require(source["occupied"] == [3265, 711, 3488, 11870] and source["held"] == [9, 6, 9, 54] and
            source["links"] == [3065, 341, 72, 0] and source["duplicates"] == [20, 3],
            "Different occupation or suspension totals")
    require(source["spans"] == [[87, 0x0F58, 221, 336], [86, 0x0DD8, 313, 448], [71, 0x0E98, 391, 468],
                                [87, 0x0DD8, 681, 784], [87, 0x0ED8, 1281, 1330], [86, 0x0ED8, 1480, 1543],
                                [70, 0x0E98, 1696, 1767], [79, 0x0E18, 1863, 1922], [76, 0x0E58, 2017, 2056]] and
            sum(b-a for _, _, a, b in source["spans"]) == source["occupied"][1], "Changed Morgun lifetime")
    require(data["visits"] == [3256, 705, 3478] and sum(data["visits"])+11816+sum(source["held"])+1 == 19334 and
            data["counts"] == dict(instructions=612140, timer=3231, material=413, published=678, duplicates=23),
            "Changed dispatch totals")
    require(data["exit"] == [[3240, 2684, 2688, 1, 2, 8], [3241, 2688, 2691, 1, 4, 8],
                            [3242, 2691, 2695, 0, 0, 8]] and data["transfer"] == [404, 7, 3240],
            "Changed horizontal gate or countdown")
    camera = []
    for start, levels, slots in (
            (1839, [481, 478, 475, 472, 469, 467, 465, 463, 461, 460, 459, 459], [0xDD8]*10),
            (1860, [459, 454, 449, 445], [0xE98]*2),
            (2972, [484, 480, 477, 474, 471, 468, 466, 464, 462, 462], [0xDD8]*8),
            (2991, [462, 461, 456, 452, 447], [0xDD8, 0xDD8, 0xE98])):
        for j, (old, new) in enumerate(zip([0]+slots, slots+[0])):
            i = start+j
            camera.append([i, old, new, levels[j], levels[j+1], int(bool(new))+int(i in (1860, 2993))])
    require(data["camera"] == camera, "Changed reuse or placement")
    require(data["rng"] == [[223, 87, 0, 1], [286, 87, 0, 0], [315, 86, 0, 0], [389, 86, 0, 0],
                           [393, 71, 0, 1], [683, 87, 1, 0], [1283, 87, 1, 0], [1482, 86, 1, 1],
                           [1698, 70, 0, 1], [1865, 79, 1, 0], [2019, 76, 1, 1]], "Changed random choice")
    expected = (
        (467, 71, 0xC805, 2774, 782, 240, 136, 0xB5DA, 2768, 786, 0xC85A),
        (1329, 87, 0xC823, 2632, 1119, 96, 48, 0xB688, 2630, 1141, 0xC85F),
        (1542, 86, 0xC823, 2616, 955, 224, 112, 0xB68C, 2624, 953, 0xC85F),
        (1766, 70, 0xC805, 2742, 663, 192, 32, 0xB68C, 2723, 649, 0xC855),
        (1921, 79, 0xC823, 2632, 454, 128, 128, 0xB68C, 2644, 469, 0xC85F),
        (2055, 76, 0xC823, 2648, 298, 16, 200, 0xB68C, 2628, 331, 0xC85F))
    for record, row in zip(data["hits"], expected, strict=True):
        i, event, body, x, y, fx, fy, shot, sx, sy, tail = row
        slot, = [d for k, d, a, b in source["spans"] if k == event and a < i == b-1]
        right = 64 if event in (70, 71) else 0
        dash = i == 467
        weapon = [SHOT, 6 if dash else 3, shot, sx, sy, 0x12A if dash else 0x127, 5 if dash else 8]
        target = dict(display=i, slot=slot, marker=event, body=[body, x, y, 0], hit=weapon,
                      orientation=[right, fx, fy, right, 0 if dash else 64, 0], before=[2, tail, 1, 1])
        if not dash:
            target["shape"] = [[k, 4, body, 128, 0, True] for k in (0x88, 0x8C)]
            if i == 2055:
                target["shape"][0] = [0x88, 2, tail, 1, 1, False]
        require(record == target, f"Different weapon, body or control at {i}")


def render(data):
    verify(data)
    table = []
    for row in data["hits"]:
        body, x, y, _ = row["body"]
        _, _, shape, sx, sy, _, damage = row["hit"]
        table.append(f'| {row["display"]} | {row["marker"]} | ${row["slot"]:04X} | ${body:04X} | '
                     f'({x}, {y}) | ${shape:04X} | ({sx}, {sy}) | {damage} |')
    return """# P04, B57 and B61 · Enemy slots on Stag Final Climb

The last Morgun dies on **2055** even though the charged shot stays at
(2628, 331). The weapon pass changes its contact descriptor from
$B688 to $B68C. Returning the low byte to $88 for that comparison
alone leaves the enemy alive. This distinction matters to the striped
pipe because the hit prevents publication of a live tail.

## Coverage

[The receipt](p04-stag-actors.json) joins the [pipe study](p04-stag-vents.md).
Every one of the 19,334 occupied enemy records across the 3,488 saved
samples is accounted for. Count a slot at the start of a transition.
The last sample still contains one Beetron.

| ID | Marker or role | Sampled slots | Held | Independent calls |
| --- | --- | ---: | ---: | ---: |
| $02 | 39 and 81 | 3,265 | 9 | 3,256 |
| $1F | Morgun | 711 | 6 | 705 |
| $22 | Beetron | 3,488 | 9 | 3,478 |
| $30 | Gas Pipe | 11,870 | 54 | 11,816 |
| Total | | 19,334 | 78 | 19,255 |

The [actor checks](../../../tools/parity/native_x2_stag_actors.py)
start at $00:D211 with D set to the occupied slot, DBR 6, both widths
eight, a private stack and the preceding sample's low memory.
The stage 04 foreground and event directory come from the USA image.
The recording's checked initial state supplies the lookup words.
Every held 64-byte slot stays unchanged. The first three rows take
7,439 dispatches and 612,140 instructions within those calls.
The controls use separate visits, including a short weapon pass and
a camera pass for the duplicate placements. Each call compares all
64 destination bytes, after camera allocation in the duplicate cases.
This is a local replay with other slots at their sampled positions.
A complete scheduler replay is a separate check of the ordering.

## Six lethal contacts

These are the post-move body and weapon origins in whole pixels.
$02:B992 still uses the incoming body. At $08:DAD4 all six winners
are in $10D8. The first reads $06:F4CE and the others read $06:F4CB.

| Display | Marker | D | Body | Morgun | Weapon | Shot | Damage |
| ---: | ---: | --- | --- | --- | --- | --- | ---: |
""" + "\n".join(table) + """

All 705 calls reproduce the 64-byte slots after a single $08:CB42
update and the ordinary $00:CEAB to $00:CEBD weapon pass. The
weapon and actor gates are zero throughout. No later player or
weapon state is supplied. Repeating each lethal call without that
pass preserves the measured body and position, leaves one HP and
publishes a tail instead. The hit path reaches $02:B9AD, leaves
the HP byte at $80, suppresses $02:BC85 and enters lifetime 4.
The following ordinary call frees the slot.

The [earlier contact controls](../native-morgun/contacts.md)
explain how $C805 and $C823 differ. Of eleven action choices
at $02:BC0F, omitting the preceding random update changes only
+$36 at 223, 393, 683, 1283, 1698 and 1865. The other five produce
the same choice. These eleven decisions include two repeats after
the actors at markers 87 and 86 first choose a path. Nine
lifetimes include six holds. An elapsed display count alone cannot
identify the action visit.

## Two contacts missed by the fixed body

The [compiled control](../../../tools/parity/test_x2_stag_weapons.py)
uses the XSharp 999a448e X2BusterControl with each observed facing and
both origins, including their fractions. It compares the same shot
against the selected native body and Morgun.Data.Hitbox. In this build
ContentEnemy returns the latter for both ordinary bounds. Its local
edges are (-16, -28, 20, 10) for the default left facing. The $C823
body has center (-8, 1) and radii (7, 16), ending seven pixels lower.
Both right-facing bodies are mirrored.

For ID 03 the control steps the weapon five times for its final
preparation shape (26 by 18) and six for first flight (48 by 36).
It places the resulting local box at the shot origin. The CPU
control also tests both by changing only $10F8 after weapon motion.
The compiled intersection with the selected native body agrees on
all eleven tests, including the ID 06 dash shot. With the fixed
body four of the six recorded lethal contacts are accepted.

The numbers below are the weapon top minus the actor bottom after
integer rounding. Positive values give the separating vertical gap.
Both actors face left and horizontal overlap holds for both shots.

| Display | Shape | Native gap | Fixed gap | Native contact | Fixed contact |
| ---: | --- | ---: | ---: | --- | --- |
| 1329 | $B688 measured | -4 | 3 | Yes | No |
| 1329 | $B68C control | -13 | -6 | Yes | Yes |
| 2055 | $B688 control | 7 | 14 | No | No |
| 2055 | $B68C measured | -2 | 5 | Yes | No |

At 2055 the preparation control preserves $C85F, +$3B equal
to one and lifetime 2. The measured hit instead leaves $C823,
+$3B zero and lifetime 4. This explains the state entering
[the 2056 pipe comparison](p04-stag-vents.md#a-fifth-comparison-on-2056).
The experiment holds positions fixed. It does not establish that
the autonomous engine reaches either pair of origins.

## Rejected duplicates and the active controller

Marker 39 occupies $0D18 at the start. It advances 3,231 times
and reaches $08:C9DF on 404 visits between 7 and 3240. On 3240
the camera enters at X 2684 and exits at 2688. $01:AD17 still
admits the call and the countdown becomes eight. On 3241 X 2688
is outside the [half-open interval](../native-code/x2/x2-actor-02.md).
Mode 4 keeps the count at eight. The next visit releases the slot.

Marker 81 has the same $0402 key. $01:ACDE rejects it immediately
on 23 calls. Checking occupied slots alone can conceal the release.
The separate $00:DC50 control uses the preceding camera position
and the measured new camera endpoint. It rebuilds the linked
occupation flags after the duplicate rejection. Across 27 relevant
transitions the duplicate first appears four times, returns to
the same slot 18 times, changes slots once and disappears four times.
At 2993 the camera moves from Y 456 to 452. Marker 80 takes the
vacated $0DD8 and marker 81 is admitted at $0E98. This reuse
explains why the apparent continuous runs are multiple allocations.

## Limits for B57, B59 and B60

Marker 45 at $0D58 remains at (1688, 1536) with the two $10
links at $1A18 and $1A38. $07:D170 runs on all 3,478 admitted
calls and the material comparison at $07:D177 runs 413 times in
the preceding-sample control. None of the admitted samples has
material $33. All controls return through $07:D17E. This recording
cannot exercise the later charge, horn, break or destruction cases.

From `tools/parity`, run
`python -m unittest test_x2_stag_actors test_x2_stag_weapons`.
Set `XSHARP_TEST_SCENE_DIR` for the private samples and also
`XSHARP_TEST_ROM_X2` for CPU dispatches. The optional
`XSHARP_TEST_ACTOR_BUILD` points to the .NET 9 test output of
999a448e with embedded enemy geometry, test dependencies and
portable symbols. The report contains no transfer contents.
"""


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--private", type=Path, help="Root of the pinned scene recordings")
    parser.add_argument("--write", action="store_true")
    args = parser.parse_args()
    receipt, report = DEST.with_suffix(".json"), DEST.with_suffix(".md")
    data = evidence(vents.asm.load_game("X2"), args.private) if args.private else json.loads(receipt.read_bytes())
    page = render(data)
    if args.write:
        if args.private:
            receipt.write_text(json.dumps(data, indent=2, sort_keys=True)+"\n", encoding="utf-8")
        report.write_text(page, encoding="utf-8")
    else:
        require(json.loads(receipt.read_bytes()) == data, "Different enemy controls")
        require(report.read_text(encoding="utf-8") == page, "Stale Stag report")
    print(f"Checked {sum(data['visits']):,} non-pipe calls and {len(data['hits'])} lethal contacts.")


if __name__ == "__main__":
    main()
