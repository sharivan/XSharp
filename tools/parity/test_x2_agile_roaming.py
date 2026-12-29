"""Roaming Agile. Digest selected body and blade fields after every original update."""

import hashlib
import os
from pathlib import Path
import struct
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from test_x2_bank04_hunters import BODY, active, close, fire, room, tick
from test_x2_bank04_agile import PROJECTILE, ready, visit


def signed(value):
    return value if value < 0x8000 else value - 65536


def sample(p):
    # Body phase and substeps, 16.8 position, velocity, health, animation,
    # wait timer, previous contact flags, facing and resistance.
    b = BODY
    return (p.byte(b + 1), p.byte(b + 2), p.byte(b + 3), p.word(b + 5) * 256 + p.byte(b + 4),
            p.word(b + 8) * 256 + p.byte(b + 7), signed(p.word(b + 26)), signed(p.word(b + 28)),
            p.byte(b + 39) & 127, p.byte(b + 23) & 127, p.byte(b + 19), p.byte(b + 15),
            p.byte(b + 51), p.byte(b + 43), p.byte(b + 52) >> 6 & 1, p.byte(b + 40))


def sword(p):
    # Status, setup, motion step, position, speed, animation and contact shape.
    h = PROJECTILE
    if not p.byte(h):
        return (0,) * 10
    return (p.byte(h), p.byte(h + 1), p.byte(h + 2), p.word(h + 5), p.word(h + 8),
            signed(p.word(h + 26)), p.byte(h + 23) & 127, p.byte(h + 19), p.byte(h + 15), p.word(h + 32))


def arrivals(image, stage, seen):
    p = room(image, stage, seen=seen)
    for t in range(220):
        if t == 1:
            p.put(0x40, 0)
        tick(p, t)
        if p.byte(0x1F3F) & 128:
            close(p)
        if t >= 2:
            yield sample(p)
        if p.byte(BODY + 1) == 2:
            return
    raise AssertionError("Missing battle release")


def fight(initial, seed, dx, dy, facing, count):
    p = ready(initial, seed, dx=dx, dy=dy, facing=facing)
    for t in range(count):
        visit(p, t)
        yield (*sample(p), *sword(p))


def retreat(image, stage, raised):
    p = active(image, stage)
    fire(p, raised=raised)
    for t in range(105):
        tick(p, t)
        if p.byte(0x1F3F) & 128:
            close(p)
        yield sample(p)
        if p.byte(BODY + 2) == 10:
            return
    raise AssertionError("Missing departure")


def digest(rows):
    values = bytearray()
    for row in rows:
        values.extend(struct.pack('<%di' % len(row), *row))
    return hashlib.sha256(values).hexdigest().upper()


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2AgileRoaming(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def test_landing_history_message_and_health_fill(self):
        for stage, seen, expected in (
            (1, False, "01AA54858D4AEC4BDD7DBA7633E34C3CBD6024CE838321C85BCEEA23C1C24635"),
            (5, False, "B0D82831E516DF75DC1A562B1D9AD80E047ECFE1967002463AFF5627C72E9D9A"),
            (1, True, "476CA53F8E3FF6FE1FCE911C3B47475373360DF857ADECF6B06C0B7DB37F1991"),
        ):
            with self.subTest(stage=stage, seen=seen):
                self.assertEqual(expected, digest(arrivals(self.image, stage, seen)))

    def test_dash_both_blades_idle_and_turn(self):
        p = active(self.image)
        for seed, dx, dy, facing, visits, expected in (
            (1, -160, 0, 0, 40, "69E01D0C0EAA2B38ECE698C90E8E1565B004BA3532FDC44E01981B4472751B39"),
            (1, 32, 0, 64, 5, "9DE475FAA279964124466F61A60D76598F9C27377C2489AFF8F0F17C9000112E"),
            (6, -160, 0, 0, 93, "6D8304B6E847688E99AECE3E2B09C97D9F644CF2CC5CF07609EF1EF093B57ACC"),
            (0, -160, -32, 0, 93, "26876BE99496D9C6A047294D711B9F0DC4B6652C00397DD48DB836C66FE4280E"),
            (0, -160, 0, 0, 66, "AD8DEC5F9A37933460831C6BCAEADC34E5A1DAEB0B3BB4A938CEC7DF42C7BE98"),
            (3, 32, 0, 0, 2, "CAE34642D27C103886CC18C685C8DF8A463262CBA31B5B00AEBB3787D9DDCDB6"),
        ):
            with self.subTest(seed=seed, dx=dx, dy=dy, facing=facing, visits=visits):
                self.assertEqual(expected, digest(fight(p, seed, dx, dy, facing, visits)))

    def test_ground_and_unsupported_departures(self):
        for stage, raised, expected in (
            (1, 0, "4B7E8E9A587CB940181325EEFF1DC594CF0663B4C84B6EAE9648A1B19C3E6507"),
            (5, 40, "A929861AE2E0B3E3E49582B45B73EA244C4ABB9E11F720A1968F6D11BD3B3169"),
        ):
            with self.subTest(stage=stage, raised=raised):
                self.assertEqual(expected, digest(retreat(self.image, stage, raised)))


if __name__ == "__main__":
    unittest.main()
