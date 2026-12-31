# X3 P02. How the dash spark moves a Frost fragment

## Current controller check

Using the live recovery action and forcing that same owner now
agree. Suppressing held effect visits changes the spark in the
350–357 and 764–767 windows without displacing either dust or
ice there. Both runs keep fraction 160 at 2059. The later swap
of the dust and spark between $18F8 and $1918 at 3962 is still
observable. The CPU trial that disables the action test remains
a separate comparison.

## Earlier investigation

After the [held fragments](../native-x3-frost-freeze/README.md)
advance, the first remaining ice mismatch is at 787. It begins with
the lifetime of another effect. An occupied ground spark delays
reuse of $1978 by dust. Dust then occupies $19F8 just before the
next four pieces request slots. The later difference at 2059 is a
retained Y fraction from that same choice.

## Two tests on the CPU

The [four controls](../../../tools/parity/test_x3_frost_spark_action.py)
start independently at the waits before 349, 763 and 3962. The
unchanged case checks all 8192 bytes of low WRAM at all 47 observations.
They hold the controller, scheduler waits and other effects fixed.
Change either condition, both, or neither.

* At $00:DB34, D points at a negative $81 header on ID $0B, subtype
  1. Returning zero for that read alone skips this spark's restricted
  visit. The next ordinary sweep uses $00:DB0F. Dust $31 has a positive
  header and does not receive the corresponding restricted update.
* On a visit, $01:F613 loads $09DA. With X=1, DBR=$06 and byte A and
  indices, $01:F616 compares the result to $06:D8CB, value $14.
  Returning $14 when this load alone reads $18 models a still-dashing
  owner. The stored player action remains $18. A match still allows
  the animation end check to retire the spark.

The collection update still reads $14. From 764 through the resumed
update at 768 the player action is $18. At 768, $1F29 has already
cleared. A skipped visit therefore still permits retirement before
dust allocates on 770, provided the spark reads the current action.

| Restricted visit | Use action $18 | First exit from $1978 | Second exit | $1978 at 770 | $1978 at 787 | $19F8 at 787 |
| --- | --- | ---: | ---: | --- | --- | --- |
| Yes | Yes | 350 | 764 | dust | dust | ice |
| Yes | No | 350 | 776 | spark | dust | ice |
| No | Yes | 358 | 768 | dust | dust | ice |
| No | No | 359 | 783 | spark | ice | dust |

The earlier spark is near the animation end at 349. The one active
at 763 was issued just before the suspension at 762. Aging during
the recovery makes the second spark retire at 776 even with a
continuously matching owner. This returns the same **set** of slots
to dust at 779 but gives them different ages.

The double omission leaves $1978 in the $0780 list after $0B48 at
777. The other three paths contain only $0B48 in that list. At
$03:8F19 match the stacked S, A and X=$1318 and measure Y, which
is $D0 in the first case and $C0 otherwise. The [probe](../../../tools/parity/native_x3_frost_spark_probe.py)
interrupts at this analogous actor and checks all other registers.
It leaves Y untouched and validates the original vectors at 781,
784 and 788. This compares admission choices at controlled interrupt
locations. The changed path gives no independent clock prediction.
All four runs agree throughout $09D6–$1817 in 763–788.

## Corresponding XSharp controls

The [managed trial](../../../tools/parity/test_x3_catfish_managed_frost_spark.py)
uses the same private `999a448e` build and fragment dispatch as the
linked comparison. The implementation in `ca446c28` still has these
conditions. `X3GroundDashSpark.UpdateAfterCamera` is true, so the
ordinary post-camera gate skips the spark while `Freezing` is true.
`AdvanceSpark` uses `Player.Dashing`, which remains true on this
recording through the released update. `BaseEngine.FinishX3Recovery`
holds the player for that update. A pose retained during recovery
therefore answers a different question from the $09DA action check.

The trial independently calls the existing spark controller during
the freeze and ends a pending spark on a held player visit. The
collection visit itself has no such player hold. Ending the spark
uses `Kill()` only for this effect. The experiment leaves the player
and movement logic untouched. These are local tests of the two
conditions, with the [earlier host assumptions](../native-x3-frost-freeze/README.md).

| Profile | Ground spark slot mismatches | Ground dust slot mismatches | Ice slot or 8.8 position mismatches |
| --- | ---: | ---: | ---: |
| `spark-control` | 28 | 43 | 61 |
| `spark-visit` | 12 | 18 | 0 |
| `spark-owner` | 12 | 0 | 0 |
| `spark-both` | 0 | 0 | 0 |

Counts are observations from 13 through 870. The main output agrees
across all four profiles at every one of those 858 observations.
An ice-only comparison would accept both single changes even though
each leaves twelve spark mismatches. The controls track ground
effects separately from the [other three subtypes](../native-x3-catfish-sparks/README.md).

## Retained fraction

With both omissions, $19F8 holds dust from age zero at 779 through
age 24 at 812. Starting from Y fraction 64, the 24 steps of
`X3DashDust.AdvanceDust` subtract 16 times the sum of ages 1 through
24 in 8.8 units. The retained fraction is 128 modulo 256. In the
original, $19F8 holds ice with Y fraction 64 at 787 and 160 at 847.
It remains vacant with fraction 160 in every sample from 848 through
2058. On reuse at 2059 the control is 32/256 pixel above the original.
The combined test agrees with the original through the retirement
boundary in this window. Other differences after this reuse require
their own checks.

## A later change of slot

At 3952 the recorded $18D8 still holds effect $02. The managed dust
already uses this slot. At 3962 the native ground spark uses $1918
and dust uses $18F8. In the combined profile those roles reverse.
Both spark lifetimes end on 3963 and both sets of active kinds agree
in 3962–3971. Do not extend the earlier slot agreement to this hold.

## Repeat

From `tools/parity` use `XSHARP_TEST_ROM_X3` and
`XSHARP_TEST_X3_CAPTURES` with
`python -B -m unittest test_x3_frost_spark_action`. The managed suite
`test_x3_catfish_managed_frost_spark` also requires .NET 9 and
`XSHARP_TEST_X3_FROST_INITIAL_WRAM` and
`XSHARP_TEST_X3_EARTH_MANAGED` from the linked setup. All recordings,
memory samples and logical metadata remain private.
