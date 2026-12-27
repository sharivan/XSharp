# X3 — Kaiser Sigma burst selection, projectile contention and window wait

$05:9D04 (headerless file offset $029D04). The two attack offsets in $05:9BB6 use different exit conditions. Action two attempts four shots, either in one visit or 21 visits apart. Its final decrement consumes 256 or 20 visits in the measured cases. Action four waits on the sign of $1F58. In both, D is the Kaiser slot, DBR=$06, M/X=8 on entry and return. The independent projectile clock at $05:9B5A runs after the action even when a burst just used the last free slot.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Kaiser body | +$02 | 1 | Action and reset to movement. | `05:9D47`, `05:9DA8` |
| Kaiser body | +$03 | 1 | Even substep offset in one of two separate pointer tables. | `05:9CF7`, `05:9D10`, `05:9D29`, `05:9D40`, `05:9D49`, `05:9D4C`, `05:9D76`, `05:9D9C`, `05:9DAA` |
| Kaiser body | +$39 | 1 | Wait byte. The initial zero and the sign or zero choice at each decrement affect timing. | `05:9D2C`, `05:9D30`, `05:9D38`, `05:9D43`, `05:9D69`, `05:9D79`, `05:9D98`, `05:9DA6` |
| Kaiser body | +$3A | 1 | Burst index. Every attempt consumes it. | `05:9D06`, `05:9D16`, `05:9D1B`, `05:9D20`, `05:9D25`, `05:9D3A`, `05:9F09` |
| Kaiser body | +$35 | 1 | Periodic pattern. Only a successful attempt advances it. | `05:9F27`, `05:9F2F` |
| Projectile X | +$37 | 1 | Index supplied by the matching parent counter. | `05:9F0B`, `05:9F29` |
| Projectile X | +$0B | 1 | Subtype 8 for the burst, 6 for the clock. | `05:9F06`, `05:9F24` |
| Projectile X | +$00 | 1 | Successful window header $41. | `05:9F6C` |
| Projectile X | +$0A | 1 | Window ID $2D. | `05:9F71` |
| Global WRAM | $09CC | 1 | Clock low seven bits. | `05:9F10` |
| Global WRAM | $09E0 | 1 | Integer player Y low. | `05:9D57` |
| Global WRAM | $0D09 | 1 | Command for the second subtype in the linked control bytes. | `05:9D64`, `05:9D7D`, `05:9D88` |
| Global WRAM | $1F58 | 1 | Zero, pending one, then high bit for completion. | `05:9D6B`, `05:9D8D`, `05:9D9F` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `05:9CFC` | `04 9D` | `05` | `05:9D04` | `05:9CF9` | Start with index three and draw a single low bit. |
| `05:9CFE` | `13 9D` | `05` | `05:9D13` | `05:9CF9` | Spend all four indices in this pass. |
| `05:9D00` | `2C 9D` | `05` | `05:9D2C` | `05:9CF9` | Wait for zero on entry before spending one index. |
| `05:9D02` | `43 9D` | `05` | `05:9D43` | `05:9CF9` | Return to movement on a zero result after decrement. |
| `05:9D51` | `57 9D` | `05` | `05:9D57` | `05:9D4E` | Select a part command and clear the global request. |
| `05:9D53` | `79 9D` | `05` | `05:9D79` | `05:9D4E` | Wait for a negative countdown before raising the request. |
| `05:9D55` | `9F 9D` | `05` | `05:9D9F` | `05:9D4E` | Require a negative reply. |
| `05:9D09` | `35 BE 04` | encoded | `04:BE35` | `05:9D08` | Shared random byte. |
| `05:9D14` | `F9 9E` | `05` | `05:9EF9` | `05:9D13` | Attempt pattern three. |
| `05:9D19` | `F9 9E` | `05` | `05:9EF9` | `05:9D18` | Attempt two. |
| `05:9D1E` | `F9 9E` | `05` | `05:9EF9` | `05:9D1D` | Attempt one. |
| `05:9D23` | `F9 9E` | `05` | `05:9EF9` | `05:9D22` | Attempt zero. |
| `05:9D34` | `F9 9E` | `05` | `05:9EF9` | `05:9D33` | Spaced shot at the current index. |
| `05:9EFC` | `DE D8 02` | encoded | `02:D8DE` | `05:9EFB` | Reserve a shot record. |
| `05:9F02` | `34 9F` | `05` | `05:9F34` | `05:9F01` | Initialize projectile $2C from the parent. |
| `05:9F1A` | `DE D8 02` | encoded | `02:D8DE` | `05:9F19` | Reserve from the remaining slots. |
| `05:9F20` | `34 9F` | `05` | `05:9F34` | `05:9F1F` | Install the same $2C header and parent. |
| `05:9D71` | `2B 80 01` | encoded | `01:802B` | `05:9D70` | Start command. |
| `05:9D93` | `2B 80 01` | encoded | `01:802B` | `05:9D92` | Request command. |
| `05:9F65` | `DE D8 02` | encoded | `02:D8DE` | `05:9F64` | One setup reservation for $2D. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 05:9CF7

Dispatch the burst by even byte index.

```asm
; Source    M   X   Instruction       Interpretation
05:9CF7   8   8   LDX $03
05:9CF9   8   8   JMP ($9CFC,X)     ; Tail jump while the return to $05:9B5A is still on the stack.
```

### 05:9D04

Sample the shared generator once.

```asm
; Source    M   X   Instruction       Interpretation
05:9D04   8   8   LDA #$03
05:9D06   8   8   STA $3A           ; Begin with pattern three. Keep the inherited zero in +$39.
05:9D08   8   8   JSL $04BE35       ; The PHP/PLP helper forms h from bits 8..15 of three times the old seed, then stores h high and (old low + h) modulo 256 low. The low accumulator returns the new low byte.
05:9D0C   8   8   AND #$01
05:9D0E   8   8   INC A
05:9D0F   8   8   ASL A             ; An even result selects substep 2 and an odd result selects 4.
05:9D10   8   8   STA $03
05:9D12   8   8   RTS               ; No burst shot on the selection visit.
```

### 05:9D13

Attempt the whole burst before the periodic clock.

```asm
; Source    M   X   Instruction       Interpretation
05:9D13   8   8   JSR $9EF9
05:9D16   8   8   DEC $3A           ; Decrement unconditionally, even after a full pool.
05:9D18   8   8   JSR $9EF9
05:9D1B   8   8   DEC $3A
05:9D1D   8   8   JSR $9EF9
05:9D20   8   8   DEC $3A
05:9D22   8   8   JSR $9EF9
05:9D25   8   8   DEC $3A           ; Three, two, one and zero have all been requested. The index now wraps to $FF.
05:9D27   8   8   LDA #$06
05:9D29   8   8   STA $03           ; Substep six inherits a zero wait from the traversal.
05:9D2B   8   8   RTS
```

### 05:9D2C

A nonzero timer consumes the entire visit.

```asm
; Source    M   X   Instruction       Interpretation
05:9D2C   8   8   LDA $39
05:9D2E   8   8   BEQ $05:9D33      ; Only zero on entry reaches the next attempt.
05:9D30   8   8   DEC $39           ; The decrement to zero returns immediately.
05:9D32   8   8   RTS
```

### 05:9D33

Request one shot and reload the wait.

```asm
; Source    M   X   Instruction       Interpretation
05:9D33   8   8   JSR $9EF9
05:9D36   8   8   LDA #$14
05:9D38   8   8   STA $39           ; Write 20 on every attempt, including the last and any failures.
05:9D3A   8   8   DEC $3A
05:9D3C   8   8   BPL $05:9D42      ; N=0 keeps substep four. Only the decrement from 0 to $FF selects substep six.
05:9D3E   8   8   LDA #$06
05:9D40   8   8   STA $03
05:9D42   8   8   RTS
```

### 05:9D43

The final wait tests the result of DEC.

```asm
; Source    M   X   Instruction       Interpretation
05:9D43   8   8   DEC $39           ; A zero input becomes 255. The simultaneous branch therefore takes 256 visits to expire.
05:9D45   8   8   BNE $05:9D4B      ; Z=1 clears both action and substep. The next action-zero visit starts a fresh traversal.
05:9D47   8   8   STZ $02
05:9D49   8   8   STZ $03
05:9D4B   8   8   RTS
```

### 05:9EF9

Request projectile $2C/08.

```asm
; Source    M   X   Instruction       Interpretation
05:9EF9   8   8   REP #$10
05:9EFB   8  16   JSL $02D8DE       ; X is 16 bits for the allocator. The occupied test includes both bytes of each header.
05:9EFF   8  16   BNE $05:9F31      ; Z=0 skips all slot writes but leaves the caller's pattern decrement in place.
05:9F01   8  16   JSR $9F34
05:9F04   8  16   LDA #$08
05:9F06   8  16   STA $000B,X
05:9F09   8  16   LDA $3A
05:9F0B   8  16   STA $0037,X       ; Copy the current pattern into the projectile before the caller decrements it.
05:9F0E   8  16   BRA $05:9F31
```

### 05:9F10

Periodic projectile $2C/06 shares the same pool.

```asm
; Source    M   X   Instruction       Interpretation
05:9F10   8   8   LDA $09CC
05:9F13   8   8   AND #$7F
05:9F15   8   8   BNE $05:9F31      ; Attempt only at clock $00 or $80. Failure leaves the phase for the next gate.
05:9F17   8   8   REP #$10
05:9F19   8  16   JSL $02D8DE
05:9F1D   8  16   BNE $05:9F31      ; A full bank skips the increment and rejoins the common width restore.
05:9F1F   8  16   JSR $9F34
05:9F22   8  16   LDA #$06
05:9F24   8  16   STA $000B,X
05:9F27   8  16   LDA $35
05:9F29   8  16   STA $0037,X       ; Use the current phase, then cycle it modulo four.
05:9F2C   8  16   INC A
05:9F2D   8  16   AND #$03
05:9F2F   8  16   STA $35
05:9F31   8  16   SEP #$30          ; Shared M8/X8 return from both allocators and either failure.
05:9F33   8   8   RTS
```

### 05:9D4C

Dispatch the later window attack.

```asm
; Source    M   X   Instruction       Interpretation
05:9D4C   8   8   LDX $03
05:9D4E   8   8   JMP ($9D51,X)     ; Action four begins on the traversal that clears the direction flag.
```

### 05:9D57

Compare the low byte of player Y with $60.

```asm
; Source    M   X   Instruction       Interpretation
05:9D57   8   8   LDA $09E0
05:9D5A   8   8   CMP #$60
05:9D5C   8   8   BCC $05:9D62      ; A lower byte uses command 10 even on the next 256-pixel page.
05:9D5E   8   8   LDA #$0E
05:9D60   8   8   BRA $05:9D64      ; At or above the threshold, use 14.
```

### 05:9D62

Prime the signal and select step two.

```asm
; Source    M   X   Instruction       Interpretation
05:9D62   8   8   LDA #$0A
05:9D64   8   8   STA $0D09
05:9D67   8   8   LDA #$3C
05:9D69   8   8   STA $39           ; Set 60 for a predecrement sign test.
05:9D6B   8   8   STZ $1F58         ; Discard even a previously negative reply.
05:9D6E   8   8   LDA #$73
05:9D70   8   8   JSL $01802B       ; Post command $73.
05:9D74   8   8   LDA #$02
05:9D76   8   8   STA $03
05:9D78   8   8   RTS
```

### 05:9D79

Let the timer underflow.

```asm
; Source    M   X   Instruction       Interpretation
05:9D79   8   8   DEC $39
05:9D7B   8   8   BPL $05:9D9E      ; Zero remains in step two for one visit. $FF starts the request.
05:9D7D   8   8   LDA $0D09
05:9D80   8   8   CMP #$0A
05:9D82   8   8   BEQ $05:9D87      ; Command 10 becomes 9. Command 14 becomes 15.
05:9D84   8   8   INC A
05:9D85   8   8   BRA $05:9D88
```

### 05:9D87

Send the window request to the existing projectile.

```asm
; Source    M   X   Instruction       Interpretation
05:9D87   8   8   DEC A
05:9D88   8   8   STA $0D09
05:9D8B   8   8   LDA #$01
05:9D8D   8   8   STA $1F58         ; The ordinary projectile walker has already finished. Its first observation is on the next visit.
05:9D90   8   8   LDA #$72
05:9D92   8   8   JSL $01802B       ; Post command $72.
05:9D96   8   8   LDA #$78
05:9D98   8   8   STA $39           ; This 120 does not count down while waiting.
05:9D9A   8   8   LDA #$04
05:9D9C   8   8   STA $03
05:9D9E   8   8   RTS
```

### 05:9D9F

Release on a negative reply only.

```asm
; Source    M   X   Instruction       Interpretation
05:9D9F   8   8   LDA $1F58
05:9DA2   8   8   BPL $05:9DAC      ; N=0 returns before any countdown or reallocation.
05:9DA4   8   8   LDA #$3C
05:9DA6   8   8   STA $39           ; A negative reply resets the timer to 60 and both state bytes to zero.
05:9DA8   8   8   STZ $02
05:9DAA   8   8   STZ $03
05:9DAC   8   8   RTS
```

### 05:9F62

One window reservation at $05:9A31 during setup.

```asm
; Source    M   X   Instruction       Interpretation
05:9F62   8   8   REP #$10
05:9F64   8  16   JSL $02D8DE
05:9F68   8  16   BNE $05:9F74      ; Z=0 skips initialization. No later call here from action four.
05:9F6A   8  16   LDA #$41
05:9F6C   8  16   STA $0000,X       ; The $41 header allows this $2D projectile to participate in the restricted sweep.
05:9F6F   8  16   LDA #$2D
05:9F71   8  16   STA $000A,X
05:9F74   8  16   SEP #$30
05:9F76   8   8   RTS
```

## Sources

- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-shared-059948.md`
- `docs/parity/native-code/x3/x3-shared-05979c.md`
- `docs/parity/native-code/x3/x3-actor-44.md`
- `docs/parity/native-code/x3/x3-pool-f8d8-2c.md`
- `docs/parity/native-code/x3/x3-pool-f8d8-2d.md`
- `XSharp/Engine/Entities/Enemies/Bosses/Sigma/KaiserSigma.cs`
- `XSharp.Bosses.X3/Module.cs`
- `XSharp.Enemies.X3/Roster.cs`
- `docs/parity/native-code/x3/x3-shared-04b162.md`

## Open questions

- Regression. test_x3_kaiser_attacks.py runs 790 combat visits from the opening at visit 827 with clock (827+t) modulo 256. Seed zero chooses the simultaneous burst at t236. Four shots are reserved at t237 and movement resumes after t493. Six periodic shots start at t69 and repeat every 128 visits. The first window request is t789. The projectile enters step two on t790. This trace stops before the CX4 job.
- Synthetic seeds 0, 1, $0100 and $FFFF become 0, 1, $0303 and $FFFE. With 1 the requests occur on t237, t258, t279 and t300. The final wait ends on t320. Separate actor-only checks reserve slot words before both kinds of burst at clock $80. The periodic shot only fits when one extra word remains. A full periodic gate at t128 followed by release at t129 retries at t256 with the old phase.
- Window controls select the action directly with player Y=$0A5F, $0A60 or $0B00. The request starts on visit 62. If the one setup allocation failed, releasing the pool before combat leaves action four, step four and timer 120 through visit 190. Injecting $81 then resumes movement. No natural instance of this scarcity or permanent lock is established.
- XSharp. The baseline KaiserSigma class and registered X3 rosters lack these attack steps. Preserve the different failure policies and test sign versus zero independently when comparing a future controller. These are CPU allocations with fixed clock inputs. Actual random history, sprite visibility, collisions with a moving player and the live window duration remain separate checks.
