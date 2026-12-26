# X3 — Vile escape floor release chain and fall speed

X3 USA SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. Type 3 ID $39 enters $3C:B1B6 through $80:FC24. Stage $09 has three root records at source indices 66, 67 and 69 with parameters 0, 1 and 2, X positions 3976, 4200 and 4504, and Y 424. The root moves to Y 423. Horizontal admission leads to a one-call delay. Each release patches its own map first, decrements the remaining count and optionally creates the next falling floor in a free enemy slot. No parent link is installed. The three chains cover 8, 10 and 8 columns. The final two selector sequences overlap by two bytes at $06:C60E. On an unobstructed fall from rest the first integration descends 64 subpixels, then a sign test immediately stores a downward speed of 1024 subpixels per call and clears acceleration. This differs from the gradual acceleration implemented in VileFloor.OnThink. These are static control-flow and data results, not a frame comparison.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Floor record at D | +$00 | 1 | Active byte in a 64-byte enemy slot. The allocator tests the first word and the ordinary pass tests the low byte. | `80:DCC8`, `02:D8AC`, `3C:B293`, `02:D92A` |
| Floor record at D | +$01 | 1 | Even byte offset into the mode table. Zero initializes a placed block, two runs and four clears the landed record. | `3C:B1B6`, `3C:B1CE`, `3C:B284`, `3C:B2AC` |
| Floor record at D | +$02 | 1 | Even phase offset. Zero checks X, two counts down, four falls. Children start directly at two. | `3C:B1D3`, `3C:B21D`, `3C:B240`, `3C:B25F`, `3C:B2AF` |
| Floor record at D | +$04 | 3 | Horizontal position, one fractional byte and a little-endian integer word. A child receives only the integer word plus sixteen pixels. | `3C:B2C8`, `3C:B2CE`, `02:D795` |
| Floor record at D | +$07 | 3 | Vertical position with eight fractional bits. Root initialization changes only the integer word. A child retains its own slot fraction. | `3C:B1E2`, `3C:B1E5`, `3C:B2D3`, `02:D7AB` |
| Floor record at D | +$0A | 1 | Type 3 ID $39. A successor is the same controller in a separate slot. | `80:DD20`, `3C:B298` |
| Floor record at D | +$0B | 1 | Section number, observed as zero, one or two. It indexes byte counts and radii directly and the sequence pointers at twice the index. | `3C:B1D9`, `3C:B232`, `3C:B2B2`, `3C:B30E` |
| Floor record at D | +$12 | 1 | Submission selector. The root switches from $0C to $04 on admission. The child constructor here does not explicitly store this field. | `3C:B1D7`, `3C:B248` |
| Floor record at D | +$1A | 2 | Signed horizontal speed in 1/256 pixel units. The child constructor clears it. | `3C:B2DE`, `02:D7EF`, `02:D793` |
| Floor record at D | +$1C | 2 | Signed 8.8 vertical speed. Negative values move downward because integration subtracts the word. The clear-air branch writes $FC00 after the first step from rest. | `3C:B2DB`, `02:D7D9`, `02:D7A9`, `3C:B336` |
| Floor record at D | +$1E | 1 | Signed vertical acceleration in subpixels per update squared. Seed $40 then clear on the nonnegative comparison result. | `3C:B25B`, `3C:B2C3`, `02:D7C6`, `3C:B33A` |
| Floor record at D | +$1F | 1 | Signed horizontal acceleration, independent of the vertical byte. A child only explicitly sets +1E in the controller. | `02:D7DC`, `02:D7E6` |
| Floor record at D | +$20 | 2 | Collision record pointer, normally $06:C5E8. Two five-byte records each have zero center offsets and half extents seven by seven. | `3C:B1EA`, `3C:B2D8`, `04:C0FB`, `04:C194` |
| Floor record at D | +$22 | 4 | Saved integer X and Y from the ordinary object pass. The vertical comparison checks the prior integer Y before consulting velocity. | `80:DD14`, `80:DD18`, `04:C128` |
| Floor record at D | +$2B | 1 | Terrain flags. Accepted lower-edge contact sets bit two. The actor queues retirement only when this bit survives. | `04:C10C`, `04:C542`, `3C:B27C` |
| Floor record at D | +$2C | 1 | Player contact flags. Bit zero selects rider displacement. This field is distinct from the absolute patch scratch at $002C. | `3C:B264`, `3C:B26E` |
| Floor record at D | +$34 | 1 | Delay measured in calls of this slot. One for an admitted root, eight for a new child. DEC occurs before the zero test. | `3C:B244`, `3C:B24B`, `3C:B2BE` |
| Floor record at D | +$35 | 1 | Remaining columns including the current one. The offset is original width minus this value before the release decrement. | `3C:B1DE`, `3C:B252`, `3C:B2B9`, `3C:B304` |
| Data bank $06 | $C5F2 | 3 | Section widths 8, 10 and 8. There is no local validation of an out-of-range parameter. | `3C:B1DB`, `3C:B300` |
| Data bank $06 | $C5F5 | 3 | Radii 5, 10 and 14 pixels. The recorded integer X windows are [3971,3981), [4190,4210) and [4490,4518). | `3C:B234`, `02:DAAE`, `02:DAB1` |
| Data bank $06 | $C5F8 | 6 | Three little-endian sequence words. The first eight selectors are 0,0,1,0 twice. The ten entries at $C606 and eight at $C60E are all 2. They share bytes $C60E and $C60F. | `3C:B315`, `3C:B319`, `3C:B31D` |
| Absolute low WRAM | $002C | 4 | Scratch X and Y words supplied to the patch service. The service temporarily sets D to zero. | `3C:B2F4`, `3C:B2F9`, `02:C496`, `02:C49F` |
| Data bank $05 | $E7B5 | 6 | Three patch pointers. The stage word at $E74B gives displacement $007C from $E739. Selector index is doubled. | `02:C42F`, `02:C433` |
| Stage 09 patch descriptor in bank $05 | +$00 | 9 | Byte zero selects foreground, control $83 encodes a single cell. Two zero coordinate words follow, then a little-endian offset from the descriptor to its map word, then a zero terminator. | `02:C447`, `02:C473`, `02:C493`, `02:C49C`, `02:C4A5` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:FAA1` | `24 FC` | `80` | `80:FC24` | `80:DD24` | Program-bank directory at $80:FA2F plus twice $39. |
| `80:FC25` | `B6 B1 3C` | encoded | `3C:B1B6` | `80:FC24` | Long-call operand used by the ID $39 veneer. |
| `3C:B1BC` | `C8 B1` | `3C` | `3C:B1C8` | `3C:B1B8` | Mode $00 selects root initialization. |
| `3C:B1BE` | `16 B2` | `3C` | `3C:B216` | `3C:B1B8` | Mode $02 selects ordinary processing. |
| `3C:B1C0` | `29 B2` | `3C` | `3C:B229` | `3C:B1B8` | Mode $04 selects impact exit. |
| `3C:B1C2` | `F8 B1` | `3C` | `3C:B1F8` | `3C:B1B8` | Mode $06 selects first resume. |
| `3C:B1C4` | `0B B2` | `3C` | `3C:B20B` | `3C:B1B8` | Mode $08 selects second resume. |
| `3C:B1C6` | `11 B2` | `3C` | `3C:B211` | `3C:B1B8` | Mode $0A selects stun. |
| `3C:B223` | `32 B2` | `3C` | `3C:B232` | `3C:B21F` | Phase $00 selects horizontal gate. |
| `3C:B225` | `4B B2` | `3C` | `3C:B24B` | `3C:B21F` | Phase $02 selects delayed release. |
| `3C:B227` | `62 B2` | `3C` | `3C:B262` | `3C:B21F` | Phase $04 selects fall. |
| `06:C5F8` | `FE C5` | `06` | `06:C5FE` | `3C:B315` | Section 0 byte sequence in DB $06. |
| `05:E7B5` | `E4 ED` | `05` | `05:EDE4` | `02:C433` | Selector 0 descriptor in DB $05. |
| `06:C5FA` | `06 C6` | `06` | `06:C606` | `3C:B315` | Section 1 byte sequence in DB $06. |
| `05:E7B7` | `ED ED` | `05` | `05:EDED` | `02:C433` | Selector 1 descriptor in DB $05. |
| `06:C5FC` | `0E C6` | `06` | `06:C60E` | `3C:B315` | Section 2 byte sequence in DB $06. |
| `05:E7B9` | `F6 ED` | `05` | `05:EDF6` | `02:C433` | Selector 2 descriptor in DB $05. |
| `04:C553` | `D3 C5` | `04` | `04:C5D3` | `04:C537` | Program-bank zero-surface method, indexed by twice the low six collision bits. |
| `3C:B250` | `F0 B2` | `3C` | `3C:B2F0` | `3C:B24F` | Patch current map. |
| `3C:B257` | `8B B2` | `3C` | `3C:B28B` | `3C:B256` | Request the next column. |
| `3C:B288` | `2A B3` | `3C` | `3C:B32A` | `3C:B287` | Apply post-move speed comparison. |
| `3C:B21B` | `3F B3` | `3C` | `3C:B33F` | `3C:B21A` | Refresh the mirror. |
| `04:C112` | `26 C1` | `04` | `04:C126` | `04:C111` | Select vertical probes. |
| `04:C1AC` | `F7 C4` | `04` | `04:C4F7` | `04:C1AB` | Bottom center sample. |
| `3C:B238` | `99 DA 02` | encoded | `02:DA99` | `3C:B237` | Horizontal interval. |
| `3C:B28E` | `A7 D8 02` | encoded | `02:D8A7` | `3C:B28D` | First-free enemy slot. |
| `3C:B26B` | `C2 D7 02` | encoded | `02:D7C2` | `3C:B26A` | Accelerate and integrate. |
| `3C:B279` | `F7 C0 04` | encoded | `04:C0F7` | `3C:B278` | Terrain resolver. |
| `3C:B326` | `11 C4 02` | encoded | `02:C411` | `3C:B325` | Stage map update. |
| `3C:B22A` | `E0 D6 04` | encoded | `04:D6E0` | `3C:B229` | Impact request. |
| `3C:B22E` | `28 D9 02` | encoded | `02:D928` | `3C:B22D` | Record clear. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DCC0

Ordinary type 3 scan in ascending slot order.

```asm
; Source    M   X   Instruction       Interpretation
80:DCC0   8   8   REP #$20
80:DCC2  16   8   LDA #$0D18        ; Begin at $0D18.
80:DCC5  16   8   TCD
80:DCC6  16   8   SEP #$30          ; Force byte accumulator and indices before each test.
80:DCC8   8   8   LDA $00
80:DCCA   8   8   BEQ $80:DCCF      ; Skip a zero activity byte.
80:DCCC   8   8   JSR $DD10         ; Snapshot and dispatch the occupied record.
80:DCCF   8   8   LDA $1F27
80:DCD2   8   8   BNE $80:DCFD      ; A nonzero global flag switches to the alternate iteration path.
80:DCD4   8   8   REP #$21
80:DCD6  16   8   TDC
80:DCD7  16   8   ADC #$0040        ; Advance by $40 bytes.
80:DCDA  16   8   CMP #$10D8
80:DCDD  16   8   BCC $80:DCC5      ; Below $10D8, continue to the next slot. A child in a higher slot can participate in the same ordinary pass.
80:DCDF  16   8   SEP #$30
80:DCE1   8   8   RTS
```

### 80:DD10

Snapshot position and index the type 3 directory.

```asm
; Source    M   X   Instruction       Interpretation
80:DD10   8   8   REP #$20
80:DD12  16   8   LDA $05
80:DD14  16   8   STA $22           ; Save integer X at +22.
80:DD16  16   8   LDA $08
80:DD18  16   8   STA $24           ; Save integer Y at +24 for movement and rider transfer.
80:DD1A  16   8   SEP #$20
80:DD1C   8   8   LDA #$80
80:DD1E   8   8   TRB $0E           ; Clear the submission high bit.
80:DD20   8   8   LDA $0A
80:DD22   8   8   ASL A             ; Double the byte ID. $39 yields $72.
80:DD23   8   8   TAX
80:DD24   8   8   JMP ($FA2F,X)     ; The program-bank word at $80:FA2F plus $72 gives the veneer at $80:FC24.
```

### 80:FC24

Type 3 floor veneer.

```asm
; Source    M   X   Instruction       Interpretation
80:FC24   8   8   JSL $3CB1B6       ; Long call into bank $3C. The bank-zero mirror in older documentation resolves the same physical bytes.
80:FC28   8   8   RTS               ; Return to the slot pass.
```

### 3C:B1B6

Mode dispatch for one block.

```asm
; Source    M   X   Instruction       Interpretation
3C:B1B6   8   8   LDX $01           ; Use the even mode byte directly as X.
3C:B1B8   8   8   JSR ($B1BC,X)     ; Six program-bank words precede initialization. No local bounds test.
3C:B1BB   8   8   RTL               ; Return after the selected short routine.
```

### 3C:B1C8

Initialize a placed root. Children skip this routine.

```asm
; Source    M   X   Instruction       Interpretation
3C:B1C8   8   8   JSL $02E15C       ; The common initializer uses five times (ID minus one). Row $06:E3A6 is selected here. It clears both velocities and accelerations and returns M8 X8.
3C:B1CC   8   8   LDA #$02
3C:B1CE   8   8   STA $01           ; Switch to mode two.
3C:B1D0   8   8   LSR A
3C:B1D1   8   8   STA $30           ; Shifting two gives one for the common timer or scan guard.
3C:B1D3   8   8   STZ $02           ; Begin at the proximity check.
3C:B1D5   8   8   LDA #$0C
3C:B1D7   8   8   STA $12           ; Set submission selector $0C. The corresponding $02:D66C table entry is an RTL at $02:D68E.
3C:B1D9   8   8   LDX $0B           ; Index directly by section byte.
3C:B1DB   8   8   LDA $C5F2,X       ; Read the section length from DB:$C5F2 plus index.
3C:B1DE   8   8   STA $35           ; Initialize the remaining column count, including this root.
3C:B1E0   8   8   REP #$20
3C:B1E2  16   8   LDA $08
3C:B1E4  16   8   DEC A
3C:B1E5  16   8   STA $08           ; Subtract one from the integer Y word, retaining the fraction.
3C:B1E7  16   8   LDA #$C5E8
3C:B1EA  16   8   STA $20           ; Install $C5E8 in the collision pointer.
3C:B1EC  16   8   SEP #$20
3C:B1EE   8   8   LDA #$00
3C:B1F0   8   8   JSL $04B967       ; Load selector zero.
3C:B1F4   8   8   JSR $B33F         ; Refresh the palette mirror once. No proximity check on this call.
3C:B1F7   8   8   RTS
```

### 3C:B1F8

Mode six recovery.

```asm
; Source    M   X   Instruction       Interpretation
3C:B1F8   8   8   LDA #$02
3C:B1FA   8   8   STA $01           ; Restore mode two.
3C:B1FC   8   8   BRA $3C:B216      ; Join the ordinary body immediately.
```

### 3C:B20B

Mode eight recovery.

```asm
; Source    M   X   Instruction       Interpretation
3C:B20B   8   8   LDA #$02
3C:B20D   8   8   STA $01           ; Restore mode two.
3C:B20F   8   8   BRA $3C:B216      ; Join the ordinary body immediately.
```

### 3C:B211

Mode ten shared processing.

```asm
; Source    M   X   Instruction       Interpretation
3C:B211   8   8   JSL $02DDF6       ; Delegate to the common stun helper. No ordinary phase dispatch on this route.
3C:B215   8   8   RTS
```

### 3C:B216

Present before updating the current phase.

```asm
; Source    M   X   Instruction       Interpretation
3C:B216   8   8   JSL $02D636       ; Submit the old position. There is no lifetime test or conditional exit here.
3C:B21A   8   8   JSR $B33F         ; Repeat the mirror refresh and restore M8 X8.
3C:B21D   8   8   LDX $02           ; Use the phase byte without doubling.
3C:B21F   8   8   JSR ($B223,X)     ; Three words map zero, two and four to waiting, delayed release and falling.
3C:B222   8   8   RTS
```

### 3C:B229

Impact exit on the next mode dispatch.

```asm
; Source    M   X   Instruction       Interpretation
3C:B229   8   8   JSL $04D6E0       ; Request the common impact effect. Allocation success is not required.
3C:B22D   8   8   JSL $02D928       ; Jump into the shared word-clear entry, skipping the optional source byte release in $02:D917.
3C:B231   8   8   RTS
```

### 3C:B232

Check only horizontal player distance.

```asm
; Source    M   X   Instruction       Interpretation
3C:B232   8   8   LDX $0B
3C:B234   8   8   LDY $C5F5,X       ; Use radii 5, 10 or 14 for the three section parameters.
3C:B237   8   8   JSL $02DA99       ; The helper receives the radius in Y8 and returns carry clear inside the interval.
3C:B23B   8   8   BCC $3C:B23E      ; In range, arm a one-call delay. A miss simply returns.
3C:B23D   8   8   RTS
```

### 3C:B23E

Arm a root without patching yet.

```asm
; Source    M   X   Instruction       Interpretation
3C:B23E   8   8   LDA #$02
3C:B240   8   8   STA $02           ; Select the delay routine.
3C:B242   8   8   LDA #$01
3C:B244   8   8   STA $34           ; The next decrement reaches zero.
3C:B246   8   8   LDA #$04
3C:B248   8   8   STA $12           ; Change the root's submission selector to four.
3C:B24A   8   8   RTS
```

### 3C:B24B

Patch one column and optionally continue the chain.

```asm
; Source    M   X   Instruction       Interpretation
3C:B24B   8   8   DEC $34
3C:B24D   8   8   BNE $3C:B261      ; Wait until the pre-decremented byte reaches zero.
3C:B24F   8   8   JSR $B2F0         ; Patch the current cell before changing the remaining count.
3C:B252   8   8   DEC $35           ; Consume this column.
3C:B254   8   8   BEQ $3C:B259      ; Zero terminates the chain normally.
3C:B256   8   8   JSR $B28B         ; Attempt one child. Failure does not undo the patch or cause a retry.
3C:B259   8   8   LDA #$40
3C:B25B   8   8   STA $1E           ; Set vertical acceleration to $40.
3C:B25D   8   8   LDA #$04
3C:B25F   8   8   STA $02           ; Select falling for the next call. This update does not integrate velocity.
3C:B261   8   8   RTS
```

### 3C:B262

Falling update orders support, integration, rider transfer and terrain tests.

```asm
; Source    M   X   Instruction       Interpretation
3C:B262   8   8   LDA #$80
3C:B264   8   8   STA $2C           ; Seed contact flags with only bit seven.
3C:B266   8   8   JSL $04BFAE       ; Resolve player contact at the current origin.
3C:B26A   8   8   JSL $02D7C2       ; Subtract signed acceleration from stored speed, then subtract speed from Y. The movement helper restores caller widths.
3C:B26E   8   8   LDA $2C
3C:B270   8   8   AND #$01
3C:B272   8   8   BEQ $3C:B278      ; Skip rider displacement unless bit zero is set.
3C:B274   8   8   JSL $04C07F       ; Apply integer movement to the rider before checking the terrain.
3C:B278   8   8   JSL $04C0F7       ; Use the shared terrain resolver with this block's collision pointer.
3C:B27C   8   8   LDA $2B
3C:B27E   8   8   BIT #$04
3C:B280   8   8   BEQ $3C:B287      ; If bit two remains clear, run the post-move speed test.
3C:B282   8   8   LDA #$04
3C:B284   8   8   STA $01           ; On floor contact request mode four. Teardown is deferred.
3C:B286   8   8   RTS
```

### 3C:B287

No floor contact.

```asm
; Source    M   X   Instruction       Interpretation
3C:B287   8   8   JSR $B32A         ; Revisit vertical speed after this update's displacement.
3C:B28A   8   8   RTS
```

### 3C:B28B

Try to allocate a neighboring column.

```asm
; Source    M   X   Instruction       Interpretation
3C:B28B   8   8   REP #$10          ; Widen indices.
3C:B28D   8  16   JSL $02D8A7       ; The first-free search returns M8 X16. Z set indicates a free record.
```

### 3C:B291

Construct another ID $39 directly in delayed release.

```asm
; Source    M   X   Instruction       Interpretation
3C:B291   8  16   BNE $3C:B2ED      ; A failed search jumps to the byte-width return.
3C:B293   8  16   INC $0000,X       ; Increment the zero activity byte of the new record.
3C:B296   8  16   LDA #$39
3C:B298   8  16   STA $000A,X       ; Use the same object ID.
3C:B29B   8  16   LDA $18
3C:B29D   8  16   STA $0018,X       ; Copy the resource byte.
3C:B2A0   8  16   LDA $16
3C:B2A2   8  16   STA $0016,X       ; Copy the assembly byte.
3C:B2A5   8  16   LDA $11
3C:B2A7   8  16   STA $0011,X       ; Copy the working flags.
3C:B2AA   8  16   LDA #$02
3C:B2AC   8  16   STA $0001,X       ; Set mode two.
3C:B2AF   8  16   STA $0002,X       ; Set phase two. The child bypasses root initialization and the player range test.
3C:B2B2   8  16   LDA $0B
3C:B2B4   8  16   STA $000B,X       ; Keep the section parameter.
3C:B2B7   8  16   LDA $35
3C:B2B9   8  16   STA $0035,X       ; Inherit the already reduced column count.
3C:B2BC   8  16   LDA #$08
3C:B2BE   8  16   STA $0034,X       ; Store eight delay calls regardless of address order.
3C:B2C1   8  16   LDA #$40
3C:B2C3   8  16   STA $001E,X       ; Seed vertical acceleration. This is only a byte store.
3C:B2C6   8  16   REP #$20
3C:B2C8  16  16   LDA $05
3C:B2CA  16  16   CLC
3C:B2CB  16  16   ADC #$0010
3C:B2CE  16  16   STA $0005,X       ; Add 16 pixels to integer X. The fraction in the reused slot is untouched.
3C:B2D1  16  16   LDA $08
3C:B2D3  16  16   STA $0008,X       ; Copy only the integer Y word, avoiding a second one-pixel shift.
3C:B2D6  16  16   LDA $20
3C:B2D8  16  16   STA $0020,X       ; Copy the collision pointer.
3C:B2DB  16  16   STZ $001C,X       ; Clear both velocity words. This initializer does not write +12 or +1F.
3C:B2DE  16  16   STZ $001A,X
3C:B2E1  16  16   PHD
3C:B2E2  16  16   TXA
3C:B2E3  16  16   TCD               ; Use the new slot as direct page temporarily.
3C:B2E4  16  16   SEP #$30
3C:B2E6   8   8   LDA #$00
3C:B2E8   8   8   JSL $04B967       ; Install selector zero on the child.
3C:B2EC   8   8   PLD               ; Restore the original direct page.
3C:B2ED   8   8   SEP #$30          ; Return M8 X8 on success or failure.
3C:B2EF   8   8   RTS
```

### 3C:B2F0

Resolve the section and released-column patch selector.

```asm
; Source    M   X   Instruction       Interpretation
3C:B2F0   8   8   REP #$21
3C:B2F2  16   8   LDA $05
3C:B2F4  16   8   STA $002C         ; Pass the block's integer X through absolute scratch $002C.
3C:B2F7  16   8   LDA $08
3C:B2F9  16   8   STA $002E         ; Pass integer Y through $002E. These are not the local +2C contact flags.
3C:B2FC  16   8   SEP #$20
3C:B2FE   8   8   LDX $0B
3C:B300   8   8   LDA $C5F2,X       ; Read the original width by section.
3C:B303   8   8   SEC
3C:B304   8   8   SBC $35           ; Subtract the count before its decrement. The first column index is zero.
3C:B306   8   8   REP #$30
3C:B308  16  16   AND #$00FF        ; Discard the hidden accumulator high byte.
3C:B30B  16  16   STA $0000         ; Save the zero-based column index.
3C:B30E  16  16   LDA $0B
3C:B310  16  16   AND #$00FF        ; Isolate the section byte from the adjacent field.
3C:B313  16  16   ASL A             ; Double the section for a two-byte pointer table.
3C:B314  16  16   TAX
3C:B315  16  16   LDA $C5F8,X       ; Read a little-endian sequence address in DB $06.
3C:B318  16  16   CLC
3C:B319  16  16   ADC $0000         ; Add the unscaled column index.
3C:B31C  16  16   TAX
3C:B31D  16  16   LDA $0000,X       ; Read a word at the indexed address.
3C:B320  16  16   AND #$00FF        ; Only the low byte selects the patch. The last entry does not consume the neighboring byte as a second selector.
3C:B323  16  16   SEP #$30
3C:B325   8   8   JSL $02C411       ; Pass the byte selector to the stage-specific map service.
3C:B329   8   8   RTS
```

### 3C:B32A

The speed branch tests the subtraction sign, not a gradual cap.

```asm
; Source    M   X   Instruction       Interpretation
3C:B32A   8   8   REP #$20
3C:B32C  16   8   LDA $1C
3C:B32E  16   8   CMP #$FC00        ; Compute N from the 16-bit difference between stored velocity and $FC00.
3C:B331  16   8   BMI $3C:B33C      ; BMI skips both stores when the wrapped difference has bit 15 set. For $FFC0 the difference is $03C0, so execution falls through.
3C:B333  16   8   LDA #$FC00
3C:B336  16   8   STA $1C           ; Store $FC00, signed minus 1024. The position helper subtracts this on the next movement.
3C:B338  16   8   SEP #$20
3C:B33A   8   8   STZ $1E           ; Clear vertical acceleration. At $FC00 equality also falls through.
3C:B33C   8   8   SEP #$20          ; Restore byte A on both paths.
3C:B33E   8   8   RTS
```

### 3C:B33F

Refresh the working palette mirror.

```asm
; Source    M   X   Instruction       Interpretation
3C:B33F   8   8   REP #$30          ; Use word-width source, destination and move count.
3C:B341  16  16   PHB               ; Preserve the incoming data bank.
3C:B342  16  16   LDX #$0320
3C:B345  16  16   LDY #$04C0
3C:B348  16  16   LDA #$001F
3C:B34B  16  16   MVN $00,$00       ; Copy 32 bytes in bank zero, $0320 through $033F to $04C0 through $04DF. MVN uses count minus one.
3C:B34E  16  16   PLB               ; Restore DB after the move.
3C:B34F  16  16   SEP #$30          ; Force M8 X8.
3C:B351   8   8   LDA #$01
3C:B353   8   8   STA $00A1         ; Write one to the update byte.
3C:B356   8   8   RTS
```

### 02:DA99

Half-open horizontal trigger in actor coordinates.

```asm
; Source    M   X   Instruction       Interpretation
02:DA99   8   8   PHP
02:DA9A   8   8   REP #$20
02:DA9C  16   8   TYA
02:DA9D  16   8   AND #$00FF        ; Keep the low byte of Y as the radius.
02:DAA0  16   8   STA $0000         ; Save radius r.
02:DAA3  16   8   ASL A
02:DAA4  16   8   STA $0002         ; Save 2r for the unsigned comparison.
02:DAA7  16   8   LDA $09DD         ; Read player integer X. No vertical coordinate is loaded.
02:DAAA  16   8   SEC
02:DAAB  16   8   SBC $05           ; Subtract the block's integer X.
02:DAAD  16   8   CLC
02:DAAE  16   8   ADC $0000         ; Bias the difference by r.
02:DAB1  16   8   CMP $0002
02:DAB4  16   8   BCS $02:DAD8      ; An unsigned value at least 2r is outside.
02:DAB6  16   8   BRA $02:DAD5      ; Inside corresponds to -r inclusive through +r exclusive for these stage coordinates.
```

### 02:DAD5

Inside status restore.

```asm
; Source    M   X   Instruction       Interpretation
02:DAD5  16   8   PLP               ; Restore caller status.
```

### 02:DAD6

Inside result.

```asm
; Source    M   X   Instruction       Interpretation
02:DAD6   8   8   CLC               ; Return carry clear.
02:DAD7   8   8   RTL
```

### 02:DAD8

Outside status restore.

```asm
; Source    M   X   Instruction       Interpretation
02:DAD8  16   8   PLP               ; Restore caller status.
```

### 02:DAD9

Outside result.

```asm
; Source    M   X   Instruction       Interpretation
02:DAD9   8   8   SEC               ; Return carry set.
02:DADA   8   8   RTL
```

### 02:D8A7

First-free allocation in the 15-record enemy pool.

```asm
; Source    M   X   Instruction       Interpretation
02:D8A7   8  16   REP #$30
02:D8A9  16  16   LDX #$0D18        ; Start at $0D18.
02:D8AC  16  16   LDA $0000,X
02:D8AF  16  16   BEQ $02:D8C1      ; Only a zero leading word counts as free.
02:D8B1  16  16   TXA
02:D8B2  16  16   CLC
02:D8B3  16  16   ADC #$0040        ; Step forward by $40.
02:D8B6  16  16   TAX
02:D8B7  16  16   CPX #$10D8
02:D8BA  16  16   BCC $02:D8AC      ; Stop before $10D8.
02:D8BC  16  16   SEP #$20
02:D8BE   8  16   LDA #$01          ; Exhaustion returns A equal to one with Z clear.
02:D8C0   8  16   RTL
```

### 02:D8C1

Successful allocation.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C1  16  16   SEP #$22          ; Set M and Z together, preserving X16 as the free slot address.
02:D8C3   8  16   RTL
```

### 02:D7C2

Apply signed byte accelerations before position integration.

```asm
; Source    M   X   Instruction       Interpretation
02:D7C2   8   8   PHP               ; Preserve the entry status for the common movement tail.
02:D7C3   8   8   REP #$20
02:D7C5  16   8   SEC
02:D7C6  16   8   LDA $1E
02:D7C8  16   8   AND #$00FF        ; Read just the vertical acceleration byte.
02:D7CB  16   8   BIT #$0080
02:D7CE  16   8   BEQ $02:D7D3      ; Skip sign extension for $40.
02:D7D0  16   8   ORA #$FF00
02:D7D3  16   8   SBC $1C           ; Compute acceleration minus old speed.
02:D7D5  16   8   EOR #$FFFF
02:D7D8  16   8   INC A
02:D7D9  16   8   STA $1C           ; After complement and increment the new word is old speed minus signed acceleration. Rest with $40 becomes $FFC0.
02:D7DB  16   8   SEC
02:D7DC  16   8   LDA $1F
02:D7DE  16   8   AND #$00FF        ; Use the separate byte at +1F for horizontal acceleration.
02:D7E1  16   8   BIT #$0080
02:D7E4  16   8   BEQ $02:D7E9      ; Sign-extend it if negative.
02:D7E6  16   8   ORA #$FF00
02:D7E9  16   8   SBC $1A
02:D7EB  16   8   EOR #$FFFF
02:D7EE  16   8   INC A
02:D7EF  16   8   STA $1A           ; Store the updated horizontal velocity.
02:D7F1  16   8   BRA $02:D78F      ; Continue at the movement arithmetic without saving status a second time.
```

### 02:D78F

Integrate the two signed speed words into 24-bit coordinates.

```asm
; Source    M   X   Instruction       Interpretation
02:D78F  16   8   REP #$21          ; Start with clear carry for the horizontal sum.
02:D791  16   8   LDA $04
02:D793  16   8   ADC $1A
02:D795  16   8   STA $04           ; Write the fraction and low integer X byte.
02:D797  16   8   SEP #$20
02:D799   8   8   LDA #$00
02:D79B   8   8   BIT $1B
02:D79D   8   8   BPL $02:D7A0      ; Sign-extend the horizontal speed.
02:D79F   8   8   DEC A
02:D7A0   8   8   ADC $06
02:D7A2   8   8   STA $06           ; Include carry into the high byte.
02:D7A4   8   8   REP #$20
02:D7A6  16   8   SEC
02:D7A7  16   8   LDA $07
02:D7A9  16   8   SBC $1C           ; Subtract the just-computed vertical velocity from the low position word.
02:D7AB  16   8   STA $07           ; A velocity of $FFC0 therefore moves down $40 subpixels, and $FC00 moves down $400.
02:D7AD  16   8   SEP #$20
02:D7AF   8   8   STZ $0000
02:D7B2   8   8   BIT $1D
02:D7B4   8   8   BPL $02:D7B9      ; Choose zero or $FF as the speed extension.
02:D7B6   8   8   DEC $0000
02:D7B9   8   8   LDA $09
02:D7BB   8   8   SBC $0000         ; Include low-word borrow in the high-byte subtraction.
02:D7BE   8   8   STA $09           ; Store the resulting high Y byte.
02:D7C0   8   8   PLP               ; Restore the status saved at $02:D7C2.
```

### 02:D7C1

Return from movement.

```asm
; Source    M   X   Instruction       Interpretation
02:D7C1   8   8   RTL               ; Resume the floor controller in byte mode.
```

### 04:C0F7

Prepare the terrain tests for the new origin.

```asm
; Source    M   X   Instruction       Interpretation
04:C0F7   8   8   PHP
04:C0F8   8   8   PHD
04:C0F9   8   8   REP #$30
04:C0FB  16  16   LDA $20
04:C0FD  16  16   BEQ $04:C114      ; A missing collision pointer bypasses the tests.
04:C0FF  16  16   TDC
04:C100  16  16   TAX
04:C101  16  16   LDA #$0000
04:C104  16  16   TCD               ; Move direct page to zero and keep the original slot address in X.
04:C105  16  16   STZ $14           ; Clear the candidate-position flag word.
04:C107  16  16   LDA $2B,X
04:C109  16  16   AND #$FF00
04:C10C  16  16   STA $2B,X         ; Clear local +2B while preserving the adjacent platform contact byte.
04:C10E  16  16   JSR $C1E5         ; Check horizontal changes first. Equal X returns through $04:C23E with word registers.
04:C111  16  16   JSR $C126         ; Compare new and saved Y for the vertical tests.
04:C114  16  16   PLD               ; Restore the actor direct page.
04:C115  16  16   PLP               ; Restore caller status.
```

### 04:C116

Terrain resolver return.

```asm
; Source    M   X   Instruction       Interpretation
04:C116   8   8   RTL               ; Resume the floor's bit-two test.
```

### 04:C11E

Resolve vertical direction even when integer Y has not changed.

```asm
; Source    M   X   Instruction       Interpretation
04:C11E  16  16   LDA $1C,X
04:C120  16  16   BEQ $04:C117      ; Only a zero speed takes the separate stationary route.
04:C122  16  16   BPL $04:C12E      ; A positive word uses the upward route.
04:C124  16  16   BRA $04:C17B      ; A negative speed reaches the lower probes even on a fractional first step.
```

### 04:C126

Compare integer Y before consulting speed.

```asm
; Source    M   X   Instruction       Interpretation
04:C126  16  16   LDA $08,X
04:C128  16  16   CMP $24,X
04:C12A  16  16   BEQ $04:C11E      ; Equal words use the speed sign at $C11E.
04:C12C  16  16   BPL $04:C17B      ; Increasing Y selects the lower edge.
```

### 04:C17B

Test the bottom center, left corner and right corner in order.

```asm
; Source    M   X   Instruction       Interpretation
04:C17B  16  16   SEP #$20
04:C17D   8  16   LDY #$0004        ; Begin with a center probe extension of four pixels.
04:C180   8  16   LDA $1F2E
04:C183   8  16   BEQ $04:C188      ; A nonzero $1F2E selects six instead.
04:C185   8  16   LDY #$0006
04:C188   8  16   LDA $2F,X
04:C18A   8  16   BEQ $04:C18F      ; Nonzero slot +2F overrides the extension to zero.
04:C18C   8  16   LDY #$0000
04:C18F   8  16   TYA
04:C190   8  16   ORA #$80
04:C192   8  16   STA $08           ; Set the high flag bit for the center call.
04:C194   8  16   LDY $20,X
04:C196   8  16   LDA $0006,Y
04:C199   8  16   CLC
04:C19A   8  16   ADC $0008,Y
04:C19D   8  16   STA $2A,X         ; Use second-record vertical center plus half-height. For $C5E8 this gives seven.
04:C19F   8  16   LDA $0005,Y
04:C1A2   8  16   BIT $11,X
04:C1A4   8  16   BVC $04:C1A9      ; Mirror the horizontal center if required. This record's center is zero.
04:C1A6   8  16   EOR #$FF
04:C1A8   8  16   INC A
04:C1A9   8  16   STA $29,X
04:C1AB   8  16   JSR $C4F7         ; Test the center first with the selected extension.
04:C1AE   8  16   BNE $04:C1E2      ; Stop at the first accepted surface.
04:C1B0   8  16   LDA $08
04:C1B2   8  16   AND #$7F
04:C1B4   8  16   STA $08           ; Mask off bit 7. The low extension bits are retained for subsequent samples.
04:C1B6   8  16   LDY $20,X
04:C1B8   8  16   LDA $0005,Y
04:C1BB   8  16   BIT $11,X
04:C1BD   8  16   BVC $04:C1C2      ; Apply the same center mirroring before subtracting the half-width.
04:C1BF   8  16   EOR #$FF
04:C1C1   8  16   INC A
04:C1C2   8  16   SEC
04:C1C3   8  16   SBC $0007,Y
04:C1C6   8  16   STA $29,X         ; Write the left offset, minus seven here.
04:C1C8   8  16   JSR $C4F7         ; Probe the left corner.
04:C1CB   8  16   BNE $04:C1E2      ; Skip the right if the left succeeded.
04:C1CD   8  16   LDY $20,X
04:C1CF   8  16   LDA $0005,Y
04:C1D2   8  16   BIT $11,X
04:C1D4   8  16   BVC $04:C1D9      ; Obtain the mirrored center for the last test.
04:C1D6   8  16   EOR #$FF
04:C1D8   8  16   INC A
04:C1D9   8  16   CLC
04:C1DA   8  16   ADC $0007,Y
04:C1DD   8  16   STA $29,X         ; Write the right offset, plus seven.
04:C1DF   8  16   JSR $C4F7         ; Probe the right corner.
04:C1E2   8  16   REP #$30          ; Restore word widths for the caller.
04:C1E4  16  16   RTS
```

### 04:C4F7

Decode a lower-edge sample and latch floor contact on success.

```asm
; Source    M   X   Instruction       Interpretation
04:C4F7   8  16   LDA $2A,X
04:C4F9   8  16   PHA
04:C4FA   8  16   LDA $08
04:C4FC   8  16   AND #$7F
04:C4FE   8  16   CLC
04:C4FF   8  16   ADC $2A,X
04:C501   8  16   STA $2A,X         ; Temporarily add the low seven extension bits to the Y offset.
04:C503   8  16   JSR $BE62         ; Read the collision byte.
04:C506   8  16   STA $2E,X         ; Save the raw sample in slot +2E.
04:C508   8  16   STA $18
04:C50A   8  16   AND #$3F          ; Only the low six bits index the surface methods.
04:C50C   8  16   ASL A
04:C50D   8  16   XBA
04:C50E   8  16   LDA #$00
04:C510   8  16   XBA
04:C511   8  16   TAY
04:C512   8  16   STY $28           ; Save twice the surface index for the word table.
04:C514   8  16   STX $2C
04:C516   8  16   PLA
04:C517   8  16   STA $2A,X         ; Restore the original Y probe offset.
04:C519   8  16   LDX $2C
04:C51B   8  16   LDA #$FB
04:C51D   8  16   AND $2B,X
04:C51F   8  16   STA $2B,X         ; Clear bit 2 of +2B before dispatch.
04:C521   8  16   STZ $01
04:C523   8  16   STZ $03
04:C525   8  16   LDA $2A,X
04:C527   8  16   STA $02
04:C529   8  16   BPL $04:C52D      ; Sign-extend the original Y offset.
04:C52B   8  16   DEC $03
04:C52D   8  16   LDY $05,X
04:C52F   8  16   STY $10           ; Keep the integer origin in scratch for the surface operation.
04:C531   8  16   LDY $08,X
04:C533   8  16   STY $12
04:C535   8  16   LDX $28
04:C537   8  16   JSR ($C553,X)     ; Index program-bank words by surface type. Entry zero leads to $C5D3.
04:C53A   8  16   BEQ $04:C54D      ; Zero result skips setting the contact flag.
04:C53C   8  16   LDX $2C
04:C53E   8  16   LDA #$04
04:C540   8  16   ORA $2B,X
04:C542   8  16   STA $2B,X         ; Set +2B bit 2 on a successful surface result.
04:C544   8  16   JSR $C97C         ; Apply the terrain resolution helper.
04:C547   8  16   JSR $C241         ; Commit a candidate position if enabled.
04:C54A   8  16   LDA #$01          ; Return nonzero on contact.
04:C54C   8  16   RTS
```

### 04:C54D

Miss return.

```asm
; Source    M   X   Instruction       Interpretation
04:C54D   8  16   LDX $2C           ; Recover the actor address.
04:C54F   8  16   JSR $C241         ; For the ordinary empty-space case $14 is zero and the helper returns without writing actor coordinates.
04:C552   8  16   RTS
```

### 04:C241

Conditional coordinate writeback.

```asm
; Source    M   X   Instruction       Interpretation
04:C241   8  16   LDA $14
04:C243   8  16   BEQ $04:C24D      ; Zero leaves the origin untouched.
04:C245   8  16   LDY $10
04:C247   8  16   STY $05,X         ; Otherwise copy candidate integer X.
04:C249   8  16   LDY $12
04:C24B   8  16   STY $08,X         ; Then copy integer Y. This helper does not adjust +1C.
04:C24D   8  16   RTS
```

### 04:C5D3

Surface zero returns a miss.

```asm
; Source    M   X   Instruction       Interpretation
04:C5D3   8  16   LDA $1F2E
04:C5D6   8  16   BEQ $04:C5E8      ; Normally $1F2E is clear and this goes directly to the zero result.
04:C5D8   8  16   LDA #$01
04:C5DA   8  16   TRB $0A48         ; The alternate path changes player fields before returning the same result.
04:C5DD   8  16   LDA #$40
04:C5DF   8  16   STA $09F6
04:C5E2   8  16   LDY #$FA80
04:C5E5   8  16   STY $0A37
04:C5E8   8  16   LDA #$00          ; Return A equal to zero without writing the floor's velocity.
04:C5EA   8  16   RTS
```

### 02:C411

Resolve a patch descriptor from stage and selector.

```asm
; Source    M   X   Instruction       Interpretation
02:C411   8   8   PHP
02:C412   8   8   SEP #$30
02:C414   8   8   XBA
02:C415   8   8   LDA #$00
02:C417   8   8   XBA
02:C418   8   8   ASL A             ; Double the byte selector after clearing the hidden high byte.
02:C419   8   8   TAY
02:C41A   8   8   PHD
02:C41B   8   8   PHB
02:C41C   8   8   LDA #$05
02:C41E   8   8   PHA
02:C41F   8   8   PLB               ; Switch DB to bank $05.
02:C420   8   8   PEA $0000
02:C423   8   8   PLD               ; Use direct page zero to read the caller coordinates.
02:C424   8   8   REP #$31          ; Select word registers and clear carry for address arithmetic.
02:C426  16  16   LDA $1FAE
02:C429  16  16   AND #$00FF
02:C42C  16  16   ASL A             ; Double stage $09 to index $05:E74B.
02:C42D  16  16   TAX
02:C42E  16  16   TYA
02:C42F  16  16   ADC $E739,X       ; Add the directory displacement $007C to twice the selector.
02:C432  16  16   TAX
02:C433  16  16   LDA $E739,X       ; Load one of the three descriptor pointers beginning at $05:E7B5.
02:C436  16  16   STA $20           ; Keep the descriptor base at scratch +20.
02:C438  16  16   LDX #$5000
02:C43B  16  16   STX $1FE2         ; Select the initial foreground destination.
02:C43E  16  16   LDX $09C5
02:C441  16  16   STX $1FEE
02:C444  16  16   LDX #$0000
02:C447  16  16   LDA ($20)
02:C449  16  16   BNE $02:C44E      ; A nonzero first word enters the patch parser.
02:C44B  16  16   JMP $C4EB         ; A zero word exits immediately.
```

### 02:C44E

Decode the single-cell foreground records used by this chain.

```asm
; Source    M   X   Instruction       Interpretation
02:C44E  16  16   LSR A
02:C44F  16  16   BCS $02:C460      ; The leading $01 has bit zero set, preserving the foreground path.
02:C451  16  16   LDX #$5800
02:C454  16  16   STX $1FE2
02:C457  16  16   LDX $09C8
02:C45A  16  16   STX $1FEE
02:C45D  16  16   LDX #$7E00
02:C460  16  16   STX $28           ; Save zero as the foreground offset for these three patches.
02:C462  16  16   LDY #$0001        ; Start with control byte one in the descriptor.
02:C465  16  16   REP #$20
02:C467  16  16   STZ $1FE6
02:C46A  16  16   STZ $1FE4
02:C46D  16  16   LDX #$0020
02:C470  16  16   STZ $1FEA
02:C473  16  16   LDA ($20),Y
02:C475  16  16   AND #$007F
02:C478  16  16   BEQ $02:C4EB      ; A zero control terminates the list. Each reviewed record has a zero at offset eight.
02:C47A  16  16   LSR A
02:C47B  16  16   BCC $02:C486      ; Control $83 masked to $03 yields one cell and sets carry on the shift.
02:C47D  16  16   LDX #$0001
02:C480  16  16   INC $1FEA
02:C483  16  16   INC $1FEA
02:C486  16  16   STX $08
02:C488  16  16   STA $0A           ; Store the cell count.
02:C48A  16  16   LDA ($20),Y
02:C48C  16  16   AND #$0081
02:C48F  16  16   STA $1FE8         ; Preserve control bits 7 and 0.
02:C492  16  16   INY
02:C493  16  16   LDA ($20),Y
02:C495  16  16   CLC
02:C496  16  16   ADC $2C           ; Add descriptor X displacement to the block X. These displacements are zero.
02:C498  16  16   STA $00
02:C49A  16  16   INY
02:C49B  16  16   INY
02:C49C  16  16   LDA ($20),Y
02:C49E  16  16   CLC
02:C49F  16  16   ADC $2E           ; Likewise use the unchanged Y.
02:C4A1  16  16   STA $02
02:C4A3  16  16   INY
02:C4A4  16  16   INY
02:C4A5  16  16   LDA ($20),Y
02:C4A7  16  16   CLC
02:C4A8  16  16   ADC $20           ; Add the descriptor-relative word at offset six to its base.
02:C4AA  16  16   STA $24           ; The three sources are $05:EDFF, $05:EE01 and $05:EE03.
02:C4AC  16  16   INY
02:C4AD  16  16   INY
02:C4AE  16  16   PHY
02:C4AF  16  16   LDA $28
02:C4B1  16  16   BNE $02:C4B9      ; Nonzero would use the alternate layer.
02:C4B3  16  16   JSL $04BF1B       ; Resolve the foreground coordinate into a map offset.
02:C4B7  16  16   BRA $02:C4BD      ; Continue at the shared map write.
```

### 02:C4BD

Write the resolved map and advance the descriptor.

```asm
; Source    M   X   Instruction       Interpretation
02:C4BD  16  16   PLY
02:C4BE  16  16   CLC
02:C4BF  16  16   ADC $28
02:C4C1  16  16   TAX
02:C4C2  16  16   LDA ($24)         ; Read the selected word in DB $05. Selectors zero, one and two give $0049, $0048 and $0000.
02:C4C4  16  16   STA $7E2800,X     ; Write one word to $7E:2800 plus the computed map offset.
02:C4C8  16  16   JSR $C4EF         ; Run the shared map update bookkeeping.
02:C4CB  16  16   INC $24
02:C4CD  16  16   INC $24           ; Advance the source word pointer by two bytes in total.
02:C4CF  16  16   PHX
02:C4D0  16  16   LDX $1FEA
02:C4D3  16  16   LDA $00,X
02:C4D5  16  16   CLC
02:C4D6  16  16   ADC #$0010
02:C4D9  16  16   STA $00,X         ; Step the selected coordinate by 16 for a possible next cell.
02:C4DB  16  16   PLX
02:C4DC  16  16   DEC $0A
02:C4DE  16  16   BNE $02:C4AE      ; The reviewed descriptors all finish after one cell.
02:C4E0  16  16   LDA $1FE4
02:C4E3  16  16   BEQ $02:C4E8      ; Skip the flush if nothing is pending.
02:C4E5  16  16   JSR $C55A         ; Perform the shared update when requested.
02:C4E8  16  16   JMP $C467         ; Read the next control byte.
```

### 02:C4EB

Restore bank, direct page and status.

```asm
; Source    M   X   Instruction       Interpretation
02:C4EB  16  16   PLB               ; Return the data bank to the caller's value.
02:C4EC  16  16   PLD               ; Restore the floor record as direct page.
02:C4ED  16  16   PLP               ; Recover byte widths.
```

### 02:C4EE

Patch return.

```asm
; Source    M   X   Instruction       Interpretation
02:C4EE   8   8   RTL               ; Return before decrementing the remaining width.
```

### 02:D928

Release without clearing an optional external source byte.

```asm
; Source    M   X   Instruction       Interpretation
02:D928   8   8   REP #$20
02:D92A  16   8   STZ $00           ; Clear activity and mode.
02:D92C  16   8   STZ $02           ; Clear phase and adjacent byte.
02:D92E  16   8   STZ $0E           ; Clear the submission word. Slot fractions are untouched.
02:D930  16   8   SEP #$20          ; Restore the byte accumulator.
02:D932   8   8   RTL
```

### 04:D6E0

Prepare an impact effect at the final integer origin.

```asm
; Source    M   X   Instruction       Interpretation
04:D6E0   8   8   PHP
04:D6E1   8   8   LDA #$23
04:D6E3   8   8   JSL $018000       ; Issue a CPU command through the long-call service.
04:D6E7   8   8   REP #$20
04:D6E9  16   8   LDA $05
04:D6EB  16   8   STA $0000         ; Copy the impact X into scratch.
04:D6EE  16   8   LDA $08
04:D6F0  16   8   STA $0002         ; Copy the impact Y.
04:D6F3  16   8   LDA #$0508
04:D6F6  16   8   STA $0004         ; Provide the effect parameter pair.
04:D6F9  16   8   BRA $04:D6AF      ; Tail-branch to the common small-effect request.
```

### 04:D6AF

Attempt a small effect without blocking retirement.

```asm
; Source    M   X   Instruction       Interpretation
04:D6AF  16   8   REP #$10
04:D6B1  16  16   SEP #$20
04:D6B3   8  16   JSL $02D859       ; The small effect allocator returns M8 X16.
04:D6B7   8  16   BNE $04:D6DE      ; On failure restore the saved status directly.
04:D6B9   8  16   INC $0000,X       ; Activate the effect record.
04:D6BC   8  16   LDA #$02
04:D6BE   8  16   STA $000A,X       ; Use effect ID two.
04:D6C1   8  16   LDA $0004
04:D6C4   8  16   STA $0016,X       ; Apply the first parameter.
04:D6C7   8  16   LDA $0005
04:D6CA   8  16   STA $000B,X       ; Apply the second parameter.
04:D6CD   8  16   STZ $0018,X
04:D6D0   8  16   REP #$20
04:D6D2  16  16   LDA $0000
04:D6D5  16  16   STA $0005,X       ; Copy integer X.
04:D6D8  16  16   LDA $0002
04:D6DB  16  16   STA $0008,X       ; Copy integer Y.
04:D6DE  16  16   PLP               ; PLP restores the caller's byte widths. On allocation failure this same PLP is reached with M8 X16.
```

### 04:D6DF

Effect helper exit.

```asm
; Source    M   X   Instruction       Interpretation
04:D6DF   8   8   RTL               ; Return to the unconditional block release.
```

## Sources

- `docs/levels/native-stage-variants.md`
- `EnemyExtractor/RomImage.cs`
- `XSharp/Engine/BaseEngine.cs`
- `XSharp/Engine/Entities/Objects/VileFloor.cs`
- `XSharp.Tests/X3LiftImportTests.cs`
- `tests/XSharp.LevelSmoke/VileEscapeSmoke.cs`

## Open questions

- In XSharp/Engine/Entities/Objects/VileFloor.cs, OnThink adds $40 to positive downward speed and caps it at $400 before integration. On the ROM clear-air branch the first speed is $FFC0, then $FFC0 minus $FC00 gives $03C0 so BMI is not taken. The next displacement is four pixels. From identical rest the first two updates total 1088 subpixels in the ROM and 192 in the managed method. Confirm the no-contact branch, initial fractions and frame alignment in an original trace before changing behavior.
- VileFloor.OnThink treats any nonempty map at the bottom center as landing. The native falling path samples center and, on misses, both edges through a collision-type dispatch. VileFloor.StartNext approximates native scan order with a delay of seven or eight. Normal slot order explains the distinction, but route-specific scheduling, stale slot bytes and pool pressure were not measured.
- Only three root placements are documented here. Original camera admission, completion of a full escape, nonzero hit routing, precise rider response on each terrain type, and presentation timing were not verified. An adjacent sequence at $3C:B1FE is absent from the six local mode words and is not assigned a normal state.
- Absolute low-memory accesses use the ordinary WRAM mirrors. The actor's data tables assume DB $06. The map-patch service sets its own DB to $05. No external data, emulator, build or project changes were used.
