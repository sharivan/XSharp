# X1 — Transition reset, pending map clears and the task yield at $80:8A45

X1 USA 1.0, SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. The helper takes no register arguments. It requires byte A and indexes, direct page zero, a bank mirroring low WRAM and a current task. It puts $E0 into the Y bytes of all 128 low OAM entries, zeros the 32-byte high table and two construction counters, ORs $07 into pending map requests and yields through $80:8100. OAM transfer and the three fixed-source clears occur separately on an admitted display pass. A resumed ordinary task has X=$FF, the incoming Y and the saved stack address in the accumulator, with byte A visible. The final PLX leaves N set, Z clear and the restored carry unchanged. No caller should treat the result as a success flag. Seven supplied JSR sites have local continuations. The eighth, $80:9B7A, tail-jumps from the retry path. After resumption the existing dispatch return leads to another wait at $80:94DE.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM with D=$0000 | $00A2 | 1 | Pending map fills. TSB merges requests. The display pass shifts four low bits into carry in order. A nonzero high nibble is shifted down for another pass. | `80:8A4A`, `80:8A6E`, `80:8A73`, `80:8A78`, `80:82C8`, `80:82E5`, `80:82F7`, `80:8309`, `80:831B` |
| Low WRAM with D=$0000 | $00A0 | 1 | Current scheduler record offset, in multiples of 16. Distinct from the display gate at $0BA0. | `80:80DA`, `80:80E9`, `80:8116`, `80:812E` |
| Low WRAM with D=$0000 | $00B3 | 1 | Brightness and force-blank shadow. The stepped fade uses the low nibble. | `80:899D`, `80:89AE`, `80:89B8`, `80:8421` |
| Low WRAM with D=$0000 | $00D1 | 1 | Outer route offset. The nested dispatch returns to a separate one-count wait. | `80:94D9`, `80:94DB`, `80:9523` |
| Low WRAM with D=$0000 | $00D2 | 1 | Even major phase offset. Retry sets four and the exhausted branch sets ten. | `80:953F`, `80:956F`, `80:996F`, `80:9B5E`, `80:9B7F`, `80:9DAD` |
| Low WRAM with D=$0000 | $00D3 | 1 | Route-specific subphase or initialization latch. | `80:9550`, `80:9554`, `80:9589`, `80:9976`, `80:9B60` |
| Low WRAM with D=$0000 | $00D4 | 1 | Life-cycle substep. Victory moves from zero to two to four. | `80:9989`, `80:998D`, `80:9BA3`, `80:9BB7`, `80:9BC9` |
| Low WRAM with D=$0000 | $00D7 | 1 | Victory countdown in this phase. A later camera setup reuses the address as a word. | `80:9BC0`, `80:9BC3`, `80:9BCD`, `80:9C7C` |
| Low WRAM with D=$0000 | $00E3 | 1 | Previous OAM entry count. The transition reset leaves this byte alone. | `80:D5BC`, `80:D5E4` |
| Low WRAM with D=$0000 | $00E4 | 1 | Current low-table record count. Reset directly at transition. The normal packing path increments it for each entry. | `80:8A67`, `80:D755`, `80:D5A6`, `80:D5CB`, `80:D5E8` |
| Low WRAM with D=$0000 | $00E5 | 1 | Packed-table byte index. Each full group covers four entries. | `80:8A69`, `80:D75E`, `80:D766`, `80:D5B5` |
| Low WRAM with D=$0000 | $00E6 | 1 | Pending packed bits. The normal end-of-pass cleanup clears this byte separately. | `80:D5AC`, `80:D5B7`, `80:D5EA` |
| OAM shadow in low WRAM | $0701 + 4*i | 1 | Y byte for i from zero through 127. The reset does not rewrite the other three bytes of each record. | `80:8A53`, `80:8A56`, `80:D5D7` |
| OAM shadow in low WRAM | $0900 | 32 | Packed high table for 128 entries. Transferred immediately after the 512-byte low table. | `80:8A61`, `80:D763`, `80:D5B9`, `80:81FC` |
| Scheduler record at $0030 + X, X=$00,$10,...,$60 | +$00 | 1 | Status zero inactive, one fresh, two waiting, three running. A word write also initializes the next byte. | `80:80AB`, `80:80DE`, `80:80ED`, `80:8118`, `80:8143` |
| Scheduler record at $0030 + X, X=$00,$10,...,$60 | +$01 | 1 | Remaining admitted passes for ordinary slots. The one-count wait writes word $0102. A zero variable count wraps on first decrement. | `80:80B5`, `80:8107`, `80:8111`, `80:8118` |
| Scheduler record at $0030 + X, X=$00,$10,...,$60 | +$02 | 2 | Initial program-bank address used by a fresh task. | `80:813E`, `80:80E6` |
| Scheduler record at $0030 + X, X=$00,$10,...,$60 | +$04 | 2 | Saved native stack address after PHX, PHY and PHP. TCS resumes from this word. | `80:811A`, `80:811B`, `80:80F1`, `80:80F3`, `80:8136` |
| Scheduler record at $0030 + X, X=$00,$10,...,$60 | +$06 | 2 | Initial native stack address for the fresh-task path. | `80:8069`, `80:80E0`, `80:80E3`, `80:80E5` |
| Low WRAM with D=$0000 | $0B9D | 1 | Scheduler-ready flag. Set at NMI and cleared when finishing the pass or entering the final slot. Also tested by the ordinary display path. | `80:80A1`, `80:80C6`, `80:80CC`, `80:8195`, `80:83FC` |
| Low WRAM with D=$0000 | $0BA0 | 1 | Second display latch set by NMI and cleared on selected IRQ paths. | `80:8198`, `80:83FF`, `80:84C6`, `80:84F5`, `80:851F` |
| Low WRAM with D=$0000 | $0BA1 | 1 | Normal NMI display selector. Victory explicitly selects zero. | `80:9BD2`, `80:83E5` |
| Low WRAM with D=$0000 | $0BA5 | 1 | Nonzero forces display selector four and bypasses the two-latch test. | `80:83DB`, `80:83DE`, `80:8517` |
| Low WRAM with D=$0000 | $1F80 | 1 | Spare lives. Initial and restored value two. A pre-decrement zero check determines the route. | `80:94FB`, `80:9B54`, `80:9B59`, `80:9DAA` |
| CPU and display registers | $4300 | 7 | Channel-zero transfer setup. First send $0220 bytes from $00:0700. The fixed fills then use mode $09 with a constant zero at $00:FFB0. | `80:81E5`, `80:81F3`, `80:81F9`, `80:81FF`, `80:82D9`, `80:82DF`, `80:82E2` |
| CPU and display registers | $2116 | 2 | Destination word address for pending fills. The first three use $1000 bytes each and the optional fourth uses $0400. | `80:82EC`, `80:82FE`, `80:8310`, `80:8322` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:94E3` | `E7 94` | `80` | `80:94E7` | `80:94DB` | Word at byte offset $00. Initialize the session. |
| `80:94E5` | `3F 95` | `80` | `80:953F` | `80:94DB` | Word at byte offset $02. Dispatch the current route. |
| `80:9544` | `50 95` | `80` | `80:9550` | `80:9541` | Word at byte offset $00. First route gate. |
| `80:9546` | `79 95` | `80` | `80:9579` | `80:9541` | Word at byte offset $02. Preload and checkpoint dispatch. |
| `80:9548` | `76 99` | `80` | `80:9976` | `80:9541` | Word at byte offset $04. Life-cycle phases. |
| `80:954E` | `6A 9D` | `80` | `80:9D6A` | `80:9541` | Word at byte offset $0A. Restore spare lives. |
| `80:95A4` | `1B 99` | `80` | `80:991B` | `80:958B` | Word at byte offset $16. Enter the checkpoint loader. |
| `80:997B` | `89 99` | `80` | `80:9989` | `80:9978` | Word at byte offset $00. Initial substep. |
| `80:9981` | `39 9B` | `80` | `80:9B39` | `80:9978` | Word at byte offset $06. Retry or no spares. |
| `80:9985` | `A3 9B` | `80` | `80:9BA3` | `80:9978` | Word at byte offset $0A. Victory substeps. |
| `80:9BA8` | `B2 9B` | `80` | `80:9BB2` | `80:9BA5` | Word at byte offset $00. Initialize the timer. |
| `80:9BAA` | `C3 9B` | `80` | `80:9BC3` | `80:9BA5` | Word at byte offset $02. Countdown and transfer. |
| `80:83EB` | `F1 83` | `80` | `80:83F1` | `80:83E8` | Word at byte offset $00. Gated display update. |
| `80:83ED` | `28 84` | `80` | `80:8428` | `80:83E8` | Word at byte offset $02. Alternate timing, same gate. |
| `80:83EF` | `58 84` | `80` | `80:8458` | `80:83E8` | Word at byte offset $04. Unconditional display update. |
| `80:84BB` | `C3 84` | `80` | `80:84C3` | `80:84B8` | Word at byte offset $00. Clear IRQ latch. |
| `80:84BD` | `CB 84` | `80` | `80:84CB` | `80:84B8` | Word at byte offset $02. Clear latch and advance. |
| `80:84BF` | `FF 84` | `80` | `80:84FF` | `80:84B8` | Word at byte offset $04. Return to two. |
| `80:84C1` | `15 85` | `80` | `80:8515` | `80:84B8` | Word at byte offset $06. Return directly. |
| `80:8080` | `2C 85` | `80` | `80:852C` | `80:807F` | Immediate start address for task zero. It reaches the dynamic program-bank jump through +$02. |
| `80:8A46` | `4F 8A` | `80` | `80:8A4F` | `80:8A45` | Local reset of the OAM shadow. |
| `80:8A4D` | `00 81` | `80` | `80:8100` | `80:8A4C` | One-count yield without another return address. |
| `80:EA28` | `45 8A` | `80` | `80:8A45` | `80:EA27` | Caller with explicit D and width setup. |
| `80:8D2A` | `71 8A` | `80` | `80:8A71` | `80:8D29` | Second map only. |
| `80:8D2D` | `00 81` | `80` | `80:8100` | `80:8D2C` | Independent wait after the single-bit request. |
| `80:8083` | `3B 81` | `80` | `80:813B` | `80:8082` | Install task zero. |
| `80:8086` | `EC 88` | `80` | `80:88EC` | `80:8085` | Configure map bases and return in byte mode. |
| `80:8095` | `99 80` | `80` | `80:8099` | `80:8094` | Enter the scan. |
| `80:8551` | `45 8A` | `80` | `80:8A45` | `80:8550` | Boot task reset. |
| `80:8554` | `00 81` | `80` | `80:8100` | `80:8553` | Another wait after reset. |
| `80:8139` | `99 80` | `80` | `80:8099` | `80:8138` | Conditional restart at scheduler entry. |
| `80:B2E7` | `21 81` | `80` | `80:8121` | `80:B2E6` | Conditional yield with wide incoming indexes. |
| `80:89B2` | `0C 81` | `80` | `80:810C` | `80:89B1` | Use the current X as a delay. |
| `80:89BB` | `00 81` | `80` | `80:8100` | `80:89BA` | Suspend after setting force blank. |
| `80:94DF` | `00 81` | `80` | `80:8100` | `80:94DE` | Independent outer loop wait. |
| `80:953D` | `45 8A` | `80` | `80:8A45` | `80:953C` | Initial session tail jump. |
| `80:955A` | `55 DB` | `80` | `80:DB55` | `80:9559` | Clear working records separately. |
| `80:955D` | `CB 8B` | `80` | `80:8BCB` | `80:955C` | Disable HDMA separately. |
| `80:9560` | `45 8A` | `80` | `80:8A45` | `80:955F` | First route visit. |
| `80:993A` | `45 8A` | `80` | `80:8A45` | `80:9939` | Checkpoint reset. |
| `80:993F` | `11 80 82` | encoded | `82:8011` | `80:993E` | Full 24-bit resource request. |
| `80:9943` | `00 81` | `80` | `80:8100` | `80:9942` | Additional checkpoint wait. |
| `80:999F` | `45 8A` | `80` | `80:8A45` | `80:999E` | Life-cycle reset. |
| `80:99A2` | `00 81` | `80` | `80:8100` | `80:99A1` | Second wait before the long store. |
| `80:9B65` | `95 89` | `80` | `80:8995` | `80:9B64` | Fade before retry. |
| `80:9B7B` | `45 8A` | `80` | `80:8A45` | `80:9B7A` | Tail call from retry. No return to $9B7D. |
| `80:9BD0` | `95 89` | `80` | `80:8995` | `80:9BCF` | Victory fade. |
| `80:9BE9` | `45 8A` | `80` | `80:8A45` | `80:9BE8` | First victory wait. |
| `80:9BFD` | `45 8A` | `80` | `80:8A45` | `80:9BFC` | Second victory wait. |
| `80:9C3C` | `11 80 82` | encoded | `82:8011` | `80:9C3B` | Long request before stage nine. |
| `80:9C4E` | `45 8A` | `80` | `80:8A45` | `80:9C4D` | Conditional third reset. |
| `80:9C51` | `00 81` | `80` | `80:8100` | `80:9C50` | Immediate additional wait. |
| `80:9D83` | `00 80 82` | encoded | `82:8000` | `80:9D82` | Long call before restoring lives. |
| `80:9D89` | `11 80 82` | encoded | `82:8011` | `80:9D88` | Second long call before restoring lives. |
| `80:9DA3` | `45 8A` | `80` | `80:8A45` | `80:9DA2` | Reset before restoring the spare count. |
| `80:D77E` | `E2 D5` | `80` | `80:D5E2` | `80:D77D` | Table-full bookkeeping. |
| `00:FFA5` | `68 81 80` | encoded | `80:8168` | `00:FFA4` | NMI trampoline containing bank $80. |
| `00:FFA9` | `A1 84 80` | encoded | `80:84A1` | `00:FFA8` | IRQ trampoline containing bank $80. |
| `80:8186` | `D9 83` | `80` | `80:83D9` | `80:8185` | Choose display work. |
| `80:8405` | `E3 81` | `80` | `80:81E3` | `80:8404` | Gated OAM call. |
| `80:8408` | `C8 82` | `80` | `80:82C8` | `80:8407` | Gated pending clears. |
| `80:8459` | `E3 81` | `80` | `80:81E3` | `80:8458` | Unconditional OAM call. |
| `80:845C` | `C8 82` | `80` | `80:82C8` | `80:845B` | Unconditional pending clears. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:8A45

Transition entry. M8, X8, D=0.

```asm
; Source    M   X   Instruction       Interpretation
80:8A45   8   8   JSR $8A4F         ; The local JSR returns with X=$FF, A=$E0 and Y untouched.
80:8A48   8   8   LDA #$07          ; Select bits 0 through 2 together.
80:8A4A   8   8   TSB $A2           ; TSB retains any already set bits, including bit three. Its Z result does not survive the final PLX.
80:8A4C   8   8   JMP $8100         ; Tail-jump to the one-count suspension. No new return address is pushed.
```

### 80:8A4F

Reset only the OAM shadow fields used for hiding and packing.

```asm
; Source    M   X   Instruction       Interpretation
80:8A4F   8   8   LDX #$00          ; Start at zero with an eight-bit X.
80:8A51   8   8   LDA #$E0          ; Keep $E0 throughout both loops.
80:8A53   8   8   STA $0701,X       ; First page of 64 Y bytes.
80:8A56   8   8   STA $0801,X       ; Second page of 64 Y bytes.
80:8A59   8   8   DEX               ; Four decrements implement a minus-four stride with byte wrap.
80:8A5A   8   8   DEX
80:8A5B   8   8   DEX
80:8A5C   8   8   DEX
80:8A5D   8   8   BNE $80:8A53      ; Order is $00,$FC,$F8 through $04. Exit at zero before rewriting the first pair.
80:8A5F   8   8   LDX #$1F          ; Count the high table backward from 31.
80:8A61   8   8   STZ $0900,X       ; Clear one packed group per visit.
80:8A64   8   8   DEX
80:8A65   8   8   BPL $80:8A61      ; Exit with X=$FF after index zero.
80:8A67   8   8   STZ $E4           ; Reset the active entry count.
80:8A69   8   8   STZ $E5           ; Reset the packed-table cursor. The prior count and packing accumulator are separate bytes.
80:8A6B   8   8   RTS               ; No display request or yield at this entry.
```

### 80:8A6C

Single-bit request entries.

```asm
; Source    M   X   Instruction       Interpretation
80:8A6C   8   8   LDA #$01
80:8A6E   8   8   TSB $A2           ; Request the first clear only.
80:8A70   8   8   RTS               ; RTS leaves the TSB zero result for the caller.
```

### 80:8A71

Single-bit request entries.

```asm
; Source    M   X   Instruction       Interpretation
80:8A71   8   8   LDA #$02
80:8A73   8   8   TSB $A2           ; Request the second clear only.
80:8A75   8   8   RTS
```

### 80:8A76

Single-bit request entries.

```asm
; Source    M   X   Instruction       Interpretation
80:8A76   8   8   LDA #$04
80:8A78   8   8   TSB $A2           ; Request the third clear only. All three preserve X, Y and carry and leave the chosen mask in A.
80:8A7A   8   8   RTS
```

### 80:EA1D

Independent width and bank-local call evidence.

```asm
; Source    M   X   Instruction       Interpretation
80:EA1D   8   8   PHP
80:EA1E   8   8   REP #$20          ; The following path uses 16-bit A and 8-bit indexes.
```

### 80:EA20

Independent width and bank-local call evidence.

```asm
; Source    M   X   Instruction       Interpretation
80:EA20  16   8   PHD               ; Preserve the incoming direct page.
80:EA21  16   8   LDA #$0000
80:EA24  16   8   TCD               ; Bind D to zero.
80:EA25  16   8   SEP #$30          ; Force both byte widths before calling.
```

### 80:EA27

Independent width and bank-local call evidence.

```asm
; Source    M   X   Instruction       Interpretation
80:EA27   8   8   JSR $8A45         ; Program bank $80 supplies the high byte of $8A45.
80:EA2A   8   8   JSR $8BCB         ; Continue only on resumption. Here the HDMA reset follows the wait.
```

### 80:8D23

A caller of the bit-one variant.

```asm
; Source    M   X   Instruction       Interpretation
80:8D23   8   8   JSR $8100
80:8D26   8   8   JSR $935D
80:8D29   8   8   JSR $8A71         ; Request just $02 without resetting OAM.
80:8D2C   8   8   JSR $8100         ; This caller supplies its own separate suspension.
80:8D2F   8   8   JSR $9390         ; Resume after it.
```

### 80:801B

Normal task data bank.

```asm
; Source    M   X   Instruction       Interpretation
80:801B   8   8   LDA #$86
80:801D   8   8   PHA
80:801E   8   8   PLB               ; Set DB to $86. Low WRAM and device registers are mirrored here. Short subroutine targets still use PB.
```

### 80:805D

Install the first bank $80 task.

```asm
; Source    M   X   Instruction       Interpretation
80:805D  16  16   LDX #$02FF        ; Establish the scheduler stack.
80:8060  16  16   TXS
80:8061  16  16   SEP #$10          ; Narrow indexes while A remains a word.
```

### 80:8063

Install the first bank $80 task.

```asm
; Source    M   X   Instruction       Interpretation
80:8063  16   8   LDX #$00
80:8065  16   8   TXY
80:8066  16   8   LDA $8067,Y       ; Read an initial stack top from the data bank.
80:8069  16   8   STA $36,X         ; Initialize each task stack word.
80:806B  16   8   INY
80:806C  16   8   INY
80:806D  16   8   TXA
80:806E  16   8   CLC
80:806F  16   8   ADC #$0010        ; Move to the next 16-byte record.
80:8072  16   8   TAX
80:8073  16   8   CPX #$70          ; Seven records in total.
80:8075  16   8   BNE $80:8066
80:8077  16   8   LDA #$0D37
80:807A  16   8   STA $0BA6
80:807D  16   8   LDX #$00
80:807F  16   8   LDA #$852C        ; The start address is $852C in program bank $80.
80:8082  16   8   JSR $813B         ; Register task zero.
80:8085  16   8   JSR $88EC         ; The setup below returns with byte widths.
```

### 80:88EC

Startup map-base registers and width normalization.

```asm
; Source    M   X   Instruction       Interpretation
80:88EC  16   8   REP #$20
80:88EE  16   8   STZ $B4
80:88F0  16   8   STZ $B6
80:88F2  16   8   STZ $B8
80:88F4  16   8   STZ $BA
80:88F6  16   8   STZ $BC
80:88F8  16   8   STZ $BE
80:88FA  16   8   SEP #$30          ; Set byte widths after clearing scroll words.
```

### 80:88FC

Startup map-base registers and width normalization.

```asm
; Source    M   X   Instruction       Interpretation
80:88FC   8   8   LDA #$09
80:88FE   8   8   STA $2105
80:8901   8   8   LDA #$51
80:8903   8   8   STA $2107         ; BG1 screen register $51 selects base word $5000.
80:8906   8   8   LDA #$59
80:8908   8   8   STA $2108         ; BG2 value $59 selects $5800.
80:890B   8   8   LDA #$0A
80:890D   8   8   STA $2109         ; BG3 value $0A selects $0800.
80:8910   8   8   LDA #$11
80:8912   8   8   STA $210B
80:8915   8   8   LDA #$00
80:8917   8   8   STA $210C
80:891A   8   8   RTS
```

### 80:8088

Enter the task scanner.

```asm
; Source    M   X   Instruction       Interpretation
80:8088   8   8   LDA #$80
80:808A   8   8   STA $B3           ; Start with the display blanked.
80:808C   8   8   LDA #$B1
80:808E   8   8   STA $C2
80:8090   8   8   STA $4200         ; Set the initial interrupt control byte.
80:8093   8   8   CLI
80:8094   8   8   JMP $8099         ; Enter the bank-local scheduler with byte registers.
```

### 80:813B

Register a start address, using word A at the cited call.

```asm
; Source    M   X   Instruction       Interpretation
80:813B  16   8   PHP
80:813C  16   8   REP #$20
80:813E  16   8   STA $32,X         ; Save a 16-bit address for the dynamic jump in bank $80.
80:8140  16   8   LDA #$0101
80:8143  16   8   STA $30,X         ; Set status one and the initial count one.
80:8145  16   8   PLP               ; Restore the calling widths.
```

### 80:8146

Register a start address, using word A at the cited call.

```asm
; Source    M   X   Instruction       Interpretation
80:8146  16   8   RTS               ; Return to the local caller.
```

### 80:852C

The initial task also uses the combined helper.

```asm
; Source    M   X   Instruction       Interpretation
80:852C   8   8   LDY #$20
80:852E   8   8   JSR $B301
80:8531   8   8   JSR $8100         ; Yield after the first request.
80:8534   8   8   LDY #$2C
80:8536   8   8   JSR $B301
80:8539   8   8   JSR $8100         ; Yield after the second request.
80:853C   8   8   LDY #$5E
80:853E   8   8   JSL $828011       ; Long call with a three-byte operand.
80:8542   8   8   LDX #$00
80:8544   8   8   JSR $8B90
80:8547   8   8   LDX #$01
80:8549   8   8   JSR $8B90
80:854C   8   8   LDA #$17
80:854E   8   8   STA $C0
80:8550   8   8   JSR $8A45         ; Prepare the shadow, set the request bits and suspend.
80:8553   8   8   JSR $8100         ; Explicitly suspend again after the first resume.
```

### 80:8099

Scheduler scan, fresh task, continuation and termination.

```asm
; Source    M   X   Instruction       Interpretation
80:8099   8   8   REP #$10          ; The following path uses 8-bit A and 16-bit indexes.
```

### 80:809B

Scheduler scan, fresh task, continuation and termination.

```asm
; Source    M   X   Instruction       Interpretation
80:809B   8  16   LDX #$02FF
80:809E   8  16   TXS               ; Reset the scheduler stack to $02FF.
80:809F   8  16   SEP #$30          ; Use byte widths at the start of the scan.
```

### 80:80A1

Scheduler scan, fresh task, continuation and termination.

```asm
; Source    M   X   Instruction       Interpretation
80:80A1   8   8   LDA $0B9D
80:80A4   8   8   BEQ $80:80A1      ; Wait until the interrupt latch is nonzero.
80:80A6   8   8   INC $0B9B         ; Count a scheduler pass.
80:80A9   8   8   LDX #$00
80:80AB   8   8   LDA $30,X
80:80AD   8   8   CMP #$01
80:80AF   8   8   BEQ $80:80DA      ; A fresh task enters through the indirect jump.
80:80B1   8   8   CMP #$02
80:80B3   8   8   BNE $80:80B9      ; Only state two decrements a normal sleep byte.
80:80B5   8   8   DEC $31,X         ; Count one becomes zero on the next admitted scan of this slot.
80:80B7   8   8   BEQ $80:80E9      ; Reconstruct the suspended task stack at zero.
80:80B9   8   8   TXA               ; A yield returns here with X equal to the current record offset.
80:80BA   8   8   CLC
80:80BB   8   8   ADC #$10          ; Advance to the next 16-byte slot.
80:80BD   8   8   TAX
80:80BE   8   8   CPX #$60
80:80C0   8   8   BEQ $80:80CC      ; Offset $60 has a separate branch.
80:80C2   8   8   CPX #$70
80:80C4   8   8   BNE $80:80AB
80:80C6   8   8   STZ $0B9D         ; The end of the scan clears the latch.
80:80C9   8   8   JMP $8099
```

### 80:80CC

Scheduler scan, fresh task, continuation and termination.

```asm
; Source    M   X   Instruction       Interpretation
80:80CC   8   8   STZ $0B9D         ; Clear it before servicing the special last slot.
80:80CF   8   8   LDA $30,X
80:80D1   8   8   CMP #$01
80:80D3   8   8   BEQ $80:80DA
80:80D5   8   8   BCS $80:80E9      ; For this special slot, status two or above resumes without a countdown decrement.
80:80D7   8   8   JMP $8099
```

### 80:80DA

Scheduler scan, fresh task, continuation and termination.

```asm
; Source    M   X   Instruction       Interpretation
80:80DA   8   8   STX $A0           ; Publish the selected offset.
80:80DC   8   8   LDA #$03
80:80DE   8   8   STA $30,X         ; Mark the record running.
80:80E0   8   8   LDA $37,X
80:80E2   8   8   XBA
80:80E3   8   8   LDA $36,X
80:80E5   8   8   TCS               ; Install the initial stack address from bytes +$06 and +$07.
80:80E6   8   8   JMP ($0032,X)     ; Jump through the WRAM word in the current program bank. It is a dynamic pointer.
```

### 80:80E9

Scheduler scan, fresh task, continuation and termination.

```asm
; Source    M   X   Instruction       Interpretation
80:80E9   8   8   STX $A0           ; Republish the resumed task offset.
80:80EB   8   8   LDA #$03
80:80ED   8   8   STA $30,X         ; Mark it running again.
80:80EF   8   8   REP #$30
```

### 80:80F1

Scheduler scan, fresh task, continuation and termination.

```asm
; Source    M   X   Instruction       Interpretation
80:80F1  16  16   LDA $34,X         ; Load the saved stack word into A.
80:80F3  16  16   TCS               ; TCS leaves the word in A.
80:80F4  16  16   PLP               ; Pull the pre-suspension flags before restoring indexes.
```

### 80:80F5

Scheduler scan, fresh task, continuation and termination.

```asm
; Source    M   X   Instruction       Interpretation
80:80F5   8   8   PLY               ; Restore Y in its original width.
80:80F6   8   8   PLX               ; Restore X and set N and Z from it. For the combined helper X is $FF.
80:80F7   8   8   RTS               ; Pop the existing return address, including on a tail call.
```

### 80:80F8

Scheduler scan, fresh task, continuation and termination.

```asm
; Source    M   X   Instruction       Interpretation
80:80F8   8   8   SEP #$30
80:80FA   8   8   LDX $A0
80:80FC   8   8   STZ $30,X         ; A separate exit path clears task status.
80:80FE   8   8   BRA $80:80B9
```

### 80:8100

One-count wait, variable wait and conditional restart.

```asm
; Source    M   X   Instruction       Interpretation
80:8100   8   8   PHX               ; Save X at the point of suspension.
80:8101   8   8   PHY               ; Save Y unchanged.
80:8102   8   8   PHP               ; Save status including carry.
80:8103   8   8   REP #$20
```

### 80:8105

One-count wait, variable wait and conditional restart.

```asm
; Source    M   X   Instruction       Interpretation
80:8105  16   8   SEP #$10
80:8107  16   8   LDA #$0102        ; The status word stores state two in the low byte and count one in the high byte.
80:810A  16   8   BRA $80:8116      ; Skip the variable-count setup.
```

### 80:810C

One-count wait, variable wait and conditional restart.

```asm
; Source    M   X   Instruction       Interpretation
80:810C   8   8   PHX               ; Alternate entry accepts a count in the incoming low A byte.
80:810D   8   8   PHY
80:810E   8   8   PHP
80:810F   8   8   SEP #$30
80:8111   8   8   XBA               ; Move that byte to the high accumulator half.
80:8112   8   8   LDA #$02          ; Insert status two below the count.
80:8114   8   8   REP #$20
```

### 80:8116

One-count wait, variable wait and conditional restart.

```asm
; Source    M   X   Instruction       Interpretation
80:8116  16   8   LDX $A0           ; Get the current task offset.
80:8118  16   8   STA $30,X         ; Store the packed status and count.
80:811A  16   8   TSC               ; Copy the native 16-bit stack pointer after the three pushes.
80:811B  16   8   STA $34,X         ; Save it in the task record.
80:811D  16   8   SEP #$30
```

### 80:811F

One-count wait, variable wait and conditional restart.

```asm
; Source    M   X   Instruction       Interpretation
80:811F   8   8   BRA $80:80B9      ; Continue at the next task now. The eventual RTS is at $80:80F7.
```

### 80:8121

One-count wait, variable wait and conditional restart.

```asm
; Source    M   X   Instruction       Interpretation
80:8121   8  16   BIT $0B9D         ; The separate conditional variant tests the sign bit of $0B9D.
80:8124   8  16   BMI $80:8127
80:8126   8  16   RTS               ; A clear sign returns immediately.
```

### 80:8127

One-count wait, variable wait and conditional restart.

```asm
; Source    M   X   Instruction       Interpretation
80:8127   8  16   PHX               ; At the sampled call indexes are wide before the pushes.
80:8128   8  16   PHY
80:8129   8  16   PHP
80:812A   8  16   REP #$20
```

### 80:812C

One-count wait, variable wait and conditional restart.

```asm
; Source    M   X   Instruction       Interpretation
80:812C  16  16   SEP #$10          ; The following path uses 16-bit A and 8-bit indexes.
```

### 80:812E

One-count wait, variable wait and conditional restart.

```asm
; Source    M   X   Instruction       Interpretation
80:812E  16   8   LDX $A0
80:8130  16   8   LDA #$0102
80:8133  16   8   STA $30,X         ; On a set sign this variant also sets state two and count one.
80:8135  16   8   TSC
80:8136  16   8   STA $34,X
80:8138  16   8   JMP $8099         ; Restart the scheduler rather than continuing at the next slot.
```

### 80:B2DC

Caller of the conditional suspension.

```asm
; Source    M   X   Instruction       Interpretation
80:B2DC   8  16   LDA $FA
80:B2DE   8  16   AND #$1F          ; Only when the low five bits of this counter are clear.
80:B2E0   8  16   BNE $80:B2ED
80:B2E2   8  16   PHX               ; Protect the wide indexes.
80:B2E3   8  16   PHY
80:B2E4   8  16   PHP
80:B2E5   8  16   PHB
80:B2E6   8  16   JSR $8121         ; This conditional variant can return immediately.
80:B2E9   8  16   PLB               ; The caller also restores DB and status.
80:B2EA   8  16   PLP
```

### 80:B2EB

Caller of the conditional suspension.

```asm
; Source    M   X   Instruction       Interpretation
80:B2EB   8  16   PLY
80:B2EC   8  16   PLX               ; Caller of the conditional suspension.
```

### 80:8995

Stepped fade preceding several reset calls.

```asm
; Source    M   X   Instruction       Interpretation
80:8995   8   8   SEP #$10
80:8997   8   8   LDX #$02          ; The normal entry uses count two.
80:8999   8   8   LDY #$01          ; The brightness step is one.
80:899B   8   8   SEP #$30
80:899D   8   8   LDA $B3
80:899F   8   8   AND #$0F          ; Stop at a zero low nibble.
80:89A1   8   8   BEQ $80:89B6
80:89A3   8   8   STY $00
80:89A5   8   8   LDA $B3
80:89A7   8   8   SEC
80:89A8   8   8   SBC $00
80:89AA   8   8   BPL $80:89AE      ; Saturate a negative subtraction to zero.
80:89AC   8   8   LDA #$00
80:89AE   8   8   STA $B3           ; Update the brightness shadow.
80:89B0   8   8   TXA               ; Pass X as the next delay.
80:89B1   8   8   JSR $810C         ; Use the variable-count suspension. The resumed X and Y retain the two constants.
80:89B4   8   8   BRA $80:899B
```

### 80:89B6

Stepped fade preceding several reset calls.

```asm
; Source    M   X   Instruction       Interpretation
80:89B6   8   8   LDA #$80          ; Set force blank.
80:89B8   8   8   STA $B3
80:89BA   8   8   JMP $8100         ; Finish with the one-count suspension.
```

### 80:94D1

Common route loop and the caller beneath the tail jumps.

```asm
; Source    M   X   Instruction       Interpretation
80:94D1   8   8   STZ $D1           ; Clear the four selectors.
80:94D3   8   8   STZ $D2
80:94D5   8   8   STZ $D3
80:94D7   8   8   STZ $D4
80:94D9   8   8   LDX $D1
80:94DB   8   8   JSR ($94E3,X)     ; Push a return to $94DE and dispatch in bank $80.
80:94DE   8   8   JSR $8100         ; A returned phase always performs this additional wait.
80:94E1   8   8   BRA $80:94D9      ; Reread the outer mode only after that wait.
```

### 80:94E7

Session bootstrap and stage routing.

```asm
; Source    M   X   Instruction       Interpretation
80:94E7   8   8   STZ $1F7A
80:94EA   8   8   STZ $1F7B
80:94ED   8   8   STZ $1F7C
80:94F0   8   8   STZ $1F7D
80:94F3   8   8   STZ $1F7E
80:94F6   8   8   STZ $1F7F
80:94F9   8   8   LDA #$02
80:94FB   8   8   STA $1F80         ; Start with two spare lives.
80:94FE   8   8   LDA #$10
80:9500   8   8   STA $1F9A
80:9503   8   8   STZ $1F99
80:9506   8   8   STZ $1F9B         ; Clear the initial route gate.
80:9509   8   8   STZ $1F82
80:950C   8   8   STZ $1F9C
80:950F   8   8   REP #$20
```

### 80:9511

Session bootstrap and stage routing.

```asm
; Source    M   X   Instruction       Interpretation
80:9511  16   8   STZ $1F83
80:9514  16   8   STZ $1F85
80:9517  16   8   SEP #$20          ; The following path uses 8-bit A and 8-bit indexes.
```

### 80:9519

Session bootstrap and stage routing.

```asm
; Source    M   X   Instruction       Interpretation
80:9519   8   8   JSR $9F01
80:951C   8   8   LDA #$40
80:951E   8   8   STA $1F98
80:9521   8   8   LDA #$02
80:9523   8   8   STA $D1           ; Change the outer mode to offset two.
80:9525   8   8   STZ $D2           ; Set the next major phase to zero.
80:9527   8   8   STZ $D3
80:9529   8   8   LDX #$00
80:952B   8   8   JSR $8B90
80:952E   8   8   LDX #$01
80:9530   8   8   JSR $8B90
80:9533   8   8   JSR $891B
80:9536   8   8   JSR $DB55         ; This is a separate bulk object reset.
80:9539   8   8   JSR $8BCB
80:953C   8   8   JMP $8A45         ; Tail-jump to the combined helper with the return to $94DE still on the stack.
```

### 80:953F

Session bootstrap and stage routing.

```asm
; Source    M   X   Instruction       Interpretation
80:953F   8   8   LDX $D2           ; Main phase uses a byte offset.
80:9541   8   8   JMP ($9544,X)     ; The nested dispatch is a jump and preserves the same return address.
```

### 80:9550

Stage route and checkpoint selector.

```asm
; Source    M   X   Instruction       Interpretation
80:9550   8   8   LDX $D3
80:9552   8   8   BNE $80:9576      ; Reentry bypasses the one-time setup.
80:9554   8   8   INC $D3           ; Claim the first visit before suspending.
80:9556   8   8   JSR $891B
80:9559   8   8   JSR $DB55         ; Clear the working records.
80:955C   8   8   JSR $8BCB         ; Disable the HDMA records.
80:955F   8   8   JSR $8A45         ; Yield before evaluating $1F9B.
80:9562   8   8   LDA $1F9B         ; Sample the route gate on resume.
80:9565   8   8   BNE $80:9576      ; Nonzero selects the other route.
80:9567   8   8   STZ $1F7A
80:956A   8   8   STZ $1F99
80:956D   8   8   LDA #$02
80:956F   8   8   STA $D2           ; Zero installs phase two.
80:9571   8   8   STZ $D3
80:9573   8   8   STZ $D4
80:9575   8   8   RTS
```

### 80:9576

Stage route and checkpoint selector.

```asm
; Source    M   X   Instruction       Interpretation
80:9576   8   8   JMP $BCD1         ; Separate destination for the alternate route.
```

### 80:9579

Stage route and checkpoint selector.

```asm
; Source    M   X   Instruction       Interpretation
80:9579   8   8   REP #$20          ; The following path uses 16-bit A and 8-bit indexes.
```

### 80:957B

Stage route and checkpoint selector.

```asm
; Source    M   X   Instruction       Interpretation
80:957B  16   8   LDA $1E50
80:957E  16   8   STA $1E6C
80:9581  16   8   LDA $1E90
80:9584  16   8   STA $1EAC
80:9587  16   8   SEP #$20          ; Return to byte widths before selecting the subphase.
```

### 80:9589

Stage route and checkpoint selector.

```asm
; Source    M   X   Instruction       Interpretation
80:9589   8   8   LDX $D3
80:958B   8   8   JMP ($958E,X)     ; Offset $16 reaches the checkpoint loader.
```

### 80:991B

Checkpoint transition and life-cycle subphase table.

```asm
; Source    M   X   Instruction       Interpretation
80:991B   8   8   LDA #$09
80:991D   8   8   STA $2105
80:9920   8   8   LDA #$01
80:9922   8   8   STA $7EFFC6
80:9926   8   8   LDX #$00
80:9928   8   8   JSR $8B90
80:992B   8   8   LDX #$01
80:992D   8   8   JSR $8B90
80:9930   8   8   JSR $891B
80:9933   8   8   JSR $DB55         ; Clear records outside the combined helper.
80:9936   8   8   JSR $8BCB
80:9939   8   8   JSR $8A45         ; Suspend after display setup.
80:993C   8   8   LDY #$12          ; Select the next request only after resuming.
80:993E   8   8   JSL $828011       ; The bank is part of the long operand.
80:9942   8   8   JSR $8100         ; An independent one-count wait follows.
80:9945   8   8   LDX #$01
80:9947   8   8   JSR $8B90
80:994A   8   8   LDY #$20
80:994C   8   8   JSR $B301
80:994F   8   8   JSR $8100         ; Suspend again after selector $20.
80:9952   8   8   LDA $1F7A         ; Derive a new selector from the stage number.
80:9955   8   8   ASL A
80:9956   8   8   CLC
80:9957   8   8   ADC #$04
80:9959   8   8   TAY
80:995A   8   8   JSR $B301
80:995D   8   8   STZ $1F81         ; Reset the route byte.
80:9960   8   8   LDA $1F7F
80:9963   8   8   BEQ $80:996A
80:9965   8   8   LDA #$03
80:9967   8   8   STA $1F81
80:996A   8   8   JSR $9F0F         ; Enter the loader.
80:996D   8   8   LDA #$04
80:996F   8   8   STA $D2           ; Continue with major phase four.
80:9971   8   8   STZ $D3
80:9973   8   8   STZ $D4
80:9975   8   8   RTS
```

### 80:9976

Checkpoint transition and life-cycle subphase table.

```asm
; Source    M   X   Instruction       Interpretation
80:9976   8   8   LDX $D3
80:9978   8   8   JMP ($997B,X)     ; The life-cycle dispatcher also jumps without another return address.
```

### 80:9989

Life-cycle initialization.

```asm
; Source    M   X   Instruction       Interpretation
80:9989   8   8   LDX $D4
80:998B   8   8   BNE $80:99D7      ; Only the first substep runs this sequence.
80:998D   8   8   INC $D4           ; Set the guard before waiting.
80:998F   8   8   LDX #$00
80:9991   8   8   JSR $8B90
80:9994   8   8   LDX #$01
80:9996   8   8   JSR $8B90
80:9999   8   8   LDY #$20
80:999B   8   8   JSR $B301         ; Pass selector $20.
80:999E   8   8   JSR $8A45         ; Reset and suspend without the immediately preceding bulk clear used elsewhere.
80:99A1   8   8   JSR $8100         ; Explicit second one-count suspension.
80:99A4   8   8   LDA #$00
80:99A6   8   8   STA $7F8400       ; The long zero store occurs after both resumptions.
80:99AA   8   8   LDY #$2A
80:99AC   8   8   JSR $B301
80:99AF   8   8   LDA $1F82         ; A flag gates another clearing operation.
80:99B2   8   8   BNE $80:99B7
80:99B4   8   8   JSR $DB70
80:99B7   8   8   JSR $9DB4
80:99BA   8   8   LDA #$01
80:99BC   8   8   STA $1F82         ; Remember setup completion.
80:99BF   8   8   REP #$20
```

### 80:99C1

Life-cycle initialization.

```asm
; Source    M   X   Instruction       Interpretation
80:99C1  16   8   LDA $1E50
80:99C4  16   8   STA $D7           ; Save the prior camera word before the offset.
80:99C6  16   8   SEC
80:99C7  16   8   SBC #$0100
80:99CA  16   8   STA $1E50
80:99CD  16   8   SEC
80:99CE  16   8   SBC #$0020
80:99D1  16   8   STA $1E6C
80:99D4  16   8   SEP #$20
```

### 80:99D6

Life-cycle initialization.

```asm
; Source    M   X   Instruction       Interpretation
80:99D6   8   8   RTS               ; Return to the local caller.
```

### 80:9B39

Spare-life choice and the supplied tail-call site.

```asm
; Source    M   X   Instruction       Interpretation
80:9B39   8   8   INC $0B9C
80:9B3C   8   8   JSR $D203
80:9B3F   8   8   JSR $DC4C
80:9B42   8   8   JSR $D585         ; Finish ordinary OAM preparation before testing transition admission.
80:9B45   8   8   LDA $1F0B
80:9B48   8   8   BEQ $80:9B85      ; A clear flag returns directly.
80:9B4A   8   8   LDY #$04
80:9B4C   8   8   JSR $8873
80:9B4F   8   8   LDA #$F1
80:9B51   8   8   JSR $888B
80:9B54   8   8   LDA $1F80
80:9B57   8   8   BEQ $80:9B7D      ; Test the spare count before decrement.
80:9B59   8   8   DEC $1F80         ; One spare still permits retry even though it becomes zero.
80:9B5C   8   8   LDA #$04
80:9B5E   8   8   STA $D2           ; Commit retry phase four and reset its nested selectors before fading.
80:9B60   8   8   STZ $D3
80:9B62   8   8   STZ $D4
80:9B64   8   8   JSR $8995         ; The fade itself uses a different wait variant.
80:9B67   8   8   LDX #$00
80:9B69   8   8   JSR $8B90
80:9B6C   8   8   LDX #$01
80:9B6E   8   8   JSR $8B90
80:9B71   8   8   JSR $891B
80:9B74   8   8   JSR $DB55         ; Bulk-clear working records.
80:9B77   8   8   JSR $8BCB
80:9B7A   8   8   JMP $8A45         ; No local continuation at $9B7D. The eventual RTS reaches the caller beneath the three nested jumps.
```

### 80:9B7D

Spare-life choice and the supplied tail-call site.

```asm
; Source    M   X   Instruction       Interpretation
80:9B7D   8   8   LDA #$0A          ; Already zero instead selects phase ten.
80:9B7F   8   8   STA $D2
80:9B81   8   8   STZ $D3
80:9B83   8   8   STZ $D4
80:9B85   8   8   RTS               ; This path returns to the route loop without the reset call here.
```

### 80:9BA3

Victory substeps.

```asm
; Source    M   X   Instruction       Interpretation
80:9BA3   8   8   LDX $D4
80:9BA5   8   8   JMP ($9BA8,X)     ; Offset two selects the countdown path.
```

### 80:9BB2

Victory reset passes and optional stage-nine path.

```asm
; Source    M   X   Instruction       Interpretation
80:9BB2   8   8   STZ $1F82
80:9BB5   8   8   LDA #$02
80:9BB7   8   8   STA $D4           ; Install step two.
80:9BB9   8   8   LDY #$02
80:9BBB   8   8   JSR $8873
80:9BBE   8   8   LDA #$3C
80:9BC0   8   8   STA $D7           ; Load 60.
80:9BC2   8   8   RTS
```

### 80:9BC3

Victory reset passes and optional stage-nine path.

```asm
; Source    M   X   Instruction       Interpretation
80:9BC3   8   8   DEC $D7           ; Predecrement on later entries.
80:9BC5   8   8   BNE $80:9BC2      ; Return while nonzero.
80:9BC7   8   8   LDA #$04
80:9BC9   8   8   STA $D4           ; Change the substep before any yield.
80:9BCB   8   8   LDA #$3C
80:9BCD   8   8   STA $D7
80:9BCF   8   8   JSR $8995         ; Fade to force blank.
80:9BD2   8   8   STZ $0BA1         ; Select ordinary display work.
80:9BD5   8   8   LDX #$00
80:9BD7   8   8   JSR $8B90
80:9BDA   8   8   LDX #$01
80:9BDC   8   8   JSR $8B90
80:9BDF   8   8   JSR $891B
80:9BE2   8   8   JSR $DB55
80:9BE5   8   8   JSR $8BCB
80:9BE8   8   8   JSR $8A45         ; First combined reset.
80:9BEB   8   8   LDA $1FA0         ; Inspect the optional work flag after resumption.
80:9BEE   8   8   BNE $80:9BF3      ; Nonzero skips only the intervening call.
80:9BF0   8   8   JSR $ABB0
80:9BF3   8   8   JSR $891B         ; Both paths repeat setup.
80:9BF6   8   8   JSR $DB55
80:9BF9   8   8   JSR $8BCB
80:9BFC   8   8   JSR $8A45         ; Second combined reset before examining the destination.
80:9BFF   8   8   LDA $1F7B
80:9C02   8   8   CMP #$04
80:9C04   8   8   BEQ $80:9C09      ; Variant four skips the first optional call.
80:9C06   8   8   JSR $EFD4
80:9C09   8   8   JSR $A001
80:9C0C   8   8   BEQ $80:9C13      ; A nonzero result returns through the cleared mode selectors.
80:9C0E   8   8   STZ $D2
80:9C10   8   8   STZ $D3
80:9C12   8   8   RTS
```

### 80:9C13

Victory reset passes and optional stage-nine path.

```asm
; Source    M   X   Instruction       Interpretation
80:9C13   8   8   LDA $1F7B
80:9C16   8   8   CMP #$04
80:9C18   8   8   BNE $80:9C1D
80:9C1A   8   8   JMP $9C8F         ; Variant four takes a separate destination.
```

### 80:9C1D

Victory reset passes and optional stage-nine path.

```asm
; Source    M   X   Instruction       Interpretation
80:9C1D   8   8   BIT $1F7C
80:9C20   8   8   BVS $80:9C0E      ; A set bit six returns to phase zero.
80:9C22   8   8   LDA #$09
80:9C24   8   8   STA $1F7A         ; Otherwise select stage nine.
80:9C27   8   8   LDA #$40
80:9C29   8   8   TSB $1F7C         ; Latch bit six.
80:9C2C   8   8   STZ $1F08
80:9C2F   8   8   LDX #$00
80:9C31   8   8   JSR $8B90
80:9C34   8   8   LDX #$01
80:9C36   8   8   JSR $8B90
80:9C39   8   8   LDY #$12
80:9C3B   8   8   JSL $828011       ; Long call before the next reset.
80:9C3F   8   8   LDY #$20
80:9C41   8   8   JSR $B301
80:9C44   8   8   JSR $891B
80:9C47   8   8   JSR $DB55
80:9C4A   8   8   JSR $8BCB
80:9C4D   8   8   JSR $8A45         ; Third combined reset on this branch only.
80:9C50   8   8   JSR $8100         ; Additional one-count wait, independent of $8A45.
80:9C53   8   8   LDA $1F7A         ; Reload the selected stage on resumption.
80:9C56   8   8   ASL A
80:9C57   8   8   CLC
80:9C58   8   8   ADC #$04
80:9C5A   8   8   TAY
80:9C5B   8   8   JSR $B301
80:9C5E   8   8   LDA #$03
80:9C60   8   8   STA $1F81
80:9C63   8   8   JSR $8100         ; Another explicit wait after the resource selector.
80:9C66   8   8   JSR $DB70
80:9C69   8   8   JSR $9DB4
80:9C6C   8   8   LDA #$04
80:9C6E   8   8   STA $1F12
80:9C71   8   8   STA $1F11
80:9C74   8   8   JSR $8100         ; The camera change follows one more suspension.
80:9C77   8   8   REP #$20
```

### 80:9C79

Victory reset passes and optional stage-nine path.

```asm
; Source    M   X   Instruction       Interpretation
80:9C79  16   8   LDA $1E50
80:9C7C  16   8   STA $D7
80:9C7E  16   8   SEC
80:9C7F  16   8   SBC #$0100
80:9C82  16   8   STA $1E50
80:9C85  16   8   SEC
80:9C86  16   8   SBC #$0020
80:9C89  16   8   STA $1E6C
80:9C8C  16   8   SEP #$20          ; Return in byte mode.
```

### 80:9C8E

Victory reset passes and optional stage-nine path.

```asm
; Source    M   X   Instruction       Interpretation
80:9C8E   8   8   RTS               ; Return to the local caller.
```

### 80:9D6A

Major phase ten restores the session state.

```asm
; Source    M   X   Instruction       Interpretation
80:9D6A   8   8   JSR $8995         ; Fade before the later combined reset.
80:9D6D   8   8   STZ $0BA1
80:9D70   8   8   STZ $1F82
80:9D73   8   8   LDA #$17
80:9D75   8   8   STA $00C0
80:9D78   8   8   JSR $891B
80:9D7B   8   8   JSR $8BCB
80:9D7E   8   8   LDX #$10
80:9D80   8   8   LDY #$00
80:9D82   8   8   JSL $828000       ; Long call with both index arguments set.
80:9D86   8   8   LDY #$12
80:9D88   8   8   JSL $828011
80:9D8C   8   8   JSR $8100         ; Explicit wait precedes reconfiguration.
80:9D8F   8   8   LDX #$00
80:9D91   8   8   JSR $8B90
80:9D94   8   8   LDX #$01
80:9D96   8   8   JSR $8B90
80:9D99   8   8   JSR $891B
80:9D9C   8   8   JSR $DB55
80:9D9F   8   8   JSR $8BCB
80:9DA2   8   8   JSR $8A45         ; The final supplied call has a local continuation.
80:9DA5   8   8   JSR $EFD4         ; Perform follow-up work after resumption.
80:9DA8   8   8   LDA #$02
80:9DAA   8   8   STA $1F80         ; Restore two spare lives.
80:9DAD   8   8   STZ $D2           ; Clear the major and nested selectors.
80:9DAF   8   8   STZ $D3
80:9DB1   8   8   STZ $D4
80:9DB3   8   8   RTS
```

### 80:DB55

Separate bulk reset used by several callers.

```asm
; Source    M   X   Instruction       Interpretation
80:DB55   8   8   PHB
80:DB56   8   8   PHP
80:DB57   8   8   SEP #$30
80:DB59   8   8   LDA #$00
80:DB5B   8   8   PHA
80:DB5C   8   8   PLB               ; Temporarily install data bank zero.
80:DB5D   8   8   REP #$30
```

### 80:DB5F

Separate bulk reset used by several callers.

```asm
; Source    M   X   Instruction       Interpretation
80:DB5F  16  16   LDX #$0BA8        ; Begin at $0BA8.
80:DB62  16  16   LDY #$09D1        ; Clear $09D1 words with a two-byte stride.
80:DB65  16  16   STZ $0000,X
80:DB68  16  16   INX
80:DB69  16  16   INX
80:DB6A  16  16   DEY
80:DB6B  16  16   BNE $80:DB65      ; The last byte is $1F49, below the stage and life bytes.
80:DB6D  16  16   PLP               ; Restore caller widths before restoring DB.
```

### 80:DB6E

Separate bulk reset used by several callers.

```asm
; Source    M   X   Instruction       Interpretation
80:DB6E   8   8   PLB
80:DB6F   8   8   RTS               ; Return to the local caller.
```

### 80:8BCB

Clear the seven HDMA enable records separately.

```asm
; Source    M   X   Instruction       Interpretation
80:8BCB   8   8   STZ $0AA1         ; Begin at $0AA1 with seven bytes per descriptor.
80:8BCE   8   8   STZ $0AA8
80:8BD1   8   8   STZ $0AAF
80:8BD4   8   8   STZ $0AB6
80:8BD7   8   8   STZ $0ABD
80:8BDA   8   8   STZ $0AC4
80:8BDD   8   8   STZ $0ACB         ; Last enable byte.
80:8BE0   8   8   STZ $420C         ; Disable the hardware channels without waiting.
80:8BE3   8   8   RTS
```

### 80:D5A4

Ordinary end-of-pass OAM bookkeeping as a comparison.

```asm
; Source    M   X   Instruction       Interpretation
80:D5A4   8  16   SEP #$30          ; Normalize the widths before using the counters.
```

### 80:D5A6

Ordinary end-of-pass OAM bookkeeping as a comparison.

```asm
; Source    M   X   Instruction       Interpretation
80:D5A6   8   8   LDA $E4
80:D5A8   8   8   AND #$03          ; A multiple of four leaves no partial group.
80:D5AA   8   8   BEQ $80:D5BC
80:D5AC   8   8   LSR $E6
80:D5AE   8   8   LSR $E6
80:D5B0   8   8   INC A
80:D5B1   8   8   AND #$03
80:D5B3   8   8   BNE $80:D5AC
80:D5B5   8   8   LDX $E5           ; Use the packed-byte index.
80:D5B7   8   8   LDA $E6
80:D5B9   8   8   STA $0900,X       ; Emit the incomplete group.
80:D5BC   8   8   LDA $E3
80:D5BE   8   8   SEC
80:D5BF   8   8   SBC $E4           ; Compare previous and current entry counts.
80:D5C1   8   8   BEQ $80:D5C5
80:D5C3   8   8   BCS $80:D5C7
80:D5C5   8   8   LDA #$01          ; Equal counts or an increase still take a one-entry tail fill on this path.
80:D5C7   8   8   STA $00
80:D5C9   8   8   REP #$30
```

### 80:D5CB

Ordinary end-of-pass OAM bookkeeping as a comparison.

```asm
; Source    M   X   Instruction       Interpretation
80:D5CB  16  16   LDA $E4
80:D5CD  16  16   AND #$007F        ; Convert the low seven bits to a four-byte offset.
80:D5D0  16  16   ASL A
80:D5D1  16  16   ASL A
80:D5D2  16  16   TAX
80:D5D3  16  16   SEP #$20
```

### 80:D5D5

Ordinary end-of-pass OAM bookkeeping as a comparison.

```asm
; Source    M   X   Instruction       Interpretation
80:D5D5   8  16   LDA #$E0
80:D5D7   8  16   STA $0701,X       ; Only the Y byte is changed, using the same $E0 as the transition helper.
80:D5DA   8  16   INX
80:D5DB   8  16   INX
80:D5DC   8  16   INX
80:D5DD   8  16   INX
80:D5DE   8  16   DEC $00
80:D5E0   8  16   BNE $80:D5D7
80:D5E2   8  16   LDA $E4
80:D5E4   8  16   STA $E3           ; Publish the new count to $E3.
80:D5E6   8  16   REP #$20
```

### 80:D5E8

Ordinary end-of-pass OAM bookkeeping as a comparison.

```asm
; Source    M   X   Instruction       Interpretation
80:D5E8  16  16   STZ $E4           ; Word STZ clears both $E4 and $E5.
80:D5EA  16  16   STZ $E6           ; Here packing scratch is cleared too.
80:D5EC  16  16   STZ $E8
80:D5EE  16  16   STZ $EA
80:D5F0  16  16   STZ $EB
80:D5F2  16  16   PLB
80:D5F3  16  16   PLP               ; Restore the caller flags.
```

### 80:D5F4

Ordinary end-of-pass OAM bookkeeping as a comparison.

```asm
; Source    M   X   Instruction       Interpretation
80:D5F4   8   8   RTS               ; Return to the local caller.
```

### 80:D755

Confirm the two counters by their normal producer.

```asm
; Source    M   X   Instruction       Interpretation
80:D755   8  16   INC $E4           ; Count one new low-table entry.
80:D757   8  16   LDA $E4
80:D759   8  16   AND #$03
80:D75B   8  16   BNE $80:D76E      ; Every fourth entry flushes the packed byte.
80:D75D   8  16   PHX
80:D75E   8  16   LDA $E5
80:D760   8  16   TAX
80:D761   8  16   LDA $E6
80:D763   8  16   STA $0900,X       ; Store the group at the current high-table index.
80:D766   8  16   INC $E5           ; Count completed groups.
80:D768   8  16   CPX #$001F        ; Group 31 is the last one.
80:D76B   8  16   PLX
80:D76C   8  16   BCS $80:D77B      ; A full table follows a special exit.
80:D76E   8  16   LDY $18
80:D770   8  16   INY
80:D771   8  16   INY
80:D772   8  16   INY
80:D773   8  16   INY
80:D774   8  16   STY $18
80:D776   8  16   DEC $0C
80:D778   8  16   BNE $80:D72B
80:D77A   8  16   RTS
```

### 80:D77B

Confirm the two counters by their normal producer.

```asm
; Source    M   X   Instruction       Interpretation
80:D77B   8  16   PLX
80:D77C   8  16   PLX
80:D77D   8  16   JMP $D5E2         ; Bypass tail filling and publish the final count.
```

### 00:FFA4

Native interrupt vector targets in the low LoROM mirror.

```asm
; Source    M   X   Instruction       Interpretation
00:FFA4   8   8   JML $808168       ; The NMI vector at $00:FFEA selects this bank-zero trampoline to $80:8168.
```

### 00:FFA8

Native interrupt vector targets in the low LoROM mirror.

```asm
; Source    M   X   Instruction       Interpretation
00:FFA8   8   8   JML $8084A1       ; The IRQ vector at $00:FFEE selects the second trampoline.
```

### 80:8168

Interrupt entry acknowledges the current display pass before publishing new latches.

```asm
; Source    M   X   Instruction       Interpretation
80:8168   8   8   REP #$38          ; The interrupted widths can vary. REP widens both and clears decimal mode.
```

### 80:816A

Interrupt entry acknowledges the current display pass before publishing new latches.

```asm
; Source    M   X   Instruction       Interpretation
80:816A  16  16   PHA
80:816B  16  16   PHX
80:816C  16  16   PHY
80:816D  16  16   PHD
80:816E  16  16   PHB
80:816F  16  16   LDA #$0000
80:8172  16  16   TCD               ; Set direct page zero.
80:8173  16  16   PHK
80:8174  16  16   PLB               ; Use program bank $80 as DB.
80:8175  16  16   SEP #$30          ; Narrow both widths.
```

### 80:8177

Interrupt entry acknowledges the current display pass before publishing new latches.

```asm
; Source    M   X   Instruction       Interpretation
80:8177   8   8   STZ $1E08
80:817A   8   8   INC $0B9E         ; Count the interrupt.
80:817D   8   8   LDA $4210
80:8180   8   8   LDA #$80
80:8182   8   8   STA $2100
80:8185   8   8   JSR $83D9         ; Run display dispatch before posting the new flags.
80:8188   8   8   LDA $0B9D
80:818B   8   8   ORA $0BA0
80:818E   8   8   BNE $80:8193      ; A separate test can skip the next service.
80:8190   8   8   JSR $8822
80:8193   8   8   LDA #$FF
80:8195   8   8   STA $0B9D         ; Publish the scheduler flag.
80:8198   8   8   STA $0BA0         ; Publish the second flag, later cleared by selected IRQ paths.
```

### 80:83D9

Choose display work.

```asm
; Source    M   X   Instruction       Interpretation
80:83D9   8   8   LDX #$04          ; Default to offset four.
80:83DB   8   8   LDA $0BA5
80:83DE   8   8   BNE $80:83E8      ; A nonzero override keeps four.
80:83E0   8   8   LDA $C2
80:83E2   8   8   STA $4200
80:83E5   8   8   LDX $0BA1         ; Otherwise select the mode byte.
80:83E8   8   8   JMP ($83EB,X)     ; Use the word table in bank $80.
```

### 80:83F1

Ordinary admission, alternate timing and unconditional display work.

```asm
; Source    M   X   Instruction       Interpretation
80:83F1   8   8   STZ $0BA2         ; Set IRQ selector zero.
80:83F4   8   8   LDA #$60
80:83F6   8   8   STA $4207
80:83F9   8   8   STA $4209
80:83FC   8   8   LDA $0B9D         ; Test the existing scheduler latch.
80:83FF   8   8   ORA $0BA0
80:8402   8   8   BNE $80:8421      ; If either flag is set, skip both transfers.
80:8404   8   8   JSR $81E3         ; Transfer OAM before processing pending maps.
80:8407   8   8   JSR $82C8         ; Consume the fixed-source requests on an admitted pass.
80:840A   8   8   LDA $C3
80:840C   8   8   STA $420C
80:840F   8   8   BEQ $80:8421      ; Skip the extra copy when HDMA is disabled.
80:8411   8   8   REP #$30
```

### 80:8413

Ordinary admission, alternate timing and unconditional display work.

```asm
; Source    M   X   Instruction       Interpretation
80:8413  16  16   LDX #$0B22
80:8416  16  16   LDY #$0AD2
80:8419  16  16   LDA #$004F
80:841C  16  16   MVN $00,$00
80:841F  16  16   SEP #$30          ; The following path uses 8-bit A and 8-bit indexes.
```

### 80:8421

Ordinary admission, alternate timing and unconditional display work.

```asm
; Source    M   X   Instruction       Interpretation
80:8421   8   8   LDA $B3
80:8423   8   8   STA $2100
80:8426   8   8   BRA $80:844D      ; The skipped-transfer path still reaches the screen register updates.
```

### 80:8428

Ordinary admission, alternate timing and unconditional display work.

```asm
; Source    M   X   Instruction       Interpretation
80:8428   8   8   LDA #$02
80:842A   8   8   STA $0BA2         ; Offset two sets a different IRQ selector.
80:842D   8   8   LDA $4211
80:8430   8   8   LDA #$A0
80:8432   8   8   STA $4207
80:8435   8   8   REP #$20
```

### 80:8437

Ordinary admission, alternate timing and unconditional display work.

```asm
; Source    M   X   Instruction       Interpretation
80:8437  16   8   LDA $1F28
80:843A  16   8   SEC
80:843B  16   8   SBC $1E50
80:843E  16   8   CMP #$00E0
80:8441  16   8   BCC $80:8446
80:8443  16   8   LDA #$00E0
80:8446  16   8   STA $4209
80:8449  16   8   SEP #$20          ; The following path uses 8-bit A and 8-bit indexes.
```

### 80:844B

Ordinary admission, alternate timing and unconditional display work.

```asm
; Source    M   X   Instruction       Interpretation
80:844B   8   8   BRA $80:83FC      ; Rejoin the ordinary two-latch test.
```

### 80:844D

Ordinary admission, alternate timing and unconditional display work.

```asm
; Source    M   X   Instruction       Interpretation
80:844D   8   8   LDA $C0
80:844F   8   8   STA $212C
80:8452   8   8   LDA $C1
80:8454   8   8   STA $212D
80:8457   8   8   RTS               ; Return to the local caller.
```

### 80:8458

Ordinary admission, alternate timing and unconditional display work.

```asm
; Source    M   X   Instruction       Interpretation
80:8458   8   8   JSR $81E3         ; Offset four calls OAM unconditionally.
80:845B   8   8   JSR $82C8         ; Then process requests without the ordinary gate.
80:845E   8   8   LDA #$B1
80:8460   8   8   STA $4200
80:8463   8   8   LDA #$0F
80:8465   8   8   STA $2100
80:8468   8   8   LDA #$04
80:846A   8   8   STA $212C
80:846D   8   8   LDA #$80
80:846F   8   8   STA $0BA2         ; Set the high-bit IRQ mode.
80:8472   8   8   LDA #$88
80:8474   8   8   STA $4207
80:8477   8   8   LDA #$47
80:8479   8   8   STA $4209
80:847C   8   8   STZ $210D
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
80:84A0   8   8   RTS
```

### 80:81E3

Submit the low and high OAM tables together.

```asm
; Source    M   X   Instruction       Interpretation
80:81E3   8   8   REP #$10          ; The following path uses 8-bit A and 16-bit indexes.
```

### 80:81E5

Submit the low and high OAM tables together.

```asm
; Source    M   X   Instruction       Interpretation
80:81E5   8  16   STZ $4300         ; Configure channel zero.
80:81E8   8  16   STZ $4304         ; Source bank is zero.
80:81EB   8  16   STZ $2102         ; Reset the OAM destination address.
80:81EE   8  16   STZ $2103
80:81F1   8  16   LDA #$04
80:81F3   8  16   STA $4301         ; Use port $2104.
80:81F6   8  16   LDY #$0700        ; Start at $00:0700.
80:81F9   8  16   STY $4302
80:81FC   8  16   LDY #$0220        ; Send $0220 bytes, through $091F inclusive.
80:81FF   8  16   STY $4305
80:8202   8  16   LDA #$01
80:8204   8  16   STA $420B         ; Start DMA before the later pending-map test.
```

### 80:8281

The first display service exits with byte widths.

```asm
; Source    M   X   Instruction       Interpretation
80:8281   8  16   SEP #$30          ; Normalize both register widths before iterating HDMA descriptors.
```

### 80:8283

The first display service exits with byte widths.

```asm
; Source    M   X   Instruction       Interpretation
80:8283   8   8   STZ $C3
80:8285   8   8   LDX #$00
80:8287   8   8   LDY #$70
80:8289   8   8   LDA $0AA1,X       ; Read a descriptor enable byte.
80:828C   8   8   BNE $80:8291
80:828E   8   8   CLC
80:828F   8   8   BRA $80:82B6
```

### 80:8291

The first display service exits with byte widths.

```asm
; Source    M   X   Instruction       Interpretation
80:8291   8   8   LDA $0AA2,X
80:8294   8   8   STA $4300,Y
80:8297   8   8   LDA $0AA3,X
80:829A   8   8   STA $4301,Y
80:829D   8   8   LDA $0AA4,X
80:82A0   8   8   STA $4302,Y
80:82A3   8   8   LDA $0AA5,X
80:82A6   8   8   STA $4303,Y
80:82A9   8   8   LDA $0AA6,X
80:82AC   8   8   STA $4304,Y
80:82AF   8   8   LDA $0AA7,X
80:82B2   8   8   STA $4307,Y
80:82B5   8   8   SEC
80:82B6   8   8   ROL $C3           ; Collect the channel bits.
80:82B8   8   8   TXA
80:82B9   8   8   CLC
80:82BA   8   8   ADC #$07          ; Step by seven bytes.
80:82BC   8   8   TAX
80:82BD   8   8   TYA
80:82BE   8   8   SEC
80:82BF   8   8   SBC #$10          ; Move down one hardware channel.
80:82C1   8   8   TAY
80:82C2   8   8   BNE $80:8289
80:82C4   8   8   CLC
80:82C5   8   8   ROL $C3           ; Leave channel zero out of the HDMA enable mask.
80:82C7   8   8   RTS
```

### 80:82C8

Consume the low four pending bits before the descriptor queue.

```asm
; Source    M   X   Instruction       Interpretation
80:82C8   8   8   LDA $A2
80:82CA   8   8   BEQ $80:8332      ; Zero skips fixed-source setup.
80:82CC   8   8   REP #$10
```

### 80:82CE

Consume the low four pending bits before the descriptor queue.

```asm
; Source    M   X   Instruction       Interpretation
80:82CE   8  16   LDA #$80
80:82D0   8  16   STA $2115
80:82D3   8  16   LDY #$1000        ; The first three transfers each use $1000 bytes.
80:82D6   8  16   LDX #$1809
80:82D9   8  16   STX $4300         ; Mode $09 uses a fixed source and writes the $2118 and $2119 pair.
80:82DC   8  16   LDX #$FFB0
80:82DF   8  16   STX $4302         ; Point to $FFB0.
80:82E2   8  16   STZ $4304         ; Bank zero completes the address of the verified zero byte.
80:82E5   8  16   LSR $A2           ; Shift bit zero into carry.
80:82E7   8  16   BCC $80:82F7
80:82E9   8  16   LDX #$5000        ; First base word $5000.
80:82EC   8  16   STX $2116
80:82EF   8  16   STY $4305
80:82F2   8  16   LDA #$01
80:82F4   8  16   STA $420B
80:82F7   8  16   LSR $A2           ; Old bit one selects the second transfer.
80:82F9   8  16   BCC $80:8309
80:82FB   8  16   LDX #$5800        ; Second base word $5800.
80:82FE   8  16   STX $2116
80:8301   8  16   STY $4305
80:8304   8  16   LDA #$01
80:8306   8  16   STA $420B
80:8309   8  16   LSR $A2           ; Old bit two selects the third transfer.
80:830B   8  16   BCC $80:831B
80:830D   8  16   LDX #$0800        ; Third base word $0800.
80:8310   8  16   STX $2116
80:8313   8  16   STY $4305
80:8316   8  16   LDA #$01
80:8318   8  16   STA $420B
80:831B   8  16   LSR $A2           ; A preexisting bit three survives TSB and can request a fourth transfer.
80:831D   8  16   BCC $80:8330
80:831F   8  16   LDX #$6000        ; Fourth base word $6000.
80:8322   8  16   STX $2116
80:8325   8  16   LDY #$0400        ; Only this transfer uses $0400 bytes.
80:8328   8  16   STY $4305
80:832B   8  16   LDA #$01
80:832D   8  16   STA $420B
80:8330   8  16   SEP #$30
```

### 80:8332

Consume the low four pending bits before the descriptor queue.

```asm
; Source    M   X   Instruction       Interpretation
80:8332   8   8   LDA $A3           ; The four shifts leave the old high nibble in the low nibble. The next queue is independent.
80:8334   8   8   BEQ $80:8378
```

### 80:84A1

IRQ distinguishes mode bytes from the pending flag.

```asm
; Source    M   X   Instruction       Interpretation
80:84A1   8   8   REP #$38          ; Interrupt widths can vary. REP normalizes both.
```

### 80:84A3

IRQ distinguishes mode bytes from the pending flag.

```asm
; Source    M   X   Instruction       Interpretation
80:84A3  16  16   PHA
80:84A4  16  16   PHX
80:84A5  16  16   PHY
80:84A6  16  16   PHD
80:84A7  16  16   PHB
80:84A8  16  16   LDA #$0000
80:84AB  16  16   TCD               ; Reestablish direct page zero.
80:84AC  16  16   PHK
80:84AD  16  16   PLB               ; Use the program bank.
80:84AE  16  16   SEP #$30
```

### 80:84B0

IRQ distinguishes mode bytes from the pending flag.

```asm
; Source    M   X   Instruction       Interpretation
80:84B0   8   8   LDA $4211
80:84B3   8   8   LDX $0BA2         ; Read the IRQ mode.
80:84B6   8   8   BMI $80:8517      ; Negative values select the special clear.
80:84B8   8   8   JMP ($84BB,X)     ; Otherwise dispatch by even byte offset.
```

### 80:84C3

Selected IRQ paths clear the second display gate.

```asm
; Source    M   X   Instruction       Interpretation
80:84C3   8   8   STZ $0BA2
80:84C6   8   8   STZ $0BA0         ; Offset zero clears the gate.
80:84C9   8   8   BRA $80:8524
```

### 80:84CB

Selected IRQ paths clear the second display gate.

```asm
; Source    M   X   Instruction       Interpretation
80:84CB   8   8   LDA $4211
80:84CE   8   8   LDA #$A0
80:84D0   8   8   STA $4207
80:84D3   8   8   LDA $00C4
80:84D6   8   8   STA $210E
80:84D9   8   8   LDA $00C5
80:84DC   8   8   STA $210E
80:84DF   8   8   REP #$20          ; The following path uses 16-bit A and 8-bit indexes.
```

### 80:84E1

Selected IRQ paths clear the second display gate.

```asm
; Source    M   X   Instruction       Interpretation
80:84E1  16   8   LDA $1F2A
80:84E4  16   8   SEC
80:84E5  16   8   SBC $1E50
80:84E8  16   8   CMP #$00E0
80:84EB  16   8   BCC $80:84F0
80:84ED  16   8   LDA #$00E8
80:84F0  16   8   STA $4209
80:84F3  16   8   SEP #$20          ; The following path uses 8-bit A and 8-bit indexes.
```

### 80:84F5

Selected IRQ paths clear the second display gate.

```asm
; Source    M   X   Instruction       Interpretation
80:84F5   8   8   STZ $0BA0         ; Offset two clears it before requesting four.
80:84F8   8   8   LDA #$04
80:84FA   8   8   STA $0BA2
80:84FD   8   8   BRA $80:8524
```

### 80:84FF

Selected IRQ paths clear the second display gate.

```asm
; Source    M   X   Instruction       Interpretation
80:84FF   8   8   LDA $4211
80:8502   8   8   LDA $1E50
80:8505   8   8   STA $210E
80:8508   8   8   LDA $1E51
80:850B   8   8   STA $210E
80:850E   8   8   LDA #$02
80:8510   8   8   STA $0BA2         ; Offset four returns to two without clearing the gate.
80:8513   8   8   BRA $80:8524
```

### 80:8515

Selected IRQ paths clear the second display gate.

```asm
; Source    M   X   Instruction       Interpretation
80:8515   8   8   BRA $80:8524      ; Offset six skips the gate write.
```

### 80:8517

Selected IRQ paths clear the second display gate.

```asm
; Source    M   X   Instruction       Interpretation
80:8517   8   8   LDA $0BA5
80:851A   8   8   AND #$17
80:851C   8   8   STA $212C
80:851F   8   8   STZ $0BA0         ; Negative mode clears it.
80:8522   8   8   BRA $80:8524
```

### 80:8524

Selected IRQ paths clear the second display gate.

```asm
; Source    M   X   Instruction       Interpretation
80:8524   8   8   REP #$30          ; Restore interrupt context.
```

### 80:8526

Selected IRQ paths clear the second display gate.

```asm
; Source    M   X   Instruction       Interpretation
80:8526  16  16   PLB
80:8527  16  16   PLD
80:8528  16  16   PLY
80:8529  16  16   PLX
80:852A  16  16   PLA
80:852B  16  16   RTI               ; Selected IRQ paths clear the second display gate.
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `docs/parity/native-code/x1/x1-life-cycle.md`
- `docs/parity/native-code/x1/x1-stage-route.md`
- `docs/parity/native-code/x1/x1-checkpoint-loader.md`
- `docs/parity/native-code/x1/x1-boss-victory.md`
- `docs/parity/native-code/x1/x1-interrupts.md`
- `docs/parity/native-code/x1/x1-service-8082c8.md`
- `XSharp/Engine/Entities/PlayerX1Victory.cs`
- `XSharp/Engine/BaseEngine.cs`
- `XSharp/Engine/Games/GameManager.cs`
- `XSharp/Engine/Players/X1CapsuleDialogueWindowControl.cs`

## Open questions

- Static analysis only. A saved one-count task resumes when the scheduler admits it. A single yield does not acknowledge DMA completion or prove a fixed wall-clock delay. Ordinary NMI display work can be skipped when $0B9D or $0BA0 is pending. Slot $60 has its own scheduler test. Other code can still change the shadow or the flags.
- PlayerX1Victory.cs counts 31 updates in Gone. BaseEngine.OnPlayerTeleported starts a 60-update fade and routes completion through the intro password path, game manager or reload. The native victory branch separately counts 60, calls the stepped fade, then uses the transition helper twice before the destination decision and possibly again afterward. Different clocks and entry points prevent a total-duration claim.
- GameManager.OnPlayerDeath decrements lives in the default implementation. The native retry branch checks the spare count first. Reaching zero after a decrement still schedules a retry. Establishing whole-game equivalence would require the host death pipeline and selected manager. X1CapsuleDialogueWindowControl exposes a text-map clear request, which alone does not model this three-bit operation or the scheduler.
- The ROM supplies additional calls beyond the eight listed. Examples here include a first task, a byte-width and direct-page guard, another tail call and a single-bit sibling. The remaining setup helpers and the completion of later display queues are outside this review.
