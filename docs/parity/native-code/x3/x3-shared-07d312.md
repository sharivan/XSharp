# X3 — Wild Tank emergence groups and trailing dust share one effect factory

$07:D312 (headerless file offset $03D312). Emergence invokes $07:D3E8 (file $03D3E8) after motion. Clock residues zero and eight admit three and four requests respectively. Charge instead accepts residue zero only. Its first 69 visits can emit dust without movement. Starting with visit 70, obstruction bypasses the effect while an open path samples X after movement. D is enemy $1D in the $40-byte body pool, DBR=$06, binary M8/X8. Y selects an offset by byte index inside the factory.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Tank D | +$11 | 1 | Bit six selects −16 instead of +16 only on a zero selector. | `07:D345`, `07:D347`, `07:D34B` |
| Tank D | +$34 | 1 | The local movement gate and global dust clock are separate. | `07:D16B`, `07:D28B`, `07:D28F` |
| Low WRAM | $09CC | 1 | Low nibble selects one of two emergence groups or a single charge request. | `07:D2A4`, `07:D3E8`, `07:D3FF` |
| Effect X | +$01 | 3 | Phase one, moving substate $10 and zero next byte. | `07:D325`, `07:D32A`, `07:D32D` |
| Effect X | +$05 | 2 | Integer X plus table offset. | `07:D34F`, `07:D352`, `07:D355` |
| Effect X | +$08 | 2 | Integer Y plus twelve. | `07:D358`, `07:D35B`, `07:D35E` |
| Effect X | +$1A | 4 | Zero horizontal speed and $0050 upward speed. | `07:D364`, `07:D367` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `07:D165` | `12 D8 02` | encoded | `02:D812` | `07:D164` | Vertical step. |
| `07:D169` | `E8 D3` | `07` | `07:D3E8` | `07:D168` | Emergence groups. |
| `07:D294` | `AB D3` | `07` | `07:D3AB` | `07:D293` | Two terrain probes. |
| `07:D299` | `F3 D7 02` | encoded | `02:D7F3` | `07:D298` | Horizontal step. |
| `07:D2A1` | `5A DD 04` | encoded | `04:DD5A` | `07:D2A0` | Player overlap. |
| `07:D2AE` | `12 D3` | `07` | `07:D312` | `07:D2AD` | Trailing request. |
| `07:D316` | `59 D8 02` | encoded | `02:D859` | `07:D315` | Small-slot scan. |
| `07:D372` | `67 B9 04` | encoded | `04:B967` | `07:D371` | Animation setup. |
| `07:D3F2` | `12 D3` | `07` | `07:D312` | `07:D3F1` | One request at relative X 0. |
| `07:D3F7` | `12 D3` | `07` | `07:D312` | `07:D3F6` | One request at relative X 8. |
| `07:D3FC` | `12 D3` | `07` | `07:D312` | `07:D3FB` | One request at relative X -8. |
| `07:D40B` | `12 D3` | `07` | `07:D312` | `07:D40A` | One request at relative X 12. |
| `07:D410` | `12 D3` | `07` | `07:D312` | `07:D40F` | One request at relative X 5. |
| `07:D415` | `12 D3` | `07` | `07:D312` | `07:D414` | One request at relative X -5. |
| `07:D41A` | `12 D3` | `07` | `07:D312` | `07:D419` | One request at relative X -12. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:C117` | `034117` | `07:D352` | 9 | 2 | 2 | 18 | Two trailing offsets then three and four fixed emergence offsets. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 07:D164

Rising actor.

```asm
; Source    M   X   Instruction       Interpretation
07:D164   8   8   JSL $02D812       ; Advance the integer and fractional position before any request.
07:D168   8   8   JSR $D3E8         ; Requests precede even the last timer and marker tests.
07:D16B   8   8   DEC $34
07:D16D   8   8   BNE $07:D19A
07:D16F   8   8   INC $34           ; Pin the expired counter to one while awaiting the marker.
07:D171   8   8   LDA $0F
07:D173   8   8   BPL $07:D19A
07:D175   8   8   LDA $35
```

### 07:D28B

Waiting and moving charge.

```asm
; Source    M   X   Instruction       Interpretation
07:D28B   8   8   DEC $34
07:D28D   8   8   BNE $07:D2A4      ; From 70 visits 1 through 69 take this branch, still reaching the global dust test.
07:D28F   8   8   INC $34
07:D291   8   8   LDY #$01
07:D293   8   8   JSR $D3AB
07:D296   8   8   BNE $07:D2B1      ; Blocked probe bypasses the dust test and selects the turn.
07:D298   8   8   JSL $02D7F3       ; An admitted movement updates X before the effect anchor is sampled.
07:D29C   8   8   LDA #$80
07:D29E   8   8   STA $2C
07:D2A0   8   8   JSL $04DD5A
07:D2A4   8   8   LDA $09CC
07:D2A7   8   8   AND #$0F
07:D2A9   8   8   BNE $07:D2B0
07:D2AB   8   8   LDA #$00          ; Selector zero alone permits the facing adjustment in the factory.
07:D2AD   8   8   JSR $D312
07:D2B0   8   8   RTS
```

### 07:D3E8

First emergence group.

```asm
; Source    M   X   Instruction       Interpretation
07:D3E8   8   8   LDA $09CC
07:D3EB   8   8   AND #$0F          ; Global low nibble zero attempts X offsets 0, +8 and −8 in that order.
07:D3ED   8   8   BNE $07:D3FF
07:D3EF   8   8   LDA #$04
07:D3F1   8   8   JSR $D312
07:D3F4   8   8   LDA #$06
07:D3F6   8   8   JSR $D312
07:D3F9   8   8   LDA #$08
07:D3FB   8   8   JSR $D312         ; Earlier failure does not shorten the call sequence.
07:D3FE   8   8   RTS
```

### 07:D3FF

Second emergence group.

```asm
; Source    M   X   Instruction       Interpretation
07:D3FF   8   8   LDA $09CC
07:D402   8   8   AND #$0F
07:D404   8   8   CMP #$08          ; Residue eight admits X offsets +12, +5, −5 and −12.
07:D406   8   8   BNE $07:D41C
07:D408   8   8   LDA #$0A
07:D40A   8   8   JSR $D312
07:D40D   8   8   LDA #$0C
07:D40F   8   8   JSR $D312
07:D412   8   8   LDA #$0E
07:D414   8   8   JSR $D312
07:D417   8   8   LDA #$10
07:D419   8   8   JSR $D312         ; Final request. Every other residue returns without searching.
07:D41C   8   8   RTS
```

### 07:D312

Attempt one rising particle.

```asm
; Source    M   X   Instruction       Interpretation
07:D312   8   8   TAY               ; Save the raw selector in byte Y before widening both indexes.
07:D313   8   8   REP #$10
07:D315   8  16   JSL $02D859
07:D319   8  16   BNE $07:D376      ; Failure returns A low=1 and X=$18 after truncation. No actor or effect writes by this routine on that path.
07:D31B   8  16   INC $0000,X
07:D31E   8  16   LDA #$10
07:D320   8  16   STA $000A,X
07:D323   8  16   LDA #$01
07:D325   8  16   STA $0001,X       ; Install active phase one directly.
07:D328   8  16   LDA #$10
07:D32A   8  16   STA $0002,X       ; Substate $10 selects the moving path in the $02:F263 dispatcher.
07:D32D   8  16   STZ $0003,X
07:D330   8  16   STZ $0018,X
07:D333   8  16   LDA #$24
07:D335   8  16   STA $0011,X
07:D338   8  16   LDA #$17
07:D33A   8  16   STA $0016,X
07:D33D   8  16   LDA #$02
07:D33F   8  16   STA $0012,X
07:D342   8  16   TYA               ; Recover the selector. All nonzero selectors bypass the orientation check.
07:D343   8  16   BNE $07:D34D
07:D345   8  16   LDA $11
07:D347   8  16   BIT #$40
07:D349   8  16   BEQ $07:D34D
07:D34B   8  16   INY               ; For a zero selector and bit six set, use offset two rather than zero.
07:D34C   8  16   INY
07:D34D   8  16   REP #$20
07:D34F  16  16   LDA $05
07:D351  16  16   CLC
07:D352  16  16   ADC $C117,Y       ; Add the signed table displacement to the integer X word modulo 65536.
07:D355  16  16   STA $0005,X
07:D358  16  16   LDA $08
07:D35A  16  16   CLC
07:D35B  16  16   ADC #$000C        ; Integer Y plus twelve. The two preceding fraction bytes remain as found in the slot.
07:D35E  16  16   STA $0008,X
07:D361  16  16   LDA #$0050
07:D364  16  16   STA $001C,X       ; Positive $0050 rises 80 subpixels per active integration. Horizontal speed is zero.
07:D367  16  16   STZ $001A,X
07:D36A  16  16   PHD
07:D36B  16  16   TXA
07:D36C  16  16   TCD               ; Temporarily install the slot as D.
07:D36D  16  16   SEP #$20
07:D36F   8  16   LDA #$00
07:D371   8  16   JSL $04B967       ; Assembly $17, selector zero. Return with the animation pointer installed.
07:D375   8  16   PLD               ; Restore D. N/Z reflect its positive nonzero value on success. C/V follow the last Y addition through the saved status in animation setup.
07:D376   8  16   SEP #$30
07:D378   8   8   RTS               ; M8/X8 on either path. DBR preserved and A and indexes are scratch.
```

## Sources

- `docs/parity/native-code/x3/x3-actor-wild-tank.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-service-03cde0.md`
- `docs/parity/native-code/x3/x3-service-04be4f.md`
- `XSharp.Enemies.X3/Enemies/Functional/WildTank.cs`
- `XSharp.Enemies.X3/Enemies/Functional/X3MovementTrail.cs`

## Open questions

- Regression. Force both emergence groups, an unaligned negative result and partial reservations. Advance 70 charge visits in both directions with five synthetic terrain codes. With a visible reused slot, preserve the two fractions, move on 24 ordinary effect dispatches and clear on the 25th.
- WildTank.AdvanceAction uses these exact offset groups, trailing sign and the 70th charge threshold. X3MovementTrail applies the optional slot fractions and stops at age 24. The managed clock falls back to FrameCounter without a player. Compare that fallback against $09CC before inferring flash or pause behavior.
- The open-path fixture uses a synthetic map and no competing collision. A recording must establish which active visits coincide with ordinary effect passes and matching camera limits.
