# X2 Pararoid S-38 surface probes

[CPU instructions](../native-code/x2/x2-shared-01c8b7.md) ·
[Managed source](../../../XSharp.Enemies.X2/Enemies/Functional/PararoidS38Opening.cs) ·
[Regeneration](../../../tools/parity/native_pararoid_surfaces.py)

On the [opening fixture](../../../XSharp.Tests/Fixtures/Enemies/pararoid-s38-opening.csv),
the 65816 probe already reproduces all 338 visits. These eight trials
change only two material cells during one visit. Before each substitution
the managed phase, origin and velocities agree with the existing fixture.
Across the eight substitutions, **4 phase**, **3 origin**
and **4 speed or wait** comparisons differ.

| Frame | Mask | Phase CPU / C# | X × 256 CPU / C# | Y × 256 CPU / C# | Upward speed or wait CPU / C# | Last C# probe | Calls |
| ---: | ---: | --- | --- | --- | --- | --- | ---: |
| 2417 | 0 | 4 / 4 | 753984 / 753984 | 89136 / 89136 | 976 / 976 | 2945, 343 | 1 |
| 2417 | 1 | 6 / 4 | 753984 / 753984 | 91440 / 89136 | 0 / 976 | 2945, 343 | 1 |
| 2417 | 2 | 4 / 6 | 750144 / 753984 | 89136 / 89136 | 976 / 0 | 2945, 343 | 1 |
| 2417 | 3 | 6 / 6 | 750144 / 753984 | 91440 / 89136 | 0 / 0 | 2945, 343 | 1 |
| 2475 | 0 | 6 / 6 | 772544 / 772544 | 113472 / 113472 | 0 / 0 | 3017, 448 | 1 |
| 2475 | 1 | 6 / 8 | 772544 / 772544 | 113472 / 113472 | 0 / 60 | 3017, 448 | 1 |
| 2475 | 2 | 8 / 6 | 772544 / 772544 | 113472 / 113472 | 60 / 0 | 3017, 448 | 1 |
| 2475 | 3 | 8 / 8 | 772544 / 772544 | 113472 / 113472 | 60 / 60 | 3017, 448 | 1 |

## Reproduction and limits

- Use the stage-one opening, player X 2890 and camera X 2816. The CPU
  performs the preparatory pass on 2197. The managed run begins on
  2198 with a flat support predicate Y ≥ 448. The managed enum is
  multiplied by two and the vertical sign is inverted for comparison.
- On 2417 bit 0 selects a solid at X 2928–2943, bit 1 at X 2944–2959,
  both Y 336–351. The native left and right contacts have different
  consequences. Bit 0 ends ascent. Bit 1 also displaces the body to
  the left, so phase agreement alone can miss a position error.
- On 2475 use X 3008–3023 and 3024–3039, both Y 448–463.
  `$08:CD5E` leaves the last offset pair (+13,+5) at `+$29..2A` on the
  apex visit 2438. The floor lookup via `$01:C8F5` and `$08:CB5C`
  uses (3030,448), thirteen pixels to the right of the centered probe.
  Only the right tile admits phase 8 and arms the 60-visit wait.
- Reuse the unmodified terrain as a control. The artificial cells
  isolate which contact decides each transition. They do not establish
  that the different outcomes occur in normal play or in X1/X3.

[Case data](comparison.json) stores the native phase and origin, then
flags, upward velocity and the offset pair packed as a word for 2417,
or query X, query Y and wait for 2475. The [managed rows](managed.csv)
contain case, frame, phase, X, Y, call count, last sampled X and Y, wait,
VX and downward VY. Origins and velocities use 1/256 pixel units.
The case data omits the frame from the managed array.

Run `python -B tools/parity/native_pararoid_surfaces.py` with X2 configured.
Use `--compare-managed` to rebuild the measured C# side in a temporary
project. Add `--write` only when accepting an updated comparison.
