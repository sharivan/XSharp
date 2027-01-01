# P04 X3 fixed sprite inputs

The managed camera check now supplies eight bytes per submitted
fixed object. Integer X and Y, the dispatch byte, attributes, sheet
and image including the pending bit come from the stage after the
actor pass. The test compares all eight bytes before replacing the
observed data. The CX4 workload uses the vertical word, flips and
sheet cell. The event also identifies the submitted call. Horizontal
position and the other attribute bits provide additional checks.

| Scene | Fixed records | Alternate X | Set pending bits |
| --- | ---: | ---: | ---: |
| Heart Tank | 1,443 | 0 | 729 |
| Neons | 2,103 | 134 | 585 |
| Climb | 4,065 | 63 | 1,065 |
| Total | 7,611 | 197 | 2,379 |

With the fixed inputs cleared, all three routes first failed on the
low byte of X at $09DD on input 1. The managed submissions match
60,888 bytes. The 197 alternate entries use $33 while the ordinary
selection uses $00. The player uses the transfer cache and attachment
direction. Each follower contributes its own prepared pose and sheet.
The comparison covers these equipped X assemblies. A later rewrite
such as a sustained drill can produce a different submitted image
from the transfer cache and requires separate handling.

Run X3CameraSequenceTests with the existing camera and dialogue
exports. The actor timing interval, ordinary sprite inputs and other
transfer producers remain external to this check.
