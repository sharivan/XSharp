# X2 — Pararoid V-1 flight carry and lethal drop selection

X2 USA SHA-1 637079014421563283CDED6AEAA0604597B2E33C. All five earlier source spans match. On both standard type 3 update paths the carry entering the V-1 is known. The byte shift at $00:D223 doubles ID $10 to $20 and clears carry. The state and phase selectors preserve it. Both movement helpers save and restore P, and so does the optional animation selection. Without a turn, phases $00 and $04 therefore use zero carry at $01:BC88. The default entryCarry=false in PararoidV1Motion matches this route. Phases $02 and $06 use the anchor comparison, and a turn replaces either source with the horizontal subtraction carry. The fourteen matching ROM records from the $29:D3D1 directory agree with the X2 packages, eight in stage 01 and six in stage 11 decimal, all with subtype zero. Placement does not establish execution.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| V-1 direct page in the $40-byte type 3 pool | +$00 | 1 | Slot activity. The ordinary loop accepts nonzero, the restricted dispatch requires bit 7. | `00:D1C9`, `00:D1EB` |
| V-1 direct page in the $40-byte type 3 pool | +$01 | 1 | Bank-$01 state table byte offset. $00 initializes, $02 flies, $04 charges, $06 is a do-nothing entry. | `01:BBB6`, `01:BBBB`, `01:BCBF`, `01:BDDA` |
| V-1 direct page in the $40-byte type 3 pool | +$02 | 1 | Flight phase, an even byte offset $00..$06 restored after charging. | `01:BC4D`, `01:BC51`, `01:BCB9`, `01:BCC1`, `01:BCF9`, `01:BD25`, `01:BD58`, `01:BD84`, `01:BDD6` |
| V-1 direct page in the $40-byte type 3 pool | +$03 | 1 | Phase or charge substep. Offset zero initializes and falls through, offset two resumes. | `01:BC4F`, `01:BCB5`, `01:BCC3`, `01:BCD4`, `01:BCFE`, `01:BD2A`, `01:BD5D`, `01:BD89`, `01:BD94`, `01:BDD2` |
| V-1 direct page in the $40-byte type 3 pool | +$04 | 3 | Little-endian X position in 1/256 pixels. Integer word begins at +$05. | `00:D9B2`, `00:D9B6`, `00:D9C3`, `01:BC6B`, `01:BC9E`, `08:DFE6` |
| V-1 direct page in the $40-byte type 3 pool | +$07 | 3 | Little-endian Y position in 1/256 pixels. Initialization clears the fraction, leaving the integer word at +$08. | `01:BC25`, `01:BC37`, `01:BC86`, `01:BD17`, `01:BD76`, `00:D9CC`, `00:D9DF` |
| V-1 direct page in the $40-byte type 3 pool | +$0A | 1 | Type 3 actor ID. $10 clears carry when shifted left as a byte. | `00:D221`, `00:D223` |
| V-1 direct page in the $40-byte type 3 pool | +$0B | 1 | Placement parameter ORed with the slot's current attribute byte. | `01:BC05`, `01:BC07` |
| V-1 direct page in the $40-byte type 3 pool | +$0E | 1 | Submission status. The common dispatcher clears its high bit before the actor runs. | `00:D21F` |
| V-1 direct page in the $40-byte type 3 pool | +$11 | 1 | Bit 6 selects right when set. Bits 1..3 are restored before dispatch and cleared on a reported weapon hit. | `01:BBB4`, `01:BBCF`, `01:BC07`, `01:BC09`, `01:BC2E`, `01:BC60`, `01:BC73`, `01:BCA5`, `01:BDA1`, `01:BDC1` |
| V-1 direct page in the $40-byte type 3 pool | +$1A | 2 | Signed horizontal velocity in 1/256 pixel per update. Flight magnitude 128 and charge magnitude 1280. | `01:BC35`, `01:BC78`, `01:BDA8`, `01:BDC8`, `00:D9B4` |
| V-1 direct page in the $40-byte type 3 pool | +$1C | 2 | Signed upward speed, subtracted from position. Starts at -640 and resets to +640 on entering phase four. | `01:BC3E`, `01:BCEB`, `01:BD40`, `01:BD4A`, `00:D99C`, `00:D9AB`, `00:D9CA` |
| V-1 direct page in the $40-byte type 3 pool | +$1E | 1 | Unsigned change in upward speed. Helpers mask the wider read to its low byte. | `01:BC03`, `01:BCE3`, `01:BD0D`, `01:BD39`, `01:BD6C`, `00:D991`, `00:D9A4` |
| V-1 direct page in the $40-byte type 3 pool | +$20 | 2 | Hitbox word $C2CE for the data bank. Bank $06 gives a centered 11 by 13 half-size descriptor. | `01:BC43` |
| V-1 direct page in the $40-byte type 3 pool | +$26 | 1 | Contact damage initialized to two. | `01:BC15` |
| V-1 direct page in the $40-byte type 3 pool | +$27 | 1 | Initial health four. The wrapper checks only bits 0 through 6 after a weapon hit. | `01:BC11`, `01:BBD1`, `01:BBD3` |
| V-1 direct page in the $40-byte type 3 pool | +$28 | 1 | Damage response row set to one after initialization. | `01:BBFF` |
| V-1 direct page in the $40-byte type 3 pool | +$33 | 1 | Nonzero blocks the optional player contact call. | `01:BC1D`, `01:BBE5` |
| V-1 direct page in the $40-byte type 3 pool | +$34 | 1 | Flight-only turn countdown, initialized to one and reloaded to 21. | `01:BC21`, `01:BC56`, `01:BC5C` |
| V-1 direct page in the $40-byte type 3 pool | +$35 | 1 | Saved mask of bits 1 through 3 of the merged attributes. | `01:BBB2`, `01:BC0D` |
| V-1 direct page in the $40-byte type 3 pool | +$36 | 2 | Initial integer Y. Its unsigned CMP carry can differ from the sign that chooses a phase transition. | `01:BC39`, `01:BD15`, `01:BD74` |
| V-1 direct page in the $40-byte type 3 pool | +$38 | 1 | Saved substep, taken after the interrupted flight phase executes. | `01:BCB7`, `01:BDD0` |
| V-1 direct page in the $40-byte type 3 pool | +$39 | 1 | Saved phase, taken after the interrupted flight phase executes. | `01:BCBB`, `01:BDD4` |
| V-1 direct page in the $40-byte type 3 pool | +$3A | 1 | Timer shared between the ten-update attack check and 25 charge movements. Initially one. | `01:BC23`, `01:BC7C`, `01:BC82`, `01:BD98`, `01:BDB6`, `01:BDCE` |
| WRAM low mirror | $09DD | 2 | Player integer X. The turn tests a word difference but charge eligibility uses just its low byte. | `01:BC67`, `01:BC9A`, `01:BCA0` |
| WRAM low mirror | $09E0 | 2 | Player integer Y in the strict vertical distance test. | `01:BC8C` |
| Data bank $06 | $B0BE | 8 | Drop row five. Weights $B2, zero, zero, $30, $1E, zero, zero, zero give 178, 48 and 30 possible byte values in the three selected buckets. | `08:DFF9`, `08:DFFE`, `08:E000` |
| Allocated item base in X | +$0A | 2 | Two distinct bytes. Item ID one and subtype zero or one. No parent pointer is assigned by this routine. | `08:DFDB`, `08:DFE1` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:D1CE` | `11 D2` | `00` | `00:D211` | `00:D1CD` | Normal dispatch with saved position. |
| `00:D1F2` | `1B D2` | `00` | `00:D21B` | `00:D1F1` | Restricted dispatch without a new position snapshot. |
| `00:FBAE` | `AE FC` | `00` | `00:FCAE` | `00:D225` | Word index $10 at base $FB8E, selected by byte offset $20. |
| `00:FCAF` | `B2 BB 01` | encoded | `01:BBB2` | `00:FCAE` | Direct long call to the V-1 body. |
| `01:BBF1` | `F9 BB` | `01` | `01:BBF9` | `01:BBB8` | Initialize and enter flight. |
| `01:BBF3` | `51 BC` | `01` | `01:BC51` | `01:BBB8` | Ordinary flight. |
| `01:BBF5` | `89 BD` | `01` | `01:BD89` | `01:BBB8` | Horizontal charge. |
| `01:BBF7` | `E1 BD` | `01` | `01:BDE1` | `01:BBB8` | Immediate return. |
| `01:BCCC` | `D4 BC` | `01` | `01:BCD4` | `01:BC53` | Flight phase 0. Bank-local absolute word. |
| `01:BCCE` | `FE BC` | `01` | `01:BCFE` | `01:BC53` | Flight phase 2. Bank-local absolute word. |
| `01:BCD0` | `2A BD` | `01` | `01:BD2A` | `01:BC53` | Flight phase 4. Bank-local absolute word. |
| `01:BCD2` | `5D BD` | `01` | `01:BD5D` | `01:BC53` | Flight phase 6. Bank-local absolute word. |
| `01:BCD9` | `DD BC` | `01` | `01:BCDD` | `01:BCD6` | Phase zero initialization at offset zero. |
| `01:BCDB` | `E5 BC` | `01` | `01:BCE5` | `01:BCD6` | Phase zero continuation at offset two. |
| `01:BD03` | `07 BD` | `01` | `01:BD07` | `01:BD00` | Phase two initialization at offset zero. |
| `01:BD05` | `0F BD` | `01` | `01:BD0F` | `01:BD00` | Phase two continuation at offset two. |
| `01:BD2F` | `33 BD` | `01` | `01:BD33` | `01:BD2C` | Phase four initialization at offset zero. |
| `01:BD31` | `44 BD` | `01` | `01:BD44` | `01:BD2C` | Phase four continuation at offset two. |
| `01:BD62` | `66 BD` | `01` | `01:BD66` | `01:BD5F` | Phase six initialization at offset zero. |
| `01:BD64` | `6E BD` | `01` | `01:BD6E` | `01:BD5F` | Phase six continuation at offset two. |
| `01:BD8E` | `92 BD` | `01` | `01:BD92` | `01:BD8B` | Charge initialization at offset zero. |
| `01:BD90` | `B2 BD` | `01` | `01:BDB2` | `01:BD8B` | Charge continuation at offset two. |
| `01:BC4A` | `90 C6 08` | encoded | `08:C690` | `01:BC49` | Initialize animation while preserving status. |
| `01:BCE6` | `A0 D9 00` | encoded | `00:D9A0` | `01:BCE5` | Phase zero acceleration. |
| `01:BD10` | `A0 D9 00` | encoded | `00:D9A0` | `01:BD0F` | Phase two acceleration. |
| `01:BD45` | `8D D9 00` | encoded | `00:D98D` | `01:BD44` | Phase four deceleration. |
| `01:BD6F` | `8D D9 00` | encoded | `00:D98D` | `01:BD6E` | Phase six deceleration. |
| `01:BDB3` | `E3 D9 00` | encoded | `00:D9E3` | `01:BDB2` | Charge integrates only X. |
| `01:BBC2` | `13 D8 00` | encoded | `00:D813` | `01:BBC1` | Retirement region test. |
| `01:BBC8` | `9A D7 08` | encoded | `08:D79A` | `01:BBC7` | Weapon interaction scan. |
| `01:BBD8` | `F0 E0 08` | encoded | `08:E0F0` | `01:BBD7` | Destruction request. |
| `01:BBDE` | `F5 DF 08` | encoded | `08:DFF5` | `01:BBDD` | Drop picker for row five. |
| `01:BBE2` | `4B DB 00` | encoded | `00:DB4B` | `01:BBE1` | Tail transfer to release. |
| `08:DFFB` | `42 CB 08` | encoded | `08:CB42` | `08:DFFA` | Single random byte. |
| `08:DFD1` | `7D DA 00` | encoded | `00:DA7D` | `08:DFD0` | Item allocation request. |
| `08:E00D` | `35 E0` | `08` | `08:E035` | `08:E00A` | Bucket zero returns without an item. |
| `08:E013` | `21 E0` | `08` | `08:E021` | `08:E00A` | Bucket three requests subtype one. |
| `08:E015` | `1D E0` | `08` | `08:E01D` | `08:E00A` | Bucket four requests subtype zero. |
| `08:E024` | `CB DF` | `08` | `08:DFCB` | `08:E023` | Allocate an item for either nonempty bucket. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:D1C7

Normal pass in the fifteen-slot pool.

```asm
; Source    M   X   Instruction       Interpretation
00:D1C7  16   8   SEP #$30          ; SEP selects byte A and indexes. D starts at $0D18 and advances by $40 up to but excluding $10D8.
00:D1C9   8   8   LDA $00
00:D1CB   8   8   BEQ $00:D1D0      ; Ignore a zero activity byte.
00:D1CD   8   8   JSR $D211         ; Enter the saved-position path before type dispatch.
```

### 00:D1E9

Restricted pass in the same pool.

```asm
; Source    M   X   Instruction       Interpretation
00:D1E9  16   8   SEP #$30          ; Again narrow A and both indexes.
00:D1EB   8   8   LDA $00
00:D1ED   8   8   BEQ $00:D1FE      ; Inactive slots skip dispatch.
00:D1EF   8   8   BPL $00:D1F6      ; Nonnegative active slots only take the separate submission path.
00:D1F1   8   8   JSR $D21B         ; Negative slots enter the common selector directly.
00:D1F4   8   8   BRA $00:D1FE      ; Rejoin the restricted loop.
```

### 00:D211

Derive the carry at the event veneer.

```asm
; Source    M   X   Instruction       Interpretation
00:D211   8   8   REP #$20
00:D213  16   8   LDA $05
00:D215  16   8   STA $22           ; Save previous integer X in the normal pass.
00:D217  16   8   LDA $08
00:D219  16   8   STA $24           ; Save previous integer Y.
00:D21B  16   8   SEP #$20          ; Common path for both passes. A remains a byte and X is already narrow.
00:D21D   8   8   LDA #$80
00:D21F   8   8   TRB $0E           ; Clear the high bit of the submission byte.
00:D221   8   8   LDA $0A           ; Read actor ID, $10 for V-1.
00:D223   8   8   ASL A             ; The byte shift produces $20 and C=0. TAX, indirect JMP and JSL leave C unchanged.
00:D224   8   8   TAX
00:D225   8   8   JMP ($FB8E,X)     ; Read the bank-$00 word at $FB8E+$20. The corresponding bank-$80 mirror contains the same veneer.
```

### 00:FCAE

Enter the V-1 controller.

```asm
; Source    M   X   Instruction       Interpretation
00:FCAE   8   8   JSL $01BBB2       ; Pass the slot direct page and C=0 to bank $01.
00:FCB2   8   8   RTS               ; Return to the appropriate slot loop.
```

### 01:BBB2

Restore masked attributes and dispatch the body.

```asm
; Source    M   X   Instruction       Interpretation
01:BBB2   8   8   LDA $35
01:BBB4   8   8   TSB $11           ; Restore bits saved in +$35 without changing C.
01:BBB6   8   8   LDX $01           ; Read the unscaled byte offset $00, $02, $04 or $06.
01:BBB8   8   8   JSR ($BBF1,X)     ; Call a bank-$01 word at $BBF1 plus X. No carry-changing instruction precedes the handler.
01:BBBB   8   8   LDA $01
01:BBBD   8   8   CMP #$06
01:BBBF   8   8   BEQ $01:BBED      ; State $06 bypasses culling and both collision calls here.
01:BBC1   8   8   JSL $00D813       ; Compare camera-relative X plus 64 to 384, then Y plus 64 to 352, unsigned words. The helper returns with byte A.
01:BBC5   8   8   BCS $01:BBE1      ; Either outside comparison goes straight to slot release without a drop draw.
01:BBC7   8   8   JSL $08D79A       ; Scan weapons. The zero return and the hit exit restore byte registers.
01:BBCB   8   8   BEQ $01:BBE5      ; No reported hit skips the damage branch.
01:BBCD   8   8   LDA #$0E
01:BBCF   8   8   TRB $11           ; Clear attribute bits 1 through 3 for this update.
01:BBD1   8   8   LDA $27
01:BBD3   8   8   AND #$7F          ; Use the low seven bits of health.
01:BBD5   8   8   BNE $01:BBE5      ; A surviving hit continues to the contact gate.
01:BBD7   8   8   JSL $08E0F0       ; Request a destruction effect before selecting a drop. The path restores P at $08:E0EE.
01:BBDB   8   8   LDA #$05          ; Select weight row five.
01:BBDD   8   8   JSL $08DFF5       ; One call to the drop picker, independent of the movement state.
01:BBE1   8   8   JML $00DB4B       ; Tail-call common retirement, including on failed allocation.
```

### 01:BBE5

Optional contact and submission.

```asm
; Source    M   X   Instruction       Interpretation
01:BBE5   8   8   LDA $33
01:BBE7   8   8   BNE $01:BBED      ; A nonzero +$33 suppresses the contact call. Initialization clears this byte.
01:BBE9   8   8   JSL $08D752       ; Run the player and secondary contact helper.
01:BBED   8   8   JML $00D859       ; Tail-call the narrow camera submission gate. Visibility here differs from the wider retirement test.
```

### 01:BBF9

Initialize the current slot and fall through to flight.

```asm
; Source    M   X   Instruction       Interpretation
01:BBF9   8   8   JSL $00DA22       ; The default initializer writes state $02 and reads attributes via the actor graphics key. It returns in byte mode.
01:BBFD   8   8   LDA #$01
01:BBFF   8   8   STA $28           ; Replace the default damage response selector with row one.
01:BC01   8   8   LDA #$80
01:BC03   8   8   STA $1E           ; Initialize vertical acceleration to $80.
01:BC05   8   8   LDA $0B
01:BC07   8   8   ORA $11           ; Combine the full placement parameter with the inherited flags before choosing the initial direction.
01:BC09   8   8   STA $11           ; Store the merged flags, not just the placement bit.
01:BC0B   8   8   AND #$0E
01:BC0D   8   8   STA $35           ; Retain bits 1 through 3 for later updates.
01:BC0F   8   8   LDA #$04
01:BC11   8   8   STA $27           ; Initialize health to four.
01:BC13   8   8   LDA #$02
01:BC15   8   8   STA $26           ; Store two as contact damage.
01:BC17   8   8   LDA #$04
01:BC19   8   8   STA $12           ; Select queue value four.
01:BC1B   8   8   STZ $2F           ; Clear the local byte at +$2F.
01:BC1D   8   8   STZ $33           ; Enable the ordinary contact path.
01:BC1F   8   8   LDA #$01
01:BC21   8   8   STA $34           ; Set the turn countdown to one.
01:BC23   8   8   STA $3A           ; Set the attack countdown to one.
01:BC25   8   8   STZ $07           ; Clear the vertical fraction only.
01:BC27   8   8   REP #$10
01:BC29   8  16   LDX #$0080
01:BC2C   8  16   LDA #$40
01:BC2E   8  16   BIT $11
01:BC30   8  16   BNE $01:BC35      ; Use +$0080 if bit 6 is set in the merged byte.
01:BC32   8  16   LDX #$FF80
01:BC35   8  16   STX $1A           ; Store signed horizontal speed in units of 1/256 pixel.
01:BC37   8  16   LDX $08
01:BC39   8  16   STX $36           ; Anchor the integer Y before motion.
01:BC3B   8  16   LDX #$FD80
01:BC3E   8  16   STX $1C           ; Initial upward velocity is -640 subpixels.
01:BC40   8  16   LDX #$C2CE
01:BC43   8  16   STX $20           ; Store the word $C2CE. With DBR=$06 the descriptor has zero center and half extents 11 by 13.
01:BC45   8  16   SEP #$10
01:BC47   8   8   LDA #$0B
01:BC49   8   8   JSL $08C690       ; Select animation $0B. The service restores P at $08:C6D9.
01:BC4D   8   8   STZ $02           ; Initialize flight phase zero.
01:BC4F   8   8   STZ $03           ; Clear substep and enter the flight logic in the very same call.
```

### 01:BC51

Advance the arc, turn if due and evaluate the charge gate.

```asm
; Source    M   X   Instruction       Interpretation
01:BC51   8   8   LDX $02
01:BC53   8   8   JSR ($BCCC,X)     ; Dispatch on the phase byte before either timer. Neither LDX nor the indexed JSR changes carry.
01:BC56   8   8   DEC $34
01:BC58   8   8   BNE $01:BC7C      ; A nonzero turn timer preserves the carry returned by the arc.
01:BC5A   8   8   LDA #$15
01:BC5C   8   8   STA $34           ; Reload 21 flight updates.
01:BC5E   8   8   LDA #$40
01:BC60   8   8   TRB $11           ; Clear facing bit 6 before the horizontal test.
01:BC62   8   8   REP #$30
01:BC64  16  16   LDX #$FF80
01:BC67  16  16   LDA $09DD
01:BC6A  16  16   SEC
01:BC6B  16  16   SBC $05           ; Player X minus body X. Its unsigned no-borrow flag survives until the vertical ADC if the attack timer also expires.
01:BC6D  16  16   SEP #$20
01:BC6F   8  16   BMI $01:BC78      ; The word sign selects left. SEP did not change N.
01:BC71   8  16   LDA #$40
01:BC73   8  16   TSB $11           ; Nonnegative difference sets the right-facing bit.
01:BC75   8  16   LDX #$0080
01:BC78   8  16   STX $1A           ; Commit the new half-pixel velocity after the current move.
01:BC7A   8  16   SEP #$10
01:BC7C   8   8   DEC $3A
01:BC7E   8   8   BNE $01:BCC5      ; Skip the gate until the attack timer reaches zero.
01:BC80   8   8   LDA #$0A
01:BC82   8   8   STA $3A           ; Reload ten flight updates.
01:BC84   8   8   REP #$20
01:BC86  16   8   LDA $08
01:BC88  16   8   ADC #$0006        ; Add six plus C to integer Y. DEC, STA and the width changes did not change C.
01:BC8B  16   8   SEC
01:BC8C  16   8   SBC $09E0         ; Subtract player Y with a fresh SEC.
01:BC8F  16   8   BPL $01:BC95      ; Negate only a negative result.
01:BC91  16   8   EOR #$FFFF
01:BC94  16   8   INC A
01:BC95  16   8   CMP #$0018
01:BC98  16   8   BPL $01:BCC5      ; Reject a magnitude of 24 or greater.
01:BC9A  16   8   LDA $09DD
01:BC9D  16   8   SEC
01:BC9E  16   8   SBC $05           ; Compute horizontal player displacement.
01:BCA0  16   8   TAX               ; X is still eight bits. Keep only the low byte, so offsets differing by 256 coincide.
01:BCA1  16   8   SEP #$30
01:BCA3   8   8   LDA #$40
01:BCA5   8   8   BIT $11
01:BCA7   8   8   BNE $01:BCB0      ; Use the right window when bit 6 is set.
01:BCA9   8   8   TXA
01:BCAA   8   8   CMP #$C8
01:BCAC   8   8   BCC $01:BCC5      ; Left requires a byte in $C8..$FF, including -56 and excluding zero.
01:BCAE   8   8   BRA $01:BCB5      ; Accept the left window.
```

### 01:BCB0

Accept a right-side window or save the interrupted arc.

```asm
; Source    M   X   Instruction       Interpretation
01:BCB0   8   8   TXA
01:BCB1   8   8   CMP #$38
01:BCB3   8   8   BCS $01:BCC5      ; Right accepts $00..$37, including zero and excluding +56.
01:BCB5   8   8   LDA $03
01:BCB7   8   8   STA $38           ; Save the post-arc substep.
01:BCB9   8   8   LDA $02
01:BCBB   8   8   STA $39           ; Save the post-arc phase, which may have advanced during this call.
01:BCBD   8   8   LDA #$04
01:BCBF   8   8   STA $01           ; Choose state $04 for the next dispatch.
01:BCC1   8   8   STZ $02           ; Clear phase for the interruption.
01:BCC3   8   8   STZ $03           ; Clear substep so charge setup runs once.
```

### 01:BCC5

Finish a flight update.

```asm
; Source    M   X   Instruction       Interpretation
01:BCC5   8   8   SEP #$30          ; Normalize byte widths. The vertical rejection path still had a 16-bit accumulator before SEP.
01:BCC7   8   8   JSL $08C673       ; Advance animation even when the charge has just been selected.
01:BCCB   8   8   RTS
```

### 01:BCD4

Select phase zero setup or continuation.

```asm
; Source    M   X   Instruction       Interpretation
01:BCD4   8   8   LDX $03
01:BCD6   8   8   JMP ($BCD9,X)     ; Index the two bank-$01 words by substep $00 or $02.
```

### 01:BCDD

Phase zero changes from descent to ascent.

```asm
; Source    M   X   Instruction       Interpretation
01:BCDD   8   8   LDA #$02
01:BCDF   8   8   STA $03           ; Enter substep $02 for subsequent calls.
01:BCE1   8   8   LDA #$80
01:BCE3   8   8   STA $1E           ; Set acceleration to 128 subpixels per update squared.
01:BCE5   8   8   JSL $00D9A0       ; Add acceleration before integrating both axes. PHP at $00:D9A0 and PLP at $00:D9E1 preserve incoming carry.
01:BCE9   8   8   REP #$20
01:BCEB  16   8   LDA $1C           ; Load the signed upward velocity without affecting C.
01:BCED  16   8   SEP #$20
01:BCEF   8   8   BMI $01:BCFD      ; Stay in this phase while negative. This tests the sign from the word load.
01:BCF1   8   8   LDA #$0A
01:BCF3   8   8   JSL $08C690       ; Select $0A with P preserved.
01:BCF7   8   8   LDA #$02
01:BCF9   8   8   STA $02           ; Advance to $02 once velocity becomes nonnegative.
01:BCFB   8   8   STZ $03           ; Reset substep, leaving carry unchanged.
01:BCFD   8   8   RTS
```

### 01:BCFE

Select phase two setup or continuation.

```asm
; Source    M   X   Instruction       Interpretation
01:BCFE   8   8   LDX $03
01:BD00   8   8   JMP ($BD03,X)     ; Index the two bank-$01 words at $BD03 by substep.
```

### 01:BD07

Phase two checks the anchor after movement.

```asm
; Source    M   X   Instruction       Interpretation
01:BD07   8   8   LDA #$02
01:BD09   8   8   STA $03           ; Select continuation next time.
01:BD0B   8   8   LDA #$20
01:BD0D   8   8   STA $1E           ; Reduce acceleration to 32.
01:BD0F   8   8   JSL $00D9A0       ; Update both axes, preserving P.
01:BD13   8   8   REP #$20
01:BD15  16   8   LDA $36
01:BD17  16   8   CMP $08           ; Compare integer anchor with current Y. CMP sets C according to unsigned ordering.
01:BD19  16   8   SEP #$20
01:BD1B   8   8   BMI $01:BD29      ; N set keeps phase $02. This branch tests the sign of anchor minus Y, not carry.
01:BD1D   8   8   LDA #$0A
01:BD1F   8   8   JSL $08C690       ; Select $0A with comparison carry preserved.
01:BD23   8   8   LDA #$04
01:BD25   8   8   STA $02           ; Enter phase $04.
01:BD27   8   8   STZ $03           ; Reset substep.
01:BD29   8   8   RTS
```

### 01:BD2A

Select phase four setup or continuation.

```asm
; Source    M   X   Instruction       Interpretation
01:BD2A   8   8   LDX $03
01:BD2C   8   8   JMP ($BD2F,X)     ; Index two words at $BD2F by substep.
```

### 01:BD33

Phase four reverses ascent as velocity becomes negative.

```asm
; Source    M   X   Instruction       Interpretation
01:BD33   8   8   LDA #$02
01:BD35   8   8   STA $03           ; Mark setup complete.
01:BD37   8   8   LDA #$20
01:BD39   8   8   STA $1E           ; Set acceleration magnitude 32.
01:BD3B   8   8   REP #$20
01:BD3D  16   8   LDA #$0280
01:BD40  16   8   STA $1C           ; Reset upward velocity to +640 before applying the first decrement.
01:BD42  16   8   SEP #$20
01:BD44   8   8   JSL $00D98D       ; Subtract acceleration and move. PHP at $00:D98D and PLP at $00:D9E1 preserve C.
01:BD48   8   8   REP #$20
01:BD4A  16   8   LDA $1C           ; Read the signed upward velocity as a word. LDA leaves C alone.
01:BD4C  16   8   SEP #$20
01:BD4E   8   8   BPL $01:BD5C      ; Keep this phase while velocity is zero or positive.
01:BD50   8   8   LDA #$0B
01:BD52   8   8   JSL $08C690       ; Select $0B while preserving the caller carry.
01:BD56   8   8   LDA #$06
01:BD58   8   8   STA $02           ; Advance to phase $06.
01:BD5A   8   8   STZ $03           ; Reset substep without changing carry.
01:BD5C   8   8   RTS
```

### 01:BD5D

Select phase six setup or continuation.

```asm
; Source    M   X   Instruction       Interpretation
01:BD5D   8   8   LDX $03
01:BD5F   8   8   JMP ($BD62,X)     ; Index two words at $BD62 by substep.
```

### 01:BD66

Phase six descends past the anchor.

```asm
; Source    M   X   Instruction       Interpretation
01:BD66   8   8   LDA #$02
01:BD68   8   8   STA $03           ; Enter continuation.
01:BD6A   8   8   LDA #$80
01:BD6C   8   8   STA $1E           ; Increase acceleration magnitude to 128.
01:BD6E   8   8   JSL $00D98D       ; Subtract acceleration and integrate X and Y.
01:BD72   8   8   REP #$20
01:BD74  16   8   LDA $36
01:BD76  16   8   CMP $08           ; Replace C with the unsigned anchor versus Y comparison.
01:BD78  16   8   SEP #$20
01:BD7A   8   8   BPL $01:BD88      ; N clear retains phase $06, including equality with the anchor.
01:BD7C   8   8   LDA #$0B
01:BD7E   8   8   JSL $08C690       ; Select $0B while preserving C.
01:BD82   8   8   LDA #$00
01:BD84   8   8   STA $02           ; Return to phase zero only after crossing the anchor.
01:BD86   8   8   STZ $03           ; Reset substep. This update still has the phase six comparison carry unless a turn overrides it.
01:BD88   8   8   RTS
```

### 01:BD89

Select charge setup or continuation.

```asm
; Source    M   X   Instruction       Interpretation
01:BD89   8   8   LDX $03
01:BD8B   8   8   JMP ($BD8E,X)     ; Use substep $00 for setup and $02 for motion.
```

### 01:BD92

Charge on the horizontal axis, then restore the interrupted arc.

```asm
; Source    M   X   Instruction       Interpretation
01:BD92   8   8   LDA #$02
01:BD94   8   8   STA $03           ; Subsequent calls skip setup.
01:BD96   8   8   LDA #$19
01:BD98   8   8   STA $3A           ; Reuse the attack countdown for 25 charge movements.
01:BD9A   8   8   REP #$10
01:BD9C   8  16   LDX #$0500
01:BD9F   8  16   LDA #$40
01:BDA1   8  16   BIT $11
01:BDA3   8  16   BNE $01:BDA8      ; Use positive five-pixel speed for right-facing flight.
01:BDA5   8  16   LDX #$FB00
01:BDA8   8  16   STX $1A           ; Store signed velocity +$0500 or -$0500.
01:BDAA   8  16   SEP #$10
01:BDAC   8   8   LDA #$0C
01:BDAE   8   8   JSL $08C690       ; Select animation $0C and immediately enter movement.
01:BDB2   8   8   JSL $00D9E3       ; The shared routine at $00:D9E3 integrates X only and restores P. Vertical speed, Y and turn countdown are held.
01:BDB6   8   8   DEC $3A
01:BDB8   8   8   BNE $01:BDDC      ; A nonzero countdown keeps the charge running.
01:BDBA   8   8   REP #$10
01:BDBC   8  16   LDX #$0080
01:BDBF   8  16   LDA #$40
01:BDC1   8  16   BIT $11
01:BDC3   8  16   BNE $01:BDC8      ; Recover the half-pixel speed from the unchanged facing bit.
01:BDC5   8  16   LDX #$FF80
01:BDC8   8  16   STX $1A           ; Restore flight velocity after the last charge motion.
01:BDCA   8  16   SEP #$10
01:BDCC   8   8   LDA #$0A
01:BDCE   8   8   STA $3A           ; Restart the ten-update attack timer.
01:BDD0   8   8   LDA $38
01:BDD2   8   8   STA $03           ; Restore the saved substep.
01:BDD4   8   8   LDA $39
01:BDD6   8   8   STA $02           ; Restore the saved phase.
01:BDD8   8   8   LDA #$02
01:BDDA   8   8   STA $01           ; Select flight for the next call. This exit does not select a new animation.
01:BDDC   8   8   JSL $08C673       ; Advance animation on every charge update, including the last.
01:BDE0   8   8   RTS
```

### 01:BDE1

State $06 returns immediately.

```asm
; Source    M   X   Instruction       Interpretation
01:BDE1   8   8   RTS               ; The wrapper bypasses both interaction checks for this state. No transition into it occurs in the reviewed flight or charge code.
```

### 00:D98D

Preserve the caller flags during deceleration.

```asm
; Source    M   X   Instruction       Interpretation
00:D98D   8   8   PHP               ; Save status before any arithmetic.
00:D98E   8   8   REP #$20
00:D990  16   8   SEC
00:D991  16   8   LDA $1E
00:D993  16   8   AND #$00FF
00:D996  16   8   SBC $1C           ; Subtract velocity from the zero-extended acceleration magnitude.
00:D998  16   8   EOR #$FFFF
00:D99B  16   8   INC A
00:D99C  16   8   STA $1C           ; Store the negation, velocity minus magnitude.
00:D99E  16   8   BRA $00:D9B0      ; Go to shared integration without another PHP.
```

### 00:D9A0

Preserve the caller flags during acceleration.

```asm
; Source    M   X   Instruction       Interpretation
00:D9A0   8   8   PHP               ; Save status before clearing carry.
00:D9A1   8   8   REP #$20
00:D9A3  16   8   CLC
00:D9A4  16   8   LDA $1E
00:D9A6  16   8   AND #$00FF
00:D9A9  16   8   ADC $1C           ; Add the positive magnitude to signed velocity.
00:D9AB  16   8   STA $1C           ; Store the result modulo 65536.
00:D9AD  16   8   BRA $00:D9B0      ; Both paths bypass the separate PHP at $00:D9AF.
```

### 00:D9B0

Integrate the two fixed-point coordinates and restore the incoming carry.

```asm
; Source    M   X   Instruction       Interpretation
00:D9B0  16   8   REP #$21          ; Widen A and clear the local carry.
00:D9B2  16   8   LDA $04
00:D9B4  16   8   ADC $1A
00:D9B6  16   8   STA $04           ; Store fraction and low integer byte of X.
00:D9B8  16   8   SEP #$20
00:D9BA   8   8   LDA #$00
00:D9BC   8   8   BIT $1B
00:D9BE   8   8   BPL $00:D9C1      ; Nonnegative X velocity needs zero sign extension.
00:D9C0   8   8   DEC A
00:D9C1   8   8   ADC $06
00:D9C3   8   8   STA $06           ; Finish X with propagated carry and sign extension.
00:D9C5   8   8   REP #$20
00:D9C7  16   8   SEC
00:D9C8  16   8   LDA $07
00:D9CA  16   8   SBC $1C
00:D9CC  16   8   STA $07           ; Subtract upward speed from fraction and low Y byte.
00:D9CE  16   8   SEP #$20
00:D9D0   8   8   STZ $0000
00:D9D3   8   8   BIT $1D
00:D9D5   8   8   BPL $00:D9DA      ; Nonnegative upward velocity needs no high-byte adjustment.
00:D9D7   8   8   DEC $0000
00:D9DA   8   8   LDA $09
00:D9DC   8   8   SBC $0000
00:D9DF   8   8   STA $09           ; Finish Y using the low subtraction borrow.
00:D9E1   8   8   PLP               ; Restore the status saved at $D98D or $D9A0, including C. The following RTL returns to the byte-mode actor.
```

### 08:DFF5

Resolve the single lethal-drop draw.

```asm
; Source    M   X   Instruction       Interpretation
08:DFF5   8   8   ASL A             ; With A=$05, three byte shifts produce $28.
08:DFF6   8   8   ASL A
08:DFF7   8   8   ASL A
08:DFF8   8   8   DEC A
08:DFF9   8   8   TAX               ; Use X=$27 before the first increment.
08:DFFA   8   8   JSL $08CB42       ; Call the RNG once. It saves P, leaves X alone, and returns the new low byte of $09D6.
08:DFFE   8   8   INX               ; First weight is at index $28. Rejected zero-width intervals still increment X.
08:DFFF   8   8   SEC
08:E000   8   8   SBC $B096,X       ; Subtract from the residual byte. With DBR=$06 the row starts at $06:B0BE.
08:E003   8   8   BCS $08:DFFE      ; No borrow advances to the next weight. This row totals 256, so the loop ends at index $2C or earlier.
08:E005   8   8   TXA
08:E006   8   8   AND #$07          ; Recover the bucket within the eight-byte row.
08:E008   8   8   ASL A
08:E009   8   8   TAX
08:E00A   8   8   JMP ($E00D,X)     ; Double the bucket and dispatch a bank-$08 word. Only indices 0, 3 and 4 can be selected by row five.
```

### 08:E01D

Select pickup subtype zero.

```asm
; Source    M   X   Instruction       Interpretation
08:E01D   8   8   LDA #$00          ; Draw $E2..$FF selects subtype zero.
08:E01F   8   8   BRA $08:E023      ; Share the allocation path.
```

### 08:E021

Select pickup subtype one or forward subtype zero.

```asm
; Source    M   X   Instruction       Interpretation
08:E021   8   8   LDA #$01          ; Draw $B2..$E1 selects subtype one.
08:E023   8   8   JMP $DFCB         ; Tail-call the shared allocator, retaining the selected subtype.
```

### 08:E035

No pickup for the first interval.

```asm
; Source    M   X   Instruction       Interpretation
08:E035   8   8   RTL               ; Draw $00..$B1 returns without requesting a slot.
```

### 08:DFCB

Request a separate item slot without linking its lifetime to the V-1.

```asm
; Source    M   X   Instruction       Interpretation
08:DFCB   8   8   REP #$10
08:DFCD   8  16   STA $0000         ; Save the chosen subtype in scratch.
08:DFD0   8  16   JSL $00DA7D       ; The allocator scans from $1518 in $30-byte steps below $1818. It returns with byte A and word indexes.
08:DFD4   8  16   BNE $08:DFF2      ; If no free slot exists, restore byte indexes and return. The draw is not repeated.
08:DFD6   8  16   INC $0000,X       ; Activate the selected slot.
08:DFD9   8  16   LDA #$01
08:DFDB   8  16   STA $000A,X       ; Write item ID $01.
08:DFDE   8  16   LDA $0000
08:DFE1   8  16   STA $000B,X       ; Write the selected subtype.
08:DFE4   8  16   REP #$20
08:DFE6  16  16   LDA $05
08:DFE8  16  16   STA $0005,X       ; Copy integer X only.
08:DFEB  16  16   LDA $08
08:DFED  16  16   STA $0008,X       ; Copy integer Y only.
08:DFF0  16  16   SEP #$20
08:DFF2   8  16   SEP #$10          ; Restore byte index width before returning to the retirement jump.
08:DFF4   8   8   RTL
```

## Sources

- `docs/enemies/native/review/X2-PararoidV1.md`
- `docs/enemies/native/pararoid-v1-source.json`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidV1.cs`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidV1Control.cs`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidV1Motion.cs`
- `XSharp.Tests/X2PararoidV1ReviewTests.cs`
- `XSharp.Tests/PararoidV1MotionTests.cs`
- `XSharp.LevelSandbox/Assets/Levels/X2/01.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X2/11.xlevel`
- `MegaEDXCore/MegaEDX/MMXCore.cs`

## Open questions

- The initialization merge can inherit bit 6 from the resource flags loaded at $00:DA3E..DA42. The XSharp placement adapter uses subtype bit 6 directly. All observed subtype bytes were zero. Actual resource flags at admission were not captured, so no direction mismatch has been established.
- A focused non-turn check for the carry result can start at (100,100) facing left, with the player at (500,500) for twenty uninterrupted flight updates. The next move ends at (109.5,85.375) in phase four. Player (120,115) then has vertical distance 24 with C clear and 23 if C is forced set. This is a calculated case, not an executed test or gameplay trace.
- The row-five thresholds assume DBR=$06 as installed at $00:8038..803B, with no intervening change on the standard route. They count byte values, not empirical probabilities. The movement-only controller uses no RNG, while the lethal wrapper calls the picker. Shared XSharp destruction and pickup behavior was not validated.
- The native flight and charge paths do not create a linked child. PararoidV1Control is a host-side companion for saved motion state. Collision response details, damage source, scheduler cadence and actual encounter timing still require separate validation.
