"""P04. Follow two charged drills in the recorded X3 Catfish Tornado Fang route."""
import os
from pathlib import Path
import unittest

import annotated_routines as asm
from native_probe import Probe
from native_x3_catfish_scheduler import TaskProbe
from native_x3_frost_post import catfish
from test_x3_catfish_managed_arm import BIN, ROOT, TORNADO, keys, load_scene, position, speed, stock, word


WINDOWS = ((784, 1225), (1820, 1910))
WEAPON = 0x10D8
RETAINED = (4, 7, 0x13, 0x14, 0x15, 0x1A, 0x1B, 0x1C, 0x1D)


def terrain(p, row):
    """Local map at entry. Move the query center to keep the offsets signed bytes."""
    p._ram.update({0x7E0000 + k: v for k, v in enumerate(row)})
    for y in range(-128, 65, 16):
        for x in range(-192, 113, 16):
            p.put(0x09DD, word(row, 0x09DD) + min(0, x + 128), 2)
            p.put(0x0A01, max(-128, x))
            p.put(0x0A02, y)
            p.run(0x04BE53)
            yield p.a & 63


def record(p, scene, start, end):
    r = scene.sample(start - 1)
    if word(r, 0x09DA) != 0x0200 or word(r, WEAPON) or r[0x0A0B] != 16:
        raise ValueError("Expected standing with Tornado Fang selected and a free first weapon slot")
    values = [
        start, r[0x09CC], word(r, 0x09DD) & 15, r[0x09DC], word(r, 0x09E0) & 15, r[0x09DF],
        r[0x09E9] & 64, r[0x0A27], word(r, 0x1FC9) & 16383, keys(scene.pad(start - 1)),
        *stock(r), *(r[WEAPON + i] for i in RETAINED),
    ]
    cells = list(terrain(p, r))
    if set(cells) != {0, 59}:
        raise ValueError("Unexpected terrain in the drill control")
    values.extend(cells)
    values.extend(keys(scene.pad(t)) for t in range(start, end + 1))
    return " ".join(map(str, values))


def native(r, base):
    w = WEAPON
    fields = [
        r[0x09EF] & 127, r[0x0A28], speed(r, 0x09F2), -speed(r, 0x09F4),
        position(r, 0x09DD) - position(base, 0x09DD), position(r, 0x09E0) - position(base, 0x09E0),
        *stock(r), word(r, 0x1FC9) & 16383, r[w + 1],
    ]
    if r[w]:
        fields.extend([
            (position(r, w + 5) - position(base, 0x09DD)) >> 8,
            (position(r, w + 8) - position(base, 0x09E0)) >> 8,
            speed(r, w + 26) >> 8, speed(r, w + 28) >> 8, r[w + 23] & 127,
            word(r, w + 20), r[w + 19], r[w + 55], r[w + 58], r[w + 59],
        ])
    return fields


PROGRAM = r"""
using System.Reflection;
using System.Runtime.Loader;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Games;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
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
    using var suite = (IDisposable)Activator.CreateInstance(type)!;
    var engine = (BaseEngine)type.GetField("engine", instance)!.GetValue(suite)!;
    engine.PlayerProfile = PlayerProfile.X3;
    engine.UpdatePlayerPhysicsBeforeActors = true;
    engine.Camera.Size = (256, 224);
    T Get<T>(string key) => (T)typeof(BaseEngine).GetField(key, instance)!.GetValue(engine)!;
    // The device-free test sheet has no shooting sequence. Supply six blank ticks.
    var sheets = Get<List<SpriteSheet>>("spriteSheets");
    var names = Get<Dictionary<string, int>>("spriteSheetsByName");
    sheets[names["X"]].AddFrameSquence("Shooting").AddFrame(new Box(0, 0, 32, 34), Consts.HITBOX, 6, true);
    var player = (Player)type.GetMethod("PrepareTornadoFang", instance)!.Invoke(suite, null)!;
    player.ApplyConsolePhysics(engine.PlayerPhysics);
    engine.EquipArmor(ArmorParts.Arms, new(OriginalGame.X3));
    engine.TrySetWeaponEnergy(BaseEngine.TornadoFangWeaponId, v[8]);
    var tick = player.GetType().GetMethod("Tick", instance)!;
    var effects = sheets[names["X Effects"]];
    foreach (var key in new[] { "DashSmokeEffect", "DashSparkEffect", "PreDashSparkEffect" })
        effects.AddFrameSquence(key).AddFrame(new Box(0, 0, 8, 8), Box.EMPTY_BOX, 1, false);

    void Call(string name) => player.GetType().GetMethod(name, instance)!.Invoke(player, null);
    Call("ClearFloorContact");
    player.Origin = new Vector(FixedSingle.FromPixelsAndSubPixels(288 + v[2], (byte)v[3]),
                               FixedSingle.FromPixelsAndSubPixels(256 + v[4], (byte)v[5]));
    int j = 18;
    var ram = new byte[8192];
    foreach (int offset in new[] { 4, 7, 0x13, 0x14, 0x15, 0x1A, 0x1B, 0x1C, 0x1D })
        ram[0x10D8 + offset] = (byte)v[j++];
    engine.UseOriginalObjectSlots = true;
    var poolController = typeof(SnesObjectPoolController);
    Get<Dictionary<string, PrecacheAction>>("precacheActions")[poolController.AssemblyQualifiedName!] =
        new PrecacheAction(poolController) { Called = true };
    engine.X3WeaponPool().Pool.ImportInitialState(ram);
    for (int y = 128; y <= 320; y += 16)
        for (int x = 96; x <= 400; x += 16)
        {
            var cell = (CollisionData)v[j++];
            if ((int)cell != 0) engine.World.ForegroundLayout.AddMap((x, y), cell);
        }
    Call("ConfirmFloorContact");
    if (!player.Landed) throw new InvalidOperationException("Missing support");
    player.Velocity = Vector.NULL_VECTOR;
    player.Direction = v[6] != 0 ? Direction.RIGHT : Direction.LEFT;
    player.GetType().GetProperty("WalkingResumeUpdates", instance)!.SetValue(player, v[7]);
    player.RestoreNativeBusterCharge(new((byte)v[10], (byte)v[11], (byte)v[12], (byte)v[13],
                                        (byte)v[14], (byte)v[15], (byte)v[16], (byte)v[17]));
    player.PushKeys((Keys)v[9]);
    engine.Camera.NoConstraints = true;
    engine.Camera.LeftTop = (104, 128);
    var start = player.Origin;
    int clock = v[1];
    // This observer reuses the real player's movement and row queries,
    // without changing the weapon or reading the next recorded state.
    int lease = 2, age = 0, resource = v[8];
    int checkX = 0, checkY = 0, contact = 0, checkImage = 0;
    for (int i = j; i < v.Length; i++)
    {
        int t = v[0] + i - j;
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, (long)t);
        engine.BeginEntityUpdateFrame();
        player.AlignX3LogicClock((byte)++clock);
        tick.Invoke(player, new object[] { (Keys)v[i], true });
        var charge = player.NativeBusterChargeState;
        var fang = engine.Entities.OfType<X3TornadoFangWeapon>().SingleOrDefault(
            f => f.Charged && !f.MarkedToRemove && (f.Alive || f.Spawning));
        if (fang != null)
        {
            if (fang.Spawning && !fang.Alive)
            {
                fang.CreateResources();
                fang.NotifySpawn();
                fang.PostSpawn();
                fang.CheckTouchingEntities = false;
            }
            fang.PreThink();
            fang.DoFrame();
            fang.PostThink();
        }
        bool occupied = fang != null && fang.Alive && !fang.MarkedToRemove;
        var w = occupied ? fang!.ChargedState : default;
        var d = player.Origin - start;
        var vel = player.ControllerVelocity;
        int gun = player.Shooting ? Consts.SHOT_DURATION - (int)typeof(Player).GetField(
            "shotFrameCounter", instance)!.GetValue(player)! : 255;
        int energy = engine.GetWeaponEnergy(BaseEngine.TornadoFangWeaponId);
        int offX = w.X - (start.X.RawValue >> 8), offY = w.Y - (start.Y.RawValue >> 8);
        if (lease == 10)
            lease = 0;
        else if (lease == 2 && (!player.PressingShot || resource == 0))
            lease = 10;
        byte candidate = player.MovementRequestPresentation?.Image ?? player.X3StandingShotPresentation?.Image ??
                         player.WallSlidePresentation?.Image ?? player.X3DrillGunPose;
        if (candidate == 45 || candidate == 46) candidate -= 5;
        if (lease == 2)
        {
            age = (age + 1) & 255;
            if ((age & 63) == 0) resource = System.Math.Max(0, resource - 3 * 256);
            bool right = player.X3ArmFacing == Direction.RIGHT;
            if (!X3ChargedTornadoFangControl.TryAttachment(player.ArmAttachmentOrigin, candidate, right,
                out var point, out var image)) throw new InvalidOperationException($"lookup {t} {candidate}");
            checkX = ((point.X.RawValue - start.X.RawValue) >> 8) + v[18];
            checkY = ((point.Y.RawValue - start.Y.RawValue) >> 8) + v[19];
            checkImage = image;
            if (image == 14)
            {
                int cx = ((point.X.RawValue >> 16) + (right ? -8 : 8) - 96) >> 4;
                int cy = ((point.Y.RawValue >> 16) - 16 - 128) >> 4;
                if (cx < 0 || cx >= 20 || cy < 0 || cy >= 13) throw new InvalidOperationException($"map {t} {cx} {cy}");
                if (v[27 + cy * 20 + cx] >= 0x33)
                {
                    checkImage = 15;
                    contact++;
                }
            }
        }
        Console.WriteLine($"{t} {player.State} {player.X3DrillGunPose} {gun} " +
            $"{vel.X.RawValue} {vel.Y.RawValue} {d.X.RawValue} {d.Y.RawValue} " +
            $"{charge.Counter} {charge.Phase} {charge.PaletteLevel} {charge.PaletteTimer} {charge.PaletteIndex} " +
            $"{charge.FirstStored} {charge.SecondStored} {charge.SaberStored} {energy} " +
            $"{(w.Attached ? 2 : occupied ? 10 : 0)} " +
            $"{offX} {offY} {w.Vx} {w.NativeVy} {w.Image} {w.Animation} {w.Remaining} " +
            $"{w.Age} {w.GraphicsClock} {w.ContactClock} " +
            $"{candidate} {checkX} {checkY} {checkImage} {contact} {lease} {age} {resource}");
    }
}
"""


@unittest.skipUnless(BIN and ROOT and os.environ.get("XSHARP_TEST_ROM_X3"),
                     "Requires the local .NET control, X3 USA and the private Tornado Fang recording")
class DrillReturn(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        from managed_clock_control import run_control

        image = asm.load_game("X3")
        p = Probe(image, db=6, d=0x09D8)
        p._ram.update(catfish(image))
        scene = load_scene(ROOT, TORNADO)
        directory = Path(BIN).resolve(strict=True)
        data = [str(directory), *(record(p, scene, start, end) for start, end in WINDOWS)]
        # Keep the recorded controls unchanged. Add two independent
        # variants with Shot released just before the initial admission.
        for start, _ in WINDOWS:
            values = record(p, scene, start, start+1).split()
            values[-2:] = ["0", "0"]
            data.append(" ".join(values))
        response = iter(run_control(directory, PROGRAM, data))
        cls.cases = {}
        for start, end in WINDOWS:
            baseline = scene.sample(start - 1)
            for t in range(start, end + 1):
                index, state, *columns = next(response).split()
                if int(index) != t or len(columns) != 34:
                    raise ValueError(f"Unexpected response at {t}")
                fields = list(map(int, columns))
                cls.cases[t] = (state, fields[:26], fields[26:], native(scene.sample(t), baseline))
        cls.release = {}
        for start, _ in WINDOWS:
            cpu = TaskProbe(image, scene.sample(start-1))
            for t in (start, start+1):
                index, _, *columns = next(response).split()
                if int(index) != t or len(columns) != 34:
                    raise ValueError(f"Unexpected early release response at {t}")
                pc = cpu.admit(0, word(scene.sample(t), 0x02FD))
                cpu.step(pc, None)
                cls.release[t] = list(map(int, columns[:26])), native(cpu.low(), scene.sample(start-1))
        if next(response, None) is not None:
            raise ValueError("Unexpected trailing response")

    def test_immediate_release_owns_the_slot_until_the_next_visit(self):
        for start, _ in WINDOWS:
            for t in (start, start+1):
                actual, expected = self.release[t]
                self.assertEqual(actual[1:len(expected)], expected[1:], t)
            shot = self.release[start][0]
            self.assertEqual((shot[1], shot[15], shot[23]), (15, 10, 0), start)
            self.assertEqual(self.release[start+1][0][15], 0, start+1)

    def test_full_input_runs_and_contact_clock(self):
        self.assertEqual(len(self.cases), 533)
        for t, (_, actual, _, expected) in self.cases.items():
            # The gun has no consumer once the drill stops attaching.
            start = 0 if expected[15] == 2 else 1
            # Vacant slots have no native weapon fields.
            self.assertEqual(actual[start:len(expected)], expected[start:], t)
        for t in (784, 1820):
            self.assertEqual(self.cases[t][1][1], 16, t)
            self.assertEqual(self.cases[t + 4][1][0], 50, t + 4)
        for t, count in ((869, 4), (1046, 148), (1126, 206)):
            state, actual, _, _ = self.cases[t]
            self.assertEqual((actual[0], actual[20], actual[25]), (41, 15, count), t)
            if t != 869:
                self.assertEqual(state, "FALL", t)

    def test_outgoing_pose_and_map_observer(self):
        attached = pending = 0
        for t, (_, _, fields, expected) in self.cases.items():
            pose, x, y, image, count, lease, age, energy = fields
            self.assertEqual((lease, energy), (expected[15], expected[14]), t)
            if lease == 0:
                continue
            if lease == 2:
                attached += 1
                self.assertEqual(pose, expected[0], t)
                self.assertEqual(expected[1], 16, t)
            else:
                pending += 1
            self.assertEqual([x, y, image, count, age], [expected[i] for i in (16, 17, 20, 25, 23)], t)
        self.assertEqual((attached, pending), (482, 2))
        self.assertEqual(self.cases[1202][2][4], 206)

    def test_held_dry_and_unheld_releases(self):
        for t, expected in (
            (1201, (16, 0, 2, 1536, 2)), (1202, (15, 0, 2, 1536, 10)),
            (1203, (14, 0, 2, 1536, 0)), (1204, (13, 0, 0, 1536, 0)),
            (1883, (16, 0, 2, 0, 2)), (1884, (15, 0, 2, 0, 10)),
            (1885, (14, 0, 2, 0, 0)), (1886, (13, 1, 2, 0, 0)),
        ):
            actual = self.cases[t][1]
            self.assertEqual(tuple(actual[i] for i in (1, 6, 7, 14, 15)), expected, t)
