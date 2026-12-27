# X1 — Action $2C replays the rider selector on a cleared step

X1 USA 1.0. $81:8E75 maps to headerless file offset $008E75. The vehicle runs before the player through $80:D229. A successful entry at $83:817B changes the player box from $A552 to $BB56 and selects the rider group. $83:8181 and $83:84E5 call the same publisher on consecutive visits, both requesting script 9. $83:86EA writes A to $0C23 and $83:86ED clears $0BAB even if A is unchanged. The player consumes this request in the same update. Movement remains with the vehicle. $83:8747 replaces the integer coordinates and retains the two fractional bytes. $81:829C loads the action byte at +$02. The JMP at $81:829E reads a program-bank word without pushing a new address. D=$0BA8, DBR=$86, PBR=$81, M8, X8 and binary arithmetic. The player phase owns the RTS frame. Both widths are 8 on return. A, X, Y and arithmetic flags are scratch.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player direct page $0BA8 | +$03 | 1 | Setup latch. The vehicle publisher clears it at $83:86ED. Zero becomes one here. | `81:8E75`, `81:8E79` |
| Player direct page $0BA8 | +$7B | 1 | Rider script written at $83:86EA. Incoming A at the call to the initializer. | `81:8E7B`, `81:8E7D` |
| Player direct page $0BA8 | +$13 | 1 | Animation delay. Consumed immediately by the animation service. | `81:8E7D`, `81:8E81` |
| Player direct page $0BA8 | +$14 | 2 | Current script cursor. Script 9 starts at $D1DD for both admission groups. | `81:8E7D`, `81:8E81` |
| Player direct page $0BA8 | +$16 | 1 | Rider group retained from boarding. The player reads the selector separately. | `81:8E7D` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `81:82CD` | `75 8E` | `81` | `81:8E75` | `81:829E` | Player action $2C. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 81:829E

Link action $2C in the shared indexed jump.

```asm
; Source    M   X   Instruction       Interpretation
81:829E   8   8   JMP ($82A1,X)     ; For X=$2C the jump reads the word at $81:82CD.
```

### 81:8E75

Separate the setup latch from the animation selector, then tick once.

```asm
; Source    M   X   Instruction       Interpretation
81:8E75   8   8   LDX $03           ; X receives the byte step, setting N/Z.
81:8E77   8   8   BNE $81:8E81      ; Any nonzero step skips setup. No comparison with the previous selector.
81:8E79   8   8   INC $03           ; Mark this request consumed before the nested calls.
81:8E7B   8   8   LDA $7B           ; Fetch the script selected by the earlier vehicle pass.
81:8E7D   8   8   JSL $848F07       ; Set up group +$16 and the chosen script. $1F99 bit 0 distinguished groups $6A/$6B at boarding.
81:8E81   8   8   JSL $848EEA       ; Tick on both paths, including the setup visit. $07 remains from an initial delay of eight.
81:8E85   8   8   RTS               ; Return to the player phase. No velocity integration in these seven instructions.
```

## Sources

- `docs/parity/native-code/x1/x1-player-states.md`
- `tools/parity/test_x1_ride_boarding.py`
- `XSharp/Engine/Entities/Player.cs`
- `docs/parity/native-code/x1/x1-ride-armor.md`
- `docs/parity/native-code/x1/x1-actor-armor-soldier.md`
- `tools/parity/test_x1_bank83_riders.py`
- `XSharp.Objects.X1/RideArmor.cs`
- `XSharp.Objects.X1/RideArmorControl.cs`
- `XSharp/Engine/BaseEngine.cs`
- `XSharp.Tests/ArmorSoldierIntegrationTests.cs`

## Open questions

- Regression in test_x1_ride_boarding starts at the stage 08 checkpoint 1 spawn with its foreground and event stream. Visits count from zero. Event 61 at $85:9BF5 enters on t67. Actor $2F/01 creates the empty vehicle on t68 at (4577,912), with X exactly 31 pixels left of the actor. Hold Left on t94..119. X=4576 at the end of t118 misses admission. X=4574+160/256 on t119 passes on t120. Separate integer controls admit (4575,923) and reject a one-pixel increase on either axis. The mounted position retains 160/256 in X and velocity −376 even though horizontal integration has stopped.
- Script 9 delays at t120..122 are 7,7,6. The first cursor change is t128, marker $80 at t160, vehicle transition at t161, first idle selector at t162. Changing only +$7B in the t122 fork keeps the old script. Up and Jump on t165 request dismount. The t166 check stops at $81:8526 before the cartridge access. This is a selected-pass replay with supplied initial stage state. It excludes READY, projectile, item and hardware timing.
- RideArmor.TryMount preserves velocity and queues the rider sprite. RideArmorRider.Advance tests a selector change. RideArmorControl.Enter maps both Empty and Mount to 9. Compare the first two calls around OnSpawn and the Alive guard in RideArmor before inferring a lost restart. The punch test covers a different selector transition. Matching cursor and delay across the managed spawn queue remains unmeasured. The vehicle code and group indices here are specific to the X1 slot.
