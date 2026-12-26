# X3 — Intro fixed scene assembly switch and first pending image

$03:BB75 (headerless file offset $01BB75). The projectile overlap response sets a 120-visit wait, replaces the assembly and transfer table through the near call, then selects animation $1C before attempting effect allocation. D=$0CC8 throughout, DBR=$06 except for the internal animation bank. The setter itself leaves both cache keys alone. This entry specializes the fixed-slot intro branch from $03:AA94.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Scene $0CC8 | +$02 | 1 | Action. | `03:AA94`, `03:AA96` |
| Scene $0CC8 | +$0F | 1 | Marker installed by the selector. | `04:B9A4` |
| Scene $0CC8 | +$13 | 1 | Duration, independent of scene wait. | `04:B99E` |
| Scene $0CC8 | +$14 | 2 | Selected animation cursor. | `04:B980`, `04:B998` |
| Scene $0CC8 | +$16 | 1 | New assembly. | `03:BB79`, `04:B96E` |
| Scene $0CC8 | +$17 | 1 | Image with bit seven pending. | `04:B9A9`, `04:B9AD` |
| Scene $0CC8 | +$31 | 2 | Transfer table low and high byte. | `03:BB7D`, `03:BB81`, `04:BCCF` |
| Scene $0CC8 | +$3C | 1 | 120-visit delay set before either selector operation. | `03:AA9A` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `03:AA9D` | `75 BB` | `03` | `03:BB75` | `03:AA9C` | Assembly setup. |
| `03:AAA2` | `67 B9 04` | encoded | `04:B967` | `03:AAA1` | Animation selection. |
| `03:AAAA` | `59 D8 02` | encoded | `02:D859` | `03:AAA9` | Effect allocation. |
| `3F:8099` | `9E D0 3F` | encoded | `3F:D09E` | `04:B97C` | Assembly $33 animation base. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 03:AA94

Successful overlap response with M8/X8.

```asm
; Source    M   X   Instruction       Interpretation
03:AA94   8   8   INC $02
03:AA96   8   8   INC $02           ; Action two advances to four.
03:AA98   8   8   LDA #$78
03:AA9A   8   8   STA $3C
03:AA9C   8   8   JSR $BB75         ; Set assembly and pointer before loading the selector.
03:AA9F   8   8   LDA #$1C
03:AAA1   8   8   JSL $04B967       ; Read index $1C in the newly selected family.
03:AAA5   8   8   INC $3D
03:AAA7   8   8   INC $3E
03:AAA9   8   8   JSL $02D859       ; The separate effect allocation can still fail after these field updates.
```

### 03:BB75

Install three bytes.

```asm
; Source    M   X   Instruction       Interpretation
03:BB75   8   8   SEP #$30          ; Force M8/X8. Any high index bytes are lost.
03:BB77   8   8   LDA #$33
03:BB79   8   8   STA $16           ; Assembly $33 resolves through $3F:8099.
03:BB7B   8   8   LDA #$34
03:BB7D   8   8   STA $31
03:BB7F   8   8   LDA #$D3
03:BB81   8   8   STA $32           ; Complete the short pointer $D334. The later image producer supplies bank $05.
03:BB83   8   8   RTS               ; Return low A=$D3, N set, Z clear. C/V, B, low indexes, D and DBR preserved.
```

### 04:B967

Existing animation selector on this route.

```asm
; Source    M   X   Instruction       Interpretation
04:B967   8   8   PHP
04:B968   8   8   PHB
04:B969   8   8   REP #$30
04:B96B  16  16   STA $000E
04:B96E  16  16   LDA $16
04:B970  16  16   AND #$00FF
04:B973  16  16   STA $000C
04:B976  16  16   ASL A
04:B977  16  16   CLC
04:B978  16  16   ADC $000C
04:B97B  16  16   TAX               ; Use index three times the assembly, here $99.
04:B97C  16  16   LDA $3F8000,X
04:B980  16  16   STA $14           ; Table base low word $D09E.
04:B982  16  16   SEP #$20
04:B984   8  16   LDA $3F8002,X
04:B988   8  16   PHA
04:B989   8  16   PLB               ; DBR now $3F.
04:B98A   8  16   REP #$20
04:B98C  16  16   LDA $000E
04:B98F  16  16   AND #$00FF
04:B992  16  16   ASL A
04:B993  16  16   TAY               ; Twice the selector gives $38.
04:B994  16  16   LDA ($14),Y
04:B996  16  16   ADC $14           ; Relative $0128 plus $D09E yields $D1C6. ASL on the masked selector cleared carry.
04:B998  16  16   STA $14
04:B99A  16  16   SEP #$30
04:B99C   8   8   LDA ($14)
04:B99E   8   8   STA $13           ; Duration three.
04:B9A0   8   8   LDY #$01
04:B9A2   8   8   LDA ($14),Y
04:B9A4   8   8   STA $0F           ; Marker zero.
04:B9A6   8   8   INY
04:B9A7   8   8   LDA ($14),Y
04:B9A9   8   8   STA $17
04:B9AB   8   8   LDA #$80
04:B9AD   8   8   TSB $17           ; Image five becomes $85 pending.
04:B9AF   8   8   PLB
04:B9B0   8   8   PLP               ; Restore caller status after DBR.
```

### 04:B9B1

Long return.

```asm
; Source    M   X   Instruction       Interpretation
04:B9B1   8   8   RTL               ; Both widths restored to eight for this route.
```

### 04:BCCC

Subsequent image lookup when refresh admits this pending image.

```asm
; Source    M   X   Instruction       Interpretation
04:BCCC  16  16   ASL A
04:BCCD  16  16   TAY               ; With masked image five, Y is ten.
04:BCCE  16  16   CLC
04:BCCF  16  16   LDA ($31),Y       ; Read a relative word through the newly installed pointer in DBR=$05.
04:BCD1  16  16   ADC $31
04:BCD3  16  16   TAX               ; X=$D3B8. The later command count depends on the transfer record.
```

## Sources

- `docs/parity/native-code/x3/x3-pool-f8d8-1c.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-service-04bca2.md`
- `docs/parity/native-code/x3/x3-shared-03bb11.md`
- `XSharp/Engine/Entities/Logical/X3IntroPulse.cs`
- `XSharp.Enemies.X3/Enemies/Functional/Hangerter.cs`

## Open questions

- Regression. Start with unrelated cache bytes, verify the setter in both width modes, then execute $03:AA94 through the selection and stop at allocation. Check action four, wait 120, pointer, duration, marker and pending image.
- X3IntroSignal and X3IntroPulse coordinate a separate camera threshold and stage color effect. Hangerter tracks its own linked actor and cargo. Neither entry demonstrates this fixed-slot overlap transition. Verify actual scene updates and whether the image refresh keys trigger a transfer before the next timer decrement.
