# X1 — Stage Select cursor, confirmation and stage handoff

X1 USA 1.0, SHA-1 449a00631208fbcc8d58209e66d0d488674b7fb1. On the first visit to major state zero, $1F9B gates Stage Select. The selector processes horizontal movement and then vertical movement before newly pressed Y or B. Simultaneous direction and confirmation therefore uses the new cell. The 4 by 4 board has eight direct stage cells, three page controls, four center cells sharing a cached destination and one gated fortress cell. Owning all eight weapons seeds the fortress cursor without immediately changing the global stage to nine. Confirmation commits the stage before the exit countdown. The next major state checks the completion mask again to choose the introduction or direct preload. Byte immediates, explicit width resets and one-byte dispatch offsets support M8/X8. Program-bank pointers use $80. Data tables assume reset DBR $86.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Global WRAM | $00AC | 1 | High byte of port-one press edges. Bits 0,1,2,3 are right, left, down, up. Bits 6 and 7 are Y and B. | `80:BF4C`, `80:BF84`, `80:BE4F`, `80:BE56` |
| Global WRAM | $00D2 | 1 | Even major offset. Selector zero advances to setup two after the transition. | `80:953F`, `80:956F`, `80:BF37`, `80:BF3A` |
| Global WRAM | $00D3 | 1 | First-visit latch for major state zero. Setup reuses it for its own even offsets. | `80:9550`, `80:9554`, `80:BF3D`, `80:9589`, `80:95B0`, `80:95CC` |
| Global WRAM | $1F9B | 1 | Nonzero admits Stage Select on the first visit to major state zero. | `80:9562` |
| Global WRAM | $1F7A | 1 | Stage ID. Zero defaults to one on selector entry. Confirmation overwrites it before exit starts. | `80:BD15`, `80:BD1C`, `80:C059`, `80:95A9` |
| Global WRAM | $1F7B | 1 | Fortress progression byte added to nine. | `80:C0BF` |
| Weapon WRAM | $1F88 + 2*i | 1 | Bit 6 of each ordinary weapon high byte, i=0 through 7. | `80:C140`, `80:C143` |
| Selector D=$1E48 | +$01 | 1 | Even phase offset, 0 setup, 2 opening, 4 input, 6 exit. | `80:BCDE`, `80:BCF9`, `80:BE2E`, `80:C05C` |
| Selector D=$1E48 | +$02 | 1 | Even exit offset zero through $14. | `80:C060`, `80:BE6C`, `80:BE89`, `80:BED6`, `80:BF1A` |
| Selector D=$1E48 | +$03 | 1 | Current page. Zero permits confirmation of the cached center destination. | `80:BD0B`, `80:C08B`, `80:C257` |
| Selector D=$1E48 | +$04 | 1 | Column 0 through 3. Old value at +$22. | `80:BCD6`, `80:BD2C`, `80:BF69`, `80:BF7F`, `80:BFED` |
| Selector D=$1E48 | +$07 | 1 | Row 0 through 3. Old value at +$24. | `80:BCDA`, `80:BD31`, `80:BF9E`, `80:BFB4`, `80:BFE8` |
| Selector D=$1E48 | +$0A | 1 | Movement marker reset before processing input. | `80:BE4A`, `80:BFC8` |
| Selector D=$1E48 | +$0C | 1 | Countdown in phase visits, decremented before expiry tests. | `80:BE13`, `80:BE19`, `80:BE98`, `80:BEFD`, `80:BF22` |
| Selector D=$1E48 | +$0D | 1 | Permuted completion mask. All eight flags produce $FF. | `80:C13C`, `80:C14D`, `80:C184` |
| Selector D=$1E48 | +$0F | 1 | Opening counts down from seven, closing counts up from zero. | `80:BD09`, `80:BE26`, `80:BF07`, `80:BF31` |
| Selector D=$1E48 | +$15 | 1 | Local confirmation marker incremented after the stage store. | `80:BCFB`, `80:C062` |
| Selector D=$1E48 | +$1D | 1 | One-based destination retained on page controls, center cells and the locked fortress. Returning to page zero seeds one. | `80:BD25`, `80:BFDF`, `80:C034`, `80:C08F` |
| Selector D=$1E48 | +$1E | 1 | Fortress latch set only when all eight completion flags are present. | `80:BCFD`, `80:C18A`, `80:BD1F`, `80:BFDB`, `80:C0BB` |
| ROM bank $86 | $9B79 | 9 | Columns for stages 1 through 8 and the fortress, indexed by destination minus one. | `80:BD29` |
| ROM bank $86 | $9B82 | 9 | Rows by the same index. | `80:BD2E` |
| ROM bank $86 | $9B8B | 8 | Single-bit masks $01,$80,$04,$08,$10,$40,$20,$02 in weapon order. | `80:C14A` |
| ROM bank $86 | $9B93 | 16 | Row-major cells. $80 retains the cache. $09 requires the fortress latch. | `80:BFD2` |
| ROM bank $86 | $88C0 | 13 | Introduction eligibility for stages 0 through 12. | `80:95B6` |
| ROM bank $86 | $88CD | 9 | Index zero unused here, indices 1 through 8 supply successive powers of two. | `80:95C5` |
| WRAM bank $7F | $E000 | 512 | Backup of the work buffer during each of four exit pulses. | `80:BEB3`, `80:BEEA` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:9544` | `50 95` | `80` | `80:9550` | `80:9541` | Major offset zero selects the menu gate. |
| `80:9546` | `79 95` | `80` | `80:9579` | `80:9541` | Major offset two dispatches the selected stage setup. |
| `80:9577` | `D1 BC` | `80` | `80:BCD1` | `80:9576` | Both a nonzero initial route and later selector visits reach this tail jump. |
| `80:955A` | `55 DB` | `80` | `80:DB55` | `80:9559` | Word clear covering the menu record before the first visit. |
| `80:955D` | `CB 8B` | `80` | `80:8BCB` | `80:955C` | Reset the seven display headers. |
| `80:BCEF` | `F7 BC` | `80` | `80:BCF7` | `80:BCE0` | Initialize the controller. |
| `80:BCF1` | `16 BE` | `80` | `80:BE16` | `80:BCE0` | Advance the opening countdown. |
| `80:BCF3` | `4A BE` | `80` | `80:BE4A` | `80:BCE0` | Accept cursor and confirmation input. |
| `80:BCF5` | `68 BE` | `80` | `80:BE68` | `80:BCE0` | Advance the exit substate. |
| `80:BD10` | `3C C1` | `80` | `80:C13C` | `80:BD0F` | Form the selector flag mask and test for $FF. |
| `80:BE4D` | `4C BF` | `80` | `80:BF4C` | `80:BE4C` | Move on the current input before confirmation. |
| `80:BE5E` | `E8 BF` | `80` | `80:BFE8` | `80:BE5D` | Compute a word offset into the 16-cell table. |
| `80:BFE2` | `31 C2` | `80` | `80:C231` | `80:BFE1` | Test the completion bit of the cached destination. |
| `80:BFF4` | `14 C0` | `80` | `80:C014` | `80:BFF1` | Column 0, row 0. Choose page zero. |
| `80:BFF6` | `39 C0` | `80` | `80:C039` | `80:BFF1` | Column 1, row 0. Stage 1. |
| `80:BFF8` | `3D C0` | `80` | `80:C03D` | `80:BFF1` | Column 2, row 0. Stage 8. |
| `80:BFFA` | `65 C0` | `80` | `80:C065` | `80:BFF1` | Column 3, row 0. Choose page two. |
| `80:BFFC` | `41 C0` | `80` | `80:C041` | `80:BFF1` | Column 0, row 1. Stage 3. |
| `80:BFFE` | `8B C0` | `80` | `80:C08B` | `80:BFF1` | Column 1, row 1. Cached destination. |
| `80:C000` | `8B C0` | `80` | `80:C08B` | `80:BFF1` | Column 2, row 1. Cached destination. |
| `80:C002` | `45 C0` | `80` | `80:C045` | `80:BFF1` | Column 3, row 1. Stage 4. |
| `80:C004` | `49 C0` | `80` | `80:C049` | `80:BFF1` | Column 0, row 2. Stage 5. |
| `80:C006` | `8B C0` | `80` | `80:C08B` | `80:BFF1` | Column 1, row 2. Cached destination. |
| `80:C008` | `8B C0` | `80` | `80:C08B` | `80:BFF1` | Column 2, row 2. Cached destination. |
| `80:C00A` | `4D C0` | `80` | `80:C04D` | `80:BFF1` | Column 3, row 2. Stage 7. |
| `80:C00C` | `A0 C0` | `80` | `80:C0A0` | `80:BFF1` | Column 0, row 3. Choose page four. |
| `80:C00E` | `51 C0` | `80` | `80:C051` | `80:BFF1` | Column 1, row 3. Stage 6. |
| `80:C010` | `55 C0` | `80` | `80:C055` | `80:BFF1` | Column 2, row 3. Stage 2. |
| `80:C012` | `BB C0` | `80` | `80:C0BB` | `80:BFF1` | Column 3, row 3. Gated fortress destination. |
| `80:C0C6` | `59 C0` | `80` | `80:C059` | `80:C0C5` | The fortress route shares the stage store and exit marker. |
| `80:C01B` | `4A C2` | `80` | `80:C24A` | `80:C01A` | Save the old selector page and apply the incoming one. |
| `80:C06C` | `4A C2` | `80` | `80:C24A` | `80:C06B` | Save the old selector page and apply the incoming one. |
| `80:C0A7` | `4A C2` | `80` | `80:C24A` | `80:C0A6` | Save the old selector page and apply the incoming one. |
| `80:BE71` | `87 BE` | `80` | `80:BE87` | `80:BE6E` | Exit offset $00. Initialize. |
| `80:BE73` | `9B BE` | `80` | `80:BE9B` | `80:BE6E` | Exit offset $02. Wait then fill. |
| `80:BE75` | `D2 BE` | `80` | `80:BED2` | `80:BE6E` | Exit offset $04. Restore the buffer. |
| `80:BE77` | `9B BE` | `80` | `80:BE9B` | `80:BE6E` | Exit offset $06. Wait then fill. |
| `80:BE79` | `D2 BE` | `80` | `80:BED2` | `80:BE6E` | Exit offset $08. Restore the buffer. |
| `80:BE7B` | `9B BE` | `80` | `80:BE9B` | `80:BE6E` | Exit offset $0A. Wait then fill. |
| `80:BE7D` | `D2 BE` | `80` | `80:BED2` | `80:BE6E` | Exit offset $0C. Restore the buffer. |
| `80:BE7F` | `9B BE` | `80` | `80:BE9B` | `80:BE6E` | Exit offset $0E. Wait then fill. |
| `80:BE81` | `D2 BE` | `80` | `80:BED2` | `80:BE6E` | Exit offset $10. Restore the buffer. |
| `80:BE83` | `00 BF` | `80` | `80:BF00` | `80:BE6E` | Exit offset $12. Hold then start closing. |
| `80:BE85` | `1F BF` | `80` | `80:BF1F` | `80:BE6E` | Exit offset $14. Advance closing steps. |
| `80:958E` | `A6 95` | `80` | `80:95A6` | `80:958B` | Initial setup tests introduction eligibility. |
| `80:9590` | `21 97` | `80` | `80:9721` | `80:958B` | Offset two continues the ordinary introduction. |
| `80:95A4` | `1B 99` | `80` | `80:991B` | `80:958B` | Offset $16 starts preparation for the checkpoint path. |
| `80:95C0` | `01 A0` | `80` | `80:A001` | `80:95BF` | Recompute the ownership mask from bit 6 of the eight weapon high bytes. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:953F

Route the task by major state.

```asm
; Source    M   X   Instruction       Interpretation
80:953F   8   8   LDX $D2           ; D is zero before the selector saves it. The byte offset is already doubled.
80:9541   8   8   JMP ($9544,X)     ; The first two entries switch from selection to stage setup.
```

### 80:9550

Decide whether to enter the selector or initialize stage zero.

```asm
; Source    M   X   Instruction       Interpretation
80:9550   8   8   LDX $D3
80:9552   8   8   BNE $80:9576      ; A nonzero visit latch bypasses reset and the $1F9B test.
80:9554   8   8   INC $D3           ; Set the latch before setup.
80:9556   8   8   JSR $891B
80:9559   8   8   JSR $DB55         ; Clear $09D1 words starting at $0BA8, including the $1E48 selector record.
80:955C   8   8   JSR $8BCB         ; Clear the display headers, including $0AA1 used by $C13C.
80:955F   8   8   JSR $8A45
80:9562   8   8   LDA $1F9B         ; Test this route byte only on a fresh visit.
80:9565   8   8   BNE $80:9576      ; Nonzero enters the selector. Zero instead takes the stage-zero setup below.
80:9567   8   8   STZ $1F7A         ; Clear the stage and $1F99.
80:956A   8   8   STZ $1F99
80:956D   8   8   LDA #$02
80:956F   8   8   STA $D2           ; Set major offset two and clear the two local state bytes.
80:9571   8   8   STZ $D3
80:9573   8   8   STZ $D4
80:9575   8   8   RTS
```

### 80:9576

Enter Stage Select.

```asm
; Source    M   X   Instruction       Interpretation
80:9576   8   8   JMP $BCD1         ; The tail jump keeps the task return address.
```

### 80:BCD1

Switch direct page and snapshot the cursor.

```asm
; Source    M   X   Instruction       Interpretation
80:BCD1   8   8   PHD
80:BCD2   8   8   PEA $1E48         ; Set D to $1E48. The selector uses this record as direct page.
80:BCD5   8   8   PLD
80:BCD6   8   8   LDA $04
80:BCD8   8   8   STA $22           ; Save the previous column at +$22.
80:BCDA   8   8   LDA $07
80:BCDC   8   8   STA $24           ; Save the previous row at +$24.
80:BCDE   8   8   LDX $01
80:BCE0   8   8   JSR ($BCEF,X)     ; Use an even byte offset into four words.
80:BCE3   8   8   JSR $C262         ; Process pending selector work even on a phase change.
80:BCE6   8   8   PLD               ; Restore the caller direct page before the two shared updates.
80:BCE7   8   8   JSL $81808F
80:BCEB   8   8   JSR $D585
80:BCEE   8   8   RTS
```

### 80:BCF7

Initialize selector state and choose the first cell.

```asm
; Source    M   X   Instruction       Interpretation
80:BCF7   8   8   LDA #$02
80:BCF9   8   8   STA $01           ; Schedule opening.
80:BCFB   8   8   STZ $15           ; Reset the confirmation marker.
80:BCFD   8   8   STZ $1E           ; Clear the fortress latch before testing all eight flags.
80:BCFF   8   8   STZ $0E
80:BD01   8   8   STZ $18
80:BD03   8   8   STZ $16
80:BD05   8   8   STZ $17
80:BD07   8   8   LDA #$07
80:BD09   8   8   STA $0F           ; Opening starts at step seven.
80:BD0B   8   8   STZ $03           ; Page zero permits cached center confirmation.
80:BD0D   8   8   STZ $14
80:BD0F   8   8   JSR $C13C         ; Pack ownership flags into the permuted selector mask.
80:BD12   8   8   JSR $C1FF         ; Prepare display state.
80:BD15   8   8   LDA $1F7A
80:BD18   8   8   BNE $80:BD1F      ; Keep an existing nonzero stage.
80:BD1A   8   8   LDA #$01
80:BD1C   8   8   STA $1F7A         ; A zero stage defaults to one in global memory.
80:BD1F   8   8   LDX $1E
80:BD21   8   8   BEQ $80:BD25      ; Use that stage unless the fortress latch is set.
80:BD23   8   8   LDA #$09          ; Override only the local destination with nine.
80:BD25   8   8   STA $1D           ; Keep the one-based destination. Subtract one for the coordinate lookup.
80:BD27   8   8   DEC A
80:BD28   8   8   TAX
80:BD29   8   8   LDA $9B79,X       ; Nine column entries indexed by destination minus one.
80:BD2C   8   8   STA $04
80:BD2E   8   8   LDA $9B82,X       ; Parallel row table at $86:9B82.
80:BD31   8   8   STA $07
```

### 80:C13C

Pack eight high-byte ownership flags and check the first display header.

```asm
; Source    M   X   Instruction       Interpretation
80:C13C   8   8   STZ $0D
80:C13E   8   8   LDX #$0E          ; Read offsets $0E,$0C,...,$00 at stride two.
80:C140   8   8   LDA $1F88,X
80:C143   8   8   AND #$40          ; Only bit 6 contributes.
80:C145   8   8   BEQ $80:C14F      ; Skip unowned entries.
80:C147   8   8   TXA
80:C148   8   8   LSR A             ; Divide the even offset by two to obtain a mask index.
80:C149   8   8   TAY
80:C14A   8   8   LDA $9B8B,Y
80:C14D   8   8   TSB $0D           ; OR the permuted single-bit mask into +$0D.
80:C14F   8   8   DEX
80:C150   8   8   DEX
80:C151   8   8   BPL $80:C140      ; Stop after offset zero underflows.
80:C153   8   8   LDX #$00          ; Start with X zero.
80:C155   8   8   LDA $0AA1,X
80:C158   8   8   BEQ $80:C160      ; An empty header admits initialization.
80:C15A   8   8   TXA
80:C15B   8   8   CLC
80:C15C   8   8   ADC #$07
80:C15E   8   8   BRA $80:C155      ; The addition changes A only. No TAX precedes the reread of the same header.
```

### 80:C160

Install the first header and compute the fortress latch.

```asm
; Source    M   X   Instruction       Interpretation
80:C160   8   8   INC $0AA1         ; Mark the first entry active.
80:C163   8   8   LDA #$44
80:C165   8   8   STA $0AA2,X
80:C168   8   8   LDA #$26
80:C16A   8   8   STA $0AA3,X
80:C16D   8   8   LDA #$D2
80:C16F   8   8   STA $0AA4,X
80:C172   8   8   LDA #$0A
80:C174   8   8   STA $0AA5,X
80:C177   8   8   LDA #$00
80:C179   8   8   STA $0AA6,X
80:C17C   8   8   LDA #$86
80:C17E   8   8   STA $0AA7,X       ; Finish the contiguous header.
80:C181   8   8   STZ $0B22
80:C184   8   8   LDA $0D
80:C186   8   8   CMP #$FF
80:C188   8   8   BNE $80:C18C      ; Anything short of $FF leaves the fortress locked.
80:C18A   8   8   INC $1E           ; Increment the zero-initialized byte at +$1E.
80:C18C   8   8   RTS
```

### 80:BE0C

Finish initialization with a three-visit timer.

```asm
; Source    M   X   Instruction       Interpretation
80:BE0C   8   8   LDA #$07
80:BE0E   8   8   STA $00C0
80:BE11   8   8   LDA #$03
80:BE13   8   8   STA $0C           ; The first decrement occurs in the opening phase.
80:BE15   8   8   RTS
```

### 80:BE16

Count down opening steps.

```asm
; Source    M   X   Instruction       Interpretation
80:BE16   8   8   JSR $C18D
80:BE19   8   8   DEC $0C           ; Decrement before testing expiry.
80:BE1B   8   8   BNE $80:BE49      ; A nonzero timer returns immediately.
80:BE1D   8   8   LDA #$03
80:BE1F   8   8   STA $0C           ; Reload three.
80:BE21   8   8   LDA $0F
80:BE23   8   8   BEQ $80:BE2C      ; A preexisting zero step ends opening.
80:BE25   8   8   DEC A
80:BE26   8   8   STA $0F           ; Otherwise decrement the step and apply it.
80:BE28   8   8   JSR $C2FF
80:BE2B   8   8   RTS
```

### 80:BE2C

Enable input after the final zero-step interval.

```asm
; Source    M   X   Instruction       Interpretation
80:BE2C   8   8   LDA #$04
80:BE2E   8   8   STA $01           ; Seven decrements and a final zero test take eight groups of three opening visits.
80:BE30   8   8   LDA #$17
80:BE32   8   8   STA $00C0         ; Change the display mask.
80:BE35   8   8   LDX $10
80:BE37   8   8   STZ $0AA1,X       ; Clear four headers identified by +$10 through +$13.
80:BE3A   8   8   LDX $11
80:BE3C   8   8   STZ $0AA1,X
80:BE3F   8   8   LDX $12
80:BE41   8   8   STZ $0AA1,X
80:BE44   8   8   LDX $13
80:BE46   8   8   STZ $0AA1,X
80:BE49   8   8   RTS               ; Also reached by non-expired visits.
```

### 80:BE4A

Move before checking newly pressed button bits.

```asm
; Source    M   X   Instruction       Interpretation
80:BE4A   8   8   STZ $0A           ; Start with no recorded movement.
80:BE4C   8   8   JSR $BF4C         ; Both axes can change in this call.
80:BE4F   8   8   LDA $00AC         ; $00AC is the high byte of the press word stored at $80:81C2.
80:BE52   8   8   AND #$40
80:BE54   8   8   BNE $80:BE5D      ; Y ($40) confirms without testing B.
80:BE56   8   8   LDA $00AC
80:BE59   8   8   AND #$80
80:BE5B   8   8   BEQ $80:BE60      ; If B ($80) is also clear skip confirmation. Start alone is insufficient.
80:BE5D   8   8   JSR $BFE8         ; Dispatch once from the new cell even if both confirmation bits are set.
80:BE60   8   8   JSR $C0C9         ; Follow with movement-dependent work, including on a confirmation visit.
80:BE63   8   8   JSL $818000       ; Update the associated controller.
80:BE67   8   8   RTS
```

### 80:BF4C

Right takes priority over left and wraps modulo four.

```asm
; Source    M   X   Instruction       Interpretation
80:BF4C   8   8   LDA $00AC
80:BF4F   8   8   BIT #$03
80:BF51   8   8   BEQ $80:BF84      ; Without a horizontal edge go straight to the vertical mask with the input still in A.
80:BF53   8   8   AND #$01
80:BF55   8   8   BEQ $80:BF6D      ; Bit 0 clear selects left when bit 1 was pressed.
80:BF57   8   8   LDA $04
80:BF59   8   8   INC A
80:BF5A   8   8   AND #$03          ; Wrap the incremented column to 0 through 3.
80:BF5C   8   8   CMP #$02
80:BF5E   8   8   BNE $80:BF69      ; Adjust only when reaching column two.
80:BF60   8   8   LDX $07
80:BF62   8   8   BEQ $80:BF69      ; Top row keeps column two.
80:BF64   8   8   CPX #$03
80:BF66   8   8   BEQ $80:BF69      ; Bottom row also keeps it.
80:BF68   8   8   INC A             ; Middle rows skip from column one to column three.
80:BF69   8   8   STA $04           ; Commit horizontal movement first.
80:BF6B   8   8   BRA $80:BF81
```

### 80:BF6D

Apply the opposite horizontal adjustment.

```asm
; Source    M   X   Instruction       Interpretation
80:BF6D   8   8   LDA $04
80:BF6F   8   8   DEC A
80:BF70   8   8   AND #$03          ; Decrement wraps from zero to three.
80:BF72   8   8   CMP #$01
80:BF74   8   8   BNE $80:BF7F      ; Only a candidate column of one needs row checks.
80:BF76   8   8   LDX $07
80:BF78   8   8   BEQ $80:BF7F
80:BF7A   8   8   CPX #$03
80:BF7C   8   8   BEQ $80:BF7F      ; Outer rows keep column one.
80:BF7E   8   8   DEC A             ; Middle rows decrement once more to zero.
80:BF7F   8   8   STA $04
```

### 80:BF81

Up takes priority over down using the current column.

```asm
; Source    M   X   Instruction       Interpretation
80:BF81   8   8   LDA $00AC         ; Reload the edge byte after horizontal movement.
80:BF84   8   8   AND #$0C
80:BF86   8   8   BEQ $80:BFB6      ; Neither vertical bit set skips to comparison.
80:BF88   8   8   AND #$08
80:BF8A   8   8   BEQ $80:BFA2      ; Bit 3 clear selects down when bit 2 was pressed.
80:BF8C   8   8   LDA $07
80:BF8E   8   8   DEC A
80:BF8F   8   8   AND #$03          ; Wrap the decremented row.
80:BF91   8   8   CMP #$01
80:BF93   8   8   BNE $80:BF9E      ; Only a candidate row of one needs column checks.
80:BF95   8   8   LDX $04           ; Read the already updated column on diagonal input.
80:BF97   8   8   BEQ $80:BF9E
80:BF99   8   8   CPX #$03
80:BF9B   8   8   BEQ $80:BF9E
80:BF9D   8   8   DEC A             ; Interior columns skip from row two to row zero.
80:BF9E   8   8   STA $07           ; Commit the row before comparing.
80:BFA0   8   8   BRA $80:BFB6
```

### 80:BFA2

Finish downward motion and update the destination cache.

```asm
; Source    M   X   Instruction       Interpretation
80:BFA2   8   8   LDA $07
80:BFA4   8   8   INC A
80:BFA5   8   8   AND #$03          ; Wrap the incremented row.
80:BFA7   8   8   CMP #$02
80:BFA9   8   8   BNE $80:BFB4      ; Only a candidate row of two can need correction.
80:BFAB   8   8   LDX $04
80:BFAD   8   8   BEQ $80:BFB4
80:BFAF   8   8   CPX #$03
80:BFB1   8   8   BEQ $80:BFB4
80:BFB3   8   8   INC A             ; Interior columns advance again to row three.
80:BFB4   8   8   STA $07
80:BFB6   8   8   LDA $04
80:BFB8   8   8   CMP $22
80:BFBA   8   8   BNE $80:BFC2      ; A changed column takes the update path immediately.
80:BFBC   8   8   LDA $07
80:BFBE   8   8   CMP $24
80:BFC0   8   8   BEQ $80:BFE1      ; Unchanged coordinates keep the cache and skip the movement event.
80:BFC2   8   8   LDA #$2C
80:BFC4   8   8   JSL $8088CD
80:BFC8   8   8   INC $0A           ; Mark this visit as moved.
80:BFCA   8   8   LDA $07
80:BFCC   8   8   ASL A
80:BFCD   8   8   ASL A
80:BFCE   8   8   CLC
80:BFCF   8   8   ADC $04           ; Form 4 * row + column.
80:BFD1   8   8   TAX
80:BFD2   8   8   LDA $9B93,X       ; Read one byte per cell, separately from the confirmation table.
80:BFD5   8   8   BMI $80:BFE1      ; Negative entries preserve the previous destination.
80:BFD7   8   8   CMP #$09
80:BFD9   8   8   BNE $80:BFDF      ; All eight ordinary destinations update the cache.
80:BFDB   8   8   LDX $1E
80:BFDD   8   8   BEQ $80:BFE1      ; A locked fortress cell preserves it.
80:BFDF   8   8   STA $1D           ; Store the new destination at +$1D.
80:BFE1   8   8   JSR $C231         ; Reevaluate the completion indicator.
80:BFE4   8   8   JSR $C18D         ; Refresh the selector state even on a stationary visit.
80:BFE7   8   8   RTS
```

### 80:C231

Compute the ordinary completed-stage indicator.

```asm
; Source    M   X   Instruction       Interpretation
80:C231   8   8   STZ $0E           ; Clear the indicator before testing the page.
80:C233   8   8   LDA $03
80:C235   8   8   BNE $80:C249      ; Only page zero can set it.
80:C237   8   8   LDX $1D
80:C239   8   8   CPX #$09
80:C23B   8   8   BEQ $80:C249      ; The fortress has no ordinary completion bit.
80:C23D   8   8   DEX
80:C23E   8   8   LDA $9B8B,X       ; Use destination minus one to retrieve the permuted bit.
80:C241   8   8   AND $0D
80:C243   8   8   BEQ $80:C249      ; Missing ownership leaves the indicator zero.
80:C245   8   8   LDA #$10
80:C247   8   8   STA $0E           ; Set +$0E to $10 for a completed ordinary stage.
80:C249   8   8   RTS
```

### 80:BFE8

Dispatch by the post-movement cell.

```asm
; Source    M   X   Instruction       Interpretation
80:BFE8   8   8   LDA $07
80:BFEA   8   8   ASL A
80:BFEB   8   8   ASL A
80:BFEC   8   8   CLC
80:BFED   8   8   ADC $04           ; Each row contains four columns.
80:BFEF   8   8   ASL A             ; Double the cell number. Word offsets are $00 through $1E.
80:BFF0   8   8   TAX
80:BFF1   8   8   JMP ($BFF4,X)     ; Jump through the program-bank table. The chosen handler returns to $80:BE60 via the earlier JSR.
```

### 80:C014

Top-left control selects page zero.

```asm
; Source    M   X   Instruction       Interpretation
80:C014   8   8   LDA #$00
80:C016   8   8   CMP $03
80:C018   8   8   BEQ $80:C038      ; No work when this page is already active.
80:C01A   8   8   JSR $C24A         ; Switch pages and save the outgoing page.
80:C01D   8   8   JSR $8100         ; Yield through the task scheduler.
80:C020   8   8   LDY #$14
80:C022   8   8   JSL $808BE4
80:C026   8   8   LDY #$CE
80:C028   8   8   JSL $828011
80:C02C   8   8   LDA #$27
80:C02E   8   8   JSL $8088CD
80:C032   8   8   LDA #$01
80:C034   8   8   STA $1D           ; Returning to page zero resets the cache to one.
80:C036   8   8   INC $18           ; Request a common update.
80:C038   8   8   RTS
```

### 80:C039

Confirm ordinary stage 1.

```asm
; Source    M   X   Instruction       Interpretation
80:C039   8   8   LDA #$01          ; Supply stage 1 directly, irrespective of the cache.
80:C03B   8   8   BRA $80:C059      ; Join the confirmation stores.
```

### 80:C03D

Confirm ordinary stage 8.

```asm
; Source    M   X   Instruction       Interpretation
80:C03D   8   8   LDA #$08          ; Supply stage 8 directly, irrespective of the cache.
80:C03F   8   8   BRA $80:C059      ; Join the confirmation stores.
```

### 80:C041

Confirm ordinary stage 3.

```asm
; Source    M   X   Instruction       Interpretation
80:C041   8   8   LDA #$03          ; Supply stage 3 directly, irrespective of the cache.
80:C043   8   8   BRA $80:C059      ; Join the confirmation stores.
```

### 80:C045

Confirm ordinary stage 4.

```asm
; Source    M   X   Instruction       Interpretation
80:C045   8   8   LDA #$04          ; Supply stage 4 directly, irrespective of the cache.
80:C047   8   8   BRA $80:C059      ; Join the confirmation stores.
```

### 80:C049

Confirm ordinary stage 5.

```asm
; Source    M   X   Instruction       Interpretation
80:C049   8   8   LDA #$05          ; Supply stage 5 directly, irrespective of the cache.
80:C04B   8   8   BRA $80:C059      ; Join the confirmation stores.
```

### 80:C04D

Confirm ordinary stage 7.

```asm
; Source    M   X   Instruction       Interpretation
80:C04D   8   8   LDA #$07          ; Supply stage 7 directly, irrespective of the cache.
80:C04F   8   8   BRA $80:C059      ; Join the confirmation stores.
```

### 80:C051

Confirm ordinary stage 6.

```asm
; Source    M   X   Instruction       Interpretation
80:C051   8   8   LDA #$06          ; Supply stage 6 directly, irrespective of the cache.
80:C053   8   8   BRA $80:C059      ; Join the confirmation stores.
```

### 80:C055

Confirm ordinary stage 2.

```asm
; Source    M   X   Instruction       Interpretation
80:C055   8   8   LDA #$02          ; Supply stage 2 directly, irrespective of the cache.
80:C057   8   8   BRA $80:C059      ; Join the confirmation stores.
```

### 80:C059

Commit the destination while deferring the major state change.

```asm
; Source    M   X   Instruction       Interpretation
80:C059   8   8   STA $1F7A         ; Store the new stage in global WRAM.
80:C05C   8   8   INC $01           ; Two increments change phase $04 to $06.
80:C05E   8   8   INC $01
80:C060   8   8   STZ $02           ; Start the exit at substate zero.
80:C062   8   8   INC $15           ; Increment the local confirmation marker while major state remains zero.
80:C064   8   8   RTS
```

### 80:C065

Top-right control selects page two.

```asm
; Source    M   X   Instruction       Interpretation
80:C065   8   8   LDA #$02
80:C067   8   8   CMP $03
80:C069   8   8   BEQ $80:C08A      ; Repeated confirmation of this page returns.
80:C06B   8   8   JSR $C24A         ; Pass two to the page swap.
80:C06E   8   8   JSR $8100
80:C071   8   8   LDY #$10
80:C073   8   8   JSL $808BE4
80:C077   8   8   REP #$10          ; Use a word index for the next request.
80:C079   8  16   LDY #$0190
80:C07C   8  16   JSL $828011
80:C080   8  16   SEP #$10          ; Restore byte indexes.
80:C082   8   8   LDA #$27
80:C084   8   8   JSL $8088CD
80:C088   8   8   INC $18           ; Set the deferred update marker.
80:C08A   8   8   RTS
```

### 80:C08B

Four central cells share the cache on page zero.

```asm
; Source    M   X   Instruction       Interpretation
80:C08B   8   8   LDA $03
80:C08D   8   8   BNE $80:C097      ; Other pages skip the stage stores.
80:C08F   8   8   LDA $1D           ; Use the destination retained from the last eligible cell.
80:C091   8   8   CMP #$09
80:C093   8   8   BEQ $80:C0BB      ; Nine still requires the fortress gate.
80:C095   8   8   BRA $80:C059      ; Otherwise commit the cached ordinary stage.
```

### 80:C097

The nonzero page path never commits a stage.

```asm
; Source    M   X   Instruction       Interpretation
80:C097   8   8   CMP #$06
80:C099   8   8   BNE $80:C09F      ; Other values return immediately.
80:C09B   8   8   LDA #$FF
80:C09D   8   8   BNE $80:C09F      ; For six the branch also targets the next RTS.
80:C09F   8   8   RTS
```

### 80:C0A0

Bottom-left control selects page four.

```asm
; Source    M   X   Instruction       Interpretation
80:C0A0   8   8   LDA #$04
80:C0A2   8   8   CMP $03
80:C0A4   8   8   BEQ $80:C0BA      ; No change if four is already active.
80:C0A6   8   8   JSR $C24A         ; Pass four to the common page swap.
80:C0A9   8   8   JSR $8100
80:C0AC   8   8   LDY #$12
80:C0AE   8   8   JSL $808BE4
80:C0B2   8   8   LDA #$27
80:C0B4   8   8   JSL $8088CD
80:C0B8   8   8   INC $18           ; Request the common update.
80:C0BA   8   8   RTS
```

### 80:C0BB

Check the fortress gate for direct and cached confirmation.

```asm
; Source    M   X   Instruction       Interpretation
80:C0BB   8   8   LDA $1E
80:C0BD   8   8   BEQ $80:C0C8      ; Locked returns without setting a stage or exit phase.
80:C0BF   8   8   LDA $1F7B         ; Load the progression byte.
80:C0C2   8   8   CLC
80:C0C3   8   8   ADC #$09          ; Add nine in byte mode with no range clamp.
80:C0C5   8   8   JMP $C059         ; Join ordinary stage commitment.
```

### 80:C0C8

Ignore a locked fortress confirmation.

```asm
; Source    M   X   Instruction       Interpretation
80:C0C8   8   8   RTS               ; Return to the same movement-dependent follow-up.
```

### 80:C24A

Switch pages without committing a stage.

```asm
; Source    M   X   Instruction       Interpretation
80:C24A   8   8   PHA               ; Keep the requested page across the first operation.
80:C24B   8   8   LDA $03
80:C24D   8   8   STA $14           ; Save the old page at +$14.
80:C24F   8   8   INC A
80:C250   8   8   ASL A
80:C251   8   8   TAY               ; First index is twice the outgoing page plus two.
80:C252   8   8   JSL $808BE4
80:C256   8   8   PLA
80:C257   8   8   STA $03           ; Install the saved incoming byte.
80:C259   8   8   ASL A
80:C25A   8   8   TAY
80:C25B   8   8   JSL $808BE4       ; Second index is twice the incoming page.
80:C25F   8   8   STZ $16           ; Clear the pending local marker.
80:C261   8   8   RTS
```

### 80:BE68

Advance the confirmed exit through a separate word table.

```asm
; Source    M   X   Instruction       Interpretation
80:BE68   8   8   JSL $818000       ; Run the associated controller before each substate.
80:BE6C   8   8   LDX $02           ; Use the even offset at +$02.
80:BE6E   8   8   JMP ($BE71,X)     ; Eleven table words cover $00 through $14.
```

### 80:BE87

Initialize the exit countdown.

```asm
; Source    M   X   Instruction       Interpretation
80:BE87   8   8   LDA #$02
80:BE89   8   8   STA $02           ; Select substate two.
80:BE8B   8   8   LDA #$2D
80:BE8D   8   8   JSL $8088CD
80:BE91   8   8   LDY #$04
80:BE93   8   8   JSR $8873         ; Request the transition before arming the timer.
80:BE96   8   8   LDA #$04
80:BE98   8   8   STA $0C           ; First delay is four exit visits.
80:BE9A   8   8   RTS
```

### 80:BE9B

Four substates share a countdown and temporary buffer fill.

```asm
; Source    M   X   Instruction       Interpretation
80:BE9B   8   8   DEC $0C
80:BE9D   8   8   BNE $80:BED1      ; Return on a nonzero remaining count.
80:BE9F   8   8   INC $02           ; Advance by two to the paired restore state.
80:BEA1   8   8   INC $02
80:BEA3   8   8   LDA #$01
80:BEA5   8   8   STA $0C           ; Leave one visit before restoration.
80:BEA7   8   8   PHB               ; Save the data bank across block moves.
80:BEA8   8   8   REP #$30
80:BEAA  16  16   LDA #$01FF
80:BEAD  16  16   LDX #$0300
80:BEB0  16  16   LDY #$E000
80:BEB3  16  16   MVN $00,$7F       ; Copy 512 bytes from $00:0300 to $7F:E000. A is the byte count minus one.
80:BEB6  16  16   LDA #$FFFF
80:BEB9  16  16   STA $000300       ; Seed the first word with all bits set.
80:BEBD  16  16   LDA #$01FE
80:BEC0  16  16   LDX #$0300
80:BEC3  16  16   LDY #$0301
80:BEC6  16  16   MVN $00,$00       ; Forward overlap propagates the first byte across the next 511 bytes.
80:BEC9  16  16   SEP #$30
80:BECB   8   8   PLB               ; Restore the original data bank.
80:BECC   8   8   LDA #$01
80:BECE   8   8   STA $00A1         ; Mark the buffer pending.
80:BED1   8   8   RTS
```

### 80:BED2

Restore the buffer and choose the next delay.

```asm
; Source    M   X   Instruction       Interpretation
80:BED2   8   8   DEC $0C
80:BED4   8   8   BNE $80:BEFF      ; The paired state normally enters with one remaining.
80:BED6   8   8   INC $02           ; Advance the exit substate before the threshold check.
80:BED8   8   8   INC $02
80:BEDA   8   8   LDA #$04
80:BEDC   8   8   STA $0C           ; Default delay is four.
80:BEDE   8   8   PHB
80:BEDF   8   8   REP #$30
80:BEE1  16  16   LDA #$01FF
80:BEE4  16  16   LDX #$E000
80:BEE7  16  16   LDY #$0300
80:BEEA  16  16   MVN $7F,$00       ; Restore all 512 bytes from $7F:E000 to $00:0300.
80:BEED  16  16   SEP #$30
80:BEEF   8   8   PLB               ; Restore the data bank after MVN.
80:BEF0   8   8   LDA #$01
80:BEF2   8   8   STA $00A1         ; Mark the restored buffer pending.
80:BEF5   8   8   LDA $02
80:BEF7   8   8   CMP #$12
80:BEF9   8   8   BCC $80:BEFF      ; The first three pairs retain the four-visit delay.
80:BEFB   8   8   LDA #$18
80:BEFD   8   8   STA $0C           ; After the fourth pair the new offset is $12. Wait 24 visits.
80:BEFF   8   8   RTS
```

### 80:BF00

After the hold prepare the closing countdown.

```asm
; Source    M   X   Instruction       Interpretation
80:BF00   8   8   JSR $C18D
80:BF03   8   8   DEC $0C
80:BF05   8   8   BNE $80:BF1E      ; Wait for the countdown to reach zero.
80:BF07   8   8   STZ $0F           ; Reset the closing step to zero.
80:BF09   8   8   JSR $C375
80:BF0C   8   8   LDA #$00
80:BF0E   8   8   JSR $C2FF         ; Apply the starting step.
80:BF11   8   8   LDA #$07
80:BF13   8   8   STA $00C0
80:BF16   8   8   LDA #$03
80:BF18   8   8   STA $0C           ; Arm the three-visit timer.
80:BF1A   8   8   INC $02           ; Advance by two to the last exit substate.
80:BF1C   8   8   INC $02
80:BF1E   8   8   RTS
```

### 80:BF1F

Repeat each closing step for three visits.

```asm
; Source    M   X   Instruction       Interpretation
80:BF1F   8   8   JSR $C18D
80:BF22   8   8   DEC $0C
80:BF24   8   8   BNE $80:BF4B      ; Nonzero countdown returns.
80:BF26   8   8   LDA #$03
80:BF28   8   8   STA $0C           ; Reload three even on the final visit.
80:BF2A   8   8   LDA $0F
80:BF2C   8   8   CMP #$07
80:BF2E   8   8   BCS $80:BF37      ; Only a step already at seven or higher completes the handoff.
80:BF30   8   8   INC A
80:BF31   8   8   STA $0F           ; Advance by one and process the new step.
80:BF33   8   8   JSR $C2FF
80:BF36   8   8   RTS
```

### 80:BF37

Leave Stage Select through the global task state.

```asm
; Source    M   X   Instruction       Interpretation
80:BF37   8   8   INC $00D2         ; Two absolute increments take $00D2 from zero to two with D still at $1E48.
80:BF3A   8   8   INC $00D2
80:BF3D   8   8   STZ $00D3         ; Reset the setup substate.
80:BF40   8   8   STZ $00D4         ; Clear the nested latch.
80:BF43   8   8   LDA #$17
80:BF45   8   8   STA $00C0
80:BF48   8   8   STZ $00B3         ; Clear the display shadow. No new stage lookup occurs here.
80:BF4B   8   8   RTS
```

### 80:9579

Dispatch the newly cleared setup substate.

```asm
; Source    M   X   Instruction       Interpretation
80:9579   8   8   REP #$20          ; Save two camera words before indexing.
80:957B  16   8   LDA $1E50
80:957E  16   8   STA $1E6C
80:9581  16   8   LDA $1E90
80:9584  16   8   STA $1EAC
80:9587  16   8   SEP #$20          ; Restore M8 for the byte-oriented setup handlers.
80:9589   8   8   LDX $D3
80:958B   8   8   JMP ($958E,X)     ; Offset zero starts the stage gate. Offset $16 leads toward checkpoint loading.
```

### 80:95A6

Handle stage zero or an introduction bypass.

```asm
; Source    M   X   Instruction       Interpretation
80:95A6   8   8   STZ $1FA0         ; Clear the setup marker.
80:95A9   8   8   LDX $1F7A
80:95AC   8   8   BNE $80:95B6      ; Only nonzero stages consult the eligibility table.
80:95AE   8   8   LDA #$16
80:95B0   8   8   STA $D3           ; Set the next setup offset to $16.
80:95B2   8   8   STA $1FA0         ; Mirror the same value into $1FA0.
80:95B5   8   8   RTS
```

### 80:95B6

Test ordinary stages against a fresh completion mask.

```asm
; Source    M   X   Instruction       Interpretation
80:95B6   8   8   LDA $88C0,X       ; The table at $86:88C0 contains one for stages 1 through 8 and zero for 0 and 9 through 12.
80:95B9   8   8   BEQ $80:95AE      ; Zero follows the $16 path.
80:95BB   8   8   CPX #$09
80:95BD   8   8   BCS $80:95AE      ; A second check excludes stages at least nine.
80:95BF   8   8   JSR $A001         ; Repack the eight ownership flags in stage order, distinct from selector display order.
80:95C2   8   8   LDX $1F7A         ; Reload the stage after the helper consumed X.
80:95C5   8   8   AND $88CD,X       ; The bit is one shifted left by stage minus one.
80:95C8   8   8   BNE $80:95AE      ; A completed ordinary stage follows the same $16 path as a fortress stage.
80:95CA   8   8   LDA #$02
80:95CC   8   8   STA $D3           ; Otherwise schedule introduction phase two before its remaining initialization.
```

## Sources

- `docs/parity/native-code/x1/x1-boot-scheduler.md`
- `docs/parity/native-code/x1/x1-interrupts.md`
- `docs/parity/native-code/x1/x1-checkpoint-loader.md`

## Open questions

- Static selector visits are not measured display frames. No live input or XSharp campaign comparison. The separate stage-end handler decides when to clear $D2 and $D3.
- The selector adds nine to $1F7B without a range guard. Values 0 through 3 give stages 9 through 12. The documented stage-end route handles value 4 separately. No claim that exceptional combinations reach confirmation.
- Setup assumes the normal cleared header at $0AA1. An occupied first header would cause the local loop to reread it without changing X. An actual gameplay stall was not established. The display requests and optional page contents are outside this trace.
