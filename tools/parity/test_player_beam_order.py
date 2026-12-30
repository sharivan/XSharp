"""USA player OBJ attributes from beam entry to idle, then victory to departure."""
import os
import unittest

from annotated_routines import load_game
from native_probe import M, X, Probe
import test_x1_spawn_delay as x1
import test_x2_spawn_dispatch as x2
import test_x3_stage05_teleport as x3


def first_game(stage):
    seed = x1._initialize(x1.foreground(load_game("X1"), stage), 0)
    p = Probe(seed.image, db=0x86)
    p._ram = seed._ram.copy()
    yield p
    for t in range(80):
        x1._one(p, t, actors=False)
        x1.select(p, 0)
        p.run(0x80DDF1, stop=x1.LIMITS, limit=10000)
        yield p
        if not p.byte(x1.P + 2):
            break


def second_game(stage):
    setup = x2.SpawnDispatch()
    setup.image = load_game("X2")
    p = setup.prepare(0, 0, 0, 0, 0)
    d = 0x09D8
    p.put(0x1FAD, stage)
    p.put(d + 5, 128, 2)
    p.put(d + 8, 480, 2)
    p.put(d + 0x64, 18)
    for t in range(1, 72):
        for address in (0xA1, 0xA2, 0xA4, 0x1F38):
            p.put(address, 0)
        p.db, p.d, p.p = 6, 0, M | X
        p.run(0xE52E, limit=700)
        if t == 61:
            # Supply the preceding floor result as in test_x2_spawn_dispatch.
            p.put(d + 43, 4)
            p.put(d + 8, 943, 2)
            p.put(d + 47, 0)
            p.put(d + 46, 0x33)
        p.run(0x089428, limit=16000)
        yield p
        if not p.byte(d + 2):
            break


def third_game(stage):
    p = x3.ready(x3.foreground(load_game("X3"), stage, stage))
    for _ in range(40):
        x3.step(p, held=0)
        yield p
        if not p.byte(0x09DA):
            break


class PlayerBeamOrder(unittest.TestCase):
    def check(self, game, stage, arrival, priority):
        if not os.environ.get("XSHARP_TEST_ROM_" + game):
            self.skipTest("Supply the " + game + " USA image")
        d = x1.P if game == "X1" else 0x09D8

        def observe(p):
            self.assertEqual(priority, p.byte(d + 0x11) & 0x30, (game, stage, p.word(d + 2)))
            if game != "X1":
                self.assertEqual(priority, p.byte(d + 0xA2) & 0x30)
            return p.word(d + 2), p.byte(d + 0x17) & 127

        incoming = []
        for p in arrival(stage):
            incoming.append(observe(p))
        self.assertIn((0x0222, 0x3C), incoming)
        self.assertIn((0x0422, 0x3D), incoming)
        self.assertEqual(0, incoming[-1][0])

        # Exercise the normal positive victory request from the final player
        # record above. Supply a supported, centered player and a fixed camera.
        if game == "X1":
            p.put(0x1F23, 1)
            p.put(d + 5, p.word(0x1E4D) + 128, 2)
        else:
            p.put(d + 0xA3, 0x9A)
            p.put(0x1E5D, p.word(d + 5) - 128, 2)
            p.put(0x1E60, p.word(d + 8) - 160, 2)
        outgoing = []
        for _ in range(490):
            p.put(d + 43, 4)
            if game == "X1":
                x1.select(p, d)
                p.run(0x818258, hooks={0x8087A2: lambda _: None}, limit=5000)
            else:
                p.d, p.db, p.p = 0, 6, M | X
                for address in (0x09D3, 0xE9, 0xEA, 0xA1, 0xA2, 0xA4, 0x1F38):
                    p.put(address, 0)
                p.run(0x089428 if game == "X2" else 0x048000, limit=16000)
            outgoing.append(observe(p))
            if p.byte(d + 2) == 0x18:
                break
        self.assertIn((0x0C1A, 0x3E), outgoing)
        self.assertGreater(outgoing.count((0x0E1A, 0x3C)), 10)
        self.assertEqual((0x18, 0x3C), outgoing[-1])

    def test_x1_normal_and_high(self):
        self.check("X1", 1, first_game, 0x30)
        self.check("X1", 2, first_game, 0x20)

    def test_x2_normal_and_high(self):
        self.check("X2", 1, second_game, 0x20)
        self.check("X2", 5, second_game, 0x30)

    def test_x3_catfish(self):
        self.check("X3", 5, third_game, 0x20)
