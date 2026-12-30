"""X2 USA CF-0, Agile Flyer and Serges Tank defeat probes."""

from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game, read
import native_layouts as layouts
from native_probe import M, X
from test_x2_bank01_buster import SHOT, buster, visit
from test_x2_boss_victory import BODY, STATUS, clear_queues


TARGET = BODY + 0x80
SMALL = 0x1818


def launch(image, x, y, *, camera_x, camera_y):
    p = buster(image, 0)
    p.put(0x09FF, 16)
    p.put(0x1FD1, 16)
    p.put(0x1F22, 2)
    p.put(0x1F44, 2)
    p.put(0x09DD, x - 25, 2)
    p.put(0x09E0, y + 6, 2)
    p.put(0x0A0F, 64)
    p.put(0x0A03, 4)
    p.put(0x09D9, 2)
    p.put(0x1E5D, camera_x, 2)
    p.put(0x1E60, camera_y, 2)
    visit(p)
    if (p.word(SHOT + 5), p.word(SHOT + 8), p.byte(SHOT + 0x30)) != (x, y, 0):
        raise ValueError("Unexpected launch or contact gate")
    clear_queues(p)
    return p


def cf0_setup(image, *, y=1200, center=128, hp=1, dx=0):
    """Assemble the six roles and their actual child records. Skip the appearance delay."""
    p = launch(image, 7296 + dx, y - 93, camera_x=7296 - center, camera_y=y - 180)
    p.d = BODY
    p.put(BODY, 1)
    p.put(BODY + 10, 14)
    p.put(0x09DD, 7176, 2)
    p.put(0x1F18, 10)
    p.put(0x1F1A, 5)
    p.run(0x07937B)
    p.put(BODY + 8, y, 2)
    p.put(BODY + 34, 7296, 2)
    p.put(BODY + 36, y, 2)
    p.run(0x0793EA)
    for d in range(BODY + 64, 0x10D8, 64):
        if p.byte(d):
            p.d = d
            p.run(0xD211, limit=5000)
    p.d = 0
    p.run(0xD008, limit=7000)
    if (p.word(TARGET + 10), p.byte(SMALL + 74)) != (0x0A0E, 0x1D):
        raise ValueError("Unexpected CF-0 assembly order")
    # Supply the completed intro handshake and a waiting owner action. The
    # small intro companion is retired using its own terminal callback.
    p.d = SMALL + 64
    p.run(0x02E385)
    p.put(BODY + 2, 20)
    p.put(BODY + 3, 1)
    p.put(BODY + 39, 32)
    p.put(0x1F5C, 2)
    p.put(0x1F1F, TARGET, 2)
    p.put(TARGET + 18, 4)
    p.put(TARGET + 39, hp)
    p.put(TARGET + 14, 1)
    return p


def prepare(p, tick):
    p.d = 0
    p.p |= M | X
    if p.byte(0x0A7B) & 128:
        p.run(0x089428, limit=8000)
    p.put(0x09CC, tick)
    p.put(0x09CB, tick)
    clear_queues(p)
    p.d = 0


def cf0_visit(p, tick, *, group=True):
    """Visit the owner every tick. Group includes the regular actor and small-effect scans."""
    prepare(p, tick)
    if not group:
        p.d = BODY
        p.run(0xD211, limit=5000)
        return p.trace
    p.run(0xCEE4, stop={0xCEF1}, limit=35000)
    trace = p.trace.copy()
    p.d = 0
    p.run(0xD008, limit=35000)
    return trace + p.trace


def submitted_sources(cpu):
    """Capture all attempted writes to the same Cx4 record with a zero device count."""
    q = deepcopy(cpu)
    q.d = 0
    q.p |= M | X
    q.run(0xCE41, limit=1400)
    q.put(0x6620, 0)
    q.put(0x7F5E, 0)
    q.run(0xD25A, stop={0xD2AA}, limit=50000)
    # $00:D491 writes the low word, then $00:D496 writes the high word over byte one.
    fields = [value for a, value in q.writes if 0x6227 <= (a & 65535) <= 0x6229]
    if len(fields) != q.trace.count(0xD42A) * 4 or fields[1::4] != fields[2::4]:
        raise ValueError("Incomplete or unexpected packet")
    return [fields[k] | fields[k + 1] << 8 | fields[k + 3] << 16 for k in range(0, len(fields), 4)]


def cf0_samples(image, *, full=False):
    """Time from the hit. Full mode advances every linked actor and type-one slot."""
    p = cf0_setup(image)
    moments = {}
    displays = {}
    pulses = []
    for t in range(769):
        group = full or t in (0, 1, 2, 82, 364, 365, 366, 367)
        tr = cf0_visit(p, t, group=group)
        # $07:98B8 locks actor motion. Unlike $2A:BFE7 this path never
        # posts a music change or a fade, even on the clear visit.
        if 0x0084FB in tr or 0x008457 in tr:
            raise ValueError(f"Unexpected CF-0 music command on visit {t}")
        if any(pc in tr for pc in (0x00DA97, 0x15F9E3, 0x2AC0E3, 0x2AC016)):
            raise ValueError("Unexpected common effect request")
        for pc, label in ((0x079FC1, "hit"), (0x07944D, "mode"), (0x0798B8, "hold"),
                          (0x0798D1, "release"), (0x079953, "parity"), (0x079974, "window"),
                          (0x0799FA, "detach"), (0x079A44, "reduce"), (0x079A58, "delay"),
                          (0x079A61, "victory")):
            if pc in tr:
                moments.setdefault(label, t)
        if 0x07A3C4 in tr:
            pulses.append(t)
        if 0x00B1A8 in tr:
            moments["lastRow"] = t
        if t in (0, 1, 82, 365, 366, 367):
            displays[t] = submitted_sources(p)
        if t == 365:
            parts = (tr.count(0x07A160), tr.count(0x01B9DC), tr.count(0x01E605),
                     tr.count(0x08CB42), p.byte(0x1F53))
            color = (p.byte(0x1F5A), p.byte(0xCB), p.byte(0xCC), p.byte(0xCD))
    return p, moments, displays, pulses, parts, color


LEFT = BODY + 64
RIGHT = BODY + 128
SERGES = BODY + 7 * 64
FOLLOWER = SERGES + 64


def agile_setup(image, commands=(0, 0), *, hp=1, dx=0):
    """Use the two actual side allocations and a chosen pair of side commands."""
    p = launch(image, 3192 + dx, 3112, camera_x=3072, camera_y=3032)
    p.put(0x1FAD, 11)
    p.d = BODY
    p.put(BODY, 1)
    p.put(BODY + 10, 0x59)
    p.run(0x15F064)
    p.run(0x15F0C4)
    p.put(BODY + 8, 3112, 2)
    p.put(BODY + 39, hp)
    p.put(BODY + 1, 2)
    p.put(BODY + 2, 0)
    p.run(0x15F567)
    if (p.word(BODY + 57), p.word(BODY + 59)) != (LEFT, RIGHT):
        raise ValueError("Unexpected side allocations")
    for i, d in enumerate((LEFT, RIGHT)):
        p.d = d
        p.run(0xD211)
        p.put(0x1F53 + i, commands[i])
        p.run(0xD211)
    clear_queues(p)
    p.put(0x1F42, 0, 2)
    p.d = BODY
    p.run(0x15F58C, limit=4000)
    return p


def tank_setup(image, *, x=2824, y=343, hp=1, dx=0):
    """Bring the mapped room from a supplied last-gun loss to the vulnerable receiver."""
    p = launch(image, x - 8 + 3 + dx, y - 21, camera_x=2688, camera_y=256)
    spec = layouts.GAMES["X2"]
    row = layouts.pointer_rows(image, spec)[10]
    p.put(0x1FAD, 10)
    p.put(0x09C2, row[4], 3)
    for back in (False, True):
        layer = layouts.read_layer(layouts.Footprint(image), spec, row, back, descriptors=False)
        p.put(0x09C8 if back else 0x09C5, row[8 if back else 3], 3)
        for i, value in enumerate(layer.layout.grid):
            r, c = divmod(i, layer.layout.width)
            p.put((0x7EEC00 if back else 0x7EE800) + 32 * r + c, value)
        for i, value in enumerate(layer.expanded()):
            p.put((0x7EA600 if back else spec.map_base) + i, value)
    p.put(BODY, 1)
    p.put(BODY + 10, 0x61)
    actor_call(p, BODY, 0x03D114)
    actor_call(p, SERGES)
    if (p.word(SERGES + 10), p.word(FOLLOWER + 10), p.word(FOLLOWER + 52)) != (0x63, 0x263, SERGES):
        raise ValueError("Unexpected tank allocations")
    p.put(BODY + 5, x, 2)
    p.put(BODY + 1, 2)
    p.put(BODY + 2, 0)
    p.put(BODY + 52, 1)
    p.put(0x1F53, 0)
    p.put(0x7FCD90, x, 2)
    p.put(0x7FCD94, 1)
    actor_call(p, SERGES)
    actor_call(p, BODY, 0x03D2FC)
    if (p.trace.count(0x2AA800), p.word(BODY + 32), p.byte(0x7FCD94)) != (3, 0xDB5F, 3):
        raise ValueError("Missing stage edits or contact handoff")
    p.put(SERGES + 1, 2)
    p.put(SERGES + 2, 0)
    p.put(SERGES + 39, hp)
    p.put(SERGES + 8, y, 2)
    actor_call(p, SERGES)
    actor_call(p, FOLLOWER)
    clear_queues(p)
    actor_call(p, SERGES, 0x02CF23)
    return p


def actor_call(p, address, start=0xD211):
    p.d = address
    p.p |= M | X
    p.run(start, limit=12000)


def fortress_visit(p, t, registered=None):
    prepare(p, t)
    if registered is not None:
        age = t - registered - 1
        p.put(0x58, next(s for k, s in reversed(STATUS) if age >= k))
    if p.byte(0x1FAD) == 10:
        # Controller only. A separate test checks producer-consumer order with both peers.
        actor_call(p, SERGES)
    else:
        p.run(0xCEE4, stop={0xCEF1}, limit=8000)
    return p.trace.copy()


def dialogue_close(p):
    """Model the final close visit only, excluding reader and resource delays."""
    if (p.byte(SMALL + 10), p.byte(0x1F3F)) != (0x2A, 128):
        raise ValueError("No active dialogue")
    p.put(SMALL + 26, 40, 2)
    actor_call(p, SMALL, 0x02E642)
    if p.byte(0x1F3F):
        raise ValueError("Dialogue not closed")


def fortress_samples(p, close):
    """Return event times with the dialogue closing *after* the indicated controller turn."""
    moments = {}
    labels = {
        0x2AC082: "freeze", 0x2AC0AE: "release", 0x02E7B4: "dialogue",
        0x15F4E7: "side", 0x15F7D2: "ack", 0x15F4F8: "enter",
        0x02D08D: "closed", 0x02D090: "debris", 0x02D0E3: "floor", 0x02D105: "enter",
        0x2ABFCB: "common", 0x2AC016: "register", 0x2AC0E3: "smoke", 0x15F9E3: "burst",
        0x2AC03F: "status5", 0x2AC05C: "statusFF", 0x2AC07F: "complete",
        0x02D12B: "victory", 0x15F507: "victory", 0x15F920: "sideEffect",
    }
    for t in range(1, close + 900):
        tr = fortress_visit(p, t, moments.get("register"))
        # $2A:C082 alone only suspends motion. Drain the sound queue
        # between visits and require the first real fade on $2A:BFEF.
        for i in range(0, p.byte(0x09D3), 2):
            if p.word(0x09A2 + i) == 0x03F6:
                if 0x2ABFEF not in tr or "fade" in moments:
                    raise ValueError("Unexpected fortress music fade")
                moments["fade"] = t
        for pc, label in labels.items():
            if pc in tr:
                moments.setdefault(label, t)
        if t == close:
            dialogue_close(p)
        if p.byte(0x1F36):
            return moments
    raise ValueError("No completion in the controlled interval")


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2BossExceptions(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def assert_player(self, p, stage):
        self.assertEqual((p.byte(0x09FF), p.byte(0x1F36), p.byte(0x1FAD)), (16, 1, stage))
        p.d = 0
        p.p |= M | X
        p.put(0xD1, 6)
        p.put(0xD2, 4)
        p.run(0x990B)
        self.assertEqual((p.byte(0xD2), p.word(0xD6)), (8, 480))
        for tick in (1, 2):
            p.d = 0
            p.put(0x0A03, 4)
            p.run(0x99E8, stop={0xCEA8}, limit=12000)
            self.assertEqual((p.byte(0x9DA), p.byte(0x9DB), p.word(0xD6)),
                             (26, 0 if tick == 1 else 4, 480 - tick))
            self.assertEqual((0x0895DC in p.trace, 0x08B0C2 in p.trace), (tick == 1, tick == 2))

    def test_cf0_lethal_visit_splits_role_admission_at_the_target_slot(self):
        for hp, dx, after in ((1, 78, 1), (24, 0, 0x95), (1, 0, 0x80)):
            p = cf0_setup(self.image, hp=hp, dx=dx)
            tr = cf0_visit(p, 0)
            lethal = after == 0x80
            self.assertEqual((p.byte(TARGET + 39), p.byte(0x1F5A)), (after, 2 if lethal else 0))
            self.assertEqual((p.byte(TARGET + 40), p.byte(TARGET + 51)),
                             (5, 59) if hp == 24 else (3, 0))
            self.assertEqual(0x08DB28 in tr, lethal)
            if lethal:
                self.assertLess(tr.index(0x079446), tr.index(0x079FC1))
                self.assertEqual([p.byte(d + 1) for d in range(BODY, BODY + 7 * 64, 64)],
                                 [10, 2, 4, 4, 4, 4, 4])
                self.assertEqual(tr.count(0x01E584), 16)
                cf0_visit(p, 1)
                self.assertEqual((p.byte(BODY + 1), p.byte(BODY + 65)), (12, 4))

    def test_cf0_owner_clock_and_detached_actor_submissions(self):
        p, moments, displays, pulses, parts, color = cf0_samples(self.image)
        self.assertEqual(moments, dict(hit=0, mode=1, hold=2, release=62, parity=292, window=351,
                                      lastRow=351, detach=365, reduce=485, delay=513, victory=768))
        self.assertEqual((len(pulses), pulses[0], pulses[19], pulses[-1]), (50, 82, 291, 351))
        self.assertEqual(parts, (1, 2, 16, 58, 16))
        self.assertEqual(color, (0xC2, 28, 28, 28))
        self.assertEqual([displays[t].count(0x0DCD78) for t in (0, 1, 82)], [1, 1, 1])
        self.assertEqual((displays[365], displays[366]), ([], []))
        self.assertEqual(displays[367], [0x0EB2BC, 0x0DD08E, 0x0EB2BC])
        self.assertEqual((p.byte(0xCB), p.byte(0xCC), p.byte(0xCD), p.byte(0x1FD2)), (0, 0, 0, 1))
        self.assert_player(p, 0)

    def test_cf0_drop_boundary_and_transition_busy_do_not_block_the_owner(self):
        for y, extra in ((1200, 0), (1199, 3), (688, 115)):
            p = cf0_setup(self.image, y=y)
            cf0_visit(p, 0)
            for t in range(1, 63 + extra):
                tr = cf0_visit(p, t, group=False)
                self.assertEqual(0x079903 in tr, t > 62)
            self.assertEqual((p.byte(BODY + 2), p.word(BODY + 8)), (6, 1200))
        p = cf0_setup(self.image)
        cf0_visit(p, 0)
        cf0_visit(p, 1)
        for t in range(2, 365):
            cf0_visit(p, t, group=False)
        p.put(0x40, 1)
        tr = cf0_visit(p, 365)
        self.assertEqual((p.byte(BODY + 2), p.byte(0x1F53), p.byte(TARGET + 2)), (10, 0, 0))
        self.assertEqual((tr.count(0x08CB42), tr.count(0x01E605)), (21, 0))
        p.put(0x40, 0)
        tr = cf0_visit(p, 366)
        self.assertEqual((p.byte(0x1F53), p.byte(TARGET + 2)), (16, 2))
        self.assertEqual(tr.count(0x08CB42), 58)
        fragments = [d for d in range(SMALL, 0x1D18, 32) if p.byte(d)]
        selectors = read(self.image, 0x06E735, 16)
        self.assertEqual([p.byte(d + 22) for d in fragments], [42] * 16)
        self.assertEqual(bytes(p.byte(d + 23) & 127 for d in fragments), selectors)
        self.assertEqual([p.byte(d + 17) & 14 for d in fragments],
                         [read(self.image, 0x06E74D + s, 1)[0] for s in selectors])

    def test_fortress_receivers_and_ordinary_player_controls(self):
        for setup, actor, site in ((agile_setup, BODY, 0x15F58C), (tank_setup, SERGES, 0x02CF35)):
            for hp, dx, result in ((1, 78, 1), (24, 0, 0x97), (1, 0, 0x80)):
                p = setup(self.image, hp=hp, dx=dx)
                self.assertIn(site, p.trace)
                self.assertEqual(p.byte(actor + 39), result)
                self.assertEqual((0x08DA9B in p.trace, 0x08DB28 in p.trace), (dx == 0, result == 128))
                if hp == 24:
                    self.assertEqual(p.byte(actor + (54 if actor == BODY else 52)), 59)
                if result != 128:
                    continue
                self.assertEqual((p.byte(0x09FF), p.byte(0x1F1D)), (16, 1))
                if actor == BODY:
                    self.assertEqual((p.byte(actor + 1), p.word(0x1F42), submitted_sources(p)), (4, 0, []))
                    self.assertEqual([p.byte(off) for off in range(0xC9, 0xCE)], [0] * 5)
                    tr = fortress_visit(p, 1)
                    self.assertIn(0x00E26D, tr)
                    self.assertEqual((p.word(0x1F42), submitted_sources(p)), (BODY, []))
                else:
                    self.assertEqual((p.byte(actor + 1), p.word(actor + 20), submitted_sources(p)),
                                     (6, 0xF44B, [0x11B98E]))

    def test_fortress_preludes_have_different_dialogue_and_task_clocks(self):
        for setup, commands, close, register, extra in (
            (agile_setup, (0, 0), 36, 102, dict(side=37, ack=39, enter=40)),
            (agile_setup, (0, 4), 36, 102, dict(side=37, sideEffect=38, ack=39, enter=40)),
            (agile_setup, (4, 4), 36, 132, dict(side=37, sideEffect=38, ack=69, enter=70)),
            (tank_setup, (), 66, 205, dict(closed=67, debris=68, floor=102, enter=142)),
        ):
            with self.subTest(setup=setup.__name__, commands=commands):
                p = setup(self.image, commands) if commands else setup(self.image)
                expected = dict(freeze=1, release=close - 5, dialogue=close - 5,
                                common=register - 61, fade=register - 61, register=register, burst=register + 1,
                                smoke=(register + 4) & ~3, status5=register + 489,
                                statusFF=register + 521, complete=register + 581, victory=register + 582)
                self.assertEqual(fortress_samples(p, close), expected | extra)
                self.assertEqual(p.byte(0x1FAE), 3 if commands else 2)
                self.assert_player(p, 11 if commands else 10)

    def test_agile_side_lengths_and_request_counts_across_all_six_columns(self):
        for column in range(6):
            p = agile_setup(self.image, (4, 4))
            p.put(BODY + 5, 0x0C58 + column * 16, 2)
            for d, selector in ((LEFT, column + 1), (RIGHT, 6 - column)):
                actor_call(p, d, 0x15F7B0)
                self.assertEqual((p.byte(d + 53), p.byte(d + 23) & 127, p.byte(d + 51)),
                                 (selector, selector, 30))
                self.assertEqual((p.trace.count(0x08E0BE), p.trace.count(0x00DA97)),
                                 (1 + selector // 2, 1 + selector // 2))

    def test_agile_first_side_reply_wins_and_missing_sides_leave_the_poll_pending(self):
        for commands, count in (((0, 0), 0), ((4, 0), 2), ((0, 4), 3), ((4, 4), 5)):
            p = agile_setup(self.image, commands)
            for t in range(1, 33):
                fortress_visit(p, t)
            self.assertEqual((p.byte(SMALL + 6), p.byte(0x1F3F), p.byte(BODY + 2)), (0x38, 128, 4))
            dialogue_close(p)
            tr = fortress_visit(p, 33)
            self.assertEqual((p.byte(0x1F5E), tr.count(0xD859)), (1, commands.count(4)))
            tr = fortress_visit(p, 34)
            self.assertEqual((tr.count(0x15F920), tr.count(0x08E0BE)), (count, count))
            self.assertEqual([p.word(SMALL + 32 * i + 10) for i in range(1, count + 1)], [0x502] * count)
            fortress_visit(p, 35)
            self.assertEqual(p.byte(0x1F5E), 255 if 0 in commands else 1)
            fortress_visit(p, 36)
            self.assertEqual(p.byte(BODY + 1), 6 if 0 in commands else 4)
        p = agile_setup(self.image)
        # Remove both replies just before shutdown. No placement failure is inferred.
        for t in range(1, 32):
            fortress_visit(p, t)
        dialogue_close(p)
        p.put(LEFT, 0)
        p.put(RIGHT, 0)
        for t in range(32, 90):
            fortress_visit(p, t)
        self.assertEqual((p.byte(0x1F5E), p.byte(BODY + 1), p.byte(BODY + 2), p.word(0x50)),
                         (1, 4, 6, 0))

    def test_tank_sends_debris_before_terrain_and_notifies_the_earlier_body_slot_later(self):
        p = tank_setup(self.image)
        for t in range(1, 104):
            if t >= 67:
                # The $61 body precedes $63 in the linked slot order.
                actor_call(p, BODY)
            tr = fortress_visit(p, t)
            if t == 1:
                self.assertEqual(p.byte(0x1EAA), 0)
            if t == 61:
                self.assertEqual((p.byte(SMALL + 6), p.byte(0x1F3F), p.byte(0x1EAA)), (0x3A, 128, 10))
            if t == 66:
                self.assertEqual(submitted_sources(p), [0x11B98E])
                dialogue_close(p)
            if t == 68:
                self.assertEqual((tr.count(0x08E0F0), tr.count(0x2AD034)), (1, 4))
                self.assertLess(tr.index(0x08E0F0), tr.index(0x2AD034))
                self.assertLess(tr.index(0x2AD034), tr.index(0x08CD5E))
                self.assertEqual([p.word(SMALL + 32 * i + 10) for i in range(1, 6)],
                                 [0x0502, 0xB037, 0xB037, 0xB037, 0xB137])
                self.assertEqual((p.word(SERGES + 20), submitted_sources(p)), (0xF473, [0x11B9D0]))
            if t >= 67:
                actor_call(p, FOLLOWER)
                self.assertEqual((p.byte(FOLLOWER + 2), p.word(FOLLOWER + 8)),
                                 (6 if t == 67 else 10, p.word(SERGES + 8)))
            if t in (101, 102, 103):
                self.assertEqual((p.word(SERGES + 8), p.byte(0x7FCD9C), p.byte(BODY + 1), p.word(BODY + 8)),
                                 (417 if t == 101 else 419, 0 if t == 101 else 10,
                                  2 if t < 103 else 4, 352 if t < 103 else 360))

    def test_no_dialogue_slot_allows_fast_progress_only_if_the_sign_is_already_clear(self):
        for setup, t0 in ((tank_setup, 61), (agile_setup, 31)):
            for busy in (0, 128):
                p = setup(self.image)
                for d in range(SMALL, 0x1D18, 32):
                    p.put(d, 0x0100, 2)
                p.put(0x1F3F, busy)
                for t in range(1, t0 + 1):
                    tr = fortress_visit(p, t)
                self.assertIn(0x02E7B4, tr)
                self.assertNotIn(0x02E7D1, tr)
                self.assertEqual(p.byte(0x1F3F), busy)
                tr = fortress_visit(p, t0 + 1)
                self.assertEqual((0x02D08D if setup == tank_setup else 0x15F4E7) in tr, not busy)


if __name__ == "__main__":
    unittest.main()
