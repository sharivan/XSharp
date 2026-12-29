# B167 • Matching Triad Thunder hit owners in XSharp

In the [host controls](../../../tools/parity/test_x3_b167_triad_managed.py)
**one node can debit both bodies despite first-target survival**.
The same happens with the charged field. With just one surviving
body the next debit arrives one visit after contact. The
[CPU walk](b167-x3-triad.md) breaks the ordinary link on survival.
For the charged field it requires another player marker before
the next debit.

### Matching ordinary receivers

All host receivers here are real Crablaster objects. A 31 HP
Crablaster is a controlled adjustment to vary survival without
changing receiver class. The matching CPU test gives that same
body 31 HP. It agrees with the ordinary 31 HP Hamma Hamma
trial on the CPU for these contact windows.

Visit 0 is first contact. Start the two bodies at 31,12 HP in
that order. The ordinary node trial starts at t9 and the early
charged trial at t26. Each receiver runs its own
`CheckFirstX3Weapon` through the ordinary actor update.

| Visit | CPU node | CPU early field | Host node or field |
| --- | --- | --- | --- |
| 0 | 16, 12 | 16, 12 | 16, 0 |
| 1 | 16, 12 | 16, 12 | 1, 0 |
| 2 | 16, 12 | 1, 12 | 0, 0 |
| 3 | 16, 12 | 1, 12 | 0, 0 |
| 4 | 16, 12 | 0, 0 | 0, 0 |

Reverse the order and both sides first give 0,16. On visit 1
the host already gives 0,1. The CPU ordinary node stays spent.
The CPU field next takes 15 on visit 2. Two full 12 HP
Crablasters both die on first contact in all three trials.
The same-pass owner for those two deaths is $10D8 on both
sides. In the host `TakeDamageEvent` also reports $10D8
for both receivers after a first **survivor**.

The actor's defense row still applies. The normal node's raw
damage is 15. The charged field reports 48 while the body loses
15. The clock and ownership differences arise with matching
first-body debits.

### Same-pass and next-visit decisions

In a separate 31,12 control, after the first actor's surviving
hit we set only that shot's `Damage` to zero for the rest of
the pass. This restores 16,12 and prevents the second damage
event. We make no change on visit 1. The weapon update restores
damage and both receive a debit on that visit, leaving 1,0.
`X3TriadThunderWeapon.Sync` reads node or field eligibility anew,
and `CanHit` considers the current damage, field mask and
geometry. A one-pass suppression cannot reproduce the CPU
link loss or marker wait.

For late field contact the host sees the same cast change from
$20 to $40 at t85. Both ground records then gain damage.
The camera-center host target still takes only the field,
as the owner events show.

| Single 31 HP body | CPU HP, visits 0–4 | Host HP, visits 0–4 |
| --- | --- | --- |
| First contact t83 | 16, 16, 1, 1, 1 | 16, 1, 0, 0, 0 |
| First contact t84 | 16, 16, 16, 16, 16 | 16, 1, 0, 0, 0 |

On CPU a surviving hit has cleared the action. Waiting on t84
can still read $20, while waiting on t85 no longer can.
The managed field remains released in both trials.

### Connecting arcs

Here first contact is t44. Six records exist. All three
connecting arcs overlap the bodies in the host, and each actor
selects $1198. The CPU uses $1198 then $11D8. Both sides first
leave 7,7 HP. On t45 the CPU uses $1218 against the first
receiver alone for 2,7 HP. The host uses $1198 twice again
for 2,2 HP. At t46 both sides kill both but the CPU's final
owner is a node at $1118. This comparison isolates the first
actor visits. Later movement and player damage are separate.

## Reproduction

Use the [Crablaster control setup](b167-x3-fang-managed.md#scope-and-reproduction).
From `tools/parity` run the following commands with the private
X3 USA ROM and the same `XSHARP_TEST_X3_DRILL_CA_MANAGED` and
`XSHARP_TEST_X3_DRILL_B2_MANAGED` directories.

```sh
python -B -m unittest -v test_x3_b167_triad
python -B -m unittest -v test_x3_b167_triad_managed
```

The second command adds the CPU same-body comparison and four
controls per supplied build. Each build produced the same 145
observations across the baseline and one-pass controls on
`ca446c28` and `b278f85d`. The private `b278f85d` test assembly
excluded only `X3GravityWellLightTests.cs` for the unresolved
`StepGravityPlatform` (CS0103). The engine and invoked test
classes use the original code at each revision.

`RegisterTriadForSlotTests` supplies empty frames and registers
the real firing method. The test advances the shot owners in
slot order and verifies each reservation. For charged shots
the standing player and flat foreground use the
[existing timing setup](../native-triad-clock/README.md).
The ordinary node player is stationary. For the close-range
connecting-arc trial the host player is invincible to isolate
enemy contact. A positive `CanHit` mask only reports geometry
and eligibility. The tests check actual owner events through
the last debit and skip further actor updates at zero HP.
These are targeted controller comparisons. They do not measure
rendering or the complete room.
