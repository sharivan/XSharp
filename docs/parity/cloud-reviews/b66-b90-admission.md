# B66 and B90 · What changed in the X2 stage plans on December 29

**The extra actions are Hunter doors.** Wire Sponge gains one
action and Magna Centipede gains two. None of these actions supplies
the orb receiver, the falling-block owner or its dynamic child.
The stage packages have the same digests on every run.

| XSharp source | Stage 02 actions | Captured object actions | Stage 05 actions | Captured object actions |
|---|---:|---:|---:|---:|
| [999a448e](https://github.com/sharivan/XSharp/tree/999a448e642383ac27becbd99b747a622864db12) | 110 | 39 | 115 | 50 |
| [ec8ed7b1](https://github.com/sharivan/XSharp/tree/ec8ed7b1f05dcf0276c00523dfdbc5686c5e08a7) | 111 | 39 | 117 | 50 |
| [ca446c28](https://github.com/sharivan/XSharp/tree/ca446c283199bf107b5a92f8aff9a1259dec39bd) | 111 | 39 | 117 | 50 |

The [placement branch](https://github.com/sharivan/XSharp/blob/ec8ed7b1f05dcf0276c00523dfdbc5686c5e08a7/XSharp/Engine/IO/LevelEntityLoader.cs#L293-L307)
looks for type 0, ID `$11`. The parameter with bit seven removed
must be below 10. It also requires a type 3, ID `$36`, subtype zero
record in the same event stream. In each test the loader receives
a fresh copy in memory with one native row removed. All other
entries, including the authored entity table, remain intact.

| Stage | Native row removed | Coordinates | Parameter | Actions lost at 999a448e | Actions lost at ec8ed7b1 and ca446c28 |
|---|---:|---|---|---:|---:|
| Wire Sponge | 66 | (2808,1127) | `$82` | 0 | 1 |
| Wire Sponge | 69, common marker | (2944,1152) | `$00` | 0 | 1 |
| Magna Centipede | 81 | (5368,1719) | `$08` | 0 | 1 |
| Magna Centipede | 93 | (5624,1719) | `$89` | 0 | 1 |
| Magna Centipede | 96, common marker | (5760,1584) | `$00` | 0 | 2 |

Captured object actions have both an ID and a position in their
closure. Those counts stay at 39 and 50 for every deletion in the
table. The marker controls are independent of the original event
tests below. Counts alone cannot prove unchanged closure contents.

## B66 · Scanner and column owner

Deleting native record 59 at (3960,400) still leaves the ordered
plan keys unchanged. Deleting authored object 66 at (4240,1608)
removes the one scanner action. The [original table](b66-scanner-admission.md)
distinguishes this type 3 actor `$3D` from the earlier type 0
controller `$15` and the dynamically requested actor `$41`.

The eight combinations of original slots, native options and
mounting create one scanner each. The direct `$41` lookup returns
false and a null actor in all eight. A second run of `ec8ed7b1`
with the optional scanner bank verified by digest gives the same
results. The direct lookup tests the registered factory. A future
owner could create its blocks privately.

For the next comparison, admit the owner before the descent. Check
its [108 drop requests and two captures](b66-scanner-blocks.md).
The first release matters because the owner misses 512–618 and
the later slots miss 511–617. Keep the layout changes and rendered
result as separate checks.

## B90 · Automatic weather and shot receivers

All four `$20` actions execute. In eight configurations, the 32
real lookups create no orb. A temporary subtype-zero factory sees
all 32 requests at their original positions. A neighboring
`SoleSolar` control succeeds with its enemy module. See the
[placement trace](../native-weather/admission.md) for both tables
and the co-located `$2B` action.

A working selector can coexist with this omission. In the [recorded
weather controls](p04-wire-weather.md) the compiled automatic
transition matches 11,028 updates when given the observed player
visits. In [Basic Movements](p04-wire-basic.md), removing the first
orb at 1890 removes one submission and advances the command by
21,650 clocks without changing the four RNG results. Changing only
the owner's old region prevents the automatic queue edit. Test
[manual shots](../native-weather/commands.md) only after the
receiver appears, with the automatic path running separately.

## Repeat the checks

Run [the scanner tests](../../../tools/parity/test_x2_scanner_admission.py)
and [the weather tests](../../../tools/parity/test_x2_weather_admission.py)
from XSharp. The two package checks run without assemblies. For the
compiled comparisons set these variables to private Release net9.0
folders containing the DLLs and portable PDBs. The [shared control](../../../tools/parity/managed_x2_field_plan.py)
checks the relevant source documents and the linked Sandbox factory.

| Revision | Build path variable | Optional scanner-bank expectation, 0 or 1 |
|---|---|---|
| 999a448e | `XSHARP_TEST_CLOCK_BUILD` | `XSHARP_TEST_SCANNER_BANK` |
| ec8ed7b1 | `XSHARP_TEST_DEC29_BUILD` | `XSHARP_TEST_DEC29_SCANNER_BANK` |
| ca446c28 | `XSHARP_TEST_CA_BUILD` | `XSHARP_TEST_CA_SCANNER_BANK` |

The Linux comparison uses isolated source projections and muted
test hosts. The `ec8ed7b1` test projection adds a local global
alias for `PrecacheAction` to compile the three files missing
their graphics imports. The `ca446c28` projection builds without
that alias. No tested source document was changed.
No live rendering or complete level replay is inferred.

```sh
python -B tools/parity/test_x2_weather_admission.py
python -B tools/parity/test_x2_scanner_admission.py
```
