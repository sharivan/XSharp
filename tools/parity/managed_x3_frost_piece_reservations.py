"""ENG-20261231-01. Vary small-effect availability without changing Frost's coordinates or input."""

from dataclasses import dataclass, field
from pathlib import Path

import managed_x3_frost_piece as host
from linux_movie_audit import require
from managed_clock_control import run_control
from managed_field_symbols import documents
from test_x3_catfish_managed_frost_freeze import observed, pixels


DOC = host.probe.asm.ROOT/"docs/parity/cloud-reviews/p02-frost-piece-reservations.md"
SOURCES = (*host.SOURCES,
           "XSharp/Engine/Entities/Effects/BossDefeatExplosion.cs",
           "XSharp/Engine/Entities/Effects/X3SmallExplosionEffect.cs",
           "XSharp/Engine/Entities/Effects/ExplosionEffect.cs")
DEATHS = (291, 721, 787, 1415, 1570, 2254, 2838, 2904, 3019, 3140, 3936, 4013, 4322)
IMPACTS = (0x1958, 0x1958, 0x1AD8, 0x1958, 0x1958, 0x1958, 0x1978, 0x19B8, 0x1958, 0x18D8)
HURT, ADVANCE = 1 << 13, 1 << 14
FOUR, TEN = 0x3C0, 0x3FF
PROFILES = {
    "original": (0, 5515),
    "ten-and-hurt": (TEN | HURT, 5515),
    "ten": (TEN, 3259),
    "last-two": (0x300, 3259),
    "four-and-hurt": (FOUR | HURT, 5515),
    "hurt-only": (HURT, 3259),
    "without-2838": (FOUR ^ 0x040 | HURT, 3259),
    "without-2904": (FOUR ^ 0x080 | HURT, 3259),
    "without-3019": (FOUR ^ 0x100 | HURT, 3259),
    "without-3140": (FOUR ^ 0x200 | HURT, 3259),
    "advance": (TEN | HURT | ADVANCE, 3259),
    "all-deaths": (0x1FFF | HURT, 5515),
}

AGES = {f"age-{age}": (0x1FFF | age << 15, 5515) for age in (4, 5, 6)}
PLANS = {**PROFILES, **AGES}
RECOIL = (*SOURCES,
          "XSharp/Engine/Entities/PlayerX3RecoilPresentation.cs",
          "XSharp/Engine/Entities/PlayerX1BusterTransitions.cs")

PROFILE = r"""
    var control = line.Split(' ', 3);
    int mask = int.Parse(control[0]), until = int.Parse(control[1]);
    var parts = control[2].Split(' ', 2);
    Console.WriteLine("~ "+mask+" "+until);
    int now = -1, deathIndex = 0;
    X3SmallExplosionEffect? added = null;
    XSharp.Engine.Parity.SnesObjectSlot impact = default;
"""
RESERVE = r"""
            bool killed = body is Crablaster crab && ByteField(crab, "pendingDeath") != 0;
            VisitReceiver(body);
            if (killed)
            {
                var ordinary = engine.Entities.OfType<ExplosionEffect>()
                    .Single(f => f.GetType() == typeof(ExplosionEffect) && f.Spawning && !f.Alive);
                int shells = engine.Entities.OfType<CrablasterShellPiece>().Count(f => f.Spawning && !f.Alive);
                if (shells != 4) throw new InvalidOperationException("Different shell count");
                Console.WriteLine("! "+now+" "+deathIndex+" "+shells);
                if ((mask & (1 << deathIndex)) != 0)
                {
                    added = engine.CreateX3SmallEffect<X3SmallExplosionEffect>(ordinary.Origin)
                        ?? throw new InvalidOperationException("No free record for explosion");
                    added.Spawn();
                }
                ++deathIndex;
            }
"""
INJURY = r"""
        if ((mask & 8192) != 0 && t == 3187)
        {
            if (!player.TakingDamage || !fxProxy.TryAllocate(int.MaxValue, out impact))
                throw new InvalidOperationException("Expected a free damage-effect record");
        }
        TraceSlots("player");
"""
RELEASE = r"""
        if ((mask & 8192) != 0 && t == 3204)
            fxProxy.Release(int.MaxValue, impact.ApplyFractions(player.Origin));
        TraceSlots("end");
"""


def program():
    code = host.program()
    for anchor, replacement in (
        ("    int now = -1;", ""),
        ("    var parts = line.Split(' ', 2);", PROFILE),
        ("            VisitReceiver(body);", RESERVE),
        ('        now = t; TraceSlots("begin");',
         '        now = t; if (t > until) break; added = null; TraceSlots("begin");'),
        ('        TraceSlots("player");', INJURY),
        ('        TraceSlots("end");', RELEASE),
        ("                        else Activate(chip);",
         """                        else if (chip == added && (mask & 16384) == 0) Spawn(chip);
                        else Activate(chip);"""),
    ):
        require(code.count(anchor) == 1, f"Different reserved profile at {anchor}")
        code = code.replace(anchor, replacement)
    return code


CLOCK = '    int sparkTime = -1;\n'
COUNTER = r"""
        if (player.TakingDamage)
            Console.WriteLine("^ "+t+" "+player.TakingDamageFrameCounter+" "+(held?1:0)+" "+sparkTime);
        if (!held && player.TakingDamage && player.TakingDamageFrameCounter == (mask >> 15))
        {
            if (sparkTime >= 0 || !fxProxy.TryAllocate(int.MaxValue, out impact))
                throw new InvalidOperationException("Expected a free damage-effect record");
            sparkTime = 0;
        }
        TraceSlots("player");
"""
RELEASE_CLOCK = r"""
        if (sparkTime >= 0 && (!player.TakingDamage || sparkTime++ == 17))
        {
            fxProxy.Release(int.MaxValue, impact.ApplyFractions(player.Origin));
            sparkTime = -1;
        }
        TraceSlots("end");
"""


def recoil_program():
    code = program().replace(PROFILE, PROFILE+CLOCK).replace(INJURY, COUNTER).replace(RELEASE, RELEASE_CLOCK)
    require("t == 3187" not in code and "t == 3204" not in code and "sparkTime++" in code,
            "Recoil control must not rely on observation numbers")
    return code


@dataclass
class Trial:
    name: str
    rows: list
    visits: dict
    deaths: list
    counters: list = field(default_factory=list)


def results(names, lines):
    """Decode truncated controls without copying handoff state from another profile."""
    it = iter(lines)
    current = next(it, None)
    output = {}
    for name in names:
        mask, until = PLANS[name]
        require(current == f"~ {mask} {until}", f"Missing profile {name}")
        deaths, rows, changes, counters = [], [], [], []
        for current in it:
            if current.startswith("~ "):
                break
            if current.startswith("^ "):
                counters.append(tuple(map(int, current.split()[1:])))
            elif current.startswith("! "):
                deaths.append(tuple(map(int, current.split()[1:])))
            elif current.startswith("@ "):
                changes.append(current)
            else:
                rows.append(current)
        else:
            current = None
        require(len(rows) == until-12, "Missing main record")
        # decode_camera normally expects the entire route. Only abbreviate the loop.
        visits = {}
        for t, line in enumerate(rows, 13):
            prefix, pieces, states = line.rsplit(";", 2)
            data = host.probe.parse(iter([prefix]), t)
            fragments = tuple(tuple(map(int, f.split())) for f in pieces.split("|") if f)
            held, *p = map(int, states.split())
            require(len(p) == 12 and all(len(f) == 9 for f in fragments), "Different visit")
            visits[t] = host.probe.Visit(data, fragments, held, *(host.probe.Pose(*p[k:k+4]) for k in (0, 4, 8)))
        records = []
        for line in changes:
            _, t, stage, slot, index, header, x, y, kind = line.split()
            records.append(host.Change(int(t), stage, *map(int, (slot, index, header, x, y)), kind))
        output[name] = Trial(name, records, visits, deaths, counters)
    require(current is None, "Unexpected profile after last result")
    return output


def batch(directory, packet, names):
    folder = Path(directory).resolve(strict=True)
    clock = names[0] in AGES
    require(all((n in AGES) == clock for n in names), "Separate the recoil-clock batch")
    sources = RECOIL if clock else SOURCES
    records = list(documents(folder, sources, revision=host.TARGET))
    for name in names:
        mask, until = PLANS[name]
        records.append(f"{mask} {until} {packet}")
    lines = run_control(folder, recoil_program() if clock else program(), records, x3_enemies=True)
    return results(names, lines)


def run(directory):
    scene = host.probe.load_scene(host.probe.ROOT, host.probe.FROST)
    packet = host.inputs(host.probe.asm.load_game("X3"), scene)
    names = tuple(PLANS)
    trials = {}
    for i in range(0, len(names), 3):
        trials.update(batch(directory, packet, names[i:i+3]))
    return scene, trials


@dataclass(frozen=True)
class Differences:
    full: tuple
    integer: tuple
    members: tuple
    count: tuple

    def lengths(self):
        return tuple(map(len, (self.full, self.integer, self.members, self.count)))


def compare(native, trial):
    seen = observed(trial.visits, run_held=True)

    def mismatch(project):
        return tuple(t for t, row in seen.items() if project(row) != project(native[t]))

    return Differences(mismatch(lambda row: row), mismatch(pixels), mismatch(dict.keys), mismatch(len))


def governing(visit):
    return visit.main, visit.held, visit.before, visit.player, visit.late


def created(trial, t):
    return tuple((r.slot, r.x, r.y) for r in trial.rows if r.t == t and r.header and r.kind == "X3FrostFragment")


def lifetime(trial, row):
    return next(r for r in trial.rows if r.t >= row.t and r.slot == row.slot and not r.header)


def markers(trial):
    return tuple((r.t, lifetime(trial, r).t, r.slot, r.x, r.y)
                 for r in trial.rows if r.index == 2**31-1 and r.header)


def added(trial):
    return tuple((r.t, lifetime(trial, r).t, r.slot) for r in trial.rows
                 if r.t in DEATHS and r.header and r.kind == "X3SmallExplosionEffect")


def check(scene, trials):
    require(tuple(trials) == tuple(PLANS), "Missing profile or batch")
    original = trials["original"]
    _, native = host.compare(scene, original.visits, original.rows)
    differences = {}
    for name, trial in trials.items():
        mask, last = PLANS[name]
        require(tuple(trial.visits) == tuple(range(13, last+1)), f"Different observation set in {name}")
        require(all(governing(v) == governing(original.visits[t]) for t, v in trial.visits.items()),
                f"Player, actor, pause or pose changed in {name}")
        require(trial.deaths == [(t, j, 4) for j, t in enumerate(DEATHS) if t <= last],
                f"Different shell order in {name}")
        require(tuple(t for t, _, _ in added(trial)) ==
                tuple(t for j, t in enumerate(DEATHS) if t <= last and mask & (1 << j)),
                f"Different enabled reservations in {name}")
        require(all(len(created(trial, t)) == 4 for t in (3166, 3191)), f"Different issue count in {name}")
        differences[name] = compare(native, trial)
    for name in ("ten-and-hurt", "four-and-hurt"):
        require(not differences[name].full, f"Additional difference at {differences[name].full[:1]} in {name}")
        require(markers(trials[name]) == ((3187, 3204, 0x18F8, 0x60, 0x80),), "Different reserved record")
    require(tuple(r[2] for r in added(trials["ten-and-hurt"])) == IMPACTS, "Divergent explosion order")
    require(added(trials["four-and-hurt"]) == (
        (2838, 2860, 0x1978), (2904, 2929, 0x19B8), (3019, 3041, 0x1958), (3140, 3162, 0x18D8)),
        "Different Crablaster occupations")
    require(differences["ten"].full == differences["ten"].members == tuple(range(3191, 3258)),
            "Different second burst")
    require(differences["last-two"].integer[0] == 3171, "Different carry under last two reservations")
    return differences


def host_owners(trial):
    """Only the interventions. Ordinary Earth Commander reservations follow the host."""
    return tuple((r.t, lifetime(trial, r).t, r.slot, r.x, r.y) for r in trial.rows
                 if r.header and (r.index == 2**31-1 or (r.t in DEATHS and r.kind == "X3SmallExplosionEffect")))


def native_owners(scene):
    """Measure each reservation's independent address, fractions and first vacancy."""
    output = []
    for t in sorted((*DEATHS, 3187, 3565)):
        r = scene.sample(t)
        signature = b"\x02\x05" if t in DEATHS else b"\x0B\x00"
        slot, = [s for s in range(0x1818, 0x1D18, 32) if r[s] and r[s+10:s+12] == signature]
        free = next(k for k in range(t+1, t+64) if not any(scene.sample(k)[slot:slot+2]))
        x, y = r[slot+4], r[slot+7]
        for k in range(t, free):
            rec = scene.sample(k)
            require(rec[slot+10:slot+12] == signature and rec[slot+4] == x and rec[slot+7] == y,
                    f"Different native owner during {t}..{free}")
        output.append((t, free, slot, x, y))
    return tuple(output)


def hexes(values):
    return " ".join(f"{x:02X}" for x in values)


def first(seq):
    return str(seq[0]) if seq else "—"


def render(scene, trials):
    differences = check(scene, trials)
    lines = []
    for name, (mask, last) in PLANS.items():
        d = differences[name]
        full, coarse, slots, counts = d.lengths()
        y = hexes(y for s, _, y in created(trials[name], 3166) if s in (0x1978, 0x1998))
        lines.append(f"| `{name}` | {last} | {y} | {full} | {first(d.full)} | {coarse} | "
                     f"{first(d.integer)} | {slots} | {counts} |")
    native = native_owners(scene)
    matching = [n for n in AGES if host_owners(trials[n]) == native]
    require(len(matching) == 1, "A single recoil age must reproduce all measured reservations")
    name, = matching
    age = AGES[name][0] >> 15
    require(not differences[name].full, "Different full route under measured reservations")
    owners = []
    for born, free, slot, x, y in native:
        kind = "02/05" if born in DEATHS else "0B/00"
        owners.append(f"| {born} | {kind} | ${slot:04X} | {x:02X}/{y:02X} | {free} | {free-born} |")
    return f"""# P02 / P04 · X3 Frost Shield and earlier effects in the shared pool

For ENG-20261231-01, X3 USA and XSharp `{host.TARGET}`.
The [original control](p02-frost-piece-host.md) differs on **92** of
**5,503** observations. In an isolated .NET host, adding a reservation
after the four shell pieces on each Crablaster death and another on
recoil age **{age}** gives **zero** differences in the sets of Frost
piece slots and their complete X,Y positions. The comparator includes
both fractional bytes. The 15 added reservations also match the
recorded addresses, fractions and releases independently. This uses
the same input from pause and the existing camera and recovery schedule.

## How the controls differ

Each trial starts from the same setup. The first twelve use
{len(SOURCES)} source checks against portable symbols. A death is a
Crablaster with `pendingDeath` at entry to the body visit and four
newly pending shell pieces at exit. The ordinary generic explosion
stays in the fixture. After the shell claims, obtain its origin and
call `CreateX3SmallEffect<X3SmallExplosionEffect>` once for selected
deaths. The experiment uses the added instance to hold the slot.
The fixture does no final rendering.

On its first effect pass call `Spawn` for the new instance. This
presents age zero in `BossDefeatExplosion.OnPostSpawn`. The next
eligible pass performs its first advance. The `advance` trial instead
calls the fixture's combined `Activate` on that first pass. This
advances the counter immediately. Recovery and skipped logic visits
matter when converting 22 presented ages to completed observations.

For the isolated hurt control the host takes one free record just
after the player visit at 3187 and releases it at the end of 3204.
This intervention uses a private owner token, the allocator's usual
first free slot and the player origin with the retained fractions.
No slot number or fraction is supplied by the recording. The last
three trials remove both absolute observation tests and repeat this
experiment for every recoil using the player's own counter.

## Results

The labels `ten` and `four` select the first ten deaths through 3140
and the last four of those ten respectively. `last-two` selects
3019 and 3140. The `without` trials remove just one death from
`four-and-hurt`. `advance` uses `ten-and-hurt`. `all-deaths` uses all
13 deaths with the same one isolated hurt reservation. The three
`age` trials use all 13 deaths and both recoil episodes.

All trials start at 13. Last is inclusive. The two Y bytes are for
$1978 and $1998 at 3166. Full and integer count observations with any
difference in the map from slot to XY at the given precision. The last
two columns count differences in slot membership and in the number
of pieces respectively. Each First column gives the first affected
observation for the preceding comparison. A dash means no difference.

| Trial | Last | Y | Full | First | Integer | First | Sets | Count |
| --- | ---: | --- | ---: | ---: | ---: | ---: | ---: | ---: |
{chr(10).join(lines)}

The original player and actor output, recovery holds and the three
pose snapshots match the unmodified control for every input row of
each trial. These are internal comparisons between controls. Only
the piece maps and the individual reservations below are compared
directly with the recording here.

## Why 3166 and 3191 diverge differently

* Reserve $1978 at 2838. Dust on 2841 then uses $1998 and leaves Y
  fraction $20 at release. The shell pieces at 2904 start at
  $1978/$70 and $1998/$20. Omitting the earlier claim changes those
  two starting fractions by +$40 and −$40 respectively.
* Reserve $19B8 at 2904. Dust on 2906 then uses $19D8 and leaves
  $D0 there at 2933. Omitting this death's explosion leaves $90
  there. The first four Frost pieces still agree. The third piece
  at 3191 is the first affected.
* Reserve $1958 at 3019. The ordinary dash spark on 3034 takes
  $1978 and dust on 3036 takes $1998. Omitting only this reservation
  moves the dust to $1978 and adds $40 to its Y residue.
* Reserve $18D8 at 3140. It is still occupied when the 3162
  player pass claims $1918. Only afterward does $18D8 become free.
  In the combined control the hurt reservation at 3187 then uses
  $18F8. The isolated hurt control takes $18D8 instead. At 3251 it
  has the right count even though the slot sets differ.
* Advancing a newly added explosion right after spawning it releases
  $18D8 at 3161. The player spark on 3162 takes $18D8 and the hurt
  claim returns to $18D8 at 3187. As in the trial omitting the 3140
  explosion, the second batch starts at $18F8. The preceding dust
  and its fractions distinguish these two paths.

The [native reuse trace](p02-frost-reuse.md) records the corresponding
writers. The [$0B handler](../native-code/x3/x3-service-04b497.md)
distinguishes the tracking subtype zero from the ground dash subtype.
For the two measured calls, see the [native marker trace](p02-frost-spark.md).

## Recoil without an observation number

The last three trials include two further source checks for
`PlayerX3RecoilPresentation.cs` and `PlayerX1BusterTransitions.cs`.
After a non-held player visit, test `TakingDamage` and
`TakingDamageFrameCounter`. On a matching counter claim one record.
Keep it until the effect pass 17 updates later, or until the player
leaves recoil if earlier. This models occupancy only. It does not
advance the five animation cells or synthesize their images.

Only `{name}` reproduces all the entries below. At ages four and
six the slot and both fractions still match, while claim and release
move one visit early or late respectively. Each row compares
the additional host claim to the recorded small effect with the
indicated ID and subtype. Fractions are hexadecimal X/Y. Free is
the first observation in which the activity word is clear.

| Claim | ID/subtype | Slot | Fractions | Free | Elapsed |
| ---: | --- | --- | --- | ---: | ---: |
{chr(10).join(owners)}

The age test is specific to the two ordinary hits in this route.
For implementation, check the actual player marker, equipment,
inhibition and available slot at the original call. Do not use the
recording's observation numbers as conditions. The results establish
sufficiency in the controlled playback. They leave foreground
priority, drawing, unrelated pool owners, other routes and X1/X2
open. No production engine files change in this experiment.

## Private reproduction

Use the [compiled fixture setup](p02-frost-piece-host.md#reproduction-and-limits)
with the pinned revision, including its .NET 9 output and the
original private X3 data. From `tools/parity` run
`python -B -m unittest test_x3_frost_piece_reservations` or
`python -B managed_x3_frost_piece_reservations.py --write`.
The host runs in five batches of three. Temporary builds live
outside Git. Keep the recording, WRAM, build output and ROM private.
"""


def main():
    import argparse
    import os

    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--directory", type=Path, default=os.getenv("XSHARP_TEST_X3_FROST_PIECES"))
    parser.add_argument("--write", action="store_true")
    args = parser.parse_args()
    if not args.directory:
        parser.error("Provide --directory or XSHARP_TEST_X3_FROST_PIECES")
    output = render(*run(args.directory))
    if args.write:
        DOC.write_text(output, encoding="utf-8", newline="\n")
    elif output != DOC.read_text(encoding="utf-8"):
        raise SystemExit("Different X3 Frost effect reservations")


if __name__ == "__main__":
    main()
