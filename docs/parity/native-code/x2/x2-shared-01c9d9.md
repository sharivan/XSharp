# X2 — Pararoid S-38 exit debris and the descent delay draw

Entry `$01:C9D9` at file offset `$00C9D9` in the unheadered image. X2 ID $12 action eight reaches $01:C5F2. At step zero the parent attempts three ID $2B allocations, clearing horizontal motion and entering descent on the same visit. Each success uses a vector draw followed by a subtype draw. The Y threshold can add a separate draw after movement. D is the parent, DBR=$06, A8/X8 at entry and return. The allocator returns A8/X16 with Z set for a free slot. For each eight-byte vector the effect reads three words and one attribute byte. The eight separate seven-byte spans deliberately leave each final byte without a read claim.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor D | +$03 | 1 | Even descent step 0, 2, 4 or 6. | `01:C5F2`, `01:C60E`, `01:C635` |
| Actor D | +$36 | 2 | Delay set when integer Y exceeds camera Y plus 256. | `01:C62C`, `01:C62F` |
| Actor D | +$1A | 2 | Horizontal speed cleared before descent. | `01:C608`, `01:C60A` |
| Effect X | +$05 | 2 | Integer X receives the signed displacement. The lower fraction survives reuse. | `01:CA00`, `01:CA03`, `01:CA06` |
| Effect X | +$08 | 2 | Integer Y before the parent integrates. | `01:CA09`, `01:CA0B` |
| Effect X | +$0A | 2 | ID $2B and subtype from the second draw. | `01:C9E4`, `01:CA2C` |
| Effect X | +$11 | 1 | Base attributes OR vector bit six. | `01:CA13`, `01:CA17`, `01:CA1A` |
| Effect X | +$1A | 6 | Horizontal, upward and acceleration words. | `01:C9F7`, `01:C9FD`, `01:CA2F`, `01:CA34` |
| DBR $06 | $C437 + 8i | 8 | Eight records. Three signed words and one flags byte are read. No use is assigned to the padding. | `01:C9F4`, `01:C9FA`, `01:CA03`, `01:CA17` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `01:C5F7` | `FF C5` | `01` | `01:C5FF` | `01:C5F4` | Three debris requests. |
| `01:C5F9` | `10 C6` | `01` | `01:C610` | `01:C5F4` | Continue descent. |
| `01:C5FB` | `38 C6` | `01` | `01:C638` | `01:C5F4` | Consume the delay. |
| `01:C5FD` | `66 C6` | `01` | `01:C666` | `01:C5F4` | Follow the linked actor. |
| `01:C9F5` | `37 C4` | `06` | `06:C437` | `01:C9F4` | Horizontal speed column, stride eight. |
| `01:C9FB` | `39 C4` | `06` | `06:C439` | `01:C9FA` | Upward speed column, stride eight. |
| `01:CA04` | `3B C4` | `06` | `06:C43B` | `01:CA03` | Signed X displacement column, stride eight. |
| `01:CA18` | `3D C4` | `06` | `06:C43D` | `01:CA17` | Flags column, stride eight. |
| `01:C600` | `D9 C9` | `01` | `01:C9D9` | `01:C5FF` | Attempt one. Failure consumes no random draw. |
| `01:C603` | `D9 C9` | `01` | `01:C9D9` | `01:C602` | Attempt two runs even on an earlier failure. |
| `01:C606` | `D9 C9` | `01` | `01:C9D9` | `01:C605` | Attempt three also precedes movement. |
| `01:C611` | `AF D9 00` | encoded | `00:D9AF` | `01:C610` | Integrate the existing signed 8.8 components without changing velocity. |
| `01:C624` | `42 CB 08` | encoded | `08:CB42` | `01:C623` | Only after crossing the boundary take a new draw. |
| `01:C9DA` | `97 DA 00` | encoded | `00:DA97` | `01:C9D9` | Search $1818..$1CF8 in ascending 32-byte strides. X becomes 16 bits. |
| `01:C9EA` | `42 CB 08` | encoded | `08:CB42` | `01:C9E9` | First RNG draw. Only the low three result bits select a vector. |
| `01:CA20` | `42 CB 08` | encoded | `08:CB42` | `01:CA1F` | Second draw supplies a separate subtype index. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:C34E` | `03434E` | `01:C62C` | 4 | 2 | 2 | 8 | Post-descent delay words indexed by the even offset 0, 2, 4 or 6. |
| `06:C42F` | `03442F` | `01:CA29` | 8 | 1 | 1 | 8 | Subtype bytes for the second draw. |
| `06:C437` | `034437` | `01:C9F4`, `01:C9FA`, `01:CA03`, `01:CA17` | 1 | 7 | 2 + 2 + 2 + 1 | 7 | First draw 0, Y = 0 in DBR $06. Word speeds, signed X offset, then byte render flags. The physical pitch is eight. Leave $06:C43E unclaimed. |
| `06:C43F` | `03443F` | `01:C9F4`, `01:C9FA`, `01:CA03`, `01:CA17` | 1 | 7 | 2 + 2 + 2 + 1 | 7 | Operand `06:C437`, first byte index 8. First draw 1, Y = 8 in DBR $06. Word speeds, signed X offset, then byte render flags. The physical pitch is eight. Leave $06:C446 unclaimed. |
| `06:C447` | `034447` | `01:C9F4`, `01:C9FA`, `01:CA03`, `01:CA17` | 1 | 7 | 2 + 2 + 2 + 1 | 7 | Operand `06:C437`, first byte index 16. First draw 2, Y = 16 in DBR $06. Word speeds, signed X offset, then byte render flags. The physical pitch is eight. Leave $06:C44E unclaimed. |
| `06:C44F` | `03444F` | `01:C9F4`, `01:C9FA`, `01:CA03`, `01:CA17` | 1 | 7 | 2 + 2 + 2 + 1 | 7 | Operand `06:C437`, first byte index 24. First draw 3, Y = 24 in DBR $06. Word speeds, signed X offset, then byte render flags. The physical pitch is eight. Leave $06:C456 unclaimed. |
| `06:C457` | `034457` | `01:C9F4`, `01:C9FA`, `01:CA03`, `01:CA17` | 1 | 7 | 2 + 2 + 2 + 1 | 7 | Operand `06:C437`, first byte index 32. First draw 4, Y = 32 in DBR $06. Word speeds, signed X offset, then byte render flags. The physical pitch is eight. Leave $06:C45E unclaimed. |
| `06:C45F` | `03445F` | `01:C9F4`, `01:C9FA`, `01:CA03`, `01:CA17` | 1 | 7 | 2 + 2 + 2 + 1 | 7 | Operand `06:C437`, first byte index 40. First draw 5, Y = 40 in DBR $06. Word speeds, signed X offset, then byte render flags. The physical pitch is eight. Leave $06:C466 unclaimed. |
| `06:C467` | `034467` | `01:C9F4`, `01:C9FA`, `01:CA03`, `01:CA17` | 1 | 7 | 2 + 2 + 2 + 1 | 7 | Operand `06:C437`, first byte index 48. First draw 6, Y = 48 in DBR $06. Word speeds, signed X offset, then byte render flags. The physical pitch is eight. Leave $06:C46E unclaimed. |
| `06:C46F` | `03446F` | `01:C9F4`, `01:C9FA`, `01:CA03`, `01:CA17` | 1 | 7 | 2 + 2 + 2 + 1 | 7 | Operand `06:C437`, first byte index 56. First draw 7, Y = 56 in DBR $06. Word speeds, signed X offset, then byte render flags. The physical pitch is eight. Leave $06:C476 unclaimed. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 01:C5F2

Select the descent step.

```asm
; Source    M   X   Instruction       Interpretation
01:C5F2   8   8   LDX $03
01:C5F4   8   8   JMP ($C5F7,X)     ; Use +$03 as an even displacement into bank $01.
```

### 01:C5FF

Try three times before the first descent update.

```asm
; Source    M   X   Instruction       Interpretation
01:C5FF   8   8   JSR $C9D9         ; Attempt one. Failure consumes no random draw.
01:C602   8   8   JSR $C9D9         ; Attempt two runs even on an earlier failure.
01:C605   8   8   JSR $C9D9         ; Attempt three also precedes movement.
01:C608   8   8   STZ $1A           ; Clear horizontal velocity only.
01:C60A   8   8   STZ $1B
01:C60C   8   8   LDA #$02
01:C60E   8   8   STA $03           ; Select step two and fall into motion on this visit.
```

### 01:C610

Apply velocity and compare the resulting integer Y.

```asm
; Source    M   X   Instruction       Interpretation
01:C610   8   8   JSL $00D9AF       ; Integrate the existing signed 8.8 components without changing velocity.
01:C614   8   8   REP #$21          ; A16, C clear. Form camera Y plus 256.
01:C616  16   8   LDA $1E60
01:C619  16   8   ADC #$0100
01:C61C  16   8   SEC
01:C61D  16   8   SBC $08           ; Subtract the actor integer Y from that boundary.
01:C61F  16   8   SEP #$20
01:C621   8   8   BCS $01:C637      ; C set includes equality and leaves step two selected.
01:C623   8   8   JSL $08CB42       ; Only after crossing the boundary take a new draw.
01:C627   8   8   AND #$06          ; Use bits one and two as a byte offset into four little-endian words.
01:C629   8   8   TAX
01:C62A   8   8   REP #$20
01:C62C  16   8   LDA $C34E,X
01:C62F  16   8   STA $36           ; Save the delay for the previously reviewed next step at $01:C638.
01:C631  16   8   SEP #$20
01:C633   8   8   LDA #$04
01:C635   8   8   STA $03           ; Advance to step four.
01:C637   8   8   RTS
```

### 01:C9D9

Look for a free small-object slot.

```asm
; Source    M   X   Instruction       Interpretation
01:C9D9   8   8   JSL $00DA97       ; Search $1818..$1CF8 in ascending 32-byte strides. X becomes 16 bits.
```

### 01:C9DD

Publish a debris record only on success.

```asm
; Source    M   X   Instruction       Interpretation
01:C9DD   8  16   BNE $01:CA37      ; Z clear jumps straight to index-width restoration.
01:C9DF   8  16   INC $0000,X       ; Mark the low occupancy byte, then install ID $2B.
01:C9E2   8  16   LDA #$2B
01:C9E4   8  16   STA $000A,X
01:C9E7   8  16   REP #$20
01:C9E9  16  16   JSL $08CB42       ; First RNG draw. Only the low three result bits select a vector.
01:C9ED  16  16   AND #$0007
01:C9F0  16  16   ASL A             ; Scale by eight for the vector record.
01:C9F1  16  16   ASL A
01:C9F2  16  16   ASL A
01:C9F3  16  16   TAY
01:C9F4  16  16   LDA $C437,Y       ; Horizontal signed speed in 8.8 units.
01:C9F7  16  16   STA $001A,X
01:C9FA  16  16   LDA $C439,Y       ; Upward signed speed.
01:C9FD  16  16   STA $001C,X
01:CA00  16  16   LDA $05
01:CA02  16  16   CLC
01:CA03  16  16   ADC $C43B,Y       ; Add the signed horizontal origin offset, leaving the slot fraction untouched.
01:CA06  16  16   STA $0005,X
01:CA09  16  16   LDA $08
01:CA0B  16  16   STA $0008,X       ; Copy the parent integer Y before descent.
01:CA0E  16  16   STZ $000C,X
01:CA11  16  16   SEP #$20
01:CA13   8  16   LDA $7F8312       ; Merge the shared render attributes with the chosen flag byte. Byte seven of the vector is skipped.
01:CA17   8  16   ORA $C43D,Y
01:CA1A   8  16   STA $0011,X
01:CA1D   8  16   REP #$20
01:CA1F  16  16   JSL $08CB42       ; Second draw supplies a separate subtype index.
01:CA23  16  16   AND #$0007
01:CA26  16  16   TAY
01:CA27  16  16   SEP #$20
01:CA29   8  16   LDA $C42F,Y       ; Map indices to subtype 5, 4 or 3.
01:CA2C   8  16   STA $000B,X
01:CA2F   8  16   STZ $001F,X
01:CA32   8  16   LDA #$40
01:CA34   8  16   STA $001E,X       ; Set gravity $40 with upper byte zero.
01:CA37   8  16   SEP #$10          ; Both paths restore eight-bit indices.
01:CA39   8   8   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-actor-pararoid-s38.md`
- `docs/parity/native-code/x2/x2-pool-f653-02.md`
- `docs/enemies/native/pararoid-s38-source.json`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidS38.cs`
- `XSharp.Enemies.X2/X2ActorDispatcher.cs`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidS38FreeMotion.cs`
- `XSharp.Tests/PararoidS38DebrisTests.cs`
- `tools/parity/test_x2_bank01_actors.py`

## Open questions

- The regression varies zero to three free slots, ten seeds and both sides of Y=camY+256. With Y=440.25 and upward −512 the parent lands at 442.25 for comparison. Camera Y=186 preserves step two. Y=185 selects a delay of 32, 64, 64 or 128 and step four. Debris keeps the old integer Y and each slot’s existing position fractions.
- X2ActorDispatcher.SpawnPararoidDebris matches the three signed columns and the two draws per success, including the full-pool short circuit. PararoidS38FreeMotion.Descend also advances on allocation failure. Entity capacity beyond the small-object pool, scene attribute combinations, later reassembly timing and any X1/X3 reuse remain separate questions.
