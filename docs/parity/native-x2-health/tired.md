# B99 • Standing during a refill at low health

At **4 of 16 HP** the first difference occurs on contact. X2 selects
the low-health standing pose. XSharp at `999a448e` selects ordinary
standing. On the original, the low-health sequence is still running
50 player visits after contact, even though health has risen to 6.

The [native check](../../../tools/parity/test_x2_health_tired.py)
uses the [grounded health capsule](README.md) at X=126, no input
and a fresh standing action. Visit 0 includes the pickup. Each
$00:CE73 visit is followed by the health meter at $00:D4A7, M8/X16
and $1F22=2. The meter sees the award's bit 7 in $09FF on visits
4 and 8. It reaches [$00:D566](../native-code/x2/x2-shared-00d4bb.md)
to clear that bit before the next player visit. This matters because
[$08:BFAD](../native-code/x2/x2-shared-08bfad.md) compares the whole
health byte against the unsigned, truncated quarter of $1FD1.

| Visit | HP after meter | Player action and step | Observed effect |
|---:|---:|---|---|
| 0 | 4 | $00/02 | +$73=30 selects raw image $1E with one tick |
| 1–3 | 4 | $18/00 | Standing step two is saved in +$A6 |
| 4 | 5 | $18/00 | The player test preceded the first award |
| 5 | 5 | $18/00 | $08:BFCB clears the active step and $08:BFCD clears +$73 |
| 8–9 | 6 | $18/00 | Saved step two survives both the second award and the release request |
| 10 | 6 | $00/02 | $08:962B restores step two and the old sequence advances to $9E with nine ticks |
| 30 | 6 | $00/02 | The same sequence reaches $1F |
| 49–50 | 6 | $00/02 | Images $1E and $9E recur with +$73 still zero |

Restoring step two bypasses [the initializer](../native-code/x2/x2-player-states.md)
at $08:96A3, including its choice at $08:96CE. Two Right visits
starting on 11, then two neutral visits, leave X standing with
ordinary image zero and 79 ticks. Starting at 3 HP shifts the recovery
edge to visit 9. Starting at 2 stays low through release. At 5 the
first standing pose is ordinary. Starting at 4 with the large capsule
also clears +$73 on visit 5 and resumes the saved sequence on 34.

The [compiled selection check](../../../tools/parity/test_x2_health_tired_managed.py)
reads `Player.Tired` and calls `GetAnimation(STAND, false)` with
distinct standing and low-health slots. For capacities 16, 18, 20,
28 and 32 it samples one HP below, at and one above the integer
quarter. The X2 and X3 profiles use a strict comparison against
one quarter. X1 strict includes equality, as the X2 CPU does. At
capacity 18 both criteria accept 4 HP. At capacities divisible by
four the middle case differs. These 45 compiled selections isolate
the predicate. They do not establish the lifetime of an existing
managed sequence or native X3 behavior.
