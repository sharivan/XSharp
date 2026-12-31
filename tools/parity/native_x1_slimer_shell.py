"""B318. Identify Thunder Slimer's shell in the held BG2 pages and the packaged layout.

No ROM, tile or image output. Report only counts, locations, state and selected colors.
"""
import argparse
from collections import Counter
from copy import copy, deepcopy
from functools import lru_cache
from hashlib import sha256
import json
import subprocess
from zipfile import ZipFile

import annotated_routines as asm
import native_x1_flooded_pools as layers
import native_x1_oam_order as oam
from native_x1_oam_order import require
from test_x1_slimer_anchor import A, P, STOP, _tick, _select, pages, pending, stage
from test_x1_fortress_victory import _launch, W

DEST = asm.ROOT / "docs/parity/cloud-reviews/b318-slimer-shell.md"
PACKAGE = "XSharp.LevelSandbox/Assets/Levels/X1/06.xlevel"
LEVEL_HASH = "e57ce8838ac2c204b2b95921158e53b92bf2f063c8362c414ca2e93cadd0b85e"
ENGINE = "79557df3ad0057453b814c19d0a5fc44f185ef4f"
BODY, SPARK = 0x1928, 0x1948
BUBBLES = tuple(range(0x1428, 0x1528, 64))
ROOT = "XSharp/Engine/"
ACTOR = "Entities/Enemies/Minibosses/ThunderSlimer/ThunderSlimer"
TIMES = (139, 164, 192, 193, 197, 198, 199, 200, 217, 218, 256, 257)


class Package:
    """Walk layout, scene, block, map and tile. Tile IDs are local to the package."""

    def __init__(self):
        target = asm.ROOT / PACKAGE
        require(sha256(target.read_bytes()).hexdigest() == LEVEL_HASH, "Unexpected level package")
        with ZipFile(target) as package:
            def read(key):
                return json.loads(package.read(key + ".json"))

            self.layouts = read("layouts/layouts")
            self.scenes = read("scenes/scenes")
            self.blocks = read("blocks/blocks")
            self.maps = [read("tilemaps/"+q+"Tilemap")["maps"] for q in ("Foreground", "Background")]
            self.tiles = [read("tilesets/"+q+"Tileset")["tiles"] for q in ("Foreground", "Background")]
            self.palettes = [read("palettes/BackgroundPalette"+q)["colors"] for q in ("", "Alternate")]
            groups = Counter(row["ClassName"] for row in read("entities/entities"))
            require(groups["env_background_follow"] == groups["miniboss_thunder_slimer"] == 1
                    and not any("blend" in name for name in groups), "Unexpected room owners")

    def pixel(self, bg, x, y):
        s = self.layouts[bg]["scenes"][y//256][x//256]
        b = self.scenes[s]["blocks"][(y//32) % 8][(x//32) % 8]
        cell = self.blocks[b]["maps"][(y//16) % 2][(x//16) % 2]
        tile = self.maps[bg][cell]["cells"][(y//8) % 2][(x//8) % 2]
        dx = 7-x%8 if tile["mirrored"] else x%8
        dy = 7-y%8 if tile["flipped"] else y%8
        ink = self.tiles[bg][tile["tile"]]["data"][dy][dx]
        return cell, tile["upLayer"], tile["palette"], ink


def _mask(image, level):
    # Re-run the two rises and check every staged name against its actual
    # source. The complete resident pair is 64 by 32 characters.
    p, markers = pages.plant(image)
    for t, screen in pages.transition(p, markers):
        pass
    require((t, len(screen.requests), len(screen.destinations), p.byte(0x1E89)) == (34, 136, 2048, 12),
            "Missing held layout")
    front, back = (layers.Layer(image, 6, bg) for bg in (False, True))
    data, resource = layers._characters(image, 6, layers.jobs.catalogue("X1", image),
                                        layers.tiles.catalogue("X1", image), layers._patterns(image))
    require(resource == "60" and len(data) == 19968, "Stage character resource")
    points = {}
    for y in range(1024, 1280):
        for x in range(512):
            address = 0x5800 + 1024*(x//256) + 32*((y//8) % 32) + (x//8) % 32
            word = screen.destinations[address][0]
            require(back.descriptor(x, y)[0] == word, "Held map mismatch")
            ink = layers._ink(data, word, x, y)
            cell, upper, palette, p_ink = level.pixel(1, x, y)
            require(ink == p_ink, "Package changed the pixel index")
            if ink:
                require(upper and palette == 7 and (word & 0x3C00) == 0x3C00
                        and cell == back.cell(x, y), "Shell priority, cell or palette")
                points[x-72, y-1112] = ink
    # Verify the powered room's ordinary terrain behind the entire
    # shell at the center. The front door patches lie outside this box.
    for dx, dy in points:
        x, y = dx+3200, dy+832
        word = front.descriptor(x, y)[0]
        cell, upper, palette, ink = level.pixel(0, x, y)
        require(not upper and not word & 0x2000 and ink and ink == layers._ink(data, word, x, y)
                and cell == front.cell(x, y) and palette == (word >> 10 & 7), "Lower terrain coverage")
    base = layers._ready(image, 6, 0, 0)
    for ink in set(points.values()):
        word = base.word(0x3E0+2*ink)
        # The serialized level color stores B, G and R in high-to-low order.
        color = "#FF" + "".join(f"{(word >> shift & 31)*8:02X}" for shift in (10, 5, 0))
        require(all(colors[112+ink] == color for colors in level.palettes), "Packaged BG2 color")
    return markers, points, bytes(base.byte(0x3E0+i) for i in range(32))


def setup(image, graphics, seed, outage=False):
    p = pending(image)
    graphics.seed(p)
    p.put(0x1F90, 64 if outage else 0)
    p.put(0xBA6, seed, 2)
    return p


def _view(cpu, packed, graphics, points):
    # The original object job owns body, sparks and projectile cells in
    # two adjacent rows. Check the first opaque object at each overlap.
    q = deepcopy(cpu)
    oam.stages._publish(q)
    read = oam.stages._port
    require([read(q, a) for a in (0x212C, 0x212D, 0x2130, 0x2131)] ==
            [[0x17], [0x10], [2], [q.byte(0xCA)]], "Display control publication")
    require([read(q, a) for a in (0x210F, 0x2110)] ==
            [[q.byte(s), q.byte(s+1)] for s in (0xB8, 0xBA)], "Background scroll")
    require(not any(q.byte(s) for s in (0xAA1, 0xAA8)), "Active displacement")
    mask = {(x + q.word(A+5) - q.word(0x1E4D), y + q.word(A+8) - q.word(0x1E50)): c
            for (x, y), c in points.items()}
    require(all(0 <= x < 256 and 0 <= y < 224 for x, y in mask), "Clipped shell")
    require(all((x + q.word(0xB8)) % 512 == x - q.word(A+5) + q.word(0x1E4D) + 72
                and (y + q.word(0xBA)) % 256 == y - q.word(A+8) + q.word(0x1E50) + 88
                for x, y in mask), "Unaligned anchor")
    sizes = [oam.stages._oam(q, i) for i in range(128)]
    loads = []
    for y in {y for _, y in mask}:
        line = [row["size"] for row in sizes if ((y-row["y"]) & 255) < row["size"]]
        loads.append((len(line), sum(line)//8))
    maxima = tuple(map(max, zip(*loads)))
    require(maxima[0] <= 32 and maxima[1] <= 34, "Line overflow")
    art = copy(graphics)
    shown = {}
    for part in packed.accepted:
        require(part.owner in (BODY, SPARK, *BUBBLES) and
                ((part.priority, part.palette) == ((2, 4) if part.owner == BODY else (3, 5))),
                "Unexpected object ownership")
        art.palette = part.palette
        for xy, ink in art.sample(part):
            shown.setdefault(xy, (part.owner, ink))
    counts = Counter()
    half, full = set(), set()
    sample = None
    for xy, value in mask.items():
        owner, ink = shown.get(xy, (0, 0))
        if owner != BODY:
            counts["above" if owner else "alone"] += 1
            continue
        counts["overlap"] += 1
        top, bottom = q.word(0x3E0+2*value), q.word(0x300+2*ink)
        mixed = oam.stages.half_add(top, bottom)
        bright = sum(min(31, (top >> k & 31)+(bottom >> k & 31)) << k for k in (0, 5, 10))
        half.add(mixed)
        full.add(bright)
        if sample is None and mixed != bright:
            sample = (*xy, top, bottom, mixed, bright)
    return dict(parts=len(packed.parts(BODY)), goo=sum(len(packed.parts(s)) for s in BUBBLES),
                spark=len(packed.parts(SPARK)), math=q.byte(0xCA), alone=counts["alone"],
                overlap=counts["overlap"], above=counts["above"], limits=maxima,
                sample=sample, colors=(len(half), len(full)))


def hit_start(old, dx=0, dy=0, *, hp=48):
    """Place a fresh pellet four pixels before the requested contact. Keep the real player."""
    p = deepcopy(old)
    _launch(p, A, p.word(A+5), p.word(A+8)+dy, 0xC4CB, hp=hp, dx=dx-4)
    for i in range(P, P+0xC0):
        p.put(i, old.byte(i))
    return p


def _hit_step(p, t):
    _select(p, 0)
    stage._clear_lists(p)
    p.put(0xB9C, t)
    p.run(0x809A96, hooks={0x81812E: lambda c: None}, stop=(0x809AA0, *STOP), limit=75000)
    require((p.pc, p.s) == (0x809AA0, 0x1FF), "Unexpected impact boundary")
    contact = 0x849E10 in p.trace
    _select(p, 0)
    oam.pack(p)
    return p.byte(A+39) & 127, p.byte(A+40), p.byte(A+48), p.byte(A+56), contact


def _shots(forks):
    response = {}
    for t in (163, 164, 165, 198, 199):
        p = hit_start(forks[t-1])
        response[t] = _hit_step(p, t)
    bounds = {}
    for x, y in ((32, 0), (33, 0), (-32, 0), (-33, 0), (0, 28), (0, 29), (0, -28), (0, -29)):
        p = hit_start(forks[164], x, y)
        bounds[x, y] = _hit_step(p, 165)
        require((p.word(W+5)-p.word(A+5), p.word(W+8)-p.word(A+8)) == (x, y), "Changed projectile")
    # Keep the initial hit. Each next-contact trial starts on a copy
    # before the regular sweep. Never let a second pellet affect the path.
    p = hit_start(forks[163])
    _hit_step(p, 164)
    p.put(W, 0, 2)
    retries = {}
    for t in range(165, 174):
        q = hit_start(p, hp=p.byte(A+39))
        retries[t] = _hit_step(q, t)
        _hit_step(p, t)
    return response, bounds, retries


def _approach(image, graphics, points, palette, outage):
    p = setup(image, graphics, 0x1236, outage)
    for i, value in enumerate(palette):
        p.put(0x3E0+i, value)
    forks, visits, full, sparks = {}, {}, [], []
    for t in range(1, 258):
        _tick(p, t)
        if t >= 26:
            require(p.word(A+49) == BODY and p.word(BODY+12) == A and p.byte(BODY+10) == 0x32,
                    "Body link")
            require(0x84B40E in p.trace and 0x80D57F in p.trace and
                    (p.word(0xC0), p.byte(0xC9)) == (0x1017, 2), "Lost tracking")
            if p.byte(0xCA) == 2:
                full.append(t)
            else:
                require(p.byte(0xCA) == 0x42, "Unexpected math")
        if 0x84B124 in p.trace:
            sparks.append(t)
        if t == 192:
            require(0x84B64D in p.trace and p.word(0xBA6) == 0xD778 and p.byte(A+55) == 4 and
                    all(p.byte(s+10) == 0x19 for s in BUBBLES), "Missing four-way burst")
        _select(p, 0)
        packed = oam.pack(p)
        if t in TIMES and (not outage or t in (198, 217)):
            visits[t] = _view(p, packed, graphics, points)
        if t in (162, 163, 164, 197, 198):
            forks[t] = deepcopy(p)
    return dict(visits=visits, full=full, sparks=sparks, hits=_shots(forks))


@lru_cache(maxsize=1)
def describe(image):
    markers, points, palette = _mask(image, Package())
    graphics = oam.ObjResource(image, 6, 2, 0x5C)
    require(graphics.palette == 4 and markers[41].address == 0x859613 and
            asm.read(image, 0x86C4CB, 4) == bytes((0, 0, 28, 24)) and
            asm.read(image, 0x86BE1D, 4) == bytes((0, 0, 4, 4)), "Unexpected resource or bounds")
    bounds = tuple(fn(i) for i in zip(*points) for fn in (min, max))
    powered, outage = (_approach(image, graphics, points, palette, flag) for flag in (False, True))
    return bounds, Counter(points.values()), powered, outage


def check_host():
    def source(name):
        return subprocess.check_output(["git", "show", f"{ENGINE}:{ROOT}{name}.cs"], cwd=asm.ROOT, text=True)

    binary = subprocess.check_output(["git", "show", f"{ENGINE}:{PACKAGE}"], cwd=asm.ROOT)
    require(sha256(binary).hexdigest() == LEVEL_HASH, "Unexpected pinned package")
    body = source(ACTOR)
    follow = source("Entities/Logical/BackgroundFollow")
    default = source("Entities/IBackgroundScrollSource")
    pipeline = source("BaseEngine")
    lower = source("SnesColorComposition")
    layers = source("PowerPlantLighting")
    require("follow.PublishHeldAnchor(this, (72, 1112))" in body and
            "UpperBackgroundOverTerrain => RepeatingSceneRow.HasValue" in follow and
            "UpperBackgroundOverActors" not in follow and "UpperBackgroundOverActors => false" in default and
            "pendingPivot = pivot;" in follow and "RepeatingSceneRow = row;" in follow and
            "ApplyCameraAnchor(pivot.Value - body.Origin.RoundToFloor())" in follow,
            "Changed background ownership")
    require("scroll?.UpperBackgroundOverActors == true" in pipeline and
            "background && !blendBackground && !priorityBackground" in pipeline and
            "highBackground && scroll?.UpperBackgroundOverTerrain == true" in lower and
            "Maps(background, terrain, highBackground, middle," in lower and
            layers.index("RenderBackgroundPlanes(lowerBackground, upperBackground && !backgroundOverTerrain")
            < layers.index("if (terrain) RenderScrolledForeground(layer)")
            < layers.index("if (backgroundOverTerrain) RenderBackgroundPlanes"),
            "Changed map order")


def _sites(image):
    for pc, m, x, note in (
        (0x84AE57, 8, 8, "Inhibit weapon responses during the seals."),
        (0x84AEB1, 8, 8, "TS selects only OBJ for the second screen."),
        (0x84AEB6, 8, 8, "Select the second screen for math."),
        (0x84AEBB, 8, 8, "Enable BG2 addition and the half bit."),
        (0x84B41F, 8, 16, "Assign small actor $32 to the first vacancy."),
        (0x84B427, 8, 16, "Save the 16-bit body link."),
        (0x84B40E, 16, 8, "Post the regular controller to the anchor consumer."),
        (0x80D56E, 16, 16, "Commit BG2 X after the camera."),
        (0x80D57C, 16, 16, "Commit BG2 Y after the camera."),
        (0x84B110, 8, 8, "Read the outage bit into V. BVS bypasses both flash and spark."),
        (0x84B118, 8, 8, "Toggle the half bit while leaving BG2 enabled."),
        (0x84B64D, 8, 8, "Attempt four ID $19 projectiles separately from the held plane."),
        (0x84AF26, 8, 8, "Run the regular weapon check after the action."),
        (0x84AF41, 8, 8, "Decrement even on the damage update."),
    ):
        op = asm.decode(image, pc, m, x)
        yield (f"| {asm.label(pc)} | {asm.offset(pc):06X} | {m}/{x} | "
               f"{op.mnemonic} {op.operand} | {note} |")


def render(image, result):
    bounds, inks, powered, outage = result
    root = f"https://github.com/sharivan/XSharp/blob/{ENGINE}"
    engine = root + "/" + ROOT
    rows = []
    for name, record in (("Powered", powered), ("Outage", outage)):
        for t, row in record["visits"].items():
            rows.append(f"| {name} | {t} | `{row['math']:02X}` | {row['parts']} / {row['goo']} / {row['spark']} | "
                        f"{row['alone']} | {row['overlap']} | {row['above']} | "
                        f"{row['limits'][0]} / {row['limits'][1]} |")
    x, y, top, below, half, full = powered["visits"][198]["sample"]
    return f"""# B318. The missing Thunder Slimer shell in X1

**The entire shell is present in the packaged level.** In the ordinary
map order at `79557df3a`, low foreground covers all {sum(inks.values()):,} opaque
shell samples at the centered position. The native high BG2 layer wins
at those same coordinates. It also mixes with the body underneath.
An opaque replacement drawn above the body would hide the body.

This is a CPU, source and indexed-pixel comparison for headerless X1
USA 1.0, SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. The
[tool](../../../tools/parity/native_x1_slimer_shell.py) reads the private
image and the tracked [06.xlevel]({root}/{PACKAGE}) in memory. The
[tests](../../../tools/parity/test_x1_slimer_shell.py) save no pictures.

## Separate the four sources

| Source | Native owner | Evidence |
| --- | --- | --- |
| Shell | High BG2, palette 7 | Placement 40 at `85:960B`, file `02960B`, loads the page pair through the [transition](../native-code/x1/x1-event-0d.md). |
| Body | OBJ2, palette 4 | Placement 41 at `85:9613`, file `029613`, admits controller `$0E68`. Its +`$31` points to [small ID 32](../native-code/x1/x1-pool-f3cf-32.md) at `$1928`. Child +`$0C` points back. |
| Four thrown bubbles | OBJ3, palette 5 | Four [ID 19](../native-code/x1/x1-pool-f793-19.md) records at `$1428..$14E8`, stride `$40`. They can cover the shell. |
| Powered spark | OBJ3, palette 5 | Small ID `$10` at `$1948` in the sampled spark poses. |

The two rises build 136 transfers. Each of 2,048 destination words
matches the stage descriptor. The common patterns plus [stage resource
60](../native-stage-jobs/x1.md) give 19,968 bytes of character data in
the private probe. The first 256-pixel page contains the entire bubble.
The second page is transparent. Relative to (72,1112), the nonzero
indices span X {bounds[0]}…{bounds[1]} and Y {bounds[2]}…{bounds[3]} inclusive.
All {len(inks)} used indices and both package palette variants agree
with the stage row. The check walks the package scene, block, map and
tile, including flips. It compares the indices at **all 131,072 page
coordinates** and separately checks the high flag and palette for every
opaque point. Local tile numbers need not be equal.

## Where the host loses it

At body (3200,832) and camera (3072,768), BG2 scroll is (−56,1048).
The [anchor study](../native-slimer-anchor/README.md) checked the
offset. The current comparison adds the page pixels and the plane order.

1. [ThunderSlimer]({engine}{ACTOR}.cs#L160-L163) publishes the pivot.
   The [follow controller]({engine}Entities/Logical/BackgroundFollow.cs#L129-L166)
   can apply that anchor without setting a repeating scene row.
2. The [upper terrain flag]({engine}Entities/Logical/BackgroundFollow.cs#L25-L30)
   requires a repeating row and the [actor override]({engine}Entities/IBackgroundScrollSource.cs#L8-L16)
   defaults to false. The package has one follow entity and no blend entity.
3. With these defaults and the ordinary visible layers, the
   [world pass]({engine}BaseEngine.cs#L3760-L3781) sends upper BG2 to
   [the lower pass]({engine}SnesColorComposition.cs#L173-L194).
   [The map renderer]({engine}PowerPlantLighting.cs#L38-L47) draws it
   before the low foreground. At each shell position the foreground
   has an opaque low tile in the package and the ROM. This predicts zero
   surviving shell pixels before the actors even draw.
4. Check that the held Slimer page uses the high BG2 priority and
   blends specifically against eligible OBJ. Preserve higher projectiles,
   BG1 high and the separate camera handoff. Also check the shell outside
   the body. At t164 there are 2,254 shell pixels with no sampled OBJ.

This prediction assumes the cited host path, visible layers and the
recorded camera. It does not measure the live renderer or exclude
another fault before the map pass.

## Two simultaneous screens

The regular publisher writes `TM=$17 TS=$10 CGWSEL=$02`.
For BG mode 1 with high BG3, isolate the main-screen order
OBJ3, BG1 high, BG2 high, OBJ2, BG1 low. The second screen supplies
OBJ. The [controller](../native-code/x1/x1-actor-03.md) initially writes
`CGADSUB=$42` for half-add. Powered recovery toggles between `$02`
and `$42`. The outage branch never toggles in this window. These are
layer operations. No whole-screen fade is required for this effect.

| Route | t | $2131 | Body / bubbles / spark OAM | Shell only | Shell over body | Higher OBJ | Max OBJ / 8px columns |
| --- | ---: | --- | --- | ---: | ---: | ---: | --- |
{chr(10).join(rows)}

The three pixel columns partition the shell. The first opaque OBJ in
OAM order supplies the comparison after transparency and flips.
For example at t198, position ({x},{y}), high BG2 is `${top:04X}`
and the underlying body is `${below:04X}`. Half-add gives
`${half:04X}` in the outage control. Powered full-add gives
`${full:04X}`. The calculation uses five-bit channels before brightness.
On t217 the spark and all four outgoing projectiles coexist with the
shell. No sampled shell line reaches the 32-object or 34-column limit.

## Weapon response

The shell has no separate hit record in these probes. A centered fresh
pellet on t163 leaves 48 HP, row 10 and +`$30=2`. On t164 the seal
clears before collision, HP drops to 47 and the eight-count response
already reads seven. The same one-point result occurs for individual
t198 and t199 controls with both math settings and on the outage route.

The centered receiver at `86:C4CB`, file `0344CB`, has radii 28 and
24. The ordinary pellet at `86:BE1D`, file `033E1D`, adds four per axis.
At the actual collision visit, offsets ±32 horizontally and ±28 vertically
hit. Moving one further pixel misses in all four directions. The visible
rim extends beyond this box. After a t164 hit, separate centered retries
on t165–171 still reach the weapon resolver without reducing HP. The
counter reaches zero **after** the t171 test. The next pellet on t172
takes HP to 46. Check the [host weapon row]({engine}{ACTOR}.cs#L166-L185)
against that ordering, especially on the last protected visit.

## Reproduction and scope

Use `python -B tools/parity/native_x1_slimer_shell.py --write --check-host`
with the private image and pinned revision. Omit `--write` to compare.
Omit `--check-host` to run without the pinned Git object. Run
`python -B tools/parity/test_x1_slimer_shell.py` for regressions.

Reuse the [controlled approach](../../../tools/parity/test_x1_slimer_anchor.py)
with player (2976,945), Right, CP1 corridor limits and marker 41 as t1.
Seed `$0BA6=$1236` once. Group 2 supplies OBJ resource `$5C`.
With no damage, the third 64-step check yields `$D778` on t192 and
offers the four projectiles before they submit on t193. Vary only
`$1F90` bit 6 for the outage comparison. It is a controller input,
without replaying a different level layout. Each pellet control
launches independently, restores the player record, omits the player
update and allows the normal four-pixel weapon motion.

Use the CPU scroll convention and OAM row coordinates for the pixel
projection. No unsampled OBJ, window mask, BG3 occlusion, interrupt,
device latency, scanline phase or complete display is inferred. Both
distortion controls are clear at the sampled visits. The simulated
admission omits the shaft between events. X2 and X3 are outside scope.

| Bus | File | M/X bits | Instruction | Interpretation |
| --- | --- | --- | --- | --- |
{chr(10).join(_sites(image))}
"""


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--write", action="store_true")
    parser.add_argument("--check-host", action="store_true")
    options = parser.parse_args()
    image = asm.load_game("X1")
    if options.check_host:
        check_host()
    report = render(image, describe(image))
    if options.write:
        DEST.write_text(report, encoding="utf-8", newline="\n")
    require(DEST.read_text(encoding="utf-8") == report, "Regenerate B318 with --write")


if __name__ == "__main__":
    main()
