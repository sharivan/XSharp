"""X2 $58 falls and its two independently allocated $10 effects."""
import unittest

from movie_scene_actors import ActorComparison
from test_movie_scene_actors import managed


class TubamailComparisonTests(unittest.TestCase):
    def setUp(self):
        self.ram = bytearray(8192)
        self.ram[0x0D18:0x0D1B] = bytes((1, 6, 2))
        self.ram[0x0D22] = 0x58
        self.ram[0x0D4C] = 20
        self.body = managed("XSharp.Enemies.X2.Tubamail", velocity=[0, 0],
            nativeActor=dict(pool="enemy", dispatch=0x58, ownedSlots=[0x0D18], facingRight=False,
                             controller=dict(routine=6, step=2, remaining=20)))
        self.actors = {"body": self.body}
        for index, kind in enumerate(("TubamailLaunch", "CannonDriverAmbient")):
            address = 0x1818 + index * 32
            row = memoryview(self.ram)[address:address+32]
            row[:3] = bytes((1, 1, 22 if index == 0 else 16))
            row[10] = 0x10
            row[19] = 2 if index == 0 else 6
            row[23] = 5 if index == 0 else 3
            row[14] = 128 * index
            self.actors[kind] = managed("XSharp.Enemies.X2." + kind, address,
                visible=bool(index), velocity=[0, 0],
                nativeActor=dict(pool="effect", dispatch=0x10, facingRight=False,
                    controller=dict(state=row[2], subtype=0x25 if index == 0 else 0x14,
                                    animationRemaining=row[19], animationFlags=0,
                                    animationFrame=row[23], animationScript=0)))

    def compare(self):
        audit = ActorComparison('x2')
        audit.observe(0, self.actors, self.ram)
        return audit.report()['pools']

    def test_falling_clock_and_smoke_velocity_are_independent(self):
        result = self.compare()
        self.assertEqual(result["enemy"]["metrics"]["fallRemaining"]["equal"], 1)
        self.assertEqual(result["effect"]["matchedHidden"], 1)
        self.assertEqual(result["effect"]["metrics"]["velocity"]["equal"], 1)
        self.assertEqual(result["effect"]["metrics"]["animationFrame"]["equal"], 2)
        self.ram[0x0D4C] -= 1
        self.ram[0x1818 + 23] += 1
        self.ram[0x1838 + 26] += 1
        result = self.compare()
        self.assertEqual(result["enemy"]["metrics"]["fallRemaining"]["different"], 1)
        self.assertEqual(result["effect"]["metrics"]["velocity"]["different"], 1)
        self.assertEqual(result["effect"]["metrics"]["animationFrame"]["different"], 1)
        self.assertEqual(result["effect"]["metrics"]["animationFrame"]["equal"], 1)

    def test_earlier_traces_keep_the_body_position_only_and_do_not_identify_generic_smoke(self):
        self.body["nativeActor"]["controller"] = None
        self.actors["CannonDriverAmbient"]["nativeActor"] = None
        result = self.compare()
        self.assertEqual(list(result["enemy"]["metrics"]), ["position"])
        self.assertEqual(result["effect"]["unmappedSelector"], 1)
        self.assertEqual(result["effect"]["matched"], 1)
