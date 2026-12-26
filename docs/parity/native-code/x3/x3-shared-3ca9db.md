# X3 — Hell Crusher copies just three attribute bits to each nonzero drill pointer

$3C:A9DB (headerless file offset $1E29DB). D is the owner, DBR=$06 supplies the low WRAM mirror, and callers use byte A and indices. Both pointers are checked independently. A nonzero word is accepted without validation of slot activity, class, alignment or owner. The helper uses absolute $0000 as temporary storage. Normal active, hit response and defeat all reach this copy. A lethal transition skips the copy on that visit.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Owner | +$11 | 1 | Current attributes. Only mask $0E propagates during the update. | `3C:A23A`, `3C:A9E6`, `3C:AA03` |
| Owner | +$37 | 1 | Response countdown after accepted positive damage. | `3C:A236` |
| Low WRAM | $0000 | 1 | Last extracted mask, left alone when both pointers are null. | `3C:A9EA`, `3C:A9F2`, `3C:AA07`, `3C:AA0F` |
| WRAM | $7F:CDC0 | 2 | Horizontal slot address. The hidden cleanup can overwrite only its low byte. | `3C:A928`, `3C:A9DD` |
| WRAM | $7F:CDC2 | 2 | Vertical slot address. | `3C:A92F`, `3C:A9FA` |
| Drill | +$11 | 1 | Old value masked with $F1, OR owner masked with $0E. | `3C:A901`, `3C:A9ED`, `3C:A9F5`, `3C:AA0A`, `3C:AA12` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `3C:A205` | `74 CB 04` | encoded | `04:CB74` | `3C:A204` | Weapon contact check. |
| `3C:A211` | `84 A8` | `3C` | `3C:A884` | `3C:A210` | Horizontal impact restraint. |
| `3C:A214` | `DB A9` | `3C` | `3C:A9DB` | `3C:A213` | Ordinary copy. |
| `3C:A23D` | `DB A9` | `3C` | `3C:A9DB` | `3C:A23C` | Hit copy. |
| `3C:A5BE` | `DB A9` | `3C` | `3C:A9DB` | `3C:A5BD` | Defeat copy. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 3C:A204

After the active body state.

```asm
; Source    M   X   Instruction       Interpretation
3C:A204   8   8   JSL $04CB74
3C:A208   8   8   BMI $3C:A217      ; N selects the defeat transition, bypassing both copy sites on this visit.
3C:A20A   8   8   BNE $3C:A22E      ; Nonzero selects the hit branch.
3C:A20C   8   8   JSL $04CB31
3C:A210   8   8   JSR $A884
3C:A213   8   8   JSR $A9DB         ; After ordinary contact and the wall-slide check, forward the current bits.
3C:A216   8   8   RTS
```

### 3C:A22E

Accepted hit branch.

```asm
; Source    M   X   Instruction       Interpretation
3C:A22E   8   8   LDA #$21
3C:A230   8   8   JSL $018000
3C:A234   8   8   LDA #$60          ; Load a 96-count response.
3C:A236   8   8   STA $37
3C:A238   8   8   LDA #$0E
3C:A23A   8   8   TRB $11           ; Clear bits 1 through 3 on the body first.
3C:A23C   8   8   JSR $A9DB         ; The drill copy therefore clears the same mask immediately.
3C:A23F   8   8   RTS
```

### 3C:A5BD

Defeat dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
3C:A5BD   8   8   JSR $A9DB         ; Run before checking +$3B, including each hidden visit.
```

### 3C:A8FB

Launcher before axis selection.

```asm
; Source    M   X   Instruction       Interpretation
3C:A8FB   8  16   LDA $38
3C:A8FD   8  16   AND #$0E          ; The initial attribute combines the saved masked value and the entire current attribute.
3C:A8FF   8  16   ORA $11
3C:A901   8  16   STA $0011,X
3C:A904   8  16   TYA
3C:A905   8  16   ASL A
3C:A906   8  16   STA $000B,X       ; Y zero selects horizontal and one selects vertical through +$0B=2.
```

### 3C:A91F

Horizontal pointer publication.

```asm
; Source    M   X   Instruction       Interpretation
3C:A91F  16  16   LDA $3E
3C:A921  16  16   STA $003E,X       ; Store owner DP with the projectile.
3C:A924  16  16   TYA
3C:A925  16  16   BNE $3C:A92E
3C:A927  16  16   TXA
3C:A928  16  16   STA $7FCDC0       ; X is the newly allocated slot word.
3C:A92C  16  16   BRA $3C:A933
```

### 3C:A92E

Vertical publication and common exit.

```asm
; Source    M   X   Instruction       Interpretation
3C:A92E  16  16   TXA
3C:A92F  16  16   STA $7FCDC2       ; Separate word immediately after the horizontal slot.
3C:A933  16  16   SEP #$30
3C:A935   8   8   LDA #$00          ; A low and Z indicate success. A failed allocation jumps directly to $A937.
3C:A937   8   8   SEP #$10
3C:A939   8   8   RTS
```

### 3C:A9DB

Horizontal merge.

```asm
; Source    M   X   Instruction       Interpretation
3C:A9DB   8   8   REP #$30
3C:A9DD  16  16   LDA $7FCDC0       ; Read the complete slot pointer before the null check.
3C:A9E1  16  16   BEQ $3C:A9FA
3C:A9E3  16  16   TAX
3C:A9E4  16  16   SEP #$20
3C:A9E6   8  16   LDA $11
3C:A9E8   8  16   AND #$0E          ; Extract palette bits from the direct-page owner.
3C:A9EA   8  16   STA $0000         ; Absolute WRAM scratch. The owner header remains intact.
3C:A9ED   8  16   LDA $0011,X
3C:A9F0   8  16   AND #$F1          ; Preserve high nibble and bit zero of the destination.
3C:A9F2   8  16   ORA $0000
3C:A9F5   8  16   STA $0011,X       ; Update the attribute byte even if the slot header is zero.
3C:A9F8   8  16   REP #$20
```

### 3C:A9FA

Vertical test.

```asm
; Source    M   X   Instruction       Interpretation
3C:A9FA  16  16   LDA $7FCDC2       ; Both incoming paths use word A. A zero word leaves A=0 and Z set at exit.
3C:A9FE  16  16   BEQ $3C:AA15
```

### 3C:AA00

Vertical merge and common exit.

```asm
; Source    M   X   Instruction       Interpretation
3C:AA00  16  16   TAX
3C:AA01  16  16   SEP #$20
3C:AA03   8  16   LDA $11           ; Reload the owner instead of sharing the previous extracted value.
3C:AA05   8  16   AND #$0E
3C:AA07   8  16   STA $0000
3C:AA0A   8  16   LDA $0011,X
3C:AA0D   8  16   AND #$F1
3C:AA0F   8  16   ORA $0000
3C:AA12   8  16   STA $0011,X       ; A low, N and Z describe this merged value. B retains the high byte of the vertical slot address.
3C:AA15   8  16   SEP #$30          ; Restore byte widths. X low is the last nonzero slot low byte or the original X. Y, C and V are unchanged.
3C:AA17   8   8   RTS
```

## Sources

- `docs/parity/native-code/x3/x3-actor-hell-crusher.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/enemies/native/review/X3-HellCrusher.md`
- `XSharp.Enemies.X3/Enemies/Functional/HellCrusher.cs`
- `XSharp.Enemies.X3/Enemies/Functional/HellCrusherPart.cs`
- `XSharp.Enemies.X3/Enemies/Functional/HellCrusherDrill.cs`

## Open questions

- Regression. test_x3_hell_crusher.py exercises all four null combinations, including two inactive headers. Owner $27 converts $99 to $97 and $D0 to $D6. Absent pointers skip stores. A vertical launch at visit 34 followed by a side launch at 136 produces pointers $1318 and $1358 concurrently, with the side pointer clearing first.
- XSharp. HellCrusherPart follows the owner palette. HellCrusherDrill sets its initial palette during creation, but OnThink has no corresponding mask copy. Verify palette changes after damage on both live drills. On the next projectile sweep $39:B3F3 first ORs the saved +$10 into +$11. The probe shows $21 becoming $29 with saved $29 before owner retirement. Actual palette colors and visible duration require separate checks.
- Separate horizontal check. The existing actor note decodes the side path. With stationary body X=4240, arm X=4238, launch X=4223 and zero fraction, the first five link requests occur on active visits 1/7/13/19/26 after initialization. With 40, 4, 1 and 0 free effects, signal 2 arrives on visits 162,151,85,64 respectively. Initial fraction $FF with room for all links instead gives 161. The engine drill uses a fixed separation guard and omits these link requests.
