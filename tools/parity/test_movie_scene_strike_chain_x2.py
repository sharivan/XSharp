"""Independent X2 hook and rope observations. No movie or external state required."""
import struct
import unittest

from movie_scene_actors import ActorComparison


HOOK = 'XSharp.Engine.Entities.Weapons.X2StrikeChainWeapon'
LINK = 'XSharp.Engine.Entities.Effects.X2StrikeChainSegment'


def actor(kind, index, address, **details):
    return dict(type=kind, index=index, slot=0, ownedSlots=[address], visible=True,
                position=[(95 << 16) + 0x4000, (60 << 16) + 0x8000], velocity=[0, 0],
                state=dict(alive=True, spawning=False), nativeActor=dict(slotAddress=address, **details),
                animation=dict(sequence='Original', frame=2))


class StrikeChainTests(unittest.TestCase):
    def setUp(self):
        self.memory = bytearray(8192)
        self.memory[0x1F35] = 0xFF
        self.hook = self.record(0x12D8, 64, 0x0C, 2)
        self.hook[2], self.hook[0x37], self.hook[0x38], self.hook[0x3C] = 2, 16, 64, 6
        struct.pack_into('<h', self.hook, 0x1A, 1024)
        struct.pack_into('<HH', self.hook, 0x22, 91, 60)
        struct.pack_into('<H', self.hook, 0x39, 92)
        self.shot = actor(HOOK, 42, 0x12D8, itemIndex=None, facingRight=True, pose=6,
                          controller=dict(alive=True, charged=False, right=True, routine=2, phase=2, timer=16,
                                          referenceX=91, referenceY=60, ropeGunX=92, ropeActive=True, carrying=False,
                                          contact=0, material=0, animationScript=0xEF1F, animationRemaining=1,
                                          animationFlags=0, animationFrame=2))
        self.shot['velocity'] = [4 << 16, 0]
        self.segment = self.record(0x0CA8, 32, 3, 1)
        self.segment[11] = 8
        self.segment[12:14] = bytes((0x18, 0x11))  # Retained bytes, never a parent pointer.
        self.segment[19:22] = bytes((2, 0x27, 0xEF))
        self.segment[23] = 0x85
        self.link = actor(LINK, 83, 0x0CA8, ownerIndex=42, segmentIndex=8, facingRight=True,
                          controller=dict(charged=False, animationScript=0xEF27, animationRemaining=2,
                                          animationFlags=0, animationFrame=5))
        self.link['animation']['frame'] = 5

    def record(self, address, size, selector, routine):
        row = memoryview(self.memory)[address:address+size]
        row[0], row[1], row[10] = 1, routine, selector
        row[4:10] = bytes((64, 95, 0, 128, 60, 0))
        row[14], row[17], row[19] = 129, 64, 1
        row[20:24] = bytes((0x1F, 0xEF, 0x47, 0x82))
        return row

    def pools(self, *entities):
        audit = ActorComparison('x2')
        audit.observe(0, {str(i): value for i, value in enumerate(entities)}, self.memory)
        self.assertFalse(audit.report()['wholeSceneParity'])
        return audit.report()['pools']

    def test_hook_and_partial_rope_keep_their_own_slots_images_and_clocks(self):
        pools = self.pools(self.link, self.shot)
        for key in ('weapon', 'pool0B48'):
            self.assertEqual(pools[key]['matched'], 1)
            metrics = pools[key]['metrics']
            for name in ('position', 'drawRequested', 'facingRight', 'slotAddress', 'animationRemaining',
                         'animationFlags', 'animationFrame', 'animationScript', 'displayedFrame'):
                self.assertEqual(metrics[name]['equal'], 1, name)
            self.assertTrue(all(field['equal'] == 1 for field in metrics.values()), metrics)
        self.assertEqual(pools['pool0B48']['metrics']['hookOwner']['equal'], 1)
        self.assertNotIn('velocity', pools['pool0B48']['metrics'])
        self.assertEqual(pools['weapon']['metrics']['velocity']['equal'], 1)
        self.link['position'][1] += 1
        self.link['animation']['frame'] += 1
        self.segment[11], self.segment[15], self.segment[17], self.segment[19] = 0x83, 128, 0, 1
        self.segment[20], self.segment[23] = 0x2A, 0x86
        self.link['nativeActor']['slotAddress'] -= 32
        metrics = self.pools(self.shot, self.link)['pool0B48']['metrics']
        for name in ('position', 'slotAddress', 'facingRight', 'segmentIndex', 'charged', 'animationFlags',
                     'animationRemaining', 'animationScript', 'animationFrame'):
            self.assertEqual(metrics[name]['different'], 1, name)
        self.assertEqual(metrics['displayedFrame']['equal'], 1)

    def test_selector_requires_live_controller_and_actual_slot_claim(self):
        self.shot['nativeActor']['dispatch'] = 12
        control = self.shot['nativeActor']['controller']
        for charged in (None, 0, 'False'):
            control['charged'] = charged
            self.assertEqual(self.pools(self.shot)['weapon']['unmappedSelector'], 1)
        control.update(charged=True, alive=False)
        self.assertEqual(self.pools(self.shot)['weapon']['unmappedSelector'], 1)
        control['alive'] = True
        self.assertEqual(self.pools(self.shot)['weapon']['selectorMismatch'], 1)
        self.segment[10] = 1
        self.assertEqual(self.pools(self.link)['pool0B48']['selectorMismatch'], 1)
        self.shot['ownedSlots'] = []
        self.assertEqual(self.pools(self.shot)['weapon']['unlinked'], 1)

    def test_foreign_pool_dispatch_cannot_turn_a_chain_into_an_enemy(self):
        self.record(0x0D18, 64, 9, 2)
        for actor in (self.shot, self.link):
            actor['ownedSlots'] = [0x0D18]
            actor['nativeActor'].update(pool='enemy', dispatch=9)
            self.assertEqual(self.pools(actor)['enemy']['unmappedSelector'], 1)

    def test_charged_receiver_reset_keeps_the_post_dispatch_phase(self):
        self.hook[10], self.hook[1], self.hook[2], self.hook[0x3F] = 0x15, 4, 0, 2
        struct.pack_into('<h', self.hook, 0x1A, -1536)
        self.shot['velocity'][0] = -6 << 16
        self.shot['nativeActor']['controller'].update(charged=True, routine=4, phase=0, savedPhase=2)
        metrics = self.pools(self.shot)['weapon']['metrics']
        for name in ('routine', 'phase', 'savedPhase', 'velocity'):
            self.assertEqual(metrics[name]['equal'], 1, name)
        self.hook[1], self.hook[2], self.hook[0x3F] = 2, 6, 6
        self.hook[0x2B], self.hook[0x2D], self.hook[0x37], self.hook[0x38] = 1, 0x3B, 3, 0
        self.hook[0x22], self.hook[0x24], self.hook[0x39], self.hook[0x3C] = 93, 61, 94, 44
        self.shot['velocity'][0] += 1
        metrics = self.pools(self.shot)['weapon']['metrics']
        for name in ('routine', 'phase', 'savedPhase', 'contact', 'material', 'timer', 'launchFacingRight',
                     'referenceX', 'referenceY', 'ropeGunX', 'pose', 'velocity'):
            self.assertEqual(metrics[name]['different'], 1, name)

    def test_recycled_launch_bytes_are_not_a_timer_material_or_saved_phase(self):
        self.hook[2], self.hook[0x37], self.hook[0x2D], self.hook[0x3F] = 0, 3, 0x3B, 6
        self.shot['nativeActor']['controller']['phase'] = 0
        metrics = self.pools(self.shot)['weapon']['metrics']
        self.assertEqual(metrics['phase']['equal'], 1)
        for name in ('savedPhase', 'timer', 'material'):
            self.assertNotIn(name, metrics)

    def test_rope_owner_requires_unique_native_hook_and_live_managed_parent(self):
        def owner(*actors):
            return self.pools(self.link, *actors)['pool0B48']['metrics']['hookOwner']
        self.assertEqual(owner()['unavailable'], 1)
        self.assertEqual(owner(self.shot, self.shot.copy())['unavailable'], 1)
        self.shot['state']['removing'] = True
        self.assertEqual(owner(self.shot)['unavailable'], 1)
        self.shot['state']['removing'] = False
        self.shot['nativeActor']['controller']['ropeActive'] = False
        self.assertEqual(owner(self.shot)['unavailable'], 1)
        self.shot['nativeActor']['controller']['ropeActive'] = True
        self.memory[0x1F35] = 0
        self.assertEqual(owner(self.shot)['unavailable'], 1)
        self.memory[0x1F35] = 255
        self.record(0x10D8, 64, 0x15, 2)
        self.assertEqual(owner(self.shot)['unavailable'], 1)
        self.hook[0] = 0
        self.assertEqual(owner(self.shot)['different'], 1)

    def test_carried_item_pointer_resolves_live_stage_owner_only(self):
        self.hook[2] = 8
        struct.pack_into('<H', self.hook, 0x3D, 0x1548)
        self.shot['nativeActor'].update(itemIndex=55)
        self.shot['nativeActor']['controller'].update(phase=8, carrying=True)
        item = actor('XSharp.Engine.Entities.Items.SmallHealthRecover', 55, 0x1548)
        self.record(0x1548, 48, 2, 2)
        result = self.pools(self.shot, item)['weapon']['metrics']
        self.assertEqual(result['carrying']['equal'], 1)
        self.assertEqual(result['carriedSlot']['equal'], 1)
        item['state']['removing'] = True
        self.assertEqual(self.pools(self.shot, item)['weapon']['metrics']['carriedSlot']['unavailable'], 1)
