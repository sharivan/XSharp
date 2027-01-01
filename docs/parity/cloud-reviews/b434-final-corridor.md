# B434. X3 final corridor

At the end of the climb, stage $0D places effect $30/04 at
(1920,1728). It becomes eligible through camera placement 19.
The previous packaged route still accepted user input at X=2306,
after the floor and normal background had returned. Requiring
the input lock there failed with original slots both on and off.

## Native boundaries

The X3 USA checks use the private image, the foreground setup and
grant schedule of [the intervention test](../../../tools/parity/test_x3_final_intervention.py).
The first effect visit is zero. Camera admission precedes the signed
comparison at $03:C142. X=2031 leaves the marker active. X=2032
requests $E6 with target 2779, allocates ordinary enemy $64 and
releases the effect. The player request survives a full enemy pool.
Freeing an enemy record a visit later does not retry the marker.

The body at $3F:ECA2 waits for the player and the message worker.
The last shared action publishes the fixed $0CC8 record using
$1FB2 bit 6. Saber ownership is independent. The fixed record
runs before the player, while the body runs after the player.

| Native observation | Zero available | Zero unavailable |
| --- | ---: | ---: |
| First two message requests | 511, 990 | 511, 990 |
| Intervention published | 1344 | 1344 |
| Command before the audio port | $31 | $22 |
| Last message | $00 at 1528 | $01 at 1567 |
| First call to $03:B867 | 2783 | 2618 |
| Window reaches full size, relative | 71 | 69 |
| Positive stage signal, relative | 311 | 309 |
| Negative stage signal, relative | 355 | 353 |

The branch with Zero submits the saber for 24 visits, then
walks X back toward 2672 while Zero beams out. In the other
branch the doctor's rectangle meets $64 on the eighth moving
visit of action 32. The two actors then track together. The
[projection](../../../tools/parity/test_x3_corridor_projection.py)
covers each body and intervention visit before the window,
including motion, subpixels of the fixed record and animation
cells. It omits the partner's speaking cell during dialogue.
The C# control comparison supplies the measured stance and
text-worker signals. It checks 2,782 and 2,617 visits by digest.
[The final window](../../../tools/parity/test_x3_last_window.py)
adds 356 and 354 visits through the return at $00:9D72.

## Packaged stage

The optional banks use the user's local X3 resource set 4,
the existing Zero banks and the scene's own message programs.
The stage uses the shared approach, dialogue, explosion, object
queues and SNES window passes. The first two columns of the
window are inclusive. The bottom scanline is excluded. Fixed
addition of 15 affects BG1, BG2 and the high OBJ palettes.

The packaged climb starts its clock at event $20. X walks
from X=2031 to X=2033 on visit 1240. The subsequent forced
approach ignores opposite direction, jump and fire input.
The two initial stationary visits move the foreground release
to 1427. Both routes reach the final viewport (2560,1536),
hold it until the exit and submit their own message and cue.
The tests sample actual render passes, check pose and queue
records, and apply the color math to known pixels. Missing
optional art leaves the player free. A canceled flight restores
the previous bounds, contact flags, visibility and player position.
A lethal hit cancels a pending exit.

The negative signal clears the current level once. The existing
60-step fade calls back on update 61. A campaign host may consume
`X3FinalStageCompleted`. Without a listener, an authored
`StageSelectionLevelId` takes priority. A custom campaign with
neither uses its ordinary teleport handler. The isolated stage
starts stage $0D at checkpoint zero. The ending and credits beyond
the signal remain a host responsibility.

This is control and packaged-stage coverage. The CPU starts X
at an integer coordinate, while the packaged climb carries its
own subpixels. The former 207 and 271 updates until the body resumed came from
using capsule geometry and reading the new printing flag too soon.
The $03:AFBA upper window is centered at (128, 48) with half extents
96 and 32. On the approach stop and Zero's landing, queued object
transfers at $1F38 delay the font request by one pass. The window
runs after the body even when it has no fixed small-effect address.

With advance held, the packaged stage and CPU agree on these relative
actor passes, starting at zero on each window request.

| Message | First text pass | Printing clears | Window removed |
| --- | ---: | ---: | ---: |
| $50 | 100 | 200 | 201 |
| $18 | 99 | 263 | 264 |
| Zero | 100 | 732 | 733 |
| Doppler | 99 | 808 | 809 |

The stage checks both slot modes and both saber ownership values for
each route. The first two body transitions occur on removal. Timing
with intermittent button presses, full movie duration, graphics device
output and PCM playback remain unverified.

## Reproduction

Run from `tools/parity` with the private X3 USA path configured.

```sh
python -B test_x3_final_intervention.py -v
python -B test_x3_final_intervention.py --complete
python -B test_x3_last_window.py --complete -v
python -B test_x3_corridor_projection.py -v
```

Build the optional local resources and select
`DopplerCorridorControlTests`, `DopplerCorridorStageTests`
and `DopplerSigmaStageTests` in the Release test assembly.
The stage fixture uses memory textures and muted sound channels.
