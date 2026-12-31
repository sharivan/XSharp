# P01 · Independent interrupt windows for Neons and Burner

[Observer and validation](../../../tools/parity/x2_moth_interrupt_reference.py) ·
[CPU counter](../../../XSharp.Tests/BsnesCx4ClockTests.cs)

Both embedded starts reach cycles 2,397,518,028 through 2,404,665,348
over displays 474–493. Repeating each observation with the hook attached
on 468 instead of 474 changes the observer-relative instruction counts
and the first previous PC. The ordered events, times, beam positions
and all other recorded fields in the common interval agree.

| Entry | WRAM samples | Events in 474–493 | Player updates | NMI and RTI pairs |
|---|---:|---:|---:|---:|
| Begin with Neons | 918 | 2,631 | 18 | 20 |
| Begin with Burner | 798 | 2,561 | 20 | 20 |

On 484 and 491 Neons resumes an interrupted task. Burner admits another
player update on each display. The Python control still checks the 70
task arrivals, stack and return sites for Neons. The managed check
derives vertical and horizontal positions from each master clock. Both
check SHA-256 over the ordered ASCII fields frame, event, cycles, h, v,
joined by commas and terminated by LF on every record. A changed event,
reordered pair, missing observation or changed coordinate fails.

The original 29 December comparison reported 2,833 callbacks. The
corresponding CSV is unavailable. Applying its count to the currently
versioned observer failed. Neither new run reproduces that count. Keep
`XSHARP_TEST_X2_INTERRUPT` for the historical CSV. Its 2,833-row test
remains separate. Substituting a modern file still fails that control.

## Reproduce

Use the approved X2 USA image, firmware, 2.11 executable and full
recording directory. The standard launcher uses a separate muted
instance at normal speed. Choose four new private directories. Omit
the source arguments and capture switch to check existing runs.

```sh
capture_moth_window() {
    python -B tools/parity/x2_moth_interrupt_reference.py "$@" --capture \
      --emulator "$EMUHAWK" --movies "$XSHARP_TEST_MOVIES" \
      --rom "$XSHARP_TEST_ROM_X2" --cx4 "$XSHARP_TEST_CX4"
}
capture_moth_window "$PRIVATE/neons"
capture_moth_window "$PRIVATE/neons-wide" --wide
capture_moth_window "$PRIVATE/burner" --burner
capture_moth_window "$PRIVATE/burner-wide" --burner --wide
export XSHARP_TEST_X2_NEONS_SCHEDULER="$PRIVATE/neons/scheduler.csv"
export XSHARP_TEST_X2_BURNER_SCHEDULER="$PRIVATE/burner/scheduler.csv"
export XSHARP_MUTE_AUDIO=1 XSHARP_TEST_AUDIO_DEVICE=0
dotnet test XSharp.Tests/XSharp.Tests.csproj -c Release --filter BsnesCx4ClockTests
```

The wider runs cover 468–499. Every run reported one Waterbox hash
warning on the imported start and two X11 BadMatch warnings. Keep
those diagnostics with the receipt. The low WRAM comparison matched
the recorded reference on every input. This test has no RGB or PCM
claim.
