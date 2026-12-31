"""B195. X3 lethal contact retains movement registers while X stays still."""
from hashlib import sha256
import json
from pathlib import Path
from struct import pack
import unittest

from native_x3_catfish_scheduler import WAIT
import test_x3_frost_player_recoil as frost
import test_x3_kaiser_engine_shots as shots

DEST = shots.DEST.with_name("b195-kaiser-engine-death.json")
HERO = shots.redirect.HERO


def trajectories():
    """Project only post-scheduler 8.8 positions and speeds through contact or evasion."""
    scene = shots.redirect.evidence(Path(shots.ROOM))
    routes = []
    for shift, edge, end, expected in ((49, 185, 149, (468269, 672868, 0, 45)),
                                       (0, 185, 174, (464509, 686662, -256, 0)),
                                       (20, 205, 190, (468269, 677860, 0, 768))):
        p = shots.redirect.prepare(scene)
        observer = shots.redirect.Observe(p)
        checksum = sha256()
        for t in range(1, end+1):
            observer.step(t, shift, edge)
            state = shots.motion(p, HERO)
            checksum.update(pack("<iiii", *state))
            hp = 0x80 if t == end and shift != 20 else 3
            shots.live.require(p.byte(HERO+39) == hp, f"Contact changed at advance {shift}, t{t}")
        shots.live.require(state == expected, f"Different endpoint at advance {shift}")
        routes.append(dict(shift=shift, end=end, digest=checksum.hexdigest()))
    return routes


@unittest.skipUnless(shots.ROOM and shots.ROM, "Requires the private opening pair and X3 USA")
class Routes(unittest.TestCase):
    def test_wall_and_air_and_evasion(self):
        self.assertEqual(trajectories(), json.loads(DEST.read_text(encoding="utf-8")))

    def test_both_displays_keep_the_impact_speed_through_the_death_hold(self):
        for mode in shots.live.MODES:
            raw = (Path(shots.ROOM)/mode/"low.bin").read_bytes()
            for t in range(148, 195):
                low = shots.live.state(raw, shots.ROOT+t)[0]

                def field(offset, size=1, signed=False):
                    return shots.live.read(low, HERO+offset, size, signed=signed)

                position = field(5, 2)*256+field(4), field(8, 2)*256+field(7)
                speed = field(26, 2, True), -field(28, 2, True)
                with self.subTest(mode=mode, t=t):
                    self.assertEqual(position, (468269, 672823 if t == 148 else 672868))
                    self.assertEqual(speed, (0, -19 if t == 148 else 45))
                    self.assertEqual(field(39), 3 if t == 148 else 0)
                    self.assertEqual(field(2, 2), 0x0206 if t < 150 else 0x020C if t < 180 else 0x040C)
                    self.assertEqual(field(23) & 127, 34 if t < 150 else 51)
                    self.assertEqual(field(17) & 2, 2 if t < 179 else 0)


@unittest.skipUnless(frost.ROOT and shots.ROM, "Requires the private Frost Shield run and X3 USA")
class OtherContacts(unittest.TestCase):
    def test_p04_body_and_projectile_with_only_initial_hp_changed(self):
        image = frost.asm.load_game("X3")
        scene = frost.load_scene(frost.ROOT, frost.FROST)
        schedule = frost.vectors(frost.FROST)
        for t, source, kind, _, damage, action, _ in frost.HITS:
            expected = (492519, 287562, 0, -595) if kind == 6 else (488941, 285498, 0, 192)
            self.assertFalse(any(i in schedule for i in range(t, t+46)))
            for hp in (damage+1, damage, 1):
                with self.subTest(t=t, hp=hp):
                    p = frost.RecoilProbe(image, scene.sample(t-1))
                    p.put(0x09FF, hp)
                    pc = p.admit(scene.pad(t), frost.word(scene.sample(t), 0x02FD))
                    p.step(pc, None)
                    self.assertIn((0x04CD74, source, 0x0A08, 0, 1, 8, 16), p.events)
                    self.assertEqual(shots.motion(p, HERO), expected)
                    self.assertEqual(p.word(HERO+2), action)
                    self.assertEqual(p.byte(0x09FF), max(hp-damage, 0))
                    self.assertEqual(p.byte(0x0A7B), 0x8C if hp <= damage else 0x8E)
                    self.assertEqual(0x04CE17 in p.trace, hp <= damage)
                    for j in range(1, 46):
                        pc = p.admit(scene.pad(t+j), WAIT)
                        p.step(pc, None)
                        if hp > damage:
                            self.assertEqual(p.word(HERO+2), 0x020E)
                            self.assertEqual(shots.motion(p, HERO)[2:], (-138, -512))
                            break
                        self.assertEqual(p.byte(0x09FF), 0)
                        self.assertEqual(shots.motion(p, HERO), expected)
                        self.assertEqual(p.byte(HERO+23) & 127, 51)
                        self.assertEqual(p.byte(HERO+17) & 2, 2 if j < 30 else 0)
                        self.assertEqual(p.word(HERO+2), 0x020C if j <= 30 else 0x040C)


if __name__ == "__main__":
    import sys

    if sys.argv[1:] == ["--write"]:
        DEST.write_text(json.dumps(trajectories(), indent=2)+"\n", encoding="utf-8")
    else:
        unittest.main()
