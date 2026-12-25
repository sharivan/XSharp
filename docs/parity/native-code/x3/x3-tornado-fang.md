# X3 — Charged Tornado Fang attachment, wall probe and collision records

X3 USA actor $17 dispatches on an even byte offset. The immediate byte operands, prior charged listing and the explicit REP/SEP pairs support M8/X8 at entry. During sustain the held-input and energy gate precedes aging. The periodic debit precedes the $CE45 word test and image lookup. Player images $2D and $2E become $A8 and $A9 before indexing, selecting wall-specific rows $36 and $39. Only the second can reach the contact probe. Initialization skips this image rewrite, ignores the lookup carry and finally installs a fixed $BAEE record. A later successful attachment recomputes the record from the final image instead. These are static distinctions relevant when comparing the host gun and collision state.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Charged drill direct page | +$01 | 1 | Even dispatch offset. $02 sustains and $0A requests cleanup. | `01:BE58`, `01:BE6B`, `01:BEB2`, `01:BEF0` |
| Charged drill direct page | +$05 | 2 | Integer world X in pixels, separate from the fraction at +$04. | `01:BFB4` |
| Charged drill direct page | +$08 | 2 | Integer world Y in pixels, separate from the fraction at +$07. | `01:BF96` |
| Charged drill direct page | +$11 | 1 | Bit 6 follows the player on every projection attempt. Other bits survive the sustained update. | `01:BF66`, `01:BF6B`, `01:BE94` |
| Charged drill direct page | +$17 | 1 | Direct image with bit 7 set. The wall check and box selection mask this flag off. | `01:BFBE`, `01:BFC4`, `01:BFEA`, `01:C032` |
| Charged drill direct page | +$20 | 2 | Little-endian collision record offset. In the X3 bank $06 layout, rows contain signed center X, signed center Y, half width and half height. $BB06 is the auxiliary probe. | `01:BEA4`, `01:BEA8`, `01:C003`, `01:C041` |
| Charged drill direct page | +$29 | 2 | Two signed byte offsets, horizontal then vertical, for the map probe. | `01:BFD2`, `01:BFD6`, `01:BFD8` |
| Charged drill direct page | +$37 | 1 | Sustain age modulo 256. The low six bits schedule the debit. | `01:BE85`, `01:BEBA`, `01:BEBC` |
| Charged drill direct page | +$3B | 1 | Contact count modulo 256. Low nibble zero requests debris after increment. | `01:BE83`, `01:BFEC`, `01:BFEE` |
| Player WRAM | $09EF | 1 | Flagged image. The sustained rewrite maps $2D to $A8 and $2E to $A9, ignoring the prior high bit. | `01:BED4`, `01:BEE6`, `01:BF6F` |
| Player WRAM | $09E9 | 1 | Bit 6 is copied into the drill and also controls the sign of the horizontal displacement through a word BIT starting at $09E8. | `01:BF68`, `01:BFA7`, `01:BE8D` |
| Player WRAM | $09DD | 2 | Integer player X in pixels. Add the oriented horizontal offset. | `01:BFB1` |
| Player WRAM | $09E0 | 2 | Integer player Y in pixels. Add the signed vertical offset. | `01:BF93` |
| Player WRAM | $0A09 | 2 | Word required to equal $CE45 on continued attachment. | `01:BECA` |
| ROM $39 | $90A0 | 100 | Image-to-row offsets. The first 100 bytes before $9104 contain 30 nonzero entries, multiples of three from $03 through $5A. Zero rejects projection. | `01:BF76` |
| ROM $39 | $9104 | 93 | Reserved zero triplet followed by 30 (dy, dx, image) triplets. Row offset $36 gives (-21,+7,$0D) and $39 gives (-16,+9,$0E), before facing correction. | `01:BF83`, `01:BF98`, `01:BFB8` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `01:BE5D` | `69 BE` | `01` | `01:BE69` | `01:BE5A` | Program-bank word table indexed by an even byte offset. $00 initializes. |
| `01:BE5F` | `B4 BE` | `01` | `01:BEB4` | `01:BE5A` | Program-bank word table indexed by an even byte offset. $02 gates sustained attachment. |
| `01:BE61` | `1B BF` | `01` | `01:BF1B` | `01:BE5A` | Program-bank word table indexed by an even byte offset. $04 selects the separate launch routine. |
| `01:BE63` | `AE BE` | `01` | `01:BEAE` | `01:BE5A` | Program-bank word table indexed by an even byte offset. $06 clears the response byte and resumes. |
| `01:BE65` | `AE BE` | `01` | `01:BEAE` | `01:BE5A` | Program-bank word table indexed by an even byte offset. $08 aliases the same response handler. |
| `01:BE67` | `52 BF` | `01` | `01:BF52` | `01:BE5A` | Program-bank word table indexed by an even byte offset. $0A performs cleanup. |
| `01:BE88` | `62 BF` | `01` | `01:BF62` | `01:BE87` | First projection ignores carry. |
| `01:BE8B` | `C4 BF` | `01` | `01:BFC4` | `01:BE8A` | First wall probe precedes the fixed record write. |
| `01:BEB5` | `4A AF 01` | encoded | `01:AF4A` | `01:BEB4` | Long call to the sustain guard. |
| `01:BEC5` | `56 A5 04` | encoded | `04:A556` | `01:BEC4` | Long call with request kind $04. |
| `01:BEEA` | `62 BF` | `01` | `01:BF62` | `01:BEE9` | Sustained projection branches on the returned carry. |
| `01:BEF9` | `C4 BF` | `01` | `01:BFC4` | `01:BEF8` | Reevaluate wall contact before choosing a collision box. |
| `01:BEFC` | `30 C0` | `01` | `01:C030` | `01:BEFB` | Recompute the sustained collision record from the final pose. |
| `01:BF77` | `A0 90 39` | encoded | `39:90A0` | `01:BF76` | Long indexed operand addresses the start of the image map. The index is the masked player image. |
| `01:BF84` | `04 91 39` | encoded | `39:9104` | `01:BF83` | Long indexed operand selects the first column of the signed offset triplets. |
| `01:BF99` | `05 91 39` | encoded | `39:9105` | `01:BF98` | Long indexed operand selects the horizontal column using the same byte offset. |
| `01:BFB9` | `06 91 39` | encoded | `39:9106` | `01:BFB8` | Long indexed operand selects the image column. |
| `01:BFCF` | `A4 8C 01` | encoded | `01:8CA4` | `01:BFCE` | Sign the horizontal map offset. |
| `01:BFD9` | `4F BE 04` | encoded | `04:BE4F` | `01:BFD8` | Probe the map using the signed offsets. |
| `01:BFE1` | `FE BF` | `01` | `01:BFFE` | `01:BFE0` | Secondary overlap check for eligible poses when terrain alone did not suffice. |
| `01:BFF5` | `46 C0` | `01` | `01:C046` | `01:BFF4` | Attempt contact debris allocation. |
| `01:C015` | `5C CC 04` | encoded | `04:CC5C` | `01:C014` | Compare collision records for the drill and X-indexed candidate. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 01:BE58

Dispatch the charged actor using the program bank.

```asm
; Source    M   X   Instruction       Interpretation
01:BE58   8   8   LDX $01           ; Load the unscaled byte offset. An adjacent substate byte must not enter X.
01:BE5A   8   8   JMP ($BE5D,X)     ; Six little-endian words at $01:BE5D. No bounds check here.
```

### 01:BE69

Initialize and project once, without the sustain rejection paths.

```asm
; Source    M   X   Instruction       Interpretation
01:BE69   8   8   LDA #$02
01:BE6B   8   8   STA $01           ; Schedule routine $02 for subsequent updates.
01:BE6D   8   8   LDA #$FF
01:BE6F   8   8   STA $10
01:BE71   8   8   STA $27
01:BE73   8   8   STZ $18
01:BE75   8   8   STZ $12
01:BE77   8   8   STZ $30
01:BE79   8   8   STZ $38
01:BE7B   8   8   STZ $39
01:BE7D   8   8   LDA #$13
01:BE7F   8   8   STA $16           ; Set sheet $13 before assigning an image directly.
01:BE81   8   8   STZ $3A           ; Reset the upload counter.
01:BE83   8   8   STZ $3B           ; Reset the wall contact count.
01:BE85   8   8   STZ $37           ; Clear the sustain age.
01:BE87   8   8   JSR $BF62         ; Copy player facing and try the current image directly.
01:BE8A   8   8   JSR $BFC4         ; Run the wall test even if the lookup returned carry set.
01:BE8D   8   8   LDA $09E9
01:BE90   8   8   AND #$70
01:BE92   8   8   ORA #$06
01:BE94   8   8   STA $11           ; Replace attributes with ($09E9 & $70) | $06.
01:BE96   8   8   INC $0A55         ; Increment $0A55 and then $1F35 for this attachment.
01:BE99   8   8   INC $1F35
01:BE9C   8   8   LDA #$44
01:BE9E   8   8   JSL $01802B       ; Request cue $44.
01:BEA2   8   8   LDA #$EE
01:BEA4   8   8   STA $20           ; Store the low byte of the initial collision record.
01:BEA6   8   8   LDA #$BA
01:BEA8   8   8   STA $21           ; Complete $BAEE even if the wall test temporarily selected $BB06.
01:BEAA   8   8   JML $02D636       ; Transfer to the shared camera and drawing path.
```

### 01:BEAE

Both response states fall back into the sustained update.

```asm
; Source    M   X   Instruction       Interpretation
01:BEAE   8   8   STZ $30           ; States $06 and $08 both clear this byte.
01:BEB0   8   8   LDA #$02
01:BEB2   8   8   STA $01           ; Reset routine to $02 before testing sustain.
```

### 01:BEB4

Gate continued attachment, then debit and normalize the player image.

```asm
; Source    M   X   Instruction       Interpretation
01:BEB4   8   8   JSL $01AF4A       ; Check player state, energy and the held Shot bit before changing age.
01:BEB8   8   8   BCS $01:BEEE      ; Carry set retires without a debit.
01:BEBA   8   8   INC $37           ; Increment the eight-bit age first.
01:BEBC   8   8   LDA $37
01:BEBE   8   8   AND #$3F
01:BEC0   8   8   BNE $01:BEC8      ; Skip the debit except on multiples of 64, including wrap to zero.
01:BEC2   8   8   LDA #$04
01:BEC4   8   8   JSL $04A556       ; Request charged kind $04. The argument is not an energy count.
01:BEC8   8   8   REP #$20
01:BECA  16   8   LDA $0A09         ; Read both bytes of the player word with M16.
01:BECD  16   8   CMP #$CE45
01:BED0  16   8   SEP #$20
01:BED2   8   8   BNE $01:BEEE      ; Any value other than $CE45 retires after the possible debit.
01:BED4   8   8   LDA $09EF
01:BED7   8   8   AND #$7F          ; Use only the low seven image bits.
01:BED9   8   8   CMP #$2D
01:BEDB   8   8   BEQ $01:BEE1      ; Image $2D goes to the same rewrite as $2E.
01:BEDD   8   8   CMP #$2E
01:BEDF   8   8   BNE $01:BEE9      ; Leave all other images alone and attempt the lookup.
01:BEE1   8   8   SEC
01:BEE2   8   8   SBC #$05
01:BEE4   8   8   ORA #$80
01:BEE6   8   8   STA $09EF         ; Store $A8 or $A9 in the player image, setting bit 7 even when previously clear.
01:BEE9   8   8   JSR $BF62         ; Project from the resulting image. Failure has already copied facing.
01:BEEC   8   8   BCC $01:BEF3      ; Only carry clear continues the attachment.
01:BEEE   8   8   LDA #$0A
01:BEF0   8   8   STA $01           ; Schedule routine $0A and return. This does not launch the routine $04 arc.
01:BEF2   8   8   RTL
```

### 01:BEF3

Refresh the player firing state and choose the final contact record.

```asm
; Source    M   X   Instruction       Interpretation
01:BEF3   8   8   LDA #$10
01:BEF5   8   8   STA $0A28         ; Write $10 only on a successful sustained attachment.
01:BEF8   8   8   JSR $BFC4         ; May replace drill image $8E with $8F.
01:BEFB   8   8   JSR $C030         ; Compute the collision record after the wall test and before the upload logic.
```

### 01:BF62

Copy facing and look up the byte offset for the current player image.

```asm
; Source    M   X   Instruction       Interpretation
01:BF62   8   8   SEP #$20
01:BF64   8   8   LDA #$40
01:BF66   8   8   TRB $11           ; Clear bit 6 only in the drill attributes.
01:BF68   8   8   AND $09E9
01:BF6B   8   8   TSB $11           ; Copy bit 6 from $09E9 before any lookup failure.
01:BF6D   8   8   REP #$30          ; Both registers become 16-bit. The next two word reads discard their high bytes.
01:BF6F  16  16   LDA $09EF
01:BF72  16  16   AND #$007F        ; Remove the image flag and adjacent byte. There is no comparison against $64.
01:BF75  16  16   TAX
01:BF76  16  16   LDA $3990A0,X     ; Long indexed read from the image map. The low byte is already an offset into $39:9104.
01:BF7A  16  16   AND #$00FF
01:BF7D  16  16   TAX
01:BF7E  16  16   BNE $01:BF83      ; Use nonzero offsets directly, without multiplying by three.
01:BF80  16  16   SEC               ; A zero entry sets carry and skips both position stores and the image store.
01:BF81  16  16   BRA $01:BFC1      ; Join the width restore without disturbing carry.
```

### 01:BF83

Apply signed vertical and horizontal pixel offsets to integer coordinates.

```asm
; Source    M   X   Instruction       Interpretation
01:BF83  16  16   LDA $399104,X     ; Row byte 0 is dy. Mask off the second byte fetched by the word load.
01:BF87  16  16   AND #$00FF
01:BF8A  16  16   BIT #$0080
01:BF8D  16  16   BEQ $01:BF92      ; Skip sign extension for nonnegative dy.
01:BF8F  16  16   ORA #$FF00
01:BF92  16  16   CLC
01:BF93  16  16   ADC $09E0
01:BF96  16  16   STA $08           ; Write integer Y only. The fraction at +$07 survives.
01:BF98  16  16   LDA $399105,X     ; Row byte 1 is dx.
01:BF9C  16  16   AND #$00FF
01:BF9F  16  16   BIT #$0080
01:BFA2  16  16   BEQ $01:BFA7      ; Skip sign extension for nonnegative dx.
01:BFA4  16  16   ORA #$FF00
01:BFA7  16  16   BIT $09E8         ; M16 BIT takes V from bit 14 of the word, bit 6 of $09E9.
01:BFAA  16  16   BVC $01:BFB0      ; Keep dx as stored when that bit is clear.
01:BFAC  16  16   EOR #$FFFF        ; Complement and increment to negate the signed word when facing right.
01:BFAF  16  16   INC A
01:BFB0  16  16   CLC
01:BFB1  16  16   ADC $09DD
01:BFB4  16  16   STA $05           ; Write integer X only. The fraction at +$04 survives.
01:BFB6  16  16   SEP #$20          ; Return to byte loads with the 16-bit row index still intact.
```

### 01:BFB8

Set the drill image directly.

```asm
; Source    M   X   Instruction       Interpretation
01:BFB8   8  16   LDA $399106,X     ; Read row byte 2, an image number.
01:BFBC   8  16   ORA #$80
01:BFBE   8  16   STA $17           ; Store the image with bit 7 set.
01:BFC0   8  16   CLC               ; Signal successful projection.
```

### 01:BFC1

Restore byte widths for both return paths.

```asm
; Source    M   X   Instruction       Interpretation
01:BFC1   8  16   SEP #$30          ; SEP #$30 restores M8/X8 and preserves carry. The failed path arrives M16/X16.
01:BFC3   8   8   RTS
```

### 01:BFC4

Test terrain and a secondary collision only for pose $0E.

```asm
; Source    M   X   Instruction       Interpretation
01:BFC4   8   8   LDA $17
01:BFC6   8   8   AND #$7F
01:BFC8   8   8   CMP #$0E
01:BFCA   8   8   BNE $01:BFF8      ; All other poses go directly to the flag clear.
01:BFCC   8   8   LDA #$08
01:BFCE   8   8   JSL $018CA4       ; Sign the horizontal probe using bit 6 of the drill attributes.
01:BFD2   8   8   STA $29           ; Probe X offset is +8 with the bit clear, -8 with it set.
01:BFD4   8   8   LDA #$F0
01:BFD6   8   8   STA $2A           ; Store -16 as the vertical probe offset.
01:BFD8   8   8   JSL $04BE4F       ; Read a map attribute at the offset location.
01:BFDC   8   8   CMP #$33
01:BFDE   8   8   BPL $01:BFE5      ; BPL tests the sign of the eight-bit subtraction. Values $33 through $B2 go directly to contact.
01:BFE0   8   8   JSR $BFFE         ; Other values try the secondary collision record.
01:BFE3   8   8   BCC $01:BFF8      ; Carry clear rejects contact.
01:BFE5   8   8   INC $0A4F         ; Increment the player-side contact byte.
01:BFE8   8   8   LDA #$8F
01:BFEA   8   8   STA $17           ; Replace $8E with $8F before collision record selection.
01:BFEC   8   8   INC $3B           ; Increment the contact count. A miss does not clear it here.
01:BFEE   8   8   LDA $3B
01:BFF0   8   8   AND #$0F
01:BFF2   8   8   BNE $01:BFF7      ; Skip debris unless the low nibble just became zero.
01:BFF4   8   8   JSR $C046         ; Attempt debris allocation every sixteenth contact.
01:BFF7   8   8   RTS
```

### 01:BFF8

Clear one player-side flag on a miss or ineligible pose.

```asm
; Source    M   X   Instruction       Interpretation
01:BFF8   8   8   LDA #$08
01:BFFA   8   8   TRB $0A84         ; TRB clears only bit 3 of $0A84. The drill contact count is unchanged.
01:BFFD   8   8   RTS
```

### 01:BFFE

Probe a candidate object with a separate narrow contact box.

```asm
; Source    M   X   Instruction       Interpretation
01:BFFE   8   8   REP #$30
01:C000  16  16   LDA #$BB06
01:C003  16  16   STA $20           ; Install $BB06 temporarily. Bank $06 data gives center (+8,-16) before mirroring and half extents (1,1).
01:C005  16  16   LDX #$0D18        ; Load X with $0D18 once. The loop back edge skips this load.
01:C008  16  16   SEP #$20
01:C00A   8  16   LDA $0000,X
01:C00D   8  16   BEQ $01:C01A      ; Skip the overlap call for an inactive record.
01:C00F   8  16   LDA $002C,X
01:C012   8  16   BPL $01:C01A      ; Also skip it unless bit 7 of the X-indexed +$2C byte is set.
01:C014   8  16   JSL $04CC5C       ; Compare the drill and candidate records using their +$20 words.
01:C018   8  16   BCS $01:C02D      ; Carry set takes the success return.
01:C01A   8  16   REP #$20
01:C01C  16  16   TYA               ; The loop copies Y, not X, to A. No Y initialization occurs in this helper.
01:C01D  16  16   CLC
01:C01E  16  16   ADC #$0040        ; Advance the copied value by $40 in 16-bit arithmetic.
01:C021  16  16   CMP #$10D8
01:C024  16  16   BCS $01:C029      ; Unsigned result at or above $10D8 exits with carry clear.
01:C026  16  16   TAY               ; Write back to Y. The record loads at $C00A and $C00F still index by X.
01:C027  16  16   BRA $01:C008      ; Repeat at the M8 switch, not at the LDX.
```

### 01:C029

Return a secondary miss.

```asm
; Source    M   X   Instruction       Interpretation
01:C029  16  16   SEP #$30          ; Restore both widths, then clear carry.
01:C02B   8   8   CLC
01:C02C   8   8   RTS
```

### 01:C02D

Return a secondary hit.

```asm
; Source    M   X   Instruction       Interpretation
01:C02D   8  16   SEP #$31          ; SEP #$31 restores M8/X8 and sets carry together.
01:C02F   8   8   RTS
```

### 01:C030

Resolve the sustained pose to a four-byte collision record.

```asm
; Source    M   X   Instruction       Interpretation
01:C030   8   8   REP #$20
01:C032  16   8   LDA $17
01:C034  16   8   AND #$007F        ; Keep the seven-bit drill image and discard the adjacent byte.
01:C037  16   8   SEC
01:C038  16   8   SBC #$000C        ; Subtract the first charged pose $0C.
01:C03B  16   8   ASL A             ; Two shifts give four bytes per pose, with no bounds check.
01:C03C  16   8   ASL A
01:C03D  16   8   CLC
01:C03E  16   8   ADC #$BAEE        ; Add the base $BAEE. Pose $0E produces $BAF6 and pose $0F produces $BAFA.
01:C041  16   8   STA $20           ; Replace the temporary pointer. The contact pose record at $06:BAFA contains four zero bytes.
01:C043  16   8   SEP #$20          ; Restore the caller accumulator width.
01:C045   8   8   RTS
```

## Sources

- `docs/parity/x3-tornado-fang/README.md`
- `docs/parity/x3-tornado-fang/charged.asm`
- `XSharp/Engine/Players/X3TornadoFangControl.cs`
- `XSharp/Engine/Players/X3TornadoFangData.g.cs`
- `XSharp.Tests/X3TornadoFangTests.cs`

## Open questions

- The fallback loop tests an X-indexed record but advances Y. The initial Y and the runtime hit sequence are unresolved. Do not infer a scan of fifteen different slots from the bound alone.
- The host guards image keys at 100. The native routine masks to seven bits without that range check. No evidence here establishes that keys $64 through $7F occur in play or that failed lookup is reachable on spawn.
- The source of the $CE45 value, the caller that selects routine $04, the full receiver policy and rendered frame timing remain outside this static review. No emulator run or gameplay parity claim.
