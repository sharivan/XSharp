# X3 — Player terrain $30 entry and $31 edges share the small effect pool

$04:B209 (headerless file offset $023209). The pre-input pass samples integer X at Y+8 for code $30. The following service at $04:B264 (file $023264) samples Y−8 for $31 and may perform another read to the right. Both require nonzero raw HP. The first requests a small effect only on entry. The second requests on entry or exit. A failed reservation still commits the history. D=$09D8, DBR=$06, binary M8/X8 on entry and return.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player $09D8 | +$27 | 1 | Raw HP tested before committing a current bit or requesting an exit. | `04:B218`, `04:B279`, `04:B27F` |
| Player $09D8 | +$29 | 2 | Two signed probe offsets. | `04:B20B`, `04:B20F`, `04:B266`, `04:B26A`, `04:B2CB` |
| Player $09D8 | +$AE | 1 | History for code $30. New contact has low bits 01. | `04:B209`, `04:B21E`, `04:B222` |
| Player $09D8 | +$AF | 1 | History for code $31. Low bits 01 and 10 request effects. Current bit suppresses wall dust. | `04:B264`, `04:B275`, `04:B288`, `04:B28C` |
| Small slot | +$05 | 2 | Integer X. Only the second producer uses cell-aligned positions. | `04:B246`, `04:B2B6`, `04:B2F1`, `04:B2F9` |
| Small slot | +$08 | 2 | Integer Y. | `04:B257`, `04:B2BE` |
| Small slot | +$0A | 2 | Type $10, arguments $12 or $14. | `04:B233`, `04:B238`, `04:B2A0`, `04:B2A5` |
| Small slot | +$11 | 1 | Base mask $30, optional bit six for second upper match. | `04:B23F`, `04:B2AC`, `04:B2DA` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `04:801E` | `62 B1` | `04` | `04:B162` | `04:801D` | Gravity latch. |
| `04:8021` | `A8 B1` | `04` | `04:B1A8` | `04:8020` | Earlier marker. |
| `04:8024` | `09 B2` | `04` | `04:B209` | `04:8023` | Lower sample. |
| `04:8027` | `64 B2` | `04` | `04:B264` | `04:8026` | Upper sample. |
| `04:802A` | `32 B3` | `04` | `04:B332` | `04:8029` | Spray clock. |
| `04:B212` | `AD B5` | `04` | `04:B5AD` | `04:B211` | Lower probe. |
| `04:B229` | `59 D8 02` | encoded | `02:D859` | `04:B228` | Allocate. |
| `04:B25E` | `2B 80 01` | encoded | `01:802B` | `04:B25D` | Cue. |
| `04:B26D` | `AD B5` | `04` | `04:B5AD` | `04:B26C` | Upper probe. |
| `04:B296` | `59 D8 02` | encoded | `02:D859` | `04:B295` | Allocate. |
| `04:B2CE` | `AD B5` | `04` | `04:B5AD` | `04:B2CD` | Second upper probe. |
| `04:B2FF` | `2B 80 01` | encoded | `01:802B` | `04:B2FE` | Cue. |
| `04:B5B4` | `4F BE 04` | encoded | `04:BE4F` | `04:B5B3` | Map lookup. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 04:801D

Pre-input ordering.

```asm
; Source    M   X   Instruction       Interpretation
04:801D   8   8   JSR $B162
04:8020   8   8   JSR $B1A8         ; The existing $0E water-marker probe comes first.
04:8023   8   8   JSR $B209         ; With one free record, an admitted $30 transition takes priority over $31.
04:8026   8   8   JSR $B264
04:8029   8   8   JSR $B332         ; Spray countdown follows both probes.
04:802C   8   8   REP #$20
```

### 04:B206

Shared early exit.

```asm
; Source    M   X   Instruction       Interpretation
04:B206   8   8   SEP #$30          ; Restore M8/X8. No persistent success status is consumed by the caller.
04:B208   8   8   RTS
```

### 04:B209

Lower sample.

```asm
; Source    M   X   Instruction       Interpretation
04:B209   8   8   ASL $AE           ; Shift previous current bit into bit one. Higher history also shifts.
04:B20B   8   8   STZ $29
04:B20D   8   8   LDA #$08
04:B20F   8   8   STA $2A
04:B211   8   8   JSR $B5AD         ; Read at (X,Y+8).
04:B214   8   8   CMP #$30
04:B216   8   8   BNE $04:B206
04:B218   8   8   LDA $27
04:B21A   8   8   BEQ $04:B206      ; HP is a raw byte. Even $80 passes.
04:B21C   8   8   LDA #$01
04:B21E   8   8   TSB $AE           ; Commit a match before testing previous history.
04:B220   8   8   LDA #$02
04:B222   8   8   BIT $AE
04:B224   8   8   BNE $04:B206      ; Sustained contact returns with no allocation.
04:B226   8   8   REP #$10
04:B228   8  16   JSL $02D859
```

### 04:B22C

Lower request.

```asm
; Source    M   X   Instruction       Interpretation
04:B22C   8  16   BNE $04:B261      ; No retry on the next sustained visit after exhaustion.
04:B22E   8  16   INC $0000,X
04:B231   8  16   LDA #$10
04:B233   8  16   STA $000A,X
04:B236   8  16   LDA #$12
04:B238   8  16   STA $000B,X       ; ID $10 argument $12.
04:B23B   8  16   LDA $11
04:B23D   8  16   AND #$30
04:B23F   8  16   STA $0011,X       ; Keep attribute bits four and five.
04:B242   8  16   REP #$21
04:B244  16  16   LDA $05
04:B246  16  16   STA $0005,X       ; Integer X copied directly.
04:B249  16  16   LDA $2A
04:B24B  16  16   AND #$00FF
04:B24E  16  16   ADC $08
04:B250  16  16   AND #$FFF0
04:B253  16  16   CLC
04:B254  16  16   ADC #$0008        ; Y is the center of the 16-pixel band containing Y+8.
04:B257  16  16   STA $0008,X
04:B25A  16  16   LDA #$0014
04:B25D  16  16   JSL $01802B       ; Request CPU cue $14 only after allocation. At this site A and X are wide.
04:B261  16  16   SEP #$30          ; Failure joins with byte A and word X.
04:B263   8   8   RTS
```

### 04:B264

Upper sample and exit edge.

```asm
; Source    M   X   Instruction       Interpretation
04:B264   8   8   ASL $AF           ; Separate shift register.
04:B266   8   8   STZ $29
04:B268   8   8   LDA #$F8
04:B26A   8   8   STA $2A
04:B26C   8   8   JSR $B5AD         ; The signed probe Y offset is minus eight.
04:B26F   8   8   CMP #$31
04:B271   8   8   BEQ $04:B27F
04:B273   8   8   LDA #$02
04:B275   8   8   BIT $AF
04:B277   8   8   BEQ $04:B206      ; No match needs a previous match and nonzero HP to request an exit effect.
04:B279   8   8   LDA $27
04:B27B   8   8   BEQ $04:B206
04:B27D   8   8   BRA $04:B293      ; An exit leaves current bit zero.
```

### 04:B27F

Upper match.

```asm
; Source    M   X   Instruction       Interpretation
04:B27F   8   8   LDA $27
04:B281   8   8   BNE $04:B286      ; A zero HP sample leaves the shifted history with current bit zero.
04:B283   8   8   JMP $B302
```

### 04:B286

Upper entry edge.

```asm
; Source    M   X   Instruction       Interpretation
04:B286   8   8   LDA #$01
04:B288   8   8   TSB $AF
04:B28A   8   8   LDA #$02
04:B28C   8   8   BIT $AF
04:B28E   8   8   BEQ $04:B293      ; Only a new match allocates on this branch.
04:B290   8   8   JMP $B302
```

### 04:B293

Reserve for either upper edge.

```asm
; Source    M   X   Instruction       Interpretation
04:B293   8   8   REP #$10
04:B295   8  16   JSL $02D859       ; The allocator returns M8/X16.
```

### 04:B299

Upper request and second lookup.

```asm
; Source    M   X   Instruction       Interpretation
04:B299   8  16   BNE $04:B302
04:B29B   8  16   INC $0000,X
04:B29E   8  16   LDA #$10
04:B2A0   8  16   STA $000A,X
04:B2A3   8  16   LDA #$14
04:B2A5   8  16   STA $000B,X       ; ID $10 argument $14.
04:B2A8   8  16   LDA $11
04:B2AA   8  16   AND #$30
04:B2AC   8  16   STA $0011,X
04:B2AF   8  16   REP #$21
04:B2B1  16  16   LDA $05
04:B2B3  16  16   AND #$FFF0
04:B2B6  16  16   STA $0005,X       ; Start from integer X rounded down to 16.
04:B2B9  16  16   LDA $08
04:B2BB  16  16   ADC #$FFF8
04:B2BE  16  16   STA $0008,X       ; Use Y minus eight, modulo 65536.
04:B2C1  16  16   PHX
04:B2C2  16  16   SEP #$20
04:B2C4   8  16   LDA $05
04:B2C6   8  16   AND #$07
04:B2C8   8  16   CLC
04:B2C9   8  16   ADC #$08          ; Additional X sample offset 8 + (X & 7). It can remain in the original cell.
04:B2CB   8  16   STA $29
04:B2CD   8  16   JSR $B5AD         ; Read again at Y minus eight. PHX and PLX protect the reserved slot.
04:B2D0   8  16   PLX
04:B2D1   8  16   CMP #$31
04:B2D3   8  16   BNE $04:B2E5
04:B2D5   8  16   LDA $0011,X
04:B2D8   8  16   ORA #$40
04:B2DA   8  16   STA $0011,X       ; A second $31 sample sets attribute bit six on both edges.
04:B2DD   8  16   LDA #$01
04:B2DF   8  16   BIT $AF
04:B2E1   8  16   BNE $04:B2FC      ; Both matches keep the original aligned X.
04:B2E3   8  16   BRA $04:B2EB
```

### 04:B2E5

Boundary adjustment and cue.

```asm
; Source    M   X   Instruction       Interpretation
04:B2E5   8  16   LDA #$01
04:B2E7   8  16   BIT $AF
04:B2E9   8  16   BEQ $04:B2FC      ; If both current and second samples miss $31 keep the aligned X.
04:B2EB   8  16   LDA #$10
04:B2ED   8  16   CLC
04:B2EE   8  16   ADC $0005,X       ; Exactly one match selects the next 16-pixel boundary.
04:B2F1   8  16   STA $0005,X
04:B2F4   8  16   LDA $0006,X
04:B2F7   8  16   ADC #$00          ; Propagate the carry to the high byte.
04:B2F9   8  16   STA $0006,X
04:B2FC   8  16   LDA #$14
04:B2FE   8  16   JSL $01802B       ; Same CPU cue, this time with byte A.
04:B302   8  16   SEP #$30          ; Also reached on refusal. D and DBR restored, other registers and flags scratch.
04:B304   8   8   RTS
```

### 04:B5AD

Existing terrain service.

```asm
; Source    M   X   Instruction       Interpretation
04:B5AD   8   8   LDA $7E
04:B5AF   8   8   BIT #$10
04:B5B1   8   8   BNE $04:B5B8      ; Bit four supplies zero instead of reading the map. This can cause a $31 exit.
04:B5B3   8   8   JSL $04BE4F
04:B5B7   8   8   RTS
```

### 04:B5B8

Suppressed read.

```asm
; Source    M   X   Instruction       Interpretation
04:B5B8   8   8   LDA #$00          ; Return zero even on the second probe.
04:B5BA   8   8   RTS
```

## Sources

- `docs/parity/native-code/x3/x3-player-states.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-pool-f527-0c.md`
- `docs/parity/native-code/x3/x3-service-04d06f.md`
- `docs/parity/native-code/x3/x3-actor-20.md`
- `XSharpShared/Engine/Collision/CollisionData.cs`
- `XSharp/Engine/Entities/PlayerWaterEffects.cs`

## Open questions

- Regression. Use a synthetic foreground map with independently controlled left and right cells. Test both upper edges with and without a second match, carry across X=$00FF, raw HP $80, suppressed reads and pool exhaustion. Verify the actual pre-input ordering and both CPU cue widths.
- CollisionData still names these values UNKNOW30 and UNKNOW31. PlayerWaterEffects tracks WATER_SURFACE at Y+8, a moving line and water bubbles. These probes compare two additional literal values and publish $10 records. Identify actual stage cells and roles before assigning a material name or claiming a visible deficiency.
- The synthetic map exercises real foreground address calculations. Cue calls are intercepted at $01:802B. No playback or live-stage occurrence is inferred.
