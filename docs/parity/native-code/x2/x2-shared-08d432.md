# X2 — Slope bases, nested floor sampling and half-pixel motion

Entry `$08:D432` at file offset `$045432` in the unheadered image. X2 USA. The floor JSR at $08:D18E takes an even X index into $08:D1AA. Both material codes $39 and $3A share this routine with M8 X16, D=0 and DBR=$06. It moves the actor up one tile less the extra reach and samples again. A center probe sends the upper cell through the same floor dispatcher with depth $80 and forces success on the outer return. A side probe instead restores integer Y, derives ice from the upper cell, direction and belt from the lower cell, and finishes the floor correction. The nested call can overwrite scratch and contact flags. Binary arithmetic throughout.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $0000 | 2 | Temporary reach or resampled depth. | `08:D436`, `08:D438`, `08:D440`, `08:D465`, `08:D475`, `08:D4D1`, `08:D4D3`, `08:D4E0` |
| Low WRAM | $0008 | 1 | Bit 7 selects the center. The low seven bits carry extra reach. | `08:D432`, `08:D45F`, `08:D463`, `08:D4D7` |
| Low WRAM | $000E | 1 | Resampled within-tile depth or the forced value 128 for nested center lookup. | `08:D44E`, `08:D4C5`, `08:D4CF` |
| Low WRAM | $0018 | 1 | Material byte, initially lower and then upper. Zero extension for a positive belt. | `08:D44A`, `08:D453`, `08:D47B`, `08:D561` |
| Low WRAM | $001A | 1 | Saved lower material, controls direction and belt. | `08:D44C`, `08:D484`, `08:D4AE`, `08:D4B2` |
| Low WRAM | $0028 | 2 | Doubled floor dispatch index. Replaced before center recursion. | `08:D18C`, `08:D45D` |
| Low WRAM | $002C | 2 | Recover the actor after X held the dispatch offset. | `08:D43C`, `08:D46D`, `08:D4CD` |
| Low WRAM | $1F2E | 1 | Nonzero enables side drift when the upper material has bit 7 set. | `08:D47F`, `08:D482` |
| Actor saved at $002C | +$08 | 2 | Integer origin Y. Side restores the temporary shift before the final correction. | `08:D43E`, `08:D446`, `08:D46F`, `08:D477`, `08:D4DD`, `08:D4E2` |
| Actor saved at $002C | +$2E | 1 | Last sampled material, upper cell here. | `08:D451` |
| Actor saved at $002C | +$2F | 1 | Auxiliary contact byte cleared on corrected side success. | `08:D4E6` |
| Actor saved at $002C | +$A7 | 2 | Signed slope drift, adjusted by 64 on gated side contacts. | `08:D48E`, `08:D49D`, `08:D4AA` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `08:D218` | `65 D5` | `08` | `08:D565` | `08:D18E` | Low material code $37. |
| `08:D21A` | `57 D5` | `08` | `08:D557` | `08:D18E` | Low material code $38. |
| `08:D21C` | `32 D4` | `08` | `08:D432` | `08:D18E` | Low material code $39. |
| `08:D21E` | `32 D4` | `08` | `08:D432` | `08:D18E` | Low material code $3A. |
| `08:D44F` | `6F CB` | `08` | `08:CB6F` | `08:D44E` | Resample with the normal actor offsets. This replaces $0E. |
| `08:D4BB` | `57 D5` | `08` | `08:D557` | `08:D4BA` | Tail-call the positive half-pixel floor handler. |
| `08:D4BE` | `65 D5` | `08` | `08:D565` | `08:D4BD` | Tail-call $08:D565, which corrects Y and sends −128 to $08:D573. |
| `08:D4C1` | `CD D4` | `08` | `08:D4CD` | `08:D4C0` | Keep any adjusted drift for the player pass. |
| `08:D4C8` | `70 D1` | `08` | `08:D170` | `08:D4C7` | Re-enter with the upper material index. A second base can recurse. |
| `08:D558` | `42 D2` | `08` | `08:D242` | `08:D557` | Correct Y with $08:D242. In player context this also clears +$A7. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 08:D18C

Existing indexed call site for the base and conveyor slots

```asm
; Source    M   X   Instruction       Interpretation
08:D18C   8  16   LDX $28           ; Load twice the low six bits of the sampled material.
08:D18E   8  16   JSR ($D1AA,X)     ; Invoke the program-bank pointer. $08:D191 tests Z on return.
```

### 08:D432

Resample one row above the lower material

```asm
; Source    M   X   Instruction       Interpretation
08:D432   8  16   LDA $08           ; Read extra reach and the center bit.
08:D434   8  16   AND #$7F          ; Remove the center bit from the arithmetic.
08:D436   8  16   STA $00           ; Zero extend the reach in $0000.
08:D438   8  16   STZ $01
08:D43A   8  16   REP #$21          ; Widen A, clear C.
08:D43C  16  16   LDX $2C           ; Recover the actor pointer instead of the material index.
08:D43E  16  16   LDA $08,X
08:D440  16  16   ADC $00           ; Add the reach to integer Y.
08:D442  16  16   SEC
08:D443  16  16   SBC #$0010        ; Move one tile upward.
08:D446  16  16   STA $08,X         ; The temporary origin allows the nominal foot to sample Y−16.
08:D448  16  16   SEP #$20
08:D44A   8  16   LDA $18           ; Copy the full lower material before the next read.
08:D44C   8  16   STA $1A
08:D44E   8  16   JSR $CB6F         ; Resample with the normal actor offsets. This replaces $0E.
08:D451   8  16   STA $2E,X         ; Publish the upper material at +$2E.
08:D453   8  16   STA $18           ; Keep the full byte for the side test.
08:D455   8  16   AND #$3F          ; Only its six low bits select the next handler.
08:D457   8  16   ASL A
08:D458   8  16   XBA               ; XBA and LDA zero the high byte of the doubled index.
08:D459   8  16   LDA #$00
08:D45B   8  16   XBA
08:D45C   8  16   TAY
08:D45D   8  16   STY $28           ; Store the new dispatch displacement as a word.
08:D45F   8  16   LDA $08           ; Read the original center flag.
08:D461   8  16   BMI $08:D4C3      ; N set takes the nested path, retaining the elevated Y.
```

### 08:D463

Side probe restores the origin and tests upper ice

```asm
; Source    M   X   Instruction       Interpretation
08:D463   8  16   LDA $08           ; Recover the reach separately from the new depth.
08:D465   8  16   AND #$7F
08:D467   8  16   STA $00
08:D469   8  16   STZ $01
08:D46B   8  16   REP #$21          ; Widen A with carry clear.
08:D46D  16  16   LDX $2C
08:D46F  16  16   LDA $08,X
08:D471  16  16   ADC #$0010        ; Undo the upward tile shift.
08:D474  16  16   SEC
08:D475  16  16   SBC $00           ; Remove the previously added extra reach.
08:D477  16  16   STA $08,X         ; Restore the integer origin for side correction.
08:D479  16  16   SEP #$20
08:D47B   8  16   BIT $18           ; BIT tests bit 7 of the newly sampled upper material.
08:D47D   8  16   BPL $08:D4AE      ; A non-icy upper cell bypasses drift.
08:D47F   8  16   LDA $1F2E         ; Low-WRAM player terrain gate.
08:D482   8  16   BEQ $08:D4AE      ; Z bypasses the drift adjustment.
08:D484   8  16   LDA $1A           ; Read the saved lower material to obtain direction.
08:D486   8  16   AND #$3F
08:D488   8  16   CMP #$3A          ; Low code $3A chooses positive motion.
08:D48A   8  16   REP #$21          ; REP clears C and preserves the compare Z flag.
08:D48C  16  16   BNE $08:D49D      ; Other base code takes the negative arm.
08:D48E  16  16   LDA $A7,X
08:D490  16  16   ADC #$0040        ; Add 64 units, a quarter pixel per visit.
08:D493  16  16   CMP #$0400        ; Test N of the wrapped comparison with 1024.
08:D496  16  16   BMI $08:D4AA      ; If still below the cap in the normal range, retain the sum.
08:D498  16  16   LDA #$0400        ; Otherwise use the positive cap.
08:D49B  16  16   BRA $08:D4AA      ; Join the drift store.
```

### 08:D49D

Negative side impulse and belt selection

```asm
; Source    M   X   Instruction       Interpretation
08:D49D  16  16   LDA $A7,X         ; Read the previous signed drift.
08:D49F  16  16   ADC #$FFC0        ; With C clear, subtract 64 modulo 65536.
08:D4A2  16  16   CMP #$FC00        ; Test N after subtracting $FC00.
08:D4A5  16  16   BPL $08:D4AA      ; N clear preserves the sum, including the lower limit.
08:D4A7  16  16   LDA #$FC00        ; Cap at −1024 for the ordinary signed range.
08:D4AA  16  16   STA $A7,X         ; Save before any additional belt correction.
08:D4AC  16  16   SEP #$20          ; Return to byte A.
08:D4AE   8  16   BIT $1A           ; Test bit 6 of the saved lower material.
08:D4B0   8  16   BVC $08:D4C0      ; V clear takes the ordinary side correction.
08:D4B2   8  16   LDA $1A
08:D4B4   8  16   AND #$3F          ; Retain only the lower code.
08:D4B6   8  16   CMP #$3A
08:D4B8   8  16   BNE $08:D4BD      ; $39 takes the existing negative half-pixel path.
08:D4BA   8  16   JMP $D557         ; Tail-call the positive half-pixel floor handler.
```

### 08:D4BD

Side moves left on a bit-six $39 base

```asm
; Source    M   X   Instruction       Interpretation
08:D4BD   8  16   JMP $D565         ; Tail-call $08:D565, which corrects Y and sends −128 to $08:D573.
```

### 08:D4C0

Side without belt movement

```asm
; Source    M   X   Instruction       Interpretation
08:D4C0   8  16   JMP $D4CD         ; Keep any adjusted drift for the player pass.
```

### 08:D4C3

Center re-enters the dispatcher

```asm
; Source    M   X   Instruction       Interpretation
08:D4C3   8  16   LDA #$80          ; Select artificial penetration 128.
08:D4C5   8  16   STA $0E           ; Replace the ordinary one-based within-tile coordinate.
08:D4C7   8  16   JSR $D170         ; Re-enter with the upper material index. A second base can recurse.
08:D4CA   8  16   LDA #$01          ; Force success irrespective of the nested zero flag.
08:D4CC   8  16   RTS               ; Return to the original floor caller.
```

### 08:D4CD

Ordinary side correction retains drift

```asm
; Source    M   X   Instruction       Interpretation
08:D4CD   8  16   LDX $2C           ; Restore X as the saved actor base.
08:D4CF   8  16   LDA $0E           ; Zero extend the upper sample depth at $0E.
08:D4D1   8  16   STA $00
08:D4D3   8  16   STZ $01
08:D4D5   8  16   REP #$21          ; Widen A and clear C.
08:D4D7  16  16   LDA $08
08:D4D9  16  16   AND #$007F        ; Strip the center bit from reach.
08:D4DC  16  16   CLC
08:D4DD  16  16   ADC $08,X         ; Add reach to integer Y.
08:D4DF  16  16   SEC
08:D4E0  16  16   SBC $00           ; Subtract the one-based depth.
08:D4E2  16  16   STA $08,X         ; Leave the Y fraction intact.
08:D4E4  16  16   SEP #$20
08:D4E6   8  16   STZ $2F,X         ; Clear +$2F. This path leaves +$A7 alone.
08:D4E8   8  16   LDA #$01          ; Return success with Z clear.
08:D4EA   8  16   RTS
```

### 08:D557

Positive belt entry shared with code $38

```asm
; Source    M   X   Instruction       Interpretation
08:D557   8  16   JSR $D242         ; Correct Y with $08:D242. In player context this also clears +$A7.
08:D55A   8  16   BEQ $08:D588      ; The current callee returns 1. A zero would skip displacement.
08:D55C   8  16   REP #$21          ; Widen A and discard carry.
08:D55E  16  16   LDA #$0080        ; Positive half-pixel in signed 1/256 pixel units.
08:D561  16  16   STZ $18           ; Use zero as the high extension.
08:D563  16  16   BRA $08:D573      ; Join $08:D573 for the 24-bit move and a fresh lateral check.
```

## Sources

- `docs/parity/native-code/x2/x2-terrain-slopes.md`
- `docs/parity/native-code/x2/x2-shared-08949c.md`
- `docs/parity/native-code/x2/x2-service-08ceb5.md`
- `docs/parity/native-code/x2/x2-service-08cb60.md`
- `docs/parity/native-code/x2/x2-service-08b9c8.md`
- `docs/parity/native-code/x2/x2-player-states.md`
- `docs/parity/native-code/x2/x2-wheel-gator.md`
- `docs/parity/native-code/x2/x2-shared-08d509.md`
- `docs/parity/native-code/x2/x2-pool-fa37-24.md`
- `docs/parity/native-code/x2/x2-air-dash.md`
- `docs/parity/native-code/x2/x2-additional-checkpoints-00.md`
- `docs/parity/native-code/x3/x3-terrain-motion.md`
- `tools/parity/native_pose_programs.py`
- `tools/parity/native_snail_slide.py`
- `tools/parity/test_x3_slope_motion.py`
- `XSharp/Engine/Entities/PlayerTerrainMotion.cs`
- `XSharp/Engine/Entities/Player.cs`
- `XSharpShared/Engine/Collision/CollisionData.cs`
- `XSharp.Tests/PlayerTerrainMotionTests.cs`
- `tools/parity/test_x2_bank08_ice.py`

## Open questions

- The 13 static foreground grids give 1,066 supported base cells. Exactly 960 have an unflagged slope directly above, 70 have an icy slope, 27 have $3B and eight have zero. One more base in stage 3 lies under another base. Exclude the two unsupported stage-nine map words $04FE and $0BFE. Stage 6 contains all 70 icy bases, eight $B9 and 62 $BA. No $37, $38 or bit-6 base is present in this scan. Synthetic controls keep the belt branches separate from the stage evidence.
- Place the actual $08:D14E sample at (1864,1681) in stage 3, nominal Y offset 16, extra reach 6 and X fraction 64. The center visits $39, $39, $01 with three calls and corrects Y to 1643. A side visit reads $39 twice but calls through the table once and ends at 1663. At (3080,993) the center instead sees $3A then $3B. Reusing $80 as penetration in the normal floor handler gives Y=839. Empty upper cells at (792,5569) in stage 7 and (2536,257) in stage 8 leave Y=5537 and 225 with floor bit 4 set despite inner rejection. These are forced penetrations, with ordinary reachability still open.
- At stage-six sample (1864,1281) the center reads $B9 then $81, correcting Y to 1259 and slope drift from 32 to −992. The side keeps Y at 1263 and changes the same drift to −32. At (648,657) with $BA then $84 the center reaches Y=627 and drift 1024. The side gives Y=639 and drift 96. Synthetic upper cells $05/$85 and lower $39/$3A/$79/$7A/$B9/$BA distinguish direction, ice, sign caps and optional ±128. With the player gate active the common belt correction clears the newly adjusted drift. The branch at $08:D55A is only seen falling through because $08:D242 returns A=1.
- In the neutral leftward Player.Tick comparison starting at X 1880.25 with bottom 1268.5 and prior terrain contact, both implementations reach bottom 1280.5 on visit 6. The ROM follows the upper shape $81 through $08:D4C3. The post-tick managed FootMaterial is $B9 and CollisionData.IsSlipperyFloor classifies it as level ice. On visit 7 the CPU applies the remaining slope movement −1016 before ordinary $3B clears +$A7. The engine transfers to iceFloorSpeed and applies −1000. The final positions differ by 16/256 pixel. X3 supplies a separate flat field and an extra decay pair. See the X3 stage-two route in test_x3_slope_motion.py.
