import unittest
from pathlib import Path

import capture_native_sound_calls as probe


class NativeSoundCaptureTests(unittest.TestCase):
    def test_lua_has_only_two_queue_callbacks_and_no_game_or_input_writes(self):
        source = probe.lua(next(iter(probe.PROFILES.values())), Path("C:/Research/output"), 300)
        self.assertEqual(2, source.count("event.on_bus_exec("))
        for forbidden in ("memory.write", "joypad.set", "on_bus_exec_any", "savestate.load", "scene.bin"):
            self.assertNotIn(forbidden, source)
        self.assertIn("for frame=1,300", source)
        self.assertIn("dp_0b", source)

    def test_lua_long_string_path_delimiters_are_rejected(self):
        with self.assertRaises(ValueError):
            probe.lua(next(iter(probe.PROFILES.values())), Path("C:/bad]]path"), 10)

    def test_jsl_candidate_validation_accepts_rom_mirrors_but_rejects_other_calls_and_ram(self):
        payload = bytearray(32768); payload[:4] = bytes.fromhex("22CD8880")
        self.assertTrue(probe.valid_jsl(payload, 0x808000, 0x8088CD))
        self.assertTrue(probe.valid_jsl(payload, 0x008000, 0x0088CD))
        self.assertFalse(probe.valid_jsl(payload, 0x7E8000, 0x8088CD))
        self.assertFalse(probe.valid_jsl(payload, 0x808000, 0x8088A2))
        self.assertFalse(probe.valid_jsl(payload, 0x807FFF, 0x8088CD))
        payload[0] = 0x5C
        self.assertFalse(probe.valid_jsl(payload, 0x808000, 0x8088CD))


if __name__ == "__main__":
    unittest.main()
