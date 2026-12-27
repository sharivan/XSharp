# X3 boss admission at the eight Doppler III pads

The two sides disagree on **8 of 8 selected rematches** and
**0 of 8 ordinary placements**. Each pair of results reads
SNES / XSharp. On SNES, Yes means the surviving candidate entered setup.
In XSharp, Yes means the loader constructed the expected boss at that origin
and assigned it to the engine. Neither value means combat has started.

| Pad | Boss | Original stage | Restart | Selector | Original | Stage 12 |
|---:|---|---:|---:|---|---|---|
| 1 | Blast Hornet (`$53`) | 1 | 3 | `$04` | Yes / Yes | Yes / No |
| 2 | Blizzard Buffalo (`$52`) | 2 | 4 | `$05` | Yes / Yes | Yes / No |
| 3 | Toxic Seahorse (`$57`) | 4 | 6 | `$07` | Yes / Yes | Yes / No |
| 4 | Neon Tiger (`$56`) | 8 | 6 | `$0B` | Yes / Yes | Yes / No |
| 5 | Volt Catfish (`$58`) | 5 | 5 | `$08` | Yes / Yes | Yes / No |
| 6 | Gravity Beetle (`$59`) | 3 | 6 | `$06` | Yes / Yes | Yes / No |
| 7 | Tunnel Rhino (`$55`) | 7 | 8 | `$0A` | Yes / Yes | Yes / No |
| 8 | Crush Crawfish (`$54`) | 6 | 6 | `$09` | Yes / Yes | Yes / No |

## Native decision

The ordinary controls supply the real placement, ownership clear, camera
centered on the marker and a living player. One enemy pass must request
player action `$9E` without starting the rematch load. The rematch controls
use the [eight pad decisions](../native-code/x3/x3-additional-checkpoints-12.md)
and initial room scans. The player has actions `$22`, `$1E` and then
`$00` on three supplied visits. The matching actor remains in place, then
advances to phase 2 and requests the `$00:B1FC` job. Command calls are
captured without playback. Controller input and video time are outside
these controls.

At checkpoint 6, four placements share (2944,1152). Only one remains
after the first busy scan. The [dispatch study](../native-code/x3/x3-shared-00fca6.md)
also follows the full short reload in a separate CPU test. Selector `$09`
takes record `$0D98`, ID `$54`, and leaves 64 bytes of earlier staging
history in the final transfer window.

## Managed boundary

Both actor modules are registered in a fresh .NET 9 test engine for each
trial. The synthetic package contains one `original_object` and the
matching native placement. Each stage 12 trial includes the corresponding
type 0 pad record. The native script checks these fields against exported
package metadata. It does not load the full levels. The fixture assigns
both the loader and `CurrentStage`, enables enemies, marks resource setup
complete for the three relevant classes and runs the original
`LevelEntityLoader.Prepare` actions. It requires an X3 camera controller
and a positive `StageObjectEnabled` check.

For a missing boss, the test checks that the registry handled the ID
(`TryCreate` returns true) but supplied null. `AddObjectEvent` must also
return null. The stage 12 exclusion is explicit in `X3BossesModule`.
The current-boss field in `CreateBoss` is singular, so loading every
co-located candidate together would not reproduce selection. These
trials do not test an independent scripted entrance after construction,
asset loading, the fight controller or the timing of a complete stage.

The original comparison used the research fixture linked to existing
test and engine assemblies. Both CSV files are headerless. Columns are
case, trial (0 ordinary or 1 rematch), pad, stage, marker index, actor ID,
subtype, X, Y, flags and the boolean result as 0 or 1. Each stage trial
starts independently.
