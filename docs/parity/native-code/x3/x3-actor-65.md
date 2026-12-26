# X3 — Stage 0C weapon-triggered pickup dispenser

X3 USA SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. The sole type 3 placement of $65 is stage $0C event 19, subtype 0, match and flags zero at (800,1240), confirmed in 12.xlevel events/native.json. Initialization replaces integer X and Y with (880,1151). On a nonzero weapon result the controller spends one of two counters before requesting an energy, health or life item. An exhausted item pool does not refund the decrement. Either counter reaching zero requests patch one and starts a 40-update teardown. The ordinary dispatcher uses byte A and indexes, consistent with the local byte immediates. Absolute tables assume data bank $06, except the map service which installs $05. Indexed code words use the program bank. The $39:A2A8..A558 span including tables has SHA-256 033424a973d8624747c3cdc52993d0e6c351e56fe8baa985a2e397e26f28e68f.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Dispenser direct page | +$01 | 1 | Even mode offset through six words. | `39:A2A8`, `39:A2CC`, `39:A322`, `39:A3A5` |
| Dispenser direct page | +$02 | 1 | Substate zero for interaction, two for delayed removal. | `39:A2CE`, `39:A33B`, `39:A344`, `39:A357` |
| Dispenser direct page | +$05 | 2 | Integer X overwritten with 880. | `39:A2FA`, `39:A497`, `39:A53B` |
| Dispenser direct page | +$08 | 2 | Integer Y overwritten with 1151. Items start 32 pixels higher. | `39:A2FF`, `39:A49C`, `39:A544` |
| Dispenser direct page | +$10 | 1 | Saved mask restored at each active update. | `39:A2C8`, `39:A32C`, `39:A32E` |
| Dispenser direct page | +$11 | 1 | Attributes with bits $30 added. Hits and even response counts clear $0E. | `39:A2C6`, `39:A37B`, `39:A414` |
| Dispenser direct page | +$20 | 2 | Descriptor offset $EDFE with radii 16 and 32. | `39:A304` |
| Dispenser direct page | +$28 | 1 | Receiver two, temporarily replaced with one during the delay. | `39:A2E5`, `39:A3FE`, `39:A403`, `39:A40A` |
| Dispenser direct page | +$34 | 1 | Teardown countdown, initially 40. | `39:A35B`, `39:A39F`, `39:A3A5` |
| Dispenser direct page | +$35 | 1 | Predecremented delay. One when ready, 120 after an accepted result. | `39:A2E9`, `39:A369`, `39:A377`, `39:A3F7`, `39:A40C` |
| Dispenser direct page | +$36 | 1 | Eight-count reserve consumed by smaller energy and health requests. | `39:A2F1`, `39:A43B`, `39:A443`, `39:A4C9` |
| Dispenser direct page | +$37 | 1 | Two-count reserve for larger items. Life attempts force it to zero. | `39:A2ED`, `39:A3D4`, `39:A3DC`, `39:A42B`, `39:A433`, `39:A4CD` |
| Dispenser direct page | +$38 | 1 | Periodic effect flag latched by a nonzero result. | `39:A2F3`, `39:A334`, `39:A373` |
| Low WRAM | $1FDA | 1 | Tested against $FF at initialization. | `39:A2D0`, `39:A2D3` |
| Low WRAM | $1F5F | 1 | Bit zero clears on $FF and sets otherwise. | `39:A2D9`, `39:A2E0` |
| Low WRAM | $1F2F | 1 | Matched weapon column used to classify the reward. | `04:CF03`, `39:A3A8`, `39:A3C2` |
| Low WRAM | $09CB | 1 | Teardown tests masks three and seven separately. | `39:A38B`, `39:A395` |
| Low WRAM | $09CC | 1 | Recurring effect clock masked by seven. | `39:A4EB`, `39:A4EE` |
| ROM bank $06 | $EE08 + 2*i | 2 | Eight signed X,Y byte pairs. Magnitudes 14 or 8 horizontally, 24 or 8 vertically. | `39:A4DB`, `39:A4DD`, `39:A4E1` |
| Stage object indexed by X | +$0A | 1 | ID one weapon energy, two health, four reserve life. The factories write no owner pointer. | `39:A458`, `39:A472`, `39:A48C` |
| Stage object indexed by X | +$0B | 1 | Energy requests zero or one, health zero or two. Life has no explicit store here. | `39:A45C`, `39:A476`, `01:D547`, `01:D8B8`, `01:D998` |
| Stage object indexed by X | +$1A | 2 | Horizontal speed initially plus or minus 128 subpixels. Child setup can replace it. | `39:A4B8`, `01:D44F`, `01:D732`, `01:D991` |
| Stage object indexed by X | +$1C | 2 | Factory velocity $FF00, potentially replaced by $02F5 or zero. | `39:A4BE`, `01:D454`, `01:D737`, `01:D996` |
| Stage object indexed by X | +$1E | 1 | Low acceleration byte $40. Child setup can replace it with $37 and clear the high byte. | `39:A4C5`, `01:D460`, `01:D743`, `01:D9A2` |
| Low WRAM | $002C | 4 | Two consecutive integer anchors X minus eight and Y minus sixteen. | `39:A541`, `39:A54A`, `02:C496`, `02:C49F` |
| Low WRAM | $1FB4 | 1 | Reserve-life count capped at nine. | `01:DAA3`, `01:DAAA`, `01:DAB5` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:FAF9` | `00 FD` | `80` | `80:FD00` | `80:DD24` | Enemy $65 word in the bank $80 program table. |
| `80:FD01` | `A8 A2 39` | encoded | `39:A2A8` | `80:FD00` | Long call to the type 3 ID $65 routine. |
| `39:A2AE` | `BA A2` | `39` | `39:A2BA` | `39:A2AA` | Mode 0. Initialize. |
| `39:A2B0` | `2C A3` | `39` | `39:A32C` | `39:A2AA` | Mode 2. Active controller. |
| `39:A2B2` | `62 A3` | `39` | `39:A362` | `39:A2AA` | Mode 4. Retire. |
| `39:A2B4` | `13 A3` | `39` | `39:A313` | `39:A2AA` | Mode 6. Conditional shared response. |
| `39:A2B6` | `20 A3` | `39` | `39:A320` | `39:A2AA` | Mode 8. Resume active processing. |
| `39:A2B8` | `27 A3` | `39` | `39:A327` | `39:A2AA` | Mode 10. Shared hit handling. |
| `39:A2BB` | `5C E1 02` | encoded | `02:E15C` | `39:A2BA` | Common initialization service returns M8/X8. |
| `39:A35E` | `67 A3` | `39` | `39:A367` | `39:A346` | Substate zero checks for a hit. |
| `39:A360` | `8B A3` | `39` | `39:A38B` | `39:A346` | Substate two runs delayed removal. |
| `39:A339` | `EB A4` | `39` | `39:A4EB` | `39:A338` | Recurring effect gate. |
| `39:A340` | `F7 A3` | `39` | `39:A3F7` | `39:A33F` | Return nonzero to suppress a fresh drop. |
| `39:A34E` | `C9 A4` | `39` | `39:A4C9` | `39:A34D` | Exhaustion predicate. |
| `39:A353` | `39 A5` | `39` | `39:A539` | `39:A352` | Commit the stage patch. |
| `39:A363` | `28 D9 02` | encoded | `02:D928` | `39:A362` | Clear the slot. |
| `39:A36C` | `74 CB 04` | encoded | `04:CB74` | `39:A36B` | Common receiver scan. |
| `39:A37E` | `A8 A3` | `39` | `39:A3A8` | `39:A37D` | First column group. |
| `39:A383` | `C2 A3` | `39` | `39:A3C2` | `39:A382` | Life group. |
| `39:A388` | `DC A3` | `39` | `39:A3DC` | `39:A387` | Remaining columns. |
| `39:A393` | `D7 A4` | `39` | `39:A4D7` | `39:A392` | First random offset. |
| `39:A39D` | `D7 A4` | `39` | `39:A4D7` | `39:A39C` | Second random offset. |
| `39:A3BD` | `19 A4` | `39` | `39:A419` | `39:A3BC` | Four-way branch. |
| `39:A3D7` | `7F A4` | `39` | `39:A47F` | `39:A3D6` | Life request. |
| `39:A406` | `74 CB 04` | encoded | `04:CB74` | `39:A405` | Temporary receiver-one scan on the 119 intervening eligible calls. |
| `39:A430` | `65 A4` | `39` | `39:A465` | `39:A42F` | Health, subtype zero. |
| `39:A438` | `4B A4` | `39` | `39:A44B` | `39:A437` | Energy, subtype zero. |
| `39:A440` | `4B A4` | `39` | `39:A44B` | `39:A43F` | Energy, subtype one. |
| `39:A448` | `65 A4` | `39` | `39:A465` | `39:A447` | Health, subtype two. |
| `39:A44E` | `3F D8 02` | encoded | `02:D83F` | `39:A44D` | Search sixteen $30-byte records at $1518 through $1817. Free status and mode return Z set with a word index. |
| `39:A468` | `3F D8 02` | encoded | `02:D83F` | `39:A467` | Search sixteen $30-byte records at $1518 through $1817. Free status and mode return Z set with a word index. |
| `39:A482` | `3F D8 02` | encoded | `02:D83F` | `39:A481` | Search sixteen $30-byte records at $1518 through $1817. Free status and mode return Z set with a word index. |
| `39:A460` | `95 A4` | `39` | `39:A495` | `39:A45F` | Common item placement and initial motion. |
| `39:A47A` | `95 A4` | `39` | `39:A495` | `39:A479` | Common item placement and initial motion. |
| `39:A490` | `95 A4` | `39` | `39:A495` | `39:A48F` | Common item placement and initial motion. |
| `39:A4A7` | `08 D3 04` | encoded | `04:D308` | `39:A4A6` | Direction helper entered with M16/X16. |
| `39:A4E5` | `D5 DE 02` | encoded | `02:DED5` | `39:A4E4` | Signed packed displacement in wide A. |
| `39:A4F3` | `59 D8 02` | encoded | `02:D859` | `39:A4F2` | Search $1818 through $1D17 with stride $20, independent of item slots. |
| `39:A555` | `11 C4 02` | encoded | `02:C411` | `39:A554` | Map service reads the two scratch coordinates. |
| `05:E7E5` | `79 F0` | `05` | `05:F079` | `02:C433` | Data-bank pointer to stage $0C patch one at X = $AC. |
| `80:F49D` | `D2 F4` | `80` | `80:F4D2` | `80:DB04` | Weapon energy stage object. |
| `80:F4D3` | `EC D3 01` | encoded | `01:D3EC` | `80:F4D2` | Weapon energy handler. |
| `80:F49F` | `D7 F4` | `80` | `80:F4D7` | `80:DB04` | Health stage object. |
| `80:F4D8` | `BD D6 01` | encoded | `01:D6BD` | `80:F4D7` | Health handler. |
| `80:F4A3` | `DC F4` | `80` | `80:F4DC` | `80:DB04` | Reserve life stage object. |
| `80:F4DD` | `33 D9 01` | encoded | `01:D933` | `80:F4DC` | Reserve life handler. |
| `01:D43F` | `47 D4` | `01` | `01:D447` | `01:D43C` | Initial energy motion. |
| `01:D722` | `2A D7` | `01` | `01:D72A` | `01:D71F` | Initial health motion. |
| `01:D983` | `89 D9` | `01` | `01:D989` | `01:D980` | Initial life motion. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DD10

Dispatch an enemy slot using the bank $80 LoROM mirror.

```asm
; Source    M   X   Instruction       Interpretation
80:DD10   8   8   REP #$20
80:DD12  16   8   LDA $05
80:DD14  16   8   STA $22           ; Save integer X.
80:DD16  16   8   LDA $08
80:DD18  16   8   STA $24           ; Save integer Y.
80:DD1A  16   8   SEP #$20          ; Narrow A.
80:DD1C   8   8   LDA #$80
80:DD1E   8   8   TRB $0E           ; Clear bit seven of +$0E.
80:DD20   8   8   LDA $0A
80:DD22   8   8   ASL A             ; Double ID $65.
80:DD23   8   8   TAX
80:DD24   8   8   JMP ($FA2F,X)     ; Offset $CA from $FA2F selects $80:FAF9.
```

### 80:FD00

Call the local controller.

```asm
; Source    M   X   Instruction       Interpretation
80:FD00   8   8   JSL $39A2A8       ; Invoke bank $39 on the current direct page.
80:FD04   8   8   RTS               ; Return to the scanner.
```

### 39:A2A8

Dispatch by mode offset.

```asm
; Source    M   X   Instruction       Interpretation
39:A2A8   8   8   LDX $01           ; Read the even mode byte.
39:A2AA   8   8   JSR ($A2AE,X)     ; Select one of six consecutive words from $A2AE.
39:A2AD   8   8   RTL               ; Return long to the bridge.
```

### 39:A2BA

Initialize and test a shared completion byte.

```asm
; Source    M   X   Instruction       Interpretation
39:A2BA   8   8   JSL $02E15C       ; $02:E15C indexes $06:E28E with 5 * ($65 - 1). The row at $06:E482 supplies contact 1, HP 64 and receiver two.
39:A2BE   8   8   LDA #$06
39:A2C0   8   8   STA $12           ; Set +$12 to six.
39:A2C2   8   8   LDA $11
39:A2C4   8   8   ORA #$30
39:A2C6   8   8   STA $11           ; Add attribute bits $30.
39:A2C8   8   8   STA $10           ; Save the mask.
39:A2CA   8   8   LDA #$02
39:A2CC   8   8   STA $01           ; Enter active mode.
39:A2CE   8   8   STZ $02           ; Start substate zero.
39:A2D0   8   8   LDA $1FDA
39:A2D3   8   8   CMP #$FF
39:A2D5   8   8   BNE $39:A2DE      ; Only $FF reaches the clear-bit path.
39:A2D7   8   8   LDA #$01
39:A2D9   8   8   TRB $1F5F         ; Clear bit zero of $1F5F.
39:A2DC   8   8   BRA $39:A2E3      ; Continue setup on either result.
```

### 39:A2DE

Set the bit for all other values.

```asm
; Source    M   X   Instruction       Interpretation
39:A2DE   8   8   LDA #$01
39:A2E0   8   8   TSB $1F5F         ; Set bit zero of $1F5F without changing other bits.
```

### 39:A2E3

Seed response timing, resources and coordinates.

```asm
; Source    M   X   Instruction       Interpretation
39:A2E3   8   8   LDA #$02
39:A2E5   8   8   STA $28           ; Reinstate receiver two.
39:A2E7   8   8   LDA #$01
39:A2E9   8   8   STA $35           ; One allows an immediate normal scan after decrement.
39:A2EB   8   8   LDA #$02
39:A2ED   8   8   STA $37           ; Start +$37 at two.
39:A2EF   8   8   LDA #$08
39:A2F1   8   8   STA $36           ; Start +$36 at eight.
39:A2F3   8   8   STZ $38           ; Clear recurring effect flag.
39:A2F5   8   8   REP #$20
39:A2F7  16   8   LDA #$0370
39:A2FA  16   8   STA $05           ; Set integer X to $0370.
39:A2FC  16   8   LDA #$047F
39:A2FF  16   8   STA $08           ; Set integer Y to $047F.
39:A301  16   8   LDA #$EDFE
39:A304  16   8   STA $20           ; Use descriptor $06:EDFE centered with radii 16 and 32.
39:A306  16   8   SEP #$20
39:A308   8   8   LDA #$00
39:A30A   8   8   JSL $04B967       ; Initialize script zero.
39:A30E   8   8   JSL $02D636       ; Refresh visibility.
39:A312   8   8   RTS
```

### 39:A313

Conditional shared response.

```asm
; Source    M   X   Instruction       Interpretation
39:A313   8   8   LDA $33
39:A315   8   8   BMI $39:A31B      ; Negative +$33 enters the service immediately.
39:A317   8   8   DEC $30           ; Otherwise decrement +$30.
39:A319   8   8   BNE $39:A32C      ; A nonzero count continues into active mode in the same call.
39:A31B   8   8   JSL $02DB3F       ; Call the shared handler.
39:A31F   8   8   RTS
```

### 39:A320

Resume active mode.

```asm
; Source    M   X   Instruction       Interpretation
39:A320   8   8   LDA #$02
39:A322   8   8   STA $01           ; Restore mode two.
39:A324   8   8   BRA $39:A32C      ; Branch straight to the active handler.
```

### 39:A327

Mode ten.

```asm
; Source    M   X   Instruction       Interpretation
39:A327   8   8   JSL $02DDF6       ; Delegate to the shared hit routine.
39:A32B   8   8   RTS
```

### 39:A32C

Order recurring effects, gating, state work and exhaustion.

```asm
; Source    M   X   Instruction       Interpretation
39:A32C   8   8   LDA $10
39:A32E   8   8   TSB $11           ; Reapply the stored flags.
39:A330   8   8   JSL $02D636       ; Refresh visibility.
39:A334   8   8   LDA $38
39:A336   8   8   BEQ $39:A33B      ; Skip the recurring effect until armed.
39:A338   8   8   JSR $A4EB         ; Run before substate dispatch, even during teardown.
39:A33B   8   8   LDA $02
39:A33D   8   8   BNE $39:A344      ; Nonzero substate bypasses response timing.
39:A33F   8   8   JSR $A3F7         ; Test the delay.
39:A342   8   8   BNE $39:A35D      ; Pending returns without spending counters.
39:A344   8   8   LDX $02
39:A346   8   8   JSR ($A35E,X)     ; Index the two bank $39 words.
39:A349   8   8   LDA $02
39:A34B   8   8   BNE $39:A35D      ; Skip exhaustion during teardown.
39:A34D   8   8   JSR $A4C9         ; Check after the hit handler.
39:A350   8   8   BEQ $39:A35D      ; Both counters nonzero ends this update.
39:A352   8   8   JSR $A539         ; Change the stage map.
39:A355   8   8   LDA #$02
39:A357   8   8   STA $02           ; Enter substate two.
39:A359   8   8   LDA #$28
39:A35B   8   8   STA $34           ; Arm 40 calls before retirement.
39:A35D   8   8   RTS
```

### 39:A362

Release on a later mode-four call.

```asm
; Source    M   X   Instruction       Interpretation
39:A362   8   8   JSL $02D928       ; Clear the slot through the ordinary record service.
39:A366   8   8   RTS
```

### 39:A367

Classify a nonzero weapon result.

```asm
; Source    M   X   Instruction       Interpretation
39:A367   8   8   LDA #$01
39:A369   8   8   STA $35           ; Reset the eligible timer to one.
39:A36B   8   8   JSL $04CB74       ; Poll weapons with receiver two. The scan records the matched column at $1F2F.
39:A36F   8   8   BEQ $39:A38A      ; Zero leaves both counters untouched.
39:A371   8   8   LDA #$01
39:A373   8   8   STA $38           ; Arm periodic effects.
39:A375   8   8   LDA #$78
39:A377   8   8   STA $35           ; Load 120 for the response interval.
39:A379   8   8   LDA #$0E
39:A37B   8   8   TRB $11           ; Clear mask $0E.
39:A37D   8   8   JSR $A3A8         ; Try the first group.
39:A380   8   8   BNE $39:A38A      ; Skip the rest if recognized.
39:A382   8   8   JSR $A3C2         ; Check the life group.
39:A385   8   8   BNE $39:A38A      ; A match stops classification.
39:A387   8   8   JSR $A3DC         ; Handle all other accepted results.
39:A38A   8   8   RTS
```

### 39:A38B

Run independent four- and eight-tick effect tests.

```asm
; Source    M   X   Instruction       Interpretation
39:A38B   8   8   LDA $09CB
39:A38E   8   8   AND #$03
39:A390   8   8   BNE $39:A395      ; Skip the first request unless $09CB is divisible by four.
39:A392   8   8   JSR $A4D7         ; Submit one offset request.
39:A395   8   8   LDA $09CB
39:A398   8   8   AND #$07
39:A39A   8   8   BNE $39:A39F      ; The second test is independent.
39:A39C   8   8   JSR $A4D7         ; Multiples of eight request two effects on the same call.
39:A39F   8   8   DEC $34           ; Decrement once after both tests.
39:A3A1   8   8   BNE $39:A3A7      ; Wait until zero.
39:A3A3   8   8   LDA #$04
39:A3A5   8   8   STA $01           ; Switch to mode four.
39:A3A7   8   8   RTS
```

### 39:A3A8

Recognize columns $00, $01, $06 and $0A.

```asm
; Source    M   X   Instruction       Interpretation
39:A3A8   8   8   LDA $1F2F
39:A3AB   8   8   BEQ $39:A3BC      ; Column zero matches.
39:A3AD   8   8   CMP #$01
39:A3AF   8   8   BEQ $39:A3BC      ; Accept one.
39:A3B1   8   8   CMP #$06
39:A3B3   8   8   BEQ $39:A3BC      ; Also six.
39:A3B5   8   8   CMP #$0A
39:A3B7   8   8   BEQ $39:A3BC      ; Also ten.
39:A3B9   8   8   LDA #$00          ; Return zero otherwise.
39:A3BB   8   8   RTS
```

### 39:A3BC

Handle the first group.

```asm
; Source    M   X   Instruction       Interpretation
39:A3BC   8   8   JSR $A419         ; Choose using the RNG low nibble.
39:A3BF   8   8   LDA #$01          ; Return one even if allocation failed.
39:A3C1   8   8   RTS
```

### 39:A3C2

Recognize columns $02, $04 and $05.

```asm
; Source    M   X   Instruction       Interpretation
39:A3C2   8   8   LDA $1F2F
39:A3C5   8   8   CMP #$02
39:A3C7   8   8   BEQ $39:A3D4      ; Accept two.
39:A3C9   8   8   CMP #$04
39:A3CB   8   8   BEQ $39:A3D4      ; Accept four.
39:A3CD   8   8   CMP #$05
39:A3CF   8   8   BEQ $39:A3D4      ; Accept five.
39:A3D1   8   8   LDA #$00          ; Return zero otherwise.
39:A3D3   8   8   RTS
```

### 39:A3D4

Force exhaustion before requesting a life.

```asm
; Source    M   X   Instruction       Interpretation
39:A3D4   8   8   STZ $37           ; Zero +$37 immediately.
39:A3D6   8   8   JSR $A47F         ; Attempt ID four.
39:A3D9   8   8   LDA #$01          ; Ignore allocation status and return one.
39:A3DB   8   8   RTS
```

### 39:A3DC

Spend +$37 for remaining columns.

```asm
; Source    M   X   Instruction       Interpretation
39:A3DC   8   8   DEC $37           ; Decrement before the draw.
39:A3DE   8   8   JSL $04BE35       ; Call the shared RNG.
39:A3E2   8   8   AND #$0F
39:A3E4   8   8   CMP #$0C
39:A3E6   8   8   BCS $39:A3EF      ; Nibble 12 through 15 selects energy.
39:A3E8   8   8   LDY #$00
39:A3EA   8   8   JSR $A465         ; Nibble zero through eleven requests health subtype zero.
39:A3ED   8   8   BRA $39:A3F4      ; Join the handled return.
```

### 39:A3EF

Upper fallback range.

```asm
; Source    M   X   Instruction       Interpretation
39:A3EF   8   8   LDY #$00          ; Subtype zero.
39:A3F1   8   8   JSR $A44B         ; Request weapon energy.
39:A3F4   8   8   LDA #$01          ; Return handled.
39:A3F6   8   8   RTS
```

### 39:A3F7

Decrement before testing eligibility.

```asm
; Source    M   X   Instruction       Interpretation
39:A3F7   8   8   DEC $35           ; Decrement the delay.
39:A3F9   8   8   BNE $39:A3FE      ; Scan with a restricted receiver while nonzero.
39:A3FB   8   8   LDA #$00          ; Permit the normal scan on the 120th eligible call after a hit.
39:A3FD   8   8   RTS
```

### 39:A3FE

Preserve weapon interaction during suppression.

```asm
; Source    M   X   Instruction       Interpretation
39:A3FE   8   8   LDA $28
39:A400   8   8   PHA               ; Stack the current receiver.
39:A401   8   8   LDA #$01
39:A403   8   8   STA $28           ; Select receiver one.
39:A405   8   8   JSL $04CB74       ; Run a scan and discard its result.
39:A409   8   8   PLA
39:A40A   8   8   STA $28           ; Restore the receiver.
39:A40C   8   8   LDA $35
39:A40E   8   8   AND #$01
39:A410   8   8   BNE $39:A416      ; Odd counts keep the restored attributes.
39:A412   8   8   LDA #$0E
39:A414   8   8   TRB $11           ; Even counts clear mask $0E.
39:A416   8   8   LDA #$01          ; Return one to suppress normal processing.
39:A418   8   8   RTS
```

### 39:A419

Classify the RNG nibble.

```asm
; Source    M   X   Instruction       Interpretation
39:A419   8   8   JSL $04BE35       ; Draw once.
39:A41D   8   8   AND #$0F
39:A41F   8   8   CMP #$03
39:A421   8   8   BCC $39:A43B      ; Values zero through two go to $A43B.
39:A423   8   8   CMP #$08
39:A425   8   8   BCC $39:A443      ; Three through seven go to $A443.
39:A427   8   8   CMP #$0C
39:A429   8   8   BCC $39:A433      ; Eight through eleven go to $A433.
39:A42B   8   8   DEC $37           ; Twelve through fifteen decrement +$37.
39:A42D   8   8   LDY #$00
39:A42F   8   8   JSR $A465         ; Request health subtype zero.
39:A432   8   8   RTS
```

### 39:A433

Eight through eleven.

```asm
; Source    M   X   Instruction       Interpretation
39:A433   8   8   DEC $37           ; Decrement +$37.
39:A435   8   8   LDY #$00
39:A437   8   8   JSR $A44B         ; Request energy subtype zero.
39:A43A   8   8   RTS
```

### 39:A43B

Zero through two.

```asm
; Source    M   X   Instruction       Interpretation
39:A43B   8   8   DEC $36           ; Decrement +$36.
39:A43D   8   8   LDY #$01
39:A43F   8   8   JSR $A44B         ; Request energy subtype one.
39:A442   8   8   RTS
```

### 39:A443

Three through seven.

```asm
; Source    M   X   Instruction       Interpretation
39:A443   8   8   DEC $36           ; Decrement +$36.
39:A445   8   8   LDY #$02
39:A447   8   8   JSR $A465         ; Request health subtype two.
39:A44A   8   8   RTS
```

### 39:A44B

Allocate a weapon-energy stage object.

```asm
; Source    M   X   Instruction       Interpretation
39:A44B   8   8   REP #$10
39:A44D   8  16   JSL $02D83F       ; Request a word slot address in X.
39:A451   8  16   BNE $39:A462      ; On failure skip all writes.
39:A453   8  16   INC $0000,X       ; Activate the slot.
39:A456   8  16   LDA #$01
39:A458   8  16   STA $000A,X       ; Set ID one.
39:A45B   8  16   TYA
39:A45C   8  16   STA $000B,X       ; Store the subtype.
39:A45F   8  16   JSR $A495         ; Set up common launch.
39:A462   8  16   SEP #$10          ; Restore byte indexes.
39:A464   8   8   RTS
```

### 39:A465

Allocate a health object.

```asm
; Source    M   X   Instruction       Interpretation
39:A465   8   8   REP #$10
39:A467   8  16   JSL $02D83F       ; Search the same pool.
39:A46B   8  16   BNE $39:A47C      ; No refund if unavailable.
39:A46D   8  16   INC $0000,X       ; Activate.
39:A470   8  16   LDA #$02
39:A472   8  16   STA $000A,X       ; Set ID two.
39:A475   8  16   TYA
39:A476   8  16   STA $000B,X       ; Set subtype.
39:A479   8  16   JSR $A495         ; Set up launch.
39:A47C   8  16   SEP #$10          ; Restore byte indexes.
39:A47E   8   8   RTS
```

### 39:A47F

Allocate a reserve life.

```asm
; Source    M   X   Instruction       Interpretation
39:A47F   8   8   REP #$10
39:A481   8  16   JSL $02D83F       ; Search the stage object pool.
39:A485   8  16   BNE $39:A492      ; Failure skips all writes.
39:A487   8  16   INC $0000,X       ; Activate.
39:A48A   8  16   LDA #$04
39:A48C   8  16   STA $000A,X       ; Set ID four. No explicit +$0B initialization here.
39:A48F   8  16   JSR $A495         ; Set up launch.
39:A492   8  16   SEP #$10          ; Restore byte indexes.
39:A494   8   8   RTS
```

### 39:A495

Position the new object.

```asm
; Source    M   X   Instruction       Interpretation
39:A495   8  16   REP #$30          ; Widen both register groups.
39:A497  16  16   LDA $05
39:A499  16  16   STA $0005,X       ; Copy integer X only.
39:A49C  16  16   LDA $08
39:A49E  16  16   SEC
39:A49F  16  16   SBC #$0020        ; Subtract 32 from integer Y.
39:A4A2  16  16   STA $0008,X       ; Set Y. At the initial position the item starts at (880,1119).
39:A4A5  16  16   PHX               ; Save its slot index.
39:A4A6  16  16   JSL $04D308       ; Call the direction helper with parent DP.
39:A4AA  16  16   PLX               ; Restore the index.
39:A4AB  16  16   CMP #$0010        ; Compare the full returned word against 16.
39:A4AE  16  16   BPL $39:A4B5      ; Nonnegative subtraction selects $FF80.
39:A4B0  16  16   LDA #$0080        ; Otherwise select $0080.
39:A4B3  16  16   BRA $39:A4B8      ; Join the store.
```

### 39:A4B5

Seed velocity and acceleration.

```asm
; Source    M   X   Instruction       Interpretation
39:A4B5  16  16   LDA #$FF80        ; Select -128 on this branch.
39:A4B8  16  16   STA $001A,X       ; Store the signed horizontal word.
39:A4BB  16  16   LDA #$FF00
39:A4BE  16  16   STA $001C,X       ; Write $FF00 to vertical speed.
39:A4C1  16  16   SEP #$20          ; Narrow A.
39:A4C3   8  16   LDA #$40
39:A4C5   8  16   STA $001E,X       ; Seed only the low acceleration byte with $40.
39:A4C8   8  16   RTS
```

### 39:A4C9

Check for depletion.

```asm
; Source    M   X   Instruction       Interpretation
39:A4C9   8   8   LDA $36
39:A4CB   8   8   BEQ $39:A4D4      ; Zero +$36 triggers teardown.
39:A4CD   8   8   LDA $37
39:A4CF   8   8   BEQ $39:A4D4      ; Zero +$37 does too.
39:A4D1   8   8   LDA #$00          ; Otherwise return zero.
39:A4D3   8   8   RTS
```

### 39:A4D4

Report exhaustion.

```asm
; Source    M   X   Instruction       Interpretation
39:A4D4   8   8   LDA #$01          ; Return one to trigger the patch.
39:A4D6   8   8   RTS
```

### 39:A4D7

Request one random offset.

```asm
; Source    M   X   Instruction       Interpretation
39:A4D7   8   8   JSL $04BE35       ; Consume a draw.
39:A4DB   8   8   AND #$07          ; Mask to eight choices.
39:A4DD   8   8   ASL A             ; Double for a word stride.
39:A4DE   8   8   TAY
39:A4DF   8   8   REP #$20
39:A4E1  16   8   LDA $EE08,Y       ; Read signed X then signed Y from $06:EE08 + 2*i.
39:A4E4  16   8   JSL $02DED5       ; The callee extends each byte separately and adds actor coordinates.
39:A4E8  16   8   SEP #$20          ; Restore byte A.
39:A4EA   8   8   RTS
```

### 39:A4EB

Gate the separate recurring effect.

```asm
; Source    M   X   Instruction       Interpretation
39:A4EB   8   8   LDA $09CC         ; Use $09CC instead of $09CB.
39:A4EE   8   8   AND #$07
39:A4F0   8   8   BNE $39:A538      ; Only low three bits zero continue.
39:A4F2   8   8   JSL $02D859       ; The effect allocator returns M8/X16.
```

### 39:A4F6

Choose two signed offsets only after allocation.

```asm
; Source    M   X   Instruction       Interpretation
39:A4F6   8  16   BNE $39:A536      ; No slot skips both draws.
39:A4F8   8  16   INC $0000,X       ; Activate the effect.
39:A4FB   8  16   LDA #$09
39:A4FD   8  16   STA $000A,X       ; Set ID nine.
39:A500   8  16   LDA #$80
39:A502   8  16   STA $000B,X       ; Set subtype $80.
39:A505   8  16   LDA $11
39:A507   8  16   AND #$40
39:A509   8  16   STA $000C,X       ; Copy facing bit six.
39:A50C   8  16   REP #$20
39:A50E  16  16   JSL $04BE35       ; Draw with wide A.
39:A512  16  16   AND #$001F
39:A515  16  16   LSR A             ; Shift bit zero into carry and keep magnitude zero through fifteen.
39:A516  16  16   BCC $39:A51C      ; Even keeps the positive magnitude.
39:A518  16  16   EOR #$FFFF
39:A51B  16  16   INC A             ; Finish negation.
39:A51C  16  16   CLC
39:A51D  16  16   ADC $05
39:A51F  16  16   STA $0005,X       ; Store offset X.
39:A522  16  16   JSL $04BE35       ; Draw independently for Y.
39:A526  16  16   AND #$000F
39:A529  16  16   LSR A             ; Magnitude ranges from zero through seven.
39:A52A  16  16   BCC $39:A530      ; Even keeps the positive sign.
39:A52C  16  16   EOR #$FFFF
39:A52F  16  16   INC A
39:A530  16  16   CLC
39:A531  16  16   ADC $08
39:A533  16  16   STA $0008,X       ; Store offset Y.
39:A536  16  16   SEP #$30          ; Restore byte widths.
```

### 39:A538

Return from recurring-effect processing.

```asm
; Source    M   X   Instruction       Interpretation
39:A538   8   8   RTS               ; Also reached on a failed clock test.
```

### 39:A539

Choose the stage map patch.

```asm
; Source    M   X   Instruction       Interpretation
39:A539   8   8   REP #$21
39:A53B  16   8   LDA $05
39:A53D  16   8   SEC
39:A53E  16   8   SBC #$0008        ; Subtract eight from X.
39:A541  16   8   STA $002C         ; Store anchor X 872.
39:A544  16   8   LDA $08
39:A546  16   8   SEC
39:A547  16   8   SBC #$0010        ; Subtract sixteen from Y.
39:A54A  16   8   STA $002E         ; Store anchor Y 1135.
39:A54D  16   8   AND #$00FF
39:A550  16   8   SEP #$20          ; Narrow A.
39:A552   8   8   LDA #$01
39:A554   8   8   JSL $02C411       ; Submit patch one.
39:A558   8   8   RTS
```

### 02:C411

Resolve patch one through the bank $05 directory.

```asm
; Source    M   X   Instruction       Interpretation
02:C411   8   8   PHP               ; Preserve M8/X8.
02:C412   8   8   SEP #$30
02:C414   8   8   XBA
02:C415   8   8   LDA #$00
02:C417   8   8   XBA
02:C418   8   8   ASL A             ; Double the patch selector.
02:C419   8   8   TAY
02:C41A   8   8   PHD
02:C41B   8   8   PHB
02:C41C   8   8   LDA #$05
02:C41E   8   8   PHA
02:C41F   8   8   PLB               ; Install bank $05.
02:C420   8   8   PEA $0000
02:C423   8   8   PLD               ; Install DP zero.
02:C424   8   8   REP #$31          ; Widen both register groups and clear carry.
02:C426  16  16   LDA $1FAE
02:C429  16  16   AND #$00FF        ; Mask the stage to a byte.
02:C42C  16  16   ASL A             ; Double for a word offset.
02:C42D  16  16   TAX
02:C42E  16  16   TYA
02:C42F  16  16   ADC $E739,X       ; Add $00AA from $05:E751 to doubled selector two.
02:C432  16  16   TAX
02:C433  16  16   LDA $E739,X       ; At $05:E739 + $AC the word is $F079.
02:C436  16  16   STA $20           ; Save the bank-local pointer.
```

### 02:C473

Read four-cell vertical runs.

```asm
; Source    M   X   Instruction       Interpretation
02:C473  16  16   LDA ($20),Y       ; At Y one and eight the control is $89.
02:C475  16  16   AND #$007F        ; Mask to seven bits.
02:C478  16  16   BEQ $02:C4EB      ; Zero terminates at relative byte fifteen.
02:C47A  16  16   LSR A             ; Halve the low seven bits and place orientation in carry.
02:C47B  16  16   BCC $02:C486      ; Both runs take the vertical path.
02:C47D  16  16   LDX #$0001
02:C480  16  16   INC $1FEA
02:C483  16  16   INC $1FEA         ; Set the scratch coordinate offset to two for Y.
02:C486  16  16   STX $08
02:C488  16  16   STA $0A           ; Save a count of four.
02:C48A  16  16   LDA ($20),Y
02:C48C  16  16   AND #$0081
02:C48F  16  16   STA $1FE8         ; Retain control flags.
```

### 02:C492

Calculate run positions and word sources.

```asm
; Source    M   X   Instruction       Interpretation
02:C492  16  16   INY
02:C493  16  16   LDA ($20),Y       ; Load X displacement.
02:C495  16  16   CLC
02:C496  16  16   ADC $2C           ; Add anchor X.
02:C498  16  16   STA $00           ; Start columns at 872 and 888 respectively.
02:C49A  16  16   INY
02:C49B  16  16   INY
02:C49C  16  16   LDA ($20),Y       ; Read vertical displacement.
02:C49E  16  16   CLC
02:C49F  16  16   ADC $2E
02:C4A1  16  16   STA $02           ; Both start at Y 1135.
02:C4A3  16  16   INY
02:C4A4  16  16   INY
02:C4A5  16  16   LDA ($20),Y       ; Read relative source $002E or $0036.
02:C4A7  16  16   CLC
02:C4A8  16  16   ADC $20           ; Add $F079.
02:C4AA  16  16   STA $24           ; Save source $F0A7 or $F0AF.
```

### 02:C4C2

Update the stage map.

```asm
; Source    M   X   Instruction       Interpretation
02:C4C2  16  16   LDA ($24)         ; Read the current map word.
02:C4C4  16  16   STA $7E2800,X     ; Write to the calculated WRAM position.
02:C4C8  16  16   JSR $C4EF         ; Request the shared update.
02:C4CB  16  16   INC $24
02:C4CD  16  16   INC $24           ; Advance source by two.
02:C4CF  16  16   PHX
02:C4D0  16  16   LDX $1FEA         ; Read orientation offset.
02:C4D3  16  16   LDA $00,X
02:C4D5  16  16   CLC
02:C4D6  16  16   ADC #$0010        ; Add sixteen to the selected coordinate.
02:C4D9  16  16   STA $00,X         ; Here Y runs through 1135,1151,1167,1183.
02:C4DB  16  16   PLX
02:C4DC  16  16   DEC $0A
02:C4DE  16  16   BNE $02:C4AE      ; Loop until all four writes finish.
```

### 04:D38C

Check the direction return width.

```asm
; Source    M   X   Instruction       Interpretation
04:D38C  16   8   PLD               ; Restore caller DP.
04:D38D  16   8   SEP #$20          ; Narrow only A.
04:D38F   8   8   LDA $B42C,X       ; Load a byte without clearing the hidden high byte.
04:D392   8   8   PLP               ; Restore M16/X16 for the reviewed caller.
```

### 04:D393

Return to the item factory.

```asm
; Source    M   X   Instruction       Interpretation
04:D393  16  16   RTL               ; The caller restores X then compares a word.
```

### 80:DAF0

Dispatch stage object IDs from a separate pool.

```asm
; Source    M   X   Instruction       Interpretation
80:DAF0   8   8   REP #$20
80:DAF2  16   8   LDA $05
80:DAF4  16   8   STA $22           ; Save integer X.
80:DAF6  16   8   LDA $08
80:DAF8  16   8   STA $24           ; Save integer Y.
80:DAFA  16   8   SEP #$20
80:DAFC   8   8   LDA #$80
80:DAFE   8   8   TRB $0E           ; Clear submission bit.
80:DB00   8   8   LDA $0A
80:DB02   8   8   ASL A             ; Double the ID.
80:DB03   8   8   TAX
80:DB04   8   8   JMP ($F49B,X)     ; Index the words at $F49B.
```

### 80:F4D2

Weapon energy bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F4D2   8   8   JSL $01D3EC       ; Invoke the item controller.
80:F4D6   8   8   RTS
```

### 80:F4D7

Health bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F4D7   8   8   JSL $01D6BD       ; Invoke the item controller.
80:F4DB   8   8   RTS
```

### 80:F4DC

Reserve life bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F4DC   8   8   JSL $01D933       ; Invoke the item controller.
80:F4E0   8   8   RTS
```

### 01:D53E

Size the weapon-energy award.

```asm
; Source    M   X   Instruction       Interpretation
01:D53E   8   8   LDA $09FF
01:D541   8   8   AND #$7F
01:D543   8   8   BEQ $01:D55F      ; Zero HP skips the reward.
01:D545   8   8   LDX #$08          ; Default to eight units.
01:D547   8   8   LDA $0B
01:D549   8   8   AND #$7F          ; Ignore subtype bit seven.
01:D54B   8   8   BEQ $01:D54F      ; Subtype zero retains eight.
01:D54D   8   8   LDX #$02          ; Other values select two.
01:D54F   8   8   STX $27           ; Store requested amount.
```

### 01:D5AC

Check the weapon energy destination.

```asm
; Source    M   X   Instruction       Interpretation
01:D5AC   8   8   LDY $0A0B         ; Read equipped offset.
01:D5AF   8   8   REP #$21          ; Widen A and clear carry.
01:D5B1  16   8   LDA $1FB9,Y       ; Read inventory word.
01:D5B4  16   8   AND #$3FFF        ; Strip upper flags.
01:D5B7  16   8   ADC #$0100        ; Add one energy unit.
01:D5BA  16   8   CMP #$1C00        ; Compare against $1C00.
01:D5BD  16   8   BCC $01:D5D3      ; Branch below the maximum.
```

### 01:D8B6

Size the health award below maximum HP.

```asm
; Source    M   X   Instruction       Interpretation
01:D8B6   8   8   LDX #$08          ; Default to eight.
01:D8B8   8   8   LDA $0B
01:D8BA   8   8   AND #$7F
01:D8BC   8   8   BEQ $01:D8C0      ; Subtype zero retains eight.
01:D8BE   8   8   LDX #$02          ; Other values select two.
01:D8C0   8   8   STX $27           ; Store the amount.
01:D8C2   8   8   JSL $04D0E8       ; Enter the wait service.
01:D8C6   8   8   RTS
```

### 01:D8D6

Follow a health increment.

```asm
; Source    M   X   Instruction       Interpretation
01:D8D6   8   8   LDA $09FF
01:D8D9   8   8   AND #$7F          ; Keep seven HP bits.
01:D8DB   8   8   INC A             ; Add one.
01:D8DC   8   8   CMP $1FD2         ; Compare with maximum.
01:D8DF   8   8   BCC $01:D8E8      ; Below maximum skips clamping.
01:D8E1   8   8   LDA #$04
01:D8E3   8   8   STA $03           ; Set the last substep at full HP.
01:D8E5   8   8   LDA $1FD2         ; Use maximum.
01:D8E8   8   8   ORA #$80
01:D8EA   8   8   STA $09FF         ; Store HP with bit seven set.
```

### 01:DAA1

Check reserve lives.

```asm
; Source    M   X   Instruction       Interpretation
01:DAA1   8   8   LDA #$09
01:DAA3   8   8   CMP $1FB4         ; Compare nine against current lives.
01:DAA6   8   8   BEQ $01:DAB8      ; Nine suppresses increment.
01:DAA8   8   8   BCS $01:DAAF      ; Fewer than nine takes the increment path.
01:DAAA   8   8   STA $1FB4         ; Clamp an excessive count to nine.
01:DAAD   8   8   BRA $01:DAB8      ; Join retirement.
```

### 01:DAAF

Credit one reserve life.

```asm
; Source    M   X   Instruction       Interpretation
01:DAAF   8   8   LDA #$1A
01:DAB1   8   8   JSL $01802B       ; Submit the pickup command.
01:DAB5   8   8   INC $1FB4         ; Increment reserve lives.
01:DAB8   8   8   LDA #$04
01:DABA   8   8   STA $01           ; Retire the object.
01:DABC   8   8   RTS
```

### 01:D43A

Dispatch active energy item state.

```asm
; Source    M   X   Instruction       Interpretation
01:D43A   8   8   LDX $02           ; Read the even substate offset.
01:D43C   8   8   JMP ($D43F,X)     ; First word selects motion setup.
```

### 01:D71D

Dispatch active health item state.

```asm
; Source    M   X   Instruction       Interpretation
01:D71D   8   8   LDX $02           ; Read the even substate offset.
01:D71F   8   8   JMP ($D722,X)     ; First word selects motion setup.
```

### 01:D97E

Dispatch active life item state.

```asm
; Source    M   X   Instruction       Interpretation
01:D97E   8   8   LDX $02           ; Read the even substate offset.
01:D980   8   8   JMP ($D983,X)     ; First word selects motion setup.
```

### 01:D447

Check motion when the energy object enters phase zero.

```asm
; Source    M   X   Instruction       Interpretation
01:D447   8   8   LDX $03
01:D449   8   8   BNE $01:D465      ; A nonzero +$03 bypasses setup.
01:D44B   8   8   INC $03           ; Mark initialized.
01:D44D   8   8   REP #$20
01:D44F  16   8   STZ $1A           ; Clear X velocity.
01:D451  16   8   LDA #$02F5
01:D454  16   8   STA $1C           ; Set Y speed to $02F5.
01:D456  16   8   LDY $0B
01:D458  16   8   BPL $01:D45C      ; Nonnegative subtype keeps that speed.
01:D45A  16   8   STZ $1C           ; Negative subtype clears it.
01:D45C  16   8   SEP #$20
01:D45E   8   8   LDA #$37
01:D460   8   8   STA $1E           ; Set low acceleration to $37.
01:D462   8   8   STZ $1F           ; Clear high byte.
01:D464   8   8   RTS
```

### 01:D72A

Check health object motion.

```asm
; Source    M   X   Instruction       Interpretation
01:D72A   8   8   LDX $03
01:D72C   8   8   BNE $01:D748      ; A nonzero +$03 skips setup.
01:D72E   8   8   INC $03           ; Mark initialized.
01:D730   8   8   REP #$20
01:D732  16   8   STZ $1A           ; Clear X speed.
01:D734  16   8   LDA #$02F5
01:D737  16   8   STA $1C           ; Set Y speed to $02F5.
01:D739  16   8   LDY $0B
01:D73B  16   8   BPL $01:D73F      ; The requested variants retain that value.
01:D73D  16   8   STZ $1C           ; Clear for negative subtype.
01:D73F  16   8   SEP #$20
01:D741   8   8   LDA #$37
01:D743   8   8   STA $1E           ; Store $37 acceleration.
01:D745   8   8   STZ $1F           ; Clear high byte.
01:D747   8   8   RTS
```

### 01:D989

Check life object motion.

```asm
; Source    M   X   Instruction       Interpretation
01:D989   8   8   LDX $03
01:D98B   8   8   BNE $01:D9A7      ; A nonzero +$03 skips setup.
01:D98D   8   8   INC $03           ; Mark initialized.
01:D98F   8   8   REP #$20
01:D991  16   8   STZ $1A           ; Zero horizontal speed.
01:D993  16   8   LDA #$02F5
01:D996  16   8   STA $1C           ; Set Y speed to $02F5.
01:D998  16   8   LDY $0B
01:D99A  16   8   BPL $01:D99E      ; Test retained subtype sign.
01:D99C  16   8   STZ $1C           ; Clear speed for negative subtype.
01:D99E  16   8   SEP #$20
01:D9A0   8   8   LDA #$37
01:D9A2   8   8   STA $1E           ; Store $37 acceleration.
01:D9A4   8   8   STZ $1F           ; Clear high byte.
01:D9A6   8   8   RTS
```

### 04:CEEC

Derive the receiver row.

```asm
; Source    M   X   Instruction       Interpretation
04:CEEC  16  16   LDA $28
04:CEEE  16  16   AND #$00FF        ; Use low receiver byte.
04:CEF1  16  16   ASL A             ; Double for a word offset.
04:CEF2  16  16   TAY
04:CEF3  16  16   LDA $E4A5,Y       ; Receiver two reads $00B8 from $06:E4A9.
04:CEF6  16  16   CLC
04:CEF7  16  16   ADC $0000         ; Add the weapon column.
04:CEFA  16  16   TAY               ; Index relative to $06:E4A5 giving row $06:E55D.
04:CEFB  16  16   SEP #$20          ; Narrow A.
```

### 04:CF00

Record the weapon column.

```asm
; Source    M   X   Instruction       Interpretation
04:CF00   8  16   LDA $0000         ; Reload the matched column.
04:CF03   8  16   STA $1F2F         ; Save at $1F2F for the dispenser.
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `XSharp.LevelSandbox/Assets/Levels/X3/12.xlevel`
- `docs/enemies/native/x3-weapon-scan.md`
- `docs/parity/native-code/x3/x3-life-cycle.md`
- `XSharp/Engine/Entities/SnesObjectPoolController.cs`
- `XSharp.Tests/X3PlacedHealthTests.cs`

## Open questions

- The title describes behavior. Exact identity, runtime admission and respawn are unverified. X3PlacedHealthTests addresses placed items rather than these dynamically created variants. No live or managed gameplay test was run.
- The gate at $1FDA changes one shared bit. Both outcomes continue setup. Effects of that bit elsewhere remain open. The response timer counts eligible active calls. HP, inhibition and shared hit modes can change effective timing.
- Initial item motion can overwrite the factory velocities. Direction lookup ends with a byte load before restoring a wide A, while the caller compares the full word. Horizontal sign cannot be inferred from player side alone. No empirical RNG distribution is claimed.
- The isolated return at $39:A326 follows an unconditional branch and is not targeted by the reviewed dispatch. No live use is inferred.
