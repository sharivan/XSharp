# X2 sunset delay in the PaletteAnimation entity

The [CPU request study](../native-x2-palette-requests/README.md) verifies five placements in the project X2 USA level and the frame order. Here the managed host uses the two distinct starts and checks whether the clock selects a frame on the same visit.

| Case | First CPU | First XSharp | Last CPU | Last XSharp | Different selection times |
| --- | ---: | ---: | ---: | ---: | ---: |
| sunset_start0 | 4801 | 4801 | 16811 | 16811 | 0 / 11 |
| sunset_start4 | 4801 | 4801 | 12007 | 12007 | 0 / 7 |
| sunset_hp | 4805 | 4802 | 16815 | 16813 | 11 / 11 |
| sunset_hold | 4805 | 4805 | 16815 | 16815 | 0 / 11 |

## Count from initialization

Enter [selector $12](../native-code/x2/x2-event-12.md) at $80:F8D0 with one occupied slot and count that as visit zero. Its word delay at +4 is 4800. An eligible visit that decrements 1 to 0 returns without a copy. The following eligible visit performs the transfer and reloads 1200.

The [.NET entity](../../../XSharp/Engine/Entities/Logical/PaletteAnimation.cs) starts directly after spawn with Remaining = −4800. The [clock](../../../XSharpShared/Engine/Levels/PaletteAnimationData.cs) counts up to zero, then selects its first frame with Remaining = 1201. It holds the final frame at Remaining = 1. No subsequent managed selection is recorded through visit 18020. The native timer reaches zero and sees a negative directory word on every subsequent eligible visit in the terminal sample.

## Two independent gates

Both paused CPU runs refer to the same branch. Supply $1F2C=1 at visits 4800 and 4803 and zero HP after masking at 4801 and 4804. The HP-only managed control calls the entity on every visit. The hold control also withholds the actor pass at 4800 and 4803. Compare the first affected Remaining value.

| Visit | HP only | HP and hold | HP only selected | HP and hold selected |
| ---: | ---: | ---: | ---: | ---: |
| 4799 | -1 | -1 | 0 | 0 |
| 4800 | 0 | -1 | 0 | 0 |
| 4801 | 0 | -1 | 0 | 0 |
| 4802 | 1201 | 0 | 1 | 0 |
| 4803 | 1200 | 0 | 0 | 0 |
| 4804 | 1200 | 0 | 0 | 0 |
| 4805 | 1199 | 1201 | 0 | 1 |
| 4806 | 1198 | 1200 | 0 | 0 |

This identifies the required visit schedule for the isolated clock. A change to the engine depends on whether the actual stage controller already withholds these visits. Check the outer dispatch before adding any local gate.

The [fixture](../../../tools/parity/native_sunset_clock.py) sets the compatibility host to X2 stage 08, uses a stationary player and invokes the existing [TickPalette](../../../XSharp.Tests/PaletteAnimationEntityTests.cs) method. The frames have the measured duration, destination and length, with blank color arrays and no display device. No actual level load, complete scheduler or pixels are compared.

The columns after the case key in `managed.csv` are visit, frame, Remaining, new selection, HP gate and withheld visit. Includes all selection changes and fixed control windows. Run with the pinned X2 image, Python 3.14 and .NET 9.

```sh
python -B tools/parity/native_sunset_clock.py --compare-managed --write
python -B tools/parity/native_sunset_clock.py
```
