"""X3 USA. Advance two Frost shots, camera, active actors and the sprite program.

Start with the measured launcher fractions. All subsequent placements and
contacts are live. The scheduler gets one normal post per task, with the
device and communication ports ready. The timing receipts measure work,
not wall time. No captured pad, sprite, hold or timing data drives the run.
"""
import csv
from itertools import repeat
import os
import unittest

from native_cx4_programs import decode
from native_cx4_segments import SegmentProbe
import native_layouts as layouts
from test_x2_airborne_buster_work import PlayerTrace, cost
from test_x3_event_work import directory
from test_x3_frost_task_boundary import ARM, D, ordinary, shot
from test_x3_meter_work import ROOT
from test_x3_sprite_list_work import SpriteTask
from test_x3_task_resume import asm, requests, work


HEADERS = {
    "tasks": ("index,previousX,x,previousBackX,backX,enemySlots,palette,graphics0,graphics1,graphics2,"
              "stripBytes,write,read,port,task,video,list0,list1,list2,list3,list4,list5,"
              "front,tail,reserved,device,examined,accepted,unused,transfers,payload"),
    "records": "index,slot,event,group,frame,flags,y",
}


def pad(index):
    if index == 0 or 10 <= index < 34:
        return 0x4000
    return 0 if index < 10 else 0x4100


def corridor(image, platform):
    stage = ordinary(image, True)
    stage._ram.update(directory(image))
    stage.put(0x1FD1, 10)  # Arm and leg upgrades.
    stage.put(0x9FF, 21)
    stage.put(0x1FD2, 22)
    stage.put(0x1F22, 0x0202, 2)
    stage.put(0x9E6, 0x81)
    stage.d = D
    stage.run(0x04B5BB)

    # Populate the other scrolling layer and run placement 35's forward
    # transition. The active room is between locks $12 and $16.
    spec = layouts.GAMES["X3"]
    row = layouts.pointer_rows(image, spec)[5]
    layer = layouts.read_layer(layouts.Footprint(image), spec, row, True, descriptors=False)
    for i, value in enumerate(layer.layout.grid):
        y, x = divmod(i, layer.layout.width)
        stage.put(0x7EEC00 + 32 * y + x, value)
    for i, value in enumerate(layer.expanded()):
        stage.put(0x7EA600 + i, value)
    stage.put(0x9C8, row[8], 3)
    stage.d, stage.db, stage.p = 0, 6, 0x14
    stage.run(0x03F70A)
    for a, value in ((0x1E58, 0x201), (0x1E62, 2), (0x1E64, 8), (0x1E66, 1024), (0x1E68, 2304),
                     (0x1E6A, 1024), (0x1E6C, 1024), (0x1E6E, 1024), (0x1E70, 2304),
                     (0x1E78, 1024), (0x1E7E, 1024), (0x1E80, 96), (0x1E82, 128),
                     (0x1E84, 128), (0x1E86, 128), (0x1E9D, 1429), (0x1EA0, 256)):
        stage.put(a, value, 2)
    stage.put(0x1E98, 1)

    # Catfish placement 10. The frame-zero owner in Frost Shield and
    # Tornado Fang remains in the enemy pool outside the display.
    if platform:
        stage.put(0xD18, 1)
        stage.put(0xD1D, 1080, 2)
        stage.put(0xD20, 896, 2)
        stage.put(0xD22, 0x37)
        stage.p, stage.d = 0x34, 0xD18
        stage.run(0x01CBA9)
        assert stage.word(0xD19) == 2 and stage.word(0xD38) == 0xC5D4

    p = SpriteTask(image)
    p._ram.update(stage._ram)
    p.p, p.s, p.d = 0x35, 0x13D, 0
    p.calls.clear()
    p.put(0xD0, 0x040402, 3)
    p.waits = repeat(0)
    p.put(0xA8, pad(0), 2)
    return p


def sprite_work(image, p):
    # Execute page zero on the submitted aperture. Count the instruction
    # path, including branches, skipped words and unhidden ROM waits.
    c = SegmentProbe(image, None)
    for a in range(0x220, 0x62A):
        c.data[a] = p._ports.get(0x6000 + a, 0)
    reserved = c.data[0x626]
    c.run(0, limit=80000)
    cycles = sum(c.hits.values()) + 3 * len(c.bus)
    for pc, hits in c.hits.items():
        item = decode(c.table[pc])
        if item.name.startswith("J"):
            cycles += 2 * (c.decisions[pc, True] if item.test else hits)
        elif item.name == "SKIP":
            cycles += c.decisions[pc, True]
    accepted = c.hits[0x87]
    return reserved, cycles, c.hits[0x58], accepted, 128 - reserved - accepted


def task_inputs(p):
    # Only the varying inputs of this room. Check the constants assumed by
    # the managed test, including the two fixed camera heights.
    assert (p.word(0x1E7C), p.word(0x1E60), p.word(0x1EBC), p.word(0x1EA0)) == (1024, 1024, 256, 256)
    assert (p.byte(0x9FF), p.byte(0x1FD2), p.byte(0xA0B), p.byte(0x1FC8), p.word(0x1F22)) == (21, 22, 14, 90, 514)
    assert not any(p.byte(a) for a in (0xA1, 0xA3, 0xA5, 0x9D1, 0x1F66, 0x1F67))
    assert p.byte(0xA4) in (0, 16, 24)
    uploads = tuple(p.word(0x503 + i) if i < p.byte(0xA4) else 0 for i in (0, 8, 16))
    write, read = p.byte(0x9D3), p.byte(0x9D4)
    mask = sum(bool(p.word(0xD18 + i * 64)) << i for i in range(15))
    return (p.word(0x1E7A), p.word(0x1E5D), p.word(0x1EBA), p.word(0x1E9D), mask,
            p.byte(0xA2), *uploads, p.word(0xA6), write, read, p.byte(0x9A2 + read) if write != read else 0,
            p.byte(0x9CB), p.byte(0x9CF), *(p.byte(i) for i in range(0xE8, 0xEE)))


def replay(image, platform=True):
    p = corridor(image, platform)
    projectiles, cameras, tasks, records = {}, {}, [], []
    for index in range(163):
        p.entries.clear()
        cameras[index] = p.word(0x1E5D), p.word(0x1E60)
        capture = index >= 137
        if capture:
            p.trace = PlayerTrace(p)
        p.run(0x9987, stop=(0x9C54,), limit=45000)
        if capture:
            front = sum(cost(*op, dest) for op, dest in zip(p.trace.operations, p.trace[1:] + [p.pc]))
            inputs = task_inputs(p)
        p.trace = []
        p.run(0x9C54, stop=(0x7E26E5,), limit=40000)
        if capture:
            tail, dma = work(p)
            assert not dma
            device = sprite_work(image, p)
            for _, _, slot, event in p.entries:
                records.append((index, slot, event, p.byte(slot + 22), p.byte(slot + 23),
                                p.byte(slot + 17), p.word(slot + 8)))
        p.run(0x7E26E5, stop=(0x8103,), limit=10000)
        p.put(0x4218, pad(index + 1), 2)
        p.put(0x2142, p.byte(0x7EFFFE))
        p.interrupt(0x8103)
        if capture:
            sizes = requests(p)
            tasks.append((index, *inputs, front, tail, *device, len(sizes), sum(sizes)))
        p.run(0x8103, stop=(0x9987,), limit=10000)
        for slot in (0, 1):
            projectiles[slot, index] = shot(p, ARM + slot * 64)
    return projectiles, cameras, {"tasks": tasks, "records": records}


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class FrostCorridor(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")
        cls.shots, cls.cameras, cls.receipts = replay(cls.image)

    def test_unpaced_control_first_diverges_on_the_recorded_hold(self):
        counts, boundary = [0, 0], []
        fields = "actor variant right x y vx vy phase image disabled visible routine".split()
        with (asm.ROOT / "docs/parity/x23-movies/projectiles.csv").open() as source:
            for row in csv.DictReader(source):
                if row["start"] not in ("573", "583") or int(row["frame"]) > 735:
                    continue
                t, slot = int(row["frame"]), int(row["slot"])
                i = t - 573
                saved = tuple(int(row[k]) for k in fields)
                if t <= 733:
                    self.assertEqual(0, int(row["held"]))
                    self.assertEqual(saved, self.shots[slot, i], (t, slot))
                    self.assertEqual((int(row["cameraX"]), int(row["cameraY"])), self.cameras[i], t)
                    counts[slot] += 1
                elif t == 734:
                    boundary.append(t)
                    self.assertEqual(1, int(row["held"]))
                    self.assertEqual(saved, self.shots[slot, i - 1])
                    self.assertNotEqual(saved, self.shots[slot, i])
                else:
                    boundary.append(t)
                    self.assertEqual(saved, self.shots[slot, i - 1])
        self.assertEqual([147, 151], counts)
        self.assertEqual([734, 735], boundary)

    def test_offscreen_owner_costs_cpu_time_without_a_draw_request(self):
        shots, cameras, empty = replay(self.image, platform=False)
        self.assertEqual(self.shots, shots)
        self.assertEqual(self.cameras, cameras)
        for index in (149, 160):
            with_deck = next(row for row in self.receipts["tasks"] if row[0] == index)
            without = next(row for row in empty["tasks"] if row[0] == index)
            self.assertEqual((5, 2), (with_deck[5], without[5]))
            self.assertEqual(4446, with_deck[22] - without[22])
            self.assertEqual(with_deck[23:], without[23:])
            for data, owner in ((self.receipts, 0xD98), (empty, 0xD58)):
                records = [r for r in data["records"] if r[0] == index]
                self.assertEqual(14, len(records))
                self.assertEqual([owner], [r[1] for r in records if r[2] == 6])
                self.assertNotIn(0xD18, [r[1] for r in records])

    def test_native_costs_and_order_match_managed_inputs(self):
        for name, rows in self.receipts.items():
            with (ROOT / f"x3-frost-{name}.csv").open() as source:
                data = csv.reader(source)
                self.assertEqual(HEADERS[name].split(","), next(data))
                self.assertEqual(rows, [tuple(map(int, row)) for row in data])
