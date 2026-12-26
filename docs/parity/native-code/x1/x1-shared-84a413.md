# X1 — Extra-life publication before the post-allocation bus read

X1 USA v1.0, $84:A413 at headerless file offset $022413. The Batton death branch and row-one weighted path converge at the same sixteen-slot allocator. Only the weighted path consumes a draw. Success publishes the life selector and two integer coordinates before the read at this entry, leaving three tested bytes from the previous occupant. The exhausted case returns to the actor without entering this suffix.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| D = regular actor, $0E68 in the probe | +$38 | 1 | Batton variant. | `81:AC92` |
| D = regular actor, $0E68 in the probe | +$05 | 2 | Parent integer X. | `84:A407` |
| D = regular actor, $0E68 in the probe | +$08 | 2 | Parent integer Y. | `84:A40C` |
| Item at $1628 + 48 × slot | +$00 | 2 | Both bytes must be zero at allocation. Only the first changes here. | `84:A3FD` |
| Item at $1628 + 48 × slot | +$04 | 3 | Retained X fraction followed by the copied word. | `84:A409` |
| Item at $1628 + 48 × slot | +$07 | 3 | Retained Y fraction followed by the copied word. | `84:A40E` |
| Item at $1628 + 48 × slot | +$0A | 2 | Kind becomes four, the following byte is untouched. | `84:A402` |
| Low WRAM | $1F9B | 1 | Conditional clear after the unmeasured comparison. | `84:A41D` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `84:A3A1` | `B9 A3` | `84` | `84:A3B9` | `84:A394` | Outcome five. Enter the life bridge. |
| `81:AC97` | `F7 A3 84` | encoded | `84:A3F7` | `81:AC96` | Direct life request. No weighted draw. |
| `81:AC9E` | `7F A3 84` | encoded | `84:A37F` | `81:AC9D` | Draw, subtract weights and jump by bucket. |
| `84:A3BA` | `F7 A3` | `84` | `84:A3F7` | `84:A3B9` | Preserve the long-call frame. |
| `84:A3F8` | `B9 82 82` | encoded | `82:82B9` | `84:A3F7` | Reserve the first free item slot at or after $1628. |
| `84:A414` | `4E 80 00` | encoded | `00:804E` | `84:A413` | Fixed ROM byte read after all four stores. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 81:AC92

After the actor death effect in x1-actor-batton-m501. Enter with M8/X8, D at the source actor, DBR $86 and binary arithmetic. The test starts after the independent effect request.

```asm
; Source    M   X   Instruction       Interpretation
81:AC92   8   8   LDX $38           ; Read variant in +$38.
81:AC94   8   8   BEQ $81:AC9B      ; Zero selects weighted row one.
81:AC96   8   8   JSL $84A3F7       ; Direct life request. No weighted draw.
81:AC9A   8   8   RTS               ; Short return on exhaustion.
```

### 81:AC9B

Alternative call to x1-drop-motion.

```asm
; Source    M   X   Instruction       Interpretation
81:AC9B   8   8   LDA #$01          ; A = 1.
81:AC9D   8   8   JSL $84A37F       ; Draw, subtract weights and jump by bucket.
81:ACA1   8   8   RTS               ; Return with byte widths.
```

### 84:A394

Index established in x1-drop-motion.

```asm
; Source    M   X   Instruction       Interpretation
84:A394   8   8   JMP ($A397,X)     ; The fifth zero-based outcome selects offset $0A.
```

### 84:A3B9

Weighted life bridge.

```asm
; Source    M   X   Instruction       Interpretation
84:A3B9   8   8   JMP $A3F7         ; Preserve the long-call frame.
```

### 84:A3F7

Shared constructor from the existing life notes. The allocator reads the leading word of each slot at stride $30. It returns M8/X16, Z set when the word was zero.

```asm
; Source    M   X   Instruction       Interpretation
84:A3F7   8   8   JSL $8282B9       ; Reserve the first free item slot at or after $1628.
```

### 84:A3FB

Successful publication before the new suffix. The four stores target the allocated record via DBR $86. The integer sources are direct-page words.

```asm
; Source    M   X   Instruction       Interpretation
84:A3FB   8  16   BNE $84:A420      ; No slot below $1928. Return immediately.
84:A3FD   8  16   INC $0000,X       ; Increment only the low active byte.
84:A400   8  16   LDA #$04
84:A402   8  16   STA $000A,X       ; Item kind four.
84:A405   8  16   REP #$20
84:A407  16  16   LDA $05
84:A409  16  16   STA $0005,X       ; Integer X without +$04.
84:A40C  16  16   LDA $08
84:A40E  16  16   STA $0008,X       ; Integer Y without +$07.
84:A411  16  16   SEP #$20          ; Narrow A and retain the slot address in X16.
```

### 84:A413

Observe the supported long read. The comparison and conditional store are a static boundary. No bank $40 access occurs in the test.

```asm
; Source    M   X   Instruction       Interpretation
84:A413   8  16   LDA $00804E       ; Read one byte independently of DBR and X.
84:A417   8  16   CMP $40804E       ; Stop before this bus access.
84:A41B   8  16   BEQ $84:A420
84:A41D   8  16   STZ $1F9B         ; Conditional write beyond the measured prefix.
```

### 84:A420

Shared epilogue observed via the full-pool branch.

```asm
; Source    M   X   Instruction       Interpretation
84:A420   8  16   SEP #$10          ; Narrow the indices. On exhaustion X loses the high byte of $1928.
84:A422   8   8   RTL               ; Return long to the caller.
```

## Sources

- `docs/parity/native-code/x1/x1-actor-batton-m501.md`
- `docs/parity/native-code/x1/x1-drop-motion.md`
- `docs/parity/native-code/x1/x1-shared-82c4e5.md`
- `docs/parity/native-code/x1/x1-actor-iworm.md`
- `XSharp.Enemies.X1/Enemies/Functional/BattonM501.cs`
- `XSharp/Engine/Entities/Enemies/Enemy.cs`
- `XSharpShared/Engine/Enemies/X1/X1ItemDrops.cs`
- `XSharp/Engine/NativeX1ItemDrops.cs`
- `XSharp/Engine/BaseEngine.cs`
- `XSharp/Engine/Entities/Items/LifeUp.cs`
- `tools/parity/test_x1_bank84_suffixes.py`

## Open questions

- Regression case. Occupy successive records with alternating $0100 and $0001. A single free slot at $18F8 receives kind four, X = $1234 and Y = $5678. Its prior +$04, +$07 and +$0B remain $84, $87 and $8B. All sixteen occupied records return to $81:AC9A without writing an item.
- The weighted branch from zero variant converts seeds $00FB, $00FC and $00FD into $02FD, $02FE and $02FF, even on exhaustion. Only the last two enter the life path. Nonzero variant performs no selection draw.
- BattonM501.OnSpawn sets a life weight of 100. DropOriginalX1Item sends Life to DropLifeUp before checking the native item pool for other kinds. BaseEngine.DropLifeUp forwards the supplied origin directly. Verify full-pool suppression and retained fractions in the live spawn pipeline, including any later slot assignment.
- The successful constructor is measured through the ROM read only. The subsequent device comparison, possible $1F9B change and successful return need a supported bus trace. No constructed device value or cartridge write is used.
