# X3 — Sixteen display cells, the shared override and the separate prompt

$00:F322 (headerless file offset $007322). The stage-end loop calls $00:F322 with D zero. The other screen calls it with D=$1E58 and then adds $00:F3FF (file $0073FF). DBR=$06 and binary M8/X8 are usual. The grid always visits sixteen records in ascending address order with stride 32, regardless of activity. Initial setup depends on +1. Every visit selects an animation and calls the ordinary camera and queue service. The prompt uses the next record immediately after the grid.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $1818 | 512 | Sixteen consecutive records, excluding the prompt and the two palette actors. | `00:F326`, `00:F333`, `00:F336` |
| Cell D | +$01 | 1 | First-use state. Independent of activity +0. | `00:F33E`, `00:F342` |
| Cell D | +$05 | 2 | Integer X. | `00:F369`, `00:F36C`, `00:F36E` |
| Cell D | +$07 | 1 | Row quotient beside integer Y. | `00:F35A`, `00:F35E`, `00:F370` |
| Cell D | +$08 | 2 | Integer Y. | `00:F372`, `00:F375`, `00:F377` |
| Cell D | +$0B | 1 | Stable index, from (D minus $1818) divided by 32. | `00:F358`, `00:F387`, `00:F38F` |
| Cell D | +$11 | 1 | Normal attribute or common $38. | `00:F380`, `00:F3A2` |
| Cell D | +$16 | 1 | Sheet $55 for both grid and prompt initialization. | `00:F348`, `00:F419` |
| Cell D | +$18 | 1 | Cleared on first visit only in the caller. | `00:F344`, `00:F415` |
| Low WRAM | $1E64 | 16 | Ascending local choices. The long $7E:FFCB array is not read by this pass. | `00:F389`, `00:F395` |
| Low WRAM | $1E98 | 2 | Common selector and enable. The prompt distinguishes selector eight. | `00:F379`, `00:F382`, `00:F42D`, `00:F432`, `00:F435` |
| Low WRAM | $00E9 | 1 | Normal bucket count for zero priority offset. | `02:D68F`, `02:D694`, `02:D6A0` |
| Low WRAM | $0740 | 64 | Thirty-two pointers, shared with other users of this display bucket. | `02:D69B` |
| Low WRAM | $1A18 | 32 | Prompt record. Initialization writes Y once while X is recomputed each visit. | `00:F403`, `00:F41F`, `00:F425`, `00:F43B` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:EF04` | `22 F3 00` | encoded | `00:F322` | `00:EF03` | Grid. |
| `00:EF08` | `E4 F3` | `00` | `00:F3E4` | `00:EF07` | Two palette records. |
| `00:ED5B` | `22 F3 00` | encoded | `00:F322` | `00:ED5A` | Grid. |
| `00:ED5F` | `FF F3 00` | encoded | `00:F3FF` | `00:ED5E` | Extra prompt. |
| `00:ED63` | `E4 F3` | `00` | `00:F3E4` | `00:ED62` | Palette pair. |
| `00:F32D` | `3E F3` | `00` | `00:F33E` | `00:F32C` | One cell. |
| `00:F3A6` | `67 B9 04` | encoded | `04:B967` | `00:F3A5` | Assign. |
| `00:F3AA` | `36 D6 02` | encoded | `02:D636` | `00:F3A9` | Post. |
| `00:F40A` | `0F F4` | `00` | `00:F40F` | `00:F409` | Prompt. |
| `00:F440` | `67 B9 04` | encoded | `04:B967` | `00:F43F` | Assign. |
| `00:F448` | `36 D6 02` | encoded | `02:D636` | `00:F447` | Post. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:B709` | `033709` | `00:F369` | 4 | 1 | 1 | 4 | Column positions. |
| `06:B70D` | `03370D` | `00:F372` | 4 | 1 | 1 | 4 | Row positions. |
| `06:B711` | `033711` | `00:F39D` | 8 | 1 | 1 | 8 | Per-selector attributes. |
| `06:B719` | `033719` | `00:F399` | 128 | 1 | 1 | 128 | Sixteen groups of eight display selectors. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:EF03

Stage-end route.

```asm
; Source    M   X   Instruction       Interpretation
00:EF03   8   8   JSL $00F322       ; Dispatch the grid, then the two palette workers. No separate prompt call on this route.
00:EF07   8   8   JSR $F3E4
```

### 00:ED5A

Other screen route.

```asm
; Source    M   X   Instruction       Interpretation
00:ED5A   8   8   JSL $00F322
00:ED5E   8   8   JSL $00F3FF       ; Long prompt wrapper uses the first 32-byte record beyond the grid.
00:ED62   8   8   JSR $F3E4
```

### 00:F322

Grid traversal.

```asm
; Source    M   X   Instruction       Interpretation
00:F322   8   8   PHP               ; Preserve P and D. The index register values are not saved.
00:F323   8   8   PHD
00:F324   8   8   REP #$20
00:F326  16   8   LDA #$1818        ; First record at $1818.
00:F329  16   8   TCD
00:F32A  16   8   SEP #$30          ; Force M8/X8 before the per-slot call.
00:F32C   8   8   JSR $F33E         ; No activity test.
00:F32F   8   8   REP #$20
00:F331  16   8   TDC
00:F332  16   8   CLC
00:F333  16   8   ADC #$0020        ; Advance a 32-byte record.
00:F336  16   8   CMP #$1A18        ; Stop at $1A18, exclusive.
00:F339  16   8   BCC $00:F329
00:F33B  16   8   PLD
00:F33C  16   8   PLP               ; Recover widths and flags. High index bytes discarded by SEP cannot be recovered.
```

### 00:F33D

Grid return.

```asm
; Source    M   X   Instruction       Interpretation
00:F33D   8   8   RTL               ; RTL with B:A=$1A18, D restored, DBR unchanged. X and Y are outputs of the last display services.
```

### 00:F33E

One-time setup.

```asm
; Source    M   X   Instruction       Interpretation
00:F33E   8   8   LDA $01
00:F340   8   8   BNE $00:F379      ; A nonzero +1 retains the stored index and coordinates.
00:F342   8   8   INC $01           ; Increment the state to one.
00:F344   8   8   STZ $18
00:F346   8   8   LDA #$55
00:F348   8   8   STA $16           ; Use animation sheet $55.
00:F34A   8   8   REP #$20
00:F34C  16   8   TDC
00:F34D  16   8   SEC
00:F34E  16   8   SBC #$1818        ; Subtract the first record address from D.
00:F351  16   8   LSR A
00:F352  16   8   LSR A
00:F353  16   8   LSR A
00:F354  16   8   LSR A
00:F355  16   8   LSR A             ; Divide by 32 for an index in 0..15.
00:F356  16   8   SEP #$20
00:F358   8   8   STA $0B           ; Save the index for later visits.
00:F35A   8   8   STZ $07           ; Clear the row counter before testing the first subtraction.
00:F35C   8   8   BRA $00:F360
```

### 00:F35E

Coordinates and override.

```asm
; Source    M   X   Instruction       Interpretation
00:F35E   8   8   INC $07           ; Count one row for every successful subtraction of four.
00:F360   8   8   SEC
00:F361   8   8   SBC #$04
00:F363   8   8   BCS $00:F35E
00:F365   8   8   CLC
00:F366   8   8   ADC #$04          ; Undo the last failed subtraction to recover column 0..3.
00:F368   8   8   TAX
00:F369   8   8   LDA $B709,X       ; X coordinates 56, 104, 152 and 200.
00:F36C   8   8   STA $05
00:F36E   8   8   STZ $06
00:F370   8   8   LDX $07
00:F372   8   8   LDA $B70D,X       ; Y coordinates 35, 75, 115 and 155.
00:F375   8   8   STA $08
00:F377   8   8   STZ $09
00:F379   8   8   LDA $1E99         ; Each visit tests the global override regardless of initialization.
00:F37C   8   8   BEQ $00:F387
00:F37E   8   8   LDA #$38
00:F380   8   8   STA $11           ; Fixed attribute $38.
00:F382   8   8   LDA $1E98         ; Use the same global selector for all cells. Skip the per-cell table.
00:F385   8   8   BRA $00:F3A5
```

### 00:F387

Normal selection and common posting.

```asm
; Source    M   X   Instruction       Interpretation
00:F387   8   8   LDX $0B
00:F389   8   8   LDA $1E64,X       ; Use the local choice at $1E64 plus the stored cell index.
00:F38C   8   8   STA $0000         ; Scratch at absolute zero despite D pointing to this record.
00:F38F   8   8   LDA $0B
00:F391   8   8   ASL A
00:F392   8   8   ASL A
00:F393   8   8   ASL A
00:F394   8   8   CLC
00:F395   8   8   ADC $0000         ; Offset is eight times the cell number plus its choice.
00:F398   8   8   TAX
00:F399   8   8   LDA $B719,X       ; Each of sixteen groups offers eight selectors.
00:F39C   8   8   TAX
00:F39D   8   8   LDA $B711,X       ; Read the selected attribute.
00:F3A0   8   8   ORA #$30
00:F3A2   8   8   STA $11           ; OR $30 before storing.
00:F3A4   8   8   TXA
00:F3A5   8   8   JSL $04B967       ; Assign the animation every visit, even if unchanged.
00:F3A9   8   8   JSL $02D636       ; Test the ordinary camera range and attempt to queue the record.
00:F3AD   8   8   RTS
```

### 02:D68F

Existing normal bucket reached with zero priority offset.

```asm
; Source    M   X   Instruction       Interpretation
02:D68F   8   8   LDA $00E9
02:D692   8   8   CMP #$20
02:D694   8   8   BCS $02:D6A3      ; Skip the post at 32 entries without aborting the outer loop.
02:D696   8   8   ASL A
02:D697   8   8   TAX
02:D698   8   8   REP #$20
02:D69A  16   8   TDC
02:D69B  16   8   STA $0740,X       ; Save D at $0740 plus twice the old count.
02:D69E  16   8   SEP #$20
02:D6A0   8   8   INC $00E9         ; Increment the byte count only for an accepted post.
02:D6A3   8   8   RTL
```

### 00:F3FF

Prompt wrapper.

```asm
; Source    M   X   Instruction       Interpretation
00:F3FF   8   8   PHP
00:F400   8   8   PHD
00:F401   8   8   REP #$20
00:F403  16   8   LDA #$1A18        ; Use $1A18 alone, outside the sixteen-cell pass.
00:F406  16   8   TCD
00:F407  16   8   SEP #$30
00:F409   8   8   JSR $F40F         ; Force byte widths before the call.
00:F40C   8   8   PLD
00:F40D   8   8   PLP               ; Restore entry status and D.
```

### 00:F40E

Long prompt return.

```asm
; Source    M   X   Instruction       Interpretation
00:F40E   8   8   RTL               ; Return to the palette pair in the second screen loop.
```

### 00:F40F

Prompt positioning and selection.

```asm
; Source    M   X   Instruction       Interpretation
00:F40F   8   8   LDA $01
00:F411   8   8   BNE $00:F423      ; Only the first visit seeds sheet and vertical position.
00:F413   8   8   INC $01
00:F415   8   8   STZ $18
00:F417   8   8   LDA #$55
00:F419   8   8   STA $16
00:F41B   8   8   STZ $07
00:F41D   8   8   LDA #$C3
00:F41F   8   8   STA $08           ; Y=195.
00:F421   8   8   STZ $09
00:F423   8   8   STZ $04           ; Every visit resets the horizontal fraction.
00:F425   8   8   LDA #$4E          ; Default X=78.
00:F427   8   8   STA $05
00:F429   8   8   STZ $06
00:F42B   8   8   LDA #$0A          ; Default animation $0A.
00:F42D   8   8   LDX $1E99
00:F430   8   8   BEQ $00:F43F      ; No override keeps the default.
00:F432   8   8   LDX $1E98
00:F435   8   8   CPX #$08          ; An enabled override with selector eight also keeps the default.
00:F437   8   8   BEQ $00:F43F
00:F439   8   8   LDA #$80
00:F43B   8   8   STA $05           ; Other enabled overrides use X=128.
00:F43D   8   8   LDA #$0C          ; Alternate animation $0C.
00:F43F   8   8   JSL $04B967
00:F443   8   8   LDA #$3E          ; Set attribute $3E after animation assignment, then submit.
00:F445   8   8   STA $11
00:F447   8   8   JSL $02D636
00:F44B   8   8   RTS
```

## Sources

- `docs/parity/native-code/x3/x3-shared-00a52b.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-stage-route.md`
- `docs/parity/native-code/x2/x2-shared-00f418.md`
- `XSharp/Engine/X1IntroPassword.cs`
- `XSharpShared/Engine/Menus/X1PasswordScreen.cs`
- `XSharp/Engine/Demos/X3SmallEffectImport.cs`

## Open questions

- Regression. Compare first-use coordinates against the verified X2 $00:F418 path. Test all eight local choices at each cell with intercepted display calls, repeat a real pass after altering stored coordinates and check the common override and the separate prompt with D and status restoration.
- X1IntroPassword.EnterIntroPassword creates twelve HUD slots. X3SmallEffectImport handles a forty-record pool beginning at $1818. In this dedicated X3 screen the lower sixteen records are updated without ordinary activity gates. Treat screen ownership, explicit animation reloads and the extra prompt as separate from gameplay slot import.
- X2 and X3 agree on the observed grid geometry, with 43 identical bytes beginning at X2 $00:F434 and X3 $00:F33E. Their animation and queue call targets differ. No assumption about matching graphics, actual display ordering, camera state or the meaning of an external override follows from this comparison.
