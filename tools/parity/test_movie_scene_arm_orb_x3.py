"""Synthetic X3 $1D orbiter to $32 logical reader comparisons, including reused pool slots."""
import struct
import unittest

from movie_scene_actors import ActorComparison
from movie_scene_actors_x3 import dispatch, measurements


WEAPON = 'XSharp.Engine.Entities.Weapons.X3ArmOrbWeapon'
READER = 'XSharp.Engine.Entities.Effects.X3ArmOrbTrail'
SOURCE, EFFECT = 0x1158, 0x1858
SAMPLES = ('position', 'orbCursor', 'orbSelector', 'orbSubmitted')


def fixture():
    data = bytearray(8192)
    data[SOURCE:SOURCE+2] = bytes((1, 2))
    data[SOURCE+10:SOURCE+12] = bytes((0x1D, 2))
    struct.pack_into('<H', data, SOURCE+0x39, 0xB900)
    data[SOURCE+0x3D] = 248
    data[EFFECT:EFFECT+2] = bytes((0x88, 1))
    data[EFFECT+4:EFFECT+10] = bytes((255, 254, 255, 85, 128, 1))
    struct.pack_into('<BBHB', data, EFFECT+10, 0x32, 1, SOURCE, 0x81)
    data[EFFECT+18], data[EFFECT+22] = 6, 0x3A
    struct.pack_into('<H', data, EFFECT+26, 0xB900)
    producer = dict(type=WEAPON, index=9, slot=0, ownedSlots=[SOURCE], position=[0, 0], visible=True,
                    state=dict(alive=True, spawning=False), nativeActor=dict(dispatch=0x1D, controller=dict(variant=2)))
    reader = dict(type=READER, index=11, slot=0, ownedSlots=[EFFECT], position=[-65792, 0x1805500], visible=None,
                  state=dict(alive=True, spawning=False), nativeActor=dict(dispatch=0x32, producer=9, subtype=1,
                                                                          cursor=248, selector=6, submitted=True))
    return data, producer, reader


def observe(data, producer, reader, **others):
    records = []
    audit = ActorComparison('x3', records.append)
    audit.observe(0, {'entity:9:1': producer, 'entity:11:2': reader, **others}, data)
    return next(r for r in records if r['address'] == EFFECT)


class X3ArmOrbReaderTests(unittest.TestCase):
    def test_logical_reader_wraps_with_live_and_draining_producer(self):
        data, producer, reader = fixture()
        actors = {'entity:9:1': producer, 'entity:11:2': reader}
        audit = ActorComparison('x3')
        audit.observe(0, actors, data)
        data[SOURCE+1], data[SOURCE+0x3D], data[EFFECT+14] = 10, 0, 0
        reader['nativeActor'].update(cursor=0, submitted=False)
        audit.observe(1, actors, data)
        effect = audit.report()['pools']['effect']
        self.assertEqual(2, effect['matchedLogical'])
        for name in ('orbProducer', 'orbSubtype', *SAMPLES):
            self.assertEqual(2, effect['metrics'][name]['equal'], name)
        self.assertFalse(audit.report()['wholeSceneParity'])

    def test_both_readers_start_at_7f00_with_their_own_retained_fractions(self):
        data, producer, reader = fixture()
        data[SOURCE+0x3D] = data[EFFECT+14] = data[EFFECT+18] = 0
        reader['nativeActor'].update(cursor=0, selector=0, submitted=False)
        actors = {'entity:9:1': producer}
        for i, subtype in enumerate((1, 0)):
            address = EFFECT + i * 32
            data[address:address+32] = data[EFFECT:EFFECT+32]
            data[address+11] = subtype
            data[address+4:address+10] = bytes((17 + i, 0, 127, 85, 0, 127))
            actors[f'entity:{11+i}:1'] = dict(reader, index=11+i, ownedSlots=[address],
                position=[0x7F001100 + i * 256, 0x7F005500], nativeActor=dict(reader['nativeActor'], subtype=subtype))
        audit = ActorComparison('x3')
        audit.observe(0, actors, data)
        actors['entity:12:1']['position'][0] -= 1
        audit.observe(1, actors, data)
        metrics = audit.report()['pools']['effect']['metrics']
        for key in ('orbSubtype', 'orbProducer', 'orbSubmitted', 'orbSelector', 'orbCursor'):
            self.assertEqual(4, metrics[key]['equal'], key)
        self.assertEqual(3, metrics['position']['equal'])
        self.assertEqual(EFFECT + 32, metrics['position']['firstDifference']['address'])

    def test_each_sample_field_is_exact_and_independent_of_visibility(self):
        data, producer, reader = fixture()
        reader['nativeActor'].update(cursor=0, selector=2, submitted=False)
        reader['position'][0] -= 1
        fields = observe(data, producer, reader)['fields']
        self.assertEqual('equal', fields['orbProducer']['status'])
        for name in SAMPLES:
            self.assertEqual('different', fields[name]['status'], name)
        self.assertEqual([-65792, 0x1805500], fields['position']['native'])

    def test_wrong_producer_or_subtype_cannot_claim_identical_samples(self):
        for fault in ('variant', 'address', 'subtype'):
            data, producer, reader = fixture()
            if fault == 'variant':
                producer['nativeActor']['controller']['variant'] = 1
            elif fault == 'address':
                producer['ownedSlots'] = [SOURCE + 64]
            else:
                reader['nativeActor']['subtype'] = 0
            fields = observe(data, producer, reader)['fields']
            name = 'orbSubtype' if fault == 'subtype' else 'orbProducer'
            self.assertEqual('different', fields[name]['status'])
            for key in SAMPLES:
                self.assertEqual('unavailable', fields[key]['status'], (fault, key))

    def test_missing_ambiguous_or_recycled_producer_is_never_resolved_by_coordinates(self):
        for fault in ('missing', 'wrongType', 'core', 'removed', 'pending', 'conflict', 'duplicate', 'wrongId'):
            with self.subTest(fault=fault):
                data, producer, reader = fixture()
                others = {}
                if fault == 'missing':
                    reader['nativeActor']['producer'] = None
                elif fault == 'wrongType':
                    producer['type'] = 'Other.X3ArmOrbWeapon'
                elif fault == 'core':
                    producer['nativeActor']['controller']['variant'] = 0
                elif fault == 'removed':
                    producer['state']['removing'] = True
                elif fault == 'pending':
                    producer['state'].update(alive=False, spawning=True)
                elif fault == 'conflict':
                    producer['ownedSlots'].append(SOURCE + 64)
                elif fault == 'duplicate':
                    others['entity:12:1'] = dict(producer, index=12)
                else:
                    producer['nativeActor']['dispatch'] = 3
                fields = observe(data, producer, reader, **others)['fields']
                for key in ('orbProducer', *SAMPLES):
                    self.assertEqual('unavailable', fields[key]['status'], key)

    def test_invalid_native_link_or_uninitialized_reader_cannot_reuse_storage(self):
        for offset, value in ((SOURCE, 0), (SOURCE+1, 0), (SOURCE+10, 3), (SOURCE+11, 0),
                              (SOURCE+0x39, 1), (SOURCE+0x3D, 7), (EFFECT, 1), (EFFECT+1, 0),
                              (EFFECT+12, 1), (EFFECT+14, 1), (EFFECT+22, 0), (EFFECT+26, 1)):
            with self.subTest(offset=offset):
                data, producer, reader = fixture()
                data[offset] = value
                fields = observe(data, producer, reader)['fields']
                for name in SAMPLES:
                    self.assertEqual('unavailable', fields[name]['status'], name)

    def test_stop_sentinel_and_shared_pages_are_outside_the_reader_evidence(self):
        for fault in ('forcedStop', 'terminator', 'sharedPage', 'wrongPage', 'pending'):
            data, producer, reader = fixture()
            if fault == 'forcedStop':
                data[0x1F5F] = 64
            elif fault == 'terminator':
                data[EFFECT+5:EFFECT+7] = bytes((255, 255))
            elif fault == 'sharedPage':
                data[SOURCE+64:SOURCE+128] = data[SOURCE:SOURCE+64]
            elif fault == 'wrongPage':
                data[SOURCE+0x3A] = data[EFFECT+27] = 0xBA
            else:
                reader['state'].update(alive=False, spawning=True)
            fields = observe(data, producer, reader)['fields']
            for name in SAMPLES:
                self.assertEqual('unavailable', fields[name]['status'], (fault, name))

    def test_weapon_uses_its_real_sheet_and_does_not_borrow_the_other_role_clock(self):
        data, producer, _ = fixture()
        slot = data[SOURCE:SOURCE+64]
        slot[22], slot[48] = 58, 3
        control = producer['nativeActor']['controller']
        control.update(variant=0, sheet=58, damageFlags=1, patternTimer=0, patternIndex=0)
        fields = measurements('weapon', producer, slot)
        self.assertEqual((3, 1), fields['damageFlags'])
        self.assertEqual((58, 58), fields['sheet'])
        self.assertIsNone(fields['patternTimer'][1])
        self.assertIsNone(fields['patternIndex'][1])
        slot[11] = 0
        control.update(variant=False, accelerationTimer=0)
        self.assertIsNone(measurements('weapon', producer, slot)['accelerationTimer'][1])
        producer['nativeActor']['dispatch'] = 3
        self.assertIsNone(dispatch('weapon', producer))

    def test_reader_requires_specific_type_pool_and_projection(self):
        data, producer, reader = fixture()
        self.assertIsNone(dispatch('weapon', reader))
        for change in (dict(type='Other.X3ArmOrbTrail'), dict(nativeActor=None)):
            result = observe(data, producer, dict(reader, **change))
            self.assertEqual('unmappedSelector', result['outcome'])
            self.assertFalse(result['fields'])
        data[EFFECT+10] = 0x33
        self.assertEqual('selectorMismatch', observe(data, producer, reader)['outcome'])

    def test_sprite_visibility_must_agree_with_the_submission(self):
        data, producer, reader = fixture()
        for submitted in (False, True):
            reader['nativeActor']['submitted'] = submitted
            self.assertEqual(0x32, dispatch('effect', dict(reader, visible=submitted)))
            for invalid in (not submitted, int(submitted)):
                with self.assertRaisesRegex(ValueError, 'X3 arm orb'):
                    dispatch('effect', dict(reader, visible=invalid))

    def test_logical_projection_still_requires_a_nullable_reference(self):
        data, producer, reader = fixture()
        with self.assertRaisesRegex(ValueError, 'X3 arm orb'):
            observe(data, producer, dict(reader, visible=False))
        del reader['nativeActor']['producer']
        with self.assertRaisesRegex(ValueError, 'X3 arm orb'):
            observe(data, producer, reader)

    def test_malformed_reader_fields_fail_closed(self):
        for key, value in (('dispatch', 0x33), ('subtype', True), ('subtype', 2), ('producer', False),
                           ('producer', -1), ('cursor', False), ('cursor', 7), ('cursor', 256),
                           ('selector', True), ('selector', 256), ('submitted', 1)):
            with self.subTest(key=key, value=value), self.assertRaisesRegex(ValueError, 'X3 arm orb'):
                data, producer, reader = fixture()
                reader['nativeActor'][key] = value
                observe(data, producer, reader)


if __name__ == '__main__':
    unittest.main()
