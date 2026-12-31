"""B405/B406. Exercise both selector visits and the last rematch on a single CPU state."""

from hashlib import sha256
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import Probe
import native_x2_rematch_camera as camera
import native_x2_sigma_hub as hub
import test_x2_crab_rematch as route


def load_maps(p, stage):
    """The same foreground decoder and work pointers as the isolated pad control."""
    spec = route.layouts.GAMES["X2"]
    row = route.layouts.pointer_rows(p.image, spec)[stage]
    layer = route.layouts.read_layer(route.layouts.Footprint(p.image), spec, row, False, descriptors=False)
    for i, value in enumerate(layer.layout.grid):
        r, c = divmod(i, layer.layout.width)
        p.put(0x7EE800 + 32*r + c, value)
    for i, value in enumerate(layer.expanded()):
        p.put(spec.map_base + i, value)
    p.put(0x09C2, row[4], 3)
    p.put(0x09C5, row[3], 3)
    p.put(0x09C8, row[8], 3)
    p.put(0x1FEC, row[3] >> 16)


def profile(image):
    p = Probe(image, db=6)
    load_maps(p, 12)
    p.run(0x82A7, stop=(0x82B4,))
    p.run(0xCE41, limit=1400)
    for a in (0x7F5E, 0x6620, *range(0x6000, 0x6600)):
        p.put(a, 0)
    p.put(0x1FD1, 16)
    p.put(0x09D6, 0x634B, 2)
    for i in range(8):
        p.put(0x1FBA + 2*i, 0xDC00, 2)
    p.put(0x1FAE, 3)
    p.put(0x1FD5, 18)
    p.put(0x1FD2, 1)
    p.keys, p.requests = [], []
    p.put(0xD0, 2)
    return p


def selector(p, first, *, confirm=True, count=180, edges=None):
    """Present a fresh Start edge to each live cursor. Service its own slot-three request."""
    p.put(0x66, hub.stack(p.image, 3), 2)
    worker = hub.Message(p, "start")
    presses, visits = [], []
    for t in range(count):
        route.drain(p)
        p.put(0x09CB, first + t + 1)
        p.put(0x09CC, first + t + 1)
        mode, phase = p.byte(0xD1), p.byte(0x1E59)
        press = confirm and mode == 0 and phase == 10 and (edges is None or t in edges)
        if press:
            presses.append(t)
        p.put(0xAD, 16 if press else 0)
        if mode == 0 and phase == 12:
            p.d = 0x1E58
            route.run(p, 0xBFF8)
            p.d = 0
        else:
            route.run(p, 0x96D1 if mode == 0 else 0x96F5, limit=42000)
        if p.byte(0x60):
            visits.append(t)
            worker.admit(set())
        if p.byte(0xD1) == 4:
            break
    return presses, visits, t


def campaign(p):
    return tuple(p.byte(a) for a in (0xD1, 0xD2, 0x1FAD, 0x1FAE, 0x1FB4, 0x1FD4, 0x1FD9))


def intermission(p, first, confirm):
    """Wait in $00:EFE1. Capture inputs at the worker yield, before the next native poll."""
    phases = []

    def sample(c):
        route.wait(c)
        if c.trace[-1] == 0xEF60:
            phases.append(c.byte(0x1E59))
            c.put(0xA8, confirm if phases.count(4) > 2 else first, 2)

    # Acknowledge presentation and sound queues. Brightness completes at the
    # wait boundary. This is an input sequence, not a video frame count.
    hooks = dict.fromkeys((0xAFB6, 0x8457, 0x84FB, 0x8507, 0x8465), lambda c: None)
    hooks.update({0x815F: sample, 0x85F7: lambda c: c.put(0xB4, 15), 0x8619: lambda c: c.put(0xB4, 0x80)})
    p.put(0xA8, 0, 2)
    p.run(0x9A67, hooks=hooks, limit=190000)
    return phases


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2RematchContinuation(unittest.TestCase):
    def test_last_pad_to_playable_stage_five(self):
        image = asm.load_game("X2")
        p = profile(image)
        # Clock phase zero on the first loader call agrees with the camera control.
        self.assertEqual(selector(p, 119), ([87], [88, 89], 136))
        self.assertEqual(campaign(p), (4, 0, 12, 3, 0, 1, 0))
        battle = camera.victory(image, prior_mask=0xBF, selected=p)
        self.assertEqual(campaign(battle), (4, 14, 12, 3, 1, 1, 255))
        # Drop the camera observer before the normal hub transfer.
        p = hub.copy_hub(battle)
        p.__class__ = Probe
        del p.research
        erased, _, world, tick, _, _ = route.transfer(p)
        self.assertEqual((erased, world, tick, p.word(0x09D6)),
                         ((2767, 0, 1, 255), (512, 768, 384, 768), 108, 0xFFA7))
        run = hub.run(p, "start", set())
        rows = run.rows
        self.assertEqual([t for t, r in rows.items() if t == 0 or r.phase != rows[t-1].phase], [0, 24, 333])
        self.assertEqual([t for t, r in rows.items() if r.slot], list(range(25, 399, 2)))
        self.assertEqual([t for t, r in rows.items() if r.shake], [83, 147, 211, 275, 339])
        # Shared with X2RematchHubTests. Unlimited mode omits the physical address.
        bursts = [(t, *r.point, r.slot) for t, r in rows.items() if r.slot]
        for fields, expected in ((4, "6fed538d9d9479bf94ad37605d2ec04ee7847efc4c23bee94a44f092ac7cc4b1"),
                                 (3, "461a3d6a2ee925069d24c274ebec49bc37e2e270b6f42551ea5584119b739c32")):
            sequence = "".join(",".join(map(str, b[:fields])) + "\n" for b in bursts)
            self.assertEqual(sha256(sequence.encode("ascii")).hexdigest(), expected)
        self.assertEqual(rows[333].exit, (8, 1, 4, 1))
        self.assertEqual(rows[398].exit, (8, 255, 4, 1))
        p = run.saves[398]
        hub.scene_pass(p, set())
        self.assertEqual((p.pc, p.word(0x09D6)), (hub.STATUS, 0xBE5D))
        p.put(0x213F, 0)
        route.run(p, hub.STATUS)
        self.assertEqual(campaign(p), (4, 10, 12, 4, 1, 1, 255))
        for delay in range(60, 0, -1):
            route.run(p)
            self.assertEqual((p.byte(0xD3), p.byte(0xD6)), (2, delay))
        # $A1CC tail-jumps to the task wait. Resume via its actual stacked JSR.
        for entry, resume in ((0x9785, 0x9A5C), (0x9A5C, 0x9A67)):
            route.run(p, entry, stop=(0x815F,), limit=90000)
            self.assertEqual((p.pc, p.trace[-1], p._pull(16)+1), (0x815F, 0xA1ED, resume))
        for first, confirm in ((0x0100, 0x0080), (0, 0x1000)):
            q = hub.copy_hub(p)
            self.assertEqual(intermission(q, first, confirm), [2, 4, 4, 4, 6])
            self.assertEqual((q.trace.count(0xEFE1), q.pc, campaign(q)),
                             (3, 0x9ABB, (0, 0, 12, 4, 1, 1, 255)))
        clock = q.byte(0x09CC)
        idle = hub.copy_hub(q)
        self.assertEqual(selector(idle, clock, confirm=False, count=240), ([], [89, 90, *range(94, 224)], 239))
        self.assertEqual((idle.byte(0x1E59), campaign(idle)), (10, (0, 0, 12, 4, 1, 1, 255)))
        # A fresh edge while the map is travelling stops the scroll.
        # On the first visit or after latching it selects immediately.
        for edges, last, delivered in (((207,), 270, False), ((207, 209), 258, True),
                                       ((217,), 270, False), ((218,), 267, True)):
            late = hub.copy_hub(q)
            presses, _, end = selector(late, clock, edges=edges, count=271)
            self.assertEqual((presses, end), (list(edges), last))
            if delivered:
                self.assertEqual(campaign(late), (4, 0, 5, 4, 0, 1, 255))
            else:
                self.assertEqual((late.byte(0x1E59), campaign(late)), (10, (0, 0, 12, 4, 1, 1, 255)))
        self.assertEqual(selector(q, clock), ([88], [89, 90], 137))
        self.assertEqual(campaign(q), (4, 0, 5, 4, 0, 1, 255))
        self.assertEqual(q.byte(0x1FB2), 0)
        self.assertTrue(all(q.word(a) & 0x7F00 for a in range(0x1FBA, 0x1FCA, 2)))
        load_maps(q, q.byte(0x1FAD))
        route.start(q)
        self.assertEqual((campaign(q), route.world(q)), ((4, 4, 5, 4, 0, 1, 255), (128, 272, 0, 272)))
        for t in range(72):
            route.play(q, 0x0100 if t >= 70 else 0)
            if t in (0, 1, 2, 69, 70, 71):
                expected = {0: (0x22, 128, 272), 1: (0x222, 128, 272), 2: (0x222, 128, 280),
                            69: (0x200, 128, 415), 70: (2, 128, 415), 71: (0x202, 129, 415)}
                self.assertEqual((q.word(0x09DA), *route.world(q)[:2]), expected[t])
        self.assertEqual(route.world(q)[2:], (1, 280))
        self.assertEqual(campaign(q), (4, 4, 5, 4, 0, 1, 255))


if __name__ == "__main__":
    unittest.main()
