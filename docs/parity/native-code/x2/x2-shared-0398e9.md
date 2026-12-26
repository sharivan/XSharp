# X2 — Rideroid G approach, competing claims and the last boarding step

Entry `$03:98E9` at file offset `$0198E9` in the unheadered image. X2 USA type 3 ID $2F with D at the pilot, DBR=$06, M8, X8 and binary arithmetic. Wait ($00) measures player minus pilot X, arms a 60-visit countdown at −96 through +95 and checks the singleton claim last. Board ($02) polls that claim only upon landing. When the player wins on that very visit, the pilot changes action to Shoot ($14) and still takes one step of the boarding arc before the ordinary body check. On an unclaimed landing, the established transfer moves him up eight pixels and selects Enter ($04). The adjacent Wait and Enter handlers complete the existing pilot and projectile reviews.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 3 ID $2F | $02 | 1 | Action offset, also read after the claim to distinguish Board and Shoot. | `03:984B` |
| Type 3 ID $2F | $03 | 1 | Even Wait phase, then one-shot Enter latch. | `03:98DB`, `03:98EB`, `03:9908`, `03:999F`, `03:99A3` |
| Type 3 ID $2F | $05 | 2 | Pilot integer X. | `03:98F9` |
| Type 3 ID $2F | $0F | 1 | Animation flags, sign for completion, bit zero for the effect. | `03:99B1`, `03:99BA` |
| Type 3 ID $2F | $27 | 1 | Pilot HP, low seven bits compared to three. | `03:9927`, `03:9929` |
| Type 3 ID $2F | $2B | 1 | Terrain bit 2 gates the claim poll during Board. | `03:9966`, `03:9968` |
| Type 3 ID $2F | $33 | 1 | Facing bit 6 reverses on Enter. | `03:99A5`, `03:99A9` |
| Type 3 ID $2F | $34 | 1 | Delay counted from the visit after detection. | `03:990C`, `03:9919` |
| Low WRAM | $09DD | 2 | Player integer X. | `03:98F5` |
| Low WRAM | $0CD8 | 1 | Vehicle +$10 bit 6 marks a player claim. | `03:9CE8` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `03:98BF` | `DB 98` | `03` | `03:98DB` | `03:984D` | Action $00 at $03:98DB. |
| `03:98C3` | `9F 99` | `03` | `03:999F` | `03:984D` | Action $04 at $03:999F. |
| `03:98E3` | `E9 98` | `03` | `03:98E9` | `03:98DD` | Wait phase 0. |
| `03:98E5` | `F3 98` | `03` | `03:98F3` | `03:98DD` | Wait phase 2. |
| `03:98E7` | `16 99` | `03` | `03:9916` | `03:98DD` | Wait phase 4. |
| `03:98E1` | `E8 9C` | `03` | `03:9CE8` | `03:98E0` | Test the vehicle claim after any earlier action write. |
| `03:98F0` | `90 C6 08` | encoded | `08:C690` | `03:98EF` | Set pose $1D. |
| `03:990F` | `27 99` | `03` | `03:9927` | `03:990E` | Select Board early if health changed. |
| `03:9912` | `73 C6 08` | encoded | `08:C673` | `03:9911` | Advance the pose even if the HP test selected Board. |
| `03:9917` | `27 99` | `03` | `03:9927` | `03:9916` | Test masked HP. |
| `03:9920` | `2E 9E` | `03` | `03:9E2E` | `03:991F` | Select Board on expiry without a pose tick. |
| `03:9923` | `73 C6 08` | encoded | `08:C673` | `03:9922` | Tick the animation on a nonzero count. |
| `03:9932` | `2E 9E` | `03` | `03:9E2E` | `03:9931` | Install Board and reset its phase. |
| `03:996D` | `E8 9C` | `03` | `03:9CE8` | `03:996C` | Grounded, let the player claim take precedence. |
| `03:999B` | `19 D9 00` | encoded | `00:D919` | `03:999A` | Subtract gravity and apply both velocities before returning to the ordinary body pass. |
| `03:99AE` | `90 C6 08` | encoded | `08:C690` | `03:99AD` | Install pose nine. |
| `03:99B8` | `2E 9E` | `03` | `03:9E2E` | `03:99B7` | End the entry animation by selecting Pause. |
| `03:99BE` | `FF 8B` | `03` | `03:8BFF` | `03:99BD` | Attempt the shared $10 effect. |
| `03:99C1` | `73 C6 08` | encoded | `08:C673` | `03:99C0` | Advance the entry script after the possible request. |
| `03:9CF0` | `2E 9E` | `03` | `03:9E2E` | `03:9CEF` | Install Shoot. The phase clear at $03:9E30 leaves Z clear from A=$14. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 03:984B

Existing active pilot dispatch anchoring the action words.

```asm
; Source    M   X   Instruction       Interpretation
03:984B   8   8   LDX $02           ; Read the even action offset.
03:984D   8   8   JSR ($98BF,X)     ; Call its bank $03 handler. Body submission follows at $03:9850 even if the handler just selected another action.
```

### 03:98DB

Existing Wait dispatcher and final claim check.

```asm
; Source    M   X   Instruction       Interpretation
03:98DB   8   8   LDX $03           ; Read Wait phase.
03:98DD   8   8   JSR ($98E3,X)     ; Call initialization, range check or countdown.
03:98E0   8   8   JMP $9CE8         ; Test the vehicle claim after any earlier action write.
```

### 03:98E9

Initialize the pose and test distance on the same visit.

```asm
; Source    M   X   Instruction       Interpretation
03:98E9   8   8   LDA #$02
03:98EB   8   8   STA $03           ; Continue with phase two on later visits.
03:98ED   8   8   LDA #$1D
03:98EF   8   8   JSL $08C690       ; Set pose $1D.
03:98F3   8   8   REP #$20
03:98F5  16   8   LDA $09DD         ; Read player X as a word.
03:98F8  16   8   SEC
03:98F9  16   8   SBC $05           ; Subtract integer pilot X.
03:98FB  16   8   CLC
03:98FC  16   8   ADC #$0060        ; Bias by 96 before unsigned comparison.
03:98FF  16   8   CMP #$00C0
03:9902  16   8   SEP #$20
03:9904   8   8   BCS $03:990E      ; Reject sums at least 192. SEP preserved carry.
03:9906   8   8   LDA #$04
03:9908   8   8   STA $03           ; Enter phase four without decrementing yet.
03:990A   8   8   LDA #$3C
03:990C   8   8   STA $34           ; Seed 60 subsequent checks.
03:990E   8   8   JSR $9927         ; Select Board early if health changed.
03:9911   8   8   JSL $08C673       ; Advance the pose even if the HP test selected Board.
03:9915   8   8   RTS
```

### 03:9916

Recheck HP before decrementing an armed counter.

```asm
; Source    M   X   Instruction       Interpretation
03:9916   8   8   JSR $9927         ; Test masked HP.
03:9919   8   8   DEC $34           ; Decrement even if the HP test changed action.
03:991B   8   8   BNE $03:9922
03:991D   8   8   LDA #$02
03:991F   8   8   JMP $9E2E         ; Select Board on expiry without a pose tick.
```

### 03:9922

Continue the current script.

```asm
; Source    M   X   Instruction       Interpretation
03:9922   8   8   JSL $08C673       ; Tick the animation on a nonzero count.
03:9926   8   8   RTS
```

### 03:9927

The hit sign alone cannot start boarding.

```asm
; Source    M   X   Instruction       Interpretation
03:9927   8   8   LDA $27
03:9929   8   8   AND #$7F          ; Remove the HP sign before comparing against three.
03:992B   8   8   CMP #$03
03:992D   8   8   BEQ $03:9934
03:992F   8   8   LDA #$02
03:9931   8   8   JMP $9E2E         ; Install Board and reset its phase.
```

### 03:9934

Undamaged return.

```asm
; Source    M   X   Instruction       Interpretation
03:9934   8   8   RTS               ; Leave the action unchanged.
```

### 03:9966

Existing Board branch at the first landing poll.

```asm
; Source    M   X   Instruction       Interpretation
03:9966   8   8   LDA $2B
03:9968   8   8   BIT #$04          ; Test ground in the previous terrain result.
03:996A   8   8   BEQ $03:999A      ; Keep moving if airborne.
03:996C   8   8   JSR $9CE8         ; Grounded, let the player claim take precedence.
03:996F   8   8   BNE $03:999A      ; Nonzero A from the claim selects the same arc step as an airborne visit.
```

### 03:999A

The taken landing branch still advances.

```asm
; Source    M   X   Instruction       Interpretation
03:999A   8   8   JSL $00D919       ; Subtract gravity and apply both velocities before returning to the ordinary body pass.
03:999E   8   8   RTS
```

### 03:999F

Enter on the successful pilot transfer.

```asm
; Source    M   X   Instruction       Interpretation
03:999F   8   8   LDX $03
03:99A1   8   8   BNE $03:99B1
03:99A3   8   8   INC $03           ; Latch entry.
03:99A5   8   8   LDA $33
03:99A7   8   8   EOR #$40          ; Reverse direction bit six.
03:99A9   8   8   STA $33
03:99AB   8   8   LDA #$09
03:99AD   8   8   JSL $08C690       ; Install pose nine.
03:99B1   8   8   LDA $0F
03:99B3   8   8   BPL $03:99BA      ; The sign marker takes precedence over the effect bit.
03:99B5   8   8   LDA #$06
03:99B7   8   8   JMP $9E2E         ; End the entry animation by selecting Pause.
```

### 03:99BA

A low marker requests one effect.

```asm
; Source    M   X   Instruction       Interpretation
03:99BA   8   8   LSR A             ; Shift bit zero into carry.
03:99BB   8   8   BCC $03:99C0
03:99BD   8   8   JSR $8BFF         ; Attempt the shared $10 effect.
03:99C0   8   8   JSL $08C673       ; Advance the entry script after the possible request.
03:99C4   8   8   RTS
```

### 03:9CE8

Existing ownership check and Z contract.

```asm
; Source    M   X   Instruction       Interpretation
03:9CE8   8   8   BIT $0CD8         ; BIT copies the singleton claim bit into V.
03:9CEB   8   8   BVC $03:9CF2      ; V clear returns zero.
03:9CED   8   8   LDA #$14
03:9CEF   8   8   JMP $9E2E         ; Install Shoot. The phase clear at $03:9E30 leaves Z clear from A=$14.
```

### 03:9CF2

Unoccupied return.

```asm
; Source    M   X   Instruction       Interpretation
03:9CF2   8   8   LDA #$00          ; A=0 sets Z for an unclaimed vehicle.
03:9CF4   8   8   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-actor-rideroid-g.md`
- `docs/parity/native-code/x2/x2-pool-fa37-21.md`
- `docs/parity/native-code/x2/x2-shared-038128.md`
- `docs/parity/native-code/x2/x2-shared-038634.md`
- `docs/enemies/native/review/X2-RideroidG.md`
- `XSharp.Enemies.X2/Enemies/Functional/RideroidG.cs`
- `XSharp.Enemies.X2/Enemies/Functional/RideroidGMotion.cs`
- `XSharp.Enemies.X2/Enemies/Functional/RideroidGAnimation.cs`
- `XSharp.Tests/X2RideroidGReviewTests.cs`
- `tools/parity/test_x2_bank03_rabbit.py`
- `tools/parity/test_x2_bank03_rideroid.py`

## Open questions

- Use boarding_race_samples with stage 8 event 13 and the unmodified foreground. The initial player X relative to the pilot is −32 or +32. The singleton runs ahead of the pilot slots on each controlled visit. The pilot arms on 1, selects Board on 61 and launches on 62. Align the player with the settled singleton only on the first landing poll, visit 94 or 96. Before the pilot action the respective origins are (624,1870) and (558,1875.75). Occupancy adds (+256,+832) or (−256,+960) Q8 before terrain, keeps pilot HP 3 and leaves the player at raw HP $8E with $0A7B changing from $AC to $8E. Without that alignment the change is (0,−2048) Q8, pilot HP 48, player HP 16.
- With alignment from the start, the first eligible singleton poll sets its bit on visit 30. Wait yields to Shoot that same visit. The shot activates at (611,1864) or (573,1864) on visit 49 after nineteen Shoot visits. Independently, Enter requests one effect $10 parameter $13 on local visit 29 and selects Pause on 30. The isolated Wait control checks all four X bounds, masked HP and occupancy overriding an early Board.
- RideroidGMotion.Advance selects Shoot in the occupied Board branch with Delta still zero. The two landing cases isolate movement before terrain and the native contact order. The test fixes player coordinates and does not establish how often a controller-driven player can win on the last poll. The initial placement and takeoff-direction differences remain in the actor review.
