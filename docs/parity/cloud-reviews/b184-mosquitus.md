# R36 / B184 · Mosquitus admission in Doppler II

**A direct stage `$0B` start admits `$5B/00` even with Zero unavailable
and no prior Vile victory.** On the stage-select path the Vile outcome
determines which event stream is loaded. In the compiled Sandbox test
the stage 11 action reaches a missing factory.

## Choose the stream before testing the room

At `$00:C4D4` use `$1FAF=1`. The first write to `$1FAE` at
`$00:C4E2` selects `$0B`. The [Vile outcome test](../native-code/x3/x3-doppler-route.md#00c4df)
at `$00:C4E9..EE` preserves it only for `$1FD8 & $10`. Otherwise
`$00:C4F2` stores `$0E`. All 256 input bytes follow that rule.

| Entry | Outcome bits 5 and 4 | Stream | Mosquitus | Later encounter |
| --- | --- | --- | --- | --- |
| Menu | `$00` or retreat `$20` | `$0E` | absent | event 90, `$63`, (5024,640) |
| Menu | `$10` or destruction and completion `$30` | `$0B` | event 40 | event 87, `$4A`, (4384,384) |
| Direct `$0B` | all four controls | `$0B` | event 40 | event 87 |
| Direct `$0E` | all four controls | `$0E` | absent | event 90 |

The direct tests supply the stage ID before `$00:DD75`. Both streams
have `$07/04` doors at (2552,1943) and (3064,1943). Only `$0B` has
the type 3 entry at `$3C:F6EE`, (2752,1920), flags 4. It is the only
type 3 `$5B` in all stage directories.

## Character controls and occupancy

The [CPU tests](../../../tools/parity/test_x3_mosquitus.py) combine
three entry paths, four Vile masks and six character controls, making
72 crossings. With a normal player action, `$00:CBB2..CBFD` produces
these values before the placement scan.

| `$0A8E` | `$1FE1` | `$1FB2` | `$1F5D` | `$1F11` |
| ---: | ---: | ---: | ---: | ---: |
| 0 | 0 | 0 | 0 | 0 |
| 0 | 1 | 0 | 0 | 4 |
| 0 | 0 | `$40` | 0 | 4 |
| 0 | 0 | 0 | `$80` | 4 |
| 2 | 1 | 0 | 0 | 2 |
| 2 | 1 | 0 | `$80` | 4 |

None changes admission. With `$0B`, camera X 2495 → 2496 at Y 1792
reaches `$00:DE3A`, allocates through `$02:D8A7`, and claims
`$7E:FACA` at `$00:DF4A`. Slot `$0D18` receives header 1, selector
`$5B`, subtype zero and link `$FACA`. The other three camera directions
also admit it once.

* Repeating the crossing while claimed creates no second enemy.
  The directory rebuild at `$00:DDEE..DDF6` preserves an old `$87`,
  so that synthetic history skips the actor. It clears 1 and `$FF`.
* Fifteen slots with only the second header byte nonzero also prevent
  admission. The marker stays free. On another crossing with just
  the last slot free, that slot receives the actor.
* `$0040=1` holds an admitted actor at `$08:9231..34`. Eight such
  visits leave the marker claimed and the action and `$1F5F` at zero.

With the camera held still, count the first released enemy sweep as
zero. [The actor](../native-code/x3/x3-actor-5b.md#089231) sets
`+$02=2`, `+$39=30` and bit 0 of `$1F5F`. Visit 30 decrements to
zero. Visit 31 sets `+$02=4`, HP 32, contact 8, descriptor `$ED48`
and position (2816,1856), camera plus (320,64). At −3 pixels per
visit the first `+$0E=$81` is visit 42 at (2783,1856). Mode 2
starts on 74 at (2687,1856).

A separate synthetic jump to defeat mode 4, substep zero, reaches
`$08:95F7`. Active Zero (`$0A8E=2`) selects `+$3B=8`, including
with `$1F11=4`. X selects `+$3B=2` and sets `+$0B=2`. These are
local CPU visits with fixed surroundings. No frame number was supplied
for the report.

## First compiled difference

The private `b278f85d` build excludes `X3GravityWellLightTests.cs`
because of CS0103. [The package and action tests](../../../tools/parity/test_x3_mosquitus_managed.py)
check both original slot settings with the nine Sandbox modules.
In `X3/11.xlevel`, native entry 40 and authored object 36 agree on
`$5B/00` and (2752,1920). `StageObjectEnabled(91)` is true. Executing
the prepared action creates zero entities. No X3 registration for
91 exists and `TryCreate` returns false with a null actor. A temporary
subtype-zero registration observes exactly one request per execution
at the correct position. Entry 87, authored object 74, still resolves
to the registered type `VoltKurageil`.

Set `XSHARP_TEST_ROM_X3` to the private USA image and
`XSHARP_TEST_B2_BUILD` to the matching Release net9.0 test folder.
Run from the repository root.

```sh
PYTHONPATH=tools/parity python -B -m unittest -v test_x3_mosquitus test_x3_mosquitus_managed
```
