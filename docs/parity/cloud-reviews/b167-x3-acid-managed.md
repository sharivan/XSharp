# B167 • Acid Burst receiver and lifetime controls in XSharp

The [paired receiver tests](../../../tools/parity/test_x3_b167_acid_managed.py)
separate three questions. Can another enemy take damage on this
visit? Is a sibling still armed? When does the current object
become pending removal?

## First receiver difference

For both tested revisions, `X3AcidBurstWeapon.OnHit` sets
`Damage` to zero on a charged splash and calls `Impact` on
any other part. `Impact` also zeros damage. A surviving target
therefore spends a projectile on both sides. When that target
dies, the [CPU scan](b167-x3-acid.md) still admits the same
slot. The engine's `CanHit` already fails at the second body.
With 1 then 12 HP in order, these are the results of the
first receiver pass.

| Part | CPU HP | Engine HP | Second body's earliest available part on the host |
| --- | --- | --- | --- |
| Ordinary | 0, 3 | 0, 12 | None |
| Isolated charged splash | 0, 3 | 0, 12 | None |
| Isolated droplet | 0, 7 | 0, 12 | None |
| Charged high and low | 0, 3 | 0, 3 | Low |
| Four floor drops | 0, 7 | 0, 7 | Third |

The last two rows hide a different weapon choice. The CPU uses
the first part twice. With charged high and low, the low arc can
then finish the wounded survivor on the **next** visit. The host
has already spent both. In the reverse 12,1 order the second
part remains eligible in CPU mode $06, and again both enemies die
by the next visit only on CPU. With two full 12 HP receivers each
side leaves 3,3 HP. A single full receiver takes two 9-point hits
on successive visits.

## Ground children

The host trial invokes the ordinary projectile's real `Splash`
floor branch at a supplied contact. After 20 steps only the
parent is present. On step 21 four children appear after it,
all unarmed. The first nine child steps still produce no damage.
On the tenth step the initial hit mask is $1A. Assign bit zero
to the parent and bits 1 to 4 to the children by ascending slot.
Only children 1, 3 and 4 can hit the supplied Crablaster there.

| Initial HP | Step 10 both | Step 11 both | Step 12 CPU | Step 12 engine |
| --- | --- | --- | --- | --- |
| 12 | 7 | 2 | 0 | 0 |
| 12, 12 | 7, 7 | 2, 7 | 2, 7 | 2, 7 |
| 1, 12 | 0, 7 | 0, 2 | 0, 0 | 0, 2 |
| 12, 1 | 7, 0 | 2, 0 | 0, 0 | 2, 0 |

By step 11 the host has spent child 4 in both wounded-body
orders. The CPU still has that child on step 12. The host
shows the same remaining HP through step 13.

## Time to pending removal

Count the visit containing first contact as zero. For isolated
host trials both 1 and 12 initial HP give the same timing.

| Part and alignment | CPU mode $0A | Host `MarkedToRemove` |
| --- | ---: | ---: |
| Ordinary at first motion | +29 | +29 |
| Charged splash nine steps after birth | +1 | +30 |
| Droplet at first eligibility | +4 | +23 |

The host charged splash stays on its existing clock with zero
damage. The CPU takes a different contact route through
$01:95FC and $01:9270. The lifetime discrepancy matters
for occupied weapon slots even when neither part can hit again.

The droplet case has a separate cause. When a body connects,
$01:9453..945D continues the flight timer through $01:92B2.
Without a body, the fourth droplet hits terrain at t79 and
$01:944C selects a new impact sequence. Against one full body
drops 1, 3 and 4 instead hit on t76, t77 and t78, staying on
the same clock as drop 2. All three queue cleanup on t80.
In XSharp `Impact` selects the droplet impact sequence on
enemy contact as well as terrain. A private counterfactual
restores only the flight animation state just after the
ordinary hit callback. It leaves HP, `Damage` and the hit
state unchanged.
In that control the pending flag moves to +4. This isolates
the host clock selection in this alignment. It does not restore
penetration after a kill.

## Reproduction and limits

Use the private [Crablaster host setup](b167-x3-fang-managed.md#scope-and-reproduction)
and export `XSHARP_TEST_ROM_X3` as for the CPU experiment.
The optional build paths are `XSHARP_TEST_X3_DRILL_CA_MANAGED`
at `ca446c28` and `XSHARP_TEST_X3_DRILL_B2_MANAGED` at `b278f85d`.
The latter private test build omitted only
`X3GravityWellLightTests.cs` because `StepGravityPlatform` was
unresolved (CS0103). No changes to the weapon or enemy source
were needed. Run these commands from `tools/parity`.

```sh
python -B -m unittest -v test_x3_b167_acid
python -B -m unittest -v test_x3_b167_acid_managed
```

The second command runs a CPU clock control and, for each
available build, four tests covering 304 receiver observations.
Both builds gave the same results. The control reads the
238-byte Acid Burst command table starting at $3F:836B from
the pinned image into memory. It passes it privately on standard
input for `ReadAcidBurst`. The control emits only numeric test
results. The 57 empty weapon-frame placeholders and one empty
vapor placeholder let the host resolve frame indexes. The
weapon hitboxes are computed by code, the receiver uses the
logical Crablaster metadata and the timers use the command
reader. No art, visual judgment or device playback is involved.

The tests use `SpawnAcid` and initialize admitted parts in
order with their real slot reservations, then run weapon and
Crablaster callbacks through the isolated test host. The
standalone splash and droplet are the sole weapon at $10D8
to isolate their response. The four-drop case exercises the
real parent and four later slots. It supplies floor contact
in a blank level. Other tests supply overlapping positions.
The comparison covers collision, arming and pending removal.
It leaves input admission, global pool recycling, full terrain
and the CPU's rare behind-the-cursor case outside the host trial.
