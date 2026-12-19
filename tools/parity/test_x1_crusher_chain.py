import unittest

from x1_crusher_chain import audit_crusher_burst, audit_crusher_chain


class CrusherChainTests(unittest.TestCase):
    def setUp(self):
        self.frame = memoryview(bytearray(8192))
        # Initialized, still hidden, and retaining +$0B and the X fraction.
        self.z = self.frame[0x1948:0x1968]
        self.z[:] = bytes.fromhex('01010000c04206002001110100fa0080002b06082ab320906000681200027800')
        self.link = dict(type='CrusherChain', effectSlot=1, Spawning=False, MarkedToRemove=False,
                         x=0x0642C0 << 8, y=288 << 16, sprite=dict(Visible=False),
                         crusherAnimation=dict(ScriptAddress=0xB32A, Remaining=8, Flags=128, Frame=16))

    def test_hidden_link_keeps_its_own_slot_fractions_and_animation(self):
        self.assertEqual(audit_crusher_chain([self.link], self.frame), dict(
            crusherChainAllocation=True, crusherChainPosition=True,
            crusherChainAnimation=True, crusherChainVisibility=True))
        self.z[11] = 5
        self.z[14] = 1
        self.assertTrue(all(audit_crusher_chain([self.link], self.frame).values()))
        for obj, key, metric in [
                (self.link, 'effectSlot', 'Allocation'), (self.link, 'Spawning', 'Allocation'),
                (self.link, 'x', 'Position'), (self.link, 'y', 'Position'),
                (self.link['sprite'], 'Visible', 'Visibility'),
                *((self.link['crusherAnimation'], k, 'Animation') for k in self.link['crusherAnimation'])]:
            with self.subTest(key=key):
                before = obj[key]
                obj[key] = before + 1
                self.assertFalse(audit_crusher_chain([self.link], self.frame)['crusherChain' + metric])
                obj[key] = before

    def test_individual_links_cannot_exchange_positions_or_multiply(self):
        self.frame[0x1928:0x1948] = self.z
        self.frame[0x1928 + 4] = 0
        other = dict(self.link, effectSlot=0, x=1602 << 16)
        self.assertTrue(all(audit_crusher_chain([self.link, other], self.frame).values()))
        self.assertFalse(audit_crusher_chain([other] * 2, self.frame)['crusherChainAllocation'])
        other['x'], self.link['x'] = self.link['x'], other['x']
        result = audit_crusher_chain([other, self.link], self.frame)
        self.assertTrue(result['crusherChainAllocation'])
        self.assertFalse(result['crusherChainPosition'])

    def test_pending_link_does_not_use_stale_script(self):
        self.z[1] = 0
        self.assertFalse(audit_crusher_chain([self.link], self.frame)['crusherChainAllocation'])
        self.link.update(Spawning=True, sprite=None, crusherAnimation=None)
        self.assertTrue(all(audit_crusher_chain([self.link], self.frame).values()))
        self.assertFalse(any(audit_crusher_chain([], self.frame).values()))

    def test_burst_selector_terminal_pose_and_slot_release(self):
        z = self.frame[0x1968:0x1988]
        z[:] = bytes.fromhex('01010000001007003001100011fa8180002b040620b3208e6000a81200007800')
        burst = dict(type='CrusherBurst', effectSlot=2, Spawning=False, MarkedToRemove=False,
                     x=1808 << 16, y=304 << 16, sprite=dict(Visible=True),
                     crusherAnimation=dict(ScriptAddress=0xB320, Remaining=6, Flags=128, Frame=14))
        actors = [burst, self.link]
        self.assertTrue(all(audit_crusher_chain(actors, self.frame).values()))
        self.assertEqual(audit_crusher_burst(actors, self.frame), dict(
            crusherBurstAllocation=True, crusherBurstPosition=True,
            crusherBurstAnimation=True, crusherBurstVisibility=True))
        burst['MarkedToRemove'] = True
        self.assertFalse(any(audit_crusher_burst(actors, self.frame).values()))
        z[11] = 0x0B  # Another $10 transient, not this controller.
        self.assertIsNone(audit_crusher_burst(actors, self.frame))
        z[11] = z[0] = 0
        self.assertIsNone(audit_crusher_burst(actors, self.frame))
        burst['MarkedToRemove'] = False
        self.assertFalse(any(audit_crusher_burst(actors, self.frame).values()))


if __name__ == '__main__':
    unittest.main()
