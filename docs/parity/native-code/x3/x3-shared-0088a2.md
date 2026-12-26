# X3 — Opening IRQ restoration, timed handoff and task $40

$00:88A2 (headerless file offset $0008A2). Direct long bridge to the previously reviewed $00:88A6. With DBR=$06 it restores the low word of the IRQ jump, sets the interrupt shadow and writes $81 to NMITIMEN before SEI. The bank byte is inherited. Two reachable opening paths differ in timing, task installation and the number of writes to $4200. D zero is established by the outer task and the bridge itself has no direct-page operands. The bounded phase trace counts visits to $07:8186, excluding the separate wait for the device and scheduler.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $1FF8 | 3 | Low word of the long IRQ operand followed by the bank byte supplied at boot. | `00:8041`, `07:803A`, `07:803F`, `00:88AB` |
| Low WRAM | $00C3 | 1 | Interrupt-enable shadow. | `00:88B2`, `04:DA6B` |
| System I/O via DBR | $4200 | 1 | NMITIMEN. The timed phase handoff writes $81 twice. The later actor completion writes it once in the bridge. | `07:8057`, `07:80D7`, `04:DA70`, `07:821E`, `07:8276`, `07:8181` |
| Low WRAM | $09ED | 2 | Decrementing word in the opening scratch range. | `07:8086`, `07:819D`, `07:81D3` |
| Low WRAM | $0A58 | 3 | Three parameters. The first and third are tested by phase two. | `07:8011`, `07:8017`, `07:801D`, `07:81EA`, `07:81FB` |
| Low WRAM | $0A5B | 1 | Saturating ramp on the dispatched path. | `07:8023`, `07:8297` |
| Low WRAM | $0A5C | 1 | Substep index zero through three. | `07:8020`, `07:818B`, `07:81AD`, `07:81E0`, `07:820E` |
| Low WRAM | $0A5D | 1 | Predecremented eight-visit timer. | `07:820B`, `07:8212`, `07:826A` |
| Low WRAM | $0A5E | 1 | Phase dispatch enable. | `07:80C9`, `07:80FA`, `07:8186`, `07:822F`, `07:8287` |
| Low WRAM | $0A5F | 1 | Separate 126-yield countdown after the actor signal. | `07:8162`, `07:8169` |
| Low WRAM | $1FDD | 1 | Pending byte tested in the outer loop and explicitly cleared at expiry. | `07:80E7`, `07:80F5`, `07:8217`, `07:826F` |
| Low WRAM | $0040 | 4 | Task state word followed by entry word. | `00:81A6`, `00:81AB` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:88A3` | `A6 88` | `00` | `00:88A6` | `00:88A2` | Near restore. |
| `00:88B6` | `6B DA 04` | encoded | `04:DA6B` | `00:88B5` | Commit interrupt shadow. |
| `07:80EB` | `86 81` | `07` | `07:8186` | `07:80EA` | Advance the opening step. |
| `07:8078` | `78 8B 00` | encoded | `00:8B78` | `07:8077` | Clear scratch. |
| `07:8166` | `79 88 00` | encoded | `00:8879` | `07:8165` | Wait or escape. |
| `00:8888` | `A6 88` | `00` | `00:88A6` | `00:8887` | Near restore on Start. |
| `00:81B5` | `A3 81` | `00` | `00:81A3` | `00:81B4` | Task installer. |
| `07:8182` | `A2 88 00` | encoded | `00:88A2` | `07:8181` | Long restore bridge. |
| `07:821B` | `A2 88 00` | encoded | `00:88A2` | `07:821A` | Long restore bridge. |
| `07:8273` | `A2 88 00` | encoded | `00:88A2` | `07:8272` | Long restore bridge. |
| `07:821F` | `6B DA 04` | encoded | `04:DA6B` | `07:821E` | Second hardware write. |
| `07:8277` | `6B DA 04` | encoded | `04:DA6B` | `07:8276` | Second hardware write. |
| `07:822A` | `AF 81 00` | encoded | `00:81AF` | `07:8229` | Publish task $40. |
| `07:8282` | `AF 81 00` | encoded | `00:81AF` | `07:8281` | Publish task $40. |
| `07:8225` | `68 96` | `00` | `00:9668` | `07:8224` | Bank-zero task pointer. |
| `07:827D` | `68 96` | `00` | `00:9668` | `07:827C` | Bank-zero task pointer. |
| `00:88A9` | `C0 23` | `7E` | `7E:23C0` | `00:88A8` | Default IRQ destination given the retained bank. |
| `06:807A` | `C0 23 7E` | encoded | `7E:23C0` | `00:803E` | Boot IRQ operand. |
| `07:8193` | `9B 81` | `07` | `07:819B` | `07:8190` | Subtract two. |
| `07:8195` | `BC 81` | `07` | `07:81BC` | `07:8190` | Subtract three. |
| `07:8197` | `E4 81` | `07` | `07:81E4` | `07:8190` | Converge on four. |
| `07:8199` | `12 82` | `07` | `07:8212` | `07:8190` | Eight visits then restore. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:88A2

Far bridge.

```asm
; Source    M   X   Instruction       Interpretation
00:88A2   8   8   JSR $88A6         ; Call the shared near service without saving status.
00:88A5   8   8   RTL               ; Return with byte A, B:A=$2381, I and N set, Z clear. C, V, D, DBR, indexes and index width survive.
```

### 00:88A6

Restore the IRQ destination.

```asm
; Source    M   X   Instruction       Interpretation
00:88A6   8   8   REP #$20
00:88A8  16   8   LDA #$23C0
00:88AB  16   8   STA $1FF8         ; Replace only $1FF8/$1FF9. Retaining the boot bank gives $7E:23C0.
00:88AE  16   8   SEP #$20
00:88B0   8   8   LDA #$81
00:88B2   8   8   STA $00C3         ; Set the NMITIMEN shadow to $81.
00:88B5   8   8   JSL $04DA6B       ; Commit with bit seven set.
00:88B9   8   8   SEI               ; Mask IRQ after the hardware store. This instruction does not mask NMI.
00:88BA   8   8   RTS
```

### 04:DA6B

Shared hardware write.

```asm
; Source    M   X   Instruction       Interpretation
04:DA6B   8   8   LDA $00C3
04:DA6E   8   8   ORA #$80
04:DA70   8   8   STA $4200         ; $81 enables NMI and auto joypad read while both timer IRQ bits are clear.
04:DA73   8   8   RTL
```

### 00:803C

Boot supplies the missing bank byte.

```asm
; Source    M   X   Instruction       Interpretation
00:803C   8   8   LDX #$0B
00:803E   8   8   LDA $8075,X       ; DBR=$06. Copy the twelve-byte vector template in descending order.
00:8041   8   8   STA $1FF3,X       ; Includes $1FFA, which neither opening installer modifies.
00:8044   8   8   DEX
00:8045   8   8   BPL $00:803E
```

### 07:8000

Initialize the opening block.

```asm
; Source    M   X   Instruction       Interpretation
07:8000   8   8   LDA #$00
07:8002   8   8   XBA
07:8003   8   8   LDA #$00
07:8005   8   8   TCD               ; D zero.
07:8006   8   8   LDA #$01
07:8008   8   8   STA $4200
07:800B   8   8   STZ $1FDE
07:800E   8   8   LDA $B11A         ; The three ordinary seed bytes at $06:B11A are $20, zero and zero.
07:8011   8   8   STA $0A58
07:8014   8   8   LDA $B11B
07:8017   8   8   STA $0A59
07:801A   8   8   LDA $B11C
07:801D   8   8   STA $0A5A
07:8020   8   8   STZ $0A5C         ; First substep zero.
07:8023   8   8   STZ $0A5B         ; Clear the accumulator that will saturate at $90.
```

### 07:8038

Select the alternate IRQ handler.

```asm
; Source    M   X   Instruction       Interpretation
07:8038   8   8   LDA #$AE
07:803A   8   8   STA $1FF8         ; Install $24AE in two separate stores.
07:803D   8   8   LDA #$24
07:803F   8   8   STA $1FF9
07:8042   8   8   LDA #$FF
07:8044   8   8   STA $4207
07:8047   8   8   STZ $4208
07:804A   8   8   LDA #$20
07:804C   8   8   STA $4209         ; V timer low $20.
07:804F   8   8   STZ $420A
07:8052   8   8   STZ $1FDC
07:8055   8   8   LDA #$31
07:8057   8   8   STA $4200         ; $31 enables both timer tests and auto joypad read.
```

### 07:8077

Initial word seeds after the local clear.

```asm
; Source    M   X   Instruction       Interpretation
07:8077   8   8   JSL $008B78
07:807B   8   8   REP #$20
07:807D  16   8   LDA $B11D
07:8080  16   8   STA $09E9
07:8083  16   8   LDA $B11F
07:8086  16   8   STA $09ED         ; $09ED starts at zero. It is a word even though its address is odd.
```

### 07:80C7

Call the phase step and wait for acknowledgment.

```asm
; Source    M   X   Instruction       Interpretation
07:80C7   8   8   LDA #$01
07:80C9   8   8   STA $0A5E         ; Enable the four-entry dispatch.
07:80CC   8   8   JSR $8367
07:80CF   8   8   JSR $82DA
07:80D2   8   8   JSR $829B
07:80D5   8   8   LDA #$31
07:80D7   8   8   STA $4200         ; Write $31 again before the device request.
07:80DA   8   8   SEI
07:80DB   8   8   LDA #$05
07:80DD   8   8   LDY #$00
07:80DF   8   8   JSL $7E26B2
07:80E3   8   8   CLI
07:80E4   8   8   JSR $839E
07:80E7   8   8   INC $1FDD         ; Set the pending count.
07:80EA   8   8   JSR $8186         ; Exactly one phase advance per admitted outer iteration.
07:80ED   8   8   JSL $008BB4
07:80F1   8   8   JSL $008879
07:80F5   8   8   LDA $1FDD
07:80F8   8   8   BNE $07:80F1      ; A pending count can add more yields, independently of phase time.
07:80FA   8   8   LDA $0A5E
07:80FD   8   8   BNE $07:80CC      ; A cleared enable byte exits the loop.
```

### 07:8186

Phase selector.

```asm
; Source    M   X   Instruction       Interpretation
07:8186   8   8   LDA $0A5E
07:8189   8   8   BEQ $07:81B0      ; Disabled enters the ordinary $81B0 path directly.
07:818B   8   8   LDA $0A5C
07:818E   8   8   ASL A             ; Double the byte index.
07:818F   8   8   TAX
07:8190   8   8   JMP ($8193,X)     ; Program bank seven directory.
```

### 07:819B

Substep zero.

```asm
; Source    M   X   Instruction       Interpretation
07:819B   8   8   REP #$20
07:819D  16   8   DEC $09ED
07:81A0  16   8   DEC $09ED         ; Subtract two per visit.
07:81A3  16   8   LDA $09ED
07:81A6  16   8   CMP #$FFF0        ; From zero, reach $FFF0 on visit eight.
07:81A9  16   8   SEP #$20
07:81AB   8   8   BNE $07:81B0
07:81AD   8   8   INC $0A5C         ; Advance to one.
07:81B0   8   8   LDA $0A5A
07:81B3   8   8   CLC
07:81B4   8   8   ADC #$08
07:81B6   8   8   STA $0A5A         ; The third parameter gains eight on every visit.
07:81B9   8   8   JMP $828B         ; One additional ramp step.
```

### 07:81BC

Substep one.

```asm
; Source    M   X   Instruction       Interpretation
07:81BC   8   8   JSR $828B
07:81BF   8   8   JSR $828B         ; Two ramp steps.
07:81C2   8   8   LDA $0A5A
07:81C5   8   8   CLC
07:81C6   8   8   ADC #$08
07:81C8   8   8   STA $0A5A         ; Add eight to the byte.
07:81CB   8   8   REP #$20
07:81CD  16   8   DEC $09ED
07:81D0  16   8   DEC $09ED
07:81D3  16   8   DEC $09ED         ; Subtract three from the word.
07:81D6  16   8   LDA $09ED
07:81D9  16   8   CMP #$FFB1        ; Another 21 visits reach $FFB1 on overall visit 29.
07:81DC  16   8   SEP #$20
07:81DE   8   8   BNE $07:81E3
07:81E0   8   8   INC $0A5C
07:81E3   8   8   RTS
```

### 07:81E4

Substep two, first part.

```asm
; Source    M   X   Instruction       Interpretation
07:81E4   8   8   JSR $828B
07:81E7   8   8   JSR $828B
07:81EA   8   8   LDA $0A5A
07:81ED   8   8   AND #$7F          ; Test just seven low bits.
07:81EF   8   8   BEQ $07:81FB
07:81F1   8   8   LDA $0A5A
07:81F4   8   8   CLC
07:81F5   8   8   ADC #$08
07:81F7   8   8   STA $0A5A         ; $E8 reaches zero after three increments of eight.
07:81FA   8   8   RTS
```

### 07:81FB

Substep two, second part.

```asm
; Source    M   X   Instruction       Interpretation
07:81FB   8   8   LDA $0A58
07:81FE   8   8   CMP #$04
07:8200   8   8   BEQ $07:8209      ; Test before subtracting. Seven decrements from 32 reach four.
07:8202   8   8   SEC
07:8203   8   8   SBC #$04
07:8205   8   8   STA $0A58         ; No phase change until the following visit.
07:8208   8   8   RTS
```

### 07:8209

Substep two, last visit.

```asm
; Source    M   X   Instruction       Interpretation
07:8209   8   8   LDA #$08
07:820B   8   8   STA $0A5D         ; Seed eight on overall visit 40.
07:820E   8   8   INC $0A5C         ; Advance to three.
07:8211   8   8   RTS
```

### 07:828B

Ramp helper.

```asm
; Source    M   X   Instruction       Interpretation
07:828B   8   8   CLC
07:828C   8   8   LDA $0A5B
07:828F   8   8   ADC #$02          ; Increment by two.
07:8291   8   8   CMP #$90
07:8293   8   8   BCC $07:8297
07:8295   8   8   LDA #$90          ; Clamp at $90 for the observed range.
07:8297   8   8   STA $0A5B
07:829A   8   8   RTS
```

### 07:8212

Substep three.

```asm
; Source    M   X   Instruction       Interpretation
07:8212   8   8   DEC $0A5D         ; Predecrement the byte. An incoming zero wraps to $FF.
07:8215   8   8   BNE $07:8232
07:8217   8   8   STZ $1FDD         ; On expiry clear the pending byte.
07:821A   8   8   JSL $0088A2       ; Call the restoring bridge.
07:821E   8   8   JSL $04DA6B       ; Write $81 again while I is already set.
07:8222   8   8   REP #$20          ; A word pointer follows.
07:8224  16   8   LDA #$9668
07:8227  16   8   LDX #$10
07:8229  16   8   JSL $0081AF       ; Register task $40 with entry $00:9668.
07:822D  16   8   SEP #$20
07:822F   8   8   STZ $0A5E         ; Clear the gate only after registration.
07:8232   8   8   RTS
```

### 07:826A

Second identical completion body. No caller in the four-entry directory.

```asm
; Source    M   X   Instruction       Interpretation
07:826A   8   8   DEC $0A5D         ; Predecrement the byte. An incoming zero wraps to $FF.
07:826D   8   8   BNE $07:828A
07:826F   8   8   STZ $1FDD         ; On expiry clear the pending byte.
07:8272   8   8   JSL $0088A2       ; Call the restoring bridge.
07:8276   8   8   JSL $04DA6B       ; Write $81 again while I is already set.
07:827A   8   8   REP #$20          ; A word pointer follows.
07:827C  16   8   LDA #$9668
07:827F  16   8   LDX #$10
07:8281  16   8   JSL $0081AF       ; Register task $40 with entry $00:9668.
07:8285  16   8   SEP #$20
07:8287   8   8   STZ $0A5E         ; Clear the gate only after registration.
07:828A   8   8   RTS
```

### 00:81AF

Publish through the task installer.

```asm
; Source    M   X   Instruction       Interpretation
00:81AF  16   8   PHD
00:81B0  16   8   PEA $0000
00:81B3  16   8   PLD               ; D zero temporarily.
00:81B4  16   8   JSR $81A3         ; X=$10, hence pointer at $42 and status at $40.
00:81B7  16   8   PLD
00:81B8  16   8   RTL
```

### 00:81A3

Publish pointer before status.

```asm
; Source    M   X   Instruction       Interpretation
00:81A3  16   8   PHP
00:81A4  16   8   REP #$20
00:81A6  16   8   STA $32,X         ; Write $9668.
00:81A8  16   8   LDA #$0101
00:81AB  16   8   STA $30,X         ; Next write $0101.
00:81AD  16   8   PLP
```

### 00:81AE

Task installer return.

```asm
; Source    M   X   Instruction       Interpretation
00:81AE  16   8   RTS               ; Word A=$0101.
```

### 07:815B

Later return after actor $07 signals completion.

```asm
; Source    M   X   Instruction       Interpretation
07:815B   8   8   LDA $0D55
07:815E   8   8   BEQ $07:814F      ; A zero signal repeats the enclosing poll.
07:8160   8   8   LDA #$7E
07:8162   8   8   STA $0A5F         ; Seed 126 only when the signal is set.
07:8165   8   8   JSL $008879       ; One cooperative yield and Start test per visit. A Start escape can redirect control before decrement.
07:8169   8   8   DEC $0A5F
07:816C   8   8   BNE $07:8165      ; Loop until the countdown is exhausted.
07:816E   8   8   STZ $0038
07:8171   8   8   LDA #$04
07:8173   8   8   STA $0039
07:8176   8   8   LDA #$04
07:8178   8   8   STA $003A         ; The parent now has mode bytes zero, four, four.
07:817B   8   8   STZ $003B
07:817E   8   8   STZ $003C
07:8181   8   8   JSL $0088A2       ; The final long call does not repeat $04:DA6B or register another task.
07:8185   8   8   RTL
```

### 00:8879

Ordinary wait or Start escape from inside the countdown.

```asm
; Source    M   X   Instruction       Interpretation
00:8879   8   8   LDA #$01
00:887B   8   8   JSR $816E         ; Yield for one task visit.
00:887E   8   8   LDA $AD
00:8880   8   8   BIT #$10
00:8882   8   8   BEQ $00:88A1      ; With no Start edge return normally.
00:8884   8   8   JSR $88CF
00:8887   8   8   JSR $88A6         ; A Start edge uses the near service directly. The existing delay review follows the stack switch.
```

## Sources

- `docs/parity/native-code/x3/x3-actor-07.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-shared-008669.md`
- `docs/parity/native-code/x3/x3-shared-00816e.md`
- `docs/parity/native-code/x3/x3-shared-0087d7.md`
- `docs/parity/native-code/x3/x3-interrupts.md`
- `XSharp/Engine/Demos/X3StageOpening.cs`
- `XSharp/Engine/Demos/DemoController.cs`

## Open questions

- Regression. Execute the boot copies, the original opening seed writes and then 48 isolated calls to $07:8186. Check the visit numbers 8, 29, 40 and 48 and the task word after both writes to $4200. Compare a separate 126-yield no-Start path and an artificial non-$7E bank to prove the untouched byte.
- DemoController.X3Opening is conditioned on the imported READY state, while X3StageOpening.ReadRemaining admits a stage-five checkpoint-zero handoff. Those counters do not describe this pre-game phase or its alternate interrupt vector. Compare admitted visits, interrupt acknowledgments and cooperative yields independently.
- The four-entry directory reaches $07:8212. The separate completion body at $07:826A has identical CPU effects on direct entry. No live use of the latter is established. The tests omit device timing and Start-driven stack replacement.
