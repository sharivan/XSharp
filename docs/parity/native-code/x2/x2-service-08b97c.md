# X2 — Helmet sheet selection and the three fixed armor slots

X2 USA SHA-1 637079014421563283cded6aeaa0604597b2e33c. $08:B97C writes player sheet $00 or $18 from equipment bit zero, then writes base $5D and clears the initialization byte in all three armor slots. It neither activates them nor sets their final sheets. $08:C335 seeds equipped slots, and $00:CF80 dispatches each live slot to $01:82FA to derive $5D, $5E or $5F and follow the player. The local LoROM entry $08:B97C is file offset $04397C. The calls shown here address ROM code. Their fixed slot records live in low WRAM. The two player sheets share the animation directory target $2F:A222 at $2F:A000 and $2F:A048, while the draw directory entries at $0D:8000 and $0D:8048 resolve to different tables, $0D:8210 and $0D:8966. The sheet byte and the animation argument are separate. Retained Stag frames 1258 (floor touch) and 1188 (idle resume) enter $08:B97C with D=$09D8, P=$74 and $34 respectively. Both use 8-bit A and indices, select sheet zero with $1FD0=$40 and load animation base $A222. No new gameplay run.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $1FD0 | 1 | Inventory byte. Low bits $01 helmet, $02 arms, $04 body and $08 legs. Only bit zero affects the sheet refresh. The initializer also tests the next three bits. | `08:B97E`, `08:C339`, `01:CDE5` |
| Low WRAM | $09EE | 1 | Player +$16. An unsigned sheet index, $00 without helmet or $18 with helmet on the reviewed path. It is independent of the animation argument passed in A. | `08:B987`, `08:C337`, `08:C344`, `01:CE01` |
| Low WRAM | $0000 | 1 | Scratch copy of the inventory shifted right once and consumed one further bit per slot. | `08:C33D`, `08:C34C` |
| Low WRAM | $0AE8 | 96 | Three consecutive records of $20 bytes each. Update order is arms, body, legs. Record submission tests body, legs, arms in that order. The scheduler stops at the exclusive address $0B48. | `08:C346`, `08:C366`, `00:CF82`, `00:CF96`, `00:CF99`, `00:D403`, `00:D413`, `00:D423` |
| Armor slot D = $0AE8, $0B08 or $0B28 | +$00 | 1 | Unsigned activation byte. Zero skips update and submission. Both seeding and ordinary acquisition increment this byte modulo 256. Explicit retirement clears it. | `08:C351`, `00:CF88`, `01:CE17`, `01:CE29`, `01:CE42`, `08:A699`, `08:A69C`, `08:A69F` |
| Armor slot D = $0AE8, $0B08 or $0B28 | +$01 | 1 | Initialization byte. Reset on acquisition and player sheet refresh. When zero during a live visit, the follower increments it to one and computes the part sheet. | `08:B994`, `08:B997`, `08:B99A`, `08:C357`, `01:82FA`, `01:82FE` |
| Armor slot D = $0AE8, $0B08 or $0B28 | +$05 | 2 | Integer X word copied from player +$05. This follower does not copy the fraction at +$04. | `01:831F`, `01:8322` |
| Armor slot D = $0AE8, $0B08 or $0B28 | +$08 | 2 | Integer Y word copied from player +$08. This follower does not copy the fraction at +$07. | `01:8324`, `01:8327` |
| Armor slot D = $0AE8, $0B08 or $0B28 | +$0A | 1 | Slot class. The ordinary initialization and acquisition paths write zero. Dispatch doubles it for a word offset in program bank $00. | `08:C354`, `00:CF8C`, `01:CE1A`, `01:CE2C`, `01:CE45` |
| Armor slot D = $0AE8, $0B08 or $0B28 | +$0B | 1 | Slot ordinal. Zero arms, one body and two legs. This is one less than the corresponding non-helmet capsule ordinal. | `08:C35B`, `01:8302`, `01:CE1D`, `01:CE31`, `01:CE4A` |
| Armor slot D = $0AE8, $0B08 or $0B28 | +$0E | 1 | Player draw gate copied on each live visit. The submission routine checks both this byte and +$00. | `01:830C`, `00:D3FE`, `00:D40E`, `00:D41E` |
| Armor slot D = $0AE8, $0B08 or $0B28 | +$10 | 1 | Common sheet base $5D. The three absolute writes target $0AF8, $0B18 and $0B38. The follower computes the final sheet later. | `08:B98B`, `08:B98E`, `08:B991`, `08:C360`, `01:8305` |
| Armor slot D = $0AE8, $0B08 or $0B28 | +$11 | 1 | Attributes copied from player +$11 every live visit. | `01:8313`, `01:8316` |
| Armor slot D = $0AE8, $0B08 or $0B28 | +$16 | 1 | Computed sheet number, equal to +$10 plus +$0B modulo 256 on the first live visit after invalidation. | `01:8305`, `01:8307` |
| Armor slot D = $0AE8, $0B08 or $0B28 | +$17 | 1 | Image byte copied verbatim from player +$17 on every live visit. | `01:830E`, `01:8311` |
| Armor slot D = $0AE8, $0B08 or $0B28 | +$18 | 1 | Reset on initialization only, separate from the copied attributes and image. | `01:8300` |
| Armor slot D = $0AE8, $0B08 or $0B28 | +$19 | 1 | Byte copied from the player field with the same offset. Its broader use was not traced. | `01:8318`, `01:831B` |
| Capsule overlay direct page | +$0B | 1 | Part ordinal, zero helmet through three legs. It indexes the one-byte bit masks directly and the following handler table after doubling. | `01:CDE0`, `01:CDF0`, `01:CDF2` |
| Capsule overlay direct page | +$0F | 1 | Animation flags. Bit $80 requests retirement and bit $40 applies the reward. These tests are independent in the advance path. | `01:CDD0`, `01:CDD2`, `01:CDD8`, `01:CDDA` |
| ROM data bank $06 | $D7DF | 4 | Packed byte masks $01, $02, $04 and $08 for ordinals zero through three. The existing capsule world mapping and local ROM data identify bank $06. The load itself uses DB. | `01:CDE2` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `08:96C4` | `7C B9` | `08` | `08:B97C` | `08:96C3` | Neutral entry calls the same equipment helper observed in Stag floor touch frame 1258. |
| `08:9C86` | `7C B9` | `08` | `08:B97C` | `08:9C85` | Ground dash entry calls the bank-local player sheet helper. |
| `08:9C8E` | `5A C6` | `08` | `08:C65A` | `08:9C8D` | Ground dash follows sheet setup with the animation wrapper. |
| `08:9D17` | `7C B9` | `08` | `08:B97C` | `08:9D16` | Air dash entry calls the bank-local player sheet helper. |
| `08:9D1F` | `5A C6` | `08` | `08:C65A` | `08:9D1E` | Air dash follows sheet setup with the animation wrapper. |
| `08:AC93` | `7C B9` | `08` | `08:B97C` | `08:AC92` | Ground Speed Burner entry calls the bank-local player sheet helper. |
| `08:AC9B` | `5A C6` | `08` | `08:C65A` | `08:AC9A` | Ground Speed Burner follows sheet setup with the animation wrapper. |
| `08:AD12` | `7C B9` | `08` | `08:B97C` | `08:AD11` | Air Speed Burner entry calls the bank-local player sheet helper. |
| `08:AD1A` | `5A C6` | `08` | `08:C65A` | `08:AD19` | Air Speed Burner follows sheet setup with the animation wrapper. |
| `08:B40D` | `7C B9` | `08` | `08:B97C` | `08:B40C` | Another entry reuses the equipment reset. |
| `08:B12F` | `7C B9` | `08` | `08:B97C` | `08:B12E` | This caller returns directly after the reset. |
| `08:95C9` | `35 C3` | `08` | `08:C335` | `08:95C8` | Player initialization reaches the equipment-dependent activation loop by an absolute jump. |
| `00:CF4A` | `80 CF` | `00` | `00:CF80` | `00:CF49` | Local call to the three-slot update loop. |
| `00:F831` | `33 F8` | `00` | `00:F833` | `00:CF90` | Bank-$00 indexed JSR reads the first word at $F831. Class zero is the initialized value. |
| `00:F834` | `FA 82 01` | encoded | `01:82FA` | `00:F833` | Class-zero slot follows the player in ROM bank $01. |
| `00:D407` | `2A D4` | `00` | `00:D42A` | `00:D406` | Body slot is passed in X to the shared draw record builder. |
| `00:D417` | `2A D4` | `00` | `00:D42A` | `00:D416` | Legs slot is passed in X to the shared draw record builder. |
| `00:D427` | `2A D4` | `00` | `00:D42A` | `00:D426` | Arms slot is passed in X to the shared draw record builder. |
| `01:CD4C` | `98 CD` | `01` | `01:CD98` | `01:CD47` | Phase $02 indexes $CD4A + 2 in the program bank. |
| `01:CD9D` | `B5 CD` | `01` | `01:CDB5` | `01:CD9C` | Local call into the overlay animation phase check. |
| `01:CDE9` | `F0 CD` | `01` | `01:CDF0` | `01:CDE8` | Tail jump to the part switch after the inventory write. |
| `01:CDF7` | `FF CD` | `01` | `01:CDFF` | `01:CDF4` | Bank-$01 dispatch word for helmet acquisition. |
| `01:CDF9` | `0A CE` | `01` | `01:CE0A` | `01:CDF4` | Bank-$01 dispatch word for arms acquisition. |
| `01:CDFB` | `29 CE` | `01` | `01:CE29` | `01:CDF4` | Bank-$01 dispatch word for body acquisition. |
| `01:CDFD` | `42 CE` | `01` | `01:CE42` | `01:CDF4` | Bank-$01 dispatch word for legs acquisition. |
| `08:A637` | `3F A6` | `08` | `08:A63F` | `08:A634` | Initial state $0C substate $00. |
| `08:A639` | `7D A6` | `08` | `08:A67D` | `08:A634` | Countdown in state $0C substate $02. |
| `08:A675` | `7C B9` | `08` | `08:B97C` | `08:A674` | State $0C also refreshes armor sheets before it later clears the activation bytes. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 08:B97C

Reselect the player sheet and invalidate all three part sheets.

```asm
; Source    M   X   Instruction       Interpretation
08:B97C   8   8   LDX #$00          ; Default to index $00. The immediate operand and STX below use eight-bit X.
08:B97E   8   8   LDA $1FD0         ; Read the equipment byte in low WRAM.
08:B981   8   8   BIT #$01
08:B983   8   8   BEQ $08:B987      ; When the helmet bit is clear, leave X at zero. The branch joins before any slot writes.
08:B985   8   8   LDX #$18          ; Select sheet $18 for the helmet.
08:B987   8   8   STX $16           ; Write one byte at player +$16 ($09EE). The following +$17 image byte is independent.
08:B989   8   8   LDA #$5D          ; Use base $5D for each part. Their ordinals are added later.
08:B98B   8   8   STA $0AF8         ; Set arms slot +$10.
08:B98E   8   8   STA $0B18         ; Set body slot +$10.
08:B991   8   8   STA $0B38         ; Set legs slot +$10.
08:B994   8   8   STZ $0AE9         ; Reset arms +$01, leaving its +$00 activation unchanged.
08:B997   8   8   STZ $0B09         ; Reset body +$01 even if the body slot is dormant.
08:B99A   8   8   STZ $0B29         ; Reset legs +$01. The next active visit recalculates its sheet.
08:B99D   8   8   RTS               ; Return with A=$5D and X=$00 or $18. Widths and Y are unchanged.
```

### 08:96C3

Neutral setup after the speed reset.

```asm
; Source    M   X   Instruction       Interpretation
08:96C3   8   8   JSR $B97C         ; Rebind the sheet. The following neutral selector at $96C6 is built separately from +$6F and +$73.
```

### 08:9C85

Ground dash entry separates the sheet from the animation request.

```asm
; Source    M   X   Instruction       Interpretation
08:9C85   8   8   JSR $B97C         ; The preceding $00:8549 restores P before returning. Rebind sheet and part bases with byte A and indices.
08:9C88   8   8   LDA #$13          ; Overwrite the returned $5D with animation base $13.
08:9C8A   8   8   CLC               ; Clear carry before adding the animation offset.
08:9C8B   8   8   ADC $6F           ; Add player +$6F, independent of the sheet written to +$16.
08:9C8D   8   8   JSR $C65A         ; Initialize the resulting animation using the selected sheet.
```

### 08:9D16

Air dash entry separates the sheet from the animation request.

```asm
; Source    M   X   Instruction       Interpretation
08:9D16   8   8   JSR $B97C         ; The preceding $00:8549 restores P before returning. Rebind sheet and part bases with byte A and indices.
08:9D19   8   8   LDA #$13          ; Overwrite the returned $5D with animation base $13.
08:9D1B   8   8   CLC               ; Clear carry before adding the animation offset.
08:9D1C   8   8   ADC $6F           ; Add player +$6F, independent of the sheet written to +$16.
08:9D1E   8   8   JSR $C65A         ; Initialize the resulting animation using the selected sheet.
```

### 08:AC92

Ground Speed Burner entry separates the sheet from the animation request.

```asm
; Source    M   X   Instruction       Interpretation
08:AC92   8   8   JSR $B97C         ; The preceding $00:8549 restores P before returning. Rebind sheet and part bases with byte A and indices.
08:AC95   8   8   LDA #$13          ; Overwrite the returned $5D with animation base $13.
08:AC97   8   8   CLC               ; Clear carry before adding the animation offset.
08:AC98   8   8   ADC $6F           ; Add player +$6F, independent of the sheet written to +$16.
08:AC9A   8   8   JSR $C65A         ; Initialize the resulting animation using the selected sheet.
```

### 08:AD11

Air Speed Burner entry separates the sheet from the animation request.

```asm
; Source    M   X   Instruction       Interpretation
08:AD11   8   8   JSR $B97C         ; The preceding $00:8549 restores P before returning. Rebind sheet and part bases with byte A and indices.
08:AD14   8   8   LDA #$13          ; Overwrite the returned $5D with animation base $13.
08:AD16   8   8   CLC               ; Clear carry before adding the animation offset.
08:AD17   8   8   ADC $6F           ; Add player +$6F, independent of the sheet written to +$16.
08:AD19   8   8   JSR $C65A         ; Initialize the resulting animation using the selected sheet.
```

### 08:B40C

Other player entry with an explicit animation selector.

```asm
; Source    M   X   Instruction       Interpretation
08:B40C   8   8   JSR $B97C         ; The byte accumulator setup at $B400 precedes this call.
08:B40F   8   8   LDA #$49          ; Request animation $49 regardless of the chosen sheet.
08:B411   8   8   JMP $C65A         ; Tail-call the animation wrapper.
```

### 08:B12E

Player entry returning immediately after sheet setup.

```asm
; Source    M   X   Instruction       Interpretation
08:B12E   8   8   JSR $B97C         ; The preceding SEP #$20 narrows A. The next instruction after the helper is a return.
08:B131   8   8   RTS               ; There is no mandatory following animation request in this caller.
```

### 08:95C8

Player setup tail after the local byte-mode reset.

```asm
; Source    M   X   Instruction       Interpretation
08:95C8   8   8   JMP $C335         ; Tail-call the slot initializer. $95B0 restores byte A before the preceding byte writes. The player direct page remains active.
```

### 08:C335

Set the player sheet and prepare slot iteration.

```asm
; Source    M   X   Instruction       Interpretation
08:C335   8   8   REP #$10          ; Widen X and Y only. STZ +$16 remains an eight-bit store.
08:C337   8  16   STZ $16           ; Start with sheet zero.
08:C339   8  16   LDA $1FD0         ; Read $1FD0 once.
08:C33C   8  16   LSR A             ; Place bit zero in carry and retain the remaining seven bits shifted right.
08:C33D   8  16   STA $0000         ; Write the shifted byte to absolute scratch $0000 without altering carry.
08:C340   8  16   BCC $08:C346      ; Carry clear keeps the default sheet.
08:C342   8  16   LDA #$18
08:C344   8  16   STA $16           ; Helmet present selects $18 as in the later refresh helper.
08:C346   8  16   LDX #$0AE8        ; X starts at the first slot base, $0AE8.
08:C349   8  16   LDY #$0000        ; Y is the zero-based ordinal. Both immediate indices are words.
```

### 08:C34C

Consume three additional armor bits in fixed slot order.

```asm
; Source    M   X   Instruction       Interpretation
08:C34C   8  16   LSR $0000         ; Shift one further bit out of the scratch byte per iteration. The original masks are $02, $04 and $08.
08:C34F   8  16   BCC $08:C363      ; An absent part skips every write to this slot, including activation. No absent-slot cleanup occurs here.
08:C351   8  16   INC $0000,X       ; Increment the activation byte. No prior zero check or saturation is applied.
08:C354   8  16   STZ $000A,X       ; Install dispatch class zero.
08:C357   8  16   STZ $0001,X       ; Clear initialization so the next visit resolves the sheet.
08:C35A   8  16   TYA
08:C35B   8  16   STA $000B,X       ; Store ordinal 0, 1 or 2 in the selected slot.
08:C35E   8  16   LDA #$5D
08:C360   8  16   STA $0010,X       ; Store the common $5D base.
08:C363   8  16   REP #$21          ; Widen A and clear carry so the activation test cannot affect the stride.
08:C365  16  16   TXA
08:C366  16  16   ADC #$0020        ; Add $20 bytes to the 16-bit base, even on a skipped slot.
08:C369  16  16   TAX
08:C36A  16  16   SEP #$20          ; Restore byte A, retaining 16-bit indices.
08:C36C   8  16   INY               ; Increment ordinal regardless of whether the part was present.
08:C36D   8  16   CPY #$0003
08:C370   8  16   BNE $08:C34C      ; Repeat until Y equals three. Addresses touched are $0AE8, $0B08 and $0B28.
08:C372   8  16   SEP #$30          ; Restore byte accumulator and indices before RTS.
08:C374   8   8   RTS
```

### 00:CF49

Call the three-slot scheduler after both preceding update paths have restored byte widths.

```asm
; Source    M   X   Instruction       Interpretation
00:CF49   8   8   JSR $CF80         ; The alternatives at $D05E and $D07F both end with SEP #$30. Their caller now runs the fixed armor pool.
00:CF4C   8   8   PLD               ; Restore the saved direct page after the scheduler leaves D at the last slot.
00:CF4D   8   8   PLP               ; Restore caller status.
```

### 00:CF80

Iterate live slot records using each base as direct page.

```asm
; Source    M   X   Instruction       Interpretation
00:CF80   8   8   REP #$20          ; Widen A for direct-page addresses.
00:CF82  16   8   LDA #$0AE8        ; Start at the arms slot.
00:CF85  16   8   TCD               ; Set D from the 16-bit cursor. The backward branch lands here.
00:CF86  16   8   SEP #$30          ; Use byte A and X for the class dispatch.
00:CF88   8   8   LDA $00
00:CF8A   8   8   BEQ $00:CF93      ; A zero activation byte skips the callback.
00:CF8C   8   8   LDA $0A
00:CF8E   8   8   ASL A             ; Double class +$0A for bank-local word addressing. The initializer installs class zero.
00:CF8F   8   8   TAX
00:CF90   8   8   JSR ($F831,X)     ; Class zero selects the only entry before code resumes at $F833. There is no class bounds test here.
```

### 00:CF93

Advance and terminate the bounded slot loop.

```asm
; Source    M   X   Instruction       Interpretation
00:CF93  16   8   REP #$21          ; The active class-zero path returns with A16 and X8 as shown. The inactive branch arrives with A8 and X8. REP #$21 normalizes both and clears carry.
00:CF95  16   8   TDC               ; Recover the current base from D.
00:CF96  16   8   ADC #$0020        ; Advance exactly 32 bytes.
00:CF99  16   8   CMP #$0B48
00:CF9C  16   8   BCC $00:CF85      ; Unsigned comparison stops before $0B48. The previous D remains the last valid base.
00:CF9E  16   8   SEP #$30          ; Exit with both widths set to eight bits.
00:CFA0   8   8   RTS
```

### 00:F833

Class-zero veneer.

```asm
; Source    M   X   Instruction       Interpretation
00:F833   8   8   JSL $0182FA       ; The long call enters the slot follower with the slot as direct page, byte A and byte indices.
```

### 00:F837

Return to the scheduler with A16.

```asm
; Source    M   X   Instruction       Interpretation
00:F837  16   8   RTS               ; The long target returns with A16. This RTS does not restore flags.
```

### 01:82FA

Bind a part sheet on demand and copy the current player pose.

```asm
; Source    M   X   Instruction       Interpretation
01:82FA   8   8   LDX $01           ; Read initialization byte +$01 using an eight-bit index.
01:82FC   8   8   BNE $01:8309      ; Skip sheet construction for an initialized slot. The player copy still runs.
01:82FE   8   8   INC $01           ; Change zero to one on the first live visit after a reset.
01:8300   8   8   STZ $18           ; Clear slot +$18 only on initialization.
01:8302   8   8   LDA $0B
01:8304   8   8   CLC
01:8305   8   8   ADC $10           ; Add ordinal +$0B to base +$10 with carry clear.
01:8307   8   8   STA $16           ; Write the derived sheet to +$16. Arms use $5D, body $5E and legs $5F.
01:8309   8   8   LDA $09E6
01:830C   8   8   STA $0E           ; Copy player +$0E, the draw gate.
01:830E   8   8   LDA $09EF
01:8311   8   8   STA $17           ; Copy +$17 including its high bit. No local frame clock is advanced.
01:8313   8   8   LDA $09E9
01:8316   8   8   STA $11           ; Copy player +$11 attributes.
01:8318   8   8   LDA $09F1
01:831B   8   8   STA $19           ; Copy player +$19.
01:831D   8   8   REP #$20          ; Widen A for two coordinate words. X stays eight bits.
01:831F  16   8   LDA $09DD
01:8322  16   8   STA $05           ; Copy the integer part of player X from $09DD. The fractional byte at +$04 is untouched.
01:8324  16   8   LDA $09E0
01:8327  16   8   STA $08           ; Copy integer Y from $09E0, leaving slot +$07 untouched.
01:8329  16   8   RTL               ; Return without narrowing A. The scheduler accounts for both entry widths at $00:CF93.
```

### 00:D3F9

Consider body, legs and arms in submission order.

```asm
; Source    M   X   Instruction       Interpretation
00:D3F9   8  16   LDA $0B08         ; $00:D294 reaches this path with A8 and X16. Check the body activation byte.
00:D3FC   8  16   BEQ $00:D409      ; Skip an inactive body.
00:D3FE   8  16   LDA $0B16
00:D401   8  16   BEQ $00:D409      ; Also require body +$0E.
00:D403   8  16   LDX #$0B08
00:D406   8  16   JSR $D42A         ; Submit $0B08 to the shared 16-byte record builder. It returns with A8 and X16.
00:D409   8  16   LDA $0B28
00:D40C   8  16   BEQ $00:D419      ; Skip an inactive legs slot.
00:D40E   8  16   LDA $0B36
00:D411   8  16   BEQ $00:D419      ; Require legs +$0E too.
00:D413   8  16   LDX #$0B28
00:D416   8  16   JSR $D42A         ; Submit $0B28 second if eligible.
00:D419   8  16   LDA $0AE8
00:D41C   8  16   BEQ $00:D429      ; Inactive arms finish the routine.
00:D41E   8  16   LDA $0AF6
00:D421   8  16   BEQ $00:D429      ; Arms +$0E must also be nonzero.
00:D423   8  16   LDX #$0AE8
00:D426   8  16   JSR $D42A         ; Submit $0AE8 last if eligible. Submission order differs from CPU update order.
00:D429   8  16   RTS
```

### 01:CD45

Equipment acquisition dispatch for the capsule overlay.

```asm
; Source    M   X   Instruction       Interpretation
01:CD45   8   8   LDX $01           ; Actor $4E uses byte +$01 as an even dispatch offset. Its direct page is the overlay actor, separate from player and armor slots.
01:CD47   8   8   JMP ($CD4A,X)     ; Phase $02 selects the branch that can install a part during play.
```

### 01:CD98

Restore attributes before advancing the overlay.

```asm
; Source    M   X   Instruction       Interpretation
01:CD98   8   8   LDA $34
01:CD9A   8   8   STA $11           ; Restore saved attributes for this visit before any reward-specific clearing.
01:CD9C   8   8   JSR $CDB5         ; Call the routine that distinguishes first entry from animation advance.
```

### 01:CDB5

Only the initialized overlay branch reaches the reward test.

```asm
; Source    M   X   Instruction       Interpretation
01:CDB5   8   8   LDX $02
01:CDB7   8   8   BNE $01:CDCC      ; A nonzero +$02 advances the existing animation. The first-entry path at $CDB9 starts it separately.
```

### 01:CDCC

Animated reward updates the inventory before choosing a part-specific effect.

```asm
; Source    M   X   Instruction       Interpretation
01:CDCC   8   8   JSL $08C673       ; The animation advance helper saves and restores P. The overlay resumes with byte A and X.
01:CDD0   8   8   LDA $0F
01:CDD2   8   8   BPL $01:CDD8      ; Without bit 7, skip the phase change. Both paths still test bit 6.
01:CDD4   8   8   LDA #$04
01:CDD6   8   8   STA $01           ; Request phase $04.
01:CDD8   8   8   BIT $0F           ; Memory BIT takes V from the updated animation flag byte, including when A was replaced with $04.
01:CDDA   8   8   BVC $01:CDEB      ; Return immediately if reward bit $40 is clear.
01:CDDC   8   8   LDA #$0E
01:CDDE   8   8   TRB $11           ; Clear attribute bits $0E only on a reward visit.
01:CDE0   8   8   LDX $0B           ; Use the unscaled part ordinal as X.
01:CDE2   8   8   LDA $D7DF,X       ; Read the byte mask at DB:$D7DF + X. The local $06 table contains $01, $02, $04 and $08.
01:CDE5   8   8   TSB $1FD0         ; OR the mask into inventory. The zero flag returned by TSB is not used to suppress repeated part handling.
01:CDE8   8   8   JMP $CDF0         ; Dispatch even when the inventory bit was already set.
```

### 01:CDEB

Overlay update without reward.

```asm
; Source    M   X   Instruction       Interpretation
01:CDEB   8   8   RTS               ; Return without changing equipment or resetting the armor records.
```

### 01:CDF0

Apply the part-specific side effect.

```asm
; Source    M   X   Instruction       Interpretation
01:CDF0   8   8   LDA $0B
01:CDF2   8   8   ASL A             ; Double the part ordinal for a two-byte table.
01:CDF3   8   8   TAX
01:CDF4   8   8   JMP ($CDF7,X)     ; Four words precede code at $CDFF. Valid part ordinals are zero through three. This routine has no range check.
```

### 01:CDFF

Helmet acquisition changes the player sheet directly.

```asm
; Source    M   X   Instruction       Interpretation
01:CDFF   8   8   LDA #$18
01:CE01   8   8   STA $09EE         ; Write $18 to the same player byte as $08:B987 without a separate helmet slot.
01:CE04   8   8   LDA #$FF
01:CE06   8   8   STA $1FCD         ; Set $1FCD to $FF. No layer activation increment occurs on this route.
01:CE09   8   8   RTS
```

### 01:CE0A

Special case for ordinal one.

```asm
; Source    M   X   Instruction       Interpretation
01:CE0A   8   8   LDA $1FAD
01:CE0D   8   8   CMP #$0B
01:CE0F   8   8   BNE $01:CE17      ; Ordinary stages reach arms activation. Stage $0B takes a different side effect after the inventory write.
01:CE11   8   8   LDA #$80
01:CE13   8   8   TSB $1FB1         ; Set bit 7 of $1FB1 and return without touching the arms slot.
01:CE16   8   8   RTS
```

### 01:CE17

Activate the arms slot outside stage $0B.

```asm
; Source    M   X   Instruction       Interpretation
01:CE17   8   8   INC $0AE8         ; Increment the live byte even if its previous value was nonzero.
01:CE1A   8   8   STZ $0AF2         ; Set class zero.
01:CE1D   8   8   STZ $0AF3         ; Set ordinal zero.
01:CE20   8   8   STZ $0AE9         ; Require sheet initialization on the next live visit.
01:CE23   8   8   LDA #$5D
01:CE25   8   8   STA $0AF8         ; Write base $5D.
01:CE28   8   8   RTS
```

### 01:CE29

Activate the body slot.

```asm
; Source    M   X   Instruction       Interpretation
01:CE29   8   8   INC $0B08         ; Increment the body activation byte.
01:CE2C   8   8   STZ $0B12         ; Set class zero.
01:CE2F   8   8   LDA #$01
01:CE31   8   8   STA $0B13         ; Set ordinal one.
01:CE34   8   8   STZ $0B09         ; Reset initialization.
01:CE37   8   8   LDA #$5D
01:CE39   8   8   STA $0B18         ; Write the same $5D base.
01:CE3C   8   8   LDA #$FF
01:CE3E   8   8   TSB $1FCB         ; Set all bits of $1FCB.
01:CE41   8   8   RTS
```

### 01:CE42

Activate the legs slot.

```asm
; Source    M   X   Instruction       Interpretation
01:CE42   8   8   INC $0B28         ; Increment the legs activation byte.
01:CE45   8   8   STZ $0B32         ; Set class zero.
01:CE48   8   8   LDA #$02
01:CE4A   8   8   STA $0B33         ; Set ordinal two.
01:CE4D   8   8   STZ $0B29         ; Reset initialization.
01:CE50   8   8   LDA #$5D
01:CE52   8   8   STA $0B38         ; Write base $5D. The follower will add two.
01:CE55   8   8   RTS
```

### 08:A632

A player state that explicitly deactivates the same records.

```asm
; Source    M   X   Instruction       Interpretation
08:A632   8   8   LDX $03
08:A634   8   8   JMP ($A637,X)     ; State $0C uses the local table at $A637. The first two words lead to setup and its countdown.
```

### 08:A63F

Enter countdown substate.

```asm
; Source    M   X   Instruction       Interpretation
08:A63F   8   8   LDA #$02
08:A641   8   8   STA $03           ; Select $02, saving the countdown route for later dispatches.
```

### 08:A66B

Set up the sheets before the countdown.

```asm
; Source    M   X   Instruction       Interpretation
08:A66B   8   8   LDA #$1E
08:A66D   8   8   STA $8B           ; Seed the countdown with $1E.
08:A66F   8   8   STA $64           ; Write the same byte to +$64.
08:A671   8   8   JSR $C3C9         ; The separate allocation helper exits via SEP #$30 at $C3EC.
08:A674   8   8   JSR $B97C         ; Refresh sheet and initialization bytes while the activation bytes remain unchanged.
08:A677   8   8   LDA #$6C
08:A679   8   8   JSR $C65A         ; Set animation $6C.
08:A67C   8   8   RTS               ; The still-counting branch below shares this return.
```

### 08:A67D

Clear the active bytes when the countdown expires.

```asm
; Source    M   X   Instruction       Interpretation
08:A67D   8   8   LDA $8B
08:A67F   8   8   CMP #$02
08:A681   8   8   BNE $08:A687      ; Only countdown value two performs the attribute clear.
08:A683   8   8   LDA #$0E
08:A685   8   8   TRB $11           ; Clear player attribute bits $0E.
08:A687   8   8   DEC $8B
08:A689   8   8   BNE $08:A67C      ; A nonzero decrement returns at $A67C with slots still active.
08:A68B   8   8   LDA #$04
08:A68D   8   8   STA $03           ; Select the following substate.
08:A68F   8   8   LDA #$0F
08:A691   8   8   JSL $008549       ; The common service restores P before its return.
08:A695   8   8   STZ $19           ; Clear player +$19.
08:A697   8   8   STZ $0E           ; Clear the player draw gate.
08:A699   8   8   STZ $0AE8         ; Clear arms activation at slot +$00. The initialization byte is at +$01.
08:A69C   8   8   STZ $0B08         ; Clear body activation.
08:A69F   8   8   STZ $0B28         ; Clear legs activation. Additional state cleanup follows these stores.
```

## Sources

- `docs/parity/stag-floor-touch-instructions.csv`
- `docs/parity/stag-idle-resume-instructions.csv`
- `docs/parity/x2-capsule-overlay-source.json`
- `docs/parity/x2-capsule-world.md`
- `docs/parity/player-armor-poses.md`
- `docs/parity/armor-poses/x2-native-layers.json`
- `tools/parity/player_armor_pose_probe.py`
- `tools/parity/extract_native_armor_pose_layers.py`
- `tools/parity/extract_player_armor_pose_map.py`
- `XSharp/Engine/PlayerArmorGraphics.cs`
- `XSharp/Engine/Players/X2ArmorCapsuleOverlayControl.cs`
- `XSharp/Engine/PlayerArmor.cs`
- `MegaEDXCore/Research/mmx2-usa-runtime.json`

## Open questions

- The Stag instruction samples both cover the no-helmet case. The retained X2 native-layer report supplies sheet evidence for both equipment variants. No new emulator measurement or full frame comparison was performed. The assumed $06 data bank for the capsule mask is not contained in the Stag register CSVs.
- XSharp PlayerArmorGraphics.TryGetNativePlayerArmorLayers and RenderNativePlayerArmor select precached base and part layers from equipment. This is a different representation from the original three WRAM records and their separate reset, update and submission gates. The CPU submission sequence alone cannot establish a visible layer-order error.
- The capsule world notes report two consecutive inbound reward requests and one configured grant. X2ArmorCapsuleOverlayControl.Advance exposes a reward flag and EquipArmor sets session equipment. In the original, TSB is idempotent for the inventory bit but the subsequent slot INC is unconditional on ordinary part routes. Compare the raw activation bytes separately from equipment ownership. The precise number of live slot visits in those updates was not measured.
