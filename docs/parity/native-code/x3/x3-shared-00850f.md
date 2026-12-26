# X3 — Boss entrance requests through the synchronous $F9 service

USA X3 SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. Nine verified direct long calls select $00:850F, with selectors $58 through $5F and two distinct $58 callers. The routine temporarily selects direct page zero and requests mode $F9. For these nonzero selectors the shared CPU service clears the command queue and waits for acknowledgements before returning. All nine callers immediately replace A and test $00:1F39, which independently gates a second request via $00:84BC. The later stage comparison supplies the flags for room setup.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Temporary DP=$0000 | +$00 | 2 | Zero-extended selector. The widened add reads it back to complete the three-byte directory stride. | `00:83D9`, `00:83DC`, `00:83DF` |
| Temporary DP=$0000 | +$02 | 1 | Handshake mode saved from Y while the temporary DP is selected. The same offset in the actor contains its action and remains separate. | `00:8514`, `00:83D5`, `00:8415`, `00:84EC`, `00:8505` |
| Temporary DP=$0000 | +$10 | 3 | Indirect long base with low word $8000 and a variable bank. The 16-bit Y offset stays within the lower 15 bits. A rollover increments the bank. | `00:83ED`, `00:83F8`, `00:846A`, `00:8470`, `00:8473`, `00:848A`, `00:8497` |
| Global WRAM | $09A2 | 32 | Sixteen pairs of command and parameter. Nonzero requests erase every byte before waiting, including any existing pending pairs. | `00:8400`, `00:8404`, `00:8580`, `00:8584` |
| Global WRAM | $09D3 | 1 | Producer index in bytes. Reset to zero during the request. The cache-hit writer adds two and masks with $1E. | `00:8406`, `00:857D`, `00:858A`, `00:858C` |
| Global WRAM | $09D4 | 1 | Consumer index in bytes, reset together with the producer index. | `00:8409` |
| Global WRAM | $7E:FFFE | 1 | Expected handshake byte, sampled once before polling the matching port and set to one on normal completion. | `00:840C`, `00:8410`, `00:84B7` |
| Global WRAM | $7E:FFFD | 1 | Cached primary selector used by the optional wrapper. The direct $850F path does not itself update this byte. | `00:84E8`, `00:84F2` |
| Global WRAM | $1FB2 | 1 | Either of the two low bits suppresses the optional service at its inner entry. This gate does not guard the preceding direct request. | `00:84CD`, `00:84D0`, `00:84D2` |
| Global WRAM | $1F39 | 1 | Long-addressed gate in bank zero. Each reviewed caller tests this byte after the direct request and before selecting $27. | `13:E506`, `3F:E658`, `13:EACF`, `13:F2B6`, `07:BC83`, `03:C8D1`, `03:D0B7`, `13:DD15`, `39:9CAB` |
| Global WRAM | $1FAE | 1 | Stage byte compared with $0C. A shared compare returns flags for some callers and others compare inline. | `04:D8CF`, `04:D8D2`, `3F:E664`, `03:D0C3` |
| Global WRAM | $1F18 | 1 | Room setup number written only after the later stage condition. Repeated request selectors can lead to different numbers. | `13:E51A`, `3F:E66D`, `13:EAE3`, `13:F2CD`, `07:BC97`, `03:C8E8`, `03:D0CC`, `13:DD29`, `39:9CBF` |
| Global WRAM | $1F54 | 3 | Three adjacent bytes cleared ahead of action two by four sampled callers. The $07:BC75 path does not clear them in the shown block. | `13:E4F3`, `13:E4F6`, `13:E4F9`, `3F:E645`, `13:EABC`, `13:F29B` |
| Caller actor direct page | +$02 | 1 | Actor action set to two before the synchronous call. Saving and restoring DP protects this field from the temporary mode store at absolute $0002. | `13:E4FE`, `3F:E650`, `13:EAC7`, `13:F2A8`, `07:BC77`, `00:850F`, `00:8519` |
| Caller actor direct page | +$37 | 1 | Per-actor byte cleared on the $13:F297 path before action two. Its wider role is unresolved here. | `13:F2A4` |
| CPU hardware ports | $2140 | 2 | Control port and adjacent byte. Read together for readiness, written together inside the transfer and sampled by low-byte equality checks. | `00:8422`, `00:842A`, `00:8458`, `00:8460`, `00:84A3`, `00:84A9`, `00:84AC` |
| CPU hardware ports | $2142 | 2 | Low port polled against the expected latch. The later control header writes the high port first and the low port second. | `00:8410`, `00:848E`, `00:849A` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:8517` | `D5 83` | `00` | `00:83D5` | `00:8516` | Same-bank JSR in program bank $00. All direct entrance calls explicitly encode bank $00. |
| `00:8420` | `F5 80` | `00` | `00:80F5` | `00:841F` | Local jump used only by an unsupported mode. |
| `00:84C5` | `CA 84` | `00` | `00:84CA` | `00:84C4` | Call the optional selector gate. |
| `00:84E5` | `FD 84` | `00` | `00:84FD` | `00:84E4` | Visit the additional request list. |
| `00:84EF` | `D5 83` | `00` | `00:83D5` | `00:84EE` | Tail-call the primary mode-$FA request. |
| `00:84FB` | `79 85` | `00` | `00:8579` | `00:84FA` | Queue a cache-hit command. |
| `00:8508` | `D5 83` | `00` | `00:83D5` | `00:8507` | Issue an additional mode-$F9 request from the list. |
| `13:E4F0` | `CA D1 04` | encoded | `04:D1CA` | `13:E4EF` | Room entry before selector $5E. |
| `13:E503` | `0F 85 00` | encoded | `00:850F` | `13:E502` | Direct mode-$F9 request with selector $5E. |
| `13:E50F` | `BC 84 00` | encoded | `00:84BC` | `13:E50E` | Optional selector $27 for this entry. |
| `13:E513` | `CF D8 04` | encoded | `04:D8CF` | `13:E512` | Recompute stage flags for setup $07. |
| `13:E51E` | `DC B1 00` | encoded | `00:B1DC` | `13:E51D` | Long call after writing setup number $07. |
| `3F:E642` | `CA D1 04` | encoded | `04:D1CA` | `3F:E641` | Room entry before selector $5D. |
| `3F:E655` | `0F 85 00` | encoded | `00:850F` | `3F:E654` | Direct mode-$F9 request with selector $5D. |
| `3F:E661` | `BC 84 00` | encoded | `00:84BC` | `3F:E660` | Optional selector $27 for this entry. |
| `3F:E671` | `DC B1 00` | encoded | `00:B1DC` | `3F:E670` | Long call after writing setup number $0A. |
| `13:EAB9` | `CA D1 04` | encoded | `04:D1CA` | `13:EAB8` | Room entry before selector $5C. |
| `13:EACC` | `0F 85 00` | encoded | `00:850F` | `13:EACB` | Direct mode-$F9 request with selector $5C. |
| `13:EAD8` | `BC 84 00` | encoded | `00:84BC` | `13:EAD7` | Optional selector $27 for this entry. |
| `13:EADC` | `CF D8 04` | encoded | `04:D8CF` | `13:EADB` | Recompute stage flags for setup $08. |
| `13:EAE7` | `DC B1 00` | encoded | `00:B1DC` | `13:EAE6` | Long call after writing setup number $08. |
| `13:F298` | `CA D1 04` | encoded | `04:D1CA` | `13:F297` | Room entry before selector $5A. |
| `13:F2B3` | `0F 85 00` | encoded | `00:850F` | `13:F2B2` | Direct mode-$F9 request with selector $5A. |
| `13:F2BF` | `BC 84 00` | encoded | `00:84BC` | `13:F2BE` | Optional selector $27 for this entry. |
| `13:F2C6` | `CF D8 04` | encoded | `04:D8CF` | `13:F2C5` | Recompute stage flags for setup $06. |
| `13:F2D1` | `DC B1 00` | encoded | `00:B1DC` | `13:F2D0` | Long call after writing setup number $06. |
| `07:BC7A` | `CA D1 04` | encoded | `04:D1CA` | `07:BC79` | Room entry before selector $58. |
| `07:BC80` | `0F 85 00` | encoded | `00:850F` | `07:BC7F` | Direct mode-$F9 request with selector $58. |
| `07:BC8C` | `BC 84 00` | encoded | `00:84BC` | `07:BC8B` | Optional selector $27 for this entry. |
| `07:BC90` | `CF D8 04` | encoded | `04:D8CF` | `07:BC8F` | Recompute stage flags for setup $05. |
| `07:BC9B` | `DC B1 00` | encoded | `00:B1DC` | `07:BC9A` | Long call after writing setup number $05. |
| `03:C8CE` | `0F 85 00` | encoded | `00:850F` | `03:C8CD` | Direct mode-$F9 request with selector $5F. |
| `03:C8DA` | `BC 84 00` | encoded | `00:84BC` | `03:C8D9` | Optional selector $27 for this entry. |
| `03:C8E1` | `CF D8 04` | encoded | `04:D8CF` | `03:C8E0` | Recompute stage flags for setup $05. |
| `03:C8EC` | `DC B1 00` | encoded | `00:B1DC` | `03:C8EB` | Long call after writing setup number $05. |
| `03:D0B4` | `0F 85 00` | encoded | `00:850F` | `03:D0B3` | Direct mode-$F9 request with selector $5B. |
| `03:D0C0` | `BC 84 00` | encoded | `00:84BC` | `03:D0BF` | Optional selector $27 for this entry. |
| `03:D0D0` | `DC B1 00` | encoded | `00:B1DC` | `03:D0CF` | Long tail transfer after writing setup number $09. |
| `13:DD12` | `0F 85 00` | encoded | `00:850F` | `13:DD11` | Direct mode-$F9 request with selector $59. |
| `13:DD1E` | `BC 84 00` | encoded | `00:84BC` | `13:DD1D` | Optional selector $27 for this entry. |
| `13:DD22` | `CF D8 04` | encoded | `04:D8CF` | `13:DD21` | Recompute stage flags for setup $0B. |
| `13:DD2D` | `DC B1 00` | encoded | `00:B1DC` | `13:DD2C` | Long call after writing setup number $0B. |
| `39:9CA8` | `0F 85 00` | encoded | `00:850F` | `39:9CA7` | Direct mode-$F9 request with selector $58. |
| `39:9CB4` | `BC 84 00` | encoded | `00:84BC` | `39:9CB3` | Optional selector $27 for this entry. |
| `39:9CB8` | `CF D8 04` | encoded | `04:D8CF` | `39:9CB7` | Recompute stage flags for setup $04. |
| `39:9CC3` | `DC B1 00` | encoded | `00:B1DC` | `39:9CC2` | Long call after writing setup number $04. |
| `13:F2C3` | `13 FA` | `13` | `13:FA13` | `13:F2C2` | Local setup after the optional request in bank $13. |
| `03:C8DE` | `D9 CF` | `03` | `03:CFD9` | `03:C8DD` | Local setup after the optional request in bank $03. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:850F

Save the actor direct page, run the fixed-mode request and restore the actor.

```asm
; Source    M   X   Instruction       Interpretation
00:850F   8   8   PHD               ; The callers use M8 X8. PHD saves the full direct-page register. There is no PHP here.
00:8510   8   8   PEA $0000         ; Push a literal word zero so the first PLD selects global scratch instead of the actor.
00:8513   8   8   PLD
00:8514   8   8   LDY #$F9          ; The immediate is one byte. X16 would consume the following JSR opcode as part of Y.
00:8516   8   8   JSR $83D5         ; Enter the common handler with the original selector in A and mode $F9 in Y.
00:8519   8   8   PLD               ; The final PLD restores the caller direct page and sets N and Z from that word, preserving C and V.
00:851A   8   8   RTL               ; The completed transfer path leaves M8 X8, low A=1, X=0, C set and V clear. Y is a truncated work index.
```

### 00:83D5

Form a three-byte directory index from the low accumulator byte.

```asm
; Source    M   X   Instruction       Interpretation
00:83D5   8   8   STY $02           ; Store the mode byte at DP zero +$02 before widening the index.
00:83D7   8   8   REP #$30
00:83D9  16  16   AND #$00FF        ; Discard the old accumulator high byte.
00:83DC  16  16   STA $00           ; Save the unsigned selector as a word.
00:83DE  16  16   ASL A             ; The masked value cannot shift a one out of bit 15. This clears carry before ADC.
00:83DF  16  16   ADC $00           ; In binary mode add the original selector for an exact three-byte stride.
00:83E1  16  16   TAX
00:83E2  16  16   LDA $098000,X     ; Read the directory word with an explicit long operand.
00:83E6  16  16   AND #$7FFF        ; Y receives only the low 15 bits.
00:83E9  16  16   TAY
00:83EA  16  16   LDA #$8000
00:83ED  16  16   STA $10           ; The indirect base word stays $8000 while the bank byte and Y advance.
```

### 00:83EF

Read the third directory byte and distinguish the zero selector.

```asm
; Source    M   X   Instruction       Interpretation
00:83EF  16  16   SEP #$20          ; Narrow A only. X and Y retain the word index and offset.
00:83F1   8  16   LDA $098002,X     ; Use the byte at directory base plus two with the same X.
00:83F5   8  16   CLC
00:83F6   8  16   ADC #$09          ; Add nine after CLC and store the resulting bank byte.
00:83F8   8  16   STA $12
00:83FA   8  16   TXA               ; Only the low byte of 3 times the selector reaches A.
00:83FB   8  16   BEQ $00:8425      ; Three is odd, so among byte selectors only zero skips the queue reset.
```

### 00:83FD

Clear the entire two-byte command ring, reset its cursors and wait for synchronization.

```asm
; Source    M   X   Instruction       Interpretation
00:83FD   8  16   LDX #$001F        ; Set X to 31 in word mode.
00:8400   8  16   STZ $09A2,X       ; Zero one byte per iteration, from $09C1 down to $09A2.
00:8403   8  16   DEX
00:8404   8  16   BPL $00:8400      ; After index zero the decrement wraps to $FFFF and terminates the loop.
00:8406   8  16   STZ $09D3         ; Reset the producer cursor.
00:8409   8  16   STZ $09D4         ; Reset the consumer cursor.
00:840C   8  16   LDA $7EFFFE       ; Latch the expected value once.
00:8410   8  16   CMP $2142
00:8413   8  16   BNE $00:8410      ; Retry the port comparison without reloading the latch. No timeout is visible.
```

### 00:8415

Allow the two handshake modes only.

```asm
; Source    M   X   Instruction       Interpretation
00:8415   8  16   LDA $02           ; Read the saved mode, independent of the selector.
00:8417   8  16   CMP #$F9
00:8419   8  16   BEQ $00:8422      ; The direct entry always supplies $F9.
00:841B   8  16   CMP #$FA
00:841D   8  16   BEQ $00:8422      ; The adjacent service can supply $FA.
00:841F   8  16   JMP $80F5         ; Any other value reaching this test transfers to the fixed polling loop.
```

### 00:80F5

Unrecognized mode on the handshake path.

```asm
; Source    M   X   Instruction       Interpretation
00:80F5   8  16   LDA $007F5E
00:80F9   8  16   BRA $00:80F5      ; The backward branch is unconditional. The reviewed $F9 calls cannot take this path.
```

### 00:8422

Send the mode byte to the control port.

```asm
; Source    M   X   Instruction       Interpretation
00:8422   8  16   STA $2140         ; A valid mode is written before checking the 16-bit acknowledgement.
```

### 00:8425

Check readiness and start a transfer only on the expected response.

```asm
; Source    M   X   Instruction       Interpretation
00:8425   8  16   REP #$20          ; Selector zero reaches this test directly. Nonzero requests fall through from the mode write.
00:8427  16  16   LDA #$BBAA
00:842A  16  16   CMP $2140         ; Compare both low ports together against $BBAA.
00:842D  16  16   SEP #$20
00:842F   8  16   BNE $00:8415      ; A mismatch loops to mode selection. Narrowing A did not erase Z.
00:8431   8  16   LDA #$CC          ; The first control token is $CC.
00:8433   8  16   BRA $00:8469      ; Skip the byte loop until the header supplies a count.
```

### 00:8469

Read a control header with a banked pointer and a 15-bit offset.

```asm
; Source    M   X   Instruction       Interpretation
00:8469   8  16   PHA               ; Save the one-byte control token across the indexed reads.
00:846A   8  16   LDA [$10],Y
00:846C   8  16   XBA
00:846D   8  16   INY
00:846E   8  16   BPL $00:8475      ; After each increment of Y, a negative word means the offset reached $8000. Reset Y and increment the bank byte.
00:8470   8  16   LDY #$0000
00:8473   8  16   INC $12
00:8475   8  16   LDA [$10],Y
00:8477   8  16   XBA
00:8478   8  16   TAX               ; The two XBA operations have assembled the count in the full accumulator. TAX transfers the word because X is wide.
00:8479   8  16   INY
00:847A   8  16   BPL $00:8481
00:847C   8  16   LDY #$0000
00:847F   8  16   INC $12
00:8481   8  16   LDA [$10],Y
00:8483   8  16   XBA
00:8484   8  16   INY
00:8485   8  16   BPL $00:848C      ; The same bank rollover check applies within a header.
00:8487   8  16   LDY #$0000
00:848A   8  16   INC $12
00:848C   8  16   LDA [$10],Y
00:848E   8  16   STA $2143         ; Write the high control byte before its low counterpart.
00:8491   8  16   INY
00:8492   8  16   BPL $00:8499
00:8494   8  16   LDY #$0000
00:8497   8  16   INC $12
00:8499   8  16   XBA
00:849A   8  16   STA $2142         ; The fourth increment has already positioned Y after the header.
```

### 00:849D

Turn the count into a branch decision retained across the acknowledgement loop.

```asm
; Source    M   X   Instruction       Interpretation
00:849D   8  16   CPX #$0001        ; CPX sets carry exactly when the word count is nonzero.
00:84A0   8  16   LDA #$00
00:84A2   8  16   ROL A             ; Rotate that carry into a zero byte to produce 0 or 1 with new carry clear.
00:84A3   8  16   STA $2141
00:84A6   8  16   ADC #$7F          ; In binary mode, 0 + $7F clears V and 1 + $7F sets V.
00:84A8   8  16   PLA               ; Restore the token. PLA and the comparison below preserve the overflow decision.
00:84A9   8  16   STA $2140
00:84AC   8  16   CMP $2140
00:84AF   8  16   BNE $00:84AC      ; Wait for an exact echo, which sets C.
00:84B1   8  16   BVS $00:8435      ; A nonzero count enters the byte loop. A zero count ends the request with X=0.
00:84B3   8  16   SEP #$30          ; Force both widths back to eight bits, truncating Y.
00:84B5   8   8   LDA #$01
00:84B7   8   8   STA $7EFFFE       ; Publish one to the expected-value latch before RTS.
00:84BB   8   8   RTS
```

### 00:8435

Begin a nonempty transfer with counter zero.

```asm
; Source    M   X   Instruction       Interpretation
00:8435   8  16   LDA [$10],Y       ; Entered only when the status overflow test reported a nonzero count.
00:8437   8  16   INY
00:8438   8  16   BPL $00:843F      ; Check for the same 32 KiB offset rollover as in the header.
00:843A   8  16   LDY #$0000
00:843D   8  16   INC $12
00:843F   8  16   XBA
00:8440   8  16   LDA #$00          ; Initialize the byte counter.
00:8442   8  16   BRA $00:8456      ; The first iteration bypasses the preceding-byte echo check.
```

### 00:8444

Subsequent iterations wait for the preceding counter echo.

```asm
; Source    M   X   Instruction       Interpretation
00:8444   8  16   XBA
00:8445   8  16   LDA [$10],Y
00:8447   8  16   INY
00:8448   8  16   BPL $00:844F      ; Advance the indirect offset across bank boundaries.
00:844A   8  16   LDY #$0000
00:844D   8  16   INC $12
00:844F   8  16   XBA
00:8450   8  16   CMP $2140
00:8453   8  16   BNE $00:8450      ; Repeatedly sample the port until the existing low counter matches.
00:8455   8  16   INC A             ; Advance the byte counter with wraparound.
```

### 00:8456

Use a word write, a word count and a byte acknowledgement.

```asm
; Source    M   X   Instruction       Interpretation
00:8456   8  16   REP #$20
00:8458  16  16   STA $2140         ; Write the two low ports in one word operation.
00:845B  16  16   SEP #$20
00:845D   8  16   DEX               ; DEX still uses 16 bits.
00:845E   8  16   BNE $00:8444      ; Only a nonzero remaining count returns to the per-byte path.
00:8460   8  16   CMP $2140
00:8463   8  16   BNE $00:8460      ; Wait for the final echo. Equality supplies C=1.
00:8465   8  16   ADC #$03          ; In binary mode add four including that carry.
00:8467   8  16   BEQ $00:8465      ; If the byte wraps exactly to zero, repeat with carry still set and use four. Otherwise continue into the next header.
```

### 00:84BC

Optional follow-up request uses a separate, status-preserving wrapper.

```asm
; Source    M   X   Instruction       Interpretation
00:84BC   8   8   PHP               ; The caller has just loaded $27. Save P before changing widths.
00:84BD   8   8   REP #$20
00:84BF  16   8   PHD
00:84C0  16   8   PEA $0000
00:84C3  16   8   PLD               ; Use the same zero direct page for the adjacent routine.
00:84C4  16   8   JSR $84CA         ; A is wide on this JSR and the callee immediately narrows it.
00:84C7  16   8   PLD
00:84C8  16   8   PLP               ; Restore caller flags and widths after restoring its direct page.
```

### 00:84C9

Return to the entrance code after the optional request.

```asm
; Source    M   X   Instruction       Interpretation
00:84C9   8   8   RTL               ; Each reviewed caller used M8 X8 before PHP.
```

### 00:84CA

Apply a separate admission gate to the optional request.

```asm
; Source    M   X   Instruction       Interpretation
00:84CA  16   8   SEP #$20
00:84CC   8   8   PHA               ; Save only the low selector byte.
00:84CD   8   8   LDA $1FB2
00:84D0   8   8   BIT #$03          ; Test both low bits of $1FB2.
00:84D2   8   8   BEQ $00:84D6      ; Only a zero mask proceeds. Otherwise pop the saved byte and return without processing the request.
00:84D4   8   8   PLA
00:84D5   8   8   RTS
```

### 00:84D6

Dispatch the optional selector through indexed bytes in the current data bank.

```asm
; Source    M   X   Instruction       Interpretation
00:84D6   8   8   PLA
00:84D7   8   8   SEP #$30          ; Force byte registers.
00:84D9   8   8   TAY
00:84DA   8   8   LDA $8077,Y       ; Look up an offset from DB:$8077 using the selector.
00:84DD   8   8   TAY
00:84DE   8   8   LDA $8087,Y       ; Read its primary request at DB:$8087 plus that offset.
00:84E1   8   8   BEQ $00:84F1      ; A zero value selects a fallback using X.
00:84E3   8   8   PHA
00:84E4   8   8   JSR $84FD         ; Process the following list before restoring the saved primary value.
00:84E7   8   8   PLA
00:84E8   8   8   STA $7EFFFD       ; Publish the selected primary byte to the cache.
00:84EC   8   8   LDY #$FA          ; This final request uses mode $FA.
00:84EE   8   8   JMP $83D5         ; Tail-transfer to the same local helper. Its RTS returns to $84C7.
```

### 00:84F1

Zero primary value selects a cache check instead.

```asm
; Source    M   X   Instruction       Interpretation
00:84F1   8   8   TXA               ; Take the low byte of X. On the normal preceding $850F return X was zero.
00:84F2   8   8   CMP $7EFFFD
00:84F6   8   8   BNE $00:84E8      ; A mismatch takes the cache write and $FA path.
00:84F8   8   8   LDA #$FB
00:84FA   8   8   JMP $8579         ; A match tail-jumps to the queue writer with command $FB.
```

### 00:84FD

Issue zero or more additional mode-$F9 requests.

```asm
; Source    M   X   Instruction       Interpretation
00:84FD   8   8   LDA $8088,Y       ; Read the byte following the current primary or list item.
00:8500   8   8   CMP #$FF
00:8502   8   8   BEQ $00:850E      ; A $FF sentinel returns to the saved primary byte.
00:8504   8   8   PHY               ; Preserve the one-byte list index because the common request clobbers Y.
00:8505   8   8   LDY #$F9
00:8507   8   8   JSR $83D5         ; Use the short entry directly with DP already zero.
00:850A   8   8   PLY
00:850B   8   8   INY               ; Advance the restored index by one.
00:850C   8   8   BRA $00:84FD
```

### 00:850E

End of the optional request list.

```asm
; Source    M   X   Instruction       Interpretation
00:850E   8   8   RTS               ; This RTS belongs to the list helper. The direct long entry starts at the next instruction.
```

### 00:8579

Queue the cache-hit command as a two-byte pair.

```asm
; Source    M   X   Instruction       Interpretation
00:8579   8   8   SEP #$30
00:857B   8   8   LDY #$00          ; Set the parameter to zero.
00:857D   8   8   LDX $09D3         ; Fetch the producer byte index.
00:8580   8   8   STA $09A2,X       ; Store the command first.
00:8583   8   8   TYA
00:8584   8   8   STA $09A3,X       ; Store the parameter before publishing the updated cursor.
00:8587   8   8   INX
00:8588   8   8   INX
00:8589   8   8   TXA
00:858A   8   8   AND #$1E          ; Add two and mask with $1E to cycle through sixteen pairs.
00:858C   8   8   STA $09D3         ; No ring-full test precedes the write in this routine.
00:858F   8   8   RTS
```

### 04:D8CF

Recompute the stage condition after request handling.

```asm
; Source    M   X   Instruction       Interpretation
04:D8CF   8   8   LDA $1FAE         ; Read the low stage byte through DB.
04:D8D2   8   8   CMP #$0C          ; CMP sets Z exactly at $0C. RTL returns that flag unchanged.
04:D8D4   8   8   RTL
```

### 13:E4EF

Toxic Seahorse commits entrance action two before the direct request.

```asm
; Source    M   X   Instruction       Interpretation
13:E4EF   8   8   JSL $04D1CA       ; The room setup helper returns with byte widths.
13:E4F3   8   8   STZ $1F54         ; Clear the three adjacent global bytes.
13:E4F6   8   8   STZ $1F55
13:E4F9   8   8   STZ $1F56
13:E4FC   8   8   LDA #$02
13:E4FE   8   8   STA $02           ; Store the actor action before the wrapper borrows DP.
13:E500   8   8   LDA #$5E
13:E502   8   8   JSL $00850F       ; Selector $5E goes to the mode-$F9 service.
13:E506   8   8   LDA $001F39       ; Replace the return value with a long read of the separate follow-up gate.
13:E50A   8   8   BEQ $13:E512      ; A zero gate skips selector $27 only.
13:E50C   8   8   LDA #$27
13:E50E   8   8   JSL $0084BC
13:E512   8   8   JSL $04D8CF
13:E516   8   8   BNE $13:E521      ; Use the stage compare returned from $04:D8CF.
13:E518   8   8   LDA #$07
13:E51A   8   8   STA $1F18         ; Publish setup number seven only on stage $0C.
13:E51D   8   8   JSL $00B1DC
13:E521   8   8   RTL
```

### 3F:E641

Actor $55 compares the stage inline after the requests.

```asm
; Source    M   X   Instruction       Interpretation
3F:E641   8   8   JSL $04D1CA
3F:E645   8   8   STZ $1F54
3F:E648   8   8   STZ $1F55
3F:E64B   8   8   STZ $1F56
3F:E64E   8   8   LDA #$02
3F:E650   8   8   STA $02           ; Set action two.
3F:E652   8   8   LDA #$5D
3F:E654   8   8   JSL $00850F       ; Pass selector $5D.
3F:E658   8   8   LDA $001F39
3F:E65C   8   8   BEQ $3F:E664      ; Skip the separate $27 request when the long gate reads zero.
3F:E65E   8   8   LDA #$27
3F:E660   8   8   JSL $0084BC
3F:E664   8   8   LDA $1FAE
3F:E667   8   8   CMP #$0C
3F:E669   8   8   BNE $3F:E674      ; Skip setup outside stage $0C.
3F:E66B   8   8   LDA #$0A
3F:E66D   8   8   STA $1F18         ; Write setup number $0A.
3F:E670   8   8   JSL $00B1DC
3F:E674   8   8   RTL
```

### 13:EAB8

Actor $58 uses selector $5C and setup number eight.

```asm
; Source    M   X   Instruction       Interpretation
13:EAB8   8   8   JSL $04D1CA
13:EABC   8   8   STZ $1F54
13:EABF   8   8   STZ $1F55
13:EAC2   8   8   STZ $1F56
13:EAC5   8   8   LDA #$02
13:EAC7   8   8   STA $02           ; Advance to action two.
13:EAC9   8   8   LDA #$5C
13:EACB   8   8   JSL $00850F       ; The service selector differs from the actor ID.
13:EACF   8   8   LDA $001F39
13:EAD3   8   8   BEQ $13:EADB      ; Only the follow-up depends on the gate.
13:EAD5   8   8   LDA #$27
13:EAD7   8   8   JSL $0084BC
13:EADB   8   8   JSL $04D8CF
13:EADF   8   8   BNE $13:EAEA      ; Use a fresh stage result before publishing the room setup.
13:EAE1   8   8   LDA #$08
13:EAE3   8   8   STA $1F18
13:EAE6   8   8   JSL $00B1DC
13:EAEA   8   8   RTL
```

### 13:F297

Actor $59 also clears local and shared state before selector $5A.

```asm
; Source    M   X   Instruction       Interpretation
13:F297   8   8   JSL $04D1CA
13:F29B   8   8   STZ $1F54
13:F29E   8   8   STZ $1F55
13:F2A1   8   8   STZ $1F56
13:F2A4   8   8   STZ $37           ; Clear the actor byte at +$37.
13:F2A6   8   8   LDA #$02
13:F2A8   8   8   STA $02           ; Advance the action.
13:F2AA   8   8   LDA #$00
13:F2AC   8   8   STA $7FCD90       ; Clear one byte through a full long store before the request.
13:F2B0   8   8   LDA #$5A
13:F2B2   8   8   JSL $00850F       ; Pass selector $5A.
13:F2B6   8   8   LDA $001F39
13:F2BA   8   8   BEQ $13:F2C2      ; Both paths meet at the local setup call.
13:F2BC   8   8   LDA #$27
13:F2BE   8   8   JSL $0084BC
13:F2C2   8   8   JSR $FA13         ; The local routine restores byte mode at $13:FA65 before RTS.
13:F2C5   8   8   JSL $04D8CF
13:F2C9   8   8   BNE $13:F2D4      ; Only stage $0C publishes number six.
13:F2CB   8   8   LDA #$06
13:F2CD   8   8   STA $1F18
13:F2D0   8   8   JSL $00B1DC
13:F2D4   8   8   RTL
```

### 07:BC75

Actor $15 uses the opposite stage branch after the same request sequence.

```asm
; Source    M   X   Instruction       Interpretation
07:BC75   8   8   LDA #$02
07:BC77   8   8   STA $02           ; Commit action two before the room helper.
07:BC79   8   8   JSL $04D1CA
07:BC7D   8   8   LDA #$58
07:BC7F   8   8   JSL $00850F       ; Pass $58, also used by another caller.
07:BC83   8   8   LDA $001F39
07:BC87   8   8   BEQ $07:BC8F      ; Skip selector $27 when the gate is zero.
07:BC89   8   8   LDA #$27
07:BC8B   8   8   JSL $0084BC
07:BC8F   8   8   JSL $04D8CF
07:BC93   8   8   BEQ $07:BC9E      ; BEQ returns on stage $0C. This is the opposite sense to the BNE used by several bosses.
07:BC95   8   8   LDA #$05
07:BC97   8   8   STA $1F18         ; Write number five only when the stage differs from $0C.
07:BC9A   8   8   JSL $00B1DC
07:BC9E   8   8   RTS               ; The local caller returns with RTS.
```

### 03:C8CB

Additional selector $5F site with an intervening local setup.

```asm
; Source    M   X   Instruction       Interpretation
03:C8CB   8   8   LDA #$5F
03:C8CD   8   8   JSL $00850F       ; Call the same mode-$F9 service.
03:C8D1   8   8   LDA $001F39
03:C8D5   8   8   BEQ $03:C8DD      ; The gate controls only the optional request.
03:C8D7   8   8   LDA #$27
03:C8D9   8   8   JSL $0084BC
03:C8DD   8   8   JSR $CFD9         ; This local routine narrows both registers at $03:D034.
03:C8E0   8   8   JSL $04D8CF
03:C8E4   8   8   BNE $03:C8EF      ; BNE skips setup number five outside stage $0C.
03:C8E6   8   8   LDA #$05
03:C8E8   8   8   STA $1F18
03:C8EB   8   8   JSL $00B1DC
03:C8EF   8   8   RTL
```

### 03:D0B1

Additional selector $5B site uses a long tail transfer.

```asm
; Source    M   X   Instruction       Interpretation
03:D0B1   8   8   LDA #$5B
03:D0B3   8   8   JSL $00850F       ; The following long read replaces the service result.
03:D0B7   8   8   LDA $001F39
03:D0BB   8   8   BEQ $03:D0C3      ; The zero branch bypasses $27.
03:D0BD   8   8   LDA #$27
03:D0BF   8   8   JSL $0084BC
03:D0C3   8   8   LDA $1FAE
03:D0C6   8   8   CMP #$0C
03:D0C8   8   8   BNE $03:D0D3      ; Compare the stage inline.
03:D0CA   8   8   LDA #$09
03:D0CC   8   8   STA $1F18         ; Publish setup number nine.
03:D0CF   8   8   JML $00B1DC       ; JML transfers the original long return directly to the room helper.
```

### 03:D0D3

Return when the stage comparison fails.

```asm
; Source    M   X   Instruction       Interpretation
03:D0D3   8   8   RTL               ; The nonmatching stage does not call the setup helper.
```

### 13:DD0F

Additional selector $59 site publishes number $0B on stage $0C.

```asm
; Source    M   X   Instruction       Interpretation
13:DD0F   8   8   LDA #$59
13:DD11   8   8   JSL $00850F       ; The long operand encodes bank zero.
13:DD15   8   8   LDA $001F39
13:DD19   8   8   BEQ $13:DD21      ; Skip the secondary call on a zero gate.
13:DD1B   8   8   LDA #$27
13:DD1D   8   8   JSL $0084BC
13:DD21   8   8   JSL $04D8CF
13:DD25   8   8   BNE $13:DD30      ; An ordinary room skips the later setup.
13:DD27   8   8   LDA #$0B
13:DD29   8   8   STA $1F18
13:DD2C   8   8   JSL $00B1DC
13:DD30   8   8   RTL
```

### 39:9CA5

Additional selector $58 site uses setup number four.

```asm
; Source    M   X   Instruction       Interpretation
39:9CA5   8   8   LDA #$58
39:9CA7   8   8   JSL $00850F       ; This selector matches $07:BC7F despite the different stage branch.
39:9CAB   8   8   LDA $001F39
39:9CAF   8   8   BEQ $39:9CB7      ; A zero gate skips the secondary request.
39:9CB1   8   8   LDA #$27
39:9CB3   8   8   JSL $0084BC
39:9CB7   8   8   JSL $04D8CF
39:9CBB   8   8   BNE $39:9CC6      ; BNE skips setup outside stage $0C.
39:9CBD   8   8   LDA #$04
39:9CBF   8   8   STA $1F18         ; Publish number four for this room.
39:9CC2   8   8   JSL $00B1DC
39:9CC6   8   8   RTL
```

## Sources

- `docs/parity/native-code/x3/x3-toxic-seahorse.md`
- `docs/parity/native-code/x3/x3-service-04d8cf.md`
- `docs/parity/native-code/x3/x3-service-01802b.md`
- `XSharp.Bosses.X3/ToxicSeahorse.cs`
- `XSharp.Bosses.X3/Controllers/ToxicSeahorseControl.cs`
- `XSharp.Tests/X3ToxicSeahorseControlTests.cs`

## Open questions

- Analysis stops at CPU-side request handling. Directory contents, transferred material and the hardware-side implementation were excluded. Port response latency, concurrent interrupts and time spent waiting are unmeasured. No timeout or failure status is visible in this path.
- Binary arithmetic assumes decimal mode clear. The callers use byte widths and a DB mapping low WRAM and I/O. The fixed bank-zero long operands and local bank-zero JSRs were checked against the image. The $80 mirror has identical bytes but is not the bank encoded by these nine calls.
- ToxicSeahorseControl.Enter advances to action two and emits BeginRoom for an admitted room. Its managed host makes the $27 request conditional on ENABLE_OST. These inspected methods do not model the distinct $5E transfer, queue clearing or the two native gates. The managed admission tests do not establish hardware timing or wider host behavior.
