# X3 — Fixed-color window shadows between the partial save and initial bounds

$03:B89F (headerless file offset $01B89F). Fall-through within substep zero of $03:B867. The move has consumed seven bytes from $06:B557 and restored DBR=$06. M8/X16 remain in effect here with D=$0CC8. The earlier stores disable both screen window masks immediately. This span stages the color window, layer selection and three equal fixed-color components before REP at $03:B8BF. The separate NMI copy at $7E:20FF issues the actual color register writes.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Dedicated slot $0CC8 | +$03 | 1 | Substep dispatch byte. | `03:B86A`, `03:B88D`, `03:B88F` |
| Dedicated slot $0CC8 | +$0C | 2 | Linked record pointer for the initial bounds. | `03:B8C1`, `03:B8C3`, `03:B8CE` |
| Low WRAM | $08D1 | 7 | Channel descriptor at the start of the ordinary HDMA list. | `03:B87D`, `03:B883` |
| Low WRAM | $00C1 | 2 | TM and TS staged before the two immediate mask writes. | `03:B893`, `03:B896`, `03:B899`, `03:B89C` |
| Low WRAM | $00C5 | 2 | BG window selectors. $C7 between them and the OBJ selector is not overwritten. | `03:B89F`, `03:B8A2`, `08:8109`, `08:810E` |
| Low WRAM | $00C8 | 3 | Color window, arithmetic region and enabled layers. | `03:B8A7`, `03:B8AC`, `03:B8B1`, `08:80FF`, `08:8104`, `08:8113` |
| Low WRAM | $00CB | 3 | Raw five-bit component values for this setup. | `03:B8B6`, `03:B8B9`, `03:B8BC`, `08:8118`, `08:811F`, `08:8126` |
| I/O mirror | $2132 | 1 | Red, green and blue selectors added by the ordinary interrupt service. | `08:811C`, `08:8123`, `08:812A` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `03:B86F` | `77 B8` | `03` | `03:B877` | `03:B86C` | First substep. |
| `03:B88A` | `86 8C 04` | encoded | `04:8C86` | `03:B889` | Skip the TM save. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:B557` | `033557` | `03:B883` | 7 | 1 | 1 | 7 | Exact descriptor span from the move setup. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 03:B867

Dispatch by the specialized slot.

```asm
; Source    M   X   Instruction       Interpretation
03:B867   8   8   STZ $1F36
03:B86A   8   8   LDX $03           ; An even byte offset, zero for the setup visit.
03:B86C   8   8   JMP ($B86F,X)
```

### 03:B877

Complete the first substep through the last shadow write.

```asm
; Source    M   X   Instruction       Interpretation
03:B877   8   8   REP #$30
03:B879  16  16   PHB
03:B87A  16  16   LDX #$B557
03:B87D  16  16   LDY #$08D1
03:B880  16  16   LDA #$0006
03:B883  16  16   MVN $06,$00       ; Move seven descriptor bytes to $08D1 through $08D7. Restore DBR afterward.
03:B886  16  16   PLB
03:B887  16  16   SEP #$20          ; Index widths stay at sixteen.
03:B889   8  16   JSL $048C86       ; Save eleven fields. The usual TM backup at $7F:CD4B is skipped.
03:B88D   8  16   INC $03
03:B88F   8  16   INC $03           ; Advance +3 from zero to two.
03:B891   8  16   LDA #$13
03:B893   8  16   STA $00C1         ; TM=$13, then TS zero.
03:B896   8  16   STZ $00C2
03:B899   8  16   STZ $212E         ; Disable main and sub window layer masks in I/O. The saved software masks are independent.
03:B89C   8  16   STZ $212F
03:B89F   8  16   STZ $00C5         ; Clear BG1 and BG2 window selection.
03:B8A2   8  16   STZ $00C6         ; Clear BG3 and BG4 window selection.
03:B8A5   8  16   LDA #$20
03:B8A7   8  16   STA $00C8         ; WOBJSEL=$20 enables the first non-inverted window for the color region.
03:B8AA   8  16   LDA #$10
03:B8AC   8  16   STA $00C9         ; CGWSEL=$10 selects fixed color and permits arithmetic inside the region.
03:B8AF   8  16   LDA #$13
03:B8B1   8  16   STA $00CA         ; CGADSUB=$13 enables addition for BG1, BG2 and eligible OBJ colors, with no halving.
03:B8B4   8  16   LDA #$0F
03:B8B6   8  16   STA $00CB         ; Red component 15 without a channel-select bit.
03:B8B9   8  16   STA $00CC         ; Green component 15.
03:B8BC   8  16   STA $00CD         ; Blue component 15. No return here. B:A=$FF0F, X=$B55E, Y=$08D8 and N/Z clear. C and V survive.
```

### 03:B8BF

Continue at the existing geometry seed with the caller’s word indexes.

```asm
; Source    M   X   Instruction       Interpretation
03:B8BF   8  16   REP #$30          ; Force both widths to sixteen even though this path already has X16.
03:B8C1  16  16   LDX $0C           ; Read the linked record pointer from the slot.
03:B8C3  16  16   LDA $0005,X
03:B8C6  16  16   AND #$00FF
03:B8C9  16  16   STA $3D           ; Low X becomes the left edge. The right edge is one greater.
03:B8CB  16  16   INC A
03:B8CC  16  16   STA $3F
03:B8CE  16  16   LDA $0008,X
03:B8D1  16  16   AND #$00FF
03:B8D4  16  16   STA $43           ; Low Y becomes the bottom edge. The top is one less in word arithmetic.
03:B8D6  16  16   DEC A
03:B8D7  16  16   STA $41
03:B8D9  16  16   SEP #$20
```

### 08:80FF

Ordinary interrupt path after boot, D zero and DBR=$06.

Executed from `7E:20FF` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:80FF  7E:20FF   8  16   LDA $C9
08:8101  7E:2101   8  16   STA $2130         ; Program $2130 and $2131 before publishing the window selectors.
08:8104  7E:2104   8  16   LDA $CA
08:8106  7E:2106   8  16   STA $2131
08:8109  7E:2109   8  16   LDA $C5
08:810B  7E:210B   8  16   STA $2123
08:810E  7E:210E   8  16   LDA $C6
08:8110  7E:2110   8  16   STA $2124
08:8113  7E:2113   8  16   LDA $C8
08:8115  7E:2115   8  16   STA $2125         ; WOBJSEL consumes $C8.
08:8118  7E:2118   8  16   LDA $CB
08:811A  7E:211A   8  16   ORA #$20
08:811C  7E:211C   8  16   STA $2132         ; First write $2F for the setup values.
08:811F  7E:211F   8  16   LDA $CC
08:8121  7E:2121   8  16   ORA #$40
08:8123  7E:2123   8  16   STA $2132         ; Second write $4F.
08:8126  7E:2126   8  16   LDA $CD
08:8128  7E:2128   8  16   ORA #$80
08:812A  7E:212A   8  16   STA $2132         ; Third write $8F. Each selects exactly one component in this case.
```

## Sources

- `docs/parity/native-code/x3/x3-shared-048cd4.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-shared-0095dc.md`
- `docs/parity/native-code/x3/x3-service-7e2043.md`
- `XSharp/Engine/Entities/PlayerGigaCrush.cs`
- `XSharp/Engine/SnesColorComposition.cs`
- `XSharpShared/Graphics/Snes/SnesWindowColorFrame.cs`

## Open questions

- Regression. Begin at substep zero with distinct nonzero shadows, a sentinel for the skipped mask and the real boot copy. Stop at the REP and check register widths, descriptor, partial save and two immediate stores. Then run the relocated publisher through $7E:212A and verify the register order, including the three distinct channel selects.
- SnesWindowColorFrame.TestWindow and Region support this selection and Apply excludes low OBJ colors. RenderGigaColorWorld reads Player.GigaWindow, whose declared controller is X2GigaWindowControl. That connection alone does not demonstrate a managed X3 publisher for this slot.
- This verifies the shadow values and two CPU-side write sequences. Actual scanline edges, eligibility of individual sprites and interrupt timing require a rendered trace.
