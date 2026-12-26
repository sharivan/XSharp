# X3 — Three fixed armor records, one-time assembly setup and live pose mirroring

$00:DA7F (headerless file offset $005A7F). The stage scheduler and the independent $00:A5F0 route call with byte registers and DBR=$06. The sweep overwrites D and visits $0AE8, $0B08 and $0B28 in that order. Every nonzero status admits a dispatch. The known ID zero leads to $01:836B. A negative control byte hides the record, zero initializes its assembly and a positive control skips initialization. The latter two paths refresh four bytes and two coordinates from the player. This connects the existing family and capsule producers to the earlier opening-render review.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $0AE8 | 96 | Three 32-byte records for arms, body and legs. A fourth record would overlap a different sweep. | `00:DA81`, `00:DA95`, `00:DA98`, `04:B5CC` |
| Equipment record at D | +$00 | 1 | Nonzero occupancy. The initializer increments this byte even when already active. | `00:DA87`, `04:B5D7` |
| Equipment record at D | +$01 | 1 | Zero initializes once. A positive value keeps the existing assembly. A negative value clears only visibility. | `01:836B`, `01:8374`, `04:B5DD`, `04:A652`, `04:A680` |
| Equipment record at D | +$05 | 2 | Integer X copied from $09DD. | `01:8395`, `01:8398` |
| Equipment record at D | +$08 | 2 | Integer Y copied from $09E0. | `01:839A`, `01:839D` |
| Equipment record at D | +$0A | 2 | ID zero followed by part index. Only the ID participates in dispatch. | `00:DA8B`, `01:8378`, `04:B5DA`, `04:B5E1` |
| Equipment record at D | +$0E | 1 | Visibility copied from $09E6 or suppressed. The separate submission order tests this after status. | `01:836F`, `01:8382`, `03:8F44`, `03:8F54`, `03:8F64` |
| Equipment record at D | +$10 | 2 | Assembly base and separate attribute byte copied from $09E9. | `01:837B`, `01:838C`, `04:A677` |
| Equipment record at D | +$16 | 4 | Resolved assembly, image copied from $09EF, initialization-only clear, then copy of $09F1. | `01:837D`, `01:8387`, `01:8376`, `01:8391` |
| Player at $09D8 | +$05 | 5 | X word, intervening fraction and Y word. The middle byte is skipped. | `01:8395`, `01:839A` |
| Low WRAM | $1FD1 | 1 | Inventory bits one, two and three enable the initialized records. | `04:B5BF`, `04:B5C2`, `04:B5D2` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:F6C8` | `CA F6` | `00` | `00:F6CA` | `00:DA8F` | ID zero. The next bytes are executable code. |
| `00:A5F1` | `7F DA` | `00` | `00:DA7F` | `00:A5F0` | Alternate route. |
| `00:DA31` | `7F DA` | `00` | `00:DA7F` | `00:DA30` | After either event pass. |
| `00:F6CB` | `6B 83 01` | encoded | `01:836B` | `00:F6CA` | Mirror the player or suppress the record. |
| `03:8F4D` | `70 8F` | `03` | `03:8F70` | `03:8F4C` | Submit body. |
| `03:8F5D` | `70 8F` | `03` | `03:8F70` | `03:8F5C` | Submit legs. |
| `03:8F6D` | `70 8F` | `03` | `03:8F70` | `03:8F6C` | Submit arms. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:DA7F

Three-record sweep.

```asm
; Source    M   X   Instruction       Interpretation
00:DA7F   8   8   REP #$20
00:DA81  16   8   LDA #$0AE8        ; Ignore the incoming direct page.
00:DA84  16   8   TCD               ; Install the next 32-byte record as D.
00:DA85  16   8   SEP #$30
00:DA87   8   8   LDA $00
00:DA89   8   8   BEQ $00:DA92      ; Only zero is inactive. Negative status is admitted too.
00:DA8B   8   8   LDA $0A
00:DA8D   8   8   ASL A             ; Double the ID modulo 256. The known initializer writes zero.
00:DA8E   8   8   TAX
00:DA8F   8   8   JSR ($F6C8,X)     ; Use the program-bank directory, independent of DBR. No bounds check here.
00:DA92   8   8   REP #$21          ; Normalize to word A and clear carry even after the negative control path returns M8.
00:DA94  16   8   TDC               ; Advance from the callee’s current D. The ID-zero handler preserves it.
00:DA95  16   8   ADC #$0020
00:DA98  16   8   CMP #$0B48        ; The first excluded address is $0B48.
00:DA9B  16   8   BCC $00:DA84
00:DA9D  16   8   SEP #$30
00:DA9F   8   8   RTS               ; M8/X8, B:A=$0B48, D=$0B28, C and Z set, N and V clear. Y and DBR survive. X retains the last dispatched control or the incoming X if all records were empty.
```

### 00:F6CA

Single known bridge at offset zero.

```asm
; Source    M   X   Instruction       Interpretation
00:F6CA   8   8   JSL $01836B       ; The adjacent word after $F6C8 belongs to this JSL. It cannot be assumed to be another pointer.
00:F6CE   8   8   RTS               ; The normal handler returns M16. The suppressed path returns M8. RTS is width independent.
```

### 01:836B

Control sign check.

```asm
; Source    M   X   Instruction       Interpretation
01:836B   8   8   LDX $01           ; Load X from the control byte, independently of the live status.
01:836D   8   8   BPL $01:8372      ; Nonnegative branches with the zero flag from LDX intact.
01:836F   8   8   STZ $0E           ; Hide a suppressed record by clearing only +$0E. Coordinates, selector and control remain stale.
01:8371   8   8   RTL               ; Negative control leaves A low zero from the ID-zero dispatch.
```

### 01:8372

Initialize only at control zero. Copy pose on every nonnegative visit.

```asm
; Source    M   X   Instruction       Interpretation
01:8372   8   8   BNE $01:837F      ; A positive control skips all four initialization operations.
01:8374   8   8   INC $01           ; Control zero becomes one. X retains the old value.
01:8376   8   8   STZ $18           ; Clear the local byte at +$18 once.
01:8378   8   8   LDA $0B
01:837A   8   8   CLC
01:837B   8   8   ADC $10           ; Add part index to assembly base modulo 256.
01:837D   8   8   STA $16           ; Ordinary base $5D yields $5D, $5E and $5F.
01:837F   8   8   LDA $09E6
01:8382   8   8   STA $0E           ; Copy the full player visibility byte, including any high bits.
01:8384   8   8   LDA $09EF
01:8387   8   8   STA $17           ; Mirror the image byte, with no mask.
01:8389   8   8   LDA $09E9
01:838C   8   8   STA $11           ; Mirror attributes including facing.
01:838E   8   8   LDA $09F1
01:8391   8   8   STA $19           ; Mirror the separate player +$19 byte.
01:8393   8   8   REP #$20
01:8395  16   8   LDA $09DD
01:8398  16   8   STA $05           ; Copy integer X. The fractional byte at +$04 survives.
01:839A  16   8   LDA $09E0
01:839D  16   8   STA $08           ; Copy integer Y. The fractional byte at +$07 also survives.
01:839F  16   8   RTL               ; Returns M16, X8 with A equal to the player Y word.
```

### 00:DA23

The two preceding event passes.

```asm
; Source    M   X   Instruction       Interpretation
00:DA23   8   8   LDX $1F2A
00:DA26   8   8   BEQ $00:DA2D      ; Zero selects the regular type two pass.
00:DA28   8   8   JSR $DB7E
00:DA2B   8   8   BRA $00:DA30      ; The restricted pass converges on the same equipment sweep.
```

### 00:DA2D

Later stage-scheduler path from the dispatch review.

```asm
; Source    M   X   Instruction       Interpretation
00:DA2D   8   8   JSR $DB5D
00:DA30   8   8   JSR $DA7F         ; Both preceding paths reach the armor sweep.
00:DA33   8   8   LDA #$40
00:DA35   8   8   TRB $1F5F         ; Clear bit six after all three records.
00:DA38   8   8   PLD               ; Restore the outer page saved at $00:D958.
00:DA39   8   8   PLP               ; Only the enclosing scheduler restores the original P.
```

### 00:A5E4

Alternate caller under $00:A5C5.

```asm
; Source    M   X   Instruction       Interpretation
00:A5E4   8   8   SEP #$20
00:A5E6   8   8   LDA $34
00:A5E8   8   8   BNE $00:A605      ; A nonzero +$34 skips these passes.
00:A5EA   8   8   JSR $DB9F
00:A5ED   8   8   JSR $DB07
00:A5F0   8   8   JSR $DA7F         ; Update armor between the $1818 and $0B48 sweeps.
00:A5F3   8   8   JSR $DC06
00:A5F6   8   8   STZ $1F1E
00:A5F9   8   8   PEA $0000
00:A5FC   8   8   PLD               ; This route explicitly selects page zero after the following sweep.
```

### 04:B5BB

Producer retained from the family review.

```asm
; Source    M   X   Instruction       Interpretation
04:B5BB   8   8   REP #$10
04:B5BD   8  16   STZ $16
04:B5BF   8  16   LDA $1FD1
04:B5C2   8  16   LSR A             ; Bit zero affects the player base assembly, outside the three records.
04:B5C3   8  16   STA $0000
04:B5C6   8  16   BCC $04:B5CC
04:B5C8   8  16   LDA #$18
04:B5CA   8  16   STA $16
04:B5CC   8  16   LDX #$0AE8        ; Begin at the arms record.
04:B5CF   8  16   LDY #$0000
04:B5D2   8  16   LSR $0000         ; Consume original bits one, two and three in order.
04:B5D5   8  16   BCC $04:B5E9      ; A clear bit skips initialization without erasing an older status.
04:B5D7   8  16   INC $0000,X       ; Increment status. A prior $FF would wrap to zero.
04:B5DA   8  16   STZ $000A,X       ; ID zero selects the only verified bridge.
04:B5DD   8  16   STZ $0001,X       ; First eligible visit initializes assembly.
04:B5E0   8  16   TYA
04:B5E1   8  16   STA $000B,X       ; Part numbers zero, one and two.
04:B5E4   8  16   LDA #$5D
04:B5E6   8  16   STA $0010,X       ; Common base $5D.
04:B5E9   8  16   REP #$21
04:B5EB  16  16   TXA
04:B5EC  16  16   ADC #$0020
04:B5EF  16  16   TAX
04:B5F0  16  16   SEP #$20
04:B5F2   8  16   INY
04:B5F3   8  16   CPY #$0003
04:B5F6   8  16   BNE $04:B5D2
04:B5F8   8  16   SEP #$30
04:B5FA   8   8   RTS
```

### 04:A650

Other character from the existing family review.

```asm
; Source    M   X   Instruction       Interpretation
04:A650   8   8   LDA #$FF          ; Control $FF suppresses all three records without clearing their status.
04:A652   8   8   STA $0AE9
04:A655   8   8   STA $0B09
04:A658   8   8   STA $0B29
04:A65B   8   8   RTS
```

### 04:A675

Ordinary family reset.

```asm
; Source    M   X   Instruction       Interpretation
04:A675   8   8   LDA #$5D          ; Restore the base even for empty records.
04:A677   8   8   STA $0AF8
04:A67A   8   8   STA $0B18
04:A67D   8   8   STA $0B38
04:A680   8   8   STZ $0AE9         ; Reset the three controls to zero. Occupied records reinitialize on the next sweep.
04:A683   8   8   STZ $0B09
04:A686   8   8   STZ $0B29
04:A689   8   8   RTS
```

### 03:8F3F

A consumer from the opening-render review.

```asm
; Source    M   X   Instruction       Interpretation
03:8F3F   8  16   LDA $0B08
03:8F42   8  16   BEQ $03:8F4F
03:8F44   8  16   LDA $0B16         ; Require nonzero status and copied visibility on the body.
03:8F47   8  16   BEQ $03:8F4F
03:8F49   8  16   LDX #$0B08
03:8F4C   8  16   JSR $8F70         ; Body first.
03:8F4F   8  16   LDA $0B28
03:8F52   8  16   BEQ $03:8F5F
03:8F54   8  16   LDA $0B36
03:8F57   8  16   BEQ $03:8F5F
03:8F59   8  16   LDX #$0B28
03:8F5C   8  16   JSR $8F70         ; Then legs.
03:8F5F   8  16   LDA $0AE8
03:8F62   8  16   BEQ $03:8F6F
03:8F64   8  16   LDA $0AF6
03:8F67   8  16   BEQ $03:8F6F
03:8F69   8  16   LDX #$0AE8
03:8F6C   8  16   JSR $8F70         ; Arms last among the three equipment records.
03:8F6F   8  16   RTS
```

## Sources

- `docs/parity/native-code/x3/x3-shared-0081c0.md`
- `docs/parity/native-code/x3/x3-event-dispatch.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-service-04a63c.md`
- `docs/parity/native-code/x3/x3-actor-4e.md`
- `docs/parity/native-code/x3/x3-shared-00dd55.md`
- `XSharp/Engine/PlayerArmorGraphics.cs`
- `XSharp/Engine/PlayerArmor.cs`

## Open questions

- Regression. Sweep all sixteen lower equipment masks through $04:B5BB and $00:DA7F. Check initialization, changing live fields, untouched fractions, repeated positive controls and the $FF suppression from $04:A63C. Exercise both scheduler gates and compare submission order at $03:8F3F.
- PlayerArmorGraphics.RenderNativePlayerArmor draws the base, arms, legs and body from the current pose and equipment. The opening CPU path submits body, legs and arms before the separate player pass. Priority, device processing and painter order determine the final image. A different list order alone does not establish a rendering mismatch.
- Compare an actor record already occupied during a family change and a repeated capsule marker with a live capture. A clear equipment bit in the initializer alone leaves old occupancy intact. No meaning is assigned to unobserved nonzero IDs.
