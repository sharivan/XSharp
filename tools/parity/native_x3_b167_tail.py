"""P02. Track the $18B8 owner and its inherited fractions across two culling edges."""

from native_x3_b167_child import instrument as child_program
from native_x3_catfish_replay import TaskProbe, replay_tasks, vectors
from native_x3_catfish_scenes import FROST
from native_x3_frost_effect_dispatch import Effects, Suppress
from test_x3_frost_receiver_recording import ChangedPath


SITE = 0x18B8
CHECK_X, CHECK_Y, RETURN = 0x02D599, 0x02D5A5, 0x02D5A8
RETIRE, ADVANCE = 0x02FDD2, 0x02FDD9
CUT, FINAL = 4190, 5451
START, END = 13, FINAL + 1


def instrument():
    """Keep the two t5032 inputs in every trial. Factor the first hold separately."""
    program = child_program()

    def insert(old, new):
        nonlocal program
        if program.count(old) != 1:
            raise ValueError(f"Expected one slot-control location {old}")
        program = program.replace(old, new)

    insert("int trial = 0;", "int trial = 4;\nint policy = -1;")
    insert("    trial++;", "    policy++;")
    insert("        else if (frozenEffects)\n        {", r"""        else if (frozenEffects &&
                 (policy & (t >= 349 && t <= 357 ? 1 : 2)) != 0)
        {
            Console.WriteLine($"? {policy} {t}");""")
    insert("        int countActive =", r"""        if (t <= 5452)
        {
            var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
            int index = (0x18B8 - 0x1818) / 32;
            var vacant = pool.VacantRecord(index);
            string? row = null;
            if (vacant.Length > 0)
                row = $"free {vacant[4]} {vacant[7]}";
            else
            {
                foreach (var f in engine.Entities.OfType<Entity>())
                {
                    if (!pool.TryGetOwnedSlot(f.Index, out var slot) || slot.Address != 0x18B8) continue;
                    row = $"{f.GetType().Name} {f.Origin.X.RawValue >> 8} {f.Origin.Y.RawValue >> 8}";
                    break;
                }
            }
            if (row == null) throw new InvalidOperationException("Expected a free slot or a named owner");
            Console.WriteLine($"^ {policy} {t} {row}");
        }
        int countActive =""")
    return program


class Edge(TaskProbe):
    """Change one 8.8 input to the integer visibility test. Leave velocity and the camera alone."""

    def __init__(self, image, prior, first, delta):
        super().__init__(image, prior)
        if first not in (CUT, FINAL):
            raise ValueError("Unknown fragment boundary")
        if delta:
            address = SITE + (7 if first == CUT else 4)
            self.put(address, (self.word(address + 1) << 8) + self.byte(address) + delta, 3)
        self.events = []
        cpu = self

        class History(list):
            def append(self, pc):
                if cpu.d == SITE and pc in (CHECK_X, CHECK_Y, RETURN, ADVANCE, RETIRE):
                    cpu.events.append((pc, cpu.m, cpu.ix, cpu.a, cpu.p & 1, cpu.word(0x1E5D) - 1280,
                                       cpu.word(0x1E60) - 896, cpu.byte(0x0A82)))
                super().append(pc)

        self.trace = History()


def boundary(image, scene, first, delta):
    branch = ChangedPath(scene) if delta else scene
    result = []
    for _, cpu in replay_tasks(image, branch, first, first + 1, vectors(FROST),
                               prepare=lambda i, r: Edge(i, r, first, delta)):
        result.append((cpu.low(), tuple(cpu.events)))
        cpu.events.clear()
    return result


def opening(image, scene, suppress):
    branch = ChangedPath(scene) if suppress else scene
    changed = {}
    for t, cpu in replay_tasks(image, branch, 349, 468, vectors(FROST), prepare=Suppress if suppress else Effects):
        changed[t] = (cpu.low(), tuple(cpu.reads))
        cpu.reads.clear()
    return changed
