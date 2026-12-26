# X1 — Intro carrier passenger clamp and armor timing

X1 USA, SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. There are no type 1 placements of ID $2D. Intro row 87, type 2 ID $0E at (6848,384) with parameter zero, can produce carrier enemy $1A. The ship tries to allocate a small $2D on delivery and again on pickup. Passenger enemy $32 keeps the clamp address at +$0C. In ordinary scan order it can sample the previous clamp timer and, on return, shorten the open hold to one tick before the effect pass runs. The clamp itself carries no owner check. The five local offsets govern 84 half-pixel downward steps, opening, a hold up to 60 visits, closure, and 42 one-pixel upward steps. The last step and visibility test occur after the leading occupancy word is cleared. The checked passenger samples descend from 212 through 295. The seven timer matches end at 319. The return offsets match samples 1962, 1966, 1970 and 1974. The passenger rises on 1975 through 2016 and the carrier reports boarding at 2017. Given a closure request at 1958 the clamp itself starts moving one visit later than the passenger, with a predicted final subtraction after release at 2017.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Small record D=$1928 + $20 * i, 0 <= i < 31 | +$00 | 1 | Occupancy. Nonzero passes the ordinary scan. The restricted scan dispatches only if bit 7 is set. | `80:D363`, `80:D388`, `80:D38C`, `82:839A` |
| Small record D=$1928 + $20 * i, 0 <= i < 31 | +$0A | 1 | Pool-local ID doubled for the $80:F3CF directory. | `80:D36B`, `80:D392` |
| Small record D=$1928 + $20 * i, 0 <= i < 31 | +$01 | 1 | Initialization latch. Zero sets up the clamp without a visibility submission. | `83:FA36`, `83:FA3A`, `82:839A` |
| Small record D=$1928 + $20 * i, 0 <= i < 31 | +$02 | 1 | Even byte offset into $83:FA72. The passenger checks four before signaling. Cleanup clears this byte with +$03. | `83:FA69`, `83:FA82`, `83:FA93`, `83:FAA0`, `83:FABB`, `83:D5B0`, `82:839C` |
| Small record D=$1928 + $20 * i, 0 <= i < 31 | +$04 | 3 | X in 1/256 pixels. Creation replaces only the integer word at +$05. The old X fraction survives. | `88:976D`, `82:80B7` |
| Small record D=$1928 + $20 * i, 0 <= i < 31 | +$07 | 3 | Y in 1/256 pixels. Creation copies ship Y minus 32 at +$08. Initialization clears the low fractional byte. | `88:9768`, `83:FA4C`, `82:8260`, `82:8265`, `82:8271`, `82:8279` |
| Small record D=$1928 + $20 * i, 0 <= i < 31 | +$0A | 1 | Dynamic writer of small-pool selector $2D. | `88:975B` |
| Small record D=$1928 + $20 * i, 0 <= i < 31 | +$0E | 1 | Visibility result. The final submission may write $81 again after the release. | `82:839E`, `82:80D6`, `82:80DD` |
| Small record D=$1928 + $20 * i, 0 <= i < 31 | +$0F | 1 | Sequence status. A negative byte is checked before advancing the sequence. | `83:FA89`, `83:FAA9`, `84:8EFD`, `84:8F44` |
| Small record D=$1928 + $20 * i, 0 <= i < 31 | +$10 | 1 | Shared counter. Loaded with 84, 60 and 42 in succession. A linked passenger can replace 60 or its remainder with one. | `83:FA5D`, `83:FA8F`, `83:FA9A`, `83:FAAF`, `83:FAC2`, `83:D5B9` |
| Small record D=$1928 + $20 * i, 0 <= i < 31 | +$11 | 1 | Resource flags copied from $7F8326. | `83:FA42`, `83:FA46` |
| Small record D=$1928 + $20 * i, 0 <= i < 31 | +$12 | 1 | Queue offset four. | `83:FA4A`, `82:80E1` |
| Small record D=$1928 + $20 * i, 0 <= i < 31 | +$13 | 1 | Per-record delay. The passenger tests for one before the clamp pass decrements it. | `84:8EEE`, `84:8F3E`, `83:D0A0`, `83:D5DB` |
| Small record D=$1928 + $20 * i, 0 <= i < 31 | +$14 | 2 | Current local cursor in bank $AF. Selector zero starts at $B796 and two at $B7C7. Ordinary stride three. | `84:8EF8`, `84:8F20`, `84:8F34`, `84:8F38` |
| Small record D=$1928 + $20 * i, 0 <= i < 31 | +$16 | 1 | Family index $29. | `83:FA61`, `84:8F0E` |
| Small record D=$1928 + $20 * i, 0 <= i < 31 | +$18 | 1 | Resource byte from $7F8226. | `83:FA3C`, `83:FA40` |
| Small record D=$1928 + $20 * i, 0 <= i < 31 | +$1A | 2 | Horizontal velocity cleared at initialization. | `83:FA50` |
| Small record D=$1928 + $20 * i, 0 <= i < 31 | +$1C | 2 | Signed upward velocity in units of 1/256 pixel. Subtract $FF80 on descent and $0100 on retraction. | `83:FA55`, `83:FAB3`, `83:FAB7`, `82:8263` |
| Small record D=$1928 + $20 * i, 0 <= i < 31 | +$1E | 2 | Word cleared at initialization and unused by the fixed-step Y helper. | `83:FA57` |
| Event $0E at D=$1D08 + $10 * i, i=0..15 | +$01 | 1 | Trigger phase. Retry later if the camera or free slot is unavailable. | `82:FB2F`, `82:FB4E` |
| Carrier enemy $1A at D=$0E68 + $40 * i, i=0..14 | +$03 | 1 | Even carrier transfer step. Eight and $12 perform the two allocation attempts. | `88:9558`, `88:9633`, `88:9643`, `88:9692`, `88:96AD` |
| Carrier enemy $1A at D=$0E68 + $40 * i, i=0..14 | +$33 | 2 | Initial hold is a word. Later steps use the low byte until the boarding transition reloads both bytes. | `88:9647`, `88:964B`, `88:9656`, `88:966B`, `88:96A4`, `88:96DE` |
| Carrier enemy $1A at D=$0E68 + $40 * i, i=0..14 | +$3B | 2 | Address of the passenger. Cleared at transfer entry and assigned only on successful reservation. | `88:946B`, `88:946D`, `88:9781`, `88:96B4`, `88:96C5` |
| Passenger enemy $32 in the same enemy pool | +$02 | 1 | Passenger phase selector. Return synchronization uses byte offset $20. | `83:CFB4`, `83:86F1`, `83:D592` |
| Passenger enemy $32 in the same enemy pool | +$03 | 1 | Substep. In phase $20, offsets zero, two and four select the three entries. | `83:D5A1`, `83:D5BE`, `83:D5C9`, `83:86F3` |
| Passenger enemy $32 in the same enemy pool | +$0C | 2 | DB-relative address of the clamp. Delivery and pickup both copy it from $0000. | `88:9795`, `88:96B9`, `83:D09E`, `83:D5AE`, `83:D5D9` |
| Passenger enemy $32 in the same enemy pool | +$10 | 1 | Passenger handshake byte. The carrier observes bit 6 then bit 1. Distinct from the clamp countdown. | `83:CF95`, `88:967C`, `88:96C7`, `83:D630` |
| Passenger enemy $32 in the same enemy pool | +$34 | 1 | Countdown on descent or ascent. Becomes a byte index for signed alignment samples. | `83:D080`, `83:D082`, `83:D0AE`, `83:D0CE`, `83:D5E9`, `83:D609`, `83:D62A` |
| Passenger enemy $32 in the same enemy pool | +$35 | 1 | Remaining correction samples. Seven on delivery and four on boarding. | `83:D09A`, `83:D0D0`, `83:D5D5`, `83:D60B` |
| Low WRAM | $0000 | 2 | Transient clamp address. Reused for sign extension during passenger alignment. | `88:975E`, `88:9792`, `88:96B6`, `83:D0AB`, `83:D5F6` |
| Low WRAM | $00EA | 1 | Queue count with a capacity of 32 two-byte addresses at $09E0. | `82:8135`, `82:8141`, `82:8146` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F429` | `2C F5` | `80` | `80:F52C` | `80:D36F` | Word at byte offset $5A. Small ID $2D, passenger clamp. |
| `80:F429` | `2C F5` | `80` | `80:F52C` | `80:D396` | Word at byte offset $5A. Small ID $2D, passenger clamp. |
| `80:F5CC` | `3C F6` | `80` | `80:F63C` | `80:D3C1` | Word at byte offset $1C. Intro event $0E. |
| `80:F5CC` | `3C F6` | `80` | `80:F63C` | `80:D3E2` | Word at byte offset $1C. Intro event $0E. |
| `80:F927` | `49 FA` | `80` | `80:FA49` | `80:D55A` | Word at byte offset $34. Carrier enemy $1A. |
| `80:F957` | `C1 FA` | `80` | `80:FAC1` | `80:D55A` | Word at byte offset $64. Passenger enemy $32. |
| `80:F7ED` | `D5 F8` | `80` | `80:F8D5` | `80:D4FD` | Word at byte offset $5A. Unrelated projectile $2D. |
| `83:FA72` | `7C FA` | `83` | `83:FA7C` | `83:FA6B` | Word at byte offset $00. Descend. |
| `83:FA74` | `89 FA` | `83` | `83:FA89` | `83:FA6B` | Word at byte offset $02. Open. |
| `83:FA76` | `9A FA` | `83` | `83:FA9A` | `83:FA6B` | Word at byte offset $04. Hold. |
| `83:FA78` | `A9 FA` | `83` | `83:FAA9` | `83:FA6B` | Word at byte offset $06. Close. |
| `83:FA7A` | `C2 FA` | `83` | `83:FAC2` | `83:FA6B` | Word at byte offset $08. Retract. |
| `82:80EE` | `35 81` | `82` | `82:8135` | `82:80E7` | Word at byte offset $04. Queue the current slot. |
| `88:93A9` | `AF 93` | `88` | `88:93AF` | `88:93A6` | Word at byte offset $00. Startup. |
| `88:93AB` | `39 94` | `88` | `88:9439` | `88:93A6` | Word at byte offset $02. Flight. |
| `88:93B8` | `15 94` | `88` | `88:9415` | `88:93B1` | Word at byte offset $04. Last startup gate. |
| `88:94A3` | `58 95` | `88` | `88:9558` | `88:9454` | Word at byte offset $0A. Passenger sequence. |
| `88:9578` | `14 96` | `88` | `88:9614` | `88:955A` | Word at byte offset $06. Approach. |
| `88:957A` | `3C 96` | `88` | `88:963C` | `88:955A` | Word at byte offset $08. Deliver. |
| `88:957C` | `54 96` | `88` | `88:9654` | `88:955A` | Word at byte offset $0A. Wait 232. |
| `88:957E` | `6B 96` | `88` | `88:966B` | `88:955A` | Word at byte offset $0C. Ascend. |
| `88:9580` | `78 96` | `88` | `88:9678` | `88:955A` | Word at byte offset $0E. Wait on passenger. |
| `88:9582` | `8C 96` | `88` | `88:968C` | `88:955A` | Word at byte offset $10. Hold. |
| `88:9584` | `A7 96` | `88` | `88:96A7` | `88:955A` | Word at byte offset $12. Descend and allocate again. |
| `88:9586` | `C3 96` | `88` | `88:96C3` | `88:955A` | Word at byte offset $14. Wait for boarding. |
| `83:CF75` | `7B CF` | `83` | `83:CF7B` | `83:CF72` | Word at byte offset $00. Initialize. |
| `83:CF77` | `AC CF` | `83` | `83:CFAC` | `83:CF72` | Word at byte offset $02. Passenger controller. |
| `83:D03C` | `64 D0` | `83` | `83:D064` | `83:CFB6` | Word at byte offset $00. Descend. |
| `83:D03E` | `90 D0` | `83` | `83:D090` | `83:CFB6` | Word at byte offset $02. Opening corrections. |
| `83:D05A` | `65 D5` | `83` | `83:D565` | `83:CFB6` | Word at byte offset $1E. Rise to Y 310. |
| `83:D05C` | `9E D5` | `83` | `83:D59E` | `83:CFB6` | Word at byte offset $20. Request closure. |
| `83:D05E` | `15 D6` | `83` | `83:D615` | `83:CFB6` | Word at byte offset $22. Ascend. |
| `83:D5A6` | `AC D5` | `83` | `83:D5AC` | `83:D5A3` | Word at byte offset $00. Wait for open hold. |
| `83:D5A8` | `C7 D5` | `83` | `83:D5C7` | `83:D5A3` | Word at byte offset $02. Begin return correction. |
| `83:D5AA` | `D7 D5` | `83` | `83:D5D7` | `83:D5A3` | Word at byte offset $04. Consume return correction. |
| `AF:A07B` | `90 B7 AF` | encoded | `AF:B790` | `84:8F1C` | Family $29 at stride three. The word load combines with the byte at $84:8F24. Selector offsets at the destination are relative. |
| `80:F52D` | `36 FA 83` | encoded | `83:FA36` | `80:F52C` | Small-pool bridge to the clamp. |
| `80:F63D` | `2F FB 82` | encoded | `82:FB2F` | `80:F63C` | Event bridge. |
| `80:FA4A` | `A4 93 88` | encoded | `88:93A4` | `80:FA49` | Carrier bridge. |
| `80:FAC2` | `70 CF 83` | encoded | `83:CF70` | `80:FAC1` | Passenger bridge. |
| `80:F8D6` | `3C 83 88` | encoded | `88:833C` | `80:F8D5` | Separate projectile bridge. |
| `80:D272` | `00 D5` | `80` | `80:D500` | `80:D271` | Ordinary enemy scan. |
| `80:D29E` | `5B D3` | `80` | `80:D35B` | `80:D29D` | Ordinary small scan. |
| `80:D2AB` | `B1 D3` | `80` | `80:D3B1` | `80:D2AA` | Ordinary event scan. |
| `80:D50D` | `46 D5` | `80` | `80:D546` | `80:D50C` | Enter the enemy dispatcher. |
| `82:FB5C` | `21 83 82` | encoded | `82:8321` | `82:FB5B` | Request an enemy record. |
| `82:FB6A` | `98 83 82` | encoded | `82:8398` | `82:FB69` | Release the successful event. |
| `83:FA66` | `07 8F 84` | encoded | `84:8F07` | `83:FA65` | Start selector zero. |
| `83:FA6F` | `B4 80 82` | encoded | `82:80B4` | `83:FA6E` | Submit after every state call. |
| `83:FA85` | `5D 82 82` | encoded | `82:825D` | `83:FA84` | Half-step motion. |
| `83:FA96` | `EA 8E 84` | encoded | `84:8EEA` | `83:FA95` | Opening delay. |
| `83:FAA5` | `07 8F 84` | encoded | `84:8F07` | `83:FAA4` | Set closure selector. |
| `83:FABE` | `EA 8E 84` | encoded | `84:8EEA` | `83:FABD` | Closure delay. |
| `83:FAC7` | `98 83 82` | encoded | `82:8398` | `83:FAC6` | Release the clamp. |
| `83:FACB` | `5D 82 82` | encoded | `82:825D` | `83:FACA` | Retraction motion. |
| `88:964E` | `50 97` | `88` | `88:9750` | `88:964D` | First clamp attempt. |
| `88:9651` | `73 97` | `88` | `88:9773` | `88:9650` | Passenger attempt. |
| `88:96B0` | `50 97` | `88` | `88:9750` | `88:96AF` | Return clamp attempt. |
| `88:96BF` | `5D 82 82` | encoded | `82:825D` | `88:96BE` | Apply final descent after the attempt. |
| `88:9751` | `D3 82 82` | encoded | `82:82D3` | `88:9750` | Request a small record. |
| `88:9774` | `21 83 82` | encoded | `82:8321` | `88:9773` | Request an enemy record. |
| `88:C86F` | `58 83 82` | encoded | `82:8358` | `88:C86E` | Distinct projectile allocation. |
| `83:CF7C` | `7D 82 82` | encoded | `82:827D` | `83:CF7B` | Common enemy initialization. |
| `83:D089` | `F1 86` | `83` | `83:86F1` | `83:D088` | Enter opening correction. |
| `83:D08C` | `5D 82 82` | encoded | `82:825D` | `83:D08B` | Apply passenger descent. |
| `83:D0D7` | `F1 86` | `83` | `83:86F1` | `83:D0D6` | Finish seven samples. |
| `83:D595` | `F1 86` | `83` | `83:86F1` | `83:D594` | Enter passenger offset $20. |
| `83:D59F` | `0D D8` | `83` | `83:D80D` | `83:D59E` | Periodic emission before synchronization. |
| `83:D5CE` | `07 8F 84` | encoded | `84:8F07` | `83:D5CD` | Set passenger sequence. |
| `83:D612` | `F1 86` | `83` | `83:86F1` | `83:D611` | Enter passenger offset $22. |
| `83:D637` | `5D 82 82` | encoded | `82:825D` | `83:D636` | Apply ascent. |
| `83:D815` | `D3 82 82` | encoded | `82:82D3` | `83:D814` | Try the same small pool. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:801B

Establish the normal data-bank convention.

```asm
; Source    M   X   Instruction       Interpretation
80:801B   8   8   LDA #$86
80:801D   8   8   PHA
80:801E   8   8   PLB               ; PLB consumes the pushed byte $86. Low addresses use the WRAM mirror.
```

### 80:D35B

Normal scan of 31 small records.

```asm
; Source    M   X   Instruction       Interpretation
80:D35B   8   8   REP #$20          ; The following path uses 16-bit A and 8-bit indexes.
```

### 80:D35D

Normal scan of 31 small records.

```asm
; Source    M   X   Instruction       Interpretation
80:D35D  16   8   LDA #$1928        ; Select the base $1928.
80:D360  16   8   TCD               ; Bind the candidate as direct page.
80:D361  16   8   SEP #$30          ; Force byte A and indexes before each visit.
```

### 80:D363

Normal scan of 31 small records.

```asm
; Source    M   X   Instruction       Interpretation
80:D363   8   8   LDA $00
80:D365   8   8   BEQ $80:D372      ; Skip a zero leading byte.
80:D367   8   8   LDA #$80
80:D369   8   8   TRB $0E           ; Clear bit 7 of +$0E before running the handler.
80:D36B   8   8   LDA $0A
80:D36D   8   8   ASL A             ; Double the local ID to a byte offset.
80:D36E   8   8   TAX
80:D36F   8   8   JSR ($F3CF,X)     ; The indirect call reads a word in program bank $80.
80:D372   8   8   REP #$21          ; Widen A and clear carry independent of the handler return widths.
```

### 80:D374

Normal scan of 31 small records.

```asm
; Source    M   X   Instruction       Interpretation
80:D374  16   8   TDC
80:D375  16   8   ADC #$0020        ; Step by $20 bytes.
80:D378  16   8   CMP #$1D08
80:D37B  16   8   BCC $80:D360      ; Stop before $1D08.
80:D37D  16   8   SEP #$30
```

### 80:D37F

Normal scan of 31 small records.

```asm
; Source    M   X   Instruction       Interpretation
80:D37F   8   8   RTS               ; Return to the local caller.
```

### 80:D380

Restricted scan of the same bank.

```asm
; Source    M   X   Instruction       Interpretation
80:D380   8   8   REP #$20          ; The following path uses 16-bit A and 8-bit indexes.
```

### 80:D382

Restricted scan of the same bank.

```asm
; Source    M   X   Instruction       Interpretation
80:D382  16   8   LDA #$1928        ; Use the same initial record.
80:D385  16   8   TCD
80:D386  16   8   SEP #$30          ; Reestablish byte widths.
```

### 80:D388

Restricted scan of the same bank.

```asm
; Source    M   X   Instruction       Interpretation
80:D388   8   8   LDA $00
80:D38A   8   8   BEQ $80:D3A3      ; Zero skips the record.
80:D38C   8   8   BPL $80:D39B      ; A positive activity byte bypasses the handler.
80:D38E   8   8   LDA #$80
80:D390   8   8   TRB $0E           ; For negative activity clear bit 7 of +$0E.
80:D392   8   8   LDA $0A
80:D394   8   8   ASL A             ; Double the one-byte selector.
80:D395   8   8   TAX
80:D396   8   8   JSR ($F3CF,X)     ; Use the same bank $80 table as the normal pass.
80:D399   8   8   BRA $80:D3A3
```

### 80:D39B

Restricted scan of the same bank.

```asm
; Source    M   X   Instruction       Interpretation
80:D39B   8   8   LDA $0E
80:D39D   8   8   BPL $80:D3A3      ; A positive record gets only a visibility call if its +$0E has bit 7 set.
80:D39F   8   8   JSL $8280B4
80:D3A3   8   8   REP #$21
```

### 80:D3A5

Restricted scan of the same bank.

```asm
; Source    M   X   Instruction       Interpretation
80:D3A5  16   8   TDC
80:D3A6  16   8   ADC #$0020
80:D3A9  16   8   CMP #$1D08        ; Same exclusive upper bound.
80:D3AC  16   8   BCC $80:D385
80:D3AE  16   8   SEP #$30
```

### 80:D3B0

Restricted scan of the same bank.

```asm
; Source    M   X   Instruction       Interpretation
80:D3B0   8   8   RTS               ; Return to the local caller.
```

### 82:82D3

Reserve the first zero leading word in the small pool.

```asm
; Source    M   X   Instruction       Interpretation
82:82D3   8   8   REP #$30          ; The following path uses 16-bit A and 16-bit indexes.
```

### 82:82D5

Reserve the first zero leading word in the small pool.

```asm
; Source    M   X   Instruction       Interpretation
82:82D5  16  16   LDX #$1928        ; Start at $1928.
82:82D8  16  16   LDA $0000,X
82:82DB  16  16   BEQ $82:833B      ; A zero word selects the shared success return.
82:82DD  16  16   TXA
82:82DE  16  16   CLC
82:82DF  16  16   ADC #$0020        ; Add 32.
82:82E2  16  16   TAX
82:82E3  16  16   CPX #$1D08
82:82E6  16  16   BCC $82:82D8      ; Reject an address at or above $1D08.
82:82E8  16  16   SEP #$20
```

### 82:82EA

Reserve the first zero leading word in the small pool.

```asm
; Source    M   X   Instruction       Interpretation
82:82EA   8  16   LDA #$01          ; Return A=1 and Z clear with word X on failure.
82:82EC   8  16   RTL
```

### 82:833B

Signal an available slot.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Set M and Z. X still holds the 16-bit slot address. The caller is responsible for claiming it.
```

### 82:833D

Signal an available slot.

```asm
; Source    M   X   Instruction       Interpretation
82:833D   8  16   RTL               ; Return to the long-call site.
```

### 82:8398

Release an unlinked small record.

```asm
; Source    M   X   Instruction       Interpretation
82:8398   8   8   REP #$20          ; The following path uses 16-bit A and 8-bit indexes.
```

### 82:839A

Release an unlinked small record.

```asm
; Source    M   X   Instruction       Interpretation
82:839A  16   8   STZ $00           ; Clear the leading word including phase. The event path retains X16 while the clamp path has X8.
82:839C  16   8   STZ $02           ; Reset +$02 and +$03.
82:839E  16   8   STZ $0E           ; Clear activity and animation flags. The other fields are not wiped.
82:83A0  16   8   SEP #$20          ; Return with byte A.
```

### 82:83A2

Release an unlinked small record.

```asm
; Source    M   X   Instruction       Interpretation
82:83A2   8   8   RTL               ; Return to the long-call site.
```

### 80:D267

Select the enemy pass before the small pool.

```asm
; Source    M   X   Instruction       Interpretation
80:D267   8   8   LDX $1F15         ; Flag $1F15 controls the enemy scan.
80:D26A   8   8   BEQ $80:D271
80:D26C   8   8   JSR $D51D
80:D26F   8   8   BRA $80:D274
```

### 80:D271

Select the enemy pass before the small pool.

```asm
; Source    M   X   Instruction       Interpretation
80:D271   8   8   JSR $D500         ; Ordinary enemy scan visits the carrier and passenger when active.
```

### 80:D293

Small records precede event records at the end of this pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D293   8   8   LDX $1F17         ; A separate flag controls the small pool.
80:D296   8   8   BEQ $80:D29D
80:D298   8   8   JSR $D380
80:D29B   8   8   BRA $80:D2A0
```

### 80:D29D

Small records precede event records at the end of this pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D29D   8   8   JSR $D35B         ; Normal path sees earlier enemy writes in the same pass.
80:D2A0   8   8   LDX $1F18         ; Select a separate event scan.
80:D2A3   8   8   BEQ $80:D2AA
80:D2A5   8   8   JSR $D3D2
80:D2A8   8   8   BRA $80:D2AD
```

### 80:D2AA

Small records precede event records at the end of this pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D2AA   8   8   JSR $D3B1         ; An event can create a carrier after its normal scan has completed.
```

### 80:F52C

Small pool ID $2D bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F52C   8   8   JSL $83FA36       ; Use the full 24-bit target and preserve the current D.
80:F530   8   8   RTS               ; Return to the selected bank $80 scan.
```

### 83:FA36

Initialize the clamp once, then dispatch by even byte offset.

```asm
; Source    M   X   Instruction       Interpretation
83:FA36   8   8   LDA $01
83:FA38   8   8   BNE $83:FA69      ; Any nonzero phase skips initialization.
83:FA3A   8   8   INC $01           ; Claim the initialized phase. The allocator must supply clean +$02.
83:FA3C   8   8   LDA $7F8226       ; Sample two resource arrays by long address at fixed index $26.
83:FA40   8   8   STA $18
83:FA42   8   8   LDA $7F8326
83:FA46   8   8   STA $11
83:FA48   8   8   LDA #$04
83:FA4A   8   8   STA $12           ; Queue selector four.
83:FA4C   8   8   STZ $07           ; Clear only the Y fraction. X retains the old slot fraction.
83:FA4E   8   8   REP #$20
```

### 83:FA50

Initialize the clamp once, then dispatch by even byte offset.

```asm
; Source    M   X   Instruction       Interpretation
83:FA50  16   8   STZ $1A           ; Zero horizontal motion.
83:FA52  16   8   LDA #$FF80
83:FA55  16   8   STA $1C           ; Subtract signed $FF80 for half-pixel descent.
83:FA57  16   8   STZ $1E           ; Zero the next word. Neither acceleration nor horizontal integration runs in this body.
83:FA59  16   8   SEP #$20
```

### 83:FA5B

Initialize the clamp once, then dispatch by even byte offset.

```asm
; Source    M   X   Instruction       Interpretation
83:FA5B   8   8   LDA #$54
83:FA5D   8   8   STA $10           ; Load 84 for the next update.
83:FA5F   8   8   LDA #$29
83:FA61   8   8   STA $16           ; Sequence family $29.
83:FA63   8   8   LDA #$00
83:FA65   8   8   JML $848F07       ; Tail-enter selector zero without stepping the countdown or submitting visibility.
```

### 83:FA69

Initialize the clamp once, then dispatch by even byte offset.

```asm
; Source    M   X   Instruction       Interpretation
83:FA69   8   8   LDX $02           ; Read an unscaled byte offset, with no bounds check.
83:FA6B   8   8   JSR ($FA72,X)     ; The word table immediately follows the tail transfer.
83:FA6E   8   8   JML $8280B4       ; All five state handlers return here, including the final release.
```

### 83:FA7C

Offset zero extends the clamp.

```asm
; Source    M   X   Instruction       Interpretation
83:FA7C   8   8   DEC $10           ; Predecrement 84 times.
83:FA7E   8   8   BNE $83:FA84
83:FA80   8   8   LDA #$02
83:FA82   8   8   STA $02           ; Switch to opening on the same visit as the last half step.
83:FA84   8   8   JSL $82825D       ; The total descent is 42 pixels. Animation delay is still untouched.
83:FA88   8   8   RTS
```

### 83:FA89

Offset two watches the opening sequence.

```asm
; Source    M   X   Instruction       Interpretation
83:FA89   8   8   LDA $0F
83:FA8B   8   8   BPL $83:FA95      ; Test old bit 7 before stepping the sequence.
83:FA8D   8   8   LDA #$3C
83:FA8F   8   8   STA $10           ; Start a 60-visit hold when bit 7 is already set.
83:FA91   8   8   LDA #$04
83:FA93   8   8   STA $02           ; The hold countdown begins next visit. The 26 delay ticks plus one precheck yield 27 visits here.
83:FA95   8   8   JSL $848EEA       ; Advance even on the transition visit.
83:FA99   8   8   RTS
```

### 83:FA9A

Offset four holds open.

```asm
; Source    M   X   Instruction       Interpretation
83:FA9A   8   8   DEC $10           ; A passenger store of 1 expires here on the next small-record pass.
83:FA9C   8   8   BNE $83:FAA8      ; The hold freezes sequence progression until zero.
83:FA9E   8   8   LDA #$06
83:FAA0   8   8   STA $02           ; Enter offset six.
83:FAA2   8   8   LDA #$02
83:FAA4   8   8   JSL $848F07       ; Initialize selector two, without a step on this visit.
83:FAA8   8   8   RTS
```

### 83:FAA9

Offset six watches closure.

```asm
; Source    M   X   Instruction       Interpretation
83:FAA9   8   8   LDA $0F
83:FAAB   8   8   BPL $83:FABD      ; Test the previous status first.
83:FAAD   8   8   LDA #$2A
83:FAAF   8   8   STA $10           ; Load 42.
83:FAB1   8   8   LDA #$00
83:FAB3   8   8   STA $1C
83:FAB5   8   8   LDA #$01
83:FAB7   8   8   STA $1D           ; The two byte writes form +$0100 for upward motion.
83:FAB9   8   8   LDA #$08
83:FABB   8   8   STA $02           ; Select offset eight without integrating yet.
83:FABD   8   8   JSL $848EEA       ; The last closure visit still advances the delay. Four delays of four plus the terminal check yield 17 visits here.
83:FAC1   8   8   RTS
```

### 83:FAC2

Offset eight retracts, including its release tick.

```asm
; Source    M   X   Instruction       Interpretation
83:FAC2   8   8   DEC $10           ; Predecrement the remaining 42 steps.
83:FAC4   8   8   BNE $83:FACA
83:FAC6   8   8   JSL $828398       ; Zero occupancy, phase, substate and visibility words only on expiry.
83:FACA   8   8   JSL $82825D       ; The final subtraction still executes with retained +$1C. The local RTS reaches $83:FA6E.
83:FACE   8   8   RTS
```

### 82:825D

Subtract the signed velocity from a 24-bit fixed-point Y.

```asm
; Source    M   X   Instruction       Interpretation
82:825D   8   8   PHP               ; Preserve the caller widths.
82:825E   8   8   REP #$20
```

### 82:8260

Subtract the signed velocity from a 24-bit fixed-point Y.

```asm
; Source    M   X   Instruction       Interpretation
82:8260  16   8   LDA $07
82:8262  16   8   SEC
82:8263  16   8   SBC $1C           ; Subtract from fraction and low pixel byte.
82:8265  16   8   STA $07
82:8267  16   8   SEP #$20
```

### 82:8269

Subtract the signed velocity from a 24-bit fixed-point Y.

```asm
; Source    M   X   Instruction       Interpretation
82:8269   8   8   BIT $1D           ; BIT preserves the borrow and selects sign extension.
82:826B   8   8   BMI $82:8275
82:826D   8   8   LDA $09
82:826F   8   8   SBC #$00          ; Apply zero extension and borrow to the high pixel byte.
82:8271   8   8   STA $09
82:8273   8   8   PLP
```

### 82:8274

Subtract the signed velocity from a 24-bit fixed-point Y.

```asm
; Source    M   X   Instruction       Interpretation
82:8274   8   8   RTL               ; Return to the long-call site.
```

### 82:8275

Subtract the signed velocity from a 24-bit fixed-point Y.

```asm
; Source    M   X   Instruction       Interpretation
82:8275   8   8   LDA $09
82:8277   8   8   SBC #$FF          ; Apply $FF extension and borrow for negative velocity.
82:8279   8   8   STA $09
82:827B   8   8   PLP               ; Restore the same caller widths.
```

### 82:827C

Subtract the signed velocity from a 24-bit fixed-point Y.

```asm
; Source    M   X   Instruction       Interpretation
82:827C   8   8   RTL               ; Return to the long-call site.
```

### 82:80B4

Visibility and queue selection do not recheck occupancy.

```asm
; Source    M   X   Instruction       Interpretation
82:80B4   8   8   REP #$20          ; The following path uses 16-bit A and 8-bit indexes.
```

### 82:80B6

Visibility and queue selection do not recheck occupancy.

```asm
; Source    M   X   Instruction       Interpretation
82:80B6  16   8   SEC
82:80B7  16   8   LDA $05
82:80B9  16   8   SBC $1E4D
82:80BC  16   8   CLC
82:80BD  16   8   ADC #$0020
82:80C0  16   8   CMP #$0140        ; Reject unsigned X minus camera plus 32 at or above 320.
82:80C3  16   8   BCS $82:80D4
82:80C5  16   8   SEC
82:80C6  16   8   LDA $08
82:80C8  16   8   SBC $1E50
82:80CB  16   8   CLC
82:80CC  16   8   ADC #$0010
82:80CF  16   8   CMP #$0100        ; Accept unsigned Y minus camera plus 16 below 256.
82:80D2  16   8   BCC $82:80D9
82:80D4  16   8   SEP #$20
```

### 82:80D6

Visibility and queue selection do not recheck occupancy.

```asm
; Source    M   X   Instruction       Interpretation
82:80D6   8   8   STZ $0E           ; Off-camera clears the visibility byte without releasing the record.
82:80D8   8   8   RTL
```

### 82:80D9

Visibility and queue selection do not recheck occupancy.

```asm
; Source    M   X   Instruction       Interpretation
82:80D9  16   8   SEP #$20          ; The following path uses 8-bit A and 8-bit indexes.
```

### 82:80DB

Visibility and queue selection do not recheck occupancy.

```asm
; Source    M   X   Instruction       Interpretation
82:80DB   8   8   LDA #$81
82:80DD   8   8   STA $0E           ; Record an in-range result even when called after release.
82:80DF   8   8   SEP #$30
82:80E1   8   8   LDX $12           ; The clamp loads four.
82:80E3   8   8   BPL $82:80E7
82:80E5   8   8   LDX #$0A
82:80E7   8   8   JMP ($80EA,X)     ; Read the corresponding bank $82 dispatch word.
```

### 82:8135

Append a direct page to queue four if there is capacity.

```asm
; Source    M   X   Instruction       Interpretation
82:8135   8   8   LDA $00EA
82:8138   8   8   CMP #$20          ; A count of 32 or more bypasses the append.
82:813A   8   8   BCS $82:8149
82:813C   8   8   ASL A             ; Double the count for a two-byte address.
82:813D   8   8   TAX
82:813E   8   8   REP #$20
```

### 82:8140

Append a direct page to queue four if there is capacity.

```asm
; Source    M   X   Instruction       Interpretation
82:8140  16   8   TDC
82:8141  16   8   STA $09E0,X       ; Store D itself, without copying coordinates.
82:8144  16   8   SEP #$20
```

### 82:8146

Append a direct page to queue four if there is capacity.

```asm
; Source    M   X   Instruction       Interpretation
82:8146   8   8   INC $00EA         ; Increment the byte count.
82:8149   8   8   RTL
```

### 84:8EEA

Advance a delay before selecting the next three-byte record.

```asm
; Source    M   X   Instruction       Interpretation
84:8EEA   8   8   PHP
84:8EEB   8   8   PHB
84:8EEC   8   8   SEP #$30
84:8EEE   8   8   DEC $13           ; Decrement the current record delay.
84:8EF0   8   8   BNE $84:8F4F      ; Skip all pointer changes when nonzero.
84:8EF2   8   8   LDA #$AF
84:8EF4   8   8   PHA
84:8EF5   8   8   PLB               ; Use bank $AF on expiry.
84:8EF6   8   8   REP #$21
```

### 84:8EF8

Advance a delay before selecting the next three-byte record.

```asm
; Source    M   X   Instruction       Interpretation
84:8EF8  16   8   LDA $14
84:8EFA  16   8   ADC #$0003        ; Advance the local pointer by three.
84:8EFD  16   8   LDY $0F
84:8EFF  16   8   BPL $84:8F38      ; Test the old status sign.
84:8F01  16   8   STA $14
84:8F03  16   8   ADC ($14)         ; A terminal record uses the signed displacement after it.
84:8F05  16   8   BRA $84:8F38      ; Join the loader with word A and byte indexes.
```

### 84:8F07

Resolve a family and a relative sequence selector.

```asm
; Source    M   X   Instruction       Interpretation
84:8F07   8   8   PHP
84:8F08   8   8   PHB
84:8F09   8   8   REP #$30          ; The following path uses 16-bit A and 16-bit indexes.
```

### 84:8F0B

Resolve a family and a relative sequence selector.

```asm
; Source    M   X   Instruction       Interpretation
84:8F0B  16  16   STA $000E         ; Temporarily save the caller selector.
84:8F0E  16  16   LDA $16
84:8F10  16  16   AND #$00FF        ; Keep the low byte of the family.
84:8F13  16  16   STA $000C
84:8F16  16  16   ASL A
84:8F17  16  16   CLC
84:8F18  16  16   ADC $000C         ; Add the original to its double for a three-byte stride.
84:8F1B  16  16   TAX
84:8F1C  16  16   LDA $AFA000,X     ; Family $29 uses directory address $AF:A07B.
84:8F20  16  16   STA $14
84:8F22  16  16   SEP #$20
```

### 84:8F24

Resolve a family and a relative sequence selector.

```asm
; Source    M   X   Instruction       Interpretation
84:8F24   8  16   LDA $AFA002,X     ; Read the bank from the third byte.
84:8F28   8  16   PHA
84:8F29   8  16   PLB               ; Install this bank only for the local reads.
84:8F2A   8  16   REP #$20
```

### 84:8F2C

Resolve a family and a relative sequence selector.

```asm
; Source    M   X   Instruction       Interpretation
84:8F2C  16  16   LDA $000E
84:8F2F  16  16   AND #$00FF
84:8F32  16  16   ASL A             ; Double selector zero or two.
84:8F33  16  16   TAY
84:8F34  16  16   LDA ($14),Y       ; Read the relative word at $AF:B790 or $AF:B794.
84:8F36  16  16   ADC $14           ; Add the family base to get $AF:B796 or $AF:B7C7.
```

### 84:8F38

Install a cursor and expose delay and status to the two controllers.

```asm
; Source    M   X   Instruction       Interpretation
84:8F38  16  16   STA $14           ; Both paths enter with word A. X is wide on direct selection and narrow on advancement. Neither path reads an index until SEP.
84:8F3A  16  16   SEP #$30
```

### 84:8F3C

Install a cursor and expose delay and status to the two controllers.

```asm
; Source    M   X   Instruction       Interpretation
84:8F3C   8   8   LDA ($14)
84:8F3E   8   8   STA $13           ; Store delay for the passenger and clamp.
84:8F40   8   8   LDY #$01
84:8F42   8   8   LDA ($14),Y
84:8F44   8   8   STA $0F           ; The clamp checks bit 7 on a later visit.
84:8F46   8   8   INY
84:8F47   8   8   LDA ($14),Y
84:8F49   8   8   STA $17
84:8F4B   8   8   LDA #$80
84:8F4D   8   8   TSB $17           ; Set bit 7 of a different field.
84:8F4F   8   8   PLB               ; Restore the caller data bank.
84:8F50   8   8   PLP               ; Restore caller status.
```

### 84:8F51

Install a cursor and expose delay and status to the two controllers.

```asm
; Source    M   X   Instruction       Interpretation
84:8F51   8   8   RTL               ; Return to the long-call site.
```

### 80:D3B1

Sixteen event records of 16 bytes each.

```asm
; Source    M   X   Instruction       Interpretation
80:D3B1   8   8   REP #$20          ; The following path uses 16-bit A and 8-bit indexes.
```

### 80:D3B3

Sixteen event records of 16 bytes each.

```asm
; Source    M   X   Instruction       Interpretation
80:D3B3  16   8   LDA #$1D08        ; Start at $1D08.
80:D3B6  16   8   TCD
80:D3B7  16   8   SEP #$30
```

### 80:D3B9

Sixteen event records of 16 bytes each.

```asm
; Source    M   X   Instruction       Interpretation
80:D3B9   8   8   LDA $00
80:D3BB   8   8   BEQ $80:D3C4
80:D3BD   8   8   LDA $0A
80:D3BF   8   8   ASL A
80:D3C0   8   8   TAX
80:D3C1   8   8   JSR ($F5B0,X)     ; Event ID $0E selects byte offset $1C.
80:D3C4   8   8   REP #$21
```

### 80:D3C6

Sixteen event records of 16 bytes each.

```asm
; Source    M   X   Instruction       Interpretation
80:D3C6  16   8   TDC
80:D3C7  16   8   ADC #$0010
80:D3CA  16   8   CMP #$1E08        ; Stop before $1E08.
80:D3CD  16   8   BCC $80:D3B6
80:D3CF  16   8   SEP #$30
```

### 80:D3D1

Sixteen event records of 16 bytes each.

```asm
; Source    M   X   Instruction       Interpretation
80:D3D1   8   8   RTS               ; Return to the local caller.
```

### 80:D3D2

Sixteen event records of 16 bytes each.

```asm
; Source    M   X   Instruction       Interpretation
80:D3D2   8   8   REP #$20          ; The following path uses 16-bit A and 8-bit indexes.
```

### 80:D3D4

Sixteen event records of 16 bytes each.

```asm
; Source    M   X   Instruction       Interpretation
80:D3D4  16   8   LDA #$1D08
80:D3D7  16   8   TCD
80:D3D8  16   8   SEP #$30          ; The following path uses 8-bit A and 8-bit indexes.
```

### 80:D3DA

Sixteen event records of 16 bytes each.

```asm
; Source    M   X   Instruction       Interpretation
80:D3DA   8   8   LDA $00
80:D3DC   8   8   BPL $80:D3E5      ; Restricted mode skips positive and zero records.
80:D3DE   8   8   LDA $0A
80:D3E0   8   8   ASL A
80:D3E1   8   8   TAX
80:D3E2   8   8   JSR ($F5B0,X)     ; Both variants read the program-bank word.
80:D3E5   8   8   REP #$21
```

### 80:D3E7

Sixteen event records of 16 bytes each.

```asm
; Source    M   X   Instruction       Interpretation
80:D3E7  16   8   TDC
80:D3E8  16   8   ADC #$0010
80:D3EB  16   8   CMP #$1E08
80:D3EE  16   8   BCC $80:D3D7
80:D3F0  16   8   SEP #$30          ; The following path uses 8-bit A and 8-bit indexes.
```

### 80:D3F2

Sixteen event records of 16 bytes each.

```asm
; Source    M   X   Instruction       Interpretation
80:D3F2   8   8   RTS               ; Return to the local caller.
```

### 80:F63C

Bridge from the Intro event.

```asm
; Source    M   X   Instruction       Interpretation
80:F63C   8   8   JSL $82FB2F       ; Event ID $0E supplies a possible carrier source.
80:F640   8   8   RTS
```

### 82:FB2F

Arm the camera trigger, then try to reserve the carrier.

```asm
; Source    M   X   Instruction       Interpretation
82:FB2F   8   8   LDX $01
82:FB31   8   8   BNE $82:FB51      ; On later visits test the camera.
82:FB33   8   8   REP #$20
```

### 82:FB35

Arm the camera trigger, then try to reserve the carrier.

```asm
; Source    M   X   Instruction       Interpretation
82:FB35  16   8   LDA $0BAD
82:FB38  16   8   CMP #$1B60        ; Wait for unsigned player X of at least $1B60.
82:FB3B  16   8   BCC $82:FB50
82:FB3D  16   8   LDA #$1B40
82:FB40  16   8   STA $1E5E         ; Set the requested camera bounds.
82:FB43  16   8   LDA #$1D00
82:FB46  16   8   STA $1E60
82:FB49  16   8   LDX #$02
82:FB4B  16   8   STX $1F81
82:FB4E  16   8   INC $01           ; Advance the event phase once.
82:FB50  16   8   RTL
```

### 82:FB51

Arm the camera trigger, then try to reserve the carrier.

```asm
; Source    M   X   Instruction       Interpretation
82:FB51   8   8   REP #$10          ; The following path uses 8-bit A and 16-bit indexes.
```

### 82:FB53

Arm the camera trigger, then try to reserve the carrier.

```asm
; Source    M   X   Instruction       Interpretation
82:FB53   8  16   LDX $1E4D
82:FB56   8  16   CPX #$1AE0        ; Do not allocate before camera X reaches $1AE0.
82:FB59   8  16   BCC $82:FB50
82:FB5B   8  16   JSL $828321
82:FB5F   8  16   BNE $82:FB50      ; A failed enemy reservation leaves the event available for retry.
82:FB61   8  16   INC $0000,X
82:FB64   8  16   LDA #$1A
82:FB66   8  16   STA $000A,X       ; Install $1A as an enemy ID.
82:FB69   8  16   JML $828398       ; Clear this event after success.
```

### 80:D500

Enemy pass and its separate bank $80 table.

```asm
; Source    M   X   Instruction       Interpretation
80:D500   8   8   REP #$20          ; The following path uses 16-bit A and 8-bit indexes.
```

### 80:D502

Enemy pass and its separate bank $80 table.

```asm
; Source    M   X   Instruction       Interpretation
80:D502  16   8   LDA #$0E68        ; Bind D to each of fifteen $40-byte slots.
80:D505  16   8   TCD
80:D506  16   8   SEP #$30
```

### 80:D508

Enemy pass and its separate bank $80 table.

```asm
; Source    M   X   Instruction       Interpretation
80:D508   8   8   LDA $00
80:D50A   8   8   BEQ $80:D50F
80:D50C   8   8   JSR $D546         ; A nonzero first byte enters the ordinary path.
80:D50F   8   8   REP #$21
```

### 80:D511

Enemy pass and its separate bank $80 table.

```asm
; Source    M   X   Instruction       Interpretation
80:D511  16   8   TDC
80:D512  16   8   ADC #$0040
80:D515  16   8   CMP #$1228        ; Stop before $1228.
80:D518  16   8   BCC $80:D505
80:D51A  16   8   SEP #$30
```

### 80:D51C

Enemy pass and its separate bank $80 table.

```asm
; Source    M   X   Instruction       Interpretation
80:D51C   8   8   RTS               ; Return to the local caller.
```

### 80:D51D

Enemy pass and its separate bank $80 table.

```asm
; Source    M   X   Instruction       Interpretation
80:D51D   8   8   REP #$20          ; The following path uses 16-bit A and 8-bit indexes.
```

### 80:D51F

Enemy pass and its separate bank $80 table.

```asm
; Source    M   X   Instruction       Interpretation
80:D51F  16   8   LDA #$0E68
80:D522  16   8   TCD
80:D523  16   8   SEP #$30          ; The following path uses 8-bit A and 8-bit indexes.
```

### 80:D525

Enemy pass and its separate bank $80 table.

```asm
; Source    M   X   Instruction       Interpretation
80:D525   8   8   LDA $00
80:D527   8   8   BEQ $80:D538
80:D529   8   8   BPL $80:D530      ; Restricted scan visits negative activity only.
80:D52B   8   8   JSR $D550
80:D52E   8   8   BRA $80:D538
```

### 80:D530

Enemy pass and its separate bank $80 table.

```asm
; Source    M   X   Instruction       Interpretation
80:D530   8   8   LDA $0E
80:D532   8   8   BPL $80:D538
80:D534   8   8   JSL $82808F       ; Positive visible records use the alternate path.
80:D538   8   8   REP #$21
```

### 80:D53A

Enemy pass and its separate bank $80 table.

```asm
; Source    M   X   Instruction       Interpretation
80:D53A  16   8   TDC
80:D53B  16   8   ADC #$0040
80:D53E  16   8   CMP #$1228
80:D541  16   8   BCC $80:D522
80:D543  16   8   SEP #$30          ; The following path uses 8-bit A and 8-bit indexes.
```

### 80:D545

Enemy pass and its separate bank $80 table.

```asm
; Source    M   X   Instruction       Interpretation
80:D545   8   8   RTS               ; Return to the local caller.
```

### 80:D546

Enemy pass and its separate bank $80 table.

```asm
; Source    M   X   Instruction       Interpretation
80:D546   8   8   REP #$20          ; The following path uses 16-bit A and 8-bit indexes.
```

### 80:D548

Enemy pass and its separate bank $80 table.

```asm
; Source    M   X   Instruction       Interpretation
80:D548  16   8   LDA $05
80:D54A  16   8   STA $22           ; Save the old pixel coordinates on the normal pass.
80:D54C  16   8   LDA $08
80:D54E  16   8   STA $24
80:D550  16   8   SEP #$20
```

### 80:D552

Enemy pass and its separate bank $80 table.

```asm
; Source    M   X   Instruction       Interpretation
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E
80:D556   8   8   LDA $0A           ; Load the enemy ID.
80:D558   8   8   ASL A
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; Jump through a word after doubling the ID.
```

### 82:8321

Enemy reservation. REP normalizes the event X16 and carrier X8 paths.

```asm
; Source    M   X   Instruction       Interpretation
82:8321   8   8   REP #$30          ; The following path uses 16-bit A and 16-bit indexes.
```

### 82:8323

Enemy reservation. REP normalizes the event X16 and carrier X8 paths.

```asm
; Source    M   X   Instruction       Interpretation
82:8323  16  16   LDX #$0E68        ; Start the word search at $0E68.
82:8326  16  16   LDA $0000,X
82:8329  16  16   BEQ $82:833B      ; Jump to the same success return used by the small-pool allocator.
82:832B  16  16   TXA
82:832C  16  16   CLC
82:832D  16  16   ADC #$0040        ; Advance by 64 bytes.
82:8330  16  16   TAX
82:8331  16  16   CPX #$1228        ; Stop before $1228.
82:8334  16  16   BCC $82:8326
82:8336  16  16   SEP #$20
```

### 82:8338

Enemy reservation. REP normalizes the event X16 and carrier X8 paths.

```asm
; Source    M   X   Instruction       Interpretation
82:8338   8  16   LDA #$01          ; Return with Z clear when full.
82:833A   8  16   RTL
```

### 80:FA49

Carrier bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FA49   8   8   JSL $8893A4       ; Enter with D bound to enemy $1A.
80:FA4D   8   8   RTS
```

### 88:93A4

Carrier outer phase.

```asm
; Source    M   X   Instruction       Interpretation
88:93A4   8   8   LDX $01
88:93A6   8   8   JMP ($93A9,X)     ; Phase two reaches the flight and passenger path.
```

### 88:93AF

Carrier startup steps.

```asm
; Source    M   X   Instruction       Interpretation
88:93AF   8   8   LDX $02
88:93B1   8   8   JMP ($93B4,X)     ; The final startup step can select flight.
```

### 88:9415

Enter flight after the initial wait.

```asm
; Source    M   X   Instruction       Interpretation
88:9415   8   8   LDA $1F27
88:9418   8   8   BEQ $88:941B      ; Wait for the gate to clear.
88:941A   8   8   RTL
```

### 88:941B

Enter flight after the initial wait.

```asm
; Source    M   X   Instruction       Interpretation
88:941B   8   8   LDA #$02
88:941D   8   8   STA $01           ; Set outer phase two.
88:941F   8   8   STZ $02           ; Clear the activity selector.
88:9421   8   8   REP #$21
```

### 88:9423

Enter flight after the initial wait.

```asm
; Source    M   X   Instruction       Interpretation
88:9423  16   8   LDA $1E8D
88:9426  16   8   ADC #$FF00
88:9429  16   8   STA $1E8D
88:942C  16   8   LDX #$13
88:942E  16   8   STX $00C0
88:9431  16   8   JSL $80E01E
88:9435  16   8   INC $1E88         ; Increment a word after the external call.
88:9438  16   8   RTL
```

### 88:9439

Carrier dispatch precedes its final adjustment.

```asm
; Source    M   X   Instruction       Interpretation
88:9439   8   8   DEC $39
88:943B   8   8   BNE $88:9452      ; Skip the periodic request until expiry.
88:943D   8   8   LDA #$1E
88:943F   8   8   STA $39
88:9441   8   8   REP #$20
```

### 88:9443

Carrier dispatch precedes its final adjustment.

```asm
; Source    M   X   Instruction       Interpretation
88:9443  16   8   LDA $08
88:9445  16   8   CMP #$0100
88:9448  16   8   SEP #$20          ; The following path uses 8-bit A and 8-bit indexes.
```

### 88:944A

Carrier dispatch precedes its final adjustment.

```asm
; Source    M   X   Instruction       Interpretation
88:944A   8   8   BCC $88:9452
88:944C   8   8   LDA #$19
88:944E   8   8   JSL $8088A2
88:9452   8   8   LDX $02
88:9454   8   8   JSR ($9499,X)     ; Activity offset $0A runs the passenger controller.
88:9457   8   8   SEP #$20
88:9459   8   8   LDA $02
88:945B   8   8   CMP #$0A
88:945D   8   8   BEQ $88:946F      ; Keep an existing passenger activity.
88:945F   8   8   LDA #$01
88:9461   8   8   CMP $0E
88:9463   8   8   BCS $88:946F      ; Otherwise require +$0E greater than one.
88:9465   8   8   LDA #$0A
88:9467   8   8   STA $02           ; Select the passenger activity.
88:9469   8   8   STZ $03           ; Reset the substate and passenger pointer.
88:946B   8   8   STZ $3B
88:946D   8   8   STZ $3C
88:946F   8   8   REP #$20
```

### 88:9471

Carrier dispatch precedes its final adjustment.

```asm
; Source    M   X   Instruction       Interpretation
88:9471  16   8   JSR $9719         ; Run the ordinary X limit check after any clamp allocation.
88:9474  16   8   LDA $0B9C
88:9477  16   8   LSR A
88:9478  16   8   BCS $88:9488      ; Odd stage ticks skip the final Y adjustment.
88:947A  16   8   LDA $08
88:947C  16   8   ADC $37
88:947E  16   8   STA $08           ; Change the ship after a newly allocated effect has copied its origin.
88:9480  16   8   LDA $37
88:9482  16   8   EOR #$FFFF
88:9485  16   8   INC A
88:9486  16   8   STA $37           ; Negate the adjustment for next time.
88:9488  16   8   LDA $1E8D
88:948B  16   8   STA $1EAA
88:948E  16   8   LDA $1E90
88:9491  16   8   STA $1EAC
88:9494  16   8   TDC
88:9495  16   8   STA $1F2E         ; Publish D for camera processing.
88:9498  16   8   RTL
```

### 88:9558

Passenger activity uses an even byte offset in +$03.

```asm
; Source    M   X   Instruction       Interpretation
88:9558   8   8   LDX $03
88:955A   8   8   JSR ($9572,X)     ; The call can change the passenger pointer.
88:955D   8   8   REP #$30
```

### 88:955F

Passenger activity uses an even byte offset in +$03.

```asm
; Source    M   X   Instruction       Interpretation
88:955F  16  16   LDX $3B
88:9561  16  16   BEQ $88:956F      ; Skip following if no pointer was installed.
88:9563  16  16   LDA $08
88:9565  16  16   CMP #$0100
88:9568  16  16   BCS $88:956F      ; Only copy passenger X when ship Y is below $0100.
88:956A  16  16   LDA $0005,X
88:956D  16  16   STA $05           ; Replace the integer X after dispatch.
88:956F  16  16   SEP #$30
```

### 88:9571

Passenger activity uses an even byte offset in +$03.

```asm
; Source    M   X   Instruction       Interpretation
88:9571   8   8   RTS               ; Return to the local caller.
```

### 88:9614

Horizontal approach.

```asm
; Source    M   X   Instruction       Interpretation
88:9614   8   8   REP #$21          ; The following path uses 16-bit A and 8-bit indexes.
```

### 88:9616

Horizontal approach.

```asm
; Source    M   X   Instruction       Interpretation
88:9616  16   8   LDA $05
88:9618  16   8   ADC #$FF4C        ; Test ship X minus 180 relative to the player.
88:961B  16   8   SEC
88:961C  16   8   SBC $0BAD
88:961F  16   8   CLC
88:9620  16   8   ADC #$0008
88:9623  16   8   CMP #$0010
88:9626  16   8   BCS $88:9635      ; Accept differences from minus eight through seven.
88:9628  16   8   LDX #$08
88:962A  16   8   STX $1F08
88:962D  16   8   JSL $80B087       ; Request the gate operation.
88:9631  16   8   LDX #$08
88:9633  16   8   STX $03           ; Offset eight waits for its completion.
88:9635  16   8   SEP #$20
```

### 88:9637

Horizontal approach.

```asm
; Source    M   X   Instruction       Interpretation
88:9637   8   8   JSL $82823E       ; Integrate X on both branches.
88:963B   8   8   RTS
```

### 88:963C

Coordinate delivery and the return trip.

```asm
; Source    M   X   Instruction       Interpretation
88:963C   8   8   LDA $0040
88:963F   8   8   BNE $88:9653      ; A nonzero $0040 holds the carrier.
88:9641   8   8   LDA #$0A
88:9643   8   8   STA $03           ; Leave this step before allocating.
88:9645   8   8   LDA #$E8
88:9647   8   8   STA $33
88:9649   8   8   LDA #$00
88:964B   8   8   STA $34           ; $00E8 is a 232-update word hold.
88:964D   8   8   JSR $9750         ; First clamp attempt.
88:9650   8   8   JSR $9773         ; Attempt enemy $32 even if the first search failed.
88:9653   8   8   RTS
```

### 88:9654

Coordinate delivery and the return trip.

```asm
; Source    M   X   Instruction       Interpretation
88:9654   8   8   REP #$20          ; The following path uses 16-bit A and 8-bit indexes.
```

### 88:9656

Coordinate delivery and the return trip.

```asm
; Source    M   X   Instruction       Interpretation
88:9656  16   8   DEC $33           ; Word countdown.
88:9658  16   8   BNE $88:9668
88:965A  16   8   LDA #$0080
88:965D  16   8   STA $1C
88:965F  16   8   LDA #$00B4
88:9662  16   8   STA $33           ; Initialize 180 for the following byte countdown.
88:9664  16   8   LDX #$0C
88:9666  16   8   STX $03
88:9668  16   8   SEP #$20
```

### 88:966A

Coordinate delivery and the return trip.

```asm
; Source    M   X   Instruction       Interpretation
88:966A   8   8   RTS               ; Return to the local caller.
```

### 88:966B

Coordinate delivery and the return trip.

```asm
; Source    M   X   Instruction       Interpretation
88:966B   8   8   DEC $33
88:966D   8   8   BNE $88:9673
88:966F   8   8   LDA #$0E
88:9671   8   8   STA $03
88:9673   8   8   JSL $82825D       ; Integrate on the last tick too.
88:9677   8   8   RTS
```

### 88:9678

Coordinate delivery and the return trip.

```asm
; Source    M   X   Instruction       Interpretation
88:9678   8   8   REP #$10          ; The following path uses 8-bit A and 16-bit indexes.
```

### 88:967A

Coordinate delivery and the return trip.

```asm
; Source    M   X   Instruction       Interpretation
88:967A   8  16   LDX $3B
88:967C   8  16   BIT $0010,X       ; Read passenger bit 6 through the saved address.
88:967F   8  16   SEP #$10
```

### 88:9681

Coordinate delivery and the return trip.

```asm
; Source    M   X   Instruction       Interpretation
88:9681   8   8   BVC $88:968B      ; Wait while clear.
88:9683   8   8   LDA #$10
88:9685   8   8   STA $03           ; A second 180-count wait follows.
88:9687   8   8   LDA #$B4
88:9689   8   8   STA $33
88:968B   8   8   RTS
```

### 88:968C

Coordinate delivery and the return trip.

```asm
; Source    M   X   Instruction       Interpretation
88:968C   8   8   DEC $33
88:968E   8   8   BNE $88:96A6
88:9690   8   8   LDA #$12
88:9692   8   8   STA $03
88:9694   8   8   LDA #$00
88:9696   8   8   STA $1C
88:9698   8   8   LDA #$FF
88:969A   8   8   STA $1D           ; Install negative $0100 for descent.
88:969C   8   8   LDA #$18
88:969E   8   8   JSL $8088A2
88:96A2   8   8   LDA #$5A
88:96A4   8   8   STA $33           ; Load 90.
88:96A6   8   8   RTS
```

### 88:96A7

Coordinate delivery and the return trip.

```asm
; Source    M   X   Instruction       Interpretation
88:96A7   8   8   DEC $33
88:96A9   8   8   BNE $88:96BE
88:96AB   8   8   LDA #$14
88:96AD   8   8   STA $03
88:96AF   8   8   JSR $9750         ; Request a fresh clamp on the final descent update.
88:96B2   8   8   REP #$30
```

### 88:96B4

Coordinate delivery and the return trip.

```asm
; Source    M   X   Instruction       Interpretation
88:96B4  16  16   LDX $3B           ; Follow the previous passenger link without testing it.
88:96B6  16  16   LDA $0000
88:96B9  16  16   STA $000C,X       ; Replace its clamp pointer from scratch without checking allocation success.
88:96BC  16  16   SEP #$30
```

### 88:96BE

Coordinate delivery and the return trip.

```asm
; Source    M   X   Instruction       Interpretation
88:96BE   8   8   JSL $82825D       ; Integrate after sampling the clamp origin.
88:96C2   8   8   RTS
```

### 88:96C3

Coordinate delivery and the return trip.

```asm
; Source    M   X   Instruction       Interpretation
88:96C3   8   8   REP #$10          ; The following path uses 8-bit A and 16-bit indexes.
```

### 88:96C5

Coordinate delivery and the return trip.

```asm
; Source    M   X   Instruction       Interpretation
88:96C5   8  16   LDX $3B
88:96C7   8  16   LDA $0010,X
88:96CA   8  16   BIT #$02          ; Wait for passenger bit 1.
88:96CC   8  16   SEP #$10
```

### 88:96CE

Coordinate delivery and the return trip.

```asm
; Source    M   X   Instruction       Interpretation
88:96CE   8   8   BEQ $88:96E2
88:96D0   8   8   LDA #$16
88:96D2   8   8   STA $03
88:96D4   8   8   REP #$20          ; The following path uses 16-bit A and 8-bit indexes.
```

### 88:96D6

Coordinate delivery and the return trip.

```asm
; Source    M   X   Instruction       Interpretation
88:96D6  16   8   LDA #$0080
88:96D9  16   8   STA $1C           ; Set a positive half-pixel vertical step when boarding completes.
88:96DB  16   8   LDA #$00B4
88:96DE  16   8   STA $33
88:96E0  16   8   SEP #$20
```

### 88:96E2

Coordinate delivery and the return trip.

```asm
; Source    M   X   Instruction       Interpretation
88:96E2   8   8   RTS               ; Return to the local caller.
```

### 88:9750

Both transfers request a new small record.

```asm
; Source    M   X   Instruction       Interpretation
88:9750   8   8   JSL $8282D3       ; Returns byte A and word X.
```

### 88:9754

Both transfers request a new small record.

```asm
; Source    M   X   Instruction       Interpretation
88:9754   8  16   BNE $88:9770      ; Failure leaves absolute $0000 unchanged.
88:9756   8  16   INC $0000,X       ; Claim with a positive activity byte.
88:9759   8  16   LDA #$2D
88:975B   8  16   STA $000A,X       ; Set the family 1 ID.
88:975E   8  16   STX $0000         ; Publish the address through two scratch bytes.
88:9761   8  16   REP #$21
```

### 88:9763

Both transfers request a new small record.

```asm
; Source    M   X   Instruction       Interpretation
88:9763  16  16   LDA $08
88:9765  16  16   ADC #$FFE0        ; Signed minus 32 from the current ship Y.
88:9768  16  16   STA $0008,X       ; Store only the pixel word.
88:976B  16  16   LDA $05
88:976D  16  16   STA $0005,X       ; Copy integer X with its old slot fraction untouched.
```

### 88:9770

Both transfers request a new small record.

```asm
; Source    M   X   Instruction       Interpretation
88:9770  16  16   SEP #$30          ; Restore byte widths. Failure enters with M8 and success with M16.
```

### 88:9772

Both transfers request a new small record.

```asm
; Source    M   X   Instruction       Interpretation
88:9772   8   8   RTS               ; Return to the local caller.
```

### 88:9773

First delivery also requests a passenger.

```asm
; Source    M   X   Instruction       Interpretation
88:9773   8   8   JSL $828321       ; First delivery also requests a passenger.
```

### 88:9777

First delivery also requests a passenger.

```asm
; Source    M   X   Instruction       Interpretation
88:9777   8  16   BNE $88:9798      ; No retry here when the separate enemy pool is full.
88:9779   8  16   INC $0000,X
88:977C   8  16   LDA #$32
88:977E   8  16   STA $000A,X       ; Enemy ID $32.
88:9781   8  16   STX $3B           ; Save the full pointer in the carrier.
88:9783   8  16   REP #$21
```

### 88:9785

First delivery also requests a passenger.

```asm
; Source    M   X   Instruction       Interpretation
88:9785  16  16   LDA $08
88:9787  16  16   ADC #$FFC0        ; Start 64 pixels above the ship.
88:978A  16  16   STA $0008,X
88:978D  16  16   LDA $05
88:978F  16  16   STA $0005,X
88:9792  16  16   LDA $0000         ; Read the last published scratch word.
88:9795  16  16   STA $000C,X       ; Install the small record pointer. Failure rejoins at SEP with M8.
88:9798  16  16   SEP #$30
```

### 88:979A

First delivery also requests a passenger.

```asm
; Source    M   X   Instruction       Interpretation
88:979A   8   8   RTS               ; Return to the local caller.
```

### 80:FAC1

Passenger bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FAC1   8   8   JSL $83CF70       ; Enter with D bound to enemy $32.
80:FAC5   8   8   RTS
```

### 83:CF70

Passenger outer phase.

```asm
; Source    M   X   Instruction       Interpretation
83:CF70   8   8   LDX $01
83:CF72   8   8   JMP ($CF75,X)     ; Initialization and active control use separate words.
```

### 83:CF7B

Passenger initialization and inner dispatch.

```asm
; Source    M   X   Instruction       Interpretation
83:CF7B   8   8   JSL $82827D       ; Common setup installs phase two.
83:CF7F   8   8   LDA #$04
83:CF81   8   8   STA $12
83:CF83   8   8   STZ $33
83:CF85   8   8   STZ $2F
83:CF87   8   8   LDA #$02
83:CF89   8   8   STA $26
83:CF8B   8   8   LDA #$7F
83:CF8D   8   8   STA $27           ; Health starts at 127.
83:CF8F   8   8   STA $3B
83:CF91   8   8   LDA #$03
83:CF93   8   8   STA $28
83:CF95   8   8   STZ $10           ; Clear handshake flags.
83:CF97   8   8   STZ $32
83:CF99   8   8   REP #$20
```

### 83:CF9B

Passenger initialization and inner dispatch.

```asm
; Source    M   X   Instruction       Interpretation
83:CF9B  16   8   LDA #$CF3B
83:CF9E  16   8   STA $20           ; This is a bank-local word.
83:CFA0  16   8   STZ $36
83:CFA2  16   8   STZ $38
83:CFA4  16   8   LDA #$0040
83:CFA7  16   8   STA $1E
83:CFA9  16   8   SEP #$20
```

### 83:CFAB

Passenger initialization and inner dispatch.

```asm
; Source    M   X   Instruction       Interpretation
83:CFAB   8   8   RTL               ; Return to the long-call site.
```

### 83:CFAC

Passenger initialization and inner dispatch.

```asm
; Source    M   X   Instruction       Interpretation
83:CFAC   8   8   LDA $7F8349
83:CFB0   8   8   ORA $33
83:CFB2   8   8   STA $11
83:CFB4   8   8   LDX $02
83:CFB6   8   8   JSR ($D03C,X)     ; Offset $02 watches clamp opening and $20 watches closure.
```

### 82:827D

Common enemy setup used by the passenger.

```asm
; Source    M   X   Instruction       Interpretation
82:827D   8   8   LDA #$02
82:827F   8   8   STA $01           ; Set the active outer phase.
82:8281   8   8   LDA #$03
82:8283   8   8   STA $28
82:8285   8   8   LDA $0A
82:8287   8   8   DEC A
82:8288   8   8   ASL A             ; Double the ID minus one.
82:8289   8   8   TAX
82:828A   8   8   LDA $A5E4,X       ; The lookup uses data bank $86.
82:828D   8   8   STA $16
82:828F   8   8   LDA $A5E5,X
82:8292   8   8   TAX
82:8293   8   8   LDA $7F8200,X
82:8297   8   8   STA $18
82:8299   8   8   LDA $7F8300,X
82:829D   8   8   STA $11
82:829F   8   8   STZ $30
82:82A1   8   8   REP #$20
```

### 82:82A3

Common enemy setup used by the passenger.

```asm
; Source    M   X   Instruction       Interpretation
82:82A3  16   8   STZ $1A           ; Clear three motion words without overwriting the supplied clamp link.
82:82A5  16   8   STZ $1C
82:82A7  16   8   STZ $1E
82:82A9  16   8   SEP #$20
```

### 82:82AB

Common enemy setup used by the passenger.

```asm
; Source    M   X   Instruction       Interpretation
82:82AB   8   8   RTL               ; Return to the long-call site.
```

### 83:86F1

Apply a passenger transition.

```asm
; Source    M   X   Instruction       Interpretation
83:86F1   8   8   STA $02           ; Install the inner offset.
83:86F3   8   8   STZ $03           ; Reset the per-offset step.
83:86F5   8   8   RTS
```

### 83:D064

Passenger descent also lasts 84 steps.

```asm
; Source    M   X   Instruction       Interpretation
83:D064   8   8   LDX $03
83:D066   8   8   BNE $83:D082
83:D068   8   8   INC $03
83:D06A   8   8   LDA #$02
83:D06C   8   8   JSL $848F07
83:D070   8   8   REP #$20          ; The following path uses 16-bit A and 8-bit indexes.
```

### 83:D072

Passenger descent also lasts 84 steps.

```asm
; Source    M   X   Instruction       Interpretation
83:D072  16   8   LDA #$FF80
83:D075  16   8   STA $1C           ; Use the same half-pixel descent speed.
83:D077  16   8   LDA #$0040
83:D07A  16   8   STA $1E
83:D07C  16   8   SEP #$20
```

### 83:D07E

Passenger descent also lasts 84 steps.

```asm
; Source    M   X   Instruction       Interpretation
83:D07E   8   8   LDA #$54
83:D080   8   8   STA $34
83:D082   8   8   DEC $34           ; Consume the first count immediately on entering the state.
83:D084   8   8   BNE $83:D08B
83:D086   8   8   LDA #$02
83:D088   8   8   JSR $86F1         ; Move to offset two on the final step.
83:D08B   8   8   JSL $82825D       ; Still apply the displacement.
83:D08F   8   8   RTS
```

### 83:D090

Use clamp delay one to time seven passenger corrections.

```asm
; Source    M   X   Instruction       Interpretation
83:D090   8   8   LDX $03
83:D092   8   8   BNE $83:D09C
83:D094   8   8   INC $03
83:D096   8   8   STZ $34
83:D098   8   8   LDA #$07
83:D09A   8   8   STA $35           ; Set the correction count.
83:D09C   8   8   REP #$10
```

### 83:D09E

Use clamp delay one to time seven passenger corrections.

```asm
; Source    M   X   Instruction       Interpretation
83:D09E   8  16   LDX $0C           ; Follow the raw clamp address.
83:D0A0   8  16   LDA $0013,X       ; Read its previous animation delay.
83:D0A3   8  16   CMP #$01
83:D0A5   8  16   SEP #$10
```

### 83:D0A7

Use clamp delay one to time seven passenger corrections.

```asm
; Source    M   X   Instruction       Interpretation
83:D0A7   8   8   BNE $83:D0D9      ; Any value other than one skips the correction.
83:D0A9   8   8   REP #$21
```

### 83:D0AB

Use clamp delay one to time seven passenger corrections.

```asm
; Source    M   X   Instruction       Interpretation
83:D0AB  16   8   STZ $0000
83:D0AE  16   8   LDX $34
83:D0B0  16   8   LDA $CFF3,X       ; Read a word from $86:CFF3 plus the byte cursor, masking off the high byte.
83:D0B3  16   8   AND #$00FF
83:D0B6  16   8   BIT #$0080
83:D0B9  16   8   BEQ $83:D0C1
83:D0BB  16   8   DEC $0000         ; Set scratch to $FFFF for a negative value.
83:D0BE  16   8   ORA #$FF00
83:D0C1  16   8   ADC $08
83:D0C3  16   8   STA $08           ; Add the signed offset to the pixel word.
83:D0C5  16   8   SEP #$20
```

### 83:D0C7

Use clamp delay one to time seven passenger corrections.

```asm
; Source    M   X   Instruction       Interpretation
83:D0C7   8   8   LDA $08
83:D0C9   8   8   ADC $0000         ; The second byte addition uses carry from the word sum and the low scratch byte.
83:D0CC   8   8   STA $08
83:D0CE   8   8   INC $34
83:D0D0   8   8   DEC $35           ; Count a correction only on timer matches.
83:D0D2   8   8   BNE $83:D0D9
83:D0D4   8   8   LDA #$24
83:D0D6   8   8   JSR $86F1         ; After seven matches enter passenger offset $24.
83:D0D9   8   8   RTS
```

### 83:D565

Rise to the boarding height.

```asm
; Source    M   X   Instruction       Interpretation
83:D565   8   8   JSR $D80D
83:D568   8   8   LDX $03
83:D56A   8   8   BNE $83:D581
83:D56C   8   8   INC $03
83:D56E   8   8   REP #$20          ; The following path uses 16-bit A and 8-bit indexes.
```

### 83:D570

Rise to the boarding height.

```asm
; Source    M   X   Instruction       Interpretation
83:D570  16   8   LDA #$0500
83:D573  16   8   STA $1C           ; Store five pixels upward.
83:D575  16   8   STZ $1A
83:D577  16   8   STZ $1E
83:D579  16   8   SEP #$20
```

### 83:D57B

Rise to the boarding height.

```asm
; Source    M   X   Instruction       Interpretation
83:D57B   8   8   LDA #$0A
83:D57D   8   8   JSL $848F07
83:D581   8   8   JSL $82825D
83:D585   8   8   REP #$20          ; The following path uses 16-bit A and 8-bit indexes.
```

### 83:D587

Rise to the boarding height.

```asm
; Source    M   X   Instruction       Interpretation
83:D587  16   8   LDA #$0136
83:D58A  16   8   CMP $08           ; Compare 310 against the new Y.
83:D58C  16   8   BCC $83:D597
83:D58E  16   8   STA $08           ; Write 310 to the pixel word, leaving its fraction alone.
83:D590  16   8   SEP #$20
```

### 83:D592

Rise to the boarding height.

```asm
; Source    M   X   Instruction       Interpretation
83:D592   8   8   LDA #$20
83:D594   8   8   JMP $86F1         ; Transfer to offset $20 through the shared setter.
```

### 83:D597

Rise to the boarding height.

```asm
; Source    M   X   Instruction       Interpretation
83:D597  16   8   SEP #$20          ; The following path uses 8-bit A and 8-bit indexes.
```

### 83:D599

Rise to the boarding height.

```asm
; Source    M   X   Instruction       Interpretation
83:D599   8   8   JSL $848EEA
83:D59D   8   8   RTS               ; The previous handler ends here.
```

### 83:D59E

Passenger offset $20 starts at this call.

```asm
; Source    M   X   Instruction       Interpretation
83:D59E   8   8   JSR $D80D         ; Run a periodic small-pool request before the check.
83:D5A1   8   8   LDX $03
83:D5A3   8   8   JMP ($D5A6,X)     ; Dispatch by the passenger step.
```

### 83:D5AC

Signal early closure and align the returning passenger.

```asm
; Source    M   X   Instruction       Interpretation
83:D5AC   8   8   REP #$10          ; The following path uses 8-bit A and 16-bit indexes.
```

### 83:D5AE

Signal early closure and align the returning passenger.

```asm
; Source    M   X   Instruction       Interpretation
83:D5AE   8  16   LDX $0C           ; Recover the new clamp address.
83:D5B0   8  16   LDA $0002,X
83:D5B3   8  16   CMP #$04          ; Test its local offset for the open hold.
83:D5B5   8  16   BNE $83:D5C0
83:D5B7   8  16   LDA #$01
83:D5B9   8  16   STA $0010,X       ; Force only the clamp countdown to one.
83:D5BC   8  16   LDA #$02
83:D5BE   8  16   STA $03           ; Advance the passenger step to two.
83:D5C0   8  16   SEP #$10
```

### 83:D5C2

Signal early closure and align the returning passenger.

```asm
; Source    M   X   Instruction       Interpretation
83:D5C2   8   8   JSL $848EEA       ; Continue passenger animation even while waiting.
83:D5C6   8   8   RTS
```

### 83:D5C7

Signal early closure and align the returning passenger.

```asm
; Source    M   X   Instruction       Interpretation
83:D5C7   8   8   LDA #$04
83:D5C9   8   8   STA $03           ; Enter step four.
83:D5CB   8   8   LDA #$09
83:D5CD   8   8   JSL $848F07
83:D5D1   8   8   STZ $34
83:D5D3   8   8   LDA #$04
83:D5D5   8   8   STA $35           ; Expect four alignment samples.
83:D5D7   8   8   REP #$10
```

### 83:D5D9

Signal early closure and align the returning passenger.

```asm
; Source    M   X   Instruction       Interpretation
83:D5D9   8  16   LDX $0C
83:D5DB   8  16   LDA $0013,X       ; Read the clamp delay before its next update.
83:D5DE   8  16   CMP #$01
83:D5E0   8  16   SEP #$10
```

### 83:D5E2

Signal early closure and align the returning passenger.

```asm
; Source    M   X   Instruction       Interpretation
83:D5E2   8   8   BNE $83:D614      ; Skip unless it equals one.
83:D5E4   8   8   REP #$21
```

### 83:D5E6

Signal early closure and align the returning passenger.

```asm
; Source    M   X   Instruction       Interpretation
83:D5E6  16   8   STZ $0000
83:D5E9  16   8   LDX $34
83:D5EB  16   8   LDA $CFFA,X       ; Signed bytes start at $86:CFFA.
83:D5EE  16   8   AND #$00FF
83:D5F1  16   8   BIT #$0080
83:D5F4  16   8   BEQ $83:D5FC
83:D5F6  16   8   DEC $0000
83:D5F9  16   8   ORA #$FF00
83:D5FC  16   8   ADC $08
83:D5FE  16   8   STA $08           ; Add to the pixel word.
83:D600  16   8   SEP #$20
```

### 83:D602

Signal early closure and align the returning passenger.

```asm
; Source    M   X   Instruction       Interpretation
83:D602   8   8   LDA $08
83:D604   8   8   ADC $0000         ; As on descent, apply the sign and carry to the low byte again.
83:D607   8   8   STA $08
83:D609   8   8   INC $34
83:D60B   8   8   DEC $35           ; Count only accepted corrections.
83:D60D   8   8   BNE $83:D614
83:D60F   8   8   LDA #$22
83:D611   8   8   JSR $86F1         ; After the fourth match enter offset $22.
83:D614   8   8   RTS
```

### 83:D615

Passenger ascent signals boarding to the carrier.

```asm
; Source    M   X   Instruction       Interpretation
83:D615   8   8   JSR $D80D
83:D618   8   8   LDX $03
83:D61A   8   8   BNE $83:D62A
83:D61C   8   8   INC $03
83:D61E   8   8   LDA #$00
83:D620   8   8   STA $1C
83:D622   8   8   LDA #$01
83:D624   8   8   STA $1D           ; Velocity is one pixel up per visit.
83:D626   8   8   LDA #$2A
83:D628   8   8   STA $34           ; Load 42.
83:D62A   8   8   DEC $34           ; Consume the first count on entry.
83:D62C   8   8   BNE $83:D636
83:D62E   8   8   LDA #$02
83:D630   8   8   TSB $10           ; Set bit one before the final integration.
83:D632   8   8   LDA #$04
83:D634   8   8   STA $01           ; Change the passenger outer state to four.
83:D636   8   8   JSL $82825D       ; Include the last upward step.
83:D63A   8   8   RTS
```

### 83:D80D

Passenger can compete for the small pool on the return path.

```asm
; Source    M   X   Instruction       Interpretation
83:D80D   8   8   LDA $0B9C
83:D810   8   8   AND #$07
83:D812   8   8   BNE $83:D845      ; Only once per eight stage ticks.
83:D814   8   8   JSL $8282D3
```

### 83:D818

Passenger can compete for the small pool on the return path.

```asm
; Source    M   X   Instruction       Interpretation
83:D818   8  16   BNE $83:D843      ; Failure skips the emission.
83:D81A   8  16   INC $0000,X
83:D81D   8  16   LDA #$09
83:D81F   8  16   STA $000A,X       ; The competing record has local ID nine.
83:D822   8  16   LDA #$80
83:D824   8  16   STA $000B,X
83:D827   8  16   JSL $849086
83:D82B   8  16   AND #$01
83:D82D   8  16   STA $000C,X
83:D830   8  16   REP #$21
```

### 83:D832

Passenger can compete for the small pool on the return path.

```asm
; Source    M   X   Instruction       Interpretation
83:D832  16  16   LDA $05
83:D834  16  16   ADC #$0011
83:D837  16  16   STA $0005,X
83:D83A  16  16   LDA $08
83:D83C  16  16   CLC
83:D83D  16  16   ADC #$FFF5
83:D840  16  16   STA $0008,X       ; Set Y eleven pixels above its producer. Failure rejoins at SEP with M8.
83:D843  16  16   SEP #$30
```

### 83:D845

Passenger can compete for the small pool on the return path.

```asm
; Source    M   X   Instruction       Interpretation
83:D845   8   8   RTS               ; Return to the local caller.
```

### 88:C86E

An unrelated immediate $2D belongs to the projectile pool.

```asm
; Source    M   X   Instruction       Interpretation
88:C86E   8   8   JSL $828358       ; This routine requests the $1428 pool.
```

### 88:C872

An unrelated immediate $2D belongs to the projectile pool.

```asm
; Source    M   X   Instruction       Interpretation
88:C872   8  16   BNE $88:C89C
88:C874   8  16   INC $0000,X
88:C877   8  16   LDA #$2D
88:C879   8  16   STA $000A,X       ; Its +$0A write does not select the clamp.
```

### 82:8358

Projectile allocator for comparison.

```asm
; Source    M   X   Instruction       Interpretation
82:8358   8   8   REP #$30          ; The following path uses 16-bit A and 16-bit indexes.
```

### 82:835A

Projectile allocator for comparison.

```asm
; Source    M   X   Instruction       Interpretation
82:835A  16  16   LDX #$1428        ; Start at $1428.
82:835D  16  16   LDA $0000,X
82:8360  16  16   BEQ $82:833B
82:8362  16  16   TXA
82:8363  16  16   CLC
82:8364  16  16   ADC #$0040        ; The record stride is $40.
82:8367  16  16   TAX
82:8368  16  16   CPX #$1628        ; Stop at $1628.
82:836B  16  16   BCC $82:835D
82:836D  16  16   SEP #$20
```

### 82:836F

Projectile allocator for comparison.

```asm
; Source    M   X   Instruction       Interpretation
82:836F   8  16   LDA #$01
82:8371   8  16   RTL               ; Return to the long-call site.
```

### 80:D4F3

The projectile selector has a different directory.

```asm
; Source    M   X   Instruction       Interpretation
80:D4F3  16   8   SEP #$20          ; The following path uses 8-bit A and 8-bit indexes.
```

### 80:D4F5

The projectile selector has a different directory.

```asm
; Source    M   X   Instruction       Interpretation
80:D4F5   8   8   LDA #$80
80:D4F7   8   8   TRB $0E
80:D4F9   8   8   LDA $0A           ; Read its own +$0A.
80:D4FB   8   8   ASL A
80:D4FC   8   8   TAX
80:D4FD   8   8   JMP ($F793,X)     ; Use $F793 for the $1428 pool.
```

### 80:F8D5

Separate projectile ID $2D.

```asm
; Source    M   X   Instruction       Interpretation
80:F8D5   8   8   JSL $88833C       ; This bridge leads to $88:833C.
80:F8D9   8   8   RTS
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `docs/parity/native-dispatch/x1.md`
- `docs/parity/native-code/x1/x1-actor-scrap.md`
- `docs/parity/x1-intro/README.md`
- `docs/parity/x1-intro/carrier-slot.md`
- `docs/parity/x1-intro/passenger.csv`
- `docs/parity/x1-intro/rescue.csv`
- `docs/parity/x1-intro/return.csv`
- `XSharp.Enemies.X1/Enemies/Functional/IntroArmorEffects.cs`
- `XSharp.Enemies.X1/Enemies/Functional/RoadAttackerCarrier.cs`

## Open questions

- Static reading and checks against the existing Intro CSVs only. The counts assume uninterrupted ordinary scans, fresh phase and substate bytes, and successful allocation. The carrier and passenger may run in different slot order on other paths. The separate car clamp and the projectile using ID $2D belong to other handlers.
- IntroArmorEffects.cs links the managed clamp to a passenger and stops early if it disappears before closing. The native clamp never reads such a link. Its passenger stores a raw slot address and checks neither ID nor generation. A failed allocation leaves scratch unchanged. A stale address is possible, but the existing traces do not show that case.
- The late visibility pass can still queue the just-cleared address. The downstream renderer and slot reuse determine whether anything is displayed. A queue entry alone does not establish a visible frame.
- The existing Intro timing table labels synchronization $83:D59D. That byte is the preceding RTS. Table offset $20 actually contains $D59E. The carrier and armor paths below cover assignment and synchronization, leaving unrelated combat phases, background processing and allocator pressure outside this review.
