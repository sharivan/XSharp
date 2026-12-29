"""X2 USA opening actor $13, Mecha Arm fallback and Rightod flight probes."""

from copy import deepcopy
from hashlib import sha256
from struct import pack

import json
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game, read
import native_placements as placements
from native_probe import Probe, M, X
from test_x2_bank01_pickups import foreground


BODY, ANCHOR, CLAW, SHOT, ITEM = 0x0D18, 0x0D58, 0x0D98, 0x10D8, 0x1578
GROUP, GRIP, TARGET = 0x7FCD70, 0x7FCD6C, 0x7FCD6A


def point(p, slot):
    return p.word(slot + 5), p.word(slot + 8)


def place(p, slot, event):
    p.put(slot, 1)
    p.put(slot + 5, event.x, 2)
    p.put(slot + 8, event.y, 2)
    p.put(slot + 10, event.selector | event.parameter << 8, 2)


def intro_setup(image):
    """One admitted marker, one batch. The first item pass below is visit zero."""
    events = placements.decode_directory(image, placements.DIRECTORIES["X2"])[0][2]
    marker, anchor = events[38], events[44]
    p = foreground(image, 0)
    place(p, 0x1D18, marker)
    for address, value in ((0x09DD, 5552), (0x09E0, 924), (0x1E5D, 5424), (0x1E60, 800)):
        p.put(address, value, 2)
    # Duplicate query, actual child allocation and initialization, then one batch.
    for _ in range(3):
        p.run(0x00D05E)
    return p, marker, anchor


def intro_visit(p, tick, anchor, weapon=0):
    """One weapon, item and actor pass. Sample before this visit's small-object pass.

    Camera, admission of the second placement, player and launch pose are inputs.
    Subsequent event batches and objects outside these pools are excluded.
    """
    if tick:
        p.run(0x00D008, limit=11000)
    p.put(0x09CC, tick)
    for address in (0xE9, 0xEA, 0xA4, 0x09D3, 0x1F38):
        p.put(address, 0)
    if 110 <= tick < 410:
        p.put(0x1E5D, 5424 + 688 * (tick - 109) // 300, 2)
    if tick == 465 and anchor is not None:
        place(p, ANCHOR, anchor)
    if tick == 550:
        for address, value in ((0x09DD, 6190), (0x09E0, 951), (0x09E9, 64), (0x09F8, 0xA153), (0x09FF, 16)):
            p.put(address, value, 2)
    if tick == 551 and weapon is not None:
        for address, value in ((SHOT, 1), (SHOT + 10, weapon), (SHOT + 60, 2),
                               (SHOT + 4, 128), (SHOT + 7, 64), (0x0A0D, 1)):
            p.put(address, value)
    p.run(0x00CEAB, stop={0x00CF10}, limit=13000)


def intro_carry_samples(image, weapon=0, deploy=True, count=816):
    """Emit physical sample points and the clock shared by the anchor and claw."""
    p, _, anchor = intro_setup(image)
    for tick in range(count):
        intro_visit(p, tick, anchor if deploy else None, weapon)
        yield intro_sample(p, tick)


def intro_sample(p, tick):
    return dict(tick=tick, body=point(p, BODY), bodyID=p.byte(BODY + 10), active=p.byte(BODY),
                action=p.byte(BODY + 2), hp=p.byte(BODY + 39), count=p.byte(0x1F61), group=p.byte(GROUP),
                player=point(p, 0x09D8), claw=point(p, CLAW), clawAction=p.byte(CLAW + 2),
                target=p.word(TARGET), grip=p.byte(GRIP), hold=p.byte(0x7FCD69),
                vy=p.word(BODY + 28), fraction=p.byte(BODY + 7), debris=p.byte(BODY + 57))


RIGHTOD = 0x0D98


def enemy_visit(p, tick):
    p.put(0x09CC, tick)
    for a in (0xE9, 0xEA, 0xA4, 0x09D3):
        p.put(a, 0)
    p.run(0x00D1C1, limit=12000)


def farmer(image):
    p = foreground(image, 2)
    event = placements.decode_directory(image, placements.DIRECTORIES["X2"])[2][2][74]
    place(p, 0x0D18, event)
    for a, value in ((0x09DD, 3424), (0x09E0, 360), (0x1E5D, 3284), (0x1E60, 221),
                     (0x1F53, 3), (0x09F8, 0xA153), (0x09FF, 16)):
        p.put(a, value, 2)
    return p, event


def rightod_target_samples(image):
    """Branch at the first turn of pursuit. Positive vy here points upward."""
    base, _ = farmer(image)
    for tick in range(120):
        enemy_visit(base, tick)
    for hp in (0, 0x80, 16):
        for offset in (0, 128):
            for blocked in (0, 1):
                p = deepcopy(base)
                p.put(0x09FF, hp)
                p.put(0x1F60, blocked)
                p.put(0x09DD, 3420 + offset, 2)
                p.put(0x09E0, 419, 2)
                enemy_visit(p, 120)
                r = RIGHTOD
                yield dict(hp=hp, blocked=blocked, target=point(p, 0x09D8), tested=0x02C272 in p.trace,
                           aiming=0x02C291 in p.trace, state=p.byte(r + 52), counter=p.byte(r + 53),
                           velocity=(p.word(r + 26), p.word(r + 28)), position=point(p, r),
                           fractions=(p.byte(r + 4), p.byte(r + 7)))


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2Bank02Actors(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def probe(self, d=0, **registers):
        return Probe(self.image, db=6, d=d, **registers)

    def test_mecha_arm_all_resident_color_banks_and_parts(self):
        from native_object_programs import probe_set
        source = Path(__file__).resolve().parents[2] / "docs/parity/native-object-programs/x2.json"
        data = json.loads(source.read_text(encoding="utf-8"))
        for stage, index in ((0, 5), (0, 6), (9, 5), (9, 6), (9, 7)):
            with self.subTest(stage=stage, index=index):
                cpu, _ = probe_set("X2", self.image, data, stage, index)
                attribute = 0x29 if stage == 9 else 0x2F
                self.assertEqual((cpu.byte(0x7F8201), cpu.byte(0x7F8301)), (0 if stage == 9 else 96, attribute))
                start = 0x400 + (attribute & 14) * 16
                self.assertEqual(bytes(cpu.byte(start + i) for i in range(32)), read(self.image, 0x05B1C0, 32))
                for selector in (5, 7):
                    actor = self.probe(BODY)
                    actor.put(BODY + 10, selector)
                    actor.put(0x7F8301, attribute)
                    actor.run(0x00DA22)
                    self.assertEqual((actor.byte(BODY + 22), actor.byte(BODY + 17)), (3, attribute))

    def test_opening_factory_uninterrupted_belt_and_cover(self):
        """Paired with X2AssemblyMotion. The small-object pass follows the actor sample."""
        p, _, _ = intro_setup(self.image)
        digest = sha256()
        for tick in range(665):
            intro_visit(p, tick, None, None)
            # The middle item alone queues the belt program on the shared 8-update clock.
            queue = [p.byte(0x09A2 + i) for i in range(0, p.byte(0x09D3) & 30, 2)]
            self.assertEqual(queue.count(0x72), int(8 <= tick <= 656 and tick % 8 == 0), tick)
            if tick in (400, 408, 472, 488):
                self.assertEqual(point(p, BODY), (6145, 945))
            for piece in range(5):
                a = 0x1518 + 48 * piece
                digest.update(pack("<12i", p.byte(a + 1), p.byte(a + 2),
                                   p.word(a + 5) * 256 + p.byte(a + 4), p.word(a + 8) * 256 + p.byte(a + 7),
                                   p.word(a + 26), (p.word(a + 28) + 32768) % 65536 - 32768,
                                   p.byte(a + 38), p.byte(a + 39), p.byte(a + 40), p.byte(a + 42),
                                   p.byte(a + 43), p.byte(a + 23) & 127))
            if 8 <= tick <= 476:
                digest.update(pack("<2i", p.byte(0x1819), p.byte(0x182F) & 127))
            if tick in (7, 8, 123, 309, 632, 633, 634, 635, 636, 637):
                ident, state, action, step, hp = (p.byte(BODY + k) for k in (10, 1, 2, 3, 39))
                self.assertEqual((ident, state, action, step, hp, p.byte(GROUP)), {
                    7: (19, 2, 0, 0, 0, 2), 8: (19, 2, 0, 0, 0, 2),
                    123: (19, 2, 0, 0, 4, 2), 309: (19, 2, 0, 0, 4, 2),
                    632: (19, 2, 2, 0, 4, 2), 633: (10, 0, 0, 0, 4, 8),
                    634: (10, 2, 0, 0, 1, 8), 635: (10, 2, 2, 0, 1, 8),
                    636: (10, 2, 2, 2, 1, 8), 637: (10, 2, 2, 4, 1, 8)
                }[tick])
        self.assertEqual(digest.hexdigest().upper(), "263D2A482FEC669BCA926E07492F225AF0BD8619011ACDB694D23920821D26BB")

    def test_opening_middle_item_hands_a_wounded_body_to_mecha_arm(self):
        p, marker, anchor = intro_setup(self.image)
        self.assertEqual((marker.kind, marker.selector, marker.address, marker.x, marker.y),
                         (2, 7, 0x29D516, 5552, 912))
        self.assertEqual((anchor.kind, anchor.selector, anchor.address, anchor.x, anchor.y),
                         (3, 5, 0x29D546, 6344, 856))
        self.assertEqual([p.word(0x1522 + i * 48) for i in range(5)], [9 + 256 * i for i in range(5)])
        self.assertIn(0x04DB5E, p.trace)
        expected = {
            # visit: body origin, claw origin, target, grip, claw action, body action, pause
            667: ((6294, 945), (6344, 946), 0, 0, 0, 0, 0),
            668: ((6297, 945), (6344, 946), BODY, 0, 2, 0, 0),
            677: ((6319, 945), (6328, 940), BODY, 1, 2, 0, 0),
            678: ((6319, 945), (6326, 940), BODY, 1, 4, 6, 50),
            728: ((6326, 948), (6326, 940), BODY, 1, 4, 6, 0),
            750: ((6374, 937), (6377, 929), BODY, 1, 4, 6, 0),
            775: ((6400, 916), (6401, 907), BODY, 0, 6, 6, 0),
            776: ((6401, 915), (6402, 906), 0, 0, 0, 6, 0),
            777: ((6401, 915), (6402, 905), 0, 0, 0, 8, 0),
        }
        carry = sha256()
        for tick in range(816):
            if tick == 551:
                self.check_shot_controls(deepcopy(p), anchor)
            if tick == 668:
                other = deepcopy(p)
                other.put(0x09DD, 6310, 2)
                intro_visit(other, tick, anchor)
                self.assertEqual((other.word(TARGET), other.byte(GRIP)), (0x09D8, 0))
            intro_visit(p, tick, anchor)
            if tick == 7:
                self.assertLess(p.trace.index(0x07F2C6), p.trace.index(0x02B5F7))
                self.assertEqual((p.word(BODY + 51), p.word(BODY + 32), p.byte(BODY + 18), p.byte(GROUP),
                                  p.byte(0x1F61), p.byte(BODY + 48)), (ITEM, 0xC393, 6, 2, 1, 1))
            if tick in (8, 34, 123, 309):
                self.assertEqual(point(p, BODY), (p.word(ITEM + 5), p.word(ITEM + 8) - 28))
                self.assertEqual(p.byte(BODY + 39), 0 if tick == 8 else 4)
                self.assertEqual(p.word(BODY + 32), {123: 0xC39D, 309: 0xC3A7}.get(tick, 0xC393))
            if tick == 551:
                self.assertLess(p.trace.index(0x00D0A0), p.trace.index(0x00CFA1))
                self.assertLess(p.trace.index(0x00CFA1), p.trace.index(0x00D1C1))
                self.assertLess(p.trace.index(0x08DA9B), p.trace.index(0x02B62F))
                self.assertEqual((point(p, SHOT), point(p, BODY), p.word(SHOT + 32), p.byte(SHOT + 1)),
                                 ((6215, 945), (6215, 945), 0xB5DA, 8))
                self.assertEqual((p.byte(BODY + 39), p.byte(GROUP)), (0x81, 6))
            if 552 <= tick <= 815:
                self.assertEqual((p.byte(BODY + 39), p.byte(GROUP)), (1, 6))
            if tick == 632:
                self.assertEqual((p.byte(ITEM + 43), p.byte(ITEM + 38), p.byte(BODY + 2)), (8, 1, 0))
                self.assertIn(0x02B6FA, p.trace)
            if tick in expected:
                row = intro_sample(p, tick)
                fields = ("body", "claw", "target", "grip", "clawAction", "action", "hold")
                self.assertEqual(tuple(row[k] for k in fields), expected[tick])
                self.assertEqual((row["player"], row["count"], row["bodyID"]), ((6190, 951), 1, 0x13))
            if 664 <= tick <= 777:
                sample = [*point(p, BODY), *point(p, CLAW), p.byte(0x7FCD69), p.byte(CLAW + 23) & 127]
                for a in range(0x1818, 0x1D18, 32):
                    if p.byte(a) and p.byte(a + 10) == 4:
                        sample.extend([*point(p, a), p.byte(a + 23) & 127])
                carry.update(pack("<21i", *sample))
            if tick == 677:
                self.assertLess(p.trace.index(0x02B68F), p.trace.index(0x078F70))
            if tick == 678:
                self.assertLess(p.trace.index(0x02B715), p.trace.index(0x078D8D))
            if 777 <= tick <= 802:
                steps = tick - 777
                self.assertEqual((p.word(BODY + 28), p.word(BODY + 30)), (-64 * steps & 65535, 64))
                self.assertEqual(p.word(BODY + 8) * 256 + p.byte(BODY + 7),
                                 915 * 256 + 32 * steps * (steps + 1))
            if tick == 803:
                self.assertIn(0x02B7A4, p.trace)
                self.assertNotIn(0x02B79F, p.trace)
                self.assertEqual((point(p, BODY), p.word(BODY + 1), p.byte(BODY + 57)), ((6401, 996), 4, 10))
            if 804 <= tick <= 813:
                self.assertEqual(p.byte(BODY + 57), 813 - tick)
                self.assertIn(0x02B805, p.trace)
            if tick == 814:
                self.assertEqual((p.byte(BODY + 2), p.byte(0x1F61), p.trace.count(0x00851E)), (1, 1, 2))
                self.assertLess(p.trace.index(0x08E0F0), p.trace.index(0x02B7C1))
        self.assertEqual((p.word(BODY), p.byte(0x1F61)), (0, 0))
        self.assertIn(0x02B809, p.trace)
        self.assertEqual(carry.hexdigest().upper(), "2818EABBF1C74A605EB5D12C316225AEB9E2F4A0B02D05575C4BFF328F922090")

    def check_shot_controls(self, p, anchor):
        lethal = deepcopy(p)
        intro_visit(lethal, 551, anchor, 1)
        self.assertEqual((lethal.byte(BODY + 39), lethal.word(BODY + 1), lethal.byte(GROUP)), (0x80, 0x0204, 0))
        self.assertIn(0x02B65A, lethal.trace)
        intro_visit(lethal, 552, anchor, 1)
        self.assertEqual((lethal.word(BODY), lethal.byte(0x1F61)), (0, 0))
        for tick in range(551, 635):
            intro_visit(p, tick, anchor, None)
            if tick == 632:
                self.assertEqual((p.byte(GROUP), p.byte(BODY + 2)), (2, 2))
            if tick == 633:
                self.assertIn(0x02B71E, p.trace)
                self.assertEqual((p.word(BODY + 10), p.word(BODY + 1), p.byte(GROUP)), (0x010A, 0, 8))
        self.assertIn(0x02B1B2, p.trace)
        self.assertNotIn(0x02B1AE, p.trace)
        self.assertEqual((p.byte(0x1F61), p.byte(BODY + 39)), (1, 1))

    def test_group_index_contact_gate_and_late_pickup_without_grip(self):
        for phase, timer, substate in ((0, 0, 0), (2, 1, 0), (4, 1, 0), (6, 1, 0), (8, 1, 2), (10, 1, 4)):
            p = self.probe(BODY)
            p.put(BODY + 51, ITEM, 2)
            p.put(BODY + 54, 2)
            p.put(ITEM + 42, 1)
            p.put(ITEM + 43, phase)
            p.put(ITEM + 38, timer)
            p.put(ITEM + 5, 120, 2)
            p.put(ITEM + 8, 140, 2)
            p.put(BODY + 32, 0xC393, 2)
            p.put(GROUP + 2, 0x8A)
            p.run(0x02B68F)
            self.assertEqual((point(p, BODY), p.byte(BODY + 2)), ((120, 112), substate))
            self.assertEqual(p.word(BODY + 32), 0xC393 if not phase else 0xC39D if phase == 2 else 0xC3A7)
            self.assertEqual((p.byte(GROUP), p.byte(GROUP + 2)), (0, 0x82 if phase == 10 else 0x8A))
            self.assertEqual((p.byte(BODY + 39), p.byte(BODY + 48)), (4, 4) if phase < 8 else (0, 0))
        for x, target, routine, substate in ((319, 0, 2, 4), (319, BODY, 2, 6), (320, BODY, 4, 4)):
            p = self.probe(BODY)
            p.put(BODY + 1, 0x0402, 2)
            p.put(BODY + 5, x, 2)
            p.put(BODY + 8, 112, 2)
            p.put(TARGET, target, 2)
            p.put(GROUP, 0x86)
            self.assertEqual(p.byte(GRIP), 0)
            p.run(0x02B73D)
            self.assertEqual((p.byte(BODY + 1), p.byte(BODY + 2)), (routine, substate))
            self.assertEqual(p.byte(GROUP), 0x80 if substate == 6 else 0x86)
        p = self.probe(BODY)
        p.put(GRIP, 1)
        p.put(TARGET, BODY + 64, 2)
        p.put(BODY + 51, ITEM, 2)
        p.put(ITEM + 8, 112, 2)
        p.run(0x02B68F)
        self.assertEqual((p.byte(BODY + 2), p.word(BODY + 8)), (0, 84))

    def test_falling_damage_chooses_the_longer_retirement_path(self):
        p = self.probe(BODY)
        p.put(BODY + 1, 0x0802, 2)
        p.put(BODY + 5, 120, 2)
        p.put(BODY + 8, 112, 2)
        p.put(GROUP, 6)
        p.run(0x02B65A)
        self.assertEqual((p.word(BODY + 1), p.byte(GROUP)), (4, 0))
        p.run(0x02B7AF)
        self.assertEqual((p.word(BODY + 1), p.trace.count(0x00851E)), (0x0104, 2))
        p.run(0x02B7AF)
        self.assertEqual((p.word(BODY), p.byte(0x1F61)), (0, 0))

    def test_fragment_retry_preserves_count_then_initializes_exactly_ten_children(self):
        p = self.probe(BODY)
        p.put(BODY + 5, 6401, 2)
        p.put(BODY + 8, 996, 2)
        p.put(BODY + 17, 0x24)
        p.run(0x02B7A4)
        for slot in range(0x1818, 0x1D18, 32):
            p.put(slot, 1)
        p.run(0x02B7AF)
        self.assertEqual((p.byte(BODY + 57), p.ix, p.pc), (10, 8, 0x02B7CF))
        for i in range(10):
            slot = 0x1818 + 32 * i
            p.put(slot, 0, 2)
            p.put(slot + 12, 0xFFFF, 2)
            p.p |= M | X  # each normal type 3 dispatch narrows both widths
            p.run(0x02B7AF)
            count = 9 - i
            self.assertEqual((p.byte(BODY + 57), p.ix, p.pc), (count, 16, 0x02B808))
            self.assertEqual((p.word(slot), point(p, slot), p.byte(slot + 10), p.word(slot + 12)),
                             (1, (6401, 996), 0x2B, 0))
            self.assertEqual((p.byte(slot + 11), p.byte(slot + 17)), (0x80 + (count >> 2), 0x24 | ((count & 3) << 6)))

    def test_rightod_first_reaim_uses_last_target_even_without_living_hp(self):
        rows = list(rightod_target_samples(self.image))
        self.assertEqual(len(rows), 12)
        for row in rows:
            tested = row["hp"] == 16 and row["blocked"] == 0
            centered = row["target"] == (3420, 419)
            attached = tested and centered
            self.assertEqual((row["tested"], row["aiming"]), (tested, not attached))
            self.assertEqual((row["state"], row["counter"]), (2, 1) if attached else (0, 15))
            if attached:
                expected = ((0, 0), (3420, 419), (0, 0))
            elif centered:
                expected = ((0, 384), (3420, 417), (0, 128))
            else:
                expected = ((384, 0), (3421, 419), (128, 0))
            self.assertEqual((row["velocity"], row["position"], row["fractions"]), expected)

    def test_rightod_opening_reaim_weather_edges_dormancy_and_wake(self):
        p, event = farmer(self.image)
        self.assertEqual((event.address, event.kind, event.selector, event.x, event.y),
                         (0x29DCFD, 3, 0x21, 3384, 296))
        r = RIGHTOD
        checks = {
            # visit: action, substep, charged, hit descriptor, x, y
            62: (0, 0, 0, 0xCA2E, 3420, 419),
            64: (0, 4, 0, 0xCA2E, 3420, 419),
            119: (2, 0, 0, 0xCA1A, 3420, 419),
            120: (2, 2, 0, 0xCA1A, 3421, 419),
            121: (2, 4, 0, 0xCA1A, 3423, 419),
            155: (2, 0, 1, 0xCA24, 3474, 419),
            156: (2, 6, 1, 0xCA24, 3475, 419),
            157: (2, 8, 1, 0xCA24, 3477, 419),
            191: (2, 0, 0, 0xCA1A, 3528, 419),
            192: (6, 0, 0, 0xCA1A, 3529, 419),
            193: (6, 1, 0, 0xCA1A, 3529, 419),
            221: (4, 0, 0, 0xCA1A, 3529, 404),
            222: (4, 2, 0, 0xCA1A, 3529, 404),
            261: (4, 4, 0, 0xCA2E, 3529, 404),
            300: (0, 0, 0, 0xCA2E, 3529, 404),
            302: (0, 4, 0, 0xCA2E, 3529, 404),
        }
        aims = []
        for tick in range(303):
            if tick == 120:
                p.put(0x09DD, 3548, 2)
                p.put(0x09E0, 419, 2)
            if tick in (156, 192, 300):
                p.put(0x1F53, 2 if tick == 192 else 1)
            enemy_visit(p, tick)
            if tick in checks:
                self.assertEqual((p.byte(r + 2), p.byte(r + 3), p.byte(r + 54), p.word(r + 32),
                                  *point(p, r)), checks[tick], tick)
            if 0x02C291 in p.trace:
                aims.append(tick)
            if tick == 62:
                self.assertLess(p.trace.index(0x02C0F6), p.trace.index(0x02C16E))
                self.assertEqual((p.byte(0x0D62), p.byte(r + 10), p.byte(0x1F5D)), (0x24, 0x27, 1))
            if tick == 155:
                for weather, phase in ((1, 6), (2, 6), (3, 0)):
                    q = deepcopy(p)
                    q.put(0x1F53, weather)
                    enemy_visit(q, 156)
                    self.assertEqual((q.byte(r + 2), q.byte(r + 3)), (2, phase))
            if tick == 191:
                q = deepcopy(p)
                enemy_visit(q, 192)
                self.assertEqual((q.byte(r + 2), q.byte(r + 3), q.byte(r + 54)), (2, 0, 0))
                self.assertIn(0x02C2CC, q.trace)
            if tick == 192:
                self.assertLess(p.trace.index(0x02C2E2), p.trace.index(0x02C2AC))
            if tick == 193:
                self.assertEqual(p.word(r + 28), 1024)
                self.assertNotIn(0x02C381, p.trace)
            if tick == 221:
                self.assertEqual((p.byte(r + 43) & 4, p.word(r + 28)), (4, 0xFD40))
                self.assertNotIn(0x02C381, p.trace)
            if tick == 301:
                q = deepcopy(p)
                q.put(0x1F53, 2)
                enemy_visit(q, 302)
                self.assertEqual(q.byte(r + 3), 2)
        self.assertEqual(aims, [120, 135, 150, 165, 180])

    def test_rightod_32_signed_vectors_and_counter_wrap(self):
        r = RIGHTOD
        quarter = (0, 99, 195, 284, 361, 425, 472, 501, 512)

        def folded(code):
            i = code & 15
            v = quarter[min(i, 16 - i)]
            return -v if code & 16 else v

        # North through east, then rotate clockwise through the next three quadrants.
        axis = ((0, -64), (16, -64), (32, -64), (48, -64), (64, -64), (64, -48), (64, -32), (64, -16))
        for code in range(32):
            dx, dy = axis[code & 7]
            for _ in range(code // 8):
                dx, dy = -dy, dx
            p = self.probe(r)
            p.put(r + 5, 3420, 2)
            p.put(r + 8, 419, 2)
            p.put(0x09DD, 3420 + dx, 2)
            p.put(0x09E0, 419 + dy, 2)
            p.put(r + 53, 1)
            p.run(0x02C289)
            raw = tuple(int.from_bytes(read(self.image, 0x06F324 + 4 * code + i, 2), "little", signed=True)
                        for i in (0, 2))
            self.assertEqual(raw, (folded(code), folded(code + 8)))
            vx, up = (s - (s >> 2) for s in raw)
            self.assertEqual((p.word(r + 26), p.word(r + 28)), (vx & 65535, up & 65535))
            self.assertEqual((p.word(r + 5) * 256 + p.byte(r + 4), p.word(r + 8) * 256 + p.byte(r + 7)),
                             (3420 * 256 + vx, 419 * 256 - up))
            self.assertEqual((p.byte(r + 53), p.trace.count(0x02C59A), p.m, p.ix), (15, 2, 8, 8))
        p = self.probe(r)
        p.put(r + 26, 1, 2)
        p.run(0x02C289)
        self.assertEqual((p.byte(r + 53), p.byte(r + 4)), (255, 1))
        self.assertNotIn(0x02C291, p.trace)


if __name__ == "__main__":
    unittest.main()
