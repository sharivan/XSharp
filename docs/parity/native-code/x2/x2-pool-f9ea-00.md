# X2 — Giga Crush pool $F9EA ID zero, corner followers and rising slots

Player action $58 drives Giga Crush through a 14-word phase table. The same twelve-slot pool serves two constructors reached through bank $08. One attempts four positive-status slots in order 3 through 0, following integer player coordinates at signed corner offsets. The other tries twice per call and writes status $81, drawing one subtype for each successful allocation. Its three observed high-bit values choose upward velocities through a truncated eight-bit index. Fresh followers need an ordinary scan to promote their status. Both classes can then advance under the restricted scan. Both constructors stop on the first failure without rolling back previous slots. The two branches also differ in how sequence clocks, range checks and deferred cleanup interact.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Pool $0B48, stride $20 | +$00 | 1 | Status one on a new follower, promoted to $81 on initialization. Rising slots start with $81. A restricted scan only dispatches a negative status. | `08:A1D2`, `01:833E`, `08:A1EF`, `80:D130` |
| Pool $0B48, stride $20 | +$01 | 1 | Lifecycle offset 0 initializes, 2 processes, 4 clears at the next eligible visit. The allocator requires this byte and status to be zero together. | `00:DAB6`, `01:8331`, `01:8342`, `01:83A1`, `01:83AC`, `01:83B9`, `01:840D` |
| Pool $0B48, stride $20 | +$02 | 1 | Follower subphase 0 delays, 2 waits for a marker, 4 waits for the next one. Clearing the slot normally initializes this byte for reuse. | `01:8362`, `01:8381`, `01:838E`, `00:DB60` |
| Pool $0B48, stride $20 | +$04 | 3 | Horizontal 16.8 coordinate. Fraction precedes the integer. Both initializers overwrite only the integer and the follow pass keeps the saved fraction. | `01:83E3`, `01:8432`, `00:D9B4` |
| Pool $0B48, stride $20 | +$07 | 3 | Vertical 16.8 coordinate with identical layout. The rising branch subtracts positive vertical speed. | `01:83F0`, `01:8446`, `00:D9CA` |
| Pool $0B48, stride $20 | +$0A | 1 | Pool-local ID zero in both producers. The dispatch table is independent of stage placement IDs. | `08:A1D5`, `08:A1F2`, `80:D153` |
| Pool $0B48, stride $20 | +$0B | 1 | Sign selects behavior. Low values 0 to 3 are corners. The observed high values are $80, $81 and $82. No bounds check protects other values. | `08:A1D9`, `08:A204`, `01:832A`, `01:83C5`, `01:83F8` |
| Pool $0B48, stride $20 | +$0E | 1 | Range marker. Admission writes $81, rejection writes zero, and a full dispatch first clears just bit 7. The rising handler uses the previous result before attempting another output. | `80:D151`, `00:D856`, `00:D87B`, `00:D882`, `01:8407` |
| Pool $0B48, stride $20 | +$0F | 1 | Negative marker denotes a relative continuation. The follower reacts before the advance, including when a fresh sequence is about to be installed. | `08:C6CD`, `08:C686`, `01:8388`, `01:839B` |
| Pool $0B48, stride $20 | +$10 | 1 | Follower-only delay of $34 eligible updates. The rising initializer does not write this byte. | `01:8356`, `01:837B` |
| Pool $0B48, stride $20 | +$11 | 1 | Follower attributes are $36, $76, $B6 or $F6 for subtypes 0 to 3. Rising attributes stay at $36. | `01:834F`, `01:83C1` |
| Pool $0B48, stride $20 | +$12 | 1 | Both branches select output queue offset zero. | `01:8344`, `01:83BB`, `00:D886` |
| Pool $0B48, stride $20 | +$13 | 1 | Sequence duration. Follower advances every active visit. Rising records retain the initial $10 because this branch never calls the advance service. | `08:C677`, `08:C6C7`, `01:8383`, `01:8396`, `01:83A3`, `01:83FF` |
| Pool $0B48, stride $20 | +$14 | 2 | Bank-local sequence control cursor. Selected by adding a relative word to the family base. | `08:C6BD`, `08:C6BF`, `08:C6C1`, `08:C68A` |
| Pool $0B48, stride $20 | +$16 | 1 | Both branches select family $83. | `01:835A`, `01:83F6` |
| Pool $0B48, stride $20 | +$18 | 1 | Cleared explicitly for both behaviors. | `01:8346`, `01:83BD` |
| Pool $0B48, stride $20 | +$1A | 2 | Rising horizontal speed starts at zero and remains unchanged with a zero horizontal acceleration byte. | `01:83D1`, `00:D970` |
| Pool $0B48, stride $20 | +$1C | 2 | Upward 8.8 speed. Observed initial values are two, four and six. Add one eighth before every displacement. | `01:83CF`, `00:D960`, `00:D962`, `00:D9CA` |
| Pool $0B48, stride $20 | +$1E | 2 | $0020 as two unsigned bytes. Low is upward acceleration, high adjusts horizontal speed separately. | `01:83D6`, `00:D95B`, `00:D965` |
| Low WRAM | $1F35 | 1 | Controls the early and late call sites. Two separate reads mean a mid-scan change deserves its own test. | `80:CEAB`, `80:CEF1` |
| Low WRAM | $1F25 | 1 | Nonzero restricts processing. Phase $1A writes one as part of a word and phase $10 clears it on successful expansion. | `80:CEBD`, `80:CF03`, `08:9EE1`, `08:A14F` |
| Low WRAM | $09D6 | 2 | Common random state. Each rising success costs one subtype draw during allocation and two position draws when the slot is actually initialized. Followers need none. | `08:CB45`, `08:CB50`, `08:CB57`, `08:A1F6`, `01:83D8`, `01:83E5` |
| Low WRAM | $09CC | 1 | Low bit admits a wide follower check only on odd ticks. Rising slots never read it here. | `01:836A` |
| Low WRAM | $09DD | 2 | Player integer X at direct page +$05. Signed corner X is added without importing player fractions. | `08:942F`, `01:842F` |
| Low WRAM | $09E0 | 2 | Player integer Y at direct page +$08. Signed corner Y is independent of player fractions. | `08:942F`, `01:8443` |
| Low WRAM | $1E5D | 2 | Camera X for initial random placement, range tests and the player expansion origin. | `01:83E0`, `00:D839`, `00:D85E`, `08:A0E5` |
| Low WRAM | $1E60 | 2 | Camera Y. Initial relative Y 240 to 255 fails the narrow test, even though the next movement could put it in range. | `01:83ED`, `00:D848`, `00:D86D` |
| Player at $09D8 | +$02 | 1 | Main action offset. $58 is the word at $08:968C relative to $08:9634. | `08:C664`, `08:962F` |
| Player at $09D8 | +$03 | 1 | Phase byte offset within action $58. The four-request call is in zero. Pair calls are in $0C and $10. | `08:C666`, `08:9E21`, `08:9E44`, `08:A062`, `08:A0B6` |
| Player at $09D8 | +$87 | 1 | Bit 5 selects the pending action. Bit 4 is set at its first phase. | `08:C522`, `08:C526`, `08:9E4D` |
| Player at $09D8 | +$8B | 1 | Initial delay of 30 visits between the four-slot request and selection of phase $1A. | `08:9E68`, `08:9E72` |
| Player at $09D8 | +$4E | 1 | Outer radius in phase $0C and byte half-width in $10. Phase $0E resets it to zero. It later doubles as a hold timer. | `08:A066`, `08:A097`, `08:A0DA`, `08:A118`, `08:A12A`, `08:A171`, `08:A146` |
| Player at $09D8 | +$91 | 2 | Integer X minus camera X saved in phase $0E. The next phase uses the low byte of this saved center for both boundary tests. | `08:A0E8`, `08:A115`, `08:A127` |
| Player at $09D8 | +$99 | 1 | Phase $0C starts at 16 and adds 24, saturating at 126. Phase $10 starts at 1 and adds 2, capped at 16. | `08:A06A`, `08:A09C`, `08:A0A4`, `08:A0DE`, `08:A16B`, `08:A17E` |
| Bank $06 | $B041 | 4 | Low two random bits select $80, $81, $82 or $82 in that order. Two indices share the highest observed speed. | `08:A1FA`, `08:A201` |
| Bank $06 | $B586 | 4 | Masks $00, $40, $80 and $C0 indexed by follower subtype before OR with $36. | `01:834A` |
| Bank $06 | $B58A | 8 | Four signed X,Y pairs in subtype order are (-64,-64), (+64,-64), (-64,+64), (+64,+64). | `01:8420`, `01:8434` |
| Bank $06 | $B592 | 6 | Words $0200, $0400 and $0600 addressed by the low eight bits of 2 times the negative subtype. The adjacent word is outside the demonstrated selector set. | `01:83CB`, `01:83CC` |
| Bank $2F | $D6F4 | 10 | Five relative sequence words. Selectors 0 and 1 point to $D6FE and $D70C. Selectors 2, 3 and 4 point to $D717, $D71C and $D721. | `08:C6A5`, `08:C6AD`, `08:C6BD` |
| Bank $2F | $D6FE | 14 | Four duration-3 records, with a negative marker in the fourth and relative -12 continuation. One full cycle takes twelve advances. | `08:C677`, `08:C686`, `08:C68C`, `08:C6C7`, `08:C6CD` |
| Bank $2F | $D70C | 11 | Three duration-3 records. The last has a negative marker and relative -3 continuation. A follower schedules retirement on observing the last marker. | `08:C677`, `08:C686`, `08:C68C`, `01:839B` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F9EA` | `00 FA` | `80` | `80:FA00` | `80:D157` | The first word selects the ID zero bridge in bank $80. |
| `01:8336` | `3C 83` | `01` | `01:833C` | `01:8333` | Offset $00. Initial player-relative setup. |
| `01:8338` | `62 83` | `01` | `01:8362` | `01:8333` | Offset $02. Timed follow and output. |
| `01:833A` | `A8 83` | `01` | `01:83A8` | `01:8333` | Offset $04. Clear the slot. |
| `01:8375` | `7B 83` | `01` | `01:837B` | `01:8364` | Offset $00. Count down and advance the current sequence. |
| `01:8377` | `88 83` | `01` | `01:8388` | `01:8364` | Offset $02. Wait for the first terminal marker. |
| `01:8379` | `9B 83` | `01` | `01:839B` | `01:8364` | Offset $04. Wait for the second terminal marker. |
| `01:83B1` | `B7 83` | `01` | `01:83B7` | `01:83AE` | Offset $00. Choose upward speed and start position. |
| `01:83B3` | `07 84` | `01` | `01:8407` | `01:83AE` | Offset $02. Move and test previous acceptance. |
| `01:83B5` | `A8 83` | `01` | `01:83A8` | `01:83AE` | Offset $04. Share the retirement path. |
| `08:968C` | `21 9E` | `08` | `08:9E21` | `08:9631` | Action $58 enters its own phase switch. |
| `08:9E26` | `42 9E` | `08` | `08:9E42` | `08:9E23` | Offset $00. Request up to four followers. |
| `08:9E28` | `23 9F` | `08` | `08:9F23` | `08:9E23` | Offset $02. First decrease of +$4E. |
| `08:9E2A` | `5A 9F` | `08` | `08:9F5A` | `08:9E23` | Offset $04. Further decrease and transition on borrow. |
| `08:9E2C` | `C3 9F` | `08` | `08:9FC3` | `08:9E23` | Offset $06. Countdown before phase 8. |
| `08:9E2E` | `D2 9F` | `08` | `08:9FD2` | `08:9E23` | Offset $08. Intermediate phase. |
| `08:9E30` | `5C A0` | `08` | `08:A05C` | `08:9E23` | Offset $0A. Initialize two expansion counters. |
| `08:9E32` | `74 A0` | `08` | `08:A074` | `08:9E23` | Offset $0C. First repeated pair requests. |
| `08:9E34` | `B4 A0` | `08` | `08:A0B4` | `08:9E23` | Offset $0E. Initialize horizontal expansion. |
| `08:9E36` | `0D A1` | `08` | `08:A10D` | `08:9E23` | Offset $10. Second repeated pair requests. |
| `08:9E38` | `86 A1` | `08` | `08:A186` | `08:9E23` | Offset $12. Hold after expansion. |
| `08:9E3A` | `91 A1` | `08` | `08:A191` | `08:9E23` | Offset $14. Final countdown. |
| `08:9E3C` | `AA A1` | `08` | `08:A1AA` | `08:9E23` | Offset $16. Finish the action. |
| `08:9E3E` | `72 9E` | `08` | `08:9E72` | `08:9E23` | Offset $18. Initial follower interval. |
| `08:9E40` | `7D 9E` | `08` | `08:9E7D` | `08:9E23` | Offset $1A. Enter restricted processing. |
| `2F:A189` | `F4 D6 2F` | encoded | `2F:D6F4` | `08:C6A5` | Family $83 uses the word read here and bank read at $08:C6AD to reach its control table. |
| `80:CEC3` | `24 D1` | `80` | `80:D124` | `80:CEC2` | Visit only negative statuses and retain output for marked positive slots. |
| `80:CEC8` | `07 D1` | `80` | `80:D107` | `80:CEC7` | Visit every occupied slot. |
| `80:CF09` | `24 D1` | `80` | `80:D124` | `80:CF08` | Use the same restricted routine as the earlier call. |
| `80:CF0E` | `07 D1` | `80` | `80:D107` | `80:CF0D` | Use the same ordinary routine. |
| `80:D114` | `4D D1` | `80` | `80:D14D` | `80:D113` | Use the common dispatch helper for either sign. |
| `80:D133` | `4D D1` | `80` | `80:D14D` | `80:D132` | Negative status still permits the ordinary handler. |
| `80:D13C` | `59 D8 00` | encoded | `00:D859` | `80:D13B` | A negative marker gets a narrow range check with no actor advance. |
| `80:FA01` | `2A 83 01` | encoded | `01:832A` | `80:FA00` | Long call to bank $01 with M8 and X8. |
| `01:832F` | `AC 83` | `01` | `01:83AC` | `01:832E` | Negative values use the second lifecycle table. |
| `01:8352` | `17 84` | `01` | `01:8417` | `01:8351` | Add the signed pair to the player position immediately. |
| `01:835F` | `90 C6 08` | encoded | `08:C690` | `01:835E` | Select sequence zero. No range check occurs here. |
| `01:8368` | `17 84` | `01` | `01:8417` | `01:8367` | Refresh the position even when cleanup was just scheduled. |
| `01:8371` | `34 D8 00` | encoded | `00:D834` | `01:8370` | Use the wider admission range. |
| `01:8384` | `73 C6 08` | encoded | `08:C673` | `01:8383` | Advance once on every delay visit, including the one reaching zero. |
| `01:8393` | `90 C6 08` | encoded | `08:C690` | `01:8392` | Install sequence one with its own duration. |
| `01:8397` | `73 C6 08` | encoded | `08:C673` | `01:8396` | Advance once even after a fresh selection. |
| `01:83A4` | `73 C6 08` | encoded | `08:C673` | `01:83A3` | Advance on the scheduling visit as well. |
| `01:83A9` | `5C DB 00` | encoded | `00:DB5C` | `01:83A8` | Clear the header and marker pair on the next eligible visit. |
| `01:83D9` | `42 CB 08` | encoded | `08:CB42` | `01:83D8` | Draw X before Y. |
| `01:83E6` | `42 CB 08` | encoded | `08:CB42` | `01:83E5` | Draw the vertical offset independently. |
| `01:8400` | `90 C6 08` | encoded | `08:C690` | `01:83FF` | Install once, with no per-visit countdown in this branch. |
| `01:8404` | `59 D8 00` | encoded | `00:D859` | `01:8403` | Test the narrow range immediately. |
| `01:8410` | `57 D9 00` | encoded | `00:D957` | `01:840F` | Accelerate before moving even on a scheduled retirement. |
| `01:8414` | `59 D8 00` | encoded | `00:D859` | `01:8413` | Test the new position. Acceptance cannot undo the phase change. |
| `08:A1CD` | `B1 DA 00` | encoded | `00:DAB1` | `08:A1CC` | Search for the first free record. |
| `08:A1E8` | `B1 DA 00` | encoded | `00:DAB1` | `08:A1E7` | Search the same twelve-slot pool. |
| `08:A1F7` | `42 CB 08` | encoded | `08:CB42` | `08:A1F6` | Advance the shared random state once. |
| `08:9E6D` | `5A C6` | `08` | `08:C65A` | `08:9E6C` | Select the player's sequence. |
| `08:9E70` | `C7 A1` | `08` | `08:A1C7` | `08:9E6F` | Tail-call the four-slot constructor. Failure does not reset the action. |
| `08:A06F` | `5A C6` | `08` | `08:C65A` | `08:A06E` | Select the new player sequence. |
| `08:A072` | `5F C6` | `08` | `08:C65F` | `08:A071` | Advance the player sequence. |
| `08:A0AF` | `5F C6` | `08` | `08:C65F` | `08:A0AE` | Advance the player sequence first. |
| `08:A0B2` | `E2 A1` | `08` | `08:A1E2` | `08:A0B1` | Tail-call the pair constructor regardless of the comparison. |
| `08:A181` | `5F C6` | `08` | `08:C65F` | `08:A180` | Advance the player sequence. |
| `08:A184` | `E2 A1` | `08` | `08:A1E2` | `08:A183` | Request two slots even after radius saturation if the last boundary test failed. |
| `08:C65B` | `90 C6 08` | encoded | `08:C690` | `08:C65A` | Enter the same long service used by the follower. |
| `08:C660` | `73 C6 08` | encoded | `08:C673` | `08:C65F` | Advance the current sequence once. |
| `08:9606` | `20 C5` | `08` | `08:C520` | `08:9605` | Check for a pending bit-5 request. |
| `08:961F` | `64 C6` | `08` | `08:C664` | `08:961E` | An admitted queued request replaces the action. |
| `08:C52B` | `64 C6` | `08` | `08:C664` | `08:C52A` | Set action $58 and phase zero. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:CEAB

Early or late pool pass.

```asm
; Source    M   X   Instruction       Interpretation
80:CEAB   8   8   LDA $1F35         ; Read the scheduler order byte.
80:CEAE   8   8   BNE $80:CECA      ; Skip both early passes when it is nonzero.
```

### 80:CEBD

Early restricted scan call.

```asm
; Source    M   X   Instruction       Interpretation
80:CEBD   8   8   LDA $1F25         ; Read the shared restriction flag.
80:CEC0   8   8   BEQ $80:CEC7
80:CEC2   8   8   JSR $D124         ; Visit only negative statuses and retain output for marked positive slots.
80:CEC5   8   8   BRA $80:CECA
```

### 80:CEC7

Early ordinary scan call.

```asm
; Source    M   X   Instruction       Interpretation
80:CEC7   8   8   JSR $D107         ; Visit every occupied slot.
```

### 80:CEF1

Late order gate.

```asm
; Source    M   X   Instruction       Interpretation
80:CEF1   8   8   LDA $1F35         ; Recheck the order byte.
80:CEF4   8   8   BEQ $80:CF10      ; Skip the late pass when zero.
```

### 80:CF03

Late restricted scan call.

```asm
; Source    M   X   Instruction       Interpretation
80:CF03   8   8   LDA $1F25         ; Recheck the restriction flag.
80:CF06   8   8   BEQ $80:CF0D
80:CF08   8   8   JSR $D124         ; Use the same restricted routine as the earlier call.
80:CF0B   8   8   BRA $80:CF10
```

### 80:CF0D

Late ordinary scan call.

```asm
; Source    M   X   Instruction       Interpretation
80:CF0D   8   8   JSR $D107         ; Use the same ordinary routine.
```

### 80:D107

Twelve records in increasing address order.

```asm
; Source    M   X   Instruction       Interpretation
80:D107   8   8   REP #$20
80:D109  16   8   LDA #$0B48        ; Start with direct page $0B48.
80:D10C  16   8   TCD
80:D10D  16   8   SEP #$30
80:D10F   8   8   LDA $00           ; A zero status skips the slot.
80:D111   8   8   BEQ $80:D116
80:D113   8   8   JSR $D14D         ; Use the common dispatch helper for either sign.
80:D116   8   8   REP #$21
80:D118  16   8   TDC
80:D119  16   8   ADC #$0020        ; Add $20 to direct page.
80:D11C  16   8   CMP #$0CC8        ; End before $0CC8.
80:D11F  16   8   BCC $80:D10C
80:D121  16   8   SEP #$30
80:D123   8   8   RTS
```

### 80:D124

Restricted pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D124   8   8   REP #$20
80:D126  16   8   LDA #$0B48
80:D129  16   8   TCD
80:D12A  16   8   SEP #$30
80:D12C   8   8   LDA $00
80:D12E   8   8   BEQ $80:D13F      ; Skip a free slot.
80:D130   8   8   BPL $80:D137      ; A positive status cannot advance its handler on this pass.
80:D132   8   8   JSR $D14D         ; Negative status still permits the ordinary handler.
80:D135   8   8   BRA $80:D13F
```

### 80:D137

Gated output and stride.

```asm
; Source    M   X   Instruction       Interpretation
80:D137   8   8   LDA $0E           ; Test the retained marker.
80:D139   8   8   BPL $80:D13F
80:D13B   8   8   JSL $00D859       ; A negative marker gets a narrow range check with no actor advance.
80:D13F   8   8   REP #$21
80:D141  16   8   TDC
80:D142  16   8   ADC #$0020        ; Advance by one record.
80:D145  16   8   CMP #$0CC8        ; Use the same exclusive end.
80:D148  16   8   BCC $80:D129
80:D14A  16   8   SEP #$30
80:D14C   8   8   RTS
```

### 80:D14D

Clear only the marker high bit and select a table word.

```asm
; Source    M   X   Instruction       Interpretation
80:D14D   8   8   SEP #$20
80:D14F   8   8   LDA #$80
80:D151   8   8   TRB $0E           ; Preserve low bits for the retirement test.
80:D153   8   8   LDA $0A           ; Read the pool-local ID.
80:D155   8   8   ASL A             ; Double the ID to index words.
80:D156   8   8   TAX
80:D157   8   8   JMP ($F9EA,X)     ; Jump through the program bank table. The bridge returns to the preceding JSR.
```

### 80:FA00

ID zero bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FA00   8   8   JSL $01832A       ; Long call to bank $01 with M8 and X8.
80:FA04   8   8   RTS               ; Return to the active scan.
```

### 01:832A

Choose behavior by subtype sign.

```asm
; Source    M   X   Instruction       Interpretation
01:832A   8   8   LDA $0B           ; Read the full subtype from +$0B.
01:832C   8   8   BPL $01:8331      ; Values below $80 use the player-relative branch.
01:832E   8   8   JMP $83AC         ; Negative values use the second lifecycle table.
```

### 01:8331

Player-relative lifecycle.

```asm
; Source    M   X   Instruction       Interpretation
01:8331   8   8   LDX $01           ; Use the phase byte without scaling.
01:8333   8   8   JMP ($8336,X)     ; Resolve one of three words in bank $01.
```

### 01:833C

Activate one corner record.

```asm
; Source    M   X   Instruction       Interpretation
01:833C   8   8   LDA #$80
01:833E   8   8   TSB $00           ; Set the high status bit. A new positive record needs an ordinary visit to do this.
01:8340   8   8   LDA #$02
01:8342   8   8   STA $01           ; Set the outer state to 2.
01:8344   8   8   STZ $12           ; Initialize the queue selector and extra byte.
01:8346   8   8   STZ $18
01:8348   8   8   LDX $0B
01:834A   8   8   LDA $B586,X       ; Look up one mask per subtype.
01:834D   8   8   ORA #$36          ; Set the common low bits.
01:834F   8   8   STA $11
01:8351   8   8   JSR $8417         ; Add the signed pair to the player position immediately.
01:8354   8   8   LDA #$34
01:8356   8   8   STA $10           ; Load the 52-visit delay.
01:8358   8   8   LDA #$83
01:835A   8   8   STA $16           ; Use family $83.
01:835C   8   8   LDA #$00
01:835E   8   8   JML $08C690       ; Select sequence zero. No range check occurs here.
```

### 01:8362

Run one timing substate and reposition on every active visit.

```asm
; Source    M   X   Instruction       Interpretation
01:8362   8   8   LDX $02           ; The constructor does not explicitly initialize +$02.
01:8364   8   8   JSR ($8375,X)     ; Run the subordinate handler first.
01:8367   8   8   JSR $8417         ; Refresh the position even when cleanup was just scheduled.
01:836A   8   8   LDA $09CC
01:836D   8   8   LSR A
01:836E   8   8   BCC $01:8374      ; Suppress the range call on even ticks.
01:8370   8   8   JML $00D834       ; Use the wider admission range.
```

### 01:8374

Return on even ticks.

```asm
; Source    M   X   Instruction       Interpretation
01:8374   8   8   RTL               ; No range marker is set by this branch.
```

### 01:837B

First 52 active visits.

```asm
; Source    M   X   Instruction       Interpretation
01:837B   8   8   DEC $10           ; Decrement first.
01:837D   8   8   BNE $01:8383      ; Nonzero still advances the sequence.
01:837F   8   8   LDA #$02
01:8381   8   8   STA $02           ; The next visit uses the first marker test.
01:8383   8   8   JSL $08C673       ; Advance once on every delay visit, including the one reaching zero.
01:8387   8   8   RTS
```

### 01:8388

First terminal marker.

```asm
; Source    M   X   Instruction       Interpretation
01:8388   8   8   LDA $0F           ; Check the old marker before advancing.
01:838A   8   8   BPL $01:8396      ; A nonnegative marker skips selection.
01:838C   8   8   LDA #$04
01:838E   8   8   STA $02           ; Enter the last timing phase.
01:8390   8   8   LDA #$01
01:8392   8   8   JSL $08C690       ; Install sequence one with its own duration.
01:8396   8   8   JSL $08C673       ; Advance once even after a fresh selection.
01:839A   8   8   RTS
```

### 01:839B

Second terminal marker.

```asm
; Source    M   X   Instruction       Interpretation
01:839B   8   8   LDA $0F           ; Inspect the current marker before decrement.
01:839D   8   8   BPL $01:83A3
01:839F   8   8   LDA #$04
01:83A1   8   8   STA $01           ; Schedule outer offset 4 without deleting the record yet.
01:83A3   8   8   JSL $08C673       ; Advance on the scheduling visit as well.
01:83A7   8   8   RTS
```

### 01:83A8

Shared retirement.

```asm
; Source    M   X   Instruction       Interpretation
01:83A8   8   8   JML $00DB5C       ; Clear the header and marker pair on the next eligible visit.
```

### 01:83AC

Rising lifecycle.

```asm
; Source    M   X   Instruction       Interpretation
01:83AC   8   8   LDX $01           ; Use the outer phase only.
01:83AE   8   8   JMP ($83B1,X)     ; Read the same kind of unscaled word table.
```

### 01:83B7

Set up a rising record with two independent random draws.

```asm
; Source    M   X   Instruction       Interpretation
01:83B7   8   8   LDA #$02
01:83B9   8   8   STA $01           ; Advance the lifecycle without setting the status sign here.
01:83BB   8   8   STZ $12
01:83BD   8   8   STZ $18
01:83BF   8   8   LDA #$36
01:83C1   8   8   STA $11           ; Set common attributes directly.
01:83C3   8   8   REP #$20          ; Widen A only, keeping X and Y at eight bits.
01:83C5  16   8   LDA $0B
01:83C7  16   8   AND #$00FF        ; Isolate the unsigned subtype.
01:83CA  16   8   ASL A
01:83CB  16   8   TAX               ; TAX drops the high byte of the doubled subtype. $80 through $82 become offsets 0, 2 and 4.
01:83CC  16   8   LDA $B592,X       ; Read a little-endian initial speed.
01:83CF  16   8   STA $1C
01:83D1  16   8   STZ $1A           ; No initial horizontal drift.
01:83D3  16   8   LDA #$0020
01:83D6  16   8   STA $1E           ; Set upward acceleration to one eighth, horizontal change to zero.
01:83D8  16   8   JSL $08CB42       ; Draw X before Y.
01:83DC  16   8   AND #$00FF
01:83DF  16   8   CLC
01:83E0  16   8   ADC $1E5D         ; Add the low byte to camera X.
01:83E3  16   8   STA $05
01:83E5  16   8   JSL $08CB42       ; Draw the vertical offset independently.
01:83E9  16   8   AND #$00FF
01:83EC  16   8   CLC
01:83ED  16   8   ADC $1E60         ; Add the low byte to camera Y.
01:83F0  16   8   STA $08
01:83F2  16   8   SEP #$20
01:83F4   8   8   LDA #$83
01:83F6   8   8   STA $16
01:83F8   8   8   LDA $0B
01:83FA   8   8   AND #$7F          ; Strip the sign explicitly for the sequence number.
01:83FC   8   8   CLC
01:83FD   8   8   ADC #$02          ; Select sequence 2, 3 or 4.
01:83FF   8   8   JSL $08C690       ; Install once, with no per-visit countdown in this branch.
01:8403   8   8   JML $00D859       ; Test the narrow range immediately.
```

### 01:8407

Schedule retirement from the previous marker, then move regardless.

```asm
; Source    M   X   Instruction       Interpretation
01:8407   8   8   LDA $0E           ; Test the marker after the scanner removed bit 7.
01:8409   8   8   BNE $01:840F
01:840B   8   8   LDA #$04
01:840D   8   8   STA $01           ; Set offset 4 if the prior test failed.
01:840F   8   8   JSL $00D957       ; Accelerate before moving even on a scheduled retirement.
01:8413   8   8   JML $00D859       ; Test the new position. Acceptance cannot undo the phase change.
```

### 01:8417

Refresh both integer coordinates from signed byte offsets.

```asm
; Source    M   X   Instruction       Interpretation
01:8417   8   8   REP #$20
01:8419  16   8   LDA $0B
01:841B  16   8   AND #$00FF        ; Use only the subtype byte.
01:841E  16   8   ASL A
01:841F  16   8   TAX
01:8420  16   8   LDA $B58A,X       ; Read the horizontal byte of the pair.
01:8423  16   8   AND #$00FF
01:8426  16   8   BIT #$0080        ; Test bit 7 after masking.
01:8429  16   8   BEQ $01:842E
01:842B  16   8   ORA #$FF00        ; Sign-extend explicitly.
01:842E  16   8   CLC
01:842F  16   8   ADC $09DD         ; Add player integer X.
01:8432  16   8   STA $05           ; Leave the fractional byte unchanged.
01:8434  16   8   LDA $B58B,X       ; Read the adjacent vertical byte.
01:8437  16   8   AND #$00FF
01:843A  16   8   BIT #$0080
01:843D  16   8   BEQ $01:8442
01:843F  16   8   ORA #$FF00        ; Sign-extend negative Y offsets.
01:8442  16   8   CLC
01:8443  16   8   ADC $09E0         ; Add player integer Y.
01:8446  16   8   STA $08           ; Only replace integer Y.
01:8448  16   8   SEP #$20
01:844A   8   8   RTS
```

### 08:A1C7

Request four followers in descending order.

```asm
; Source    M   X   Instruction       Interpretation
08:A1C7   8   8   REP #$10          ; Use 16-bit indices while requesting records.
08:A1C9   8  16   LDY #$0003        ; Start the loop at subtype 3.
08:A1CC   8  16   JSL $00DAB1       ; Search for the first free record.
```

### 08:A1D0

Claim one slot at a time.

```asm
; Source    M   X   Instruction       Interpretation
08:A1D0   8  16   BNE $08:A1DF      ; Stop at the first failure with earlier slots intact.
08:A1D2   8  16   INC $0000,X       ; Turn a zero status into one.
08:A1D5   8  16   STZ $000A,X       ; Select ID zero.
08:A1D8   8  16   TYA
08:A1D9   8  16   STA $000B,X       ; Write the unmodified countdown as subtype.
08:A1DC   8  16   DEY
08:A1DD   8  16   BPL $08:A1CC      ; Continue through subtype zero.
08:A1DF   8  16   SEP #$10
08:A1E1   8   8   RTS
```

### 08:A1E2

Request a pair of rising records.

```asm
; Source    M   X   Instruction       Interpretation
08:A1E2   8   8   REP #$10
08:A1E4   8  16   LDY #$0001        ; Start at one and include zero.
08:A1E7   8  16   JSL $00DAB1       ; Search the same twelve-slot pool.
```

### 08:A1EB

Draw a subtype only after a successful allocation.

```asm
; Source    M   X   Instruction       Interpretation
08:A1EB   8  16   BNE $08:A20B      ; No random draw for a failed slot.
08:A1ED   8  16   LDA #$81
08:A1EF   8  16   STA $0000,X       ; Write $81 directly so the restricted scan can initialize the slot.
08:A1F2   8  16   STZ $000A,X       ; Set the pool ID to zero.
08:A1F5   8  16   PHY               ; Preserve the loop count.
08:A1F6   8  16   JSL $08CB42       ; Advance the shared random state once.
08:A1FA   8  16   AND #$03          ; Use just two bits.
08:A1FC   8  16   XBA
08:A1FD   8  16   LDA #$00
08:A1FF   8  16   XBA               ; Clear the upper accumulator byte before transferring to Y16.
08:A200   8  16   TAY
08:A201   8  16   LDA $B041,Y       ; Read the four-entry subtype map.
08:A204   8  16   STA $000B,X       ; Store one of three negative subtype values.
08:A207   8  16   PLY               ; Recover the pair count.
08:A208   8  16   DEY
08:A209   8  16   BPL $08:A1E7      ; Try the other request while Y is nonnegative.
08:A20B   8  16   SEP #$10
08:A20D   8   8   RTS
```

### 00:DAB1

First-free search for the $F9EA pool.

```asm
; Source    M   X   Instruction       Interpretation
00:DAB1   8  16   REP #$30
00:DAB3  16  16   LDX #$0B48        ; Scan from $0B48.
00:DAB6  16  16   LDA $0000,X       ; Test status and outer phase together as a word.
00:DAB9  16  16   BEQ $00:DAFF      ; Zero returns the slot in X with Z set.
00:DABB  16  16   TXA
00:DABC  16  16   CLC
00:DABD  16  16   ADC #$0020        ; Advance $20 bytes.
00:DAC0  16  16   TAX
00:DAC1  16  16   CPX #$0CC8        ; Stop before $0CC8.
00:DAC4  16  16   BCC $00:DAB6
00:DAC6  16  16   SEP #$20
00:DAC8   8  16   LDA #$01          ; Failure returns one and leaves Z clear.
00:DACA   8  16   RTL
```

### 00:DAFF

Successful allocation return.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Keep the 16-bit index while setting Z and A8.
00:DB01   8  16   RTL
```

### 08:962F

Player action table.

```asm
; Source    M   X   Instruction       Interpretation
08:962F   8   8   LDX $02           ; Use the unscaled player action byte.
08:9631   8   8   JMP ($9634,X)     ; Offset $58 dispatches the controller for both producers.
```

### 08:9E21

Player action $58 phase dispatch.

```asm
; Source    M   X   Instruction       Interpretation
08:9E21   8   8   LDX $03           ; Offsets $00 through $1A are byte offsets.
08:9E23   8   8   JMP ($9E26,X)     ; Both constructors are reached by tail jumps from this table.
```

### 08:9E42

First visit sets up the four-record request.

```asm
; Source    M   X   Instruction       Interpretation
08:9E42   8   8   LDA #$18
08:9E44   8   8   STA $03           ; Select phase $18 before requesting any slots.
08:9E46   8   8   INC $1F4F
08:9E49   8   8   STZ $64
08:9E4B   8   8   LDA #$10
08:9E4D   8   8   TSB $87
08:9E4F   8   8   REP #$20
08:9E51  16   8   LDA #$0040
08:9E54  16   8   BIT $68
08:9E56  16   8   BVS $08:9E5B
08:9E58  16   8   LDA #$FFC0
08:9E5B  16   8   STA $1A           ; Pick signed horizontal motion using overflow from BIT.
08:9E5D  16   8   LDA #$0080
08:9E60  16   8   STA $1C           ; Set initial upward velocity.
08:9E62  16   8   STZ $A7
08:9E64  16   8   SEP #$20
08:9E66   8   8   LDA #$1E
08:9E68   8   8   STA $8B           ; Arm a 30-visit countdown.
08:9E6A   8   8   LDA #$79
08:9E6C   8   8   JSR $C65A         ; Select the player's sequence.
08:9E6F   8   8   JMP $A1C7         ; Tail-call the four-slot constructor. Failure does not reset the action.
```

### 08:9E72

Wait in phase $18.

```asm
; Source    M   X   Instruction       Interpretation
08:9E72   8   8   DEC $8B           ; Decrement before testing.
08:9E74   8   8   BNE $08:9E7A
08:9E76   8   8   LDA #$1A
08:9E78   8   8   STA $03           ; Select $1A after the thirtieth visit.
08:9E7A   8   8   JMP $C61F
```

### 08:9E7D

Phase $1A enables restricted processing.

```asm
; Source    M   X   Instruction       Interpretation
08:9E7D   8   8   LDA #$02
08:9E7F   8   8   STA $03           ; Advance the player phase.
08:9E81   8   8   LDA #$7E
08:9E83   8   8   STA $4E
08:9E85   8   8   LDA $00C1
08:9E88   8   8   STA $7FCD4B
08:9E8C   8   8   JSL $08A4DF
08:9E90   8   8   PHB
08:9E91   8   8   LDA #$20
08:9E93   8   8   STA $00C8
08:9E96   8   8   LDA #$33
08:9E98   8   8   LDX $1FAD
08:9E9B   8   8   CPX #$07
08:9E9D   8   8   BEQ $08:9EAA
08:9E9F   8   8   CPX #$08
08:9EA1   8   8   BEQ $08:9EAA
08:9EA3   8   8   LDX $1EAA
08:9EA6   8   8   BEQ $08:9EAA
08:9EA8   8   8   LDA #$03
08:9EAA   8   8   STA $00C5
08:9EAD   8   8   STA $00C6
08:9EB0   8   8   LDA #$04
08:9EB2   8   8   TRB $00C1
08:9EB5   8   8   LDA $00C1
08:9EB8   8   8   STA $1FA8
08:9EBB   8   8   STA $212E
08:9EBE   8   8   STZ $00C2
08:9EC1   8   8   LDA #$12
08:9EC3   8   8   STA $00C9
08:9EC6   8   8   LDA #$7F
08:9EC8   8   8   STA $00CA
08:9ECB   8   8   LDA #$08
08:9ECD   8   8   STA $00CB
08:9ED0   8   8   STA $00CC
08:9ED3   8   8   STA $00CD
08:9ED6   8   8   STA $8B
08:9ED8   8   8   JSL $08A59F
08:9EDC   8   8   REP #$31
08:9EDE  16  16   LDA #$0101
08:9EE1  16  16   STA $1F25         ; Store the low byte of $0101 into $1F25 along with its neighbor.
08:9EE4  16  16   STA $1F27
08:9EE7  16  16   STA $1F29
08:9EEA  16  16   STA $1F2A         ; The prior followers can now continue through their promoted status.
```

### 08:A05C

Seed the first pair-producing phase.

```asm
; Source    M   X   Instruction       Interpretation
08:A05C   8   8   DEC $4E           ; Decrement to zero before arming phase $0C.
08:A05E   8   8   BNE $08:A071
08:A060   8   8   LDA #$0C
08:A062   8   8   STA $03
08:A064   8   8   LDA #$20
08:A066   8   8   STA $4E           ; Set +$4E to $20.
08:A068   8   8   LDA #$10
08:A06A   8   8   STA $99           ; Set +$99 to $10.
08:A06C   8   8   LDA #$7A
08:A06E   8   8   JSR $C65A         ; Select the new player sequence.
08:A071   8   8   JMP $C65F         ; Advance the player sequence.
```

### 08:A074

Phase $0C requests two slots even on the phase change.

```asm
; Source    M   X   Instruction       Interpretation
08:A074   8   8   JSR $A20E
08:A077   8   8   JSR $A222
08:A07A   8   8   JSR $A276
08:A07D   8   8   JSR $A302
08:A080   8   8   JSR $A38E
08:A083   8   8   JSR $A430
08:A086   8   8   LDA $87           ; Toggle a player bit.
08:A088   8   8   EOR #$04
08:A08A   8   8   STA $87
08:A08C   8   8   LDA $4E
08:A08E   8   8   CLC
08:A08F   8   8   ADC #$16          ; Add $16 to +$4E with a $7F cap.
08:A091   8   8   CMP #$7F
08:A093   8   8   BCC $08:A097
08:A095   8   8   LDA #$7F
08:A097   8   8   STA $4E
08:A099   8   8   LDA $99
08:A09B   8   8   CLC
08:A09C   8   8   ADC #$18          ; Add $18 to +$99.
08:A09E   8   8   CMP #$7F
08:A0A0   8   8   BCC $08:A0A4
08:A0A2   8   8   LDA #$7E          ; Saturate values at or above $7F to $7E.
08:A0A4   8   8   STA $99
08:A0A6   8   8   CMP #$7E          ; Test for $7E after saturation.
08:A0A8   8   8   BNE $08:A0AE
08:A0AA   8   8   LDA #$0E
08:A0AC   8   8   STA $03           ; Schedule phase $0E.
08:A0AE   8   8   JSR $C65F         ; Advance the player sequence first.
08:A0B1   8   8   JMP $A1E2         ; Tail-call the pair constructor regardless of the comparison.
```

### 08:A0B4

Phase $0E initializes the second pair-producing phase.

```asm
; Source    M   X   Instruction       Interpretation
08:A0B4   8   8   LDA #$10
08:A0B6   8   8   STA $03           ; Select $10 for the next visit.
08:A0B8   8   8   LDA #$20
08:A0BA   8   8   STA $00C8
08:A0BD   8   8   LDA #$33
08:A0BF   8   8   LDX $1FAD
08:A0C2   8   8   CPX #$07
08:A0C4   8   8   BEQ $08:A0D1
08:A0C6   8   8   CPX #$08
08:A0C8   8   8   BEQ $08:A0D1
08:A0CA   8   8   LDX $1EAA
08:A0CD   8   8   BEQ $08:A0D1
08:A0CF   8   8   LDA #$03
08:A0D1   8   8   STA $00C5
08:A0D4   8   8   STA $00C6
08:A0D7   8   8   STZ $08D8
08:A0DA   8   8   STZ $4E           ; Start at radius zero.
08:A0DC   8   8   LDA #$01
08:A0DE   8   8   STA $99           ; Start with a one-unit step.
08:A0E0   8   8   REP #$30
08:A0E2  16  16   LDA $05
08:A0E4  16  16   SEC
08:A0E5  16  16   SBC $1E5D         ; Subtract camera X in 16 bits.
08:A0E8  16  16   STA $91           ; Remember the camera-relative origin. The boundary tests use only its low byte.
```

### 08:A10D

Phase $10 exits only when both horizontal boundary tests succeed.

```asm
; Source    M   X   Instruction       Interpretation
08:A10D   8   8   LDA #$00
08:A10F   8   8   STA $212B
08:A112   8   8   STZ $0000         ; Reset the boundary count.
08:A115   8   8   LDA $91
08:A117   8   8   CLC
08:A118   8   8   ADC $4E           ; Add the byte radius to the saved origin.
08:A11A   8   8   BCC $08:A121      ; Carry sets the first boundary flag.
08:A11C   8   8   INC $0000
08:A11F   8   8   LDA #$FF
08:A121   8   8   STA $0954
08:A124   8   8   STA $0957
08:A127   8   8   LDA $91
08:A129   8   8   SEC
08:A12A   8   8   SBC $4E           ; Subtract the same radius.
08:A12C   8   8   BCS $08:A133      ; Borrow sets the second boundary flag.
08:A12E   8   8   INC $0000
08:A131   8   8   LDA #$00
08:A133   8   8   STA $0953
08:A136   8   8   STA $0956
08:A139   8   8   LDA $0000
08:A13C   8   8   CMP #$02          ; Require a count of two.
08:A13E   8   8   BNE $08:A168      ; If missing either boundary, expand and issue a pair request.
08:A140   8   8   LDA #$12
08:A142   8   8   STA $03           ; Select $12 when both conditions hold.
08:A144   8   8   LDA #$3C
08:A146   8   8   STA $4E           ; Seed the following delay to sixty.
08:A148   8   8   REP #$20
08:A14A  16   8   LDA $9A
08:A14C  16   8   STA $0300
08:A14F  16   8   STZ $1F25         ; Clear the pool restrictions as a word.
08:A152  16   8   STZ $1F27
08:A155  16   8   STZ $1F29
08:A158  16   8   SEP #$20
08:A15A   8   8   STZ $1F2B
08:A15D   8   8   INC $00A1
08:A160   8   8   JSL $08A5C3
08:A164   8   8   JSR $A4D0
08:A167   8   8   RTS               ; Success returns without requesting a pair.
```

### 08:A168

Expand before a second-phase pair request.

```asm
; Source    M   X   Instruction       Interpretation
08:A168   8   8   LDA $4E
08:A16A   8   8   CLC
08:A16B   8   8   ADC $99           ; Increase radius by the step.
08:A16D   8   8   BCC $08:A171
08:A16F   8   8   LDA #$FF          ; Clamp overflow to $FF.
08:A171   8   8   STA $4E
08:A173   8   8   LDA $99
08:A175   8   8   CLC
08:A176   8   8   ADC #$02          ; Raise the step by two.
08:A178   8   8   CMP #$10
08:A17A   8   8   BCC $08:A17E
08:A17C   8   8   LDA #$10          ; Limit future steps to sixteen.
08:A17E   8   8   STA $99
08:A180   8   8   JSR $C65F         ; Advance the player sequence.
08:A183   8   8   JMP $A1E2         ; Request two slots even after radius saturation if the last boundary test failed.
```

### 08:A186

Delay after pair creation ends.

```asm
; Source    M   X   Instruction       Interpretation
08:A186   8   8   DEC $4E           ; Decrement the $3C timer.
08:A188   8   8   BNE $08:A18E
08:A18A   8   8   LDA #$14
08:A18C   8   8   STA $03           ; Select $14 on zero.
08:A18E   8   8   JMP $C65F
```

### 08:C65A

Local selection wrapper.

```asm
; Source    M   X   Instruction       Interpretation
08:C65A   8   8   JSL $08C690       ; Enter the same long service used by the follower.
08:C65E   8   8   RTS
```

### 08:C65F

Local advance wrapper.

```asm
; Source    M   X   Instruction       Interpretation
08:C65F   8   8   JSL $08C673       ; Advance the current sequence once.
08:C663   8   8   RTS
```

### 08:C673

Advance the duration and follow signed relative continuations.

```asm
; Source    M   X   Instruction       Interpretation
08:C673   8   8   PHP
08:C674   8   8   PHB
08:C675   8   8   SEP #$30
08:C677   8   8   DEC $13           ; Decrement the current duration.
08:C679   8   8   BNE $08:C6D8      ; Return through the common epilogue if still nonzero.
08:C67B   8   8   LDA #$2F
08:C67D   8   8   PHA
08:C67E   8   8   PLB               ; Read the next control record in bank $2F.
08:C67F   8   8   REP #$21
08:C681  16   8   LDA $14
08:C683  16   8   ADC #$0003        ; Add three to skip the current control record.
08:C686  16   8   LDY $0F           ; Check the previous marker's sign.
08:C688  16   8   BPL $08:C6C1      ; Without a sign bit, take the next record directly.
08:C68A  16   8   STA $14
08:C68C  16   8   ADC ($14)         ; Add the relative word at the continuation address.
08:C68E  16   8   BRA $08:C6C1      ; Use the same control reader as selection.
```

### 08:C690

Select family and initialize the sequence clock.

```asm
; Source    M   X   Instruction       Interpretation
08:C690   8   8   PHP
08:C691   8   8   PHB
08:C692   8   8   REP #$30
08:C694  16  16   STA $000E         ; Save the supplied selector separately from the object marker.
08:C697  16  16   LDA $16
08:C699  16  16   AND #$00FF
08:C69C  16  16   STA $000C
08:C69F  16  16   ASL A             ; Multiply the family by three to index long pointers.
08:C6A0  16  16   CLC
08:C6A1  16  16   ADC $000C
08:C6A4  16  16   TAX
08:C6A5  16  16   LDA $2FA000,X     ; Fetch the low word of the family address.
08:C6A9  16  16   STA $14
08:C6AB  16  16   SEP #$20
08:C6AD   8  16   LDA $2FA002,X     ; Fetch the bank of that same pointer.
08:C6B1   8  16   PHA
08:C6B2   8  16   PLB
08:C6B3   8  16   REP #$20
08:C6B5  16  16   LDA $000E
08:C6B8  16  16   AND #$00FF
08:C6BB  16  16   ASL A
08:C6BC  16  16   TAY
08:C6BD  16  16   LDA ($14),Y       ; Index the family by twice the selector.
08:C6BF  16  16   ADC $14           ; Add the relative word to the base.
08:C6C1  16  16   STA $14           ; Store the control record address.
08:C6C3  16  16   SEP #$30
08:C6C5   8   8   LDA ($14)
08:C6C7   8   8   STA $13           ; Set its duration.
08:C6C9   8   8   LDY #$01
08:C6CB   8   8   LDA ($14),Y
08:C6CD   8   8   STA $0F           ; Store the marker used by the timing tests.
08:C6CF   8   8   INY
08:C6D0   8   8   LDA ($14),Y
08:C6D2   8   8   STA $17
08:C6D4   8   8   LDA #$80
08:C6D6   8   8   TSB $17
08:C6D8   8   8   PLB               ; Restore the previous data bank.
08:C6D9   8   8   PLP
```

### 08:C6DA

Shared sequence service return.

```asm
; Source    M   X   Instruction       Interpretation
08:C6DA   8   8   RTL               ; Return after restoring flags.
```

### 00:D957

Add the Y acceleration byte, then subtract the X acceleration byte.

```asm
; Source    M   X   Instruction       Interpretation
00:D957   8   8   PHP
00:D958   8   8   REP #$20
00:D95A  16   8   CLC
00:D95B  16   8   LDA $1E
00:D95D  16   8   AND #$00FF        ; Zero-extend +$1E.
00:D960  16   8   ADC $1C           ; Add the amount to upward velocity.
00:D962  16   8   STA $1C
00:D964  16   8   SEC
00:D965  16   8   LDA $1F           ; Read +$1F for horizontal motion.
00:D967  16   8   AND #$00FF
00:D96A  16   8   SBC $1A
00:D96C  16   8   EOR #$FFFF        ; Negate the difference by complement and increment.
00:D96F  16   8   INC A
00:D970  16   8   STA $1A
00:D972  16   8   BRA $00:D9B0      ; Join the common displacement code with flags already saved.
```

### 00:D9B0

Integrate signed velocities into 16.8 coordinates.

```asm
; Source    M   X   Instruction       Interpretation
00:D9B0  16   8   REP #$21
00:D9B2  16   8   LDA $04
00:D9B4  16   8   ADC $1A           ; Add horizontal velocity to the low word of X.
00:D9B6  16   8   STA $04
00:D9B8  16   8   SEP #$20
00:D9BA   8   8   LDA #$00
00:D9BC   8   8   BIT $1B
00:D9BE   8   8   BPL $00:D9C1
00:D9C0   8   8   DEC A
00:D9C1   8   8   ADC $06           ; Include the sign and carry.
00:D9C3   8   8   STA $06
00:D9C5   8   8   REP #$20
00:D9C7  16   8   SEC
00:D9C8  16   8   LDA $07
00:D9CA  16   8   SBC $1C           ; Subtract the updated vertical velocity from the low word of Y.
00:D9CC  16   8   STA $07
00:D9CE  16   8   SEP #$20
00:D9D0   8   8   STZ $0000
00:D9D3   8   8   BIT $1D
00:D9D5   8   8   BPL $00:D9DA
00:D9D7   8   8   DEC $0000
00:D9DA   8   8   LDA $09
00:D9DC   8   8   SBC $0000         ; Propagate borrow to high Y.
00:D9DF   8   8   STA $09
00:D9E1   8   8   PLP               ; Restore widths from the acceleration service.
```

### 00:D9E2

Return after movement.

```asm
; Source    M   X   Instruction       Interpretation
00:D9E2   8   8   RTL               ; Resume the output call.
```

### 00:D834

Wide admission used by active followers.

```asm
; Source    M   X   Instruction       Interpretation
00:D834   8   8   REP #$20
00:D836  16   8   SEC
00:D837  16   8   LDA $05
00:D839  16   8   SBC $1E5D
00:D83C  16   8   CLC
00:D83D  16   8   ADC #$0060
00:D840  16   8   CMP #$01C0        ; Require relative integer X from -96 through 351.
00:D843  16   8   BCS $00:D854
00:D845  16   8   SEC
00:D846  16   8   LDA $08
00:D848  16   8   SBC $1E60
00:D84B  16   8   CLC
00:D84C  16   8   ADC #$0050
00:D84F  16   8   CMP #$0180        ; Require relative integer Y from -80 through 303.
00:D852  16   8   BCC $00:D87E
00:D854  16   8   SEP #$20
00:D856   8   8   STZ $0E           ; Clear the marker if out of range.
00:D858   8   8   RTL
```

### 00:D859

Narrow admission used by rising slots and held output.

```asm
; Source    M   X   Instruction       Interpretation
00:D859   8   8   REP #$20
00:D85B  16   8   SEC
00:D85C  16   8   LDA $05
00:D85E  16   8   SBC $1E5D
00:D861  16   8   CLC
00:D862  16   8   ADC #$0020
00:D865  16   8   CMP #$0140        ; Require relative X from -32 through 287.
00:D868  16   8   BCS $00:D879
00:D86A  16   8   SEC
00:D86B  16   8   LDA $08
00:D86D  16   8   SBC $1E60
00:D870  16   8   CLC
00:D871  16   8   ADC #$0010
00:D874  16   8   CMP #$0100        ; Require relative Y from -16 through 239.
00:D877  16   8   BCC $00:D87E
00:D879  16   8   SEP #$20
00:D87B   8   8   STZ $0E           ; Clear the marker on failure.
00:D87D   8   8   RTL
```

### 00:D87E

Accept before trying the queue.

```asm
; Source    M   X   Instruction       Interpretation
00:D87E  16   8   SEP #$20
00:D880   8   8   LDA #$81
00:D882   8   8   STA $0E           ; Set the marker to $81.
00:D884   8   8   SEP #$30
00:D886   8   8   LDX $12           ; Read the queue offset, initialized to zero in both branches.
00:D888   8   8   BPL $00:D88C
00:D88A   8   8   LDX #$0A
00:D88C   8   8   JMP ($D88F,X)     ; Enter the chosen queue.
```

### 00:DB5C

Clear shared header and marker words.

```asm
; Source    M   X   Instruction       Interpretation
00:DB5C   8   8   REP #$20
00:DB5E  16   8   STZ $00           ; Clear status and outer state.
00:DB60  16   8   STZ $02           ; Clear the subordinate state as well.
00:DB62  16   8   STZ $0E           ; Clear output and sequence markers. This routine leaves the fractional coordinates unchanged.
00:DB64  16   8   SEP #$20
00:DB66   8   8   RTL
```

### 08:CB42

Update shared random state.

```asm
; Source    M   X   Instruction       Interpretation
08:CB42   8   8   PHP
08:CB43   8   8   REP #$20
08:CB45  16   8   LDA $09D6         ; Begin with the two-byte seed.
08:CB48  16   8   ASL A
08:CB49  16   8   CLC
08:CB4A  16   8   ADC $09D6         ; Compute three times the old seed.
08:CB4D  16   8   XBA
08:CB4E  16   8   SEP #$20
08:CB50   8   8   STA $09D7         ; Feed back the high product byte.
08:CB53   8   8   CLC
08:CB54   8   8   ADC $09D6
08:CB57   8   8   STA $09D6         ; Store the low result byte used by the constructors.
08:CB5A   8   8   PLP               ; Restore the flags.
```

### 08:942C

Establish the reference player page.

```asm
; Source    M   X   Instruction       Interpretation
08:942C   8   8   PEA $09D8         ; Supply $09D8 for the player direct page.
08:942F   8   8   PLD               ; Install the player base used by the absolute reads in $01:8417.
```

### 08:9605

Consume an action request before dispatch and allow a later override.

```asm
; Source    M   X   Instruction       Interpretation
08:9605   8   8   JSR $C520         ; Check for a pending bit-5 request.
08:9608   8   8   JSR $BAE7
08:960B   8   8   JSR $BB8D
08:960E   8   8   JSR $BFAD
08:9611   8   8   LDA $A3
08:9613   8   8   BPL $08:962F      ; Without a signed queued request, keep the currently selected action.
08:9615   8   8   JSR $B99E
08:9618   8   8   BEQ $08:962F
08:961A   8   8   LDA $A3
08:961C   8   8   AND #$7F
08:961E   8   8   JSR $C664         ; An admitted queued request replaces the action.
08:9621   8   8   LDA $A5
08:9623   8   8   BPL $08:962D
08:9625   8   8   LDA #$80
08:9627   8   8   TRB $A5
08:9629   8   8   LDA $A6
08:962B   8   8   STA $03           ; A saved phase can be restored after the new action.
08:962D   8   8   STZ $A3           ; Clear the accepted request.
```

### 08:C520

Consume the Giga Crush request bit.

```asm
; Source    M   X   Instruction       Interpretation
08:C520   8   8   LDA #$20
08:C522   8   8   BIT $87           ; Test bit 5 in player +$87.
08:C524   8   8   BEQ $08:C52D      ; Skip without a request.
08:C526   8   8   TRB $87           ; Clear the consumed bit.
08:C528   8   8   LDA #$58
08:C52A   8   8   JSR $C664         ; Set action $58 and phase zero.
08:C52D   8   8   RTS
```

### 08:C664

Shared action setter.

```asm
; Source    M   X   Instruction       Interpretation
08:C664   8   8   STA $02           ; Write the unscaled player action.
08:C666   8   8   STZ $03           ; Reset the phase.
08:C668   8   8   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-service-019abf.md`
- `docs/parity/native-code/x2/x2-service-00d834.md`
- `docs/parity/native-code/x2/x2-service-08c690.md`
- `XSharp/Engine/Entities/Player.cs`
- `XSharp/Engine/BaseEngine.cs`
- `EnemyExtractor/RomImage.cs`
- `docs/parity/native-code/x2/x2-player-states.md`
- `XSharp/Engine/NativeGigaCrush.cs`
- `XSharp/Engine/Entities/PlayerGigaCrush.cs`
- `XSharp/Engine/Entities/Effects/X2GigaAmbientEffect.cs`
- `XSharpShared/Engine/Players/X2/X2GigaAmbientControl.cs`
- `XSharpShared/Engine/Players/X2/X2GigaCrushControl.cs`
- `XSharp.Tests/PlayerGigaCrushTests.cs`
- `XSharp.Tests/X2GigaAmbientTests.cs`
- `XSharp.Tests/Fixtures/Armor/x2-giga-small-updates.csv`

## Open questions

- The four followers have no placement rows in this pool. Mark initialization as visit 0. Delay expiry is visit 52. The first terminal marker is consumed at 58, when the second sequence immediately loses a count. The second terminal marker schedules retirement at 64 and visit 65 clears the header. All four corresponding traces in the existing fixture have those entry states. The trace records entry, not the moment the final clear returns.
- The 604 checked-in entry rows form four follower and fourteen rising lifetimes. I recomputed 586 adjacent transitions within those lifetimes. All 260 follower transitions matched integer X and Y, timer and both state bytes. The fourteen rising initializations and 312 later transitions matched 16.8 coordinates, upward speed, outer state, low marker presence and duration. This is an arithmetic comparison with a stored capture, not a fresh run, a C# test execution or proof of queue acceptance by the host.
- Under a fixed camera, vertical displacement after n moves is n times initial speed plus n times (n+1) divided by 16 in pixels. Starting at relative Y 239, the first upper-bound rejection occurs on move 50, 40 or 32 for initial speeds 2, 4 or 6. The next visit still moves while scheduling retirement. A slot initially rejected at Y 240 through 255 also gets one movement visit before clearing. No collision rule is required for these examples.
- Phase $0C issues five pair requests, including the transition visit. In $10 the radius must exceed the saved center and their sum must exceed 255. For centers 1 through 254 this takes 13 through 20 additional pair requests. At 0 or 255 no byte radius satisfies both conditions. This arithmetic observation does not establish reachable camera extremes. Successful creations are limited by the free slots on each call.
- XSharp's NativeGigaCrush reserves before subtype RNG, and its ambient control implements the two position draws and delayed cleanup. One conditional difference merits a camera-motion test. The ROM saves the relative center at $08:A0E8, while X2GigaCrushControl.Step case 16 recalculates the low byte using the current camera X. A changed camera could alter the last pair request and freeze release. The captured small-slot rows alone do not prove this happens. No end-to-end parity is asserted.
