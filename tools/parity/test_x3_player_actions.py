"""X3 USA player action directory, request gates and entered states.

The water cases use the unchanged stage 4 foreground and the complete slot
scheduler, with a fixed camera and supplied mapped input. Other controls use
a single player, the dispatcher alone or specific posting services. A
directory target checked before execution is not a claim of reachability
during a normal route.
"""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import Probe
from test_x3_bank01_pickups import foreground


D = 0x09D8
ACTIONS = (
    0x82C7, 0x8379, 0x83E3, 0x845C, 0x84DA, 0x85B8, 0x924B, 0x8613,
    0x8837, 0x8958, 0x8A29, 0x9353, 0x9364, 0x9CFD, 0x9365, 0x936E,
    0x8B30, 0x91E2, 0x9E9D, 0x9EDD, 0x9F1C, 0x9F51, 0xA009, 0xA01D,
    0xA01F, 0xA09D, 0xA09E, 0xA105, 0xA106, 0xA127, 0xA01E, 0xA020,
    0xA021, 0xA09A, 0xA09B, 0x936E, 0x93D9, 0x93FC, 0x9481, 0x989B,
    0x99F4, 0x9CFC, 0x8AB6, 0x8B7A, 0x8C73, 0x956B, 0x94EA, 0x9B2F,
    0x986A, 0x9868, 0x9827, 0xA1BA, 0x8C05, 0x8BCA, 0xA7D0, 0xA255,
    0xA246, 0xA2B3, 0x86F8, 0x8D6D, 0x8E9F, 0x9859,
)
RETURN_ONLY = (0x18, 0x2E, 0x30, 0x32, 0x36, 0x3C, 0x3E, 0x42, 0x44, 0x52, 0x58, 0x60, 0x62)


def player(image, action=0, *, x=2664, y=950, stage=4, mode=2, base=None):
    p = deepcopy(base) if base is not None else Probe(image, db=6)
    for a, value in ((D, 1 | mode << 8), (D + 2, action), (D + 5, x), (D + 8, y),
                     (D + 32, 0xB404), (D + 34, x), (D + 36, y), (0x09D6, 0x8A95),
                     (0x1E5D, 2560), (0x1E60, 832), (0x0A37, 0xFA80)):
        p.put(a, value, 2)
    for a, value in ((D + 39, 16), (0x1FD2, 16), (D + 14, 1), (D + 30, 64),
                     (D + 0x6F, 0x50), (0x1FAE, stage)):
        p.put(a, value)
    return p


def available(p):
    p.d = 0
    for a in (0xA4, 0xA6, 0xE8, 0xEA, 0xEC):
        p.put(a, 0, 2)
    p.put(0x09D3, 0)


def visit(p, ground=0):
    available(p)
    p.put(D + 43, ground)
    p.run(0x048000, limit=12000)


def surface_jump(image, y, *, jump="hold", final=6, base=None):
    """Yield post-$00:D957 states from fall $08/00 at (2664,y), zero speed.

    The camera is at (2560,832). Visit 0 receives fresh and held Jump unless
    jump="none". For jump="tap" only the first visit receives Jump. The
    velocity in each result is positive down in 1/256 px per visit, the
    opposite sign to native +$1C. Position uses the same fixed-point scale.
    """
    if jump not in ("hold", "tap", "none"):
        raise ValueError("Expected hold, tap or none")
    if base is None:
        base = foreground(image, 4, 4)
    p = player(image, 8, y=y, base=base)
    for a in (0x1E66, 0x1E68, 0x1E6E, 0x1E70):
        p.put(a, 2560, 2)
    for a in (0x1E6A, 0x1E6C, 0x1E78, 0x1E7E):
        p.put(a, 832, 2)
    for tick in range(final + 1):
        available(p)
        p.put(0x09CB, tick)
        press = jump != "none" and tick == 0
        p.put(D + 55, 128 if press or jump == "hold" else 0)
        p.put(D + 59, 128 if press else 0)
        p.run(0x00D957, limit=21000)
        if not p.trace.index(0x048000) < p.trace.index(0x04823F) < p.trace.index(0x04B58A):
            raise ValueError("Expected player before final terrain pass")
        if (p.word(0x1E5D), p.word(0x1E60)) != (2560, 832):
            raise ValueError("Unexpected camera motion")
        yield dict(tick=tick, x=p.word(D + 5) * 256 + p.byte(D + 4),
                   y=p.word(D + 8) * 256 + p.byte(D + 7),
                   vy=32768 - (p.word(D + 28) ^ 32768), gravity=p.byte(D + 30),
                   action=p.word(D + 2), script=p.byte(D + 0xAD), delay=p.byte(D + 0x4E),
                   flag=p.byte(D + 0xC2), floor=p.byte(D + 43) & 4,
                   samples=sum(p.trace.count(pc) for pc in (0x04A319, 0x04A327)),
                   selected=0x048570 in p.trace, launch=0x0493F8 in p.trace)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class PlayerActionTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def test_all_62_dispatch_edges_and_return_only_epilogue(self):
        self.assertEqual(len(ACTIONS), 62)
        self.assertEqual(len(set(ACTIONS)), 61)
        self.assertEqual(ACTIONS[0x1E // 2], ACTIONS[0x46 // 2])
        leaves = []
        for index, target in enumerate(ACTIONS):
            action = 2 * index
            p = Probe(self.image, db=6, d=D)
            p.put(D + 2, action)
            p.put(D + 0xAC, 255)
            sp = p.s
            addr = 0x040000 | target
            self.assertEqual(p.word(0x04824B + action), target)
            p.run(0x04823F, stop=(addr,), limit=2)
            self.assertEqual((p.pc, p.x, p.s, p.word(p.s + 1)), (addr, action, sp - 2, 0x8243))
            if asm.decode(self.image, addr, 8, 8).mnemonic == "RTS":
                leaves.append(action)
                p.s = sp
                p.run(0x04823F)
                self.assertEqual(p.trace, [0x04823F, 0x048241, addr, 0x048244, 0x048246,
                                           0x048248, 0x04A600, 0x04A602, 0x04A604])
                self.assertEqual((p.word(D + 2), p.byte(D + 0xAC), p.s), (action, 0xD6, sp))
        self.assertEqual(tuple(leaves), RETURN_ONLY)

    def test_pending_request_precedes_dispatch_and_postaction_can_replace_a_leaf(self):
        for action, request, end, pending in (
            (0x2E, 0x96, 0x0116, 0), (0x58, 0x96, 0x0058, 0x96), (0x58, 0x8C, 0x020C, 0),
        ):
            p = player(self.image, action)
            p.put(D + 0xA3, request)
            visit(p)
            self.assertEqual((p.word(D + 2), p.byte(D + 0xA3)), (end, pending))
        for override, expected in ((2, 0x6E), (4, 0x70), (6, 0x72), (8, 0x5C)):
            p = player(self.image, 0x58)
            p.d = D
            p.put(D + 0xB8, override)
            p.run(0x04823F)
            self.assertLess(p.trace.index(0x048C73), p.trace.index(0x04A609))
            self.assertEqual((p.word(D + 2), p.byte(D + 0xB8)), (expected, 0))

    def test_two_capture_entry_services_and_release(self):
        for site, held, prior in ((0x04D034, 8, 0), (0x04D04E, 0, 0x43)):
            p = player(self.image)
            p.put(D + 0x88, 0x43)
            p.put(D + 0xA5, 128)
            p.run(site)
            self.assertEqual((p.byte(D + 0x2F), p.byte(D + 0x30), p.byte(D + 0x88),
                              p.byte(D + 0xA3), p.byte(D + 0xA5)), (8, held, prior, 0x96, 0))
            visit(p)
            self.assertIn(0x049353, p.trace)
            self.assertEqual((p.word(D + 2), p.byte(D + 0xAD), p.word(D + 20)), (0x0116, 0x7B, 0xCF1C))
            visit(p)
            self.assertIn(0x049361, p.trace)
            self.assertEqual(p.word(D + 2), 0x0116)
            p.run(0x04D0C0)
            self.assertEqual((p.byte(D + 0xA3), p.byte(D + 0x30)), (0x88, 0))
            visit(p)
            self.assertEqual(p.word(D + 2), 0x0208)

    def test_checkpoint_four_initialization_and_supplied_phase_offsets(self):
        for stage, cp, flag, act in ((0, 0, 0, 0x5A), (4, 4, 1, 0x22), (0, 4, 1, 0x7A),
                                     (0, 4, 2, 0x64), (0, 4, 0, 0x64)):
            p = player(self.image, stage=stage, mode=0)
            p.put(0x1FB5, cp)
            p.put(0x1FB3, flag)
            visit(p)
            self.assertEqual(p.word(D + 2), act)
            if act not in (0x64, 0x7A):
                continue
            self.assertEqual((p.word(D + 5), p.word(D + 8), p.byte(D + 0xA2)), (704, 1872, 0x20))
            if flag == 1:
                self.assertLess(p.trace.index(0x048134), p.trace.index(0x04816E))
                p.put(D + 0x2F, 8)
                visit(p)
                self.assertEqual((p.word(D + 2), p.byte(D + 0x2F), p.byte(D + 0xAD), p.word(D + 20)),
                                 (0x1C, 0, 0x50, 0xCEBD))
                continue
            visit(p)
            self.assertEqual((p.word(D + 2), p.byte(D + 0xAD), p.word(D + 20)), (0x0264, 0x5C, 0xCEE3))
            self.assertEqual(tuple(p.byte(D + a) for a in (0x30, 0x64, 0x7D)), (2, 2, 2))
            for phase in range(2, 13, 2):
                q = deepcopy(p)
                q.put(D + 3, phase)
                visit(q)
                self.assertIn(0x049849 + 3 * (phase // 2 - 1), q.trace)
                self.assertEqual((q.byte(D + 3), q.byte(D + 19)), (phase, 1 if phase < 12 else 2))

    def test_conditionally_posted_alignment_in_air_and_after_contact(self):
        p = player(self.image)
        p.put(D + 0xA5, 0x90)
        p.put(D + 0x88, 3)
        p.run(0x04D222)
        self.assertEqual((p.byte(D + 0xA3), p.byte(D + 0xA5), p.byte(D + 0x88)), (0, 0x90, 3))
        p.put(D + 0xA5, 0x80)
        p.run(0x04D222)
        self.assertEqual((p.byte(D + 0xA3), p.byte(D + 0xA5), p.byte(D + 0x88),
                          p.byte(D + 0x6E)), (0xBA, 0, 0, 128))
        visit(p)
        self.assertEqual((p.word(D + 2), p.byte(D + 0xAD), p.word(D + 28)), (0x023A, 0x57, 0))
        visit(p)
        self.assertIn(0x04B86C, p.trace)
        self.assertEqual((p.word(D + 2), p.word(D + 28), p.byte(D + 7)), (0x023A, 0xFFC0, 64))
        visit(p, 4)
        self.assertEqual(p.word(D + 2), 0x043A)
        visit(p, 4)
        self.assertEqual((p.word(D + 2), p.byte(D + 0xAD)), (0x063A, 0x5C))

    def test_alignment_uses_unsigned_initial_choice_then_absolute_integer_distance(self):
        for dx, ticks, finish, fraction in (
            (43, 5, 47, 104), (46, 3, 47, 120), (47, 2, 47, 0), (48, 2, 48, 0),
            (49, 2, 49, 0), (50, 3, 48, 136), (53, 5, 48, 152), (-1, 5, -7, 32),
        ):
            p = player(self.image, x=2560 + dx)
            p.run(0x04D222)
            visit(p, 4)
            self.assertEqual(p.word(D + 2), 0x043A)
            visit(p, 4)
            right = 0 <= dx < 48
            self.assertEqual((p.word(D + 26), p.byte(D + 0x69)),
                             (0x0178, 64) if right else (0xFE88, 0))
            for tick in range(2, ticks + 1):
                self.assertEqual(p.byte(D + 3), 6)
                visit(p, 4)
            self.assertEqual((p.word(D + 5) - 2560, p.byte(D + 4)), (finish, fraction))
            if dx < 0:
                self.assertEqual((p.byte(D + 3), p.byte(D + 0x69)), (6, 0))
                continue
            self.assertEqual((p.byte(D + 3), p.byte(D + 0xAD), p.byte(D + 0x69)), (8, 0x50, 64))
            visit(p, 4)
            self.assertIn(0x04A1B9, p.trace)
            self.assertNotIn(0x04B862, p.trace)
            self.assertEqual((p.word(D + 5) - 2560, p.byte(D + 4)), (finish, fraction))

    def test_surface_material_and_both_jump_samples(self):
        base = foreground(self.image, 4, 4)
        probe = player(self.image, 8, base=base)
        probe.d = D
        for y, code in ((944, 0), (959, 0), (960, 14), (975, 14), (976, 13), (992, 13)):
            probe.put(D + 8, y, 2)
            probe.run(0x04BE4F)
            self.assertEqual(probe.a & 255, code)
        for y in range(943, 977):
            row, = surface_jump(self.image, y, base=base, final=0)
            admitted = 944 <= y <= 975
            self.assertEqual((row["selected"], row["action"]), (admitted, 0x48 if admitted else 0x208), y)
            self.assertEqual(row["samples"], 1 if 944 <= y <= 959 else 2, y)
            self.assertEqual((row["floor"], row["x"]), (0, 2664 * 256))

    def test_direct_jump_bypass_and_injected_phase_controls(self):
        base = foreground(self.image, 4, 4)
        p = player(self.image, 8, base=base)
        p.put(D + 59, 128)
        p.put(D + 60, 1)
        visit(p)
        self.assertIn(0x048568, p.trace)
        self.assertNotIn(0x04A30F, p.trace)
        self.assertEqual((p.word(D + 2), p.word(D + 28)), (6, 0x0553))
        p = player(self.image, 0x48, base=base)
        p.put(D + 0x55, 1)
        p.put(D + 0xC2, 64)
        visit(p)
        self.assertEqual((p.byte(D + 0x55), p.byte(D + 0xC2)), (1, 65))
        q = deepcopy(p)
        q.put(D + 0x4E, 0)
        visit(q)
        self.assertEqual((q.word(D + 2), q.byte(D + 0x4E)), (0x0148, 255))
        visit(p)
        self.assertEqual((p.byte(D + 0x55), p.word(D + 0x5C), p.word(D + 28)), (0, 0x0178, 0x0553))

    def test_water_jump_two_visit_delay_and_early_release(self):
        base = foreground(self.image, 4, 4)
        for y in (944, 950, 959, 960, 975):
            for jump in ("tap", "hold"):
                rows = list(surface_jump(self.image, y, base=base, jump=jump))
                self.assertEqual([r["action"] for r in rows[:3]], [0x48, 0x148, 6])
                self.assertEqual([r["delay"] for r in rows[:3]], [0, 1, 0])
                self.assertEqual([r["script"] for r in rows[:3]], [0x55, 0x5A, 0x5A])
                self.assertEqual([r["flag"] & 1 for r in rows[:3]], [0, 1, 1])
                self.assertEqual([r["tick"] for r in rows if r["launch"]], [2])
                self.assertEqual([r["y"] for r in rows[:3]], [y * 256] * 3)
                self.assertEqual([r["vy"] for r in rows[:3]], [0, 0, -1363])
                if jump == "hold":
                    self.assertEqual([r["action"] for r in rows[3:]], [0x206] * 4)
                    self.assertEqual([r["vy"] for r in rows[3:]], [-1299, -1235, -1171, -1107])
                    self.assertEqual(rows[-1]["y"], y * 256 - 4812)
                else:
                    self.assertEqual((rows[3]["action"], rows[3]["vy"], rows[3]["y"]),
                                     (0x208, 64, y * 256 + 64))
        for y, jump, speed in ((912, "hold", 128), (943, "hold", 97),
                               (976, "hold", 97), (950, "none", 97)):
            rows = list(surface_jump(self.image, y, base=base, jump=jump))
            self.assertTrue(all(r["action"] == 0x208 and not r["launch"] for r in rows))
            self.assertEqual([r["vy"] for r in rows[:2]], [64, speed])


if __name__ == "__main__":
    unittest.main()
