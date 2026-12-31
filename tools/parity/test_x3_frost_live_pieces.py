"""ENG-20261231-01. Compare the compiled X3 small-effect owners to the private Frost Shield capture."""

from hashlib import sha256
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import managed_x3_frost_piece as host
from managed_clock_control import run_control
from managed_x3_frost_piece_reservations import DEATHS, RECOIL


BUILD = os.getenv("XSHARP_TEST_X3_FROST_LIVE")
SOURCES = (*RECOIL, "XSharp/Engine/Entities/Effects/X3RecoilSpark.cs",
           "XSharp/Engine/NativeX3HealthRecovery.cs")


def live_program():
    """Use the measured input and slot trace without the reservation experiment's injected claims."""
    code = host.program()
    # The historical profile knows $0B/01 but predates the separate $0B/00 owner.
    # Initialize new $02/05 actors exactly as the normal late-spawn pass does.
    # Calling DoFrame on their birthday would consume one of the 22 updates.
    for anchor, replacement in (
        ("or X3DashDust or X3WeaponImpact", "or X3RecoilSpark or X3DashDust or X3WeaponImpact"),
        ("                        else Activate(chip);",
         """                        else if (chip is X3SmallExplosionEffect or X3RecoilSpark && !chip.Alive && chip.Spawning)
                            Spawn(chip);
                        else Activate(chip);"""),
    ):
        if code.count(anchor) != 1:
            raise ValueError("Unexpected effect pass in the Frost Shield host")
        code = code.replace(anchor, replacement)
    return code


@unittest.skipUnless(BUILD and host.probe.ROOT and os.getenv(host.probe.INITIAL) and os.getenv("XSHARP_TEST_ROM_X3"),
                     "Requires a local Release test build, X3 USA, Frost Shield and initial WRAM")
class FrostLiveOwners(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        root = host.probe.asm.ROOT
        build = Path(BUILD).resolve(strict=True)
        image = host.probe.asm.load_game("X3")
        cls.scene = host.probe.load_scene(host.probe.ROOT, host.probe.FROST)
        # Check this checkout against the compiled PDBs. Leave historical receipts untouched.
        symbols = [name + " " + sha256((root / name).read_bytes()).hexdigest() for name in SOURCES]
        records = [str(build), str(len(symbols)), *symbols, host.inputs(image, cls.scene)]
        cls.visits, cls.changes = host.decode(run_control(build, live_program(), records, x3_enemies=True))

    def test_fragment_slots_and_both_coordinates_at_full_precision(self):
        self.assertEqual(tuple(self.visits), tuple(range(13, 5516)))
        for t, current in host.observed(self.visits, run_held=True).items():
            self.assertEqual(current, host.active(self.scene.sample(t)), t)

    def check_owner(self, t, kind, selector, subtype):
        change, = [r for r in self.changes if r.t == t and r.header and r.kind == kind]
        slot = change.slot
        memory = self.scene.sample(t)
        self.assertEqual((memory[slot + 10], memory[slot + 11]), (selector, subtype), t)
        self.assertEqual((change.x, change.y), (memory[slot + 4], memory[slot + 7]), t)
        self.assertFalse(self.scene.sample(t - 1)[slot], t)
        release = next(r.t for r in self.changes if r.t > t and r.slot == slot and not r.header)
        for visit in range(t, release):
            row = self.scene.sample(visit)
            self.assertTrue(row[slot], visit)
            self.assertEqual((row[slot + 10], row[slot + 11]), (selector, subtype), visit)
        self.assertFalse(self.scene.sample(release)[slot], release)

    def test_thirteen_crablaster_deaths_reserve_an_explosion_after_the_four_pieces(self):
        for t in DEATHS:
            with self.subTest(t=t):
                rows = [r for r in self.changes if r.t == t and r.header and
                        r.kind in ("CrablasterShellPiece", "X3SmallExplosionEffect")]
                self.assertEqual([r.kind for r in rows], ["CrablasterShellPiece"] * 4 + ["X3SmallExplosionEffect"])
                self.check_owner(t, "X3SmallExplosionEffect", 2, 5)

    def test_two_player_markers_reserve_tracking_sparks(self):
        births = [r.t for r in self.changes if r.header and r.kind == "X3RecoilSpark"]
        self.assertEqual(births, [3187, 3565])
        for t in births:
            self.check_owner(t, "X3RecoilSpark", 11, 0)
