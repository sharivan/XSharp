# B167 • Spinning Blade retention in XSharp

The [host control](../../../tools/parity/test_x3_b167_blade_managed.py)
and [CPU walk](b167-x3-blade.md) agree on first ordinary HP debits.
They disagree on which blades are still available after a kill.
For a charged hit on a surviving target they already disagree
**within the first receiver pass**.

## Ordinary pair

The first two bodies start at the same position with the prescribed
HP in visit order. The control verifies the lower and upper shots
at $10D8 and $1118 and lets each body run its own weapon check.
The table uses the visit of first contact as zero.

| Initial HP | After 0, both | Available on CPU before the next scan | After 1, CPU | After 1, host |
| --- | --- | --- | --- | --- |
| 12, 12 | 3, 3 | Neither | 3, 3 | 3, 3 |
| 1, 12 | 0, 3 | $1118 in mode $02 | 0, 0 | 0, 3 |
| 12, 1 | 3, 0 | $1118 in mode $0A | 0, 0 | 3, 0 |

In the engine, `X3SpinningBladeWeapon.OnHit` sets damage to zero
and calls `Kill` for each ordinary blade regardless of lethality.
The second receiver always sees only $1118. In the 1,12 order
the CPU actually debits both bodies with $10D8. In the other
order, a pending slot can still hit once on the CPU because its
last response was lethal. Both host objects are already marked
for removal.

With one Crablaster at 12 HP, both sides agree. The first contact
leaves 3, then the different, surviving blade takes the last 3.
The initial weapon predicate sees two eligible blades. At the
next actor update only the second is eligible.

## Charged disc

The original disc, hub and cable addresses are checked. The two
links stay damage-disabled. The first body can see only the disc.
For row 2 the effective debit is 30 in the test. The raw weapon
property reads 50. A controlled 31-HP Crablaster isolates survival
with a fixed receiver class, matching the
[CPU control](b167-x3-blade.md#charged-disc-hub-and-cable) on the
same adjusted HP. A regular Crablaster starts at 12.

| Initial HP | After 0, CPU | After 0, host | After 1, CPU | After 1, host |
| --- | --- | --- | --- | --- |
| 12, 12 | 0, 0 | 0, 0 | 0, 0 | 0, 0 |
| 31, 12 | 1, 12 | 1, 0 | 1, 12 | 0, 0 |
| 12, 31 | 0, 1 | 0, 1 | 0, 1 | 0, 0 |

A charged `OnHit` returns immediately without suppressing
another hit. `CanHit` tests damage and overlap. With a 31-HP first
body the disc therefore admits the second on the same visit. At
the end of each visit the engine still reports an attached disc,
zero positional change and no pending link removal. On the CPU
the first survivor gates the disc and the late walker releases it.
Reversing the bodies moves the HP discrepancy to the next visit,
but the CPU already releases both links on the first one.
The 12,12 case is the control for two kills and continued attachment.

## Reproduction

Both `ca446c28` and `b278f85d` reproduce the results across 32
observations per build. The private `b278f85d` test project excluded
only `X3GravityWellLightTests.cs` because `StepGravityPlatform`
was unresolved (CS0103). The engine and selected test host used
their original source from that revision.

Use the Crablaster assembly setup and private paths from
[the managed Fang experiment](b167-x3-fang-managed.md#scope-and-reproduction).
The fixture uses `PrepareCrablasterHost` and the engine's
`FireSpinningBlade`. As in the existing departure test it registers
the blade and initializes 74 logical frames, here as empty one-pixel
entries. `AdvanceDepartureParts` runs five ordinary or 21 charged
updates before the contact window. It advances the two shot objects
before the next ordinary enemy visit, or the disc and its links
after each charged enemy visit.

The comparison aligns first overlaps. It drives a stationary
host player, moves that player away from ordinary enemy contact
and supplies the receiver order. It does not model other actors,
sound, screen presentation, stage traversal or partitions. Only
the weapon slots are allocated at verified original addresses.

```sh
cd tools/parity
python -B -m unittest -v test_x3_b167_blade_managed.BladeCA
python -B -m unittest -v test_x3_b167_blade_managed.BladeB2
```
