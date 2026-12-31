# P02 · The X3 walk on the first discarded post

The [player action study](p02-frost-actions.md) split the 5,510
unassigned clocks after the [return](p02-x3-player-tail-clock.md).
The new [action clock](../../../XSharpShared/Engine/Parity/X3PlayerActionClock.cs)
computes 3,242 for preparation, 2,096 for walking and 172 for
cleanup on display 733. The existing clocks retain 6,102 for the
charge palette, 374 for movement and 806 for animation. The player
dispatch still costs 30,096.

The exporter reads the held-charge inputs before the phase call
and samples the movement inputs **after** preparation, at the
second indexed JSR. Both JSRs belong to preparation. The walk reads
the incoming velocity before the direction and speed stores.
Underflow in the CPX sign test matters for a terrain byte above
130. The final TRB clears bits $29 even if neither of the other
two intervals is modeled.

| Display | Measured after the return clock | Newly assigned | Still measured |
|---:|---:|---:|---:|
| 722 | 9,862 | 5,510 | 4,352 |
| 730 | 6,514 | 5,510 | 1,004 |
| 732, 733, 735 | 5,510 | 5,510 | 0 |
| 744 | 5,626 | 5,626 | 0 |
| 747 | 9,862 | 5,510 | 4,352 |
| 789 | 16,738 | 3,414 | 13,324 |
| 828 | 5,032 | 172 | 4,860 |

The private export covers 2,199 preparations, 1,157 walking
actions and all 5,482 common returns. This assigns 10,273,262
clocks across the recording. Action selection, palette transitions
and transfers can differ on adjacent entries. The old export fields
remain identical through the terminal acknowledgement.

Run `test_x3_player_action_work` under `tools/parity` for the isolated
X3 USA controls. Regenerate the private complete Frost inputs as
described in the return study and run `X3TaskClockCaptureTests`.
The clock accounts for all previously unassigned sweep work from
731 through 746. On 733 the scheduler discards the post and goes
directly to 735. It still consumes exported entry states and measured
work elsewhere. This result does not advance the unassisted engine
past its difference at 734.

The next 4,352 clocks on 747 coincide with two Earth Commander
projectiles entering `04:EC0A`. The same pair appears on 722.
