"""X2 USA. Compare the moving Serges body, platform, shield and eight projectile slots."""

import hashlib
import os
from pathlib import Path
import struct
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from test_x2_bank04_hunters import COMMANDS, close
from test_x2_bank29_serges import BODY, PLATFORM, SHIELD, SLOTS, Sine, SynchronousMath, prepare


def signed(n):
    return (n ^ 32768) - 32768


def observe(p):
    def position(slot):
        return p.word(slot + 5) * 256 + p.byte(slot + 4), p.word(slot + 8) * 256 + p.byte(slot + 7)

    def speed(slot):
        return signed(p.word(slot + 26)), signed(p.word(slot + 28))

    def animation(slot):
        return p.byte(slot + 23) & 127, p.byte(slot + 19), p.byte(slot + 15)

    group = p.byte(BODY + 22)
    # During group $97, projection replaces the ordinary animation.
    pose = (-1, -1, -1) if group == 0x97 else animation(BODY)
    fields = [p.byte(BODY + 1), p.byte(BODY + 2), p.byte(BODY + 3), *position(BODY), *speed(BODY),
              p.word(BODY + 30), group, *pose, p.byte(BODY + 39) & 127, p.byte(BODY + 40),
              p.byte(BODY + 43) & 4, p.byte(BODY + 51), p.byte(BODY + 52) & 64,
              p.byte(BODY + 58), p.word(BODY + 59)]
    for part in (PLATFORM, SHIELD):
        fields.extend((p.word(part + 5), p.word(part + 8), *animation(part)))
    fields.append(p.byte(SHIELD + 51))
    for slot in SLOTS:
        if not p.byte(slot):
            fields.extend([0] * 10)
        elif not p.byte(slot + 1):
            # On allocation, stale speed and animation are not initialized yet.
            fields.extend([p.byte(slot + 10), 0, *position(slot), 0, 0, 0, 0, 0, 0])
        else:
            fields.extend([p.byte(slot + 10), p.byte(slot + 1), *position(slot), *speed(slot),
                           *animation(slot), p.byte(slot + 40)])
    return struct.pack("<110i", *fields)


def trace(image, count, phase, seen, fire):
    p = prepare(image)
    p.put(0x09CC, phase)
    if not seen:
        p.put(0x1FD7, 1)
    math = SynchronousMath(p.image, Sine())
    stream = hashlib.sha256()
    for t in range(1, count + 1):
        p.put(0xA4, 0)
        p.put(0x1F38, 0)
        p.put(0x0A13, 64 if fire and t in (198, 202, 271) else 0)
        with math.attach(p):
            p.run(0xCE8C, stop={0xCEEE}, hooks={0x089428: lambda cpu: None, **COMMANDS}, limit=14000)
            if p.pc != 0xCEEE:
                raise AssertionError("Missing end of the actor scan")
        p.run(0xCEEE, stop={0xCEF1}, hooks=COMMANDS, limit=14000)
        if p.byte(0x1F3F) & 128:
            close(p)
        stream.update(observe(p))
    return stream.hexdigest().upper()


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2SergesRoaming(unittest.TestCase):
    def test_entrance_spin_projectile_reuse_and_shield(self):
        image = load_game("X2")
        for count, phase, seen, fire, expected in (
            (475, 0, True, False, "B4A9000E599680282E70F392BE66028B31C411C9528B4E20428650E86EB1C766"),
            (295, 1, True, False, "243F545D469E9C1ADB0930029E7A1FED9319BD9D0DBF1B865077863AD74415FC"),
            (205, 0, False, False, "F890F46DE24C426D4FFE044F4384BBEDD64F78DE2FF33977FE91247EE9D7DB53"),
            (320, 0, True, True, "E239A2B74159EF315E09274750EF4877CA55D124D14704E09F0C4423C6F2D4E7"),
        ):
            with self.subTest(visits=count, phase=phase, seen=seen, fire=fire):
                self.assertEqual(expected, trace(image, count, phase, seen, fire))


if __name__ == "__main__":
    unittest.main()
