"""B187. Compare both upper releases, submissions and compiled logical controls."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from managed_clock_control import run_control
from managed_field_symbols import SYMBOL_CHECK, documents
import native_kurageil_ports as ports
from test_x2_slidame_contact import fork

B2 = "b278f85d130287be3f85d863e2b8356148211937"
SOURCES = (
    "XSharp.Bosses.X3/Controllers/VoltKurageilControl.cs",
    "XSharp.Bosses.X3/Controllers/BlastHornetControl.cs",
    "XSharp.Bosses.X3/Controllers/KurageilShotControl.cs",
    "XSharp.Bosses.X3/VoltKurageil.cs",
    "XSharp.Bosses.X3/VoltKurageilShot.cs",
    "XSharpShared/Engine/Enemies/Native/NativeSpriteAnimation.cs",
)
CORE, J = ports.BODY, 0x1318
UPPER = {1: (4571, 517), 2: (4645, 517)}
SEEDS = {1: (3, 14, 24), 2: (14, 3, 24)}

# The b278f85d private build omitted X3GravityWellLightTests.cs (CS0103).
# Read only the sequence selectors, frame indices, flags and timing needed by Advance.
PREAMBLE = r"""
#nullable disable
using XSharp.Math.Fixed.Geometry;
""" + SYMBOL_CHECK + r"""
_ = hidden;
var bosses = AssemblyLoadContext.Default.LoadFromAssemblyPath(Path.Combine(directory, "XSharp.Bosses.X3.dll"));
Type Boss(string name) => bosses.GetType("XSharp.Bosses.X3." + name, true);
var control = Boss("VoltKurageilControl");
var shot = Boss("KurageilShotControl");
var aim = Boss("BlastHornetControl").GetMethod("Aim",BindingFlags.Public | BindingFlags.Static);
object Get(object obj, string key) => obj.GetType().GetProperty(key,instance).GetValue(obj);
using var image = File.OpenRead(Console.ReadLine());
int Read(int address, bool single)
{
    if (address < 0x3FAD3A || address + (single ? 0 : 1) >= 0x3FAE56)
        throw new InvalidDataException("Unexpected animation metadata");
    image.Position = 0x1F8000 + address - 0x3F8000;
    int value = image.ReadByte();
    return single ? value : value | image.ReadByte() << 8;
}
object Step(object obj, Vector player, bool done = false) =>
    control.GetMethod("Advance",instance).Invoke(obj,[player,(Func<int,bool,int>)Read,done]);
object Choose()
{
    var obj = Activator.CreateInstance(control);
    for(int t=1; t<=96; t++) Step(obj, new(256,431));
    return obj;
}
"""
PROGRAM = PREAMBLE + r"""
foreach (int role in new[] {1,2})
{
    var obj = Choose();
    var player = new Vector(role == 1 ? 248 : 256,279);
    string prev = "";
    for (int t=98; t<=393; t++)
    {
        var step = Step(obj,player);
        var port = Get(obj,"Port");
        var current = $"{Get(obj,"Phase")} {port} {Get(obj,"Frame")}";
        if (current != prev) Console.WriteLine($"P {role} {t} {current}");
        prev = current;
        if ((int)Get(step,"Shot") == 0) continue;
        var origin = (Vector)control.GetMethod("Position",instance).Invoke(obj,[port]);
        int angle = (int)aim.Invoke(null,[origin,player]);
        Console.WriteLine($"L {role} {t} {origin.X.Floor()+4352} {origin.Y.Floor()+256} {angle}");
        for(int i=0;i<3;i++)
        {
            var item = Activator.CreateInstance(shot);
            shot.GetMethod("Start",instance).Invoke(item,[Get(step,"Shot"),(int)port==2,origin,i,angle]);
            var v = (Vector)Get(item,"Origin");
            Console.WriteLine($"S {role} {i} {v.X.Floor()+4352} {v.Y.Floor()+256} {Get(item,"Angle")} {Get(item,"Pose")}");
        }
    }
}
"""


def managed(program, extra=()):
    build = Path(os.environ["XSHARP_TEST_B2_BUILD"]).resolve(strict=True)
    load_game("X3")
    records = [*documents(build, SOURCES+tuple(extra), revision=B2),
               str(Path(os.environ["XSHARP_TEST_ROM_X3"]).resolve(strict=True))]
    return run_control(build, program, records)


class Observe(list):
    """Log the submission itself, including visits which submit before further motion."""
    def __init__(self, p):
        super().__init__()
        self.p = p
        self.starts = []
        self.submissions = []

    def append(self, pc):
        super().append(pc)
        p, d = self.p, self.p.d
        if pc == 0x02D636:
            self.submissions.append((d, p.byte(d+22), p.byte(d+23) & 127,
                                     p.word(d+5), p.word(d+8), p.byte(d+17)))
        if pc == 0x3CBCF4:
            self.starts.append((d, p.y, p.byte(d+17)))


def visit(p, t, observe=Observe):
    p.d = 0
    p.put(0x09CC, t)
    for a in (0xA4, 0xE8, 0xE9, 0xEA, 0xEB, 0xEC, 0x09D3):
        p.put(a, 0)
    p.trace = observe(p)
    # Include weapons, projectiles and actors in their original pool order.
    p.run(0x00D992, stop=(0x00D9D8,), limit=23000)
    return p.trace


def choose(seed, role):
    p = fork(seed)
    dx, dy = ports.ROLE[role]
    p.put(0x09DD, p.word(CORE+5)+dx, 2)
    p.put(0x09E0, p.word(CORE+8)+dy, 2)
    return p


def upper_frame(t):
    if t < 164:
        return (t-98)//6
    if t < 332:
        return 11
    return 10-(t-332)//6


def relative(side, i):
    return (1 if side == 1 else -1)*(12, 20, 16)[i], (-15, -15, -9+side)[i]


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X3"), "Set XSHARP_TEST_ROM_X3")
class UpperPorts(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.seed = ports.ready(load_game("X3"))
        cls.baselines = {}
        cls.submissions = {}
        for role in UPPER:
            p = choose(cls.seed, role)
            d = CORE+64*role
            for t in range(98, 394):
                if t == 165:
                    cls.baselines[role] = fork(p)
                tr = visit(p, t)
                cls.submissions[role, t] = p.byte(d+3), tr.submissions

    def test_port_submission_every_visit(self):
        for role, origin in UPPER.items():
            for t in range(98, 394):
                state, submits = self.submissions[role, t]
                self.assertEqual(state, 2 if t < 165 else 4 if t < 213 else
                                 6 if t < 325 else 8 if t < 392 else 0, (role,t))
                chosen = [s for s in submits if CORE < s[0] <= CORE+5*64]
                expected = (CORE+64*role, 0xA0, upper_frame(t), *origin, 0x39+(role-1)*64)
                self.assertEqual(chosen, [expected] if t < 393 else [], (role,t))

    def test_first_three_spirals_before_core_and_selected_port(self):
        for role, (x,y) in UPPER.items():
            expected = []
            for i in range(3):
                dx, dy = relative(role, i)
                expected.append((J+64*i, 0xA0, 18, x+dx, y+dy, 0x39+(role-1)*64))
            for t in (165,166,167):
                _, submits = self.submissions[role,t]
                self.assertEqual([s[0] for s in submits[-2:]], [CORE, CORE+64*role])
                self.assertEqual(submits[:-2], expected if t == 167 else [], (role,t))

    def test_both_sides_inversions_and_fragmented_pool(self):
        for role, (x,y) in UPPER.items():
            d = CORE+64*role
            for side in (1,2):
                for free in ((0,1,2,3,4,5,6,7), (2,5,6), (7,), ()):
                    with self.subTest(role=role, side=side, free=free):
                        p = fork(self.baselines[role])
                        if side != role:
                            p.put(d+17, p.byte(d+17)^64)
                        # Reserve a slot with a nonzero second header byte.
                        for slot in set(range(8))-set(free):
                            p.put(J+64*slot+1, 2)
                        tr = visit(p, 165)
                        self.assertEqual(tr.starts, [(d,i,0x39+(side-1)*64) for i in range(3)])
                        self.assertEqual((p.byte(d+3),p.byte(d+57),p.byte(0x7FCD91)),
                                         (4,48,10 if role == 1 else 22))
                        self.assertEqual([k for k in range(8) if p.byte(J+64*k)], list(free[:3]))
                        for i, slot in enumerate(free[:3]):
                            j = J+64*slot
                            dx, dy = relative(side, i)
                            self.assertEqual((p.word(j),p.word(j+10),p.word(j+5),p.word(j+8),
                                              p.byte(j+52),p.word(j+62)),
                                             (1,0x021A,x+dx,y+dy,SEEDS[side][i],d))


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X3") and os.getenv("XSHARP_TEST_B2_BUILD"),
                     "Set XSHARP_TEST_ROM_X3 and XSHARP_TEST_B2_BUILD")
class CompiledUpper(unittest.TestCase):
    def test_same_selection_and_seeds_other_offsets_and_closing_edges(self):
        expected = []
        for role, (x,y) in UPPER.items():
            port = ("UpperLeft","UpperRight")[role-1]
            for i in range(12):
                expected.append(f"P {role} {98+6*i} Opening {port} {i}")
            expected += [f"P {role} 165 Volley {port} 11",
                         f"L {role} 165 {x} {y} {10 if role == 1 else 22}"]
            for i in range(3):
                dx, dy = relative(3-role, i)
                expected.append(f"S {role} {i} {x+dx} {y+dy} {SEEDS[role][i]} 18")
            expected += [f"P {role} 213 Cooldown {port} 11", f"P {role} 325 Closing {port} 11"]
            for i in range(11):
                expected.append(f"P {role} {331+6*i} Closing {port} {10-i}")
            expected.append(f"P {role} 392 Tracking None 0")
        self.assertEqual(managed(PROGRAM), expected)


if __name__ == "__main__":
    unittest.main()
