# X1 — Hadouken command, projectile and collision responses

X1 USA SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. This is a player weapon pool with no placement family. Player action $42 tail-jumps to a one-shot allocation attempt. Weapon $04 initializes in the following ordinary weapon scan, sets velocity on the next visit and moves four pixels on each later flight visit. A lethal result can preserve flight. A surviving hit and a deflection use the same contact animation. Missing visibility selects cleanup directly. The XSharp and HunterBaseStudio copies of the 88-row Hadouken CSV agree after newline normalization. At relative 22 the slot is $1228 at (154,1180) with stored velocity zero. At 23 velocity becomes $0400 without motion. From 24 through 57 the integer X increases by four per sample. Phase eight at 57 gives way to a free slot at 58.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Hadouken record D=$1228 + $40 * i, i=0..7 | +$00 | 1 | Positive occupancy from allocation. A nonzero byte admits ordinary dispatch. Restricted dispatch requires bit seven. | `81:A110`, `80:D3FB`, `80:D418`, `82:83A5` |
| Hadouken record D=$1228 + $40 * i, i=0..7 | +$01 | 1 | Outer dispatch byte. Zero initializes, two flies, four and eight share impact control, six restores flight. | `83:8DAF`, `83:8DC1`, `83:8E07`, `83:8E1E`, `84:9E7F`, `84:9E9D`, `84:9EEE` |
| Hadouken record D=$1228 + $40 * i, i=0..7 | +$02 | 1 | Unscaled secondary byte offset. Flight expects zero. Impact uses zero, two, four. Four skips directly to cleanup when out of range. | `83:8E0B`, `83:8E22`, `83:8E51`, `83:8E6C`, `83:8E83`, `84:9E82` |
| Hadouken record D=$1228 + $40 * i, i=0..7 | +$03 | 1 | First-flight latch. A lethal response leaves it set so phase six proceeds directly to motion. | `83:8E29`, `83:8E2D`, `84:9E85`, `82:83A7` |
| Hadouken record D=$1228 + $40 * i, i=0..7 | +$04 | 3 | X in units of 1/256 pixel. Pixel replacement writes +$05 and +$06. Neither initialization nor impact clears the low fraction. | `83:8DE9`, `82:8241`, `82:8245`, `82:8251`, `83:8E60` |
| Hadouken record D=$1228 + $40 * i, i=0..7 | +$07 | 3 | Y in units of 1/256 pixel. Pixel Y starts three above the player. Flight does not integrate Y. | `83:8DF2`, `83:8E64`, `82:80C6` |
| Hadouken record D=$1228 + $40 * i, i=0..7 | +$0A | 1 | Local weapon ID. Also used as an unscaled damage column. | `81:A117`, `80:D449`, `84:9E15` |
| Hadouken record D=$1228 + $40 * i, i=0..7 | +$0E | 1 | Visibility result. Flight tests the entire byte for zero. Queue saturation leaves $81 intact. | `80:D447`, `82:80D6`, `82:80DD`, `83:8E18` |
| Hadouken record D=$1228 + $40 * i, i=0..7 | +$0F | 1 | Sequence status. Impact checks bit seven before advancing, so the terminal mark triggers one last submission and delayed removal. | `84:8F44`, `83:8E7D`, `83:8E83` |
| Hadouken record D=$1228 + $40 * i, i=0..7 | +$10 | 1 | Resource selector $FF. The word BIT at this address takes its overflow result from the next byte. | `83:8DCA`, `83:8DDE`, `83:8E36`, `84:8FE8` |
| Hadouken record D=$1228 + $40 * i, i=0..7 | +$11 | 1 | Flags equal player +$11 masked by $70, then OR six. Bit six controls spawn side and velocity. | `83:8DD7`, `83:8DDE`, `83:8E36`, `84:9C39` |
| Hadouken record D=$1228 + $40 * i, i=0..7 | +$12 | 1 | Even queue offset zero. | `83:8DCE`, `82:80E1` |
| Hadouken record D=$1228 + $40 * i, i=0..7 | +$13 | 1 | Sequence countdown. Movement visits tick flight after integration. Impact initialization does not consume a delay tick. | `84:8F3E`, `84:8EEE`, `83:8E4C`, `83:8E8D` |
| Hadouken record D=$1228 + $40 * i, i=0..7 | +$14 | 2 | Cursor to three-byte records in bank $AF. Flight has a six-tick loop. Impact reaches its terminal record on tick twelve, queues cleanup on thirteen, then releases on fourteen after setup. | `84:8F20`, `84:8F38`, `84:8EF8`, `84:8F03` |
| Hadouken record D=$1228 + $40 * i, i=0..7 | +$16 | 1 | Sequence directory index $AB. | `83:8E02`, `84:8F0E` |
| Hadouken record D=$1228 + $40 * i, i=0..7 | +$17 | 1 | Pending marker in bit seven. Cleared by the consumer before indexing with the low seven bits. | `84:8F4D`, `84:8FDA`, `84:8FE0` |
| Hadouken record D=$1228 + $40 * i, i=0..7 | +$18 | 1 | Resource byte explicitly cleared on allocation. | `83:8DCC` |
| Hadouken record D=$1228 + $40 * i, i=0..7 | +$1A | 2 | Signed X velocity in units of 1/256 pixel. Set to $0400 or $FC00 on first flight. A stale word can survive earlier allocation. | `83:8E3D`, `82:8243`, `84:9EA9` |
| Hadouken record D=$1228 + $40 * i, i=0..7 | +$20 | 2 | Hitbox descriptor in DB=$86. Center offset (0,-1) and half extents (10,12) pixels. | `83:8DFC`, `84:9C16`, `84:9C44`, `84:A54F` |
| Hadouken record D=$1228 + $40 * i, i=0..7 | +$22 | 4 | Prior integer X and Y sampled only on ordinary dispatch. | `80:D43D`, `80:D441` |
| Hadouken record D=$1228 + $40 * i, i=0..7 | +$30 | 1 | Enemy collision veto. Two on initialization, zero while flying, nonzero for impact or out-of-bounds removal. A lethal hit leaves zero. | `83:8DC3`, `83:8E2F`, `83:8E68`, `83:8E24`, `84:9B5F`, `84:9E8F`, `84:9EFB` |
| Hadouken record D=$1228 + $40 * i, i=0..7 | +$31 | 2 | Local resource offset $A957. The pending consumer selects data bank $85 for this indirect lookup. | `83:8DF7`, `84:8FE5`, `84:8FFE` |
| Hadouken record D=$1228 + $40 * i, i=0..7 | +$33 | 2 | Integer contact X, stored even when the lethal response will ignore it. | `84:9ED3`, `83:8E5E` |
| Hadouken record D=$1228 + $40 * i, i=0..7 | +$35 | 2 | Integer contact Y. Independent of the player byte at the same relative offset. | `84:9ED9`, `83:8E62` |
| Player D=$0BA8 | +$02 | 1 | Player action selector. The command admits 0,2,4 or $0A and sets $42. | `81:A0FB`, `81:A0D9`, `81:829C`, `81:95D2` |
| Player D=$0BA8 | +$03 | 1 | Cast substate. Release is committed before allocation, so failure does not cause retries. | `81:A0DB`, `81:900D`, `81:901A`, `81:902B` |
| Player D=$0BA8 | +$11 | 1 | Published player flags at $0BB9. Final facing is merged before the ordinary weapon scan. | `81:8193`, `81:8195`, `83:8DD0` |
| Player D=$0BA8 | +$27 | 1 | Exact admission value $20. | `81:A0EC`, `81:A0EE` |
| Player D=$0BA8 | +$33 | 1 | Selected weapon must be zero both at admission and for emission. | `81:A0E8`, `81:9033` |
| Player D=$0BA8 | +$35 | 1 | General weapon count at $0BDD. Increment on successful reservation and decrement on final cleanup. | `81:A113`, `83:8E95` |
| Player D=$0BA8 | +$37 | 1 | Prepared direction nibble. Bit six participates in the last input gate alongside +$39 and +$3B. | `81:A065`, `81:A087`, `81:A0AA`, `81:A0C4`, `81:A0C6`, `81:A0CC` |
| Player D=$0BA8 | +$69 | 1 | Bit six selects the matching forward direction. Also merged into +$11. | `81:A07E`, `81:A0A1`, `81:8193` |
| Player D=$0BA8 | +$7D | 1 | Nonzero value at $0C25 vetoes command admission. Other meanings remain unassigned. | `81:A0E4` |
| Player D=$0BA8 | +$7F | 1 | Even command step 0,2,4,6. | `81:A058`, `81:A06F`, `81:A090`, `81:A0B3`, `81:A0DD` |
| Player D=$0BA8 | +$80 | 1 | Twenty-visit countdown checked before each match after the initial down. | `81:A073`, `81:A076`, `81:A096`, `81:A099`, `81:A0B9`, `81:A0BC` |
| Player D=$0BA8 | +$8D | 1 | Hadouken-specific counter at $0C35. Admission requires zero. The projectile increments it on initialization and decrements it one visit after removal is scheduled. | `81:A0E0`, `83:8DC5`, `83:8E92` |
| Target D during the $84:9B43 enemy-side test | +$27 | 1 | Low seven bits supply target health. The ordinary response sets bit seven after subtraction. | `84:9B45`, `84:9B49`, `84:9E69`, `84:9E75`, `84:9EA2` |
| Target D during the $84:9B43 enemy-side test | +$28 | 1 | Response class. Select a relative word at $86:EF37 plus twice this byte. Add the weapon ID to its value for the final byte lookup relative to the same base. | `84:9E1E`, `84:9E25`, `84:9E29`, `84:9E40` |
| Low WRAM | $1F7E | 1 | Command requires bit seven. | `81:A0F2`, `81:A0F5` |
| Low WRAM | $1F1E | 2 | Address of the weapon undergoing the standard target response. | `84:9E12` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `81:819C` | `58 82` | `81` | `81:8258` | `81:8162` | Word at byte offset $02. Active player. |
| `81:82E3` | `0D 90` | `81` | `81:900D` | `81:829E` | Word at byte offset $42. Hadouken action. |
| `81:A05D` | `65 A0` | `81` | `81:A065` | `81:A05A` | Word at byte offset $00. Down. |
| `81:A05F` | `76 A0` | `81` | `81:A076` | `81:A05A` | Word at byte offset $02. Down and forward. |
| `81:A061` | `99 A0` | `81` | `81:A099` | `81:A05A` | Word at byte offset $04. Forward. |
| `81:A063` | `BC A0` | `81` | `81:A0BC` | `81:A05A` | Word at byte offset $06. Attack gate. |
| `81:9012` | `18 90` | `81` | `81:9018` | `81:900F` | Word at byte offset $00. Start. |
| `81:9014` | `25 90` | `81` | `81:9025` | `81:900F` | Word at byte offset $02. Prepare. |
| `81:9016` | `45 90` | `81` | `81:9045` | `81:900F` | Word at byte offset $04. Release. |
| `80:F6AD` | `F5 F6` | `80` | `80:F6F5` | `80:D44D` | Word at byte offset $08. Weapon ID $04. |
| `83:8DB5` | `BF 8D` | `83` | `83:8DBF` | `83:8DB1` | Word at byte offset $00. Initialize. |
| `83:8DB7` | `0B 8E` | `83` | `83:8E0B` | `83:8DB1` | Word at byte offset $02. Flight. |
| `83:8DB9` | `51 8E` | `83` | `83:8E51` | `83:8DB1` | Word at byte offset $04. Special impact. |
| `83:8DBB` | `05 8E` | `83` | `83:8E05` | `83:8DB1` | Word at byte offset $06. Resume flight. |
| `83:8DBD` | `51 8E` | `83` | `83:8E51` | `83:8DB1` | Word at byte offset $08. Normal impact or immediate cleanup. |
| `83:8E27` | `29 8E` | `83` | `83:8E29` | `83:8E0D` | Word at byte offset $00. Initialize or advance flight. |
| `83:8E56` | `5C 8E` | `83` | `83:8E5C` | `83:8E53` | Word at byte offset $00. Read contact and start impact. |
| `83:8E58` | `7D 8E` | `83` | `83:8E7D` | `83:8E53` | Word at byte offset $02. Wait for terminal marker. |
| `83:8E5A` | `92 8E` | `83` | `83:8E92` | `83:8E53` | Word at byte offset $04. Release. |
| `82:80EA` | `0B 81` | `82` | `82:810B` | `82:80E7` | Word at byte offset $00. Queue the address. |
| `84:9EE5` | `E9 9E` | `84` | `84:9EE9` | `84:9E4B` | Word at byte offset $00. Deflection response. |
| `84:9EE7` | `0B 9F` | `84` | `84:9F0B` | `84:9E4B` | Word at byte offset $02. Alternate phase-eight response. |
| `AF:A201` | `6F E8 AF` | encoded | `AF:E86F` | `84:8F1C` | Three-byte directory entry for family $AB. Low word at $84:8F1C and separate bank read at $84:8F24. |
| `83:8DFA` | `AC BE` | `86` | `86:BEAC` | `83:8DF9` | Descriptor immediate stored at +$20 and later read via DB=$86. Signed X,Y offsets 0,-1 and half extents 10,12. |
| `83:8DF5` | `57 A9` | `85` | `85:A957` | `83:8DF4` | Local base immediate. Data bank $85 is installed at $84:8FE5 before the indirect indexed read. |
| `80:D22D` | `2E 81 81` | encoded | `81:812E` | `80:D22C` | Enter player logic. |
| `80:D239` | `10 D4` | `80` | `80:D410` | `80:D238` | Restricted weapon pass. |
| `80:D23E` | `F3 D3` | `80` | `80:D3F3` | `80:D23D` | Normal weapon pass. |
| `81:828E` | `58 A0` | `81` | `81:A058` | `81:828D` | Recognize the command. |
| `81:A0D3` | `E0 A0` | `81` | `81:A0E0` | `81:A0D2` | Check admission. |
| `81:9021` | `07 8F 84` | encoded | `84:8F07` | `81:9020` | Start preparation. |
| `81:9030` | `07 8F 84` | encoded | `84:8F07` | `81:902F` | Start release. |
| `81:903A` | `CD 88 80` | encoded | `80:88CD` | `81:9039` | Issue one control request. |
| `81:903E` | `0A A1` | `81` | `81:A10A` | `81:903D` | Attempt one shot. |
| `81:9041` | `EA 8E 84` | encoded | `84:8EEA` | `81:9040` | Advance the current action. |
| `81:904A` | `CC 95` | `81` | `81:95CC` | `81:9049` | End the cast. |
| `81:904D` | `EA 8E 84` | encoded | `84:8EEA` | `81:904C` | Tick release. |
| `81:A10B` | `3E 83 82` | encoded | `82:833E` | `81:A10A` | Find a free weapon slot. |
| `80:D400` | `39 D4` | `80` | `80:D439` | `80:D3FF` | Record position then dispatch. |
| `80:D41F` | `43 D4` | `80` | `80:D443` | `80:D41E` | Dispatch an admitted restricted slot. |
| `80:D428` | `B4 80 82` | encoded | `82:80B4` | `80:D427` | Visibility only. |
| `80:F6F6` | `AF 8D 83` | encoded | `83:8DAF` | `80:F6F5` | Long pointer to Hadouken. |
| `83:8E11` | `CA 8F 84` | encoded | `84:8FCA` | `83:8E10` | Pending sequence update. |
| `83:8E15` | `B4 80 82` | encoded | `82:80B4` | `83:8E14` | Visibility and lifetime test. |
| `83:8E44` | `07 8F 84` | encoded | `84:8F07` | `83:8E43` | Flight selector zero. |
| `83:8E49` | `3E 82 82` | encoded | `82:823E` | `83:8E48` | Apply horizontal motion. |
| `83:8E4D` | `EA 8E 84` | encoded | `84:8EEA` | `83:8E4C` | Advance flight delay. |
| `83:8E6F` | `B4 80 82` | encoded | `82:80B4` | `83:8E6E` | Submit at integer contact. |
| `83:8E75` | `07 8F 84` | encoded | `84:8F07` | `83:8E74` | Impact selector one. |
| `83:8E79` | `CA 8F 84` | encoded | `84:8FCA` | `83:8E78` | Process new marker. |
| `83:8E86` | `B4 80 82` | encoded | `82:80B4` | `83:8E85` | Submit impact. |
| `83:8E8A` | `CA 8F 84` | encoded | `84:8FCA` | `83:8E89` | Consume pending work. |
| `83:8E8E` | `EA 8E 84` | encoded | `84:8EEA` | `83:8E8D` | Tick impact. |
| `83:8E99` | `A3 83 82` | encoded | `82:83A3` | `83:8E98` | Release slot. |
| `84:9B65` | `0E 9C 84` | encoded | `84:9C0E` | `84:9B64` | Overlap, three-byte operand within bank $84. |
| `84:9B6B` | `10 9E` | `84` | `84:9E10` | `84:9B6A` | Enter response in the same program bank. |
| `84:9ECA` | `44 A5 84` | encoded | `84:A544` | `84:9EC9` | Contact calculation with full bank byte. |
| `84:A548` | `0E 9C 84` | encoded | `84:9C0E` | `84:A547` | Overlap for contact using a three-byte operand. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:801B

Normal data bank.

```asm
; Source    M   X   Instruction       Interpretation
80:801B   8   8   LDA #$86
80:801D   8   8   PHA
80:801E   8   8   PLB               ; Install $86. Low addresses mirror WRAM. Descriptor reads at $BEAC and damage reads at $EF37 use this data bank.
```

### 80:D22C

Player before weapon scan.

```asm
; Source    M   X   Instruction       Interpretation
80:D22C   8   8   JSL $81812E       ; Run the player controller before testing the pool mode.
80:D230   8   8   STZ $0BD4
80:D233   8   8   LDX $1F13         ; Nonzero selects restricted mode.
80:D236   8   8   BEQ $80:D23D
80:D238   8   8   JSR $D410
80:D23B   8   8   BRA $80:D240
```

### 80:D23D

Player before weapon scan.

```asm
; Source    M   X   Instruction       Interpretation
80:D23D   8   8   JSR $D3F3         ; Ordinary scan can initialize a newly allocated shot immediately.
```

### 81:812E

Player entry binds the direct page.

```asm
; Source    M   X   Instruction       Interpretation
81:812E   8   8   PHP
81:812F   8   8   PHD
81:8130   8   8   SEP #$30          ; Normalize to byte registers.
81:8132   8   8   PEA $0BA8
81:8135   8   8   PLD               ; Install D=$0BA8.
81:8136   8   8   JSL $849ACD
81:813A   8   8   STA $65
81:813C   8   8   LDA $2B
81:813E   8   8   ORA $2C
81:8140   8   8   STA $5E
81:8142   8   8   LDA $1F0C
81:8145   8   8   ORA $30
81:8147   8   8   ORA $89
81:8149   8   8   STA $8A
81:814B   8   8   JSR $9AC2
81:814E   8   8   JSR $9B23
81:8151   8   8   JSR $9FD7
81:8154   8   8   LDA $02
81:8156   8   8   CMP #$40
81:8158   8   8   BNE $81:815C
81:815A   8   8   STZ $37
81:815C   8   8   LDA $8C
81:815E   8   8   TSB $37           ; Combine the additional input bits.
81:8160   8   8   LDX $01
81:8162   8   8   JSR ($819A,X)     ; Player outer offset two reaches the action path.
```

### 81:818F

Publish facing before scanning weapons.

```asm
; Source    M   X   Instruction       Interpretation
81:818F   8   8   LDA $11
81:8191   8   8   AND #$3F
81:8193   8   8   ORA $69           ; Merge facing into player +$11.
81:8195   8   8   STA $11           ; The projectile later reads $0BB9.
81:8197   8   8   PLD               ; Restore the saved direct page.
81:8198   8   8   PLP
```

### 81:8199

Publish facing before scanning weapons.

```asm
; Source    M   X   Instruction       Interpretation
81:8199   8   8   RTL               ; Return to the long-call site.
```

### 81:8258

Normal action path.

```asm
; Source    M   X   Instruction       Interpretation
81:8258   8   8   LDA $1F23
81:825B   8   8   BEQ $81:826C
81:825D   8   8   BMI $81:826C      ; A nonpositive global value bypasses the override test.
81:825F   8   8   LDA $02
81:8261   8   8   CMP #$1A
81:8263   8   8   BEQ $81:826C
81:8265   8   8   LDA $27
81:8267   8   8   BEQ $81:826C
81:8269   8   8   JMP $96DC         ; An override can bypass the recognizer.
```

### 81:826C

Normal action path.

```asm
; Source    M   X   Instruction       Interpretation
81:826C   8   8   LDA $6B
81:826E   8   8   BEQ $81:8287
81:8270   8   8   LDA $0B9C
81:8273   8   8   AND #$01
81:8275   8   8   STA $0E
81:8277   8   8   LDA $02
81:8279   8   8   CMP #$18
81:827B   8   8   BEQ $81:8287
81:827D   8   8   DEC $6B
81:827F   8   8   BNE $81:8287
81:8281   8   8   LDA #$01
81:8283   8   8   STA $0E
81:8285   8   8   STZ $30
81:8287   8   8   LDA $56
81:8289   8   8   BEQ $81:828D
81:828B   8   8   DEC $56
81:828D   8   8   JSR $A058         ; Run the command stages before dispatching the action.
81:8290   8   8   JSR $97C8
81:8293   8   8   JSR $9712
81:8296   8   8   JSR $9789
81:8299   8   8   JSR $9A66
81:829C   8   8   LDX $02           ; Read the surviving action after intervening helper calls.
81:829E   8   8   JMP ($82A1,X)     ; Offset $42 reads a word at $81:82E3.
```

### 81:A058

Command stages.

```asm
; Source    M   X   Instruction       Interpretation
81:A058   8   8   LDX $7F
81:A05A   8   8   JMP ($A05D,X)     ; Use the unscaled even byte at player +$7F.
```

### 81:A065

Direction sequence and admission conditions.

```asm
; Source    M   X   Instruction       Interpretation
81:A065   8   8   LDA $37
81:A067   8   8   AND #$0F
81:A069   8   8   CMP #$04          ; The low nibble must equal four.
81:A06B   8   8   BNE $81:A075
81:A06D   8   8   LDA #$02
81:A06F   8   8   STA $7F
81:A071   8   8   LDA #$14
81:A073   8   8   STA $80           ; Reload a 20-visit window.
81:A075   8   8   RTS
```

### 81:A076

Direction sequence and admission conditions.

```asm
; Source    M   X   Instruction       Interpretation
81:A076   8   8   DEC $80           ; Decrement before testing the next direction.
81:A078   8   8   BNE $81:A07C
81:A07A   8   8   STZ $7F           ; Timing out clears the stage but still allows a match on this visit.
81:A07C   8   8   LDA #$05
81:A07E   8   8   BIT $69           ; Facing selects five or six.
81:A080   8   8   BVS $81:A084
81:A082   8   8   LDA #$06
81:A084   8   8   STA $0000
81:A087   8   8   LDA $37
81:A089   8   8   AND #$0F
81:A08B   8   8   CMP $0000         ; Compare the whole low nibble.
81:A08E   8   8   BNE $81:A098
81:A090   8   8   LDA #$04
81:A092   8   8   STA $7F
81:A094   8   8   LDA #$14
81:A096   8   8   STA $80           ; Start another 20 visits.
81:A098   8   8   RTS
```

### 81:A099

Direction sequence and admission conditions.

```asm
; Source    M   X   Instruction       Interpretation
81:A099   8   8   DEC $80
81:A09B   8   8   BNE $81:A09F
81:A09D   8   8   STZ $7F
81:A09F   8   8   LDA #$01
81:A0A1   8   8   BIT $69           ; Facing selects one or two.
81:A0A3   8   8   BVS $81:A0A7
81:A0A5   8   8   LDA #$02
81:A0A7   8   8   STA $0000
81:A0AA   8   8   LDA $37
81:A0AC   8   8   AND #$0F
81:A0AE   8   8   CMP $0000         ; Compare the low nibble again.
81:A0B1   8   8   BNE $81:A0BB
81:A0B3   8   8   LDA #$06
81:A0B5   8   8   STA $7F
81:A0B7   8   8   LDA #$14
81:A0B9   8   8   STA $80           ; Reload the last 20-visit window.
81:A0BB   8   8   RTS
```

### 81:A0BC

Direction sequence and admission conditions.

```asm
; Source    M   X   Instruction       Interpretation
81:A0BC   8   8   DEC $80
81:A0BE   8   8   BNE $81:A0C2
81:A0C0   8   8   STZ $7F
81:A0C2   8   8   LDA $39
81:A0C4   8   8   EOR $37
81:A0C6   8   8   AND $39           ; Isolate bits in +$39 that are clear in +$37.
81:A0C8   8   8   BIT #$40
81:A0CA   8   8   BNE $81:A0D2      ; Accept bit six here or at +$3B.
81:A0CC   8   8   LDA $3B
81:A0CE   8   8   BIT #$40
81:A0D0   8   8   BEQ $81:A0DF
81:A0D2   8   8   JSR $A0E0         ; Check the existing shot, player and unlock gates.
81:A0D5   8   8   BNE $81:A0DF      ; Z clear rejects the command.
81:A0D7   8   8   LDA #$42
81:A0D9   8   8   STA $02           ; Install action $42 only on success.
81:A0DB   8   8   STZ $03
81:A0DD   8   8   STZ $7F           ; Reset the input stage.
81:A0DF   8   8   RTS
```

### 81:A0E0

Direction sequence and admission conditions.

```asm
; Source    M   X   Instruction       Interpretation
81:A0E0   8   8   LDA $8D           ; Player +$8D is the same byte as $0C35.
81:A0E2   8   8   BNE $81:A109
81:A0E4   8   8   LDA $7D           ; Additional nonzero veto.
81:A0E6   8   8   BNE $81:A109
81:A0E8   8   8   LDA $33
81:A0EA   8   8   BNE $81:A109      ; Nonzero selected weapon vetoes admission.
81:A0EC   8   8   LDA $27
81:A0EE   8   8   CMP #$20          ; Require health exactly 32.
81:A0F0   8   8   BNE $81:A109
81:A0F2   8   8   LDA $1F7E
81:A0F5   8   8   AND #$80          ; Require bit 7 of $1F7E.
81:A0F7   8   8   CMP #$80
81:A0F9   8   8   BNE $81:A109
81:A0FB   8   8   LDA $02           ; Accept actions zero, two, four or ten.
81:A0FD   8   8   BEQ $81:A109
81:A0FF   8   8   CMP #$02
81:A101   8   8   BEQ $81:A109
81:A103   8   8   CMP #$04
81:A105   8   8   BEQ $81:A109
81:A107   8   8   CMP #$0A          ; Return the comparison Z flag directly.
81:A109   8   8   RTS
```

### 81:900D

Cast substate dispatch.

```asm
; Source    M   X   Instruction       Interpretation
81:900D   8   8   LDX $03
81:900F   8   8   JMP ($9012,X)     ; Select begin, preparation or release.
```

### 81:9018

Single emission opportunity.

```asm
; Source    M   X   Instruction       Interpretation
81:9018   8   8   LDA #$02
81:901A   8   8   STA $03           ; Select preparation.
81:901C   8   8   STZ $50
81:901E   8   8   LDA #$4F
81:9020   8   8   JSL $848F07       ; Initialize selector $4F.
81:9024   8   8   RTS
```

### 81:9025

Single emission opportunity.

```asm
; Source    M   X   Instruction       Interpretation
81:9025   8   8   LDA $0F
81:9027   8   8   BPL $81:9040      ; Wait for the preexisting status sign bit.
81:9029   8   8   LDA #$04
81:902B   8   8   STA $03           ; Commit to release before the weapon check.
81:902D   8   8   LDA #$50
81:902F   8   8   JSL $848F07       ; Initialize selector $50.
81:9033   8   8   LDA $33
81:9035   8   8   BNE $81:9040      ; A changed selection skips the request and allocation but ticks release immediately.
81:9037   8   8   LDA #$AF
81:9039   8   8   JSL $8088CD       ; Issue control request $AF before checking slot availability.
81:903D   8   8   JMP $A10A         ; Jump within program bank $81 without pushing another return.
```

### 81:9040

Single emission opportunity.

```asm
; Source    M   X   Instruction       Interpretation
81:9040   8   8   JSL $848EEA
81:9044   8   8   RTS               ; Return to the local caller.
```

### 81:9045

Single emission opportunity.

```asm
; Source    M   X   Instruction       Interpretation
81:9045   8   8   LDA $0F
81:9047   8   8   BPL $81:904C      ; Test the previous release status.
81:9049   8   8   JMP $95CC         ; Return to neutral on completion.
```

### 81:904C

Single emission opportunity.

```asm
; Source    M   X   Instruction       Interpretation
81:904C   8   8   JSL $848EEA
81:9050   8   8   RTS               ; Return to the local caller.
```

### 81:95CC

End the cast.

```asm
; Source    M   X   Instruction       Interpretation
81:95CC   8   8   SEP #$30
81:95CE   8   8   STZ $55
81:95D0   8   8   STZ $2F
81:95D2   8   8   STZ $02           ; Reset player action and substate independently of the shot lifetime.
81:95D4   8   8   STZ $03
81:95D6   8   8   RTS
```

### 81:A10A

Allocate once from the weapon pool.

```asm
; Source    M   X   Instruction       Interpretation
81:A10A   8   8   JSL $82833E       ; The search returns X16 and byte A.
```

### 81:A10E

Allocate once from the weapon pool.

```asm
; Source    M   X   Instruction       Interpretation
81:A10E   8  16   BNE $81:A11A      ; Z clear skips both increments and the ID store.
81:A110   8  16   INC $0000,X       ; Reserve the first free slot with positive activity.
81:A113   8  16   INC $35           ; Increment player +$35, absolute $0BDD.
81:A115   8  16   LDA #$04
81:A117   8  16   STA $000A,X       ; Store local selector four.
81:A11A   8  16   SEP #$10          ; Restore byte indexes on both paths.
```

### 81:A11C

Allocate once from the weapon pool.

```asm
; Source    M   X   Instruction       Interpretation
81:A11C   8   8   RTS               ; Return to the local caller.
```

### 82:833B

Allocator success.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Set byte A and Z. Keep the 16-bit address in X.
```

### 82:833D

Allocator success.

```asm
; Source    M   X   Instruction       Interpretation
82:833D   8  16   RTL               ; Return to the long-call site.
```

### 82:833E

Find the first free weapon record.

```asm
; Source    M   X   Instruction       Interpretation
82:833E   8   8   REP #$30          ; The following path uses 16-bit A and 16-bit indexes.
```

### 82:8340

Find the first free weapon record.

```asm
; Source    M   X   Instruction       Interpretation
82:8340  16  16   LDX #$1228        ; Begin at $1228.
82:8343  16  16   LDA $0000,X
82:8346  16  16   BEQ $82:833B      ; Require the first whole word to be zero.
82:8348  16  16   TXA
82:8349  16  16   CLC
82:834A  16  16   ADC #$0040        ; Step by $40.
82:834D  16  16   TAX
82:834E  16  16   CPX #$1428        ; Stop before $1428.
82:8351  16  16   BCC $82:8343
82:8353  16  16   SEP #$20
```

### 82:8355

Find the first free weapon record.

```asm
; Source    M   X   Instruction       Interpretation
82:8355   8  16   LDA #$01          ; Full pool returns A=1 with Z clear.
82:8357   8  16   RTL
```

### 80:D3F3

Eight weapon records share the bank $80 dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:D3F3   8   8   REP #$20          ; The following path uses 16-bit A and 8-bit indexes.
```

### 80:D3F5

Eight weapon records share the bank $80 dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:D3F5  16   8   LDA #$1228
80:D3F8  16   8   TCD               ; Assign D from the current address.
80:D3F9  16   8   SEP #$30          ; Restore byte widths on each iteration.
```

### 80:D3FB

Eight weapon records share the bank $80 dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:D3FB   8   8   LDA $00
80:D3FD   8   8   BEQ $80:D402      ; Skip empty records.
80:D3FF   8   8   JSR $D439         ; Normal mode snapshots position before calling the handler.
80:D402   8   8   REP #$21
```

### 80:D404

Eight weapon records share the bank $80 dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:D404  16   8   TDC
80:D405  16   8   ADC #$0040
80:D408  16   8   CMP #$1428        ; Stop before $1428.
80:D40B  16   8   BCC $80:D3F8
80:D40D  16   8   SEP #$30
```

### 80:D40F

Eight weapon records share the bank $80 dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:D40F   8   8   RTS               ; Return to the local caller.
```

### 80:D410

Eight weapon records share the bank $80 dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:D410   8   8   REP #$20          ; The following path uses 16-bit A and 8-bit indexes.
```

### 80:D412

Eight weapon records share the bank $80 dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:D412  16   8   LDA #$1228
80:D415  16   8   TCD
80:D416  16   8   SEP #$30          ; The following path uses 8-bit A and 8-bit indexes.
```

### 80:D418

Eight weapon records share the bank $80 dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:D418   8   8   LDA $00
80:D41A   8   8   BEQ $80:D42B
80:D41C   8   8   BPL $80:D423      ; Positive records bypass dispatch in restricted mode.
80:D41E   8   8   JSR $D443         ; Negative records skip position history and enter the shared tail.
80:D421   8   8   BRA $80:D42B
```

### 80:D423

Eight weapon records share the bank $80 dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:D423   8   8   LDA $0E
80:D425   8   8   BPL $80:D42B      ; Positive records get only the visibility call if bit seven was set.
80:D427   8   8   JSL $8280B4
80:D42B   8   8   REP #$21
```

### 80:D42D

Eight weapon records share the bank $80 dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:D42D  16   8   TDC
80:D42E  16   8   ADC #$0040
80:D431  16   8   CMP #$1428
80:D434  16   8   BCC $80:D415
80:D436  16   8   SEP #$30          ; The following path uses 8-bit A and 8-bit indexes.
```

### 80:D438

Eight weapon records share the bank $80 dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:D438   8   8   RTS               ; Return to the local caller.
```

### 80:D439

Eight weapon records share the bank $80 dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:D439   8   8   REP #$20          ; The following path uses 16-bit A and 8-bit indexes.
```

### 80:D43B

Eight weapon records share the bank $80 dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:D43B  16   8   LDA $05
80:D43D  16   8   STA $22           ; Copy old pixel X.
80:D43F  16   8   LDA $08
80:D441  16   8   STA $24           ; Copy old pixel Y.
80:D443  16   8   SEP #$20
```

### 80:D445

Eight weapon records share the bank $80 dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:D445   8   8   LDA #$80
80:D447   8   8   TRB $0E           ; Clear visibility bit seven. The ordinary path enters SEP with M16 and restricted with M8.
80:D449   8   8   LDA $0A
80:D44B   8   8   ASL A             ; Double the selector in byte mode.
80:D44C   8   8   TAX
80:D44D   8   8   JMP ($F6A5,X)     ; Use the word in program bank $80. The bridge RTS returns to the calling scan.
```

### 80:F6F5

Weapon selector $04 bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F6F5   8   8   JSL $838DAF       ; Call bank $83 with the weapon direct page unchanged.
80:F6F9   8   8   RTS               ; Complete the local call from the scan.
```

### 83:8DAF

Hadouken outer dispatch.

```asm
; Source    M   X   Instruction       Interpretation
83:8DAF   8   8   LDX $01           ; Read an even byte offset. This is independent of the weapon selector.
83:8DB1   8   8   JSR ($8DB5,X)     ; Dispatch without another shift.
83:8DB4   8   8   RTL               ; Return to $80:F6F9.
```

### 83:8DBF

Initialize, resume on lethal contact, or process flight.

```asm
; Source    M   X   Instruction       Interpretation
83:8DBF   8   8   LDA #$02
83:8DC1   8   8   STA $01           ; Advance the outer phase.
83:8DC3   8   8   STA $30           ; Set the collision veto to two.
83:8DC5   8   8   INC $0C35         ; Count this active Hadouken once.
83:8DC8   8   8   LDA #$FF
83:8DCA   8   8   STA $10           ; Set the low byte of the word later tested at +$10.
83:8DCC   8   8   STZ $18
83:8DCE   8   8   STZ $12           ; Select queue offset zero.
83:8DD0   8   8   LDA $0BB9
83:8DD3   8   8   AND #$70
83:8DD5   8   8   ORA #$06
83:8DD7   8   8   STA $11           ; Copy player bits 4 through 6 and force bits one and two.
83:8DD9   8   8   REP #$20
```

### 83:8DDB

Initialize, resume on lethal contact, or process flight.

```asm
; Source    M   X   Instruction       Interpretation
83:8DDB  16   8   LDA #$0019
83:8DDE  16   8   BIT $10           ; Word BIT samples bit 6 of +$11 through V.
83:8DE0  16   8   BVS $83:8DE5      ; Set means X plus 25. Clear means X minus 25.
83:8DE2  16   8   LDA #$FFE7
83:8DE5  16   8   CLC
83:8DE6  16   8   ADC $0BAD
83:8DE9  16   8   STA $05           ; Replace integer X only.
83:8DEB  16   8   LDA $0BB0
83:8DEE  16   8   CLC
83:8DEF  16   8   ADC #$FFFD
83:8DF2  16   8   STA $08           ; Replace integer Y with player Y minus three.
83:8DF4  16   8   LDA #$A957
83:8DF7  16   8   STA $31           ; Cache a local resource offset.
83:8DF9  16   8   LDA #$BEAC
83:8DFC  16   8   STA $20           ; Install the bank $86 collision descriptor.
83:8DFE  16   8   SEP #$20
```

### 83:8E00

Initialize, resume on lethal contact, or process flight.

```asm
; Source    M   X   Instruction       Interpretation
83:8E00   8   8   LDA #$AB
83:8E02   8   8   STA $16           ; Set the sequence family to $AB.
83:8E04   8   8   RTS               ; End the allocation update before speed or visibility.
```

### 83:8E05

Initialize, resume on lethal contact, or process flight.

```asm
; Source    M   X   Instruction       Interpretation
83:8E05   8   8   LDA #$02          ; Offset six restores phase two after a lethal hit.
83:8E07   8   8   STA $01
83:8E09   8   8   STZ $30           ; Clear the veto, then fall through without resetting the flight latch.
83:8E0B   8   8   LDX $02
83:8E0D   8   8   JSR ($8E27,X)     ; Flight has one verified word, at byte offset zero.
83:8E10   8   8   JSL $848FCA       ; Consume pending sequence work.
83:8E14   8   8   JSL $8280B4       ; Test visibility after the subroutine has moved or initialized the shot.
83:8E18   8   8   LDA $0E
83:8E1A   8   8   BNE $83:8E26      ; Nonzero leaves the flight state intact.
83:8E1C   8   8   LDA #$08
83:8E1E   8   8   STA $01           ; Offscreen selects phase eight.
83:8E20   8   8   LDA #$04
83:8E22   8   8   STA $02           ; Select cleanup directly, skipping contact initialization.
83:8E24   8   8   STA $30           ; Suppress collision until the next admitted cleanup.
83:8E26   8   8   RTS
```

### 83:8E29

Start flight once, then move. Both impact phases share a tail.

```asm
; Source    M   X   Instruction       Interpretation
83:8E29   8   8   LDX $03
83:8E2B   8   8   BNE $83:8E48      ; A set latch bypasses initialization.
83:8E2D   8   8   INC $03
83:8E2F   8   8   STZ $30           ; Allow target checks.
83:8E31   8   8   REP #$21
```

### 83:8E33

Start flight once, then move. Both impact phases share a tail.

```asm
; Source    M   X   Instruction       Interpretation
83:8E33  16   8   LDA #$0400
83:8E36  16   8   BIT $10           ; Word BIT again tests facing in +$11.
83:8E38  16   8   BVS $83:8E3D
83:8E3A  16   8   LDA #$FC00
83:8E3D  16   8   STA $1A           ; Set signed velocity to plus or minus $0400.
83:8E3F  16   8   SEP #$20
```

### 83:8E41

Start flight once, then move. Both impact phases share a tail.

```asm
; Source    M   X   Instruction       Interpretation
83:8E41   8   8   LDA #$00
83:8E43   8   8   JSL $848F07       ; Initialize sequence zero and return to visibility without moving.
83:8E47   8   8   RTS
```

### 83:8E48

Start flight once, then move. Both impact phases share a tail.

```asm
; Source    M   X   Instruction       Interpretation
83:8E48   8   8   JSL $82823E       ; Subsequent visits integrate X first.
83:8E4C   8   8   JSL $848EEA       ; Tick the sequence after movement.
83:8E50   8   8   RTS
```

### 83:8E51

Start flight once, then move. Both impact phases share a tail.

```asm
; Source    M   X   Instruction       Interpretation
83:8E51   8   8   LDX $02
83:8E53   8   8   JMP ($8E56,X)     ; Phases four and eight jump to the same secondary dispatch.
```

### 83:8E5C

Impact initialization, animation and deferred cleanup.

```asm
; Source    M   X   Instruction       Interpretation
83:8E5C   8   8   REP #$30          ; The following path uses 16-bit A and 16-bit indexes.
```

### 83:8E5E

Impact initialization, animation and deferred cleanup.

```asm
; Source    M   X   Instruction       Interpretation
83:8E5E  16  16   LDA $33
83:8E60  16  16   STA $05           ; Copy only the saved contact pixel X.
83:8E62  16  16   LDA $35
83:8E64  16  16   STA $08           ; Copy only contact pixel Y.
83:8E66  16  16   SEP #$30
```

### 83:8E68

Impact initialization, animation and deferred cleanup.

```asm
; Source    M   X   Instruction       Interpretation
83:8E68   8   8   INC $30           ; Increment the collision veto.
83:8E6A   8   8   LDA #$02
83:8E6C   8   8   STA $02           ; Enter the animation substate.
83:8E6E   8   8   JSL $8280B4       ; Unlike flight, the visibility result is not a lifetime test.
83:8E72   8   8   LDA #$01
83:8E74   8   8   JSL $848F07       ; Start selector one.
83:8E78   8   8   JSL $848FCA       ; Process the pending marker immediately.
83:8E7C   8   8   RTS
```

### 83:8E7D

Impact initialization, animation and deferred cleanup.

```asm
; Source    M   X   Instruction       Interpretation
83:8E7D   8   8   LDA $0F
83:8E7F   8   8   BPL $83:8E85      ; Examine the previous status sign before the tick.
83:8E81   8   8   LDA #$04
83:8E83   8   8   STA $02           ; Mark cleanup for the next visit.
83:8E85   8   8   JSL $8280B4       ; Keep the terminal visibility submission.
83:8E89   8   8   JSL $848FCA       ; Process the pending marker before advancing the sequence.
83:8E8D   8   8   JSL $848EEA       ; Advance even on the transition visit.
83:8E91   8   8   RTS
```

### 83:8E92

Impact initialization, animation and deferred cleanup.

```asm
; Source    M   X   Instruction       Interpretation
83:8E92   8   8   DEC $0C35         ; Release the Hadouken gate.
83:8E95   8   8   DEC $0BDD         ; Return the general weapon count.
83:8E98   8   8   JSL $8283A3       ; Clear selected record words only.
83:8E9C   8   8   RTS
```

### 82:83A3

Return the weapon slot.

```asm
; Source    M   X   Instruction       Interpretation
82:83A3   8   8   REP #$20          ; The following path uses 16-bit A and 8-bit indexes.
```

### 82:83A5

Return the weapon slot.

```asm
; Source    M   X   Instruction       Interpretation
82:83A5  16   8   STZ $00           ; Clear activity and phase.
82:83A7  16   8   STZ $02           ; Clear substate and initialization latch.
82:83A9  16   8   STZ $0E           ; Clear visibility and sequence status.
82:83AB  16   8   STZ $2C           ; Clear the +$2C word while preserving fractions, velocity and link scratch.
82:83AD  16   8   SEP #$20
```

### 82:83AF

Return the weapon slot.

```asm
; Source    M   X   Instruction       Interpretation
82:83AF   8   8   RTL               ; Return to the long-call site.
```

### 82:823E

Apply signed 8.8 horizontal velocity.

```asm
; Source    M   X   Instruction       Interpretation
82:823E   8   8   PHP
82:823F   8   8   REP #$21          ; The following path uses 16-bit A and 8-bit indexes.
```

### 82:8241

Apply signed 8.8 horizontal velocity.

```asm
; Source    M   X   Instruction       Interpretation
82:8241  16   8   LDA $04
82:8243  16   8   ADC $1A           ; Add velocity to the fraction and low pixel byte.
82:8245  16   8   STA $04
82:8247  16   8   SEP #$20
```

### 82:8249

Apply signed 8.8 horizontal velocity.

```asm
; Source    M   X   Instruction       Interpretation
82:8249   8   8   BIT $1B           ; BIT preserves the outgoing carry.
82:824B   8   8   BMI $82:8255
82:824D   8   8   LDA $06
82:824F   8   8   ADC #$00          ; Extend positive velocity with zero.
82:8251   8   8   STA $06
82:8253   8   8   PLP
```

### 82:8254

Apply signed 8.8 horizontal velocity.

```asm
; Source    M   X   Instruction       Interpretation
82:8254   8   8   RTL               ; Return to the long-call site.
```

### 82:8255

Apply signed 8.8 horizontal velocity.

```asm
; Source    M   X   Instruction       Interpretation
82:8255   8   8   LDA $06
82:8257   8   8   ADC #$FF          ; Extend negative velocity with $FF.
82:8259   8   8   STA $06
82:825B   8   8   PLP               ; Restore caller flags.
```

### 82:825C

Apply signed 8.8 horizontal velocity.

```asm
; Source    M   X   Instruction       Interpretation
82:825C   8   8   RTL               ; Return to the long-call site.
```

### 82:80B4

Unsigned comparisons implement the visibility window.

```asm
; Source    M   X   Instruction       Interpretation
82:80B4   8   8   REP #$20          ; The following path uses 16-bit A and 8-bit indexes.
```

### 82:80B6

Unsigned comparisons implement the visibility window.

```asm
; Source    M   X   Instruction       Interpretation
82:80B6  16   8   SEC
82:80B7  16   8   LDA $05
82:80B9  16   8   SBC $1E4D
82:80BC  16   8   CLC
82:80BD  16   8   ADC #$0020
82:80C0  16   8   CMP #$0140        ; Accept X relative to camera from minus 32 through 287.
82:80C3  16   8   BCS $82:80D4
82:80C5  16   8   SEC
82:80C6  16   8   LDA $08
82:80C8  16   8   SBC $1E50
82:80CB  16   8   CLC
82:80CC  16   8   ADC #$0010
82:80CF  16   8   CMP #$0100        ; Accept Y from minus 16 through 239.
82:80D2  16   8   BCC $82:80D9
82:80D4  16   8   SEP #$20
```

### 82:80D6

Unsigned comparisons implement the visibility window.

```asm
; Source    M   X   Instruction       Interpretation
82:80D6   8   8   STZ $0E           ; Zero signals rejection to flight.
82:80D8   8   8   RTL
```

### 82:80D9

Unsigned comparisons implement the visibility window.

```asm
; Source    M   X   Instruction       Interpretation
82:80D9  16   8   SEP #$20          ; The following path uses 8-bit A and 8-bit indexes.
```

### 82:80DB

Unsigned comparisons implement the visibility window.

```asm
; Source    M   X   Instruction       Interpretation
82:80DB   8   8   LDA #$81
82:80DD   8   8   STA $0E           ; Set $81 before checking queue capacity.
82:80DF   8   8   SEP #$30
82:80E1   8   8   LDX $12           ; Hadouken sets this selector to zero.
82:80E3   8   8   BPL $82:80E7
82:80E5   8   8   LDX #$0A
82:80E7   8   8   JMP ($80EA,X)     ; Read the bank $82 word.
```

### 82:810B

Queue zero.

```asm
; Source    M   X   Instruction       Interpretation
82:810B   8   8   LDA $00E8
82:810E   8   8   CMP #$20          ; At 32 entries skip the append but keep the in-range result.
82:8110   8   8   BCS $82:811F
82:8112   8   8   ASL A             ; Double the count for word addresses.
82:8113   8   8   TAX
82:8114   8   8   REP #$20
```

### 82:8116

Queue zero.

```asm
; Source    M   X   Instruction       Interpretation
82:8116  16   8   TDC
82:8117  16   8   STA $0960,X       ; Append D to $0960.
82:811A  16   8   SEP #$20
```

### 82:811C

Queue zero.

```asm
; Source    M   X   Instruction       Interpretation
82:811C   8   8   INC $00E8         ; Increment the byte count.
82:811F   8   8   RTL
```

### 84:8EEA

Advance the sequence delay.

```asm
; Source    M   X   Instruction       Interpretation
84:8EEA   8   8   PHP
84:8EEB   8   8   PHB
84:8EEC   8   8   SEP #$30
84:8EEE   8   8   DEC $13           ; Decrement once.
84:8EF0   8   8   BNE $84:8F4F      ; A nonzero result skips the cursor update.
84:8EF2   8   8   LDA #$AF
84:8EF4   8   8   PHA
84:8EF5   8   8   PLB               ; Use data bank $AF on expiry.
84:8EF6   8   8   REP #$21
```

### 84:8EF8

Advance the sequence delay.

```asm
; Source    M   X   Instruction       Interpretation
84:8EF8  16   8   LDA $14
84:8EFA  16   8   ADC #$0003        ; Ordinary stride is three bytes.
84:8EFD  16   8   LDY $0F
84:8EFF  16   8   BPL $84:8F38      ; The old status chooses the relative wrap.
84:8F01  16   8   STA $14
84:8F03  16   8   ADC ($14)         ; The verified flight displacement is minus nine. The impact displacement is minus three.
84:8F05  16   8   BRA $84:8F38
```

### 84:8F07

Resolve a family directory and sequence offset.

```asm
; Source    M   X   Instruction       Interpretation
84:8F07   8   8   PHP
84:8F08   8   8   PHB
84:8F09   8   8   REP #$30          ; The following path uses 16-bit A and 16-bit indexes.
```

### 84:8F0B

Resolve a family directory and sequence offset.

```asm
; Source    M   X   Instruction       Interpretation
84:8F0B  16  16   STA $000E         ; Save the selector word. Only its low byte matters.
84:8F0E  16  16   LDA $16
84:8F10  16  16   AND #$00FF
84:8F13  16  16   STA $000C
84:8F16  16  16   ASL A
84:8F17  16  16   CLC
84:8F18  16  16   ADC $000C         ; Form three times the family.
84:8F1B  16  16   TAX
84:8F1C  16  16   LDA $AFA000,X     ; Family $AB uses $AF:A201.
84:8F20  16  16   STA $14
84:8F22  16  16   SEP #$20
```

### 84:8F24

Resolve a family directory and sequence offset.

```asm
; Source    M   X   Instruction       Interpretation
84:8F24   8  16   LDA $AFA002,X     ; Load the bank from the third byte.
84:8F28   8  16   PHA
84:8F29   8  16   PLB
84:8F2A   8  16   REP #$20
```

### 84:8F2C

Resolve a family directory and sequence offset.

```asm
; Source    M   X   Instruction       Interpretation
84:8F2C  16  16   LDA $000E
84:8F2F  16  16   AND #$00FF
84:8F32  16  16   ASL A             ; Select a word by doubling the selector.
84:8F33  16  16   TAY
84:8F34  16  16   LDA ($14),Y       ; Hadouken reads relative offsets four and fifteen at $AF:E86F and $AF:E871.
84:8F36  16  16   ADC $14           ; Add the base, producing $AF:E873 or $AF:E87E.
```

### 84:8F38

Publish the next control record.

```asm
; Source    M   X   Instruction       Interpretation
84:8F38  16  16   STA $14           ; Both entries have M16. The selection path has X16 and the delay path has X8 until SEP.
84:8F3A  16  16   SEP #$30
```

### 84:8F3C

Publish the next control record.

```asm
; Source    M   X   Instruction       Interpretation
84:8F3C   8   8   LDA ($14)
84:8F3E   8   8   STA $13           ; Flight has three two-tick delays. Impact reaches its signed status after three four-tick delays.
84:8F40   8   8   LDY #$01
84:8F42   8   8   LDA ($14),Y
84:8F44   8   8   STA $0F           ; The action tests this field before a later update.
84:8F46   8   8   INY
84:8F47   8   8   LDA ($14),Y
84:8F49   8   8   STA $17
84:8F4B   8   8   LDA #$80
84:8F4D   8   8   TSB $17           ; Mark the pending work consumed at $84:8FCA.
84:8F4F   8   8   PLB               ; Restore original bank and widths.
84:8F50   8   8   PLP
```

### 84:8F51

Publish the next control record.

```asm
; Source    M   X   Instruction       Interpretation
84:8F51   8   8   RTL               ; Return to the long-call site.
```

### 84:8FC8

Follow a pending update only when bit seven is set.

```asm
; Source    M   X   Instruction       Interpretation
84:8FC8   8   8   PLP               ; Fast exit restores P.
```

### 84:8FC9

Follow a pending update only when bit seven is set.

```asm
; Source    M   X   Instruction       Interpretation
84:8FC9   8   8   RTL               ; Return to the long-call site.
```

### 84:8FCA

Follow a pending update only when bit seven is set.

```asm
; Source    M   X   Instruction       Interpretation
84:8FCA   8   8   PHP
84:8FCB   8   8   SEP #$30
84:8FCD   8   8   LDA $84A481
84:8FD1   8   8   CMP $849D29
84:8FD5   8   8   BEQ $84:8FDA      ; Conditional side effect before the pending check.
84:8FD7   8   8   INC $1F9D
84:8FDA   8   8   LDA $17
84:8FDC   8   8   BPL $84:8FC8      ; Return if there is nothing pending.
84:8FDE   8   8   AND #$7F
84:8FE0   8   8   STA $17           ; Clear bit 7.
84:8FE2   8   8   PEA $8685
84:8FE5   8   8   PLB               ; Switch to $85 and leave $86 on the stack for the common return.
84:8FE6   8   8   REP #$30
```

### 84:8FE8

Follow a pending update only when bit seven is set.

```asm
; Source    M   X   Instruction       Interpretation
84:8FE8  16  16   LDA $10
84:8FEA  16  16   AND #$00FF
84:8FED  16  16   ASL A
84:8FEE  16  16   TAX
84:8FEF  16  16   LDA $7F8000,X
84:8FF3  16  16   STA $0000
84:8FF6  16  16   LDA $17
84:8FF8  16  16   AND #$00FF
84:8FFB  16  16   ASL A
84:8FFC  16  16   TAY
84:8FFD  16  16   CLC
84:8FFE  16  16   LDA ($31),Y       ; Index relative words at the base supplied in +$31.
84:9000  16  16   ADC $31           ; Add that base to the offset.
84:9002  16  16   TAX
```

### 84:9083

Common pending-work return.

```asm
; Source    M   X   Instruction       Interpretation
84:9083   8  16   PLB               ; Restore bank $86. X16 on an empty list, X8 on a completed list. PLP restores caller widths.
84:9084   8  16   PLP
```

### 84:9085

Common pending-work return.

```asm
; Source    M   X   Instruction       Interpretation
84:9085   8  16   RTL               ; Return to the long-call site.
```

### 80:D267

Enemy pass follows the weapon update.

```asm
; Source    M   X   Instruction       Interpretation
80:D267   8   8   LDX $1F15
80:D26A   8   8   BEQ $80:D271
80:D26C   8   8   JSR $D51D
80:D26F   8   8   BRA $80:D274      ; Continue at $80D274.
```

### 80:D271

Enemy pass follows the weapon update.

```asm
; Source    M   X   Instruction       Interpretation
80:D271   8   8   JSR $D500         ; An ordinary enemy test can observe a shot that entered flight earlier on this tick.
```

### 84:9B43

Generic target scans the same eight weapon slots.

```asm
; Source    M   X   Instruction       Interpretation
84:9B43   8   8   REP #$10          ; The following path uses 8-bit A and 16-bit indexes.
```

### 84:9B45

Generic target scans the same eight weapon slots.

```asm
; Source    M   X   Instruction       Interpretation
84:9B45   8  16   LDA $27
84:9B47   8  16   AND #$7F
84:9B49   8  16   STA $27           ; Strip the upper bit before the zero-health check.
84:9B4B   8  16   BEQ $84:9B79
84:9B4D   8  16   LDA $30
84:9B4F   8  16   BNE $84:9B79      ; Target veto skips the scan.
84:9B51   8  16   LDA $0E
84:9B53   8  16   BEQ $84:9B79      ; Require nonzero target visibility.
84:9B55   8  16   LDX #$1228        ; Start at the weapon pool base.
84:9B58   8  16   SEP #$20
84:9B5A   8  16   LDA $0000,X
84:9B5D   8  16   BEQ $84:9B6D      ; Skip empty slots.
84:9B5F   8  16   LDA $0030,X
84:9B62   8  16   BNE $84:9B6D      ; Require zero weapon veto. The test does not reject a pending phase six by itself.
84:9B64   8  16   JSL $849C0E       ; Same-bank JSL includes the bank byte.
84:9B68   8  16   BCC $84:9B6D      ; Carry clear advances to the next slot.
84:9B6A   8  16   JMP $9E10         ; First admitted overlap transfers to the damage handler.
```

### 84:9B6D

Generic target scans the same eight weapon slots.

```asm
; Source    M   X   Instruction       Interpretation
84:9B6D   8  16   REP #$21          ; The following path uses 16-bit A and 16-bit indexes.
```

### 84:9B6F

Generic target scans the same eight weapon slots.

```asm
; Source    M   X   Instruction       Interpretation
84:9B6F  16  16   TXA
84:9B70  16  16   ADC #$0040
84:9B73  16  16   TAX
84:9B74  16  16   CMP #$1428        ; Stop before $1428.
84:9B77  16  16   BCC $84:9B58
```

### 84:9B79

Generic target scans the same eight weapon slots.

```asm
; Source    M   X   Instruction       Interpretation
84:9B79   8  16   SEP #$30          ; The following path uses 8-bit A and 8-bit indexes.
```

### 84:9B7B

Generic target scans the same eight weapon slots.

```asm
; Source    M   X   Instruction       Interpretation
84:9B7B   8   8   LDA #$00          ; Return zero on no result.
84:9B7D   8   8   RTL
```

### 84:9C0E

Overlap using two data-bank descriptors and integer centers.

```asm
; Source    M   X   Instruction       Interpretation
84:9C0E   8  16   PHY
84:9C0F   8  16   LDY $20
84:9C11   8  16   BNE $84:9C16      ; Both descriptor words must be nonzero.
84:9C13   8  16   PLY
84:9C14   8  16   CLC
84:9C15   8  16   RTL
```

### 84:9C16

Overlap using two data-bank descriptors and integer centers.

```asm
; Source    M   X   Instruction       Interpretation
84:9C16   8  16   LDY $0020,X
84:9C19   8  16   BNE $84:9C1E
84:9C1B   8  16   PLY
84:9C1C   8  16   CLC               ; Null weapon descriptor returns C clear.
84:9C1D   8  16   RTL
```

### 84:9C1E

Overlap using two data-bank descriptors and integer centers.

```asm
; Source    M   X   Instruction       Interpretation
84:9C1E   8  16   REP #$20          ; The following path uses 16-bit A and 16-bit indexes.
```

### 84:9C20

Overlap using two data-bank descriptors and integer centers.

```asm
; Source    M   X   Instruction       Interpretation
84:9C20  16  16   PHX
84:9C21  16  16   LDA $0005,X
84:9C24  16  16   STA $0004         ; Capture pixel X and Y without the fractional bytes.
84:9C27  16  16   LDA $0008,X
84:9C2A  16  16   STA $0006
84:9C2D  16  16   LDA $05
84:9C2F  16  16   STA $000C
84:9C32  16  16   LDA $08
84:9C34  16  16   STA $000E
84:9C37  16  16   SEP #$20
```

### 84:9C39

Overlap using two data-bank descriptors and integer centers.

```asm
; Source    M   X   Instruction       Interpretation
84:9C39   8  16   LDA $0011,X
84:9C3C   8  16   STA $0008
84:9C3F   8  16   LDA $11
84:9C41   8  16   STA $0009
84:9C44   8  16   LDY $0020,X       ; Y becomes the weapon descriptor and X the target descriptor.
84:9C47   8  16   LDX $20
84:9C49   8  16   PHD
84:9C4A   8  16   PEA $0000
84:9C4D   8  16   PLD               ; Rebind D to zero for scratch.
84:9C4E   8  16   LDA $0002,X
84:9C51   8  16   CLC
84:9C52   8  16   ADC $0002,Y       ; Sum horizontal extents.
84:9C55   8  16   STA $00
84:9C57   8  16   STZ $01
84:9C59   8  16   LDA $0003,X
84:9C5C   8  16   CLC
84:9C5D   8  16   ADC $0003,Y       ; Sum vertical extents.
84:9C60   8  16   STA $02
84:9C62   8  16   STZ $03
84:9C64   8  16   REP #$21
```

### 84:9C66

Overlap using two data-bank descriptors and integer centers.

```asm
; Source    M   X   Instruction       Interpretation
84:9C66  16  16   LDA $0000,Y       ; For $86:BEAC the horizontal offset is zero.
84:9C69  16  16   AND #$00FF
84:9C6C  16  16   BIT #$0080
84:9C6F  16  16   BEQ $84:9C74
84:9C71  16  16   ORA #$FF00
84:9C74  16  16   BIT $07           ; Word BIT tests bit six of scratch $08 for the weapon.
84:9C76  16  16   BVC $84:9C7C
84:9C78  16  16   EOR #$FFFF
84:9C7B  16  16   INC A
84:9C7C  16  16   STA $0A
84:9C7E  16  16   STZ $10
84:9C80  16  16   LDA $0000,X
84:9C83  16  16   AND #$00FF
84:9C86  16  16   BIT #$0080
84:9C89  16  16   BEQ $84:9C8E
84:9C8B  16  16   ORA #$FF00
84:9C8E  16  16   BIT $08           ; Test the corresponding facing bit at $09 for the target.
84:9C90  16  16   BVC $84:9C96
84:9C92  16  16   EOR #$FFFF
84:9C95  16  16   INC A
84:9C96  16  16   ADC $0C
84:9C98  16  16   SEC
84:9C99  16  16   SBC $04
84:9C9B  16  16   SEC
84:9C9C  16  16   SBC $0A           ; Compute the horizontal center difference.
84:9C9E  16  16   BPL $84:9CA6
84:9CA0  16  16   DEC $10           ; Remember the sign and take the magnitude.
84:9CA2  16  16   EOR #$FFFF
84:9CA5  16  16   INC A
84:9CA6  16  16   STA $04
84:9CA8  16  16   LDA $00
84:9CAA  16  16   SEC
84:9CAB  16  16   SBC $04           ; Compare extent sum against that magnitude by subtraction.
84:9CAD  16  16   INC A             ; Add one for contact calculation without disturbing carry.
84:9CAE  16  16   STA $04
84:9CB0  16  16   BIT $0F
84:9CB2  16  16   BMI $84:9CB8
84:9CB4  16  16   EOR #$FFFF
84:9CB7  16  16   INC A
84:9CB8  16  16   STA $00
84:9CBA  16  16   BCC $84:9D01      ; Reject on horizontal separation. Touching edges are included.
84:9CBC  16  16   LDA $0001,Y       ; The signed weapon Y offset at $86:BEAD is minus one.
84:9CBF  16  16   AND #$00FF
84:9CC2  16  16   BIT #$0080
84:9CC5  16  16   BEQ $84:9CCA
84:9CC7  16  16   ORA #$FF00
84:9CCA  16  16   STA $0A
84:9CCC  16  16   STZ $10
84:9CCE  16  16   LDA $0001,X
84:9CD1  16  16   AND #$00FF
84:9CD4  16  16   BIT #$0080
84:9CD7  16  16   BEQ $84:9CDC
84:9CD9  16  16   ORA #$FF00
84:9CDC  16  16   CLC
84:9CDD  16  16   ADC $0E
84:9CDF  16  16   SEC
84:9CE0  16  16   SBC $06
84:9CE2  16  16   SEC
84:9CE3  16  16   SBC $0A           ; Form the vertical center difference.
84:9CE5  16  16   BPL $84:9CED
84:9CE7  16  16   DEC $10
84:9CE9  16  16   EOR #$FFFF
84:9CEC  16  16   INC A
84:9CED  16  16   STA $06
84:9CEF  16  16   LDA $02
84:9CF1  16  16   SEC
84:9CF2  16  16   SBC $06           ; Carry from the vertical comparison is the final overlap result.
84:9CF4  16  16   INC A
84:9CF5  16  16   STA $06
84:9CF7  16  16   BIT $0F
84:9CF9  16  16   BMI $84:9CFF
84:9CFB  16  16   EOR #$FFFF
84:9CFE  16  16   INC A
84:9CFF  16  16   STA $02
84:9D01  16  16   SEP #$20
```

### 84:9D03

Overlap using two data-bank descriptors and integer centers.

```asm
; Source    M   X   Instruction       Interpretation
84:9D03   8  16   PLD               ; Restore D and both indexes without changing C.
84:9D04   8  16   PLX
84:9D05   8  16   PLY
84:9D06   8  16   RTL
```

### 84:9E10

Target response based on class and the independent weapon selector.

```asm
; Source    M   X   Instruction       Interpretation
84:9E10   8  16   REP #$20          ; The following path uses 16-bit A and 16-bit indexes.
```

### 84:9E12

Target response based on class and the independent weapon selector.

```asm
; Source    M   X   Instruction       Interpretation
84:9E12  16  16   STX $1F1E         ; Save the 16-bit shot address.
84:9E15  16  16   LDA $000A,X
84:9E18  16  16   AND #$00FF        ; Weapon index four is a column, independent of the target class.
84:9E1B  16  16   STA $0000
84:9E1E  16  16   LDA $28
84:9E20  16  16   AND #$00FF
84:9E23  16  16   ASL A             ; Double the low target class byte.
84:9E24  16  16   TAY
84:9E25  16  16   LDA $EF37,Y       ; Read a relative row offset at $86:EF37 plus the doubled class.
84:9E28  16  16   CLC
84:9E29  16  16   ADC $0000         ; Add the unscaled column.
84:9E2C  16  16   TAY
84:9E2D  16  16   SEP #$20
```

### 84:9E2F

Target response based on class and the independent weapon selector.

```asm
; Source    M   X   Instruction       Interpretation
84:9E2F   8  16   STZ $0005
84:9E32   8  16   LDA $0000
84:9E35   8  16   STA $1F1D         ; Publish the weapon index.
84:9E38   8  16   LDA #$01
84:9E3A   8  16   STA $0004
84:9E3D   8  16   LDA #$00
84:9E3F   8  16   XBA
84:9E40   8  16   LDA $EF37,Y       ; Lookup by data bank $86. The first twenty class words give $80 for classes 0 and 19, zero for 5 and $20 for the other seventeen in column four.
84:9E43   8  16   BPL $84:9E53      ; Nonnegative values take the normal arithmetic path.
84:9E45   8  16   STX $0000
84:9E48   8  16   AND #$7F
84:9E4A   8  16   TAX
84:9E4B   8  16   JSR ($9EE5,X)     ; A negative entry indexes a bank $84 handler by its low seven bits.
84:9E4E   8  16   LDX $0000
84:9E51   8  16   BRA $84:9EA4
```

### 84:9E53

Target response based on class and the independent weapon selector.

```asm
; Source    M   X   Instruction       Interpretation
84:9E53   8  16   BNE $84:9E58
84:9E55   8  16   STZ $0004         ; A zero cost also clears the return indicator.
84:9E58   8  16   LDA $1F1D
84:9E5B   8  16   CMP #$19
84:9E5D   8  16   BEQ $84:9E63
84:9E5F   8  16   CMP #$1A
84:9E61   8  16   BNE $84:9E69      ; Selector four skips the unrelated request.
84:9E63   8  16   LDA #$3C
84:9E65   8  16   JSL $8088A2
84:9E69   8  16   LDA $27
84:9E6B   8  16   AND #$7F
84:9E6D   8  16   SEC
84:9E6E   8  16   SBC $EF37,Y       ; Subtract the selected amount from low-seven-bit health.
84:9E71   8  16   BMI $84:9E94
84:9E73   8  16   BEQ $84:9E94      ; Zero or a negative result selects the lethal path.
84:9E75   8  16   STA $27
84:9E77   8  16   LDA #$11
84:9E79   8  16   JSL $8088A2
84:9E7D   8  16   LDA #$08
84:9E7F   8  16   STA $0001,X       ; A surviving target requests phase eight even for zero damage.
84:9E82   8  16   STZ $0002,X       ; Reset impact substate and the flight latch.
84:9E85   8  16   STZ $0003,X
84:9E88   8  16   LDA $000A,X
84:9E8B   8  16   CMP #$1D
84:9E8D   8  16   BEQ $84:9EA0
84:9E8F   8  16   INC $0030,X       ; Veto further tests for this shot.
84:9E92   8  16   BRA $84:9EA0
```

### 84:9E94

Target response based on class and the independent weapon selector.

```asm
; Source    M   X   Instruction       Interpretation
84:9E94   8  16   STZ $27           ; On defeat clear target health.
84:9E96   8  16   LDA #$FF
84:9E98   8  16   STA $0004
84:9E9B   8  16   LDA #$06
84:9E9D   8  16   STA $0001,X       ; Set phase six without changing the flight latch or setting the shot veto.
84:9EA0   8  16   LDA #$80
84:9EA2   8  16   TSB $27           ; Set target health bit seven.
84:9EA4   8  16   LDA #$00
84:9EA6   8  16   STA $1F1B
84:9EA9   8  16   LDY $001A,X       ; Test the signed velocity for the direction flag.
84:9EAC   8  16   BEQ $84:9EB7
84:9EAE   8  16   BPL $84:9EC0
84:9EB0   8  16   LDA #$40
84:9EB2   8  16   STA $1F1B
84:9EB5   8  16   BRA $84:9EC0
```

### 84:9EB7

Target response based on class and the independent weapon selector.

```asm
; Source    M   X   Instruction       Interpretation
84:9EB7   8  16   LDY $0005,X       ; Zero speed falls back to comparing pixel X.
84:9EBA   8  16   CPY $05
84:9EBC   8  16   BCC $84:9EC0
84:9EBE   8  16   BRA $84:9EB0
```

### 84:9EC0

Target response based on class and the independent weapon selector.

```asm
; Source    M   X   Instruction       Interpretation
84:9EC0   8  16   LDA $0004
84:9EC3   8  16   PHA
84:9EC4   8  16   LDA $0005
84:9EC7   8  16   PHA
84:9EC8   8  16   PHX
84:9EC9   8  16   JSL $84A544       ; Compute contact using both descriptors.
84:9ECD   8  16   PLX
84:9ECE   8  16   REP #$20
```

### 84:9ED0

Target response based on class and the independent weapon selector.

```asm
; Source    M   X   Instruction       Interpretation
84:9ED0  16  16   LDA $0000
84:9ED3  16  16   STA $0033,X       ; Store integer contact X.
84:9ED6  16  16   LDA $0002
84:9ED9  16  16   STA $0035,X       ; Store integer contact Y.
84:9EDC  16  16   SEP #$30
```

### 84:9EDE

Target response based on class and the independent weapon selector.

```asm
; Source    M   X   Instruction       Interpretation
84:9EDE   8   8   PLA
84:9EDF   8   8   BEQ $84:9EE3
84:9EE1   8   8   SEP #$40          ; A marked special result forces V set.
84:9EE3   8   8   PLA               ; Return the saved response indicator in A.
84:9EE4   8   8   RTL
```

### 84:9EE9

Two special responses.

```asm
; Source    M   X   Instruction       Interpretation
84:9EE9   8  16   LDX $0000
84:9EEC   8  16   LDA #$04
84:9EEE   8  16   STA $0001,X       ; Special offset zero selects phase four.
84:9EF1   8  16   STZ $0002,X       ; Enter the same impact substate as phase eight.
84:9EF4   8  16   LDA $000A,X
84:9EF7   8  16   CMP #$1D
84:9EF9   8  16   BEQ $84:9EFE
84:9EFB   8  16   INC $0030,X       ; Increment the shot veto for selector four.
84:9EFE   8  16   STZ $0004         ; Return zero with a special marker.
84:9F01   8  16   INC $0005
84:9F04   8  16   LDA #$10
84:9F06   8  16   JSL $8088A2
84:9F0A   8  16   RTS
```

### 84:9F0B

Two special responses.

```asm
; Source    M   X   Instruction       Interpretation
84:9F0B   8  16   LDX $0000
84:9F0E   8  16   LDA #$08
84:9F10   8  16   STA $0001,X       ; Offset two selects phase eight alone. No sampled Hadouken row here required it.
84:9F13   8  16   RTS
```

### 84:A544

Calculate contact before updating +$33 and +$35.

```asm
; Source    M   X   Instruction       Interpretation
84:A544   8  16   PHP
84:A545   8  16   SEP #$20
84:A547   8  16   JSL $849C0E       ; Recompute the signed overlap values with a bank-qualified call.
84:A54B   8  16   STX $0010         ; Save the weapon address.
84:A54E   8  16   TXY
84:A54F   8  16   LDX $0020,Y
84:A552   8  16   TXY
84:A553   8  16   LDX $20           ; X holds the target descriptor and Y the weapon descriptor.
84:A555   8  16   SEP #$20
84:A557   8  16   LDA $0002,Y
84:A55A   8  16   CMP $0004
84:A55D   8  16   BCC $84:A5CE      ; Deep X overlap uses the shot center directly.
84:A55F   8  16   LSR $0005
84:A562   8  16   ROR $0004         ; Otherwise halve the positive overlap.
84:A565   8  16   LDA $0001
84:A568   8  16   BMI $84:A59B      ; Select target edge by the signed overlap.
84:A56A   8  16   LDA $0000,X
84:A56D   8  16   BIT $11
84:A56F   8  16   BVC $84:A574
84:A571   8  16   EOR #$FF
84:A573   8  16   INC A
84:A574   8  16   CMP #$00
84:A576   8  16   REP #$20
```

### 84:A578

Calculate contact before updating +$33 and +$35.

```asm
; Source    M   X   Instruction       Interpretation
84:A578  16  16   BMI $84:A57F
84:A57A  16  16   AND #$00FF
84:A57D  16  16   BRA $84:A582      ; Continue at $84A582.
```

### 84:A57F

Calculate contact before updating +$33 and +$35.

```asm
; Source    M   X   Instruction       Interpretation
84:A57F  16  16   ORA #$FF00
84:A582  16  16   CLC
84:A583  16  16   ADC $05
84:A585  16  16   STA $0008
84:A588  16  16   LDA $0002,X
84:A58B  16  16   AND #$00FF
84:A58E  16  16   CLC
84:A58F  16  16   ADC $0008
84:A592  16  16   SEC
84:A593  16  16   SBC $0004         ; Subtract the half overlap from the right edge.
84:A596  16  16   STA $0000
84:A599  16  16   BRA $84:A5DB
```

### 84:A59B

Calculate contact before updating +$33 and +$35.

```asm
; Source    M   X   Instruction       Interpretation
84:A59B   8  16   LDA $0000,X
84:A59E   8  16   BIT $11           ; Adjust target center for facing.
84:A5A0   8  16   BVC $84:A5A5
84:A5A2   8  16   EOR #$FF
84:A5A4   8  16   INC A
84:A5A5   8  16   CMP #$00
84:A5A7   8  16   REP #$20
```

### 84:A5A9

Calculate contact before updating +$33 and +$35.

```asm
; Source    M   X   Instruction       Interpretation
84:A5A9  16  16   BMI $84:A5B0
84:A5AB  16  16   AND #$00FF
84:A5AE  16  16   BRA $84:A5B3      ; Continue at $84A5B3.
```

### 84:A5B0

Calculate contact before updating +$33 and +$35.

```asm
; Source    M   X   Instruction       Interpretation
84:A5B0  16  16   ORA #$FF00
84:A5B3  16  16   CLC
84:A5B4  16  16   ADC $05
84:A5B6  16  16   PHA
84:A5B7  16  16   LDA $0002,X
84:A5BA  16  16   AND #$00FF
84:A5BD  16  16   STA $0008
84:A5C0  16  16   PLA
84:A5C1  16  16   SEC
84:A5C2  16  16   SBC $0008
84:A5C5  16  16   CLC
84:A5C6  16  16   ADC $0004         ; Add the half overlap to the left edge.
84:A5C9  16  16   STA $0000
84:A5CC  16  16   BRA $84:A5DB
```

### 84:A5CE

Calculate contact before updating +$33 and +$35.

```asm
; Source    M   X   Instruction       Interpretation
84:A5CE   8  16   REP #$20          ; The following path uses 16-bit A and 16-bit indexes.
```

### 84:A5D0

Calculate contact before updating +$33 and +$35.

```asm
; Source    M   X   Instruction       Interpretation
84:A5D0  16  16   PHY
84:A5D1  16  16   LDY $0010
84:A5D4  16  16   LDA $0005,Y       ; Use the weapon pixel X on the deep branch.
84:A5D7  16  16   STA $0000
84:A5DA  16  16   PLY
84:A5DB  16  16   SEP #$20
```

### 84:A5DD

Calculate contact before updating +$33 and +$35.

```asm
; Source    M   X   Instruction       Interpretation
84:A5DD   8  16   LDA $0003,Y
84:A5E0   8  16   CMP $0006
84:A5E3   8  16   BCC $84:A642      ; Repeat the extent test vertically.
84:A5E5   8  16   LSR $0007
84:A5E8   8  16   ROR $0006
84:A5EB   8  16   LDA $0003
84:A5EE   8  16   BMI $84:A618      ; Select target edge by vertical sign.
84:A5F0   8  16   LDA $0001,X
84:A5F3   8  16   REP #$20
```

### 84:A5F5

Calculate contact before updating +$33 and +$35.

```asm
; Source    M   X   Instruction       Interpretation
84:A5F5  16  16   BMI $84:A5FC
84:A5F7  16  16   AND #$00FF
84:A5FA  16  16   BRA $84:A5FF      ; Continue at $84A5FF.
```

### 84:A5FC

Calculate contact before updating +$33 and +$35.

```asm
; Source    M   X   Instruction       Interpretation
84:A5FC  16  16   ORA #$FF00
84:A5FF  16  16   CLC
84:A600  16  16   ADC $08
84:A602  16  16   STA $0008
84:A605  16  16   LDA $0003,X
84:A608  16  16   AND #$00FF
84:A60B  16  16   CLC
84:A60C  16  16   ADC $0008
84:A60F  16  16   SEC
84:A610  16  16   SBC $0006         ; Subtract half overlap from the lower edge.
84:A613  16  16   STA $0002
84:A616  16  16   BRA $84:A64D
```

### 84:A618

Calculate contact before updating +$33 and +$35.

```asm
; Source    M   X   Instruction       Interpretation
84:A618   8  16   LDA $0001,X
84:A61B   8  16   REP #$20          ; The following path uses 16-bit A and 16-bit indexes.
```

### 84:A61D

Calculate contact before updating +$33 and +$35.

```asm
; Source    M   X   Instruction       Interpretation
84:A61D  16  16   BMI $84:A624
84:A61F  16  16   AND #$00FF
84:A622  16  16   BRA $84:A627      ; Continue at $84A627.
```

### 84:A624

Calculate contact before updating +$33 and +$35.

```asm
; Source    M   X   Instruction       Interpretation
84:A624  16  16   ORA #$FF00
84:A627  16  16   CLC
84:A628  16  16   ADC $08
84:A62A  16  16   PHA
84:A62B  16  16   LDA $0003,X
84:A62E  16  16   AND #$00FF
84:A631  16  16   STA $0008
84:A634  16  16   PLA
84:A635  16  16   SEC
84:A636  16  16   SBC $0008
84:A639  16  16   CLC
84:A63A  16  16   ADC $0006         ; Add half overlap to the upper edge.
84:A63D  16  16   STA $0002
84:A640  16  16   BRA $84:A64D
```

### 84:A642

Calculate contact before updating +$33 and +$35.

```asm
; Source    M   X   Instruction       Interpretation
84:A642   8  16   REP #$20          ; The following path uses 16-bit A and 16-bit indexes.
```

### 84:A644

Calculate contact before updating +$33 and +$35.

```asm
; Source    M   X   Instruction       Interpretation
84:A644  16  16   LDY $0010
84:A647  16  16   LDA $0008,Y       ; Deep Y uses the shot pixel Y.
84:A64A  16  16   STA $0002
84:A64D  16  16   PLP               ; Restore caller widths and flags.
```

### 84:A64E

Calculate contact before updating +$33 and +$35.

```asm
; Source    M   X   Instruction       Interpretation
84:A64E   8  16   RTL               ; Return to the long-call site.
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `docs/parity/native-dispatch/x1.md`
- `docs/parity/secret-techniques/x1-hadouken-native.csv`
- `docs/parity/secret-techniques/x1-hadouken-native.json`
- `XSharp/Engine/Players/X1HadoukenActionControl.cs`
- `XSharp/Engine/Players/X1HadoukenProjectileControl.cs`
- `XSharp/Engine/Entities/Weapons/X1HadoukenWeapon.cs`
- `XSharp.Tests/HadoukenControlTests.cs`
- `XSharp.Tests/PlayerHadoukenTests.cs`

## Open questions

- Only the existing rightward trace was checked. The sequence, opposite direction, special responses, overlap ordering and pool exhaustion are static findings. No emulator or tests were run. The input recognizer acts on already prepared player bytes. The intervening player helpers can still affect the final action.
- X1HadoukenWeapon.OnThink computes its camera test before Step moves the shot and uses 32-pixel vertical margins. The ordinary native path tests the new pixel position with Y minus camera in [-16,240). Compare edge crossings with the actual host camera dimensions. The trace does not record the camera.
- X1HadoukenProjectileControl.Hit and Reflect round contact coordinates down. Native impact initialization overwrites only the pixel words and leaves slot fractions intact. The supplied sample has zero fractions. The host also supplies the shot origin on reflection, whereas the reviewed native response calls the common contact calculator.
- The generic damage path shown here applies where a target uses $84:9B43. Custom enemy handlers can differ. Damage depends on a table row. The class indices sampled below do not establish all possible target mappings. Normalization of a raw slot, external clearing, manual weapon changes or new target checks later in one tick can affect visible outcomes.
