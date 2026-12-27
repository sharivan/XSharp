# X3 Hangerter · Previous submission and the ordinary pellet

The [stage 01 comparison](../native-column-contacts/README.md) pairs
11 offsets of an ID-zero Buster pellet with 11 controller tests.
**44 of 44 visits** agree on all four compared values. Each row of
[the report](comparison.json) stores health, pending death, release and
retirement, in that order. The SNES indicators are low HP, phase 4,
`$0CCB` equal to 4 and a cleared slot. The XSharp indicators are
`Health`, `PendingDestruction`, `ReleaseRequested` and `MarkedToRemove`.

| Test | dx dy | CanHit by visit | Controller HP | Controller age | Different visits |
|---|---|---|---|---|---|
| center | 0 0 | 1 1 1 0 | 5 2 0 0 | 1 2 2 2 | none |
| right | 28 0 | 1 1 1 0 | 5 2 0 0 | 1 2 2 2 | none |
| past_right | 29 0 | 0 0 0 0 | 5 5 5 5 | 1 2 3 4 | none |
| left | -28 0 | 1 1 1 0 | 5 2 0 0 | 1 2 2 2 | none |
| past_left | -29 0 | 0 0 0 0 | 5 5 5 5 | 1 2 3 4 | none |
| top | 0 -13 | 1 1 1 0 | 5 2 0 0 | 1 2 2 2 | none |
| above | 0 -14 | 0 0 0 0 | 5 5 5 5 | 1 2 3 4 | none |
| bottom | 0 13 | 1 1 1 0 | 5 2 0 0 | 1 2 2 2 | none |
| below | 0 14 | 0 0 0 0 | 5 5 5 5 | 1 2 3 4 | none |
| corner | -28 13 | 1 1 1 0 | 5 2 0 0 | 1 2 2 2 | none |
| outside | 28 -14 | 0 0 0 0 | 5 5 5 5 | 1 2 3 4 | none |

The 48×18 receiver center is three pixels below its origin. The 8×8
pellet can touch at absolute separations 28 and 13, including the corner.
The adjacent outside offsets isolate each limit. The helper calls
`CanHit` before each of the first three hanger updates. At center
it already returns true on visit 1, but the previous submission is
absent. The pellet stays in place. Health first drops from five to two
on visit 2. A fresh pellet on 3 leaves zero HP and pending destruction.
The age stops at two. Only visit 4 publishes release and retirement.

## Controlled scope

The [controller](../../../XSharp.Enemies.X3/Enemies/Functional/Hangerter.cs)
runs through `PreThink`, `DoFrame` and `PostThink` with early player physics
enabled. The fixture brings a `NativeX3Buster` to positive damage, then
places it at the specified contact point. It replaces the first shot
before step 3 and removes the replacement before step 4. The SNES test
supplies two weapon slots with the corresponding receiver-relative
positions. Neither run simulates the flight to that position.

The ordinary hanger creates a vehicle. The managed vehicle stays queued
with placeholder frame sequences for its four model names. The study
tests the hanger's release request. It leaves actual vehicle movement,
link recovery, acquisition, player collision, draw state equivalence and
scene parity open. The idle age, visibility and pose in
[managed.csv](managed.csv) are controller observations only. Each line
contains the scenario key followed by visit, dx, dy, CanHit, health,
pending, release, removal, age, visibility and pose. The final eligibility
is zero because the projectile has been removed.

Run `python tools/parity/native_column_contacts.py` with the pinned
X3 image to recheck the native observations. Then run
`python tools/parity/native_hangerter_contact.py` for the archived
measurements or add `--compare-managed` to exercise .NET 9. The
`--write` option requires a fresh managed run.
