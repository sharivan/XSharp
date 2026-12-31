# X2 — Barite Laser carriers in the approach to the stage 09 wall

X2 USA, $07:DC95 at headerless file offset $03DC95. The three elevated type 3 ID $2C markers around wall 75 are moving objects. Markers 74 and 84 support the two inward-facing lasers. Marker 78 carries neither. Each rises by increasing subpixel steps. At clock eight all three request a linked small object. Its allocation leaves X16 through the carrier tail, while the ordinary path keeps X8. A second experiment follows the same actor through all eight motion phases. Each of the five vertical travel settings uses a word counter. The horizontal trip lasts 384 eligible visits each way.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Receiver direct page | +$0B | 1 | Parameter bits select camera exceptions independently of mounting. | `07:DC95` |
| Receiver direct page | +$1C | 2 | Signed upward velocity reaches 32 at clock eight. | `07:DCDF` |
| Receiver direct page | +$2C | 1 | Carry test uses only bit zero. | `07:DCAC`, `07:DDF2` |
| Receiver direct page | +$33 | 2 | Vertical wait from the selected word, or 384 on each horizontal leg. | `07:DE05`, `07:DE0A`, `07:DE9B`, `07:DD6D`, `07:DD95` |
| Low WRAM | $09CC | 1 | Clock modulo eight gates the request. | `07:DDB5` |
| Low WRAM | $1E5D | 2 | Integer camera X. | `07:DEA5` |
| Low WRAM | $1E60 | 2 | Integer camera Y. | `07:DEB4` |
| Small object in X | +$0C | 2 | The three parent addresses are $0D58, $0D98 and $0DD8. | `07:DDDF` |
| Receiver direct page | +$02 | 1 | Even byte displacement in the phase table at $07:DCC6. | `07:DCB6`, `07:DCFC`, `07:DD12`, `07:DD2C`, `07:DD3F`, `07:DD53`, `07:DD7D`, `07:DDA5` |
| Receiver direct page | +$03 | 1 | Entry latch for each horizontal leg. | `07:DD62`, `07:DD66`, `07:DD7F`, `07:DD8A`, `07:DD8E`, `07:DDA7` |
| Receiver direct page | +$1A | 2 | Signed horizontal velocity in units of 1/256 pixel. | `07:DD72`, `07:DD9A` |
| Receiver direct page | +$35 | 2 | Saved integer Y, independent of the live fractional byte. | `07:DD55`, `07:DD59` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `07:DCA2` | `A0 DE` | `07` | `07:DEA0` | `07:DCA1` | Carrier retention. |
| `07:DCA7` | `4B DB 00` | encoded | `00:DB4B` | `07:DCA6` | Retire the linked placement. |
| `07:DCAF` | `7F CC 08` | encoded | `08:CC7F` | `07:DCAE` | Player interaction. |
| `07:DCB3` | `51 D6 08` | encoded | `08:D651` | `07:DCB2` | Player contact. |
| `07:DCEC` | `FC DD` | `07` | `07:DDFC` | `07:DCEB` | Load the phase two wait. |
| `07:DCD7` | `57 D9 00` | encoded | `00:D957` | `07:DCD6` | Ascending position step. |
| `07:DCF3` | `B2 DD` | `07` | `07:DDB2` | `07:DCF2` | Clock gate. |
| `07:DDBD` | `97 DA 00` | encoded | `00:DA97` | `07:DDBC` | Small allocator. |
| `07:DDE3` | `D4 E2 08` | encoded | `08:E2D4` | `07:DDE2` | Integer position transfer. |
| `07:DCBC` | `F2 DD` | `07` | `07:DDF2` | `07:DCBB` | Post-motion contact. |
| `07:DCBF` | `73 C6 08` | encoded | `08:C673` | `07:DCBE` | Animation. |
| `07:DCC3` | `59 D8 00` | encoded | `00:D859` | `07:DCC2` | Display test. |
| `07:DCC6` | `D6 DC` | `07` | `07:DCD6` | `07:DCB8` | Phase zero of the active carrier. |
| `07:DCC8` | `F5 DC` | `07` | `07:DCF5` | `07:DCB8` | Steady ascent. |
| `07:DCCA` | `08 DD` | `07` | `07:DD08` | `07:DCB8` | Upward braking. |
| `07:DCCC` | `19 DD` | `07` | `07:DD19` | `07:DCB8` | Downward acceleration. |
| `07:DCCE` | `38 DD` | `07` | `07:DD38` | `07:DCB8` | Steady descent. |
| `07:DCD0` | `4B DD` | `07` | `07:DD4B` | `07:DCB8` | Return to the original height. |
| `07:DCD2` | `62 DD` | `07` | `07:DD62` | `07:DCB8` | Rightward leg. |
| `07:DCD4` | `8A DD` | `07` | `07:DD8A` | `07:DCB8` | Leftward leg. |
| `07:DCF6` | `99 DE` | `07` | `07:DE99` | `07:DCF5` | Ascent time. |
| `07:DD06` | `B2 DD` | `07` | `07:DDB2` | `07:DD05` | Ascent effect. |
| `07:DD17` | `B2 DD` | `07` | `07:DDB2` | `07:DD16` | Deceleration effect. |
| `07:DD2F` | `FC DD` | `07` | `07:DDFC` | `07:DD2E` | Reload wait. |
| `07:DD36` | `B2 DD` | `07` | `07:DDB2` | `07:DD35` | Falling effect. |
| `07:DD39` | `99 DE` | `07` | `07:DE99` | `07:DD38` | Descent time. |
| `07:DD49` | `B2 DD` | `07` | `07:DDB2` | `07:DD48` | Descent effect. |
| `07:DD60` | `B2 DD` | `07` | `07:DDB2` | `07:DD5F` | Return effect. |
| `07:DD77` | `99 DE` | `07` | `07:DE99` | `07:DD76` | Rightward time. |
| `07:DD88` | `B2 DD` | `07` | `07:DDB2` | `07:DD87` | Rightward effect. |
| `07:DD9F` | `99 DE` | `07` | `07:DE99` | `07:DD9E` | Leftward time. |
| `07:DDB0` | `B2 DD` | `07` | `07:DDB2` | `07:DDAF` | Leftward effect. |
| `07:DD00` | `02 DA 00` | encoded | `00:DA02` | `07:DCFF` | Constant upward speed. |
| `07:DD09` | `19 D9 00` | encoded | `00:D919` | `07:DD08` | Reverse vertical motion. |
| `07:DD1A` | `19 D9 00` | encoded | `00:D919` | `07:DD19` | Continue downward. |
| `07:DD43` | `02 DA 00` | encoded | `00:DA02` | `07:DD42` | Constant downward speed. |
| `07:DD4C` | `57 D9 00` | encoded | `00:D957` | `07:DD4B` | Brake before reset. |
| `07:DD82` | `E3 D9 00` | encoded | `00:D9E3` | `07:DD81` | Move right. |
| `07:DDAA` | `E3 D9 00` | encoded | `00:D9E3` | `07:DDA9` | Move left. |
| `07:DDF8` | `2E CD 08` | encoded | `08:CD2E` | `07:DDF7` | Integer rider displacement. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:CD80` | `034D80` | `07:DE02`, `07:DE07` | 5 | 2 | 1 + 1 | 10 | Five little-endian wait words, 16, 32, 48, 64 and 480. Each vertical plateau uses one less motion visit than its count. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 07:DC95

Active carrier after the main table. D selects a $40-byte enemy slot.

```asm
; Source    M   X   Instruction       Interpretation
07:DC95   8   8   LDA $0B           ; The three stage 09 markers examined here use parameters $40, $80 and $00.
07:DC97   8   8   BIT #$20
07:DC99   8   8   BNE $07:DCAA      ; Parameter $20 bypasses this window on both horizontal legs.
07:DC9B   8   8   AND #$0F
07:DC9D   8   8   CMP #$04
07:DC9F   8   8   BEQ $07:DCAA      ; Low nibble four also bypasses the window on the long vertical trip.
07:DCA1   8   8   JSR $DEA0         ; Evaluate the wide retention window.
07:DCA4   8   8   BCC $07:DCAA      ; Clear carry permits normal processing.
07:DCA6   8   8   JML $00DB4B       ; The controlled outside positions release the carrier.
```

### 07:DEA0

Word camera test. SEP #$20 leaves the final carry intact.

```asm
; Source    M   X   Instruction       Interpretation
07:DEA0   8   8   REP #$20
07:DEA2  16   8   SEC
07:DEA3  16   8   LDA $05
07:DEA5  16   8   SBC $1E5D         ; Subtract integer camera left from actor X.
07:DEA8  16   8   CLC
07:DEA9  16   8   ADC #$0040        ; Bias by 64 before the unsigned comparison.
07:DEAC  16   8   CMP #$0180
07:DEAF  16   8   BCS $07:DEBE      ; X outside the interval from minus 64 through 319 skips the vertical test.
07:DEB1  16   8   SEC
07:DEB2  16   8   LDA $08
07:DEB4  16   8   SBC $1E60         ; Use the pre-motion integer Y.
07:DEB7  16   8   CLC
07:DEB8  16   8   ADC #$0100
07:DEBB  16   8   CMP #$02E0        ; Relative Y from minus 256 through 479 returns clear carry.
07:DEBE  16   8   SEP #$20          ; Return to byte A.
07:DEC0   8   8   RTS
```

### 07:DCAA

Contact before the phase update.

```asm
; Source    M   X   Instruction       Interpretation
07:DCAA   8   8   LDA #$80
07:DCAC   8   8   STA $2C           ; Seed the high bit of the response byte.
07:DCAE   8   8   JSL $08CC7F       ; Resolve the player interaction.
07:DCB2   8   8   JSL $08D651       ; Test contact against the current player.
07:DCB6   8   8   LDX $02           ; The three markers use phase zero during the observed approach.
07:DCB8   8   8   JSR ($DCC6,X)     ; Use +$02 directly as a byte displacement in the eight-word table. The returned index width depends on the allocation.
```

### 07:DCD6

Initial ascent, one eligible visit at a time.

```asm
; Source    M   X   Instruction       Interpretation
07:DCD6   8   8   JSL $00D957       ; Add +$1E=4 to upward velocity and integrate with the fraction.
07:DCDA   8   8   REP #$20
07:DCDC  16   8   LDA #$0100
07:DCDF  16   8   CMP $1C           ; Compare one pixel per visit against the new signed word.
07:DCE1  16   8   BPL $07:DCEE      ; Equality still branches. The next integrated step reaches $0104.
```

### 07:DCE3

The unarmed carrier first exceeds the limit at clock 65.

```asm
; Source    M   X   Instruction       Interpretation
07:DCE3  16   8   STA $1C           ; Clamp the stored word after the $0104 displacement.
07:DCE5  16   8   SEP #$20
07:DCE7   8   8   LDA #$02
07:DCE9   8   8   STA $02           ; Enter phase two for the next visit.
07:DCEB   8   8   JMP $DDFC         ; Select the wait by source parameter.
```

### 07:DDFC

Load the wait with byte registers.

```asm
; Source    M   X   Instruction       Interpretation
07:DDFC   8   8   LDA $0B
07:DDFE   8   8   AND #$3F          ; Remove both mount bits.
07:DE00   8   8   ASL A             ; Double the remaining value.
07:DE01   8   8   TAX
07:DE02   8   8   LDA $CD80,X       ; Load the low byte of the wait from bank $06 at $CD80 + 2 × parameter.
07:DE05   8   8   STA $33
07:DE07   8   8   LDA $CD81,X       ; Read the next byte. Only the parameter-four placement sets it to one.
07:DE0A   8   8   STA $34           ; Complete the word at +$33.
07:DE0C   8   8   RTS
```

### 07:DCEE

Forward the approach request in byte A.

```asm
; Source    M   X   Instruction       Interpretation
07:DCEE  16   8   SEP #$20
07:DCF0   8   8   LDA #$16          ; Select parameter $16.
07:DCF2   8   8   JMP $DDB2         ; Tail jump to the clock gate.
```

### 07:DDB2

The low three clock bits gate a small-object request.

```asm
; Source    M   X   Instruction       Interpretation
07:DDB2   8   8   STA $0000         ; Save the parameter at absolute scratch zero.
07:DDB5   8   8   LDA $09CC
07:DDB8   8   8   AND #$07          ; Only a multiple of eight falls through.
07:DDBA   8   8   BNE $07:DDF1      ; The skipped path reaches $DDF1 with byte indexes.
07:DDBC   8   8   JSL $00DA97       ; A free slot returns with word X.
```

### 07:DDC0

Successful request at clock eight. This return path retains word indexes.

```asm
; Source    M   X   Instruction       Interpretation
07:DDC0   8  16   BNE $07:DDEF      ; A full pool would skip the writes.
07:DDC2   8  16   LDA #$80
07:DDC4   8  16   STA $0000,X       ; Set the small header to $80.
07:DDC7   8  16   LDA #$10
07:DDC9   8  16   STA $000A,X       ; Install small ID $10.
07:DDCC   8  16   LDA #$12
07:DDCE   8  16   STA $0002,X       ; Set its state to $12.
07:DDD1   8  16   LDA $0000
07:DDD4   8  16   STA $000B,X       ; Copy parameter $16.
07:DDD7   8  16   LDA $11
07:DDD9   8  16   STA $0011,X       ; Copy the carrier attributes.
07:DDDC   8  16   REP #$20
07:DDDE  16  16   TDC
07:DDDF  16  16   STA $000C,X       ; Store the actor direct page as the backlink.
07:DDE2  16  16   JSL $08E2D4       ; Copy integer X and Y. The following carrier movement does not change the pending record.
07:DDE6  16  16   SEP #$20
07:DDE8   8  16   LDA $0000
07:DDEB   8  16   CMP #$17
07:DDED   8  16   BCC $07:DDEF      ; The $16 parameter takes the branch.
07:DDEF   8  16   SEP #$20          ; Only the accumulator width is narrowed.
07:DDF1   8  16   RTS               ; This RTS also executes with byte indexes on a skipped request.
```

### 07:DCBB

Tail shown on the skipped-allocation path. The same three starts execute with X16 on clock eight.

```asm
; Source    M   X   Instruction       Interpretation
07:DCBB   8   8   JSR $DDF2         ; Check contact bit zero after movement.
07:DCBE   8   8   JSL $08C673       ; Advance the animation.
07:DCC2   8   8   JML $00D859       ; Submit through the camera test.
```

### 07:DDF2

Post-motion predicate. These instructions also execute with X16 on successful allocation.

```asm
; Source    M   X   Instruction       Interpretation
07:DDF2   8   8   LDA $2C           ; Read the contact byte.
07:DDF4   8   8   LSR A
07:DDF5   8   8   BCC $07:DDFB      ; Bit zero clear skips the player transport call.
```

### 07:DDFB

Both paths rejoin here. The call preserves the entry status, including index width.

```asm
; Source    M   X   Instruction       Interpretation
07:DDFB   8   8   RTS               ; Return to the carrier animation.
```

### 07:DDF7

Player standing on the moving parent. File $03DDF7, D=$0D18 and DBR=$06 in the single-parent test.

```asm
; Source    M   X   Instruction       Interpretation
07:DDF7   8   8   JSL $08CD2E       ; Carry set after LSR means +$2C bit zero was set. Apply integer position minus the pre-motion snapshot to X and Y. P is restored even after an allocation left X16.
```

### 07:DCF5

Phase $02 counts down before moving.

```asm
; Source    M   X   Instruction       Interpretation
07:DCF5   8   8   JSR $DE99         ; Decrement the wait word at +$33.
07:DCF8   8   8   BNE $07:DCFF      ; A nonzero result permits another upward step.
07:DCFA   8   8   LDA #$04
07:DCFC   8   8   STA $02           ; Set phase four without applying velocity or requesting the effect on this visit.
07:DCFE   8   8   RTS
```

### 07:DCFF

Phase $02 while time remains.

```asm
; Source    M   X   Instruction       Interpretation
07:DCFF   8   8   JSL $00DA02       ; Subtract the stored positive velocity from the fixed-point Y position.
07:DD03   8   8   LDA #$16          ; Supply $16 to the shared request gate.
07:DD05   8   8   JMP $DDB2
```

### 07:DD08

Phase $04 passes through zero and reverses.

```asm
; Source    M   X   Instruction       Interpretation
07:DD08   8   8   JSL $00D919       ; Subtract acceleration from vertical speed before the displacement.
07:DD0C   8   8   LDA $1D
07:DD0E   8   8   BPL $07:DD14      ; Zero still selects phase four.
07:DD10   8   8   LDA #$06
07:DD12   8   8   STA $02           ; Switch only after the speed reaches minus four subpixels.
07:DD14   8   8   LDA #$15          ; Use $15 for the request even on the transition.
07:DD16   8   8   JMP $DDB2
```

### 07:DD19

Phase $06 reaches the negative speed limit.

```asm
; Source    M   X   Instruction       Interpretation
07:DD19   8   8   JSL $00D919       ; Keep accelerating downward.
07:DD1D   8   8   REP #$20
07:DD1F  16   8   LDA #$FF00
07:DD22  16   8   CMP $1C           ; Compare minus 256 with the word at +$1C.
07:DD24  16   8   BMI $07:DD31      ; The negative result keeps phase six in the measured range.
07:DD26  16   8   STA $1C           ; Equality clamps on this side, unlike the upward leg.
07:DD28  16   8   SEP #$20
07:DD2A   8   8   LDA #$08
07:DD2C   8   8   STA $02           ; Select phase eight.
07:DD2E   8   8   JMP $DDFC         ; Reload the same wait and return through its RTS.
```

### 07:DD31

Before the negative speed limit, A is sixteen bits at the branch destination.

```asm
; Source    M   X   Instruction       Interpretation
07:DD31  16   8   SEP #$20          ; Restore byte A before loading the request.
07:DD33   8   8   LDA #$15
07:DD35   8   8   JMP $DDB2         ; Leave through the same clock test as phase four.
```

### 07:DD38

Phase $08 uses the second copy of the wait.

```asm
; Source    M   X   Instruction       Interpretation
07:DD38   8   8   JSR $DE99         ; Decrement before displacement.
07:DD3B   8   8   BNE $07:DD42      ; Only nonzero time reaches the motion service.
07:DD3D   8   8   LDA #$0A
07:DD3F   8   8   STA $02           ; Select phase $0A on the stationary visit.
07:DD41   8   8   RTS
```

### 07:DD42

Phase $08 moves down while time remains.

```asm
; Source    M   X   Instruction       Interpretation
07:DD42   8   8   JSL $00DA02       ; Subtract the negative velocity to add one pixel.
07:DD46   8   8   LDA #$15
07:DD48   8   8   JMP $DDB2         ; Visit the effect gate with $15.
```

### 07:DD4B

Phase $0A returns to the initial height.

```asm
; Source    M   X   Instruction       Interpretation
07:DD4B   8   8   JSL $00D957       ; Add four to upward speed and integrate.
07:DD4F   8   8   LDA $1D
07:DD51   8   8   BMI $07:DD5D      ; Negative speed postpones the height correction.
07:DD53   8   8   STZ $02           ; Reset the phase byte on the first zero speed.
07:DD55   8   8   LDA $35           ; Read the integer height saved at initialization by $07:DC79 and $07:DC7D.
07:DD57   8   8   STA $08
07:DD59   8   8   LDA $36
07:DD5B   8   8   STA $09           ; Restore the high byte without clearing the fraction at +$07.
07:DD5D   8   8   LDA #$15
07:DD5F   8   8   JMP $DDB2         ; Even the return visit tests the effect clock.
```

### 07:DD62

Horizontal leg to the right. The entry latch is local to this leg.

```asm
; Source    M   X   Instruction       Interpretation
07:DD62   8   8   LDX $03           ; Read +$03.
07:DD64   8   8   BNE $07:DD76      ; Skip reinitialization when already in motion.
07:DD66   8   8   INC $03           ; Mark the first visit.
07:DD68   8   8   REP #$20
07:DD6A  16   8   LDA #$0180        ; Set the initial count to 384.
07:DD6D  16   8   STA $33
07:DD6F  16   8   LDA #$0040        ; Use signed speed $0040, one quarter pixel per eligible visit.
07:DD72  16   8   STA $1A
07:DD74  16   8   SEP #$20
07:DD76   8   8   JSR $DE99         ; Decrement even on the first visit.
07:DD79   8   8   BNE $07:DD81      ; Keep the current phase for nonzero time.
07:DD7B   8   8   LDA #$0E
07:DD7D   8   8   STA $02           ; Select $0E for the next visit.
07:DD7F   8   8   STZ $03           ; Rearm the entry latch.
07:DD81   8   8   JSL $00D9E3       ; Integrate the old speed even on the last visit.
07:DD85   8   8   LDA #$15
07:DD87   8   8   JMP $DDB2         ; Test the shared clock with parameter $15.
```

### 07:DD8A

Horizontal leg to the left. The entry latch is local to this leg.

```asm
; Source    M   X   Instruction       Interpretation
07:DD8A   8   8   LDX $03           ; Read +$03.
07:DD8C   8   8   BNE $07:DD9E      ; Skip reinitialization when already in motion.
07:DD8E   8   8   INC $03           ; Mark the first visit.
07:DD90   8   8   REP #$20
07:DD92  16   8   LDA #$0180        ; Set the initial count to 384.
07:DD95  16   8   STA $33
07:DD97  16   8   LDA #$FFC0        ; Use signed speed $FFC0, one quarter pixel per eligible visit.
07:DD9A  16   8   STA $1A
07:DD9C  16   8   SEP #$20
07:DD9E   8   8   JSR $DE99         ; Decrement even on the first visit.
07:DDA1   8   8   BNE $07:DDA9      ; Keep the current phase for nonzero time.
07:DDA3   8   8   LDA #$0C
07:DDA5   8   8   STA $02           ; Select $0C for the next visit.
07:DDA7   8   8   STZ $03           ; Rearm the entry latch.
07:DDA9   8   8   JSL $00D9E3       ; Integrate the old speed even on the last visit.
07:DDAD   8   8   LDA #$15
07:DDAF   8   8   JMP $DDB2         ; Test the shared clock with parameter $15.
```

### 07:DE99

Common countdown. Called only with a positive duration in these cycles.

```asm
; Source    M   X   Instruction       Interpretation
07:DE99   8   8   REP #$20          ; Widen A for the word operation.
07:DE9B  16   8   DEC $33           ; Decrement +$33 and +$34 together.
07:DE9D  16   8   SEP #$20          ; Restore byte A and preserve Z for the caller.
07:DE9F   8   8   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-actor-barite-laser.md`
- `docs/parity/native-code/x2/x2-service-019bcf.md`
- `docs/parity/native-placements/x2.md`
- `tools/parity/test_x2_strike_receivers.py`
- `docs/parity/native-code/x2/x2-actor-51.md`
- `tools/parity/test_x2_barite_carrier.py`

## Open questions

- Companion to the B51 pull probe at $07:DF4F. Four actor records are admitted in order 75, 74, 84 and 78. The camera is at (1792,1120). Clocks zero through eleven use the same scan slice. On clock n after initialization, the carrier has risen by 2n(n+1)/256 pixels. Clock eight leaves Y fractions 112. At clock eleven the carrier at X=1912 reaches integer Y=1294 and fraction 248.
- The pending slots at $1818, $1838 and $1858 retain Y=1199, 1167 and 1295 until the excluded small pass. The test observes only creation. It makes no claim about rendering or the later object lifetime.
- A separate continuation dispatches marker 78 alone through clock 65. Clock 64 integrates exactly one pixel and leaves phase zero. Clock 65 integrates 260/256 before clamping velocity to 256, retaining Y fraction 124, selecting phase two and installing counter 16.
- Independent forks place the camera on each boundary or one pixel beyond it. The outer cases reach $07:DCA6 and clear the carrier header. The horizontal and long vertical cases take separate camera bypasses. The experiment keeps the actor centered for motion and leaves the offscreen lifetime open.
- The rider control puts X 40 pixels above record 78. The carrier at D=$0D18 holds contact $81 even when the player fraction is $9E. $08:CD2E preserves the rider fractions. At 60 pixels of separation the first carrier step changes integer Y but skips transport. The player and effect pools do not get a separate turn after the controlled setup.
- At stage/index 09/78, 02/24, 03/40, 02/26 and 0A/39 the first vertical cycles last 289, 321, 353, 385 and 1,217 carrier visits. The selected wait is N. With zero initial fraction, the first integer turning heights lie 64 + N pixels above the starting point. The return at 257 + 2N restores integer Y but retains 252/256. The next step leaves 248/256. At 0A/34 the first horizontal leg adds 96 pixels in 384 visits. The next leg returns in another 384.
- Compare XSharp 79557df3a, BaseEngine.AddProbe8201U and Probe8201U.MoveHorizontally / MoveVertically. The factory sets MoveDistance to 80 for parameters 0, 1, 2, 3 and $20 and to 560 for parameter 4. The original distinguishes the first four waits, and uses 96 pixels horizontally. The host tests half the configured distance for vertical acceleration. Its configured distance alone does not predict a measured maximum. This is a source comparison and leaves the actual host trajectory unmeasured.
- The carrier and selector are specific to X2. No X1 or X3 slot or timing equivalence was tested.
