"""B355. X3 carrier touchdown, first-free allocation and 15 fragments in the small pool."""

from collections import Counter
from dataclasses import dataclass
from hashlib import sha256
from pathlib import Path

import annotated_routines as asm
from linux_movie_audit import require
from linux_x2_water import u16
import linux_x3_aircraft_trails as capture
from native_obj_order import Submission
from native_probe import Probe
import native_x3_aircraft_replay as flight
from native_x3_aircraft_trails import SLOTS
from native_x3_object_order import check_queues

PARENT, IMPACT, END = 0x0D18, 2357, 2435
CHILDREN = SLOTS[7:22]
DRAW = 0x04BE35
COMMAND_SHA = "8681ab08a59f365bdf5aeffd3f3aad152279c91dfdd6f3ec5660f5da17835d5c"


@dataclass
class Fragment:
    owner: int
    vx: int
    vy: int
    script: int
    first: int = 0
    last: int = 0
    entries: int = 0
    released: int = 0


def record(p, slot):
    return bytes(p.byte(slot+i) for i in range(32))


def seed(value):
    hi = (3*value >> 8) & 255
    return 256*hi + ((hi+value) & 255)


def speeds(image, base):
    return tuple(int.from_bytes(asm.read(image, base+2*j, 2), "little", signed=True) for j in range(8))


def fixture(image, prior=None, holes=SLOTS[7:]):
    p = Probe(image, db=6, d=PARENT)
    if prior is not None:
        require(len(prior) == 8192, "Incomplete pre-impact WRAM")
        for i, byte in enumerate(prior):
            p.put(i, byte)
    else:
        for k, value in ((0, 0x0201), (2, 2), (5, 2690), (7, 0x8E60), (9, 0x1704), (11, 3),
                         (17, 0x0469), (22, 0x8827), (28, 0xFA40), (30, 64)):
            p.put(PARENT+k, value, 2)
        for s in SLOTS:
            if s not in holes:
                p.put(s, 0x0100, 2)  # Low byte alone is insufficient to allocate a record.
        p.put(0x09D6, 0x5160, 2)
    return p


def touchdown(p):
    """Supply only the observed floor result between velocity integration and the branch."""
    p.run(DRAW)
    p.put(PARENT+14, p.byte(PARENT+14) & 127)
    p.run(0x07C3D2, stop=(0x07C3E3,))
    require((p.word(PARENT+8), p.byte(PARENT+7), p.word(PARENT+28)) == (1172, 32, 0xFA40),
            "Different pre-floor motion")
    p.put(PARENT+8, 1174, 2)
    p.put(PARENT+43, 4)
    p.run(0x07C3E7, limit=12000)
    require((p.pc, p.m, p.ix, p.db, p.d, p.word(PARENT), p.byte(PARENT+2)) ==
            (0x07C40C, 8, 8, 6, PARENT, 0x0401, 0), "Carrier did not enter release mode")
    require(DRAW not in p.trace and 0x04D6FB not in p.trace and 0x02D611 not in p.trace,
            "Unexpected airborne path or early RNG")


def visit(p):
    for k in range(6):
        p.put(0xE8+k, 0)
    p.run(0x00DB07, limit=18000)
    return tuple(p.word(0x7C0+2*j) for j in range(p.byte(0xEB)))


def fingerprint(commands):
    out = sha256()
    for t, packet in sorted(commands.items()):
        for a, k in packet:
            out.update(f"{t},{a.owner},{a.queue},{a.x},{a.y},{a.attr},{a.group},{a.pose},{a.bias},{k}\n".encode())
    return out.hexdigest()


def trajectory(f, age):
    return 2690*256 + age*f.vx, 1174*256 - age*f.vy + 24*age*(age+1)


def replay(image, lows=None):
    """Run one uninterrupted pool, including the seven older owners when the input exists."""
    p = fixture(image, lows[IMPACT-1] if lows else None)
    touchdown(p)
    require((p.x, p.a & 255, p.p & 3, p.word(0x09D6), p.trace.count(0x02D8C1)) ==
            (0xB8, 16, 3, 0xF454, 15), "Different end of producer loop")
    if lows:
        for t in range(IMPACT, IMPACT+3):
            if t > IMPACT:
                p.put(PARENT+14, p.byte(PARENT+14) & 127)
                p.run(0x07C434)
            require(record(p, PARENT) == lows[t][PARENT:PARENT+32], f"Body retirement {t}")
    value = p.word(0x09D6)
    x_table, y_table = speeds(image, 0x06DAE6), speeds(image, 0x06DAF6)
    group = int.from_bytes(asm.read(image, 0x3F8075, 3), "little")
    fragments = {}
    for i, s in enumerate(CHILDREN, start=2):
        require((p.word(s), p.word(s+10), p.word(s+17), p.byte(s+22)) ==
                (1, 0x2B + (i << 8), 0x0469, 39), "Allocation order or copied fields")
        value = seed(value)
        vx = x_table[(value & 14)//2]
        value = seed(value)
        vy = y_table[(value & 14)//2]
        script = group + u16(asm.read(image, group+2*i, 2), 0)
        fragments[s] = Fragment(s, vx, vy, script)
    commands, stats = {}, Counter()
    for t in range(IMPACT, END+1):
        age = t-IMPACT
        for addr, default in ((0x1E5D, 2560), (0x1E60, 1024), (0x09CB, 0)):
            p.put(addr, u16(lows[t], addr) if lows else default, 2)
        if lows:
            for addr in (0x1F5D, 0x09E9):
                p.put(addr, lows[t][addr])
        queued = tuple(s for s in visit(p) if s in CHILDREN)
        require(p.trace.count(DRAW) == (0 if age else 30) and p.word(0x09D6) == value == 0xD89A,
                f"Unexpected pool draw count or seed {t}")
        if lows:
            # Another producer claims $1818 at 2414. It never touches the tracked interval.
            for s in SLOTS if t < 2414 else CHILDREN:
                require(record(p, s) == lows[t][s:s+32], f"Record {t} at {s:04X}")
                stats["records"] += 1
        packet = []
        for i, (s, f) in enumerate(fragments.items()):
            if f.released:
                require(not p.word(s), f"Unexpected reuse at {t}")
                continue
            bit = (s-0x1818) & 32
            px, py = trajectory(f, max(0, age-1))
            if not (-64 <= (px >> 8)-2560 < 320 and -64 <= (py >> 8)-1024 < 288):
                require(not p.word(s) and p.byte(s+16) == age and
                        (p.word(s+5), p.word(s+8)) == (px >> 8, py >> 8), f"Release {t}")
                f.released = t
                continue
            x, y = trajectory(f, age)
            flags = 0x41 if age and f.vy <= 48*(age-1) else 1
            require((p.word(s), p.byte(s+4), p.word(s+5), p.byte(s+7), p.word(s+8), p.word(s+10),
                     p.byte(s+16), p.word(s+17), p.byte(s+19), p.word(s+20), p.word(s+22),
                     p.word(s+26), p.word(s+28), p.word(s+30)) ==
                    (256+flags, x & 255, x >> 8, y & 255, y >> 8, 0x2B + 256*bit, age, 0x0469,
                     16-age%16, f.script & 65535, 39+256*(137+i), f.vx & 65535,
                     (f.vy-48*age) & 65535, 48), f"Motion or script {t} at {s:04X}")
            stats["live"] += 1
            if not age or bool(age & 1) == bool(bit):
                continue
            stats["attempts"] += 1
            if not (-32 <= (x >> 8)-2560 < 288 and -32 <= (y >> 8)-1024 < 256):
                continue
            packet.append((Submission(s, 4, x >> 8, y >> 8, 105, 39, 137+i, 0), 43+256*bit))
            f.first = f.first or t
            f.last = t
            f.entries += 1
        require(queued == tuple(a.owner for a, _ in packet), f"Queue order {t}")
        commands[t] = tuple(packet)
    require(all(f.released for f in fragments.values()), "Unbounded fragment")
    return tuple(fragments.values()), commands, stats


def observed(command):
    return tuple((a, kind) for a, kind in zip(command.actors, command.kinds, strict=True)
                 if kind & 255 == 0x2B and a.group == 0x27)


def verify(base, image):
    root = Path(base)
    observer = capture.receipt(root)
    require(observer["low"] == "e7fe057abc29de35607ee9aa982b322449c0710eb4e7f309d4160a2d04d0bc70" and
            observer["events"] == "93d7903c899f073c21b4233ba1fd3f06865c1e50e105a9e015168436437c6d84",
            "Different neutral callback run")
    lows = {t: (root/"held"/f"{t}-LOW.bin").read_bytes() for t in range(IMPACT-1, END+1)}
    for t in range(IMPACT-1, capture.LAST+1):
        data = (root/"trails"/f"{t}-LOW.bin").read_bytes()
        require(data[CHILDREN.start:CHILDREN.stop] == lows[t][CHILDREN.start:CHILDREN.stop],
                f"Neutral and held slots differ {t}")
    rows = [r for r in observer["rows"] if r["frame"] == IMPACT]
    require(len(rows) == 30 and u16(lows[IMPACT], 0x09D6) == 0xD89A and lows[IMPACT][PARENT+43] == 4,
            "Different touchdown")
    for j, row in enumerate(rows):
        slot = CHILDREN[j//2] if j & 1 else PARENT
        require((row["site"], row["d"], row["slot"], row["caller"], row["rng"], row["w2"],
                 row["logic"], row["divider"], row["camx"], row["camy"]) ==
                (0x02D8C1 if j & 1 else 0x02D859, PARENT, slot, 0x02D9D1, 0xF454, 0x2B02+j//2,
                 104, 115, 2560, 1022), f"Allocation callback {j}")
        if j & 1:
            require(not u16(lows[IMPACT-1], slot), "Expected an unused activity word")
        else:
            require((row["wx"], row["wy"], row["id"], row["queue"], row["attr"], row["group"]) ==
                    (2690, 1174, 0x0317, 4, 105, 39), "Unexpected source fields")
    fragments, expected, stats = replay(image, lows)
    for name in ("held", "normal"):
        folder = root/name
        run = capture.flight.receipt(folder, advance=name == "held")
        if name == "held":
            require(run["low"] == "09970cece65b3e13beec58f0decde75584c3f918e1fcae45cd25ad4983522aa9",
                    "Different held WRAM")
        shown, _, _ = flight.stream(folder, image, run)
        for t in range(IMPACT-1, END+3):
            cmd = shown[t+1]
            require(cmd.start == t and observed(cmd) == expected.get(t, ()), f"{name} packet {t}")
            if t in expected and name == "held":
                check_queues(cmd, lows[t])
        require(fingerprint({t: observed(shown[t+1]) for t in expected}) == COMMAND_SHA, "Packet fingerprint")
    return fragments, expected, stats
