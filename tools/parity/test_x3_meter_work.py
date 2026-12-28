"""X3 USA. Player, weapon and dedicated meters before the sprite lists.

Execute $00:DD59 through the return from $03:92BF. No boss is active.
Each distinct instruction edge has its own interrupt poll. The stack
column comes from the live caller, including the two nested saves.
"""
import os
from pathlib import Path
import unittest

from test_x3_sprite_list_work import SpriteTask, asm
from test_x3_task_resume import cost, work


ROOT = Path(__file__).resolve().parents[2] / "XSharp.Tests/Fixtures/Armor"


class StackTrace(list):
    def __init__(self, cpu):
        super().__init__()
        self.cpu = cpu
        self.stack = []

    def clear(self):
        self.stack.clear()
        super().clear()

    def append(self, pc):
        self.stack.append(self.cpu.s)
        super().append(pc)


def prepare(image, hp, capacity, vehicle, selected, ammo, life_mode, weapon_mode):
    p = SpriteTask(image)
    # $00:9C5A JSR. The return from JSL and the status save aren't on
    # the stack yet. Poison that range so the caller must replace it.
    p.s = 0x139
    p.calls = p.calls[:2]
    p.p = 0x34
    p.trace = StackTrace(p)
    for i in range(0x136, 0x13A):
        p.put(i, 0xCC)
    for addr, value in ((0x9FF, hp), (0x1FD2, capacity), (0xCEF, vehicle),
                        (0xA0B, selected), (0x1FBA + selected, ammo),
                        (0x1F22, life_mode), (0x1F23, weapon_mode), (0xE4, 3), (0xE6, 1)):
        p.put(addr, value)
    p.run(0xDD59, stop=(0x038DAE,), limit=1500)
    assert (p.s, p.word(0x136), p.word(0x138)) == (0x135, 0x5C34, 0x00DD)
    return p


def controls():
    # The active, uncharged Frost Shield selector is $0E. The volume
    # of work depends on bit seven and the amounts, not the weapon name.
    yield 21, 22, 8, 14, 0x50, 2, 2
    yield 0x95, 22, 8, 14, 0xD7, 2, 2
    yield 0x96, 22, 8, 14, 0xDC, 2, 2
    yield 0xFF, 22, 8, 14, 0xFF, 2, 2
    yield 0x90, 24, 8, 14, 0xD8, 2, 2
    yield 0x90, 16, 8, 14, 0xC0, 2, 2
    for selected in (0, 2, 14, 18):
        for mode in (0, 2, 4, 6):
            yield 19, 22, 8, selected, 0x85, mode, mode
    for mode in (8, 10, 12):
        for vehicle in (31, 0x80, 0x90, 0x9D, 0xA0, 0xFF):
            yield 0x91, 22, vehicle, 0, 0, mode, 6
    for i in range(32):
        yield 0x81 + i, 32, 0, 14, 0x80 + i, 2, 2


def append_polls(polls, p, case, seen, total):
    instructions = {pc: item for (pc, _), item in p.executed.items()}
    elapsed = 0
    for pc, after, stack in zip(p.trace, p.trace[1:] + [p.pc], p.trace.stack[1:] + [p.s], strict=True):
        item = instructions[pc]
        taken = after != pc + len(item.raw)
        clocks = cost(item, taken)
        implied = clocks == 14
        idle = implied or item.mnemonic in ("RTS", "REP", "SEP", "XBA") or item.mnemonic.startswith("B") and taken
        last = 6 if idle else 8
        elapsed += clocks
        if (pc, after) in seen:
            continue
        seen.add((pc, after))
        polls.append(",".join(map(str, (case, elapsed - last, pc, after, stack, last, int(implied)))))
    assert elapsed == total


def tables(image):
    states = ["hp,capacity,vehicle,weapon,energy,lifeMode,weaponMode,clocks,life,vehicleHealth,ammo,hpMode,armMode,e4,e5,e6"]
    polls = ["case,poll,fromPc,resumePc,stack,last,implied"]
    seen = set()
    for case, inputs in enumerate(controls()):
        p = prepare(image, *inputs)
        total, dma = work(p)
        assert not dma
        state = [p.byte(a) for a in (0x9FF, 0xCEF, 0x1FBA + inputs[3], 0x1F22, 0x1F23, 0xE4, 0xE5, 0xE6)]
        states.append(",".join(map(str, (*inputs, total, *state))))
        append_polls(polls, p, case, seen, total)
    return states, polls


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the US X3 image")
class MeterWork(unittest.TestCase):
    def test_every_dispatch_and_both_sides_of_the_refresh_branches(self):
        states, polls = tables(asm.load_game("X3"))
        for rows, name in ((states, "states"), (polls, "polls")):
            path = ROOT / f"x3-meter-{name}.csv"
            self.assertEqual(path.read_text(encoding="ascii").splitlines(), rows)

    def test_dirty_meters_precede_the_same_fixed_player_record(self):
        image = asm.load_game("X3")
        for hp, energy, clocks in ((21, 0x50, 1250), (0x95, 0xD7, 5138)):
            p = prepare(image, hp, 22, 8, 14, energy, 2, 2)
            self.assertEqual((clocks, []), work(p))
            p.actor(0x9D8)
            self.assertEqual(2550 + 1756, p.segment())
            self.assertEqual([(0x8DDF, 0x8FEB, 0x9D8, 0)], p.entries)
            self.assertEqual((16, 0x8DEF), (p.byte(0x6626), p.word(0x132)))
