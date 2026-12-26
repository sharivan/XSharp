# X1 — Linked head, horizontal entrance and bounded pursuit

X1 USA v1.0, $82:BFEC at headerless file offset $013FEC. The parameter-one entrance loads a byte delay and crosses 90 pixels in sixty moves. The following pursuit uses a word delay, a horizontal margin selected by orientation, vertical limits for nonzero parameters and a 32-way bearing reduced to four velocity pairs per facing. Neither timer expiry nor a forced turn integrates another pursuit step.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Group $30 at $AF:BAB9 | +$0010 | 2 | Selector $08. Add the word to the group base for $AF:BB0B. Initial duration 6, marker $88 and image $10. | `82:C07F` |
| Group $30 at $AF:BAB9 | +$0000 | 2 | Selector $00. Add the word to the group base for $AF:BAEF. Initial duration 12, marker $00 and image $00. | `82:C08D`, `82:C0E0`, `82:C120` |
| D = $0E68 in the actor fixture | +$02 | 1 | Action. | `82:BE13`, `82:BFFB`, `82:C034` |
| D = $0E68 in the actor fixture | +$03 | 1 | Entrance step, then pursuit latch. | `82:BFCB`, `82:BFF2`, `82:BFFD`, `82:C004`, `82:C036`, `82:C092` |
| D = $0E68 in the actor fixture | +$05 | 2 | Integer X. | `82:C017` |
| D = $0E68 in the actor fixture | +$08 | 2 | Integer Y. | `82:C03D`, `82:C054`, `82:C0C4`, `82:C104` |
| D = $0E68 in the actor fixture | +$0B | 1 | Parameter. | `82:C039` |
| D = $0E68 in the actor fixture | +$1A | 2 | Horizontal speed. | `82:C0D5`, `82:C115` |
| D = $0E68 in the actor fixture | +$1C | 2 | Upward speed. | `82:C048`, `82:C050`, `82:C05F`, `82:C067`, `82:C0DA`, `82:C11A` |
| D = $0E68 in the actor fixture | +$27 | 1 | HP and hit indicator. | `82:C06F` |
| D = $0E68 in the actor fixture | +$33 | 1 | Orientation bit six. | `82:C010`, `82:C0A1` |
| D = $0E68 in the actor fixture | +$36 | 1 | Entrance byte countdown. | `82:BFEE`, `82:BFF5` |
| D = $0E68 in the actor fixture | +$36 | 2 | Separate pursuit word countdown at the same offset. | `82:C026`, `82:C096`, `82:C09A` |
| D = $0E68 in the actor fixture | +$3D | 1 | Temporary pose delay. | `82:C075`, `82:C083`, `82:C087` |
| D = $0E68 in the actor fixture | +$3E | 1 | Forced turn marker. | `82:C02E` |
| Low WRAM | $1E56 | 2 | Minimum X. | `82:C019` |
| Low WRAM | $1E58 | 2 | Maximum X. | `82:C021` |
| Low WRAM | $1E5A | 2 | Minimum Y. | `82:C043` |
| Low WRAM | $1E5C | 2 | Maximum Y. | `82:C05A` |
| Low WRAM | $0BB0 | 2 | Integer player Y. | `82:C0C1`, `82:C101` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `82:BE9F` | `CB BF` | `82` | `82:BFCB` | `82:BE15` | Action 0. |
| `82:C000` | `3E 82 82` | encoded | `82:823E` | `82:BFFF` | Move left 384 subpixels even on expiration. |
| `82:C009` | `92 C0` | `82` | `82:C092` | `82:C008` | Choose the pursuit velocity. |
| `82:C06C` | `0A 82 82` | encoded | `82:820A` | `82:C06B` | Integrate both signed velocities. |
| `82:C07A` | `A2 88 80` | encoded | `80:88A2` | `82:C079` | Position-dependent CPU command. |
| `82:C080` | `07 8F 84` | encoded | `84:8F07` | `82:C07F` | Group $30, pose eight. |
| `82:C08E` | `07 8F 84` | encoded | `84:8F07` | `82:C08D` | Restore pose zero on the eighth admitted movement. |
| `82:C09D` | `7C A0 84` | encoded | `84:A07C` | `82:C09C` | Get the 32-way bearing to the integer player origin. |
| `82:C0E1` | `07 8F 84` | encoded | `84:8F07` | `82:C0E0` | Pose zero. No integration during setup. |
| `82:C121` | `07 8F 84` | encoded | `84:8F07` | `82:C120` | Pose zero without movement. |
| `82:BFD0` | `D6 BF` | `82` | `82:BFD6` | `82:BFCD` | Offset $00. Initial speed. |
| `82:BFD2` | `EC BF` | `82` | `82:BFEC` | `82:BFCD` | Offset $02. Arm. |
| `82:BFD4` | `F5 BF` | `82` | `82:BFF5` | `82:BFCD` | Offset $04. Move. |
| `82:BEA1` | `04 C0` | `82` | `82:C004` | `82:BE15` | Action two, bounded pursuit. |
| `AF:A090` | `B9 BA AF` | encoded | `AF:BAB9` | `82:C07F` | Group $30. Each selector addresses a relative word from this base. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `86:CC3A` | `034C3A` | `82:C0D2`, `82:C0D7` | 2 | 4 | 2 + 2 | 8 | Operand `86:CC22`, first byte index 24. Right rows 6 and 7. The branch around heading eight excludes row eight. |
| `86:CC46` | `034C46` | `82:C0D2`, `82:C0D7` | 2 | 4 | 2 + 2 | 8 | Operand `86:CC22`, first byte index 36. Right rows 9 and 10. The branch around heading eight excludes row eight. |
| `86:CC4E` | `034C4E` | `82:C112`, `82:C117` | 2 | 4 | 2 + 2 | 8 | Operand `86:CBF6`, first byte index 88. Left rows 22 and 23. The branch around heading 24 excludes row 24. |
| `86:CC5A` | `034C5A` | `82:C112`, `82:C117` | 2 | 4 | 2 + 2 | 8 | Operand `86:CBF6`, first byte index 100. Left rows 25 and 26. The branch around heading 24 excludes row 24. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 82:BE13

Linked head $23, active lifecycle in x1-event-14. D is the regular actor, DBR $86, binary mode, M8 and X8.

```asm
; Source    M   X   Instruction       Interpretation
82:BE13   8   8   LDX $02           ; Even byte offset, not an ordinal.
82:BE15   8   8   JSR ($BE9F,X)     ; The selected action returns to $82:BE18 before terrain and movement history.
```

### 82:BFCB

Entrance. The initial speed and pose are in x1-event-14.

```asm
; Source    M   X   Instruction       Interpretation
82:BFCB   8   8   LDX $03
82:BFCD   8   8   JMP ($BFD0,X)     ; Three even offsets.
```

### 82:BFEC

Step two.

```asm
; Source    M   X   Instruction       Interpretation
82:BFEC   8   8   LDA #$3C
82:BFEE   8   8   STA $36           ; Load a byte delay of 60 without moving.
82:BFF0   8   8   LDA #$04
82:BFF2   8   8   STA $03           ; Choose step four.
82:BFF4   8   8   RTS
```

### 82:BFF5

Step four.

```asm
; Source    M   X   Instruction       Interpretation
82:BFF5   8   8   DEC $36           ; Decrement as a byte.
82:BFF7   8   8   BNE $82:BFFF
82:BFF9   8   8   LDA #$02
82:BFFB   8   8   STA $02           ; Switch to pursuit when it reaches zero.
82:BFFD   8   8   STZ $03
82:BFFF   8   8   JSL $82823E       ; Move left 384 subpixels even on expiration.
82:C003   8   8   RTS
```

### 82:C004

Action two.

```asm
; Source    M   X   Instruction       Interpretation
82:C004   8   8   LDX $03
82:C006   8   8   BNE $82:C00B      ; Nonzero byte latch enters movement.
82:C008   8   8   JMP $C092         ; Choose the pursuit velocity.
```

### 82:C00B

Movement window. REP #$21 selects a word accumulator and clears carry.

```asm
; Source    M   X   Instruction       Interpretation
82:C00B   8   8   REP #$21
82:C00D  16   8   LDA #$0060
82:C010  16   8   BIT $32           ; Read +$32 as a word. V takes bit six of the orientation byte +$33.
82:C012  16   8   BVS $82:C017      ; Bit set keeps +96.
82:C014  16   8   LDA #$FFA0        ; Otherwise choose -96.
82:C017  16   8   ADC $05           ; Add the current integer X.
82:C019  16   8   CMP $1E56
82:C01C  16   8   BCC $82:C02C      ; Unsigned below the minimum forces a turn.
82:C01E  16   8   SBC #$0100        ; The preceding successful comparison supplied carry for subtraction.
82:C021  16   8   CMP $1E58
82:C024  16   8   BCS $82:C02C      ; At or above maximum plus 256 also forces the turn, with word wrapping.
82:C026  16   8   DEC $36           ; Word decrement of +$36 and +$37. Only nonzero moves.
82:C028  16   8   BNE $82:C039
82:C02A  16   8   BRA $82:C030      ; Expiration does not raise the boundary marker.
```

### 82:C02C

Window violation or expiration.

```asm
; Source    M   X   Instruction       Interpretation
82:C02C  16   8   SEP #$20
82:C02E   8   8   INC $3E           ; Only a boundary rejection increments this byte.
82:C030   8   8   SEP #$20
82:C032   8   8   LDA #$04
82:C034   8   8   STA $02           ; Select action four and clear the latch. No displacement.
82:C036   8   8   STZ $03
82:C038   8   8   RTS
```

### 82:C039

Vertical guard for a nonzero parameter.

```asm
; Source    M   X   Instruction       Interpretation
82:C039  16   8   LDX $0B
82:C03B  16   8   BEQ $82:C069      ; Zero bypasses the guard.
82:C03D  16   8   LDA $08
82:C03F  16   8   CLC
82:C040  16   8   ADC #$FFB0        ; Subtract 80 from integer Y before comparing.
82:C043  16   8   CMP $1E5A
82:C046  16   8   BCS $82:C054      ; If at or above the unsigned lower bound, check the upper.
82:C048  16   8   LDA $1C
82:C04A  16   8   BMI $82:C069      ; Below the lower bound, a negative upward speed already points inward.
82:C04C  16   8   EOR #$FFFF
82:C04F  16   8   INC A
82:C050  16   8   STA $1C           ; Negate only a nonnegative speed.
82:C052  16   8   BRA $82:C069
```

### 82:C054

Upper guard.

```asm
; Source    M   X   Instruction       Interpretation
82:C054  16   8   LDA $08
82:C056  16   8   CLC
82:C057  16   8   ADC #$FFB0
82:C05A  16   8   CMP $1E5C
82:C05D  16   8   BCC $82:C069      ; Below the maximum keeps the rate.
82:C05F  16   8   LDA $1C
82:C061  16   8   BPL $82:C069      ; At equality and beyond, only a negative rate is reversed.
82:C063  16   8   EOR #$FFFF
82:C066  16   8   INC A
82:C067  16   8   STA $1C           ; Store the upward-positive result.
```

### 82:C069

In-bounds pursuit.

```asm
; Source    M   X   Instruction       Interpretation
82:C069  16   8   SEP #$20
82:C06B   8   8   JSL $82820A       ; Integrate both signed velocities.
82:C06F   8   8   LDA $27
82:C071   8   8   BPL $82:C083      ; HP byte sign selects a temporary pose and request.
82:C073   8   8   LDA #$08
82:C075   8   8   STA $3D           ; Arm eight.
82:C077   8   8   LDA #$36
82:C079   8   8   JSL $8088A2       ; Position-dependent CPU command.
82:C07D   8   8   LDA #$08
82:C07F   8   8   JSL $848F07       ; Group $30, pose eight.
82:C083   8   8   LDA $3D
82:C085   8   8   BEQ $82:C091
82:C087   8   8   DEC $3D           ; Decrement on the arming visit too.
82:C089   8   8   BNE $82:C091
82:C08B   8   8   LDA #$00
82:C08D   8   8   JSL $848F07       ; Restore pose zero on the eighth admitted movement.
82:C091   8   8   RTS
```

### 82:C092

Pursuit setup.

```asm
; Source    M   X   Instruction       Interpretation
82:C092   8   8   INC $03           ; Set the latch.
82:C094   8   8   LDA #$C8
82:C096   8   8   STA $36           ; Low timer byte 200.
82:C098   8   8   LDA #$00
82:C09A   8   8   STA $37           ; Clear the high byte.
82:C09C   8   8   JSL $84A07C       ; Get the 32-way bearing to the integer player origin.
82:C0A0   8   8   TAX
82:C0A1   8   8   BIT $33           ; V reads bit six.
82:C0A3   8   8   BVC $82:C0E5      ; Clear selects the left band.
82:C0A5   8   8   CMP #$06
82:C0A7   8   8   BCS $82:C0AB
82:C0A9   8   8   LDX #$06          ; Right-facing headings below six use row six.
82:C0AB   8   8   CMP #$0B
82:C0AD   8   8   BCC $82:C0B9      ; Six through ten normally retain the bearing.
82:C0AF   8   8   CMP #$18
82:C0B1   8   8   BCC $82:C0B7      ; Eleven through 23 choose ten.
82:C0B3   8   8   LDX #$06          ; 24 and above wrap to six.
82:C0B5   8   8   BRA $82:C0CC
```

### 82:C0B7

Right band, middle bearing.

```asm
; Source    M   X   Instruction       Interpretation
82:C0B7   8   8   LDX #$0A
82:C0B9   8   8   CMP #$08          ; Only heading eight needs a vertical tie break.
82:C0BB   8   8   BNE $82:C0CC
82:C0BD   8   8   LDX #$07          ; Choose seven if the player is above.
82:C0BF   8   8   REP #$10
82:C0C1   8  16   LDY $0BB0
82:C0C4   8  16   CPY $08           ; Both integer Y values are words.
82:C0C6   8  16   BCC $82:C0CA
82:C0C8   8  16   INX               ; Equal or lower player chooses nine.
82:C0C9   8  16   INX
82:C0CA   8  16   SEP #$10
```

### 82:C0CC

Right velocity writes.

```asm
; Source    M   X   Instruction       Interpretation
82:C0CC   8   8   TXA
82:C0CD   8   8   ASL A             ; Four bytes per row.
82:C0CE   8   8   ASL A
82:C0CF   8   8   TAX
82:C0D0   8   8   REP #$20
82:C0D2  16   8   LDA $CC22,X       ; Signed rightward word.
82:C0D5  16   8   STA $1A
82:C0D7  16   8   LDA $CC24,X       ; Signed upward word.
82:C0DA  16   8   STA $1C
82:C0DC  16   8   SEP #$20
82:C0DE   8   8   LDA #$00
82:C0E0   8   8   JSL $848F07       ; Pose zero. No integration during setup.
82:C0E4   8   8   RTS
```

### 82:C0E5

Left band.

```asm
; Source    M   X   Instruction       Interpretation
82:C0E5   8   8   CMP #$16
82:C0E7   8   8   BCS $82:C0F3      ; Headings 22 and above enter the upper clamp.
82:C0E9   8   8   CMP #$08
82:C0EB   8   8   BCS $82:C0F1      ; Eight through 21 choose 22.
82:C0ED   8   8   LDX #$1A          ; Lower headings wrap to 26.
82:C0EF   8   8   BRA $82:C10C
```

### 82:C0F1

Left middle bearing.

```asm
; Source    M   X   Instruction       Interpretation
82:C0F1   8   8   LDX #$16
82:C0F3   8   8   CMP #$1B
82:C0F5   8   8   BCC $82:C0F9      ; Keep 22 through 26 unless heading 24.
82:C0F7   8   8   LDX #$1A          ; 27 or more choose 26.
82:C0F9   8   8   CMP #$18
82:C0FB   8   8   BNE $82:C10C
82:C0FD   8   8   LDX #$17          ; A level or lower player selects 23.
82:C0FF   8   8   REP #$10
82:C101   8  16   LDY $0BB0
82:C104   8  16   CPY $08
82:C106   8  16   BCS $82:C10A
82:C108   8  16   INX               ; Above selects 25.
82:C109   8  16   INX
82:C10A   8  16   SEP #$10
```

### 82:C10C

Left velocity writes.

```asm
; Source    M   X   Instruction       Interpretation
82:C10C   8   8   TXA
82:C10D   8   8   ASL A             ; Four bytes per row. This path uses a different operand base.
82:C10E   8   8   ASL A
82:C10F   8   8   TAX
82:C110   8   8   REP #$20
82:C112  16   8   LDA $CBF6,X       ; Signed rightward word, negative throughout this band.
82:C115  16   8   STA $1A
82:C117  16   8   LDA $CBF8,X       ; Signed upward word.
82:C11A  16   8   STA $1C
82:C11C  16   8   SEP #$20
82:C11E   8   8   LDA #$00
82:C120   8   8   JSL $848F07       ; Pose zero without movement.
82:C124   8   8   RTS
```

## Sources

- `docs/parity/native-code/x1/x1-event-14.md`
- `docs/parity/native-code/x1/x1-event-12.md`
- `docs/parity/native-code/x1/x1-camera-scroll.md`
- `ROMExporter/MegaEDX/MMXCoreLoader.cs`
- `XSharp/Engine/IO/LevelEntityLoader.cs`
- `tools/parity/native_placements.py`
- `tools/parity/test_x1_bank81_effects.py`
- `tools/parity/test_x1_bank82_successors.py`

## Open questions

- Regression case. The parameter-one stage event yields X 6176. Visits 4 through 63 end at X 6086. Visit 64 sets (-376,+74) without moving, using upward-positive Y. With the requested bounds effective, the next 199 visits move. Visit 264 enters action four. In a separate fixture the word timer $0100 becomes $00FF and the newly armed hit pose counter is already seven.
- The reviewed X1 level paths do not expose this two-stage entrance and steering contract. Compare clamp decisions and the no-motion expiration independently of the actor's later terrain checks. Neither a continuous heading nor a horizontal zero-rise vector reproduces the two tie breaks.
- The angular probes supply player origins and effective bounds, leaving camera smoothing and follower scheduling outside the action checks. The negative HP test supplies a prior hit flag directly. No inference is made about corresponding controllers in X2 or X3.
