"""X2 USA Slidame field closure, interrupted tear-down and ordered foreground reset."""

from copy import deepcopy
from hashlib import sha256
import json
import os
from pathlib import Path
from struct import unpack
import sys
import unittest
from unittest.mock import patch

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import ROOT, load_game, read
from native_layouts import GAMES, pointer_rows
from test_x2_slidame_pressure import BODY, FIELDS, LEFT, RIGHT, SIDES, SMALL, markers, point, setup


def encounter(image, pair):
    stage, marker = pair
    p = setup(image, stage, marker, dx=-73, dy=0)
    row = pointer_rows(image, GAMES["X2"])[stage]
    p.put(0x09C5, row[3], 3)
    p.put(0x09C8, row[8], 3)
    p.put(0x1FEC, row[3] >> 16)
    return p


def visit(p, t):
    for a in (0xE9, 0xEA, 0x9D3, 0xA4, 0xA5, 0xA6, 0xA7, 0x1F38):
        p.put(a, 0)
    p.put(0x09CC, t & 255)
    maps = []
    writer = p._write

    def capture(address, value, bits):
        if p.trace[-1] == 0x2AA8C4:
            if bits != 16 or address != 0x7E2800 + p.x:
                raise ValueError("Unexpected foreground write")
            maps.append((p.word(0), p.word(2), value))
        writer(address, value, bits)

    with patch.object(p, "_write", capture):
        p.run(0x00CED7, stop={0x00CEF1}, limit=60000)
        pcs = list(p.trace)
        p.run(0x00CF2F, stop={0x00CF3C}, limit=20000)
        pcs.extend(p.trace)
    return pcs, maps


def digest(rows):
    body = "\n".join(",".join(map(str, row)) for row in rows)
    return sha256(body.encode("ascii")).hexdigest().upper()

# Visits relative to admission of the event, plus the injected logic-clock seed.
# Variant 2 uses the phase of the stage 09 reference, the others share the Intro control.
RISE = (105, 154, 175, 175, 212)
GROUPS = (16, 33, 40, 40, 40)
CLOCK = (51, 51, 115, 51, 51)


def map_state(cells):
    values = sorted((*key, value) for key, value in cells.items())
    return [len(cells), *unpack(">8i", bytes.fromhex(digest(values)))]


def raw(p, address):
    return p.byte(address - 1) | p.word(address) << 8



INTERRUPT = (221, 299, 313, 314, 315)


def result(p, tick, variant, pcs, state):
    live = [s for s in SIDES if p.byte(s)]
    return [tick, p.byte(BODY + 1), raw(p, BODY + 5), raw(p, BODY + 8), len(live),
            *[raw(p, s + 5) if s in live else -1 for s in SIDES],
            sum(bool(p.word(s)) for s in FIELDS), pcs.count(0x01B322 if variant else 0x01B31A),
            pcs.count(0x01AF8E), *state]


def interrupted(p, gate, prefix, cells):
    """Fork the visit before the camera exits. Leave each owner active until its own retirement."""
    p.put(0x1E5D, 6143, 2)
    state = map_state(cells)
    rows, reset, trace = [prefix], [], []
    for tick in range(gate, gate + 31):
        pcs, maps = visit(p, CLOCK[0] + tick)
        trace.append(pcs)
        if 0x01B082 in pcs:
            reset.append(maps)
        if maps:
            for px, py, value in maps:
                cells[py // 16, px // 16] = value
            state = map_state(cells)
        rows.append(result(p, tick, 0, pcs, state))
    return rows, reset, trace


def check_terrain_reads(p, clock, variant, entry, cursor):
    """Run the CPU unchanged and verify each byte fetched by the field or reset table readers."""
    expected, observed = [], []
    if entry:
        for s in FIELDS:
            if not p.word(s):
                continue
            k = p.byte(s + 11)
            for pc, base, size in ((0x01D6B2, 0x06E286, 1), (0x01D6B7, 0x06E287, 1),
                                   (0x01D6D2, 0x06E2E2, 2), (0x01D6DF, 0x06E31F, 1),
                                   (0x01D707, 0x06E2B4, 2), (0x01D711, 0x06E336, 1)):
                index = k if pc in (0x01D6DF, 0x01D711) else k * 2
                expected.extend((pc, s, 8, index, base + index + n) for n in range(size))
    else:
        i = variant * 2
        offset = p.word(0x06BB99 + i) + cursor
        if p.byte(BODY + 0x3D) != cursor:
            raise ValueError("Unexpected reset cursor")
        expected.extend((0x01B060, BODY, 16, i, 0x06BB99 + i + n) for n in range(2))
        expected.append((0x01B066, BODY, 16, offset, 0x06BB99 + offset))
        if cursor < GROUPS[variant] * 5:
            for pc, delta, size in ((0x01B06F, 1, 2), (0x01B075, 3, 2), (0x01B07D, 0, 1)):
                expected.extend((pc, BODY, 16, offset, 0x06BB99 + offset + delta + n) for n in range(size))
    sites = {r[0] for r in expected}
    read_byte = p.byte

    def observe(address):
        if p.trace and p.trace[-1] in sites:
            pc = p.trace[-1]
            observed.append((pc, p.d, p.ix, p.y if pc in (0x01D6B2, 0x01D6B7) else p.x, address))
        return read_byte(address)

    with patch.object(p, "byte", observe):
        outcome = visit(p, clock)
    if expected != observed:
        raise AssertionError((expected[:10], observed[:10]))
    return outcome


def ordinary(image, variant, marker):
    """Return each post-launch visit, ordered map stores and exit command groups."""
    p = encounter(image, marker)
    rise, groups = RISE[variant], GROUPS[variant]
    gate = rise + 215
    x = marker[1].x
    cells, active, reset, rows, forks = {}, [], [], [], {}
    state = map_state(cells)
    for tick in range(gate + groups + 3):
        if variant == 0 and tick in INTERRUPT:
            forks[tick] = interrupted(deepcopy(p), tick, rows[-1], cells.copy())
        if tick == gate:
            p.put(0x1E5D, x - 385, 2)
        if tick == rise + 75:
            pcs, maps = check_terrain_reads(p, CLOCK[variant] + tick, variant, True, 0)
        elif gate < tick <= gate + groups + 1:
            pcs, maps = check_terrain_reads(p, CLOCK[variant] + tick, variant, False, 5 * (tick - gate - 1))
        else:
            pcs, maps = visit(p, CLOCK[variant] + tick)
        if variant == 3 and tick in (344, 345):
            # The second left record reaches its endpoint before the third can take a final half step.
            boundary = (raw(p, FIELDS[1] + 5), raw(p, FIELDS[2] + 5), raw(p, FIELDS[6] + 5),
                        p.byte(LEFT + 0x37), p.byte(RIGHT + 0x37), p.byte(BODY + 0x1E))
            expect = ((161664, 161664, 166016, 0, 128, 128) if tick == 344
                      else (161792, 161664, 166016, 129, 129, 0))
            if boundary != expect:
                raise ValueError(f"Unexpected variant 3 stop order on visit {tick}")
        if 0x01B082 in pcs:
            reset.append(maps)
        else:
            active.extend(maps)
        if maps:
            for px, py, value in maps:
                cells[py // 16, px // 16] = value
            state = map_state(cells)
        if tick < rise + 74:
            continue
        rows.append(result(p, tick, variant, pcs, state))
    return rows, active, reset, forks


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class SlidameExit(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")
        cls.events = markers(cls.image)
        src = ROOT / "docs/enemies/native/slidame-encounter-source.json"
        cls.reference = json.loads(src.read_text(encoding="utf-8"))

    def test_all_field_updates_and_foreground_reset_writes(self):
        ordinary_ref = self.reference["runtimeObservation"]
        exits = self.reference["exitObservation"]
        for variant, evidence in enumerate(exits["staticVariants"]):
            with self.subTest(variant=variant):
                rows, active, reset, forks = ordinary(self.image, variant, self.events[variant])
                rise = RISE[variant]
                gate = rise + 215
                self.assertEqual((evidence["stage"], evidence["variant"]), (9 if variant else 0, variant))
                self.assertEqual(len(active), (459, 456, 524, 376, 544)[variant])
                self.assertEqual(rows[134][10], (244, 248, 288, 208, 304)[variant])
                self.assertEqual([r[1] for r in rows], [6] * 135 + [8] + [10] * 5 + [12] * (GROUPS[variant] + 1) + [14, 0])
                self.assertEqual([r[0] for r in rows if r[8]],
                                 [t for t in range(rise + 75, rise + (166 if variant == 3 else 202))
                                  if not ((t + CLOCK[variant]) & 15)])
                self.assertEqual([r[0] for r in rows if r[9]],
                                 list(range(rise + (170 if variant == 3 else 202), rise + 210)))
                self.assertEqual(sum(r[8] for r in rows), 12 if variant == 3 else 16)
                self.assertEqual([r[7] for r in rows if r[0] > gate], [0] * (GROUPS[variant] + 2))
                self.assertEqual(len(reset), evidence["groups"])
                self.assertEqual(sum(map(len, reset)), evidence["writes"])
                self.assertEqual(len({(x, y) for group in reset for x, y, _ in group}), evidence["uniqueCells"])
                fingerprint = digest((idx, *write) for idx, group in enumerate(reset) for write in group)
                self.assertEqual(fingerprint, evidence["groupWritesSha256"])
                if variant == 0:
                    relative = {(y // 16, (x - 6272) // 16): value for x, y, value in active}
                    self.assertEqual(digest(sorted((*k, v) for k, v in relative.items())),
                                     ordinary_ref["mapTrace"]["relativeCellsSha256"])
                    logical = [(r[0] + CLOCK[0]) & 255 for r in rows if r[8]]
                    self.assertEqual(logical, ordinary_ref["sideCue71"]["updates"])
                    self.check_interrupted(forks, reset)
                if variant == 2:
                    trace = exits["stage09Probe"]
                    for i, key in ((8, "movementCue"), (9, "closureCue")):
                        self.assertEqual([(r[0] + CLOCK[2]) & 255 for r in rows for _ in range(r[i])],
                                         trace[key]["logicTicks"])

    def check_interrupted(self, forks, reset):
        probes = self.reference["interruptedExitObservation"]["probes"]
        self.assertEqual(tuple(forks), INTERRUPT)
        for gate, (rows, groups, trace) in forks.items():
            with self.subTest(gate=gate):
                delay = int(gate == 315)
                self.assertEqual(groups, reset)
                self.assertEqual([i for i, pcs in enumerate(trace) if 0x01B020 in pcs], [delay])
                self.assertEqual([i for i, pcs in enumerate(trace) if 0x01B0AD in pcs], [18 + delay])
                self.assertEqual([pcs.count(0x01D69B) for pcs in trace], [6] * (2 + delay) + [0] * (29 - delay))
                before = trace[delay]
                after = trace[delay + 1]
                self.assertLess(before.index(0x01D69B), before.index(0x01B020))
                self.assertLess(max(i for i, pc in enumerate(after) if pc == 0x01D6A4), after.index(0x01B082))
                bursts = [i for i, pcs in enumerate(trace) for _ in range(pcs.count(0x08E0F3))]
                requests = [i for i, pcs in enumerate(trace) for _ in range(pcs.count(0x01E95D))]
                if gate in (221, 299):
                    evidence = probes[int(gate == 299)]
                    self.assertEqual((gate + CLOCK[0]) & 255, evidence["gateLogicTick"])
                    self.assertEqual(len(requests), evidence["trailRequests"])
                    self.assertEqual([min(requests), max(requests)], evidence["trailRequestRange"])
                    self.assertEqual(bursts, evidence["deviceExplosionOffsets"])
                    self.assertEqual(rows[1][8], evidence["movementRequests"])
                    self.assertLess(before.index(0x01B020), before.index(0x01B194))
                else:
                    self.assertEqual(requests, [])
                    self.assertEqual(bursts, [] if delay else [1, 1])
                self.assertEqual((rows[1][1], rows[2][7]), (10, 6) if delay else (12, 0))
                self.assertEqual(rows[-1][1:2] + rows[-1][4:8], [0, 0, -1, -1, 0])

    def test_departure_velocity_and_high_byte_gate(self):
        base = encounter(self.image, self.events[0])
        visit(base, 51)
        base.d = BODY
        base.put(BODY + 0x39, LEFT, 2)
        base.put(BODY + 0x3B, RIGHT, 2)
        for s in SIDES:
            base.put(s, 0x801, 2)
        for index in range(16):
            with self.subTest(index=index):
                p = deepcopy(base)
                p.put(0x09D6, 4 * index, 2)
                p.run(0x01AF86, stop={0x01AFFB})
                velocity = unpack("<HH", read(self.image, 0x06BB59 + 4 * index, 4))
                self.assertEqual((p.byte(BODY + 1), p.x, p.pc), (8, 4 * index, 0x01AFFB))
                self.assertEqual((p.word(BODY + 0x1A), p.word(BODY + 0x1C)), velocity)
                self.assertEqual(p.trace.count(0x08CB42), 1)
        for vx, vy in ((0, 0), (255, 255), (256, 0), (0, 256), (0xFFFF, 0), (0, 0xFFFF)):
            with self.subTest(vx=vx, vy=vy):
                p = deepcopy(base)
                p.put(0x1E5D, 6143, 2)
                p.put(0x09D6, 4, 2)
                p.put(BODY + 0x1A, vx, 2)
                p.put(BODY + 0x1C, vy, 2)
                p.run(0x01B01B)
                select = (vx | vy) < 256
                self.assertEqual((p.byte(BODY + 1), p.byte(0x1F5D), p.byte(BODY + 0x3D)), (12, 1, 0))
                self.assertEqual(0x01B035 in p.trace, select)
                self.assertEqual((p.word(BODY + 0x1A), p.word(BODY + 0x1C)), (336, 580) if select else (vx, vy))
