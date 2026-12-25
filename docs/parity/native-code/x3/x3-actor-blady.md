# X3 — Blady blade latch, dust ownership and bomb capture

USA X3 SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. Native stage 03 rows 49, 53 and 54 place type 3 ID $03 at (3184,2384), (3600,2128) and (3776,2128). These are placements, not proof of live admission. The controller separates a surviving hit (+$36) from the blade latch (+$35). A subsequent rolling pass must reach $07:8675 to arm even the airborne case. A wall or timeout can bypass that step. The optional fragment pair depends only on +$35. The dust child tests the parent's mode bit 1, not the parent's ID. Receiver $06 response $86 links the bomb and body in both directions. For player selection $04, the carrier's bit 6 determines the width of the position copy. The instruction at $02:DE63 starts the linked test. $02:DE62 is the preceding branch operand.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Blady D = $0D18 + $40*n, n=0..14 | +$00 | 1 | Nonzero admits the body to the regular pass. | `00:DCC8`, `00:DCCA` |
| Blady D = $0D18 + $40*n, n=0..14 | +$01 | 1 | Even mode byte. Offsets 0, 2, 4, 6, 8 and 10 select setup, active, defeat, field, resume and linked or stunned handling. | `07:8580`, `07:85F5`, `07:862C`, `07:8637`, `07:8666`, `04:D022`, `02:DE9E` |
| Blady D = $0D18 + $40*n, n=0..14 | +$02 | 1 | Active substate zero rolls and two deploys. In defeat, nonzero skips effects. The link fallback can reuse this byte. | `07:8602`, `07:862E`, `07:868F`, `07:86B7`, `07:86DE`, `02:DE7A` |
| Blady D = $0D18 + $40*n, n=0..14 | +$05 | 2 | Integer X following fractional +$04. Both carrier transfers preserve that fraction on their word paths. | `00:DD12`, `01:9785`, `02:DE81` |
| Blady D = $0D18 + $40*n, n=0..14 | +$08 | 2 | Integer Y following fractional +$07. Screen Y increases downward. | `00:DD16`, `07:86A8`, `01:978A`, `02:DE86` |
| Blady D = $0D18 + $40*n, n=0..14 | +$0A | 1 | Enemy ID $03. The dispatch index is twice this byte. | `00:DD20`, `00:DD22` |
| Blady D = $0D18 + $40*n, n=0..14 | +$0E | 1 | Submission $81 survives queue saturation. The dispatcher clears bit 7 before a new update, leaving one for a previously accepted body. | `00:DD1E`, `07:8626`, `02:D658`, `02:D65F` |
| Blady D = $0D18 + $40*n, n=0..14 | +$0F | 1 | Opening marker. Bit 7 ends deployment, otherwise bit 5 raises integer Y by one. | `07:869E`, `07:86A2` |
| Blady D = $0D18 + $40*n, n=0..14 | +$10 | 1 | Saved initial flags. Bit 6 selects a positive target speed. | `07:85B4`, `07:85FE`, `07:86C3` |
| Blady D = $0D18 + $40*n, n=0..14 | +$12 | 1 | Queue selector, byte offset six into the draw table. | `07:8598`, `02:D663` |
| Blady D = $0D18 + $40*n, n=0..14 | +$1A | 2 | Signed horizontal velocity in 1/256 pixel per movement update. Zeroed on blade completion. | `07:85CD`, `07:86D2`, `07:8751`, `07:8766` |
| Blady D = $0D18 + $40*n, n=0..14 | +$1C | 2 | Signed vertical velocity in 1/256 pixel per movement update, positive upward. | `07:85D1`, `07:866F`, `07:8671` |
| Blady D = $0D18 + $40*n, n=0..14 | +$1E | 1 | Downward change in vertical velocity per movement visit. Floor clears it, air installs $40. | `07:85A2`, `07:8660`, `07:866D` |
| Blady D = $0D18 + $40*n, n=0..14 | +$20 | 2 | DB=$06 descriptor pointer. $BC9E and $BCA8 are ten bytes apart. Damage radii at bytes 2 and 3 are 13/13 and 21/22. Terrain radii at 7 and 8 are 13/13 and 22/22. Byte 9 gives inset 6 or 8. | `07:85C8`, `07:86D7`, `07:864C` |
| Blady D = $0D18 + $40*n, n=0..14 | +$26 | 1 | Contact value two. | `07:85A0` |
| Blady D = $0D18 + $40*n, n=0..14 | +$27 | 1 | Health starts at 16 after the class override. The shared service also uses high flag bits. | `07:859C` |
| Blady D = $0D18 + $40*n, n=0..14 | +$28 | 1 | Receiver six from the fifth byte of the five-byte actor record. | `07:8592`, `04:CEEC` |
| Blady D = $0D18 + $40*n, n=0..14 | +$2F | 1 | Nonzero in flight. Delays blade deployment and prevents sampling a fresh puff. | `07:865C`, `07:8673`, `07:8689`, `01:F2D1` |
| Blady D = $0D18 + $40*n, n=0..14 | +$33 | 2 | Mode-dependent storage. A sign-tested byte in field mode, or the little-endian weapon address in the bomb path. | `07:85E6`, `04:D028`, `02:DE63`, `02:DE69` |
| Blady D = $0D18 + $40*n, n=0..14 | +$35 | 1 | Bit 0 arms the blades. Bit 7 records completion. Any nonzero value permits two extra fragment requests. | `07:85A6`, `07:8675`, `07:8687`, `07:86B2`, `07:8721` |
| Blady D = $0D18 + $40*n, n=0..14 | +$36 | 1 | Last surviving hit with bit 7 set. Only $80 can newly arm the blades. | `07:85AA`, `07:8618`, `07:867D`, `07:86B9` |
| Blady D = $0D18 + $40*n, n=0..14 | +$37 | 1 | Weapon-defeat marker. Enables the later global column read. | `07:85A8`, `07:8633`, `07:866A`, `07:86E9` |
| Blady D = $0D18 + $40*n, n=0..14 | +$38 | 2 | Unsigned movement visits left, initially 480. No decrement during opening. | `07:85C3`, `07:870E`, `07:8712` |
| Blady D = $0D18 + $40*n, n=0..14 | +$3C | 2 | Signed target velocity. Absolute value grows from $0100 to $0200 on deployment. | `07:85CF`, `07:86D0`, `07:8753` |
| Dust record $1818 + $20*n, n=0..39 | +$01 | 1 | Byte offset 0 waits, 2 plays and 4 exits. End markers reset to zero. | `07:879A`, `01:F2BB`, `01:F2E9`, `01:F313` |
| Dust record $1818 + $20*n, n=0..39 | +$1A | 2 | Raw body address used for both ownership checks. The helper tests mode bit 1 rather than exact state or identity. | `07:877C`, `01:F2C8`, `01:F2FC` |
| Weapon record $10D8 + $40*n, n=0..8 | +$00 | 1 | Active-byte bit 6 permits the full-width coordinate transfer. | `01:976B`, `02:DE6B`, `02:DE71` |
| Weapon record $10D8 + $40*n, n=0..8 | +$01 | 1 | Mode six starts the linked response. The wrapper then resets it for the new ID. | `04:D014`, `01:96EA`, `01:976D` |
| Weapon record $10D8 + $40*n, n=0..8 | +$02 | 1 | Link marker $FF, consumed by wrap initialization. | `04:D019`, `01:9761`, `01:976F` |
| Weapon record $10D8 + $40*n, n=0..8 | +$03 | 1 | Masked response offset six for Blady. | `04:D01D` |
| Weapon record $10D8 + $40*n, n=0..8 | +$0A | 1 | Contact column eight before wrapping. The link changes it to $1E. | `04:CEE3`, `01:9767` |
| Weapon record $10D8 + $40*n, n=0..8 | +$38 | 2 | Back-reference to the captured body. | `04:D02B`, `01:9783` |
| Low WRAM ($7E:0000) | +$1F2F | 1 | Global weapon column. In the reviewed $06:BC26 indices $00 through $21, offsets $0D, $16 and $21 select row seven. Offsets $07 and $10 select row eight. All remaining entries select two. | `04:CF03`, `07:8613`, `07:86ED` |
| Low WRAM ($7E:0000) | +$00EC | 1 | Draw list size in entries, limited to 32 words beginning at $0800. | `02:D6CE`, `02:D6DF` |
| Low WRAM ($7E:0000) | +$0A0B | 1 | Current player weapon selection. Value four enables the carrier follow path. | `02:DE07`, `02:DE10` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:FA35` | `16 FB` | `00` | `00:FB16` | `00:DD24` | Actor $03 at $FA2F + 2*3. |
| `07:8586` | `92 85` | `07` | `07:8592` | `07:8582` | Mode zero initializes Blady. |
| `07:8588` | `FE 85` | `07` | `07:85FE` | `07:8582` | Mode two runs active motion. |
| `07:858A` | `DC 86` | `07` | `07:86DC` | `07:8582` | Mode four performs effects or release. |
| `07:858C` | `E6 85` | `07` | `07:85E6` | `07:8582` | Mode six tests the field delay. |
| `07:858E` | `F3 85` | `07` | `07:85F3` | `07:8582` | Mode eight restores active motion. |
| `07:8590` | `F9 85` | `07` | `07:85F9` | `07:8582` | Offset $0A enters the common status handler. |
| `07:863C` | `40 86` | `07` | `07:8640` | `07:8604` | Substate zero rolls. |
| `07:863E` | `9E 86` | `07` | `07:869E` | `07:8604` | Substate two reads opening markers. |
| `00:F529` | `B4 F5` | `00` | `00:F5B4` | `00:DB1B` | Helper ID one in the $F527 table. |
| `01:F2C0` | `C6 F2` | `01` | `01:F2C6` | `01:F2BD` | Dust state zero samples the body. |
| `01:F2C2` | `F4 F2` | `01` | `01:F2F4` | `01:F2BD` | Dust state two plays at the sampled position. |
| `01:F2C4` | `16 F3` | `01` | `01:F316` | `01:F2BD` | Dust state four bypasses placement rearming. |
| `02:D672` | `CE D6` | `02` | `02:D6CE` | `02:D669` | Body queue at offset six. |
| `04:CFEA` | `0E D0` | `04` | `04:D00E` | `04:CF19` | Masked response $86 selects the word at $CFE4+6. |
| `01:96F5` | `61 97` | `01` | `01:9761` | `01:96EC` | Weapon mode six enters wrapping. |
| `01:96F7` | `61 97` | `01` | `01:9761` | `01:96EC` | Weapon mode eight aliases the same branch. |
| `00:DCCD` | `10 DD` | `00` | `00:DD10` | `00:DCCC` | Call the position-saving dispatcher. |
| `00:FB17` | `80 85 07` | encoded | `07:8580` | `00:FB16` | Enter bank $07 with D at the body. |
| `07:8593` | `5C E1 02` | encoded | `02:E15C` | `07:8592` | $02:E15C selects mode $02. With DB=$06, $E28E+5*(ID-1) resolves to $E298. The record gives assembly $1C, contact 2, HP 9 and receiver 6. |
| `07:85AF` | `3F E1 02` | encoded | `02:E13F` | `07:85AE` | $02:E13F uses the sign of player X minus body X. Equality sets facing bit 6. |
| `07:85BB` | `67 B9 04` | encoded | `04:B967` | `07:85BA` | Select rolling script one. |
| `07:85EF` | `3F DB 02` | encoded | `02:DB3F` | `07:85EE` | Hand off to the shared effect dispatcher. |
| `07:85FA` | `F6 DD 02` | encoded | `02:DDF6` | `07:85F9` | The common service also handles selection $04 and its carrier pointer. |
| `07:8608` | `4A B9 04` | encoded | `04:B94A` | `07:8607` | Advance even after a movement exit request. |
| `07:860C` | `74 CB 04` | encoded | `04:CB74` | `07:860B` | Scan the previous submission at the updated position. |
| `07:861F` | `31 CB 04` | encoded | `04:CB31` | `07:861E` | Check player contact before the new window test. |
| `07:8623` | `36 D6 02` | encoded | `02:D636` | `07:8622` | Register this position for the current pass. |
| `07:8641` | `4F 87` | `07` | `07:874F` | `07:8640` | Approach the target by a signed step. |
| `07:8644` | `F8 D6 02` | encoded | `02:D6F8` | `07:8643` | Integrate 16.8 coordinates after applying vertical acceleration. |
| `07:8648` | `0C 87` | `07` | `07:870C` | `07:8647` | Decrement the word timer after integration. |
| `07:864D` | `F7 C0 04` | encoded | `04:C0F7` | `07:864C` | Probe using the descriptor at +$20. |
| `07:8694` | `2B 80 01` | encoded | `01:802B` | `07:8693` | Send the deployment command. |
| `07:869A` | `67 B9 04` | encoded | `04:B967` | `07:8699` | Initialize script two. The active caller advances it on this same pass. |
| `07:86B5` | `70 87` | `07` | `07:8770` | `07:86B4` | Try the dust allocation once. |
| `07:86BE` | `67 B9 04` | encoded | `04:B967` | `07:86BD` | Initialize script four. |
| `07:86E3` | `E0 D6 04` | encoded | `04:D6E0` | `07:86E2` | Request the explosion before any pieces. |
| `07:86E7` | `17 87` | `07` | `07:8717` | `07:86E6` | Request the fragment groups. |
| `07:8703` | `E5 D5 04` | encoded | `04:D5E5` | `07:8702` | Rows 2, 7 and 8 consume eight weights each starting at $06:B473 + row*8. |
| `07:8708` | `17 D9 02` | encoded | `02:D917` | `07:8707` | Clear the linked marker if present and clear local words +$00, +$02 and +$0E. Returns M8 X16. |
| `07:8728` | `C0 D9 02` | encoded | `02:D9C0` | `07:8727` | Request selector six. |
| `07:872E` | `C0 D9 02` | encoded | `02:D9C0` | `07:872D` | Request selector nine. |
| `07:8734` | `C0 D9 02` | encoded | `02:D9C0` | `07:8733` | Both forms request eight. |
| `07:873A` | `C0 D9 02` | encoded | `02:D9C0` | `07:8739` | Then request seven. |
| `07:8745` | `C0 D9 02` | encoded | `02:D9C0` | `07:8744` | Request eight with the changed mask. |
| `07:874B` | `C0 D9 02` | encoded | `02:D9C0` | `07:874A` | Repeat independently. Allocation failure does not branch around later calls. |
| `07:8774` | `59 D8 02` | encoded | `02:D859` | `07:8773` | Search forty $20-byte slots in [$1818,$1D18). |
| `00:F5B5` | `BB F2 01` | encoded | `01:F2BB` | `00:F5B4` | Call the helper with its own D. |
| `01:F2EE` | `67 B9 04` | encoded | `04:B967` | `01:F2ED` | Initialize script five and return without submission. |
| `01:F2F5` | `8A D5 02` | encoded | `02:D58A` | `01:F2F4` | Check the wider retirement window first. |
| `01:F30C` | `36 D6 02` | encoded | `02:D636` | `01:F30B` | Call the draw service before advancing the script. |
| `01:F310` | `4A B9 04` | encoded | `04:B94A` | `01:F30F` | Tail-call the animation update at a fixed position. |
| `01:F319` | `28 D9 02` | encoded | `02:D928` | `01:F318` | Clear the record without touching a placement link. |
| `04:CF20` | `A3 CF` | `04` | `04:CFA3` | `04:CF1F` | Continue with the common result path, bypassing direct HP subtraction. |
| `04:CFC9` | `81 D7 04` | encoded | `04:D781` | `04:CFC8` | Compute the contact coordinates. |
| `01:9778` | `67 B9 04` | encoded | `04:B967` | `01:9777` | Initialize the wrapping script. |
| `01:977E` | `2B 80 01` | encoded | `01:802B` | `01:977D` | Dispatch the CPU command. |
| `01:9798` | `E0 D6 04` | encoded | `04:D6E0` | `01:9797` | Request an explosion. |
| `01:97A8` | `36 D6 02` | encoded | `02:D636` | `01:97A7` | Tail-call the common draw window service. |
| `02:DE05` | `A7 DE` | `02` | `02:DEA7` | `02:DE04` | Refresh flags with caller width restoration. |
| `02:DE91` | `36 D6 02` | encoded | `02:D636` | `02:DE90` | Submit the body at its updated position. |
| `02:DE95` | `8A D5 02` | encoded | `02:D58A` | `02:DE94` | Test the wider presence region. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:DCC0

Regular enemy records

```asm
; Source    M   X   Instruction       Interpretation
00:DCC0   8   8   REP #$20
00:DCC2  16   8   LDA #$0D18        ; Start at $0D18.
00:DCC5  16   8   TCD
00:DCC6  16   8   SEP #$30          ; Select byte registers on each visit.
00:DCC8   8   8   LDA $00
00:DCCA   8   8   BEQ $00:DCCF      ; Skip inactive slots.
00:DCCC   8   8   JSR $DD10         ; Call the position-saving dispatcher.
00:DCCF   8   8   LDA $1F27
00:DCD2   8   8   BNE $00:DCFD      ; A nonzero global gate diverts to the alternate scan.
00:DCD4   8   8   REP #$21
00:DCD6  16   8   TDC
00:DCD7  16   8   ADC #$0040        ; Advance $40 bytes.
00:DCDA  16   8   CMP #$10D8
00:DCDD  16   8   BCC $00:DCC5      ; Stop before $10D8, after fifteen records.
00:DCDF  16   8   SEP #$30
00:DCE1   8   8   RTS
```

### 00:DD10

Record previous position and dispatch by actor ID

```asm
; Source    M   X   Instruction       Interpretation
00:DD10   8   8   REP #$20
00:DD12  16   8   LDA $05
00:DD14  16   8   STA $22           ; Save integer X.
00:DD16  16   8   LDA $08
00:DD18  16   8   STA $24           ; Save integer Y.
00:DD1A  16   8   SEP #$20
00:DD1C   8   8   LDA #$80
00:DD1E   8   8   TRB $0E           ; Clear bit 7 of last submission, preserving its low active bit.
00:DD20   8   8   LDA $0A
00:DD22   8   8   ASL A             ; Double +$0A as a byte.
00:DD23   8   8   TAX
00:DD24   8   8   JMP ($FA2F,X)     ; ID $03 uses the word at $FA35 in bank $00.
```

### 00:FB16

Blady veneer

```asm
; Source    M   X   Instruction       Interpretation
00:FB16   8   8   JSL $078580       ; Enter bank $07 with D at the body.
00:FB1A   8   8   RTS               ; Return to the enemy pass.
```

### 07:8580

Body mode table

```asm
; Source    M   X   Instruction       Interpretation
07:8580   8   8   LDX $01           ; Read the mode as an even byte offset.
07:8582   8   8   JSR ($8586,X)     ; Six words follow the RTL. There is no bounds check.
07:8585   8   8   RTL               ; RTL is width independent. Release can return with word indices.
```

### 07:8592

Initialize rolling motion

```asm
; Source    M   X   Instruction       Interpretation
07:8592   8   8   JSL $02E15C       ; $02:E15C selects mode $02. With DB=$06, $E28E+5*(ID-1) resolves to $E298. The record gives assembly $1C, contact 2, HP 9 and receiver 6.
07:8596   8   8   LDA #$06
07:8598   8   8   STA $12           ; Use draw-list offset six.
07:859A   8   8   LDA #$10
07:859C   8   8   STA $27           ; Override HP with 16.
07:859E   8   8   LDA #$02
07:85A0   8   8   STA $26           ; Set contact damage two.
07:85A2   8   8   STZ $1E           ; Clear both acceleration bytes and the local latches.
07:85A4   8   8   STZ $1F
07:85A6   8   8   STZ $35
07:85A8   8   8   STZ $37
07:85AA   8   8   STZ $36
07:85AC   8   8   STZ $3A
07:85AE   8   8   JSL $02E13F       ; $02:E13F uses the sign of player X minus body X. Equality sets facing bit 6.
07:85B2   8   8   LDA $11
07:85B4   8   8   STA $10           ; Save initial flags for the active pass.
07:85B6   8   8   STZ $30
07:85B8   8   8   LDA #$01
07:85BA   8   8   JSL $04B967       ; Select rolling script one.
07:85BE   8   8   REP #$20
07:85C0  16   8   LDA #$01E0
07:85C3  16   8   STA $38           ; Seed 480 movement visits.
07:85C5  16   8   LDA #$BC9E
07:85C8  16   8   STA $20           ; Use the compact descriptor.
07:85CA  16   8   LDA #$FF00
07:85CD  16   8   STA $1A           ; Default to negative one pixel per update.
07:85CF  16   8   STA $3C           ; Give target speed the same value.
07:85D1  16   8   STZ $1C
07:85D3  16   8   SEP #$20
07:85D5   8   8   LDA $11
07:85D7   8   8   BIT #$40
07:85D9   8   8   BEQ $07:85E1      ; Keep the negative values when bit 6 is clear.
07:85DB   8   8   LDA #$01
07:85DD   8   8   STA $1B
07:85DF   8   8   STA $3D           ; Both high bytes become one when facing right.
07:85E1   8   8   STZ $02           ; Start in rolling substate zero.
07:85E3   8   8   STZ $03
07:85E5   8   8   RTS
```

### 07:85E6

Alternate field response

```asm
; Source    M   X   Instruction       Interpretation
07:85E6   8   8   LDA $33
07:85E8   8   8   BMI $07:85EE      ; A negative +$33 bypasses the delay.
07:85EA   8   8   DEC $30
07:85EC   8   8   BNE $07:85FE      ; Nonzero remaining delay runs the active body pass.
07:85EE   8   8   JSL $02DB3F       ; Hand off to the shared effect dispatcher.
07:85F2   8   8   RTS
```

### 07:85F3

Return to ordinary action

```asm
; Source    M   X   Instruction       Interpretation
07:85F3   8   8   LDA #$02
07:85F5   8   8   STA $01           ; Restore mode two.
07:85F7   8   8   BRA $07:85FE      ; Run the active handler immediately.
```

### 07:85F9

Linked or stunned body

```asm
; Source    M   X   Instruction       Interpretation
07:85F9   8   8   JSL $02DDF6       ; The common service also handles selection $04 and its carrier pointer.
07:85FD   8   8   RTS
```

### 07:85FE

Run motion before contacts and refresh submission last

```asm
; Source    M   X   Instruction       Interpretation
07:85FE   8   8   LDA $10
07:8600   8   8   TSB $11           ; Restore saved flag bits with OR semantics.
07:8602   8   8   LDX $02
07:8604   8   8   JSR ($863C,X)     ; Substate zero moves and two opens the blades.
07:8607   8   8   JSL $04B94A       ; Advance even after a movement exit request.
07:860B   8   8   JSL $04CB74       ; Scan the previous submission at the updated position.
07:860F   8   8   BEQ $07:861E      ; A zero result, including response $86, skips the hit latch.
07:8611   8   8   BMI $07:8633      ; Negative requests weapon defeat before player contact or draw.
07:8613   8   8   LDA $1F2F
07:8616   8   8   ORA #$80
07:8618   8   8   STA $36           ; Save the surviving weapon column with its high bit set. This does not set +$35.
07:861A   8   8   LDA #$0E
07:861C   8   8   TRB $11           ; Clear bits 1 through 3.
07:861E   8   8   JSL $04CB31       ; Check player contact before the new window test.
07:8622   8   8   JSL $02D636       ; Register this position for the current pass.
07:8626   8   8   LDA $0E
07:8628   8   8   BNE $07:8632      ; A nonzero submission leaves the existing mode intact.
07:862A   8   8   LDA #$04
07:862C   8   8   STA $01           ; Otherwise replace the mode with defeat.
07:862E   8   8   INC $02           ; Make the substate nonzero so effects are skipped.
07:8630   8   8   STZ $37           ; Suppress the weapon drop.
07:8632   8   8   RTS
```

### 07:8633

Lethal contact exit

```asm
; Source    M   X   Instruction       Interpretation
07:8633   8   8   INC $37           ; Mark a weapon defeat.
07:8635   8   8   LDA #$04
07:8637   8   8   STA $01           ; Select mode four.
07:8639   8   8   STZ $02           ; Reset its substate to request effects.
07:863B   8   8   RTS
```

### 07:8640

Roll and classify terrain

```asm
; Source    M   X   Instruction       Interpretation
07:8640   8   8   JSR $874F         ; Approach the target by a signed step.
07:8643   8   8   JSL $02D6F8       ; Integrate 16.8 coordinates after applying vertical acceleration.
07:8647   8   8   JSR $870C         ; Decrement the word timer after integration.
07:864A   8   8   BEQ $07:8664      ; Zero skips terrain and arming.
07:864C   8   8   JSL $04C0F7       ; Probe using the descriptor at +$20.
07:8650   8   8   LDA $2B
07:8652   8   8   BIT #$03
07:8654   8   8   BNE $07:8664      ; Either horizontal contact bit exits before floor or blade checks.
07:8656   8   8   BIT #$04
07:8658   8   8   BNE $07:866D      ; Bit 2 selects floor support.
07:865A   8   8   LDA #$01
07:865C   8   8   STA $2F           ; Set the airborne latch.
07:865E   8   8   LDA #$40
07:8660   8   8   STA $1E           ; Apply $40 subpixels of downward acceleration on the next movement visit.
07:8662   8   8   BRA $07:8675      ; Still evaluate arming in flight.
```

### 07:8664

Timeout or wall

```asm
; Source    M   X   Instruction       Interpretation
07:8664   8   8   LDA #$04
07:8666   8   8   STA $01           ; Request mode four.
07:8668   8   8   STZ $02           ; Clear the effects substate.
07:866A   8   8   STZ $37           ; No weapon drop unless the later hit pass overrides this exit.
07:866C   8   8   RTS
```

### 07:866D

Separate delayed arming from grounded deployment

```asm
; Source    M   X   Instruction       Interpretation
07:866D   8   8   STZ $1E           ; Clear gravity and vertical speed on landing.
07:866F   8   8   STZ $1C
07:8671   8   8   STZ $1D
07:8673   8   8   STZ $2F           ; Clear the airborne latch.
07:8675   8   8   LDA $35
07:8677   8   8   BMI $07:869D      ; Bit 7 prevents another deployment.
07:8679   8   8   BIT #$01
07:867B   8   8   BNE $07:8685      ; An already armed body skips the hit test.
07:867D   8   8   LDA $36
07:867F   8   8   BPL $07:869D      ; No pending hit if the sign bit is clear.
07:8681   8   8   AND #$7F
07:8683   8   8   BNE $07:869D      ; Require the low seven bits to be zero.
07:8685   8   8   LDA #$01
07:8687   8   8   STA $35           ; Set the arm latch before testing airborne state.
07:8689   8   8   LDA $2F
07:868B   8   8   BNE $07:869D      ; Delay opening in flight without losing the latch.
07:868D   8   8   LDA #$02
07:868F   8   8   STA $02           ; Choose substate two.
07:8691   8   8   LDA #$44
07:8693   8   8   JSL $01802B       ; Send the deployment command.
07:8697   8   8   LDA #$02
07:8699   8   8   JSL $04B967       ; Initialize script two. The active caller advances it on this same pass.
07:869D   8   8   RTS
```

### 07:869E

Opening marker checks

```asm
; Source    M   X   Instruction       Interpretation
07:869E   8   8   LDA $0F
07:86A0   8   8   BMI $07:86AE      ; The terminal flag takes priority over bit 5.
07:86A2   8   8   BIT #$20
07:86A4   8   8   BEQ $07:86D9      ; Without bit 5, leave the origin untouched.
07:86A6   8   8   REP #$20
07:86A8  16   8   DEC $08           ; Raise integer Y by one and preserve its fraction.
07:86AA  16   8   BRA $07:86D9      ; Skip the unused width instruction at $86AC.
```

### 07:86AE

Complete deployment without a rolling tick

```asm
; Source    M   X   Instruction       Interpretation
07:86AE   8   8   LDA $35
07:86B0   8   8   ORA #$80
07:86B2   8   8   STA $35           ; Set bit 7 without clearing the arm bit.
07:86B4   8   8   JSR $8770         ; Try the dust allocation once.
07:86B7   8   8   STZ $02           ; Resume rolling on the next dispatch.
07:86B9   8   8   STZ $36           ; Forget the last surviving hit.
07:86BB   8   8   LDA #$04
07:86BD   8   8   JSL $04B967       ; Initialize script four.
07:86C1   8   8   LDX #$02
07:86C3   8   8   LDA $10
07:86C5   8   8   BIT #$40
07:86C7   8   8   BEQ $07:86CB      ; Saved facing selects table byte offset two or six.
07:86C9   8   8   LDX #$06
07:86CB   8   8   REP #$20
07:86CD  16   8   LDA $BCB2,X       ; DB=$06 gives $FE00 at $BCB4 or $0200 at $BCB8.
07:86D0  16   8   STA $3C           ; Store the signed target.
07:86D2  16   8   STZ $1A           ; Restart from zero horizontal speed.
07:86D4  16   8   LDA #$BCA8
07:86D7  16   8   STA $20           ; Switch to the expanded descriptor.
07:86D9  16   8   SEP #$20          ; Restore byte A on both the word and byte paths.
```

### 07:86DB

Return to active animation

```asm
; Source    M   X   Instruction       Interpretation
07:86DB   8   8   RTS               ; The opening substate never calls the movement timer.
```

### 07:86DC

Emit effects once and classify the current drop source

```asm
; Source    M   X   Instruction       Interpretation
07:86DC   8   8   LDA $02
07:86DE   8   8   BNE $07:8707      ; Nonzero substate goes directly to release.
07:86E0   8   8   INC $02           ; Mark the effects pass consumed.
07:86E2   8   8   JSL $04D6E0       ; Request the explosion before any pieces.
07:86E6   8   8   JSR $8717         ; Request the fragment groups.
07:86E9   8   8   LDA $37
07:86EB   8   8   BEQ $07:8706      ; No drop if +$37 is zero.
07:86ED   8   8   LDX $1F2F         ; Reload the global column now, not from +$36.
07:86F0   8   8   LDA $BC26,X       ; Use a byte index into $06:BC26.
07:86F3   8   8   BEQ $07:8700      ; Zero takes row two.
07:86F5   8   8   DEC A
07:86F6   8   8   BEQ $07:86FC      ; Original value one takes row seven.
07:86F8   8   8   LDA #$08
07:86FA   8   8   BRA $07:8702      ; Other nonzero entries use row eight.
```

### 07:86FC

Forced health row

```asm
; Source    M   X   Instruction       Interpretation
07:86FC   8   8   LDA #$07
07:86FE   8   8   BRA $07:8702      ; Forward seven to the shared roller.
```

### 07:8700

Default drop and return

```asm
; Source    M   X   Instruction       Interpretation
07:8700   8   8   LDA #$02          ; Default row two.
07:8702   8   8   JSL $04D5E5       ; Rows 2, 7 and 8 consume eight weights each starting at $06:B473 + row*8.
07:8706   8   8   RTS
```

### 07:8707

Release the body and its source link

```asm
; Source    M   X   Instruction       Interpretation
07:8707   8   8   JSL $02D917       ; Clear the linked marker if present and clear local words +$00, +$02 and +$0E. Returns M8 X16.
```

### 07:870B

Return after release

```asm
; Source    M   X   Instruction       Interpretation
07:870B   8  16   RTS               ; RTS uses the caller stack irrespective of index width.
```

### 07:870C

Saturating rolling timer

```asm
; Source    M   X   Instruction       Interpretation
07:870C   8   8   REP #$20
07:870E  16   8   LDA $38
07:8710  16   8   BEQ $07:8714      ; A preexisting zero also reports expiry.
07:8712  16   8   DEC $38           ; Decrement only nonzero words.
07:8714  16   8   SEP #$20          ; SEP preserves Z from the load or decrement.
07:8716   8   8   RTS
```

### 07:8717

Issue optional blade pieces before common debris

```asm
; Source    M   X   Instruction       Interpretation
07:8717   8   8   LDA #$02
07:8719   8   8   STA $0000         ; Supply the helper layer selector.
07:871C   8   8   LDA #$2B
07:871E   8   8   STA $0001         ; Set initial control byte $2B.
07:8721   8   8   LDA $35
07:8723   8   8   BEQ $07:8731      ; Only +$35 controls the optional pair. A pending +$36 is insufficient.
07:8725   8   8   LDA #$06
07:8727   8   8   JSL $02D9C0       ; Request selector six.
07:872B   8   8   LDA #$09
07:872D   8   8   JSL $02D9C0       ; Request selector nine.
07:8731   8   8   LDA #$08
07:8733   8   8   JSL $02D9C0       ; Both forms request eight.
07:8737   8   8   LDA #$07
07:8739   8   8   JSL $02D9C0       ; Then request seven.
07:873D   8   8   LDA #$6B
07:873F   8   8   STA $0001         ; Change the control mask by bit 6 for the last two requests.
07:8742   8   8   LDA #$08
07:8744   8   8   JSL $02D9C0       ; Request eight with the changed mask.
07:8748   8   8   LDA #$08
07:874A   8   8   JSL $02D9C0       ; Repeat independently. Allocation failure does not branch around later calls.
07:874E   8   8   RTS
```

### 07:874F

Compare actual and target speeds

```asm
; Source    M   X   Instruction       Interpretation
07:874F   8   8   REP #$20
07:8751  16   8   LDA $1A
07:8753  16   8   CMP $3C
07:8755  16   8   BEQ $07:876B      ; Equality skips acceleration.
07:8757  16   8   LDA $3C
07:8759  16   8   BMI $07:8760      ; Select by the target sign rather than the difference.
07:875B  16   8   LDA #$0020
07:875E  16   8   BRA $07:8763      ; Nonnegative target adds $0020.
```

### 07:8760

Apply one velocity step

```asm
; Source    M   X   Instruction       Interpretation
07:8760  16   8   LDA #$FFE0        ; Negative target supplies minus 32 subpixels.
07:8763  16   8   CLC
07:8764  16   8   ADC $1A
07:8766  16   8   STA $1A           ; Store the word sum. From zero the normal $0200 magnitude takes sixteen visits.
07:8768  16   8   SEP #$20
07:876A   8   8   RTS
```

### 07:876B

Already at target

```asm
; Source    M   X   Instruction       Interpretation
07:876B  16   8   SEP #$20
07:876D   8   8   STZ $1F           ; Clear horizontal acceleration.
07:876F   8   8   RTS
```

### 07:8770

Reserve one dust helper

```asm
; Source    M   X   Instruction       Interpretation
07:8770   8   8   PHP
07:8771   8   8   REP #$10
07:8773   8  16   JSL $02D859       ; Search forty $20-byte slots in [$1818,$1D18).
07:8777   8  16   BNE $07:879D      ; On exhaustion restore flags without a retry.
07:8779   8  16   REP #$21
07:877B  16  16   TDC
07:877C  16  16   STA $001A,X       ; Store the body direct page in the helper's +$1A word.
07:877F  16  16   SEP #$20
07:8781   8  16   LDA #$01
07:8783   8  16   STA $0000,X       ; Activate the helper.
07:8786   8  16   LDA #$01
07:8788   8  16   STA $000A,X       ; Select helper ID one.
07:878B   8  16   LDA $11
07:878D   8  16   STA $0011,X       ; Copy current flags.
07:8790   8  16   LDA $16
07:8792   8  16   STA $0016,X       ; Copy the assembly index.
07:8795   8  16   LDA $18
07:8797   8  16   STA $0018,X       ; Copy the resource selector.
07:879A   8  16   STZ $0001,X       ; Initialize the waiting state.
07:879D   8  16   PLP               ; Restore the caller's byte widths on either path.
```

### 07:879E

Resume deployment

```asm
; Source    M   X   Instruction       Interpretation
07:879E   8   8   RTS               ; The body proceeds with its new descriptor whether or not a helper was allocated.
```

### 00:DB0D

Dispatch small effects

```asm
; Source    M   X   Instruction       Interpretation
00:DB0D  16   8   SEP #$30
00:DB0F   8   8   LDA $00
00:DB11   8   8   BEQ $00:DB1E      ; Skip free slots.
00:DB13   8   8   LDA #$80
00:DB15   8   8   TRB $0E           ; Clear the prior submission high bit.
00:DB17   8   8   LDA $0A
00:DB19   8   8   ASL A             ; Double the helper ID.
00:DB1A   8   8   TAX
00:DB1B   8   8   JSR ($F527,X)     ; ID one uses $F529 in the bank-zero table.
```

### 00:F5B4

Dust veneer

```asm
; Source    M   X   Instruction       Interpretation
00:F5B4   8   8   JSL $01F2BB       ; Call the helper with its own D.
00:F5B8   8   8   RTS
```

### 01:F2BB

Dispatch the helper

```asm
; Source    M   X   Instruction       Interpretation
01:F2BB   8   8   LDX $01
01:F2BD   8   8   JMP ($F2C0,X)     ; State offsets zero, two and four select wait, play and release.
```

### 01:F2C6

Sample the parent only when starting a puff

```asm
; Source    M   X   Instruction       Interpretation
01:F2C6   8   8   REP #$10
01:F2C8   8  16   LDX $1A           ; Read the 16-bit parent address.
01:F2CA   8  16   LDA $0001,X
01:F2CD   8  16   BIT #$02
01:F2CF   8  16   BEQ $01:F316      ; Require parent mode bit 1. This includes $02, $06 and $0A among the reviewed modes. There is no actor ID check.
01:F2D1   8  16   LDA $002F,X
01:F2D4   8  16   BNE $01:F2F1      ; Nonzero parent +$2F keeps the helper waiting.
01:F2D6   8  16   REP #$21
01:F2D8  16  16   LDA $0008,X
01:F2DB  16  16   ADC #$0012        ; Add 18 pixels with carry cleared by REP.
01:F2DE  16  16   STA $08           ; Set only integer Y.
01:F2E0  16  16   LDA $0005,X
01:F2E3  16  16   STA $05           ; Set only integer X.
01:F2E5  16  16   SEP #$30
01:F2E7   8   8   LDA #$02
01:F2E9   8   8   STA $01           ; Select playback.
01:F2EB   8   8   LDA #$05
01:F2ED   8   8   JML $04B967       ; Initialize script five and return without submission.
```

### 01:F2F1

Wait while airborne

```asm
; Source    M   X   Instruction       Interpretation
01:F2F1   8  16   SEP #$30          ; Restore byte indices on the wait exit.
01:F2F3   8   8   RTL
```

### 01:F2F4

Play at the sampled position

```asm
; Source    M   X   Instruction       Interpretation
01:F2F4   8   8   JSL $02D58A       ; Check the wider retirement window first.
01:F2F8   8   8   BCS $01:F316      ; Outside the window, release even on a terminal marker.
01:F2FA   8   8   REP #$10
01:F2FC   8  16   LDX $1A
01:F2FE   8  16   LDA $0001,X
01:F301   8  16   BIT #$02
01:F303   8  16   BEQ $01:F316      ; Parent mode bit 1 must still be set. This path never checks parent +$2F.
01:F305   8  16   SEP #$10
01:F307   8   8   LDA $0F
01:F309   8   8   BMI $01:F313      ; A negative marker skips both submission and advance.
01:F30B   8   8   JSL $02D636       ; Call the draw service before advancing the script.
01:F30F   8   8   JML $04B94A       ; Tail-call the animation update at a fixed position.
```

### 01:F313

Restart on a later dispatch

```asm
; Source    M   X   Instruction       Interpretation
01:F313   8   8   STZ $01           ; Reset to waiting without immediately sampling the owner.
01:F315   8   8   RTL
```

### 01:F316

Release the helper

```asm
; Source    M   X   Instruction       Interpretation
01:F316   8  16   SEP #$30          ; Normalize both widths. Entry can have either index width.
01:F318   8   8   JML $02D928       ; Clear the record without touching a placement link.
```

### 02:D636

Test the body draw window

```asm
; Source    M   X   Instruction       Interpretation
02:D636   8   8   REP #$20
02:D638  16   8   SEC
02:D639  16   8   LDA $05
02:D63B  16   8   SBC $1E5D
02:D63E  16   8   CLC
02:D63F  16   8   ADC #$0020
02:D642  16   8   CMP #$0140
02:D645  16   8   BCS $02:D656      ; Reject unsigned (x-left+32) >= 320.
02:D647  16   8   SEC
02:D648  16   8   LDA $08
02:D64A  16   8   SBC $1E60
02:D64D  16   8   CLC
02:D64E  16   8   ADC #$0020
02:D651  16   8   CMP #$0120
02:D654  16   8   BCC $02:D65B      ; Accept unsigned (y-top+32) below 288 if X passed.
02:D656  16   8   SEP #$20
02:D658   8   8   STZ $0E           ; Outside, clear the full submission byte.
02:D65A   8   8   RTL
```

### 02:D65B

Mark the body before queue selection

```asm
; Source    M   X   Instruction       Interpretation
02:D65B  16   8   SEP #$20
02:D65D   8   8   LDA #$81
02:D65F   8   8   STA $0E           ; Write $81 before the queue capacity test.
02:D661   8   8   SEP #$30
02:D663   8   8   LDX $12
02:D665   8   8   BPL $02:D669      ; A negative selector would use offset ten.
02:D667   8   8   LDX #$0A
02:D669   8   8   JMP ($D66C,X)     ; Blady's offset six uses $D672.
```

### 02:D6CE

Distinguish a full draw list from a failed window test

```asm
; Source    M   X   Instruction       Interpretation
02:D6CE   8   8   LDA $00EC
02:D6D1   8   8   CMP #$20
02:D6D3   8   8   BCS $02:D6E2      ; At 32 entries return without appending or undoing +$0E=$81.
02:D6D5   8   8   ASL A             ; Two bytes per body pointer.
02:D6D6   8   8   TAX
02:D6D7   8   8   REP #$20
02:D6D9  16   8   TDC
02:D6DA  16   8   STA $0800,X       ; Store the current direct page in the list.
02:D6DD  16   8   SEP #$20
02:D6DF   8   8   INC $00EC         ; Only a successful append increments its count.
02:D6E2   8   8   RTL
```

### 04:CEDC

Resolve a special receiver response

```asm
; Source    M   X   Instruction       Interpretation
04:CEDC   8  16   STZ $33
04:CEDE   8  16   REP #$20
04:CEE0  16  16   STX $1F30         ; Record the contacting weapon slot.
04:CEE3  16  16   LDA $000A,X
04:CEE6  16  16   AND #$00FF
04:CEE9  16  16   STA $0000         ; Keep its byte ID as a word.
04:CEEC  16  16   LDA $28
04:CEEE  16  16   AND #$00FF
04:CEF1  16  16   ASL A             ; Double the receiver byte to select a word.
04:CEF2  16  16   TAY
04:CEF3  16  16   LDA $E4A5,Y       ; With DB=$06 receiver six gives $0150 at $E4B1.
04:CEF6  16  16   CLC
04:CEF7  16  16   ADC $0000         ; Add the unscaled attack column.
04:CEFA  16  16   TAY
04:CEFB  16  16   SEP #$20
04:CEFD   8  16   STZ $0005
04:CF00   8  16   LDA $0000
04:CF03   8  16   STA $1F2F         ; Refresh shared $1F2F even for a special response.
04:CF06   8  16   LDA #$01
04:CF08   8  16   STA $0004
04:CF0B   8  16   LDA #$00
04:CF0D   8  16   XBA
04:CF0E   8  16   LDA $E4A5,Y       ; $06:E4A5 + $0150 + 8 is $06:E5FD and reads $86.
04:CF11   8  16   BPL $04:CF22      ; Ordinary nonnegative responses use the HP path.
04:CF13   8  16   STX $0000         ; Replace scratch with the weapon pointer.
04:CF16   8  16   AND #$7F
04:CF18   8  16   TAX               ; Transfer the low seven response bits to X. XBA at $CF0D supplied zero in the upper byte.
04:CF19   8  16   JSR ($CFE4,X)     ; Offset six calls $D00E.
04:CF1C   8  16   LDX $0000
04:CF1F   8  16   JMP $CFA3         ; Continue with the common result path, bypassing direct HP subtraction.
```

### 04:D00E

Bind the bomb and body in both directions

```asm
; Source    M   X   Instruction       Interpretation
04:D00E   8  16   TXY               ; Keep response offset six in Y.
04:D00F   8  16   LDX $0000         ; Recover the original weapon base.
04:D012   8  16   LDA #$06
04:D014   8  16   STA $0001,X       ; Request weapon mode six.
04:D017   8  16   LDA #$FF
04:D019   8  16   STA $0002,X       ; Set weapon +$02 to $FF.
04:D01C   8  16   TYA
04:D01D   8  16   STA $0003,X       ; Save six in weapon +$03 for this receiver.
04:D020   8  16   LDA #$0A
04:D022   8  16   STA $01           ; Body mode $0A suspends ordinary motion.
04:D024   8  16   REP #$20
04:D026  16  16   STA $33
04:D028  16  16   STX $33           ; The word store of X supersedes the preceding transient store to body +$33.
04:D02A  16  16   TDC
04:D02B  16  16   STA $0038,X       ; Put the body direct page in weapon +$38.
04:D02E  16  16   SEP #$20
04:D030   8  16   STZ $0004         ; Zero the hit result. The caller retains it across its impact calculation.
04:D033   8  16   RTS
```

### 04:CFBF

Restore the receiver result after the impact helper

```asm
; Source    M   X   Instruction       Interpretation
04:CFBF   8  16   LDA $0004
04:CFC2   8  16   PHA               ; Save the primary response byte.
04:CFC3   8  16   LDA $0005
04:CFC6   8  16   PHA
04:CFC7   8  16   PHX
04:CFC8   8  16   JSL $04D781       ; Compute the contact coordinates.
04:CFCC   8  16   PLX
04:CFCD   8  16   REP #$20
04:CFCF  16  16   LDA $0000
04:CFD2  16  16   STA $0033,X       ; Save integer impact X in the weapon.
04:CFD5  16  16   LDA $0002
04:CFD8  16  16   STA $0035,X       ; Save impact Y.
04:CFDB  16  16   SEP #$30
04:CFDD   8   8   PLA
04:CFDE   8   8   BEQ $04:CFE2      ; Skip the overflow override for a zero secondary result.
04:CFE0   8   8   SEP #$40
04:CFE2   8   8   PLA               ; Pull the original primary result, setting Z for the link path.
04:CFE3   8   8   RTL
```

### 01:96EA

Dispatch the original column-eight projectile

```asm
; Source    M   X   Instruction       Interpretation
01:96EA   8   8   LDX $01
01:96EC   8   8   JMP ($96EF,X)     ; The linked weapon is in mode six. Offset eight aliases the same entry.
```

### 01:9761

Start wrapping the captured Blady

```asm
; Source    M   X   Instruction       Interpretation
01:9761   8   8   LDA $02
01:9763   8   8   BEQ $01:9791      ; A zero local +$02 takes the unrelated explosion path. The link wrote $FF.
01:9765   8   8   LDA #$1E
01:9767   8   8   STA $0A           ; Change the weapon ID to $1E.
01:9769   8   8   LDA #$40
01:976B   8   8   TSB $00           ; Set bit 6 in the active byte. This selects word position transfers at $02:DE71.
01:976D   8   8   STZ $01           ; Clear the new action and phase.
01:976F   8   8   STZ $02
01:9771   8   8   LDA #$02
01:9773   8   8   STA $12           ; Select its new draw queue.
01:9775   8   8   LDA #$01
01:9777   8   8   JSL $04B967       ; Initialize the wrapping script.
01:977B   8   8   LDA #$3B
01:977D   8   8   JSL $01802B       ; Dispatch the CPU command.
01:9781   8   8   REP #$30
01:9783  16  16   LDX $38           ; Read the body pointer at +$38.
01:9785  16  16   LDA $0005,X
01:9788  16  16   STA $05           ; Copy the body's integer X.
01:978A  16  16   LDA $0008,X
01:978D  16  16   STA $08           ; Copy its integer Y. Neither fractional byte is overwritten.
01:978F  16  16   BRA $01:979C      ; Proceed to the submission guard.
```

### 01:9791

Alternate unlinked result

```asm
; Source    M   X   Instruction       Interpretation
01:9791   8   8   SEP #$30
01:9793   8   8   LDA #$0A
01:9795   8   8   STA $01           ; Select the weapon exit mode.
01:9797   8   8   JSL $04D6E0       ; Request an explosion.
01:979B   8   8   RTL
```

### 01:979C

Check previous weapon submission

```asm
; Source    M   X   Instruction       Interpretation
01:979C  16  16   SEP #$30          ; Restore byte widths after the word copies.
01:979E   8   8   LDA $0E
01:97A0   8   8   BNE $01:97A7      ; A prior submission permits the new one.
01:97A2   8   8   LDA #$0A
01:97A4   8   8   STA $01           ; Otherwise select the exit mode.
01:97A6   8   8   RTL
```

### 01:97A7

Submit the linked weapon

```asm
; Source    M   X   Instruction       Interpretation
01:97A7   8   8   JML $02D636       ; Tail-call the common draw window service.
```

### 02:DDF6

Body mode $0A entry

```asm
; Source    M   X   Instruction       Interpretation
02:DDF6   8   8   LDA #$00
02:DDF8   8   8   STA $7FCFE0       ; Select the body variant of the shared service.
02:DDFC   8   8   BRA $02:DE04      ; Continue to the selection checks.
```

### 02:DE04

Distinguish current weapon selection from the linked attack ID

```asm
; Source    M   X   Instruction       Interpretation
02:DE04   8   8   JSR $DEA7         ; Refresh flags with caller width restoration.
02:DE07   8   8   LDA $0A0B
02:DE0A   8   8   CMP #$10
02:DE0C   8   8   BEQ $02:DE3B      ; Selection $10 follows a separate countdown.
02:DE0E   8   8   CMP #$04
02:DE10   8   8   BEQ $02:DE63      ; Selection $04 enters the carrier branch. The other cases are outside this link trace.
```

### 02:DE63

Check the linked pointer and carrier flag

```asm
; Source    M   X   Instruction       Interpretation
02:DE63   8   8   LDA $33
02:DE65   8   8   BEQ $02:DE2F      ; Test only the low pointer byte for zero. Normal slot bases have low byte $D8, $18, $58 or $98.
02:DE67   8   8   REP #$30
02:DE69  16  16   LDX $33           ; Load the full weapon address.
02:DE6B  16  16   LDA $0000,X
02:DE6E  16  16   AND #$0040
02:DE71  16  16   BNE $02:DE7E      ; Bit 6 set jumps to $DE7E with M16. Bit 6 clear narrows the accumulator first.
```

### 02:DE73

Fallback when the carrier bit is clear

```asm
; Source    M   X   Instruction       Interpretation
02:DE73  16  16   SEP #$20
02:DE75   8  16   LDA #$00
02:DE77   8  16   EOR $000E,X       ; Read weapon submission in byte mode.
02:DE7A   8  16   STA $02           ; Store that byte in body +$02.
02:DE7C   8  16   BEQ $02:DE9C      ; A zero byte exits to mode four. Nonzero falls through with M8.
```

### 02:DE7E

Follow a wrapping carrier, then submit and check presence

```asm
; Source    M   X   Instruction       Interpretation
02:DE7E  16  16   LDA $0005,X       ; On the bit-6 path both copies use words. The alternate M8 fallthrough copies only the low coordinate bytes using the same opcodes.
02:DE81  16  16   STA $05           ; Transfer integer X without the fraction on the normal path.
02:DE83  16  16   LDA $0008,X
02:DE86  16  16   STA $08           ; Transfer integer Y likewise.
02:DE88  16  16   SEP #$30          ; Normalize both widths before the common checks.
02:DE8A   8   8   LDA $7FCFE0
02:DE8E   8   8   BNE $02:DEA0      ; A nonzero alternate-service flag skips both checks.
02:DE90   8   8   JSL $02D636       ; Submit the body at its updated position.
02:DE94   8   8   JSL $02D58A       ; Test the wider presence region.
02:DE98   8   8   BCC $02:DEA0      ; Inside the region retain the actor.
02:DE9A   8   8   INC $01
02:DE9C   8   8   LDA #$04
02:DE9E   8   8   STA $01           ; Outside, or with no submission in the fallback path, write mode four.
02:DEA0   8   8   SEP #$10
02:DEA2   8   8   RTL
```

## Sources

- `docs/enemies/native/review/X3-Blady.md`
- `docs/enemies/native/x3-weapon-scan.md`
- `docs/enemies/native/projectile-source.json`
- `docs/parity/x3-parasitic-bomb/README.md`
- `docs/parity/x3-gravity-well/README.md`
- `XSharp.LevelSandbox/Assets/Levels/X3/03.xlevel`
- `XSharp.Enemies.X3/Enemies/Functional/Blady.cs`
- `XSharp.Enemies.X3/Enemies/Functional/BladyDust.cs`
- `XSharp.Enemies.X3/Enemies/Functional/X3WeaponDrops.cs`
- `XSharp/Engine/Entities/Weapons/X3ParasiticBombWeapon.cs`
- `XSharp.Tests/X3BladyReviewTests.cs`

## Open questions

- Blady.OnDamaged sets deploymentRequested immediately. BladyFragment.Emit includes that request in the blade condition. In the ROM a surviving column-zero hit followed immediately by rolling timeout or side impact can reach the fragment routine with +$36=$80 and +$35 still zero, omitting selectors 6 and 9. This is a source-level edge case, not a reproduced scene.
- Blady caches dropRow on damage. The ROM reads shared $1F2F on the later defeat pass, after the explosion and fragment requests. A different receiver can write that byte at $04:CF03. Whether the ordering changes a drop in a real scene remains unmeasured.
- BladyDust uses a live owner reference and tests marker flags before advancing its local script. The native helper tests a raw parent address and mode bit, then calls the draw service before animation advance. Slot reuse, render-list timing and frame equivalence are untested.
- X3ParasiticBombWeapon.TryAttach uses managed references and a floored origin. The ROM retains fractional bytes on integer transfers. Only the ordinary selection-$04 link and wrap entry are followed here. Other selection branches, carry collisions, Gravity Well submodes, special surfaces and final retirement timing need separate traces. No emulator or runtime tests were run.
