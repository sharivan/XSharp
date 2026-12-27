# X1 — Sea Attacker groups and the rising preparation effect

X1 USA 1.0, header revision $00, SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. Type 2 selector $0F reaches $82FB6D. The five stage 01 Launch Octopus records at $858610, $858618, $858620, $858628 and $858630 match package indices 13 through 17 at (1775,677), (1907,664), (2143,704), (2272,704) and (2384,680). The middle parameter is zero for three bodies. The other four are one for two bodies. An admitted group requests a type 1 effect through pool $1928, ID $17, spends 36 dispatches in preparation and attempts its bodies on the following dispatch. The effect reaches $82EE62 through $80F3FD and rises while checking terrain. This differs from the palette boundary in the host and the type 2 interpretation in the older source receipt. Both body and effect passes precede the event pass in the reviewed scheduler. The stage 01 probes now exercise both group sizes and the independent rising effect in test_x1_sea_attackers. See x1-actor-sea-attacker for the movement readers, queues and first player contact.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 2 emitter, $1D08 + 16 times slot | +$00 | 1 | The normal scan runs any nonzero activity byte. The alternate scan requires bit $80. | `80:D3B9`, `80:D3BB`, `80:D3DA`, `80:D3DC`, `82:839A` |
| Type 2 emitter, $1D08 + 16 times slot | +$01 | 1 | Phase byte offset. Zero initializes, two waits near X, four prepares and six emits. | `82:FB6D`, `82:FB87`, `82:FBDF`, `82:FBF3`, `82:FC3E` |
| Type 2 emitter, $1D08 + 16 times slot | +$02 | 1 | Twice the remaining group size. Decremented twice before each publication and restored even after failure. | `82:FB93`, `82:FB99`, `82:FBAD`, `82:FBFC`, `82:FBFE`, `82:FC02`, `82:FC34`, `82:FC3A` |
| Type 2 emitter, $1D08 + 16 times slot | +$03 | 1 | Dispatch countdown. Start at one, wait 128 after a postponed roll, prepare for 36 and wait 60 after a group attempt. | `82:FB8B`, `82:FBC3`, `82:FBC9`, `82:FBE6`, `82:FBED`, `82:FC2C` |
| Type 2 emitter, $1D08 + 16 times slot | +$05 | 2 | Integer X in pixels, compared to player and camera and copied to children. | `82:FC43`, `82:8071`, `82:FC0B`, `82:FC9C` |
| Type 2 emitter, $1D08 + 16 times slot | +$08 | 2 | Integer Y in pixels, used by retirement and both child copies. Both proximity calls bypass the Y test. | `82:FC58`, `82:8080`, `82:FC10`, `82:FCA1` |
| Type 2 emitter, $1D08 + 16 times slot | +$0A | 1 | ID $0F. Doubled before directory lookup. | `80:D3BD`, `80:D3BF`, `80:D3C1` |
| Type 2 emitter, $1D08 + 16 times slot | +$0B | 1 | Zero selects three ordinary bands. Nonzero selects two extended bands. Placements use zero or one. | `82:FB8D`, `82:FBB1`, `82:FC1F`, `82:FC2E` |
| Type 2 emitter, $1D08 + 16 times slot | +$0C | 2 | Optional linked WRAM address. If nonzero, one byte there in bank $7E is cleared upon retirement. | `82:838B`, `82:838D`, `82:8394` |
| Type 2 emitter, $1D08 + 16 times slot | +$0F | 1 | Remaining low rolls. Starts at one. Resets to three after reaching zero. High rolls preserve it. | `82:FB9D`, `82:FBD5`, `82:FBD7`, `82:FBDB`, `82:839E` |
| Outside the 16-byte emitter slot | +$11 | 1 | Source bit $40 for the effect. This aliases the next slot at +$01 or $1E09 for the last slot. | `82:FC93`, `82:FC95`, `80:D3C7`, `80:D3CA` |
| Sea Attacker body, $0E68 + 64 times slot | +$00 | 2 | A free leading word must be zero. Publication increments only the low byte. | `82:8326`, `82:8329`, `82:FC1C` |
| Sea Attacker body, $0E68 + 64 times slot | +$0A | 1 | Enemy selector $1C uses the $80F8F3 directory. | `82:FC19`, `80:D556`, `80:D55A` |
| Sea Attacker body, $0E68 + 64 times slot | +$0B | 1 | Copied subtype selects displacement and speed tables. | `82:FC21`, `82:A216`, `82:A30F` |
| Sea Attacker body, $0E68 + 64 times slot | +$0C | 2 | Emitter direct-page address stored in the body. No write back to the emitter is inferred. | `82:FC07`, `82:FC08` |
| Sea Attacker body, $0E68 + 64 times slot | +$33 | 1 | Even rise-band offset. Zero through four for ordinary groups, zero or two for extended groups. | `82:FC02`, `82:A214`, `82:A30B` |
| Sea Attacker body, $0E68 + 64 times slot | +$38 | 2 | Target Y from the signed table word plus initial integer position. | `82:A227`, `82:A229` |
| Sea Attacker body, $0E68 + 64 times slot | +$1C | 2 | Positive upward speed in 8.8 fixed point. | `82:A315`, `82:A31C`, `82:A31F` |
| Type 1 effect, $1928 + 32 times slot | +$00 | 2 | Free test reads both bytes. Creation increments the low activity byte. The high byte selects the effect phase. | `82:82D8`, `82:82DB`, `82:FC86`, `82:EE62` |
| Type 1 effect, $1928 + 32 times slot | +$0A | 1 | Effect selector $17 uses directory $80F3CF. | `82:FC8B`, `80:D36B`, `80:D36F` |
| Type 1 effect, $1928 + 32 times slot | +$0B | 1 | Subtype one selects phase four on initialization. | `82:FC90`, `82:EE85`, `82:EE87`, `82:EE93` |
| Type 1 effect, $1928 + 32 times slot | +$11 | 1 | Bit $40 copied from beyond the emitter followed by a separate flag merge. | `82:FC97`, `82:EE7D` |
| Type 1 effect, $1928 + 32 times slot | +$1C | 2 | Upward speed $0100, one pixel per integration before the terrain sample. | `82:EE9A`, `82:EEB9` |
| ROM with DBR $86 | $86E47B | 2 | Threshold word 128, strict comparison. | `82:FC4F`, `82:FC52` |
| ROM with DBR $86 | $86CB10 | 20 | Ten words. Ordinary deltas occupy six bytes, extended deltas four, ordinary speeds six and extended speeds four. | `82:A21C`, `82:A223`, `82:A315`, `82:A31C` |
| WRAM | $1E4D | 2 | Integer camera X used for retirement. | `82:8073` |
| WRAM | $1E50 | 2 | Integer camera Y used for retirement. | `82:8082` |
| WRAM | $0BAD | 2 | Player integer X used for admission. | `82:FC46` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F5CE` | `41 F6` | `80` | `80:F641` | `80:D3C1` | Normal event table $80F5B0 plus twice $0F. The alternate dispatch reads the same word. |
| `80:F642` | `6D FB 82` | encoded | `82:FB6D` | `80:F641` | Long call operand for the X1 event $0F veneer. |
| `82:FB7D` | `85 FB` | `82` | `82:FB85` | `82:FB6F` | Phase zero initializes. |
| `82:FB7F` | `A0 FB` | `82` | `82:FBA0` | `82:FB6F` | Phase two tests admission. |
| `82:FB81` | `ED FB` | `82` | `82:FBED` | `82:FB6F` | Phase four counts down. |
| `82:FB83` | `F6 FB` | `82` | `82:FBF6` | `82:FB6F` | Phase six allocates the group. |
| `82:FB7B` | `73 FC` | `82` | `82:FC73` | `82:FB7A` | Common retirement transfer. |
| `82:FBE2` | `7E FC` | `82` | `82:FC7E` | `82:FBE1` | Request the preparation effect. |
| `80:F3FD` | `C2 F4` | `80` | `80:F4C2` | `80:D36F` | Effect table $80F3CF plus twice ID $17. The child belongs to this pool. |
| `82:EE67` | `6D EE` | `82` | `82:EE6D` | `82:EE64` | Effect initialization at zero. |
| `82:EE6B` | `B9 EE` | `82` | `82:EEB9` | `82:EE64` | Effect phase four for subtype one. |
| `82:EEBE` | `D9 EE` | `82` | `82:EED9` | `82:EEBD` | Material query after motion. |
| `80:F92B` | `53 FA` | `80` | `80:FA53` | `80:D55A` | Enemy table $80F8F3 plus twice ID $1C. |
| `82:A1CF` | `06 A2` | `82` | `82:A206` | `82:A18B` | Body phase two dispatches the rise subphase. |
| `82:A20C` | `10 A2` | `82` | `82:A210` | `82:A208` | Initial rise subphase uses the signed displacement table. |
| `82:FB77` | `41 FC 82` | encoded | `82:FC41` | `82:FB76` | Post-phase range call. |
| `82:FBA5` | `41 FC 82` | encoded | `82:FC41` | `82:FBA4` | Waiting proximity call. |
| `82:FBCC` | `86 90 84` | encoded | `84:9086` | `82:FBCB` | Random draw on expiry. |
| `82:FBF7` | `21 83 82` | encoded | `82:8321` | `82:FBF6` | Enemy allocator. |
| `82:FC74` | `6E 80 82` | encoded | `82:806E` | `82:FC73` | Viewport check. |
| `82:FC7A` | `87 83 82` | encoded | `82:8387` | `82:FC79` | Event release with link clearing. |
| `82:FC81` | `D3 82 82` | encoded | `82:82D3` | `82:FC80` | Request a 32-byte effect slot. |
| `80:F4C3` | `62 EE 82` | encoded | `82:EE62` | `80:F4C2` | Controller of effect $17. |
| `82:EEBA` | `5D 82 82` | encoded | `82:825D` | `82:EEB9` | Integrate upward velocity. |
| `82:EED6` | `98 83 82` | encoded | `82:8398` | `82:EED5` | Release the effect directly. |
| `80:FA54` | `89 A1 82` | encoded | `82:A189` | `80:FA53` | Body controller long call. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D271

The normal enemy pass precedes effect and event selection.

```asm
; Source    M   X   Instruction       Interpretation
80:D271   8   8   JSR $D500         ; Visit enemy slots on the normal path.
80:D274   8   8   LDA #$80
80:D276   8   8   STA $1F1C         ; Set the temporary pass flag.
80:D279   8   8   LDX $1F19
80:D27C   8   8   BNE $80:D282      ; A nonzero selector bypasses the player helper.
80:D27E   8   8   JSL $819D5D       ; Call the intermediate player helper.
80:D282   8   8   STZ $1F1C         ; Clear the flag.
80:D285   8   8   LDX $1F19
80:D288   8   8   BNE $80:D293      ; A nonzero selector skips the three subsequent helpers.
80:D28A   8   8   JSR $DDF1         ; Run the first intervening helper.
80:D28D   8   8   JSR $D55D         ; Run the second helper.
80:D290   8   8   JSR $DEF1         ; Finish before selecting the effect pass.
```

### 80:D293

Choose the effect scan first.

```asm
; Source    M   X   Instruction       Interpretation
80:D293   8   8   LDX $1F17
80:D296   8   8   BEQ $80:D29D      ; Zero selects the regular effect scan.
80:D298   8   8   JSR $D380         ; Call the alternate scan.
80:D29B   8   8   BRA $80:D2A0      ; Both paths continue with type 2 selection.
```

### 80:D29D

Choose the event pass after effects.

```asm
; Source    M   X   Instruction       Interpretation
80:D29D   8   8   JSR $D35B         ; Run the regular scan before the emitter can allocate new children.
80:D2A0   8   8   LDX $1F18
80:D2A3   8   8   BEQ $80:D2AA      ; A zero at $1F18 selects the ordinary event pass.
80:D2A5   8   8   JSR $D3D2         ; Otherwise scan sign-marked events.
80:D2A8   8   8   BRA $80:D2AD      ; Skip the ordinary pass.
```

### 80:D2AA

Call the ordinary event scanner.

```asm
; Source    M   X   Instruction       Interpretation
80:D2AA   8   8   JSR $D3B1         ; Run type 2 with $1F18 clear.
```

### 80:D3B1

Dispatch sixteen event slots at a sixteen-byte stride.

```asm
; Source    M   X   Instruction       Interpretation
80:D3B1   8   8   REP #$20
80:D3B3  16   8   LDA #$1D08        ; Start with the first event direct page at $1D08.
80:D3B6  16   8   TCD               ; Install this slot as direct page.
80:D3B7  16   8   SEP #$30          ; Force byte widths before reading the event.
80:D3B9   8   8   LDA $00
80:D3BB   8   8   BEQ $80:D3C4      ; Skip activity zero.
80:D3BD   8   8   LDA $0A
80:D3BF   8   8   ASL A             ; Double +$0A to index a word directory.
80:D3C0   8   8   TAX
80:D3C1   8   8   JSR ($F5B0,X)     ; Selector $0F uses offset $1E at $80F5CE. A retired event may return with long indexes.
80:D3C4   8   8   REP #$21          ; Widen A and clear carry independently of the callback.
80:D3C6  16   8   TDC
80:D3C7  16   8   ADC #$0010        ; Next direct page is $10 bytes later.
80:D3CA  16   8   CMP #$1E08
80:D3CD  16   8   BCC $80:D3B6      ; Continue below $1E08.
80:D3CF  16   8   SEP #$30          ; Restore byte widths.
80:D3D1   8   8   RTS
```

### 80:D3D2

Apply the alternate sign filter to the same event directory.

```asm
; Source    M   X   Instruction       Interpretation
80:D3D2   8   8   REP #$20
80:D3D4  16   8   LDA #$1D08
80:D3D7  16   8   TCD               ; Select the same type 2 layout.
80:D3D8  16   8   SEP #$30          ; Restore short A and indexes.
80:D3DA   8   8   LDA $00
80:D3DC   8   8   BPL $80:D3E5      ; Skip every nonnegative activity byte.
80:D3DE   8   8   LDA $0A
80:D3E0   8   8   ASL A
80:D3E1   8   8   TAX
80:D3E2   8   8   JSR ($F5B0,X)     ; Use the same selector times two lookup.
80:D3E5   8   8   REP #$21
80:D3E7  16   8   TDC
80:D3E8  16   8   ADC #$0010        ; Advance by 16 bytes.
80:D3EB  16   8   CMP #$1E08
80:D3EE  16   8   BCC $80:D3D7      ; Stop at $1E08.
80:D3F0  16   8   SEP #$30
80:D3F2   8   8   RTS
```

### 80:F641

Enter the emitter from the type 2 directory.

```asm
; Source    M   X   Instruction       Interpretation
80:F641   8   8   JSL $82FB6D       ; Call the bank $82 handler with the event as direct page.
80:F645   8   8   RTS               ; RTS returns to the slot loop regardless of index width after retirement.
```

### 82:FB6D

Dispatch one phase and always check retirement.

```asm
; Source    M   X   Instruction       Interpretation
82:FB6D   8   8   LDX $01           ; Read an already doubled byte offset without a range check.
82:FB6F   8   8   JSR ($FB7D,X)     ; Four word entries use offsets zero, two, four and six.
82:FB72   8   8   LDX #$00          ; Reset X to threshold-table index zero.
82:FB74   8   8   LDY #$00          ; Zero Y disables the vertical test.
82:FB76   8   8   JSL $82FC41       ; Repeat proximity testing even after initialization or allocation. The subsequent transfer ignores this result.
82:FB7A   8   8   JMP $FC73         ; Always test camera bounds after the phase.
```

### 82:FB85

Initialize waiting and choose the group size.

```asm
; Source    M   X   Instruction       Interpretation
82:FB85   8   8   LDA #$02
82:FB87   8   8   STA $01           ; Select phase two for next dispatch.
82:FB89   8   8   LDA #$01
82:FB8B   8   8   STA $03           ; Load one eligible update.
82:FB8D   8   8   LDA $0B
82:FB8F   8   8   BEQ $82:FB97      ; Zero parameter selects three bodies.
82:FB91   8   8   LDA #$04
82:FB93   8   8   STA $02           ; Nonzero starts with four, twice the two-body count.
82:FB95   8   8   BRA $82:FB9B      ; Join roll setup.
```

### 82:FB97

Initialize the larger group and common roll budget.

```asm
; Source    M   X   Instruction       Interpretation
82:FB97   8   8   LDA #$06
82:FB99   8   8   STA $02           ; Start the three-body group at six.
82:FB9B   8   8   LDA #$01
82:FB9D   8   8   STA $0F           ; Start with a single low roll for either variant.
82:FB9F   8   8   RTS
```

### 82:FBA0

Gate waiting on X proximity.

```asm
; Source    M   X   Instruction       Interpretation
82:FBA0   8   8   LDX #$00
82:FBA2   8   8   LDY #$00
82:FBA4   8   8   JSL $82FC41       ; Zero X and Y select the first threshold and X-only comparison.
82:FBA8   8   8   BEQ $82:FBAD      ; Within 128 pixels continue.
82:FBAA   8   8   JMP $FBEC         ; At or beyond the limit leave timer and RNG alone.
```

### 82:FBAD

Check the amount pending for a nonzero parameter.

```asm
; Source    M   X   Instruction       Interpretation
82:FBAD   8   8   LDA $02
82:FBAF   8   8   BEQ $82:FBEC      ; Zero leaves the state untouched.
82:FBB1   8   8   LDA $0B
82:FBB3   8   8   BEQ $82:FBBD      ; A zero source parameter selects the other comparison.
82:FBB5   8   8   LDA $02
82:FBB7   8   8   CMP #$04
82:FBB9   8   8   BNE $82:FBDD      ; Any nonzero amount other than four goes straight to admission.
82:FBBB   8   8   BRA $82:FBC3      ; The full amount takes the timer path.
```

### 82:FBBD

Check the zero-parameter count.

```asm
; Source    M   X   Instruction       Interpretation
82:FBBD   8   8   LDA $02
82:FBBF   8   8   CMP #$06
82:FBC1   8   8   BNE $82:FBDD      ; Any nonzero count other than six bypasses the timer and random draw.
```

### 82:FBC3

Spend an eligible update and sample the low random nibble.

```asm
; Source    M   X   Instruction       Interpretation
82:FBC3   8   8   DEC $03           ; Age the cooldown on this normal waiting path.
82:FBC5   8   8   BNE $82:FBEC      ; Return while the byte is nonzero.
82:FBC7   8   8   LDA #$80
82:FBC9   8   8   STA $03           ; Set 128 eligible updates until the next opportunity if postponed.
82:FBCB   8   8   JSL $849086       ; Consume one random byte.
82:FBCF   8   8   AND #$0F
82:FBD1   8   8   CMP #$0D
82:FBD3   8   8   BPL $82:FBDD      ; For the masked range 0 through 15, BPL after comparison admits 13 through 15 without touching +$0F.
82:FBD5   8   8   DEC $0F           ; Values 0 through 12 consume one roll.
82:FBD7   8   8   BNE $82:FBEC      ; A remaining roll leaves the delay at 128.
82:FBD9   8   8   LDA #$03
82:FBDB   8   8   STA $0F           ; Reload three rolls and admit upon exhaustion. The first eligible draw always admits because the initial budget is one.
```

### 82:FBDD

Admit independently of effect allocation success.

```asm
; Source    M   X   Instruction       Interpretation
82:FBDD   8   8   LDA #$04
82:FBDF   8   8   STA $01           ; Select preparation phase four.
82:FBE1   8   8   JSR $FC7E         ; Attempt one type 1 effect in a separate pool.
82:FBE4   8   8   LDA #$24
82:FBE6   8   8   STA $03           ; Load 36 regardless of the allocation result.
82:FBE8   8   8   BRA $82:FBEC      ; Branch straight to RTS, skipping the bytes at $82FBEA.
```

### 82:FBEC

Shared waiting exit.

```asm
; Source    M   X   Instruction       Interpretation
82:FBEC   8   8   RTS               ; Return to the common emitter tail.
```

### 82:FBED

Prepare without a player-distance gate.

```asm
; Source    M   X   Instruction       Interpretation
82:FBED   8   8   DEC $03           ; Count down from 36. The outer tail still checks the camera.
82:FBEF   8   8   BNE $82:FBF5      ; Wait for zero.
82:FBF1   8   8   LDA #$06
82:FBF3   8   8   STA $01           ; Select phase six. Emission starts on the next dispatch.
82:FBF5   8   8   RTS
```

### 82:FBF6

Request each enemy slot.

```asm
; Source    M   X   Instruction       Interpretation
82:FBF6   8   8   JSL $828321       ; First entry uses short indexes. Loop entry has long indexes. The allocator forces both widths to 16 and returns M8 X16 in either case.
```

### 82:FBFA

Publish bodies in descending band order.

```asm
; Source    M   X   Instruction       Interpretation
82:FBFA   8  16   BNE $82:FC28      ; Failure abandons remaining bodies but still rearms.
82:FBFC   8  16   DEC $02           ; Subtract two for this successful slot.
82:FBFE   8  16   DEC $02
82:FC00   8  16   LDA $02
82:FC02   8  16   STA $0033,X       ; Write offsets 4, 2, 0 or 2, 0 to the child in that order.
82:FC05   8  16   REP #$20          ; Use word copies while indexes remain long.
82:FC07  16  16   TDC
82:FC08  16  16   STA $000C,X       ; TDC supplies the emitter slot address for body +$0C.
82:FC0B  16  16   LDA $05
82:FC0D  16  16   STA $0005,X       ; Copy integer X without the fraction.
82:FC10  16  16   LDA $08
82:FC12  16  16   STA $0008,X       ; Copy integer Y likewise.
82:FC15  16  16   SEP #$20          ; Use byte A for metadata.
82:FC17   8  16   LDA #$1C
82:FC19   8  16   STA $000A,X       ; Set enemy ID $1C.
82:FC1C   8  16   INC $0000,X       ; Activate the slot.
82:FC1F   8  16   LDA $0B
82:FC21   8  16   STA $000B,X       ; Propagate the complete event parameter.
82:FC24   8  16   LDA $02
82:FC26   8  16   BNE $82:FBF6      ; When more remain, retry on the same dispatch.
```

### 82:FC28

Rearm even after partial or failed emission.

```asm
; Source    M   X   Instruction       Interpretation
82:FC28   8  16   SEP #$10          ; Restore short indexes.
82:FC2A   8   8   LDA #$3C
82:FC2C   8   8   STA $03           ; Load 60 eligible updates.
82:FC2E   8   8   LDA $0B
82:FC30   8   8   BEQ $82:FC38      ; Restore the larger group for zero.
82:FC32   8   8   LDA #$04
82:FC34   8   8   STA $02           ; Otherwise restore four.
82:FC36   8   8   BRA $82:FC3C      ; Join phase write.
```

### 82:FC38

Return to waiting.

```asm
; Source    M   X   Instruction       Interpretation
82:FC38   8   8   LDA #$06
82:FC3A   8   8   STA $02           ; Restore six for the zero parameter.
82:FC3C   8   8   LDA #$02
82:FC3E   8   8   STA $01           ; Select phase two and keep the remaining rolls.
82:FC40   8   8   RTS
```

### 82:FC41

Measure absolute horizontal distance.

```asm
; Source    M   X   Instruction       Interpretation
82:FC41   8   8   REP #$20          ; Use word A for integer coordinates.
82:FC43  16   8   LDA $05
82:FC45  16   8   SEC
82:FC46  16   8   SBC $0BAD
82:FC49  16   8   BCS $82:FC4F      ; Keep a nonnegative difference or negate the word on borrow.
82:FC4B  16   8   EOR #$FFFF
82:FC4E  16   8   INC A
82:FC4F  16   8   CMP $E47B,X       ; With X zero the word at $86E47B is $0080.
82:FC52  16   8   BCS $82:FC6E      ; Distance equal to or greater than the threshold rejects.
82:FC54  16   8   CPY #$00
82:FC56  16   8   BEQ $82:FC69      ; Both calls pass Y zero, skipping vertical testing.
```

### 82:FC58

Optional Y test for other arguments.

```asm
; Source    M   X   Instruction       Interpretation
82:FC58  16   8   LDA $08
82:FC5A  16   8   SEC
82:FC5B  16   8   SBC $0BB0
82:FC5E  16   8   BCS $82:FC64      ; Keep the magnitude when subtraction does not borrow.
82:FC60  16   8   EOR #$FFFF
82:FC63  16   8   INC A
82:FC64  16   8   CMP $E47B,X       ; Use the same indexed threshold.
82:FC67  16   8   BCS $82:FC6E      ; Equal or greater rejects. Both emitter calls bypass this path.
```

### 82:FC69

Return near.

```asm
; Source    M   X   Instruction       Interpretation
82:FC69  16   8   SEP #$20
82:FC6B   8   8   LDA #$00          ; Zero sets Z.
82:FC6D   8   8   RTL
```

### 82:FC6E

Return far.

```asm
; Source    M   X   Instruction       Interpretation
82:FC6E  16   8   SEP #$20
82:FC70   8   8   LDA #$01          ; A nonzero byte clears Z.
82:FC72   8   8   RTL
```

### 82:FC73

Retire by camera position after every phase.

```asm
; Source    M   X   Instruction       Interpretation
82:FC73   8   8   JSL $82806E       ; Compute viewport bounds separately from player proximity.
82:FC77   8   8   BCC $82:FC7D      ; Carry clear keeps the event.
82:FC79   8   8   JML $828387       ; Carry set clears linkage and activity via a long tail transfer.
```

### 82:FC7D

Return active.

```asm
; Source    M   X   Instruction       Interpretation
82:FC7D   8   8   RTL               ; Return to the event veneer with byte widths.
```

### 82:806E

Apply 64-pixel viewport margins.

```asm
; Source    M   X   Instruction       Interpretation
82:806E   8   8   REP #$20
82:8070  16   8   SEC
82:8071  16   8   LDA $05
82:8073  16   8   SBC $1E4D
82:8076  16   8   CLC
82:8077  16   8   ADC #$0040        ; Shift the camera-relative X word by 64.
82:807A  16   8   CMP #$0180
82:807D  16   8   BCS $82:808C      ; Reject shifted X at least 384. The ordinary accepted range is -64 through 319.
82:807F  16   8   SEC
82:8080  16   8   LDA $08
82:8082  16   8   SBC $1E50
82:8085  16   8   CLC
82:8086  16   8   ADC #$0040        ; Shift relative Y by 64.
82:8089  16   8   CMP #$0160        ; Reject shifted Y at least 352. The ordinary accepted range is -64 through 287.
82:808C  16   8   SEP #$20          ; Restore byte A without disturbing carry.
82:808E   8   8   RTL
```

### 82:8387

Clear a linked byte and release the event.

```asm
; Source    M   X   Instruction       Interpretation
82:8387   8   8   SEP #$20
82:8389   8   8   REP #$10
82:838B   8  16   LDX $0C           ; Read the word at +$0C with long indexes.
82:838D   8  16   BEQ $82:8398      ; Skip the linked WRAM write for zero.
82:838F   8  16   PHB
82:8390   8  16   LDA #$7E
82:8392   8  16   PHA
82:8393   8  16   PLB               ; Select DBR $7E.
82:8394   8  16   STZ $0000,X       ; Clear one byte in bank $7E at the linked offset.
82:8397   8  16   PLB               ; Restore the caller bank.
82:8398   8  16   REP #$20
82:839A  16  16   STZ $00           ; Clear activity and phase.
82:839C  16  16   STZ $02           ; Clear pending amount and timer.
82:839E  16  16   STZ $0E           ; Clear the last two bytes including the roll budget.
82:83A0  16  16   SEP #$20          ; Return with byte A and long indexes. The scanner resets widths.
82:83A2   8  16   RTL
```

### 82:FC7E

Attempt a type 1 effect at the emitter origin.

```asm
; Source    M   X   Instruction       Interpretation
82:FC7E   8   8   REP #$10          ; Use long indexes.
82:FC80   8  16   JSL $8282D3       ; This allocator searches $1928 through $1CE8 in steps of $20.
82:FC84   8  16   BNE $82:FCA6      ; If no slot is free skip effect writes.
82:FC86   8  16   INC $0000,X       ; Activate the effect.
82:FC89   8  16   LDA #$17
82:FC8B   8  16   STA $000A,X       ; Write effect selector $17 into this 32-byte slot.
82:FC8E   8  16   LDA #$01
82:FC90   8  16   STA $000B,X       ; Subtype one selects the rising branch.
82:FC93   8  16   LDA $11           ; The read lies beyond the emitter. For slots 0 through 14 it addresses the next phase byte. For slot 15 it reads $1E09.
82:FC95   8  16   AND #$40
82:FC97   8  16   STA $0011,X       ; Copy only bit $40 to the effect flags. No independent emitter-facing field is established.
82:FC9A   8  16   REP #$20          ; Copy integer positions with word A.
82:FC9C  16  16   LDA $05
82:FC9E  16  16   STA $0005,X       ; Use the emitter X coordinate.
82:FCA1  16  16   LDA $08
82:FCA3  16  16   STA $0008,X       ; Use emitter Y.
82:FCA6  16  16   SEP #$30          ; Restore byte widths on both paths.
82:FCA8   8   8   RTS
```

### 82:82D3

Search the 31-entry effect pool.

```asm
; Source    M   X   Instruction       Interpretation
82:82D3   8  16   REP #$30          ; Force word A and indexes.
82:82D5  16  16   LDX #$1928
82:82D8  16  16   LDA $0000,X
82:82DB  16  16   BEQ $82:833B      ; A zero leading word grants the slot.
82:82DD  16  16   TXA
82:82DE  16  16   CLC
82:82DF  16  16   ADC #$0020        ; Advance by 32.
82:82E2  16  16   TAX
82:82E3  16  16   CPX #$1D08
82:82E6  16  16   BCC $82:82D8      ; Search below $1D08, the first type 2 address.
82:82E8  16  16   SEP #$20
82:82EA   8  16   LDA #$01          ; Return nonzero with long indexes if full.
82:82EC   8  16   RTL
```

### 82:8321

Search the fifteen enemy slots.

```asm
; Source    M   X   Instruction       Interpretation
82:8321   8   8   REP #$30          ; Initial and repeated body attempts force word widths.
82:8323  16  16   LDX #$0E68
82:8326  16  16   LDA $0000,X
82:8329  16  16   BEQ $82:833B      ; Accept only a zero leading word.
82:832B  16  16   TXA
82:832C  16  16   CLC
82:832D  16  16   ADC #$0040        ; Advance by 64 bytes.
82:8330  16  16   TAX
82:8331  16  16   CPX #$1228
82:8334  16  16   BCC $82:8326      ; Stop below $1228. Last eligible address is $11E8.
82:8336  16  16   SEP #$20
82:8338   8  16   LDA #$01          ; Failure returns a nonzero byte.
82:833A   8  16   RTL
```

### 82:833B

Return pool success.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Set byte A and Z explicitly. X remains the 16-bit slot address.
82:833D   8  16   RTL
```

### 80:D35B

Resolve the effect selector in the 32-byte pool.

```asm
; Source    M   X   Instruction       Interpretation
80:D35B   8   8   REP #$20
80:D35D  16   8   LDA #$1928        ; First effect slot matches the allocator base $1928.
80:D360  16   8   TCD               ; Set the effect direct page.
80:D361  16   8   SEP #$30
80:D363   8   8   LDA $00
80:D365   8   8   BEQ $80:D372      ; Skip inactive slots.
80:D367   8   8   LDA #$80
80:D369   8   8   TRB $0E           ; Clear bit $80 in effect +$0E.
80:D36B   8   8   LDA $0A
80:D36D   8   8   ASL A             ; Double the ID.
80:D36E   8   8   TAX
80:D36F   8   8   JSR ($F3CF,X)     ; ID $17 uses offset $2E in the $F3CF directory. The word at $80F3FD leads to $80F4C2.
80:D372   8   8   REP #$21
80:D374  16   8   TDC
80:D375  16   8   ADC #$0020        ; Use the same 32-byte stride as allocation.
80:D378  16   8   CMP #$1D08
80:D37B  16   8   BCC $80:D360      ; Stop at the first event address, $1D08.
80:D37D  16   8   SEP #$30
80:D37F   8   8   RTS
```

### 80:F4C2

Run effect $17.

```asm
; Source    M   X   Instruction       Interpretation
80:F4C2   8   8   JSL $82EE62       ; Call the actual controller for the allocated effect.
80:F4C6   8   8   RTS
```

### 82:EE62

Select the effect phase.

```asm
; Source    M   X   Instruction       Interpretation
82:EE62   8   8   LDX $01           ; Read the phase as a byte offset.
82:EE64   8   8   JMP ($EE67,X)     ; Offsets zero and four select initialization and rising motion for subtype one.
```

### 82:EE6D

Initialize effect flags and branch by subtype.

```asm
; Source    M   X   Instruction       Interpretation
82:EE6D   8   8   LDA #$02
82:EE6F   8   8   STA $01           ; Set the default phase.
82:EE71   8   8   LDA #$2B
82:EE73   8   8   STA $16           ; Set a presentation selector.
82:EE75   8   8   LDA $7F8229
82:EE79   8   8   STA $18           ; Copy a runtime presentation byte.
82:EE7B   8   8   LDA #$25
82:EE7D   8   8   TSB $11           ; Merge flag bits with the copied bit.
82:EE7F   8   8   LDA $0B
82:EE81   8   8   JSL $848F07       ; Initialize the sequence using the subtype.
82:EE85   8   8   LDA $0B
82:EE87   8   8   BNE $82:EE91      ; The emitted subtype one takes the branch to $82EE91.
82:EE89   8   8   LDA #$02
82:EE8B   8   8   STA $01           ; Subtype zero retains phase two.
82:EE8D   8   8   JML $8280B4       ; Transfer to visibility handling.
```

### 82:EE91

Select rising motion for the emitted variant.

```asm
; Source    M   X   Instruction       Interpretation
82:EE91   8   8   LDA #$04
82:EE93   8   8   STA $01           ; Change to phase four.
82:EE95   8   8   REP #$20
82:EE97  16   8   LDA #$0100
82:EE9A  16   8   STA $1C           ; Set upward speed $0100 in signed 8.8 units.
82:EE9C  16   8   SEP #$20
82:EE9E   8   8   JML $8280B4       ; Update visibility without integrating on this initialization call.
```

### 82:EEB9

Move up while material and visibility allow it.

```asm
; Source    M   X   Instruction       Interpretation
82:EEB9   8   8   JSL $82825D       ; Subtract the velocity from Y, one pixel for $0100.
82:EEBD   8   8   JSR $EED9         ; Read the material at integer X and Y minus 18 after motion.
82:EEC0   8   8   CMP #$0E
82:EEC2   8   8   BEQ $82:EEC8      ; Material $0E permits continuation.
82:EEC4   8   8   CMP #$0D
82:EEC6   8   8   BNE $82:EED5      ; Any other result except $0D selects retirement.
82:EEC8   8   8   JSL $848EEA       ; Advance presentation.
82:EECC   8   8   JSL $8280B4       ; Update the visibility byte.
82:EED0   8   8   LDA $0E
82:EED2   8   8   BEQ $82:EED5      ; Retire if +$0E is zero.
82:EED4   8   8   RTL
```

### 82:EED5

Release only the effect.

```asm
; Source    M   X   Instruction       Interpretation
82:EED5   8   8   JML $828398       ; Enter the slot-clear tail directly, bypassing linked-address handling.
```

### 82:EED9

Read the material for the rising effect.

```asm
; Source    M   X   Instruction       Interpretation
82:EED9   8   8   REP #$30
82:EEDB  16  16   LDA $05
82:EEDD  16  16   STA $0000         ; Write integer X into scratch.
82:EEE0  16  16   LDA $08
82:EEE2  16  16   SEC
82:EEE3  16  16   SBC #$0012
82:EEE6  16  16   STA $0002         ; Store Y minus 18.
82:EEE9  16  16   PHD
82:EEEA  16  16   LDA #$0000
82:EEED  16  16   TCD               ; Switch to direct page zero.
82:EEEE  16  16   JSL $849156       ; Resolve the location to an even foreground byte offset.
82:EEF2  16  16   LDA $7E2000,X     ; Use the placed map word as the material index.
82:EEF6  16  16   TAY
82:EEF7  16  16   LDA $0B92
82:EEFA  16  16   STA $10           ; Copy the material pointer low word.
82:EEFC  16  16   LDA $0B94
82:EEFF  16  16   LDA $0B94
82:EF02  16  16   STA $12           ; Use the low byte of $0B94 as pointer bank.
82:EF04  16  16   LDA [$10],Y       ; Read the indexed material.
82:EF06  16  16   AND #$00FF        ; Keep the low byte.
82:EF09  16  16   SEP #$30          ; Restore byte widths.
82:EF0B   8   8   PLD               ; Restore the effect direct page.
82:EF0C   8   8   RTS
```

### 80:D500

Resolve the enemy slot pool.

```asm
; Source    M   X   Instruction       Interpretation
80:D500   8   8   REP #$20
80:D502  16   8   LDA #$0E68        ; The enemy pass uses the allocator base $0E68.
80:D505  16   8   TCD               ; Select this enemy direct page.
80:D506  16   8   SEP #$30
80:D508   8   8   LDA $00
80:D50A   8   8   BEQ $80:D50F      ; Skip inactive bodies.
80:D50C   8   8   JSR $D546         ; Dispatch active bodies through the position wrapper.
80:D50F   8   8   REP #$21
80:D511  16   8   TDC
80:D512  16   8   ADC #$0040        ; Advance by 64 bytes.
80:D515  16   8   CMP #$1228
80:D518  16   8   BCC $80:D505      ; Stop below the exclusive limit $1228.
80:D51A  16   8   SEP #$30
80:D51C   8   8   RTS
```

### 80:D546

Select the enemy controller.

```asm
; Source    M   X   Instruction       Interpretation
80:D546   8   8   REP #$20
80:D548  16   8   LDA $05
80:D54A  16   8   STA $22           ; Save current X.
80:D54C  16   8   LDA $08
80:D54E  16   8   STA $24           ; Save current Y.
80:D550  16   8   SEP #$20
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E           ; Clear the high view flag.
80:D556   8   8   LDA $0A
80:D558   8   8   ASL A             ; Double ID $1C to $38.
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; The word at $80F92B selects $80FA53 from the $F8F3 directory.
```

### 80:FA53

Reach the Sea Attacker body.

```asm
; Source    M   X   Instruction       Interpretation
80:FA53   8   8   JSL $82A189       ; Call the body controller for enemy ID $1C.
80:FA57   8   8   RTS
```

### 82:A189

Identify the child phase table.

```asm
; Source    M   X   Instruction       Interpretation
82:A189   8   8   LDX $01
82:A18B   8   8   JSR ($A1CD,X)     ; The phase-two word at $82A1CF selects rise handling. Other phases and damage are outside this review.
```

### 82:A206

Resolve the initial rise subphase.

```asm
; Source    M   X   Instruction       Interpretation
82:A206   8   8   LDX $02
82:A208   8   8   JSR ($A20C,X)     ; Subphase zero calls the target-height lookup through the first word at $82A20C.
82:A20B   8   8   RTS
```

### 82:A210

Select extended target heights.

```asm
; Source    M   X   Instruction       Interpretation
82:A210   8   8   LDA #$04
82:A212   8   8   STA $12           ; Set the body field before selecting the rise row.
82:A214   8   8   LDX $33           ; The emitted +$33 is a byte offset in steps of two.
82:A216   8   8   LDA $0B
82:A218   8   8   BEQ $82:A221      ; Zero parameter uses the three-entry table.
82:A21A   8   8   REP #$20
82:A21C  16   8   LDA $CB16,X       ; Offsets 0 and 2 at $86CB16 hold signed offsets -32 and -88.
82:A21F  16   8   BRA $82:A226      ; Both paths add the displacement to integer Y.
```

### 82:A221

Read the ordinary heights and store target Y.

```asm
; Source    M   X   Instruction       Interpretation
82:A221   8   8   REP #$20
82:A223  16   8   LDA $CB10,X       ; Offsets 0, 2 and 4 at $86CB10 hold -16, -48 and -112 pixels.
82:A226  16   8   CLC
82:A227  16   8   ADC $08
82:A229  16   8   STA $38           ; Save the absolute target Y at +$38.
82:A22B  16   8   SEP #$20
82:A22D   8   8   LDA #$02
82:A22F   8   8   STA $02           ; Select rise subphase two.
82:A231   8   8   RTS
```

### 82:A30B

Select extended rise speeds using the same band.

```asm
; Source    M   X   Instruction       Interpretation
82:A30B  16   8   LDX $33           ; Both incoming paths have word A and short X. Read the emitted byte offset.
82:A30D  16   8   SEP #$20
82:A30F   8   8   LDA $0B
82:A311   8   8   BEQ $82:A31A      ; Zero parameter uses the ordinary speeds.
82:A313   8   8   REP #$20
82:A315  16   8   LDA $CB20,X       ; Extended words at $86CB20 are $0400 and $0B00 in 8.8 units.
82:A318  16   8   BRA $82:A31F      ; Join the common velocity store.
```

### 82:A31A

Select ordinary rise speeds and store vertical velocity.

```asm
; Source    M   X   Instruction       Interpretation
82:A31A   8   8   REP #$20
82:A31C  16   8   LDA $CB1A,X       ; Ordinary words at $86CB1A are $0200, $0600 and $0E00.
82:A31F  16   8   STA $1C           ; Each displacement magnitude equals eight times the corresponding whole-pixel speed.
82:A321  16   8   SEP #$20
82:A323   8   8   RTS
```

## Sources

- `docs/levels/native-event-handlers-source.json`
- `docs/levels/native-event-handlers.md`
- `docs/levels/type2-runtime-coverage.md`
- `docs/enemies/native/sea-attacker-source.json`
- `docs/enemies/native/review/X1-SeaAttacker.md`
- `XSharp.LevelSandbox/Assets/Levels/X1/01.xlevel`
- `XSharpShared/Engine/Enemies/X1/X1SeaAttackerControl.cs`
- `XSharp.Enemies.X1/Enemies/Functional/SeaAttackerSpawner.cs`
- `XSharp.Enemies.X1/Enemies/Functional/SeaAttacker.cs`
- `XSharp.Tests/X1SeaAttackerControlTests.cs`
- `tools/parity/test_x1_sea_attackers.py`

## Open questions

- The five matching marker rows now run through the actual right-edge scanner one column at a time. In the fixed-camera test the player is 128 pixels left of home through visit 2 and 127 left on visit 3. The pinned $1234 draw admits the group. Slot $1928 receives type 1 $17/$01 before the next sweep initializes it. Visit 39 changes the event to phase 6. On 40 the bodies are pending, first dispatch 41, and the event reloads 60. Only the emitter's RNG is invoked in this stationary setup. This does not model arbitrary traffic or every task order.
- XSharp routes the emitter. X1SeaAttackerSpawnerControl represents ordinary group counts, distance, rolls and delays. SeaAttackerSpawner.CreatePaletteBoundary adds a vertical palette trigger. The older sea-attacker-source.json also labels the child type 2. The allocation range and dispatch instructions here select a type 1 effect. No equivalent rising effect is created by that callback. Type 2 $17 would instead use slot $80F5DE, veneer $80F669 and $83FD7B.
- The host uses the body-slot pool only when UseOriginalObjectSlots is enabled. Its fixed group loop omits the native phase-$02 zero and noncanonical remaining-count branches. Normal initialization and rearming both restore the full count. No independent change to this count between those phases has been demonstrated. The subtype-zero effect branch is outside the emitter path.
- An isolated copy of the first emitter accepts player displacement ±127 and holds at ±128. With initial roll budget one, supplied low nibble 12 decrements then reloads three, while 13 leaves one. The next event slot occupied by marker 14 has phase 2, so $82:FC93 inherits no orientation bit. An artificial $42 phase in that neighbor passes $40 to effect +$11. A full 31-record effect pool suppresses this copy but leaves the same 36-count preparation delay. The injected neighbor is never dispatched.
- In copies of the three-body request with zero through three enemy vacancies the first failed search ends the loop and the event rearms with its full group count. Accepted $1C records retain +$0C=$1D08. In descending band order the ordinary group receives offsets 4,2,0 and the extended group 2,0. A full pool does not cause an immediate retry.
- With marker 15 at (2143,704), $82:EE62 (file $016E62) initializes on visit 4. The effect then rises one pixel per visit. Four single-effect trials share the same state through 64, after which supplied camera tops separate two release causes. At top 512, visit 213 tests class $0D but loses visibility at Y=495. At top 451, visit 274 does so at Y=434 on $0E. At tops 449 and 450, visit 275 tests Y−18=415, class zero, and retires at Y=433 before calling $82:80B4. The $0D to $0E transition at visit 259 tests row 431. These are CPU reads of the original foreground, independent of displayed colors or PPU timing.
- The separate movement trial starts at marker 14, $85:8618 (file $028618). Its player and camera reach X=1778/1650 on visit 16, 1780/1652 on 17. Admission occurs on 17, effect initialization on 18, phase 6 on 53, and both enemy reservations on 54. The earlier column, equipment history and scene timing before the supplied starting state are outside the measurement.
