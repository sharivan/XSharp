"""B195. Test the Kaiser hull's camera, link priority, source row and tint separately."""
import argparse
from collections import Counter
from dataclasses import dataclass
from pathlib import Path

import annotated_routines as asm
from linux_movie_audit import require
import linux_x3_kaiser_display as display
import linux_x3_kaiser_exit as exit_clock
from linux_x3_sigma_colors import snapshots
import managed_x3_sigma_exit as tint
from managed_field_symbols import documents, source_bytes
from native_obj_order import mode1_winner, row_budget, unpack
from native_x3_object_order import match

REVISION = "78be450ea58391343df487a277d8339b13e9d38e"
SOURCES = (*tint.SOURCES, tint.BOSS, tint.HOST,
           "XSharp.Bosses.X3/Controllers/DopplerSigmaBattle.cs",
           "XSharp.Bosses.X3/DopplerSigmaFight.cs",
           "XSharp.Bosses.X3/DopplerSigmaPart.cs")
DEST = display.DEST.with_name("b195-kaiser-projection.md")
START, END = 6743, 7331
INPUTS = (0x0CE4E8, tint.ROWS["X3"][0], 0x0CE40E)
EXTRA = r"""
object fight = owner.GetProperty("Battle", instance)!.GetValue(boss)!;
fight.GetType().GetProperty("BackgroundX", instance)!.SetValue(fight, 161);
fight.GetType().GetProperty("BackgroundY", instance)!.SetValue(fight, 0);
var part = module.GetType("XSharp.Bosses.X3.DopplerSigmaPart", true)!;
var claw = (Sprite)Activator.CreateInstance(part)!;
part.GetProperty("Kind", instance)!.SetValue(claw, (byte)2);
var builder = inputRow();
scene.SetColors(96, builder);
sheet.SetColors(0, builder);
"""
CHECK = r"""
        var basis = (Vector)owner.GetProperty("BackgroundCameraPosition", instance)!.GetValue(boss)!;
        if (basis.X.Floor() != 161 || basis.Y.Floor() != 0 || claw.OriginalObjectPriority != 3)
            throw new InvalidOperationException("Changed presentation fields");
        string alternate = values(bg, 96);
"""


def program():
    """The ordinary tile and actor rows retain the original input. Test a second input on both paths."""
    source = tint.program()
    for key, value in (("sheet.SetColors(0, normal);", EXTRA),
                       ("string tiles = values(bg, 80);", CHECK+"        string tiles = values(bg, 80);"),
                       ("{values(selected)}", "{values(selected)} {alternate}")):
        require(source.count(key) == 1, "Changed encounter setup")
        source = source.replace(key, value)
    return source


@dataclass(frozen=True)
class Rows:
    tile: tuple
    actor: tuple
    built_tile: tuple
    built_actor: tuple


def control(image, directory):
    """Verify 21 PDB documents against the compiled control and compare relevant source to the target."""
    tint.sources()
    for path in SOURCES:
        baseline = tint.TARGET if path in (tint.BOSS, tint.HOST) else tint.REVISION
        require(source_bytes(path, revision=REVISION) == source_bytes(path, revision=baseline),
                f"Changed target in {path}")
    require(b"data.Write(rom, offset(0x0CE40E), 32);" in
            source_bytes("build/StageEffectResources.targets", revision=REVISION), "Changed builder row")
    directory = directory.resolve(strict=True)
    commands = list(documents(directory, SOURCES, revision=tint.REVISION))
    for address in INPUTS:
        commands.append(" ".join(str(int.from_bytes(asm.read(image,address+2*i,2),"little")) for i in range(16)))
    lines = tint.run_control(directory, program(), commands, moq=True)
    parts = [line.split() for line in lines]
    require(all(len(row) == 83 for row in parts), "Incomplete color observations")
    standard = tint.parse([" ".join(row[:68]) for row in parts])
    rows = {}
    for data, (t, host) in zip(parts, standard.items(), strict=True):
        second = tuple(map(int,data[68:]))
        require(all(0 <= c <= 32767 for c in second), "Malformed builder result")
        require(host.visible == int(t <= 642), f"Unexpected visibility at {t}")
        if host.visible:
            rows[t] = Rows(host.tile,host.armor,second,host.hull)
    for name,address in (("tile",INPUTS[0]),("actor",INPUTS[0]),("built_tile",INPUTS[2]),("built_actor",INPUTS[2])):
        baseline = tuple(display.palette(asm.read(image,address,32),i) for i in range(1,16))
        require(getattr(rows[153],name) == baseline, f"Changed input of {name}")
    return rows

@dataclass(frozen=True)
class Frame:
    n: int
    t: int
    dma: int
    counts: Counter
    first: dict


def page(vram, h, v):
    """Return the same occupied source page at one observed vertical convention."""
    source = display.high_page(vram)
    require(len(source) == 5822, "Different Kaiser map")
    return {((x-h)&255, (y-v-1)&255):i for (x,y),i in source.items() if (y-v-1)&255 < 224}


def field(vram, scrolls, point):
    """Hold BG1 and the real screen coordinates constant."""
    fx, fy, _, _ = scrolls
    x, y = point
    _, descriptor = display.descriptor(vram,1,fx+x,fy+y+1)
    idx = display.lookup(vram,descriptor,fx+x,fy+y+1)
    return (idx, bool(descriptor & 8192) if idx else None)


def rank_cache():
    """Mode 1 is fixed for this interval. The first opaque OBJ was selected before this lookup."""
    from native_obj_order import Entry

    cache = {}
    for priority in (None,0,1,2,3):
        entry = None if priority is None else Entry(0,0,0,0,priority << 4,8)
        for bg1 in (None,False,True):
            for bg2 in (False,True):
                layers = {} if bg1 is None else {1:bg1}
                if bg2:
                    layers[2] = True
                winner = mode1_winner(9,entry,layers)
                cache[priority,bg1,bg2] = 2 if winner == "BG2H" else 1 if winner.startswith("OBJ") else 0
    return cache


def setup(scene,n,t,cmd,dma,vram,cached):
    """Each retained display uses the last admitted DMA and all subsequent control writes."""
    _, oam, colors = scene.state(n)
    require(match(scene.image,cmd,oam), f"Different objects on display {n}")
    ports = dict(scene.ports[dma])
    require(ports[0x2102] == ports[0x2103] == 0, "Rotated OAM")
    for held in range(dma+1,n+1):
        require(not any(x in scene.writes[held] for x in range(0x210D,0x2111)), "Scroll during a hold")
        ports.update(scene.ports[held])
    require(tuple(ports[k] for k in (0x2100,0x2105,0x212C,0x212D,0x2130,0x2131)) == (15,9,19,0,0,0),
            "Changed main screen")
    scrolls = scene.scrolls(dma)
    fx, fy, h, v = scrolls
    a, b = (scene.field(cmd.start,k,2) for k in (0x1EA2,0x1EA4))
    require((fx,fy,a,b) == (1792,2560,0xFFA1,0xF400) and
            (h,v) == ((a+fx//2)&65535,(b+fy)&65535), f"Changed camera on {n}")
    roles = tuple((o,k,attr & 63) for o,k,attr,_ in display.owner(cmd))
    require(roles == tuple(zip(display.KAISER,(0x045F,0x0444,0x0044,0x0244),(57,57,57,41))),
            f"Changed priority at {t}")
    owners = {p.entry.slot:p.owner for p in cmd.project(scene.image)}
    if vram not in cached:
        fixed = page(vram,h,v)
        shifted = page(vram,a&255,b&255)
        require(len(fixed) == len(shifted) == 5822 and not fixed.keys() & shifted.keys(), "Map overlap")
        locations = {p:field(vram,scrolls,p) for p in fixed.keys() | shifted.keys()}
        cached[vram] = fixed, shifted, locations
    return owners, unpack(oam), tuple(display.palette(colors,i) for i in range(256)), cached[vram]


def frame(scene, n, t, cmd, dma, vram, cached, table, rows):
    """Vary one input at a time while keeping the early physical OAM order."""
    from PIL import Image

    owners, entries, colors, (fixed, shifted, field_points) = setup(scene,n,t,cmd,dma,vram,cached)
    require(colors[81:96] == rows.tile and colors[193:208] == rows.actor, "Changed physical row")
    objects = display.oam_points(entries,vram)
    extras = {p:field(vram,scene.scrolls(dma),p) for p,(e,_) in objects.items()
              if owners.get(e.slot) == display.PARTS[-1] and p not in field_points}
    positions = field_points | extras
    unsafe = {y for y in {v for _,v in positions} if any(
        k > limit for k,limit in zip(row_budget(entries,y),(32,34),strict=True))}
    with Image.open(scene.folder/f"native-{n}.png") as png:
        output = png.convert("RGB")
    pixels = output.load()
    counts, first = Counter(), {}
    for point in sorted(positions,key=lambda p:(p[1],p[0])):
        x, y = point
        if y in unsafe:
            counts["skipped"] += 1
            continue
        near, high = positions[point]
        obj, obj_color = objects.get(point,(None,None))
        priority = obj.priority if obj is not None else None
        link = obj is not None and owners.get(obj.slot) == display.PARTS[-1]
        here, other = fixed.get(point), shifted.get(point)
        source = table[priority,high,here is not None]
        moved = table[priority,high,other is not None]
        original = (near or 0,obj_color,here)[source]
        alternative = (near or 0,obj_color,other)[moved]
        shown = colors[original]
        if display.rgb5(pixels[point]) != shown:
            raise ValueError(f"Changed display {n} at {x},{y}")
        counts["checked"] += 1
        if link:
            require(priority == 2, "Different link priority")
            counts["link"] += 1
            if source != 1:
                counts["covered"] += 1
                counts["by_hull" if source == 2 else "by_bg1"] += 1
        if source == 2:
            counts["hull"] += 1
            i = here-81
            for name,word in (("selector",rows.actor[i]), ("input",rows.built_tile[i]),
                              ("both",rows.built_actor[i])):
                if shown != word:
                    counts[name] += 1
                    first.setdefault(name,(x,y,here,None))
        if link and shown != colors[obj_color]:
            counts["rank"] += 1
            first.setdefault("rank",(x,y,original,obj.slot))
        if shown != colors[alternative]:
            counts["camera"] += 1
            first.setdefault("camera",(x,y,original,alternative))
        # In the raised-priority control, the last link wins over every enabled background.
        joint = colors[obj_color] if link else rows.built_actor[other-81] if moved == 2 else colors[alternative]
        if shown != joint:
            counts["joint"] += 1
    return Frame(n,t,dma,counts,first)


def measure(scene, rows):
    clock = exit_clock.Clock(scene,95)
    starts = {c.start:i-clock.origin for i,c in enumerate(scene.commands)}
    domains, blobs = snapshots(scene)
    frames, cached, table = [], {}, rank_cache()
    for n in range(START,END+1):
        cmd,dma = scene.active(n)
        t = starts[cmd.start]
        key = domains[n][2]
        require(key in blobs, f"No matching VRAM on {n}")
        frames.append(frame(scene,n,t,cmd,dma,blobs[key],cached,table,rows[t]))
    require(tuple(dict.fromkeys(f.t for f in frames)) == tuple(range(153,643)), "Changed visible visits")
    require(len(cached) == 3, "Changed VRAM history")
    return frames

NAMES = (("camera","Horizontal offset alone"), ("rank","Last link at OBJ3"),
         ("input","Builder input under tile tint"), ("selector","Actor tint on original input"),
         ("both","Builder input and actor tint"), ("joint","Camera, priority and both color controls"))


def selected(frames, *, holds):
    require(type(holds) is bool and frames, "Supply a nonempty interval and a Boolean")
    group = []
    for current in frames:
        require(current.dma <= current.n, "Future transfer")
        if group:
            previous = group[-1]
            require(current.n == previous.n+1 and previous.t <= current.t <= previous.t+1,
                    "Nonconsecutive list or display")
        group.append(current)
    return group if holds else [x for i,x in enumerate(group) if i == 0 or x.t != group[i-1].t]


def total(frames):
    result = Counter()
    for f in frames:
        result.update(f.counts)
    return result


def window(frames, name):
    return tint.label(dict.fromkeys(f.t for f in frames if f.counts[name]))


def summary(frames):
    primary = selected(frames,holds=False)
    full = selected(frames,holds=True)
    counts, repeated = total(primary), total(full)
    rows = []
    for k, label in NAMES:
        visits = sum(q.counts[k] > 0 for q in primary)
        screens = sum(q.counts[k] > 0 for q in full)
        rows.append(f"| {label} | {visits} | {counts[k]:,} | {screens} | {repeated[k]:,} |")
    return "\n".join(rows)


def compute(base,directory):
    scene,_,_ = exit_clock.read(base,"lift")
    return scene.image,measure(scene,control(scene.image,directory))

SITES = (
    (0x00E28E, 16, 8, "Mode $0E. Foreground X equals $0700."),
    (0x00E291, 16, 8, "Half X is $0380."),
    (0x00E292, 16, 8, "Clear the carry before adding the word."),
    (0x00E293, 16, 8, "D=$1E98. Add $FFA1, giving $0321 with C set."),
    (0x00E295, 16, 8, "Store the horizontal target."),
    (0x00E1AB, 16, 8, "Read full camera Y, $0A00."),
    (0x00E1AE, 16, 8, "Ignore carry from the X calculation."),
    (0x00E1AF, 16, 8, "Add $F400. Result $FE00, N set."),
    (0x00E1B1, 16, 8, "Store the vertical target."),
    (0x038F90, 8, 16, "Transfer the low six bits, $29 for the last link."),
    (0x0880D4, 8, 16, "At $7E:20D4. Send $21 and then $03 via $20D9."),
    (0x0880DE, 8, 16, "At $7E:20DE. Send $00 and then $FE via $20E3."),
)


def samples(frames):
    rows = []
    first = {r.t:r for r in selected(frames,holds=False)}
    keys = ("hull","covered","rank","camera","input","selector","both","joint")
    for t in (153,223,224,247,248,308,316,318,400,521,522,642):
        current = first[t]
        cells = [str(t),str(current.n),*(f"{current.counts[k]:,}" for k in keys)]
        rows.append("| "+" | ".join(cells)+" |")
    return "\n".join(rows)


def render(image, frames):
    full = total(frames)
    first = selected(frames,holds=False)
    distinct = total(first)
    cyan = [r for r in frames if 308<=r.t<=339 and r.t not in (316,317,326,327,336,337)]
    white = [r for r in frames if r.t in (316,317,326,327,336,337)]
    return f"""# B195 · What each Kaiser display control changes

ENG-20261229-16, X3 USA. **Display 6873** is the first
presentation where applying the armor tint to the original
tile colors would visibly change the hull. All 3,537 visible
BG2 points on that display are affected. **Display 6743**
already distinguishes the resource input, horizontal position
and priority of the last link. The four checks can therefore
fail separately.

This uses the [early wall control](b195-kaiser-exit.md), which
shortens each fight by changing the boss HP to one after its
first accepted hit. `t` counts command producers after lethal
Kaiser contact. The interval starts with the first displayed
defeat palette and ends at the last enabled BG2 display.
It includes every t153–642 and every physical display
6743–7331. The next display retains the four records but
disables BG2. No Windows image is assumed here.

## At the same screen coordinates

Each comparison changes only the fields listed. The reference
is the recorded BSNESv115+ screen. Test each color at RGB5
precision, keeping the vertical sampling convention, physical
OAM order, remaining backgrounds, screen mask and CGRAM of
that display. Keep index zero transparent.

| Change | Affected visits | Different points on first presentations | Affected displays | Different points with holds |
| --- | ---: | ---: | ---: | ---: |
{summary(frames)}

The first-presentation column uses {len(first)} admitted lists
and {distinct["checked"]:,} samples. Including holds gives {len(frames)}
displays and {full["checked"]:,} samples. Counts for different
controls can overlap. The joint row recomputes the winners
and colors. Adding the other rows gives a different answer.

* **Camera.** The live BG2 offset words are `$FFA1,$F400`.
  Foreground (1792,2560) gives scroll (801,−512), or (33,0)
  on the single page. The compiled combat camera, given the
  observed low bytes, returns (161,0). Replacing the effective
  scroll with those values moves the hull 128 pixels. The
  two projections each contain 5,822 opaque points and are
  disjoint. Both include the one-line vertical lookup offset.
* **Priority.** `$0D58,$0D98,$0DD8,$0E18` submit attributes
  `$39,$39,$39,$29` after masking the top bits. Keep the first
  opaque OBJ in slot order, then try priority three instead of
  two only for the last link, type `$44/02`. That link is the
  first opaque OBJ at {full["link"]:,} points. High BG2 covers
  {full["by_hull"]:,} of them, high BG1 covers {full["by_bg1"]:,}.
  Of the covered points, {full["covered"]-full["rank"]:,} have
  equal colors. On 6743, at (55,96), high BG2 index 90 wins
  over slot 76. Raising the link changes that color.
* **Input.** Read the builder source `$0C:E40E` (file
  `$06640E`) or the observed target `$0C:E4E8` (file
  `$0664E8`). With the compiled background tint applied to
  both, only visits {window(first,"input")} have visible
  mismatches. On 6743, (129,65) has BG2 index 95. The
  horizontal control selects index 37 there instead.
* **Selector.** Apply the compiled armor tint to the observed
  input. The physical palette matches the managed tile and
  armor controls independently on all 15 opaque entries of
  both rows. Replacing one with the other affects visible
  points on visits {window(first,"selector")}. At (129,65)
  on 6873 both the original source and the alternate tint
  address local index 15. The resulting colors differ.
* **Input and selector.** Applying the compiled hull tint to
  the builder input changes {full["both"]:,} visible points.
  The source row alone has ceased to matter by visit 400.
  The tint path still matters until 521.

## First presentation of selected lists

Covered counts link points hidden by BG2. Each other control
column counts changed colors. Hull counts the visible BG2
points in the reference image.

| t | Display | Hull | Covered | Link raised | Camera | Input | Selector | Both colors | Joint |
| ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
{samples(frames)}

The cyan interval of [the burst comparison](b52-sigma-colors.md)
has 26 producer ages outside its three white pairs. Across
{len(cyan)} corresponding displays, the selector changes
{total(cyan)["selector"]:,} visible points. On the {len(white)}
white displays in this group, both selectors agree. Position
can still matter. For example, on 6972, (102,72) has index
90 and moving just the hull uncovers index 174. From 7211
through the final enabled display, even the joint control
gives the same RGB5 colors. At 7211 there are still 161
points where BG2 covers the last link.

### Selected instructions

Widths are in bits. File offsets refer to the headerless
LoROM image. The scroll routine uses DBR=`$06` and D=`$1E98`.
The last two stores execute from the WRAM copy.

```asm
{exit_clock.listing(image,SITES)}
```

## Scope and regeneration

For each display the test uses the union of the two opaque
BG2 projections plus every other point where the last link
is the first opaque object. It checks the original output at
every point. Lines exceeding a conservative 32 OBJ or 34
eight-pixel slivers are excluded. This excluded {full["skipped"]}
samples. Each of the three relevant VRAM histories must match
a complete snapshot by SHA-256.

The [compiled setup](b195-kaiser-tint.md) uses .NET 9 Release
at `ce0f310a6`. It checks 21 portable PDB documents. Against
`78be450ea` the two exceptions are the base boss and the
unused portions of the test fixture described there. The
control uses two tile rows in the lighting fixture and calls
the actual sprite methods with the builder row on the hull
and the observed row on the owner. The last link and camera
use their real getters on supplied fields. No chamber motion,
collision or rendering is simulated by this host. This is a set
of changes to the original projection. It does not establish
the position or color of a packaged XSharp pixel. The two
other games do not have this Kaiser scene.

From `tools/parity`, set `XSHARP_TEST_ROM_X3` to the pinned
USA image. Set `XSHARP_TEST_KAISER_CONTROLS` to the private
directory containing the `lift` pair and
`XSHARP_TEST_X3_KAISER_BUILD` to the trusted test output.

```sh
python -B managed_x3_kaiser_projection.py --base "$XSHARP_TEST_KAISER_CONTROLS" --directory "$XSHARP_TEST_X3_KAISER_BUILD"
python -B -m unittest test_x3_kaiser_projection
```

Add `--write` to regenerate the report. Keep the captures,
game data and local build out of Git.
"""


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--base",type=Path,required=True)
    parser.add_argument("--directory",type=Path,required=True)
    parser.add_argument("--write",action="store_true")
    args = parser.parse_args()
    report = render(*compute(args.base,args.directory))
    if args.write:
        DEST.write_text(report,encoding="utf-8")
    elif DEST.read_text(encoding="utf-8") != report:
        raise SystemExit("Kaiser projection report is stale")
    print("Verified 589 displays against four independent Kaiser controls")


if __name__ == "__main__":
    main()
