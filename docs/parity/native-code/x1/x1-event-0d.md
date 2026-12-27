# X1 — Power-plant background bands and two-page transition

X1 USA 1.0, SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. Stage 06 has one type 2 selector $0D. Zero-based event 40 at $85:960B in column $5E places it at (3008,640), parameter $00. After camera admission the slot compares player X, rearming below 2816 and retiring without rearming at 3104 or above. Within [2816,3104), the first Y sample and every crossing at 768 select half-speed following for Y below 768 or a two-page sequence otherwise. The first request seeds (0,1024) and hides BG2 from the main screen. The second changes only X to 256. Both wait on $1F27. On normal completion the event sets the BG2 bit and selects hold. The Y comparison precedes the wait checks, so changing bands can replace an unfinished action. The earlier background pass and the later event pass have separate gates. The real scanner in test_x1_plant_pages admits the marker at camera (2752,625). The two rises issue a total of 136 BG2 transfer requests. The current X1 package includes the vertical background transition.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Stage 06 stream record at $85:960B | +$00 | 1 | Header $02. Low nibble two selects the small event pool. Mask $F8 yields zero for the threshold comparison. | `80:DD52`, `80:DD54`, `80:DD61` |
| Stage 06 stream record at $85:960B | +$01 | 2 | Little-endian placement Y $0280, or 640 pixels, copied to slot +$08/$09. | `80:DD7B`, `80:DD81`, `80:DD84` |
| Stage 06 stream record at $85:960B | +$03 | 2 | Event selector $0D followed by parameter $00. These become +$0A and +$0B. | `80:DD87`, `80:DD8A`, `80:DD8D`, `80:DD90` |
| Stage 06 stream record at $85:960B | +$05 | 2 | Packed $8BC0. The low 13 bits specify X=3008. Upper flags equal four, with bit 15 ending column $5E. | `80:DD93`, `80:DD99`, `80:DD9B`, `80:DD9D` |
| Expanded row at $7E:FACA | +$00 | 5 | Five-byte state, Y and source-address record at $FA02 + 40*5. State one marks a claim and zero permits another scan. Y starts at +1 and the $85-bank pointer at +3. | `80:DBAA`, `80:DD29`, `80:DD3C`, `80:DD45`, `80:DD75`, `82:8394` |
| Type 2 slot, D=$1D08 + $10*n for n=0..15 | +$00 | 1 | Active byte, initially one after allocation. Normal passes require nonzero and restricted passes require bit 7. | `80:DDA0`, `80:D3B9`, `80:D3DA`, `82:839A` |
| Type 2 slot, D=$1D08 + $10*n for n=0..15 | +$01 | 1 | Initialization phase. A free slot has zero in the first two bytes. The initial call increments this field before either X exit. | `82:830C`, `88:EBE7`, `88:EBEB`, `82:839A` |
| Type 2 slot, D=$1D08 + $10*n for n=0..15 | +$02 | 1 | Even action offset. Zero applies half follow, two dispatches page work and four is an idle RTS. The band test still runs while idle. | `88:EBEF`, `88:EC15`, `88:EC2E`, `88:EC79`, `88:EC9B`, `82:839C` |
| Type 2 slot, D=$1D08 + $10*n for n=0..15 | +$03 | 1 | Even page offset. Zero begins the pair, two waits for the first page and four waits for the second. Reset on every band change. | `88:EC31`, `88:EC3E`, `88:EC61`, `88:EC9D` |
| Type 2 slot, D=$1D08 + $10*n for n=0..15 | +$04 | 1 | Current band. Four is an initialization sentinel. Zero means Y below $0300 and two means Y at least $0300. | `88:EBF3`, `88:EC0E`, `88:EC95` |
| Type 2 slot, D=$1D08 + $10*n for n=0..15 | +$05 | 1 | First the placement X low byte, then the previous Y band. The controller overwrites it before the first comparison. Do not treat +$05/$06 as an intact origin after dispatch. | `80:DD96`, `88:EC10`, `88:EC97` |
| Type 2 slot, D=$1D08 + $10*n for n=0..15 | +$06 | 1 | Placement X high five bits. This handler never uses them as its live X threshold. | `80:DD9D` |
| Type 2 slot, D=$1D08 + $10*n for n=0..15 | +$08 | 2 | Initial placement Y. Current band selection reads the player rather than this slot word. | `80:DD7E`, `80:DD84` |
| Type 2 slot, D=$1D08 + $10*n for n=0..15 | +$0A | 1 | Event ID. The dispatchers double $0D for directory byte offset $1A. | `80:DD8A`, `80:D3BD`, `80:D3DE` |
| Type 2 slot, D=$1D08 + $10*n for n=0..15 | +$0B | 1 | Raw parameter $00 copied by the loader and unused by this handler. | `80:DD90` |
| Type 2 slot, D=$1D08 + $10*n for n=0..15 | +$0C | 2 | Link to the claim byte in bank $7E. The rearming exit treats zero as unlinked. The shared clear leaves the word intact. | `80:DDA7`, `82:838B` |
| Type 2 slot, D=$1D08 + $10*n for n=0..15 | +$0E | 2 | Final word cleared on either retirement path. No other use is asserted for this event. | `82:839E` |
| Low WRAM | $0BAD | 2 | Unsigned integer player X in pixels. Two comparisons define the inclusive lower and exclusive upper X limits. | `88:EBF7`, `88:EBFA`, `88:EC03` |
| Low WRAM | $0BB0 | 2 | Unsigned integer player Y in pixels. Equality goes to the page band. | `88:EC89`, `88:EC8C` |
| Threshold in the default data bank | $86:E479 | 2 | Single little-endian word $0300. The code compares with X=0 before setting X to the second band value. | `80:801E`, `88:EC87`, `88:EC8C`, `88:EC91` |
| Low WRAM | $1F18 | 1 | Zero selects the ordinary small-event scan. Nonzero restricts the pass to slots with a negative first byte. | `80:D2A0`, `80:D2A3` |
| Low WRAM | $1F19 | 1 | A nonzero value bypasses the camera and background calls on this update path independently of the small-event gate. | `80:D285`, `80:D288` |
| Low WRAM | $1F2E | 2 | Optional source slot pointer consumed before background dispatch. A nonzero value may replace both coordinates. Its producer is outside this trace. | `80:D55F`, `80:D56E`, `80:D57C`, `80:D57F` |
| Low WRAM | $00C0 | 1 | Main-screen enable shadow copied to $212C. Mask $02 is cleared before the first page and set after the second wait. | `80:844D`, `80:844F`, `88:EC52`, `88:EC7D` |
| Low WRAM | $1F27 | 1 | Page busy byte. Both event waits require zero. The request writes six. The shared mode $06 completion uses a word clear beginning here, also affecting $1F28. | `80:E047`, `88:EC5A`, `88:EC72` |
| Background state at $1E88 | +$00 | 1 | Nonzero requests extra processing at $80:B5F4. Band zero increments this byte and hold mode clears it. | `88:EC29`, `80:DF0A`, `80:DF0E`, `80:E029` |
| Background state at $1E88 | +$01 | 1 | Mode at $1E89. Program-bank word table indexed by even byte offsets. This route uses $02 follow, $06 page and $0C hold. | `88:EC23`, `80:DF05`, `80:DF07`, `80:E023`, `80:E035`, `80:E041` |
| Background state at $1E88 | +$02 | 1 | Page substate, distinct from the event substate. Starting a page clears this byte. | `80:E044` |
| Background state at $1E88 | +$03 | 1 | Mode to resume after a page, saved only when the outgoing mode differs from $06. | `80:E03A`, `80:E03C` |
| Background state at $1E88 | +$05 | 2 | Integer background X at $1E8D. Initially zero and later $0100 for this request pair. Half-follow replaces it with a corrected target. | `88:EC45`, `88:EC65`, `88:EC6A`, `80:D56E`, `80:E0E7`, `80:DF60` |
| Background state at $1E88 | +$08 | 2 | Integer background Y at $1E90. The first page explicitly stores $0400. The second starts from the existing value. | `88:EC4B`, `80:D57C`, `80:E0F1`, `80:DFA5` |
| Background state at $1E88 | +$0A | 2 | Word offset added after logical division of camera X by two. Arithmetic wraps at 16 bits. | `80:E0E5` |
| Background state at $1E88 | +$0C | 2 | Word offset added after logical division of camera Y by two. | `80:E0EF` |
| Background state at $1E88 | +$12 | 1 | At $1E9A, zero permits the previous-coordinate snapshot. Hold sets this to $0C and the half-follow event branch clears it. | `88:EC26`, `80:DEF9`, `80:DEFB`, `80:E026` |
| Background state at $1E88 | +$22 | 2 | Snapshot of X used when correcting the half-speed target. | `80:DEFF`, `80:DF42`, `80:DF5B`, `80:DF7D` |
| Background state at $1E88 | +$24 | 2 | Snapshot of Y used for the corresponding vertical correction. | `80:DF03`, `80:DF87`, `80:DFA0`, `80:DFC2` |
| Low WRAM | $00B8 | 4 | Published background X and Y words, in that order. | `80:DF13`, `80:DF18` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `85:82CE` | `D4 94` | `85` | `85:94D4` | `80:DB9D` | Stage 06 source stream. The two-byte pointer is selected with DB=$85 and X=$0C. |
| `80:DD67` | `AC 82 82` | encoded | `82:82AC` | `80:DD66` | Allocator call with type 2 selecting byte offset four. |
| `82:82B5` | `07 83` | `82` | `82:8307` | `82:82AE` | Third allocator word selects the small-slot search. |
| `80:D291` | `F1 DE` | `80` | `80:DEF1` | `80:D290` | Background mode call before the ordinary or restricted type 2 pass. |
| `80:D2AB` | `B1 D3` | `80` | `80:D3B1` | `80:D2AA` | Normal small-slot scan when $1F18 is clear. |
| `80:D2A6` | `D2 D3` | `80` | `80:D3D2` | `80:D2A5` | Restricted pass when the gate is set. |
| `80:F5CA` | `37 F6` | `80` | `80:F637` | `80:D3C1` | Selector $0D uses directory $80:F5B0 plus $1A. The restricted call at $80:D3E2 reads the same directory. |
| `80:F638` | `E7 EB 88` | encoded | `88:EBE7` | `80:F637` | The three-byte JSL operand in the five-byte event veneer. |
| `88:EC00` | `98 83 82` | encoded | `82:8398` | `88:EBFF` | High-X exit consumes the placement by leaving it claimed. |
| `88:EC09` | `87 83 82` | encoded | `82:8387` | `88:EC08` | Low-X exit releases the placement when a link exists. |
| `88:EC13` | `85 EC` | `88` | `88:EC85` | `88:EC12` | Y-band classification precedes every in-range action. |
| `88:EC1B` | `21 EC` | `88` | `88:EC21` | `88:EC17` | Action $00, half-speed mode. |
| `88:EC1D` | `31 EC` | `88` | `88:EC31` | `88:EC17` | Action $02, second-level page dispatcher. |
| `88:EC1F` | `59 EC` | `88` | `88:EC59` | `88:EC17` | Action $04, the same RTS reached after the first page request. |
| `88:EC36` | `3C EC` | `88` | `88:EC3C` | `88:EC33` | Page substate $00 starts the first transition. |
| `88:EC38` | `5A EC` | `88` | `88:EC5A` | `88:EC33` | Page substate $02 polls then requests the second transition. |
| `88:EC3A` | `72 EC` | `88` | `88:EC72` | `88:EC33` | Page substate $04 polls then enters hold. |
| `88:EC56` | `2E E0 80` | encoded | `80:E02E` | `88:EC55` | First page request from X zero and Y $0400. |
| `88:EC6E` | `2E E0 80` | encoded | `80:E02E` | `88:EC6D` | Second page request after setting X to $0100. |
| `88:EC81` | `1E E0 80` | encoded | `80:E01E` | `88:EC80` | Hold after the second wait completes. |
| `80:E02F` | `32 E0` | `80` | `80:E032` | `80:E02E` | Local mode-setting call in the long service. |
| `80:DF20` | `39 DF` | `80` | `80:DF39` | `80:DF07` | Background mode $02 computes and corrects both half-speed axes. |
| `80:DF24` | `F0 DF` | `80` | `80:DFF0` | `80:DF07` | Background mode $06 selects page movement. |
| `80:DF2A` | `38 DF` | `80` | `80:DF38` | `80:DF07` | Background mode $0C returns without changing coordinates. |
| `80:DF3A` | `EA E0` | `80` | `80:E0EA` | `80:DF39` | Compute the half-speed Y target. |
| `80:DF3D` | `E0 E0` | `80` | `80:E0E0` | `80:DF3C` | Compute the half-speed X target. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `86:E479` | `036479` | `88:EC8C` | 1 | 2 | 2 | 2 | Stage 06 vertical split at world player Y 768. X is the zero byte index. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:801B

Identify the default data bank used by stage-table reads.

```asm
; Source    M   X   Instruction       Interpretation
80:801B   8   8   LDA #$86          ; The initialization path selects bank $86.
80:801D   8   8   PHA
80:801E   8   8   PLB               ; Load DB from the pushed byte. The threshold lookup later uses absolute indexed addressing, so its bank comes from DB.
```

### 80:844D

Trace the screen-enable shadow to the display registers.

```asm
; Source    M   X   Instruction       Interpretation
80:844D   8   8   LDA $C0           ; Read the main-screen shadow on the zero-direct-page path.
80:844F   8   8   STA $212C         ; Write $212C. Bit 1 controls the BG2 contribution to the main screen.
80:8452   8   8   LDA $C1
80:8454   8   8   STA $212D         ; The separate subscreen shadow is written to $212D. This event changes only the main-screen bit.
80:8457   8   8   RTS
```

### 80:DB92

Locate stage 06 in the event stream directory.

```asm
; Source    M   X   Instruction       Interpretation
80:DB92   8   8   LDA #$85          ; The builder selects the ROM stream bank after SEP #$30 at $80:DB90.
80:DB94   8   8   PHA
80:DB95   8   8   PLB               ; Use DB=$85 for the stage pointer read.
80:DB96   8   8   LDA $1F7A         ; Read the stage number.
80:DB99   8   8   ASL A             ; Scale the stage by two, giving $0C for the power plant.
80:DB9A   8   8   TAX
80:DB9B   8   8   REP #$20
80:DB9D  16   8   LDA $82C2,X       ; Read $94D4 from $85:82CE. The next word, $97B6, marks the following stream.
80:DBA0  16   8   STA $10           ; Initialize the ROM cursor.
80:DBA2  16   8   LDA #$F800
80:DBA5  16   8   STA $14           ; Initialize the per-column pointer cursor.
80:DBA7  16   8   LDA #$FA02
80:DBAA  16   8   STA $18           ; The five-byte placement array begins at offset $FA02. Index 40 maps to $FACA.
```

### 80:DD29

Qualify the Y coordinate of a candidate in the scanned column.

```asm
; Source    M   X   Instruction       Interpretation
80:DD29  16  16   LDA ($14),Y       ; With Y=1, read the 16-bit vertical coordinate from the five-byte record. This placement supplies $0280.
80:DD2B  16  16   SEC
80:DD2C  16  16   SBC $02           ; Subtract the current scan-strip top in word arithmetic.
80:DD2E  16  16   CMP $04
80:DD30  16  16   BCC $80:DD3C      ; Only a result strictly below the unsigned strip height admits the record. The column scan is separate from the later player position checks.
80:DD32  16  16   LDA $14
80:DD34  16  16   CLC
80:DD35  16  16   ADC #$0005        ; Otherwise advance by one five-byte record.
80:DD38  16  16   STA $14           ; Update the scan cursor.
80:DD3A  16  16   BRA $80:DD22      ; Retest the column end.
```

### 80:DD3C

Check the placement state and request the correct slot class after the camera scan admits its Y coordinate.

```asm
; Source    M   X   Instruction       Interpretation
80:DD3C  16  16   LDA ($14)
80:DD3E  16  16   AND #$00FF        ; Isolate record byte zero from the word read through the WRAM cursor.
80:DD41  16  16   BNE $80:DDAD      ; An already claimed entry cannot allocate again.
80:DD43  16  16   INY
80:DD44  16  16   INY
80:DD45  16  16   LDA ($14),Y       ; Read the bank-relative source pointer at record offset three.
80:DD47  16  16   STA $18           ; For stage 06 entry 40, this pointer is $960B.
80:DD49  16  16   PHB
80:DD4A  16  16   SEP #$20
80:DD4C   8  16   LDA #$85
80:DD4E   8  16   PHA
80:DD4F   8  16   PLB               ; Select bank $85 for the source.
80:DD50   8  16   SEP #$20
80:DD52   8  16   LDA ($18)
80:DD54   8  16   AND #$F8          ; The placement header $02 has a zero high-bit threshold.
80:DD56   8  16   CMP $1FFE
80:DD59   8  16   BEQ $80:DD5D      ; The threshold may equal the current value at $1FFE.
80:DD5B   8  16   BCS $80:DDAA      ; A strictly higher unsigned threshold rejects the placement.
80:DD5D   8  16   REP #$20
80:DD5F  16  16   LDA ($18)
80:DD61  16  16   AND #$000F        ; Mask the low nibble to select type 2.
80:DD64  16  16   ASL A             ; Double it to select allocator word offset four.
80:DD65  16  16   TAX
80:DD66  16  16   JSL $8282AC       ; Allocate a small slot. The return has M=8, X=16, with Z set on success.
```

### 80:DD6A

Claim the power-plant record and initialize its small slot.

```asm
; Source    M   X   Instruction       Interpretation
80:DD6A   8  16   BNE $80:DDAA      ; If the allocator failed, leave the source record unclaimed.
80:DD6C   8  16   SEP #$20
80:DD6E   8  16   PHB
80:DD6F   8  16   LDA #$7E
80:DD71   8  16   PHA
80:DD72   8  16   PLB               ; Select bank $7E for the claim.
80:DD73   8  16   LDA #$01
80:DD75   8  16   STA ($14)         ; Write state $01 at $7E:FACA for this placement.
80:DD77   8  16   PLB               ; Restore the source bank $85, whose low addresses mirror WRAM.
80:DD78   8  16   LDY #$0001
80:DD7B   8  16   LDA ($18),Y
80:DD7D   8  16   INY
80:DD7E   8  16   STA $0008,X       ; Fill slot +$08 from ROM record +1.
80:DD81   8  16   LDA ($18),Y
80:DD83   8  16   INY
80:DD84   8  16   STA $0009,X       ; Complete the Y word $0280, or 640 pixels.
80:DD87   8  16   LDA ($18),Y
80:DD89   8  16   INY
80:DD8A   8  16   STA $000A,X       ; Store selector $0D in +$0A.
80:DD8D   8  16   LDA ($18),Y
80:DD8F   8  16   INY
80:DD90   8  16   STA $000B,X       ; Store parameter zero in +$0B. The handler never reads that field.
80:DD93   8  16   LDA ($18),Y
80:DD95   8  16   INY
80:DD96   8  16   STA $0005,X       ; Write the low X byte, $C0, into +$05.
80:DD99   8  16   LDA ($18),Y
80:DD9B   8  16   AND #$1F          ; Strip the three packed flags from the high X byte $8B.
80:DD9D   8  16   STA $0006,X       ; Finish the X word $0BC0, or 3008 pixels.
80:DDA0   8  16   INC $0000,X       ; Increment the first byte of the vacant slot to one. Its phase byte remains zero.
80:DDA3   8  16   REP #$20
80:DDA5  16  16   LDA $14
80:DDA7  16  16   STA $000C,X       ; Attach the 16-bit placement address at +$0C so the low-X exit can release it.
```

### 82:82AC

Select a native slot pool.

```asm
; Source    M   X   Instruction       Interpretation
82:82AC  16  16   REP #$30          ; Use word A and index registers while scanning.
82:82AE  16  16   JMP ($82B1,X)     ; The type 2 entry is word $82:82B5 in the program-bank table.
```

### 82:8307

Scan sixteen small event slots in ascending order.

```asm
; Source    M   X   Instruction       Interpretation
82:8307  16  16   REP #$30
82:8309  16  16   LDX #$1D08        ; Start at the first candidate $1D08.
82:830C  16  16   LDA $0000,X       ; A free slot requires the entire word at +$00 to be zero.
82:830F  16  16   BEQ $82:833B      ; Branch to the success return, preserving X as the chosen base.
82:8311  16  16   TXA
82:8312  16  16   CLC
82:8313  16  16   ADC #$0010        ; Advance one 16-byte slot.
82:8316  16  16   TAX
82:8317  16  16   CPX #$1E08        ; Stop before $1E08, the exclusive bound.
82:831A  16  16   BCC $82:830C      ; Continue while X is below that limit.
82:831C  16  16   SEP #$20
82:831E   8  16   LDA #$01          ; Return byte one with Z clear when the pool is full.
82:8320   8  16   RTL
```

### 82:833B

Return a successful slot search.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Set M and Z while retaining the 16-bit index at the selected base.
82:833D   8  16   RTL
```

### 80:D285

Identify the update order and independent background gate.

```asm
; Source    M   X   Instruction       Interpretation
80:D285   8   8   LDX $1F19
80:D288   8   8   BNE $80:D293      ; A nonzero $1F19 skips the camera and background calls but still reaches the event-pass gates.
80:D28A   8   8   JSR $DDF1         ; Update the camera first.
80:D28D   8   8   JSR $D55D         ; Apply any pending background coordinate override before dispatching its mode.
80:D290   8   8   JSR $DEF1         ; The background pass runs before type 2 events, so a page request issued later cannot run in this earlier pass.
80:D293   8   8   LDX $1F17
80:D296   8   8   BEQ $80:D29D      ; Choose the intervening slot pass using $1F17.
80:D298   8   8   JSR $D380         ; Run the restricted intervening pass.
80:D29B   8   8   BRA $80:D2A0      ; Proceed to the independent small-slot gate at $D2A0.
```

### 80:D29D

Join the small-event gate from the other intervening pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D29D   8   8   JSR $D35B         ; After this pass, $1F18 selects the type 2 scan.
```

### 80:D2A0

Choose the restricted or normal event pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D2A0   8   8   LDX $1F18         ; Read the pass selector in the byte index register.
80:D2A3   8   8   BEQ $80:D2AA      ; Zero takes the normal scan.
80:D2A5   8   8   JSR $D3D2         ; Nonzero runs the negative-flag-only scan.
80:D2A8   8   8   BRA $80:D2AD      ; Skip the ordinary scan after the restricted one.
```

### 80:D2AA

Enter the ordinary event scan.

```asm
; Source    M   X   Instruction       Interpretation
80:D2AA   8   8   JSR $D3B1         ; Visit each slot whose first byte is nonzero.
```

### 80:D3B1

Run ordinary type 2 events from direct-page slots.

```asm
; Source    M   X   Instruction       Interpretation
80:D3B1   8   8   REP #$20
80:D3B3  16   8   LDA #$1D08        ; Start D at the small-slot pool.
80:D3B6  16   8   TCD               ; Install the current slot as direct page.
80:D3B7  16   8   SEP #$30          ; Use byte A and byte index registers for the handler call, including after either removal path.
80:D3B9   8   8   LDA $00
80:D3BB   8   8   BEQ $80:D3C4      ; Skip slots whose active byte is zero.
80:D3BD   8   8   LDA $0A           ; Read selector $0D from +$0A.
80:D3BF   8   8   ASL A             ; Double it to byte offset $1A.
80:D3C0   8   8   TAX
80:D3C1   8   8   JSR ($F5B0,X)     ; Read the program-bank word at $80:F5CA and call its veneer.
80:D3C4   8   8   REP #$21          ; Clear carry and widen A before advancing D.
80:D3C6  16   8   TDC
80:D3C7  16   8   ADC #$0010        ; Step to the next 16-byte record.
80:D3CA  16   8   CMP #$1E08
80:D3CD  16   8   BCC $80:D3B6      ; Loop while the calculated base remains below $1E08.
80:D3CF  16   8   SEP #$30          ; Return both widths to eight bits.
80:D3D1   8   8   RTS
```

### 80:D3D2

Show why a newly claimed slot does not run on the restricted pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D3D2   8   8   REP #$20
80:D3D4  16   8   LDA #$1D08        ; Use the same initial slot.
80:D3D7  16   8   TCD               ; Select the record through D.
80:D3D8  16   8   SEP #$30          ; Use byte widths for status and selector.
80:D3DA   8   8   LDA $00
80:D3DC   8   8   BPL $80:D3E5      ; A clear sign bit bypasses the call. A newly allocated $01 therefore skips this pass.
80:D3DE   8   8   LDA $0A
80:D3E0   8   8   ASL A             ; Scale the ID to a word index.
80:D3E1   8   8   TAX
80:D3E2   8   8   JSR ($F5B0,X)     ; The same table could dispatch $0D if an eligible slot carried it.
80:D3E5   8   8   REP #$21
80:D3E7  16   8   TDC
80:D3E8  16   8   ADC #$0010        ; Advance D by $10.
80:D3EB  16   8   CMP #$1E08
80:D3EE  16   8   BCC $80:D3D7      ; Repeat up to the same exclusive limit.
80:D3F0  16   8   SEP #$30          ; Restore byte widths.
80:D3F2   8   8   RTS
```

### 80:F637

Enter the power-plant handler through the event veneer.

```asm
; Source    M   X   Instruction       Interpretation
80:F637   8   8   JSL $88EBE7       ; JSL transfers control to bank $88 with D still pointing to the slot. The selector table itself is in bank $80.
80:F63B   8   8   RTS               ; RTS returns to the JSR dispatcher after the handler or either long removal tail returns.
```

### 88:EBE7

Initialize a distinct first-sample marker and reject the far side of the X interval.

```asm
; Source    M   X   Instruction       Interpretation
88:EBE7   8   8   LDX $01           ; The slot dispatcher entered with M=8, X=8 and D set to this 16-byte slot.
88:EBE9   8   8   BNE $88:EBF5      ; A nonzero phase skips the one-time initializer.
88:EBEB   8   8   INC $01           ; Advance +$01 from zero to one.
88:EBED   8   8   LDA #$04
88:EBEF   8   8   STA $02           ; Choose idle action $04 until the first Y comparison redirects it.
88:EBF1   8   8   LDA #$04
88:EBF3   8   8   STA $04           ; Seed band $04, which cannot equal either real band $00 or $02.
88:EBF5   8   8   REP #$20          ; Use a 16-bit accumulator for the two unsigned player X comparisons.
88:EBF7  16   8   LDA $0BAD         ; Read the integer X of the player from $0BA8+$05. The event origin is not the boundary.
88:EBFA  16   8   CMP #$0C20
88:EBFD  16   8   BCC $88:EC03      ; If X is below $0C20, check the left boundary.
88:EBFF  16   8   JML $828398       ; At X >= 3104 retire without releasing the placement byte. The long jump shares the veneer return address.
```

### 88:EC03

Check the inclusive left edge of the active interval.

```asm
; Source    M   X   Instruction       Interpretation
88:EC03  16   8   CMP #$0B00        ; Compare the same player X word against $0B00.
88:EC06  16   8   BCS $88:EC0C      ; At X >= 2816 continue sampling. The earlier comparison excludes X >= 3104.
88:EC08  16   8   JML $828387       ; X below 2816 releases the linked placement and then clears this slot.
```

### 88:EC0C

Resample the player band before dispatching the action on every in-range call.

```asm
; Source    M   X   Instruction       Interpretation
88:EC0C  16   8   SEP #$20          ; Restore byte A. X is still eight bits.
88:EC0E   8   8   LDA $04           ; Read the saved band.
88:EC10   8   8   STA $05           ; Overwrite +$05, formerly the placement X low byte, with the band from the preceding sample.
88:EC12   8   8   JSR $EC85         ; The Y test may replace the action and reset the page substate even during a wait.
88:EC15   8   8   LDX $02           ; Reload the action after the comparison.
88:EC17   8   8   JSR ($EC1B,X)     ; Use byte offsets $00, $02 or $04 into the three-word action table at $88:EC1B.
88:EC1A   8   8   RTL               ; Return to the bank $80 veneer after the selected subroutine finishes.
```

### 88:EC21

On entry to Y below 768, resume half-speed camera following.

```asm
; Source    M   X   Instruction       Interpretation
88:EC21   8   8   LDA #$02
88:EC23   8   8   STA $1E89         ; Select background mode $02.
88:EC26   8   8   STZ $1E9A         ; Clear the previous-coordinate snapshot inhibit byte.
88:EC29   8   8   INC $1E88         ; Increment the background processing flag as a byte, rather than forcing it to one.
88:EC2C   8   8   LDA #$04
88:EC2E   8   8   STA $02           ; Switch to idle. Neither the screen-enable shadow nor the page busy byte is restored on this branch.
88:EC30   8   8   RTS               ; Subsequent calls in the same band skip these writes.
```

### 88:EC31

For Y at or beyond 768 dispatch the page sequence.

```asm
; Source    M   X   Instruction       Interpretation
88:EC31   8   8   LDX $03           ; Load the page substate. A band change reset this to zero before the outer dispatch.
88:EC33   8   8   JMP ($EC36,X)     ; Indirect JMP uses one of three bank $88 words. Its destination returns to the original JSR at $88:EC17.
```

### 88:EC3C

Start the first page transition with BG2 hidden from the main screen.

```asm
; Source    M   X   Instruction       Interpretation
88:EC3C   8   8   LDA #$02
88:EC3E   8   8   STA $03           ; Advance to the first wait state $02.
88:EC40   8   8   REP #$20          ; Use two word writes for the starting coordinates.
88:EC42  16   8   LDA #$0000
88:EC45  16   8   STA $1E8D         ; Set background X to zero.
88:EC48  16   8   LDA #$0400
88:EC4B  16   8   STA $1E90         ; Set background Y to $0400, or 1024 pixels.
88:EC4E  16   8   SEP #$20          ; Return to byte A for the enable mask.
88:EC50   8   8   LDA #$02
88:EC52   8   8   TRB $00C0         ; TRB clears only bit 1 of $00C0. This is a shadow write, not an immediate update of $212C.
88:EC55   8   8   JSL $80E02E       ; Request page mode $06 without polling $1F27 first.
```

### 88:EC59

Return from the first request or an idle action.

```asm
; Source    M   X   Instruction       Interpretation
88:EC59   8   8   RTS               ; This single RTS is both the fall-through after the first request and the direct destination of action $04.
```

### 88:EC5A

Wait for the first page to finish, then start the second.

```asm
; Source    M   X   Instruction       Interpretation
88:EC5A   8   8   LDA $1F27         ; Read the shared byte at $1F27.
88:EC5D   8   8   BNE $88:EC71      ; While it is nonzero, return without altering the page coordinates.
88:EC5F   8   8   LDA #$04
88:EC61   8   8   STA $03           ; Advance to the second wait state $04.
88:EC63   8   8   LDA #$00
88:EC65   8   8   STA $1E8D         ; Set the low X byte to zero.
88:EC68   8   8   LDA #$01
88:EC6A   8   8   STA $1E8E         ; Set the high X byte to one. Only X is rewritten. With an uninterrupted first page the retained Y is $0400.
88:EC6D   8   8   JSL $80E02E       ; Start page mode again with background X now $0100.
88:EC71   8   8   RTS               ; Return to the outer action caller.
```

### 88:EC72

Finish the pair only when the second page has completed.

```asm
; Source    M   X   Instruction       Interpretation
88:EC72   8   8   LDA $1F27
88:EC75   8   8   BNE $88:EC84      ; Return while the page busy byte is nonzero.
88:EC77   8   8   LDA #$04
88:EC79   8   8   STA $02           ; Mark the event idle until the player changes bands again.
88:EC7B   8   8   LDA #$02
88:EC7D   8   8   TSB $00C0         ; TSB sets bit 1 of the main-screen shadow unconditionally, without saving its original value.
88:EC80   8   8   JSL $80E01E       ; Select hold mode $0C and stop the extra background pass.
88:EC84   8   8   RTS               ; The slot stays active and will check X and Y again.
```

### 88:EC85

Classify the current player Y without hysteresis.

```asm
; Source    M   X   Instruction       Interpretation
88:EC85   8   8   REP #$20          ; Compare words while keeping byte X.
88:EC87  16   8   LDX #$00          ; Start with index zero. The load of index two is after the comparison, so this routine uses just one threshold word.
88:EC89  16   8   LDA $0BB0         ; Read the integer Y of the player at $0BA8+$08.
88:EC8C  16   8   CMP $E479,X       ; With the ordinary DB=$86, read the little-endian value $0300 at $86:E479.
88:EC8F  16   8   BCC $88:EC93      ; Unsigned Y below 768 keeps the band zero.
88:EC91  16   8   LDX #$02          ; Equality and larger Y use band $02.
88:EC93  16   8   SEP #$20          ; Restore byte A before touching state bytes.
88:EC95   8   8   STX $04           ; Save this sample in +$04.
88:EC97   8   8   CPX $05           ; Compare against the snapshot at +$05.
88:EC99   8   8   BEQ $88:EC9F      ; An unchanged band preserves both action and page progress.
88:EC9B   8   8   STX $02           ; On change, dispatch the new band as the action in this same call.
88:EC9D   8   8   STZ $03           ; Restart its page substate at zero. No test prevents interruption of an existing page sequence.
88:EC9F   8   8   RTS
```

### 82:8387

Release the linked placement on the low-X exit.

```asm
; Source    M   X   Instruction       Interpretation
82:8387  16   8   SEP #$20          ; Select byte A before the WRAM record clear.
82:8389   8   8   REP #$10          ; Widen X to read the address stored in +$0C.
82:838B   8  16   LDX $0C
82:838D   8  16   BEQ $82:8398      ; A zero link bypasses the WRAM store but still retires the slot.
82:838F   8  16   PHB               ; Preserve the data bank before selecting WRAM.
82:8390   8  16   LDA #$7E
82:8392   8  16   PHA
82:8393   8  16   PLB               ; Use DB=$7E for the placement state byte.
82:8394   8  16   STZ $0000,X       ; Clear the state at the linked record, here $7E:FACA. A later eligible camera scan may allocate it again.
82:8397   8  16   PLB               ; Restore DB and fall through to the shared clear with M=8 and X=16.
```

### 82:8398

Clear the native event slot without changing the placement state.

```asm
; Source    M   X   Instruction       Interpretation
82:8398  16   8   REP #$20          ; The direct high-X path arrives with M=16 and X=8 as listed. The releasing path arrives with M=8 and X=16. REP widens A on either path.
82:839A  16   8   STZ $00           ; Clear occupancy and initialization phase together.
82:839C  16   8   STZ $02           ; Clear action and page substate together.
82:839E  16   8   STZ $0E           ; Clear the final slot word. Neither +$04 through +$0D nor the background state is cleared.
82:83A0  16   8   SEP #$20          ; Return to byte A. The dispatcher sets both widths before the next slot.
82:83A2   8   8   RTL               ; Return to the RTS in the event veneer.
```

### 80:D55D

Identify a competing source of background coordinates before the mode pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D55D   8   8   REP #$31          ; Widen A and the indices and clear carry.
80:D55F  16  16   LDX $1F2E         ; Read the optional 16-bit source address.
80:D562  16  16   BEQ $80:D582      ; Zero skips the coordinate writes.
80:D564  16  16   LDA $0012,X
80:D567  16  16   ADC $1E4D
80:D56A  16  16   SEC
80:D56B  16  16   SBC $0005,X
80:D56E  16  16   STA $1E8D         ; Write source +$12 plus camera X minus source +$05.
80:D571  16  16   LDA $0014,X
80:D574  16  16   CLC
80:D575  16  16   ADC $1E50
80:D578  16  16   SEC
80:D579  16  16   SBC $0008,X
80:D57C  16  16   STA $1E90         ; Write source +$14 plus camera Y minus source +$08.
80:D57F  16  16   STZ $1F2E         ; Consume the optional pointer as a word.
80:D582  16  16   SEP #$30          ; Return to byte widths before background dispatch.
80:D584   8   8   RTS
```

### 80:DEF1

Dispatch a background mode and publish the resulting coordinates.

```asm
; Source    M   X   Instruction       Interpretation
80:DEF1   8   8   PHP
80:DEF2   8   8   PHD
80:DEF3   8   8   REP #$20          ; Use M=16 for positions. The ordinary caller has byte indices, also evidenced by LDX #$02 at $80:E003.
80:DEF5  16   8   LDA #$1E88
80:DEF8  16   8   TCD               ; Set D to $1E88 for the background fields, independent of the type 2 slot D.
80:DEF9  16   8   LDX $12
80:DEFB  16   8   BNE $80:DF05      ; A nonzero +$12, corresponding to $1E9A, skips the coordinate snapshot.
80:DEFD  16   8   LDA $05
80:DEFF  16   8   STA $22           ; Keep the previous background X at +$22.
80:DF01  16   8   LDA $08
80:DF03  16   8   STA $24           ; Keep the previous background Y at +$24.
80:DF05  16   8   LDX $01           ; Read the mode from +$01, or $1E89.
80:DF07  16   8   JSR ($DF1E,X)     ; Mode $02 selects $DF39. The related page mode $06 and hold mode $0C use $DFF0 and $DF38.
80:DF0A  16   8   LDX $00
80:DF0C  16   8   BEQ $80:DF11      ; Skip the extra work if the background processing byte is zero.
80:DF0E  16   8   JSR $B5F4         ; Run the guarded background update helper. It saves and restores the processor status.
80:DF11  16   8   LDA $05
80:DF13  16   8   STA $00B8         ; Publish background X in the scroll shadow.
80:DF16  16   8   LDA $08
80:DF18  16   8   STA $00BA         ; Publish background Y in the scroll shadow.
80:DF1B  16   8   PLD               ; Restore caller D.
80:DF1C  16   8   PLP               ; Restore the caller widths.
```

### 80:DF1D

Return to the update loop.

```asm
; Source    M   X   Instruction       Interpretation
80:DF1D   8   8   RTS               ; The call at $D290 resumes with the original byte widths.
```

### 80:DF38

Hold the last page coordinates.

```asm
; Source    M   X   Instruction       Interpretation
80:DF38  16   8   RTS               ; Mode $0C returns immediately to the common publication path.
```

### 80:DF39

Calculate both half-speed targets, then correct a positive horizontal difference.

```asm
; Source    M   X   Instruction       Interpretation
80:DF39  16   8   JSR $E0EA         ; Compute half camera Y plus the vertical offset.
80:DF3C  16   8   JSR $E0E0         ; Compute half camera X plus the horizontal offset.
80:DF3F  16   8   SEC
80:DF40  16   8   LDA $05
80:DF42  16   8   SBC $22           ; Subtract the saved X to choose a correction.
80:DF44  16   8   BMI $80:DF64      ; A negative word difference takes the symmetric branch.
80:DF46  16   8   CMP #$0010
80:DF49  16   8   BMI $80:DF84      ; For a forward difference below 16, keep the calculated target.
80:DF4B  16   8   CMP #$0108
80:DF4E  16   8   BMI $80:DF5A      ; For differences 16 through 263, step 16 pixels from the saved X.
80:DF50  16   8   SEC
80:DF51  16   8   LDA $05
80:DF53  16   8   SBC #$0100
80:DF56  16   8   STA $05           ; Otherwise subtract one 256-pixel page from the target, not from the saved coordinate.
80:DF58  16   8   BRA $80:DF84      ; Continue with the vertical correction.
```

### 80:DF5A

Limit the positive X step in the middle range.

```asm
; Source    M   X   Instruction       Interpretation
80:DF5A  16   8   CLC
80:DF5B  16   8   LDA $22
80:DF5D  16   8   ADC #$0010        ; Add 16 to the previous background X.
80:DF60  16   8   STA $05           ; Replace the calculated target with that increment.
80:DF62  16   8   BRA $80:DF84      ; Continue with Y.
```

### 80:DF64

Correct a negative horizontal difference.

```asm
; Source    M   X   Instruction       Interpretation
80:DF64  16   8   EOR #$FFFF        ; Complement and increment to form the magnitude of the negative difference.
80:DF67  16   8   INC A
80:DF68  16   8   CMP #$0010
80:DF6B  16   8   BMI $80:DF84      ; Keep the target when the magnitude is less than 16.
80:DF6D  16   8   CMP #$0108
80:DF70  16   8   BMI $80:DF7C      ; For magnitudes 16 through 263, move left by 16.
80:DF72  16   8   CLC
80:DF73  16   8   LDA $05
80:DF75  16   8   ADC #$0100
80:DF78  16   8   STA $05           ; For a larger ordinary displacement, add one page to the target.
80:DF7A  16   8   BRA $80:DF84      ; Join the vertical correction.
```

### 80:DF7C

Limit the negative X step in the middle range.

```asm
; Source    M   X   Instruction       Interpretation
80:DF7C  16   8   SEC
80:DF7D  16   8   LDA $22
80:DF7F  16   8   SBC #$0010        ; Subtract 16 from the previous background X.
80:DF82  16   8   STA $05           ; Publish the corrected target in +$05.
```

### 80:DF84

Apply the same thresholds to positive vertical motion.

```asm
; Source    M   X   Instruction       Interpretation
80:DF84  16   8   SEC
80:DF85  16   8   LDA $08
80:DF87  16   8   SBC $24           ; Compare the calculated background Y with saved Y.
80:DF89  16   8   BMI $80:DFA9      ; Use the opposite branch when the wrapped difference is negative.
80:DF8B  16   8   CMP #$0010
80:DF8E  16   8   BMI $80:DFC9      ; Keep changes below 16.
80:DF90  16   8   CMP #$0108
80:DF93  16   8   BMI $80:DF9F      ; Limit changes from 16 through 263 to a 16-pixel step.
80:DF95  16   8   SEC
80:DF96  16   8   LDA $08
80:DF98  16   8   SBC #$0100
80:DF9B  16   8   STA $08           ; Subtract one page from the larger positive target.
80:DF9D  16   8   BRA $80:DFC9      ; Return through the shared RTS.
```

### 80:DF9F

Advance Y one step from the previous coordinate.

```asm
; Source    M   X   Instruction       Interpretation
80:DF9F  16   8   CLC
80:DFA0  16   8   LDA $24
80:DFA2  16   8   ADC #$0010        ; Add 16 to the snapshot.
80:DFA5  16   8   STA $08           ; Replace background Y.
80:DFA7  16   8   BRA $80:DFC9      ; Finish the mode.
```

### 80:DFA9

Correct the negative vertical difference.

```asm
; Source    M   X   Instruction       Interpretation
80:DFA9  16   8   EOR #$FFFF        ; Take the word magnitude by complementing and incrementing.
80:DFAC  16   8   INC A
80:DFAD  16   8   CMP #$0010
80:DFB0  16   8   BMI $80:DFC9      ; Leave a target less than 16 pixels away unchanged.
80:DFB2  16   8   CMP #$0108
80:DFB5  16   8   BMI $80:DFC1      ; For distances 16 through 263 use the negative step.
80:DFB7  16   8   CLC
80:DFB8  16   8   LDA $08
80:DFBA  16   8   ADC #$0100
80:DFBD  16   8   STA $08           ; Otherwise add a 256-pixel page to the target.
80:DFBF  16   8   BRA $80:DFC9      ; Return to the caller.
```

### 80:DFC1

Step upward in the middle range and finish the corrections.

```asm
; Source    M   X   Instruction       Interpretation
80:DFC1  16   8   SEC
80:DFC2  16   8   LDA $24
80:DFC4  16   8   SBC #$0010        ; Subtract 16 from saved background Y.
80:DFC7  16   8   STA $08           ; Store the limited Y.
80:DFC9  16   8   RTS               ; Return to the common background wrapper.
```

### 80:E01E

Enter hold mode once the final wait has completed.

```asm
; Source    M   X   Instruction       Interpretation
80:E01E   8   8   PHP
80:E01F   8   8   SEP #$20          ; Only byte writes are required.
80:E021   8   8   LDA #$0C
80:E023   8   8   STA $1E89         ; Set mode $0C, whose dispatch target immediately returns.
80:E026   8   8   STA $1E9A         ; Set $1E9A to the same nonzero value, suppressing the next snapshot.
80:E029   8   8   STZ $1E88         ; Clear the extra background processing byte.
80:E02C   8   8   PLP               ; Restore the status saved at entry.
```

### 80:E02D

Resume the final waiting action.

```asm
; Source    M   X   Instruction       Interpretation
80:E02D   8   8   RTL               ; Return long to $88:EC84.
```

### 80:E02E

Accept a long request to start a background page.

```asm
; Source    M   X   Instruction       Interpretation
80:E02E   8   8   JSR $E032         ; Call the local mode-setting service in bank $80.
80:E031   8   8   RTL               ; Return to the requesting event.
```

### 80:E032

Save a return mode and reset the page state machine.

```asm
; Source    M   X   Instruction       Interpretation
80:E032   8   8   PHP
80:E033   8   8   SEP #$30          ; Force both widths to eight bits for these fields.
80:E035   8   8   LDA $1E89
80:E038   8   8   CMP #$06
80:E03A   8   8   BEQ $80:E03F      ; When already in mode $06, preserve the earlier return mode.
80:E03C   8   8   STA $1E8B         ; Otherwise save the current mode at $1E8B.
80:E03F   8   8   LDA #$06
80:E041   8   8   STA $1E89         ; Select page mode $06.
80:E044   8   8   STZ $1E8A         ; Clear its substate, including on a repeated request.
80:E047   8   8   STA $1F27         ; Write $06 to the busy byte tested by both waits.
80:E04A   8   8   PLP               ; Restore the previous status.
```

### 80:E04B

Return to the long request wrapper.

```asm
; Source    M   X   Instruction       Interpretation
80:E04B   8   8   RTS               ; Both event requests entered with byte widths.
```

### 80:E0E0

Compute the half-speed horizontal target.

```asm
; Source    M   X   Instruction       Interpretation
80:E0E0  16   8   LDA $1E4D         ; Read integer camera X.
80:E0E3  16   8   LSR A             ; Logical right shift divides by two, discarding the low bit.
80:E0E4  16   8   CLC
80:E0E5  16   8   ADC $0A           ; Add the horizontal offset from background D+$0A with carry explicitly cleared.
80:E0E7  16   8   STA $05           ; Save the target before correction.
80:E0E9  16   8   RTS
```

### 80:E0EA

Compute the half-speed vertical target.

```asm
; Source    M   X   Instruction       Interpretation
80:E0EA  16   8   LDA $1E50         ; Read integer camera Y.
80:E0ED  16   8   LSR A             ; Divide by two with a logical shift.
80:E0EE  16   8   CLC
80:E0EF  16   8   ADC $0C           ; Add the background vertical offset at D+$0C.
80:E0F1  16   8   STA $08           ; Save the target before correction.
80:E0F3  16   8   RTS
```

## Sources

- `docs/levels/native-event-handlers-source.json`
- `docs/levels/type2-runtime-coverage.md`
- `docs/levels/x1-event-review.md`
- `docs/levels/x1-power-plant.md`
- `docs/levels/native-spatial-triggers.md`
- `docs/levels/entity-proximity-activation.md`
- `docs/parity/event-activation-source.json`
- `docs/parity/native-code/x1/x1-proximity.md`
- `XSharp.LevelSandbox/Assets/Levels/X1/06.xlevel`
- `ROMExporter/MegaEDX/MMXCoreLoader.cs`
- `tools/parity/test_x1_plant_pages.py`
- `tools/parity/test_x1_pool_transfers.py`
- `XSharp/Engine/Entities/Logical/BackgroundTransition.cs`
- `XSharp/Engine/Entities/Logical/BackgroundFollow.cs`
- `XSharp.Tests/X1BackgroundTransitionTests.cs`

## Open questions

- The CPU test runs the stage 06 map loader and directory scanner. It supplies camera (2752,625), player (2880,768), TM $17, BG2 already tracking at half the camera plus (0,384), and no earlier occupancy. The right edge claims $1D08 with rearm reference $7E:FACA. In M16/X8, X=0, DBR=$86, $88:EC8C reads 768 from $86:E479 (file $036479) as a word. Only the established player X window reaches the comparison. The selected poses are controlled inputs without a movie or continuous player route.
- Number the first request t0. At the post-event boundary +$02/$03 are 2/2 and the pending background position is (0,1024), yet $00B8/$00BA still show (1376,696). TM has changed to $15. A separate display pass consumes these shadows. At t1 the BG2 step puts Y at 1280. Further steps subtract 16. At t17 the background clears both bytes starting at $1F27 and publishes (0,1024). The event then requests (256,1024), reloads the busy byte to 6 and sets +$03 to 4. At t18 the second page reaches 1280. At t34 the shadow is (256,1024), TM is $17 and the controller selects hold. See x1-event-03 for the shared $80:DFF9 and $80:E008 blocks.
- Across t1..34 the native consumer $80:BA09 receives 34 queues of 160 bytes. Each contains four DMA requests of 64,64,8,8 bytes with VMAIN $80. At t1 their word addresses are $5B80,$5BA0,$5F80,$5FA0. At t18 the two pages exchange roles. At t35 there is no additional row. This counts CPU requests, excluding transfer timing and rendered frames.
- At either X 2816 or 3103, player Y 767 selects tracking, 768 starts the hidden rise and 767 on the next visit switches back before the busy test. The first rise step already changed Y to 1280. The mask stays hidden and the busy byte remains 6. A fresh 768 crossing restarts the rise. Moving to X 2815 or 3104 while waiting releases the slot without restoring TM. A new right-edge scan admits the marker again only after the left exit. Whether such interruptions occur on a particular input route remains unverified.
- The current MMXCoreLoader switch explicitly exports X1 level 6 type 2 ID $0D as env_background_transition. The package metadata identifies power_plant_background, X [2816,3104), Y 768, offset retained in the receiver, mode Half, vertical rising below the threshold on screen, pages (0,1024) and (256,1024), distance 256 and step 16. The metadata test compares these values with the ROM operands. X1PowerPlantBackgroundSwitchesOnFirstSampleAndKeepsTheMaskWhenInterrupted and X1PowerPlantBackgroundOnlyRearmsAtTheLeftExit exercise related managed states. The transfer queue and within-visit shadow vs pending distinction have no direct managed comparison here.
