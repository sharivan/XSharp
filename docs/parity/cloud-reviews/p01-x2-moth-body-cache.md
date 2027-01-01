# P01 · X2 body image cache

A player can have no armor followers and still issue an image request.
The two new measurements read the managed base cache and pending
flag directly. They compare those observations with X+$A4 and X+$17
bit 7, independently of the [selected script](p01-x2-moth-body-script.md).
Older traces and unknown poses provide no new comparisons.

The Gator Capsule control has no active follower on any of 7,253
player displays. It exposed seven missing pending flags.

* Four changes from $2F:A51D to $2F:A52A kept tile 25 and a three-tick
  countdown when the slide was requested. The script cursor now
  distinguishes the two selections.
* Two accepted Buster shots selected the same firing tile again, leaving
  the flag set on three observations. The selection at $08:B76F keeps
  the previous countdown. A timer-based trial also marked three held
  poses during dash jumps and landing. The shot admission itself now
  sets the request. A changed image consumes it at $08:949C.

| Recording | Active displays | Exact cache | Exact pending | Differences |
| --- | ---: | ---: | ---: | ---: |
| Neons | 729 | 729 | 729 | 0 |
| Burner | 609 | 609 | 609 | 0 |
| Slope Jumps | 569 | 569 | 569 | 0 |
| Gator Capsule | 7,253 | 7,226 | 7,224 | 0 |

X2MothSubmissionTests checks both fields alongside the paired transfer
queues. X2BodyCacheTests uses the private Gator capture directory
selected by `XSHARP_TEST_X2_GATOR_SCENE`. Its two ladder descents
still leave 27 cache readings and 29 pending flags unavailable.
Inactive player slots are outside the table. These are component
checks and do not establish whole-scene parity.
