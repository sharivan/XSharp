# B90 · Sky Farmer and Rightod read applied weather

The carrier and the hatchling have separate sampling rules. The
[weather orbs](x2-weather-orbs.md) submit commands. The actor reads
the applied scene byte at $1F53. The current candidate may not be the
published weather.

| Applied byte | Sky Farmer at allocation | Rightod during ordinary checks |
|---|---|---|
| 0 or 1 | Capsule subtype 1 | Clear |
| 2 | Retire before creating a capsule | Dormant |
| 3 | Capsule subtype 0 | Rain |
| Other values | Capsule subtype 1 | Clear |
| No published value | Authored carrier setting | Authored hatchling setting |

[Sky Farmer](../native-code/x2/x2-actor-sky-farmer.md) at $02:BCCA
tests weather two before the capsule allocation. At $02:BD18 it
chooses subtype zero only for three. Changing the weather on the
following update leaves the carrier and its existing capsule alone.
Impact adds $27 to the subtype byte. Subtype zero therefore produces
Rightod and subtype one produces Sabottein.

[Rightod](../native-code/x2/x2-actor-rightod.md) checks again during
opening, pursuit and attachment. The [free-body calls](../native-code/x2/x2-shared-02c289.md)
include $02:C21B, $02:C2BF and $02:C344. The attached check is
$02:C42F. The existing movement controller handles the phase-specific
transitions. A charged body first discharges before falling under
weather two.

## Controls

The original CPU runs the Sponge placement and its following enemy
pass under five values of $1F53 in `test_x2_weather_seed_source.py`.
The neighboring Rightod opening, weather changes, pursuit and dormancy
checks remain in `test_x2_bank02_actors.py`. In the engine,
`X2WeatherSeedSourceTests` exercises both authored settings, the five
applied values and a live sequence of dormancy, waking, charging and
discharge without a new actor. Before the change the carrier always
used its authored flag. Rightod began hunting during a dormant interval.

This verifies the consumers of the weather source. It does not establish
the full storm clock, attachment gravity, lightning overlap, every
projectile slot or a rendered movie.
