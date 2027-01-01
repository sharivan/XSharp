"""X2 $1D and $05 projections, including hidden readers and ownership ambiguity."""

import copy
import struct
import unittest

from movie_scene_actors import ActorComparison


BODY = "XSharp.Engine.Entities.Weapons.X2PurpleBuster"
TRAIL = "XSharp.Engine.Entities.Effects.X2ArmTrailEffect"


def actor(kind, index, address, **details):
    return dict(type=kind, index=index, slot=0, ownedSlots=[address], visible=True,
                position=[95 << 16, (60 << 16) + 0x4000], velocity=[0, 0],
                state=dict(alive=True, spawning=False), nativeActor=dict(facingRight=True, **details))


class ArmShotTests(unittest.TestCase):
    def setUp(self):
        self.ram = bytearray(8192)
        self.actors = []
        for variant, address, index in ((0, 0x10D8, 41), (2, 0x1118, 81)):
            slot = self.record(address, 64, 29, 2, variant)
            slot[18] = 6 if variant else 4
            image = 1 if variant else 2
            script = 0xD0B4 if variant else 0xD0B9
            remaining = 16 if variant else 2
            flags = 128 if variant else 0
            slot[15], slot[19], slot[23] = flags, remaining, image
            struct.pack_into("<H", slot, 20, script)
            struct.pack_into("<hh", slot, 26, 512, -256)
            state = dict(routine=2, state=0, variant=variant, renderClass=slot[18], damageFlags=0,
                         animationRemaining=remaining, animationFlags=flags, animationFrame=image,
                         animationScript=script)
            if variant:
                struct.pack_into("<H", slot, 12, 0x10D8)
                struct.pack_into("<BBH", slot, 55, 60, 1, 0xB900)
                slot[61] = 16
                state.update(patternIndex=60, patternTimer=1, trailIndex=16)
            else:
                slot[60] = 132
            part = actor(BODY, index, address, dispatch=29, controller=state, poseIndex=132, coreIndex=41)
            if variant:
                part["nativeActor"]["launchCoreAddress"] = 0x10D8
            part["velocity"] = [2 << 16, 1 << 16]
            self.actors.append(part)
        reader = self.record(0xB88, 32, 5, 1, 0)
        struct.pack_into("<H", reader, 12, 0x1118)
        struct.pack_into("<H", reader, 26, 0xB900)
        reader[18], reader[23] = 6, 129
        trail = actor(TRAIL, 29, 0xB88, dispatch=5, ordinal=0, producer=81,
                      cursor=16, selector=6, submitted=True)
        trail["animation"] = dict(sequence="X2/ArmTrail", frame=1)
        self.actors.append(trail)

    def record(self, address, size, dispatch, routine, variant):
        slot = memoryview(self.ram)[address:address + size]
        slot[0], slot[1], slot[10], slot[11] = 1, routine, dispatch, variant
        slot[5], slot[7], slot[8] = 95, 64, 60
        slot[14], slot[17] = 129, 64
        return slot

    def report(self):
        audit = ActorComparison("x2")
        audit.observe(0, {str(i): a for i, a in enumerate(self.actors)}, self.ram)
        self.assertFalse(audit.report()["wholeSceneParity"])
        return audit.report()["pools"]

    def test_bodies_and_reader_project_their_separate_layouts(self):
        pools = self.report()
        body = pools["weapon"]["metrics"]
        trail = pools["pool0B48"]["metrics"]
        for key in ("velocity", "animationScript", "variant", "drawRequested", "damageFlags"):
            self.assertEqual(body[key]["equal"], 2)
        for key in ("pose", "core", "patternTimer", "trailIndex"):
            self.assertEqual(body[key]["equal"], 1)
        for key in ("satellite", "cursor", "ordinal", "image", "selector"):
            self.assertEqual(trail[key]["equal"], 1)
        self.assertNotIn("velocity", trail)
        for fields in (body, trail):
            for value in fields.values():
                self.assertEqual((value["unavailable"], value["different"]), (0, 0))

    def test_draining_satellite_keeps_the_launch_slot_without_a_live_core(self):
        self.ram[0x1118 + 1] = 10
        self.ram[0x10D8] = 0
        self.actors.pop(0)
        satellite = self.actors[0]["nativeActor"]
        satellite["controller"]["routine"] = 10
        satellite["coreIndex"] = None
        fields = self.report()["weapon"]["metrics"]
        self.assertEqual(1, fields["launchCoreAddress"]["equal"])
        self.assertNotIn("core", fields)
        self.assertEqual(1, fields["coreResident"]["equal"])
        satellite["coreIndex"] = 71
        self.assertEqual(1, self.report()["weapon"]["metrics"]["coreResident"]["different"])
        del satellite["coreIndex"]
        self.assertEqual(1, self.report()["weapon"]["metrics"]["coreResident"]["unavailable"])
        satellite["launchCoreAddress"] = 0x1158
        self.assertEqual(1, self.report()["weapon"]["metrics"]["launchCoreAddress"]["different"])
        del satellite["launchCoreAddress"]
        self.assertEqual(1, self.report()["weapon"]["metrics"]["launchCoreAddress"]["unavailable"])

    def test_retiring_satellite_still_checks_a_resident_core(self):
        self.ram[0x1118 + 1] = 10
        self.actors[1]["nativeActor"]["controller"]["routine"] = 10
        fields = self.report()["weapon"]["metrics"]
        self.assertEqual(1, fields["launchCoreAddress"]["equal"])
        self.assertEqual(1, fields["core"]["equal"])

    def test_launch_slot_does_not_replace_an_ambiguous_live_reference(self):
        self.actors[1]["nativeActor"]["coreIndex"] = None
        fields = self.report()["weapon"]["metrics"]
        self.assertEqual(1, fields["launchCoreAddress"]["equal"])
        self.assertEqual(1, fields["core"]["unavailable"])

    def test_hidden_reader_still_compares_cursor_selector_and_fraction(self):
        self.actors[2].update(visible=False, position=[95 << 16, (60 << 16) + 0x4001])
        self.actors[2]["nativeActor"].update(submitted=False, cursor=8, selector=2)
        self.ram[0xB88 + 14] = 0
        pool = self.report()["pool0B48"]
        self.assertEqual(pool["matchedHidden"], 1)
        self.assertEqual(pool["metrics"]["drawRequested"]["equal"], 1)
        for key in ("position", "cursor", "selector"):
            self.assertEqual(pool["metrics"][key]["different"], 1)

    def test_an_index_without_a_unique_link_cannot_confirm_ownership(self):
        for mode in ("missing", "wrong_kind", "duplicate", "wrong_variant"):
            with self.subTest(mode=mode):
                previous = copy.deepcopy(self.actors)
                if mode == "missing":
                    self.actors[1]["ownedSlots"] = []
                elif mode == "wrong_kind":
                    self.actors[1]["type"] = TRAIL
                elif mode == "duplicate":
                    self.actors.append(copy.deepcopy(self.actors[1]))
                else:
                    self.actors[1]["nativeActor"]["controller"]["variant"] = 0
                fields = self.report()["pool0B48"]["metrics"]
                self.assertEqual(fields["satellite"]["unavailable"], 1)
                self.actors = previous

    def test_neither_dispatch_nor_pool_can_be_inferred_from_the_other(self):
        self.actors[1]["nativeActor"]["dispatch"] = 3
        self.actors[2]["nativeActor"]["dispatch"] = True
        pools = self.report()
        for name in ("weapon", "pool0B48"):
            self.assertEqual(pools[name]["unmappedSelector"], 1)
