# X2 — Fishern tracking overlap and timed child spawning

X2 USA SHA-1 637079014421563283CDED6AEAA0604597B2E33C. Event $19 is both placed and created dynamically. In the event $5E attack, projectile $2C can convert to $19 when the low two random bits equal two, the player has nonzero masked HP and a body slot is free. It seeds +$31 with 378. A positive $1F72 spends this word after movement, while a negative byte selects death immediately at that check. Another distinction is the word INC at $04:945A. When the player is above, the direction byte $FF becomes zero and the adjacent low target Y byte increments modulo 256. The upper byte stays unchanged. The C# controller keeps the original row. A roll of zero with fish Y 100 and player Y 92 therefore ends native tracking at its first comparison against 93, while the managed comparison against 92 needs another visit. These are static code predictions, separate from runtime measurements.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Fishern body slot | +$01 | 1 | Even lifecycle offset. Zero enters setup, two enters active movement and four requests death. | `04:915E`, `00:DA24`, `04:9203` |
| Fishern body slot | +$02 | 1 | Movement offset zero initializes swim, two continues and four dispatches a turn. | `04:91C6`, `04:9220`, `04:9269`, `04:93F7` |
| Fishern body slot | +$03 | 1 | Even swim stroke offset 0 to 10, reused as a turn phase offset 0 to 6. | `04:9234`, `04:9366`, `04:946F` |
| Fishern body slot | +$0B | 1 | Any nonzero parameter enables a conditional 288-pixel left shift. Both subtype values for the conversion row are zero. | `04:9174`, `29:CF8D` |
| Fishern body slot | +$0C | 2 | Optional link to a bank-$7E event status byte. Retirement clears the byte when the link is nonzero. | `00:DB4F`, `00:DB58` |
| Fishern body slot | +$11 | 1 | Facing is bit 6. A16 BIT at +$10 tests this same bit through V. Bits 1 through 3 are restored before movement. | `04:918A`, `04:91C4`, `04:93C7`, `04:9429` |
| Fishern body slot | +$1A | 2 | Signed horizontal velocity in 1/256 pixel units. Cruise magnitude 512, directed stroke 256, turn increment 32. | `04:92AE`, `04:93A2`, `04:93E7`, `04:9480` |
| Fishern body slot | +$1C | 2 | Signed upward velocity in 1/256 pixel units. The host uses positive Y downward. | `04:948C`, `04:94A5`, `04:94BF` |
| Fishern body slot | +$20 | 2 | Near descriptor offset $C4FB under DBR $06. The first four bytes give zero offsets and half extents 13 and 9. | `04:91A7` |
| Fishern body slot | +$2B | 1 | A repeated obstacle requests a corner turn when both masks $0C and $03 have a set bit. | `04:927A`, `04:9280` |
| Fishern body slot | +$31 | 2 | Countdown initialized to 378 by the conversion producer. Body setup does not initialize it. Positive mode decrements modulo 65536 and tests the result for zero. | `29:CF9F`, `00:DA44`, `04:91DA` |
| Fishern body slot | +$33 | 1 | Saved mask $0E from the initial slot flags. | `04:918E`, `04:91C2` |
| Fishern body slot | +$34 | 1 | Cruise visits remaining until a decision, initially 20. The first cruise update spends one immediately. | `04:91BE`, `04:92C0`, `04:91E6`, `04:91EF` |
| Fishern body slot | +$35 | 1 | Byte offset zero enters a stroke and two selects its continuation. A latched obstacle can reset tracking setup. | `04:9299`, `04:92C7`, `04:9278`, `04:9471` |
| Fishern body slot | +$36 | 1 | Direction flag, $FF initially and zero for an upward target after word INC. The increment writes through +$37. | `04:944C`, `04:945A`, `04:9485` |
| Fishern body slot | +$37 | 2 | Remembered integer Y. On the negative delta path only its low byte becomes (original low plus one) modulo 256. Tracking compares against this modified word. | `04:9453`, `04:945A`, `04:92DC` |
| Fishern body slot | +$39 | 1 | Remaining timed stroke calls. Values six or fourteen include the first visit. | `04:9302`, `04:9313`, `04:9333`, `04:9355`, `04:9359` |
| Fishern body slot | +$3A | 1 | Count choices to three, then check horizontal orientation before consuming another draw. | `04:919E`, `04:9419`, `04:9438`, `04:9441` |
| Fishern body slot | +$3B | 1 | Wrapping obstacle latch incremented on turn setup and cleared by a clear path. | `04:9263`, `04:926D`, `04:9387` |
| Fishern body slot | +$3C | 2 | Home row in pixels. Vertical speed is cleared at or above the upper limit and strictly below the lower limit. | `04:9172`, `04:94AC`, `04:94B5` |
| Low memory | $1F72 | 1 | Zero leaves the slot timer untouched. Positive spends it. Negative selects death after motion. Event $5E writes one and $FF on the two reviewed paths. | `2A:D124`, `2A:DCB4`, `04:91D1` |
| Projectile $2C slot | +$35 | 1 | Initial 50-count travel period ends early on clamping. Conversion wait then uses 15 calls. | `29:CF0A`, `29:CF41`, `29:CF47`, `29:CF4E` |
| ROM bank $06 | $E1FE | 16 | Four records with stride four selected by random low two bits. Byte zero gives body ID $09, $3F, $19 or $58. Bytes one and two are alternate subtypes. Offset three is unused here. The $19 record starts at $E206. | `29:CF78`, `29:CF7C`, `29:CF8A` |
| ROM bank $06 | $C505 | 16 | Near roll counts for stroke offsets 2, 4, 6, 8 and 10 are 2, 4, 3, 4 and 3. | `04:9447`, `04:9467` |
| ROM bank $06 | $C515 | 16 | Far roll counts for offsets 2, 4 and 6 are 4, 6 and 6. | `04:9447`, `04:946C` |
| ROM bank $06 | $B0AE | 8 | Death row three. Weights 220, 0, 0, 24, 12, 0, 0, 0 exhaust the byte domain. Subtypes one and zero require a successful item allocation. | `04:940C`, `08:E000` |
| Event stream bank $29 | $DE2C and $F85A | 7 | First $19 records in stages $03 and $0A. Four subtype-zero placements in $03 and eight placements in $0A. Three pairs in $0A have matching coordinates with subtype one preceding zero, at X 494, 628 and 776. Each placement is seven bytes. | `00:D221`, `04:9174` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `04:9164` | `6A 91` | `04` | `04:916A` | `04:9160` | Byte offset $00. Initialize and fall directly into the active visit. |
| `04:9166` | `C2 91` | `04` | `04:91C2` | `04:9160` | Byte offset $02. Move, limit Y, test the special timer, then consider a choice. |
| `04:9168` | `0A 94` | `04` | `04:940A` | `04:9160` | Byte offset $04. Death dispatch. |
| `04:9218` | `1E 92` | `04` | `04:921E` | `04:91C8` | Byte offset $00. Swim integrates the previous velocity before the stroke routine. |
| `04:921A` | `2C 92` | `04` | `04:922C` | `04:91C8` | Byte offset $02. Continue at a shared instruction in this routine. |
| `04:921C` | `66 93` | `04` | `04:9366` | `04:91C8` | Byte offset $04. Dispatch the four turn phases. |
| `04:928D` | `99 92` | `04` | `04:9299` | `04:9236` | Byte offset $00. Dispatch cruise. |
| `04:928F` | `C7 92` | `04` | `04:92C7` | `04:9236` | Byte offset $02. Dispatch tracking. |
| `04:9291` | `F4 92` | `04` | `04:92F4` | `04:9236` | Byte offset $04. Dispatch short approach. |
| `04:9293` | `08 93` | `04` | `04:9308` | `04:9236` | Byte offset $06. Dispatch coast or continue approach. |
| `04:9295` | `19 93` | `04` | `04:9319` | `04:9236` | Byte offset $08. Dispatch short evasion or continue coast. |
| `04:9297` | `39 93` | `04` | `04:9339` | `04:9236` | Byte offset $0A. Dispatch long evasion or continue short evasion. |
| `04:936B` | `73 93` | `04` | `04:9373` | `04:9368` | Byte offset $00. Start a turn and brake on the same visit. |
| `04:936D` | `93 93` | `04` | `04:9393` | `04:9368` | Byte offset $02. Continue at a shared instruction in this routine. |
| `04:936F` | `BF 93` | `04` | `04:93BF` | `04:9368` | Byte offset $04. Stationary pivot. |
| `04:9371` | `D8 93` | `04` | `04:93D8` | `04:9368` | Byte offset $06. Accelerate and return to swimming. |
| `29:CED8` | `DC CE` | `29` | `29:CEDC` | `29:CED4` | Byte offset $00. Seed projectile state. |
| `29:CEDA` | `13 CF` | `29` | `29:CF13` | `29:CED4` | Byte offset $02. Active projectile. |
| `29:CF21` | `25 CF` | `29` | `29:CF25` | `29:CF15` | Byte offset $00. Travel until a clamp or timer expiry. |
| `29:CF23` | `4E CF` | `29` | `29:CF4E` | `29:CF15` | Byte offset $02. Convert or retire on the fifteenth visit. |
| `04:929E` | `A2 92` | `04` | `04:92A2` | `04:929B` | Byte offset $00. Cruise rate and countdown. |
| `04:92A0` | `C0 92` | `04` | `04:92C0` | `04:929B` | Byte offset $02. Continue at a shared instruction in this routine. |
| `04:92CC` | `D0 92` | `04` | `04:92D0` | `04:92C9` | Byte offset $00. Track the saved row with an exclusive eight-pixel window. |
| `04:92CE` | `D7 92` | `04` | `04:92D7` | `04:92C9` | Byte offset $02. Continue at a shared instruction in this routine. |
| `04:92F9` | `FD 92` | `04` | `04:92FD` | `04:92F6` | Byte offset $00. Start short approach. |
| `04:92FB` | `59 93` | `04` | `04:9359` | `04:92F6` | Byte offset $02. Continue at a shared instruction in this routine. |
| `04:930D` | `11 93` | `04` | `04:9311` | `04:930A` | Byte offset $00. Start coast. |
| `04:930F` | `59 93` | `04` | `04:9359` | `04:930A` | Byte offset $02. Continue at a shared instruction in this routine. |
| `04:931E` | `22 93` | `04` | `04:9322` | `04:931B` | Byte offset $00. Start short evasion. |
| `04:9320` | `59 93` | `04` | `04:9359` | `04:931B` | Byte offset $02. Continue at a shared instruction in this routine. |
| `04:933E` | `42 93` | `04` | `04:9342` | `04:933B` | Byte offset $00. Start long evasion and share timed countdown. |
| `04:9340` | `59 93` | `04` | `04:9359` | `04:933B` | Byte offset $02. Continue at a shared instruction in this routine. |
| `00:FBC0` | `DB FC` | `00` | `00:FCDB` | `00:D225` | Body ID $19. |
| `00:FC4A` | `30 FE` | `00` | `00:FE30` | `00:D225` | Body ID $5E. |
| `00:FA8F` | `74 FB` | `00` | `00:FB74` | `00:D1BE` | Projectile ID $2C. |
| `2A:D0DD` | `E3 D0` | `2A` | `2A:D0E3` | `2A:D0D6` | Setup phase. |
| `2A:D0DF` | `C1 D1` | `2A` | `2A:D1C1` | `2A:D0D6` | Active phase. |
| `2A:D0EC` | `1C D1` | `2A` | `2A:D11C` | `2A:D0E5` | Setup offset four. |
| `2A:D1E5` | `A4 D3` | `2A` | `2A:D3A4` | `2A:D1C7` | Action offset eight. |
| `2A:D1E7` | `B5 D3` | `2A` | `2A:D3B5` | `2A:D1C7` | Action offset ten. |
| `2A:D3C2` | `29 D4` | `2A` | `2A:D429` | `2A:D3B7` | Subphase offset eight. |
| `00:D893` | `DA D8` | `00` | `00:D8DA` | `00:D88C` | Queue selector four. |
| `08:E00D` | `35 E0` | `08` | `08:E035` | `08:E00A` | No drop. |
| `08:E013` | `21 E0` | `08` | `08:E021` | `08:E00A` | Item subtype one. |
| `08:E015` | `1D E0` | `08` | `08:E01D` | `08:E00A` | Item subtype zero. |
| `00:FCDC` | `5E 91 04` | encoded | `04:915E` | `00:FCDB` | Body lifecycle. |
| `04:916B` | `22 DA 00` | encoded | `00:DA22` | `04:916A` | Shared setup preserves the producer timer. |
| `04:91CC` | `91 94` | `04` | `04:9491` | `04:91CB` | Upper probe. |
| `04:91CF` | `AA 94` | `04` | `04:94AA` | `04:91CE` | Home limits. |
| `04:91EB` | `19 94` | `04` | `04:9419` | `04:91EA` | Third choice can bypass randomness. |
| `04:920A` | `59 D8 00` | encoded | `00:D859` | `04:9209` | Inner activity window. |
| `04:920E` | `13 D8 00` | encoded | `00:D813` | `04:920D` | Outer retention window. |
| `04:9214` | `4B DB 00` | encoded | `00:DB4B` | `04:9213` | Retire a linked slot. |
| `04:92D1` | `74 94` | `04` | `04:9474` | `04:92D0` | Set the directed vector. |
| `04:92FE` | `74 94` | `04` | `04:9474` | `04:92FD` | Set the directed vector. |
| `04:9323` | `74 94` | `04` | `04:9474` | `04:9322` | Set the directed vector. |
| `04:9343` | `74 94` | `04` | `04:9474` | `04:9342` | Set the directed vector. |
| `04:940D` | `F5 DF 08` | encoded | `08:DFF5` | `04:940C` | Drop choice for row three. |
| `04:9415` | `4B DB 00` | encoded | `00:DB4B` | `04:9414` | Retire a linked slot. |
| `00:FE31` | `D4 D0 2A` | encoded | `2A:D0D4` | `00:FE30` | Source of the special timing mode. |
| `2A:D1D7` | `56 DC` | `2A` | `2A:DC56` | `2A:D1D6` | Capture receiver flags across the response. |
| `2A:D42F` | `EA DB` | `2A` | `2A:DBEA` | `2A:D42E` | Reserve a projectile. |
| `2A:D434` | `EA DB` | `2A` | `2A:DBEA` | `2A:D433` | Reserve a projectile. |
| `2A:DBEB` | `1C DB 00` | encoded | `00:DB1C` | `2A:DBEA` | Projectile allocation. |
| `00:FB75` | `D2 CE 29` | encoded | `29:CED2` | `00:FB74` | Projectile lifecycle. |
| `29:CF19` | `59 D8 00` | encoded | `00:D859` | `29:CF18` | Inner activity window. |
| `29:CF3D` | `A9 CF` | `29` | `29:CFA9` | `29:CF3C` | Lower X boundary. |
| `29:CF59` | `64 CF` | `29` | `29:CF64` | `29:CF58` | Gate conversion by player health. |
| `29:CF60` | `67 DB 00` | encoded | `00:DB67` | `29:CF5F` | Free the former projectile. |
| `29:CF6D` | `E5 DA 00` | encoded | `00:DAE5` | `29:CF6C` | Body allocation. |
| `08:E024` | `CB DF` | `08` | `08:DFCB` | `08:E023` | Optional item creation. |
| `08:DFD1` | `7D DA 00` | encoded | `00:DA7D` | `08:DFD0` | Item pool. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:D211

Dispatch the active body slot.

```asm
; Source    M   X   Instruction       Interpretation
00:D211   8   8   REP #$20
00:D213  16   8   LDA $05           ; Read integer X through the body direct page.
00:D215  16   8   STA $22           ; Snapshot X before the handler.
00:D217  16   8   LDA $08
00:D219  16   8   STA $24           ; Snapshot Y.
00:D21B  16   8   SEP #$20          ; Restore byte A. The body loop at $00:D1C7 established byte indexes.
00:D21D   8   8   LDA #$80
00:D21F   8   8   TRB $0E           ; Clear the upper activity flag.
00:D221   8   8   LDA $0A
00:D223   8   8   ASL A             ; Double the ID byte.
00:D224   8   8   TAX
00:D225   8   8   JMP ($FB8E,X)     ; Program-bank table $FB8E supplies separate entries for $19 and $5E.
```

### 00:FCDB

Event $19 veneer.

```asm
; Source    M   X   Instruction       Interpretation
00:FCDB   8   8   JSL $04915E       ; Call the Fishern controller in bank $04.
00:FCDF   8   8   RTS               ; Return to the pool. The retirement exit can leave indexes wide.
```

### 04:915E

Body lifecycle.

```asm
; Source    M   X   Instruction       Interpretation
04:915E   8   8   LDX $01           ; Phase is an even byte offset.
04:9160   8   8   JSR ($9164,X)     ; Call setup, active or death through the bank-$04 table.
04:9163   8   8   RTL               ; Return to the stub. X8 shown for a retained slot. Retirement can leave X16.
```

### 04:916A

Initialize and fall directly into the active visit.

```asm
; Source    M   X   Instruction       Interpretation
04:916A   8   8   JSL $00DA22       ; Shared setup clears velocity but preserves the word at +$31.
04:916E   8   8   REP #$20
04:9170  16   8   LDA $08
04:9172  16   8   STA $3C           ; Store the integer home row.
04:9174  16   8   LDA $0B
04:9176  16   8   AND #$00FF
04:9179  16   8   BEQ $04:9188      ; A zero subtype bypasses the shift.
04:917B  16   8   LDA $05
04:917D  16   8   CMP $09DD
04:9180  16   8   BMI $04:9188      ; Skip subtraction if the signed difference has bit 15 set.
04:9182  16   8   SEC
04:9183  16   8   SBC #$0120
04:9186  16   8   STA $05           ; Otherwise shift X left 288 pixels before deciding facing.
04:9188  16   8   SEP #$20
04:918A   8   8   LDA $11
04:918C   8   8   AND #$0E
04:918E   8   8   STA $33           ; Preserve bits 1 to 3 from the loaded flags.
04:9190   8   8   LDA #$01
04:9192   8   8   STA $27           ; HP one.
04:9194   8   8   LDA #$01
04:9196   8   8   STA $26           ; Contact damage one.
04:9198   8   8   LDA #$04
04:919A   8   8   STA $12           ; Select queue offset four.
04:919C   8   8   STZ $2F
04:919E   8   8   STZ $3A           ; Zero the choice counter and obstacle latch.
04:91A0   8   8   STZ $3B
04:91A2   8   8   REP #$20
04:91A4  16   8   LDA #$C4FB
04:91A7  16   8   STA $20           ; Store the bank-$06 collision descriptor offset.
04:91A9  16   8   LDA #$0040
04:91AC  16   8   TSB $11           ; Set facing bit 6 first.
04:91AE  16   8   LDA $05
04:91B0  16   8   CMP $09DD
04:91B3  16   8   BMI $04:91BA      ; Keep it set for a negative post-shift X difference.
04:91B5  16   8   LDA #$0040
04:91B8  16   8   TRB $11           ; Otherwise clear it, including equality.
04:91BA  16   8   SEP #$20
04:91BC   8   8   LDA #$14
04:91BE   8   8   STA $34           ; Seed 20 cruise visits.
04:91C0   8   8   STZ $02           ; Enter initial swim without an intervening return.
```

### 00:DA22

Shared setup preserves the producer timer.

```asm
; Source    M   X   Instruction       Interpretation
00:DA22   8   8   LDA #$02
00:DA24   8   8   STA $01           ; Set outer phase two.
00:DA26   8   8   LDA #$03
00:DA28   8   8   STA $28
00:DA2A   8   8   LDA $0A
00:DA2C   8   8   DEC A
00:DA2D   8   8   ASL A             ; Byte index equals twice ID minus two. For $19 the offset is $30.
00:DA2E   8   8   TAX
00:DA2F   8   8   LDA $A34D,X       ; Load selector $29 from $06:A37D.
00:DA32   8   8   STA $16
00:DA34   8   8   LDA $A34E,X       ; The adjacent lookup index is also $29.
00:DA37   8   8   TAX
00:DA38   8   8   LDA $7F8200,X
00:DA3C   8   8   STA $18
00:DA3E   8   8   LDA $7F8300,X
00:DA42   8   8   STA $11           ; Install the flag byte from the bank-$7F lookup.
00:DA44   8   8   STZ $30           ; This STZ is one byte only. It leaves +$31 and +$32 intact.
00:DA46   8   8   REP #$20          ; Widen only after clearing +$30.
00:DA48  16   8   STZ $1A           ; Clear velocity and the next two words.
00:DA4A  16   8   STZ $1C
00:DA4C  16   8   STZ $1E
00:DA4E  16   8   SEP #$20          ; Restore byte A.
00:DA50   8   8   RTL
```

### 04:91C2

Move, limit Y, test the special timer, then consider a choice.

```asm
; Source    M   X   Instruction       Interpretation
04:91C2   8   8   LDA $33
04:91C4   8   8   TSB $11           ; Restore the saved mask.
04:91C6   8   8   LDX $02
04:91C8   8   8   JSR ($9218,X)     ; Call the current movement mode first.
04:91CB   8   8   JSR $9491         ; Apply the upper surface probe.
04:91CE   8   8   JSR $94AA         ; Apply the asymmetric home limits.
04:91D1   8   8   LDA $1F72
04:91D4   8   8   BEQ $04:91E0      ; Zero bypasses the countdown completely.
04:91D6   8   8   BMI $04:9201      ; Negative bypasses countdown, choice and shot reception and requests death.
04:91D8   8   8   REP #$20          ; Widen A for the countdown.
04:91DA  16   8   DEC $31           ; Decrement the full word even on turns. An initial zero wraps to $FFFF.
04:91DC  16   8   SEP #$20          ; Narrow A without changing Z.
04:91DE   8   8   BEQ $04:9201      ; A transition to zero selects the same death path.
04:91E0   8   8   LDA $02
04:91E2   8   8   CMP #$04
04:91E4   8   8   BEQ $04:91F1      ; Skip choice while mode four remains active.
04:91E6   8   8   LDA $34
04:91E8   8   8   BNE $04:91F1      ; Only an exhausted cruise budget calls the chooser.
04:91EA   8   8   JSR $9419         ; Select a stroke or a turn.
04:91ED   8   8   LDA #$14
04:91EF   8   8   STA $34           ; Reset to 20 even after the no-draw turn.
04:91F1   8   8   JSL $08D79A       ; Test shot reception.
04:91F5   8   8   BEQ $04:9205      ; A zero result skips the damage branch.
04:91F7   8   8   LDA #$0E
04:91F9   8   8   TRB $11           ; Remove the restored flag bits.
04:91FB   8   8   LDA $27
04:91FD   8   8   AND #$7F
04:91FF   8   8   BNE $04:9205      ; Nonzero masked HP keeps the actor active.
04:9201   8   8   LDA #$04
04:9203   8   8   STA $01           ; Set outer phase four. The death routine runs on a subsequent dispatch if retained.
04:9205   8   8   JSL $08D752       ; Contact service still runs after scheduling death.
04:9209   8   8   JSL $00D859       ; Update the inner activity window.
04:920D   8   8   JSL $00D813       ; Test the larger retention rectangle.
04:9211   8   8   BCC $04:9217      ; Carry clear keeps the slot.
04:9213   8   8   JSL $00DB4B       ; Release the slot and linked row on carry set. This helper leaves X16.
04:9217   8   8   RTS               ; RTS is independent of the differing exit index widths.
```

### 04:921E

Swim integrates the previous velocity before the stroke routine.

```asm
; Source    M   X   Instruction       Interpretation
04:921E   8   8   LDA #$02
04:9220   8   8   STA $02           ; Select continuing swim mode.
04:9222   8   8   STZ $03
04:9224   8   8   STZ $35           ; Initialize stroke setup offset.
04:9226   8   8   LDA #$00
04:9228   8   8   JSL $08C690       ; Start selector zero.
04:922C   8   8   JSL $00D9AF       ; Ordinary swim entry. Integrate before choosing new velocity.
04:9230   8   8   JSL $08CD5E       ; Resolve terrain.
04:9234   8   8   LDX $03
04:9236   8   8   JSR ($928D,X)     ; Dispatch by stroke byte.
04:9239   8   8   LDA #$C0
04:923B   8   8   BIT $11
04:923D   8   8   BVC $04:9242      ; Facing clear retains -64. Facing set negates it.
04:923F   8   8   EOR #$FF
04:9241   8   8   INC A
04:9242   8   8   STA $29
04:9244   8   8   STZ $2A
04:9246   8   8   JSL $08CB5C       ; Query terrain at the far point.
04:924A   8   8   CMP #$0E
04:924C   8   8   BPL $04:9263      ; BPL tests the signed byte result of code minus $0E, accepting $0E through $8D.
04:924E   8   8   LDA #$F0
04:9250   8   8   BIT $11
04:9252   8   8   BVC $04:9257      ; Repeat with distance 16 if the far probe did not block.
04:9254   8   8   EOR #$FF
04:9256   8   8   INC A
04:9257   8   8   STA $29
04:9259   8   8   STZ $2A
04:925B   8   8   JSL $08CB5C       ; Query the near point.
04:925F   8   8   CMP #$0E
04:9261   8   8   BMI $04:926D      ; Two clear probes rearm the latch.
04:9263   8   8   LDA $3B
04:9265   8   8   BNE $04:9270      ; A latched obstacle takes the second-contact path.
04:9267   8   8   LDA #$04
04:9269   8   8   STA $02           ; Request turn mode.
04:926B   8   8   STZ $03           ; Select its first phase.
04:926D   8   8   STZ $3B           ; Zero the latch on clear or first contact.
04:926F   8   8   RTS
```

### 04:9270

Repeated obstacle.

```asm
; Source    M   X   Instruction       Interpretation
04:9270   8   8   LDA #$02
04:9272   8   8   CMP $03
04:9274   8   8   BNE $04:927A      ; Only tracking resets its setup byte here.
04:9276   8   8   STA $03
04:9278   8   8   STZ $35           ; Preserve stroke two but rerun its velocity setup next time.
04:927A   8   8   LDA $2B
04:927C   8   8   BIT #$0C
04:927E   8   8   BEQ $04:928C      ; Without a bit in $0C there is no corner turn.
04:9280   8   8   LDA $2B
04:9282   8   8   BIT #$03
04:9284   8   8   BEQ $04:928C      ; A bit in $03 is required as well.
04:9286   8   8   LDA #$04
04:9288   8   8   STA $02           ; Both groups present select turn mode.
04:928A   8   8   STZ $03           ; Reset the turn phase.
04:928C   8   8   RTS
```

### 04:9299

Dispatch cruise.

```asm
; Source    M   X   Instruction       Interpretation
04:9299   8   8   LDX $35
04:929B   8   8   JMP ($929E,X)     ; Offset zero initializes and two spends the existing budget.
```

### 04:92A2

Cruise rate and countdown.

```asm
; Source    M   X   Instruction       Interpretation
04:92A2   8   8   REP #$10          ; Widen indexes while A stays a byte.
04:92A4   8  16   LDX #$0200
04:92A7   8  16   BIT $11
04:92A9   8  16   BVS $04:92AE      ; Use +512 for right or -512 for left.
04:92AB   8  16   LDX #$FE00
04:92AE   8  16   STX $1A           ; Store horizontal velocity as a word.
04:92B0   8  16   STZ $1C           ; Zero both vertical bytes.
04:92B2   8  16   STZ $1D
04:92B4   8  16   SEP #$10          ; Restore byte indexes.
04:92B6   8   8   LDA #$00
04:92B8   8   8   JSL $08C690       ; Reset animation selector zero.
04:92BC   8   8   LDA #$02
04:92BE   8   8   STA $35           ; Mark initialization complete.
04:92C0   8   8   DEC $34           ; This is the cruise budget decrement. It runs on the setup visit too.
04:92C2   8   8   JSL $08C673       ; Advance the script.
04:92C6   8   8   RTS
```

### 04:92C7

Dispatch tracking.

```asm
; Source    M   X   Instruction       Interpretation
04:92C7   8   8   LDX $35
04:92C9   8   8   JMP ($92CC,X)     ; Offset two goes straight to the saved-row comparison.
```

### 04:92D0

Track the saved row with an exclusive eight-pixel window.

```asm
; Source    M   X   Instruction       Interpretation
04:92D0   8   8   JSR $9474         ; Initialize the selected velocity.
04:92D3   8   8   LDA #$02
04:92D5   8   8   STA $35           ; Select comparison on future visits.
04:92D7   8   8   REP #$20
04:92D9  16   8   LDA $08
04:92DB  16   8   SEC
04:92DC  16   8   SBC $37           ; Subtract the possibly modified word at +$37 from integer Y.
04:92DE  16   8   BPL $04:92E4      ; Negate a negative difference.
04:92E0  16   8   EOR #$FFFF
04:92E3  16   8   INC A
04:92E4  16   8   AND #$FFF8        ; Mask off bits zero through two. Only magnitudes below eight give zero.
04:92E7  16   8   SEP #$20
04:92E9   8   8   BNE $04:92EF      ; Stay in tracking if outside the window.
04:92EB   8   8   STZ $03           ; Reset stroke and setup without changing the last velocity.
04:92ED   8   8   STZ $35
04:92EF   8   8   JSL $08C673       ; Advance the script even on exit.
04:92F3   8   8   RTS
```

### 04:92F4

Dispatch short approach.

```asm
; Source    M   X   Instruction       Interpretation
04:92F4   8   8   LDX $35
04:92F6   8   8   JMP ($92F9,X)     ; Setup or shared timed continuation.
```

### 04:92FD

Start short approach.

```asm
; Source    M   X   Instruction       Interpretation
04:92FD   8   8   JSR $9474         ; Install the selected velocity.
04:9300   8   8   LDA #$06
04:9302   8   8   STA $39           ; Seed six.
04:9304   8   8   LDA #$02
04:9306   8   8   STA $35           ; Set setup offset two before falling through the next dispatch, whose second entry also reaches $9359.
```

### 04:9308

Dispatch coast or continue approach.

```asm
; Source    M   X   Instruction       Interpretation
04:9308   8   8   LDX $35
04:930A   8   8   JMP ($930D,X)     ; The preceding approach setup enters here with X loaded from +$35 equal to two.
```

### 04:9311

Start coast.

```asm
; Source    M   X   Instruction       Interpretation
04:9311   8   8   LDA #$0E
04:9313   8   8   STA $39           ; Set 14 and retain both previous velocity words.
04:9315   8   8   LDA #$02
04:9317   8   8   STA $35           ; Offset two routes the following table to the common decrement.
```

### 04:9319

Dispatch short evasion or continue coast.

```asm
; Source    M   X   Instruction       Interpretation
04:9319   8   8   LDX $35
04:931B   8   8   JMP ($931E,X)     ; Setup reverses the vertical sign. Continuation is common.
```

### 04:9322

Start short evasion.

```asm
; Source    M   X   Instruction       Interpretation
04:9322   8   8   JSR $9474         ; Load the normal directed stroke.
04:9325   8   8   REP #$20
04:9327  16   8   LDA $1C
04:9329  16   8   EOR #$FFFF
04:932C  16   8   INC A
04:932D  16   8   STA $1C           ; Store its negated vertical word.
04:932F  16   8   SEP #$20
04:9331   8   8   LDA #$06
04:9333   8   8   STA $39           ; Seed six.
04:9335   8   8   LDA #$02
04:9337   8   8   STA $35           ; Set offset two before falling into the long evasion dispatcher.
```

### 04:9339

Dispatch long evasion or continue short evasion.

```asm
; Source    M   X   Instruction       Interpretation
04:9339   8   8   LDX $35
04:933B   8   8   JMP ($933E,X)     ; Offset two again selects the common countdown.
```

### 04:9342

Start long evasion and share timed countdown.

```asm
; Source    M   X   Instruction       Interpretation
04:9342   8   8   JSR $9474         ; Load normal directed velocity.
04:9345   8   8   REP #$20
04:9347  16   8   LDA $1C
04:9349  16   8   EOR #$FFFF
04:934C  16   8   INC A
04:934D  16   8   STA $1C           ; Negate its vertical word.
04:934F  16   8   SEP #$20
04:9351   8   8   LDA #$0E
04:9353   8   8   STA $39           ; Seed 14.
04:9355   8   8   LDA #$02
04:9357   8   8   STA $35           ; Mark setup complete.
04:9359   8   8   DEC $39           ; Decrement immediately, including the setup visit of each timed stroke.
04:935B   8   8   BNE $04:9361      ; A nonzero count keeps this stroke.
04:935D   8   8   STZ $03           ; Zero resets the stroke and setup offset.
04:935F   8   8   STZ $35
04:9361   8   8   JSL $08C673       ; Advance the script.
04:9365   8   8   RTS
```

### 04:9366

Dispatch the four turn phases.

```asm
; Source    M   X   Instruction       Interpretation
04:9366   8   8   LDX $03
04:9368   8   8   JMP ($936B,X)     ; The stroke field now indexes turn phases zero through six.
```

### 04:9373

Start a turn and brake on the same visit.

```asm
; Source    M   X   Instruction       Interpretation
04:9373   8   8   REP #$10
04:9375   8  16   LDX #$0200
04:9378   8  16   BIT $11
04:937A   8  16   BVS $04:937F      ; Facing selects the initial sign.
04:937C   8  16   LDX #$FE00
04:937F   8  16   STX $1A           ; Seed horizontal speed of magnitude 512.
04:9381   8  16   STZ $1C           ; Clear both vertical bytes.
04:9383   8  16   STZ $1D
04:9385   8  16   SEP #$10
04:9387   8   8   INC $3B           ; Increment the latch as a wrapping byte.
04:9389   8   8   LDA #$01
04:938B   8   8   JSL $08C690       ; Select the glide script.
04:938F   8   8   LDA #$02
04:9391   8   8   STA $03           ; Select braking.
04:9393   8   8   REP #$21          ; Widen A and clear carry.
04:9395  16   8   LDA $1A
04:9397  16   8   ADC #$0020
04:939A  16   8   BIT $10           ; A word BIT at +$10 reads facing through bit 6 of +$11.
04:939C  16   8   BVC $04:93A2      ; Left keeps the addition of 32. Right subtracts 64 from the intermediate value.
04:939E  16   8   SEC
04:939F  16   8   SBC #$0040
04:93A2  16   8   STA $1A           ; Store the adjusted velocity.
04:93A4  16   8   SEP #$20
04:93A6   8   8   BNE $04:93B2      ; Left uses Z from BIT at $939A. With a zero flags word it pivots at -480. Right uses Z from SBC and brakes to zero.
04:93A8   8   8   LDA #$02
04:93AA   8   8   JSL $08C690       ; Start the pivot.
04:93AE   8   8   LDA #$04
04:93B0   8   8   STA $03           ; Set phase four.
04:93B2   8   8   JSL $00D9AF       ; Move with the new velocity, including on the zero step.
04:93B6   8   8   JSL $08CD5E       ; Resolve terrain.
04:93BA   8   8   JSL $08C673       ; Advance animation.
04:93BE   8   8   RTS
```

### 04:93BF

Stationary pivot.

```asm
; Source    M   X   Instruction       Interpretation
04:93BF   8   8   LDA $0F
04:93C1   8   8   BPL $04:93D3      ; Wait until +$0F bit 7 is set.
04:93C3   8   8   LDA #$40
04:93C5   8   8   EOR $11
04:93C7   8   8   STA $11           ; Toggle facing.
04:93C9   8   8   LDA #$01
04:93CB   8   8   JSL $08C690       ; Restart glide.
04:93CF   8   8   LDA #$06
04:93D1   8   8   STA $03           ; Select acceleration.
04:93D3   8   8   JSL $08C673       ; Advance animation without integrating position.
04:93D7   8   8   RTS
```

### 04:93D8

Accelerate and return to swimming.

```asm
; Source    M   X   Instruction       Interpretation
04:93D8   8   8   REP #$21          ; Clear carry and widen A.
04:93DA  16   8   LDA $1A
04:93DC  16   8   ADC #$0020
04:93DF  16   8   BIT $10
04:93E1  16   8   BVS $04:93E7      ; Right keeps +32. Left adjusts to -32.
04:93E3  16   8   SEC
04:93E4  16   8   SBC #$0040
04:93E7  16   8   STA $1A           ; Store the new velocity.
04:93E9  16   8   CMP #$0200
04:93EC  16   8   BEQ $04:93F3      ; Exact +512 ends the turn.
04:93EE  16   8   CMP #$FE00
04:93F1  16   8   BNE $04:93FB      ; Continue until either signed limit is reached.
04:93F3  16   8   SEP #$20
04:93F5   8   8   LDA #$02
04:93F7   8   8   STA $02           ; Return to swim mode.
04:93F9   8   8   STZ $03           ; Clear the stroke but leave +$35 unchanged.
04:93FB   8   8   SEP #$20          ; Both paths narrow A here. Continuing acceleration arrives with A16 and the completed path with A8.
04:93FD   8   8   JSL $00D9AF       ; Integrate after accelerating.
04:9401   8   8   JSL $08CD5E       ; Resolve terrain.
04:9405   8   8   JSL $08C673       ; Advance the current script.
04:9409   8   8   RTS
```

### 04:940A

Death dispatch.

```asm
; Source    M   X   Instruction       Interpretation
04:940A   8   8   LDA #$03
04:940C   8   8   JSL $08DFF5       ; Use drop row three.
04:9410   8   8   JSL $08E0F0       ; Request the separate death effect.
04:9414   8   8   JSL $00DB4B       ; Release the slot. X is wide on return.
```

### 04:9418

Death return.

```asm
; Source    M   X   Instruction       Interpretation
04:9418   8  16   RTS               ; Return to lifecycle dispatch with indexes wide.
```

### 04:9419

Third choice can bypass randomness.

```asm
; Source    M   X   Instruction       Interpretation
04:9419   8   8   INC $3A           ; Increment the byte choice counter.
04:941B   8   8   LDA $3A
04:941D   8   8   CMP #$03
04:941F   8   8   BNE $04:9443      ; Counts other than three jump directly to the random draw.
04:9421   8   8   REP #$20
04:9423  16   8   LDA $09DD
04:9426  16   8   SEC
04:9427  16   8   SBC $05           ; Subtract body X from player X.
04:9429  16   8   BIT $10
04:942B  16   8   BVC $04:9431      ; Negate for right-facing using the word BIT result.
04:942D  16   8   EOR #$FFFF
04:9430  16   8   INC A
04:9431  16   8   CMP #$0000
04:9434  16   8   SEP #$20
04:9436   8   8   BMI $04:9441      ; Negative normalized difference keeps the existing direction.
04:9438   8   8   STZ $3A           ; Otherwise reset the counter. Equality turns as well.
04:943A   8   8   LDA #$04
04:943C   8   8   STA $02           ; Select turn mode without a random draw.
04:943E   8   8   STZ $03           ; Start at phase zero.
04:9440   8   8   RTS
```

### 04:9441

The negative delta modifies two adjacent fields.

```asm
; Source    M   X   Instruction       Interpretation
04:9441   8   8   STZ $3A           ; Reset the third-choice counter only on the fallthrough from the facing check.
04:9443   8   8   JSL $08CB42       ; Draw one byte.
04:9447   8   8   AND #$0F          ; Use the low nibble as an unscaled index.
04:9449   8   8   TAX
04:944A   8   8   LDA #$FF
04:944C   8   8   STA $36           ; Write $FF into +$36 as a single byte.
04:944E   8   8   REP #$20          ; REP selects 16-bit memory operations through $9460.
04:9450  16   8   LDA $09E0
04:9453  16   8   STA $37           ; Save player Y to +$37 and +$38.
04:9455  16   8   SEC
04:9456  16   8   SBC $08           ; Compute the original player-minus-body difference in A.
04:9458  16   8   BPL $04:9460      ; A nonnegative difference leaves both the sign byte and target intact.
04:945A  16   8   INC $36           ; Word INC covers +$36 and +$37. The low $FF wraps and carries into the low target byte. No carry reaches +$38.
04:945C  16   8   EOR #$FFFF        ; Negate the original A difference, independent of the modified memory.
04:945F  16   8   INC A
04:9460  16   8   CMP #$0038        ; Compare its magnitude to 56 before narrowing.
04:9463  16   8   SEP #$20
04:9465   8   8   BPL $04:946C      ; Use the far row if the word subtraction gives N clear.
04:9467   8   8   LDA $C505,X       ; Otherwise use the near row in DBR $06.
04:946A   8   8   BRA $04:946F      ; Join the selected-stroke store.
```

### 04:946C

Publish the stroke.

```asm
; Source    M   X   Instruction       Interpretation
04:946C   8   8   LDA $C515,X       ; Read the second 16-byte table.
04:946F   8   8   STA $03           ; Store its even byte offset.
04:9471   8   8   STZ $35           ; Reset the setup phase.
04:9473   8   8   RTS
```

### 04:9474

Set the directed vector.

```asm
; Source    M   X   Instruction       Interpretation
04:9474   8   8   REP #$10          ; Only the index registers widen.
04:9476   8  16   LDX #$0100
04:9479   8  16   BIT $11
04:947B   8  16   BVS $04:9480      ; Select +256 if facing right or -256 otherwise.
04:947D   8  16   LDX #$FF00
04:9480   8  16   STX $1A           ; Store horizontal velocity.
04:9482   8  16   LDX #$0200
04:9485   8  16   LDA $36           ; Read +$36 as a byte. The word increment made this zero when the player was above.
04:9487   8  16   BEQ $04:948C      ; Zero keeps +512, which moves up in native coordinates.
04:9489   8  16   LDX #$FE00
04:948C   8  16   STX $1C           ; Write vertical speed and restore byte indexes.
04:948E   8  16   SEP #$10
04:9490   8   8   RTS
```

### 04:9491

Upper probe.

```asm
; Source    M   X   Instruction       Interpretation
04:9491   8   8   STZ $29
04:9493   8   8   LDA #$F0
04:9495   8   8   STA $2A           ; Y offset -16 with zero X offset.
04:9497   8   8   JSL $08CB5C       ; Query the terrain byte.
04:949B   8   8   CMP #$0E
04:949D   8   8   BNE $04:94A7      ; Only $0E checks velocity.
04:949F   8   8   REP #$20
04:94A1  16   8   LDA $1C
04:94A3  16   8   BMI $04:94A7      ; Negative native velocity moves downward and survives.
04:94A5  16   8   STZ $1C           ; Zero rising velocity.
04:94A7  16   8   SEP #$20          ; The nonmatching path enters with byte A. Matching paths enter with word A.
04:94A9   8   8   RTS
```

### 04:94AA

Home limits.

```asm
; Source    M   X   Instruction       Interpretation
04:94AA   8   8   REP #$21
04:94AC  16   8   LDA $3C
04:94AE  16   8   ADC #$0048
04:94B1  16   8   CMP $08
04:94B3  16   8   BMI $04:94BF      ; Beyond home plus 72 clear vertical velocity.
04:94B5  16   8   LDA $3C
04:94B7  16   8   SEC
04:94B8  16   8   SBC #$0048
04:94BB  16   8   CMP $08
04:94BD  16   8   BMI $04:94C1      ; A body below the upper bound in screen coordinates survives the second test. Equality at home minus 72 does not.
04:94BF  16   8   STZ $1C           ; Clear velocity without snapping position.
04:94C1  16   8   SEP #$20
04:94C3   8   8   RTS
```

### 00:FE30

Event $5E veneer.

```asm
; Source    M   X   Instruction       Interpretation
00:FE30   8   8   JSL $2AD0D4       ; Follow the dynamically allocated controller listed in docs/bosses/X2.md.
00:FE34   8   8   RTS
```

### 2A:D0D4

Source of the special timing mode.

```asm
; Source    M   X   Instruction       Interpretation
2A:D0D4   8   8   LDX $01
2A:D0D6   8   8   JSR ($D0DD,X)     ; Dispatch by phase.
2A:D0D9   8   8   JSR $DCC7         ; Call the common tail.
2A:D0DC   8   8   RTL
```

### 2A:D0E3

Initial action selection.

```asm
; Source    M   X   Instruction       Interpretation
2A:D0E3   8   8   LDX $02
2A:D0E5   8   8   JMP ($D0E8,X)     ; Offset four reaches the positive gate write.
```

### 2A:D11C

Enable positive countdown mode.

```asm
; Source    M   X   Instruction       Interpretation
2A:D11C   8   8   LDA #$2E
2A:D11E   8   8   JSL $008457       ; An unrelated request precedes the gate write.
2A:D122   8   8   LDA #$01
2A:D124   8   8   STA $1F72         ; Set $1F72 to one.
```

### 2A:D1C1

Active event $5E action.

```asm
; Source    M   X   Instruction       Interpretation
2A:D1C1   8   8   JSL $08E2E5
2A:D1C5   8   8   LDX $02
2A:D1C7   8   8   JSR ($D1DD,X)     ; Dispatch by +$02 before hit processing.
2A:D1CA   8   8   JSR $DA18
2A:D1CD   8   8   JSR $D939
2A:D1D0   8   8   JSR $DB72
2A:D1D3   8   8   JSR $DD04
2A:D1D6   8   8   JSR $DC56         ; The damage path can change the gate to $FF.
2A:D1D9   8   8   JSR $DCB8
2A:D1DC   8   8   RTS
```

### 2A:D3A4

Alternate two actions.

```asm
; Source    M   X   Instruction       Interpretation
2A:D3A4   8   8   LDX #$0C
2A:D3A6   8   8   LDA $12
2A:D3A8   8   8   INC $12           ; Increment +$12 but test the old value.
2A:D3AA   8   8   AND #$01
2A:D3AC   8   8   BEQ $2A:D3B0      ; Even selects $0C. Odd selects $0A.
2A:D3AE   8   8   LDX #$0A
2A:D3B0   8   8   STX $02           ; Store the action and reset its subphase.
2A:D3B2   8   8   STZ $03
2A:D3B4   8   8   RTS
```

### 2A:D3B5

Action $0A.

```asm
; Source    M   X   Instruction       Interpretation
2A:D3B5   8   8   LDX $03
2A:D3B7   8   8   JMP ($D3BA,X)     ; Offset eight selects the paired projectile requests.
```

### 2A:D429

Attempt two projectile allocations.

```asm
; Source    M   X   Instruction       Interpretation
2A:D429   8   8   JSR $DB83         ; Prepare common coordinates.
2A:D42C   8   8   LDY #$00
2A:D42E   8   8   JSR $DBEA         ; Use angle offset zero.
2A:D431   8   8   LDY #$02
2A:D433   8   8   JSR $DBEA         ; Use angle offset two independently.
2A:D436   8   8   LDA #$1F
2A:D438   8   8   STA $39           ; Set 31 and advance the subphase even if allocation failed.
2A:D43A   8   8   INC $03
2A:D43C   8   8   INC $03
2A:D43E   8   8   RTS
```

### 2A:DBEA

Reserve a projectile.

```asm
; Source    M   X   Instruction       Interpretation
2A:DBEA   8   8   JSL $00DB1C       ; The $1318 pool helper returns X16.
```

### 2A:DBEE

Write projectile $2C.

```asm
; Source    M   X   Instruction       Interpretation
2A:DBEE   8  16   BNE $2A:DC1B      ; Full pool branches to the width-restoring exit.
2A:DBF0   8  16   INC $0000,X       ; Activate the new slot.
2A:DBF3   8  16   LDA #$2C
2A:DBF5   8  16   STA $000A,X       ; Set projectile ID $2C.
2A:DBF8   8  16   REP #$20
2A:DBFA  16  16   LDA $0899
2A:DBFD  16  16   STA $0005,X       ; Copy prepared X.
2A:DC00  16  16   LDA $089B
2A:DC03  16  16   STA $0008,X       ; Copy prepared Y.
2A:DC06  16  16   CLC
2A:DC07  16  16   LDA $DADA,Y       ; Read an angle word at $06:DADA plus zero or two.
2A:DC0A  16  16   ADC $14
2A:DC0C  16  16   AND #$01FF
2A:DC0F  16  16   STA $0033,X       ; Save the angle modulo 512.
2A:DC12  16  16   SEP #$30          ; Restore byte widths.
2A:DC14   8   8   LDA #$2F
2A:DC16   8   8   JSL $00851E
2A:DC1A   8   8   RTS
```

### 2A:DC1B

Allocation miss.

```asm
; Source    M   X   Instruction       Interpretation
2A:DC1B   8  16   SEP #$10          ; Restore byte indexes without writing a projectile.
2A:DC1D   8   8   RTS
```

### 2A:DC56

Capture receiver flags across the response.

```asm
; Source    M   X   Instruction       Interpretation
2A:DC56   8   8   LDA $0895
2A:DC59   8   8   BNE $2A:DCB7      ; Skip while the global gate is set.
2A:DC5B   8   8   JSL $08D752
2A:DC5F   8   8   JSL $08D79A       ; Run shot reception.
2A:DC63   8   8   BEQ $2A:DCB7      ; Skip if no accepted result.
2A:DC65   8   8   PHP               ; Preserve the resulting N flag before the masked health classification.
2A:DC66   8   8   LDA #$05
2A:DC68   8   8   STA $28
2A:DC6A   8   8   LDA #$1E
2A:DC6C   8   8   STA $088F
2A:DC6F   8   8   LDA $27
2A:DC71   8   8   AND #$7F
2A:DC73   8   8   LDX #$00
2A:DC75   8   8   CMP #$35
2A:DC77   8   8   BCS $2A:DC93      ; Compare health thresholds to form a response index.
2A:DC79   8   8   INX
2A:DC7A   8   8   CMP #$2D
2A:DC7C   8   8   BCS $2A:DC93
2A:DC7E   8   8   INX
2A:DC7F   8   8   CMP #$21
2A:DC81   8   8   BCS $2A:DC93
2A:DC83   8   8   INX
2A:DC84   8   8   CMP #$19
2A:DC86   8   8   BCS $2A:DC93
2A:DC88   8   8   INX
2A:DC89   8   8   CMP #$11
2A:DC8B   8   8   BCS $2A:DC93
2A:DC8D   8   8   INX
2A:DC8E   8   8   CMP #$09
2A:DC90   8   8   BCS $2A:DC93
2A:DC92   8   8   INX
2A:DC93   8   8   TXA               ; Submit the index to the response helper.
2A:DC94   8   8   JSR $DD14
2A:DC97   8   8   LDA #$08
2A:DC99   8   8   STA $0891
2A:DC9C   8   8   LDA #$21
2A:DC9E   8   8   JSL $00851E
2A:DCA2   8   8   PLP               ; Restore the saved flags and byte widths.
```

### 2A:DCA3

Switch the timing mode after a negative result.

```asm
; Source    M   X   Instruction       Interpretation
2A:DCA3   8   8   BPL $2A:DCB7      ; Nonnegative restored result bypasses the mode change.
2A:DCA5   8   8   LDA #$04
2A:DCA7   8   8   STA $01           ; Select lifecycle phase four.
2A:DCA9   8   8   STZ $02
2A:DCAB   8   8   STZ $03
2A:DCAD   8   8   LDA #$01
2A:DCAF   8   8   STA $1F1D         ; Set the separate global byte.
2A:DCB2   8   8   LDA #$FF
2A:DCB4   8   8   STA $1F72         ; $FF makes the next active Fishern timing check select death.
2A:DCB7   8   8   RTS
```

### 00:D1BA

Projectile ID dispatch.

```asm
; Source    M   X   Instruction       Interpretation
00:D1BA   8   8   LDA $0A
00:D1BC   8   8   ASL A             ; Double the projectile ID in byte mode.
00:D1BD   8   8   TAX
00:D1BE   8   8   JMP ($FA37,X)     ; ID $2C selects the word at $00:FA8F.
```

### 00:FB74

Projectile $2C veneer.

```asm
; Source    M   X   Instruction       Interpretation
00:FB74   8   8   JSL $29CED2       ; Invoke the controller which may create a Fishern.
00:FB78   8   8   RTS
```

### 29:CED2

Projectile lifecycle.

```asm
; Source    M   X   Instruction       Interpretation
29:CED2   8   8   LDX $01
29:CED4   8   8   JSR ($CED8,X)     ; Setup or active by offset zero or two.
29:CED7   8   8   RTL
```

### 29:CEDC

Seed projectile state.

```asm
; Source    M   X   Instruction       Interpretation
29:CEDC   8   8   LDA #$23
29:CEDE   8   8   STA $11
29:CEE0   8   8   LDA #$00
29:CEE2   8   8   STA $12
29:CEE4   8   8   LDA $7F829E
29:CEE8   8   8   STA $18
29:CEEA   8   8   LDA #$9E
29:CEEC   8   8   STA $10
29:CEEE   8   8   LDA #$01
29:CEF0   8   8   STA $27           ; Set health to one.
29:CEF2   8   8   LDA #$04
29:CEF4   8   8   STA $26           ; Set contact value four.
29:CEF6   8   8   LDA #$9A
29:CEF8   8   8   STA $16
29:CEFA   8   8   LDA #$00
29:CEFC   8   8   JSL $08C690       ; Start the selected script.
29:CF00   8   8   LDA #$F9
29:CF02   8   8   STA $20
29:CF04   8   8   LDA #$E1
29:CF06   8   8   STA $21
29:CF08   8   8   LDA #$32
29:CF0A   8   8   STA $35           ; Store 50 as the first countdown.
29:CF0C   8   8   INC $01           ; Advance lifecycle by two.
29:CF0E   8   8   INC $01
29:CF10   8   8   STZ $02           ; Clear action offset.
29:CF12   8   8   RTS
```

### 29:CF13

Active projectile.

```asm
; Source    M   X   Instruction       Interpretation
29:CF13   8   8   LDX $02
29:CF15   8   8   JSR ($CF21,X)     ; Dispatch travel or conversion wait.
29:CF18   8   8   JSL $00D859       ; On normal return run the display service.
29:CF1C   8   8   JSL $08D752       ; Run contact checks.
29:CF20   8   8   RTS
```

### 29:CF25

Travel until a clamp or timer expiry.

```asm
; Source    M   X   Instruction       Interpretation
29:CF25   8   8   REP #$20
29:CF27  16   8   LDA $33
29:CF29  16   8   STA $7F80         ; Use the angle saved by the spawner.
29:CF2C  16   8   LDA #$0300
29:CF2F  16   8   STA $7F83
29:CF32  16   8   SEP #$20
29:CF34   8   8   JSL $08C673
29:CF38   8   8   JSL $2AD9DF       ; Run movement.
29:CF3C   8   8   JSR $CFA9         ; Clamp coordinates and check the change count.
29:CF3F   8   8   BNE $29:CF45      ; A clamp bypasses the 50-count decrement.
29:CF41   8   8   DEC $35
29:CF43   8   8   BNE $29:CF4D      ; Continue until expiry otherwise.
29:CF45   8   8   LDA #$0F
29:CF47   8   8   STA $35           ; Seed 15 visits before conversion.
29:CF49   8   8   INC $02           ; Advance the action offset twice.
29:CF4B   8   8   INC $02
29:CF4D   8   8   RTS
```

### 29:CFA9

Lower X boundary.

```asm
; Source    M   X   Instruction       Interpretation
29:CFA9   8   8   REP #$20
29:CFAB  16   8   LDX #$00
29:CFAD  16   8   LDA #$0E20
29:CFB0  16   8   CMP $05
29:CFB2  16   8   BCC $29:CFB9      ; Only X strictly greater than $0E20 skips this bound.
29:CFB4  16   8   STA $05           ; Equality also stores and counts a clamp.
29:CFB6  16   8   INX
29:CFB7  16   8   BRA $29:CFC3      ; Continue at the Y check.
```

### 29:CFB9

Upper X and lower Y boundaries.

```asm
; Source    M   X   Instruction       Interpretation
29:CFB9  16   8   LDA #$0EE0
29:CFBC  16   8   CMP $05
29:CFBE  16   8   BCS $29:CFC3      ; Values through $0EE0 pass the upper check.
29:CFC0  16   8   STA $05           ; Clamp larger X.
29:CFC2  16   8   INX
29:CFC3  16   8   LDA #$0D20
29:CFC6  16   8   CMP $08
29:CFC8  16   8   BCC $29:CFCF      ; Values above $0D20 skip the lower Y bound.
29:CFCA  16   8   STA $08           ; Clamp Y and count equality too.
29:CFCC  16   8   INX
29:CFCD  16   8   BRA $29:CFD9
```

### 29:CFCF

Upper Y boundary and return.

```asm
; Source    M   X   Instruction       Interpretation
29:CFCF  16   8   LDA #$0DB8
29:CFD2  16   8   CMP $08
29:CFD4  16   8   BCS $29:CFD9      ; Values through $0DB8 pass.
29:CFD6  16   8   STA $08           ; Clamp larger Y.
29:CFD8  16   8   INX
29:CFD9  16   8   SEP #$20
29:CFDB   8   8   TXA               ; Return the count in byte A. Zero means no bound matched.
29:CFDC   8   8   RTS
```

### 29:CF4E

Convert or retire on the fifteenth visit.

```asm
; Source    M   X   Instruction       Interpretation
29:CF4E   8   8   DEC $35
29:CF50   8   8   BNE $29:CF63      ; With time left branch to the local RTS.
29:CF52   8   8   JSL $08CB42       ; Draw before testing player HP and pool availability.
29:CF56   8   8   AND #$03          ; Select one of four records.
29:CF58   8   8   JSR $CF64         ; Try the conversion.
29:CF5B   8   8   PLA               ; Four byte pulls discard both nested near-call return addresses.
29:CF5C   8   8   PLA
29:CF5D   8   8   PLA
29:CF5E   8   8   PLA
29:CF5F   8   8   JML $00DB67       ; Tail-call slot retirement even if conversion failed.
```

### 29:CF63

Continue the wait.

```asm
; Source    M   X   Instruction       Interpretation
29:CF63   8   8   RTS               ; Return normally while the countdown remains nonzero.
```

### 29:CF64

Gate conversion by player health.

```asm
; Source    M   X   Instruction       Interpretation
29:CF64   8   8   PHA               ; Save the selected row.
29:CF65   8   8   LDA $09FF
29:CF68   8   8   AND #$7F
29:CF6A   8   8   BEQ $29:CFA5      ; Skip allocation if the low seven player HP bits are zero.
29:CF6C   8   8   JSL $00DAE5       ; Allocate a body from the $0D18 pool with word X returned.
```

### 29:CF70

Choose the new body and set its countdown.

```asm
; Source    M   X   Instruction       Interpretation
29:CF70   8  16   BNE $29:CFA5      ; Full pool skips every slot write.
29:CF72   8  16   LDA #$00
29:CF74   8  16   XBA               ; Clear hidden accumulator high before restoring the byte draw.
29:CF75   8  16   PLA
29:CF76   8  16   ASL A
29:CF77   8  16   ASL A
29:CF78   8  16   TAY               ; Y equals four times the row number.
29:CF79   8  16   INC $0000,X       ; Activate the body slot.
29:CF7C   8  16   LDA $E1FE,Y       ; Row two at $06:E206 selects ID $19.
29:CF7F   8  16   STA $000A,X
29:CF82   8  16   LDA $09DD
29:CF85   8  16   CMP $05
29:CF87   8  16   BCC $29:CF8A      ; Compare low X bytes unsigned to choose a parameter. Both candidates are zero for $19.
29:CF89   8  16   INY
29:CF8A   8  16   LDA $E1FF,Y
29:CF8D   8  16   STA $000B,X       ; Store the subtype.
29:CF90   8  16   REP #$20
29:CF92  16  16   LDA $05
29:CF94  16  16   STA $0005,X       ; Copy the source integer X.
29:CF97  16  16   LDA $08
29:CF99  16  16   STA $0008,X       ; Copy the source integer Y.
29:CF9C  16  16   LDA #$017A
29:CF9F  16  16   STA $0031,X       ; Seed +$31 as a word with $017A, or 378.
29:CFA2  16  16   SEP #$30          ; Return to byte widths.
29:CFA4   8   8   RTS
```

### 29:CFA5

Conversion failure return.

```asm
; Source    M   X   Instruction       Interpretation
29:CFA5   8  16   PLA               ; Discard the saved draw. The zero-HP edge arrives with X8 and pool exhaustion with X16.
29:CFA6   8  16   SEP #$30          ; Normalize both widths.
29:CFA8   8   8   RTS
```

### 00:DB67

Free the former projectile.

```asm
; Source    M   X   Instruction       Interpretation
00:DB67   8   8   REP #$20
00:DB69  16   8   STZ $00           ; Clear its header and action words.
00:DB6B  16   8   STZ $02
00:DB6D  16   8   STZ $0E           ; Clear flags.
00:DB6F  16   8   STZ $2C           ; Clear the additional word at +$2C.
00:DB71  16   8   SEP #$20          ; Return with byte A.
00:DB73   8   8   RTL
```

### 00:DB1C

Projectile allocation.

```asm
; Source    M   X   Instruction       Interpretation
00:DB1C   8   8   REP #$30
00:DB1E  16  16   LDX #$1318        ; Begin at $1318.
00:DB21  16  16   LDA $0000,X
00:DB24  16  16   BEQ $00:DAFF      ; An empty word selects the success exit.
00:DB26  16  16   TXA
00:DB27  16  16   CLC
00:DB28  16  16   ADC #$0040        ; Stride $40.
00:DB2B  16  16   TAX
00:DB2C  16  16   CPX #$1518
00:DB2F  16  16   BCC $00:DB21      ; Eight slots before $1518.
00:DB31  16  16   SEP #$20
00:DB33   8  16   LDA #$01          ; Return one on exhaustion.
00:DB35   8  16   RTL
```

### 00:DAE5

Body allocation.

```asm
; Source    M   X   Instruction       Interpretation
00:DAE5   8   8   REP #$30
00:DAE7  16  16   LDX #$0D18        ; Begin at $0D18.
00:DAEA  16  16   LDA $0000,X
00:DAED  16  16   BEQ $00:DAFF      ; An empty word selects success.
00:DAEF  16  16   TXA
00:DAF0  16  16   CLC
00:DAF1  16  16   ADC #$0040        ; Stride $40.
00:DAF4  16  16   TAX
00:DAF5  16  16   CPX #$10D8
00:DAF8  16  16   BCC $00:DAEA      ; Fifteen slots before $10D8.
00:DAFA  16  16   SEP #$20
00:DAFC   8  16   LDA #$01          ; Return one on exhaustion.
00:DAFE   8  16   RTL
```

### 00:DAFF

Shared allocation success.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; SEP sets Z and narrows A, keeping X16.
00:DB01   8  16   RTL
```

### 00:D859

Inner activity window.

```asm
; Source    M   X   Instruction       Interpretation
00:D859   8   8   REP #$20
00:D85B  16   8   SEC
00:D85C  16   8   LDA $05
00:D85E  16   8   SBC $1E5D
00:D861  16   8   CLC
00:D862  16   8   ADC #$0020
00:D865  16   8   CMP #$0140
00:D868  16   8   BCS $00:D879      ; Clear activity outside horizontal offsets -32 through 287.
00:D86A  16   8   SEC
00:D86B  16   8   LDA $08
00:D86D  16   8   SBC $1E60
00:D870  16   8   CLC
00:D871  16   8   ADC #$0010
00:D874  16   8   CMP #$0100
00:D877  16   8   BCC $00:D87E      ; Vertical offsets -16 through 239 select the active path.
00:D879  16   8   SEP #$20
00:D87B   8   8   STZ $0E           ; Otherwise clear +$0E.
00:D87D   8   8   RTL
```

### 00:D87E

Active queue selection.

```asm
; Source    M   X   Instruction       Interpretation
00:D87E  16   8   SEP #$20
00:D880   8   8   LDA #$81
00:D882   8   8   STA $0E           ; Set +$0E to $81.
00:D884   8   8   SEP #$30
00:D886   8   8   LDX $12
00:D888   8   8   BPL $00:D88C      ; Negative queue selectors map to $0A.
00:D88A   8   8   LDX #$0A
00:D88C   8   8   JMP ($D88F,X)     ; The Fishern default of four selects $00:D8DA.
```

### 00:D8DA

Queue offset four.

```asm
; Source    M   X   Instruction       Interpretation
00:D8DA   8   8   LDA $00EB
00:D8DD   8   8   CMP #$20
00:D8DF   8   8   BCS $00:D8EE      ; At 32 entries skip the append.
00:D8E1   8   8   ASL A
00:D8E2   8   8   TAX
00:D8E3   8   8   REP #$20
00:D8E5  16   8   TDC               ; Use the current slot direct page as a pointer.
00:D8E6  16   8   STA $07C0,X       ; Store a word in the array indexed by doubled count.
00:D8E9  16   8   SEP #$20
00:D8EB   8   8   INC $00EB         ; Increment the byte count.
00:D8EE   8   8   RTL
```

### 00:D813

Outer retention window.

```asm
; Source    M   X   Instruction       Interpretation
00:D813   8   8   REP #$20
00:D815  16   8   SEC
00:D816  16   8   LDA $05
00:D818  16   8   SBC $1E5D
00:D81B  16   8   CLC
00:D81C  16   8   ADC #$0040
00:D81F  16   8   CMP #$0180
00:D822  16   8   BCS $00:D831      ; Unsigned biased X rejects offsets outside -64 through 319.
00:D824  16   8   SEC
00:D825  16   8   LDA $08
00:D827  16   8   SBC $1E60
00:D82A  16   8   CLC
00:D82B  16   8   ADC #$0040
00:D82E  16   8   CMP #$0160        ; Biased Y rejects offsets outside -64 through 287.
00:D831  16   8   SEP #$20          ; Narrow A without changing the rejection carry.
00:D833   8   8   RTL
```

### 00:DB4B

Retire a linked slot.

```asm
; Source    M   X   Instruction       Interpretation
00:DB4B   8   8   SEP #$20
00:DB4D   8   8   REP #$10
00:DB4F   8  16   LDX $0C           ; Read the actor row link with word X.
00:DB51   8  16   BEQ $00:DB5C      ; A zero link bypasses the row write.
00:DB53   8  16   PHB
00:DB54   8  16   LDA #$7E
00:DB56   8  16   PHA
00:DB57   8  16   PLB
00:DB58   8  16   STZ $0000,X       ; Clear the status byte at $7E:X.
00:DB5B   8  16   PLB
00:DB5C   8  16   REP #$20
00:DB5E  16  16   STZ $00           ; Clear the header, mode and activity words.
00:DB60  16  16   STZ $02
00:DB62  16  16   STZ $0E
00:DB64  16  16   SEP #$20          ; Restore byte A but leave X wide.
00:DB66   8  16   RTL
```

### 08:DFF5

Drop choice for row three.

```asm
; Source    M   X   Instruction       Interpretation
08:DFF5   8   8   ASL A
08:DFF6   8   8   ASL A
08:DFF7   8   8   ASL A
08:DFF8   8   8   DEC A
08:DFF9   8   8   TAX               ; X begins at 23 for A equal to three.
08:DFFA   8   8   JSL $08CB42       ; Draw a byte.
08:DFFE   8   8   INX               ; Preincrement to index 24 at the first test.
08:DFFF   8   8   SEC
08:E000   8   8   SBC $B096,X       ; Subtract successive byte weights at $06:B0AE onward.
08:E003   8   8   BCS $08:DFFE      ; Continue while the subtraction has no borrow.
08:E005   8   8   TXA
08:E006   8   8   AND #$07          ; Keep the selected column within the row.
08:E008   8   8   ASL A
08:E009   8   8   TAX
08:E00A   8   8   JMP ($E00D,X)     ; Dispatch the first weight that caused a borrow.
```

### 08:E035

No drop.

```asm
; Source    M   X   Instruction       Interpretation
08:E035   8   8   RTL               ; Draws 0 through 219 return immediately.
```

### 08:E01D

Subtype zero.

```asm
; Source    M   X   Instruction       Interpretation
08:E01D   8   8   LDA #$00          ; Draws 244 through 255 select zero.
08:E01F   8   8   BRA $08:E023      ; Join the allocation path.
```

### 08:E021

Subtype one and allocation.

```asm
; Source    M   X   Instruction       Interpretation
08:E021   8   8   LDA #$01          ; Draws 220 through 243 select one.
08:E023   8   8   JMP $DFCB         ; Allocate after choosing the subtype.
```

### 08:DFCB

Optional item creation.

```asm
; Source    M   X   Instruction       Interpretation
08:DFCB   8   8   REP #$10
08:DFCD   8  16   STA $0000         ; Save the selected parameter.
08:DFD0   8  16   JSL $00DA7D       ; Request a type zero slot.
08:DFD4   8  16   BNE $08:DFF2      ; Exhaustion bypasses the item writes.
08:DFD6   8  16   INC $0000,X
08:DFD9   8  16   LDA #$01
08:DFDB   8  16   STA $000A,X       ; Set ID one.
08:DFDE   8  16   LDA $0000
08:DFE1   8  16   STA $000B,X       ; Copy the parameter.
08:DFE4   8  16   REP #$20
08:DFE6  16  16   LDA $05
08:DFE8  16  16   STA $0005,X       ; Copy integer X.
08:DFEB  16  16   LDA $08
08:DFED  16  16   STA $0008,X       ; Copy integer Y.
08:DFF0  16  16   SEP #$20
08:DFF2   8  16   SEP #$10          ; Restore byte indexes.
08:DFF4   8   8   RTL
```

### 00:DA7D

Item pool.

```asm
; Source    M   X   Instruction       Interpretation
00:DA7D   8  16   REP #$30
00:DA7F  16  16   LDX #$1518        ; First slot at $1518.
00:DA82  16  16   LDA $0000,X
00:DA85  16  16   BEQ $00:DAFF      ; Zero header admits the request.
00:DA87  16  16   TXA
00:DA88  16  16   CLC
00:DA89  16  16   ADC #$0030        ; Stride $30.
00:DA8C  16  16   TAX
00:DA8D  16  16   CPX #$1818
00:DA90  16  16   BCC $00:DA82      ; Sixteen slots before $1818.
00:DA92  16  16   SEP #$20
00:DA94   8  16   LDA #$01
00:DA96   8  16   RTL
```

## Sources

- `docs/enemies/native/review/X2-Fishern.md`
- `XSharp.Enemies.X2/Enemies/Functional/Fishern.cs`
- `XSharp.Enemies.X2/Enemies/Functional/FishernMotion.cs`
- `XSharp.Tests/X2FishernReviewTests.cs`
- `tools/parity/test_x2_fishern_reef.py`
- `docs/parity/native-code/x2/fishern-reef.csv`
- `docs/bosses/X2.md`
- `docs/parity/native-code/x2/x2-proximity.md`
- `docs/parity/native-code/x2/x2-wheel-gator.md`
- `XSharp.LevelSandbox/Assets/Levels/X2/03.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X2/10.xlevel`

## Open questions

- The B453 CPU trace covers placed fish in stage $03. The $5E attack path can attempt the conversion. The exact scheduling, successful allocations, collision responses, state of recycled slots and duration of $1F72 in a fight are unmeasured. No retained parent pointer was identified in the conversion writes.
- FishernMotion.Choose saves the unchanged target Y. Its tests cover the positive 7 and 8 boundary. Compare offsets -7, -8 and -9 with a zero roll, no terrain and in-range home Y. For -8 the next visit after first tracking should spend cruise budget 20 to 19 natively versus 20 in the managed code. Also check target Y $02FF above fish Y $0307. The word increment leaves target $0200. The measured absolute delta for table selection is still eight.
- The two reviewed Fishern C# files contain no equivalent of the +$31 countdown or the $1F72 gate. The broader host, dynamic producer coverage, detailed death effects and shot damage resolution were not executed. The default placement list does not establish which actors are admitted on a particular camera path.
