# P01 · Pending X2 commands and the two Strike Chain visits

The general scene comparison still reads only the current WRAM lists.
The supplemental CPU report now checks two additional cases. Four
new tests first failed, then passed with the existing eight.

On Slope Jumps 39, 389 and 467 the same Strike Chain slot is submitted
twice. Both reads see the final pose and coordinates. The supplemental
test requires an empty prior slot, a matching launch record in the
validated command and final RAM, and both pointers in the active queue.
Every occurrence must lie on the same side of its peer. Other repeated
addresses and straddled peers remain unresolved.

On Neons 491 there is no command. The command issued on 490 is still
pending. The task trace records the Cx4 return, an NMI inside $817E
and the acknowledgement at $812B before the next admitted post. All
actor bytes, the camera and the logic byte remain unchanged from
submission through the held input. This evidence requires the paired
task observation supplied with `--tasks`. Seven pairs are still unknown
without it. The split command on 484 belongs to 484.

| Run | Direct pairs | Additional CPU pairs | Of which pending | Of which repeated | Different | Unresolved |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| Neons | 3,480 | 1,537 | 7 | 0 | 0 | 0 |
| Burner | 2,593 | 809 | 0 | 0 | 0 | 0 |
| Slope Jumps | 2,391 | 718 | 0 | 3 | 0 | 0 |

The totals count comparisons of relative order. They do not certify
the number of managed draws, the image or the complete scene.
