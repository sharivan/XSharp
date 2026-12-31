"""B52. Check X3 Sigma's physical burst colors throughout both defeat sequences."""
from collections import Counter
from hashlib import sha256

from linux_x3_doppler_ascent import domain_history

import annotated_routines as asm
from linux_movie_audit import require
from linux_probe_series import descriptor, lookup
from linux_x2_water import rgb5
from linux_x3_kaiser_display import palette
from native_defeat_ink import ROWS, changed_indices, common_page
from native_obj_order import ink, mode1_winner, row_budget, unpack
from native_x3_object_order import match
from test_x3_b52_sigma import BURST, SMOKE, WHITE, WINDOW


def effects(command):
    for j, (actor, kind) in enumerate(zip(command.actors, command.kinds, strict=True)):
        if 0x1818 <= actor.owner < 0x1D18 and kind in (BURST, SMOKE):
            yield j, actor, kind


def common_tiles(entry):
    """Check every participating 8×8 tile, including horizontal wrap within a row."""
    require(entry.attr & 1 == 0 and entry.tile >= 128 and (entry.side == 8 or entry.tile < 240),
            "Expected a common-page sprite")
    for dy in range(entry.side//8):
        for dx in range(entry.side//8):
            tile = (entry.tile & 240)+16*dy+((entry.tile+dx) & 15)
            yield 0xC000+tile*32


def displays(clock, worker, *, early=False):
    """Include every visible list containing at least one live burst, including display holds."""
    scene = clock.scene
    starts = {c.start: i for i, c in enumerate(scene.commands)}
    output = []
    for n in range(clock.hit, clock.end):
        c, dma = scene.active(n)
        age = starts[c.start] - clock.origin - worker
        if (age < 1) == early and any(kind == BURST for _, _, kind in effects(c)):
            output.append((age, n, c, dma))
    return output


def snapshots(scene):
    """A byte-identical whole VRAM hash can reuse a snapshot from another display."""
    domains = domain_history(scene.folder/"domains.csv", scene.last)
    candidates = {}
    for path in sorted(scene.folder.glob("vram-*.bin")):
        n = int(path.stem[5:])
        blob = path.read_bytes()
        key = sha256(blob).hexdigest().upper()
        require(len(blob) == 65536 and key == domains[n][2], "Changed snapshot")
        candidates.setdefault(key, blob)
    return domains, candidates


def background(vram, h, v, layer, x, y, single):
    u = (h+x) & (255 if single else 511)
    line = (v+y+1) & 255
    _, attr = descriptor(vram, layer, u, line)
    return lookup(vram, attr, u, line), bool(attr & 8192)


def compare_frame(scene, form, row, sources):
    """Analyze the frontmost opaque burst point before applying other slots and BG priority."""
    from PIL import Image

    age, n, cmd, dma = row
    _, oam, colors = scene.state(n)
    normal, active, changed, common, domains, snapshots = sources
    require(domains[n][2] in snapshots, f"Missing byte-identical VRAM on {n}")
    vram = snapshots[domains[n][2]]
    require(match(scene.image, cmd, oam) and scene.ports[dma][0x2102] == scene.ports[dma][0x2103] == 0,
            f"Changed OAM source at {n}")
    p = dict(scene.ports[dma])
    for t in range(dma+1, n+1):
        require(not any(k in scene.writes[t] for k in range(0x210D, 0x2111)), "Scroll moved on a hold")
        p.update(scene.ports[t])
    require(p[0x212C] in (17, 19) and tuple(p[k] for k in (0x2100, 0x2105, 0x212D, 0x2130, 0x2131))
            == (15, 9, 0, 0, 0),
            f"Different main screen on {n}")
    prior = age <= 0
    require(colors[0x142:0x160] == (normal if prior else active)[2:], f"Changed OBJ 2 at {n}")
    fx, fy, h, v = scene.scrolls(dma)
    flags = scene.field(cmd.start, 0x1F5D)
    player = scene.field(cmd.start, 0x09E9)
    bursts = {}
    counts = Counter()
    counts["BG2off"] = int(p[0x212C] == 17)
    for j, a, k in effects(cmd):
        if k == BURST:
            bursts[j] = a
            require((a.queue, a.group) == (0, 8), "Different burst queue or assembly")
            if prior:
                require((form,a.owner,player & 48,a.attr & 63) == (95,0x18B8,32,36), "Different early effect")
            else:
                require((flags & 1, player & 48, a.attr & 63) ==
                        ((0,32,36) if form == 94 else (1,32,52)), "Different priority selector")
            counts["bursts"] += 1
        else:
            require((a.queue, a.group, a.attr & 63) == (10, 23, 36), "Different smoke")
            counts["smoke"] += 1
    indexed = unpack(oam)
    slots = []
    for part in cmd.project(scene.image):
        if part.record not in bursts:
            continue
        entry = part.entry
        require(entry == indexed[entry.slot] and entry.attr & 63 == bursts[part.record].attr & 63,
                "Changed effect attributes")
        for pos in common_tiles(entry):
            require(vram[pos:pos+32] == common[pos:pos+32], "Different burst character")
        slots.append(entry)
    with Image.open(scene.folder/f"native-{n}.png") as image:
        frame = image.convert("RGB")
    color_counts = Counter(palette(colors, i) for i in range(256))
    lines, tested, witnesses = {}, set(), {}
    for entry in slots:
        for dy in range(entry.side):
            y = (entry.y+dy) & 255
            if y >= 224:
                continue
            if y not in lines:
                lines[y] = row_budget(indexed, y)
            for x in range(max(0, entry.x), min(256, entry.x+entry.side)):
                if (x, y) in tested or not (index := ink(entry, vram, x, y)):
                    continue
                tested.add((x, y))
                key = index & 15
                if key not in changed:
                    continue
                counts["changed"] += 1
                if lines[y][0] > 32 or lines[y][1] > 34:
                    counts["line"] += 1
                    continue
                front, first = entry, index
                for before in indexed[:entry.slot]:
                    if color := ink(before, vram, x, y):
                        front, first = before, color
                        break
                kinds = {}
                selected = {f"OBJ{front.priority}": first}
                for layer, (sx, sy) in enumerate(((fx, fy), (h, v)), 1):
                    if layer == 2 and p[0x212C] & 2 == 0:
                        continue
                    color, high = background(vram, sx, sy, layer, x, y, layer == 2 and form == 95)
                    if color:
                        kinds[layer] = high
                        selected[f"BG{layer}{'H' if high else 'L'}"] = color
                winner = mode1_winner(p[0x2105], front, kinds)
                actual = rgb5(frame.getpixel((x, y)))
                require(palette(colors, selected[winner]) == actual,
                        f"Unexpected {winner} color at {n}, ({x},{y}) slot {entry.slot}")
                if front != entry:
                    counts["older"] += 1
                    continue
                if winner.startswith("BG"):
                    counts[winner] += 1
                    continue
                original = palette(normal, key)
                blue = palette(active,key)
                require((original & 31) > (original >> 10) and (blue & 31) < (blue >> 10)
                        and actual == (original if prior else blue), "Lost red/blue channel distinction")
                hue = "red" if prior else "blue"
                counts[hue] += 1
                counts[f"i{key}"] += 1
                if color_counts[actual] == 1:
                    counts["unique"] += 1
                    witnesses.setdefault(hue, (n, cmd.start, entry.slot, x, y, index))
    require(counts["changed"] == sum(counts[k] for k in ("line", "older", "BG1H", "BG2H", "blue", "red")),
            "Changed point partition")
    return counts, witnesses, (palette(colors, 1), palette(colors, 81), palette(colors, 193))


def measure(clock, worker):
    scene = clock.scene
    normal, active = (asm.read(scene.image, source, 32) for source in ROWS["X3"])
    domains, versions = snapshots(scene)
    sources = normal, active, changed_indices(scene.image, "X3"), common_page(scene.image, "X3"), domains, versions
    rows = []
    for row in displays(clock, worker):
        counts, examples, color = compare_frame(scene, clock.form, row, sources)
        age, n, cmd, dma = row
        rows.append((age, n, cmd.start, dma, color, counts, examples))
    return rows


def timing(clock):
    """Read actor and effect calls before packing. The task starts after the posting command."""
    from test_x3_b52_sigma import BURSTS

    load = clock.one(0x3FE2D3)
    post = clock.one(0x3FE21B)
    task = clock.one(0x0096F6)
    worker = 95 if clock.form == 94 else 154
    require((clock.update(load), clock.update(post), clock.update(task)) == (worker-1, worker, worker+1),
            "Different palette publication order")
    require(load[3] == post[3] == 0x0D58 and load[7] & 48 == post[7] & 48 == 48
            and post[4] == 0x96F6 and post[5] == task[5] == 32 and task[7] & 48 == 48,
            "Different owner, callback or scheduler slot")
    ages = (*BURSTS, *range(187, 248, 12), *range(257, 488, 10))
    first = [r for r in clock.rows(0x01F322) if int(r[2])>post[2]][:len(ages)]
    require(tuple(clock.update(r)-worker for r in first) == ages and all(
            0x1818 <= r[3] < 0x1D18 and (r[3]-0x1818) % 32 == 0 and r[7] & 48 == 48 for r in first),
            "Changed burst appointments or slots")
    require(task[2] < first[0][2], "First burst before palette task")
    for age, r in zip(ages, first, strict=True):
        command = clock.command(worker+age)
        require(any(kind == BURST and a.owner == r[3] for j, a, kind in effects(command)),
                "Burst not submitted on its first command")
    return load[0], post[0], task[0], tuple(r[0] for r in first)


def flashes(clock):
    """Keep visible repeats and the one-per-age control as separate totals."""
    load, post, task, first = timing(clock)
    worker = clock.update(clock.one(0x3FE21B))
    records = measure(clock, worker)
    for age, n, start, dma, color, counts, examples in records:
        require(start == clock.command(worker+age).start, "Unexpected effect age")
        require(counts["unique"] <= counts["blue"] and counts["blue"] ==
                sum(counts[f"i{i}"] for i in range(2, 7)), "Insufficient priority or color evidence")
        if age in WHITE:
            require(color == (32767,)*3, "White flash changed")
        elif age in WINDOW:
            require(all(c >> 10 == 31 and c != 32767 for c in color), "Different cyan flash")
    require(tuple(k for k, n, start, dma, color, counts, examples in records if n == dma) == tuple(range(1, 509)),
            "Different age coverage")
    return (load, post, task, first), records


def total(rows, group, *, repeats):
    require(group in ("first", "white", "cyan", "all", "off"), "Different group")
    samples = []
    for row in rows:
        age, n, _, dma = row[:4]
        label = "first" if age == 1 else "white" if age in WHITE else "cyan" if age in WINDOW else "other"
        if group == "all" or group == "off" and row[5]["BG2off"]:
            label = group
        if group == label and (repeats or n == dma):
            samples.append(row)
    require(samples, "Empty flash interval")
    tally = sum((r[5] for r in samples), Counter())
    visible = next(r[6]["blue"] for r in samples if "blue" in r[6])
    return len(samples), tally, visible


def impact(image, occupied, transition):
    """Run the subtype-six closing path with controlled occupancy, then initialize its effect."""
    from native_probe import Probe

    require(type(occupied) is int and 0 <= occupied <= 40 and transition in (8,9), "Different impact control")
    p = Probe(image, db=6, d=0x1358)
    p.put(0x1F54,4)
    p.put(0x1F5D,transition)
    p.put(0x09E9,0x62)
    p.put(0x1FB2,1)
    for offset,value in ((0,0x0201),(5,1812),(8,2695),(10,0x062C)):
        p.put(p.d+offset,value,2)
    for i in range(occupied):
        p.put(0x1818+i*32,1)
    p.run(0x04E8C6,limit=2500)
    require(p.byte(0x1359) == 4 and 0x04E8D8 not in p.trace and
            all(pc in p.trace for pc in (0x04E8CD,0x04D6E0,0x04D6B3,0x04E8D3)),
            "Different closing path")
    effects = [a for a in range(0x1818,0x1D18,32) if p.word(a+10)]
    if occupied == 40:
        require(not effects and 0x04D6B9 not in p.trace, "Unexpected effect allocation")
        return None
    p.d, = effects
    require((p.d,p.word(p.d+5),p.word(p.d+8),p.word(p.d+10),p.byte(p.d+22)) ==
            (0x1818+32*occupied,1812,2695,BURST,8), "Different impact effect")
    p.run(0x01F31C,stop=(0x01F336,))
    require(0x01F322 in p.trace and p.byte(p.d+17) == (36 if transition == 8 else 52),
            "Unexpected new impact attribute")
    return p.d,p.byte(p.d+17)


def impact_points(scene, row, normal):
    """Attribute output by color and exclusive slot area, without assuming a character page."""
    from PIL import Image

    age, n, command, dma = row
    _, oam, palette_data = scene.state(n)
    attrs = tuple((a.owner,a.x,a.y,a.group,a.attr & 63) for _,a,kind in effects(command) if kind == BURST)
    require(attrs == ((0x18B8,1812,2695,8,36),), f"Different earlier burst on {n}")
    require(palette_data[0x142:0x160] == normal[2:] and match(scene.image,command,oam),
            f"Different palette or submission on {n}")
    ports = scene.ports[dma]
    require(n == dma and tuple(ports[k] for k in (0x2100,0x2102,0x2103,0x2105,0x212C,0x212D,0x2130,0x2131))
            == (15,0,0,9,19,0,0,0), f"Different impact mode on {n}")
    require(scene.field(command.start,0x1F5D) & 1 == int(age > -153), "Changed transition bit")
    entries = unpack(oam)
    slots = {p.entry.slot for p in command.project(scene.image) if p.owner == 0x18B8}
    require(slots and all(entries[i].attr & 63 == 36 for i in slots), "Different impact priority")
    other = [e for e in entries if e.slot not in slots and e.attr & 14 == 4]
    histogram = Counter(palette(palette_data,i) for i in range(256))
    unique = {palette(palette_data,i):i for i in range(162,167) if histogram[palette(palette_data,i)] == 1}
    require(all(c & 31 > c >> 10 for c in unique), "Expected red-dominant indices")
    with Image.open(scene.folder/f"native-{n}.png") as image:
        frame = image.convert("RGB")
    tested = set()
    seen = set()
    for slot in slots:
        e = entries[slot]
        for dy in range(e.side):
            y = (e.y+dy) & 255
            if y >= 224:
                continue
            count, width = row_budget(entries,y)
            require(count <= 32 and width <= 34, "Line overflow on earlier burst")
            for x in range(max(0,e.x),min(256,e.x+e.side)):
                key = x,y
                if key in tested:
                    continue
                tested.add(key)
                color = rgb5(frame.getpixel(key))
                if color in unique and not any(o.x <= x < o.x+o.side and (y-o.y) & 255 < o.side for o in other):
                    seen.add((x,y,unique[color]))
    return seen


def earlier(clock):
    """Keep the missile's ordinary-color impact out of the 43 worker appointments."""
    scene = clock.scene
    first, = [r for r in clock.rows(0x01F322) if r[2]<clock.one(0x3FE21B)[2]]
    require((first[0],first[3],clock.update(first),first[7] & 48) == (6589,0x18B8,1,48), "Changed impact")
    require((scene.field(6587,0x1F54),scene.field(6588,0x1F54),
             scene.field(6589,0x1F5D),scene.field(6591,0x1F5D),scene.field(6589,0x09E9)) ==
            (2,4,8,9,0x62), "Different lifecycle or transition")
    previous = [(a.x,a.y) for a in clock.command(0).actors if a.owner == 0x1358]
    require(previous == [(1812,2695)] and all(a.owner!=0x1358 for a in clock.command(1).actors),
            "Different missile handoff")
    rows = displays(clock,154,early=True)
    require([(age,n) for age,n,_,_ in rows] == list(zip(range(-153,-131),range(6591,6613),strict=True)),
            "Different ordinary burst interval")
    normal, active = (asm.read(scene.image, a, 32) for a in ROWS["X3"])
    domains, versions = snapshots(scene)
    sources = normal, active, changed_indices(scene.image,"X3"), common_page(scene.image,"X3"), domains, versions
    samples = []
    for r in rows:
        _,n,command,dma = r
        seen = impact_points(scene,r,normal)
        if domains[n][2] not in versions:
            samples.append((n,len(seen),None,None))
            continue
        counts, examples, _ = compare_frame(scene,95,r,sources)
        require(len(seen) <= counts["unique"] <= counts["red"], "Inconsistent color attribution")
        samples.append((n,len(seen),counts,examples.get("red")))
    return samples


def transitions(scene):
    """The complete OBJ 2 row except transparent index zero. No channel inference."""
    original, active = (asm.read(scene.image, source+2, 30) for source in ROWS["X3"])
    result = []
    name = None
    for n in range(4088, scene.last+1):
        data = scene.state(n)[2][0x142:0x160]
        label = "ordinary" if data == original else "defeat" if data == active else "other"
        if label != name:
            result.append((n, label))
            name = label
    return tuple(result)


def verify(scene):
    from linux_x3_kaiser_exit import Clock
    a = flashes(Clock(scene, 0x5E))
    kaiser = Clock(scene,0x5F)
    b = flashes(kaiser)
    prior = earlier(kaiser)
    require(tuple(impact(scene.image,n,f) for n,f in ((0,8),(5,8),(5,9),(40,8))) ==
            ((0x1818,36),(0x18B8,36),(0x18B8,52),None), "Different impact controls")
    changes = transitions(scene)
    reset, = scene.at(0x059E1E)
    require(reset == 7391 and changes == ((4088, "ordinary"), (4742, "defeat"), (5488, "ordinary"),
                            (b[0][0]+1, "defeat"), (7439, "ordinary")), "Unexpected OBJ 2 replacements")
    require(a[0][0]+1 == 4742 and b[0][0]+1 == b[0][1], "Unexpected physical color transition")
    return changes, a, b, prior


SITES = (
    (0x04E8C6, 8, 8, "D=$1358. Read the encounter state before moving."),
    (0x04E8C9, 8, 8, "State four takes the impact path."),
    (0x04E8CD, 8, 8, "Request the common impact at the current position."),
    (0x04D6F3, 16, 8, "Pass assembly eight and subtype five."),
    (0x04D6B3, 8, 16, "Request one small effect record."),
    (0x04D6B7, 8, 16, "Skip initialization on pool exhaustion."),
    (0x04D6BE, 8, 16, "Write ID two to the allocated slot."),
    (0x04E8D3, 8, 8, "Set the missile state to four even if allocation failed."),
    (0x3FE2D3, 8, 8, "Select the defeat colors one actor update before the post."),
    (0x3FE2D5, 8, 8, "Queue the selected row through the palette loader."),
    (0x3FE21B, 8, 8, "A=$96F6, X=$20. Install the independent task."),
    (0x01F322, 8, 8, "Read the transition byte at effect initialization."),
    (0x01F325, 8, 8, "Test bit zero. With an immediate operand only Z changes."),
    (0x01F327, 8, 8, "Take the player branch when the bit is clear."),
    (0x01F329, 8, 8, "Force priority 3, OBJ palette 2."),
    (0x01F32D, 8, 8, "Read the player attribute."),
    (0x01F330, 8, 8, "Keep its priority bits."),
    (0x01F332, 8, 8, "Supply palette 2. Both branches use the same colors."),
    (0x01F334, 8, 8, "D identifies the live effect. Save its attribute."),
    (0x059E24, 8, 16, "Kaiser only. Address the OBJ 2 destination."),
    (0x059E27, 8, 16, "Select the ordinary row."),
    (0x059E2A, 8, 16, "Restore the row after the first wait."),
)


def counts(samples):
    sizes, tally, example = samples
    return (sizes, *(tally[key] for key in
                     ("bursts", "smoke", "changed", "line", "older", "BG1H", "BG2H", "blue", "unique")))


def format_row(items):
    return "| " + " | ".join(map(str, items)) + " |"


def tables(cases):
    clocks, summaries, points, indices = [], [], [], []
    for name, (calls, rows) in zip(("Cap", "Kaiser"), cases, strict=True):
        load, post, task, births = calls
        clocks.append(format_row((name, load, post, task, f"{births[0]}–{births[-1]}", len(births),
                                  f"{rows[0][1]}–{rows[-1][1]}")))
        for band in ("first", "cyan", "white", "all", "off"):
            if band == "off" and name == "Cap":
                continue
            for repeated in (False, True):
                sample = total(rows, band, repeats=repeated)
                if repeated and sample[0] == total(rows, band, repeats=False)[0]:
                    continue
                key = f"{name} {band}" + (" incl. holds" if repeated else "")
                summaries.append(format_row((key, *counts(sample))))
                if band in ("first", "white", "cyan", "off") and not repeated:
                    n, start, slot, x, y, index = sample[2]
                    points.append(format_row((key, n, start, slot, x, y, index-160)))
        _, full, _ = total(rows, "all", repeats=True)
        indices.append(format_row((name, *(full[f"i{i}"] for i in range(2,7)), full["blue"])))
    return tuple("\n".join(group) for group in (clocks, summaries, points, indices))


DEST = asm.ROOT / "docs/parity/cloud-reviews/b52-sigma-colors.md"


def render(image, changes, cap, kaiser, prior):
    from linux_x3_kaiser_exit import listing
    clocks, summaries, points, indices = tables((cap,kaiser))
    red_points = sum(row[1] for row in prior)
    resolved = [row for row in prior if row[2] is not None]
    full = total(cap[1],"all",repeats=True),total(kaiser[1],"all",repeats=True)
    physical, blue, unique = (sum(counts(row)[i] for row in full) for i in (0,-2,-1))
    return f"""# B52 · Sigma's burst colors on the X3 USA display

**Both forms show blue bursts** in this controlled stage 13 route.
The analysis covers {physical:,} physical displays with scheduled burst
submissions across the two defeats. There are {blue:,} visible
points where the replacement row turns a red-dominant index
blue-dominant. Of these, {unique:,} have a color unique in that
display's CGRAM. The result covers Sigma on the original core.
It does not classify the user's screenshot or the Windows renderer.

## From the actor to the screen

Use the early movement from [the Kaiser defeat](b195-kaiser-exit.md).
The first positive charge or pellet hit against each form changes
the boss HP from 32 to one at `$04:CF38`, after the damage lookup.
Frame numbers below count completed advances from the cold start.
Each scheduled burst callback is associated by master cycles with the
next command producer at `$03:8DAE`.

| Form | `$3F:E2D3` | `$3F:E21B` | `$00:96F6` | First–last `$01:F322` | Births | Displays with bursts |
| --- | ---: | ---: | ---: | --- | ---: | --- |
{clocks}

The ordinary row at `$0C:B0E0` (file `$0630E0`) and the
defeat row at `$0C:B760` (file `$063760`) differ at indices
2–6 and 12. The 15 nontransparent words of OBJ 2 first match
the alternate row on {changes[1][0]} for Cap and {changes[3][0]}
for Kaiser. They return to the ordinary row on {changes[2][0]}
and {changes[4][0]} respectively. These are physical CGRAM
observations, independent of when the copies update WRAM.

`$01:F322` observes the transition bit clear on Cap, set on
Kaiser. The player's priority stays two. Cap's burst attribute
has low bits `$24`, Kaiser's `$34`. Smoke keeps `$24`. The
difference is priority. All three still use OBJ 2. The
[isolated pose counts](x3-b52-sigma-flashes.md) show why smoke
does not contribute any changed points.

## The earlier missile impact is red

This is a separate `$02/05` effect before the 43 appointments.
On 6588 the last `$1358` missile command is at (1812,2695).
The shared state `$1F54` changes from 2 to 4. Its
[closing path](../native-code/x3/x3-pool-f8d8-2c.md)
requests the impact before taking another movement step.
At 6589, `$01:F322` runs on `$18B8`. The new record is at those
same coordinates. `$1F5D` is still eight and `$09E9` is `$62`.
The attribute is `$24`. When the transition byte becomes nine,
the already initialized burst retains that attribute.

The first visible submission is on 6591. At (20,119), slot 24
shows ordinary OBJ 2 index 5. Its first 208 changed-index points
split into 166 red-dominant points and 42 covered by high BG1.
The full 22-display interval ends on 6612, well before the
palette copy at 6742. It supplies at least **{red_points:,}**
red-dominant points. On every one of those samples, the displayed
RGB5 value uniquely identifies a changed index in the ordinary
row and no overlapping object outside this effect can select
that bank at this location. Mode 1 backgrounds cannot select
those object indices. The test also excludes color math.

For this earlier impact, matching full VRAM snapshots cover
{len(resolved)} of 22 displays. On the other 12 the count uses
only that conservative color and object-area test. No background
or tile reconstruction is inferred on the missing snapshots.
The principal blue-burst tables below have complete VRAM coverage.

The isolated CPU control gives `$18B8` with the first five effect
slots occupied. With no occupancy it gives `$1818`. With 40
occupied slots it still retires the missile without allocating
an effect. Forcing the transition bit at initialization selects
`$34` instead. These are occupancy controls. The display log
observes the chosen slot, not the availability of every earlier
record. At XSharp `8a7af9301`, `DopplerSigmaShot.OnThink`
calls `Kill()` when `body.Closing` is true. Check for the separate
ordinary-color impact before comparing the scheduled bursts.
That source path is unchanged at `78be450ea`. The separate
wall-shot revision at `97d851baa` was not part of a managed
replay. The source alone does not establish a rendered result.

## Overlap and the two flash groups

Age zero is the command following the task post. The first burst
appears on age one. Each form supplies consecutive ages 1–508 in
the displayed lists. A row without holds uses the first transfer
of each listed command. A row including holds additionally counts
every later screen retaining the same command. Equal totals are
printed once. The cyan group is ages 154–185 excluding the white
pairs at 162–163, 172–173 and 182–183. The off group covers
Kaiser's remaining bursts with BG2 already disabled. The first
of those displays holds age 488. The first new list with BG2 off
has age 489.

| Selection | Displays | Bursts | Smoke | Changed | Over budget | Earlier OBJ | BG1 high | BG2 high | Blue | Unique |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
{summaries}

Burst and smoke totals count submitted records. For each display,
each point counts once at the first opaque burst tile in OAM order.
Only a changed index reaches the remaining columns. Over-budget
lines exceed 32 objects or 34 eight-pixel slivers. An earlier
opaque object excludes the point from the burst even when a
background later covers that object. The two BG columns require
the burst to be the first opaque OBJ. Blue means the burst survives
both tests and its recorded RGB5 matches the alternate CGRAM entry.
Unique is the subset whose color occurs only once in all 256
physical palette words.

| Including holds | Index 2 | Index 3 | Index 4 | Index 5 | Index 6 | Visible total |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
{indices}

### Individually distinguishable points

The coordinates use the 256 × 224 screen. Indices are local to
OBJ 2. No image data is included.

| Group | Display | Producer | OAM slot | X | Y | Index |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
{points}

### Selected instructions

A and X give widths in bits. D holds the boss record on the
defeat path and the allocated effect on the attribute path.
At the post, the A register retains the high byte from XBA.
Offsets assume headerless LoROM.

```asm
{listing(image,SITES)}
```

## Boundaries and regeneration

The comparison uses the [live physical lists](b195-kaiser-display.md),
the OAM origin, both scroll latches, the main mask, Mode 1
priorities and the actual CGRAM row. A display without its own
VRAM snapshot may reuse another one only when the entire 64 KiB
domain has the same SHA-256. Every participating burst tile is
checked against the original common object page. Colors are
tested after clipping and before counting a witness. The
[compiled palette selectors](b195-kaiser-tint.md) separately check
the two backgrounds, the armor and both effect selectors. A
difference in hull tint does not establish orange burst pixels.
For X2 see [the independent flash control](b52-x2-flashes.md).
The X1 worker and other X3 bosses are outside this comparison.

From `tools/parity`, set `XSHARP_TEST_ROM_X3` to the pinned USA
image. Set `XSHARP_TEST_KAISER_CONTROLS` to the private parent of
the two early-route captures in `lift`. Use the same Xvfb,
BSNESv115+ and Lua setup as the exit report. Run

```sh
python -B linux_x3_sigma_colors.py --base "$XSHARP_TEST_KAISER_CONTROLS"
python -B -m unittest test_x3_sigma_colors
```

Add `--write` to the first command to regenerate. No movies,
images, game data or firmware are written to the repository.
"""


def main():
    import argparse
    from pathlib import Path
    from linux_x3_kaiser_exit import read
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--base", type=Path, required=True)
    parser.add_argument("--write", action="store_true")
    args = parser.parse_args()
    scene, _, _ = read(args.base,"lift")
    report = render(scene.image,*verify(scene))
    if args.write:
        DEST.write_text(report,encoding="utf-8")
    elif DEST.read_text(encoding="utf-8") != report:
        raise SystemExit("B52 Sigma display report is stale")
    print("Verified Cap and Kaiser effects against both complete controlled runs")


if __name__ == "__main__":
    main()
