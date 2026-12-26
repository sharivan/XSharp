"""X1 USA, BSNES water and Hotarion subtraction window controls."""
import csv
from collections import Counter
from hashlib import sha256

import linux_probe_series as series
from linux_probe_series import Trial, require
from linux_x2_water import half, tile_pixel, u16

TRIALS = {
    "water-route": Trial("6fd025ab4429b88f0f8fe16d3536718b1475e152523904493c1ad40b8bc54525",
        pilot_hash="776A090FA31D8258C50A638ED1718E256C7287B191E6E036FA01B2FABDFE45C6"),
    "hot-route": Trial("60013f35bf03393d030edfe2649e7677a06e53557354324884a521dc07a0cd12",
        pilot_hash="0B9124C477F7EFEC67BB46EF40CF224D1FACDA2945A1CE07774A5BAB5B51A5B9"),
    "water-normal": Trial("b1108add7be6ba960886c5acda958d8312e74f39c08501514396449742211263", "water-route", 1010),
    "water-bg12obj": Trial("975e90433cffa511c5d1498aea1525bf32641c993324e5ba0195977015511bf4", "water-route", 1010),
    "water-bg123": Trial("3f89170ee67bf23240f039988ffd18d7a2fc24473f5b2c2c1517bf1af1b5dad5", "water-route", 1010),
    "water-obj": Trial("42f08a406670002ce5087ebab6e8c29fcf11aac182b0f2dd07e4875fb6e41c62", "water-route", 1010),
    "water-empty": Trial("cd828c806440828d93430312f207123ef5de770a217fa55aacd20685e9ef1779", "water-route", 1010),
    "water-bg1": Trial("c8a27bb060439419ddfc87266de895efd1b05c6cb52319b9985bc33335554bdd", "water-route", 1010),
    "water-bg2": Trial("2ebaf29dfd311b870d150f67e58bfbd41b975fa46ccf312b8bcdae286c5c0752", "water-route", 1010),
    "hot-normal": Trial("e245b04c9b085170b81b4bda62b2c06a7318ed5a89f862490d139dfcb2bd01ad", "hot-route", 2550),
    "hot-bg123": Trial("c3df6d2ebeadfd20b67c10798d0ee22283805dcfad782c19bc087e41d8a38c8d", "hot-route", 2550),
    "hot-obj": Trial("0001940ee379c6b8ff0269918118e4e88e7fd56088f0bee989683bf0ae216791", "hot-route", 2550),
    "hot-empty": Trial("f13f649770d4c330c5dd214f405ab51b01031edc09151a9bdd0ab5240e7f1328", "hot-route", 2550),
    "hot-bg1": Trial("df3193b5b84db7542fd72994fc89e443b9ab3228241e03f3741356176a8bc6f2", "hot-route", 2550),
    "hot-bg2": Trial("2f6e240d0fb21c24e4a2be01f05136ac29cc3f860d2561b5291ea328b92c88a2", "hot-route", 2550),
    "hot-bg3": Trial("fcb07f856e6efb3b02838c1138ad694f3354aeffa41bc5bbab583cdc5a94aeff", "hot-route", 2550),
    "hot-beam": Trial("c9b30584ff8472e12295d4f25e7177f54990d95cfb11fd757ae465c69014f750", "hot-route", 2550),
}


WATER = ((1012, 1016), (1075, 1078), (1169, 1171), (1183, 1213), (1220, 1222))
HOT = ((2595, 2603), (2644, 2651), (2679, 2702), (2712, 2718), (2726, 2731), (2751, 2762))
FIELDS = ["frame", "lag"]
WRITES = ("808264", "808269", "808270", "808277", "80827E", "80840C")
ROUTE_FIELDS = "w0BAD w0BB0 w1E4D w1E50 w1E8D w1E90".split()


def indices(ranges):
    return [n for a, b in ranges for n in range(a, b+1)]


def trajectory(folder):
    with (folder/"stage.csv").open(encoding="ascii") as stream:
        return list(csv.DictReader(stream))


def route(folders, group, planes, stage, until):
    first = TRIALS[group+"-normal"].seed
    pilot = trajectory(folders[group+"-route"])
    require([(r["frame"], r["site"]) for r in pilot if r["site"] != "state"] ==
            [("0", "start"), ("930", "before")], "Wrong stage selection")
    states = [r for r in pilot if r["site"] == "state"]
    require([int(r["frame"]) for r in states] == list(range(1, until+1)), "Missing cold advances")
    expected = {int(r["frame"]): r for r in states}
    require(all(int(r["b1F7A"]) == stage for i, r in expected.items() if i > 930), "Unexpected stage")
    paths = [folders[group+"-"+p] for p in planes]
    require(len({series.digest(f/"stage.csv") for f in paths}) == 1, "Layer controls changed gameplay")
    replay = trajectory(paths[0])
    require(replay[0]["site"] == "loaded" and int(replay[0]["frame"]) == first and
            replay[1:] == [expected[i] for i in range(first+1, first+214)], "Different continuation")
    return expected


def confirm(w, trace, i):
    for label in ROUTE_FIELDS:
        require(u16(w, int(label[1:], 16)) == int(trace[i][label]), f"Wrong {label} at {i}")
    for label in ("b00BE", "b00C0", "b00C1", "b00C9", "b00CA"):
        require(w[int(label[1:], 16)] == int(trace[i][label]), f"Wrong {label} at {i}")


def obj(vram, oam, slot, x, y):
    """Read an 8×8 or 16×16 OBJ at a known slot, including X sign and both flips."""
    left, top, number, attr = oam[4*slot:4*slot+4]
    high = (oam[512 + slot//4] >> (2*(slot % 4))) & 3
    size = 16 if high & 2 else 8
    left -= 256 if high & 1 else 0
    x, y = x-left, (y-top) & 255
    require(0 <= x < size and y < size, "Sample outside OBJ")
    x = size-1-x if attr & 0x40 else x
    y = size-1-y if attr & 0x80 else y
    tile = ((number+(y//8)*16) & 0xF0) | ((number+x//8) & 15)
    ink = tile_pixel(vram, 0xC000+0x2000*(attr & 1), tile, x & 7, y & 7, 4)
    require(ink, "Transparent OBJ sample")
    return tile, attr, 128 + ((attr >> 1) & 7)*16 + ink


def object_check(blocks, images, x, y, slot):
    tile, attr, index = obj(blocks["VRAM"], blocks["OAM"], slot, x, y)
    color = u16(blocks["CGRAM"], 2*index)
    k = 256*y+x
    require(color == images["obj"][k] != images["empty"][k] and
            images["normal"][k] != images["bg123"][k], "OBJ sample hidden or ambiguous")
    w = blocks["WRAM"]
    player = dict(x=u16(w, 0xBAD), y=u16(w, 0xBB0), action=w[0xBAA], step=w[0xBAB],
                  imageByte=w[0xBBF], marker=w[0xBB7], group=w[0xBBE])
    return dict(x=x, y=y, slot=slot, tile=tile, attr=attr, index=index, source=color, player=player,
                final=images["normal"][k], withoutObj=images["bg123"][k], empty=images["empty"][k])


def run_water(n, images, blocks):
    w, v, c = (blocks[k] for k in ("WRAM", "VRAM", "CGRAM"))
    normal, lower = images["normal"], images["bg12obj"]
    first = next((k//256 for k, pair in enumerate(zip(normal, lower)) if pair[0] != pair[1]), None)
    require(first == (128 if n >= 1015 else None), f"Wrong first wet row at {n}")
    row = dict(frame=n, firstRow=first, brightness=w[0xB3], scroll=u16(w, 0xBE),
               wram=u16(w, 0x302), cgram=u16(c, 2), descriptor=u16(v, 0x1780))
    if n in (1014, 1015):
        require((row["wram"], row["cgram"], row["descriptor"]) ==
                ((0x5565, 0x412B, 0) if n == 1014 else (0x5565, 0x5565, 0x2002)),
                "Water color and map upload changed")
    if n < 1075:
        return row
    require((w[0xB3], w[0xC0], w[0xC1], w[0xC9], w[0xCA], row["scroll"], row["cgram"]) ==
            (15, 0x17, 0x13, 2, 0x7F, 111, 0x5565) and u16(c, 0) == 0x2800,
            f"Different water setup at {n}")
    require(v[0x1780:0x2000] == b"\x02\x20"*1088 and
            all(tile_pixel(v, 0, 2, x, y, 2) == 1 for x in range(8) for y in range(8)),
            f"Changed BG3 fill at {n}")
    filled = half_count = obj_count = 0
    for k, (actual, pixel) in enumerate(zip(normal, lower)):
        if k < 128*256:
            expected = pixel
        elif pixel == 0x2800:
            require(all(images[p][k] == pixel for p in ("bg1", "bg2", "obj", "empty")) and
                    152 <= k//256 <= 159, f"Ambiguous backdrop at {n} dot {k}")
            expected = 0x5565
            filled += 1
        else:
            expected = half(pixel, 0x5565)
            half_count += 1
            obj_count += images["obj"][k] == pixel and actual != images["bg123"][k]
        if actual != expected:
            raise ValueError(f"Unexpected water result at {n} dot {k}")
    row.update(full=filled, halved=half_count, distinctObj=obj_count)
    return row


def events(folder):
    with (folder/"visits.csv").open(encoding="ascii") as stream:
        data = [{k: v if k == "site" else int(v) for k, v in row.items()}
                for row in csv.DictReader(stream)]
    require(data[0]["site"] == "seed" and data[0]["frame"] == 2550 and
            [r["frame"] for r in data if r["site"] == "ok"] == list(range(2551, 2764)),
            "Changed bus sample order")
    points = {}
    for row in data:
        i = row["frame"]
        if row["site"] not in ("seed", "ok"):
            points.setdefault(i+1, []).append(row)
    require(list(points) == list(range(2551, 2764)), "Missing frame in register delivery")
    for n, entries in points.items():
        ports = [r for r in entries if r["site"] in WRITES]
        require(tuple(r["site"] for r in ports) == WRITES, f"Port sequence changed at {n}")
        fields = [r["A"] for r in ports]
        shade = ports[0]["red"]
        require(shade == ports[0]["green"] == ports[0]["blue"] and
                fields == [ports[0]["cgwsel"], 0xAF, 32+shade, 64+shade, 128+shade, ports[5]["hdma"]],
                f"Different color or HDMA setup at {n}")
    require([(i, r["site"], r["V"], r["H"], r["A"]) for i, rows in points.items()
             for r in rows if r["site"] in ("87A749", "87A970")] ==
            [(2694, "87A749", 4, 98, 32), (2758, "87A970", 55, 81, 0)],
            "Different direct write or release timing")
    return points


def subtract(pixel, amount):
    return sum(max(((pixel >> z) & 31)-amount, 0) << z for z in (0, 5, 10))


def channel(w, at):
    """Return the first 224 bytes of the active indirect HDMA list in bank $7F."""
    require(tuple(w[at+k] for k in (0, 3, 6, 9)) == (240, 240, 1, 0), "Wrong line counts")
    base = u16(w, at+1)
    require(base in (0xD1FE, 0xD2FD, 0xD3FC, 0xD4FB) and
            u16(w, at+4) == base+112 and u16(w, at+7) == base+224, "Wrong indirect addresses")
    return base, w[0x10000+base:0x10000+base+224]


def ranges(w, mask):
    require(mask in (0, 0xC0) and w[0xC3] == mask, "Different active HDMA channels")
    if not mask:
        return [(255, 0)]*224
    a, left = channel(w, 0xAD2)
    b, right = channel(w, 0xADC)
    require(a in (0xD1FE, 0xD3FC) and b == a+255, "Mixed light buffers")
    return list(zip(left, right))


def intervals(spans):
    """Inclusive y0, y1, left, right for each visible span. Empty rows take no space."""
    result = []
    for y, (left, right) in enumerate(spans):
        if left > right:
            continue
        if result and result[-1][1] == y-1 and result[-1][2:] == [left, right]:
            result[-1][1] = y
        else:
            result.append([y, y, left, right])
    return result


def foreground(v, order, k, a, b):
    if not a:
        return 2 if b else 0
    if not b:
        return 1
    u, y = k & 255, k >> 8
    first = series.descriptor(v, 1, order[0][0]+u, order[0][1]+1+y)[1]
    second = series.descriptor(v, 2, order[1][0]+u, order[1][1]+1+y)[1]
    return 2 if second & 0x2000 and not first & 0x2000 else 1


def run_hot(n, images, blocks, prior, hits):
    w, v, c = (blocks[k] for k in ("WRAM", "VRAM", "CGRAM"))
    require(w[0xB3] == 15 and w[0xC0:0xC2] == bytes((23, 0)) and w[0xCA] == 0xAF and
            u16(c, 0) == 0x0C40 and images["empty"] == images["bg3"], f"Unexpected plant setup at {n}")
    applied = {r["site"]: r["A"] for r in hits}
    mask = applied["80840C"]
    shade = applied["808270"] & 31
    active = applied.get("87A749", applied["808264"])
    require(active == (32 if mask else 0), "Effective window and HDMA differ")
    spans = ranges(w, mask)
    scroll = [(int(prior[x]), int(prior[y])) for x, y in (("w1E4D", "w1E50"), ("w1E8D", "w1E90"))]
    bg1, bg2 = (series.grid(v, layer, scroll[layer-1]) for layer in (1, 2))
    palette = [u16(c, i*2) for i in range(128)]
    low = [subtract(color, shade) for color in palette]
    lit = [0, 0, 0]
    counts = [0, 0, 0]
    dark_obj = lit_obj = 0
    for k, (a, b) in enumerate(zip(bg1, bg2)):
        x, y = k & 255, k >> 8
        left, right = spans[y]
        light = left <= x <= right
        colors = palette if light else low
        if (images["bg1"][k] != colors[a] or images["bg2"][k] != colors[b] or
                images["empty"][k] != colors[0]):
            raise ValueError(f"Incorrect layer or window at {n} ({x},{y})")
        choice = foreground(v, scroll, k, a, b)
        background = colors[(0, a, b)[choice]]
        if images["bg123"][k] != background:
            raise ValueError(f"Incorrect background priority at {n} ({x},{y})")
        counts[choice] += 1
        lit[choice] += int(light)
        if images["normal"][k] != background:
            if images["normal"][k] != images["obj"][k]:
                raise ValueError(f"Unexpected sprite or background at {n} ({x},{y})")
            lit_obj += int(light)
            dark_obj += int(not light)
    actor = 0x0EE8
    active_slot = bool(w[actor]) and w[actor+10] == 0x37
    slot = dict(x=u16(w, actor+5)-u16(w, 0x1E4D), y=u16(w, actor+8)-u16(w, 0x1E50),
                step=w[actor+2], imageByte=w[actor+23], marker=w[actor+15], group=w[actor+22],
                bufferBit=w[actor+43], owns=w[actor+45]) if active_slot else None
    return dict(frame=n, actor=slot, visibleLevel=shade, nextLevel=w[0xCB], mask=mask,
                visibleCgwsel=active, nextCgwsel=w[0xC9], reservation=w[0x1F2C],
                camera=scroll, protected=sum(lit), sources=counts, protectedSources=lit,
                objOverProtected=lit_obj, objOverRemainder=dark_obj,
                line56=spans[56], activeRanges=intervals(spans),
                nextLine56=[w[65536+u16(w, p)+56] for p in (0xB23, 0xB2D)]
                if mask and w[0x1F2C] else None)


POINTS = {
    "water": {1075: ((10, 87, 0),), 1199: ((126, 128, 18),), 1209: ((128, 153, 22),)},
    "hot": {2694: ((234, 26, 26), (234, 27, 26)), 2718: ((107, 63, 36), (107, 64, 36)),
            2731: ((21, 48, 3), (21, 49, 3))},
}


def character_jobs(rom):
    """Decode three native jobs independently before trusting the selected layer maps."""
    from struct import unpack

    import native_resource_streams as streams
    import native_stage_jobs as jobs

    report = jobs.catalogue("X1", rom)
    resources = {}
    for stage in (0, 1, 6):
        entry = report["stages"][stage]
        _, queue = jobs.probe(rom, report, int(entry["selector"], 16), deferred=False)
        mode, destination, count, offset, bank = unpack("<BHHHB", queue[0])
        require(len(queue) == 1 and (mode, destination, offset, bank) == (128, 0x1100, 0, 127)
                and 0 < count <= entry["outputBytes"], "Unexpected X1 tile upload")
        cpu = streams.probe("X1", rom, int(entry["resource"], 16), base=0)[0]
        material = bytes(cpu.byte(0x7F0000+j) for j in range(count))
        resources[stage] = dict(resource=entry["resource"], bytes=count, selector=entry["selector"],
                                sha256=sha256(material).hexdigest().upper())
    return resources


def retained_intro(vram, resources, stage):
    def matches(job):
        end = 0x2200+job["bytes"]
        return end <= len(vram) and sha256(vram[0x2200:end]).hexdigest().upper() == job["sha256"]
    require(matches(resources[0]) and not matches(resources[stage]), "Unexpected legacy character set")


def group_samples(folders, group, hits, jobs):
    water = group == "water"
    planes = [k.split("-")[1] for k in TRIALS if k.startswith(group+"-") and not k.endswith("-route")]
    route_log = route(folders, group, planes, 1 if water else 6, 1463 if water else 2850)
    controls, rows = series.layers(folders, group, planes, FIELDS, indices(WATER if water else HOT))
    hashes = {name: sha256() for name in controls}
    dots, observations = [], []
    for n, row in rows.items():
        require(row["lag"] == "0", f"Lagged observer frame {n}")
        blocks = series.memory(controls["normal"], n, row)
        confirm(blocks["WRAM"], route_log, n)
        retained_intro(blocks["VRAM"], jobs, 1 if water else 6)
        images = series.colors(controls, n, hashes)
        if water:
            record = run_water(n, images, blocks)
        else:
            require(series.digest(controls["normal"]/f"native-{n}.png") ==
                    series.digest(controls["beam"]/f"native-{n}.png"), "Bus visitor changed display")
            record = run_hot(n, images, blocks, route_log[n-1], hits[n])
        for x, y, slot in POINTS[group].get(n, ()):
            entry = object_check(blocks, images, x, y, slot)
            if water:
                require(images["bg12obj"][y*256+x] == entry["source"], "Different underlying sprite")
            else:
                entry["edges"] = ranges(blocks["WRAM"], record["mask"])[y]
                require(entry["source"] == entry["final"], "Sprite darkened")
            dots.append(dict(frame=n, **entry))
        observations.append(record)
    return {**series.summary(controls, hashes, rows), "points": dots, "observations": observations}


def analyze(folders):
    result = series.provenance(folders, "X1", TRIALS)
    hits = events(folders["hot-beam"])
    jobs = character_jobs((folders["water-route"]/"source.sfc").read_bytes())
    result.update(water=group_samples(folders, "water", hits, jobs),
                  hot=group_samples(folders, "hot", hits, jobs))
    result["characters"] = dict(stagePatternsVerified=False, source="Intro", byteStart=0x2200,
                                jobs={str(k): v for k, v in jobs.items()},
                                checks=sum(result[k]["samples"] for k in ("water", "hot")))
    result["ports"] = dict(frames=len(hits), csvSha256=series.digest(folders["hot-beam"]/"visits.csv"),
                           boundaries={str(i): hits[i] for i in (2602, 2603, 2646, 2693, 2694, 2758, 2759)})
    return result


def guide(report):
    water, hot = report["water"], report["hot"]
    rows = [r for r in water["observations"] if "full" in r]
    full = sum(r["full"] for r in rows)
    halved = sum(r["halved"] for r in rows)
    protected = [sum(r["protectedSources"][j] for r in hot["observations"]) for j in range(3)]
    lines = [
        "# X1 USA water and Hotarion on Linux", "",
        "## Scope correction", "",
        f"These are mixed-stage controls. All {report['characters']['checks']} sampled VRAM "
        "blocks retain the 18,432 bytes of the introduction character upload (resource `$1B` at "
        "byte offsets `$2200..69FF`). A late change to `$1F7A` selected the stage maps after "
        "the loader had selected those patterns. The sampled buffers fail the corresponding "
        "stage 01 (`$27`) and 06 (`$60`) upload checks. The verifier now executes all three "
        "[native jobs](../native-stage-jobs/README.md) against the pinned image before checking "
        "every sample.", "",
        "Use the recorded event, mask, palette, sprite and layer relationships as controlled "
        "measurements. Do not calibrate the intended stages’ background texels, priority, "
        "pixel counts or complete image from these legacy runs. Values below describe only "
        "the measured buffers. For the correct stage select `$1F7A` before `$80:9952` and "
        "wait for the later checkpoint reset before supplying `$1F81`. Use Snes9x for new X1 "
        "measurements.", "",
        "In these controls the water mixes with visible sprites, including the player. The power plant subtracts "
        "a fixed color from the backgrounds and backdrop outside a window. Its sprites keep "
        "their palette colors on both sides of the edge.", "",
        "The [receipt](linux-x1-light.json) includes the coordinates, layer hashes, event timing "
        "and per-frame ranges. Compare with the [CPU and transfer study]"
        "(../native-x1-stage-composition/README.md), the [Hotarion listing]"
        "(../native-code/x1/x1-actor-hotarion.md) and the [screen bases at `$80:8901`]"
        "(../native-code/x1/x1-boot-scheduler.md). Frame numbers below follow a completed advance. "
        "CPU callbacks see the previous frame number.", "",
        "## Pinned revision and controls", "",
        "The two private routes start from power on. On frame 930 each selects its stage with a "
        "single WRAM byte at `$1F7A`. Movement and damage then use ordinary controller input. "
        "Both runs use the original X1 USA image. The private X1 movies use a different revision "
        "and are excluded. BSNESv115+ exposes all five memory domains for this experiment. "
        "The movie audit retains its Snes9x default for X1.", "",
        "The observers start at 1010 or 2550. Each layer control must match the corresponding "
        "unbroken route for 213 advances and agree with the other controls on all five domain "
        "hashes at the sampled frames. A second stage 06 observer adds CPU listeners. It produces "
        "the same sampled images, stage table and hashes as the normal view.", "",
        "## Stage 01", "",
        "On 1014, BG3 vertical scroll is 111 and WRAM `$0302` contains `$5565`. CGRAM 1 still "
        "has `$412B` and VRAM word `$0BC0` still has zero. On 1015 the color has arrived, the "
        "descriptor is `$2002` and the first difference against the view without BG3 is image row "
        "128. This also holds during the first two sampled fading frames with the water visible. "
        "The full arithmetic check starts at normal brightness on 1075.", "",
        f"At TM/TS `$17/$13` and CGWSEL/CGADSUB `$02/$7F`, the verifier compares all "
        f"{len(rows)*256*224:,} RGB5 dots across {len(rows)} full-brightness samples. "
        "Above row 128, removing BG3 leaves the image unchanged. Below and including row 128, "
        f"{halved:,} dots match the per-channel floor of the average of the lower color and "
        f"`$5565`. Another {full:,} show the full water color. At these latter points every "
        "isolated lower layer matches the backdrop `$2800`. The verifier uses this shortcut only in this scene.", "",
        "The full-color band lies on rows 152–159. There are 2,048 such dots per image, except "
        "on 1207–1212 where the player reduces the count to 2,031. At (128,153) on 1209 removing "
        "OBJ restores `$5565`. The HUD sample on 1075 is above the water. The same white "
        "CGRAM entry used under water on 1209 participates in the mix.", "",
        "## Stage 06", "",
        "The player reaches the light from the rightward approach via the ladders and stops at "
        "(1376,655). The camera settles at (1248,527). The fixed RGB components reach 1 in WRAM "
        "on 2602 and are applied on 2603. The last increase reaches 22 on 2645 and the stores "
        "to `$2132` carry `$36/$56/$96` for 2646. The verifier reads A at `$80:8270/8277/827E`. "
        "Use the previous advance's scroll and the actual register writes for the current image.", "",
        "The actor appears at `$0EE8` on 2682 and owns pair `$40` on 2683. Its X relative "
        "to the camera falls from 224 on 2692 to 218 on 2693, where it selects step 2. "
        "During the advance to 2694, `$80:8264` still sends zero at V=229 H=215. "
        "`$80:840C` enables channels 7 and 6 with `$C0`. After the beam wraps, "
        "`$87:A749` directly writes `$20` to `$2130` at V=4 H=98. The first protected row "
        "is 18. The inclusive edges come from the tables published at `$0AD2/$0ADC`. "
        "The rows below compare them with the next tables at `$0B22/$0B2C`.", "",
        "| Frame | Relative X | HDMA | Effective / ending CGWSEL | Line 56 | Next line 56 buffer | Protected dots |",
        "| ---: | ---: | --- | --- | --- | --- | ---: |",
    ]
    def span(pair):
        return f"{pair[0]}–{pair[1]}" if pair and pair[0] <= pair[1] else "—"
    for row in hot["observations"]:
        if row["frame"] in (2692, 2693, 2694, 2695, 2702, 2718, 2731, 2757, 2758, 2759):
            x = row["actor"]["x"] if row["actor"] else "—"
            lines.append(f"| {row['frame']} | {x} | `${row['mask']:02X}` | "
                         f"`${row['visibleCgwsel']:02X}/${row['nextCgwsel']:02X}` | "
                         f"{span(row['line56'])} | {span(row['nextLine56'])} | {row['protected']:,} |")
    lines += [
        "", "On 2758, the NMI path still sends `$20`. At V=55 H=81 `$87:A970` clears "
        "the WRAM shadow after the owner releases its reservation. Only row 42, X=0–39 is "
        "protected on that display. The next NMI sends zero and disables both channels. "
        "Using the final shadow to reconstruct 2758 loses 40 dots. Each `activeRanges` record "
        "gives first row, last row, left and right, all inclusive. Omitted rows are empty.", "",
        f"The {hot['samples']} sampled images cover {hot['samples']*256*224:,} locations. "
        "The separate BG1 and BG2 observations match the decoded VRAM indices, CGRAM colors "
        "and fixed subtraction with saturation at zero. Background priority also matches the "
        f"view without sprites. Protected background locations comprise {protected[1]:,} BG1, "
        f"{protected[2]:,} BG2 and {protected[0]:,} backdrop dots before OBJ. BG3 alone yields "
        "the same colors as the empty control here. BG4 has no visible source in this mode. "
        "The normal view is always either the verified background or the isolated sprite color. "
        "The specific OBJ examples below also check OAM, tile flips, both character pages and CGRAM.", "",
        "## Paired OBJ checks", "",
        "| Stage | Frame | Dot | OAM | Tile / attributes | CGRAM | OBJ | Without OBJ | Backdrop only | Final |",
        "| --- | ---: | --- | ---: | --- | --- | --- | --- | --- | --- |",
    ]
    for stage, group in (("01", water), ("06", hot)):
        for d in group["points"]:
            lines.append(f"| {stage} | {d['frame']} | ({d['x']},{d['y']}) | {d['slot']} | "
                         f"`{d['tile']:02X}/{d['attr']:02X}` | `${d['index']:02X}` | "
                         f"`${d['source']:04X}` | `${d['withoutObj']:04X}` | "
                         f"`${d['empty']:04X}` | `${d['final']:04X}` |")
    lines += [
        "", "The receipt pairs these dots with player coordinates, action, group, image byte and "
        "marker at the end of the advance. For Hotarion it also gives the live actor state, "
        "relative position and buffer bit. Keep those observations separate from the displayed "
        "OAM slots, which can refer to an earlier command.", "",
        "In particular on 2718 the left edge moves from 107 on row 63 to 108 on row 64. "
        "At X=107 the same OAM slot and texel index yield `$737C` on both sides. With all "
        "layers disabled the values are `$0C40` and zero. Any final dark overlay affecting "
        "these sprite pixels would diverge. The observations cover a single pair of light buffers. "
        "The simultaneous two-light case remains a CPU control.", "",
        "## Reproduce", "",
        "Use [the verifier](../../../tools/parity/linux_x1_light.py) with the approved private "
        "recipes, a clean directory per run, Linux BizHawk 2.11, Mono, Xvfb, xauth and Pillow. "
        "The runner mutes audio, checks normal clock speed and isolates each instance. The public "
        "receipt includes the warning counts. Keep all captures and media outside the repository.", "",
        "```sh",
        "python -B tools/parity/linux_x1_light.py \"$OUT\" --capture --emulator \"$EMUHAWK\" \\",
        "  --private-recipes \"$RECIPES\" --rom \"$X1_ROM\"",
        "python -B tools/parity/linux_x1_light.py \"$OUT\" --repeat \"$OTHER_OUT\"",
        "python -B tools/parity/linux_x1_light.py \"$OUT\" --markdown",
        "```", "",
        "The independent series produced identical copies of 850 PNGs, 448 memory blocks and "
        "33 CSVs, including the extra observer's CPU visits. APURAM is compared only by its in-core hash.",
    ]
    return "\n".join(lines) + "\n"


if __name__ == "__main__":
    series.main("X1", TRIALS, analyze, guide)
