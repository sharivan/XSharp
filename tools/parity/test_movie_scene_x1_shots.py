"""Synthetic X1 scheduler records for $80:F6A5 and $83:DD67."""
import unittest

from movie_scene_actors_x1 import measurements
from movie_scene_x1_inventory import snapshot
from test_movie_scene_actors_x1 import entity, record


def buster(selector, age, state=0, **extra):
    details = dict(gunPose=6, pendingImpact=None, shotRecord=dict(
        status=1, scanExclusion=0, previousPixels=[-2, 271], contactWords=[71, -4]))
    if selector == 1:
        details.update(impactTicks=0, pierced=False, contactAge=min(age - 1, 10))
    else:
        details.update(dashLemon=selector == 6)
    details.update(extra)
    actor = entity('Weapons.BusterSemiCharged' if selector == 1 else 'Weapons.BusterLemon',
                   visible=True, details=details)
    actor['state']['id'] = state
    actor['timers'] = dict(age=age, kill=-1)
    slot = record(selector)
    slot[14], slot[60] = 0x81, 6
    slot[0x22:0x26] = bytes.fromhex('fe ff 0f 01')
    slot[0x33:0x37] = bytes.fromhex('47 00 fc ff')
    return actor, slot


def script(slot, table, image, cursor, remaining, flags):
    slot[15], slot[19], slot[22], slot[23] = flags, remaining, table, image
    slot[20:22] = cursor.to_bytes(2, 'little')


class X1LiveShotTests(unittest.TestCase):
    def test_contact_bytes_survive_reuse_even_without_a_pending_impact(self):
        actor, slot = buster(0, 1)
        fields = measurements('shot', actor, slot)
        self.assertEqual(([-2, 271], [-2, 271]), fields['previousPixels'])
        self.assertEqual(([71, -4], [71, -4]), fields['contactWords'])
        self.assertNotIn('pendingImpact', fields)
        self.assertEqual((1, 1), fields['status'])
        self.assertEqual((0, 0), fields['parameter'])
        self.assertEqual((0, 0), fields['scanExclusion'])
        slot[0x35] = 7
        slot[11] = 1
        fields = measurements('shot', actor, slot)
        self.assertEqual(([71, -249], [71, -4]), fields['contactWords'])
        self.assertEqual((1, 0), fields['parameter'])

    def test_two_pellet_images_and_durations(self):
        for age, image, cursor, remaining, flags in (
                (1, 0x8C, 0xA855, 2, 0), (2, 0x8C, 0xA855, 1, 0),
                (3, 0x84, 0xA858, 2, 128), (4, 0x84, 0xA858, 1, 128), (5, 0x8C, 0xA855, 2, 0)):
            with self.subTest(age=age):
                actor, slot = buster(0, age)
                slot[32:34] = bytes.fromhex('1d be')
                script(slot, 8, image, cursor, remaining, flags)
                fields = measurements('shot', actor, slot)
                for name, value in [('hitboxPointer', 0xBE1D), ('phase', 2), ('image', image & 127),
                                    ('imageTimer', remaining), ('animationCursor', cursor),
                                    ('animationFlags', flags), ('animationTable', 8)]:
                    self.assertEqual((value, value), fields[name], name)
                slot[20] ^= 1
                self.assertEqual((cursor ^ 1, cursor), measurements('shot', actor, slot)['animationCursor'])

    def test_lethal_and_surviving_pellet_impact_have_distinct_primary_phase(self):
        for phase, exclusion in [(6, 0), (8, 1)]:
            actor, slot = buster(0, 3, 1, pendingImpact=[71, -4])
            actor['nativeActor']['shotRecord']['scanExclusion'] = exclusion
            slot[1], slot[48] = phase, exclusion
            self.assertEqual((phase, phase), measurements('shot', actor, slot)['phase'])
            slot[1] = 14 - phase
            self.assertEqual((14 - phase, phase), measurements('shot', actor, slot)['phase'])

    def test_reflection_does_not_claim_the_uninterrupted_pellet_clock(self):
        actor, slot = buster(0, 3)
        actor['velocity'] = [3 << 16, -3 << 16]
        slot[1] = 4
        fields = measurements('shot', actor, slot)
        self.assertIsNone(fields['animationCursor'][1])
        self.assertIsNone(fields['phase'][1])

    def test_attached_to_flight_transition_and_descriptors(self):
        for age, state, action, latch, pointer in (
                (1, 0, 0, 0, 0xBE21), (2, 0, 0, 1, 0xBE21), (3, 0, 0, 1, 0xBE25),
                (5, 0, 0, 1, 0xBE29), (7, 0, 0, 1, 0xBE2D), (9, 0, 0, 1, 0xBE2D),
                (10, 0, 2, 0, 0xBE2D), (11, 1, 2, 1, 0xBE31)):
            with self.subTest(age=age):
                actor, slot = buster(1, age, state)
                slot[2], slot[3] = action, latch
                slot[32:34] = pointer.to_bytes(2, 'little')
                fields = measurements('shot', actor, slot)
                for name, value in [('phase', 2), ('action', action), ('step', latch), ('hitboxPointer', pointer)]:
                    self.assertEqual((value, value), fields[name], name)
                actor['nativeActor']['contactAge'] = 1 if age > 2 else 10
                self.assertNotEqual(pointer, measurements('shot', actor, slot)['hitboxPointer'][1])

    def test_lethal_contact_preserves_action_while_survival_resets_it(self):
        actor, slot = buster(1, 12, 1, pierced=True)
        slot[1:4] = bytes((6, 2, 1))
        script(slot, 14, 5, 0xAB55, 1, 0)
        fields = measurements('shot', actor, slot)
        self.assertEqual((6, 6), fields['phase'])
        self.assertEqual((2, 2), fields['action'])
        self.assertEqual((1, 1), fields['step'])
        self.assertEqual((0xAB55, 0xAB55), fields['animationCursor'])
        actor['nativeActor'].update(pierced=False, pendingImpact=[71, -4])
        actor['nativeActor']['shotRecord']['scanExclusion'] = 1
        slot[1:4], slot[48] = bytes((8, 0, 0)), 1
        fields = measurements('shot', actor, slot)
        self.assertEqual((8, 8), fields['phase'])
        self.assertEqual((0, 0), fields['action'])
        self.assertEqual((0, 0), fields['step'])
        self.assertEqual((0xAB55, 0xAB55), fields['animationCursor'])
        self.assertEqual(([71, -4], [71, -4]), fields['pendingImpact'])

    def test_invisible_release_is_live_and_uses_the_managed_exclusion(self):
        actor, slot = buster(1, 16, 1)
        actor['visible'] = False
        actor['timers']['kill'] = 100
        slot[1:4], slot[14], slot[48] = bytes((8, 4, 1)), 0, 4
        fields = measurements('shot', actor, slot)
        self.assertEqual((8, 8), fields['phase'])
        self.assertEqual((4, 4), fields['action'])
        self.assertEqual((1, 1), fields['step'])
        self.assertEqual((4, 0), fields['scanExclusion'])
        self.assertNotIn('pendingImpact', fields)
        actor['nativeActor']['shotRecord']['scanExclusion'] = 4
        self.assertEqual((4, 4), measurements('shot', actor, slot)['scanExclusion'])

    def test_terminal_state_uses_latched_shape_and_schedules_retirement_on_last_tick(self):
        for ticks, action in [(10, 2), (2, 2), (1, 4)]:
            actor, slot = buster(1, 15, 2, impactTicks=ticks, contactAge=2)
            slot[1:4] = bytes((8, action, 0))
            slot[32:34] = bytes.fromhex('25 be')
            fields = measurements('shot', actor, slot)
            self.assertEqual((8, 8), fields['phase'])
            self.assertEqual((action, action), fields['action'])
            self.assertEqual((0xBE25, 0xBE25), fields['hitboxPointer'])
            self.assertEqual(0xAB60 if ticks == 10 else 0xAB69, fields['animationCursor'][1])

    def test_impact_reads_each_script_entry_and_holds_the_last_flag(self):
        # $AF:AB60..AB6B, including stalls and the boundary between the
        # two distinct closing entries that both use image zero.
        actor, slot = buster(1, 23, 2)
        for ticks, cursor, image, left, flags in (
                (10, 0xAB60, 0, 2, 0), (9, 0xAB60, 0, 1, 0),
                (8, 0xAB63, 1, 4, 0), (7, 0xAB63, 1, 3, 0),
                (7, 0xAB63, 1, 3, 0), (6, 0xAB63, 1, 2, 0), (5, 0xAB63, 1, 1, 0),
                (4, 0xAB66, 0, 2, 0), (3, 0xAB66, 0, 1, 0),
                (2, 0xAB69, 0, 2, 128), (1, 0xAB69, 0, 1, 128)):
            actor['nativeActor']['impactTicks'] = ticks
            script(slot, 14, image, cursor, left, flags)
            measured = measurements('shot', actor, slot)
            for name in ('animationCursor', 'imageTimer', 'animationFlags', 'image', 'semiCell'):
                self.assertEqual(*measured[name], (ticks, name))
        for offset, name in [(15, 'animationFlags'), (19, 'imageTimer'), (20, 'animationCursor')]:
            slot[offset] ^= 1
            self.assertNotEqual(*measurements('shot', actor, slot)[name])
            slot[offset] ^= 1
        for ticks in (None, 0, 11, False):
            actor['nativeActor']['impactTicks'] = ticks
            measured = measurements('shot', actor, slot)
            for name in ('animationCursor', 'imageTimer', 'animationFlags', 'image'):
                self.assertIsNone(measured[name][1])

    def test_historical_records_do_not_infer_unobserved_state(self):
        actor, slot = buster(1, 5, shotRecord=None, pierced=None, contactAge=None)
        fields = measurements('shot', actor, slot)
        for name in ('contactWords', 'previousPixels', 'scanExclusion', 'status', 'phase', 'hitboxPointer'):
            self.assertIsNone(fields[name][1], name)
        self.assertEqual(0xAB47, fields['animationCursor'][1])
        actor['nativeActor']['gunPose'] = None
        self.assertIsNone(measurements('shot', actor, slot)['animationCursor'][1])

    def test_dash_and_pending_admissions_have_no_basic_shot_projection(self):
        for selector in (0, 1, 6):
            actor, slot = buster(selector, 1)
            if selector != 6:
                slot[1] = 0
            fields = measurements('shot', actor, slot)
            self.assertNotIn('scanExclusion', fields)
            self.assertNotIn('animationCursor', fields)

    def test_offline_inventory_uses_identical_native_atoms(self):
        actor, slot = buster(1, 10)
        slot[2], slot[3] = 2, 0
        script(slot, 14, 3, 0xAB4D, 1, 140)
        slot[32:34] = bytes.fromhex('2d be')
        memory = bytearray(8192)
        memory[0x1228:0x1268] = slot
        row = snapshot(memory)['slots'][0x1228]
        fields = measurements('shot', actor, slot)
        for name in ('phase', 'action', 'step', 'contactWords', 'previousPixels', 'hitboxPointer', 'status',
                     'scanExclusion', 'animationFlags', 'animationCursor', 'imageTimer', 'image', 'animationTable'):
            self.assertEqual((row[name], row[name]), fields[name], name)

    def test_jamminger_direction_reads_the_actor_even_when_hidden(self):
        actor = entity('Enemies.Jamminger')
        slot = record(0x36)
        self.assertEqual((1, 1), measurements('enemy', actor, slot)['direction'])
        slot[17] = 0x40
        self.assertEqual((4, 1), measurements('enemy', actor, slot)['direction'])
        memory = bytearray(8192)
        memory[0x0E68:0x0EA8] = slot
        self.assertEqual(4, snapshot(memory)['slots'][0x0E68]['direction'])


if __name__ == '__main__':
    unittest.main()
