"""B353. Dispatch compiled Jedi idle, guarding and shooting callbacks."""
from pathlib import Path

from managed_clock_control import run_control
from managed_field_symbols import documents, source_bytes
import managed_x1_jedi_slash as slash

EXTRA = ("XSharpShared/Engine/SnesRandom.cs", "XSharp/Engine/Entities/SpriteState.cs",
         "XSharp/Engine/Entities/Enemies/Bosses/Sigma/JediSigmaShot.cs")
SOURCES = (*slash.SOURCES, *EXTRA)


def program():
    # Reuse the verified entity and placeholder poses without running the
    # independent origin matrix in the slash control.
    setup, marker, _ = slash.PROGRAM.partition("while (Console.ReadLine() is string row)")
    if not marker:
        raise ValueError("Review the Jedi callback fixture")
    return setup + r"""
var first = typeof(JediSigma).GetField("firstAttack", instance);
var prior = typeof(JediSigma).GetField("lastState", instance);
place.Invoke(sigma, [new Vector(168, 175)]);
place.Invoke(player, [new Vector(128, 176)]);
int draws = 0;
engine.RNG.Advanced += (_, _) => draws++;

// Exercise the actual state setters so OnStartIdle sees the prior state.
sigma.State = JediSigmaState.IDLE;
first.SetValue(sigma, true);
engine.RNG.UpdateSeed(0x00EB);
sigma.CompleteThink();
if (sigma.State != JediSigmaState.ATTACKING) throw new InvalidDataException("Opening attack");
sigma.CompleteThink();
if (sigma.State != JediSigmaState.SLASHING) throw new InvalidDataException("Slash");
for (int t = 0; t < 45; t++)
{
    if (sigma.State != JediSigmaState.SLASHING) throw new InvalidDataException("Early slash exit");
    sigma.CompleteThink();
}
if (sigma.State != JediSigmaState.IDLE) throw new InvalidDataException("Late slash exit");
var last = prior.GetValue(sigma);
int stayed = 0;
for (int t = 0; t < 240; t++)
{
    sigma.CompleteThink();
    if (sigma.State != JediSigmaState.IDLE) break;
    stayed++;
}
Console.WriteLine($"idle {last} {stayed} {sigma.State} {engine.RNG.Value} {draws}");
while (Console.ReadLine() is string row)
{
    ushort seed = ushort.Parse(row);
    engine.RNG.UpdateSeed(seed);
    draws = 0;
    sigma.State = JediSigmaState.IDLE;
    sigma.State = JediSigmaState.DEFENDING;
    for (int t = 0; t < 7; t++)
    {
        sigma.CompleteThink();
        if (sigma.State != JediSigmaState.DEFENDING) throw new InvalidDataException("Early decision");
    }
    sigma.CompleteThink();
    var choice = sigma.State;
    int held = 0;
    if (choice == JediSigmaState.SHOOTING)
    {
        for (int t = 0; t < 101; t++)
        {
            sigma.CompleteThink();
            if (sigma.State != JediSigmaState.SHOOTING) break;
            held++;
        }
    }
    Console.WriteLine($"guard {seed} {choice} {engine.RNG.Value} {draws} {held} {engine.Entities.OfType<JediSigmaShot>().Count()}");
}
"""


def commands(build, seeds):
    slash.check_sources()
    for path in EXTRA:
        if source_bytes(path, revision=slash.BUILD) != source_bytes(path, revision=slash.REVISION):
            raise ValueError("Review changes in " + path)
    directory = Path(build).expanduser().resolve(strict=True)
    rows = list(documents(directory, SOURCES, revision=slash.BUILD))
    rows.extend(str(seed) for seed in seeds)
    return run_control(directory, program(), rows)
