"""P02/P04. Run two managed charge helpers against six private X3 observations."""
import argparse
import os
from pathlib import Path

from native_x3_catfish_scenes import SCENES, load_scene


PROGRAM = r"""
using System;
using XSharp.Engine.Content;
using XSharp.Engine.Players;

int stage = 0, age = 0, clock = 0;
while (Console.ReadLine() is string record)
{
    var v = Array.ConvertAll(record.Split(' '), int.Parse);
    if (v[0] == 0)
    {
        stage = 0;
        age = v[4];
    }
    if (v[0] == 0 || v[1] != clock)
    {
        var charge = new SnesBusterChargeControl.State((byte)v[2], (byte)v[3], 0, 0, 0);
        int previous = stage;
        stage = NativeChargeParticles.Stage(OriginalGame.X3, previous, charge);
        if (v[0] != 0)
            age = stage == 0 || previous == 0 ? 0 : age + 1;
    }
    clock = v[1];
    Console.WriteLine($"{stage} {NativeChargeParticles.Image(age)}");
}
"""


def control(directory, root):
    from managed_clock_control import run_control

    records = []
    checks = []
    inherited = 0
    for name in SCENES:
        scene = load_scene(root, name)
        for t in range(len(scene)):
            row = scene.sample(t)
            active = bool(row[0x0B48])
            stage = row[0x0B5E] - 0x6E if active else 0
            image = row[0x0B5F] & 127 if active else None
            initial = 0
            if t == 0 and active:
                # Recover the starting age modulo 22 exactly once per
                # inherited effect. Subsequent expected images are withheld.
                initial = (image + 21) % 22
                inherited += 1
            records.append(f"{t} {row[0x09CC]} {row[0x0A2F]} {row[0x0A30]} {initial}")
            checks.append((name, t, stage, image))
    output = run_control(directory, PROGRAM, records)
    active = 0
    for (name, t, stage, image), line in zip(checks, output, strict=True):
        managed_stage, managed_image = map(int, line.split())
        if stage != managed_stage or (image is not None and image != managed_image):
            raise AssertionError(f"{name} t{t} managed stage/image {line}, observed {stage} {image}")
        active += image is not None
    if (len(checks), active, inherited) != (11455, 2808, 2):
        raise AssertionError("Unexpected X3 charge coverage")
    print(f"{len(checks)} presence and stage checks, {active} active images including {inherited} inherited ages")


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("directory", type=Path, help="Directory containing XSharp.dll and XSharpShared.dll")
    control(parser.parse_args().directory.resolve(), os.environ["XSHARP_TEST_X3_CAPTURES"])
