# X2 — Neo Sigma wall contact, reversal and landing redispatch

Entry `$2A:E3D7` at file offset `$1563D7` in the unheadered image. Type 3 ID $67 chooses action eight through $2A:E1DF. Its eight near jumps at $E38C include the initial side flight at offset two, the wall pose at four and the landing pose at fourteen. D addresses the 64-byte actor, DBR=$06, A8 and X8. After $00:D919 advances the position, $08:CD5E corrects terrain contact. Any nonzero +$2B triggers pose seven and flips bit six of +$11. The signed X speed stays unchanged until the pose marker is negative. Only then does word EOR followed by INC negate it modulo 65536 and reload vertical speed $0380. A negative landing marker later clears both dispatch offsets. The caller loops while +$03 is zero, so a new decision can occur before either contact check on the same scan.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor at D | +$02 | 1 | Action eight clears to the decision selector. | `2A:E4E5` |
| Actor at D | +$03 | 1 | Substep four waits for wall reversal. Zero after landing permits the decision loop. | `2A:E3F7`, `2A:E4E7` |
| Actor at D | +$0F | 1 | Signed pose marker. | `2A:E3FE`, `2A:E4E1` |
| Actor at D | +$11 | 1 | Display flags with bit six horizontal facing. | `2A:E3E9`, `2A:E3ED` |
| Actor at D | +$1A | 2 | X speed in units of 1/256 pixel. | `2A:E404`, `2A:E40A` |
| Actor at D | +$1C | 2 | Y speed, positive upward. | `2A:E40F` |
| Actor at D | +$2B | 1 | Terrain result tested as a full byte on the first flight. | `2A:E3DF` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `2A:E3D8` | `19 D9 00` | encoded | `00:D919` | `2A:E3D7` | Integrate the current speeds and acceleration. |
| `2A:E3DC` | `5E CD 08` | encoded | `08:CD5E` | `2A:E3DB` | Apply terrain correction using the active shape. |
| `2A:E3E6` | `90 C6 08` | encoded | `08:C690` | `2A:E3E5` | Initialize the wall pose before changing facing. |
| `2A:E3F2` | `1E 85 00` | encoded | `00:851E` | `2A:E3F1` | Submit the command. |
| `2A:E3FB` | `73 C6 08` | encoded | `08:C673` | `2A:E3FA` | Advance the current pose. |
| `2A:E416` | `90 C6 08` | encoded | `08:C690` | `2A:E415` | Initialize it before the $E419 timer setup. |
| `2A:E4DE` | `73 C6 08` | encoded | `08:C673` | `2A:E4DD` | Advance the landing pose. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 2A:E3D7

Move first and enter the wall pose on any contact result

```asm
; Source    M   X   Instruction       Interpretation
2A:E3D7   8   8   JSL $00D919       ; Integrate the current speeds and acceleration.
2A:E3DB   8   8   JSL $08CD5E       ; Apply terrain correction using the active shape.
2A:E3DF   8   8   LDA $2B           ; Read the full result byte.
2A:E3E1   8   8   BEQ $2A:E3F9      ; A zero leaves substep two moving.
2A:E3E3   8   8   LDA #$07          ; Request pose seven.
2A:E3E5   8   8   JSL $08C690       ; Initialize the wall pose before changing facing.
2A:E3E9   8   8   LDA $11           ; Read display flags.
2A:E3EB   8   8   EOR #$40          ; Toggle horizontal facing only.
2A:E3ED   8   8   STA $11           ; Write the flags without changing X speed.
2A:E3EF   8   8   LDA #$12          ; Prepare external command $12.
2A:E3F1   8   8   JSL $00851E       ; Submit the command.
2A:E3F5   8   8   LDA #$04          ; Select the marker wait.
2A:E3F7   8   8   STA $03           ; Set substep four.
2A:E3F9   8   8   RTS               ; Return to the active dispatcher.
```

### 2A:E3FA

Wait for a negative marker before reversing word speed

```asm
; Source    M   X   Instruction       Interpretation
2A:E3FA   8   8   JSL $08C673       ; Advance the current pose.
2A:E3FE   8   8   LDA $0F           ; Read the new marker.
2A:E400   8   8   BPL $2A:E421      ; Nonnegative goes directly to the existing $E421 return.
2A:E402   8   8   REP #$20          ; Temporarily widen A.
2A:E404  16   8   LDA $1A           ; Read signed X speed.
2A:E406  16   8   EOR #$FFFF        ; Complement all sixteen bits.
2A:E409  16   8   INC A             ; Add one modulo 65536.
2A:E40A  16   8   STA $1A           ; Publish the reversed speed.
2A:E40C  16   8   LDA #$0380        ; Prepare another upward speed of 896.
2A:E40F  16   8   STA $1C           ; Replace vertical speed.
2A:E411  16   8   SEP #$20          ; Restore byte A.
2A:E413   8   8   LDA #$04          ; Select pose four.
2A:E415   8   8   JSL $08C690       ; Initialize it before the $E419 timer setup.
```

### 2A:E4DD

Complete the landing and permit immediate redispatch

```asm
; Source    M   X   Instruction       Interpretation
2A:E4DD   8   8   JSL $08C673       ; Advance the landing pose.
2A:E4E1   8   8   LDA $0F           ; Test bit seven of the result.
2A:E4E3   8   8   BPL $2A:E4E9      ; A nonnegative marker retains substep fourteen.
2A:E4E5   8   8   STZ $02           ; Select the decision action.
2A:E4E7   8   8   STZ $03           ; Set the substep to zero, causing $E1C6 to loop.
2A:E4E9   8   8   RTS               ; Resume in the same actor visit.
```

## Sources

- `docs/parity/native-code/x2/x2-pool-fa37-2f.md`
- `docs/parity/native-code/x2/x2-pool-fa37-30.md`
- `docs/parity/native-code/x2/x2-shared-2ae6ba.md`
- `docs/parity/native-code/x2/x2-boss-damage.md`
- `docs/parity/native-code/x2/x2-service-08c690.md`
- `docs/parity/native-code/x2/x2-shared-2ad674.md`
- `docs/parity/native-code/x2/x2-additional-checkpoints-05.md`
- `tools/parity/test_x2_bank29_violen.py`
- `tools/parity/test_x2_boss_victory.py`
- `docs/bosses/X2.md`
- `XSharp/Engine/Entities/Enemies/Bosses/Sigma/NeoSigma.cs`
- `XSharp.Bosses.X2/Module.cs`
- `tools/parity/test_x2_bank2a_neo_combat.py`

## Open questions

- Use the stage 05 layout and event 50, acknowledge the loader, apply map program ten, then seed the active state with HP 32, generator word 12 and stationary player at (3712,3488). Count the decision as visit zero. From integer X=3776 or 3648, Y=3487, speed is respectively +1024 or -1024 in 1/256 pixel units. Visit eight reaches X=3806 or 3617 at Y=3462 with +$2B=1 or 2. Facing flips immediately. The coordinates stay fixed through 23. On 23 pose seven reverses speed and sets the next wait to 20. The direct negation control also checks zero, plus and minus one, and $8000.
- Visit 43 copies the outgoing point to a $2F/$06 child before subtracting 256 from Y. The delay lookup gives 80. On 123 the next child is requested using target X and the parent ends at Y=3136. On 141 the second barrier sees exactly two at $1F60 and restores Y=3392. Counts zero, one, three, four and $FF fail that equality test. On 156 the floor result is four at Y=3488 and the descriptor becomes $DC2D. On 178 $E4DD returns to the parent, which chooses action eight again at X=3712 and replaces the descriptor with $DC37 before $E644. The test keeps player motion external during these two attack traces.
- For the succession regression count a lethal centered first buster at HP one as visit zero. From then on run the player and both pool scans. The palette task registers on 62. Supply its measured status bytes on the following visits. The long path observes status five on 551, negative on 583 and completes its last wait on 643. The next scan clears $1F1D and sets mode six. Visit 645 requests loader $0E, acknowledged immediately by the fixture. Visit 646 replaces the actor at $0D18 with $5E in $0D58. Because the new slot is later in the same ascending scan, it issues $BA immediately. A lower replacement in the slot-order control waits for the next scan. With player X=3751 the forced walk reports step eight on 729 at X=3633. Only on 730 does $1F72 become one and the old actor word at $1F1F clear.
- The completed script demonstrates CPU order with supplied encounter state and a fixed palette schedule. The initial buster is aimed by the fixture from (3751,3493) and player physics are excluded on that firing scan. The later queue and loader acknowledgements do not establish live video timing. Trace actual player path, attacks, allocation pressure and late acknowledgements separately. NeoSigma and its successor still lack dedicated control logic in the audited engine.
