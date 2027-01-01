# P01 · X2 player presentation scripts

Two one-tick dash entries draw image 55. The first uses $2F:A617 with
flags $01 and the second $2F:A61A with flags $42. The last rising entry
and first falling entry also share an image. Comparing a tile and its
remaining duration cannot distinguish these cases.

The production player now exposes a read-only selection from the $2F:A222
animation directory for the covered presentation owners. It uses the
active controller phase, gun selector, arm cursor or retained request.
The trace reports the script address, flags and script image separately
from the rendered image and duration. Reading the selection does not
advance an animation or submit a transfer.

The three new metrics in compare_movie_scene.py agreed on every active
player state. X2MothSubmissionTests checks the same fields and repeated
reads against the paired captures described in the [body upload
review](p01-x2-moth-body-uploads.md).

| Movie | Active states | Script values | Before player dispatch |
| --- | ---: | ---: | ---: |
| Neons | 729 | 2,187 | 189 |
| Burner | 609 | 1,827 | 189 |
| Slope Jumps | 569 | 1,707 | 0 |

The earlier controller, pose and order comparisons retained their scores.
Older traces and unsupported owners have no new selection. The optional
x2PlayerAnimation motion observer still requires an initialized idle
player. Its Slope Jumps check remains independent. These measurements
leave whole-scene coverage open.
