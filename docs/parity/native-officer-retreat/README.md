# X3 Bit and Byte retreat timing

The native routine uses the shared clock to move the officers. In both measured controllers the timer starts at zero on retreat. There is also a separate 32-visit period between leaving the upper boundary and releasing the native slot.

See [the listing and full defeat traces](../native-code/x3/x3-shared-05a9cb.md), [BitControl](../../../XSharp.Bosses.X3/Controllers/BitControl.cs) and [ByteControl](../../../XSharp.Bosses.X3/Controllers/ByteControl.cs).

## Aligned controls

Visit 0 includes `$05:A9B2`, after the retreat decision. Start the X3 USA stage 01 probes at `$07:92FF` or `$3C:C86E` with the room at (5888,1280), relative Y=151 for Bit or 135 for Byte. Vary the low three bits of `$09CC` at the decision, advancing once per visit. The managed fixture enters with ground 175, completes the arrival and calls `Finish(false)`. Sample at the start of the Retreat phase, then after each advance until Exit. Ground 176 is a separate one-pixel sensitivity check.

| Officer | Clock | First Y difference | Upper / Y | Release | Managed Exit / Y |
| --- | ---: | --- | ---: | ---: | ---: |
| Bit | 0 | None in overlap | 46 / -70 | 78 | 46 / -70 |
| Bit | 1 | 1 (150 vs 153) | 45 / -69 | 77 | 46 / -70 |
| Bit | 2 | 7 (157 vs 156) | 44 / -69 | 76 | 46 / -70 |
| Bit | 3 | 1 (150 vs 153) | 43 / -68 | 75 | 46 / -70 |
| Bit | 4 | 5 (156 vs 155) | 42 / -68 | 74 | 46 / -70 |
| Bit | 5 | 1 (150 vs 153) | 41 / -67 | 73 | 46 / -70 |
| Bit | 6 | 3 (155 vs 154) | 40 / -67 | 72 | 46 / -70 |
| Bit | 7 | 1 (150 vs 153) | 39 / -66 | 71 | 46 / -70 |
| Byte | 0 | 45 (-54 vs 356) | 44 / -54 | 76 | 46 / -86 |
| Byte | 1 | 1 (134 vs 137) | 43 / -53 | 75 | 46 / -86 |
| Byte | 2 | 7 (141 vs 140) | 42 / -53 | 74 | 46 / -86 |
| Byte | 3 | 1 (134 vs 137) | 41 / -52 | 73 | 46 / -86 |
| Byte | 4 | 5 (140 vs 139) | 40 / -52 | 72 | 46 / -86 |
| Byte | 5 | 1 (134 vs 137) | 39 / -51 | 71 | 46 / -86 |
| Byte | 6 | 3 (139 vs 138) | 38 / -51 | 70 | 46 / -86 |
| Byte | 7 | 1 (134 vs 137) | 37 / -50 | 69 | 46 / -86 |

## Full-path clock examples

The controlled text path reaches the Bit result on visit 352, clock phase 0. The Y samples agree through index 46. At that index BitControl enters Exit and the CPU changes the selector to 10, retaining the slot to index 78. For Byte the result is on visit 331, phase 3. At index 1 the CPU moves up and the controller moves down. Compare the first two rows before testing the boundary. In the phase 0 control Byte reaches Y=−54 at index 44. The CPU tests against −48. ByteControl tests against −64. At 45 the native Y stays at −54 while the controller moves down to 356.

The measured Exit is a controller state. Check entity removal and any outer room timer separately. Clock shifts during speaking, hitstop or loading can change which row applies. Neither comparison tests rendered output.

The [native rows](retreat.csv) give actor ID in decimal, clock phase, visit, relative Y, step or countdown, amplitude, selector and slot flag. The [managed rows](managed.csv) give the ground case, ID, visit, Y, timer and Exit flag. [Outcomes](comparison.json) record the first raw Y difference and the first difference after aligning the two starting heights.

Recheck with `python -B tools/parity/native_officer_retreat.py`. Add `--compare-managed` to measure the current sources and `--write` together with that option to replace the recorded comparison.
