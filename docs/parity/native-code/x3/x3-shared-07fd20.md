# X3 — Diagonal scene particles consume a second draw only on allocation

$07:FD20 (headerless file offset $03FD20). One call per eligible $09CB residue zero modulo eight can enter $07:FD61 (file $03FD61). Every attempt draws a selector. Only a successful small-pool reservation draws the X displacement. That shifts the later command test at $04:97CA or the actor $14 variant in the bank-zero callers. D may be the player record or zero, DBR=$06. Both widths become bytes at entry and on every return. All sums below assume binary arithmetic.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $09CB | 1 | Low three clock bits gate this producer. | `07:FD22`, `07:FD25`, `07:FD27` |
| Low WRAM | $0000 | 2 | Selector word, reused for the jitter after both speed reads. | `07:FD66`, `07:FD8E`, `07:FDC4`, `07:FDCD` |
| Small record X | +$00 | 3 | Occupancy byte set on a free header. Primary offset becomes one on setup. Secondary offset is $1C. | `07:FD71`, `07:FD84`, `02:F267`, `02:F2A7` |
| Small record X | +$0A | 2 | Actor $10 plus a transient initialization selector. | `07:FD76`, `07:FD7F`, `02:F269`, `02:F26B` |
| Small record X | +$05 | 2 | Integer X at camera left plus signed base plus unsigned jitter. | `07:FDC9`, `07:FDCD`, `07:FDD0` |
| Small record X | +$08 | 2 | Integer Y at camera top minus 16 or plus 224. | `07:FDB7`, `07:FDBA` |
| Small record X | +$1A | 4 | Signed X and upward velocities applied after setup and only while within the margin. | `07:FD9A`, `07:FDA0`, `02:F422` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `02:F2C8` | `14 F4` | `02` | `02:F414` | `02:F2A9` | Pre-move culling and diagonal motion. |
| `04:97C7` | `20 FD 07` | encoded | `07:FD20` | `04:97C6` | Recurring player call. |
| `04:97CB` | `35 BE 04` | encoded | `04:BE35` | `04:97CA` | Independent command roll. |
| `04:97D5` | `00 80 01` | encoded | `01:8000` | `04:97D4` | CPU command. |
| `00:94F2` | `20 FD 07` | encoded | `07:FD20` | `00:94F1` | First small effect. |
| `00:94F6` | `37 FD 07` | encoded | `07:FD37` | `00:94F5` | First enemy call. |
| `00:951B` | `20 FD 07` | encoded | `07:FD20` | `00:951A` | Second small effect. |
| `00:951F` | `37 FD 07` | encoded | `07:FD37` | `00:951E` | Second enemy call. |
| `07:FD2A` | `35 BE 04` | encoded | `04:BE35` | `07:FD29` | Selector roll. |
| `07:FD34` | `61 FD` | `07` | `07:FD61` | `07:FD33` | Reservation path. |
| `07:FD6C` | `59 D8 02` | encoded | `02:D859` | `07:FD6B` | Check all forty small slots. |
| `07:FDBE` | `35 BE 04` | encoded | `04:BE35` | `07:FDBD` | Position roll. |
| `02:F2A4` | `67 B9 04` | encoded | `04:B967` | `02:F2A3` | Set the sequence. |
| `02:F415` | `8A D5 02` | encoded | `02:D58A` | `02:F414` | Margin test. |
| `02:F41B` | `28 D9 02` | encoded | `02:D928` | `02:F41A` | Release. |
| `02:F41F` | `4A B9 04` | encoded | `04:B94A` | `02:F41E` | Advance animation. |
| `02:F423` | `8E D7 02` | encoded | `02:D78E` | `02:F422` | Integrate position. |
| `02:F427` | `36 D6 02` | encoded | `02:D636` | `02:F426` | Bounds and submission. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:D0E8` | `0350E8` | `07:FD30` | 16 | 1 | 1 | 16 | Complete nibble-to-selector map. |
| `06:D0D4` | `0350D4` | `07:FD97`, `07:FD9D` | 5 | 4 | 2 + 2 | 20 | Signed X and upward velocities by selector. |
| `06:D976` | `035976` | `02:F270`, `02:F29B`, `02:F2A0`, `02:F296` | 5 | 4 | 1 + 1 + 1 + 1 | 20 | Operand `06:D8DE`, first byte index 152. Only the five initialization records reached by this producer. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 04:97C6

Shared scripted-player step.

```asm
; Source    M   X   Instruction       Interpretation
04:97C6   8  16   JSL $07FD20       ; Some callers arrive M8/X16 and others M8/X8. The nested SEP selects byte indexes in both cases.
```

### 04:97CA

Actual continuation widths after $FD20.

```asm
; Source    M   X   Instruction       Interpretation
04:97CA   8   8   JSL $04BE35       ; The continuation has X8, including after a skipped emission or a failed reservation. The generator preserves both widths.
04:97CE   8   8   AND #$17          ; Test bits 0, 1, 2 and 4 only. A low byte of eight also passes.
04:97D0   8   8   BNE $04:97D8
04:97D2   8   8   LDA #$23
04:97D4   8   8   JSL $018000       ; CPU command $23 on zero. Counted separately from the effect.
04:97D8   8   8   RTS
```

### 00:94F1

Bank-zero pair.

```asm
; Source    M   X   Instruction       Interpretation
00:94F1   8   8   JSL $07FD20       ; Gate the smaller actor first.
00:94F5   8   8   JSL $07FD37       ; The enemy producer independently checks the six low clock bits and shares the generator.
```

### 00:951A

Bank-zero pair.

```asm
; Source    M   X   Instruction       Interpretation
00:951A   8   8   JSL $07FD20       ; Gate the smaller actor first.
00:951E   8   8   JSL $07FD37       ; The enemy producer independently checks the six low clock bits and shares the generator.
```

### 07:FD20

Clock gate and lookup.

```asm
; Source    M   X   Instruction       Interpretation
07:FD20   8   8   SEP #$30          ; Discard both index high bytes. No direct-page operands in this procedure.
07:FD22   8   8   LDA $09CB
07:FD25   8   8   AND #$07
07:FD27   8   8   BNE $07:FD36      ; On the skipped path low A=1..7, N/Z clear, C/V unchanged.
07:FD29   8   8   JSL $04BE35       ; Advance the 16-bit state at $09D6 before testing capacity.
07:FD2D   8   8   AND #$0F
07:FD2F   8   8   TAX
07:FD30   8   8   LDA $D0E8,X       ; Index by the low nibble. Selector two appears four times, all others three times. This is a lookup multiplicity, independent of RNG uniformity.
07:FD33   8   8   JSR $FD61         ; The allocation path always returns M8/X8.
07:FD36   8   8   RTL
```

### 07:FD61

Reservation and two speed words.

```asm
; Source    M   X   Instruction       Interpretation
07:FD61   8   8   REP #$30
07:FD63  16  16   AND #$00FF
07:FD66  16  16   STA $0000         ; Mask off the hidden accumulator byte and preserve the five-way selector as a word.
07:FD69  16  16   SEP #$20
07:FD6B   8  16   JSL $02D859
07:FD6F   8  16   BNE $07:FDD3      ; A full pool returns directly with low A=1 and Z clear. Neither a position roll nor a child write follows.
07:FD71   8  16   INC $0000,X
07:FD74   8  16   LDA #$10
07:FD76   8  16   STA $000A,X
07:FD79   8  16   LDA $0000
07:FD7C   8  16   CLC
07:FD7D   8  16   ADC #$26          ; Add $26 to produce the initialization selector $26..2A.
07:FD7F   8  16   STA $000B,X
07:FD82   8  16   LDA #$1C
07:FD84   8  16   STA $0002,X       ; Set secondary offset $1C before the primary initializer. The source comparison with charged Gravity Well documents this same movement branch.
07:FD87   8  16   LDA #$20
07:FD89   8  16   STA $0011,X       ; Seed $20. The initializer can merge the low mapping nibble later.
07:FD8C   8  16   REP #$20
07:FD8E  16  16   LDA $0000
07:FD91  16  16   AND #$00FF
07:FD94  16  16   ASL A
07:FD95  16  16   ASL A
07:FD96  16  16   TAY
07:FD97  16  16   LDA $D0D4,Y       ; X speed in signed 8.8. The five integer speeds are +8, +6, -18, -8 and -6.
07:FD9A  16  16   STA $001A,X
07:FD9D  16  16   LDA $D0D6,Y       ; The upward-positive Y word is the negative of X. $02:D78E subtracts it, giving identical screen-space changes along both axes.
07:FDA0  16  16   STA $001C,X
07:FDA3  16  16   CPY #$0008
07:FDA6  16  16   BPL $07:FDB0      ; CPY receives 0, 4, 8, 12 or 16. A nonnegative difference selects the lower start.
07:FDA8  16  16   LDA #$FFF0        ; Upper start at camera Y minus 16 with X base minus 128.
07:FDAB  16  16   LDY #$FF80
07:FDAE  16  16   BRA $07:FDB6
```

### 07:FDB0

Lower start.

```asm
; Source    M   X   Instruction       Interpretation
07:FDB0  16  16   LDA #$00E0        ; Camera Y plus 224 with X base plus 128.
07:FDB3  16  16   LDY #$0080
```

### 07:FDB6

Camera offsets and second draw.

```asm
; Source    M   X   Instruction       Interpretation
07:FDB6  16  16   CLC
07:FDB7  16  16   ADC $1E60
07:FDBA  16  16   STA $0008,X       ; Replace the integer word only. The two existing fractional bytes are preserved.
07:FDBD  16  16   JSL $04BE35       ; Draw the horizontal jitter. The generator preserves Y and the 16-bit widths.
07:FDC1  16  16   AND #$00FF
07:FDC4  16  16   STA $0000
07:FDC7  16  16   TYA
07:FDC8  16  16   CLC
07:FDC9  16  16   ADC $1E5D
07:FDCC  16  16   CLC
07:FDCD  16  16   ADC $0000         ; Add 0..255 modulo 65536. This final ADC supplies N, Z, C and V on success.
07:FDD0  16  16   STA $0005,X
07:FDD3  16  16   SEP #$30          ; Narrow A and indexes. X becomes the slot address low byte on success, Y=$80 for either signed base.
07:FDD5   8   8   RTS
```

### 02:F263

First ordinary dispatch of the admitted effect.

```asm
; Source    M   X   Instruction       Interpretation
02:F263   8   8   LDA $01
02:F265   8   8   BNE $02:F2A7
02:F267   8   8   INC $01
02:F269   8   8   LDA $0B
02:F26B   8   8   STZ $0B           ; Consume +$0B. The original selector is no longer present after setup.
02:F26D   8   8   ASL A
02:F26E   8   8   ASL A
02:F26F   8   8   TAY
02:F270   8   8   LDA $D8DE,Y       ; $26..$2A select five rows from $06:D976. All five lookup IDs are $CB.
02:F273   8   8   CMP #$FF
02:F275   8   8   BEQ $02:F296
02:F277   8   8   TAX
02:F278   8   8   LDA #$02
02:F27A   8   8   STA $7F82FE
02:F27E   8   8   LDA $7F8200,X
02:F282   8   8   STA $18
02:F284   8   8   LDA $11
02:F286   8   8   BIT #$0E
02:F288   8   8   BNE $02:F296
02:F28A   8   8   AND #$70
02:F28C   8   8   STA $11
02:F28E   8   8   LDA $7F8300,X
02:F292   8   8   AND #$0F
02:F294   8   8   TSB $11
02:F296   8   8   LDA $D8E1,Y       ; Priorities 4, 8, 0, 4 and 8.
02:F299   8   8   STA $12
02:F29B   8   8   LDA $D8DF,Y       ; All five rows use assembly $A8.
02:F29E   8   8   STA $16
02:F2A0   8   8   LDA $D8E0,Y
02:F2A3   8   8   JML $04B967       ; Set sequences two through six, without moving on this initial dispatch.
```

### 02:F2A7

Later ordinary dispatches.

```asm
; Source    M   X   Instruction       Interpretation
02:F2A7   8   8   LDX $02
02:F2A9   8   8   JMP ($F2AC,X)     ; The seeded secondary byte selects $02:F414.
```

### 02:F414

Margin test.

```asm
; Source    M   X   Instruction       Interpretation
02:F414   8   8   JSL $02D58A       ; Test the current integer position against an expanded camera before advancing.
02:F418   8   8   BCC $02:F41E
02:F41A   8   8   JML $02D928       ; Offscreen release clears the three header words without advancing position.
```

### 02:F41E

Surviving effect.

```asm
; Source    M   X   Instruction       Interpretation
02:F41E   8   8   JSL $04B94A
02:F422   8   8   JSL $02D78E       ; Apply the signed words once, then submit through $02:D636. A move across the margin is observed at the next visit.
02:F426   8   8   JML $02D636
```

### 02:D58A

Camera-relative margins.

```asm
; Source    M   X   Instruction       Interpretation
02:D58A   8   8   REP #$20
02:D58C  16   8   SEC
02:D58D  16   8   LDA $05
02:D58F  16   8   SBC $1E5D
02:D592  16   8   CLC
02:D593  16   8   ADC #$0040
02:D596  16   8   CMP #$0180        ; Accept (X minus left plus 64) modulo 65536 below 384.
02:D599  16   8   BCS $02:D5A8
02:D59B  16   8   SEC
02:D59C  16   8   LDA $08
02:D59E  16   8   SBC $1E60
02:D5A1  16   8   CLC
02:D5A2  16   8   ADC #$0040
02:D5A5  16   8   CMP #$0160        ; Then accept (Y minus top plus 64) modulo 65536 below 352. Carry set on either rejection.
02:D5A8  16   8   SEP #$20
02:D5AA   8   8   RTL
```

## Sources

- `docs/parity/native-code/x3/x3-pool-f527-13.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-actor-14.md`
- `docs/parity/native-code/x3/x3-pool-f7a8-15.md`
- `XSharp/Engine/Demos/X3SmallEffectImport.cs`
- `XSharp/Engine/Entities/Effects/X3GravityParticle.cs`

## Open questions

- Regression. Sample all sixteen selector nibbles, vary clock and capacity, then follow five speed pairs and one immediate cull in the real small-pool dispatcher. With synthetic seed $0056 and clock zero, success gives the player command roll $68 and enemy variant four on the alternative branch. Exhaustion gives $5B and enemy variant seven. Neither path changes D or DBR.
- X3SmallEffectImport.IsCurrentSpray recognizes a different actor $10 branch with secondary eight, an initial $10 selector and zero vertical motion. X3GravityParticle is specific to the weapon. Neither establishes support for the five scripted selectors or their extra random draw.
- The passes measured in test_x3_bank07 use a fixed camera, ordinary $00:DB07 dispatches and no unrelated draws. Check the scripted scene with the active scheduler and actual camera motion before assigning a lifetime in displayed frames.
