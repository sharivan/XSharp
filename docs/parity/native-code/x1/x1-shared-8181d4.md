# X1 — Player initialization, checkpoint reselection and initial request fields

X1 USA v1.0, $81:81D4 at headerless file offset $0081D4. Player phase zero selects an action and then loads the stage-specific flags. It resolves the checkpoint a second time after the preload in x1-shared-809a07, synchronizes both previous coordinates and seeds the camera thresholds. $81:8220 (file $008220) installs the image table. $81:8239 (file $008239) marks the player airborne and advances the random word. Both are continuations of the same initialization.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| D = $0BA8 | +$01 | 2 | Primary phase and action. | `81:8160`, `81:81C5`, `81:81C9`, `81:81D2` |
| D = $0BA8 | +$04 | 6 | Two 16.8 positions with fraction first. | `81:81BB`, `81:81BD`, `81:81F0`, `81:81F6`, `81:81FA` |
| D = $0BA8 | +$11 | 1 | Stage-based sprite flags before facing publication. | `81:81DC` |
| D = $0BA8 | +$20 | 2 | Collision pointer. | `81:8201` |
| D = $0BA8 | +$22 | 4 | Previous integer position. | `81:81F8`, `81:81FC` |
| D = $0BA8 | +$2F | 1 | Airborne marker. | `81:823B` |
| D = $0BA8 | +$31 | 2 | Relative image table base. | `81:8223` |
| D = $0BA8 | +$5A | 2 | Charge counters. | `81:81DE`, `81:81E0` |
| D = $0BA8 | +$5F | 2 | Fall clamp threshold. | `81:8206` |
| D = $0BA8 | +$64 | 1 | Checkpoint-dependent byte. | `81:81B5`, `81:81F0` |
| D = $0BA8 | +$66 | 2 | Sample sentinel followed by shot limit. | `81:81E4`, `81:8237` |
| D = $0BA8 | +$69 | 1 | Requested orientation. | `81:81A8`, `81:81AF` |
| D = $0BA8 | +$79 | 2 | Support contribution. | `81:81F4` |
| D = $0BA8 | +$88 | 3 | Local protection fields. | `81:822B`, `81:822D`, `81:822F` |
| Low WRAM | $0BA6 | 2 | Random state. | `81:823D` |
| Low WRAM | $1E70 | 8 | Four camera thresholds. | `81:820B`, `81:8211`, `81:8217`, `81:821D` |
| Low WRAM | $1F7A | 1 | Stage. | `81:81D4`, `81:81E8` |
| Low WRAM | $1F7F | 1 | Route byte. | `81:81AA`, `81:81CB` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `81:819A` | `9E 81` | `81` | `81:819E` | `81:8162` | First player dispatch. |
| `81:81FF` | `52 A5` | `86` | `86:A552` | `81:81FE` | Player collision record. |
| `81:8221` | `97 A5` | `85` | `85:A597` | `81:8220` | Image directory for x1-service-848fca. |
| `81:81F1` | `89 E6 80` | encoded | `80:E689` | `81:81F0` | Resolve the checkpoint again. Copy record byte 28 and integer X/Y from offsets three and five. Status restored to M16/X8. |
| `81:823E` | `86 90 84` | encoded | `84:9086` | `81:823D` | Advance $0BA6 once, preserving processor widths. |
| `81:8252` | `07 8F 84` | encoded | `84:8F07` | `81:8251` | Pose selector $47. |
| `81:8256` | `7E 9D` | `81` | `81:9D7E` | `81:8255` | Tail-call armor setup as in x1-service-819588. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `86:BAC2` | `033AC2` | `81:81D9` | 13 | 1 | 1 | 13 | Per-stage sprite priority bits for the ordinary stage range. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 81:8160

Player D=$0BA8, DBR $86, byte widths and binary arithmetic after the input helpers.

```asm
; Source    M   X   Instruction       Interpretation
81:8160   8   8   LDX $01
81:8162   8   8   JSR ($819A,X)     ; Primary phase zero.
```

### 81:819E

Preparatory fields from x1-shared-819fd7 and x1-player-states.

```asm
; Source    M   X   Instruction       Interpretation
81:819E   8   8   LDA #$FF
81:81A0   8   8   STA $10           ; Resource ID $FF.
81:81A2   8   8   STZ $18
81:81A4   8   8   STZ $73
81:81A6   8   8   LDA #$40
81:81A8   8   8   STA $69           ; Default to requested right facing.
81:81AA   8   8   LDA $1F7F
81:81AD   8   8   BEQ $81:81B1
81:81AF   8   8   STZ $69           ; Any special route selects left.
81:81B1   8   8   LDA #$FF
81:81B3   8   8   STA $10
81:81B5   8   8   STZ $64           ; Clear the local selector before reloading it from the checkpoint.
81:81B7   8   8   LDA #$04
81:81B9   8   8   STA $78           ; Repeat delay four.
81:81BB   8   8   STZ $04
81:81BD   8   8   STZ $07           ; Both position fractions start at zero.
81:81BF   8   8   LDA #$22
81:81C1   8   8   STA $6F           ; Ordinary pose base adjustment.
81:81C3   8   8   LDA #$02
81:81C5   8   8   STA $01           ; Mark active before the remainder of initialization.
81:81C7   8   8   LDA #$22
81:81C9   8   8   STA $02           ; Action $22.
81:81CB   8   8   LDA $1F7F
81:81CE   8   8   BEQ $81:81D4
81:81D0   8   8   LDA #$44
81:81D2   8   8   STA $02           ; Special route uses $44.
```

### 81:81D4

Fresh per-stage values.

```asm
; Source    M   X   Instruction       Interpretation
81:81D4   8   8   LDX $1F7A
81:81D7   8   8   LDA #$02
81:81D9   8   8   ORA $BAC2,X       ; OR one byte in DBR $86 with two.
81:81DC   8   8   STA $11           ; Stage one uses $32. Other stages zero through twelve use $22. The facing bit is still absent.
81:81DE   8   8   STZ $5B           ; Clear charge counters.
81:81E0   8   8   STZ $5A
81:81E2   8   8   LDA #$FF
81:81E4   8   8   STA $66           ; Seed previous sample $FF, later overwritten by the wrapper.
81:81E6   8   8   STZ $82
81:81E8   8   8   LDA $1F7A
81:81EB   8   8   ASL A
81:81EC   8   8   ASL A
81:81ED   8   8   TAX               ; Stage times four. The helper subsequently computes its own index.
81:81EE   8   8   REP #$20
81:81F0  16   8   JSL $80E689       ; Resolve the checkpoint again. Copy record byte 28 and integer X/Y from offsets three and five. Status restored to M16/X8.
81:81F4  16   8   STZ $79           ; Clear signed support velocity.
81:81F6  16   8   LDA $05
81:81F8  16   8   STA $22           ; Previous X equals freshly loaded X.
81:81FA  16   8   LDA $08
81:81FC  16   8   STA $24           ; Previous Y equals freshly loaded Y.
81:81FE  16   8   LDA #$A552
81:8201  16   8   STA $20           ; Collision record pointer under DBR $86.
81:8203  16   8   LDA #$FA80
81:8206  16   8   STA $5F           ; Signed upward-positive velocity threshold -1408, before gravity.
81:8208  16   8   LDA #$0060
81:820B  16   8   STA $1E70         ; Set first camera threshold to 96.
81:820E  16   8   LDA #$0080
81:8211  16   8   STA $1E72
81:8214  16   8   LDA #$0080
81:8217  16   8   STA $1E74
81:821A  16   8   LDA #$0080
81:821D  16   8   STA $1E76         ; Other three thresholds are 128.
```

### 81:8220

After the fourth threshold.

```asm
; Source    M   X   Instruction       Interpretation
81:8220  16   8   LDA #$A597
81:8223  16   8   STA $31           ; Install relative image directory in bank $85. The request service switches data banks explicitly.
81:8225  16   8   SEP #$20
81:8227   8   8   INC $0E           ; Increment status in place.
81:8229   8   8   STZ $30           ; Clear +$30 only after returning to byte mode. Keep both pointer bytes.
81:822B   8   8   STZ $89
81:822D   8   8   STZ $88
81:822F   8   8   STZ $8A           ; Clear local flags, including the combined protection byte.
81:8231   8   8   STZ $7F
81:8233   8   8   STZ $80
81:8235   8   8   LDA #$03
81:8237   8   8   STA $67           ; Initial shot limit three.
```

### 81:8239

First random draw and boundary.

```asm
; Source    M   X   Instruction       Interpretation
81:8239   8   8   LDA #$08
81:823B   8   8   STA $2F           ; Airborne marker eight.
81:823D   8   8   JSL $849086       ; Advance $0BA6 once, preserving processor widths.
81:8241   8   8   TAX               ; Index is the byte returned by the generator.
81:8242   8   8   LDA $008000,X     ; Probe stops here. The following reads depend on cartridge mapping.
81:8246   8   8   CMP $408000,X
81:824A   8   8   BEQ $81:824F
81:824C   8   8   STZ $1F99         ; The equipment byte can be affected by the hardware-dependent interval.
81:824F   8   8   LDA #$47
81:8251   8   8   JSL $848F07       ; Pose selector $47.
81:8255   8   8   JMP $9D7E         ; Tail-call armor setup as in x1-service-819588.
```

## Sources

- `docs/parity/native-code/x1/x1-player-states.md`
- `docs/parity/native-code/x1/x1-checkpoint-loader.md`
- `docs/parity/native-code/x1/x1-shared-809a07.md`
- `docs/parity/native-code/x1/x1-camera-scroll.md`
- `docs/parity/native-code/x1/x1-service-848fca.md`
- `docs/parity/native-code/x1/x1-shared-819fd7.md`
- `docs/parity/native-code/x1/x1-service-819588.md`
- `docs/parity/native-code/x1/x1-buster-charge.md`
- `XSharp/Engine/Demos/BizHawkStart.cs`
- `XSharp/Engine/Demos/BizHawkImport.cs`
- `XSharp/Engine/Demos/X1StageOpening.cs`
- `tools/parity/test_x1_bank81_successors.py`

## Open questions

- Regression case. Start at $81:812E with non-player D and word widths, then inspect all 44 checkpoint choices at the boundary before the cartridge reads. Include special stage zero point three. Verify position fractions, previous positions, status fields, camera limits and the advance from random state $1234 to $366A with X=$6A.
- BizHawkStart.PlayerInitialized recognizes phase two and its constructor reads both fractional positions. Phase two alone is insufficient to identify a completed action update. Even normal action $22 enters with +$69 right and +$11 still lacking its facing bit. ApplyBizHawkPlayer reads +$11. Check the import boundary before treating an early setup capture as a fully published player.
- A probe reaching the boundary is evidence for the state up to that point. It does not measure the cartridge-mapping result, subsequent armor effects, active display timing or the ability to capture a live snapshot in this interval. The X2 and X3 player page used by BizHawkStart is $09D8.
