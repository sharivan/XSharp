"""A placed X2 extra life keeps its event link after the first fall."""
import os
import struct
import unittest

from movie_scene_actors import ActorComparison


class LifeUpTraceTests(unittest.TestCase):
    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Requires the supported X2 USA image")
    def test_native_contact_and_terrain_centers_match_but_the_terrain_has_an_inset(self):
        import annotated_routines as asm
        source = asm.load_game("X2")
        contact = struct.unpack("<bbBBB", asm.read(source, 0x06E34D, 5))
        terrain = struct.unpack("<bbBBB", asm.read(source, 0x06E352, 5))
        self.assertEqual(contact, (1, -2, 6, 9, 0))
        self.assertEqual(terrain, (1, -2, 6, 9, 3))

    def setUp(self):
        self.memory = bytearray(8192)
        self.memory[0x1FAD] = 1
        self.slot = memoryview(self.memory)[0x1578:0x15A8]
        # Family zero, selector $04, subtype $80. The position moved
        # below event ten. Neither the slot nor its fractions identify it.
        self.slot[:4] = bytes([1, 2, 2, 1])
        struct.pack_into('<BHBHBBH', self.slot, 4, 23, 848, 11, 691, 4, 128, 0xFA34)
        struct.pack_into('<hh', self.slot, 26, 0, -275)
        self.slot[19:23] = bytes([2, 0x2C, 0xBB, 0x11])
        self.actor = dict(type='XSharp.Engine.Entities.Items.LifeUp', slot=0x1578, ownedSlots=[0x1578],
                          position=[(848 * 256 + 23) << 8, (691 * 256 + 11) << 8],
                          velocity=[0, 275 << 8], visible=False,
                          animation=dict(sequence='LifeUp', frame=6),
                          state=dict(alive=True, spawning=False, hiddenNext=False),
                          nativeActor=dict(dispatch=4, marker=[848 << 16, 688 << 16], phase=2, movement=2,
                                           launched=True, attached=False, floor=False, ceiling=False))

    def sample(self, duplicate=False):
        actors = {'entity:7:1': self.actor}
        if duplicate:
            actors['entity:8:1'] = self.actor
        audit = ActorComparison('x2')
        audit.observe(0, actors, self.memory)
        return audit.report()['pools']['stage']

    def test_hidden_owner_uses_the_retained_link_and_the_exact_animation_tick(self):
        report = self.sample()
        self.assertEqual(1, report['matchedHidden'])
        self.assertEqual({'marker', 'position', 'velocity', 'drawRequested', 'phase', 'movement',
                          'placedSubtype', 'launched', 'attached', 'floor', 'ceiling', 'pulseFrame'},
                         set(report['metrics']))
        for field, counts in report['metrics'].items():
            self.assertEqual(1, counts['equal'], field)
        self.actor['nativeActor']['marker'][1] += 1
        self.actor['velocity'][1] -= 1
        self.actor['position'][1] += 1
        self.actor['visible'] = True
        self.actor['animation']['frame'] = 5
        self.slot[43] = 12
        self.slot[40] = 1
        self.slot[1:4] = bytes([4, 4, 0])
        for field, counts in self.sample()['metrics'].items():
            self.assertEqual(1, counts['equal' if field == 'placedSubtype' else 'different'], field)

    def test_pending_uses_retained_motion_without_borrowing_animation_or_visibility(self):
        self.actor['state'].update(alive=False, spawning=True)
        self.actor['nativeActor']['phase'] = 0
        self.slot[1] = 0
        report = self.sample()
        self.assertEqual(1, report['matchedPending'])
        self.assertEqual({'marker', 'position', 'velocity', 'phase', 'placedSubtype'}, set(report['metrics']))

    def test_animation_cells_cover_all_eight_ticks_but_unknown_cursors_prove_nothing(self):
        for frame in range(8):
            self.actor['animation']['frame'] = frame
            struct.pack_into('<BHB', self.slot, 19, 4 - frame % 4, 0xBB29 + 3 * (frame // 4), 0x11)
            self.assertEqual(1, self.sample()['metrics']['pulseFrame']['equal'])
        for count, cursor, group in ((0, 0xBB29, 0x11), (4, 0xBB2A, 0x11), (1, 0xBB2C, 0x12)):
            struct.pack_into('<BHB', self.slot, 19, count, cursor, group)
            self.assertEqual(1, self.sample()['metrics']['pulseFrame']['unavailable'])

        self.actor['state'].pop('hiddenNext')
        self.assertEqual(1, self.sample()['metrics']['drawRequested']['unavailable'])

    def test_unknown_link_stage_or_subtype_never_proves_a_marker(self):
        for stage, subtype, link in ((1, 0x80, 0), (1, 0x80, 0xFA33), (1, 0x80, 0xFA2F),
                                     (1, 0, 0xFA34), (3, 0x80, 0xFA34), (99, 0x80, 0xFA34)):
            with self.subTest(stage=stage, subtype=subtype, link=link):
                self.memory[0x1FAD] = stage
                struct.pack_into('<BH', self.slot, 11, subtype, link)
                metrics = self.sample()['metrics']
                self.assertEqual(1, metrics['marker']['unavailable'])
                self.assertEqual(int(subtype != 0x80), metrics['placedSubtype']['different'])

    def test_a_repeated_link_requires_the_correct_stage_and_a_unique_live_claim(self):
        # Row 45 exists in two streams with different positions.
        struct.pack_into('<H', self.slot, 12, 0xFAE3)
        self.actor['nativeActor']['marker'] = [1904 << 16, 384 << 16]
        self.assertEqual(1, self.sample()['metrics']['marker']['equal'])
        self.memory[0x1FAD] = 11
        self.assertEqual(1, self.sample()['metrics']['marker']['different'])
        self.memory[0x1FAD] = 1
        self.memory[0x1518:0x1548] = self.slot
        self.assertEqual(1, self.sample()['metrics']['marker']['unavailable'])
        self.memory[0x1518] = 0
        self.assertEqual(1, self.sample()['metrics']['marker']['equal'])

    def test_uninitialized_or_ambiguous_owners_and_other_ids_are_not_matched(self):
        self.assertEqual(1, self.sample(duplicate=True)['ambiguous'])
        self.slot[10] = 2
        self.assertEqual(1, self.sample()['selectorMismatch'])
        self.slot[10] = 4
        self.actor['nativeActor'] = None
        self.assertEqual(1, self.sample()['unmappedSelector'])
        self.slot[0] = 0
        self.assertEqual(1, self.sample()['emptyLinked'])


if __name__ == '__main__':
    unittest.main()
