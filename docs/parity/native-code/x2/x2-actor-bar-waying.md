# X2 — Bar Waying linkage, contact and destruction

X2 USA SHA-1 637079014421563283CDED6AEAA0604597B2E33C. Type 3 ID $1B calls $04:94C4. Among 13 packaged event streams, stage 00 records 19, 25 and 28 and stage 04 record 23 all use $82, the inverted sentry. A successful deployment therefore creates subtype $84 in another $40-byte slot with reciprocal WRAM offsets. While the tip travels, the body picks one of six rectangles using the tip's eight-bit distance and orientation. A locked tip uses a narrow damage descriptor followed by a broad blocking descriptor. Its owner check comes after these contact calls. Body and locked tip each load their own 60-update destruction counters. The terminal body request uses row nine, where only random byte $FF reaches the type 0 ID $02, parameter $02 allocation attempt. All of these are static paths, without new gameplay capture.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 3 actor, $0D18+$40*i for i=0 through 14 | +$00 | 1 | Leading activity byte. A locked tip checks it only after testing the owner's lifecycle. | `00:D1C9`, `04:9671`, `04:9826` |
| Type 3 actor, $0D18+$40*i for i=0 through 14 | +$01 | 1 | Even lifecycle offset. Bodies use $00, $02 and $04. Tips use $00, $02, $04, $06 and $08. | `04:94D3`, `04:955B`, `04:974B`, `04:9790`, `04:97B3`, `04:97D1`, `04:9814`, `04:981F` |
| Type 3 actor, $0D18+$40*i for i=0 through 14 | +$02 | 1 | Body action byte offset. The five words select left, watch, right, deployment and reverse. | `04:94EE`, `04:9535`, `04:95B8`, `04:98C0` |
| Type 3 actor, $0D18+$40*i for i=0 through 14 | +$03 | 1 | Local action substate. During deployment it advances from zero through two and four to six. | `04:94E6`, `04:9640`, `04:965F`, `04:96AB`, `04:96F8`, `04:98C2` |
| Type 3 actor, $0D18+$40*i for i=0 through 14 | +$05 | 2 | Integer X in pixels, copied into the child without a new fractional value. | `04:9567`, `04:95A7`, `04:9694`, `04:9696`, `04:9896` |
| Type 3 actor, $0D18+$40*i for i=0 through 14 | +$08 | 2 | Integer Y. The child starts 48 pixels above the normal body or below the inverted one. | `04:968F`, `04:9691`, `08:E056` |
| Type 3 actor, $0D18+$40*i for i=0 through 14 | +$0A | 1 | Event ID $1B for both records. | `00:D221`, `04:9676` |
| Type 3 actor, $0D18+$40*i for i=0 through 14 | +$0B | 1 | The low nibble indexes three words directly. Upper flags survive synthesis of subtype four. Bit 7 selects inverted geometry. | `04:94C4`, `04:94E8`, `04:94F0`, `04:9679`, `04:967F`, `04:975E` |
| Type 3 actor, $0D18+$40*i for i=0 through 14 | +$0F | 1 | Opening reads bit 7 of the current script flags. Tip latch reads bit 6 before the animation advance. | `04:9661`, `04:97BE` |
| Type 3 actor, $0D18+$40*i for i=0 through 14 | +$11 | 1 | Actor flags. Byte BIT tests bit 7 directly, while a word BIT at +$10 tests the same bit via N. | `04:94F4`, `04:951F`, `04:96CF`, `04:9744`, `04:9747`, `04:9764`, `04:9774`, `04:97E1`, `04:97F5` |
| Type 3 actor, $0D18+$40*i for i=0 through 14 | +$1A | 2 | Signed horizontal 8.8 velocity. Patrol stores minus or plus $0100. | `04:95CF`, `04:95E6`, `04:95FA`, `04:9600`, `04:964F` |
| Type 3 actor, $0D18+$40*i for i=0 through 14 | +$1C | 2 | Signed vertical 8.8 velocity. Positive native speed moves upward. The tip stops on either vertical terrain bit. | `04:9651`, `04:977E`, `04:97AD`, `04:97AF` |
| Type 3 actor, $0D18+$40*i for i=0 through 14 | +$20 | 2 | Current short rectangle pointer under DBR=$06. The locked tip swaps this pointer between damaging and blocking checks. | `04:950F`, `04:96DE`, `04:9780`, `04:97E8`, `04:97FC`, `01:D89A` |
| Type 3 actor, $0D18+$40*i for i=0 through 14 | +$26 | 1 | Contact byte two on both initializers. Body sets zero on observing the latch. A stored value alone does not imply a contact call during flight. | `04:9502`, `04:96ED`, `04:9768`, `08:D963` |
| Type 3 actor, $0D18+$40*i for i=0 through 14 | +$27 | 1 | Body starts at 21. Body and tip add six separately with byte arithmetic. The body masks bit 7 when checking for death. | `04:94FE`, `04:9553`, `04:96F2`, `04:96F4`, `04:97C8`, `04:97CD` |
| Type 3 actor, $0D18+$40*i for i=0 through 14 | +$28 | 1 | Weapon response selector three for this actor. It addresses the same row as selector four. | `04:94E4`, `08:DAB2` |
| Type 3 actor, $0D18+$40*i for i=0 through 14 | +$29 | 2 | Signed X and Y probe bytes. Test both horizontal offsets, plus and minus 18, using the placement-dependent vertical offset. | `04:9612`, `04:9616`, `04:9622`, `04:9626` |
| Type 3 actor, $0D18+$40*i for i=0 through 14 | +$2B | 1 | Contact bits. Body uses the low two for walls and tip uses mask $0C for vertical contact. | `04:9630`, `04:97A7` |
| Type 3 actor, $0D18+$40*i for i=0 through 14 | +$33 | 1 | Cached bits masked with $0E and merged into the displayed flags during active and dying states. | `04:94FA`, `04:9531`, `04:96FE` |
| Type 3 actor, $0D18+$40*i for i=0 through 14 | +$34 | 1 | Nonzero skips patrol rerolls. Initialization derives it from the body subtype, and deployment increments it. | `04:94EC`, `04:9542`, `04:9655` |
| Type 3 actor, $0D18+$40*i for i=0 through 14 | +$35 | 1 | Per-slot timer. Body decisions use one then sixteen. Destruction uses sixty, separately on the body and locked tip. | `04:9529`, `04:953A`, `04:9540`, `04:955F`, `04:9702`, `04:9823`, `04:9832` |
| Type 3 actor, $0D18+$40*i for i=0 through 14 | +$36 | 1 | Signed support displacement of 24 pixels or minus 24 pixels. | `04:9525`, `04:9614`, `04:9624` |
| Type 3 actor, $0D18+$40*i for i=0 through 14 | +$37 | 2 | Reciprocal slot base address in low WRAM. No generation counter is checked. | `04:969C`, `04:969F`, `04:96B8`, `04:9742`, `04:9812` |
| Type 3 actor, $0D18+$40*i for i=0 through 14 | +$39 | 2 | Unsigned extension in 8.8 units. Each travel update adds $0380 with word wrap. The body and effect calculations read the integral byte at +$3A. | `04:976C`, `04:9796`, `04:979B`, `04:96BD`, `04:983C` |
| Type 3 actor, $0D18+$40*i for i=0 through 14 | +$3B | 1 | A nonzero value suppresses the body's local destruction request after successful deployment. | `04:9517`, `04:96AD`, `04:9706` |
| WRAM | $09CC | 1 | Shared update counter. Odd values suppress the dying display service. Effect requests additionally test the low three bits. | `04:9729`, `04:9881`, `08:E123` |
| ROM $06:C541 | +$00 | 12 | Six words for horizontal half-width 12. Vertical half-heights 16, 32 and 48 use center Y offsets 0, -16 and -32 upright or 0, +16 and +32 inverted. | `04:96DB` |
| ROM $06:C589 | +$00 | 20 | Two ten-byte broad descriptors at $C589 and $C593. First rectangle offsets are (0,-8) and (0,+8), half-width 12, half-heights 55 and 56 respectively. | `04:9771`, `04:977B`, `04:97F2`, `04:97F9` |
| ROM $06:C59D | +$00 | 10 | Two five-byte narrow descriptors. Both have half-width 4 and half-height 56, with Y offset -8 or +8. | `04:97DE`, `04:97E5` |
| ROM $06:C5A7 | +$00 | 82 | Decision bytes span the table through index 81. The four horizontal rows begin at 1, 17, 32 and 49. The obstacle path uses 66 through 81 inclusive, with nine opens and seven reversals. The reviewed selections skip 0 and 65. | `04:98BD` |
| ROM $06:F3A4 | +$06 | 2 | Selector three contains displacement $0124. Add it to $F3A4 before indexing the byte row at $F4C8. | `08:DAB9`, `08:DAD4` |
| ROM $06:B096 | +$48 | 8 | Row nine contains weights $FF and $01 followed by six zeros. Unsigned subtraction stops at the first borrow. | `04:9735`, `08:E000` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:FBC4` | `E5 FC` | `00` | `00:FCE5` | `00:D225` | Program-bank word at $FB8E plus twice ID $1B. |
| `04:94CD` | `D3 94` | `04` | `04:94D3` | `04:94C9` | Subtype zero enters the patrol body. |
| `04:94CF` | `D3 94` | `04` | `04:94D3` | `04:94C9` | Subtype two shares the body, initializing watch mode. |
| `04:94D1` | `40 97` | `04` | `04:9740` | `04:94C9` | Subtype four enters the linked extension. |
| `04:94D8` | `DE 94` | `04` | `04:94DE` | `04:94D5` | Initialize and fall through to the first action. |
| `04:94DA` | `31 95` | `04` | `04:9531` | `04:94D5` | Active body repeats here. |
| `04:94DC` | `FE 96` | `04` | `04:96FE` | `04:94D5` | Body destruction entry. |
| `04:9584` | `C1 95` | `04` | `04:95C1` | `04:9537` | Action zero enters left travel. |
| `04:9586` | `8E 95` | `04` | `04:958E` | `04:9537` | Action two enters sentry behavior. |
| `04:9588` | `D8 95` | `04` | `04:95D8` | `04:9537` | Action four enters right travel. |
| `04:958A` | `40 96` | `04` | `04:9640` | `04:9537` | Action six commits to deployment. |
| `04:958C` | `EF 95` | `04` | `04:95EF` | `04:9537` | Action eight reverses velocity. |
| `04:9593` | `97 95` | `04` | `04:9597` | `04:9590` | Watch initialization. |
| `04:9595` | `A1 95` | `04` | `04:95A1` | `04:9590` | Repeated watch comparison. |
| `04:95C6` | `CA 95` | `04` | `04:95CA` | `04:95C3` | One-time leftward speed load. |
| `04:95C8` | `08 96` | `04` | `04:9608` | `04:95C3` | Shared repeated step. |
| `04:95DD` | `E1 95` | `04` | `04:95E1` | `04:95DA` | One-time rightward speed load. |
| `04:95DF` | `08 96` | `04` | `04:9608` | `04:95DA` | Shared repeated step. |
| `04:95F4` | `F8 95` | `04` | `04:95F8` | `04:95F1` | Negate speed before advancing. |
| `04:95F6` | `08 96` | `04` | `04:9608` | `04:95F1` | Shared repeated step. |
| `04:9645` | `4D 96` | `04` | `04:964D` | `04:9642` | Start opening. |
| `04:9647` | `61 96` | `04` | `04:9661` | `04:9642` | Poll the final pose and retry allocation. |
| `04:9649` | `B6 96` | `04` | `04:96B6` | `04:9642` | Read extension distance and state. |
| `04:964B` | `FD 96` | `04` | `04:96FD` | `04:9642` | Stable linked body, no local action. |
| `04:9750` | `5A 97` | `04` | `04:975A` | `04:974D` | Initialize the tip. |
| `04:9752` | `94 97` | `04` | `04:9794` | `04:974D` | Move to vertical contact. |
| `04:9754` | `BE 97` | `04` | `04:97BE` | `04:974D` | Wait for the latch flag. |
| `04:9756` | `DC 97` | `04` | `04:97DC` | `04:974D` | Run linked contact and check owner. |
| `04:9758` | `32 98` | `04` | `04:9832` | `04:974D` | Advance the separate destruction delay. |
| `06:C541` | `4D C5` | `06` | `06:C54D` | `04:96DB` | Normal short body. |
| `06:C543` | `57 C5` | `06` | `06:C557` | `04:96DB` | Normal medium body. |
| `06:C545` | `61 C5` | `06` | `06:C561` | `04:96DB` | Normal tall body. |
| `06:C547` | `6B C5` | `06` | `06:C56B` | `04:96DB` | Inverted short body. |
| `06:C549` | `75 C5` | `06` | `06:C575` | `04:96DB` | Inverted medium body. |
| `06:C54B` | `7F C5` | `06` | `06:C57F` | `04:96DB` | Inverted tall body. |
| `08:E00D` | `35 E0` | `08` | `08:E035` | `08:E00A` | Row nine outcome zero returns without allocation. |
| `08:E00F` | `2A E0` | `08` | `08:E02A` | `08:E00A` | Row nine outcome one requests a type 0 child. |
| `00:FCE6` | `C4 94 04` | encoded | `04:94C4` | `00:FCE5` | ID $1B long call into the actor bank. |
| `04:966C` | `E5 DA 00` | encoded | `00:DAE5` | `04:966B` | Use the same fifteen-slot pool as the body. |
| `04:97ED` | `52 D7 08` | encoded | `08:D752` | `04:97EC` | The damage pass uses the narrow rectangle. |
| `04:9801` | `22 D8 01` | encoded | `01:D822` | `04:9800` | The solid response uses the broad rectangle. |
| `04:9805` | `51 D6 08` | encoded | `08:D651` | `04:9804` | Recheck the broad rectangle after correction. |
| `04:9738` | `F5 DF 08` | encoded | `08:DFF5` | `04:9737` | Choose an outcome from weighted row nine. |
| `08:E02D` | `36 E0` | `08` | `08:E036` | `08:E02C` | Preselected parameter two enters allocation. |
| `08:E03C` | `7D DA 00` | encoded | `00:DA7D` | `08:E03B` | Search the separate type 0 pool. |
| `04:98B4` | `42 CB 08` | encoded | `08:CB42` | `04:98B3` | Preserve the carry of the decision calculation. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:D1C1

Walk the ordinary type 3 actor pool.

```asm
; Source    M   X   Instruction       Interpretation
00:D1C1   8   8   REP #$20
00:D1C3  16   8   LDA #$0D18        ; First slot is $0D18.
00:D1C6  16   8   TCD               ; Make the current slot the direct page.
00:D1C7  16   8   SEP #$30          ; Force byte registers.
00:D1C9   8   8   LDA $00
00:D1CB   8   8   BEQ $00:D1D0      ; Skip an inactive actor.
00:D1CD   8   8   JSR $D211         ; Enter the ordinary actor dispatcher.
00:D1D0   8   8   LDA $1F27
00:D1D3   8   8   BNE $00:D1FE      ; A nonzero gate diverts the pass.
00:D1D5   8   8   REP #$21
00:D1D7  16   8   TDC
00:D1D8  16   8   ADC #$0040        ; Step by $40 bytes.
00:D1DB  16   8   CMP #$10D8        ; Compare against the exclusive end of the fifteen-slot pool.
00:D1DE  16   8   BCC $00:D1C6      ; A later free slot activated by this actor may be visited this pass.
00:D1E0  16   8   SEP #$30
00:D1E2   8   8   RTS
```

### 00:D211

Enter through the actor ID table.

```asm
; Source    M   X   Instruction       Interpretation
00:D211   8   8   REP #$20
00:D213  16   8   LDA $05
00:D215  16   8   STA $22           ; Save previous integer X.
00:D217  16   8   LDA $08
00:D219  16   8   STA $24           ; Save previous integer Y.
00:D21B  16   8   SEP #$20          ; Restore byte A.
00:D21D   8   8   LDA #$80
00:D21F   8   8   TRB $0E           ; Clear bit 7 of the activity flags.
00:D221   8   8   LDA $0A           ; Load $1B for both body and tip.
00:D223   8   8   ASL A             ; Double it to make byte offset $36.
00:D224   8   8   TAX
00:D225   8   8   JMP ($FB8E,X)     ; Use the bank-zero word table at $FB8E.
```

### 00:FCE5

Long-call veneer for ID $1B.

```asm
; Source    M   X   Instruction       Interpretation
00:FCE5   8   8   JSL $0494C4       ; Call the shared body and extension root.
00:FCE9   8   8   RTS               ; Return to the slot pass.
```

### 04:94C4

Route by parameter, with no local range check.

```asm
; Source    M   X   Instruction       Interpretation
04:94C4   8   8   LDA $0B
04:94C6   8   8   AND #$0F          ; The low nibble is already a byte offset.
04:94C8   8   8   TAX
04:94C9   8   8   JSR ($94CD,X)     ; Offsets zero and two share a body. Four selects the tip.
04:94CC   8   8   RTL               ; Return to the ID veneer.
```

### 04:94D3

Select body initialization, activity or destruction.

```asm
; Source    M   X   Instruction       Interpretation
04:94D3   8   8   LDX $01           ; Read the body lifecycle offset.
04:94D5   8   8   JMP ($94D8,X)     ; Index three program-bank words.
```

### 04:94DE

Initialize body state and immediately execute the selected action.

```asm
; Source    M   X   Instruction       Interpretation
04:94DE   8   8   JSL $00DA22       ; Apply common actor defaults, including state two.
04:94E2   8   8   LDA #$03
04:94E4   8   8   STA $28           ; Select damage row three.
04:94E6   8   8   STZ $03           ; Start at substate zero.
04:94E8   8   8   LDA $0B
04:94EA   8   8   AND #$0F
04:94EC   8   8   STA $34           ; Preserve the initial low nibble as a reroll inhibit.
04:94EE   8   8   STA $02           ; The same byte selects patrol or watch.
04:94F0   8   8   LDA $0B
04:94F2   8   8   AND #$F0
04:94F4   8   8   TSB $11           ; Merge the parameter's upper nibble into the actor flags.
04:94F6   8   8   LDA $11
04:94F8   8   8   AND #$0E
04:94FA   8   8   STA $33           ; Cache bits 1 through 3.
04:94FC   8   8   LDA #$15
04:94FE   8   8   STA $27           ; Start with 21 health.
04:9500   8   8   LDA #$02
04:9502   8   8   STA $26           ; Initialize contact damage to two.
04:9504   8   8   LDA #$06
04:9506   8   8   STA $12           ; Set presentation selector six.
04:9508   8   8   STZ $2F
04:950A   8   8   REP #$20          ; Use word stores for descriptor and motion.
04:950C  16   8   LDA #$C537
04:950F  16   8   STA $20           ; Initial descriptor is DBR:$C537.
04:9511  16   8   STZ $1A
04:9513  16   8   STZ $1C
04:9515  16   8   STZ $39           ; Clear extension scratch.
04:9517  16   8   STZ $3B           ; Clear the deployment flag and adjacent byte.
04:9519  16   8   STZ $3C           ; This word store overlaps the preceding clear by one byte.
04:951B  16   8   SEP #$20
04:951D   8   8   LDA #$18
04:951F   8   8   BIT $11           ; Test vertical inversion in bit 7.
04:9521   8   8   BPL $04:9525      ; Normal orientation retains positive 24.
04:9523   8   8   LDA #$E8
04:9525   8   8   STA $36           ; Save the signed support offset.
04:9527   8   8   LDA #$01
04:9529   8   8   STA $35           ; First decision is due on this update.
04:952B   8   8   LDA #$05
04:952D   8   8   JSL $08C690       ; Request the initial sequence.
04:9531   8   8   LDA $33           ; Repeat-state entry restores the cached bits.
04:9533   8   8   TSB $11
04:9535   8   8   LDX $02           ; Read the selected action offset.
04:9537   8   8   JSR ($9584,X)     ; Call through the five-word action table before the decision timer.
```

### 04:953A

Reroll after action processing, then evaluate damage and distance.

```asm
; Source    M   X   Instruction       Interpretation
04:953A   8   8   DEC $35           ; The timer is decremented even on deployment or watch actions.
04:953C   8   8   BNE $04:9549      ; A nonzero result skips selection.
04:953E   8   8   LDA #$10
04:9540   8   8   STA $35           ; Reload sixteen.
04:9542   8   8   LDA $34
04:9544   8   8   BNE $04:9549      ; Watch and committed deployment suppress the random choice.
04:9546   8   8   JSR $9892         ; Otherwise replace the action using the direction-sensitive table.
04:9549   8   8   JSL $08D79A       ; Scan candidate player weapons.
04:954D   8   8   BEQ $04:9561      ; Zero result skips the damage response.
04:954F   8   8   LDA #$0E
04:9551   8   8   TRB $11           ; Temporarily clear bits 1 through 3.
04:9553   8   8   LDA $27
04:9555   8   8   AND #$7F          ; Mask off the health flag.
04:9557   8   8   BNE $04:9561      ; Surviving health skips the destruction transition.
04:9559   8   8   LDA #$04
04:955B   8   8   STA $01           ; Select destruction state four.
04:955D   8   8   LDA #$3C
04:955F   8   8   STA $35           ; Start a sixty-call counter, before the distance check.
04:9561   8   8   REP #$20
04:9563  16   8   LDA $09DD         ; Read integer player X.
04:9566  16   8   SEC
04:9567  16   8   SBC $05           ; Subtract body X.
04:9569  16   8   BPL $04:956F      ; A negative difference is converted to its magnitude.
04:956B  16   8   EOR #$FFFF
04:956E  16   8   INC A
04:956F  16   8   CMP #$0180        ; Compare against 384 pixels.
04:9572  16   8   SEP #$20
04:9574   8   8   BMI $04:957B      ; For ordinary map distances, values below 384 keep this actor.
04:9576   8   8   JSL $00DB4B       ; A distant actor rearms its source and retires immediately, even on a lethal update.
04:957A   8   8   RTS
```

### 04:957B

Continue ordinary contact handling.

```asm
; Source    M   X   Instruction       Interpretation
04:957B   8   8   JSL $08D752       ; Attempt player or vehicle contact with the current descriptor.
04:957F   8   8   JSL $00D834       ; Submit the actor to the visibility and display service.
04:9583   8   8   RTS
```

### 04:958E

Sentry action dispatch.

```asm
; Source    M   X   Instruction       Interpretation
04:958E   8   8   LDX $03           ; Index its two local states.
04:9590   8   8   JMP ($9593,X)     ; Choose entry or repeated observation.
```

### 04:9597

Arm deployment only inside the watch radius.

```asm
; Source    M   X   Instruction       Interpretation
04:9597   8   8   LDA #$00
04:9599   8   8   JSL $08C690       ; Select the waiting sequence.
04:959D   8   8   LDA #$02
04:959F   8   8   STA $03           ; Repeat at the distance check.
04:95A1   8   8   REP #$20
04:95A3  16   8   LDA $09DD
04:95A6  16   8   SEC
04:95A7  16   8   SBC $05           ; Subtract body X from player X.
04:95A9  16   8   BPL $04:95AF      ; Keep nonnegative differences.
04:95AB  16   8   EOR #$FFFF
04:95AE  16   8   INC A
04:95AF  16   8   CMP #$0070        ; Compare the magnitude with 112.
04:95B2  16   8   SEP #$20
04:95B4   8   8   BPL $04:95BC      ; Equality remains in watch mode.
04:95B6   8   8   LDA #$06
04:95B8   8   8   STA $02           ; Request the opening action.
04:95BA   8   8   STZ $03           ; Clear its substate.
04:95BC   8   8   JSL $08C673       ; Advance the current script before returning.
04:95C0   8   8   RTS
```

### 04:95C1

Left action dispatch.

```asm
; Source    M   X   Instruction       Interpretation
04:95C1   8   8   LDX $03
04:95C3   8   8   JMP ($95C6,X)     ; A common repeat state is shared with right and reverse.
```

### 04:95CA

Enter leftward travel.

```asm
; Source    M   X   Instruction       Interpretation
04:95CA   8   8   REP #$20
04:95CC  16   8   LDA #$FF00
04:95CF  16   8   STA $1A           ; Store minus one pixel per update in 8.8 units.
04:95D1  16   8   SEP #$20
04:95D3   8   8   LDA #$02
04:95D5   8   8   STA $03           ; Request integration on the next call.
04:95D7   8   8   RTS
```

### 04:95D8

Right action dispatch.

```asm
; Source    M   X   Instruction       Interpretation
04:95D8   8   8   LDX $03
04:95DA   8   8   JMP ($95DD,X)     ; Use the right initializer or common step.
```

### 04:95E1

Enter rightward travel.

```asm
; Source    M   X   Instruction       Interpretation
04:95E1   8   8   REP #$20
04:95E3  16   8   LDA #$0100
04:95E6  16   8   STA $1A           ; Store plus one pixel per update.
04:95E8  16   8   SEP #$20
04:95EA   8   8   LDA #$02
04:95EC   8   8   STA $03           ; Defer the first displacement.
04:95EE   8   8   RTS
```

### 04:95EF

Reversal dispatch.

```asm
; Source    M   X   Instruction       Interpretation
04:95EF   8   8   LDX $03
04:95F1   8   8   JMP ($95F4,X)     ; Select one-time negation or the common step.
```

### 04:95F8

Reversal falls into motion immediately. Both supports must be present.

```asm
; Source    M   X   Instruction       Interpretation
04:95F8   8   8   REP #$20
04:95FA  16   8   LDA $1A
04:95FC  16   8   EOR #$FFFF        ; Two's-complement the stored horizontal speed.
04:95FF  16   8   INC A
04:9600  16   8   STA $1A           ; Save the new direction.
04:9602  16   8   SEP #$20
04:9604   8   8   LDA #$02
04:9606   8   8   STA $03           ; Resume at the common step next time.
04:9608   8   8   JSL $00D9AF       ; Integrate both coordinates.
04:960C   8   8   JSL $08CD5E       ; Apply terrain collision processing.
04:9610   8   8   LDA #$12
04:9612   8   8   STA $29           ; Sample at horizontal offset plus 18.
04:9614   8   8   LDA $36
04:9616   8   8   STA $2A           ; Supply the signed vertical offset.
04:9618   8   8   JSL $08CB5C       ; Query the first support.
04:961C   8   8   CMP #$00
04:961E   8   8   BEQ $04:9636      ; Zero chooses the obstacle row.
04:9620   8   8   LDA #$EE
04:9622   8   8   STA $29           ; Sample at horizontal offset minus 18.
04:9624   8   8   LDA $36
04:9626   8   8   STA $2A
04:9628   8   8   JSL $08CB5C       ; Query the second support.
04:962C   8   8   CMP #$00
04:962E   8   8   BEQ $04:9636      ; Zero also chooses the obstacle row.
04:9630   8   8   LDA $2B
04:9632   8   8   AND #$03          ; Check both wall bits.
04:9634   8   8   BEQ $04:963B      ; Clear bits with both supports bypass the reroll.
04:9636   8   8   LDX #$41          ; Use base $41. CMP against zero left carry set on both routes.
04:9638   8   8   JSR $98AE         ; Add the random nibble and carry, reaching offsets $42 through $51.
04:963B   8   8   JSL $08C673       ; Advance the walking sequence.
04:963F   8   8   RTS
```

### 04:9640

Deployment dispatch.

```asm
; Source    M   X   Instruction       Interpretation
04:9640   8   8   LDX $03
04:9642   8   8   JMP ($9645,X)     ; Index four words for opening, retry, extension and completion.
```

### 04:964D

Stop motion and wait until the opening script permits allocation.

```asm
; Source    M   X   Instruction       Interpretation
04:964D   8   8   REP #$20
04:964F  16   8   STZ $1A           ; Stop horizontal movement.
04:9651  16   8   STZ $1C           ; Stop vertical movement.
04:9653  16   8   SEP #$20
04:9655   8   8   INC $34           ; Inhibit periodic patrol changes.
04:9657   8   8   LDA #$01
04:9659   8   8   JSL $08C690       ; Select the opening sequence.
04:965D   8   8   LDA #$02
04:965F   8   8   STA $03           ; Save retry substate two.
04:9661   8   8   LDA $0F           ; Read current record flags before advancement.
04:9663   8   8   BPL $04:96AF      ; With bit 7 clear take the ordinary advance tail.
04:9665   8   8   LDA #$70
04:9667   8   8   JSL $00851E       ; Issue the command before checking availability.
04:966B   8   8   JSL $00DAE5       ; Search the type 3 pool. Return with byte A and word indexes.
```

### 04:966F

Allocate one linked extension or retry without advancing the deployment state.

```asm
; Source    M   X   Instruction       Interpretation
04:966F   8  16   BNE $04:96AF      ; A failed allocation branches past every child write.
04:9671   8  16   INC $0000,X       ; Mark the free slot active.
04:9674   8  16   LDA #$1B
04:9676   8  16   STA $000A,X       ; Give the extension the same event ID.
04:9679   8  16   LDA $0B
04:967B   8  16   AND #$F0          ; Keep the high nibble of the placement parameter.
04:967D   8  16   ORA #$04          ; Force the internal subtype to four.
04:967F   8  16   STA $000B,X       ; Inverted sentry parameter $82 therefore yields $84.
04:9682   8  16   REP #$20          ; Use word A with the slot address still in X.
04:9684  16  16   LDA #$0030
04:9687  16  16   BIT $10           ; Word BIT reads the sign bit of +$11.
04:9689  16  16   BPL $04:968E      ; Upright bodies retain positive 48 when bit 7 of +$11 is clear.
04:968B  16  16   LDA #$FFD0        ; Inverted bodies use negative 48. The tip starts above its parent.
04:968E  16  16   CLC
04:968F  16  16   ADC $08
04:9691  16  16   STA $0008,X       ; Store the vertically displaced integer coordinate.
04:9694  16  16   LDA $05
04:9696  16  16   STA $0005,X       ; Copy integer X without a horizontal offset.
04:9699  16  16   STZ $1A
04:969B  16  16   TDC               ; Obtain the parent slot address from D.
04:969C  16  16   STA $0037,X       ; Store the parent address in the child's link.
04:969F  16  16   STX $37           ; The parent's reciprocal link receives the child address.
04:96A1  16  16   SEP #$30          ; Normalize both widths.
04:96A3   8   8   LDA #$02
04:96A5   8   8   JSL $08C690       ; Select the body deployment sequence.
04:96A9   8   8   LDA #$04
04:96AB   8   8   STA $03           ; Enter distance tracking.
04:96AD   8   8   INC $3B           ; A successful allocation suppresses the body's own destruction requests.
04:96AF   8   8   SEP #$10          ; Normalize X on both retry and success paths.
04:96B1   8   8   JSL $08C673       ; Advance the script even on retry.
04:96B5   8   8   RTS
```

### 04:96B6

Select the extension rectangle and transfer contact exactly once.

```asm
; Source    M   X   Instruction       Interpretation
04:96B6   8   8   REP #$10          ; Use a full WRAM offset in X and a word Y table offset.
04:96B8   8  16   LDX $37           ; Load the child link.
04:96BA   8  16   LDY #$0000
04:96BD   8  16   LDA $003A,X       ; Read the high byte of the child's 8.8 extension accumulator.
04:96C0   8  16   CMP #$1C          ; Compare as a byte and branch on N rather than borrow.
04:96C2   8  16   BMI $04:96CE      ; Differences with bit 7 set choose the short rectangle, including inputs $9C through $FF.
04:96C4   8  16   LDY #$0002        ; Intermediate offset two.
04:96C7   8  16   CMP #$3C          ; Compare the remaining inputs against sixty.
04:96C9   8  16   BMI $04:96CE      ; Values $1C through $3B keep the medium rectangle.
04:96CB   8  16   LDY #$0004        ; Values $3C through $9B select the tall rectangle.
04:96CE   8  16   TYA
04:96CF   8  16   BIT $11           ; Bit 7 of the body flags selects the inverted group.
04:96D1   8  16   BPL $04:96D6      ; Normal orientation uses offsets zero, two or four.
04:96D3   8  16   CLC
04:96D4   8  16   ADC #$06          ; Inversion adds six to the byte offset.
04:96D6   8  16   SEP #$10          ; Reduce indexes to a byte for the table lookup.
04:96D8   8   8   TAX
04:96D9   8   8   REP #$20
04:96DB  16   8   LDA $C541,X       ; Load the rectangle pointer under DBR=$06.
04:96DE  16   8   STA $20           ; Install it before processing contact.
04:96E0  16   8   SEP #$20
04:96E2   8   8   REP #$10
04:96E4   8  16   LDX $37           ; Reload the full linked slot address.
04:96E6   8  16   LDA $0001,X       ; Read the tip lifecycle state.
04:96E9   8  16   CMP #$06
04:96EB   8  16   BNE $04:96FA      ; Only a tip already in state six completes this transition.
04:96ED   8  16   STZ $26           ; Disable body contact damage.
04:96EF   8  16   LDA #$06
04:96F1   8  16   CLC
04:96F2   8  16   ADC $27           ; Add six to the existing health byte without masking it.
04:96F4   8  16   STA $27           ; Write the augmented body health.
04:96F6   8  16   LDA #$06
04:96F8   8  16   STA $03           ; Substate six leaves the body on the shared inert return.
04:96FA   8  16   SEP #$10          ; Restore byte indexes.
04:96FC   8   8   RTS
```

### 04:96FD

Completed deployment.

```asm
; Source    M   X   Instruction       Interpretation
04:96FD   8   8   RTS               ; The outer body update still runs weapon, distance and contact logic.
```

### 04:96FE

Body destruction before the terminal call.

```asm
; Source    M   X   Instruction       Interpretation
04:96FE   8   8   LDA $33
04:9700   8   8   TSB $11           ; Restore the cached flag bits.
04:9702   8   8   DEC $35           ; Decrement the body-specific counter first.
04:9704   8   8   BEQ $04:9735      ; Zero reaches terminal drop selection and retirement.
04:9706   8   8   LDA $3B           ; Test whether the extension was allocated.
04:9708   8   8   BNE $04:9729      ; A deployed body skips the local effect request.
04:970A   8   8   REP #$20
04:970C  16   8   STZ $0000         ; Set the horizontal offset to zero.
04:970F  16   8   STZ $0002         ; Set the vertical offset to zero.
04:9712  16   8   LDA #$0008
04:9715  16   8   STA $0004         ; Supply the horizontal random mask $0008.
04:9718  16   8   LDA #$0010
04:971B  16   8   STA $0006         ; Supply the vertical random mask $0010.
04:971E  16   8   SEP #$20
04:9720   8   8   LDA #$07
04:9722   8   8   STA $0008         ; Use update mask seven.
04:9725   8   8   JSL $08E10B       ; Enter the gated effect service.
04:9729   8   8   LDA $09CC         ; Read the shared update counter.
04:972C   8   8   AND #$01
04:972E   8   8   BNE $04:9734      ; Skip the display call on odd values.
04:9730   8   8   JSL $00D834       ; Process visibility on even values.
04:9734   8   8   RTS
```

### 04:9735

Body destruction expires on call sixty.

```asm
; Source    M   X   Instruction       Interpretation
04:9735   8   8   LDA #$09          ; Request weighted row nine.
04:9737   8   8   JSL $08DFF5       ; The selected service can attempt a pickup allocation.
04:973B   8   8   JSL $00DB4B       ; Clear the source link status when present and retire the body.
04:973F   8   8   RTS
```

### 04:9740

Tip lifecycle dispatch starts with an unguarded owner read.

```asm
; Source    M   X   Instruction       Interpretation
04:9740   8   8   REP #$10          ; Widen indexes for the link.
04:9742   8  16   LDX $37           ; Read the saved owner slot offset.
04:9744   8  16   LDA $0011,X       ; Read owner flags before any owner lifetime check.
04:9747   8  16   STA $11           ; Copy them into the tip. The initializer subsequently loads actor defaults.
04:9749   8  16   SEP #$10          ; Return to byte indexes.
04:974B   8   8   LDX $01           ; Select the tip lifecycle offset.
04:974D   8   8   JMP ($9750,X)     ; Dispatch one of five program-bank words.
```

### 04:975A

Initialize the tip and move on the same invocation.

```asm
; Source    M   X   Instruction       Interpretation
04:975A   8   8   JSL $00DA22       ; Apply common actor defaults.
04:975E   8   8   LDA $0B
04:9760   8   8   AND #$F0          ; Keep the high parameter nibble.
04:9762   8   8   ORA $11
04:9764   8   8   STA $11           ; Combine orientation with the initialized flags.
04:9766   8   8   LDA #$02
04:9768   8   8   STA $26           ; Store contact value two. The linked contact service is only called in state six.
04:976A   8   8   REP #$30          ; Widen A and both indexes.
04:976C  16  16   STZ $39           ; Reset the unsigned 8.8 distance accumulator.
04:976E  16  16   LDX #$0380        ; Prepare positive native speed $0380.
04:9771  16  16   LDA #$C589        ; Prepare the normal broad rectangle.
04:9774  16  16   BIT $10           ; Test inversion in the high flag byte.
04:9776  16  16   BPL $04:977E      ; Noninverted travel uses positive native velocity, subtracted from Y.
04:9778  16  16   LDX #$FC80        ; Inverted travel uses minus $0380.
04:977B  16  16   LDA #$C593        ; Use the inverted broad rectangle.
04:977E  16  16   STX $1C           ; Store the signed speed word.
04:9780  16  16   STA $20           ; Install the descriptor.
04:9782  16  16   SEP #$30          ; Restore byte registers.
04:9784   8   8   LDA #$08
04:9786   8   8   STA $12
04:9788   8   8   LDA #$03
04:978A   8   8   JSL $08C690       ; Select the travel sequence.
04:978E   8   8   LDA #$02
04:9790   8   8   STA $01           ; Set state two.
04:9792   8   8   STZ $02           ; Clear the secondary state.
04:9794   8   8   REP #$21          ; Start the repeat step by widening A and clearing carry.
04:9796  16   8   LDA $39
04:9798  16   8   ADC #$0380        ; Accumulate 3.5 pixels regardless of orientation.
04:979B  16   8   STA $39           ; Write distance before terrain correction.
04:979D  16   8   SEP #$20
04:979F   8   8   JSL $00D9AF       ; Apply velocity to position.
04:97A3   8   8   JSL $08CD5E       ; Run the terrain resolver.
04:97A7   8   8   LDA $2B
04:97A9   8   8   AND #$0C          ; Check either vertical contact bit.
04:97AB   8   8   BEQ $04:97B5      ; Without contact, keep moving.
04:97AD   8   8   STZ $1C           ; Clear the low velocity byte on contact.
04:97AF   8   8   STZ $1D           ; Clear the high velocity byte.
04:97B1   8   8   LDA #$04
04:97B3   8   8   STA $01           ; Enter the waiting state.
04:97B5   8   8   JSL $08C673       ; Advance the current sequence before returning.
04:97B9   8   8   JSL $00D834       ; Run visibility processing.
04:97BD   8   8   RTS
```

### 04:97BE

Latch when bit 6 of the current script flags is set.

```asm
; Source    M   X   Instruction       Interpretation
04:97BE   8   8   BIT $0F           ; BIT tests the V bit of the current flag byte.
04:97C0   8   8   BVC $04:97D3      ; Without bit 6, keep waiting.
04:97C2   8   8   LDA #$04
04:97C4   8   8   JSL $08C690       ; Request the linked sequence.
04:97C8   8   8   LDA $27           ; Read tip health, independently of the parent's health.
04:97CA   8   8   CLC
04:97CB   8   8   ADC #$06          ; Add six to this byte.
04:97CD   8   8   STA $27           ; Store it without forcing an initial value.
04:97CF   8   8   LDA #$06
04:97D1   8   8   STA $01           ; Set tip state six.
04:97D3   8   8   JSL $08C673       ; Advance even on the transition update.
04:97D7   8   8   JSL $00D834       ; Process visibility.
04:97DB   8   8   RTS
```

### 04:97DC

Use distinct contact descriptors before checking whether the owner is dying.

```asm
; Source    M   X   Instruction       Interpretation
04:97DC   8   8   REP #$20
04:97DE  16   8   LDA #$C59D        ; Prepare the narrow normal damage descriptor.
04:97E1  16   8   BIT $10
04:97E3  16   8   BPL $04:97E8      ; Normal orientation keeps $C59D.
04:97E5  16   8   LDA #$C5A2        ; Inverted orientation uses $C5A2.
04:97E8  16   8   STA $20           ; Switch the descriptor for the damage pass.
04:97EA  16   8   SEP #$20
04:97EC   8   8   JSL $08D752       ; Test contact through the player or vehicle service.
04:97F0   8   8   REP #$20
04:97F2  16   8   LDA #$C589        ; Prepare the normal broad descriptor.
04:97F5  16   8   BIT $10
04:97F7  16   8   BPL $04:97FC      ; Keep it when upright.
04:97F9  16   8   LDA #$C593        ; Choose $C593 when inverted.
04:97FC  16   8   STA $20           ; Install the wider descriptor before player displacement.
04:97FE  16   8   SEP #$20
04:9800   8   8   JSL $01D822       ; Run player overlap correction with the broad shape.
04:9804   8   8   JSL $08D651       ; Set additional player contact flags using the broad shape.
04:9808   8   8   JSL $08C673       ; Advance the linked sequence.
04:980C   8   8   JSL $00D834       ; Process visibility before checking the owner.
04:9810   8   8   REP #$10          ; Use a word slot index.
04:9812   8  16   LDX $37           ; Read the owner link.
04:9814   8  16   LDA $0001,X       ; Read owner state first.
04:9817   8  16   CMP #$04
04:9819   8  16   BNE $04:9826      ; Any state other than four checks the leading active byte next.
04:981B   8  16   SEP #$10
04:981D   8   8   LDA #$08
04:981F   8   8   STA $01           ; A dying owner switches this tip to state eight.
04:9821   8   8   LDA #$3C
04:9823   8   8   STA $35           ; Start an independent sixty-call delay.
04:9825   8   8   RTS               ; Return before spending the first count.
```

### 04:9826

A missing owner retires the locked tip without a delay.

```asm
; Source    M   X   Instruction       Interpretation
04:9826   8  16   LDA $0000,X       ; Check the owner's leading active byte.
04:9829   8  16   SEP #$10          ; Restore byte indexes without changing Z.
04:982B   8   8   BNE $04:9831      ; Nonzero status keeps this linked actor.
04:982D   8   8   JSL $00DB5C       ; A free owner slot retires the child without clearing source placement status.
04:9831   8   8   RTS
```

### 04:9832

Tip destruction derives an effect region from extension length.

```asm
; Source    M   X   Instruction       Interpretation
04:9832   8   8   DEC $35           ; Decrement the independent timer.
04:9834   8   8   BEQ $04:988D      ; Zero retires the extension without a second drop roll.
04:9836   8   8   STZ $0000         ; Clear the low horizontal offset byte.
04:9839   8   8   STZ $0001         ; Clear the high horizontal offset byte.
04:983C   8   8   LDA $3A           ; Read the integral extension byte.
04:983E   8   8   LSR A             ; Divide it by two, discarding the fractional bit.
04:983F   8   8   STA $0006         ; Retain the half-distance for both position and mask.
04:9842   8   8   STZ $0007         ; Clear the high mask byte.
04:9845   8   8   STZ $0003         ; Prepare a zero high byte for the signed vertical offset.
04:9848   8   8   BIT $11
04:984A   8   8   BPL $04:9859      ; Normal orientation selects the alternate formula.
04:984C   8   8   LDA #$30
04:984E   8   8   SEC
04:984F   8   8   SBC $0006         ; Inverted offset is 48 minus the half-distance.
04:9852   8   8   BPL $04:9864      ; A nonnegative offset needs no sign extension.
04:9854   8   8   DEC $0003         ; Decrement the high byte to $FF for a negative result.
04:9857   8   8   BRA $04:9864      ; Both paths join at the low-byte store.
```

### 04:9859

Normal offset, shared masks and alternating visibility.

```asm
; Source    M   X   Instruction       Interpretation
04:9859   8   8   LDA #$D0          ; Start at signed minus 48.
04:985B   8   8   CLC
04:985C   8   8   ADC $0006         ; Add the half-distance.
04:985F   8   8   BPL $04:9864      ; Keep a zero high byte when nonnegative.
04:9861   8   8   DEC $0003         ; Otherwise write the high sign byte by decrement.
04:9864   8   8   STA $0002         ; Store the low vertical offset byte.
04:9867   8   8   LDA #$09
04:9869   8   8   STA $0004         ; Use horizontal random mask nine.
04:986C   8   8   STZ $0005         ; Clear its high byte.
04:986F   8   8   LDA $0006
04:9872   8   8   CLC
04:9873   8   8   ADC #$10          ; Add sixteen to the half-distance.
04:9875   8   8   STA $0006         ; Use that value as the vertical random mask.
04:9878   8   8   LDA #$07
04:987A   8   8   STA $0008         ; Use the update gate mask seven.
04:987D   8   8   JSL $08E10B       ; Request the gated effect with these offsets and masks.
04:9881   8   8   LDA $09CC
04:9884   8   8   AND #$01
04:9886   8   8   BNE $04:988C      ; Odd updates omit the display request.
04:9888   8   8   JSL $00D834       ; Even updates run the visibility service.
04:988C   8   8   RTS
```

### 04:988D

Finish tip destruction.

```asm
; Source    M   X   Instruction       Interpretation
04:988D   8   8   JSL $00DB5C       ; Release the tip slot without calling the body drop routine.
04:9891   8   8   RTS
```

### 04:9892

Choose patrol actions with carry inherited from distance or support checks.

```asm
; Source    M   X   Instruction       Interpretation
04:9892   8   8   REP #$20
04:9894  16   8   LDX #$31          ; Prepare the base for a negative difference.
04:9896  16   8   LDA $05
04:9898  16   8   SEC
04:9899  16   8   SBC $09DD         ; Compute body X minus player X.
04:989C  16   8   BMI $04:98AE      ; Ordinary negative differences retain base $31 and clear carry.
04:989E  16   8   LDX #$00          ; Start the far row at base zero.
04:98A0  16   8   CMP #$0060
04:98A3  16   8   BPL $04:98AE      ; A distance of at least 96 retains carry one.
04:98A5  16   8   LDX #$10          ; Base $10 for the intermediate row.
04:98A7  16   8   CMP #$0040
04:98AA  16   8   BPL $04:98AE      ; Distances 64 through 95 retain carry one.
04:98AC  16   8   LDX #$20          ; Smaller nonnegative distances use base $20 and carry zero.
04:98AE  16   8   SEP #$20
04:98B0   8   8   STX $0000         ; The obstacle path enters here with base $41 and carry one.
04:98B3   8   8   JSL $08CB42       ; The random service restores the incoming flags through PLP.
04:98B7   8   8   AND #$0F          ; Isolate a nibble without changing carry.
04:98B9   8   8   ADC $0000         ; ADC includes the saved carry. No CLC precedes it.
04:98BC   8   8   TAX
04:98BD   8   8   LDA $C5A7,X       ; Read a direct action offset under DBR=$06.
04:98C0   8   8   STA $02           ; Replace the active action.
04:98C2   8   8   STZ $03           ; Restart its local substate.
04:98C4   8   8   RTS
```

### 00:DA22

Common defaults used at both actor entries.

```asm
; Source    M   X   Instruction       Interpretation
00:DA22   8   8   LDA #$02
00:DA24   8   8   STA $01           ; Select lifecycle state two.
00:DA26   8   8   LDA #$03
00:DA28   8   8   STA $28           ; Initialize damage selector three.
00:DA2A   8   8   LDA $0A
00:DA2C   8   8   DEC A
00:DA2D   8   8   ASL A             ; Index the two-byte descriptor by 2 * (ID - 1).
00:DA2E   8   8   TAX
00:DA2F   8   8   LDA $A34D,X       ; For ID $1B, bank $06 and offset $34 address $A381.
00:DA32   8   8   STA $16           ; Save the first byte, $2B, as the animation selection group.
00:DA34   8   8   LDA $A34E,X       ; The second byte selects cached attributes.
00:DA37   8   8   TAX
00:DA38   8   8   LDA $7F8200,X
00:DA3C   8   8   STA $18
00:DA3E   8   8   LDA $7F8300,X
00:DA42   8   8   STA $11           ; Replace the actor flags before the subtype reapplies orientation.
00:DA44   8   8   STZ $30           ; Reset the scan inhibit.
00:DA46   8   8   REP #$20
00:DA48  16   8   STZ $1A           ; Clear the horizontal velocity word.
00:DA4A  16   8   STZ $1C           ; Clear the vertical velocity word.
00:DA4C  16   8   STZ $1E           ; Clear the adjacent word. No store here initializes health.
00:DA4E  16   8   SEP #$20          ; Restore byte A.
00:DA50   8   8   RTL
```

### 00:DAE5

Allocate a type 3 extension in the shared actor pool.

```asm
; Source    M   X   Instruction       Interpretation
00:DAE5   8   8   REP #$30          ; Search with word A and word indexes.
00:DAE7  16  16   LDX #$0D18        ; Start at the first of fifteen actor slots.
00:DAEA  16  16   LDA $0000,X       ; Test status and lifecycle together.
00:DAED  16  16   BEQ $00:DAFF      ; A zero word succeeds with X holding the slot address.
00:DAEF  16  16   TXA
00:DAF0  16  16   CLC
00:DAF1  16  16   ADC #$0040        ; Advance one $40-byte record.
00:DAF4  16  16   TAX
00:DAF5  16  16   CPX #$10D8        ; The end address is exclusive.
00:DAF8  16  16   BCC $00:DAEA      ; Continue until exhausted.
00:DAFA  16  16   SEP #$20          ; Return byte A but retain word indexes.
00:DAFC   8  16   LDA #$01          ; Report failure through a nonzero result.
00:DAFE   8  16   RTL
```

### 00:DAFF

Successful allocation return.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Set M and Z without narrowing the slot index.
00:DB01   8  16   RTL
```

### 08:CB42

Random-byte service preserves comparison carry.

```asm
; Source    M   X   Instruction       Interpretation
08:CB42   8   8   PHP               ; Save the incoming flags.
08:CB43   8   8   REP #$20
08:CB45  16   8   LDA $09D6
08:CB48  16   8   ASL A
08:CB49  16   8   CLC
08:CB4A  16   8   ADC $09D6         ; Add the seed to its doubled value.
08:CB4D  16   8   XBA               ; Exchange accumulator bytes.
08:CB4E  16   8   SEP #$20
08:CB50   8   8   STA $09D7         ; Write the updated high byte.
08:CB53   8   8   CLC
08:CB54   8   8   ADC $09D6
08:CB57   8   8   STA $09D6         ; Store the resulting low byte.
08:CB5A   8   8   PLP               ; Restore the original carry and widths.
```

### 08:CB5B

Return to the byte-sized caller.

```asm
; Source    M   X   Instruction       Interpretation
08:CB5B   8   8   RTL               ; The returned A byte is used by the nibble and drop selections.
```

### 08:D752

Narrow tip damage pass on the unmounted player route.

```asm
; Source    M   X   Instruction       Interpretation
08:D752   8   8   REP #$10          ; Widen the candidate index.
08:D754   8  16   LDA $27
08:D756   8  16   BEQ $08:D7D0      ; Reject zero health.
08:D758   8  16   LDA $0E
08:D75A   8  16   BEQ $08:D795      ; Require nonzero activity flags.
08:D75C   8  16   LDA $1F1D
08:D75F   8  16   BNE $08:D795      ; A global inhibit also suppresses contact.
08:D761   8  16   LDA $0A62
08:D764   8  16   BNE $08:D777      ; A nonzero player byte selects the alternate route.
08:D766   8  16   LDA $0A60
08:D769   8  16   BNE $08:D777      ; The adjacent player gate can also select that route.
08:D76B   8  16   LDX #$09D8        ; Use the player slot as the target.
08:D76E   8  16   JSL $08D865       ; The tip descriptor is still $C59D or $C5A2 here.
08:D772   8  16   BCC $08:D795      ; No overlap skips the damage handler.
08:D774   8  16   JMP $D963         ; Branch to the contact-value gate.
```

### 08:D963

Validate the contact byte on overlap.

```asm
; Source    M   X   Instruction       Interpretation
08:D963   8  16   LDA $26           ; Load the attacking actor's +$26.
08:D965   8  16   BEQ $08:D95E      ; A body that has transferred contact now exits here.
08:D967   8  16   BMI $08:D95E      ; Negative values are also rejected.
```

### 01:D822

Broad tip correction starts with a fresh player overlap.

```asm
; Source    M   X   Instruction       Interpretation
01:D822   8   8   PHP               ; Preserve status, then use word indexes and a byte accumulator.
01:D823   8   8   SEP #$20
01:D825   8   8   REP #$10
01:D827   8  16   LDA $09FF
01:D82A   8  16   AND #$7F          ; Check the player's low seven health bits.
01:D82C   8  16   BEQ $01:D837      ; A defeated player skips correction.
01:D82E   8  16   LDX #$09D8        ; Use the player record for the second overlap.
01:D831   8  16   JSL $08D865       ; The tip now supplies $C589 or $C593.
01:D835   8  16   BCS $01:D839      ; Carry set enters position correction.
01:D837   8  16   PLP               ; Restore the caller's widths for an early exit.
```

### 01:D838

Leave the correction helper without a displacement.

```asm
; Source    M   X   Instruction       Interpretation
01:D838   8   8   RTL               ; No positive overlap was confirmed.
```

### 01:D839

Contact with sufficient horizontal overlap permits vertical correction.

```asm
; Source    M   X   Instruction       Interpretation
01:D839   8  16   REP #$20
01:D83B  16  16   LDA $0004
01:D83E  16  16   CMP #$0008        ; Compare the overlap word against eight.
01:D841  16  16   BCC $01:D87D      ; A smaller value bypasses vertical correction.
01:D843  16  16   LDX #$0008        ; Start with the ceiling contact flag.
01:D846  16  16   LDY $0002         ; Inspect the sign of the vertical result.
01:D849  16  16   BPL $01:D865      ; Nonnegative chooses the other correction formula.
01:D84B  16  16   LDA #$0001
01:D84E  16  16   TSB $2C           ; Set a local contact bit with word A.
01:D850  16  16   LDX #$0004        ; Select player contact bit two.
01:D853  16  16   LDA $0006
01:D856  16  16   CMP #$0006        ; Check the vertical overlap magnitude.
01:D859  16  16   BCC $01:D85E      ; Keep values below six.
01:D85B  16  16   LDA #$0005        ; Cap larger inputs at five.
01:D85E  16  16   DEC A             ; Subtract one before negating.
01:D85F  16  16   EOR #$FFFF
01:D862  16  16   INC A
01:D863  16  16   BRA $01:D872      ; Apply the signed correction.
```

### 01:D865

Commit player correction and check the lateral displacement.

```asm
; Source    M   X   Instruction       Interpretation
01:D865  16  16   REP #$20
01:D867  16  16   LDA $0006
01:D86A  16  16   CMP #$0006        ; Compare vertical overlap with six.
01:D86D  16  16   BCC $01:D872      ; Keep a smaller magnitude.
01:D86F  16  16   LDA #$0000        ; Otherwise use zero in this direction.
01:D872  16  16   CLC
01:D873  16  16   ADC $09E0
01:D876  16  16   STA $09E0         ; Store integer player Y.
01:D879  16  16   TXA
01:D87A  16  16   TSB $0A04         ; Merge the contact bits with a word operation.
01:D87D  16  16   REP #$30          ; Begin the independent horizontal test.
01:D87F  16  16   LDA $08
01:D881  16  16   LDX #$09D8
01:D884  16  16   SEC
01:D885  16  16   SBC $0008,X       ; Compare tip and updated player Y.
01:D888  16  16   SEP #$20
01:D88A   8  16   STA $000A         ; Save the low difference byte.
01:D88D   8  16   LDY $0020,X       ; Read the player descriptor.
01:D890   8  16   LDA $0001,Y
01:D893   8  16   CLC
01:D894   8  16   ADC $0003,Y
01:D897   8  16   STA $000C
01:D89A   8  16   LDY $20           ; Read the tip's broad descriptor.
01:D89C   8  16   LDA $0001,Y
01:D89F   8  16   EOR #$FF
01:D8A1   8  16   INC A
01:D8A2   8  16   CLC
01:D8A3   8  16   ADC $0003,Y
01:D8A6   8  16   ADC $000C
01:D8A9   8  16   SEC
01:D8AA   8  16   SBC $000A         ; Subtract the saved relative Y.
01:D8AD   8  16   BPL $01:D8B2      ; Convert a negative result to magnitude.
01:D8AF   8  16   EOR #$FF
01:D8B1   8  16   INC A
01:D8B2   8  16   CMP #$05
01:D8B4   8  16   BCC $01:D8E6      ; A value below five excludes lateral correction.
01:D8B6   8  16   REP #$20
01:D8B8  16  16   BIT $10
01:D8BA  16  16   BVC $01:D8BF      ; Test the directional flag through V.
01:D8BC  16  16   LDX #$0002        ; Set the horizontal bit on this branch.
01:D8BF  16  16   LDA $0004
01:D8C2  16  16   CMP #$0006
01:D8C5  16  16   BCC $01:D8CA      ; Preserve small horizontal overlap.
01:D8C7  16  16   LDA #$0005        ; Cap larger values at five before decrement.
01:D8CA  16  16   DEC A
01:D8CB  16  16   LDY $0000
01:D8CE  16  16   BPL $01:D8DB      ; Use the sign of the horizontal contact value.
01:D8D0  16  16   BIT $10
01:D8D2  16  16   BVS $01:D8D7      ; Keep the earlier bit when V is set.
01:D8D4  16  16   LDX #$0001        ; Otherwise select bit zero on this path.
01:D8D7  16  16   EOR #$FFFF
01:D8DA  16  16   INC A
01:D8DB  16  16   CLC
01:D8DC  16  16   ADC $09DD
01:D8DF  16  16   STA $09DD         ; Commit the integer player X adjustment.
01:D8E2  16  16   TXA
01:D8E3  16  16   TSB $0A04         ; OR the full X word into the player contact word. The reviewed branches do not all overwrite the initial X=$09D8.
01:D8E6  16  16   SEP #$30          ; Normalize register widths on both paths.
01:D8E8   8   8   PLP               ; Restore entry status.
```

### 01:D8E9

Return to the linked tip.

```asm
; Source    M   X   Instruction       Interpretation
01:D8E9   8   8   RTL               ; The following contact-flag check still uses the broad descriptor.
```

### 08:D651

Test the broad rectangle again after displacement.

```asm
; Source    M   X   Instruction       Interpretation
08:D651   8   8   PHP
08:D652   8   8   REP #$10
08:D654   8  16   LDX #$09D8        ; Load the player address.
08:D657   8  16   JSL $08D865       ; Perform a fresh overlap check.
08:D65B   8  16   BCC $08:D671      ; Without overlap skip extra contact flags.
08:D65D   8  16   LDA #$80
08:D65F   8  16   TSB $0A04         ; Set bit seven in the player contact byte.
08:D662   8  16   LDA #$40
08:D664   8  16   TSB $0A04         ; Set bit six initially.
08:D667   8  16   LDY $0000
08:D66A   8  16   BPL $08:D671      ; Preserve it for a nonnegative horizontal result.
08:D66C   8  16   LDA #$40
08:D66E   8  16   TRB $0A04         ; Clear bit six for the negative direction.
08:D671   8  16   PLP               ; Restore caller status.
```

### 08:D672

Return to linked animation processing.

```asm
; Source    M   X   Instruction       Interpretation
08:D672   8   8   RTL               ; Continue at $04:9808.
```

### 08:DFF5

Body termination selects an outcome from row nine.

```asm
; Source    M   X   Instruction       Interpretation
08:DFF5   8   8   ASL A             ; Multiply the byte selector by eight using three shifts.
08:DFF6   8   8   ASL A
08:DFF7   8   8   ASL A
08:DFF8   8   8   DEC A             ; Subtract one to compensate for the loop's initial INX.
08:DFF9   8   8   TAX
08:DFFA   8   8   JSL $08CB42       ; Draw a byte. Row nine starts at offset $48.
08:DFFE   8   8   INX               ; Advance to the next weight.
08:DFFF   8   8   SEC
08:E000   8   8   SBC $B096,X       ; Subtract one weight from the unsigned remainder.
08:E003   8   8   BCS $08:DFFE      ; Continue while there is no borrow. Weights $FF then $01 consume all 256 possible inputs.
08:E005   8   8   TXA
08:E006   8   8   AND #$07          ; Keep the column within this eight-byte row.
08:E008   8   8   ASL A             ; Double the column to select a word.
08:E009   8   8   TAX
08:E00A   8   8   JMP ($E00D,X)     ; Only columns zero and one are reachable from this row.
```

### 08:E02A

Only random byte $FF reaches the second outcome.

```asm
; Source    M   X   Instruction       Interpretation
08:E02A   8   8   LDA #$02          ; Supply parameter two.
08:E02C   8   8   JMP $E036         ; Tail-call the type 0 pickup allocation routine.
```

### 08:E035

Random bytes $00 through $FE select this return.

```asm
; Source    M   X   Instruction       Interpretation
08:E035   8   8   RTL               ; No pickup is requested.
```

### 08:E036

Attempt a type 0 slot for the selected result.

```asm
; Source    M   X   Instruction       Interpretation
08:E036   8   8   REP #$10
08:E038   8  16   STA $0000         ; Preserve the parameter byte.
08:E03B   8  16   JSL $00DA7D       ; The type 0 allocator returns word X.
08:E03F   8  16   BNE $08:E05D      ; Allocation failure skips all creation writes.
08:E041   8  16   INC $0000,X       ; Activate the free slot.
08:E044   8  16   LDA #$02
08:E046   8  16   STA $000A,X       ; Set type 0 ID two.
08:E049   8  16   LDA $0000
08:E04C   8  16   STA $000B,X       ; Store parameter two from the weighted branch.
08:E04F   8  16   REP #$20
08:E051  16  16   LDA $05
08:E053  16  16   STA $0005,X       ; Copy the body's integer X.
08:E056  16  16   LDA $08
08:E058  16  16   STA $0008,X       ; Copy its integer Y.
08:E05B  16  16   SEP #$20
08:E05D   8  16   SEP #$10          ; Restore byte indexes before retiring the body.
08:E05F   8   8   RTL
```

### 08:DAB2

Resolve the body damage selector for an accepted weapon slot.

```asm
; Source    M   X   Instruction       Interpretation
08:DAB2  16  16   LDA $28           ; Read +$28 and its next byte, masking to the selector.
08:DAB4  16  16   AND #$00FF
08:DAB7  16  16   ASL A             ; Double selector three to byte offset six.
08:DAB8  16  16   TAY
08:DAB9  16  16   LDA $F3A4,Y       ; The word at $06:F3AA is $0124, relative to $06:F3A4.
08:DABC  16  16   CLC
08:DABD  16  16   ADC $0000         ; Add the weapon column from scratch.
08:DAC0  16  16   TAY               ; The later byte lookup therefore uses $06:F4C8 plus the column.
08:DAC1  16  16   SEP #$20          ; Restore byte A for the response.
```

### 08:DAD4

Read a numeric weapon response or control token.

```asm
; Source    M   X   Instruction       Interpretation
08:DAD4   8  16   LDA $F3A4,Y       ; With selector three the row includes $03 at column zero and control $80 at column seven.
08:DAD7   8  16   BPL $08:DAE7      ; BPL takes the numeric path. High-bit tokens fall through to special handling.
```

### 08:E123

Apply the update gate and random masks prepared during destruction.

```asm
; Source    M   X   Instruction       Interpretation
08:E123   8   8   LDA $09CC         ; Read the shared counter.
08:E126   8   8   BIT $0008         ; The actor supplied mask seven.
08:E129   8   8   BNE $08:E165      ; Skip the effect spawn path unless the low three counter bits are zero.
08:E12B   8   8   REP #$20          ; Widen A to calculate coordinates.
08:E12D  16   8   JSL $08CB42
08:E131  16   8   AND $0004         ; Mask the random word for horizontal displacement.
08:E134  16   8   STA $0004
08:E137  16   8   LDA $05
08:E139  16   8   CLC
08:E13A  16   8   ADC $0000         ; Add the caller's X offset.
08:E13D  16   8   CLC
08:E13E  16   8   ADC $0004         ; Add the masked random value.
08:E141  16   8   STA $0000         ; Store the resulting X.
08:E144  16   8   JSL $08CB42
08:E148  16   8   AND $0006         ; Mask another random word using the vertical mask.
08:E14B  16   8   STA $0006
08:E14E  16   8   LDA $08
08:E150  16   8   CLC
08:E151  16   8   ADC $0002         ; Add the signed Y offset.
08:E154  16   8   CLC
08:E155  16   8   ADC $0006         ; Add the masked vertical displacement.
08:E158  16   8   STA $0002         ; Store Y.
08:E15B  16   8   LDA #$0508
08:E15E  16   8   STA $0004         ; Set the request word.
08:E161  16   8   JSL $08E0BE       ; Call the effect service after preparing both coordinates.
08:E165  16   8   PLP               ; Restore saved caller flags.
```

### 08:E166

Return to the destruction handler.

```asm
; Source    M   X   Instruction       Interpretation
08:E166   8   8   RTL               ; This service does not decrement the actor timer.
```

## Sources

- `docs/enemies/native/review/X2-BarWaying.md`
- `docs/enemies/native/conversion-progress.json`
- `XSharp.Enemies.X2/Enemies/Functional/BarWaying.cs`
- `XSharp.Enemies.X2/Enemies/Functional/BarWayingMotion.cs`
- `XSharp.Enemies.Common/ContentEnemy.cs`
- `XSharp.Tests/X2BarWayingReviewTests.cs`
- `docs/parity/native-code/x2/x2-boss-damage.md`
- `docs/parity/native-code/x2/x2-bubble-splash-orbit.md`
- `docs/parity/native-code/x2/x2-proximity.md`
- `XSharp.LevelSandbox/Assets/Levels/X2/00.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X2/04.xlevel`

## Open questions

- BarWayingExtension.GetCollisionBox returns its full hitbox. In the ROM, the first linked call uses horizontal half-width 4, while the subsequent position and contact-flag calls use half-width 12. BarWaying.UpdateController observes a child reference and adds six health once. The original reads raw slot offsets, and its child also adds six to its own +$27 on latch. Neither the tip initializer nor the common initializer here sets that byte first. Its incoming value is not established.
- BarWaying.OnDeath kills the linked extension immediately. The native tip reads the owner status only in locked state $06, then starts independent destruction if the owner has state $04. A missing owner before locking, a reused slot, lethal damage near the distance cutoff and order-dependent same-update transitions require runtime checks. BarWaying.Extend uses a global entity reserve, while $00:DAE5 scans the specific fifteen-slot actor pool.
- ContentEnemy.OnSpawn sets small health, small ammo and nothing weights of 5, 5 and 90. This actor does not implement the reviewed row-nine terminal branch in its C# controller. The native pickup's gameplay consequence and any host-wide drop overrides are outside this review. No claim of a uniform random distribution is made.
- The managed rectangle grows monotonically using Extension. Native CMP followed by BMI reselects the short rectangle for high distance bytes $9C through $FF. The frozen shape after lock and whether such long extensions arise on placed terrain have not been measured. The adapter's solid-block probes also omit native terrain correction.
- Absolute ROM tables assume normal DBR=$06. Parameter offsets other than $00, $02 and $04 have no separate valid word in this dispatch table. Fresh actor slots with other subtypes, exact weapon interactions, frame scheduling and command-service effects were not run.
- The four packaged sentries use only the inverted geometry. Patrol, reversal and upright travel are verified as code paths, without a matching placement among the 13 reviewed streams.
