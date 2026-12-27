# When the damage decision and its signal separate

These controls compare the same inputs across isolated .NET 9 builds.
Each parent is the immediate predecessor of the child in its column.
The three shared builds bracket those pairs. A link opens the comparison
report for that build. The rightmost column counts changed managed cases
against the `62966228` recording. ROM agreement is measured separately.

| Test | Parent | Child | Baseline | Later | Windows | Changed |
| --- | --- | --- | --- | --- | --- | ---: |
| `solar_chain` | [4c9a5dc3](solar-chain-4c9a5dc3.json) | [4a500724](solar-chain-4a500724.json) | [62966228](solar-chain-62966228.json) | [cd6a24c2](solar-chain-cd6a24c2.json) | [3f93d11e](solar-chain-3f93d11e.json) | 14 |
| `x3_current_motors` | [a46fdd08](x3-current-motors-a46fdd08.json) | [02172ea5](x3-current-motors-02172ea5.json) | [62966228](x3-current-motors-62966228.json) | [cd6a24c2](x3-current-motors-cd6a24c2.json) | [3f93d11e](x3-current-motors-3f93d11e.json) | 6 |

For each test the baseline and parent rows agree. The child, later
and Windows rows also agree. All 18 [Sole Solar flight cases](../native-solar-flight/README.md)
were included with the motor controls in the three shared builds.
All 18 are unchanged. The two intermediate motor builds ran six cases each.

## X2 · Strike Chain against a seeker and its owner

The [original controls](../native-solar-chain/README.md) agree in all shared fields in 0 of 14 cases before the change
and 5 after it. The two reflection cases now agree. The other three agreements
use a supplied damage value of one. In ordinary launches the test
reads a base of four. At age 18 this kills a two-HP seeker where
the SNES leaves it with one HP.

At age 24, give the seeker one HP, its owner eight and the chain
one point of damage. Both targets are in reach. The original keeps
the tip eligible for the second contact and changes routine 6 to 8.
The later build closes after the first contact and requests a drop.
Both debit 16. Changing only damage cannot reconcile this case.

| Age | Seeker HP | Body HP | Unit control | Remaining body HP, SNES / later | Last routine, SNES / later | Differing fields |
| ---: | ---: | ---: | ---: | --- | --- | ---: |
| 18 | 2 | 8 | 0 | 8 / 8 | 8 / 6 | 5 |
| 19 | 1 | 8 | 0 | 8 / 8 | 6 / 6 | 1 |
| 24 | 0 | 8 | 0 | 7 / 4 | 8 / 8 | 1 |
| 24 | 2 | 8 | 0 | 8 / 8 | 8 / 6 | 5 |
| 24 | 1 | 8 | 0 | 7 / 8 | 8 / 6 | 6 |
| 24 | 1 | 1 | 0 | 0 / 1 | 6 / 6 | 3 |
| 18 | 2 | 8 | 1 | 8 / 8 | 8 / 8 | 0 |
| 19 | 1 | 8 | 1 | 8 / 8 | 6 / 6 | 1 |
| 24 | 0 | 8 | 1 | 7 / 7 | 8 / 8 | 0 |
| 24 | 2 | 8 | 1 | 8 / 8 | 8 / 8 | 0 |
| 24 | 1 | 8 | 1 | 7 / 8 | 8 / 6 | 6 |
| 24 | 1 | 1 | 1 | 0 / 1 | 6 / 6 | 3 |

## X3 · Frog shots against the two stage 04 motors

[Both motors](../native-x3-current-motors/README.md) show one changed visit
per launch. At zero HP `Broken` and the removal mark each change
from 1 to 0 on that visit. Both become 1 on the next visit. The new
`LethalHitFrame` check in `Breakable.cs` defers the signal until the
next simulation frame. It leaves the contact visit unchanged.
The pairs below give the visit of zero HP and the first destruction signal.

| Y | Frog X | Separation | SNES | Parent | Child | Remaining delay |
| ---: | ---: | ---: | --- | --- | --- | ---: |
| 1120 | 3887 | 25 | 42 / 43 | 44 / 44 | 44 / 45 | 2 |
| 1120 | 3888 | 25 | 41 / 42 | 43 / 43 | 43 / 44 | 2 |
| 1120 | 3889 | 25 | 40 / 41 | 42 / 42 | 42 / 43 | 2 |
| 1184 | 3887 | 25 | 57 / 58 | 59 / 59 | 59 / 60 | 2 |
| 1184 | 3888 | 24 | 57 / 58 | 58 / 58 | 58 / 59 | 1 |
| 1184 | 3889 | 23 | 57 / 58 | 58 / 58 | 58 / 59 | 1 |

## Replay

The [recorded rows and identities](measurements.json) store one copy
of each later result and hashes from all runs. Earlier rows are in
the two historical studies. No additional recording is needed to
rebuild this report. Run `python -B tools/parity/native_contact_revisions.py`
and add `--write` to refresh it. For a fresh controller test keep the
research tools and use the engine source tree of the linked revision.
Run `native_managed_replay.py --check REPORT --report FRESH` with one
of the linked JSON reports. Source sets and fixture hashes must match.
The test windows cover contact, response and recovery fields only.
