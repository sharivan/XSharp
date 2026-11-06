# X2 ladder release and falling initialization

Jump during ladder control requests falling without moving on that update. It preserves the vertical speed already selected by the current Up/Down input. Ordinary falling initialization clears that stored speed before gravity on the next update.

Read-only execution of X2 USA and the unchanged `Gap Jumps.bk2` observes this sequence:

| Frame | Original behavior |
| ---: | --- |
| 1687 | Continue descending at `376/256` pixels per update |
| 1688 | Down selects the same ladder speed; new Jump requests falling `$08/00`; position and stored speed are retained |
| 1689 | Enter `$08/02`, call `$BE74` to clear the ladder speed, apply gravity and move down `64/256` |

`$08:B324..B34F` clears then selects this update's ladder speed. `$08:B378..B380` tests new Jump, clears the ladder latch and requests falling via `$BA25`. It does not clear VY. On the following update `$08:98AB..98B8` initializes falling and calls `$BE74`. `parity/gap-held-ladder-release-source.json` pins the original write/control-flow evidence; `OriginalLadderRomTests` checks the relevant original instructions against the SHA-1-verified local ROM.

The X2 controller now retains the selected ladder speed on the request frame and defers its reset. The existing persistent falling-initialization flag is shared by ladder release and wall-slide exit. Ordinary air/Dash handling cannot overwrite the requested falling state in that update. Other profiles keep their previous ladder-release behavior.

The device-free `gap-held-ladder-release.json` fixture checks X/Y/VX/VY on frames 1686–1697. Earlier release fixtures cover a stationary ladder and release after Down has already been released. Existing wall-slide exit fixtures continue to exercise the shared initialization path.

The complete **4,186-input** continuous result in `parity/gap-jumps-held-ladder-release.json` matches player X/Y/VX/VY and camera position/derived motion through **2001** (**47.8%** of input frames). Both first differ on **2002**. Player health matches throughout the complete run. Native save restoration at **1688** preserves the pending reset and reproduces 20 subsequent updates of player/camera/RNG and recorded engine entities exactly. Scene-wide acceptance still requires original RNG scheduling and semantic correspondence for every entity, independently of this controller correction.
