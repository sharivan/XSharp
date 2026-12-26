"""Recheck X1 water and Hotarion on Snes9x after validating the cold stage jobs."""
from hashlib import sha256

import linux_probe_series as series
from linux_probe_series import Trial, digest, require, u16
import linux_x1_light as light
import linux_x1_pools as pools
from linux_x2_water import tile_pixel


TRIALS = {
    "route-water": Trial("fcfd3f18be52ec6b968db2f50f7a46be49e43328ba711d72b2febe1b3f5a75bf",
        pilot_hash="2C9409A1EDF87CB4310ACB1AEED4DDD29A3B7A41DB9168481CEC36CB297D1DB6", snes9x=True),
    "water-normal": Trial("431b3e301d6ce9d3b7694e2972df243d1ef36a7ca37775236ee221c592169925", "route-water", 990, snes9x=True),
    "water-bg12obj": Trial("6d01ce0283e3b1b5e9dd1587d49c73b3d99c366c6b0bdc3688e8a313c7107d88", "route-water", 990, snes9x=True),
    "water-bg123": Trial("e1f82f6f1bb755db0933779eaa5fe52f641d81b19fb2b7fe22eef8b7a0d73f39", "route-water", 990, snes9x=True),
    "water-obj": Trial("662ac1f15259d1661fd6bc9434e0014126c7d85236f062ac68bfc3f34d789e04", "route-water", 990, snes9x=True),
    "water-bg1": Trial("b5c32e461a33a6fc5d26b8524badf98345626d1ef346a3c6a18607426aa8c5ba", "route-water", 990, snes9x=True),
    "water-bg2": Trial("85543addc2a689fdb8961eca8f2005e319124d07abba3752a2666a57e7a6245c", "route-water", 990, snes9x=True),
    "water-bg3": Trial("2b388a1bf8426546a0b16fa586cec194c645fc8c51176ecf4dfbf60cbb1f2288", "route-water", 990, snes9x=True),
    "water-empty": Trial("c10cd690e522da60be2f57d853731ab276334515901b5e364b352cacd691f53b", "route-water", 990, snes9x=True),
    "route-lamp": Trial("1a5d1901f47024bceb6ddb58dfc6445350307620cfaf88dc0159dbe813334951",
        pilot_hash="E818579214FE438E488918B822D6FCDAB5415EB22FF4057F3AD0A2D5069D786A", snes9x=True),
    "lamp-normal": Trial("1185c8009e17e1b6d02c9abc84470ede664b0d4a5ffc91edcb67fca35ed9826a", "route-lamp", 2550, snes9x=True),
    "lamp-bg123": Trial("114b71e1e27d00bf1467719a6251ce7718633d0796e5855bd53a0fb56be31edb", "route-lamp", 2550, snes9x=True),
    "lamp-obj": Trial("3740a10e5cbfc0138bb03a869ebd3324851994a8ebd5e85d369d621e0443b53a", "route-lamp", 2550, snes9x=True),
    "lamp-bg1": Trial("7609d5f49e5940d5b7d5bc5ab88cb9a1eab86f812fa228bba6ec1b119035c84e", "route-lamp", 2550, snes9x=True),
    "lamp-bg2": Trial("616cf0b0b766ea2836933cc9fe3d31dc23077e95288346b0d31b7cbea3a06781", "route-lamp", 2550, snes9x=True),
    "lamp-bg3": Trial("e53264a2f865db677c61430ce4ed2a90746fa55a3d79de476de504ab5089a53e", "route-lamp", 2550, snes9x=True),
    "lamp-empty": Trial("22fdc7ed14ba58815db3cd15036c22f9407155271665edad8c6f44fb8a50ac5d", "route-lamp", 2550, snes9x=True),
    "water-prior": Trial("7e1ca98b05ed0e44a3cb4783bdade5b271d4b59b525e31af70446bcb868d8574", "route-water", 990, snes9x=True),
    "lamp-prior": Trial("630d859bf0120c72c3fe63b73e91d1dc14bbd84d06cdbc9d38951bf51a3c4248", "route-lamp", 2550, snes9x=True),
    "delayed-normal": Trial("41ee1fce1b216d432a7f6f46300bc7499c06598b186aecd9180ec217cf5dd2f2", "route-water", 990, snes9x=True),
    "delayed-bg2": Trial("7b0defa7e2ca64da5f68b1562b6bda3b700f0dde145481522a242841b02c84d5", "route-water", 990, snes9x=True),
}


SETS = {"water": (1, 935, 1480, 1015, 1228), "lamp": (6, 931, 2920, 2590, 2910)}
VIEWS = ("normal", "bg123", "bg1", "bg2", "bg3", "obj", "empty")
WATER = 128 * 256
SIZE = 224 * 256


def material(rom):
    jobs = light.character_jobs(rom)
    common = pools.native._patterns(rom)
    require(len(common) == 512, "Expected sixteen common characters")
    for stage, resource, count in ((1, "27", 24064), (6, "60", 19456)):
        job = jobs[stage]
        require((job["resource"], job["bytes"]) == (resource, count), "Different stage job")
    return jobs, common


def patterns(v, job, prefix):
    require(len(v) == 65536 and len(prefix) == 512 and v[0x2000:0x2200] == prefix,
            "Different common patterns")
    length = job["bytes"]
    data = v[0x2200:0x2200+length]
    require(len(data) == length and sha256(data).hexdigest().upper() == job["sha256"],
            "Different selected patterns")


def route(tag, folders, controls, records, job):
    stage, before, stop, first, last = SETS[tag]
    cold = folders["route-"+tag]
    trace, gates = pools.stages(cold)
    log = pools.log(cold, stop)
    require(list(trace) == list(range(1, stop+1)) and list(gates) == ["start", "stage", "before"],
            "Incomplete cold route")
    n, entry = gates["stage"]
    m, checkpoint = gates["before"]
    require((n, entry["b1F7A"], entry["b1F81"], m, checkpoint["b1F7A"]) == (909, 0, 0, before, stage)
            and all((trace[t]["b1F7A"], trace[t]["b1F81"], trace[t]["b1F88"]) == (stage, 0, 0)
                    for t in range(before, last+1)), "Stage, variant or checkpoint changed")
    timing = pools.validate_job(log, stage, before)
    require(timing["resource"] == job["resource"] and timing["bytes"] == job["bytes"], "Job disagreement")
    timing.update(job)
    require(len({digest(p/"stage.csv") for p in controls.values()}) == 1
            and len({digest(p/"receipt.txt") for p in controls.values()}) == 1, "Layer time drift")
    start = TRIALS[tag+"-normal"].seed
    for folder, end in ((controls["normal"], last), (folders[tag+"-prior"], first+1)):
        samples, other = pools.stages(folder)
        require(not pools.log(folder, end) and not other and list(samples) == list(range(start+1, end+1))
                and all(r == trace[i] for i, r in samples.items()), "Restored state differs from cold start")
    overlap = [1015, 1050, 1080, 1150, 1209] if stage == 1 else [2700, 2718, 2800, 2900]
    for i in overlap:
        require([r for r in log if r[:2] == ["sample", str(i)]] == [["sample", str(i), records[i]["WRAM"]]]
                and digest(cold/f"native-{i}.png") == digest(controls["normal"]/f"native-{i}.png"),
                f"Cold image or WRAM changed at {i}")
    return trace, dict(restore=start, matchedStateRows=last-start, commonSamples=overlap,
                       job=timing, stageSha256=digest(controls["normal"]/"stage.csv"),
                       logSha256=digest(cold/"receipt.txt"))


def observe(folder, n, row, job, common, state=None):
    parts = series.memory(folder, n, row, pools.DOMAINS)
    w, v = parts["WRAM"], parts["VRAM"]
    if state is not None:
        for key, value in state.items():
            addr = int(key[1:], 16)
            require((w[addr] if key.startswith("b") else u16(w, addr)) == value, f"Wrong {key} at {n}")
    expected = (w[0x1F7A], u16(w, 0xBAD), u16(w, 0xBB0), u16(w, 0x1E4D), u16(w, 0x1E50),
                u16(w, 0x1E8D), u16(w, 0x1E90), w[0xCA], w[0xC0])
    require(tuple(int(row[k]) for k in pools.FIELDS[2:]) == expected, f"Bad sample fields at {n}")
    patterns(v, job, common)
    return w, v


def lead(tag, folders, records, trace, job, common):
    normal = folders[tag+"-normal"]
    pilot = folders[tag+"-prior"]
    first = SETS[tag][3]
    rows = series.records(pilot, pools.FIELDS, list(range(first-1, first+2)), pools.DOMAINS)
    for n in (first, first+1):
        require(rows[n] == records[n] and digest(pilot/f"native-{n}.png") == digest(normal/f"native-{n}.png"),
                "Short control failed to overlap the regular trial")
    for n in rows:
        w, _ = observe(pilot, n, rows[n], job, common, trace[n])
        if n == first-1:
            prior = w
    return prior


def scale(value, inidisp):
    """Snes9x intensity lookup per five-bit component before color math."""
    require(inidisp in range(16) or inidisp == 128, "Unexpected brightness")
    return sum((((value >> s & 31)*(inidisp & 15)+7)//15) << s for s in (0, 5, 10))


def water_table(w, prev):
    """Test the active channel-5 table, independently from any scanline attribution."""
    require(w[0xC3] == 32 and w[0xAAF:0xAB6] == bytes.fromhex("01 42 10 E6 0A 00 7F")
            and w[0xAE6:0xB1B] == prev[0xB36:0xB6B], "Channel 5 publication")
    table = w[0xAE6:0xB1B]
    counts = table[:22:3]
    require(counts == bytes((112, 57, 144, 144, 144, 135, 1, 0)), "Water HDMA lengths")
    start = u16(table, 7)
    require(start in (0xDA1A, 0xDA3E)
            and [u16(table, k) for k in range(1, 22, 3)] == [start+34]*2+[start]*4+[start+34],
            "Water HDMA sources")
    buf = 65536 + start
    require(w[buf:buf+36] == prev[buf:buf+36], "The published wave was overwritten")
    values = [u16(w, buf+2*j) for j in range(18)]
    require(values[-1] == u16(prev, 0x1E90) and set(values[:-1]) == set(range(values[-1], values[-1]+4)),
            "Water wave or base")
    return start, values


def wave_lines(values):
    """VOFS writes for the 224 displayed lines assuming normal HDMA startup."""
    return [values[-1]]*169 + values[:16]*3 + values[:7]


def differences(one, other):
    return sum(a != b for a, b in zip(one, other, strict=True))


def source_grids(v, scroll, limit):
    return tuple(pools.plane(v, layer, offsets, limit) for layer, offsets in enumerate(scroll, 1))


def uniform_rows(values):
    return next((k//256 for k, pixel in enumerate(values) if pixel), len(values)//256)


def front(first, second, p1, p2):
    if not first:
        return 2 if second else 0
    return 2 if second and p2 and not p1 else 1


def water_control(w, v, n):
    if n < 1019:
        require(u16(w, 0x302) == 0x412B and w[0xCA] == 0, "Premature water state")
    else:
        require(u16(w, 0x302) == 0x5565 and u16(w, 0xBE) == 111
                and tuple(w[i] for i in (0xC0, 0xC1, 0xC9, 0xCA)) == (23, 19, 2, 127),
                "Different water controls")
    if n < 1020:
        require(u16(v, 0x1780) == 0 and not w[0xC3], "Premature tile or scroll publication")
    else:
        require(v[0x1780:0x2000] == b"\x02\x20"*1088
                and all(tile_pixel(v, 0, 2, x, y, 2) == 1 for x in range(8) for y in range(8)),
                "Water fill is not solid index 1")


def waves(w, prev, v, mask):
    start, samples = water_table(w, prev)
    lines = wave_lines(samples)
    require(len(lines) == 224, "Wrong row total")
    x, y = pools.offsets(prev)[1]
    require((x, y) == (8, 591), "Unexpected observation camera")
    # Compare only the rows whose vertical read position changes.
    for i, delta in enumerate(lines):
        if delta == y:
            continue
        t = delta+i+1
        for u in range(256):
            _, word = series.descriptor(v, 2, x+u, t)
            require(series.lookup(v, word, x+u, t) == mask[i*256+u], "Distinguishable wave texel")
    return dict(buffer=f"{start:04X}", base=y, differentOffsets=sum(z != y for z in lines))


def water(n, w, prev, v, pix, grids):
    water_control(w, v, n)
    fg, bg = pix["bg1"], pix["bg2"]
    (a, pa, _), (b, pb, _) = grids
    fade = prev[0xB3]
    colors = [scale(p, fade) for p in pools.palette(prev)]
    wet = n >= 1020
    blank = 14 if n == 1020 else 0
    clear = [0]*(256*blank) + [colors[0]]*(SIZE-256*blank)
    require(pix["empty"] == clear, f"Water backdrop at {n}")
    require(pix["bg3"] == (clear[:WATER] + [colors[1]]*(SIZE-WATER) if wet else clear),
            f"Water fill at {n}")
    correct = [colors[k] for k in a]
    require(fg == [0]*(256*blank)+correct[blank*256:], f"BG1 at {n}")
    expected = [colors[k] for k in b]
    misses = differences(expected[256*blank:], bg[256*blank:])
    require(misses == (30563 if n == 1020 else 0), f"Unexpected BG2 profile at {n}")
    wave = waves(w, prev, v, b) if wet else None
    normal, ground, source, obj = (pix[k] for k in ("normal", "bg123", "bg12obj", "obj"))
    lower = [fg[t] if front(a[t], b[t], pa[t], pb[t]) == 1 else bg[t] for t in range(SIZE)]
    # On 1020 use the measured BG2 plane. Its row addressing is unresolved.
    if wet:
        require(not any(i == j == 0 for i, j in zip(a[WATER:], b[WATER:])), f"Raw backdrop at {n}")
        blended = {p: pools.snes9x_half(p, colors[1]) for p in set(source[WATER:]+lower[WATER:])}
        for prepared, observed in ((source, normal), (lower, ground)):
            require(prepared[:WATER] == observed[:WATER]
                    and [blended[p] for p in prepared[WATER:]] == observed[WATER:],
                    f"Water blend at {n}")
    else:
        require(source == normal and ground == lower, f"Early color math at {n}")
    visible = [k for k, pair in enumerate(zip(normal, ground)) if pair[0] != pair[1]]
    require(all(obj[k] == source[k] for k in visible), f"Isolated object color at {n}")
    changed = [k for k in range(WATER, SIZE) if normal[k] != source[k]]
    require(not changed if not wet else bool(changed) and changed[0]//256 == 128,
            f"First row affected by BG3 at {n}")
    return dict(displayLevel=fade, nextLevel=w[0xB3], entry1=u16(w, 0x302),
                isolatedColor=colors[1] if wet else None, descriptor=u16(v, 0x1780),
                blackRows=uniform_rows(clear), changed=len(changed), bg2Mismatch=misses,
                wave=wave, slotPhase=u16(w, 0x1954) if n >= 1019 else None,
                divider=u16(w, 0x195C) if n >= 1019 else None,
                visibleObj=len(visible), underwaterObj=sum(k >= WATER for k in visible))


def published_window(w, prev):
    """Use the selectors at NMI and the previous contents of the selected bank."""
    mask = w[0xC3]
    if not mask:
        return light.ranges(w, 0), 0
    require(w[0xAD2:0xAE6] == prev[0xB22:0xB36], "Window list was not published from staging")
    visible = bytearray(prev)
    visible[0xC3] = mask
    visible[0xAD2:0xAE6] = prev[0xB22:0xB36]
    spans = light.ranges(visible, mask)
    late = light.ranges(w, mask)
    changed = sum((left <= x <= right) != (a <= x <= b)
                  for (left, right), (a, b) in zip(spans, late)
                  if (left, right) != (a, b) for x in range(256))
    return spans, changed


def lamp(n, w, prev, pix, grids):
    bg1, bg2, background, empty, obj, normal = (pix[k] for k in ("bg1", "bg2", "bg123", "empty", "obj", "normal"))
    require(pix["bg3"] == empty and w[0xB3] == 15 and w[0xC0:0xC2] == bytes((23, 0))
            and w[0xCA] == 0xAF and prev[0xCB] == prev[0xCC] == prev[0xCD] <= 22,
            f"Unexpected lamp mode at {n}")
    palette = pools.palette(prev)
    require(palette[0] == 0x0C40, "Unexpected lamp backdrop")
    shade = prev[0xCB]
    mask = w[0xC3]
    spans, rewritten = published_window(w, prev)
    (a, pa, _), (b, pb, _) = grids
    dim = [light.subtract(p, shade) for p in palette]
    counts = [0, 0, 0]
    lit = [0, 0, 0]
    sprites = [0, 0]
    for k, (i, j) in enumerate(zip(a, b)):
        left, right = spans[k >> 8]
        on = left <= (k & 255) <= right
        pal = palette if on else dim
        layer = front(i, j, pa[k], pb[k])
        if (empty[k] != pal[0] or bg1[k] != pal[i] or bg2[k] != pal[j]
                or background[k] != pal[(0, i, j)[layer]]):
            raise ValueError(f"Window or priority differs at {n}, ({k & 255},{k >> 8})")
        counts[layer] += 1
        lit[layer] += on
        if normal[k] != background[k]:
            require(normal[k] == obj[k], f"Different isolated object at {n}")
            sprites[on] += 1
    actor = 0x0EA8
    active = None
    if w[actor] and w[actor+10] == 0x37:
        active = dict(x=u16(w, actor+5)-u16(w, 0x1E4D), y=u16(w, actor+8)-u16(w, 0x1E50),
                      step=w[actor+2], group=w[actor+22], frameByte=w[actor+23],
                      buffer=w[actor+43], owns=w[actor+45])
    return dict(actor=active, subtract=shade, nextSubtract=w[0xCB], mask=mask,
                stagedCgwsel=w[0xC9], reservation=w[0x1F2C], protected=sum(lit), sources=counts,
                protectedSources=lit, visibleSprites=sprites, bands=light.intervals(spans),
                overwritten=rewritten,
                leftBuffer=f"{u16(w, 0xAD3):04X}" if mask else None)


def samples(tag, n, pix, grids, previous):
    choices = {
        "water": {1020: ((0, 127), (0, 128)), 1075: ((10, 87), (128, 153)),
                  1209: ((126, 128), (128, 153)), 1214: ((126, 128), (128, 153))},
        "lamp": {2777: ((238, 56), (239, 56)), 2797: ((130, 56), (131, 56)),
                 2800: ((112, 56), (113, 56), (128, 127)), 2819: ((0, 42), (0, 66)),
                 2824: ((12, 18), (0, 20), (14, 64)), 2825: ((12, 18), (0, 20), (14, 64)),
                 2841: ((39, 42), (40, 42)), 2842: ((39, 42),)},
    }
    for x, y in choices[tag].get(n, ()):
        k = 256*y + x
        values = {key: p[k] for key, p in pix.items()}
        indices = [g[0][k] for g in grids]
        colors = pools.palette(previous)
        yield dict(frame=n, screen=[x, y], indices=indices, priorColors=[colors[i] for i in indices],
                   actual=values)


def delayed(folders, job, common):
    """Disable $0AAF for one update and restore it before the next one."""
    seq = list(range(1018, 1025))
    controls, rows = series.layers(folders, "delayed", ("normal", "bg2"), pools.FIELDS, seq, pools.DOMAINS)
    require(len({digest(p/"stage.csv") for p in controls.values()}) == 1
            and all(not pools.log(p, seq[-1]) for p in controls.values()), "Different delayed trials")
    records, other = pools.stages(controls["normal"])
    require(not other and list(records) == list(range(TRIALS["delayed-normal"].seed+1, seq[-1]+1)),
            "Missing updates in delay control")
    regular = {key: folders["water-"+key] for key in controls}
    baseline = series.records(regular["normal"], pools.FIELDS, list(range(1015, 1229)), pools.DOMAINS)
    both = {**controls, **{"original-"+k: p for k, p in regular.items()}}
    hashes = {k: sha256() for k in both}
    results = []
    previous = None
    for n in seq:
        w, v = observe(controls["normal"], n, rows[n], job, common, records[n])
        base, raw = observe(regular["normal"], n, baseline[n], job, common)
        require(v == raw and all(rows[n][k] == baseline[n][k] for k in pools.FIELDS),
                "Different tile memory or tracked player, camera or controls")
        changes = [i for i, values in enumerate(zip(w, base)) if values[0] != values[1]]
        pix = series.colors(both, n, hashes)
        counts = {k: differences(pix[k], pix["original-"+k]) for k in controls}
        if n == 1020:
            require(changes == [0xC3, 0xAAF, *range(0xAE6, 0xAFB)] and not w[0xC3] and not w[0xAAF]
                    and (base[0xC3], base[0xAAF]) == (32, 1), "Unexpected HDMA intervention")
            require(counts == {"normal": 15561, "bg2": 31331} and uniform_rows(pix["normal"]) == 11,
                    "Blank interval or isolated plane changed")
            palette = [scale(q, previous[0xB3]) for q in pools.palette(previous)]
            source = series.grid(v, 2, pools.offsets(previous)[1])
            require(pix["bg2"] == [0]*2816 + [palette[q] for q in source[2816:]],
                    "Unresolved row in the delayed plane")
        else:
            require(not any(counts.values()) and changes == ([0x02FD] if n == 1022 else []),
                    f"Unexpected control drift at {n}")
        results.append(dict(frame=n, changed=counts, wramOffsets=[f"{i:04X}" for i in changes],
                            delayedMask=w[0xC3], originalMask=base[0xC3]))
        previous = w
    return dict(frames=results, **series.summary(controls, hashes, rows))


def scene(tag, folders, rom, job, common):
    import native_x1_water_scroll as scroll
    import native_x1_lamp_timing as lamp_cpu

    stage, _, _, first, last = SETS[tag]
    views = VIEWS + (("bg12obj",) if tag == "water" else ())
    controls, records = series.layers(folders, tag, views, pools.FIELDS, list(range(first, last+1)), pools.DOMAINS)
    trace, meta = route(tag, folders, controls, records, job)
    previous = lead(tag, folders, records, trace, job, common)
    hashes = {k: sha256() for k in controls}
    frames, probes = [], []
    max_tile = [0, 0]
    p = None
    for n, row in records.items():
        w, v = observe(controls["normal"], n, row, job, common, trace[n])
        grids = source_grids(v, pools.offsets(previous), 512+job["bytes"])
        max_tile = [max(old, g[2]) for old, g in zip(max_tile, grids)]
        pix = series.colors(controls, n, hashes)
        data = dict(frame=n, lag=int(row["lag"]), logic=w[0xB9C], camera=pools.offsets(previous),
                    player=[u16(w, 0xBAD), u16(w, 0xBB0), w[0xBAA], w[0xBAB]])
        if tag == "water":
            if n == 1019:
                p = scroll.seed(rom, previous)
            if p is not None:
                scroll.update(p)
                scroll.check(p, w)
            data.update(water(n, w, previous, v, pix, grids))
        else:
            data.update(lamp(n, w, previous, pix, grids))
            if n == 2766:
                lamp_cpu.verify_seed(w)
                p = lamp_cpu.seed(rom)
            elif p is not None:
                require(lamp_cpu.publish(p) == w[0xC3], "HDMA enable disagrees with WRAM")
                if p.byte(lamp_cpu.BODY):
                    data["cpu"] = lamp_cpu.visit(p)
                    lamp_cpu.check(p, w)
                else:
                    require(n == 2842 and not w[lamp_cpu.BODY], "Unexpected light release")
                    p = None
        frames.append(data)
        probes.extend(samples(tag, n, pix, grids, previous))
        previous = w
    return dict(route=meta, highestTile=max_tile, frames=frames, probes=probes,
                **series.summary(controls, hashes, records))


def analyze(folders):
    proof = series.provenance(folders, "X1", TRIALS)
    rom = (folders["route-water"]/"source.sfc").read_bytes()
    jobs, common = material(rom)
    return dict(provenance=proof, commonSha256=sha256(common).hexdigest().upper(),
                units=dict(camera="preceding BG1 and BG2 integral scroll in pixels",
                           player="X, Y, action, step after advance", bands="y0, y1, x0, x1 inclusive",
                           colors="RGB5 with red in low bits", visibleSprites="outside, inside window",
                           sources="backdrop, BG1, BG2, with OBJ disabled"),
                delayed=delayed(folders, jobs[1], common),
                water=scene("water", folders, rom, jobs[1], common),
                lamp=scene("lamp", folders, rom, jobs[6], common))



def guide(report):
    """Summarize the observations. Keep the full per-advance table in JSON."""
    water, lamp = report["water"], report["lamp"]
    wet = [f for f in water["frames"] if f["wave"]]
    active = [f for f in lamp["frames"] if f["protected"]]
    cpu = [f for f in lamp["frames"] if "cpu" in f]
    twice, = [f for f in cpu if f["cpu"]["second"]]
    delayed_frame, = [f for f in report["delayed"]["frames"] if f["changed"]["normal"]]
    scenes = (water, lamp)
    count = sum(len(s["frames"]) for s in scenes)
    rows = []
    for s in scenes:
        r = s["route"]
        job = r["job"]
        rows.append(f'| {job["stage"]:02} | `{job["resource"]}` | {job["bytes"]:,} | {job["complete"]} | '
                    f'{job["checkpointWrite"]} | {r["restore"]} | {r["matchedStateRows"]} | '
                    f'{s["frames"][0]["frame"]}–{s["frames"][-1]["frame"]} |')
    table = "\n".join(rows)
    return f"""# X1 water and Hotarion with the selected stage characters

On stage 01 the first visible water blend is at advance {wet[0]["frame"]}, row 128. In the stage 06 light test, the light survives one image after Hotarion releases its slot. Reading the late contents of a reused buffer displaces {twice["overwritten"]:,} positions on advance {twice["frame"]}.

## Reproduction

X1 USA 1.0 SHA-1 `{report["provenance"]["romSha1"]}`. BizHawk 2.11 Linux, Snes9x, Lua, muted Xvfb, normal speed with clock throttle and no frame skipping. [Per-advance measurements](linux-x1-glow.json) and [validator](../../../tools/parity/linux_x1_glow.py) use 256 × 224 RGB5 pixels with red in the low bits. Coordinates start at zero. Advances count from power on.

The [older controls](linux-x1-light.md#scope-correction) still had introduction job `$1B`. Those runs also used a different core. Use the current stage jobs for stage-specific graphics. The paired experiments do not isolate which difference comes from core selection alone.

Both cold routes write the stage to WRAM `$1F7A` at 909, after the clear and before [stage selection](../../../tools/parity/test_x1_stage_pattern_window.py) at `$80:9952`. Resource lists at `$86:F5FD` and `$86:F61B` yield the following `$98` observations from 916. Checkpoint and variant remain zero.

| Stage | Job | Bytes | Worker complete | Checkpoint gate | Restore | Matching state rows | Images |
| --- | --- | ---: | ---: | ---: | ---: | ---: | --- |
{table}

On each observation and its lead-in, check 512 common bytes at VRAM byte `$2000` and the complete selected job at `$2200`. Check both tile planes including partial columns against the resulting character bounds. Compare restored state fields against the cold routes on all {sum(s["route"]["matchedStateRows"] for s in scenes)} rows. Cold WRAM and PNG comparisons cover {sum(len(s["route"]["commonSamples"]) for s in scenes)} common samples. Two short controls supply the preceding state and overlap the first two images.

Two runs of the {len(TRIALS)} recipes matched on 40 CSV files, 3,997 PNGs, 1,096 memory dumps and 21 receipts. The two main windows cover {count} advances and {count*SIZE:,} output pixels. Every layer control has the same WRAM and VRAM digests as its normal route. Prior color, brightness and scroll come from the preceding WRAM observation. Tile memory comes from the current VRAM observation. Comparisons use background and sprite toggles, with no direct CGRAM or OAM dump on this core.

## Water in stage 01

Advance 1018 leaves forced blank in the previous display state. On 1019 the display level is 2. WRAM `$0302` becomes `$5565`, BG3 Y is 111 and `$C0/$C1/$C9/$CA` contain `17/13/02/7F` hex. VRAM at byte `$1780` is still zero. On 1020 the next 1,088 words from there are `$2002`. Character 2 supplies solid index 1. The first changed row is five advances later than in the mixed-stage test.

Compare the normal image with the same view without BG3. Rows 0–127 agree throughout. All {sum(f["changed"] for f in wet):,} positions below them change across {len(wet)} advances. They match the half sum with the isolated BG3 color. Apply `(component × level + 7) // 15` to each five-bit component **before** mixing. Full intensity begins on {next(f["frame"] for f in wet if f["displayLevel"] == 15)}. See the upstream [brightness table](https://github.com/TASEmulators/snes9x/blob/21c7dbbab335e6d1c6622c4d909126ab6231531d/globals.cpp#L86-L120), [palette conversion](https://github.com/TASEmulators/snes9x/blob/21c7dbbab335e6d1c6622c4d909126ab6231531d/ppu.cpp#L188-L205) and [green rounding check](linux-x1-pools.md#snes9x-green-conversion).

Removing OBJ changes {sum(f["underwaterObj"] for f in wet):,} underwater positions across {sum(bool(f["underwaterObj"]) for f in wet)} advances starting at {next(f["frame"] for f in wet if f["underwaterObj"])}. At (126,128) on 1209 the sprite contributes `$6318` and the result is `$5A2E`. On 1214 that pair becomes `$4631` and `$4DCB`. At (128,153) on 1214 the isolated sprite is `$7FFF`, yet the result is `$28A6` with or without OBJ. The full-color backdrop band of the older test is absent. All of these counts use distinguishable colors. Equal colors can conceal overlap.

### Controller and first HDMA transfer

The [CPU probe](../../../tools/parity/native_x1_water_scroll.py) starts with the measured pool, channel inputs and BG2 Y from 1018. With DB `$86`, D `$1948` and eight-bit accumulator and indices it executes `$80:F50E` into `$82:F7C1` for type 1 ID `$27`. Across {len(wet)+1} calls ending at 1228 the 32-byte slot, seven-byte channel at `$0AAF`, 53 staging bytes at `$0B36` and two 36-byte buffers at `$7F:DA1A` and `$7F:DA3E` match on every update without reseeding. See [counter and allocation controls](../../../tools/parity/test_x1_water_scroll.py).

On 1020 the enable mask becomes `$20`. The active list at `$0AE6` agrees with the preceding staged list. Channel 5 writes BG2 VOFS via `$2110`. The first 112 + 57 rows use 591, followed by three groups of 16 and a final seven rows from the wave table. The selected buffer survives each visit unchanged. Offsets span 591–594. The affected positions select identical texels at this camera, so pixels alone cannot prove the wave displacement.

**Open row-addressing question.** On 1020 the first {wet[0]["blackRows"]} rows are black. After excluding them, the isolated BG2 differs from the ordinary scroll prediction at {wet[0]["bg2Mismatch"]:,} pixels. The arithmetic check uses measured BG2 for this image. The other isolated BG2 images agree with the prediction. In a paired control only `$0AAF` is disabled for this visit and restored before 1021. This leaves 11 black rows and every subsequent row agrees with the scroll prediction. It changes {delayed_frame["changed"]["bg2"]:,} isolated BG2 pixels and {delayed_frame["changed"]["normal"]:,} final pixels on 1020. Neither image differs elsewhere in 1018–1024. VRAM and sampled player and camera fields remain equal. At 1022 a single WRAM difference at `$02FD` remains. Raster timing and hardware behavior are open.

## Hotarion in stage 06

The three fixed components at `$CB..CD` rise together from zero to 22 over updates 2685–2728. The first and last visible increments occur at 2686 and 2729. Outside the window, subtract the preceding level from each backdrop and background component with saturation at zero. Inside the inclusive window use the unchanged color. With OBJ removed this accounts for every pixel. Of the positions distinguishable by removing OBJ, {sum(f["visibleSprites"][1] for f in lamp["frames"]):,} fall inside and {sum(f["visibleSprites"][0] for f in lamp["frames"]):,} outside. Their visible color matches isolated OBJ. At (130,56) and (131,56) on 2797, removing the sprite reveals `$0000` and `$394A` respectively. Both have `$229D` with OBJ.

Mask `$C0` protects {sum(f["protected"] for f in active):,} background positions over {len(active)} images at {active[0]["frame"]}–{active[-1]["frame"]}. Read the current active list at `$0AD2` from the previous staging bytes at `$0B22`. Read the selected indirect edges from the **previous** WRAM image. The left base is `$7F:D1FE` or `$7F:D3FC`. The right base is 255 bytes higher.

### Why one update uses the same buffer twice

The [actor study](../native-code/x1/x1-actor-hotarion.md) and [CPU replay](../../../tools/parity/native_x1_lamp_timing.py) start with the observed allocation after 2766. ID `$37` occupies `$0EA8` at (1526,568), the player is at (1377,655) and the camera at (1249,527). The selector at `$86:A651` is `$55`. The facing lookup through `$82:8299` needs `$7F:8355 = $29`. Each visit first runs `$80:83D9` to publish the channel list, then `$80:D546` with DB `$86`, D `$0EA8` and byte registers. The 64-byte slot, channel controls, edge lists, reservation and buffer region agree across all {len(cpu)} visits without state correction.

On visit {twice["frame"]-2766} (advance {twice["frame"]}) relative X reaches {twice["cpu"]["x"]}. The ordinary update at `$87:A4A7` is followed by the outside check at `$87:A4AF` and the release path through `$87:A4B9/$A4BC`. There is one movement and two calls through `$87:A69D`. The left selector starts and ends at `$D1FE`. In the [one-pixel control](../../../tools/parity/test_x1_lamp_timing.py), camera X 1248 keeps relative X at −64 and postpones this update to visit 59.

The visible window covers {twice["protected"]:,} positions at 2824 and 11,008 at 2825. At (12,18) the background changes from `$530E` to `$0040`. At (0,20) it changes in the opposite direction. Reading the rewritten edges too soon produces the only membership discrepancy in the series. At 2841 the reservation and slot are clear while {active[-1]["protected"]} positions remain protected on row 42. Pixels 39 and 40 have `$530E` and `$0040`. At 2842 there is no protected region.

## Limits

The stage selection and one-update delay are deliberate WRAM interventions. Replaying the controllers with measured inputs covers the specified fields. Renderer timing on other cores, real hardware, XSharp output and full-scene equivalence remain unverified. Reproduce with two independent private captures using `linux_x1_glow.py`, compare them with `--repeat` and generate this page with `--markdown`. Keep ROMs, states, routes, images and memory files private.
"""


if __name__ == "__main__":
    series.main("X1", TRIALS, analyze, guide)
