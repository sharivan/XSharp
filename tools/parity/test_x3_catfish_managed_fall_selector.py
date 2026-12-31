"""P04. Isolate XSharp's generic fall row without stepping the weapon selector."""
from collections import Counter
import os
from pathlib import Path
import unittest

import annotated_routines as asm
from native_probe import Probe
from native_x3_catfish_scenes import FROST, load_scene
from native_x3_frost_post import catfish
from test_x3_catfish_managed_air import BIN, ROOT
from test_x3_catfish_managed_landings import DASH, inputs, kinematics, program


def cases(p, scene):
    for first, (start, _, _, _) in DASH.items():
        # Include a later ordinary ascent and fall in the first sequence.
        rows = range(start, 4158 if first == 4130 else 5405)
        for variant in ("full", "restore"):
            yield first, variant, rows, inputs(p, scene, rows, variant)
        direct = range(first - 1, first + 5)
        yield first, "direct", direct, inputs(p, scene, direct, "direct")


OBSERVE = r"""
        if (player.AirPresentation is not { } air)
        {
            Console.WriteLine("-");
            continue;
        }
        bool Gate() => (bool)typeof(Player).GetProperty("UsesX3DashRecoveryFallRow", instance)!.GetValue(player)!;
        var session = engine.GameManager.Context;
        var selected = session.SelectedWeaponId;
        var gate = Gate();
        if (selected == null || engine.SelectedSpecialWeapon == null)
            throw new InvalidOperationException("Expected a selected special weapon");
        bool lastDash = true, noDash = false;
        var previousGun = player.FrostShieldGunPose(ref lastDash);
        var ordinaryGun = player.FrostShieldGunPose(ref noDash);
        bool gotGun = player.TryGetMotionGunOrigin(player.Direction, out var gunOrigin);
        var before = (player.Origin, player.ControllerVelocity, player.Shooting, Timer(),
                      player.NativeChargeGame, player.ArmorAirDashState);
        var values = $"{air.Image} {air.Ticks} {air.Sequence} {air.Index} {previousGun} {ordinaryGun} " +
            $"{player.X3BladeGunPose} {player.X3DrillGunPose}";
        try
        {
            session.SelectedWeaponId = null!;
            var alt = player.AirPresentation!.Value;
            bool alternateGun = player.TryGetMotionGunOrigin(player.Direction, out var otherOrigin);
            values += $" {Gate()} {alt.Image} {alt.Ticks} {alt.Sequence} {alt.Index} " +
                $"{gotGun} {alternateGun} {gunOrigin == otherOrigin} {player.NativeChargeGame}";
        }
        finally
        {
            session.SelectedWeaponId = selected;
        }
        if (air != player.AirPresentation || Gate() != gate ||
            before != (player.Origin, player.ControllerVelocity, player.Shooting, Timer(),
                       player.NativeChargeGame, player.ArmorAirDashState))
            throw new InvalidOperationException("Observation changed player controls");
        Console.WriteLine($"{values} {gate}");
"""


@unittest.skipUnless(ROOT and BIN and os.environ.get("XSHARP_TEST_ROM_X3"),
                     "Requires the X3 USA ROM, private Frost Shield observations and managed assemblies")
class FallSelector(unittest.TestCase):
    def test_selected_and_unselected_special_weapon_use_the_same_recovery_rows(self):
        from managed_clock_control import run_control

        image = asm.load_game("X3")
        p = Probe(image, db=6, d=0x09D8)
        p._ram.update(catfish(image))
        scene = load_scene(ROOT, FROST)
        directory = Path(BIN).resolve(strict=True)
        runs = list(cases(p, scene))
        data = [str(directory)] + [record for *_, record in runs]
        lines = iter(run_control(directory, program(OBSERVE), data))
        examined = Counter()
        for first, variant, rows, _ in runs:
            before = scene.sample(rows.start - 1)
            recovery = []
            for t in rows:
                tag = first, variant, t
                record = next(lines).split()
                extra = next(lines).split()
                row = scene.sample(t)
                self.assertEqual(tuple(map(int, record[3:7])), kinematics(before, row), tag)
                if extra == ["-"]:
                    continue
                examined[variant] += 1
                plain, other = extra[:4], extra[9:13]
                self.assertEqual(extra[13:17], ["True", "True", "True", "X3"], tag)
                self.assertEqual(plain, other, tag)
                self.assertEqual(extra[8], extra[17], tag)
                if extra[17] == "True":
                    recovery.append(t)
                    ticks = str(row[0x09EB])
                    self.assertEqual(record[14], "True", tag)
                    self.assertEqual(record[10], "10", tag)
                    self.assertEqual(row[0x09EF] & 127, 27, tag)
                    self.assertEqual(plain, ["27", ticks, "Falling", "4"], tag)
                    # Previous horizontal, no prior horizontal, blade and drill lookups.
                    self.assertEqual(extra[4:8], ["27", "27", "27", "27"], tag)
                else:
                    self.assertEqual(extra[8], "False", tag)
                    if variant == "restore":
                        self.assertEqual(tuple(map(int, plain[:2])), (row[0x09EF] & 127, row[0x09EB]), tag)
                        if t in (4149, 4150):
                            self.assertEqual(plain[2:], ["ShootFalling", "4"], tag)
                            self.assertEqual(extra[4:8], ["27", "36", "36", "36"], tag)
            self.assertEqual(recovery, [] if variant == "direct" else list(range(DASH[first][1], first)))
        self.assertEqual(examined, {"full": 46, "restore": 46, "direct": 2})
        self.assertIsNone(next(lines, None))


if __name__ == "__main__":
    unittest.main()
