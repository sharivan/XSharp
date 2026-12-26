"""X3 USA, stage 01. Compare two door traversals with a direct checkpoint selection."""
import csv
from collections import Counter
from hashlib import sha256

import linux_probe_series as series
from linux_probe_series import Trial, require
from linux_probe_series import descriptor, grid, u16

TRIALS = {
    "passage": Trial("fc7f434bc31d6d70cd1fd1250598d640eb3791e91939eed740caec6fadb4b438",
        pilot_hash="3C44498C1601725C542ED34E4A3E3DFC06AF341FA63815303D07BAB985ED77D1",
        windowed="c4793549d56487764bcf38f904c224b11583c4fb0f5eb129226d21d3a89f9060"),
    "restart": Trial("2edcc63e1f235a42500ca9befc810ff13c3bc168203ce7d84ab57abf826d18a1",
        pilot_hash="B1F4EAC44571980C550DDE6186C2EC0F91DE7943AE58AA7603C9A1D64DA9D330"),
    "start-normal": Trial("7f5d2a7acdbdbdfb3571d347d8d9b9fc01cbda4f608bbb4744230df01154387e", "restart", 1140),
    "start-bg1": Trial("f54504b343ad3b46ad27726cf80b18a25ee76501b47a779e632652436393a0f0", "restart", 1140),
    "start-bg2": Trial("da8064a1391172d46b7d9bc9b98c21092d669d0134a579c333e61167105e6cb9", "restart", 1140),
    "start-noobj": Trial("619b3f23ad0c470d24410773778093e84c709bae9d33043e837cdb58e9143b67", "restart", 1140),
    "walk-normal": Trial("fbba3f5cc8e14b2df106e31ee6f3856e2bc2d27aacd9502749c3e561b666fd2a", "passage", 6540),
    "walk-bg1": Trial("d5c5740ecb3f4eb0a73e6dfb55cc994564c689341e746fde4f7af5489d7f22c3", "passage", 6540),
    "walk-bg2": Trial("a1451a5c6f3837adfb9b06e42542077cdc83da35cabc63790f917d58c86c9cbe", "passage", 6540),
    "walk-noobj": Trial("8d3baeb402a4baa411ffdf2b41910b7f0cc50799e34aa51c0cbcbfae460354e1", "passage", 6540),
    "dash-normal": Trial("38a9f6006d0687018348fbc97afa48d579fdd3949f4471ffdeaed2be05298322", "passage", 6540),
    "dash-bg1": Trial("ec31f558d6c61850017ef1eb12bd92cf2f26475c035a20fa90807423b67ff16d", "passage", 6540),
    "dash-bg2": Trial("af0322dd16a7c4215ecbd365902319abdc49b2e867d34a09cda21a21cf0e1e4d", "passage", 6540),
    "dash-noobj": Trial("6ed0c4debefea9977e9aef233eb1a7195dbb33fec46b5a408c2762f070dc9e35", "passage", 6540),
    "life": Trial("6f056f2954b2b480a827a31cc5c262b57f3bb1fba5d06296cf2a394ec4b63e98", "passage", 6820,
        pilot_hash="91B7A81114156DD692C144391FB6BAC7C202CF279E1F06DA24F4889B7DB0C90F"),
    "respawn-normal": Trial("7e0bacc46eb94f5d2ee3090b3b0affbde8c00bc7bd9f2884b69b3bf1ecc2c6cd", "life", 7861),
    "respawn-bg1": Trial("a8cb9928508d4eb00f7acb8ece427ae858857239621071c817a6726d7414acbb", "life", 7861),
    "respawn-bg2": Trial("1af5bc924fd464f5dade19f561e9bb667f7030542b5b282b565b684a1305c482", "life", 7861),
    "respawn-noobj": Trial("9a940be7eb5bfea47b411cd7bfddff7657822e5310a57ee4045b56001884df0a", "life", 7861),
}

PLANES = ("normal", "bg1", "bg2", "noobj")
FIELDS = "frame lag stage playerX playerY cameraX cameraY bg3x bg3y math window".split()
WINDOWS = {
    "start": ((1178, 1183), (1198, 1204), (1207, 1213), (1229, 1232), (1272, 1280), (1360, 1371)),
    "walk": ((6576, 6585), (6596, 6604), (6611, 6617), (6640, 6659), (6736, 6746)),
    "dash": ((6611, 6617), (6638, 6651), (6725, 6738)),
}
MEASURE = {"start": (1204, 1213, 1231, 1276), "walk": (6642, 6653, 6654, 6655),
           "dash": (6643, 6644, 6645, 6646)}
OFFSET = 6721
WINDOWS["respawn"] = tuple((a+OFFSET, b+OFFSET) for a, b in WINDOWS["start"])
MEASURE["respawn"] = tuple(f+OFFSET for f in MEASURE["start"])
SCROLLS = ((2816, 1280), (896, 608))
CLOSED = (15, 31, 47) * 2
OPEN = (312, 328, 328, 313, 329, 329)
CELLS = (2552, 2808)
MATCHED = "dc787c08c8a91d6817744b4a3e84514797e3952406b10131478dd2d2faa19ba4"


def indices(group):
    return [i for lo, hi in WINDOWS[group] for i in range(lo, hi + 1)]


def door_cells(w, home):
    def cell(u, v):
        scene = w[0xE800 + 32 * (v // 256) + u // 256]
        return u16(w, 0x2800 + 512 * scene + 32 * ((v & 255) // 16) + 2 * ((u & 255) // 16))
    return tuple(cell(home + dx, 1431 + dy) for dx in (0, 16) for dy in (-16, 0, 16))


def object_rows(w):
    doors = [(p, u16(w, p+26), w[p+1], w[p+23] & 127, w[p+15])
             for p in range(0x1518, 0x1818, 48) if w[p] and w[p+10] == 17]
    programs = [(w[p+11], w[p+1], u16(w, p+20), w[p+19])
                for p in range(0x1818, 0x1D18, 32) if w[p] and w[p+10] == 51]
    return doors, programs


def compare_layers(current, reference):
    """Count changed BG samples, their indices and which ones reach both full images."""
    layers = []
    src, grids = current
    ref, old_grids = reference
    for name in ("bg1", "bg2"):
        require(grids[name] == old_grids[name], f"Different tile indices for {name}")
        changes = Counter()
        visible = bare = 0
        for k, (a, b) in enumerate(zip(src[name], ref[name])):
            if a != b:
                changes[grids[name][k]] += 1
                visible += src["normal"][k] == a and ref["normal"][k] == b
                bare += src["noobj"][k] == a and ref["noobj"][k] == b
        layers.append(dict(differing=sum(changes.values()), throughNoObj=bare, throughNormal=visible,
                           byIndex={f"{n:02X}": changes[n] for n in sorted(changes)}))
    return dict(bg1=layers[0], bg2=layers[1],
                fullDifferences=sum(a != b for a, b in zip(src["normal"], ref["normal"])))


def measure(blocks, images, label):
    w, v, c = (blocks[k] for k in ("WRAM", "VRAM", "CGRAM"))
    require(tuple(u16(w, p) for p in (0x1E5D, 0x1E60, 0x1E9D, 0x1EA0)) == sum(SCROLLS, ()),
            f"Camera moved in {label}")
    palette = [u16(c, k*2) for k in range(128)]
    grids = {}
    for layer, name in enumerate(("bg1", "bg2"), 1):
        ink = grid(v, layer, SCROLLS[layer-1])
        require(len(ink) == len(images[name]) == 256*224 and
                all(palette[i] == pixel for i, pixel in zip(ink, images[name])),
                f"Layer decode does not match {name} in {label}")
        grids[name] = ink
    require(descriptor(v, 1, 2911, 1404) == (0xABD6, 0x269D) and
            descriptor(v, 2, 984, 644) == (0xBC36, 0x1365), f"Different tile in {label}")
    fg, bg = 95+256*123, 88+256*35
    require(grids["bg1"][fg] == 0x1C and grids["bg2"][bg] == 0x41 and
            images["normal"][fg] == palette[0x1C] and images["normal"][fg+256] == 0x6338 and
            images["normal"][bg] == images["bg1"][bg] == 0x4AB5, f"Different witness in {label}")
    return images, grids


def route(folder, first, last):
    with (folder/"stage.csv").open(encoding="ascii") as stream:
        data = list(csv.DictReader(stream))
    frames = [r for r in data if r["site"] == "state"]
    require([int(r["frame"]) for r in frames] == list(range(first, last+1)),
            f"Missing state in {folder.name}")
    taps = [(int(r["frame"]), r["site"], int(r["x"]), int(r["cp"]), int(r["fgpal"]))
            for r in data if r["site"] != "state"]
    return {int(r["frame"]): r for r in frames}, taps


def check_route(folders):
    direct, cold = route(folders["restart"], 800, 1800)
    through, bus = route(folders["passage"], 800, 7280)
    replay, life = route(folders["life"], 6821, 8092)
    for stream, target in ((cold, 1), (bus, 0)):
        require([t for t in stream if t[1] in ("before", "009ABC")] ==
                [(827, "before", 0, 0, 0), (827, "009ABC", 0, target, 0)], "Wrong cold entry")
    require([t for t in bus if t[1].startswith("3")] == [
        (5883, "3CBFF3", 2582, 0, 0), (6123, "3CC38D", 2582, 0, 0),
        (6208, "39C05A", 2689, 0, 0), (6653, "39C05A", 2945, 0, 1),
        (6653, "3DFF59", 2945, 0, 2)], "Unexpected handoff order")
    require([t for t in cold if t[1].startswith("3")] == [(1275, "39C05A", 2944, 1, 2)] and
            life == [(6820, "start", 3188, 1, 2)], "Different checkpoint sources")
    return dict(start=direct, walk=through, respawn=replay), [
        dict(beforeAdvance=t, cpu=site, x=x, checkpoint=cp, listBefore=palette)
        for t, site, x, cp, palette in bus if site.startswith("3")]


def state(w, c):
    doors, programs = object_rows(w)
    keys = (0x338, 0x382, 0x3D8, 0x3DC)
    return dict(x=u16(w, 0x9DD), sub=w[0x9DC], y=u16(w, 0x9E0), health=w[0x9FF],
                action=w[0x9DA], step=w[0x9DB], image=w[0x9EF] & 127, marker=w[0x9E7],
                cameras=[u16(w, a) for a in (0x1E5D, 0x1E60, 0x1E9D, 0x1EA0)],
                resources=list(w[0x1F18:0x1F1C]), checkpoint=w[0x1FB5], mask=w[0x1F2A],
                doorFlag=w[0x1F5D] & 128, events=[w[0xFA02+5*k] for k in (38, 42, 49)],
                doors=doors, programs=programs, wram=[u16(w, a) for a in keys],
                cgram=[u16(c, a-0x300) for a in keys],
                mapCells=[door_cells(w, pos) for pos in CELLS],
                paletteSha256=sha256(w[0x320:0x400]).hexdigest())


def verify_state(w, row, i, pilot):
    expected = [1, u16(w, 0x9DD), u16(w, 0x9E0), u16(w, 0x1E5D), u16(w, 0x1E60),
                int.from_bytes(w[0xBD:0xBF], "little", signed=True),
                int.from_bytes(w[0xBF:0xC1], "little", signed=True), w[0xCA], w[0x902]]
    require(w[0x1FAE] == 1 and int(row["lag"]) == 0 and
            [int(row[k]) for k in FIELDS[2:]] == expected, f"Wrong WRAM values at {i}")
    if pilot is not None:
        keys = "stage x y left top bg3x bg3y ca low cp sub hp fgpal color1c".split()
        require([int(pilot[i][k]) for k in keys] == expected +
                [w[0x1FB5], w[0x9DC], w[0x9FF], w[0x1F1A], u16(w, 0x338)],
                f"Different route at {i}")


def group_samples(folders, group, pilot):
    controls, rows = series.layers(folders, group, PLANES, FIELDS, indices(group))
    seed = TRIALS[group+"-normal"].seed
    for f in controls.values():
        receipt = (f/"receipt.txt").read_text("ascii").splitlines()
        require(receipt[:2] == ["core 2.11 BSNESv115+ Lua 5.4", f"loaded {seed}"] and
                receipt[-1] == f"end {indices(group)[-1]}", f"Unexpected seed or core for {group}")
    hashes = {n: sha256() for n in controls}
    states, samples, screens = {}, {}, {}
    for i, row in rows.items():
        blocks = series.memory(controls["normal"], i, row)
        w = blocks["WRAM"]
        verify_state(w, row, i, pilot)
        states[i] = state(w, blocks["CGRAM"])
        raw = series.read_screens(controls, i, hashes)
        screens[i] = {k: sha256(v.convert("RGBA").tobytes()).digest() for k, v in raw.items()}
        if i in MEASURE[group]:
            rgb = {p: list(map(series.rgb5, im.getdata())) for p, im in raw.items()}
            samples[i] = measure(blocks, rgb, f"{group} {i}")
    return states, samples, screens, series.summary(controls, hashes, rows)



def compare_respawn(states, screens):
    """Compare measured fields and raw RGBA. Do not demand equality of unrelated machine state."""
    counts = Counter()
    differences = Counter()
    for frame, old in states["start"].items():
        i = frame + OFFSET
        current = states["respawn"][i]
        for plane in PLANES:
            counts[plane] += screens["start"][frame][plane] == screens["respawn"][i][plane]
        differences.update(k for k in old if old[k] != current[k])
    return dict(rows=len(states["start"]), matchingRgba=dict(counts), differingFields=dict(differences))


def transitions(states):
    expected = {
        "walk": [(6652, 2942, 54, 1, 0, 0x88, 0x88), (6653, 2943, 174, 1, 0, 0x88, 0x88),
                 (6654, 2945, 38, 2, 1, 0xD90, 0x88), (6655, 2946, 158, 2, 1, 0xD90, 0xD90)],
        "dash": [(6643, 2941, 246, 1, 0, 0x4CA, 0x4CA), (6644, 2943, 110, 1, 0, 0x4CA, 0x4CA),
                 (6645, 2944, 230, 2, 0, 0xD90, 0x4CA), (6646, 2946, 94, 2, 1, 0xD90, 0xD90)],
    }
    for group, cases in expected.items():
        series_states = states[group]
        frozen = series_states[cases[1][0]]["programs"][:3]
        require([p[0] for p in frozen] == [3, 4, 5], "Missing original palette programs")
        for t, x, sub, palette, cp, src, dst in cases:
            s = series_states[t]
            require((s["x"], s["sub"], s["y"], s["resources"], s["checkpoint"], s["wram"][0],
                     s["cgram"][0], s["events"], s["doors"], s["action"], s["step"]) ==
                    (x, sub, 1439, [5, 0, palette, 3], cp, src, dst, [1, 1, 1-cp], [], 4, 2),
                    f"Wrong palette and checkpoint order at {group} {t}")
            if t >= cases[1][0]:
                require(s["programs"][:3] == frozen, f"Cursors not frozen at {group} {t}")
            if palette == 2:
                require(s["paletteSha256"] == MATCHED, "Different palette from CPU sweep")
        t = cases[-2][0]
        row, later = series_states[t], series_states[t+1]
        require(row["cgram"] != row["wram"] and later["cgram"] == row["wram"],
                "Missing one-frame upload interval")
    for group, t in (("start", 1363), ("walk", 6741), ("dash", 6732), ("respawn", 8084)):
        s = states[group]
        require(s[t-1]["x"] < 3072 and s[t-1]["programs"][-1][:2] == (6, 2) and
                s[t]["x"] == 3072 and s[t]["programs"][-1] == (6, 4, 0x81F1, 16),
                f"Program 06 boundary changed in {group}")
        if group in ("walk", "dash"):
            require(s[t]["programs"][:3] == s[expected[group][1][0]]["programs"][:3],
                    f"Earlier palette programs advanced in {group}")
    for group, t in (("start", 1276), ("respawn", 7997)):
        s = states[group][t]
        require((s["x"], s["sub"], s["checkpoint"], s["programs"], s["events"], s["doors"]) ==
                (2944, 56, 1, [(6, 2, 0, 0)], [0, 1, 0], [(0x1548, 2808, 2, 0, 0)]) and
                s["mapCells"] == [CLOSED, CLOSED] and s["paletteSha256"] == MATCHED,
                f"Wrong 01 entry in {group}")
    s = states["walk"]
    require(s[6579]["mapCells"] == [CLOSED, OPEN] and s[6579]["doors"] == [(0x1578, 2808, 8, 0, 0)]
            and s[6580]["mapCells"] == [CLOSED, CLOSED] and not s[6580]["doors"] and
            [s[i]["mask"] for i in (6579, 6580, 6581)] == [1, 0, 0] and
            [s[i]["doorFlag"] for i in (6579, 6580, 6581)] == [128, 128, 0],
            "Door restoration, retirement or player flag changed")



def timeline(pilots):
    panels = {
        "walk": (3447, 3750, 3990, 3991, 4258, 5883, 5884, 6124, 6209, 6277, 6579, 6580),
        "respawn": (7051, 7230, 7338, 7339, 7595, 7607, 7678, 7736, 7901, 7922, 7923, 7930, 7931),
        "start": (1180, 1201, 1202, 1209, 1210),
    }
    result = {}
    for group, times in panels.items():
        rows = []
        for i in times:
            r = pilots[group][i]
            item = {k: int(r[k]) for k in "frame x sub y state hp action step left top cp fgpal lock".split()}
            if int(r["body"]):
                item.update({k: int(r[k]) for k in "body bhp bact bmode".split()})
            rows.append(item)
        result[group] = rows
    return result


def analyze(folders):
    result = series.provenance(folders, "X3", TRIALS)
    pilots, taps = check_route(folders)
    states, screens, measures, runs = {}, {}, {}, {}
    for g in WINDOWS:
        s, obs, raw, meta = group_samples(folders, g, pilots.get(g))
        states[g], measures[g], screens[g], runs[g] = s, obs, raw, meta
    transitions(states)
    paired = compare_respawn(states, screens)
    require(paired["rows"] == 45 and not paired["differingFields"] and
            paired["matchingRgba"] == dict.fromkeys(PLANES, 45), "Restart and life diverged")
    sample = measures["start"][1231]
    comparisons = []
    for group, entries in measures.items():
        for frame, data in entries.items():
            diff = compare_layers(data, sample)
            s = states[group][frame]
            count = 1 if group in ("walk", "dash") and frame < MEASURE[group][-1] else 0
            require([diff["bg1"][k] for k in ("differing", "throughNoObj", "throughNormal")] ==
                    [count*48]*3 and diff["bg1"]["byIndex"] ==
                    ({f"{n:02X}": 12 for n in range(28, 32)} if count else {}),
                    f"BG1 witness changed at {frame}")
            require(diff["bg2"]["differing"] == count*55168 and not diff["bg2"]["throughNormal"]
                    and not diff["bg2"]["throughNoObj"] and data[1]["bg1"].count(0) == 0 and
                    data[1]["bg2"].count(0) == 2176, f"BG2 witness changed at {frame}")
            comparisons.append(dict(group=group, frame=frame, **diff, fgColor=s["cgram"][0],
                                    bgColor=s["cgram"][1]))
    highlights = {
        "start": (1204, 1231, 1276, 1362, 1363),
        "walk": (6579, 6580, 6581, 6642, 6652, 6653, 6654, 6655, 6740, 6741),
        "dash": (6643, 6644, 6645, 6646, 6731, 6732),
        "respawn": (7997, 8084),
    }
    examples = {g: [dict(frame=i, **states[g][i]) for i in chosen] for g, chosen in highlights.items()}
    result.update(runs=runs, busBeforeAdvance=taps, timeline=timeline(pilots), afterLife=paired,
                  sampledStates=examples, reference={"group": "start", "frame": 1231},
                  fixedCameraComparisons=comparisons, decodedLayerDots=2*256*224*len(comparisons))
    return result



def guide(report):
    summary = report["afterLife"]
    lines = [
        "# X3 USA stage 01 on Linux", "",
        "After a normal crossing, the background colors can differ visibly from a restart. "
        "The difference lasts through one display after the CPU selects palette list 2. "
        "After losing a life the player returns to the same presentation as a direct selection "
        f"of checkpoint 01 in all {summary['rows']} paired samples.", "",
        "See the [numeric receipt](linux-x3-checkpoint.json), the "
        "[CPU sweep](../native-code/x3/x3-shared-009b44.md) and "
        "[the room door code](../native-code/x3/x3-boss-door.md). The sweep separates "
        "the camera admission tests from the player gate after admission. This experiment "
        "adds a continuous room fight, the timing of the video upload and a real restart.", "",
        "## Reaching the checkpoint", "",
        "Both cold routes start at frame zero on the pinned X3 USA revision with CX4. "
        "At the first execution of `$00:9ABC`, before the advance to 828, the private driver sets "
        "`$1FAE=1` and `$1FB5` to zero or one. The subsequent movement, damage, door visits and "
        "reload use controller input. No health or position writes are needed. Counts below are "
        "EmuHawk frame numbers after each advance. Bus callbacks report the previous number.", "",
        "- From checkpoint zero the first door sets the type 2 event filter `$1F2A` on 3447 "
        "and clears it on 3750. The room locks. Actor `$4F` occupies `$0D58` on 3990, takes "
        "an initial 18 HP on 3991 and reaches mode 2 on 4258. Its HP byte changes from 1 to `$80` "
        "on 5884. The release at `$3C:C38D` leaves the room unlocked on 6124. "
        "List 1 follows on 6209.",
        "- The second crossing starts on 6277. On 6579 the door at `$1578` is in phase 8. "
        "The map still has `0138 0148 0148 0139 0149 0149` under it. On 6580 the slot is gone, "
        "the filter is zero and both panels read `000F 001F 002F` twice. "
        "Bit 7 at `$1F5D` remains set through 6580 and clears on 6581. Read all six words per "
        "panel from the live scene layout. A filter change alone cannot identify a specific door.",
        "- From the state at 6540 the walk keeps Right held. The second approach also holds A "
        "on 6616–6623. This small phase shift lands on integer X=2944 for one visit. "
        "The independently loaded checkpoint already has both closed panels and one idle door "
        "at `$1548` in phase 2 when the player reaches this X.", "",
        "## List selection, checkpoint and color", "",
        "The four colors in each numeric record use WRAM `$0338/$0382/$03D8/$03DC` and "
        "CGRAM indices `$1C/$41/$6C/$6E`. In the fixed camera samples, the BG1 source at "
        "(2911,1404) maps to output **(95,123)**, using byte `$ABD6` of VRAM and descriptor "
        "`$269D`. Source Y is camera Y plus output Y plus one. The adjacent row at (95,124) "
        "remains `$6338`. Row 123 shows the CGRAM value in the last column.", "",
        "| Route | Frame | Player X | Image / marker | List | CP | WRAM 0338 | CGRAM 1C |",
        "| --- | ---: | --- | --- | ---: | ---: | --- | --- |",
    ]
    for group, frames in (("walk", (6642, 6652, 6653, 6654, 6655)), ("dash", (6643, 6644, 6645, 6646)),
                          ("start", (1276,)), ("respawn", (7997,))):
        for s in report["sampledStates"][group]:
            if s["frame"] in frames:
                lines.append(f"| {group} | {s['frame']} | {s['x']} + {s['sub']}/256 | "
                             f"{s['image']} / {s['marker']} | {s['resources'][2]} | {s['checkpoint']} | "
                             f"`${s['wram'][0]:04X}` | `${s['cgram'][0]:04X}` |")
    lines += [
        "", "The walk crosses both thresholds in one step. `$39:C05A` sees player X=2945 "
        "and the old list. In the same advance `$3D:FF59` sees list 2 with CP still zero. "
        "The dash distinguishes the list boundary at 2944 from the strict checkpoint test above "
        "2944. At both list changes the four WRAM samples reach CGRAM on the next advance. "
        "The `$0320..03FF` digest then agrees with the CPU test.", "",
        "Programs 03–05 freeze at integer X=2943. Their retained cursor timers read 12 for "
        "the walk and 5 on the second approach. A restart has only 06. The old bytes of a "
        "reused slot in phase 2 have no demonstrated meaning as a cursor for the new program. "
        "At X=3072 program 06 enters phase 4 with cursor `$81F1` and delay 16 on 6741, 6732, "
        "1363 and 8084 for walk, dash, direct and after-life respectively.", "",
        "## Separating background changes from other movement", "",
        f"The decoder compared {report['decodedLayerDots']:,} individual colors on BG1 and BG2. "
        "For each fixed-camera pair it reads the two horizontal screens at VRAM byte offsets "
        "`$A000` and `$B000` and the four-plane tiles from `$2000`. Foreground scroll is "
        "(2816,1280), rear scroll is (896,608). Compare against direct frame 1231. Both index "
        "maps agree before looking up colors.", "",
        "| Route and frames | BG1 colors changed | Reach screen | BG2 colors changed | Reach screen |",
        "| --- | ---: | ---: | ---: | ---: |",
    ]
    sets = {}
    for r in report["fixedCameraComparisons"]:
        sets.setdefault((r["group"], r["bg1"]["differing"], r["bg1"]["throughNormal"],
                         r["bg2"]["differing"], r["bg2"]["throughNormal"]), []).append(r["frame"])
    for (group, a, b, c, d), stamps in sets.items():
        joined = ", ".join(map(str, stamps))
        lines.append(f"| {group} {joined} | {a} | {b} | {c:,} | {d} |")
    lines += [
        "", "The 48 foreground changes use indices `$1C..1F`, twelve dots each. Each pair "
        "also differs with OBJ suppressed. BG1 is opaque at all 57,344 sites. BG2 has 2,176 "
        "transparent texels. Its changed colors stay hidden, including descriptor `$1365` "
        "at VRAM byte `$BC36`, index `$41`, world (984,644) and screen (88,35). "
        "The full image there is `$4AB5`. Player position, animation and HUD can still "
        "differ even when both backgrounds match. The receipt counts full image differences separately.", "",
        "## Losing a life", "",
        "The second branch starts at frame 6820 of the continuous passage. Player HP falls "
        "from 6 to 4, 2 and zero on 7051, 7230 and 7338. The recorded controller changes "
        "`$00D1` from `$0404` to `$0604`. During reload CP stays 1. The player is placed at "
        "(2880,1280) on 7678, returns with 16 HP and starts the arrival action on 7901. "
        "Landing at Y=1439 on 7922 corresponds to direct frame 1201. The same Right inputs "
        "start on 7951 and 1230 respectively.", "",
        f"At an offset of {OFFSET:,} frames, compare the decoded player state, resources, "
        "palette, cameras, door and program records, map cells and markers. All selected fields "
        "match. The full display, each isolated background and the view without OBJ each "
        f"match in {summary['rows']} of {summary['rows']} RGBA pairs. Other memory and other "
        "routes can differ. This is a native reference for a separate XSharp test.", "",
        "## Reproduction", "",
        "Use the [Linux checkpoint verifier](../../../tools/parity/linux_x3_checkpoint.py) with "
        "a private directory outside the checkout. The private recipes, images, state files, ROM "
        "and firmware remain outside Git. A cold start uses four display configurations for "
        "each route sample, normal speed, muted audio and isolated Xvfb sessions. Each group "
        "requires equal WRAM, VRAM, CGRAM, OAM and APURAM hashes on every sampled frame. "
        "Only the first four domains have private binary dumps. The verifier checks their "
        "hashes and reads the pixels directly from the PNGs.", "",
        "```sh",
        "python -B tools/parity/linux_x3_checkpoint.py \"$OUT\" --capture --emulator \"$EMUHAWK\" \\",
        "  --private-recipes \"$RECIPES\" --rom \"$X3_ROM\" --cx4 \"$CX4\"",
        "python -B tools/parity/linux_x3_checkpoint.py \"$OUT\"",
        "python -B tools/parity/linux_x3_checkpoint.py \"$OUT\" --markdown",
        "```", "",
        "The first completed passage observed all ten PC sites throughout the cold boot. "
        "Two further runs stopped advancing at 5787 and 5121. Their partial traces were discarded. "
        "The alternate approved recipe uses the same controller inputs, records state every "
        "advance from 800 through 7280 and enables PC observers on 600–1199 and 5600–6799 only. "
        "This run completed with the same 6,481 state records and exactly the same full CSV, "
        "including the bus observations. It does not independently establish absence of calls "
        "outside the two windows. One separate direct BG2 capture stopped after 1204. "
        "Repeating that arm in a fresh process completed it. The cause of the stalls is unknown.", "",
        "The complete trials agreed byte for byte on 19 tables, 728 PNGs, 728 memory blocks "
        "and 16 receipts. Saved states and process logs are excluded from this comparison.", "",
        "Use a fresh output directory and add `--windowed-taps` when capturing the alternate "
        "route. Pass `--repeat OTHER_DIRECTORY` to compare the tables, private memory dumps, "
        "receipts and PNGs of two complete trials. X11 warnings are counted per process.",
    ]
    return "\n".join(lines) + "\n"


if __name__ == "__main__":
    series.main("X3", TRIALS, analyze, guide)
