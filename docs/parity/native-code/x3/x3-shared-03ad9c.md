# X3 — Intro rescue, the two ground checks and the return from Zero to X

$03:AD9C (headerless file offset $01AD9C). With type one retained in the fixed record, mode four continues beyond the hanger poll. Hangerter releases at t1351. Its owner advances the suspended record at t1352, and t1353 requests player movement. The actor lands at t1380. Player step eight first appears after the fixed pass at t1407. The next pass accepts it. Only t1409 exchanges the integer coordinates and clears the two character bytes. After the text wait and ascent, t1788 restores HP and t1789 consumes the release request. These are controlled CPU visits from the approach in test_x3_intro_return.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Fixed D=$0CC8 | +$02 | 1 | Even action index. The adjacent +$03 remains four through retirement. | `03:AD0F`, `03:ADB4`, `03:ADCB`, `03:AE44`, `03:AE73`, `03:AE95` |
| Fixed D=$0CC8 | +$05 | 2 | Integer X exchanged with the player. | `03:ADD8`, `03:ADDA` |
| Fixed D=$0CC8 | +$08 | 2 | Integer Y exchanged after both contact gates pass. | `03:ADE2`, `03:ADE4` |
| Fixed D=$0CC8 | +$0F | 1 | Marker. The wait tests nonzero, the departure tests the sign. | `03:AE67`, `03:AE85` |
| Fixed D=$0CC8 | +$11 | 1 | Palette field and facing bit. Word read at $AE1A masks away the high byte. | `03:AE1A`, `03:AE35` |
| Fixed D=$0CC8 | +$1C | 2 | Velocity subtracted from the vertical coordinate during departure. | `03:AE9E` |
| Fixed D=$0CC8 | +$2B | 1 | Fixed actor floor mask. Distinct from $0A03. | `03:ADAA` |
| Fixed D=$0CC8 | +$43 | 1 | Next animation selector during the wait. | `03:AE50`, `03:AE77` |
| Player $09D8 | +$03 | 1 | Step checked only after player floor bit 2. | `03:AEE9` |
| Player $09D8 | +$05 | 2 | Integer X. The byte immediately below survives. | `03:ADD5`, `03:ADDC` |
| Player $09D8 | +$08 | 2 | Integer Y. The byte immediately below survives. | `03:ADDF`, `03:ADE6` |
| Player $09D8 | +$11 | 1 | Facing bit 6, set on readiness and cleared during exchange. | `03:AEF4`, `03:ADFF` |
| Player $09D8 | +$20 | 2 | Shape word reset to $B404. | `03:ADF7`, `03:ADFB` |
| Player $09D8 | +$2B | 1 | Player floor bit 2. | `03:AEE2`, `03:AEE5` |
| Player $09D8 | +$69 | 1 | Second byte losing bit 6. | `03:AE01` |
| Player $09D8 | +$B6 | 1 | Low character selector cleared with player direct page. | `03:ADF0` |
| WRAM | $1FFF | 1 | Second character selector. The store clears the entire byte. | `03:ADF2` |
| WRAM | $1F3F | 1 | Window sign latch. The scheduler retiring the text task does not itself end this hold. | `03:AE56` |
| WRAM | $1F50 | 2 | Two byte tests. Only the low/high combination 1/0 advances an unmarked waiting pose. | `03:AE5B`, `03:AE60` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `03:AD1A` | `9C AD` | `03` | `03:AD9C` | `03:AD11` | Offset six falls to the floor. |
| `03:AD1C` | `C6 AD` | `03` | `03:ADC6` | `03:AD11` | Offset eight waits for the player. |
| `03:AD1E` | `D3 AD` | `03` | `03:ADD3` | `03:AD11` | Offset $0A changes the active character. |
| `03:AD20` | `56 AE` | `03` | `03:AE56` | `03:AD11` | Offset $0C waits for the text window. |
| `03:AD22` | `85 AE` | `03` | `03:AE85` | `03:AD11` | Offset $0E waits for the departure marker. |
| `03:AD9D` | `F8 D6 02` | encoded | `02:D6F8` | `03:AD9C` | Integrate both axes. |
| `03:ADA1` | `F6 BA` | `03` | `03:BAF6` | `03:ADA0` | Apply the stored speed limit. |
| `03:ADA4` | `F7 C0 04` | encoded | `04:C0F7` | `03:ADA3` | Terrain contact. |
| `03:ADA8` | `E2 AE` | `03` | `03:AEE2` | `03:ADA7` | Test player readiness during the fall. |
| `03:ADB1` | `36 D6 02` | encoded | `02:D636` | `03:ADB0` | Airborne submission. |
| `03:ADBB` | `67 B9 04` | encoded | `04:B967` | `03:ADBA` | Select the landing pose. |
| `03:ADBF` | `95 BC 04` | encoded | `04:BC95` | `03:ADBE` | Refresh the landing pose. |
| `03:ADC3` | `36 D6 02` | encoded | `02:D636` | `03:ADC2` | Landing submission. |
| `03:ADC7` | `E2 AE` | `03` | `03:AEE2` | `03:ADC6` | Test player readiness again. |
| `03:ADD0` | `36 D6 02` | encoded | `02:D636` | `03:ADCF` | Submit before exchanging roles. |
| `03:AE07` | `5B 80 01` | encoded | `01:805B` | `03:AE06` | Palette request for the player. |
| `03:AE0B` | `66 BB` | `03` | `03:BB66` | `03:AE0A` | Player assembly and pointer. |
| `03:AE10` | `67 B9 04` | encoded | `04:B967` | `03:AE0F` | Set the new player pose. |
| `03:AE14` | `A2 BC 04` | encoded | `04:BCA2` | `03:AE13` | Refresh the player. |
| `03:AE2E` | `4A 80 01` | encoded | `01:804A` | `03:AE2D` | Biased palette request. |
| `03:AE38` | `37 BB` | `03` | `03:BB37` | `03:AE37` | Fixed assembly and pointer. |
| `03:AE3D` | `67 B9 04` | encoded | `04:B967` | `03:AE3C` | Select the waiting pose. |
| `03:AE41` | `95 BC 04` | encoded | `04:BC95` | `03:AE40` | Refresh the fixed pose. |
| `03:AE4B` | `B1 FC 02` | encoded | `02:FCB1` | `03:AE4A` | Text request. |
| `03:AE53` | `36 D6 02` | encoded | `02:D636` | `03:AE52` | Submit after the exchange. |
| `03:AE6C` | `4A B9 04` | encoded | `04:B94A` | `03:AE6B` | Conditional tick. |
| `03:AE70` | `36 D6 02` | encoded | `02:D636` | `03:AE6F` | Waiting submission. |
| `03:AE7A` | `67 B9 04` | encoded | `04:B967` | `03:AE79` | Select the saved pose. |
| `03:AE7E` | `95 BC 04` | encoded | `04:BC95` | `03:AE7D` | Refresh after the wait. |
| `03:AE82` | `36 D6 02` | encoded | `02:D636` | `03:AE81` | Submit offset $0E. |
| `03:AE8A` | `4A B9 04` | encoded | `04:B94A` | `03:AE89` | Departure tick. |
| `03:AE8E` | `95 BC 04` | encoded | `04:BC95` | `03:AE8D` | Refresh departure. |
| `03:AE92` | `36 D6 02` | encoded | `02:D636` | `03:AE91` | Submit before launch. |
| `03:AEA5` | `2B 80 01` | encoded | `01:802B` | `03:AEA4` | Command wrapper. |
| `03:AEAB` | `67 B9 04` | encoded | `04:B967` | `03:AEAA` | Select ascent pose. |
| `03:AEAF` | `95 BC 04` | encoded | `04:BC95` | `03:AEAE` | Refresh ascent. |
| `03:AEB3` | `36 D6 02` | encoded | `02:D636` | `03:AEB2` | Submit before first motion. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 03:AD0F

Resolve the middle five actions in the fixed table.

```asm
; Source    M   X   Instruction       Interpretation
03:AD0F   8   8   LDX $02           ; D=$0CC8, DBR=$06, M8/X8. Read +$02 only. The linked hanger already wrote four at +$03.
03:AD11   8   8   JMP ($AD14,X)     ; Offsets zero through four start in x3-actor-hangerter. The final offset $10 is in x3-shared-048e49.
```

### 03:AD9C

Offset six. Move the suspended actor before testing its own contact.

```asm
; Source    M   X   Instruction       Interpretation
03:AD9C   8   8   JSL $02D6F8       ; Subtract the acceleration byte and integrate. On t1354 Y becomes 592 + 64/256 and the speed is $FFC0.
03:ADA0   8   8   JSR $BAF6         ; Limit stored downward speed to $FA80 after the displacement. At t1379 integer Y is 678.
03:ADA3   8   8   JSL $04C0F7       ; Read terrain for this record. The floor result at t1380 is Y=687.
03:ADA7   8   8   JSR $AEE2         ; May alter player facing. This call does not branch on its returned C.
03:ADAA   8   8   LDA $2B           ; The next BIT reads the fixed actor contact, independently of the player gate.
03:ADAC   8   8   BIT #$04
03:ADAE   8   8   BNE $03:ADB4      ; Bit 2 set enters the landing path. The first 26 visits return through the next jump.
03:ADB0   8   8   JML $02D636       ; Submit and wait another visit.
```

### 03:ADB4

Select the standing pose only on landing.

```asm
; Source    M   X   Instruction       Interpretation
03:ADB4   8   8   INC $02
03:ADB6   8   8   INC $02           ; Advance to offset eight.
03:ADB8   8   8   LDA #$50
03:ADBA   8   8   JSL $04B967       ; Select $50. The normal pose refresh and submission follow.
03:ADBE   8   8   JSL $04BC95
03:ADC2   8   8   JML $02D636
```

### 03:ADC6

Offset eight. The same player helper now controls progression.

```asm
; Source    M   X   Instruction       Interpretation
03:ADC6   8   8   JSR $AEE2         ; The fixed slot runs before the player. At t1407 it still sees step six.
03:ADC9   8   8   BCC $03:ADCF      ; C=0 keeps waiting. At t1408 C=1 advances to $0A.
03:ADCB   8   8   INC $02
03:ADCD   8   8   INC $02
03:ADCF   8   8   JML $02D636       ; Submit before the swap, even on success.
```

### 03:AEE2

Test the player independently of the suspended actor.

```asm
; Source    M   X   Instruction       Interpretation
03:AEE2   8   8   LDA $0A03         ; DBR=$06 reaches low WRAM. No direct-page operand here.
03:AEE5   8   8   BIT #$04          ; Immediate BIT affects only Z. Without bit 2, N still reflects the loaded mask.
03:AEE7   8   8   BEQ $03:AEF0
03:AEE9   8   8   LDA $09DB         ; Only a grounded player reaches this byte comparison.
03:AEEC   8   8   CMP #$08
03:AEEE   8   8   BEQ $03:AEF2      ; Require equality with eight. Steps seven and nine both leave C clear after the following CLC.
03:AEF0   8   8   CLC
03:AEF1   8   8   RTS               ; M8/X8. X, Y, D and V survive either result.
```

### 03:AEF2

Turn the player and signal readiness.

```asm
; Source    M   X   Instruction       Interpretation
03:AEF2   8   8   LDA #$40
03:AEF4   8   8   TSB $09E9         ; Set bit 6 at $09E9. Z records whether that bit was previously clear.
03:AEF7   8   8   SEC               ; C=1 regardless of prior facing. A low is $40.
03:AEF8   8   8   RTS
```

### 03:ADD3

Offset $0A. Exchange integer words and switch D to the player.

```asm
; Source    M   X   Instruction       Interpretation
03:ADD3   8   8   REP #$30          ; Widen A and both indexes for the exchange.
03:ADD5  16  16   LDA $09DD
03:ADD8  16  16   LDX $05
03:ADDA  16  16   STA $05
03:ADDC  16  16   STX $09DD         ; Player X=6272, fixed X=6223. Fractions stay $E4 and $00 respectively.
03:ADDF  16  16   LDA $09E0
03:ADE2  16  16   LDX $08
03:ADE4  16  16   STA $08
03:ADE6  16  16   STX $09E0         ; Player Y=687, fixed Y=679. Fractions stay $35 and $00. Neither pair of velocity words is exchanged.
03:ADE9  16  16   SEP #$20
03:ADEB   8  16   PHD               ; Save D=$0CC8. PEA and PLD replace it with $09D8 on the same stack.
03:ADEC   8  16   PEA $09D8
03:ADEF   8  16   PLD
03:ADF0   8  16   STZ $B6           ; With player D this clears $0A8E. The next STZ also clears the entire byte at $1FFF.
03:ADF2   8  16   STZ $1FFF
03:ADF5   8  16   LDA #$04
03:ADF7   8  16   STA $20
03:ADF9   8  16   LDA #$B4
03:ADFB   8  16   STA $21           ; Install $B404 at $09F8.
03:ADFD   8  16   LDA #$40
03:ADFF   8  16   TRB $11           ; Clear bit 6 in player attributes, then in $0A41.
03:AE01   8  16   TRB $69
03:AE03   8  16   LDY #$0100        ; Y is still 16 bits. The immediate is $0100.
03:AE06   8  16   JSL $01805B       ; Load the selected player palette with D restored by the helper.
03:AE0A   8  16   JSR $BB66         ; Set player family zero and pointer $CE45. The near helper executes SEP #$30, so the return has byte indexes.
```

### 03:AE0D

Initialize the player pose and restore the original direct page.

```asm
; Source    M   X   Instruction       Interpretation
03:AE0D   8   8   LDA #$50          ; Byte A and indexes at this return.
03:AE0F   8   8   JSL $04B967
03:AE13   8   8   JSL $04BCA2       ; Refresh the player before changing back to the fixed record.
03:AE17   8   8   REP #$30
03:AE19  16  16   PLD               ; Pull the original direct page after widening the registers.
03:AE1A  16  16   LDA $11
03:AE1C  16  16   AND #$000E        ; Keep only bits 1 through 3 of the fixed attributes.
03:AE1F  16  16   SEC
03:AE20  16  16   SBC #$0002
03:AE23  16  16   AND #$000E        ; Subtract two with SEC, then mask again. An original zero wraps to fourteen.
03:AE26  16  16   ASL A
03:AE27  16  16   ASL A
03:AE28  16  16   ASL A
03:AE29  16  16   TAX               ; Use eight times the resulting even field as X.
03:AE2A  16  16   LDY #$00D0
03:AE2D  16  16   JSL $01804A       ; Pass Y=$00D0 with that destination bias. The helper restores M16/X16.
03:AE31  16  16   SEP #$30
```

### 03:AE33

Give the fixed record the second role and post a text request.

```asm
; Source    M   X   Instruction       Interpretation
03:AE33   8   8   LDA #$40
03:AE35   8   8   TSB $11           ; Set facing bit 6 for the fixed actor.
03:AE37   8   8   JSR $BB37         ; Install family $4A, pointer $D6A8 and shape $B40E.
03:AE3A   8   8   LDA #$87
03:AE3C   8   8   JSL $04B967       ; Select pose $87.
03:AE40   8   8   JSL $04BC95
03:AE44   8   8   INC $02
03:AE46   8   8   INC $02           ; Advance to offset $0C before the request.
03:AE48   8   8   LDA #$3B
03:AE4A   8   8   JSL $02FCB1       ; Request $3B. On this route $1F3F becomes $80 and $1F4F rises from two to three.
03:AE4E   8   8   LDA #$7F
03:AE50   8   8   STA $43           ; Save the next selector $7F at fixed +$43.
03:AE52   8   8   JML $02D636
```

### 03:AE56

Offset $0C. Keep a separate clock while the window is active.

```asm
; Source    M   X   Instruction       Interpretation
03:AE56   8   8   LDA $1F3F
03:AE59   8   8   BPL $03:AE73      ; BPL exits on a clear sign. The latch clears after this actor at t1759, so t1760 first takes the branch.
03:AE5B   8   8   LDA $1F51
03:AE5E   8   8   BNE $03:AE67      ; Nonzero $1F51 sends control to the marker test.
03:AE60   8   8   LDA $1F50
03:AE63   8   8   CMP #$01
03:AE65   8   8   BEQ $03:AE6B      ; When $1F51 is zero and $1F50 is exactly one, advance even with a zero marker.
03:AE67   8   8   LDA $0F
03:AE69   8   8   BEQ $03:AE6F      ; Otherwise a zero marker holds the current duration. A negative marker is nonzero here.
03:AE6B   8   8   JSL $04B94A       ; The main trial ticks 86 times during 350 submitted waits. The first tick is t1503 and the last is t1708.
03:AE6F   8   8   JML $02D636       ; Submit with or without a tick.
```

### 03:AE73

Start the departure sequence.

```asm
; Source    M   X   Instruction       Interpretation
03:AE73   8   8   INC $02
03:AE75   8   8   INC $02           ; Advance to offset $0E.
03:AE77   8   8   LDA $43           ; Use the saved selector $7F before refreshing and submitting.
03:AE79   8   8   JSL $04B967
03:AE7D   8   8   JSL $04BC95
03:AE81   8   8   JML $02D636
```

### 03:AE85

Offset $0E. Check the old marker before ticking.

```asm
; Source    M   X   Instruction       Interpretation
03:AE85   8   8   LDA $0F
03:AE87   8   8   BMI $03:AE95      ; Negative enters the launch path on the next visit. The marker first becomes negative at t1767.
03:AE89   8   8   JSL $04B94A       ; Advance the clock on the first seven visits, then refresh and submit.
03:AE8D   8   8   JSL $04BC95
03:AE91   8   8   JML $02D636
```

### 03:AE95

Advance to the ascent already recorded at $03:AEB6.

```asm
; Source    M   X   Instruction       Interpretation
03:AE95   8   8   INC $02
03:AE97   8   8   INC $02           ; Offset $10. Position remains unchanged on this visit.
03:AE99   8   8   REP #$20
03:AE9B  16   8   LDA #$0AA6
03:AE9E  16   8   STA $1C           ; Set +$1C to $0AA6, or 10 + 166/256 pixels upward per visit.
03:AEA0  16   8   SEP #$20
03:AEA2   8   8   LDA #$10
03:AEA4   8   8   JSL $01802B       ; CPU request with A=$10.
03:AEA8   8   8   LDA #$7D
03:AEAA   8   8   JSL $04B967       ; Select $7D. On t1769 the first motion reaches Y=668 + 90/256.
03:AEAE   8   8   JSL $04BC95
03:AEB2   8   8   JML $02D636       ; The ascent checks the previous submission. On t1787 the flag first clears. On t1788 one more displacement reaches Y=466 + 8/256 before the exit.
```

## Sources

- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-actor-hangerter.md`
- `docs/parity/native-code/x3/x3-pool-f8d8-1c.md`
- `tools/parity/test_x3_intro_return.py`
- `tools/parity/test_x3_intro_rescue.py`
- `docs/enemies/native/review/X3-Hangerter.md`
- `XSharp.Enemies.X3/Enemies/Functional/Hangerter.cs`
- `XSharp.Tests/X3HangerterReviewTests.cs`
- `docs/parity/native-code/x3/x3-shared-03ac7c.md`
- `docs/parity/native-code/x3/x3-shared-03bb11.md`
- `docs/parity/native-code/x3/x3-shared-048e49.md`
- `docs/parity/native-code/x3/x3-service-04b6d0.md`
- `docs/parity/native-code/x3/x3-service-04b6d6.md`
- `docs/parity/native-code/x3/x3-service-04d4c9.md`
- `docs/parity/native-code/x3/x3-service-04bca2.md`
- `tools/parity/test_x3_intro_identity.py`
- `tools/parity/test_x3_maoh_exit.py`

## Open questions

- The stage 00 fixture supplies the post-handoff player, fixed type and initial approach. The CPU runs the room and two loader jobs before combat. Reproduce the result with test_x3_intro_rescue. Additional controls inject gate inputs separately. No health or weapon slot is forced during the combat run.
- The scheduled text reader receives immediate bit-7 input on its 209 grants at t1501 through t1709. Later closing work holds the latch through the fixed pass at t1759. Real scheduler delays, player input and presentation timing may alter the waits.
- At t1788 the fixed exit recomputes 16 HP with no Heart Tanks. The later item owner restores route five, decrements both holds and requests $80. The player accepts it at t1789. A fresh Right at t1790 moves X to 6276 + 89/256 at t1791. Contrast these CPU events with the earlier capacity overwrite to 28 in x3-shared-03ac7c when checking the engine.
- The XSharp linked-hanger test supplies a different Hangerter as the partner. It does not establish the owner pass, character exchange or eventual control release. Verify the route with a continuous native recording and equivalent XSharp player and owner states. No whole-scene parity is asserted.
