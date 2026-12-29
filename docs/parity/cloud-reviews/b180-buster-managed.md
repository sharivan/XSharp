# R32 / B180 · The firing profile at the first accepted hit

At b278f85d, changing only `PlayerBuster` reproduces the reported
two-point intermediate hit. With a matching X2 or X3 buster each
of the 16 vulnerable bosses loses **one HP**, as in the
[CPU checks](b180-buster-contact.md). With Custom, X1, X1Strict
or the other game's buster, each loses **two HP**. A second Hit with
the same weapon removes zero more. No reported run identified its
active buster profile.

## Controls

The [compiled observer](../../../tools/parity/managed_x23_buster_contact.py)
runs 342 controlled overlaps. The two host games are selected through
the stage 00 package metadata. PlayerProfile starts at the host's
native bundle. Enable original slots and the post-player weapon pass.
Create a fresh fixture, give the receiver 24 HP and set its vulnerable
state for each case. For the bosses, supply the body phase and damage
row where required. Sole Solar and Crablaster use their fixture spawn.
Use a centered overlap with CanHit true. Then call Weapon.Hit and
retry with the same object.

The table gives losses in pellet, intermediate, full order. Each
row covers eight bosses in each game plus the two common enemies.

| PlayerProfile | PlayerBuster | X2 bosses | X3 bosses | X2 Sole Solar | X3 Crablaster |
|---|---|---|---|---|---|
| Host | X2 | 1/1/2 | 1/2/3 | 3/5/8 | 3/5/8 |
| Host | X3 | 1/2/3 | 1/1/2 | 3/5/8 | 3/5/9 |
| Host | Custom | 1/2/3 | 1/2/3 | 2/4/6 | 2/4/6 |
| Host | X1 | 1/2/3 | 1/2/3 | 1/2/4 | 1/2/4 |
| Host | X1Strict | 1/2/3 | 1/2/3 | 1/2/4 | 1/2/4 |
| X1Strict | X1Strict | 1/2/3 | 1/2/3 | 1/2/4 | 1/2/4 |

The 18 additional matching dash pellets use column $06. Adult Morph
Moth and all eight X3 bosses lose 1. The other seven X2 bosses lose 2.
Both common enemies lose 5.

The two controller clocks are checked inside Advance through their
weapon callbacks. Wire Sponge spends the first tick and leaves
HitTime at 59. Neon Tiger leaves Invulnerability at 60. The controller
and entity HP agree in both cases, including the two-point intermediate
hit. For the remaining bosses the control stops after the hit and
same-shot retry, before any later response handling.

## First differing value

* BaseEngine.ShootSemiCharged selects X2StoredBuster for X2,
  NativeX3Buster for X3 and BusterSemiCharged for Custom and X1.
  All present index $01. The two native profiles both supply 5 as
  outgoing damage. UsesOriginalWeaponDamage is false for Custom.
* Boss.OnTakeDamage assigns 2 to SemiCharged and 3 to Charged.
  Enemy.OnTakeDamage then calls the virtual GetWeaponDamage.
  A matching native weapon reaches the boss row, replacing those
  values with 1 and 2. A nonmatching weapon keeps 2 and 3.
* For example, with an X3 player in X3, changing the buster from X3
  to X2 leaves the intermediate index $01 and outgoing value 5.
  Neon Tiger's Column now rejects the game tag. A separate call to
  ResolvePersistentWeaponDamage returns 5 instead of 1. The actual
  Hit path takes 2 instead of 1 after the Boss assignment. In both
  runs weapon Damage becomes zero and the next Hit does nothing.

These are controlled weapon and actor calls. The tests do not
identify a launch configuration, reproduce player input or run a
whole level. Full charges wait for positive damage. X3 intermediate
shots wait for their own first box, excluding the previous record's
box on the birth visit.

## Reproduction and revision

Set XSHARP_TEST_CLOCK_BUILD to a matching .NET 9 test output with
portable symbols, then run
`python tools/parity/test_x23_buster_managed.py --managed`.
The [test](../../../tools/parity/test_x23_buster_managed.py) checks
the receiver and weapon at both Hit calls. The harness verifies
75 source documents, the assembly and symbol pairs, and the local
X2/X3 stage 00 package identities. It runs with muted test doubles.

The executed build was b278f85d130287be3f85d863e2b8356148211937
with the unrelated X3GravityWellLightTests.cs omitted. Comparing
the same 75 source paths at 65460105a9b3dfa1a5ca94fec32d7fe44c241251
shows three changes. BaseEngine moves precache method lookup,
EntityFactory separates optional allocation and the test fixture
removes a Morgun setup. The buster, damage dispatch and 16 boss
sources are unchanged. The latter revision is a source comparison.
