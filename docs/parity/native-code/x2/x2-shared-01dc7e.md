# X2 — Sub-tank descriptor selected after every outer phase

Entry `$01:DC7E` at file offset `$00DC7E` in the unheadered image. The item dispatcher at $01:DA9E executes this local call at $01:DAA3 even if the selected phase released the slot. D points to a 48-byte item. A must be a byte, DBR=$06 resolves the selected word, and X is widened for the pointer store. With +$28 zero the routine writes $E357, a centered rectangle with half extents six and eight. Any nonzero value selects $E282, half extents sixteen and six. The following contact test uses the previously selected descriptor. An ownership rejection or terminal phase can leave this word nonzero in an inactive record.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Sub-tank at D | +$01 | 1 | Outer phase zero, two or four. | `01:DA9E`, `01:DABB` |
| Sub-tank at D | +$02 | 2 | Active state and substate. Contact selects six and zero. | `01:DBDF`, `01:DBE1` |
| Sub-tank at D | +$11 | 1 | Initial attribute assembled before admission. | `01:DAD6`, `01:DADE` |
| Sub-tank at D | +$18 | 1 | First cleared and then assigned from $7F:828C. | `01:DABF`, `01:DAC9`, `01:DACD` |
| Sub-tank at D | +$20 | 2 | Rectangle pointer in the ordinary data bank, replaced even after cleanup. | `01:DC87`, `01:DC8E`, `01:DBD7` |
| Sub-tank at D | +$28 | 1 | Any nonzero value selects the attached rectangle. | `01:DAC1`, `01:DC80` |
| Low WRAM | $1F4F | 1 | Contact sets six. Phase four clears it. | `01:DBE3`, `01:DC76` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `01:DAA7` | `AD DA` | `01` | `01:DAAD` | `01:DAA0` | Initial ownership test. |
| `01:DAA9` | `EF DA` | `01` | `01:DAEF` | `01:DAA0` | Active item dispatcher. |
| `01:DAAB` | `76 DC` | `01` | `01:DC76` | `01:DAA0` | Release and clear the global controller. |
| `01:DC85` | `82 E2` | `06` | `06:E282` | `01:DC84` | Bank-six attached rectangle, centered with half extents 16 and 6. |
| `01:DC8C` | `57 E3` | `06` | `06:E357` | `01:DC8B` | Bank-six ordinary rectangle, centered with half extents 6 and 8. |
| `01:DAA4` | `7E DC` | `01` | `01:DC7E` | `01:DAA3` | Refresh +$20 after the selected phase returns. |
| `01:DAB5` | `5C DB 00` | encoded | `00:DB5C` | `01:DAB4` | Clear the live header. The caller still invokes $DC7E. |
| `01:DAE1` | `59 D8 00` | encoded | `00:D859` | `01:DAE0` | Test camera admission before the new descriptor is posted. |
| `01:DAEB` | `90 C6 08` | encoded | `08:C690` | `01:DAEA` | Assign animation zero. Control returns to the shared descriptor update. |
| `01:DC7A` | `5C DB 00` | encoded | `00:DB5C` | `01:DC79` | Retire this slot and return before the descriptor call. |
| `01:DBD8` | `0B D4 01` | encoded | `01:D40B` | `01:DBD7` | Apply player gates, then test the current descriptor through $08:D865. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 01:DA9E

Existing outer dispatcher and the unconditional post-phase call.

```asm
; Source    M   X   Instruction       Interpretation
01:DA9E   8   8   LDX $01           ; Read the outer phase in byte X.
01:DAA0   8   8   JSR ($DAA7,X)     ; Call one of three bank-one destinations.
01:DAA3   8   8   JSR $DC7E         ; Refresh +$20 after the selected phase returns.
01:DAA6   8   8   RTL               ; Return long without restoring the old pointer.
```

### 01:DAAD

Duplicate branch from the existing ownership survey.

```asm
; Source    M   X   Instruction       Interpretation
01:DAAD   8   8   LDA $1FD0
01:DAB0   8   8   AND $0B           ; Intersect the item mask with the ownership byte.
01:DAB2   8   8   BEQ $01:DAB9      ; A new item enters setup.
01:DAB4   8   8   JSL $00DB5C       ; Clear the live header. The caller still invokes $DC7E.
01:DAB8   8   8   RTS
```

### 01:DAB9

Initial setup specifies which descriptor will be selected on return.

```asm
; Source    M   X   Instruction       Interpretation
01:DAB9   8   8   LDA #$02
01:DABB   8   8   STA $01           ; Select phase two.
01:DABD   8   8   STZ $12
01:DABF   8   8   STZ $18
01:DAC1   8   8   STZ $28           ; Force the first descriptor to the ordinary item rectangle.
01:DAC3   8   8   LDA #$FF
01:DAC5   8   8   STA $26
01:DAC7   8   8   STA $2F           ; Initialize both local countdown bytes to $FF.
01:DAC9   8   8   LDA $7F828C
01:DACD   8   8   STA $18           ; Replace the earlier +$18 clear with the bank-$7F source.
01:DACF   8   8   LDA $09E9
01:DAD2   8   8   AND #$30
01:DAD4   8   8   ORA #$04
01:DAD6   8   8   STA $11           ; Use bits four and five of the player attribute and add bit two.
01:DAD8   8   8   LDA $7F838C
01:DADC   8   8   AND #$01
01:DADE   8   8   TSB $11           ; Merge the low bit of the second bank-$7F input.
01:DAE0   8   8   JSL $00D859       ; Test camera admission before the new descriptor is posted.
01:DAE4   8   8   LDA #$96
01:DAE6   8   8   STA $16           ; Select sheet $96.
01:DAE8   8   8   LDA #$00
01:DAEA   8   8   JSL $08C690       ; Assign animation zero. Control returns to the shared descriptor update.
01:DAEE   8   8   RTS
```

### 01:DC76

Existing final phase.

```asm
; Source    M   X   Instruction       Interpretation
01:DC76   8   8   STZ $1F4F         ; Clear the item controller.
01:DC79   8   8   JSL $00DB5C       ; Retire this slot and return before the descriptor call.
01:DC7D   8   8   RTS
```

### 01:DC7E

Any nonzero attachment flag.

```asm
; Source    M   X   Instruction       Interpretation
01:DC7E   8   8   REP #$10          ; Select word indexes without changing A width.
01:DC80   8  16   LDA $28           ; Read exactly one byte under D.
01:DC82   8  16   BEQ $01:DC8B      ; Zero selects the default descriptor.
01:DC84   8  16   LDX #$E282
01:DC87   8  16   STX $20           ; Store the same pointer used by attached recovery items.
01:DC89   8  16   BRA $01:DC90      ; Leave the zero case untouched.
```

### 01:DC8B

Ordinary descriptor and common return.

```asm
; Source    M   X   Instruction       Interpretation
01:DC8B   8  16   LDX #$E357        ; Select the centered sub-tank rectangle.
01:DC8E   8  16   STX $20           ; Store low byte and high byte.
01:DC90   8  16   SEP #$10          ; Narrow both indexes, discarding their high bytes.
01:DC92   8   8   RTS               ; A still holds the flag. N set and Z clear follow either word LDX. C and V are unchanged.
```

### 01:DBD7

Existing contact route on a subsequent visit.

```asm
; Source    M   X   Instruction       Interpretation
01:DBD7   8   8   JSL $01D40B       ; Apply player gates, then test the current descriptor through $08:D865.
01:DBDB   8   8   BEQ $01:DBE6      ; A miss bypasses the acquisition transition.
01:DBDD   8   8   LDA #$06
01:DBDF   8   8   STA $02
01:DBE1   8   8   STZ $03
01:DBE3   8   8   STA $1F4F         ; A hit posts six to both local state and global controller.
```

## Sources

- `docs/parity/native-code/x2/x2-sub-tanks.md`
- `docs/parity/native-code/x2/x2-life-cycle.md`
- `docs/parity/native-code/x2/x2-shared-01d3ed.md`
- `docs/parity/native-code/x2/x2-service-08d865.md`
- `XSharp/Engine/Entities/Items/Item.cs`
- `XSharp/Engine/Entities/Items/SubTankItem.cs`
- `tools/parity/test_x2_banks01_03.py`

## Open questions

- Item.GetHitbox specifies half extents 16 and 6 for a live collection carrier. The ordinary SubTankItem path delegates to its inherited box. Verify the actual default bounds and carrier lifetime against the native six-by-eight half extents and raw +$28 test. The descriptor branch alone does not establish which pickup types can acquire a carrier.
- Probe all 256 attachment bytes and run the ordinary, already-owned and released branches. Follow descriptor selection with $01:DBD7 against a synthetic point on both inclusive corners and one pixel beyond each axis. Zero effective player health and the $1F1D inhibit byte block the contact call.
- Initialization clears +$28 before descriptor selection. Duplicate and phase-four cleanup leave +$28 unchanged in these tests. Check reuse and the first live contact after a transition to establish whether a stale pointer can influence gameplay.
