# X3 body chip capsule and first contact

**7 of 12 cases** differ over 14 of 36 paired visits.
The player coordinates differ on 0 visits. In the table each
pair reads SNES / XSharp. An em dash means the event was absent through t2.
The dx input is set at t0. Only the two changing cases reset it at t2.

| Case | dx input | dy | dx after t1 solids | Enter scene | Time left at t2 | First difference |
|---|---:|---:|---|---|---|---|
| inside | 27 → 27 | 11 | 27 / 27 | t2 / t1 | 8 / 9 | t1 |
| right | 40 → 40 | 11 | 40 / 40 | t2 / t1 | 8 / 9 | t1 |
| left | -40 → -40 | 11 | -40 / -40 | t2 / t1 | 8 / 9 | t1 |
| outside | 41 → 41 | 11 | 41 / 41 | — / — | 8 / 8 | — |
| outside_left | -41 → -41 | 11 | -41 / -41 | — / — | 8 / 8 | — |
| late | 41 → 40 | 11 | 41 / 41 | t2 / t2 | 8 / 8 | — |
| depart | 40 → 41 | 11 | 40 / 40 | — / t1 | 8 / 9 | t1 |
| upper | 27 → 27 | -32 | 31 / 31 | t2 / t1 | 8 / 9 | t1 |
| above | 27 → 27 | -33 | 31 / 31 | — / — | 8 / 8 | — |
| lower | 27 → 27 | 50 | 27 / 27 | t2 / t1 | 8 / 9 | t1 |
| below | 27 → 27 | 51 | 27 / 27 | — / — | 8 / 8 | — |
| column | -40 → -40 | 11 | -40 / -40 | t2 / t1 | 8 / 9 | t1 |

## How to locate the first difference

- At t0 the [capsule body](../native-code/x3/x3-capsule.md) initializes
  and returns at `$13:C0B1` without submitting. Its `+$0E` is zero.
- At t1 the scan clears only bit 7 of that byte. The solids can already
  move X. The outer check at `$13:C15E` reaches `$04:CB3C` with zero,
  bypassing the contact comparator. The tail writes `$81` at `$02:D65F`.
- At t2 the scan leaves 1, permitting the comparator to run. Acceptance
  increments `$1F4F` and posts `$9E` to `$0A7B`. The clock has advanced
  twice. A separate CPU control replacing only the previous submission
  with 1 after t0 permits acceptance on t1, while `$80` alone does not.
- In the historical XSharp build, `ArmorCapsule.OnSpawn` calls `Advance`.
  The same frame's `OnThink` skips the second call. On the next frame
  `ResolvePlayerSolids` runs before the entity computes `OuterContact`
  from the corrected player hitbox. The idle control can enter immediately
  on this result. A visit already in `WaitForCamera` keeps the idle clock
  unchanged. The pending action and the managed control owner are the local
  indicators compared here. The updates do not run player input consumption.

## Reproduction and limits

The CPU probe copies the stage 06 event stream, moves scroll X from
1055 to 1056 at Y=1824 and admits family 03 ID `$4D` from `$3C:E568`.
The first enemy sweep replaces (1328, 1936) with (1344, 1922). Use
standing X, HP 16, body equipped and no chip. The `column` case retains
the original camera coordinates. All others supply a stationary view
centering the body. Each t is one complete `$00:DCC0` sweep.

The .NET 9 test creates the real `ArmorCapsule` with the BodyChip sequence
and its ordinary ownership checks. Use an empty 14-frame sheet, the X3
profile, the equipped body, and the same relative player coordinates.
The capsule origin is (288, 114) for `column` and (128, 128) otherwise.
The camera target is supplied as (0, 16). Run Spawn and FinishSpawn at
t0 and PreThink, DoFrame and PostThink on t0, t1 and t2. Advance the
frame number before t1 and t2. The fixture records `NativeRequest`,
the control snapshot and `PlayerControlled`.

Both sides measure the actual solids and contact decision. The player
hitbox has center offset (0, −1) and half-extents (6, 14). The outer
record has offset (0, 8) and half-extents (34, 27). The two moving cases
insert or withdraw X at t2, even if already owned. Positions, inventory
and camera conditions are supplied independently of normal stage travel.
This comparison cannot establish which of these positions a live player
can reach in the first two visits. It excludes proximity activation on
the managed side, later camera convergence and delivery of the reward.

Both CSVs are headerless. The first column is the case key followed by
visit, dx, dy, phase, remaining, request, control. Phases 1 and 2 denote idle and camera wait.
Requests 1 and 2 indicate initialization and scene entry. Control is the
one-owner count with a pending request on SNES and the capsule's control
property in XSharp. Each relative position is measured after the visit.
