# X1 — Small-effect $23 debris from highway collapses and Mole Borer

All 13 X1 stage streams have zero type-1 $23 records. Two runtime emitters allocate from the same 31-slot pool. The highway routine attempts eight pieces from a reverse-indexed random row. Mole Borer attempts four high-bit variants around a single cell. On the first active visit the child chooses its script group, gravity and signed launch pair, then immediately runs the same step as older pieces. Movement is unconditional. Only a mismatch between the low bits of the variant and $0B9C runs the visibility check and allows release. The shared controller at $82:F637 (file $017637) enters with D at the small slot, DBR $86 and M8/X8. The two tested producers cover all 16 low launch indexes, with bit seven clear on the highway and set for the drill. Their repeated data reads span $86:DEB6..DF15 (file $035EB6..035F15). This is separate from the two random row directories at $86:DA5F and $86:CEBB. The latter comes from a distinct selector namespace, actor $2C in stage 03.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Small-effect direct page | +$00 | 1 | Activity. Nonzero for normal dispatch, bit seven required for alternate dispatch. | `80:D363`, `80:D388`, `80:D38C` |
| Small-effect direct page | +$0A | 1 | Effect selector. Doubled as an eight-bit table displacement. | `80:D36B`, `80:D36D`, `80:D392` |
| Small-effect direct page | +$01 | 1 | Initialization latch. First free word is zero. First call increments this byte once. | `82:F637`, `82:F63B`, `82:839A` |
| Small-effect direct page | +$04 | 3 | Horizontal fraction followed by the little-endian pixel word. The producers write only the pixel part. | `82:820D`, `82:8211`, `82:821E`, `82:EAA2`, `83:C353` |
| Small-effect direct page | +$07 | 3 | Vertical fraction and pixel word. Positive upward speed reduces this coordinate. | `82:8223`, `82:8227`, `82:823A`, `82:EAAA`, `83:C36D` |
| Small-effect direct page | +$0B | 1 | High group flag, low seven bits for variant tables and low bit for staggered retirement. | `82:EA8E`, `83:C37D`, `82:F641`, `82:F649`, `82:F65A`, `82:F674` |
| Small-effect direct page | +$0E | 1 | Status $81 inside the window and zero on a failed test. | `82:80D6`, `82:80DD`, `82:F680` |
| Small-effect direct page | +$11 | 1 | Inherited byte copied from the emitting parent. | `82:EA93`, `83:C32D` |
| Small-effect direct page | +$16 | 1 | Group selector $37 by default or $49 for flagged variants. | `82:F63F`, `82:F647` |
| Small-effect direct page | +$18 | 1 | Second inherited parent byte. | `82:EA98`, `83:C332` |
| Small-effect direct page | +$1A | 2 | Signed horizontal speed in units of 1/256 pixel per step. | `82:F663`, `82:820F` |
| Small-effect direct page | +$1C | 2 | Signed upward speed, reduced by gravity before every move. | `82:F668`, `82:81F1`, `82:81F7`, `82:8225` |
| Small-effect direct page | +$1E | 1 | Unsigned gravity increment, zero-extended by the helper. | `82:F651`, `82:81EC`, `82:81EE` |
| Global | $0B9C | 1 | Low bit staggers visibility independently of movement. | `82:F676` |
| Global | $1E4D | 2 | Camera X for horizontal culling. | `82:80B9` |
| Global | $1E50 | 2 | Camera Y for vertical culling. | `82:80C8` |
| Highway parent | +$26 | 2 | Pointer within bank $86 to one reverse-indexed row. | `82:EA78`, `82:EA8C` |
| Highway parent | +$29 | 2 | Signed horizontal displacement of all pieces in one burst. | `82:EA64`, `82:EAA0` |
| Highway parent | +$2D | 2 | Signed vertical displacement advanced by four per success. | `82:EA69`, `82:EAA8`, `82:EAB3` |
| Mole Borer parent | +$3B | 1 | Column counts down from three. Allocation failure exits early. | `83:C318`, `83:C370`, `83:C380` |
| Mole Borer parent | +$3C | 1 | Masked byte offset of a four-piece row. | `83:C320`, `83:C372` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F415` | `FA F4` | `80` | `80:F4FA` | `80:D36F` | ID $23 uses a word in $80:F3CF. The alternate indexed call at $80:D396 reads this same slot. |
| `82:EA56` | `4A DA` | `86` | `86:DA4A` | `82:EA55` | Highway side flags indexed by the caller's Y. |
| `82:EA76` | `5F DA` | `86` | `86:DA5F` | `82:EA75` | Start of eight highway rows with eight low variants apiece. The indirect load uses $26 and descending Y. |
| `83:C37B` | `BB CE` | `86` | `86:CEBB` | `83:C37A` | Mole Borer table of sixteen four-byte rows. All 64 entries have bit seven set. |
| `82:F64F` | `06 DF` | `86` | `86:DF06` | `82:F64E` | Sixteen unsigned gravity bytes. |
| `82:F654` | `B6 DE` | `86` | `86:DEB6` | `82:F653` | Sixteen script selectors, one per launch index. |
| `82:F661` | `C6 DE` | `86` | `86:DEC6` | `82:F660` | Sixteen signed horizontal launch words. |
| `82:F666` | `E6 DE` | `86` | `86:DEE6` | `82:F665` | Sixteen signed upward launch words. |
| `80:D299` | `80 D3` | `80` | `80:D380` | `80:D298` | The alternate pass updates only negative activity bytes. |
| `80:D29E` | `5B D3` | `80` | `80:D35B` | `80:D29D` | Dispatch all nonzero activity bytes in pool order. |
| `80:D3A0` | `B4 80 82` | encoded | `82:80B4` | `80:D39F` | Present without running the controller. |
| `80:F4FB` | `37 F6 82` | encoded | `82:F637` | `80:F4FA` | Update this $20-byte record through bank $82. |
| `82:F657` | `07 8F 84` | encoded | `84:8F07` | `82:F656` | Initialize the shared script state. |
| `82:F66D` | `EA 8E 84` | encoded | `84:8EEA` | `82:F66C` | Advance shared script logic even on the first visit. |
| `82:F671` | `E8 81 82` | encoded | `82:81E8` | `82:F670` | Apply gravity and integrate the updated velocities. |
| `82:F67D` | `B4 80 82` | encoded | `82:80B4` | `82:F67C` | Run the shared clip and presentation logic. |
| `82:F686` | `98 83 82` | encoded | `82:8398` | `82:F685` | Clear the small-effect record header and status. |
| `82:E786` | `55 EA` | `82` | `82:EA55` | `82:E785` | Attempt a highway debris burst. |
| `82:EA6C` | `86 90 84` | encoded | `84:9086` | `82:EA6B` | Draw once before trying to acquire a slot. |
| `82:EA7F` | `D3 82 82` | encoded | `82:82D3` | `82:EA7E` | Request one free small-effect slot per column. |
| `83:C1CA` | `16 C3` | `83` | `83:C316` | `83:C1C9` | Emit high-bit variants at the broken cell. |
| `83:C31B` | `86 90 84` | encoded | `84:9086` | `83:C31A` | Draw once per broken cell. |
| `83:C323` | `D3 82 82` | encoded | `82:82D3` | `83:C322` | Request a small-effect slot. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `86:CEBB` | `034EBB` | `83:C37A` | 64 | 1 | 1 | 64 | Sixteen groups of four variants with bit seven set. Test seeds 0,4,...,60 drive the real stage 03 emitter through each row. |
| `86:DA4A` | `035A4A` | `82:EA55` | 3 | 1 | 1 | 3 | Side flag at each of three Y indexes passed by five single slabs. Bit six selects +16 instead of -16. |
| `86:DEB6` | `035EB6` | `82:F653` | 16 | 1 | 1 | 16 | Pose selector per low index. Both caller families supply exactly 0 through 15 after masking. |
| `86:DEC6` | `035EC6` | `82:F660` | 16 | 2 | 2 | 32 | Signed X impulse. The byte ASL doubles the original variant and discards bit seven before the M16 load. |
| `86:DEE6` | `035EE6` | `82:F665` | 16 | 2 | 2 | 32 | Signed upward impulse before gravity. Indexed by the same even byte offsets. |
| `86:DF06` | `035F06` | `82:F64E` | 16 | 1 | 1 | 16 | Unsigned gravity subtracted before the first translation, even when the camera check is skipped. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D293

Gate the small-effect pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D293   8   8   LDX $1F17         ; Read the small-effect pass selector.
80:D296   8   8   BEQ $80:D29D      ; Zero chooses the ordinary visitor.
80:D298   8   8   JSR $D380         ; The alternate pass updates only negative activity bytes.
80:D29B   8   8   BRA $80:D2A0      ; Skip the ordinary visit.
```

### 80:D29D

Run the ordinary visitor.

```asm
; Source    M   X   Instruction       Interpretation
80:D29D   8   8   JSR $D35B         ; Dispatch all nonzero activity bytes in pool order.
```

### 80:D35B

Ordinary small-effect slots.

```asm
; Source    M   X   Instruction       Interpretation
80:D35B   8   8   REP #$20
80:D35D  16   8   LDA #$1928        ; Begin at $1928.
80:D360  16   8   TCD               ; D addresses the current record.
80:D361  16   8   SEP #$30          ; Force byte A and byte indexes for each dispatch.
80:D363   8   8   LDA $00
80:D365   8   8   BEQ $80:D372      ; Skip inactive records.
80:D367   8   8   LDA #$80
80:D369   8   8   TRB $0E           ; Clear status bit seven before running the effect.
80:D36B   8   8   LDA $0A           ; Read the effect ID, local to this pool.
80:D36D   8   8   ASL A
80:D36E   8   8   TAX
80:D36F   8   8   JSR ($F3CF,X)     ; The doubled ID indexes two-byte words in program bank $80.
80:D372   8   8   REP #$21          ; Clear carry for the slot increment.
80:D374  16   8   TDC
80:D375  16   8   ADC #$0020        ; Advance 32 bytes.
80:D378  16   8   CMP #$1D08
80:D37B  16   8   BCC $80:D360      ; The exclusive end $1D08 yields 31 slots.
80:D37D  16   8   SEP #$30
80:D37F   8   8   RTS
```

### 80:D380

Alternate small-effect visitor.

```asm
; Source    M   X   Instruction       Interpretation
80:D380   8   8   REP #$20
80:D382  16   8   LDA #$1928
80:D385  16   8   TCD               ; Install D for this record.
80:D386  16   8   SEP #$30          ; Force M8/X8.
80:D388   8   8   LDA $00
80:D38A   8   8   BEQ $80:D3A3      ; A zero header skips the record.
80:D38C   8   8   BPL $80:D39B      ; Positive activity skips the controller, retaining a presentation-only path.
80:D38E   8   8   LDA #$80
80:D390   8   8   TRB $0E           ; Clear bit seven before dispatching a negative header.
80:D392   8   8   LDA $0A
80:D394   8   8   ASL A
80:D395   8   8   TAX
80:D396   8   8   JSR ($F3CF,X)     ; Negative activity uses the same bank $80 table.
80:D399   8   8   BRA $80:D3A3      ; Skip the presentation-only path.
```

### 80:D39B

Optional presentation for positive activity.

```asm
; Source    M   X   Instruction       Interpretation
80:D39B   8   8   LDA $0E
80:D39D   8   8   BPL $80:D3A3      ; Only a negative status byte reaches the presentation call.
80:D39F   8   8   JSL $8280B4       ; Present without running the controller.
80:D3A3   8   8   REP #$21
80:D3A5  16   8   TDC
80:D3A6  16   8   ADC #$0020        ; Advance 32 bytes.
80:D3A9  16   8   CMP #$1D08
80:D3AC  16   8   BCC $80:D385      ; Visit the same 31 records as the ordinary pass.
80:D3AE  16   8   SEP #$30
80:D3B0   8   8   RTS
```

### 80:F4FA

Bridge from small-effect slot $23.

```asm
; Source    M   X   Instruction       Interpretation
80:F4FA   8   8   JSL $82F637       ; Update this $20-byte record through bank $82.
80:F4FE   8   8   RTS               ; Return to the small-effect visitor.
```

### 82:F637

First visit establishes a byte variant and two word velocities.

```asm
; Source    M   X   Instruction       Interpretation
82:F637   8   8   LDA $01           ; Test the initialized latch.
82:F639   8   8   BNE $82:F66C      ; Every nonzero value skips setup.
82:F63B   8   8   INC $01           ; Latch before the first motion step.
82:F63D   8   8   LDA #$37
82:F63F   8   8   STA $16           ; Default to group $37.
82:F641   8   8   LDA $0B
82:F643   8   8   BPL $82:F649      ; Bit seven clear keeps the default.
82:F645   8   8   LDA #$49
82:F647   8   8   STA $16           ; Bit seven selects group $49 for the second producer.
82:F649   8   8   LDA $0B
82:F64B   8   8   AND #$7F          ; Discard only bit seven for byte lookups.
82:F64D   8   8   TAX
82:F64E   8   8   LDA $DF06,X       ; Fetch one of sixteen gravity values for valid producer parameters.
82:F651   8   8   STA $1E
82:F653   8   8   LDA $DEB6,X       ; Select a script with the same low index.
82:F656   8   8   JSL $848F07       ; Initialize the shared script state.
82:F65A   8   8   LDA $0B
82:F65C   8   8   ASL A             ; Byte shift discards the flag while doubling the variant for word reads.
82:F65D   8   8   TAX
82:F65E   8   8   REP #$20
82:F660  16   8   LDA $DEC6,X       ; Load signed horizontal speed.
82:F663  16   8   STA $1A
82:F665  16   8   LDA $DEE6,X       ; Load signed upward speed.
82:F668  16   8   STA $1C
82:F66A  16   8   SEP #$20          ; Restore byte A before falling through.
```

### 82:F66C

Step first and test a staggered visibility window second.

```asm
; Source    M   X   Instruction       Interpretation
82:F66C   8   8   JSL $848EEA       ; Advance shared script logic even on the first visit.
82:F670   8   8   JSL $8281E8       ; Apply gravity and integrate the updated velocities.
82:F674   8   8   LDA $0B
82:F676   8   8   EOR $0B9C         ; Compare the variant and global low bits.
82:F679   8   8   LSR A
82:F67A   8   8   BCC $82:F684      ; Equal parity returns without a visibility test.
82:F67C   8   8   JSL $8280B4       ; Run the shared clip and presentation logic.
82:F680   8   8   LDA $0E
82:F682   8   8   BEQ $82:F685      ; A cleared status after the test releases this slot.
82:F684   8   8   RTL               ; End this visit with the record retained.
```

### 82:F685

Tail release on a failed visibility test.

```asm
; Source    M   X   Instruction       Interpretation
82:F685   8   8   JML $828398       ; Clear the small-effect record header and status.
```

### 82:81E8

Gravity acts on upward velocity before displacement.

```asm
; Source    M   X   Instruction       Interpretation
82:81E8   8   8   PHP               ; Save the caller mode.
82:81E9   8   8   REP #$20
82:81EB  16   8   SEC
82:81EC  16   8   LDA $1E
82:81EE  16   8   AND #$00FF        ; Zero-extend the gravity byte.
82:81F1  16   8   SBC $1C           ; Start with gravity minus upward speed.
82:81F3  16   8   EOR #$FFFF
82:81F6  16   8   INC A
82:81F7  16   8   STA $1C           ; Store the two's complement, upward speed minus gravity.
82:81F9  16   8   BRA $82:820B      ; Join the common signed motion path.
```

### 82:820B

Integrate two signed 8.8 velocities into 16.8 positions.

```asm
; Source    M   X   Instruction       Interpretation
82:820B  16   8   REP #$21          ; Clear carry and force word A.
82:820D  16   8   LDA $04
82:820F  16   8   ADC $1A           ; Add horizontal speed to fraction and low pixel byte.
82:8211  16   8   STA $04
82:8213  16   8   SEP #$20
82:8215   8   8   LDA #$00
82:8217   8   8   BIT $1B           ; Use the speed sign without disturbing carry.
82:8219   8   8   BPL $82:821C
82:821B   8   8   DEC A
82:821C   8   8   ADC $06           ; Add the sign extension and carry to the high pixel byte.
82:821E   8   8   STA $06
82:8220   8   8   REP #$20
82:8222  16   8   SEC
82:8223  16   8   LDA $07
82:8225  16   8   SBC $1C           ; Subtract upward speed from the vertical fraction and low pixel byte.
82:8227  16   8   STA $07
82:8229  16   8   SEP #$20
82:822B   8   8   STZ $0000
82:822E   8   8   BIT $1D           ; Derive the extension from the vertical sign.
82:8230   8   8   BPL $82:8235
82:8232   8   8   DEC $0000
82:8235   8   8   LDA $09
82:8237   8   8   SBC $0000         ; Apply the extension and borrow to the high pixel byte.
82:823A   8   8   STA $09
82:823C   8   8   PLP               ; Restore the byte caller mode.
```

### 82:823D

End shared signed motion.

```asm
; Source    M   X   Instruction       Interpretation
82:823D   8   8   RTL               ; Return to the child step.
```

### 82:80B4

Word-coordinate offscreen test with unsigned wrap.

```asm
; Source    M   X   Instruction       Interpretation
82:80B4   8   8   REP #$20
82:80B6  16   8   SEC
82:80B7  16   8   LDA $05
82:80B9  16   8   SBC $1E4D         ; Subtract camera X.
82:80BC  16   8   CLC
82:80BD  16   8   ADC #$0020
82:80C0  16   8   CMP #$0140        ; Accept relative X from -32 through 287.
82:80C3  16   8   BCS $82:80D4      ; Outside in X clears status immediately.
82:80C5  16   8   SEC
82:80C6  16   8   LDA $08
82:80C8  16   8   SBC $1E50         ; Subtract camera Y.
82:80CB  16   8   CLC
82:80CC  16   8   ADC #$0010
82:80CF  16   8   CMP #$0100        ; Accept relative Y from -16 through 239.
82:80D2  16   8   BCC $82:80D9      ; In bounds joins the shared presentation path.
82:80D4  16   8   SEP #$20
82:80D6   8   8   STZ $0E           ; Clear status on either failed comparison.
82:80D8   8   8   RTL
```

### 82:80D9

In-bounds status and presentation dispatch.

```asm
; Source    M   X   Instruction       Interpretation
82:80D9  16   8   SEP #$20
82:80DB   8   8   LDA #$81
82:80DD   8   8   STA $0E           ; Set status $81 before choosing the presentation path.
82:80DF   8   8   SEP #$30
82:80E1   8   8   LDX $12           ; Load the presentation offset.
82:80E3   8   8   BPL $82:80E7
82:80E5   8   8   LDX #$0A          ; Negative offsets use $0A.
82:80E7   8   8   JMP ($80EA,X)     ; Jump via an independent shared table.
```

### 82:E783

Example highway caller using the source parameter.

```asm
; Source    M   X   Instruction       Interpretation
82:E783   8   8   LDY $0B           ; Y carries the parent variant.
82:E785   8   8   JSR $EA55         ; Attempt a highway debris burst.
```

### 82:EA55

Choose burst coordinates and one eight-byte row.

```asm
; Source    M   X   Instruction       Interpretation
82:EA55   8   8   LDA $DA4A,Y       ; Read the direction descriptor at the incoming Y.
82:EA58   8   8   ASL A
82:EA59   8   8   ASL A             ; Carry receives descriptor bit six.
82:EA5A   8   8   REP #$20
82:EA5C  16   8   LDA #$0010
82:EA5F  16   8   BCS $82:EA64      ; Set bit chooses +16, clear chooses -16.
82:EA61  16   8   LDA #$FFF0
82:EA64  16   8   STA $29
82:EA66  16   8   LDA #$FFF0
82:EA69  16   8   STA $2D           ; Start at parent Y minus 16.
82:EA6B  16   8   JSL $849086       ; Draw once before trying to acquire a slot.
82:EA6F  16   8   AND #$0007        ; Select one of eight rows.
82:EA72  16   8   ASL A
82:EA73  16   8   ASL A
82:EA74  16   8   ASL A
82:EA75  16   8   ADC #$DA5F        ; The shifts leave carry clear for the row base addition.
82:EA78  16   8   STA $26           ; Save a bank-relative row pointer.
82:EA7A  16   8   LDY #$07          ; Visit columns seven down through zero.
82:EA7C  16   8   SEP #$20
82:EA7E   8   8   JSL $8282D3       ; Request one free small-effect slot per column.
```

### 82:EA82

Populate a highway piece in the record addressed by word X.

```asm
; Source    M   X   Instruction       Interpretation
82:EA82   8  16   BNE $82:EAB8      ; Stop at the first failed allocation.
82:EA84   8  16   INC $0000,X       ; Mark the free header active.
82:EA87   8  16   LDA #$23
82:EA89   8  16   STA $000A,X       ; Assign child ID $23.
82:EA8C   8  16   LDA ($26),Y       ; D+$26 points at $DA5F+8*(draw & 7) within DBR $86. Read successful allocations in descending Y order from 7 to 0.
82:EA8E   8  16   STA $000B,X       ; Set the low variant without a group override.
82:EA91   8  16   LDA $11
82:EA93   8  16   STA $0011,X       ; Inherit parent byte $11.
82:EA96   8  16   LDA $18
82:EA98   8  16   STA $0018,X       ; Inherit parent byte $18.
```

### 83:C1C9

Cell break caller in the Mole Borer path.

```asm
; Source    M   X   Instruction       Interpretation
83:C1C9   8   8   JSR $C316         ; Emit high-bit variants at the broken cell.
```

### 83:C316

Select one of sixteen rows before allocating.

```asm
; Source    M   X   Instruction       Interpretation
83:C316   8   8   LDA #$03
83:C318   8   8   STA $3B           ; Initialize a descending four-piece counter.
83:C31A   8   8   JSL $849086       ; Draw once per broken cell.
83:C31E   8   8   AND #$3C          ; Mask to a multiple of four between zero and sixty.
83:C320   8   8   STA $3C
83:C322   8   8   JSL $8282D3       ; Request a small-effect slot.
```

### 83:C326

Position and tag each piece, stopping on pool exhaustion.

```asm
; Source    M   X   Instruction       Interpretation
83:C326   8  16   BNE $83:C384      ; Failure truncates the row.
83:C328   8  16   INC $0000,X       ; Set the child activity byte.
83:C32B   8  16   LDA $11
83:C32D   8  16   STA $0011,X       ; Inherit parent byte $11.
83:C330   8  16   LDA $18
83:C332   8  16   STA $0018,X       ; Inherit parent byte $18.
83:C335   8  16   LDA #$23
83:C337   8  16   STA $000A,X       ; Store child selector $23.
83:C33A   8  16   REP #$20
83:C33C  16  16   LDA $29
83:C33E  16  16   AND #$00FF
83:C341  16  16   BIT #$0080        ; Sign-extend the horizontal offset from the parent.
83:C344  16  16   BEQ $83:C349
83:C346  16  16   ORA #$FF00
83:C349  16  16   CLC
83:C34A  16  16   ADC $05           ; Add to the parent position before masking.
83:C34C  16  16   AND #$FFF0
83:C34F  16  16   CLC
83:C350  16  16   ADC #$0008        ; Center X in the 16-pixel cell.
83:C353  16  16   STA $0005,X
83:C356  16  16   LDA $2A
83:C358  16  16   AND #$00FF
83:C35B  16  16   BIT #$0080        ; Sign-extend the vertical offset.
83:C35E  16  16   BEQ $83:C363
83:C360  16  16   ORA #$FF00
83:C363  16  16   CLC
83:C364  16  16   ADC $08
83:C366  16  16   AND #$FFF0
83:C369  16  16   CLC
83:C36A  16  16   ADC #$0008        ; Center Y. Adding eight to an aligned word leaves carry clear.
83:C36D  16  16   STA $0008,X
83:C370  16  16   LDA $3B
83:C372  16  16   ADC $3C           ; Add the row offset to the descending column.
83:C374  16  16   AND #$00FF        ; Retain only the low byte in word Y.
83:C377  16  16   TAY
83:C378  16  16   SEP #$20
83:C37A   8  16   LDA $CEBB,Y       ; Read a high-bit variant from the selected four-byte row. With the tested hit positions, one cut pass enters this producer three times.
83:C37D   8  16   STA $000B,X       ; Set the child variant.
83:C380   8  16   DEC $3B
83:C382   8  16   BPL $83:C322      ; Stop after column zero, otherwise allocate again.
83:C384   8  16   SEP #$10          ; Restore eight-bit indexes on success and failure.
83:C386   8   8   RTS
```

### 82:EA9B

Copy the burst origin and advance by four pixels per piece.

```asm
; Source    M   X   Instruction       Interpretation
82:EA9B   8  16   REP #$20
82:EA9D  16  16   LDA $05
82:EA9F  16  16   CLC
82:EAA0  16  16   ADC $29
82:EAA2  16  16   STA $0005,X       ; Child X is parent X plus the signed offset.
82:EAA5  16  16   LDA $08
82:EAA7  16  16   CLC
82:EAA8  16  16   ADC $2D
82:EAAA  16  16   STA $0008,X       ; Child Y is parent Y plus the running offset.
82:EAAD  16  16   LDA $2D
82:EAAF  16  16   CLC
82:EAB0  16  16   ADC #$0004        ; Advance Y from -16 through +12.
82:EAB3  16  16   STA $2D
82:EAB5  16  16   DEY
82:EAB6  16  16   BPL $82:EA7C      ; Loop until word Y underflows.
82:EAB8  16  16   SEP #$30          ; Restore byte registers on both exit paths.
82:EABA   8   8   STZ $19           ; Both completion and shortage clear parent byte $19.
82:EABC   8   8   RTS
```

### 82:82D3

Find the first free $20-byte record without clearing it.

```asm
; Source    M   X   Instruction       Interpretation
82:82D3   8   8   REP #$30          ; Both widths become sixteen bits, including on retry.
82:82D5  16  16   LDX #$1928
82:82D8  16  16   LDA $0000,X       ; Test the entire activity and latch word.
82:82DB  16  16   BEQ $82:833B      ; A zero word returns via the success exit.
82:82DD  16  16   TXA
82:82DE  16  16   CLC
82:82DF  16  16   ADC #$0020        ; Add the slot stride.
82:82E2  16  16   TAX
82:82E3  16  16   CPX #$1D08        ; Stop at the exclusive upper bound.
82:82E6  16  16   BCC $82:82D8
82:82E8  16  16   SEP #$20
82:82EA   8  16   LDA #$01          ; Exhaustion returns A=1 with Z clear.
82:82EC   8  16   RTL
```

### 82:833B

Return the available record.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Force byte A and Z set while keeping word X.
82:833D   8  16   RTL
```

### 82:8398

Return the current slot to the pool.

```asm
; Source    M   X   Instruction       Interpretation
82:8398   8   8   REP #$20
82:839A  16   8   STZ $00           ; Clear activity and latch as a word.
82:839C  16   8   STZ $02           ; Clear the next two bytes.
82:839E  16   8   STZ $0E           ; Clear both status bytes, leaving velocity storage unchanged.
82:83A0  16   8   SEP #$20
82:83A2   8   8   RTL
```

## Sources

- `docs/parity/x1-intro/README.md`
- `docs/enemies/native/review/X1-MoleBorer.md`
- `XSharp.Enemies.X1/Enemies/Functional/HighwayCollapseEffectMotion.cs`
- `tools/parity/x1_highway_effects.py`
- `MegaEDXCore/MegaEDX/MMXCore.cs`
- `tools/parity/test_x1_highway_emitters.py`
- `XSharp.Enemies.X1/Enemies/Functional/MoleBorerDebris.cs`
- `XSharp.Enemies.X1/Enemies/Functional/MoleBorerTerrain.cs`
- `tools/parity/test_x1_mole_borer.py`
- `tools/parity/test_x1_bank82_successors.py`

## Open questions

- This listing targets X1 USA 1.0. The Rev 1 entry $82:F63E in the highway research shifts to $82:F637 here. Compare by code and data before moving any individual address between revisions.
- HighwayCollapseEffectMotion reproduces the reverse eight-byte row, the launch/gravity values, gravity before translation and the parity-dependent window check. The C# bounds check on the low seven bits is stronger than the native mask. Both documented emission tables stay in $00..$0F after masking. Other producers and malformed parameters remain untested.
- test_x1_highway_emitters.py holds the earlier slab children and follows stage 00 event 56 on release. Varying the generator seed covers all 64 indirect reads at $86:DA5F..DA9E. The indexed-read ledger omits that computed pointer. All five single slabs select their observed side. Stage 03 event 48, tick 17 reaches three four-piece bursts at X=2632, 2648 and 2664, Y=824. The test varies only the generator state for those sixteen rows. The seed controls are not movie observations.
- With seed $45F1 the slab ends at $D1C2 even with no capacity. The three drill bursts end at $5F96 whether 0, 1 or 3 slots are free. A failed allocation stops that row before reading another variant. These are parent-only passes before individual child dispatch. Whole-room saturation and host scheduling remain unmeasured.
- The near-window test retires variant $82 on its first update at clock 17 with camera Y=856 and initial Y=824. Variant $83 skips that check, moves on both visits and retires at clock 18. A separate controlled call to $83:C316 accepts negative X and Y offsets before snapping each coordinate to a tile center. The ordinary observed drill pass supplies positive X offsets. MoleBorerTerrain.Burst and HighwayCollapseEffectMotion use the same reverse order and gravity-first rule by inspection. None of the four complete coefficient arrays or two variant directories appears verbatim in X2 or X3. Similar effects there can use different representations.
