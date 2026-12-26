# X2 — Crystal Snail volley windup, marker timing and allocation pressure

Entry `$07:BA80` at file offset `$03BA80` in the unheadered image. X2 USA. D selects type 3 ID $1D and DBR=$06. The actor wrapper at $00:D211 copies integer X and Y to +$22 and +$24 and clears the display sign before each byte-width dispatch. Action fourteen increments the volley count exactly once and checks hurt only at setup. A normal or shortened marker program runs with a latched facing. The existing x2-pool-fa37-0b analysis decodes the marker and burst constructor. The new setup and pattern receipts tie both timings to the actual emitted projectile records.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 3 ID $1D at D | +$03 | 1 | One-time setup latch. | `07:BA80`, `07:BA84` |
| Type 3 ID $1D at D | +$38 | 1 | Hurt count at setup. | `07:BA8A` |
| Type 3 ID $1D at D | +$3F | 1 | Volley count and high byte of the spin rate. | `07:BA86` |
| Projectile X | +$0B | 1 | Direction subtype in installation order. | `07:BF0F` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `07:B6B4` | `80 BA` | `07` | `07:BA80` | `07:B5E5` | Combat offset $0E selects volley. |
| `07:BA91` | `90 C6 08` | encoded | `08:C690` | `07:BA90` | Initialize the chosen body program. |
| `07:BA95` | `B4 BD` | `07` | `07:BDB4` | `07:BA94` | Tail call the unsigned facing comparison. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:C634` | `034634` | `07:BF0C` | 3 | 1 | 1 | 3 | Pattern 0. Actual reads descend through the three bytes. |
| `06:C638` | `034638` | `07:BF0C` | 3 | 1 | 1 | 3 | Operand `06:C634`, first byte index 4. Pattern 1. Actual reads descend through the three bytes. |
| `06:C63C` | `03463C` | `07:BF0C` | 3 | 1 | 1 | 3 | Operand `06:C634`, first byte index 8. Pattern 2. Actual reads descend through the three bytes. |
| `06:C640` | `034640` | `07:BF0C` | 3 | 1 | 1 | 3 | Operand `06:C634`, first byte index 12. Pattern 3. Actual reads descend through the three bytes. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 07:B5E5

Connect the reviewed action word to the existing combat dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
07:B5E5   8   8   JSR ($B6A6,X)     ; X holds the even action byte. The body returns to the common contact pass.
```

### 07:BA80

Select the normal or hurt program once.

```asm
; Source    M   X   Instruction       Interpretation
07:BA80   8   8   LDX $03           ; Read the local latch.
07:BA82   8   8   BNE $07:BA97      ; Subsequent visits enter the existing marker tests.
07:BA84   8   8   INC $03           ; Latch the setup visit.
07:BA86   8   8   INC $3F           ; Increment the overlaid counter once, before any allocation.
07:BA88   8   8   LDA #$06          ; Assume animation six.
07:BA8A   8   8   LDX $38           ; Read the remaining hurt count before the shared decrement.
07:BA8C   8   8   BEQ $07:BA90      ; Keep six if zero.
07:BA8E   8   8   LDA #$16          ; Otherwise select animation 22.
07:BA90   8   8   JSL $08C690       ; Initialize the chosen body program.
07:BA94   8   8   JMP $BDB4         ; Tail call the unsigned facing comparison.
```

### 07:BF0C

Connect the burst pattern to its existing subtype reader.

```asm
; Source    M   X   Instruction       Interpretation
07:BF0C   8  16   LDA $C634,Y       ; Y is four times the draw low pair plus the descending ordinal.
07:BF0F   8  16   STA $000B,X       ; Write one admitted child subtype.
```

## Sources

- `docs/parity/native-code/x2/x2-boss-damage.md`
- `docs/parity/native-code/x2/x2-shared-07bd72.md`
- `docs/parity/native-code/x2/x2-shared-07bd97.md`
- `docs/parity/native-code/x2/x2-shared-07bdb4.md`
- `docs/parity/native-code/x2/x2-crystal-snail.md`
- `docs/parity/native-code/x2/x2-service-07bdc6.md`
- `docs/parity/native-code/x2/x2-service-00da22.md`
- `docs/parity/native-code/x2/x2-shared-07be83.md`
- `docs/parity/native-code/x2/x2-additional-checkpoints-12.md`
- `docs/parity/native-code/x2/x2-terrain-slopes.md`
- `MegaEDXCore/Research/mmx2-crystal-snail.json`
- `docs/bosses/encounters/X2-CrystalSnail.md`
- `docs/bosses/review/X2-CrystalSnail.md`
- `docs/bosses/review/crystal-snail/README.md`
- `docs/bosses/review/crystal-snail/Contact.md`
- `docs/bosses/review/crystal-snail/Timing.md`
- `docs/bosses/review/crystal-snail/Shell.md`
- `XSharp.Bosses.X2/Controllers/CrystalSnailContact.cs`
- `XSharp.Tests/X2CrystalSnailContactTests.cs`
- `XSharp.Bosses.X2/Controllers/CrystalSnailControl.cs`
- `XSharp.Bosses.X2/Controllers/CrystalSnailTerrain.cs`
- `XSharp.Bosses.X2/CrystalSnail.cs`
- `XSharp.Tests/X2CrystalSnailTerrainTests.cs`
- `XSharp.Tests/X2CrystalSnailControlTests.cs`
- `docs/parity/native-code/x2/x2-pool-fa37-0b.md`
- `docs/parity/native-code/x2/x2-pool-fa37-0c.md`
- `docs/parity/native-code/x2/x2-service-08c9b8.md`
- `docs/parity/native-code/x2/x2-shared-07c021.md`
- `docs/bosses/review/crystal-snail/Projectiles.md`
- `XSharp.Bosses.X2/CrystalSnailShot.cs`
- `XSharp.Tests/X2CrystalSnailProjectileTests.cs`
- `tools/parity/test_x2_bank07_snail_actions.py`

## Open questions

- The ordinary case starts stage-six exposed idle at (5450,681+76/256), HP 32, player (5608,687) and $09D6=1. The idle countdown chooses volley at t30. Setup t31 chooses animation six and faces right. Set $09D6=3 on t32. The marker appears at t91. The next visit queues $42 before any allocation, creating projectiles at (5487,681) with subtypes 1,0,3. The final marker returns the body to idle at t132.
- The shortened case starts with a controlled hurt count 24 at (5584,681+76/256), player (5424,687), seed one. The counter bypasses ordinary idle timing at t1. Setup t2 selects animation 22 and faces left. The marker appears t6 and the t7 burst at (5547,681) has subtypes 3,2,1. It returns to idle t47. These body-only traces hold projectile slots after creation and do not model flight.
- For each of four generator patterns, direct constructor probes supply zero through three free projectile slots. A single draw always occurs. Requests stop at the first occupied-pool result. The slot sequence uses displacements two, one and zero within each four-byte pattern. The receipts omit the unused fourth bytes. CrystalSnailControl.Fire emits the same pattern and marker ages. CrystalSnailShot.Handle also stops at the first failed allocation. Pool reclamation when other projectile types are active remains outside this check.
