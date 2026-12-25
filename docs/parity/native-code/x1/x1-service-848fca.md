# X1 — Pose requests and the eight-byte OBJ transfer queue

X1 USA 1.0. A selector or expired frame timer writes an image and sets bit 7 at actor +$17. The scheduler clears that bit before looking up a bank $85 list. A zero initial count consumes the request without modifying the transfer queue. Otherwise each five-byte descriptor contributes one eight-byte queue record. The scheduler publishes the byte cursor only after processing a terminal descriptor. The consumer at $80:8330..8377 sends these fields to VRAM and DMA registers and clears the cursor and tile budget. Word arithmetic applies a per-resource source offset and an actor tile displacement. The projectile and boss examples share the service but use different image tables and source banks.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor direct page | +$10 | 1 | Resource index. Twice this byte indexes a little-endian base in $7F:8000. The sled sets $FF and Storm Eagle sets $83. | `83:A3BE`, `87:D89D`, `84:8FE8`, `84:8FEF` |
| Actor direct page | +$17 | 1 | Image in bits zero through six and transfer request in bit seven. A zero list still clears the request. | `84:8F49`, `84:8F4D`, `84:8FDA`, `84:8FE0`, `84:8FF6` |
| Actor direct page | +$18 | 1 | Unsigned OBJ tile displacement. Each tile adds 16 VRAM words to the destination. | `84:903C`, `84:903E`, `84:9045` |
| Actor direct page | +$31 | 2 | Image-table base in bank $85. The next word at base plus twice the image is a relative offset, added back to the base within 16 bits. | `83:A409`, `87:D8B7`, `84:8FFE`, `84:9000` |
| WRAM bank $7F | $8000 + 2 * resource | 2 | Unsigned source address adjustment. The long indexed load permits indices $00..$FF. A two-byte result is copied to absolute $0000. | `84:8FEF`, `84:8FF3`, `84:9036` |
| Bank $85 descriptor at X, stride five | +$00 | 1 | Length in 16-byte units. Only a zero at the first record bypasses queue construction. Half this byte, rounded down, contributes to the budget. | `84:900C`, `84:9018`, `84:9023` |
| Bank $85 descriptor at X, stride five | +$01 | 3 | Source offset low word and source bank byte. Only the word is adjusted by the selected resource base. | `84:9032`, `84:9036`, `84:904A` |
| Bank $85 descriptor at X, stride five | +$04 | 1 | Bits 0..6 are the destination word address high byte before tile displacement. Bit 7 ends the list after this descriptor. | `84:9056`, `84:9059`, `84:9074` |
| Low WRAM | $00A3 | 1 | Next free byte offset from $0500. Normal records advance this cursor by eight. A zero start count leaves it unchanged. | `84:9003`, `84:9006`, `84:9080` |
| Low WRAM | $1F25 | 1 | Shared upload budget in 32-byte units. Each record adds its own count shifted right by one with byte wrap. | `84:901D`, `84:9020` |
| Low WRAM | $1F9D | 1 | Counter incremented on unequal long-address comparison before the pending-bit test. | `84:8FD7` |
| WRAM $0500 + Y, stride eight | +$00 | 1 | VRAM increment control $80, read at $80:8342 for $2115. | `84:9015` |
| WRAM $0500 + Y, stride eight | +$01 | 2 | Destination word address equals ((page and $7F) times 256) plus actor tile index times 16. Read at $80:834A for $2116. | `84:9053`, `84:9061`, `84:907A` |
| WRAM $0500 + Y, stride eight | +$03 | 2 | DMA byte length, count times 16. Read at $80:8350 for $4305. | `84:902F` |
| WRAM $0500 + Y, stride eight | +$05 | 3 | Adjusted source address word and unmodified bank. Read at $80:8356 and $80:835E for $4302 and $4304. | `84:9039`, `84:904D` |
| Actor direct page | +$13 | 1 | Remaining updates of the current frame. A decrement to zero installs the next frame. | `84:8EEE`, `84:8F3E` |
| Actor direct page | +$14 | 2 | Current sequence address. Selector setup first stores the script-table base here. On expiry the stepper adds three and can follow the word there if marker bit seven was set. | `84:8F20`, `84:8F34`, `84:8F38`, `84:8EF8`, `84:8F01`, `84:8F03` |
| Actor direct page | +$0F | 1 | Script marker. Bit seven enables the relative word following the current record when its duration expires. | `84:8EFD`, `84:8EFF`, `84:8F44` |
| Actor direct page | +$16 | 1 | Assembly index with a three-byte pointer at $AF:A000 plus three times this value. This differs from the resource index at +$10. | `83:A3C2`, `87:DBCD`, `84:8F0E`, `84:8F1C`, `84:8F24` |
| ROM bank $85 | $B049 | 24 | Twelve relative words in this sled table. Images 0..4 and 9..11 give $0018. Images 5..8 give $0022. The lists therefore begin at $85:B061 and $85:B06B. | `83:A406`, `83:A409`, `84:8FFE`, `84:9000` |
| ROM bank $85 | $B32E | 68 | Eagle transfer directory of 34 relative words. Images 0 and 28 select $B372, image 32 selects $B378 and all other entries select the zero record at $B377. | `87:D8B4`, `87:D8B7`, `84:8FFE`, `84:9000` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `83:A418` | `07 8F 84` | encoded | `84:8F07` | `83:A417` | Sled selector installation. |
| `83:A41C` | `CA 8F 84` | encoded | `84:8FCA` | `83:A41B` | Initial sled transfer request. |
| `83:A42F` | `CA 8F 84` | encoded | `84:8FCA` | `83:A42E` | Post-phase sled transfer request. |
| `83:A451` | `EA 8E 84` | encoded | `84:8EEA` | `83:A450` | Advance the current sled script. |
| `87:DBD8` | `07 8F 84` | encoded | `84:8F07` | `87:DBD7` | Eagle dive selector installation. |
| `87:DBDC` | `CA 8F 84` | encoded | `84:8FCA` | `87:DBDB` | Eagle dive transfer request. |
| `AF:A1BF` | `E7 E0 AF` | encoded | `AF:E0E7` | `84:8F1C` | Sled script table. Three-byte assembly directory entry. The low word is read here and the bank at $84:8F24. |
| `AF:A19E` | `CA DB AF` | encoded | `AF:DBCA` | `84:8F1C` | Eagle dive script table. Three-byte assembly directory entry. The low word is read here and the bank at $84:8F24. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 84:8FC8

Clean-image exit with no pending data-bank byte.

```asm
; Source    M   X   Instruction       Interpretation
84:8FC8   8   8   PLP               ; Restore the flags saved at entry. The clean branch never changes DB.
```

### 84:8FC9

Clean return in the byte mode used by the reviewed callers.

```asm
; Source    M   X   Instruction       Interpretation
84:8FC9   8   8   RTL               ; RTL returns to the caller, including callers that tail-jumped here.
```

### 84:8FCA

Check the request and arrange the data banks on the stack.

```asm
; Source    M   X   Instruction       Interpretation
84:8FCA   8   8   PHP               ; Preserve caller status, including both width bits.
84:8FCB   8   8   SEP #$30          ; Force byte widths regardless of caller state.
84:8FCD   8   8   LDA $84A481       ; Read the first comparison byte by long address.
84:8FD1   8   8   CMP $849D29
84:8FD5   8   8   BEQ $84:8FDA      ; Equal bytes skip the counter update.
84:8FD7   8   8   INC $1F9D         ; Increment this byte on inequality, even before inspecting the request.
84:8FDA   8   8   LDA $17
84:8FDC   8   8   BPL $84:8FC8      ; Bit 7 clear goes directly to the status-only return.
84:8FDE   8   8   AND #$7F
84:8FE0   8   8   STA $17           ; Clear the pending bit before any table lookup, retaining the seven-bit image.
84:8FE2   8   8   PEA $8685         ; Push $86 then $85. The second byte remains for the common dirty exit.
84:8FE5   8   8   PLB               ; Select DB=$85 for the descriptor table and list.
```

### 84:8FE6

Resolve the resource base, image list and output cursor.

```asm
; Source    M   X   Instruction       Interpretation
84:8FE6   8   8   REP #$30          ; Use 16-bit A, X and Y.
84:8FE8  16  16   LDA $10
84:8FEA  16  16   AND #$00FF        ; Use only actor +$10, excluding neighboring flags.
84:8FED  16  16   ASL A             ; Two bytes per resource base.
84:8FEE  16  16   TAX
84:8FEF  16  16   LDA $7F8000,X     ; Read the source adjustment through a long address independent of DB.
84:8FF3  16  16   STA $0000         ; Absolute scratch word in low WRAM, outside the actor direct page.
84:8FF6  16  16   LDA $17
84:8FF8  16  16   AND #$00FF        ; Exclude +$18 from the image index.
84:8FFB  16  16   ASL A             ; Double the cleared image byte for the relative word table.
84:8FFC  16  16   TAY
84:8FFD  16  16   CLC
84:8FFE  16  16   LDA ($31),Y       ; Read a word at DB=$85, offset (+$31) + 2 times image.
84:9000  16  16   ADC $31           ; Add the table base to the relative offset with carry cleared at $84:8FFD.
84:9002  16  16   TAX               ; X now addresses the first descriptor in the same bank.
84:9003  16  16   LDA $00A3
84:9006  16  16   AND #$00FF        ; Only the low queue cursor byte participates.
84:9009  16  16   TAY               ; Use the zero-extended byte offset as the output index.
84:900A  16  16   SEP #$20          ; Keep word indices while narrowing A.
84:900C   8  16   LDA $0000,X
84:900F   8  16   BEQ $84:9083      ; Zero first count consumes the image request without publishing any queue record.
```

### 84:9011

Prepare one queue entry. Subsequent iterations enter with word A and normalize it immediately.

```asm
; Source    M   X   Instruction       Interpretation
84:9011   8  16   SEP #$20          ; Force byte A for either entry and retain word indices.
84:9013   8  16   LDA #$80
84:9015   8  16   STA $0500,Y       ; Write $80 for the consumer to load into $2115.
84:9018   8  16   LDA $0000,X
84:901B   8  16   LSR A             ; Convert the count to whole 32-byte units by dropping bit zero.
84:901C   8  16   CLC
84:901D   8  16   ADC $1F25
84:9020   8  16   STA $1F25         ; Accumulate the tile budget modulo 256.
84:9023   8  16   LDA $0000,X
84:9026   8  16   REP #$21          ; Word A and clear carry for the transfer size.
84:9028  16  16   AND #$00FF        ; Discard the hidden high accumulator byte.
84:902B  16  16   ASL A
84:902C  16  16   ASL A
84:902D  16  16   ASL A
84:902E  16  16   ASL A
84:902F  16  16   STA $0503,Y       ; Store count times 16 as a little-endian byte length.
84:9032  16  16   LDA $0001,X       ; Fetch the low 16 source address bits.
84:9035  16  16   CLC
84:9036  16  16   ADC $0000         ; Add the resource base modulo 65536. Overflow does not change the source bank.
84:9039  16  16   STA $0505,Y       ; Write the adjusted source word.
84:903C  16  16   LDA $17           ; Read image and tile index together.
84:903E  16  16   AND #$FF00        ; Keep only actor +$18 in the high byte.
84:9041  16  16   LSR A
84:9042  16  16   LSR A
84:9043  16  16   LSR A
84:9044  16  16   LSR A
84:9045  16  16   STA $0002         ; After four shifts the displacement equals the tile index times 16 VRAM words.
```

### 84:9048

Compose the destination and advance separate source and queue cursors.

```asm
; Source    M   X   Instruction       Interpretation
84:9048  16  16   SEP #$20
84:904A   8  16   LDA $0003,X       ; Descriptor byte three is the original source bank.
84:904D   8  16   STA $0507,Y       ; Publish the bank unchanged.
84:9050   8  16   LDA $0002
84:9053   8  16   STA $0501,Y       ; Store the low byte of the tile displacement.
84:9056   8  16   LDA $0004,X       ; Descriptor byte four combines destination page and end flag.
84:9059   8  16   BMI $84:9072      ; Bit seven selects the final record handler.
84:905B   8  16   AND #$7F
84:905D   8  16   CLC
84:905E   8  16   ADC $0003         ; Add the high displacement byte to the seven-bit destination page.
84:9061   8  16   STA $0502,Y       ; Finish this nonfinal destination word.
84:9064   8  16   REP #$21          ; Clear carry and restore word A for both cursor additions.
84:9066  16  16   TYA
84:9067  16  16   ADC #$0008        ; Advance Y by eight bytes.
84:906A  16  16   TAY
84:906B  16  16   TXA
84:906C  16  16   ADC #$0005        ; Advance X by five bytes. The prior Y addition leaves carry clear within the queue.
84:906F  16  16   TAX
84:9070  16  16   BRA $84:9011      ; Continue without repeating the initial count-zero test.
```

### 84:9072

Commit the final record and publish the new byte cursor.

```asm
; Source    M   X   Instruction       Interpretation
84:9072   8  16   SEP #$30          ; Truncate X and Y to bytes, retaining the low output cursor.
84:9074   8   8   AND #$7F          ; Remove the end flag.
84:9076   8   8   CLC
84:9077   8   8   ADC $0003         ; Add the displacement high byte, at most $0F. The sum is at most $8E, leaving carry clear.
84:907A   8   8   STA $0502,Y       ; Store the high destination byte at the final queue entry.
84:907D   8   8   TYA
84:907E   8   8   ADC #$08          ; Add eight to the low cursor with carry clear from the bounded destination addition.
84:9080   8   8   STA $00A3         ; Write the next free offset to $00A3 only at list completion.
```

### 84:9083

Dirty exit. The zero-count branch arrives with 16-bit indices and the final-record route with byte indices.

```asm
; Source    M   X   Instruction       Interpretation
84:9083   8   8   PLB               ; Pop the reserved $86 into DB. This is a fixed bank, independent of the incoming DB.
84:9084   8   8   PLP               ; Restore caller status and register widths.
```

### 84:9085

Dirty return under the reviewed restored caller widths.

```asm
; Source    M   X   Instruction       Interpretation
84:9085   8   8   RTL               ; Return to the long-call site.
```

### 84:8EEA

Advance an existing sequence only when the duration byte expires.

```asm
; Source    M   X   Instruction       Interpretation
84:8EEA   8   8   PHP               ; Save caller flags and then the incoming bank.
84:8EEB   8   8   PHB
84:8EEC   8   8   SEP #$30          ; Use byte countdown and marker reads.
84:8EEE   8   8   DEC $13
84:8EF0   8   8   BNE $84:8F4F      ; A nonzero countdown goes directly to the restore path without marking a transfer.
84:8EF2   8   8   LDA #$AF
84:8EF4   8   8   PHA
84:8EF5   8   8   PLB               ; Use DB=$AF while advancing the current sequence.
84:8EF6   8   8   REP #$21          ; Word A, byte indices and clear carry.
84:8EF8  16   8   LDA $14
84:8EFA  16   8   ADC #$0003        ; Advance three bytes past duration, marker and image.
84:8EFD  16   8   LDY $0F
84:8EFF  16   8   BPL $84:8F38      ; If the old marker lacks bit seven, A already points to the next record.
84:8F01  16   8   STA $14           ; For a negative marker use the following word as a relative branch.
84:8F03  16   8   ADC ($14)         ; Add the indirect word to its own address, inheriting carry from the three-byte advance.
84:8F05  16   8   BRA $84:8F38      ; Converge on installation of the next record.
```

### 84:8F07

Build a pose script pointer from the assembly and input selector.

```asm
; Source    M   X   Instruction       Interpretation
84:8F07   8   8   PHP
84:8F08   8   8   PHB               ; Preserve DB during script selection.
84:8F09   8   8   REP #$30          ; Set A, X and Y to words.
84:8F0B  16  16   STA $000E         ; Save the selector temporarily. Only its low byte is used.
84:8F0E  16  16   LDA $16
84:8F10  16  16   AND #$00FF
84:8F13  16  16   STA $000C         ; Cache the zero-extended assembly index.
84:8F16  16  16   ASL A
84:8F17  16  16   CLC
84:8F18  16  16   ADC $000C         ; Compute three times the assembly for a long pointer directory.
84:8F1B  16  16   TAX
84:8F1C  16  16   LDA $AFA000,X     ; Fetch the low word of the entry at $AF:A000 + X.
84:8F20  16  16   STA $14           ; Store the script table offset.
84:8F22  16  16   SEP #$20
84:8F24   8  16   LDA $AFA002,X     ; Read byte two as its bank.
84:8F28   8  16   PHA
84:8F29   8  16   PLB               ; Install that bank for indirect reads.
84:8F2A   8  16   REP #$20
84:8F2C  16  16   LDA $000E
84:8F2F  16  16   AND #$00FF        ; Reduce the caller selector to a byte.
84:8F32  16  16   ASL A             ; Two bytes per selector. Shifting a zero-extended byte clears carry in word A.
84:8F33  16  16   TAY
84:8F34  16  16   LDA ($14),Y       ; Read the selected relative word using +$14 as the base.
84:8F36  16  16   ADC $14           ; Resolve the script address within the bank.
```

### 84:8F38

Install the frame. The timer path has byte X and the selector path word X until SEP.

```asm
; Source    M   X   Instruction       Interpretation
84:8F38  16  16   STA $14           ; Store the resolved word pointer before narrowing registers.
84:8F3A  16  16   SEP #$30          ; Normalize both paths to byte A and byte indices.
84:8F3C   8   8   LDA ($14)
84:8F3E   8   8   STA $13           ; Duration is the first byte.
84:8F40   8   8   LDY #$01
84:8F42   8   8   LDA ($14),Y
84:8F44   8   8   STA $0F           ; Marker is the second byte.
84:8F46   8   8   INY
84:8F47   8   8   LDA ($14),Y
84:8F49   8   8   STA $17           ; Load the third byte as the image.
84:8F4B   8   8   LDA #$80
84:8F4D   8   8   TSB $17           ; Set bit seven to request transfer even when this image has a zero descriptor.
```

### 84:8F4F

Common script return.

```asm
; Source    M   X   Instruction       Interpretation
84:8F4F   8   8   PLB               ; Restore incoming DB.
84:8F50   8   8   PLP               ; Restore the flags saved by the chosen entry.
```

### 84:8F51

The reviewed actor callers use byte mode.

```asm
; Source    M   X   Instruction       Interpretation
84:8F51   8   8   RTL               ; Return with the request status in the actor.
```

### 83:A3BC

Charged Shotgun Ice sled resource setup.

```asm
; Source    M   X   Instruction       Interpretation
83:A3BC   8   8   LDA #$FF
83:A3BE   8   8   STA $10           ; Select resource index $FF.
83:A3C0   8   8   LDA #$95
83:A3C2   8   8   STA $16           ; Use assembly $95.
```

### 83:A406

Sled initial selection and immediate transfer.

```asm
; Source    M   X   Instruction       Interpretation
83:A406  16   8   LDA #$B049        ; Word A holds table offset $B049.
83:A409  16   8   STA $31           ; Store the bank $85 table offset in the actor.
83:A40B  16   8   SEP #$20          ; Restore byte A before selecting the script.
83:A40D   8   8   LDA #$40
83:A40F   8   8   STA $1E
83:A411   8   8   LDA #$FF
83:A413   8   8   STA $2F
83:A415   8   8   LDA #$00
83:A417   8   8   JSL $848F07       ; Selector zero in assembly $95 starts on image zero.
83:A41B   8   8   JSL $848FCA       ; Resolve $85:B049 + $0018 to $85:B061. The first descriptor continues to a second, final descriptor.
83:A41F   8   8   JML $8280B4       ; Pass control to the general presentation routine.
```

### 83:A429

The sled checks for new image requests again after its phase dispatch.

```asm
; Source    M   X   Instruction       Interpretation
83:A429   8   8   LDX $02
83:A42B   8   8   JSR ($A446,X)     ; Run the indexed phase.
83:A42E   8   8   JSL $848FCA       ; The scheduler checks whether the phase installed a new image.
```

### 83:A450

Sled phase zero provides a caller for the timer entry.

```asm
; Source    M   X   Instruction       Interpretation
83:A450   8   8   JSL $848EEA       ; Advance the three-byte script before the common post-phase request check.
```

### 87:D89B

Storm Eagle chooses a cached resource and its own table.

```asm
; Source    M   X   Instruction       Interpretation
87:D89B   8   8   LDA #$83
87:D89D   8   8   STA $10           ; Resource $83 indexes the word at $7F:8106.
87:D89F   8   8   LDA #$02
87:D8A1   8   8   STA $12
87:D8A3   8   8   STZ $27
87:D8A5   8   8   STZ $36
87:D8A7   8   8   STZ $37
87:D8A9   8   8   LDA #$04
87:D8AB   8   8   STA $26
87:D8AD   8   8   REP #$20          ; Switch to word A for the following offsets.
87:D8AF  16   8   LDA #$D407
87:D8B2  16   8   STA $20
87:D8B4  16   8   LDA #$B32E
87:D8B7  16   8   STA $31           ; Install table $85:B32E.
87:D8B9  16   8   SEP #$20          ; Return A to byte mode.
87:D8BB   8   8   STZ $02
87:D8BD   8   8   RTL
```

### 87:DBCB

Storm Eagle pairs a selector change with an immediate request check.

```asm
; Source    M   X   Instruction       Interpretation
87:DBCB   8   8   LDA #$8A
87:DBCD   8   8   STA $16           ; Select assembly $8A.
87:DBCF   8   8   LDA #$01
87:DBD1   8   8   TRB $11
87:DBD3   8   8   LDA #$02
87:DBD5   8   8   STA $38           ; Save selector two.
87:DBD7   8   8   JSL $848F07       ; The directory entry at $AF:A19E selects $AF:DBCA. Selector two resolves to $AF:DC3E and starts on image 32.
87:DBDB   8   8   JSL $848FCA       ; The image 32 word at $85:B36E adds $004A to $B32E. The two-record list starts at $85:B378. Image 33 instead resolves to the zero count at $85:B377.
```

## Sources

- `EnemyExtractor/X1DynamicSpriteTiles.cs`
- `EnemyExtractor/PlayerWeaponExtractor.X1WeaponAtlas.cs`
- `docs/parity/x1-shotgun-ice/README.md`
- `docs/bosses/review/X1-StormEagle.md`
- `docs/parity/native-code/x1/x1-shotgun-ice.md`
- `docs/parity/native-code/x1/x1-storm-eagle.md`

## Open questions

- Static CPU review only. No timing, pixel, cache lifetime or VRAM residency comparison. The NMI consumer is reviewed separately.
- X1DynamicSpriteTiles.Compose replays an initial frame and a canonical sequence, limits lists to 32 records and rejects odd half-tile counts. The scheduler tests only the first count for zero and terminates on the destination high bit. It does not enforce these extractor checks or validate the cursor capacity here.
- The weapon atlas and cached tile extractor operate on prepared source ranges. In the native queue the effective address depends on live $7F:8000 entries and actor +$18. Their values at each invocation were not measured.
- The comparison before the dirty test also executes on clean frames. The purpose and later use of $1F9D are outside this review.
