"""The original census must remain independent of managed scene emission."""
import copy
import hashlib
import os
from pathlib import Path
from tempfile import TemporaryDirectory
import unittest
from zipfile import ZipFile

from verified_movies import ROOT, claims, digest
import x1_native_census as census


def sample(*slots):
    data = bytearray(8192)
    for address, status, phase, selector in slots:
        data[address:address + 2] = bytes((status, phase))
        data[address + 10] = selector
    return data


def scan(*frames):
    return census.measure(b''.join(frames), len(frames) - 1, 'f' * 64)


class NativeCensusTests(unittest.TestCase):
    def test_fixed_banks_pending_negative_held_and_unknown_all_count(self):
        self.assertEqual(len(census.SLOTS), 110)
        self.assertEqual(sum(size for _, size in census.SLOTS.values()), 0x1E08 - 0x0C38)
        data = sample((0xC78, 1, 1, 0), (0xC98, 1, 0, 1), (0xE18, 0x81, 2, 3),
                      (0xE68, 1, 0, 0xFF), (0x1228, 1, 0, 0), (0x1428, 1, 0, 0x27),
                      (0x1628, 1, 0, 1), (0x1CE8, 1, 0, 9), (0x1DF8, 1, 0, 0x11))
        data[0x1F13:0x1F1A] = bytes([1] * 7)
        report, details = scan(data, data)
        self.assertEqual(report['occupied'], 18)
        self.assertEqual(report['activeByBank'], {bank: 2 for bank, _ in census.SLOTS.values()})
        self.assertEqual(report['unclassified'], ['enemy/FF', 'vehicle/03'])
        frames = details['inventory']['frames']
        self.assertEqual(len(set(frames[0]['entities'])), 9)
        self.assertEqual(frames[1]['entities'], frames[0]['entities'])
        self.assertEqual(frames[0]['nonSpatial'], ['event:1DF8:11@0'])
        self.assertNotIn('noTimers', frames[0])
        self.assertFalse(report['complete'])
        self.assertFalse(claims(details))

    def test_retention_reuse_and_selector_boundaries(self):
        effect = sample((0x1928, 1, 1, 0x1F))
        moving = effect.copy()
        moving[0x1928] = 0x81
        moving[0x1933] = 7  # mutable parameter
        changed = sample((0x1928, 1, 1, 0x25))
        empty = sample((0x1928, 0, 0, 0x25))
        report, details = scan(effect, moving, changed, empty, changed)
        ids = [frame['entities'] for frame in details['inventory']['frames']]
        self.assertEqual(ids, [['effect:1928:1F@0']] * 2 + [['effect:1928:25@2'], [], ['effect:1928:25@4']])
        self.assertEqual(report['selectorChanges'], [[2, '1928']])
        self.assertEqual(report['retained'], 1)
        self.assertEqual(report['candidateSha256'], digest(details['inventory']))

    def test_inactive_bytes_do_not_create_actors_or_disappear(self):
        free = sample()
        blocked = sample((0x1928, 0, 1, 0x24))
        retired = sample((0x1928, 0, 0, 0x24))
        changed = retired.copy()
        changed[0x1928 + 31] = 1
        report, details = scan(free, blocked, retired, changed)
        self.assertEqual(report['blocked'], 1)
        self.assertEqual(report['retained'], 2)
        self.assertEqual(report['vacantWrites'][-1], [3, '1928', '24', [31]])
        self.assertEqual(report['occupied'], 0)
        self.assertTrue(all(not f['entities'] for f in details['inventory']['frames']))
        original, _ = scan(free, blocked, retired, retired)
        self.assertNotEqual(original['inactiveSha256'], report['inactiveSha256'])
        self.assertEqual(original['candidateSha256'], report['candidateSha256'])

    def test_marker_promotes_without_losing_identity_and_patch_reuses_slot(self):
        marker = sample((0x1D08, 1, 0, 0), (0x1D18, 1, 0, 0x18))
        region = marker.copy()
        region[0x1D09] = 2
        patch = sample((0x1D08, 1, 1, 0x1B))
        patch[0x1D14:0x1D16] = bytes((2, 0xFA))  # patch 2, stale high byte
        report, details = scan(marker, region, patch, patch, sample(), patch)
        frames = details['inventory']['frames']
        self.assertEqual(frames[0]['entities'], frames[1]['entities'])
        self.assertNotIn('nonSpatial', frames[0])
        self.assertEqual(frames[2]['entities'], frames[3]['entities'])
        self.assertNotEqual(frames[2]['entities'], frames[5]['entities'])
        for frame in frames[:4]:
            self.assertEqual(frame['entities'], frame['nonAnimated'])
            self.assertEqual(frame['entities'], frame['noHealth'])
        self.assertEqual(census.expand(report), details['inventory'])

    def test_heart_signal_outlives_pool_holds_without_an_extra_actor(self):
        held = sample((0x1628, 0x81, 2, 0x0B))
        held[0x162A] = held[0x1F3B] = 6
        held[0x1633] = held[0x1F9C] = 32
        held[0x1F13:0x1F19] = bytes([1] * 6)
        restored = held.copy()
        restored[0x1628:0x162A] = bytes((1, 4))
        restored[0x1F13:0x1F19] = bytes(6)
        report, _ = scan(held, restored, sample())
        self.assertEqual(report['occupied'], 2)
        self.assertEqual(report['controls'][0]['heartOwner'], 'item:1628:0B@0')
        self.assertEqual(report['controls'][1], {'frame': 1, 'holdMask': 0})
        self.assertIsNone(report['controls'][2]['heartOwner'])
        restored[0x1628] = 0
        with self.assertRaises(ValueError):
            scan(held, restored)

    def test_placement_requires_an_owner_marker_and_matching_event(self):
        placed = sample((0x0E68, 1, 0, 0x36), (0x1D08, 1, 1, 0x1B), (0x1628, 1, 0, 1))
        for slot in (0x0E68, 0x1D08, 0x1628):
            placed[slot + 12:slot + 14] = bytes((2, 0xFA))
        events = [dict(index=0, type=3, id=0x36, subtype=0, x=0, y=0)]
        report, _ = scan(placed)
        proof = census.origins(report, placed, events)
        self.assertEqual(proof['placements'], {'enemy:0E68:36@0': 0})
        self.assertEqual(proof['pendingMarkers'], 1)
        for key in ('x', 'id', 'subtype', 'type', 'index'):
            with self.subTest(key=key), self.assertRaises(ValueError):
                census.origins(report, placed, [dict(events[0], **{key: 9})])

    def test_linked_mount_and_detached_rotor(self):
        data = sample((0x0E68, 1, 2, 0x16), (0x0EA8, 1, 4, 0x17), (0x1928, 1, 4, 0x1F))
        data[0x0E68 + 12:0x0E68 + 14] = bytes((2, 0xFA))
        data[0x0EA8 + 11] = 0x80
        data[0x0EA8 + 51:0x0EA8 + 53] = bytes((0x68, 0x0E))
        data[0x0E68 + 51:0x0E68 + 54] = bytes((0xA8, 0x0E, 1))
        events = [dict(index=0, type=3, id=0x16, subtype=0, x=90, y=30)]
        report, _ = scan(data)
        proof = census.origins(report, data, events)
        self.assertEqual(proof['mountedCannon'], 1)
        self.assertEqual(proof['attachedRotor'], 0)
        self.assertEqual(proof['detachedRotor'], 1)
        data[0x0E68 + 53] = 0
        with self.assertRaises(ValueError):
            census.origins(report, data, events)

    def test_capture_binding_requires_raw_archive_revision_and_input_count(self):
        with TemporaryDirectory() as folder:
            path = Path(folder, 'source.bk2')
            with ZipFile(path, 'w') as archive:
                archive.writestr('Header.txt', f'Platform SNES\nCore BSNESv115+\nemuVersion 2.11\n'
                                                f'SHA1 {census.REVISION}\nStartsFromSavestate True\n')
                archive.writestr('Input Log.txt', '|1|\n')
            meta = dict(movie_sha256=hashlib.sha256(path.read_bytes()).hexdigest(),
                        rom_sha1=census.REVISION, frames=1, core='BSNESv115+')
            census.verify_movie(path, meta)
            for key, value in [('frames', 2), ('rom_sha1', 'a' * 40), ('core', 'other'), ('movie_sha256', 'f' * 64)]:
                with self.subTest(key=key), self.assertRaises(ValueError):
                    census.verify_movie(path, dict(meta, **{key: value}))

    def test_trace_requires_every_raw_byte_and_column(self):
        data = sample()
        row = b'frame,lag,fields\r\n0,0,' + b','.join([b'0'] * 27) + b'\r\n'
        sha = hashlib.sha256(row).hexdigest()
        census.verify_trace(row, data, sha)
        with self.assertRaises(ValueError):
            census.verify_trace(row.replace(b'\r\n', b'\n'), data, sha)
        data[0xE43] = 1  # even the inactive vehicle contact is sampled
        with self.assertRaises(ValueError):
            census.verify_trace(row, data, sha)

    def test_length_and_interval_failures(self):
        with self.assertRaises(ValueError):
            census.measure(bytes(8192), 1, 'f' * 64)
        with self.assertRaises(ValueError):
            census.measure(bytes(8193), 0, 'f' * 64)
        report, _ = scan(sample((0x1D08, 1, 2, 0)))
        for span in [['1D08', '11', 0, 0], ['1D09', '11', 0, 0], ['1D18', '11', 0, 1]]:
            bad = copy.deepcopy(report)
            bad['runs'].append(span)
            with self.assertRaises(ValueError):
                census.expand(bad)

    def test_all_published_id_sets_round_trip(self):
        manifest = census.read_json(census.MANIFEST)
        self.assertFalse(manifest['complete'])
        self.assertFalse(claims(manifest))
        cases = manifest['captures']
        self.assertEqual(len(cases), 4)
        self.assertEqual(len({c['movieSha256'] for c in cases}), 4)
        for c in cases:
            with self.subTest(movie=c['movie']):
                inventory = census.expand(c)
                self.assertEqual(len(inventory['frames']), c['inputs'] + 1)
                self.assertEqual(digest(inventory), c['candidateSha256'])
                self.assertEqual(sum(len(x['entities']) for x in inventory['frames']), c['occupied'])
                self.assertEqual(sum(c['activeByBank'].values()), c['occupied'])
                self.assertEqual(sum(c[k] for k in ('occupied', 'zero', 'retained', 'blocked')),
                                 110 * (c['inputs'] + 1))

    def test_retained_and_optional_private_captures(self):
        expected = census.read_json(census.MANIFEST)['captures']
        intro = os.getenv('XSHARP_TEST_X1_INTRO_CAPTURES')
        for source, record in zip(census.SOURCES, expected, strict=True):
            with self.subTest(movie=record['movie']):
                meta = census.metadata(ROOT, source)
                self.assertEqual(meta['movie_sha256'].lower(), record['movieSha256'])
                self.assertEqual(meta['scene_sha256'].lower(), record['sceneSha256'])
                self.assertEqual(meta['trace_sha256'].lower(), record['traceSha256'])
                self.assertEqual(meta['movie'], record['movie'])
                self.assertEqual(meta['frames'], record['inputs'])
                if source[1] and not intro:
                    continue
                actual, _ = census.inspect(ROOT, source, Path(intro) if intro else None)
                self.assertEqual(actual, record)


if __name__ == '__main__':
    unittest.main()
