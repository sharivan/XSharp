# X1 — Airport camera hold after Storm Eagle is cleared

X1 USA 1.0, SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. The sole type 2 selector $13 is stage 05 record 93 at $85:946E, parameter zero, X 5184 and Y 176. The first update tests $1F90 bit 6, the stage 05 clear flag associated with Storm Tornado. If clear, release the slot and retain the placement claim. If set, this and later updates test unsigned player X strictly greater than marker X. The first qualifying sample pins both camera axes to the current scroll, increments $1F23 and consumes the placement. No earlier sample on the opposite side is required. While waiting, leaving the proximity window instead rearms the linked record. The normal pass at $80:D3B7 selects M8/X8 and the record as direct page. Other X1 revisions were not evaluated.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 2 event slot, direct page $1D08 + 16*n | +$00 | 1 | Occupancy. A new reservation sets 1. The ordinary pass accepts any nonzero value and the restricted pass requires bit 7. Allocation tests both occupancy and phase together. | `82:830C`, `80:DDA0`, `80:D3B9`, `80:D3DA`, `82:839A` |
| Type 2 event slot, direct page $1D08 + 16*n | +$01 | 1 | Phase. Zero runs the one-time flag test and becomes 1. All nonzero values go straight to the X comparison. | `82:FE07`, `82:FE0B`, `82:839A` |
| Type 2 event slot, direct page $1D08 + 16*n | +$05 | 2 | Unsigned integer X in pixels. Source X retains its low 13 bits. The stage 05 marker is at $1440 or 5184. | `80:DD96`, `80:DD9D`, `82:FE1A`, `82:8071` |
| Type 2 event slot, direct page $1D08 + 16*n | +$08 | 2 | Integer Y in pixels. This row supplies $00B0 or 176. The handler uses Y for retention only. | `80:DD7E`, `80:DD84`, `82:8080` |
| Type 2 event slot, direct page $1D08 + 16*n | +$0A | 1 | Selector $13, doubled as a byte to index the bank $80 directory. | `80:DD8A`, `80:D3BD`, `80:D3DE` |
| Type 2 event slot, direct page $1D08 + 16*n | +$0B | 1 | Source parameter $00 for this row. No parameter-dependent branch occurs in the handler. | `80:DD90` |
| Type 2 event slot, direct page $1D08 + 16*n | +$0C | 2 | Offset of the source claim byte in bank $7E. Zero skips rearming. Normal slot release leaves the stored pointer and external claim unchanged. | `80:DDA7`, `82:838B`, `82:8394` |
| Stage 05 source record $85:946E | +$00 | 1 | Type and threshold bits in the source header. $02 has zero threshold bits and selects allocator entry 2. | `80:DD52`, `80:DD54`, `80:DD61` |
| Stage 05 source record $85:946E | +$05 | 2 | Packed X $9440. Low 13 bits yield $1440. The high flag field is 4 and bit 15 ends column $A2. | `80:DD93`, `80:DD99`, `80:DD9B` |
| Stage 05 placement $7E:FBD3 | +$00 | 1 | Claim byte in the five-byte table at $7E:FA02 plus five times record index 93. Set to one only after the allocation succeeds. | `80:DD3C`, `80:DD75`, `82:8394` |
| Stage 05 placement $7E:FBD3 | +$01 | 2 | Placement Y used for admission to the scan interval before source lookup. | `80:DD29` |
| Stage 05 placement $7E:FBD3 | +$03 | 2 | Source address $946E in bank $85, excluding preceding column byte $A2. | `80:DD45`, `80:DD47` |
| WRAM | $1F18 | 1 | Zero chooses ordinary type 2 processing. Nonzero requests a pass restricted to slots with bit 7 set. | `80:D2A0` |
| WRAM | $1F90 | 1 | Bit 6 of this byte is the stage 05 completion flag checked once per fresh reservation. The masked value is $40 on the enabled route. | `82:FE0D`, `82:FE10` |
| WRAM | $0BAD | 2 | Player integer X in pixels. The placed marker waits at 5184 and qualifies from 5185 onward, even on the first sample. | `82:FE1C` |
| WRAM | $1E4D | 2 | Current horizontal scroll used for both camera constraints. Also the reference for the proximity test. | `82:FE21`, `82:8073` |
| WRAM | $1E50 | 2 | Current vertical scroll used for both camera constraints and proximity. | `82:FE2A`, `82:8082` |
| WRAM | $1E5E | 2 | Minimum horizontal scroll, written after its maximum. | `82:FE27` |
| WRAM | $1E60 | 2 | Maximum horizontal scroll, written first. | `82:FE24` |
| WRAM | $1E68 | 2 | Minimum vertical scroll, written after its maximum. | `82:FE30` |
| WRAM | $1E6E | 2 | Maximum vertical scroll, written before its minimum. | `82:FE2D` |
| WRAM | $1F23 | 1 | Request byte incremented after all four camera writes. The reviewed player check admits values 1 through 127 with additional action and status conditions. | `82:FE35`, `81:8258` |
| Player direct page $0BA8 | +$02 | 1 | Player action byte. The conditional consumer selects action $1A only if it is not already active. | `81:825F`, `81:96E0` |
| Player direct page $0BA8 | +$03 | 1 | Player action substate reset on the accepted request. | `81:96E2` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `85:82CC` | `A8 91` | `85` | `85:91A8` | `80:DB9D` | Stage 05 word at directory $82C2 plus twice five, with DBR set to $85. The marker is record 93 in this stream. |
| `80:DCA6` | `F1 DC` | `80` | `80:DCF1` | `80:DCA5` | Single-column scanner receiving the active horizontal strip. |
| `80:DD67` | `AC 82 82` | encoded | `82:82AC` | `80:DD66` | Request a pool slot using the doubled low nibble of the source header. |
| `82:82B5` | `07 83` | `82` | `82:8307` | `82:82AE` | Pool 2 selects byte offset four in the program-bank word table at $82:82B1. |
| `80:D2A6` | `D2 D3` | `80` | `80:D3D2` | `80:D2A5` | Restricted pass entry, using the alternate occupancy test at $80:D3DC. |
| `80:D2AB` | `B1 D3` | `80` | `80:D3B1` | `80:D2AA` | Ordinary pass entry used for newly reserved events. |
| `80:F5D6` | `55 F6` | `80` | `80:F655` | `80:D3C1` | Selector $13 at byte offset $26 in the 35-word table based at $80:F5B0. The restricted pass reads the same word if eligible. |
| `80:F656` | `07 FE 82` | encoded | `82:FE07` | `80:F655` | Long call to the complete stage 05 marker handler. |
| `82:FE15` | `98 83 82` | encoded | `82:8398` | `82:FE14` | Disabled event. Release the slot without rearming the placement. |
| `82:FE39` | `98 83 82` | encoded | `82:8398` | `82:FE38` | Successful event. Release without rearming after setting both scroll intervals and incrementing the request. |
| `82:FE3F` | `6E 80 82` | encoded | `82:806E` | `82:FE3E` | Check event proximity only while the player is at or to the left of the marker. |
| `82:FE45` | `87 83 82` | encoded | `82:8387` | `82:FE44` | Outside the retention window, clear the linked placement byte and release the slot. |
| `81:826A` | `DC 96` | `81` | `81:96DC` | `81:8269` | Player-side jump to the action $1A setter. This is a downstream consumer and is not called directly by the marker. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DB90

Resolve the stage stream. TCD at $80:DB8F follows a word load of zero. The first SEP selects byte indexes independently of their incoming width.

```asm
; Source    M   X   Instruction       Interpretation
80:DB90  16   8   SEP #$30          ; Use byte registers for the stage index.
80:DB92   8   8   LDA #$85
80:DB94   8   8   PHA
80:DB95   8   8   PLB               ; Set DBR to $85 for the source table and records.
80:DB96   8   8   LDA $1F7A         ; Stage 05 supplies the byte index before doubling.
80:DB99   8   8   ASL A
80:DB9A   8   8   TAX
80:DB9B   8   8   REP #$20          ; Use 16-bit A to read one pointer word.
80:DB9D  16   8   LDA $82C2,X       ; Index $0A selects $85:82CC and resolves to $85:91A8.
80:DBA0  16   8   STA $10           ; Save the in-bank stream address.
80:DBA2  16   8   LDA #$F800
80:DBA5  16   8   STA $14           ; Initialize the output directory cursor at $F800.
80:DBA7  16   8   LDA #$FA02
80:DBAA  16   8   STA $18           ; Initialize the five-byte placement array cursor at $FA02. Index 93 maps to $7E:FBD3.
```

### 80:DC7F

One way to reach column $A2 is a rightward camera crossing of a 32-pixel boundary.

```asm
; Source    M   X   Instruction       Interpretation
80:DC7F  16  16   AND #$FFE0        ; Align the former horizontal scroll down to a multiple of 32.
80:DC82  16  16   STA $00           ; Save the previous aligned value.
80:DC84  16  16   LDA $1E4D         ; Read the current left scroll.
80:DC87  16  16   AND #$FFE0
80:DC8A  16  16   CMP $00
80:DC8C  16  16   BEQ $80:DCA8      ; If the aligned scroll did not change, skip this horizontal scan.
80:DC8E  16  16   LDA $1E4D
80:DC91  16  16   CLC
80:DC92  16  16   ADC #$0100        ; Add 256 pixels. A scroll change into [4928,4960) selects the column containing X 5184.
80:DC95  16  16   STA $00           ; Pass the candidate X to the scanner.
80:DC97  16  16   LDA $1E50
80:DC9A  16  16   SEC
80:DC9B  16  16   SBC #$0020        ; Begin the vertical interval 32 pixels above the camera top.
80:DC9E  16  16   STA $02           ; Save the scan top.
80:DCA0  16  16   LDA #$0120
80:DCA3  16  16   STA $04           ; Use a height of 288 pixels. This is the admission strip, distinct from the later retention check.
80:DCA5  16  16   JSR $DCF1         ; Scan the corresponding column. Other scanner entry paths are possible.
```

### 80:DD29

Qualify the sole record of column $A2. The scanner has DBR $7E, D zero and Y one.

```asm
; Source    M   X   Instruction       Interpretation
80:DD29  16  16   LDA ($14),Y       ; Read the placement Y word, 176 for this row.
80:DD2B  16  16   SEC
80:DD2C  16  16   SBC $02           ; Compute the unsigned 16-bit displacement from the scan top.
80:DD2E  16  16   CMP $04
80:DD30  16  16   BCC $80:DD3C      ; A displacement below the height accepts this sole column candidate. WRAM words at $7E:F944 and $7E:F946 delimit [$FBD3,$FBD8).
```

### 80:DD3C

Reject a claimed placement, recover its source pointer and select the type 2 pool.

```asm
; Source    M   X   Instruction       Interpretation
80:DD3C  16  16   LDA ($14)
80:DD3E  16  16   AND #$00FF        ; Keep the low state byte from the five-byte placement.
80:DD41  16  16   BNE $80:DDAD      ; Any nonzero claim suppresses allocation.
80:DD43  16  16   INY
80:DD44  16  16   INY
80:DD45  16  16   LDA ($14),Y       ; Y is now three. Read the word pointing to the source header $946E, one byte after the column ID.
80:DD47  16  16   STA $18           ; Retain the source offset in scratch.
80:DD49  16  16   PHB
80:DD4A  16  16   SEP #$20
80:DD4C   8  16   LDA #$85
80:DD4E   8  16   PHA
80:DD4F   8  16   PLB               ; Switch DBR from WRAM to source bank $85.
80:DD50   8  16   SEP #$20
80:DD52   8  16   LDA ($18)         ; Read header byte $02 from the selected row.
80:DD54   8  16   AND #$F8
80:DD56   8  16   CMP $1FFE         ; For header $02 the masked high part is zero. It cannot exceed the unsigned threshold.
80:DD59   8  16   BEQ $80:DD5D      ; Equality is eligible.
80:DD5B   8  16   BCS $80:DDAA      ; A strictly larger masked header is rejected.
80:DD5D   8  16   REP #$20
80:DD5F  16  16   LDA ($18)
80:DD61  16  16   AND #$000F        ; Select the low nibble. This record selects pool 2.
80:DD64  16  16   ASL A             ; Multiply the pool number by two to index a table of words.
80:DD65  16  16   TAX
80:DD66  16  16   JSL $8282AC       ; Request the first free slot. Both allocator exits return M8/X16 with Z set for success.
```

### 82:82AC

Dispatch the allocation by a doubled pool index.

```asm
; Source    M   X   Instruction       Interpretation
82:82AC  16  16   REP #$30          ; Set both widths to 16 bits.
82:82AE  16  16   JMP ($82B1,X)     ; X equals four for source type 2, selecting the third word at $82:82B5.
```

### 82:8307

Find the first available 16-byte record in the event pool.

```asm
; Source    M   X   Instruction       Interpretation
82:8307  16  16   REP #$30          ; Force both register groups wide.
82:8309  16  16   LDX #$1D08        ; Start at WRAM $1D08.
82:830C  16  16   LDA $0000,X       ; Read the occupancy and phase bytes as one word.
82:830F  16  16   BEQ $82:833B      ; A zero word selects this slot and exits through the shared success return.
82:8311  16  16   TXA
82:8312  16  16   CLC
82:8313  16  16   ADC #$0010        ; Otherwise advance 16 bytes.
82:8316  16  16   TAX
82:8317  16  16   CPX #$1E08
82:831A  16  16   BCC $82:830C      ; Search through $1DF8. The exclusive limit $1E08 permits 16 slots.
82:831C  16  16   SEP #$20
82:831E   8  16   LDA #$01          ; Report no space with nonzero A and Z clear. X remains wide.
82:8320   8  16   RTL
```

### 82:833B

Return the free address in X.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Set M and Z, producing M8/X16 and success without changing the slot.
82:833D   8  16   RTL
```

### 80:DD6A

On success claim the source row and fill the selected slot. The allocator left X16.

```asm
; Source    M   X   Instruction       Interpretation
80:DD6A   8  16   BNE $80:DDAA      ; On exhaustion skip the claim and every slot write.
80:DD6C   8  16   SEP #$20
80:DD6E   8  16   PHB
80:DD6F   8  16   LDA #$7E
80:DD71   8  16   PHA
80:DD72   8  16   PLB               ; Select WRAM for the placement state.
80:DD73   8  16   LDA #$01
80:DD75   8  16   STA ($14)         ; Store claim 1 at $7E:FBD3 for stage 05 row 93.
80:DD77   8  16   PLB               ; Restore bank $85 for the source bytes and low WRAM mirrors.
80:DD78   8  16   LDY #$0001
80:DD7B   8  16   LDA ($18),Y
80:DD7D   8  16   INY
80:DD7E   8  16   STA $0008,X       ; Write the low byte of Y at +$08.
80:DD81   8  16   LDA ($18),Y
80:DD83   8  16   INY
80:DD84   8  16   STA $0009,X       ; Write the high byte of Y, completing $00B0.
80:DD87   8  16   LDA ($18),Y
80:DD89   8  16   INY
80:DD8A   8  16   STA $000A,X       ; Copy selector $13 from $85:9471.
80:DD8D   8  16   LDA ($18),Y
80:DD8F   8  16   INY
80:DD90   8  16   STA $000B,X       ; Copy parameter $00. The handler itself never reads it.
80:DD93   8  16   LDA ($18),Y
80:DD95   8  16   INY
80:DD96   8  16   STA $0005,X       ; Copy the low byte of packed X.
80:DD99   8  16   LDA ($18),Y
80:DD9B   8  16   AND #$1F          ; Mask off the top three bits. Here $9440 becomes $1440, with column termination in bit 15.
80:DD9D   8  16   STA $0006,X       ; Write the high five coordinate bits.
80:DDA0   8  16   INC $0000,X       ; Increment occupancy to 1. The initial phase remains zero.
80:DDA3   8  16   REP #$20
80:DDA5  16  16   LDA $14
80:DDA7  16  16   STA $000C,X       ; Store the placement pointer $FBD3 in the slot for optional rearming.
```

### 80:D2A0

Choose a type 2 update pass in the gameplay loop.

```asm
; Source    M   X   Instruction       Interpretation
80:D2A0   8   8   LDX $1F18         ; Read the byte selecting ordinary or restricted processing.
80:D2A3   8   8   BEQ $80:D2AA      ; Zero goes to the normal pass call.
80:D2A5   8   8   JSR $D3D2         ; Nonzero invokes the pass that requires occupancy bit 7.
80:D2A8   8   8   BRA $80:D2AD      ; Skip the ordinary pass once the restricted pass returns.
```

### 80:D2AA

Invoke ordinary processing.

```asm
; Source    M   X   Instruction       Interpretation
80:D2AA   8   8   JSR $D3B1         ; Run the pass that accepts occupancy 1.
```

### 80:D3B1

Set the current direct page and reach the selector through the ordinary pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D3B1   8   8   REP #$20
80:D3B3  16   8   LDA #$1D08        ; First direct page in the 16-record pool.
80:D3B6  16   8   TCD               ; Set D to this record before dispatch.
80:D3B7  16   8   SEP #$30          ; Select M8/X8 before every occupancy check.
80:D3B9   8   8   LDA $00
80:D3BB   8   8   BEQ $80:D3C4      ; A zero occupancy byte skips the slot.
80:D3BD   8   8   LDA $0A           ; Read selector $13 at +$0A.
80:D3BF   8   8   ASL A             ; Double it in A8 to obtain offset $26.
80:D3C0   8   8   TAX
80:D3C1   8   8   JSR ($F5B0,X)     ; The word at $80:F5D6 selects the bank $80 veneer. The next record is 16 bytes later.
```

### 80:D3D8

The alternate pass uses the same table with a stricter occupancy filter.

```asm
; Source    M   X   Instruction       Interpretation
80:D3D8  16   8   SEP #$30          ; Select M8/X8 with the candidate record as direct page.
80:D3DA   8   8   LDA $00
80:D3DC   8   8   BPL $80:D3E5      ; Skip nonnegative occupancy values. A fresh row with status 1 does not qualify.
80:D3DE   8   8   LDA $0A
80:D3E0   8   8   ASL A
80:D3E1   8   8   TAX
80:D3E2   8   8   JSR ($F5B0,X)     ; If bit 7 is set, use the same program-bank dispatch directory.
```

### 80:F655

Long-call veneer for selector $13.

```asm
; Source    M   X   Instruction       Interpretation
80:F655   8   8   JSL $82FE07       ; Enter bank $82 with the event as direct page and M8/X8.
80:F659   8   8   RTS               ; Return to the type 2 scan. RTS is width independent. The linked release path can leave X16.
```

### 82:FE07

Check the campaign flag only when the phase byte is zero.

```asm
; Source    M   X   Instruction       Interpretation
82:FE07   8   8   LDA $01           ; Read the event phase, independent of its parameter.
82:FE09   8   8   BNE $82:FE18      ; Any nonzero phase skips the campaign test on later visits.
82:FE0B   8   8   INC $01           ; Advance phase zero to one before testing the flag.
82:FE0D   8   8   LDA $1F90         ; Read the high byte of the stage 05 completion word. The general stage test at $84:AAD3 uses $1F86 plus twice the stage number.
82:FE10   8   8   AND #$40          ; Keep bit 6, associated with the Storm Eagle clear condition.
82:FE12   8   8   BNE $82:FE18      ; If set, proceed to the horizontal test in this same update.
82:FE14   8   8   JML $828398       ; Otherwise release the slot immediately without clearing its claim. No camera writes occur.
```

### 82:FE18

Apply a strict unsigned X threshold before checking proximity.

```asm
; Source    M   X   Instruction       Interpretation
82:FE18   8   8   REP #$20          ; Widen A only, for the coordinate comparison and camera word copies.
82:FE1A  16   8   LDA $05           ; Read the event X word, $1440 for the placed marker.
82:FE1C  16   8   CMP $0BAD         ; Compare marker X against player X in that order.
82:FE1F  16   8   BCS $82:FE3C      ; Carry set means player X is less than or equal to marker X. Equality waits.
82:FE21  16   8   LDA $1E4D         ; Read the current camera left, independent of the player and marker coordinates.
82:FE24  16   8   STA $1E60         ; Set the maximum horizontal scroll to that value.
82:FE27  16   8   STA $1E5E         ; Set the minimum horizontal scroll to the same value.
82:FE2A  16   8   LDA $1E50         ; Read the current camera top.
82:FE2D  16   8   STA $1E6E         ; Set maximum vertical scroll.
82:FE30  16   8   STA $1E68         ; Set minimum vertical scroll to the same top value.
82:FE33  16   8   SEP #$20          ; Restore byte A before updating the request byte.
82:FE35   8   8   INC $1F23         ; Increment $1F23 modulo 256. There is no prior-value guard.
82:FE38   8   8   JML $828398       ; Consume the event without rearming. This path never tests vertical distance or proximity.
```

### 82:FE3C

Wait while the marker is close enough to the camera.

```asm
; Source    M   X   Instruction       Interpretation
82:FE3C  16   8   SEP #$20          ; Restore byte A on the waiting branch.
82:FE3E   8   8   JSL $82806E       ; Test event position relative to the camera, using the same record as direct page.
82:FE42   8   8   BCC $82:FE48      ; Carry clear retains this phase and the current claim.
82:FE44   8   8   JML $828387       ; Carry set releases the slot and clears its linked claim when the link is nonzero.
```

### 82:FE48

End the live waiting update.

```asm
; Source    M   X   Instruction       Interpretation
82:FE48   8   8   RTL               ; Return to the veneer with phase one intact. The next byte begins another event handler.
```

### 82:806E

Compute the marker retention window using unsigned 16-bit arithmetic.

```asm
; Source    M   X   Instruction       Interpretation
82:806E   8   8   REP #$20          ; Widen A for both position differences.
82:8070  16   8   SEC
82:8071  16   8   LDA $05
82:8073  16   8   SBC $1E4D         ; Subtract the camera left from event X.
82:8076  16   8   CLC
82:8077  16   8   ADC #$0040        ; Bias by 64 before the unsigned comparison.
82:807A  16   8   CMP #$0180
82:807D  16   8   BCS $82:808C      ; Outside the X interval [-64,320), exit immediately with carry set.
82:807F  16   8   SEC
82:8080  16   8   LDA $08
82:8082  16   8   SBC $1E50         ; Subtract camera top from event Y.
82:8085  16   8   CLC
82:8086  16   8   ADC #$0040        ; Apply the same bias.
82:8089  16   8   CMP #$0160        ; Keep only Y in [-64,288) for ordinary coordinate differences.
82:808C  16   8   SEP #$20          ; Restore byte A while preserving the last comparison carry.
82:808E   8   8   RTL               ; For marker (5184,176), ordinary waiting requires camera left in [4865,5248] and top in [-111,240].
```

### 82:8387

Rearm the linked placement only on the out-of-window waiting path.

```asm
; Source    M   X   Instruction       Interpretation
82:8387   8   8   SEP #$20
82:8389   8   8   REP #$10          ; Use X16 for the WRAM link.
82:838B   8  16   LDX $0C           ; Load the claim address. The stage 05 marker normally links to $FBD3.
82:838D   8  16   BEQ $82:8398      ; A zero link skips the external write but still releases the slot.
82:838F   8  16   PHB
82:8390   8  16   LDA #$7E
82:8392   8  16   PHA
82:8393   8  16   PLB               ; Switch DBR to $7E temporarily.
82:8394   8  16   STZ $0000,X       ; Clear one byte in the placement array so a later eligible scan may reserve it again.
82:8397   8  16   PLB               ; Restore DBR and fall through to ordinary release with X still wide.
```

### 82:8398

Clear the slot without independently changing its linked claim.

```asm
; Source    M   X   Instruction       Interpretation
82:8398   8   8   REP #$20          ; Ordinary entry uses M8/X8. Rearming enters with X16. The following direct-page stores depend only on A width.
82:839A  16   8   STZ $00           ; Clear the status and phase word, making the record eligible for a fresh allocation.
82:839C  16   8   STZ $02           ; Clear two more state bytes.
82:839E  16   8   STZ $0E           ; Clear the final word of the 16-byte slot. The link itself survives these stores.
82:83A0  16   8   SEP #$20          ; Restore A8 without changing index width.
82:83A2   8   8   RTL               ; Return directly to the veneer because the handler tail-jumped into release.
```

### 81:8258

A player-side consumer of the request byte, with D set to the player record.

```asm
; Source    M   X   Instruction       Interpretation
81:8258   8   8   LDA $1F23         ; Load the byte incremented by the marker.
81:825B   8   8   BEQ $81:826C      ; Zero bypasses the request.
81:825D   8   8   BMI $81:826C      ; Values $80 through $FF also bypass this route.
81:825F   8   8   LDA $02
81:8261   8   8   CMP #$1A
81:8263   8   8   BEQ $81:826C      ; An existing action $1A does not need another request here.
81:8265   8   8   LDA $27           ; Read the player status or health byte without masking its high bit.
81:8267   8   8   BEQ $81:826C      ; Zero blocks the request.
81:8269   8   8   JMP $96DC         ; Otherwise select player action $1A via the common action setter.
```

### 81:96DC

Record the player action request.

```asm
; Source    M   X   Instruction       Interpretation
81:96DC   8   8   SEP #$30          ; Normalize both widths to eight bits.
81:96DE   8   8   LDA #$1A
81:96E0   8   8   STA $02           ; Store player action $1A.
81:96E2   8   8   STZ $03           ; Reset its substate. The helper returns before the action initializer runs here.
81:96E4   8   8   RTS
```

## Sources

- `docs/levels/native-event-handlers-source.json`
- `docs/levels/type2-runtime-coverage.md`
- `docs/parity/native-code/x1/x1-proximity.md`
- `docs/parity/native-code/x1/x1-camera-lock.md`
- `docs/parity/native-code/x1/x1-player-states.md`
- `docs/bosses/encounters/X1-StormEagle.md`
- `docs/levels/x1-power-plant.md`
- `XSharp.LevelSandbox/Assets/Levels/X1/05.xlevel`
- `ROMExporter/MegaEDX/MMXCoreLoader.cs`
- `XSharp/Engine/IO/LevelEntityLoader.cs`

## Open questions

- The local native event list contains this placement. The type 2 switch in MMXCoreLoader.cs has no $13 case. In LevelEntityLoader.cs the stage 05 room route takes $20 and the remaining resource range starts at $15, leaving $13 outside those routes. The packaged entity list has no matching X 5184 entry. Runtime coverage classifies $13 as open.
- The stage 05 stream and each of its 106 package records were checked for matching type, coordinates, identifier, parameter and packed X flags. A stored row still requires an eligible scan and a free event slot. The actual reservation frame, later writes to camera bounds and any competing game-state requests were not measured.
- The $1F23 consumer below establishes a conditional player action request. The remainder of action $1A, the final stage transition and persistence across level rebuilds are outside this trace. No emulator or engine run was performed.
