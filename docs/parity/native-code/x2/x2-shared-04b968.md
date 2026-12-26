# X2 — Roaming Agile decision bands, turn and wait actions

Entry `$04:B968` at file offset `$023968` in the unheadered image. X2 USA, DBR=$06, binary arithmetic and M8/X8 at dispatch. D selects the type 3 ID $36 body or its indicated companion. The active dispatcher uses six word targets. Action zero checks masked player HP before any draw. For a living player, the signs and equality branches classify a 32-pixel band, the rear side, or two forward height bands. One draw chooses a column even when the entire row means turn. A common return stores the next action and zeroes its substep. The defeat timer and the later attribute and collision calls are outside the action table.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 3 ID $36 role 0 | +$02 | 1 | Even action offset in the six-word bank-four table. | `04:B910`, `04:BC37` |
| Type 3 ID $36 role 0 | +$03 | 1 | Fresh action flag in decision, wait and final pose. | `04:B968`, `04:B96C`, `04:BC39`, `04:BA48`, `04:BA4C`, `04:BA6C`, `04:BA70` |
| Type 3 ID $36 role 0 | +$05 | 2 | Body integer X in the range classifier. | `04:BD75`, `04:BD94` |
| Type 3 ID $36 role 0 | +$08 | 2 | Body integer Y, compared only for the forward half. | `04:BD87`, `04:BDA6` |
| Type 3 ID $36 role 0 | +$11 | 1 | Initial attribute restored before dispatch. | `04:B90E` |
| Type 3 ID $36 role 0 | +$33 | 1 | Wait countdown. Also the low byte of the word BIT reads for facing. | `04:BA50`, `04:BA57`, `04:BD71` |
| Type 3 ID $36 role 0 | +$34 | 1 | Bit six selects the mirrored comparison. | `04:BD71` |
| Low WRAM | $0000 | 1 | Row offset saved across the RNG call. | `04:B982`, `04:B98C` |
| Low WRAM | $09DD | 2 | Player integer X. | `04:BD7A`, `04:BD82`, `04:BD99`, `04:BDA1` |
| Low WRAM | $09E0 | 2 | Player integer Y. | `04:BD8D`, `04:BDAC` |
| Low WRAM | $09FF | 1 | Low seven bits choose between decision and final pose. | `04:B973` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `04:B95C` | `68 B9` | `04` | `04:B968` | `04:B912` | Roaming Agile action offset $00. |
| `04:B95E` | `96 B9` | `04` | `04:B996` | `04:B912` | Roaming Agile action offset $02. |
| `04:B960` | `D8 B9` | `04` | `04:B9D8` | `04:B912` | Roaming Agile action offset $04. |
| `04:B962` | `48 BA` | `04` | `04:BA48` | `04:B912` | Roaming Agile action offset $06. |
| `04:B964` | `63 BA` | `04` | `04:BA63` | `04:B912` | Roaming Agile action offset $08. |
| `04:B966` | `6C BA` | `04` | `04:BA6C` | `04:B912` | Roaming Agile action offset $0A. |
| `04:B907` | `E5 E2 08` | encoded | `08:E2E5` | `04:B906` | Gate weapons on depleted player HP. |
| `04:B971` | `2D BC` | `04` | `04:BC2D` | `04:B970` | Select animation two. |
| `04:B97D` | `37 BC` | `04` | `04:BC37` | `04:B97C` | Select action ten without spending a draw. |
| `04:B980` | `6F BD` | `04` | `04:BD6F` | `04:B97F` | Return the row byte offset in X. |
| `04:B986` | `42 CB 08` | encoded | `08:CB42` | `04:B985` | Consume one RNG step even for a forced turn. |
| `04:B994` | `37 BC` | `04` | `04:BC37` | `04:B993` | Clear its substep and return to the active dispatcher. |
| `04:BA55` | `2D BC` | `04` | `04:BC2D` | `04:BA54` | Select animation two. |
| `04:BA5E` | `37 BC` | `04` | `04:BC37` | `04:BA5D` | Select zero on expiry. |
| `04:BA61` | `32 BC` | `04` | `04:BC32` | `04:BA60` | Tail-call animation advance. |
| `04:BA64` | `BA BC 04` | encoded | `04:BCBA` | `04:BA63` | Face the current player position, treating equality as right. |
| `04:BA6A` | `37 BC` | `04` | `04:BC37` | `04:BA69` | Clear the action for the following decision. |
| `04:BA73` | `BA BC 04` | encoded | `04:BCBA` | `04:BA72` | Face the player once. |
| `04:BA79` | `2D BC` | `04` | `04:BC2D` | `04:BA78` | Install animation zero. |
| `04:BA7C` | `32 BC` | `04` | `04:BC32` | `04:BA7B` | Advance without changing action. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:CFE7` | `034FE7` | `04:B990` | 32 | 1 | 1 | 32 | Four eight-byte action rows selected by forward height, close band or rear side. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 04:B906

Existing active dispatcher before the attribute clock.

```asm
; Source    M   X   Instruction       Interpretation
04:B906   8   8   JSL $08E2E5       ; Gate weapons on depleted player HP.
04:B90A   8   8   LDA $7F8349       ; Recover the original display byte.
04:B90E   8   8   STA $11
04:B910   8   8   LDX $02           ; Read the even action offset.
04:B912   8   8   JSR ($B95C,X)     ; Call one of six local action routines before the existing clock and sweeps.
```

### 04:B968

Initialize the decision action and check player HP.

```asm
; Source    M   X   Instruction       Interpretation
04:B968   8   8   LDX $03           ; Skip the initial pose when already entered.
04:B96A   8   8   BNE $04:B973
04:B96C   8   8   INC $03           ; Mark the first visit.
04:B96E   8   8   LDA #$02
04:B970   8   8   JSR $BC2D         ; Select animation two.
04:B973   8   8   LDA $09FF
04:B976   8   8   AND #$7F          ; Ignore the player display bit.
04:B978   8   8   BNE $04:B97F      ; Nonzero HP permits a decision.
04:B97A   8   8   LDA #$0A
04:B97C   8   8   JMP $BC37         ; Select action ten without spending a draw.
```

### 04:B97F

Choose one of eight columns from the classified row.

```asm
; Source    M   X   Instruction       Interpretation
04:B97F   8   8   JSR $BD6F         ; Return the row byte offset in X.
04:B982   8   8   STX $0000         ; Save it outside direct page.
04:B985   8   8   JSL $08CB42       ; Consume one RNG step even for a forced turn.
04:B989   8   8   AND #$07          ; Limit the column to three bits.
04:B98B   8   8   CLC
04:B98C   8   8   ADC $0000         ; Add the saved row base.
04:B98F   8   8   TAX
04:B990   8   8   LDA $CFE7,X       ; Read the next even action.
04:B993   8   8   JMP $BC37         ; Clear its substep and return to the active dispatcher.
```

### 04:BC37

Shared action transition.

```asm
; Source    M   X   Instruction       Interpretation
04:BC37   8   8   STA $02           ; Store A as the next action.
04:BC39   8   8   STZ $03           ; Reset the substep.
04:BC3B   8   8   RTS
```

### 04:BD6F

Left-facing classification.

```asm
; Source    M   X   Instruction       Interpretation
04:BD6F   8   8   REP #$21          ; Widen A and clear carry.
04:BD71  16   8   BIT $33           ; Word BIT reads V from bit six of +$34.
04:BD73  16   8   BVS $04:BD94      ; V set takes the mirrored branch.
04:BD75  16   8   LDA $05
04:BD77  16   8   ADC #$0010        ; Add 16 to body X.
04:BD7A  16   8   CMP $09DD
04:BD7D  16   8   BCC $04:BDB3      ; Player strictly beyond the right edge means behind.
04:BD7F  16   8   SBC #$0020        ; Carry is set, so subtract 32 exactly.
04:BD82  16   8   CMP $09DD
04:BD85  16   8   BCC $04:BDB8      ; Player strictly right of the left edge is central.
04:BD87  16   8   LDA $08
04:BD89  16   8   CLC
04:BD8A  16   8   ADC #$FFE0        ; Add negative 32 to body Y.
04:BD8D  16   8   CMP $09E0
04:BD90  16   8   BCS $04:BDBD      ; Player at or above that threshold enters the second row.
04:BD92  16   8   BRA $04:BDC2      ; Otherwise use row zero.
```

### 04:BD94

Right-facing classification.

```asm
; Source    M   X   Instruction       Interpretation
04:BD94  16   8   LDA $05           ; Start again with carry clear.
04:BD96  16   8   ADC #$FFF0        ; Compute body X minus 16.
04:BD99  16   8   CMP $09DD
04:BD9C  16   8   BCS $04:BDB3      ; Equality at this edge counts as behind.
04:BD9E  16   8   ADC #$0020        ; Carry clear gives exactly 32.
04:BDA1  16   8   CMP $09DD
04:BDA4  16   8   BCS $04:BDB8      ; Equality at the opposite edge counts as central.
04:BDA6  16   8   LDA $08
04:BDA8  16   8   CLC
04:BDA9  16   8   ADC #$FFE0        ; Test the same Y threshold.
04:BDAC  16   8   CMP $09E0
04:BDAF  16   8   BCS $04:BDBD      ; Carry set includes equality.
04:BDB1  16   8   BRA $04:BDC2      ; Otherwise use row zero.
```

### 04:BDB3

Behind, eight turn results.

```asm
; Source    M   X   Instruction       Interpretation
04:BDB3  16   8   SEP #$20          ; Restore M8 and return the row displacement in X.
04:BDB5   8   8   LDX #$18
04:BDB7   8   8   RTS
```

### 04:BDB8

Central, two leap and six wait results.

```asm
; Source    M   X   Instruction       Interpretation
04:BDB8  16   8   SEP #$20          ; Restore M8 and return the row displacement in X.
04:BDBA   8   8   LDX #$10
04:BDBC   8   8   RTS
```

### 04:BDBD

Forward high, six leap and two wait results.

```asm
; Source    M   X   Instruction       Interpretation
04:BDBD  16   8   SEP #$20          ; Restore M8 and return the row displacement in X.
04:BDBF   8   8   LDX #$08
04:BDC1   8   8   RTS
```

### 04:BDC2

Forward low, three waits, three dashes and two leaps.

```asm
; Source    M   X   Instruction       Interpretation
04:BDC2  16   8   SEP #$20          ; Restore M8 and return the row displacement in X.
04:BDC4   8   8   LDX #$00
04:BDC6   8   8   RTS
```

### 04:BA48

Wait setup.

```asm
; Source    M   X   Instruction       Interpretation
04:BA48   8   8   LDX $03           ; Test the one-time initialization flag.
04:BA4A   8   8   BNE $04:BA57
04:BA4C   8   8   INC $03           ; Set it without spending a countdown visit.
04:BA4E   8   8   LDA #$40
04:BA50   8   8   STA $33           ; Set 64 visits.
04:BA52   8   8   LDA #$02
04:BA54   8   8   JMP $BC2D         ; Select animation two.
```

### 04:BA57

Wait countdown.

```asm
; Source    M   X   Instruction       Interpretation
04:BA57   8   8   DEC $33           ; Decrement before deciding whether to tick.
04:BA59   8   8   BNE $04:BA60      ; Continue for nonzero remaining time.
04:BA5B   8   8   LDA #$00
04:BA5D   8   8   JMP $BC37         ; Select zero on expiry.
```

### 04:BA60

Wait tick.

```asm
; Source    M   X   Instruction       Interpretation
04:BA60   8   8   JMP $BC32         ; Tail-call animation advance.
```

### 04:BA63

Turn.

```asm
; Source    M   X   Instruction       Interpretation
04:BA63   8   8   JSL $04BCBA       ; Face the current player position, treating equality as right.
04:BA67   8   8   LDA #$00
04:BA69   8   8   JMP $BC37         ; Clear the action for the following decision.
```

### 04:BA6C

Depleted player HP.

```asm
; Source    M   X   Instruction       Interpretation
04:BA6C   8   8   LDX $03           ; Test the first-visit flag.
04:BA6E   8   8   BNE $04:BA7B
04:BA70   8   8   INC $03
04:BA72   8   8   JSL $04BCBA       ; Face the player once.
04:BA76   8   8   LDA #$00
04:BA78   8   8   JMP $BC2D         ; Install animation zero.
```

### 04:BA7B

Continue the final pose.

```asm
; Source    M   X   Instruction       Interpretation
04:BA7B   8   8   JMP $BC32         ; Advance without changing action.
```

## Sources

- `docs/parity/native-code/x2/x2-fortress-boss.md`
- `docs/parity/native-code/x2/x2-boss-damage.md`
- `docs/parity/native-code/x2/x2-pool-fa37-18.md`
- `docs/parity/native-code/x2/x2-pool-f653-31.md`
- `docs/parity/native-code/x2/x2-shared-04bcd1.md`
- `docs/parity/native-code/x2/x2-service-08d865.md`
- `docs/bosses/X2.md`
- `XSharp.Bosses.X2/Module.cs`
- `tools/parity/test_x2_bank04_agile.py`

## Open questions

- Use ordinary room coordinates and define dx and dy as player integer minus Agile integer. The central band is −16 < dx ≤ 16 for either facing. Behind means dx > 16 when facing left, dx ≤ −16 when facing right. Only the remaining forward case tests dy ≤ −32. These inequalities describe the measured arena, with 16-bit wrap in the original code. The isolated test covers both orientations, X at −17,−16,−15,15,16,17, Y at −32 and −31, and all eight columns. Seeds zero through seven each return their own low byte on this first draw.
- Count the first combat scan as t0 after the arrival in test_x2_bank04_hunters. Stage 01 starts at (4048,673). Target (3888,673), HP 16 and seed zero produce wait six. t1 installs 64, t65 selects action zero without a final animation tick. With target X 32 pixels behind a left-facing body, t0 selects eight, t1 turns right and clears the action without drawing. A direct turn at exact equality faces right. Either $00 or $80 player HP selects action ten without a draw, sets the weapon interaction gate via $08:E2E5 and leaves the body ticking after one facing update.
- The X2 boss module lacks roaming Agile. Preserve the central asymmetry and the draw on a forced turn. The fortress flyer is a separate encounter. No relative frequency of the four rows in ordinary play is inferred.
