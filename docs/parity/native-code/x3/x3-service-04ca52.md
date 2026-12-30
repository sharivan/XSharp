# X3 — Wall probe priority and kick effect height

The X3 USA wall check runs in ROM at $04:CA52 (unheadered LoROM offset $024A52). With player D = $09D8 it tests the positive X side before the negative side. Each side samples up to three heights. The first six-bit material at or above $33 stops that side, including $36 which rejects it immediately. A lower sample of $3C sets V on success. Other hits clear V. On success A retains the material, Y names the side and player +$81 retains the height index. The dash-button path uses carry to arm a ten-count buffer. A separate kick entry consumes +$81 to position an allocated effect. With DBR $06 as in normal setup, its signed offsets for indices 0, 1 and 2 are +18, 0 and -16 pixels. The index is mutable between the probe and effect creation.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player direct page at $09D8 | +$02 | 1 | The button path tests action values $02, $08, $10 and $12 before deciding whether to sample. | `04:A99F`, `04:A9A1`, `04:A9A5`, `04:A9A9`, `04:A9AD` |
| Player direct page at $09D8 | +$05 | 2 | Integer X coordinate in pixels. Added to a signed effect displacement with word wraparound. | `04:B623` |
| Player direct page at $09D8 | +$08 | 2 | Integer Y coordinate in pixels. The effect uses a signed table offset relative to this word. | `04:B63D` |
| Player direct page at $09D8 | +$11 | 1 | Orientation and attribute source. The slot copy preserves mask $F1 and sets bit 2. | `04:B60E`, `04:B610`, `04:B612` |
| Player direct page at $09D8 | +$20 | 2 | Little-endian descriptor offset in the inherited data bank. The four offsets selected by $04:B645 and $04:B658 are $B404, $B40E, $B418 and $B422. | `04:CA68`, `04:CA75`, `04:CAA3`, `04:CAB5` |
| Player direct page at $09D8 | +$29 | 1 | Signed X offset in pixels. The same byte applies to all three heights of a side. | `04:CA83`, `04:CA94`, `04:CAAA`, `04:CAC0` |
| Player direct page at $09D8 | +$2A | 1 | Signed Y offset in pixels. Each sample replaces the preceding value. | `04:CA92`, `04:CAA8`, `04:CABE` |
| Player direct page at $09D8 | +$2C | 1 | Bit 7 bypasses the wall sampler in the button path. The bypass does not write the height index here. | `04:A9B1`, `04:A9B3` |
| Player direct page at $09D8 | +$3A | 1 | Fresh input low byte. Bit 7 enables this dash-button routine after the global gate. | `04:A999`, `04:A99B` |
| Player direct page at $09D8 | +$56 | 1 | Wall buffer loaded with decimal ten on a latched or sampled contact in the eligible actions. | `04:A9BD` |
| Player direct page at $09D8 | +$69 | 1 | Bit 6 selects the positive fourteen-pixel effect X displacement. Read through a word BIT at +$68. | `04:B61C`, `04:B61E`, `04:B620` |
| Player direct page at $09D8 | +$81 | 1 | Height index of the last sample on the attempted side. Zero means lower, one center, two upper. A miss can still leave a value here. It is not a boolean hit flag. | `04:CA85`, `04:CAA1`, `04:CAB3`, `04:B628` |
| Low WRAM | $1F36 | 1 | A nonzero value suppresses this button request before input or wall tests. | `04:A994`, `04:A997` |
| Ten-byte descriptor at DBR:[player +$20] | +$05 | 1 | Signed horizontal center in pixels. In bank $06 all four reviewed descriptors have zero here. | `04:CA80` |
| Ten-byte descriptor at DBR:[player +$20] | +$06 | 1 | Signed vertical center. Under DBR $06 this is -1 for $B404 and $B418 or +3 for $B40E and $B422. | `04:CA87`, `04:CAA5`, `04:CAB7` |
| Ten-byte descriptor at DBR:[player +$20] | +$07 | 1 | Horizontal extent. Under DBR $06 the four values are 6, yielding horizontal probes at +14 and -14 pixels. | `04:CA6A`, `04:CA77` |
| Ten-byte descriptor at DBR:[player +$20] | +$08 | 1 | Vertical extent. Under DBR $06 the $B404 and $B418 records use 17 pixels and $B40E and $B422 use 21. Both pairs place the upper probe at -18. | `04:CA8B`, `04:CABB` |
| Ten-byte descriptor at DBR:[player +$20] | +$09 | 1 | Lower inset applied only to sample zero. Under DBR $06 all four use 8 pixels, yielding lower probes at +8 or +16. | `04:CA8F` |
| Effect vertical offsets under DBR $06 | $B3B1 | 3 | Three verified signed one-byte values for the three probe indices, in pixels. The consumer has no range check for values from other writers. | `04:B62E`, `04:B631`, `04:B634`, `04:B639` |
| Secondary slot in low WRAM | +$00 | 1 | Claim byte incremented only after successful allocation. | `04:B601` |
| Secondary slot in low WRAM | +$05 | 2 | Integer X placed fourteen pixels to the selected side of the player. | `04:B625` |
| Secondary slot in low WRAM | +$08 | 2 | Integer Y determined by a signed, height-indexed offset independent of the raw probe Y offset. | `04:B63F` |
| Secondary slot in low WRAM | +$0A | 1 | ID $10. | `04:B606` |
| Secondary slot in low WRAM | +$0B | 1 | Subtype $0E. | `04:B60B` |
| Secondary slot in low WRAM | +$11 | 1 | Attribute copy with mask $F1 and forced bit 2. | `04:B614` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `04:CA53` | `64 CA 04` | encoded | `04:CA64` | `04:CA52` | Positive X side call. A hit suppresses the opposite side. |
| `04:CA59` | `71 CA 04` | encoded | `04:CA71` | `04:CA58` | Negative X side call reached only after the first side fails. |
| `04:CA95` | `53 BE` | `04` | `04:BE53` | `04:CA94` | Program-bank call with lower offsets in +$29 and +$2A. |
| `04:CAAB` | `53 BE` | `04` | `04:BE53` | `04:CAAA` | Program-bank call with the same X and center Y. |
| `04:CAC1` | `53 BE` | `04` | `04:BE53` | `04:CAC0` | Program-bank call for the final upper sample. |
| `04:A9B6` | `52 CA 04` | encoded | `04:CA52` | `04:A9B5` | Probe both sides if contact is not latched. Carry controls the buffer write. |
| `04:B5FC` | `59 D8 02` | encoded | `02:D859` | `04:B5FB` | Enter the secondary slot allocator directly. It returns a 16-bit index when a slot is available. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 04:CA52

Try the positive X side first and report negative X only after a miss.

```asm
; Source    M   X   Instruction       Interpretation
04:CA52   8   8   JSL $04CA64       ; Player callers use A8 and X8. The first subroutine sets A8, widens indices for the descriptor, then restores byte indices on all exits.
04:CA56   8   8   BCS $04:CA61      ; Carry set selects the positive X result without touching the other side.
04:CA58   8   8   JSL $04CA71       ; Repeat on the negative X side. Its setup resets the height index.
04:CA5C   8   8   BCC $04:CA63      ; If neither side succeeds, return with C clear. No side value is assigned to Y on that path.
04:CA5E   8   8   LDY #$40          ; Negative X success returns Y = $40. LDY writes N and Z but leaves A, C and V intact.
04:CA60   8   8   RTL
```

### 04:CA61

Return the positive X side or share the failure return.

```asm
; Source    M   X   Instruction       Interpretation
04:CA61   8   8   LDY #$00          ; Positive X success sets Y = 0. The caller must use carry to tell a hit from a miss.
04:CA63   8   8   RTL               ; Both the positive hit and the double miss return here.
```

### 04:CA64

Build the positive horizontal offset.

```asm
; Source    M   X   Instruction       Interpretation
04:CA64   8   8   SEP #$20          ; Set A to eight bits before reading individual descriptor bytes.
04:CA66   8   8   REP #$11          ; REP clears X and C, selecting sixteen-bit indices and zero carry for ADC.
04:CA68   8  16   LDX $20           ; Load the bank-relative descriptor offset from the player direct page.
04:CA6A   8  16   LDA $0007,X       ; Read descriptor +7 under the inherited data bank.
04:CA6D   8  16   ADC #$08          ; Add eight to the horizontal extent in byte arithmetic.
04:CA6F   8  16   BRA $04:CA7F      ; Join the common horizontal center adjustment.
```

### 04:CA71

Build the negative horizontal offset.

```asm
; Source    M   X   Instruction       Interpretation
04:CA71   8   8   SEP #$21          ; Set M and carry together for the later subtraction.
04:CA73   8   8   REP #$10          ; Widen indices without changing carry.
04:CA75   8  16   LDX $20           ; Read the same descriptor pointer.
04:CA77   8  16   LDA $0007,X       ; Fetch the one-byte horizontal extent.
04:CA7A   8  16   EOR #$FF          ; Complement and increment to negate the byte. These operations preserve carry.
04:CA7C   8  16   INC A
04:CA7D   8  16   SBC #$08          ; Subtract eight with no incoming borrow. The offset is minus the extent minus eight, modulo 256.
```

### 04:CA7F

Probe the lowest height and distinguish material $3C.

```asm
; Source    M   X   Instruction       Interpretation
04:CA7F   8  16   CLC               ; Discard carry from either horizontal calculation.
04:CA80   8  16   ADC $0005,X       ; Add the descriptor center X byte to the signed reach.
04:CA83   8  16   STA $29           ; Store the shared signed horizontal offset for the current side.
04:CA85   8  16   STZ $81           ; Reset +$81 to zero for this side, including when retrying after a rejected positive X sample.
04:CA87   8  16   LDA $0006,X       ; Start from the descriptor vertical center.
04:CA8A   8  16   CLC
04:CA8B   8  16   ADC $0008,X       ; Add the vertical extent.
04:CA8E   8  16   SEC
04:CA8F   8  16   SBC $0009,X       ; Subtract the lower inset without a borrow.
04:CA92   8  16   STA $2A           ; The low probe offset is center Y + extent - inset, in bytes.
04:CA94   8  16   JSR $BE53         ; The sampler at $BE53 saves P, X and D. It sign-extends +$29 and +$2A against the actor pixel words and restores A8, X16 via PLP before returning.
04:CA97   8  16   AND #$3F          ; Keep the low six bits. High material flags cannot affect the following comparisons.
04:CA99   8  16   CMP #$3C
04:CA9B   8  16   BEQ $04:CAD6      ; An exact masked $3C here returns with V set and C still set by CMP. This exception exists only for the first height.
04:CA9D   8  16   CMP #$33
04:CA9F   8  16   BCS $04:CAC9      ; Any remaining value at least $33 goes to the shared $36 test. Only a value below $33 advances to the center.
```

### 04:CAA1

Probe the vertical center only after the first sample was below $33.

```asm
; Source    M   X   Instruction       Interpretation
04:CAA1   8  16   INC $81           ; Set height index 1.
04:CAA3   8  16   LDX $20           ; Reload the descriptor offset.
04:CAA5   8  16   LDA $0006,X
04:CAA8   8  16   STA $2A           ; Use descriptor +6 alone as the signed Y offset.
04:CAAA   8  16   JSR $BE53         ; The same sampler restores A8 and X16.
04:CAAD   8  16   AND #$3F          ; Mask the returned material to six bits.
04:CAAF   8  16   CMP #$33
04:CAB1   8  16   BCS $04:CAC9      ; A value at least $33 ends sampling on this side, even if the next comparison rejects $36. There is no special $3C branch here.
```

### 04:CAB3

Probe the highest sample and return ordinary success.

```asm
; Source    M   X   Instruction       Interpretation
04:CAB3   8  16   INC $81           ; Set height index 2.
04:CAB5   8  16   LDX $20           ; Reload the descriptor offset.
04:CAB7   8  16   LDA $0006,X
04:CABA   8  16   SEC
04:CABB   8  16   SBC $0008,X       ; Compute center Y minus vertical extent with SEC supplying no initial borrow.
04:CABE   8  16   STA $2A           ; Store the final signed Y offset.
04:CAC0   8  16   JSR $BE53         ; Sample the same horizontal position, returning with A8 and X16.
04:CAC3   8  16   AND #$3F          ; Keep the six-bit material in A.
04:CAC5   8  16   CMP #$33
04:CAC7   8  16   BCC $04:CAD2      ; A final value below $33 misses this side.
04:CAC9   8  16   CMP #$36          ; All three threshold hits converge here except the lower $3C case.
04:CACB   8  16   BEQ $04:CAD2      ; An exact $36 rejects this side immediately. No lower-priority sample on this side is attempted.
04:CACD   8  16   SEP #$11          ; Set byte indices and carry for a hit.
04:CACF   8   8   REP #$40          ; Clear overflow for every ordinary hit, including $3C at index 1 or 2.
04:CAD1   8   8   RTL               ; Return the masked material in A and leave the selected index in +$81.
```

### 04:CAD2

Return a rejected side.

```asm
; Source    M   X   Instruction       Interpretation
04:CAD2   8  16   SEP #$10          ; Restore byte indices.
04:CAD4   8   8   CLC               ; Return C clear without assigning a new V value. The wrapper may now try the negative side.
04:CAD5   8   8   RTL
```

### 04:CAD6

Return a lower $3C hit.

```asm
; Source    M   X   Instruction       Interpretation
04:CAD6   8  16   SEP #$50          ; Set V and byte indices. Equality at $CA99 already set carry. The returned A remains $3C and the height index is zero.
04:CAD8   8   8   RTL
```

### 04:A994

Button dash admission uses the same check to arm the wall buffer.

```asm
; Source    M   X   Instruction       Interpretation
04:A994   8   8   LDA $1F36         ; Read the global byte gate. The direct player entry at $04:8002 establishes A8 and byte indices.
04:A997   8   8   BNE $04:A993      ; Nonzero returns through the RTS immediately before this entry.
04:A999   8   8   LDA $3A
04:A99B   8   8   BIT #$80          ; Test bit 7 of the fresh input low byte.
04:A99D   8   8   BEQ $04:A993      ; No such edge returns through $A993.
04:A99F   8   8   LDA $02
04:A9A1   8   8   CMP #$02
04:A9A3   8   8   BEQ $04:A9B1      ; Action $02 enters the wall test.
04:A9A5   8   8   CMP #$08
04:A9A7   8   8   BEQ $04:A9B1      ; Action $08 also enters the wall test.
04:A9A9   8   8   CMP #$10
04:A9AB   8   8   BEQ $04:A9B1      ; Action $10 also qualifies.
04:A9AD   8   8   CMP #$12
04:A9AF   8   8   BNE $04:A9BF      ; Only $12 joins those three. All other actions bypass this buffer write and continue at $A9BF.
04:A9B1   8   8   LDA $2C
04:A9B3   8   8   BMI $04:A9BB      ; A latched contact in +$2C bit 7 skips both probes and writes the buffer directly.
04:A9B5   8   8   JSL $04CA52       ; Otherwise test both sides. The wrapper returns byte A and indices.
04:A9B9   8   8   BCC $04:A9BF      ; A miss skips the write. This path does not clear an existing buffer value.
04:A9BB   8   8   LDA #$0A
04:A9BD   8   8   STA $56           ; Store ten in the wall buffer before the separate ground check. This caller ignores the material and returned side.
```

### 04:B5FB

Kick entry asks for a free secondary slot.

```asm
; Source    M   X   Instruction       Interpretation
04:B5FB   8   8   JSL $02D859       ; Called at $04:8873. The $02:D859 allocator scans 32-byte slots from $1818 to below $1D18. It returns A8 and X16, with Z set for a free slot.
```

### 04:B5FF

Position the secondary slot from the current side and retained height.

```asm
; Source    M   X   Instruction       Interpretation
04:B5FF   8  16   BNE $04:B642      ; Z clear skips all slot writes and returns through the width reset.
04:B601   8  16   INC $0000,X       ; Increment the low byte of a free slot to publish it.
04:B604   8  16   LDA #$10
04:B606   8  16   STA $000A,X       ; Set ID $10.
04:B609   8  16   LDA #$0E
04:B60B   8  16   STA $000B,X       ; Set subtype $0E.
04:B60E   8  16   LDA $11
04:B610   8  16   AND #$F1          ; Keep bits 7..4 and bit 0 of player +$11.
04:B612   8  16   ORA #$04
04:B614   8  16   STA $0011,X       ; Store those bits with bit 2 forced on.
04:B617   8  16   REP #$21          ; Select sixteen-bit A and clear carry before adding a signed pixel displacement.
04:B619  16  16   LDA #$FFF2        ; Default X delta is -14.
04:B61C  16  16   BIT $68           ; The 16-bit BIT reads bit 14 from +$68, which is bit 6 of +$69. This sets V without modifying carry.
04:B61E  16  16   BVC $04:B623      ; When that bit is clear retain -14.
04:B620  16  16   LDA #$000E        ; Otherwise use +14 pixels.
04:B623  16  16   ADC $05
04:B625  16  16   STA $0005,X       ; Store player X plus signed delta as an integer word.
04:B628  16  16   LDA $81           ; Read +$81 and the adjacent byte, then retain only the unsigned low byte.
04:B62A  16  16   AND #$00FF
04:B62D  16  16   TAY               ; Use the index without doubling it or checking a limit.
04:B62E  16  16   LDA $B3B1,Y       ; Read a word at DBR:$B3B1 + index. Under DBR $06, the low bytes at indices 0, 1 and 2 encode +18, 0 and -16.
04:B631  16  16   AND #$00FF        ; The high byte of the overlapping word read is discarded.
04:B634  16  16   BIT #$0080
04:B637  16  16   BEQ $04:B63C      ; Skip sign extension if bit 7 is clear.
04:B639  16  16   ORA #$FF00        ; Fill the high byte with $FF for a negative signed Y delta.
04:B63C  16  16   CLC
04:B63D  16  16   ADC $08           ; Add the signed offset to the player integer Y word.
04:B63F  16  16   STA $0008,X       ; Store the resulting integer Y in the secondary slot.
04:B642  16  16   SEP #$30          ; Restore byte A and indices on both success and exhaustion.
04:B644   8   8   RTS
```

## Sources

- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-vertical-dash.md`
- `docs/parity/native-code/x3/x3-wall-contact.md`
- `docs/parity/native-code/x3/x3-proximity.md`
- `XSharp/Engine/Entities/Player.cs`
- `XSharp/Engine/Entities/Effects/WallKickEffect.cs`
- `tools/parity/test_x3_wall_effect_dispatch.py`
- `tools/parity/test_x3_catfish_wall_effects.py`
- `docs/parity/native-x3-catfish-wall-effects/README.md`

## Open questions

- Static code and table inspection only. No emulator run, frame timing, rendered position or gameplay parity is claimed. The wall sampler is called directly in bank $04. Its map lookup and global collision semantics are outside this note.
- The descriptor and effect lookup use absolute indexed reads under the inherited data bank. The values here use bank $06 as initialized at $00:803B. These helpers do not themselves establish DBR. Alternate calling contexts would need independent verification.
- Player.cs requests StartWallKickEffect during its wall jump sequence. WallKickEffect.GetOrigin computes from the hitbox corner, direction and a constant vertical offset of 27. That method has no explicit height-index argument. Coordinate origins, dispatch to other effects and active game configuration must be reconciled before inferring an on-screen difference.
- The slide jump path at $04:89C6 can replace the sampled height with index 1 on contact. Other callers can supply an index without invoking this probe. The V flag after failure has no defined wall-contact interpretation here.
- P04. Across five of the six Catfish recordings, 35 wall flashes run with the $04:B606 store and the $02:F26B clear. Each record lasts three observations. The separate X3WallKickFlash path at 999a448e uses a saved height. Its six side and height controls passed. The earlier generic WallKickEffect comparison does not characterize that X3 path.
