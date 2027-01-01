# P01 X2 · Counting real admissions

[The entrance scheduler](p01-moth-ready.md) increments $09CB at
$00:8105, before it restores the suspended task. The pending transfer
preserves the incoming byte. Each READY admission increments it once.
The player inherits the increment already performed on the handoff.
Subsequent updates only increment it after a successful admission.

The synthetic port test starts at $FF and checks the wrap on the first
admission followed by all 165 successors. Paired playback, cancellation
and a start without a known entrance leave the observation unavailable.

Independent memory and input replays agree on the task byte in 918
positions of Begin with Neons and 798 of Begin with Burner. Before
the first admission $09CB stays at $B2 in both entrances. READY then
increments the task counter while the player logic byte stays at $8F.
Neons keeps $7E across displays 483 and 484 and $84 across 490 and
491. The 569 positions of Slope Jumps have no entrance owner and
remain unavailable. This control covers only the scheduler counter.
