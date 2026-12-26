# X1 — Stage 05 checkpoint actor and the distinct player wait action $46

X1 USA v1.0, $84:9FF2 at headerless file offset $021FF2. Actor $48 requests player action $46 on contact before three pool reset calls. Action $46 shares the $1E controller but indexes a different movement row when unsupported. After grounding, only $46 skips the test that would reinitialize the action on loss of support. This extends x1-checkpoint-loader, x1-shared-84a2a7 and the $1E setup in x1-pool-f3cf-3f.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor direct page | +$02 | 1 | Actor secondary phase. | `87:C0DC` |
| Actor direct page | +$2C | 1 | Low contact latch. | `87:C0D6` |
| Actor direct page | +$33 | 2 | Actor Y on the accepted path. | `87:C0FC` |
| Low WRAM | $1F81 | 1 | Checkpoint two. | `87:C0E3` |
| D = $0BA8 | +$02 | 2 | Action and substate. | `84:9FE8`, `84:9FF4`, `84:9FF7`, `81:829C`, `81:8B4D`, `81:8B94`, `81:8BA0` |
| D = $0BA8 | +$1A | 4 | Signed horizontal and upward vertical speeds, in 1/256 pixel increments. | `81:9942`, `81:9947`, `81:8B8F` |
| D = $0BA8 | +$1E | 2 | Gravity and independent preexisting X deceleration. | `81:994E`, `81:8B8F` |
| D = $0BA8 | +$2F | 1 | Airborne latch. | `81:8B73`, `81:8B86` |
| D = $0BA8 | +$5E | 1 | Combined contact snapshot. Bit two means support. | `81:8B5C`, `81:8B7C`, `81:8B9A` |
| D = $0BA8 | +$64 | 1 | Actor-selected mode two. | `87:C0DE` |
| D = $0BA8 | +$69 | 1 | Bit six determines sign. | `81:993A` |
| D = $0BA8 | +$6E | 1 | Both wait setters write their action here. Other scene requests need not do so. | `84:9FEE`, `84:9FFA` |
| D = $0BA8 | +$6F | 1 | Ground selector. | `81:8B5A` |
| Group $00 at $AF:A210 | +$0044 | 2 | Selector $22. Add the word to the group base for $AF:A378. Initial duration 80, marker $00 and image $00. | `81:8B68`, `81:8B77`, `81:8B8A` |
| Group $00 at $AF:A210 | +$0050 | 2 | Selector $28. Add the word to the group base for $AF:A3D7. Initial duration 4, marker $82 and image $1B. | `81:8B68`, `81:8B77`, `81:8B8A` |
| Group $18 at $AF:A210 | +$0044 | 2 | Selector $22. Add the word to the group base for $AF:A378. Initial duration 80, marker $00 and image $00. | `81:8B68`, `81:8B77`, `81:8B8A` |
| Group $18 at $AF:A210 | +$0050 | 2 | Selector $28. Add the word to the group base for $AF:A3D7. Initial duration 4, marker $82 and image $1B. | `81:8B68`, `81:8B77`, `81:8B8A` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `81:82E7` | `4D 8B` | `81` | `81:8B4D` | `81:829E` | Player action $46. |
| `81:8B52` | `58 8B` | `81` | `81:8B58` | `81:8B4F` | Offset $00. Test support. |
| `81:8B54` | `7C 8B` | `81` | `81:8B7C` | `81:8B4F` | Offset $02. Airborne. |
| `81:8B56` | `94 8B` | `81` | `81:8B94` | `81:8B4F` | Offset $04. Grounded. |
| `81:82BF` | `4D 8B` | `81` | `81:8B4D` | `81:829E` | Player action $1E reuses this same controller. |
| `87:C0E7` | `F2 9F 84` | encoded | `84:9FF2` | `87:C0E6` | Request $46. |
| `87:C0EB` | `5F C3` | `87` | `87:C35F` | `87:C0EA` | Reset main actors except the current direct page. |
| `87:C0EE` | `8B A2 84` | encoded | `84:A28B` | `87:C0ED` | Clear projectile slots. |
| `87:C0F2` | `A7 A2 84` | encoded | `84:A2A7` | `87:C0F1` | Selective weapon and charge-effect reset. |
| `87:C101` | `42 C2` | `87` | `87:C242` | `87:C100` | Player attribute update on either path. |
| `81:8B69` | `07 8F 84` | encoded | `84:8F07` | `81:8B68` | Select $28. No displacement on this visit. |
| `81:8B6D` | `2A 99` | `81` | `81:992A` | `81:8B6C` | Index motion using the original action number. |
| `81:8B78` | `07 8F 84` | encoded | `84:8F07` | `81:8B77` | Select $22. |
| `81:8B8B` | `07 8F 84` | encoded | `84:8F07` | `81:8B8A` | Landing selects $22 and retains the speed words. |
| `81:8B90` | `74 81 82` | encoded | `82:8174` | `81:8B8F` | Subtract +$1F from X speed and +$1E from upward speed, then integrate. No pose advance. |
| `81:8BA3` | `EA 8E 84` | encoded | `84:8EEA` | `81:8BA2` | Advance pose even if resetting. |
| `AF:A000` | `10 A2 AF` | encoded | `AF:A210` | `81:8B68` | Group $00. Each selector addresses a relative word from this base. |
| `AF:A048` | `10 A2 AF` | encoded | `AF:A210` | `81:8B68` | Group $18. Each selector addresses a relative word from this base. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `86:BA0B` | `033A0B` | `81:9937`, `81:9944`, `81:994B` | 1 | 5 | 2 + 2 + 1 | 5 | Operand `86:B9B1`, first byte index 90. Action $1E. $86:BA0B..0F gives zero speeds and $40 gravity. |
| `86:BA83` | `033A83` | `81:9937`, `81:9944`, `81:994B` | 1 | 5 | 2 + 2 + 1 | 5 | Operand `86:B9B1`, first byte index 210. Action $46. $86:BA83..87 gives $0100, $0001, $00. Only these five bytes are read. This is beyond the separate charge table at $BA71. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 87:C0D6

Actor $48 secondary phase zero, after the contact test.

```asm
; Source    M   X   Instruction       Interpretation
87:C0D6   8   8   LDA $2C
87:C0D8   8   8   BEQ $87:C100      ; Zero low byte skips the hold, checkpoint and pool changes.
87:C0DA   8   8   LDA #$02
87:C0DC   8   8   STA $02           ; Advance to phase two.
87:C0DE   8   8   STA $0C0C         ; Set player +$64.
87:C0E1   8   8   LDA #$02
87:C0E3   8   8   STA $1F81         ; Stage $05 checkpoint two.
87:C0E6   8   8   JSL $849FF2       ; Request $46.
87:C0EA   8   8   JSR $C35F         ; Reset main actors except the current direct page.
87:C0ED   8   8   JSL $84A28B       ; Clear projectile slots.
87:C0F1   8   8   JSL $84A2A7       ; Selective weapon and charge-effect reset.
87:C0F5   8   8   INC $1F41
87:C0F8   8   8   REP #$20
87:C0FA  16   8   LDA $08
87:C0FC  16   8   STA $33           ; Remember integer Y.
87:C0FE  16   8   SEP #$20
87:C100   8   8   JMP $C242         ; Player attribute update on either path.
```

### 84:9FE6

Request action $1E by long call. M8/X8 with actor D and DBR $86. PBR changes for this call, D and DBR do not.

```asm
; Source    M   X   Instruction       Interpretation
84:9FE6   8   8   LDA #$1E          ; A low = $1E. N and Z clear. C, V, hidden B and both indices are unchanged on RTL.
84:9FE8   8   8   STA $0BAA         ; Absolute player action.
84:9FEB   8   8   STZ $0BAB         ; Clear substate. Also copy the action into player +$6E.
84:9FEE   8   8   STA $0C16
84:9FF1   8   8   RTL
```

### 84:9FF2

Request action $46 by long call. M8/X8 with actor D and DBR $86. PBR changes for this call, D and DBR do not.

```asm
; Source    M   X   Instruction       Interpretation
84:9FF2   8   8   LDA #$46          ; A low = $46. N and Z clear. C, V, hidden B and both indices are unchanged on RTL.
84:9FF4   8   8   STA $0BAA         ; Absolute player action.
84:9FF7   8   8   STZ $0BAB         ; Clear substate. Also copy the action into player +$6E.
84:9FFA   8   8   STA $0C16
84:9FFD   8   8   RTL
```

### 81:829C

Player D=$0BA8 after common preparation. M8/X8, DBR $86.

```asm
; Source    M   X   Instruction       Interpretation
81:829C   8   8   LDX $02
81:829E   8   8   JMP ($82A1,X)     ; Even byte offset in the player action table.
```

### 81:8B4D

Player substate dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
81:8B4D   8   8   LDX $03
81:8B4F   8   8   JMP ($8B52,X)     ; Byte offset in program bank $81.
```

### 81:8B58

Entry with combined contact snapshot.

```asm
; Source    M   X   Instruction       Interpretation
81:8B58   8   8   LDA #$22
81:8B5A   8   8   STA $6F           ; Save the ground selector.
81:8B5C   8   8   LDA $5E
81:8B5E   8   8   BIT #$04          ; Bit two admits the immediate grounded path.
81:8B60   8   8   BNE $81:8B6F
81:8B62   8   8   LDA #$02
81:8B64   8   8   STA $03
81:8B66   8   8   LDA #$28
81:8B68   8   8   JSL $848F07       ; Select $28. No displacement on this visit.
81:8B6C   8   8   JMP $992A         ; Index motion using the original action number.
```

### 81:8B6F

Floor already present.

```asm
; Source    M   X   Instruction       Interpretation
81:8B6F   8   8   LDA #$04
81:8B71   8   8   STA $03           ; Enter substate four.
81:8B73   8   8   STZ $2F           ; Clear the airborne byte.
81:8B75   8   8   LDA #$22
81:8B77   8   8   JSL $848F07       ; Select $22.
81:8B7B   8   8   RTS
```

### 81:8B7C

Airborne test.

```asm
; Source    M   X   Instruction       Interpretation
81:8B7C   8   8   LDA $5E
81:8B7E   8   8   BIT #$04
81:8B80   8   8   BEQ $81:8B8F      ; Move only if floor is still absent.
81:8B82   8   8   LDA #$04
81:8B84   8   8   STA $03
81:8B86   8   8   STZ $2F
81:8B88   8   8   LDA #$22
81:8B8A   8   8   JSL $848F07       ; Landing selects $22 and retains the speed words.
81:8B8E   8   8   RTS
```

### 81:8B8F

Motion.

```asm
; Source    M   X   Instruction       Interpretation
81:8B8F   8   8   JSL $828174       ; Subtract +$1F from X speed and +$1E from upward speed, then integrate. No pose advance.
81:8B93   8   8   RTS
```

### 81:8B94

Grounded wait.

```asm
; Source    M   X   Instruction       Interpretation
81:8B94   8   8   LDA $02
81:8B96   8   8   CMP #$46
81:8B98   8   8   BEQ $81:8BA2      ; Action $46 bypasses contact entirely.
81:8B9A   8   8   LDA $5E
81:8B9C   8   8   BIT #$04
81:8B9E   8   8   BNE $81:8BA2
81:8BA0   8   8   STZ $03           ; Action $1E without floor returns to setup on the next dispatch.
81:8BA2   8   8   JSL $848EEA       ; Advance pose even if resetting.
81:8BA6   8   8   RTS
```

### 81:992A

Shared movement setup in x1-airborne-movement. A remains a byte through the multiply.

```asm
; Source    M   X   Instruction       Interpretation
81:992A   8   8   LDA $02
81:992C   8   8   STA $0000
81:992F   8   8   ASL A
81:9930   8   8   CLC
81:9931   8   8   ADC $0000         ; Three times the action byte offset. $5A for $1E and $D2 for $46.
81:9934   8   8   TAX
81:9935   8   8   REP #$20
81:9937  16   8   LDA $B9B1,X       ; X magnitude zero or $0100.
81:993A  16   8   BIT $68           ; Word BIT exposes +$69 bit six as V. Negate on V clear.
81:993C  16   8   BVS $81:9942
81:993E  16   8   EOR #$FFFF
81:9941  16   8   INC A
81:9942  16   8   STA $1A
81:9944  16   8   LDA $B9B3,X       ; Upward speed zero or one subpixel.
81:9947  16   8   STA $1C
81:9949  16   8   SEP #$20
81:994B   8   8   LDA $B9B5,X       ; Gravity $40 or zero. +$1F is not initialized here.
81:994E   8   8   STA $1E
81:9950   8   8   LDA $818533       ; Comparison after setting motion. It neither selects the row nor limits the action index.
81:9954   8   8   CMP $81966A
81:9958   8   8   BEQ $81:995F
81:995A   8   8   LDA #$80
81:995C   8   8   TSB $1F9E
81:995F   8   8   RTS
```

## Sources

- `docs/parity/native-code/x1/x1-checkpoint-loader.md`
- `docs/parity/native-code/x1/x1-shared-84a2a7.md`
- `docs/parity/native-code/x1/x1-pool-f3cf-3f.md`
- `docs/parity/native-code/x1/x1-player-states.md`
- `docs/parity/native-code/x1/x1-airborne-movement.md`
- `docs/parity/native-code/x1/x1-buster-charge.md`
- `XSharp/Engine/BaseEngine.cs`
- `XSharp/Engine/Players/X1PlayerWaitControl.cs`
- `XSharp/Engine/Players/X1CapsulePlayerData.g.cs`
- `tools/parity/test_x1_bank03.py`

## Open questions

- Regression case. With +$1F zero and no floor, compare each facing. The first update for $46 selects the air pose. The second adds or subtracts one pixel horizontally and subtracts one subpixel from Y. Action $1E instead adds 64 subpixels to Y and leaves X fixed. After a landing followed by floor loss only $1E clears +$03.
- X1PlayerWaitControl explicitly models $1E. Its zero air speeds, gravity of 64 and Reinitialize path should not be assumed for $46. The BaseEngine actor switch has no matching X1 $48 branch between $47 and $49. Separate actor providers or packaged events need verification.
- The stage contact tests inject the latch. It remains to measure whether $46 ever enters unsupported in normal play, the actual +$1F at entry and subsequent action release or checkpoint persistence. The movement bytes are effective operands on that branch, with no assertion that a designer intended a $46 movement record. X2 and X3 wait behavior is outside this evidence.
