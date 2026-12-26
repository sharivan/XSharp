# X2 — Zero idle decision, global alignment and byte-sized horizontal thresholds

Entry `$29:BD94` at file offset `$14BD94` in the unheadered image. The mode-two table word at $29:BD7F sends action zero to $29:BD8B. Its two entries at $29:BD90 select initialization or the active countdown. D points to the actor, DBR=$06 and registers enter and leave in byte mode. Initialization sets the counter to eight and immediately tests for a guard. A global clock divisible by 32, nonzero $0A0D and ground bit two take priority over decrement. Otherwise, on expiration, the sign after comparing actor Y minus player Y against 40 chooses the distance table. $29:C620 computes the magnitude in word A and narrows A before returning. Every horizontal threshold therefore sees the low byte.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor at D | +$02 | 1 | Combat action committed once after selection. | `29:BE00` |
| Actor at D | +$03 | 1 | Countdown step or destination step for the high target. | `29:BD96`, `29:BDBB`, `29:BDC5`, `29:BDDF` |
| Actor at D | +$05 | 2 | Body X before horizontal subtraction. | `29:C622` |
| Actor at D | +$08 | 2 | Body Y before vertical subtraction. | `29:BDC9` |
| Actor at D | +$11 | 1 | Facing is toggled if the direction helper returns clear carry. | `29:BE11`, `29:BE15` |
| Actor at D | +$20 | 2 | Normal receiver descriptor $06:DC7F. | `29:BE07` |
| Actor at D | +$33 | 1 | Eight active idle visits unless interrupted. | `29:BDA6`, `29:BDC1` |
| Low WRAM | $09CC | 1 | Global tick modulo 32. | `29:BDA8` |
| Low WRAM | $09DD | 2 | Player X. | `29:C625` |
| Low WRAM | $09E0 | 2 | Player Y. | `29:BDCC` |
| Low WRAM | $0A03 | 1 | Player floor support bit. | `29:BDB4` |
| Low WRAM | $0A0D | 1 | Any nonzero value can trigger a grounded interruption. | `29:BDAF` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `29:BD9B` | `90 C6 08` | encoded | `08:C690` | `29:BD9A` | Select the idle pose. |
| `29:BDD7` | `20 C6` | `29` | `29:C620` | `29:BDD6` | Compute horizontal magnitude. |
| `29:BDE4` | `90 C6 08` | encoded | `08:C690` | `29:BDE3` | Install it immediately. |
| `29:BDEC` | `20 C6` | `29` | `29:C620` | `29:BDEB` | Compute horizontal magnitude. |
| `29:BE0C` | `25 F6 08` | encoded | `08:F625` | `29:BE0B` | Check whether the current facing is appropriate. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 29:BD94

Step zero enters step two in the same visit and tests guard priority

```asm
; Source    M   X   Instruction       Interpretation
29:BD94   8   8   LDA #$02          ; Select the active timer step.
29:BD96   8   8   STA $03           ; Publish it.
29:BD98   8   8   LDA #$09          ; Load pose nine.
29:BD9A   8   8   JSL $08C690       ; Select the idle pose.
29:BD9E   8   8   LDA #$00          ; Load zero.
29:BDA0   8   8   STA $7FCD90       ; Clear the previous active effect.
29:BDA4   8   8   LDA #$08          ; Load eight.
29:BDA6   8   8   STA $33           ; Arm the countdown.
29:BDA8   8   8   LDA $09CC         ; Read the global tick. This is also the recurring entry.
29:BDAB   8   8   AND #$1F          ; Isolate five low bits.
29:BDAD   8   8   BNE $29:BDC1      ; Outside a 32-visit boundary, count down.
29:BDAF   8   8   LDA $0A0D         ; Read the player signal.
29:BDB2   8   8   BEQ $29:BDC1      ; Zero does not interrupt.
29:BDB4   8   8   LDA $0A03         ; Read player contacts.
29:BDB7   8   8   AND #$04          ; Test floor support.
29:BDB9   8   8   BEQ $29:BDC1      ; A clear bit also declines the interrupt.
29:BDBB   8   8   STZ $03           ; Reset the local step.
29:BDBD   8   8   LDA #$0A          ; Select action ten.
29:BDBF   8   8   BRA $29:BE00      ; Skip the timer and distance decisions.
```

### 29:BDC1

On expiry separate the high target, optionally skipping its approach

```asm
; Source    M   X   Instruction       Interpretation
29:BDC1   8   8   DEC $33           ; Consume one of eight visits.
29:BDC3   8   8   BNE $29:BE17      ; A positive remainder enters the common health and animation tail.
29:BDC5   8   8   STZ $03           ; Reset the next action's step.
29:BDC7   8   8   REP #$20          ; Widen A for Y.
29:BDC9  16   8   LDA $08           ; Load body Y.
29:BDCB  16   8   SEC               ; Set carry before subtraction.
29:BDCC  16   8   SBC $09E0         ; Subtract player Y.
29:BDCF  16   8   CMP #$0028        ; Compare the vertical displacement with 40.
29:BDD2  16   8   SEP #$20          ; Narrow A while preserving N.
29:BDD4   8   8   BMI $29:BDEB      ; A negative comparison selects the lower-target distance table.
29:BDD6   8   8   JSR $C620         ; Compute horizontal magnitude.
29:BDD9   8   8   CMP #$20          ; Compare its low byte with 32.
29:BDDB   8   8   BCS $29:BDE7      ; Larger or equal starts from step zero.
29:BDDD   8   8   LDA #$06          ; For a closer target select step six.
29:BDDF   8   8   STA $03           ; Publish the step.
29:BDE1   8   8   LDA #$08          ; Use pose eight.
29:BDE3   8   8   JSL $08C690       ; Install it immediately.
29:BDE7   8   8   LDA #$08          ; Select action eight.
29:BDE9   8   8   BRA $29:BE00      ; Join the facing setup.
```

### 29:BDEB

Near band on the lower-target branch

```asm
; Source    M   X   Instruction       Interpretation
29:BDEB   8   8   JSR $C620         ; Compute horizontal magnitude.
29:BDEE   8   8   CMP #$60          ; Compare its low byte with 96.
29:BDF0   8   8   BCS $29:BDFE      ; The far band selects four.
29:BDF2   8   8   CMP #$30          ; Compare with 48.
29:BDF4   8   8   BCS $29:BDFA      ; The middle band selects two.
29:BDF6   8   8   LDA #$06          ; The close band selects six.
29:BDF8   8   8   BRA $29:BE00      ; Join the facing setup.
```

### 29:BDFA

Middle band

```asm
; Source    M   X   Instruction       Interpretation
29:BDFA   8   8   LDA #$02          ; Select action two.
29:BDFC   8   8   BRA $29:BE00      ; Join the facing setup.
```

### 29:BDFE

Far band and common descriptor and facing setup

```asm
; Source    M   X   Instruction       Interpretation
29:BDFE   8   8   LDA #$04          ; Select action four.
29:BE00   8   8   STA $02           ; Commit the chosen action.
29:BE02   8   8   REP #$20          ; Widen A for the descriptor.
29:BE04  16   8   LDA #$DC7F        ; Load the normal descriptor in bank $06.
29:BE07  16   8   STA $20           ; Install it.
29:BE09  16   8   SEP #$20          ; Return to byte A.
29:BE0B   8   8   JSL $08F625       ; Check whether the current facing is appropriate.
29:BE0F   8   8   BCS $29:BE17      ; Keep it on carry.
29:BE11   8   8   LDA $11           ; Read attributes.
29:BE13   8   8   EOR #$40          ; Toggle facing.
29:BE15   8   8   STA $11           ; Save before the shared health and animation tail.
```

### 29:C620

Word horizontal magnitude returned with byte A

```asm
; Source    M   X   Instruction       Interpretation
29:C620   8   8   REP #$20          ; Use word A.
29:C622  16   8   LDA $05           ; Load actor X.
29:C624  16   8   SEC               ; Set carry.
29:C625  16   8   SBC $09DD         ; Subtract player X.
29:C628  16   8   BPL $29:C62E      ; A nonnegative difference needs no negation.
29:C62A  16   8   EOR #$FFFF        ; Complement the negative difference.
29:C62D  16   8   INC A             ; Add one for two's complement magnitude.
29:C62E  16   8   SEP #$20          ; Return to byte A with high byte retained in B.
29:C630   8   8   RTS               ; Return to the threshold comparison.
```

## Sources

- `docs/bosses/X2.md`
- `XSharp.Bosses.X2/Module.cs`
- `docs/parity/native-code/x2/x2-shared-298083.md`
- `docs/parity/native-code/x2/x2-shared-29c7a7.md`
- `docs/parity/native-code/x2/x2-pool-f653-3f.md`
- `docs/parity/native-code/x2/x2-pool-fa37-2e.md`
- `docs/parity/native-code/x2/x2-service-08c690.md`
- `tools/parity/test_x2_bank29_fortress.py`

## Open questions

- With an ordinary room displacement and the player less than 40 pixels above the actor, absolute X distance 0..47 selects action six, 48..95 selects two and 96..255 selects four. At least 40 above selects eight. Here distance below 32 enters directly at step six with pose eight. The other distances start that action at step zero. The sign tests are literal N tests and do not correct for signed overflow.
- At global tick 32 and grounded, a nonzero player signal selects action ten before consuming the initial eight. Tick 31, no signal or no ground leaves seven. Controls check both sides of equality in Y, horizontal 31/32, 47/48 and 95/96 and facing at X equality. Artificial separations of 256, 287 and 288 isolate byte truncation. They do not establish that these separations occur during play.
- The action table at $29:BD7F points in order to $BD8B, $BE28, $BE7D, $BEDB, $BFA8 and $C0A1. In this revision the engine has no $68 assignment. A future controller needs the global tick and the player's actual signal to model the interruption. The full effect of user input on that signal is outside this test.
