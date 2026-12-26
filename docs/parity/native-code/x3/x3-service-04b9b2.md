# X3 — Family zero linked-record setup and relative group loops

X3 retains a reader at $04:B9B2 (file $0239B2) and an initializer at $04:B9DC (file $0239DC). Both expect a long return address, native mode, binary arithmetic and valid WRAM references. The comparison uses DBR $06, D on a controller, byte widths and indices kept within family zero. The 214 bytes starting at $04:B9B2 differ from X2 $08:C6DB only at five operand bytes for the two bank selections and the directory address. The $02:C741 table and its 38 programs are byte-identical to X2 $08:85DF through the last redirect. X2 has known Gigantic Mechaniloid CF-0 callers. Scanning both mirrors of X3 for the two direct JSL encodings found none. The X3 calls are controlled tests of the local interface. No stage, enemy or live schedule is assigned to this copy.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Controller | +$10 | 1 | Initial byte displacement in the link list. | `04:B9C0`, `04:B9E6` |
| Controller | +$12 | 1 | Constant added to the third byte of each row. | `04:BA53` |
| Controller | +$13 | 1 | Remaining updates. Only the decrement to zero decodes another header. | `04:B9B8`, `04:BA15` |
| Controller | +$14 | 2 | Bank-two pointer after the loaded group. On redirect the base is the address of the relative word. | `04:B9C8`, `04:B9D2`, `04:B9D8`, `04:BA0F`, `04:BA29`, `04:BA75` |
| Controller | +$16 | 1 | Family, verified only for zero. | `04:B9EE` |
| Controller | +$19 | 1 | Tag, also copied to child +$19. | `04:BA25`, `04:BA39`, `04:BA3B` |
| Low WRAM | $0000 | 2 | Rows left. The code enters before checking this counter. | `04:BA1D`, `04:BA20`, `04:BA80` |
| Low WRAM | $000C | 2 | Current list displacement. | `04:B9C2`, `04:B9EB`, `04:BA2F`, `04:BA7D` |
| Low WRAM | $000E | 2 | Unmasked incoming selector. | `04:B9E3`, `04:BA03` |
| Bank $7F | $BE00 + X | 2 | Link to an existing low WRAM record. | `04:BA32` |
| Bank $02 | $C741 | 76 | Near displacements for 38 selectors. They need not increase with the selector. | `04:BA0B`, `04:BA0D` |
| Child | +$10 | 3 | Row bytes zero, three and adjusted two in destination order. | `04:BA40`, `04:BA5B`, `04:BA55` |
| Child | +$17 | 1 | Preserved on row byte one equal to $FF. | `04:BA48`, `04:BA4C` |
| Child | +$1A | 4 | Two words at row offsets four and six. | `04:BA6E`, `04:BA77` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `04:B9F6` | `3F C7 02` | encoded | `02:C73F` | `04:B9F5` | Directory, family zero. |
| `02:C73F` | `41 C7` | `02` | `02:C741` | `04:B9F5` | Near address of the first selector displacement. |
| `04:BA33` | `00 BE 7F` | encoded | `7F:BE00` | `04:BA32` | Link list in bank $7F. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 04:B9AF

Early exit, shared with the preceding service. The no-redirect branch enters with M16. PLB and PLP are independent of M.

```asm
; Source    M   X   Instruction       Interpretation
04:B9AF   8  16   PLB               ; Restore the caller bank, regardless of whether bank two was installed.
04:B9B0   8  16   PLP               ; Restore status and both original widths.
```

### 04:B9B1

The tested caller has byte widths after PLP.

```asm
; Source    M   X   Instruction       Interpretation
04:B9B1   8   8   RTL               ; Consume the long return address. A is not restored.
```

### 04:B9B2

Countdown before the next header. A nonzero countdown does not read the cursor.

```asm
; Source    M   X   Instruction       Interpretation
04:B9B2   8   8   PHP               ; Save all status bits.
04:B9B3   8   8   PHB               ; Save the incoming bank.
04:B9B4   8   8   SEP #$20          ; Use a byte decrement.
04:B9B6   8   8   REP #$10          ; Widen both indices.
04:B9B8   8  16   DEC $13           ; Remaining zero at entry wraps to 255.
04:B9BA   8  16   BNE $04:B9AF      ; A nonzero result exits via $B9AF. No link list access.
04:B9BC   8  16   LDA #$02          ; Select the stream bank.
04:B9BE   8  16   PHA               ; Push a byte.
04:B9BF   8  16   PLB               ; Absolute low addresses now use the bank-two WRAM mirror.
04:B9C0   8  16   LDA $10           ; Read the starting byte displacement.
04:B9C2   8  16   STA $000C         ; Store the low byte of the link cursor.
04:B9C5   8  16   STZ $000D         ; Zero-extend into the word at $000C.
04:B9C8   8  16   LDA ($14)         ; Inspect the duration at the current pointer.
04:B9CA   8  16   BNE $04:BA11      ; A positive duration transfers directly to the loader with M8.
04:B9CC   8  16   REP #$21          ; Widen A and clear carry for a relative destination.
04:B9CE  16  16   INC $14           ; Skip the zero marker.
04:B9D0  16  16   INC $14           ; Skip the padding byte, without examining its value.
04:B9D2  16  16   LDA ($14)         ; Read the displacement from its own address.
04:B9D4  16  16   BEQ $04:B9AF      ; A zero displacement returns with the cursor on the displacement. No new duration.
04:B9D6  16  16   ADC $14           ; Add the address of the displacement to its value modulo 65536.
04:B9D8  16  16   STA $14           ; Publish the new header address.
04:B9DA  16  16   BRA $04:BA11      ; Jump to the load without checking for another marker.
```

### 04:B9DC

Initialize the command selected by A low. Scratch addresses require a low WRAM mirror in the incoming bank.

```asm
; Source    M   X   Instruction       Interpretation
04:B9DC   8   8   PHP               ; Save the caller status.
04:B9DD   8   8   PHB               ; Save the data bank.
04:B9DE   8   8   REP #$30          ; Widen A, X and Y.
04:B9E0  16  16   STZ $000E         ; Clear a word that is immediately overwritten.
04:B9E3  16  16   STA $000E         ; Keep both halves of A in scratch.
04:B9E6  16  16   LDA $10           ; Read the first list displacement and its neighbor.
04:B9E8  16  16   AND #$00FF        ; Only the low byte enters the list calculation.
04:B9EB  16  16   STA $000C         ; Initialize the byte cursor without scaling.
04:B9EE  16  16   LDA $16           ; Read the family byte and its neighbor.
04:B9F0  16  16   AND #$00FF        ; Ignore the high byte.
04:B9F3  16  16   ASL A             ; Scale the family number to a word offset.
04:B9F4  16  16   TAX               ; Use X16 for the directory.
04:B9F5  16  16   LDA $02C73F,X     ; Long address of the root word. Only index zero has been established.
04:B9F9  16  16   STA $14           ; Store the near base in the controller.
04:B9FB  16  16   SEP #$20          ; Use byte A to install a bank.
04:B9FD   8  16   LDA #$02          ; Select bank two.
04:B9FF   8  16   PHA               ; Push the byte.
04:BA00   8  16   PLB               ; DBR becomes $02.
04:BA01   8  16   REP #$20          ; Restore word A.
04:BA03  16  16   LDA $000E         ; Reload the saved selector from mirrored scratch.
04:BA06  16  16   AND #$00FF        ; Discard the hidden input byte.
04:BA09  16  16   ASL A             ; Double it. The preceding mask ensures C clears.
04:BA0A  16  16   TAY               ; Transfer the byte offset to Y.
04:BA0B  16  16   LDA ($14),Y       ; Load a word relative to the base. No instruction has changed C.
04:BA0D  16  16   ADC $14           ; Compute the selected header address. Carry from the sum is discarded.
04:BA0F  16  16   STA $14           ; Publish the initial header in +$14.
```

### 04:BA11

Common header, normalized by SEP even when arriving directly from the M8 countdown branch.

```asm
; Source    M   X   Instruction       Interpretation
04:BA11  16  16   SEP #$20          ; Narrow A. Keep 16-bit indices.
04:BA13   8  16   LDA ($14)         ; Read duration.
04:BA15   8  16   STA $13           ; Replace the countdown for this visit.
04:BA17   8  16   LDY #$0001        ; Index the second byte.
04:BA1A   8  16   LDA ($14),Y       ; Load the row count.
04:BA1C   8  16   INY               ; Index the third byte.
04:BA1D   8  16   STA $0000         ; Store the count in absolute scratch.
04:BA20   8  16   STZ $0001         ; Zero-extend the count. The loop assumes a positive value.
04:BA23   8  16   LDA ($14),Y       ; Read the tag.
04:BA25   8  16   STA $19           ; Publish it before any linked row writes.
04:BA27   8  16   REP #$20          ; Widen the accumulator.
04:BA29  16  16   INC $14           ; Advance the cursor one byte.
04:BA2B  16  16   INC $14           ; Advance twice.
04:BA2D  16  16   INC $14           ; Skip the tag to point at the first payload row.
```

### 04:BA2F

Use a WRAM list of near addresses. On expiry all rows are written in increasing list order.

```asm
; Source    M   X   Instruction       Interpretation
04:BA2F  16  16   LDX $000C         ; Read the current link displacement.
04:BA32  16  16   LDA $7FBE00,X     ; Fetch a word from the fixed WRAM list.
04:BA36  16  16   TAX               ; Treat it as an existing record address. No allocation or liveness test.
04:BA37  16  16   SEP #$20          ; Use byte fields.
04:BA39   8  16   LDA $19           ; Read the header tag.
04:BA3B   8  16   STA $0019,X       ; Store a copy in every linked record.
04:BA3E   8  16   LDA ($14)         ; Read row byte zero.
04:BA40   8  16   STA $0010,X       ; Replace the child byte at +$10.
04:BA43   8  16   LDY #$0001        ; Begin indexing row operands.
04:BA46   8  16   LDA ($14),Y       ; Read row byte one.
04:BA48   8  16   CMP #$FF          ; Compare with the preserve sentinel.
04:BA4A   8  16   BEQ $04:BA4F      ; Skip only the +$17 write on equality.
04:BA4C   8  16   STA $0017,X       ; Every other value replaces +$17.
04:BA4F   8  16   INY               ; Advance the operand index.
04:BA50   8  16   LDA ($14),Y       ; Read the adjustment byte.
04:BA52   8  16   CLC               ; Ignore prior carry.
04:BA53   8  16   ADC $12           ; Add the controller base modulo 256.
04:BA55   8  16   STA $0012,X       ; Publish the adjusted result.
04:BA58   8  16   INY               ; Advance to row byte three.
04:BA59   8  16   LDA ($14),Y       ; Fetch the fourth byte.
04:BA5B   8  16   STA $0011,X       ; Store it at +$11.
04:BA5E   8  16   REP #$20          ; Use full words for the two remaining fields.
04:BA60  16  16   INC $14           ; Advance one byte.
04:BA62  16  16   INC $14           ; Advance twice.
04:BA64  16  16   INC $14           ; Advance three times.
04:BA66  16  16   INC $14           ; Point to row offset four.
04:BA68  16  16   LDA ($14)         ; Read the first word unmodified.
04:BA6A  16  16   INC $14           ; Advance its low byte.
04:BA6C  16  16   INC $14           ; Advance its high byte.
04:BA6E  16  16   STA $001A,X       ; Store at child +$1A.
04:BA71  16  16   LDA ($14)         ; Read the second word.
04:BA73  16  16   INC $14           ; Advance the cursor once.
04:BA75  16  16   INC $14           ; Advance to the next row or header.
04:BA77  16  16   STA $001C,X       ; Store at child +$1C.
04:BA7A  16  16   INC $000C         ; Increment link cursor.
04:BA7D  16  16   INC $000C         ; Finish the two-byte stride.
04:BA80  16  16   DEC $0000         ; Decrement the full scratch count.
04:BA83  16  16   BNE $04:BA2F      ; Loop if any rows remain.
04:BA85  16  16   PLB               ; Restore the caller bank. The final row word remains in A.
```

### 04:BA86

Last-row return.

```asm
; Source    M   X   Instruction       Interpretation
04:BA86  16  16   PLP               ; Restore the original flags and register widths. X and Y truncate for X8.
```

### 04:BA87

The tested caller entered with byte registers.

```asm
; Source    M   X   Instruction       Interpretation
04:BA87   8   8   RTL               ; Return long. D and stack depth are preserved. A, X and Y are outputs or scratch.
```

## Sources

- `docs/parity/native-code/x2/x2-shared-08c6db.md`
- `docs/parity/native-code/x2/x2-shared-08c705.md`
- `docs/parity/native-code/x2/x2-shared-08c861.md`
- `docs/parity/native-code/x2/x2-actor-0e.md`
- `docs/parity/native-code/x3/x3-actor-head-gunner-customer.md`
- `tools/parity/native_linked_roles.py`
- `tools/parity/test_native_linked_roles.py`
- `docs/parity/native-linked-roles/README.md`
- `XSharp.Bosses.X2/Module.cs`

## Open questions

- Compare timer zero, one and two. Check carry set before the setter, +$17 reuse when a row contains $FF, the wrapped addition and all 38 returns to the first header. The probe supplies links and does not test a scene allocator.
- XSharp.Bosses.X2/Module.cs does not explicitly register $0E. The lack of a direct X3 call does not exclude indirect paths. No automatic use in X3 follows from the shared data alone.
- Only the X2 role callers establish comparison bits. In X3 the meaning of the payload words and any consumer of the tags remain open.
