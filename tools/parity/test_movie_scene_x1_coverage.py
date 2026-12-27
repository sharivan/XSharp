"""Regression coverage for X1 ownership, held registrations and vacant words."""
import gzip
import hashlib
import json
from pathlib import Path
from tempfile import TemporaryDirectory
import unittest

from audit_x1_inventory import Inventory, audit
from movie_scene_x1_coverage import Coverage
from test_movie_scene_x1_inventory import actor, host


def bank(index=43):
    control = actor(index, 'SnesObjectPoolController')
    control['visible'] = None
    control['nativeActor'] = dict(startAddress=0x1628, slotSize=48, capacity=16,
                                  vacantWords=[[0]*24 for _ in range(16)])
    return control


def check(raw, *entities, **options):
    observer = Coverage(details=True, frame=0)
    inventory = Inventory(observer=observer.observe)
    inventory.observe(0, dict(host(*entities), **options), raw)
    return observer.report(inventory.report()['actorComparison'])


class X1RegistrationCoverageTests(unittest.TestCase):
    def test_vacancy_checks_every_word_and_separates_nonzero_phase_from_occupancy(self):
        raw = bytearray(8192)
        raw[0x1628 + 12] = 116
        raw[0x1628 + 13] = 251
        raw[0x1628 + 47] = 128
        raw[0x1658 + 1] = 4
        raw[0x1688] = 1
        pool = bank()
        words = pool['nativeActor']['vacantWords']
        words[0][6], words[0][23] = 0xFB74, 0x8000
        words[1] = words[2] = None
        result = check(raw, pool)
        stored = result['storage']['item']
        self.assertEqual(16, stored['availability']['equal'])
        self.assertEqual(14, stored['records']['equal'])
        self.assertEqual(14 * 48, stored['bytes']['equal'])
        self.assertEqual(1, stored['states']['reservedHeader'])
        self.assertEqual(1, stored['states']['active'])
        self.assertEqual(1, stored['states']['retained'])
        self.assertEqual(13, stored['states']['zero'])
        words[0][6] ^= 1
        words[0][23] ^= 0x4000
        stored = check(raw, pool)['storage']['item']
        self.assertEqual(2, stored['bytes']['different'])
        self.assertEqual(1, stored['records']['different'])
        self.assertEqual({12: 1, 47: 1}, stored['differentOffsets'])
        self.assertEqual(0x1628, stored['firstDifference']['address'])
        words[1] = [0]*24
        self.assertEqual(1, check(raw, pool)['storage']['item']['availability']['different'])

    def test_missing_duplicate_misconfigured_and_non_native_pools_do_not_prove_zeros(self):
        raw = bytearray(8192)
        pool = bank()
        self.assertEqual(16, check(raw)['storage']['item']['records']['unavailable'])
        self.assertEqual(16, check(raw, pool, bank(44))['storage']['item']['records']['unavailable'])
        pool['nativeActor']['capacity'] = 15
        with self.assertRaises(ValueError):
            check(raw, pool)
        for invalid in (True, 65536, -1):
            with self.subTest(invalid=invalid), self.assertRaises(ValueError):
                pool = bank()
                pool['nativeActor']['vacantWords'][0][10] = invalid
                check(raw, pool)
        pool = bank()
        pool['nativeActor']['vacantWords'][0][0] = 1
        with self.assertRaises(ValueError):
            check(raw, pool)
        pool = bank()
        pool['state'].update(alive=False, dead=True)
        self.assertEqual(16, check(raw, pool)['storage']['item']['records']['unavailable'])

    def test_released_dead_and_dormant_entries_never_count_as_live_claims(self):
        raw = bytearray(8192)
        raw[0xE68], raw[0xE72] = 1, 0x36
        dead = actor(2, 'Enemies.Jamminger', 0xE68)
        dead['state'].update(alive=False, dead=True)
        asleep = actor(3, 'Enemies.Jamminger')
        asleep['state'].update(alive=False, dead=False)
        dying = actor(4, 'Enemies.Jamminger')
        dying['state'].update(spawning=True, removing=True)
        data = check(raw, dead, asleep, dying)
        self.assertEqual({'dead': 1, 'dormant': 1, 'removing': 1}, data['lifecycle'])
        self.assertEqual(3, data['managed']['inactive'])
        self.assertEqual(1, data['managed']['inactiveWithSlot'])
        self.assertEqual(1, data['nativeOutcomes']['missingManaged'])
        self.assertEqual(1, data['nativeOutcomes']['occupied'])
        self.assertEqual(0, data['managed']['eligible'])
        self.assertFalse(data['wholeSceneParity'])

    def test_missing_counterpart_differs_from_unproved_ownership_and_unknown_type(self):
        raw = bytearray(8192)
        shot = actor(3, 'Weapons.BusterSemiCharged')
        unrelated = actor(6, 'Custom.BusterSemiCharged')
        data = check(raw, shot, unrelated)
        self.assertEqual(1, data['withoutSlot']['missingNative'])
        self.assertEqual(1, data['withoutSlot']['unclassified'])
        raw[0x1268], raw[0x1272] = 1, 1
        data = check(raw, shot)
        self.assertEqual(1, data['nativeOutcomes']['unlinked'])
        self.assertEqual(1, data['withoutSlot']['unresolvedOwner'])
        self.assertEqual(0, data['nativeOutcomes'].get('matched', 0))
        shot['slot'] = 0x1268
        data = check(raw, shot)
        self.assertEqual(1, data['nativeOutcomes']['matched'])
        self.assertEqual(1, data['managed']['withSlot'])
        self.assertEqual(1, data['variables']['BusterSemiCharged']['position']['equal'])
        self.assertEqual(1, data['variables']['BusterSemiCharged']['status']['decodedOnly'])

    def test_six_dispatch_holds_preserve_pending_entries_and_exempt_negative_activity(self):
        raw = bytearray(8192)
        raw[0x1F13:0x1F19] = bytes([1]*6)
        raw[0xE68], raw[0xE72] = 1, 0x16
        raw[0x1628], raw[0x1632] = 0x81, 0x0B
        platform = actor(2, 'Objects.HoverPlatform', 0xE68)
        platform['state'].update(spawning=True, alive=False)
        tank = actor(3, 'Items.HeartTank', 0x1628)
        menu = actor(4, 'HUD.NativeMenuPartHUD')
        menu['nativeActor'] = dict(interfaceEntity=True)
        menu['state'].update(spawning=True, alive=False)
        menu['timers'] = dict(age=0)
        other = actor(5, 'Custom.NativeMenuPartHUD')
        data = check(raw, platform, tank, menu, other)
        self.assertEqual(1, data['nativeGates']['restricted'])
        self.assertEqual(1, data['nativeGates']['heldPending'])
        self.assertEqual(1, data['nativeGates']['dispatchExempt'])
        self.assertEqual(1, data['withoutSlot']['pendingInterface'])
        self.assertEqual(1, data['withoutSlot']['unclassified'])
        self.assertEqual(2, data['managed']['withoutSlot'])

    def test_menu_role_requires_explicit_layout_membership(self):
        control = actor(2, 'HUD.PauseSettingsHUD')
        for metadata in (None, {}, dict(interfaceEntity=False), dict(interfaceEntity=1)):
            control['nativeActor'] = metadata
            data = check(bytes(8192), control)
            self.assertEqual({'unresolvedInterface': 1}, data['withoutSlot'])
        control['nativeActor'] = dict(interfaceEntity=True)
        self.assertEqual({'interface': 1}, check(bytes(8192), control)['withoutSlot'])

    def test_unknown_dispatch_and_shared_pools_do_not_prove_absence(self):
        raw = bytearray(8192)
        lemon = actor(7, 'Weapons.BusterLemon')
        light = actor(8, 'Logical.HighwayLight')
        data = check(raw, lemon, light)
        self.assertEqual({'unresolvedOwner': 2}, data['withoutSlot'])
        # A dash lemon is a different shot dispatch. The regular $00 family
        # decoder cannot infer its absence even while an unowned $06 is live.
        lemon['nativeActor'] = dict(dashLemon=True)
        raw[0x1228], raw[0x1232] = 1, 6
        self.assertEqual({'unresolvedOwner': 1}, check(raw, lemon)['withoutSlot'])
        raw[0x1232] = 0
        self.assertEqual({'missingNative': 1}, check(raw, lemon)['withoutSlot'])

    @staticmethod
    def boots():
        raw = bytearray(8192)
        raw[0xBA9], raw[0x1F99] = 2, 8
        raw[0xC78:0xC84] = bytes((1, 1, 0, 0, 0xFA, 255, 255, 0, 123, 0, 0, 2))
        raw[0xC89], raw[0xC8E], raw[0xC8F] = 64, 0x5F, 0xAA
        x = actor(1, 'Player')
        x['state'].update(direction=4, player=dict(x1={}, air=dict(image=42)))
        x['position'] = [-1, (124 << 16) - 1]
        inv = dict(lives=2, heartTankCount=0, armorMask=8, chipMask=None, rideArmorMask=None,
                   subTanks=[-1]*4, weaponMask=0, weaponEnergy=None, selectedWeaponOffset=0)
        other = host()['other']
        other['globals'] = dict(logicCounter=0, taskCounter=0, brightness=15, healthCapacity=16 << 16,
                                chargeMapped=False, inventory=inv)
        return raw, x, other

    def test_boots_project_only_signed_pixels_image_and_applied_facing(self):
        raw, x, other = self.boots()
        report = check(raw, player=x, other=other)
        self.assertEqual(1, report['nativeOutcomes']['playerLegProjection'])
        self.assertEqual(0, report['nativeOutcomes'].get('matched', 0))
        self.assertEqual(1, report['variables']['final/$00']['position']['decodedOnly'])
        for field in ('pixelOrigin', 'image', 'direction'):
            self.assertEqual(1, report['roles']['legs.' + field]['equal'])
        x['position'][0] += 1
        x['state']['player']['wall'] = dict(image=41)
        roles = check(raw, player=x, other=other)['roles']
        self.assertEqual(1, roles['legs.pixelOrigin']['different'])
        self.assertEqual(1, roles['legs.image']['different'])
        self.assertEqual(1, roles['legs.direction']['unavailable'])
        x['state']['player']['x1']['wallFacing'] = 1
        self.assertEqual(1, check(raw, player=x, other=other)['roles']['legs.direction']['different'])

    def test_boots_facing_uses_the_reviewed_flip_even_when_actor_direction_already_changed(self):
        raw, x, other = self.boots()
        raw[0xBAA] = 0x0E
        x['state']['direction'] = 1
        x['state']['player']['x1']['recoilFacing'] = 4
        roles = check(raw, player=x, other=other)['roles']
        self.assertEqual(1, roles['legs.direction']['equal'])
        del x['state']['player']['x1']['recoilFacing']
        self.assertEqual(1, check(raw, player=x, other=other)['roles']['legs.direction']['unavailable'])
        raw[0xBAA] = 0x7E
        self.assertEqual(1, check(raw, player=x, other=other)['roles']['legs.direction']['unavailable'])

    def test_boots_projection_rejects_aliases_nonowners_and_incomplete_evidence(self):
        raw, x, other = self.boots()
        for at, value in ((0xBA9, 0), (0x1F99, 9), (0xC38, 1), (0xC79, 0),
                          (0xC82, 1), (0xC83, 1), (0xC8E, 0x5E)):
            damaged = raw.copy()
            damaged[at] = value
            data = check(damaged, player=x, other=other)
            self.assertNotIn('playerLegProjection', data['nativeOutcomes'], hex(at))
        for extra in (actor(2, 'Player'), actor(2, 'TestActor', 0xC78)):
            data = check(raw, extra, player=x, other=other)
            self.assertNotIn('legs.image', data['roles'])
        for bad in (dict(x, type='Custom.Player'), dict(x, slot=0xC78),
                    dict(x, state=dict(x['state'], spawning=True)),
                    dict(x, state=dict(x['state'], alive=False))):
            data = check(raw, player=bad, other=other)
            self.assertEqual(1, data['nativeOutcomes']['unsupportedPool'])
        self.assertNotIn('legs.image', check(raw, player=x)['roles'])
        other['globals']['inventory']['armorMask'] = 0
        self.assertNotIn('legs.image', check(raw, player=x, other=other)['roles'])

    def test_player_charge_role_does_not_claim_an_address(self):
        raw = bytearray(8192)
        raw[0xBA9] = 2
        raw[0xC00] = 4
        raw[0xC98], raw[0xC99], raw[0xCA2] = 255, 1, 1
        x = actor(1, 'Player')
        x['state']['player'] = dict(x1Charge=dict(phase=4))
        charge = actor(6, 'Effects.ChargingEffect', parent=1)
        data = check(raw, charge, player=x)
        self.assertEqual(1, data['withoutSlot']['playerCharge'])
        self.assertEqual(1, data['nativeOutcomes']['playerCharge'])
        self.assertEqual(0, data['managed']['withSlot'])
        self.assertEqual(1, data['storage']['auxiliary']['states']['active'])
        charge['state']['parent'] = 99
        data = check(raw, charge, player=x)
        self.assertEqual(1, data['withoutSlot']['unresolvedCharge'])
        self.assertEqual(1, data['nativeOutcomes']['unsupportedPool'])

    def test_panel_link_requires_live_explicit_unique_door_and_measures_exact_offset(self):
        raw = bytearray(8192)
        door = actor(10, 'Objects.BossDoor')
        panel = actor(20, 'Objects.BossDoorSprite')
        door['visible'] = None
        panel.update(visible=False, position=[0, -65536])
        panel['state']['parent'] = 10
        data = check(raw, door, panel)
        self.assertEqual(1, data['withoutSlot']['unresolvedPanel'])
        self.assertEqual(1, data['roles']['doorPanel.position']['unavailable'])
        panel['nativeActor'] = dict(doorIndex=10)
        data = check(raw, door, panel)
        self.assertEqual(1, data['withoutSlot']['doorPanel'])
        self.assertEqual(1, data['roles']['doorPanel.position']['equal'])
        panel['position'][0] += 1
        self.assertEqual(1, check(raw, door, panel)['roles']['doorPanel.position']['different'])
        duplicate = actor(21, 'Objects.BossDoorSprite')
        duplicate['nativeActor'] = dict(doorIndex=10)
        data = check(raw, door, panel, duplicate)
        self.assertEqual(2, data['withoutSlot']['unresolvedPanel'])
        door['state']['alive'] = False
        self.assertEqual(1, check(raw, door, panel)['withoutSlot']['unresolvedPanel'])

    def test_projected_fields_do_not_absorb_unknowns_or_lie_about_missing_clocks(self):
        raw = bytearray(8192)
        raw[0xBA9], raw[0xBCF], raw[0x1F9A], raw[0x1F81] = 2, 15, 16, 2
        raw[0x1E8D:0x1E8F] = (1452).to_bytes(2, 'little')
        hp = actor(4, 'HUD.PlayerHealthHUD')
        hp['nativeActor'] = dict(value=15 << 16, capacity=16 << 16)
        marker = actor(5, 'Checkpoint')
        marker['nativeActor'] = dict(point=2, current=True)
        bg = actor(6, 'Logical.BackgroundFollow')
        bg['nativeActor'] = dict(enabled=True, scroll=[1452 << 16, 0], offset=[0, 0])
        data = check(raw, hp, marker, bg)
        for name in ('health.value', 'health.capacity', 'checkpoint.point', 'background.scroll', 'background.offset'):
            self.assertEqual(1, data['roles'][name]['equal'], name)
        bg['nativeActor']['scroll'][1] += 1
        marker['nativeActor'] = None
        hp['nativeActor']['value'] = True
        data = check(raw, hp, marker, bg)
        self.assertEqual(1, data['roles']['background.scroll']['different'])
        self.assertEqual(1, data['roles']['checkpoint.point']['unavailable'])
        self.assertEqual(1, data['roles']['health.value']['different'])
        self.assertEqual(3, data['managed']['withoutSlot'])

    def test_background_mode_is_independent_of_scroll_and_unreviewed_rises(self):
        raw = bytearray(8192)
        raw[0xBA9] = raw[0x1E49] = 2
        raw[0x1E94:0x1E96] = (-128).to_bytes(2, 'little', signed=True)
        bg = actor(6, 'Logical.BackgroundFollow')
        bg['nativeActor'] = dict(enabled=True, scroll=[0, 0], offset=[0, -128 << 16])
        for mode, name in ((2, 'Half'), (4, 'Full'), (12, 'Hold'), (14, 'HalfX')):
            raw[0x1E89] = mode
            bg['nativeActor']['mode'] = name
            roles = check(raw, bg)['roles']
            self.assertEqual(1, roles['background.mode']['equal'])
            self.assertEqual(1, roles['background.offset']['equal'])
        raw[0x1E89] = 4
        roles = check(raw, bg)['roles']
        self.assertEqual(1, roles['background.mode']['different'])
        self.assertEqual(1, roles['background.scroll']['equal'])
        raw[0x1E89] = 6
        self.assertEqual(1, check(raw, bg)['roles']['background.mode']['unavailable'])
        raw[0x1E89] = 14
        bg['nativeActor']['enabled'] = False
        self.assertEqual(1, check(raw, bg)['roles']['background.mode']['unavailable'])
        bg['nativeActor'].pop('mode')
        bg['nativeActor']['enabled'] = True
        self.assertEqual(1, check(raw, bg)['roles']['background.mode']['unavailable'])

    def test_generation_is_independent_of_recycled_index_and_held_age_is_observed(self):
        coverage = Coverage(details=True)
        control = Inventory(observer=coverage.observe)
        for frame in range(4):
            menu = actor(7, 'HUD.PauseSettingsHUD')
            menu['state'].update(spawning=True, alive=False)
            menu['timers'] = dict(age=0)
            row = host(menu)
            row['frame'] = frame
            row['entities'] = {f'entity:7:{1 if frame < 2 else 2}': menu}
            control.observe(frame, row, bytes(8192))
        data = coverage.report(control.report()['actorComparison'])
        self.assertEqual(2, data['managed']['identities'])
        self.assertEqual(2, data['managed']['unchangedAge'])
        self.assertEqual(2, len(data['registrations']))
        self.assertEqual(4 * 110, data['nativeOutcomes']['records'])
        self.assertEqual(4 * 8192, data['memory']['samples'])

    def test_receipt_digest_still_required_with_coverage_enabled(self):
        raw = bytes(8192)
        row = host(bank())
        body = json.dumps(row).encode() + b'\n'
        receipt = dict(status='compared', game='x1', movieSha256=row['movieSha256'], core=row['core'],
                       romSha1='C65216760BA99178100A10D98457CF11496C2097', inputs=0, observedStates=1,
                       comparedStates=1, wholeSceneParity=False, traceSha256=hashlib.sha256(body).hexdigest(),
                       sceneSha256=hashlib.sha256(raw).hexdigest())
        with TemporaryDirectory() as path:
            trace, scene = Path(path) / 'trace.gz', Path(path) / 'scene.bin'
            trace.write_bytes(gzip.compress(body))
            scene.write_bytes(raw)
            self.assertNotIn('coverage', audit(trace, scene, receipt))
            data = audit(trace, scene, receipt, coverage=True)
            self.assertFalse(data['coverage']['wholeSceneParity'])
            self.assertEqual(16, data['coverage']['storage']['item']['records']['equal'])
            with self.assertRaises(ValueError):
                audit(trace, scene, dict(receipt, traceSha256='0'*64), coverage=True)


if __name__ == '__main__':
    unittest.main()
