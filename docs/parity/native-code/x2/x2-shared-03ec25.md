# X2 — Type $10 offset $16 follows a record through a stored low-memory pointer

Entry `$03:EC25` at file offset `$01EC25` in the unheadered image. For the four armor effects created at $00:ABD6 the initial type $10 pass at $03:EAC3 uses parameters $2E through $31. Its next pass dispatches offset $16 via a bank-$03 word table to $EC25. D is the effect record, DBR=$06, M8/X8. A zero +$03 copies integer coordinates from the low-memory pointer at +$0C and advances once before a draw attempt. A nonzero byte removes the record immediately. The live animation flags can already be negative when this handler follows the pointer. The separate offset-zero handler would retire on that sign.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Effect D | +$0B | 1 | Descriptor ordinal consumed by the initialization pass. | `03:EAC9`, `03:EACB` |
| Effect D | +$02 | 2 | Byte selector then release byte. | `03:EB03`, `03:EC25` |
| Effect D | +$0C | 2 | Parent base. $0D18 for the scene armor records. | `03:EC2B` |
| Effect D | +$05 | 2 | Integer X copied without a fraction. | `03:EC2D`, `03:EC30` |
| Effect D | +$08 | 2 | Integer Y copied without a fraction. | `03:EC32`, `03:EC35` |
| Effect D | +$12 | 1 | Draw group selected by the fourth descriptor byte. | `03:EAF2`, `03:EAF5` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `03:EB1E` | `25 EC` | `03` | `03:EC25` | `03:EB05` | Byte offset $16, parent-following effect. |
| `03:EB08` | `28 EB` | `03` | `03:EB28` | `03:EB05` | Offset zero tests the prior marker before advancement. |
| `03:EB00` | `90 C6 08` | encoded | `08:C690` | `03:EAFF` | Start the selected animation on the first visit. |
| `03:EC3A` | `73 C6 08` | encoded | `08:C673` | `03:EC39` | Advance once without testing the previous sign. |
| `03:EC3E` | `59 D8 00` | encoded | `00:D859` | `03:EC3D` | Use the tighter draw window and return long. |
| `03:EC42` | `5C DB 00` | encoded | `00:DB5C` | `03:EC41` | Clear through the common helper, skipping both the parent read and advancement. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:E8A7` | `0368A7` | `03:EAD0`, `03:EAF7`, `03:EAFC`, `03:EAF2` | 7 | 4 | 1 + 1 + 1 + 1 | 28 | Operand `06:E7EF`, first byte index 184. Seven type $10 descriptors indexed with Y=$B8,$BC,...,$D0. Fields are resource, sheet, selector and draw group. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 03:EAC9

Reuse the type $10 descriptor lookup to identify the input records.

```asm
; Source    M   X   Instruction       Interpretation
03:EAC9   8   8   LDA $0B           ; Read the byte parameter before consuming it.
03:EACB   8   8   STZ $0B           ; Clear the original parameter.
03:EACD   8   8   ASL A
03:EACE   8   8   ASL A
03:EACF   8   8   TAY               ; Y is four times the parameter in byte mode.
03:EAD0   8   8   LDA $E7EF,Y       ; First byte of each row is the resource index.
03:EAD3   8   8   TAX
```

### 03:EAF2

Read remaining fields in reverse order.

```asm
; Source    M   X   Instruction       Interpretation
03:EAF2   8   8   LDA $E7F2,Y       ; Draw group four for the armor effects.
03:EAF5   8   8   STA $12
03:EAF7   8   8   LDA $E7F0,Y       ; All seven reviewed rows select sheet $9D.
03:EAFA   8   8   STA $16
03:EAFC   8   8   LDA $E7F1,Y       ; Animation selector comes from the third byte.
03:EAFF   8   8   JML $08C690       ; Start the selected animation on the first visit.
```

### 03:EB03

Existing byte-offset dispatch.

```asm
; Source    M   X   Instruction       Interpretation
03:EB03   8   8   LDX $02           ; The two callers select zero or $16.
03:EB05   8   8   JMP ($EB08,X)     ; Word pointers in program bank $03.
```

### 03:EC25

Follow both coordinates before drawing.

```asm
; Source    M   X   Instruction       Interpretation
03:EC25   8   8   LDA $03           ; Check the local release byte before touching the parent.
03:EC27   8   8   BNE $03:EC41      ; Any nonzero value goes directly to removal.
03:EC29   8   8   REP #$30          ; Both register widths become sixteen.
03:EC2B  16  16   LDX $0C           ; Read the stored parent pointer.
03:EC2D  16  16   LDA $0005,X       ; Copy X via DBR plus parent offset five.
03:EC30  16  16   STA $05
03:EC32  16  16   LDA $0008,X       ; Copy Y via offset eight.
03:EC35  16  16   STA $08
03:EC37  16  16   SEP #$30          ; Restore byte modes.
03:EC39   8   8   JSL $08C673       ; Advance once without testing the previous sign.
03:EC3D   8   8   JML $00D859       ; Use the tighter draw window and return long.
```

### 03:EC41

Immediate retirement.

```asm
; Source    M   X   Instruction       Interpretation
03:EC41   8   8   JML $00DB5C       ; Clear through the common helper, skipping both the parent read and advancement.
```

## Sources

- `docs/parity/native-code/x2/x2-service-08b97c.md`
- `docs/parity/native-code/x2/x2-shared-00c4ec.md`
- `docs/parity/native-code/x2/x2-capsule.md`
- `docs/parity/native-code/x2/x2-actor-crash-roader.md`
- `docs/parity/native-code/x2/x2-service-08c690.md`
- `XSharp/Engine/PlayerArmorGraphics.cs`
- `XSharp/Engine/Demos/BizHawkStart.cs`
- `XSharp/Engine/Games/GameManager.cs`
- `XSharp/Engine/NativePauseMenu.cs`
- `docs/parity/native-code/x2/x2-shared-03909e.md`
- `docs/parity/native-code/x2/x2-pool-f653-42.md`
- `tools/parity/test_x2_bank00_award.py`

## Open questions

- A full nibble yields four active effects. After setup each parameter is cleared and the four selectors are 1, 2, 4, 3. The pointers are $2F:D4F1, D4F6, D500 and D4FB. The regression moves the parent from (128,127) to (144,125) and checks all four records after one more pass. Setting only the first +$03 to one triggers $00:DB5C on its next visit.
- The same initialization code maps the two later launches from $AA5C to selectors 5 or 6, then 7. Those use offset zero. The metadata receipt covers precisely seven rows at $06:E8A7..E8C2, four bytes each. No global end of this descriptor table is implied.
- RenderNativePlayerArmor composites named layers for ordinary player poses. This update follows an arbitrary low-memory parent supplied in the slot, with a separate lifetime and no local validity check. Confirm release ownership and the actual OAM order before connecting ordinary player rendering to this scene.
