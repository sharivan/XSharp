"""Single-visit controls for the P02 Earth Commander ground transition."""

from native_x3_catfish_enemy_control import PROGRAM
from native_x3_catfish_replay import TaskProbe, replay_tasks, vectors
from native_x3_catfish_scenes import FROST
from test_x3_frost_receiver_recording import ChangedPath

BODY, ROTATING, VOLLEY = 0x0D58, (0x1398, 0x13D8), (0x1458, 0x1498)
FIRST, END = 4375, 4468
MOTION, CONTACT, LAND = 0x079AEA, 0x079AEE, 0x079AFE
RUN, BLAST, RETIRE = 0x079B27, 0x079B55, 0x079B5E
MATERIAL, SUPPORT = 0x04C506, 0x04C542
HEIGHTS = (71423, 71424, 71605, 71679, 71680)


class FloorTrace(TaskProbe):
    """Observe both 04:C0F7 calls, optionally change one WRAM input to the second."""

    def __init__(self, image, prior, height):
        super().__init__(image, prior)
        self.height = height
        self.post = False
        self.samples = []
        self.body = []
        cpu = self

        class History(list):
            def append(self, pc):
                if cpu.d == BODY and pc in (0x079AE7, 0x079BC3, MOTION, CONTACT, LAND, RUN, BLAST, RETIRE):
                    if pc in (0x079AE7, RUN):
                        cpu.post = False
                    if pc == MOTION:
                        cpu.post = True
                        if cpu.height is not None:
                            cpu.put(BODY + 7, (896 << 8) + cpu.height, 3)
                            cpu.height = None
                    y = ((cpu.word(BODY + 8) - 896) << 8) + cpu.byte(BODY + 7)
                    cpu.body.append((pc, cpu.m, cpu.ix, y, cpu.byte(BODY + 43), cpu.byte(BODY + 56)))
                if cpu.x == BODY and pc in (MATERIAL, SUPPORT):
                    cpu.samples.append((pc, cpu.post, cpu.m, cpu.ix, cpu.byte(BODY + 41),
                                        cpu.byte(BODY + 42), cpu.a & 255))
                super().append(pc)

        self.trace = History()


def replay_floor(image, scene, first, last, height=None):
    if height is not None:
        if (first, last) != (4384, 4384):
            raise ValueError("Branch controls cover only the first landing candidate")
        scene = ChangedPath(scene)
    for t, cpu in replay_tasks(image, scene, first, last, vectors(FROST),
                               prepare=lambda i, prior: FloorTrace(i, prior, height)):
        yield t, (cpu.low(), tuple(cpu.samples), tuple(cpu.body))
        cpu.samples.clear()
        cpu.body.clear()


def instrument():
    """Observe the compiled collider. Trials 2 and 3 change only the private harness."""
    program = PROGRAM

    def insert(old, new):
        nonlocal program
        if program.count(old) != 1:
            raise ValueError(f"Expected a unique control location {old}")
        program = program.replace(old, new)

    insert("while ((line =", "int trial = 0;\nwhile ((line =")
    insert("    void Bodies()", "    trial++;\n    void Bodies(int frame)")
    insert("            Bodies();", "            Bodies(t);")
    insert("            VisitReceiver(body);", r"""            bool watch = body.CameraEventSlotAddress == 0x0D58 && frame is 4384 or 4385;
            void Observe(int step)
            {
                if (!watch) return;
                var c = body.WorldCollider;
                Console.WriteLine($"# {trial} {frame} {step} {body.Origin.Y.RawValue >> 8} " +
                    $"{(int)c.DownMaskFlags} {(body.Landed ? 1 : 0)} {(body.CheckCollisionWithWorld ? 1 : 0)}");
            }
            if (watch && frame == 4384)
            {
                var b = body.CollisionBox;
                var c = body.WorldCollider;
                var map = engine.World.ForegroundLayout.GetMapAtCell(18, 47);
                var floor = XSharp.Engine.Functions.GetMapBoundingBox(18, 47);
                Console.WriteLine($"@ {trial} {Consts.WORLD_OFFSET.Y.Floor()} {floor.Top.Floor()} {(int)map.CollisionData}");
                foreach (int y in new []{ 71423, 71424, 71605, 71679, 71680 })
                {
                    c.Box = b + new Vector(0, FixedSingle.FromSubpixels(y) - body.Origin.Y);
                    Console.WriteLine($"? {trial} {y} {c.Box.Bottom.RawValue >> 8} {c.DownCollider.Bottom.Floor()} " +
                        $"{(int)c.DownMaskFlags} {(c.Landed ? 1 : 0)}");
                }
                c.Box = b;
            }
            if (watch && frame == 4385 && trial == 3) body.Origin -= new Vector(0, 1);
            bool gate = watch && frame == 4384 && trial != 1;
            Observe(0);
            if (gate) body.WorldCollider.CheckCollisionWithWorld = false;
            VisitReceiver(body);
            Observe(1);
            if (gate) body.WorldCollider.CheckCollisionWithWorld = true;""")
    return program
