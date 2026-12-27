"""X2 $33 exposes a program counter only after the activation gate."""
import unittest

from movie_scene_actors import ActorComparison


class X2PalettePhaseTests(unittest.TestCase):
    def compare(self, native_phase, managed_phase, *, active=False, missing=False):
        ram = bytearray(8192)
        slot = memoryview(ram)[0x1818:0x1838]
        slot[0], slot[1], slot[10], slot[11] = 1, native_phase, 0x33, 0x1F
        # These are old occupant bytes in phases zero and two.
        slot[19:22] = bytes((6, 0xBA, 0xFE))
        actor = dict(type='XSharp.Engine.Entities.Logical.PaletteAnimation', slot=0x1818,
                     visible=None, position=[0, 0], state=dict(alive=True, spawning=False),
                     nativeActor=dict(program=0x1F, phase=managed_phase,
                                      instruction=0xFEBA if active else None, remaining=6 if active else None))
        if missing:
            del actor['nativeActor']['phase']
        audit = ActorComparison('x2')
        audit.observe(0, {'entity:3:1': actor}, ram)
        return audit.report()['pools']['effect']['metrics']

    def test_inactive_records_compare_the_gate_and_never_reinterpret_old_bytes(self):
        for phase in (0, 2):
            fields = self.compare(phase, phase)
            self.assertEqual(set(fields), {'position', 'paletteProgram', 'palettePhase'})
            self.assertTrue(all(field['equal'] == 1 for field in fields.values()))
            self.assertEqual(self.compare(phase, 4, active=True)['palettePhase']['different'], 1)
        self.assertEqual(self.compare(0, 2)['palettePhase']['different'], 1)
        self.assertEqual(self.compare(2, 2, missing=True)['palettePhase']['unavailable'], 1)

    def test_active_records_still_require_the_complete_clock(self):
        fields = self.compare(4, 4, active=True)
        for key in ('palettePhase', 'paletteInstruction', 'paletteRemaining'):
            self.assertEqual(fields[key]['equal'], 1)
        fields = self.compare(4, 2)
        self.assertEqual(fields['palettePhase']['different'], 1)
        for key in ('paletteInstruction', 'paletteRemaining'):
            self.assertEqual(fields[key]['unavailable'], 1)
