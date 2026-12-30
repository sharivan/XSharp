# X1 — Anglerge expiry still spends all three draws when the object pool is full

X1 USA v1.0, $82:B806 at headerless file offset $013806. The first placement uses X 3022 and the second 4382. Both use Y 633. Starting from $34B0 after the outer pass draw, the three item requests leave $8EB6 whether zero, one or two records can be allocated. Seed $4000 yields three awards in a free pool and distinguishes both parameters of item two.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor direct page | +$05 | 2 | Cumulative integer X. | `82:B80A`, `82:B80C`, `84:A3E8` |
| Actor direct page | +$08 | 2 | Cumulative integer Y. | `82:B812`, `82:B818`, `84:A3ED` |
| Low WRAM | $0000 | 1 | Saved item parameter. | `84:A3CF`, `84:A3E0` |
| Object record at X | +$00 | 2 | Occupancy and phase. Only the low byte changes at allocation. | `82:82BE`, `84:A3D8` |
| Object record at X | +$0A | 2 | Item ID and parameter. | `84:A3DD`, `84:A3E3` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `82:B822` | `7F A3 84` | encoded | `84:A37F` | `82:B821` | Select a reward. |
| `84:A385` | `86 90 84` | encoded | `84:9086` | `84:A384` | Step the generator. |
| `84:A3B7` | `CD A3` | `84` | `84:A3CD` | `84:A3B6` | Allocate item two. |
| `84:A3D3` | `B9 82 82` | encoded | `82:82B9` | `84:A3D2` | Find the next free object. |
| `84:A397` | `BF A3` | `84` | `84:A3BF` | `84:A394` | No award. |
| `84:A399` | `B4 A3` | `84` | `84:A3B4` | `84:A394` | Parameter two. |
| `84:A39B` | `B0 A3` | `84` | `84:A3B0` | `84:A394` | Parameter zero. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 82:B800

Last-count item call at $82:B393. The current position accumulates each delta.

```asm
; Source    M   X   Instruction       Interpretation
82:B800   8   8   LDX #$02          ; The row index counts down from two.
82:B802   8   8   LDY #$04          ; Use word offsets four, two and zero.
82:B804   8   8   REP #$20
82:B806  16   8   LDA $CBDD,Y       ; These words also supply two of the vertical deltas.
82:B809  16   8   CLC
82:B80A  16   8   ADC $05           ; Add to the current X.
82:B80C  16   8   STA $05           ; X advances 14, 32, then 20 pixels.
82:B80E  16   8   LDA $CBDF,Y       ; Read the next word for the Y delta.
82:B811  16   8   CLC
82:B812  16   8   ADC $08
82:B814  16   8   SEC
82:B815  16   8   SBC #$0020        ; Subtract 32 after the addition.
82:B818  16   8   STA $08           ; Y becomes 593, 575, then stays 575.
82:B81A  16   8   SEP #$20
82:B81C   8   8   LDA $CBE9,X       ; Select rows three, five and one.
82:B81F   8   8   PHX               ; Preserve both byte indices across the selector.
82:B820   8   8   PHY
82:B821   8   8   JSL $84A37F       ; The first request from $34B0 yields no item. Both later requests seek a slot.
82:B825   8   8   PLY               ; Restore the position index regardless of the allocation result.
82:B826   8   8   PLX
82:B827   8   8   DEY
82:B828   8   8   DEY
82:B829   8   8   DEX               ; No branch uses the success flag.
82:B82A   8   8   BPL $82:B804      ; All 36 cases take two back edges and one exit.
82:B82C   8   8   SEP #$20
82:B82E   8   8   RTS
```

### 84:A37F

An independent draw for each position.

```asm
; Source    M   X   Instruction       Interpretation
84:A37F   8   8   ASL A
84:A380   8   8   ASL A
84:A381   8   8   ASL A
84:A382   8   8   DEC A             ; Predecrement the row base for the first INX.
84:A383   8   8   TAX
84:A384   8   8   JSL $849086       ; For $34B0 the committed words are $9E4E, $DA28 and $8EB6.
84:A388   8   8   INX
84:A389   8   8   SEC
84:A38A   8   8   SBC $BB9F,X       ; Subtract weights until the first borrow.
84:A38D   8   8   BCS $84:A388
84:A38F   8   8   TXA
84:A390   8   8   AND #$07          ; The low three bits select the result within this row.
84:A392   8   8   ASL A
84:A393   8   8   TAX
84:A394   8   8   JMP ($A397,X)     ; Results zero, one and two occur here.
```

### 84:A3B0

The first and third $4000 awards use parameter zero.

```asm
; Source    M   X   Instruction       Interpretation
84:A3B0   8   8   LDA #$00          ; First Y 593 and last Y 575.
84:A3B2   8   8   BRA $84:A3B6
```

### 84:A3B4

The middle award uses parameter two.

```asm
; Source    M   X   Instruction       Interpretation
84:A3B4   8   8   LDA #$02          ; Also used by the last $34B0 award.
84:A3B6   8   8   JMP $A3CD
```

### 84:A3CD

Allocation is conditional. A miss leaves every record unchanged.

```asm
; Source    M   X   Instruction       Interpretation
84:A3CD   8   8   REP #$10
84:A3CF   8  16   STA $0000         ; Save the item parameter while searching.
84:A3D2   8  16   JSL $8282B9       ; Start again at the first object for every award.
84:A3D6   8  16   BNE $84:A3F4      ; Full pool goes straight to the index-width restore.
84:A3D8   8  16   INC $0000,X       ; The low occupancy byte changes from zero to one.
84:A3DB   8  16   LDA #$02
84:A3DD   8  16   STA $000A,X       ; Item type two.
84:A3E0   8  16   LDA $0000
84:A3E3   8  16   STA $000B,X       ; Set parameter zero or two.
84:A3E6   8  16   REP #$20
84:A3E8  16  16   LDA $05
84:A3EA  16  16   STA $0005,X       ; Only integer X is copied.
84:A3ED  16  16   LDA $08
84:A3EF  16  16   STA $0008,X       ; Only integer Y is copied. Both fractions and the old marker word survive.
84:A3F2  16  16   SEP #$20
84:A3F4   8  16   SEP #$10          ; Restore byte indices even on failure.
84:A3F6   8   8   RTL
```

### 82:82B9

A word occupancy check across 16 records.

```asm
; Source    M   X   Instruction       Interpretation
82:82B9   8  16   REP #$30
82:82BB  16  16   LDX #$1628        ; First record at $1628.
82:82BE  16  16   LDA $0000,X       ; Read both bytes. Even $0100 blocks allocation.
82:82C1  16  16   BEQ $82:833B      ; Zero goes to the successful return.
82:82C3  16  16   TXA
82:82C4  16  16   CLC
82:82C5  16  16   ADC #$0030        ; Advance by 48 bytes.
82:82C8  16  16   TAX
82:82C9  16  16   CPX #$1928        ; Stop before the small-object pool.
82:82CC  16  16   BCC $82:82BE
82:82CE  16  16   SEP #$20
82:82D0   8  16   LDA #$01          ; Return one with Z clear.
82:82D2   8  16   RTL
```

### 82:833B

Free record.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Set M and Z together and retain the word index.
82:833D   8  16   RTL
```

## Sources

- `docs/parity/native-code/x1/x1-actor-21.md`
- `docs/parity/native-code/x1/x1-drop-motion.md`
- `docs/parity/native-code/x1/x1-pool-f336-0e.md`
- `tools/parity/test_x1_anglerge_window.py`
- `tools/parity/test_x1_anglerge.py`
- `tools/parity/test_x1_anglerge_rewards.py`

## Open questions

- A12. Execute $82:B800 with D $0E68 and DB $86. The fixtures start at the item call with each placement origin, a specified seed and six availability patterns. They end at its RTS. The generator, selector, search and position stores are unhooked. Earlier combat, camera restoration and the subsequent item updates are separate.
- For $34B0, placement 33 creates two $0202 records at (4428,575) and (4448,575) with room. A single free slot always goes to the earlier award. Placement 19 gives (3068,575) and (3088,575). Starting from zero yields just the first of each pair. Starting from $4000 requests $0002, $0202, $0002 and leaves $C6C8. The test distinguishes the retained fractions and marker from the seven bytes each successful allocation writes.
- Comparison with XSharp 999a448e642383ac27becbd99b747a622864db12. XSharp.Objects.X1/X1Anglerge.cs OnBreak returns false after selecting phase four. Sprite.Break therefore skips Enemy.OnBroke and DropItems. Defeat releases the camera, clears the footprint and calls Entity.Kill. Its OnDeath chain has no equivalent three draws.
- An isolated .NET 9 body control used matching source and debug records for the relevant tests, actor and base methods. In CommonEnemyIntegrationTests use AdmitAnglerge with native slots for each placement and VisitAnglerge on one. Follow the camera changes of ChooseAnglergeAttack through 102 with seed zero before 102. TickRecoveryActor runs only the body after one with the same frame counter. Break then 103 through 222 leave the expiry timer at one. Set RNG to $34B0 before 223 and count Advanced callbacks, new entities and free entries in the $1628 pool.
- Both bodies reached timer zero and MarkedToRemove with no draws, no new entity and 15 free slots before and after. The state stayed $34B0. Three later NextValue calls separately produced all three expected notifications and $8EB6. The test build lacks X1Ocean.Anglerge.bin, so the children stay pending after the first body call. The managed comparison isolates expiry and excludes presentation, active children and the preceding fight.
