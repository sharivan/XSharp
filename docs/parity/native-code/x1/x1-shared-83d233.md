# X1 — Vile’s two Ride Armors, dash aliases, inherited punch timer and charged dash

X1 USA v1.0, $83:D233 at headerless file offset $01D233. The Intro table sends $0C and $0E to this same entry. The stage $09 table sends $08 and $0A to $83:EA9E (file $01EA9E). The decision and dash paths use the second of each pair. This review also covers the moving punch, recovery and delayed combo. D points at the actor, DBR is $86, M8/X8 and binary arithmetic on input and output. A temporary M16 BIT at +$32 gets facing from bit 6 of +$33. X remains eight bits in the local control paths.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor direct page | +$03 | 1 | One-shot setup byte for ordinary actions, or offset 0, 2, 4 for the combo. | `83:D233`, `83:D2A6`, `83:D2C0`, `83:D2F6`, `83:D303`, `83:D316`, `83:EA9E`, `83:EB11`, `83:EB2B`, `83:EB61`, `83:EB6E`, `83:EB81` |
| Actor direct page | +$0F | 1 | Marker bit 7 ends the recovery sequence on the following action visit. | `83:D2B2`, `83:EB1D` |
| Actor direct page | +$1A | 2 | Horizontal speed, ±1024 subpixels. The moving punch reuses the speed. | `83:D245`, `83:D324`, `83:EAB0`, `83:EB8F` |
| Actor direct page | +$1C | 2 | Upward speed cleared on floor loss. | `83:D26D`, `83:D26F`, `83:D2D6`, `83:D2D8`, `83:D34C`, `83:D34E`, `83:EAD8`, `83:EADA`, `83:EB41`, `83:EB43`, `83:EBB7`, `83:EBB9` |
| Actor direct page | +$2B | 1 | Previous floor and side contacts. Floor absence precedes either side check. | `83:D267`, `83:D2D0`, `83:D346`, `83:EAD2`, `83:EB3B`, `83:EBB1` |
| Actor direct page | +$31 | 1 | Dust success count. Reset when the dash speed is installed. | `83:D249`, `83:D328`, `83:EAB4`, `83:EB93` |
| Actor direct page | +$33 | 1 | Facing bit 6 supplies V through the word at +$32. | `83:D23E`, `83:D31D`, `83:EAA9`, `83:EB88` |
| Actor direct page | +$34 | 1 | Combo windup 60, dash movement budget 64. The moving punch inherits the remaining budget. | `83:D253`, `83:D25E`, `83:D2CC`, `83:D307`, `83:D310`, `83:D332`, `83:D342`, `83:EABE`, `83:EAC9`, `83:EB37`, `83:EB72`, `83:EB7B`, `83:EB9D`, `83:EBAD` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `83:D048` | `33 D2` | `83` | `83:D233` | `83:CFB6` | Intro $32 action $0C, dash alias. |
| `83:D04A` | `33 D2` | `83` | `83:D233` | `83:CFB6` | Intro $32 action $0E, ordinary dash. |
| `83:D04C` | `C0 D2` | `83` | `83:D2C0` | `83:CFB6` | Intro $32 action $10, moving punch. |
| `83:D04E` | `A6 D2` | `83` | `83:D2A6` | `83:CFB6` | Intro $32 action $12, recovery. |
| `83:D062` | `F6 D2` | `83` | `83:D2F6` | `83:CFB6` | Intro $32 action $26, combo. |
| `83:D2FB` | `01 D3` | `83` | `83:D301` | `83:D2F8` | Intro $32 combo entry. |
| `83:D2FD` | `10 D3` | `83` | `83:D310` | `83:D2F8` | Intro $32 combo windup. |
| `83:D2FF` | `3F D3` | `83` | `83:D33F` | `83:D2F8` | Intro $32 combo movement. |
| `83:D24E` | `A2 88 80` | encoded | `80:88A2` | `83:D24D` | Intro $32 command submission. |
| `83:D32D` | `A2 88 80` | encoded | `80:88A2` | `83:D32C` | Intro $32 command submission. |
| `83:D258` | `07 8F 84` | encoded | `84:8F07` | `83:D257` | Intro $32 start sequence. |
| `83:D2AF` | `07 8F 84` | encoded | `84:8F07` | `83:D2AE` | Intro $32 start sequence. |
| `83:D2C9` | `07 8F 84` | encoded | `84:8F07` | `83:D2C8` | Intro $32 start sequence. |
| `83:D30C` | `07 8F 84` | encoded | `84:8F07` | `83:D30B` | Intro $32 start sequence. |
| `83:D337` | `07 8F 84` | encoded | `84:8F07` | `83:D336` | Intro $32 start sequence. |
| `83:D25C` | `B3 CD` | `83` | `83:CDB3` | `83:D25B` | Intro $32 dust request. |
| `83:D340` | `B3 CD` | `83` | `83:CDB3` | `83:D33F` | Intro $32 dust request. |
| `83:D265` | `F1 86` | `83` | `83:86F1` | `83:D264` | Intro $32 reset action. |
| `83:D274` | `F1 86` | `83` | `83:86F1` | `83:D273` | Intro $32 reset action. |
| `83:D27D` | `F1 86` | `83` | `83:86F1` | `83:D27C` | Intro $32 reset action. |
| `83:D2B9` | `F1 86` | `83` | `83:86F1` | `83:D2B8` | Intro $32 reset action. |
| `83:D2DD` | `F1 86` | `83` | `83:86F1` | `83:D2DC` | Intro $32 reset action. |
| `83:D2E6` | `F1 86` | `83` | `83:86F1` | `83:D2E5` | Intro $32 reset action. |
| `83:D353` | `F1 86` | `83` | `83:86F1` | `83:D352` | Intro $32 reset action. |
| `83:D35C` | `F1 86` | `83` | `83:86F1` | `83:D35B` | Intro $32 reset action. |
| `83:D285` | `2B CB` | `83` | `83:CB2B` | `83:D284` | Intro $32 distance test. |
| `83:D28A` | `86 90 84` | encoded | `84:9086` | `83:D289` | Intro $32 random draw. |
| `83:D296` | `14 D7` | `83` | `83:D714` | `83:D295` | Intro $32 HP-gated proposal. |
| `83:D299` | `10 D7` | `83` | `83:D710` | `83:D298` | Intro $32 HP-gated proposal. |
| `83:D29C` | `3E 82 82` | encoded | `82:823E` | `83:D29B` | Intro $32 horizontal motion. |
| `83:D2EC` | `3E 82 82` | encoded | `82:823E` | `83:D2EB` | Intro $32 horizontal motion. |
| `83:D362` | `3E 82 82` | encoded | `82:823E` | `83:D361` | Intro $32 horizontal motion. |
| `83:D2A0` | `EA 8E 84` | encoded | `84:8EEA` | `83:D29F` | Intro $32 advance sequence. |
| `83:D2BC` | `EA 8E 84` | encoded | `84:8EEA` | `83:D2BB` | Intro $32 advance sequence. |
| `83:D2F0` | `EA 8E 84` | encoded | `84:8EEA` | `83:D2EF` | Intro $32 advance sequence. |
| `83:D33B` | `EA 8E 84` | encoded | `84:8EEA` | `83:D33A` | Intro $32 advance sequence. |
| `83:D366` | `EA 8E 84` | encoded | `84:8EEA` | `83:D365` | Intro $32 advance sequence. |
| `83:D2A4` | `55 D7` | `83` | `83:D755` | `83:D2A3` | Intro $32 late readiness check. |
| `83:D2F4` | `55 D7` | `83` | `83:D755` | `83:D2F3` | Intro $32 late readiness check. |
| `83:D36A` | `55 D7` | `83` | `83:D755` | `83:D369` | Intro $32 late readiness check. |
| `83:D2E9` | `6C CB` | `83` | `83:CB6C` | `83:D2E8` | Intro $32 temporary fist. |
| `83:D35F` | `6C CB` | `83` | `83:CB6C` | `83:D35E` | Intro $32 temporary fist. |
| `83:D291` | `0E D0` | `86` | `86:D00E` | `83:D290` | Intro $32 moving punch override table. |
| `83:E8CE` | `9E EA` | `83` | `83:EA9E` | `83:E868` | Fortress $67 action $08, dash alias. |
| `83:E8D0` | `9E EA` | `83` | `83:EA9E` | `83:E868` | Fortress $67 action $0A, ordinary dash. |
| `83:E8D2` | `2B EB` | `83` | `83:EB2B` | `83:E868` | Fortress $67 action $0C, moving punch. |
| `83:E8D4` | `11 EB` | `83` | `83:EB11` | `83:E868` | Fortress $67 action $0E, recovery. |
| `83:E8DE` | `61 EB` | `83` | `83:EB61` | `83:E868` | Fortress $67 action $18, combo. |
| `83:EB66` | `6C EB` | `83` | `83:EB6C` | `83:EB63` | Fortress $67 combo entry. |
| `83:EB68` | `7B EB` | `83` | `83:EB7B` | `83:EB63` | Fortress $67 combo windup. |
| `83:EB6A` | `AA EB` | `83` | `83:EBAA` | `83:EB63` | Fortress $67 combo movement. |
| `83:EAB9` | `A2 88 80` | encoded | `80:88A2` | `83:EAB8` | Fortress $67 command submission. |
| `83:EB98` | `A2 88 80` | encoded | `80:88A2` | `83:EB97` | Fortress $67 command submission. |
| `83:EAC3` | `07 8F 84` | encoded | `84:8F07` | `83:EAC2` | Fortress $67 start sequence. |
| `83:EB1A` | `07 8F 84` | encoded | `84:8F07` | `83:EB19` | Fortress $67 start sequence. |
| `83:EB34` | `07 8F 84` | encoded | `84:8F07` | `83:EB33` | Fortress $67 start sequence. |
| `83:EB77` | `07 8F 84` | encoded | `84:8F07` | `83:EB76` | Fortress $67 start sequence. |
| `83:EBA2` | `07 8F 84` | encoded | `84:8F07` | `83:EBA1` | Fortress $67 start sequence. |
| `83:EAC7` | `B3 CD` | `83` | `83:CDB3` | `83:EAC6` | Fortress $67 dust request. |
| `83:EBAB` | `B3 CD` | `83` | `83:CDB3` | `83:EBAA` | Fortress $67 dust request. |
| `83:EAD0` | `F1 86` | `83` | `83:86F1` | `83:EACF` | Fortress $67 reset action. |
| `83:EADF` | `F1 86` | `83` | `83:86F1` | `83:EADE` | Fortress $67 reset action. |
| `83:EAE8` | `F1 86` | `83` | `83:86F1` | `83:EAE7` | Fortress $67 reset action. |
| `83:EB24` | `F1 86` | `83` | `83:86F1` | `83:EB23` | Fortress $67 reset action. |
| `83:EB48` | `F1 86` | `83` | `83:86F1` | `83:EB47` | Fortress $67 reset action. |
| `83:EB51` | `F1 86` | `83` | `83:86F1` | `83:EB50` | Fortress $67 reset action. |
| `83:EBBE` | `F1 86` | `83` | `83:86F1` | `83:EBBD` | Fortress $67 reset action. |
| `83:EBC7` | `F1 86` | `83` | `83:86F1` | `83:EBC6` | Fortress $67 reset action. |
| `83:EAF0` | `2B CB` | `83` | `83:CB2B` | `83:EAEF` | Fortress $67 distance test. |
| `83:EAF5` | `86 90 84` | encoded | `84:9086` | `83:EAF4` | Fortress $67 random draw. |
| `83:EB01` | `82 EE` | `83` | `83:EE82` | `83:EB00` | Fortress $67 HP-gated proposal. |
| `83:EB04` | `7E EE` | `83` | `83:EE7E` | `83:EB03` | Fortress $67 HP-gated proposal. |
| `83:EB07` | `3E 82 82` | encoded | `82:823E` | `83:EB06` | Fortress $67 horizontal motion. |
| `83:EB57` | `3E 82 82` | encoded | `82:823E` | `83:EB56` | Fortress $67 horizontal motion. |
| `83:EBCD` | `3E 82 82` | encoded | `82:823E` | `83:EBCC` | Fortress $67 horizontal motion. |
| `83:EB0B` | `EA 8E 84` | encoded | `84:8EEA` | `83:EB0A` | Fortress $67 advance sequence. |
| `83:EB27` | `EA 8E 84` | encoded | `84:8EEA` | `83:EB26` | Fortress $67 advance sequence. |
| `83:EB5B` | `EA 8E 84` | encoded | `84:8EEA` | `83:EB5A` | Fortress $67 advance sequence. |
| `83:EBA6` | `EA 8E 84` | encoded | `84:8EEA` | `83:EBA5` | Fortress $67 advance sequence. |
| `83:EBD1` | `EA 8E 84` | encoded | `84:8EEA` | `83:EBD0` | Fortress $67 advance sequence. |
| `83:EB0F` | `C3 EE` | `83` | `83:EEC3` | `83:EB0E` | Fortress $67 late readiness check. |
| `83:EB5F` | `C3 EE` | `83` | `83:EEC3` | `83:EB5E` | Fortress $67 late readiness check. |
| `83:EBD5` | `C3 EE` | `83` | `83:EEC3` | `83:EBD4` | Fortress $67 late readiness check. |
| `83:EB54` | `6C CB` | `83` | `83:CB6C` | `83:EB53` | Fortress $67 temporary fist. |
| `83:EBCA` | `6C CB` | `83` | `83:CB6C` | `83:EBC9` | Fortress $67 temporary fist. |
| `83:EAFC` | `EC D7` | `86` | `86:D7EC` | `83:EAFB` | Fortress $67 moving punch override table. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `86:D00E` | `03500E` | `83:D290` | 8 | 1 | 1 | 8 | Intro $32 dash proximity choices. AND #$07 and TAX supply the bounded byte index. All eight cases are exercised. |
| `86:D7EC` | `0357EC` | `83:EAFB` | 8 | 1 | 1 | 8 | Fortress $67 dash proximity choices. AND #$07 and TAX supply the bounded byte index. All eight cases are exercised. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 83:CFB4

Intro $32 action selector.

```asm
; Source    M   X   Instruction       Interpretation
83:CFB4   8   8   LDX $02           ; Read the even action offset.
83:CFB6   8   8   JSR ($D03C,X)     ; Select a bank $83 word without scaling.
```

### 83:D233

Intro $32 ordinary dash entry.

```asm
; Source    M   X   Instruction       Interpretation
83:D233   8   8   LDX $03           ; Zero substep initializes the speed and countdown.
83:D235   8   8   BNE $83:D25B      ; Later visits retain both values.
83:D237   8   8   INC $03           ; The active substep is one.
83:D239   8   8   REP #$20          ; Widen only A.
83:D23B  16   8   LDA #$0400        ; Prepare +1024 subpixels, four pixels per step.
83:D23E  16   8   BIT $32           ; BIT reads +$32 and +$33. V is the right-facing bit.
83:D240  16   8   BVS $83:D245      ; Right keeps the positive velocity.
83:D242  16   8   LDA #$FC00        ; Left uses −1024.
83:D245  16   8   STA $1A           ; Store the signed speed.
83:D247  16   8   SEP #$20          ; Back to byte operations.
83:D249   8   8   STZ $31           ; Reset the successful dust allocation counter.
83:D24B   8   8   LDA #$3B
83:D24D   8   8   JSL $8088A2       ; Queue command $3B once.
83:D251   8   8   LDA #$40          ; Reload 64 before the first movement test.
83:D253   8   8   STA $34
83:D255   8   8   LDA #$06
83:D257   8   8   JSL $848F07       ; Start selector six and fall directly into the active loop.
```

### 83:D25B

Intro $32 ordinary dash clock.

```asm
; Source    M   X   Instruction       Interpretation
83:D25B   8   8   JSR $CDB3         ; Request dust through the terrain, budget and clock gate before testing expiry.
83:D25E   8   8   DEC $34           ; Decrement on the setup visit and every later update.
83:D260   8   8   BNE $83:D267      ; A nonzero count permits contact tests.
83:D262   8   8   LDA #$12          ; Zero selects recovery $12.
83:D264   8   8   JMP $86F1         ; Return before moving. A full run permits 63 moves.
```

### 83:D267

Intro $32 floor gate precedes the wall test.

```asm
; Source    M   X   Instruction       Interpretation
83:D267   8   8   LDA $2B           ; Read latched contact.
83:D269   8   8   BIT #$04          ; Check floor bit 2.
83:D26B   8   8   BNE $83:D276      ; Grounded proceeds to side contact.
83:D26D   8   8   STZ $1C           ; Clear both bytes of upward speed.
83:D26F   8   8   STZ $1D
83:D271   8   8   LDA #$14          ; No floor selects fall $14.
83:D273   8   8   JMP $86F1         ; Clear the substep on the transition.
```

### 83:D276

Intro $32 side contact.

```asm
; Source    M   X   Instruction       Interpretation
83:D276   8   8   BIT #$03          ; Bits 0 and 1 are the two sides.
83:D278   8   8   BEQ $83:D27F      ; Clear sides permit the distance test.
83:D27A   8   8   LDA #$0A          ; Choose jump $0A. This exit does not set the near-decision reversal flag.
83:D27C   8   8   JMP $86F1         ; Keep the stored horizontal speed.
```

### 83:D27F

Intro $32 near draw uses the separation before moving.

```asm
; Source    M   X   Instruction       Interpretation
83:D27F   8   8   LDA #$00
83:D281   8   8   XBA               ; Zero the hidden high byte before loading the threshold.
83:D282   8   8   LDA #$20          ; Use a distance of 32 pixels.
83:D284   8   8   JSR $CB2B         ; $83:CB2B compares the absolute integer displacement with the full accumulator.
83:D287   8   8   BCS $83:D29B      ; Carry set includes exactly 32. Move before another test.
83:D289   8   8   JSL $849086       ; Below 32, draw once even at low HP.
83:D28D   8   8   AND #$07          ; Index the third eight-byte table by low three bits.
83:D28F   8   8   TAX
83:D290   8   8   LDA $D00E,X       ; Only index five is nonzero.
83:D293   8   8   BNE $83:D298      ; With Z clear, propose the moving punch.
83:D295   8   8   JMP $D714         ; Propose normal punch $08 via the HP gate in x1-shared-83d0da.
```

### 83:D298

Intro $32 moving punch proposal.

```asm
; Source    M   X   Instruction       Interpretation
83:D298   8   8   JMP $D710         ; Use the other HP-gated proposal. No movement occurs this visit.
```

### 83:D710

Intro $32 alternate HP-gated proposal.

```asm
; Source    M   X   Instruction       Interpretation
83:D710   8   8   LDX #$10          ; Propose moving punch $10.
83:D712   8   8   BRA $83:D716      ; The shared HP test can replace this with retreat $18.
```

### 83:D29B

Intro $32 ordinary dash movement.

```asm
; Source    M   X   Instruction       Interpretation
83:D29B   8   8   JSL $82823E       ; Add the signed velocity and preserve the fractional origin.
83:D29F   8   8   JSL $848EEA       ; Advance animation only after horizontal integration.
83:D2A3   8   8   JMP $D755         ; Test player readiness on this path.
```

### 83:D2A6

Intro $32 post-dash recovery.

```asm
; Source    M   X   Instruction       Interpretation
83:D2A6   8   8   LDX $03           ; Check for first entry.
83:D2A8   8   8   BNE $83:D2B2      ; Later calls read the existing marker.
83:D2AA   8   8   INC $03           ; Set substep one.
83:D2AC   8   8   LDA #$07          ; Initialize selector seven.
83:D2AE   8   8   JSL $848F07
83:D2B2   8   8   LDA $0F           ; Check bit 7 before advancing.
83:D2B4   8   8   BPL $83:D2BB      ; A nonterminal marker permits another animation step.
83:D2B6   8   8   LDA #$04          ; After eight advances, visit nine requests decision $04.
83:D2B8   8   8   JMP $86F1         ; Return directly without the readiness test.
```

### 83:D2BB

Intro $32 ongoing recovery.

```asm
; Source    M   X   Instruction       Interpretation
83:D2BB   8   8   JSL $848EEA       ; Advance once.
83:D2BF   8   8   RTS               ; Defer checking the new marker until next visit.
```

### 83:D2C0

Intro $32 moving punch inherits the remaining ordinary dash timer.

```asm
; Source    M   X   Instruction       Interpretation
83:D2C0   8   8   LDX $03           ; Check substep.
83:D2C2   8   8   BNE $83:D2CC      ; Already active skips sequence setup.
83:D2C4   8   8   INC $03           ; Persist one.
83:D2C6   8   8   LDA #$08          ; Start selector eight without resetting speed or +$34.
83:D2C8   8   8   JSL $848F07
83:D2CC   8   8   DEC $34           ; Decrement the surviving count. There is no dust request in this path.
83:D2CE   8   8   BEQ $83:D2E3      ; Expiry takes priority over floor and wall contacts.
83:D2D0   8   8   LDA $2B           ; Read the latched contacts.
83:D2D2   8   8   BIT #$04
83:D2D4   8   8   BNE $83:D2DF      ; With a floor, test the sides.
83:D2D6   8   8   STZ $1C           ; Clear upward speed on floor loss.
83:D2D8   8   8   STZ $1D
83:D2DA   8   8   LDA #$14          ; Select fall $14.
83:D2DC   8   8   JMP $86F1         ; Clear the substep.
```

### 83:D2DF

Intro $32 moving punch side gate.

```asm
; Source    M   X   Instruction       Interpretation
83:D2DF   8   8   BIT #$03          ; Test both wall bits.
83:D2E1   8   8   BEQ $83:D2E8      ; No side permits a punch before movement.
83:D2E3   8   8   LDA #$12          ; Timeout or side contact selects recovery $12.
83:D2E5   8   8   JMP $86F1         ; Return without displacement.
```

### 83:D2E8

Intro $32 moving punch active step.

```asm
; Source    M   X   Instruction       Interpretation
83:D2E8   8   8   JSR $CB6C         ; Resolve the temporary fist using the position and marker on entry.
83:D2EB   8   8   JSL $82823E       ; Only now integrate X.
83:D2EF   8   8   JSL $848EEA       ; Advance animation.
83:D2F3   8   8   JMP $D755         ; Test player readiness.
```

### 83:D2F6

Intro $32 combo substep selector.

```asm
; Source    M   X   Instruction       Interpretation
83:D2F6   8   8   LDX $03           ; Read the current even substep.
83:D2F8   8   8   JMP ($D2FB,X)     ; Use the program bank for all three short pointers.
```

### 83:D301

Intro $32 combo visit one.

```asm
; Source    M   X   Instruction       Interpretation
83:D301   8   8   LDA #$02          ; Set substep two.
83:D303   8   8   STA $03
83:D305   8   8   LDA #$3C          ; Store 60, without decrementing yet.
83:D307   8   8   STA $34
83:D309   8   8   LDA #$16          ; Initialize selector $16.
83:D30B   8   8   JSL $848F07
83:D30F   8   8   RTS               ; Return before movement or capture checks.
```

### 83:D310

Intro $32 combo countdown and launch.

```asm
; Source    M   X   Instruction       Interpretation
83:D310   8   8   DEC $34           ; The first decrement occurs on visit two.
83:D312   8   8   BNE $83:D33A      ; Nonzero advances the windup sequence exactly once.
83:D314   8   8   LDA #$04          ; On visit 61, set substep four.
83:D316   8   8   STA $03
83:D318   8   8   REP #$20          ; Use a word for signed speed and the facing test.
83:D31A  16   8   LDA #$0400        ; Prepare +1024.
83:D31D  16   8   BIT $32           ; V receives +$33 bit 6.
83:D31F  16   8   BVS $83:D324      ; Right retains the positive speed.
83:D321  16   8   LDA #$FC00        ; Left substitutes −1024.
83:D324  16   8   STA $1A           ; Commit the speed before movement starts.
83:D326  16   8   SEP #$20
83:D328   8   8   STZ $31           ; Reset the dust counter.
83:D32A   8   8   LDA #$3B
83:D32C   8   8   JSL $8088A2       ; Submit command $3B.
83:D330   8   8   LDA #$40          ; Store 64, preserving the full count until next visit.
83:D332   8   8   STA $34
83:D334   8   8   LDA #$15          ; Initialize selector $15.
83:D336   8   8   JSL $848F07       ; The new sequence also reaches the common advance below.
```

### 83:D33A

Intro $32 shared animation advance.

```asm
; Source    M   X   Instruction       Interpretation
83:D33A   8   8   JSL $848EEA       ; Visit 61 returns with marker $40 and duration one.
83:D33E   8   8   RTS               ; The first possible movement is on visit 62.
```

### 83:D33F

Intro $32 combo movement clock and floor.

```asm
; Source    M   X   Instruction       Interpretation
83:D33F   8   8   JSR $CDB3         ; Try dust before the timer check, even on the last visit.
83:D342   8   8   DEC $34           ; Consume one count per visit.
83:D344   8   8   BEQ $83:D359      ; Zero selects recovery before testing the floor.
83:D346   8   8   LDA $2B           ; Read latched contacts.
83:D348   8   8   BIT #$04
83:D34A   8   8   BNE $83:D355      ; Grounded takes the side test.
83:D34C   8   8   STZ $1C           ; Clear upward speed on floor loss.
83:D34E   8   8   STZ $1D
83:D350   8   8   LDA #$14          ; Request fall $14.
83:D352   8   8   JMP $86F1         ; Return without moving.
```

### 83:D355

Intro $32 combo side gate.

```asm
; Source    M   X   Instruction       Interpretation
83:D355   8   8   BIT #$03          ; Either side ends the attack.
83:D357   8   8   BEQ $83:D35E      ; No side contact permits one step.
83:D359   8   8   LDA #$12          ; Select recovery $12.
83:D35B   8   8   JMP $86F1         ; Skip movement and the player check.
```

### 83:D35E

Intro $32 combo contact, movement and presentation order.

```asm
; Source    M   X   Instruction       Interpretation
83:D35E   8   8   JSR $CB6C         ; Test the fist before moving. There is no near RNG selection here.
83:D361   8   8   JSL $82823E       ; Add the stored velocity.
83:D365   8   8   JSL $848EEA       ; Advance the sequence.
83:D369   8   8   JMP $D755         ; Check capture last on the moving path.
```

### 83:E866

Fortress $67 action selector.

```asm
; Source    M   X   Instruction       Interpretation
83:E866   8   8   LDX $02           ; Read the even action offset.
83:E868   8   8   JSR ($E8C6,X)     ; Select a bank $83 word without scaling.
```

### 83:EA9E

Fortress $67 ordinary dash entry.

```asm
; Source    M   X   Instruction       Interpretation
83:EA9E   8   8   LDX $03           ; Zero substep initializes the speed and countdown.
83:EAA0   8   8   BNE $83:EAC6      ; Later visits retain both values.
83:EAA2   8   8   INC $03           ; The active substep is one.
83:EAA4   8   8   REP #$20          ; Widen only A.
83:EAA6  16   8   LDA #$0400        ; Prepare +1024 subpixels, four pixels per step.
83:EAA9  16   8   BIT $32           ; BIT reads +$32 and +$33. V is the right-facing bit.
83:EAAB  16   8   BVS $83:EAB0      ; Right keeps the positive velocity.
83:EAAD  16   8   LDA #$FC00        ; Left uses −1024.
83:EAB0  16   8   STA $1A           ; Store the signed speed.
83:EAB2  16   8   SEP #$20          ; Back to byte operations.
83:EAB4   8   8   STZ $31           ; Reset the successful dust allocation counter.
83:EAB6   8   8   LDA #$3B
83:EAB8   8   8   JSL $8088A2       ; Queue command $3B once.
83:EABC   8   8   LDA #$40          ; Reload 64 before the first movement test.
83:EABE   8   8   STA $34
83:EAC0   8   8   LDA #$06
83:EAC2   8   8   JSL $848F07       ; Start selector six and fall directly into the active loop.
```

### 83:EAC6

Fortress $67 ordinary dash clock.

```asm
; Source    M   X   Instruction       Interpretation
83:EAC6   8   8   JSR $CDB3         ; Request dust through the terrain, budget and clock gate before testing expiry.
83:EAC9   8   8   DEC $34           ; Decrement on the setup visit and every later update.
83:EACB   8   8   BNE $83:EAD2      ; A nonzero count permits contact tests.
83:EACD   8   8   LDA #$0E          ; Zero selects recovery $0E.
83:EACF   8   8   JMP $86F1         ; Return before moving. A full run permits 63 moves.
```

### 83:EAD2

Fortress $67 floor gate precedes the wall test.

```asm
; Source    M   X   Instruction       Interpretation
83:EAD2   8   8   LDA $2B           ; Read latched contact.
83:EAD4   8   8   BIT #$04          ; Check floor bit 2.
83:EAD6   8   8   BNE $83:EAE1      ; Grounded proceeds to side contact.
83:EAD8   8   8   STZ $1C           ; Clear both bytes of upward speed.
83:EADA   8   8   STZ $1D
83:EADC   8   8   LDA #$10          ; No floor selects fall $10.
83:EADE   8   8   JMP $86F1         ; Clear the substep on the transition.
```

### 83:EAE1

Fortress $67 side contact.

```asm
; Source    M   X   Instruction       Interpretation
83:EAE1   8   8   BIT #$03          ; Bits 0 and 1 are the two sides.
83:EAE3   8   8   BEQ $83:EAEA      ; Clear sides permit the distance test.
83:EAE5   8   8   LDA #$06          ; Choose jump $06. This exit does not set the near-decision reversal flag.
83:EAE7   8   8   JMP $86F1         ; Keep the stored horizontal speed.
```

### 83:EAEA

Fortress $67 near draw uses the separation before moving.

```asm
; Source    M   X   Instruction       Interpretation
83:EAEA   8   8   LDA #$00
83:EAEC   8   8   XBA               ; Zero the hidden high byte before loading the threshold.
83:EAED   8   8   LDA #$20          ; Use a distance of 32 pixels.
83:EAEF   8   8   JSR $CB2B         ; $83:CB2B compares the absolute integer displacement with the full accumulator.
83:EAF2   8   8   BCS $83:EB06      ; Carry set includes exactly 32. Move before another test.
83:EAF4   8   8   JSL $849086       ; Below 32, draw once even at low HP.
83:EAF8   8   8   AND #$07          ; Index the third eight-byte table by low three bits.
83:EAFA   8   8   TAX
83:EAFB   8   8   LDA $D7EC,X       ; Only index five is nonzero.
83:EAFE   8   8   BNE $83:EB03      ; With Z clear, propose the moving punch.
83:EB00   8   8   JMP $EE82         ; Propose normal punch $04 via the HP gate in x1-shared-83d0da.
```

### 83:EB03

Fortress $67 moving punch proposal.

```asm
; Source    M   X   Instruction       Interpretation
83:EB03   8   8   JMP $EE7E         ; Use the other HP-gated proposal. No movement occurs this visit.
```

### 83:EE7E

Fortress $67 alternate HP-gated proposal.

```asm
; Source    M   X   Instruction       Interpretation
83:EE7E   8   8   LDX #$0C          ; Propose moving punch $0C.
83:EE80   8   8   BRA $83:EE84      ; The shared HP test can replace this with retreat $14.
```

### 83:EB06

Fortress $67 ordinary dash movement.

```asm
; Source    M   X   Instruction       Interpretation
83:EB06   8   8   JSL $82823E       ; Add the signed velocity and preserve the fractional origin.
83:EB0A   8   8   JSL $848EEA       ; Advance animation only after horizontal integration.
83:EB0E   8   8   JMP $EEC3         ; Test player readiness on this path.
```

### 83:EB11

Fortress $67 post-dash recovery.

```asm
; Source    M   X   Instruction       Interpretation
83:EB11   8   8   LDX $03           ; Check for first entry.
83:EB13   8   8   BNE $83:EB1D      ; Later calls read the existing marker.
83:EB15   8   8   INC $03           ; Set substep one.
83:EB17   8   8   LDA #$07          ; Initialize selector seven.
83:EB19   8   8   JSL $848F07
83:EB1D   8   8   LDA $0F           ; Check bit 7 before advancing.
83:EB1F   8   8   BPL $83:EB26      ; A nonterminal marker permits another animation step.
83:EB21   8   8   LDA #$00          ; After eight advances, visit nine requests decision $00.
83:EB23   8   8   JMP $86F1         ; Return directly without the readiness test.
```

### 83:EB26

Fortress $67 ongoing recovery.

```asm
; Source    M   X   Instruction       Interpretation
83:EB26   8   8   JSL $848EEA       ; Advance once.
83:EB2A   8   8   RTS               ; Defer checking the new marker until next visit.
```

### 83:EB2B

Fortress $67 moving punch inherits the remaining ordinary dash timer.

```asm
; Source    M   X   Instruction       Interpretation
83:EB2B   8   8   LDX $03           ; Check substep.
83:EB2D   8   8   BNE $83:EB37      ; Already active skips sequence setup.
83:EB2F   8   8   INC $03           ; Persist one.
83:EB31   8   8   LDA #$08          ; Start selector eight without resetting speed or +$34.
83:EB33   8   8   JSL $848F07
83:EB37   8   8   DEC $34           ; Decrement the surviving count. There is no dust request in this path.
83:EB39   8   8   BEQ $83:EB4E      ; Expiry takes priority over floor and wall contacts.
83:EB3B   8   8   LDA $2B           ; Read the latched contacts.
83:EB3D   8   8   BIT #$04
83:EB3F   8   8   BNE $83:EB4A      ; With a floor, test the sides.
83:EB41   8   8   STZ $1C           ; Clear upward speed on floor loss.
83:EB43   8   8   STZ $1D
83:EB45   8   8   LDA #$10          ; Select fall $10.
83:EB47   8   8   JMP $86F1         ; Clear the substep.
```

### 83:EB4A

Fortress $67 moving punch side gate.

```asm
; Source    M   X   Instruction       Interpretation
83:EB4A   8   8   BIT #$03          ; Test both wall bits.
83:EB4C   8   8   BEQ $83:EB53      ; No side permits a punch before movement.
83:EB4E   8   8   LDA #$0E          ; Timeout or side contact selects recovery $0E.
83:EB50   8   8   JMP $86F1         ; Return without displacement.
```

### 83:EB53

Fortress $67 moving punch active step.

```asm
; Source    M   X   Instruction       Interpretation
83:EB53   8   8   JSR $CB6C         ; Resolve the temporary fist using the position and marker on entry.
83:EB56   8   8   JSL $82823E       ; Only now integrate X.
83:EB5A   8   8   JSL $848EEA       ; Advance animation.
83:EB5E   8   8   JMP $EEC3         ; Test player readiness.
```

### 83:EB61

Fortress $67 combo substep selector.

```asm
; Source    M   X   Instruction       Interpretation
83:EB61   8   8   LDX $03           ; Read the current even substep.
83:EB63   8   8   JMP ($EB66,X)     ; Use the program bank for all three short pointers.
```

### 83:EB6C

Fortress $67 combo visit one.

```asm
; Source    M   X   Instruction       Interpretation
83:EB6C   8   8   LDA #$02          ; Set substep two.
83:EB6E   8   8   STA $03
83:EB70   8   8   LDA #$3C          ; Store 60, without decrementing yet.
83:EB72   8   8   STA $34
83:EB74   8   8   LDA #$16          ; Initialize selector $16.
83:EB76   8   8   JSL $848F07
83:EB7A   8   8   RTS               ; Return before movement or capture checks.
```

### 83:EB7B

Fortress $67 combo countdown and launch.

```asm
; Source    M   X   Instruction       Interpretation
83:EB7B   8   8   DEC $34           ; The first decrement occurs on visit two.
83:EB7D   8   8   BNE $83:EBA5      ; Nonzero advances the windup sequence exactly once.
83:EB7F   8   8   LDA #$04          ; On visit 61, set substep four.
83:EB81   8   8   STA $03
83:EB83   8   8   REP #$20          ; Use a word for signed speed and the facing test.
83:EB85  16   8   LDA #$0400        ; Prepare +1024.
83:EB88  16   8   BIT $32           ; V receives +$33 bit 6.
83:EB8A  16   8   BVS $83:EB8F      ; Right retains the positive speed.
83:EB8C  16   8   LDA #$FC00        ; Left substitutes −1024.
83:EB8F  16   8   STA $1A           ; Commit the speed before movement starts.
83:EB91  16   8   SEP #$20
83:EB93   8   8   STZ $31           ; Reset the dust counter.
83:EB95   8   8   LDA #$3B
83:EB97   8   8   JSL $8088A2       ; Submit command $3B.
83:EB9B   8   8   LDA #$40          ; Store 64, preserving the full count until next visit.
83:EB9D   8   8   STA $34
83:EB9F   8   8   LDA #$15          ; Initialize selector $15.
83:EBA1   8   8   JSL $848F07       ; The new sequence also reaches the common advance below.
```

### 83:EBA5

Fortress $67 shared animation advance.

```asm
; Source    M   X   Instruction       Interpretation
83:EBA5   8   8   JSL $848EEA       ; Visit 61 returns with marker $40 and duration one.
83:EBA9   8   8   RTS               ; The first possible movement is on visit 62.
```

### 83:EBAA

Fortress $67 combo movement clock and floor.

```asm
; Source    M   X   Instruction       Interpretation
83:EBAA   8   8   JSR $CDB3         ; Try dust before the timer check, even on the last visit.
83:EBAD   8   8   DEC $34           ; Consume one count per visit.
83:EBAF   8   8   BEQ $83:EBC4      ; Zero selects recovery before testing the floor.
83:EBB1   8   8   LDA $2B           ; Read latched contacts.
83:EBB3   8   8   BIT #$04
83:EBB5   8   8   BNE $83:EBC0      ; Grounded takes the side test.
83:EBB7   8   8   STZ $1C           ; Clear upward speed on floor loss.
83:EBB9   8   8   STZ $1D
83:EBBB   8   8   LDA #$10          ; Request fall $10.
83:EBBD   8   8   JMP $86F1         ; Return without moving.
```

### 83:EBC0

Fortress $67 combo side gate.

```asm
; Source    M   X   Instruction       Interpretation
83:EBC0   8   8   BIT #$03          ; Either side ends the attack.
83:EBC2   8   8   BEQ $83:EBC9      ; No side contact permits one step.
83:EBC4   8   8   LDA #$0E          ; Select recovery $0E.
83:EBC6   8   8   JMP $86F1         ; Skip movement and the player check.
```

### 83:EBC9

Fortress $67 combo contact, movement and presentation order.

```asm
; Source    M   X   Instruction       Interpretation
83:EBC9   8   8   JSR $CB6C         ; Test the fist before moving. There is no near RNG selection here.
83:EBCC   8   8   JSL $82823E       ; Add the stored velocity.
83:EBD0   8   8   JSL $848EEA       ; Advance the sequence.
83:EBD4   8   8   JMP $EEC3         ; Check capture last on the moving path.
```

## Sources

- `docs/parity/native-code/x1/x1-actor-armor-soldier.md`
- `docs/parity/native-code/x1/x1-shared-8382ff.md`
- `docs/parity/native-code/x1/x1-actor-scrap-robo.md`
- `docs/parity/native-code/x1/x1-shared-83e813.md`
- `docs/parity/native-code/x1/x1-shared-84a026.md`
- `tools/parity/test_x1_armor_choice.py`
- `tools/parity/test_x1_armor_motion.py`
- `tools/parity/test_x1_armor_handoff.py`
- `tools/parity/native_x1_armor_choice.py`
- `XSharp.Enemies.X1/Enemies/Functional/IntroArmorCombat.cs`
- `XSharp.Tests/IntroRoadAttackerTests.cs`
- `tools/parity/test_x1_armor_dash.py`

## Open questions

- test_x1_armor_dash.py verifies all eight proximity draws, both HP gates, both dash aliases, both directions and three contact priorities. A first near roll of five at 31 pixels consumes one ordinary count, starts the moving punch with 63 remaining and permits only 62 subsequent moves. At 32 pixels the first visit moves and the next considers the draw.
- Ordinary dash permits 63 movements and enters recovery at visit 64. The combo makes its first move at 62, last at 124 and enters recovery at 125. The observed first eight marker/duration pairs after switching to selector $15 are $40/1, $50/2, $50/1, $60/2, $60/1, $00/2, $00/1 and $40/2. Check actual hit acceptance separately from the call to the temporary fist helper.
- IntroArmorCombat.Dash uses the same timing and special index five. The final Advance phase check can run on a visit where the ROM returned from a setup or contact branch without the ready gate. The observed firing discrepancy and jump reversal have their own tests. The alias words are verified by explicit dispatch. A natural producer for Intro action $0C or fortress $08 on this path is still unconfirmed.
- No transfer of these action offsets to X2 or X3 is justified. The native actor comparison covers two distinct stage controllers in the first game only.
