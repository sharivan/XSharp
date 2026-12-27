# X3 — Frog Ride Armor volley, steering and target acquisition

X3 USA SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. Player weapon $24 uses a runtime pool, so there is no corresponding static event family. The swimming launcher admits the volley once, then attempts the near and far slots separately. Five active shots can become seven. The shared delay ends at tick 16. A fully wet flight first turns on tick 20, requests a target only on tick 32 and continues steering after the low seek byte expires at tick 44. A failed request skips that turn and preserves the previous aim. A dry flight first turns on tick 24. The scan filters active, submitted, mode-2 enemies with nonzero damage for column $24. For ordinary stage distances the comparison leaves the first candidate selected. In stage 04 two real far shots can strike the upper and lower current motors. The 25-pixel horizontal equality case counts even with nonzero subpixels.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Data bank $06 | $B42C | 1 | Octant table byte accessed at one of eight bases spaced by eight, plus a refinement from 0 through 4. No assumption is made about the intervening bytes. | `04:D38F` |
| Data bank $06 | $B545 | 2 | Two weapon IDs, Hawk $23 and Frog $24. The launcher subtracts two from the model ID to select the byte. | `03:A309`, `03:A30C` |
| Ride Armor direct page | +$3B | 1 | Bit 6 requests a volley in the reviewed swimming branch. | `03:986D`, `03:986F` |
| Current object direct page | +$00 | 1 | Activation byte. Allocated by incrementing zero after testing the initial word. | `03:A31D`, `80:DBA7`, `02:D935` |
| Current object direct page | +$01 | 1 | Even offset into the five-word primary table, initialized to zero by slot availability and changed to 2 on launch. | `01:C97A`, `01:C98B`, `02:D935` |
| Current object direct page | +$04 | 3 | Fraction followed by integer X. Initialization writes the integer word only. Motion adds signed horizontal velocity. | `01:C9D2`, `02:D791`, `02:D795`, `02:D7A2` |
| Current object direct page | +$07 | 3 | Fraction followed by integer Y. The initial Y is launcher Y minus 2. Motion subtracts the stored upward speed. | `01:C9BE`, `01:CA07`, `02:D7A7`, `02:D7AB`, `02:D7BE` |
| Current object direct page | +$0A | 1 | Local weapon ID $24 also serves as the damage column for target eligibility. | `03:A323`, `80:DBFF`, `01:CAE8`, `01:CAEA` |
| Current object direct page | +$0B | 1 | Volley subtype, 1 for the first shot and 0 for the second. Doubled for a word lookup. | `03:A327`, `01:C9C0`, `01:C9C5` |
| Current object direct page | +$0C | 2 | Chosen enemy slot address. Set on successful acquisition and immediately consumed for direction quantization. | `01:CBA4`, `01:CABB` |
| Current object direct page | +$0E | 1 | Previous visibility byte. A zero at the start of motion causes a silent retirement. | `80:DBFD`, `01:C9F4`, `02:D658`, `02:D65F` |
| Current object direct page | +$11 | 1 | Bit 6 selects the initial heading and mirrors both launch words. Word BIT at +$10 sees this as bit 14. The shot then clears the facing bit. | `03:A32E`, `01:C9A0`, `01:8CA7`, `01:C9EC` |
| Current object direct page | +$17 | 1 | Encoded direction. Subtract $1E from the low six bits to recover sector 0 through 15. | `01:C9A7`, `01:CA43`, `01:CA48`, `01:CA5C`, `01:CA84` |
| Current object direct page | +$1A | 2 | Signed horizontal speed in 1/256 pixel per update. The dry path tests the high sign bit. | `01:C9DB`, `01:CA6B`, `01:CA92`, `02:D793` |
| Current object direct page | +$1C | 2 | Signed upward velocity in 1/256 pixel per update. Subtract from Y when comparing with a positive-down host. | `01:C9DD`, `01:CA71`, `02:D7A9` |
| Current object direct page | +$37 | 1 | Motion clock, incremented modulo 256. Bits 0..3 gate lock requests, bits 0..1 gate wet turns and bits 0..2 gate dry turns. | `01:C9A9`, `01:C9F2`, `01:CA2F`, `01:CA3D`, `01:CA7E` |
| Current object direct page | +$38 | 2 | Launch stores $012C. Only the low byte is tested and decremented. The high byte cannot extend the acquisition window. | `01:C9B0`, `01:C9FF`, `01:CA03`, `01:CA23` |
| Current object direct page | +$3A | 1 | Target sector. Successful acquisition writes 0 through 15. The old byte may be any value after reuse. The compare uses byte subtraction and its sign bit. | `01:CA4A`, `01:CADC` |
| Current object direct page | +$3B | 2 | Candidate list length in bytes. Two per accepted enemy, at most 30. | `01:CAE6`, `01:CB23`, `01:CB29`, `01:CB2B`, `01:CB9B` |
| Current object direct page | +$3D | 1 | Shared delay of 16 motion dispatches. Both water paths decrement it and return, even when it reaches zero. | `01:C99C`, `01:CA27`, `01:CA2B`, `01:CA76`, `01:CA7A` |
| Ride Armor direct page | +$4B | 1 | Model byte. Subtract two to index the $23 and $24 launcher choices. | `03:A306`, `03:A309`, `03:A30C` |
| Ride Armor direct page | +$4D | 1 | Live projectile count, tested before the volley and incremented per successful allocation. With launcher D equal to $0CC8 it aliases $0D15. | `03:A2F7`, `03:A31B` |
| Low WRAM | $0D15 | 1 | Launcher count decremented for visibility retirement and both impact paths. | `01:C9F8`, `01:CAB1` |
| Low WRAM | $0CCD | 2 | Launcher integer X used for the mirrored muzzle offset. | `01:C9CF` |
| Low WRAM | $0CD0 | 2 | Launcher integer Y before subtracting two pixels. | `01:C9B7` |
| Low WRAM | $1FAE | 1 | Stage byte used by the water predicate, masked from a word. | `02:DF1C`, `02:DF1F` |
| Low WRAM | $1F53 | 2 | Bit 0 enables the stage-specific comparison of shot Y to the selected surface. | `02:DF4E`, `02:DF51` |
| Enemy slot at Y | +$28 | 1 | Damage row, used only after checking activation, submission and primary mode 2. | `01:CB08`, `01:CB0B`, `01:CB0E` |
| WRAM bank $7F | $B808 | 30 | Up to fifteen 16-bit enemy slot addresses in ascending scan order. Only the prefix specified by +$3B is valid. | `01:CB25`, `01:CB55`, `01:CBA0` |
| Data bank $06 | $E4A5 | 2 | Base of relative damage-row words. The code adds weapon column $24 to the chosen word and reads the low byte at that relative offset from the same base. Row zero offset $0092 gives $06:E55B, value 7. Row one offset $019C gives zero damage at $06:E665. | `01:CB10`, `01:CB15`, `01:CB19`, `01:CB20` |
| Data bank $06 | $E18E | 4 | Per-heading X and upward velocity word pair, repeated every eight bytes. The four-bit masked selector reaches sixteen pairs. | `01:CA63`, `01:CA67`, `01:CA6D` |
| Data bank $06 | $BBF6 | 4 | Two signed word offsets in subtype order, -28 then -2. The volley requests index 1 before index 0. | `01:C9C5`, `01:C9C7` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `02:D66C` | `8F D6` | `02` | `02:D68F` | `02:D669` | Presentation table offset zero, the value established during projectile initialization. |
| `80:F7F0` | `9E F8` | `80` | `80:F89E` | `80:DC03` | Word at $80:F7A8 plus twice $24. Program bank $80 supplies the bank byte. |
| `01:C97F` | `89 C9` | `01` | `01:C989` | `01:C97C` | Launch, byte offset 0 in the five-word program-bank table. |
| `01:C981` | `F2 C9` | `01` | `01:C9F2` | `01:C97C` | Flight, byte offset 2 in the five-word program-bank table. |
| `01:C983` | `A7 CA` | `01` | `01:CAA7` | `01:C97C` | Blocked shot, byte offset 4 in the five-word program-bank table. |
| `01:C985` | `AD CA` | `01` | `01:CAAD` | `01:C97C` | Contact mode 6, byte offset 6 in the five-word program-bank table. |
| `01:C987` | `AD CA` | `01` | `01:CAAD` | `01:C97C` | Contact mode 8, byte offset 8 in the five-word program-bank table. |
| `80:F89F` | `7A C9 01` | encoded | `01:C97A` | `80:F89E` | The three-byte operand selects bank $01 at $C97A. |
| `01:C9CB` | `A4 8C 01` | encoded | `01:8CA4` | `01:C9CA` | Negate the offset when the launcher facing bit is set. |
| `01:C9D8` | `A4 8C 01` | encoded | `01:8CA4` | `01:C9D7` | Mirror the initial -4 pixel horizontal speed through the same helper. |
| `01:C9E5` | `2B 80 01` | encoded | `01:802B` | `01:C9E4` | Call the shared command queue. It preserves caller widths. |
| `01:C9EF` | `36 D6 02` | encoded | `02:D636` | `01:C9EE` | Check initial visibility without integrating motion. |
| `01:C9FC` | `33 D9 02` | encoded | `02:D933` | `01:C9FB` | Retire directly without either impact routine. |
| `01:CA0A` | `16 DF 02` | encoded | `02:DF16` | `01:CA09` | Pass current integer Y to the water helper in M16. |
| `01:CA12` | `23 CA` | `01` | `01:CA23` | `01:CA11` | Carry set selects wet steering. |
| `01:CA17` | `76 CA` | `01` | `01:CA76` | `01:CA16` | Run the dry handler. |
| `01:CA1C` | `8E D7 02` | encoded | `02:D78E` | `01:CA1B` | Apply both signed velocity words to the 24-bit coordinates. |
| `01:CA20` | `36 D6 02` | encoded | `02:D636` | `01:CA1F` | Update visibility for the next dispatch. |
| `01:CA36` | `E0 CA` | `01` | `01:CAE0` | `01:CA35` | Gather eligible enemy records and choose one. |
| `01:CA3B` | `B8 CA` | `01` | `01:CAB8` | `01:CA3A` | Quantize the selected target direction into +$3A. |
| `01:CAA8` | `E0 D6 04` | encoded | `04:D6E0` | `01:CAA7` | Invoke the shared service at the current shot position. |
| `01:CAAE` | `57 D7 04` | encoded | `04:D757` | `01:CAAD` | Both damage outcomes invoke the saved-contact effect service. |
| `01:CAB5` | `33 D9 02` | encoded | `02:D933` | `01:CAB4` | Clear the slot through the common weapon reset. |
| `01:CAD4` | `23 D3 04` | encoded | `04:D323` | `01:CAD3` | Call the shared direction routine with both coordinate pairs. |
| `03:A316` | `C4 D8 02` | encoded | `02:D8C4` | `03:A315` | Request one slot at a time. The search preserves Y and returns M8/X16. |
| `80:DBAC` | `EF DB` | `80` | `80:DBEF` | `80:DBAB` | Enter the dispatch including the position snapshot. |
| `80:DBD0` | `F9 DB` | `80` | `80:DBF9` | `80:DBCF` | Enter the same dispatch after the coordinate snapshot on a negative activation byte. |
| `80:DBD9` | `36 D6 02` | encoded | `02:D636` | `80:DBD8` | Invoke the presentation service without advancing the weapon. |
| `03:9874` | `F7 A2` | `03` | `03:A2F7` | `03:9873` | Check the live count once for the entire volley. |
| `03:9879` | `01 A3` | `03` | `03:A301` | `03:9878` | Enter the model-dependent pair launcher directly. |
| `03:987C` | `5C A2` | `03` | `03:A25C` | `03:987B` | Continue the swimming state. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:B546` | `033546` | `03:A30C` | 1 | 1 | 1 | 1 | Operand `06:B545`, first byte index 1. Frog model chooses player shot ID $24. |
| `06:BBF6` | `033BF6` | `01:C9C7` | 2 | 2 | 2 | 4 | Horizontal offsets −28 and −2 before a right-facing launch negates them. |
| `06:E196` | `036196` | `01:CA67`, `01:CA6D` | 1 | 4 | 2 + 2 | 4 | Operand `06:E18E`, first byte index 8. Sector 1 X and upward speed words for the wet flight. The sector stride is eight bytes. |
| `06:E19E` | `03619E` | `01:CA67`, `01:CA6D` | 1 | 4 | 2 + 2 | 4 | Operand `06:E18E`, first byte index 16. Sector 2 X and upward speed words for the wet flight. The sector stride is eight bytes. |
| `06:E1A6` | `0361A6` | `01:CA67`, `01:CA6D` | 1 | 4 | 2 + 2 | 4 | Operand `06:E18E`, first byte index 24. Sector 3 X and upward speed words for the wet flight. The sector stride is eight bytes. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DBEF

Dispatch the current X3 player weapon.

```asm
; Source    M   X   Instruction       Interpretation
80:DBEF   8   8   REP #$20          ; Use a word accumulator for the position snapshot.
80:DBF1  16   8   LDA $05
80:DBF3  16   8   STA $22           ; Save integer X as the previous X.
80:DBF5  16   8   LDA $08
80:DBF7  16   8   STA $24           ; Save integer Y as the previous Y.
80:DBF9  16   8   SEP #$20          ; Narrow A. The scanning caller has already selected byte indices.
80:DBFB   8   8   LDA #$80
80:DBFD   8   8   TRB $0E           ; Clear the transient high bit at +$0E.
80:DBFF   8   8   LDA $0A           ; Read the local weapon ID.
80:DC01   8   8   ASL A             ; Double $24 to the word-table offset $48.
80:DC02   8   8   TAX
80:DC03   8   8   JMP ($F7A8,X)     ; Jump through $80:F7F0 in the program bank.
```

### 80:F89E

Call the Frog shot handler.

```asm
; Source    M   X   Instruction       Interpretation
80:F89E   8   8   JSL $01C97A       ; The three-byte operand selects bank $01 at $C97A.
80:F8A2   8   8   RTS               ; Return to the weapon scan.
```

### 01:C97A

Dispatch one of five primary modes.

```asm
; Source    M   X   Instruction       Interpretation
01:C97A   8   8   LDX $01           ; Read the even phase byte as a table offset.
01:C97C   8   8   JMP ($C97F,X)     ; Jump through $01:C97F. Offsets 6 and 8 share the same retirement entry.
```

### 01:C989

Initialize a Frog projectile from the launcher.

```asm
; Source    M   X   Instruction       Interpretation
01:C989   8   8   LDA #$02
01:C98B   8   8   STA $01           ; Select mode 2 for the next dispatch.
01:C98D   8   8   LDA #$3D
01:C98F   8   8   STA $16           ; Set the presentation context.
01:C991   8   8   LDA $0CE0
01:C994   8   8   STA $18           ; Copy the byte at launcher +$18.
01:C996   8   8   STZ $12           ; Clear the presentation substate.
01:C998   8   8   STZ $30           ; Clear the hit-delay byte.
01:C99A   8   8   LDA #$10
01:C99C   8   8   STA $3D           ; Set a steering delay of 16 updates.
01:C99E   8   8   LDA #$22
01:C9A0   8   8   BIT $11           ; Test facing bit 6 before clearing it later.
01:C9A2   8   8   BVS $01:C9A7      ; Right-facing retains $22, corresponding to sector 4. Otherwise add 8 for sector 12.
01:C9A4   8   8   CLC
01:C9A5   8   8   ADC #$08
01:C9A7   8   8   STA $17           ; Store the encoded heading.
01:C9A9   8   8   STZ $37           ; Clear the update counter.
01:C9AB   8   8   REP #$20
01:C9AD  16   8   LDA #$012C
01:C9B0  16   8   STA $38           ; Store $012C as a word. The later countdown reads and writes only the low byte.
01:C9B2  16   8   LDA #$BBF2
01:C9B5  16   8   STA $20           ; Store the contact reference $BBF2.
01:C9B7  16   8   LDA $0CD0
01:C9BA  16   8   CLC
01:C9BB  16   8   ADC #$FFFE
01:C9BE  16   8   STA $08           ; Use launcher integer Y minus 2, leaving the slot fraction unchanged.
01:C9C0  16   8   LDA $0B
01:C9C2  16   8   AND #$00FF        ; Mask off the adjacent target pointer byte.
01:C9C5  16   8   ASL A             ; Double the subtype for a signed word offset.
01:C9C6  16   8   TAX
01:C9C7  16   8   LDA $BBF6,X       ; Assuming DBR $06, subtype 0 reads -28 and subtype 1 reads -2.
01:C9CA  16   8   JSL $018CA4       ; Negate the offset when the launcher facing bit is set.
01:C9CE  16   8   CLC
01:C9CF  16   8   ADC $0CCD
01:C9D2  16   8   STA $05           ; Write launcher integer X plus the signed offset.
01:C9D4  16   8   LDA #$FC00
01:C9D7  16   8   JSL $018CA4       ; Mirror the initial -4 pixel horizontal speed through the same helper.
01:C9DB  16   8   STA $1A           ; Save horizontal speed in units of 1/256 pixel per update.
01:C9DD  16   8   STZ $1C           ; Clear vertical speed.
01:C9DF  16   8   STZ $1E           ; Clear both acceleration bytes.
01:C9E1  16   8   LDA #$0050
01:C9E4  16   8   JSL $01802B       ; Call the shared command queue. It preserves caller widths.
01:C9E8  16   8   SEP #$20
01:C9EA   8   8   LDA #$40
01:C9EC   8   8   TRB $11           ; Clear bit 6 after the launch position and direction have been set.
01:C9EE   8   8   JML $02D636       ; Check initial visibility without integrating motion.
```

### 01:8CA4

Mirror a signed launch value using the facing flag.

```asm
; Source    M   X   Instruction       Interpretation
01:8CA4  16   8   PHP               ; Save the original status.
01:8CA5  16   8   REP #$20
01:8CA7  16   8   BIT $10           ; Word BIT at +$10 maps bit 6 of +$11 into V.
01:8CA9  16   8   BVC $01:8CB1      ; Skip negation when this flag is clear.
01:8CAB  16   8   EOR #$FFFF
01:8CAE  16   8   INC A             ; Complete the word negation by incrementing the complement.
01:8CAF  16   8   PLP               ; Restore the caller status.
```

### 01:8CB0

Mirrored return.

```asm
; Source    M   X   Instruction       Interpretation
01:8CB0  16   8   RTL               ; Return the negated value in A.
```

### 01:8CB1

Unmirrored path.

```asm
; Source    M   X   Instruction       Interpretation
01:8CB1  16   8   PLP               ; Restore the caller status without modifying the launch value.
```

### 01:8CB2

Original value return.

```asm
; Source    M   X   Instruction       Interpretation
01:8CB2  16   8   RTL               ; Return the original word.
```

### 01:C9F2

Advance the clock before checking visibility.

```asm
; Source    M   X   Instruction       Interpretation
01:C9F2   8   8   INC $37           ; Increment the byte clock, including on the last offscreen dispatch.
01:C9F4   8   8   LDA $0E
01:C9F6   8   8   BNE $01:C9FF      ; Continue only when the visibility byte is nonzero.
01:C9F8   8   8   DEC $0D15         ; Decrement the shared launcher count once.
01:C9FB   8   8   JML $02D933       ; Retire directly without either impact routine.
```

### 01:C9FF

Age the low seek byte and test water before motion.

```asm
; Source    M   X   Instruction       Interpretation
01:C9FF   8   8   LDA $38           ; Read only the low byte of $012C, initially $2C or 44.
01:CA01   8   8   BEQ $01:CA05      ; Do not underflow after expiry.
01:CA03   8   8   DEC $38           ; Decrement even on dry ticks and before handling the initial delay.
01:CA05   8   8   REP #$20
01:CA07  16   8   LDA $08
01:CA09  16   8   JSL $02DF16       ; Pass current integer Y to the water helper in M16.
01:CA0D  16   8   SEP #$20
01:CA0F   8   8   BCC $01:CA16      ; Carry clear selects dry steering.
01:CA11   8   8   JSR $CA23         ; Carry set selects wet steering.
01:CA14   8   8   BRA $01:CA19      ; Both steering paths join the movement step.
```

### 01:CA16

Integrate and refresh visibility.

```asm
; Source    M   X   Instruction       Interpretation
01:CA16   8   8   JSR $CA76         ; Run the dry handler.
01:CA19   8   8   SEP #$20          ; Restore byte A.
01:CA1B   8   8   JSL $02D78E       ; Apply both signed velocity words to the 24-bit coordinates.
01:CA1F   8   8   JML $02D636       ; Update visibility for the next dispatch.
```

### 01:CA23

Delay wet steering during the active seek window.

```asm
; Source    M   X   Instruction       Interpretation
01:CA23   8   8   LDA $38
01:CA25   8   8   BEQ $01:CA3D      ; When the low seek byte is zero, skip acquisition and continue the four-tick steering test.
01:CA27   8   8   LDA $3D
01:CA29   8   8   BEQ $01:CA2F      ; With no delay left test for a lock request.
01:CA2B   8   8   DEC $3D           ; Spend one remaining delay tick.
01:CA2D   8   8   BRA $01:CA73      ; Skip turning on the update that decrements the delay to zero.
```

### 01:CA2F

Wet acquisition and signed sector comparison.

```asm
; Source    M   X   Instruction       Interpretation
01:CA2F   8   8   LDA $37
01:CA31   8   8   AND #$0F
01:CA33   8   8   BNE $01:CA3D      ; A lock can be requested only on a multiple of 16 while the seek byte is live.
01:CA35   8   8   JSR $CAE0         ; Gather eligible enemy records and choose one.
01:CA38   8   8   BCC $01:CA73      ; Failure skips the turn on this tick. The retained sector is unchanged.
01:CA3A   8   8   JSR $CAB8         ; Quantize the selected target direction into +$3A.
01:CA3D   8   8   LDA $37
01:CA3F   8   8   AND #$03
01:CA41   8   8   BNE $01:CA73      ; A wet turn requires a multiple of four.
01:CA43   8   8   LDA $17
01:CA45   8   8   AND #$3F          ; Strip upper heading flags.
01:CA47   8   8   SEC
01:CA48   8   8   SBC #$1E          ; Subtract $1E to obtain a zero-based heading.
01:CA4A   8   8   CMP $3A           ; Compare as a byte with the retained aim.
01:CA4C   8   8   BEQ $01:CA54      ; An equal heading still refreshes the velocity from the table.
01:CA4E   8   8   BPL $01:CA53      ; Use the sign bit of the byte difference. This is not a shortest-distance wrap calculation.
01:CA50   8   8   INC A             ; Increment when the difference has bit 7 set.
01:CA51   8   8   BRA $01:CA54      ; Continue to the masked velocity lookup.
```

### 01:CA53

Decode the next velocity from the selected heading.

```asm
; Source    M   X   Instruction       Interpretation
01:CA53   8   8   DEC A             ; Decrement the sector for a positive difference.
01:CA54   8   8   AND #$0F          ; Wrap to the low four bits.
01:CA56   8   8   STA $0000         ; Save the normalized sector.
01:CA59   8   8   CLC
01:CA5A   8   8   ADC #$1E
01:CA5C   8   8   STA $17           ; Add the $1E bias back into the stored heading.
01:CA5E   8   8   LDA $0000
01:CA61   8   8   ASL A
01:CA62   8   8   ASL A
01:CA63   8   8   ASL A             ; Triple left shift gives eight bytes per sector.
01:CA64   8   8   TAX
01:CA65   8   8   REP #$20
01:CA67  16   8   LDA $06E18E,X     ; Read the signed X word using a long bank-$06 operand.
01:CA6B  16   8   STA $1A           ; Store horizontal velocity.
01:CA6D  16   8   LDA $06E190,X     ; Read the adjacent upward velocity word.
01:CA71  16   8   STA $1C           ; Store vertical speed.
01:CA73  16   8   SEP #$20          ; Restore byte A on the update and early return paths.
01:CA75   8   8   RTS
```

### 01:CA76

Share the same startup delay in dry conditions.

```asm
; Source    M   X   Instruction       Interpretation
01:CA76   8   8   LDA $3D
01:CA78   8   8   BEQ $01:CA7E      ; Once clear, test the eight-tick cadence.
01:CA7A   8   8   DEC $3D           ; Spend one remaining delay tick.
01:CA7C   8   8   BRA $01:CAA6      ; Exit early even when the delay just reached zero.
```

### 01:CA7E

Turn a dry projectile with nonnegative horizontal speed.

```asm
; Source    M   X   Instruction       Interpretation
01:CA7E   8   8   LDA $37
01:CA80   8   8   AND #$07
01:CA82   8   8   BNE $01:CAA6      ; Only multiples of eight reach the heading test.
01:CA84   8   8   LDA $17
01:CA86   8   8   AND #$3F
01:CA88   8   8   SEC
01:CA89   8   8   SBC #$1E
01:CA8B   8   8   STA $0000         ; Save the low-six-bit heading minus $1E.
01:CA8E   8   8   CMP #$08
01:CA90   8   8   BEQ $01:CAA6      ; At sector 8 retain the current speed without a table read.
01:CA92   8   8   LDA $1B
01:CA94   8   8   BMI $01:CA9E      ; Negative horizontal speed selects the opposite turn.
01:CA96   8   8   INC $0000         ; Increment the sector on nonnegative horizontal speed.
01:CA99   8   8   LDA $0000
01:CA9C   8   8   BRA $01:CA54      ; Use the same masking and velocity table as wet steering.
```

### 01:CA9E

Turn a dry projectile with negative horizontal speed.

```asm
; Source    M   X   Instruction       Interpretation
01:CA9E   8   8   DEC $0000         ; Decrease the sector by one.
01:CAA1   8   8   LDA $0000
01:CAA4   8   8   BRA $01:CA54      ; Rejoin the common masked direction lookup.
```

### 01:CAA6

Dry early return.

```asm
; Source    M   X   Instruction       Interpretation
01:CAA6   8   8   RTS               ; The caller still integrates position on this update.
```

### 01:CAA7

Mode 4 uses the blocked-shot effect.

```asm
; Source    M   X   Instruction       Interpretation
01:CAA7   8   8   JSL $04D6E0       ; Invoke the shared service at the current shot position.
01:CAAB   8   8   BRA $01:CAB1      ; Skip the other impact service and share the count decrement.
```

### 01:CAAD

Modes 6 and 8 share contact retirement.

```asm
; Source    M   X   Instruction       Interpretation
01:CAAD   8   8   JSL $04D757       ; Both damage outcomes invoke the saved-contact effect service.
01:CAB1   8   8   DEC $0D15         ; Decrement the launcher count exactly once for any of these impact outcomes.
01:CAB4   8   8   JML $02D933       ; Clear the slot through the common weapon reset.
```

### 01:CAB8

Convert the chosen target into a stored sector.

```asm
; Source    M   X   Instruction       Interpretation
01:CAB8   8   8   PHP               ; Save the caller status before widening A and both indices.
01:CAB9   8   8   REP #$30
01:CABB  16  16   LDX $0C           ; Load the selected enemy slot address.
01:CABD  16  16   LDA $05
01:CABF  16  16   STA $0000         ; Stage shot X.
01:CAC2  16  16   LDA $08
01:CAC4  16  16   STA $0002         ; Stage shot Y.
01:CAC7  16  16   LDA $0005,X
01:CACA  16  16   STA $0004         ; Read the target X through the chosen slot base.
01:CACD  16  16   LDA $0008,X
01:CAD0  16  16   STA $0006         ; Stage target Y.
01:CAD3  16  16   JSL $04D323       ; Call the shared direction routine with both coordinate pairs.
01:CAD7  16  16   SEP #$20
01:CAD9   8  16   AND #$1F          ; Keep the low five direction bits.
01:CADB   8  16   LSR A             ; Halve the 32-way direction.
01:CADC   8  16   STA $3A           ; Save an aim sector from 0 to 15.
01:CADE   8  16   PLP               ; Restore the saved widths.
```

### 01:CADF

Return after successful acquisition.

```asm
; Source    M   X   Instruction       Interpretation
01:CADF   8   8   RTS               ; Resume the turn test with byte registers.
```

### 01:CAE0

Filter the enemy pool by activation, visibility, mode and damage.

```asm
; Source    M   X   Instruction       Interpretation
01:CAE0   8   8   PHP               ; Preserve input status, including both register widths.
01:CAE1   8   8   REP #$30
01:CAE3  16  16   LDX #$0000
01:CAE6  16  16   STZ $3B           ; Clear the candidate list byte count.
01:CAE8  16  16   LDA $0A
01:CAEA  16  16   AND #$00FF        ; Zero-extend the local weapon ID.
01:CAED  16  16   STA $0000         ; Save the ID as the damage column index.
01:CAF0  16  16   LDY #$0D18        ; Begin at enemy slot $0D18.
01:CAF3  16  16   SEP #$20
01:CAF5   8  16   LDA $0000,Y
01:CAF8   8  16   BEQ $01:CB2D      ; Skip zero activation bytes.
01:CAFA   8  16   LDA $000E,Y
01:CAFD   8  16   BEQ $01:CB2D      ; Skip unpresented slots with +$0E equal to zero.
01:CAFF   8  16   LDA $0001,Y
01:CB02   8  16   CMP #$02
01:CB04   8  16   BNE $01:CB2D      ; Accept only primary mode 2.
01:CB06   8  16   REP #$20
01:CB08  16  16   LDA $0028,Y
01:CB0B  16  16   AND #$00FF        ; Isolate the enemy damage-row byte.
01:CB0E  16  16   ASL A             ; Double the row index for a table of relative words.
01:CB0F  16  16   TAX
01:CB10  16  16   LDA $06E4A5,X     ; Read the row offset from bank $06.
01:CB14  16  16   CLC
01:CB15  16  16   ADC $0000         ; Add the weapon ID as a byte column, here $24.
01:CB18  16  16   TAX
01:CB19  16  16   LDA $06E4A5,X     ; Read the damage cell relative to the same table base.
01:CB1D  16  16   AND #$00FF
01:CB20  16  16   BEQ $01:CB2D      ; Reject zero damage values.
01:CB22  16  16   TYA
01:CB23  16  16   LDX $3B
01:CB25  16  16   STA $7FB808,X     ; Append the enemy address to the WRAM candidate array.
01:CB29  16  16   INC $3B           ; Count bytes, not actors.
01:CB2B  16  16   INC $3B           ; A second increment accounts for the high byte of this slot address.
```

### 03:A2F7

Check the live launcher count once per volley.

```asm
; Source    M   X   Instruction       Interpretation
03:A2F7   8   8   LDA $4D
03:A2F9   8   8   CMP #$06          ; Compare the current byte to six.
03:A2FB   8   8   BMI $03:A2FF      ; BMI selects admission for ordinary counts 0 through 5. This is a sign test on subtraction.
03:A2FD   8   8   SEC               ; Set carry to deny admission.
03:A2FE   8   8   RTS
```

### 03:A2FF

Allow a volley.

```asm
; Source    M   X   Instruction       Interpretation
03:A2FF   8   8   CLC               ; Return carry clear without reserving either weapon slot yet.
03:A300   8   8   RTS
```

### 03:A301

Create a pair in subtype order 1 then 0.

```asm
; Source    M   X   Instruction       Interpretation
03:A301   8   8   REP #$10          ; Widen indices while retaining byte A.
03:A303   8  16   LDA #$00
03:A305   8  16   XBA               ; Clear the hidden accumulator byte before forming a wide Y index.
03:A306   8  16   LDA $4B
03:A308   8  16   SEC
03:A309   8  16   SBC #$02          ; Subtract two from the launcher model.
03:A30B   8  16   TAY
03:A30C   8  16   LDA $B545,Y       ; Model 3 indexes $06:B546 for ID $24 with DBR $06. Model 2 selects $23 instead.
03:A30F   8  16   STA $0000         ; Keep the chosen weapon ID in scratch.
03:A312   8  16   LDY #$0001        ; Start with subtype 1, the near shot.
03:A315   8  16   JSL $02D8C4       ; Request one slot at a time. The search preserves Y and returns M8/X16.
03:A319   8  16   BNE $03:A334      ; The first failure ends the pair without undoing an earlier success.
03:A31B   8  16   INC $4D           ; Increment the live count only for an allocated slot. No second six-count guard occurs.
03:A31D   8  16   INC $0000,X       ; Activate the chosen slot.
03:A320   8  16   LDA $0000
03:A323   8  16   STA $000A,X       ; Store the model-specific ID.
03:A326   8  16   TYA
03:A327   8  16   STA $000B,X       ; Copy the loop index as subtype.
03:A32A   8  16   LDA $11
03:A32C   8  16   ORA #$29
03:A32E   8  16   STA $0011,X       ; Copy launcher flags merged with $29, retaining bit 6.
03:A331   8  16   DEY
03:A332   8  16   BPL $03:A315      ; Repeat for subtype zero if the first request succeeded.
03:A334   8  16   SEP #$30          ; Reset widths even on allocation failure.
03:A336   8   8   CLC               ; Carry clears regardless of the number admitted.
03:A337   8   8   RTS
```

### 02:D8C4

Search the nine player weapon slots.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C4   8  16   REP #$30          ; Widen A and both indices for a word availability test.
02:D8C6  16  16   LDX #$10D8        ; Begin at $10D8.
02:D8C9  16  16   LDA $0000,X
02:D8CC  16  16   BEQ $02:D8C1      ; A zero activation and mode word qualifies.
02:D8CE  16  16   TXA
02:D8CF  16  16   CLC
02:D8D0  16  16   ADC #$0040        ; Advance by $40 bytes.
02:D8D3  16  16   TAX
02:D8D4  16  16   CPX #$1318        ; Compare to exclusive bound $1318.
02:D8D7  16  16   BCC $02:D8C9      ; Continue for all nine candidates.
02:D8D9  16  16   SEP #$20
02:D8DB   8  16   LDA #$01          ; Return one and Z clear on exhaustion.
02:D8DD   8  16   RTL
```

### 01:CB2D

Step through fifteen 64-byte enemy records.

```asm
; Source    M   X   Instruction       Interpretation
01:CB2D  16  16   REP #$20          ; Normalize word A for both skip and match paths.
01:CB2F  16  16   TYA
01:CB30  16  16   CLC
01:CB31  16  16   ADC #$0040        ; Add the record stride.
01:CB34  16  16   CMP #$10D8
01:CB37  16  16   BCS $01:CB3C      ; Stop before $10D8. The last candidate slot base is $1098.
01:CB39  16  16   TAY
01:CB3A  16  16   BRA $01:CAF3      ; Reenter the byte filtering pass.
```

### 01:CB3C

Test the byte length of the target list.

```asm
; Source    M   X   Instruction       Interpretation
01:CB3C  16  16   LDA $3B
01:CB3E  16  16   BNE $01:CB43      ; A nonempty prefix enters the distance loop.
01:CB40  16  16   PLP               ; On an empty list restore the caller status.
```

### 01:CB41

Report no lock.

```asm
; Source    M   X   Instruction       Interpretation
01:CB41   8   8   CLC               ; Return carry clear without changing the retained sector.
01:CB42   8   8   RTS
```

### 01:CB43

Resolve the first ordinary candidate in slot order.

```asm
; Source    M   X   Instruction       Interpretation
01:CB43  16  16   LDY #$0000        ; Seed Y with zero, the default candidate-list byte offset.
01:CB46  16  16   LDX #$0000
01:CB49  16  16   STZ $0010         ; Reset the independent list cursor.
01:CB4C  16  16   LDA #$7FFF
01:CB4F  16  16   STA $0000         ; Seed comparison X distance with $7FFF.
01:CB52  16  16   STA $0002         ; Seed comparison Y distance with $7FFF as well.
01:CB55  16  16   LDA $7FB808,X     ; Load the next slot address from the packed list.
01:CB59  16  16   TAX
01:CB5A  16  16   LDA $0005,X
01:CB5D  16  16   SEC
01:CB5E  16  16   SBC $05
01:CB60  16  16   BPL $01:CB66      ; Keep a nonnegative X delta. Otherwise negate it as a word.
01:CB62  16  16   EOR #$FFFF
01:CB65  16  16   INC A
01:CB66  16  16   STA $0004         ; Save the horizontal magnitude.
01:CB69  16  16   LDA $0008,X
01:CB6C  16  16   SEC
01:CB6D  16  16   SBC $08
01:CB6F  16  16   BPL $01:CB75      ; Keep a nonnegative Y delta. Otherwise negate it as a word.
01:CB71  16  16   EOR #$FFFF
01:CB74  16  16   INC A
01:CB75  16  16   STA $0006         ; Save the vertical magnitude.
01:CB78  16  16   LDA $0004
01:CB7B  16  16   CMP $0000
01:CB7E  16  16   BMI $01:CB92      ; BMI skips replacement for a horizontal magnitude below the seed in ordinary map coordinates.
01:CB80  16  16   LDA $0006
01:CB83  16  16   CMP $0002
01:CB86  16  16   BMI $01:CB92      ; A smaller vertical magnitude also skips replacement.
01:CB88  16  16   STA $0002         ; Update the vertical threshold only if both checks pass.
01:CB8B  16  16   LDA $0004
01:CB8E  16  16   STA $0000         ; Replace the horizontal threshold too.
01:CB91  16  16   TXY               ; TXY copies the candidate slot base. This branch is not taken for ordinary stage distances.
01:CB92  16  16   INC $0010         ; The list cursor is independent of X, which currently contains a slot base.
01:CB95  16  16   INC $0010         ; Advance two bytes per entry.
01:CB98  16  16   LDX $0010
01:CB9B  16  16   CPX $3B
01:CB9D  16  16   BMI $01:CB55      ; Continue while the byte cursor is below the valid prefix length.
01:CB9F  16  16   TYX               ; Y remains zero under ordinary conditions, selecting the first list word.
01:CBA0  16  16   LDA $7FB808,X     ; Read the target slot base from that word.
01:CBA4  16  16   STA $0C           ; Keep the address at +$0C.
01:CBA6  16  16   PLP               ; Restore input status before returning success.
```

### 01:CBA7

Report acquisition.

```asm
; Source    M   X   Instruction       Interpretation
01:CBA7   8   8   SEC               ; Return carry set so the caller computes a new direction.
01:CBA8   8   8   RTS
```

### 02:D8C1

Return a free weapon record.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C1  16  16   SEP #$22          ; Set M and Z with X still wide and pointing at the first free slot.
02:D8C3   8  16   RTL
```

### 02:D933

Retire without clearing prior aim.

```asm
; Source    M   X   Instruction       Interpretation
02:D933   8   8   REP #$20
02:D935  16   8   STZ $00           ; Clear activation and mode.
02:D937  16   8   STZ $02           ; Clear the next pair.
02:D939  16   8   STZ $0E           ; Clear the presentation and flag bytes.
02:D93B  16   8   STZ $2C           ; Clear the word at +$2C. The fractional positions and +$3A are outside all four writes.
02:D93D  16   8   SEP #$20          ; Return to byte A.
02:D93F   8   8   RTL
```

### 02:D636

Check the integer projectile against the camera margin.

```asm
; Source    M   X   Instruction       Interpretation
02:D636   8   8   REP #$20
02:D638  16   8   SEC
02:D639  16   8   LDA $05
02:D63B  16   8   SBC $1E5D         ; Compute integer X minus camera left.
02:D63E  16   8   CLC
02:D63F  16   8   ADC #$0020
02:D642  16   8   CMP #$0140
02:D645  16   8   BCS $02:D656      ; After adding 32 reject an unsigned result of 320 or more.
02:D647  16   8   SEC
02:D648  16   8   LDA $08
02:D64A  16   8   SBC $1E60         ; Compute integer Y minus camera top.
02:D64D  16   8   CLC
02:D64E  16   8   ADC #$0020
02:D651  16   8   CMP #$0120
02:D654  16   8   BCC $02:D65B      ; After adding 32 accept values below 288. Nearby accepted offsets are X -32..287 and Y -32..255.
02:D656  16   8   SEP #$20
02:D658   8   8   STZ $0E           ; Clear the visibility byte outside the window.
02:D65A   8   8   RTL
```

### 02:D65B

Mark a visible projectile.

```asm
; Source    M   X   Instruction       Interpretation
02:D65B  16   8   SEP #$20
02:D65D   8   8   LDA #$81
02:D65F   8   8   STA $0E           ; Set +$0E to $81.
02:D661   8   8   SEP #$30          ; Restore byte A and X.
02:D663   8   8   LDX $12
02:D665   8   8   BPL $02:D669      ; Nonnegative presentation offsets go directly to the service table.
02:D667   8   8   LDX #$0A          ; The alternate slot value becomes $0A.
02:D669   8   8   JMP ($D66C,X)     ; Delegate to the selected presentation worker. No media data is part of this review.
```

### 02:D78E

Integrate both fractional coordinates.

```asm
; Source    M   X   Instruction       Interpretation
02:D78E   8   8   PHP               ; Save widths and status.
02:D78F   8   8   REP #$21          ; Widen A and clear carry for X addition.
02:D791  16   8   LDA $04
02:D793  16   8   ADC $1A
02:D795  16   8   STA $04           ; Store the fraction and low integer byte together.
02:D797  16   8   SEP #$20
02:D799   8   8   LDA #$00
02:D79B   8   8   BIT $1B
02:D79D   8   8   BPL $02:D7A0      ; Nonnegative speed needs zero sign extension.
02:D79F   8   8   DEC A
02:D7A0   8   8   ADC $06
02:D7A2   8   8   STA $06           ; Complete the upper X byte after propagating carry.
02:D7A4   8   8   REP #$20
02:D7A6  16   8   SEC
02:D7A7  16   8   LDA $07
02:D7A9  16   8   SBC $1C           ; Subtract the signed upward speed from Y.
02:D7AB  16   8   STA $07           ; Store the low position word.
02:D7AD  16   8   SEP #$20
02:D7AF   8   8   STZ $0000         ; Prepare a zero sign extension.
02:D7B2   8   8   BIT $1D
02:D7B4   8   8   BPL $02:D7B9      ; Negative speed uses $FF instead.
02:D7B6   8   8   DEC $0000
02:D7B9   8   8   LDA $09
02:D7BB   8   8   SBC $0000
02:D7BE   8   8   STA $09           ; Complete the high Y byte with borrow.
02:D7C0   8   8   PLP               ; Restore the incoming status.
```

### 02:D7C1

Return after motion.

```asm
; Source    M   X   Instruction       Interpretation
02:D7C1   8   8   RTL               ; Return to the visibility tail with M8/X8.
```

### 02:DF16

Select the stage 4 water threshold.

```asm
; Source    M   X   Instruction       Interpretation
02:DF16  16   8   PHP               ; Preserve the caller status.
02:DF17  16   8   REP #$20
02:DF19  16   8   STA $0002         ; Stage integer Y in scratch.
02:DF1C  16   8   LDA $1FAE
02:DF1F  16   8   AND #$00FF        ; Isolate the current stage byte.
02:DF22  16   8   CMP #$0004
02:DF25  16   8   BNE $02:DF2F      ; Other stage numbers continue to the next selection.
02:DF27  16   8   LDA #$03C0
02:DF2A  16   8   STA $0000         ; On stage 4 use 960 pixels.
02:DF2D  16   8   BRA $02:DF4E      ; Test the shared water-enable bit.
```

### 02:DF2F

Select the stage 11 water threshold.

```asm
; Source    M   X   Instruction       Interpretation
02:DF2F  16   8   CMP #$000B
02:DF32  16   8   BNE $02:DF4C      ; Other stage numbers take the dry path.
02:DF34  16   8   LDA $1E5D
02:DF37  16   8   CMP #$1000
02:DF3A  16   8   BCS $02:DF44      ; Compare camera left with 4096 as an unsigned word.
02:DF3C  16   8   LDA #$0830
02:DF3F  16   8   STA $0000         ; Below 4096 use 2096 pixels.
02:DF42  16   8   BRA $02:DF4E      ; Join the enable test.
```

### 02:DF44

Use the second stage 11 threshold.

```asm
; Source    M   X   Instruction       Interpretation
02:DF44  16   8   LDA #$0200
02:DF47  16   8   STA $0000         ; At camera left 4096 and above use 512 pixels.
02:DF4A  16   8   BRA $02:DF4E      ; Continue to the enable test.
```

### 02:DF4C

Other stages.

```asm
; Source    M   X   Instruction       Interpretation
02:DF4C  16   8   BRA $02:DF61      ; Skip the threshold comparison and return dry.
```

### 02:DF4E

Require the water-enable bit and sufficient depth.

```asm
; Source    M   X   Instruction       Interpretation
02:DF4E  16   8   LDA $1F53
02:DF51  16   8   BIT #$0001        ; Test bit 0 of the word at $1F53.
02:DF54  16   8   BEQ $02:DF61      ; A clear flag forces dry even on a recognized stage.
02:DF56  16   8   LDA $0002
02:DF59  16   8   CMP $0000         ; Compare the original integer Y with the selected surface.
02:DF5C  16   8   BMI $02:DF61      ; A negative subtraction result takes the dry path. Equality is wet.
02:DF5E  16   8   PLP               ; Restore status before setting carry.
```

### 02:DF5F

Return wet.

```asm
; Source    M   X   Instruction       Interpretation
02:DF5F  16   8   SEC               ; Carry set chooses the wet handler.
02:DF60  16   8   RTL
```

### 02:DF61

Restore status on the dry path.

```asm
; Source    M   X   Instruction       Interpretation
02:DF61  16   8   PLP               ; Restore the caller status.
```

### 02:DF62

Return dry.

```asm
; Source    M   X   Instruction       Interpretation
02:DF62  16   8   CLC               ; Carry clear chooses the dry handler.
02:DF63  16   8   RTL
```

### 80:DB9F

Ordinary weapon scan.

```asm
; Source    M   X   Instruction       Interpretation
80:DB9F   8   8   REP #$20
80:DBA1  16   8   LDA #$10D8        ; Begin at $10D8.
80:DBA4  16   8   TCD               ; Install the candidate address as D.
80:DBA5  16   8   SEP #$30          ; Normalize to M8/X8 each iteration.
80:DBA7   8   8   LDA $00
80:DBA9   8   8   BEQ $80:DBAE      ; Skip a zero active byte.
80:DBAB   8   8   JSR $DBEF         ; Enter the dispatch including the position snapshot.
80:DBAE   8   8   LDA $1F25
80:DBB1   8   8   BNE $80:DBDC      ; A scheduling flag can transfer to the companion loop.
80:DBB3   8   8   REP #$21
80:DBB5  16   8   TDC
80:DBB6  16   8   ADC #$0040        ; Add the 64-byte stride.
80:DBB9  16   8   CMP #$1318
80:DBBC  16   8   BCC $80:DBA4      ; Continue below $1318.
80:DBBE  16   8   SEP #$30          ; Restore both byte widths.
80:DBC0   8   8   RTS
```

### 80:DBC1

Alternate scheduling path.

```asm
; Source    M   X   Instruction       Interpretation
80:DBC1   8   8   REP #$20
80:DBC3  16   8   LDA #$10D8        ; Select the same player weapon pool.
80:DBC6  16   8   TCD               ; Install the slot base in D.
80:DBC7  16   8   SEP #$30          ; Set byte widths.
80:DBC9   8   8   LDA $00
80:DBCB   8   8   BEQ $80:DBDC      ; Skip empty records.
80:DBCD   8   8   BPL $80:DBD4      ; Nonnegative activation takes the presentation-only route.
80:DBCF   8   8   JSR $DBF9         ; Enter the same dispatch after the coordinate snapshot on a negative activation byte.
80:DBD2   8   8   BRA $80:DBDC      ; Continue to the scheduling test.
```

### 80:DBD4

Alternate visibility pass and common scheduling test.

```asm
; Source    M   X   Instruction       Interpretation
80:DBD4   8   8   LDA $0E
80:DBD6   8   8   BPL $80:DBDC      ; Skip the presentation service unless bit 7 is set.
80:DBD8   8   8   JSL $02D636       ; Invoke the presentation service without advancing the weapon.
80:DBDC   8   8   LDA $1F25
80:DBDF   8   8   BEQ $80:DBAE      ; A clear scheduling byte goes to the ordinary increment path.
80:DBE1   8   8   REP #$21
80:DBE3  16   8   TDC
80:DBE4  16   8   ADC #$0040        ; Step 64 bytes.
80:DBE7  16   8   CMP #$1318
80:DBEA  16   8   BCC $80:DBC6      ; Repeat to the exclusive end $1318.
80:DBEC  16   8   SEP #$30          ; Restore byte registers.
80:DBEE   8   8   RTS
```

### 03:986D

Example swimming admission route.

```asm
; Source    M   X   Instruction       Interpretation
03:986D   8   8   LDA $3B
03:986F   8   8   BIT #$40
03:9871   8   8   BEQ $03:987B      ; If bit 6 of the input byte is clear skip firing.
03:9873   8   8   JSR $A2F7         ; Check the live count once for the entire volley.
03:9876   8   8   BCS $03:987B      ; A denied volley skips allocation.
03:9878   8   8   JSR $A301         ; Enter the model-dependent pair launcher directly.
03:987B   8   8   JSR $A25C         ; Continue the swimming state.
```

### 04:D323

Resolve the 32-way target direction from two staged integer points.

```asm
; Source    M   X   Instruction       Interpretation
04:D323  16  16   PHP
04:D324  16  16   REP #$20          ; Widen A and narrow the octant indices.
04:D326  16  16   SEP #$10
04:D328  16   8   PHD
04:D329  16   8   LDA #$0000
04:D32C  16   8   TCD               ; Borrow direct page zero.
04:D32D  16   8   LDX #$00
04:D32F  16   8   LDA $04
04:D331  16   8   SEC
04:D332  16   8   SBC $00           ; Compute target X minus weapon X.
04:D334  16   8   STA $08
04:D336  16   8   BPL $04:D344      ; Nonnegative X skips the left-side adjustment.
04:D338  16   8   EOR #$FFFF
04:D33B  16   8   INC A
04:D33C  16   8   STA $08           ; Save the absolute X magnitude.
04:D33E  16   8   TXA
04:D33F  16   8   CLC
04:D340  16   8   ADC #$0020        ; Add $20 to the lookup index for negative X.
04:D343  16   8   TAX
04:D344  16   8   LDA $02
04:D346  16   8   SEC
04:D347  16   8   SBC $06           ; Use weapon Y minus target Y to make upward positive.
04:D349  16   8   STA $0A
04:D34B  16   8   BPL $04:D359      ; Nonnegative upward displacement needs no lower-half adjustment.
04:D34D  16   8   EOR #$FFFF
04:D350  16   8   INC A
04:D351  16   8   STA $0A           ; Save the absolute vertical magnitude.
04:D353  16   8   TXA
04:D354  16   8   CLC
04:D355  16   8   ADC #$0010        ; Add $10 for a lower target.
04:D358  16   8   TAX
04:D359  16   8   LDA $0A
04:D35B  16   8   CMP $08
04:D35D  16   8   BCS $04:D36D      ; If vertical magnitude is at least horizontal magnitude, retain this ordering.
04:D35F  16   8   PHA
04:D360  16   8   LDA $08
04:D362  16   8   STA $0A
04:D364  16   8   PLA
04:D365  16   8   STA $08           ; Otherwise swap so scratch +$08 always holds the smaller magnitude.
04:D367  16   8   TXA
04:D368  16   8   CLC
04:D369  16   8   ADC #$0008        ; Add 8 to record the axis swap.
04:D36C  16   8   TAX
04:D36D  16   8   LDA $08
04:D36F  16   8   ASL A
04:D370  16   8   ASL A
04:D371  16   8   ASL A
04:D372  16   8   STA $08           ; Multiply the smaller magnitude by eight in word arithmetic.
04:D374  16   8   LDA $0A
04:D376  16   8   ASL A
04:D377  16   8   STA $0C           ; Save twice the larger magnitude as the step.
04:D379  16   8   LDY #$04          ; Limit refinement to four increments.
04:D37B  16   8   LDA $0A
04:D37D  16   8   CMP $08
04:D37F  16   8   BCS $04:D38C      ; Stop when the current odd multiple of the larger magnitude is at least eight times the smaller.
04:D381  16   8   LDA $0A
04:D383  16   8   CLC
04:D384  16   8   ADC $0C
04:D386  16   8   STA $0A           ; Increase the threshold by two times the larger magnitude.
04:D388  16   8   INX               ; Advance the lookup index by one.
04:D389  16   8   DEY
04:D38A  16   8   BNE $04:D37B      ; Compare up to four thresholds.
04:D38C  16   8   PLD               ; Restore the weapon direct page.
04:D38D  16   8   SEP #$20
04:D38F   8   8   LDA $B42C,X       ; Look up the byte at DBR:$B42C plus X. The three sign and swap bits contribute a multiple of eight, refinement adds 0 through 4.
04:D392   8   8   PLP               ; Restore caller status, here M16/X16.
```

### 04:D393

Return the quantized byte in the low accumulator.

```asm
; Source    M   X   Instruction       Interpretation
04:D393  16  16   RTL               ; The caller narrows A and masks off the high direction bits.
```

## Sources

- `docs/levels/native-spatial-triggers.md`
- `docs/parity/native-dispatch/x3.md`
- `docs/parity/native-code/x3/x3-triad-thunder.md`
- `XSharp/Engine/Entities/Weapons/X3RideArmorShotControl.cs`
- `XSharp/Engine/Entities/Weapons/X3RideArmorShot.cs`
- `XSharp.Tests/X3RideArmorShotTests.cs`
- `XSharp/Engine/X3Water.cs`
- `XSharp/Engine/Entities/Objects/Breakable.cs`
- `XSharp/Engine/Entities/Entity.cs`
- `XSharp/Engine/Entities/Sprite.cs`
- `docs/parity/native-code/x3/x3-event-0c.md`

## Open questions

- The managed target finder uses native targeting state where available and additional entity filters and ordering fallbacks otherwise. The ROM enumerates fifteen fixed enemy slots, using activation, submission, mode and damage-row bytes. Equivalence under different scheduling or unbound slots needs runtime evidence.
- The managed path also tests dynamic water. This specific native call tests stage, camera, bit 0 of $1F53 and integer Y. Whether the host supplies equivalent water state in all scenes remains unverified.
- Slot cleanup and launch both leave +$3A untouched. Without the original pool the managed launcher begins at zero. The unusual replacement branch at $01:CB91 copies a slot base into Y but ordinary map distances skip it. No claim is made about extreme coordinate differences.
- The absolute launch and direction tables use DBR $06 as supported by the local X3 documentation and sampled values. The impact services and external receiver transitions are only identified here. Arithmetic comparisons used 16 velocity pairs, all 4096 current-sector and retained-byte combinations and 512 clock steps. Those arithmetic checks were independent of the subsequent CPU and .NET tests below.
- Regression. test_x3_current_motors.py runs wet Frog Dash at visit 1 and Shot at 14 and 46, testing adjacent starting X coordinates 3887, 3888 and 3889 at Y=1183. Both volleys pass $03:A323 twice. Rightward far slots D=$1118 then $1158 start at integer (start+47,1150) and (start+92,1161), with Y two pixels above the armor. Upper defeats occur at t42,41,40 respectively, all at X=4023. Lower defeats occur at t57 at X=4023,4024,4025.
- The $06:BBF2 shot box and $06:BDED motor box have half extents (9,5) and (16,32). For start X=3888 at t41 the far shot reaches (4023+200/256,1140+204/256). At X separation exactly 25 the native path reaches $04:CEDC and $04:CF0E before $07:BA49. DBR=$06, row 12 read through $E4A5 and column $24 read at $E9F5 supply damage 16 against 15 HP. The next enemy visit publishes its bit. This test starts after controlled setup and does not claim a continuous input route from checkpoint.
- XSharp. The numeric comparison in docs/parity/native-x3-current-motors/README.md uses the original centers and an isolated real shot and receiver. All 120 paired positions through first damage agree in Q8. At 62966228 the four equality cases first overlap one visit later. All six cases apply damage in the visit following the first managed overlap. This test omits other targets and the engine level scheduler.
