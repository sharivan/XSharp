"""Compare X3 Victoroid's delayed reward when another target receives a different hit."""
import sys

import annotated_routines as asm
import native_visit_reports as visits
import test_x3_victoroid_drop as cpu


DEST = asm.ROOT / "docs/parity/native-victoroid-drop"
FILES = (
    "XSharp.Enemies.X3/Enemies/Functional/Victoroid.cs", "XSharp.Enemies.X3/Enemies/Functional/X3WeaponDrops.cs",
    "XSharp.Enemies.X3/Enemies/Functional/X3ProjectileSlots.cs", "XSharp.Enemies.X3/X3EnemyDamage.cs",
    "XSharp.Enemies.X3/X3EnemyDamageData.g.cs", "XSharp/Engine/RNG.cs",
    "XSharp/Engine/Entities/Entity.cs", "XSharp/Engine/Entities/Sprite.cs", "XSharp/Engine/Entities/Player.cs",
    "XSharp/Engine/Entities/EntityFactory.cs", "XSharp/Engine/Entities/Items/Item.cs",
    "XSharp/Engine/Entities/Items/SmallHealthRecover.cs", "XSharp/Engine/Entities/Items/BigHealthRecover.cs",
    "XSharp/Engine/Entities/Items/SmallAmmoRecover.cs", "XSharp/Engine/Entities/Items/BigAmmoRecover.cs",
    "XSharp.Tests/CommonEnemyIntegrationTests.cs", "XSharp.Tests/X3VictoroidCombatTests.cs",
    "XSharp.Tests/X3VictoroidReviewTests.cs", "XSharp.Tests/RayBitNativeDropTests.cs",
    "tools/parity/test_x3_victoroid_drop.py", "tools/parity/native_victoroid_drop.py",
)
CASES = ("pairs",)
CS_NAME = "VictoroidDropResearch.cs"
FILTER = "FullyQualifiedName~ResearchVictoroidDrop"
FIXTURE = r"""
using System.Reflection;
using System.Text.Json;
using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Items;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class VictoroidDropResearch
{
    const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;
    static readonly Type Host = typeof(CommonEnemyIntegrationTests);

    sealed class Attack(byte column) : Sprite, INativeWeaponAttack
    {
        public OriginalGame WeaponGame => OriginalGame.X3;
        public byte NativeWeaponIndex => column;
        public bool UsesOriginalWeaponDamage => true;
    }

    static void Strike(Victoroid target, byte column)
    {
        var shot = new Attack(column);
        typeof(Entity).GetProperty("Alive")!.SetValue(shot, true);
        shot.Hurt(target, 1);
    }

    [Fact]
    public void ResearchVictoroidDrop()
    {
        var step = Host.GetMethod("StepVictoroid", BindingFlags.Static | BindingFlags.NonPublic)!;
        Type[] kinds = [typeof(SmallHealthRecover), typeof(BigHealthRecover),
                        typeof(SmallAmmoRecover), typeof(BigAmmoRecover)];
        List<int[]> lines = [];
        (int owner, byte fatal, int other, int tick)[] inputs =
        [
            (0, 0, -1, 0), (0, 13, -1, 0), (0, 7, -1, 0),
            (0, 0, 13, 1), (0, 0, 13, 64), (0, 0, 13, 65), (1, 0, 13, 65),
            (0, 0, 7, 32), (0, 7, 13, 64), (0, 13, 7, 64), (1, 13, 0, 65),
            (0, 13, 13, 64)
        ];
        foreach (var (owner, fatal, other, tick) in inputs)
        foreach (ushort seed in new ushort[] {126, 127})
        {
            using var host = new CommonEnemyIntegrationTests();
            var engine = BaseEngine.Engine;
            Host.GetMethod("Prepare", Private)!.Invoke(host, [typeof(Victoroid)]);
            var player = (Player) Host.GetMethod("Target", Private)!.Invoke(host, null)!;
            Victoroid Spawn() => (Victoroid) Host.GetMethod("Spawn", Private)!.Invoke(host, [typeof(Victoroid)])!;
            Victoroid[] actors = [Spawn(), Spawn()];
            var first = actors[owner];
            var second = actors[1-owner];
            foreach (var kind in kinds) Host.GetMethod("PrepareDropSheet", Private)!.Invoke(host, [kind]);
            typeof(Player).GetMethod("AlignX3LogicClock", Private)!.Invoke(player, [(byte)1]);
            first.Health = 1;
            Assert.Equal(30, second.Health.Floor());
            Strike(first, fatal);
            Assert.Equal(0, first.Health.Floor());
            int shown = 0, draws = 0;
            engine.RNG.Advanced += (_, _) => draws++;
            for (int i = 1; i <= 65; i++)
            {
                if (i == 65)
                {
                    Assert.Empty(engine.Entities.OfType<Item>());
                    engine.RNG.UpdateSeed(seed);
                    draws = 0;
                }
                // Reproduce the order of the two slots without ticking unrelated controllers.
                if (i == tick && owner == 1) Strike(second, (byte)other);
                step.Invoke(null, [first, 1]);
                if (i == tick && owner == 0) Strike(second, (byte)other);
                if (first.Visible) shown++;
            }
            var item = engine.Entities.OfType<Item>().SingleOrDefault();
            int id = item == null ? 0 : 1 + Array.IndexOf(kinds, item.GetType());
            if (item != null) Assert.InRange(id, 1, 4);
            int retired = first.MarkedToRemove ? 1 : 0;
            int result = (int)engine.RNG.Value;
            int count = draws;
            step.Invoke(null, [first, 1]);
            lines.Add([owner, fatal, other, tick, seed, second.Health.Floor(), shown, count, result,
                       id, retired, first.MarkedToRemove ? 1 : 0]);
        }
        string dest = Environment.GetEnvironmentVariable("XSHARP_RESEARCH_RESULTS")!;
        File.WriteAllText(Path.Combine(dest, "pairs.json"), JsonSerializer.Serialize(lines));
    }
}
"""


FIELDS = ("remainingHP", "bodyPosts", "draws", "rngWord", "item", "release65", "release66")
KINDS = ("none", "small HP", "big HP", "small ammo", "big ammo")
KEYS = tuple((*case, seed) for case in cpu.INPUTS for seed in (126, 127))


def native():
    return {"pairs": cpu.pair_traces(asm.load_game("X3"))}


def _checked(rows):
    if set(rows) != set(CASES) or len(rows["pairs"]) != len(KEYS):
        raise ValueError("Expected both seeds for each distinct two-body input")
    for key, line in zip(KEYS, rows["pairs"]):
        if len(line) != 12 or any(type(v) is not int for v in line) or tuple(line[:5]) != key:
            raise ValueError("Unexpected, missing or repeated input")
        hp, shown, draws, rng, item, first, second = line[5:]
        if not (0 <= hp <= 30 and 0 <= shown <= 65 and draws >= 0 and 0 <= rng <= 65535):
            raise ValueError("Invalid HP count, post count or RNG sample")
        if item not in range(len(KINDS)) or first not in (0, 1) or second not in (0, 1):
            raise ValueError("Invalid reward class or release flag")
    return rows["pairs"]


def analyze(source, measured):
    left, right = _checked(source), _checked(measured)
    outcomes = {}
    for index, field in enumerate(FIELDS, start=5):
        mismatches = [i for i, row in enumerate(left) if row[index] != right[i][index]]
        first = None
        if mismatches:
            i = mismatches[0]
            first = dict(inputs=list(KEYS[i]), native=left[i][index], managed=right[i][index])
        outcomes[field] = dict(compared=len(left), different=len(mismatches), first=first)
    return outcomes


def documents(samples, observations, hashes=None):
    report = analyze(samples, observations)
    rows = []
    for i in range(0, len(KEYS), 2):
        owner, fatal, other, tick, _ = KEYS[i]
        slot = f"`${cpu.SLOTS[owner]:04X}`"
        second = "none" if other < 0 else f"{other} at t{tick}"
        labels = [KINDS[side["pairs"][i + j][9]] for j in (0, 1) for side in (samples, observations)]
        rows.append(f"| {slot} | {fatal} | {second} | " + " | ".join(labels) + " |")
    table = "\n".join(rows)
    checks = "\n".join(f"| {field} | {report[field]['different']} |" for field in FIELDS)
    message = f"""# X3 Victoroid’s delayed reward

The item differed in **{report["item"]["different"]} of 24** two-target comparisons.
Every case starts at t0 with a one-HP ordinary Victoroid taking a fatal hit.
At t65 its timer is already zero. The [weight table](../native-drop-rows/README.md)
has a separate comparison with a fixed row. Here a second attack can change
which row reaches the draw.

| Defeated slot | Lethal column | Other hit | CPU 127 | .NET 127 | CPU 128 | .NET 128 |
| --- | ---: | --- | --- | --- | --- | --- |
{table}

## Why the second hit matters

On the US cartridge, the collision path writes the weapon column at
`$04:CF03`. [The defeated body](../native-code/x3/x3-shared-07d508.md)
reads `$1F2F` at `$07:D553` after the last burst check. The other target
can update this shared byte during the countdown. Even on t65,
`$0D18` acts before `$0D58`. A column 13 hit against the first slot
can change the second slot’s pending reward. A hit against the second
slot in that pass is too late to affect the first. The historical
`Victoroid.OnDamaged` chooses a private `dropRow` at the fatal hit.
`UpdateDefeat` passes the saved row to `X3WeaponDrops.Roll`.

| Observation | Different out of 24 |
| --- | ---: |
{checks}

The CPU makes 22 body queue requests during the countdown and clears the
slot via `$02:D917` on t65. For .NET the corresponding observations are
visible steps and `MarkedToRemove`. These flags describe different layers
of the two engines. They do not establish a rendered pixel, a final removal
time or the first moment at which the slot could be allocated again.

## Scope and reproduction

1. The CPU uses both ordinary stage 04 markers at (704,1968) and (928,1952)
   with the original foreground. Supply the two slots in X order, camera
   (688,1808) and stationary player (816,1919). Initialize each body and
   run one active enemy pass before t0. Supply the same pellet rectangle
   at the selected target for each column. Execute `$00:D9CB` through the
   enemy pass ending before `$00:D9D8`. There is no write to `$1F2F`
   by the test. The second target starts with its native 30 HP.
2. The .NET 9 comparison uses the in-memory CommonEnemyIntegrationTests
   setup and two bodies. Call `Sprite.Hurt` with matching X3 weapon columns.
   Only the defeated actor’s PreThink, DoFrame and PostThink advance.
   Inject the later hit before or after that step according to slot order.
   The historical recording used prebuilt test assemblies. This scenario
   isolates selection after damage and omits weapon travel, a player route,
   the other actor’s movement, camera scrolling and pickup collection.
3. Hold the logic clock at 1 and supply seed 126 or 127 just before t65.
   The resulting single draws are 127 and 128. A separate CPU control in
   `test_x3_victoroid_drop` advances the clock to trigger a burst at t65
   before selection. It is outside this comparison.
4. Set `XSHARP_TEST_ROM_X3` and run
   `python -B tools/parity/native_victoroid_drop.py` for the CPU replay.
   Add `--compare-managed` for a clean managed run. Use `--write` only
   with a fresh managed run to update the recording.

Both CSV files have no header. Each line holds `pairs`, defeated slot index
(0 or 1), lethal column, other column (−1 for none), other hit time, seed,
remaining HP of the second target, post or visibility count, t65 draws,
t65 RNG word, reward class (0 none, 1 small HP, 2 big HP, 3 small ammo,
4 big ammo), then release observations on t65 and t66.
"""
    docs = visits.pack(("X3",), FILES, CASES, observations, report, message, hashes)
    docs["native.csv"] = "".join("pairs," + ",".join(map(str, row)) + "\n" for row in samples["pairs"])
    return docs


if __name__ == "__main__":
    visits.command(sys.modules[__name__])
