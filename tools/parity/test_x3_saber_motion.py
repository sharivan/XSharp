"""X3 USA. Map a Shot edge through the player, action, blade and wave.

A visit is a call of $04:8000. A script advance is the $04:B8FB path
within the action. A motion is the vertical integration at $04:9C2A.
The player-only cases supply the floor mask. Room tests execute the
weapon scan and native terrain in stage $0B.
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


PLAYER = 0x09D8
BLADE = 0x10D8
NEXT = 0x1118


def player(image, airborne=False, *, zero=False, room=False):
    """Set active player and a ready stock without synthesizing prior charge."""
    p = foreground(image, 11, 11) if room else Probe(image, db=6)
    for a in (0x1E5D, 0x1E7A, 0x1E66, 0x1E68, 0x1E6E, 0x1E70):
        p.put(a, 2560, 2)
    for a in (0x1E60, 0x1E7C, 0x1E6A, 0x1E6C, 0x1E78, 0x1E7E):
        p.put(a, 1792, 2)
    y = 1872 if airborne else 1951
    for a, v in ((PLAYER, 0x0201), (0x09DD, 2658), (0x09E0, y), (0x09FA, 2658), (0x09FC, y),
                 (0x09F8, 0xB404), (0x0A37, 0xFA80), (0x7EFFC0, 0x8040)):
        p.put(a, v, 2)
    for a, v in ((0x09DA, 8 if airborne else 0), (0x09DB, 2), (0x1FB2, 0x11 if zero else 0xD1),
                 (0x0A8E, 2 if zero else 0), (0x0A8F, 2 if zero else 0xD1), (0x09FF, 14),
                 (0x0A03, 0 if airborne else 4), (0x09F6, 64), (0x1FAE, 11), (0xD2, 4), (0x7EFFC2, 0x20)):
        p.put(a, v)
    return p


def inputs(p, visit, joy):
    p.d = 0
    p.put(0xA8, joy, 2)
    for a in (0xA4, 0xE8, 0xE9, 0xEA, 0xEB, 0xEC, 0xED, 0x09D3, 0x1F38):
        p.put(a, 0)
    p.put(0x09CB, visit)
    p.put(0x09CC, visit - 1)


def action_rows(p, airborne, jump_at, land_at, *, full_at=None, lose_at=None, ceiling_at=None):
    origin = p.word(0x09E0)
    advances = motions = 0
    rows = []
    for t in range(1, 81):
        inputs(p, t, (0x4000 if t == 1 else 0) | (0x8000 if t == jump_at else 0))
        if t == lose_at or (jump_at is not None and t == jump_at + 1):
            airborne = True
        if t == land_at:
            airborne = False
        p.put(0x0A03, (0 if airborne else 4) | (8 if t == ceiling_at else 0))
        if t == full_at:
            for slot in range(BLADE, 0x1318, 64):
                p.put(slot + 1, 1)
        elif full_at is not None and t == full_at + 1:
            p.put(BLADE + 1, 0)
        p.run(0x00E49E)
        p.run(0x048000, limit=6000)
        advance = 0x04B8FB in p.trace
        motion = 0x049C2A in p.trace
        advances += advance
        motions += motion
        action = p.byte(0x09DA)
        rows.append(dict(
            visit=t, advances=advances, motions=motions, advance=advance, motion=motion,
            emit=0x049CDC in p.trace, complete=action not in (0x5C, 0x5E),
            jump=0x049871 in p.trace, air=action == 0x5E, image=p.byte(0x09EF) & 127,
            remaining=p.byte(0x09EB), flags=p.byte(0x09E7), action=action,
            y=256 * (p.word(0x09E0) - origin) + p.byte(0x09DF),
            vy=32768 - ((p.word(0x09F4) + 32768) & 65535),
            slot=p.word(BLADE), family=p.byte(BLADE + 60), resume=p.byte(0x0A68),
            marker=0x02D8C4 in p.trace, script=p.word(0x09EC), assembly=p.byte(0x09EE),
            advance_ix=next((i.x for i in p.executed.values() if i.bus == 0x04B8FB), 0),
            return_ix=next(i.x for i in p.executed.values() if i.bus == 0x048244),
            ix=p.ix, first=[pc for pc in p.trace if pc in (
                0x04AEF4, 0x04A881, 0x04A896, 0x048241, 0x0494EA, 0x049B2F, 0x04B8F4, 0x04B8FB,
                0x049CDC, 0x049C2A)]))
        if rows[-1]["complete"]:
            return rows
    raise AssertionError("Saber action did not finish")


def saber_visits(image, *, airborne=False, jump_at=None, land_at=None):
    """Return one row per player visit from Shot through first action change.

    X uses a supplied stock $D1 and weapon zero. The input mapper receives
    only Y ($4000) on visit 1 and an optional B pulse on jump_at. The
    supplied floor bit is clear starting one pass after a jump, set on
    land_at. Neither actual stage collision nor weapon dispatch runs here.

    Indices 'visit', 'advances' and 'motions' include the current visit.
    'advance', 'motion', 'emit', 'jump' report code paths entered that visit.
    'complete' marks return to a non-saber action. 'air' tests action $5E
    after the visit. 'image' strips bit 7. 'flags' and 'remaining' are the
    resulting script values. 'y' is displacement in subpixels, 'vy' is signed
    subpixels per step. Both use positive down. 'first' lists selected PCs in
    execution order. The index widths at the animation tick (zero when
    skipped), action return and player return are advance_ix, return_ix and
    ix respectively. No sprite image data is copied.
    """
    return action_rows(player(image, airborne), airborne, jump_at, land_at)



def room_step(p, t):
    """Update through the weapon sweep and player contact, excluding scene rest."""
    inputs(p, t, 0x4000 if t == 1 else 0)
    p.run(0x009C40, stop=(0x009C54,), limit=23000)
    if p.pc != 0x009C54:
        raise AssertionError(f"unexpected exit at {p.pc:06X}")


def weapon(p, slot):
    return (p.word(slot), p.byte(slot + 10), p.byte(slot + 23) & 127, p.word(slot + 32),
            p.word(slot + 5) - 2560, p.word(slot + 8) - 1792)


def visits(rows, key):
    return [r["visit"] for r in rows if r[key]]


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class SaberMotion(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def test_short_saber_changes_the_body_guard_count_even_without_a_wave(self):
        for air, arm in ((False, 0), (False, 2), (True, 2)):
            p = player(self.image, air, room=True)
            p.put(0x1FD1, arm)
            for tick in range(1, 34):
                room_step(p, tick)
                melee = int(7 + air <= tick < 19 + air)
                wave = int(bool(arm) and 15 + air <= tick < 30 + air)
                self.assertEqual(p.byte(0x0A0D), melee + wave)

    def test_ground_ticks_on_entry_air_waits_one_player_visit(self):
        for air in (False, True):
            with self.subTest(air=air):
                rows = saber_visits(self.image, airborne=air)
                entry = rows[0]
                self.assertEqual(entry["first"], [
                    0x04AEF4, 0x04A896 if air else 0x04A881, 0x048241,
                    0x049B2F if air else 0x0494EA, 0x04B8F4] + ([] if air else [0x04B8FB]))
                self.assertEqual((entry["image"], entry["remaining"], entry["script"]),
                                 (14, 3, 0xD177) if air else (6, 2, 0xD128))
                self.assertEqual(visits(rows, "marker"), [7 + air])
                self.assertEqual(visits(rows, "emit"), [7 + air])
                self.assertEqual(visits(rows, "complete"), [53 + air])
                before, launch = rows[5 + air:7 + air]
                self.assertEqual((before["slot"], before["flags"], before["remaining"]), (0, 0x42, 1))
                self.assertEqual((launch["slot"], launch["flags"], launch["family"], launch["script"]),
                                 (1, 3, 7, 0xD180) if air else (1, 3, 0, 0xD131))
                self.assertEqual((launch["advance_ix"], launch["return_ix"], launch["ix"]), (8, 8, 8))
                self.assertEqual((rows[-2]["flags"], rows[-1]["action"]), (0x8D, 8 if air else 0))
                self.assertEqual(visits(rows, "advance"), list(range(1 + air, 53 + air)))
                self.assertEqual(visits(rows, "motion"), list(range(2, 54)) if air else [])
                y = 0
                for row in rows:
                    n = min(row["visit"] - air, 52)
                    self.assertEqual((row["advances"], row["motions"]), (n, n if air else 0))
                    # The falling cap precedes gravity. Motion 23 is 1472 subpixels.
                    v = min(n, 23) * 64 if air else 0
                    if row["motion"]:
                        y += v
                    self.assertEqual((row["y"], row["vy"]), (y, v))
                self.assertEqual(y, 60352 if air else 0)

    def test_resume_preserves_pending_marker_without_repeating_a_spent_one(self):
        for air, change, emit, family, motions in (
                (False, 7, 9, 7, 46), (False, 8, 7, 0, 45),
                (True, 8, 9, 0, 6), (True, 9, 8, 7, 7)):
            with self.subTest(air=air, change=change):
                rows = saber_visits(self.image, airborne=air, jump_at=None if air else change,
                                    land_at=change if air else None)
                switch, entry = rows[change - 1:change + 1]
                self.assertEqual((switch["advance"], switch["motion"], switch["air"], switch["jump"]),
                                 (False, False, not air, not air))
                self.assertEqual((switch["resume"], entry["resume"]), (2 if change < emit else 3, 0))
                self.assertEqual((entry["advance"], entry["motion"]), (air, False))
                if not air:
                    self.assertEqual((switch["vy"], entry["vy"]), (-1363, -1363))
                    self.assertEqual((rows[change + 1]["vy"], rows[change + 1]["y"]), (64, 64))
                self.assertEqual(visits(rows, "emit"), [emit])
                self.assertEqual((rows[emit - 1]["family"], rows[emit - 1]["advances"]), (family, 7))
                self.assertEqual((len(rows), rows[-1]["advances"], rows[-1]["motions"]), (55, 52, motions))

    def test_loss_of_support_and_jump_on_entry_share_impulse(self):
        pulse = saber_visits(self.image, jump_at=1)
        unsupported = action_rows(player(self.image), False, None, None, lose_at=1)
        self.assertEqual(pulse, unsupported)
        self.assertEqual(visits(pulse, "jump"), [1])
        self.assertEqual(visits(pulse, "emit"), [9])
        self.assertEqual([(r["vy"], r["y"]) for r in pulse[:3]], [(-1363, 0), (-1363, 0), (64, 64)])

    def test_slot_failure_leaves_index_wide_until_player_tail(self):
        for air in (False, True):
            rows = action_rows(player(self.image, air), air, None, None, full_at=7 + air)
            self.assertEqual(visits(rows, "marker"), [7 + air])
            self.assertEqual(visits(rows, "emit"), [])
            blocked, freed = rows[6 + air:8 + air]
            self.assertEqual((blocked["slot"], blocked["flags"]), (0x0100, 3))
            self.assertEqual((blocked["advance_ix"], blocked["return_ix"], blocked["ix"]), (16, 16, 8))
            self.assertEqual((freed["slot"], freed["flags"], freed["return_ix"]), (0, 4, 8))
            self.assertEqual((len(rows), rows[-1]["slot"]), (53 + air, 0))

    def test_zero_action_uses_a_distinct_script_and_the_same_emission_visits(self):
        for air in (False, True):
            p = player(self.image, air, zero=True)
            rows = action_rows(p, air, None, None)
            self.assertEqual(visits(rows, "emit"), [7 + air])
            row = rows[6 + air]
            self.assertEqual((row["assembly"], row["image"], row["family"]),
                             (0x4B, 9, 7) if air else (0x4B, 2, 0))
            self.assertEqual((len(rows), p.word(BLADE + 10)), (44 + air, 0x0202))

    def test_full_room_player_blade_wave_and_floor_order(self):
        for air in (False, True):
            p = player(self.image, air, room=True)
            p.put(0x1FD1, 2)  # arm upgrade
            at = 7 + air
            wave = at + 8
            finish = 57 if air else 53
            attempts = []
            for t in range(1, finish + 2):
                room_step(p, t)
                if 0x018E07 in p.trace:
                    attempts.append(t)
                if t < at:
                    self.assertEqual(p.word(BLADE), 0)
                if t == at:
                    order = [0x049CDC] + ([0x049C2A] if air else []) + [0x018CC2, 0x018CD3, 0x04B58A]
                    self.assertEqual([pc for pc in p.trace if pc in order], order)
                    self.assertEqual(weapon(p, BLADE), (0x0201, 2, 6, 0xB827, 98, 87) if air
                                     else (0x0201, 2, 0, 0xB817, 98, 159))
                if t == wave - 1:
                    self.assertEqual((p.word(NEXT), p.byte(BLADE + 58)), (0, 0))
                    saved_y = p.word(BLADE + 8) - 1792
                    self.assertEqual(saved_y, 106 if air else 159)
                if t == wave:
                    order = [0x018CC2, 0x018E07, 0x018E0D, 0x018E4B, 0x04B58A]
                    self.assertEqual([pc for pc in p.trace if pc in order], order)
                    self.assertEqual((p.byte(BLADE + 58), p.word(BLADE + 8) - 1792),
                                     (1, 110 if air else 159))
                    self.assertEqual(weapon(p, NEXT), (0x0201, 4, 12, 0xB85F, 66, saved_y))
                if wave < t <= wave + 13:
                    self.assertIn(0x018E9B, p.trace)
                    self.assertEqual(weapon(p, NEXT)[4:], (66 - 8 * (t - wave), saved_y))
                    self.assertEqual(p.byte(NEXT + 14), 0 if t == wave + 13 else 0x81)
                if t == wave + 3:
                    self.assertEqual(p.word(BLADE), 0x0A01)
                if t == wave + 4:
                    self.assertIn(0x018DB4, p.trace)
                    self.assertEqual(p.word(BLADE), 0)
                if t == wave + 14:
                    self.assertEqual((p.word(NEXT), p.word(NEXT + 5) - 2560), (0x0A01, -38))
                if t == wave + 15:
                    self.assertIn(0x018F98, p.trace)
                    self.assertEqual(p.word(NEXT), 0)
                if air and t in (25, 26, 27):
                    self.assertEqual((p.byte(0x0A03), p.word(0x09E0) - 1792, p.byte(0x09DF)), (4, 159, 192))
                    self.assertEqual((p.word(0x09DA), p.byte(0x0A68)),
                                     {25: (0x025E, 0), 26: (0x005C, 9), 27: (0x025C, 0)}[t])
                if t < finish:
                    self.assertEqual(p.byte(0x09DA), 0x5E if air and t <= 25 else 0x5C)
                else:
                    self.assertEqual(p.word(0x09DA), 0 if t == finish else 0x0200)
            self.assertEqual(attempts, [wave])

    def test_wave_sweep_depends_on_position_of_the_only_free_slot(self):
        # A record with word $0100 is occupied for the allocator but skipped
        # by the dispatcher. This isolates the header test from other weapons.
        source = player(self.image, room=True)
        source.put(0x0A41, 64)  # +69 restores right-facing in the player tail
        source.put(0x1FD1, 2)
        source.put(BLADE + 1, 1)
        blade = NEXT
        for t in range(1, 15):
            room_step(source, t)
        self.assertEqual(weapon(source, blade), (0x0201, 2, 4, 0xB823, 98, 159))
        for slot in range(blade + 64, 0x1318, 64):
            source.put(slot + 1, 1)
        for mode in ("before", "after", "full", "no arms"):
            with self.subTest(mode=mode):
                p = deepcopy(source)
                w = BLADE if mode == "before" else blade + 64
                if mode != "full":
                    p.put(w + 1, 0)
                if mode == "no arms":
                    p.put(0x1FD1, 0)
                attempts, starts, moves = [], [], []
                for t in range(15, 20):
                    if t == 16 and mode == "full":
                        p.put(w + 1, 0)
                    room_step(p, t)
                    for pc, seq in ((0x018E07, attempts), (0x018E4B, starts), (0x018E9B, moves)):
                        if pc in p.trace:
                            seq.append(t)
                    self.assertEqual(p.byte(blade + 58), int(mode != "no arms"))
                    if mode in ("before", "after"):
                        self.assertEqual((p.word(w), p.byte(w + 10), p.word(w + 5) - 2560),
                                         (1 if not starts else 0x0201, 4, 130 + 8 * len(moves)))
                    else:
                        self.assertEqual(p.word(w), 0x0100 if mode == "full" and t == 15 else 0)
                self.assertEqual(attempts, [] if mode == "no arms" else [15])
                first = {"before": 16, "after": 15}.get(mode)
                self.assertEqual(starts, [first] if first else [])
                self.assertEqual(moves, list(range(first + 1, 20)) if first else [])

    def test_hitbox_word_read_can_observe_a_preserved_neighbour(self):
        source = player(self.image, room=True)
        for hi, expected in ((0, 0xB817), (1, 0xB827)):
            p = deepcopy(source)
            p.put(0x1F45, hi)  # synthetic neighbour, reachability not established
            for t in range(1, 8):
                room_step(p, t)
            self.assertEqual((p.word(0x1F44), p.byte(BLADE + 60)), (hi << 8, 0))
            self.assertEqual((p.byte(BLADE + 23) & 127, p.word(BLADE + 32)), (0, expected))
            self.assertEqual(next(i.m for i in p.executed.values() if i.bus == 0x018DEE), 16)

    def test_velocity_word_threshold_precedes_gravity_and_horizontal_drift(self):
        # $7FFF is a synthetic overflow control for the N-only comparison.
        for speed, capped, delta in ((0xFA81, False, 1471), (0xFA80, True, 1472),
                                     (0xFA7F, True, 1472), (0x7FFF, True, 1472)):
            for drift in (-128, 128):
                p = Probe(self.image, db=6, d=PLAYER)
                for off, value in ((5, 100), (8, 100), (28, speed), (95, 0xFA80), (121, drift & 65535)):
                    p.put(PLAYER + off, value, 2)
                p.put(0x09F6, 64)
                p.run(0x049C1E)
                self.assertEqual(0x049C26 in p.trace, capped)
                self.assertEqual(p.word(0x09F4), (-delta) & 65535)
                self.assertEqual((p.word(0x09E0), p.byte(0x09DF)), (105, delta & 255))
                self.assertEqual(p.word(0x09DD) * 256 + p.byte(0x09DC), 25600 + drift)
                self.assertEqual((p.pc, p.m, p.ix, p.d, p.db), (0x04B559, 8, 8, PLAYER, 6))

    def test_stock_notification_command_requires_all_gates(self):
        # Inspect the CPU queue only. No audio processor or playback.
        for phase, blocked, alt, saber, hp, frame, post in (
                (1, 0, 0, 1, 1, 0, True), (1, 0, 4, 0, 0x81, 16, True),
                (0, 0, 0, 1, 1, 0, False), (2, 0, 0, 1, 1, 0, False),
                (1, 1, 0, 1, 1, 0, False), (1, 0, 0, 0, 1, 0, False),
                (1, 0, 0, 1, 0x80, 0, False), (1, 0, 0, 1, 1, 15, False)):
            p = Probe(self.image, d=PLAYER, db=6)
            for off, value in ((0x5B, phase), (0x8E, blocked), (0x8F, alt), (0xB7, saber), (0x27, hp)):
                p.put(PLAYER + off, value)
            p.put(0x09CC, frame)
            p.put(0x09D3, 30)
            p.run(0x04AF42)
            self.assertEqual((0x01802B in p.trace, p.byte(0x09D3), p.word(0x09C0)),
                             (True, 0, 7) if post else (False, 30, 0))


if __name__ == "__main__":
    unittest.main()
