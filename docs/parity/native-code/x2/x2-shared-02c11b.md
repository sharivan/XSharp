# X2 — Refleczer destruction selects type-one ID $37 before the shared allocator

Entry `$02:C11B` at file offset `$01411B` in the unheadered image. The previously unlisted long entry at $02:C11B feeds the common $02:C12D tail with ID $37. The adjacent $02:C125 variant uses $2B. D points to the dying actor, DBR=$06 and A and indexes are bytes. The $2F:F6C1 loop makes six attempts in descending selector order. Success consumes a random draw for the attribute and sets parameter bit seven. Later initialization consumes two independent velocity draws for each surviving child. Exhaustion changes neither the child pool nor the random state and does not break the caller loop.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $0000 | 2 | Parameter followed by ID $37, overwritten on every request. | `02:C11B`, `02:C120`, `02:C136`, `02:C13C` |
| Parent at D | +$11 | 1 | Attribute copied with random bit-six inversion. | `02:C148`, `02:C14A` |
| Type-one child at X | +$00 | 1 | Live byte after the allocator found a zero word. | `02:C12D`, `02:C133` |
| Type-one child at X | +$05 | 2 | Integer X copied directly. | `02:C154`, `02:C156` |
| Type-one child at X | +$08 | 2 | Integer Y copied directly. | `02:C159`, `02:C15B` |
| Type-one child at X | +$0A | 2 | ID $37 and parameter with forced bit seven. | `02:C139`, `02:C13F`, `02:C141` |
| Type-one child at X | +$0C | 2 | Link cleared on allocation. | `02:C151` |
| Type-one child at X | +$11 | 1 | Randomized attribute. | `02:C14C` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `2F:F6C8` | `1B C1 02` | encoded | `02:C11B` | `2F:F6C7` | Select the ID $37 adapter. |
| `02:C12E` | `97 DA 00` | encoded | `00:DA97` | `02:C12D` | Scan forty headers at 32-byte spacing. Both exits leave X wide and the failure result nonzero. |
| `02:C145` | `42 CB 08` | encoded | `08:CB42` | `02:C144` | Take exactly one attribute draw for this successful request. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:D58B` | `03558B` | `2F:F6C4` | 6 | 1 | 1 | 6 | Six effect requests read in reverse index order, including two repeated pairs. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 2F:F6C1

Existing Refleczer exhaustion loop.

```asm
; Source    M   X   Instruction       Interpretation
2F:F6C1   8   8   LDX #$05          ; Start with index five.
2F:F6C3   8   8   PHX               ; Preserve the byte index across an allocator that widens X.
2F:F6C4   8   8   LDA $D58B,X       ; Read parameter 5 down to 0 in bank six.
2F:F6C7   8   8   JSL $02C11B       ; Select the ID $37 adapter.
2F:F6CB   8   8   PLX               ; Recover the caller index after the adapter restores byte widths.
2F:F6CC   8   8   DEX
2F:F6CD   8   8   BPL $2F:F6C3      ; All six attempts run even after failure.
```

### 02:C11B

Alternate effect family.

```asm
; Source    M   X   Instruction       Interpretation
02:C11B   8   8   STA $0000         ; Store the requested parameter in absolute scratch.
02:C11E   8   8   LDA #$37
02:C120   8   8   STA $0001         ; Set ID $37 before any pool search.
02:C123   8   8   BRA $02:C12D      ; Skip the adjacent ID $2B setup.
```

### 02:C12D

Common pool search.

```asm
; Source    M   X   Instruction       Interpretation
02:C12D   8   8   JSL $00DA97       ; Scan forty headers at 32-byte spacing. Both exits leave X wide and the failure result nonzero.
```

### 02:C131

Allocate and copy only the required fields.

```asm
; Source    M   X   Instruction       Interpretation
02:C131   8  16   BNE $02:C15E      ; On failure skip every child write and random call.
02:C133   8  16   INC $0000,X       ; Increment a free header low byte from zero to one.
02:C136   8  16   LDA $0001
02:C139   8  16   STA $000A,X       ; Install the selected family ID.
02:C13C   8  16   LDA $0000
02:C13F   8  16   ORA #$80          ; Force high-bit launch behavior while preserving the low seven parameter bits.
02:C141   8  16   STA $000B,X
02:C144   8  16   JSL $08CB42       ; Take exactly one attribute draw for this successful request.
02:C148   8  16   AND #$40
02:C14A   8  16   EOR $11           ; Toggle only bit six of the parent attribute.
02:C14C   8  16   STA $0011,X
02:C14F   8  16   REP #$20
02:C151  16  16   STZ $000C,X       ; Clear the child link as a word.
02:C154  16  16   LDA $05
02:C156  16  16   STA $0005,X       ; Copy integer X while preserving the child fraction.
02:C159  16  16   LDA $08
02:C15B  16  16   STA $0008,X       ; Copy integer Y. No +$02 reset occurs here.
```

### 02:C15E

Common long return.

```asm
; Source    M   X   Instruction       Interpretation
02:C15E  16  16   SEP #$30          ; Both success and failure force byte widths. Failure enters with A already narrow.
02:C160   8   8   RTL               ; The parent uses its saved X and ignores return flags.
```

## Sources

- `docs/parity/native-code/x2/x2-actor-refleczer.md`
- `docs/parity/native-code/x2/x2-actor-barrier-attacker.md`
- `docs/parity/native-code/x2/x2-actor-weather-seed.md`
- `docs/parity/native-code/x2/x2-actor-4f.md`
- `docs/parity/native-code/x2/x2-actor-64.md`
- `XSharp.Enemies.X2/Enemies/Functional/Refleczer.cs`
- `XSharp.Enemies.X2/X2DebrisMotion.cs`
- `tools/parity/test_x2_banks01_03.py`

## Open questions

- Refleczer.ThinkOriginalControl covers the live firing sequence. The subtype guard in X2DebrisMotion.Initialize excludes all four resulting high-bit parameters $C0, $BF, $84 and $83. Confirm whether another destruction path represents this batch before mapping it to that class.
- Run the six requests with zero through six free slots, prefill the remaining headers with $0100 and seed nonzero subpixels and state. Check that success copies only integer coordinates, clears the link and leaves those other bytes unchanged. A child initialized at $01:F068 selects base $ED34 and two more draws. No assumption is made about its eventual draw order relative to other effects.
- The tests isolate the six requests between the earlier transient effect and the later drop. Their own allocations, timing and effect on the RNG stream are outside the six-attempt count.
