"""P02. US X3 inputs from the menu return to the first discarded post."""
from base64 import b64decode
import os
from pathlib import Path
import unittest

from native_x3_catfish_scenes import FROST, load_scene, word
from native_x3_catfish_scheduler import TaskProbe
from test_x3_main_input_work import sample
from x3_pause_work import pending_pause
from x3_task_work import CameraTrace, asm, cost, post, suspended_pause


ROOT = os.environ.get("XSHARP_TEST_X3_CAPTURES")


@unittest.skipUnless(ROOT and os.environ.get("XSHARP_TEST_ROM_X3"), "Requires US X3 and Frost Shield")
class LiveFrostDispatch(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")
        cls.scene = load_scene(ROOT, FROST)
        cls.folder = Path(ROOT) / FROST
        cls.initial = (cls.folder / "initial.bin").read_bytes()
        cls.bindings = cls.initial[0xFFC0:0xFFC6]

    def dispatch(self, n):
        cpu = TaskProbe(self.image, self.scene.sample(n - 1))
        start = cpu.admit(self.scene.pad(n), word(self.scene.sample(n), 0x02FD))
        cpu.run(start, stop=(0x9987,), limit=20000)
        cpu.trace = trace = CameraTrace(cpu)
        cpu.run(0x9987, stop=(0x9C54,), limit=45000)
        clocks = [cost(*op, pc) for op, pc in zip(trace.operations, trace[1:] + [cpu.pc])]
        return trace, clocks

    def test_only_the_return_and_first_active_admission_remap_the_pad(self):
        cpu = suspended_pause(self.folder, self.image)
        pads = [0] + [self.scene.pad(i) for i in range(1, 14)]
        mapped, seeds = [], []
        for row in pending_pause(cpu, pads, post):
            n = row["Sample"]
            entries = {op.bus for op, _ in cpu.trace.work()}
            if 0x009C45 in entries:
                self.assertIn(0x00E49E, entries)
                mapped.append(n)
            if 0x009C4D in entries:
                seeds.append(n)
            if n == self.initial[0x31]:
                self.assertIn(0x00CB35, entries)
            for offset in (0x0AF6, 0x0B36):
                self.assertEqual(int(n >= self.initial[0x31]), cpu.byte(offset))
            for offset in (0x0A0E, 0x0A10, 0x0A12, 0x09D6):
                self.assertEqual(word(self.scene.sample(n), offset), cpu.word(offset))
        self.assertEqual(([self.initial[0x31] + 1, 13], [13]), (mapped, seeds))

    def test_input_and_seed_at_actor_entry(self):
        buttons = self.scene.pad(self.initial[0x31] + 1)
        held, _, _, _, _ = sample(self.image, buttons, word(self.initial, 0xA0E),
                                  word(self.initial, 0x9D6), self.bindings)
        edges = clocks = 0
        extra = []
        for n in range(13, 734):
            prior = self.scene.sample(n - 1)
            current = self.scene.sample(n)
            held, previous, pressed, seed, work = sample(self.image, self.scene.pad(n), held,
                                                         word(prior, 0x9D6), self.bindings, gate=prior[0x1F24])
            self.assertEqual((held, previous, pressed), tuple(word(current, address)
                             for address in (0xA0E, 0xA10, 0xA12)), n)
            clocks += work
            edges += pressed != 0
            if seed != word(current, 0x9D6):
                extra.append(n)
        self.assertEqual((34, 2098110, [291, 721]), (edges, clocks, extra))

    def test_rebinding_precedes_both_fixed_records_even_on_repeated_images(self):
        for n, selections in ((79, 0), (80, 1), (81, 1), (89, 1), (105, 2), (733, 0)):
            with self.subTest(sample=n):
                trace, clocks = self.dispatch(n)
                self.assertEqual(selections, trace.count(0x04A675))
                self.assertEqual([0x0AE8, 0x0B28], [c["Page"] for _, _, c in trace.armor.calls])
                for start, end, call in trace.armor.calls:
                    self.assertEqual(selections, trace[:start].count(0x04A675))
                    self.assertEqual(int(not selections), b64decode(call["Before"])[1])
                    self.assertEqual(1, b64decode(call["After"])[1])
                    self.assertEqual(716 if selections else 544, sum(clocks[start:end]))

    def test_gun_reselection_and_firing_expiration_bypass_the_movement_rebind(self):
        for n, caller in ((176, 0x0482F4), (186, 0x04A61F), (563, 0x0482F4),
                          (573, 0x04A4C2), (583, 0x04A4C2), (599, 0x04A61F)):
            with self.subTest(sample=n):
                trace, clocks = self.dispatch(n)
                pos = trace.index(caller)
                self.assertEqual([0x04B8F4, 0x04B8F6, 0x04B967], trace[pos + 1:pos + 4])
                reset = caller == 0x0482F4
                self.assertEqual(int(reset), trace.count(0x04A675))
                for start, end, call in trace.armor.calls:
                    self.assertEqual(int(not reset), b64decode(call["Before"])[1])
                    self.assertEqual(716 if reset else 544, sum(clocks[start:end]))

    def test_fixed_records_still_copy_the_pose_during_health_recovery(self):
        for n in range(349, 359):
            with self.subTest(sample=n):
                trace, clocks = self.dispatch(n)
                self.assertNotIn(0x04A675, trace)
                self.assertEqual([0x0AE8, 0x0B28], [c["Page"] for _, _, c in trace.armor.calls])
                for start, end, call in trace.armor.calls:
                    page = call["Page"]
                    before = b64decode(call["Before"])
                    after = b64decode(call["After"])
                    self.assertEqual(before, self.scene.sample(n - 1)[page:page + 32])
                    self.assertEqual(after, self.scene.sample(n)[page:page + 32])
                    # The pickup follows X's last move. On the next
                    # visit the same pose is copied at the held X.
                    self.assertEqual(3 if n == 349 else 0, word(after, 5) - word(before, 5))
                    self.assertEqual(before[:5] + before[7:], after[:5] + after[7:])
                    self.assertEqual(544, sum(clocks[start:end]))

    def test_shared_fragment_count_at_each_entry_and_recovery_switch(self):
        for n, ice, shells, count, retired, clocks in (
            (291, 0, 0, [], 0, 0), (292, 4, 4, [4] * 8, 0, 5208),
            (348, 4, 4, [4] * 8, 0, 5600), (349, 4, 0, [4] * 4, 0, 2800),
            (351, 4, 0, [4, 4, 3, 3], 1, 2810),
            (358, 3, 4, [3, 3, 3, 2, 2, 2, 2], 1, 4910),
            (359, 2, 4, [2] * 6, 1, 4170), (362, 2, 3, [2, 1, 1, 1, 1], 1, 3510),
            (370, 1, 3, [1, 0, 0, 0], 1, 2810), (375, 0, 3, [0] * 3, 3, 2010),
            (721, 0, 0, [], 0, 0), (733, 4, 4, [4] * 8, 0, 5208)
        ):
            with self.subTest(sample=n):
                trace, ticks = self.dispatch(n)
                calls = trace.fragments.calls
                self.assertEqual([True] * ice + [False] * shells, [c["Entry"]["Checked"] for _, c in calls])
                self.assertEqual(count, [c["Before"]["Count"] for _, c in calls])
                self.assertEqual(retired, sum(not c["Moves"] for _, c in calls))
                self.assertEqual(clocks, sum(sum(ticks[a:b]) for spans, _ in calls for a, b in spans))
                for _, call in calls:
                    self.assertEqual(word(self.initial, call["Entry"]["Page"] + 12), call["Before"]["Limit"])

    def test_camera_and_vehicle_straddle_the_pickup(self):
        for n, before, after, contact in (
            (348, True, True, 2), (349, True, False, None),
            (350, False, False, None), (357, False, False, None),
            (358, False, True, 0), (359, True, True, 1), (733, True, True, 3),
        ):
            with self.subTest(sample=n):
                trace, ticks = self.dispatch(n)
                actors = trace.project_actors(ticks)
                sweep = actors.get("Restricted") or actors["CameraVisit"]["Sweep"]
                visits = trace.sweep_services.calls
                costs = [(name, sum(ticks[a:a + len(path)])) for a, path, _, name, _ in visits]
                self.assertEqual([("Vehicle", 96)] * before + [("Anchor", 148)] * after, costs)
                self.assertEqual(contact, sweep.get("PlayerPost", {}).get("Contact"))
                if contact is not None:
                    self.assertEqual(0x09D8, sweep["Terrain"]["Contacts"][contact]["Page"])
                    self.assertEqual(468, sweep["Environment"]["Other"] - sweep["PlayerPost"]["Other"])

    def test_charge_companion_reads_the_retained_selection_once(self):
        self.assertEqual(0, self.initial[0x0B48])
        self.assertEqual(16, self.initial[0x0B67])
        for n, counter, previous, value, clocks in (
            (683, 20, 16, 20, 2818), (684, 21, 14, 20, 1216),
            (685, 22, 14, 21, 1216), (733, 70, 14, 69, 1216),
        ):
            with self.subTest(sample=n):
                trace, ticks = self.dispatch(n)
                sweep = trace.project_actors(ticks)["CameraVisit"]["Sweep"]
                call, = sweep["Particles"]["Calls"]
                self.assertEqual(clocks, sweep["Armor"]["Other"] - sweep["Particles"]["Other"])
                entry = call["Entry"]
                self.assertEqual((0x0B48, counter, 4, 14, n == 683),
                                 (entry["Page"], entry["Counter"], entry["Phase"], entry["Selection"],
                                  entry["Initializing"]))
                self.assertEqual(previous, b64decode(call["Before"])[31])
                self.assertEqual(bytes([value, 14]), b64decode(call["After"])[30:32])
                self.assertEqual(self.scene.sample(n)[0x0B48:0x0B68], b64decode(call["After"]))

    def sweep(self, n):
        trace, ticks = self.dispatch(n)
        actors = trace.project_actors(ticks)
        return actors.get("Restricted") or actors["CameraVisit"]["Sweep"]

    def test_platform_precedes_contact_while_palettes_follow_it(self):
        for n, provisional, corrected, flags in ((104, 1168, 1167, 4), (498, 1152, 1154, 8),
                                                 (509, 1168, 1167, 4)):
            with self.subTest(sample=n):
                sweep = self.sweep(n)
                platform, first, second = sweep["Environment"]["Calls"]
                self.assertEqual((0x0D18, 0x1818, 0x1838), (platform["Page"], first["Page"], second["Page"]))
                self.assertEqual((provisional, corrected, corrected), (platform["Y"], first["Y"], second["Y"]))
                post = sweep["Terrain"]["Contacts"][sweep["PlayerPost"]["Contact"]]
                self.assertEqual((corrected, flags), (post["Y"], post["Flags"]))
                entry = self.sweep(n + 1)["Prepass"]["Entry"]
                self.assertEqual((corrected, flags, 0x3B, 64),
                                 (entry["Y"], entry["Contact2B"], entry["Kind2E"], entry["Gravity1E"]))

    def test_recovery_holds_platform_and_outgoing_charge_but_not_palette_programs(self):
        for n, hp, lock, action, pieces in ((349, 19, 0, 0x14, 4), (350, 19, 1, 0x18, 4),
                                            (353, 0x94, 1, 0x18, 3), (357, 0x95, 1, 0x18, 3),
                                            (358, 21, 1, 0x18, 3), (359, 21, 0, 0x20, 2)):
            with self.subTest(sample=n):
                sweep = self.sweep(n)
                calls = sweep["Environment"]["Calls"]
                self.assertEqual([0x0D18] * (n >= 358) + [0x1818, 0x1838], [c["Page"] for c in calls])
                for call in calls:
                    self.assertEqual(hp, call["Health"])
                guards = sweep["Shoulders"]["Entry"]
                self.assertEqual((lock, pieces), (guards["Lock6E"], guards["LockAA"]))
                self.assertEqual((action, lock), (sweep["Tail"]["Entry"]["Action"], sweep["Tail"]["Entry"]["Inhibit"]))

    def test_weapon_switch_and_turn_take_effect_at_different_points(self):
        for n, outgoing, weapon, selector, attributes, after, clocks in (
            (13, 0, 0, True, 0x62, 0x62, 1186), (14, 0, 0, True, 0x62, 0x62, 1186),
            (90, 0, 16, False, 2, 0x62, 530), (112, 16, 14, False, 2, 0x62, 438),
            (308, 14, 14, True, 0x62, 0x22, 770), (309, 14, 14, True, 0x22, 0x22, 770),
        ):
            with self.subTest(sample=n):
                sweep = self.sweep(n)
                guard = sweep["Shoulders"]
                tail = sweep["Tail"]
                self.assertEqual(outgoing, self.scene.sample(n - 1)[0xA0B])
                self.assertEqual(weapon, guard["Entry"]["Weapon"])
                self.assertEqual(selector, guard["Selector"])
                self.assertEqual(int(n == 13), guard["Entry"]["Gate1F71"])
                self.assertEqual((attributes, after), (tail["Entry"]["Flags11"], tail["After"]["Flags11"]))
                self.assertEqual(clocks, sweep["Prepass"]["Other"] - guard["Other"])


if __name__ == "__main__":
    unittest.main()
