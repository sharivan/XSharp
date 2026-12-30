# P02 and P04 • X3 Catfish across the six recordings

The [CPU replay](../../../tools/parity/native_x3_catfish_replay.py) agrees
on **all 8,192 low-WRAM bytes at 11,412 transitions**, including every
transition in Frost Shield. The remaining 37 transitions in Begin have
a separate [scheduler check](../native-x3-catfish-opening/README.md).
That operation is external to the CPU comparison.

Each range starts from the preceding observation and carries state
through its last transition. The probe supplies the P1 input log,
interrupt positions and device responses described in the
[task](../native-x3-catfish-workers/README.md) and
[Frost](../native-x3-frost-schedule/README.md) reviews. The ordinary
wait PC comes from the observed interrupt frame. No later actor,
clock or position is copied back into a running probe. The result
tests execution at these boundaries. It leaves independent interrupt
prediction and the managed simulation open.

## Task and logic clocks

The three clock columns partition each range. They count changes to
$09CB and $09CC modulo 256. A held pair can include CPU work in a
previously interrupted update.

| Recording and interval | Both advance | Task only | Neither | Occupied slot rows |
| --- | ---: | ---: | ---: | ---: |
| Begin 1–37 | 0 | 36 | 1 | 10 |
| Begin 75–1,354 | 1,108 | 165 | 7 | 13,992 |
| Climbing to body armor 1–1,363 | 1,355 | 0 | 8 | 15,440 |
| Heart Tank 1–481 | 481 | 0 | 0 | 5,111 |
| Neons to Heart Tank 1–701 | 701 | 0 | 0 | 8,229 |
| Frost Shield 1–5,515 | 5,482 | 12 | 21 | 67,875 |
| Tornado Fang 1–2,035 | 2,035 | 0 | 0 | 20,766 |
| CPU total | 11,162 | 213 | 37 | 131,423 |

In Frost, the first twelve visits complete the pause return. At 734,
the first held pair follows the interrupt at $03:8DF0. The
[full schedule](../native-x3-frost-schedule/README.md) has 22
interrupts away from the ordinary wait. At 828 the scheduler has
already cleared the pending byte, admitting a fresh update.

Begin has the same distinction at 832–833. The low-WRAM observation
at 832 has $09CE=$FF and counters 179 and 110. Executing
[$00:812E](../native-code/x3/x3-boot-scheduler.md) clears the pending
byte. The measured NMI at $00:8131, X=$60, then posts fresh work.
Observation 833 has counters 180 and 111. The other seven interruptions
during live play preserve both counters. The [short test](../../../tools/parity/test_x3_catfish_replay.py)
runs 830–835 to isolate this case.

## Reconciling the historical pool totals

An occupied row is one nonzero status in a particular observation.
The census counts held records, offscreen records and repeated visits
to the same address. The six initial observations contribute 45 rows
and the external interval contributes 74. Adding those to the CPU
checks gives all 131,542 rows from the X3 table in
`docs/parity/cloud-reviews/movie-followup.md` at `999a448e`.

| First slot | CPU rows | Initial | External | All observations |
| --- | ---: | ---: | ---: | ---: |
| $0AE8 | 22,420 | 10 | 0 | 22,430 |
| $0B48 | 2,806 | 2 | 0 | 2,808 |
| $0CC8 | 0 | 0 | 0 | 0 |
| $0D18 | 19,041 | 3 | 0 | 19,044 |
| $10D8 | 8,397 | 0 | 0 | 8,397 |
| $1318 | 10,636 | 0 | 0 | 10,636 |
| $1518 | 1,350 | 0 | 0 | 1,350 |
| $1818 | 51,293 | 10 | 74 | 51,377 |
| $1D18 | 15,480 | 20 | 0 | 15,500 |

The earlier managed actor report counts bindings separately.
[Armor and charge](../native-x3-catfish-followers/README.md) show why a
known CPU record can still lack an individual managed binding.

## Reproduce

Use `XSHARP_TEST_ROM_X3`, the six private recordings in
`XSHARP_TEST_X3_CAPTURES` and the verified initial WRAM in
`XSHARP_TEST_X3_FROST_INITIAL_WRAM` for the Frost run. Run the short
accounting tests separately from the longer CPU comparisons.

```sh
PYTHONPATH=tools/parity python3 -B -m unittest test_x3_catfish_replay
python3 -B tools/parity/native_x3_catfish_replay.py all
```

To limit execution to one interval, replace `all` with `opening`,
`begin`, `climb`, `heart`, `neons`, `frost` or `tornado`.
The opening command checks the external interval's low-WRAM markers.
The optional independent vector comparison is in the
[opening tests](../native-x3-catfish-opening/README.md).
