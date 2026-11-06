# Ladder acquisition after a gap jump

The user's 845-input XSharp demo reproduced climbing through empty air on Wire Sponge. It was recorded with the `legacy` profile, source build `9a7be23b-b0d0-40dc-8686-3d6315ac6ac3`, and X2 USA ROM SHA-1 `637079014421563283CDED6AEAA0604597B2E33C`. The original BK2 and matching executable/assets were preserved privately before changing the engine. `parity/ladder-air-source.json` records its hash and validation boundaries; `ladder-air-before.csv` and `ladder-air-after.csv` retain complete observed timelines.

At movie frame 140, X is at `(5542.7109375, 311.5859375)`, still moving upward after a wall kick. His lower hitbox overlaps the ladder top at Y 320, while his anchor is above the ladder. The former Up-acquisition query accepted `TOP_LADDER` through its generic ladder flag. It then zeroed movement and allowed floor adjustment to move X eight pixels upward, to Y `303.5859375`, while entering `PRE_LADDER_CLIMB` at frame 141. The ladder controller never rechecked whether an actual ladder remained at the anchor. Mount/climb states continued without support through frame 212.

## Original-code reference

X2 USA routine `$08:C418..C43D` clears the Y offset, then tests the actor's integer position at X, X+8 and X-8, in that priority. It accepts collision type `$12` (ladder body), rather than `$13` (top), and retains the successful horizontal offset for alignment. `$08:B362..B380` checks the anchor again during ladder control and returns to the falling controller when it is empty. Top-entry and top-exit have their own transitions.

The earlier X1 disassembly was also revisited: `bank81.asm/_819FB1` contains the same three-probe body-only test. Its complete instruction sequence was confirmed against the X1 USA ROM at `$81:9FB1..9FD6` (SHA-1 `449A00631208FBCC8D58209E66D0D488674B7FB1`). The player routine `mega_man.asm/.8E2E..8E4E` separately checks center collision for loss of support and treats the top transition separately. Cross-game instruction addresses are verified per ROM revision, rather than inferred from matching labels.

`OriginalLadderRomTests` checks the exact acquisition instructions in both supplied USA ROMs. Set `XSHARP_TEST_ROM_X1` and `XSHARP_TEST_ROM_X2` to enable those source checks; they explicitly skip when their ROM is unavailable.

## Engine adaptation

`Player.TryGetLadderMountOrigin` uses the existing world placement query and only accepts a ladder-body cell at the three original probe positions. It aligns X to that placement's column, preserving the incoming X fraction for the X2 timing profile. Acquiring the ladder clears the outgoing jump/wall-kick flags while retaining the profile's existing mount timing and stored-speed rules.

`ReleaseUnsupportedLadder` rechecks the anchor while mounting or in ordinary ladder control. Missing support releases the player into falling, including when no directional key is held. Deliberate top-climb and top-descend animation states are exempt because they intentionally cross the ladder boundary. No serialized player fields or renderer/audio dependencies were added.

## Validation

- The preserved original build strictly replays the user's initial snapshot and all 845 inputs. The patched diagnostic explicitly imports the same-layout initial snapshot once, then replays inputs; it does not disable the production build-identity check or correct positions during playback.
- All recorded observations, including RNG, are identical through frame 140. The first behavior change is 141: X continues upward to Y `308.76171875` and subsequently stands on the ladder top. The unsupported mount/climb count falls from 72 to zero across all 846 states. Later Down input still enters the real ladder through the top transition.
- Device-free regressions cover the recorded bad boundary in legacy/X1/X2/X3 profiles, valid center/side acquisitions, and missing support during both mounting and ordinary ladder control. The complete suite passes 343 core tests and 35 physics tests with the local USA ROMs supplied.
- A 650-input regression of the original BizHawk `Gap Jumps.bk2` retains the previous first differences: player 635, camera 643, RNG 1. Its 20-update save replay from 506 passes. `parity/gap-jumps-ladder-anchor-regression.json` is a prefix report, not a new full-movie pass.
- A new native recording of 360 ticks reproduces the observed player/physics/RNG trace exactly twice, including held-frame and end-of-file behavior.

This resolves the reported air-climbing defect. Remaining original-movie collision differences, complete entity correspondence and RNG call scheduling are separate pending parity work.
