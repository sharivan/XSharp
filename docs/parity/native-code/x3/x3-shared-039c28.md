# X3 — A dash strike consumes its remaining dash even at rest and keeps the step on exit

$03:9C28 (headerless file offset $019C28). Action $12 inherits the dash timer and speed. An expired return can skip the ordinary end pose because $03:9C6F changes only the action. The continuation at $03:9C4F complements the launch review in x3-pool-f7a8-19. The parallel body at $03:9C80 has an unconfirmed caller and a different marker sequence. The fixed vehicle uses D=$0CC8, DBR=$06, binary M8 X8. $03:93ED copies mapped held and edge words before the active controller indexes actions. Normal returns to $03:94ED leave the accumulator, indexes and arithmetic flags as scratch. The dispatcher then runs recoil and contact work.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Vehicle | +$02 | 2 | Raw action offset and step byte. $03:A272 sets the action and clears the step. | `03:94E8`, `03:9C28` |
| Vehicle | +$0B | 1 | Bit one inhibits the exit check but allows the script to progress. | `03:9C4F`, `03:9CA7` |
| Vehicle | +$0F | 1 | Marker sign requests exit in the absence of side contact. Bit six still feeds the weapon pass. | `03:9C63`, `03:9CBB`, `03:9C01` |
| Vehicle | +$2B | 2 | Union of the two terrain bytes. Bit two supplies support. The low pair supplies the side gate. | `03:9C42`, `03:9C44`, `03:9C5B`, `03:9C5D` |
| Vehicle | +$34 | 2 | Dash magnitude survives a retained step. An ordinary end action would reset this. | `03:9BDC`, `03:9BE0` |
| Vehicle | +$4C | 1 | Bit two blocks exit and movement until cleared or support is lost. | `03:9C55`, `03:9CAD` |
| Vehicle | +$4F | 1 | Unsigned decrement modulo 256, read back as a signed branch condition. | `03:9C40`, `03:9C69`, `03:9C98`, `03:9CC1` |
| Low WRAM | $1F1E | 1 | Shared result byte cleared at $00:D973 before the owner. | `03:9C34`, `03:9C8C` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `03:9528` | `28 9C` | `03` | `03:9C28` | `03:94EA` | Dash melee. The adjacent $03:9C80 has no corresponding entry here. |
| `03:9BA7` | `D7 A2` | `03` | `03:A2D7` | `03:9BA6` | Dash attack and carry result. |
| `03:9C31` | `D4 A5` | `03` | `03:A5D4` | `03:9C30` | Request ID $19 through the owner helper. |
| `03:9C3A` | `67 A2` | `03` | `03:A267` | `03:9C39` | Update the pilot selector unless +$3E is nonzero. |
| `03:9C3D` | `67 B9 04` | encoded | `04:B967` | `03:9C3C` | Install the selected vehicle script. |
| `03:9C4D` | `72 A2` | `03` | `03:A272` | `03:9C4C` | Change action and clear step. |
| `03:9C73` | `0D A6` | `03` | `03:A60D` | `03:9C72` | Require the dash continuation input. |
| `03:9C78` | `F3 D7 02` | encoded | `02:D7F3` | `03:9C77` | Horizontal integration only. |
| `03:9C7C` | `4A B9 04` | encoded | `04:B94A` | `03:9C7B` | Advance the current vehicle script. |
| `03:9C89` | `D4 A5` | `03` | `03:A5D4` | `03:9C88` | Same ID in the unassigned variant. |
| `03:9C92` | `67 A2` | `03` | `03:A267` | `03:9C91` | Update the pilot selector unless +$3E is nonzero. |
| `03:9C95` | `67 B9 04` | encoded | `04:B967` | `03:9C94` | Install the selected vehicle script. |
| `03:9CA5` | `72 A2` | `03` | `03:A272` | `03:9CA4` | Change action and clear step. |
| `03:9CCB` | `0D A6` | `03` | `03:A60D` | `03:9CCA` | Check the same continuation predicate. |
| `03:9CD0` | `F3 D7 02` | encoded | `02:D7F3` | `03:9CCF` | Horizontal integration only. |
| `03:9CD4` | `4A B9 04` | encoded | `04:B94A` | `03:9CD3` | Advance the current vehicle script. |
| `03:9BE5` | `67 A2` | `03` | `03:A267` | `03:9BE4` | Update the pilot selector unless +$3E is nonzero. |
| `03:9BE8` | `67 B9 04` | encoded | `04:B967` | `03:9BE7` | Install the selected vehicle script. |
| `03:9BEC` | `5C A2` | `03` | `03:A25C` | `03:9BEB` | Dismount predicate, Z clear on the chord. |
| `03:9C08` | `72 A2` | `03` | `03:A272` | `03:9C07` | Change action and clear step. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 03:94E8

Active mode in the fixed slot.

```asm
; Source    M   X   Instruction       Interpretation
03:94E8   8   8   LDX $02           ; The action byte is already a byte offset.
03:94EA   8   8   JSR ($9516,X)     ; Read the word from program bank $03. A tail transfer inside the selected action can use this same return address.
03:94ED   8   8   JSR $A554         ; Resume without rereading the action.
```

### 03:9BA2

The dash action can return before its own decrement.

```asm
; Source    M   X   Instruction       Interpretation
03:9BA2   8   8   BIT #$40          ; Consume the rising Shot mask.
03:9BA4   8   8   BEQ $03:9BAC
03:9BA6   8   8   JSR $A2D7
03:9BA9   8   8   BCC $03:9BAC      ; With carry set, leave both the remaining timer and the position alone.
03:9BAB   8   8   RTS
```

### 03:A2D7

Melee selection.

```asm
; Source    M   X   Instruction       Interpretation
03:A2D7   8   8   LDA $4B
03:A2D9   8   8   AND #$02          ; Models with bit one take the separate ranged path.
03:A2DB   8   8   BNE $03:A2E5
03:A2DD   8   8   LDA #$12
03:A2DF   8   8   STA $02           ; Set action $12, step zero. The owner has not yet called the allocator.
03:A2E1   8   8   STZ $03
03:A2E3   8   8   SEC               ; SEC returns the early-exit condition.
03:A2E4   8   8   RTS
```

### 03:9C28

The action-table route.

```asm
; Source    M   X   Instruction       Interpretation
03:9C28   8   8   LDX $03
03:9C2A   8   8   BNE $03:9C40      ; Every nonzero step skips setup.
03:9C2C   8   8   INC $03           ; Advance to one before the reservation.
03:9C2E   8   8   LDA #$19
03:9C30   8   8   JSR $A5D4
03:9C33   8   8   INC A
03:9C34   8   8   STA $1F1E         ; Incremented result $1A on success, two on exhaustion.
03:9C37   8   8   LDA #$08          ; Select script $08 on either result.
03:9C39   8   8   JSR $A267
03:9C3C   8   8   JSL $04B967
03:9C40   8   8   DEC $4F           ; Always decrement once, including this first visit. $00 wraps to $FF.
03:9C42   8   8   LDA $2B
03:9C44   8   8   ORA $2C
03:9C46   8   8   BIT #$04
03:9C48   8   8   BNE $03:9C4F      ; Test support before inhibition and animation completion.
03:9C4A   8   8   LDA #$18
03:9C4C   8   8   JMP $A272         ; Lost support selects fall and clears the step through the ordinary setter.
```

### 03:9C4F

Two holds and the exceptional exit.

```asm
; Source    M   X   Instruction       Interpretation
03:9C4F   8   8   LDA $0B
03:9C51   8   8   BIT #$02
03:9C53   8   8   BNE $03:9C7B      ; The countdown still ran. Bit one suppresses the side, marker and movement checks.
03:9C55   8   8   LDA $4C
03:9C57   8   8   BIT #$04
03:9C59   8   8   BNE $03:9C7B      ; Flood also allows only script advance.
03:9C5B   8   8   LDA $2B
03:9C5D   8   8   ORA $2C
03:9C5F   8   8   BIT #$03
03:9C61   8   8   BNE $03:9C67      ; Side contact can leave while the weapon is still active.
03:9C63   8   8   LDA $0F
03:9C65   8   8   BPL $03:9C72      ; Check the previous marker before another horizontal integration.
03:9C67   8   8   LDX #$0E          ; Default back to action $0E.
03:9C69   8   8   LDA $4F
03:9C6B   8   8   BPL $03:9C6F      ; Use N of the remaining byte, independent of the cause of the exit.
03:9C6D   8   8   LDX #$10
03:9C6F   8   8   STX $02           ; Only the action changes. Step, selector, speed and marker survive. X is $0E or $10. A low is the timer. STX leaves flags unchanged.
03:9C71   8   8   RTS
```

### 03:9C72

Optional movement and mandatory script step.

```asm
; Source    M   X   Instruction       Interpretation
03:9C72   8   8   JSR $A60D
03:9C75   8   8   BEQ $03:9C7B      ; Z set suppresses motion but leaves the original X velocity intact.
03:9C77   8   8   JSL $02D7F3
03:9C7B   8   8   JSL $04B94A       ; A terminal marker written here takes effect on the next owner visit.
03:9C7F   8   8   RTS
```

### 03:9C80

Parallel code under direct test only.

```asm
; Source    M   X   Instruction       Interpretation
03:9C80   8   8   LDX $03
03:9C82   8   8   BNE $03:9C98      ; Every nonzero step skips setup.
03:9C84   8   8   INC $03           ; Advance to one before the reservation.
03:9C86   8   8   LDA #$19
03:9C88   8   8   JSR $A5D4
03:9C8B   8   8   INC A
03:9C8C   8   8   STA $1F1E         ; Incremented result $1A on success, two on exhaustion.
03:9C8F   8   8   LDA #$12          ; Select script $12 on either result.
03:9C91   8   8   JSR $A267
03:9C94   8   8   JSL $04B967
03:9C98   8   8   DEC $4F           ; Always decrement once, including this first visit. $00 wraps to $FF.
03:9C9A   8   8   LDA $2B
03:9C9C   8   8   ORA $2C
03:9C9E   8   8   BIT #$04
03:9CA0   8   8   BNE $03:9CA7      ; Test support before inhibition and animation completion.
03:9CA2   8   8   LDA #$18
03:9CA4   8   8   JMP $A272         ; Lost support selects fall and clears the step through the ordinary setter.
```

### 03:9CA7

Two holds and the exceptional exit.

```asm
; Source    M   X   Instruction       Interpretation
03:9CA7   8   8   LDA $0B
03:9CA9   8   8   BIT #$02
03:9CAB   8   8   BNE $03:9CD3      ; The countdown still ran. Bit one suppresses the side, marker and movement checks.
03:9CAD   8   8   LDA $4C
03:9CAF   8   8   BIT #$04
03:9CB1   8   8   BNE $03:9CD3      ; Flood also allows only script advance.
03:9CB3   8   8   LDA $2B
03:9CB5   8   8   ORA $2C
03:9CB7   8   8   BIT #$03
03:9CB9   8   8   BNE $03:9CBF      ; Side contact can leave while the weapon is still active.
03:9CBB   8   8   LDA $0F
03:9CBD   8   8   BPL $03:9CCA      ; Check the previous marker before another horizontal integration.
03:9CBF   8   8   LDX #$0E          ; Default back to action $0E.
03:9CC1   8   8   LDA $4F
03:9CC3   8   8   BPL $03:9CC7      ; Use N of the remaining byte, independent of the cause of the exit.
03:9CC5   8   8   LDX #$10
03:9CC7   8   8   STX $02           ; Only the action changes. Step, selector, speed and marker survive. X is $0E or $10. A low is the timer. STX leaves flags unchanged.
03:9CC9   8   8   RTS
```

### 03:9CCA

Optional movement and mandatory script step.

```asm
; Source    M   X   Instruction       Interpretation
03:9CCA   8   8   JSR $A60D
03:9CCD   8   8   BEQ $03:9CD3      ; Z set suppresses motion but leaves the original X velocity intact.
03:9CCF   8   8   JSL $02D7F3
03:9CD3   8   8   JSL $04B94A       ; A terminal marker written here takes effect on the next owner visit.
03:9CD7   8   8   RTS
```

### 03:9BD4

Why the ending step matters.

```asm
; Source    M   X   Instruction       Interpretation
03:9BD4   8   8   LDX $03
03:9BD6   8   8   BNE $03:9BEB      ; Retained step one branches past the end initializer.
03:9BD8   8   8   INC $03
03:9BDA   8   8   LDA #$30
03:9BDC   8   8   STA $34
03:9BDE   8   8   LDA #$01
03:9BE0   8   8   STA $35           ; Ordinary entry reduces the magnitude to $0130.
03:9BE2   8   8   LDA #$07
03:9BE4   8   8   JSR $A267
03:9BE7   8   8   JSL $04B967       ; Install selector seven only on step zero.
03:9BEB   8   8   JSR $A25C
```

### 03:9BF5

After dismount and movement gates.

```asm
; Source    M   X   Instruction       Interpretation
03:9BF5   8   8   LDA $0B
03:9BF7   8   8   BIT #$02
03:9BF9   8   8   BNE $03:9C23
03:9BFB   8   8   LDA $4C
03:9BFD   8   8   BIT #$04
03:9BFF   8   8   BNE $03:9C23
03:9C01   8   8   LDA $0F           ; With a retained negative marker the very next visit can retire to idle.
03:9C03   8   8   BPL $03:9C0A
03:9C05   8   8   LDA #$02
03:9C07   8   8   JMP $A272         ; This change does clear the step.
```

## Sources

- `docs/parity/native-code/x3/x3-shared-039683.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-shared-03a25c.md`
- `XSharp/Engine/Entities/Objects/ChimeraRideArmor.cs`
- `docs/parity/native-code/x3/x3-pool-f7a8-19.md`
- `docs/parity/native-code/x3/x3-shared-039b56.md`
- `docs/parity/native-code/x3/x3-shared-039b4b.md`
- `docs/parity/native-code/x3/x3-shared-02d76c.md`
- `XSharp/Engine/Entities/Objects/ChimeraRideArmor.Combat.cs`

## Open questions

- Regression. In test_x3_vehicle_strikes.py, chimera_punches starts the mounted model zero on the stage 7 foreground and counts the first idle dispatch as one. Hold Dash only through three. Pulse Shot on 3, 20, 37 and 54. X advances 1024 subpixels each on one and two and stays fixed afterward. Each pulse selects the strike without decrementing. The next sixteen visits spend one count each. The first eight expose ID $19. Returns on 19, 36 and 53 preserve step one with counts 46, 30 and 14. Visit 70 sees $FE and selects $10 step one. The terminal marker $80 survives. On 71 the action skips $03:9BE7 and returns to idle.
- Hold Dash instead and pulse Shot on three and twenty. At 28 X remains 4320 with contact $05. On 29 side contact bypasses the marker test and preserves the $60 strike into action $0E. The slot releases at 30. Ordinary $10 step zero follows at 31. Separate probes combine support loss, either hold and signed timer boundaries, and show no retry after a full nine-word allocation test.
- Isolated comparison. Run $03:9C28 and $03:9C80 directly on copies after selection, holding the support state and sweeping weapons after each call. Script eight has eight active visits and exits on 16. Script $12 has bit six only on four, after the first sweep has already released its weapon. It exits on 18. A direct caller for the second body remains unverified.
- XSharp. ChimeraRideArmor.UpdatePunch also decrements the counter while stationary and PunchStage provides eight active visits. Enter(DashEnd) starts a new age and UpdateVehicle can display the 20-tick ending. Check the retained-step case separately from the ordinary ending. SelectPunch runs on phase entry, one owner visit before the native allocation site in these vectors. The tests inject mapped words and exclude other attacks and enemies.
