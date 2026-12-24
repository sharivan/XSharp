# X1/09 encounter state and object group 10

Static review of X1 USA 1.0, SHA-1 `449A00631208FBCC8D58209E66D0D488674B7FB1`.
IDs, offsets and bus addresses are hexadecimal. Coordinates, group numbers
and event indices are decimal. See [the event review](x1-event-review.md).

**Actor `69` writes 2 to `$1F7D` at `$88:DBE4`.** The type 2 event `0C`
reads that state. Actor `66` independently requests group 10 earlier in
the encounter. Neither request belongs at level load.

| Condition | Source | Effect |
| --- | --- | --- |
| Actor `67`, ordinary entry | `83:E7EC`, `83:E855`, `83:EF1F` | Attempts to create `66/08`. The separate placement `66/06` takes another branch at `88:D204` and `88:D35D`. Actor `67` writes state 1 at `83:E933`. |
| Actor `66`, `+02=0C`, `+03=06`, countdown `+34` reaches zero | `88:D531`, `88:D5E8..D613` | Sets `+03=0C`, writes 10 to `$1F08` and calls `80:B087`. That job sets `$0040` and clears it at `80:B127`. |
| Actor `66`, `+03=0C`, `$0040=0` | `88:D661..D671`, `88:D808` | Advances to `+03=08`, increments `$1F42` and attempts to create `69` at (2864, 1435). A full actor pool at `82:8321` skips creation. |
| Actor `69`, ordinary entry | `88:DAD3`, `88:DB30..DBD8` | Substates `00/02/04` use countdowns `64/3C/50` and request windows `1A` and `1B`. A successful `83:F74A` allocation of effect `2A` sets bit 7 of `$1F2C`. Closing clears it at `83:F625`. |
| Actor `69`, `+02=06` | `88:DBD9..DBE8` | Waits while bit 7 is set. Once clear, selects `08`, writes 2 to `$1F7D` and clears `+0C`. No test of player X or of a successful dialogue allocation occurs here. |
| Re-entry with `$1F7D=2` | `83:E7EC..E80E`, `88:DB19..DB2F` | Actor `67` attempts `66/08` and `69` again. Actor `69` starts in `08` with countdown `2E`, bypassing the write. State 3, written at `88:D7FA`, instead makes `67` retire. |
| Event `0C`, X ≥ 2688 | `88:EBBA..EBCD` | First priority. Requests maximum camera X 3840 at `$1E60`, then retires via `82:8398` without rearming. |
| Event `0C`, X < 2688 | `88:EBCE..EBE6` | Only `$1F7D=2` and local `+01=0` increment the latch and request group 10 through `$1F08` and `80:B087`. |

## Current XSharp path

[Stage 09](../../XSharp.LevelSandbox/Assets/Levels/X1/09.xlevel) has native
rows 45 (`66/06`), 47 (`0C`) and 48 (`67/00`). Actor `69` is dynamic.
Effect `41` at row 37 temporarily selects ID `69` at `88:E422` to call
`82:827D`, then restores `41`. It does not allocate the writer.
The two `64` placements read the state at `87:ED9A`.

[LevelEntityLoader](../../XSharp/Engine/IO/LevelEntityLoader.cs) routes the
two original actors to [BaseEngine](../../XSharp/Engine/BaseEngine.cs).
`AddVile` and `AddRideArmorVile` discard the subtype. The
[two classes](../../XSharp/Engine/Entities/Enemies/Bosses/Vile) have empty
constructors. No current actor supplies this encounter state or the
`0C` controller. The package's scripted crossings drive platforms.

[Zero](../../XSharp.Enemies.X1/NPCs/Zero.cs) exposes NPC poses.
[IntroRescue](../../XSharp.Enemies.X1/Enemies/Functional/IntroRescue.cs)
uses the window controller's `FinishPrinting` signal after closing.
That timing is relevant here. The [window controller](../../XSharp/Engine/Players/X1CapsuleDialogueWindowControl.cs)
currently validates nonzero stages against [capsule messages](../../XSharp/Engine/Players/X1CapsuleHologramData.g.cs),
which exclude stage 09. A future encounter controller needs the actual
window lifetime, the state on re-entry and the independent event latch.
`BaseEngine.ObjectTile` already selects a package state while retaining
the other axes. The [exporter](../../ROMExporter/LevelWriter.cs) reserves
all six keys (10, 0, 0..5).

Run `python -B tools/parity/test_x1_09_event_writer.py` from the repository
root. The optional source checks use `XSHARP_TEST_ROM_X1` or the local X1
image. These checks establish code paths and package records. They do
not establish live timing or full encounter parity.
