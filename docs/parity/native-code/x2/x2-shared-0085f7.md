# X2 — Master brightness rise and the scheduler wait at $00:85F7

X2 USA, SHA-1 637079014421563283CDED6AEAA0604597B2E33C. $00:85F7 sets X = 2 and Y = 1 before entering $00:85FD. Both supplied callers resolve through PB $00, with identical bytes at the $80 LoROM mirror. With D = 0 and decimal mode clear, the loop exits only when the entire shadow b at $00B4 equals 15. Otherwise it stores min(15, (b + Y + (b > 15 ? 1 : 0)) & $7F) and yields for X scheduler counts, including after the last write. The extra one comes from CMP carry. Starting at $80 gives 2 on the first pass, while $FE gives 0. Starting at zero with no competing writes, ordinary slots store 1 immediately, 15 after 28 counts and return after 30. The route clears b itself and changes phase after return. The checkpoint selects its next phase before jumping to the ramp. X2StageOpening.Brightness and its Moth opening test model the same 1..15 progression every two updates from the first illuminated update, frame 24 through 52 in that test. Their normal stage scope does not establish either scripted caller's timing. The interrupt code publishes the shadow to INIDISP separately.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| WRAM, global D = 0 | $00B4 | 1 | Full INIDISP shadow. Low nibble is the brightness level and bit 7 forces blanking. The rise compares the full byte. | `00:85FF`, `00:8606`, `00:8610`, `00:8621`, `00:863C`, `00:87F4`, `00:9149`, `00:A233`, `00:A248`, `00:EFD5`, `08:832B`, `08:8489` |
| PPU | $2100 | 1 | INIDISP. Interrupt code can publish the shadow or force blanking. | `08:832D`, `08:848C`, `08:849B` |
| I/O | $4212 | 1 | Bit 6 gives the horizontal blank indication sampled by BIT and BVC. | `08:8484`, `08:8494` |
| Low WRAM | $1FDA | 1 | Bit 0 selects between the publication and forced blank paths here. | `08:847D` |
| Low WRAM | $09CE | 1 | Nonzero enables a new scheduler scan. The interrupt increments it on the branch shown. | `00:8100`, `00:8125`, `00:812B`, `08:848F` |
| Low WRAM | $09CB | 1 | Accepted scan counter. | `00:8105` |
| Global D = 0 | $00A0 | 1 | Active scheduler offset, a multiple of $10 in $00..$60. | `00:8139`, `00:8148`, `00:8159`, `00:8175` |
| WRAM task at $0030 + X | +$00 | 1 | State 0 inactive, 1 start, 2 waiting, 3 running. A word store can also set the delay at +$01. | `00:810A`, `00:812E`, `00:813D`, `00:814C`, `00:815B`, `00:8177`, `00:81A8` |
| WRAM task at $0030 + X | +$01 | 1 | Delay in normal scheduler visits. The high byte of the word written at +$00. Decremented in the first six slots only. | `00:8114`, `00:8177`, `00:81A8` |
| WRAM task at $0030 + X | +$02 | 2 | Initial program counter in PB $00. Task $40 stores $864D at $0072. | `00:8145`, `00:81A3` |
| WRAM task at $0030 + X | +$04 | 2 | Suspended native stack pointer. The wait service saved registers and P above it. | `00:8150`, `00:817A` |
| WRAM task at $0030 + X | +$06 | 2 | Initial native stack pointer, assembled high byte first with XBA. | `00:813F`, `00:8142` |
| Global D = 0 | $0000 | 1 | Scratch used independently for the checkpoint argument and the decrement on the descending path. | `00:A6C6`, `00:A6D7`, `00:8627`, `00:862C` |
| Global D = 0 | $00D1 | 1 | Even outer route selector. Offset 6 chooses the checkpoint trampoline. | `00:96AE`, `00:9AB7` |
| Global D = 0 | $00D2 | 1 | Checkpoint selector. Offset 2 chooses the stage 03 path. | `00:A250`, `00:9AB9` |
| Global D = 0 | $00D3 | 1 | Phase selector. In the stage 03 path, offset 2 selects the nested dispatcher. | `00:A356`, `00:A3B4`, `00:9B3D` |
| Global D = 0 | $00D4 | 1 | Setup latch before the ramp, then an even substep offset from 0 through 6. | `00:A361`, `00:A39C`, `00:A3B6`, `00:A3BD` |
| Global D = 0 | $00D5 | 1 | One-time initialization guard in the first substep. | `00:A3B8`, `00:A3D0`, `00:A3D9` |
| Low WRAM | $1FAD | 1 | Stage ID. Stage $02 also selects the saved pause target. | `00:A36A`, `00:9972` |
| Low WRAM | $1FB4 | 1 | Checkpoint set to 5 during stage 03 setup. | `00:A36F` |
| Low WRAM | $1F5B | 1 | Stage $02 pause brightness target, compared with the full shadow and the masked candidate. | `00:A235`, `00:A240`, `00:A245` |
| Route record at D = $1E58 | +$00 | 1 | Active byte. Zero ends the loop. | `00:EF4E`, `00:EF7D`, `00:F00A` |
| Route record at D = $1E58 | +$01 | 1 | Physical $1E59. Offsets 0, 2, 4, 6 select setup, rise, input and closing. The checkpoint also writes this address separately. | `00:EF49`, `00:EF87`, `00:EFDE`, `00:EFF1`, `00:F00C`, `00:A3D6` |
| Low WRAM | $00A9 | 1 | Input byte tested with mask $D0 in phase 4. | `00:EFE1` |
| Low WRAM | $00A8 | 1 | Second input byte tested with mask $C0 if the first test finds no bits. | `00:EFE8` |
| Type 3 slot returned in X | +$00 | 1 | Incremented on allocation success. | `00:A6CF` |
| Type 3 slot returned in X | +$05 | 2 | X coordinate copied from $1E5D. | `00:A6DE`, `00:A6E1` |
| Type 3 slot returned in X | +$08 | 2 | Y coordinate copied from $1E60. | `00:A6E4`, `00:A6E7` |
| Type 3 slot returned in X | +$0A | 1 | Actor ID $6B for the stage 03 setup. | `00:A6D4` |
| Type 3 slot returned in X | +$0B | 1 | Setup parameter 4 from the saved argument. | `00:A6DA` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:8614` | `6B 81` | `00` | `00:816B` | `00:8613` | Bank-local wait for X scheduler counts. |
| `00:864B` | `A0 81` | `00` | `00:81A0` | `00:864A` | Task setup. The constructed $864D value is split between immediate operands. |
| `00:864E` | `F7 85` | `00` | `00:85F7` | `00:864D` | Default ramp as a scheduled child task. |
| `00:8651` | `57 81` | `00` | `00:8157` | `00:8650` | Deactivate the calling task. |
| `00:8636` | `6B 81` | `00` | `00:816B` | `00:8635` | Delay on descent. |
| `00:863F` | `5F 81` | `00` | `00:815F` | `00:863E` | Final blanked delay. |
| `00:A3BB` | `F7 85` | `00` | `00:85F7` | `00:A3BA` | Two-byte operand of the checkpoint tail jump. Bank comes from PB $00. |
| `00:A3B0` | `C6 A6` | `00` | `00:A6C6` | `00:A3AF` | Prepare the optional actor before the ramp. |
| `00:A6CA` | `E5 DA 00` | encoded | `00:DAE5` | `00:A6C9` | Type 3 allocator. |
| `00:A366` | `CC A1` | `00` | `00:A1CC` | `00:A365` | Transition setup. |
| `00:EFD9` | `F7 85` | `00` | `00:85F7` | `00:EFD8` | Two-byte operand of the route phase 2 JSR in PB $00. |
| `00:EFFF` | `19 86` | `00` | `00:8619` | `00:EFFE` | Blanking path of the same route. |
| `00:A255` | `5B A2` | `00` | `00:A25B` | `00:A252` | Outer checkpoint selector offset 0. |
| `00:A257` | `56 A3` | `00` | `00:A356` | `00:A252` | Outer checkpoint selector offset 2. |
| `00:A259` | `56 A5` | `00` | `00:A556` | `00:A252` | Outer checkpoint selector offset 4. |
| `00:A35B` | `61 A3` | `00` | `00:A361` | `00:A358` | Stage 03 phase offset 0. |
| `00:A35D` | `BD A3` | `00` | `00:A3BD` | `00:A358` | Stage 03 phase offset 2. |
| `00:A35F` | `48 A5` | `00` | `00:A548` | `00:A358` | Stage 03 phase offset 4. |
| `00:A3C8` | `D0 A3` | `00` | `00:A3D0` | `00:A3BF` | Checkpoint substep offset 0. |
| `00:A3CA` | `EB A3` | `00` | `00:A3EB` | `00:A3BF` | Checkpoint substep offset 2. |
| `00:A3CC` | `B6 A4` | `00` | `00:A4B6` | `00:A3BF` | Checkpoint substep offset 4. |
| `00:A3CE` | `EE A4` | `00` | `00:A4EE` | `00:A3BF` | Checkpoint substep offset 6. |
| `00:EF72` | `7A EF` | `00` | `00:EF7A` | `00:EF4B` | Route phase offset 0. |
| `00:EF74` | `D0 EF` | `00` | `00:EFD0` | `00:EF4B` | Route phase offset 2. |
| `00:EF76` | `E1 EF` | `00` | `00:EFE1` | `00:EF4B` | Route phase offset 4. |
| `00:EF78` | `F4 EF` | `00` | `00:EFF4` | `00:EF4B` | Route phase offset 6. |
| `00:96B3` | `BF 96` | `00` | `00:96BF` | `00:96B0` | Route selector offset 0. |
| `00:96B5` | `F5 96` | `00` | `00:96F5` | `00:96B0` | Route selector offset 2. |
| `00:96B7` | `85 97` | `00` | `00:9785` | `00:96B0` | Route selector offset 4. |
| `00:96B9` | `16 9D` | `00` | `00:9D16` | `00:96B0` | Route selector offset 6. |
| `00:96BB` | `19 9D` | `00` | `00:9D19` | `00:96B0` | Route selector offset 8. |
| `00:96BD` | `1A 9D` | `00` | `00:9D1A` | `00:96B0` | Route selector offset 10. |
| `00:9D17` | `50 A2` | `00` | `00:A250` | `00:9D16` | Checkpoint dispatch. |
| `00:A1CF` | `AF 87` | `00` | `00:87AF` | `00:A1CE` | First initialization pass. |
| `00:A1D4` | `AF 87` | `00` | `00:87AF` | `00:A1D3` | Second initialization pass. |
| `00:9AB5` | `41 EF` | `00` | `00:EF41` | `00:9AB4` | Enter the route loop. |
| `00:8214` | `F7 85` | `00` | `00:85F7` | `00:8213` | Default two-count rise. |
| `00:823F` | `F7 85` | `00` | `00:85F7` | `00:823E` | Default two-count rise. |
| `00:9B49` | `F7 85` | `00` | `00:85F7` | `00:9B48` | Default two-count rise. |
| `00:A645` | `F7 85` | `00` | `00:85F7` | `00:A644` | Default two-count rise. |
| `00:EAB6` | `F7 85` | `00` | `00:85F7` | `00:EAB5` | Default two-count rise. |
| `00:EE79` | `F7 85` | `00` | `00:85F7` | `00:EE78` | Default two-count rise. |
| `00:9010` | `FD 85` | `00` | `00:85FD` | `00:900F` | Skip the default X and Y loads. |
| `00:997E` | `FD 85` | `00` | `00:85FD` | `00:997D` | Skip the default X and Y loads. |
| `00:C175` | `FD 85` | `00` | `00:85FD` | `00:C174` | Skip the default X and Y loads. |
| `00:CE59` | `FD 85` | `00` | `00:85FD` | `00:CE58` | Skip the default X and Y loads. |
| `00:914D` | `41 86` | `00` | `00:8641` | `00:914C` | Schedule the ramp at task offset $40. |
| `00:98B5` | `41 86` | `00` | `00:8641` | `00:98B4` | Schedule the ramp at task offset $40. |
| `00:9981` | `31 A2` | `00` | `00:A231` | `00:9980` | Alternative pause target. |
| `00:A24B` | `5F 81` | `00` | `00:815F` | `00:A24A` | Single-count wait. |
| `00:8219` | `6B 81` | `00` | `00:816B` | `00:8218` | Hold the bright state. |
| `00:8244` | `6B 81` | `00` | `00:816B` | `00:8243` | Hold the bright state. |
| `00:821C` | `19 86` | `00` | `00:8619` | `00:821B` | Default two-count descent. |
| `00:9B50` | `19 86` | `00` | `00:8619` | `00:9B4F` | Default two-count descent. |
| `00:A3A2` | `5A F9 15` | encoded | `15:F95A` | `00:A3A1` | First setup call restores M8/X8 via $15:F976. |
| `00:A3A6` | `C7 F9 15` | encoded | `15:F9C7` | `00:A3A5` | Second setup call preserves M8/X8. |
| `00:A3AA` | `A0 F9 15` | encoded | `15:F9A0` | `00:A3A9` | Third setup call restores M8/X8 via $15:F9C4. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:85F7

Default brightness ramp and its configurable inner entry.

```asm
; Source    M   X   Instruction       Interpretation
00:85F7   8   8   SEP #$10          ; The two assigned callers use M8/X8 and D = 0. Force X8 before loading the defaults.
00:85F9   8   8   LDX #$02          ; X = 2 is the scheduler delay per store.
00:85FB   8   8   LDY #$01          ; Y = 1 is the brightness increment.
00:85FD   8   8   SEP #$30          ; Direct callers here supply X and Y themselves. Normalize both widths at the start of every pass.
00:85FF   8   8   LDA $B4           ; Read the full byte at D + $B4.
00:8601   8   8   CMP #$0F          ; This CMP is also the source of carry for ADC below.
00:8603   8   8   BEQ $00:8618      ; Only exact $0F returns immediately. In particular $8F does not satisfy the test.
00:8605   8   8   TYA               ; TYA leaves carry unchanged.
00:8606   8   8   ADC $B4           ; With binary arithmetic add Y plus the comparison carry to the old byte. For old values above 15 this adds one more.
00:8608   8   8   AND #$7F          ; Clear bit 7 of the result before clamping. This ordering matters for $80, $FE and $FF.
00:860A   8   8   CMP #$0F
00:860C   8   8   BCC $00:8610      ; Keep a candidate below 15. Replace all others with 15.
00:860E   8   8   LDA #$0F
00:8610   8   8   STA $B4           ; Publish the new shadow byte before yielding.
00:8612   8   8   TXA               ; TXA passes the delay, independent of the brightness.
00:8613   8   8   JSR $816B         ; Suspend this task. The restored X and Y retain the chosen cadence.
00:8616   8   8   BRA $00:85FD      ; Re-read the shadow after resuming, even after a store of 15.
```

### 00:8618

Return only from the equality test.

```asm
; Source    M   X   Instruction       Interpretation
00:8618   8   8   RTS               ; The successful CMP leaves A = 15, C = 1, Z = 1 and N = 0 with M8/X8. X = 2 and Y = 1 for the default entry. V is not a completion flag.
```

### 00:815F

One-count wait used in surrounding setup.

```asm
; Source    M   X   Instruction       Interpretation
00:815F   8   8   PHX
00:8160   8   8   PHY
00:8161   8   8   PHP               ; Protect indexes and P on the current stack.
00:8162   8   8   REP #$20
00:8164  16   8   SEP #$10
00:8166  16   8   LDA #$0102        ; The word $0102 encodes state 2 and count 1.
00:8169  16   8   BRA $00:8175      ; Join the delay service after its argument conversion.
```

### 00:816B

Encode the A-byte delay and switch to the next task.

```asm
; Source    M   X   Instruction       Interpretation
00:816B   8   8   PHX               ; Push X, Y and P before changing widths.
00:816C   8   8   PHY
00:816D   8   8   PHP
00:816E   8   8   SEP #$30
00:8170   8   8   XBA               ; Move the requested delay into the high accumulator byte.
00:8171   8   8   LDA #$02          ; Put state 2 in the low byte.
00:8173   8   8   REP #$20
00:8175  16   8   LDX $A0           ; Read the active task offset from direct page $A0.
00:8177  16   8   STA $30,X         ; Store a little-endian state and countdown pair. A = 2 on entry yields $0202.
00:8179  16   8   TSC               ; Capture S after the saved registers and JSR return address.
00:817A  16   8   STA $34,X         ; Save that stack pointer at task offset 4.
00:817C  16   8   SEP #$30
00:817E   8   8   BRA $00:8118      ; Continue scanning from the next slot. Resumption uses the saved stack.
```

### 00:80F8

Run normal scheduler slots once the update latch is set.

```asm
; Source    M   X   Instruction       Interpretation
00:80F8   8   8   REP #$10
00:80FA   8  16   LDX #$02FF
00:80FD   8  16   TXS               ; Restart the scheduler on stack $02FF.
00:80FE   8  16   SEP #$30
00:8100   8   8   LDA $09CE         ; Wait for the shared $09CE latch to become nonzero.
00:8103   8   8   BEQ $00:8100
00:8105   8   8   INC $09CB         ; Advance $09CB once for this accepted scan.
00:8108   8   8   LDX #$00          ; Start at record offset 0.
00:810A   8   8   LDA $30,X
00:810C   8   8   CMP #$01
00:810E   8   8   BEQ $00:8139      ; State 1 starts a task from its entry word.
00:8110   8   8   CMP #$02
00:8112   8   8   BNE $00:8118      ; Skip normal records whose state is neither 1 nor 2.
00:8114   8   8   DEC $31,X         ; Pre-decrement only state 2 countdowns. The byte wraps from zero to $FF.
00:8116   8   8   BEQ $00:8148      ; At zero resume through the saved stack.
00:8118   8   8   TXA
00:8119   8   8   CLC
00:811A   8   8   ADC #$10          ; Records are $10 bytes apart.
00:811C   8   8   TAX
00:811D   8   8   CPX #$60
00:811F   8   8   BEQ $00:812B      ; Offset $60 takes a distinct path without this DEC.
00:8121   8   8   CPX #$70
00:8123   8   8   BNE $00:810A      ; Other offsets below $70 continue the normal scan.
00:8125   8   8   STZ $09CE         ; Clear the update latch before restarting.
00:8128   8   8   JMP $80F8
```

### 00:812B

Handle the exceptional final slot.

```asm
; Source    M   X   Instruction       Interpretation
00:812B   8   8   STZ $09CE         ; Clear the latch before processing offset $60.
00:812E   8   8   LDA $30,X
00:8130   8   8   CMP #$01
00:8132   8   8   BEQ $00:8139      ; State 1 starts a fresh task.
00:8134   8   8   BCS $00:8148      ; A value above 1 resumes directly here. The usual countdown rule is specific to the earlier slots.
00:8136   8   8   JMP $80F8         ; Zero returns to the scheduler head.
```

### 00:8139

Enter a newly activated task.

```asm
; Source    M   X   Instruction       Interpretation
00:8139   8   8   STX $A0           ; Publish the active byte offset and mark the record running, state 3.
00:813B   8   8   LDA #$03
00:813D   8   8   STA $30,X
00:813F   8   8   LDA $37,X
00:8141   8   8   XBA
00:8142   8   8   LDA $36,X         ; Assemble S from the high and low bytes of task offset 6.
00:8144   8   8   TCS               ; Install the new stack.
00:8145   8   8   JMP ($0032,X)     ; Jump through the word at $0032 + X in program bank $00. The low addresses are WRAM mirrors.
```

### 00:8148

Resume a suspended task.

```asm
; Source    M   X   Instruction       Interpretation
00:8148   8   8   STX $A0           ; Publish the resumed slot offset in $A0 and mark state 3.
00:814A   8   8   LDA #$03
00:814C   8   8   STA $30,X
00:814E   8   8   REP #$30
00:8150  16  16   LDA $34,X         ; Fetch the saved S word from task offset 4.
00:8152  16  16   TCS               ; Switch to the waiting stack.
00:8153  16  16   PLP               ; Restore P before pulling indexes. The ramp saved M8/X8.
```

### 00:8154

Resume the brightness caller's byte-width context.

```asm
; Source    M   X   Instruction       Interpretation
00:8154   8   8   PLY               ; Pull the brightness increment Y and delay count X. The pulls update N and Z.
00:8155   8   8   PLX
00:8156   8   8   RTS               ; RTS consumes the return address left by the wait call at $00:8613. The ramp will loop.
```

### 00:8157

Finish a scheduled helper.

```asm
; Source    M   X   Instruction       Interpretation
00:8157   8   8   SEP #$30
00:8159   8   8   LDX $A0           ; Use the current offset.
00:815B   8   8   STZ $30,X         ; Clear its activity byte.
00:815D   8   8   BRA $00:8118      ; Continue scanning without returning to the task stack.
```

### 00:81A0

Arm a task using a 16-bit entry address.

```asm
; Source    M   X   Instruction       Interpretation
00:81A0   8   8   PHP
00:81A1   8   8   REP #$20
00:81A3  16   8   STA $32,X         ; Save the word in A at the selected record's offset 2.
00:81A5  16   8   LDA #$0101
00:81A8  16   8   STA $30,X         ; Set state 1 and initial count 1.
00:81AA  16   8   PLP               ; Restore the caller widths.
```

### 00:81AB

Return from scheduling.

```asm
; Source    M   X   Instruction       Interpretation
00:81AB   8   8   RTS               ; The ramp setup returns here without waiting for the scheduled fade.
```

### 00:8641

Schedule the same default ramp separately.

```asm
; Source    M   X   Instruction       Interpretation
00:8641   8   8   SEP #$30
00:8643   8   8   LDX #$40          ; Choose record offset $40.
00:8645   8   8   LDA #$86
00:8647   8   8   XBA               ; Compose the $864D entry in two byte loads separated by XBA.
00:8648   8   8   LDA #$4D
00:864A   8   8   JMP $81A0         ; The common initializer writes the assembled word to $0072.
```

### 00:864D

Task $40 runs the default ramp.

```asm
; Source    M   X   Instruction       Interpretation
00:864D   8   8   JSR $85F7         ; Use the two-count delay and unit step in this task.
00:8650   8   8   JMP $8157         ; After the final delay clear this task and continue the scheduler.
```

### 00:8619

Related descending ramp used by the closing route.

```asm
; Source    M   X   Instruction       Interpretation
00:8619   8   8   SEP #$10
00:861B   8   8   LDX #$02          ; The defaults again select delay 2 and step 1.
00:861D   8   8   LDY #$01
00:861F   8   8   SEP #$30
00:8621   8   8   LDA $B4
00:8623   8   8   AND #$0F          ; Only the low nibble controls the termination test on descent.
00:8625   8   8   BEQ $00:863A
00:8627   8   8   STY $00           ; Save the byte step at D + 0.
00:8629   8   8   LDA $B4
00:862B   8   8   SEC
00:862C   8   8   SBC $00           ; Subtract after SEC.
00:862E   8   8   BPL $00:8632      ; Keep a nonnegative byte or replace a negative result with zero.
00:8630   8   8   LDA #$00
00:8632   8   8   STA $B4           ; Store before waiting.
00:8634   8   8   TXA
00:8635   8   8   JSR $816B         ; Use the same scheduler service.
00:8638   8   8   BRA $00:861F      ; Re-read after the delay.
```

### 00:863A

Blank the completed descending ramp.

```asm
; Source    M   X   Instruction       Interpretation
00:863A   8   8   LDA #$80
00:863C   8   8   STA $B4           ; Set forced blank $80 when the low nibble reached zero.
00:863E   8   8   JMP $815F         ; Tail-call the one-count wait.
```

### 00:A250

Select a scripted checkpoint path.

```asm
; Source    M   X   Instruction       Interpretation
00:A250   8   8   LDX $D2
00:A252   8   8   JMP ($A255,X)     ; Use the even direct-page byte at $D2 as the offset in the PB $00 word table.
```

### 00:A356

Dispatch the stage 03 path.

```asm
; Source    M   X   Instruction       Interpretation
00:A356   8   8   LDX $D3
00:A358   8   8   JMP ($A35B,X)     ; Use $D3 as the byte offset. Setup changes it from 0 to 2 before entering the ramp.
```

### 00:A361

Initialize stage 03 checkpoint 5 before the ramp.

```asm
; Source    M   X   Instruction       Interpretation
00:A361   8   8   LDA $D4
00:A363   8   8   BNE $00:A3A1      ; Nonzero $D4 enters the second pass directly at $00:A3A1.
00:A365   8   8   JSR $A1CC         ; Initialize shared state. The path through $00:87F4 clears the display shadow.
00:A368   8   8   LDA #$03
00:A36A   8   8   STA $1FAD         ; Set stage ID $03.
00:A36D   8   8   LDA #$05
00:A36F   8   8   STA $1FB4         ; Set checkpoint 5.
00:A372   8   8   LDY #$0A
00:A374   8   8   JSR $AFB6
00:A377   8   8   JSR $815F         ; Yield once and prepare the next setup operation.
00:A37A   8   8   LDY #$5C
00:A37C   8   8   JSR $AFB6
00:A37F   8   8   JSR $815F
00:A382   8   8   JSR $A6B5
00:A385   8   8   STZ $1FAE         ; Clear the secondary stage selector and $1F54.
00:A388   8   8   STZ $1F54
00:A38B   8   8   LDY #$0E
00:A38D   8   8   JSL $018011
00:A391   8   8   LDY #$AC
00:A393   8   8   JSL $018011
00:A397   8   8   LDA #$04
00:A399   8   8   TSB $00A3
00:A39C   8   8   INC $D4           ; Increment $D4 so the next pass takes the second branch.
00:A39E   8   8   JMP $815F         ; Yield to the caller through the one-count wait.
```

### 00:A3A1

Tail-enter the ramp after setting the next state.

```asm
; Source    M   X   Instruction       Interpretation
00:A3A1   8   8   JSL $15F95A       ; Resume setup on the nonzero $D4 branch.
00:A3A5   8   8   JSL $15F9C7
00:A3A9   8   8   JSL $15F9A0
00:A3AD   8   8   LDA #$04          ; Use argument 4 for the $6B actor request.
00:A3AF   8   8   JSR $A6C6         ; Allocation success and failure both return M8/X8.
00:A3B2   8   8   LDA #$02
00:A3B4   8   8   STA $D3           ; Set $D3 = 2 before entering the ramp.
00:A3B6   8   8   STZ $D4           ; Clear $D4 and $D5 before any ramp wait.
00:A3B8   8   8   STZ $D5
00:A3BA   8   8   JMP $85F7         ; JMP $85F7 pushes no new return address. The ramp's RTS returns to the enclosing dispatcher. This site uses the existing $B4.
```

### 00:A6C6

Attempt the checkpoint actor allocation.

```asm
; Source    M   X   Instruction       Interpretation
00:A6C6   8   8   STA $0000         ; Save the caller's one-byte argument.
00:A6C9   8   8   JSL $00DAE5       ; $00:DAE5 searches the type 3 pool and returns M8/X16 with Z set on success.
```

### 00:A6CD

Both outcomes return to the ramp caller.

```asm
; Source    M   X   Instruction       Interpretation
00:A6CD   8  16   BNE $00:A6EA      ; Skip all slot writes on failure and rejoin the common SEP.
00:A6CF   8  16   INC $0000,X       ; Activate the returned slot.
00:A6D2   8  16   LDA #$6B
00:A6D4   8  16   STA $000A,X       ; Use actor ID $6B.
00:A6D7   8  16   LDA $0000
00:A6DA   8  16   STA $0B,X         ; Copy the argument into its +$0B field.
00:A6DC   8  16   REP #$20
00:A6DE  16  16   LDA $1E5D
00:A6E1  16  16   STA $0005,X       ; Use the camera X and Y words.
00:A6E4  16  16   LDA $1E60
00:A6E7  16  16   STA $0008,X
00:A6EA  16  16   SEP #$30          ; Normalize M and X on both paths before RTS.
00:A6EC   8   8   RTS
```

### 00:A3BD

Next checkpoint phase after the tail call returns.

```asm
; Source    M   X   Instruction       Interpretation
00:A3BD   8   8   LDX $D4           ; The next dispatch sees $D4 = 0 unless another writer intervenes.
00:A3BF   8   8   JSR ($A3C8,X)     ; Select the first of four further handlers.
00:A3C2   8   8   JSR $CE73         ; Run the ordinary update service after that handler.
00:A3C5   8   8   JMP $D25A
```

### 00:A3D0

First nested pass following the ramp.

```asm
; Source    M   X   Instruction       Interpretation
00:A3D0   8   8   LDA $D5
00:A3D2   8   8   BNE $00:A3DC      ; A zero $D5 enters the one-time path.
00:A3D4   8   8   LDA #$04
00:A3D6   8   8   STA $1E59         ; Set $1E59 to 4.
00:A3D9   8   8   INC $D5           ; Increment $D5 to prevent repeating this write.
00:A3DB   8   8   RTS
```

### 00:EF41

Run the route record under a temporary direct page.

```asm
; Source    M   X   Instruction       Interpretation
00:EF41   8   8   PHP               ; Save the original status and D.
00:EF42   8   8   PHD
00:EF43   8   8   SEP #$30          ; Use M8/X8 on every pass.
00:EF45   8   8   PEA $1E58
00:EF48   8   8   PLD               ; Set D = $1E58, so +$01 selects by $1E59.
00:EF49   8   8   LDX $01
00:EF4B   8   8   JSR ($EF72,X)     ; Call through the bank $00 table at $EF72.
00:EF4E   8   8   LDA $00
00:EF50   8   8   BEQ $00:EF65      ; A cleared active flag terminates this loop.
00:EF52   8   8   PEA $0000
00:EF55   8   8   PLD               ; Restore global direct page zero before the shared services.
00:EF56   8   8   JSL $00F418
00:EF5A   8   8   JSR $F4DA
00:EF5D   8   8   JSR $D25A
00:EF60   8   8   JSR $815F         ; Wait one count after the active path's work.
00:EF63   8   8   BRA $00:EF43      ; Begin the next dispatch by resetting the widths and D.
```

### 00:EF65

Finish the inactive route record.

```asm
; Source    M   X   Instruction       Interpretation
00:EF65   8   8   PEA $0000
00:EF68   8   8   PLD               ; Use D = 0 for the last service calls.
00:EF69   8   8   JSR $D25A
00:EF6C   8   8   JSR $815F
00:EF6F   8   8   PLD               ; Restore the original D before restoring P.
00:EF70   8   8   PLP
```

### 00:EF7A

Arm the next route phase.

```asm
; Source    M   X   Instruction       Interpretation
00:EF7A   8   8   JSR $DA55
00:EF7D   8   8   INC $00           ; Increment the active byte.
00:EF7F   8   8   LDA #$04
00:EF81   8   8   STA $07
00:EF83   8   8   STA $04
00:EF85   8   8   LDA #$02
00:EF87   8   8   STA $01           ; Set phase 2 for the following indirect call.
00:EF89   8   8   LDA #$04
00:EF8B   8   8   STA $1F23
00:EF8E   8   8   STA $1F22
00:EF91   8   8   JSR $F013         ; Continue setup with the next phase already selected.
```

### 00:EFD0

Route phase 2 performs the complete default rise.

```asm
; Source    M   X   Instruction       Interpretation
00:EFD0   8   8   PHD               ; Save the route record's D = $1E58.
00:EFD1   8   8   PEA $0000
00:EFD4   8   8   PLD               ; Switch to D = 0 for both the display and scheduler shadows.
00:EFD5   8   8   STZ $00B4         ; Explicitly clear the brightness byte before the call.
00:EFD8   8   8   JSR $85F7         ; JSR saves a local return address. The route phase remains 2 throughout the delay after the fifteenth write.
00:EFDB   8   8   PLD               ; Restore D after the ramp returns.
00:EFDC   8   8   LDA #$04
00:EFDE   8   8   STA $01           ; Set +$01 at $1E59 to 4. This consumes completion through control flow, independently of the returned flags.
00:EFE0   8   8   RTS
```

### 00:EFE1

Phase 4 waits for the masked input.

```asm
; Source    M   X   Instruction       Interpretation
00:EFE1   8   8   LDA $00A9
00:EFE4   8   8   AND #$D0
00:EFE6   8   8   BNE $00:EFEF      ; Any bit of $D0 at $00A9 requests phase 6.
00:EFE8   8   8   LDA $00A8
00:EFEB   8   8   AND #$C0
00:EFED   8   8   BEQ $00:EFF3      ; If both masks are zero keep phase 4.
00:EFEF   8   8   LDA #$06
00:EFF1   8   8   STA $01           ; Advance on either mask.
00:EFF3   8   8   RTS
```

### 00:EFF9

Phase 6 restores blanking before clearing the record.

```asm
; Source    M   X   Instruction       Interpretation
00:EFF9   8   8   PHD
00:EFFA   8   8   PEA $0000
00:EFFD   8   8   PLD               ; Use global D = 0 for the descending ramp.
00:EFFE   8   8   JSR $8619         ; Call the complementary entry $8619.
00:F001   8   8   LDA #$07
00:F003   8   8   TSB $00A3
00:F006   8   8   JSR $815F         ; Yield once after setting mask 7 at $00A3.
00:F009   8   8   PLD               ; Restore route D before clearing +$00 through +$03.
00:F00A   8   8   STZ $00
00:F00C   8   8   STZ $01
00:F00E   8   8   STZ $02
00:F010   8   8   STZ $03
00:F012   8   8   RTS
```

### 00:96AE

Select the outer route by even offset.

```asm
; Source    M   X   Instruction       Interpretation
00:96AE   8   8   LDX $D1
00:96B0   8   8   JMP ($96B3,X)     ; At $D1 = 6 this word selects the checkpoint trampoline.
```

### 00:9D16

Chain to the checkpoint selector.

```asm
; Source    M   X   Instruction       Interpretation
00:9D16   8   8   JMP $A250         ; Retain the original return address through the nested tail jumps.
```

### 00:A1CC

Start the checkpoint's shared setup.

```asm
; Source    M   X   Instruction       Interpretation
00:A1CC   8   8   LDX #$00
00:A1CE   8   8   JSR $87AF         ; Initialize with X = 0.
00:A1D1   8   8   LDX #$01
00:A1D3   8   8   JSR $87AF         ; Repeat with X = 1.
```

### 00:87F4

Clear the shadow in shared setup.

```asm
; Source    M   X   Instruction       Interpretation
00:87F4   8   8   STZ $00B4         ; Use the absolute address, independent of D.
00:87F7   8   8   JSL $08E47B
00:87FB   8   8   RTS
```

### 00:9AB4

An enclosing caller of the phase loop.

```asm
; Source    M   X   Instruction       Interpretation
00:9AB4   8   8   JSR $EF41         ; Wait for route completion.
00:9AB7   8   8   STZ $D1           ; Clear $D1 and $D2 after the whole loop returns.
00:9AB9   8   8   STZ $D2
00:9ABB   8   8   RTS
```

### 00:EF71

Return after the saved status has been restored.

```asm
; Source    M   X   Instruction       Interpretation
00:EF71   8   8   RTS               ; M8/X8 for the enclosing call shown here.
```

### 00:801A

Relocate the interrupt code at startup.

```asm
; Source    M   X   Instruction       Interpretation
00:801A   8   8   LDA #$08
00:801C   8   8   PHA
00:801D   8   8   PLB               ; Set DB to $08.
00:801E   8   8   REP #$30
00:8020  16  16   LDA #$85DD
00:8023  16  16   SEC
00:8024  16  16   SBC #$8000
00:8027  16  16   AND #$FFFE        ; Use even offset $05DC as the last word.
00:802A  16  16   TAX
00:802B  16  16   LDA $8000,X       ; Read words from $08:8000..85DD.
00:802E  16  16   STA $7E2000,X     ; Copy into $7E:2000..25DD, stepping down by two.
00:8032  16  16   DEX
00:8033  16  16   DEX
00:8034  16  16   BPL $00:802B
00:8036  16  16   SEP #$30
00:8038   8   8   LDA #$06
00:803A   8   8   PHA
00:803B   8   8   PLB               ; Set DB to $06. The ramp and scheduler use bank $00 code outside this copy.
```

### 08:8468

Interrupt source for runtime $7E:2468.

Executed from `7E:2468` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8468  7E:2468   8   8   REP #$30          ; The interrupted ramp uses M8/X8. REP normalizes both before saving registers.
08:846A  7E:246A  16  16   PHA
08:846B  7E:246B  16  16   PHB
08:846C  7E:246C  16  16   PHD
08:846D  7E:246D  16  16   PHX
08:846E  7E:246E  16  16   PHY
08:846F  7E:246F  16  16   CLD
08:8470  7E:2470  16  16   LDA #$0000
08:8473  7E:2473  16  16   TCD               ; Install global direct page zero.
08:8474  7E:2474  16  16   SEP #$30
08:8476  7E:2476   8   8   LDA #$06
08:8478  7E:2478   8   8   PHA
08:8479  7E:2479   8   8   PLB               ; Use data bank $06 for WRAM mirrors and I/O.
08:847A  7E:247A   8   8   LDA $4211
08:847D  7E:247D   8   8   LDA $1FDA
08:8480  7E:2480   8   8   AND #$01
08:8482  7E:2482   8   8   BNE $08:8494      ; Odd $1FDA selects the forced blank path.
08:8484  7E:2484   8   8   BIT $4212
08:8487  7E:2487   8   8   BVC $08:8484      ; Wait for bit 6 of $4212.
08:8489  7E:2489   8   8   LDA $00B4
08:848C  7E:248C   8   8   STA $2100         ; Runtime $7E:248C publishes the full $00B4 byte to INIDISP.
08:848F  7E:248F   8   8   INC $09CE         ; Increment the scheduler latch after writing the register.
08:8492  7E:2492   8   8   BRA $08:84D0
```

### 08:8494

Alternate interrupt path.

Executed from `7E:2494` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8494  7E:2494   8   8   BIT $4212
08:8497  7E:2497   8   8   BVC $08:8494      ; Poll the same status bit.
08:8499  7E:2499   8   8   LDA #$80
08:849B  7E:249B   8   8   STA $2100         ; Write $80 directly instead of publishing the ramp value.
```

### 08:832B

Second publication site, executed at $7E:232B.

Executed from `7E:232B` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:832B  7E:232B   8   8   LDA $B4
08:832D  7E:232D   8   8   STA $2100         ; Write the same direct-page shadow to INIDISP at runtime $7E:232D.
08:8330  7E:2330   8   8   BRA $08:8334
```

### 00:820E

Hold the bright state, then descend.

```asm
; Source    M   X   Instruction       Interpretation
00:820E   8   8   LDA #$15
00:8210   8   8   JSR $8669
00:8213   8   8   JSR $85F7         ; Finish rising before loading the hold count.
00:8216   8   8   LDA #$78
00:8218   8   8   JSR $816B         ; Wait $78 counts independently of the ramp delay.
00:821B   8   8   JSR $8619         ; Start the descending ramp.
```

### 00:8239

Repeat the rise and hold sequence.

```asm
; Source    M   X   Instruction       Interpretation
00:8239   8   8   LDA #$06
00:823B   8   8   JSR $8669
00:823E   8   8   JSR $85F7         ; The next instruction replaces the returned accumulator value.
00:8241   8   8   LDA #$78
00:8243   8   8   JSR $816B         ; Wait $78 counts.
```

### 00:9B32

Preset the next phase and timer.

```asm
; Source    M   X   Instruction       Interpretation
00:9B32   8   8   JSR $A1CC
00:9B35   8   8   STZ $1FAE
00:9B38   8   8   STZ $1FB2
00:9B3B   8   8   LDA #$0A
00:9B3D   8   8   STA $D3           ; Set phase $0A.
00:9B3F   8   8   LDA #$3C
00:9B41   8   8   STA $D6           ; Set timer $3C before entering the blocking rise.
00:9B43   8   8   LDA #$03
00:9B45   8   8   JSR $8669
00:9B48   8   8   JMP $85F7         ; Jump to the default ramp.
```

### 00:9B4B

Following timer path.

```asm
; Source    M   X   Instruction       Interpretation
00:9B4B   8   8   DEC $D6
00:9B4D   8   8   BNE $00:9B55      ; Skip the descending ramp until the timer reaches zero.
00:9B4F   8   8   JSR $8619
00:9B52   8   8   JMP $8815
```

### 00:A63C

Advance a separate timed checkpoint.

```asm
; Source    M   X   Instruction       Interpretation
00:A63C   8   8   LDA #$0E
00:A63E   8   8   STA $E0           ; Set countdown $0E.
00:A640   8   8   LDA #$02
00:A642   8   8   STA $D4           ; Select substep 2.
00:A644   8   8   JMP $85F7         ; Jump to the default ramp after storing both.
```

### 00:A647

Following countdown path.

```asm
; Source    M   X   Instruction       Interpretation
00:A647   8   8   DEC $E0
00:A649   8   8   BNE $00:A651      ; Delay substep 4 until the countdown reaches zero.
00:A64B   8   8   LDA #$04
00:A64D   8   8   STA $D4
00:A64F   8   8   STZ $D5
```

### 00:EAB0

Resume with a long read after the ramp.

```asm
; Source    M   X   Instruction       Interpretation
00:EAB0   8   8   LDA #$31
00:EAB2   8   8   JSR $8669
00:EAB5   8   8   JSR $85F7         ; Return only after the shadow equals 15.
00:EAB8   8   8   LDA $7EFF80       ; Replace the accumulator with the byte from $7E:FF80.
00:EABC   8   8   STA $7EFF81
```

### 00:EE73

A sibling phase uses the current shadow.

```asm
; Source    M   X   Instruction       Interpretation
00:EE73   8   8   PHD
00:EE74   8   8   PEA $0000
00:EE77   8   8   PLD               ; Set D = 0 without clearing $B4 here.
00:EE78   8   8   JSR $85F7
00:EE7B   8   8   PLD               ; Restore the local record before setting phase 4.
00:EE7C   8   8   LDA #$04
00:EE7E   8   8   STA $01
00:EE80   8   8   RTS
```

### 00:9149

Schedule the ramp without suspending this caller.

```asm
; Source    M   X   Instruction       Interpretation
00:9149   8   8   STZ $00B4         ; Initialize brightness to zero.
00:914C   8   8   JSR $8641         ; Arm the separate slot. Continue immediately to the $3B write.
00:914F   8   8   LDA #$FF
00:9151   8   8   STA $3B
00:9153   8   8   RTS
```

### 00:98B4

Alternate tail entry to the scheduled rise.

```asm
; Source    M   X   Instruction       Interpretation
00:98B4   8   8   JMP $8641         ; Schedule the task and return through the initializer.
```

### 00:900B

Skip the default parameter setup.

```asm
; Source    M   X   Instruction       Interpretation
00:900B   8   8   LDX #$01
00:900D   8   8   LDY #$02
00:900F   8   8   JMP $85FD         ; Use a step of two per single count.
```

### 00:9972

Pause return chooses the target.

```asm
; Source    M   X   Instruction       Interpretation
00:9972   8   8   LDA $1FAD
00:9975   8   8   CMP #$02
00:9977   8   8   BEQ $00:9980      ; Stage $02 branches to the saved-target loop.
00:9979   8   8   LDX #$01
00:997B   8   8   LDY #$02
00:997D   8   8   JMP $85FD         ; Otherwise use Y = 2 and X = 1. From zero this writes 2, 4, 6, 8, 10, 12, 14 and 15, then returns after eight ordinary counts.
```

### 00:9980

Stage $02 pause return.

```asm
; Source    M   X   Instruction       Interpretation
00:9980   8   8   JMP $A231         ; Jump to a loop whose target comes from the stage snapshot.
```

### 00:C16B

Use the fast rise under D = 0.

```asm
; Source    M   X   Instruction       Interpretation
00:C16B   8   8   PHD
00:C16C   8   8   PEA $0000
00:C16F   8   8   PLD
00:C170   8   8   LDX #$01
00:C172   8   8   LDY #$02
00:C174   8   8   JSR $85FD         ; Supply X = 1 and Y = 2.
00:C177   8   8   PLD               ; Restore record D, then select phase 2 and clear its two following bytes.
00:C178   8   8   LDA #$02
00:C17A   8   8   STA $01
00:C17C   8   8   STZ $02
00:C17E   8   8   STZ $03
00:C180   8   8   JMP $C4EC
```

### 00:CE54

Another fast rise.

```asm
; Source    M   X   Instruction       Interpretation
00:CE54   8   8   LDX #$01
00:CE56   8   8   LDY #$02
00:CE58   8   8   JSR $85FD         ; Use X = 1 and Y = 2.
```

### 00:A231

Stage $02 rises towards a saved value.

```asm
; Source    M   X   Instruction       Interpretation
00:A231   8   8   SEP #$30
00:A233   8   8   LDA $B4
00:A235   8   8   CMP $1F5B         ; Comparison to the saved value supplies carry to ADC.
00:A238   8   8   BEQ $00:A24F      ; Return when the shadow equals the saved target.
00:A23A   8   8   LDA #$02
00:A23C   8   8   ADC $B4
00:A23E   8   8   AND #$7F
00:A240   8   8   CMP $1F5B
00:A243   8   8   BCC $00:A248      ; Clamp at the saved level.
00:A245   8   8   LDA $1F5B
00:A248   8   8   STA $B4
00:A24A   8   8   JSR $815F         ; Wait one count after every write.
00:A24D   8   8   BRA $00:A231
```

### 00:A24F

Target reached.

```asm
; Source    M   X   Instruction       Interpretation
00:A24F   8   8   RTS               ; Return directly on equality.
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `docs/levels/native-level-animation.md`
- `XSharpShared/Graphics/Snes/SnesMasterBrightness.cs`
- `docs/parity/native-code/x2/x2-additional-checkpoints-03.md`
- `docs/parity/native-code/x2/x2-stage-route.md`
- `docs/parity/native-code/x2/x2-boot-scheduler.md`
- `docs/parity/native-code/x2/x2-interrupts.md`
- `XSharp/Engine/Demos/X2StageOpening.cs`
- `XSharp.Tests/X2StageOpeningTests.cs`
- `docs/parity/native-code/x2/x2-pause-return.md`
- `docs/parity/native-code/x2/x2-life-cycle.md`

## Open questions

- Static controller and source review only. Counts refer to successful scheduler scans for ordinary slots and assume the shadow remains untouched between iterations. Interrupt timing, other writers and assignments to the special slot can change the observed duration.
- The listed call paths show how the delay is used. No assertion of exhaustive indirect entry points, stage-specific visual output, host runtime parity or input replay.
