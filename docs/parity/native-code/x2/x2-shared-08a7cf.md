# X2 — Turn on the grounded stored-shot handoff and preserve phase on interruption

Entry `$08:A7CF` at file offset `$0427CF` in the unheadered image. X2 USA, D=$09D8, DBR=$06, M8 X8, binary arithmetic. Continue x2-buster-storage around the two ground allocation sites. Action $4A enters at $08:A7BA, action $4C at $08:A834. Each takes the even step in +$03. The two indirect jumps are repeated here to bind the remaining near words. Step zero installs the requested phase then immediately runs step two. An unbuffered second action has a distinct script. At both active steps a Jump edge wins over lost support and both precede the emission marker.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player at D | +$03 | 1 | Even action step. Zero enters, 2 resumes and 4 immediately returns. | `08:A7D1`, `08:A841` |
| Player at D | +$0F | 1 | Marker and phase. Bit 7 ends, bit 6 enables emission in the adjacent code, bit 4 allows chaining. | `08:A814`, `08:A826`, `08:A88F`, `08:AD75` |
| Player at D | +$1C | 2 | Signed vertical speed in 1/256 pixels. Cleared after preparation on loss of support. | `08:A7F6`, `08:A7F8`, `08:A871`, `08:A873`, `08:AD88` |
| Player at D | +$1E | 1 | Vertical movement parameter assigned during the jump setup. | `08:AD81` |
| Player at D | +$2F | 1 | Movement counter assigned on both transitions. | `08:AD7D` |
| Player at D | +$3B | 1 | Fresh buttons. Jump is bit 7 and the first dispatcher tests bit 6 for fire. | `08:A7E1`, `08:A85C` |
| Player at D | +$5E | 1 | Support bit 2. The earlier jump edge can bypass this read. | `08:A7ED`, `08:A868` |
| Player at D | +$7E | 1 | Bit 0 marks the stored arm action. Both terminal paths clear it via $08:B0A7. | `08:A7D5`, `08:A845`, `08:A82A`, `08:A893` |
| Player at D | +$87 | 1 | Bit 1 buffers the second stock while action $4A runs. Consumed at $4C entry. | `08:A81A`, `08:A84B`, `08:A84F` |
| Player at D | +$90 | 1 | Phase offset transferred across a ground/air change and consumed on selector installation. | `08:A7DA`, `08:A7DF`, `08:A855`, `08:A85A`, `08:AD79` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `08:A7C9` | `CF A7` | `08` | `08:A7CF` | `08:A7C6` | First step zero |
| `08:A7CD` | `33 A8` | `08` | `08:A833` | `08:A7C6` | First step four |
| `08:A839` | `3F A8` | `08` | `08:A83F` | `08:A836` | Second step zero |
| `08:A83D` | `9C A8` | `08` | `08:A89C` | `08:A836` | Second step four |
| `08:A7DD` | `5A C6` | `08` | `08:C65A` | `08:A7DC` | Install the record using the player sheet. |
| `08:A7E8` | `75 AD` | `08` | `08:AD75` | `08:A7E7` | Preserve phase, install vertical impulse and ordinary air speed. |
| `08:A7EB` | `B2 BA` | `08` | `08:BAB2` | `08:A7EA` | Request $4E step zero without an airborne motion pass. |
| `08:A7F4` | `75 AD` | `08` | `08:AD75` | `08:A7F3` | Take the same preparation path as Jump. |
| `08:A7FB` | `B2 BA` | `08` | `08:BAB2` | `08:A7FA` | Request first airborne action $4E. |
| `08:A821` | `6A B9` | `08` | `08:B96A` | `08:A820` | Latch held direction in +$69, with Left taking priority. |
| `08:A824` | `AB BA` | `08` | `08:BAAB` | `08:A823` | Select action $4C step zero. Leave the buffer for its entry. |
| `08:A82B` | `A7 B0` | `08` | `08:B0A7` | `08:A82A` | Clear bit 0 of +$7E. |
| `08:A82E` | `B4 B9` | `08` | `08:B9B4` | `08:A82D` | Request idle. |
| `08:A831` | `5F C6` | `08` | `08:C65F` | `08:A830` | Decrement the script timer and replace an expired record. |
| `08:A858` | `5A C6` | `08` | `08:C65A` | `08:A857` | Install the selected record. |
| `08:A863` | `75 AD` | `08` | `08:AD75` | `08:A862` | Preserve phase and prepare the jump. |
| `08:A866` | `B9 BA` | `08` | `08:BAB9` | `08:A865` | Request airborne second action $50. |
| `08:A86F` | `75 AD` | `08` | `08:AD75` | `08:A86E` | Preserve the active phase before replacing the action. |
| `08:A876` | `B9 BA` | `08` | `08:BAB9` | `08:A875` | Request $50 step zero. |
| `08:A894` | `A7 B0` | `08` | `08:B0A7` | `08:A893` | Clear just the active bit. |
| `08:A897` | `B4 B9` | `08` | `08:B9B4` | `08:A896` | Request idle even after a missed emission. |
| `08:A89A` | `5F C6` | `08` | `08:C65F` | `08:A899` | Decrement duration or install the next record. |
| `08:AD8D` | `69 C6` | `08` | `08:C669` | `08:AD8C` | Set horizontal speed +$5C to $0178 and return to the caller. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 08:A7C6

First ground table, with the fire edge already latched

```asm
; Source    M   X   Instruction       Interpretation
08:A7C6   8   8   JMP ($A7C9,X)     ; X is +$03. x2-buster-storage verifies the middle word at $08:A7CB.
```

### 08:A7CF

First pose installation and immediate jump gate

```asm
; Source    M   X   Instruction       Interpretation
08:A7CF   8   8   LDA #$02          ; Switch to the running step.
08:A7D1   8   8   STA $03
08:A7D3   8   8   LDA #$01
08:A7D5   8   8   TSB $7E           ; Set the active bit without replacing the other bits.
08:A7D7   8   8   LDA #$29          ; Base selector $29.
08:A7D9   8   8   CLC
08:A7DA   8   8   ADC $90           ; Add the saved phase in byte arithmetic.
08:A7DC   8   8   JSR $C65A         ; Install the record using the player sheet.
08:A7DF   8   8   STZ $90           ; Consume the saved phase.
08:A7E1   8   8   LDA $3B           ; Read pressed edges on entry and each running visit.
08:A7E3   8   8   BIT #$80
08:A7E5   8   8   BEQ $08:A7ED      ; No Jump edge goes to the floor test.
08:A7E7   8   8   JSR $AD75         ; Preserve phase, install vertical impulse and ordinary air speed.
08:A7EA   8   8   JMP $BAB2         ; Request $4E step zero without an airborne motion pass.
```

### 08:A7ED

First support decision

```asm
; Source    M   X   Instruction       Interpretation
08:A7ED   8   8   LDA $5E           ; Read previous support.
08:A7EF   8   8   BIT #$04
08:A7F1   8   8   BNE $08:A7FD      ; Grounded goes to the first marker test in x2-buster-storage.
08:A7F3   8   8   JSR $AD75         ; Take the same preparation path as Jump.
08:A7F6   8   8   STZ $1C           ; Clear both bytes of the new impulse only on this path.
08:A7F8   8   8   STZ $1D
08:A7FA   8   8   JMP $BAB2         ; Request first airborne action $4E.
```

### 08:A814

Read the buffer before the first end flag

```asm
; Source    M   X   Instruction       Interpretation
08:A814   8   8   LDA $0F           ; Merge marker-clear, allocation failure and success.
08:A816   8   8   BIT #$10
08:A818   8   8   BEQ $08:A826      ; Bit 4 clear bypasses the second-action request.
08:A81A   8   8   LDA $87           ; Test buffered fire separately from the new edge.
08:A81C   8   8   BIT #$02
08:A81E   8   8   BEQ $08:A826      ; No request lets the sign bit end this action.
08:A820   8   8   JSR $B96A         ; Latch held direction in +$69, with Left taking priority.
08:A823   8   8   JMP $BAAB         ; Select action $4C step zero. Leave the buffer for its entry.
```

### 08:A826

First terminal marker without handoff

```asm
; Source    M   X   Instruction       Interpretation
08:A826   8   8   LDA $0F           ; Reload the marker after possible buffer tests.
08:A828   8   8   BPL $08:A830      ; A nonnegative value allows one advance.
08:A82A   8   8   JSR $B0A7         ; Clear bit 0 of +$7E.
08:A82D   8   8   JMP $B9B4         ; Request idle.
```

### 08:A830

First script advance

```asm
; Source    M   X   Instruction       Interpretation
08:A830   8   8   JMP $C65F         ; Decrement the script timer and replace an expired record.
```

### 08:A833

First reserved return

```asm
; Source    M   X   Instruction       Interpretation
08:A833   8   8   RTS               ; Step four returns directly.
```

### 08:A836

Second ground table

```asm
; Source    M   X   Instruction       Interpretation
08:A836   8   8   JMP ($A839,X)     ; X is +$03. x2-buster-storage verifies the middle word at $08:A83B.
```

### 08:A83F

Choose the second script and test Jump

```asm
; Source    M   X   Instruction       Interpretation
08:A83F   8   8   LDA #$02          ; The running step is 2 here too.
08:A841   8   8   STA $03
08:A843   8   8   LDA #$01
08:A845   8   8   TSB $7E           ; Leave the active bit set across a buffered handoff.
08:A847   8   8   LDX #$2F          ; Default selector $2F for a separate request.
08:A849   8   8   LDA #$02
08:A84B   8   8   BIT $87
08:A84D   8   8   BEQ $08:A853      ; Without bit 1, keep the default selector.
08:A84F   8   8   TRB $87           ; Consume only the buffered bit.
08:A851   8   8   LDX #$23          ; The chained script starts at selector $23.
08:A853   8   8   TXA
08:A854   8   8   CLC
08:A855   8   8   ADC $90           ; Apply the phase with carry initially clear.
08:A857   8   8   JSR $C65A         ; Install the selected record.
08:A85A   8   8   STZ $90           ; Consume the phase before testing the Jump edge.
08:A85C   8   8   LDA $3B
08:A85E   8   8   BIT #$80
08:A860   8   8   BEQ $08:A868      ; Without Jump check the floor first.
08:A862   8   8   JSR $AD75         ; Preserve phase and prepare the jump.
08:A865   8   8   JMP $BAB9         ; Request airborne second action $50.
```

### 08:A868

Second support decision

```asm
; Source    M   X   Instruction       Interpretation
08:A868   8   8   LDA $5E           ; Test previous support.
08:A86A   8   8   BIT #$04
08:A86C   8   8   BNE $08:A878      ; With support continue at the second marker test.
08:A86E   8   8   JSR $AD75         ; Preserve the active phase before replacing the action.
08:A871   8   8   STZ $1C           ; Remove the impulse on support loss.
08:A873   8   8   STZ $1D
08:A875   8   8   JMP $BAB9         ; Request $50 step zero.
```

### 08:A88F

Second terminal condition

```asm
; Source    M   X   Instruction       Interpretation
08:A88F   8   8   LDA $0F           ; Reload the marker after the allocator can change A, N and Z.
08:A891   8   8   BPL $08:A899      ; Advance only for a nonnegative marker.
08:A893   8   8   JSR $B0A7         ; Clear just the active bit.
08:A896   8   8   JMP $B9B4         ; Request idle even after a missed emission.
```

### 08:A899

Second script advance

```asm
; Source    M   X   Instruction       Interpretation
08:A899   8   8   JMP $C65F         ; Decrement duration or install the next record.
```

### 08:A89C

Second reserved return

```asm
; Source    M   X   Instruction       Interpretation
08:A89C   8   8   RTS               ; Step four returns directly.
```

### 08:AD75

Common ground-to-air preparation

```asm
; Source    M   X   Instruction       Interpretation
08:AD75   8   8   LDA $0F           ; Read the current record flags before replacing the action.
08:AD77   8   8   AND #$07          ; Carry the three low bits into the next selector.
08:AD79   8   8   STA $90           ; Save phase for the airborne entry.
08:AD7B   8   8   LDA #$08
08:AD7D   8   8   STA $2F           ; Write eight to the movement counter.
08:AD7F   8   8   LDA #$40
08:AD81   8   8   STA $1E           ; Set the vertical movement parameter to $40.
08:AD83   8   8   REP #$20          ; Widen only the accumulator.
08:AD85  16   8   LDA #$0553
08:AD88  16   8   STA $1C           ; Positive $0553 is upward in native coordinates.
08:AD8A  16   8   SEP #$20
08:AD8C   8   8   JMP $C669         ; Set horizontal speed +$5C to $0178 and return to the caller.
```

## Sources

- `docs/parity/native-code/x2/x2-player-states.md`
- `docs/parity/native-code/x2/x2-buster-storage.md`
- `docs/parity/native-code/x2/x2-service-08c690.md`
- `docs/parity/native-code/x2/x2-service-08beb3.md`
- `docs/parity/native-code/x2/x2-air-dash.md`
- `docs/parity/native-code/x2/x2-service-08b9c8.md`
- `XSharp/Engine/Players/SnesArmFiringControl.cs`
- `XSharp/Engine/Entities/PlayerArmFiring.cs`
- `XSharp/Engine/Entities/PlayerBusterCharge.cs`
- `XSharp/Engine/Entities/Player.cs`
- `XSharp.Tests/PlayerArmFiringTests.cs`
- `XSharp.Tests/PlayerX2ArmFiringTests.cs`
- `XSharp/Engine/PlayerX2ArmBuster.cs`
- `tools/parity/native_buffer_turn.py`
- `tools/parity/test_native_buffer_turn.py`
- `tools/parity/test_x2_crab_rematch.py`
- `tools/parity/test_x2_bank01_buster.py`
- `tools/parity/test_x2_bank08_stored_ground.py`

## Open questions

- Run arm_ground_samples at X2 stage 12, checkpoint zero. Allow 40 neutral gameplay visits, set $1FD0=2, hold Y for 141 or 201 visits and call the first release r0. Give one new Y edge on r2. At (128,943) the player has both stocks at level 1 or 2. Marker $42 at the end of r6 produces weapon $01 or $03 with pose $52 at (152,940) on r7. Only +$8E clears. The active script reaches $95 at the end of r15.
- At r16 bit 4 plus the buffer wins over the negative end flag. $08:A820 reads held Left then Right through $08:B96A. With Left only now, +$69 and the orientation bit +$11 & $40 both change from $40 to zero. A one-visit Left on r15 or r17 preserves $40. The r16 handoff leaves action $4C step zero, old image and +$87 bit 1 set. The next visit consumes the buffer and shows image 87. On r24 the $1D shot with pose $5E and its two additional slots appear at X=104,96,112 after the turn and 152,144,160 without it, Y=940,961,919. Only +$8F is consumed here. Marker $85 on r41 exits to idle at r42.
- Move the Y edge to r16 and Left to that same visit. Buffering still works because $08:A7C2 precedes dispatch. On an edge delayed until r17 with Left only on r16, r16 exits to idle. Action $4C starts without buffering on r17 with image 86. Marker $43 on r25 emits on r26. Marker $86 on r43 exits on r44. The counts refer to gameplay visits with presentation queues drained explicitly. No VBlank, collision of the shot with an enemy or live controller latency was measured.
- Direct dispatch checks with +$0F=$42 show the priority even without floor support. A Jump edge leaves +$1C=$0553, otherwise the unsupported case clears that word. Both preserve phase 2 in +$90 and leave the stocks untouched. All nine weapon slot high bytes occupied at the emission visit leave the stock untouched and the animation advances. Freeing the first slot on the next visit yields no retry before idle. With X still wide after a failed reservation, $08:A814 or $08:A88F and the advancing tail can execute M8 X16. The listing shows the common M8 X8 path, with identical operand lengths. The bare step-four returns are synthetic dispatch controls. No producer is established.
- SnesArmFiringControl.Step implements the buffered handoff and defers entry. In the reviewed PlayerArmFiring.AdvanceNativeArmFiring, DeferredMotion passes the existing Direction to SetState and returns. Player.cs also returns after UpdateNativeArmFiringControl. In native-buffer-turn, six matched runs on .NET 9 agree on the two stock clocks, player position, active actions, launch visits, poses and launch Y. Three diverge when Left coincides with a buffered handoff. Facing first differs at r16 and remains different through r44. At r24 the managed purple root has X=152 and the native one X=104. Inspect the direction latch on that path before changing offsets. The managed fixture uses a translated flat floor and player ticks. The weapon instances are observed at creation without independent updates.
