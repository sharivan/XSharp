# X1 boss defeat effect decisions

The [defeat dispatch](../native-code/x1/x1-shared-84a76d.md) and
`Boss.AdvanceX1Explosions` disagree on **63 of 2208**
independent visits. The [differing visits](differences.csv) give the draw
count, final seed, slots and positions. Slot −1 denotes absence. The
[managed samples](managed.csv) use the scenario name followed by
`tick clock draws seed smokeSlot smokeX smokeY scatterSlot scatterX scatterY`. The [CPU trace](native.csv) adds invocation
counts at `$84:AA85` and `$84:AA63` and the stopping PC.

| Phase | Free | Smoke CPU / C# | Draws CPU / C# | Differences | First | Last |
| ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| 0 | 0 | 0 / 0 | 138 / 138 | 0 | — | — |
| 0 | 1 | 0 / 0 | 138 / 138 | 0 | — | — |
| 0 | 2 | 0 / 0 | 138 / 138 | 0 | — | — |
| 1 | 0 | 0 / 0 | 138 / 138 | 0 | — | — |
| 1 | 1 | 16 / 1 | 170 / 140 | 15 | 135 | 191 |
| 1 | 2 | 16 / 1 | 170 / 140 | 15 | 135 | 191 |
| 2 | 0 | 0 / 0 | 135 / 135 | 0 | — | — |
| 2 | 1 | 0 / 0 | 135 / 135 | 0 | — | — |
| 2 | 2 | 0 / 0 | 135 / 135 | 0 | — | — |
| 3 | 0 | 0 / 0 | 138 / 135 | 1 | 313 | 313 |
| 3 | 1 | 15 / 0 | 168 / 135 | 16 | 133 | 313 |
| 3 | 2 | 15 / 0 | 168 / 135 | 16 | 133 | 313 |

## Reproduction and limits

Use the pinned X1 image. Count from the first effect dispatch after the
initial hold. The observation window runs from 131 through 314 inclusive.
Each row supplies its own D=`$0E68`, DBR=`$86`, origin (150,70), seed
`$1234` and WRAM clock `$0B9C` equal to (tick + phase) modulo 256.
The player is at zero HP in the CPU fixture. The low slots at `$1928`
are the only free records among 31, with stride `$20`. Restore that
capacity and seed before every trial. The managed fixture aligns the
player clock, calls the private decision method and removes spawned
effects. The managed sprite sheet is synthetic.

At `$84:A66D` supply substep 16 through 192. Odd visits still call the
smoke test while the countdown alternates. When the low two clock bits
are zero, an available smoke slot costs two draws before the three
scatter draws. Substep 18 starts with the 90-visit hold at 193, then
31 changes at 283–313. The final change still tests scatter. A full
pool prevents a smoke draw but leaves the three scatter draws intact.
Substep 20 at 314 supplies the negative control. For a successful
scatter allocation, the native run stops at `$84:A46D` with a vacant
slot selected, before the bus-dependent continuation. Coordinates
refer to the requested effect. The probe says nothing about its first
rendered frame or how long it remains allocated.

Run `python -B tools/parity/native_boss_scatter.py` to regenerate the
comparison from the recorded C# samples. Add `--compare-managed` to
test the current checkout with .NET 9. The totals sum independent
trials. A full encounter would carry the seed and all active slots.
