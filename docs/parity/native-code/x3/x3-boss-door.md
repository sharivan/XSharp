# X3 — Boss and intermediate doors share a deferred player handoff

Static review of the X3 USA image. Item $07 and intermediate item $11 enter the same transition. Both item passes establish eight-bit widths, with REP and SEP controlling word operations. The ordinary player pass precedes the item pass. Door helpers share a single pending player action. At opening completion $9C normally replaces the approach request immediately. At scroll equality $9E replaces the crossing backup only if masked HP is nonzero and flag $10 is clear. The player action $1C handler itself only conditionally advances animation. The door moves X before checking scroll, including the equality update. In XSharp test pending and active actions separately, including blocked requests, wait release, and mode $0A retirement without the offscreen pointer clear.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Door item direct page | +$00 | 1 | Slot activity. The door sets $FF to remain eligible when the scheduler restricts items by bit 7. | `01:E133` |
| Door item direct page | +$01 | 1 | Even byte offset $00..$0C into seven mode words. The normal path finishes at $0A. | `01:E037`, `01:E067`, `01:E137`, `01:E18F`, `01:E1DA`, `01:E265` |
| Door item direct page | +$05 | 2 | Integer X used for the visible panel and later retirement. | `01:E08D`, `01:E1E4`, `01:E251` |
| Door item direct page | +$08 | 2 | Integer Y. The threshold uses the sign of (Y - 8) minus player Y. | `01:E0D3`, `01:E0D6`, `01:E0D9` |
| Door item direct page | +$0A | 1 | Item ID. $07 retains the default resource pair. $11 also participates in the special release test. | `00:DB00`, `01:E06D`, `01:E222` |
| Door item direct page | +$0B | 1 | Parameter. The $11 trigger test and $0A delay test use all eight bits. Display filtering uses five low bits, bit 6 skips opening work and bit 7 changes the command path. | `01:E091`, `01:E13B`, `01:E144`, `01:E150`, `01:E169`, `01:E1F0`, `01:E22A` |
| Door item direct page | +$0F | 1 | Animation marker. Bit 7 ends the current opening or closing wait. | `01:E171`, `01:E206` |
| Door item direct page | +$1A | 2 | Original integer X retained through the panel movement. Camera targets this plus eight pixels. | `01:E08F`, `01:E199`, `01:E1DE` |
| Door item direct page | +$1C | 2 | Approach horizontal speed, signed Q8, restored even on delayed release. | `01:E0FF`, `01:E246` |
| Door item direct page | +$20 | 2 | Overlap descriptor offset. Data bank $06 is assumed, as in the existing X3 room notes. | `01:E0A3`, `01:E0E8` |
| Player direct page $09D8 | +$02 | 1 | Active action $09DA. Distinct from the pending byte used for the two paired calls. | `04:D19E`, `04:D1EF`, `04:B900`, `04:823F` |
| Player direct page $09D8 | +$03 | 1 | Active substate $09DB. Reset on ordinary action selection, optionally copied from +$A6. | `04:D112`, `04:B902`, `04:8238`, `04:936E` |
| Player direct page $09D8 | +$04 | 3 | Little-endian Q8 horizontal position. The first word receives the speed, then carry propagates into byte +$06. | `02:D7F6`, `02:D7FA`, `02:D806`, `02:D80E` |
| Player direct page $09D8 | +$1A | 2 | Signed Q8 horizontal speed at $09F2. The player and door use separate direct pages for the same offset. | `01:E0FC`, `01:E196`, `01:E248`, `02:D7F8` |
| Player direct page $09D8 | +$27 | 1 | Player HP at $09FF. The closing wait tests only bits 0..6. | `04:D1CA`, `04:D1CD` |
| Player direct page $09D8 | +$6A | 1 | Saved approach action at $0A42. May include the old pending bit. | `04:D0FA`, `04:D10A`, `04:D10F`, `04:D133` |
| Player direct page $09D8 | +$6D | 1 | Crossing backup $0A45. Saves the active action, even if a different action is pending. | `04:D1A5`, `04:D1B9` |
| Player direct page $09D8 | +$6E | 1 | Control byte $0A46. Receives one for hold, the previous action for crossing and $80 on ordinary wait entry. | `04:D11A`, `04:D161`, `04:D1A8`, `04:D1C6`, `04:D1E2`, `04:D208` |
| Player direct page $09D8 | +$A3 | 1 | Pending byte $0A7B. Bit 7 marks a request, bits 0..6 select an action. Ordinary consumption clears the entire byte. | `04:D11F`, `04:D138`, `04:D1B0`, `04:D1BE`, `04:D1DA`, `04:D200`, `04:8213`, `04:823A` |
| Player direct page $09D8 | +$A5 | 1 | Flags $0A7D. Bit 7 enables saved-substate restoration. Bit 4 changes admission and wait handling. Bit 5 signals the alternate wait condition. | `01:E0C0`, `04:D157`, `04:D1B5`, `04:D1D4`, `04:D1EB`, `04:D20D`, `04:8230` |
| Player direct page $09D8 | +$A6 | 1 | Saved substate at $0A7E, read on flagged restoration. | `04:D107`, `04:D115`, `04:8236` |
| Low WRAM mirror | $1E5D | 2 | Actual horizontal camera scroll, in pixels. Compared after moving the player. | `01:E1C8` |
| Low WRAM mirror | $1E6E | 4 | Two consecutive horizontal limits in pixels. Both receive original X plus eight. The equality test reads the second word. | `01:E19F`, `01:E1A2`, `01:E1CB` |
| Low WRAM mirror | $1F25 | 6 | Six byte update masks. The $11/$0A case skips clearing the first three on closure. | `01:E10E`, `01:E11A`, `01:E122`, `01:E232`, `01:E238`, `01:E23B`, `01:E241` |
| Door item direct page | +$0C | 2 | Optional $7E offset. Only the out-of-range path clears the pointed-to byte. Direct completion skips this step. | `02:D91B`, `02:D924`, `01:E053` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:F4A9` | `EB F4` | `00` | `00:F4EB` | `00:DB04` | Word at $F49B + 2 * $07 for regular doors. |
| `00:F4BD` | `0E F5` | `00` | `00:F50E` | `00:DB04` | Word at $F49B + 2 * $11 for intermediate doors. |
| `00:F4EC` | `37 E0 01` | encoded | `01:E037` | `00:F4EB` | Long call for item $07. |
| `00:F50F` | `37 E0 01` | encoded | `01:E037` | `00:F50E` | Long call for item $11. |
| `01:E057` | `65 E0` | `01` | `01:E065` | `01:E039` | Initialize. Word at table offset $00. |
| `01:E059` | `AE E0` | `01` | `01:E0AE` | `01:E039` | Test admission. Word at table offset $02. |
| `01:E05B` | `67 E1` | `01` | `01:E167` | `01:E039` | Advance opening. Word at table offset $04. |
| `01:E05D` | `BC E1` | `01` | `01:E1BC` | `01:E039` | Cross and compare scroll. Word at table offset $06. |
| `01:E05F` | `02 E2` | `01` | `01:E202` | `01:E039` | Advance closing. Word at table offset $08. |
| `01:E061` | `53 E0` | `01` | `01:E053` | `01:E039` | Retire. Word at table offset $0A. |
| `01:E063` | `68 E2` | `01` | `01:E268` | `01:E039` | Return immediately. Word at table offset $0C. |
| `01:E09C` | `9B D5` | `06` | `06:D59B` | `01:E09B` | Immediate offset for parameter $11. Assumes the normal data bank $06. |
| `01:E0A1` | `97 D5` | `06` | `06:D597` | `01:E0A0` | Default immediate descriptor offset. Assumes the normal data bank $06. |
| `04:8263` | `64 93` | `04` | `04:9364` | `04:8241` | Action $18 points to an immediate return. |
| `04:8267` | `65 93` | `04` | `04:9365` | `04:8241` | Action $1C selects conditional animation. |
| `04:8269` | `6E 93` | `04` | `04:936E` | `04:8241` | Action $1E dispatches wait substates. |
| `04:9373` | `79 93` | `04` | `04:9379` | `04:9370` | Wait substate $00 initializes the wait. |
| `04:9375` | `A4 93` | `04` | `04:93A4` | `04:9370` | Wait substate $02 handles air. |
| `04:9377` | `C8 93` | `04` | `04:93C8` | `04:9370` | Wait substate $04 handles ground. |
| `04:80C1` | `D0 81` | `04` | `04:81D0` | `04:8056` | Player mode $02 enters the update containing the pending-action consumer. |
| `01:E0F2` | `E8 D0 04` | encoded | `04:D0E8` | `01:E0F1` | Long call requesting the opening hold. |
| `01:E183` | `30 D1 04` | encoded | `04:D130` | `01:E182` | Long call restoring the approach request. |
| `01:E187` | `9E D1 04` | encoded | `04:D19E` | `01:E186` | Adjacent call requesting crossing. |
| `01:E1C2` | `F3 D7 02` | encoded | `02:D7F3` | `01:E1C1` | Long call integrating horizontal movement on the player direct page. |
| `01:E1E9` | `B9 D1 04` | encoded | `04:D1B9` | `01:E1E8` | Long call requesting the saved action on crossing completion. |
| `01:E1ED` | `CA D1 04` | encoded | `04:D1CA` | `01:E1EC` | Adjacent call attempting to replace that request with wait. |
| `01:E22F` | `EF D1 04` | encoded | `04:D1EF` | `01:E22E` | Long call releasing an active wait on ordinary closure. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:D986

Schedule the player ahead of door items.

```asm
; Source    M   X   Instruction       Interpretation
00:D986   8   8   LDX $1F24
00:D989   8   8   BNE $00:D98F      ; A nonzero $1F24 skips player processing.
00:D98B   8   8   JSL $048000       ; Run the player before selecting the item pass at $00:D9BE.
```

### 00:D9BE

Choose the item pass.

```asm
; Source    M   X   Instruction       Interpretation
00:D9BE   8   8   LDX $1F28
00:D9C1   8   8   BEQ $00:D9C8      ; Zero $1F28 takes the ordinary pass.
00:D9C3   8   8   JSR $DAC2         ; While the door mask is active use the restricted pass.
00:D9C6   8   8   BRA $00:D9CB      ; Continue with the remaining object pools.
```

### 00:D9C8

Ordinary item pass.

```asm
; Source    M   X   Instruction       Interpretation
00:D9C8   8   8   JSR $DAA0         ; Visit active items through the ordinary entry.
```

### 00:DAA0

Start a normal item scan.

```asm
; Source    M   X   Instruction       Interpretation
00:DAA0   8   8   REP #$20
00:DAA2  16   8   LDA #$1518        ; First direct page is $1518.
00:DAA5  16   8   TCD
00:DAA6  16   8   SEP #$30          ; Set both register widths to eight bits.
00:DAA8   8   8   LDA $00
00:DAAA   8   8   BEQ $00:DAAF      ; Skip empty slots.
00:DAAC   8   8   JSR $DAF0         ; Take a position snapshot before dispatch.
```

### 00:DAC2

Start a restricted item scan.

```asm
; Source    M   X   Instruction       Interpretation
00:DAC2   8   8   REP #$20
00:DAC4  16   8   LDA #$1518
00:DAC7  16   8   TCD               ; Use the same slot base as the ordinary pass.
00:DAC8  16   8   SEP #$30          ; Set byte widths before inspecting slot activity.
00:DACA   8   8   LDA $00
00:DACC   8   8   BEQ $00:DADD      ; Skip empty slots.
00:DACE   8   8   BPL $00:DAD5      ; Positive slots bypass the ordinary handler.
00:DAD0   8   8   JSR $DAFA         ; A negative active byte, including door $FF, takes the no-snapshot entry.
00:DAD3   8   8   BRA $00:DADD      ; Continue at the mask check.
```

### 00:DAF0

Preserve integer coordinates on ordinary entry and normalize dispatch widths.

```asm
; Source    M   X   Instruction       Interpretation
00:DAF0   8   8   REP #$20
00:DAF2  16   8   LDA $05
00:DAF4  16   8   STA $22           ; Store previous X.
00:DAF6  16   8   LDA $08
00:DAF8  16   8   STA $24           ; Store previous Y.
00:DAFA  16   8   SEP #$20          ; The restricted entry joins here with M already eight.
00:DAFC   8   8   LDA #$80
00:DAFE   8   8   TRB $0E           ; Clear bit 7 before item dispatch.
```

### 00:DB00

Select the item handler from a program-bank word table.

```asm
; Source    M   X   Instruction       Interpretation
00:DB00   8   8   LDA $0A           ; Read the item ID from the current direct page.
00:DB02   8   8   ASL A             ; Double the ID to form a byte offset.
00:DB03   8   8   TAX
00:DB04   8   8   JMP ($F49B,X)     ; Transfer control to the local stub for that ID.
```

### 00:F4EB

Item $07 enters the common door controller.

```asm
; Source    M   X   Instruction       Interpretation
00:F4EB   8   8   JSL $01E037       ; Call the vertical door routines in bank $01.
00:F4EF   8   8   RTS
```

### 00:F50E

Item $11 takes a separate stub to the same controller.

```asm
; Source    M   X   Instruction       Interpretation
00:F50E   8   8   JSL $01E037       ; Use the same mode table for intermediate doors.
00:F512   8   8   RTS
```

### 01:E037

Run one door mode and then check the resulting mode before considering removal.

```asm
; Source    M   X   Instruction       Interpretation
01:E037   8   8   LDX $01           ; Mode is already an even byte offset.
01:E039   8   8   JSR ($E057,X)     ; Select one of seven local words at $01:E057. No bounds check here.
01:E03C   8   8   LDA $01
01:E03E   8   8   CMP #$0A
01:E040   8   8   BEQ $01:E053      ; A mode change to $0A on this very call takes the retirement jump.
01:E042   8   8   LDA $0B
01:E044   8   8   CMP #$87
01:E046   8   8   BEQ $01:E052      ; Exactly parameter $87 skips the secondary test.
01:E048   8   8   JSL $02D58A       ; Check whether the panel lies outside the camera margins.
01:E04C   8   8   BCC $01:E052      ; Carry clear returns without transferring to $02:D917.
01:E04E   8   8   JML $02D917       ; Carry set takes the additional pointer-clear path.
```

### 01:E052

Return to the item stub.

```asm
; Source    M   X   Instruction       Interpretation
01:E052   8   8   RTL               ; The stub finishes with RTS.
```

### 01:E053

Retirement path.

```asm
; Source    M   X   Instruction       Interpretation
01:E053   8   8   JML $02D928       ; On completion the post-dispatch branch reaches this jump directly, bypassing $02:D917.
```

### 01:E065

Initialize the two door families and select the overlap record.

```asm
; Source    M   X   Instruction       Interpretation
01:E065   8   8   LDA #$02
01:E067   8   8   STA $01           ; Advance mode to $02.
01:E069   8   8   LDX #$19          ; Default resource index $19 and assembly $1B.
01:E06B   8   8   LDY #$1B
01:E06D   8   8   LDA $0A
01:E06F   8   8   CMP #$07
01:E071   8   8   BEQ $01:E077      ; Item $07 retains the defaults.
01:E073   8   8   LDX #$56          ; Other callers, including item $11, select $56 and $4C.
01:E075   8   8   LDY #$4C
01:E077   8   8   STY $16           ; Save the assembly selector.
01:E079   8   8   LDA $7F8200,X     ; Read resource-specific values from matching WRAM indices.
01:E07D   8   8   STA $18
01:E07F   8   8   LDA $7F8300,X
01:E083   8   8   ORA #$20
01:E085   8   8   STA $11
01:E087   8   8   LDA #$04
01:E089   8   8   STA $12
01:E08B   8   8   REP #$20
01:E08D  16   8   LDA $05
01:E08F  16   8   STA $1A           ; Save the original integer X before the sprite can shift.
01:E091  16   8   LDA $0B
01:E093  16   8   AND #$00FF
01:E096  16   8   CMP #$0011
01:E099  16   8   BNE $01:E0A0      ; Test the complete parameter byte for $11, independently of item ID.
01:E09B  16   8   LDA #$D59B        ; Select the alternative descriptor at $06:D59B.
01:E09E  16   8   BRA $01:E0A3      ; Join the common descriptor store.
```

### 01:E0A0

Select the normal trigger and start script zero.

```asm
; Source    M   X   Instruction       Interpretation
01:E0A0  16   8   LDA #$D597        ; Use the centered descriptor at $06:D597.
01:E0A3  16   8   STA $20           ; Install the 16-bit offset in the item.
01:E0A5  16   8   SEP #$20
01:E0A7   8   8   LDA #$00
01:E0A9   8   8   JSL $04B967       ; Initialize the animation selector to zero.
01:E0AD   8   8   RTS
```

### 01:E0AE

Test player conditions and vertical position before overlap.

```asm
; Source    M   X   Instruction       Interpretation
01:E0AE   8   8   LDA $1F5F
01:E0B1   8   8   BIT #$01
01:E0B3   8   8   BNE $01:E0F0      ; Bit 0 denies entry.
01:E0B5   8   8   LDA $09DA
01:E0B8   8   8   CMP #$58
01:E0BA   8   8   BEQ $01:E0F0      ; Reject player action $58.
01:E0BC   8   8   CMP #$12
01:E0BE   8   8   BEQ $01:E0F0      ; Reject action $12.
01:E0C0   8   8   LDA $0A7D
01:E0C3   8   8   BIT #$10
01:E0C5   8   8   BNE $01:E0F0      ; Reject player flag $10.
01:E0C7   8   8   LDA $0A08
01:E0CA   8   8   BEQ $01:E0D1      ; No hurt byte permits the position check.
01:E0CC   8   8   LDA $0A43
01:E0CF   8   8   BEQ $01:E0F0      ; With hurt active, require the blink byte to be nonzero.
01:E0D1   8   8   REP #$20
01:E0D3  16   8   LDA $08
01:E0D5  16   8   SEC
01:E0D6  16   8   SBC #$0008        ; Calculate integer door Y minus eight.
01:E0D9  16   8   CMP $09E0
01:E0DC  16   8   BMI $01:E0E1      ; Test the negative flag of the 16-bit comparison against player Y. In map range equality fails and player Y one pixel below passes.
01:E0DE  16   8   SEP #$20
01:E0E0   8   8   RTS
```

### 01:E0E1

Test overlap against the player object.

```asm
; Source    M   X   Instruction       Interpretation
01:E0E1  16   8   SEP #$20
01:E0E3   8   8   REP #$10
01:E0E5   8  16   LDX #$09D8        ; X is 16-bit for the player base $09D8.
01:E0E8   8  16   JSL $04CC5C       ; Check collision descriptors.
01:E0EC   8  16   SEP #$10
01:E0EE   8   8   BCS $01:E0F1      ; Carry set admits the crossing after restoring eight-bit indexes.
01:E0F0   8   8   RTS
```

### 01:E0F1

Request the held action, preserve horizontal speed and suspend other updates.

```asm
; Source    M   X   Instruction       Interpretation
01:E0F1   8   8   JSL $04D0E8       ; Ask the player helper to save the approach and request action $18.
01:E0F5   8   8   LDA #$80
01:E0F7   8   8   TSB $1F5D         ; Set bit 7 without disturbing other flags.
01:E0FA   8   8   REP #$20
01:E0FC  16   8   LDA $09F2
01:E0FF  16   8   STA $1C           ; Save both bytes of horizontal velocity in the door slot.
01:E101  16   8   REP #$30
01:E103  16  16   JSL $04B6D0       ; Call with 16-bit A and indexes. PHP and PLP preserve status at $04:B6D0..B6D4.
01:E107  16  16   SEP #$30
01:E109   8   8   LDA #$01
01:E10B   8   8   TSB $09E6         ; Set player flag bit 0.
01:E10E   8   8   STA $1F25         ; Write one to the update masks, initially skipping $1F27.
01:E111   8   8   STA $1F26
01:E114   8   8   STA $1F28
01:E117   8   8   STA $1F29
01:E11A   8   8   STA $1F2A
01:E11D   8   8   JSR $E3DD         ; The local helper returns one with Z clear.
01:E120   8   8   BEQ $01:E125      ; This revision always reaches the $1F27 store.
01:E122   8   8   STA $1F27
01:E125   8   8   JSL $04D394       ; Run the first of three cleanup calls.
01:E129   8   8   JSL $04D4A3       ; Continue cleanup before making this slot active under suspension.
01:E12D   8   8   JSL $04D4C9       ; Last cleanup call in this path.
01:E131   8   8   LDA #$FF
01:E133   8   8   STA $00           ; Set the active byte to $FF, including bit 7.
01:E135   8   8   LDA #$04
01:E137   8   8   STA $01           ; Schedule opening mode $04.
01:E139   8   8   LDA $0B
01:E13B   8   8   BIT #$40
01:E13D   8   8   BNE $01:E14E      ; Bit 6 skips the initial reveal and the following optional call.
01:E13F   8   8   JSR $E317         ; Write the open foreground.
01:E142   8   8   LDA $0B
01:E144   8   8   AND #$1F
01:E146   8   8   CMP #$11
01:E148   8   8   BEQ $01:E14E      ; Skip the next call if the low five parameter bits are $11.
01:E14A   8   8   JSL $02D636       ; Run the common display helper.
01:E14E   8   8   LDA $0B
01:E150   8   8   BPL $01:E160      ; Only bit 7 selects the two extra commands.
01:E152   8   8   LDY #$01
01:E154   8   8   LDA #$F6
01:E156   8   8   JSL $00856D       ; Issue command $F6.
01:E15A   8   8   LDA #$F1
01:E15C   8   8   JSL $00856D       ; Follow with $F1.
01:E160   8   8   LDA #$36
01:E162   8   8   JSL $01802B       ; Both parameter paths issue command $36 on activation.
01:E166   8   8   RTS
```

### 01:E167

Wait for the opening marker unless bit 6 bypasses the wait.

```asm
; Source    M   X   Instruction       Interpretation
01:E167   8   8   LDA $0B
01:E169   8   8   BIT #$40
01:E16B   8   8   BNE $01:E182      ; Bit 6 jumps directly to the crossing handoff.
01:E16D   8   8   JSL $04B94A       ; Advance animation before inspecting its marker.
01:E171   8   8   LDA $0F
01:E173   8   8   BMI $01:E182      ; A negative marker completes opening.
01:E175   8   8   LDA $0B
01:E177   8   8   AND #$1F
01:E179   8   8   CMP #$11
01:E17B   8   8   BEQ $01:E181      ; Suppress the display helper for low five bits $11.
01:E17D   8   8   JSL $02D636       ; Ordinary nonterminal opening step.
01:E181   8   8   RTS
```

### 01:E182

Queue a return and then a crossing request in the same update.

```asm
; Source    M   X   Instruction       Interpretation
01:E182   8   8   JSL $04D130       ; Queue the saved approach action.
01:E186   8   8   JSL $04D19E       ; Usually overwrite that pending request with $9C immediately. No player pass separates these calls.
01:E18A   8   8   JSR $E317         ; Run the reveal helper even after bit 6 bypassed the wait.
01:E18D   8   8   LDA #$06
01:E18F   8   8   STA $01           ; Next mode is $06.
01:E191   8   8   REP #$20
01:E193  16   8   LDA #$0074
01:E196  16   8   STA $09F2         ; Store +116/256 pixel per update before any crossing integration.
01:E199  16   8   LDA $1A
01:E19B  16   8   CLC
01:E19C  16   8   ADC #$0008        ; Add eight pixels to the original door X.
01:E19F  16   8   STA $1E70         ; Write the horizontal target to both requested limits.
01:E1A2  16   8   STA $1E6E
01:E1A5  16   8   SEP #$20
01:E1A7   8   8   JSR $E3DD         ; Read the constant-one helper again.
01:E1AA   8   8   BNE $01:E1BB      ; Always branch to RTS in this image, skipping $01:E1AC..E1BA.
```

### 01:E1BB

Finish the opening update.

```asm
; Source    M   X   Instruction       Interpretation
01:E1BB   8   8   RTS               ; No horizontal displacement in this branch.
```

### 01:E1BC

Move the player once, then wait for exact camera equality.

```asm
; Source    M   X   Instruction       Interpretation
01:E1BC   8   8   PHD               ; Save the door direct page.
01:E1BD   8   8   PEA $09D8
01:E1C0   8   8   PLD               ; Switch D to player base $09D8.
01:E1C1   8   8   JSL $02D7F3       ; Integrate horizontal position once, including the equality update.
01:E1C5   8   8   PLD               ; Restore the door direct page.
01:E1C6   8   8   REP #$20
01:E1C8  16   8   LDA $1E5D
01:E1CB  16   8   CMP $1E70         ; Compare actual camera X against the requested limit as words.
01:E1CE  16   8   SEP #$20
01:E1D0   8   8   BNE $01:E1FA      ; Changing M leaves Z from CMP intact. Any unequal value stays in mode $06.
01:E1D2   8   8   LDA #$01
01:E1D4   8   8   JSL $04B967       ; Select closing script one.
01:E1D8   8   8   LDA #$08
01:E1DA   8   8   STA $01           ; Advance to mode $08.
01:E1DC   8   8   REP #$20
01:E1DE  16   8   LDA $1A
01:E1E0  16   8   CLC
01:E1E1  16   8   ADC #$0010
01:E1E4  16   8   STA $05           ; Place the visible panel 16 pixels right of its saved X.
01:E1E6  16   8   SEP #$20
01:E1E8   8   8   JSL $04D1B9       ; First queue the action saved by crossing entry.
01:E1EC   8   8   JSL $04D1CA       ; If eligible, replace the pending action with $9E before a player pass.
01:E1F0   8   8   LDA $0B
01:E1F2   8   8   BPL $01:E1FB      ; Bit 7 clear takes the $36 command branch.
01:E1F4   8   8   LDA #$37
01:E1F6   8   8   JSL $01802B       ; Bit 7 set issues command $37.
01:E1FA   8   8   RTS
```

### 01:E1FB

Ordinary closing command.

```asm
; Source    M   X   Instruction       Interpretation
01:E1FB   8   8   LDA #$36
01:E1FD   8   8   JSL $01802B       ; Issue $36 when bit 7 is clear.
01:E201   8   8   RTS
```

### 01:E202

Advance the closing animation.

```asm
; Source    M   X   Instruction       Interpretation
01:E202   8   8   JSL $04B94A       ; Update the animation before testing bit 7.
01:E206   8   8   LDA $0F
01:E208   8   8   BMI $01:E217      ; The marker takes the completion path.
01:E20A   8   8   LDA $0B
01:E20C   8   8   AND #$1F
01:E20E   8   8   CMP #$11
01:E210   8   8   BEQ $01:E216      ; Skip the display call for low five bits $11.
01:E212   8   8   JSL $02D636       ; Ordinary nonterminal closing step.
01:E216   8   8   RTS
```

### 01:E217

Separate complete release from the special intermediate exit.

```asm
; Source    M   X   Instruction       Interpretation
01:E217   8   8   LDA $0B
01:E219   8   8   AND #$1F
01:E21B   8   8   CMP #$11
01:E21D   8   8   BEQ $01:E22E      ; Low five bits $11 skip the foreground rewrite and proceed to ordinary release.
01:E21F   8   8   JSR $E269         ; Restore closed foreground at saved X.
01:E222   8   8   LDA $0A
01:E224   8   8   CMP #$11
01:E226   8   8   BNE $01:E22E      ; Only item ID $11 can defer release here.
01:E228   8   8   LDA $0B
01:E22A   8   8   CMP #$0A
01:E22C   8   8   BEQ $01:E23B      ; Require the full parameter $0A. Leave $1F25..$1F27 and the player release to a different controller.
01:E22E   8   8   JSL $04D1EF       ; Ordinary release calls the conditional wait-exit routine.
01:E232   8   8   STZ $1F25         ; Clear the first three masks independent of the helper outcome.
01:E235   8   8   STZ $1F26
01:E238   8   8   STZ $1F27
01:E23B   8   8   STZ $1F29         ; Both exits clear $1F29, $1F28 and $1F2A.
01:E23E   8   8   STZ $1F28
01:E241   8   8   STZ $1F2A
01:E244   8   8   REP #$20
01:E246  16   8   LDA $1C
01:E248  16   8   STA $09F2         ; Both exits restore the saved horizontal velocity.
01:E24B  16   8   LDA $05
01:E24D  16   8   CLC
01:E24E  16   8   ADC #$0400
01:E251  16   8   STA $05           ; Shift current panel X by another $0400, keeping the saved coordinate intact.
01:E253  16   8   SEP #$20
01:E255   8   8   STZ $1F45         ; Clear three global bytes before finishing.
01:E258   8   8   STZ $1F64
01:E25B   8   8   STZ $1F35
01:E25E   8   8   LDA #$04
01:E260   8   8   TRB $0A7D         ; Reset player flag bit 2.
01:E263   8   8   LDA #$0A
01:E265   8   8   STA $01           ; Set mode $0A for the immediate post-dispatch test.
01:E267   8   8   RTS
```

### 01:E268

Spare mode $0C.

```asm
; Source    M   X   Instruction       Interpretation
01:E268   8   8   RTS               ; Return to the shared post-dispatch checks.
```

### 01:E3DD

Return a constant to both door tests.

```asm
; Source    M   X   Instruction       Interpretation
01:E3DD   8   8   LDA #$01          ; A = 1 forces Z clear for the following BEQ or BNE.
01:E3DF   8   8   RTS
```

### 02:D58A

Check the current panel position relative to the camera.

```asm
; Source    M   X   Instruction       Interpretation
02:D58A   8   8   REP #$20
02:D58C  16   8   SEC
02:D58D  16   8   LDA $05
02:D58F  16   8   SBC $1E5D
02:D592  16   8   CLC
02:D593  16   8   ADC #$0040
02:D596  16   8   CMP #$0180        ; Using wrapping words, reject relative X outside [-64,320) in ordinary coordinates.
02:D599  16   8   BCS $02:D5A8      ; Carry set bypasses the Y test.
02:D59B  16   8   SEC
02:D59C  16   8   LDA $08
02:D59E  16   8   SBC $1E60
02:D5A1  16   8   CLC
02:D5A2  16   8   ADC #$0040
02:D5A5  16   8   CMP #$0160        ; Accept relative Y in [-64,288), again using wrapping word arithmetic.
02:D5A8  16   8   SEP #$20          ; Restore byte A without changing carry.
02:D5AA   8   8   RTL
```

### 02:D7F3

Integrate the low word and propagate its carry for nonnegative velocity.

```asm
; Source    M   X   Instruction       Interpretation
02:D7F3   8   8   PHP
02:D7F4   8   8   REP #$21          ; REP clears M and carry together.
02:D7F6  16   8   LDA $04
02:D7F8  16   8   ADC $1A           ; Add the signed Q8 speed to the fraction and low integer byte.
02:D7FA  16   8   STA $04           ; Save the low 16 position bits.
02:D7FC  16   8   SEP #$20
02:D7FE   8   8   BIT $1B
02:D800   8   8   BMI $02:D80A      ; Test the speed sign without changing carry from the addition.
02:D802   8   8   LDA $06
02:D804   8   8   ADC #$00          ; For $0074 only the carry reaches the high position byte.
02:D806   8   8   STA $06
02:D808   8   8   PLP               ; Restore caller status.
```

### 02:D809

Return from nonnegative integration.

```asm
; Source    M   X   Instruction       Interpretation
02:D809   8   8   RTL               ; Resume with the player direct page still selected.
```

### 02:D80A

Sign-extend a negative velocity.

```asm
; Source    M   X   Instruction       Interpretation
02:D80A   8   8   LDA $06
02:D80C   8   8   ADC #$FF          ; Add $FF and the carry to the high integer byte.
02:D80E   8   8   STA $06
02:D810   8   8   PLP               ; Restore the caller widths.
```

### 02:D811

Return from negative integration.

```asm
; Source    M   X   Instruction       Interpretation
02:D811   8   8   RTL               ; This branch is unnecessary for the ordinary positive crossing speed.
```

### 02:D917

Out-of-range path additionally clears an optional WRAM byte.

```asm
; Source    M   X   Instruction       Interpretation
02:D917   8   8   SEP #$20
02:D919   8   8   REP #$10
02:D91B   8  16   LDX $0C           ; Fetch the item word at +$0C.
02:D91D   8  16   BEQ $02:D928      ; A null offset skips the indexed store.
02:D91F   8  16   PHB
02:D920   8  16   LDA #$7E
02:D922   8  16   PHA
02:D923   8  16   PLB               ; Select data bank $7E temporarily.
02:D924   8  16   STZ $0000,X       ; Clear one byte at $7E plus the supplied offset.
02:D927   8  16   PLB               ; Restore DB before falling through to the slot reset.
```

### 02:D928

Reset the slot after mode $0A or the out-of-range path.

```asm
; Source    M   X   Instruction       Interpretation
02:D928   8   8   REP #$20
02:D92A  16   8   STZ $00           ; Clear activity and mode in one word.
02:D92C  16   8   STZ $02           ; Clear the next pair of slot bytes.
02:D92E  16   8   STZ $0E           ; Clear +$0E and the animation marker.
02:D930  16   8   SEP #$20
02:D932   8   8   RTL               ; X is eight bits on direct retirement and sixteen after $02:D917. This tail uses no index-width dependent operand.
```

### 04:8000

Select the player direct page.

```asm
; Source    M   X   Instruction       Interpretation
04:8000   8   8   PHP
04:8001   8   8   PHD
04:8002   8   8   SEP #$30          ; Set A and indexes to eight bits.
04:8004   8   8   PEA $09D8
04:8007   8   8   PLD               ; Set D to $09D8 for the player routines.
```

### 04:8054

Dispatch the current player mode.

```asm
; Source    M   X   Instruction       Interpretation
04:8054   8   8   LDX $01           ; Read player mode at +$01.
04:8056   8   8   JSR ($80BF,X)     ; Mode $02 reaches $04:81D0 through a program-bank word.
```

### 04:81D0

Route the ordinary player pass.

```asm
; Source    M   X   Instruction       Interpretation
04:81D0   8   8   LDA $1F36
04:81D3   8   8   BEQ $04:81E4      ; Zero status proceeds toward the request consumer.
04:81D5   8   8   BMI $04:81E4      ; Negative status does too.
04:81D7   8   8   LDA $02
04:81D9   8   8   CMP #$1A
04:81DB   8   8   BEQ $04:81E4      ; Action $1A bypasses the HP branch.
04:81DD   8   8   LDA $27
04:81DF   8   8   BEQ $04:81E4      ; Zero HP also bypasses this diversion.
04:81E1   8   8   JMP $A86C         ; Take the separate handler for remaining cases.
```

### 04:8213

Consume one pending request in the player pass with D = $09D8.

```asm
; Source    M   X   Instruction       Interpretation
04:8213   8   8   LDA $A3
04:8215   8   8   BPL $04:823C      ; If bit 7 is clear, go directly to normal action dispatch preparation.
04:8217   8   8   JSR $A6D4         ; Check the current action against the pending request.
04:821A   8   8   BEQ $04:823C      ; Z set leaves the pending byte intact on this path.
04:821C   8   8   LDA $A3
04:821E   8   8   CMP #$EC
04:8220   8   8   BNE $04:8227      ; Except for $EC, process ordinary actions through $04:8227.
04:8222   8   8   JSR $A7D0         ; Dedicated path for $EC, outside this door sequence.
```

### 04:8225

Join request clearing after the special case.

```asm
; Source    M   X   Instruction       Interpretation
04:8225   8   8   BRA $04:823A      ; Skip the ordinary action writer.
```

### 04:8227

Commit the action, optionally restore a substate, then dispatch.

```asm
; Source    M   X   Instruction       Interpretation
04:8227   8   8   LDA $A3
04:8229   8   8   AND #$7F          ; Remove the pending bit.
04:822B   8   8   JSR $B900         ; Store action and reset substate.
04:822E   8   8   LDA $A5
04:8230   8   8   BPL $04:823A      ; Only player flag bit 7 reinstates the saved substate.
04:8232   8   8   LDA #$80
04:8234   8   8   TRB $A5           ; Clear this flag after consuming it.
04:8236   8   8   LDA $A6
04:8238   8   8   STA $03           ; Restore the saved substate from player +$A6.
04:823A   8   8   STZ $A3           ; Clear the consumed request byte.
04:823C   8   8   JSR $A9E0         ; Run the common pre-dispatch helper.
04:823F   8   8   LDX $02
04:8241   8   8   JSR ($824B,X)     ; Use the active action as the byte offset into bank $04 words.
04:8244   8   8   LDA #$29
04:8246   8   8   TRB $AC           ; Clear bits $29 after the handler.
04:8248   8   8   JMP $A600         ; Resume ordinary player processing.
```

### 04:9364

Player action $18.

```asm
; Source    M   X   Instruction       Interpretation
04:9364   8   8   RTS               ; Immediate return. The held action contributes no movement.
```

### 04:9365

Player action $1C.

```asm
; Source    M   X   Instruction       Interpretation
04:9365   8   8   LDA $2F
04:9367   8   8   BNE $04:9364      ; Nonzero +$2F returns via the held-action RTS.
04:9369   8   8   JSL $04B94A       ; Otherwise only the animation helper runs here. Horizontal integration is in the door pass.
04:936D   8   8   RTS
```

### 04:936E

Player action $1E.

```asm
; Source    M   X   Instruction       Interpretation
04:936E   8   8   LDX $03           ; Use the active player substate as an even byte offset.
04:9370   8   8   JMP ($9373,X)     ; Select wait initialization, airborne or grounded handling via $04:9373.
```

### 04:A6D4

Check whether a pending request may be consumed.

```asm
; Source    M   X   Instruction       Interpretation
04:A6D4   8   8   LDA $02
04:A6D6   8   8   CMP #$0C
04:A6D8   8   8   BEQ $04:A6E6      ; Action $0C returns with Z set, suppressing consumption.
04:A6DA   8   8   CMP #$58
04:A6DC   8   8   BNE $04:A6E6      ; Other actions except $58 return with Z clear.
04:A6DE   8   8   LDA $A3
04:A6E0   8   8   CMP #$8C
04:A6E2   8   8   BEQ $04:A6E7      ; For $58, only request $8C is accepted.
04:A6E4   8   8   LDA #$00          ; With any other request return Z set.
04:A6E6   8   8   RTS
```

### 04:A6E7

Accept the $58 to $0C exception.

```asm
; Source    M   X   Instruction       Interpretation
04:A6E7   8   8   LDA #$01          ; Force Z clear for the caller.
04:A6E9   8   8   RTS
```

### 04:B900

Commit a normal pending action.

```asm
; Source    M   X   Instruction       Interpretation
04:B900   8   8   STA $02           ; Replace current action.
04:B902   8   8   STZ $03           ; Start in substate zero unless the caller restores a saved substate.
04:B904   8   8   RTS
```

### 04:D0E8

Prepare the held-action request while preserving processor status.

```asm
; Source    M   X   Instruction       Interpretation
04:D0E8   8   8   PHP
04:D0E9   8   8   SEP #$30          ; Force eight-bit A and indexes.
04:D0EB   8   8   LDA $09DA
04:D0EE   8   8   CMP #$18
04:D0F0   8   8   BEQ $04:D129      ; Already in action $18 skips saving and clears the pending bit.
04:D0F2   8   8   CMP #$5C
04:D0F4   8   8   BEQ $04:D0FA      ; Action $5C takes the zero-save path.
04:D0F6   8   8   CMP #$5E
04:D0F8   8   8   BNE $04:D102      ; Action $5E does the same. Others check the pending action.
04:D0FA   8   8   STZ $0A42         ; Save zero action and zero substate.
04:D0FD   8   8   STZ $0A7E
04:D100   8   8   BRA $04:D118      ; Join the common request writer.
```

### 04:D102

Prefer an existing pending action when bit 7 is set.

```asm
; Source    M   X   Instruction       Interpretation
04:D102   8   8   LDX $0A7B
04:D105   8   8   BPL $04:D10F      ; With no pending request, save the active action and substate.
04:D107   8   8   STZ $0A7E         ; A saved pending request gets substate zero.
04:D10A   8   8   STX $0A42         ; Store all eight request bits.
04:D10D   8   8   BRA $04:D118      ; Continue with the new hold request.
```

### 04:D10F

Save the active pair, then request action $18.

```asm
; Source    M   X   Instruction       Interpretation
04:D10F   8   8   STA $0A42         ; Save the current action.
04:D112   8   8   LDA $09DB
04:D115   8   8   STA $0A7E         ; Save the current substate.
04:D118   8   8   LDA #$01
04:D11A   8   8   STA $0A46         ; Set the player control byte to one.
04:D11D   8   8   LDA #$98
04:D11F   8   8   STA $0A7B         ; Store $98 in the single pending-action byte.
04:D122   8   8   LDA #$80
04:D124   8   8   TRB $0A7D         ; Clear the optional substate-restore flag.
04:D127   8   8   PLP               ; Restore caller status.
```

### 04:D128

Return to the accepted door update.

```asm
; Source    M   X   Instruction       Interpretation
04:D128   8   8   RTL               ; No write to the active action here.
```

### 04:D129

Handle a repeated hold request.

```asm
; Source    M   X   Instruction       Interpretation
04:D129   8   8   LDA #$80
04:D12B   8   8   TRB $0A7B         ; Clear pending bit 7 while preserving the low seven bits.
04:D12E   8   8   PLP               ; Restore caller status.
```

### 04:D12F

End repeated hold handling.

```asm
; Source    M   X   Instruction       Interpretation
04:D12F   8   8   RTL               ; Return without replacing the saved pair.
```

### 04:D130

Queue the saved approach and decide whether to reinstate its substate.

```asm
; Source    M   X   Instruction       Interpretation
04:D130   8   8   PHP
04:D131   8   8   SEP #$30          ; Force byte mode until PLP.
04:D133   8   8   LDA $0A42
04:D136   8   8   ORA #$80
04:D138   8   8   STA $0A7B         ; Write saved action OR $80 to the pending byte.
04:D13B   8   8   AND #$7F
04:D13D   8   8   CMP #$0E
04:D13F   8   8   BEQ $04:D155      ; For $0E, $14 or $20, restore the saved substate if the request survives.
04:D141   8   8   CMP #$14
04:D143   8   8   BEQ $04:D155
04:D145   8   8   CMP #$20
04:D147   8   8   BEQ $04:D155
04:D149   8   8   CMP #$54
04:D14B   8   8   BEQ $04:D155      ; Also select restoration for $54 and $56.
04:D14D   8   8   CMP #$56
04:D14F   8   8   BEQ $04:D155
04:D151   8   8   CMP #$54
04:D153   8   8   BMI $04:D15C      ; After masking to seven bits, all remaining values below $54 clear this flag.
04:D155   8   8   LDA #$80
04:D157   8   8   TSB $0A7D         ; Set the substate-restore bit.
04:D15A   8   8   BRA $04:D161      ; Join the control-byte reset.
```

### 04:D15C

Clear the restore bit for the other actions and drop the hold.

```asm
; Source    M   X   Instruction       Interpretation
04:D15C   8   8   LDA #$80
04:D15E   8   8   TRB $0A7D         ; Clear bit 7 only.
04:D161   8   8   STZ $0A46         ; Both paths clear $0A46 and $1F4F.
04:D164   8   8   STZ $1F4F
04:D167   8   8   PLP               ; Restore caller status.
```

### 04:D168

Return to the crossing request.

```asm
; Source    M   X   Instruction       Interpretation
04:D168   8   8   RTL               ; The door calls $04:D19E next.
```

### 04:D19E

Request crossing from the active action, independent of the pending approach.

```asm
; Source    M   X   Instruction       Interpretation
04:D19E   8   8   LDA $09DA
04:D1A1   8   8   CMP #$1C
04:D1A3   8   8   BEQ $04:D1B8      ; Already in $1C returns without replacing the prior request.
04:D1A5   8   8   STA $0A45         ; Save the active action, not the queued approach.
04:D1A8   8   8   STA $0A46         ; Copy the active value into the control byte too.
04:D1AB   8   8   STZ $0A60         ; Zero $0A60.
04:D1AE   8   8   LDA #$9C
04:D1B0   8   8   STA $0A7B         ; Queue $9C over the previous request.
04:D1B3   8   8   LDA #$80
04:D1B5   8   8   TRB $0A7D         ; Cancel any substate restoration left by $04:D130.
04:D1B8   8   8   RTL
```

### 04:D1B9

At scroll equality, request the action held at crossing entry.

```asm
; Source    M   X   Instruction       Interpretation
04:D1B9   8   8   LDA $0A45
04:D1BC   8   8   ORA #$80
04:D1BE   8   8   STA $0A7B         ; Write the saved action with bit 7 set.
04:D1C1   8   8   LDA #$80
04:D1C3   8   8   TRB $0A7D         ; Disable substate restoration.
04:D1C6   8   8   STZ $0A46         ; Clear the player control byte.
04:D1C9   8   8   RTL
```

### 04:D1CA

Replace that request with wait only when eligible.

```asm
; Source    M   X   Instruction       Interpretation
04:D1CA   8   8   LDA $09FF
04:D1CD   8   8   AND #$7F
04:D1CF   8   8   BEQ $04:D1EE      ; Zero low seven HP bits leave the preceding request unchanged.
04:D1D1   8   8   LDA $0A7D
04:D1D4   8   8   BIT #$10
04:D1D6   8   8   BNE $04:D1E9      ; Player flag $10 redirects to a bit-set without requesting wait.
04:D1D8   8   8   LDA #$9E
04:D1DA   8   8   STA $0A7B         ; Queue $9E, which selects action $1E.
04:D1DD   8   8   LDA #$80
04:D1DF   8   8   TRB $0A7D         ; Disable substate restoration.
04:D1E2   8   8   STA $0A46         ; Store $80 in the control byte.
04:D1E5   8   8   STZ $0A08         ; Clear the hurt byte.
04:D1E8   8   8   RTL
```

### 04:D1E9

Record the alternative wait condition.

```asm
; Source    M   X   Instruction       Interpretation
04:D1E9   8   8   LDA #$20
04:D1EB   8   8   TSB $0A7D         ; Set bit 5, preserving the earlier pending action.
04:D1EE   8   8   RTL               ; The zero-HP path returns directly here.
```

### 04:D1EF

Guard release by the active action.

```asm
; Source    M   X   Instruction       Interpretation
04:D1EF   8   8   LDA $09DA
04:D1F2   8   8   CMP #$1E
04:D1F4   8   8   BEQ $04:D1F7      ; Proceed only when action $1E is current. A pending $9E alone is insufficient.
04:D1F6   8   8   RTL
```

### 04:D1F7

Release an ordinary active wait.

```asm
; Source    M   X   Instruction       Interpretation
04:D1F7   8   8   LDA $0A7D
04:D1FA   8   8   BIT #$10
04:D1FC   8   8   BNE $04:D211      ; If flag $10 is set, use a separate exit.
04:D1FE   8   8   LDA #$80
04:D200   8   8   STA $0A7B         ; Queue $80 for action zero.
04:D203   8   8   LDA #$80
04:D205   8   8   TRB $0A7D         ; Clear the substate-restore flag.
04:D208   8   8   STZ $0A46         ; Clear the control byte.
04:D20B   8   8   LDA #$20
04:D20D   8   8   TRB $0A7D         ; Clear the alternate wait bit.
04:D210   8   8   RTL
```

### 04:D211

Signal an alternate exit without queuing action zero.

```asm
; Source    M   X   Instruction       Interpretation
04:D211   8   8   LDA #$40
04:D213   8   8   TSB $0A84         ; Set bit 6 of $0A84 only.
04:D216   8   8   RTL
```

## Sources

- `docs/bosses/review/x3-room-doors/Timing.md`
- `docs/bosses/review/x3-room-doors/Rooms.md`
- `docs/levels/native-boss-doors.md`
- `docs/parity/x3-player-wait.md`
- `docs/parity/x3-hyper-chip.md`
- `MegaEDXCore/Research/mmx3-room-doors.json`
- `XSharp/Engine/Entities/Objects/BossDoor.cs`

## Open questions

- The original static review covered exceptional states and parameters without establishing their reachability. The stage 04 controls below isolate selected branches.
- The $11/$0A deferred exit is visible in the door logic. Timing of the external release, camera convergence, foreground rendering and full encounter admission are outside this trace.
- Descriptor addresses assume the normal data bank $06. The initialization at $00:8038 establishes that value, but this review does not trace every intervening bank change.
- Regression. test_x3_foreground_climb.py supplies stage 04 records #34 and #6 with the player and scroll tasks held. Door $11/$09 at (2040,615) uses $06:D597. With the player rectangle at $06:B404, action $08/02 and pending movement suppressed, the tested inclusive integer limits are X=2021..2059 and Y=608..642. X=2020+255/256 fails the box test. Y=607+255/256 fails the earlier height gate. Matching these contacts in XSharp requires both the RoomPanel height test in BossDoor.OnStartTrigger and the caller’s contact check.
- In the same $00:D957 pass at X=2032, admission at Y=608 queues $98 and sets $1F2A before the event sweep. The restricted sweep skips positive event #6 and preserves TM/TS/CGWSEL/CGADSUB=$13/$10/$02/$4B. Rejection at Y=607 permits the ordinary sweep to release the event immediately, giving $13/$00/$00/$00. At Y=612, actions $12 or $58, bit zero of $1F5F, bit four of $0A7D and active hurt without blink each reject individually. A nonzero blink byte reopens the hurt gate. These are controlled positions, independent of the optional input route in native_x3_foreground_climb.py.
