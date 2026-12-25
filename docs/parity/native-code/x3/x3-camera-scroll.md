# X3 — Primary scroll, follow caps and four requested limits

US X3 uses D=$1E58 for primary scroll. REP #$20 establishes word arithmetic and the one-byte LDX immediate at $E026 requires 8-bit indices. Mode 2 follows Y then X, caps both deltas from saved scroll, and applies the old bounds. Optional per-axis offsets run next. The four edge handlers use that scroll as their starting point and leave an already settled edge untouched. The target test adds the carry from subtracting the player threshold. At ordinary screen coordinates the direct-snap window spans target minus two through target inclusive. This explains the carry in NativeCameraBoundsControl. A separate pass with D=$1E98 uses its own mode and output. An offline arithmetic check reproduced both scroll coordinates and all four effective bounds for 589 same-movie consecutive frame pairs ending in update=1 in camera-limits.csv. It used the preceding measured scroll and effective limits, measured player coordinates and history, step 2, speed 8 and the configured screen thresholds. Requests came from the previous row except for nonzero scene markers, where capsule activation or restoration takes effect in the current row.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Primary camera D=$1E58 | +$00 | 1 | Nonzero enables the helper at $B87B. | `00:DFEA` |
| Primary camera D=$1E58 | +$01 | 1 | Primary mode. Offsets 0, 2 and 4 select the three reviewed vectors. | `00:DFCE`, `00:E028` |
| Primary camera D=$1E58 | +$05 | 2 | Current integer scroll X at $1E5D in pixels. | `00:E02B`, `00:E079`, `00:E2A8`, `00:DFF1` |
| Primary camera D=$1E58 | +$08 | 2 | Current integer scroll Y at $1E60 in pixels. | `00:E02F`, `00:E05A`, `00:E2E8`, `00:DFF6` |
| Primary camera D=$1E58 | +$0A | 2 | Base limit change per pass in pixels, initialized to 2. | `00:E01F`, `00:E386`, `00:E3C6`, `00:E406`, `00:E449` |
| Primary camera D=$1E58 | +$0C | 2 | Maximum absolute ordinary follow step in pixels, initialized to 8. | `00:E024`, `00:E033`, `00:E051`, `00:E070` |
| Primary camera D=$1E58 | +$1A | 2 | Negative follow speed stored as a 16-bit word. | `00:E039`, `00:E05D`, `00:E07C` |
| Primary camera D=$1E58 | +$22 | 2 | Previous X scroll at $1E7A, captured before follow. | `00:E006`, `00:E02D`, `00:E06C` |
| Primary camera D=$1E58 | +$24 | 2 | Previous Y scroll at $1E7C, captured before follow. | `00:E00A`, `00:E031`, `00:E04D` |
| Primary camera D=$1E58 | +$0E | 2 | Effective left scroll bound at $1E66, in pixels. Applied before the transition. | `00:E2C6`, `00:E37B`, `00:E3B7` |
| Primary camera D=$1E58 | +$16 | 2 | Requested left bound at $1E6E. Only the horizontal pair is adjacent. | `00:E012`, `00:E379` |
| Primary camera D=$1E58 | +$2C | 2 | Player left screen threshold, in pixels. Shared by follow and limit advance. | `00:E08F`, `00:E395`, `00:9BFB` |
| Primary camera D=$1E58 | +$10 | 2 | Effective right scroll bound at $1E68, in pixels. Applied before the transition. | `00:E2A2`, `00:E3BB`, `00:E3F7` |
| Primary camera D=$1E58 | +$18 | 2 | Requested right bound at $1E70. Only the horizontal pair is adjacent. | `00:E00E`, `00:E3B9` |
| Primary camera D=$1E58 | +$2E | 2 | Player right screen threshold, in pixels. Shared by follow and limit advance. | `00:E09A`, `00:E3D5`, `00:9C01` |
| Primary camera D=$1E58 | +$12 | 2 | Effective top scroll bound at $1E6A, in pixels. Applied before the transition. | `00:E30E`, `00:E3FB`, `00:E43A` |
| Primary camera D=$1E58 | +$20 | 2 | Requested top bound at $1E78. Only the horizontal pair is adjacent. | `00:E01A`, `00:E3F9` |
| Primary camera D=$1E58 | +$28 | 2 | Player top screen threshold, in pixels. Shared by follow and limit advance. | `00:E0AE`, `00:E415`, `00:9BEF` |
| Primary camera D=$1E58 | +$14 | 2 | Effective bottom scroll bound at $1E6C, in pixels. Applied before the transition. | `00:E2E2`, `00:E43E`, `00:E47D` |
| Primary camera D=$1E58 | +$26 | 2 | Requested bottom bound at $1E7E. Only the horizontal pair is adjacent. | `00:E016`, `00:E43C` |
| Primary camera D=$1E58 | +$2A | 2 | Player bottom screen threshold, in pixels. Shared by follow and limit advance. | `00:E0B9`, `00:E458`, `00:9BF5` |
| Primary camera D=$1E58 | +$30 | 1 | Offset enable bits 0 for X and 1 for Y. The dispatcher tests the low two bits of a word. | `00:DFD5`, `00:DFDF`, `00:E343`, `00:E374` |
| Primary camera D=$1E58 | +$31 | 2 | Two independent bytes, X then Y, for remaining duration. | `00:E319`, `00:E34A` |
| Primary camera D=$1E58 | +$36 | 2 | Two independent bytes, X then Y, for phase reload period. | `00:E327`, `00:E358` |
| Primary camera D=$1E58 | +$38 | 2 | Two independent bytes, X then Y, for phase countdown. | `00:E31D`, `00:E34E` |
| Primary camera D=$1E58 | +$3A | 2 | Two independent bytes, X then Y, for unsigned offset magnitude in pixels. | `00:E32F`, `00:E360` |
| Primary camera D=$1E58 | +$3C | 2 | Two independent bytes, X then Y, for phase, with bit 7 set for skipped addition. | `00:E325`, `00:E356` |
| Low WRAM | $09DD | 2 | Player integer X. The horizontal clamp may move it before the limit pass. | `00:E088`, `00:E2C3`, `00:E2DF`, `00:E38E` |
| Low WRAM | $09E0 | 2 | Player integer Y. | `00:E0A7`, `00:E2F1`, `00:E40E` |
| Low WRAM | $09FA | 2 | Previous player integer X. | `00:E3A3`, `00:E3E3` |
| Low WRAM | $09FC | 2 | Previous player integer Y. | `00:E426`, `00:E469` |
| Low WRAM | $1E99 | 1 | Secondary mode byte at offset +$01 from D=$1E98. | `00:E0DA`, `00:E10D` |
| Low WRAM | $00B5 | 4 | Primary published scroll, X then Y as two words. | `00:DFF3`, `00:DFF8` |
| Low WRAM | $00B9 | 4 | Secondary published scroll, X then Y as two words. | `00:E0E8`, `00:E0ED` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:DFFE` | `04 E0` | `00` | `00:E004` | `00:DFD0` | Primary mode offset 0, initialize. Two-byte stride with no range check here. |
| `00:E000` | `2B E0` | `00` | `00:E02B` | `00:DFD0` | Primary mode offset 2, follow and clamp. Two-byte stride with no range check here. |
| `00:E002` | `2A E0` | `00` | `00:E02A` | `00:DFD0` | Primary mode offset 4, return immediately. Two-byte stride with no range check here. |
| `00:E0F3` | `09 E1` | `00` | `00:E109` | `00:E0DC` | Secondary mode offset zero advances to offset two. Table uses little-endian words and byte offsets. |
| `00:DFDB` | `17 E3` | `00` | `00:E317` | `00:DFDA` | Add the optional X offset. |
| `00:DFE5` | `48 E3` | `00` | `00:E348` | `00:DFE4` | Add the optional Y offset. |
| `00:DFE8` | `79 E3` | `00` | `00:E379` | `00:DFE7` | Update all four effective limits. |
| `00:E03C` | `A7 E0` | `00` | `00:E0A7` | `00:E03B` | Compute target Y. |
| `00:E03F` | `88 E0` | `00` | `00:E088` | `00:E03E` | Compute target X. |
| `00:E042` | `69 E0` | `00` | `00:E069` | `00:E041` | Apply X speed limit. |
| `00:E045` | `4A E0` | `00` | `00:E04A` | `00:E044` | Apply Y speed limit. |
| `00:E048` | `A2 E2` | `00` | `00:E2A2` | `00:E047` | Jump to the common clamp, reusing the return address from the mode dispatch. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:9BEA

Configure the on-screen follow window on one setup path.

```asm
; Source    M   X   Instruction       Interpretation
00:9BEA   8   8   REP #$20          ; Enable word writes. The four thresholds are in native pixels.
00:9BEC  16   8   LDA #$0060
00:9BEF  16   8   STA $1E80         ; Upper threshold at Y=96.
00:9BF2  16   8   LDA #$0080
00:9BF5  16   8   STA $1E82         ; Lower threshold at Y=128.
00:9BF8  16   8   LDA #$0080
00:9BFB  16   8   STA $1E84         ; Left and right both use X=128 on this path.
00:9BFE  16   8   LDA #$0080
00:9C01  16   8   STA $1E86         ; Write the right threshold.
00:9C04  16   8   SEP #$20          ; Restore byte accumulator before jumping back to $8669.
00:9C06   8   8   JMP $8669
```

### 00:DFC6

Primary camera dispatcher, post-processing and publication.

```asm
; Source    M   X   Instruction       Interpretation
00:DFC6   8   8   PHP               ; Preserve caller status and direct page. Entry A width is immaterial to PHP/PHD.
00:DFC7   8   8   PHD
00:DFC8   8   8   REP #$20          ; Use word arithmetic throughout the mover. Byte indices are inherited, as required by LDX #$02 at $E026.
00:DFCA  16   8   LDA #$1E58
00:DFCD  16   8   TCD               ; D=$1E58 throughout the primary camera pass.
00:DFCE  16   8   LDX $01           ; Read the mode as a byte offset into the three little-endian vectors.
00:DFD0  16   8   JSR ($DFFE,X)     ; JSR uses bank $00 for both table and target. Offsets 0, 2, 4 initialize, follow or return respectively.
00:DFD3  16   8   LDA $30
00:DFD5  16   8   BIT #$0001
00:DFD8  16   8   BEQ $00:DFDD      ; Skip the X offset when bit 0 is clear.
00:DFDA  16   8   JSR $E317         ; Optional horizontal offset after the mode handler.
00:DFDD  16   8   LDA $30
00:DFDF  16   8   BIT #$0002
00:DFE2  16   8   BEQ $00:DFE7      ; Skip the Y offset when bit 1 is clear.
00:DFE4  16   8   JSR $E348         ; Optional vertical offset before advancing the limits.
00:DFE7  16   8   JSR $E379         ; Use the resulting scroll as base for all four limit calculations, even after the return-only mode.
00:DFEA  16   8   LDX $00
00:DFEC  16   8   BEQ $00:DFF1      ; A zero primary control byte skips $B87B.
00:DFEE  16   8   JSR $B87B         ; Conditional call precedes the final scroll reads. Its side effects are outside this review.
00:DFF1  16   8   LDA $05
00:DFF3  16   8   STA $00B5         ; Publish integer X.
00:DFF6  16   8   LDA $08
00:DFF8  16   8   STA $00B7         ; Publish integer Y.
00:DFFB  16   8   PLD               ; Restore the original direct page and status.
00:DFFC  16   8   PLP
```

### 00:DFFD

Return to the primary caller.

```asm
; Source    M   X   Instruction       Interpretation
00:DFFD   8   8   RTS               ; No width-sensitive operand after PLP. Dispatch words begin at $DFFE.
```

### 00:E004

Initialize the primary history, requests and rates.

```asm
; Source    M   X   Instruction       Interpretation
00:E004  16   8   LDA $05
00:E006  16   8   STA $22           ; Seed previous X from the live scroll.
00:E008  16   8   LDA $08
00:E00A  16   8   STA $24           ; Seed previous Y.
00:E00C  16   8   LDA $10
00:E00E  16   8   STA $18           ; Copy effective right to requested right.
00:E010  16   8   LDA $0E
00:E012  16   8   STA $16           ; Copy effective left to requested left.
00:E014  16   8   LDA $14
00:E016  16   8   STA $26           ; Copy effective bottom to requested bottom.
00:E018  16   8   LDA $12
00:E01A  16   8   STA $20           ; Copy effective top to requested top.
00:E01C  16   8   LDA #$0002
00:E01F  16   8   STA $0A           ; Limit transition step = 2.
00:E021  16   8   LDA #$0008
00:E024  16   8   STA $0C           ; Maximum ordinary follow speed = 8.
00:E026  16   8   LDX #$02
00:E028  16   8   STX $01           ; Switch to follow mode for the next dispatch.
```

### 00:E02A

Shared initializer return and mode 4.

```asm
; Source    M   X   Instruction       Interpretation
00:E02A  16   8   RTS               ; Mode 4 omits follow and clamp but returns to the common post-processing path.
```

### 00:E02B

Primary follow mode.

```asm
; Source    M   X   Instruction       Interpretation
00:E02B  16   8   LDA $05
00:E02D  16   8   STA $22           ; Save X before either axis moves.
00:E02F  16   8   LDA $08
00:E031  16   8   STA $24           ; Save Y before either axis moves.
00:E033  16   8   LDA $0C
00:E035  16   8   EOR #$FFFF
00:E038  16   8   INC A
00:E039  16   8   STA $1A           ; Cache the two's complement of the speed cap.
00:E03B  16   8   JSR $E0A7         ; Move Y to the closest side of the target window if outside.
00:E03E  16   8   JSR $E088         ; Repeat for X.
00:E041  16   8   JSR $E069         ; Limit the proposed X displacement from saved X.
00:E044  16   8   JSR $E04A         ; Limit the proposed Y displacement from saved Y.
00:E047  16   8   JMP $E2A2         ; Tail-call the clamp with the old effective limits. Its RTS returns to $DFD3.
```

### 00:E04A

Y positive speed cap.

```asm
; Source    M   X   Instruction       Interpretation
00:E04A  16   8   LDA $08
00:E04C  16   8   SEC
00:E04D  16   8   SBC $24           ; Subtract the saved Y scroll.
00:E04F  16   8   BMI $00:E05D      ; Negative displacement uses the other cap.
00:E051  16   8   CMP $0C
00:E053  16   8   BMI $00:E057      ; Below the positive cap, keep the displacement.
00:E055  16   8   LDA $0C           ; Replace the displacement by the speed cap.
00:E057  16   8   CLC
00:E058  16   8   ADC $24
00:E05A  16   8   STA $08           ; Store saved Y plus capped displacement.
00:E05C  16   8   RTS
```

### 00:E05D

Y negative speed cap.

```asm
; Source    M   X   Instruction       Interpretation
00:E05D  16   8   CMP $1A           ; Compare with the negated speed cap.
00:E05F  16   8   BPL $00:E063      ; At or above that floor, retain the negative displacement.
00:E061  16   8   LDA $1A
00:E063  16   8   CLC
00:E064  16   8   ADC $24
00:E066  16   8   STA $08           ; Write the limited Y scroll.
00:E068  16   8   RTS
```

### 00:E069

X positive speed cap.

```asm
; Source    M   X   Instruction       Interpretation
00:E069  16   8   LDA $05
00:E06B  16   8   SEC
00:E06C  16   8   SBC $22           ; Subtract the saved X scroll.
00:E06E  16   8   BMI $00:E07C      ; Negative displacement uses the other cap.
00:E070  16   8   CMP $0C
00:E072  16   8   BMI $00:E076      ; Below the positive cap, keep the displacement.
00:E074  16   8   LDA $0C           ; Replace the displacement by the speed cap.
00:E076  16   8   CLC
00:E077  16   8   ADC $22
00:E079  16   8   STA $05           ; Store saved X plus capped displacement.
00:E07B  16   8   RTS
```

### 00:E07C

X negative speed cap.

```asm
; Source    M   X   Instruction       Interpretation
00:E07C  16   8   CMP $1A           ; Compare with the negated speed cap.
00:E07E  16   8   BPL $00:E082      ; At or above that floor, retain the negative displacement.
00:E080  16   8   LDA $1A
00:E082  16   8   CLC
00:E083  16   8   ADC $22
00:E085  16   8   STA $05           ; Write the limited X scroll.
00:E087  16   8   RTS
```

### 00:E088

X follow thresholds.

```asm
; Source    M   X   Instruction       Interpretation
00:E088  16   8   LDA $09DD         ; Read player X in integer pixels.
00:E08B  16   8   SEC
00:E08C  16   8   SBC $05
00:E08E  16   8   SEC
00:E08F  16   8   SBC $2C           ; Subtract the low threshold from screen position.
00:E091  16   8   BMI $00:E0A1      ; A negative residual moves the scroll toward the low side.
00:E093  16   8   LDA $09DD
00:E096  16   8   SEC
00:E097  16   8   SBC $05
00:E099  16   8   SEC
00:E09A  16   8   SBC $2E           ; Recompute from the high threshold.
00:E09C  16   8   BEQ $00:E0A0      ; Equality needs no adjustment.
00:E09E  16   8   BPL $00:E0A1      ; A positive residual moves the scroll toward the high side.
00:E0A0  16   8   RTS
```

### 00:E0A1

X target correction.

```asm
; Source    M   X   Instruction       Interpretation
00:E0A1  16   8   CLC
00:E0A2  16   8   ADC $05           ; Add the signed residual to the current scroll.
00:E0A4  16   8   STA $05           ; Store the proposed X coordinate before the speed cap.
00:E0A6  16   8   RTS
```

### 00:E0A7

Y follow thresholds.

```asm
; Source    M   X   Instruction       Interpretation
00:E0A7  16   8   LDA $09E0         ; Read player Y in integer pixels.
00:E0AA  16   8   SEC
00:E0AB  16   8   SBC $08
00:E0AD  16   8   SEC
00:E0AE  16   8   SBC $28           ; Subtract the low threshold from screen position.
00:E0B0  16   8   BMI $00:E0C0      ; A negative residual moves the scroll toward the low side.
00:E0B2  16   8   LDA $09E0
00:E0B5  16   8   SEC
00:E0B6  16   8   SBC $08
00:E0B8  16   8   SEC
00:E0B9  16   8   SBC $2A           ; Recompute from the high threshold.
00:E0BB  16   8   BEQ $00:E0BF      ; Equality needs no adjustment.
00:E0BD  16   8   BPL $00:E0C0      ; A positive residual moves the scroll toward the high side.
00:E0BF  16   8   RTS
```

### 00:E0C0

Y target correction.

```asm
; Source    M   X   Instruction       Interpretation
00:E0C0  16   8   CLC
00:E0C1  16   8   ADC $08           ; Add the signed residual to the current scroll.
00:E0C3  16   8   STA $08           ; Store the proposed Y coordinate before the speed cap.
00:E0C5  16   8   RTS
```

### 00:E0C6

Separate secondary scroll dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
00:E0C6   8   8   PHP
00:E0C7   8   8   PHD
00:E0C8   8   8   REP #$20          ; Use 16-bit A with the same byte-index convention as the primary dispatcher.
00:E0CA  16   8   LDA #$1E98
00:E0CD  16   8   TCD               ; D=$1E98. These offsets belong to the second scroll record.
00:E0CE  16   8   LDX $12
00:E0D0  16   8   BNE $00:E0DA      ; A nonzero +$12 skips the two history writes.
00:E0D2  16   8   LDA $05
00:E0D4  16   8   STA $22           ; Save secondary X.
00:E0D6  16   8   LDA $08
00:E0D8  16   8   STA $24           ; Save secondary Y.
00:E0DA  16   8   LDX $01           ; $1E99 selects the secondary handler by byte offset.
00:E0DC  16   8   JSR ($E0F3,X)     ; Secondary table at $E0F3 has different targets from the primary table.
00:E0DF  16   8   LDX $00
00:E0E1  16   8   BEQ $00:E0E6      ; Skip the secondary helper when +$00 is zero.
00:E0E3  16   8   JSR $B889         ; Call $B889 before copying the secondary scroll.
00:E0E6  16   8   LDA $05
00:E0E8  16   8   STA $00B9         ; Publish secondary X separately from $00B5.
00:E0EB  16   8   LDA $08
00:E0ED  16   8   STA $00BB         ; Publish secondary Y separately from $00B7.
00:E0F0  16   8   PLD
00:E0F1  16   8   PLP               ; Restore caller widths.
```

### 00:E0F2

Return from secondary dispatch.

```asm
; Source    M   X   Instruction       Interpretation
00:E0F2   8   8   RTS               ; No operands depend on the restored widths.
```

### 00:E109

Secondary mode zero.

```asm
; Source    M   X   Instruction       Interpretation
00:E109  16   8   SEP #$20          ; Select byte writes to change mode alone.
00:E10B   8   8   LDA #$02
00:E10D   8   8   STA $01           ; Set secondary mode to offset 2.
00:E10F   8   8   REP #$20          ; Return with a word accumulator.
00:E111  16   8   RTS
```

### 00:E2A2

Enforce existing bounds and check the player at the edges.

```asm
; Source    M   X   Instruction       Interpretation
00:E2A2  16   8   LDA $10
00:E2A4  16   8   CMP $05
00:E2A6  16   8   BPL $00:E2C6      ; Skip the right clamp on equality as well as when inside.
00:E2A8  16   8   STA $05           ; Clamp scroll X to the effective maximum.
00:E2AA  16   8   CLC
00:E2AB  16   8   ADC #$0100
00:E2AE  16   8   STA $0000         ; Temporarily store right scroll plus the 256-pixel width.
00:E2B1  16   8   LDA $09DD
00:E2B4  16   8   CLC
00:E2B5  16   8   ADC #$0008
00:E2B8  16   8   CMP $0000
00:E2BB  16   8   BMI $00:E2C6      ; Skip player correction if player X + 8 is below that boundary.
00:E2BD  16   8   LDA $10
00:E2BF  16   8   CLC
00:E2C0  16   8   ADC #$00F8
00:E2C3  16   8   STA $09DD         ; Otherwise set integer player X to the maximum scroll plus 248.
00:E2C6  16   8   LDA $0E
00:E2C8  16   8   CMP $05
00:E2CA  16   8   BMI $00:E2E2      ; Skip the left path only when scroll X is strictly greater than the minimum.
00:E2CC  16   8   STA $05           ; The left path also runs when scroll equals the minimum.
00:E2CE  16   8   LDA $09DD
00:E2D1  16   8   SEC
00:E2D2  16   8   SBC #$0008
00:E2D5  16   8   CMP $0E
00:E2D7  16   8   BPL $00:E2E2      ; Player X minus 8 already reaches the left bound.
00:E2D9  16   8   LDA $0E
00:E2DB  16   8   CLC
00:E2DC  16   8   ADC #$0008
00:E2DF  16   8   STA $09DD         ; Otherwise move player X to the minimum plus 8.
00:E2E2  16   8   LDA $14
00:E2E4  16   8   CMP $08
00:E2E6  16   8   BPL $00:E30E      ; If Y has not exceeded the bottom, continue directly to the top check.
00:E2E8  16   8   STA $08           ; Clamp Y at the effective bottom.
00:E2EA  16   8   CLC
00:E2EB  16   8   ADC #$00E0
00:E2EE  16   8   STA $0000         ; Save bottom scroll plus 224 pixels.
00:E2F1  16   8   LDA $09E0
00:E2F4  16   8   CLC
00:E2F5  16   8   ADC #$FFE0
00:E2F8  16   8   CMP $0000
00:E2FB  16   8   BMI $00:E316      ; Return if player Y minus 32 is still below that value numerically. This path skips the top check.
00:E2FD  16   8   LDA $09FF
00:E300  16   8   AND #$007F
00:E303  16   8   BEQ $00:E316      ; Return if the low seven bits at $09FF are all clear.
00:E305  16   8   LDX #$7F
00:E307  16   8   STX $09FE         ; Write $7F to the byte before $09FF.
00:E30A  16   8   JSL $04D06A       ; Call the bank $04 helper. Its semantics are outside this note.
00:E30E  16   8   LDA $12
00:E310  16   8   CMP $08
00:E312  16   8   BMI $00:E316      ; Skip the top write if already past the minimum.
00:E314  16   8   STA $08           ; Set Y to the effective top.
00:E316  16   8   RTS
```

### 00:E317

Optional X oscillation.

```asm
; Source    M   X   Instruction       Interpretation
00:E317  16   8   SEP #$20          ; Use byte timers and phase flags.
00:E319   8   8   DEC $31
00:E31B   8   8   BEQ $00:E341      ; On expiration clear the corresponding enable bit.
00:E31D   8   8   DEC $38
00:E31F   8   8   BNE $00:E32B      ; Keep the phase if the countdown has not expired.
00:E321   8   8   LDA $3C
00:E323   8   8   EOR #$80          ; Toggle phase bit 7.
00:E325   8   8   STA $3C
00:E327   8   8   LDA $36
00:E329   8   8   STA $38           ; Reload the phase timer.
00:E32B   8   8   LDA $3C
00:E32D   8   8   BMI $00:E345      ; A set phase bit skips the position write.
00:E32F   8   8   LDA $3A
00:E331   8   8   STA $0000         ; Zero-extend the byte magnitude in absolute scratch.
00:E334   8   8   STZ $0001
00:E337   8   8   REP #$21          ; Select word A and clear carry.
00:E339  16   8   LDA $05
00:E33B  16   8   ADC $0000
00:E33E  16   8   STA $05           ; Add a nonnegative offset to the clamped X scroll.
00:E340  16   8   RTS
```

### 00:E341

X oscillation cleanup.

```asm
; Source    M   X   Instruction       Interpretation
00:E341   8   8   LDA #$01
00:E343   8   8   TRB $30           ; Clear only the active axis bit on duration expiry.
00:E345   8   8   REP #$20          ; Restore word accumulator on both expiry and skipped phase.
00:E347  16   8   RTS
```

### 00:E348

Optional Y oscillation.

```asm
; Source    M   X   Instruction       Interpretation
00:E348  16   8   SEP #$20          ; Use byte timers and phase flags.
00:E34A   8   8   DEC $32
00:E34C   8   8   BEQ $00:E372      ; On expiration clear the corresponding enable bit.
00:E34E   8   8   DEC $39
00:E350   8   8   BNE $00:E35C      ; Keep the phase if the countdown has not expired.
00:E352   8   8   LDA $3D
00:E354   8   8   EOR #$80          ; Toggle phase bit 7.
00:E356   8   8   STA $3D
00:E358   8   8   LDA $37
00:E35A   8   8   STA $39           ; Reload the phase timer.
00:E35C   8   8   LDA $3D
00:E35E   8   8   BMI $00:E376      ; A set phase bit skips the position write.
00:E360   8   8   LDA $3B
00:E362   8   8   STA $0000         ; Zero-extend the byte magnitude in absolute scratch.
00:E365   8   8   STZ $0001
00:E368   8   8   REP #$21          ; Select word A and clear carry.
00:E36A  16   8   LDA $08
00:E36C  16   8   ADC $0000
00:E36F  16   8   STA $08           ; Add a nonnegative offset to the clamped Y scroll.
00:E371  16   8   RTS
```

### 00:E372

Y oscillation cleanup.

```asm
; Source    M   X   Instruction       Interpretation
00:E372   8   8   LDA #$02
00:E374   8   8   TRB $30           ; Clear only the active axis bit on duration expiry.
00:E376   8   8   REP #$20          ; Restore word accumulator on both expiry and skipped phase.
00:E378  16   8   RTS
```

### 00:E379

Advance the left limit, first branch.

```asm
; Source    M   X   Instruction       Interpretation
00:E379  16   8   LDA $16           ; Read the requested left limit.
00:E37B  16   8   CMP $0E
00:E37D  16   8   BEQ $00:E3B9      ; Skip the write entirely if this edge has settled.
00:E37F  16   8   CMP $05
00:E381  16   8   BMI $00:E38E      ; A request below current scroll uses the target and player displacement.
00:E383  16   8   LDA $05
00:E385  16   8   CLC
00:E386  16   8   ADC $0A           ; Use current scroll plus the base step.
00:E388  16   8   CMP $16
00:E38A  16   8   BMI $00:E3B7      ; Store this candidate if it has not crossed the request.
00:E38C  16   8   BRA $00:E3B5      ; Otherwise load the request itself.
```

### 00:E38E

Advance the left limit, target and displacement branch.

```asm
; Source    M   X   Instruction       Interpretation
00:E38E  16   8   LDA $09DD         ; Read player X for the left screen target.
00:E391  16   8   SEC
00:E392  16   8   SBC $05
00:E394  16   8   SEC
00:E395  16   8   SBC $2C           ; Subtract that target with fresh carry. Preserve the resulting carry.
00:E397  16   8   ADC #$0002        ; Add two and the previous carry, wrapping at 16 bits.
00:E39A  16   8   CMP #$0004
00:E39D  16   8   BCC $00:E3B5      ; Unsigned result below four selects the request directly.
00:E39F  16   8   LDA $09DD
00:E3A2  16   8   SEC
00:E3A3  16   8   SBC $09FA         ; Compute current minus previous player X.
00:E3A6  16   8   BMI $00:E3AB      ; Keep the negative part of that displacement, replacing the other direction with zero.
00:E3A8  16   8   LDA #$0000
00:E3AB  16   8   CLC
00:E3AC  16   8   ADC $05           ; Add the directional displacement to the current scroll.
00:E3AE  16   8   SEC
00:E3AF  16   8   SBC $0A           ; Apply the base step toward the left edge.
00:E3B1  16   8   CMP $16
00:E3B3  16   8   BPL $00:E3B7      ; Keep the candidate only on the near side of the request.
00:E3B5  16   8   LDA $16           ; Snap to the requested value.
00:E3B7  16   8   STA $0E           ; Commit the effective left limit for later use.
```

### 00:E3B9

Advance the right limit, first branch.

```asm
; Source    M   X   Instruction       Interpretation
00:E3B9  16   8   LDA $18           ; Read the requested right limit.
00:E3BB  16   8   CMP $10
00:E3BD  16   8   BEQ $00:E3F9      ; Skip the write entirely if this edge has settled.
00:E3BF  16   8   CMP $05
00:E3C1  16   8   BPL $00:E3CE      ; A request at or above current scroll uses the target and player displacement.
00:E3C3  16   8   LDA $05
00:E3C5  16   8   SEC
00:E3C6  16   8   SBC $0A           ; Use current scroll minus the base step.
00:E3C8  16   8   CMP $18
00:E3CA  16   8   BPL $00:E3F7      ; Store this candidate if it has not crossed the request.
00:E3CC  16   8   BRA $00:E3F5      ; Otherwise load the request itself.
```

### 00:E3CE

Advance the right limit, target and displacement branch.

```asm
; Source    M   X   Instruction       Interpretation
00:E3CE  16   8   LDA $09DD         ; Read player X for the right screen target.
00:E3D1  16   8   SEC
00:E3D2  16   8   SBC $05
00:E3D4  16   8   SEC
00:E3D5  16   8   SBC $2E           ; Subtract that target with fresh carry. Preserve the resulting carry.
00:E3D7  16   8   ADC #$0002        ; Add two and the previous carry, wrapping at 16 bits.
00:E3DA  16   8   CMP #$0004
00:E3DD  16   8   BCC $00:E3F5      ; Unsigned result below four selects the request directly.
00:E3DF  16   8   LDA $09DD
00:E3E2  16   8   SEC
00:E3E3  16   8   SBC $09FA         ; Compute current minus previous player X.
00:E3E6  16   8   BPL $00:E3EB      ; Keep the positive part of that displacement, replacing the other direction with zero.
00:E3E8  16   8   LDA #$0000
00:E3EB  16   8   CLC
00:E3EC  16   8   ADC $05           ; Add the directional displacement to the current scroll.
00:E3EE  16   8   CLC
00:E3EF  16   8   ADC $0A           ; Apply the base step toward the right edge.
00:E3F1  16   8   CMP $18
00:E3F3  16   8   BMI $00:E3F7      ; Keep the candidate only on the near side of the request.
00:E3F5  16   8   LDA $18           ; Snap to the requested value.
00:E3F7  16   8   STA $10           ; Commit the effective right limit for later use.
```

### 00:E3F9

Advance the top limit, first branch.

```asm
; Source    M   X   Instruction       Interpretation
00:E3F9  16   8   LDA $20           ; Read the requested top limit.
00:E3FB  16   8   CMP $12
00:E3FD  16   8   BEQ $00:E43C      ; Skip the write entirely if this edge has settled.
00:E3FF  16   8   CMP $08
00:E401  16   8   BMI $00:E40E      ; A request below current scroll uses the target and player displacement.
00:E403  16   8   LDA $08
00:E405  16   8   CLC
00:E406  16   8   ADC $0A           ; Use current scroll plus the base step.
00:E408  16   8   CMP $20
00:E40A  16   8   BMI $00:E43A      ; Store this candidate if it has not crossed the request.
00:E40C  16   8   BRA $00:E438      ; Otherwise load the request itself.
```

### 00:E40E

Advance the top limit, target and displacement branch.

```asm
; Source    M   X   Instruction       Interpretation
00:E40E  16   8   LDA $09E0         ; Read player Y for the top screen target.
00:E411  16   8   SEC
00:E412  16   8   SBC $08
00:E414  16   8   SEC
00:E415  16   8   SBC $28           ; Subtract that target with fresh carry. Preserve the resulting carry.
00:E417  16   8   STA $0000         ; Write the residual to absolute scratch without changing carry.
00:E41A  16   8   ADC #$0002        ; Add two and the previous carry, wrapping at 16 bits.
00:E41D  16   8   CMP #$0004
00:E420  16   8   BCC $00:E438      ; Unsigned result below four selects the request directly.
00:E422  16   8   LDA $09E0
00:E425  16   8   SEC
00:E426  16   8   SBC $09FC         ; Compute current minus previous player Y.
00:E429  16   8   BMI $00:E42E      ; Keep the negative part of that displacement, replacing the other direction with zero.
00:E42B  16   8   LDA #$0000
00:E42E  16   8   CLC
00:E42F  16   8   ADC $08           ; Add the directional displacement to the current scroll.
00:E431  16   8   SEC
00:E432  16   8   SBC $0A           ; Apply the base step toward the top edge.
00:E434  16   8   CMP $20
00:E436  16   8   BPL $00:E43A      ; Keep the candidate only on the near side of the request.
00:E438  16   8   LDA $20           ; Snap to the requested value.
00:E43A  16   8   STA $12           ; Commit the effective top limit for later use.
```

### 00:E43C

Advance the bottom limit, first branch.

```asm
; Source    M   X   Instruction       Interpretation
00:E43C  16   8   LDA $26           ; Read the requested bottom limit.
00:E43E  16   8   CMP $14
00:E440  16   8   BEQ $00:E47F      ; Skip the write entirely if this edge has settled.
00:E442  16   8   CMP $08
00:E444  16   8   BPL $00:E451      ; A request at or above current scroll uses the target and player displacement.
00:E446  16   8   LDA $08
00:E448  16   8   SEC
00:E449  16   8   SBC $0A           ; Use current scroll minus the base step.
00:E44B  16   8   CMP $26
00:E44D  16   8   BPL $00:E47D      ; Store this candidate if it has not crossed the request.
00:E44F  16   8   BRA $00:E47B      ; Otherwise load the request itself.
```

### 00:E451

Advance the bottom limit, target and displacement branch.

```asm
; Source    M   X   Instruction       Interpretation
00:E451  16   8   LDA $09E0         ; Read player Y for the bottom screen target.
00:E454  16   8   SEC
00:E455  16   8   SBC $08
00:E457  16   8   SEC
00:E458  16   8   SBC $2A           ; Subtract that target with fresh carry. Preserve the resulting carry.
00:E45A  16   8   STA $0000         ; Write the residual to absolute scratch without changing carry.
00:E45D  16   8   ADC #$0002        ; Add two and the previous carry, wrapping at 16 bits.
00:E460  16   8   CMP #$0004
00:E463  16   8   BCC $00:E47B      ; Unsigned result below four selects the request directly.
00:E465  16   8   LDA $09E0
00:E468  16   8   SEC
00:E469  16   8   SBC $09FC         ; Compute current minus previous player Y.
00:E46C  16   8   BPL $00:E471      ; Keep the positive part of that displacement, replacing the other direction with zero.
00:E46E  16   8   LDA #$0000
00:E471  16   8   CLC
00:E472  16   8   ADC $08           ; Add the directional displacement to the current scroll.
00:E474  16   8   CLC
00:E475  16   8   ADC $0A           ; Apply the base step toward the bottom edge.
00:E477  16   8   CMP $26
00:E479  16   8   BMI $00:E47D      ; Keep the candidate only on the near side of the request.
00:E47B  16   8   LDA $26           ; Snap to the requested value.
00:E47D  16   8   STA $14           ; Commit the effective bottom limit for later use.
```

### 00:E47F

Return after all four edges.

```asm
; Source    M   X   Instruction       Interpretation
00:E47F  16   8   RTS               ; Both changed and unchanged bottom paths reach this return.
```

## Sources

- `docs/parity/x23-movies/README.md`
- `docs/parity/x23-movies/camera-limits.csv`
- `XSharp/Engine/Entities/NativeCameraBoundsControl.cs`

## Open questions

- Static US ROM review and an offline comparison using measured inputs. No new emulation, input-only replay, transition timing for skipped samples or PPU validation.
- The optional offset paths, exceptional bottom-edge call $04:D06A, helpers $B87B/$B889 and nonzero secondary modes need separate runtime coverage. The comparison uses ordinary non-wrapping stage coordinates.
- The tables have no local range checks. Offsets other than the reviewed entries and other writers of mode, speed and thresholds were not audited.
