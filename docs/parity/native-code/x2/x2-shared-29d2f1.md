# X2 — Magnetic field links, ordered release and a width-dependent timer after exhaustion

Entry `$29:D2F1` at file offset `$14D2F1` in the unheadered image. The field owner is type 1 $1B with D at its short record, DBR $06 and byte widths. Both calls first clear the headers of the saved type 1 $33 and type 3 $02 slots in that order. A null address skips only its own pair of stores. Each nonzero link is cleared after the four header bytes. The caller then restores three colors. The alternating path can allocate a new pair immediately. Failure of either allocator leaves X wide and changes which bytes contribute to the next duration lookup.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Field owner D | +$03 | 2 | Phase index followed by the X fraction. A failed allocation exposes both to the next LDX. | `29:D078`, `29:D082`, `29:D097`, `00:DD81` |
| Field owner D | +$14 | 2 | Link to type 3 $02 variant seven, released second. | `29:CFFB`, `29:D236`, `29:D2FF`, `29:D309` |
| Field owner D | +$1A | 2 | Countdown, with a possibly unintended table word after pool exhaustion. | `29:CFF7`, `29:D09E`, `29:D064` |
| Field owner D | +$1C | 2 | Link to the type 1 $33 palette record. Can survive failure of the second allocator. | `29:CFF9`, `29:D20D`, `29:D2F3`, `29:D2FD` |
| Linked short slot | +$00 | 4 | Occupancy and three state bytes cleared in two word stores. | `29:D2F7`, `29:D2FA` |
| Linked large slot | +$00 | 4 | Second pair of header words. Coordinates, ID and variant survive this release. | `29:D303`, `29:D306` |
| Linked short slot | +$0A | 2 | ID $33 followed by direction-dependent selector $1C or $1D. | `29:D214`, `29:D218` |
| Linked large slot | +$0A | 2 | ID $02 followed by variant $07. | `29:D23D`, `29:D242` |
| Bank $06 | $E9FD | 8 | Four ordinary duration words selected by byte offset. The two active phases invoke the allocator immediately before this read. | `29:D094`, `29:D097`, `29:D09B` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `29:D09C` | `FD E9` | `06` | `06:E9FD` | `29:D09B` | Normal duration table in DBR $06. No local mask limits X to the first four words. |
| `29:D01C` | `5A D2` | `29` | `29:D25A` | `29:D01B` | Test the outer interval of the selected field. |
| `29:D024` | `F1 D2` | `29` | `29:D2F1` | `29:D023` | Release the pair. |
| `29:D027` | `DA D2` | `29` | `29:D2DA` | `29:D026` | Stage the three neutral colors. |
| `29:D02A` | `4B DB 00` | encoded | `00:DB4B` | `29:D029` | Clear the optional placement marker and the owner through the shared release. |
| `29:D071` | `F1 D2` | `29` | `29:D2F1` | `29:D070` | Release any pair from the preceding phase. |
| `29:D074` | `DA D2` | `29` | `29:D2DA` | `29:D073` | Stage neutral colors before changing the phase. |
| `29:D095` | `00 D2` | `29` | `29:D200` | `29:D094` | Allocate one short child before the large one. Either failure returns with 16-bit indices. |
| `29:D206` | `97 DA 00` | encoded | `00:DA97` | `29:D205` | Search 40 headers at $1818 with stride $20. |
| `29:D230` | `E5 DA 00` | encoded | `00:DAE5` | `29:D22F` | Search 15 headers at $0D18 with stride $40. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 29:CFF2

Owner setup after duplicate admission, documented in x2-actor-pararoid-s38.

```asm
; Source    M   X   Instruction       Interpretation
29:CFF2   8   8   REP #$20
29:CFF4  16   8   LDA #$000A
29:CFF7  16   8   STA $1A           ; Initial duration ten.
29:CFF9  16   8   STZ $1C           ; Initialize the palette link to zero.
29:CFFB  16   8   STZ $14           ; Initialize the large companion link to zero.
29:CFFD  16   8   SEP #$20
```

### 29:D01B

Owner retirement calls the release routine before the palette restore.

```asm
; Source    M   X   Instruction       Interpretation
29:D01B   8   8   JSR $D25A         ; Test the outer interval of the selected field.
29:D01E   8   8   BCC $29:D02D      ; An in-range record bypasses retirement.
29:D020   8   8   STZ $1F53         ; Clear the mode byte.
29:D023   8   8   JSR $D2F1         ; Release the pair.
29:D026   8   8   JSR $D2DA         ; Stage the three neutral colors.
29:D029   8   8   JML $00DB4B       ; Clear the optional placement marker and the owner through the shared release.
```

### 29:D070

Alternate caller on word countdown expiry. No write here to $1F53 or $09F6.

```asm
; Source    M   X   Instruction       Interpretation
29:D070   8   8   JSR $D2F1         ; Release any pair from the preceding phase.
29:D073   8   8   JSR $D2DA         ; Stage neutral colors before changing the phase.
29:D076   8   8   SEP #$30
29:D078   8   8   LDA $03           ; Increment the phase byte twice.
29:D07A   8   8   INC A
29:D07B   8   8   INC A
29:D07C   8   8   CMP #$08
29:D07E   8   8   BCC $29:D082      ; Wrap eight to zero.
29:D080   8   8   LDA #$00
29:D082   8   8   STA $03           ; Commit the next phase even if a later allocation fails.
29:D084   8   8   CMP #$02
29:D086   8   8   BEQ $29:D08E      ; Two selects upward.
29:D088   8   8   CMP #$06
29:D08A   8   8   BEQ $29:D092      ; Six selects downward.
29:D08C   8   8   BRA $29:D097      ; Both neutral phases skip allocation and retain byte X.
```

### 29:D2F1

No allocator, ID check, rollback or placement rearm is performed by the pair release itself.

```asm
; Source    M   X   Instruction       Interpretation
29:D2F1   8   8   REP #$30          ; Widen A and both indices.
29:D2F3  16  16   LDX $1C           ; Fetch the short slot address as a word.
29:D2F5  16  16   BEQ $29:D2FF      ; Zero skips the first pair only.
29:D2F7  16  16   STZ $0000,X       ; Clear occupancy and primary state at DB:X.
29:D2FA  16  16   STZ $0002,X       ; Clear two further bytes. No field above offset three is touched.
29:D2FD  16  16   STZ $1C           ; Clear the saved short-slot address.
29:D2FF  16  16   LDX $14           ; Always fetch the large slot address.
29:D301  16  16   BEQ $29:D30B      ; A zero large link bypasses its own stores.
29:D303  16  16   STZ $0000,X       ; Clear the large header at DB:X.
29:D306  16  16   STZ $0002,X       ; Clear offsets two and three as well.
29:D309  16  16   STZ $14           ; Discard the large link.
29:D30B  16  16   SEP #$30          ; Truncate X back to the low byte of the original second link.
29:D30D   8   8   RTS               ; RTS preserves A, Y, D, DBR, C and V. N and Z describe the second LDX at word width.
```

### 29:D08E

Entry to the upward phase.

```asm
; Source    M   X   Instruction       Interpretation
29:D08E   8   8   LDA #$1C          ; Pass $1C as the first child parameter.
29:D090   8   8   BRA $29:D094
```

### 29:D092

Entry to the downward phase or the common request.

```asm
; Source    M   X   Instruction       Interpretation
29:D092   8   8   LDA #$1D          ; Pass $1D for the downward phase.
29:D094   8   8   JSR $D200         ; Allocate one short child before the large one. Either failure returns with 16-bit indices.
```

### 29:D200

First allocator from the ordinary field setup and the alternating phase entry.

```asm
; Source    M   X   Instruction       Interpretation
29:D200   8   8   SEP #$20          ; Use byte A even if entered from a different width.
29:D202   8   8   REP #$10          ; The following searches need word indices.
29:D204   8  16   PHA               ; Save the requested direction across allocation.
29:D205   8  16   JSL $00DA97       ; Search 40 headers at $1818 with stride $20.
29:D209   8  16   BEQ $29:D20D      ; Z set means a free header was found.
29:D20B   8  16   PLA               ; Recover the parameter even on failure.
29:D20C   8  16   RTS               ; Neither link is installed on this path. X remains wide.
```

### 29:D20D

The first record is already committed before the second search.

```asm
; Source    M   X   Instruction       Interpretation
29:D20D   8  16   STX $1C           ; Save the full X address at +$1C.
29:D20F   8  16   INC $0000,X
29:D212   8  16   LDA #$33
29:D214   8  16   STA $000A,X       ; Assign ID $33.
29:D217   8  16   PLA
29:D218   8  16   STA $000B,X       ; Store parameter $1C or $1D.
29:D21B   8  16   STZ $0001,X
29:D21E   8  16   REP #$20
29:D220  16  16   STZ $0002,X       ; Clear the state word.
29:D223  16  16   LDA $05
29:D225  16  16   STA $0005,X       ; Copy integer X and Y only.
29:D228  16  16   LDA $08
29:D22A  16  16   STA $0008,X
29:D22D  16  16   SEP #$20
29:D22F   8  16   JSL $00DAE5       ; Search 15 headers at $0D18 with stride $40.
29:D233   8  16   BEQ $29:D236
29:D235   8  16   RTS               ; Failure leaves the palette child live and X wide.
```

### 29:D236

Second success.

```asm
; Source    M   X   Instruction       Interpretation
29:D236   8  16   STX $14           ; Save the large slot address at +$14.
29:D238   8  16   INC $0000,X
29:D23B   8  16   LDA #$02
29:D23D   8  16   STA $000A,X       ; Set ID two.
29:D240   8  16   LDA #$07
29:D242   8  16   STA $000B,X       ; Variant seven is independent of direction.
29:D245   8  16   STZ $0001,X
29:D248   8  16   REP #$20
29:D24A  16  16   STZ $0002,X       ; Reset both action bytes.
29:D24D  16  16   LDA $05
29:D24F  16  16   STA $0005,X       ; Copy integer coordinates to the large record.
29:D252  16  16   LDA $08
29:D254  16  16   STA $0008,X
29:D257  16  16   SEP #$32          ; Only this return restores byte X and sets Z explicitly.
29:D259   8   8   RTS
```

### 29:D097

The successful and neutral paths use the displayed X width. Either failure instead enters with X16, without changing instruction boundaries.

```asm
; Source    M   X   Instruction       Interpretation
29:D097   8   8   LDX $03           ; Read +$03, also reading +$04 as the high byte on either failure.
29:D099   8   8   REP #$20          ; Only A widens. The previous X width survives.
29:D09B  16   8   LDA $E9FD,X       ; DBR $06 supplies durations 600, 300, 600, 300 only for X=0,2,4,6.
29:D09E  16   8   STA $1A           ; Store the unvalidated word even if the fetch was outside the table.
29:D0A0  16   8   SEP #$20
29:D0A2   8   8   RTL               ; Return with byte A and the path-dependent X width.
```

### 29:D060

The following ordinary dispatch narrows the indices before decrement.

```asm
; Source    M   X   Instruction       Interpretation
29:D060   8   8   SEP #$10          ; Normalize index width.
29:D062   8   8   REP #$20
29:D064  16   8   DEC $1A           ; Word DEC turns a loaded zero into $FFFF.
29:D066  16   8   SEP #$20
29:D068   8   8   BEQ $29:D070      ; Only the post-decrement zero enters the release path.
```

### 00:DD7E

Placement copy in x2-pool-f653-33. The event address points to a type 1 row and X is the allocated short slot.

```asm
; Source    M   X   Instruction       Interpretation
00:DD7E   8  16   LDA ($18),Y
00:DD80   8  16   INY
00:DD81   8  16   STA $0005,X       ; Copy X low into +$05, leaving +$04 untouched.
00:DD84   8  16   LDA ($18),Y
00:DD86   8  16   AND #$1F
00:DD88   8  16   STA $0006,X       ; Set only the masked high integer byte.
00:DD8B   8  16   INC $0000,X       ; Make the slot live.
```

## Sources

- `docs/parity/native-code/x2/x2-actor-pararoid-s38.md`
- `docs/parity/native-code/x2/x2-pool-f653-33.md`
- `docs/parity/native-code/x2/x2-actor-02.md`
- `docs/parity/native-code/x2/x2-service-07d081.md`
- `docs/levels/native-level-animation.md`
- `XSharpShared/Engine/Levels/MagneticFieldControl.cs`
- `XSharp/Engine/Entities/Logical/MagneticField.cs`
- `XSharp/Engine/Entities/Logical/PaletteAnimation.cs`
- `XSharp.Tests/MagneticFieldTests.cs`
- `tools/parity/test_x2_shared_services.py`

## Open questions

- The tests force first-pool and second-pool failure separately at phase transitions. With +$04=1, phase two reads $06:EAFF for 176 visits and phase six reads $06:EB03 for 224. With +$04=6 the read returns zero, so the next DEC wraps to $FFFF. With both allocations successful, the same nonzero fractions still give 300. These are conditional inputs. The slot and its residual fraction under actual pool pressure need capture.
- MagneticField.ApplyPalette can reserve a short palette slot. No matching reservation for the second, large $02/$07 record appears there. MagneticFieldControl.Step always uses configured durations with a minimum of one. Compare both pools and +$04 on exhaustion. An absent second allocation cannot be represented solely by a missing palette animation.
- The saved addresses are raw words. A stale nonzero address can erase the header of a reused record without checking its ID or owner. The regression changes both child identity words before release and observes their survival alongside zeroed headers. The wider effects of stale links are not established in play.
