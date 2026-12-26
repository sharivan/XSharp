# X2 — Zero scene, player movement command and the same-visit release test

Entry `$08:B634` at file offset `$043634` in the unheadered image. Player request $BA selects action $3A through $08:966E on the eligible $08:9428 scan. D=$09D8, DBR=$06, byte A and indices. The five-word step table at $08:B639 waits for floor support from +$5E, then picks signed velocity ±376 subpixels toward camera X plus 48. Step six tests absolute integer displacement before motion, accepting distances zero or one. It changes to step eight without snapping, selects pose $49 and faces right. The final table word points to the RTS at $08:B6C6.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player D=$09D8 | +$03 | 1 | Even step selector, final value eight is also $09DB. | `08:B634`, `08:B64F`, `08:B65B`, `08:B666`, `08:B66E`, `08:B6B4` |
| Player D=$09D8 | +$05 | 2 | Player integer X, checked before motion. | `08:B67C`, `08:B69B` |
| Player D=$09D8 | +$1A | 2 | Signed walk rate in subpixels. | `08:B68A`, `08:B690` |
| Player D=$09D8 | +$5E | 1 | Cached floor bit. | `08:B647`, `08:B65E` |
| Player D=$09D8 | +$69 | 1 | Facing contribution. | `08:B696`, `08:B6BD` |
| Player D=$09D8 | +$6F | 1 | Standing pose reference. | `08:B645` |
| Low WRAM | $1E5D | 2 | Camera X origin. | `08:B67F`, `08:B69E` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `08:B639` | `43 B6` | `08` | `08:B643` | `08:B636` | Check previously sampled support. |
| `08:B63B` | `5E B6` | `08` | `08:B65E` | `08:B636` | Wait for landing. |
| `08:B63D` | `6C B6` | `08` | `08:B66C` | `08:B636` | Choose a walk direction. |
| `08:B63F` | `99 B6` | `08` | `08:B699` | `08:B636` | Test distance before advancing. |
| `08:B641` | `C6 B6` | `08` | `08:B6C6` | `08:B636` | Hold at the accepted coordinate. |
| `08:B654` | `5A C6` | `08` | `08:C65A` | `08:B653` | Select this airborne pose. |
| `08:B657` | `74 BE` | `08` | `08:BE74` | `08:B656` | Tail-call the action motion setup. |
| `08:B66A` | `1A C6` | `08` | `08:C61A` | `08:B669` | Tail-call the movement wrapper for $00:D919. |
| `08:B675` | `5A C6` | `08` | `08:C65A` | `08:B674` | Install the walking pose. |
| `08:B6B9` | `5A C6` | `08` | `08:C65A` | `08:B6B8` | Install it. |
| `08:B6C1` | `10 C6` | `08` | `08:C610` | `08:B6C0` | Integrate X through $00:D9E3. |
| `08:B6C4` | `5F C6` | `08` | `08:C65F` | `08:B6C3` | Advance walking animation. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 08:B634

Dispatch player action $3A by its even step

```asm
; Source    M   X   Instruction       Interpretation
08:B634   8   8   LDX $03           ; Read the player step.
08:B636   8   8   JMP ($B639,X)     ; Tail-dispatch through five bank-local addresses.
```

### 08:B643

Choose the grounded path or start the airborne wait

```asm
; Source    M   X   Instruction       Interpretation
08:B643   8   8   LDA #$49          ; Load standing pose $49.
08:B645   8   8   STA $6F           ; Store the pose reference.
08:B647   8   8   LDA $5E           ; Read the cached player contact.
08:B649   8   8   BIT #$04          ; Test ground bit two.
08:B64B   8   8   BNE $08:B659      ; Grounded enters step four.
08:B64D   8   8   LDA #$02          ; Otherwise select step two.
08:B64F   8   8   STA $03           ; Publish the support wait.
08:B651   8   8   LDA #$4F          ; Load pose $4F.
08:B653   8   8   JSR $C65A         ; Select this airborne pose.
08:B656   8   8   JMP $BE74         ; Tail-call the action motion setup.
```

### 08:B659

Already supported

```asm
; Source    M   X   Instruction       Interpretation
08:B659   8   8   LDA #$04          ; Select step four.
08:B65B   8   8   STA $03           ; Publish the direction setup for the next visit.
08:B65D   8   8   RTS               ; Return immediately.
```

### 08:B65E

Wait for landing before approaching the target

```asm
; Source    M   X   Instruction       Interpretation
08:B65E   8   8   LDA $5E           ; Reload cached support.
08:B660   8   8   BIT #$04          ; Isolate floor.
08:B662   8   8   BEQ $08:B669      ; A clear bit keeps airborne motion.
08:B664   8   8   LDA #$04          ; Select step four.
08:B666   8   8   STA $03           ; Publish the direction setup.
08:B668   8   8   RTS               ; Return after landing.
```

### 08:B669

Airborne continuation

```asm
; Source    M   X   Instruction       Interpretation
08:B669   8   8   JMP $C61A         ; Tail-call the movement wrapper for $00:D919.
```

### 08:B66C

Choose the signed walk rate and initial facing

```asm
; Source    M   X   Instruction       Interpretation
08:B66C   8   8   LDA #$06          ; Select the approach step.
08:B66E   8   8   STA $03           ; Publish it.
08:B670   8   8   STZ $2F           ; Clear the motion byte.
08:B672   8   8   LDA #$52          ; Select pose $52.
08:B674   8   8   JSR $C65A         ; Install the walking pose.
08:B677   8   8   REP #$30          ; Widen A and indices.
08:B679  16  16   LDX #$0178        ; Start with positive 376.
08:B67C  16  16   LDA $05           ; Read player X.
08:B67E  16  16   SEC               ; Set carry for subtraction.
08:B67F  16  16   SBC $1E5D         ; Subtract camera X.
08:B682  16  16   CMP #$0030        ; Compare the unsigned result with 48.
08:B685  16  16   BCC $08:B68A      ; Values below 48 retain the positive rate.
08:B687  16  16   LDX #$FE88        ; Otherwise use negative 376.
08:B68A  16  16   STX $1A           ; Save signed horizontal motion.
08:B68C  16  16   SEP #$30          ; Restore byte widths.
08:B68E   8   8   LDA #$00          ; Prepare left orientation.
08:B690   8   8   BIT $1B           ; Read velocity sign in N.
08:B692   8   8   BMI $08:B696      ; A negative rate keeps zero.
08:B694   8   8   LDA #$40          ; Otherwise face right.
08:B696   8   8   STA $69           ; Store the player direction contribution.
08:B698   8   8   RTS               ; Return before moving.
```

### 08:B699

Test the current integer position and accept a one-pixel residual

```asm
; Source    M   X   Instruction       Interpretation
08:B699   8   8   REP #$20          ; Widen A.
08:B69B  16   8   LDA $05           ; Read integer player X.
08:B69D  16   8   SEC               ; Set carry.
08:B69E  16   8   SBC $1E5D         ; Subtract camera X.
08:B6A1  16   8   SEC               ; Set carry independently of that subtraction.
08:B6A2  16   8   SBC #$0030        ; Subtract the 48-pixel target.
08:B6A5  16   8   BPL $08:B6AB      ; Keep nonnegative displacement.
08:B6A7  16   8   EOR #$FFFF        ; Complement a negative value.
08:B6AA  16   8   INC A             ; Add one to obtain magnitude.
08:B6AB  16   8   CMP #$0002        ; Test for at least two pixels.
08:B6AE  16   8   SEP #$20          ; Restore byte A, retaining carry.
08:B6B0   8   8   BCS $08:B6C0      ; Outside the accepted band, move and keep step six.
08:B6B2   8   8   LDA #$08          ; Select the terminal step.
08:B6B4   8   8   STA $03           ; Write player step eight for the actor's later comparison.
08:B6B6   8   8   LDA #$49          ; Select the standing pose.
08:B6B8   8   8   JSR $C65A         ; Install it.
08:B6BB   8   8   LDA #$40          ; Load right orientation.
08:B6BD   8   8   STA $69           ; Store the direction without altering position.
08:B6BF   8   8   RTS               ; Return.
```

### 08:B6C0

Move before the next comparison or return directly from step eight

```asm
; Source    M   X   Instruction       Interpretation
08:B6C0   8   8   JSR $C610         ; Integrate X through $00:D9E3.
08:B6C3   8   8   JSR $C65F         ; Advance walking animation.
08:B6C6   8   8   RTS               ; Common return and direct hold entry.
```

## Sources

- `docs/bosses/X2.md`
- `XSharp.Bosses.X2/Module.cs`
- `docs/parity/native-code/x2/x2-player-states.md`
- `docs/parity/native-code/x2/x2-shared-29c7a7.md`
- `docs/parity/native-code/x2/x2-shared-29c740.md`
- `docs/parity/native-code/x2/x2-shared-02e7b4.md`
- `docs/parity/native-code/x2/x2-shared-2ac082.md`
- `docs/parity/native-code/x2/x2-pool-f653-3f.md`
- `tools/parity/native_map_programs.py`
- `docs/parity/native-code/x2/x2-shared-08949c.md`
- `tools/parity/test_x2_bank29_reunion.py`

## Open questions

- The regression takes camera X=3584 and starts player X=3648 with zero fraction. The first command is issued after player processing on visit three. Grounded step four starts on four, step six on five and step eight on sixteen. The retained coordinate is 3633 plus 80/256. Isolated controls cover positions on both sides of the target at distances one and two. The direction is chosen once. Starting exactly on target sets the leftward rate, then the near test exits before any move.
- In the incomplete-inventory scene the controlled weapon trial has already placed the player at X=3735 when $29:C447 requests this movement again. It starts on 985 and advances to step six on 986. The actor waits at $29:C4BE while the player is moving. On 1055 the last move reaches X=3633, but step six remains. On 1056 the player writes step eight at $08:B6B4 before the actor reads $09DB. Action ten therefore begins on the same scan. Omitting the player would leave the actor's timer repeating at one.
- The engine has no registered $68 encounter in the reviewed revision. Preserve command consumption before the actor scan, the retained fraction and the separate support wait. The airborne control supplies the contact transition. Free movement, input and delays outside this scripted placement are unmeasured.
