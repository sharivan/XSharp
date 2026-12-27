"""X2 USA detached Pararoid S-38 and the terminal $15/0A emitter."""

from collections import Counter
from copy import deepcopy
import csv
from functools import lru_cache
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import ROOT, load_game
from native_probe import C, M, N, V, X, Z, Probe
from test_x2_bank04_pararoid import stage


BODY, CHASSIS, CENTER, EMITTER = 0x0D58, 0x0DD8, 0x0ED8, 0x0F98
SMALL = range(0x1818, 0x1D18, 32)
ROUTES = ("stored", "accumulator", "emissions", "combined")
LATER = ("second-stored", "second-accumulator")
CAPTURES = ROOT / "docs/enemies/native/captures"


@lru_cache(maxsize=3)
def captured(name):
    with (CAPTURES / f"pararoid-s38-{name}.csv").open(newline="", encoding="utf-8") as stream:
        def number(k, v):
            return int(v, 16 if k == "pc" else 10)

        return tuple({k: number(k, v) for k, v in row.items() if v and k != "sound"}
                     for row in csv.DictReader(stream) if 19040 <= int(row["frame"]) <= 19591)


class FreeRam(Probe):
    """Observe the whole B:A after the helper's last ADC and before PLP."""

    def _write(self, address, value, bits):
        if self.trace[-1] == 0x08CB57:
            self.accumulators.append(self.a)
        super()._write(address, value, bits)


def body(image):
    """Start with the captured second-room position and the pending $0E request."""
    terrain, markers = stage(image)
    start = captured("free-body")[0]
    p = FreeRam(image, db=6, d=BODY)
    p.accumulators = []
    p._ram = terrain._ram.copy()
    p.put(0x1E5D, 3840, 2)
    p.put(0x1E60, 1792, 2)
    p.put(BODY, 0x0201, 2)
    p.put(BODY + 2, 14)
    p.put(BODY + 4, start["x"], 3)
    p.put(BODY + 7, start["y"], 3)
    p.put(BODY + 10, markers[118].selector)
    p.put(BODY + 11, markers[118].parameter)
    p.put(BODY + 17, start["dir"])
    p.put(BODY + 22, 12)
    p.put(BODY + 30, 48)
    p.put(BODY + 53, start["dir"] & 14)
    p.put(BODY + 58, start["script"])
    p.put(0x7FCDB7, 36)
    p.put(0x09CC, start["tick"])
    p.put(0x09D6, start["rng"], 2)
    p.run(0x00D211, limit=3000)
    return p


def components(p):
    """Seed only the three survivors in the component CSV at frame 19040."""
    fields = (("mode", 1, 1), ("state", 2, 1), ("step", 3, 1), ("x", 4, 3), ("y", 7, 3),
              ("id", 10, 1), ("subtype", 11, 1), ("hp", 39, 1), ("damage", 38, 1),
              ("animGroup", 22, 1), ("tileBase", 24, 1), ("anim", 20, 2), ("timer", 19, 1),
              ("pose", 23, 1), ("flags", 15, 1), ("render", 17, 1), ("flash", 44, 1), ("parent", 51, 2))
    first = [row for row in captured("components") if row["frame"] == 19040]
    if [(r["slot"], r["parent"]) for r in first] != [(CHASSIS, BODY), (CENTER, CHASSIS), (EMITTER, CHASSIS)]:
        raise ValueError("Unexpected terminal assembly")
    for row in first:
        p.put(row["slot"], 1)
        for name, i, width in fields:
            p.put(row["slot"] + i, row[name], width)
    p.put(CHASSIS + 28, 0xFF80, 2)  # $04:899F..89A8. +$18 is already 127.


def status(p):
    b, w, d = p.byte, p.word, BODY
    return dict(x=w(d+5)*256+b(d+4), y=w(d+8)*256+b(d+7), mode=b(d+1),
                action=b(d+2), step=b(d+3), attach=b(d+57), vx=w(d+26), vy=w(d+28),
                anim=w(d+20), timer=b(d+19), pose=b(d+23), flags=b(d+15), dir=b(d+17) & 64,
                script=b(d+58), cursor=b(d+59), contact=b(d+43))


def step(p, row, *, small=True):
    """Keep the normal clock, ascending actor order and following type 1 scan.

    The captured player integer coordinates replace the player and other service
    calls between these boundaries. No hits are supplied. Queues drain at entry.
    """
    p.p |= M | X
    p.x = p.y = 0
    for a in (0xE9, 0xEA, 0x09D3, 0xA4, 0xA5, 0xA6, 0xA7, 0x1F38):
        p.put(a, 0)
    p.put(0x09DD, row["playerX"], 2)
    p.put(0x09E0, row["playerY"], 2)
    p.run(0x0098FB, stop={0x0098FF})
    p.run(0x00CE8C, stop={0x00CE92})
    p.accumulators.clear()
    p.run(0x00CEE4, stop={0x00CEF1}, limit=10000)
    slots = tuple(p.trace[i-1] for i, pc in enumerate(p.trace) if pc == 0x08CB42)
    draws = tuple(zip(slots, p.accumulators, strict=True))
    hits = {pc for pc in p.trace if 0x01C400 <= pc < 0x01CA40 or 0x049072 <= pc < 0x0490D7}
    if small:
        p.run(0x00CF2F, stop={0x00CF3C}, limit=10000)
        hits.update(pc for pc in p.trace if 0x04D829 <= pc < 0x04D850)
    return draws, hits


def paired(row, p, draws):
    def signed(v):
        return v - 65536 if v & 32768 else v

    q = status(p)
    return [row["frame"], p.byte(0x09CC), p.word(0x09D6), dict(draws).get(0x01C4A4, -1),
            q["action"], q["step"], q["attach"], q["script"], q["cursor"], q["dir"],
            q["x"], q["y"], signed(q["vx"]), signed(q["vy"])]


def full(image):
    """Run the detached body with an uninterrupted clock and the active component.

    The first 148 comparisons also keep uninterrupted RNG state. When a later
    frame ends with a seed mismatch, use the archived end seed for the next
    pass. The test checks every such boundary separately.
    """
    p = body(image)
    components(p)
    rows = captured("free-body")
    for previous, row in zip(rows, rows[1:]):
        if row["frame"] > 19189 and previous["rng"] != p.word(0x09D6):
            p.put(0x09D6, previous["rng"], 2)
        draws, hits = step(p, row)
        yield row, p, draws, hits


def samples(image):
    rows, later = [], []
    for row, p, draws, _ in full(image):
        if row["frame"] <= 19188:
            rows.append(paired(row, p, draws))
        if 19342 <= row["frame"] <= 19352:
            later.append(paired(row, p, draws))
        if row["frame"] == 19352:
            break
    return {**{key: rows for key in ROUTES}, **{key: later for key in LATER}}


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class PararoidFree(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def test_observed_detachment_with_continuous_emitter_and_later_seed_boundaries(self):
        parts = {(r["frame"], r["slot"]): r for r in captured("components")}
        starts, ages, busy = {}, Counter(), []
        draws, emission, divergences, choices = [], [], [], []
        clocks = []
        for row, p, calls, hits in full(self.image):
            frame = row["frame"]
            clocks.append(frame)
            self.assertEqual(p.byte(0x09CC), row["tick"], frame)
            actual = status(p)
            expected = {k: row[k] for k in actual}
            expected["dir"] &= 64
            self.assertEqual(actual, expected, frame)
            if p.word(0x09D6) != row["rng"]:
                divergences.append(frame)
            for site, value in calls:
                if site == 0x0490B0:
                    emission.append(frame)
                else:
                    draws.append((frame, site + 4, value))
                    if site == 0x01C4A4:
                        choices.append((frame, value, p.word(0x09D6), actual["script"], actual["action"]))
            if frame <= 19189:
                for slot in (CHASSIS, CENTER, EMITTER):
                    record = parts.get((frame, slot))
                    self.assertEqual(bool(p.byte(slot)), record is not None, (frame, slot))
                    if record is None:
                        continue
                    fields = ("mode", "state", "step", "x", "y", "timer", "flags", "pose", "tileBase", "render")
                    part = ([p.byte(slot + i) for i in (1, 2, 3)]
                            + [p.word(slot+i+1)*256 + p.byte(slot+i) for i in (4, 7)]
                            + [p.byte(slot + i) for i in (19, 15, 23, 24, 17)])
                    self.assertEqual(part, [record[k] for k in fields], (frame, slot))
                live = [a for a in SMALL if p.byte(a)]
                busy.append(len(live))
                for a in live:
                    self.assertEqual((p.byte(a+10), p.byte(a+1)), (22, 1))
                    starts.setdefault(a, (frame, p.byte(a+11)))
                for a in set(starts) - set(live):
                    first, subtype = starts.pop(a)
                    self.assertEqual(frame - first, 23 if 2 <= subtype <= 5 else 22)
                    self.assertIn(0x04D848, hits)
                    ages[frame-first] += 1
            if frame == 19167:
                self.assertEqual((p.byte(CHASSIS), p.byte(EMITTER+1), p.byte(0x09CC)), (0, 4, 122))
                self.assertTrue({0x049080, 0x0490B0, 0x04D829} <= hits)
            if frame == 19189:
                self.assertEqual((p.word(0x09D6), row["rng"]), (40950, 53436))

        self.assertEqual(clocks, list(range(19041, 19592)))
        self.assertEqual(emission, list(range(19041, 19168, 2)))
        self.assertEqual((max(busy), busy[-2:], starts, ages), (12, [1, 0], {}, {22: 29, 23: 35}))
        self.assertEqual(draws, [(r["frame"], r["pc"], r["value"]) for r in captured("free-body-rng")])
        self.assertEqual(choices, [(19124, 12734, 958, 0, 2), (19342, 5878, 17654, 6, 6)])
        self.assertEqual(divergences, [
            19189, 19190, 19211, 19212, 19221, 19222, 19236, 19246, 19251, 19252, 19253, 19265, 19296,
            19297, 19302, 19331, 19361, 19373, 19380, 19411, 19413, 19431, 19434, 19462, 19487, 19561,
        ])

    def test_absent_emitter_and_stalled_small_pool_select_different_scripts(self):
        root = body(self.image)
        components(root)
        for enabled, expected in ((False, (12949, 10645, 6, 6)), (True, (14608, 34064, 4, 2))):
            with self.subTest(emitter=enabled):
                p = deepcopy(root)
                if not enabled:
                    p.put(EMITTER, 0)
                accepted, refused = [], []
                for row in captured("free-body")[1:149]:
                    # Suppress the small scan only in the second control.
                    calls, hits = step(p, row, small=not enabled)
                    if 0x04909C in hits:
                        (accepted if 0x0490B0 in hits else refused).append(row["frame"])
                        if 0x0490B0 not in hits:
                            self.assertEqual(calls, ())
                    if row["frame"] == 19124:
                        self.assertEqual((p.word(0x09D6), dict(calls)[0x01C4A4], p.byte(BODY+58), p.byte(BODY+2)),
                                         expected)
                self.assertEqual(accepted, list(range(19041, 19121, 2)) if enabled else [])
                self.assertEqual(refused, list(range(19121, 19168, 2)) if enabled else [])
                self.assertEqual(sum(bool(p.byte(a)) for a in SMALL), 40 if enabled else 0)

    def test_geometry_for_the_two_managed_windows(self):
        p = body(self.image)
        page = p.byte(0x7EE800 + 32*7 + 15)
        table = p.word(0x09C2) + (p.byte(0x09C4) << 16)
        for y in range(4, 14):
            for x in range(9):
                tile = p.word(0x7E2800 + page*512 + y*32 + x*2)
                solid = y >= 12 or x == 0 and (y < 5 or y >= 8)
                self.assertEqual(p.byte(table + tile), 0x3B if solid else 0, (x, y))

    def test_action_nibbles_and_wait_fallthrough(self):
        base = body(self.image)
        for seed in range(16):
            p = deepcopy(base)
            p.put(BODY + 2, 0, 2)
            p.put(0x09DD, p.word(BODY+5), 2)
            p.put(0x09D6, seed, 2)
            p.run(0x00D211, limit=3000)
            self.assertEqual(p.accumulators, [(seed*3 << 8) | seed])
            n = (3 * seed) & 15
            offset, action = (0, 2) if n < 4 else (4, 2) if n < 6 else (6, 6) if n < 14 else (9, 10)
            self.assertEqual((p.byte(BODY+58), p.byte(BODY+2), p.byte(BODY+17) & 64), (offset, action, 64))
            if action == 10:
                p.accumulators.clear()
                for t in range(1, 41):
                    p.run(0x00D211, limit=3000)
                    self.assertEqual((p.byte(BODY+2), p.byte(BODY+3), p.byte(BODY+54)),
                                     (10, 2, 40-t) if t < 40 else (0, 0, 0))
                self.assertEqual((p.accumulators, p.byte(BODY+59)), ([], 1))

    def test_signed_projection_consumes_input_carry_but_the_dispatch_clears_it(self):
        # $01:C944 keeps B through BIT and uses ADC without CLC.
        for dx, y, flag, carry, outside in ((191, 223, 64, 0, False), (191, 223, 64, C, True),
                                          (63, 0, 0, 0, True), (63, 0, 0, C, False),
                                          (64, -1, 0, 0, True), (64, 224, 0, 0, True),
                                          (64, 0, 0, 0, False), (192, 0, 64, 0, True)):
            p = Probe(self.image, db=6, d=BODY, a=64, p=carry)
            for a, v in ((BODY+5, 3840+dx), (BODY+8, 1792+y), (0x1E5D, 3840), (0x1E60, 1792)):
                p.put(a, v, 2)
            p.put(BODY+17, flag)
            p.run(0x01C944)
            self.assertEqual((bool(p.p & C), p.m, p.ix), (outside, 8, 8))
            self.assertEqual(p.x, (dx + (64 if flag else -64) + int(bool(carry))) & 255)
        base = body(self.image)
        for dx in (191, 192):
            for carry in (0, C):
                p = deepcopy(base)
                p.put(BODY+2, 0x0204, 2)
                p.put(BODY+5, 3840+dx, 2)
                p.put(BODY+17, 64)
                p.put(BODY+26, 320, 2)
                p.p = p.p & ~C | carry
                p.run(0x00D211, limit=3000)
                self.assertIn(0x01C7C9, p.trace)
                self.assertEqual((p.byte(BODY+17) & 64, p.word(BODY+26), p.byte(BODY+57)),
                                 (64, 320, 2) if dx == 191 else (0, 0xFEC0, 2))

    def test_rise_ceiling_precedes_wall_and_the_sign_test_uses_the_whole_word(self):
        for contact, up, next_step, vx in ((0, 0, 2, 320), (0, 255, 2, 320), (0, -256, 4, 320),
                                           (1, 128, 4, 0), (2, 128, 4, 0), (8, 128, 4, 320),
                                           (11, 128, 4, 320)):
            p = Probe(self.image, db=6, d=BODY)
            for i, v in ((3, 2), (57, 4), (43, contact)):
                p.put(BODY+i, v)
            p.put(BODY+26, 320, 2)
            p.put(BODY+28, up & 65535, 2)
            p.run(0x01C800)
            self.assertEqual((p.byte(BODY+3), p.word(BODY+26), p.byte(BODY+57)), (next_step, vx, 4 if next_step == 2 else 0))
            self.assertEqual(p.word(BODY+28), up if next_step == 2 else 0)

    def test_landing_high_byte_predicate_and_double_tick_in_air(self):
        for high in range(256):
            p = Probe(self.image, db=6, d=BODY, a=0xA522, x=0x61, y=3, p=V)
            p.put(BODY+27, high)
            p.run(0x01B8E2)
            self.assertEqual((p.a, p.x, p.y, p.p & V), (0xA500 | high, 0x61, 3, V))
            self.assertEqual(bool(p.p & Z), high in (0, 1, 254))
            self.assertEqual(bool(p.p & C), high in (1, 254, 255))
            self.assertEqual(bool(p.p & N), high not in (0, 1) and bool((high - 254) & 128))
        base = body(self.image)
        base.put(BODY+2, 0x0404, 2)
        base.put(BODY+5, 3900, 2)
        base.put(BODY+32, 0xC32A, 2)
        for speed in (320, -320, 0, -1, 512, -512):
            p = deepcopy(base)
            p.put(BODY+8, 1978, 2)
            p.put(BODY+26, speed & 65535, 2)
            p.put(BODY+28, 0xFF00, 2)
            p.run(0x00D211, limit=3000)
            self.assertIn(0x01B8E2, p.trace)
            self.assertEqual((p.byte(BODY+3), p.byte(BODY+43), p.byte(BODY+17) & 64),
                             (6, 4, 64 if speed in (-1, 512) else 0))
            self.assertEqual(p.trace.count(0x08C673), 1)
        for speed in (-1999, -2000, -2001, -2200):
            p = deepcopy(base)
            p.put(BODY+8, 1920, 2)
            p.put(BODY+28, speed & 65535, 2)
            p.run(0x00D211, limit=3000)
            self.assertEqual(p.trace.count(0x08C673), 2)
            self.assertEqual(p.word(BODY+28), max(-2048, speed-48) & 65535)

    def test_exit_table_directions_retry_and_strict_height(self):
        base = body(self.image)
        base.put(BODY+2, 0x0406, 2)
        base.put(BODY+57, 2)
        base.put(BODY+54, 1)
        for x, y, flag, right, retry in ((128, 127, 0, False, False), (128, 127, 64, True, False),
                                         (228, 127, 64, False, False), (128, 224, 64, False, True)):
            for seed in range(4):
                p = deepcopy(base)
                p.put(BODY+5, x+3840, 2)
                p.put(BODY+8, y+1792, 2)
                p.put(BODY+17, flag)
                p.put(0x09D6, seed, 2)
                p.run(0x00D211, limit=3000)
                speed = (224, 304, 480, 480)[seed] * (1 if right else -1)
                self.assertEqual((p.word(BODY+26), p.word(BODY+28), p.byte(BODY+17) & 64),
                                 (speed & 65535, 0xFE00, 64 if right else 0))
                self.assertEqual((p.byte(BODY+57), p.byte(BODY+54)), (2, 10) if retry else (4, 0))
                self.assertEqual(p.accumulators, [(seed*3 << 8) | seed])
        for start_y in (190, 191):
            p = deepcopy(base)
            p.put(BODY+57, 4)
            p.put(BODY+58, 6)
            p.put(BODY+28, 0xFE00, 2)
            p.put(BODY+8, 1792+start_y, 2)
            p.run(0x00D211, limit=3000)
            self.assertEqual(p.word(BODY+8), 1792+start_y+2)
            self.assertEqual((p.byte(BODY+2), p.byte(BODY+3), p.byte(BODY+59)),
                             (6, 4, 0) if start_y == 190 else (8, 0, 1))


if __name__ == "__main__":
    unittest.main()
