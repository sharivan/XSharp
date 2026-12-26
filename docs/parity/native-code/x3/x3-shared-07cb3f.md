# X3 — Ganseki Mine destruction, four orientation draws and the fifth slot

$07:CB3F (headerless file offset $03CB3F). Both short calls enter with D on mine $1B, DBR=$06 and byte registers. Four calls to $02:D96D each consume a draw before testing capacity. They select rows 7, 8, 9 and 9. Then $04:D6E0 sends command $23 and attempts one centered effect in the same pool. With four free slots all fragments can succeed while this last request fails. C at RTS reports the fourth fragment only. Destructive removal subsequently rolls row six. The lethal placed-drop path waits 120 visits instead.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Mine at D | +$0A | 2 | ID $1B indexes the selector row. Subtype $02 has a distinct lethal path. | `02:D97E`, `07:C893` |
| Mine at D | +$12 | 1 | Source of each fragment priority. | `02:D98C`, `02:D98E`, `02:D9E5` |
| Low WRAM | $0000 | 2 | Parent priority and random orientation mask during each fragment call. Replaced by center X. | `02:D98E`, `02:D997`, `04:D6EB` |
| Low WRAM | $0002 | 2 | Column, then selector and ID, then a possible slot pointer. Finally center Y. | `02:D97B`, `02:D9C5`, `02:D9CA`, `04:D6F0` |
| Low WRAM | $0004 | 2 | Saved subtype bit seven, then $0508 for the center. | `02:D974`, `02:D9A3`, `04:D6F6` |
| Low WRAM | $09D6 | 2 | Random state. Four orientation draws, then one more for the removal-only pickup roll. | `04:BE38`, `04:BE43`, `04:BE4A`, `04:D5EA` |
| Bank $06 | $A70B | 4 | Mine selector row 7, 8, 9, 9. Array index is 4 × ID + column at $A69F. | `02:D986`, `02:D99A` |
| Bank $06 | $B4A3 | 8 | Row-six weights in decimal 160, 0, 0, 0, 0, 96, 0, 0. | `04:D5F0` |
| Fragment at X | +$11 | 1 | Parent byte XOR new random low byte masked to $C0. | `02:D995`, `02:D9F9`, `02:D9FB` |
| Center at X | +$0A | 2 | ID two with subtype five. | `04:D6BE`, `04:D6CA` |
| Center at X | +$16 | 1 | Group eight. +$18 is cleared. | `04:D6C4`, `04:D6CD` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `07:C89F` | `3F CB` | `07` | `07:CB3F` | `07:C89E` | Placed drop. |
| `07:C8BD` | `3F CB` | `07` | `07:CB3F` | `07:C8BC` | Destructive removal. |
| `07:C8C2` | `E5 D5 04` | encoded | `04:D5E5` | `07:C8C1` | Pickup row six. |
| `07:CB4C` | `6D D9 02` | encoded | `02:D96D` | `07:CB4B` | Column zero. |
| `07:CB52` | `6D D9 02` | encoded | `02:D96D` | `07:CB51` | Column one. |
| `07:CB58` | `6D D9 02` | encoded | `02:D96D` | `07:CB57` | Column two. |
| `07:CB5E` | `6D D9 02` | encoded | `02:D96D` | `07:CB5D` | Column three. |
| `07:CB62` | `E0 D6 04` | encoded | `04:D6E0` | `07:CB61` | Command and center. |
| `02:D992` | `35 BE 04` | encoded | `04:BE35` | `02:D991` | Orientation draw. |
| `02:D9CE` | `59 D8 02` | encoded | `02:D859` | `02:D9CD` | Fragment scan. |
| `04:D6E4` | `00 80 01` | encoded | `01:8000` | `04:D6E3` | Command service. |
| `04:D6B4` | `59 D8 02` | encoded | `02:D859` | `04:D6B3` | Center scan. |
| `04:D5EB` | `35 BE 04` | encoded | `04:BE35` | `04:D5EA` | Pickup draw. |
| `04:D620` | `50 D6` | `04` | `04:D650` | `04:D61F` | Item request. |
| `04:D651` | `3F D8 02` | encoded | `02:D83F` | `04:D650` | Pickup scan. |
| `04:D5FD` | `25 D6` | `04` | `04:D625` | `04:D5FA` | Row six below 160. |
| `04:D607` | `1F D6` | `04` | `04:D61F` | `04:D5FA` | Row six at or above 160. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 07:CB3F

Mine destruction burst.

```asm
; Source    M   X   Instruction       Interpretation
07:CB3F   8   8   LDA #$02
07:CB41   8   8   STA $0000         ; Initial two is overwritten by parent priority at $02:D98E.
07:CB44   8   8   LDA #$2B
07:CB46   8   8   STA $0001         ; Initial $2B is overwritten at $02:D997. The factory supplies ID $2B separately.
07:CB49   8   8   LDA #$00
07:CB4B   8   8   JSL $02D96D       ; First orientation draw and lookup.
07:CB4F   8   8   LDA #$01
07:CB51   8   8   JSL $02D96D       ; Second lookup irrespective of prior carry.
07:CB55   8   8   LDA #$02
07:CB57   8   8   JSL $02D96D       ; Third lookup.
07:CB5B   8   8   LDA #$03
07:CB5D   8   8   JSL $02D96D       ; Fourth lookup repeats the third selector but draws a new orientation.
07:CB61   8   8   JSL $04D6E0       ; Command and independent centered request, even when the four scans all failed.
07:CB65   8   8   RTS               ; Final flags come from the fourth selector call. N=Z=0 from LDA #$03, V inherited. Y, D and DBR survive.
```

### 07:C893

Lethal placed drop versus other placements.

```asm
; Source    M   X   Instruction       Interpretation
07:C893   8   8   LDA $0B
07:C895   8   8   CMP #$02          ; Compare the full subtype, so $82 is distinct.
07:C897   8   8   BEQ $07:C89E
07:C899   8   8   LDA #$04
07:C89B   8   8   STA $01           ; Other lethal placements enter removal mode.
07:C89D   8   8   RTS
```

### 07:C89E

Lethal placed drop.

```asm
; Source    M   X   Instruction       Interpretation
07:C89E   8   8   JSR $CB3F         ; Exact $02 requests the burst before waiting.
07:C8A1   8   8   LDA #$78
07:C8A3   8   8   STA $36           ; Store 120. The live-area exit can enter at $07:C8A1 without a burst.
07:C8A5   8   8   LDA #$0C
07:C8A7   8   8   STA $02           ; Enter the hidden replacement state.
07:C8A9   8   8   RTS
```

### 07:C8B8

Removal mode.

```asm
; Source    M   X   Instruction       Interpretation
07:C8B8   8   8   LDA $02
07:C8BA   8   8   BNE $07:C8C5      ; A nonzero substate suppresses both shatter and drop.
07:C8BC   8   8   JSR $CB3F         ; Only the zero substate requests the full burst.
07:C8BF   8   8   LDA #$06
07:C8C1   8   8   JSL $04D5E5       ; Row six follows all five attempts and precedes child initialization.
07:C8C5   8   8   JSL $02D928       ; Release the original slot.
07:C8C9   8   8   RTS
```

### 02:D96D

Indexed shatter request.

```asm
; Source    M   X   Instruction       Interpretation
02:D96D   8   8   PHP               ; The successful lookup joins the direct factory after its PHP.
02:D96E   8   8   REP #$30
02:D970  16  16   TAX
02:D971  16  16   AND #$0080        ; Retain selector bit seven, zero for all four calls here.
02:D974  16  16   STA $0004
02:D977  16  16   TXA
02:D978  16  16   AND #$0003        ; Only the low two bits select a column.
02:D97B  16  16   STA $0002
02:D97E  16  16   LDA $0A
02:D980  16  16   AND #$00FF        ; Use parent ID only, excluding subtype.
02:D983  16  16   ASL A
02:D984  16  16   ASL A
02:D985  16  16   CLC
02:D986  16  16   ADC $0002         ; For ID $1B this yields offsets $6C through $6F.
02:D989  16  16   TAX
02:D98A  16  16   SEP #$20
02:D98C   8  16   LDA $12
02:D98E   8  16   STA $0000         ; Parent priority replaces the caller’s literal two.
02:D991   8  16   JSL $04BE35       ; Consume the draw before even reading the table value.
02:D995   8  16   AND #$C0
02:D997   8  16   STA $0001         ; The top two bits of the new low byte are an XOR mask.
02:D99A   8  16   LDA $06A69F,X     ; Explicit long read from $06:A70B through $06:A70E. Values 7, 8, 9, 9 all pass.
02:D99E   8  16   BPL $02:D9A3
02:D9A0   8  16   PLP               ; Other rows with bit seven set exit before the slot search.
```

### 02:D9A1

Negative table byte for a byte-register caller.

```asm
; Source    M   X   Instruction       Interpretation
02:D9A1   8   8   SEC               ; Set C and return after the draw.
02:D9A2   8   8   RTL
```

### 02:D9A3

Admitted table value.

```asm
; Source    M   X   Instruction       Interpretation
02:D9A3   8  16   ORA $0004         ; OR with the saved high bit.
02:D9A6   8  16   BRA $02:D9C1      ; Join the factory without pushing P again.
```

### 02:D9C1

Common writes also used by the direct landing request.

```asm
; Source    M   X   Instruction       Interpretation
02:D9C1   8  16   SEP #$20
02:D9C3   8  16   REP #$10
02:D9C5   8  16   STA $0002
02:D9C8   8  16   LDA #$2B
02:D9CA   8  16   STA $0003         ; Supply ID $2B.
02:D9CD   8  16   JSL $02D859
02:D9D1   8  16   BNE $02:DA18      ; On a full pool restore P and set carry at $02:DA18.
02:D9D3   8  16   LDA #$01
02:D9D5   8  16   STA $0000,X
02:D9D8   8  16   LDA $16
02:D9DA   8  16   STA $0016,X       ; Group $32 gives initial frame numbers 11, 12, 13 and 13 for these selectors.
02:D9DD   8  16   LDA $18
02:D9DF   8  16   STA $0018,X
02:D9E2   8  16   LDA $0000
02:D9E5   8  16   STA $0012,X       ; Copy the actual priority.
02:D9E8   8  16   LDA $0003
02:D9EB   8  16   STA $000A,X
02:D9EE   8  16   LDA $0002
02:D9F1   8  16   STA $000B,X       ; Store the looked-up selector.
02:D9F4   8  16   LDA $0001
02:D9F7   8  16   AND #$C0
02:D9F9   8  16   EOR $11           ; XOR the parent byte with the orientation mask. The common tail then copies integer positions and returns C clear.
02:D9FB   8  16   STA $0011,X
```

### 04:BE35

Shared random update with word seed s.

```asm
; Source    M   X   Instruction       Interpretation
04:BE35   8  16   PHP
04:BE36   8  16   REP #$20
04:BE38  16  16   LDA $09D6
04:BE3B  16  16   ASL A
04:BE3C  16  16   CLC
04:BE3D  16  16   ADC $09D6         ; Compute 3s modulo 65536.
04:BE40  16  16   XBA
04:BE41  16  16   SEP #$20
04:BE43   8  16   STA $09D7         ; Store the new high byte h.
04:BE46   8  16   CLC
04:BE47   8  16   ADC $09D6         ; Add h to the original low byte modulo 256.
04:BE4A   8  16   STA $09D6         ; The new low byte is also low A on return.
04:BE4D   8  16   PLP               ; Restore the status from before the update.
```

### 04:BE4E

Return to orientation selection.

```asm
; Source    M   X   Instruction       Interpretation
04:BE4E   8  16   RTL               ; Preserve the index into the table.
```

### 04:D6E0

Independent center request.

```asm
; Source    M   X   Instruction       Interpretation
04:D6E0   8   8   PHP               ; Save status including carry from the fourth fragment.
04:D6E1   8   8   LDA #$23
04:D6E3   8   8   JSL $018000       ; Submit command $23 first.
04:D6E7   8   8   REP #$20
04:D6E9  16   8   LDA $05
04:D6EB  16   8   STA $0000         ; Replace scratch with parent X.
04:D6EE  16   8   LDA $08
04:D6F0  16   8   STA $0002         ; Replace the last fragment result with Y.
04:D6F3  16   8   LDA #$0508
04:D6F6  16   8   STA $0004         ; Two bytes, group eight and subtype five.
04:D6F9  16   8   BRA $04:D6AF      ; Join the centered effect allocator.
```

### 04:D6AF

Fifth scan shares capacity with fragments.

```asm
; Source    M   X   Instruction       Interpretation
04:D6AF  16   8   REP #$10
04:D6B1  16  16   SEP #$20
04:D6B3   8  16   JSL $02D859       ; Restart at slot zero.
04:D6B7   8  16   BNE $04:D6DE      ; On exhaustion jump to PLP with M8/X16. No slot writes.
04:D6B9   8  16   INC $0000,X
04:D6BC   8  16   LDA #$02
04:D6BE   8  16   STA $000A,X       ; Center effect ID two.
04:D6C1   8  16   LDA $0004
04:D6C4   8  16   STA $0016,X       ; Group eight.
04:D6C7   8  16   LDA $0005
04:D6CA   8  16   STA $000B,X       ; Subtype five.
04:D6CD   8  16   STZ $0018,X
04:D6D0   8  16   REP #$20
04:D6D2  16  16   LDA $0000
04:D6D5  16  16   STA $0005,X
04:D6D8  16  16   LDA $0002
04:D6DB  16  16   STA $0008,X       ; Store center Y as a word.
04:D6DE  16  16   PLP               ; On success arrive M16/X16. Either way restore the status saved at $04:D6E0.
```

### 04:D6DF

Return to $07:CB65.

```asm
; Source    M   X   Instruction       Interpretation
04:D6DF   8   8   RTL               ; Success leaves B:A equal to parent integer Y and low X from the child address. Failure leaves A=1 and X=$18.
```

### 04:D5E5

Row six on the non-silent removal path.

```asm
; Source    M   X   Instruction       Interpretation
04:D5E5   8   8   ASL A
04:D5E6   8   8   ASL A
04:D5E7   8   8   ASL A
04:D5E8   8   8   DEC A
04:D5E9   8   8   TAX               ; X=$2F before the first bucket.
04:D5EA   8   8   JSL $04BE35       ; Fifth draw on this path, independent of how many effects succeeded.
04:D5EE   8   8   INX
04:D5EF   8   8   SEC
04:D5F0   8   8   SBC $B473,X       ; Subtract successive unsigned weights, beginning at $06:B4A3.
04:D5F3   8   8   BCS $04:D5EE      ; A draw of 159 takes the first bucket. A draw of 160 passes four empty buckets before the sixth.
04:D5F5   8   8   TXA
04:D5F6   8   8   AND #$07
04:D5F8   8   8   ASL A
04:D5F9   8   8   TAX
04:D5FA   8   8   JMP ($D5FD,X)     ; Dispatch by twice the chosen column.
```

### 04:D625

Column zero.

```asm
; Source    M   X   Instruction       Interpretation
04:D625   8   8   RTL               ; No pickup request.
```

### 04:D61F

Column five.

```asm
; Source    M   X   Instruction       Interpretation
04:D61F   8   8   JMP $D650         ; Join the ID four pickup request.
```

### 04:D650

Separate $1518 pool.

```asm
; Source    M   X   Instruction       Interpretation
04:D650   8   8   JSL $02D83F       ; Scan for a free pickup slot.
```

### 04:D654

Scan returns with wide indexes.

```asm
; Source    M   X   Instruction       Interpretation
04:D654   8  16   BNE $04:D66C      ; No vacancy also returns without an item.
04:D656   8  16   INC $0000,X
04:D659   8  16   LDA #$04
04:D65B   8  16   STA $000A,X       ; Request ID four.
04:D65E   8  16   REP #$20
04:D660  16  16   LDA $05
04:D662  16  16   STA $0005,X
04:D665  16  16   LDA $08
04:D667  16  16   STA $0008,X
04:D66A  16  16   SEP #$20
04:D66C   8  16   SEP #$10          ; On either path restore byte indexes.
04:D66E   8   8   RTL
```

## Sources

- `docs/parity/native-code/x3/x3-actor-ganseki-carrier.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-actor-mud-pourer.md`
- `docs/parity/native-code/x3/x3-actor-hamma-hamma.md`
- `docs/parity/native-code/x3/x3-pool-f527-02.md`
- `docs/enemies/native/review/X3-GansekiMine.md`
- `XSharp.Enemies.X3/Enemies/Functional/GansekiMine.cs`
- `XSharp.Enemies.X3/Enemies/Functional/GansekiMineEffects.cs`
- `XSharp.Enemies.X3/Enemies/Functional/X3ShatterPiece.cs`
- `XSharp.Tests/X3GansekiMineReviewTests.cs`

## Open questions

- Regression. Sweep zero through five free slots. Seed $1234 reaches $BDB3 before child updates in all six cases. With four slots C remains clear despite the failed center. For removal, decimal seeds 303 and 304 yield low bytes 159 and 160 after five draws. Verify these with the small-effect pool both empty and full.
- GansekiMineFragment.Destroyed selects frames 11, 12, 13, 13 and X3ShatterPiece.EmitPieces draws orientation before the capacity test. X3GansekiMineReviewTests already checks the drop threshold. Compare the shared-pool competition of the final center with the managed base.OnExplode call. Measure whether queued spawns defer both launch draws past the item roll on a busy scene.
