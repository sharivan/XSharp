"""Pinned X1 pickups and effects, with the original foreground and placement data.

Count slot dispatches independently of stage scheduling. The tests observe CPU
state, contact, persistence and request order. No rendering or device playback.
"""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
import native_layouts as layouts
import native_placements as placements
from native_probe import M, X, Probe


ITEM = 0x1628
PLAYER = 0x0BA8


def setup(cpu, selector, parameter, x=128, y=112):
    for offset, value in ((0, 1), (10, selector), (11, parameter)):
        cpu.put(ITEM + offset, value)
    for pos, value in ((ITEM + 5, x), (ITEM + 8, y),
                       (0x1E4D, x - 128), (0x1E50, y - 112)):
        cpu.put(pos, value & 0xFFFF, 2)
    return cpu


def contact(cpu, hp=16):
    cpu.put(PLAYER + 0x27, hp)
    cpu.put(PLAYER + 0x20, 0xA552, 2)
    for offset in (5, 8):
        cpu.put(PLAYER + offset, cpu.word(ITEM + offset), 2)


def step(cpu, *, stop=()):
    cpu.d = ITEM
    cpu.p |= M | X
    cpu.x &= 255
    cpu.y &= 255
    cpu.run(0x80D344, stop=stop, limit=5000)


def foreground(image, stage):
    spec = layouts.GAMES["X1"]
    row = layouts.pointer_rows(image, spec)[stage]
    layer = layouts.read_layer(layouts.Footprint(image), spec, row, False, descriptors=False)
    # The layout audit already compares these exact two buffers to the loader.
    cpu = Probe(image, db=0x86)
    for i, value in enumerate(layer.layout.grid):
        row_id, column = divmod(i, layer.layout.width)
        cpu.put(0x7EE800 + 32 * row_id + column, value)
    for i, value in enumerate(layer.expanded()):
        cpu.put(spec.map_base + i, value)
    cpu.put(0x0B92, row[4], 3)
    cpu.put(0x1F7A, stage)
    return cpu


def state(cpu):
    return tuple(cpu.byte(ITEM + offset) for offset in (1, 2, 3))


def signed(n):
    return (n ^ 0x8000) - 0x8000


def pickup_traces(image):
    """Return each original placement and its CPU snapshots without a player.

    Origins use integer world pixels. Visits count from initial dispatch and
    record absolute positions and rates in 1/256 pixels, right/down positive.
    Continue for two support checks after entry into phase four.
    """
    traces = []
    streams = placements.decode_directory(image, placements.DIRECTORIES["X1"])
    for stage, (_, _, events) in enumerate(streams):
        initial = None
        for event in events:
            if event.kind != 0 or event.selector not in (2, 5, 11):
                continue
            if initial is None:
                initial = foreground(image, stage)
            p = setup(deepcopy(initial), event.selector, event.parameter, event.x, event.y)
            visits = []
            arrival = None
            for tick in range(1, 65):
                step(p)
                _, phase, substep = state(p)
                visits.append(dict(
                    x=p.word(ITEM + 5) * 256 + p.byte(ITEM + 4),
                    y=p.word(ITEM + 8) * 256 + p.byte(ITEM + 7),
                    vx=signed(p.word(ITEM + 0x1A)), vy=-signed(p.word(ITEM + 0x1C)),
                    phase=phase, step=substep, visible=int(bool(p.byte(ITEM + 14) & 128)),
                    floor=int(bool(p.byte(ITEM + 0x2B) & 4)), collected=int(phase == 6),
                ))
                if phase == 4 and arrival is None:
                    arrival = tick
                if arrival is not None and tick == arrival + 2:
                    break
            else:
                raise AssertionError((stage, event.selector, event.x, event.y))
            traces.append(dict(stage=stage, selector=event.selector, parameter=event.parameter,
                               x=event.x, y=event.y, visits=visits))
    return traces


def flat(image, selector, parameter):
    cpu = setup(Probe(image, db=0x86), selector, parameter)
    cpu.put(0x0B92, 0x7F0000, 3)
    cpu.put(0x7F0001, 0x34)
    for column in range(16):
        cpu.put(0x7E2000 + 2 * (128 + column), 1, 2)
    cpu.put(0x1F9A, 16)
    return cpu


def settled(image, selector, parameter):
    cpu = flat(image, selector, parameter)
    for _ in range(48):
        step(cpu)
        if state(cpu)[1] == 4:
            return cpu
    raise AssertionError("No support on the test platform")


def locks(cpu):
    return tuple(cpu.byte(i) for i in range(0x1F13, 0x1F19))


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Set XSHARP_TEST_ROM_X1 for X1 USA")
class PickupTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.rom = asm.load_game("X1")

    def test_original_foreground_all_health_sub_tank_and_heart_positions(self):
        traces = pickup_traces(self.rom)
        self.assertEqual(len(traces), 29)
        results = {2: [], 5: [], 11: []}
        for record in traces:
            visits = record["visits"]
            origin = (record["x"] * 256, record["y"] * 256)
            self.assertEqual([(v["x"], v["y"]) for v in visits[:3]],
                             [origin, origin, (origin[0], origin[1] + 55)])
            self.assertEqual([v["visible"] for v in visits[:3]], [1, 0, 1])
            self.assertEqual([v["phase"] for v in visits[:3]], [0, 0, 2])
            self.assertEqual([v["vy"] for v in visits[:3]], [0, 0, 0])
            self.assertFalse(any(v["collected"] or v["vx"] for v in visits))
            self.assertEqual([v["phase"] for v in visits[-4:]], [2, 4, 4, 4])
            self.assertEqual([v["floor"] for v in visits[-4:]], [1, 1, 1, 1])
            self.assertEqual(visits[-3]["y"], visits[-1]["y"])
            self.assertEqual(visits[-1]["vy"], (len(visits) - 5) * 55)
            self.assertEqual(visits[-3]["step"], int(record["selector"] != 2))
            results[record["selector"]].append((record["stage"], record["parameter"],
                                               len(visits) - 2, visits[-1]["y"] // 256))
        # Stage, mask or subtype, first dispatch committing support, center Y.
        self.assertEqual(results[5], [
            (3, 32, 13, 887), (4, 128, 8, 631), (5, 16, 5, 647), (6, 64, 5, 919)])
        self.assertEqual(results[11], [
            (1, 128, 5, 1207), (2, 8, 5, 887), (3, 2, 5, 2359), (4, 16, 8, 985),
            (5, 4, 10, 1399), (6, 64, 5, 823), (7, 32, 5, 871), (8, 1, 5, 695)])
        self.assertEqual(results[2], [
            (0, 128, 8, 633), (0, 130, 10, 635), (1, 128, 7, 345), (2, 128, 7, 313),
            (3, 128, 5, 809), (3, 128, 5, 809), (3, 128, 5, 2409), (4, 128, 7, 665),
            (4, 128, 5, 633), (5, 128, 8, 1145), (5, 128, 17, 1401), (5, 128, 15, 1657),
            (5, 128, 9, 361), (11, 128, 5, 313), (11, 128, 8, 617),
            (11, 128, 5, 825), (11, 128, 5, 571)])

    def test_slot_reuse_delays_reset_and_culls_according_to_link_contract(self):
        for selector, parameter, descriptor, launch, linked in (
            (2, 2, 0xD89B, 757, False), (2, 128, 0xD8A5, 0, True),
            (5, 32, 0xD8BD, 0, True), (11, 32, 0xDAA3, 0, True)
        ):
            p = flat(self.rom, selector, parameter)
            p.put(ITEM + 0x1A, 0xFCFE, 2)
            p.put(ITEM + 0x1C, 0x0567, 2)
            p.put(ITEM + 12, 0x5A3D, 2)
            p.put(0x7E5A3D, 0xAB)
            p.put(0x0BB9, 0x7F)
            p.put(0x7F828C, 9)
            p.put(0x7F838C, 0x8F)
            p.put(0x7F8236, 11)
            p.put(0x7F8336, 0x8F)
            step(p)
            self.assertEqual((p.word(ITEM + 0x1A), p.word(ITEM + 0x1C)), (0xFCFE, 0x0567))
            self.assertEqual(p.word(ITEM + 32), descriptor)
            self.assertEqual((p.byte(ITEM + 17), p.byte(ITEM + 24)),
                             {2: (0x34, 0), 5: (0x35, 9), 11: (0xBF, 11)}[selector])
            p.put(0x1E4D, 192, 2)  # Relative X = -64 still admits the slot.
            step(p)
            self.assertEqual((p.word(ITEM + 0x1A), p.word(ITEM + 0x1C)), (0, launch))
            self.assertEqual(p.word(ITEM + 0x1E), 55)
            p.put(0x1E4D, 193, 2)
            step(p)
            self.assertEqual(state(p)[0], 0 if linked else 4)
            self.assertEqual(p.byte(0x7E5A3D), 0 if linked else 0xAB)
            self.assertEqual((p.m, p.ix), (8, 16 if linked else 8))
            if not linked:
                step(p)
                self.assertEqual((p.byte(ITEM), p.byte(0x7E5A3D)), (0, 0xAB))

    def test_sub_tank_can_be_lost_between_edge_contact_and_claim(self):
        p = settled(self.rom, 5, 32)
        self.assertEqual((p.word(ITEM + 8), p.byte(ITEM + 7)), (119, 8))
        p.put(ITEM + 12, 0x5A3D, 2)
        p.put(0x7E5A3D, 0xAB)
        contact(p)
        step(p)
        self.assertEqual((state(p), p.byte(0x1F3B)), ((2, 6, 0), 6))
        self.assertEqual((p.byte(0x1F99), p.byte(0x1F83), locks(p)), (0, 0, (0,) * 6))
        for reason in ("no hp", "all owned", "outside"):
            q = deepcopy(p)
            if reason == "no hp":
                q.put(0x0BCF, 128)
            elif reason == "all owned":
                for i in range(4):
                    q.put(0x1F83 + i, 0x81 + i)
            else:
                q.put(0x1E4D, 193, 2)
            step(q)
            self.assertEqual((q.byte(0x1F99), q.byte(0x1F3B), locks(q)), (0, 6, (0,) * 6))
            if reason == "outside":
                self.assertEqual((q.byte(ITEM), q.byte(0x7E5A3D)), (0, 0))
            else:
                self.assertEqual(state(q), (4, 6, 0))
                step(q)
                self.assertEqual((q.byte(ITEM), q.byte(0x1F3B), q.byte(0x7E5A3D)), (0, 0, 0xAB))
        p.put(PLAYER + 5, 5, 2)  # The claim does not repeat the collision probe.
        p.put(0x1F83, 0x87)
        p.put(0x1F85, 0x8D)
        step(p)
        self.assertEqual((state(p), p.byte(0x1F99), p.byte(ITEM + 0x27)), ((2, 6, 2), 32, 80))
        self.assertEqual([p.byte(i) for i in range(0x1F83, 0x1F87)], [0x87, 0x80, 0x8D, 0])
        self.assertNotIn(0x849C0E, p.trace)
        for remaining in range(79, -1, -1):
            step(p)
            self.assertEqual((p.byte(ITEM + 0x27), locks(p)), (remaining, (1,) * 6))
        self.assertEqual(state(p), (2, 6, 4))
        # Stop on entry to player restoration, before cartridge-dependent work.
        step(p, stop=(0x849FAD,))
        self.assertEqual((p.pc, state(p), locks(p)), (0x849FAD, (4, 6, 4), (0,) * 6))

    def test_inclusive_contact_and_heart_reward_begin_on_the_same_visit(self):
        for selector, param, radius_x, radius_y in (
            (2, 0, 12, 20), (2, 2, 10, 18), (5, 16, 12, 22), (11, 16, 12, 22)
        ):
            initial = settled(self.rom, selector, param)
            for dx, dy, hit in ((radius_x, radius_y, True), (-radius_x, -radius_y, True),
                                (radius_x + 1, 0, False), (0, -radius_y - 1, False)):
                q = deepcopy(initial)
                contact(q)
                q.put(PLAYER + 5, q.word(ITEM + 5) + dx, 2)
                q.put(PLAYER + 8, q.word(ITEM + 8) + 1 + dy, 2)
                q.put(PLAYER + 4, 255)
                q.put(PLAYER + 7, 255)
                step(q)
                self.assertEqual(state(q)[1] == 6, hit)
                self.assertEqual(0x848EEA in q.trace, selector == 5 or not hit)
                self.assertEqual(q.byte(0x1F9C), 16 if hit and selector == 11 else 0)
                self.assertEqual(locks(q), (int(hit and selector == 11),) * 6)
        q = deepcopy(initial)
        contact(q)
        q.put(0x1F9A, 31)
        step(q)
        self.assertEqual((state(q), q.byte(ITEM + 0x27)), ((2, 6, 2), 80))
        for _ in range(83):
            step(q)
        self.assertEqual((state(q), q.byte(0x1F9A), q.byte(0x0BCF)), ((2, 6, 4), 31, 16))
        step(q)
        self.assertEqual((state(q), q.byte(0x1F9A), q.byte(0x0BCF)), ((2, 6, 6), 32, 145))
        step(q, stop=(0x849FAD,))
        self.assertEqual((q.pc, locks(q)), (0x849FAD, (0,) * 6))
        contact(initial)
        initial.put(0x1F9A, 32)
        step(initial)
        self.assertEqual((state(initial), initial.byte(0x1F9C), locks(initial)), ((4, 6, 0), 16, (0,) * 6))

    def test_support_loss_and_expiry_precede_contact(self):
        for selector, parameter in ((2, 0), (2, 130), (5, 32), (11, 32)):
            p = settled(self.rom, selector, parameter)
            p.put(0x7F0001, 0)
            contact(p)
            step(p)
            self.assertEqual((state(p)[1], p.word(ITEM + 0x1C)), (2, 0))
            self.assertNotIn(0x849C0E, p.trace)
        for selector, parameter in ((2, 0), (2, 128), (5, 32), (5, 0)):
            p = settled(self.rom, selector, parameter)
            p.put(ITEM + 0x26, 1)
            contact(p)
            step(p)
            if parameter:
                self.assertEqual(state(p)[1], 6)
            else:
                self.assertEqual((state(p)[0], p.byte(ITEM + 0x26)), (4, 0))
                self.assertNotIn(0x849C0E, p.trace)

    def test_dynamic_health_apex_landing_blink_and_hidden_contact(self):
        p = flat(self.rom, 2, 0)
        for tick in range(1, 34):
            step(p)
            self.assertNotIn(0x848EEA, p.trace)
            if tick == 15:
                self.assertEqual((state(p)[1], p.word(ITEM + 0x1C)), (0, 42))
            if tick == 16:
                self.assertEqual((state(p)[1], p.word(ITEM + 0x1C)), (2, 0))
                self.assertEqual((p.word(ITEM + 8), p.byte(ITEM + 7)), (93, 41))
                self.assertNotIn(0x81E0F9, p.trace)
            if tick == 32:
                self.assertEqual((state(p)[1], p.byte(ITEM + 0x2B)), (2, 4))
                self.assertEqual((p.word(ITEM + 8), p.byte(ITEM + 7)), (121, 97))
        self.assertEqual((state(p), p.byte(ITEM + 0x26), p.byte(ITEM + 7)), ((2, 4, 0), 240, 8))
        step(p)
        self.assertIn(0x848F07, p.trace)
        self.assertIn(0x848EEA, p.trace)
        self.assertEqual((state(p), p.byte(ITEM + 0x26)), ((2, 4, 1), 239))
        p.put(ITEM + 0x26, 60)
        step(p)
        self.assertEqual((p.byte(ITEM + 0x26), p.byte(ITEM + 14)), (59, 129))
        p.put(0x1F83, 0x8D)
        p.put(0x1F84, 0x80)
        contact(p)
        step(p)
        self.assertEqual((p.byte(ITEM + 0x26), p.byte(ITEM + 0x27), p.byte(ITEM + 14)), (58, 255, 1))
        self.assertNotIn(0x8280B4, p.trace)
        self.assertEqual((p.byte(0x1F83), p.byte(0x1F84), state(p)), (142, 128, (4, 6, 0)))

    def test_health_launch_places_and_exact_full_hp_storage(self):
        for parameter in (0, 2, 128, 130):
            p = flat(self.rom, 2, parameter)
            p.put(0x1F83, 128)
            step(p)
            step(p)
            contact(p)
            step(p)
            if parameter & 128:
                self.assertEqual((state(p)[1], p.byte(0x1F83)), (2, 128))
                step(p)
            self.assertIn(0x82E4CE, p.trace)
            self.assertEqual(p.byte(0x1F83), 129 if parameter & 2 else 130)
            self.assertEqual(state(p), (4, 6, 0) if parameter & 2 else (2, 6, 6))

    def test_previous_ceiling_and_speed_cap_after_the_displacement(self):
        for selector, parameter in ((2, 0), (5, 16), (11, 16)):
            p = flat(self.rom, selector, parameter)
            step(p)
            step(p)
            p.put(ITEM + 0x2B, 8)
            step(p)
            self.assertEqual((state(p)[1], p.word(ITEM + 0x1C)), (2, 0))
            self.assertNotIn(0x828174, p.trace)
            self.assertNotIn(0x8280B4, p.trace)
            p.put(ITEM + 0x2B, 0)
            p.put(ITEM + 0x1C, 0xFB00, 2)
            p.put(0x7F0001, 0)  # Leave enough room below to observe the unclipped displacement.
            step(p)
            self.assertEqual(p.word(ITEM + 0x1C), 0xFB00)
            self.assertEqual((p.word(ITEM + 8), p.byte(ITEM + 7)), (117, 55))

    def test_stage_nine_timed_door_two_commands_and_nonlocal_return(self):
        streams = placements.decode_directory(self.rom, placements.DIRECTORIES["X1"])
        event, = (item for item in streams[9][2] if (item.kind, item.selector) == (0, 0x15))
        self.assertEqual((event.address, event.parameter, event.x, event.y), (0x859E2C, 10, 2296, 1431))
        p = setup(foreground(self.rom, 9), event.selector, event.parameter, event.x, event.y)
        p.put(0x1FA3, event.x - 128, 2)
        p.put(0x1FA5, event.y - 112, 2)
        # Supply the wait condition directly. A type-one writer is outside this test.
        p.put(0x1F3F, 1)
        commands = []
        changed = []
        sites = [0x7E411E, 0x7E413E, 0x7E415E, 0x7E4300, 0x7E4320, 0x7E4340]
        for tick in range(1, 203):
            # The two PLAs discard the indirect JSR return. Preserve the real
            # long frame and stop before its RTL crosses Probe's call boundary.
            step(p, stop=(0x81EC3F,))
            if 0x8088CD in p.trace:
                commands.append((tick, [a for a in p.trace if a in (0x81EC07, 0x81EC1F)],
                                 p.byte(0x0BA3)))
            if 0x849111 in p.trace:
                changed.append((tick, [p.word(site) for site in sites]))
                self.assertEqual((p.trace.count(0x849111), p.trace.count(0x80B8D7)), (6, 6))
            if 54 <= tick <= 117:
                self.assertEqual(state(p)[:2], (6, 118 - tick))
                self.assertEqual(0x848F07 in p.trace, tick != 54)
            self.assertEqual(0x8280B4 in p.trace, tick != 202)
        self.assertEqual(changed, [(2, [6, 11, 18, 6, 12, 18]), (202, [3, 8, 14, 3, 8, 14])])
        self.assertEqual(commands, [(44, [0x81EC07], 2), (118, [0x81EC1F], 4)])
        self.assertEqual((p.word(0x0B72), p.word(0x0B74)), (64, 64))
        self.assertEqual((p.byte(ITEM), p.byte(0x1F3F)), (0, 1))
        self.assertEqual((p.pc, p.s, p.word(0x1FD), p.byte(0x1FF)), (0x81EC3F, 0x1FC, 0xF3C8, 0x80))

    def test_smoke_old_speed_sign_controls_final_integration(self):
        slot = 0x1928
        for direction, terminal in ((1, 33), (-1, 32)):
            p = Probe(self.rom, db=0x86, d=slot)
            for index, value in ((0, 1), (4, 225), (5, 128), (7, 43), (8, 112),
                                 (10, 9), (11, 128), (12, int(direction < 0))):
                p.put(slot + index, value)
            for tick in range(1, terminal + 1):
                p.run(0x80D367, stop=(0x80D372,))
                distance = tick * 192 - 3 * tick * (tick - 1)
                self.assertEqual(p.word(slot + 5) * 256 + p.byte(slot + 4), 128 * 256 + 225 + direction * distance)
                self.assertEqual(p.word(slot + 8) * 256 + p.byte(slot + 7), 112 * 256 + 43 - 512 * tick)
                self.assertEqual(p.word(slot + 0x1C), 512)
                self.assertEqual(p.byte(slot + 0x1E), 120)
                self.assertEqual(0x8280B4 in p.trace, tick < terminal)
                self.assertEqual(p.byte(slot), int(tick < terminal))
                self.assertEqual(signed(p.word(slot + 0x1A)), direction * (192 - min(tick, terminal - 1) * 6))
                self.assertEqual(p.byte(slot + 17), 4 if direction == 1 else 68)
                self.assertLess(p.trace.index(0x848EEA), p.trace.index(0x82820A))


if __name__ == "__main__":
    unittest.main()
