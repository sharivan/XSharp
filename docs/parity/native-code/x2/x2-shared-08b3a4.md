# X2 — The Rabbit rider initializes the selected pose and advances it on the same pass

Entry `$08:B3A4` at file offset `$0433A4` in the unheadered image. X2 USA. $08:9631 reads the action $2C word at $08:9660. D=$09D8, DBR=$06, M8/X8. An admitted $AC request first clears +$03. At zero this step increments +$03 to one and initializes the selector in +$7B through $08:C65A. Every visit then advances the current script through $08:C65F, including the one that initialized it. A nonzero +$03 suppresses selection even if +$7B changed. Script setup and advance preserve processor status at their long-call boundaries. The opcode after each local veneer is RTS. No movement or submission lives in this action. Five separate one-RTS table targets provide dispatch controls.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player at D | +$03 | 1 | Initialization latch. The producer can clear the byte even when the selector stays unchanged. | `08:B3A4`, `08:B3A8` |
| Player at D | +$7B | 1 | Selector read only on the zero-step path. Actor +$3E can inhibit its writer. | `08:B3AA`, `08:B3AC` |
| Player at D | +$13 | 1 | Record duration loaded by setup and decreased by advance on the same visit. | `08:B3AC`, `08:B3AF` |
| Player at D | +$14 | 2 | Live record offset in bank $2F, preserved across visits until a redirect or a fresh selector. | `08:B3AC`, `08:B3AF` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `08:B3AD` | `5A C6` | `08` | `08:C65A` | `08:B3AC` | Initialize the selector in the current player group and return here. |
| `08:B3B0` | `5F C6` | `08` | `08:C65F` | `08:B3AF` | Tail to the common advance veneer even on the initialization pass. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 08:B3A4

Action $2C. A zero step consumes the selector then falls through to an advance.

```asm
; Source    M   X   Instruction       Interpretation
08:B3A4   8   8   LDX $03           ; Read the player substep. Nonzero is a latch, not a pointer displacement here.
08:B3A6   8   8   BNE $08:B3AF      ; Any nonzero value skips initialization.
08:B3A8   8   8   INC $03           ; Latch one before the selector service.
08:B3AA   8   8   LDA $7B           ; Load the current producer byte at $0A53, separate from the action request at $0A7B.
08:B3AC   8   8   JSR $C65A         ; Initialize the selector in the current player group and return here.
08:B3AF   8   8   JMP $C65F         ; Tail to the common advance veneer even on the initialization pass.
```

### 08:B3B2

Separate action $2E dispatch control.

```asm
; Source    M   X   Instruction       Interpretation
08:B3B2   8   8   RTS               ; Return immediately, with no local writes or script advance.
```

### 08:B3B4

Separate action $30 dispatch control.

```asm
; Source    M   X   Instruction       Interpretation
08:B3B4   8   8   RTS               ; Return immediately, with no local writes or script advance.
```

### 08:B5B4

Separate action $32 dispatch control.

```asm
; Source    M   X   Instruction       Interpretation
08:B5B4   8   8   RTS               ; Return immediately, with no local writes or script advance.
```

### 08:B3B3

Separate action $3C dispatch control.

```asm
; Source    M   X   Instruction       Interpretation
08:B3B3   8   8   RTS               ; Return immediately, with no local writes or script advance.
```

### 08:B3B5

Separate action $3E dispatch control.

```asm
; Source    M   X   Instruction       Interpretation
08:B3B5   8   8   RTS               ; Return immediately, with no local writes or script advance.
```

## Sources

- `docs/parity/native-code/x2/x2-player-states.md`
- `docs/parity/native-code/x2/x2-shared-038128.md`
- `docs/parity/native-code/x2/x2-shared-03818f.md`
- `docs/parity/native-code/x2/x2-shared-0383c9.md`
- `docs/parity/native-code/x2/x2-pool-f90d-19.md`
- `docs/parity/native-code/x2/x2-service-08c690.md`
- `docs/parity/native-code/x2/x2-shared-02a305.md`
- `docs/parity/native-code/x1/x1-ride-armor.md`
- `docs/parity/native-code/x3/x3-shared-04a009.md`
- `tools/parity/test_x2_bank03_rabbit.py`
- `tools/parity/test_x3_player_requests.py`
- `XSharp.Enemies.X2/Enemies/Functional/RideroidG.cs`
- `XSharp/Engine/Entities/IPlayerVehicle.cs`
- `XSharpShared/Engine/Players/X2/NativeAnimation.cs`
- `tools/parity/test_x2_scripted_actions.py`

## Open questions

- Start from stage six event 11, type three $2F, argument one, in the untouched foreground. Use the boarding test through visit 31 with player X aligned to the slot and then activate the player. The focused clock begins at the following singleton pass, $09CC=32. Run $00:CE8C through the player call, stopping at $00:CEA8. The singleton executes before the player. $03:8831 and $03:8834 post a selector and clear the player substep before the action dispatch can see them.
- On relative visits one and two the armor publishes nine twice, while only the first queues $AC. Both produce $2F:D2B1 with seven visits left. The repeated value restarts its timer. At 29 the player has marker one, then at 30 marker $80. At 32 selector zero initializes $D224 with 15 left. Right held from 37 triggers selector one on 38, giving $D229 with five left. $1FD0 bit zero selects player group $6B instead of $6A. The measured offsets and timers agree for both groups. The direct control keeps +$03 set and changes only +$7B. The old $D229 script continues until the vehicle can publish again.
- The stage assignment, singleton, player resources and foreground are real CPU paths. Positioning and activation of the player are controlled. Other pools and final composition are omitted. The historical RideroidG uses the generic controller in ArmorOnly mode. A Rabbit player implementation needs the rider selector reset separately from the vehicle's own script, including repeated identical requests. The X1 armor writes action $2C directly at $83:8607. The X3 Chimera also resets the rider substep before $04:A009. Neither comparison implies identical pose numbers or timings.
- Actions $2E, $30, $32, $3C and $3E each select a different RTS. Dispatching with step $FE leaves the step and timer unchanged. The caller's LDX sets X and updates N/Z while retaining C and V. These controls establish only local inactivity, since the wider player pass still has common work.
