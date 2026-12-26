# X2 — Transition requests at $00:84EF and their caller arguments

X2 USA. A same-bank JSR to $00:84EF submits a two-byte request with fixed first byte $F6 and the low byte of Y as its argument. It forces eight-bit accumulator and indexes, publishes the producer cursor after both stores and returns by RTS. All ten assigned callers load Y immediately before entry. Six pass 2 and four pass 4. Four additional bank $00 sites bring the totals to seven of each. The extra sites are $91B6, $91FA, $EC56 and $EF20. No caller branches on the returned cursor or on carry as an acceptance signal. The absolute queue accesses require a data bank mapping low WRAM. They work with the nonzero direct page used by the route controllers. At W=$1E the writer stores at $09C0 and $09C1, leaves X=$20 and returns A=0 with Z set. This signals wrap only. The next request uses offset zero. The two back-to-back sites pair $F6,4 with $F1,0 without a wait in the calling code. The interrupt reader runs from the WRAM copy. Its ROM addresses in the listing translate by subtracting $6000 from the offset and switching to bank $7E. At $00:91FA a follow-up table uses the saved route index. Route 1 calls $00:EDCB, whose phase 8 later queues argument 4 at $00:EF20. The distinct table at $00:EF4B uses the same D=$1E58 but phase 6 queues argument 4 at $00:EFF6.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $09A2 | 32 | A 16-record ring. Each pair is a command byte followed by the argument from Y. Both writers and the interrupt reader use even byte offsets. | `00:83A6`, `00:850E`, `00:8512`, `08:83DB`, `08:83E1` |
| Low WRAM | $09D3 | 1 | Write offset W. For legal W, the new offset is (W + 2) AND $1E. The two stores use the old offset. | `00:83AC`, `00:850B`, `00:851A`, `08:83C8` |
| Low WRAM | $09D4 | 1 | Read offset. Producer code leaves it alone. A matching acknowledgment and differing cursors allow a one-pair advance. | `00:83AF`, `08:83C5`, `08:8404` |
| Long WRAM | $7EFFFE | 1 | Handshake shadow. The interrupt reader compares it with a port sample before incrementing it. | `08:83D0`, `08:83D7` |
| Low WRAM | $09D1 | 1 | Separate caller-owned control byte cleared by three of the observed transitions. It is outside the queue. | `00:8B41`, `00:9061`, `00:9BD5` |
| Caller direct page | +$D6 | 1 | Countdown initialized to 60 by the victory caller, independent of the Y=2 request. | `00:9A44` |
| Caller direct page | +$3C | 1 | Continuation index doubled after the request at $00:91FA. The three words at $9204 select different cleanup actions. | `00:91FD`, `00:91FF`, `00:9245`, `00:9052`, `00:9170` |
| Caller direct page | +$3B | 1 | The route selector reloads $F0 on selection change. A confirmed route instead loads 60 and can clear it early. Timeout requests argument 4. The confirmed continuation requests 2 after further checks. | `00:91A5`, `00:91B0`, `00:9183`, `00:9191`, `00:91D9`, `00:91E2` |
| Zero direct page | +$B4 | 1 | Brightness low nibble. The final step stores $80 independently of the request bytes. | `00:8621`, `00:8632`, `00:863C` |
| Low WRAM | $09CE | 1 | Pending work byte, required to be zero at this interrupt call site. | `08:8027` |
| Low WRAM | $09D0 | 1 | Second work gate on the same interrupt path. | `08:802A` |
| Scene page D=$1E58 | +$01 | 1 | Even phase offset. The $EE07 and $EF72 tables share the page but step through different handlers. | `00:EDD3`, `00:EF0F`, `00:EF1B`, `00:EF49` |
| Scene page D=$1E58 | +$41 | 1 | Countdown used before the phase 8 argument 4 request. | `00:EF0B`, `00:EF13`, `00:EF17` |
| Long WRAM | $7EFF80 | 1 | Index doubled for the input dispatch at $EB5A. Case 7 can issue two requests in succession. | `00:EB54`, `00:EB5A` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:8B3F` | `EF 84` | `00` | `00:84EF` | `00:8B3E` | Program-bank $00 JSR with Y=2. |
| `00:905F` | `EF 84` | `00` | `00:84EF` | `00:905E` | Program-bank $00 JSR with Y=2. |
| `00:9A40` | `EF 84` | `00` | `00:84EF` | `00:9A3F` | Program-bank $00 JSR with Y=2. |
| `00:9BD0` | `EF 84` | `00` | `00:84EF` | `00:9BCF` | Program-bank $00 JSR with Y=2. |
| `00:A543` | `EF 84` | `00` | `00:84EF` | `00:A542` | Program-bank $00 JSR with Y=2. |
| `00:ABA9` | `EF 84` | `00` | `00:84EF` | `00:ABA8` | Program-bank $00 JSR with Y=2. |
| `00:999E` | `EF 84` | `00` | `00:84EF` | `00:999D` | Program-bank $00 JSR with Y=4. |
| `00:EFF7` | `EF 84` | `00` | `00:84EF` | `00:EFF6` | Program-bank $00 JSR with Y=4. |
| `00:C058` | `EF 84` | `00` | `00:84EF` | `00:C057` | Program-bank $00 JSR with Y=4. |
| `00:BC43` | `EF 84` | `00` | `00:84EF` | `00:BC42` | Program-bank $00 JSR with Y=4. |
| `00:91B7` | `EF 84` | `00` | `00:84EF` | `00:91B6` | Program-bank $00 JSR with Y=4. |
| `00:91FB` | `EF 84` | `00` | `00:84EF` | `00:91FA` | Program-bank $00 JSR with Y=2. |
| `00:EC57` | `EF 84` | `00` | `00:84EF` | `00:EC56` | Program-bank $00 JSR with Y=4. |
| `00:EF21` | `EF 84` | `00` | `00:84EF` | `00:EF20` | Program-bank $00 JSR with Y=4. |
| `00:99A3` | `07 85` | `00` | `00:8507` | `00:99A2` | Submit $F1 with Y cleared after the life-cycle request. |
| `00:EC5C` | `07 85` | `00` | `00:8507` | `00:EC5B` | Submit $F1 with Y cleared after the input-gated request. |
| `00:9204` | `0A 92` | `00` | `00:920A` | `00:9201` | Route zero after the request at $00:91FA. |
| `00:9206` | `16 92` | `00` | `00:9216` | `00:9201` | Route one after the request at $00:91FA. |
| `00:9208` | `3A 92` | `00` | `00:923A` | `00:9201` | Route two after the request at $00:91FA. |
| `00:9048` | `4E 90` | `00` | `00:904E` | `00:9045` | Phase zero of the route group. |
| `00:904A` | `54 91` | `00` | `00:9154` | `00:9045` | Phase two of the route group. |
| `00:904C` | `BC 91` | `00` | `00:91BC` | `00:9045` | Phase four of the route group. |
| `00:91A2` | `42 CB 08` | encoded | `08:CB42` | `00:91A1` | Full RNG service operand before decrementing +$3B. |
| `00:91F6` | `E3 92` | `00` | `00:92E3` | `00:91F5` | Clear the separate state block before setting Y=2. |
| `08:8030` | `C3 23` | `7E` | `7E:23C3` | `08:802F` | Operand in the ROM source copy, executed at $7E:202F. The target code is stored at $08:83C3. |
| `00:A546` | `19 86` | `00` | `00:8619` | `00:A545` | Separate tail call following the request. |
| `00:9BD3` | `19 86` | `00` | `00:8619` | `00:9BD2` | Separate ramp after queue submission. |
| `00:EF78` | `F4 EF` | `00` | `00:EFF4` | `00:EF4B` | Selector phase 6 with D=$1E58. |
| `00:91C2` | `28 94 08` | encoded | `08:9428` | `00:91C1` | Long call from phase 4, including the source bank byte. |
| `00:8829` | `43 90` | `00` | `00:9043` | `00:881F` | Second entry of the $8827 phase table. |
| `00:922D` | `CB ED` | `00` | `00:EDCB` | `00:922C` | Continuation for route one. |
| `00:EE0D` | `13 EF` | `00` | `00:EF13` | `00:EDD5` | Phase 6 of the $EE07 table counts down. |
| `00:EE0F` | `1E EF` | `00` | `00:EF1E` | `00:EDD5` | Phase 8 of the $EE07 table submits the transition. |
| `00:EB6B` | `48 EC` | `00` | `00:EC48` | `00:EB5A` | Offset $0E for selection 7. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:84EF

Bank $00 short-call entry for a transition request.

```asm
; Source    M   X   Instruction       Interpretation
00:84EF   8   8   SEP #$30          ; Force M8 and X8. Incoming Y low remains the argument. High index bytes are discarded when narrowed.
00:84F1   8   8   LDA #$F6          ; Select fixed command byte $F6 independently of incoming A.
00:84F3   8   8   BRA $00:850B      ; Bypass the zero-argument entry and branch directly to the pair writer.
```

### 00:8507

Companion entry used for the second request at two exits.

```asm
; Source    M   X   Instruction       Interpretation
00:8507   8   8   SEP #$30          ; Keep A low as the caller-supplied command.
00:8509   8   8   LDY #$00          ; Set Y to zero, then fall through.
```

### 00:850B

Append one record to the 16-entry ring.

```asm
; Source    M   X   Instruction       Interpretation
00:850B   8   8   LDX $09D3         ; Take byte offset W from the producer cursor. It is used unmasked for both stores.
00:850E   8   8   STA $09A2,X       ; Write $F6 when entered from $84EF.
00:8511   8   8   TYA               ; Copy Y low to A. No instruction here changes Y.
00:8512   8   8   STA $09A3,X       ; Write the argument next to the command.
00:8515   8   8   INX
00:8516   8   8   INX               ; X now holds W + 2 in eight bits.
00:8517   8   8   TXA
00:8518   8   8   AND #$1E          ; A becomes (W + 2) AND $1E. X retains the unmasked increment.
00:851A   8   8   STA $09D3         ; Publish after both stores. There is no free-space test.
00:851D   8   8   RTS               ; Leave byte widths active. N is clear, Z reports a zero new offset, and carry and overflow are unchanged.
```

### 00:83A0

Conditional ring reset uses word indexes.

```asm
; Source    M   X   Instruction       Interpretation
00:83A0   8  16   TXA
00:83A1   8  16   BEQ $00:83C0      ; A zero selector-derived byte bypasses both the fill and the cursor clears.
00:83A3   8  16   LDX #$001F        ; Initialize X to the last byte of the 32-byte ring.
00:83A6   8  16   STZ $09A2,X       ; A8 writes a single zero.
00:83A9   8  16   DEX
00:83AA   8  16   BPL $00:83A6      ; Count down through index zero inclusive.
00:83AC   8  16   STZ $09D3         ; Clear the write offset.
00:83AF   8  16   STZ $09D4         ; Then clear the read offset.
```

### 08:8027

Check the interrupt gates at runtime $7E:2027.

Executed from `7E:2027` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8027  7E:2027   8   8   LDA $09CE
08:802A  7E:202A   8   8   ORA $09D0         ; Combine pending work and secondary gate.
08:802D  7E:202D   8   8   BNE $08:8032      ; Skip if either byte is nonzero.
08:802F  7E:202F   8   8   JSR $23C3         ; The relocated short operand selects $7E:23C3, whose ROM source begins at $08:83C3.
```

### 08:83C3

Consumer path for these requests, executing at $7E:23C3.

Executed from `7E:23C3` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:83C3  7E:23C3   8   8   SEP #$30          ; The relocated entry forces byte widths.
08:83C5  7E:23C5   8   8   LDX $09D4
08:83C8  7E:23C8   8   8   CPX $09D3
08:83CB  7E:23CB   8   8   BEQ $08:8407      ; Equal cursors skip transmission entirely.
08:83CD  7E:23CD   8   8   LDA $2142
08:83D0  7E:23D0   8   8   CMP $7EFFFE
08:83D4  7E:23D4   8   8   BNE $08:8407      ; A mismatched acknowledgment leaves the read cursor unchanged.
08:83D6  7E:23D6   8   8   INC A
08:83D7  7E:23D7   8   8   STA $7EFFFE       ; Increment and store the handshake shadow only on acceptance.
08:83DB  7E:23DB   8   8   LDY $09A3,X       ; Read the stored argument first.
08:83DE  7E:23DE   8   8   STY $2141         ; Publish that byte before the command.
08:83E1  7E:23E1   8   8   LDA $09A2,X
08:83E4  7E:23E4   8   8   CMP #$F0
08:83E6  7E:23E6   8   8   BCC $08:83FC      ; Both $F6 and $F1 are in the middle range.
08:83E8  7E:23E8   8   8   CMP #$FE
08:83EA  7E:23EA   8   8   BCC $08:83F6      ; Use the unchanged argument in the second auxiliary write.
```

### 08:83F6

Accepted middle-range request at $7E:23F6.

Executed from `7E:23F6` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:83F6  7E:23F6   8   8   STZ $2142         ; Clear the auxiliary low port.
08:83F9  7E:23F9   8   8   STY $2143         ; Forward the same argument to the high port.
08:83FC  7E:23FC   8   8   STA $2140         ; Write the command last.
08:83FF  7E:23FF   8   8   INX
08:8400  7E:2400   8   8   INX
08:8401  7E:2401   8   8   TXA
08:8402  7E:2402   8   8   AND #$1E
08:8404  7E:2404   8   8   STA $09D4         ; Publish the read cursor only after the complete pair.
08:8407  7E:2407   8   8   RTS               ; Return after a single record.
```

### 00:8619

Brightness ramp is independent of the queue argument.

```asm
; Source    M   X   Instruction       Interpretation
00:8619   8   8   SEP #$10
00:861B   8   8   LDX #$02          ; Replace the producer's X with 2.
00:861D   8   8   LDY #$01          ; Overwrite Y with 1 for each ramp invocation.
00:861F   8   8   SEP #$30
00:8621   8   8   LDA $B4
00:8623   8   8   AND #$0F
00:8625   8   8   BEQ $00:863A      ; No low brightness bits left, set forced blank.
00:8627   8   8   STY $00           ; Use direct-page scratch here. The producer did not require D zero.
00:8629   8   8   LDA $B4
00:862B   8   8   SEC
00:862C   8   8   SBC $00
00:862E   8   8   BPL $00:8632
00:8630   8   8   LDA #$00
00:8632   8   8   STA $B4           ; Store the step.
00:8634   8   8   TXA
00:8635   8   8   JSR $816B         ; Pass X through A to the delay helper.
00:8638   8   8   BRA $00:861F      ; Repeat.
```

### 00:863A

Terminal brightness path.

```asm
; Source    M   X   Instruction       Interpretation
00:863A   8   8   LDA #$80
00:863C   8   8   STA $B4           ; Set bit 7 and clear the brightness field.
00:863E   8   8   JMP $815F         ; Tail-call the common service.
```

### 00:881D

Higher-level selector for the route group.

```asm
; Source    M   X   Instruction       Interpretation
00:881D   8   8   LDX $38
00:881F   8   8   JSR ($8827,X)     ; Offset two enters $9043. Its three handlers take different paths to the request service.
```

### 00:8B36

Advance the scene and submit argument 2 before cleanup.

```asm
; Source    M   X   Instruction       Interpretation
00:8B36   8   8   LDA #$04
00:8B38   8   8   STA $39           ; Select phase four.
00:8B3A   8   8   STZ $3A
00:8B3C   8   8   LDY #$02
00:8B3E   8   8   JSR $84EF         ; Submit while the scene direct page is still active.
00:8B41   8   8   STZ $09D1         ; Clear a separate control byte after publication.
00:8B44   8   8   STZ $1F45
00:8B47   8   8   STZ $1F4F
00:8B4A   8   8   JMP $A1CC         ; Continue by tail jump.
```

### 00:9043

Caller group selected by local phase.

```asm
; Source    M   X   Instruction       Interpretation
00:9043   8   8   LDX $39
00:9045   8   8   JMP ($9048,X)     ; Each even +$39 value indexes a program-bank word.
```

### 00:904E

Phase zero sets up the route.

```asm
; Source    M   X   Instruction       Interpretation
00:904E   8   8   LDA #$02
00:9050   8   8   STA $39           ; Choose phase 2.
00:9052   8   8   STZ $3C           ; Initialize route number to zero.
00:9054   8   8   LDA #$1E
00:9056   8   8   JSR $81BD
00:9059   8   8   JSR $8619         ; Run brightness before the argument 2 request at $905E.
```

### 00:905C

Submit argument 2 after a preceding brightness call.

```asm
; Source    M   X   Instruction       Interpretation
00:905C   8   8   LDY #$02
00:905E   8   8   JSR $84EF         ; Request with Y=2.
00:9061   8   8   STZ $09D1         ; Clear $09D1 independently of the queue cursor.
00:9064   8   8   LDX #$00          ; Overwrite the returned X to call the next helper.
00:9066   8   8   JSR $87AF
00:9069   8   8   LDX #$01
00:906B   8   8   JSR $87AF
```

### 00:9154

Phase 2 recognizes decrements of the continuation index.

```asm
; Source    M   X   Instruction       Interpretation
00:9154   8   8   LDA $AD
00:9156   8   8   BIT #$08
00:9158   8   8   BEQ $00:9163      ; Without bit 3, test the increment inputs.
00:915A   8   8   LDA $3C
00:915C   8   8   DEC A
00:915D   8   8   BPL $00:9170      ; Keep a nonnegative result.
00:915F   8   8   LDA #$02          ; A decrement from zero wraps to 2.
00:9161   8   8   BRA $00:9170
```

### 00:9163

Selection can wrap and restart the countdown.

```asm
; Source    M   X   Instruction       Interpretation
00:9163   8   8   BIT #$24
00:9165   8   8   BEQ $00:9185      ; No change proceeds directly to confirmation testing.
00:9167   8   8   LDA $3C
00:9169   8   8   INC A
00:916A   8   8   CMP #$03
00:916C   8   8   BNE $00:9170      ; Increment to three wraps to zero.
00:916E   8   8   LDA #$00
00:9170   8   8   STA $3C           ; Persist the new route index.
00:9172   8   8   TAX
00:9173   8   8   LDA $8742,X
00:9176   8   8   STA $09E0
00:9179   8   8   LDA $3C
00:917B   8   8   CLC
00:917C   8   8   ADC #$10
00:917E   8   8   JSR $8669
00:9181   8   8   LDA #$F0
00:9183   8   8   STA $3B           ; Reload $F0 before checking confirmation.
```

### 00:9185

Confirmation distinguishes the two transition paths.

```asm
; Source    M   X   Instruction       Interpretation
00:9185   8   8   LDA $AD
00:9187   8   8   BIT #$10
00:9189   8   8   BEQ $00:9199      ; Without bit 4 the timeout still has a path to the argument 4 caller.
00:918B   8   8   LDA #$04
00:918D   8   8   STA $39           ; Enter offset four on confirmation.
00:918F   8   8   LDA #$3C
00:9191   8   8   STA $3B           ; Replace any remaining timeout with 60.
00:9193   8   8   LDA #$08
00:9195   8   8   STA $0A31
00:9198   8   8   RTS
```

### 00:9199

Additional request waits for a byte countdown.

```asm
; Source    M   X   Instruction       Interpretation
00:9199   8   8   PHD
00:919A   8   8   JSR $D1C1
00:919D   8   8   PLD               ; Restore D after actor processing.
00:919E   8   8   JSR $D25A
00:91A1   8   8   JSL $08CB42       ; Consume one RNG call before checking the timer.
00:91A5   8   8   DEC $3B
00:91A7   8   8   BEQ $00:91AA      ; At zero fall into cleanup and the request. Otherwise return.
00:91A9   8   8   RTS
```

### 00:91AA

Additional caller after the local countdown.

```asm
; Source    M   X   Instruction       Interpretation
00:91AA   8   8   STZ $38           ; On this path clear all five bytes, including the route number.
00:91AC   8   8   STZ $39
00:91AE   8   8   STZ $3A
00:91B0   8   8   STZ $3B
00:91B2   8   8   STZ $3C
00:91B4   8   8   LDY #$04
00:91B6   8   8   JSR $84EF         ; Submit argument 4.
00:91B9   8   8   JMP $8619         ; Tail-call the brightness helper.
```

### 00:91BC

Phase 4 saves state during the object passes.

```asm
; Source    M   X   Instruction       Interpretation
00:91BC   8   8   LDA #$04
00:91BE   8   8   STA $0A03
00:91C1   8   8   JSL $089428       ; Run the shared service first.
00:91C5   8   8   PHP               ; Preserve status across the slot scans.
00:91C6   8   8   PHD
00:91C7   8   8   JSR $D0A0
00:91CA   8   8   JSR $D107
00:91CD   8   8   JSR $D1C1
00:91D0   8   8   PLD               ; Restore the local direct page.
00:91D1   8   8   PLP               ; Resume with the original byte widths.
```

### 00:91D2

Confirmed phase has a separate early-clear option.

```asm
; Source    M   X   Instruction       Interpretation
00:91D2   8   8   JSR $D25A
00:91D5   8   8   LDA $3B
00:91D7   8   8   BEQ $00:91E5      ; Only an already-zero countdown reaches the next gate.
00:91D9   8   8   DEC $3B           ; Count down otherwise.
00:91DB   8   8   LDA $00AD
00:91DE   8   8   BIT #$10
00:91E0   8   8   BEQ $00:91E4
00:91E2   8   8   STZ $3B           ; Bit 4 of $00AD clears the remainder. This call still returns.
00:91E4   8   8   RTS
```

### 00:91E5

Check the one-time transition latch.

```asm
; Source    M   X   Instruction       Interpretation
00:91E5   8   8   LDX $3A
00:91E7   8   8   BNE $00:91F0      ; A nonzero latch enters the +$70 test.
00:91E9   8   8   BRA $00:91EB      ; An explicit zero-displacement branch enters the initial path.
```

### 00:91EB

Mark the first visit and transfer control.

```asm
; Source    M   X   Instruction       Interpretation
00:91EB   8   8   INC $3A           ; Increment the latch before the tail jump.
00:91ED   8   8   JMP $8653
```

### 00:91F0

Gate a second route on a local byte.

```asm
; Source    M   X   Instruction       Interpretation
00:91F0   8   8   LDA $70
00:91F2   8   8   BEQ $00:91F5      ; Only zero proceeds to $91F5.
00:91F4   8   8   RTS
```

### 00:91F5

Additional request and three-way continuation.

```asm
; Source    M   X   Instruction       Interpretation
00:91F5   8   8   JSR $92E3
00:91F8   8   8   LDY #$02          ; Load argument 2 after the call.
00:91FA   8   8   JSR $84EF         ; Submit once before indexing the local continuation.
00:91FD   8   8   LDA $3C           ; Use the route byte in place of returned A.
00:91FF   8   8   ASL A
00:9200   8   8   TAX
00:9201   8   8   JMP ($9204,X)     ; The earlier selection logic keeps the undoubled route in 0..2. This word table uses twice that value.
```

### 00:920A

First route following the request.

```asm
; Source    M   X   Instruction       Interpretation
00:920A   8   8   STZ $09D9         ; Clear three shared state bytes.
00:920D   8   8   STZ $09DA
00:9210   8   8   STZ $09DB
00:9213   8   8   JMP $9631         ; Transfer to the common continuation.
```

### 00:9216

Second route following the request.

```asm
; Source    M   X   Instruction       Interpretation
00:9216   8   8   LDX #$00          ; Use a fresh X index.
00:9218   8   8   JSR $87AF
00:921B   8   8   LDX #$01
00:921D   8   8   JSR $87AF
00:9220   8   8   JSR $859D
00:9223   8   8   JSR $DA55
00:9226   8   8   JSR $87FC
00:9229   8   8   JSR $86CD
00:922C   8   8   JSR $EDCB
00:922F   8   8   LDA #$02
00:9231   8   8   STA $D0           ; Set the enclosing phase to two.
00:9233   8   8   STZ $D1
00:9235   8   8   STZ $D2
00:9237   8   8   JMP $9639         ; Continue via $9639.
```

### 00:923A

Third route following the request.

```asm
; Source    M   X   Instruction       Interpretation
00:923A   8   8   JSR $EA36         ; Run a separate service.
00:923D   8   8   STZ $38
00:923F   8   8   STZ $39
00:9241   8   8   STZ $3A
00:9243   8   8   STZ $3B
00:9245   8   8   STZ $3C           ; Clear the route index along with the other local state.
00:9247   8   8   RTS
```

### 00:92E3

Clear a separate block before the route-indexed caller.

```asm
; Source    M   X   Instruction       Interpretation
00:92E3   8   8   REP #$30
00:92E5  16  16   LDX #$010E        ; Start at $09D8 + $010E with 16-bit indexes.
00:92E8  16  16   STZ $09D8,X       ; Clear a word at each even offset.
00:92EB  16  16   DEX
00:92EC  16  16   DEX
00:92ED  16  16   BPL $00:92E8
00:92EF  16  16   SEP #$30          ; Restore byte widths before the LDY at $91F8.
00:92F1   8   8   RTS
```

### 00:9996

Life-cycle branch queues two distinct pairs.

```asm
; Source    M   X   Instruction       Interpretation
00:9996   8   8   LDA $1F1C
00:9999   8   8   BEQ $00:99E7      ; Zero bypasses the pair of calls.
00:999B   8   8   LDY #$04
00:999D   8   8   JSR $84EF         ; First pair is $F6 with argument 4.
00:99A0   8   8   LDA #$F1
00:99A2   8   8   JSR $8507         ; Follow with $F1 and argument zero using the same writer.
00:99A5   8   8   LDA #$04
00:99A7   8   8   JSR $81BD         ; A separate service receives A=4.
00:99AA   8   8   LDA $1FB3
00:99AD   8   8   BEQ $00:99DF
```

### 00:9A39

Queue before starting a 60-update delay.

```asm
; Source    M   X   Instruction       Interpretation
00:9A39   8   8   LDA #$02
00:9A3B   8   8   STA $D3           ; Select the next nested phase.
00:9A3D   8   8   LDY #$02
00:9A3F   8   8   JSR $84EF         ; Submit argument 2.
00:9A42   8   8   LDA #$3C          ; Overwrite the returned cursor in A.
00:9A44   8   8   STA $D6           ; The 60 count belongs to the caller.
00:9A46   8   8   RTS
```

### 00:9BC8

Wait for the transition signal to become negative.

```asm
; Source    M   X   Instruction       Interpretation
00:9BC8   8   8   LDA $1F36
00:9BCB   8   8   BPL $00:9C0A      ; If nonnegative skip this request.
00:9BCD   8   8   LDY #$02
00:9BCF   8   8   JSR $84EF         ; Submit argument 2.
00:9BD2   8   8   JSR $8619         ; Call the brightness routine separately.
00:9BD5   8   8   STZ $09D1         ; Clear $09D1 after that call.
00:9BD8   8   8   LDA $D3
00:9BDA   8   8   CMP #$10
00:9BDC   8   8   BEQ $00:9BE9      ; The branch uses the phase comparison, not the producer flags.
```

### 00:A538

Set local routing before the request.

```asm
; Source    M   X   Instruction       Interpretation
00:A538   8   8   LDA #$04
00:A53A   8   8   STA $D3           ; Set phase four.
00:A53C   8   8   STZ $D4
00:A53E   8   8   STZ $D5
00:A540   8   8   LDY #$02
00:A542   8   8   JSR $84EF         ; Submit argument 2.
00:A545   8   8   JMP $8619         ; Tail-call brightness processing.
```

### 00:ABA6

Submit before resetting the direct page.

```asm
; Source    M   X   Instruction       Interpretation
00:ABA6   8   8   LDY #$02
00:ABA8   8   8   JSR $84EF         ; Pass argument 2 while the previous D is still live.
00:ABAB   8   8   PEA $0000
00:ABAE   8   8   PLD               ; Switch D to zero only after the absolute writes.
00:ABAF   8   8   JSR $8619         ; Call the brightness routine.
```

### 00:BC3C

Wait for the route countdown.

```asm
; Source    M   X   Instruction       Interpretation
00:BC3C   8   8   DEC $34
00:BC3E   8   8   BNE $00:BC64      ; Skip the request until the decrement produces zero.
00:BC40   8   8   LDY #$04
00:BC42   8   8   JSR $84EF         ; Submit argument 4.
00:BC45   8   8   PEA $0000
00:BC48   8   8   PLD
00:BC49   8   8   JSR $8619         ; Run brightness after switching D to zero.
```

### 00:C04F

Clear input bytes and advance the local route.

```asm
; Source    M   X   Instruction       Interpretation
00:C04F   8   8   STZ $00C9
00:C052   8   8   STZ $00CA
00:C055   8   8   LDY #$04
00:C057   8   8   JSR $84EF         ; Submit argument 4.
00:C05A   8   8   LDA #$06
00:C05C   8   8   STA $02           ; Set local submode 6 after the call.
00:C05E   8   8   RTS
```

### 00:EB54

Index the input-gated branch by a long WRAM byte.

```asm
; Source    M   X   Instruction       Interpretation
00:EB54   8   8   LDA $7EFF80       ; Select by $7E:FF80.
00:EB58   8   8   ASL A
00:EB59   8   8   TAX
00:EB5A   8   8   JMP ($EB5D,X)     ; Index 7 points at the $EC48 input tests.
```

### 00:EC48

Additional input-gated pair of requests.

```asm
; Source    M   X   Instruction       Interpretation
00:EC48   8   8   LDA $AD
00:EC4A   8   8   AND #$50
00:EC4C   8   8   BNE $00:EC54      ; Mask $50 on +$AD admits the pair immediately.
00:EC4E   8   8   LDA $AC
00:EC50   8   8   AND #$80
00:EC52   8   8   BEQ $00:EC63      ; Otherwise require bit 7 at +$AC.
00:EC54   8   8   LDY #$04
00:EC56   8   8   JSR $84EF         ; First request with Y=4.
00:EC59   8   8   LDA #$F1
00:EC5B   8   8   JSR $8507         ; Second request with Y reset by the companion entry.
00:EC5E   8   8   PLD
00:EC5F   8   8   PLP               ; Restore widths and flags from this caller's saved status.
```

### 00:EDCB

The continuation at $9216 enters this phase table.

```asm
; Source    M   X   Instruction       Interpretation
00:EDCB   8   8   PHP
00:EDCC   8   8   PHD
00:EDCD   8   8   SEP #$30          ; Establish byte widths.
00:EDCF   8   8   PEA $1E58
00:EDD2   8   8   PLD               ; Use D=$1E58.
00:EDD3   8   8   LDX $01
00:EDD5   8   8   JSR ($EE07,X)     ; The sixth and eighth byte offsets lead to countdown and submission.
```

### 00:EF05

Seed the timer and enter phase 6 of the $EE07 table.

```asm
; Source    M   X   Instruction       Interpretation
00:EF05   8   8   LDA #$08
00:EF07   8   8   STA $40
00:EF09   8   8   LDA #$3C
00:EF0B   8   8   STA $41           ; Set 60 at local +$41.
00:EF0D   8   8   LDA #$06
00:EF0F   8   8   STA $01           ; Move to the countdown handler.
```

### 00:EF13

Gate the second route ending at $EF1E.

```asm
; Source    M   X   Instruction       Interpretation
00:EF13   8   8   DEC $41
00:EF15   8   8   BNE $00:EF1D      ; While nonzero stay in the countdown phase.
00:EF17   8   8   INC $41
00:EF19   8   8   LDA #$08
00:EF1B   8   8   STA $01           ; Select phase 8 for a subsequent update.
00:EF1D   8   8   RTS
```

### 00:EF1E

Additional stage route using argument 4.

```asm
; Source    M   X   Instruction       Interpretation
00:EF1E   8   8   LDY #$04
00:EF20   8   8   JSR $84EF         ; Submit before changing the direct page.
00:EF23   8   8   PHD               ; Save D.
00:EF24   8   8   PEA $0000
00:EF27   8   8   PLD
00:EF28   8   8   JSR $8619         ; Call brightness with D zero.
00:EF2B   8   8   LDA #$07
00:EF2D   8   8   TSB $00A3         ; Set the three low bits after the ramp.
00:EF30   8   8   JSR $815F
00:EF33   8   8   PLD               ; Restore D, call $DA55 and return.
00:EF34   8   8   JSR $DA55
00:EF37   8   8   RTS
```

### 00:EF41

Shared selection page for the caller at $EFF6.

```asm
; Source    M   X   Instruction       Interpretation
00:EF41   8   8   PHP
00:EF42   8   8   PHD
00:EF43   8   8   SEP #$30          ; Confirm byte widths before selecting the local phase.
00:EF45   8   8   PEA $1E58
00:EF48   8   8   PLD               ; Set D to $1E58.
00:EF49   8   8   LDX $01
00:EF4B   8   8   JSR ($EF72,X)     ; Phase offset 6 reaches $EFF4.
```

### 00:EFF4

Stage route saves its page after submission.

```asm
; Source    M   X   Instruction       Interpretation
00:EFF4   8   8   LDY #$04
00:EFF6   8   8   JSR $84EF         ; Submit argument 4.
00:EFF9   8   8   PHD               ; Preserve D across the separate cleanup.
00:EFFA   8   8   PEA $0000
00:EFFD   8   8   PLD
00:EFFE   8   8   JSR $8619         ; Call the brightness routine with D zero.
00:F001   8   8   LDA #$07
00:F003   8   8   TSB $00A3
00:F006   8   8   JSR $815F
00:F009   8   8   PLD               ; Restore the caller's D and zero its first four bytes.
00:F00A   8   8   STZ $00
00:F00C   8   8   STZ $01
00:F00E   8   8   STZ $02
00:F010   8   8   STZ $03
00:F012   8   8   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-service-008549.md`
- `docs/parity/native-code/x2/x2-service-008457.md`
- `docs/parity/native-code/x2/x2-interrupts.md`
- `docs/parity/native-code/x2/x2-additional-checkpoints-00.md`
- `docs/parity/native-code/x2/x2-additional-checkpoints-03.md`
- `docs/parity/native-code/x2/x2-additional-checkpoints-07.md`
- `docs/parity/native-code/x2/x2-boss-victory.md`
- `docs/parity/native-code/x2/x2-stage-route.md`
- `docs/parity/native-code/x2/x2-life-cycle.md`

## Open questions

- Static control flow only. The two argument values do not establish a hardware duration, unit or observed output. The rate and order in which pending pairs are consumed depend on the interrupt path.
- The producer does not distinguish a full ring from an empty one. Wrapping onto the read cursor can hide pending records. The note does not establish an overrun in a live execution.
