# X3 — Player palette selection, blink timing and descriptor writes

On the pinned X3 ROM, the selector loads the Zero program alone or loads the X program indexed by the raw weapon selection. Buster and Hyper Charge can then receive a second, overwriting program if all four chip bits are present. The ordinary and highlighted charge phases write to the same 16-word WRAM range via different offsets and different accumulator widths. The highlighted path clears $00A2 as part of a word store, then increments that word starting at $00A2, leaving its low byte at one. The ordinary path increments the preexisting byte. This is a CPU-side review only. $04:B6D6 and $01:804A/$01:805B execute from ROM. $00:8038..803B sets DBR to $06 at initialization. The directory and blink table use that bank under the normal player calling convention. $86 is its LoROM mirror. The descriptor source bank $0C is set explicitly by the loader.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player direct page ($09D8) | +$33 | 1 | Selected weapon byte, also read as absolute $0A0B. $00 selects Buster, $12 selects Hyper Charge. Ordinary special weapon byte offsets are $02 through $10 in steps of two. | `04:B0C5`, `04:B6DA` |
| Player direct page ($09D8) | +$B6 | 1 | Character selector, also absolute $0A8E. A nonzero value takes the separate Zero program. | `04:B6E0` |
| Player direct page ($09D8) | +$57 | 1 | Unsigned charge counter. The Buster selection path checks and clamps it at $C9 before choosing a blink pair. | `04:B0D5`, `04:B0DD` |
| Player direct page ($09D8) | +$58 | 1 | Charge phase. Selecting Hyper Charge clears it with the common blink fields. | `04:B0FB` |
| Player direct page ($09D8) | +$5A | 1 | Countdown in enabled blink-clock calls. Charge entry paths at $04:ABF5, $04:AC3F and $04:ACA9 seed 4, 2 and 1 respectively. Each applied program reloads 2. | `04:AA87`, `04:ADA4`, `04:AF17`, `04:AF1D`, `04:B0FF` |
| Player direct page ($09D8) | +$5B | 1 | Blink level. Any nonzero value runs the countdown. Zero bypasses the clock. | `04:AA85`, `04:ADA2`, `04:AF13`, `04:B0FD` |
| Player direct page ($09D8) | +$82 | 1 | Byte offset of the next program word in $06:B3B4. The pair base is $00, $04, $08 or $0C. Bit 1 distinguishes the nonzero word from the zero companion. | `04:AA89`, `04:AF1F`, `04:AF3C`, `04:AF40`, `04:B0D1`, `04:B0ED`, `04:B0F3`, `04:B101` |
| Player direct page ($09D8) | +$AC | 1 | Bit 7 inhibits the reviewed consumption reset. | `04:AD9E` |
| Player direct page ($09D8) | +$B7 | 1 | Saber stock. Selection logic can clear this byte or write $02 when choosing the third pair. | `04:B0CD`, `04:B0F7` |
| Absolute low WRAM | $1FD7 | 1 | All high-nibble chip bits must be set for the second resource load on selections $00 and $12. | `04:B70A` |
| Absolute low WRAM | $1FD1 | 1 | Bit 1 selects the arm-upgrade pair in the reviewed charge reconciliation. | `04:B0E4` |
| Absolute low WRAM | $1FB2 | 1 | Bit 7 takes priority over the arm-upgrade test when choosing the saber pair. | `04:B0DF` |
| Absolute low WRAM | $0004 | 1 | Saved selection across the base load. The selector masks the word read to retain only this byte. | `04:B6DD`, `04:B6F0`, `04:B701` |
| Absolute low WRAM | $0002 | 2 | Destination byte bias. Either zero, or low eight bits of twice the incoming X index with the high byte cleared. | `01:8050`, `01:8053`, `01:8056`, `01:8061`, `01:8064`, `01:8095` |
| Loader direct page ($0000) | +$00 | 2 | Remaining words in the current record. The loader initializes the upper byte once and processes a count of 1 through 255. Zero terminates the list. | `01:8079`, `01:8083`, `01:80AB` |
| Loader direct page ($0000) | +$10 | 2 | In-bank pointer loaded from DBR:$8180 + Y. Advances by four bytes per nonzero record. | `01:806E`, `01:8073`, `01:807F`, `01:8088`, `01:808E`, `01:809D` |
| Loader direct page ($0000) | +$14 | 3 | Long source pointer. Bytes +$14 and +$15 hold a little-endian record address and +$16 is fixed at bank $0C. Y is the byte offset within the source. | `01:8077`, `01:808A`, `01:80A2` |
| DBR $06 | $B3B4 | 16 | Four pairs of little-endian resource offsets. The first words are $0136, $0144, $013A and $0138. Each second word is zero. X addresses bytes, not words. | `04:AF23` |
| DBR $06 | $8180 + Y | 2 | Little-endian address of a descriptor list in the same data bank. Valid reviewed resources already use even byte offsets. | `01:806B`, `01:8070` |
| Descriptor pointed to by $10 | +$00 | 1 | Count of source words. If zero, only this terminator byte is consumed. | `01:807F`, `01:8081` |
| Descriptor pointed to by $10 | +$01 | 2 | Low and high bytes of the source address in bank $0C. | `01:8088`, `01:808A` |
| Descriptor pointed to by $10 | +$03 | 1 | Unsigned destination word index. It is doubled and then the optional byte bias is added. | `01:808E`, `01:8090`, `01:8093`, `01:8095` |
| Absolute low WRAM | $0420 | 32 | Player staging area for these programs. Relative to $0300, ordinary index $90 and highlighted index $80 plus 16 words both resolve to byte offset $0120. Each reviewed program has a single 16-word record. | `01:8095`, `01:80A4` |
| Absolute low WRAM | $00A1 | 1 | Written as one at each loader terminator. Both reviewed player paths subsequently clear it. | `01:80B3`, `04:B71C`, `04:AF2F` |
| Absolute low WRAM | $00A2 | 1 | Updated by byte INC on ordinary restore. Highlighted update clears it as the high byte of the preceding STZ then increments the word starting here. | `04:B71F`, `04:AF2F`, `04:AF32` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `04:AA8C` | `D6 B6` | `04` | `04:B6D6` | `04:AA8B` | Hyper cleanup tail jump with byte registers. |
| `04:ADA7` | `D6 B6` | `04` | `04:B6D6` | `04:ADA6` | Consumption callback ordinary restore. |
| `04:AB68` | `13 AF` | `04` | `04:AF13` | `04:AB67` | Common player blink clock entry. |
| `04:AF38` | `D6 B6` | `04` | `04:B6D6` | `04:AF37` | A zero companion reaches the selector with M16/X16. |
| `04:AF2C` | `4A 80 01` | encoded | `01:804A` | `04:AF2B` | Highlighted phase uses the biased loader. |
| `04:B6E9` | `5B 80 01` | encoded | `01:805B` | `04:B6E8` | Zero character program, M8/X16. |
| `04:B6FC` | `5B 80 01` | encoded | `01:805B` | `04:B6FB` | X indexed selection program, M16/X16. |
| `04:B717` | `5B 80 01` | encoded | `01:805B` | `04:B716` | Second load for the all-chip override, M8/X16. |
| `06:8250` | `51 85` | `06` | `06:8551` | `01:806B` | Zero character. DBR:$8180 + $00D0 is read in two parts at $01:806B and $01:8070. One record of 16 words starts at index $90, followed by a zero count. |
| `06:8280` | `AF 85` | `06` | `06:85AF` | `01:806B` | Buster. DBR:$8180 + $0100 is read in two parts at $01:806B and $01:8070. One record of 16 words starts at index $90, followed by a zero count. |
| `06:8282` | `B4 85` | `06` | `06:85B4` | `01:806B` | Weapon selection $02. DBR:$8180 + $0102 is read in two parts at $01:806B and $01:8070. One record of 16 words starts at index $90, followed by a zero count. |
| `06:8284` | `B9 85` | `06` | `06:85B9` | `01:806B` | Weapon selection $04. DBR:$8180 + $0104 is read in two parts at $01:806B and $01:8070. One record of 16 words starts at index $90, followed by a zero count. |
| `06:8286` | `BE 85` | `06` | `06:85BE` | `01:806B` | Weapon selection $06. DBR:$8180 + $0106 is read in two parts at $01:806B and $01:8070. One record of 16 words starts at index $90, followed by a zero count. |
| `06:8288` | `C3 85` | `06` | `06:85C3` | `01:806B` | Weapon selection $08. DBR:$8180 + $0108 is read in two parts at $01:806B and $01:8070. One record of 16 words starts at index $90, followed by a zero count. |
| `06:828A` | `C8 85` | `06` | `06:85C8` | `01:806B` | Weapon selection $0A. DBR:$8180 + $010A is read in two parts at $01:806B and $01:8070. One record of 16 words starts at index $90, followed by a zero count. |
| `06:828C` | `CD 85` | `06` | `06:85CD` | `01:806B` | Weapon selection $0C. DBR:$8180 + $010C is read in two parts at $01:806B and $01:8070. One record of 16 words starts at index $90, followed by a zero count. |
| `06:828E` | `D2 85` | `06` | `06:85D2` | `01:806B` | Weapon selection $0E. DBR:$8180 + $010E is read in two parts at $01:806B and $01:8070. One record of 16 words starts at index $90, followed by a zero count. |
| `06:8290` | `D7 85` | `06` | `06:85D7` | `01:806B` | Weapon selection $10. DBR:$8180 + $0110 is read in two parts at $01:806B and $01:8070. One record of 16 words starts at index $90, followed by a zero count. |
| `06:8292` | `DC 85` | `06` | `06:85DC` | `01:806B` | Hyper Charge. DBR:$8180 + $0112 is read in two parts at $01:806B and $01:8070. One record of 16 words starts at index $90, followed by a zero count. |
| `06:8338` | `50 87` | `06` | `06:8750` | `01:806B` | All-chip override. DBR:$8180 + $01B8 is read in two parts at $01:806B and $01:8070. One record of 16 words starts at index $90, followed by a zero count. |
| `06:82B6` | `31 86` | `06` | `06:8631` | `01:806B` | Blink pair $00. DBR:$8180 + $0136 is read in two parts at $01:806B and $01:8070. One record of 16 words starts at index $80 before the 16-word bias, followed by a zero count. |
| `06:82C4` | `54 86` | `06` | `06:8654` | `01:806B` | Blink pair $04. DBR:$8180 + $0144 is read in two parts at $01:806B and $01:8070. One record of 16 words starts at index $80 before the 16-word bias, followed by a zero count. |
| `06:82BA` | `3B 86` | `06` | `06:863B` | `01:806B` | Blink pair $08. DBR:$8180 + $013A is read in two parts at $01:806B and $01:8070. One record of 16 words starts at index $80 before the 16-word bias, followed by a zero count. |
| `06:82B8` | `36 86` | `06` | `06:8636` | `01:806B` | Blink pair $0C. DBR:$8180 + $0138 is read in two parts at $01:806B and $01:8070. One record of 16 words starts at index $80 before the 16-word bias, followed by a zero count. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 04:AA85

Hyper Charge cleanup resets all three blink fields before transferring control.

```asm
; Source    M   X   Instruction       Interpretation
04:AA85   8   8   STZ $5B           ; Clear the blink level.
04:AA87   8   8   STZ $5A           ; Clear the countdown.
04:AA89   8   8   STZ $82           ; Clear the phase table offset as well.
04:AA8B   8   8   JMP $B6D6         ; Tail jump to the selector. Its RTS returns to the caller of this phase.
```

### 04:AD9C

Consumption callback shown for the byte-index caller. The saved status also permits a wide-index caller.

```asm
; Source    M   X   Instruction       Interpretation
04:AD9C   8   8   PHX               ; Push X at its incoming width before saving the status.
04:AD9D   8   8   PHP
04:AD9E   8   8   LDA $AC
04:ADA0   8   8   BMI $04:ADA9      ; Player +$AC bit 7 skips the two clears and the selection call.
04:ADA2   8   8   STZ $5B           ; Clear the blink level.
04:ADA4   8   8   STZ $5A           ; Clear the timer but leave +$82 unchanged.
04:ADA6   8   8   JSR $B6D6         ; Call the normal selector, which forces byte indexes on return.
04:ADA9   8   8   PLP               ; Restore the original width before PLX and RTS at $04:ADAA..ADAB.
```

### 04:B6D6

Common restore entry. M8/X8 is the cleanup case. A blink restore can enter M16/X16.

```asm
; Source    M   X   Instruction       Interpretation
04:B6D6   8   8   SEP #$20          ; Normalize A to one byte regardless of incoming width.
04:B6D8   8   8   REP #$10          ; Use word indexes for the program offset in Y.
04:B6DA   8  16   LDA $0A0B         ; Use the absolute current selection rather than assuming the caller has the player direct page.
04:B6DD   8  16   STA $0004         ; Save only the low byte to scratch.
04:B6E0   8  16   LDA $0A8E
04:B6E3   8  16   BEQ $04:B6EE      ; The zero character selector enters the X branch.
04:B6E5   8  16   LDY #$00D0        ; The other character selects byte offset $00D0.
04:B6E8   8  16   JSL $01805B       ; Load the character resource without a destination adjustment. The service restores M8/X16.
04:B6EC   8  16   BRA $04:B71A      ; Skip X-specific selection and chip tests.
```

### 04:B6EE

X selection uses a raw byte offset and can apply a second program.

```asm
; Source    M   X   Instruction       Interpretation
04:B6EE   8  16   REP #$20
04:B6F0  16  16   LDA $0004         ; Read the scratch word, including a possibly stale upper byte.
04:B6F3  16  16   AND #$00FF        ; Discard that upper byte before adding the base.
04:B6F6  16  16   CLC
04:B6F7  16  16   ADC #$0100        ; Add $0100 directly. There is no doubling, parity test or range clamp here.
04:B6FA  16  16   TAY
04:B6FB  16  16   JSL $01805B       ; Apply the indexed program before testing for a chip override. The loader restores M16/X16.
04:B6FF  16  16   SEP #$20
04:B701   8  16   LDA $0004
04:B704   8  16   BEQ $04:B70A      ; The Buster selection $00 allows the override test.
04:B706   8  16   CMP #$12
04:B708   8  16   BNE $04:B71A      ; Any other selection except $12 skips the override.
04:B70A   8  16   LDA $1FD7
04:B70D   8  16   AND #$F0          ; Ignore the lower nibble.
04:B70F   8  16   CMP #$F0
04:B711   8  16   BNE $04:B71A      ; Require all four upper bits, not just a single chip.
04:B713   8  16   LDY #$01B8        ; Choose resource $01B8 only after the base load.
04:B716   8  16   JSL $01805B       ; A second unbiased load targets the same 16-word destination. The caller has M8/X16 here.
```

### 04:B71A

The common exit uses byte writes regardless of the caller.

```asm
; Source    M   X   Instruction       Interpretation
04:B71A   8  16   SEP #$30          ; Leave A, X and Y in byte mode.
04:B71C   8   8   STZ $00A1         ; Clear only $00A1, replacing the value set by the descriptor service.
04:B71F   8   8   INC $00A2         ; Increment $00A2 modulo 256. The neighboring byte at $00A3 is untouched.
04:B722   8   8   RTS
```

### 04:AB67

Player charge update calls the blink clock.

```asm
; Source    M   X   Instruction       Interpretation
04:AB67   8   8   JSR $AF13         ; This call precedes the +$7D check at $04:AB6A. Timing below is measured in calls reaching the clock.
```

### 04:AF13

Advance the blink timer and select the highlighted path for nonzero table words.

```asm
; Source    M   X   Instruction       Interpretation
04:AF13   8   8   LDA $5B
04:AF15   8   8   BEQ $04:AF42      ; Level zero bypasses the clock.
04:AF17   8   8   DEC $5A           ; Decrement before testing. An incoming zero wraps to $FF.
04:AF19   8   8   BNE $04:AF42      ; Skip the program change unless the decrement reached zero.
04:AF1B   8   8   LDA #$02
04:AF1D   8   8   STA $5A           ; Reload two on each change, independent of the initial countdown.
04:AF1F   8   8   LDX $82           ; Read the byte offset into X before widening it.
04:AF21   8   8   REP #$30          ; Use word A and indexes for the resource lookup and offset loader.
04:AF23  16  16   LDY $B3B4,X       ; Read one word from DBR:$B3B4 + X. The four observed pairs begin at offsets $00, $04, $08 and $0C.
04:AF26  16  16   BEQ $04:AF37      ; A zero program is a restore instruction for this clock. It does not load directory entry zero.
04:AF28  16  16   LDX #$0010        ; Pass a destination adjustment of 16 words.
04:AF2B  16  16   JSL $01804A       ; The loader restores M16/X16 before returning.
04:AF2F  16  16   STZ $00A1         ; A word store clears both $00A1 and $00A2.
04:AF32  16  16   INC $00A2         ; The overlapping increment of $00A2..A3 forces $00A2 to one without carrying into $00A3.
04:AF35  16  16   BRA $04:AF3A      ; Continue to the same offset toggle as the restore path.
```

### 04:AF37

Zero companion word restores the current player program.

```asm
; Source    M   X   Instruction       Interpretation
04:AF37  16  16   JSR $B6D6         ; Call with M16/X16. The selector returns M8/X8 and has already updated $00A1 and $00A2.
```

### 04:AF3A

Advance the phase after either program operation.

```asm
; Source    M   X   Instruction       Interpretation
04:AF3A   8   8   SEP #$30          ; M8/X8 is shown for the restore branch. The highlighted branch reaches this SEP with M16/X16.
04:AF3C   8   8   LDA $82
04:AF3E   8   8   EOR #$02          ; Toggle bit 1, alternating the two adjacent words without changing the pair base.
04:AF40   8   8   STA $82           ; Save the resulting byte offset. Execution continues into the separate checks at $04:AF42.
```

### 01:804A

Biased loader entry used by the highlighted phase.

```asm
; Source    M   X   Instruction       Interpretation
01:804A  16  16   PHP               ; Save caller flags and widths before touching the direct page.
01:804B  16  16   PHD               ; Save the caller direct page.
01:804C  16  16   SEP #$20
01:804E   8  16   REP #$10
01:8050   8  16   STX $0002         ; Store X as a word.
01:8053   8  16   STZ $0003         ; Byte STZ explicitly discards its high byte.
01:8056   8  16   ASL $0002         ; Byte ASL doubles only the low byte. The bias is (2 * X) modulo 256 bytes, $20 on the reviewed blink path.
01:8059   8  16   BRA $01:8067      ; Join the common loader with the bias already set.
```

### 01:805B

Unbiased loader used by the ordinary player selector.

```asm
; Source    M   X   Instruction       Interpretation
01:805B   8  16   PHP               ; Save status for callers using either accumulator width.
01:805C   8  16   PHD               ; Save the caller direct page.
01:805D   8  16   SEP #$20          ; Select byte A for the individual scratch writes.
01:805F   8  16   REP #$10          ; Ensure word indexes for addressing the directory by Y.
01:8061   8  16   STZ $0002         ; Clear the destination bias low byte.
01:8064   8  16   STZ $0003         ; Clear its high byte as well.
```

### 01:8067

Resolve the two-byte directory entry in the current data bank.

```asm
; Source    M   X   Instruction       Interpretation
01:8067   8  16   PEA $0000
01:806A   8  16   PLD               ; Install direct page zero. DBR remains unchanged.
01:806B   8  16   LDA $8180,Y       ; Read the low pointer byte from DBR:$8180 + Y, with Y already a byte offset.
01:806E   8  16   STA $10           ; Install the low byte at direct-page $10.
01:8070   8  16   LDA $8181,Y       ; Read the high byte from the following address.
01:8073   8  16   STA $11           ; Complete the in-bank descriptor pointer.
01:8075   8  16   LDA #$0C
01:8077   8  16   STA $16           ; Set bank $0C for the independent long source pointer.
01:8079   8  16   STZ $01           ; Clear the high byte of the remaining word count.
```

### 01:807B

A list consists of four-byte records followed by a zero count.

```asm
; Source    M   X   Instruction       Interpretation
01:807B   8  16   SEP #$30          ; Enter byte mode for a fresh count. Later records arrive here with M16/X16.
01:807D   8   8   LDY #$00
01:807F   8   8   LDA ($10),Y       ; Read record byte 0 through the direct-page pointer using DBR.
01:8081   8   8   BEQ $01:80B1      ; A zero count terminates before reading the other fields.
01:8083   8   8   STA $00           ; Save a nonzero count in words.
01:8085   8   8   INY
01:8086   8   8   REP #$31          ; Widen A and indexes, and clear carry.
01:8088  16  16   LDA ($10),Y       ; Read record bytes 1 and 2 as the source address within bank $0C.
01:808A  16  16   STA $14           ; Install the low word of the long source pointer.
01:808C  16  16   INY
01:808D  16  16   INY
01:808E  16  16   LDA ($10),Y       ; The word at record offset 3 includes one byte of the following record.
01:8090  16  16   AND #$00FF        ; Use only the current destination index.
01:8093  16  16   ASL A             ; Scale the destination from words to bytes.
01:8094  16  16   CLC
01:8095  16  16   ADC $02           ; Add the byte bias. At most $01FE + $00FE, so the following ADC has no carry in.
01:8097  16  16   TAX
01:8098  16  16   LDA $10
01:809A  16  16   ADC #$0004
01:809D  16  16   STA $10           ; Store the descriptor pointer advanced by four, independent of the count.
01:809F  16  16   LDY #$0000        ; Restart the source index at zero for this record.
01:80A2  16  16   LDA [$14],Y       ; Read one word through the separate long pointer.
01:80A4  16  16   STA $0300,X       ; Write to the WRAM mirror at $0300 + X. The player paths begin at $0420.
01:80A7  16  16   INY               ; Advance Y by two source bytes.
01:80A8  16  16   INY
01:80A9  16  16   INX               ; Advance X by two destination bytes.
01:80AA  16  16   INX
01:80AB  16  16   DEC $00           ; Decrement the word count.
01:80AD  16  16   BNE $01:80A2      ; Copy until zero. The upper count byte is therefore still zero at the next record.
01:80AF  16  16   BRA $01:807B      ; Fetch the next count from the advanced pointer.
```

### 01:80B1

Descriptor terminator restores the caller context.

```asm
; Source    M   X   Instruction       Interpretation
01:80B1   8   8   LDA #$01
01:80B3   8   8   STA $A1           ; Write one to $00A1 before the player callers replace it.
01:80B5   8   8   PLD               ; Restore the caller direct page.
01:80B6   8   8   PLP               ; Restore the saved widths before RTL at $01:80B7. The loader does not preserve the original index values.
```

### 04:B0C5

Selection changes can replace the pair without resetting its timer.

```asm
; Source    M   X   Instruction       Interpretation
04:B0C5   8   8   LDA $33
04:B0C7   8   8   BEQ $04:B0D5      ; Buster takes the charge-dependent path.
04:B0C9   8   8   CMP #$12
04:B0CB   8   8   BEQ $04:B0FB      ; Selection $12 clears all common blink fields.
04:B0CD   8   8   STZ $B7           ; Other nonzero selections clear saber stock.
04:B0CF   8   8   LDA #$0C
04:B0D1   8   8   STA $82           ; Select the fourth pair without changing the timer.
04:B0D3   8   8   BRA $04:B103      ; Return.
```

### 04:B0D5

Buster selection with a high charge counter can choose a second or third pair.

```asm
; Source    M   X   Instruction       Interpretation
04:B0D5   8   8   LDA $57
04:B0D7   8   8   CMP #$C9
04:B0D9   8   8   BCC $04:B103      ; Below $C9 leave the existing pair untouched.
04:B0DB   8   8   LDA #$C9
04:B0DD   8   8   STA $57           ; Clamp the counter to $C9.
04:B0DF   8   8   LDA $1FB2
04:B0E2   8   8   BMI $04:B0F1      ; Bit 7 of $1FB2 selects the saber pair.
04:B0E4   8   8   LDA $1FD1
04:B0E7   8   8   BIT #$02
04:B0E9   8   8   BEQ $04:B103      ; With no arm bit $02 return without changing the pair.
04:B0EB   8   8   LDA #$04
04:B0ED   8   8   STA $82           ; Arm upgrade chooses offset $04.
04:B0EF   8   8   BRA $04:B103      ; Return.
```

### 04:B0F1

Saber-enabled selection.

```asm
; Source    M   X   Instruction       Interpretation
04:B0F1   8   8   LDA #$08
04:B0F3   8   8   STA $82           ; Choose the pair at offset $08.
04:B0F5   8   8   LDA #$02
04:B0F7   8   8   STA $B7           ; Write saber stock $02.
04:B0F9   8   8   BRA $04:B103      ; Return.
```

### 04:B0FB

Entering Hyper Charge clears the common palette clock.

```asm
; Source    M   X   Instruction       Interpretation
04:B0FB   8   8   STZ $58           ; Clear charge phase.
04:B0FD   8   8   STZ $5B           ; Clear blink level.
04:B0FF   8   8   STZ $5A           ; Clear countdown.
04:B101   8   8   STZ $82           ; Reset pair and alternation bit together.
04:B103   8   8   RTS
```

## Sources

- `docs/parity/player-armor-source.json`
- `docs/parity/armor-capsules.md`
- `EnemyExtractor/X3CapsulePaletteExporter.cs`
- `EnemyExtractor/PlayerWeaponExtractor.X3Palettes.cs`
- `XSharp.Tests/X3PlayerWeaponPaletteTests.cs`
- `XSharp/Engine/Entities/PlayerX3HyperCharge.cs`
- `XSharp/Engine/Players/SnesBusterChargeControl.cs`

## Open questions

- The ROM applies the program selected by the old +$82 before toggling it. For example a countdown of one and offset $04 writes resource $0144, then stores $06. SnesBusterChargeControl.Step also toggles the offset, but HighlightPalette evaluates bit 1 of the current snapshot. With the post-step value $06 it reports false. PlayerX3HyperCharge uses that property for the effect. This is a static phase discrepancy to check against update order and a frame-aligned capture, not a verified visual mismatch.
- The selection branch at $04:B0F7 can write saber stock $02. SnesBusterChargeControl.Restore accepts only $00, $01 and $80 for SaberStored. Which selection or menu transitions expose this value to the host remains unverified.
- X3CapsulePaletteExporter.Read limits the program to even offsets through $01FE, limits the bias to 127 words, caps descriptor count and checks destination bounds. The reviewed CPU loop relies on valid inputs. The literal low-byte shift at $01:8056 discards overflow. The ordinary selection and blink offsets reviewed here all satisfy the exporter bounds.
- The DBR assumption follows initialization, descriptor matches and local source receipts. No exhaustive proof of DBR on every external caller was attempted. The review ends at WRAM writes and the blink clock. The later hardware upload, on-screen phase and other consumers of $00A1..A3 were not traced or emulated.
