# P04 · Sea Canthller's two firing parts read different signals

The turret can fill three slots on the turn that consumes command 2.
The bubble launcher sees command 4 on **509**, but the first
possible allocation is still **27 logic turns** away at the end of
display **660**. A display count alone advances that sequence too fast.

The [CPU tests](../../../tools/parity/test_x2_sea_attacks.py) start at
`$03:90C5` for setup and ordinary updates. They also isolate the attack
helpers for the failure cases. Only the request boundary at `$00:851E`
is stubbed in the volley control. No movie, device firmware or compiled
engine is needed for these probes.

## Measured through display 660

The [timing run](p04-sea-clock.md) supplies end-of-display records.
The [linked-part check](../../../tools/parity/test_x2_sea_clock.py)
advances an isolated launcher only on observed player calls and
compares its state, marker and timer on every display from 509 to 660.
The body is `$0D18`, part 6 is `$0D98` and part 2 is `$0E98`.

| Display | State |
| ---: | --- |
| 204–216 | Both child slots are occupied. Primary state is zero. `$0040` is 2. |
| 217 | `$0040` is now zero. Both primary states are still zero. |
| 218 | Both enter state 2 with timer 16. Integer X is still 128. |
| 219 | Both copy integer X 151 and keep their own fractions. Timer is 15. |
| 508 | Shots at `$1318/$1358/$1398` have ID `$13`, parameters 0/1/2, integer X 380/386/393 and Y 1181. Body `+$3B` is clear. |
| 509 | All three shots are in state 2. Body `+$3B` is 4. Part 6 has `+$03=2` and timer 31. |
| 570, 632, 660 | Bubble ages 31, 63 and 85. Timers are 32, 48 and 26 respectively. |

Count 509 as age zero. From 509 through 660 there are 86 admitted
player turns in 152 displays. On this stretch each also advances the
launcher. Check `+$03`, `+$0F` and `+$13` on the child before and after
its turn. Keep the body's command and the live volley count `$1F59`
separate. One volley projectile still occupies `$1398` at 660.

## Cartridge controls

* [Setup](../native-code/x2/x2-actor-sea-canthller.md) returns without
  writes for nonzero `$0040`, including `$80`. On release it installs the
  subtype and HP. The **following** turn copies the parent's integer
  position at `$03:9487` before dispatch. Neither fraction is copied.
* [Part 2](../native-code/x2/x2-pool-fa37-13.md) checks HP and the body
  command. A command other than 2 returns with wide indices. The caller
  restores byte widths at `$03:916C`. A negative count is first reset to
  zero. Each successful allocation consumes the current count as its
  parameter and then increments it. Capacity three or a full pool clears
  the order while preserving previous successful allocations.
* [Part 6](../native-code/x2/x2-pool-fa37-12.md) checks HP and command
  only while unarmed. Command 4 starts sequence 11. On subsequent turns
  the attack reads the **incoming** flags and the sequence ticks later
  at `$03:918C`. In the isolated continuation, age 111 produces flag 1,
  age 112 allocates ID `$12` at the child's integer X plus 60 and copies
  the body link to projectile `+$37`. Age 160 produces flag `$80`.
  Age 161 clears the order and latch and selects sequence 14.
* A synthetic armed helper call with a full pool leaves its latch and
  order intact. Holding a nonzero low flag without a sequence tick lets
  a later call retry. Flag `$81` clears the order without attempting a
  shot. The natural marker lasts one turn, so the held-flag control
  establishes no automatic retry on the next ordinary update.

The continuation after age 85 holds the body still and leaves projectile
slots available. It supplies a phase check for an isolated launcher.
Actual later shot and release displays require the later actor schedule,
health and pool occupancy.

```sh
python -B -m unittest discover -s tools/parity -p test_x2_sea_attacks.py
```

Set `XSHARP_TEST_ROM_X2` to the pinned USA image before running the tests.
For the separate comparison against the private timing run, also set
`XSHARP_TEST_SEA_TIMING` and run `python -B -m unittest -v test_x2_sea_clock.LinkedParts`
from `tools/parity`.
