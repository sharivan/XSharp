# X2 — Barite Laser carriers in the approach to the stage 09 wall

X2 USA, $07:DC95 at headerless file offset $03DC95. The three elevated type 3 ID $2C markers around wall 75 are moving objects. Markers 74 and 84 support the two inward-facing lasers. Marker 78 carries neither. Each rises by increasing subpixel steps. At clock eight all three request a linked small object. Its allocation leaves X16 through the carrier tail, while the ordinary path keeps X8.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Receiver direct page | +$0B | 1 | Parameter bits select camera exceptions independently of mounting. | `07:DC95` |
| Receiver direct page | +$1C | 2 | Signed upward velocity reaches 32 at clock eight. | `07:DCDF` |
| Receiver direct page | +$2C | 1 | Carry test uses only bit zero. | `07:DCAC`, `07:DDF2` |
| Receiver direct page | +$33 | 2 | Two wait bytes selected after clamping the speed. | `07:DE05`, `07:DE0A` |
| Low WRAM | $09CC | 1 | Clock modulo eight gates the request. | `07:DDB5` |
| Low WRAM | $1E5D | 2 | Integer camera X. | `07:DEA5` |
| Low WRAM | $1E60 | 2 | Integer camera Y. | `07:DEB4` |
| Small object in X | +$0C | 2 | The three parent addresses are $0D58, $0D98 and $0DD8. | `07:DDDF` |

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

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:CD80` | `034D80` | `07:DE02`, `07:DE07` | 1 | 2 | 1 + 1 | 2 | Parameter zero supplies a 16-visit counter value from two byte reads. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 07:DC95

Active carrier after the main table. D selects a $40-byte enemy slot.

```asm
; Source    M   X   Instruction       Interpretation
07:DC95   8   8   LDA $0B           ; The three parameters are $40, $80 and $00.
07:DC97   8   8   BIT #$20
07:DC99   8   8   BNE $07:DCAA      ; All lack bit five.
07:DC9B   8   8   AND #$0F
07:DC9D   8   8   CMP #$04
07:DC9F   8   8   BEQ $07:DCAA      ; None has low nibble four.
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
07:DCB8   8   8   JSR ($DCC6,X)     ; Call the word at $DCC6. The returned index width depends on the clock.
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
07:DE02   8   8   LDA $CD80,X       ; Read $10 at $06:CD80.
07:DE05   8   8   STA $33
07:DE07   8   8   LDA $CD81,X       ; Read zero at $06:CD81.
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

No transport with the player at (1888,1318).

```asm
; Source    M   X   Instruction       Interpretation
07:DDFB   8   8   RTS               ; Return to the carrier animation.
```

## Sources

- `docs/parity/native-code/x2/x2-actor-barite-laser.md`
- `docs/parity/native-code/x2/x2-service-019bcf.md`
- `docs/parity/native-placements/x2.md`
- `tools/parity/test_x2_strike_receivers.py`

## Open questions

- Companion to the B51 pull probe at $07:DF4F. Four actor records are admitted in order 75, 74, 84 and 78. The camera is at (1792,1120). Clocks zero through eleven use the same scan slice. On clock n after initialization, the carrier has risen by 2n(n+1)/256 pixels. Clock eight leaves Y fractions 112. At clock eleven the carrier at X=1912 reaches integer Y=1294 and fraction 248.
- The pending slots at $1818, $1838 and $1858 retain Y=1199, 1167 and 1295 until the excluded small pass. The test observes only creation. It makes no claim about rendering or the later object lifetime.
- A separate continuation dispatches marker 78 alone through clock 65. Clock 64 integrates exactly one pixel and leaves phase zero. Clock 65 integrates 260/256 before clamping velocity to 256, retaining Y fraction 124, selecting phase two and installing counter 16.
- Independent forks set the camera on each boundary or one pixel beyond it. The outer cases reach $07:DCA6 and clear the carrier header. The three tested parameters leave the exceptional camera paths, phase-two movement and the player transport path open.
