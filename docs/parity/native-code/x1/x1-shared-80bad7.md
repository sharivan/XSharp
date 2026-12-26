# X1 — Second layout directory and the independent background map base

X1 USA v1.0, $80:BAD7 at headerless file offset $003AD7. Complete x1-stage-variant across the entry PHP and the background half. The first pass expands the foreground, applies its stage substitutions and leaves the collision and foreground map pointers in low RAM. The second pass reuses the same expansion code with a word selector of two and a separate background map pointer. All 13 ordinary stage rows share their foreground and background map base. Of 37 raw rows in each directory, only $0D and $24 differ. The $24 caller explicitly selects one of these exceptions.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $1F7A | 1 | Raw directory row. Temporary selectors are restored by their own callers. | `80:9624`, `80:9630`, `80:A6A6`, `80:A897`, `80:AC24`, `80:AC30`, `80:BB2A` |
| Low WRAM | $0B92 | 3 | Long collision base for the foreground. | `80:BB11`, `80:BB1F` |
| Low WRAM | $0B95 | 3 | Long foreground map pointer. Survives the second pass. | `80:BB0B`, `80:BB19` |
| Low WRAM | $0B98 | 3 | Long background map pointer used by $80:BAA0. The two layers can select different arrays of eight-byte definitions. | `80:BB5A`, `80:BB62` |
| Low WRAM | $00D7 | 2 | Loader word selecting destinations. Zero for foreground, two for background on return. | `80:BAE8`, `80:BB35`, `80:BB37` |
| Low WRAM | $0010 | 3 | Compressed layout before expansion. Replaced by the $7E:F000 staging pointer during decoding. | `80:BB3C`, `80:BB41`, `80:BB65` |
| Low WRAM | $0018 | 3 | Background scene records, $80 bytes each. | `80:BB46`, `80:BB4B` |
| Low WRAM | $0020 | 3 | Background blocks, eight bytes each. | `80:BB50`, `80:BB55` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:9628` | `D7 BA` | `80` | `80:BAD7` | `80:9627` | Temporary index + 13. |
| `80:9E01` | `D7 BA` | `80` | `80:BAD7` | `80:9E00` | Ordinary stage. |
| `80:A6AA` | `D7 BA` | `80` | `80:BAD7` | `80:A6A9` | Fixed row $23. |
| `80:A89B` | `D7 BA` | `80` | `80:BAD7` | `80:A89A` | Fixed row $24. |
| `80:AC28` | `D7 BA` | `80` | `80:BAD7` | `80:AC27` | Temporary index + 26. |
| `80:BB66` | `6A BB` | `80` | `80:BB6A` | `80:BB65` | Expand the second layer. |
| `80:BB09` | `71 8E` | `86` | `86:8E71` | `80:BB08` | Foreground map directory. Stride three. |
| `86:8E71` | `00 80 99` | encoded | `99:8000` | `80:BB08` | Foreground map for row $00. |
| `86:8E98` | `98 E3 98` | encoded | `98:E398` | `80:BB08` | Foreground map for row $0D. |
| `86:8EDD` | `30 B2 95` | encoded | `95:B230` | `80:BB08` | Foreground map for row $24. |
| `80:BB0F` | `E0 8E` | `86` | `86:8EE0` | `80:BB0E` | Collision directory. Stride three. |
| `86:8EE0` | `E1 E1 95` | encoded | `95:E1E1` | `80:BB0E` | Collision for row $00. |
| `86:8F07` | `BC DE 95` | encoded | `95:DEBC` | `80:BB0E` | Collision for row $0D. |
| `86:8F4C` | `1B F4 95` | encoded | `95:F41B` | `80:BB0E` | Collision for row $24. |
| `80:BB3A` | `4F 8F` | `86` | `86:8F4F` | `80:BB39` | Background layout directory. Stride three. |
| `86:8F4F` | `52 81 92` | encoded | `92:8152` | `80:BB39` | Background layout for row $00. |
| `86:8F76` | `38 80 92` | encoded | `92:8038` | `80:BB39` | Background layout for row $0D. |
| `86:8FBB` | `74 83 92` | encoded | `92:8374` | `80:BB39` | Background layout for row $24. |
| `80:BB44` | `BE 8F` | `86` | `86:8FBE` | `80:BB43` | Background scenes directory. Stride three. |
| `86:8FBE` | `00 80 93` | encoded | `93:8000` | `80:BB43` | Background scenes for row $00. |
| `86:8FE5` | `80 AE 92` | encoded | `92:AE80` | `80:BB43` | Background scenes for row $0D. |
| `86:902A` | `80 FE 92` | encoded | `92:FE80` | `80:BB43` | Background scenes for row $24. |
| `80:BB4E` | `2D 90` | `86` | `86:902D` | `80:BB4D` | Background blocks directory. Stride three. |
| `86:902D` | `78 CF 96` | encoded | `96:CF78` | `80:BB4D` | Background blocks for row $00. |
| `86:9054` | `18 94 96` | encoded | `96:9418` | `80:BB4D` | Background blocks for row $0D. |
| `86:9099` | `80 E2 96` | encoded | `96:E280` | `80:BB4D` | Background blocks for row $24. |
| `80:BB58` | `9C 90` | `86` | `86:909C` | `80:BB57` | Background map directory. Stride three. |
| `86:909C` | `00 80 99` | encoded | `99:8000` | `80:BB57` | Background map for row $00. |
| `86:90C3` | `00 80 98` | encoded | `98:8000` | `80:BB57` | Background map for row $0D. |
| `86:9108` | `18 E4 99` | encoded | `99:E418` | `80:BB57` | Background map for row $24. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:961E

Temporary selector in the route from the main task, D zero and DBR $86.

```asm
; Source    M   X   Instruction       Interpretation
80:961E   8   8   LDA $1F7A         ; Original stage byte.
80:9621   8   8   CLC
80:9622   8   8   ADC #$0D          ; Choose directory stage + 13.
80:9624   8   8   STA $1F7A
80:9627   8   8   JSR $BAD7         ; Load both layers for this temporary index.
80:962A   8   8   LDA $1F7A
80:962D   8   8   CLC
80:962E   8   8   ADC #$F3          ; Subtract 13 modulo 256.
80:9630   8   8   STA $1F7A         ; Restore the original stage.
```

### 80:9DFB

Ordinary stage setup.

```asm
; Source    M   X   Instruction       Interpretation
80:9DFB   8   8   LDA $1F82
80:9DFE   8   8   BEQ $80:9E00      ; Both outcomes enter the loader.
80:9E00   8   8   JSR $BAD7         ; Current stage unchanged.
80:9E03   8   8   LDX #$00
80:9E05   8   8   JSR $8B90         ; Initialize the first window after expansion.
```

### 80:A6A4

Scene path from x1-pool-f3cf-3d after the D reset at $80:A675.

```asm
; Source    M   X   Instruction       Interpretation
80:A6A4   8   8   LDA #$23          ; Fixed row $23 uses a private foreground layout.
80:A6A6   8   8   STA $1F7A
80:A6A9   8   8   JSR $BAD7         ; Background map equals foreground map on this row.
```

### 80:A883

Next fixed selector. The scene first changes direct pages.

```asm
; Source    M   X   Instruction       Interpretation
80:A883   8   8   PEA $0000
80:A886   8   8   PLD               ; Use low RAM for loader temporaries.
80:A887   8   8   LDY #$7C
80:A889   8   8   JSL $828011
80:A88D   8   8   LDY #$68
80:A88F   8   8   JSR $B301
80:A892   8   8   JSR $8100         ; Suspend the calling task before selecting the new row.
80:A895   8   8   LDA #$24          ; Final raw row $24.
80:A897   8   8   STA $1F7A
80:A89A   8   8   JSR $BAD7         ; This row requires independent map bases.
```

### 80:AC1E

Second temporary-selector path.

```asm
; Source    M   X   Instruction       Interpretation
80:AC1E   8   8   LDA $1F7A
80:AC21   8   8   CLC
80:AC22   8   8   ADC #$1A          ; Choose stage + 26.
80:AC24   8   8   STA $1F7A
80:AC27   8   8   JSR $BAD7         ; Load both passes before any caller edits to the expanded words.
80:AC2A   8   8   LDA $1F7A
80:AC2D   8   8   SEC
80:AC2E   8   8   SBC #$1A          ; Undo the addition.
80:AC30   8   8   STA $1F7A         ; Only the selector is restored.
```

### 80:BAD7

M8/X8 callers, D zero, DBR $86 and binary arithmetic. Reuse the complete foreground and expansion listing in x1-stage-variant.

```asm
; Source    M   X   Instruction       Interpretation
80:BAD7   8   8   PHP               ; Save the incoming flags including register widths.
80:BAD8   8   8   SEP #$30          ; Force byte registers. No incoming register value selects the stage.
80:BADA   8   8   JSR $BC5B         ; Clear both 1024-byte grids.
80:BADD   8   8   LDA $1F7A         ; Stage or scene directory index.
80:BAE0   8   8   ASL A
80:BAE1   8   8   CLC
80:BAE2   8   8   ADC $1F7A
80:BAE5   8   8   TAX               ; X = three times that byte, with no range check.
80:BAE6   8   8   REP #$20
80:BAE8  16   8   STZ $D7           ; Word offset zero selects the first grid and first set of expanded scene words.
```

### 80:BB08

Only the first layer writes collision and foreground map pointers. The layout, scene and block setup at $80:BAEA..$80:BB07 is already indexed in x1-stage-variant.

```asm
; Source    M   X   Instruction       Interpretation
80:BB08  16   8   LDA $8E71,X       ; Foreground map base word.
80:BB0B  16   8   STA $0B95
80:BB0E  16   8   LDA $8EE0,X       ; Collision base word.
80:BB11  16   8   STA $0B92
80:BB14  16   8   SEP #$20
80:BB16   8   8   LDA $8E73,X
80:BB19   8   8   STA $0B97         ; Commit foreground map bank.
80:BB1C   8   8   LDA $8EE2,X
80:BB1F   8   8   STA $0B94         ; Commit collision bank.
80:BB22   8   8   JSR $BB6A         ; Expand. The callee returns M16/X16.
```

### 80:BB25

Apply the foreground substitution and construct all four background pointers.

```asm
; Source    M   X   Instruction       Interpretation
80:BB25  16  16   JSR $BC72         ; No corresponding call follows the second pass.
80:BB28  16  16   SEP #$30
80:BB2A   8   8   LDA $1F7A         ; Recompute the same index after the expansion has consumed X.
80:BB2D   8   8   ASL A
80:BB2E   8   8   CLC
80:BB2F   8   8   ADC $1F7A
80:BB32   8   8   TAX               ; X = 3 × selector, still a byte.
80:BB33   8   8   REP #$20
80:BB35  16   8   INC $D7           ; Advance from offset zero to one.
80:BB37  16   8   INC $D7           ; Now select the second word in each destination table.
80:BB39  16   8   LDA $8F4F,X       ; Compressed layout, low word.
80:BB3C  16   8   STA $10
80:BB3E  16   8   LDA $8F51,X
80:BB41  16   8   STA $12           ; Bank to $12. The following byte at $13 is incidental.
80:BB43  16   8   LDA $8FBE,X       ; Scene directory, low word.
80:BB46  16   8   STA $18
80:BB48  16   8   LDA $8FC0,X
80:BB4B  16   8   STA $1A           ; Copy bank and one adjacent byte.
80:BB4D  16   8   LDA $902D,X       ; Block directory, low word.
80:BB50  16   8   STA $20
80:BB52  16   8   LDA $902F,X
80:BB55  16   8   STA $22           ; The fourth byte is outside the long pointer.
80:BB57  16   8   LDA $909C,X       ; Distinct background map directory at $86:909C + X.
80:BB5A  16   8   STA $0B98         ; Store the word without changing $0B95..$0B97.
80:BB5D  16   8   SEP #$20
80:BB5F   8   8   LDA $909E,X       ; Read only the required bank byte.
80:BB62   8   8   STA $0B9A
80:BB65   8   8   JSR $BB6A         ; Expand at $7E:EC00 and $7E:A600 via offsets $0400 and $8600 in $86:8D1C and $86:8D20 indexed by two. Returns M16/X16.
```

### 80:BB68

Restore status after expansion.

```asm
; Source    M   X   Instruction       Interpretation
80:BB68  16  16   PLP               ; Restore all original flags, including C, V, N, Z, M and X. Byte index mode truncates both indices.
```

### 80:BB69

Observed caller widths.

```asm
; Source    M   X   Instruction       Interpretation
80:BB69   8   8   RTS               ; A, X and Y are scratch. For row $24 the background count is three, B:A is $0180, X is zero and Y is $80. D and DBR survive.
```

## Sources

- `docs/parity/native-code/x1/x1-stage-variant.md`
- `docs/parity/native-code/x1/x1-shared-808b90.md`
- `docs/parity/native-code/x1/x1-service-80b58d.md`
- `docs/parity/native-code/x1/x1-service-80b5e6.md`
- `docs/parity/native-code/x1/x1-pool-f3cf-3d.md`
- `docs/parity/native-code/x3/x3-stage-variant.md`
- `MegaEDXCore/MegaEDX/MMXCore.cs`
- `XSharp.RomCompatibility/MMXCoreLoader.cs`
- `ROMExporter/MegaEDX/MMXCoreLoader.cs`
- `tools/parity/test_x1_shared_services.py`

## Open questions

- Regression case. Check both pointer sets for every raw row at entry to the expansion helper. Then run the entire loader for $24 without hooks. Expect $95:B230 at $0B95, $99:E418 at $0B98, the background layout staged at $7E:F000 and the incoming flags restored.
- MMXCore.LoadBackground updates pLayout, pScenes and pBlocks but retains pMaps from LoadLevel. Both the ROM compatibility loader and the exporter use pMaps. The retained value agrees for rows $00..$0C. Confirm whether any managed scene uses $0D or $24 and needs its separate background map before treating this as a visible discrepancy.
- The X2 pair at $86:89D5 and $86:8C00 also differs on rows $0D and $24. The X3 pair at $86:8B00 and $86:8D2B matches for all 37 raw rows. X3 uses its own selector remapping in x3-stage-variant. Pointer agreement alone does not establish which rows are reachable or how individual maps appear.
