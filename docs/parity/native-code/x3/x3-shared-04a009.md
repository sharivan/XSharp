# X3 — Ride armor pilot animation follows the vehicle visit

$04:A009 (headerless file offset $022009). The mounted player receives pending $AC. Action $2C initializes only when the pilot substate is zero, then advances the selected animation in that same visit. The vehicle can clear that substate again before the player task. The controlled jump changes the pilot selector one visit after the input and begins moving eight visits after that selector change.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Vehicle | +$3E | 1 | Gate for both pilot writes. | `03:A267` |
| Player | +$03 | 1 | Zero requests reinitialization. The active state holds one. | `03:A26E`, `04:A009`, `04:A00D` |
| Player | +$7B | 1 | Vehicle-selected pose, zero initially and three after the jump request in the fixture. | `03:A26B`, `04:A015` |
| Player | +$AC | 1 | Player flag byte at $0A84. Bit two clears on initialization. | `04:A011` |
| Player | +$BE | 1 | Player byte at $0A96 cleared when the substate was zero. Its wider purpose remains open. | `04:A013` |
| Player | +$AD | 1 | Cached animation selector at $0A85. | `04:A017` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `04:8277` | `09 A0` | `04` | `04:A009` | `04:8241` | Pending $AC resolves to action $2C when the request gate accepts it. |
| `04:A018` | `F4 B8` | `04` | `04:B8F4` | `04:A017` | Install the script selected by the vehicle. |
| `04:A01B` | `FB B8` | `04` | `04:B8FB` | `04:A01A` | Advance on both first and continuing visits. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 04:823F

Read the current player action in byte mode after the request gate. D=$09D8, DBR=$06, M8/X8.

```asm
; Source    M   X   Instruction       Interpretation
04:823F   8   8   LDX $02           ; Load an even byte offset. Admission at $04:822B has already cleared the substate.
04:8241   8   8   JSR ($824B,X)     ; The table is read in program bank $04. The selected routine returns here through RTS.
```

### 03:A267

Vehicle direct page $0CC8. The successful path changes two player bytes before returning.

```asm
; Source    M   X   Instruction       Interpretation
03:A267   8   8   LDX $3E           ; Read vehicle +$3E. LDX preserves the selector in byte A.
03:A269   8   8   BNE $03:A271      ; A nonzero value suppresses both stores.
03:A26B   8   8   STA $0A53         ; Write the selector to player +$7B. Pending action is the distinct player +$A3.
03:A26E   8   8   STZ $09DB         ; Reset player +$03. A later action $2C in the same scheduler pass reads this zero.
03:A271   8   8   RTS
```

### 04:A009

Player direct page $09D8. Initialize on zero and then advance once.

```asm
; Source    M   X   Instruction       Interpretation
04:A009   8   8   LDX $03           ; LDX reads player +$03 in byte width.
04:A00B   8   8   BNE $04:A01A      ; A nonzero substate skips the reset and initialization, even if the selected pose did not change.
04:A00D   8   8   INC $03           ; The initialized substate is a one-byte latch set to one.
04:A00F   8   8   LDA #$04
04:A011   8   8   TRB $AC           ; Clear bit two of player +$AC. TRB also sets Z from the old bit, which is not tested here.
04:A013   8   8   STZ $BE           ; Clear player +$BE before selecting the animation.
04:A015   8   8   LDA $7B           ; Read $0A53 as an animation selector.
04:A017   8   8   JSR $B8F4         ; Store it at +$AD and install the script via $04:B967.
04:A01A   8   8   JMP $B8FB         ; Tail jump to the animation clock. The first visible timer is already decremented.
```

## Sources

- `docs/parity/native-code/x3/x3-player-states.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-shared-03960e.md`
- `docs/parity/native-code/x3/x3-pool-f7a8-22.md`
- `docs/parity/native-code/x3/x3-boss-victory.md`
- `XSharp/Engine/Entities/Player.cs`
- `XSharp/Engine/Entities/Objects/ChimeraRideArmor.cs`
- `tools/parity/test_x3_vehicle_controls.py`

## Open questions

- Regression. test_x3_player_requests.py resumes the regular scheduler with the first model boarded, the omitted player visit still pending and no unrelated actors. At t1 and t5 $03:A26E precedes $04:A009, $04:A017 and $04:A01A. The player is in $2C/01 after every visit from t1 to t13. Supplying the mapped Jump edge at t4 selects vehicle phase $08/00, then $08/02 at t5 and $08/04 at t13. The integer anchors remain equal and both Y values change from 1439 to 1433 at t13.
- The pilot marker is $80 through t4. Reinitialization at t5 gives timer three and marker zero. Images are 0 through t7, 16 through t11 and 18 at t12 with marker $81. This is a separate animation from the vehicle body. On this path the vehicle runs before the player. The separate dialogue and capsule writers in the companion tests run afterwards.
- Player.MountVehicle hides the player while ChimeraRideArmor.SynchronizeRider aligns its position and the vehicle selects its own pose. Position agreement does not establish corresponding pilot image or marker timing. Verify the composite presentation and order of vehicle input delivery in engine traces. The supplied mapped buttons and skipped pre-boarding player visits leave the earlier approach open.
