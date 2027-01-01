# X3 resource selection at a saved stage start

An X3 state can already be past a dynamic tile marker. Loading the
checkpoint defaults in that case selected object group zero until a
later crossing. The US Heart Tank input needed group three for the
first 305 observations. The climb needed two for 528. Frost Shield
and Tornado Fang needed five throughout both recordings. These
8,385 incorrect object selectors were independent of X's position.

The importer binds the three selectors at $1F18 through $1F1A
together before restoring actors. It checks the game, stage, player,
stage phase, loader slots at $40 and $50, final worker at $90 and
both busy flags at $F4 and $F5. Only a complete combination listed
by the level package can replace the checkpoint choice. A retired
descriptor can retain a count byte. An unfinished load or an absent
combination leaves the package selection alone.

## Crossing a marker

At $39:C023 the original handler takes the upper parameter nibble.
At $39:C02A it takes the lower one. The CPU controls cover two
object markers in both orientations. Changing the parameter to $AB
changes the selected group to ten or eleven. $39:C030 writes only
the object selector. At $39:C033 the request is visible while slot
$40 is still free. The call to $00:B1DC installs $B1FC in that slot.
The [worker can then span several posts](p04-x3-staging-post.md).

The export records `x3ResourceRequest` from the active package.
The offline reader compares it to the native request throughout
ordinary play. It also reports `x3IdleResourceKey` when the native
loaders are idle. Neither field establishes completion of the VRAM
or palette transfers. Older exports remain readable. Their missing
observations count as unavailable, including all 482 states in the
older Heart Tank control.

| Recording | Total | Request equal | Idle key equal | Different |
| --- | ---: | ---: | ---: | ---: |
| Catfish opening | 1,355 | 1,115 | 1,115 | 0 |
| Climb to body armor | 1,364 | 1,364 | 1,352 | 0 |
| Neons to Heart Tank | 702 | 702 | 677 | 0 |
| Heart Tank | 482 | 482 | 462 | 0 |
| Tornado Fang | 2,036 | 2,036 | 2,036 | 0 |
| Frost Shield | 5,516 | 5,516 | 5,516 | 0 |

The opening has 240 observations before X is active. Another 57
observations have a live request during loading. The six unassisted
replays matched all 11,215 available requests and 11,158 idle keys.
A byte comparison of all 11,455 diagnostic records before and after
the change excluded the added request field and the missing null
capsule field in four earlier exports. All remaining bytes agreed.
That control included 13 earlier Frost Shield actor differences in
the isolated test build. This change makes no claim of full actor,
image or movie parity.

The focused C# tests passed 31/31 with X1 controls. The Python
suite passed 196/196 including marker mutations, malformed reports
and unavailable legacy fields. The private controls use the X3
capture root and the US image.
