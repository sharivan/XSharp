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

    def test_direction_window_ages_on_the_exit_from_recovery(self):
        for n, window, mask, phase, tap, setup in (
            (80, 0, 1, 0, False, False), (81, 12, 1, 2, True, False), (92, 1, 1, 2, True, False),
            (93, 0, 1, 0, True, False), (94, 0, 1, 0, False, True), (350, 0, 1, 0, False, False),
            (358, 12, 2, 2, True, False), (359, 11, 2, 2, False, False), (360, 10, 2, 2, True, False),
        ):
            with self.subTest(sample=n):
                sweep = self.sweep(n)
                self.assertEqual((tap, setup), ("Taps" in sweep, "Prepare" in sweep["Action"]))
                state = self.scene.sample(n)
                self.assertEqual((window, mask, phase), (state[0xA29], state[0xA2B], state[0xA2C]))
                if tap:
                    after = sweep["Taps"]["After"]
                    self.assertEqual((window, mask, phase), (after["Window"], after["Mask"], after["Phase"]))

    def test_dust_precedes_spark_when_both_are_requested_in_one_dash(self):
        for n, start, logic, dust, spark, count in (
            (115, True, 128, 2, None, 1), (118, False, 131, None, 3, 1),
            (332, True, 89, None, None, 0), (335, False, 92, 10, 11, 1),
        ):
            with self.subTest(sample=n):
                sweep = self.sweep(n)
                dash = sweep["Action"]["Dash"]
                self.assertEqual((start, logic, dust, spark, count),
                                 (dash["Startup"], dash["Logic"], dash["FirstFree"],
                                  dash.get("SparkFirstFree"), dash["After"]))
                for slot, field in ((dust, "Dust"), (spark, "Sparks")):
                    if slot is not None:
                        born = [c["Page"] for c in sweep[field]["Calls"] if b64decode(c["Before"])[1] == 0]
                        self.assertEqual([0x1818 + 32 * slot], born)

    def test_threshold_writes_the_command_and_reserves_the_effect_before_the_particle_visit(self):
        for n, level, timer in ((663, 2, 0), (682, 2, 19), (683, 4, 20)):
            with self.subTest(sample=n):
                taps = self.sweep(n)["Taps"]
                self.assertEqual((level, timer), (taps["After"]["Level"], taps["After"]["Timer"]))
                self.assertEqual(n == 683, "Threshold" in taps)
        sweep = self.sweep(683)
        event = sweep["Taps"]["Threshold"]
        self.assertEqual((18, 20, 8, 9, 2, 0),
                         tuple(event[k] for k in ("Cursor", "Next", "Latch", "LatchAfter", "Command", "FirstFree")))
        self.assertEqual(0x0B48, sweep["Particles"]["Calls"][0]["Entry"]["Page"])
        following = self.sweep(684)["Action"]["Prepare"]
        self.assertEqual((4, 20), (following["Level"], following["Timer"]))

    def test_ground_spark_only_samples_the_owner_on_birth(self):
        for n, x, old, flags, alive in (
            (118, 1633, 1671, 0, 0x81), (119, 1637, 1633, 0, 0x81),
            (132, None, 1633, 0x80, 0x81), (133, None, 1633, 0, 0),
        ):
            with self.subTest(sample=n):
                call, = self.sweep(n)["Sparks"]["Calls"]
                before, after = b64decode(call["Before"]), b64decode(call["After"])
                if x is not None:
                    self.assertEqual(x, call["X"])
                self.assertEqual((0x1878, old, 1633, 1167),
                                 (call["Page"], word(before, 5), word(after, 5), word(after, 8)))
                for record in before, after:
                    self.assertEqual((136, 128), (record[4], record[7]))
                self.assertEqual((flags, alive), (after[15], after[0]))

    def test_ground_dust_continues_after_pickup_but_spark_exits_on_owner_action(self):
        for n, count, action, marker, slot in (
            (349, 0, 0x14, 0, 0x81), (350, 0, 0x18, 128, 0),
            (450, 3, 0x20, 0, 0), (528, 4, 0x20, 0, 0),
        ):
            with self.subTest(sample=n):
                sweep = self.sweep(n)
                self.assertEqual(count, len(sweep.get("Dust", {}).get("Calls", ())))
                call, = sweep["Sparks"]["Calls"]
                self.assertEqual((action, marker, slot),
                                 (call["Action"], b64decode(call["Before"])[15], b64decode(call["After"])[0]))
        self.assertNotIn("Dust", self.sweep(357))
        first = self.sweep(358)["Dust"]["Calls"]
        self.assertEqual(4, len(first))
        self.assertEqual(0x1958, first[0]["Page"])
        self.assertEqual(3, b64decode(first[0]["Before"])[19])

    def test_dust_retirement_preserves_the_last_subpixels_and_velocity(self):
        final = self.sweep(139)["Dust"]["Calls"][0]
        retire = self.sweep(140)["Dust"]["Calls"][0]
        self.assertEqual((0x1858, 0x1858), (final["Page"], retire["Page"]))
        end = b64decode(final["After"])
        before, after = b64decode(retire["Before"]), b64decode(retire["After"])
        self.assertEqual((128, 128, 0), (end[15], before[15], after[15]))
        for state in end, before, after:
            self.assertEqual((128, 152, 384), (state[4], state[7], word(state, 28)))
        self.assertEqual(0, word(after, 0))
        self.assertNotIn("Ticks", retire)

    def test_commander_and_rotor_use_opposite_sides_of_the_same_projectile_pass(self):
        for n, occupied, allocated, rotor in (
            (264, 0, 1, None), (273, 1, 6, 2), (297, 7, 24, 2), (378, 5, 10, 2),
            (395, 5, 10, 4), (712, 0, 1, None), (721, 1, 6, 2),
        ):
            with self.subTest(sample=n):
                sweep = self.sweep(n)
                body, = sweep["Commanders"]["Calls"]
                self.assertEqual((0x0D98, occupied, allocated, rotor),
                                 (body["Page"], body["Occupied"], body["Allocated"], body["Rotor"]))
                self.assertEqual(0x1318, word(b64decode(body["After"]), 60))
                if rotor is not None:
                    blade = sweep["Rotor"]["Calls"][0]
                    self.assertEqual((0x1318, 2, rotor), (blade["Page"], blade["Owner"], b64decode(blade["After"])[1]))
                else:
                    self.assertNotIn("Rotor", sweep)
        for family in ("Rotor", "Commanders"):
            retired, = self.sweep(396)[family]["Calls"]
            self.assertEqual((4, 0), (b64decode(retired["Before"])[1], b64decode(retired["After"])[0]))

    def test_held_actor_calls_switch_pools_on_the_two_edges(self):
        for n, rotor, body in ((349, True, False), (350, False, False), (357, False, False), (358, False, True)):
            with self.subTest(sample=n):
                sweep = self.sweep(n)
                self.assertEqual((rotor, body), ("Rotor" in sweep, "Commanders" in sweep))
                self.assertEqual([0x01D6BD], sweep["HealthItems"]["DirectEntries"])
                if rotor:
                    self.assertEqual([0x04EB26], sweep["Rotor"]["DirectEntries"])
                if body:
                    self.assertEqual([0x07995D], sweep["Commanders"]["DirectEntries"])

    def test_item_keeps_last_contact_through_the_settling_visit_and_reuse(self):
        for n, phase, mode, fraction, support, vy in (
            (307, 2, 1, 237, 0, 0), (324, 2, 1, 204, 4, -935), (325, 4, 0, 170, 4, -990),
            (326, 4, 1, 170, 4, -990), (359, 0, 0, 170, 4, -990), (722, 0, 0, 170, 4, -990),
            (723, 0, 1, 170, 4, 757), (733, 0, 1, 233, 0, 207),
        ):
            with self.subTest(sample=n):
                item, = self.sweep(n)["HealthItems"]["Calls"]
                after = b64decode(item["After"])
                self.assertEqual((0x1518, phase, mode, fraction, support, vy & 0xFFFF),
                                 (item["Page"], after[2], after[3], after[7], after[43], word(after, 28)))

    def test_recovery_requests_bracket_the_two_health_writes(self):
        for n, hp, after, saved, request in (
            (349, 19, 19, 8, 0x98), (353, 19, 20, 20, 0), (357, 20, 21, 20, 0),
            (358, 21, 21, 20, 0x94), (359, 21, 21, 20, 0),
        ):
            with self.subTest(sample=n):
                item, = self.sweep(n)["HealthItems"]["Calls"]
                self.assertEqual((hp, after, saved, request),
                                 (item["Meters"]["Health"], item["Health"], item["Meters"]["SavedAction"],
                                  item["Request"]))

    def test_explosion_retires_after_the_terminal_tick_but_before_submission(self):
        for n, setup, active, tick, draw in (
            (291, 0, 1, False, True), (313, 1, 0, True, False),
            (721, 0, 1, False, True), (733, 1, 1, True, True),
        ):
            with self.subTest(sample=n):
                blade, burst = self.sweep(n)["Rotor"]["Calls"]
                self.assertEqual((0x1318, 0x1958, setup, active, tick, draw),
                                 (blade["Page"], burst["Page"], b64decode(burst["Before"])[1],
                                  b64decode(burst["After"])[0], "Ticks" in burst, "Window" in burst))

    def test_crab_hit_queues_the_shield_burst_after_its_normal_return(self):
        for n, timer in ((290, 4), (720, 5)):
            with self.subTest(sample=n):
                sweep = self.sweep(n)
                first = sweep["Shields"]["Calls"][0]
                self.assertEqual((0x10D8, 2), (first["Page"], b64decode(first["After"])[1]))
                self.assertIn((0x0D58, 0x10D8),
                              [(c["Before"]["Page"], c["Slot"]) for c in sweep["Collisions"]["Scans"]])
                self.assertEqual(6, self.scene.sample(n)[0x10D9])
                following = self.sweep(n + 1)["Shields"]["Calls"][0]
                before, after = b64decode(following["Before"]), b64decode(following["After"])
                self.assertEqual((6, 2, 2, 4, 8, timer, 2),
                                 (before[1], before[2], after[1], after[2], after[48], after[58], after[59]))
                self.assertEqual(dict(Occupied=3, Count=0, Next=63, Total=4), following["Burst"])

    def test_shield_landing_growth_and_offscreen_exit_use_distinct_flags(self):
        for n, phase, following, timer, flags, live in (
            (342, 4, 6, 4, 0, 2), (363, 6, 8, 4, 0, 2),
            (417, 8, 10, 240, 128, 2), (502, 10, 10, 155, 128, 10),
        ):
            with self.subTest(sample=n):
                call, = self.sweep(n)["Shields"]["Calls"]
                before, after = b64decode(call["Before"]), b64decode(call["After"])
                self.assertEqual((phase, following, 4, timer, flags, live),
                                 (before[2], after[2], after[43], after[58], after[55], after[1]))
                self.assertEqual(flags, after[15])

    def test_second_shield_switches_from_windup_to_flight_in_its_own_slot(self):
        for n in (644, 653, 654, 733):
            with self.subTest(sample=n):
                sweep = self.sweep(n)
                calls = sweep["Shields"]["Calls"]
                self.assertEqual(int(n < 654), sweep["Shields"]["Skipped"])
                self.assertEqual(0x10D8, calls[0]["Page"])
                if n < 654:
                    self.assertEqual(0x1118, sweep["Windups"]["Calls"][0]["Page"])
                else:
                    self.assertEqual(0x1118, calls[1]["Page"])
                    self.assertEqual((0, 1) if n == 654 else (7, 0),
                                     (b64decode(calls[1]["Before"])[58], b64decode(calls[1]["After"])[58]))


if __name__ == "__main__":
    unittest.main()
