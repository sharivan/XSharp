# Boomer Kuwanger | Grab and ceiling impact

Static review of the supplied X1 USA image, SHA-1 `449A00631208FBCC8D58209E66D0D488674B7FB1`.

## Capture

* $87:9113 and $87:9129 call $87:9131 with strict distances of 32 and 40. The horn and grab flags, $0C32 and $1F0C must be clear. The sign of the horizontal delta selects the facing check. Equality counts as right. The grounded bit of $0BD3 must be set.
* The second test succeeds on selector 23's fifth advance. $87:8F74 calls $84:9F14, which puts X in state $16. $81:8B31 selects animation $45 on the next player dispatch. At $87:8F7E the body requests $52. The host uses the engine's captured hurt pose, defers damage and suppresses independent player movement and weapon input.
* $87:8F86 and $87:8FA2 place X 32 pixels ahead of the body. These stores overwrite only the integer X word at $0BAD. The 20 timer ticks do not advance the selector. Its next marker sets the high bit of the grab latch, so the final horizontal pin and first lift occur in one update.
* At $87:8C73 an accepted hit before lift calls $84:9F79. This drops the player into fall and keeps the body's grab latch as in the source. Once the lift starts, a nonlethal hit does not cancel it. The host separately releases ownership on defeat, removal, God Mode or NoClip. Cheat cancellation clears the controller latch to prevent a later ceiling hit.

## Lift and impact

* $87:9170 checks bit 3 of $0BD3 before each upward step. $87:9198 subtracts 8 from the integer Y word only. During capture, the usual XSharp player physics are suspended. The adapter reuses the X1 terrain service with the normal player descriptor $86:A552. The offsets at descriptor +5 are (0, -1), the radii are (7, 17) and the inset is 8. $84:91F4 probes the center, left and right at Y minus 18. The solid response $84:9542 corrects the integer Y, preserving its fraction.
* Stages 07 and 09 both have a solid row at the top of this room. In a clear column with relative starting origin Y 175, the first 17 lift writes end at 39. Write 18 reaches 31 and the probe at 13 corrects the origin to 34. The next body update consumes the ceiling bit. No extra upward step is applied.
* The wall column is a distinct probe case. A rightward pin from relative X 208 puts the origin at 240, in the solid side column. The isolated terrain service reports contact on lift 1 at Y 178. The clear rightward test first completes an eight-step dash to 176, placing the pin at 208. Whether the original player dispatch permits the wall pin without lateral correction remains unverified.
* $87:917A clears the latch, stores 4 in $0BCE and calls $84:9F2A. The chest check at $84:9F45 halves the debit with upward rounding. $81:865A requests the player hurt sound $09 when entering state $0E. XSharp releases the capture before invoking the normal damage service, which owns the armor reduction, recoil, hurt sound and lethal branch. $87:9191 requests a 32-tick vertical shake via $84:A333.

## Coverage

`X1KuwangerCaptureTests` exercises the room tiles on both approaches in both packaged levels, fractional position retention, pin and lift timing, all three ceiling probes, one impact, cancellation before and during lift, and the descriptor against the supplied revision. These checks use the packaged geometry and isolated controller updates. Exact player animation, collision scheduling during the transition, mixed audio and natural rematch traversal still require a live comparison.
