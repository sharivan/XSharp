"""Check controller routing through the upper and lower Morph Moth paths."""
from pathlib import Path
import unittest

from lupa.lua54 import LuaError, LuaRuntime


SOURCE = Path(__file__).parents[1] / "MMX2_PararoidS38_Approach.lua"


class PararoidApproachTests(unittest.TestCase):
    def setUp(self):
        self.lua = LuaRuntime()
        self.lua.globals().approach = self.lua.execute(SOURCE.read_text(encoding="utf-8"))

    def test_second_encounter_uses_left_ladder_then_lower_corridor(self):
        self.lua.execute("""
local pad = approach.new(3)
assert(pad(1,4224,1695).Left)
assert(pad(2,3370,1710).Right)
assert(pad(3,3384,1710).Down)
assert(pad(4,3384,1855).Down)
assert(pad(5,3384,1864).Right)
-- Rising during a jump must not put the route back on the ladder.
assert(pad(6,3873,1840).Right)
assert(pad(7,3873,1967).Right)
assert(not pad(8,4070,1967).Right)
""")

    def test_first_encounter_stays_beneath_hanging_barrier(self):
        self.lua.execute("""
local pad = approach.new(1)
local p = pad(1,2784,431)
assert(p.Right and not p.B and not p.Down)
assert(not pad(2,2890,431).Right)
""")

    def test_rejects_an_unrelated_checkpoint(self):
        with self.assertRaisesRegex(LuaError, "Expected a Pararoid checkpoint"):
            self.lua.execute("approach.new(2)")


if __name__ == "__main__":
    unittest.main()
