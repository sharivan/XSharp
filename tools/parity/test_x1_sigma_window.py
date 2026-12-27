"""X1 final message approval, worker resumption and the actor's departure.

Count CPU visits from the falling state in test_x1_sigma_handoff. A worker
gets one chance after the actor loop, including the visit that creates it.
There is no text dump, rendering, full stage loop or interrupt clock.
"""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import M, X, Probe
from test_x1_bank81_successors import P, player_probe
from test_x1_bank82_successors import select
import test_x1_sigma_handoff as defeat
from test_x1_sigma_handoff import B, S
from test_x1_stage_admission import STOP

LIMITS = (*STOP, 0x81816B, 0x849D07, 0x809AF9)
NEXT = 0x8080B9


def _check(test, why):
    if not test:
        raise ValueError(why)


class Work(Probe):
    """One persistent call stack per CPU task. All use the same WRAM."""

    def __init__(self, image, slot, owner=None):
        super().__init__(image, db=0x86, m=16, ix=16)
        self.slot = slot
        self.frames = []
        if owner is None:
            _check(slot == 0, "The foreground owns the work area")
            self.run(0x808061, stop=(0x808077,))
            self.s = self.word(0x36)
            self.put(0x30, 3)
            self.put(0xA0, 0)
        else:
            self._ram = owner._ram
        self.p |= M | X

    def _call_stack(self):
        return self.frames

    def grant(self, *, start=None, stop=(), hooks=None):
        base = 0x30 + self.slot
        state = self.byte(base)
        _check(start is not None or state in (1, 2), f"Unposted task at {base:02X}")
        self.x = self.slot
        self.p |= M | X
        self.run(start or 0x8080AB, stop=(NEXT, *stop, *LIMITS), limit=25000, hooks=hooks)
        _check(self.pc in (NEXT, *stop), f"Task {base:02X} reached {self.pc:06X}")
        if self.pc == NEXT:
            state = self.byte(base)
            _check((self.m, self.ix, self.d, self.db) == (8, 8, 0, 0x86), "Nonstandard yield")
            top = self.word(base + 6)
            if state == 0:
                _check(not self.frames and self.s == top, "A task leaked a frame")
            else:
                _check(state == 2 and top - 64 < self.s == self.word(base + 4) < top, "Bad saved stack")
                width = 1 if self.byte(self.s + 1) & X else 2
                _check(self.frames[-1] == ("RTS", self.s + 1 + 2 * width), "Bad continuation")
        return frozenset(self.trace)


def _start(image):
    p = deepcopy(defeat._fall(image)[1])
    w = Work(image, 0x30, p)
    # Use the boot routine to set up both private stack tops in this resumed
    # actor fixture. The first 106 actor visits are unchanged.
    w.p &= ~(M | X)
    w.run(0x808061, stop=(0x808077,))
    p.s = p.word(0x36)
    _check((p.s, p.word(0x66)) == (0x13F, 0x1FF), "Unexpected stacks")
    p.put(0x30, 3)
    p.put(S, 0, 2)
    q = player_probe(image)
    for off in (1, 0x11, 0x1E, 0x20, 0x21, 0x31, 0x32, 0x50, 0x5C, 0x5D, 0x6F):
        p.put(P + off, q.byte(P + off))
    # State $1E, HP and position come from the existing fall setup. Supply
    # standing support and a lock. $1F19 keeps the late floor pass off.
    p.put(P, 1)
    p.put(P + 0x2B, 4)
    p.put(P + 0x30, 1)
    p.put(0xD3, 4)
    for i, mask in enumerate(asm.read(image, 0x86EE20, 6)):
        p.put(0x7EFFC0 + i, mask)
    return p, w


def _clear(p):
    for a in (0xA3, 0xA4, 0xA5, 0xA6, 0x1F25, *range(0xE8, 0xEE)):
        p.put(a, 0)


def _logic(p, t, raw):
    _clear(p)
    p.put(0xBD4, 0)
    p.put(0xB9C, t)
    p.put(0xA0, 0)
    p.put(0xA7, raw, 2)
    select(p, 0)
    p.run(0x80E559)
    select(p, P)
    p.run(0x818136, stop=(0x818167, *LIMITS), limit=3000)
    _check((p.pc, p.s) == (0x818167, 0x13F), f"Player at {p.pc:06X} on {t}")
    player = frozenset(p.trace)
    select(p, 0)
    p.run(0x80D267, stop=(0x80D2A0, *LIMITS), limit=20000, hooks={0x8087A2: lambda q: None})
    if p.pc == 0x84A46D:
        return player, None
    _check((p.pc, p.s) == (0x80D2A0, 0x13F), f"Enemy at {p.pc:06X} on {t}")
    actor = frozenset(p.trace)
    # A separate poll after the actor fragment. Presentation and camera
    # processing between these fragments are outside this experiment.
    select(p, 0)
    p.run(0x809AA6, stop=LIMITS)
    _check(p.pc in (0x809B04, 0x809AF9), f"Poll at {p.pc:06X}")
    return player, actor


def _visit(p, w, t, raw):
    player, actor = _logic(p, t, raw)
    _check(actor is not None, f"Unexpected effect slot at {t}")
    worker = w.grant() if p.byte(0x60) else ()
    return dict(t=t, window=p.byte(0x1F2C), slot=p.byte(S), state=p.byte(S + 2),
                phase=p.byte(B + 2), progress=p.byte(0x1F7B), color=p.byte(0xCB),
                action=p.byte(P + 2), step=p.byte(P + 3), marker=p.byte(P + 15),
                y=((p.word(P + 8) ^ 0x8000) - 0x8000) * 256 + p.byte(P + 7),
                start=0x83F5E5 in actor, grant=bool(worker), task=p.byte(0x60),
                question=0x80E814 in worker, accepted=0x80E833 in worker,
                prompt=0x80E82E in worker, held=p.word(P + 0x36), rise=p.word(P + 0x3A),
                event=0x84A014 in actor, playerStep=0x8191DD in player,
                latch=p.byte(0x1F23), scene=p.byte(0xD3), poll=p.pc)


def _effect_request(free):
    # The header declares zero SRAM. Observe the store at the stopped site
    # without retaining it or reading anything back from $70:1000.
    _check(asm.read(free.image, 0x00FFD8, 1) == bytes(1), "Unexpected SRAM code")
    requests = []

    def store(address, value, bits):
        requests.append((free.trace[-1], address, value, bits))

    free._write = store
    free.run(free.pc, stop=(0x84A471,), limit=1)
    _check(len(requests) == 1 and free.trace == [0x84A46D], "Missing effect write")
    return free.pc, requests[0]


def last_message(image):
    """Held Start control with a separate pool-occupancy branch after release."""
    p, w = _start(image)
    rows = {}
    boundary = None
    for t in range(106, 510):
        row = rows[t] = _visit(p, w, t, 0x1000)
        if row["start"]:
            _check((p.byte(0x1F32), p.byte(0x1F34), p.word(0x62)) == (30, 2, 0xE6C7),
                   "Wrong final task")
        if row["progress"] == 4 and boundary is None:
            _check(not p.word(S), "Expected the released window")
            # The next admitted effect reaches a device boundary. End that
            # run there. Use a separate, explicitly saturated pool for the
            # countdown comparison. No access to the device is simulated.
            free = deepcopy(p)
            for when in range(t + 1, t + 20):
                _, actor = _logic(free, when, 0x1000)
                if actor is None:
                    _check(free.pc == 0x84A46D and 0x84A467 in free.trace, "Unexpected effect")
                    boundary = (when, *_effect_request(free))
                    break
            _check(boundary is not None, "Missing free-slot continuation")
            defeat._reserve(p, [S])
        if row["poll"] == 0x809AF9:
            return rows, boundary
    raise ValueError("No exit")


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the approved X1 USA image")
class SigmaWindow(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X1")

    def test_held_start_connects_the_last_prompt_to_the_first_exit_request(self):
        rows, boundary = last_message(self.image)

        def visits(key):
            return [t for t, row in rows.items() if row[key]]

        self.assertEqual(visits("start"), [196])
        self.assertEqual(visits("grant"), list(range(196, 332)))
        self.assertEqual(visits("question"), [207, 251, 292])
        self.assertEqual(visits("accepted"), [208, 252, 293])
        self.assertFalse(visits("prompt"))
        self.assertEqual([(rows[t]["held"], rows[t]["rise"]) for t in visits("accepted")],
                         [(0x1000, 0)] * 3)
        self.assertEqual([(rows[t]["state"], rows[t]["task"], rows[t]["window"], rows[t]["progress"])
                          for t in (330, 331, 332, 420, 421, 422)],
                         [(2, 2, 128, 0), (2, 0, 128, 0), (4, 0, 128, 0),
                          (4, 0, 128, 0), (6, 0, 0, 0), (0, 0, 0, 4)])
        self.assertEqual(boundary, (424, 0x84A471, (0x84A46D, 0x701000, 0, 8)))
        self.assertEqual(visits("event"), [469])
        self.assertEqual(visits("playerStep"), list(range(470, 502)))
        self.assertEqual([(rows[t]["action"], rows[t]["step"], rows[t]["color"])
                          for t in (469, 470, 477, 478, 500, 501)],
                         [(52, 0, 24), (52, 2, 24), (52, 2, 28), (52, 4, 28), (52, 4, 31), (24, 0, 31)])
        self.assertEqual(rows[477]["marker"], 128)
        self.assertEqual([rows[t]["y"] for t in range(478, 502)], [176 * 256 - i * 2726 for i in range(24)])
        self.assertEqual(visits("latch"), [501])
        self.assertEqual((rows[501]["latch"], rows[501]["scene"], rows[501]["poll"]), (255, 8, 0x809AF9))

    def test_first_idle_prompt_requires_a_qualifying_mapped_button(self):
        p, w = _start(self.image)
        for t in range(106, 459):
            row = _visit(p, w, t, 0)
            self.assertEqual(row["question"], t == 458)
            self.assertFalse(row["accepted"])
        for t, raw, held in ((459, 0x100, 0x100), (460, 0x2000, 0), (461, 0x10, 0x10)):
            row = _visit(p, w, t, raw)
            self.assertEqual(row["held"], held)
            self.assertEqual((row["prompt"], row["accepted"]), (t != 461, t == 461))
            self.assertEqual((row["task"], row["window"], row["progress"]), (2, 128, 0))


if __name__ == "__main__":
    unittest.main()
