# X1 — Three ballistic fragments from a linked component

X1 USA 1.0 has no type 1 / ID $04 stage placement. The verified dynamic path starts at $83:AE81. Its linked $F336/$03 component can request up to three $F3CF/$04 slots in descending subtype order upon retirement. These are distinct from $F336/$04 pickups. Preserve partial batches, facing, the initial stationary update, acceleration before integration and the odd-counter visibility gate. A failed active visibility check still allows a final move, then mode 4 frees the slot on the next controller update. The verified owner is Hoganmer, actor $01. The three launch pairs at $86:DBBC..DBC7 (file $035BBC..035BC7) use offsets 8, 4, 0 from $81:E2FE, with DBR $86, M16 and X8 at the reads. Bit 6 of +$11 negates the first component. test_x1_effect_tables executes $81:E2E0 from shield D=$1628 with owner D=$0E68 for 0..3 available slots. Even a failed first request increments owner +$37, clears its pointer and releases the shield. For a successful batch at (128,100), fractions $AB/$8E persist through the stationary launch. Moving the camera to X=512 then gives a movement on each of the even and odd counter visits before a separate release on visit three.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Fragment direct page | +$00 | 1 | Activity. The allocator tests a zero word spanning activity and mode. A new slot gets activity 1 and remains ineligible for restricted controller dispatch. | `82:82D8`, `81:E2F6`, `80:D363`, `80:D388`, `82:839A` |
| Fragment direct page | +$01 | 1 | Mode byte and unscaled program-table offset. 0 initializes, 2 moves and 4 releases. | `81:EF0A`, `81:EF18`, `81:EF5F`, `82:839A` |
| Fragment direct page | +$04 | 3 | X as an eight-bit fraction followed by a little-endian integer. Only the integer is set by this producer. Movement adds sign-extended VX. | `81:E316`, `82:80B7`, `82:820D`, `82:8211`, `82:821E` |
| Fragment direct page | +$07 | 3 | Y in the same layout. The positive-up velocity is subtracted each moving update. | `81:E31B`, `82:80C6`, `82:8223`, `82:8227`, `82:823A` |
| Fragment direct page | +$0A | 1 | Local selector 4 in pool $F3CF. ASL selects word $80:F3D7. | `81:E2FB`, `80:D36B`, `80:D392` |
| Fragment direct page | +$0B | 1 | Subtype 2, 1 or 0. Sets the velocity row via a four-byte stride and the sequence via an additive offset. | `81:E2FF`, `81:EF1E`, `81:EF22`, `81:EF48` |
| Fragment direct page | +$0E | 1 | Display status. Camera success sets $81, rejection clears it. The controller reads the entire byte only on odd counter values. | `82:80DD`, `82:80D6`, `81:EF59`, `80:D369`, `80:D39B` |
| Fragment direct page | +$11 | 1 | Attributes from the component upper nibble OR the byte at $7F8300. Bit 6 reverses VX through M16 BIT at +$10. | `81:E30A`, `81:EF26`, `81:EF28` |
| Fragment direct page | +$12 | 1 | Display dispatch selector initialized to zero. | `81:EF1A`, `82:80E1` |
| Fragment direct page | +$14 | 2 | Family base word selected through the three-byte table at $AF:A000. | `84:8F1C`, `84:8F20` |
| Fragment direct page | +$16 | 1 | Sequence family byte 2, multiplied by three for the family record. | `81:EF43`, `84:8F0E`, `84:8F1B` |
| Fragment direct page | +$18 | 1 | Byte copied from the linked component. Its downstream rendering role is unresolved. | `81:E30D`, `81:E30F` |
| Fragment direct page | +$1A | 2 | Signed 8.8 horizontal speed. Magnitudes in subtype order 0 through 2 are 896, 848 and 768 subpixels. | `81:EF23`, `81:EF2E`, `82:818B`, `82:8191`, `82:820F` |
| Fragment direct page | +$1C | 2 | Signed upward 8.8 speed. Initial 919, 757 or 545 subpixels becomes 879, 717 or 505 on the first movement. | `81:EF30`, `81:EF33`, `82:817D`, `82:8183`, `82:8225` |
| Fragment direct page | +$1E | 1 | Gravity byte $28 subtracted from VY each moving update. The helper masks off the adjacent byte. | `81:EF3B`, `82:8178`, `82:817A` |
| Fragment direct page | +$1F | 1 | Independent unsigned decrement to VX, explicitly zeroed. | `81:EF37`, `82:8186`, `82:8188` |
| Low WRAM | $0B9C | 1 | Counter low bit used for the pre-motion display check. | `81:EF4F`, `81:EF52` |
| Low WRAM | $1F17 | 1 | Nonzero selects the restricted loop. | `80:D293`, `80:D296` |
| Linked component | +$01 | 1 | Component mode. A phase may request mode 4 on depletion. Masked zero health prevents an owner-mode overwrite. | `81:E15B`, `81:E1F5`, `81:E25B`, `81:E1BC`, `81:E1C1` |
| Linked component | +$02 | 1 | Even phase offset. Changed owner phases reset the next byte. | `81:E1A2`, `81:E1B2`, `81:E1B4` |
| Linked component | +$27 | 1 | Health byte initialized to eight. The low seven bits gate retirement. | `81:E186`, `81:E1B8`, `81:E1ED`, `81:E253` |
| Linked component | +$29 | 2 | Low WRAM owner address copied from D. It survives the component header clear and is read in the controller epilogue. | `83:B0FC`, `83:B0FD`, `81:E162`, `81:E1A9`, `81:E2E2` |
| Owner direct page | +$34 | 2 | Forward pointer to the component. Initialized to zero, installed on success and cleared before emitting fragments. | `83:B0D9`, `83:B0DB`, `83:B100`, `81:E2E7`, `81:E2EA` |
| Owner direct page | +$37 | 1 | Zero at setup. Receives one on component allocation failure or is incremented by a retiring component. | `83:AEA9`, `83:B104`, `81:E2E4` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:D299` | `80 D3` | `80` | `80:D380` | `80:D298` | Restricted slot loop. |
| `80:D29E` | `5B D3` | `80` | `80:D35B` | `80:D29D` | Ordinary slot loop. |
| `80:D3A0` | `B4 80 82` | encoded | `82:80B4` | `80:D39F` | Camera and display helper. |
| `80:F3D7` | `6B F4` | `80` | `80:F46B` | `80:D36F` | Ordinary pass, pool $F3CF, selector $04. |
| `80:F3D7` | `6B F4` | `80` | `80:F46B` | `80:D396` | Restricted pass, same word for negative activity. |
| `80:F46C` | `0A EF 81` | encoded | `81:EF0A` | `80:F46B` | Long controller call from the bank-$80 bridge. |
| `81:EF10` | `16 EF` | `81` | `81:EF16` | `81:EF0C` | Mode 0 initializes once. |
| `81:EF12` | `4F EF` | `81` | `81:EF4F` | `81:EF0C` | Mode 2 handles visibility and motion. |
| `81:EF14` | `66 EF` | `81` | `81:EF66` | `81:EF0C` | Mode 4 releases the slot. |
| `81:EF3E` | `B4 80 82` | encoded | `82:80B4` | `81:EF3D` | Initial display request. |
| `81:EF4B` | `07 8F 84` | encoded | `84:8F07` | `81:EF4A` | Sequence selection. |
| `81:EF56` | `B4 80 82` | encoded | `82:80B4` | `81:EF55` | Parity-gated display. |
| `81:EF62` | `74 81 82` | encoded | `82:8174` | `81:EF61` | Accelerate and integrate. |
| `81:EF67` | `98 83 82` | encoded | `82:8398` | `81:EF66` | Retire the effect. |
| `80:F9CD` | `81 AE 83` | encoded | `83:AE81` | `80:F9CC` | Long owner call. |
| `83:AE8F` | `95 AE` | `83` | `83:AE95` | `83:AE83` | Owner mode zero. |
| `83:AECE` | `D9 B0` | `83` | `83:B0D9` | `83:AECD` | Initialize a linked component. |
| `83:B0DE` | `B9 82 82` | encoded | `82:82B9` | `83:B0DD` | Allocate a $30-byte component in the other pool. |
| `80:F33C` | `6F F3` | `80` | `80:F36F` | `80:D358` | Component selector 3. |
| `80:F370` | `5B E1 81` | encoded | `81:E15B` | `80:F36F` | Controller for the linked component. |
| `81:E16E` | `74 E1` | `81` | `81:E174` | `81:E15D` | Initialize the linked slot. |
| `81:E170` | `9E E1` | `81` | `81:E19E` | `81:E15D` | Run the phase handler. |
| `81:E172` | `E0 E2` | `81` | `81:E2E0` | `81:E15D` | Notify the owner and emit fragments. |
| `81:E1CA` | `D4 E1` | `81` | `81:E1D4` | `81:E1A4` | Component phase byte 0. |
| `81:E1CC` | `3A E2` | `81` | `81:E23A` | `81:E1A4` | Component phase byte 2. |
| `81:E1CE` | `9A E2` | `81` | `81:E29A` | `81:E1A4` | Component phase byte 4. |
| `81:E1D0` | `3A E2` | `81` | `81:E23A` | `81:E1A4` | Component phase byte 6. |
| `81:E1D2` | `D4 E1` | `81` | `81:E1D4` | `81:E1A4` | Component phase byte 8. |
| `81:E1E0` | `43 9B 84` | encoded | `84:9B43` | `81:E1DF` | First contact test. |
| `81:E246` | `43 9B 84` | encoded | `84:9B43` | `81:E245` | Second contact test. |
| `81:E1FA` | `7F A3 84` | encoded | `84:A37F` | `81:E1F9` | Separate drop request. |
| `81:E2F1` | `D3 82 82` | encoded | `82:82D3` | `81:E2F0` | Allocate a fragment. |
| `81:E326` | `98 83 82` | encoded | `82:8398` | `81:E325` | Release the component. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `86:DBBC` | `035BBC` | `81:EF23`, `81:EF30` | 3 | 4 | 2 + 2 | 12 | Consecutive signed horizontal and upward 8.8 velocities for detached shield pieces. Each accepted child consumes one pair. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D293

Select the restricted pass when $1F17 is set.

```asm
; Source    M   X   Instruction       Interpretation
80:D293   8   8   LDX $1F17
80:D296   8   8   BEQ $80:D29D      ; Zero takes the ordinary loop at $D29D.
80:D298   8   8   JSR $D380         ; Nonzero selects $D380.
80:D29B   8   8   BRA $80:D2A0
```

### 80:D29D

Enter the ordinary pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D29D   8   8   JSR $D35B         ; Visit every occupied slot.
```

### 80:D35B

Scan 31 direct pages at $1928 through $1CE8, stride $20.

```asm
; Source    M   X   Instruction       Interpretation
80:D35B   8   8   REP #$20
80:D35D  16   8   LDA #$1928
80:D360  16   8   TCD               ; Set D to the current slot.
80:D361  16   8   SEP #$30
80:D363   8   8   LDA $00
80:D365   8   8   BEQ $80:D372      ; Skip only zero activity.
80:D367   8   8   LDA #$80
80:D369   8   8   TRB $0E           ; Clear the previous display request bit before updating.
80:D36B   8   8   LDA $0A
80:D36D   8   8   ASL A             ; Double the local selector as a byte index.
80:D36E   8   8   TAX
80:D36F   8   8   JSR ($F3CF,X)     ; Fetch a bank-$80 word from $F3CF + 2*ID and call the local bridge.
80:D372   8   8   REP #$21
80:D374  16   8   TDC
80:D375  16   8   ADC #$0020
80:D378  16   8   CMP #$1D08        ; The limit $1D08 is exclusive.
80:D37B  16   8   BCC $80:D360
80:D37D  16   8   SEP #$30
80:D37F   8   8   RTS
```

### 80:D380

The restricted pass calls controllers only when activity has bit 7 set.

```asm
; Source    M   X   Instruction       Interpretation
80:D380   8   8   REP #$20
80:D382  16   8   LDA #$1928
80:D385  16   8   TCD
80:D386  16   8   SEP #$30
80:D388   8   8   LDA $00
80:D38A   8   8   BEQ $80:D3A3
80:D38C   8   8   BPL $80:D39B      ; Positive slots skip the controller.
80:D38E   8   8   LDA #$80
80:D390   8   8   TRB $0E           ; Clear bit 7 on the dispatch path.
80:D392   8   8   LDA $0A
80:D394   8   8   ASL A
80:D395   8   8   TAX
80:D396   8   8   JSR ($F3CF,X)     ; Use the same program-bank word table as the ordinary pass.
80:D399   8   8   BRA $80:D3A3
```

### 80:D39B

Refresh a positive slot only if its saved display byte is negative.

```asm
; Source    M   X   Instruction       Interpretation
80:D39B   8   8   LDA $0E
80:D39D   8   8   BPL $80:D3A3      ; A nonnegative display byte suppresses refresh.
80:D39F   8   8   JSL $8280B4       ; Recheck the camera without advancing the controller.
80:D3A3   8   8   REP #$21
80:D3A5  16   8   TDC
80:D3A6  16   8   ADC #$0020
80:D3A9  16   8   CMP #$1D08        ; Same exclusive upper bound.
80:D3AC  16   8   BCC $80:D385
80:D3AE  16   8   SEP #$30
80:D3B0   8   8   RTS
```

### 80:F46B

Enter the long controller and unwind the caller's short return.

```asm
; Source    M   X   Instruction       Interpretation
80:F46B   8   8   JSL $81EF0A       ; The full three-byte operand selects $81:EF0A.
80:F46F   8   8   RTS
```

### 82:82D3

Search the $1928 pool for a slot with both activity and mode zero.

```asm
; Source    M   X   Instruction       Interpretation
82:82D3   8  16   REP #$30
82:82D5  16  16   LDX #$1928
82:82D8  16  16   LDA $0000,X       ; Read a word at offset zero.
82:82DB  16  16   BEQ $82:833B      ; Return the first free address in X.
82:82DD  16  16   TXA
82:82DE  16  16   CLC
82:82DF  16  16   ADC #$0020        ; Advance one $20-byte slot.
82:82E2  16  16   TAX
82:82E3  16  16   CPX #$1D08
82:82E6  16  16   BCC $82:82D8
82:82E8  16  16   SEP #$20
82:82EA   8  16   LDA #$01          ; Report exhaustion with A = 1, Z clear.
82:82EC   8  16   RTL
```

### 82:833B

Return a candidate, leaving allocation to the caller.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Force Z set, M8, X16. Y is intact.
82:833D   8  16   RTL
```

### 82:8398

Retire the current direct-page object.

```asm
; Source    M   X   Instruction       Interpretation
82:8398   8   8   REP #$20
82:839A  16   8   STZ $00           ; Clear the activity and mode pair.
82:839C  16   8   STZ $02           ; Clear offsets 2 and 3.
82:839E  16   8   STZ $0E           ; Clear both display bytes. Position fractions survive this helper.
82:83A0  16   8   SEP #$20
82:83A2   8   8   RTL
```

### 81:EF0A

Select one of three bank-$81 words by an even byte offset.

```asm
; Source    M   X   Instruction       Interpretation
81:EF0A   8   8   LDX $01           ; Read the local mode with X8.
81:EF0C   8   8   JSR ($EF10,X)     ; Call the word directly, without scaling or checking the offset.
81:EF0F   8   8   RTL
```

### 81:EF16

Initialize one velocity pair, then request display and a subtype-specific sequence.

```asm
; Source    M   X   Instruction       Interpretation
81:EF16   8   8   LDA #$02
81:EF18   8   8   STA $01           ; The next update executes mode 2.
81:EF1A   8   8   STZ $12           ; Use display selector zero.
81:EF1C   8   8   REP #$20
81:EF1E  16   8   LDA $0B           ; This word also reads +$0C. X8 discards the high byte after scaling.
81:EF20  16   8   ASL A
81:EF21  16   8   ASL A
81:EF22  16   8   TAX               ; Index = (4 * subtype) & $FF, selecting one pair in DBR $86.
81:EF23  16   8   LDA $DBBC,X       ; Little-endian horizontal words at $86:DBBC + 4*i are $0380, $0350 and $0300.
81:EF26  16   8   BIT $10           ; BIT in M16 sets V from +$11 bit 6.
81:EF28  16   8   BVC $81:EF2E      ; V clear keeps positive horizontal motion.
81:EF2A  16   8   EOR #$FFFF        ; Complement and increment to negate the initial X velocity.
81:EF2D  16   8   INC A
81:EF2E  16   8   STA $1A           ; Store signed 8.8 X velocity.
81:EF30  16   8   LDA $DBBE,X       ; Positive-up Y words at $86:DBBE + 4*i are $0397, $02F5 and $0221.
81:EF33  16   8   STA $1C           ; Store the initial Y velocity before gravity.
81:EF35  16   8   SEP #$20
81:EF37   8   8   STZ $1F           ; Clear the separate X decrement byte.
81:EF39   8   8   LDA #$28
81:EF3B   8   8   STA $1E           ; Set the Y decrement to 40 subpixels per update.
81:EF3D   8   8   JSL $8280B4       ; Request display at the spawn point. Ignore the returned display flag.
81:EF41   8   8   LDA #$02
81:EF43   8   8   STA $16           ; Set the sequence control byte to 2.
81:EF45   8   8   LDA #$0B
81:EF47   8   8   CLC
81:EF48   8   8   ADC $0B           ; Compute $0B, $0C or $0D for subtypes 0, 1 or 2.
81:EF4A   8   8   JSL $848F07       ; Select the sequence and return without integration.
81:EF4E   8   8   RTS
```

### 81:EF4F

Probe before motion on odd counter values. Both outcomes integrate once.

```asm
; Source    M   X   Instruction       Interpretation
81:EF4F   8   8   LDA $0B9C
81:EF52   8   8   LSR A             ; Move counter parity into carry.
81:EF53   8   8   BCC $81:EF61      ; Even values skip the camera test entirely.
81:EF55   8   8   JSL $8280B4       ; Check the old position.
81:EF59   8   8   LDA $0E
81:EF5B   8   8   BNE $81:EF61      ; Any nonzero display result keeps mode 2.
81:EF5D   8   8   LDA #$04
81:EF5F   8   8   STA $01           ; A failed test requests mode 4.
81:EF61   8   8   JSL $828174       ; Apply gravity and move even after requesting retirement.
81:EF65   8   8   RTS
```

### 81:EF66

Retire on the next actual dispatch.

```asm
; Source    M   X   Instruction       Interpretation
81:EF66   8   8   JSL $828398       ; Clear the direct page header and display pair.
81:EF6A   8   8   RTS
```

### 82:80B4

Unsigned translated camera tests cover relative integer X from -32 to 287 and Y from -16 to 239.

```asm
; Source    M   X   Instruction       Interpretation
82:80B4   8   8   REP #$20
82:80B6  16   8   SEC
82:80B7  16   8   LDA $05
82:80B9  16   8   SBC $1E4D         ; Subtract camera X.
82:80BC  16   8   CLC
82:80BD  16   8   ADC #$0020
82:80C0  16   8   CMP #$0140
82:80C3  16   8   BCS $82:80D4      ; Reject a translated X at least $0140.
82:80C5  16   8   SEC
82:80C6  16   8   LDA $08
82:80C8  16   8   SBC $1E50         ; Subtract camera Y.
82:80CB  16   8   CLC
82:80CC  16   8   ADC #$0010
82:80CF  16   8   CMP #$0100
82:80D2  16   8   BCC $82:80D9      ; Accept a translated Y below $0100.
82:80D4  16   8   SEP #$20
82:80D6   8   8   STZ $0E           ; Out of range clears the display byte.
82:80D8   8   8   RTL
```

### 82:80D9

Record the in-range result before display routing.

```asm
; Source    M   X   Instruction       Interpretation
82:80D9  16   8   SEP #$20
82:80DB   8   8   LDA #$81
82:80DD   8   8   STA $0E           ; Write $81.
82:80DF   8   8   SEP #$30
82:80E1   8   8   LDX $12
82:80E3   8   8   BPL $82:80E7
82:80E5   8   8   LDX #$0A
82:80E7   8   8   JMP ($80EA,X)     ; Dispatch on the display selector, with a negative selector replaced by $0A.
```

### 82:8174

Subtract two unsigned acceleration bytes separately from signed velocity words.

```asm
; Source    M   X   Instruction       Interpretation
82:8174   8   8   PHP
82:8175   8   8   REP #$20
82:8177  16   8   SEC
82:8178  16   8   LDA $1E
82:817A  16   8   AND #$00FF        ; Use only +$1E.
82:817D  16   8   SBC $1C
82:817F  16   8   EOR #$FFFF
82:8182  16   8   INC A
82:8183  16   8   STA $1C           ; Store VY minus gravity modulo $10000.
82:8185  16   8   SEC
82:8186  16   8   LDA $1F
82:8188  16   8   AND #$00FF        ; Use only +$1F.
82:818B  16   8   SBC $1A
82:818D  16   8   EOR #$FFFF
82:8190  16   8   INC A
82:8191  16   8   STA $1A           ; Store VX minus the horizontal decrement, zero here.
82:8193  16   8   BRA $82:820B      ; Continue to the signed position update.
```

### 82:820B

Integrate 24-bit positions with the low byte representing 1/256 pixel.

```asm
; Source    M   X   Instruction       Interpretation
82:820B  16   8   REP #$21
82:820D  16   8   LDA $04
82:820F  16   8   ADC $1A           ; Add the X velocity to the low word.
82:8211  16   8   STA $04
82:8213  16   8   SEP #$20
82:8215   8   8   LDA #$00
82:8217   8   8   BIT $1B
82:8219   8   8   BPL $82:821C      ; Negative VX needs sign extension.
82:821B   8   8   DEC A
82:821C   8   8   ADC $06           ; Include the low-word carry in the high byte.
82:821E   8   8   STA $06
82:8220   8   8   REP #$20
82:8222  16   8   SEC
82:8223  16   8   LDA $07
82:8225  16   8   SBC $1C           ; Subtract the positive-up Y velocity from screen Y.
82:8227  16   8   STA $07
82:8229  16   8   SEP #$20
82:822B   8   8   STZ $0000
82:822E   8   8   BIT $1D
82:8230   8   8   BPL $82:8235      ; Use $00 or $FF as the sign-extension byte.
82:8232   8   8   DEC $0000
82:8235   8   8   LDA $09
82:8237   8   8   SBC $0000         ; Propagate borrow to the high byte.
82:823A   8   8   STA $09
82:823C   8   8   PLP               ; Restore the entry status.
```

### 82:823D

Return to mode 2 after restoring M8 and X8.

```asm
; Source    M   X   Instruction       Interpretation
82:823D   8   8   RTL               ; The movement helper has completed this update.
```

### 80:801B

Establish the normal absolute data bank during startup.

```asm
; Source    M   X   Instruction       Interpretation
80:801B   8   8   LDA #$86          ; Push $86 as an eight-bit bank number.
80:801D   8   8   PHA
80:801E   8   8   PLB               ; Absolute velocity loads use DBR, unlike program-bank indirect calls.
```

### 84:8F07

Resolve a three-byte sequence family pointer using the byte at +$16.

```asm
; Source    M   X   Instruction       Interpretation
84:8F07   8   8   PHP
84:8F08   8   8   PHB
84:8F09   8   8   REP #$30
84:8F0B  16  16   STA $000E         ; Preserve the sequence argument.
84:8F0E  16  16   LDA $16
84:8F10  16  16   AND #$00FF
84:8F13  16  16   STA $000C
84:8F16  16  16   ASL A
84:8F17  16  16   CLC
84:8F18  16  16   ADC $000C
84:8F1B  16  16   TAX               ; X = three times the low byte of the family selector.
84:8F1C  16  16   LDA $AFA000,X
84:8F20  16  16   STA $14           ; Install the family base word from $AF:A000 + 3*family.
84:8F22  16  16   SEP #$20
84:8F24   8  16   LDA $AFA002,X
84:8F28   8  16   PHA
84:8F29   8  16   PLB               ; Switch DBR to the selected family bank.
84:8F2A   8  16   REP #$20
84:8F2C  16  16   LDA $000E
84:8F2F  16  16   AND #$00FF
84:8F32  16  16   ASL A             ; Double the original sequence byte as an index.
```

### 80:F9CC

Bridge for the upstream owner at word $80:F8F5.

```asm
; Source    M   X   Instruction       Interpretation
80:F9CC   8   8   JSL $83AE81       ; The first owner initializes a linked component.
80:F9D0   8   8   RTS
```

### 83:AE81

Use the upstream owner mode to reach its initialization.

```asm
; Source    M   X   Instruction       Interpretation
83:AE81   8   8   LDX $01
83:AE83   8   8   JSR ($AE8F,X)     ; Even byte offset in bank $83.
83:AE86   8   8   LDA $11
83:AE88   8   8   AND #$3F
83:AE8A   8   8   ORA $33
83:AE8C   8   8   STA $11           ; Fold orientation bits back into the attributes.
83:AE8E   8   8   RTL
```

### 83:AE95

Only the owner initializer leading to the linked component is shown.

```asm
; Source    M   X   Instruction       Interpretation
83:AE95   8   8   JSL $82827D       ; Set up the owner.
83:AE99   8   8   LDA #$08
83:AE9B   8   8   STA $27
83:AE9D   8   8   LDA #$03
83:AE9F   8   8   STA $26
83:AEA1   8   8   STA $38
83:AEA3   8   8   LDA #$02
83:AEA5   8   8   STA $12
83:AEA7   8   8   STA $02
83:AEA9   8   8   STZ $37           ; Start the component status at zero.
83:AEAB   8   8   STZ $2F
83:AEAD   8   8   REP #$20
83:AEAF  16   8   LDA #$C423
83:AEB2  16   8   STA $20
83:AEB4  16   8   LDX #$00
83:AEB6  16   8   LDA $0BAD
83:AEB9  16   8   CMP $05           ; Compare player X and owner X.
83:AEBB  16   8   BCC $83:AEBF
83:AEBD  16   8   LDX #$40
83:AEBF  16   8   STX $33           ; Record orientation.
83:AEC1  16   8   SEP #$20
83:AEC3   8   8   LDA #$40
83:AEC5   8   8   STA $1E
83:AEC7   8   8   LDA #$00
83:AEC9   8   8   JSL $848F07
83:AECD   8   8   JMP $B0D9         ; Tail-jump to the allocator path.
```

### 83:B0D9

Clear the forward link and try the $1628 pool.

```asm
; Source    M   X   Instruction       Interpretation
83:B0D9   8   8   STZ $34           ; Clear the link low byte.
83:B0DB   8   8   STZ $35           ; Clear its high byte.
83:B0DD   8   8   JSL $8282B9       ; Returns in M8/X16.
```

### 82:82B9

The component allocator searches $1628 through $18F8.

```asm
; Source    M   X   Instruction       Interpretation
82:82B9   8   8   REP #$30
82:82BB  16  16   LDX #$1628
82:82BE  16  16   LDA $0000,X
82:82C1  16  16   BEQ $82:833B      ; Found an empty header. Share the same Z-set return as the fragment allocator.
82:82C3  16  16   TXA
82:82C4  16  16   CLC
82:82C5  16  16   ADC #$0030        ; This pool has $30-byte slots.
82:82C8  16  16   TAX
82:82C9  16  16   CPX #$1928        ; Stop at $1928, where the fragment pool begins.
82:82CC  16  16   BCC $82:82BE
82:82CE  16  16   SEP #$20
82:82D0   8  16   LDA #$01          ; Fail with A = 1.
82:82D2   8  16   RTL
```

### 83:B0E1

Install selector $03 and link the two direct pages.

```asm
; Source    M   X   Instruction       Interpretation
83:B0E1   8  16   BNE $83:B104      ; Handle allocation failure separately.
83:B0E3   8  16   INC $0000,X       ; Activate the new slot.
83:B0E6   8  16   LDA #$03
83:B0E8   8  16   STA $000A,X       ; Use $F336/$03 in the $1628 pool.
83:B0EB   8  16   LDA $18
83:B0ED   8  16   STA $0018,X       ; Transfer the owner byte at +$18.
83:B0F0   8  16   REP #$20
83:B0F2  16  16   LDA $05
83:B0F4  16  16   STA $0005,X       ; Copy integer X.
83:B0F7  16  16   LDA $08
83:B0F9  16  16   STA $0008,X       ; Copy integer Y.
83:B0FC  16  16   TDC
83:B0FD  16  16   STA $0029,X       ; Store the current D as the component back-link.
83:B100  16  16   STX $34           ; Keep its address in the owner.
83:B102  16  16   BRA $83:B106      ; Arrive at $B106 with M16/X16.
```

### 83:B104

Flag allocation failure in the owner.

```asm
; Source    M   X   Instruction       Interpretation
83:B104   8  16   STA $37           ; A = 1 from the allocator. The forward link stays zero.
```

### 83:B106

Restore byte widths on both routes.

```asm
; Source    M   X   Instruction       Interpretation
83:B106  16  16   SEP #$30          ; M16/X16 on success, M8/X16 on failure. SEP has the same length on both.
83:B108   8   8   RTS
```

### 80:D354

Dispatch $1628-pool selectors independently of the $1928 pool.

```asm
; Source    M   X   Instruction       Interpretation
80:D354   8   8   LDA $0A
80:D356   8   8   ASL A
80:D357   8   8   TAX
80:D358   8   8   JMP ($F336,X)     ; Read a local program word at $F336 + 2*ID.
```

### 80:F36F

Enter the component controller.

```asm
; Source    M   X   Instruction       Interpretation
80:F36F   8   8   JSL $81E15B       ; Its mode 4 creates the smaller fragments.
80:F373   8   8   RTS
```

### 81:E15B

Dispatch the linked component, then inherit owner attributes.

```asm
; Source    M   X   Instruction       Interpretation
81:E15B   8   8   LDX $01
81:E15D   8   8   JSR ($E16E,X)     ; Mode 4 indexes the third word.
81:E160   8   8   REP #$10
81:E162   8  16   LDX $29           ; Recover the owner even after the mode handler returns.
81:E164   8  16   LDA $0011,X
81:E167   8  16   ORA $2C
81:E169   8  16   STA $11           ; Merge the parent attributes and local mask.
81:E16B   8  16   SEP #$10
81:E16D   8   8   RTL
```

### 81:E174

Initialize the component in mode 2 with eight health units.

```asm
; Source    M   X   Instruction       Interpretation
81:E174   8   8   LDA #$02
81:E176   8   8   STA $01           ; Advance to the parent-synchronized state.
81:E178   8   8   STZ $2B
81:E17A   8   8   LDA #$00
81:E17C   8   8   STA $2C
81:E17E   8   8   STZ $2D
81:E180   8   8   STZ $28
81:E182   8   8   STA $26
81:E184   8   8   LDA #$08
81:E186   8   8   STA $27           ; Set the health byte to eight.
81:E188   8   8   STZ $12
81:E18A   8   8   REP #$20
81:E18C  16   8   LDA #$D8AF
81:E18F  16   8   STA $20
81:E191  16   8   SEP #$20
81:E193   8   8   LDA #$02
81:E195   8   8   STA $16
81:E197   8   8   LDA #$01
81:E199   8   8   JSL $848F07       ; Set the initial component sequence.
81:E19D   8   8   RTS
```

### 81:E19E

After the phase routine, synchronize with the linked owner unless health is depleted.

```asm
; Source    M   X   Instruction       Interpretation
81:E19E   8   8   LDA #$00
81:E1A0   8   8   STA $2C
81:E1A2   8   8   LDX $02
81:E1A4   8   8   JSR ($E1CA,X)     ; Select one of the phase words at $E1CA.
81:E1A7   8   8   REP #$10
81:E1A9   8  16   LDX $29
81:E1AB   8  16   LDA $0002,X
81:E1AE   8  16   CMP $2B
81:E1B0   8  16   BEQ $81:E1B6      ; Skip phase reset if unchanged.
81:E1B2   8  16   STA $02
81:E1B4   8  16   STZ $03           ; Reset phase substate.
81:E1B6   8  16   STA $2B
81:E1B8   8  16   LDA $27
81:E1BA   8  16   AND #$7F          ; Mask off bit 7 before the depletion check.
81:E1BC   8  16   BEQ $81:E1C3      ; Zero leaves the requested retirement mode intact.
81:E1BE   8  16   LDA $0001,X
81:E1C1   8  16   STA $01           ; Otherwise copy the owner mode.
81:E1C3   8  16   SEP #$10
81:E1C5   8   8   JSL $8280B4       ; Refresh the current component.
81:E1C9   8   8   RTS
```

### 81:E1D4

One route to the fragment producer also calls the drop handler.

```asm
; Source    M   X   Instruction       Interpretation
81:E1D4   8   8   LDX $03
81:E1D6   8   8   JSR ($E214,X)     ; Run the local substate.
81:E1D9   8   8   LDA $30
81:E1DB   8   8   STA $2E
81:E1DD   8   8   STZ $30
81:E1DF   8   8   JSL $849B43       ; Evaluate contact.
81:E1E3   8   8   BEQ $81:E20B      ; Zero skips this response.
81:E1E5   8   8   LDA $2E
81:E1E7   8   8   STA $30
81:E1E9   8   8   LDA #$0E
81:E1EB   8   8   STA $2C
81:E1ED   8   8   LDA $27
81:E1EF   8   8   AND #$7F
81:E1F1   8   8   BNE $81:E1FE      ; Surviving health takes a different branch.
81:E1F3   8   8   LDA #$04
81:E1F5   8   8   STA $01           ; Set mode 4.
81:E1F7   8   8   LDA #$03
81:E1F9   8   8   JSL $84A37F       ; Request a drop with A = 3.
81:E1FD   8   8   RTS
```

### 81:E23A

The second depletion route goes directly to retirement.

```asm
; Source    M   X   Instruction       Interpretation
81:E23A   8   8   LDX $03
81:E23C   8   8   JSR ($E274,X)     ; Run the other substate group.
81:E23F   8   8   LDA $30
81:E241   8   8   STA $2E
81:E243   8   8   STZ $30
81:E245   8   8   JSL $849B43       ; Evaluate contact.
81:E249   8   8   BEQ $81:E26B      ; Zero skips this response.
81:E24B   8   8   LDA $2E
81:E24D   8   8   STA $30
81:E24F   8   8   LDA #$0E
81:E251   8   8   STA $2C
81:E253   8   8   LDA $27
81:E255   8   8   AND #$7F
81:E257   8   8   BNE $81:E25E      ; Branch away unless masked health is zero.
81:E259   8   8   LDA #$04
81:E25B   8   8   STA $01           ; Set mode 4 without the drop call here.
81:E25D   8   8   RTS
```

### 81:E2E0

Notify the owner, attempt three children, then release the component even on failure.

```asm
; Source    M   X   Instruction       Interpretation
81:E2E0   8   8   REP #$10
81:E2E2   8  16   LDX $29           ; Dereference the back-link without a null check.
81:E2E4   8  16   INC $0037,X       ; Increment the linked owner status first.
81:E2E7   8  16   STZ $0034,X       ; Clear both bytes of its forward link.
81:E2EA   8  16   STZ $0035,X
81:E2ED   8  16   LDY #$0002        ; Y16 starts at two.
81:E2F0   8  16   JSL $8282D3       ; Request the first free $20-byte slot, preserving Y.
81:E2F4   8  16   BNE $81:E323      ; Stop immediately if the pool is full. Earlier successes survive.
81:E2F6   8  16   INC $0000,X       ; Increment zero to one. The restricted pass will only refresh this positive slot.
81:E2F9   8  16   LDA #$04
81:E2FB   8  16   STA $000A,X       ; Set $F3CF/$04.
81:E2FE   8  16   TYA
81:E2FF   8  16   STA $000B,X       ; Write Y low as subtype, producing 2, 1, 0.
81:E302   8  16   LDA $11
81:E304   8  16   AND #$F0
81:E306   8  16   ORA $7F8300
81:E30A   8  16   STA $0011,X       ; Copy the upper attributes OR $7F8300.
81:E30D   8  16   LDA $18
81:E30F   8  16   STA $0018,X       ; Copy the component byte at +$18.
81:E312   8  16   REP #$20
81:E314  16  16   LDA $05
81:E316  16  16   STA $0005,X       ; Copy only integer X.
81:E319  16  16   LDA $08
81:E31B  16  16   STA $0008,X       ; Copy only integer Y.
81:E31E  16  16   SEP #$20
81:E320   8  16   DEY
81:E321   8  16   BPL $81:E2F0      ; Loop through zero until Y underflows.
81:E323   8  16   SEP #$10
81:E325   8   8   JSL $828398       ; No reservation, rollback or retry.
81:E329   8   8   RTS
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `docs/parity/native-code/x1/x1-drop-motion.md`
- `docs/parity/native-code/x1/x1-actor-planty.md`
- `XSharp/Engine/Entities/Enemies/Hoganmer/Hoganmer.cs`
- `tools/parity/test_x1_effect_tables.py`

## Open questions

- The zero placement count and immediate selector-store search do not exclude indirect or scripted producers. Fragment is a behavioral description. No visual identification or runtime timing measurement was attempted.
- The camera result at initialization does not itself cancel the slot. Invalid modes and out-of-range subtypes have no local bounds check. Only the verified producer gives the three velocity rows below.
- The CPU fixture exercises both directions and the display list submission. The fixture enters after shield depletion. Which hit selected each route, stale fractions in a live pool, display composition and equivalent managed breakup motion remain open.
