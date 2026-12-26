# X3 — Hell Crusher breaches the Tunnel Rhino wall from a descending impact counter

$3C:A73B (headerless file offset $1E273B). Stage 07 event 101 at $3C:EB77 requests enemy $30. The actor note covers the gate and child allocation. With set 9 ready, D on the body, DBR=$06 and both widths eight, all six calls from +$02=4 edit a foreground cell, even after small-effect saturation. The origin is sampled anew from $1E5D/$1E60. After the last edit the body selects +$02=6, with a horizontal velocity of -576 subpixels.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Body | +$35 | 1 | Index 5 down to 0 inclusive. Cleared on transition into movement. | `3C:A09D`, `3C:A0CB`, `3C:A0D0`, `3C:A0E8` |
| Body | +$39 | 1 | Countdown reloaded only for another impact. | `3C:A0A7`, `3C:A0D6` |
| Body | +$1A | 4 | Signed 8.8 horizontal and vertical velocities. | `3C:A0EF`, `3C:A0F1` |
| Low WRAM | $1E5D | 2 | Current horizontal camera origin in integer pixels. | `3C:A740`, `3C:A6BA` |
| Low WRAM | $1E60 | 2 | Current vertical camera origin in integer pixels. | `3C:A74A`, `3C:A6C8` |
| Low WRAM | $002C | 4 | Absolute X,Y pair shared with the background patch caller. | `3C:A747`, `3C:A751` |
| Low WRAM | $0020 | 2 | Stage patch script in DBR $05. | `02:C436` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `3C:A01E` | `B4 A0` | `3C` | `3C:A0B4` | `3C:A016` | Six timed impacts. |
| `3C:A020` | `00 A1` | `3C` | `3C:A100` | `3C:A016` | Move into view and advance the tread strip. |
| `3C:A0CE` | `3B A7` | `3C` | `3C:A73B` | `3C:A0CD` | Select one wall edit. |
| `3C:A0F8` | `67 B9 04` | encoded | `04:B967` | `3C:A0F7` | Entry script. |
| `3C:A0FC` | `36 D6 02` | encoded | `02:D636` | `3C:A0FB` | Update visibility. |
| `3C:A75F` | `11 C4 02` | encoded | `02:C411` | `3C:A75E` | Stage patcher. |
| `05:E7A3` | `0A ED` | `05` | `05:ED0A` | `02:C433` | Selector 6. Single-cell $01/$82 command reads $05:ED85 for map $002D. |
| `05:E7A5` | `13 ED` | `05` | `05:ED13` | `02:C433` | Selector 7. Single-cell $01/$82 command reads $05:ED87 for map $0196. |
| `05:E7AF` | `40 ED` | `05` | `05:ED40` | `02:C433` | Selector 12. Single-cell $01/$82 command reads $05:EDA9 for map $0195. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:C4AA` | `0344AA` | `3C:A74E` | 6 | 2 | 2 | 12 | Six Y offsets, used in descending index order. |
| `06:C4B6` | `0344B6` | `3C:A75B` | 6 | 1 | 1 | 6 | Selector bytes. The visit order is 6, 6, 12, 6, 7, 6. |
| `06:C4DC` | `0344DC` | `3C:A6CC` | 16 | 2 | 2 | 32 | Union of blast Y reads from three overlapping groups. Includes the first X word. |
| `06:C4FA` | `0344FA` | `3C:A6C2` | 16 | 2 | 2 | 32 | Union of blast X reads, including the adjacent chip bytes as one word. |
| `05:E747` | `02E747` | `02:C42F` | 1 | 2 | 2 | 2 | Operand `05:E739`, first byte index 14. Stage 07 directory displacement. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 3C:A014

Setup dispatch.

```asm
; Source    M   X   Instruction       Interpretation
3C:A014   8   8   LDX $02           ; The two remaining body setup selectors are byte offsets 4 and 6.
3C:A016   8   8   JSR ($A01A,X)
```

### 3C:A097

Initial body fields.

```asm
; Source    M   X   Instruction       Interpretation
3C:A097   8   8   LDA #$04
3C:A099   8   8   STA $02
3C:A09B   8   8   LDA #$05
3C:A09D   8   8   STA $35           ; Start with index five.
3C:A09F   8   8   LDA #$08
3C:A0A1   8   8   STA $12
3C:A0A3   8   8   STZ $37
3C:A0A5   8   8   LDA #$0A
3C:A0A7   8   8   STA $39           ; Ten eligible body visits per patch.
```

### 3C:A0CB

After the separately reviewed six blast and seven debris requests.

```asm
; Source    M   X   Instruction       Interpretation
3C:A0CB   8   8   LDA $35
3C:A0CD   8   8   JSR $A73B         ; A low is the zero-based impact index, independent of allocation results.
3C:A0D0   8   8   DEC $35           ; DEC sets N on the zero to $FF transition.
3C:A0D2   8   8   BMI $3C:A0D9
3C:A0D4   8   8   LDA #$0A
3C:A0D6   8   8   STA $39           ; Only a nonfinal impact reloads ten.
3C:A0D8   8   8   RTS
```

### 3C:A0D9

Start entry on underflow.

```asm
; Source    M   X   Instruction       Interpretation
3C:A0D9   8   8   LDA $11
3C:A0DB   8   8   STA $38           ; Retain body attributes for launch and defeat.
3C:A0DD   8   8   LDA $28
3C:A0DF   8   8   STA $1F57         ; Publish the current +$28 value before movement.
3C:A0E2   8   8   LDA #$06
3C:A0E4   8   8   STA $02           ; Select the next setup function before enabling active dispatch.
3C:A0E6   8   8   STZ $01
3C:A0E8   8   8   STZ $35
3C:A0EA   8   8   REP #$20
3C:A0EC  16   8   LDA #$FDC0        ; Signed $FDC0 is -2.25 pixels per movement.
3C:A0EF  16   8   STA $1A
3C:A0F1  16   8   STZ $1C
3C:A0F3  16   8   SEP #$20
3C:A0F5   8   8   LDA #$04
3C:A0F7   8   8   JSL $04B967       ; Install script 4.
3C:A0FB   8   8   JSL $02D636
3C:A0FF   8   8   RTS
```

### 3C:A6BA

One of the six blast origins.

```asm
; Source    M   X   Instruction       Interpretation
3C:A6BA  16   8   LDA $1E5D
3C:A6BD  16   8   CLC
3C:A6BE  16   8   ADC #$00F8
3C:A6C1  16   8   SEC
3C:A6C2  16   8   SBC $C4FA,X       ; Low RNG bits 1 give first index $14+$0A=$1E. At $06:C518 the subtraction reads $0F0E, overlapping the chip selector bytes.
3C:A6C5  16   8   STA $0000
3C:A6C8  16   8   LDA $1E60
3C:A6CB  16   8   CLC
3C:A6CC  16   8   ADC $C4DC,X       ; For that same index $06:C4FA contributes zero from the first X offset.
3C:A6CF  16   8   STA $0002
```

### 3C:A73B

Wall patch arguments.

```asm
; Source    M   X   Instruction       Interpretation
3C:A73B   8   8   PHA               ; Save just the selector byte, keeping the stack balanced even though M changes.
3C:A73C   8   8   ASL A             ; Y takes twice the selector to index words.
3C:A73D   8   8   TAY
3C:A73E   8   8   REP #$20
3C:A740  16   8   LDA $1E5D
3C:A743  16   8   CLC
3C:A744  16   8   ADC #$00F8
3C:A747  16   8   STA $002C         ; Absolute low WRAM argument.
3C:A74A  16   8   LDA $1E60
3C:A74D  16   8   CLC
3C:A74E  16   8   ADC $C4AA,Y       ; Descending index order gives offsets 136,152,120,168,104,184.
3C:A751  16   8   STA $002E
3C:A754  16   8   AND #$00FF        ; Clear B after writing the complete Y coordinate. PLA then restores A low.
3C:A757  16   8   SEP #$20
3C:A759   8   8   PLA
3C:A75A   8   8   TAY
3C:A75B   8   8   LDA $C4B6,Y       ; Y now indexes the six selector bytes directly.
3C:A75E   8   8   JSL $02C411       ; The patcher saves P, DBR and D. Its work registers are scratch. It restores N/Z from this positive load and C/V from the Y sum.
3C:A762   8   8   RTS
```

### 02:C41A

Stage directory for the caller at $3C:A75E.

```asm
; Source    M   X   Instruction       Interpretation
02:C41A   8   8   PHD
02:C41B   8   8   PHB
02:C41C   8   8   LDA #$05
02:C41E   8   8   PHA
02:C41F   8   8   PLB               ; Short table operands now read bank $05.
02:C420   8   8   PEA $0000
02:C423   8   8   PLD               ; Use D zero for patch scratch while retaining the original argument words.
02:C424   8   8   REP #$31
02:C426  16  16   LDA $1FAE
02:C429  16  16   AND #$00FF
02:C42C  16  16   ASL A
02:C42D  16  16   TAX
02:C42E  16  16   TYA
02:C42F  16  16   ADC $E739,X       ; Y is twice the selector. Stage 7 contributes $005E at $05:E747.
02:C432  16  16   TAX
02:C433  16  16   LDA $E739,X       ; Read the absolute script pointer in bank $05.
02:C436  16  16   STA $20
```

### 02:C4BE

Final map write.

```asm
; Source    M   X   Instruction       Interpretation
02:C4BE  16  16   CLC
02:C4BF  16  16   ADC $28           ; Add zero for foreground. The tread path adds $7E00 for background.
02:C4C1  16  16   TAX
02:C4C2  16  16   LDA ($24)         ; Source is script base plus the relative word in this command.
02:C4C4  16  16   STA $7E2800,X     ; Write one word per map cell.
```

## Sources

- `docs/parity/native-code/x3/x3-pool-f527-20.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-actor-hell-crusher.md`
- `docs/parity/native-code/x3/x3-actor-36.md`
- `docs/enemies/native/review/X3-HellCrusher.md`
- `XSharp.Enemies.X3/Enemies/Functional/HellCrusher.cs`
- `XSharp.Enemies.X3/Enemies/Functional/HellCrusherDrill.cs`

## Open questions

- Regression. test_x3_hell_crusher.py expands both stage layers. It supplies set 9 metadata and releases the task after verifying the wait. At origin (4096,1280), foreground scene 27 receives $002D,$002D,$0195,$002D,$0196,$002D at $7E:5F1E,$5F3E,$5EFE,$5F5E,$5EDE,$5F7E on visits 10 through 60, every ten. With effect dispatch deliberately suspended the draw counts are 22,22,22,1,1,1. The six edits still execute.
- XSharp. HellCrusher.Impact reproduces the six offsets and cell IDs for this origin. It uses the placement-derived room anchor. The native calculation follows the current logical origin. Capture vertical follow across the actual door before inferring a visible difference. HellCrusherDebris.Burst includes the $0F0E overlap. It exits on the first failed chip, while this caller still attempts seven. Seed 1 gives first request (490,1280), without establishing whether the offscreen effect is drawn.
- No stage-object scan, player motion, camera update, VRAM commit or rendering is inferred from these controlled enemy sweeps. The actor note places this ordinary enemy at $00:D9D5 after the projectile and stage-object sweeps.
