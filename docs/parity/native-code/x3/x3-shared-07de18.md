# X3 — Atareeter paired trails, pass gate and partial pool admission

$07:DE18 (headerless file offset $03DE18). The phase-four controller calls twice with Y=0 then 1, D on actor $22, DBR=$06 and byte registers. Both calls precede the eating gate. Each scans the forty small effects from the start. A single vacancy therefore admits the forward trail only. This caller saves P across the entire factory, so Z and C after RTS cannot indicate allocation. The shared $10 update, scan and selector timing are documented in the earlier Buffalo and Rolling Rock reviews.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $09CB | 1 | Global admitted-pass counter. A zero residue modulo eight admits the pair. | `07:DD03`, `07:DD06` |
| Actor at D | +$11 | 1 | Bit six selects the right-facing pair. | `07:DE4B`, `07:DE4D` |
| Actor at D | +$35 | 1 | Eating gate sampled after both attempts. | `07:DD14` |
| Bank $06 | $C198 | 8 | Signed X words −10, 0, +10, 0. Input Y is zero or one here. | `07:DE49`, `07:DE53`, `07:DE5B` |
| Effect at X | +$00 | 4 | Active one, mode one, substate $10 and step zero. | `07:DE21`, `07:DE2B`, `07:DE30`, `07:DE33` |
| Effect at X | +$05 | 2 | Parent integer X plus the selected word, without changing +$04. | `07:DE5E` |
| Effect at X | +$08 | 2 | Parent integer Y plus four, without changing +$07. | `07:DE67` |
| Effect at X | +$11 | 2 | Fixed flags $24 then priority two. | `07:DE3B`, `07:DE45` |
| Effect at X | +$1A | 4 | Horizontal speed zero and upward speed 64/256 pixel per visit. | `07:DE6D`, `07:DE70` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `07:DD0D` | `18 DE` | `07` | `07:DE18` | `07:DD0C` | First request. |
| `07:DD12` | `18 DE` | `07` | `07:DE18` | `07:DD11` | Second request. |
| `07:DE1C` | `59 D8 02` | encoded | `02:D859` | `07:DE1B` | Small-slot scan. |
| `07:DE7B` | `67 B9 04` | encoded | `04:B967` | `07:DE7A` | Timing initialization. |
| `02:F360` | `28 D9 02` | encoded | `02:D928` | `02:F35F` | Marker retirement. |
| `02:F364` | `4A B9 04` | encoded | `04:B94A` | `02:F363` | Timing step. |
| `02:F368` | `8E D7 02` | encoded | `02:D78E` | `02:F367` | Motion. |
| `02:F36C` | `36 D6 02` | encoded | `02:D636` | `02:F36B` | Submission. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 07:DE18

One rising trail.

```asm
; Source    M   X   Instruction       Interpretation
07:DE18   8   8   PHP               ; Save incoming P, including the caller’s Y-load flags.
07:DE19   8   8   REP #$10          ; Use a word index for the slot address.
07:DE1B   8  16   JSL $02D859       ; Return with Z set for a zero header word, X at that slot and B:A zero.
07:DE1F   8  16   BNE $07:DE7F      ; Failure goes directly to PLP without an effect write.
07:DE21   8  16   INC $0000,X       ; Claim the header.
07:DE24   8  16   LDA #$10
07:DE26   8  16   STA $000A,X       ; ID $10.
07:DE29   8  16   LDA #$01
07:DE2B   8  16   STA $0001,X       ; Mode one immediately.
07:DE2E   8  16   LDA #$10
07:DE30   8  16   STA $0002,X       ; Substate $10 dispatches through $02:F35B.
07:DE33   8  16   STZ $0003,X
07:DE36   8  16   STZ $0018,X
07:DE39   8  16   LDA #$24
07:DE3B   8  16   STA $0011,X       ; Fixed flags $24.
07:DE3E   8  16   LDA #$17
07:DE40   8  16   STA $0016,X       ; Timing group $17.
07:DE43   8  16   LDA #$02
07:DE45   8  16   STA $0012,X       ; Force priority two, regardless of the prior slot user.
07:DE48   8  16   TYA
07:DE49   8  16   ASL A
07:DE4A   8  16   TAY               ; Twice Y low in the word index. B is zero after a successful scan.
07:DE4B   8  16   LDA $11
07:DE4D   8  16   BIT #$40          ; Test the parent facing bit.
07:DE4F   8  16   BEQ $07:DE56
07:DE51   8  16   TYA
07:DE52   8  16   CLC
07:DE53   8  16   ADC #$04          ; Add four bytes when facing right.
07:DE55   8  16   TAY
07:DE56   8  16   REP #$20
07:DE58  16  16   LDA $05
07:DE5A  16  16   CLC
07:DE5B  16  16   ADC $C198,Y       ; Read a signed X word at $06:C198 + 2Y + facing adjustment.
07:DE5E  16  16   STA $0005,X       ; Replace integer X only.
07:DE61  16  16   LDA $08
07:DE63  16  16   CLC
07:DE64  16  16   ADC #$0004
07:DE67  16  16   STA $0008,X       ; Integer Y plus four. The old slot fractions remain.
07:DE6A  16  16   LDA #$0040
07:DE6D  16  16   STA $001C,X       ; Upward speed $0040. $02:D78E subtracts it from Y.
07:DE70  16  16   STZ $001A,X       ; No horizontal motion.
07:DE73  16  16   PHD
07:DE74  16  16   TXA
07:DE75  16  16   TCD               ; Use the new effect as D for timing initialization.
07:DE76  16  16   SEP #$30
07:DE78   8   8   LDA #$00
07:DE7A   8   8   JSL $04B967       ; Selector zero in group $17, initial hold six.
07:DE7E   8   8   PLD               ; Restore the parent D.
07:DE7F   8   8   PLP               ; Restore P even on failure, truncating wide X on that path.
```

### 07:DE80

Short return.

```asm
; Source    M   X   Instruction       Interpretation
07:DE80   8   8   RTS               ; Success leaves A=$80, X=$45, Y=2. Failure leaves A=1, X=$18 and the original Y. D and DBR survive.
```

### 07:DCFE

Prior transition.

```asm
; Source    M   X   Instruction       Interpretation
07:DCFE   8   8   LDA #$04
07:DD00   8   8   STA $02           ; Arm phase four for the next dispatch.
07:DD02   8   8   RTS
```

### 07:DD03

Phase four in the prior Atareeter review.

```asm
; Source    M   X   Instruction       Interpretation
07:DD03   8   8   LDA $09CB
07:DD06   8   8   AND #$07          ; Low three bits of the admitted-pass clock.
07:DD08   8   8   BNE $07:DD14      ; Only residue zero issues the two requests.
07:DD0A   8   8   LDY #$00
07:DD0C   8   8   JSR $DE18         ; Forward row, with Z set by LDY #$00.
07:DD0F   8   8   LDY #$01          ; Supply the second index explicitly on either outcome.
07:DD11   8   8   JSR $DE18         ; Centered row, with Z clear by LDY #$01.
07:DD14   8   8   LDA $35
07:DD16   8   8   BEQ $07:DD26      ; Disabled eating skips the center probe but cannot suppress either request.
07:DD18   8   8   JSR $DE0D
07:DD1B   8   8   AND #$7F
07:DD1D   8   8   BEQ $07:DD26
07:DD1F   8   8   CMP #$3F
07:DD21   8   8   BEQ $07:DD26      ; Skip the patch test for code $3F as well as zero.
07:DD23   8   8   JSR $DD8A
07:DD26   8   8   JSR $DD5C         ; Edge probing continues independently.
```

### 02:F35B

Later $10 effect update.

```asm
; Source    M   X   Instruction       Interpretation
02:F35B   8   8   LDA $0F
02:F35D   8   8   BPL $02:F363      ; Check the preceding marker before movement.
02:F35F   8   8   JML $02D928
```

### 02:F363

Active update.

```asm
; Source    M   X   Instruction       Interpretation
02:F363   8   8   JSL $04B94A
02:F367   8   8   JSL $02D78E       ; Subtract $40 from fractional Y on each integration. Neither acceleration byte participates.
02:F36B   8   8   JML $02D636       ; Check range and queue after that movement.
```

## Sources

- `docs/parity/native-code/x3/x3-actor-atareeter.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-shared-0086f5.md`
- `docs/parity/native-code/x3/x3-service-03cde0.md`
- `docs/parity/native-code/x3/x3-shared-02e572.md`
- `docs/enemies/native/review/X3-Atareeter.md`
- `XSharp.Enemies.X3/Enemies/Functional/Atareeter.cs`
- `XSharp.Enemies.X3/Enemies/Functional/X3MovementTrail.cs`
- `XSharp.Tests/X3AtareeterReviewTests.cs`

## Open questions

- Regression. Exercise passes 7, 8 and zero with +$35 clear, both directions and zero, one or two nonadjacent vacancies. Seed stale fractions. Confirm the first admitted piece uses the forward offset and moves upward 64 subpixels on its first integration. Compare P after success and failure with the same input.
- AtareeterCombatChewsAfterTheTrailAndBeforeAColumnNineHit checks the ordinary offsets and exhaustion. Atareeter uses Engine.FrameCounter while the native phase samples the scheduler byte. X3MovementTrail.Emit inherits the managed layer. Measure alignment after interrupted passes and compare that layer with native priority two.
