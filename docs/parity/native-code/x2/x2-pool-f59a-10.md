# X2 — Stage 03 waterline descent and camera hold

X2 USA SHA-1 637079014421563283CDED6AEAA0604597B2E33C. Family zero selector $10 has one placement in the 13 source streams. Stage $03 record 117 at $29:E16E has parameter zero and coordinates (3104,1384). An initial player X at or beyond the marker retires the event without rearming it. On an earlier approach the active code requires integer X at least 3105, using a fixed immediate rather than rereading the marker. Entering the sequence sets both requested horizontal limits to 2976, seeds the waterline from current camera Y and fixes its target 224 pixels lower. Ordinarily 224 later admitted updates advance the line by one each. The final increment restores only the saved requested maximum and calls the player release service. The next normal slot visit retires it. The vertical shake runs on its own 240-visit timer, with no cancellation in the local completion path. X and Y use byte indices for the slot dispatch. Word A is selected explicitly for positions, thresholds and bounds.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Slot direct page | +$01 | 1 | Main offset zero for initial approach, two for active updates and four for retirement. | `2A:F533`, `2A:F540`, `2A:F5B7` |
| Slot direct page | +$02 | 1 | Zero waits and two advances the shared waterline. | `2A:F560`, `2A:F58C` |
| Slot direct page | +$05 | 2 | Placed integer X. The initial approach compares this word, but the crossing test later uses a constant. | `2A:F54C`, `00:D816` |
| Slot direct page | +$08 | 2 | Integer marker Y used for culling. It does not set the waterline target. | `00:D825` |
| Slot direct page | +$0A | 1 | Family-local ID doubled in byte A before directory lookup. | `80:D001`, `80:D003` |
| Slot direct page | +$0C | 2 | Optional pointer to the placement in bank $7E. Only the offscreen path clears its marker. | `00:DB4F`, `00:DB58` |
| Slot direct page | +$27 | 2 | Fixed waterline target equal to camera top at activation plus 224, modulo 65536. | `2A:F586`, `2A:F5AA` |
| Slot direct page | +$29 | 2 | Requested maximum X saved before the initial side test. | `2A:F547`, `2A:F5AE` |
| Absolute WRAM | $09DD | 2 | Integer player X in pixels. Both decisions use unsigned word comparisons. | `2A:F549`, `2A:F56B` |
| Absolute WRAM | $1E6E | 2 | Requested camera minimum X. This controller sets it to 2976 and leaves it there. | `2A:F576` |
| Absolute WRAM | $1E70 | 2 | Requested camera maximum X, saved at initial admission and restored on reaching the water target. | `2A:F544`, `2A:F579`, `2A:F5B0` |
| Absolute WRAM | $1F40 | 2 | Integer waterline shared with the player crossing check. Increasing Y lowers the boundary. | `2A:F57F`, `2A:F5A1`, `2A:F5A7`, `08:C02B` |
| Absolute WRAM | $0A7D | 1 | Player mode flags. Bit four selects an alternate setup that sets bit five. Normal completion clears bits five and seven. | `08:DCE4`, `08:DCFE`, `08:DD09`, `08:DD11` |
| Absolute WRAM | $1E88 | 1 | Request flags. Bit one enables the vertical shake. | `08:DFC6`, `00:DDF3`, `00:E161` |
| Absolute WRAM | $1E8A | 1 | Duration countdown. Expiry bypasses amplitude application. | `08:DFB5`, `00:E137` |
| Absolute WRAM | $1E8F | 1 | Reload period of two camera visits. | `08:DFBB`, `00:E145` |
| Absolute WRAM | $1E91 | 1 | Current phase countdown. | `08:DFBE`, `00:E13B`, `00:E147` |
| Absolute WRAM | $1E93 | 1 | Unsigned amplitude of two pixels. | `08:DFB8`, `00:E14D` |
| Absolute WRAM | $1E95 | 1 | Toggle bit seven. Set suppresses the addition. | `08:DFC1`, `00:E143`, `00:E149` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `2A:F538` | `3E F5` | `2A` | `2A:F53E` | `2A:F535` | Bank 2A word at byte offset 0 selects approach test. |
| `2A:F53A` | `56 F5` | `2A` | `2A:F556` | `2A:F535` | Bank 2A word at byte offset 2 selects camera gate and substate dispatch. |
| `2A:F53C` | `BD F5` | `2A` | `2A:F5BD` | `2A:F535` | Bank 2A word at byte offset 4 selects retirement. |
| `2A:F565` | `69 F5` | `2A` | `2A:F569` | `2A:F562` | Bank 2A word at byte offset 0 selects fixed X threshold. |
| `2A:F567` | `9F F5` | `2A` | `2A:F59F` | `2A:F562` | Bank 2A word at byte offset 2 selects waterline advance. |
| `29:D3D7` | `05 DE` | `29` | `29:DE05` | `80:DBA1` | Stage three stream address under DB $29 at directory offset six. |
| `00:DA75` | `7D DA` | `00` | `00:DA7D` | `00:DA72` | The first word in the four-entry allocator directory selects family zero. |
| `80:DD52` | `70 DA 00` | encoded | `00:DA70` | `80:DD51` | Call with X equal to zero for this record. |
| `80:CFAE` | `F1 CF` | `80` | `80:CFF1` | `80:CFAD` | Call the ordinary path, including the previous-position snapshot. |
| `80:CFD2` | `FB CF` | `80` | `80:CFFB` | `80:CFD1` | A negative header enters after the position copy. |
| `80:F61D` | `33 F5 2A` | encoded | `2A:F533` | `80:F61C` | Call the bank $2A entry with the slot as direct page. |
| `2A:F553` | `5C DB 00` | encoded | `00:DB5C` | `2A:F552` | Equality or greater releases the slot without clearing the placement marker. |
| `2A:F557` | `13 D8 00` | encoded | `00:D813` | `2A:F556` | Compare both origin words against the expanded camera rectangle. |
| `2A:F55D` | `4B DB 00` | encoded | `00:DB4B` | `2A:F55C` | An out-of-range origin rearms its placement and immediately retires the slot. |
| `2A:F595` | `B2 DF 08` | encoded | `08:DFB2` | `2A:F594` | Start the vertical shake independently of the local descent timer. |
| `2A:F599` | `DD DC 08` | encoded | `08:DCDD` | `2A:F598` | Tail-call the player control service. |
| `2A:F5BA` | `02 DD 08` | encoded | `08:DD02` | `2A:F5B9` | Tail-call the player release service. |
| `2A:F5BE` | `5C DB 00` | encoded | `00:DB5C` | `2A:F5BD` | Clear the local slot header without rearming the original placement. |
| `00:DDFB` | `35 E1` | `00` | `00:E135` | `00:DDFA` | Process vertical amplitude and expiry. |
| `00:DDFE` | `66 E1` | `00` | `00:E166` | `00:DDFD` | Continue to the requested-bounds service. |
| `08:C041` | `B2 C0` | `08` | `08:C0B2` | `08:C040` | Pass selector zero to the common effect request. |
| `08:C04C` | `B2 C0` | `08` | `08:C0B2` | `08:C04B` | Pass selector one to the common effect request. |
| `80:F5BA` | `1C F6` | `80` | `80:F61C` | `80:D005` | Selector $10 at twice its ID in the bank $80 directory based at $F59A. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DB94

Select the source stream by stage.

```asm
; Source    M   X   Instruction       Interpretation
80:DB94  16   8   SEP #$30          ; Force byte indices and byte A.
80:DB96   8   8   LDA #$29
80:DB98   8   8   PHA
80:DB99   8   8   PLB               ; Select bank $29.
80:DB9A   8   8   LDA $1FAD         ; Stage three selects byte offset six after doubling.
80:DB9D   8   8   ASL A
80:DB9E   8   8   TAX
80:DB9F   8   8   REP #$20
80:DBA1  16   8   LDA $D3D1,X       ; Read the stream word from the directory.
80:DBA4  16   8   STA $10           ; Save the source cursor.
```

### 80:DD4A

Route a camera-admitted placement by category.

```asm
; Source    M   X   Instruction       Interpretation
80:DD4A  16  16   LDA ($18)         ; Read the bank $29 source header as a word.
80:DD4C  16  16   AND #$000F        ; Mask to the low nibble. The recorded marker has type zero.
80:DD4F  16  16   ASL A             ; Double for the allocator table.
80:DD50  16  16   TAX
80:DD51  16  16   JSL $00DA70       ; Call with X equal to zero for this record.
```

### 00:DA70

Resolve the family allocator.

```asm
; Source    M   X   Instruction       Interpretation
00:DA70  16  16   REP #$30
00:DA72  16  16   JMP ($DA75,X)     ; Word offset zero selects the first of four entries.
```

### 00:DA7D

Find a free family zero slot.

```asm
; Source    M   X   Instruction       Interpretation
00:DA7D  16  16   REP #$30          ; Force word A and indices.
00:DA7F  16  16   LDX #$1518        ; Begin at $1518.
00:DA82  16  16   LDA $0000,X       ; Read the full slot header.
00:DA85  16  16   BEQ $00:DAFF      ; Zero branches to the common success exit, returning Z set and word X.
00:DA87  16  16   TXA
00:DA88  16  16   CLC
00:DA89  16  16   ADC #$0030        ; Advance by $30 bytes.
00:DA8C  16  16   TAX
00:DA8D  16  16   CPX #$1818        ; The exclusive end $1818 gives sixteen slots.
00:DA90  16  16   BCC $00:DA82      ; Continue while below that bound.
00:DA92  16  16   SEP #$20
00:DA94   8  16   LDA #$01          ; Return A=1 with Z clear on exhaustion.
00:DA96   8  16   RTL
```

### 80:CFA1

Ordinary family zero scan.

```asm
; Source    M   X   Instruction       Interpretation
80:CFA1   8   8   REP #$20
80:CFA3  16   8   LDA #$1518        ; Select the first family zero record.
80:CFA6  16   8   TCD               ; Set D to the slot base.
80:CFA7  16   8   SEP #$30          ; Normalize both widths to eight bits.
80:CFA9   8   8   LDA $00
80:CFAB   8   8   BEQ $80:CFB0      ; Skip a zero active byte.
80:CFAD   8   8   JSR $CFF1         ; Call the ordinary path, including the previous-position snapshot.
80:CFB0   8   8   LDA $1F28
80:CFB3   8   8   BNE $80:CFDE      ; A nonzero family gate changes the loop continuation.
```

### 80:CFC3

Restricted scan admits only a negative active byte.

```asm
; Source    M   X   Instruction       Interpretation
80:CFC3   8   8   REP #$20
80:CFC5  16   8   LDA #$1518
80:CFC8  16   8   TCD
80:CFC9  16   8   SEP #$30          ; Restore byte widths before the sign test.
80:CFCB   8   8   LDA $00
80:CFCD   8   8   BEQ $80:CFDE      ; Skip inactive records.
80:CFCF   8   8   BPL $80:CFD6      ; Positive records bypass the controller call.
80:CFD1   8   8   JSR $CFFB         ; A negative header enters after the position copy.
80:CFD4   8   8   BRA $80:CFDE      ; Continue with the family gate.
```

### 80:CFF1

Dispatch selector $10 from the family zero directory.

```asm
; Source    M   X   Instruction       Interpretation
80:CFF1   8   8   REP #$20
80:CFF3  16   8   LDA $05
80:CFF5  16   8   STA $22           ; Snapshot integer X.
80:CFF7  16   8   LDA $08
80:CFF9  16   8   STA $24           ; Snapshot integer Y.
80:CFFB  16   8   SEP #$20          ; Force byte A on both entry paths.
80:CFFD   8   8   LDA #$80
80:CFFF   8   8   TRB $0E           ; Clear the high latch bit.
80:D001   8   8   LDA $0A           ; Read the ID byte.
80:D003   8   8   ASL A             ; Double it to get $20.
80:D004   8   8   TAX
80:D005   8   8   JMP ($F59A,X)     ; Jump through the program-bank word at $F5BA.
```

### 80:F61C

Bridge to the stage descent controller.

```asm
; Source    M   X   Instruction       Interpretation
80:F61C   8   8   JSL $2AF533       ; Call the bank $2A entry with the slot as direct page.
80:F620   8   8   RTS               ; Return locally to the family pass.
```

### 2A:F533

Dispatch main state by byte offset.

```asm
; Source    M   X   Instruction       Interpretation
2A:F533   8   8   LDX $01           ; Read the local main state.
2A:F535   8   8   JMP ($F538,X)     ; Jump through three bank $2A words at offsets zero, two and four.
```

### 2A:F53E

Save the previous maximum and test the approach side.

```asm
; Source    M   X   Instruction       Interpretation
2A:F53E   8   8   LDA #$02
2A:F540   8   8   STA $01           ; Select main state two before the player test.
2A:F542   8   8   REP #$20
2A:F544  16   8   LDA $1E70         ; Read the current requested camera maximum X.
2A:F547  16   8   STA $29           ; Retain it in the slot until normal completion.
2A:F549  16   8   LDA $09DD         ; Read integer player X.
2A:F54C  16   8   CMP $05           ; Compare the full word against the placed marker X.
2A:F54E  16   8   SEP #$20
2A:F550   8   8   BCC $2A:F556      ; The carry survives SEP. Only unsigned X below the marker continues into the active path.
2A:F552   8   8   JML $00DB5C       ; Equality or greater releases the slot without clearing the placement marker.
```

### 2A:F556

Check the event origin on every active visit.

```asm
; Source    M   X   Instruction       Interpretation
2A:F556   8   8   JSL $00D813       ; Compare both origin words against the expanded camera rectangle.
2A:F55A   8   8   BCC $2A:F560      ; Carry clear admits the substate.
2A:F55C   8   8   JML $00DB4B       ; An out-of-range origin rearms its placement and immediately retires the slot.
```

### 2A:F560

Select the waiting or descent handler.

```asm
; Source    M   X   Instruction       Interpretation
2A:F560   8   8   LDX $02           ; Read the unscaled local substate.
2A:F562   8   8   JMP ($F565,X)     ; Use a two-word program-bank table.
```

### 2A:F569

Trigger a fixed horizontal request and start the waterline.

```asm
; Source    M   X   Instruction       Interpretation
2A:F569   8   8   REP #$20
2A:F56B  16   8   LDA $09DD         ; Read player X as a word.
2A:F56E  16   8   CMP #$0C21        ; Compare against the fixed 3105 threshold, one pixel beyond the supplied marker.
2A:F571  16   8   BCC $2A:F59C      ; Keep waiting for unsigned X below 3105.
2A:F573  16   8   LDA #$0BA0
2A:F576  16   8   STA $1E6E         ; Set requested minimum X to $0BA0.
2A:F579  16   8   STA $1E70         ; Set requested maximum X to the same 2976 pixels.
2A:F57C  16   8   LDA $1E60         ; Read the current integer camera top.
2A:F57F  16   8   STA $1F40         ; Set the shared waterline to that value now.
2A:F582  16   8   CLC
2A:F583  16   8   ADC #$00E0        ; Add 224 with cleared carry.
2A:F586  16   8   STA $27           ; Save the fixed target in the event slot.
2A:F588  16   8   SEP #$20
2A:F58A   8   8   LDA #$02
2A:F58C   8   8   STA $02           ; Select descent on the next visit.
2A:F58E   8   8   LDX #$02          ; Pass amplitude two in X.
2A:F590   8   8   LDY #$02          ; Pass period two in Y.
2A:F592   8   8   LDA #$F0          ; Supply duration 240 in A.
2A:F594   8   8   JSL $08DFB2       ; Start the vertical shake independently of the local descent timer.
2A:F598   8   8   JML $08DCDD       ; Tail-call the player control service.
```

### 2A:F59C

Return while waiting or descending.

```asm
; Source    M   X   Instruction       Interpretation
2A:F59C  16   8   SEP #$20          ; Restore byte A before the long return.
2A:F59E   8   8   RTL
```

### 2A:F59F

Move the boundary by one per admitted descent visit.

```asm
; Source    M   X   Instruction       Interpretation
2A:F59F   8   8   REP #$21          ; Force word A and clear carry.
2A:F5A1  16   8   LDA $1F40         ; Read the live shared line. The target remains local.
2A:F5A4  16   8   ADC #$0001        ; Advance one pixel downward.
2A:F5A7  16   8   STA $1F40         ; Publish the new line before testing completion.
2A:F5AA  16   8   CMP $27
2A:F5AC  16   8   BCC $2A:F59C      ; Unsigned values below the saved target continue. Equality finishes.
2A:F5AE  16   8   LDA $29           ; Load the saved maximum.
2A:F5B0  16   8   STA $1E70         ; Restore requested maximum X only. There is no corresponding minimum write.
2A:F5B3  16   8   SEP #$20
2A:F5B5   8   8   LDA #$04
2A:F5B7   8   8   STA $01           ; Enter main state four for the next visit.
2A:F5B9   8   8   JML $08DD02       ; Tail-call the player release service.
```

### 2A:F5BD

Retire after the completed sequence.

```asm
; Source    M   X   Instruction       Interpretation
2A:F5BD   8   8   JML $00DB5C       ; Clear the local slot header without rearming the original placement.
```

### 00:D813

Determine whether the origin is outside the camera envelope.

```asm
; Source    M   X   Instruction       Interpretation
00:D813   8   8   REP #$20
00:D815  16   8   SEC
00:D816  16   8   LDA $05
00:D818  16   8   SBC $1E5D         ; Subtract integer camera X.
00:D81B  16   8   CLC
00:D81C  16   8   ADC #$0040        ; Bias the result by 64 pixels.
00:D81F  16   8   CMP #$0180
00:D822  16   8   BCS $00:D831      ; Reject X outside the half-open range from minus 64 to 320.
00:D824  16   8   SEC
00:D825  16   8   LDA $08
00:D827  16   8   SBC $1E60         ; Subtract integer camera Y.
00:D82A  16   8   CLC
00:D82B  16   8   ADC #$0040
00:D82E  16   8   CMP #$0160        ; With the same bias, the accepted Y interval runs from minus 64 to 288 exclusive.
00:D831  16   8   SEP #$20          ; Restore byte A while preserving carry.
00:D833   8   8   RTL
```

### 00:DB4B

Clear a linked placement before retirement.

```asm
; Source    M   X   Instruction       Interpretation
00:DB4B   8   8   SEP #$20
00:DB4D   8   8   REP #$10          ; Select word X for the link.
00:DB4F   8  16   LDX $0C           ; Fetch the placement pointer.
00:DB51   8  16   BEQ $00:DB5C      ; A zero link bypasses the external store.
00:DB53   8  16   PHB
00:DB54   8  16   LDA #$7E
00:DB56   8  16   PHA
00:DB57   8  16   PLB               ; Select bank $7E.
00:DB58   8  16   STZ $0000,X       ; Clear the first byte of the linked record.
00:DB5B   8  16   PLB               ; Restore the data bank.
```

### 00:DB5C

Release the slot with or without a link reset.

```asm
; Source    M   X   Instruction       Interpretation
00:DB5C   8   8   REP #$20          ; Select word stores. This code has no index-dependent instructions and can also arrive with word X.
00:DB5E  16   8   STZ $00           ; Clear the header and main state.
00:DB60  16   8   STZ $02           ; Clear the two subsequent state bytes.
00:DB62  16   8   STZ $0E           ; Clear the latch word.
00:DB64  16   8   SEP #$20          ; Restore byte A.
00:DB66   8   8   RTL
```

### 08:DCDD

First player control route with health and mode gates.

```asm
; Source    M   X   Instruction       Interpretation
08:DCDD   8   8   LDA $09FF
08:DCE0   8   8   AND #$7F          ; Mask out the high HP flag.
08:DCE2   8   8   BEQ $08:DD01      ; Zero HP skips both setup paths.
08:DCE4   8   8   LDA $0A7D
08:DCE7   8   8   BIT #$10
08:DCE9   8   8   BNE $08:DCFC      ; Bit four set selects the alternate flag-only path.
08:DCEB   8   8   LDA #$9E
08:DCED   8   8   STA $0A7B         ; Store $9E in the normal control field.
08:DCF0   8   8   LDA #$80
08:DCF2   8   8   TRB $0A7D         ; Clear mode bit seven.
08:DCF5   8   8   STA $0A46         ; Write $80 to $0A46.
08:DCF8   8   8   STZ $0A08         ; Clear $0A08.
08:DCFB   8   8   RTL
```

### 08:DCFC

Select the alternate player flag.

```asm
; Source    M   X   Instruction       Interpretation
08:DCFC   8   8   LDA #$20
08:DCFE   8   8   TSB $0A7D         ; Set mode bit five without replacing the other fields.
08:DD01   8   8   RTL               ; Return from the alternate route or zero-HP bypass.
```

### 08:DD02

Release at the normal destination.

```asm
; Source    M   X   Instruction       Interpretation
08:DD02   8   8   LDA #$80
08:DD04   8   8   STA $0A7B         ; Set the control byte to $80.
08:DD07   8   8   LDA #$80
08:DD09   8   8   TRB $0A7D         ; Clear mode bit seven.
08:DD0C   8   8   STZ $0A46         ; Clear $0A46.
08:DD0F   8   8   LDA #$20
08:DD11   8   8   TRB $0A7D         ; Clear the alternate path bit five.
08:DD14   8   8   RTL
```

### 08:DFB2

Initialize the vertical shake request.

```asm
; Source    M   X   Instruction       Interpretation
08:DFB2   8   8   PHP               ; Preserve status and use byte inputs.
08:DFB3   8   8   SEP #$30
08:DFB5   8   8   STA $1E8A         ; Set duration from A.
08:DFB8   8   8   STX $1E93         ; Set amplitude from X.
08:DFBB   8   8   STY $1E8F         ; Save the period from Y.
08:DFBE   8   8   STY $1E91         ; Initialize the period countdown to that same value.
08:DFC1   8   8   STZ $1E95         ; Start in the clear phase.
08:DFC4   8   8   LDA #$02
08:DFC6   8   8   TSB $1E88         ; Set bit one without replacing the horizontal request.
08:DFC9   8   8   PLP               ; Restore status.
```

### 08:DFCA

Return after shake setup.

```asm
; Source    M   X   Instruction       Interpretation
08:DFCA   8   8   RTL               ; The event caller resumes with byte A and indices.
```

### 00:DDDC

Read the shake request with camera direct page $1E58.

```asm
; Source    M   X   Instruction       Interpretation
00:DDDC   8   8   PHP
00:DDDD   8   8   PHD
00:DDDE   8   8   REP #$20
00:DDE0  16   8   LDA #$1E58
00:DDE3  16   8   TCD               ; Select the camera as direct page.
00:DDE4  16   8   LDX $01
00:DDE6  16   8   JSR ($DE14,X)     ; Dispatch the camera state before shake processing.
00:DDE9  16   8   LDA $30
00:DDEB  16   8   BIT #$0001
00:DDEE  16   8   BEQ $00:DDF3      ; Bit zero gates the independent horizontal branch.
00:DDF0  16   8   JSR $E104
00:DDF3  16   8   LDA $30           ; Reread the request word.
00:DDF5  16   8   BIT #$0002
00:DDF8  16   8   BEQ $00:DDFD      ; Bit one clear skips the vertical effect.
00:DDFA  16   8   JSR $E135         ; Process vertical amplitude and expiry.
00:DDFD  16   8   JSR $E166         ; Continue to the requested-bounds service.
```

### 00:E135

Decrement duration first and apply a positive displacement on the clear phase.

```asm
; Source    M   X   Instruction       Interpretation
00:E135  16   8   SEP #$20          ; Narrow A to a byte.
00:E137   8   8   DEC $32           ; Consume one duration visit.
00:E139   8   8   BEQ $00:E15F      ; A zero result immediately clears the request.
00:E13B   8   8   DEC $39           ; Decrement the period only if duration remains.
00:E13D   8   8   BNE $00:E149      ; A nonzero remainder keeps the phase.
00:E13F   8   8   LDA $3D
00:E141   8   8   EOR #$80
00:E143   8   8   STA $3D           ; Toggle the sign bit when the period expires.
00:E145   8   8   LDA $37
00:E147   8   8   STA $39           ; Reload the saved period.
00:E149   8   8   LDA $3D
00:E14B   8   8   BMI $00:E163      ; A negative phase skips addition entirely.
00:E14D   8   8   LDA $3B
00:E14F   8   8   STA $0000         ; Load the amplitude into absolute scratch.
00:E152   8   8   STZ $0001         ; Zero-extend it to a word.
00:E155   8   8   REP #$21
00:E157  16   8   LDA $08
00:E159  16   8   ADC $0000
00:E15C  16   8   STA $08           ; Add the unsigned amplitude to integer camera Y.
00:E15E  16   8   RTS
```

### 00:E15F

Clear the vertical request at expiration.

```asm
; Source    M   X   Instruction       Interpretation
00:E15F   8   8   LDA #$02
00:E161   8   8   TRB $30           ; Clear bit one only.
00:E163   8   8   REP #$20          ; Restore word A on expiry and on a skipped phase.
00:E165  16   8   RTS
```

### 08:C029

Player crossing check against the same live waterline.

```asm
; Source    M   X   Instruction       Interpretation
08:C029   8   8   REP #$20
08:C02B  16   8   LDA $1F40         ; Read the shared line as a word.
08:C02E  16   8   BEQ $08:C04E      ; A zero line disables the crossing test.
08:C030  16   8   CMP $08
08:C032  16   8   BCS $08:C043      ; Current Y at or above the waterline takes the other direction check.
08:C034  16   8   CMP $24
08:C036  16   8   BCC $08:C04E      ; With current Y below the line on screen, skip if previous Y was also below.
08:C038  16   8   SEP #$20
08:C03A   8   8   LDA #$20
08:C03C   8   8   STA $74           ; Store a 32-visit counter for the entry path.
08:C03E   8   8   LDA #$00
08:C040   8   8   JMP $C0B2         ; Pass selector zero to the common effect request.
```

### 08:C043

Test for a crossing out of the water.

```asm
; Source    M   X   Instruction       Interpretation
08:C043  16   8   CMP $24
08:C045  16   8   BCS $08:C04E      ; A previous position at or above the line is not a crossing.
08:C047  16   8   SEP #$20
08:C049   8   8   LDA #$01
08:C04B   8   8   JMP $C0B2         ; Pass selector one to the common effect request.
```

### 08:C04E

No crossing.

```asm
; Source    M   X   Instruction       Interpretation
08:C04E  16   8   SEP #$20          ; Restore byte A and return.
08:C050   8   8   RTS
```

## Sources

- `docs/levels/native-boss-doors.md`
- `MegaEDXCore/Research/mmx2-usa-runtime.json`
- `XSharp/Engine/Entities/NativeCameraBoundsControl.cs`
- `XSharp/Engine/Entities/PlayerWaterEffects.cs`
- `docs/bosses/review/bubble-crab/Terrain.md`

## Open questions

- Static analysis only. A level trace is needed to measure actual player control, camera motion and vertical shake timing, including any other actor writing the same globals. Requested camera limits can differ from the effective limits during convergence.
- The active root reruns the visibility-bound test before every substate. A rejection after starting the descent would bypass local restoration and rearm the placement. Whether that happens in ordinary play was not established. The 224-increment count assumes no wrap, no outside waterline write and continuous admission.
- The managed water-effect code consumes a dynamic line and checks the same crossing rule. The Bubble Crab room uses a separate varying-water controller. This review does not establish a dedicated managed implementation of this earlier fixed descent.
