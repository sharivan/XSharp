"""X2 USA Crystal Snail entry, rotation, terrain and HP probes."""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_probe import M, X, Probe
from test_x2_bank02_actors import foreground, place, placements
from test_x2_crab_rematch import buttons, drain, play, select, start, transfer, world


BODY = 0x0D18
DROP, EMERGE, ROAR, FILL, PAUSE, SLOW, ALIGN, BRAKE, BOUNCE = range(2, 20, 2)


def room(image, stage, cleared=False):
    """The two recorded placements, without running either door or pad."""
    p = foreground(image, stage)
    index, left, top = (125, 5376, 512) if stage == 6 else (2, 0, 1024)
    e = placements.decode_directory(image, placements.DIRECTORIES["X2"])[stage][2][index]
    if (e.kind, e.selector, e.parameter) != (3, 0x1D, 0):
        raise ValueError("Unexpected placement")
    place(p, BODY, e)
    for a, v in ((0x1E5D, left), (0x1E60, top), (0x1E78, top), (0x09DD, left + 48), (0x09E0, top + 175)):
        p.put(a, v, 2)
    p.put(0x1E59, 4)
    p.put(0x09FF, 16)
    p.put(0x1F39, 1)
    p.put(0x1FBB, 0xDC if cleared else 0)
    if stage == 12:
        p.put(0x1F18, 7)
    p.run(0xCE41, limit=1400)
    p.put(0x7F5E, 0)
    return p


def body_turn(p, clock):
    """Run from the slot wrapper to keep the previous-position words current."""
    p.p |= M | X
    p.d = BODY
    drain(p)
    p.put(0x09CC, clock & 255)
    p.commands, p.copies = [], []
    p.run(0xD211, hooks={0x849D: lambda c: c.commands.append(c.a & 255),
                         0x8457: lambda c: c.commands.append(c.a & 255),
                         0x08E39B: lambda c: c.copies.append(c.a & 255)}, limit=10000)


def sample(p):
    return dict(clock=p.byte(0x09CC), main=p.byte(BODY + 1), action=p.byte(BODY + 2),
                step=p.byte(BODY + 3), x=p.word(BODY + 5), y=p.word(BODY + 8),
                fraction=p.byte(BODY + 7), up=p.word(BODY + 28), timer=p.byte(BODY + 51),
                flags=p.byte(BODY + 15), descriptor=p.word(BODY + 32), gate=p.byte(BODY + 53),
                hp=p.byte(BODY + 39), floor=p.byte(BODY + 43), remaining=p.byte(BODY + 52),
                angle=p.word(BODY + 59), rate=p.word(BODY + 62), part=p.byte(BODY + 61),
                commands=p.commands, copies=p.copies, cues=[p.byte(0x09A2 + i) for i in range(0, p.byte(0x09D3), 2)],
                sweep=0x07B46D in p.trace, request=p.byte(0x0A7B), source=p.word(BODY + 49))


def entrance_samples(image, stage=6, clock=0):
    """No extra busy turn. HP bit 7 is sampled before any HUD work."""
    p = room(image, stage, stage == 12)
    rows = {}
    for t in range(850):
        if t == 1:
            p.put(0x40, 0)
        body_turn(p, clock + t)
        rows[t] = sample(p)
        if p.byte(BODY + 1) == 2:
            return rows
    raise AssertionError("Entrance never released control")


class _RoomLoader(Probe):
    def __init__(self, owner, next_turn):
        super().__init__(owner.image, db=6, m=16, ix=16)
        # The actor task runs before the loader. Give each a separate stack and
        # CPU trace. Share the task statuses and actor slots through low WRAM.
        self._ram = owner._ram
        self.run(0x8085, stop={0x809F})
        self.p |= M | X
        owner.s = self.word(0x36)
        self.next_turn = next_turn
        self.polls = []
        self.run(0x80F8, stop={0xADC6}, limit=280000)

    def byte(self, addr):
        if addr == 0x0609CE and self.trace[-1] == 0x8100:
            self.polls.append((self.byte(0x40), self.byte(0x98), self.byte(0xA4), self.byte(0x1F38)))
            self.put(0x09CE, 1)
            self.put(0xA4, 0)
            self.put(0x1F38, 0)
            if len(self.polls) > 1:
                self.next_turn(len(self.polls) - 1)
        return super().byte(addr)


def pad_seven(image):
    """Enter from hub checkpoint 1. The route mirrors the Crab pad jump intervals."""
    p = select(image)
    p.put(0x1FB4, 1)
    p.put(0x09FF, 16)
    start(p)
    route = dict(hub=world(p), pad=[], wait=[])
    for t in range(280):
        play(p, (buttons(1, t) & 0x8000) | (0x0100 if t >= 40 else 0))
        if 0x2AF06E in p.trace or 0x2AF0DB in p.trace:
            route["pad"].append((t, world(p), p.byte(0x1FB4)))
        if p.byte(0xD2) != 4:
            break
    if (p.byte(0x1FB4), p.byte(0xD2)) != (7, 14):
        raise AssertionError("Missed pad seven")
    route["transfer"] = transfer(p)

    def turn(t):
        play(p)
        route["wait"].append((t, p.byte(0x09CC), p.byte(BODY + 2), p.byte(0x40),
                              0x07B3EF in p.trace, 0x07B3FD in p.trace, 0x07B455 in p.trace))

    turn(0)
    route["initial"] = (p.byte(0x1FBB), p.byte(0x1F18), p.word(0x40), p.word(0x42), p.word(BODY + 8))
    loader = _RoomLoader(p, turn)
    route["polls"] = loader.polls
    route["keys"] = [p.byte(0x7F8300 + i) for i in (46, 135, 48)]
    turn(len(loader.polls))
    turn(len(loader.polls) + 1)
    route["start"] = (world(p), p.word(BODY + 5), p.word(BODY + 8), p.word(BODY + 28),
                      p.word(BODY + 54), p.word(0x1F1F), p.word(BODY + 49))
    route["rows"] = _continue(p, len(loader.polls) + 2)
    return route


def _continue(p, first):
    # Keep the CPU rotation path up through the relocated command. The
    # device result at $6000 would only be copied for presentation.
    native_run = p.run

    def skip_copy(at, **kwargs):
        kwargs["hooks"][0x08E39B] = lambda c: c.copies.append(c.a & 255)
        return native_run(at, **kwargs)

    p.run = skip_copy
    p.commands, rows = [], {}
    try:
        for t in range(first, 850):
            p.copies = []
            play(p)
            rows[t] = sample(p)
            rows[t].update(player=p.word(0x09DA), hp_writes=[v for addr, v in p.writes
                                                            if addr & 65535 == BODY + 39],
                           hp_sites=[pc for pc in p.trace if pc in (0x07B527, 0xD745, 0xD79B)])
            if p.byte(BODY + 1) == 2 and 0x07B5DF in p.trace:
                return rows
        raise AssertionError("No combat turn")
    finally:
        del p.run


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2Bank07SnailEntry(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def test_six_checks_completion_twelve_inherits_the_selector_and_both_wait(self):
        for stage in (6, 12):
            for cleared in (False, True):
                p = room(self.image, stage, cleared)
                p.put(0x1F39, 0)
                body_turn(p, 0)
                self.assertEqual(0x07B3EF in p.trace, stage == 6)
                if stage == 6 and cleared:
                    self.assertEqual((0, 1, 0), (p.byte(BODY), p.byte(0x1F36), p.word(0x40)))
                    self.assertFalse(p.commands)
                    continue
                self.assertEqual((2, 8 if stage == 6 else 7, 0x101, 0xAD38, 0x9E, [0x5F]),
                                 (p.byte(BODY + 2), p.byte(0x1F18), p.word(0x40),
                                  p.word(0x42), p.byte(0x0A7B), p.commands))
                body_turn(p, 1)
                self.assertNotIn(0x00DA22, p.trace)
                self.assertEqual(2, p.byte(BODY + 2))

    def test_loader_polls_with_only_the_regular_actor(self):
        p = room(self.image, 6)
        body_turn(p, 0)
        self.assertEqual(p.commands, [0x5F, 0x27])
        waits = []

        def wait(t):
            body_turn(p, t)
            waits.append((p.byte(BODY + 2), p.byte(0x40)))

        loader = _RoomLoader(p, wait)
        self.assertEqual([(2, 2)] * 14, waits)
        self.assertEqual([(1, 0, 0, 0), (2, 46, 0, 0)] + [(2, 46, 8, 32)] * 7 +
                         [(2, 46, 16, 16)] + [(2, 135, 0, 0)] * 2 +
                         [(2, 48, 0, 0), (2, 48, 8, 32), (2, 48, 8, 24)], loader.polls)
        self.assertEqual((3, 3, 0), (loader.trace.count(0xB25E), loader.trace.count(0xAE17), p.byte(0x40)))
        self.assertEqual([41, 40, 42], [p.byte(0x7F8300 + i) for i in (46, 135, 48)])
        body_turn(p, 15)
        self.assertIn(0x07B455, p.trace)
        self.assertEqual((BODY, 4, 0x2900, 0xC60A, 0xA44B),
                         (p.word(0x1F1F), p.word(BODY + 2), p.word(BODY + 54),
                          p.word(BODY + 32), p.word(BODY + 49)))

    def test_mirrored_hub_route_waits_for_the_real_room_task(self):
        r = pad_seven(self.image)
        self.assertEqual((512, 768, 384, 768), r["hub"])
        self.assertEqual([(183, (680, 890, 512, 783), 1), (240, (697, 895, 512, 783), 7)], r["pad"])
        erased, scans, origin, clock, _, _ = r["transfer"]
        self.assertEqual(((2767, 0, 7, 0), (48, 1056, 0, 1024), 241), (erased, origin, clock))
        self.assertEqual([29] * 9, [entry[2] for entry in scans])
        self.assertEqual((0xDC, 7, 0x101, 0xAD38, 1056), r["initial"])
        self.assertEqual([41, 40, 42], r["keys"])
        self.assertEqual([0] + [46] * 10 + [135] * 2 + [48] * 3, [x[1] for x in r["polls"]])
        self.assertEqual((2, 46, 32, 72), r["polls"][2])
        self.assertEqual([(t, (242 + t) & 255, 2 if t < 16 else 4, 1 if t == 0 else 2 if t < 16 else 0,
                           False, False, t == 16) for t in range(18)], r["wait"])
        self.assertEqual(((48, 1090, 0, 1024), 208, 1024, 0xF800, 0x2900, BODY, 0xA49C), r["start"])

        rows = r["rows"]
        self.assertEqual([47, 77, 78, 294, 355, 459, 489, 517, 610],
                         [min(t for t, row in rows.items() if row["sweep"])] +
                         [min(t for t, row in rows.items() if row["step"] == phase)
                          for phase in (BRAKE, SLOW, ALIGN, BOUNCE, PAUSE, EMERGE, ROAR, FILL)])
        self.assertEqual([371, 399, 423, 443, 459], [t for t, row in rows.items() if 115 in row["cues"]])
        self.assertEqual([575], [t for t, row in rows.items() if 112 in row["cues"]])
        self.assertEqual([(610 + 2 * n, n, [128 + n, 128 + n, n], [0x07B527, 0xD745, 0xD79B]) for n in range(1, 33)],
                         [(t, row["hp"], row["hp_writes"], row["hp_sites"]) for t, row in rows.items() if 21 in row["cues"]])
        self.assertEqual((676, 150, 128, 0x041E, 32),
                         (max(rows) - 1, rows[676]["clock"], rows[676]["request"],
                          rows[676]["player"], rows[676]["hp"]))
        self.assertEqual((0, 0), (rows[677]["request"], rows[677]["player"] & 255))

    def test_five_contacts_depend_on_the_frame_at_admission(self):
        for stage, clock, top, left, align, bounce in ((6, 0, 512, 5376, 272, 370), (12, 1, 1024, 0, 279, 340)):
            with self.subTest(stage=stage, clock=clock):
                r = entrance_samples(self.image, stage, clock)
                self.assertEqual((0xA44B, 0xA49C, left + 208, top, 0xF800),
                                 (r[1]["source"], r[2]["source"], r[2]["x"], r[2]["y"], r[2]["up"]))
                self.assertEqual((top + 7, 234, 0xFB16), (r[3]["y"], r[3]["fraction"], r[3]["up"]))
                self.assertEqual(list(range(30, -1, -1)), [r[t]["gate"] for t in range(2, 33)])
                self.assertEqual(32, min(t for t, row in r.items() if row["sweep"]))
                self.assertEqual((top + 113, 10), (r[32]["y"], r[32]["fraction"]))
                self.assertEqual((BRAKE, 40, SLOW, 30), (r[62]["step"], r[62]["up"], r[63]["step"], r[63]["timer"]))
                self.assertEqual((SLOW, ALIGN, 8), (r[align - 1]["step"], r[align]["step"], r[align]["rate"]))
                self.assertEqual((BOUNCE, 504, 5, [3, 4, 5], [113]),
                                 tuple(r[bounce][k] for k in ("step", "angle", "remaining", "copies", "cues")))
                hits = [t for t, row in r.items() if 115 in row["cues"]]
                self.assertEqual([bounce + dt for dt in (16, 44, 68, 88, 104)], hits)
                self.assertEqual([(-960, 188), (-835, 144), (-704, 144), (-579, 76), (-448, 76)],
                                 [(r[t - 1]["up"] - 65536, r[t - 1]["fraction"]) for t in hits])
                self.assertTrue(all((r[t - 1]["floor"] & 4) and r[t - 1]["y"] == top + 174 for t in hits))
                self.assertEqual([4, 3, 2, 1, 0], [r[t]["remaining"] for t in hits])
                self.assertEqual((PAUSE, 30), (r[hits[-1]]["step"], r[hits[-1]]["timer"]))
                emerge, roar, fill = (bounce + dt for dt in (134, 162, 255))
                self.assertEqual((EMERGE, 0xC61E, top + 169, 76),
                                 tuple(r[emerge][k] for k in ("step", "descriptor", "y", "fraction")))
                self.assertEqual((ROAR, [roar + 58], FILL),
                                 (r[roar]["step"], [t for t, row in r.items() if 112 in row["cues"]], r[fill]["step"]))
                self.assertEqual([(fill + 2 * n, 128 + n) for n in range(1, 33)],
                                 [(t, row["hp"]) for t, row in r.items() if 21 in row["cues"]])
                self.assertEqual(fill + 66, max(r))
                self.assertEqual((2, 0, 0, 128, [26]),
                                 tuple(r[fill + 66][k] for k in ("main", "action", "step", "request", "commands")))

    def test_first_rebound_needs_the_previous_integer_y_and_release_can_omit_the_request(self):
        for wrapper in (True, False):
            p = room(self.image, 6)
            body_turn(p, 0)
            p.put(0x40, 0)
            body_turn(p, 1)
            body_turn(p, 2)
            for off, value in ((3, BOUNCE), (7, 188), (30, 64), (43, 4), (47, 0), (52, 5), (53, 0)):
                p.put(BODY + off, value)
            for off, value in ((8, 686), (28, 0xFC40), (36, 0)):
                p.put(BODY + off, value, 2)
            if wrapper:
                body_turn(p, 386)
            else:
                # Deliberately omit $00:D211. A stale old Y makes an upward
                # displacement look downward and the floor is selected again.
                p.d = BODY
                drain(p)
                p.run(0x07B3D3, limit=5000)
            self.assertEqual((683 if wrapper else 686, 63, 893, 0 if wrapper else 4),
                             (p.word(BODY + 8), p.byte(BODY + 7), p.word(BODY + 28), p.byte(BODY + 43)))
            p.put(0x1F39, 0)
            p.put(BODY + 3, FILL)
            p.put(BODY + 51, 1)
            p.put(BODY + 39, 0xA0)
            body_turn(p, 691)
            self.assertEqual((2, 0x80, []), (p.byte(BODY + 1), p.byte(0x0A7B), p.commands))


if __name__ == "__main__":
    unittest.main()
