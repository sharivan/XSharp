# X3 — Ganseki Carrier patrol velocity, deployment failures and the separate dive copy

$3C:B082 (headerless file offset $1E3082). The three short calls enter with D on carrier $35, DBR=$06 and byte registers. The 21 bytes here match the previously reviewed dive helper at $3C:B097 exactly, but the callers and placement gates differ. Bit six of +$11 chooses horizontal speed +128 or −128 in signed 8.8 units. The helper alone changes neither the vertical speed nor the empty-patrol countdown. A failed cargo allocation selects the empty route without canceling this speed assignment.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Carrier at D | +$0B | 1 | Deployment. The five demonstrated offsets have different initialization routes. | `3C:AB73`, `3C:AB75`, `3C:AB77` |
| Carrier at D | +$10 | 2 | Cached and live attributes. Only the live byte supplies this direction. | `3C:AB67`, `3C:AB69`, `3C:B082` |
| Carrier at D | +$1A | 2 | Signed 8.8 horizontal speed. Set bit six gives $0080 and clear gives $FF80. | `3C:B08A`, `3C:B08F`, `3C:B092` |
| Carrier at D | +$1C | 2 | Vertical speed cleared by the shared initializer, not by this call. | `02:E175` |
| Carrier at D | +$34 | 1 | Later countdown in empty patrol. No explicit seed on the three patrol routes shown. | `3C:ABE1`, `3C:AD81` |
| Carrier at D | +$35 | 2 | Original integer X on the non-dive path. | `3C:AB88` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `3C:AB94` | `9E AB` | `3C` | `3C:AB9E` | `3C:AB77` | Mine. |
| `3C:AB96` | `B9 AB` | `3C` | `3C:ABB9` | `3C:AB77` | Rock. |
| `3C:AB98` | `D2 AB` | `3C` | `3C:ABD2` | `3C:AB77` | Stationary. |
| `3C:AB9A` | `E8 AB` | `3C` | `3C:ABE8` | `3C:AB77` | Empty. |
| `3C:AB9C` | `F9 AB` | `3C` | `3C:ABF9` | `3C:AB77` | Dive. |
| `3C:AB56` | `5C E1 02` | encoded | `02:E15C` | `3C:AB55` | Statistics and clearing. |
| `3C:AB64` | `3F E1 02` | encoded | `02:E13F` | `3C:AB63` | Facing. |
| `3C:ABA1` | `75 AF` | `3C` | `3C:AF75` | `3C:ABA0` | Mine allocation. |
| `3C:ABBA` | `1B AF` | `3C` | `3C:AF1B` | `3C:ABB9` | Rock allocation. |
| `3C:ABAE` | `82 B0` | `3C` | `3C:B082` | `3C:ABAD` | Loaded mine patrol. |
| `3C:ABC7` | `82 B0` | `3C` | `3C:B082` | `3C:ABC6` | Loaded rock patrol. |
| `3C:ABE9` | `82 B0` | `3C` | `3C:B082` | `3C:ABE8` | Empty patrol. |
| `3C:AC33` | `97 B0` | `3C` | `3C:B097` | `3C:AC32` | Dive’s distinct half-speed routine. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 3C:B082

Choose horizontal velocity by the flag copied from the facing service.

```asm
; Source    M   X   Instruction       Interpretation
3C:B082   8   8   LDA $11           ; Read the live attribute byte.
3C:B084   8   8   BIT #$40          ; Immediate BIT changes Z only.
3C:B086   8   8   REP #$20          ; REP widens A without changing Z.
3C:B088  16   8   BEQ $3C:B08F      ; Clear bit six takes the negative arm.
3C:B08A  16   8   LDA #$0080        ; Set bit six gives half a pixel to the right.
3C:B08D  16   8   BRA $3C:B092
```

### 3C:B08F

Negative arm and common store.

```asm
; Source    M   X   Instruction       Interpretation
3C:B08F  16   8   LDA #$FF80        ; Half a pixel to the left.
3C:B092  16   8   STA $1A           ; Replace the entire horizontal speed word.
3C:B094  16   8   SEP #$20          ; Keep N/Z from the word load. Low A is $80 on both paths.
3C:B096   8   8   RTS               ; B is zero or $FF, N reflects direction, Z=0. C, V, X, Y, D and DBR are unchanged.
```

### 3C:AB55

Deployment dispatcher in the existing carrier review.

```asm
; Source    M   X   Instruction       Interpretation
3C:AB55   8   8   JSL $02E15C       ; Shared initialization clears both speed words.
3C:AB59   8   8   LDA #$04
3C:AB5B   8   8   STA $12
3C:AB5D   8   8   LDA #$02
3C:AB5F   8   8   STA $01
3C:AB61   8   8   STZ $03
3C:AB63   8   8   JSL $02E13F       ; Face the player before choosing a deployment.
3C:AB67   8   8   LDA $11
3C:AB69   8   8   STA $10           ; Cache the resulting flags.
3C:AB6B   8   8   LDA #$01
3C:AB6D   8   8   STA $2F
3C:AB6F   8   8   LDA #$80
3C:AB71   8   8   STA $37
3C:AB73   8   8   LDA $0B
3C:AB75   8   8   ASL A             ; Use twice the deployment as the directory displacement.
3C:AB76   8   8   TAX
3C:AB77   8   8   JSR ($AB94,X)
3C:AB7A   8   8   LDA $0B
3C:AB7C   8   8   CMP #$04
3C:AB7E   8   8   BEQ $3C:AB8A      ; The dive bypasses normal anchor installation.
3C:AB80   8   8   STZ $1F
3C:AB82   8   8   STZ $1E           ; Other deployments clear both acceleration bytes.
3C:AB84   8   8   REP #$20
3C:AB86  16   8   LDA $05
3C:AB88  16   8   STA $35           ; Save the carrier’s integer X for the 128-pixel turn gate.
3C:AB8A  16   8   REP #$20
3C:AB8C  16   8   LDA #$C5B4
3C:AB8F  16   8   STA $20
3C:AB91  16   8   SEP #$20
3C:AB93   8   8   RTS
```

### 02:E173

Inside the common initializer.

```asm
; Source    M   X   Instruction       Interpretation
02:E173  16  16   STZ $1A           ; Clear horizontal speed.
02:E175  16  16   STZ $1C           ; Clear vertical speed. The later half-speed helper only supplies X.
02:E177  16  16   STZ $1E
02:E179  16  16   SEP #$20
```

### 02:E13F

Facing source before placement dispatch.

```asm
; Source    M   X   Instruction       Interpretation
02:E13F   8   8   PHP
02:E140   8   8   REP #$20
02:E142  16   8   LDA $09DD
02:E145  16   8   SEC
02:E146  16   8   SBC $05           ; Subtract carrier integer X from player X modulo 65536.
02:E148  16   8   SEP #$20
02:E14A   8   8   BPL $02:E152      ; Use the word sign, including equality in the nonnegative arm.
02:E14C   8   8   LDA #$40
02:E14E   8   8   TRB $11           ; Clear bit six for a negative result.
02:E150   8   8   BRA $02:E156
```

### 02:E152

Player at or to the right within ordinary distances.

```asm
; Source    M   X   Instruction       Interpretation
02:E152   8   8   LDA #$40
02:E154   8   8   TSB $11           ; Set bit six on nonnegative wrapped differences.
02:E156   8   8   PLP
```

### 02:E157

Facing return.

```asm
; Source    M   X   Instruction       Interpretation
02:E157   8   8   RTL               ; Restore the caller’s status before the outer attribute read.
```

### 3C:AB9E

Mine patrol, deployment zero.

```asm
; Source    M   X   Instruction       Interpretation
3C:AB9E   8   8   LDY #$82
3C:ABA0   8   8   JSR $AF75
3C:ABA3   8   8   BNE $3C:ABE8      ; Mine failure skips the mount and uses the empty route.
3C:ABA5   8   8   JSR $B027         ; With a mine try exhaust, then the mount.
3C:ABA8   8   8   LDY #$08
3C:ABAA   8   8   JSR $AFE6
3C:ABAD   8   8   JSR $B082         ; Neither later failure prevents the half-speed assignment.
3C:ABB0   8   8   LDA #$00
3C:ABB2   8   8   JSL $04B967
3C:ABB6   8   8   STZ $02           ; Enter loaded patrol.
3C:ABB8   8   8   RTS
```

### 3C:ABB9

Rock patrol, deployment one.

```asm
; Source    M   X   Instruction       Interpretation
3C:ABB9   8   8   JSR $AF1B
3C:ABBC   8   8   BNE $3C:ABE8      ; Rock failure takes the same empty route.
3C:ABBE   8   8   JSR $B027
3C:ABC1   8   8   LDY #$09
3C:ABC3   8   8   JSR $AFE6
3C:ABC6   8   8   JSR $B082         ; After both attempts, set half speed.
3C:ABC9   8   8   LDA #$01
3C:ABCB   8   8   JSL $04B967
3C:ABCF   8   8   STZ $02           ; Enter loaded patrol after selector one.
3C:ABD1   8   8   RTS
```

### 3C:ABD2

Stationary deployment two.

```asm
; Source    M   X   Instruction       Interpretation
3C:ABD2   8   8   STZ $2F
3C:ABD4   8   8   LDY #$0C
3C:ABD6   8   8   JSR $AFE6
3C:ABD9   8   8   LDA #$04
3C:ABDB   8   8   JSL $04B967
3C:ABDF   8   8   LDA #$01
3C:ABE1   8   8   STA $34           ; Unlike the patrol paths this initializes +$34 to one.
3C:ABE3   8   8   LDA #$04
3C:ABE5   8   8   STA $02           ; Enter state four without calling either speed helper.
3C:ABE7   8   8   RTS
```

### 3C:ABE8

Empty patrol, deployment three or cargo failure.

```asm
; Source    M   X   Instruction       Interpretation
3C:ABE8   8   8   JSR $B082         ; Set half speed before requesting exhaust.
3C:ABEB   8   8   JSR $B027
3C:ABEE   8   8   LDA #$04
3C:ABF0   8   8   JSL $04B967       ; Selector four.
3C:ABF4   8   8   LDA #$02
3C:ABF6   8   8   STA $02           ; State two. No write to +$34 on this path.
3C:ABF8   8   8   RTS
```

### 3C:AC32

Dive deployment four.

```asm
; Source    M   X   Instruction       Interpretation
3C:AC32   8   8   JSR $B097         ; Uses the separate identical routine that follows this one.
```

### 3C:AD81

Later empty-patrol countdown.

```asm
; Source    M   X   Instruction       Interpretation
3C:AD81   8   8   DEC $34           ; Only when the earlier turn and firing gates declined. An initial zero becomes $FF.
3C:AD83   8   8   BNE $3C:AD89
3C:AD85   8   8   LDA #$06
3C:AD87   8   8   STA $02           ; A decrement to zero selects state six.
3C:AD89   8   8   RTS
```

## Sources

- `docs/parity/native-code/x3/x3-actor-ganseki-carrier.md`
- `docs/parity/native-code/x3/x3-pool-f8d8-18.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/enemies/native/review/X3-GansekiCarrier.md`
- `XSharp.Enemies.X3/Enemies/Functional/GansekiCarrier.cs`
- `XSharp.Tests/X3GansekiCarrierReviewTests.cs`

## Open questions

- Regression. Compare the two 21-byte helper intervals in this revision. For each of the five deployments run initialization with equal integer X and with the player one pixel left. Exhaust the carrier’s actor pool separately from the effect and projectile pools. A cargo failure still enters half-speed state two.
- GansekiCarrier.HalfSpeed and the equality choice in OnSpawn agree with these ordinary cases. BeginPatrol always seeds timer=256. The reviewed native initialization preserves a preexisting +$34 on the empty path. Determine whether the slot allocator or earlier cleanup guarantees zero in actual play before claiming a shorter native wait.
