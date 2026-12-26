# X1 — Mine cart floor response, landing effect and rebound threshold

X1 USA v1.0, $88:9AE7 at headerless file offset $041AE7. A grounded descent offers one $10/$0A effect before requesting vertical camera shake. Neither request depends on the rebound threshold. A quarter of the negated stored speed selects the next substate. At -$0300 the cart bounces. At -$02FF it enters rail initialization with its old speed still in memory. A descent without floor contact integrates before limiting the stored speed.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor direct page | +$02 | 2 | Descent six, rail two or ascent four. | `88:9818`, `88:99E5`, `88:99E7`, `88:99F3` |
| Actor direct page | +$1C | 2 | Stored upward speed. | `88:99D4`, `88:99EC`, `88:99EF`, `88:99FF`, `88:9A03` |
| Actor direct page | +$2B | 1 | Previous terrain response bits. | `88:99C3`, `88:99C5` |
| Actor direct page | +$33 | 1 | Direction bit six. | `88:9AFA` |
| Child X or D | +$05 | 2 | Integer X. | `88:9B0A` |
| Child X or D | +$08 | 2 | Integer Y. | `88:9B05` |
| Child X or D | +$0A | 2 | Small ID and subtype. | `88:9AF2`, `88:9AF7`, `82:EDA4` |
| Child X or D | +$11 | 1 | Direction and attribute bits. | `88:9AFE`, `82:EDB5` |
| Group $43 at $AF:C166 | +$0004 | 2 | Selector $02. Add the word to the group base for $AF:C183. Initial duration 3, marker $00 and image $02. | `82:EDCE` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `88:9891` | `BC 99` | `88` | `88:99BC` | `88:981A` | Descent. |
| `82:EDD7` | `DF ED` | `82` | `82:EDDF` | `82:EDD4` | Clean secondary zero. |
| `88:981E` | `BE 91 84` | encoded | `84:91BE` | `88:981D` | Resolve terrain after the state. |
| `88:99BD` | `67 9A` | `88` | `88:9A67` | `88:99BC` | Side hit can change the primary phase. Continue this subroutine regardless. |
| `88:99C0` | `EA 8E 84` | encoded | `84:8EEA` | `88:99BF` | Advance pose. |
| `88:99CA` | `E7 9A` | `88` | `88:9AE7` | `88:99C9` | Attempt a landing effect. |
| `88:99CF` | `33 A3 84` | encoded | `84:A333` | `88:99CE` | Ask for vertical shake, duration eight, amplitude three, period one. |
| `88:99F7` | `74 81 82` | encoded | `82:8174` | `88:99F6` | Subtract acceleration, integrate and update fractions. |
| `88:9AE8` | `D3 82 82` | encoded | `82:82D3` | `88:9AE7` | Find the first small slot with zero first word. |
| `80:F4A8` | `9E ED 82` | encoded | `82:ED9E` | `80:F4A7` | Small $10 controller. |
| `82:EDCF` | `07 8F 84` | encoded | `84:8F07` | `82:EDCE` | Start selector two. No movement. |
| `82:EDE4` | `98 83 82` | encoded | `82:8398` | `82:EDE3` | Release before tick. |
| `82:EDE8` | `EA 8E 84` | encoded | `84:8EEA` | `82:EDE7` | Advance. |
| `82:EDF2` | `B4 80 82` | encoded | `82:80B4` | `82:EDF1` | Normal presentation. |
| `AF:A0C9` | `66 C1 AF` | encoded | `AF:C166` | `82:EDCE` | Group $43. Each selector addresses a relative word from this base. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `86:DD49` | `035D49` | `82:EDA9`, `82:EDC6`, `82:EDCB`, `82:EDC1` | 1 | 4 | 1 + 1 + 1 + 1 | 4 | Operand `86:DD21`, first byte index 40. DBR $86. Resource, group, selector and queue offset for subtype ten. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 88:9818

Cart $2B direct page, DBR $86, M8/X8, binary mode.

```asm
; Source    M   X   Instruction       Interpretation
88:9818   8   8   LDX $02
88:981A   8   8   JSR ($988B,X)     ; Dispatch the previous response.
88:981D   8   8   JSL $8491BE       ; Resolve terrain after the state.
```

### 88:99BC

Descent from x1-pool-f6a5-1b.

```asm
; Source    M   X   Instruction       Interpretation
88:99BC   8   8   JSR $9A67         ; Side hit can change the primary phase. Continue this subroutine regardless.
88:99BF   8   8   JSL $848EEA       ; Advance pose.
88:99C3   8   8   LDA $2B
88:99C5   8   8   BIT #$04
88:99C7   8   8   BEQ $88:99F6      ; No bit two, integrate.
88:99C9   8   8   JSR $9AE7         ; Attempt a landing effect.
88:99CC   8   8   LDA #$08
88:99CE   8   8   JSL $84A333       ; Ask for vertical shake, duration eight, amplitude three, period one.
88:99D2   8   8   REP #$20
88:99D4  16   8   LDA $1C           ; Stored upward 8.8 word.
88:99D6  16   8   EOR #$FFFF
88:99D9  16   8   INC A             ; Negate modulo 65536.
88:99DA  16   8   LSR A
88:99DB  16   8   LSR A             ; Two logical shifts give the unsigned quarter.
88:99DC  16   8   CMP #$00C0
88:99DF  16   8   SEP #$20
88:99E1   8   8   BCS $88:99EC      ; Use carry from the word compare despite M8.
88:99E3   8   8   LDA #$02
88:99E5   8   8   STA $02           ; Below $C0, set secondary two and clear the substep and airborne latch. No local velocity write.
88:99E7   8   8   STZ $03
88:99E9   8   8   STZ $2F
88:99EB   8   8   RTS
```

### 88:99EC

Larger rebound.

```asm
; Source    M   X   Instruction       Interpretation
88:99EC   8   8   STA $1C           ; Store low byte.
88:99EE   8   8   XBA
88:99EF   8   8   STA $1D           ; After XBA, high byte.
88:99F1   8   8   LDA #$04
88:99F3   8   8   STA $02           ; Select ascent.
88:99F5   8   8   RTS
```

### 88:99F6

No floor response.

```asm
; Source    M   X   Instruction       Interpretation
88:99F6   8   8   JSL $828174       ; Subtract acceleration, integrate and update fractions.
88:99FA   8   8   REP #$20
88:99FC  16   8   LDA #$FD00
88:99FF  16   8   CMP $1C
88:9A01  16   8   BMI $88:9A05      ; Branch by sign of $FD00 minus current upward speed. This is a sign test without overflow correction.
88:9A03  16   8   STA $1C           ; Clamp the stored speed only, after movement.
88:9A05  16   8   SEP #$20
88:9A07   8   8   RTS
```

### 88:9AE7

Effect request.

```asm
; Source    M   X   Instruction       Interpretation
88:9AE7   8   8   JSL $8282D3       ; Find the first small slot with zero first word.
```

### 88:9AEB

Allocator returns M8/X16.

```asm
; Source    M   X   Instruction       Interpretation
88:9AEB   8  16   BNE $88:9B0F      ; Failure skips all stores.
88:9AED   8  16   INC $0000,X
88:9AF0   8  16   LDA #$10
88:9AF2   8  16   STA $000A,X       ; Small $10.
88:9AF5   8  16   LDA #$0A
88:9AF7   8  16   STA $000B,X       ; Subtype $0A.
88:9AFA   8  16   LDA $33
88:9AFC   8  16   ORA #$30          ; OR $30 into the direction mirror.
88:9AFE   8  16   STA $0011,X
88:9B01   8  16   REP #$20
88:9B03  16  16   LDA $08
88:9B05  16  16   STA $0008,X       ; Integer Y only.
88:9B08  16  16   LDA $05
88:9B0A  16  16   STA $0005,X       ; Integer X only.
88:9B0D  16  16   SEP #$20
88:9B0F   8  16   SEP #$10
88:9B11   8   8   RTS               ; Return M8/X8, D and DBR unchanged. Success N and Z reflect the X coordinate word. Failure low A one, C set, N and Z clear. A and X scratch.
```

### 80:F4A7

Child D, byte widths.

```asm
; Source    M   X   Instruction       Interpretation
80:F4A7   8   8   JSL $82ED9E       ; Small $10 controller.
80:F4AB   8   8   RTS
```

### 82:ED9E

Small $10 setup as in x1-actor-64.

```asm
; Source    M   X   Instruction       Interpretation
82:ED9E   8   8   LDA $01
82:EDA0   8   8   BNE $82:EDD2
82:EDA2   8   8   INC $01
82:EDA4   8   8   LDA $0B
82:EDA6   8   8   ASL A
82:EDA7   8   8   ASL A
82:EDA8   8   8   TAY               ; Subtype ten selects byte offset 40.
82:EDA9   8   8   LDA $DD21,Y       ; Resource $46.
82:EDAC   8   8   TAX
82:EDAD   8   8   LDA $7F8200,X
82:EDB1   8   8   STA $18
82:EDB3   8   8   LDA $11
82:EDB5   8   8   AND #$70          ; Retain bits four through six.
82:EDB7   8   8   STA $11
82:EDB9   8   8   LDA $7F8300,X
82:EDBD   8   8   AND #$0F
82:EDBF   8   8   TSB $11
82:EDC1   8   8   LDA $DD24,Y
82:EDC4   8   8   STA $12           ; Queue offset two.
82:EDC6   8   8   LDA $DD22,Y
82:EDC9   8   8   STA $16           ; Group $43.
82:EDCB   8   8   LDA $DD23,Y
82:EDCE   8   8   JML $848F07       ; Start selector two. No movement.
```

### 82:EDD2

Next child visits.

```asm
; Source    M   X   Instruction       Interpretation
82:EDD2   8   8   LDX $02
82:EDD4   8   8   JMP ($EDD7,X)     ; Assume clean secondary byte.
```

### 82:EDDF

Prior signed marker.

```asm
; Source    M   X   Instruction       Interpretation
82:EDDF   8   8   LDA $0F
82:EDE1   8   8   BPL $82:EDE7
82:EDE3   8   8   JML $828398       ; Release before tick.
```

### 82:EDE7

Nonnegative marker.

```asm
; Source    M   X   Instruction       Interpretation
82:EDE7   8   8   JSL $848EEA       ; Advance.
82:EDEB   8   8   LDA $0B
82:EDED   8   8   CMP #$1D
82:EDEF   8   8   BEQ $82:EDF5      ; Subtype $0A takes the narrow path.
82:EDF1   8   8   JML $8280B4       ; Normal presentation.
```

## Sources

- `docs/parity/native-code/x1/x1-pool-f6a5-1b.md`
- `docs/parity/native-code/x1/x1-service-84a333.md`
- `docs/parity/native-code/x1/x1-actor-64.md`
- `docs/parity/native-code/x1/x1-shared-819e0e.md`
- `XSharp.Objects.X1/MineCart.cs`
- `XSharp.Tests/MineCartMomentumTests.cs`
- `tools/parity/native_notes/x1-shared-889aad.json`
- `tools/parity/test_x1_banks07_08.py`

## Open questions

- Regression case. Compare $FD01 and $FD00 with floor bit set under both pool outcomes. Check the effect at the original integer position, leaving stale fractions. A clean child has presentation opportunities on visits 2..13 and releases on 14. With no floor, upward -768 and gravity 13 move the cart down 781 subpixels before the clamp restores -768.
- MineCart.OnThink clamps vertical speed before MoveOnRail and uses the same $C0 threshold. The native integrated displacement can exceed the cap. The managed landing branch also resets vy on the smaller response and has no corresponding $10/$0A allocation or eight-visit shake in this method.
- Injecting simultaneous side $34 and floor bits leaves primary four but replaces the zero crash substate with two or four. Establish whether the terrain producer can submit these bits together in the authored stage. Tests model prior responses and clean small secondary state, not a complete rail simulation. X1 only.
