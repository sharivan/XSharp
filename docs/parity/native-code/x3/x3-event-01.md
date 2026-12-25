# X3 — Camera window table and channel alignment

X3 USA SHA-1 b226f7ec59283b05c1e276e2f433893f45027cac. Type 2 ID $01 uses the $80:F6D1 directory word and $80:F71A veneer. The 16-slot dispatcher sets byte A and indices at $00:DB63 or $00:DB84. First entry either claims $1F3F or retires through $02:D917. Subsequent passes depend on primary scroll, without a local position or subtype test. For normal stage coordinates, X at or below $0800 or at or above $0B60 produces ($FF,0). Between $0801 and $08FF the pair is ($0900 minus X,$FF). From $0900 through $0B5F it is (0,min(255,$0B60 minus X)). The vertical selector is ($0160 minus Y) modulo 256. The guarded NMI copy at ROM $08:831D through $08:8326 sends 80 bytes from $0952 to $0902 when the channel mask is nonzero. This explains why the control words reference $090E and $0910 while their payloads are written at $095E and $0960. The six-byte producer and seven-byte channel reader require separate alignment analysis. An independent static parse of the 15 event streams at $3C:CE4B matched all 673 type 2 rows in the fourteen X3 packages and the extra stage 14 stream in 11.xlevel, including row order, ID, subtype, coordinates, match and flags. None selected $01.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 2 slot, D=$1D18 + $10 times slot index | +$00 | 1 | Activity byte. $FF passes the ordinary nonzero test at $00:DB67 and the negative-only test at $00:DB88. | `01:FE78` |
| Type 2 slot, D=$1D18 + $10 times slot index | +$01 | 1 | Zero requests a first-time claim. Nonzero bypasses the global test. The initial increment also precedes rejection. | `01:FE64`, `01:FE68` |
| Type 2 slot, D=$1D18 + $10 times slot index | +$0C | 2 | Optional WRAM marker address used indirectly on rejection. The callee at $02:D91B skips the marker clear when this word is zero. | `01:FE6F` |
| Low WRAM | $1F3F | 1 | Shared gate. A zero value is changed to one. The handler has no release path for an accepted slot. | `01:FE6A`, `01:FE73` |
| Low WRAM | $1E5D | 2 | Primary scroll X in integer pixels. Edges use thresholds $0900 and $0B60. | `01:FE7C`, `01:FEA1` |
| Low WRAM | $1E60 | 2 | Primary scroll Y in integer pixels. The low byte of $0160 minus Y selects the control pattern. | `01:FECF` |
| Low WRAM | $0000 | 1 | First output edge, stored in absolute scratch independently of the actor direct page. The word clear at $01:FE9A also changes $0001. | `01:FE90`, `01:FE9A`, `01:FEBF`, `01:FF44` |
| Low WRAM | $0002 | 1 | Second output edge. The outside pair is $FF and $00. | `01:FE95`, `01:FEAF`, `01:FEB6`, `01:FEC2`, `01:FF4A` |
| Low WRAM | $0952 | 9 | Three records of one control byte and one little-endian address word. Controls at $0952, $0955 and $0958 may be zero. If interpreted as indirect HDMA, zero ends the table and bit 7 has separate semantics from the line count. | `01:FEE9`, `01:FEDB`, `01:FEE4`, `01:FEF4`, `01:FEF7`, `01:FEFD`, `01:FF33`, `01:FF39`, `01:FF3C` |
| Low WRAM | $095B | 1 | Extra terminator cleared only on the paths writing three control bytes without an explicit zero at $0958. | `01:FEEC`, `01:FF1D`, `01:FF2B` |
| Low WRAM | $095E | 2 | Zero pair, copied to $090E when the NMI block move runs. | `01:FF3F` |
| Low WRAM | $0960 | 2 | Horizontal pair, copied to $0910 and $0911 on the same path. | `01:FF47`, `01:FF4D` |
| Low WRAM | $08D0 | 1 | Producer cursor in bytes. Adds six per successful pass without a local bounds check. | `01:FF50`, `01:FF73` |
| Low WRAM | $08D1 + cursor | 6 | Six consecutive output bytes encoding the candidate transfer mode, port, table address, table bank and indirect bank. No leading enable byte is supplied. | `01:FF55`, `01:FF5A`, `01:FF5F`, `01:FF64`, `01:FF69`, `01:FF6C` |
| Low WRAM | $08D1 + 7 * index | 7 | Consumer record for channel 7 minus index, index 0 through 6. The first byte gates the six-byte payload, whose first byte is at $08D2 + 7 * index. | `08:815E`, `08:8166`, `08:8184`, `08:818F` |
| NMI direct page $0000 | +$C4 | 1 | Channel mask. Each active record sets its corresponding bit from 7 down to 1. Bit 0 is cleared. | `08:8158`, `08:818B`, `08:819A` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F71B` | `64 FE 01` | encoded | `01:FE64` | `80:F71A` | Far entry for X3 type 2 ID $01 at byte offset two in the $80:F6CF directory. |
| `01:FE70` | `17 D9 02` | encoded | `02:D917` | `01:FE6F` | Long tail jump to the rearm and release routine when the shared byte is occupied. |
| `01:FEC6` | `C9 FE` | `01` | `01:FEC9` | `01:FEC5` | Program-bank local call to build the control records and append six bytes. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:F71A

Type 2 selector $01 veneer.

```asm
; Source    M   X   Instruction       Interpretation
80:F71A   8   8   JSL $01FE64       ; Directory word $80:F6D1 points here. Both dispatch loops use SEP #$30 before doubling the slot ID. The slot base remains in D.
80:F71E   8   8   RTS               ; The long handler returns to this local RTS, including the rejection path through $02:D917.
```

### 01:FE64

Claim the global byte only on first entry.

```asm
; Source    M   X   Instruction       Interpretation
01:FE64   8   8   LDA $01           ; Read the phase byte from the current $10-byte type 2 slot.
01:FE66   8   8   BNE $01:FE7A      ; Every nonzero phase skips the ownership test, even if the global byte has since changed.
01:FE68   8   8   INC $01           ; Advance the zero phase before checking the shared byte.
01:FE6A   8   8   LDA $1F3F         ; Read $1F3F without masking.
01:FE6D   8   8   BEQ $01:FE73      ; Zero permits this slot to proceed.
01:FE6F   8   8   JML $02D917       ; Tail-call the common rearm and release routine. A nonzero +$0C word selects a WRAM marker to clear. The routine clears slot words +$00, +$02 and +$0E and returns by RTL.
```

### 01:FE73

Initialize the accepted slot and calculate the left edge.

```asm
; Source    M   X   Instruction       Interpretation
01:FE73   8   8   INC $1F3F         ; Increment the shared byte from zero to one. No matching decrement occurs here.
01:FE76   8   8   LDA #$FF
01:FE78   8   8   STA $00           ; Set activity to $FF. The slot now passes both the nonzero and the negative-only dispatch tests.
01:FE7A   8   8   REP #$20          ; Use word A for the camera difference. X remains a byte.
01:FE7C  16   8   LDA $1E5D         ; Read primary integer scroll X, independent of the slot position and subtype.
01:FE7F  16   8   SEC
01:FE80  16   8   SBC #$0900        ; Subtract 2304 pixels.
01:FE83  16   8   BPL $01:FE9A      ; A nonnegative result selects the right-edge calculation.
01:FE85  16   8   EOR #$FFFF
01:FE88  16   8   INC A             ; Complement and increment to get the distance before X=$0900.
01:FE89  16   8   CMP #$0100
01:FE8C  16   8   BPL $01:FEBB      ; For ordinary stage coordinates, distances of 256 or more select the outside pair.
01:FE8E  16   8   SEP #$20          ; Store individual edge bytes.
01:FE90   8   8   STA $0000         ; Use the remaining positive distance as the first edge.
01:FE93   8   8   LDA #$FF
01:FE95   8   8   STA $0002         ; Set the other edge to $FF.
01:FE98   8   8   BRA $01:FEB9      ; Join the output path with byte A.
```

### 01:FE9A

Calculate the remaining right-edge distance.

```asm
; Source    M   X   Instruction       Interpretation
01:FE9A  16   8   STZ $0000         ; Word clear sets the first edge to zero and also clears $0001.
01:FE9D  16   8   LDA #$0B60
01:FEA0  16   8   SEC
01:FEA1  16   8   SBC $1E5D         ; Calculate $0B60 minus scroll X.
01:FEA4  16   8   BMI $01:FEBB      ; A negative difference selects the outside pair.
01:FEA6  16   8   BEQ $01:FEBB      ; The right endpoint itself is also outside.
01:FEA8  16   8   CMP #$0100        ; Compare the positive distance with 256 in word mode.
01:FEAB  16   8   SEP #$20          ; Switch to byte stores without changing the comparison sign.
01:FEAD   8   8   BPL $01:FEB4      ; Distances of at least 256 use $FF.
01:FEAF   8   8   STA $0002         ; Otherwise store the distance itself.
01:FEB2   8   8   BRA $01:FEB9      ; Join the common emitter.
```

### 01:FEB4

Saturate the second edge and join.

```asm
; Source    M   X   Instruction       Interpretation
01:FEB4   8   8   LDA #$FF
01:FEB6   8   8   STA $0002         ; Set the second edge to 255.
01:FEB9   8   8   BRA $01:FEC5      ; The other inside-range paths branch directly to this instruction.
```

### 01:FEBB

Produce the outside pair.

```asm
; Source    M   X   Instruction       Interpretation
01:FEBB  16   8   SEP #$20          ; Both incoming branches have word A.
01:FEBD   8   8   LDA #$FF
01:FEBF   8   8   STA $0000         ; First edge = $FF.
01:FEC2   8   8   STZ $0002         ; Second edge = 0. The slot continues updating even when outside.
```

### 01:FEC5

Emit the table on every successful pass.

```asm
; Source    M   X   Instruction       Interpretation
01:FEC5   8   8   JSR $FEC9         ; The helper receives both edges through absolute scratch in low WRAM.
01:FEC8   8   8   RTL               ; Return with M8 and X8. There is no position-based retirement.
```

### 01:FEC9

Vertical selector with the high bit set.

```asm
; Source    M   X   Instruction       Interpretation
01:FEC9   8   8   REP #$20          ; Temporarily widen A for the vertical difference.
01:FECB  16   8   LDA #$0160
01:FECE  16   8   SEC
01:FECF  16   8   SBC $1E60         ; Subtract primary scroll Y from $0160.
01:FED2  16   8   SEP #$20          ; Only the low byte n of the difference participates below. The result repeats every 256 pixels.
01:FED4   8   8   CMP #$80
01:FED6   8   8   BCC $01:FF02      ; For n below $80 use the alternate table layout.
01:FED8   8   8   SEC
01:FED9   8   8   SBC #$80
01:FEDB   8   8   STA $0955         ; Second control byte = n minus 128.
01:FEDE   8   8   LDA #$60
01:FEE0   8   8   SEC
01:FEE1   8   8   SBC $0955
01:FEE4   8   8   STA $0958         ; Third control byte = $60 minus the second, modulo 256.
01:FEE7   8   8   LDA #$7F
01:FEE9   8   8   STA $0952         ; First control byte = $7F.
01:FEEC   8   8   STZ $095B         ; Clear the byte after three control and address records.
01:FEEF   8   8   REP #$20          ; Write the indirect addresses as words.
01:FEF1  16   8   LDA #$090E
01:FEF4  16   8   STA $0953         ; The first address selects the zero word in the copied buffer.
01:FEF7  16   8   STA $0956         ; The second address also selects $090E.
01:FEFA  16   8   LDA #$0910
01:FEFD  16   8   STA $0959         ; The third record selects the edge pair at $0910.
01:FF00  16   8   BRA $01:FF3F      ; Skip the low-selector layout and join the common word clear.
```

### 01:FF02

Vertical selector below $80.

```asm
; Source    M   X   Instruction       Interpretation
01:FF02   8   8   DEC A             ; Subtract one as a byte. A zero selector becomes $FF.
01:FF03   8   8   STA $0952         ; First control byte a = (n minus 1) modulo 256.
01:FF06   8   8   CLC
01:FF07   8   8   ADC #$7F          ; Test a plus 127 in byte arithmetic.
01:FF09   8   8   BCS $01:FF22      ; The n=0 wrap case takes the short layout on carry.
01:FF0B   8   8   CMP #$E0
01:FF0D   8   8   BCS $01:FF22      ; A sum of 224 or more also takes the short layout.
01:FF0F   8   8   LDA #$7F
01:FF11   8   8   STA $0955         ; For n from 1 through 97, second control = 127.
01:FF14   8   8   LDA #$60
01:FF16   8   8   SEC
01:FF17   8   8   SBC $0952
01:FF1A   8   8   STA $0958         ; Third control = 96 minus a.
01:FF1D   8   8   STZ $095B         ; Terminate after the third record.
01:FF20   8   8   BRA $01:FF2E      ; Write the shared low-selector address pattern.
```

### 01:FF22

Short vertical layout.

```asm
; Source    M   X   Instruction       Interpretation
01:FF22   8   8   LDA #$E0
01:FF24   8   8   SEC
01:FF25   8   8   SBC $0952         ; Subtract the first control byte from 224.
01:FF28   8   8   STA $0955         ; Store the low byte, including $E1 when n=0.
01:FF2B   8   8   STZ $0958         ; A zero third control terminates here. This path leaves $095B unchanged.
```

### 01:FF2E

Addresses for both low-selector branches.

```asm
; Source    M   X   Instruction       Interpretation
01:FF2E   8   8   REP #$20          ; Write three little-endian words.
01:FF30  16   8   LDA #$090E
01:FF33  16   8   STA $0953         ; The first record selects the copied zero pair.
01:FF36  16   8   LDA #$0910
01:FF39  16   8   STA $0956         ; The second selects the copied edge pair.
01:FF3C  16   8   STA $0959         ; The third also selects the edge pair, even when its control is zero.
```

### 01:FF3F

Store both pairs and advance the six-byte cursor.

```asm
; Source    M   X   Instruction       Interpretation
01:FF3F  16   8   STZ $095E         ; Clear the word that becomes $090E on the conditional NMI copy from $0952 to $0902.
01:FF42  16   8   SEP #$20          ; Return to byte operations.
01:FF44   8   8   LDA $0000
01:FF47   8   8   STA $0960         ; First edge becomes $0910 after that copy.
01:FF4A   8   8   LDA $0002
01:FF4D   8   8   STA $0961         ; Second edge becomes $0911.
01:FF50   8   8   LDX $08D0         ; Read a byte offset from $08D0. There is no local admission, alignment or capacity test.
01:FF53   8   8   LDA #$41
01:FF55   8   8   STA $08D1,X       ; At cursor-relative byte zero write $41, consistent with indirect two-register HDMA if aligned as a payload.
01:FF58   8   8   LDA #$26
01:FF5A   8   8   STA $08D2,X       ; Byte one = $26, the low port number for the first horizontal window edge if interpreted as BBAD.
01:FF5D   8   8   LDA #$02
01:FF5F   8   8   STA $08D3,X       ; Byte two = $02, the low byte of the copied table address.
01:FF62   8   8   LDA #$09
01:FF64   8   8   STA $08D4,X       ; Byte three = $09.
01:FF67   8   8   LDA #$00
01:FF69   8   8   STA $08D5,X       ; Byte four = zero.
01:FF6C   8   8   STA $08D6,X       ; Byte five = zero. There is no separate enable-byte write.
01:FF6F   8   8   TXA
01:FF70   8   8   CLC
01:FF71   8   8   ADC #$06          ; The producer advances six bytes. The channel consumer below advances seven.
01:FF73   8   8   STA $08D0         ; Save the new cursor modulo 256.
01:FF76   8   8   RTS               ; Return to $01:FEC8.
```

### 08:8156

Compare against the NMI channel reader, source at $08:8156.

Executed from `7E:2156` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8156  7E:2156   8   8   SEP #$30          ; This ROM fragment executes at $7E:2156 after relocation. SEP sets both widths for the channel loop.
08:8158  7E:2158   8   8   STZ $C4           ; Clear the enable mask built at direct-page $C4.
08:815A  7E:215A   8   8   LDX #$00          ; Start at entry zero.
08:815C  7E:215C   8   8   LDY #$70          ; First destination is channel 7 at $4370.
08:815E  7E:215E   8   8   LDA $08D1,X       ; Read the enable byte at the start of a seven-byte record.
08:8161  7E:2161   8   8   BNE $08:8166      ; Only a nonzero enable byte causes the six following bytes to be applied.
08:8163  7E:2163   8   8   CLC
08:8164  7E:2164   8   8   BRA $08:818B      ; A disabled entry contributes a clear carry to the mask.
```

### 08:8166

Apply six payload bytes per enabled channel.

Executed from `7E:2166` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8166  7E:2166   8   8   LDA $08D2,X       ; DMAP comes from $08D2 plus the channel record offset, one byte after the enable test.
08:8169  7E:2169   8   8   STA $4300,Y       ; Write the transfer mode.
08:816C  7E:216C   8   8   LDA $08D3,X
08:816F  7E:216F   8   8   STA $4301,Y       ; Write the B-bus port number.
08:8172  7E:2172   8   8   LDA $08D4,X
08:8175  7E:2175   8   8   STA $4302,Y       ; Write the table address low byte.
08:8178  7E:2178   8   8   LDA $08D5,X
08:817B  7E:217B   8   8   STA $4303,Y       ; Write the table address high byte.
08:817E  7E:217E   8   8   LDA $08D6,X
08:8181  7E:2181   8   8   STA $4304,Y       ; Write the table bank.
08:8184  7E:2184   8   8   LDA $08D7,X
08:8187  7E:2187   8   8   STA $4307,Y       ; Write the indirect bank.
08:818A  7E:218A   8   8   SEC               ; An enabled entry contributes a set carry.
08:818B  7E:218B   8   8   ROL $C4           ; Shift this entry into the mask.
08:818D  7E:218D   8   8   TXA
08:818E  7E:218E   8   8   CLC
08:818F  7E:218F   8   8   ADC #$07          ; Move to the next seven-byte record.
08:8191  7E:2191   8   8   TAX
08:8192  7E:2192   8   8   TYA
08:8193  7E:2193   8   8   SEC
08:8194  7E:2194   8   8   SBC #$10          ; Select the next lower channel.
08:8196  7E:2196   8   8   TAY
08:8197  7E:2197   8   8   BNE $08:815E      ; Process channels 7 down to 1. The relocated branch returns to $7E:215E.
08:8199  7E:2199   8   8   CLC
08:819A  7E:219A   8   8   ROL $C4           ; Reserve bit zero by shifting in zero for channel 0.
08:819C  7E:219C   8   8   RTS               ; The source fragment at $08:8314 subsequently reads $C4 on the guarded transfer path.
```

## Sources

- `docs/levels/native-event-handlers-source.json`
- `docs/levels/type2-runtime-coverage.md`
- `docs/levels/native-spatial-triggers.md`
- `docs/parity/native-code/x3/x3-proximity.md`
- `docs/parity/native-code/x3/x3-camera-scroll.md`
- `docs/parity/native-code/x3/x3-interrupts.md`
- `MegaEDXCore/MegaEDX/MMXCore.cs`
- `ROMExporter/MegaEDX/MMXCoreLoader.cs`
- `XSharp.LevelSandbox/Assets/Levels/X3/11.xlevel`

## Open questions

- No placement or dedicated ID $01 branch was found in the reviewed X3 streams and MMXCoreLoader type 2 switch. This does not rule out programmatic slot creation. No live activation or parity claim follows from the static branch.
- The six output bytes line up with a consumer payload only at cursors 1 + 7 times the record index. This also requires a separate nonzero enable byte. A hypothetical zero cursor would place $41 in the enable field and $26 in the mode field. The next cursor is six bytes later. No initial cursor, repair step, enable writer or visible window effect has been established for this unplaced handler.
- The vertical outputs are raw control bytes. In particular n=1 gives an initial zero and n=128 gives a second zero. The short path can leave a stale byte after its terminator. No scanline capture, timing proof or release mechanism for the accepted gate was established.
