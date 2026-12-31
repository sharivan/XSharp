# B195 · The Kaiser hull follows a different color ramp in XSharp

ENG-20261229-16 and B52, X3 USA. The compiled encounter hides
the hull and all three links on visit 643, the same update that
clears BG2 in the native main-screen shadow. Before that point the
managed hull selector differs from the original BG2 row on
**268 visits**. The normal managed background selector
matches the native row throughout this visible interval.

Here `t=0` is the lethal hit on Kaiser. This compares
the [indexed map and actor planes](b195-kaiser-display.md)
at the palette source, before transfer and drawing. Each sample
uses the state after the named update. Display cadence, clipping and
occlusion need independent checks.

## Compare one input color row through both paths

The private input is the same 16-word target from `$0C:E4E8`
(file `$0664E8`) on the tile bank and the object bank. We test
indices 1–15. The transparent entry is excluded. For effects, use
the ordinary OBJ 2 input from `$0C:B0E0`. The original loader and
XSharp select the alternate row independently.

| Comparison | Visits with differences | Unequal index samples | Inclusive visits |
| --- | ---: | ---: | --- |
| BG2 against managed background | 29 | 435 | 674–702 |
| BG2 against DopplerSigmaHull | 297 | 4455 | 248–315, 318–325, 328–335, 338–521, 674–702 |
| OBJ 4 against DopplerSigma | 29 | 435 | 674–702 |
| OBJ 2 against both effect selectors | 31 | 186 | 153, 673–702 |

* The first split is at 248, palette age 94. The tile path starts
  adding green. The object path retains the blue ramp alone. Ages
  154–185 are visits 308–339. The hull differs at every tested
  entry on 26 of those visits, a total of
  390 unequal samples. Both paths reach
  white together at 316–317, 326–327 and 336–337.
* The hull and armor selectors give identical colors on all 550
  visits. The visible differences end at 521. At 522 both native
  banks have reached white. Later differences at 674–702 occur
  with the hull and links already hidden.
* The OBJ 2 comparison separates the explosion and smoke colors
  from the scene tint. Only indices 2–6 and 12 differ, on the
  selector boundaries and during the second wait. Both selectors
  agree across 154–672, including the entire burst window.

### The two waits exercise different clocks

The slot begins at 154. Its post-update phase changes at visits
216, 308, 400, 522, 642 and 674, ending at `$FF`. The caller
reads phase five one update after 642. With D=`$0D58`, it
publishes +$34=1 and writes `$11` to `$C1`. At 673 the first
30-count wait expires. The two offsets become `$8000` and the
ordinary effect row is reloaded. At 674 the palette task restores
the tile and armor baselines. At 702 the second timer has one
update left.

The compiled `DopplerSigma.OnThink` runs from a supplied count
of 642 through 673. `FinishExplosion` calls `NotifyDefeated` on
673 and starts a delay of 30. The next 29 calls to `AdvanceExit`
decrement that timer to one. `ExplodingFrameCounter` stays at 673.
`DefeatPaletteTick` therefore stays at 519. The exception in
[`HasDefeatPalette`](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp/Engine/HighwayLighting.cs#L207-L214)
still selects the alternate effects and the last +1 tint on every
sample of that delay. The original slot retires independently.
This comparison stops before the message allocation.

### Selected original instructions

Widths are in bits. Offsets use a headerless LoROM image. The
actor has DBR=`$06`. The palette task has its own stack and D=0.

```asm
; Bus       File    A  X   Instruction
$3F:E2D3  $1FE2D3  8  8   LDY #$C8          ; Select the defeat row.
$3F:E2D5  $1FE2D5  8  8   JSL $01805B       ; Copy into OBJ 2. Task not posted yet.
$3F:E219  $1FE219  8  8   LDX #$20          ; A contains the address $96F6. X selects slot $20.
$3F:E21B  $1FE21B  8  8   JSL $0081AF       ; Install the task for the following scheduler pass.
$3F:E22A  $1FE22A  8  8   LDA $0058         ; Read the phase left by the previous pass.
$3F:E22D  $1FE22D  8  8   CMP #$05          ; The worker's hide status is five.
$3F:E23D  $1FE23D  8  8   STA $34           ; Publish one in +$34 for this caller.
$05:9E04  $029E04  8  8   STA $00C1         ; A=$11. Drop BG2 from the main-screen shadow.
$05:9E10  $029E10  8  8   DEC $39           ; Count down 30 calls in substate six.
$05:9E16  $029E16  8  8   TRB $1F5D         ; Clear bit zero. A=1.
$05:9E1E  $029E1E  8 16   STX $1EA2         ; Replace both offsets with $8000 via STX here and at $9E21.
$05:9E2A  $029E2A  8 16   JSL $01804A       ; X=$00A0, Y=$001C. Reload the ordinary OBJ 2 row.
$05:9E3F  $029E3F  8  8   DEC $39           ; Count down another 30 calls before the message.
```

## Engine references and controls

[`DopplerSigmaHull`](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp.Bosses.X3/DopplerSigmaHull.cs)
reports original object palette 4. With an indexed source and no
presentation override, [the animation path](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp/Engine/Graphics/Animation.cs#L357-L358)
uses `WorldSpritePalette`. Its OBJ 4–7 branch applies the actor
tint to the hull. Testing the generic background palette alone
misses that difference. The [resource builder](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/build/StageEffectResources.targets#L574-L581)
also reads the earlier row at `$0C:E40E`. The equal inputs here
isolate the selector from that separate starting-color difference.

The compiled control uses .NET 9 Release at `ce0f310a6`.
Assembly IDs and 18 portable PDB documents are checked.
Against `8a7af9301`, 16 documents are identical.
The base boss adds a property. The relevant test setup is unchanged.
The fixture uses the actual `DopplerSigma`, `DopplerSigmaHull`,
`BossDefeatExplosion`, `BossDefeatSmoke` and engine palette
methods with the in-memory test host. It sets the opening to Kaiser
combat and supplies counts 153–642. The host setup omits unrelated
enemy rosters and precaching. No packaged sheet, game input or
Windows renderer is exercised.

The CPU control supplies the two identical color rows, ordinary
effects, main mask, transition flag and boss substate. It executes
the copy, task post, all 521 admissions of `$00:96F6`, hide,
offset reset and both waits through 702. It skips the rest of the
fight and the sound calls. The asynchronous task writes the shared
WRAM after each actor update. See the
[independent actor and palette clocks](b195-kaiser-clock.md).
No equivalent X1 or X2 Kaiser scene is inferred.

Set `XSHARP_TEST_ROM_X3` to the private USA revision and
`XSHARP_TEST_X3_KAISER_BUILD` to the trusted test output directory.
From `tools/parity` run

```sh
python -B managed_x3_sigma_exit.py --directory "$XSHARP_TEST_X3_KAISER_BUILD"
python -B -m unittest test_x3_sigma_exit_managed
```

Add `--write` to the first command to regenerate. Only counts and
instruction references leave the two controls.
