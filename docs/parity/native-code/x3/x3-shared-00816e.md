# X3 — Variable task delay for the X3 pause exit and opening sequence

Verified X3 USA SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. Both supplied bank-zero JSRs reach $816E with byte A and indexes. This cooperative delay consumes A low and saves X, Y and P on the caller's stack. The scheduler restores S and P, pulls Y and X and executes RTS. Carry and widths survive, N and Z reflect the restored X, and A contains the recovered S. D zero and the ordinary data bank $06 are conventions. D and DBR are absent from this saved frame. Slot $60 bypasses countdown. At $C707 an accepted exit waits sixty ordinary visits before selecting close. At $887B the opening sequence waits once before testing a raw Start edge, which may discard the long caller's stack. X3PauseMenuController represents native exit offset four by cursor 15. NativePauseMenu supplies permission and marks an accepted exit pending. NativeStageExitRules matches the ROM offset table divided by two plus one. I checked all 330 eligibility rows using the test inventory encoding, with 30 allowed and no differences. NativePauseMenuClock counts acceptance as frame zero. Its exit brightness formula matches all 14924 rows for frames zero through 90 in 164 stored traces. Each shows 15 at 60, 14 and released mapped Start at 61, zero at 89 and 90, and forced blank $80 at 91. This separates the initial suspension from the subsequent two-visit fade steps and resource-dependent exit handoff.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Scheduler direct page at D zero | +$A0 | 1 | Current offset 0, $10, $20, $30, $40, $50 or $60. The variable service uses it without shifting. | `00:8178`, `00:813C`, `00:814B`, `00:8196` |
| Scheduler direct page at D zero | +$30 + X | 1 | Task status at a sixteen-byte stride. A suspension writes two. Entry or resume writes three. | `00:817A`, `00:810D`, `00:8113`, `00:8140`, `00:814F`, `00:815E` |
| Scheduler direct page at D zero | +$31 + X | 1 | Remaining count, copied from incoming A low through XBA. Predecrementing zero takes 256 ordinary visits before equality with zero recurs. | `00:8173`, `00:8174`, `00:817A`, `00:8117`, `00:8119` |
| Scheduler direct page at D zero | +$32 + X | 2 | Installed bank-zero entry word. Used on first entry only, independent of a saved near return. | `00:8148` |
| Scheduler direct page at D zero | +$34 + X | 2 | S after pushing X, Y and P. Restoring this pointer selects the suspended task's own stack. | `00:817C`, `00:817D`, `00:8153`, `00:8155` |
| Scheduler direct page at D zero | +$36 + X | 2 | Fresh task stack top, read high byte first before assembling the full word in A. | `00:8142`, `00:8145`, `00:8147` |
| Scheduler direct page at D zero | +$38 | 1 | Main task selection byte. During the input diversion the code writes offset two before re-entering the main task table. | `00:8894`, `00:8864`, `00:8866` |
| Scheduler direct page at D zero | +$39 | 4 | Subordinate task selectors cleared when the input diversion replaces the stack. | `00:8896`, `00:8898`, `00:889A`, `00:889C` |
| Scheduler direct page at D zero | +$AD | 1 | The one-count caller tests the high byte of the raw newly pressed word. Bit four is Start. A nonzero $1F63 low skips that word's refresh on this poll. | `00:887E`, `00:8880`, `00:8882`, `08:8606` |
| Pause menu direct page $1ED8 | +$01 | 1 | Lifecycle offset at $1ED9. Closing value four is stored after the accepted wait or immediately for ordinary close. | `00:C70A`, `00:C70B`, `00:C70D`, `00:C5D6`, `00:CB3C` |
| Pause menu direct page $1ED8 | +$02 | 1 | Current menu page or action. Four selects the stage exit approval test. | `00:C6E7`, `00:C6E9`, `00:C6EF`, `00:C710` |
| Pause menu direct page $1ED8 | +$27 | 1 | Stage exit request at $1EFF, incremented before the delay. The direct page is saved immediately afterward. | `00:C6F8`, `00:C700`, `00:CAD9`, `00:CB35` |
| Pause menu direct page $1ED8 | +$34 | 1 | Nonzero redirects input to the current page and suppresses the Start decision here. | `00:C6DC`, `00:C6DE` |
| Low WRAM | $09CE | 1 | Nonzero admits the ordinary scheduler pass. The alternate service at $8187 tests only bit seven. | `00:8103`, `00:8106`, `00:812E`, `00:8189`, `00:818C`, `08:8034` |
| Low WRAM | $09CB | 1 | Scheduler pass counter incremented after the pending gate opens. | `00:8108` |
| Low WRAM | $0A13 | 1 | High byte of the mapped pressed word. Bit four represents Start. | `00:C6E0`, `00:C6E3` |
| Low WRAM | $1FAE | 1 | Stage ID. Only one through eight admit the weapon test. | `00:CEF4`, `00:CEF7`, `00:CEFB` |
| Low WRAM | $1FAF | 1 | Stage five has an additional exception for variant four. | `00:CF01`, `00:CF06` |
| Low WRAM | $1FBC + X | 1 | Ownership byte selected by an even table offset. Bit six is required. | `00:CF0C`, `00:CF0F` |
| Ordinary data bank $06 | $BCBB | 8 | Stages one through eight use byte offsets $02, $0C, $0A, $00, $04, $06, $0E and $08 from $1FBC, addressed as $BCBA + stage. | `00:CF08`, `00:CF0B`, `00:CF0C` |
| Ordinary data bank $06 | $8067 | 2 | First task's startup stack top $013F, first of seven words separated in value by $40. | `00:888C`, `00:888F` |
| Low WRAM | $1F37 | 1 | Restore outcome formed from the menu request and bit seven. | `00:CB35`, `00:CB37`, `00:CB39` |
| Low WRAM | $0A5F | 1 | Independent 126-iteration countdown in the bank-seven loop. | `07:8162`, `07:8169`, `07:816C` |
| Low WRAM | $00B4 | 1 | Brightness level. Decrement to zero for the exit path, then write $80 to blank. | `00:8638`, `00:864B`, `00:865A`, `00:8664` |
| Task stack after both direct calls | S + 1 | 1 | Saved flags. Byte X and Y at these call sites make the next two bytes Y then X. | `00:816E`, `00:816F`, `00:8170`, `00:8156`, `00:8157`, `00:8158` |
| Task stack after both direct calls | S + 4 | 2 | Near return word $C709 or $887D. RTS increments it. For the exit call, the saved menu direct page is still at S + 6 relative to this suspended stack. | `00:C700`, `00:C707`, `00:887B`, `00:817D`, `00:8159`, `00:C70A` |
| Low WRAM | $1F63 | 1 | A nonzero low byte leaves the first raw input sample and edge unchanged. | `08:85E7`, `08:85EA`, `08:85ED`, `08:8608` |
| Low WRAM | $00A8 | 2 | First accepted sample. The previous sample moves to $AA before edge extraction. | `08:85EF`, `08:85F1`, `08:85FF`, `08:8602`, `08:8604` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:886E` | `BB 88` | `00` | `00:88BB` | `00:8866` | Offset zero of the task table. |
| `00:8870` | `14 8E` | `00` | `00:8E14` | `00:8866` | Offset two selected when the post-wait input check interrupts the sequence. |
| `00:8872` | `74 88` | `00` | `00:8874` | `00:8866` | Offset four selects the bank-seven sequence. |
| `00:C5E0` | `E6 C5` | `00` | `00:C5E6` | `00:C5D8` | Opening phase at offset zero. |
| `00:C5E2` | `D6 C6` | `00` | `00:C6D6` | `00:C5D8` | Offset two handles active input including Start. |
| `00:C5E4` | `D1 CA` | `00` | `00:CAD1` | `00:C5D8` | Offset four starts closing after the request. |
| `08:803B` | `DC 25` | `7E` | `7E:25DC` | `08:803A` | Short operand in the ROM copy, interpreted in WRAM bank $7E. |
| `00:8184` | `6E 81` | `00` | `00:816E` | `00:8183` | Near call inside the long-call wrapper. |
| `00:812C` | `FB 80` | `00` | `00:80FB` | `00:812B` | End-of-scan jump back to the scheduler wait. |
| `00:813A` | `FB 80` | `00` | `00:80FB` | `00:8139` | Last-slot idle jump to scheduler stack reset. |
| `00:81A1` | `FB 80` | `00` | `00:80FB` | `00:81A0` | Conditional service re-enters the scheduler at its initial stack reset. |
| `00:C708` | `6E 81` | `00` | `00:816E` | `00:C707` | Bank-zero near call. A = $3C requests sixty visits and the next instruction is PLD. |
| `00:C6F4` | `F4 CE` | `00` | `00:CEF4` | `00:C6F3` | Local permission check used only by the equipment exit selector. |
| `00:887C` | `6E 81` | `00` | `00:816E` | `00:887B` | Bank-zero near call with count one and a direct-page input check on return. |
| `00:8885` | `CF 88` | `00` | `00:88CF` | `00:8884` | Prepare the interruption path. |
| `00:8888` | `A6 88` | `00` | `00:88A6` | `00:8887` | Restore interrupt control before switching stacks. |
| `00:889F` | `64 88` | `00` | `00:8864` | `00:889E` | Direct jump after restoring the first stack and selector. |
| `00:886A` | `62 81` | `00` | `00:8162` | `00:8869` | Fixed one-count wait after a task branch. |
| `00:8875` | `00 80 07` | encoded | `07:8000` | `00:8874` | Long entry to the bank-seven sequence. |
| `00:C6DA` | `2B C7` | `00` | `00:C72B` | `00:C6D9` | Page change check before Start. |
| `00:C6FD` | `2B 80 01` | encoded | `01:802B` | `00:C6FC` | Feedback occurs before the accepted delay. |
| `00:CF17` | `2B 80 01` | encoded | `01:802B` | `00:CF16` | Feedback occurs on the denied route, without the delay. |
| `00:863C` | `6E 81` | `00` | `00:816E` | `00:863B` | Variable wait with X as the source count. |
| `00:865E` | `6E 81` | `00` | `00:816E` | `00:865D` | The loop reuses X and Y after each suspension. |
| `00:8667` | `62 81` | `00` | `00:8162` | `00:8666` | Final one-count tail transfer. |
| `00:CCCE` | `62 81` | `00` | `00:8162` | `00:CCCD` | One-count worker poll. |
| `00:CCDD` | `6E 81` | `00` | `00:816E` | `00:CCDC` | Separate sixteen-count suspension. |
| `00:CAE3` | `41 86` | `00` | `00:8641` | `00:CAE2` | Use the default exit fade. |
| `00:CAF2` | `47 86` | `00` | `00:8647` | `00:CAF1` | Enter after the default parameter loads. |
| `00:C6D7` | `6E CD` | `00` | `00:CD6E` | `00:C6D6` | Run the local pause update. |
| `07:8150` | `79 88 00` | encoded | `00:8879` | `07:814F` | Wait and sample raw Start while polling completion. |
| `07:8166` | `79 88 00` | encoded | `00:8879` | `07:8165` | Repeat the same long call in the countdown loop. |
| `07:8112` | `79 88 00` | encoded | `00:8879` | `07:8111` | Poll the other task after each wait. |
| `05:F814` | `83 81 00` | encoded | `00:8183` | `05:F813` | Enter the long-call wrapper with countdown one. |
| `00:88D2` | `79 85` | `00` | `00:8579` | `00:88D1` | Prepare the input diversion request. |
| `00:88B6` | `6B DA 04` | encoded | `04:DA6B` | `00:88B5` | Call the transition helper before disabling interrupts. |
| `00:CCD8` | `7A B4` | `00` | `00:B47A` | `00:CCD7` | Issue the restore selector before the sixteen-count wait. |
| `00:CAD6` | `6D 85 00` | encoded | `00:856D` | `00:CAD5` | Run the closing preparation service before reading the request. |
| `07:8154` | `4F DD 00` | encoded | `00:DD4F` | `07:8153` | First follow-up call after a normal return. |
| `07:8158` | `55 DD 00` | encoded | `00:DD55` | `07:8157` | Second follow-up before testing completion. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:816E

Suspend the current task for the count in the incoming low accumulator byte.

```asm
; Source    M   X   Instruction       Interpretation
00:816E   8   8   PHX               ; Push X using the caller's index width. The two supplied sites use byte indexes.
00:816F   8   8   PHY               ; Push Y with the same width.
00:8170   8   8   PHP               ; Save P before changing either register width. No accumulator save is made.
00:8171   8   8   SEP #$30          ; Force byte A and byte indexes after saving X, Y and P.
00:8173   8   8   XBA               ; Swap the incoming low byte into the high accumulator byte. The prior hidden byte moves low.
00:8174   8   8   LDA #$02          ; Replace the low byte with task status two. This discards the previous hidden byte.
00:8176   8   8   REP #$20          ; Widen A to expose (count << 8) | 2. Fall through to the common task-save tail.
```

### 00:8178

Save the state and stack of the yielding task, then continue the scheduler scan.

```asm
; Source    M   X   Instruction       Interpretation
00:8178  16   8   LDX $A0           ; Read the current descriptor offset at D + $A0 in byte X.
00:817A  16   8   STA $30,X         ; Write status and countdown together to D + $30,X. The low byte is two and the following byte holds the requested count.
00:817C  16   8   TSC               ; Transfer S to A after the X, Y and P pushes.
00:817D  16   8   STA $34,X         ; Record that post-push stack pointer at D + $34,X.
00:817F  16   8   SEP #$30          ; Return to byte registers for scanning.
00:8181   8   8   BRA $00:811B      ; Advance beyond the caller's descriptor. The next linear address $8183 is a separate entry.
```

### 00:8162

The adjacent fixed-delay entry skips the accumulator packing instructions.

```asm
; Source    M   X   Instruction       Interpretation
00:8162   8   8   PHX               ; Save X, Y and P in the same order as the variable entry.
00:8163   8   8   PHY
00:8164   8   8   PHP
00:8165   8   8   REP #$20          ; Use a word for the combined wait state.
00:8167  16   8   SEP #$10          ; Set byte indexes for descriptor lookup.
00:8169  16   8   LDA #$0102        ; Install status two with countdown one, independent of incoming A.
00:816C  16   8   BRA $00:8178      ; Jump to the shared save tail at $8178.
```

### 00:8183

A long-call wrapper provides the same variable delay through a near call in bank zero.

```asm
; Source    M   X   Instruction       Interpretation
00:8183   8   8   JSR $816E         ; The extra JSR supplies its own near return address to the suspended task.
00:8186   8   8   RTL               ; After scheduler RTS resumes here, RTL returns across banks.
```

### 00:80FB

Ordinary descriptors in status two consume one count per admitted scan that reaches them.

```asm
; Source    M   X   Instruction       Interpretation
00:80FB   8   8   REP #$10          ; Widen X before selecting the scheduler stack.
00:80FD   8  16   LDX #$02FF        ; Load the scheduler's independent stack top.
00:8100   8  16   TXS               ; Install it after the previous task saved its own S.
00:8101   8  16   SEP #$30          ; Use byte registers for scanning.
00:8103   8   8   LDA $09CE         ; Read the pending pass gate.
00:8106   8   8   BEQ $00:8103      ; While zero, the ordinary countdown is untouched.
00:8108   8   8   INC $09CB         ; Increment the scheduler pass counter.
00:810B   8   8   LDX #$00          ; Start at descriptor offset zero.
00:810D   8   8   LDA $30,X         ; Read the task status.
00:810F   8   8   CMP #$01
00:8111   8   8   BEQ $00:813C      ; One is the fresh-start path.
00:8113   8   8   CMP #$02          ; Compare with waiting status two.
00:8115   8   8   BNE $00:811B      ; Other statuses advance without consuming a count.
00:8117   8   8   DEC $31,X         ; Predecrement the byte at +$31,X. A zero input wraps to $FF on the first visit.
00:8119   8   8   BEQ $00:814B      ; Resume on the visit that produces zero. There is no additional wakeup visit.
```

### 00:811B

Every ordinary yield moves to the next sixteen-byte descriptor.

```asm
; Source    M   X   Instruction       Interpretation
00:811B   8   8   TXA               ; Start from the yielding task's X offset.
00:811C   8   8   CLC               ; Discard the incoming carry before stepping.
00:811D   8   8   ADC #$10          ; Advance $10 bytes.
00:811F   8   8   TAX
00:8120   8   8   CPX #$60          ; Compare with the special final slot at $60.
00:8122   8   8   BEQ $00:812E      ; That slot uses a different state rule.
00:8124   8   8   CPX #$70          ; Check the exclusive end at $70.
00:8126   8   8   BNE $00:810D      ; Otherwise examine the next descriptor.
00:8128   8   8   STZ $09CE         ; Acknowledge the gate at the end of the scan.
00:812B   8   8   JMP $80FB         ; Return to the scheduler stack and pending check.
```

### 00:812E

The last descriptor bypasses the normal decrement rule.

```asm
; Source    M   X   Instruction       Interpretation
00:812E   8   8   STZ $09CE         ; Acknowledge the pending pass before handling the final slot.
00:8131   8   8   LDA $30,X         ; Read status at offset $60.
00:8133   8   8   CMP #$01          ; Compare with one.
00:8135   8   8   BEQ $00:813C      ; Equality starts a fresh task.
00:8137   8   8   BCS $00:814B      ; After excluding equality, carry set means status above one. Resume without decrementing the delay byte.
00:8139   8   8   JMP $80FB         ; Inactive status returns to the wait.
```

### 00:814B

Resume the task when its wait condition is satisfied.

```asm
; Source    M   X   Instruction       Interpretation
00:814B   8   8   STX $A0           ; Publish the selected descriptor offset again.
00:814D   8   8   LDA #$03
00:814F   8   8   STA $30,X         ; Mark the task as running.
00:8151   8   8   REP #$30          ; Use word registers to read the saved stack pointer.
00:8153  16  16   LDA $34,X         ; A receives the word saved at suspension.
00:8155  16  16   TCS               ; Replace the scheduler stack with that task's stack.
00:8156  16  16   PLP               ; Restore saved P. Carry is restored, along with the incoming widths.
```

### 00:8157

Continuation for the byte-index callers.

```asm
; Source    M   X   Instruction       Interpretation
00:8157   8   8   PLY               ; Restore Y using the recovered width.
00:8158   8   8   PLX               ; Restore X. N and Z reflect the restored X after this pull.
00:8159   8   8   RTS               ; Pop the near return address. The two direct calls resume at $00:C70A and $00:887E.
```

### 00:813C

Status one starts a new task without using the saved return stack.

```asm
; Source    M   X   Instruction       Interpretation
00:813C   8   8   STX $A0           ; Publish the selected descriptor offset.
00:813E   8   8   LDA #$03
00:8140   8   8   STA $30,X         ; Mark the task active.
00:8142   8   8   LDA $37,X         ; Read the start stack's high byte.
00:8144   8   8   XBA               ; Move it into the hidden accumulator byte.
00:8145   8   8   LDA $36,X         ; Supply the low byte to complete the stack pointer.
00:8147   8   8   TCS               ; TCS uses the full accumulator even with M set.
00:8148   8   8   JMP ($0032,X)     ; Jump through the descriptor's entry word. Only the resume path restores the suspended continuation.
```

### 00:8187

A separate conditional service inspects the pending byte.

```asm
; Source    M   X   Instruction       Interpretation
00:8187   8   8   SEP #$20          ; Ensure byte A before the test.
00:8189   8   8   BIT $09CE         ; Memory BIT takes N from bit seven of $09CE.
00:818C   8   8   BMI $00:818F      ; A negative byte enters the one-count suspension path.
00:818E   8   8   RTS               ; Otherwise return immediately without altering the task descriptor.
```

### 00:818F

On a negative pending byte, this alternate entry goes directly to the scheduler wait.

```asm
; Source    M   X   Instruction       Interpretation
00:818F   8   8   PHX               ; Save X and Y at their current widths.
00:8190   8   8   PHY
00:8191   8   8   PHP               ; Save the status after the byte test.
00:8192   8   8   REP #$20          ; Use word A.
00:8194  16   8   SEP #$10          ; Use byte X to index the current descriptor.
00:8196  16   8   LDX $A0
00:8198  16   8   LDA #$0102        ; Select a fixed countdown of one.
00:819B  16   8   STA $30,X         ; Store status and countdown together.
00:819D  16   8   TSC
00:819E  16   8   STA $34,X         ; Save S after all three pushes.
00:81A0  16   8   JMP $80FB         ; Jump directly to the scheduler stack reset. The variable service instead continues from the following descriptor.
```

### 00:C6E0

Accept an equipment-menu exit before changing direct page and suspending the task.

```asm
; Source    M   X   Instruction       Interpretation
00:C6E0   8   8   LDA $0A13         ; Read the high byte of the mapped pressed word.
00:C6E3   8   8   BIT #$10          ; Test Start, bit $1000 of the full word.
00:C6E5   8   8   BEQ $00:C710      ; No Start continues with normal page processing.
00:C6E7   8   8   LDA $02
00:C6E9   8   8   CMP #$06          ; Compare the page offset with six.
00:C6EB   8   8   BPL $00:C710      ; BPL tests N from subtraction. For valid offsets six and above this goes to page dispatch.
00:C6ED   8   8   LDA $02
00:C6EF   8   8   CMP #$04          ; Only offset four selects stage exit.
00:C6F1   8   8   BNE $00:C70B      ; The other low-page offsets request ordinary close without a wait.
00:C6F3   8   8   JSR $CEF4         ; Test stage-specific exit permission.
00:C6F6   8   8   BEQ $00:C70F      ; A zero result returns without requesting this suspension.
00:C6F8   8   8   INC $27           ; Increment the exit request at menu +$27 before the wait.
00:C6FA   8   8   LDA #$1D
00:C6FC   8   8   JSL $01802B       ; Submit the accepted request's command before changing direct page.
00:C700   8   8   PHD               ; Keep the menu direct page on the current task stack.
00:C701   8   8   PEA $0000         ; Push a zero word.
00:C704   8   8   PLD               ; Install D zero so the scheduler reads the global task index and descriptor.
00:C705   8   8   LDA #$3C          ; Request $3C, decimal 60, admitted countdown visits.
00:C707   8   8   JSR $816E         ; The operand at $C708 is a near address in program bank zero. The packed wait word is $3C02.
00:C70A   8   8   PLD               ; After the scheduler resumes at this address, recover the menu direct page.
00:C70B   8   8   LDA #$04          ; Select closing lifecycle offset four. The ordinary close branch joins here directly.
00:C70D   8   8   STA $01           ; Store the new phase only now, after the delay on the accepted exit path.
00:C70F   8   8   RTS               ; Return to the pause lifecycle dispatcher.
```

### 00:8879

This caller waits one admitted visit before sampling a raw Start edge.

```asm
; Source    M   X   Instruction       Interpretation
00:8879   8   8   LDA #$01          ; Load a byte count of one.
00:887B   8   8   JSR $816E         ; The variable entry produces the same $0102 wait word as the fixed one-count service.
00:887E   8   8   LDA $AD           ; Resume by reading +$AD. No test consumes a scheduler accumulator result.
00:8880   8   8   BIT #$10          ; Test bit four.
00:8882   8   8   BEQ $00:88A1      ; A clear bit selects the uninterrupted return.
```

### 00:C6D6

Equipment-page input reaches the wait only after the native page transition check.

```asm
; Source    M   X   Instruction       Interpretation
00:C6D6   8   8   JSR $CD6E         ; Run the shared pause update.
00:C6D9   8   8   JSR $C72B         ; Handle page keys first.
00:C6DC   8   8   LDA $34           ; Read the current +$34 page flag after the update.
00:C6DE   8   8   BNE $00:C710      ; Nonzero bypasses the Start branch and therefore the wait.
```

### 00:C710

The bypass path runs the current page directly.

```asm
; Source    M   X   Instruction       Interpretation
00:C710   8   8   LDX $02           ; Select an existing even offset.
00:C712   8   8   JMP ($C715,X)     ; Jump in the current program bank through $C715. This path does not enter the wait here.
```

### 00:CEF4

Stage-specific permission requires an owned weapon and one variant exception.

```asm
; Source    M   X   Instruction       Interpretation
00:CEF4   8   8   LDX $1FAE         ; Load the stage ID in byte X.
00:CEF7   8   8   BEQ $00:CF14      ; Reject stage zero.
00:CEF9   8   8   CPX #$09          ; Compare with nine.
00:CEFB   8   8   BCS $00:CF14      ; Unsigned nine and above are denied.
00:CEFD   8   8   CPX #$05          ; Check for stage five.
00:CEFF   8   8   BNE $00:CF08      ; All other admitted stages skip the variant test.
00:CF01   8   8   LDA $1FAF         ; Read the variant byte.
00:CF04   8   8   CMP #$04
00:CF06   8   8   BEQ $00:CF14      ; Stage five with variant four cannot exit here.
00:CF08   8   8   LDA $BCBA,X       ; Read the already doubled weapon offset from $06:BCBA plus the stage ID.
00:CF0B   8   8   TAX               ; Use it directly as a byte index.
00:CF0C   8   8   LDA $1FBC,X       ; Read the selected weapon flags.
00:CF0F   8   8   AND #$40          ; Keep only ownership bit six.
00:CF11   8   8   BEQ $00:CF14      ; Zero requests denial feedback.
00:CF13   8   8   RTS               ; Return $40 with Z clear. The caller now sets the exit latch.
```

### 00:CF14

Denied exit explicitly returns zero after issuing feedback.

```asm
; Source    M   X   Instruction       Interpretation
00:CF14   8   8   LDA #$5A          ; Select the denial feedback command.
00:CF16   8   8   JSL $01802B       ; Issue the command without starting a task delay.
00:CF1A   8   8   LDA #$00          ; Force a zero result.
00:CF1C   8   8   RTS               ; Return with Z set. The caller's BEQ skips both the wait and the close-phase store.
```

### 00:8884

A set Start bit after the one-count delay makes the opening task abandon its current call chain.

```asm
; Source    M   X   Instruction       Interpretation
00:8884   8   8   JSR $88CF         ; Run the local transition helper.
00:8887   8   8   JSR $88A6         ; Restore interrupt setup before replacing the stack.
00:888A   8   8   REP #$10          ; Use word X for the complete stack address.
00:888C   8  16   LDX $8067         ; Load the first task's stack top from DBR:$8067.
00:888F   8  16   TXS               ; Set S directly, discarding the interrupted long caller's continuation.
00:8890   8  16   SEP #$10          ; Return to byte indexes.
00:8892   8   8   LDA #$02
00:8894   8   8   STA $38           ; Select task branch offset two.
00:8896   8   8   STZ $39           ; Begin clearing four subordinate bytes.
00:8898   8   8   STZ $3A
00:889A   8   8   STZ $3B
00:889C   8   8   STZ $3C           ; Finish clearing through $3C.
00:889E   8   8   JMP $8864         ; Jump directly to the main task dispatch.
```

### 00:88A1

The uninterrupted route returns to the long caller.

```asm
; Source    M   X   Instruction       Interpretation
00:88A1   8   8   RTL               ; Only the clear-bit path executes RTL here.
```

### 00:8864

The redirected opening task uses another word table and a separate fixed yield.

```asm
; Source    M   X   Instruction       Interpretation
00:8864   8   8   LDX $38           ; Read the selector byte that the interruption path just set to two.
00:8866   8   8   JSR ($886E,X)     ; Use offsets zero, two or four as byte offsets into same-bank words.
00:8869   8   8   JSR $8162         ; On return from the selected routine, wait exactly one admitted ordinary visit.
00:886C   8   8   BRA $00:8864      ; Return to the dispatcher, independent of the variable delay inside the interruption check.
```

### 00:8874

The task's offset-four branch enters bank seven.

```asm
; Source    M   X   Instruction       Interpretation
00:8874   8   8   JSL $078000       ; Call the separate bank-seven sequence through a long operand.
00:8878   8   8   RTS               ; Only an ordinary return resumes the main dispatcher here.
```

### 00:88A6

The transition helper updates the interrupt entry before the stack is replaced.

```asm
; Source    M   X   Instruction       Interpretation
00:88A6   8   8   REP #$20          ; Use word A for the vector address.
00:88A8  16   8   LDA #$23C0
00:88AB  16   8   STA $1FF8         ; Install the low word $23C0 at $1FF8. The separate bank byte is not changed here.
00:88AE  16   8   SEP #$20          ; Restore byte A.
00:88B0   8   8   LDA #$81
00:88B2   8   8   STA $00C3         ; Set the mask shadow at absolute $00C3.
00:88B5   8   8   JSL $04DA6B       ; Invoke the shared service.
00:88B9   8   8   SEI               ; Set the interrupt disable bit.
00:88BA   8   8   RTS               ; Return while the old stack is still in use.
```

### 00:88CF

The first diversion helper already selects offset two before the stack replacement.

```asm
; Source    M   X   Instruction       Interpretation
00:88CF   8   8   LDA #$F1          ; Supply the request byte.
00:88D1   8   8   JSR $8579         ; Run the local request helper.
00:88D4   8   8   LDA #$02
00:88D6   8   8   STA $38           ; Write selector two.
00:88D8   8   8   STZ $39           ; Clear four subordinate bytes.
00:88DA   8   8   STZ $3A
00:88DC   8   8   STZ $3B
00:88DE   8   8   STZ $3C
00:88E0   8   8   RTS               ; Return to the outer diversion sequence.
```

### 00:8625

A nearby loop demonstrates why the variable service preserves X and Y.

```asm
; Source    M   X   Instruction       Interpretation
00:8625   8   8   SEP #$30          ; Select byte registers.
00:8627   8   8   LDA $B4
00:8629   8   8   CMP #$0F          ; Test the target value.
00:862B   8   8   BEQ $00:8640      ; Stop if already there.
00:862D   8   8   TYA               ; Use Y for the increment.
00:862E   8   8   ADC $B4           ; ADC uses the preceding comparison carry, clear for the ordinary lower range.
00:8630   8   8   AND #$7F
00:8632   8   8   CMP #$0F
00:8634   8   8   BCC $00:8638      ; Keep the lower result.
00:8636   8   8   LDA #$0F          ; Otherwise cap it at fifteen.
00:8638   8   8   STA $B4           ; Store the new level before waiting.
00:863A   8   8   TXA               ; Copy the delay from X into A.
00:863B   8   8   JSR $816E         ; Wait the requested number of scheduler visits. X and Y remain available for the next iteration.
00:863E   8   8   BRA $00:8625      ; Restart from the persistent byte, ignoring A on resume.
```

### 00:8641

The complementary loop normally requests a delay of two per unit step.

```asm
; Source    M   X   Instruction       Interpretation
00:8641   8   8   SEP #$10          ; Select byte indexes.
00:8643   8   8   LDX #$02          ; Use X = two for the delay.
00:8645   8   8   LDY #$01          ; Use Y = one for the step.
00:8647   8   8   SEP #$30          ; The shared loop entry also accepts caller-supplied values.
00:8649   8   8   LDA $B4
00:864B   8   8   AND #$0F          ; Mask the low nibble for the end test.
00:864D   8   8   BEQ $00:8662      ; Leave the loop once zero.
00:864F   8   8   STY $00           ; Save the step.
00:8651   8   8   LDA $B4
00:8653   8   8   SEC
00:8654   8   8   SBC $00           ; Subtract that amount from the level byte.
00:8656   8   8   BPL $00:865A      ; Use the nonnegative result.
00:8658   8   8   LDA #$00          ; Clamp a negative result to zero.
00:865A   8   8   STA $B4
00:865C   8   8   TXA               ; Pass the preserved X as the delay count again.
00:865D   8   8   JSR $816E         ; Call the same variable service.
00:8660   8   8   BRA $00:8647      ; Return to the level test.
```

### 00:8662

After the variable waits finish, this loop ends with one fixed wait.

```asm
; Source    M   X   Instruction       Interpretation
00:8662   8   8   LDA #$80
00:8664   8   8   STA $B4           ; Write $80 to the shared level byte.
00:8666   8   8   JMP $8162         ; Tail-jump to the one-count service, skipping the A-driven entry.
```

### 00:CCCD

The menu restore path also uses the scheduler with an independent fixed argument.

```asm
; Source    M   X   Instruction       Interpretation
00:CCCD   8   8   JSR $8162         ; Suspend one count before checking the worker flag.
00:CCD0   8   8   LDA $0050
00:CCD3   8   8   BNE $00:CCCD      ; Repeat while the worker status is nonzero.
00:CCD5   8   8   LDY #$5A          ; Request selector $5A.
00:CCD7   8   8   JSR $B47A
00:CCDA   8   8   LDA #$10          ; Load $10 as the countdown.
00:CCDC   8   8   JSR $816E         ; Suspend for sixteen admitted visits. This wait is separate from the exit approval delay.
00:CCDF   8   8   LDY $1F60         ; Read the next selector after returning.
00:CCE2   8   8   BEQ $00:CCFC      ; Zero bypasses the optional branch.
```

### 00:C5CE

The pause dispatcher installs the menu direct page and selects a lifecycle routine.

```asm
; Source    M   X   Instruction       Interpretation
00:C5CE   8   8   PHP
00:C5CF   8   8   PHD
00:C5D0   8   8   SEP #$30          ; Select byte registers before indexed dispatch.
00:C5D2   8   8   PEA $1ED8
00:C5D5   8   8   PLD               ; Install D = $1ED8.
00:C5D6   8   8   LDX $01           ; Use the lifecycle offset as a byte displacement.
00:C5D8   8   8   JSR ($C5E0,X)     ; Use the three near words at $C5E0.
00:C5DB   8   8   PLD               ; Restore the original direct page after the selected routine returns.
00:C5DC   8   8   PLP               ; Restore the pre-dispatch widths and flags.
```

### 00:CAD1

The next closing dispatch chooses its fade from the latched request.

```asm
; Source    M   X   Instruction       Interpretation
00:CAD1   8   8   LDY #$FF
00:CAD3   8   8   LDA #$FE
00:CAD5   8   8   JSL $00856D
00:CAD9   8   8   LDA $27           ; Read the preserved menu request.
00:CADB   8   8   BEQ $00:CAE8      ; Zero takes the ordinary close path.
00:CADD   8   8   PHD               ; Save D on the task stack again.
00:CADE   8   8   PEA $0000
00:CAE1   8   8   PLD               ; Install D zero.
00:CAE2   8   8   JSR $8641         ; Use the two-count delay and step one.
00:CAE5   8   8   PLD               ; Recover the menu direct page.
00:CAE6   8   8   BRA $00:CAF5      ; Both routes rejoin at $CAF5.
```

### 00:CAE8

Ordinary close uses the same fade loop with explicit arguments.

```asm
; Source    M   X   Instruction       Interpretation
00:CAE8   8   8   PHD
00:CAE9   8   8   PEA $0000
00:CAEC   8   8   PLD               ; Install D zero.
00:CAED   8   8   LDX #$01          ; One visit per step.
00:CAEF   8   8   LDY #$02          ; Two intensity units per step.
00:CAF1   8   8   JSR $8647         ; Skip the default X and Y loads.
00:CAF4   8   8   PLD               ; Restore D.
```

### 00:CB35

During restore, publish the request to the outer state and clear the menu phases.

```asm
; Source    M   X   Instruction       Interpretation
00:CB35   8   8   LDA $27           ; Read the same request.
00:CB37   8   8   ORA #$80          ; Set the high bit.
00:CB39   8   8   STA $1F37         ; The outer state now receives $80 for ordinary close or $81 for a single increment from zero.
00:CB3C   8   8   STZ $01           ; Reset the menu lifecycle.
00:CB3E   8   8   STZ $02
00:CB40   8   8   STZ $03
```

### 07:8000

The bank-seven sequence initially establishes direct page zero.

```asm
; Source    M   X   Instruction       Interpretation
07:8000   8   8   LDA #$00
07:8002   8   8   XBA               ; Clear the hidden accumulator byte.
07:8003   8   8   LDA #$00
07:8005   8   8   TCD               ; Transfer the zero word to D.
```

### 07:814A

The opening sequence has separate completion and counted loops, each with an interruptible one-count wait.

```asm
; Source    M   X   Instruction       Interpretation
07:814A   8   8   LDA #$08
07:814C   8   8   STA $1F22
07:814F   8   8   JSL $008879       ; The long call is suspended inside $00:8879.
07:8153   8   8   JSL $00DD4F
07:8157   8   8   JSL $00DD55
07:815B   8   8   LDA $0D55         ; Test a completion byte after both intermediate calls.
07:815E   8   8   BEQ $07:814F      ; Zero requests another interruptible iteration.
07:8160   8   8   LDA #$7E          ; Initialize the second loop to 126.
07:8162   8   8   STA $0A5F
07:8165   8   8   JSL $008879       ; Wait once and test the Start edge before allowing each decrement.
07:8169   8   8   DEC $0A5F         ; Only the uninterrupted RTL reaches this decrement.
07:816C   8   8   BNE $07:8165      ; Repeat until zero. A single 126-count suspension would skip the intervening checks.
```

### 07:8111

Another bank-seven caller checks the second task's status after each uninterrupted wait.

```asm
; Source    M   X   Instruction       Interpretation
07:8111   8   8   JSL $008879       ; Long call to the one-count input check.
07:8115   8   8   LDA $0040         ; Read the task byte at offset $10.
07:8118   8   8   BNE $07:8111      ; Repeat while nonzero.
```

### 05:F811

A separate bank-five caller illustrates the long-call wrapper.

```asm
; Source    M   X   Instruction       Interpretation
05:F811   8   8   LDA #$01          ; Supply a byte count of one.
05:F813   8   8   JSL $008183       ; Call the wrapper that adds a near return.
05:F817   8   8   LDA $D6           ; Read the polling byte after RTS then RTL.
05:F819   8   8   BEQ $05:F80C      ; Zero continues the polling loop.
05:F81B   8   8   BPL $05:F835      ; A clear sign bit after excluding zero selects the forward exit.
```

### 00:8640

Return when the increasing level already equals fifteen.

```asm
; Source    M   X   Instruction       Interpretation
00:8640   8   8   RTS               ; RTS reaches the fade caller.
```

### 08:8032

Relocated NMI code at $7E:2032 sets the scan gate before polling input.

Executed from `7E:2032` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8032  7E:2032   8   8   LDA #$FF
08:8034  7E:2034   8   8   STA $09CE         ; Publish $FF at $09CE.
08:8037  7E:2037   8   8   STZ $09D0         ; Clear $09D0.
08:803A  7E:203A   8   8   JSR $25DC         ; JSR stays in bank $7E. Its operand points to the relocated poll at $7E:25DC.
```

### 08:85DC

The normal NMI sample at $7E:25DC derives the raw edge read by the one-count caller.

Executed from `7E:25DC` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:85DC  7E:25DC   8   8   LDA $4212
08:85DF  7E:25DF   8   8   LSR A
08:85E0  7E:25E0   8   8   BCS $08:85DC      ; Wait for automatic polling to finish.
08:85E2  7E:25E2   8   8   REP #$30          ; Use word samples and indexes.
08:85E4  7E:25E4  16  16   LDA $4218
08:85E7  7E:25E7  16  16   LDA $1F63
08:85EA  7E:25EA  16  16   AND #$00FF
08:85ED  7E:25ED  16  16   BNE $08:8608      ; Nonzero $1F63 low bypasses this update.
08:85EF  7E:25EF  16  16   LDA $A8
08:85F1  7E:25F1  16  16   STA $AA           ; Preserve the prior pad word.
08:85F3  7E:25F3  16  16   LDA $4218         ; Read the latest word.
08:85F6  7E:25F6  16  16   TAX
08:85F7  7E:25F7  16  16   AND #$000F
08:85FA  7E:25FA  16  16   BEQ $08:85FF      ; A zero low nibble preserves it.
08:85FC  7E:25FC  16  16   LDX #$0000        ; Otherwise substitute zero.
08:85FF  7E:25FF  16  16   STX $A8           ; Save the accepted current pad word.
08:8601  7E:2601  16  16   TXA
08:8602  7E:2602  16  16   EOR $AA           ; Find bits that changed.
08:8604  7E:2604  16  16   AND $A8           ; Keep newly pressed bits.
08:8606  7E:2606  16  16   STA $AC           ; Store $AC and $AD together. The high byte's bit four is Start.
```

### 08:8608

The alternate poll route joins pad two sampling here, leaving the first raw edge word untouched.

Executed from `7E:2608` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8608  7E:2608  16  16   LDA $AE           ; Read the second pad's prior value.
08:860A  7E:260A  16  16   STA $B0
08:860C  7E:260C  16  16   LDA $421A
08:860F  7E:260F  16  16   TAX
08:8610  7E:2610  16  16   AND #$000F
08:8613  7E:2613  16  16   BEQ $08:8618      ; Preserve the sample if its low nibble is zero.
08:8615  7E:2615  16  16   LDX #$0000        ; Replace invalid data with zero.
08:8618  7E:2618  16  16   STX $AE           ; Store the accepted sample.
08:861A  7E:261A  16  16   TXA
08:861B  7E:261B  16  16   EOR $B0
08:861D  7E:261D  16  16   AND $AE
08:861F  7E:261F  16  16   STA $B2           ; Publish the second edge word.
08:8621  7E:2621  16  16   RTS               ; The poll returns with both register widths at sixteen bits.
```

### 00:815A

A separate scheduler entry removes a task from the scan.

```asm
; Source    M   X   Instruction       Interpretation
00:815A   8   8   SEP #$30          ; Select byte registers.
00:815C   8   8   LDX $A0           ; Fetch the current offset.
00:815E   8   8   STZ $30,X         ; Clear status, without saving a new delay or S.
00:8160   8   8   BRA $00:811B      ; Move past the current descriptor.
```

## Sources

- `docs/parity/native-code/x3/x3-pause-open.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-interrupts.md`
- `XSharpShared/Engine/Menus/X3PauseMenuController.cs`
- `XSharp.Tests/X3PauseMenuTests.cs`
- `XSharp/Engine/NativePauseMenu.cs`
- `XSharpShared/Engine/Menus/NativeStageExitRules.cs`
- `EnemyExtractor/RomImage.cs`
- `XSharpShared/Engine/Menus/NativePauseMenuClock.cs`
- `XSharp.Tests/NativePauseMenuClockTests.cs`
- `docs/parity/pause-menus/x3-exit-eligibility.csv`
- `docs/parity/pause-menus/x3-exit-restore-frames.csv`
- `XSharp.Tests/NativeStageExitTests.cs`

## Open questions

- The comparisons use existing fixtures and static code. No live scheduling or replay was measured. A busy pass or the last slot can break a simple countdown-to-frame conversion.
- The input diversion covers the visible stack reset and selector change. The later routine at offset two and host equivalents of the opening flow remain outside this review.
- The clock models scene timings, with default X3 ExitReadyAt 202 subject to resource overrides. The variable delay alone cannot determine the final transition time.
