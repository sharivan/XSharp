"""Keep Ride Armor landing shake separate from unshaken camera errors."""
import unittest

from audit_x1_penguin_ride import ride_camera_differences


class RideCameraTests(unittest.TestCase):
    def setUp(self):
        self.memory = bytearray(4 * 8192)
        self.rows = [dict(original_camera_x='4663', xsharp_camera_x='4663', render_camera_x='4663',
                          original_camera_y='734', xsharp_camera_y='734', render_camera_y='734')
                     for _ in range(3)]
        # Offset one section into a joined reference. The landing is visible
        # on the first of two updates with the shake counter still running.
        self.rows[1].update(original_camera_y='736', render_camera_y='736')
        for i, remaining, phase in ((2, 8, 0), (3, 7, 1)):
            self.memory[i * 8192 + 0x1E7A] = remaining
            self.memory[i * 8192 + 0x1E83] = 2
            self.memory[i * 8192 + 0x1E85] = phase

    def test_landing_shake_matches_both_cameras(self):
        self.assertEqual(ride_camera_differences(self.memory, self.rows, 1), {
            'tracking_camera_x': None, 'tracking_camera_y': None,
            'render_camera_x': None, 'render_camera_y': None})

    def test_independent_render_and_tracking_errors_use_section_indices(self):
        self.rows[0]['xsharp_camera_x'] = '4664'
        self.rows[1]['render_camera_y'] = '734'
        self.rows[2]['xsharp_camera_y'] = '732'
        self.assertEqual(ride_camera_differences(self.memory, self.rows, 1), {
            'tracking_camera_x': 0, 'tracking_camera_y': 2,
            'render_camera_x': None, 'render_camera_y': 1})

    def test_expired_shake_does_not_hide_displaced_tracking(self):
        self.memory[2 * 8192 + 0x1E7A] = 0
        self.assertEqual(ride_camera_differences(self.memory, self.rows, 1)['tracking_camera_y'], 1)

    def test_assisted_legacy_csv_has_no_render_data(self):
        for row in self.rows:
            del row['render_camera_x'], row['render_camera_y']
        self.assertEqual(ride_camera_differences(self.memory, self.rows, 1, render=False), {
            'tracking_camera_x': None, 'tracking_camera_y': None})
