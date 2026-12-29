# B167 · Which part of Speed Burner can hit again?

**Check the weapon ID and its slot at the second contact.**
A normal direct hit stops the main shot against a surviving Sole Solar.
At a longer launch distance the same enemy can die to a second hit
from a separate ground flame. A charged attack can hit repeatedly from
the original slot as the player crosses the target. A submerged normal
shot still has an eligible damage column on the tested Jelly Seeker.

## Controls for a first comparison

These are bounded CPU tests of X2 USA, SHA-1
`637079014421563283cded6aeaa0604597b2e33c`. The
[probe](../../../tools/parity/native_x2_burner_contact.py)
uses the original stage foreground and column admission, a controlled
player and RNG seed 1. Give the receiver four visits, then face left
for one release at `$08:98CD`. Selector `$10` and request 0 or 4
enter `$08:B737`. Age 0 is the first weapon pass. Energy starts
at `$DC00` and becomes `$DB00` or `$D900`. Ordinary controls hold
the player fixed. Charged motion runs the original player routine
`$00:CEA4` from age 1. Both paths execute `$00:CEAB..CF10` and
the subsequent effects pass `$00:D008`.

| Target and player XY at launch | Attack | Age and slot | Damage and HP after contact |
|---|---|---|---|
| Sole Solar 10, (936,952) | Ordinary | 0, `$10D8` | 5, 8 → 3 |
| Sole Solar 10, (968,952) | Ordinary | 4, `$10D8` then 11, `$1118` | 5 each, 8 → 3 → 0 |
| Sole Solar 10, (912,952) | Charged air | 0, 2, 4, 6, 8 in `$10D8` | 1 each, 8 → 3 |
| Jelly Seeker 49, (1038,1594) | Ordinary, submerged | 0, `$10D8` | 1, 4 → 3 |
| Jelly Seeker 49, (1070,1594) | Ordinary, submerged | 5, `$10D8` | 1, 4 → 3 |
| Jelly Seeker 49, (1014,1594) | Charged air | 0, 2, 4, 6 in `$10D8` | 1 each, 4 → 0 |
| Jelly Seeker 49, (1042,1594) | Charged air | 2, 4, 6, 8 in `$10D8` | 1 each, 4 → 0 |

Sole Solar is at (904,952) in the early pose. The [linked charge
control](../native-code/x2/x2-actor-sole-solar.md) starts later at
(904,888). For the moving target compare [Strike Chain](b51-jelly-chain.md)
at the same marker. A special weapon's charge level alone cannot
identify its recontact interval.

## Which test consumes the weapon?

[The shared scan](../native-code/x2/x2-actor-42.md) begins at
`$08:D79A`, file `$04579A`. The receiver is in D. At `$08:D7A0`
strip the HP marker, reject zero HP, a set receiver `+$30` or a
zero receiver `+$0E`. The slot loop needs a live weapon and a
clear weapon `+$30`. At `$08:DAD4`, DBR is `$06`, A is eight bits
and X and Y are words. X identifies the weapon slot. Y is the word
at `$06:F3A4 + 2 × receiver[$28]` plus weapon ID `+$0A`.
Both receivers use row 3. The three column addresses are
`$06:F4D6` (ID `$0E`, 5), `$06:F4DF` (ID `$17`, 1)
and `$06:F4EB` (ID `$23`, 1).

* A surviving hit selects major state 8, clears the secondary state
  and increments the weapon gate at `$08:DB23`. A kill selects 6,
  preserves the secondary state and leaves the gate open. At the
  byte-width exit `$08:DB78` the observed results are 1 or `$FF`
  with N set on a kill. HP bit 7 marks this visit.
* Place a copy of the receiver in the next slot. With HP equal
  to the damage in the lower slot and 8 in the next, both take the
  hit in one pass, first 6/0 then 8/1 for state/gate. Reverse the
  HP order and only the lower slot takes damage. Two lethal hits leave
  6/0 twice. This holds for the ordinary and carried attacks.
* With only the row changed, row 5 gives zero damage, marked HP
  `$88`, 8/1, A=0 and Z set. Row 0 gives `$80`, unchanged HP 8,
  4/1, A=0 and Z and V set. Inhibiting the receiver before the scan,
  skipping its pass or running the weapon after the receiver prevents
  the initial lookup. These cases use distinct branches.

## Ordinary shot and secondary flame

[The controller](../native-code/x2/x2-pool-f90d-0e.md) uses
`$02:ADB5`, file `$012DB5`. States 4, 6 and 8 share `$02:AF16`.
The close shot remains at (911,944) with its gate set. Age 11
selects release and age 12 removes the weapon. No other hit occurs.

At distance 64, age 4 has clock 8. `$02:AF7B` requires the low two
bits clear. The surface test allows `$02:AF8E` to reserve `$1118`
before the main shot moves from (928,944) to (923,944). The child
is initialized in the same pass with parameter 1, descriptor
`$B7C4` and both state and inhibit byte `$0C`. The parent hits
after this allocation. At age 6 the child sees surface bit 2,
selects secondary state 2 and clears the gate at `$02:AEC0`.
At age 11 the flame at (920,935) kills with timer 55. Its nonzero
parameter sends it straight to release on age 12. The parent
remains inhibited. Starting that same age-4 pass with clock 7
prevents the request, preserves the 5-point parent hit and leaves
3 HP through age 12.

At the swimming target `$02:B049` changes the existing ID to `$23`
and parameter to `$0E`. The age-5 sample has weapon `+$0E=1`
without bit 7, but still hits. The next dispatch frees it.
Check the weapon's response byte separately from its draw bit.

## Carried attack and a hidden contact

[The charged follower](../native-code/x2/x2-pool-f90d-17.md)
at `$02:B04C`, file `$01304C`, posts `$DE`. On age 1 the
[player](../native-code/x2/x2-speed-burner.md) accepts action
`$5E` at `$08:C664` and enters `$08:ACFD`. Weapon states 4, 6 and 8
share `$02:B0B3`. It restores state 2, clears `+$30` and continues
to `$02:B0CD`, which toggles bit zero. The update after a hit
therefore rejects contact. The next can accept one if overlap
remains. In the third Jelly control the integer player X values
are 1033, 1024, 1015, 1006 at the four hits.

In an isolated fork after the first hit at (912,952), supply the
queued air action at fixed Y. With `$0A48=0` and a nonzero
`$1F40` strictly below 952, `$02:B0F9` stores the low byte of
the threshold into the inhibit field. Values 767, 768 and 769
all suppress the draw. Only 768 writes zero, allowing another
hit on age 1. Equality submits normally. A separate `$0A48=1`
control suppresses and writes 1. This boundary is synthetic.

## Compiled comparison and reproduction

At [ca446c28](https://github.com/sharivan/XSharp/tree/ca446c283199bf107b5a92f8aff9a1259dec39bd),
the [compiled probe](../../../tools/parity/test_x2_burner_contact_managed.py)
resolves ordinary and charged base damage to 2 and 4 on fresh
instances of both receivers. The first accepted dry contacts
above use 5 and 1. The compiled dry aura gate independently agrees
with alternating eligibility at ages 0–8. The ordinary water
controller begins in state 14 with `CanDamage=false`, whereas the
original converted slot reaches the row-three lookup. Check these
paths separately from the [wheel timer](b167-spin-wheel.md).
The managed checks use local helpers. They do not certify a loaded
level or a whole recording. In the later [Jelly Seeker change](https://github.com/sharivan/XSharp/blob/b278f85d130287be3f85d863e2b8356148211937/XSharp.Enemies.X2/Enemies/Functional/JellySeeker.cs)
the explicit row-three condition is limited to IDs `$0C` and `$15`.
Repeat the compiled checks before attributing the result to that build.

Run the [seven native tests](../../../tools/parity/test_x2_burner_contact.py)
with `XSHARP_TEST_ROM_X2`. For the compiled check, use .NET 9,
`XSHARP_TEST_CA_BUILD` pointing to the test output and the Git
object above. The probe verifies three DLL and portable PDB pairs
and eight source hashes.

```sh
cd tools/parity
python -B -m unittest -v test_x2_burner_contact test_x2_burner_contact_managed
```
