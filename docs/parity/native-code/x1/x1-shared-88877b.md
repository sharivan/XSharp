# X1 — Sting Chameleon hit, recoil selection and contact cadence

X1 USA v1.0, $88:877B at headerless file offset $04077B. This closes the positive, nonzero result branch of x1-sting-chameleon. The receiver has already taken damage. The caller loads a 60-visit recovery on a fresh hit, redirects action for columns $0D and $16, then immediately consumes one count. Body contact is skipped at 59 and first requested at 56. A pursuit reveal can take a lethal hit on its very first visible visit.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| D = $0E68 | +$02 | 2 | Action and phase offsets. | `88:870E`, `88:8796`, `88:8798`, `88:8C8F`, `88:8C9C`, `88:8CE1`, `88:8CEE` |
| D = $0E68 | +$11 | 1 | Facing bit six and cadence mask $0E. | `88:87AB`, `88:8C9E` |
| D = $0E68 | +$1A | 5 | Horizontal and upward signed words, then acceleration byte. | `88:8CAC`, `88:8CB1`, `88:8CB7` |
| D = $0E68 | +$28 | 1 | Damage response row. | `88:8739`, `84:9E1E` |
| D = $0E68 | +$2F | 1 | Airborne. | `88:8CBB`, `88:8CE3` |
| D = $0E68 | +$30 | 1 | Suppression mirror. | `88:873B`, `88:87B7` |
| D = $0E68 | +$33 | 1 | Hit recovery visits. | `88:8733`, `88:877B`, `88:8787`, `88:879A`, `88:879F` |
| D = $0E68 | +$37 | 1 | Cloak gate. | `88:8713`, `88:87A1`, `88:87AD`, `88:87B5` |
| Low WRAM | $1F1D | 3 | Winning weapon column and slot word. | `88:8789`, `84:9E12`, `84:9E35` |
| Low WRAM | $0BCF | 1 | Player health, low seven bits. | `88:873D` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `88:87C1` | `59 89` | `88` | `88:8959` | `88:8710` | Pursuit action. |
| `88:87C9` | `8F 8C` | `88` | `88:8C8F` | `88:8710` | Recoil action. |
| `88:8C94` | `9A 8C` | `88` | `88:8C9A` | `88:8C91` | Offset $00. Setup. |
| `88:8C96` | `C4 8C` | `88` | `88:8CC4` | `88:8C91` | Offset $02. Flight. |
| `88:8C98` | `E6 8C` | `88` | `88:8CE6` | `88:8C91` | Offset $04. Landing. |
| `88:8718` | `9A 87` | `88` | `88:879A` | `88:8717` | Hidden path still decrements recovery. |
| `88:8745` | `43 9B 84` | encoded | `84:9B43` | `88:8744` | Stop on the first qualifying overlap and resolve its response. |
| `88:8782` | `A2 88 80` | encoded | `80:88A2` | `88:8781` | Queue request $13. |
| `88:87B2` | `03 9B 84` | encoded | `84:9B03` | `88:87B1` | Request body contact. Independent receiver and player gates still apply. |
| `88:87BA` | `B4 80 82` | encoded | `82:80B4` | `88:87B9` | Tail into presentation. Low A is the cloak byte, N and Z from the last load. |
| `88:8CC0` | `07 8F 84` | encoded | `84:8F07` | `88:8CBF` | Select pose two. |
| `88:8CC5` | `E8 81 82` | encoded | `82:81E8` | `88:8CC4` | Apply movement. |
| `88:8CC9` | `EA 8E 84` | encoded | `84:8EEA` | `88:8CC8` | Advance pose. |
| `88:8CD6` | `BE 91 84` | encoded | `84:91BE` | `88:8CD5` | Resolve terrain. |
| `88:8CE7` | `EA 8E 84` | encoded | `84:8EEA` | `88:8CE6` | Keep advancing the current pose. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `86:EF41` | `036F41` | `84:9E25` | 2 | 2 | 2 | 4 | Operand `86:EF37`, first byte index 10. Rows five and six. Add relative words $0064 and $00DC to this base. |
| `86:EF9B` | `036F9B` | `84:9E40` | 30 | 1 | 1 | 30 | Operand `86:EF37`, first byte index 100. Recovery row at $86:EF9B. Only column $1B is nonzero, damage $7F. |
| `86:F013` | `037013` | `84:9E40` | 30 | 1 | 1 | 30 | Operand `86:EF37`, first byte index 220. Normal row at $86:F013. Columns $0D and $16 give three and four. Column four deals 32 and $1B deals $7F. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 88:870E

Actor D, DBR $86, M8/X8, binary mode. Reuse the x1-sting-chameleon combat wrapper.

```asm
; Source    M   X   Instruction       Interpretation
88:870E   8   8   LDX $02
88:8710   8   8   JSR ($87BD,X)     ; Action executes before the hit test.
88:8713   8   8   LDA $37
88:8715   8   8   BEQ $88:871A      ; Current +$37 zero admits the weapon preparation.
88:8717   8   8   JMP $879A         ; Hidden path still decrements recovery.
```

### 88:8731

After the current pose selected +$20.

```asm
; Source    M   X   Instruction       Interpretation
88:8731   8   8   LDX #$06
88:8733   8   8   LDA $33
88:8735   8   8   BEQ $88:8739
88:8737   8   8   LDX #$05          ; Old recovery selects row five. Otherwise row six.
88:8739   8   8   STX $28
88:873B   8   8   STZ $30           ; Clear weapon suppression regardless of its earlier value.
88:873D   8   8   LDA $0BCF
88:8740   8   8   AND #$7F
88:8742   8   8   BEQ $88:879A      ; Player low seven health bits must be nonzero.
88:8744   8   8   JSL $849B43       ; Stop on the first qualifying overlap and resolve its response.
88:8748   8   8   BEQ $88:879A      ; Z set skips the fresh-hit path.
88:874A   8   8   BPL $88:877B      ; N clear and Z clear selects the missing branch. N set instead enters the defeat path at $874C before decrement.
```

### 88:877B

Fresh hit.

```asm
; Source    M   X   Instruction       Interpretation
88:877B   8   8   LDA $33
88:877D   8   8   BNE $88:879A      ; A positive result with recovery already active does not restart it.
88:877F   8   8   LDA #$13
88:8781   8   8   JSL $8088A2       ; Queue request $13.
88:8785   8   8   LDA #$3C
88:8787   8   8   STA $33           ; Load 60.
88:8789   8   8   LDA $1F1D         ; Read the winning weapon column, distinct from the resolved damage.
88:878C   8   8   CMP #$0D
88:878E   8   8   BEQ $88:8794      ; Column $0D selects recoil.
88:8790   8   8   CMP #$16
88:8792   8   8   BNE $88:879A      ; Column $16 does too. Others keep the action selected earlier this visit.
88:8794   8   8   LDA #$0C
88:8796   8   8   STA $02           ; Redirect the next combat dispatch to $8C8F.
88:8798   8   8   STZ $03           ; Select its first phase.
```

### 88:879A

Shared end of combat update in x1-sting-chameleon.

```asm
; Source    M   X   Instruction       Interpretation
88:879A   8   8   LDA $33
88:879C   8   8   BEQ $88:87AD      ; No timer bypasses both decrement and flag clear.
88:879E   8   8   DEC A
88:879F   8   8   STA $33           ; Fresh hit already reaches 59.
88:87A1   8   8   LDX $37
88:87A3   8   8   BNE $88:87B5      ; The cloak gate skips contact at every count.
88:87A5   8   8   AND #$03
88:87A7   8   8   BNE $88:87B5      ; Visible recovery allows one in four calls, including on reaching zero.
88:87A9   8   8   LDA #$0E
88:87AB   8   8   TRB $11           ; Clear bits $0E of presentation flags only on that cadence.
88:87AD   8   8   LDA $37
88:87AF   8   8   BNE $88:87B5
88:87B1   8   8   JSL $849B03       ; Request body contact. Independent receiver and player gates still apply.
88:87B5   8   8   LDA $37
88:87B7   8   8   STA $30           ; Mirror current suppression.
88:87B9   8   8   JML $8280B4       ; Tail into presentation. Low A is the cloak byte, N and Z from the last load.
```

### 88:8C8F

Recoil action.

```asm
; Source    M   X   Instruction       Interpretation
88:8C8F   8   8   LDX $03
88:8C91   8   8   JMP ($8C94,X)     ; Indexed short jump by substate.
```

### 88:8C9A

Recoil setup on the following update.

```asm
; Source    M   X   Instruction       Interpretation
88:8C9A   8   8   LDA #$02
88:8C9C   8   8   STA $03
88:8C9E   8   8   LDA $11
88:8CA0   8   8   ASL A
88:8CA1   8   8   ASL A             ; Carry receives original facing bit six.
88:8CA2   8   8   REP #$20
88:8CA4  16   8   LDA #$0100
88:8CA7  16   8   BCC $88:8CAC      ; Clear chooses +$0100 horizontal velocity. Set chooses -$0100.
88:8CA9  16   8   LDA #$FF00
88:8CAC  16   8   STA $1A
88:8CAE  16   8   LDA #$0200
88:8CB1  16   8   STA $1C           ; Initial upward speed $0200.
88:8CB3  16   8   SEP #$20
88:8CB5   8   8   LDA #$40
88:8CB7   8   8   STA $1E           ; Acceleration $40.
88:8CB9   8   8   LDA #$FF
88:8CBB   8   8   STA $2F           ; Mark airborne.
88:8CBD   8   8   LDA #$02
88:8CBF   8   8   JSL $848F07       ; Select pose two.
88:8CC3   8   8   RTS
```

### 88:8CC4

Flight.

```asm
; Source    M   X   Instruction       Interpretation
88:8CC4   8   8   JSL $8281E8       ; Apply movement.
88:8CC8   8   8   JSL $848EEA       ; Advance pose.
88:8CCC   8   8   REP #$20
88:8CCE  16   8   LDA #$C771
88:8CD1  16   8   STA $20           ; Use the flight box for the terrain step.
88:8CD3  16   8   SEP #$20
88:8CD5   8   8   JSL $8491BE       ; Resolve terrain.
88:8CD9   8   8   LDA $2B
88:8CDB   8   8   AND #$04
88:8CDD   8   8   BEQ $88:8CE5      ; Bit two clear keeps the current substate.
88:8CDF   8   8   LDA #$04
88:8CE1   8   8   STA $03
88:8CE3   8   8   STZ $2F           ; Landing selects offset four and clears airborne.
88:8CE5   8   8   RTS
```

### 88:8CE6

Landing.

```asm
; Source    M   X   Instruction       Interpretation
88:8CE6   8   8   JSL $848EEA       ; Keep advancing the current pose.
88:8CEA   8   8   LDA $0F
88:8CEC   8   8   BPL $88:8CF2      ; Wait while the marker is nonnegative.
88:8CEE   8   8   STZ $02           ; Negative marker returns to action zero.
88:8CF0   8   8   STZ $03
88:8CF2   8   8   RTS
```

### 84:9E10

Shared hit resolver, M8/X16, D unchanged. See x1-actor-62 and x1-pool-f6a5-1d for other receivers.

```asm
; Source    M   X   Instruction       Interpretation
84:9E10   8  16   REP #$20
84:9E12  16  16   STX $1F1E         ; Remember the overlapping slot.
84:9E15  16  16   LDA $000A,X
84:9E18  16  16   AND #$00FF
84:9E1B  16  16   STA $0000
84:9E1E  16  16   LDA $28
84:9E20  16  16   AND #$00FF
84:9E23  16  16   ASL A
84:9E24  16  16   TAY
84:9E25  16  16   LDA $EF37,Y       ; Relative row pointer indexed by twice the receiver selector.
84:9E28  16  16   CLC
84:9E29  16  16   ADC $0000         ; Add column.
84:9E2C  16  16   TAY
84:9E2D  16  16   SEP #$20
84:9E2F   8  16   STZ $0005
84:9E32   8  16   LDA $0000
84:9E35   8  16   STA $1F1D         ; Publish the column.
84:9E38   8  16   LDA #$01
84:9E3A   8  16   STA $0004
84:9E3D   8  16   LDA #$00
84:9E3F   8  16   XBA
84:9E40   8  16   LDA $EF37,Y       ; Read response byte from DBR $86. The two 30-column regions checked here contain no negative response.
84:9E43   8  16   BPL $84:9E53
```

## Sources

- `docs/parity/native-code/x1/x1-sting-chameleon.md`
- `docs/parity/native-code/x1/x1-shared-888e4f.md`
- `docs/parity/native-code/x1/x1-actor-62.md`
- `docs/parity/native-code/x1/x1-pool-f6a5-1d.md`
- `docs/parity/native-code/x1/x1-service-849b03.md`
- `docs/parity/native-code/x1/x1-shared-8088a2.md`
- `XSharp.Bosses.X1/Controllers/StingChameleonControl.cs`
- `XSharp.Tests/X1StingChameleonControlTests.cs`
- `tools/parity/test_x1_bank80_successors.py`

## Open questions

- Regression case. Use an overlapping weapon in slot $1228 on each of 30 columns with old recovery 0, 1, 2, 4, 5 and 59. Check row, remaining HP, defeat, recoil, contact request and mask. During pursuit hold set +$30 = +$37 = 1 and +$34 = 2. Two visits later $88:8ADA clears +$37, $873B clears +$30 and the live hit resolver takes column $1B before the first visible update ends.
- StingChameleonControl.Step agrees on 60 becoming 59, lethal precedence and recoil setup on the next visit. Its wasHidden gate delays the tested reveal hit, as expected by Column1BWaitsUntilTheUpdateAfterReveal. It also reports BodyContact whenever visible after a nonlethal hit, even at 59. Native $84:9B03 is skipped at that count. Compare service admission separately from actual damage and determine whether a host consumer applies another gate.
- The probes execute the real weapon scan, response and body request path with a fixed overlapping descriptor, suppress player damage and stop before presentation. The synthetic overlap checks each response without asserting that every weapon can reach this room. Flight duration, terrain and other games need separate comparisons.
