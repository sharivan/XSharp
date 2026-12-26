# X3 — Maoh impact allocates a prefix of four effects

$02:F02D (headerless file offset $01702D). X3 leader contact requests command $49 and a 30-count vertical shake, then attempts four type $2B effects in order. A failed search stops the burst immediately and leaves earlier allocations intact. Each success uses the temporarily camera-adjusted X and adds 16 to integer Y. The hold timer and parent signal follow even on complete exhaustion. D points to the leader, DBR=$06 with a low WRAM mirror, binary M8/X8.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Leader D | +$05 | 2 | Camera-adjusted integer X during allocation, restored before return. | `02:EC72`, `02:EC82`, `02:ECCB`, `02:ECD1` |
| Leader D | +$38 | 1 | Bits ORed into every child attribute byte. | `02:F072` |
| Leader D | +$3A | 1 | Hold duration even if no slot is available. | `02:ECB6` |
| Leader D | +$3E | 2 | Body pointer. Body +$03 becomes one, leader +$03 becomes six. | `02:ECBA`, `02:ECBE`, `02:ECC3` |
| Low WRAM | $0000 | 1 | Category two for the shared constructor. No word clear here. | `02:F02F`, `02:F034` |
| Low WRAM | $0002 | 2 | Slot word on success, pending variant and selector on failure. | `02:F034`, `02:F061` |
| Effect X | +$08 | 2 | Integer Y after the extra displacement. | `02:F064`, `02:F06A` |
| Effect X | +$11 | 1 | Inherited and merged attributes. | `02:F06F`, `02:F072`, `02:F076` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `02:EC98` | `F7 C0 04` | encoded | `04:C0F7` | `02:EC97` | Contact service. |
| `02:ECA2` | `2B 80 01` | encoded | `01:802B` | `02:ECA1` | Command ring. |
| `02:ECAC` | `A2 D5 04` | encoded | `04:D5A2` | `02:ECAB` | Shake. |
| `02:ECB0` | `2D F0` | `02` | `02:F02D` | `02:ECAF` | Burst. |
| `02:F035` | `C0 D9 02` | encoded | `02:D9C0` | `02:F034` | Variant 6. |
| `02:F03B` | `5F F0` | `02` | `02:F05F` | `02:F03A` | Adjust slot 1 after success. |
| `02:F040` | `C0 D9 02` | encoded | `02:D9C0` | `02:F03F` | Variant 7. |
| `02:F046` | `5F F0` | `02` | `02:F05F` | `02:F045` | Adjust slot 2 after success. |
| `02:F04B` | `C0 D9 02` | encoded | `02:D9C0` | `02:F04A` | Variant 8. |
| `02:F051` | `5F F0` | `02` | `02:F05F` | `02:F050` | Adjust slot 3 after success. |
| `02:F056` | `C0 D9 02` | encoded | `02:D9C0` | `02:F055` | Variant 9. |
| `02:F05C` | `5F F0` | `02` | `02:F05F` | `02:F05B` | Adjust slot 4 after success. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 02:EC70

Existing outbound decision and hold transition.

```asm
; Source    M   X   Instruction       Interpretation
02:EC70   8   8   REP #$20
02:EC72  16   8   LDA $05
02:EC74  16   8   STA $7FCDA6       ; Save raw X before temporarily applying the foreground minus background offset.
02:EC78  16   8   CLC
02:EC79  16   8   ADC $7FCDA2
02:EC7D  16   8   SEC
02:EC7E  16   8   SBC $7FCDA4
02:EC82  16   8   STA $05
02:EC84  16   8   CMP #$1C00
02:EC87  16   8   BPL $02:ECB2      ; The high-X and low-Y bounds can enter hold without command, shake or effects.
02:EC89  16   8   LDA $08
02:EC8B  16   8   CMP #$0100
02:EC8E  16   8   BMI $02:ECB2
02:EC90  16   8   CMP #$0184
02:EC93  16   8   SEP #$20
02:EC95   8   8   BPL $02:EC9F      ; For ordinary Y at least $0184, take the impact path without the contact call. The comparisons branch on N.
02:EC97   8   8   JSL $04C0F7
02:EC9B   8   8   LDA $2B
02:EC9D   8   8   BEQ $02:ECC7      ; Otherwise require a nonzero contact byte.
02:EC9F   8   8   LDA #$49
02:ECA1   8   8   JSL $01802B       ; Queue CPU command $49 before any effect allocation.
02:ECA5   8   8   LDA #$1E
02:ECA7   8   8   LDX #$02
02:ECA9   8   8   LDY #$01
02:ECAB   8   8   JSL $04D5A2       ; Start vertical shake with count 30, amplitude two, interval one.
02:ECAF   8   8   JSR $F02D         ; Attempt the burst. The following code ignores carry.
02:ECB2   8   8   SEP #$20
02:ECB4   8   8   LDA #$3C
02:ECB6   8   8   STA $3A           ; Set the hold counter to 60.
02:ECB8   8   8   REP #$10
02:ECBA   8  16   LDX $3E
02:ECBC   8  16   LDA #$01
02:ECBE   8  16   STA $0003,X       ; Signal phase one to the body via the parent pointer.
02:ECC1   8  16   LDA #$06
02:ECC3   8  16   STA $03           ; Leader phase six starts the separate first-hold test.
02:ECC5   8  16   SEP #$10
02:ECC7   8   8   LDA $7FCDA6       ; Recover raw X. The child records retain adjusted X.
02:ECCB   8   8   STA $05
02:ECCD   8   8   LDA $7FCDA7
02:ECD1   8   8   STA $06
02:ECD3   8   8   RTS
```

### 02:F02D

Four short-circuited allocation attempts.

```asm
; Source    M   X   Instruction       Interpretation
02:F02D   8   8   LDA #$02
02:F02F   8   8   STA $0000         ; Set category two as a byte. $0001 is inherited scratch and can affect orientation.
02:F032   8   8   LDA #$06
02:F034   8   8   JSL $02D9C0       ; The shared constructor uses X16 internally, scans zero leading words and stages variant 6 in absolute $0002.
02:F038   8   8   BCS $02:F05E      ; Failure returns A low=1, X=$18 and C set. $0002/$0003 still hold variant and ID.
02:F03A   8   8   JSR $F05F         ; Success returns a full slot address through $0002. Adjust it before issuing the next request.
02:F03D   8   8   LDA #$07
02:F03F   8   8   JSL $02D9C0       ; Variant 7. No retry after an earlier failure.
02:F043   8   8   BCS $02:F05E
02:F045   8   8   JSR $F05F
02:F048   8   8   LDA #$08
02:F04A   8   8   JSL $02D9C0       ; Variant 8.
02:F04E   8   8   BCS $02:F05E
02:F050   8   8   JSR $F05F
02:F053   8   8   LDA #$09
02:F055   8   8   JSL $02D9C0       ; Variant 9.
02:F059   8   8   BCS $02:F05E
02:F05B   8   8   JSR $F05F
02:F05E   8   8   RTS               ; After four successes C describes the final Y addition, so C set alone cannot distinguish failure. Y, D, DBR and byte widths survive.
```

### 02:F05F

Postprocess only a successfully claimed slot.

```asm
; Source    M   X   Instruction       Interpretation
02:F05F   8   8   REP #$31          ; Widen both register classes and clear carry.
02:F061  16  16   LDX $0002         ; Reload the full slot word after the allocator narrowed X.
02:F064  16  16   LDA $0008,X
02:F067  16  16   ADC #$0010        ; Add 16 pixels modulo 65536. The original fraction survives.
02:F06A  16  16   STA $0008,X
02:F06D  16  16   SEP #$20
02:F06F   8  16   LDA $0011,X       ; The shared constructor supplied leader +$11 XOR ($0001 & $C0).
02:F072   8  16   ORA $38           ; Merge all leader +$38 bits.
02:F074   8  16   ORA #$30          ; Force mask $30.
02:F076   8  16   STA $0011,X
02:F079   8  16   SEP #$10
02:F07B   8   8   RTS               ; A low and N/Z describe the resulting attributes. X is the low slot byte. C/V come from the word addition.
```

## Sources

- `docs/parity/native-code/x3/x3-actor-50.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-pool-f8d8-16.md`
- `docs/parity/native-code/x3/x3-service-01802b.md`
- `docs/parity/native-code/x3/x3-service-04d5a2.md`
- `docs/parity/native-code/x3/x3-shared-07caac.md`
- `docs/parity/native-code/x3/x3-actor-escanail.md`
- `XSharp.Enemies.X3/Enemies/Functional/X3ShatterPiece.cs`
- `XSharp/Engine/Entities/SnesObjectPoolController.cs`

## Open questions

- Regression. Leave zero through five slots free, including slots occupied only in their high header byte. Check the exact attempt count, surviving variants, inherited scratch bits, stale fractions and slot-pointer return. Force a wrapped Y with four successes. Verify the command, shake, hold and restored X on the full caller path.
- X3ShatterPiece.EmitPieces uses the corresponding 40-slot pool when enabled, iterates through failures and can consume an orientation draw per piece. This caller stops early and has no local random draw. Check effect $2B separately from generic shattering, especially near saturation and after changing the camera correction.
- The source of $0001 depends on the path into the burst. The synthetic tests vary it directly. The first hold visit’s map operation is documented separately at $02:EDBC.
