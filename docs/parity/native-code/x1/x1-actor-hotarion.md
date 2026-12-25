# X1 — Hotarion admission, light buffers and trail lifetime

X1 USA 1.0, SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. The regular $37 controller counts other occupied regular slots and separately arbitrates two window pairs. It chooses its facing once and advances six pixels per flight update. The trail is an independent small $30 object. On the first outside update the normal and closing light calls each publish a buffer, switching twice. Later zero-health updates still run flight and trail logic before closing. Ten type 3 rows in the checked stage 06 package have ID $37 and parameter zero. They use the original_object route and the X1 roster includes Hotarion. Placements do not establish live activation order. Reservation $40 programs channels seven and six, while $80 uses five and four. Each publication refreshes a 20-byte working list with two indirect edge buffers, then toggles the low selector bit even after failed entry. Each edge list resolves to the copied base, base plus 112 and base plus 224.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Hotarion direct page | +$01 | 1 | Body state table offset zero or two. The shared initializer selects two. | `87:A45F`, `87:A461`, `87:A4D2` |
| Hotarion direct page | +$0B | 1 | Direction for the light code replaces the placement subtype. Zero is left and one is right. | `87:A525`, `87:A560`, `87:A761`, `87:A837` |
| Hotarion direct page | +$1A | 2 | Signed horizontal speed in 1/256 pixel units. The two setup values are -1536 and +1536. | `87:A536`, `87:A551`, `87:A597` |
| Hotarion direct page | +$1C | 1 | Early exit flag. Rejection sets it to one after releasing the slot. | `87:A464`, `87:A4D6`, `87:A4EE` |
| Hotarion direct page | +$27 | 1 | Initial health two. Zero bypasses weapon effects on subsequent closing updates. | `87:A513`, `87:A46B`, `87:A487`, `87:A4B7` |
| Hotarion direct page | +$2F | 1 | Three flight updates per trail attempt. Reload is unconditional after the allocation call. | `87:A523`, `87:A59F`, `87:A5A2`, `87:A5AB` |
| Low WRAM | $1F2C | 1 | Raw shared ownership mask. Equality with $C0 rejects. Equality with $40 selects $80. Other admitted values select $40 and preserve existing bits. | `87:A4E0`, `87:A4F3`, `87:A501`, `87:A50E`, `87:A56D`, `87:A966`, `87:A969` |
| Hotarion direct page | +$2D | 1 | This actor owns pair $40 or $80 until the terminal release step. | `87:A4FC`, `87:A509`, `87:A5B5`, `87:A5EC`, `87:A6C0`, `87:A94F`, `87:A964` |
| Small trail slot $1928 + $20 times slot | +$02 | 1 | Lifetime in small-object updates. At most 29 include movement. | `87:A9D4`, `88:EA43` |
| Small trail slot $1928 + $20 times slot | +$0B | 1 | Selector one on entry, then parity bit for alternating visibility. | `87:A997`, `88:EA39`, `88:EA41`, `88:EA53` |
| Small trail slot $1928 + $20 times slot | +$1C | 2 | Initial signed upward velocity +256. The first gravity step leaves +240. | `87:A9CD`, `88:EA4B` |
| Small trail slot $1928 + $20 times slot | +$1E | 1 | Gravity step of 16 velocity units. | `87:A9D9`, `88:EA4B` |
| Hotarion direct page | +$02 | 1 | Light state byte. Valid table offsets are zero, two and four. The word list ends before code at $87:A5E6. | `87:A5AE`, `87:A5E6`, `87:A5E8`, `87:A6BE`, `87:A742` |
| Hotarion direct page | +$2B | 2 | Both bytes start clear. Each upload reads a word, selects its zero or nonzero buffer set, then toggles the low bit of the first byte. | `87:A569`, `87:A5F4`, `87:A649`, `87:A699`, `87:A69D` |
| Low WRAM | $0AA1 | 28 | First four channel descriptors, seven bytes each. The two pairs begin at $0AA1 and $0AAF. Offset zero enables a channel, one is its mode, two the port, three through five its list address and six the indirect bank. | `87:A5C8`, `87:A5D7`, `87:A955`, `87:A958`, `87:A95E`, `87:A961`, `80:8289`, `80:82B2` |
| Low WRAM | $0B22 | 40 | Two 20-byte working lists at $0B22 and $0B36, copied into $0AD2 and $0AE6 within a larger transfer. Each contains two ten-byte records, one per window boundary. | `87:A601`, `87:A627`, `87:A656`, `87:A67C`, `80:8413`, `80:8416`, `80:841C` |
| Control data in bank $86 | $D0CA | 28 | Pair templates, 14 bytes each. The first two channels use table pointers $00:0AD2 and $00:0ADC. The second pair uses $00:0AE6 and $00:0AF0. Their initial activation bytes are zero. | `87:A5BF`, `87:A5C8`, `87:A5CE`, `87:A5D7` |
| Control data in bank $86 | $D0E6 | 80 | Four 20-byte alternatives for the two pairs and two buffer choices. Each 10-byte edge list has three headers and little-endian indirect addresses at offsets one, four and seven. Those addresses advance by $70 and $E0 from the copied edge base. Byte nine is zero. | `87:A601`, `87:A627`, `87:A656`, `87:A67C` |
| WRAM bank $7F, extent including gaps | $D1FE | 2010 | Eight 225-byte edge payloads with a $FF-byte stride, ending at $D9D7 inclusive. The four left/right base pairs are D1FE/D2FD, D3FC/D4FB, D5FA/D6F9 and D7F8/D8F7. | `87:A60D`, `87:A619`, `87:A633`, `87:A63F`, `87:A662`, `87:A66E`, `87:A688`, `87:A694` |
| Low WRAM | $00C9 | 1 | Shadow control value. The terminal release clears this only if the global ownership byte becomes zero. | `87:A746`, `87:A970` |
| Hotarion direct page | +$03 | 1 | Zero selects normal curve updates. One freezes the curve and the vertical geometry during contraction. Successful phase-zero entry clears it. | `87:A6D5`, `87:A794`, `87:A7A8`, `87:A91E` |
| Hotarion direct page | +$1E | 1 | Unsigned vertex bias, 24 when moving left and 232 when moving right. | `87:A543`, `87:A55C`, `87:A6DF`, `87:A753` |
| Hotarion direct page | +$1F | 1 | Inset in pixels. Reset on entry and advanced in steps of 24 during the final one-row closure. Equality with 240 releases the pair. | `87:A734`, `87:A93C`, `87:A490`, `87:A4C0`, `87:A849`, `87:A884` |
| Hotarion direct page | +$34 | 2 | Vertex in screen coordinates, with direction-dependent clamp tests. The rasterizer uses the low byte. | `87:A6EB`, `87:A75F`, `87:A775`, `87:A784`, `87:A83D`, `87:A878` |
| Hotarion direct page | +$36 | 2 | Signed top row, ordinarily body Y minus camera top minus 24. During closure it advances independently by three while height is above one. | `87:A6F7`, `87:A7B8`, `87:A8E8`, `87:A947` |
| Hotarion direct page | +$38 | 1 | Clipped prefix count modulo 256. Initial entry and active refresh differ by one when the camera delta is nonnegative. | `87:A720`, `87:A7E2`, `87:A90D`, `87:A918` |
| Hotarion direct page | +$39 | 2 | Word tested for a top above the screen. Entry and refresh perform word stores, contraction uses the low byte. | `87:A6FE`, `87:A729`, `87:A7BF`, `87:A911`, `87:A91A`, `87:A802`, `87:A824` |
| Hotarion direct page | +$3B | 1 | Contour height in rows. Starting at 49, eight decrements reach one. Ten further clamped decrements reach the terminal inset if no reinitialization occurs. | `87:A738`, `87:A79C`, `87:A8DA`, `87:A927`, `87:A932` |
| Hotarion direct page | +$3C | 2 | Signed horizontal entry bias in pixels, +32 leftward or -32 rightward. The biased screen coordinate must be below 256 unsigned. | `87:A53B`, `87:A556`, `87:A6AC`, `87:A6B2` |
| Hotarion direct page | +$3E | 1 | Radius byte. Its initial value is zero on entry and twelve on an active refresh. In closing mode the radius is zero and both run updates are bypassed. | `87:A732`, `87:A79A`, `87:A920`, `87:A840`, `87:A87B` |
| Hotarion direct page | +$3F | 1 | Run countdown assigned from $86:D136. Y remains zero at the first seed fetch and advances only after a reload. | `87:A7FB`, `87:A85A`, `87:A873`, `87:A895`, `87:A8AE` |
| Low WRAM | $0002 | 1 | Transient row countdown loaded from actor height. Termination also requires a zero clip count. | `87:A73A`, `87:A7A0`, `87:A929`, `87:A934`, `87:A8B1`, `87:A8B9` |
| WRAM bank $7F, per row | $D000 and $D0FF | 1 | Each output row consists of one left and one right byte stored 255 addresses apart. The rasterizer writes the shared scratch region before the light dispatcher copies selected spans into dedicated buffers. | `87:A809`, `87:A810`, `87:A842`, `87:A84B`, `87:A87D`, `87:A886`, `87:A60D`, `87:A619` |
| Hotarion direct page | +$05 | 2 | Integer horizontal coordinate used to enter the active strip, position the vertex and place a trail. | `87:A6A9`, `87:A6DB`, `87:A74F`, `87:A9A2`, `87:A9B0` |
| Hotarion direct page | +$08 | 2 | Integer vertical coordinate sampled on light entry, active refresh and trail emission. | `87:A6ED`, `87:A7AE`, `87:A9BB` |
| Hotarion direct page | +$11 | 1 | Horizontal facing is bit six. Setup reads it once for flight and the trail copies the flags and mirrors its offset. | `87:A52B`, `87:A52D`, `87:A984`, `87:A986`, `87:A99A`, `87:A99C` |
| Hotarion direct page | +$28 | 1 | Weapon response index one. The adjacent health and contact-damage bytes each start at two. | `87:A517` |
| Hotarion direct page | +$20 | 2 | Contact descriptor offset $D0C6 within the normal data bank. It precedes the channel templates at $86:D0CA. | `87:A564`, `87:A567` |
| Low WRAM | $1E50 | 2 | Camera top in integer pixels. The vertical clipping calculation subtracts $1E6C from this word to derive the camera change. | `87:A6F0`, `87:A700`, `87:A704`, `87:A7C1`, `87:A7C5`, `87:A8EC`, `87:A8F0` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F961` | `DA FA` | `80` | `80:FADA` | `80:D55A` | Regular actor $37, 64-byte slot. |
| `80:FADB` | `5F A4 87` | encoded | `87:A45F` | `80:FADA` | Hotarion long entry. |
| `87:A4CE` | `D2 A4` | `87` | `87:A4D2` | `87:A461` | Phase zero initializes and checks availability. |
| `87:A4D0` | `97 A5` | `87` | `87:A597` | `87:A461` | Phase two moves and attempts trails. |
| `87:A470` | `43 9B 84` | encoded | `84:9B43` | `87:A46F` | Weapon overlap pass. |
| `87:A47C` | `AB A4 84` | encoded | `84:A4AB` | `87:A47B` | Shared destruction effect. |
| `87:A482` | `7F A3 84` | encoded | `84:A37F` | `87:A481` | Drop row selection. |
| `87:A48A` | `DA A8` | `87` | `87:A8DA` | `87:A489` | Closing step for zero health. |
| `87:A48D` | `AE A5 87` | encoded | `87:A5AE` | `87:A48C` | Publish after closure. |
| `87:A497` | `4F A9` | `87` | `87:A94F` | `87:A496` | Release windows at the terminal inset. |
| `87:A49A` | `87 83 82` | encoded | `82:8387` | `87:A499` | Rearm the placement. |
| `87:A4A8` | `AE A5 87` | encoded | `87:A5AE` | `87:A4A7` | Normal publication. |
| `87:A4B0` | `6E 80 82` | encoded | `82:806E` | `87:A4AF` | Extended camera bounds. |
| `87:A4BA` | `DA A8` | `87` | `87:A8DA` | `87:A4B9` | First outside closure. |
| `87:A4BD` | `AE A5 87` | encoded | `87:A5AE` | `87:A4BC` | Second publication at the retirement edge. |
| `87:A4D9` | `D0 A1 84` | encoded | `84:A1D0` | `87:A4D8` | Same-ID count excluding the current body. |
| `87:A528` | `D4 9E 87` | encoded | `87:9ED4` | `87:A527` | Initial integer facing comparison. |
| `87:A5A7` | `74 A9` | `87` | `87:A974` | `87:A5A6` | Cosmetic trail emission. |
| `87:A977` | `D3 82 82` | encoded | `82:82D3` | `87:A976` | Small-object allocation. |
| `80:F42F` | `3B F5` | `80` | `80:F53B` | `80:D36F` | Small-ID $30 dispatch word. |
| `80:F53C` | `33 EA 88` | encoded | `88:EA33` | `80:F53B` | Independent trail controller. |
| `88:EA4C` | `E8 81 82` | encoded | `82:81E8` | `88:EA4B` | Gravity and displacement for the independent trail. |
| `88:EA60` | `98 83 82` | encoded | `82:8398` | `88:EA5F` | Clear this unlinked small object. |
| `87:A5E0` | `A1 A6` | `87` | `87:A6A1` | `87:A5E8` | Offset zero tests entry. |
| `87:A5E2` | `40 A7` | `87` | `87:A740` | `87:A5E8` | Offset two activates the color-window control. |
| `87:A5E4` | `4D A7` | `87` | `87:A74D` | `87:A5E8` | Offset four refreshes the light geometry. |
| `87:A73E` | `F6 A7` | `87` | `87:A7F6` | `87:A73D` | Common edge generator called by the phase or collapse step. |
| `87:A7F0` | `F6 A7` | `87` | `87:A7F6` | `87:A7EF` | Common edge generator called by the phase or collapse step. |
| `87:A94C` | `F6 A7` | `87` | `87:A7F6` | `87:A94B` | Common edge generator called by the phase or collapse step. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D556

Regular actor dispatch after the byte-width setup.

```asm
; Source    M   X   Instruction       Interpretation
80:D556   8   8   LDA $0A           ; Read the current slot ID.
80:D558   8   8   ASL A             ; Double $37 to $6E.
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; Select the program-bank word at $80:F8F3 plus $6E.
```

### 80:FADA

Bridge regular ID $37 into bank $87.

```asm
; Source    M   X   Instruction       Interpretation
80:FADA   8   8   JSL $87A45F       ; Call the body with the selected actor as direct page.
80:FADE   8   8   RTS               ; Return to the regular scan.
```

### 87:A45F

Dispatch before testing health, including during closure.

```asm
; Source    M   X   Instruction       Interpretation
87:A45F   8   8   LDX $01           ; Use the phase byte as an even offset.
87:A461   8   8   JSR ($A4CE,X)     ; Select admission or flight.
87:A464   8   8   LDA $1C           ; Read the early-exit latch. A rejected claim leaves word indices but uses only byte A after return.
87:A466   8   8   BEQ $87:A46B      ; Accepted claims continue to health processing.
87:A468   8   8   JMP $A4CD         ; Skip contact and all window work on rejection.
```

### 87:A46B

An already depleted body bypasses the one-time hit effects.

```asm
; Source    M   X   Instruction       Interpretation
87:A46B   8   8   LDA $27
87:A46D   8   8   BEQ $87:A485      ; Existing zero health skips the weapon scanner, explosion and item roll.
87:A46F   8   8   JSL $849B43       ; Run the shared weapon scan.
87:A473   8   8   BEQ $87:A4A3      ; No accepted hit enters the normal contact path.
87:A475   8   8   LDA $27
87:A477   8   8   AND #$7F          ; Test the low seven health bits.
87:A479   8   8   BNE $87:A4A1      ; Remaining health also continues normally.
87:A47B   8   8   JSL $84A4AB       ; Request the common destruction effect on this lethal transition.
87:A47F   8   8   LDA #$01
87:A481   8   8   JSL $84A37F       ; Select drop row one.
87:A485   8   8   LDA #$00
87:A487   8   8   STA $27           ; Leave zero health for later closing updates.
87:A489   8   8   JSR $A8DA         ; Collapse and rasterize before the light service.
87:A48C   8   8   JSL $87A5AE       ; One light call on this path.
87:A490   8   8   LDA $1F
87:A492   8   8   CMP #$F0
87:A494   8   8   BNE $87:A49F      ; Wait until the inset is exactly 240.
87:A496   8   8   JSR $A94F         ; Release this window pair.
87:A499   8   8   JSL $828387       ; Release the placement and clear the regular slot. Returns with word indices.
```

### 87:A49D

Normalize the deletion result.

```asm
; Source    M   X   Instruction       Interpretation
87:A49D   8  16   SEP #$10          ; Restore byte indices after linked-slot retirement.
```

### 87:A49F

Closing return.

```asm
; Source    M   X   Instruction       Interpretation
87:A49F   8   8   BRA $87:A4CD      ; Bypass the normal path.
```

### 87:A4A1

Nonfatal hit continuation.

```asm
; Source    M   X   Instruction       Interpretation
87:A4A1   8   8   BRA $87:A4A3      ; The branch lands at the ordinary contact call.
```

### 87:A4A3

The first out-of-bounds pass publishes twice without repeating movement.

```asm
; Source    M   X   Instruction       Interpretation
87:A4A3   8   8   JSL $849B03       ; Check body contact.
87:A4A7   8   8   JSL $87A5AE       ; Publish before the camera test.
87:A4AB   8   8   JSL $8280B4       ; Run the shared presentation pass.
87:A4AF   8   8   JSL $82806E       ; The shared test retains relative X from -64 through 319 and Y from -64 through 287 using biased word comparisons.
87:A4B3   8   8   BCC $87:A4CD      ; Carry clear keeps the body active.
87:A4B5   8   8   LDA #$00
87:A4B7   8   8   STA $27           ; Outside sets health to zero without weapon-death effects.
87:A4B9   8   8   JSR $A8DA         ; Apply one collapse step and rasterize.
87:A4BC   8   8   JSL $87A5AE       ; Publish a second time in the same update.
87:A4C0   8   8   LDA $1F
87:A4C2   8   8   CMP #$F0
87:A4C4   8   8   BNE $87:A4CD      ; Leave the slot until the inset reaches $F0.
87:A4C6   8   8   JSR $A94F         ; Clear the window reservation.
87:A4C9   8   8   JSL $828387       ; Release the linked slot.
```

### 87:A4CD

Return to the regular object veneer.

```asm
; Source    M   X   Instruction       Interpretation
87:A4CD   8   8   RTL               ; No width-sensitive operands. Direct deletion or rejection can leave word indices.
```

### 87:A4D2

Two admission tests precede selection of the window pair.

```asm
; Source    M   X   Instruction       Interpretation
87:A4D2   8   8   JSL $82827D       ; The shared initializer sets phase two and clears motion.
87:A4D6   8   8   STZ $1C           ; Reset the rejection latch.
87:A4D8   8   8   JSL $84A1D0       ; Count other occupied same-ID slots in bytes of a word list.
87:A4DC   8   8   CPY #$04
87:A4DE   8   8   BPL $87:A4E7      ; Y ranges from zero to 28 for the fourteen other slots. Four bytes mean two matches, sufficient to reject.
87:A4E0   8   8   LDA $1F2C
87:A4E3   8   8   CMP #$C0
87:A4E5   8   8   BNE $87:A4F3      ; The non-equal case proceeds. An exact $C0 rejects.
87:A4E7   8   8   NOP
87:A4E8   8   8   JSL $828387       ; Release this claim, returning word indices.
```

### 87:A4EC

Reject admission after clearing the slot.

```asm
; Source    M   X   Instruction       Interpretation
87:A4EC   8  16   LDA #$01
87:A4EE   8  16   STA $1C           ; Set the latch so the outer body does no more work.
87:A4F0   8  16   JMP $A596         ; Use the same RTS as successful setup.
```

### 87:A4F3

Reserve pair $40 on the default path and branch to pair $80 for an exact prior mask of $40.

```asm
; Source    M   X   Instruction       Interpretation
87:A4F3   8   8   LDA $1F2C
87:A4F6   8   8   CMP #$40
87:A4F8   8   8   BEQ $87:A507      ; The sole exact $40 case selects the other pair.
87:A4FA   8   8   LDA #$40
87:A4FC   8   8   STA $2D           ; Record the first mask in the actor.
87:A4FE   8   8   ORA $1F2C
87:A501   8   8   STA $1F2C         ; OR it into the current ownership byte.
87:A504   8   8   JMP $A511         ; Continue into common setup.
```

### 87:A507

Initialize the second pair or continue shared setup, then choose direction once.

```asm
; Source    M   X   Instruction       Interpretation
87:A507   8   8   LDA #$80
87:A509   8   8   STA $2D           ; Use pair $80 when the prior value was exactly $40.
87:A50B   8   8   ORA $1F2C
87:A50E   8   8   STA $1F2C         ; Commit the combined mask.
87:A511   8   8   LDA #$02
87:A513   8   8   STA $27           ; Set health to two.
87:A515   8   8   LDA #$01
87:A517   8   8   STA $28           ; Weapon response row one.
87:A519   8   8   LDA #$02
87:A51B   8   8   STA $26           ; Contact damage two.
87:A51D   8   8   LDA #$04
87:A51F   8   8   STA $12           ; Set presentation index four.
87:A521   8   8   LDA #$03
87:A523   8   8   STA $2F           ; Three flight updates until the first attempt.
87:A525   8   8   STZ $0B           ; Discard the placement byte.
87:A527   8   8   JSL $879ED4       ; Compare integer player X with actor X to choose facing.
87:A52B   8   8   LDA $11
87:A52D   8   8   AND #$40
87:A52F   8   8   BNE $87:A54C      ; Facing bit six selects positive motion.
87:A531   8   8   REP #$20
87:A533  16   8   LDA #$FA00
87:A536  16   8   STA $1A           ; Store -1536 in 1/256 pixel units.
87:A538  16   8   LDA #$0020
87:A53B  16   8   STA $3C           ; Use +32 for entry.
87:A53D  16   8   STZ $36           ; Clear the vertical window origin word.
87:A53F  16   8   SEP #$20
87:A541   8   8   LDA #$18
87:A543   8   8   STA $1E           ; Use +24 for the vertex.
87:A545   8   8   LDA #$0C
87:A547   8   8   STA $3E           ; Initialize radius to twelve.
87:A549   8   8   JMP $A562         ; Join common descriptor setup.
```

### 87:A54C

Positive motion parameters and shared contact setup.

```asm
; Source    M   X   Instruction       Interpretation
87:A54C   8   8   REP #$20
87:A54E  16   8   LDA #$0600
87:A551  16   8   STA $1A           ; Store +1536 in 1/256 pixel units.
87:A553  16   8   LDA #$FFE0
87:A556  16   8   STA $3C           ; Entry offset is -32.
87:A558  16   8   SEP #$20
87:A55A   8   8   LDA #$E8
87:A55C   8   8   STA $1E           ; Vertex offset byte $E8 is zero-extended to 232 by the light code.
87:A55E   8   8   LDA #$01
87:A560   8   8   STA $0B           ; Direction flag one replaces the source parameter.
87:A562   8   8   REP #$20
87:A564  16   8   LDA #$D0C6
87:A567  16   8   STA $20           ; Store contact descriptor offset $D0C6.
87:A569  16   8   STZ $2B           ; Clear both bytes of the alternating-buffer selector.
87:A56B  16   8   SEP #$20
87:A56D   8   8   LDA $1F2C
87:A570   8   8   BEQ $87:A590      ; An empty mask bypasses port setup.
87:A572   8   8   CMP #$40
87:A574   8   8   BEQ $87:A588      ; A single first pair disables the opposite window.
87:A576   8   8   CMP #$80
87:A578   8   8   BEQ $87:A57D      ; A single second pair disables the first window.
87:A57A   8   8   JMP $A590         ; Leave both windows alone for the combined mask.
```

### 87:A57D

Mask $80 disables the first window.

```asm
; Source    M   X   Instruction       Interpretation
87:A57D   8   8   LDA #$FF
87:A57F   8   8   STA $2126         ; Write $FF to the left boundary.
87:A582   8   8   STZ $2127         ; Write zero to the right boundary.
87:A585   8   8   JMP $A590         ; Join selector setup.
```

### 87:A588

Mask $40 disables the second window.

```asm
; Source    M   X   Instruction       Interpretation
87:A588   8   8   LDA #$FF
87:A58A   8   8   STA $2128         ; Write $FF to its left boundary.
87:A58D   8   8   STZ $2129         ; Write zero to its right boundary.
87:A590   8   8   LDA #$00
87:A592   8   8   JSL $848F07       ; Initialize selector zero.
```

### 87:A596

Admission return.

```asm
; Source    M   X   Instruction       Interpretation
87:A596   8   8   RTS               ; A rejected claim can arrive with word indices. RTS has no width-dependent operand.
```

### 87:A597

After setup, move once and count every flight update toward the trail.

```asm
; Source    M   X   Instruction       Interpretation
87:A597   8   8   JSL $82823E       ; Apply only horizontal velocity, including while health is zero.
87:A59B   8   8   JSL $848EEA       ; Advance body animation once.
87:A59F   8   8   LDA $2F
87:A5A1   8   8   DEC A
87:A5A2   8   8   STA $2F           ; Save the decremented trail timer.
87:A5A4   8   8   BNE $87:A5AD      ; A nonzero count skips emission.
87:A5A6   8   8   JSR $A974         ; Attempt to reserve one small slot.
87:A5A9   8   8   LDA #$03
87:A5AB   8   8   STA $2F           ; Reload three even when there was no slot.
87:A5AD   8   8   RTS
```

### 84:A1D0

Compute the admission count over the regular pool.

```asm
; Source    M   X   Instruction       Interpretation
84:A1D0   8   8   REP #$30
84:A1D2  16  16   LDY #$0000        ; Initialize the list length to zero.
84:A1D5  16  16   LDX #$0E68
84:A1D8  16  16   LDA $0000,X
84:A1DB  16  16   BEQ $84:A1F7      ; A zero first word means free.
84:A1DD  16  16   SEP #$20
84:A1DF   8  16   LDA $000A,X
84:A1E2   8  16   CMP $0A           ; Compare the candidate ID with this actor.
84:A1E4   8  16   REP #$20
84:A1E6  16  16   BNE $84:A1F7      ; Ignore a different ID.
84:A1E8  16  16   TXA
84:A1E9  16  16   STA $0000,Y       ; Store a matching slot address in scratch.
84:A1EC  16  16   TDC
84:A1ED  16  16   STA $002C         ; Save the caller direct page.
84:A1F0  16  16   CPX $002C
84:A1F3  16  16   BEQ $84:A1F7      ; Exclude the caller from the list length.
84:A1F5  16  16   INY               ; Two increments per accepted address.
84:A1F6  16  16   INY
84:A1F7  16  16   TXA
84:A1F8  16  16   CLC
84:A1F9  16  16   ADC #$0040        ; Stride $40 from $0E68.
84:A1FC  16  16   TAX
84:A1FD  16  16   CMP #$1228
84:A200  16  16   BCC $84:A1D8      ; Stop before $1228 after fifteen slots.
84:A202  16  16   SEP #$30          ; Return the byte offset in byte Y.
84:A204   8   8   RTL
```

### 87:A974

Obtain a small slot and mirror the horizontal trail offset.

```asm
; Source    M   X   Instruction       Interpretation
87:A974   8   8   REP #$10          ; Use a word index for the 32-byte records.
87:A976   8  16   JSL $8282D3       ; Search the small pool.
87:A97A   8  16   BNE $87:A9DC      ; A full pool bypasses all writes and reaches width restoration.
87:A97C   8  16   INC $0000,X       ; Activate the vacant record.
87:A97F   8  16   LDA #$30
87:A981   8  16   STA $000A,X       ; Install small actor $30.
87:A984   8  16   LDA $11
87:A986   8  16   STA $0011,X       ; Copy facing and flags.
87:A989   8  16   LDA $7F8255
87:A98D   8  16   STA $0018,X       ; Use the resource entry read at $7F:8255.
87:A990   8  16   LDA $16
87:A992   8  16   STA $0016,X       ; Copy the parent assembly.
87:A995   8  16   LDA #$01
87:A997   8  16   STA $000B,X       ; Pass selector one in the child parameter.
87:A99A   8  16   LDA $11
87:A99C   8  16   AND #$40
87:A99E   8  16   BNE $87:A9AE      ; Test body bit six.
87:A9A0   8  16   REP #$20
87:A9A2  16  16   LDA $05
87:A9A4  16  16   CLC
87:A9A5  16  16   ADC #$0010
87:A9A8  16  16   STA $0005,X       ; Leftward motion puts the trail 16 pixels to the right.
87:A9AB  16  16   JMP $A9B9         ; Join vertical setup.
```

### 87:A9AE

Finish the independent trail record. No parent link is written.

```asm
; Source    M   X   Instruction       Interpretation
87:A9AE   8  16   REP #$20
87:A9B0  16  16   LDA $05
87:A9B2  16  16   SEC
87:A9B3  16  16   SBC #$0010
87:A9B6  16  16   STA $0005,X       ; Rightward motion puts the trail 16 pixels to the left.
87:A9B9  16  16   REP #$20
87:A9BB  16  16   LDA $08
87:A9BD  16  16   CLC
87:A9BE  16  16   ADC #$000D
87:A9C1  16  16   STA $0008,X       ; Copy the integer body Y plus 13.
87:A9C4  16  16   LDA #$0000
87:A9C7  16  16   STA $001A,X       ; Clear horizontal speed.
87:A9CA  16  16   LDA #$0100
87:A9CD  16  16   STA $001C,X       ; Initial upward speed is 256 in 1/256 pixel units.
87:A9D0  16  16   SEP #$20
87:A9D2   8  16   LDA #$1E
87:A9D4   8  16   STA $0002,X       ; Lifetime begins at 30.
87:A9D7   8  16   LDA #$10
87:A9D9   8  16   STA $001E,X       ; Gravity decrement is 16.
87:A9DC   8  16   SEP #$30          ; Restore byte widths for both success and failure.
87:A9DE   8   8   RTS
```

### 82:82D3

Find a free word in the 31-slot small pool.

```asm
; Source    M   X   Instruction       Interpretation
82:82D3   8  16   REP #$30          ; Widen A and indices.
82:82D5  16  16   LDX #$1928        ; First record.
82:82D8  16  16   LDA $0000,X
82:82DB  16  16   BEQ $82:833B      ; Zero first word branches to the success exit.
82:82DD  16  16   TXA
82:82DE  16  16   CLC
82:82DF  16  16   ADC #$0020        ; Stride is 32.
82:82E2  16  16   TAX
82:82E3  16  16   CPX #$1D08
82:82E6  16  16   BCC $82:82D8      ; Stop before $1D08.
82:82E8  16  16   SEP #$20
82:82EA   8  16   LDA #$01          ; Return nonzero on failure, retaining word X.
82:82EC   8  16   RTL
```

### 82:833B

Shared allocation success.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Set Z and narrow A without narrowing the slot pointer.
82:833D   8  16   RTL
```

### 80:D367

Ordinary small-slot dispatch after activity and width checks.

```asm
; Source    M   X   Instruction       Interpretation
80:D367   8   8   LDA #$80
80:D369   8   8   TRB $0E           ; Clear the high draw flag before stepping the slot.
80:D36B   8   8   LDA $0A           ; Read the small ID.
80:D36D   8   8   ASL A             ; Double $30 to obtain $60.
80:D36E   8   8   TAX
80:D36F   8   8   JSR ($F3CF,X)     ; Program-bank word at $F3CF plus $60 points to the trail veneer.
```

### 80:F53B

Small-ID $30 entry.

```asm
; Source    M   X   Instruction       Interpretation
80:F53B   8   8   JSL $88EA33       ; Long call to the trail update.
80:F53F   8   8   RTS               ; Resume the small-object pass.
```

### 88:EA33

A trail advances at most 29 times and only tests visibility on alternating updates.

```asm
; Source    M   X   Instruction       Interpretation
88:EA33   8   8   LDA $01
88:EA35   8   8   BNE $88:EA43      ; Skip initialization for an established trail.
88:EA37   8   8   INC $01           ; Mark setup complete.
88:EA39   8   8   LDA $0B
88:EA3B   8   8   JSL $848F07       ; Use the incoming selector byte.
88:EA3F   8   8   LDA #$01
88:EA41   8   8   STA $0B           ; Initialize the toggle to one.
88:EA43   8   8   DEC $02           ; Decrement on the first update too.
88:EA45   8   8   BEQ $88:EA5F      ; At zero retire without another motion update.
88:EA47   8   8   JSL $848EEA       ; Advance the child animation.
88:EA4B   8   8   JSL $8281E8       ; Apply gravity before displacement.
88:EA4F   8   8   LDA $0B
88:EA51   8   8   EOR #$01
88:EA53   8   8   STA $0B           ; Toggle bit zero. The first update writes zero.
88:EA55   8   8   BEQ $88:EA63      ; Alternating zero skips the presentation test.
88:EA57   8   8   JSL $8280B4       ; Try presentation only on the other updates.
88:EA5B   8   8   LDA $0E
88:EA5D   8   8   BNE $88:EA63      ; A nonzero result at +$0E retains the trail.
88:EA5F   8   8   JML $828398       ; Clear the slot directly without a linked placement release.
```

### 88:EA63

Retained trail return.

```asm
; Source    M   X   Instruction       Interpretation
88:EA63   8   8   RTL               ; Resume the small-ID veneer.
```

### 87:A5AE

An entry attempt refreshes one pair of inactive HDMA descriptors.

```asm
; Source    M   X   Instruction       Interpretation
87:A5AE   8   8   LDX $02
87:A5B0   8   8   BNE $87:A5DD      ; Nonzero phases reuse the installed channels.
87:A5B2   8   8   PHB               ; Save the data bank before copying the two channel descriptors.
87:A5B3   8   8   REP #$30          ; Use word count and indices.
87:A5B5  16  16   LDA $2D
87:A5B7  16  16   AND #$00FF        ; Mask the actor field to a byte.
87:A5BA  16  16   CMP #$0040
87:A5BD  16  16   BNE $87:A5CE      ; The second pair uses its own template.
87:A5BF  16  16   LDX #$D0CA        ; Source $86:D0CA consists of two seven-byte channel descriptors.
87:A5C2  16  16   LDY #$0AA1        ; Install in the first two slots at $00:0AA1.
87:A5C5  16  16   LDA #$000D
87:A5C8  16  16   MVN $86,$00       ; MVN copies A plus one, here 14 bytes, from $86 to $00.
87:A5CB  16  16   JMP $A5DA         ; Rejoin the restore sequence.
```

### 87:A5CE

Install the second pair, or rejoin the first-pair path.

```asm
; Source    M   X   Instruction       Interpretation
87:A5CE  16  16   LDX #$D0D8        ; Second template starts at $86:D0D8.
87:A5D1  16  16   LDY #$0AAF        ; Use the next two seven-byte descriptors at $00:0AAF.
87:A5D4  16  16   LDA #$000D
87:A5D7  16  16   MVN $86,$00       ; Copy 14 bytes.
87:A5DA  16  16   SEP #$30          ; Normalize both widths.
87:A5DC   8   8   PLB               ; Restore DB before calling the phase handler.
87:A5DD   8   8   JMP $A5E6         ; Nonzero phases enter directly here, bypassing the template copy.
```

### 87:A5E6

Run one light phase, then publish the first pair with its zero buffer selected.

```asm
; Source    M   X   Instruction       Interpretation
87:A5E6   8   8   LDX $02           ; Reload the phase after any block move.
87:A5E8   8   8   JSR ($A5E0,X)     ; Use offsets zero, two or four. Even a rejected entry returns to the copy sequence.
87:A5EB   8   8   PHB               ; Preserve DB across the publication copies.
87:A5EC   8   8   LDA $2D
87:A5EE   8   8   CMP #$40
87:A5F0   8   8   BNE $87:A647      ; Other lane uses a different working list.
87:A5F2   8   8   REP #$30
87:A5F4  16  16   LDA $2B           ; Read both bytes of the selector cleared at initialization.
87:A5F6  16  16   BNE $87:A61E      ; Nonzero selector chooses the other pair of edge buffers.
87:A5F8  16  16   LDX #$D0E6
87:A5FB  16  16   LDY #$0B22
87:A5FE  16  16   LDA #$0013
87:A601  16  16   MVN $86,$00       ; Copy 20 bytes from $86:D0E6 to the working list at $00:0B22.
87:A604  16  16   LDX #$D000
87:A607  16  16   LDY #$D1FE
87:A60A  16  16   LDA #$00E0
87:A60D  16  16   MVN $7F,$7F       ; Copy 225 bytes from $7F:D000 to $7F:D1FE.
87:A610  16  16   LDX #$D0FF
87:A613  16  16   LDY #$D2FD
87:A616  16  16   LDA #$00E0
87:A619  16  16   MVN $7F,$7F       ; Copy 225 bytes from $7F:D0FF to $7F:D2FD.
87:A61C  16  16   BRA $87:A642      ; Finish this lane.
```

### 87:A61E

First pair, alternate buffer.

```asm
; Source    M   X   Instruction       Interpretation
87:A61E  16  16   LDX #$D0FA
87:A621  16  16   LDY #$0B22
87:A624  16  16   LDA #$0013
87:A627  16  16   MVN $86,$00       ; Replace the same 20-byte list with the template at $86:D0FA.
87:A62A  16  16   LDX #$D000
87:A62D  16  16   LDY #$D3FC
87:A630  16  16   LDA #$00E0
87:A633  16  16   MVN $7F,$7F       ; Publish the left edge at $7F:D3FC.
87:A636  16  16   LDX #$D0FF
87:A639  16  16   LDY #$D4FB
87:A63C  16  16   LDA #$00E0
87:A63F  16  16   MVN $7F,$7F       ; Publish the right edge at $7F:D4FB.
87:A642  16  16   SEP #$30
87:A644   8   8   JMP $A697         ; Converge on the buffer toggle.
```

### 87:A647

Second pair, zero buffer.

```asm
; Source    M   X   Instruction       Interpretation
87:A647   8   8   REP #$30
87:A649  16  16   LDA $2B
87:A64B  16  16   BNE $87:A673      ; Test the same word-sized selector for this actor.
87:A64D  16  16   LDX #$D10E
87:A650  16  16   LDY #$0B36
87:A653  16  16   LDA #$0013
87:A656  16  16   MVN $86,$00       ; Copy the template at $86:D10E to $00:0B36.
87:A659  16  16   LDX #$D000
87:A65C  16  16   LDY #$D5FA
87:A65F  16  16   LDA #$00E0
87:A662  16  16   MVN $7F,$7F       ; Publish the left edge at $7F:D5FA.
87:A665  16  16   LDX #$D0FF
87:A668  16  16   LDY #$D6F9
87:A66B  16  16   LDA #$00E0
87:A66E  16  16   MVN $7F,$7F       ; Publish the right edge at $7F:D6F9.
87:A671  16  16   BRA $87:A697      ; Join the shared toggle.
```

### 87:A673

Second pair, alternate buffer.

```asm
; Source    M   X   Instruction       Interpretation
87:A673  16  16   LDX #$D122
87:A676  16  16   LDY #$0B36
87:A679  16  16   LDA #$0013
87:A67C  16  16   MVN $86,$00       ; Copy the template at $86:D122 to $00:0B36.
87:A67F  16  16   LDX #$D000
87:A682  16  16   LDY #$D7F8
87:A685  16  16   LDA #$00E0
87:A688  16  16   MVN $7F,$7F       ; Publish the left edge at $7F:D7F8.
87:A68B  16  16   LDX #$D0FF
87:A68E  16  16   LDY #$D8F7
87:A691  16  16   LDA #$00E0
87:A694  16  16   MVN $7F,$7F       ; Publish the right edge at $7F:D8F7.
```

### 87:A697

One toggle per light call, independent of whether a new image was rasterized.

```asm
; Source    M   X   Instruction       Interpretation
87:A697  16  16   SEP #$30          ; Normalize widths. The first pair already narrowed them at $87:A642.
87:A699   8   8   LDA $2B
87:A69B   8   8   EOR #$01          ; Toggle bit zero.
87:A69D   8   8   STA $2B           ; Write the low byte only. Two invocations in the same body update restore the previous selector.
87:A69F   8   8   PLB               ; Restore the original DB after MVN changed it.
87:A6A0   8   8   RTL
```

### 87:A94F

Release the first pair at the terminal inset.

```asm
; Source    M   X   Instruction       Interpretation
87:A94F   8   8   LDA $2D
87:A951   8   8   CMP #$40
87:A953   8   8   BNE $87:A95E      ; Use the alternate pair for any reservation other than $40.
87:A955   8   8   STZ $0AA1         ; Disable channel seven.
87:A958   8   8   STZ $0AA8         ; Disable channel six.
87:A95B   8   8   JMP $A964         ; Continue to global ownership cleanup.
```

### 87:A95E

Release second-pair descriptors and clear only this actor mask.

```asm
; Source    M   X   Instruction       Interpretation
87:A95E   8   8   STZ $0AAF         ; Disable channel five.
87:A961   8   8   STZ $0AB6         ; Disable channel four.
87:A964   8   8   LDA $2D
87:A966   8   8   TRB $1F2C         ; Clear only the bits in the reservation byte using TRB.
87:A969   8   8   LDA $1F2C
87:A96C   8   8   BNE $87:A973      ; Skip the shadow reset when any shared bit remains set.
87:A96E   8   8   LDA #$00
87:A970   8   8   STA $00C9         ; Clear the $00C9 shadow. No direct write to $2130 is made here.
87:A973   8   8   RTS
```

### 80:8281

Shared HDMA descriptor scan starts with channel seven.

```asm
; Source    M   X   Instruction       Interpretation
80:8281   8  16   SEP #$30          ; Force byte widths before walking descriptor offsets.
80:8283   8   8   STZ $C3           ; Clear the projected enable mask.
80:8285   8   8   LDX #$00
80:8287   8   8   LDY #$70          ; Initial register offset $70 selects channel seven.
80:8289   8   8   LDA $0AA1,X
80:828C   8   8   BNE $80:8291      ; A nonzero descriptor flag enables programming.
80:828E   8   8   CLC               ; Inactive slots inject a clear bit.
80:828F   8   8   BRA $80:82B6      ; Bypass channel writes.
```

### 80:8291

Separate seven-byte descriptor stride from the sixteen-byte register stride.

```asm
; Source    M   X   Instruction       Interpretation
80:8291   8   8   LDA $0AA2,X
80:8294   8   8   STA $4300,Y       ; Copy the mode byte into this channel.
80:8297   8   8   LDA $0AA3,X
80:829A   8   8   STA $4301,Y       ; The four Hotarion records target $26, $27, $28 and $29 respectively.
80:829D   8   8   LDA $0AA4,X
80:82A0   8   8   STA $4302,Y       ; Load the HDMA list address low byte.
80:82A3   8   8   LDA $0AA5,X
80:82A6   8   8   STA $4303,Y       ; Load the list address high byte.
80:82A9   8   8   LDA $0AA6,X
80:82AC   8   8   STA $4304,Y       ; Set the list bank to zero for these descriptors.
80:82AF   8   8   LDA $0AA7,X
80:82B2   8   8   STA $4307,Y       ; Set their indirect source bank to $7F.
80:82B5   8   8   SEC               ; Contribute a set bit to the mask.
80:82B6   8   8   ROL $C3           ; Shift in one channel flag.
80:82B8   8   8   TXA
80:82B9   8   8   CLC
80:82BA   8   8   ADC #$07          ; Advance seven bytes per descriptor.
80:82BC   8   8   TAX
80:82BD   8   8   TYA
80:82BE   8   8   SEC
80:82BF   8   8   SBC #$10          ; Step back one hardware channel.
80:82C1   8   8   TAY
80:82C2   8   8   BNE $80:8289      ; Process channels seven through one.
80:82C4   8   8   CLC
80:82C5   8   8   ROL $C3           ; Leave channel zero disabled in this mask.
80:82C7   8   8   RTS
```

### 80:840A

The display-side pass publishes the working list only when a channel is enabled.

```asm
; Source    M   X   Instruction       Interpretation
80:840A   8   8   LDA $C3
80:840C   8   8   STA $420C         ; Write the channel mask to HDMA enable.
80:840F   8   8   BEQ $80:8421      ; With no channels the entire list copy is skipped.
80:8411   8   8   REP #$30
80:8413  16  16   LDX #$0B22        ; Working source at $00:0B22.
80:8416  16  16   LDY #$0AD2        ; The destination at $00:0AD2 is referenced by the channel descriptors.
80:8419  16  16   LDA #$004F
80:841C  16  16   MVN $00,$00       ; Copy 80 bytes in all, including the two 20-byte Hotarion regions when present.
80:841F  16  16   SEP #$30          ; Restore byte widths.
```

### 87:A6A1

Light entry tests an unsigned horizontal strip only after the command request.

```asm
; Source    M   X   Instruction       Interpretation
87:A6A1   8   8   LDA #$33
87:A6A3   8   8   JSL $8088A2       ; Issue the entry request on every phase-zero call, including failed attempts.
87:A6A7   8   8   REP #$20
87:A6A9  16   8   LDA $05
87:A6AB  16   8   CLC
87:A6AC  16   8   ADC $3C           ; Apply the signed direction-dependent offset to integer body X.
87:A6AE  16   8   SEC
87:A6AF  16   8   SBC $1E4D         ; Subtract the left camera coordinate.
87:A6B2  16   8   CMP #$0100
87:A6B5  16   8   BCC $87:A6BA      ; Require the wrapped result in 0..255. Relative body X is -32..223 going left, 32..287 going right.
87:A6B7  16   8   SEP #$20          ; Failure leaves phase zero and returns to publication without refreshing the edge scratch.
87:A6B9   8   8   RTS
```

### 87:A6BA

Enable the first descriptor pair after a successful entry.

```asm
; Source    M   X   Instruction       Interpretation
87:A6BA  16   8   SEP #$20
87:A6BC   8   8   LDA #$02
87:A6BE   8   8   STA $02           ; Advance to phase two.
87:A6C0   8   8   LDA $2D
87:A6C2   8   8   CMP #$40
87:A6C4   8   8   BNE $87:A6CF      ; Reservation $80 selects the other pair.
87:A6C6   8   8   INC $0AA1         ; Enable the left-edge descriptor.
87:A6C9   8   8   INC $0AA8         ; Enable the right-edge descriptor.
87:A6CC   8   8   JMP $A6D5         ; Continue with the initial geometry.
```

### 87:A6CF

Enable the second pair if needed and initialize screen-relative geometry.

```asm
; Source    M   X   Instruction       Interpretation
87:A6CF   8   8   INC $0AAF         ; Enable the left edge of the second pair.
87:A6D2   8   8   INC $0AB6         ; Enable its right edge.
87:A6D5   8   8   STZ $03           ; Clear the close-mode flag on every successful phase-zero entry.
87:A6D7   8   8   STZ $39           ; Reset the top clipping flag.
87:A6D9   8   8   REP #$20
87:A6DB  16   8   LDA $05
87:A6DD  16   8   STA $34
87:A6DF  16   8   LDA $1E
87:A6E1  16   8   AND #$00FF        ; Zero-extend the direction-dependent vertex byte.
87:A6E4  16   8   CLC
87:A6E5  16   8   ADC $34
87:A6E7  16   8   SEC
87:A6E8  16   8   SBC $1E4D
87:A6EB  16   8   STA $34           ; Vertex is integer X plus 24 or 232 minus camera left.
87:A6ED  16   8   LDA $08
87:A6EF  16   8   SEC
87:A6F0  16   8   SBC $1E50
87:A6F3  16   8   SEC
87:A6F4  16   8   SBC #$0018
87:A6F7  16   8   STA $36           ; Top is integer Y minus camera top minus 24.
87:A6F9  16   8   BPL $87:A725      ; A nonnegative signed top clears both clip counters.
87:A6FB  16   8   LDA #$0001
87:A6FE  16   8   STA $39           ; A negative top stores the word one at +$39.
87:A700  16   8   LDA $1E50
87:A703  16   8   SEC
87:A704  16   8   SBC $1E6C         ; Compute current minus previous camera Y.
87:A707  16   8   BMI $87:A70F      ; Negative camera movement uses adjustment one.
87:A709  16   8   STA $0000         ; Entry uses the nonnegative delta as-is.
87:A70C  16   8   JMP $A715         ; Continue to clipping arithmetic.
```

### 87:A70F

Derive the negative-top clipping count at entry.

```asm
; Source    M   X   Instruction       Interpretation
87:A70F  16   8   LDA #$0001
87:A712  16   8   STA $0000         ; One is the fallback for negative camera movement.
87:A715  16   8   SEP #$20
87:A717   8   8   LDA #$FF
87:A719   8   8   SEC
87:A71A   8   8   SBC $36           ; Subtract the low top byte from 255.
87:A71C   8   8   CLC
87:A71D   8   8   ADC $0000
87:A720   8   8   STA $38           ; Store the low byte after adding the camera adjustment.
87:A722   8   8   JMP $A72B         ; Join common initialization.
```

### 87:A725

Set initial height and produce the first contour.

```asm
; Source    M   X   Instruction       Interpretation
87:A725  16   8   REP #$20
87:A727  16   8   STZ $38           ; Clear the word at +$38.
87:A729  16   8   STZ $39           ; Clear the overlapping word at +$39.
87:A72B  16   8   SEP #$20          ; Both clipped and unclipped paths use byte stores from here.
87:A72D   8   8   LDA #$02
87:A72F   8   8   STA $0004         ; Set absolute scratch byte four to two.
87:A732   8   8   STZ $3E           ; The initial radius is zero.
87:A734   8   8   STZ $1F           ; Reset the inset to zero.
87:A736   8   8   LDA #$31
87:A738   8   8   STA $3B           ; Set height to 49 rows.
87:A73A   8   8   STA $0002         ; Initialize the rasterizer countdown.
87:A73D   8   8   JMP $A7F6         ; Tail-call the rasterizer, returning through the light dispatch.
```

### 87:A740

Phase two promotes to active without recomputing the contour.

```asm
; Source    M   X   Instruction       Interpretation
87:A740   8   8   LDA #$04
87:A742   8   8   STA $02           ; Select phase four for subsequent calls.
87:A744   8   8   LDA #$20
87:A746   8   8   STA $00C9         ; Write $20 to the shared shadow.
87:A749   8   8   STA $2130         ; Apply the same value directly to $2130.
87:A74C   8   8   RTS               ; Return to publication without another raster call.
```

### 87:A74D

Active light always updates the vertex, including while closing.

```asm
; Source    M   X   Instruction       Interpretation
87:A74D   8   8   REP #$20
87:A74F  16   8   LDA $05
87:A751  16   8   STA $34
87:A753  16   8   LDA $1E
87:A755  16   8   AND #$00FF        ; Isolate the low byte of the offset next to the inset.
87:A758  16   8   CLC
87:A759  16   8   ADC $34
87:A75B  16   8   SEC
87:A75C  16   8   SBC $1E4D
87:A75F  16   8   STA $34           ; Recompute the camera-relative vertex.
87:A761  16   8   LDA $0B
87:A763  16   8   AND #$00FF
87:A766  16   8   CMP #$0001
87:A769  16   8   BNE $87:A77A      ; Direction other than one follows the left case.
87:A76B  16   8   LDA $34
87:A76D  16   8   CMP #$0200
87:A770  16   8   BMI $87:A786      ; Retain the word when bit 15 of vertex minus $0200 is set.
87:A772  16   8   LDA #$00FF
87:A775  16   8   STA $34           ; Otherwise substitute 255 for the right-facing geometry.
87:A777  16   8   JMP $A786         ; Merge both directions.
```

### 87:A77A

Clamp the other direction and skip the unused local code fragment.

```asm
; Source    M   X   Instruction       Interpretation
87:A77A  16   8   LDA $34
87:A77C  16   8   CMP #$0001
87:A77F  16   8   BPL $87:A786      ; Keep the value when bit 15 of vertex minus one is clear.
87:A781  16   8   LDA #$0000
87:A784  16   8   STA $34           ; Otherwise clamp to zero.
87:A786  16   8   JMP $A792         ; Unconditionally continue at $87:A792.
```

### 87:A792

Rebuild the active contour unless the collapse step already prepared its geometry.

```asm
; Source    M   X   Instruction       Interpretation
87:A792  16   8   SEP #$20
87:A794   8   8   LDA $03
87:A796   8   8   BNE $87:A79C      ; A nonzero close flag preserves the current radius.
87:A798   8   8   LDA #$0C
87:A79A   8   8   STA $3E           ; A normal refresh starts at radius twelve.
87:A79C   8   8   LDA $3B
87:A79E   8   8   STA $3B
87:A7A0   8   8   STA $0002         ; Copy the height into the row countdown.
87:A7A3   8   8   LDA #$02
87:A7A5   8   8   STA $0004         ; Set scratch byte four to two.
87:A7A8   8   8   LDA $03
87:A7AA   8   8   BNE $87:A7ED      ; Closing skips the camera-relative top calculation but still rasterizes.
87:A7AC   8   8   REP #$20
87:A7AE  16   8   LDA $08
87:A7B0  16   8   SEC
87:A7B1  16   8   SBC $1E50
87:A7B4  16   8   SEC
87:A7B5  16   8   SBC #$0018
87:A7B8  16   8   STA $36           ; Recompute top from body and camera.
87:A7BA  16   8   BPL $87:A7E7      ; Nonnegative top goes to clearing.
87:A7BC  16   8   LDA #$0001
87:A7BF  16   8   STA $39           ; Mark a clipped top.
87:A7C1  16   8   LDA $1E50
87:A7C4  16   8   SEC
87:A7C5  16   8   SBC $1E6C
87:A7C8  16   8   BMI $87:A7D1      ; A negative camera delta uses one.
87:A7CA  16   8   INC A             ; A nonnegative delta is incremented here, unlike the phase-zero calculation.
87:A7CB  16   8   STA $0000         ; Keep the adjusted delta in scratch.
87:A7CE  16   8   JMP $A7D7         ; Proceed to the clipped row count.
```

### 87:A7D1

Active refresh with clipped top.

```asm
; Source    M   X   Instruction       Interpretation
87:A7D1  16   8   LDA #$0001
87:A7D4  16   8   STA $0000         ; Use one for negative motion.
87:A7D7  16   8   SEP #$20
87:A7D9   8   8   LDA #$FF
87:A7DB   8   8   SEC
87:A7DC   8   8   SBC $36
87:A7DE   8   8   CLC
87:A7DF   8   8   ADC $0000
87:A7E2   8   8   STA $38           ; Clip count is 255 minus low top plus adjusted camera delta, modulo 256.
87:A7E4   8   8   JMP $A7ED         ; Proceed to rasterization.
```

### 87:A7E7

Unclipped reset and shared active return.

```asm
; Source    M   X   Instruction       Interpretation
87:A7E7  16   8   REP #$20
87:A7E9  16   8   STZ $38           ; Clear the clipping count and flag.
87:A7EB  16   8   STZ $39           ; Clear the high flag byte as well.
87:A7ED  16   8   SEP #$20          ; Normalize A for both clipping routes and the closing shortcut.
87:A7EF   8   8   JSR $A7F6         ; Rasterize using prepared geometry.
87:A7F2   8   8   RTS
```

### 87:A8DA

Contract the top and prepare any remaining clipping before changing height.

```asm
; Source    M   X   Instruction       Interpretation
87:A8DA   8   8   LDA $3B
87:A8DC   8   8   CMP #$01
87:A8DE   8   8   BEQ $87:A916      ; Once height equals one, stop shifting and clear clipping.
87:A8E0   8   8   REP #$20
87:A8E2  16   8   LDA $36
87:A8E4  16   8   CLC
87:A8E5  16   8   ADC #$0003
87:A8E8  16   8   STA $36           ; Advance top by three rows.
87:A8EA  16   8   BPL $87:A916      ; Nonnegative top skips the camera adjustment.
87:A8EC  16   8   LDA $1E50
87:A8EF  16   8   SEC
87:A8F0  16   8   SBC $1E6C
87:A8F3  16   8   BMI $87:A8FC      ; Use one when bit 15 of the camera delta is set.
87:A8F5  16   8   INC A
87:A8F6  16   8   STA $0000         ; Save nonnegative delta plus one.
87:A8F9  16   8   JMP $A902         ; Proceed to clipping.
```

### 87:A8FC

Adjust negative-top clipping during closure.

```asm
; Source    M   X   Instruction       Interpretation
87:A8FC  16   8   LDA #$0001
87:A8FF  16   8   STA $0000         ; Store the fallback one.
87:A902  16   8   SEP #$20
87:A904   8   8   LDA #$FF
87:A906   8   8   SEC
87:A907   8   8   SBC $36
87:A909   8   8   CLC
87:A90A   8   8   ADC $0000
87:A90D   8   8   STA $38           ; Recompute the byte clipping count.
87:A90F   8   8   LDA #$01
87:A911   8   8   STA $39           ; Set the clipping flag.
87:A913   8   8   JMP $A91C         ; Continue to contraction.
```

### 87:A916

Close by height first, then by inset. Rasterize before every subsequent light dispatch.

```asm
; Source    M   X   Instruction       Interpretation
87:A916  16   8   SEP #$20          ; Height-one and nonnegative-top paths converge with possibly different A widths.
87:A918   8   8   STZ $38           ; Clear clipping count.
87:A91A   8   8   STZ $39           ; Clear clipping flag.
87:A91C   8   8   LDA #$01
87:A91E   8   8   STA $03           ; Set closing mode.
87:A920   8   8   STZ $3E           ; Reset the curve radius.
87:A922   8   8   LDA $3B
87:A924   8   8   SEC
87:A925   8   8   SBC #$06
87:A927   8   8   STA $3B           ; Subtract six from the height as a byte.
87:A929   8   8   STA $0002         ; Set the scratch countdown to that result.
87:A92C   8   8   CMP #$01
87:A92E   8   8   BPL $87:A94B      ; If bit seven of the new height minus one is clear, keep this height without moving the inset.
87:A930   8   8   LDA #$01
87:A932   8   8   STA $3B           ; Clamp to a one-row minimum.
87:A934   8   8   STA $0002         ; Update the scratch countdown too.
87:A937   8   8   LDA $1F
87:A939   8   8   CLC
87:A93A   8   8   ADC #$18
87:A93C   8   8   STA $1F           ; Increase the inset by 24 on each clamped step.
87:A93E   8   8   CMP #$F0
87:A940   8   8   BNE $87:A94B      ; Only an exact inset of 240 forces final blanking.
87:A942   8   8   REP #$20
87:A944  16   8   LDA #$00E8
87:A947  16   8   STA $36           ; Move top to 232.
87:A949  16   8   SEP #$20
87:A94B   8   8   JSR $A7F6         ; Always rasterize here. Phase four also rasterizes again inside the following publication.
87:A94E   8   8   RTS
```

### 87:A7F3

Blank-prefix early return.

```asm
; Source    M   X   Instruction       Interpretation
87:A7F3  16  16   SEP #$30          ; Restore byte widths if the initial pair fill has already reached the bottom.
87:A7F5   8   8   RTS
```

### 87:A7F6

Seed the run counter and write the initial blank prefix in pairs.

```asm
; Source    M   X   Instruction       Interpretation
87:A7F6   8   8   LDY #$00          ; Use byte Y for the first lookup.
87:A7F8   8   8   LDA $D136,Y       ; Read the first run byte using the usual DB=$86. The first subsequent reload reads index zero again.
87:A7FB   8   8   STA $3F           ; Save the count in the actor.
87:A7FD   8   8   REP #$30          ; Widen both the offset and loop registers.
87:A7FF  16  16   LDX #$0000
87:A802  16  16   LDA $39
87:A804  16  16   BNE $87:A822      ; A nonzero clipping word bypasses the prefix.
87:A806  16  16   LDA #$FFFF
87:A809  16  16   STA $7FD000,X     ; Blank two consecutive left bytes before checking the top.
87:A80D  16  16   LDA #$0000
87:A810  16  16   STA $7FD0FF,X     ; Blank the corresponding right bytes, 255 addresses later.
87:A814  16  16   INX
87:A815  16  16   INX
87:A816  16  16   CPX $36
87:A818  16  16   BCC $87:A802      ; Repeat in pairs while the unsigned row remains below top.
87:A81A  16  16   CPX #$00E8
87:A81D  16  16   BPL $87:A7F3      ; Use the sign bit of X minus 232 for the early exit.
87:A81F  16  16   JMP $A835         ; Continue with the contour without clipping.
```

### 87:A822

Apply the clipped prefix before each contour row.

```asm
; Source    M   X   Instruction       Interpretation
87:A822  16  16   REP #$20          ; Normalize word A on first entry and on the byte-mode loop backs.
87:A824  16  16   LDA $39
87:A826  16  16   BEQ $87:A835      ; An unclipped row skips the countdown.
87:A828  16  16   SEP #$20
87:A82A   8  16   LDA $38
87:A82C   8  16   BEQ $87:A835      ; A zero clip count also preserves the current row.
87:A82E   8  16   DEC $38           ; Decrement before placing the row.
87:A830   8  16   BNE $87:A835      ; Only the transition to zero resets the row.
87:A832   8  16   LDX #$0000        ; Restart the output at row zero.
```

### 87:A835

Rightward contour and run-length advance.

```asm
; Source    M   X   Instruction       Interpretation
87:A835  16  16   SEP #$20          ; Normalize to byte A while retaining word indices.
87:A837   8  16   LDA $0B
87:A839   8  16   CMP #$01
87:A83B   8  16   BNE $87:A878      ; A direction other than one mirrors the calculations.
87:A83D   8  16   LDA $34
87:A83F   8  16   SEC
87:A840   8  16   SBC $3E
87:A842   8  16   STA $7FD0FF,X     ; Right edge receives low vertex minus radius, wrapping at eight bits.
87:A846   8  16   LDA #$00
87:A848   8  16   CLC
87:A849   8  16   ADC $1F
87:A84B   8  16   STA $7FD000,X     ; Left edge receives the inset.
87:A84F   8  16   LDA $03
87:A851   8  16   BNE $87:A86A      ; Closing holds the current radius.
87:A853   8  16   LDA $3F
87:A855   8  16   BNE $87:A873      ; A remaining run only decrements its counter.
87:A857   8  16   LDA $D136,Y       ; Reload from the DB-relative contour control bytes at $D136 + Y.
87:A85A   8  16   STA $3F
87:A85C   8  16   CMP #$05
87:A85E   8  16   BMI $87:A86D      ; A negative byte result after subtracting five takes the decreasing-radius branch.
87:A860   8  16   LDA $3F
87:A862   8  16   SEC
87:A863   8  16   SBC #$05
87:A865   8  16   STA $3F           ; Otherwise keep the count minus five.
87:A867   8  16   INC $3E           ; Increase radius by one.
87:A869   8  16   INY               ; Advance the table cursor on reload.
87:A86A   8  16   JMP $A8B0         ; Join the common row count.
```

### 87:A86D

Rightward decreasing-radius reload.

```asm
; Source    M   X   Instruction       Interpretation
87:A86D   8  16   DEC $3E           ; Decrease the byte radius.
87:A86F   8  16   INY               ; Advance to the next table byte.
87:A870   8  16   JMP $A8B0         ; Finish the row.
```

### 87:A873

Rightward repeat.

```asm
; Source    M   X   Instruction       Interpretation
87:A873   8  16   DEC $3F           ; Consume one run unit without advancing Y.
87:A875   8  16   JMP $A8B0         ; Finish the row.
```

### 87:A878

Leftward contour uses the same run rules with the edge roles exchanged.

```asm
; Source    M   X   Instruction       Interpretation
87:A878   8  16   LDA $34
87:A87A   8  16   CLC
87:A87B   8  16   ADC $3E
87:A87D   8  16   STA $7FD000,X     ; Left edge receives low vertex plus radius.
87:A881   8  16   LDA #$FF
87:A883   8  16   SEC
87:A884   8  16   SBC $1F
87:A886   8  16   STA $7FD0FF,X     ; Right edge receives 255 minus inset.
87:A88A   8  16   LDA $03
87:A88C   8  16   BNE $87:A8B0      ; Closing bypasses curve updates.
87:A88E   8  16   LDA $3F
87:A890   8  16   BNE $87:A8AE      ; An existing run goes directly to the decrement.
87:A892   8  16   LDA $D136,Y       ; Fetch the next control byte.
87:A895   8  16   STA $3F
87:A897   8  16   CMP #$05
87:A899   8  16   BMI $87:A8A8      ; Use the same byte sign test after comparison with five.
87:A89B   8  16   LDA $3F
87:A89D   8  16   SEC
87:A89E   8  16   SBC #$05
87:A8A0   8  16   STA $3F           ; Store the adjusted count.
87:A8A2   8  16   INC $3E           ; Increase the radius.
87:A8A4   8  16   INY               ; Advance the table cursor.
87:A8A5   8  16   JMP $A8B0         ; Finish the row.
```

### 87:A8A8

Leftward decreasing-radius reload.

```asm
; Source    M   X   Instruction       Interpretation
87:A8A8   8  16   DEC $3E           ; Decrease the radius.
87:A8AA   8  16   INY               ; Advance the table cursor.
87:A8AB   8  16   JMP $A8B0         ; Finish the row.
```

### 87:A8AE

Common edge loop termination.

```asm
; Source    M   X   Instruction       Interpretation
87:A8AE   8  16   DEC $3F           ; Only the leftward repeat branch consumes the run here.
87:A8B0   8  16   INX               ; Advance the row for either direction.
87:A8B1   8  16   DEC $0002         ; Decrement the byte countdown in absolute scratch.
87:A8B4   8  16   BEQ $87:A8B9      ; A zero count still requires the clipping test.
87:A8B6   8  16   JMP $A822         ; Continue when the count remains nonzero.
```

### 87:A8B9

Both counters must finish together.

```asm
; Source    M   X   Instruction       Interpretation
87:A8B9   8  16   LDA $38
87:A8BB   8  16   BEQ $87:A8C0      ; Zero remaining clip enters final blanking.
87:A8BD   8  16   JMP $A822         ; Otherwise continue even after the row countdown reached zero. The next byte decrement wraps.
```

### 87:A8C0

Blank the tail in pairs, with the bound checked after each pair.

```asm
; Source    M   X   Instruction       Interpretation
87:A8C0   8  16   REP #$20          ; Use word A for the blank values.
87:A8C2  16  16   LDA #$FFFF
87:A8C5  16  16   STA $7FD000,X     ; Write two left entries as $FF.
87:A8C9  16  16   LDA #$0000
87:A8CC  16  16   STA $7FD0FF,X     ; Write two right entries as zero.
87:A8D0  16  16   INX
87:A8D1  16  16   INX
87:A8D2  16  16   CPX #$00E8
87:A8D5  16  16   BCC $87:A8C0      ; Repeat until the row cursor is at least 232 unsigned.
87:A8D7  16  16   SEP #$30          ; Restore byte widths before returning.
87:A8D9   8   8   RTS
```

### 80:8421

Display-side return after list selection.

```asm
; Source    M   X   Instruction       Interpretation
80:8421   8   8   LDA $B3           ; A zero enable mask also reaches this point directly.
80:8423   8   8   STA $2100         ; Restore the display-control shadow.
80:8426   8   8   BRA $80:844D      ; Continue at the common screen-mask path.
```

## Sources

- `docs/enemies/native/review/X1-Hotarion.md`
- `docs/enemies/native/hotarion-controller.md`
- `docs/enemies/native/hotarion-controller-source.json`
- `XSharpShared/Engine/Enemies/X1/X1HotarionControl.cs`
- `XSharp.Enemies.X1/Enemies/Functional/Hotarion.cs`
- `XSharp.Enemies.X1/Enemies/Functional/HotarionLightMask.cs`
- `XSharp.Enemies.X1/Roster.cs`
- `XSharp.LevelSandbox/Assets/Levels/X1/06.xlevel`
- `XSharp.Tests/X1HotarionReviewTests.cs`
- `XSharp.Tests/X1HotarionControlTests.cs`
- `docs/parity/native-code/x1/x1-sting-chameleon.md`

## Open questions

- Static review only. No stage execution, live contention, pixel timing or color-math comparison. The controller tests cover retirement and isolated geometry, not global scheduling.
- The adapter defaults ConcurrentLimit to two and counts other live entities. The original tests occupied regular words of the same ID before testing the entire $1F2C byte against $C0. The adapter has no shared register reservation gate. Its small-effect limit also depends on original slot mode.
- The managed overlay combines active windows per entity, up to 232 rows. Native publication copies 225 bytes per edge into one of four buffer pairs. The visible effect of this structural difference remains unmeasured.
- X1HotarionControl.Collapse changes geometry without immediately calling Rasterize. Native $87:A94B always calls it, including before phase zero retries or phase two activation. In particular phase two publishes that fresh contraction, while the shared C# code can retain the prior edge arrays. No complete video sequence was compared.
- The unconditional jump at $87:A786 skips $87:A789..A791. The three reachable light dispatch entries use offsets zero, two and four. No incoming control path to that skipped range is asserted here.
- The contour lookup uses the ordinary DB=$86 convention. The raster loop does not check an explicit lookup length or enforce the host guard of 512 iterations. No claim is made about externally supplied or corrupted states.
- The display-side conditional target $80:8421 is included to show the disabled-mask path. Subsequent shared screen-mask work beyond $80:844D is outside the controller review.
