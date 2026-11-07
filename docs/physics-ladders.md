# X2 ladder mount, movement and release

For the later user-recorded air-climbing defect, original X1/X2 acquisition routines and the common anchor validation repair, see [ladder acquisition after a gap jump](physics-ladder-anchor.md). The timing milestone below remains historical.

The complete 4,186-input `Gap Jumps.bk2` run now matches X/Y/VX/VY through frame **292**. The next stored-speed difference is the dash-stop transition on frame **293**, followed by position on **295**. The engine remains alive throughout this run, unlike the earlier baseline. This still fails exact full-movie parity. `parity/gap-jumps-ladders.json` records the result and a successful 20-update snapshot replay from mount frame 163.

The source is the same revision-pinned X2 USA ROM/movie and BizHawk 2.11/BSNESv115+ capture documented in [movie calibration](physics-movies.md). Fresh CPU/WRAM callbacks on frames 163–187 and 233–236 establish these details:

- On frame 163, `$08:B25E..B267` masks the integer X word with `FFF0`, adds eight and stores that word at player offset `$05`. The fractional byte at `$04` is untouched. X becomes the ladder's integer center plus its incoming fraction.
- Mounting `$24/01` returns without integrating movement or clearing the incoming stored VX/VY. The animation completion branch at `$08:B274..B27A` changes to ladder `$2A/00` on frame 170, still retaining those speeds.
- On frame 171, `$08:B304..B307` initializes ladder movement and walking speed. With neither Up nor Down held, `$08:B324..B326` clears VY; VX is also zero after initialization. Up begins moving immediately on frame 185, and Down and release likewise respond on their input frame.
- On frame 233, a new Jump press branches through `$08:B378..B380` to the falling transition. This update is stationary. The next update applies downward gravity and walking air speed, even though the earlier ladder approach used dash speed.

`parity/gap-ladder-mount-writes.csv`, `gap-ladder-release-writes.csv` and `gap-ladders-source.json` retain the write evidence and hashes. The native write-time PC commonly points immediately after the instruction. The original ROM, movie, memory and inputs were not changed.

`UseOriginalLadderTiming` preserves fractional X and stored mount speeds, suppresses mount displacement, restores walking air speed and pauses the Jump release transition. `LadderMovementInputLatency=0` selects immediate Up/Down control while attached; initial acquisition retains its existing timing. These options are enabled only by the X2 preset. The existing animation progress and player state encode the mount phases, so no serialized timer is added. Mount-completion and release suppression flags are consumed before completed-tick snapshots.

Device-free regressions run the real input/controller/collision code through the source mount and release sequences and compare X/Y/VX/VY. The probe marks its player alive so hitbox queries use the gameplay box rather than the dead/respawn preview box, and supplies the production eight-update mount duration. This test setup needs no rendering or audio device. The native full run separately checks the real stage, resource animations, scheduler and same-build state restoration.

Top-ladder transitions, other stage geometry and historical save-state compatibility are not certified by this milestone. Full-movie errors after frame 292 remain pending.
