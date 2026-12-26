# X3 — Ganseki Mine landing fragments, fixed selectors and partial allocation

$07:CAAC (headerless file offset $03CAAC). Both short calls enter with D on mine $1B, DBR=$06 and byte registers. Each rebound requests three $2B effects in selector order 4, 5, 6. Each call scans from the first of forty words spaced 32 bytes apart. With no intervening release, capacity admits a prefix. Failure never rolls back a prior claim. No orientation draw occurs during this burst. Two velocity draws per claimed slot occur only at later initialization. The existing Ganseki and Mud Pourer notes cover the movement and effect controller. Here the landing gates, slot state and group $32 timing records are linked.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Mine at D | +$1C | 2 | Flight uses a magnitude threshold. The vertical drop uses the acceleration gate. | `07:C907`, `07:C916`, `07:C9C3` |
| Mine at D | +$1E | 1 | Zero allows the initial vertical rebound. | `07:C9B1`, `07:C9C9` |
| Low WRAM | $0000 | 2 | Priority six and initial orientation mask source $2B. | `07:CAAE`, `07:CAB3`, `02:D9E2`, `02:D9F4` |
| Low WRAM | $0002 | 2 | Selector and ID before scan. A successful claim overwrites this pair with a pointer. | `02:D9C5`, `02:D9CA`, `02:DA12` |
| Low WRAM | $000C | 2 | Absolute scratch cleared on each successful allocation. | `02:DA00` |
| New slot at X | +$05 | 2 | Integer X. Fraction +$04 is retained. | `02:DA05` |
| New slot at X | +$08 | 2 | Integer Y. Fraction +$07 is retained. | `02:DA0A` |
| New slot at X | +$0A | 2 | ID $2B and selector. Initialization replaces the selector with parity. | `02:D9EB`, `02:D9F1`, `02:FD92` |
| Effect at D | +$0C | 2 | Potential inherited one-shot Y limit. Neither this request nor the mode-zero path clears it. | `02:FDAD`, `02:FDB7` |
| New slot at X | +$11 | 2 | Copied flags followed by fixed priority six. | `02:D9FB`, `02:D9E5` |
| New slot at X | +$16 | 1 | Timing group copied from the mine. | `02:E191`, `02:D9DA` |
| Bank $3F | $9C4B | 6 | Group $32 rows 4, 5 and 6 have relative words $0043, $0048 and $004D. The resulting record starts are $9C86, $9C8B and $9C90. | `04:B994`, `04:B996` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `07:C91B` | `AC CA` | `07` | `07:CAAC` | `07:C91A` | Strong flight landing. |
| `07:C9CC` | `AC CA` | `07` | `07:CAAC` | `07:C9CB` | First drop landing. |
| `07:CAB9` | `C0 D9 02` | encoded | `02:D9C0` | `07:CAB8` | Row four. |
| `07:CABF` | `C0 D9 02` | encoded | `02:D9C0` | `07:CABE` | Row five. |
| `07:CAC5` | `C0 D9 02` | encoded | `02:D9C0` | `07:CAC4` | Row six. |
| `02:D9CE` | `59 D8 02` | encoded | `02:D859` | `02:D9CD` | Independent search. |
| `00:F67D` | `2B FD 02` | encoded | `02:FD2B` | `00:F67C` | Later shatter controller. |
| `02:FD5F` | `67 B9 04` | encoded | `04:B967` | `02:FD5E` | Resolve selector timing. |
| `02:FD70` | `35 BE 04` | encoded | `04:BE35` | `02:FD6F` | Horizontal speed draw. |
| `02:FD7D` | `35 BE 04` | encoded | `04:BE35` | `02:FD7C` | Vertical speed draw. |
| `00:F57D` | `7C F6` | `00` | `00:F67C` | `00:DB1B` | Slot ID $2B reaches the shatter trampoline. |
| `3F:8096` | `43 9C 3F` | encoded | `3F:9C43` | `04:B97C` | Mine timing group $32. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 07:CAAC

Three independent direct requests.

```asm
; Source    M   X   Instruction       Interpretation
07:CAAC   8   8   LDA #$06
07:CAAE   8   8   STA $0000         ; Priority six.
07:CAB1   8   8   LDA #$2B
07:CAB3   8   8   STA $0001         ; The allocator masks this byte to its top two bits. Both are zero. It supplies the actual ID separately.
07:CAB6   8   8   LDA #$04
07:CAB8   8   8   JSL $02D9C0       ; First row four.
07:CABC   8   8   LDA #$05
07:CABE   8   8   JSL $02D9C0       ; Try row five regardless of carry.
07:CAC2   8   8   LDA #$06
07:CAC4   8   8   JSL $02D9C0       ; Row six is the last attempt.
07:CAC8   8   8   RTS               ; C reports only the third result. N and Z are clear from LDA #$06, V is inherited. Y, D and DBR survive.
```

### 07:C789

Mine setup.

```asm
; Source    M   X   Instruction       Interpretation
07:C789   8   8   JSL $02E15C       ; Load the shared ID record. ID $1B has row offset $82.
07:C78D   8   8   LDA #$00
07:C78F   8   8   STA $7FCD90
07:C793   8   8   LDA #$06
07:C795   8   8   STA $12           ; Mine priority is six. The landing request independently writes that constant.
```

### 02:E18E

ID row at $06:E28E + 5 × (ID − 1).

```asm
; Source    M   X   Instruction       Interpretation
02:E18E   8  16   LDA $E28E,X       ; For this mine $06:E310 gives group $32.
02:E191   8  16   STA $16
02:E193   8  16   LDA $E28F,X       ; The next byte $31 is a WRAM lookup index.
02:E196   8  16   XBA
02:E197   8  16   LDA #$00
02:E199   8  16   XBA
02:E19A   8  16   TAX
02:E19B   8  16   LDA $7F8200,X
02:E19F   8  16   STA $18           ; This derived byte is copied into each admitted child.
```

### 07:C8FD

Ground contact in flight after the wall check and vertical shake.

```asm
; Source    M   X   Instruction       Interpretation
07:C8FD   8   8   REP #$20
07:C8FF  16   8   LDA $1C
07:C901  16   8   BPL $07:C907
07:C903  16   8   DEC A             ; For negative speed, decrement then complement to get the unsigned magnitude.
07:C904  16   8   EOR #$FFFF
07:C907  16   8   CMP #$0080        ; Equality at $0080 admits a rebound.
07:C90A  16   8   BCC $07:C91E      ; Smaller magnitudes skip this request and enter rolling.
07:C90C  16   8   LDA $1C
07:C90E  16   8   CLC
07:C90F  16   8   EOR #$FFFF
07:C912  16   8   BPL $07:C915
07:C914  16   8   SEC
07:C915  16   8   ROR A             ; Sign-extend the complemented word through carry.
07:C916  16   8   STA $1C
07:C918  16   8   SEP #$20
07:C91A   8   8   JSR $CAAC         ; The speed was written before requesting fragments.
07:C91D   8   8   RTS
```

### 07:C91E

Low-speed landing.

```asm
; Source    M   X   Instruction       Interpretation
07:C91E  16   8   SEP #$20
07:C920   8   8   STZ $1E           ; Stop vertical acceleration.
07:C922   8   8   STZ $1C
07:C924   8   8   STZ $1D
07:C926   8   8   LDA #$02
07:C928   8   8   STA $02           ; Select rolling without allocating.
07:C92A   8   8   RTS
```

### 07:C9AA

Vertical drop after terrain resolution.

```asm
; Source    M   X   Instruction       Interpretation
07:C9AA   8   8   LDA $2B
07:C9AC   8   8   BIT #$04          ; Only floor bit two routes to the acceleration test.
07:C9AE   8   8   BNE $07:C9B1
07:C9B0   8   8   RTS
```

### 07:C9B1

Vertical rebound.

```asm
; Source    M   X   Instruction       Interpretation
07:C9B1   8   8   LDA $1E
07:C9B3   8   8   BNE $07:C9CF      ; Nonzero acceleration bypasses the initial rebound.
07:C9B5   8   8   LDA #$20
07:C9B7   8   8   JSL $04D599
07:C9BB   8   8   REP #$20
07:C9BD  16   8   LDA $1C
07:C9BF  16   8   EOR #$FFFF
07:C9C2  16   8   LSR A             ; This path logically shifts the complemented word. $FC00 gives $01FF.
07:C9C3  16   8   STA $1C
07:C9C5  16   8   SEP #$20
07:C9C7   8   8   LDA #$40
07:C9C9   8   8   STA $1E           ; Enable acceleration for following visits.
07:C9CB   8   8   JSR $CAAC         ; Use the same three rows.
07:C9CE   8   8   RTS
```

### 02:D9C0

Direct factory, also entered one byte later from the destruction route.

```asm
; Source    M   X   Instruction       Interpretation
02:D9C0   8   8   PHP               ; Save P once for a direct request.
02:D9C1   8   8   SEP #$20
02:D9C3   8   8   REP #$10
02:D9C5   8  16   STA $0002         ; Stage the selector.
02:D9C8   8  16   LDA #$2B
02:D9CA   8  16   STA $0003         ; Set ID $2B internally.
02:D9CD   8  16   JSL $02D859
02:D9D1   8  16   BNE $02:DA18      ; No zero header word means failure. Leave the staged selector and ID intact.
02:D9D3   8  16   LDA #$01
02:D9D5   8  16   STA $0000,X       ; Claim the first zero header without incrementing the mode.
02:D9D8   8  16   LDA $16
02:D9DA   8  16   STA $0016,X       ; Transfer the owner’s group.
02:D9DD   8  16   LDA $18
02:D9DF   8  16   STA $0018,X       ; Copy the owner’s additional byte.
02:D9E2   8  16   LDA $0000
02:D9E5   8  16   STA $0012,X       ; Unconditional priority six on this route.
02:D9E8   8  16   LDA $0003
02:D9EB   8  16   STA $000A,X
02:D9EE   8  16   LDA $0002
02:D9F1   8  16   STA $000B,X       ; The initial subtype is a timing selector.
02:D9F4   8  16   LDA $0001
02:D9F7   8  16   AND #$C0
02:D9F9   8  16   EOR $11           ; Since $2B AND $C0 is zero, keep all parent bits here.
02:D9FB   8  16   STA $0011,X
02:D9FE   8  16   REP #$20
02:DA00  16  16   STZ $000C         ; This is absolute low WRAM. It leaves the child’s +$0C word intact.
02:DA03  16  16   LDA $05
02:DA05  16  16   STA $0005,X       ; Copy integer X only.
02:DA08  16  16   LDA $08
02:DA0A  16  16   STA $0008,X       ; Copy integer Y only.
02:DA0D  16  16   SEP #$20
02:DA0F   8  16   LDA $0002         ; Recover low A before overwriting the pair.
02:DA12   8  16   STX $0002         ; Return the full slot address in $0002 even though PLP will truncate X.
02:DA15   8  16   PLP               ; Restore saved widths and flags first.
```

### 02:DA16

Successful allocation.

```asm
; Source    M   X   Instruction       Interpretation
02:DA16   8   8   CLC               ; Return low A equal to the selector, low X from the slot and C clear.
02:DA17   8   8   RTL
```

### 02:DA18

Pool exhausted.

```asm
; Source    M   X   Instruction       Interpretation
02:DA18   8  16   PLP               ; Restore saved P without touching any child.
```

### 02:DA19

Failed allocation.

```asm
; Source    M   X   Instruction       Interpretation
02:DA19   8   8   SEC               ; Return low A=1, X=$18, C set.
02:DA1A   8   8   RTL
```

### 00:DB0F

Later small-effect pass.

```asm
; Source    M   X   Instruction       Interpretation
00:DB0F   8   8   LDA $00
00:DB11   8   8   BEQ $00:DB1E
00:DB13   8   8   LDA #$80
00:DB15   8   8   TRB $0E
00:DB17   8   8   LDA $0A           ; ID $2B indexes byte offset $56.
00:DB19   8   8   ASL A
00:DB1A   8   8   TAX
00:DB1B   8   8   JSR ($F527,X)     ; First dispatch sees mode zero.
```

### 00:F67C

Effect trampoline.

```asm
; Source    M   X   Instruction       Interpretation
00:F67C   8   8   JSL $02FD2B       ; Enter the effect controller.
00:F680   8   8   RTS
```

### 02:FD3E

Mode zero on an allocated $2B slot.

```asm
; Source    M   X   Instruction       Interpretation
02:FD3E   8   8   REP #$30
02:FD40  16  16   LDA $0B
02:FD42  16  16   AND #$007F        ; Use seven bits of the subtype for the timing row.
02:FD45  16  16   TAY
02:FD46  16  16   SEP #$20
02:FD48   8  16   LDA #$00
02:FD4A   8  16   XBA
02:FD4B   8  16   LDA $11
02:FD4D   8  16   BIT #$0F
02:FD4F   8  16   BNE $02:FD5D      ; A nonzero low nibble keeps the inherited byte.
02:FD51   8  16   AND #$71
02:FD53   8  16   STA $11
02:FD55   8  16   LDA $7F8300,X
02:FD59   8  16   AND #$0F
02:FD5B   8  16   TSB $11
02:FD5D   8  16   TYA
02:FD5E   8  16   JSL $04B967       ; Group $32 and selectors 4, 5 and 6 give initial marked frames $88, $89 and $8A.
02:FD62   8  16   STZ $10
02:FD64   8  16   REP #$20
02:FD66  16  16   BIT $0A
02:FD68  16  16   BMI $02:FD89      ; All three subtype high bits are clear. Continue to the two velocity draws.
```

### 02:FD6A

Launch initialized pieces.

```asm
; Source    M   X   Instruction       Interpretation
02:FD6A  16  16   LDA #$0030
02:FD6D  16  16   STA $1E           ; Gravity 48 and zero horizontal acceleration.
02:FD6F  16  16   JSL $04BE35       ; First launch draw.
02:FD73  16  16   AND #$000E
02:FD76  16  16   TAX
02:FD77  16  16   LDA $DAE6,X
02:FD7A  16  16   STA $1A
02:FD7C  16  16   JSL $04BE35       ; Second launch draw.
02:FD80  16  16   AND #$000E
02:FD83  16  16   TAX
02:FD84  16  16   LDA $DAF6,X
02:FD87  16  16   STA $1C
02:FD89  16  16   TDC
02:FD8A  16  16   SEC
02:FD8B  16  16   SBC #$1818
02:FD8E  16  16   SEP #$20
02:FD90   8  16   AND #$20          ; A displacement of $20 modulo $40 denotes an odd slot.
02:FD92   8  16   STA $0B           ; Replace the selector with slot parity before returning.
02:FD94   8  16   RTL
```

### 02:FDAB

Optional one-shot Y limit on later visits.

```asm
; Source    M   X   Instruction       Interpretation
02:FDAB   8   8   REP #$20
02:FDAD  16   8   LDA $0C           ; Read the slot word, independent of the absolute scratch clear.
02:FDAF  16   8   BEQ $02:FDC2
02:FDB1  16   8   CMP $08
02:FDB3  16   8   BCS $02:FDC2      ; Clamp only when the nonzero limit is strictly below the current unsigned integer Y.
02:FDB5  16   8   STA $08
02:FDB7  16   8   STZ $0C           ; Consume the limit.
02:FDB9  16   8   LDA $1C
02:FDBB  16   8   EOR #$FFFF
02:FDBE  16   8   INC A
02:FDBF  16   8   LSR A             ; Logical half of the negated velocity before the normal movement service.
02:FDC0  16   8   STA $1C
02:FDC2  16   8   SEP #$20
```

### 04:B97C

Timing address calculation for the child’s group.

```asm
; Source    M   X   Instruction       Interpretation
04:B97C  16  16   LDA $3F8000,X     ; Three times $32 is $96. Load the base at $3F:8096.
04:B980  16  16   STA $14
04:B982  16  16   SEP #$20
04:B984   8  16   LDA $3F8002,X
04:B988   8  16   PHA
04:B989   8  16   PLB
04:B98A   8  16   REP #$20
04:B98C  16  16   LDA $000E
04:B98F  16  16   AND #$00FF
04:B992  16  16   ASL A
04:B993  16  16   TAY
04:B994  16  16   LDA ($14),Y       ; Read a relative word at $9C43 + 2 × selector.
04:B996  16  16   ADC $14           ; Add the base. The masked selector shift left C clear.
04:B998  16  16   STA $14
```

## Sources

- `docs/parity/native-code/x3/x3-actor-ganseki-carrier.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-actor-mud-pourer.md`
- `docs/parity/native-code/x3/x3-service-03cde0.md`
- `docs/parity/native-code/x2/x2-actor-crash-roader.md`
- `docs/enemies/native/review/X3-GansekiMine.md`
- `XSharp.Enemies.X3/Enemies/Functional/GansekiMine.cs`
- `XSharp.Enemies.X3/Enemies/Functional/GansekiMineEffects.cs`
- `XSharp.Enemies.X3/Enemies/Functional/X3ShatterPiece.cs`
- `XSharpShared/Engine/Players/X2/X2CrystalHunterFragmentControl.cs`
- `XSharp.Tests/X3GansekiMineReviewTests.cs`

## Open questions

- Regression. Test magnitudes 127 and 128, then make zero, one, two and three nonadjacent slots free. Exactly three scans run on admission. No launch draws precede dispatch. Test child +$0C equal to, below and above current Y on the following update.
- GansekiMineFragment.Bounce supplies frames 8, 9 and 10, matching the resolved rows. The managed X3ShatterPiece uses X2CrystalHunterFragmentControl.Step, which does not expose the inherited one-shot limit. The native X2 Crash Roader at $01:F0BE launches on a set subtype high bit, opposite to this X3 branch. Record actual slot histories before treating a synthetic nonzero limit as a scene discrepancy.
