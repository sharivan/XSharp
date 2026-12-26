# X3 — Ganseki Carrier forward material probe and branch priority

$3C:B069 (headerless file offset $1E3069). Loaded and empty patrol call with byte registers, DBR=$06 and D on the carrier. After movement, the sign of the entire horizontal speed word chooses a single point 19 pixels left or right at the current integer Y. Zero speed probes right. The existing signed-probe review supplies the scene and map indexing. Here AND #$7F discards the material high bit. The callers branch on any remaining bit before testing patrol distance, firing or the empty countdown.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Carrier at D | +$1A | 2 | Signed 8.8 speed. The sign bit belongs to +$1B. | `3C:B071`, `3C:B075` |
| Carrier at D | +$29 | 2 | Signed byte pair (−19,0) or (19,0), left in the slot after the test. | `3C:B069`, `3C:B06D`, `3C:B079` |
| Carrier at D | +$39 | 2 | Cargo link. Mode four suppresses the loaded-patrol probe. | `3C:B1A5`, `3C:B1A7`, `3C:B1AC` |
| Low WRAM | $0000 | 4 | Sample X and Y words modulo 65536. No fractional position byte contributes. | `04:BE74`, `04:BE7A`, `04:BE87`, `04:BE91` |
| Low WRAM | $09C2 | 3 | Current long material base. The next byte is also copied but is outside the indirect pointer. | `04:BEAD`, `04:BEB2`, `04:BEB7` |
| Bank $7E | $2800 + cell offset | 2 | Mutable map number. Low seven material bits, not this map number, determine the turn. | `04:BEA8`, `04:BEB7`, `3C:B07F` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `3C:AD1B` | `8E D7 02` | encoded | `02:D78E` | `3C:AD1A` | Loaded movement. |
| `3C:AD22` | `A3 B1` | `3C` | `3C:B1A3` | `3C:AD21` | Cargo removal check. |
| `3C:AD27` | `69 B0` | `3C` | `3C:B069` | `3C:AD26` | Loaded terrain check. |
| `3C:AD6F` | `8E D7 02` | encoded | `02:D78E` | `3C:AD6E` | Empty movement. |
| `3C:AD73` | `69 B0` | `3C` | `3C:B069` | `3C:AD72` | Empty terrain check. |
| `3C:B07C` | `4F BE 04` | encoded | `04:BE4F` | `3C:B07B` | Signed material probe. |
| `04:BE50` | `53 BE` | `04` | `04:BE53` | `04:BE4F` | Point-probe wrapper. |
| `04:BEA6` | `2F BF` | `04` | `04:BF2F` | `04:BEA5` | Scene and cell encoder. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 3C:B069

One forward sample.

```asm
; Source    M   X   Instruction       Interpretation
3C:B069   8   8   STZ $2A           ; No vertical displacement.
3C:B06B   8   8   LDA #$ED
3C:B06D   8   8   STA $29           ; Default signed byte −19.
3C:B06F   8   8   REP #$20
3C:B071  16   8   LDA $1A           ; Use word N from the live horizontal speed.
3C:B073  16   8   SEP #$20
3C:B075   8   8   BMI $3C:B07B      ; N survives SEP. Keep −19 only for negative speeds.
3C:B077   8   8   LDA #$13
3C:B079   8   8   STA $29           ; Speed zero and positive speeds use +19, independently of +$11.
3C:B07B   8   8   JSL $04BE4F       ; Pass the actor D to the signed point probe.
3C:B07F   8   8   AND #$7F          ; Mask only the returned low byte. $80 becomes zero, $81 becomes one.
3C:B081   8   8   RTS               ; Return B=0, N=0, Z iff masked material is zero. X, C, V, D and DBR survive. Y holds the low byte of the map number.
```

### 3C:AD1A

Loaded patrol after horizontal integration.

```asm
; Source    M   X   Instruction       Interpretation
3C:AD1A   8   8   JSL $02D78E
3C:AD1E   8   8   JSR $B178         ; Copy the new position to cargo.
3C:AD21   8   8   JSR $B1A3
3C:AD24   8   8   BNE $3C:AD4C      ; A pending cargo removal bypasses the terrain request entirely.
3C:AD26   8   8   JSR $B069         ; Probe before any range or aiming tests.
3C:AD29   8   8   BNE $3C:AD3F      ; Turn on any nonzero low seven bits.
3C:AD2B   8   8   JSR $B0C1
3C:AD2E   8   8   BNE $3C:AD3F      ; A separate distance failure uses the same turn path.
3C:AD30   8   8   LDA $0B
3C:AD32   8   8   BEQ $3C:AD39      ; Mine patrol skips the horizontal release test.
3C:AD34   8   8   JSR $B0DB
3C:AD37   8   8   BNE $3C:AD43      ; Rock release can preempt the vertical firing test.
3C:AD39   8   8   JSR $B10D
3C:AD3C   8   8   BNE $3C:AD5F
3C:AD3E   8   8   RTS
```

### 3C:B1A3

Earlier loaded-patrol veto.

```asm
; Source    M   X   Instruction       Interpretation
3C:B1A3   8   8   REP #$10
3C:B1A5   8  16   LDX $39           ; Follow the link word at +$39.
3C:B1A7   8  16   LDA $0001,X
3C:B1AA   8  16   SEP #$10
3C:B1AC   8   8   CMP #$04          ; Compare linked mode with four.
3C:B1AE   8   8   BNE $3C:B1B3
3C:B1B0   8   8   LDA #$01          ; Report nonzero to $3C:AD24.
3C:B1B2   8   8   RTS
```

### 3C:B1B3

Other linked modes.

```asm
; Source    M   X   Instruction       Interpretation
3C:B1B3   8   8   LDA #$00          ; Zero permits the probe.
3C:B1B5   8   8   RTS
```

### 3C:AD6E

Empty patrol.

```asm
; Source    M   X   Instruction       Interpretation
3C:AD6E   8   8   JSL $02D78E       ; Integrate before the probe.
3C:AD72   8   8   JSR $B069
3C:AD75   8   8   BNE $3C:AD8A      ; Turn before both the range check and shot selection.
3C:AD77   8   8   JSR $B0C1
3C:AD7A   8   8   BNE $3C:AD8A
3C:AD7C   8   8   JSR $B10D
3C:AD7F   8   8   BNE $3C:AD8E      ; A shot also preempts the countdown.
3C:AD81   8   8   DEC $34           ; Only the remaining path decrements +$34.
3C:AD83   8   8   BNE $3C:AD89
3C:AD85   8   8   LDA #$06
3C:AD87   8   8   STA $02
3C:AD89   8   8   RTS
```

### 04:BE4F

Shared point-probe entry in x3-service-04be4f.

```asm
; Source    M   X   Instruction       Interpretation
04:BE4F   8   8   JSR $BE53         ; Keep the caller’s short return separate from the long return.
04:BE52   8   8   RTL
```

### 04:BE53

Switch from actor D to scratch.

```asm
; Source    M   X   Instruction       Interpretation
04:BE53   8   8   PHD
04:BE54   8   8   PHX               ; Save the byte X before widening.
04:BE55   8   8   PHP
04:BE56   8   8   REP #$30
04:BE58  16  16   TDC
04:BE59  16  16   TAX               ; X becomes the original actor D.
04:BE5A  16  16   LDA #$0000
04:BE5D  16  16   TCD               ; Use D zero internally.
04:BE5E  16  16   SEP #$20
04:BE60   8  16   BRA $04:BE69
```

### 04:BE69

Form signed word coordinates.

```asm
; Source    M   X   Instruction       Interpretation
04:BE69   8  16   STZ $01
04:BE6B   8  16   LDA $29,X
04:BE6D   8  16   BPL $04:BE71
04:BE6F   8  16   DEC $01           ; Sign extend the horizontal offset into the scratch high byte.
04:BE71   8  16   CLC
04:BE72   8  16   ADC $05,X
04:BE74   8  16   STA $00
04:BE76   8  16   LDA $06,X
04:BE78   8  16   ADC $01           ; Include carry from the low-byte addition.
04:BE7A   8  16   STA $01
04:BE7C   8  16   STZ $03
04:BE7E   8  16   LDA $2A,X         ; The caller cleared the vertical offset.
04:BE80   8  16   BPL $04:BE84
04:BE82   8  16   DEC $03
04:BE84   8  16   CLC
04:BE85   8  16   ADC $08,X
04:BE87   8  16   STA $02
04:BE89   8  16   AND #$F0
04:BE8B   8  16   STA $0A           ; Save the aligned map-row origin.
04:BE8D   8  16   LDA $09,X
04:BE8F   8  16   ADC $03
04:BE91   8  16   STA $03           ; Scratch Y equals actor integer Y.
04:BE93   8  16   STA $0B
```

### 04:BEA3

Resolve the current scene, map and material.

```asm
; Source    M   X   Instruction       Interpretation
04:BEA3   8  16   REP #$20
04:BEA5  16  16   JSR $BF2F         ; The shared encoder selects the scene from $7E:E800 and returns the cell’s byte offset in X.
04:BEA8  16  16   LDA $7E2800,X     ; Read the mutable map number.
04:BEAC  16  16   TAY               ; This word later truncates to low Y.
04:BEAD  16  16   LDA $09C2         ; Use the current material directory base.
04:BEB0  16  16   STA $10
04:BEB2  16  16   LDA $09C4
04:BEB5  16  16   STA $12
04:BEB7  16  16   LDA [$10],Y       ; Read an unscaled material index through the long pointer.
04:BEB9  16  16   AND #$00FF        ; Clear B before restoring caller status.
04:BEBC  16  16   PLP               ; Restore M8/X8 and saved C/V. Subsequent pulls and AND replace N/Z.
```

### 04:BEBD

Restore the caller’s X and D.

```asm
; Source    M   X   Instruction       Interpretation
04:BEBD   8   8   PLX
04:BEBE   8   8   PLD               ; The caller’s AND overwrites the flags from PLD and establishes the branch result.
04:BEBF   8   8   RTS
```

## Sources

- `docs/parity/native-code/x3/x3-pool-f8d8-18.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-service-04be4f.md`
- `docs/parity/native-code/x3/x3-actor-ganseki-carrier.md`
- `docs/enemies/native/review/X3-GansekiCarrier.md`
- `XSharp.Enemies.X3/Enemies/Functional/GansekiCarrier.cs`
- `XSharp.Tests/X3GansekiCarrierReviewTests.cs`

## Open questions

- Regression. Cross a scene boundary from X=$00F5 with speeds $FF80, zero and $0080, deliberately reversing the facing bit. Seed scene and material RAM to distinguish $00, $80, $81 and $FF. A blocked sample skips range and leaves the countdown alone. Linked mode four skips the sample.
- GansekiCarrier.Patrol uses the same 19-pixel distance and $7F mask but derives its sign from Direction. Normal half-speed deployment and reversal keep the signs consistent. Compare any zero-speed or interrupted patrol before treating the independent sign sources as a gameplay difference.
