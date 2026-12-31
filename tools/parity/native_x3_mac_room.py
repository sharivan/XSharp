"""B360/B361. Test the foreground bank used between the two X3 character handoffs."""
import argparse
from collections import Counter, defaultdict
from dataclasses import dataclass
from io import BytesIO
import json
from struct import unpack
from zipfile import ZipFile

import annotated_routines as asm
from linux_movie_audit import require
import native_layouts as layouts
import native_resource_streams as streams
import native_stage_palettes as colors
import native_tile_programs as transfers
from native_x3_bg_coverage import initial_tiles
from test_x3_intro_identity import PAUSES, handoff_start, intro_passes, run_job
from test_x3_intro_return import lead, scene

DEST = asm.ROOT / "docs/parity/cloud-reviews/b361-mac-room.md"
PACKAGE = asm.ROOT / "XSharp.LevelSandbox/Assets/Levels/X3/00.xlevel"
X, Y, START, END = 6144, 512, 768, 971
LENGTH = (END - START) * 32


def decode(buf):
    """Decode one 4bpp character in row order. Keep color indices private."""
    require(len(buf) == 32, "Missing character")
    return tuple(tuple(sum((buf[2*y + (p & 1) + 16*(p >> 1)] >> (7-x) & 1) << p
                           for p in range(4)) for x in range(8)) for y in range(8))


def load_tiles(image):
    """Run the actual three decoder jobs. Ignore the unproven final 96 stage bytes."""
    def worker(key, size):
        cpu, _ = streams.probe("X3", image, key)
        pairs = [(a, b) for a, b in cpu.writes if 0x7F0000 <= a < 0x7F8000]
        require(len(pairs) == size and all(a == 0x7F0000+i for i, (a, _) in enumerate(pairs)),
                "Unexpected staging range")
        return bytes(b for _, b in pairs)

    require(unpack("<BHHB", asm.read(image, 0x06F4B1, 6)) == (0x1B, 32256, 0x9100, 255),
            "Unexpected stage transfer")
    base = initial_tiles(image) + worker(0x1B, 32160)
    require(streams.descriptor("X3", image, 0x81) == (0x06F9B7, 0x278799, 6496),
            "Different stage 00 handoff stream")
    return base, worker(0x81, LENGTH), worker(0x82, 8192)


def windows(buffers):
    a, b, c = buffers
    return a[START*32:END*32], b, c[:LENGTH]


def indices(buf):
    return tuple(decode(buf[i:i+32]) for i in range(0, len(buf), 32))


def handoff(image):
    """Replay the existing post-ceiling fixture and independently inspect all DMA records."""
    p = handoff_start(image)
    result = intro_passes(p, PAUSES)
    require((p.byte(0x1F18), p.byte(0x1F19), p.byte(0x1FFF) & 2) == (2, 0, 2),
            "Different end of the Zero takeover")
    table = transfers.catalogue("X3", image)
    name = table["stages"][0]["selectors"][1]
    require(name == "06:A130" and table["commands"][name]["source"] == "7F:0000",
            "Different stage 00 tile list")
    require(table["staged"][0] == dict(stage="00", selector="01", record="06:A130",
            candidates=[dict(selector="0F", address="08:8879", resource="81")]),
            "Different object to staging binding")
    _, records = transfers.probe(image, table, 0, 1, delay=2)
    parts = tuple(unpack("<BHHHB", r) for r in records)
    require(parts == tuple((128, 0x4000+512*i, min(1024, LENGTH-1024*i), 1024*i, 127)
                           for i in range(7)), "Unexpected DMA queue contents")
    return result["jobs"], result["heights"][-1][0], parts


def read(archive, key):
    return json.loads(archive.read(key + ".json"))


def layer(image, back=False):
    spec = layouts.GAMES["X3"]
    return layouts.read_layer(layouts.Footprint(image), spec, layouts.pointer_rows(image, spec)[0], back)


def scene_count(bg):
    count = Counter()
    for pos, scene_id in enumerate(bg.layout.grid):
        n = sum(START <= (word & 1023) < END for m in bg.map_words(scene_id) for word in bg.maps[m])
        if n:
            count[pos % bg.layout.width, pos // bg.layout.width] = n
    return count


def exported(archive, fg):
    maps = read(archive, "tilemaps/ForegroundTilemap")["maps"]
    records = read(archive, "tilesets/ForegroundTileset")["tiles"]
    layouts.compare_descriptors(maps, fg)
    tiles = tuple(tuple(tuple(row) for row in r["data"]) for r in records)
    by_id = {}
    for m, words in fg.maps.items():
        for j, w in enumerate(words):
            slot = maps[m]["cells"][j // 2][j % 2]["tile"]
            require(0 <= slot < len(records) and records[slot]["id"] == slot, "Missing package character")
            by_id[w & 1023] = slot
    return by_id, tiles


def palette_crossing(image, before, after):
    """Seed the old package rows, then cross actual stage 00 event 74 on the CPU."""
    spec = colors.GAMES["X3"]
    event = colors.placements.decode_directory(image, colors.placements.DIRECTORIES["X3"])[0][2][74]
    require((event.kind, event.selector, event.parameter, event.x, event.y) == (2, 0x17, 0x45, 6016, 640),
            "Different palette trigger")
    p = colors.Reader(image, spec, 0, 0)
    d = spec.slot
    p.put(d, 1)
    p.put(d+10, event.selector)
    p.put(d+11, event.parameter)
    for base in (d, spec.player, spec.camera):
        p.put(base+5, event.x, 2)
        p.put(base+8, event.y, 2)
    p.run(spec.events)
    for previous, selector, source, target in ((5, 4, after, before), (4, 5, before, after)):
        p.put(spec.player+5, event.x - int(selector == 4), 2)
        colors._seed(p, source)
        p.put(spec.selector, previous)
        request = colors.resolve(image, spec, 0, selector, 0)
        p.check(spec.events, selector, request)
        expected = spec.forward if selector == 5 else spec.reverse
        require(expected in p.trace and tuple(colors._rgba(p.word(0x300+2*i), i) for i in range(128)) == target,
                "Different exported row or direction at the Mac room palette trigger")
    return request.start, request.transfers


def snapshots(image, fg):
    """Read the stage and three live configurations plus a negative control for Maoh's BG2."""
    with ZipFile(PACKAGE) as archive:
        meta = read(archive, "level")
        require((meta["game"], meta["stageId"], meta["sourceSha1"].lower()) == ("X3", 0, asm.REVISIONS["X3"]),
                "Different packaged stage")
        grid = next(g for g in read(archive, "layouts/layouts") if g["name"] == "ForegroundLayout")
        layouts.compare_grid(grid, read(archive, "scenes/scenes"), read(archive, "blocks/blocks"),
                             "ForegroundTilemap", fg)
        rows = read(archive, "resources/index")
        index = {(r["objectTile"], r["backgroundTile"], r["palette"]): r["path"] for r in rows}
        require(len(rows) == len(index), "Duplicate snapshot selectors")
        keys = tuple(sorted({k[i] for k in index}) for i in range(3))
        native = exported(archive, fg)

        def state(*key):
            with ZipFile(BytesIO(archive.read(index[key]))) as inner:
                return exported(inner, fg), colors._bindings(inner, "X3", 0)[0]

        a, before = state(4, 0, 4)
        b, after = state(4, 0, 5)
        c, same = state(5, 0, 5)
        wrong, _ = state(5, 2, 5)
        require(a == b == c == native and after == same, "Review the stage 00 package bindings")
        cycles = []
        for suffix in ("2A", "2B"):
            track = read(archive, "animations/palette-"+suffix)
            cycles.append((track["FirstColor"], len(track["Frames"])))
    crossing = palette_crossing(image, before, after)
    return keys, native, wrong, before, after, crossing, tuple(cycles)


@dataclass(frozen=True)
class Comparison:
    character_slots: int
    splits: int
    shared: tuple
    counts: Counter
    rows: Counter
    columns: tuple
    bounds: tuple


def compare(fg, buffers, state):
    """Compare indices before palette animation, clipping the crossing by screen column."""
    _, (targets, old), (other_targets, other), before, after, _, _ = state
    base, intended, maoh = (indices(b) for b in buffers)
    by_slot = defaultdict(list)
    for key, slot in targets.items():
        if START <= key < END:
            by_slot[slot].append(key)
    shared = tuple(sorted((slot, key) for key, slot in targets.items()
                          if slot in by_slot and not START <= key < END))
    splits = sum(len({intended[i-START] for i in keys}) > 1 for keys in by_slot.values())
    require(len(set(intended)) == END-START, "Revisit character deduplication")
    room = fg.layout.grid[(Y // 256)*fg.layout.width + X // 256]
    require(room == 11, "Different scene in the arena")
    rows, counts, columns = Counter(), Counter(), [0]*256
    used, seen_y = set(), set()
    for pos, m in enumerate(fg.map_words(room)):
        for j, word in enumerate(fg.maps[m]):
            key, pal = word & 1023, (word >> 10) & 7
            x = (pos % 16)*16 + (j % 2)*8
            y = (pos // 16)*16 + (j // 2)*8
            a, c = old[targets[key]], other[other_targets[key]]
            require(a == base[key], "Unexpected stage 00 base character")
            counts["all"] += 1
            if not START <= key < END:
                require(c == a, "An unrelated character changed")
                continue
            b = intended[key-START]
            require(c == maoh[key-START] and a != b, "Incorrect comparison bank")
            used.add(key)
            seen_y.update(range(y, y+8))
            rows[pal] += 1
            counts["high"] += bool(word & 0x2000)
            counts["affected"] += 1
            for v in range(8):
                i = 7-v if word & 0x8000 else v
                for u in range(8):
                    k = 7-u if word & 0x4000 else u
                    prior, correct, later = a[i][k], b[i][k], c[i][k]
                    columns[x+u] += prior != correct
                    counts["indices"] += prior != correct
                    counts["opacity"] += (prior == 0) != (correct == 0)
                    counts["opaque"] += bool(correct)
                    counts["later"] += later != correct
                    counts["static_colors"] += after[pal*16+prior] != after[pal*16+correct]
                    counts["palette"] += before[pal*16+correct] != after[pal*16+correct]
    require(used == set(range(START, END)) and 0 < min(seen_y) <= max(seen_y) < 224,
            "Check visible rows and covered IDs again")
    return Comparison(len(by_slot), splits, shared, counts, rows, tuple(columns), (min(seen_y), max(seen_y)))


def crossing(image, fg, after, columns):
    """Separate CPU control starting at the existing door fixture, with marker 74 already passed."""
    p = lead(image)
    p.put(0x1F1A, 5)
    colors._seed(p, after)
    original = tuple(fg.map_words(11))
    start = 0x7E2800 + 512*11
    require(p.byte(0x7EE800 + 32*2 + 24) == 11, "Incorrect camera scene")
    t, jobs, timeline, maps = -1, [], [], []
    previous = None

    def grant():
        nonlocal t, previous
        t += 1
        p.d = 0
        p.put(0xA8, 256 if t < 259 else 0, 2)
        scene(p, t)
        p.put(0x1F38, 0)
        require((p.word(0x1E60), p.byte(0x1F19), p.byte(0x1F1A)) == (Y, 0, 5),
                "Door changed Y, transfer selector or foreground palette")
        now = tuple(p.word(start + i*2) for i in range(256))
        if now != previous:
            changes = tuple((i, a, b) for i, (a, b) in enumerate(zip(original, now, strict=True)) if a != b)
            require(all(not START <= (word & 1023) < END for _, a, b in changes
                        for k in (a, b) for word in fg.maps[k]), "Door touches the replacement bank")
            maps.append((t, changes))
            previous = now
        camera = p.word(0x1E5D)
        require(X-256 <= camera <= X, "Unexpected horizontal crossing")
        count = sum(columns[:camera + 256 - X])
        timeline.append((camera, p.word(0x09DD), count, p.byte(0x1F18), p.word(0x0D22), p.word(0x0D62)))

    while t < 373:
        grant()
        for slot in (16, 32, 48):
            if p.byte(0x30 + slot):
                first, target = t, p.word(0x32 + slot)
                job = run_job(p, slot, grant)
                jobs.append((first, t, slot, target, job.admissions))
    return jobs, timeline, maps


def measure(image):
    fg = layer(image)
    buffers = load_tiles(image)
    state = snapshots(image, fg)
    comparison = compare(fg, buffers, state)
    door = crossing(image, fg, state[4], comparison.columns)
    return dict(door=door, cpu=handoff(image), comparison=comparison,
                windows=windows(buffers), regions=(scene_count(fg), scene_count(layer(image, True))),
                selectors=state[0], palette=state[5], animations=state[6])


def render(r):
    c = r["comparison"]
    n = c.counts
    jobs, timeline, maps = r["door"]
    assisted, release, parts = r["cpu"]
    fg, bg = r["regions"]
    objects, banks, selectors = r["selectors"]
    first = next(i for i, row in enumerate(timeline) if row[2])
    visible = next(i for i, row in enumerate(timeline) if row[2] == n["indices"])
    cut = []
    for t in (18, 71, first-1, first, 100, 125, 150, visible, 176, 258, 261, 327):
        camera, player, changed, selector, a, b = timeline[t]
        cut.append(f"| {t} | {camera} | {player} | {changed:,} | {selector:02X} | {a:04X} | {b:04X} |")
    doors = "\n".join(cut)
    queue = "\n".join(f"| {i} | 7F:{off:04X} | {dest:04X} | {size:,} |"
                      for i, (_, dest, size, off, _) in enumerate(parts, 1))
    return f"""# B361. The missing foreground characters in Mac's room

X3 stage 00 needs character bank 1 during the playable Zero
segment. The stage file on XSharp `ce0f310a6` enumerates banks
{banks[0]} and {banks[1]}. The foreground map in Mac's room
references all 203 characters replaced by bank 1. The stored
entrance characters disagree at **{n['indices']:,} foreground points**
after the camera reaches the room. Of those, {n['opacity']:,} would
be transparent with bank 0 and opaque with bank 1.

The [room setup](../native-code/x3/x3-shared-03bb75.md) and the
[earlier character change](../native-code/x3/x3-shared-03ac7c.md)
are separate controls. This study joins them through the surviving
VRAM range. The CPU visits below are local to each setup. They do
not establish elapsed display frames between the two rooms.

## Stage 00 transfer at the B360 handoff

X3 USA SHA-1 `{asm.REVISIONS['X3']}`. Bus addresses, headerless
file offsets and selector bytes are hexadecimal. Character numbers,
pixel counts, coordinates, map IDs and visit counts are decimal.

The [stage setup](../native-stage-jobs/x3.md) at $06:F4B1
(file $0374B1) requests 32,256 bytes from resource $1B to VRAM
word $1100. The worker produces 32,160. Keep the last 96 bytes
outside this comparison. The forced-blank routine $00:87D7
initializes the first 16 characters at VRAM word $1000.

After the ceiling event the fixed owner at D=$0CC8 saves the
current object selector at +$43. At $03:ACB6 (file $01ACB6) it
requests a temporary stage 00 resource. The second task uses a
different selector and consumes the staged output.

```asm
03:ACB6  LDA $1F18        ; M8/X8, save the current object route
03:ACB9  STA $43
03:ACBB  LDA #$0F
03:ACBD  STA $1F18
03:ACC0  JSL $00B1DC      ; post slot $10 for $00:B1FC
03:ACC9  LDA $0040        ; later owner visits, poll the first job
03:ACCC  BNE $ACDB        ; Z=0 returns
03:ACD2  LDA #$01         ; after two increments of +$02
03:ACD4  STA $1F19
03:ACD7  JSL $00B5A5      ; post slot $20 for $00:B5CC
00:B5CC  REP #$30         ; task, M16/X16, DBR=$06
00:B5CE  LDA #$0000
00:B5D1  TCD
00:B5D2  LDA $1F19
00:B5D5  AND #$00FF
00:B5D8  ASL A            ; selector 1 adds two to the stage offset
00:B5D9  STA $00
03:ACE9  LDA $43          ; owner again, M8/X8, after timer and floor
03:ACEB  STA $1F18
03:ACEE  STZ $1F19        ; clears the request byte, no undo transfer
```

1. The object directory $08:8623 selects the word at $08:8665.
   Its record $08:8879 (file $040879) stages resource $81 at
   $7F:0000. The [resource descriptor](../native-resource-streams/x3.md)
   at $06:F9B7 (file $0379B7) points to $27:8799 (file $138799).
   The decoder writes exactly {LENGTH:,} consecutive bytes.
2. In the [tile directory](../native-tile-programs/x3.md) read
   $06:A085, then $06:A0A5, then $06:A130 (file $032130).
   The transfer starts at VRAM word $4000. At 32 bytes per
   character, ($4000 − $1000) × 2 ÷ 32 gives character 768.
   The last destination word is $4CAF. Palette offset $000C
   has an empty program.
3. Replay the [existing handoff](../../../tools/parity/test_x3_intro_identity.py)
   with the same 17 supplied reader stalls. The first job spans
   visits {assisted[0][0]}–{assisted[0][1]}, the second {assisted[1][0]}–{assisted[1][1]}.
   At release on visit {release}, $1F18 returns to $02 and $1F19
   to zero. A separate task replay blocks the first two queue
   opportunities and verifies every eight-byte publication.

| Publication | WRAM byte | VRAM word | Bytes |
| ---: | --- | --- | ---: |
{queue}

## Camera crossing and the linked actors

Use the [existing door fixture](../../../tools/parity/test_x3_intro_return.py)
with Zero at (6096,679), camera (5888,512), seed $8A95, object
selector 4 and the post-marker palette 5. Hold Right through
visit 258. Grant the native loader between gameplay passes.
The table clips the affected 8×8 foreground characters to the
camera width. It counts different color indices before animation,
sprites or other layers. The final two columns are the little-endian
ID and subtype words at $0D22 and $0D62.

| Visit | Camera X | Zero X | Different points | $1F18 | Mac | Hanger |
| ---: | ---: | ---: | ---: | --- | --- | --- |
{doors}

The first difference reaches the view at visit {first}. Waiting until
the object selector changes at {jobs[0][0]} or until the pair appears
at 327 would already expose the wrong characters during the scroll.
The two door jobs execute $00:B1FC on {jobs[0][0]}–{jobs[0][1]} and
{jobs[1][0]}–{jobs[1][1]}. Neither schedules a character upload to $4000.

* The foreground room starts at (6144,512). The package's scene
  number 80 corresponds to native scene 11. The layout, scene,
  block and map tables are $35:F800, $38:8000, $16:8000 and
  $18:8000. Compare map indices, collision values, palette numbers,
  layer bits and both flips before resolving the package tile IDs.
* The door changes map positions 144, 160 and 176 from 1, 2, 3 to
  4, 138, 5 on visit {maps[1][0]}. It restores all three on visit
  {maps[2][0]}. These six map definitions are outside the replacement
  range. They cannot explain the widespread difference.
* {n['affected']} of {n['all']:,} 8×8 cells reference the new bank, all
  low priority in source rows {c.bounds[0]}–{c.bounds[1]}. They use palette
  rows 3, 6 and 7 in {c.rows[3]}, {c.rows[6]} and {c.rows[7]} cells. All
  {n['opaque']:,} points in those cells are opaque with the correct bank.
  The row range fits a 224-line view with or without the extra
  SNES source row. Bank 2 would differ at {n['later']:,} points.

## Palette and package controls

The [palette reader](../../../tools/parity/native_stage_palettes.py)
runs marker 74, type 2 ID $17 subtype $45, at X=6016. At 6015
the reverse crossing selects 4. At equality the forward handler
$39:C054 selects 5. List $06:A239 copies $0C:BC80 and $0C:BC60
to $03C0 and $03E0. Both directions reproduce the static package
colors from the opposite state. Changing only palette 4 to 5 with
the correct character data changes {n['palette']:,} static color results
within the affected cells. The {n['static_colors']:,} bank differences
persist with palette 5 fixed. Programs $2A and $2B start at
indices {r['animations'][0][0]} and {r['animations'][1][0]}. Their animation
phases are outside this static comparison.

In `resources/index.json` the {len(objects)} object values, {len(banks)}
background values and {len(selectors)} palette values produce
{len(objects)*len(banks)*len(selectors)} configurations. Compare
(object, background, palette) triples (4,0,4), (4,0,5) and (5,0,5).
All three resolve the same foreground character data as the base
stage. The later (5,2,5) snapshot agrees with resource $82.
No bank 1 snapshot is available in this package.

The {END-START} old native IDs collapse to {c.character_slots} package
slots. Their replacements are all distinct. {c.splits} existing slots
each need more than one new pattern. Four slots also serve unrelated
characters. Slot 0 is one example. Rebuild the tile references
together with the tileset to avoid corrupting those aliases.
There are {len(fg)} foreground and {len(bg)} background layout positions
using at least one ID in this range. A permanent global replacement
would also touch the opening flight area.

## Engine handoff

* `MegaEDXCore/MegaEDX/MMXCore.cs` already maps stage 00 tile
  selector 1 to object route $0F in `LoadX3StagedTiles`. The optional
  isolated .NET probe runs `LoadGFXs` and `LoadTiles` for selectors
  0, 1 and 2. All three {LENGTH:,}-byte windows at buffer offset $6000
  matched the CPU decoder by SHA-256 in the reviewed build.
* In `XSharp.Enemies.X3/Intro/X3MacCaptureControl.cs` the
  `WaitForLoad` step already raises `LoadBackground` for one visit.
  `XSharp.Tests/X3MacCaptureTests.cs` records entry, objects and
  background at steps 1666, 1667 and 1670 in its own three-grant
  setup. `Mac.cs` consumes `LoadObjects` but does not consume
  `LoadBackground` in the reviewed source.
* Export bank 1 before connecting that signal. The stage 00
  dependency in `ROMExporter/LevelWriter.Animations.cs` currently
  adds 2. `ROMExporter/LevelWriter.cs` enumerates the cross product.
  Adding 1 alongside 0 and 2 would give {len(objects)*3*len(selectors)}
  states. `JsonLevelLoader.SelectGraphics` rejects a missing state
  before binding graphics. The packaged `BaseEngine.BackgroundTile`
  setter retains the two other selectors.
* Apply bank 1 on the resource signal and keep the characters
  resident through the Mac entrance, across object and palette
  selectors. Distinguish the owner's cleared request byte from
  the last VRAM content. Preserve the later
  [Maoh bank 2 transfer](b362-maoh-room.md).
* This detects a package discrepancy. The two CPU controls leave
  the intervening traversal unmeasured. Compare the mixed and X3
  profiles in the active engine, including retry and stage reset.
  This is an X3-specific handoff. No X1 or X2 selector is inferred.

## Reproduce

Use the pinned private X3 image and run in `tools/parity`.

```sh
python -B native_x3_mac_room.py --write
python -B -m unittest test_x3_mac_room
```

Omit `--write` to compare the report in place. Set
`XSHARP_MAC_ROOM_DOTNET` to the .NET 9 executable path to include
the managed loader test. It builds in a temporary directory using
the local SDK, compares digests and removes the temporary outputs.
"""


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--write", action="store_true")
    args = parser.parse_args()
    study = measure(asm.load_game("X3"))
    text = render(study)
    if args.write:
        DEST.write_text(text, encoding="utf-8")
    else:
        require(DEST.read_text(encoding="utf-8") == text, "Regenerate the B361 report")


if __name__ == "__main__":
    main()
