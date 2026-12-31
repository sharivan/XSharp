"""B408. Compare numeric X2 impact commands and actor state on a compiled duel visit."""
from pathlib import Path
import os
import json

from managed_clock_control import run_control
from managed_field_symbols import SANDBOX_CHECK, sandbox_documents
from native_x2_sigma_descent import PACKAGE_HASH
import native_x2_zero_receiver as cpu
from linux_movie_audit import require


DEST = cpu.DEST.with_name("b408-zero-receiver-host.md")
BUILD = "XSHARP_TEST_X2_SHAFT_BUILD"
PATHS = (
    "XSharp.Tests/PackagedStage.cs",
    "XSharp.Tests/NativeLevelAnimationTests.cs",
    "XSharp.Tests/X2FinalRouteTests.cs",
    "XSharp.Bosses.X2/Controllers/X2FinalZeroControl.cs",
    "XSharp.Bosses.X2/Controllers/X2FinalZeroControl.Combat.cs",
    "XSharp.Bosses.X2/Controllers/CrystalSnailContact.cs",
    "XSharp.Bosses.X2/X2FinalZero.cs",
    "XSharp.Bosses.X2/X2HunterBody.cs",
    "XSharp/Engine/BaseEngine.cs",
    "XSharp/Engine/NativeSounds.cs",
    "XSharp/Engine/PlayerX2ArmBuster.cs",
    "XSharp/Engine/PlayerWeapons.cs",
    "XSharp/Engine/Entities/Sprite.cs",
    "XSharp/Engine/Entities/Enemies/Enemy.cs",
    "XSharp/Engine/Entities/SnesObjectPoolController.cs",
    "XSharp/Engine/Entities/SnesObjectPoolController.X2Weapons.cs",
    "XSharp/Engine/Entities/Weapons/Weapon.cs",
    "XSharp/Engine/Entities/Weapons/BusterLemon.cs",
    "XSharp/Engine/Entities/Weapons/X2SpecialWeapon.cs",
    "XSharp/Engine/Entities/Weapons/X2SpeedBurnerWeapon.cs",
    "XSharp/Engine/Entities/Weapons/X2StoredBuster.cs",
    "XSharp/Engine/Entities/PlayerGunOrigin.cs",
    "XSharpShared/Engine/Players/X2/X2BusterControl.cs",
    "XSharpShared/Engine/Players/X2/X2SpeedBurnerControl.cs",
)

PROGRAM = r"""
#nullable disable
#pragma warning disable CS0219
using System.Security.Cryptography;
using System.Text.Json;
using XSharp.Bosses.X2;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Levels;
using XSharp.Math.Fixed.Geometry;
using Phase = XSharp.Bosses.X2.X2FinalZeroControl.Phase;
using Attack = XSharp.Bosses.X2.X2FinalZeroControl.Attack;
PREAMBLE

AppContext.SetData("APP_CONTEXT_BASE_DIRECTORY", directory + Path.DirectorySeparatorChar);
var testRoot = tests.GetType("XSharp.Tests.NativeLevelAnimationTests");
string root = (string)testRoot.GetProperty("Root", hidden).GetValue(null);
string filePath = Path.Combine(root, "XSharp.LevelSandbox/Assets/Levels/X2/05.xlevel");
if (Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(filePath))) != Console.ReadLine())
    throw new InvalidDataException("Unexpected stage 5 package");
var type = tests.GetType("XSharp.Tests.PackagedStage");

void Sample(int id, int hp, int flash, int action)
{
    using var holder = (IDisposable)Activator.CreateInstance(type, true, false, true);
    var game = (BaseEngine)type.GetProperty("Game", instance).GetValue(holder);
    type.GetMethod("LoadX2", instance).Invoke(holder, new object[]{5, (ushort)0, true, StageVariant.X2Final});
    var step = type.GetMethod("Tick", instance).CreateDelegate<Action<Keys>>(holder);
    var actor = game.Entities.OfType<X2FinalZero>().Single();
    for (int i = 0; i < 370; i++) step(Keys.NONE);
    var p = game.Player;
    p.Origin = (3410, 440);
    game.Camera.LeftTop = (3282, 272);
    for (int i = 0; i < 450; i++) step(Keys.NONE);
    int t = 0;
    for (; t < 2000 && actor.Control.State != Phase.Fight; t++)
    {
        foreach (var hud in game.Entities.OfType<X2CapsuleDialogueHUD>()) hud.InputOverride = Keys.START;
        step(actor.Control.State == Phase.Waiting ? Keys.RIGHT : Keys.NONE);
    }
    var control = actor.Control;
    if (control.State != Phase.Fight || control.Health != 32 || actor.Health != 32)
        throw new InvalidDataException("Failed to reach first duel scan");
    if (hp != 32)
    {
        actor.Health = hp;
        control.GetType().GetProperty("Health").SetValue(control, hp);
    }
    if (flash != 0) control.GetType().GetProperty("Flash").SetValue(control, flash);
    if (action != 0) control.GetType().GetProperty("Action").SetValue(control, (Attack)action);

    var codes = new List<object>();
    game.NativeSoundRequested += r =>
    {
        if (r.Command is 0x20 or 0x21 or 0x2A or 0x34)
            codes.Add(new { command = (int)r.Command, body = r.Source == typeof(X2FinalZero).FullName,
                owner = r.Source, hpAtCall = control.Health, rawAtCall = actor.Health.Floor() });
    };
    Weapon shot;
    if (id == 0) shot = game.ShootLemon(p, actor.Origin, false).Target;
    else if (id == 1) shot = game.ShootSemiCharged(p, actor.Origin).Target;
    else
    {
        X2SpeedBurnerWeapon flame = game.Entities.Create<X2SpeedBurnerWeapon>(new
        {
            PlayerOwner = p, GroundFlame = false, Origin = actor.Origin, InitialDirection = Direction.RIGHT
        });
        flame.SpawnInSlot(game.X2WeaponPool());
        shot = flame;
    }
    var slots = game.X2WeaponPool().Pool;
    bool occupied = slots.TryGetOwnedSlot(shot.Index, out var slot);
    step(Keys.NONE);
    int mode = shot switch
    {
        BusterLemon pellet => pellet.X2OriginalState?.Routine ?? -1,
        X2StoredBuster charge => charge.OriginalState.Routine,
        X2SpeedBurnerWeapon fire => fire.OrdinaryState.Routine,
        _ => throw new InvalidDataException()
    };
    var record = new { id, hp, flash, action, mode, t, actor.NativeSlot, occupied, slot = slot.Address,
        shotId = ((INativeWeaponAttack)shot).NativeWeaponIndex,
        state = control.State.ToString(), posture = (int)control.Action, raw = actor.Health.Floor(),
        control.Health, flashOut = control.Flash, control.Receiver, control.Timer, codes };
    Console.WriteLine(JsonSerializer.Serialize(record));
}
Console.WriteLine(JsonSerializer.Serialize(new[]{26, 5, 0}.SelectMany(row => Enumerable.Range(0, 38)
    .Select(col => (int)X2FinalZeroControl.Response(row, col)))));
while (Console.ReadLine() is string line)
{
    int[] v = Array.ConvertAll(line.Split(' '), int.Parse);
    Sample(v[0], v[1], v[2], v[3]);
    GC.Collect();
}
""".replace("PREAMBLE", SANDBOX_CHECK)


def trace(build, cases=cpu.LAUNCHES):
    build = Path(build).expanduser().resolve(strict=True)
    inputs = [*sandbox_documents(build, PATHS, revision=cpu.HOST), PACKAGE_HASH.upper(),
              *(" ".join(map(str, case)) for case in cases)]
    return [json.loads(r) for r in run_control(build, PROGRAM, inputs, x2_gameplay=True, x2_bosses=True, moq=True)]


def launches(image):
    for t, base, _, _ in cpu.fortress_scene(image, 0, 921, player_from=4):
        pass
    require(t == 921 and base.byte(cpu.FIRST+1) == 2, "Duel did not start")
    return {key: cpu.receiver(base, *key) for key in cpu.LAUNCHES}


def compare(image, original, observations):
    matrix, *visits = observations
    require(matrix == [cpu.cell(image, row, col) for row in cpu.ROWS for col in range(38)],
            "Compiled response matrix changed")
    results = {}
    for key, managed in zip(cpu.LAUNCHES, visits, strict=True):
        actual = tuple(managed[name] for name in ("id", "hp", "flash", "action"))
        require(actual == key and managed["shotId"] == key[0], "Unexpected host weapon")
        native = original[key]
        require((managed["t"], managed["NativeSlot"], managed["occupied"], managed["slot"]) ==
                (1117, 0x0DD8, True, 0x10D8), "Different actor or weapon reservation")
        fields = (managed["Receiver"], managed["mode"], managed["posture"], managed["raw"],
                  managed["Health"], managed["flashOut"], managed["state"])
        require(fields == (native.row, native.shot_mode, native.action, native.raw & 127, native.hp & 127,
                           native.clock, "Shattered" if native.body_mode == 8 else "Fight"),
                f"Different contact result {key} {fields}")
        if native.body_mode == 8:
            require(managed["Timer"] == 60, "Different departure timer")
        calls = managed["codes"]
        codes = [event["command"] for event in calls]
        expected = [42] if native.shot_mode == 4 else [33] if key[1] > managed["raw"] else []
        require(codes == expected, "Impact requests changed")
        for e in calls:
            require(e["body"] == (e["command"] == 33), "Different issuer")
            require((e["hpAtCall"], e["rawAtCall"]) == (managed["Health"], managed["raw"]),
                    "Different state at request")
        results[key] = (native, managed, [value for _, value in native.calls], codes)
    return results


def render(image, original, observations):
    checked = compare(image, original, observations)
    lines = []

    def display(codes):
        return ", ".join(f"`{n:02X}`" for n in codes) or "—"

    for (shot, hp, flash, action), (base, host, requests, sent) in checked.items():
        lines.append(f"| `{shot:02X}` | {hp} | `{action:02X}` / {flash} | `{base.row:02X}` | "
                     f"{base.shot_mode} | {host['raw']} / {host['Health']} | {host['state']} | "
                     f"{host['flashOut']} | {display(requests)} | {display(sent)} |")
    matches = sum(expected == observed for _, _, expected, observed in checked.values())
    return f"""# B408. X2 Zero's compiled receiver preserves the decision but changes the request

At `{cpu.HOST}` all 114 response
bytes match the CPU tables. In the eleven controlled cases below
the compiled engine selects the same row and shot mode as the
[CPU probe](b408-zero-receiver.md). It enters retreat on the same
five cases. Only {matches} of 11 impact requests agree. Those are the two
reflections. This comparison covers state and numeric metadata only.

## Matched cases

The host probe runs a fresh `PackagedStage` for each row with
native slots and camera bounds. Load level test X2 stage 5,
checkpoint 0, variant `X2Final` with no recovered parts. Follow
the approach from `X2FinalRouteTests`. Run 370 idle ticks, place
the player at (3410,440) and the camera at (3282,272), then run
450 idle ticks. Starting at T0, hold Right during Waiting and
give Start to the text HUD. The first Fight update is T1117.
The native comparison uses its own clock and first Fight update
at visit 922.

Before that update, set both host HP fields together for reduced
HP tests. For the last two cases set Flash to ten and for the
last case also set Action to Defend. The ordinary 32 HP contacts
use the state reached by the route. Place one normal pellet,
semi-charged shot or ordinary dry Speed Burner at Zero's origin,
using the appropriate game factory or reservation. All eleven
start in `$10D8`. The host body occupies `$0DD8` and the CPU
fixture uses `$0D18`. Run the ordinary collision pass with neutral
input. No hit callback, response function or command is replaced.
These controlled contacts leave muzzle-to-body travel open.

The two HP columns share one cell. The first value compares the
host sprite's HP to CPU `+$27 & $7F` immediately after the
receiver. The second compares host control HP to the low seven
bits after Zero's own decision. Modes are decimal. Weapon ID,
action, row and request are hex. Requests exclude launch codes.

| ID | HP in | Action / Flash in | Row | Shot mode | Raw / control HP | Host phase | Flash out | CPU request | Host request |
|---|---:|---|---|---:|---|---|---:|---|---|
{chr(10).join(lines)}

## Handoff

* The numeric hook `NativeSoundRequested` records commands
  `$20/$21/$2A/$34` with the issuer and both HP fields at the
  call. No external recording or device is used. The two `$2A`
  requests come from the weapon. Each of the eight `$21`
  requests comes from `X2FinalZero`.
* At `X2HunterBody.ScanWeapons` the HP loss is applied before
  the request. At that point the sprite still distinguishes
  2 → 1 from 2 → 0. Both report control HP = 1, timer 60 and
  Shattered. The native first case requests `$20` and the
  depleted case skips it. The probe also checks the 1 → 0
  overkill with a two-point weapon.
* During recovery, row `$05` column `$01` gives zero damage.
  Both trajectories put the shot into mode 8, retain 32 HP
  and decrement the counter to nine. The CPU requests `$20`.
  The compiled branch returns before requesting any impact.
  Merely changing the constant at the loss site would miss
  this case and issue an extra request after depletion.
* The compiled 38-column checks cover rows `$1A/$05/$00`.
  Only columns `$00/$01/$0E` have dynamic host controls here.
  The CPU's `$19/$1A` ordering is covered separately in the
  native report. Keep changes local to the intended receiver
  until the other Hunter classes are checked.

## Reproduction

Use a .NET 9 Release build of the pinned revision in its source
tree. The probe verifies the portable symbol pairs, {len(PATHS)+1} source
documents and the [same level package](b275-sigma-descent-host.md)
as the all-parts route. Set `{BUILD}` to
`XSharp.Tests/bin/Release/net9.0` and `XSHARP_TEST_ROM_X2` to
the private headerless USA image. From `tools/parity` run
`python -B -m unittest test_x2_zero_receiver_host` or regenerate
with `python -B managed_x2_zero_receiver.py --write`.
"""


if __name__ == "__main__":
    import argparse
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--write", action="store_true")
    args = parser.parse_args()
    image = cpu.asm.load_game("X2")
    doc = render(image, launches(image), trace(os.environ[BUILD]))
    if args.write:
        DEST.write_text(doc, encoding="utf-8")
    else:
        print(doc, end="")
