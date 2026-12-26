# X2 — Overdrive Ostrich acceleration clocks shared by Run and Hop

Entry `$08:EB87` at file offset `$046B87` in the unheadered image. X2 USA. D selects type 3 ID $35 and DBR=$06. Decimal clear. Action 4 uses $08:EB01 and action 6 uses $08:ECA9. The opening steps through launch are covered at $08:F644. Both actions then share steps 6, 8, 10 and 12. Every timer change precedes movement. On expiry step 6 sets acceleration 8 for the same visit, step 8 clears it, and step 10 restores 8. Step 12 reads the pre-motion signed speed. Right motion stops accelerating at +1280. Left motion requires a speed strictly below −1280. The step 14 targets differ by action. Both use the same two braking steps.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 3 ID $35 at D | +$02 | 1 | Run 4 or Hop 6, both live action offsets. | `08:EB97`, `08:EBAE`, `08:EBC3`, `08:EBF4` |
| Type 3 ID $35 at D | +$03 | 1 | Step displacement into the selected action table. | `08:EAFC`, `08:ECA4`, `08:EB95`, `08:EBAC`, `08:EBC1`, `08:EBDD`, `08:EBEE` |
| Type 3 ID $35 at D | +$11 | 1 | Bit 6 selects the direction. | `08:EBCE` |
| Type 3 ID $35 at D | +$1A | 2 | Signed horizontal 8.8 velocity read before integration. | `08:EBD2`, `08:EBE3` |
| Type 3 ID $35 at D | +$1F | 1 | Unsigned acceleration magnitude. | `08:EB91`, `08:EBA8`, `08:EBBD`, `08:EBDF`, `08:EBF0` |
| Type 3 ID $35 at D | +$34 | 1 | Visit timer, initially 45 and then 32 and 60. | `08:EB87`, `08:EB8D`, `08:EBA0`, `08:EBA6`, `08:EBB7` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `08:EB07` | `87 EB` | `08` | `08:EB87` | `08:EAFE` | Run step 6. |
| `08:EB09` | `A0 EB` | `08` | `08:EBA0` | `08:EAFE` | Run step 8. |
| `08:EB0B` | `B7 EB` | `08` | `08:EBB7` | `08:EAFE` | Run step 10. |
| `08:EB0D` | `CC EB` | `08` | `08:EBCC` | `08:EAFE` | Run step 12. |
| `08:EB0F` | `FD EB` | `08` | `08:EBFD` | `08:EAFE` | Run step 14. |
| `08:EB11` | `5D EC` | `08` | `08:EC5D` | `08:EAFE` | Run step 16. |
| `08:EB13` | `92 EC` | `08` | `08:EC92` | `08:EAFE` | Run step 18. |
| `08:ECAF` | `87 EB` | `08` | `08:EB87` | `08:ECA6` | Hop step 6. |
| `08:ECB1` | `A0 EB` | `08` | `08:EBA0` | `08:ECA6` | Hop step 8. |
| `08:ECB3` | `B7 EB` | `08` | `08:EBB7` | `08:ECA6` | Hop step 10. |
| `08:ECB5` | `CC EB` | `08` | `08:EBCC` | `08:ECA6` | Hop step 12. |
| `08:ECB7` | `D7 EC` | `08` | `08:ECD7` | `08:ECA6` | Hop step 14. |
| `08:ECB9` | `5D EC` | `08` | `08:EC5D` | `08:ECA6` | Hop step 16. |
| `08:ECBB` | `92 EC` | `08` | `08:EC92` | `08:ECA6` | Hop step 18. |
| `08:EB9E` | `D7 EC` | `08` | `08:ECD7` | `08:EB9D` | Hop continues through its local flight phase. |
| `08:EBB5` | `D7 EC` | `08` | `08:ECD7` | `08:EBB4` | Route Hop to flight. |
| `08:EBCA` | `D7 EC` | `08` | `08:ECD7` | `08:EBC9` | Resume the current hop phase. |
| `08:EBFB` | `D7 EC` | `08` | `08:ECD7` | `08:EBFA` | Continue hop motion for action 6. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 08:EAFC

Run dispatch anchor for the later steps

```asm
; Source    M   X   Instruction       Interpretation
08:EAFC   8   8   LDX $03           ; Read the byte displacement installed by setup or the previous visit.
08:EAFE   8   8   JMP ($EB01,X)     ; Tail dispatch to the running path. Entries 0 through 4 are covered with the launch.
```

### 08:ECA4

Hop dispatch anchor for the later steps

```asm
; Source    M   X   Instruction       Interpretation
08:ECA4   8   8   LDX $03           ; Use the same step field as Run.
08:ECA6   8   8   JMP ($ECA9,X)     ; The step-14 word points to the hop dispatcher.
```

### 08:EB87

Step 6 counts down the initial hold

```asm
; Source    M   X   Instruction       Interpretation
08:EB87   8   8   DEC $34           ; Decrement before movement.
08:EB89   8   8   BNE $08:EB97      ; While nonzero, retain the previous acceleration.
08:EB8B   8   8   LDA #$20
08:EB8D   8   8   STA $34           ; On expiry reload 32.
08:EB8F   8   8   LDA #$08
08:EB91   8   8   STA $1F           ; Add or subtract eight subpixels from the speed starting now.
08:EB93   8   8   LDA #$08
08:EB95   8   8   STA $03           ; Select step 8 for the following call.
08:EB97   8   8   LDA $02
08:EB99   8   8   CMP #$04
08:EB9B   8   8   BEQ $08:EBFD      ; Run continues with the straight movement.
08:EB9D   8   8   JMP $ECD7         ; Hop continues through its local flight phase.
```

### 08:EBA0

Step 8 ends the first acceleration interval

```asm
; Source    M   X   Instruction       Interpretation
08:EBA0   8   8   DEC $34           ; Consume the timer before integration.
08:EBA2   8   8   BNE $08:EBAE
08:EBA4   8   8   LDA #$3C
08:EBA6   8   8   STA $34           ; Reload 60 at zero.
08:EBA8   8   8   STZ $1F           ; Hold current speed immediately.
08:EBAA   8   8   LDA #$0A
08:EBAC   8   8   STA $03           ; Next step 10.
08:EBAE   8   8   LDA $02
08:EBB0   8   8   CMP #$04
08:EBB2   8   8   BEQ $08:EBFD      ; Route Run to its own movement.
08:EBB4   8   8   JMP $ECD7         ; Route Hop to flight.
```

### 08:EBB7

Step 10 ends constant-speed motion

```asm
; Source    M   X   Instruction       Interpretation
08:EBB7   8   8   DEC $34           ; Count down the second hold.
08:EBB9   8   8   BNE $08:EBC3
08:EBBB   8   8   LDA #$08
08:EBBD   8   8   STA $1F           ; At zero, restore acceleration before movement.
08:EBBF   8   8   LDA #$0C
08:EBC1   8   8   STA $03           ; Set step 12. The timer remains zero.
08:EBC3   8   8   LDA $02
08:EBC5   8   8   CMP #$04
08:EBC7   8   8   BEQ $08:EBFD      ; Run and Hop share the new acceleration.
08:EBC9   8   8   JMP $ECD7         ; Resume the current hop phase.
```

### 08:EBCC

Step 12 right-facing limit

```asm
; Source    M   X   Instruction       Interpretation
08:EBCC   8   8   REP #$20
08:EBCE  16   8   BIT $10           ; Word BIT reads bit 6 of +$11 into V.
08:EBD0  16   8   BVC $08:EBE3      ; V clear selects the left comparison with A still 16.
08:EBD2  16   8   LDA $1A
08:EBD4  16   8   CMP #$0500        ; Compare the pre-update speed to $0500.
08:EBD7  16   8   BMI $08:EBF2      ; N set keeps acceleration.
08:EBD9  16   8   SEP #$20
08:EBDB   8   8   LDA #$0E
08:EBDD   8   8   STA $03           ; Equality or greater selects step 14.
08:EBDF   8   8   STZ $1F           ; Clear acceleration before the current movement.
08:EBE1   8   8   BRA $08:EBF2      ; Rejoin with M8.
```

### 08:EBE3

Step 12 left-facing limit

```asm
; Source    M   X   Instruction       Interpretation
08:EBE3  16   8   LDA $1A
08:EBE5  16   8   CMP #$FB00        ; Compare with signed −1280.
08:EBE8  16   8   BPL $08:EBF2      ; N clear includes equality and allows one more acceleration step.
08:EBEA  16   8   SEP #$20
08:EBEC   8   8   LDA #$0E
08:EBEE   8   8   STA $03           ; Strictly more negative enters step 14.
08:EBF0   8   8   STZ $1F           ; Clear acceleration without clamping the speed.
```

### 08:EBF2

Finish the limit check

```asm
; Source    M   X   Instruction       Interpretation
08:EBF2   8   8   SEP #$20          ; Normalize M to 8 on paths arriving with either width.
08:EBF4   8   8   LDA $02
08:EBF6   8   8   CMP #$04
08:EBF8   8   8   BEQ $08:EBFD      ; Continue straight motion for action 4.
08:EBFA   8   8   JMP $ECD7         ; Continue hop motion for action 6.
```

## Sources

- `docs/parity/native-code/x2/x2-overdrive-ostrich.md`
- `docs/parity/native-code/x2/x2-shared-08e9e9.md`
- `docs/parity/native-code/x2/x2-actor-tiranos.md`
- `docs/parity/native-code/x2/x2-additional-checkpoints-07.md`
- `docs/parity/native-code/x2/x2-service-00da22.md`
- `docs/bosses/review/X2-OverdriveOstrich.md`
- `XSharp.Bosses.X2/OverdriveOstrich.cs`
- `XSharp.Bosses.X2/Controllers/OverdriveOstrichControl.cs`
- `XSharp.Tests/X2OverdriveOstrichControlTests.cs`
- `docs/parity/native-code/x2/x2-service-00d98d.md`
- `docs/parity/native-code/x2/x2-actor-disk-boy08.md`
- `docs/parity/native-code/x2/x2-pool-f653-24.md`
- `docs/parity/native-code/x2/x2-service-00851e.md`
- `XSharp.Bosses.X2/OverdriveTerrain.cs`
- `tools/parity/test_x2_boss_victory.py`
- `tools/parity/test_x2_bank08_ostrich_movement.py`

## Open questions

- Use stage 7 event 99 at (6184,908), camera (6056,812), HP 24 and a fixed player at Y=768 to avoid contact. Visit t0 enters step zero already facing the target. Each update starts at $00:D211. Child updates, player motion and changing foreground cells are outside this isolated control.
- With a directed target 1200 pixels ahead, neither action brakes in the tested 211 visits. The t43 launch magnitude is 816. It becomes 824 on t88, 1072 on t119, stays 1072 on t120–179 and becomes 1080 on t180. Both reach 1280 on t205. On t206 the right side enters step 14 at +1280. The left side reaches −1288 before entering step 14 on t207. This control isolates the timer and compare edges, without claiming that player distance in the live room.
- OverdriveOstrichControl.Accelerate uses the same strict inequality and runs before integration. The separate managed comparison with shorter distances checks the actual floor and braking. It does not imply a long unopposed charge is reachable at this placement.
