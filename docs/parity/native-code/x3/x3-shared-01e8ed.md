# X3 — Heart Tank motion before contact and the three miss exits

$01:E8ED (headerless file offset $00E8ED). The RTL is the miss from $01:E8DF. Item D, DBR $06, M8/X8. Mode +$01=$02 runs $01:E897, refreshes +$20 and selects $01:E8A7, E8EE, E92D or E95B from +$02=0/2/4/6. See x3-shared-01dabd for those pointers and x3-life-cycle for the contact and ownership path. These blocks account for the initial drop and the exits around that path.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Heart Tank D | +$02 | 1 | Secondary selector, then current acquisition state when equal to six. | `01:E8D0`, `01:E8F8` |
| Heart Tank D | +$03 | 1 | Motion initialization latch, reused after a collecting overlap. | `01:E8A7`, `01:E8AB` |
| Heart Tank D | +$1A | 2 | Signed horizontal speed in 1/256 px per visit. | `01:E8AF` |
| Heart Tank D | +$1C | 2 | Signed vertical speed in the same units, positive up. | `01:E8B1`, `01:E8CA`, `01:E8D2`, `01:E8D4`, `01:E900`, `01:E90A` |
| Heart Tank D | +$1E | 2 | Gravity word written as two bytes. | `01:E8B7`, `01:E8B9` |
| Heart Tank D | +$2B | 1 | Cached contacts. $08 above, $04 below. | `01:E8BC`, `01:E8EE` |
| Heart Tank D | +$2F | 1 | Setup copy cleared on the supported transition. | `01:E8F4` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `01:E8C3` | `F8 D6 02` | encoded | `02:D6F8` | `01:E8C2` | First integration. |
| `01:E8C7` | `36 D6 02` | encoded | `02:D636` | `01:E8C6` | First contact refresh. |
| `01:E8FB` | `F8 D6 02` | encoded | `02:D6F8` | `01:E8FA` | Drop integration. |
| `01:E90F` | `36 D6 02` | encoded | `02:D636` | `01:E90E` | Drop contact refresh. |
| `01:E929` | `4A B9 04` | encoded | `04:B94A` | `01:E928` | Finish a drop miss. |
| `01:E957` | `4A B9 04` | encoded | `04:B94A` | `01:E956` | Finish a rest miss. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 01:E8A7

Initialize the motion words once, after item initialization.

```asm
; Source    M   X   Instruction       Interpretation
01:E8A7   8   8   LDX $03           ; Step byte within the first active phase. A nonzero value skips setup.
01:E8A9   8   8   BNE $01:E8BC
01:E8AB   8   8   INC $03           ; Set one before resetting speed. No translation or contact test on this visit.
01:E8AD   8   8   REP #$20
01:E8AF  16   8   STZ $1A           ; M16 clears both horizontal speed bytes.
01:E8B1  16   8   STZ $1C           ; Both vertical speed bytes also start at zero.
01:E8B3  16   8   SEP #$20
01:E8B5   8   8   LDA #$37          ; M8. Gravity is 55 subpixels per visit squared.
01:E8B7   8   8   STA $1E
01:E8B9   8   8   STZ $1F           ; Explicit high zero. STZ leaves N/Z from the immediate load.
01:E8BB   8   8   RTL
```

### 01:E8BC

Exit on stored ceiling contact or a downward speed.

```asm
; Source    M   X   Instruction       Interpretation
01:E8BC   8   8   LDA $2B
01:E8BE   8   8   BIT #$08          ; Immediate BIT updates Z only. Bit 3 bypasses both long calls.
01:E8C0   8   8   BNE $01:E8CE
01:E8C2   8   8   JSL $02D6F8       ; Apply gravity and translation. Positive vertical speed is up.
01:E8C6   8   8   JSL $02D636       ; Probe the environment before testing the resulting sign.
01:E8CA   8   8   LDA $1D
01:E8CC   8   8   BPL $01:E8D7      ; Nonnegative high byte continues at the existing contact test. Supply upward speed to exercise that path.
01:E8CE   8   8   LDA #$02          ; Enter the drop phase for the next dispatch.
01:E8D0   8   8   STA $02
01:E8D2   8   8   STZ $1C           ; Reset only speed. The first 55 downward subpixels survive.
01:E8D4   8   8   STZ $1D
01:E8D6   8   8   RTL               ; N/Z from LDA #$02. No collection test on this exit.
```

### 01:E8ED

Initial phase miss.

```asm
; Source    M   X   Instruction       Interpretation
01:E8ED   8   8   RTL               ; Return immediately with Z set by the tested helper. No $04:B94A call here.
```

### 01:E8EE

Select rest from prior support and still finish this drop visit.

```asm
; Source    M   X   Instruction       Interpretation
01:E8EE   8   8   LDA $2B
01:E8F0   8   8   BIT #$04          ; Test cached support. The fresh probe is at $E90E.
01:E8F2   8   8   BEQ $01:E8FA
01:E8F4   8   8   STZ $2F           ; Consume the setup copy and schedule rest on support.
01:E8F6   8   8   LDA #$04
01:E8F8   8   8   STA $02
01:E8FA   8   8   JSL $02D6F8       ; Both branches integrate this visit. Stored speed limiting follows movement.
01:E8FE   8   8   REP #$20
01:E900  16   8   LDA $1C
01:E902  16   8   CMP #$FB00        ; M16. BPL uses bit 15 of the wrapped difference. For ordinary downward motion this preserves speeds down to -1280.
01:E905  16   8   BPL $01:E90C
01:E907  16   8   LDA #$FB00
01:E90A  16   8   STA $1C           ; Clamp the retained word, without retroactively shortening this displacement.
01:E90C  16   8   SEP #$20
01:E90E   8   8   JSL $02D636       ; M8 again. Refresh contacts before $E912 and the test at $E916.
```

### 01:E928

Finish the drop miss from $01:E91A.

```asm
; Source    M   X   Instruction       Interpretation
01:E928   8   8   JSL $04B94A       ; Run the ordinary item animation helper, then return with its side effects. Success bypasses this call.
01:E92C   8   8   RTL
```

### 01:E956

Finish the rest miss from $01:E948.

```asm
; Source    M   X   Instruction       Interpretation
01:E956   8   8   JSL $04B94A       ; Run the ordinary item animation helper, then return with its side effects. Success bypasses this call.
01:E95A   8   8   RTL
```

## Sources

- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-shared-01dabd.md`
- `docs/parity/native-code/x3/x3-life-cycle.md`
- `XSharp/Engine/Entities/Items/HeartTank.cs`
- `XSharp/Engine/BaseEngine.cs`
- `tools/parity/test_x3_bank01_pickups.py`

## Open questions

- Regression. test_x3_life_successors places all eight family-zero ID $0B records against their static foreground, plus the two alternate layouts for stages 02 and 03. With no player, phase four first appears on item visit 5 for 01, 02, 04, 05, 06 and 07, on visit 10 for 03 and 08. Center Y relative to placement is -1 except 04 at -9 and 03/08 at +3. Retained downward speeds are 110 and 385 respectively. Supplied upward motion, ceiling bit and high drop speeds are isolated controls. For an initial -1270, displacement is +1325 before the retained -1280 clamp.
- Full item-pass control. Stage 01 #86 enters through the camera column, slot $1518, record $7E:FBB0. After 14 player-free passes, supply a standing player at (5856,1095) with HP 8/16. Contact t0 sets mask $01 in $1FD4, $1F4F=6 and seven holds. At t80 the wait expires. At t84 and t88 capacity rises before current HP. Raw HP becomes $89 then $8A. At t89 the holds and latch clear, at t90 the slot clears. The placement marker stays one. The seven attribute addresses read back the prior CPU stores from a supplied $34 baseline. These are CPU visits with no player update, interrupts or modeled chip behavior.
- Boundaries. Capacity 31 limits the sequence to one gain. At 32 the mask still commits but no hold starts, and zero low HP at ordinary overlap instead misses. Zero low HP supplied at t81 skips the gain and countdown but still reaches the attribute toggle before release. The same item on fresh admission with the mask set retires without another grant.
- XSharp. HeartTank.NativeTiming restricts its dedicated motion logic to X1. For X3, BaseEngine.StartHeartTankAcquiring selects the generic freeze callback and HeartTankAcquiringStep increments current HP before capacity. Check that order, the cap and actual hold duration independently of rendered timing. The static foreground controls do not test moving carriers, player trajectories or scene-wide redraw.
