# X2 — Violen, five impact particles and the deferred random draws

Entry `$29:AD11` at file offset `$14AD11` in the unheadered image. D points to a weapon in either throw mode. DBR=$06 and byte registers enter from the horizontal shake branch at $29:AD09 or the vertical call at $29:AD0D. X16 addresses a free 32-byte record and Y16 counts from four down to zero. Each successful $00:DA97 lookup admits one small ID $37 argument $9D. The first failed search ends the loop. No RNG is consumed here. The later $00:D008 scan visits ID $37 through $00:F6C1 and $00:F7EA, with two independent draws at $01:F0C5 and $01:F0D2 per new active particle.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor at D | +$05 | 2 | Weapon integer X. | `29:AD49` |
| Actor at D | +$08 | 2 | Weapon integer Y. | `29:AD66` |
| Actor at D | +$11 | 1 | Source attribute for every admitted particle. | `29:AD29` |
| Actor at D | +$2B | 1 | Four independent contact directions. | `29:AD36`, `29:AD53` |
| New small slot at X | +$00 | 1 | Activation byte incremented from zero. | `29:AD1C` |
| New small slot at X | +$0A | 1 | Family-local ID $37. | `29:AD21` |
| New small slot at X | +$0B | 1 | Argument $9D with the random motion bit set. | `29:AD26` |
| New small slot at X | +$11 | 1 | Weapon attribute with bits one through three replaced. | `29:AD2F` |
| New small slot at X | +$05 | 2 | Integer X at the selected offset. | `29:AD4B` |
| New small slot at X | +$08 | 2 | Integer Y at the selected offset. | `29:AD68` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `29:AD17` | `97 DA 00` | encoded | `00:DA97` | `29:AD16` | Search forty small slots from the beginning. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 29:AD11

Search until the first failure or five new particles

```asm
; Source    M   X   Instruction       Interpretation
29:AD11   8   8   REP #$10          ; Widen indexes while keeping the attribute and ID byte sized.
29:AD13   8  16   LDY #$0004        ; Initialize the last zero-based iteration.
29:AD16   8  16   JSL $00DA97       ; Search forty small slots from the beginning.
29:AD1A   8  16   BNE $29:AD71      ; Stop at the first exhausted search.
29:AD1C   8  16   INC $0000,X       ; Activate the record.
29:AD1F   8  16   LDA #$37          ; Select small ID $37.
29:AD21   8  16   STA $000A,X       ; Store the ID.
29:AD24   8  16   LDA #$9D          ; Select argument $9D.
29:AD26   8  16   STA $000B,X       ; Request the randomized debris entry.
29:AD29   8  16   LDA $11           ; Read the weapon attribute.
29:AD2B   8  16   AND #$F1          ; Clear bits one through three.
29:AD2D   8  16   ORA #$0A          ; Select the replacement bits.
29:AD2F   8  16   STA $0011,X       ; Store the particle attribute.
29:AD32   8  16   PHY               ; Save the iteration index.
29:AD33   8  16   LDY #$0020        ; Default to +32 on X.
29:AD36   8  16   LDA $2B           ; Read contact flags.
29:AD38   8  16   BIT #$01          ; Test bit zero.
29:AD3A   8  16   BNE $29:AD46      ; Keep +32 on the first side.
29:AD3C   8  16   LDY #$FFE0        ; Try -32 instead.
29:AD3F   8  16   BIT #$02          ; Test bit one.
29:AD41   8  16   BNE $29:AD46      ; Keep -32 on the second side.
29:AD43   8  16   LDY #$0000        ; Otherwise use no horizontal offset.
29:AD46   8  16   REP #$21          ; Widen A and clear carry.
29:AD48  16  16   TYA               ; Transfer the signed horizontal offset.
29:AD49  16  16   ADC $05           ; Add integer X.
29:AD4B  16  16   STA $0005,X       ; Store the particle X without changing its fraction.
29:AD4E  16  16   SEP #$20          ; Restore byte memory operations.
29:AD50   8  16   LDY #$0020        ; Default to +32 on Y.
29:AD53   8  16   LDA $2B           ; Reload the contact byte.
29:AD55   8  16   BIT #$04          ; Test the floor bit.
29:AD57   8  16   BNE $29:AD63      ; Keep +32 on floor contact.
29:AD59   8  16   LDY #$FFE0        ; Try -32 instead.
29:AD5C   8  16   BIT #$08          ; Test the ceiling bit.
29:AD5E   8  16   BNE $29:AD63      ; Keep -32 on ceiling contact.
29:AD60   8  16   LDY #$0000        ; Otherwise use no vertical offset.
29:AD63   8  16   REP #$21          ; Widen A and clear carry.
29:AD65  16  16   TYA               ; Transfer the signed vertical offset.
29:AD66  16  16   ADC $08           ; Add integer Y.
29:AD68  16  16   STA $0008,X       ; Store the particle Y without changing its fraction.
29:AD6B  16  16   SEP #$20          ; Restore byte memory operations.
29:AD6D   8  16   PLY               ; Recover the iteration index.
29:AD6E   8  16   DEY               ; Decrement including the zero iteration.
29:AD6F   8  16   BPL $29:AD16      ; Continue while the signed result is nonnegative.
29:AD71   8  16   SEP #$10          ; Narrow indexes on success or exhaustion.
29:AD73   8   8   RTS               ; Return to the contact response.
```

## Sources

- `docs/parity/native-code/x2/x2-pool-f653-34.md`
- `docs/parity/native-code/x2/x2-pool-fa37-28.md`
- `docs/parity/native-code/x2/x2-shared-29ae4b.md`
- `docs/parity/native-code/x2/x2-shared-08df87.md`
- `docs/bosses/X2.md`
- `XSharp.Bosses.X2/Module.cs`
- `docs/parity/native-code/x2/x2-actor-64.md`
- `docs/parity/native-code/x2/x2-actor-hanged-reploid.md`
- `XSharp.Enemies.X2/X2DebrisMotion.cs`
- `XSharp.Enemies.X2/X2EnemyDebris.cs`
- `tools/parity/test_x2_bank29_weapon.py`

## Open questions

- Low bits of +$2B choose horizontal offsets +32, -32 or zero with bit zero taking priority. Bits two and three independently choose +32, -32 or zero on Y. All 16 flag combinations are tested, including unsigned word wrap and retained fractional bytes. A linear floor and side combination submits two groups even when only seven records can be used. The arc route submits one group in this case.
- The first stage 09 wall at visit 316 uses (2655,78) and flag two. A separate capacity test repeats that geometry with seed $7666 and six, two or zero available slots. The producer leaves the seed unchanged. The consumer ends with $6E54 after five admissions, $8A01 after two or $7666 after none. With five admissions the first horizontal and upward speeds are (-640,+1408). Slot order determines the assigned draws. The active arc and linear trial records 31 individual impacts through visit 1000 with five admissions apiece.
- X2EnemyDebris.InitializeNative forwards its subtype to X2DebrisMotion.Initialize. That helper's accepted ranges exclude $9D. The native effect takes the ID $37 table rooted at $06:ED34 and uses group $72 in this case. Preserve the separate table choice, the late RNG timing and the two integer-only coordinate stores. The tests make no claim about visual output or a playable managed Violen.
