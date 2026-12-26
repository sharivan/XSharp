# X3 — Seven-bit task cancellation at stage and menu transitions

X3 USA $00:81C0 consumes bits zero through six of A, low bit first. Each set bit n clears only the status and delay at D + $30 + $10 times n. With D zero these are the words from $0030 through $0090 at $10-byte intervals. Five bank-zero call sites use byte A and indexes. The $00:AA54 site is additionally confirmed by the ninth entry of the $A60A table. None of the five masks selects slot zero or six. The loop always performs seven shifts in binary arithmetic. P, D, Y and stack depth are restored or unchanged. X ends at $70. A is a shifted word, including the formerly hidden high byte, and no caller treats it or carry as a result.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Task at D + $30 + $10 times slot index | +$00 | 1 | Status. Zero is inactive, one begins execution, two resumes after a delay and three is running. A selected word clear covers this byte and the next. | `00:81C9`, `00:81BC`, `00:815E`, `00:810D`, `00:8140`, `00:814F`, `00:817A`, `00:81AB` |
| Task at D + $30 + $10 times slot index | +$01 | 1 | Delay. Ordinary tasks in state two decrement this byte. Slot six bypasses the decrement. The mask and single-offset services clear the delay even when already inactive. | `00:81C9`, `00:81BC`, `00:8117`, `00:8137`, `00:817A` |
| Task at D + $30 + $10 times slot index | +$02 | 2 | Program-bank entry written by the installer. The absolute indexed dispatch reads $0032 + X in bank $00, corresponding to this word with direct page zero. | `00:81A6`, `00:8148` |
| Task at D + $30 + $10 times slot index | +$04 | 2 | Saved stack pointer for a yielded task. Neither cancellation helper erases it. | `00:817D`, `00:8153` |
| Task at D + $30 + $10 times slot index | +$06 | 2 | Initial stack pointer used on fresh dispatch. | `00:8142`, `00:8145`, `00:8147` |
| Scheduler direct page | +$A0 | 1 | Current task offset. The mask loop uses a temporary X without changing this byte. | `00:813C`, `00:814B`, `00:815C`, `00:8178` |
| Page-zero scheduler | $0040 | 2 | Header selected by bit one. One confirmed occupant is the deferred loader at $B1FC. | `00:B1EF`, `00:B1F4`, `00:8E27` |
| Page-zero scheduler | $0050 | 2 | Header selected by bit two. Offset $20 can hold $B5CC and is cleared by both masks $04 and $1E. | `00:B5BF`, `00:B5C4`, `00:9CFF`, `00:8E27` |
| Page-zero scheduler | $0060 | 2 | Header selected by bit three. Used for the $E624 text task. Both explicit mask-eight calls install direct page zero. | `00:E99A`, `00:E9A2`, `00:C57D`, `00:AA54` |
| Page-zero scheduler | $0070 | 2 | Header selected by bit four. The $8675 and $8687 transition workers share it. | `00:866B`, `00:867D`, `00:8E27`, `00:8E0E`, `00:A0A1` |
| Page-zero scheduler | $0080 | 2 | Header selected by bit five. An actor can place the $96BF worker here. | `01:E1B1`, `01:E1B3`, `00:9F34` |
| Low WRAM | $09CE | 1 | Scheduler pending flag. The mask helper leaves it unchanged. The scanner clears it before the last-slot test. | `00:8103`, `00:8128`, `00:812E` |
| Low WRAM | $1F1C | 1 | Stage signal reloaded after mask four. Its sign determines whether to examine reserve lives. | `00:9CEE`, `00:9D02`, `00:9D05` |
| Record at $0D18 | +$01 | 1 | Even phase offset. Value $10 selects the extra mask-eight caller in the ninth word of $A60A. | `00:A5CC`, `00:A5DD`, `00:A5DF` |
| Record at $0D18 | +$34 | 1 | Completion flag inspected after dispatch and set by the additional caller once its record page is restored. | `00:A5E6`, `00:AA68` |
| Menu at $1E58 | +$02 | 1 | Selector phase. Set to six after the temporary switch to direct page zero. | `00:C520`, `00:C58B` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:81B5` | `A3 81` | `00` | `00:81A3` | `00:81B4` | Install the task under direct page zero. |
| `00:812C` | `FB 80` | `00` | `00:80FB` | `00:812B` | Return to the scheduler wait path. |
| `00:813A` | `FB 80` | `00` | `00:80FB` | `00:8139` | An inactive last slot returns to the same wait path. |
| `00:8870` | `14 8E` | `00` | `00:8E14` | `00:8866` | The second outer entry selects the +$39 dispatcher. |
| `00:8E19` | `1F 8E` | `00` | `00:8E1F` | `00:8E16` | Enter the $1E cancellation and reset phase. |
| `00:8E1B` | `36 8F` | `00` | `00:8F36` | `00:8E16` | Next step after setup. |
| `00:8E1D` | `A4 8F` | `00` | `00:8FA4` | `00:8E16` | Third local step. |
| `00:9F20` | `26 9F` | `00` | `00:9F26` | `00:9F1D` | Cancel the header at offset $50 and save state. |
| `00:9F22` | `13 A0` | `00` | `00:A013` | `00:9F1D` | Second subphase. |
| `00:9F24` | `7E A0` | `00` | `00:A07E` | `00:9F1D` | Third subphase. |
| `00:A61A` | `42 AA` | `00` | `00:AA42` | `00:A5E1` | Byte offset $10 in the $A60A table reaches another mask-eight site. |
| `00:C525` | `2D C5` | `00` | `00:C52D` | `00:C522` | Initialize the counters. |
| `00:C527` | `4F C5` | `00` | `00:C54F` | `00:C522` | Set the three bytes. |
| `00:C529` | `5F C5` | `00` | `00:C55F` | `00:C522` | Clear them and count one pair. |
| `00:C52B` | `8E C5` | `00` | `00:C58E` | `00:C522` | Advance the descending phase. |
| `00:8E28` | `C0 81` | `00` | `00:81C0` | `00:8E27` | Cancel four task headers with mask $1E. |
| `00:9D00` | `C0 81` | `00` | `00:81C0` | `00:9CFF` | Cancel offset $20 with mask $04. |
| `00:9F35` | `C0 81` | `00` | `00:81C0` | `00:9F34` | Cancel offset $50 with mask $20. |
| `00:AA55` | `C0 81` | `00` | `00:81C0` | `00:AA54` | Cancel offset $30 with mask $08 on page zero. |
| `00:C57E` | `C0 81` | `00` | `00:81C0` | `00:C57D` | Cancel offset $30 with mask $08 outside the selector page. |
| `00:8E0A` | `B9 81` | `00` | `00:81B9` | `00:8E09` | Clear offset $30. |
| `00:8E0F` | `B9 81` | `00` | `00:81B9` | `00:8E0E` | Clear offset $40. |
| `00:A0A2` | `B9 81` | `00` | `00:81B9` | `00:A0A1` | Clear offset $40 by tail transfer. |
| `00:B1F5` | `A3 81` | `00` | `00:81A3` | `00:B1F4` | Install offset $10. |
| `00:B5C5` | `A3 81` | `00` | `00:81A3` | `00:B5C4` | Install offset $20. |
| `00:E9A3` | `A3 81` | `00` | `00:81A3` | `00:E9A2` | Install offset $30. |
| `00:8673` | `A3 81` | `00` | `00:81A3` | `00:8672` | Install $8675 at offset $40. |
| `00:8685` | `A3 81` | `00` | `00:81A3` | `00:8684` | Install $8687 at offset $40. |
| `00:8679` | `5A 81` | `00` | `00:815A` | `00:8678` | Finish the first task. |
| `00:868B` | `5A 81` | `00` | `00:815A` | `00:868A` | Finish the second task. |
| `00:96DC` | `62 81` | `00` | `00:8162` | `00:96DB` | Yield the slot at offset $50. |
| `00:886A` | `62 81` | `00` | `00:8162` | `00:8869` | Yield the outer task. |
| `01:E1B4` | `AF 81 00` | encoded | `00:81AF` | `01:E1B3` | Install the bank-zero task with direct page zero. |
| `01:E1B8` | `E0 E3 01` | encoded | `01:E3E0` | `01:E1B7` | Continue setup after registering the task. |
| `00:A601` | `6B AA` | `00` | `00:AA6B` | `00:A600` | Yield before looping. |
| `00:AA71` | `62 81` | `00` | `00:8162` | `00:AA70` | Yield with direct page zero. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:81C0

Cancel selected scheduler records without changing the direct page.

```asm
; Source    M   X   Instruction       Interpretation
00:81C0   8   8   PHP               ; Save P before modifying carry or register widths. Callers supply a byte mask in A.
00:81C1   8   8   REP #$30          ; Use 16-bit A and indexes. The hidden accumulator high byte participates in the shifts but can never reach carry within seven iterations.
00:81C3  16  16   LDX #$0000        ; Ignore incoming X and begin with descriptor offset zero.
00:81C6  16  16   LSR A             ; Shift the next mask bit into carry, low bit first.
00:81C7  16  16   BCC $00:81CB      ; Carry clear leaves this record untouched.
00:81C9  16  16   STZ $30,X         ; A set bit clears a word at D + $30 + X, spanning the status and delay bytes only.
00:81CB  16  16   PHA               ; Save the shifted mask even when the record was skipped.
00:81CC  16  16   CLC               ; Avoid adding the previous mask bit to the stride.
00:81CD  16  16   TXA
00:81CE  16  16   ADC #$0010        ; In ordinary binary mode, advance by 16 bytes.
00:81D1  16  16   TAX
00:81D2  16  16   PLA               ; Restore the shifted word before comparing X.
00:81D3  16  16   CPX #$0070        ; Stop at the exclusive offset $70.
00:81D6  16  16   BCC $00:81C6      ; Process offsets zero through $60 even if all remaining bits are zero.
00:81D8  16  16   PLP               ; Restore P, including original carry, M, X, N and Z. This is not a success flag.
```

### 00:81D9

Return to the bank-zero caller.

```asm
; Source    M   X   Instruction       Interpretation
00:81D9   8   8   RTS               ; At the five byte-width sites X is $70 and Y is preserved. The full accumulator holds its initial word shifted right seven places.
```

### 00:81B9

Clear one header word at an offset already supplied in X.

```asm
; Source    M   X   Instruction       Interpretation
00:81B9   8   8   PHP
00:81BA   8   8   REP #$20          ; Widen A only, retaining the caller index width.
00:81BC  16   8   STZ $30,X         ; Clear the same two bytes as one selected iteration of $81C0. There is no mask scan or bounds check.
00:81BE  16   8   PLP               ; Restore P. Neither A nor X was overwritten.
```

### 00:81BF

Finish single cancellation.

```asm
; Source    M   X   Instruction       Interpretation
00:81BF   8   8   RTS               ; This return is immediately before the independent mask entry.
```

### 00:815A

Contrast natural task completion with cancellation.

```asm
; Source    M   X   Instruction       Interpretation
00:815A   8   8   SEP #$30
00:815C   8   8   LDX $A0           ; Load the running offset from +$A0.
00:815E   8   8   STZ $30,X         ; Only the status byte is cleared with M set.
00:8160   8   8   BRA $00:811B      ; Continue the scheduler scan directly, without RTS.
```

### 00:81A3

Install a task into the same descriptor layout.

```asm
; Source    M   X   Instruction       Interpretation
00:81A3   8   8   PHP
00:81A4   8   8   REP #$20          ; Widen A to use the full entry word. Some callers arrive with 16-bit A already. Others use XBA and two byte loads.
00:81A6  16   8   STA $32,X         ; Set the two-byte entry at D + $32 + X.
00:81A8  16   8   LDA #$0101
00:81AB  16   8   STA $30,X         ; Write state one and delay one as a single word.
00:81AD  16   8   PLP               ; Restore the incoming widths. The stack and entry fields survive later header cancellation.
```

### 00:81AE

Return to an installer.

```asm
; Source    M   X   Instruction       Interpretation
00:81AE   8   8   RTS               ; This RTS is also used by the long-call wrapper.
```

### 00:81AF

Install from another bank while preserving its direct page.

```asm
; Source    M   X   Instruction       Interpretation
00:81AF   8   8   PHD
00:81B0   8   8   PEA $0000
00:81B3   8   8   PLD               ; Use direct page zero regardless of the source actor.
00:81B4   8   8   JSR $81A3         ; Pass the assembled entry word and the offset in X.
00:81B7   8   8   PLD               ; Restore the caller direct page before RTL.
00:81B8   8   8   RTL
```

### 00:8101

Poll pending work and scan normal scheduler offsets.

```asm
; Source    M   X   Instruction       Interpretation
00:8101   8  16   SEP #$30          ; Use byte A and indexes.
00:8103   8   8   LDA $09CE
00:8106   8   8   BEQ $00:8103      ; Wait for the pending byte.
00:8108   8   8   INC $09CB
00:810B   8   8   LDX #$00          ; Start the scan at X zero.
00:810D   8   8   LDA $30,X
00:810F   8   8   CMP #$01
00:8111   8   8   BEQ $00:813C      ; Status one starts a fresh task.
00:8113   8   8   CMP #$02
00:8115   8   8   BNE $00:811B      ; Any value except one or two skips this descriptor, including a cleared header.
00:8117   8   8   DEC $31,X         ; Only status two decrements its delay.
00:8119   8   8   BEQ $00:814B      ; Zero after decrement resumes the saved task.
00:811B   8   8   TXA
00:811C   8   8   CLC
00:811D   8   8   ADC #$10          ; Advance by $10.
00:811F   8   8   TAX
00:8120   8   8   CPX #$60
00:8122   8   8   BEQ $00:812E      ; Offset $60 takes the special last-slot check.
00:8124   8   8   CPX #$70
00:8126   8   8   BNE $00:810D      ; The normal loop also has an exclusive limit of $70.
00:8128   8   8   STZ $09CE         ; Clear the pending byte at the end of a pass.
00:812B   8   8   JMP $80FB
```

### 00:812E

Process the seventh descriptor separately.

```asm
; Source    M   X   Instruction       Interpretation
00:812E   8   8   STZ $09CE         ; Clear the pending byte before reading the final descriptor.
00:8131   8   8   LDA $30,X
00:8133   8   8   CMP #$01
00:8135   8   8   BEQ $00:813C      ; Status one starts a new task.
00:8137   8   8   BCS $00:814B      ; Any value above one resumes without the normal delay decrement.
00:8139   8   8   JMP $80FB         ; A canceled status zero returns to the wait loop.
```

### 00:813C

Start a task from its retained entry and initial stack words.

```asm
; Source    M   X   Instruction       Interpretation
00:813C   8   8   STX $A0           ; Record the active descriptor offset.
00:813E   8   8   LDA #$03
00:8140   8   8   STA $30,X         ; Mark it running.
00:8142   8   8   LDA $37,X
00:8144   8   8   XBA               ; Move the stack high byte into the hidden half of A.
00:8145   8   8   LDA $36,X
00:8147   8   8   TCS               ; Install the full stack pointer.
00:8148   8   8   JMP ($0032,X)     ; Read the bank-zero word at $0032 + X. With D zero this is the entry written by the installer.
```

### 00:814B

Resume a previously yielded task.

```asm
; Source    M   X   Instruction       Interpretation
00:814B   8   8   STX $A0
00:814D   8   8   LDA #$03
00:814F   8   8   STA $30,X         ; Mark it running.
00:8151   8   8   REP #$30
00:8153  16  16   LDA $34,X         ; Read the saved stack pointer as a word.
00:8155  16  16   TCS
00:8156  16  16   PLP               ; The next register pulls use the widths that this task saved at yield.
```

### 00:8157

Pull saved registers for the byte-width yield case.

```asm
; Source    M   X   Instruction       Interpretation
00:8157   8   8   PLY               ; This example follows an eight-bit index caller. PLP can also restore wider pulls.
00:8158   8   8   PLX
00:8159   8   8   RTS               ; Resume the task at its saved return address.
```

### 00:8162

Yield the current task for one scheduler count.

```asm
; Source    M   X   Instruction       Interpretation
00:8162   8   8   PHX               ; Save indexes in the widths supplied by the task.
00:8163   8   8   PHY
00:8164   8   8   PHP               ; Save its processor status.
00:8165   8   8   REP #$20
00:8167  16   8   SEP #$10
00:8169  16   8   LDA #$0102        ; The word combines status two and a delay of one.
00:816C  16   8   BRA $00:8178      ; Join the common save path.
```

### 00:8178

Save a yielded task and continue scanning.

```asm
; Source    M   X   Instruction       Interpretation
00:8178  16   8   LDX $A0
00:817A  16   8   STA $30,X         ; Replace the current status and delay word, even if that record was cleared earlier.
00:817C  16   8   TSC
00:817D  16   8   STA $34,X         ; Capture the stack separately. Header cancellation does not erase this pointer.
00:817F  16   8   SEP #$30
00:8181   8   8   BRA $00:811B      ; Resume the scheduler after the current offset.
```

### 00:885C

Initialize the outer selection and dispatch one step per yield.

```asm
; Source    M   X   Instruction       Interpretation
00:885C   8   8   STZ $38
00:885E   8   8   STZ $39
00:8860   8   8   STZ $3A
00:8862   8   8   STZ $3C
00:8864   8   8   LDX $38           ; The current selector is the byte offset at +$38.
00:8866   8   8   JSR ($886E,X)     ; Offset two selects $8E14.
00:8869   8   8   JSR $8162         ; After the selected step, yield the running task for one count.
00:886C   8   8   BRA $00:8864
```

### 00:8E14

Select the setup that uses a four-bit cancellation mask.

```asm
; Source    M   X   Instruction       Interpretation
00:8E14   8   8   LDX $39
00:8E16   8   8   JMP ($8E19,X)     ; Three program-bank words are indexed directly by the even step byte.
```

### 00:8E1F

Clear four task headers before the transition reset.

```asm
; Source    M   X   Instruction       Interpretation
00:8E1F   8   8   LDA #$02
00:8E21   8   8   STA $39           ; Advance +$39 from zero to two first.
00:8E23   8   8   STZ $3C
00:8E25   8   8   LDA #$1E          ; Bits one through four are set.
00:8E27   8   8   JSR $81C0         ; Clear the words at D + $40, $50, $60 and $70. Offsets $30, $80 and $90 survive.
00:8E2A   8   8   JSR $8641         ; Continue to the transition helper with no test of the returned accumulator.
00:8E2D   8   8   LDY #$02
00:8E2F   8   8   JSR $8561
00:8E32   8   8   STZ $09D1
00:8E35   8   8   LDX #$00          ; Supply a new index for the first initialization pass.
00:8E37   8   8   JSR $87D7
00:8E3A   8   8   LDX #$01
00:8E3C   8   8   JSR $87D7         ; Run the second pass with one.
```

### 00:8E07

The preceding exit uses the one-record routine twice.

```asm
; Source    M   X   Instruction       Interpretation
00:8E07   8   8   LDX #$30
00:8E09   8   8   JSR $81B9         ; X equals $30, clearing D + $60 and $61.
00:8E0C   8   8   LDX #$40
00:8E0E   8   8   JSR $81B9         ; X equals $40, clearing D + $70 and $71. Together these two writes equal the header effect of mask $18.
00:8E11   8   8   JMP $8641         ; Tail-call the transition helper.
```

### 00:9CDE

On timeout or a nonzero stage signal, cancel offset $20 before testing the signal sign.

```asm
; Source    M   X   Instruction       Interpretation
00:9CDE   8   8   DEC $D6
00:9CE0   8   8   BEQ $00:9CF3      ; Expiration skips this pass of update services.
00:9CE2   8   8   INC $09CC
00:9CE5   8   8   JSR $D957
00:9CE8   8   8   JSR $DE3A
00:9CEB   8   8   JSR $DD59
00:9CEE   8   8   LDA $1F1C
00:9CF1   8   8   BEQ $00:9D5E      ; Otherwise a zero signal returns immediately.
00:9CF3   8   8   LDY #$04
00:9CF5   8   8   JSR $8561
00:9CF8   8   8   LDA #$F1
00:9CFA   8   8   JSR $8579
00:9CFD   8   8   LDA #$04          ; Mask four selects bit two.
00:9CFF   8   8   JSR $81C0         ; Clear D + $50 and $51. The service does not touch the signal or reserve lives.
00:9D02   8   8   LDA $1F1C         ; Reload the stage signal so the next branch uses fresh flags.
00:9D05   8   8   BPL $00:9D1C      ; A nonnegative value reaches the reserve test.
00:9D07   8   8   JSR $8641
00:9D0A   8   8   LDA $1FAE
00:9D0D   8   8   BEQ $00:9D56      ; Stage zero bypasses the nonzero-stage redirect.
00:9D0F   8   8   LDA #$40
00:9D11   8   8   TSB $1FB2         ; Set bit six on the negative-signal redirect.
00:9D14   8   8   LDA #$10
00:9D16   8   8   STA $D2
00:9D18   8   8   STZ $D3
00:9D1A   8   8   BRA $00:9D40      ; Join common reset.
```

### 00:9D1C

Resolve the nonnegative signal independently of the mask result.

```asm
; Source    M   X   Instruction       Interpretation
00:9D1C   8   8   LDA $1FB4
00:9D1F   8   8   BEQ $00:9D56      ; Zero reserves enter the separate fallback.
00:9D21   8   8   DEC $1FB4         ; Only a positive reserve count reaches this decrement.
00:9D24   8   8   LDA #$04
00:9D26   8   8   STA $D1
00:9D28   8   8   STZ $D2
00:9D2A   8   8   STZ $D3
00:9D2C   8   8   JSR $8641
00:9D2F   8   8   LDA $1FAE
00:9D32   8   8   CMP #$0C
00:9D34   8   8   BNE $00:9D40      ; Stage $0C alone takes the checkpoint test.
00:9D36   8   8   LDA $1FB5
00:9D39   8   8   BEQ $00:9D40      ; A zero checkpoint is unchanged.
00:9D3B   8   8   LDA #$01
00:9D3D   8   8   STA $1FB5         ; Normalize a nonzero checkpoint to one.
```

### 00:9D40

Run the common reset sequence.

```asm
; Source    M   X   Instruction       Interpretation
00:9D40   8   8   LDX #$00          ; Initialize X explicitly. No outgoing index from the clear helper is used.
00:9D42   8   8   JSR $87D7
00:9D45   8   8   LDX #$01
00:9D47   8   8   JSR $87D7
00:9D4A   8   8   JSR $85C5
00:9D4D   8   8   JSR $8841
00:9D50   8   8   JSR $8824
00:9D53   8   8   JMP $86F5         ; Tail-transfer after the two passes and reset services.
```

### 00:9D56

Use the fallback phase or return.

```asm
; Source    M   X   Instruction       Interpretation
00:9D56   8   8   LDA #$0A
00:9D58   8   8   STA $D1           ; Select phase ten and clear both inner steps.
00:9D5A   8   8   STZ $D2
00:9D5C   8   8   STZ $D3
00:9D5E   8   8   RTS               ; The no-signal path jumps directly to this return.
```

### 00:9F1B

Select a rematch setup phase.

```asm
; Source    M   X   Instruction       Interpretation
00:9F1B   8   8   LDX $D3
00:9F1D   8   8   JMP ($9F20,X)     ; Use the current +$D3 as an even offset.
```

### 00:9F26

Cancel offset $50 before the two initialization passes and six-byte save.

```asm
; Source    M   X   Instruction       Interpretation
00:9F26   8   8   LDA #$02
00:9F28   8   8   STA $D3           ; Schedule subphase two first.
00:9F2A   8   8   JSR $8641
00:9F2D   8   8   LDA #$F1
00:9F2F   8   8   JSR $8579
00:9F32   8   8   LDA #$20          ; Mask $20 selects bit five.
00:9F34   8   8   JSR $81C0         ; Clear D + $80 and $81.
00:9F37   8   8   LDX #$00          ; Replace the final scan index with zero.
00:9F39   8   8   JSR $87D7
00:9F3C   8   8   LDX #$01
00:9F3E   8   8   JSR $87D7         ; Repeat with index one.
00:9F41   8   8   LDA $09FF
00:9F44   8   8   STA $7FBE00       ; Start the save at $7F:BE00 with the HP byte.
00:9F48   8   8   LDA $0A0B
00:9F4B   8   8   STA $7FBE01
00:9F4F   8   8   LDA $0A66
00:9F52   8   8   STA $7FBE02
00:9F56   8   8   LDA $0A67
00:9F59   8   8   STA $7FBE03
00:9F5D   8   8   LDA $0A8F
00:9F60   8   8   STA $7FBE04
00:9F64   8   8   LDA $0A96
00:9F67   8   8   STA $7FBE05       ; End with the sixth byte. These writes occur after the cancellation.
```

### 00:A09F

The rematch sequence also has a single-offset cancellation.

```asm
; Source    M   X   Instruction       Interpretation
00:A09F   8   8   LDX #$40
00:A0A1   8   8   JMP $81B9         ; Tail-jump to $81B9 with offset $40. This affects the header at D + $70, unlike the earlier $20 mask.
```

### 00:A5C5

Find a fifth direct call through the $0D18 sequence.

```asm
; Source    M   X   Instruction       Interpretation
00:A5C5   8   8   INC $09CC
00:A5C8   8   8   PEA $0D18
00:A5CB   8   8   PLD               ; Use D = $0D18 when reading the phase.
00:A5CC   8   8   LDX $01
00:A5CE   8   8   BEQ $00:A5DF      ; Initial phase zero dispatches directly.
00:A5D0   8   8   CPX #$0E
00:A5D2   8   8   BEQ $00:A5DF      ; Phase $0E also bypasses the input override.
00:A5D4   8   8   LDA $00A9
00:A5D7   8   8   BIT #$D0
00:A5D9   8   8   BEQ $00:A5DF      ; No selected input leaves the existing phase unchanged.
00:A5DB   8   8   LDX #$10
00:A5DD   8   8   STX $01           ; Force phase $10, selecting the ninth table word.
00:A5DF   8   8   LDX $01
00:A5E1   8   8   JSR ($A60A,X)     ; The word $AA42 at $A61A leads to the call at $AA54.
00:A5E4   8   8   SEP #$20
00:A5E6   8   8   LDA $34
00:A5E8   8   8   BNE $00:A605      ; The selected routine sets +$34 to one, directing execution to $A605.
```

### 00:AA42

Cancel the same word as the stage selector under explicit direct page zero.

```asm
; Source    M   X   Instruction       Interpretation
00:AA42   8   8   LDY #$02
00:AA44   8   8   JSR $8561
00:AA47   8   8   PEA $0000
00:AA4A   8   8   PLD               ; Switch to direct page zero for the transition service.
00:AA4B   8   8   JSR $8641
00:AA4E   8   8   PEA $0000
00:AA51   8   8   PLD               ; Reassert page zero before loading the mask.
00:AA52   8   8   LDA #$08
00:AA54   8   8   JSR $81C0         ; Mask eight clears absolute $0060 and $0061.
00:AA57   8   8   PEA $0D18
00:AA5A   8   8   PLD               ; Reinstall D = $0D18.
00:AA5B   8   8   LDA $37
00:AA5D   8   8   STA $1FAE         ; Commit the stage from the record at +$37.
00:AA60   8   8   STZ $1FB5         ; Reset checkpoint.
00:AA63   8   8   STZ $0A54
00:AA66   8   8   LDA #$01
00:AA68   8   8   STA $34           ; Signal completion to the caller through record +$34.
00:AA6A   8   8   RTS
```

### 00:A605

Complete the $0D18 sequence.

```asm
; Source    M   X   Instruction       Interpretation
00:A605   8   8   PEA $0000
00:A608   8   8   PLD               ; Install D = zero before returning.
00:A609   8   8   RTS
```

### 00:C520

Select a stage-menu transition phase.

```asm
; Source    M   X   Instruction       Interpretation
00:C520   8   8   LDX $02
00:C522   8   8   JMP ($C525,X)     ; Four words select setup, two alternating steps and the descending counter.
```

### 00:C52D

Initialize the selector counters.

```asm
; Source    M   X   Instruction       Interpretation
00:C52D   8   8   SEP #$30
00:C52F   8   8   LDA #$02
00:C531   8   8   STA $26           ; Set the two-update divider.
00:C533   8   8   LDA #$0E
00:C535   8   8   STA $28           ; Start the descending value at fourteen.
00:C537   8   8   LDA #$08
00:C539   8   8   STA $27           ; Count eight alternating pairs.
00:C53B   8   8   LDA #$17
00:C53D   8   8   STA $00C1
00:C540   8   8   STZ $00C9
00:C543   8   8   LDA #$3F
00:C545   8   8   STA $00CA
00:C548   8   8   LDA #$02
00:C54A   8   8   STA $02           ; Choose step two.
00:C54C   8   8   STZ $03
00:C54E   8   8   RTS
```

### 00:C54F

Set three control bytes to $1F.

```asm
; Source    M   X   Instruction       Interpretation
00:C54F   8   8   LDA #$1F
00:C551   8   8   STA $00CB
00:C554   8   8   STA $00CC
00:C557   8   8   STA $00CD
00:C55A   8   8   LDA #$04
00:C55C   8   8   STA $02           ; Select step four.
00:C55E   8   8   RTS
```

### 00:C55F

Clear the three bytes and count one pair.

```asm
; Source    M   X   Instruction       Interpretation
00:C55F   8   8   STZ $00CB
00:C562   8   8   STZ $00CC
00:C565   8   8   STZ $00CD
00:C568   8   8   DEC $27
00:C56A   8   8   BEQ $00:C571      ; Only the eighth decrement reaches the mask call.
00:C56C   8   8   LDA #$02
00:C56E   8   8   STA $02           ; Otherwise alternate back to step two.
00:C570   8   8   RTS
```

### 00:C571

Cancel the offset-$30 worker using direct page zero.

```asm
; Source    M   X   Instruction       Interpretation
00:C571   8   8   STZ $00C9
00:C574   8   8   STZ $00CA
00:C577   8   8   PEA $0000
00:C57A   8   8   PLD               ; Temporarily install D = zero.
00:C57B   8   8   LDA #$08
00:C57D   8   8   JSR $81C0         ; Mask eight clears $0060 and $0061. Applying it on the menu page would have addressed $1EB8.
00:C580   8   8   PEA $1E58
00:C583   8   8   PLD               ; Restore D = $1E58 explicitly.
00:C584   8   8   LDY #$04
00:C586   8   8   JSR $8561         ; The next helper receives Y four.
00:C589   8   8   LDA #$06
00:C58B   8   8   STA $02           ; Choose phase six on the restored page.
00:C58D   8   8   RTS
```

### 00:C58E

Wait for the menu divider.

```asm
; Source    M   X   Instruction       Interpretation
00:C58E   8   8   DEC $26
00:C590   8   8   BEQ $00:C593      ; Only the decrement to zero advances the descending byte.
00:C592   8   8   RTS
```

### 00:C593

Update the descending value.

```asm
; Source    M   X   Instruction       Interpretation
00:C593   8   8   LDA #$02
00:C595   8   8   STA $26
00:C597   8   8   LDA $28
00:C599   8   8   STA $00B4         ; Store the current value before decrementing.
00:C59C   8   8   DEC A
00:C59D   8   8   STA $28
00:C59F   8   8   BMI $00:C5A2      ; A decrement from zero to $FF ends the sequence.
00:C5A1   8   8   RTS
```

### 00:C5A2

Complete the stage-menu transition.

```asm
; Source    M   X   Instruction       Interpretation
00:C5A2   8   8   SEP #$30
00:C5A4   8   8   INC $00D1
00:C5A7   8   8   INC $00D1         ; Increase the global mode by two.
00:C5AA   8   8   STZ $00D2
00:C5AD   8   8   STZ $00D3
00:C5B0   8   8   STZ $00D4
00:C5B3   8   8   STZ $00D5         ; Finish clearing the four subordinate bytes.
00:C5B6   8   8   LDA #$51
00:C5B8   8   8   STA $2107
00:C5BB   8   8   RTS
```

### 00:B1E4

Identify a user of the first selected word in mask $1E.

```asm
; Source    M   X   Instruction       Interpretation
00:B1E4   8   8   REP #$20
00:B1E6  16   8   SEP #$10          ; Use byte indexes and word A.
00:B1E8  16   8   LDA #$0000
00:B1EB  16   8   TCD               ; Install D zero.
00:B1EC  16   8   LDA #$B1FC        ; Pass entry $B1FC to the installer.
00:B1EF  16   8   LDX #$10
00:B1F1  16   8   STX $0040
00:B1F4  16   8   JSR $81A3         ; X is $10, so the entry goes at $0042 and its header at $0040.
```

### 00:B5B4

Identify a worker affected by mask four.

```asm
; Source    M   X   Instruction       Interpretation
00:B5B4   8   8   REP #$20
00:B5B6  16   8   SEP #$10
00:B5B8  16   8   LDA #$0000
00:B5BB  16   8   TCD               ; Install D zero.
00:B5BC  16   8   LDA #$B5CC        ; Pass entry $B5CC.
00:B5BF  16   8   LDX #$20          ; Offset $20 selects header $0050.
00:B5C1  16   8   STX $0050
00:B5C4  16   8   JSR $81A3         ; Register the worker. Clearing its header retains the entry word at $0052.
```

### 00:E994

Identify the text worker affected by mask eight.

```asm
; Source    M   X   Instruction       Interpretation
00:E994   8   8   REP #$20
00:E996  16   8   LDA #$0000
00:E999  16   8   TCD               ; Set direct page zero.
00:E99A  16   8   LDX #$30          ; The caller set byte indexes at $E97F.
00:E99C  16   8   STX $0060
00:E99F  16   8   LDA #$E624        ; The bank-zero worker starts at $E624.
00:E9A2  16   8   JSR $81A3         ; Install at $0060. Clearing this word bypasses the worker regardless of its text position.
```

### 00:8669

Install the first transition worker with a split entry word.

```asm
; Source    M   X   Instruction       Interpretation
00:8669   8   8   SEP #$30
00:866B   8   8   LDX #$40          ; Offset $40 identifies header $0070.
00:866D   8   8   LDA #$86
00:866F   8   8   XBA               ; Move $86 into the high byte of the accumulator.
00:8670   8   8   LDA #$75          ; The low byte completes $8675.
00:8672   8   8   JMP $81A3         ; Tail-call the installer, which widens A to write the complete word.
```

### 00:8675

Finish the first transition worker normally.

```asm
; Source    M   X   Instruction       Interpretation
00:8675   8   8   JSR $861F
00:8678   8   8   JMP $815A         ; Natural completion clears only the status through $815A.
```

### 00:867B

Install a different transition worker in the same descriptor.

```asm
; Source    M   X   Instruction       Interpretation
00:867B   8   8   SEP #$30
00:867D   8   8   LDX #$40          ; Offset $40 is unchanged.
00:867F   8   8   LDA #$86
00:8681   8   8   XBA               ; Move the bank-local entry high byte into B.
00:8682   8   8   LDA #$87          ; Complete the word $8687.
00:8684   8   8   JMP $81A3         ; Both transition workers can be stopped by mask bit four.
```

### 00:8687

Finish the second transition worker normally.

```asm
; Source    M   X   Instruction       Interpretation
00:8687   8   8   JSR $8641
00:868A   8   8   JMP $815A         ; Tail-jump to status-only completion.
```

### 01:E1A7

Identify a user of the rematch cancellation word.

```asm
; Source    M   X   Instruction       Interpretation
01:E1A7   8   8   JSR $E3DD
01:E1AA   8   8   BNE $01:E1BB      ; A nonzero check bypasses this installation.
01:E1AC   8   8   LDA #$96
01:E1AE   8   8   XBA               ; Assemble the bank-zero entry $96BF with XBA and a low-byte load.
01:E1AF   8   8   LDA #$BF
01:E1B1   8   8   LDX #$50          ; Offset $50 corresponds to header $0080 on direct page zero.
01:E1B3   8   8   JSL $0081AF       ; This is a three-byte JSL operand into bank zero. The wrapper preserves the actor direct page.
01:E1B7   8   8   JSL $01E3E0       ; Proceed to a separate bank-one helper after registration.
01:E1BB   8   8   RTS
```

### 00:96BF

Follow that installed worker to its first yield.

```asm
; Source    M   X   Instruction       Interpretation
00:96BF   8   8   LDA #$17
00:96C1   8   8   STA $00C1         ; Write the initial control value.
00:96C4   8   8   LDA #$09
00:96C6   8   8   STA $00CE
00:96C9   8   8   LDA #$FF
00:96CB   8   8   STA $00BF
00:96CE   8   8   STA $00C0
00:96D1   8   8   REP #$20
00:96D3  16   8   LDA $00B5
00:96D6  16   8   STA $00BD         ; Copy a word from $00B5 to $00BD.
00:96D9  16   8   SEP #$20
00:96DB   8   8   JSR $8162         ; Yield with delay one. The header at $0080 controls later eligibility.
```

### 00:80FB

Reset the scheduler stack before polling.

```asm
; Source    M   X   Instruction       Interpretation
00:80FB   8   8   REP #$10
00:80FD   8  16   LDX #$02FF        ; Set the common stack top to $02FF.
00:8100   8  16   TXS               ; The following SEP restores byte indexes for the scan.
```

### 00:816E

Build an explicit delay instead of the one-count yield.

```asm
; Source    M   X   Instruction       Interpretation
00:816E   8   8   PHX
00:816F   8   8   PHY
00:8170   8   8   PHP
00:8171   8   8   SEP #$30
00:8173   8   8   XBA               ; Move the incoming byte into the upper half of A.
00:8174   8   8   LDA #$02          ; Set the status byte to two.
00:8176   8   8   REP #$20          ; The word written by the shared path carries delay in the high byte.
```

### 00:A5EA

Loop while the selected step has not set the completion flag.

```asm
; Source    M   X   Instruction       Interpretation
00:A5EA   8   8   JSR $DB9F
00:A5ED   8   8   JSR $DB07
00:A5F0   8   8   JSR $DA7F
00:A5F3   8   8   JSR $DC06
00:A5F6   8   8   STZ $1F1E
00:A5F9   8   8   PEA $0000
00:A5FC   8   8   PLD               ; Restore page zero for the shared update.
00:A5FD   8   8   JSR $DD59
00:A600   8   8   JSR $AA6B
00:A603   8   8   BRA $00:A5C5      ; Begin another selector pass.
```

### 00:AA6B

Preserve the direct page across the yield.

```asm
; Source    M   X   Instruction       Interpretation
00:AA6B   8   8   PHD
00:AA6C   8   8   PEA $0000
00:AA6F   8   8   PLD               ; Run with D zero so the scheduler finds its descriptors.
00:AA70   8   8   JSR $8162
00:AA73   8   8   PLD               ; Restore D when the task resumes.
00:AA74   8   8   RTS
```

## Sources

- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-service-00b1dc.md`
- `docs/parity/native-code/x3/x3-event-05.md`
- `docs/parity/native-code/x3/x3-life-cycle.md`
- `docs/parity/native-code/x3/x3-stage-route.md`
- `docs/parity/native-code/x3/x3-additional-checkpoints-12.md`
- `XSharp/Engine/Players/X3CapsuleDialogueTextControl.cs`
- `XSharp/Engine/Players/X3CapsuleDialogueWindowControl.cs`
- `XSharp.Tests/X3CapsuleDialogueNativeTaskTests.cs`

## Open questions

- The listed installers identify possible occupants. No execution trace establishes which tasks are active at each cancellation. The helper neither checks ownership nor runs a teardown routine. An already executing task can write its own header again at yield.
- X3CapsuleDialogueTextControl marks normal completion in its own state, and X3CapsuleDialogueWindowControl tests the host TextRunning input. Native cancellation clears a scheduler header without executing the text completion path. A matching host cancellation during the stage transition was not verified.
- The arithmetic assumes the native binary-mode convention. The helper sets register widths but never clears decimal mode. The indirect task entry and initial stack survive cancellation. This static review does not establish the task resume timing of a particular transition.
