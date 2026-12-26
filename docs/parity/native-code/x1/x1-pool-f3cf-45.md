# X1 — Text-counter display slots and camera tracking

X1 USA 1.0 SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. All twelve family 1 ID $45 placements occur in stage $00 at Y = 846. The 91-record source stream $85:82E2 up to $85:85AA exclusive agrees with the packaged records. Tuples (index, decimal subtype, X, source address, expanded WRAM record) are (6,11,576,$858312,$7EFA20), (10,10,912,$858331,$7EFA34), (11,9,912,$858338,$7EFA39), (19,8,1288,$858376,$7EFA61), (26,7,1741,$8583AD,$7EFA84), (33,6,2138,$8583E3,$7EFAA7), (36,5,2450,$8583FA,$7EFAB6), (39,4,2739,$858412,$7EFAC5), (44,3,3120,$858439,$7EFADE), (51,2,3584,$858471,$7EFB01), (55,1,3952,$858490,$7EFB15), (58,0,4212,$8584A7,$7EFB24). The two entries at X = 912 have different lookup rows but share counter key ten. Only the raw ten entry skips the transfer call. Initialization sets global display controls regardless of a match. Each slot has 156 matching visits and at most 155 normal display requests from the handler. The first visit retains source X. Later matches recenter horizontally. Nonmatches pause the timer but can retire through the wider bounds test.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| X1 small slot D = $1928 + $20 * i, 0 <= i < 31 | +$00 | 1 | Ordinary dispatch accepts any nonzero occupancy. The filtered scan requires bit 7. | `80:D363`, `80:D388`, `80:D38C` |
| X1 small slot D = $1928 + $20 * i, 0 <= i < 31 | +$0A | 1 | Pool-local selector $45 doubled to a program-bank word offset by both scans. | `80:D36B`, `80:D392` |
| X1 small slot D = $1928 + $20 * i, 0 <= i < 31 | +$01 | 1 | Even byte offset zero for initialization, two for camera tracking. The table contains exactly two words before the first handler. | `88:EA64`, `88:EAA8` |
| X1 small slot D = $1928 + $20 * i, 0 <= i < 31 | +$02 | 2 | Remaining matched visits. Starts at 156 and pauses on a mismatch. The zero transition precedes the display service. | `88:EAA2`, `88:EA7F`, `88:EA81` |
| X1 small slot D = $1928 + $20 * i, 0 <= i < 31 | +$05 | 2 | Integer X. The initial visit uses placement X. Subsequent matches write the current camera left plus 128. | `80:DD96`, `80:DD9D`, `88:EB3F` |
| X1 small slot D = $1928 + $20 * i, 0 <= i < 31 | +$08 | 2 | Integer Y loaded from the source. All twelve placements use Y = 846 and the tracking handler never rewrites it. | `80:DD7E`, `80:DD84` |
| X1 small slot D = $1928 + $20 * i, 0 <= i < 31 | +$0B | 1 | Raw subtype used for two four-byte lookup tables. Counter keys are computed in A and never stored back. | `80:DD90`, `88:EA69`, `88:EABE`, `88:EAE3`, `88:EB22` |
| X1 small slot D = $1928 + $20 * i, 0 <= i < 31 | +$0C | 2 | Low word of the $7E placement address. The common slot release does not use the separate rearm service. | `80:DDA7`, `88:EA94` |
| X1 small slot D = $1928 + $20 * i, 0 <= i < 31 | +$11 | 1 | Attribute byte with mask $1A for subtype ten and $18 otherwise. | `88:EAFA`, `88:EB02`, `88:EB0E` |
| X1 small slot D = $1928 + $20 * i, 0 <= i < 31 | +$12 | 1 | Display selector from descriptor byte three. | `88:EB10`, `88:EB13` |
| X1 small slot D = $1928 + $20 * i, 0 <= i < 31 | +$16 | 1 | Assembly selector from descriptor byte one. | `88:EB15`, `88:EB18` |
| X1 small slot D = $1928 + $20 * i, 0 <= i < 31 | +$18 | 1 | Cached byte indexed by the first descriptor field. | `88:EAEC`, `88:EAF0` |
| Low WRAM | $1F3C | 1 | Shared progress counter set to zero at text startup and completion, incremented by control $8A. Both local comparisons use equality. | `80:E6EF`, `80:E83F`, `80:E98B`, `88:EA78`, `88:EB31`, `80:A808` |
| Low WRAM | $1E4D | 2 | Current horizontal camera position in pixels. A linked scene writes this word before its small-object pass. | `80:A81F`, `88:EB38` |
| Low WRAM | $00C0 | 2 | Two consecutive one-byte display control writes, $17 then $07. | `88:EAAC`, `88:EAB1` |
| Low WRAM | $00C9 | 2 | Two consecutive one-byte display control writes, $02 then $50. | `88:EAB6`, `88:EABB` |
| ROM assuming DBR $86 | $E2C4 | 48 | Twelve four-byte records keyed by the raw subtype. Fields in order are cache index, assembly selector, sequence selector and display selector. No local bounds test. | `88:EAE8`, `88:EB15`, `88:EB1A`, `88:EB10` |
| ROM assuming DBR $86 | $E2F4 | 48 | Two little-endian word arguments per subtype. Entry ten is skipped by this routine. The largest observed offset is $2C. | `88:EAC2`, `88:EAC9`, `88:EACF`, `88:EADD` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F459` | `A4 F5` | `80` | `80:F5A4` | `80:D36F` | Selector $45 uses the word at $F3CF + 2 * $45 in the program bank. |
| `80:F459` | `A4 F5` | `80` | `80:F5A4` | `80:D396` | Selector $45 uses the word at $F3CF + 2 * $45 in the program bank. |
| `80:F5A5` | `64 EA 88` | encoded | `88:EA64` | `80:F5A4` | Long operand at the selected same-bank bridge. |
| `82:82B3` | `D3 82` | `82` | `82:82D3` | `82:82AE` | Allocation family one. Four family words begin at $82:82B1. |
| `88:EA99` | `9D EA` | `88` | `88:EA9D` | `88:EA66` | State offset zero initializes and sets the lifetime. |
| `88:EA9B` | `22 EB` | `88` | `88:EB22` | `88:EA66` | Offset two follows the camera only while the text key matches. |
| `80:E7E2` | `8B E9` | `80` | `80:E98B` | `80:E7CB` | Text command $8A advances the shared byte. |
| `80:E7D2` | `3C E8` | `80` | `80:E83C` | `80:E7CB` | Text command $82 clears the shared byte. |
| `80:A74B` | `08 A8` | `80` | `80:A808` | `80:A72B` | Scene state offset six reacts to counter nine. |
| `80:DD67` | `AC 82 82` | encoded | `82:82AC` | `80:DD66` | Allocate by the low source header nibble. |
| `88:EA86` | `B4 80 82` | encoded | `82:80B4` | `88:EA85` | Display request after a surviving matched countdown. |
| `88:EA8D` | `6E 80 82` | encoded | `82:806E` | `88:EA8C` | Wider unmatched camera bounds test. |
| `88:EA95` | `98 83 82` | encoded | `82:8398` | `88:EA94` | Release the slot without rearming its source. |
| `88:EADE` | `00 80 82` | encoded | `82:8000` | `88:EADD` | Transfer request omitted only for raw subtype ten. |
| `88:EB1E` | `07 8F 84` | encoded | `84:8F07` | `88:EB1D` | Initialize the sequence from the raw subtype descriptor. |
| `80:A743` | `31 A9` | `80` | `80:A931` | `80:A742` | Continue from the scene to the small-object pass. |
| `80:A934` | `5B D3` | `80` | `80:D35B` | `80:A933` | Scan small slots before the camera service. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:F5A4

Program-bank bridge for selector $45.

```asm
; Source    M   X   Instruction       Interpretation
80:F5A4   8   8   JSL $88EA64       ; Enter the selected controller with D addressing this pool record.
80:F5A8   8   8   RTS               ; Resume the pool scan via the local return.
```

### 80:D35B

Ordinary small-object scan. Set D to each candidate and select byte widths before dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:D35B   8   8   REP #$20
80:D35D  16   8   LDA #$1928        ; First small slot.
80:D360  16   8   TCD               ; Each slot is its own direct page.
80:D361  16   8   SEP #$30          ; Use byte accumulators and indexes for this controller.
80:D363   8   8   LDA $00
80:D365   8   8   BEQ $80:D372      ; Skip a zero occupancy byte.
80:D367   8   8   LDA #$80
80:D369   8   8   TRB $0E           ; Clear the preceding submission bit.
80:D36B   8   8   LDA $0A
80:D36D   8   8   ASL A             ; Double the ID for a two-byte table entry.
80:D36E   8   8   TAX
80:D36F   8   8   JSR ($F3CF,X)     ; Use the program-bank word at $F459.
80:D372   8   8   REP #$21
80:D374  16   8   TDC
80:D375  16   8   ADC #$0020        ; Advance by 32 bytes.
80:D378  16   8   CMP #$1D08
80:D37B  16   8   BCC $80:D360      ; Stop before $1D08.
80:D37D  16   8   SEP #$30
80:D37F   8   8   RTS
```

### 80:D380

Filtered pass over the same records.

```asm
; Source    M   X   Instruction       Interpretation
80:D380   8   8   REP #$20
80:D382  16   8   LDA #$1928
80:D385  16   8   TCD               ; Select the slot as the direct page.
80:D386  16   8   SEP #$30          ; Set both widths to eight bits.
80:D388   8   8   LDA $00
80:D38A   8   8   BEQ $80:D3A3      ; Skip an empty record.
80:D38C   8   8   BPL $80:D39B      ; Positive occupancy bypasses actor updates.
80:D38E   8   8   LDA #$80
80:D390   8   8   TRB $0E           ; Clear the submission bit on the dispatch path.
80:D392   8   8   LDA $0A
80:D394   8   8   ASL A
80:D395   8   8   TAX
80:D396   8   8   JSR ($F3CF,X)     ; Dispatch negative occupancy through the same bank-$80 table.
80:D399   8   8   BRA $80:D3A3      ; Advance to the next record.
```

### 80:D39B

Positive records can receive display processing without a controller visit.

```asm
; Source    M   X   Instruction       Interpretation
80:D39B   8   8   LDA $0E
80:D39D   8   8   BPL $80:D3A3      ; Skip the display service if slot +$0E bit 7 is clear.
80:D39F   8   8   JSL $8280B4       ; Use the current coordinates without advancing the state.
80:D3A3   8   8   REP #$21
80:D3A5  16   8   TDC
80:D3A6  16   8   ADC #$0020        ; Advance by one small record.
80:D3A9  16   8   CMP #$1D08
80:D3AC  16   8   BCC $80:D385      ; Repeat below the exclusive boundary.
80:D3AE  16   8   SEP #$30
80:D3B0   8   8   RTS
```

### 80:DD5D

Resolve the low nibble of the admitted source header, under source bank $85.

```asm
; Source    M   X   Instruction       Interpretation
80:DD5D   8  16   REP #$20
80:DD5F  16  16   LDA ($18)
80:DD61  16  16   AND #$000F        ; These twelve records have header $01. The table offset is two.
80:DD64  16  16   ASL A
80:DD65  16  16   TAX
80:DD66  16  16   JSL $8282AC       ; Use the family allocator. It returns byte A and word indexes.
```

### 80:DD6A

Publish coordinates, ID, parameter and the WRAM placement link only after admission.

```asm
; Source    M   X   Instruction       Interpretation
80:DD6A   8  16   BNE $80:DDAA      ; If no slot is available skip every placement and slot write.
80:DD6C   8  16   SEP #$20
80:DD6E   8  16   PHB
80:DD6F   8  16   LDA #$7E
80:DD71   8  16   PHA
80:DD72   8  16   PLB               ; Switch to $7E for the placement claim.
80:DD73   8  16   LDA #$01
80:DD75   8  16   STA ($14)         ; Mark this five-byte placement record claimed.
80:DD77   8  16   PLB               ; Resume reading bank $85.
80:DD78   8  16   LDY #$0001
80:DD7B   8  16   LDA ($18),Y
80:DD7D   8  16   INY
80:DD7E   8  16   STA $0008,X       ; Copy integer Y low.
80:DD81   8  16   LDA ($18),Y
80:DD83   8  16   INY
80:DD84   8  16   STA $0009,X       ; Copy integer Y high.
80:DD87   8  16   LDA ($18),Y
80:DD89   8  16   INY
80:DD8A   8  16   STA $000A,X       ; Write ID $45 for this family.
80:DD8D   8  16   LDA ($18),Y
80:DD8F   8  16   INY
80:DD90   8  16   STA $000B,X       ; Preserve the complete subtype byte.
80:DD93   8  16   LDA ($18),Y
80:DD95   8  16   INY
80:DD96   8  16   STA $0005,X       ; Write the low X byte.
80:DD99   8  16   LDA ($18),Y
80:DD9B   8  16   AND #$1F          ; Keep the upper five X bits, excluding the packed flags.
80:DD9D   8  16   STA $0006,X       ; Commit the integer X high byte.
80:DDA0   8  16   INC $0000,X       ; Activate the former zero header.
80:DDA3   8  16   REP #$20
80:DDA5  16  16   LDA $14
80:DDA7  16  16   STA $000C,X       ; Write the low word of the bank-$7E placement address.
```

### 82:82AC

Dispatch the allocation request by doubled family number.

```asm
; Source    M   X   Instruction       Interpretation
82:82AC  16  16   REP #$30
82:82AE  16  16   JMP ($82B1,X)     ; Family one selects the word at $82:82B3.
```

### 82:82D3

Search small records for a free two-byte header.

```asm
; Source    M   X   Instruction       Interpretation
82:82D3  16  16   REP #$30
82:82D5  16  16   LDX #$1928        ; Begin at $1928.
82:82D8  16  16   LDA $0000,X
82:82DB  16  16   BEQ $82:833B      ; Both occupancy and initial state must be zero.
82:82DD  16  16   TXA
82:82DE  16  16   CLC
82:82DF  16  16   ADC #$0020        ; Scan by $20 bytes.
82:82E2  16  16   TAX
82:82E3  16  16   CPX #$1D08
82:82E6  16  16   BCC $82:82D8      ; Try all 31 records ending at $1CE8.
82:82E8  16  16   SEP #$20
82:82EA   8  16   LDA #$01          ; Exhaustion returns Z clear.
82:82EC   8  16   RTL
```

### 82:833B

Success leaves X pointing to the selected slot.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Set M and Z, retaining 16-bit indexes.
82:833D   8  16   RTL
```

### 88:EA64

Run the small-object state before testing its text counter key.

```asm
; Source    M   X   Instruction       Interpretation
88:EA64   8   8   LDX $01
88:EA66   8   8   JSR ($EA99,X)     ; Two handler words in bank $88 select initialization or tracking.
88:EA69   8   8   LDA $0B           ; Read the original subtype, independently of the handler result.
88:EA6B   8   8   CMP #$0A
88:EA6D   8   8   BNE $88:EA73      ; Only subtype $0A takes the decremented path.
88:EA6F   8   8   DEC A             ; Subtract one in A only.
88:EA70   8   8   JMP $EA77         ; Rejoin at INC A. The net key for $0A remains $0A.
```

### 88:EA73

Normalize the remaining keys and count only matching visits.

```asm
; Source    M   X   Instruction       Interpretation
88:EA73   8   8   CMP #$0B
88:EA75   8   8   BEQ $88:EA78      ; Subtype $0B keeps its own key by bypassing INC.
88:EA77   8   8   INC A             ; Subtypes zero through nine normally select key subtype + 1. Thus $09 and $0A both use ten.
88:EA78   8   8   CMP $1F3C         ; Compare the normalized byte with the shared text progress counter.
88:EA7B   8   8   BNE $88:EA8C      ; Mismatch takes the camera retention path without decrementing the timer.
88:EA7D   8   8   REP #$20
88:EA7F  16   8   DEC $02           ; Predecrement the 16-bit lifetime. A matching initialization visit counts too.
88:EA81  16   8   BEQ $88:EA92      ; The 156th matching visit releases the record before a display request.
88:EA83  16   8   SEP #$20
88:EA85   8   8   JSL $8280B4       ; Submit for display on the first 155 matching visits. There is no local test of the display result.
88:EA89   8   8   JMP $EA98         ; Return without the wider retention test.
```

### 88:EA8C

During mismatch retain the last coordinates inside the wider camera bounds.

```asm
; Source    M   X   Instruction       Interpretation
88:EA8C   8   8   JSL $82806E       ; With 16-bit unsigned wrap, test X - cameraX + 64 below 384 and Y - cameraY + 64 below 352.
88:EA90   8   8   BCC $88:EA98      ; Carry clear preserves the slot and its remaining lifetime.
```

### 88:EA92

Common release. Timer expiry arrives with word A, camera rejection with byte A.

```asm
; Source    M   X   Instruction       Interpretation
88:EA92  16   8   SEP #$20          ; Normalize to byte A.
88:EA94   8   8   JSL $828398       ; Clear the current record without calling the placement rearm service.
88:EA98   8   8   RTL               ; Resume the bank-$80 bridge.
```

### 88:EA9D

State zero. Configure the record and shared display bytes before the first counter comparison.

```asm
; Source    M   X   Instruction       Interpretation
88:EA9D   8   8   REP #$20
88:EA9F  16   8   LDA #$009C
88:EAA2  16   8   STA $02           ; Seed 156 in the timer word.
88:EAA4  16   8   SEP #$20
88:EAA6   8   8   LDA #$02
88:EAA8   8   8   STA $01           ; Select tracking offset two for subsequent visits.
88:EAAA   8   8   LDA #$17
88:EAAC   8   8   STA $00C0         ; Write $17 to $00C0.
88:EAAF   8   8   LDA #$07
88:EAB1   8   8   STA $00C1         ; Write seven to $00C1.
88:EAB4   8   8   LDA #$02
88:EAB6   8   8   STA $00C9         ; Write two to $00C9.
88:EAB9   8   8   LDA #$50
88:EABB   8   8   STA $00CA         ; Write $50 to $00CA.
88:EABE   8   8   LDA $0B
88:EAC0   8   8   CMP #$0A
88:EAC2   8   8   BEQ $88:EAE1      ; Only raw subtype ten bypasses the transfer. Its key-sharing neighbor nine still requests one.
88:EAC4   8   8   ASL A
88:EAC5   8   8   ASL A
88:EAC6   8   8   TAY               ; Scale the raw byte by four with byte indexes. The twelve placements span offsets $00 through $2C.
88:EAC7   8   8   REP #$20
88:EAC9  16   8   LDA $E2F4,Y       ; Under DBR $86 read the first word of the parameter pair.
88:EACC  16   8   STA $0000         ; Save the first transfer argument outside the object direct page.
88:EACF  16   8   LDA $E2F6,Y       ; Fetch the second word at record offset two.
88:EAD2  16   8   STA $0002         ; Save the second argument.
88:EAD5  16   8   REP #$10
88:EAD7  16  16   LDX $0000         ; Load X from the first word.
88:EADA  16  16   LDY $0002         ; Load Y from the second word.
88:EADD  16  16   JSL $828000       ; Request the shared transfer with both register widths wide.
```

### 88:EAE1

Select a four-byte descriptor using the original subtype. The bypass path enters with byte widths.

```asm
; Source    M   X   Instruction       Interpretation
88:EAE1  16  16   SEP #$30          ; Restore byte widths after transfer or bypass.
88:EAE3   8   8   LDA $0B
88:EAE5   8   8   ASL A
88:EAE6   8   8   ASL A
88:EAE7   8   8   TAY               ; Use four times the raw parameter again.
88:EAE8   8   8   LDA $E2C4,Y       ; Read the cache selector from $86:E2C4 + Y.
88:EAEB   8   8   TAX
88:EAEC   8   8   LDA $7F8200,X
88:EAF0   8   8   STA $18           ; Store the selected $7F:8200 cache byte.
88:EAF2   8   8   LDA $0B
88:EAF4   8   8   CMP #$0A
88:EAF6   8   8   BNE $88:EB00      ; Ordinary rows use the $18 attribute mask.
88:EAF8   8   8   LDA #$1A
88:EAFA   8   8   STA $0000         ; Subtype ten chooses $1A instead.
88:EAFD   8   8   JMP $EB05         ; Join the common attribute write.
```

### 88:EB00

Apply the remaining descriptor fields.

```asm
; Source    M   X   Instruction       Interpretation
88:EB00   8   8   LDA #$18
88:EB02   8   8   STA $0000         ; Save the ordinary mask $18.
88:EB05   8   8   LDA $7F8300,X     ; Read the second cache byte with the same selector.
88:EB09   8   8   AND #$F1
88:EB0B   8   8   ORA $0000
88:EB0E   8   8   STA $11           ; Store (cached attributes AND $F1) OR the subtype mask.
88:EB10   8   8   LDA $E2C7,Y       ; Read descriptor byte three.
88:EB13   8   8   STA $12           ; Set the display selector.
88:EB15   8   8   LDA $E2C5,Y       ; Read descriptor byte one.
88:EB18   8   8   STA $16           ; Set the assembly selector.
88:EB1A   8   8   LDA $E2C6,Y       ; Read descriptor byte two.
88:EB1D   8   8   JSL $848F07       ; Initialize its sequence and return to the outer key test.
88:EB21   8   8   RTS
```

### 88:EB22

State two repeats the counter-key transformation before following the camera.

```asm
; Source    M   X   Instruction       Interpretation
88:EB22   8   8   LDA $0B
88:EB24   8   8   CMP #$0A
88:EB26   8   8   BNE $88:EB2C      ; Handle subtype ten separately.
88:EB28   8   8   DEC A             ; The decrement and following increment cancel.
88:EB29   8   8   JMP $EB30         ; Join the increment at $88:EB30.
```

### 88:EB2C

On a match update the horizontal integer coordinate only.

```asm
; Source    M   X   Instruction       Interpretation
88:EB2C   8   8   CMP #$0B
88:EB2E   8   8   BEQ $88:EB31      ; Raw eleven stays eleven.
88:EB30   8   8   INC A             ; Other raw values normally advance by one.
88:EB31   8   8   CMP $1F3C
88:EB34   8   8   BNE $88:EB43      ; Mismatch preserves the prior X. The outer test uses it for retention.
88:EB36   8   8   REP #$20
88:EB38  16   8   LDA $1E4D
88:EB3B  16   8   CLC
88:EB3C  16   8   ADC #$0080        ; Center on the 256-pixel view using a word addition.
88:EB3F  16   8   STA $05           ; Write camera X plus 128, preserving the fractional X byte and all of Y.
88:EB41  16   8   SEP #$20
88:EB43   8   8   RTS               ; The outer routine repeats the key comparison to select lifetime or retention.
```

### 80:E6ED

The text task initializes the shared progress byte before decoding commands.

```asm
; Source    M   X   Instruction       Interpretation
80:E6ED  16   8   SEP #$20
80:E6EF   8   8   STZ $1F3C         ; Reset the counter observed by the small object.
80:E6F2   8   8   STZ $1F3D         ; Clear the separate adjacent byte.
80:E6F5   8   8   INC $6F           ; Increment the local control byte.
80:E6F7   8   8   LDY #$00
80:E6F9   8   8   LDA $1F33
80:E6FC   8   8   STA $1F36         ; Copy the text parameter.
80:E6FF   8   8   JSR $E994         ; Fetch the next program byte.
80:E702   8   8   BIT #$80
80:E704   8   8   BEQ $80:E709      ; A clear bit 7 takes the ordinary text path outside this review.
80:E706   8   8   JMP $E7C3         ; Dispatch control bytes.
```

### 80:E7C3

Decode the low command nibble when bit 6 is clear.

```asm
; Source    M   X   Instruction       Interpretation
80:E7C3   8   8   BIT #$40
80:E7C5   8   8   BNE $80:E7E4      ; Bit 6 set selects a different path.
80:E7C7   8   8   AND #$0F          ; Keep the low nibble.
80:E7C9   8   8   ASL A
80:E7CA   8   8   TAX
80:E7CB   8   8   JMP ($E7CE,X)     ; Command $8A selects offset $14 in the bank-$80 table. Command $82 selects offset four.
```

### 80:E98B

Text progress increment.

```asm
; Source    M   X   Instruction       Interpretation
80:E98B   8   8   INC $1F3C         ; Increment the byte counter rather than assigning a boolean flag.
80:E98E   8   8   JSR $8100         ; Call the scheduler service.
80:E991   8   8   JMP $E6FF         ; Resume the decoder.
```

### 80:E83C

Text completion path.

```asm
; Source    M   X   Instruction       Interpretation
80:E83C   8   8   STZ $0060         ; Clear the task byte.
80:E83F   8   8   STZ $1F3C         ; Reset the shared progression byte.
80:E842   8   8   LDA #$01
80:E844   8   8   STA $1F3D         ; Set the adjacent signal to one.
80:E847   8   8   JMP $80F8         ; Tail-transfer to the task service.
```

### 80:A729

A separate scene dispatcher samples the same counter and reaches the ordinary small-object pass.

```asm
; Source    M   X   Instruction       Interpretation
80:A729   8   8   LDX $02
80:A72B   8   8   JSR ($A745,X)     ; The word table includes a state keyed to counter nine.
80:A72E   8   8   LDA $00A7
80:A731   8   8   ORA $00A8
80:A734   8   8   BEQ $80:A742      ; Zero combined input bytes skip the local state change.
80:A736   8   8   LDA #$04
80:A738   8   8   STA $01           ; Write the alternate outer state.
80:A73A   8   8   LDY #$04
80:A73C   8   8   LDA #$F6
80:A73E   8   8   JSL $80887F       ; Issue a control request before the common continuation.
80:A742   8   8   JMP $A931         ; Continue through the shared scan.
```

### 80:A808

Scene substate six reacts to the same counter value used by subtype eight.

```asm
; Source    M   X   Instruction       Interpretation
80:A808   8   8   LDA $1F3C
80:A80B   8   8   CMP #$09
80:A80D   8   8   BNE $80:A82D      ; Return unless the shared byte is nine.
80:A80F   8   8   LDA #$04
80:A811   8   8   TSB $00A2         ; Request bit 2.
80:A814   8   8   REP #$21
80:A816  16   8   STZ $00BE         ; Clear the shared word.
80:A819  16   8   LDA $1E4D
80:A81C  16   8   ADC #$FFF8        ; Subtract eight pixels with the carry cleared by REP.
80:A81F  16   8   STA $1E4D         ; Store the horizontal camera word before the subsequent small-object pass.
80:A822  16   8   CMP #$0080
80:A825  16   8   SEP #$20
80:A827   8   8   BNE $80:A82D      ; Continue this phase until the result equals 128.
80:A829   8   8   LDA #$08
80:A82B   8   8   STA $02           ; Select the next scene offset eight.
80:A82D   8   8   RTS
```

### 80:A931

Scene update order on this path.

```asm
; Source    M   X   Instruction       Interpretation
80:A931   8   8   PHP
80:A932   8   8   PHD
80:A933   8   8   JSR $D35B         ; Run the full small-object pass, regardless of the ordinary scheduler selector.
80:A936   8   8   JSR $DDF1         ; Then run the camera service.
```

## Sources

- `XSharp.LevelSandbox/Assets/Levels/X1/00.xlevel`
- `docs/parity/native-code/x1/x1-proximity.md`
- `docs/parity/native-code/x1/x1-capsule.md`
- `XSharp/Engine/Players/X1CapsuleDialogueTextControl.cs`

## Open questions

- The stage package has native records but no exported entity at any of these coordinates. The inspected managed dialogue control implements the counter operation. That alone does not establish a host controller for these slots.
- The scene caller, shared text counter and matching keys are static links. The exact scene, admission order, pool pressure, rendered result and simultaneous visibility of both key-ten slots were not verified in play.
- The table range reflects the twelve placed subtypes. Unplaced subtype behavior and alternative data-bank contexts remain unverified.
