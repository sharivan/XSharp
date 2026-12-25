# X1 — Camera lock rectangles and directional resource crossings

X1 USA 1.0, static LoROM review. Both type 2 passes walk sixteen records in ascending address order. A lock rewrites its selected words on every qualifying update before testing the rectangle for retirement. A splitter dispatches only on a change of side and tests marker retirement afterwards. The directory contains 165 region references to 163 distinct rectangle addresses, including a shared final target. The half-open player test and the lock lifetime test differ at equality. Preserve these distinctions and the order of writes in XSharp.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 2 event direct page | +$00 | 1 | Status byte. The normal pass requires a nonzero value. The restricted pass requires bit 7. | `80:D3B9`, `80:D3DA` |
| Type 2 event direct page | +$01 | 1 | Even phase offset. Zero selects initialization and 2 selects the resident routine. | `81:F69B`, `81:F6AA`, `83:FD80`, `83:FD97` |
| Type 2 event direct page | +$02 | 1 | Splitter side offset. Zero means the player is at or past the threshold and 2 means below it. Only the negative initial comparison explicitly writes this byte. | `83:FDA0`, `83:FDA2`, `83:FDB2`, `83:FDC5` |
| Type 2 event direct page | +$04 | 2 | Cached bank $86 rectangle pointer after lock initialization, overlapping the original marker. | `81:F6CA`, `81:F6CE`, `81:F723` |
| Type 2 event direct page | +$05 | 2 | Integer marker X in pixels for a splitter. IDs $15 to $17 select this offset via the axis table. | `83:FDDA`, `83:FDE1` |
| Type 2 event direct page | +$08 | 2 | Integer marker Y in pixels for a splitter. IDs $18 to $1A select this offset. | `83:FDDA`, `83:FDE1` |
| Type 2 event direct page | +$06 | 2 | Lock scratch upper boundary. Written first for X and then for Y if horizontal retirement did not trigger. | `81:F721`, `81:F733`, `81:F744`, `81:F754` |
| Type 2 event direct page | +$08 | 2 | Lock scratch lower boundary, replacing the former Y marker. Values are scroll minus 64 modulo 65536. | `81:F71B`, `81:F728`, `81:F73E`, `81:F749` |
| Type 2 event direct page | +$0A | 1 | Event selector. Zero is a lock and $15 through $1A use the shared splitter controller. | `80:D3BD`, `80:D3DE`, `83:FDD3` |
| Type 2 event direct page | +$0B | 1 | Lock region ordinal or packed splitter groups. High nibble is selected on 0 to 2, low nibble on 2 to 0. | `81:F6AE`, `83:FDE4`, `83:FE0E`, `83:FE23`, `83:FE38` |
| Low WRAM | $0000 | 2 | Temporary region ordinal multiplied by two, accessed by absolute addressing rather than the record direct page. | `81:F6B4`, `81:F6C3` |
| Low WRAM | $1F7A | 1 | Stage ordinal indexing the bank $86 word directory. The code masks off the upper byte of a word fetch. | `81:F6B7`, `81:F6BA` |
| Low WRAM | $0BAD | 2 | Integer player X coordinate in pixels. | `81:F6D0`, `83:FDDE` |
| Low WRAM | $0BB0 | 2 | Integer player Y coordinate in pixels. | `81:F6DD`, `83:FDDE` |
| Low WRAM | $1E4D | 2 | Horizontal scroll in pixels for the live area. | `81:F714` |
| Low WRAM | $1E50 | 2 | Vertical scroll in pixels for the live area. | `81:F737` |
| Low WRAM | $1E52 | 2 | Camera DP $1E48 + $0A. The lock writes 2 while the player is inside. At $80:E1D8 and $80:E201 the scroll code adds or subtracts this step when moving the effective left limit toward its target. | `81:F6ED` |
| Low WRAM | $1F08 | 1 | Selected object group from 0 through 15. | `83:FE12` |
| Low WRAM | $1F09 | 1 | Selected background tile group from 0 through 15. | `83:FE27` |
| Low WRAM | $1F0A | 1 | Selected palette group from 0 through 15. | `83:FE3C` |
| Bank $86 lock rectangle | +$00 | 2 | Exclusive right endpoint for the player. Lifetime retains equality against scroll X minus 64. | `81:F6D3`, `81:F725` |
| Bank $86 lock rectangle | +$02 | 2 | Inclusive left endpoint. A value at scroll X plus 320 is already outside the live area. | `81:F6D8`, `81:F730` |
| Bank $86 lock rectangle | +$04 | 2 | Exclusive bottom endpoint for the player, compared with both vertical lifetime boundaries. | `81:F6E0`, `81:F746` |
| Bank $86 lock rectangle | +$06 | 2 | Inclusive top endpoint for the player. A value at scroll Y plus 320 retires the lock. | `81:F6E5`, `81:F751` |
| Bank $86 lock rectangle | +$08 onward | 1 | One byte per selector, terminated by zero. Of 165 directory references, 124 use one action, 39 use two, one uses three and one uses four. These are static counts including repeated references. | `81:F6F2`, `81:F6F5`, `81:F70C` |
| Bank $86 lock action at $ECD0 + 4 * (selector - 1) | +$00 | 2 | Absolute destination address in the low WRAM mirror. The reviewed targets are $1E5E, $1E60, $1E68, $1E6E, $00C0 and $00C9. | `81:F701`, `81:F708` |
| Bank $86 lock action at $ECD0 + 4 * (selector - 1) | +$02 | 2 | Literal 16-bit value stored at the target. Unlisted camera edge words are left untouched by this loop. | `81:F705`, `81:F708` |
| Bank $86 axis table | $E4DC + (event ID - $15) | 1 | Six entries match player and event coordinate offsets, first three $05, last three $08. | `83:FDDA`, `83:FDDD`, `83:FDDE`, `83:FDE1` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F5B0` | `F6 F5` | `80` | `80:F5F6` | `80:D3C1` | Event $00 selects the lock veneer. The second pass reads this same directory at $80:D3E2. |
| `80:F5F7` | `9B F6 81` | encoded | `81:F69B` | `80:F5F6` | Enter the lock controller in bank $81. |
| `81:F6A4` | `A8 F6` | `81` | `81:F6A8` | `81:F69D` | Phase $00 resolves the region once and falls through to its test. |
| `81:F6A6` | `CC F6` | `81` | `81:F6CC` | `81:F69D` | Phase $02 reuses the cached region pointer. |
| `81:F6A1` | `12 F7` | `81` | `81:F712` | `81:F6A0` | Common lifetime check after the phase handler. |
| `86:E4E2` | `FC E4` | `86` | `86:E4FC` | `81:F6BF` | Stage $00 starts a list of four 16-bit pointers, ending at the next stage base $E504. |
| `86:E4FC` | `46 E6` | `86` | `86:E646` | `81:F6C7` | Stage $00 index 0 accepts X in [2496,2559) and Y in [256,400). Selector 1 writes $0100 to $1E6E. |
| `86:E4F8` | `22 E6` | `86` | `86:E622` | `81:F6BF` | Stage $0B list, 17 words up to $E644. |
| `86:E634` | `82 EC` | `86` | `86:EC82` | `81:F6C7` | Stage $0B index 9 has four writes for X in [1664,1712) and Y in [656,704). |
| `86:E4FA` | `44 E6` | `86` | `86:E644` | `81:F6BF` | Stage $0C starts at the last word before the first rectangle at $E646. |
| `86:E640` | `C6 EC` | `86` | `86:ECC6` | `81:F6C7` | Stage $0B index 15 uses the shared final rectangle, selector $1F. A rectangle address alone cannot identify a placement. |
| `86:E642` | `C6 EC` | `86` | `86:ECC6` | `81:F6C7` | Stage $0B index 16 uses the shared final rectangle, selector $1F. A rectangle address alone cannot identify a placement. |
| `86:E644` | `C6 EC` | `86` | `86:ECC6` | `81:F6C7` | Stage $0C index 0 uses the shared final rectangle, selector $1F. A rectangle address alone cannot identify a placement. |
| `81:F75E` | `87 83 82` | encoded | `82:8387` | `81:F75D` | Rearm and clear the record even when the preceding player test applied writes. |
| `80:F5DA` | `5F F6` | `80` | `80:F65F` | `80:D3C1` | Event $15 selects the object group veneer for a change across the X threshold. |
| `80:F660` | `7B FD 83` | encoded | `83:FD7B` | `80:F65F` | Enter the shared splitter for event $15. |
| `80:F5DC` | `64 F6` | `80` | `80:F664` | `80:D3C1` | Event $16 selects the background tile group veneer for a change across the X threshold. |
| `80:F665` | `7B FD 83` | encoded | `83:FD7B` | `80:F664` | Enter the shared splitter for event $16. |
| `80:F5DE` | `69 F6` | `80` | `80:F669` | `80:D3C1` | Event $17 selects the palette group veneer for a change across the X threshold. |
| `80:F66A` | `7B FD 83` | encoded | `83:FD7B` | `80:F669` | Enter the shared splitter for event $17. |
| `80:F5E0` | `6E F6` | `80` | `80:F66E` | `80:D3C1` | Event $18 selects the object group veneer for a change across the Y threshold. |
| `80:F66F` | `7B FD 83` | encoded | `83:FD7B` | `80:F66E` | Enter the shared splitter for event $18. |
| `80:F5E2` | `73 F6` | `80` | `80:F673` | `80:D3C1` | Event $19 selects the background tile group veneer for a change across the Y threshold. |
| `80:F674` | `7B FD 83` | encoded | `83:FD7B` | `80:F673` | Enter the shared splitter for event $19. |
| `80:F5E4` | `78 F6` | `80` | `80:F678` | `80:D3C1` | Event $1A selects the palette group veneer for a change across the Y threshold. |
| `80:F679` | `7B FD 83` | encoded | `83:FD7B` | `80:F678` | Enter the shared splitter for event $1A. |
| `83:FD91` | `95 FD` | `83` | `83:FD95` | `83:FD82` | Phase $00 seeds a transition latch. |
| `83:FD93` | `A2 FD` | `83` | `83:FDA2` | `83:FD82` | Phase $02 starts with the recorded side. |
| `83:FD86` | `6E 80 82` | encoded | `82:806E` | `83:FD85` | Test a point relative to scroll, with a shorter Y span than rectangle retirement. |
| `83:FD8C` | `87 83 82` | encoded | `82:8387` | `83:FD8B` | Clear the linked placement flag if the pointer is nonzero and release the event. |
| `83:FDA7` | `AB FD` | `83` | `83:FDAB` | `83:FDA4` | Side 0 watches for a move below the threshold. |
| `83:FDA9` | `C0 FD` | `83` | `83:FDC0` | `83:FDA4` | Side 2 watches for a move to or beyond the threshold. |
| `83:FD9A` | `D3 FD` | `83` | `83:FDD3` | `83:FD99` | Compare the marker for the initial observation. |
| `83:FDAC` | `D3 FD` | `83` | `83:FDD3` | `83:FDAB` | Compare the marker for the reverse transition. |
| `83:FDC1` | `D3 FD` | `83` | `83:FDD3` | `83:FDC0` | Compare the marker for the forward transition. |
| `83:FDED` | `05 FE` | `83` | `83:FE05` | `83:FDBC` | Event $15, high nibble of the object group pair. |
| `83:FDF9` | `0C FE` | `83` | `83:FE0C` | `83:FDCF` | Event $15, low nibble of the object group pair. |
| `83:FDF3` | `05 FE` | `83` | `83:FE05` | `83:FDBC` | Event $18, high nibble of the object group pair. |
| `83:FDFF` | `0C FE` | `83` | `83:FE0C` | `83:FDCF` | Event $18, low nibble of the object group pair. |
| `83:FE08` | `E4 FD` | `83` | `83:FDE4` | `83:FE07` | Convert the packed high nibble to a byte group number. |
| `83:FE16` | `87 B0 80` | encoded | `80:B087` | `83:FE15` | Run the object service for the newly written group. |
| `83:FDEF` | `1A FE` | `83` | `83:FE1A` | `83:FDBC` | Event $16, high nibble of the background tile group pair. |
| `83:FDFB` | `21 FE` | `83` | `83:FE21` | `83:FDCF` | Event $16, low nibble of the background tile group pair. |
| `83:FDF5` | `1A FE` | `83` | `83:FE1A` | `83:FDBC` | Event $19, high nibble of the background tile group pair. |
| `83:FE01` | `21 FE` | `83` | `83:FE21` | `83:FDCF` | Event $19, low nibble of the background tile group pair. |
| `83:FE1D` | `E4 FD` | `83` | `83:FDE4` | `83:FE1C` | Convert the packed high nibble to a byte group number. |
| `83:FE2B` | `2C B4 80` | encoded | `80:B42C` | `83:FE2A` | Run the background tile service for the newly written group. |
| `83:FDF1` | `2F FE` | `83` | `83:FE2F` | `83:FDBC` | Event $17, high nibble of the palette group pair. |
| `83:FDFD` | `36 FE` | `83` | `83:FE36` | `83:FDCF` | Event $17, low nibble of the palette group pair. |
| `83:FDF7` | `2F FE` | `83` | `83:FE2F` | `83:FDBC` | Event $1A, high nibble of the palette group pair. |
| `83:FE03` | `36 FE` | `83` | `83:FE36` | `83:FDCF` | Event $1A, low nibble of the palette group pair. |
| `83:FE32` | `E4 FD` | `83` | `83:FDE4` | `83:FE31` | Convert the packed high nibble to a byte group number. |
| `83:FE40` | `F3 B4 80` | encoded | `80:B4F3` | `83:FE3F` | Run the palette service for the newly written group. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:801B

Default data bank during startup.

```asm
; Source    M   X   Instruction       Interpretation
80:801B   8   8   LDA #$86          ; Reset path starts with 8-bit accumulator and indexes. Load the bank used for absolute table reads.
80:801D   8   8   PHA
80:801E   8   8   PLB               ; Install DB=$86. Low WRAM is mirrored here. Program-bank jump tables remain in the program bank.
```

### 80:D3B1

Ordinary pass over active type 2 events.

```asm
; Source    M   X   Instruction       Interpretation
80:D3B1   8   8   REP #$20          ; REP selects a word accumulator. Initial widths do not affect decoding before SEP sets both to 8 bits.
80:D3B3  16   8   LDA #$1D08
80:D3B6  16   8   TCD               ; Use the current event record as direct page. The first slot starts at $1D08.
80:D3B7  16   8   SEP #$30
80:D3B9   8   8   LDA $00
80:D3BB   8   8   BEQ $80:D3C4      ; Skip only status zero, including records released earlier.
80:D3BD   8   8   LDA $0A
80:D3BF   8   8   ASL A             ; Double the event selector in an 8-bit accumulator to index two-byte entries.
80:D3C0   8   8   TAX
80:D3C1   8   8   JSR ($F5B0,X)     ; Call the bank $80 veneer at the selected directory word.
80:D3C4   8   8   REP #$21          ; Clear carry and widen A before adding the stride to the current direct page. Handler return index width does not affect the step.
80:D3C6  16   8   TDC
80:D3C7  16   8   ADC #$0010
80:D3CA  16   8   CMP #$1E08
80:D3CD  16   8   BCC $80:D3B6      ; Continue while the next base is below $1E08. The last record starts at $1DF8.
80:D3CF  16   8   SEP #$30
80:D3D1   8   8   RTS
```

### 80:D3D2

Restricted pass over signed-active records.

```asm
; Source    M   X   Instruction       Interpretation
80:D3D2   8   8   REP #$20          ; REP selects a word accumulator. Initial widths do not affect decoding before SEP sets both to 8 bits.
80:D3D4  16   8   LDA #$1D08
80:D3D7  16   8   TCD               ; Use the current event record as direct page. The first slot starts at $1D08.
80:D3D8  16   8   SEP #$30
80:D3DA   8   8   LDA $00
80:D3DC   8   8   BPL $80:D3E5      ; Skip unless bit 7 of the status byte is set.
80:D3DE   8   8   LDA $0A
80:D3E0   8   8   ASL A             ; Double the event selector in an 8-bit accumulator to index two-byte entries.
80:D3E1   8   8   TAX
80:D3E2   8   8   JSR ($F5B0,X)     ; Call the bank $80 veneer at the selected directory word.
80:D3E5   8   8   REP #$21          ; Clear carry and widen A before adding the stride to the current direct page. Handler return index width does not affect the step.
80:D3E7  16   8   TDC
80:D3E8  16   8   ADC #$0010
80:D3EB  16   8   CMP #$1E08
80:D3EE  16   8   BCC $80:D3D7      ; Continue while the next base is below $1E08. The last record starts at $1DF8.
80:D3F0  16   8   SEP #$30
80:D3F2   8   8   RTS
```

### 80:F5F6

Event $00 veneer.

```asm
; Source    M   X   Instruction       Interpretation
80:F5F6   8   8   JSL $81F69B       ; Call the lock with the record still in the direct page. Retirement can leave 16-bit indexes at RTS.
80:F5FA   8   8   RTS
```

### 81:F69B

Apply a lock, then test its lifetime.

```asm
; Source    M   X   Instruction       Interpretation
81:F69B   8   8   LDX $01           ; Phase is already an even byte offset.
81:F69D   8   8   JSR ($F6A4,X)     ; Choose initialization or the resident rectangle test. Both return with M and X set for byte operands.
81:F6A0   8   8   JSR $F712         ; Run the lifetime check even when the player missed the rectangle.
81:F6A3   8   8   RTL               ; Width shown for a retained record. A release can return with 16-bit indexes.
```

### 81:F6A8

Resolve the stage and region pointer on the first update.

```asm
; Source    M   X   Instruction       Interpretation
81:F6A8   8   8   LDA #$02
81:F6AA   8   8   STA $01           ; Advance the byte phase to 2 before reading the parameter.
81:F6AC   8   8   REP #$30
81:F6AE  16  16   LDA $0B
81:F6B0  16  16   AND #$00FF        ; Discard the adjacent byte of the placement link and retain the unsigned region index.
81:F6B3  16  16   ASL A
81:F6B4  16  16   STA $0000         ; Save twice the region index at absolute $0000, outside the event direct page.
81:F6B7  16  16   LDA $1F7A         ; Take only the low byte of the stage word and double it.
81:F6BA  16  16   AND #$00FF
81:F6BD  16  16   ASL A
81:F6BE  16  16   TAX
81:F6BF  16  16   LDA $E4E2,X       ; Fetch the stage list base from bank $86.
81:F6C2  16  16   CLC
81:F6C3  16  16   ADC $0000         ; Add the saved two-byte entry offset, with carry cleared.
81:F6C6  16  16   TAX
81:F6C7  16  16   LDA $0000,X       ; Read a second 16-bit pointer in DB. The pointed rectangle has a variable-length selector tail.
81:F6CA  16  16   STA $04           ; Cache the result over the old marker bytes. Continue directly into the player test with both widths 16.
```

### 81:F6CC

Apply unsigned, half-open coordinate tests.

```asm
; Source    M   X   Instruction       Interpretation
81:F6CC   8   8   REP #$30          ; Phase 2 enters in byte mode. Fallthrough from initialization is already wide. REP selects 16-bit A and indexes for either path.
81:F6CE  16  16   LDX $04           ; Recover the pointer from this record.
81:F6D0  16  16   LDA $0BAD
81:F6D3  16  16   CMP $0000,X
81:F6D6  16  16   BCS $81:F70F      ; Skip writes if player X is at or beyond the right endpoint.
81:F6D8  16  16   CMP $0002,X
81:F6DB  16  16   BCC $81:F70F      ; Skip writes if X is below the left endpoint.
81:F6DD  16  16   LDA $0BB0
81:F6E0  16  16   CMP $0004,X
81:F6E3  16  16   BCS $81:F70F      ; Skip writes if Y is at or beyond the bottom endpoint.
81:F6E5  16  16   CMP $0006,X
81:F6E8  16  16   BCC $81:F70F      ; Skip writes if Y is above the top endpoint.
81:F6EA  16  16   LDA #$0002
81:F6ED  16  16   STA $1E52         ; Set the 16-bit camera limit convergence step to two pixels per update on every qualifying pass.
```

### 81:F6F0

Run each one-based selector in order.

```asm
; Source    M   X   Instruction       Interpretation
81:F6F0  16  16   SEP #$20
81:F6F2   8  16   LDA $0008,X       ; Start at rectangle +8. Read one byte per iteration.
81:F6F5   8  16   BEQ $81:F70F      ; Zero terminates the write list.
81:F6F7   8  16   REP #$20
81:F6F9  16  16   AND #$00FF        ; Discard the stale high byte, subtract one and multiply by four for a pair of words.
81:F6FC  16  16   DEC A
81:F6FD  16  16   ASL A
81:F6FE  16  16   ASL A
81:F6FF  16  16   TAY
81:F700  16  16   PHX               ; Save the current rectangle cursor before reusing X as a destination address.
81:F701  16  16   LDA $ECD0,Y       ; Fetch the destination word in DB. The 165 references cover selectors 1 through 70.
81:F704  16  16   TAX
81:F705  16  16   LDA $ECD2,Y       ; Read the paired value. Rectangle $EC82 selects $3E,$3F,$2E,$0A in that order.
81:F708  16  16   STA $0000,X       ; Write both bytes. For $EC82 the writes are $1517 to $00C0, $7F02 to $00C9, $0600 to $1E5E and $0300 to $1E6E.
81:F70B  16  16   PLX
81:F70C  16  16   INX
81:F70D  16  16   BRA $81:F6F0      ; Resume with the saved cursor advanced by one byte, independent of selector value.
```

### 81:F70F

Return from the rectangle test.

```asm
; Source    M   X   Instruction       Interpretation
81:F70F   8  16   SEP #$30          ; A terminator reaches SEP with byte A. A failed coordinate test arrives with word A. Both leave with byte registers.
81:F711   8   8   RTS
```

### 81:F712

Keep or retire the rectangle using the current scroll.

```asm
; Source    M   X   Instruction       Interpretation
81:F712   8   8   REP #$30
81:F714  16  16   LDA $1E4D         ; Use the current horizontal scroll, independent of the player test.
81:F717  16  16   SEC
81:F718  16  16   SBC #$0040
81:F71B  16  16   STA $08           ; Write scroll X minus 64 to local +8.
81:F71D  16  16   CLC
81:F71E  16  16   ADC #$0180
81:F721  16  16   STA $06           ; Add 384 to the low edge. Store scroll X plus 320 at +6.
81:F723  16  16   LDX $04
81:F725  16  16   LDA $0000,X
81:F728  16  16   CMP $08
81:F72A  16  16   BMI $81:F75B      ; Retire if right minus low has its sign bit set. Equality survives even though the player test excludes the right endpoint.
81:F72C  16  16   CMP $06
81:F72E  16  16   BMI $81:F737      ; If right is below high, proceed to the vertical test.
81:F730  16  16   LDA $0002,X
81:F733  16  16   CMP $06
81:F735  16  16   BPL $81:F75B      ; Otherwise retire if left is at or beyond high. These branches use bit 15 of the difference, assuming ordinary stage coordinate distances.
81:F737  16  16   LDA $1E50
81:F73A  16  16   SEC
81:F73B  16  16   SBC #$0040
81:F73E  16  16   STA $08           ; Reuse +8 for scroll Y minus 64.
81:F740  16  16   CLC
81:F741  16  16   ADC #$0180
81:F744  16  16   STA $06           ; Reuse +6 for scroll Y plus 320, the same span as X.
81:F746  16  16   LDA $0004,X
81:F749  16  16   CMP $08
81:F74B  16  16   BMI $81:F75B      ; Retire if bottom is below low.
81:F74D  16  16   CMP $06
81:F74F  16  16   BMI $81:F758      ; Keep if bottom is below high after passing the low edge.
81:F751  16  16   LDA $0006,X
81:F754  16  16   CMP $06
81:F756  16  16   BPL $81:F75B      ; Otherwise retire if top is at or beyond high.
81:F758  16  16   SEP #$30          ; Retain the record and return with both widths 8.
81:F75A   8   8   RTS
```

### 81:F75B

Rearm an out-of-range lock.

```asm
; Source    M   X   Instruction       Interpretation
81:F75B  16  16   SEP #$30
81:F75D   8   8   JSL $828387       ; Release the slot and rearm its linked placement. The helper returns with A8 and 16-bit indexes.
```

### 81:F761

Return after lock retirement.

```asm
; Source    M   X   Instruction       Interpretation
81:F761   8  16   RTS               ; Return to the controller wrapper with the slot cleared.
```

### 80:F65F

Event $15 veneer.

```asm
; Source    M   X   Instruction       Interpretation
80:F65F   8   8   JSL $83FD7B       ; Call the shared splitter with X as the object group comparison axis.
80:F663   8   8   RTS
```

### 80:F664

Event $16 veneer.

```asm
; Source    M   X   Instruction       Interpretation
80:F664   8   8   JSL $83FD7B       ; Call the shared splitter with X as the background tile group comparison axis.
80:F668   8   8   RTS
```

### 80:F669

Event $17 veneer.

```asm
; Source    M   X   Instruction       Interpretation
80:F669   8   8   JSL $83FD7B       ; Call the shared splitter with X as the palette group comparison axis.
80:F66D   8   8   RTS
```

### 80:F66E

Event $18 veneer.

```asm
; Source    M   X   Instruction       Interpretation
80:F66E   8   8   JSL $83FD7B       ; Call the shared splitter with Y as the object group comparison axis.
80:F672   8   8   RTS
```

### 80:F673

Event $19 veneer.

```asm
; Source    M   X   Instruction       Interpretation
80:F673   8   8   JSL $83FD7B       ; Call the shared splitter with Y as the background tile group comparison axis.
80:F677   8   8   RTS
```

### 80:F678

Event $1A veneer.

```asm
; Source    M   X   Instruction       Interpretation
80:F678   8   8   JSL $83FD7B       ; Call the shared splitter with Y as the palette group comparison axis.
80:F67C   8   8   RTS
```

### 83:FD7B

Read the splitter phase with byte indexes and word A.

```asm
; Source    M   X   Instruction       Interpretation
83:FD7B   8   8   PHP               ; Preserve the caller flags.
83:FD7C   8   8   REP #$20
83:FD7E  16   8   SEP #$10
83:FD80  16   8   LDX $01           ; Read an even phase offset after REP widens A and SEP narrows the indexes.
83:FD82  16   8   JSR ($FD91,X)     ; Sample and potentially dispatch the side change before any lifetime decision.
```

### 83:FD85

Check the marker after observing the player.

```asm
; Source    M   X   Instruction       Interpretation
83:FD85  16   8   JSL $82806E       ; No crossing returns here with word A. Resource actions can return with byte A. The helper widens A and returns with byte A, carry set if outside.
```

### 83:FD89

Rearm markers outside the live area.

```asm
; Source    M   X   Instruction       Interpretation
83:FD89   8   8   BCC $83:FD8F      ; Carry clear retains a marker in [scroll X - 64, scroll X + 320) and [scroll Y - 64, scroll Y + 288).
83:FD8B   8   8   JSL $828387       ; Rearm after the crossing action, even on the last live update.
```

### 83:FD8F

Restore dispatcher flags.

```asm
; Source    M   X   Instruction       Interpretation
83:FD8F   8   8   PLP               ; An outside marker reaches PLP with 16-bit indexes. Either path restores the saved flags.
```

### 83:FD90

Return to the selected veneer.

```asm
; Source    M   X   Instruction       Interpretation
83:FD90   8   8   RTL               ; The veneer supplied 8-bit A and indexes before PHP.
```

### 83:FD95

Prime the side latch on the first dispatch.

```asm
; Source    M   X   Instruction       Interpretation
83:FD95  16   8   LDX #$02
83:FD97  16   8   STX $01           ; Set the resident phase to 2.
83:FD99  16   8   JSR $FDD3         ; Compare the integer player coordinate with the marker.
83:FD9C  16   8   BPL $83:FDA2      ; A nonnegative difference leaves the existing latch untouched. A fresh zeroed latch already selects side 0.
83:FD9E  16   8   LDX #$02
83:FDA0  16   8   STX $02           ; A negative difference explicitly seeds side 2. The same update continues into a second observation.
```

### 83:FDA2

Choose the transition test from the previous side.

```asm
; Source    M   X   Instruction       Interpretation
83:FDA2  16   8   LDX $02           ; Latch values 0 and 2 are byte offsets.
83:FDA4  16   8   JMP ($FDA7,X)     ; Jump within bank $83. The selected routine returns directly to the phase dispatcher.
```

### 83:FDAB

Latch the reverse transition before using the high nibble.

```asm
; Source    M   X   Instruction       Interpretation
83:FDAB  16   8   JSR $FDD3         ; Compare again, including on the first update.
83:FDAE  16   8   BPL $83:FDBF      ; A nonnegative difference retains side 0 without an action.
83:FDB0  16   8   LDX #$02
83:FDB2  16   8   STX $02           ; Set side 2 before the callback.
83:FDB4  16   8   LDA $0A
83:FDB6  16   8   SEC
83:FDB7  16   8   SBC #$0015
83:FDBA  16   8   ASL A
83:FDBB  16   8   TAX               ; X takes the low byte of twice (selector minus $15). The parameter byte read together with the selector drops out.
83:FDBC  16   8   JSR ($FDED,X)     ; Use the reverse table. The callback narrows A before extracting the high nibble.
```

### 83:FDBF

Return from the side 0 test.

```asm
; Source    M   X   Instruction       Interpretation
83:FDBF  16   8   RTS               ; Word A on the unchanged path. RTS has no width-dependent operand after the callback.
```

### 83:FDC0

Latch the forward transition before using the low nibble.

```asm
; Source    M   X   Instruction       Interpretation
83:FDC0  16   8   JSR $FDD3         ; Recompute the player-to-marker comparison.
83:FDC3  16   8   BMI $83:FDD2      ; Remain on side 2 for a negative difference. Equality takes the forward path.
83:FDC5  16   8   STZ $02           ; Clear the latch to side 0 before the callback.
83:FDC7  16   8   LDA $0A
83:FDC9  16   8   SEC
83:FDCA  16   8   SBC #$0015
83:FDCD  16   8   ASL A
83:FDCE  16   8   TAX
83:FDCF  16   8   JSR ($FDF9,X)     ; Index the forward table by twice the selector offset. The callback extracts the low nibble.
```

### 83:FDD2

Return from the side 2 test.

```asm
; Source    M   X   Instruction       Interpretation
83:FDD2  16   8   RTS               ; As on the reverse path, no width-dependent operand follows an action before RTS.
```

### 83:FDD3

Compare the matching player and marker words.

```asm
; Source    M   X   Instruction       Interpretation
83:FDD3  16   8   LDA $0A           ; The word includes the parameter above the selector.
83:FDD5  16   8   SEC
83:FDD6  16   8   SBC #$0015
83:FDD9  16   8   TAX               ; Byte X retains just selector minus $15, in 0 through 5 for the six reviewed IDs.
83:FDDA  16   8   LDA $E4DC,X       ; The bank $86 table contains byte offsets 5,5,5,8,8,8. A word is fetched but byte X discards its high byte.
83:FDDD  16   8   TAX
83:FDDE  16   8   LDA $0BA8,X       ; Read player X at $0BAD or Y at $0BB0.
83:FDE1  16   8   CMP $00,X         ; Compare with direct page +5 or +8. The caller branches on the sign bit of the 16-bit difference, with equality on side 0.
83:FDE3  16   8   RTS
```

### 83:FDE4

Extract the reverse resource group.

```asm
; Source    M   X   Instruction       Interpretation
83:FDE4   8   8   LDA $0B
83:FDE6   8   8   AND #$F0          ; Keep bits 7 through 4 and shift them down four places.
83:FDE8   8   8   LSR A
83:FDE9   8   8   LSR A
83:FDEA   8   8   LSR A
83:FDEB   8   8   LSR A
83:FDEC   8   8   RTS
```

### 83:FE05

Reverse object action.

```asm
; Source    M   X   Instruction       Interpretation
83:FE05  16   8   SEP #$30
83:FE07   8   8   JSR $FDE4         ; Extract the high nibble after switching to byte registers.
83:FE0A   8   8   BRA $83:FE12      ; Join the forward path at the same group store.
```

### 83:FE0C

Forward object action and common write.

```asm
; Source    M   X   Instruction       Interpretation
83:FE0C  16   8   SEP #$30
83:FE0E   8   8   LDA $0B
83:FE10   8   8   AND #$0F          ; Extract bits 3 through 0.
83:FE12   8   8   STA $1F08         ; Store the selected object group for either direction.
83:FE15   8   8   JSL $80B087       ; Request the update even if the previous group number was identical.
```

### 83:FE19

Return from the object action.

```asm
; Source    M   X   Instruction       Interpretation
83:FE19   8   8   RTS               ; Return to the side handler. No immediate operand depends on the service return mode.
```

### 83:FE1A

Reverse background tile action.

```asm
; Source    M   X   Instruction       Interpretation
83:FE1A  16   8   SEP #$30
83:FE1C   8   8   JSR $FDE4         ; Extract the high nibble after switching to byte registers.
83:FE1F   8   8   BRA $83:FE27      ; Join the forward path at the same group store.
```

### 83:FE21

Forward background tile action and common write.

```asm
; Source    M   X   Instruction       Interpretation
83:FE21  16   8   SEP #$30
83:FE23   8   8   LDA $0B
83:FE25   8   8   AND #$0F          ; Extract bits 3 through 0.
83:FE27   8   8   STA $1F09         ; Store the selected background tile group for either direction.
83:FE2A   8   8   JSL $80B42C       ; Request the update even if the previous group number was identical.
```

### 83:FE2E

Return from the background tile action.

```asm
; Source    M   X   Instruction       Interpretation
83:FE2E   8   8   RTS               ; Return to the side handler. No immediate operand depends on the service return mode.
```

### 83:FE2F

Reverse palette action.

```asm
; Source    M   X   Instruction       Interpretation
83:FE2F  16   8   SEP #$30
83:FE31   8   8   JSR $FDE4         ; Extract the high nibble after switching to byte registers.
83:FE34   8   8   BRA $83:FE3C      ; Join the forward path at the same group store.
```

### 83:FE36

Forward palette action and common write.

```asm
; Source    M   X   Instruction       Interpretation
83:FE36  16   8   SEP #$30
83:FE38   8   8   LDA $0B
83:FE3A   8   8   AND #$0F          ; Extract bits 3 through 0.
83:FE3C   8   8   STA $1F0A         ; Store the selected palette group for either direction.
83:FE3F   8   8   JSL $80B4F3       ; Request the update even if the previous group number was identical.
```

### 83:FE43

Return from the palette action.

```asm
; Source    M   X   Instruction       Interpretation
83:FE43   8   8   RTS               ; Return to the side handler. No immediate operand depends on the service return mode.
```

## Sources

- `docs/levels/native-spatial-triggers-source.json`
- `docs/levels/native-spatial-triggers.md`
- `docs/levels/native-event-handlers-source.json`
- `MegaEDXCore/MegaEDX/MMXCore.cs`
- `XSharp.Tests/StreamedSplitterTests.cs`

## Open questions

- Static evidence from SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. No emulator run, dynamic state capture or full replay comparison. Rev 1 addresses and replay observations are excluded.
- Absolute data operands assume DB=$86 as established at reset. The complete paths preserving DB and the initial width flags through every caller were not traced. Width-independent joins show one feasible incoming mode.
- The stage-directory bounds follow contiguous pointers and the start of rectangle data. Actual event placements, malformed inputs, downstream resource transfers, camera smoothing and rendering are outside this review.
