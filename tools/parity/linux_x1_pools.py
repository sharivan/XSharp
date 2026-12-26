"""Check primary X1 USA patterns, priorities and color math on the Snes9x routes."""
from collections import Counter
import csv
from hashlib import sha256
import re

import linux_probe_series as series
from linux_probe_series import Trial, digest, require, u16
from linux_x2_water import half
import native_x1_flooded_pools as native


TRIALS = {
    "route-wet": Trial("5d82fae53babaca1fa2b89308b958c71dcf37a2688ce0c7089a7729ffcc8f5ac",
        pilot_hash="541DA6ED904E0AABBDFD7DC617A95148A5D5499A09C0C86314BBA204121A6539", snes9x=True),
    "wet-normal": Trial("d4158e241d2645ad504ebda0ad90b54c935480b0caf55a5ed04057bd363b8744", "route-wet", 1280, snes9x=True),
    "wet-nofg": Trial("487914acb36b963d6a8ba96697aa466637c5b22ea18fede4e55ab1fb6df8cc64", "route-wet", 1280, snes9x=True),
    "wet-noobj": Trial("2acca87a1713b4c128993774addd3bd4f61f378f3c67f495c461669bb8d6e4ba", "route-wet", 1280, snes9x=True),
    "wet-bg1": Trial("426cf1a3ee60a046a76de9fd4a048a782c448cf6549d913d8ea617a24d5db724", "route-wet", 1280, snes9x=True),
    "wet-bg2": Trial("0a1d61a904104efebf12546d68f540d3d00249b5407aa624cbb33bf74d79685f", "route-wet", 1280, snes9x=True),
    "route-dry": Trial("5000f5642102ae87a3c7727c029bb98e155318ba8f54ef5bba5c0a4e5ca37ab2",
        pilot_hash="49BE902EE8699540C125C5A116CD17700A0F6DBF82022CC1B9B507B916CF059A", snes9x=True),
    "dry-normal": Trial("d4158e241d2645ad504ebda0ad90b54c935480b0caf55a5ed04057bd363b8744", "route-dry", 1280, snes9x=True),
    "dry-nofg": Trial("487914acb36b963d6a8ba96697aa466637c5b22ea18fede4e55ab1fb6df8cc64", "route-dry", 1280, snes9x=True),
    "dry-noobj": Trial("2acca87a1713b4c128993774addd3bd4f61f378f3c67f495c461669bb8d6e4ba", "route-dry", 1280, snes9x=True),
    "dry-bg1": Trial("426cf1a3ee60a046a76de9fd4a048a782c448cf6549d913d8ea617a24d5db724", "route-dry", 1280, snes9x=True),
    "dry-bg2": Trial("0a1d61a904104efebf12546d68f540d3d00249b5407aa624cbb33bf74d79685f", "route-dry", 1280, snes9x=True),
    "route-3": Trial("5d43218aa83e32d0b944f06a0dc66712d5579033011fa71f2c70ff3d15e139ad",
        pilot_hash="9B597C674F9BB762F6BCEF4A92576A3B5984F979A33B01E5BA1B273DA5C5FB8B", snes9x=True),
    "3-normal": Trial("e620fb5b666fd8f1422cead5a51cdb451c4fbb4f7e522b7b24d4e64fa725ba33", "route-3", 1450, snes9x=True),
    "3-nobg2": Trial("712cb5a1d1f3f300389e50747cdf5440130f2679d301714fe156abedcbb95917", "route-3", 1450, snes9x=True),
    "3-nofg": Trial("299874842cc307e428267281fdbf41ad1ac904334bedc4b191b35b77a5dee3f7", "route-3", 1450, snes9x=True),
    "3-noobj": Trial("3af9e6cc9d40227840085891c92c4cfa9e7fc8a0fea46537b4335160655a53a6", "route-3", 1450, snes9x=True),
    "3-bg1": Trial("cac5255b2f6b0af9371192f82e3a433f7c637c086ed651a5f6a3b38c7de54811", "route-3", 1450, snes9x=True),
    "3-bg2": Trial("77a818dd5159c17ac5ecd9e28a792f00952b8cd395333c142adec3ef7df37b93", "route-3", 1450, snes9x=True),
    "route-4": Trial("9985d52b708b6b28d1df156f8d1411bcff7fa46ff49830eb367c3b8685b4118d",
        pilot_hash="7F13439A33DE16E82C0D1FF5376333AC62DE45AE5FF3BAB6DCE64C0FB256E9C6", snes9x=True),
    "4-normal": Trial("12208ebbc01b8233cef35aa6851a5960c154b0aa6a3fb909e419d007b09619cb", "route-4", 1450, snes9x=True),
    "4-nobg2": Trial("8e0b9617b7dc111644b526d387cd47ffc96e8d667905543f8b1ad06602f0a296", "route-4", 1450, snes9x=True),
    "4-nofg": Trial("be010d802d5b9b893623b711bddb4e1836a4490d66a281cac9f8274dab6da64c", "route-4", 1450, snes9x=True),
    "4-noobj": Trial("a9f5775d4b586c90b7cd0a6f81ff5c57fade576f0b162d6f3cc4ad4012210440", "route-4", 1450, snes9x=True),
    "4-bg1": Trial("4f8245d593a959cd98002c2881fa1591d07b2d0d78e391b1b5fb61afae97cdd0", "route-4", 1450, snes9x=True),
    "4-bg2": Trial("148a76eebc71d7345df6bd0ecc4917e67e9d005c6470d0286a1d1170fb753a0b", "route-4", 1450, snes9x=True),
    "wet-obj": Trial("286ca8b0c192e77f34853b1ad1c214709e1c811201f1b26293115e8d8708b31e", "route-wet", 1280, snes9x=True),
    "dry-obj": Trial("286ca8b0c192e77f34853b1ad1c214709e1c811201f1b26293115e8d8708b31e", "route-dry", 1280, snes9x=True),
    "3-obj": Trial("23302cbc100e01d2157a6bfbcb4f0598cf709b7f700b7ff941a6786fd84b5f83", "route-3", 1450, snes9x=True),
    "4-obj": Trial("f44bf27f6dc2fdae6427cb9df4d1378571d60012548d704d690e6e5a32d23b02", "route-4", 1450, snes9x=True),
    "wet-follow": Trial("2636b77466fc9e2f27bc30b9e937397d3a89fea95c70a57df1b2cc306afb969a", "route-wet", 1280, snes9x=True),
    "wet-child": Trial("0829a38a38924169c4bd4ca2a64566bb5c1ddfa0704720c44d82ea865669eb13", "route-wet", 1280, snes9x=True),
    "wet-both": Trial("1e58576f79ca58eff8f4d44d299862334e97189a9f0301de77ec9bb2626406e7", "route-wet", 1280, snes9x=True),
}

DOMAINS = {"WRAM": 131072, "VRAM": 65536}
FIELDS = "frame lag stage playerX playerY cameraX cameraY bg2x bg2y math window".split()
PLANES = ("normal", "nofg", "noobj", "bg1", "bg2")
CASES = ("wet", "dry", "3", "4")
POINTS = {"wet": ((288, 705), (290, 704), (292, 705), (294, 706)),
          "3": ((1568, 768), (1575, 770), (1578, 859)),
          "4": ((2656, 768), (2663, 770), (2700, 824))}


def profile(tag):
    require(tag in CASES, "Unknown sample group")
    if tag in ("wet", "dry"):
        return 2, 0, 92 if tag == "wet" else 0, 1333, 1371
    return 11, int(tag), 0, 1486, 1500


def decoded(rom):
    """Use the CPU jobs independently of the map words and emulator images."""
    jobs = native.jobs.catalogue("X1", rom)
    tiles = native.tiles.catalogue("X1", rom)
    common = native._patterns(rom)
    result = {}
    for stage in (2, 11):
        material, resource = native._characters(rom, stage, jobs, tiles, common)
        require(len(common) == 512 and (resource, len(material)-512) ==
                (("0D", 29696) if stage == 2 else ("94", 7488)), "Changed character job")
        result[stage] = material
    return result


def check_patterns(vram, material):
    """Bound the comparison to the common prefix and the actual transfer length."""
    require(len(vram) == 65536 and vram[0x2000:0x2200] == material[:512]
            and vram[0x2200:0x2000+len(material)] == material[512:], "Wrong character bytes")


def log(folder, stop):
    rows = [s.split() for s in (folder/"receipt.txt").read_text("ascii").splitlines()]
    require(rows[:2] == [["core", "2.11", "Snes9x", "Lua", "5.4"],
                         ["domains", "CARTROM:1572864,VRAM:65536,WRAM:131072,Waterbox", "PageData:6869"]]
            and rows[-1] == ["end", str(stop)], "Different core, memory layout or sample end")
    return rows[2:-1]


def stages(folder):
    text = (folder/"stage.csv").read_text("ascii")
    records = csv.DictReader(text.splitlines())
    fields = records.fieldnames
    require(fields and fields[:2] == ["frame", "site"] and len(fields) == len(set(fields))
            and all(re.fullmatch("[bw][0-9A-F]{4}", key) for key in fields[2:]), "Invalid state header")
    trace, gates = {}, {}
    for row in records:
        i = int(row["frame"])
        key = row["site"]
        values = {name: int(row[name]) for name in fields[2:]}
        if key == "state":
            require(i not in trace, "Duplicate state")
            trace[i] = values
        else:
            require(key in ("stage", "before", "start") and key not in gates, "Unexpected state gate")
            gates[key] = (i, values)
    return trace, gates


def validate_job(rows, stage, before):
    """Read $98 and the resource counters around the stage latch."""
    load = [tuple(map(int, r[1:])) for r in rows if r[0] == "load"]
    require([r[0] for r in load] == list(range(905, 1021)) and all(len(r) == 9 for r in load),
            "Incomplete worker log")
    states = {n: values for n, *values in load}
    jobs = {1: (0x27, 24064), 2: (0x0D, 29696), 6: (0x60, 19456), 11: (0x94, 7488)}
    require(stage in jobs, "Unreviewed stage worker")
    resource, size = jobs[stage]
    require(states[908][:3] == [0, 2, 0] and states[909][:3] == [stage, 2, 22]
            and all(states[i][0] == stage for i in range(909, 1021)), "Stage latch")
    require(states[916][3:5] == [resource, 1] and states[before-1][3:5] == [resource, 0]
            and states[before-1][6:] == [size, 0] and states[before][:4] == [stage, 4, 0, resource]
            and all(states[i][3] == resource for i in range(916, before+1)), "Worker or timing")
    return dict(first=916, stage=stage, checkpointWrite=before, resource=f"{resource:02X}",
                bytes=size, byteAddress=0x2200, complete=before-1)


def route(tag, folders, controls, frames, material):
    stage, cp, wet, first, last = profile(tag)
    root = folders["route-"+tag]
    stop = 1480 if stage == 2 else 1500
    rows = log(root, stop)
    states, gates = stages(root)
    require(list(states) == list(range(1, stop+1)) and list(gates) == ["start", "stage", "before"],
            "Missing cold-start advances")
    selected, initial = gates["stage"]
    before, ready = gates["before"]
    require((selected, initial["b1F7A"], initial["b1F81"]) == (909, 0, 0)
            and (before, ready["b1F7A"], ready["b1F81"], ready["b1F88"]) ==
            (939 if stage == 2 else 922, stage, 0, 0), "Selection order")
    job = validate_job(rows, stage, before)
    job["sha256"] = sha256(material[512:]).hexdigest().upper()
    require(all((states[i]["b1F7A"], states[i]["b1F81"], states[i]["b1F88"]) == (stage, cp, wet)
                for i in range(before, last+1)), "Wrong checkpoint or variant")
    start = TRIALS[tag+"-normal"].seed
    require(len({digest(p/"stage.csv") for p in controls.values()}) == 1 and
            len({digest(p/"receipt.txt") for p in controls.values()}) == 1, "Different layer schedules")
    local, extra = stages(controls["normal"])
    require(not log(controls["normal"], last) and not extra and list(local) == list(range(start+1, last+1))
            and all(row == states[n] for n, row in local.items()), "State reload drift")
    at = 1360 if stage == 2 else 1500
    require([s for s in rows if s[:2] == ["sample", str(at)]] == [["sample", str(at), frames[at]["WRAM"]]]
            and digest(root/f"native-{at}.png") == digest(controls["normal"]/f"native-{at}.png"),
            "Cold route differs from the restored sample")
    return states, dict(job=job, checkpoint=cp, variant=wet, start=start, matches=len(local),
                        commonSample=at, stageSha256=digest(controls["normal"]/"stage.csv"),
                        logSha256=digest(root/"receipt.txt"))


def snes9x_half(a, b):
    """The Linux Snes9x build duplicates green bit 4 into bit 0 of its six-bit green."""
    green = 0x20 if a & b & 0x200 and (a ^ b) & 0x20 else 0
    return half(a, b) + green


def verify_memory(w, v, row, state, material):
    for key, value in state.items():
        addr = int(key[1:], 16)
        require((w[addr] if key[0] == "b" else u16(w, addr)) == value, f"Incorrect {key}")
    values = (w[0x1F7A], u16(w, 0xBAD), u16(w, 0xBB0), u16(w, 0x1E4D), u16(w, 0x1E50),
              u16(w, 0x1E8D), u16(w, 0x1E90), w[0xCA], w[0xC0])
    require(tuple(int(row[key]) for key in FIELDS[2:]) == values, "Observation and WRAM disagree")
    check_patterns(v, material)


def offsets(w):
    return [(u16(w, a), u16(w, a+3)) for a in (0x1E4D, 0x1E8D)]


def palette(w):
    return [u16(w, 0x300+2*i) & 32767 for i in range(256)]


def plane(v, layer, scroll, limit):
    """Check every referenced character, including the partially visible columns."""
    ox, oy = scroll
    flags, highest = bytearray(), 0
    for sy in range(224):
        priority = bytearray()
        for sx in range(-(ox & 7), 256, 8):
            _, word = series.descriptor(v, layer, ox+sx, oy+sy+1)
            highest = max(highest, word & 1023)
            priority.extend(bytes([int(bool(word & 0x2000))])*8)
        flags.extend(priority[ox & 7:(ox & 7)+256])
    require(len(flags) == 256*224 and (highest+1)*32 <= limit, "Tile exceeds verified transfer")
    return series.grid(v, layer, scroll), flags, highest



def background(stage, f, b, pf, pb, pal):
    """Two opaque tiles can mix only in the sampled fortress region."""
    if not f:
        return pal[b], False
    if stage == 11 and b and pb and not pf:
        return snes9x_half(pal[f], pal[b]), True
    return pal[f], False


def sample_points(tag, n, v, pal, scroll, pix, masks):
    focus = 1351 if tag in ("wet", "dry") else 1500
    if n != focus:
        return []
    pins = POINTS["wet" if tag == "dry" else tag]
    result = []
    for x, y in pins:
        sx, sy = x-scroll[0][0], y-scroll[0][1]-1
        require(0 <= sx < 256 and 0 <= sy < 224, "World point outside display")
        index = sy*256+sx
        texels = []
        for j, (ox, oy) in enumerate(scroll, 1):
            address, word = series.descriptor(v, j, sx+ox, sy+oy+1)
            slot = series.lookup(v, word, sx+ox, sy+oy+1)
            require(slot == masks[j-1][0][index], "Unexpected tile coordinate")
            texels.append(dict(vram=f"{address:04X}", word=f"{word:04X}",
                               slot=f"{slot:02X}", color=f"{pal[slot]:04X}"))
        result.append(dict(world=[x, y], screen=[sx, sy], texels=texels,
                           views={k: f"{p[index]:04X}" for k, p in pix.items()}))
    return result


def effect(w):
    p = 0x1948
    children = [i for i in range(0x1928, 0x1D08, 32) if w[i] and w[i+10] == 12]
    return dict(status=w[p], kind=w[p+10], mode=w[p+2], latch=w[p+3],
                x=u16(w, p+5), y=u16(w, p+8), children=len(children))


def measure(stage, pix, masks, pal):
    """Check all pixels before classifying the object-only differences."""
    (fg, pf, _), (bg, pb, _) = masks
    a, b = pix["bg1"], pix["bg2"]
    alone, normal, obj = pix["noobj"], pix["normal"], pix["obj"]
    behind = pix["nofg"]
    lower = pix.get("nobg2")
    count = Counter()
    for i, (f, g) in enumerate(zip(fg, bg)):
        if pal[f] != a[i] or pal[g] != b[i]:
            raise ValueError(f"Wrong source texel at {i % 256},{i // 256}")
        expected, mixing = background(stage, f, g, pf[i], pb[i], pal)
        if expected != alone[i]:
            raise ValueError(f"Unexpected background composition at {i % 256},{i // 256}")
        if mixing:
            count["mixedTerrain"] += 1
            count["greenCarry"] += expected != half(pal[f], pal[g])
        if behind[i] != normal[i]:
            count["dependsOnBG1"] += 1
        if lower is not None and lower[i] != normal[i]:
            count["dependsOnBG2"] += 1
        if alone[i] == normal[i]:
            if obj[i] != pal[0] and obj[i] != normal[i]:
                count["objHidden"] += 1
            continue
        count["dependsOnOBJ"] += 1
        if obj[i] == normal[i]:
            count["objDirect"] += 1
        elif stage == 11 and g and pb[i] and obj[i] == lower[i] and normal[i] == snes9x_half(obj[i], pal[g]):
            count["objMixed"] += 1
            count["objGreenCarry"] += normal[i] != half(obj[i], pal[g])
        else:
            raise ValueError(f"Unexpected object output at {i % 256},{i // 256}")
    require(count["dependsOnOBJ"] == count["objDirect"] + count["objMixed"], "Incomplete object split")
    return dict(count)


def scene(tag, folders, material):
    stage, cp, wet, first, last = profile(tag)
    samples = list(range(first, last+1))
    planes = PLANES + (("nobg2",) if stage == 11 else ())
    controls, records = series.layers(folders, tag, planes, FIELDS, samples, DOMAINS)
    controls["obj"] = folders[tag+"-obj"]
    earlier = series.records(controls["obj"], FIELDS, [first-1]+samples, DOMAINS)
    require(all(earlier[i] == row for i, row in records.items()), "Changed object-only memory")
    states, info = route(tag, folders, controls, records, material)
    prior = series.memory(controls["obj"], first-1, earlier[first-1], DOMAINS)
    previous = prior["WRAM"]
    verify_memory(previous, prior["VRAM"], earlier[first-1], states[first-1], material)
    hashes = {k: sha256() for k in controls}
    total = Counter()
    frames, pins = [], []
    largest = [0, 0]
    first_carry = None
    for n, row in records.items():
        block = series.memory(controls["normal"], n, row, DOMAINS)
        v, w = block["VRAM"], block["WRAM"]
        verify_memory(w, v, row, states[n], material)
        masks = tuple(w[a] for a in (0xC0, 0xC1, 0xC9, 0xCA, 0x1D08))
        require(masks == ((23, 0, 0, 0, 0) if stage == 2 else (23, 21, 2, 127, 1)),
                f"Different screen registers at {n}")
        screen = series.colors(controls, n, hashes)
        pal, scroll = palette(previous), offsets(previous)
        current, newer = palette(w), offsets(w)
        decoded_tiles = [plane(v, j, off, len(material)) for j, off in enumerate(scroll, 1)]
        for idx, (_, _, high) in enumerate(decoded_tiles):
            largest[idx] = max(largest[idx], high)
        try:
            count = measure(stage, screen, decoded_tiles, pal)
        except ValueError as exc:
            raise ValueError(f"{tag} frame {n} {exc}") from exc
        count["currentPaletteMisses"] = count["currentScrollMisses"] = 0
        for idx, (layer, _, _) in enumerate(decoded_tiles):
            if pal != current:
                count["currentPaletteMisses"] += sum(pal[k] != current[k] for k in layer)
            if newer[idx] != scroll[idx]:
                alternate = series.grid(v, idx+1, newer[idx])
                count["currentScrollMisses"] += sum(pal[a] != pal[b] for a, b in zip(layer, alternate))
        if count.get("greenCarry") and first_carry is None:
            for i, (one, two) in enumerate(zip(screen["bg1"], screen["bg2"])):
                if screen["noobj"][i] == snes9x_half(one, two) != half(one, two):
                    first_carry = dict(frame=n, screen=[i % 256, i // 256], first=one, second=two,
                                       rgb555=half(one, two), observed=screen["noobj"][i])
                    break
        total.update(count)
        pins.extend(sample_points(tag, n, v, pal, scroll, screen, decoded_tiles))
        state = dict(frame=n, lag=int(row["lag"]), logic=w[0xB9C], scroll=scroll,
                     player=[u16(w, 0xBAD), u16(w, 0xBB0)],
                     action=[w[0xBAA], w[0xBAB], w[0xBCF]], controls=masks, counts=count)
        if stage == 2:
            follower = effect(w)
            require(follower["kind"] == 24 and follower["x"] == state["player"][0]
                    and follower["y"] == (state["player"][1]+8) & 65520, "Surface follower position")
            state.update(follower=follower, slot19=pal[0x19])
        frames.append(state)
        previous = w
    return dict(**info, **series.summary(controls, hashes, records),
                highestTiles=largest, objectsFrom=first-1, extraFrameTable=digest(controls["obj"]/"frames.csv"),
                pixels=len(records)*256*224, totals=dict(total), example=first_carry, pins=pins, frames=frames)



INTERVENTIONS = ("follow", "child", "both")


def removals(key, n, prior):
    """Status resets before a visit. Allocators may reuse these slots during that visit."""
    require(key in INTERVENTIONS, "Unknown effect experiment")
    result = []
    if n == 1340 and key != "child":
        require((prior[0x1948], prior[0x1952], prior[0x194A]) == (1, 24, 0), "Changed follower slot")
        result.append(["omit", str(n), "1948", "1", "24", "0"])
    if key != "follow" and n >= 1340:
        for addr in range(0x1928, 0x1D08, 32):
            if prior[addr] and prior[addr+10] == 12:
                result.append(["omit", str(n), f"{addr:04X}", str(prior[addr]), "12", str(prior[addr+2])])
    return result


def box(indices):
    if not indices:
        return None
    xs = [i % 256 for i in indices]
    return [min(xs), indices[0]//256, max(xs)+1, indices[-1]//256+1]


def control(folders, key):
    """A changed image after retiring actors is evidence for the experiment as a whole."""
    _, _, _, first, last = profile("wet")
    samples = list(range(first, last+1))
    paired = {"normal": folders["wet-normal"], key: folders["wet-"+key]}
    records = {t: series.records(folder, FIELDS, samples, DOMAINS) for t, folder in paired.items()}
    snapshots, gates = stages(paired[key])
    require(not gates and list(snapshots) == list(range(1281, last+1)), "Missing effect samples")
    edits, frames, previous = [], [], None
    hashes = {k: sha256() for k in paired}
    for n in samples:
        a, b = records["normal"][n], records[key][n]
        require(all(a[k] == b[k] for k in (*FIELDS, "VRAM")), "Camera, player or VRAM drift")
        left = series.memory(paired["normal"], n, a, DOMAINS)["WRAM"]
        right = series.memory(paired[key], n, b, DOMAINS)["WRAM"]
        require(all((right[int(k[1:], 16)] if k[0] == "b" else u16(right, int(k[1:], 16))) == v
                    for k, v in snapshots[n].items()), "Changed control snapshot")
        require(left[0x300:0x500] == right[0x300:0x500] and left[0xBAA:0xBAC] == right[0xBAA:0xBAC]
                and (n >= 1340 or left == right), "Unexpected player action, palette or earlier state")
        edits.extend(removals(key, n, previous))
        previous = right
        images = series.colors(paired, n, hashes)
        delta = [i for i, (x, y) in enumerate(zip(images["normal"], images[key])) if x != y]
        require(not delta or n >= 1340, "Change before intervention")
        frames.append(dict(frame=n, changed=len(delta), bounds=box(delta), record=effect(right)))
    require(edits and log(paired[key], last) == edits, "Unmatched effect removal")
    changed = [f for f in frames if f["changed"]]
    return dict(**series.summary(paired, hashes, samples), interventionSha256=digest(paired[key]/"frames.csv"),
                logSha256=digest(paired[key]/"receipt.txt"), resets=len(edits),
                firstOmitted=int(edits[0][1]), firstChanged=changed[0]["frame"] if changed else None,
                changedImages=len(changed), changedPixels=sum(f["changed"] for f in changed),
                frames=frames)


def analyze(folders):
    proof = series.provenance(folders, "X1", TRIALS)
    material = decoded((folders["route-wet"]/"source.sfc").read_bytes())
    info = {k: scene(k, folders, material[profile(k)[0]]) for k in CASES}
    changes = {key: control(folders, key) for key in INTERVENTIONS}
    differences = []
    for wet, dry in zip(info["wet"]["frames"], info["dry"]["frames"], strict=True):
        require(all(wet[k] == dry[k] for k in ("frame", "logic", "scroll", "slot19", "controls")),
                "Changed pool schedule or camera")
        if wet["player"] != dry["player"] or wet["action"] != dry["action"]:
            differences.append(dict(frame=wet["frame"], wet=wet["player"]+wet["action"],
                                    dry=dry["player"]+dry["action"]))
    return dict(provenance=proof, commonSha256=sha256(material[2][:512]).hexdigest().upper(),
                format=dict(coordinates="world or screen pixels, right and bottom excluded",
                            scroll="BG1 and BG2 from previous WRAM",
                            controls="C0, C1, C9, CA, 1D08", action="0BAA, 0BAB, 0BCF",
                            colors="RGB5 least significant component red", vram="byte offset"),
                cases=info, interventions=changes, playerDifferences=differences)



def phases(rows, key):
    return [(r["frame"], r[key]) for i, r in enumerate(rows) if not i or r[key] != rows[i-1][key]]


def guide(data):
    info, proof = data["cases"], data["provenance"]
    src = "https://github.com/TASEmulators/snes9x/blob/21c7dbbab335e6d1c6622c4d909126ab6231531d"
    directions = {"wet": "02, $5C", "dry": "02, $00", "3": "11, CP3", "4": "11, CP4"}
    lines = [
        "# X1 flooded pools and surface sprites on Snes9x", "",
        f"X1 USA 1.0 SHA-1 `{proof['romSha1']}`. {proof['emulator']}, {proof['core']}, "
        "Lua 5.4, muted Xvfb at 100%, clock throttle on and no frame skipping. See the "
        "[checks by advance](linux-x1-pools.json) and [CPU and map evidence]"
        "(../native-x1-flooded-pools/README.md).", "",
        "The sampled Chameleon surface is a **BG1 tile**. It remains when all objects "
        "are hidden and disappears with BG1. Separate moving sprite effects become visible "
        "on contact. At the two fortress shafts an opaque high-priority **BG2 tile** mixes "
        "with the lower color. That input can be terrain or a sprite. These observations "
        "cover the listed windows. They do not establish a rule for every water area.", "",
        "## Which stage actually loaded", "",
        "The four independent power-on recipes change WRAM only after the boot clear. "
        "On advance 909, `$1F7A` changes from zero while `$D2/$D3` is `02/16` hex. "
        "This precedes the stage-dependent job at `$80:9952`. See the "
        "[earlier mixed-stage examples](linux-x1-light.md#scope-correction). "
        "At `$D2/$D3=04/00` stage selection is already over. Only the checkpoint "
        "or variant is set then. Package 11 denotes decimal 11, stage `$0B`.", "",
        "| Route | Resource at `$98` | Size | Ready | Variant or CP | Restore | Compared state rows | Image range |",
        "| --- | --- | ---: | ---: | ---: | ---: | ---: | --- |",
    ]
    for key in CASES:
        group = info[key]
        job = group["job"]
        times = group["frames"]
        lines.append(f"| {directions[key]} | `{job['resource']}` | {job['bytes']} | {job['complete']} | "
                     f"{job['checkpointWrite']} | {group['start']} | {group['matches']} | "
                     f"{times[0]['frame']}–{times[-1]['frame']} |")
    lines.extend([
        "", "The native job begins at the first recorded `$98` sample for the resource "
        "on 916. The worker count is checked on completion. On every analyzed advance "
        "and the one before each interval, check the common 512 bytes at VRAM byte `$2000` "
        "and the full selected job at `$2200` against the ROM decoder. All referenced "
        "characters lie within those two transfers. No zero padding is assumed beyond "
        "the selected job. The states and restored player, camera and layer fields match "
        "the cold runs on all 282 continuation rows. The overlapping image and WRAM "
        "checks are at 1360 for stage 02 and 1500 for stage 0B.", "",
        "## Layer evidence", "",
        "The samples cover all 256 × 224 pixels on each of 108 advances. Source texels "
        "are reconstructed independently from current VRAM, BG1 and BG2 scroll from the "
        "preceding WRAM sample and the preceding color table at `$0300`. The object-only "
        "control supplies that earlier sample even for the first image. The isolated "
        "planes and the output with sprites removed agree at every pixel. Two additional "
        "calculations substitute current scroll or current colors separately. Their errors "
        "count isolated layer pixels, including transparent texels rendered as the backdrop.", "",
        "| Route | Pixels per view | Changed with BG1 hidden | With OBJ hidden | Mixed terrain | Mixed OBJ | Current scroll errors | Current color errors |",
        "| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |",
    ])
    for key in CASES:
        group = info[key]
        totals = group["totals"]
        columns = [totals.get(k, 0) for k in ("dependsOnBG1", "dependsOnOBJ", "mixedTerrain",
                                               "objMixed", "currentScrollMisses", "currentPaletteMisses")]
        lines.append(f"| {directions[key]} | {group['pixels']} | " + " | ".join(map(str, columns)) + " |")
    lines.extend([
        "", "A mixed terrain pixel requires two opaque inputs and the upper BG2 priority "
        "over low BG1. An observed mixed sprite must change when objects are disabled and "
        "match the half sum of the object-only view and BG2. The lower input is checked "
        "with BG2 hidden. Equal RGB values can obscure a layer, so these counts need not "
        "include every instance of sprite overlap. Snes9x exposes WRAM and VRAM here. "
        "No direct OAM or CGRAM read is claimed.", "",
        "## Chameleon, package 02", "",
        "The [variant test](../native-code/x1/x1-stage-variant.md) distinguishes bit 6 "
        "of `$1F88`. Compare `$5C` and `$00` on identical inputs. The screen bytes at "
        "`$C0/$C1/$C9/$CA` are `17/00/00/00` and `$1D08` is zero. The pool begins at "
        "world (288,704). At advance 1351, world (288,705) is screen (96,192) using the "
        "previous scroll. VRAM byte `$AE08` contains word `$27A1` in the flooded area "
        "and `$0000` in the dry case. Slot `$19` gives `$724D`. The uncovered BG2 "
        "pixel is `$1903` in both. The displayed changes of `$19` are " +
        ", ".join(f"`{c:04X}` at {n}" for n, c in phases(info["wet"]["frames"], "slot19")) +
        ". The dry layout also cycles these colors without using this surface tile.", "",
        "### Player and effect timing", "",
        "Right begins on 1050. Y is down on the first five of each ten advances starting "
        "at 1100. Camera and logic counts agree between the two variants. The table lists "
        "every difference in player X, Y or `$0BAA/$0BAB/$0BCF` during these 39 advances.", "",
        "| Advance | Flooded X,Y | Bytes | Dry X,Y | Bytes |",
        "| ---: | --- | --- | --- | --- |",
    ])
    for row in data["playerDifferences"]:
        wet, dry = row["wet"], row["dry"]
        lines.append(f"| {row['frame']} | {wet[0]},{wet[1]} | `{bytes(wet[2:]).hex().upper()}` "
                     f"| {dry[0]},{dry[1]} | `{bytes(dry[2:]).hex().upper()}` |")
    lines.extend([
        "", "The [type 1 follower](../native-code/x1/x1-pool-f3cf-18.md) at `$1948` "
        "has ID `$18` on both paths. It copies player X and rounds Y as "
        "`(Y+8) & $FFF0`. The first active ID `$0C` in the flooded samples appears at "
        "1348. At 1351 the follower reaches mode 2 and latch 1 at (321,704), with four "
        "ID `$0C` records active. The dry control stays in mode zero.", "",
        "The following counterfactuals clear status immediately before the selected visits. "
        "The follower is removed once before 1340. For ID `$0C` the test scans the `$20`-byte "
        "records in `[$1928,$1D08)` before every advance from 1340. Status can be reused "
        "later in the same visit. Player coordinates, action and step, scroll, VRAM, palette "
        "and reported math agree with the flooded baseline in these controls.", "",
        "| Status removed | Resets | First reset | First visible change | Changed images | Changed pixels |",
        "| --- | ---: | ---: | ---: | ---: | ---: |",
    ])
    for key, label in zip(INTERVENTIONS, ("Follower", "ID `$0C`", "Both")):
        r = data["interventions"][key]
        lines.append(f"| {label} | {r['resets']} | {r['firstOmitted']} | {r['firstChanged']} "
                     f"| {r['changedImages']} | {r['changedPixels']} |")
    lines.extend([
        "", "Some ID `$0C` records remain after the follower is removed. The ID alone "
        "does not identify the parent. Do not add the three changed-pixel totals. Effects "
        "can overlap and the interventions can alter slot reuse. The receipt includes "
        "half-open bounds for each image.", "",
        "## Fortress, package 11", "",
        "At CP3 and CP4 the screen bytes are `17/15/02/7F` and `$1D08` is one. "
        "BG1 and BG2 use the same scroll on these samples. The two underlying inputs "
        "at world (1575,770) and (2663,770) are identical at advance 1500. A sprite "
        "covers the second point. The view without BG2 there has `$40C4`, matching "
        "the object-only sample. With BG2 it becomes `$5A0D`. Removing objects "
        "restores `$3DEB`.", "",
        "| Route | World | Screen | BG1 word / slot / color | BG2 word / slot / color | No OBJ | Normal |",
        "| --- | --- | --- | --- | --- | --- | --- |",
    ])
    for key in ("3", "4"):
        for pin in info[key]["pins"]:
            a, b = pin["texels"]
            lines.append(f"| CP{key} | {','.join(map(str, pin['world']))} | {','.join(map(str, pin['screen']))} "
                         f"| `{a['word']} / {a['slot']} / {a['color']}` | "
                         f"`{b['word']} / {b['slot']} / {b['color']}` | "
                         f"`{pin['views']['noobj']}` | `{pin['views']['normal']}` |")
    lines.extend([
        "", "### Snes9x green conversion", "",
        "Keep the CPU report's BGR555 floor sums separate from the observed Linux "
        "display. For example, at CP3 screen (9,49) on 1486, `$5B76` and `$6291` give "
        "`$5EF3` in five-bit arithmetic. The core returns `$5F13`. The difference is "
        "one unit of green. It occurs on 56 pixels per image at CP3 and 61 at CP4. "
        "This accounts for all 1755 differences on the terrain pass.", "",
        f"BizHawk 2.11 pins [Snes9x](https://github.com/TASEmulators/BizHawk/tree/2.11/waterbox/snes9x) "
        f"at `21c7dbb`. The [non-macOS format]({src}/port.h#L39-L45) "
        f"and [RGB565 conversion]({src}/pixform.h#L10-L19) expand five-bit green "
        "g to `2g + (g >> 4)`. After the "
        f"[half add]({src}/gfx.h#L151-L156) and [display conversion]({src}/bizhawk/cinterface.cpp#L645-L657), "
        "the five-bit result increases by one when both source greens have bit 4 set and "
        "their sum is odd. The verifier checks the same formula at all coordinates. "
        "Treat this as a core-specific output conversion. Hardware and the local renderer "
        "require separate validation.", "",
        "## Reproduction", "",
        "Keep recipes, states, screenshots and memory files outside Git. Run "
        "`python -B tools/parity/linux_x1_pools.py FIRST --capture --private-recipes RECIPES "
        "--emulator PATH/EmuHawk.exe --rom X1 --timeout 2400` into a fresh private directory. "
        "Repeat in another fresh directory. Use `FIRST --repeat SECOND` without capture "
        "arguments to validate all samples and `--markdown` to regenerate this guide. "
        "Both complete series agreed on 62 CSV files, 821 PNGs, 674 memory blocks and "
        "33 completion logs. These are scripted original-game controls. The supplied X1 "
        "Rev 1 movies and XSharp whole-scene playback are outside this measurement.", "",
    ])
    return "\n".join(lines)


if __name__ == "__main__":
    series.main("X1", TRIALS, analyze, guide)
