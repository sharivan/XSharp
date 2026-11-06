# Wall jumps beneath a corner

The user's native XSharp recording starts wall-jump preparation beneath the underside of the Sponge stage's overhang, then loses its upward impulse. This is an acquisition error: the controller begins the kick while the head is already beneath a ceiling. Six stationary preparation updates later, ordinary ceiling collision cancels the launch speed.

The recording has 988 inputs, uses the **legacy** physics profile and carries core build identity `42e4860c-bb74-4f1b-8282-05d30ff2a28f`. Its SHA-256 is `F8A913C2294207F1C59F5229A3369A71EC898F2C8DC916D1824DEFB9911B16DA`. Strict playback against the preserved matching executable reproduces the bad starts at **412** and **790**, with the lost launch speeds at **418** and **796**. The working executable and recording were preserved before rebuilding.

## Original code and controlled experiment

In X2 USA, falling control at `$08:98FC` calls `$08:D5B5` before the wall probe `$08:D673`. Carry set skips the wall-kick request. The same ordering appears in later wall-kick control at `$08:9B43`. The clearance routine tests center, right and left at the collision definition's center Y minus half height minus **two pixels**. Thus falling or stationary vertical speed does not authorize a kick under a ceiling.

Controlled BizHawk 2.11/BSNESv115+ runs transplant the selected player coordinates/motion/controller fields into the source movie's initial stage state, then press Right+Jump. This is an experiment with explicit RAM writes, separate from the read-only continuous movie capture. At the positions preceding the bad starts, the original's headroom routine returns carry set and never reaches the wall probe or kick request. At the earlier valid frame-140 position, it reaches both and starts the normal upward kick. The two-pixel boundary is also exercised separately. Original ROM/movie files are unchanged.

`parity/walljump-corner-source.json` pins the recording, baseline traces, original instructions, experiment fields and evidence hashes. `OriginalWallContactRomTests.NativeWallKickTestsHeadroomBeforeTheSideProbe` checks the clearance-call ordering and offsets against the verified local ROM.

## Correction and verification

`Player.CanWallJump` and the input branch that starts preparation now require immediate headroom. World checks use the original three integer sample points, translated by `WORLD_OFFSET` into the engine's collision layout. Solid sprites retain their existing ceiling check. Deferred ceiling history and the sign of vertical speed cannot bypass clearance. The geometric wall-direction query remains separate because wall-slide contact also uses it.

The device-free fixture `walljump-corner-native.json` retains the two bad initial situations and three valid kicks from the native recording. The bad attempts keep falling without entering preparation; all three valid cases retain the recorded X/Y/VY over ten updates. Additional tests cover both sides with legacy/X1/X2/X3 presets and clearance at the second pixel even without ordinary adjacent-ceiling contact. This verifies the shared correction in those presets; it does not certify all original X1/X3 controller details.

For native before/after validation, the frozen PDB's Player checksum identifies source commit `6f50813`. A private rebuild of that source reproduces **all 989 observed states** of strict baseline playback exactly. Backporting only this clearance correction preserves all 51 Player field definitions, order and signatures. Private explicit same-layout import then executes all 988 inputs: observations remain identical through **411**, and the first change at **412** is continued falling instead of the false kick. The earlier valid starts at 141 and 302 remain. Once the trajectory changes, later identical inputs no longer reach the same frame-790 position; that second initial situation is checked independently by the focused fixture and original-game experiment.

The private compatibility option is confined to the diagnostic probe. Production native-demo build guards remain intact. The current branch also has additional saved descent state, so this historical recording is not raw-imported into the current layout.

At this corner-fix milestone, the complete original `Gap Jumps.bk2` run matched player motion through **1687** and camera through **2001**, with a passing 20-update save restoration from **1585**; `parity/gap-jumps-corner-headroom.json` preserves it. The subsequent [ladder-release correction](physics-ladder-release.md) extends the player-motion prefix to **2001**. RNG differs at 1 and entity correspondence remains unmapped, so whole-scene parity is still pending.
