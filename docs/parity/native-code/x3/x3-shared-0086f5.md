# X3 — Transition reset of object positions and one-count task yield

X3 USA SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. All seven assigned sites resolve in program bank $00. Five are near calls and two are near tail jumps. With D zero, ordinary DBR $06 and byte registers, $00:86F5 stages a narrow object reset, sets the three low request bits at $A3 and suspends the current scheduler task with countdown one. It writes $E0 to the 128 Y positions and clears 32 companion bytes. The other 384 bytes of the $0220-byte object area are untouched by this routine. It clears +$E4 and +$E6 separately. No stage, checkpoint or reserve-life value is returned. The work-area clear, progression stores, optional snapshot and interrupt transfers are distinct operations. At $00:9B0F and $00:9F79 a second explicit yield must resume before the checkpoint scratch writes occur.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Shared direct page | +$A3 | 1 | Three independent low request bits are set together by $86F5. The previous bits are preserved by TSB. NMI shifts this byte six times, low bit first. This is the global request mask with D zero. An actor-local +$A3 at another D is a different address. | `00:86FA`, `00:8722`, `00:8727`, `00:872C`, `08:819D`, `08:81BF`, `08:81D1`, `08:81E3`, `08:81F5`, `08:820A`, `08:821F` |
| Shared direct page | +$E4 | 1 | Single byte reset after the two indexed loops. No word clear extends into +$E5. | `00:871B`, `03:8DBA`, `03:8DC6`, `03:8E42` |
| Shared direct page | +$E6 | 1 | Second independent zeroed byte. The intervening byte is untouched. | `00:871D`, `03:8DCF`, `03:8DD1` |
| Shared direct page | +$A0 | 1 | Current task descriptor offset, in multiples of $10. The yield uses it to save the stack pointer. | `00:8178`, `00:814B` |
| Shared direct page | +$30 + X | 1 | Task status. The suspension writes two. Resuming writes three. | `00:817A`, `00:810D`, `00:8113`, `00:8131`, `00:814F` |
| Shared direct page | +$31 + X | 1 | Countdown initialized to one as the high byte of $0102. Normal slots decrement it. Offset $60 is the special case. | `00:8169`, `00:817A`, `00:8117`, `00:8137` |
| Shared direct page | +$34 + X | 2 | Saved stack pointer after PHX, PHY and PHP. The suspended accumulator is not part of these pushes. | `00:817C`, `00:817D`, `00:8153`, `00:8155` |
| Low WRAM | $09CE | 1 | Gate for an admitted scheduler pass. Cleared when reaching the last slot or completing the scan. | `00:8103`, `00:8128`, `00:812E`, `08:8027`, `08:8034` |
| Low WRAM | $09CB | 1 | Pass counter incremented when the pending gate is nonzero. | `00:8108` |
| Low WRAM | $1FB4 | 1 | Reserve lives. The caller writes two after the nested post-yield service. | `00:A1BF` |
| Low WRAM | $1FB6 | 1 | Checkpoint byte read by the fortress-entry continuation. Outside the work-area clear. | `00:9B2E`, `00:8851` |
| Low WRAM | $1FD3 | 1 | Progress gate reloaded after the stage-selection reset. | `00:9A1C`, `00:9A1F` |
| Long WRAM addresses | $7F8400 | 1 | Cleared separately by both checkpoint callers after their second suspension. | `00:9B17`, `00:9F81` |
| Long WRAM addresses | $7F8406 | 2 | Receives the word from $09D6 in both checkpoint continuations. | `00:9B20`, `00:9F8A` |
| Ordinary task DBR $06 | $6001 + 4*i | 1 | The Y byte of each four-byte OAM record for i from zero through 127. Stores use two 64-record groups at $6001 and $6101 with the same byte X. | `00:8707`, `00:870A`, `00:8711` |
| Ordinary task DBR $06 | $6200 | 32 | Companion OAM bits, one byte per four records. All 32 bytes are cleared in descending order. | `00:8713`, `00:8715`, `00:8719` |
| Low WRAM | $1F6A | 2 | NMI reads a word for source selection. Zero uses $00:6000 and nonzero uses the distinct $7F:C040 snapshot. | `08:8061`, `08:8064`, `08:8066`, `08:8069` |
| Low WRAM | $09D0 | 1 | Additional ordinary transfer guard combined with the scheduler pending byte. | `08:8303`, `08:8306`, `08:8309`, `08:802A`, `08:8037` |
| Low WRAM | $09D5 | 1 | Nonzero forces the alternate NMI path regardless of the ordinary selector at $09D1. | `08:82E2`, `08:82E5`, `08:82EC` |
| Low WRAM | $1F6A | 1 | Independent producer condition, using only the low byte of the selector word. | `03:8DF5`, `03:8DF8`, `03:8E06` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `08:82F2` | `F8 22` | `7E` | `7E:22F8` | `08:82EF` | Offset zero, copied entry at $7E:22F2. |
| `08:82F4` | `32 23` | `7E` | `7E:2332` | `08:82EF` | Offset two branches to the same pending-work check. |
| `08:82F6` | `3F 23` | `7E` | `7E:233F` | `08:82EF` | Offset four selects the alternate route. |
| `08:830C` | `43 20` | `7E` | `7E:2043` | `08:830B` | Guarded object transfer. The near call executes from $7E:230B. |
| `08:830F` | `9D 21` | `7E` | `7E:219D` | `08:830E` | Guarded request-mask consumer. |
| `08:8340` | `43 20` | `7E` | `7E:2043` | `08:833F` | Alternate object transfer. |
| `08:8343` | `9D 21` | `7E` | `7E:219D` | `08:8342` | Alternate request-mask consumer. |
| `08:81A2` | `36 22` | `7E` | `7E:2236` | `08:81A1` | Zero-mask exit in the copied bank. |
| `08:8025` | `E0 22` | `7E` | `7E:22E0` | `08:8024` | Display dispatcher in the relocated program bank. |
| `08:8030` | `09 24` | `7E` | `7E:2409` | `08:802F` | Optional follow-up service with both guards clear. |
| `00:86F6` | `03 87` | `00` | `00:8703` | `00:86F5` | Local near call to the register-width-sensitive reset. |
| `00:86FD` | `62 81` | `00` | `00:8162` | `00:86FC` | Shared transition tail in the current program bank. |
| `00:8700` | `03 87` | `00` | `00:8703` | `00:86FF` | Reset-only long-call wrapper uses the same local helper. |
| `00:890C` | `F5 86` | `00` | `00:86F5` | `00:890B` | Intro tail transfer to the common reset. |
| `00:9A1A` | `F5 86` | `00` | `00:86F5` | `00:9A19` | Stage-selection setup near call. |
| `00:9AA4` | `F5 86` | `00` | `00:86F5` | `00:9AA3` | Stage admission near call. |
| `00:9B10` | `F5 86` | `00` | `00:86F5` | `00:9B0F` | Fortress checkpoint initialization near call. |
| `00:9D54` | `F5 86` | `00` | `00:86F5` | `00:9D53` | Life-cycle tail transfer. |
| `00:9F7A` | `F5 86` | `00` | `00:86F5` | `00:9F79` | Restoration near call. |
| `00:A1B8` | `F5 86` | `00` | `00:86F5` | `00:A1B7` | Life restoration preparation near call. |
| `00:9B13` | `62 81` | `00` | `00:8162` | `00:9B12` | Second consecutive yield before checkpoint scratch writes. |
| `00:9F7D` | `62 81` | `00` | `00:8162` | `00:9F7C` | Second consecutive yield before restoration scratch writes. |
| `00:9AA9` | `5B 80 01` | encoded | `01:805B` | `00:9AA8` | Cross-bank follow-up request with Y = $12. |
| `00:9AAD` | `62 81` | `00` | `00:8162` | `00:9AAC` | Separate post-request scheduler yield. |
| `00:A1BB` | `EE EE` | `00` | `00:EEEE` | `00:A1BA` | Nested life-cycle service after the reset returns. |
| `00:8906` | `41 88` | `00` | `00:8841` | `00:8905` | Work-area clear, distinct from the much narrower transition reset. |
| `00:8909` | `24 88` | `00` | `00:8824` | `00:8908` | Channel preparation before the tail call. |
| `00:E9B5` | `F5 86` | `00` | `00:86F5` | `00:E9B4` | Near call with explicit D zero and both byte widths. |
| `00:8C4A` | `F5 86` | `00` | `00:86F5` | `00:8C49` | Additional checkpoint-side double yield. |
| `00:8C4D` | `62 81` | `00` | `00:8162` | `00:8C4C` | Explicit second suspension. |
| `00:8E4C` | `F5 86` | `00` | `00:86F5` | `00:8E4B` | Call before clearing two progress bytes. |
| `00:99F7` | `F5 86` | `00` | `00:86F5` | `00:99F6` | Additional tail transfer. |
| `06:8076` | `00 20 7E` | encoded | `7E:2000` | `06:8075` | Long operand retained when the first vector stub is copied to low WRAM. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:86F5

Common transition entry uses byte A and byte indexes.

```asm
; Source    M   X   Instruction       Interpretation
00:86F5   8   8   JSR $8703         ; Call the local reset without changing the direct page or data bank.
00:86F8   8   8   LDA #$07          ; Select all three low bits.
00:86FA   8   8   TSB $A3           ; Set bits zero through two in direct-page +$A3, preserving the upper five bits. Z reflects the previous overlap.
00:86FC   8   8   JMP $8162         ; Tail-jump to $8162 in the same program bank. This instruction does not add another return address.
```

### 00:86FF

The adjacent long-return sequence would run the reset alone. Its entry is not used by the seven assigned sites.

```asm
; Source    M   X   Instruction       Interpretation
00:86FF   8   8   JSR $8703         ; Run the same byte reset.
00:8702   8   8   RTL               ; Return across banks without setting the three mask bits or tail-jumping.
```

### 00:8703

Set the second byte of each of 128 four-byte records to $E0, then zero the 32-byte companion area.

```asm
; Source    M   X   Instruction       Interpretation
00:8703   8   8   LDX #$00          ; Begin with byte X equal to zero. Word indexes would change both the immediate and loop bounds.
00:8705   8   8   LDA #$E0          ; Load the offscreen value $E0 once.
00:8707   8   8   STA $6001,X       ; Write offset one in the first 64 records.
00:870A   8   8   STA $6101,X       ; Use the same X in the second group of 64 records.
00:870D   8   8   DEX               ; Subtract four with consecutive byte decrements. The first iteration wraps from zero to $FC.
00:870E   8   8   DEX
00:870F   8   8   DEX
00:8710   8   8   DEX
00:8711   8   8   BNE $00:8707      ; After offsets $00, $FC, $F8 through $04, X returns to zero and the loop ends.
00:8713   8   8   LDX #$1F          ; Start the second loop at index 31.
00:8715   8   8   STZ $6200,X       ; Clear exactly one byte at the current index.
00:8718   8   8   DEX               ; Decrement past zero on the final iteration.
00:8719   8   8   BPL $00:8715      ; BPL repeats on a nonnegative byte. X exits at $FF.
00:871B   8   8   STZ $E4           ; Clear only the byte at direct-page +$E4.
00:871D   8   8   STZ $E6           ; Clear only the byte at direct-page +$E6.
00:871F   8   8   RTS               ; Return with A = $E0, X = $FF, N set, Z clear and incoming carry preserved.
```

### 00:8162

Suspend the current task. This entry has no immediate subroutine return.

```asm
; Source    M   X   Instruction       Interpretation
00:8162   8   8   PHX               ; Push X at the caller's width. The reset used byte indexes and left X at $FF.
00:8163   8   8   PHY               ; Save Y at its incoming width.
00:8164   8   8   PHP               ; Save the processor flags before forcing internal widths. The reset tail has preserved carry so far.
00:8165   8   8   REP #$20          ; Widen A.
00:8167  16   8   SEP #$10          ; Use byte indexes for the task offset.
00:8169  16   8   LDA #$0102        ; Set A to $0102. Its low byte is waiting status two and its high byte is countdown one.
00:816C  16   8   BRA $00:8178      ; Skip the alternate variable-count entry.
```

### 00:8178

Record the wait and saved stack pointer, then visit a different task.

```asm
; Source    M   X   Instruction       Interpretation
00:8178  16   8   LDX $A0           ; Read the current relative descriptor offset in byte X.
00:817A  16   8   STA $30,X         ; Write status and countdown together to direct page +$30,X.
00:817C  16   8   TSC               ; Read S after the X, Y and P pushes.
00:817D  16   8   STA $34,X         ; Save the stack pointer in the descriptor at +$34,X.
00:817F  16   8   SEP #$30          ; Narrow both registers before rejoining the scheduler.
00:8181   8   8   BRA $00:811B      ; Continue at the scan advance. The resumed task uses its own stack later.
```

### 00:8103

Ordinary scheduling waits for an admitted pass, then tests states at a sixteen-byte stride.

```asm
; Source    M   X   Instruction       Interpretation
00:8103   8   8   LDA $09CE         ; Read the pending pass gate after scheduler setup has selected byte widths.
00:8106   8   8   BEQ $00:8103      ; No countdown is consumed in the zero-gate wait.
00:8108   8   8   INC $09CB         ; Count one admitted pass.
00:810B   8   8   LDX #$00          ; Start with descriptor zero.
00:810D   8   8   LDA $30,X         ; Read status.
00:810F   8   8   CMP #$01
00:8111   8   8   BEQ $00:813C      ; State one starts a task through its installed entry.
00:8113   8   8   CMP #$02          ; State two denotes a countdown.
00:8115   8   8   BNE $00:811B      ; Other states advance without decrementing.
00:8117   8   8   DEC $31,X         ; Consume one count for a waiting ordinary task.
00:8119   8   8   BEQ $00:814B      ; One becomes zero and selects resume.
00:811B   8   8   TXA               ; The yield tail also rejoins here, advancing past the yielding descriptor.
00:811C   8   8   CLC
00:811D   8   8   ADC #$10          ; Advance by $10 bytes.
00:811F   8   8   TAX
00:8120   8   8   CPX #$60
00:8122   8   8   BEQ $00:812E      ; Offset $60 uses the special last-slot test.
00:8124   8   8   CPX #$70
00:8126   8   8   BNE $00:810D      ; Repeat below the end sentinel.
00:8128   8   8   STZ $09CE         ; Clear the pass gate at the end of the scan.
00:812B   8   8   JMP $80FB         ; Restore the scheduler stack before waiting again.
```

### 00:812E

The last descriptor is a separate case, so a one-count request is not a universal frame-duration guarantee.

```asm
; Source    M   X   Instruction       Interpretation
00:812E   8   8   STZ $09CE         ; Acknowledge the pass gate.
00:8131   8   8   LDA $30,X         ; Read status at offset $60.
00:8133   8   8   CMP #$01
00:8135   8   8   BEQ $00:813C      ; One starts this task.
00:8137   8   8   BCS $00:814B      ; After excluding equality, carry set admits a status above one without decrementing +$31.
00:8139   8   8   JMP $80FB         ; An absent worker rejoins the wait.
```

### 00:814B

Resume an existing task from its own stack.

```asm
; Source    M   X   Instruction       Interpretation
00:814B   8   8   STX $A0           ; Publish the selected descriptor offset.
00:814D   8   8   LDA #$03
00:814F   8   8   STA $30,X         ; Mark status three before restoring the suspended task.
00:8151   8   8   REP #$30          ; Widen A and indexes.
00:8153  16  16   LDA $34,X         ; Read the saved stack pointer. The suspended accumulator itself was not pushed.
00:8155  16  16   TCS               ; Restore S.
00:8156  16  16   PLP               ; Restore the saved flags, including widths and carry.
```

### 00:8157

Continuation for the byte-width reset callers.

```asm
; Source    M   X   Instruction       Interpretation
00:8157   8   8   PLY               ; Recover the saved byte Y.
00:8158   8   8   PLX               ; Recover X = $FF. This sets N and clears Z, replacing the saved TSB zero result.
00:8159   8   8   RTS               ; Return through the nearest outstanding near-call address. A tail jump to $86F5 does not supply a new one.
```

### 00:88F8

Intro preparation tail-jumps to the reset.

```asm
; Source    M   X   Instruction       Interpretation
00:88F8   8   8   LDX #$00
00:88FA   8   8   JSR $87D7         ; Run the first indexed setup.
00:88FD   8   8   LDX #$01
00:88FF   8   8   JSR $87D7         ; Run the second indexed setup.
00:8902   8   8   JSR $85C5         ; Reset display control state.
00:8905   8   8   JSR $8841         ; Clear the ordinary work range.
00:8908   8   8   JSR $8824         ; Disable the prepared channels before the common reset.
00:890B   8   8   JMP $86F5         ; Tail transfer. On resumption RTS uses the original caller's return address, without continuing at $890E.
```

### 00:9A0A

The stage-selection gate is examined only after a fresh setup resumes.

```asm
; Source    M   X   Instruction       Interpretation
00:9A0A   8   8   LDX $D2           ; Read the stage substate.
00:9A0C   8   8   BNE $00:9A3D      ; An existing substate bypasses this reset entirely.
00:9A0E   8   8   INC $D2           ; Mark setup entered before yielding.
00:9A10   8   8   JSR $85C5
00:9A13   8   8   JSR $8841         ; Clear the work range.
00:9A16   8   8   JSR $8824
00:9A19   8   8   JSR $86F5         ; Ordinary near call. The saved continuation is $00:9A1C.
00:9A1C   8   8   LDA $1FD3         ; Reload the progress gate rather than consuming a reset result in A.
00:9A1F   8   8   BNE $00:9A3D      ; Nonzero enters stage selection.
00:9A21   8   8   STZ $1FAE         ; Zero starts stage zero.
00:9A24   8   8   STZ $1FD1         ; Clear its associated progress byte.
00:9A27   8   8   LDA #$02
00:9A29   8   8   STA $D1           ; Set the next mode.
00:9A2B   8   8   STZ $D2           ; Reset the subordinate state bytes.
00:9A2D   8   8   STZ $D3
00:9A2F   8   8   STZ $D4
00:9A31   8   8   STZ $D5
```

### 00:9A90

Stage setup makes another request after the reset returns.

```asm
; Source    M   X   Instruction       Interpretation
00:9A90   8   8   LDX #$00
00:9A92   8   8   JSR $87D7         ; Run indexed setup with zero.
00:9A95   8   8   LDX #$01
00:9A97   8   8   JSR $87D7         ; Repeat with one.
00:9A9A   8   8   JSR $85C5
00:9A9D   8   8   JSR $8841         ; Clear ordinary work records.
00:9AA0   8   8   JSR $8824
00:9AA3   8   8   JSR $86F5         ; Invoke reset as a subroutine. Resume at $00:9AA6.
00:9AA6   8   8   LDY #$12          ; Select argument $12 in Y independently of the reset's A value.
00:9AA8   8   8   JSL $01805B       ; Submit the next request.
00:9AAC   8   8   JSR $8162         ; Yield again after the request.
00:9AAF   8   8   LDX #$01
00:9AB1   8   8   JSR $87D7
00:9AB4   8   8   LDY #$20
00:9AB6   8   8   JSR $B47A         ; Process selector $20.
00:9AB9   8   8   JSR $8162         ; Yield before reading the active stage.
00:9ABC   8   8   LDA $1FAE         ; Reload the stage byte.
00:9ABF   8   8   CMP #$0E          ; Test stage $0E.
```

### 00:9B00

The fortress-entry path has two consecutive suspension points before touching the checkpoint scratch record.

```asm
; Source    M   X   Instruction       Interpretation
00:9B00   8   8   LDX #$00
00:9B02   8   8   JSR $87D7
00:9B05   8   8   LDX #$01
00:9B07   8   8   JSR $87D7
00:9B0A   8   8   LDY #$20          ; Select $20.
00:9B0C   8   8   JSR $B47A         ; The selector worker can yield independently.
00:9B0F   8   8   JSR $86F5         ; Reset and yield once.
00:9B12   8   8   JSR $8162         ; When that resumes, immediately yield again without repeating the reset.
00:9B15   8   8   LDA #$00
00:9B17   8   8   STA $7F8400       ; Clear $7F:8400 only upon the second return.
00:9B1B   8   8   REP #$20          ; Use word A.
00:9B1D  16   8   LDA $09D6
00:9B20  16   8   STA $7F8406       ; Copy the word at $09D6 into $7F:8406.
00:9B24  16   8   SEP #$20          ; Restore byte A.
00:9B26   8   8   LDY #$2A
00:9B28   8   8   JSR $B47A         ; Process selector $2A.
00:9B2B   8   8   JSR $8162         ; Yield once more before consulting the checkpoint.
00:9B2E   8   8   LDA $1FB6         ; Read $1FB6 after the waits.
```

### 00:9D40

The life-cycle transition uses the second assigned tail jump.

```asm
; Source    M   X   Instruction       Interpretation
00:9D40   8   8   LDX #$00
00:9D42   8   8   JSR $87D7         ; Run setup with X zero.
00:9D45   8   8   LDX #$01
00:9D47   8   8   JSR $87D7         ; Repeat with X one.
00:9D4A   8   8   JSR $85C5
00:9D4D   8   8   JSR $8841         ; Clear the work range below the saved checkpoint state.
00:9D50   8   8   JSR $8824
00:9D53   8   8   JMP $86F5         ; Tail transfer to reset and yield. The next linear address $9D56 is a separate path, not a continuation.
```

### 00:9F6B

The checkpoint restoration path also waits twice before reloading saved data.

```asm
; Source    M   X   Instruction       Interpretation
00:9F6B   8   8   JSR $85C5
00:9F6E   8   8   JSR $8841         ; Prepare the work area.
00:9F71   8   8   JSR $8824
00:9F74   8   8   LDY #$20          ; Supply selector $20.
00:9F76   8   8   JSR $B47A
00:9F79   8   8   JSR $86F5         ; Reset and yield with return address leading to $9F7C.
00:9F7C   8   8   JSR $8162         ; Yield a second time with no intermediate reset.
00:9F7F   8   8   LDA #$00
00:9F81   8   8   STA $7F8400       ; Clear $7F:8400 when the second suspension ends.
00:9F85   8   8   REP #$20          ; Switch to word A for the scratch copy.
00:9F87  16   8   LDA $09D6
00:9F8A  16   8   STA $7F8406       ; Copy $09D6 to $7F:8406.
00:9F8E  16   8   SEP #$20          ; Narrow A again.
00:9F90   8   8   JSR $DD5E
00:9F93   8   8   JSR $A1D0
00:9F96   8   8   LDA $7FBE00       ; Read the saved player byte from $7F:BE00.
00:9F9A   8   8   STA $09FF         ; Restore it to $09FF.
```

### 00:A1A4

Life restoration takes place on the caller side after the reset has yielded.

```asm
; Source    M   X   Instruction       Interpretation
00:A1A4   8   8   LDX #$00
00:A1A6   8   8   JSR $87D7         ; Initialize index zero.
00:A1A9   8   8   LDX #$01
00:A1AB   8   8   JSR $87D7         ; Initialize index one.
00:A1AE   8   8   JSR $85C5
00:A1B1   8   8   JSR $8841         ; Clear the work range.
00:A1B4   8   8   JSR $8824
00:A1B7   8   8   JSR $86F5         ; Use a near call so this path has its own continuation.
00:A1BA   8   8   JSR $EEEE         ; Run the nested $EEEE service after resumption.
00:A1BD   8   8   LDA #$02          ; Load two explicitly.
00:A1BF   8   8   STA $1FB4         ; Restore reserve lives here, independently of $86F5.
00:A1C2   8   8   STZ $D1           ; Reset the three subordinate control bytes.
00:A1C4   8   8   STZ $D2
00:A1C6   8   8   STZ $D3
00:A1C8   8   8   RTS               ; Return to the surrounding state routine.
```

### 00:8824

The channel preparation preceding most assigned calls is a separate byte-clear sequence.

```asm
; Source    M   X   Instruction       Interpretation
00:8824   8   8   STZ $08D1         ; Clear the first of seven bytes spaced seven apart.
00:8827   8   8   STZ $08D8
00:882A   8   8   STZ $08DF
00:882D   8   8   STZ $08E6
00:8830   8   8   STZ $08ED
00:8833   8   8   STZ $08F4
00:8836   8   8   STZ $08FB         ; The last byte is $08FB.
00:8839   8   8   STZ $420C         ; Clear the channel enable register.
00:883C   8   8   RTS               ; Return in byte widths. No store to $A3 occurs in this sequence.
```

### 00:8841

Preceding work-area reset keeps the progress bytes outside its range.

```asm
; Source    M   X   Instruction       Interpretation
00:8841   8   8   PHB               ; Save the current data bank.
00:8842   8   8   PHP               ; Preserve the incoming widths.
00:8843   8   8   SEP #$30
00:8845   8   8   LDA #$00
00:8847   8   8   PHA
00:8848   8   8   PLB               ; Temporarily set DBR zero.
00:8849   8   8   REP #$30          ; Use word A and word indexes for the clear.
00:884B  16  16   LDX #$09D8        ; Begin at $09D8.
00:884E  16  16   LDY #$0ACF        ; Count $0ACF words.
00:8851  16  16   STZ $0000,X       ; Clear two bytes at a time, ending with $1F74 and $1F75 inclusive.
00:8854  16  16   INX
00:8855  16  16   INX
00:8856  16  16   DEY
00:8857  16  16   BNE $00:8851      ; Repeat until Y is zero. Reserve lives at $1FB4 and checkpoint $1FB6 are beyond the range.
00:8859  16  16   PLP               ; Restore the input widths.
```

### 00:885A

Restore the ordinary caller bank before subsequent setup and the transition reset.

```asm
; Source    M   X   Instruction       Interpretation
00:885A   8   8   PLB               ; Pull the saved DBR. Bank zero was only local to the clear.
00:885B   8   8   RTS               ; Return to the setup sequence.
```

### 00:B4FA

The selector-list terminal branch restores byte A before the checkpoint callers invoke the reset.

```asm
; Source    M   X   Instruction       Interpretation
00:B4FA  16   8   SEP #$20          ; Narrow A on the end marker.
00:B4FC   8   8   STX $A4           ; Save the resulting byte index.
00:B4FE   8   8   RTS               ; Return to the caller.
```

### 00:8720

Independent setter for mask bit zero.

```asm
; Source    M   X   Instruction       Interpretation
00:8720   8   8   LDA #$01          ; Select bit zero.
00:8722   8   8   TSB $A3           ; Set only that bit in the shared byte.
00:8724   8   8   RTS
```

### 00:8725

Independent setter for mask bit one.

```asm
; Source    M   X   Instruction       Interpretation
00:8725   8   8   LDA #$02          ; Select bit one.
00:8727   8   8   TSB $A3           ; Preserve the other seven bits.
00:8729   8   8   RTS
```

### 00:872A

Independent setter for mask bit two.

```asm
; Source    M   X   Instruction       Interpretation
00:872A   8   8   LDA #$04          ; Select bit two.
00:872C   8   8   TSB $A3           ; This entry performs no record reset.
00:872E   8   8   RTS
```

### 00:801A

Startup establishes which code executes in WRAM and the ordinary data bank for task code.

```asm
; Source    M   X   Instruction       Interpretation
00:801A   8   8   LDA #$08          ; Choose the source bank $08.
00:801C   8   8   PHA
00:801D   8   8   PLB               ; Install DBR $08.
00:801E   8   8   REP #$30          ; Use word A and indexes for the copy.
00:8020  16  16   LDA #$8623
00:8023  16  16   SEC
00:8024  16  16   SBC #$8000        ; Compute $8623 minus $8000.
00:8027  16  16   AND #$FFFE        ; Round down to the last even word start, $0622.
00:802A  16  16   TAX
00:802B  16  16   LDA $8000,X       ; Read the word from the ROM source at $08:8000 plus X.
00:802E  16  16   STA $7E2000,X     ; Copy it to $7E:2000 plus X. Source $08:819D therefore executes at $7E:219D.
00:8032  16  16   DEX
00:8033  16  16   DEX
00:8034  16  16   BPL $00:802B      ; Continue backwards in two-byte increments through offset zero.
00:8036  16  16   SEP #$30          ; Restore byte widths.
00:8038   8   8   LDA #$06          ; Select ordinary data bank six.
00:803A   8   8   PHA
00:803B   8   8   PLB               ; Install DBR $06. The code bank for the reset itself remains $00.
```

### 08:82E0

NMI mode dispatcher, copied to $7E:22E0. Its program-bank operands resolve in $7E.

Executed from `7E:22E0` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:82E0  7E:22E0   8   8   LDX #$04          ; Default to offset four.
08:82E2  7E:22E2   8   8   LDA $09D5         ; Read the alternate-path override.
08:82E5  7E:22E5   8   8   BNE $08:82EF      ; Nonzero keeps four, bypassing the normal selector.
08:82E7  7E:22E7   8   8   LDA $C3
08:82E9  7E:22E9   8   8   STA $4200
08:82EC  7E:22EC   8   8   LDX $09D1         ; Otherwise load the existing byte offset.
08:82EF  7E:22EF   8   8   JMP ($22F2,X)     ; Jump through the WRAM copy of the table at $7E:22F2.
```

### 08:82F8

Normal display path runs object transfer before the reset request consumer.

Executed from `7E:22F8` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:82F8  7E:22F8   8   8   STZ $09D2         ; Entry for selector zero.
08:82FB  7E:22FB   8   8   LDA #$60
08:82FD  7E:22FD   8   8   STA $4207
08:8300  7E:2300   8   8   STA $4209
08:8303  7E:2303   8   8   LDA $09CE         ; Selector two rejoins here. Test pending task work.
08:8306  7E:2306   8   8   ORA $09D0         ; Include the second transfer guard.
08:8309  7E:2309   8   8   BNE $08:832B      ; Either nonzero value bypasses both services on this path.
08:830B  7E:230B   8   8   JSR $2043         ; First call $7E:2043, the object-buffer upload path.
08:830E  7E:230E   8   8   JSR $219D         ; Then call $7E:219D to consume the independent mask at +$A3.
08:8311  7E:2311   8   8   JSR $2388         ; The additional guarded service follows these calls.
```

### 08:8332

Selector two enters the same guard.

Executed from `7E:2332` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8332  7E:2332   8   8   BRA $08:8303      ; Branch from runtime $7E:2332 to $7E:2303.
```

### 08:833F

The alternate NMI route bypasses the preceding transfer guard.

Executed from `7E:233F` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:833F  7E:233F   8   8   JSR $2043         ; Call the same object-buffer service.
08:8342  7E:2342   8   8   JSR $219D         ; Call the same request consumer next.
```

### 08:8043

The object-buffer consumer chooses between the live region and a separate snapshot.

Executed from `7E:2043` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8043  7E:2043   8   8   REP #$10          ; Use word X and Y with byte A.
08:8045  7E:2045   8  16   STZ $4300
08:8048  7E:2048   8  16   STZ $4304
08:804B  7E:204B   8  16   STZ $2102         ; Reset the two OAM address bytes.
08:804E  7E:204E   8  16   STZ $2103
08:8051  7E:2051   8  16   LDA #$04
08:8053  7E:2053   8  16   STA $4301         ; Choose the OAM data port.
08:8056  7E:2056   8  16   LDY #$0220        ; Use length $0220, covering $0200 low-table bytes and $20 companion bytes.
08:8059  7E:2059   8  16   STY $4305
08:805C  7E:205C   8  16   LDY #$6000        ; Default the source offset to $6000.
08:805F  7E:205F   8  16   LDA #$00          ; The default transfer source uses bank $00.
08:8061  7E:2061   8  16   LDX $1F6A         ; Read the selector as a word, including $1F6B.
08:8064  7E:2064   8  16   BEQ $08:806B      ; Exactly zero retains the default source.
08:8066  7E:2066   8  16   LDY #$C040        ; Otherwise switch to offset $C040.
08:8069  7E:2069   8  16   LDA #$7F          ; Select bank $7F for the snapshot.
08:806B  7E:206B   8  16   STY $4302         ; Install the chosen address.
08:806E  7E:206E   8  16   STA $4304         ; Install its bank.
08:8071  7E:2071   8  16   LDA #$01
08:8073  7E:2073   8  16   STA $420B         ; Request channel zero transfer. The reset itself never writes the snapshot.
```

### 08:819D

The separate fill consumer runs from $7E:219D in the copied interrupt code.

Executed from `7E:219D` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:819D  7E:219D   8   8   LDA $A3           ; Read the entire request byte at D zero.
08:819F  7E:219F   8   8   BNE $08:81A4      ; The reset guarantees nonzero immediately after TSB, unless another writer intervenes.
08:81A1  7E:21A1   8   8   JMP $2236         ; A zero mask skips the fill sequence.
```

### 08:81A4

Consume exactly six low request bits. Only the first three are forced by the shared reset.

Executed from `7E:21A4` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:81A4  7E:21A4   8   8   REP #$10          ; Use word indexes for transfer parameters.
08:81A6  7E:21A6   8  16   LDA #$80
08:81A8  7E:21A8   8  16   STA $2115
08:81AB  7E:21AB   8  16   LDY #$1000        ; Use $1000 bytes for each of the first three operations.
08:81AE  7E:21AE   8  16   LDX #$1809
08:81B1  7E:21B1   8  16   STX $4300
08:81B4  7E:21B4   8  16   LDX #$2622
08:81B7  7E:21B7   8  16   STX $4302
08:81BA  7E:21BA   8  16   LDA #$7E
08:81BC  7E:21BC   8  16   STA $4304
08:81BF  7E:21BF   8  16   LSR $A3           ; Shift the first request into carry.
08:81C1  7E:21C1   8  16   BCC $08:81D1      ; Skip if clear.
08:81C3  7E:21C3   8  16   LDX #$5000        ; Bit zero selects destination word $5000.
08:81C6  7E:21C6   8  16   STX $2116
08:81C9  7E:21C9   8  16   STY $4305
08:81CC  7E:21CC   8  16   LDA #$01
08:81CE  7E:21CE   8  16   STA $420B         ; Submit the first operation.
08:81D1  7E:21D1   8  16   LSR $A3           ; Extract the original bit one.
08:81D3  7E:21D3   8  16   BCC $08:81E3
08:81D5  7E:21D5   8  16   LDX #$5800        ; Bit one selects destination word $5800.
08:81D8  7E:21D8   8  16   STX $2116
08:81DB  7E:21DB   8  16   STY $4305
08:81DE  7E:21DE   8  16   LDA #$01
08:81E0  7E:21E0   8  16   STA $420B         ; Submit the second operation.
08:81E3  7E:21E3   8  16   LSR $A3           ; Extract the original bit two.
08:81E5  7E:21E5   8  16   BCC $08:81F5
08:81E7  7E:21E7   8  16   LDX #$0800        ; Bit two selects destination word $0800.
08:81EA  7E:21EA   8  16   STX $2116
08:81ED  7E:21ED   8  16   STY $4305
08:81F0  7E:21F0   8  16   LDA #$01
08:81F2  7E:21F2   8  16   STA $420B         ; Submit the third operation.
08:81F5  7E:21F5   8  16   LSR $A3           ; The next three operations depend on the preexisting bits three through five.
08:81F7  7E:21F7   8  16   BCC $08:820A
08:81F9  7E:21F9   8  16   LDX #$6000
08:81FC  7E:21FC   8  16   STX $2116
08:81FF  7E:21FF   8  16   LDY #$0400
08:8202  7E:2202   8  16   STY $4305
08:8205  7E:2205   8  16   LDA #$01
08:8207  7E:2207   8  16   STA $420B
08:820A  7E:220A   8  16   LSR $A3           ; Extract original bit four.
08:820C  7E:220C   8  16   BCC $08:821F
08:820E  7E:220E   8  16   LDX #$5A60
08:8211  7E:2211   8  16   STX $2116
08:8214  7E:2214   8  16   LDY #$0300
08:8217  7E:2217   8  16   STY $4305
08:821A  7E:221A   8  16   LDA #$01
08:821C  7E:221C   8  16   STA $420B
08:821F  7E:221F   8  16   LSR $A3           ; Extract original bit five. Bits six and seven, if set, now occupy the low two positions.
08:8221  7E:2221   8  16   BCC $08:8234
08:8223  7E:2223   8  16   LDX #$5E60
08:8226  7E:2226   8  16   STX $2116
08:8229  7E:2229   8  16   LDY #$0300
08:822C  7E:222C   8  16   STY $4305
08:822F  7E:222F   8  16   LDA #$01
08:8231  7E:2231   8  16   STA $420B
08:8234  7E:2234   8  16   SEP #$30          ; Restore byte widths. No complete byte clear occurs within these six shifts.
```

### 00:E9AA

Another bank-zero call explicitly establishes the shared direct page and widths.

```asm
; Source    M   X   Instruction       Interpretation
00:E9AA   8   8   PHP               ; Save original flags.
00:E9AB   8   8   REP #$20
00:E9AD  16   8   PHD               ; Preserve the incoming direct page.
00:E9AE  16   8   LDA #$0000        ; Load a zero word.
00:E9B1  16   8   TCD               ; Install D = $0000 before the call.
00:E9B2  16   8   SEP #$30          ; Set M and X for byte operands.
00:E9B4   8   8   JSR $86F5         ; Run the reset with an explicit global direct page.
00:E9B7   8   8   JSR $8824         ; Channel preparation follows the reset on this path.
00:E9BA   8   8   LDA #$00
00:E9BC   8   8   STA $7EFFC8       ; A separate long-address clear follows.
```

### 00:8C41

Additional double suspension around the same checkpoint scratch storage.

```asm
; Source    M   X   Instruction       Interpretation
00:8C41   8   8   JSR $87D7
00:8C44   8   8   LDY #$20          ; Supply selector $20.
00:8C46   8   8   JSR $B47A
00:8C49   8   8   JSR $86F5         ; Reset the record bytes and suspend.
00:8C4C   8   8   JSR $8162         ; Immediately suspend again.
00:8C4F   8   8   LDA #$00
00:8C51   8   8   STA $7F8400       ; The caller clears $7F:8400.
00:8C55   8   8   REP #$20
00:8C57  16   8   LDA $7F8406       ; This continuation reads the word at $7F:8406 instead of storing to it.
```

### 00:8E3F

Another caller demonstrates why progress changes must be attributed to the continuation.

```asm
; Source    M   X   Instruction       Interpretation
00:8E3F   8   8   JSR $8590
00:8E42   8   8   JSR $85C5
00:8E45   8   8   JSR $8841         ; The work clear ends before $1F76.
00:8E48   8   8   JSR $8824
00:8E4B   8   8   JSR $86F5         ; Yield through the reset routine.
00:8E4E   8   8   STZ $1FD1         ; The caller subsequently clears $1FD1.
00:8E51   8   8   STZ $1FD7         ; It also clears $1FD7 here. Neither store belongs to $86F5.
```

### 00:99ED

An additional direct tail transfer.

```asm
; Source    M   X   Instruction       Interpretation
00:99ED   8   8   JSR $85C5         ; Start the three preceding setup calls.
00:99F0   8   8   JSR $8841
00:99F3   8   8   JSR $8824
00:99F6   8   8   JMP $86F5         ; Jump into the reset without stacking a local continuation.
```

### 03:8DBA

A separate producer shows why +$E4 and +$E6 must be treated as distinct byte stores.

```asm
; Source    M   X   Instruction       Interpretation
03:8DBA   8  16   LDA $E4           ; Read the low byte at +$E4.
03:8DBC   8  16   STA $6626         ; Forward that byte to $6626.
03:8DBF   8  16   LDA $E7
03:8DC1   8  16   STA $6625
03:8DC4   8  16   REP #$20          ; Switch to word A.
03:8DC6  16  16   LDA $E4           ; Read +$E4 and +$E5 together as a word.
03:8DC8  16  16   ASL A             ; Double twice to form a four-byte offset.
03:8DC9  16  16   ASL A
03:8DCA  16  16   STA $6627         ; Store the result at $6627. Zeroing only +$E4 is insufficient to prove a zero word here.
03:8DCD  16  16   SEP #$20          ; Restore byte A.
03:8DCF   8  16   LDA $E6           ; Read +$E6 independently.
03:8DD1   8  16   STA $6629         ; Forward that byte to $6629.
03:8DD4   8  16   STZ $6620
```

### 03:8DF5

The separate snapshot producer tests a byte even though the interrupt consumer tests a word.

```asm
; Source    M   X   Instruction       Interpretation
03:8DF5   8  16   LDA $1F6A         ; Read only the low selector byte.
03:8DF8   8  16   BEQ $03:8E0C      ; Skip the snapshot copy if this byte is zero.
03:8DFA   8  16   PHB               ; Save DBR before the block move.
03:8DFB   8  16   REP #$30
03:8DFD  16  16   LDX #$6000        ; Use source offset $6000.
03:8E00  16  16   LDY #$C040        ; Use destination offset $C040.
03:8E03  16  16   LDA #$021F        ; A block-move count of $021F transfers $0220 bytes.
03:8E06  16  16   MVN $00,$7F       ; Move from bank $00 to bank $7F. The shared reset does not itself enter this copy.
03:8E09  16  16   SEP #$30          ; Return to byte widths.
03:8E0B   8   8   PLB               ; Restore DBR after the move.
```

### 03:8E3C

On the no-copy, no-secondary-request route, enter with byte A and word indexes. REP normalizes both widths on every path.

```asm
; Source    M   X   Instruction       Interpretation
03:8E3C   8  16   REP #$30          ; Use word A.
03:8E3E  16  16   LDA $E4           ; Read the complete +$E4 word.
03:8E40  16  16   STA $E2           ; Copy it to +$E2.
03:8E42  16  16   STZ $E4           ; Clear +$E4 and +$E5 together.
03:8E44  16  16   STZ $E7           ; The next clear begins at +$E7, skipping +$E6.
03:8E46  16  16   STZ $E9
03:8E48  16  16   STZ $EB
03:8E4A  16  16   STZ $EC
03:8E4C  16  16   SEP #$30          ; Narrow both widths before the saved status is restored.
03:8E4E   8   8   PLP
```

### 00:803C

Boot copies the interrupt entry templates to low WRAM.

```asm
; Source    M   X   Instruction       Interpretation
00:803C   8   8   LDX #$0B          ; Start with the last of twelve bytes.
00:803E   8   8   LDA $8075,X       ; Read in DBR $06 at $8075 plus X.
00:8041   8   8   STA $1FF3,X       ; Install at $1FF3 plus X.
00:8044   8   8   DEX
00:8045   8   8   BPL $00:803E      ; Count down through offset zero.
```

### 06:8075

The first copied stub executes at $00:1FF3.

Executed from `00:1FF3` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
06:8075  00:1FF3   8   8   JML $7E2000       ; Jump across banks to the relocated NMI entry at $7E:2000.
```

### 08:8000

NMI source copied to $7E:2000. The pending gate is updated after display path selection.

Executed from `7E:2000` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8000  7E:2000   8   8   REP #$38          ; Force word widths and clear decimal mode independently of the interrupted task's widths.
08:8002  7E:2002  16  16   PHA
08:8003  7E:2003  16  16   PHX
08:8004  7E:2004  16  16   PHY
08:8005  7E:2005  16  16   PHD
08:8006  7E:2006  16  16   PHB
08:8007  7E:2007  16  16   LDA #$0000
08:800A  7E:200A  16  16   TCD               ; Set D to zero for global direct-page flags.
08:800B  7E:200B  16  16   SEP #$30          ; Use byte widths for the display logic.
08:800D  7E:200D   8   8   LDA #$06
08:800F  7E:200F   8   8   PHA
08:8010  7E:2010   8   8   PLB               ; Install DBR $06.
08:8011  7E:2011   8   8   STZ $1E18
08:8014  7E:2014   8   8   INC $09CF         ; Increment the interrupt counter, independently of the scheduler pass counter.
08:8017  7E:2017   8   8   LDA $4210
08:801A  7E:201A   8   8   LDA #$01
08:801C  7E:201C   8   8   STA $4200
08:801F  7E:201F   8   8   LDA #$80
08:8021  7E:2021   8   8   STA $2100
08:8024  7E:2024   8   8   JSR $22E0         ; Dispatch the display work before updating the task gate.
08:8027  7E:2027   8   8   LDA $09CE         ; Recheck the pending task byte.
08:802A  7E:202A   8   8   ORA $09D0         ; Include the additional guard.
08:802D  7E:202D   8   8   BNE $08:8032      ; Nonzero skips the optional service.
08:802F  7E:202F   8   8   JSR $2409
08:8032  7E:2032   8   8   LDA #$FF          ; Both paths select $FF.
08:8034  7E:2034   8   8   STA $09CE         ; Signal a pending scheduler pass even if the ordinary transfer path was skipped.
08:8037  7E:2037   8   8   STZ $09D0         ; Clear the additional guard.
```

## Sources

- `docs/parity/native-code/x3/x3-additional-checkpoints-00.md`
- `docs/parity/native-code/x3/x3-additional-checkpoints-12.md`
- `docs/parity/native-code/x3/x3-additional-checkpoints-14.md`
- `docs/parity/native-code/x3/x3-life-cycle.md`
- `docs/parity/native-code/x3/x3-stage-route.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-event-03.md`
- `docs/parity/native-code/x3/x3-interrupts.md`
- `docs/parity/native-code/x3/x3-service-7e2043.md`
- `docs/parity/native-code/x3/x3-service-7e219d.md`
- `EnemyExtractor/RomImage.cs`

## Open questions

- Byte A and byte X are entry requirements. There is no local normalization before the reset loop. The near-call path yields with X = $FF and restores it on return, preserving the caller's Y and carry. A is scratch. Restoring X also replaces the saved zero result from TSB, so that result cannot be used as the reset's return condition.
- The $00:8703 stores use the incoming DBR, normally $06 on the reviewed task path. The ordinary NMI transfer explicitly uses source bank $00 at the same low addresses. Both are reported as encoded. Physical cartridge mirroring is not tested here. The snapshot at $7F:C040 is not cleared by this routine, and the producer's byte test and consumer's word test differ when only $1F6B is nonzero.
- The three requests combine with existing bits in one byte. Without intervening writes the first admitted six-shift pass leaves the old high two bits in positions zero and one. No ordinary use of those high bits is asserted. The transfer guard can defer the consumer independently of the scheduler. One count cannot be equated with one completed display refresh.
- ROM $08:8000 through $08:8623 is copied to $7E:2000 through $7E:2623. The interrupt blocks are indexed by their ROM source, with short operands interpreted in bank $7E. The reset and caller sites are bank-zero code. Additional local call sites illustrate the calling convention without claiming an exhaustive call graph. Static analysis only, with no live transfer or frame-timing measurements.
