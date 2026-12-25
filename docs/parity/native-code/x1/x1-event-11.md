# X1 — Intro highway lighting and the death fade

X1 USA 1.0 (SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1). None of the 417 type 2 placements across the 13 packaged X1 streams has ID $11. The Intro creates this controller dynamically. Three type 1 markers with ID $19 at (128,368), (3688,352) and (6768,368) route through the stage-zero branch and check for an existing logical $11 before allocating. With player health nonzero, the controller measures the camera's horizontal distance to the nearest light anchor. It subtracts 64 pixels, floors the nonnegative result divided by 12 and caps the intensity at 7. A change updates fixed-color channels to (n,n,n >> 1). The first zero-health call still scans. Subsequent calls count down 60 visits, then fade on stage-clock multiples of four. XSharp exports one env_highway_light from these markers. X1HighwayColor.Advance follows the same normal-range arithmetic and scratch-word behavior. Rev 1 documentation uses different code addresses.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $1F17 | 1 | Small-effect scheduling gate. Zero selects the ordinary marker scan. | `80:D293` |
| Low WRAM | $1F18 | 1 | Logical scheduling gate. A nonzero value selects the pass restricted to activity bit 7. | `80:D2A0` |
| Low WRAM | $1F7A | 1 | Stage index. Zero selects Intro fixed color, while nonzero selects another controller. | `82:F033` |
| Small marker $1928 + $20 * j | +$0A | 1 | The map's type 1 ID $19 becomes search key $11 before the producer checks the separate logical bank. | `80:D36B`, `82:F0D4`, `84:A217` |
| Low WRAM | $0000 + Y | 2 | Temporary list of matching 16-bit slot addresses. Y counts bytes in two-byte steps. A self-match does not advance the count. | `84:A21E`, `84:A228`, `84:A22A` |
| Logical record $1D08 + $10 * i | +$00 | 1 | Activity byte. The vacancy search treats bytes 0 and 1 together as a header word. The ordinary pass tests byte 0 alone. The alternate pass requires bit 7. | `82:830C`, `82:F0FB`, `80:D3B9`, `80:D3DA` |
| Logical record $1D08 + $10 * i | +$01 | 1 | Phase. A newly activated zero header starts in phase zero. The first observation of zero player health latches phase 1. | `82:FD03`, `82:FD0E` |
| Logical record $1D08 + $10 * i | +$04 | 1 | Last committed intensity in the range 0 through 7. Starts at zero. A mismatch with the working parameter triggers the color writes. | `82:F108`, `82:FD30`, `82:FD48` |
| Logical record $1D08 + $10 * i | +$05 | 2 | Left anchor in foreground pixels. Initialized to zero each scan, replaced by each strictly smaller anchor and cleared again on an intensity change. | `82:FD4D`, `82:FD5B`, `82:FD77`, `82:FD34`, `82:FD36` |
| Logical record $1D08 + $10 * i | +$07 | 2 | Right gap in pixels. Remains the distance to the first strictly larger anchor even when the left distance wins. Equality and exhaustion preserve the previous word. | `82:FD69`, `82:FD75`, `82:FD83` |
| Logical record $1D08 + $10 * i | +$09 | 1 | Delay in selected logical visits. Starts at 60 on the first zero-health call. The visit decrementing 1 to 0 cannot perform the fade step. | `82:FD12`, `82:FD19`, `82:FD1D` |
| Logical record $1D08 + $10 * i | +$0A | 1 | Logical identity $11, distinct from the small marker that created it. The scheduler doubles this index to fetch a two-byte entry. | `82:F100`, `80:D3BD`, `80:D3DE` |
| Logical record $1D08 + $10 * i | +$0B | 1 | Initial parameter 4 becomes the computed level on the first scan. During the death phase it is a saturating byte countdown. | `82:F105`, `82:FD65`, `82:FDC1`, `82:FD28`, `82:FD2C` |
| Player $0BA8 | +$27 | 1 | Health byte at $0BCF. Only the low seven bits participate in the zero test. | `82:FD07`, `82:FD0A` |
| Low WRAM | $0B9C | 1 | Stage clock. The delayed fade takes a step only on a logical visit whose low two clock bits are zero. | `82:FD21`, `82:FD24` |
| Low WRAM | $1E4D | 2 | Unsigned horizontal foreground camera left edge in pixels. The player coordinate is not used in the anchor comparison. | `82:FD54`, `82:FD6C`, `82:FD7A` |
| ROM bank $86 | $E4BC | 32 | Sixteen ordered little-endian pixel anchors at stride 2, from 367 to 5999. Byte offsets $00 through $1E. With the implicit zero edge the widest gap is 896, so nearest distance is at most 448 before the final-anchor shortcut. | `82:FD51`, `82:FD5F`, `82:FD61` |
| Low WRAM | $00C0 | 1 | Main-screen designation shadow. The stage-zero producer writes $13 here and directly to $212C. | `82:F0EC`, `82:F0EF` |
| Low WRAM | $00C9 | 2 | Adjacent color-math control shadows. Producer writes $00 and $BD. Register update copies the pair to $2130 and $2131. | `82:F0DE`, `82:F0F4`, `80:8262`, `80:8267` |
| Low WRAM | $00CB | 3 | Fixed-color red, green and blue bytes. After an intensity change red and green equal the level and blue is its unsigned half. The transfer adds channel selectors before writing $2132. | `82:F0E1`, `82:FD3A`, `82:FD3D`, `82:FD43`, `80:826C`, `80:8273`, `80:827A` |
| CPU I/O | $4204 | 2 | Unsigned dividend. Equals max(0, nearest distance minus 64). The byte write of 12 to $4206 starts the divider. | `82:FDA6`, `82:FDAD` |
| CPU I/O | $4214 | 1 | Only the low quotient byte is consumed before clamping to 7. | `82:FDB8`, `82:FDBB` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:D29E` | `5B D3` | `80` | `80:D35B` | `80:D29D` | Near call to the ordinary small-effect scan. |
| `80:D2A6` | `D2 D3` | `80` | `80:D3D2` | `80:D2A5` | Near call to the sign-restricted logical pass. |
| `80:D2AB` | `B1 D3` | `80` | `80:D3B1` | `80:D2AA` | Near call to the ordinary logical scan. |
| `80:F401` | `CC F4` | `80` | `80:F4CC` | `80:D36F` | Small ID $19 uses word offset $32 at $F3CF. |
| `80:F4CD` | `33 F0 82` | encoded | `82:F033` | `80:F4CC` | Long call into the stage-selecting marker handler. |
| `82:F039` | `D2 F0` | `82` | `82:F0D2` | `82:F038` | Stage-zero jump to the fixed-color producer. |
| `82:F0D7` | `05 A2 84` | encoded | `84:A205` | `82:F0D6` | Find existing logical controllers by identity. |
| `82:F0F8` | `07 83 82` | encoded | `82:8307` | `82:F0F7` | Find a vacant logical record. |
| `82:F10C` | `98 83 82` | encoded | `82:8398` | `82:F10B` | Retire the small marker, preserving the separate logical controller. |
| `80:F5D2` | `4B F6` | `80` | `80:F64B` | `80:D3C1` | Program-bank entry $80:F5B0 plus twice $11. Both scheduling modes share this word. |
| `80:F64C` | `03 FD 82` | encoded | `82:FD03` | `80:F64B` | JSL operand in the USA 1.0 logical $11 wrapper. |
| `82:FD15` | `4B FD` | `82` | `82:FD4B` | `82:FD14` | Near call to the anchor scan, retaining program bank $82. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D293

Choose the small-effect pass before the logical event pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D293   8   8   LDX $1F17         ; Read the small-effect scheduler gate.
80:D296   8   8   BEQ $80:D29D      ; Zero selects ordinary dispatch.
80:D298   8   8   JSR $D380         ; A nonzero gate selects the alternate pass.
80:D29B   8   8   BRA $80:D2A0      ; Continue to the logical event gate.
```

### 80:D29D

Run the normal marker pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D29D   8   8   JSR $D35B         ; A marker can reserve a logical controller before the event pass of this same scheduler call.
```

### 80:D2A0

Select the logical event pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D2A0   8   8   LDX $1F18         ; Test the logical bank independently of the small-effect gate.
80:D2A3   8   8   BEQ $80:D2AA      ; Zero requests ordinary dispatch.
80:D2A5   8   8   JSR $D3D2         ; The other pass requires the sign bit in the activity byte.
80:D2A8   8   8   BRA $80:D2AD      ; Skip the ordinary call.
```

### 80:D2AA

Run the ordinary logical event pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D2AA   8   8   JSR $D3B1         ; Active low byte $01 qualifies for this pass.
```

### 80:D35B

Reach the type 1 marker through the small-effect directory.

```asm
; Source    M   X   Instruction       Interpretation
80:D35B   8   8   REP #$20
80:D35D  16   8   LDA #$1928        ; First of 31 small records, $20 bytes apart.
80:D360  16   8   TCD               ; Set direct page to the current small-effect record.
80:D361  16   8   SEP #$30          ; Use byte A and indexes for dispatch.
80:D363   8   8   LDA $00
80:D365   8   8   BEQ $80:D372      ; Skip an inactive record.
80:D367   8   8   LDA #$80
80:D369   8   8   TRB $0E           ; Clear bit 7 of its display flags.
80:D36B   8   8   LDA $0A
80:D36D   8   8   ASL A             ; Double the identity for a program-bank word table.
80:D36E   8   8   TAX
80:D36F   8   8   JSR ($F3CF,X)     ; Identity $19 indexes $80:F401.
```

### 80:F4CC

Enter the marker handler.

```asm
; Source    M   X   Instruction       Interpretation
80:F4CC   8   8   JSL $82F033       ; Call $82:F033 with direct page pointing at the small record.
```

### 80:F4D0

Return from the marker veneer.

```asm
; Source    M   X   Instruction       Interpretation
80:F4D0   8  16   RTS               ; Shown after allocation with X wide. The duplicate path returns with byte X. RTS is width-independent.
```

### 80:D372

Complete the small-effect scan.

```asm
; Source    M   X   Instruction       Interpretation
80:D372   8  16   REP #$21          ; The allocation path can leave X wide. No further indexed operation occurs before normalization.
80:D374  16  16   TDC
80:D375  16  16   ADC #$0020        ; Advance the current direct page by $20 bytes.
80:D378  16  16   CMP #$1D08
80:D37B  16  16   BCC $80:D360      ; Repeat for 31 records, excluding $1D08.
80:D37D  16  16   SEP #$30          ; Set byte widths on exit.
80:D37F   8   8   RTS
```

### 82:F033

Choose the Intro route by stage.

```asm
; Source    M   X   Instruction       Interpretation
82:F033   8   8   LDA $1F7A         ; Read the current stage byte.
82:F036   8   8   BNE $82:F03B      ; Nonzero stages take the separate $10 controller path.
82:F038   8   8   JMP $F0D2         ; Stage zero jumps to the $11 producer.
```

### 82:F0D2

Check for an existing controller before changing color state.

```asm
; Source    M   X   Instruction       Interpretation
82:F0D2   8   8   LDA #$11
82:F0D4   8   8   STA $0A           ; Temporarily give the small marker ID $11 so the lookup compares against that identity.
82:F0D6   8   8   JSL $84A205       ; Search the logical event bank, not the marker's own pool.
82:F0DA   8   8   CPY #$00          ; Y returns a byte count of matching word addresses.
82:F0DC   8   8   BNE $82:F10B      ; A nonzero result retires this marker without another allocation.
82:F0DE   8   8   STZ $00C9         ; Clear the fixed-color selection control shadow.
82:F0E1   8   8   STZ $00CB         ; Clear all three fixed-color components before inserting the controller.
82:F0E4   8   8   STZ $00CC
82:F0E7   8   8   STZ $00CD
82:F0EA   8   8   LDA #$13
82:F0EC   8   8   STA $212C         ; Write $13 directly to main-screen designation.
82:F0EF   8   8   STA $00C0         ; Keep the corresponding shadow in sync.
82:F0F2   8   8   LDA #$BD
82:F0F4   8   8   STA $00CA         ; Set the color-math shadow to $BD.
82:F0F7   8   8   JSL $828307       ; The allocator returns byte A and wide X. This caller does not branch on its success flag.
```

### 84:A205

Count matching logical records and collect their addresses.

```asm
; Source    M   X   Instruction       Interpretation
84:A205   8   8   REP #$30          ; Read 16-bit headers and maintain word-sized indexes.
84:A207  16  16   LDY #$0000        ; Y starts at zero and counts output bytes.
84:A20A  16  16   LDX #$1D08        ; Start at logical slot $1D08.
84:A20D  16  16   LDA $0000,X
84:A210  16  16   BEQ $84:A22C      ; Only a completely zero header is vacant for this lookup.
84:A212  16  16   SEP #$20
84:A214   8  16   LDA $000A,X       ; Read the slot identity as a byte.
84:A217   8  16   CMP $0A           ; Match it against direct-page +$0A of the requesting marker.
84:A219   8  16   REP #$20
84:A21B  16  16   BNE $84:A22C      ; Skip records with another ID.
84:A21D  16  16   TXA
84:A21E  16  16   STA $0000,Y       ; Store the matching slot address at absolute scratch base zero plus Y.
84:A221  16  16   TDC
84:A222  16  16   STA $002C         ; Save the caller's direct page for a self-comparison.
84:A225  16  16   CPX $002C
84:A228  16  16   BEQ $84:A22C      ; Do not count the caller itself. Here the marker lives in another pool.
84:A22A  16  16   INY               ; Advance Y by two per counted address.
84:A22B  16  16   INY
84:A22C  16  16   TXA
84:A22D  16  16   CLC
84:A22E  16  16   ADC #$0010        ; Advance by one 16-byte logical record.
84:A231  16  16   TAX
84:A232  16  16   CMP #$1E08
84:A235  16  16   BCC $84:A20D      ; Stop before $1E08.
84:A237  16  16   SEP #$30          ; Return with byte widths. At most 16 matches produce Y=$20.
84:A239   8   8   RTL
```

### 82:8307

Find the first vacancy in the logical event pool.

```asm
; Source    M   X   Instruction       Interpretation
82:8307   8   8   REP #$30          ; Widen A and indexes.
82:8309  16  16   LDX #$1D08        ; Begin at $1D08.
82:830C  16  16   LDA $0000,X       ; Examine both activity and state as a single word.
82:830F  16  16   BEQ $82:833B      ; A zero word branches to the common success exit with X at the slot.
82:8311  16  16   TXA
82:8312  16  16   CLC
82:8313  16  16   ADC #$0010        ; Step forward by $10 bytes.
82:8316  16  16   TAX
82:8317  16  16   CPX #$1E08        ; Exclusive end is $1E08. The last valid slot is $1DF8.
82:831A  16  16   BCC $82:830C      ; Repeat while below the bound.
82:831C  16  16   SEP #$20          ; On exhaustion, narrow A only.
82:831E   8  16   LDA #$01          ; Return A=1 and Z clear. No free record was returned.
82:8320   8  16   RTL
```

### 82:833B

Return a free logical record.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Set M and Z together. X remains 16-bit and points at the candidate.
82:833D   8  16   RTL
```

### 82:F0FB

Populate the logical record on the successful allocation path.

```asm
; Source    M   X   Instruction       Interpretation
82:F0FB   8  16   INC $0000,X       ; Increment the low activity byte. A zero header yields activity 1 and phase 0.
82:F0FE   8  16   LDA #$11
82:F100   8  16   STA $000A,X       ; Write logical identity $11.
82:F103   8  16   LDA #$04
82:F105   8  16   STA $000B,X       ; Seed the working parameter at 4. This does not set the initial color intensity.
82:F108   8  16   STZ $0004,X       ; Clear the committed level. Other scratch bytes are not initialized here.
```

### 82:F10B

Retire the marker after either creation or a duplicate.

```asm
; Source    M   X   Instruction       Interpretation
82:F10B   8  16   JML $828398       ; Tail-call the record clear routine with direct page still pointing at the small marker. Duplicate entry has byte indexes, allocation entry has wide indexes.
```

### 82:8398

Clear the marker header while preserving its old identity.

```asm
; Source    M   X   Instruction       Interpretation
82:8398   8  16   REP #$20
82:839A  16  16   STZ $00           ; Clear activity and phase.
82:839C  16  16   STZ $02           ; Clear the next two bytes.
82:839E  16  16   STZ $0E           ; Clear the two display bytes. The ID at +$0A remains in inactive storage.
82:83A0  16  16   SEP #$20          ; Restore byte A without changing index width.
82:83A2   8  16   RTL
```

### 80:D3B1

Run all active logical records in ascending address order.

```asm
; Source    M   X   Instruction       Interpretation
80:D3B1   8   8   REP #$20
80:D3B3  16   8   LDA #$1D08        ; Use the logical pool starting at $1D08.
80:D3B6  16   8   TCD               ; Install each slot as direct page.
80:D3B7  16   8   SEP #$30          ; Each handler starts with A, X and Y byte-sized.
80:D3B9   8   8   LDA $00
80:D3BB   8   8   BEQ $80:D3C4      ; Skip a zero activity byte.
80:D3BD   8   8   LDA $0A           ; Read the logical ID from +$0A.
80:D3BF   8   8   ASL A             ; Double ID $11 to byte offset $22.
80:D3C0   8   8   TAX
80:D3C1   8   8   JSR ($F5B0,X)     ; Table $80:F5B0 plus $22 yields the veneer word at $80:F5D2.
80:D3C4   8   8   REP #$21          ; Widen A and clear carry for traversal.
80:D3C6  16   8   TDC
80:D3C7  16   8   ADC #$0010        ; Advance direct page by one logical slot.
80:D3CA  16   8   CMP #$1E08
80:D3CD  16   8   BCC $80:D3B6      ; Repeat for exactly 16 slots.
80:D3CF  16   8   SEP #$30          ; Return in byte mode.
80:D3D1   8   8   RTS
```

### 80:D3D2

Restrict dispatch to records with bit 7 set.

```asm
; Source    M   X   Instruction       Interpretation
80:D3D2   8   8   REP #$20
80:D3D4  16   8   LDA #$1D08        ; Use the same pool and stride as the ordinary pass.
80:D3D7  16   8   TCD               ; Install the slot base.
80:D3D8  16   8   SEP #$30          ; Set byte widths before the activity test.
80:D3DA   8   8   LDA $00
80:D3DC   8   8   BPL $80:D3E5      ; Nonnegative activity skips dispatch, including the newly created $01.
80:D3DE   8   8   LDA $0A
80:D3E0   8   8   ASL A
80:D3E1   8   8   TAX
80:D3E2   8   8   JSR ($F5B0,X)     ; The alternate pass shares the same directory.
80:D3E5   8   8   REP #$21
80:D3E7  16   8   TDC
80:D3E8  16   8   ADC #$0010        ; The stride remains $10.
80:D3EB  16   8   CMP #$1E08
80:D3EE  16   8   BCC $80:D3D7      ; Stop at the same exclusive end.
80:D3F0  16   8   SEP #$30
80:D3F2   8   8   RTS
```

### 80:F64B

Bridge logical ID $11 to the full controller.

```asm
; Source    M   X   Instruction       Interpretation
80:F64B   8   8   JSL $82FD03       ; The three-byte operand names $82:FD03 on USA 1.0.
80:F64F   8   8   RTS               ; After the handler's RTL, return from the scheduler's near call.
```

### 82:FD03

Scan while alive and once more on the first zero-health visit.

```asm
; Source    M   X   Instruction       Interpretation
82:FD03   8   8   LDA $01           ; Read the event phase.
82:FD05   8   8   BNE $82:FD19      ; Any nonzero phase bypasses both the health check and anchor scan.
82:FD07   8   8   LDA $0BCF         ; Read player health at $0BA8 plus $27.
82:FD0A   8   8   AND #$7F          ; Ignore health bit 7.
82:FD0C   8   8   BNE $82:FD14      ; Nonzero health goes straight to the scan.
82:FD0E   8   8   INC $01           ; Latch phase 1. This controller never resets it.
82:FD10   8   8   LDA #$3C
82:FD12   8   8   STA $09           ; Seed 60 visits of delay.
82:FD14   8   8   JSR $FD4B         ; Scan on this same visit even when death was just latched.
82:FD17   8   8   BRA $82:FD2E      ; Join the level-change check.
```

### 82:FD19

Count down visits after death.

```asm
; Source    M   X   Instruction       Interpretation
82:FD19   8   8   LDA $09
82:FD1B   8   8   BEQ $82:FD21      ; Only a wait already equal to zero permits fade processing.
82:FD1D   8   8   DEC $09           ; Decrement once per selected event visit.
82:FD1F   8   8   BRA $82:FD2E      ; A transition from 1 to 0 still skips this visit's fade.
```

### 82:FD21

Fade the working level and commit only changed color components.

```asm
; Source    M   X   Instruction       Interpretation
82:FD21   8   8   LDA $0B9C
82:FD24   8   8   AND #$03          ; Use the low two bits of the global stage clock.
82:FD26   8   8   BNE $82:FD2E      ; Only values congruent to zero modulo four decrement the level.
82:FD28   8   8   DEC $0B           ; Decrement the working byte.
82:FD2A   8   8   BPL $82:FD2E      ; For the valid range 0 through 7, only underflow sets the sign bit.
82:FD2C   8   8   STZ $0B           ; Restore zero after underflow.
82:FD2E   8   8   LDA $0B
82:FD30   8   8   CMP $04           ; Compare working and committed levels.
82:FD32   8   8   BEQ $82:FD46      ; If equal, preserve all three color shadows and the current left scratch word.
82:FD34   8   8   STZ $05           ; On a change clear both bytes of the left anchor scratch.
82:FD36   8   8   STZ $06
82:FD38   8   8   LDA $0B
82:FD3A   8   8   STA $00CB         ; Set the red component to the new level.
82:FD3D   8   8   STA $00CC         ; Set green to the same level.
82:FD40   8   8   LDA $0B
82:FD42   8   8   LSR A             ; Unsigned divide by two, dropping the low bit.
82:FD43   8   8   STA $00CD         ; Blue receives half the level.
82:FD46   8   8   LDA $0B
82:FD48   8   8   STA $04           ; Commit +$0B to +$04 even when the comparison matched.
82:FD4A   8   8   RTL               ; Return without releasing this logical slot.
```

### 82:FD4B

Find the first anchor greater than or equal to camera left.

```asm
; Source    M   X   Instruction       Interpretation
82:FD4B   8   8   REP #$20          ; Select 16-bit A and keep X byte-sized.
82:FD4D  16   8   STZ $05           ; Use zero as the implicit left boundary before the first physical anchor.
82:FD4F  16   8   LDX #$00          ; Start with byte index zero.
82:FD51  16   8   LDA $E4BC,X       ; Read a little-endian word at data bank $86, $E4BC plus X.
82:FD54  16   8   CMP $1E4D         ; Compare unsigned anchor X to the current foreground scroll in pixels.
82:FD57  16   8   BEQ $82:FD63      ; An exact match sends intensity zero without rewriting +$07.
82:FD59  16   8   BCS $82:FD69      ; Only an anchor strictly above camera left reaches the distance calculation.
82:FD5B  16   8   STA $05           ; Retain the last strictly smaller anchor as the left boundary.
82:FD5D  16   8   INX               ; Advance X twice for the next word.
82:FD5E  16   8   INX
82:FD5F  16   8   CPX #$20          ; The 32-byte table contains 16 entries.
82:FD61  16   8   BCC $82:FD51      ; Exhaustion falls through to the same zero-level case as equality.
82:FD63  16   8   LDX #$00
82:FD65  16   8   STX $0B           ; Clear only the working byte via 8-bit X. Keep the previous gap word.
82:FD67  16   8   BRA $82:FDC3      ; Skip the hardware division.
```

### 82:FD69

Compute the nearer of the left and right distances.

```asm
; Source    M   X   Instruction       Interpretation
82:FD69  16   8   STA $07           ; Stage the right anchor before subtracting the camera coordinate.
82:FD6B  16   8   SEC
82:FD6C  16   8   SBC $1E4D         ; Compute right minus camera.
82:FD6F  16   8   BCS $82:FD75      ; The strict upper-bound comparison normally guarantees no borrow.
82:FD71  16   8   EOR #$FFFF
82:FD74  16   8   INC A
82:FD75  16   8   STA $07           ; Store the right gap, even if the left gap will win.
82:FD77  16   8   LDA $05
82:FD79  16   8   SEC
82:FD7A  16   8   SBC $1E4D         ; Compute left minus camera.
82:FD7D  16   8   BCS $82:FD83      ; No borrow gives the nonnegative magnitude directly.
82:FD7F  16   8   EOR #$FFFF        ; Complement and increment a negative difference to obtain its magnitude.
82:FD82  16   8   INC A
82:FD83  16   8   CMP $07           ; Compare absolute left distance with right gap.
82:FD85  16   8   BCC $82:FD98      ; Use the left value only if it is smaller.
82:FD87  16   8   LDA $07           ; Otherwise choose right, including ties.
82:FD89  16   8   BRA $82:FD98      ; Both paths converge at $82:FD98. No fallthrough to $82:FD8B.
```

### 82:FD98

Suppress the inner 64 pixels.

```asm
; Source    M   X   Instruction       Interpretation
82:FD98  16   8   CMP #$0040        ; Compare the nearest distance to 64 pixels.
82:FD9B  16   8   BCS $82:FDA2      ; Distances at least 64 reach subtraction.
82:FD9D  16   8   LDA #$0000        ; Smaller distances use a zero dividend.
82:FDA0  16   8   BRA $82:FDA6      ; Continue at the divider input.
```

### 82:FDA2

Quantize the excess distance into seven steps.

```asm
; Source    M   X   Instruction       Interpretation
82:FDA2  16   8   SEC
82:FDA3  16   8   SBC #$0040        ; Subtract 64 pixels from the nonnegative distance.
82:FDA6  16   8   STA $4204         ; Write the unsigned dividend as a word to $4204 and $4205.
82:FDA9  16   8   SEP #$20          ; Use byte A for the divisor and the quotient low byte.
82:FDAB   8   8   LDA #$0C
82:FDAD   8   8   STA $4206         ; Writing 12 to $4206 starts division.
82:FDB0   8   8   NOP               ; Eight NOPs separate the trigger from the result read.
82:FDB1   8   8   NOP
82:FDB2   8   8   NOP
82:FDB3   8   8   NOP
82:FDB4   8   8   NOP
82:FDB5   8   8   NOP
82:FDB6   8   8   NOP
82:FDB7   8   8   NOP
82:FDB8   8   8   LDA $4214         ; Only the low quotient byte is used. The physical table bounds the quotient to 32.
82:FDBB   8   8   CMP #$07          ; Compare to the maximum intensity 7.
82:FDBD   8   8   BCC $82:FDC1      ; Retain results 0 through 6.
82:FDBF   8   8   LDA #$07          ; Cap every larger result at 7.
82:FDC1   8   8   STA $0B           ; Write the working level. Nonzero begins at distance 76 and saturation at 148.
```

### 82:FDC3

Normalize widths and return from the scan.

```asm
; Source    M   X   Instruction       Interpretation
82:FDC3   8   8   SEP #$30          ; Byte A on the division path and wide A on the zero shortcut converge here. Neither path needs a wide index.
82:FDC5   8   8   RTS               ; Return to $82:FD17 in byte mode.
```

### 80:8262

Transfer color-math shadows through the CPU register update path.

```asm
; Source    M   X   Instruction       Interpretation
80:8262   8  16   LDA $C9           ; Read the fixed-color selection control with direct page zero.
80:8264   8  16   STA $2130         ; Write the control to $2130.
80:8267   8  16   LDA $CA
80:8269   8  16   STA $2131         ; Commit the color-math selection to $2131.
80:826C   8  16   LDA $CB
80:826E   8  16   ORA #$20          ; Tag the low five red bits with $20.
80:8270   8  16   STA $2132         ; Send the red component through COLDATA.
80:8273   8  16   LDA $CC
80:8275   8  16   ORA #$40          ; Select green with $40.
80:8277   8  16   STA $2132         ; Write green to the same port.
80:827A   8  16   LDA $CD
80:827C   8  16   ORA #$80          ; Select blue with $80.
80:827E   8  16   STA $2132         ; Write the final component. The logical controller itself only changed shadows.
```

## Sources

- `docs/levels/native-event-handlers-source.json`
- `docs/levels/type2-runtime-coverage.md`
- `docs/parity/x1-intro/highway-lifetime.md`
- `docs/parity/x1-intro/camera-locks.md`
- `XSharp.LevelSandbox/Assets/Levels/X1/00.xlevel`
- `ROMExporter/MegaEDX/MMXCoreLoader.cs`
- `XSharp/Engine/Entities/Logical/HighwayLight.cs`
- `XSharpShared/Engine/Timing/X1HighwayColor.cs`
- `XSharp/Engine/HighwayLighting.cs`
- `XSharp.Tests/HighwayLightExportTests.cs`

## Open questions

- Static analysis of USA 1.0 only. The Rev 1 capture notes use $82:F03A and $82:FD0A for the marker and logical handler. Their sample numbers and wall-clock timing were not transferred to this revision.
- The three packaged marker rows establish a route to the controller. No live checkpoint activation or full first-frame schedule was measured. The stage-zero branch depends on the marker reaching the ordinary small-effect pass and on the logical scheduler gate.
- The duplicate check happens before allocation. The producer lacks an explicit full-pool branch after $82:F0F7. Normal creation assumes a vacancy. The XSharp reservation helper guards failure. Full-pool behavior was not exercised.
- Both distance selection branches skip $82:FD8B through $82:FD97. These bytes are excluded from the reachable handler. No independent entry was established. The $86 data bank is supported by the local table, ROM exporter and reset setup, without tracing every intervening bank change.
- The controller does not free itself when its fade reaches zero. Scene-level cleanup, external color overrides, video timing, visibility and rendered layer parity were not validated. No emulator or managed test run was performed.
