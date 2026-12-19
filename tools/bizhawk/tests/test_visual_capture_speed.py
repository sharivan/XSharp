"""Visual Lua probes must not override the private launcher's normal speed."""
from pathlib import Path
import re
import unittest


ROOT = Path(__file__).parents[1]
VISUAL = re.compile(r"""client\s*\.\s*screenshot\w*\s*\(|['"](?:VRAM|CGRAM|OAM)['"]""", re.I)
SPEED = re.compile(r"client\s*\.\s*speedmode\s*\(([^)]*)\)", re.I)


def unsafe_speeds(source):
    code = re.sub(r"--[^\n]*", "", source)
    if not VISUAL.search(code):
        return []
    return [value for value in SPEED.findall(code) if value.strip() != "100"]


class VisualCaptureSpeedTests(unittest.TestCase):
    def test_visual_scripts_never_switch_to_fast_forward(self):
        for path in sorted(ROOT.glob("*.lua")):
            with self.subTest(script=path.name):
                self.assertEqual(unsafe_speeds(path.read_text(encoding="utf-8-sig")), [])

    def test_detects_late_acceleration_and_graphics_probes_without_png(self):
        self.assertEqual(unsafe_speeds('client.speedmode(100) client.screenshot("a.png") client.speedmode(800)'), ['800'])
        for domain in ('VRAM', 'CGRAM', 'OAM'):
            self.assertEqual(unsafe_speeds(f'client.speedmode(800) memory.read_u8(0, "{domain}")'), ['800'])
        self.assertEqual(unsafe_speeds('client.speedmode(800) memory.read_u8(0, "WRAM")'), [])


if __name__ == "__main__":
    unittest.main()
