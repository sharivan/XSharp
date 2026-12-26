# X1 — Planty debris $01, three launch vectors and a vertical-only tail

Effect $01 has no direct type 1 placements. Planty, type 3 $06, requests three fragments on opening, closing and defeat. Stage $02 has four verified parent records with parameter zero and flags four. The decimal index, position and ROM address are 3 (368,711) $8587D3, 7 (674,695) $8587F2, 37 (3752,631) $8588DC and 40 (4048,647) $8588F4. Each request visits offsets eight, four and zero, stopping at the first unavailable slot. Starting with the first motion update, the rows latch on updates 34, 18 and 26 respectively. The launch sign is tested before integration. A reset to -32 is immediately stepped to -36, then 60 additional updates move Y by 2160 subpixels in total without changing X. The effect tests visibility on the 30 odd remaining counts and advances its sequence 59 times in the tail. Phase four releases on a later dispatch. These are arithmetic counts for uninterrupted callbacks, excluding initialization and release.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Effect slot at $1928 plus $20 times index | +$00 | 1 | Active when nonzero for the first scan. The alternate scan dispatches only negative activity bytes. | `80:D363`, `80:D365`, `80:D388`, `80:D38A`, `80:D38C` |
| Effect slot at $1928 plus $20 times index | +$0A | 1 | Local selector doubled for both $80F3CF dispatch sites. | `80:D36B`, `80:D36D`, `80:D392`, `80:D394` |
| Effect $01 slot, $1928 plus $20 times index | +$01 | 1 | Even offset into the setup, motion and release table. | `81:EE1B`, `81:EE29`, `81:EE71` |
| Effect $01 slot, $1928 plus $20 times index | +$02 | 1 | Zero runs two-axis motion. The first negative incoming VY changes the latch to select the timed tail. | `81:EE48`, `81:EE50` |
| Effect $01 slot, $1928 plus $20 times index | +$03 | 1 | 60-update tail countdown, first decremented after the transition call. | `81:EE54`, `81:EE6B`, `81:EE74` |
| Effect $01 slot, $1928 plus $20 times index | +$05 | 2 | Integer X supplied by the producer. The tail does not apply VX. | `81:C3E0`, `81:EE5E`, `81:EE67` |
| Effect $01 slot, $1928 plus $20 times index | +$08 | 2 | Integer Y, initially parent Y plus a row delta minus the caller correction. | `81:C3E6`, `81:C3EA`, `81:C3ED` |
| Effect $01 slot, $1928 plus $20 times index | +$0E | 1 | Visibility state. Odd nonzero tail counts request the helper. Actual visibility depends on camera bounds. | `80:D369`, `81:EE39`, `81:EE62`, `81:EE79` |
| Effect $01 slot, $1928 plus $20 times index | +$11 | 1 | Shared attribute copied from $7F8304. | `81:EE2B`, `81:EE2F` |
| Effect $01 slot, $1928 plus $20 times index | +$16 | 1 | Group $0B, sequence seven. | `81:EE3F`, `81:EE43` |
| Effect $01 slot, $1928 plus $20 times index | +$18 | 1 | Parent attribute copied during publication. | `81:C3D4`, `81:C3D6` |
| Effect $01 slot, $1928 plus $20 times index | +$1A | 2 | Signed 8.8 horizontal speed. Applied until and including the latch update. | `81:C3F3`, `81:EE33`, `81:EE5E` |
| Effect $01 slot, $1928 plus $20 times index | +$1C | 2 | Signed 8.8 vertical speed. The sign test examines +$1D. Negative selects a reset to -32 followed by one final subtraction of four. | `81:C3F9`, `81:EE4C`, `81:EE58`, `81:EE5C`, `81:EE5E` |
| Effect $01 slot, $1928 plus $20 times index | +$1E | 2 | Unsigned Y then X velocity steps, four and zero. | `81:EE33`, `81:EE37`, `81:EE5E` |
| Data bank $86 | $C5EF | 12 | Three signed word pairs at a four-byte stride. In allocation order the (X,Y) offsets are (8,-4), (4,0), (-8,-3) before the scratch adjustment. | `81:C3C3`, `81:C3DD`, `81:C3E6`, `81:C402` |
| Data bank $86 | $C5FB | 12 | Parallel (VX,VY) pairs in subpixels per update, read as (16,128), (8,64), (-32,96). | `81:C3F0`, `81:C3F3`, `81:C3F6`, `81:C3F9` |
| Planty type 3 $06 | +$18 | 1 | Attribute copied to effect +$18 during each successful allocation. | `81:C3D4`, `81:C3D6` |
| Low WRAM | $1F17 | 1 | Pass selector. With nonzero $1F17 a fresh positive slot can refresh visibility but cannot age its countdown through $80D396. | `80:D293`, `80:D296`, `80:D298`, `80:D29D` |
| Planty type 3 $06 | +$0F | 1 | Bit seven completion takes priority over bit one fragment markers on both opening and closing. | `81:C2FF`, `81:C301`, `81:C30A`, `81:C375`, `81:C377`, `81:C37E` |
| Low WRAM | $0000 | 2 | Absolute Y correction, eight during opening and zero for closing or defeat. | `81:C2BB`, `81:C2BE`, `81:C31F`, `81:C322`, `81:C382`, `81:C385`, `81:C3EA` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F45D` | `1B EE 81` | encoded | `81:EE1B` | `80:F45C` | Long address for effect $01. |
| `80:F3D1` | `5C F4` | `80` | `80:F45C` | `80:D36F` | The first effect scan doubles ID $01 to reach this $80F3CF word. |
| `81:EE21` | `27 EE` | `81` | `81:EE27` | `81:EE1D` | Offset 0 selects initialization. |
| `81:EE23` | `48 EE` | `81` | `81:EE48` | `81:EE1D` | Offset 2 selects motion. |
| `81:EE25` | `82 EE` | `81` | `81:EE82` | `81:EE1D` | Offset 4 selects retirement. |
| `81:EE3A` | `B4 80 82` | encoded | `82:80B4` | `81:EE39` | Visibility on entry. |
| `81:EE44` | `07 8F 84` | encoded | `84:8F07` | `81:EE43` | Sequence selection. |
| `81:EE5F` | `74 81 82` | encoded | `82:8174` | `81:EE5E` | Velocity update and integration in both axes. |
| `81:EE68` | `5D 82 82` | encoded | `82:825D` | `81:EE67` | Vertical-only integration. |
| `81:EE7A` | `B4 80 82` | encoded | `82:80B4` | `81:EE79` | Visibility on odd remaining counts. |
| `81:EE7E` | `EA 8E 84` | encoded | `84:8EEA` | `81:EE7D` | Sequence advance. |
| `81:EE83` | `98 83 82` | encoded | `82:8398` | `81:EE82` | Release the small effect slot. |
| `81:C3C7` | `D3 82 82` | encoded | `82:82D3` | `81:C3C6` | The effect pool allocator, even though the local ID also occurs in unrelated tables. |
| `80:D299` | `80 D3` | `80` | `80:D380` | `80:D298` | Alternate scan. |
| `80:D29E` | `5B D3` | `80` | `80:D35B` | `80:D29D` | Normal scan. |
| `80:F8FF` | `E5 F9` | `80` | `80:F9E5` | `80:D55A` | Type 3 word for Planty. |
| `80:F9E6` | `41 C2 81` | encoded | `81:C241` | `80:F9E5` | Producer long-call address. |
| `81:C24F` | `55 C2` | `81` | `81:C255` | `81:C243` | Offset 0 selects Planty setup. |
| `81:C251` | `83 C2` | `81` | `81:C283` | `81:C243` | Offset 2 selects Planty active phase. |
| `81:C253` | `90 C3` | `81` | `81:C390` | `81:C243` | Offset 4 selects Planty release. |
| `81:C2C9` | `D1 C2` | `81` | `81:C2D1` | `81:C290` | Offset 0 selects hidden. |
| `81:C2CB` | `F2 C2` | `81` | `81:C2F2` | `81:C290` | Offset 2 selects opening. |
| `81:C2CD` | `2D C3` | `81` | `81:C32D` | `81:C290` | Offset 4 selects production. |
| `81:C2CF` | `68 C3` | `81` | `81:C368` | `81:C290` | Offset 6 selects closing. |
| `81:C2C2` | `C1 C3` | `81` | `81:C3C1` | `81:C2C1` | Defeat tail jump. |
| `81:C326` | `C1 C3` | `81` | `81:C3C1` | `81:C325` | Opening marker. |
| `81:C389` | `C1 C3` | `81` | `81:C3C1` | `81:C388` | Closing marker. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:F45C

Cross the bank boundary using the full three-byte address.

```asm
; Source    M   X   Instruction       Interpretation
80:F45C   8   8   JSL $81EE1B       ; Enter $81EE1B with D on the effect record and short A and indexes.
80:F460   8   8   RTS
```

### 80:D35B

Scan 31 effect slots in ascending address order.

```asm
; Source    M   X   Instruction       Interpretation
80:D35B   8   8   REP #$20
80:D35D  16   8   LDA #$1928        ; Begin at $1928.
80:D360  16   8   TCD               ; Make this direct page the active record.
80:D361  16   8   SEP #$30          ; Normalize the callback to M8 X8.
80:D363   8   8   LDA $00
80:D365   8   8   BEQ $80:D372      ; Skip activity zero.
80:D367   8   8   LDA #$80
80:D369   8   8   TRB $0E           ; Clear the high bit of +$0E.
80:D36B   8   8   LDA $0A           ; Read the local selector.
80:D36D   8   8   ASL A             ; Double it for the word table.
80:D36E   8   8   TAX
80:D36F   8   8   JSR ($F3CF,X)     ; Read the callback in program bank $80.
80:D372   8   8   REP #$21
80:D374  16   8   TDC
80:D375  16   8   ADC #$0020        ; Step by $20 bytes.
80:D378  16   8   CMP #$1D08
80:D37B  16   8   BCC $80:D360      ; Stop at $1D08 exclusive.
80:D37D  16   8   SEP #$30
80:D37F   8   8   RTS
```

### 80:D380

Apply the alternate activity filter to the same slots.

```asm
; Source    M   X   Instruction       Interpretation
80:D380   8   8   REP #$20
80:D382  16   8   LDA #$1928        ; Begin at $1928.
80:D385  16   8   TCD               ; Set D.
80:D386  16   8   SEP #$30          ; Use short registers.
80:D388   8   8   LDA $00
80:D38A   8   8   BEQ $80:D3A3      ; Zero skips this record.
80:D38C   8   8   BPL $80:D39B      ; Positive activity bypasses the callback.
80:D38E   8   8   LDA #$80
80:D390   8   8   TRB $0E           ; Clear the high visibility bit for negative activity.
80:D392   8   8   LDA $0A           ; Read the local selector.
80:D394   8   8   ASL A             ; Double the ID.
80:D395   8   8   TAX
80:D396   8   8   JSR ($F3CF,X)     ; Use the same $80F3CF table.
80:D399   8   8   BRA $80:D3A3      ; Jump to the stride calculation.
```

### 80:D39B

Only refresh eligible positive slots in this alternate pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D39B   8   8   LDA $0E
80:D39D   8   8   BPL $80:D3A3      ; Skip a clear high bit at +$0E.
80:D39F   8   8   JSL $8280B4       ; Refresh visibility without calling the effect controller.
80:D3A3   8   8   REP #$21
80:D3A5  16   8   TDC
80:D3A6  16   8   ADC #$0020        ; Add $20 to the current base.
80:D3A9  16   8   CMP #$1D08
80:D3AC  16   8   BCC $80:D385      ; Loop while still below $1D08.
80:D3AE  16   8   SEP #$30
80:D3B0   8   8   RTS
```

### 81:EE1B

Dispatch the current effect phase.

```asm
; Source    M   X   Instruction       Interpretation
81:EE1B   8   8   LDX $01           ; Use +$01 directly as an even byte offset.
81:EE1D   8   8   JSR ($EE21,X)     ; Read a word in program bank $81 and return here after the selected RTS.
81:EE20   8   8   RTL
```

### 81:EE27

Initialize only the effect-specific attributes and step bytes.

```asm
; Source    M   X   Instruction       Interpretation
81:EE27   8   8   LDA #$02
81:EE29   8   8   STA $01           ; Select phase two.
81:EE2B   8   8   LDA $7F8304
81:EE2F   8   8   STA $11           ; Copy flags from $7F8304.
81:EE31   8   8   STZ $12           ; Clear +$12.
81:EE33   8   8   STZ $1F           ; X step zero preserves the supplied horizontal speed.
81:EE35   8   8   LDA #$04
81:EE37   8   8   STA $1E           ; Use four subpixels per update for the Y step.
81:EE39   8   8   JSL $8280B4       ; Refresh visibility once on entry.
81:EE3D   8   8   LDA #$0B
81:EE3F   8   8   STA $16           ; Set sequence group $0B.
81:EE41   8   8   LDA #$07
81:EE43   8   8   JSL $848F07       ; Start sequence seven. No movement yet.
81:EE47   8   8   RTS
```

### 81:EE48

Check the incoming vertical sign before the two-axis step.

```asm
; Source    M   X   Instruction       Interpretation
81:EE48   8   8   LDX $02
81:EE4A   8   8   BNE $81:EE67      ; A nonzero motion latch selects the timed tail.
81:EE4C   8   8   LDA $1D
81:EE4E   8   8   BPL $81:EE5E      ; Nonnegative VY high skips the transition, including zero.
81:EE50   8   8   INC $02           ; Make +$02 nonzero for subsequent updates.
81:EE52   8   8   LDA #$3C
81:EE54   8   8   STA $03           ; Set the countdown to 60. No decrement on this call.
81:EE56   8   8   LDA #$E0
81:EE58   8   8   STA $1C           ; Write low velocity byte $E0.
81:EE5A   8   8   LDA #$FF
81:EE5C   8   8   STA $1D           ; High $FF makes VY -32.
81:EE5E   8   8   JSL $828174       ; The helper subtracts four first. Even on the transition it applies VX and subtracts the revised VY of -36 from Y.
81:EE62   8   8   JSL $8280B4       ; Refresh visibility. No sequence advance on this path.
81:EE66   8   8   RTS
```

### 81:EE67

Move vertically before decrementing the tail timer.

```asm
; Source    M   X   Instruction       Interpretation
81:EE67   8   8   JSL $82825D       ; Subtract VY from Y only. X and both velocities stay unchanged.
81:EE6B   8   8   DEC $03           ; Age +$03 after movement.
81:EE6D   8   8   BNE $81:EE74      ; A nonzero remainder proceeds to the visibility gate.
81:EE6F   8   8   LDA #$04
81:EE71   8   8   STA $01           ; Set phase four on the sixtieth move and return without another sequence call.
81:EE73   8   8   RTS
```

### 81:EE74

Use the parity of the remaining count after decrement.

```asm
; Source    M   X   Instruction       Interpretation
81:EE74   8   8   LDA $03
81:EE76   8   8   LSR A
81:EE77   8   8   BCC $81:EE7D      ; Even values skip the visibility helper.
81:EE79   8   8   JSL $8280B4       ; Recheck visibility at 59, 57 and so on through one.
81:EE7D   8   8   JSL $848EEA       ; Advance the sequence on every nonterminal tail update.
81:EE81   8   8   RTS
```

### 81:EE82

Release on the next dispatch.

```asm
; Source    M   X   Instruction       Interpretation
81:EE82   8   8   JSL $828398       ; Clear words at offsets zero, two and $0E. This resets the next user of the slot to phase and latch zero.
81:EE86   8   8   RTS
```

### 81:C3C1

Attempt three effect allocations in reverse table order.

```asm
; Source    M   X   Instruction       Interpretation
81:C3C1   8   8   REP #$10          ; Set long indexes and keep byte A.
81:C3C3   8  16   LDY #$0008        ; Start Y at eight.
81:C3C6   8  16   JSL $8282D3       ; Request a slot at $1928 through $1CE8. A free leading word returns Z set with M8 X16 and preserves Y.
81:C3CA   8  16   BNE $81:C404      ; A full pool skips the remaining rows. Earlier effects stay active.
81:C3CC   8  16   INC $0000,X       ; Increment the activity byte to one, which qualifies for the first scan.
81:C3CF   8  16   LDA #$01
81:C3D1   8  16   STA $000A,X       ; Write effect ID one.
81:C3D4   8  16   LDA $18
81:C3D6   8  16   STA $0018,X       ; Copy parent +$18.
81:C3D9   8  16   REP #$21
81:C3DB  16  16   LDA $05
81:C3DD  16  16   ADC $C5EF,Y       ; Index the signed displacement pairs at $86C5EF.
81:C3E0  16  16   STA $0005,X       ; Store integer parent X plus displacement.
81:C3E3  16  16   LDA $08
81:C3E5  16  16   CLC
81:C3E6  16  16   ADC $C5F1,Y       ; Add the corresponding Y offset.
81:C3E9  16  16   SEC
81:C3EA  16  16   SBC $0000         ; Subtract the caller-supplied absolute scratch word at $0000.
81:C3ED  16  16   STA $0008,X       ; Store integer Y.
81:C3F0  16  16   LDA $C5FB,Y       ; Read VX from the parallel $86C5FB table.
81:C3F3  16  16   STA $001A,X       ; Store the signed velocity word.
81:C3F6  16  16   LDA $C5FD,Y       ; Read the matching VY.
81:C3F9  16  16   STA $001C,X       ; Store the starting vertical velocity.
81:C3FC  16  16   SEP #$20
81:C3FE   8  16   DEY
81:C3FF   8  16   DEY
81:C400   8  16   DEY
81:C401   8  16   DEY
81:C402   8  16   BPL $81:C3C6      ; Decrement Y four times to visit offsets eight, four and zero.
81:C404   8  16   SEP #$20          ; SEP sets only M. Both success and failure return short A and long indexes.
81:C406   8  16   RTS
```

### 80:D293

Select the alternate effect pass when $1F17 is nonzero.

```asm
; Source    M   X   Instruction       Interpretation
80:D293   8   8   LDX $1F17         ; Read the pass selector.
80:D296   8   8   BEQ $80:D29D      ; Zero selects the regular scan.
80:D298   8   8   JSR $D380         ; Only negative activity dispatches here.
80:D29B   8   8   BRA $80:D2A0      ; Rejoin the scheduler after the effect pass.
```

### 80:D29D

Run the normal effect pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D29D   8   8   JSR $D35B         ; The producer increments activity to one, so this pass is the relevant path for a fresh fragment.
```

### 80:D556

Identify the producer through the enemy directory.

```asm
; Source    M   X   Instruction       Interpretation
80:D556   8   8   LDA $0A           ; Read the local type 3 ID.
80:D558   8   8   ASL A
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; Selector $06 reaches the word at $80F8FF.
```

### 80:F9E5

Bridge Planty to bank $81.

```asm
; Source    M   X   Instruction       Interpretation
80:F9E5   8   8   JSL $81C241       ; Enter with D on the parent.
80:F9E9   8   8   RTS
```

### 81:C241

Locate the parent active phase.

```asm
; Source    M   X   Instruction       Interpretation
81:C241   8   8   LDX $01
81:C243   8   8   JSR ($C24F,X)     ; Use the unscaled phase as a word offset.
81:C246   8   8   LDA $11
81:C248   8   8   AND #$3F
81:C24A   8   8   ORA $33
81:C24C   8   8   STA $11           ; Merge facing after the selected routine. The debris tail jump can return with long indexes. This epilogue uses byte A only.
81:C24E   8   8   RTL
```

### 82:825D

Integrate the vertical coordinate alone.

```asm
; Source    M   X   Instruction       Interpretation
82:825D   8   8   PHP               ; Preserve the entry status.
82:825E   8   8   REP #$20
82:8260  16   8   LDA $07
82:8262  16   8   SEC
82:8263  16   8   SBC $1C
82:8265  16   8   STA $07           ; Subtract VY from the low position word including fraction.
82:8267  16   8   SEP #$20
82:8269   8   8   BIT $1D
82:826B   8   8   BMI $82:8275      ; Negative VY needs high-byte sign extension.
82:826D   8   8   LDA $09
82:826F   8   8   SBC #$00
82:8271   8   8   STA $09           ; Propagate the borrow through the high position byte.
82:8273   8   8   PLP               ; Restore entry status.
```

### 82:8274

Return for nonnegative vertical velocity.

```asm
; Source    M   X   Instruction       Interpretation
82:8274   8   8   RTL               ; The effect calls with M8 X8.
```

### 82:8275

Sign-extend negative velocity into the high position byte.

```asm
; Source    M   X   Instruction       Interpretation
82:8275   8   8   LDA $09
82:8277   8   8   SBC #$FF          ; Subtract $FF and the outstanding borrow.
82:8279   8   8   STA $09           ; Store only the high Y byte. No X or velocity write occurs.
82:827B   8   8   PLP               ; Restore entry status.
```

### 82:827C

Return from the negative velocity path.

```asm
; Source    M   X   Instruction       Interpretation
82:827C   8   8   RTL               ; The tail uses this path with VY -36.
```

### 80:D2A0

Rejoin the scheduler.

```asm
; Source    M   X   Instruction       Interpretation
80:D2A0   8   8   LDX $1F18         ; The following slot family has its own pass selector.
```

### 81:C283

Distinguish removal outside the camera from defeat.

```asm
; Source    M   X   Instruction       Interpretation
81:C283   8   8   JSL $82806E       ; Test the camera margin.
81:C287   8   8   BCC $81:C28E      ; In range runs the action and damage logic.
81:C289   8   8   LDA #$04
81:C28B   8   8   STA $01           ; Out of range selects release without fragments.
81:C28D   8   8   RTS
```

### 81:C28E

Check the parent after the selected action.

```asm
; Source    M   X   Instruction       Interpretation
81:C28E   8   8   LDX $02
81:C290   8   8   JSR ($C2C9,X)     ; Index the four action words by +$02.
81:C293   8   8   JSL $8280B4       ; Update visibility. A marker call can leave X16, while other actions return X8.
81:C297   8   8   LDA $7F8304
81:C29B   8   8   STA $11           ; Copy the global flags.
81:C29D   8   8   JSL $849B43       ; Check incoming damage.
81:C2A1   8   8   BEQ $81:C2C4      ; No hit goes to the contact helper.
81:C2A3   8   8   LDA #$0E
81:C2A5   8   8   TRB $11           ; Clear flag mask $0E.
81:C2A7   8   8   LDA $27
81:C2A9   8   8   AND #$7F
81:C2AB   8   8   BNE $81:C2C4      ; A surviving parent skips defeat debris.
81:C2AD   8   8   LDA #$04
81:C2AF   8   8   STA $01           ; Schedule parent release.
81:C2B1   8   8   LDA #$00
81:C2B3   8   8   JSL $84A37F       ; Run the drop service.
81:C2B7   8   8   JSL $84A4AB       ; Request the separate effect before these fragments.
81:C2BB   8   8   STZ $0000         ; Clear the low Y correction byte.
81:C2BE   8   8   STZ $0001         ; Clear the high byte.
81:C2C1   8   8   JMP $C3C1         ; Tail-call the fragment producer with zero correction.
```

### 81:C2C4

Finish the nonlethal path.

```asm
; Source    M   X   Instruction       Interpretation
81:C2C4   8   8   JSL $849B03       ; Check player contact.
81:C2C8   8   8   RTS
```

### 81:C2F2

Initialize the opening once.

```asm
; Source    M   X   Instruction       Interpretation
81:C2F2   8   8   LDX $03
81:C2F4   8   8   BNE $81:C2FF      ; Subsequent calls inspect the sequence marker.
81:C2F6   8   8   INC $03           ; Latch initialization.
81:C2F8   8   8   LDA #$00
81:C2FA   8   8   JSL $848F07       ; Select sequence zero.
81:C2FE   8   8   RTS
```

### 81:C2FF

Test completion before the opening marker.

```asm
; Source    M   X   Instruction       Interpretation
81:C2FF   8   8   LDA $0F
81:C301   8   8   BPL $81:C30A      ; A clear high bit permits the marker test.
81:C303   8   8   LDA #$04
81:C305   8   8   STA $02           ; Completion selects production.
81:C307   8   8   STZ $03           ; Reset the parent substate.
81:C309   8   8   RTS
```

### 81:C30A

Request fragments eight pixels higher at the opening marker.

```asm
; Source    M   X   Instruction       Interpretation
81:C30A   8   8   BIT #$02
81:C30C   8   8   BEQ $81:C328      ; A clear bit one bypasses allocation.
81:C30E   8   8   REP #$20
81:C310  16   8   LDA #$C5E3
81:C313  16   8   STA $20           ; Install $C5E3 before the request.
81:C315  16   8   SEP #$20
81:C317   8   8   LDA #$2F
81:C319   8   8   JSL $8088A2       ; Send control $2F to the sound driver.
81:C31D   8   8   LDA #$08
81:C31F   8   8   STA $0000         ; Store correction eight at absolute $0000.
81:C322   8   8   STZ $0001         ; Clear its high byte.
81:C325   8   8   JSR $C3C1         ; Request up to three effects. The producer returns M8 X16.
```

### 81:C328

Continue the parent sequence even if the pool is full.

```asm
; Source    M   X   Instruction       Interpretation
81:C328   8   8   JSL $848EEA       ; Marker bypass enters X8. The allocation path enters X16. The sequence helper preserves P.
81:C32C   8   8   RTS
```

### 81:C368

Initialize closing once.

```asm
; Source    M   X   Instruction       Interpretation
81:C368   8   8   LDX $03
81:C36A   8   8   BNE $81:C375      ; Subsequent updates inspect the marker.
81:C36C   8   8   INC $03           ; Latch initialization.
81:C36E   8   8   LDA #$04
81:C370   8   8   JSL $848F07       ; Select sequence four.
81:C374   8   8   RTS
```

### 81:C375

Check closing completion first.

```asm
; Source    M   X   Instruction       Interpretation
81:C375   8   8   LDA $0F
81:C377   8   8   BPL $81:C37E      ; A clear high bit permits a marker check.
81:C379   8   8   STZ $02           ; Return to hidden.
81:C37B   8   8   STZ $03           ; Reset the substate.
81:C37D   8   8   RTS
```

### 81:C37E

Use no extra upward adjustment on closing.

```asm
; Source    M   X   Instruction       Interpretation
81:C37E   8   8   BIT #$02
81:C380   8   8   BEQ $81:C38B      ; A clear bit one skips this request.
81:C382   8   8   STZ $0000         ; Clear the low correction byte.
81:C385   8   8   STZ $0001         ; Clear the high byte.
81:C388   8   8   JSR $C3C1         ; Invoke the same producer.
```

### 81:C38B

Advance after the closing marker.

```asm
; Source    M   X   Instruction       Interpretation
81:C38B   8   8   JSL $848EEA       ; Marker bypass enters X8. The producer path enters X16. Status is saved inside the helper.
81:C38F   8   8   RTS
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `docs/levels/x1-event-review.md`
- `EnemyExtractor/Data/catalog.json`
- `docs/enemies/common-enemy-inventory.json`
- `XSharp/Engine/IO/LevelEntityLoader.cs`
- `XSharp.LevelSandbox/Assets/Levels/X1/02.xlevel`
- `docs/parity/native-code/x1/x1-actor-planty.md`
- `docs/enemies/native/review/X1-Planty.md`
- `XSharp.Enemies.X1/Enemies/Functional/Planty.cs`

## Open questions

- Static review of X1 USA 1.0, header $00, SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. No emulator or timing trace. Reset $80801B through $80801E selects DBR $86, mirrored at $06 for ROM data. The indexed jump words use the program bank independently.
- The common inventory associates both Iworm and Planty with $06. The catalog, X1 loader, reviewed controller and its spawn instructions support Planty as this producer. The separate immediate $01 stores at $819E3D, $83B112, $84A363 and $87BA1D follow other pool allocators. A direct-store search cannot rule out additional computed selectors.
- The reviewed Planty source and packaged controller review establish the parent and its markers. They do not establish a matching rendered debris lifetime or real allocation pressure. This note follows the fragment updates independently of the separate Iworm projectile. Initial fractional bytes are not assigned by this producer, so absolute subpixel origins are unspecified.
