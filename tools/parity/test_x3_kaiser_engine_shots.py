"""B195. Preserve the X3 projectile slot and distinguish impact from retirement."""
from copy import deepcopy
from hashlib import sha256
import json
import os
from pathlib import Path
from tempfile import TemporaryDirectory
import unittest

import linux_x3_kaiser_display as display
import linux_x3_kaiser_live as live
import native_x3_kaiser_redirect as redirect
import test_x3_kaiser_attacks as attacks

BASE = os.getenv("XSHARP_TEST_KAISER_MISSILES")
ROOM = os.getenv("XSHARP_TEST_KAISER_LIVE")
ROM = os.getenv("XSHARP_TEST_ROM_X3")
ROOT, SHOT = redirect.ROOT, redirect.SHOT
SNAPSHOTS = frozenset(range(6490, 6923))


def observer(folder, mode):
    """Extend the established pair with eight projectile slots and the VRAM through the burst."""
    code = live.script(folder, mode)
    for old, new in (
        (' local combat,hit={},{}', ' local projectiles=assert(io.open(out.."projectiles.bin","wb"))\n local combat,hit={},{}'),
        ('   if states[n] then', '   keep(projectiles,"WRAM",0x1318,512)\n   if states[n] or n>=6490 and n<=6922 then'),
        (' input:close()', ' projectiles:close()\n input:close()')
    ):
        live.require(code.count(old) == 1, "Changed Kaiser observer")
        code = code.replace(old, new)
    return code


TRIAL = live.Trial(live.LAST, live.SITES, live.STATES | SNAPSHOTS, observer, 0)


class Observer(unittest.TestCase):
    def test_only_add_readers_to_the_original_route(self):
        with TemporaryDirectory() as work:
            for mode in live.MODES:
                folder = Path(work).resolve()
                code = observer(folder, mode)
                self.assertEqual(code.count("memory.write_u8("), 4)
                self.assertIn('keep(projectiles,"WRAM",0x1318,512)', code)
                self.assertLess(code.index("emu.frameadvance()"), code.index("if STEP then client.pause() end"))
                self.assertLess(code.index("if STEP then client.pause() end"), code.index("  display(n)"))


def motion(cpu, slot):
    """Return raw 8.8 motion in the engine's downward-positive coordinates."""
    def signed(value):
        return value if value < 32768 else value - 65536

    x = cpu.word(slot+5)*256 + cpu.byte(slot+4)
    y = cpu.word(slot+8)*256 + cpu.byte(slot+7)
    return x, y, signed(cpu.word(slot+26)), -signed(cpu.word(slot+28))


@unittest.skipUnless(ROM, "Requires X3 USA")
class Launch(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.start = attacks.room_start(attacks.asm.load_game("X3"))

    def test_clock_launch_uses_the_current_position_and_the_old_slot(self):
        p = deepcopy(self.start)
        for t in range(1, 94):
            attacks.with_projectiles(p, 162+t)
        self.assertEqual(attacks.position(p, attacks.BODY), (1946, 2623))
        for index, (x, y, queue) in enumerate(((1897, 2567, 8), (1889, 2583, 4),
                                               (1993, 2563, 0), (1993, 2579, 2))):
            with self.subTest(index=index):
                branch = deepcopy(p)
                branch.put(attacks.BODY+53, index)
                for offset, value in ((4, 120), (7, 204), (18, queue)):
                    branch.put(SHOT+offset, value)
                vx = -512 if index < 2 else 512
                for t in range(94, 97):
                    attacks.with_projectiles(branch, 162+t)
                    self.assertEqual(branch.word(SHOT+10), 0x062C)
                    self.assertEqual(branch.byte(SHOT+55), index)
                    self.assertEqual(branch.byte(SHOT+18), queue)
                    self.assertEqual(branch.byte(SHOT+17), 0x39)
                    self.assertNotIn(SHOT+18, [a & 65535 for a, _ in branch.writes])
                    if t == 94:
                        self.assertIn(0x059F29, branch.trace)
                        self.assertEqual(attacks.position(branch, attacks.BODY), (1945, 2623))
                        self.assertEqual(motion(branch, SHOT)[:2], (1945*256+120, 2623*256+204))
                    else:
                        self.assertEqual(0x04E4C4 in branch.trace, t == 95)
                        self.assertEqual(motion(branch, SHOT), (x*256+120+vx*(t-95), y*256+204, vx, 0))

    def test_burst_keeps_four_independent_slot_histories(self):
        p = deepcopy(self.start)
        for t in range(1, 237):
            attacks.with_projectiles(p, 827+t)
        slots = range(0x13D8, 0x14D8, 64)
        for j, slot in enumerate(slots):
            for offset, value in ((4, 120+j), (7, 204+j), (18, 2+2*j)):
                p.put(slot+offset, value)
        for t in range(237, 240):
            attacks.with_projectiles(p, 827+t)
            for j, slot in enumerate(slots):
                self.assertEqual((p.word(slot+10), p.byte(slot+55)), (0x082C, 3-j))
                self.assertEqual(p.byte(slot+18), 2+2*j)
                self.assertNotIn(slot+18, [a & 65535 for a, _ in p.writes])
                if t == 237:
                    self.assertEqual(motion(p, slot)[:2], (1888*256+120+j, 2688*256+204+j))
                else:
                    x, y = 1912 - 8*j, 2621 if j == 3 else 2624
                    vx, vy = (228, -457) if j % 2 == 0 else (124, -496)
                    self.assertEqual(motion(p, slot), (x*256+120+j+vx*(t-238), y*256+204+j+vy*(t-238), vx, vy))

    @staticmethod
    def weapon(p, slot, column):
        # Use a stationary overlapping rectangle with the requested column.
        # No other weapon record is active in this isolated room control.
        for a, value in ((0x10D8, 0x0201), (0x10DD, p.word(slot+5)),
                         (0x10E0, p.word(slot+8)), (0x10F2, 0x600), (0x10F8, 0xB7FB)):
            p.put(a, value, 2)
        p.put(0x10E9, 0x44)
        p.put(0x10E2, column)
        p.put(0x1108, 0)

    @staticmethod
    def dispatch(p, slot, tick):
        p.d, p.db = slot, 6
        p.put(0x09CB, 827+tick)
        p.put(0x09CC, 827+tick)
        p.run(0x04E3B3, limit=9000)

    def test_both_missiles_use_receiver_two_before_player_contact(self):
        import extract_x3_buster_damage as damage

        row = bytes.fromhex(damage.extract(Path(ROM).read_bytes())["receiver02Hex"])
        p = deepcopy(self.start)
        for t in range(1, 240):
            attacks.with_projectiles(p, 827+t)
            if t not in (72, 239):
                continue
            slot, hp, fatal = (SHOT, 1, 0x04E8CD) if t == 72 else (0x13D8, 14, 0x04E929)
            self.assertEqual((p.word(slot), p.byte(slot+40), p.byte(slot+39)), (0x0201, 2, hp))
            for column, value in enumerate(row):
                with self.subTest(slot=slot, column=column):
                    q = deepcopy(p)
                    self.weapon(q, slot, column)
                    self.dispatch(q, slot, t+1)
                    left = max(hp-value, 0)
                    drill = column in (14, 23)
                    state = 4 if not left else 10 if drill else 2
                    self.assertEqual(q.word(slot), 1 + (state << 8))
                    self.assertEqual(q.byte(slot+39), left + (128 if value else 0))
                    self.assertEqual(0x04CF38 in q.trace, value > 0)
                    self.assertEqual(0x04CB31 in q.trace, left > 0)
                    for pc in (0x04CF5C, fatal, 0x04D6E0, 0x02D859):
                        self.assertEqual(pc in q.trace, left == 0)
                    if left == 0:
                        self.dispatch(q, slot, t+2)
                        self.assertEqual(q.word(slot), 0)
                    elif drill:
                        self.check_drill(q, slot, t+1, left)

    def test_lethal_pellet_reaches_only_the_adjacent_overlapping_missile(self):
        p = deepcopy(self.start)
        for t in range(1, 240):
            attacks.with_projectiles(p, 827+t)
        slots = range(0x13D8, 0x14D8, 64)
        for hp, offset in ((14, 0), (3, 0), (3, 1)):
            with self.subTest(hp=hp, offset=offset):
                q = deepcopy(p)
                self.weapon(q, slots[0], 0)
                q.put(0x10DD, 1912+offset, 2)
                q.put(slots[0]+39, hp)
                for index, slot in enumerate(slots):
                    self.dispatch(q, slot, 240)
                    if index == 0:
                        self.assertEqual((q.word(0x10D8), q.byte(0x1108)),
                                         (0x0601, 0) if hp == 3 else (0x0801, 1))
                second = hp == 3 and offset == 0
                self.assertEqual([q.byte(slot+39) & 127 for slot in slots],
                                 [hp-3, 11 if second else 14, 14, 14])
                self.assertEqual((q.word(0x10D8), q.byte(0x1108)),
                                 (0x0801, 1) if hp == 14 or second else (0x0601, 0))

    def check_drill(self, original, slot, hit, hp):
        for selected, ticks in ((0, 17), (0x10, 16)):
            q = deepcopy(original)
            q.put(0x0A0B, selected)
            self.assertEqual(q.byte(slot+48), 16)
            for i in range(1, ticks+1):
                q.put(0x10D8, 0, 2)
                if i == 3:
                    self.weapon(q, slot, 0)
                self.dispatch(q, slot, hit+i)
                self.assertIn(0x02DDF6, q.trace)
                self.assertEqual(0x04CB74 in q.trace, selected == 0x10 and i < ticks)
                self.assertEqual(q.byte(slot+39) & 127, hp)
                self.assertEqual(q.word(slot), 0x0201 if i == ticks else 0x0A01)
                self.assertEqual(motion(q, slot), (489928, 670830, 307, -409))
                self.assertEqual(q.byte(slot+23) & 127, 32)
            self.dispatch(q, slot, hit+ticks+1)
            self.assertEqual(motion(q, slot)[:2], (490235, 670421))
            self.assertEqual(q.byte(slot+23) & 127, 33)

    def test_half_turns_and_terminal_terrain_contacts(self):
        p = deepcopy(self.start)
        impacts = {305: (0x1418, 477120, 703264, 30), 306: (0x1458, 474714, 703428, 32),
                   310: (0x1498, 471686, 703304, 33), 311: (0x13D8, 472466, 703244, 34)}
        slots = range(0x13D8, 0x14D8, 64)
        for t in range(1, 313):
            attacks.with_projectiles(p, 827+t)
            if t < 239:
                continue
            self.assertEqual(attacks.position(p, redirect.HERO), (1856, 2743))
            if t == 240:
                self.assertEqual([p.byte(slot+58) for slot in slots], [3, 0, 3, 2])
                self.assertEqual([motion(p, slot)[2:] for slot in slots], [(307, -409), (0, -512), (307, -409), (228, -457)])
            if t == 241:
                self.assertEqual([p.byte(slot+23) & 127 for slot in slots], [33, 31, 33, 33])
            if t == 256:
                self.assertEqual([p.byte(slot+17) for slot in slots], [249, 57, 249, 249])
            self.assertEqual(0x04E9A0 in p.trace, t in impacts)
            if t in impacts:
                slot, x, y, frame = impacts[t]
                self.assertIn(0x04D6E0, p.trace)
                self.assertIn(0x02D859, p.trace)
                self.assertEqual(p.word(slot), 0x0401)
                self.assertEqual(motion(p, slot)[:2], (x, y))
                self.assertEqual((p.byte(slot+17), p.byte(slot+23) & 127), (185, frame))
            if t-1 in impacts:
                self.assertEqual(p.word(impacts[t-1][0]), 0)


@unittest.skipUnless(ROOM and ROM, "Requires the X3 opening pair and USA image")
class Impact(unittest.TestCase):
    def test_nonlethal_hit_releases_on_the_next_pass(self):
        scene = redirect.evidence(Path(ROOM))
        start = redirect.prepare(scene)
        for shift, contact in ((49, 149), (0, 174)):
            for hp in (3, 16):
                with self.subTest(shift=shift, hp=hp):
                    p = deepcopy(start)
                    p.put(redirect.HERO+39, hp)
                    p.put(SHOT+18, 4)
                    probe = redirect.Observe(p)
                    for t in range(1, contact+2):
                        probe.step(t, shift, 185)
                        if t < 94:
                            continue
                        self.assertEqual(p.byte(SHOT+18), 4)
                        self.assertEqual(p.byte(redirect.HERO+39) & 127, hp if t < contact else max(0, hp-8))
                        state = 1 if t == 94 else 0x0201 if t < contact else 0x0401 if t == contact or hp == 3 else 0
                        self.assertEqual(p.word(SHOT), state, t)
                        if t == 134:
                            self.assertIn(0x04E90A, p.trace)
                            self.assertEqual(motion(p, SHOT)[:2], (1812*256, 2583*256))
                        if t == contact:
                            for pc in (0x04CE04, 0x04E8CD, 0x04D6E0, 0x02D859):
                                self.assertIn(pc, p.trace)
                            bursts = [(p.word(a+5), p.word(a+8), p.byte(a+17), p.byte(a+18))
                                      for a in range(0x1818, 0x1D18, 32) if p.byte(a) and p.word(a+10) == 0x0502]
                            self.assertEqual(bursts, [(1819, 2612, 36, 0) if shift == 49 else (1812, 2663, 36, 0)])
                            self.assertEqual(0x04CE17 in p.trace, hp == 3)
                            expected = (0x0206, 0, 45) if shift == 49 else (0x0210, -256, 0)
                            self.assertEqual((p.word(0x09DA), *motion(p, redirect.HERO)[2:]), expected)
                            self.assertEqual(p.byte(0x0A7B), 0x8C if hp == 3 else 0x8E)
                        if t >= contact:
                            self.assertEqual(motion(p, SHOT)[:2], (1819*256+68, 2612*256+16) if shift == 49
                                             else (1812*256, 2663*256))
                    self.assertEqual([row[0] for row in probe.hurt], [contact])
                    self.assertEqual(p.word(redirect.HERO+2), 0x020C if hp == 3 else 0x020E)
                    if hp == 16:
                        self.assertEqual(motion(p, redirect.HERO)[2:], (138, -512))


@unittest.skipUnless(ROOM and ROM, "Requires the X3 opening pair and USA image")
class Aim(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.start = redirect.prepare(redirect.evidence(Path(ROOM)))

    def run_boundary(self, p, slot, aim, turning=True):
        class Watch:
            def __init__(self):
                self.calls = []

            def __contains__(self, pc):
                if p.d == slot and pc in (aim, 0x04CB31):
                    self.calls.append((pc, motion(p, redirect.HERO)))
                return pc == 0x009C54

        watch = Watch()
        p.run(0x009C40, stop=watch, limit=35000)
        before = (464157, 691735, -376, -851)
        self.assertEqual(watch.calls, ([(aim, before)] if turning else []) + [(0x04CB31, before)])
        self.assertEqual(motion(p, redirect.HERO), (464413, 691735, -376, -851))

    def test_wall_pushout_follows_the_redirect_and_player_scan(self):
        p = deepcopy(self.start)
        observer = redirect.Observe(p)
        for t in range(1, 134):
            observer.step(t, 20, 205)
        self.assertEqual(motion(p, redirect.HERO)[:2], (464533, 692586))
        self.assertEqual(motion(p, SHOT), (464128, 661248, -512, 0))
        # Keep the actual shot, then vary its vertical and horizontal edges.
        for x, y, vx, vy, hp in ((1813, 2583, 0, 512, 3), (1813, 2686, 0, 512, 0),
                                 (1813, 2694, 0, 512, 0), (1813, 2695, 124, 496, 0),
                                 (1825, 2702, -512, 0, 0), (1826, 2702, -512, 0, 3),
                                 (1827, 2702, -512, 0, 3)):
            with self.subTest(x=x, y=y):
                q = deepcopy(p)
                q.put(SHOT+5, x, 2)
                q.put(SHOT+8, y, 2)
                redirect.wall.inputs(q, 162+134, redirect.wall.controls(154, 205))
                q.put(0x09CB, 91+134)
                self.run_boundary(q, SHOT, 0x04E90C, x == 1813)
                self.assertEqual(motion(q, SHOT), ((1812 if x == 1813 else x-2)*256, y*256, vx, vy))
                self.assertEqual(q.byte(redirect.HERO+39), 0x80 if hp == 0 else hp)

    def steering(self, protected):
        p = deepcopy(self.start)
        p.put(0x09D6, 0, 2)
        # The opening has Kaiser in $0D58. The isolated launch tests use $0D18.
        p.put(redirect.BODY+53, 0)
        p.put(0x09FF, 16)
        p.put(0x1F1D, int(protected))
        for t in range(1, 240):
            self.steer_step(p, t)
            if t == 70:
                self.assertEqual((p.byte(SHOT+55), motion(p, SHOT)), (0, (492032, 657152, -512, 0)))
            self.assertEqual(p.byte(0x09FF) & 127, 16 if protected or t < 201 else 8)
            if not protected and t in (201, 202, 203, 232):
                action, command, speed = {
                    201: (0x0200, 0x8E, (464605, 700335, 0, 0)),
                    202: (0x020E, 0, (464605, 700335, 138, -512)),
                    203: (0x020E, 0, (464743, 699887, 138, -448)),
                    232: (0, 0, (468607, 700399, 138, 64)),
                }[t]
                self.assertEqual((p.word(0x09DA), p.byte(0x0A7B), motion(p, redirect.HERO)), (action, command, speed))
        first = 0x13D8 if protected else 0x1358
        self.assertEqual(p.word(first+10), 0x082C)
        self.assertEqual(motion(p, first), (489700, 671287, 228, -457))
        return p

    @staticmethod
    def steer_step(p, t):
        redirect.wall.inputs(p, 59+t, 0x4200 if t < 232 else 0xC200)
        p.put(0x09CB, 91+t)
        p.run(0x009C40, stop=(0x009C54,), limit=35000)

    def test_first_missile_releases_its_slot_before_the_burst(self):
        p = self.steering(False)
        self.steer_step(p, 240)
        self.assertEqual(motion(p, redirect.HERO), (467207, 700399, -376, 0))
        self.assertEqual(motion(p, SHOT), (489928, 670830, 124, -496))

    def test_steering_hit_chooses_recoil_from_whole_pixels_before_pushout(self):
        p = self.steering(True)
        slot = 0x13D8
        for fx, vx in ((27, 138), (28, -138), (56, -138), (57, -138), (228, -138)):
            with self.subTest(fx=fx):
                q = deepcopy(p)
                q.put(0x1398+5, 1995, 2)  # Move the overlapping periodic shot out of range.
                q.put(slot+5, 1812, 2)
                q.put(slot+4, fx)
                q.put(slot+8, 2702, 2)
                q.put(0x1F1D, 0)
                self.steer_step(q, 240)
                self.assertEqual(motion(q, slot)[0], 464100+fx)
                self.assertIn(0x04CE2D, q.trace)
                self.assertIn(0x04CE34, q.trace)
                self.assertEqual(q.byte(0x0A41), 0 if vx > 0 else 0x40)
                self.assertEqual((q.byte(0x09FF), q.byte(0x0A7B), q.word(0x09DA)), (0x82, 0x8E, 0x0206))
                self.assertEqual(motion(q, redirect.HERO), (464413, 691735, -376, -851))
                self.steer_step(q, 241)
                self.assertEqual(q.word(slot), 0)
                self.assertIn(0x04AF79, q.trace)
                self.assertEqual((q.byte(0x0A7B), q.word(0x09DA)), (0, 0x020E))
                self.assertEqual(motion(q, redirect.HERO), (464413, 691735, vx, -512))

    def test_steering_uses_the_same_pre_pushout_position(self):
        p = self.steering(True)
        slot = 0x13D8
        for x, vx, vy, heading in ((1799, 307, -409, 3), (1800, 456, -914, 2), (1801, 456, -914, 2)):
            with self.subTest(x=x):
                q = deepcopy(p)
                q.put(slot+5, x, 2)
                q.put(slot+8, 2724, 2)
                redirect.wall.inputs(q, 59+240, 0xC200)
                q.put(0x09CB, 91+240)
                self.run_boundary(q, slot, 0x04E96B)
                self.assertEqual(motion(q, slot), (x*256+456, 696942, vx, vy))
                self.assertEqual(q.byte(slot+58), heading)
                self.assertEqual(q.byte(0x09FF), 16)


def impact_frame(scene, shots, t, *, player=False):
    """Associate one complete producer with the next physical display."""
    from collections import Counter

    n = ROOT+t+1
    c, dma = scene.active(n)
    _, oam, colors = scene.state(n)
    vram = scene.vram(n)
    live.require((c.start, dma) == (n-1, n), f"Unexpected display offset at {t}")
    ports = scene.ports[dma]
    live.require(display.order.match(scene.image, c, oam) and ports[0x2102] == ports[0x2103] == 0, f"OAM at {n}")
    live.require(tuple(ports[k] for k in (0x2100, 0x2105, 0x212C, 0x212D, 0x2130, 0x2131)) == (15, 9, 19, 0, 0, 0),
                 f"Display setup at {n}")
    slot = (c.start-live.FIRST)*512 + SHOT-0x1318
    row = shots[slot:slot+64]
    live.require((display.word(row, 0), display.word(row, 10), row[17], row[18], row[23] & 127)
                 == (0x0201 if t < 149 else 0x0401 if t < 180 else 0, 0x062C, 57, 4, 29), f"Projectile record at {t}")
    x, y = (display.word(row, i) for i in (5, 8))
    actors = [(a.owner, k, a.attr, a.queue, a.pose & 127, a.x, a.y) for a, k in zip(c.actors, c.kinds, strict=True)
              if a.owner == SHOT or a.owner == 0x1898 and k == 0x0502]
    expected = [(SHOT, 0x062C, 57, 4, 29, x, y)] if t < 180 else []
    if t >= 149:
        poses = (5, 6, 6, 5, 5, 5, 7, 7, 7, 8, 8, 8, 9, 9, 9, 10, 10, 10, 11, 11, 13, 13)
        expected.insert(0, (0x1898, 0x0502, 36, 0, poses[max(0, t-179)], 1819, 2612))
    live.require(actors == expected, f"Missile submissions at {t}: {actors}")

    # The first opaque physical object wins before Mode 1 compares backgrounds.
    owners = {item.entry.slot:item.owner for item in c.project(scene.image)}
    selected = {a[0] for a in expected}
    if player:
        hero = [(a.attr, a.queue, a.pose & 127, a.x, a.y) for a in c.actors if a.owner == redirect.HERO]
        expected = [(98 if t <= 149 else 34 if t < 179 else 32, "fixed", 34 if t <= 149 else 51,
                     1829, 2628+max(0, 146-t))] if t < 180 else []
        live.require(hero == expected, f"Player submission at {t}: {hero}")
        if hero:
            check_player_source(scene, vram, hero[0][2])
            selected.add(redirect.HERO)
    entries = display.unpack(oam)
    points = display.oam_points([e for e in entries if owners.get(e.slot) in selected], vram)
    if player:
        hidden = Counter()
        for actor in selected:
            layer = display.oam_points([e for e in entries if owners.get(e.slot) == actor], vram)
            for p in layer:
                winner = owners[points[p][0].slot]
                if actor != winner:
                    hidden[actor, winner] += 1
        expected = Counter()
        expected[SHOT, redirect.HERO] = {146: 1, 147: 8, 148: 8, 149: 10}.get(t, int(150 <= t < 180))
        expected[SHOT, 0x1898] = 76 if 149 <= t < 180 else 0
        expected[redirect.HERO, 0x1898] = 8 if t == 149 else 0
        live.require(hidden == +expected, f"Changed OAM ownership at {t}: {hidden}")
    labels = {SHOT: "shot", redirect.HERO: "hero", 0x1898: "effect"}
    return resolve_pixels(scene, n, dma, vram, entries, points, colors, owners, labels)


def resolve_pixels(scene, n, dma, vram, entries, points, colors, owners, labels, high_maps=None):
    """Verify the native OBJ result, including overlap and both BG priority bits."""
    from collections import Counter
    from PIL import Image

    all_obj = display.oam_points(entries, vram, points)
    fx, fy, h, v = scene.scrolls(dma)
    page = display.high_page(vram)
    for line in {y for _, y in points}:
        a, b = display.row_budget(entries, line)
        live.require(a <= 32 and b <= 34, f"Excess OAM on {n}, line {line}")
    with Image.open(scene.folder/f"native-{n}.png") as image:
        frame = image.convert("RGB")
    pixels = bytearray(256*224)
    counts = Counter()
    for (x, y), (own, color) in points.items():
        pixels[y*256+x] = color
        obj, index = all_obj[x,y]
        kind = {}
        indices = {f"OBJ{obj.priority}": index}
        _, attr = display.descriptor(vram, 1, fx+x, fy+y+1)
        if i := display.lookup(vram, attr, fx+x, fy+y+1):
            kind[1] = bool(attr & 8192)
            indices["BG1H" if kind[1] else "BG1L"] = i
        if i := page.get(((x+h)&255, (y+v+1)&255)):
            kind[2] = True
            indices["BG2H"] = i
        # Keep the chosen objects separate from the full OAM winner.
        # The two high masks apply only after selecting the first opaque OBJ.
        if high_maps is not None and own.priority < 3:
            high_maps[0][y*256+x] = indices.get("BG2H", 0)
            high_maps[1][y*256+x] = indices.get("BG1H", 0)
        winner = display.mode1_winner(9, obj, kind)
        observed = display.rgb5(frame.getpixel((x,y)))
        live.require(observed == display.palette(colors, indices[winner]), f"Color mismatch at {n} ({x},{y})")
        counts[("other" if obj.slot != own.slot else labels[owners[obj.slot]])
               if winner.startswith("OBJ") else winner] += 1
    return pixels, counts, colors


def projectile_windows(scene, shots):
    """Digest only the two submitted objects. Check all occluders against the actual pixels separately."""
    from collections import Counter

    live.require(len(shots) == (live.LAST-live.FIRST+1)*512, "Incomplete projectile history")
    cpu = redirect.prepare(scene)
    cpu.put(SHOT+18, 4)
    probe = redirect.Observe(cpu)
    for t in range(1, 150):
        probe.step(t, 49, 185)
        if t < 93:
            continue
        slot = (ROOT+t-live.FIRST)*512 + SHOT-0x1318
        row = shots[slot:slot+64]
        if t == 93:
            live.require((display.word(row, 0), display.word(row, 10), row[18]) == (0, 0x022C, 4),
                         "Different Cap predecessor")
            continue
        for i in (0, 1, 4, 5, 6, 7, 8, 9, 10, 11, 17, 18):
            live.require(row[i] == cpu.byte(SHOT+i), f"Different shot field +{i} at {t}")
        if t > 94:
            live.require(row[26:30] == bytes(cpu.byte(SHOT+i) for i in range(26, 30)), f"Velocity at {t}")
    total = Counter()
    windows = []
    for first, last in ((96, 133), (134, 148), (149, 149), (150, 179), (180, 200)):
        digest = sha256()
        for t in range(first, last+1):
            pixels, counts, palette = impact_frame(scene, shots, t)
            total.update(counts)
            digest.update(pixels)
            bank = tuple(sha256(palette[2*i+2:2*i+32]).hexdigest().upper() for i in (192, 160))
            if t == 96:
                colors = bank
            live.require(bank == colors, f"Color change at {t}")
        windows.append(dict(first=first, last=last, indices=digest.hexdigest().upper()))
    live.require(total == Counter(shot=12418, effect=14196, other=2729, BG1H=607), f"Changed composition: {total}")
    return dict(missile=colors[0], impact=colors[1], windows=windows)


def check_player_source(scene, vram, pose):
    """Recompute the transfer from the private X3 cartridge and compare live VRAM."""
    def read(a, n):
        return display.asm.read(scene.image, a, n)

    def word(a, n=2):
        return int.from_bytes(read(a, n), "little")

    table = 0x050000 + word(0x06B268)
    row = table + word(table+2*pose)
    for _ in range(3):
        dest = word(row+4)
        start = (dest & 0x7FFF)*2
        data = read(word(row+1, 3), word(row, 1)*16)
        live.require(vram[start:start+len(data)] == data, f"Player pose {pose} has a different tile transfer")
        if dest & 0x8000:
            return
        row += 6
    raise AssertionError(f"Incomplete transfer for pose {pose}")


def contact_layers(scene, frames=None):
    """Project all ordinary armor lists onto the verified tile transfers."""
    from dataclasses import replace

    groups = (0, 0x18, 0x5D, 0x5F, 0x5E)
    layers = []
    if frames is None:
        frames = [(ROOT+t+1, t == 179) for t in (149, 150, 179)]
    for n, flash in frames:
        command, _ = scene.active(n)
        vram = scene.vram(n)
        actor, = (a for a in command.actors if a.owner == redirect.HERO)
        digest = sha256()
        for group in groups:
            pose = replace(actor, group=group, attr=0x62, x=32, y=32)
            probe = replace(command, actors=(pose,), camera=(0, 0), reserve=0)
            entries = [item.entry for item in probe.project(scene.image)]
            pixels = bytearray(64*64)
            for (x, y), (_, color) in display.oam_points(entries, vram).items():
                live.require(x < 64 and y < 64, f"Player group {group} exceeds the texture")
                index = color & 15
                if not flash:
                    index = {1: 13, 13: 1}.get(index, index)
                pixels[64*y+x] = index
            digest.update(pixels)
        layers.append(digest.hexdigest().upper())
    return layers


def contact_windows(scene, shots):
    """Compose only X, the missile and the burst, with the recorded physical OAM winners."""
    from collections import Counter

    total = Counter()
    windows = []
    for first, last in ((143, 148), (149, 149), (150, 178), (179, 179), (180, 180)):
        coverage, colors = sha256(), sha256()
        for t in range(first, last+1):
            pixels, counts, palette = impact_frame(scene, shots, t, player=True)
            total.update(counts)
            # Keep zero transparent. Bit 15 distinguishes opaque black.
            ink = bytearray(len(pixels)*2)
            for p, index in enumerate(pixels):
                if index:
                    ink[2*p:2*p+2] = (0x8000 | display.palette(palette, index)).to_bytes(2, "little")
            coverage.update(bytes(int(bool(i)) for i in pixels))
            colors.update(ink)
        windows.append(dict(first=first, last=last, coverage=coverage.hexdigest().upper(),
                            colors=colors.hexdigest().upper()))
    live.require(total == Counter(hero=19943, effect=6525, shot=3585, other=1746, BG1H=41),
                 f"Changed player composition: {total}")
    return dict(windows=windows, layers=contact_layers(scene))


def paired_projection(base, windows=projectile_windows):
    folder, raw, visits, pixels, _ = live.pairs(base, TRIAL)
    live.require(pixels == "a06060b63c4717d9cb6047af31636bec3e1d36b1add476bb6b1de4f8d895591f",
                 "Unexpected opening RGBA sequence")
    for name, expected in display.PRODUCTS.items():
        live.require(display.digest(folder/name) == expected, f"Changed {name}")
    shots = (folder/"projectiles.bin").read_bytes()
    live.require((base/live.MODES[1]/"projectiles.bin").read_bytes() == shots, "Projectile histories diverged")
    scene = display.Scene(folder, raw, visits, display.asm.load_game("X3"))
    return windows(scene, shots)


DEST = display.DEST.with_name("b195-kaiser-engine-missiles.json")
PLAYER_DEST = display.DEST.with_name("b195-kaiser-engine-player.json")


@unittest.skipUnless(BASE and ROM, "Requires both private missile runs and X3 USA")
class PhysicalImpact(unittest.TestCase):
    def test_player_submission_at_contact_and_during_the_freeze(self):
        self.assertEqual(paired_projection(Path(BASE), contact_windows),
                         json.loads(PLAYER_DEST.read_text(encoding="utf-8")))

    def test_missile_and_effect_through_the_release(self):
        self.assertEqual(paired_projection(Path(BASE)), json.loads(DEST.read_text(encoding="utf-8")))


if __name__ == "__main__":
    import sys

    if "--capture" in sys.argv:
        live.main(TRIAL)
    elif sys.argv[1:] == ["--write-player"]:
        PLAYER_DEST.write_text(json.dumps(paired_projection(Path(BASE), contact_windows), indent=2)+"\n",
                               encoding="utf-8")
    elif sys.argv[1:] == ["--write"]:
        DEST.write_text(json.dumps(paired_projection(Path(BASE)), indent=2)+"\n", encoding="utf-8")
    else:
        unittest.main()
