# P01 X2 · Checkpoint scroll before follow

In [checkpoint setup](../native-code/x2/x2-additional-checkpoints-00.md)
$00:E5F7 and $00:E603 copy the checkpoint into the previous foreground
coordinates at $1E7A and $1E7C. This happens before the camera changes
to ordinary follow. The previous scroll is an input to the next
[placement scan](../native-code/x2/x2-event-12.md).

The two entrances imported the visible origin but kept the previous
origin from the standing player used to prepare playback. At position
zero the imported Y was 760 while the checkpoint stored 512. The
difference survived through display 190. The loader now restores the
two history words during setup while leaving the scene tasks dormant.
Ordinary follow retains its separate pulse restoration.

The comparator checks the saved pair directly. A missing pair, an
unsupported mode or a different viewport leaves this field unavailable.

| Control | States | Differences before | Differences after |
| --- | ---: | ---: | ---: |
| Begin with Neons | 918 | 191 | 0 |
| Begin with Burner | 798 | 191 | 0 |
| Slope Jumps | 569 | 0 | 0 |

The previous point remains (576, 705) through the Neons hold at 484
and (585, 689) through 491. The Gator Capsule control already matched
all 7,396 previous points. Independent traces of Stag Final Climb,
Sea Canthller, Basic Movements and Gap Jumps first diverge at 216, 249,
2006 and 2185 respectively. They start in ordinary follow and do not
exercise this checkpoint change.
