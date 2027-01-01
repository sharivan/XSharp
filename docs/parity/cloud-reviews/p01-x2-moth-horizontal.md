# P01 X2 · Stored speed and terrain sides

The trace reads two live values from the player dispatcher. The first is
the [horizontal magnitude](p01-x2-moth-control-speed.md) used by magnetic
drain. The second is the terrain result passed to the next controller.
The independent comparison reads +$5C and the low two bits of +$2B.

| Path | Magnitudes equal | Terrain sides equal | Active without world probes |
| --- | ---: | ---: | ---: |
| Begin with Neons | 729 | 710 | 19 |
| Begin with Burner | 609 | 590 | 19 |
| Slope Jumps | 569 | 569 | 0 |

The two teleports each suppress contact tests for 19 active displays.
The comparison reports those observations as unavailable. A measured
zero remains a real result. Older traces without these observations,
players outside the ordinary X2 physics profile and undispatched slots
supply neither value.

The imported terrain result was previously lost, even for a saved right
contact. Directional tests exercise both sides, both together and support
alone with independent solid contacts. The two native bytes combine at
[$08:9436](../native-code/x2/x2-player-states.md). Actor response at +$2C
is outside this measurement.

All earlier metrics and the three CPU dispatch reports were unchanged.
Additional playbacks identified retained magnitudes requiring a separate
check after the Moth capsule celebration and against Gator's walls. These
comparisons do not certify the scenes.
