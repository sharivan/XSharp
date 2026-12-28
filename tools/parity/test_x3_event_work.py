"""X3 USA camera events, pause checks and meter entry at $00:DD59.

Run the original directory constructor once, then scan the live Catfish
placement list. Camera words come from the projectile receipts for the
first four cases. Occupied slots, linked markers and pause gates are
independent controls, not inferences from the next frame's hold.
"""
import csv
import os
import unittest

from test_x3_meter_work import ROOT, StackTrace, append_polls
from test_x3_sprite_list_work import SpriteTask
from test_x3_task_resume import asm, cost, work


POOLS = ((0x1518, 48, 16), (0x1818, 32, 40), (0x1D18, 16, 16), (0xD18, 64, 15))


def directory(image):
    p = SpriteTask(image)
    p.put(0x1FAE, 5)
    p.calls.clear()
    p.run(0xDD75, limit=50000)
    return {k: v for k, v in p._ram.items() if 0x7EF800 <= k < 0x7F0000}


def prepare(image, stage, old_x, x, old_y, y, busy=0, linked=-1, gate=0):
    p = SpriteTask(image)
    p._ram.update(stage)
    p.s, p.p = 0x13B, 0x34
    p.calls = p.calls[:1]
    p.trace = StackTrace(p)
    p.put(0x1FAE, 5)
    p.put(0x9FF, 21)
    p.put(0x13A, 0xCCCC, 2)
    for addr, value in ((0x1E7A, old_x), (0x1E5D, x), (0x1E7C, old_y), (0x1E60, y)):
        p.put(addr, value, 2)
    for start, stride, count in POOLS:
        for index in range(min(busy, count)):
            # The allocator loads a word. The first occupied slot has
            # only the stale second byte set.
            p.put(start + index * stride, 1 if index & 1 else 0x100, 2)
    if linked >= 0:
        p.put(0x7EFA02 + linked * 5, 0x87)
    if gate == 1:
        p.put(0x1F4F, 1)
    elif gate == 2:
        p.put(0xA56, 1)
    elif gate == 3:
        p.put(0x1F5D, 32)
        p.put(0x9DA, 0x76)
    p.run(0x9C54, stop=(0xDD59,), limit=20000)
    assert (p.s, p.word(0x13A), p.word(0x13C)) == (0x139, 0x9C5C, 0x998B)
    return p


def controls():
    with (asm.ROOT / "docs/parity/x23-movies/projectiles.csv").open() as f:
        positions = {int(r["frame"]): (int(r["cameraX"]), int(r["cameraY"]))
                     for r in csv.DictReader(f) if (r["start"], r["slot"]) == ("583", "1")}
    for frame in (722, 733, 756, 711):
        old_x, old_y = positions[frame]
        x, y = positions[frame + 1]
        yield old_x, x, old_y, y, 2, -1, 0
    for gate in range(4):
        yield 1760, 1760, 1024, 1024, 0, -1, gate
    for old_x, x, old_y, y in ((1760, 1759, 1024, 1024), (1990, 1989, 1024, 1024),
                               (1742, 1744, 1023, 1024), (1760, 1759, 1152, 1136),
                               (0, 0, 0, 1), (7935, 7936, 1, 0), (0xFFFF, 0, 0, 0)):
        yield old_x, x, old_y, y, 0, -1, 0
    for column, y in ((0x36, 1464), (0x0C, 2688), (0x24, 832), (0x3E, 1104)):
        x = column * 32 - 256
        for busy in (0, 2, 255):
            yield x - 1, x, y, y, busy, -1, 0
    # The same column can be exposed twice on a diagonal. A link
    # persists on success only. An exhausted pool is searched again.
    for busy in (0, 255):
        yield 1727, 1728, 863, 864, busy, -1, 0
    for y in (848, 849, 1136, 1137):
        yield 1727, 1728, y, y, 0, 63, 0
    yield 0xFFDF, 0xFFE0, 0, 0, 0, -1, 0


def tables(image):
    stage = directory(image)
    states = ["oldX,x,oldY,y,busy,linked,gate,clocks,columns,reads,checks,searches,allocations"]
    writes = ["case,slot,link,x,y,selector,subtype"]
    polls = ["case,poll,fromPc,resumePc,stack,last,implied"]
    seen = set()
    for case, inputs in enumerate(controls()):
        p = prepare(image, stage, *inputs)
        elapsed, dma = work(p)
        assert not dma
        slots = {start + n * stride for start, stride, count in POOLS for n in range(count)}
        new = [addr & 0xFFFF for addr, value in p.writes if addr & 0xFFFF in slots and value == 1]
        for slot in new:
            marker = p.word(slot + 12)
            assert p.word(slot) == 1 and p.byte(0x7E0000 + marker) == 1
            writes.append(",".join(map(str, (case, slot, marker, p.word(slot + 5), p.word(slot + 8),
                                             p.byte(slot + 10), p.byte(slot + 11)))))
        counts = (p.trace.count(0xDED3), p.trace.count(0xDF0B) + p.trace.count(0xDF91),
                  p.trace.count(0xDF1E), p.trace.count(0x02D832), len(new))
        states.append(",".join(map(str, (*inputs, elapsed, *counts))))
        append_polls(polls, p, case, seen, elapsed)
    return {"states": states, "writes": writes, "polls": polls}


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the US X3 image")
class EventWork(unittest.TestCase):
    def test_placement_reads_use_a_direct_pointer_and_a_wide_index(self):
        image = asm.load_game("X3")
        for address, width, clocks in ((0xDF0B, 16, 54), (0xDF50, 8, 46)):
            item = asm.decode(image, address, width, 16)
            self.assertEqual("LDA", item.mnemonic)
            self.assertEqual(clocks, cost(item, False))

    def test_camera_scan_and_pause_paths_to_meter_entry(self):
        for name, rows in tables(asm.load_game("X3")).items():
            path = ROOT / f"x3-event-{name}.csv"
            self.assertEqual(path.read_text(encoding="ascii").splitlines(), rows)
