"""P04. Heart Tank and HP restoration, queued release and the first resumed player action."""
from collections import Counter
import os
from pathlib import Path
import unittest

import annotated_routines as asm
from native_x3_catfish_replay import vectors
from native_x3_catfish_scenes import BEGIN, CLIMB, FROST, HEART, NEONS, TORNADO, load_scene, word
from native_x3_catfish_scheduler import TaskProbe, replay_tasks
from test_x3_catfish_managed_air import keys, position, speed, SHIELD
from test_x3_catfish_managed_arm import stock

ROOT = os.environ.get("XSHARP_TEST_X3_CAPTURES")
BIN = os.environ.get("XSHARP_TEST_X3_WALL_MANAGED")
LEGACY = os.environ.get("XSHARP_TEST_X3_PICKUP_999A448E")
ITEM = 0x1518
STARTS = {BEGIN: (), CLIMB: (), HEART: (115,), NEONS: (),
          FROST: (350, 764, 3963, 4036, 4364), TORNADO: ()}


def windows(scene):
    start = None
    for t in range(len(scene)):
        if scene.sample(t)[0x09DA] == 0x18:
            if start is None:
                start = t
        elif start is not None:
            yield range(start, t)
            start = None
    if start is not None:
        raise ValueError("Unexpected partial acquisition")


def cases():
    for name, expected in STARTS.items():
        scene = load_scene(ROOT, name)
        runs = list(windows(scene))
        if tuple(run.start for run in runs) != expected:
            raise AssertionError(f"Unexpected pickups in {name}")
        for run in runs:
            yield scene, run


def active_rows(scene, run):
    """Cover the whole walking bout on either side of the last pickup."""
    first, last = run.start - 1, run.stop
    if scene.sample(first)[0x09DA] == 4:
        while scene.sample(first - 1)[0x09DA] == 4:
            first -= 1
        while scene.sample(last + 1)[0x09DA] == 4:
            last += 1
        if (first, last) != (4343, 4479):
            raise AssertionError("Unexpected walk limits")
    return range(first, last + 1)


def prepare(scene, run, omit=False):
    rows = active_rows(scene, run)
    contact = run.start - 1
    t = contact if rows.start == contact else rows.start - 1
    prior = scene.sample(t)
    start = scene.sample(contact)
    item = start[ITEM + 10]
    if item not in (2, 11):
        raise ValueError("Unexpected pickup type")
    amount = 0 if item == 11 else 2 if start[ITEM + 11] else 8
    shield = word(prior, SHIELD + 0x3A) if prior[0x1F35] else 0
    splits = vectors(scene.name)
    times = [j for j in rows if j not in splits and not (omit and j in run)]
    record = [
        prior[0x09DA], speed(prior, 0x09F2) >> 8, -speed(prior, 0x09F4) >> 8,
        prior[0x09E9] & 64, word(prior, 0x0A34), keys(scene.pad(t)), prior[0x0A2A],
        prior[0x09FF] & 127, prior[0x1FD2], *stock(prior), prior[0x09CC], -1 if omit else amount,
        prior[0x0A28], shield, prior[SHIELD + 1], prior[0x09EF] & 127, prior[0x09EB],
        prior[0x0A27], times.index(contact), prior[0x0A0B],
    ]
    record.extend(keys(scene.pad(j)) for j in times)
    return times, t, " ".join(map(str, record))


PROGRAM = r"""
using System.Reflection;
using System.Runtime.Loader;
using XSharp.Engine;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

string directory = Console.ReadLine()!;
AssemblyLoadContext.Default.Resolving += (context, name) =>
{
    string path = Path.Combine(directory, name.Name + ".dll");
    return File.Exists(path) ? context.LoadFromAssemblyPath(path) : null;
};
var tests = Assembly.LoadFile(Path.Combine(directory, "XSharp.Tests.dll"));
var type = tests.GetType("XSharp.Tests.LadderGapPhysicsTests", true)!;
const BindingFlags instance = BindingFlags.Instance | BindingFlags.NonPublic;
string? line;
while ((line = Console.ReadLine()) != null)
{
    int[] v = Array.ConvertAll(line.Split(' '), int.Parse);
#if X3_PICKUP_WALK
    int reset = v[0];
    v = v[1..];
#endif
    using var suite = (IDisposable)Activator.CreateInstance(type)!;
    var player = (Player)type.GetMethod("PrepareEquippedX3Arms", instance)!.Invoke(
        suite, new object[] { "x3" })!;
    var engine = (BaseEngine)type.GetField("engine", instance)!.GetValue(suite)!;
    var tick = player.GetType().GetMethod("Tick", instance)!;
    void Call(string name, params object[] args) => player.GetType().GetMethod(name, instance)!.Invoke(player, args);
    player.ApplyConsolePhysics(PlayerPhysicsProfile.MegaManX3);
    int prior = v[0];
    engine.PlayerProfile = PlayerProfile.X3;
    engine.HealthCapacity = v[8];
    player.Health = v[7];
    type.GetMethod("Set", instance)!.Invoke(suite, new object[] { "aliveEntities", new EntitySet<Entity>() });
    var fading = typeof(BaseEngine).GetProperty(nameof(BaseEngine.FadingControl))!;
    if (fading.GetValue(engine) == null)
        fading.SetValue(engine, Activator.CreateInstance(fading.PropertyType));
    if (engine.RNG == null)
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.RNG))!.SetValue(engine, new RNG());
    var screen = typeof(BaseEngine).GetMethod("HandleScreenEffects", instance)!;
    var direction = v[3] != 0 ? Direction.RIGHT : Direction.LEFT;
    if (prior == 0)
    {
        player.GetType().GetProperty("WalkingResumeUpdates", instance)!.SetValue(player, v[24]);
        player.Origin = new Vector(225, player.Origin.Y);
        player.Origin += new Vector(0, 95 - player.CollisionBox.Bottom);
        Call("ConfirmFloorContact");
        if (!player.Landed) throw new InvalidOperationException("Expected floor");
    }
    else if (prior == 0x14)
        Call("Dash", direction, 32 - v[6]);
    else
    {
        Call("ClearFloorContact");
        player.Origin = (132, 320);
        if (prior == 6) Call("AscendingJump", 6);
        else Call("Fall");
        Call("SetAirSpeed", FixedSingle.FromSubpixels(v[4]));
    }
    void Restore(string field, int value) => typeof(Player).GetField(field, instance)!.SetValue(player, (byte)value);
    if (prior == 8) Restore("x1FallGunAge", 8 + 4 - v[23]);
    player.Direction = direction;
    X3ChargedFrostShieldControl? held = null;
    bool previous = false;
    if (v[26] == 14)
        type.GetMethod("RegisterFrostShield", instance)!.Invoke(suite, null);
    else if (v[26] != 0)
        throw new InvalidOperationException("Unexpected weapon");
    if (v[20] != 0)
    {
        if (!engine.TryFireSelectedWeapon(player, true)) throw new InvalidOperationException("Expected Frost");
        var shield = engine.Entities.OfType<X3FrostShieldWeapon>().Single();
        shield.CreateResources();
        shield.NotifySpawn();
        shield.PostSpawn();
        held = (X3ChargedFrostShieldControl)typeof(X3FrostShieldWeapon).GetField(
            "charge", instance)!.GetValue(shield)!;
        // Run formation to the measured dry scan timer, then supply the prior contact mode.
        int budget = 500;
        while (held.Phase != 4 || held.Timer != v[20])
        {
            if (--budget <= 0) throw new InvalidOperationException("Expected dry scan");
            held.Step(new(player.Origin, (byte)v[22], v[3] != 0, 0, 0, 0),
                      (_, _) => throw new InvalidOperationException("Unexpected terrain"));
        }
        if (v[21] == 6) held.Contact();
        if (held.Routine != v[21] || !engine.HasPlayerFiringPoseSource(player))
            throw new InvalidOperationException("Expected an attached source");
    }
    player.Velocity = new Vector(FixedSingle.FromSubpixels(v[1]), FixedSingle.FromSubpixels(v[2]));
    if (v[19] < 128)
        type.GetMethod("SetX3FiringTimer", BindingFlags.NonPublic | BindingFlags.Static)!.Invoke(
            null, new object[] { player, System.Math.Min(v[19], Consts.SHOT_DURATION) });
    player.RestoreNativeBusterCharge(new((byte)v[9], (byte)v[10], (byte)v[11], (byte)v[12],
                                           (byte)v[13], (byte)v[14], (byte)v[15], (byte)v[16]));
    player.PushKeys((Keys)v[5]);
    int clock = v[17];
    var start = player.Origin;
    for (int i = 27; i < v.Length; i++)
    {
        engine.BeginEntityUpdateFrame();
        if (i > 27 || v[25] > 0)
        {
            player.AlignX3LogicClock((byte)++clock);
            screen.Invoke(engine, null);
#if X3_PICKUP_WALK
            // Private control after ResumeX3PickupMotion and before the first free player tick.
            if (engine.ResumingX3Pickup && player.WalkingOnly)
            {
                if ((reset & 1) != 0) Restore("x1WalkGunFrame", 0);
                if ((reset & 2) != 0) Restore("x1WalkGunRemaining", 0);
            }
#endif
            if (engine.Freezing || engine.IsPlayerUpdateHeld(player))
                player.PushKeys((Keys)v[i]);
            else
                tick.Invoke(player, new object[] { (Keys)v[i], false });
            if (!engine.Freezing && held != null)
            {
                var gun = player.FrostShieldGunPose(ref previous);
                held.Step(new(player.Origin, gun, v[3] != 0, clock, 0, 0),
                          (_, _) => throw new InvalidOperationException("Unexpected terrain"));
            }
        }
        if (i == 27 + v[25] && v[18] >= 0)
        {
            if (v[18] == 0) engine.StartHeartTankAcquiring();
            else player.Heal(v[18]);
        }
        var d = player.Origin - start;
        var vel = player.Velocity;
        var c = player.NativeBusterChargeState;
        var h = player.HorizontalDashPresentation;
        var image = h?.Image ?? player.AirPresentation?.Image;
        var ticks = h?.Ticks ?? player.AirPresentation?.Ticks;
        if (player.WalkingPresentationIndex is int index)
        {
            image = (byte)(3 + Array.IndexOf(new[] {0,1,3,6,9,12,14,16,19,22},index));
            ticks = player.WalkingPresentationTicks;
        }
        var message = $"{player.State} {engine.DispatchingX3HeartTank} {engine.DispatchingX3HealthRecovery} " +
            $"{engine.Freezing} {engine.IsPlayerUpdateHeld(player)} {engine.ResumingX3Pickup} " +
            $"{player.Health} {engine.HealthCapacity} {c.Counter} {c.Phase} {c.PaletteLevel} " +
            $"{c.PaletteTimer} {c.PaletteIndex} {c.FirstStored} {c.SecondStored} {c.SaberStored} " +
            $"{vel.X.RawValue} {vel.Y.RawValue} {d.X.RawValue} {d.Y.RawValue} " +
            $"{image ?? 255} {ticks ?? 255} {held?.Routine ?? 0} {held?.Timer ?? 0}";
        var shotAge = (int)typeof(Player).GetField("shotFrameCounter", instance)!.GetValue(player)!;
        Console.WriteLine(message + $" {(player.Shooting ? Consts.SHOT_DURATION - shotAge : 255)}");
    }
}
"""


class Writes(TaskProbe):
    def __init__(self, *args, **kwargs):
        self.events = []
        super().__init__(*args, **kwargs)

    def _write(self, addr, value, bits):
        low = addr & 65535
        if low in (0x0A7B, 0x0A28, 0x09DA, 0x09DB, 0x09EC):
            self.events.append((self.trace[-1], low, value & ((1 << bits) - 1)))
        super()._write(addr, value, bits)


@unittest.skipUnless(ROOT, "Requires the six private X3 Catfish recordings")
class Pickups(unittest.TestCase):
    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires X3 USA")
    def test_contact_queue_release_and_resumed_walk_cell(self):
        image = asm.load_game("X3")
        checked, held = 0, 0
        life, capacity, shields, walk = [], [], [], []
        for scene, run in cases():
            rows = active_rows(scene, run)
            prior = scene.sample(run.start - 1)
            saved = prior[0x09DA]
            heart = scene.name == HEART
            for t, p in replay_tasks(image, scene, rows.start, rows.stop - 1, vectors(scene.name), prepare=Writes):
                checked += 1
                r = scene.sample(t)
                contact, release = t == run.start - 1, t == run.stop - 1
                tag = scene.name, t
                self.assertEqual(p.trace.count(0x04AF13), int(t != 4355), tag)
                self.assertEqual(p.trace.count(0x04D0E8), int(contact), tag)
                self.assertEqual(p.trace.count(0x04D130), int(release), tag)
                self.assertEqual(p.trace.count(0x049364), int(t in run), tag)
                self.assertEqual(p.trace.count(0x04D155), int(release and saved == 0x14), tag)
                self.assertEqual(p.trace.count(0x04D15C), int(release and saved != 0x14), tag)
                frozen = run.start - 1 <= t < run.stop - 1
                self.assertEqual(r[0x1F25:0x1F2C], bytes([int(frozen)]) * 7, tag)
                self.assertEqual(r[0x1F4F], (6 if heart else 127) if frozen else 0, tag)
                request = 0x98 if contact else (saved | 128) if release else 0
                self.assertEqual(r[0x0A7B], request, tag)
                if t in run:
                    held += 1
                    self.assertEqual((word(r, 0x09DA), r[0x0A42], r[0x0A46]), (24, saved, int(frozen)), tag)
                    self.assertLess(p.trace.index(0x04AF13), p.trace.index(0x049364))
                if contact or release:
                    self.assertIn((0x04D11F if contact else 0x04D138, 0x0A7B, request), p.events)
                if release:
                    self.assertLess(p.trace.index(0x049364), p.trace.index(0x04D130))
                if t == run.stop:
                    self.assertIn((0x04B900, 0x09DA, saved), p.events)
                    self.assertIn((0x04B902, 0x09DB, 0), p.events)
                    self.assertEqual(0x048238 in p.trace, saved == 0x14)
                if 0x01D8EA in p.trace:
                    life.append(t)
                if 0x01E9DF in p.trace:
                    capacity.append(t)
                if 0x0483EE in p.trace:
                    self.assertIn((0x04B998, 0x09EC, 0xCEE3), p.events)
                    walk.append((t, r[0x09EF] & 127, r[0x09EB]))
                if 0x01BC09 in p.trace:
                    self.assertIn((0x01BBF1, 0x0A28, r[0x0A28]), p.events)
                    if release:
                        self.assertLess(p.trace.index(0x04D130), p.trace.index(0x01BBF1))
                    shields.append((t, r[0x0A28], word(r, SHIELD + 0x3A)))
                p.events.clear()
        self.assertEqual((checked, held), (268, 126))
        self.assertEqual(life, [353, 357, 767, 3966, 3970, 4039, 4043, 4367])
        self.assertEqual(capacity, [198, 202])
        self.assertEqual(walk, [(4344, 3, 1), (4369, 3, 1)])
        self.assertEqual(shields, [(3971, 16, 260), (3972, 16, 259), (4044, 25, 198), (4045, 25, 197)])

    @unittest.skipUnless(BIN, "Requires a current local .NET 9 test build")
    def test_player_hold_and_wake_with_the_walking_phase_control(self):
        self.check_hold_and_wake(BIN, 6)

    @unittest.skipUnless(LEGACY, "Requires the historical 999a448e test build")
    def test_legacy_dry_shield_returns_to_routine_two_on_release(self):
        self.check_hold_and_wake(LEGACY, 2)

    def check_hold_and_wake(self, build, late_routine):
        from managed_clock_control import run_control

        runs = list(cases())
        inputs = [prepare(scene, run) for scene, run in runs]
        control = prepare(*runs[-1], omit=True)
        directory = Path(build).resolve(strict=True)
        records = [str(directory)] + [record for _, _, record in inputs + [control]]
        lines = iter(run_control(directory, PROGRAM, records))

        observed, frozen_labels = 0, Counter()
        wake, walking, late = [], {}, []
        for (scene, run), (times, start, _) in zip(runs, inputs, strict=True):
            prior = scene.sample(start)
            for t in times:
                observed += 1
                r = scene.sample(t)
                row = next(lines).split()
                raw = row[0]
                tag = scene.name, t
                self.assertEqual(row[1:6], list(map(str, [
                    scene.name == HEART and t in run, scene.name == FROST and t in run,
                    run.start - 1 <= t < run.stop - 1, t == run.stop - 1, t == run.stop,
                ])), tag)
                if t in run:
                    frozen_labels[raw] += 1
                if t == run.stop:
                    wake.append((t, raw))
                values = list(map(int, row[6:]))
                self.assertEqual(values[:10], [r[0x09FF] & 127, r[0x1FD2], *stock(r)], tag)
                self.assertEqual(values[10:14], [
                    speed(r, 0x09F2), -speed(r, 0x09F4), position(r, 0x09DD) - position(prior, 0x09DD),
                    position(r, 0x09E0) - position(prior, 0x09E0),
                ], tag)
                image, ticks, shield, timer, firing = values[14:]
                cell = image, ticks
                expected = r[0x09EF] & 127, r[0x09EB]
                if t >= 4343:
                    walking[t] = cell
                if t == 4343:
                    self.assertEqual((cell, expected), ((255, 255), (0, 77)))
                elif 4369 <= t <= 4479:
                    self.assertNotEqual(cell, expected, tag)
                else:
                    self.assertEqual(cell, expected, tag)
                if r[0x1F35]:
                    self.assertEqual(timer, word(r, SHIELD + 0x3A), tag)
                    self.assertEqual(r[SHIELD + 1], 6)
                    if t >= run.stop - 1:
                        late.append((t, shield, firing, r[0x0A28]))
                    else:
                        self.assertEqual((shield, firing), (6, min(r[0x0A28], 16)))
                else:
                    self.assertEqual((shield, timer, firing), (0, 0, 255), tag)
        self.assertEqual(observed, 267)
        self.assertEqual(frozen_labels, {"FALL": 89, "DASH": 23, "GOING_UP": 9, "WALK": 5})
        self.assertEqual(wake, [(204, "FALL"), (359, "POST_DASH"), (769, "DASH"),
                                (3972, "DASH"), (4045, "FALL"), (4369, "WALK")])
        self.assertEqual(late, [(3971, late_routine, 15, 16), (3972, late_routine, 16, 16),
                                (4044, late_routine, 16, 25), (4045, late_routine, 16, 25)])
        self.assertEqual([walking[t] for t in (4344, 4363, 4368, 4369)], [(3, 1), (10, 1), (10, 1), (11, 3)])

        # Run the same walking inputs again with the item and all five waits removed.
        self.assertEqual(len(control[0]), 131)
        for t in control[0]:
            row = next(lines).split()
            self.assertEqual(row[1:6], ["False"] * 5, t)
            self.assertEqual(tuple(map(int, row[20:22])), walking[t], t)
        self.assertIsNone(next(lines, None))


if __name__ == "__main__":
    unittest.main()
