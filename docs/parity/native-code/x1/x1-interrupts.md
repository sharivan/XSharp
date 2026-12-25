# X1 — Native NMI, IRQ acknowledgements and three frame counters

In this X1 image (header $00:FFDB = $00), native NMI increments $0B9E before testing either pending flag. It writes $FF to both $0B9D and $0BA0 even when they were already set. The task scheduler increments $0B9B on leaving its $0B9D wait. The stage path increments $0B9C separately and may skip mapped input. XSharp should distinguish the raw NMI sample, an accepted scheduling pass and a stage update. Multiple writes of $FF do not count elapsed NMIs. The historical video-holds note refers to USA v1.1. Here $80:9A72 calls $80:E559, so use this image's mapping entry and avoid importing capture addresses unverified.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $0B9B | 1 | Pass counter incremented after a nonzero scheduler wait result. No increment appears in the NMI handler. | `80:80A6` |
| Low WRAM | $0B9C | 1 | Stage clock byte in this update path. Bit 7 participates in a later conditional test. | `80:9A6A`, `80:9A7A`, `80:9A7D` |
| Low WRAM | $0B9D | 1 | Scheduler event latch. NMI posts $FF. The wait accepts any nonzero byte. The byte-mode conditional yield tests bit 7. | `80:8195`, `80:80A1`, `80:80C6`, `80:80CC`, `80:8121` |
| Low WRAM | $0B9E | 1 | NMI counter modulo 256, advanced before the two pending-flag tests. | `80:817A` |
| Low WRAM | $0BA0 | 1 | Second pending byte. NMI posts $FF and IRQ offsets $00, $02 or the sign-set path clear it. Offset $04 leaves it alone. | `80:818B`, `80:8198`, `80:83FF`, `80:84C6`, `80:84F5`, `80:851F` |
| Low WRAM | $0BA1 | 1 | Unscaled byte offset into the three identified NMI words. The normal path does not mask the value. | `80:83E5`, `80:83E8` |
| Low WRAM | $0BA2 | 1 | IRQ selector. Values $00, $02, $04 and $06 address four words. Bit 7 takes a separate branch. | `80:83F1`, `80:842A`, `80:846F`, `80:84B3`, `80:84B6`, `80:84FA`, `80:8510` |
| Low WRAM | $0BA5 | 1 | A nonzero byte forces NMI offset $04. The sign-set IRQ path sends its masked value to $212C. | `80:83DB`, `80:83DE`, `80:8517`, `80:851A`, `80:851C` |
| Low WRAM | $1E50 | 2 | Word subtracted in both vertical comparisons and used as the BG1VOFS byte pair in IRQ phase $04. | `80:843B`, `80:84E5`, `80:8502`, `80:8508` |
| Low WRAM | $1F28 | 2 | NMI offset $02 vertical compare source, subject to the unsigned $00E0 threshold after subtraction. | `80:8437`, `80:843B`, `80:8441` |
| Low WRAM | $1F2A | 2 | IRQ offset $02 vertical compare source. A result at or above $00E0 substitutes $00E8. | `80:84E1`, `80:84E5`, `80:84EB`, `80:84ED` |
| Low WRAM | $1F48 | 1 | Nonzero low byte inhibits all updates to the first raw controller record. The second remains sampled. | `80:81A3`, `80:81A6`, `80:81A9` |
| Low WRAM | $00A7 | 2 | Filtered current JOY1 word. A nonzero low nibble of the original sample substitutes zero. | `80:81AF`, `80:81B3`, `80:81B8`, `80:81BB`, `80:E563` |
| Low WRAM | $00A9 | 2 | Previous filtered JOY1 sample used for the NMI edge calculation. | `80:81AD`, `80:81BE` |
| Low WRAM | $00AB | 2 | Raw port-one press word for this poll, computed independently of the stage mapper. | `80:81C2` |
| Low WRAM | $00AD | 2 | Filtered current JOY2 word. | `80:81C8`, `80:81D4` |
| Low WRAM | $00AF | 2 | Previous filtered JOY2 word. | `80:81C6`, `80:81D7` |
| Low WRAM | $00B1 | 2 | Newly asserted bits of the second raw sample. | `80:81DB` |
| Low WRAM | $1F7F | 1 | A nonzero byte skips the mapping call in this stage update. | `80:9A6D`, `80:9A70` |
| Low WRAM | $0BDE | 2 | Current mapped input. The mapper writes the upper byte first and uses the final word in the edge calculation. | `80:E55B`, `80:E57F`, `80:E58D` |
| Low WRAM | $0BE0 | 2 | Previous mapped input saved on entry to the mapper. | `80:E55E`, `80:E587` |
| Low WRAM | $0BE2 | 2 | Mapped edge word at mapper return, equal to current AND complement of previous. Later stage code can change it. | `80:E590` |
| Low WRAM | $00A0 | 1 | Active task byte offset, a multiple of $10 for the seven records scanned here. | `80:80E9`, `80:80FA`, `80:8116`, `80:812E` |
| Task record at $0030 + X, stride $10 | +$00 | 1 | State 0 is inactive, 1 starts a new task, 2 is waiting and 3 marks an active task. The $60 offset handles states above 1 specially. | `80:80AB`, `80:80AF`, `80:80B3`, `80:80CF`, `80:80D5`, `80:80ED`, `80:80FC`, `80:8118` |
| Task record at $0030 + X, stride $10 | +$01 | 1 | Countdown measured in visits to an ordinary waiting slot. Decrement precedes the zero test. The final slot bypasses it. | `80:80B5`, `80:80B7`, `80:8118`, `80:8133` |
| Task record at $0030 + X, stride $10 | +$04 | 2 | Little-endian stack pointer saved after X, Y and status pushes. Resume restores S before PLP. | `80:811B`, `80:8136`, `80:80F1`, `80:80F3`, `80:80F4` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:8186` | `D9 83` | `80` | `80:83D9` | `80:8185` | NMI display dispatch subroutine, with the indirect jump returning to the original caller. |
| `80:8191` | `22 88` | `80` | `80:8822` | `80:8190` | Additional service when both flags read as zero at the second check. |
| `80:83EB` | `F1 83` | `80` | `80:83F1` | `80:83E8` | NMI offset $00, two-byte entries indexed by unscaled X. |
| `80:83ED` | `28 84` | `80` | `80:8428` | `80:83E8` | NMI offset $02, vertical compare setup and common pending check. |
| `80:83EF` | `58 84` | `80` | `80:8458` | `80:83E8` | NMI offset $04, also forced when $0BA5 is nonzero. |
| `80:84BB` | `C3 84` | `80` | `80:84C3` | `80:84B8` | IRQ offset $00, first of four adjacent two-byte words. |
| `80:84BD` | `CB 84` | `80` | `80:84CB` | `80:84B8` | IRQ offset $02, acknowledge and select phase $04. |
| `80:84BF` | `FF 84` | `80` | `80:84FF` | `80:84B8` | IRQ offset $04, restore the alternate scroll pair and select phase $02. |
| `80:84C1` | `15 85` | `80` | `80:8515` | `80:84B8` | IRQ offset $06, direct branch to the common restore. |
| `80:80CA` | `99 80` | `80` | `80:8099` | `80:80C9` | Restart the wait after reaching the end of the task array. |
| `80:8139` | `99 80` | `80` | `80:8099` | `80:8138` | Restart the wait after a pending-event yield. |
| `80:9A73` | `59 E5` | `80` | `80:E559` | `80:9A72` | Stage input mapper in header revision $00. |
| `80:E583` | `96 E5` | `80` | `80:E596` | `80:E582` | Inner mapping helper, reached after preparing the packed buttons. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:8168

Native vector $00:FFEA points to the $00:FFA4 long jump. Incoming widths vary. The initial REP establishes 16-bit saves before any width-sensitive access.

```asm
; Source    M   X   Instruction       Interpretation
80:8168   8   8   REP #$38          ; Clear decimal mode and make A, X and Y 16-bit in native mode.
80:816A  16  16   PHA               ; Save A, X, Y, direct page and data bank in that order.
80:816B  16  16   PHX
80:816C  16  16   PHY
80:816D  16  16   PHD
80:816E  16  16   PHB
80:816F  16  16   LDA #$0000
80:8172  16  16   TCD               ; Use direct page zero while sampling controllers.
80:8173  16  16   PHK
80:8174  16  16   PLB               ; PHK/PLB selects bank $80 for low WRAM and register accesses.
80:8175  16  16   SEP #$30          ; Switch to byte work before touching the counters.
80:8177   8   8   STZ $1E08         ; Clear a separate WRAM byte. Its role is unresolved.
80:817A   8   8   INC $0B9E         ; Advance the video byte modulo 256 before any pending-work test.
80:817D   8   8   LDA $4210         ; Read the NMI status latch.
80:8180   8   8   LDA #$80
80:8182   8   8   STA $2100         ; Force blank before dispatching display work.
80:8185   8   8   JSR $83D9         ; Dispatch through the program-bank table at $80:83EB.
80:8188   8   8   LDA $0B9D         ; Read the scheduler flag, then include the IRQ-side flag.
80:818B   8   8   ORA $0BA0
80:818E   8   8   BNE $80:8193      ; If either flag is nonzero, skip the extra service call but still post both flags and read input.
80:8190   8   8   JSR $8822         ; Only the all-clear path calls $80:8822.
80:8193   8   8   LDA #$FF
80:8195   8   8   STA $0B9D         ; Post $FF for the scheduler. A previously posted event remains $FF.
80:8198   8   8   STA $0BA0         ; Post the independent $FF flag cleared by selected IRQ handlers.
80:819B   8   8   LDA $4212         ; Read HVBJOY. The shift moves bit 0, auto-joypad busy, into carry.
80:819E   8   8   LSR A
80:819F   8   8   BCS $80:819B      ; Poll until the shift clears carry.
```

### 80:81A1

Sample two raw controller words and return to the interrupted context. REP fixes both widths for the word operations and restores.

```asm
; Source    M   X   Instruction       Interpretation
80:81A1   8   8   REP #$30          ; Select 16-bit A and indexes for both controller paths.
80:81A3  16  16   LDA $1F48         ; Only the low byte of the $1F48 word participates in this test.
80:81A6  16  16   AND #$00FF
80:81A9  16  16   BNE $80:81C4      ; Nonzero skips all three first-port writes, including its raw press word. Port two still runs.
80:81AB  16  16   LDA $A7
80:81AD  16  16   STA $A9           ; Save the previous first-port sample.
80:81AF  16  16   LDA $4218         ; Read JOY1L/H as a little-endian word.
80:81B2  16  16   TAX
80:81B3  16  16   AND #$000F
80:81B6  16  16   BEQ $80:81BB      ; Retain the sample in X only if the low nibble is zero.
80:81B8  16  16   LDX #$0000        ; Substitute zero for the entire word on a nonzero low nibble.
80:81BB  16  16   STX $A7           ; Publish the filtered current sample.
80:81BD  16  16   TXA
80:81BE  16  16   EOR $A9
80:81C0  16  16   AND $A7
80:81C2  16  16   STA $AB           ; Store newly set bits as (current XOR previous) AND current.
80:81C4  16  16   LDA $AD
80:81C6  16  16   STA $AF           ; Save the previous second-port sample.
80:81C8  16  16   LDA $421A         ; Read JOY2L/H as a word.
80:81CB  16  16   TAX
80:81CC  16  16   AND #$000F
80:81CF  16  16   BEQ $80:81D4      ; Apply the same low-nibble filter to the second port.
80:81D1  16  16   LDX #$0000
80:81D4  16  16   STX $AD           ; Store the filtered second-port current sample.
80:81D6  16  16   TXA
80:81D7  16  16   EOR $AF
80:81D9  16  16   AND $AD
80:81DB  16  16   STA $B1           ; Store newly set second-port bits.
80:81DD  16  16   PLB               ; Undo the data bank, direct page, Y, X and A saves.
80:81DE  16  16   PLD
80:81DF  16  16   PLY
80:81E0  16  16   PLX
80:81E1  16  16   PLA
80:81E2  16  16   RTI               ; RTI restores the interrupted status and native return address.
```

### 80:83D9

NMI display dispatch uses an 8-bit byte offset into bank $80. A nonzero override selects the third word directly.

```asm
; Source    M   X   Instruction       Interpretation
80:83D9   8   8   LDX #$04          ; Preset the dispatch offset to $04.
80:83DB   8   8   LDA $0BA5
80:83DE   8   8   BNE $80:83E8      ; Nonzero $0BA5 keeps offset $04 and skips the normal control write.
80:83E0   8   8   LDA $C2
80:83E2   8   8   STA $4200         ; Write the $C2 shadow to NMITIMEN.
80:83E5   8   8   LDX $0BA1         ; Use the raw $0BA1 byte as X with no local bounds check.
80:83E8   8   8   JMP ($83EB,X)     ; Jump through a little-endian word in bank $80 at $83EB + X.
```

### 80:83F1

Offset $00 programs two timer bytes. Offset $02 joins at $80:83FC. Byte widths follow the NMI caller and the branch back from $80:844B.

```asm
; Source    M   X   Instruction       Interpretation
80:83F1   8   8   STZ $0BA2         ; Select IRQ offset zero.
80:83F4   8   8   LDA #$60
80:83F6   8   8   STA $4207         ; Set the low horizontal timer byte to $60.
80:83F9   8   8   STA $4209         ; Set the low vertical timer byte to $60.
80:83FC   8   8   LDA $0B9D         ; Test the scheduler and IRQ flags before the two display calls.
80:83FF   8   8   ORA $0BA0
80:8402   8   8   BNE $80:8421      ; A nonzero combined value skips the calls, HDMA write and copy.
80:8404   8   8   JSR $81E3         ; Call the transfer routine at $80:81E3.
80:8407   8   8   JSR $82C8         ; Call the second display routine at $80:82C8.
80:840A   8   8   LDA $C3
80:840C   8   8   STA $420C         ; Write the channel mask from $C3 to HDMAEN.
80:840F   8   8   BEQ $80:8421      ; An empty mask skips the block move.
80:8411   8   8   REP #$30
80:8413  16  16   LDX #$0B22
80:8416  16  16   LDY #$0AD2
80:8419  16  16   LDA #$004F        ; Set count minus one to $004F for 80 bytes.
80:841C  16  16   MVN $00,$00       ; Copy $00:0B22..0B71 to $00:0AD2..0B21. MVN leaves DB at $00, another low WRAM and I/O mirror.
80:841F  16  16   SEP #$30          ; Restore 8-bit widths after the move.
80:8421   8   8   LDA $B3
80:8423   8   8   STA $2100         ; Apply the brightness/blanking byte from $B3 even when transfers were skipped.
80:8426   8   8   BRA $80:844D      ; Join the common main/sub screen writes.
```

### 80:8428

Offset $02 selects the first phase of a split IRQ update. Only A is widened for the vertical compare word.

```asm
; Source    M   X   Instruction       Interpretation
80:8428   8   8   LDA #$02
80:842A   8   8   STA $0BA2         ; Choose IRQ offset $02.
80:842D   8   8   LDA $4211         ; Read TIMEUP.
80:8430   8   8   LDA #$A0
80:8432   8   8   STA $4207         ; Set the low horizontal timer byte to $A0.
80:8435   8   8   REP #$20
80:8437  16   8   LDA $1F28
80:843A  16   8   SEC
80:843B  16   8   SBC $1E50         ; Subtract the $1E50 word from $1F28 with carry set.
80:843E  16   8   CMP #$00E0
80:8441  16   8   BCC $80:8446      ; Use the unsigned difference if below $00E0. A wrapped negative result falls through.
80:8443  16   8   LDA #$00E0        ; Replace every larger or equal result with $00E0.
80:8446  16   8   STA $4209         ; Write both vertical-compare bytes starting at $4209.
80:8449  16   8   SEP #$20
80:844B   8   8   BRA $80:83FC      ; Rejoin the normal pending-work test with byte widths.
```

### 80:844D

Common return for the first two NMI dispatch offsets.

```asm
; Source    M   X   Instruction       Interpretation
80:844D   8   8   LDA $C0
80:844F   8   8   STA $212C         ; Set main-screen enables from $C0.
80:8452   8   8   LDA $C1
80:8454   8   8   STA $212D         ; Set sub-screen enables from $C1.
80:8457   8   8   RTS               ; Return to the NMI caller after the indirect jump.
```

### 80:8458

Offset $04 bypasses the $80:83FC test, sets the negative IRQ selector and returns directly.

```asm
; Source    M   X   Instruction       Interpretation
80:8458   8   8   JSR $81E3         ; Call the first display transfer even with pending flags.
80:845B   8   8   JSR $82C8         ; Call the second display routine on this path as well.
80:845E   8   8   LDA #$B1
80:8460   8   8   STA $4200         ; Write fixed control $B1 to NMITIMEN.
80:8463   8   8   LDA #$0F
80:8465   8   8   STA $2100         ; Set brightness $0F and release forced blank.
80:8468   8   8   LDA #$04
80:846A   8   8   STA $212C         ; Select main screen mask $04.
80:846D   8   8   LDA #$80
80:846F   8   8   STA $0BA2         ; Set $0BA2 to $80. The IRQ sign test takes precedence over table lookup.
80:8472   8   8   LDA #$88
80:8474   8   8   STA $4207         ; Set horizontal compare low to $88.
80:8477   8   8   LDA #$47
80:8479   8   8   STA $4209         ; Set vertical compare low to $47.
80:847C   8   8   STZ $210D         ; Write zero twice per scroll register from $210D through $2112.
80:847F   8   8   STZ $210D
80:8482   8   8   STZ $210E
80:8485   8   8   STZ $210E
80:8488   8   8   STZ $210F
80:848B   8   8   STZ $210F
80:848E   8   8   STZ $2110
80:8491   8   8   STZ $2110
80:8494   8   8   STZ $2111
80:8497   8   8   STZ $2111
80:849A   8   8   STZ $2112
80:849D   8   8   STZ $2112
80:84A0   8   8   RTS               ; Return to $80:8188 for the separate service gate.
```

### 80:84A1

Native vector $00:FFEE points to the $00:FFA8 long jump. REP normalizes either incoming width before the saves.

```asm
; Source    M   X   Instruction       Interpretation
80:84A1   8   8   REP #$38          ; Select 16-bit A and indexes and clear decimal mode.
80:84A3  16  16   PHA               ; Preserve A, X, Y, direct page and data bank.
80:84A4  16  16   PHX
80:84A5  16  16   PHY
80:84A6  16  16   PHD
80:84A7  16  16   PHB
80:84A8  16  16   LDA #$0000
80:84AB  16  16   TCD               ; Set direct page to zero.
80:84AC  16  16   PHK
80:84AD  16  16   PLB               ; Use program bank $80 as DB.
80:84AE  16  16   SEP #$30          ; Use byte widths for TIMEUP and the selector.
80:84B0   8   8   LDA $4211         ; Read TIMEUP before any dispatch.
80:84B3   8   8   LDX $0BA2         ; Load the selector as a byte offset.
80:84B6   8   8   BMI $80:8517      ; Bit 7 bypasses the table and jumps to the special mask update.
80:84B8   8   8   JMP ($84BB,X)     ; Use the table at $80:84BB plus X. No bounds or alignment check follows the sign test.
```

### 80:84C3

IRQ offset $00 clears the IRQ-side pending byte.

```asm
; Source    M   X   Instruction       Interpretation
80:84C3   8   8   STZ $0BA2         ; Keep selector zero.
80:84C6   8   8   STZ $0BA0         ; Acknowledge $0BA0 without changing the scheduler flag.
80:84C9   8   8   BRA $80:8524      ; Continue to the common register restore.
```

### 80:84CB

IRQ offset $02 programs a second compare and switches the selector to $04.

```asm
; Source    M   X   Instruction       Interpretation
80:84CB   8   8   LDA $4211         ; Read TIMEUP again on this path.
80:84CE   8   8   LDA #$A0
80:84D0   8   8   STA $4207         ; Set horizontal compare low to $A0.
80:84D3   8   8   LDA $00C4
80:84D6   8   8   STA $210E         ; Write the first scroll byte from $00C4 to BG1VOFS.
80:84D9   8   8   LDA $00C5
80:84DC   8   8   STA $210E         ; Complete the pair with $00C5.
80:84DF   8   8   REP #$20
80:84E1  16   8   LDA $1F2A
80:84E4  16   8   SEC
80:84E5  16   8   SBC $1E50         ; Calculate the 16-bit difference $1F2A - $1E50.
80:84E8  16   8   CMP #$00E0
80:84EB  16   8   BCC $80:84F0      ; Preserve unsigned results below $00E0.
80:84ED  16   8   LDA #$00E8        ; Substitute $00E8 on overflow of the threshold, including underflow of the subtraction.
80:84F0  16   8   STA $4209         ; Write the vertical compare word.
80:84F3  16   8   SEP #$20
80:84F5   8   8   STZ $0BA0         ; Clear the IRQ-side pending byte.
80:84F8   8   8   LDA #$04
80:84FA   8   8   STA $0BA2         ; Select offset $04 for a subsequent IRQ.
80:84FD   8   8   BRA $80:8524      ; Join the common restore.
```

### 80:84FF

IRQ offset $04 changes the scroll source and returns to offset $02 without clearing $0BA0.

```asm
; Source    M   X   Instruction       Interpretation
80:84FF   8   8   LDA $4211         ; Read TIMEUP on this phase.
80:8502   8   8   LDA $1E50
80:8505   8   8   STA $210E         ; Start the BG1VOFS pair from $1E50.
80:8508   8   8   LDA $1E51
80:850B   8   8   STA $210E         ; Finish with $1E51.
80:850E   8   8   LDA #$02
80:8510   8   8   STA $0BA2         ; Select IRQ offset $02.
80:8513   8   8   BRA $80:8524      ; Return without writing either pending flag.
```

### 80:8515

The fourth IRQ table word points directly at a branch.

```asm
; Source    M   X   Instruction       Interpretation
80:8515   8   8   BRA $80:8524      ; Offset $06 performs no local update before the restore.
```

### 80:8517

Sign-set IRQ selector uses the masked override byte.

```asm
; Source    M   X   Instruction       Interpretation
80:8517   8   8   LDA $0BA5
80:851A   8   8   AND #$17          ; Keep $0BA5 bits selected by $17.
80:851C   8   8   STA $212C         ; Write the result to the main-screen enable register.
80:851F   8   8   STZ $0BA0         ; Clear the IRQ-side pending byte.
80:8522   8   8   BRA $80:8524      ; Branch to the adjacent common restore.
```

### 80:8524

All reviewed IRQ paths meet here with 8-bit widths.

```asm
; Source    M   X   Instruction       Interpretation
80:8524   8   8   REP #$30          ; Widen for the register stack saved by $80:84A1.
80:8526  16  16   PLB               ; Restore DB, direct page, Y, X and A in reverse order.
80:8527  16  16   PLD
80:8528  16  16   PLY
80:8529  16  16   PLX
80:852A  16  16   PLA
80:852B  16  16   RTI               ; Return to the interrupted status and address.
```

### 80:8099

Scheduler entry normalizes X explicitly and then sets byte widths for status and counter operations. The chosen entry widths represent one caller.

```asm
; Source    M   X   Instruction       Interpretation
80:8099   8   8   REP #$10          ; Use a 16-bit index for the scheduler stack.
80:809B   8  16   LDX #$02FF
80:809E   8  16   TXS               ; Reset S to $02FF.
80:809F   8  16   SEP #$30          ; Switch to 8-bit A and X before the event loop.
80:80A1   8   8   LDA $0B9D         ; Poll the event flag posted by NMI.
80:80A4   8   8   BEQ $80:80A1      ; Wait for any nonzero value.
80:80A6   8   8   INC $0B9B         ; Increment the scheduler byte once on leaving the wait, independent of the stage increment.
80:80A9   8   8   LDX #$00          ; Start at offset zero in the task array.
80:80AB   8   8   LDA $30,X         ; Read the state of the current task.
80:80AD   8   8   CMP #$01
80:80AF   8   8   BEQ $80:80DA      ; State 1 starts a task at the separate fresh-dispatch entry $80:80DA.
80:80B1   8   8   CMP #$02
80:80B3   8   8   BNE $80:80B9      ; Ordinary slots with states other than 1 and 2 advance to the next record.
80:80B5   8   8   DEC $31,X         ; Decrement the 8-bit countdown for state 2. Zero initially wraps to $FF.
80:80B7   8   8   BEQ $80:80E9      ; Resume when the decremented countdown reaches zero.
80:80B9   8   8   TXA
80:80BA   8   8   CLC
80:80BB   8   8   ADC #$10          ; Advance X by the $10-byte record stride.
80:80BD   8   8   TAX
80:80BE   8   8   CPX #$60
80:80C0   8   8   BEQ $80:80CC      ; Offset $60 takes the special final-record path before the normal state test.
80:80C2   8   8   CPX #$70
80:80C4   8   8   BNE $80:80AB      ; Offsets other than $60 and the $70 sentinel loop back to the ordinary scan.
80:80C6   8   8   STZ $0B9D         ; Clear the scheduler flag on reaching the $70 sentinel.
80:80C9   8   8   JMP $8099         ; Rebuild the scheduler stack and wait again.
```

### 80:80CC

Special final record at $0090. Acknowledgement precedes the task decision.

```asm
; Source    M   X   Instruction       Interpretation
80:80CC   8   8   STZ $0B9D         ; Clear $0B9D as X reaches $60, before checking the final record.
80:80CF   8   8   LDA $30,X         ; Read the state at $0030 + $60.
80:80D1   8   8   CMP #$01
80:80D3   8   8   BEQ $80:80DA      ; State 1 takes the fresh task entry.
80:80D5   8   8   BCS $80:80E9      ; With equality already handled, unsigned values above 1 resume directly, bypassing DEC $31,X.
80:80D7   8   8   JMP $8099         ; State zero returns to the event wait.
```

### 80:80E9

Resume an existing task by restoring its saved stack pointer and processor status.

```asm
; Source    M   X   Instruction       Interpretation
80:80E9   8   8   STX $A0           ; Record the offset of the task being resumed.
80:80EB   8   8   LDA #$03
80:80ED   8   8   STA $30,X         ; Set task state 3 before restoring its stack.
80:80EF   8   8   REP #$30          ; Use 16-bit addressing data to recover the saved S value.
80:80F1  16  16   LDA $34,X         ; Read the saved stack pointer from record bytes 4 and 5.
80:80F3  16  16   TCS               ; Replace the scheduler stack with the task stack.
80:80F4  16  16   PLP               ; Restore saved flags, including the index width used when pushing X and Y.
```

### 80:80F5

Illustrative 8-bit-index return after PLP. Other saved widths change stack consumption, with the same three opcode boundaries.

```asm
; Source    M   X   Instruction       Interpretation
80:80F5   8   8   PLY               ; Recover Y, then X with the restored index width.
80:80F6   8   8   PLX
80:80F7   8   8   RTS               ; Continue after the call that yielded this task.
```

### 80:80F8

Task completion normalizes widths before clearing its own state.

```asm
; Source    M   X   Instruction       Interpretation
80:80F8   8   8   SEP #$30
80:80FA   8   8   LDX $A0           ; Recover the active record offset.
80:80FC   8   8   STZ $30,X         ; Set its state to zero.
80:80FE   8   8   BRA $80:80B9      ; Continue scanning at the record advance.
```

### 80:8100

One-tick suspension. The initial pushes use the caller index width, illustrated as 8-bit. PHP preserves it for the resume path.

```asm
; Source    M   X   Instruction       Interpretation
80:8100   8   8   PHX               ; Push X and Y before saving status.
80:8101   8   8   PHY
80:8102   8   8   PHP
80:8103   8   8   REP #$20          ; Widen A for the combined state and countdown.
80:8105  16   8   SEP #$10          ; Constrain X to one byte for the record offset.
80:8107  16   8   LDA #$0102        ; Assemble state 2 and countdown 1 in little-endian order.
80:810A  16   8   BRA $80:8116      ; Share the record write and scheduler continuation.
```

### 80:810C

Variable delay uses the incoming low byte of A. The illustrated push width depends on the caller.

```asm
; Source    M   X   Instruction       Interpretation
80:810C   8   8   PHX               ; Save X, Y and status for later resumption.
80:810D   8   8   PHY
80:810E   8   8   PHP
80:810F   8   8   SEP #$30          ; Set both widths to 8 before preparing the record.
80:8111   8   8   XBA               ; Move the incoming low byte to the hidden high half of A.
80:8112   8   8   LDA #$02          ; Install state 2 in the low byte.
80:8114   8   8   REP #$20          ; Expose both bytes for the combined write.
```

### 80:8116

Both suspension paths arrive with a 16-bit accumulator and byte indexes.

```asm
; Source    M   X   Instruction       Interpretation
80:8116  16   8   LDX $A0           ; Load the active record offset.
80:8118  16   8   STA $30,X         ; Set state and countdown in one 16-bit store.
80:811A  16   8   TSC               ; Capture S with the saved status still on the stack.
80:811B  16   8   STA $34,X         ; Save S at record offset 4.
80:811D  16   8   SEP #$30          ; Go back to byte widths for scanning.
80:811F   8   8   BRA $80:80B9      ; Continue at the record advance without restarting the event wait.
```

### 80:8121

Conditional yield, shown for byte accumulator callers. BIT takes its sign from the operand using the current A width.

```asm
; Source    M   X   Instruction       Interpretation
80:8121   8   8   BIT $0B9D         ; Test the sign bit of the scheduler pending byte for an 8-bit A.
80:8124   8   8   BMI $80:8127      ; Sign set takes the suspension path.
80:8126   8   8   RTS               ; If clear, return immediately to the task.
```

### 80:8127

A pending event can suspend the current task and restart at $80:8099 without advancing to the next record.

```asm
; Source    M   X   Instruction       Interpretation
80:8127   8   8   PHX               ; Preserve X, Y and status on the task stack.
80:8128   8   8   PHY
80:8129   8   8   PHP
80:812A   8   8   REP #$20
80:812C  16   8   SEP #$10
80:812E  16   8   LDX $A0           ; Get the active offset with byte indexes.
80:8130  16   8   LDA #$0102        ; Pack state 2 and countdown 1.
80:8133  16   8   STA $30,X         ; Store the pair to the active record.
80:8135  16   8   TSC
80:8136  16   8   STA $34,X         ; Save S after the register and flag pushes.
80:8138  16   8   JMP $8099         ; Jump to the event wait. This path leaves $0B9D untouched.
```

### 80:9A6A

Stage update prefix. The single-byte immediate at $80:9A7D and byte-oriented mapping path support M = 8. No index-size immediate occurs here.

```asm
; Source    M   X   Instruction       Interpretation
80:9A6A   8   8   INC $0B9C         ; Advance the stage clock modulo 256 independently of NMI and scheduler increments.
80:9A6D   8   8   LDA $1F7F
80:9A70   8   8   BNE $80:9A75      ; Nonzero $1F7F bypasses input mapping after the clock increment.
80:9A72   8   8   JSR $E559         ; This revision maps input through $80:E559.
80:9A75   8   8   LDA $1F9F
80:9A78   8   8   BPL $80:9A91      ; A clear sign bit in $1F9F bypasses the following clock test.
80:9A7A   8   8   LDA $0B9C         ; Read the incremented stage clock.
80:9A7D   8   8   AND #$80          ; Isolate bit 7 of the stage clock.
80:9A7F   8   8   BEQ $80:9A91      ; A clear high bit branches to $80:9A91. The following effects are outside this review.
```

### 80:E559

Stage input mapping saves its own previous word. REP fixes the first word load, then SEP selects byte widths for packing.

```asm
; Source    M   X   Instruction       Interpretation
80:E559   8   8   REP #$20
80:E55B  16   8   LDA $0BDE         ; Read the old mapped controller word.
80:E55E  16   8   STA $0BE0         ; Save it before consulting the current raw sample.
80:E561  16   8   SEP #$30
80:E563   8   8   LDA $A7
80:E565   8   8   LSR A
80:E566   8   8   LSR A
80:E567   8   8   AND #$3C
80:E569   8   8   STA $02           ; Put raw $A7 bits 4 through 7 in scratch bits 2 through 5.
80:E56B   8   8   LDA $A8
80:E56D   8   8   AND #$C0
80:E56F   8   8   TSB $02           ; Merge $A8 bits 6 and 7 without shifting.
80:E571   8   8   LDA $A8
80:E573   8   8   LSR A
80:E574   8   8   LSR A
80:E575   8   8   LSR A
80:E576   8   8   LSR A
80:E577   8   8   AND #$03
80:E579   8   8   TSB $02           ; Merge $A8 bits 4 and 5 into scratch bits 0 and 1.
80:E57B   8   8   LDA $A8
80:E57D   8   8   AND #$0F
80:E57F   8   8   STA $0BDF         ; Seed the high mapped byte with the low nibble of $A8.
80:E582   8   8   JSR $E596         ; Call the mapping helper with packed button bits at $02.
80:E585   8   8   REP #$20          ; Return to word width for the gameplay edge calculation.
80:E587  16   8   LDA $0BE0
80:E58A  16   8   EOR #$FFFF        ; Complement the previous mapped word.
80:E58D  16   8   AND $0BDE         ; Keep only bits now set in the mapped word.
80:E590  16   8   STA $0BE2         ; Publish mapped presses without reading the per-NMI press word at $AB.
80:E593  16   8   SEP #$20          ; Return A to 8-bit mode.
80:E595   8   8   RTS               ; Resume the stage caller.
```

## Sources

- `docs/parity/x1-intro/video-holds.md`
- `EnemyExtractor/Cpu65816.cs`

## Open questions

- Static analysis establishes control flow and byte writes. It does not measure interrupt frequency, scanline timing, missed events or a particular replay hold. The older BSNES captures are for a different image.
- The tables have no local check for odd or out-of-range positive offsets. The fourth IRQ entry is present, but this review does not identify a writer of selector $06.
- The inner mapping helper, display transfer routines and service at $80:8822 are call boundaries. The report covers the stage prefix and mapped edge production, not all writers of the stage clock or mapped input.
- Incoming interrupt and saved-task widths can vary. The initial REP makes interrupt widths deterministic. The illustrated 8-bit task pushes and pulls describe matching saved status. A 16-bit A would change which bit BIT tests at $80:8121.
