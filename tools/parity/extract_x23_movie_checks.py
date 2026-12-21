"""Build small, reviewable measurements from private low-WRAM captures."""
import csv
import hashlib
import json
import struct
import sys
import zipfile
from pathlib import Path

from capture_bizhawk_movie import ROM_SHA1, X3_SHA1, sha256

MOVIES = [
    "Frost Shield", "Tornado Fang",
    "Moth Stage (begin with neons)", "Moth Stage (begin with burner)",
    "Moth Stage (reaching the capsule)", "Moth Stage (capsule)", "Moth Stage (slope jumps)",
    "Catfish Stage (begin)", "Catfish Stage (neons to heart tank)",
    "Catfish Stage (heart tank)", "Catfish Stage (climbing to body armor)",
]
# Window boundaries use post-input frame numbers. Cut before a terrain
# correction or retirement unless the contact is a deliberate test input.
WINDOWS = {
    "Tornado Fang": [(276, 396, 0), (467, 589, 1), (467, 589, 2),
                     (643, 740, 0), (1343, 1517, 0), (1420, 1601, 1), (1508, 1623, 2)],
    "Frost Shield": [(168, 341, 0), (573, 719, 0), (583, 785, 1)],
}


def attachment(scene, base, player, actor):
    # X3 weapon dispatch precedes terrain pushout. Fall $08/02 and slide
    # $12 integrate signed speeds. Entry/recovery poses can retain unused speeds.
    x, y = (struct.unpack_from("<H", player, offset)[0] for offset in (5, 8))
    if player[2] == 0x12 or player[2:4] == bytes((8, 2)):
        previous = base - 8192 + 0x9D8
        vx, vy = struct.unpack_from("<hh", player, 26)
        x, y = ((int.from_bytes(scene[previous+j:previous+j+3], "little") + v) >> 8
                for j, v in ((4, vx), (7, -vy)))
    return [x, y, struct.unpack_from("<H", actor, 5)[0], struct.unpack_from("<H", actor, 8)[0]]


def camera_transitions(scene, movie):
    """Retain the first follow state and every changed or unfinished scroll request."""
    def sample(frame):
        return memoryview(scene)[frame * 8192:(frame + 1) * 8192]

    def word(row, offset):
        return struct.unpack_from("<H", row, offset)[0]

    def bounds(row):
        return tuple(word(row, k) for k in (0x1E66, 0x1E68, 0x1E6A, 0x1E6C,
                                            0x1E6E, 0x1E70, 0x1E78, 0x1E7E))

    def scene_request(before, after):
        # $13:C179 pins the capsule before scroll, $05:C9E6 restores it.
        for a in range(0xD58, 0x10D8, 64):
            if before[a] and after[a] and before[a+10] == after[a+10]:
                if after[a+10] == 0x4D and (before[a+2], after[a+2]) == (2, 4):
                    return 1
                if after[a+10] == 0x5C and (before[a+1], after[a+1]) == (2, 4):
                    return 2
        return 0

    previous = None
    for frame in range(len(scene) // 8192):
        row = sample(frame)
        if word(row, 0x1E62) != 2:
            continue
        current = bounds(row)
        if previous is None or previous != current or current[:4] != current[4:]:
            before = sample(frame - 1) if previous else row
            yield [movie, frame, int(row[0x9CC] != before[0x9CC]), scene_request(before, row),
                   *(word(row, k) for k in (0x1E5D, 0x1E60, 0x9DD, 0x9E0, 0x9FA, 0x9FC)), *current]
        previous = current


def x2_clock_summary(scene, rows, movie):
    """Count dispatcher holds, including in-progress updates across interrupts."""
    count = len(rows) - 1
    holds = active = lag = pending = yielded = player = camera = 0
    memory = memoryview(scene)
    for frame in range(1, count + 1):
        index = frame * 8192
        before, after = memory[index-8192:index], memory[index:index+8192]
        if before[0x9CB] != after[0x9CB]:
            continue
        if (after[0x9CF] - before[0x9CF]) % 256 != 1 or before[0x9CC] != after[0x9CC]:
            raise ValueError(f"{movie} at {frame}: unexpected X2 interrupt or gameplay clock")
        holds += 1
        active += int(after[0x9D9] == 2)
        lag += int(rows[frame]["lag"])
        pending += int(before[0x9CE] == 255)
        # $00:963B dispatches an action, $00:963E calls the one-tick yield.
        if before[0x30:0x32] == bytes((2, 1)) and before[0x13C:0x13E] == bytes.fromhex("4096"):
            yielded += 1
        elif before[0x30] != 3 or before[0x13C:0x13E] != bytes.fromhex("3d96"):
            raise ValueError(f"{movie} at {frame}: unexpected X2 task boundary")
        player += int(before[0x9D8:0xA98] != after[0x9D8:0xA98])
        camera += int(before[0x1E5D:0x1E62] != after[0x1E5D:0x1E62])
    return [movie, count, holds, active, lag, pending, yielded, player, camera]


def clock_summary(scene, rows, movie):
    """Count observed X3 logic holds without prescribing a replay schedule."""
    count = len(rows) - 1
    holds = dispatched = flags = exceptions = 0
    memory = memoryview(scene)
    for frame in range(1, count + 1):
        index = frame * 8192
        before, after = memory[index-8192:index], memory[index:index+8192]
        pending = before[0x9CE] == 0xFF
        if before[0x9CB] != after[0x9CB]:
            exceptions += int(pending)
            continue
        holds += 1
        dispatched += int(after[0x9D9] == 2)
        flags += int(rows[frame]["lag"])
        if not pending or (after[0x9CF] - before[0x9CF]) % 256 != 1:
            raise ValueError(f"{movie} at {frame}: unexpected interrupt clock")
        for start, end in ((0x9CC, 0x9CD), (0x9D6, 0xA98), (0xD58, 0x12D8),
                           (0x1818, 0x1D18), (0x1E5D, 0x1E62), (0x1E66, 0x1E80)):
            if before[start:end] != after[start:end]:
                raise ValueError(f"{movie} at {frame}: changed range {start:X}..{end-1:X} during logic hold")
    return [movie, count, holds, dispatched, flags, exceptions]


def task_boundaries(scene, movie):
    """Inspect live return paths at pending interrupts, never pace playback."""
    # $03:8EB3 and $03:8EF9 walk six word-pointer queues indexed by $0E.
    queues = {0x8EC5: 0, 0x8EDC: 1, 0x8EF3: 2, 0x8F0B: 3, 0x8F22: 4, 0x8F39: 5}
    fixed = {0x8F4E: 0xB08, 0x8F5E: 0xB28, 0x8F6E: 0xAE8, 0x8FEB: 0x9D8}
    memory = memoryview(scene)
    for offset in range(0, len(scene) - 8192, 8192):
        ram = memory[offset:offset+8192]
        if ram[0x9CE] != 255 or ram[0x9D9] != 2:
            continue
        frame = offset // 8192
        held = ram[0x9CB] == memory[offset + 8192 + 0x9CB]
        prefix = [movie, frame, int(held)]
        if ram[0x30:0x32] == b"\x02\x01" and ram[0x13C:0x13E] == b"\x8E\x99":
            yield prefix + ["yielded", "", "", "", ""]
            continue
        if ram[0x30] != 3 or ram[0x137:0x13E] != bytes.fromhex("5cdd005c9c8b99"):
            raise ValueError(f"{movie} at {frame}: unexpected gameplay stack")
        inner, outer = struct.unpack_from("<HH", ram, 0x132)
        if inner == 0x8DEF and ram[0x134] == 3:
            # JSL $7E:26A0 saves a bank byte and the caller saved P.
            yield prefix + ["wram", "8DEF", "", "", ""]
            continue
        if inner in queues:
            group = queues[inner]
            index = ram[0x0E]
            if not index < ram[0xE8 + group] <= 32:
                raise ValueError(f"{movie} at {frame}: invalid sprite queue index")
            slot, = struct.unpack_from("<H", ram, 0x700 + group * 64 + index * 2)
            expected = 0x8DD9 if group < 3 else 0x8DE2
            kind = "list"
        elif inner in fixed:
            slot = fixed[inner]
            expected = 0x8DDF if slot == 0x9D8 else 0x8DDC
            kind = "fixed"
        else:
            raise ValueError(f"{movie} at {frame}: unknown sprite return {inner:X}")
        if outer != expected or not 0 < slot < len(ram) - 10:
            raise ValueError(f"{movie} at {frame}: invalid sprite caller or slot")
        yield prefix + [kind, f"{outer:04X}", f"{inner:04X}", f"{slot:04X}", f"{ram[slot + 10]:02X}"]


# Post-input frames, from arm activation into the first subsequent dash or kick.
NEON_WINDOWS = {
    "Moth Stage (begin with neons)": [(428, 461), (474, 509)],
    "Catfish Stage (neons to heart tank)": [(380, 406), (535, 562)],
    "Catfish Stage (climbing to body armor)": [(205, 257), (832, 860)],
}


def extract(root, output):
    clocks = []
    x2_clocks = []
    boundaries = []
    camera = []
    recovery = []
    scans = []
    shields = []
    drills = []
    launches = []
    frost_launches = []
    crabs = []
    debris = []
    shells = []
    trails = []
    shards = []
    neon = []
    manifest = []
    samples = []
    for name in MOVIES:
        folder = root / name
        meta = json.loads((folder / "metadata.json").read_bytes())
        game = "x2" if name.startswith("Moth") else "x3"
        scene = (folder / "scene-memory.bin").read_bytes()
        count = meta["input_frames"]
        if name in NEON_WINDOWS:
            with zipfile.ZipFile(folder / "source.bk2") as movie:
                inputs = [s[4:16] for s in movie.read("Input Log.txt").decode("utf-8-sig").splitlines()
                          if s.startswith("|")]
            with (folder / "frames.csv").open() as stream:
                rows = list(csv.DictReader(stream))
            for trigger, end in NEON_WINDOWS[name]:
                for i in range(trigger - 1, end + 1):
                    row = rows[i]
                    if int(row["frame"]) != i or len(inputs) != count:
                        raise ValueError("Input and frame logs do not align")
                    base = i * 8192
                    advanced = scene[base + 0x9CB] != scene[base - 8192 + 0x9CB]
                    if not advanced and (inputs[i-1] != inputs[i-2] or
                                         scene[base+0x9D8:base+0xA98] != scene[base-8192+0x9D8:base-8192+0xA98]):
                        raise ValueError(f"{name} at {i}: pending input or partial player update")
                    neon.append([game, trigger, i, inputs[i-1],
                                 *(row[k] for k in ("state", "substate", "x", "y", "vx", "vy")),
                                 int(advanced), struct.unpack_from("<H", scene, base+0x9EC)[0],
                                 scene[base+0x9EB]])
        if (meta["movie"] != name + ".bk2" or meta["header"]["Core"] != "BSNESv115+" or
                meta["rom_sha1"] != (ROM_SHA1 if game == "x2" else X3_SHA1) or
                meta["movie_sha256"] != sha256(folder / "source.bk2") or
                meta["scene_memory"]["layout"] != game + "-usa-low-wram-v1" or
                hashlib.sha256(scene).hexdigest().upper() != meta["scene_memory"]["sha256"] or
                len(scene) != (count + 1) * 8192 or sha256(folder / "frames.csv") != meta["trace_sha256"]):
            raise ValueError(f"Inconsistent capture for {name}")
        with (folder / "frames.csv").open() as stream:
            rows = list(csv.DictReader(stream))
        if [int(row["frame"]) for row in rows] != list(range(count + 1)):
            raise ValueError(f"Frame gap in {name}")
        if game == "x3":
            clocks.append(clock_summary(scene, rows, name))
            boundaries.extend(task_boundaries(scene, name))
        else:
            x2_clocks.append(x2_clock_summary(scene, rows, name))
        if name.startswith("Catfish Stage"):
            camera.extend(camera_transitions(scene, name))
        manifest.append(dict(movie=meta["movie"], game=game, stage=int(rows[0]["stage"]),
                             core=meta["header"]["Core"], inputs=count,
                             lag_flags=sum(int(row["lag"]) for row in rows[1:]),
                             movie_sha256=meta["movie_sha256"], scene_sha256=meta["scene_memory"]["sha256"]))
        if name in ("Tornado Fang", "Frost Shield"):
            frost = name == "Frost Shield"
            target = frost_launches if frost else launches
            weapon_ids = (13, 22) if frost else (14,)
            # $02:D8C6 chooses a free slot. $01:8B99 replaces the pixel words only.
            for frame in range(1, count + 1):
                base = frame * 8192
                player = scene[base + 0x9D8:base + 0xA18]
                for n in range(9):
                    pos = base + 0x10D8 + 64 * n
                    shot = scene[pos:pos+64]
                    old = scene[pos-8192:pos-8192+64]
                    if shot[0] and shot[10] in weapon_ids and not old[0]:
                        target.append([frame, n, player[23] & 127, (player[17] >> 6) & 1,
                                       int.from_bytes(player[4:7], "little"), int.from_bytes(player[7:10], "little"),
                                       old[4], old[7], int.from_bytes(shot[4:7], "little"),
                                       int.from_bytes(shot[7:10], "little"), shot[10] if frost else shot[11]])
        if name == "Tornado Fang":
            # $07:B889 emits shell images 13..16. At $07:B7CB body images
            # 17..20 coexist with pieces left over from the second shell.
            for start, owner, image in [(1435, 0xD58, 13), (1510, 0xE18, 13), (1539, 0xE18, 17)]:
                previous = (start - 1) * 8192
                seed = struct.unpack_from("<H", scene, previous + 0x9D6)[0]
                final = struct.unpack_from("<H", scene, previous + 8192 + 0x9D6)[0]
                for n in range(40):
                    address = 0x1818 + n * 32
                    prior = scene[previous+address:previous+address+32]
                    for age in range(100):
                        base = (start + age) * 8192
                        piece = scene[base+address:base+address+32]
                        if not piece[0] or piece[10] != 43 or (piece[23] & 127) not in range(image, image + 4):
                            break
                        assert not prior[0] and piece[22] == 32
                        shells.append([start, n, age, seed, final, prior[4], prior[7],
                                       *struct.unpack_from("<H", scene, start*8192 + owner + 5),
                                       *struct.unpack_from("<H", scene, start*8192 + owner + 8),
                                       *struct.unpack_from("<H", scene, base+0x1E5D),
                                       *struct.unpack_from("<H", scene, base+0x1E60),
                                       int.from_bytes(piece[4:7], "little"), int.from_bytes(piece[7:10], "little"),
                                       *struct.unpack_from("<hh", piece, 26), piece[23] & 127,
                                       int(bool(piece[14] & 128)), (piece[17] >> 6) & 1, piece[17] >> 7])
                    else:
                        raise ValueError("Shell piece did not retire")
            # Two stationary Crablaster bodies, up to offscreen removal / lethal contact.
            for start, end, address, slots in [(1300, 1514, 0xD58, (0,)), (1365, 1538, 0xE18, (1, 2))]:
                for frame in range(start, end + 1):
                    base = frame * 8192
                    body = scene[base + address:base + address + 64]
                    assert body[10] == 17 and body[32:34] == bytes.fromhex("C3BD")
                    # Expected contact only. The engine computes the hit and selects the receiver.
                    impact = any(scene[base + 0x10D9 + n * 64] in (6, 8) for n in slots)
                    ring = scene[base + 0x1318:base + 0x1358]
                    linked = ring[39] & 127 if ring[0] and ring[1] and ring[10:12] == bytes([9, 1]) and int.from_bytes(ring[62:], "little") == address else 0
                    crabs.append([start, frame, int(impact), body[39] & 127, body[48], body[58], body[59],
                                  body[23] & 127, body[19], body[55], body[2], linked, *struct.unpack_from("<H", body, 5),
                                  *struct.unpack_from("<H", body, 8), *struct.unpack_from("<hh", body, 26),
                                  scene[base + 0x9CC], ring[23] & 127 if linked else 0, ring[19] if linked else 0])
            # Effect $10 shares its dispatcher with other sheets. Sheet $13,
            # script $8DB0 identifies the drill debris, including overlapping slots.
            for frame in range(1, count + 1):
                base = frame * 8192
                for slot in range(0x1818, 0x1D18, 32):
                    pos = base + slot
                    if not scene[pos] or scene[pos+10] != 0x10 or scene[pos+22] != 0x13:
                        continue
                    if scene[pos+20:pos+22] != bytes.fromhex("B08D") or scene[pos+19] != 2:
                        continue
                    for age in range(32):
                        at = pos + age * 8192
                        actor = scene[at:at+32]
                        if not actor[0] or actor[10] != 0x10 or actor[22] != 0x13:
                            break
                        debris.append([frame, slot, age, *struct.unpack_from("<H", actor, 5),
                                       *struct.unpack_from("<H", actor, 8), (actor[17] >> 6) & 1,
                                       actor[23] & 127, actor[19]])
                    else:
                        raise ValueError(f"Unbounded drill effect at {frame}")
            with zipfile.ZipFile(folder / "source.bk2") as movie:
                pads = [s[4:16] for s in movie.read("Input Log.txt").decode("utf-8-sig").splitlines()
                        if s.startswith("|")]
            for start, end in ((784, 1202), (1820, 1884)):
                for frame in range(start, end + 1):
                    base = frame * 8192
                    actor = scene[base+0x10D8:base+0x1118]
                    player = scene[base+0x9D8:base+0xA18]
                    if actor[10] != 0x17 or not actor[0]:
                        raise ValueError(f"Missing charged drill at {frame}")
                    drills.append([start, frame, int("Y" in pads[frame-1]), player[23] & 127,
                                   int(bool(player[17] & 64)), actor[1], actor[23] & 127,
                                   actor[55], actor[58], actor[59],
                                   struct.unpack_from("<H", scene, base+0x1FC9)[0] & 0x3FFF] + attachment(scene, base, player, actor))
        if name == "Frost Shield":
            # $06:Dxxx contact records (signed center and unsigned half extents).
            # $01:D88B starts a pickup. Include the release and first free tick.
            start = None
            for frame in range(len(scene) // 8192):
                base = frame * 8192
                active = scene[base+0x1F4F] == 127 and scene[base+0x1F25] != 0
                if start is None and active:
                    start = frame
                    release = None
                if start is not None:
                    if not active and release is None:
                        release = frame
                    recovery.append([start, frame, scene[base+0x9FF] & 127, scene[base+0x1FD2],
                                     scene[base+0x153F], scene[base+0x1F25], scene[base+0x1F35]])
                    if release is not None and frame > release:
                        start = None
            bounds = {0xD14D: (0, -12, 12, 4), 0xD17D: (12, 0, 12, 6),
                      0xD173: (12, 12, 12, 12), 0xD1F9: (0, 0, 8, 8)}
            for frame in (*range(2969, 2974), *range(3134, 3138)):
                base = (frame - 1) * 8192
                arm = scene[base+0x10D8:base+0x1118]
                if arm[2] != 4 or not arm[14] or arm[48]:
                    raise ValueError(f"Shield scan disabled at {frame}")
                for slot in range(8):
                    at = base + 0x1318 + slot * 64
                    shot = scene[at:at+64]
                    if not shot[0]:
                        continue
                    dx, dy, w, h = bounds[struct.unpack_from("<H", shot, 32)[0]]
                    x, y = (struct.unpack_from("<H", shot, j)[0] - struct.unpack_from("<H", arm, j)[0]
                            for j in (5, 8))
                    scans.append([frame, int(bool(arm[17] & 64)), slot, shot[10], shot[40],
                                  int(bool(shot[0] & 64)), x + (-dx if shot[17] & 64 else dx),
                                  y + (-dy if shot[17] & 128 else dy), w, h, int(not scene[at+8192])])
            for start, end in ((2760, 3275), (3508, 3643), (3819, 4192), (4573, 5056), (5294, 5462)):
                for frame in range(start, end + 1):
                    base = frame * 8192
                    actor = scene[base+0x10D8:base+0x1118]
                    player = scene[base+0x9D8:base+0xA18]
                    shards_alive = sum(bool(scene[j]) and scene[j+10] == 0x37
                                       for j in range(base+0x1818, base+0x1D18, 32))
                    if actor[10] != 0x16 or not actor[0] or shards_alive != scene[base+0xA82]:
                        raise ValueError(f"Unexpected shield or fragment population at {frame}")
                    clock = base + 0x9CC
                    # With $1F35 set the weapon dispatcher follows the item pass.
                    tick = scene[clock] != scene[clock-8192] and not scene[base+0x1F25]
                    shields.append([start, frame, int(tick), player[23] & 127,
                                    int(bool(player[17] & 64)), actor[1], actor[2], actor[23] & 127,
                                    actor[19], int(bool(actor[14] & 128)), shards_alive,
                                    struct.unpack_from("<H", actor, 58)[0]] + attachment(scene, base, player, actor))
            # The detached ice at $1118 runs over a flat floor. $18D8
            # retains the previous slot fractions while tracking its parent.
            for frame in range(4976, 5032):
                base = frame * 8192
                child = scene[base+0x1118:base+0x1158]
                effect = scene[base+0x18D8:base+0x18F8]
                if frame < 5024:
                    effect = bytes(32)  # Slot still belongs to unrelated effects.
                if child[10] != 0x21 or child[2] != 12 or (effect[0] and
                        (effect[10] != 16 or effect[2] != 18 or effect[12:14] != bytes((24, 17)))):
                    raise ValueError(f"Unexpected Frost trail at {frame}")
                trails.append([frame, scene[base+0x9CC], child[43],
                               int.from_bytes(child[4:7], "little"), int.from_bytes(child[7:10], "little"),
                               *struct.unpack_from("<hh", child, 26), int(bool(effect[0])), effect[14] >> 7,
                               effect[23] & 127, effect[19], int.from_bytes(effect[4:7], "little"),
                               int.from_bytes(effect[7:10], "little")])
            for start, selector in ((291, 4), (3166, 14)):
                for slot in range(40):
                    offset = 0x1818 + slot * 32
                    pos = start * 8192 + offset
                    if scene[pos+10] != 0x37 or not scene[pos] or scene[pos+16]:
                        continue
                    prior = scene[pos-8192:pos-8192+32]
                    source = start * 8192 + 0x10D8
                    assert not prior[0] and scene[source+10] in (13, 22)
                    for age in range(150):
                        at = pos + age * 8192
                        effect = scene[at:at+32]
                        if not effect[0]:
                            break
                        if effect[10] != 0x37 or effect[16] != age:
                            raise ValueError(f"Unexpected fragment at {start+age} slot {slot}")
                        shards.append([start, slot, age, selector, effect[23] & 127, effect[14] >> 7,
                                       int.from_bytes(effect[4:7], "little"), int.from_bytes(effect[7:10], "little"),
                                       *struct.unpack_from("<hh", effect, 26),
                                       *struct.unpack_from("<H", scene, start*8192-8192+0x9D6),
                                       prior[4], prior[7], *struct.unpack_from("<H", scene, source+5),
                                       *struct.unpack_from("<H", scene, source+8), (scene[source+17] >> 6) & 1,
                                       *struct.unpack_from("<H", scene, at-offset+0x1E5D),
                                       *struct.unpack_from("<H", scene, at-offset+0x1E60), (effect[17] >> 6) & 1])
                    else:
                        raise ValueError("Frost fragment did not retire")
        for start, end, slot in WINDOWS.get(name, []):
            for i in range(start, end + 1):
                pos = i * 8192 + 0x10D8 + 64 * slot
                b = scene[pos:pos+64]
                if not b[0] or b[10] != (13 if name == "Frost Shield" else 14):
                    raise ValueError(f"Unexpected projectile in {name} frame {i}, slot {slot}")
                clock = i * 8192 + 0x9CC
                held = scene[clock] == scene[clock - 8192]
                # Ordinary shots see the gate before this update's item pass.
                if name == "Frost Shield":
                    held |= bool(scene[(i-1)*8192 + 0x1F25])
                samples.append([start, slot, i, int(held), b[10], b[11], (b[17] >> 6) & 1,
                                int.from_bytes(b[4:7], "little"), int.from_bytes(b[7:10], "little"),
                                *struct.unpack_from("<hh", b, 26), b[2], b[23] & 127, b[48],
                                struct.unpack_from("<H", scene, (i-1)*8192 + 0x1E5D)[0],
                                struct.unpack_from("<H", scene, (i-1)*8192 + 0x1E60)[0],
                                int(bool(b[14])), b[1]])
    output.mkdir(parents=True, exist_ok=True)
    with (output / "frost-launches.csv").open("w", newline="") as stream:
        writer = csv.writer(stream, lineterminator=chr(10))
        writer.writerow("frame slot image right playerX playerY priorX priorY shotX shotY weapon".split())
        writer.writerows(frost_launches)
    with (output / "drill-launches.csv").open("w", newline="") as stream:
        writer = csv.writer(stream, lineterminator=chr(10))
        writer.writerow("frame slot image right playerX playerY priorX priorY shotX shotY variant".split())
        writer.writerows(launches)
    with (output / "crablaster-shell.csv").open("w", newline="") as stream:
        writer = csv.writer(stream, lineterminator=chr(10))
        writer.writerow("start slot age seed final priorX priorY bodyX bodyY cameraX cameraY x y vx vy image visible right upsideDown".split())
        writer.writerows(shells)
    with (output / "crablaster.csv").open("w", newline="") as stream:
        writer = csv.writer(stream, lineterminator=chr(10))
        writer.writerow("start frame impact hp drill broken covered image remaining timer phase ringHP x y vx vy clock ringImage ringRemaining".split())
        writer.writerows(crabs)
    with (output / "drill-debris.csv").open("w", newline="") as stream:
        writer = csv.writer(stream, lineterminator=chr(10))
        writer.writerow("start slot age x y right image remaining".split())
        writer.writerows(debris)
    with (output / "health-recovery.csv").open("w", newline="") as stream:
        writer = csv.writer(stream, lineterminator=chr(10))
        writer.writerow("start frame hp capacity remaining gate late".split())
        writer.writerows(recovery)
    (output / "movies.json").write_text(json.dumps(manifest, indent=2) + chr(10), encoding="utf-8")
    with (output / "projectiles.csv").open("w", newline="") as stream:
        writer = csv.writer(stream, lineterminator=chr(10))
        writer.writerow("start slot frame held actor variant right x y vx vy phase image disabled cameraX cameraY visible routine".split())
        writer.writerows(samples)
    with (output / "neons.csv").open("w", newline="") as stream:
        writer = csv.writer(stream, lineterminator=chr(10))
        writer.writerow("game trigger frame input state substate x y vx vy advanced script remaining".split())
        writer.writerows(neon)
    with (output / "frost-fragments.csv").open("w", newline="") as stream:
        writer = csv.writer(stream, lineterminator=chr(10))
        writer.writerow("start slot age selector image visible x y vx vy seed priorX priorY sourceX sourceY facing cameraX cameraY right".split())
        writer.writerows(shards)
    with (output / "frost-trail.csv").open("w", newline="") as stream:
        writer = csv.writer(stream, lineterminator=chr(10))
        writer.writerow("frame clock terrain x y vx vy active visible image remaining effectX effectY".split())
        writer.writerows(trails)
    with (output / "shield-scan.csv").open("w", newline="") as stream:
        writer = csv.writer(stream, lineterminator=chr(10))
        writer.writerow("frame right slot id response excluded dx dy halfWidth halfHeight cleared".split())
        writer.writerows(scans)
    with (output / "charged-shield.csv").open("w", newline="") as stream:
        writer = csv.writer(stream, lineterminator=chr(10))
        writer.writerow("start frame tick playerImage right routine phase image remaining visible shards timer requestedX requestedY actorX actorY".split())
        writer.writerows(shields)
    with (output / "x2-clock-summary.csv").open("w", newline="") as stream:
        writer = csv.writer(stream, lineterminator=chr(10))
        writer.writerow(("movie inputs dispatcherHolds holdsAfterDispatch inputLagDuringHolds "
                         "pendingBeforeHold yieldedBeforeHold playerBlockChanged scrollBlockChanged").split())
        writer.writerows(x2_clocks)
    with (output / "clock-summary.csv").open("w", newline="") as stream:
        writer = csv.writer(stream, lineterminator=chr(10))
        writer.writerow("movie inputs logicHolds holdsAfterDispatch inputLagDuringHolds pendingButAdvanced".split())
        writer.writerows(clocks)
    with (output / "task-boundaries.csv").open("w", newline="") as stream:
        writer = csv.writer(stream, lineterminator=chr(10))
        writer.writerow("movie sample nextHeld path callerReturn emitReturn slot id".split())
        writer.writerows(boundaries)
    with (output / "camera-limits.csv").open("w", newline="") as stream:
        writer = csv.writer(stream, lineterminator=chr(10))
        writer.writerow(("movie frame update scene cameraX cameraY playerX playerY previousX previousY "
                         "left right top bottom requestLeft requestRight requestTop requestBottom").split())
        writer.writerows(camera)
    with (output / "charged-drill.csv").open("w", newline="") as stream:
        writer = csv.writer(stream, lineterminator=chr(10))
        writer.writerow("start frame shot playerImage right routine image age uploads wallTicks energy requestedX requestedY actorX actorY".split())
        writer.writerows(drills)
    print(len(samples), "projectile samples from", sum(m["inputs"] for m in manifest), "inputs")


if __name__ == "__main__":
    extract(Path(sys.argv[1]), Path(sys.argv[2]))
