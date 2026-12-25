# X2 — Strike Chain facing, gun alignment and release

Static US X2 review of hooks $0C and $15. The active guard denies eight action bytes or any mismatch between player bit 6 and the full saved facing byte. The initial long placement call uses slot +$3C. The chain-specific near call uses the live byte at $1F44 and writes integer coordinates only. While latched, the relationship reverses. The player moves by the signed high byte of hook VX and takes the hook's integer Y minus the live signed gun offset. The stop test treats equality at the gun asymmetrically. Cleanup releases the saved pickup only if its current ID is eligible. These are direct bank $01 ROM routines, not relocated work RAM entries.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Hook direct page | +$01 | 1 | Routine byte. Active $02 and cleanup $0A index near words directly. | `01:9816`, `01:A6A4`, `01:98B8`, `01:A73A`, `01:999C`, `01:A809` |
| Hook direct page | +$02 | 1 | Phase as an even byte offset. $00 is launch and $06 is the anchored pull. | `01:98BD`, `01:A73F`, `00:DB6B` |
| Hook direct page | +$04 | 3 | Horizontal coordinate in units of 1/256 pixel, integer word at +$05. Placement leaves the fractional byte unchanged. | `01:9C2C`, `01:9B54`, `01:9B5D`, `01:9BA6` |
| Hook direct page | +$07 | 3 | Vertical coordinate with fraction then integer word. Placement overwrites the word and the anchored pull reads it back. | `01:9C35`, `01:99CF`, `01:A83C` |
| Hook direct page | +$0A | 1 | Actor ID selects the 64 or 128 pixel pull limit. | `01:9B96`, `01:9B98` |
| Hook direct page | +$11 | 1 | Display flags include facing bit 6. The word BIT at +$10 transfers it to V to sign the live X offset. | `01:9871`, `01:A6F3`, `01:9C20` |
| Hook direct page | +$1A | 2 | Signed velocity in 1/256 pixel units. Pull extracts a signed whole-pixel delta by sign-extending the high byte. | `01:9B4D`, `01:9BBC`, `01:99A7`, `01:A814` |
| Hook direct page | +$30 | 1 | Set to $0A on rejected ownership. The distance or crossing stop writes +$01 alone on the hook. | `01:98BA`, `01:A73C`, `01:9A2F` |
| Hook direct page | +$38 | 1 | Facing captured as $00 or $40. The later owner check compares this entire byte against masked player bit 6. | `01:9875`, `01:A6F7`, `01:9BF7` |
| Hook direct page | +$3D | 2 | Saved pickup record address, zero for none. Cleanup loads the full little-endian word. There is no bounds check at release. | `01:9A3D`, `01:A8AA` |
| Player at $09D8 | +$02 | 1 | Current action. $0C, $0E, $16, $1A, $1C, $24, $2C and $30 cause rejection independently of facing. | `01:9BCF`, `01:9BD2`, `01:9BD6`, `01:9BDA`, `01:9BDE`, `01:9BE2`, `01:9BE6`, `01:9BEA`, `01:9BEE` |
| Player at $09D8 | +$05 | 2 | Integer X in pixels. Placement reads it. A valid pull adds signed whole pixels directly without replacing the player fraction. | `01:9C29`, `01:9BA2`, `01:99B7`, `01:A824` |
| Player at $09D8 | +$08 | 2 | Integer Y in pixels. A successful pull sets it to hook Y minus signed pose Y. | `01:9C2E`, `01:99D5`, `01:A842` |
| Player at $09D8 | +$11 | 1 | Display flags. Bit 6 is captured at initialization and rechecked against the launch direction. | `01:986A`, `01:A6EC`, `01:9BF2` |
| Player at $09D8 | +$1C | 2 | Player vertical velocity, cleared as two separate bytes on pull termination. | `01:999E`, `01:99A1`, `01:A80B`, `01:A80E` |
| Player at $09D8 | +$35 | 1 | Counter decremented by both cleanup paths. | `01:9A35`, `01:A89F` |
| Player at $09D8 | +$5E | 1 | Right obstruction bit 0 and left obstruction bit 1. Selection follows the sign of hook VX. | `01:9BC2` |
| Player at $09D8 | +$7D | 1 | Additional counter decremented during charged cleanup. | `01:A8A2` |
| Absolute addresses in the normal low WRAM mirror | $1F44 | 1 | Current byte offset for a pair at DBR:$B5F6. A doubled selector is written both here and to weapon +$3C at $08:B78A..B78F. The two copies can later be read independently. | `01:9C01`, `01:99BC`, `01:A829` |
| Pose table in DBR, normally $06 | $B5F6 + offset | 2 | Pair with unsigned X magnitude followed by signed Y in whole pixels. X is an unscaled byte offset, normally even. No local lookup bound. Under DBR $06 offsets $28 and $2C give (29,-3) and (36,+1). | `01:9C04`, `01:9C10`, `01:99C2`, `01:A82F` |
| Absolute addresses in the normal low WRAM mirror | $0000 | 4 | Reused scratch. Placement builds X and Y words at $0000 and $0002. Crossing stores gun X at $0000. Distance replaces it with the upper limit. | `01:9C07`, `01:9C0A`, `01:9C0D`, `01:9C13`, `01:9B4A`, `01:9B9F` |
| Absolute addresses in the normal low WRAM mirror | $1F35 | 1 | Shared chain marker cleared when either hook is released. | `01:9A38`, `01:A8A5` |
| Saved pickup slot indexed by X | +$0A | 1 | Only IDs $01, $02 and $04 allow clearing the attachment field. | `01:9C6A`, `01:9C6D`, `01:9C71`, `01:9C75` |
| Saved pickup slot indexed by X | +$28 | 1 | Attachment flag cleared on release only after the pointer and ID checks. | `01:9A46`, `01:A8B3` |
| WRAM bank $7F | $B800 | 2 | Rope removal sentinel $FFFF set on gun crossing and at cleanup. | `01:9B22` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `01:981D` | `B1 98` | `01` | `01:98B1` | `01:9818` | Bank $01 routine word at offset $02. Indirect JMP uses a raw byte index. |
| `01:9825` | `32 9A` | `01` | `01:9A32` | `01:9818` | Bank $01 routine word at offset $0A for deferred cleanup. No local index check. |
| `01:98D5` | `DF 98` | `01` | `01:98DF` | `01:98BF` | Bank $01 phase word at offset zero for the launch probe and conditional placement. |
| `01:98DB` | `90 99` | `01` | `01:9990` | `01:98BF` | Bank $01 phase word at offset $06 for the pull. Phase entries are two bytes apart. |
| `01:A6AB` | `33 A7` | `01` | `01:A733` | `01:A6A6` | Bank $01 routine word at offset $02. Indirect JMP uses a raw byte index. |
| `01:A6B3` | `9C A8` | `01` | `01:A89C` | `01:A6A6` | Bank $01 routine word at offset $0A for deferred cleanup. No local index check. |
| `01:A75B` | `65 A7` | `01` | `01:A765` | `01:A741` | Bank $01 phase word at offset zero for the launch probe and conditional placement. |
| `01:A761` | `FD A7` | `01` | `01:A7FD` | `01:A741` | Bank $01 phase word at offset $06 for the pull. Phase entries are two bytes apart. |
| `01:9878` | `2B 89 01` | encoded | `01:892B` | `01:9877` | Initial placement with the slot pose. |
| `01:A6FA` | `2B 89 01` | encoded | `01:892B` | `01:A6F9` | Initial placement with the slot pose. |
| `01:98B2` | `CF 9B` | `01` | `01:9BCF` | `01:98B1` | Test permitted player action and retained facing. |
| `01:A734` | `CF 9B` | `01` | `01:9BCF` | `01:A733` | Test permitted player action and retained facing. |
| `01:9A27` | `CF 9B` | `01` | `01:9BCF` | `01:9A26` | Test permitted player action and retained facing. |
| `01:9905` | `01 9C` | `01` | `01:9C01` | `01:9904` | Refresh placement from $1F44 after the launch probe. |
| `01:A78B` | `01 9C` | `01` | `01:9C01` | `01:A78A` | Refresh placement from $1F44 after the launch probe. |
| `01:9991` | `47 9B` | `01` | `01:9B47` | `01:9990` | Test crossing in the direction of the latched hook. |
| `01:A7FE` | `47 9B` | `01` | `01:9B47` | `01:A7FD` | Test crossing in the direction of the latched hook. |
| `01:9996` | `91 9B` | `01` | `01:9B91` | `01:9995` | Test pull distance and player wall contact. |
| `01:A803` | `91 9B` | `01` | `01:9B91` | `01:A802` | Test pull distance and player wall contact. |
| `01:9B48` | `29 9B` | `01` | `01:9B29` | `01:9B47` | Compute integer gun X from the current pair and saved facing. |
| `01:9B62` | `1D 9B` | `01` | `01:9B1D` | `01:9B61` | Publish rope removal. |
| `01:9A33` | `1D 9B` | `01` | `01:9B1D` | `01:9A32` | Publish rope removal. |
| `01:A89D` | `1D 9B` | `01` | `01:9B1D` | `01:A89C` | Publish rope removal. |
| `01:9A42` | `6A 9C` | `01` | `01:9C6A` | `01:9A41` | Revalidate pickup ID before release. |
| `01:A8AF` | `6A 9C` | `01` | `01:9C6A` | `01:A8AE` | Revalidate pickup ID before release. |
| `01:9A4A` | `67 DB 00` | encoded | `00:DB67` | `01:9A49` | Clear the hook slot after processing its pickup. |
| `01:A8B7` | `67 DB 00` | encoded | `00:DB67` | `01:A8B6` | Clear the hook slot after processing its pickup. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 01:9816

Ordinary routine dispatch. The weapon loop uses SEP #$30 at $00:D0A6 before dispatch through the two bank $00 trampolines.

```asm
; Source    M   X   Instruction       Interpretation
01:9816   8   8   LDX $01           ; Load the routine byte from the weapon direct page. Both A and indexes are bytes.
01:9818   8   8   JMP ($981B,X)     ; Even offsets index the program-bank table. Routine $02 runs the guard and $0A performs cleanup.
```

### 01:986A

Ordinary hook facing capture.

```asm
; Source    M   X   Instruction       Interpretation
01:986A   8   8   LDA $09E9         ; Read the player's display flags.
01:986D   8   8   AND #$70
01:986F   8   8   ORA #$06
01:9871   8   8   STA $11           ; Keep bits 4 through 6 and combine them with $06 for hook flags.
01:9873   8   8   AND #$40
01:9875   8   8   STA $38           ; Save only bit 6, yielding either zero or $40.
01:9877   8   8   JSL $01892B       ; Initial placement uses the slot's saved pose offset at +$3C. The later $9C01 call uses a different source.
```

### 01:98B1

Ordinary owner guard and deferred cancellation.

```asm
; Source    M   X   Instruction       Interpretation
01:98B1   8   8   JSR $9BCF         ; Call the common byte-mode guard.
01:98B4   8   8   BEQ $01:98BD      ; Zero continues into phase dispatch. Nonzero returns after two writes.
01:98B6   8   8   LDA #$0A
01:98B8   8   8   STA $01           ; Schedule cleanup routine $0A.
01:98BA   8   8   STA $30           ; Mirror the rejection value $0A at +$30. The item is not released during this branch.
01:98BC   8   8   RTL
```

### 01:98BD

Ordinary phase selection.

```asm
; Source    M   X   Instruction       Interpretation
01:98BD   8   8   LDX $02           ; Load the current phase as a byte offset.
01:98BF   8   8   JSR ($98D5,X)     ; Use a near subroutine word at phase $00 for launch and $06 for the latched pull.
```

### 01:9904

Ordinary placement after the clear launch probe.

```asm
; Source    M   X   Instruction       Interpretation
01:9904   8   8   JSR $9C01         ; Call the current-offset helper before publishing initial rope coordinates.
```

### 01:9990

Ordinary latched pull termination.

```asm
; Source    M   X   Instruction       Interpretation
01:9990   8   8   JSR $9B47         ; Compare the current integer gun X with the fixed hook X.
01:9993   8   8   BNE $01:999A      ; A crossed gun stops the pull before any range or contact check.
01:9995   8   8   JSR $9B91         ; Check horizontal separation and a wall in the direction of travel.
01:9998   8   8   BEQ $01:99A5      ; Zero from both checks permits movement.
01:999A   8   8   LDA #$0A
01:999C   8   8   STA $01           ; Schedule cleanup. This path does not write +$30.
01:999E   8   8   STZ $09F4         ; Clear the low byte of player VY.
01:99A1   8   8   STZ $09F5         ; Clear the high byte too. Player VX is untouched.
01:99A4   8   8   RTS
```

### 01:99A5

Ordinary pull with a negative hook velocity.

```asm
; Source    M   X   Instruction       Interpretation
01:99A5   8   8   REP #$21          ; REP #$21 selects a word accumulator and clears carry for the eventual addition.
01:99A7  16   8   LDA $1A
01:99A9  16   8   BPL $01:99B0      ; Branch on the sign of hook VX. Nonnegative values use zero extension.
01:99AB  16   8   ORA #$00FF        ; Force the fractional byte to $FF. XBA will sign-extend the integer component.
01:99AE  16   8   BRA $01:99B3      ; Skip the positive mask while preserving carry clear.
```

### 01:99B0

Ordinary player integration relative to the hook.

```asm
; Source    M   X   Instruction       Interpretation
01:99B0  16   8   AND #$FF00        ; Clear the fractional byte on the nonnegative path.
01:99B3  16   8   XBA               ; Swap the two bytes to obtain signed VX high as a word. ORA, AND and XBA have preserved carry.
01:99B4  16   8   ADC $09DD         ; Add signed whole pixels to current player X modulo 65536.
01:99B7  16   8   STA $09DD         ; Store only player integer X. The hook remains the anchor.
01:99BA  16   8   SEP #$20
01:99BC   8   8   LDX $1F44         ; Read the live byte offset with eight-bit X.
01:99BF   8   8   STZ $0003         ; Initialize the high byte of the signed vertical offset.
01:99C2   8   8   LDA $B5F7,X       ; Read the second byte of the current gun pair.
01:99C5   8   8   STA $0002         ; Preserve N from the table load while storing the low byte.
01:99C8   8   8   BPL $01:99CD      ; Nonnegative Y needs no sign fill.
01:99CA   8   8   DEC $0003         ; Turn zero into $FF for a negative offset.
01:99CD   8   8   REP #$20
01:99CF  16   8   LDA $08
01:99D1  16   8   SEC
01:99D2  16   8   SBC $0002         ; Subtract the signed vertical offset from hook Y, undoing the muzzle addition.
01:99D5  16   8   STA $09E0         ; Write player integer Y and preserve its fractional byte.
01:99D8  16   8   SEP #$20          ; Restore byte accumulator on return.
01:99DA   8   8   RTS
```

### 01:A6A4

Charged routine dispatch. The weapon loop uses SEP #$30 at $00:D0A6 before dispatch through the two bank $00 trampolines.

```asm
; Source    M   X   Instruction       Interpretation
01:A6A4   8   8   LDX $01           ; Load the routine byte from the weapon direct page. Both A and indexes are bytes.
01:A6A6   8   8   JMP ($A6A9,X)     ; Even offsets index the program-bank table. Routine $02 runs the guard and $0A performs cleanup.
```

### 01:A6EC

Charged hook facing capture.

```asm
; Source    M   X   Instruction       Interpretation
01:A6EC   8   8   LDA $09E9         ; Read the player's display flags.
01:A6EF   8   8   AND #$70
01:A6F1   8   8   ORA #$06
01:A6F3   8   8   STA $11           ; Keep bits 4 through 6 and combine them with $06 for hook flags.
01:A6F5   8   8   AND #$40
01:A6F7   8   8   STA $38           ; Save only bit 6, yielding either zero or $40.
01:A6F9   8   8   JSL $01892B       ; Initial placement uses the slot's saved pose offset at +$3C. The later $9C01 call uses a different source.
```

### 01:A733

Charged owner guard and deferred cancellation.

```asm
; Source    M   X   Instruction       Interpretation
01:A733   8   8   JSR $9BCF         ; Call the common byte-mode guard.
01:A736   8   8   BEQ $01:A73F      ; Zero continues into phase dispatch. Nonzero returns after two writes.
01:A738   8   8   LDA #$0A
01:A73A   8   8   STA $01           ; Schedule cleanup routine $0A.
01:A73C   8   8   STA $30           ; Mirror the rejection value $0A at +$30. The item is not released during this branch.
01:A73E   8   8   RTL
```

### 01:A73F

Charged phase selection.

```asm
; Source    M   X   Instruction       Interpretation
01:A73F   8   8   LDX $02           ; Load the current phase as a byte offset.
01:A741   8   8   JSR ($A75B,X)     ; Use a near subroutine word at phase $00 for launch and $06 for the latched pull.
```

### 01:A78A

Charged placement after the clear launch probe.

```asm
; Source    M   X   Instruction       Interpretation
01:A78A   8   8   JSR $9C01         ; Call the current-offset helper before publishing initial rope coordinates.
```

### 01:A7FD

Charged latched pull termination.

```asm
; Source    M   X   Instruction       Interpretation
01:A7FD   8   8   JSR $9B47         ; Compare the current integer gun X with the fixed hook X.
01:A800   8   8   BNE $01:A807      ; A crossed gun stops the pull before any range or contact check.
01:A802   8   8   JSR $9B91         ; Check horizontal separation and a wall in the direction of travel.
01:A805   8   8   BEQ $01:A812      ; Zero from both checks permits movement.
01:A807   8   8   LDA #$0A
01:A809   8   8   STA $01           ; Schedule cleanup. This path does not write +$30.
01:A80B   8   8   STZ $09F4         ; Clear the low byte of player VY.
01:A80E   8   8   STZ $09F5         ; Clear the high byte too. Player VX is untouched.
01:A811   8   8   RTS
```

### 01:A812

Charged pull with a negative hook velocity.

```asm
; Source    M   X   Instruction       Interpretation
01:A812   8   8   REP #$21          ; REP #$21 selects a word accumulator and clears carry for the eventual addition.
01:A814  16   8   LDA $1A
01:A816  16   8   BPL $01:A81D      ; Branch on the sign of hook VX. Nonnegative values use zero extension.
01:A818  16   8   ORA #$00FF        ; Force the fractional byte to $FF. XBA will sign-extend the integer component.
01:A81B  16   8   BRA $01:A820      ; Skip the positive mask while preserving carry clear.
```

### 01:A81D

Charged player integration relative to the hook.

```asm
; Source    M   X   Instruction       Interpretation
01:A81D  16   8   AND #$FF00        ; Clear the fractional byte on the nonnegative path.
01:A820  16   8   XBA               ; Swap the two bytes to obtain signed VX high as a word. ORA, AND and XBA have preserved carry.
01:A821  16   8   ADC $09DD         ; Add signed whole pixels to current player X modulo 65536.
01:A824  16   8   STA $09DD         ; Store only player integer X. The hook remains the anchor.
01:A827  16   8   SEP #$20
01:A829   8   8   LDX $1F44         ; Read the live byte offset with eight-bit X.
01:A82C   8   8   STZ $0003         ; Initialize the high byte of the signed vertical offset.
01:A82F   8   8   LDA $B5F7,X       ; Read the second byte of the current gun pair.
01:A832   8   8   STA $0002         ; Preserve N from the table load while storing the low byte.
01:A835   8   8   BPL $01:A83A      ; Nonnegative Y needs no sign fill.
01:A837   8   8   DEC $0003         ; Turn zero into $FF for a negative offset.
01:A83A   8   8   REP #$20
01:A83C  16   8   LDA $08
01:A83E  16   8   SEC
01:A83F  16   8   SBC $0002         ; Subtract the signed vertical offset from hook Y, undoing the muzzle addition.
01:A842  16   8   STA $09E0         ; Write player integer Y and preserve its fractional byte.
01:A845  16   8   SEP #$20          ; Restore byte accumulator on return.
01:A847   8   8   RTS
```

### 01:9A26

Ordinary post-impact or reflection check after debit.

```asm
; Source    M   X   Instruction       Interpretation
01:9A26   8   8   JSR $9BCF         ; Run the same guard after the ordinary energy update.
01:9A29   8   8   BEQ $01:9A31      ; Valid facing and action leave the previously chosen routine untouched.
01:9A2B   8   8   LDA #$0A
01:9A2D   8   8   STA $01           ; Invalid owner forces cleanup even if the reflection selected routine $02.
01:9A2F   8   8   STA $30           ; Write $0A at +$30 on the rejection path.
01:9A31   8   8   RTL
```

### 01:9BCF

Reject explicit actions first, then compare the saved pose direction.

```asm
; Source    M   X   Instruction       Interpretation
01:9BCF   8   8   LDA $09DA         ; Read the player action byte at player +$02.
01:9BD2   8   8   CMP #$16
01:9BD4   8   8   BEQ $01:9BFE      ; Reject action $16.
01:9BD6   8   8   CMP #$0E
01:9BD8   8   8   BEQ $01:9BFE      ; Reject action $0E.
01:9BDA   8   8   CMP #$0C
01:9BDC   8   8   BEQ $01:9BFE      ; Reject action $0C.
01:9BDE   8   8   CMP #$1A
01:9BE0   8   8   BEQ $01:9BFE      ; Reject action $1A.
01:9BE2   8   8   CMP #$1C
01:9BE4   8   8   BEQ $01:9BFE      ; Reject action $1C.
01:9BE6   8   8   CMP #$24
01:9BE8   8   8   BEQ $01:9BFE      ; Reject action $24.
01:9BEA   8   8   CMP #$2C
01:9BEC   8   8   BEQ $01:9BFE      ; Reject action $2C.
01:9BEE   8   8   CMP #$30
01:9BF0   8   8   BEQ $01:9BFE      ; Reject action $30.
01:9BF2   8   8   LDA $09E9         ; Otherwise read the current player flag byte.
01:9BF5   8   8   AND #$40          ; Discard every bit except $40.
01:9BF7   8   8   CMP $38           ; Compare with all eight bits of the saved +$38. Only the player side is masked during this test.
01:9BF9   8   8   BNE $01:9BFE      ; Any mismatch rejects the owner.
01:9BFB   8   8   LDA #$00          ; A = 0 sets Z so callers can proceed via BEQ.
01:9BFD   8   8   RTS
```

### 01:9BFE

Common rejection result.

```asm
; Source    M   X   Instruction       Interpretation
01:9BFE   8   8   LDA #$01          ; A = 1 clears Z for a denied action or changed facing.
01:9C00   8   8   RTS
```

### 01:9C01

Refresh the hook from the live pose using integer-only stores.

```asm
; Source    M   X   Instruction       Interpretation
01:9C01   8   8   LDX $1F44         ; Read an eight-bit byte offset from $1F44. There is no multiply, mask or range test inside this routine.
01:9C04   8   8   LDA $B5F6,X       ; Read the X magnitude at DBR:$B5F6 + X. The normal X2 bank $06 is assumed for table data.
01:9C07   8   8   STA $0000         ; Save the magnitude in absolute scratch, distinct from the hook's direct page.
01:9C0A   8   8   STZ $0001         ; Zero-extend horizontal magnitude.
01:9C0D   8   8   STZ $0003         ; Clear the high byte for the Y offset.
01:9C10   8   8   LDA $B5F7,X       ; Read the signed Y byte of the same pair.
01:9C13   8   8   STA $0002         ; Store the byte without changing N.
01:9C16   8   8   BPL $01:9C1B      ; Keep a zero high byte when Y is nonnegative.
01:9C18   8   8   DEC $0003         ; Sign-extend negative Y by decrementing the zero high byte.
01:9C1B   8   8   REP #$20          ; Select word arithmetic with index registers still byte sized.
01:9C1D  16   8   LDA $0000
01:9C20  16   8   BIT $10           ; BIT copies hook +$11 bit 6 to V via the word at +$10.
01:9C22  16   8   BVS $01:9C28      ; Right keeps the magnitude. Left takes the two's complement.
01:9C24  16   8   EOR #$FFFF
01:9C27  16   8   INC A             ; Finish negating X before clearing carry.
01:9C28  16   8   CLC
01:9C29  16   8   ADC $09DD         ; Add the signed offset to the player integer X.
01:9C2C  16   8   STA $05           ; Store hook integer X only, retaining +$04.
01:9C2E  16   8   LDA $09E0
01:9C31  16   8   CLC
01:9C32  16   8   ADC $0002         ; Add signed Y with a separately cleared carry.
01:9C35  16   8   STA $08           ; Store hook integer Y only, retaining +$07.
01:9C37  16   8   SEP #$20          ; Restore byte accumulator before the near return.
01:9C39   8   8   RTS
```

### 01:9B47

Pull crossing helper entry.

```asm
; Source    M   X   Instruction       Interpretation
01:9B47   8   8   JSR $9B29         ; JSR $9B29 zero-extends the indexed X magnitude, applies saved +$38 bit 6 and adds player X. RTS at $9B46 returns M16/X8.
```

### 01:9B4A

Nonnegative hook velocity crossing.

```asm
; Source    M   X   Instruction       Interpretation
01:9B4A  16   8   STA $0000         ; Save the computed 16-bit gun X.
01:9B4D  16   8   LDA $1A
01:9B4F  16   8   BMI $01:9B5A      ; Negative hook VX takes the reversed comparison.
01:9B51  16   8   LDA $0000
01:9B54  16   8   CMP $05           ; CMP sets N from the low word of gun X minus hook X.
01:9B56  16   8   BPL $01:9B61      ; Nonnegative wrapped delta, including exact equality, ends a rightward pull.
01:9B58  16   8   BRA $01:9B69      ; Negative wrapped delta keeps pulling.
```

### 01:9B5A

Negative hook velocity crossing.

```asm
; Source    M   X   Instruction       Interpretation
01:9B5A  16   8   LDA $0000
01:9B5D  16   8   CMP $05
01:9B5F  16   8   BPL $01:9B69      ; Nonnegative wrapped delta continues a leftward pull even at equality. Negative falls through.
01:9B61  16   8   JSR $9B1D         ; Crossing writes the rope termination sentinel. The helper returns a byte accumulator.
```

### 01:9B64

Report a crossed gun.

```asm
; Source    M   X   Instruction       Interpretation
01:9B64   8   8   SEP #$20
01:9B66   8   8   LDA #$01          ; A = 1, Z clear, so both callers take the stop branch.
01:9B68   8   8   RTS
```

### 01:9B69

Report no crossing.

```asm
; Source    M   X   Instruction       Interpretation
01:9B69  16   8   SEP #$22          ; SEP #$22 both selects byte A and sets Z directly. The caller tests Z rather than relying on a zero accumulator.
01:9B6B   8   8   RTS
```

### 01:9B91

Admit the latched pull only within the actor's distance window and clear of a facing wall.

```asm
; Source    M   X   Instruction       Interpretation
01:9B91   8   8   REP #$20          ; Use word distance with byte indexes. LDX and CPX below remain eight-bit operations.
01:9B93  16   8   LDA #$0040
01:9B96  16   8   LDX $0A
01:9B98  16   8   CPX #$0C
01:9B9A  16   8   BEQ $01:9B9F      ; Keep the 64-pixel limit for actor $0C. All other IDs here take 128, including actor $15.
01:9B9C  16   8   LDA #$0080
01:9B9F  16   8   STA $0000         ; Save the exclusive upper limit in scratch.
01:9BA2  16   8   LDA $09DD
01:9BA5  16   8   SEC
01:9BA6  16   8   SBC $05           ; Subtract hook X from player X with word wrap.
01:9BA8  16   8   BPL $01:9BAE      ; Skip negation if the subtraction has a clear sign bit.
01:9BAA  16   8   EOR #$FFFF
01:9BAD  16   8   INC A             ; Complete the absolute value. The exceptional word $8000 stays $8000.
01:9BAE  16   8   CMP #$000C
01:9BB1  16   8   BMI $01:9BCA      ; BMI after subtracting 12 rejects smaller distances.
01:9BB3  16   8   CMP $0000
01:9BB6  16   8   BPL $01:9BCA      ; BPL after subtracting the upper limit rejects equality or a larger magnitude, including $8000.
01:9BB8  16   8   SEP #$20
01:9BBA   8   8   LDA #$01
01:9BBC   8   8   LDX $1B           ; Read hook VX high in byte X.
01:9BBE   8   8   BPL $01:9BC2      ; Nonnegative selects right contact $01. Negative selects left contact $02.
01:9BC0   8   8   LDA #$02
01:9BC2   8   8   BIT $0A36         ; Test against player contacts, independently of hook contacts.
01:9BC5   8   8   BNE $01:9BCA      ; A blocked direction uses the failure exit in byte mode.
01:9BC7   8   8   LDA #$00          ; A = 0 and Z set permit player movement.
01:9BC9   8   8   RTS
```

### 01:9BCA

Report a distance or wall failure.

```asm
; Source    M   X   Instruction       Interpretation
01:9BCA  16   8   SEP #$20          ; Distance branches arrive M16 and the wall branch arrives M8. SEP #$20 normalizes both paths.
01:9BCC   8   8   LDA #$01          ; Return a nonzero result for the shared stop condition.
01:9BCE   8   8   RTS
```

### 01:9B1D

Publish rope removal.

```asm
; Source    M   X   Instruction       Interpretation
01:9B1D   8   8   REP #$20          ; Cleanup enters in byte mode and the crossing branch in word mode. REP normalizes the accumulator.
01:9B1F  16   8   LDA #$FFFF
01:9B22  16   8   STA $7FB800       ; Write the 16-bit sentinel $FFFF through an explicit long WRAM address.
01:9B26  16   8   SEP #$20          ; Return to byte mode even when called by the word comparison.
01:9B28   8   8   RTS
```

### 01:9A32

Ordinary cleanup and conditional pickup release.

```asm
; Source    M   X   Instruction       Interpretation
01:9A32   8   8   JSR $9B1D         ; Publish the rope termination sentinel.
01:9A35   8   8   DEC $0A0D         ; Decrement the common player counter.
01:9A38   8   8   STZ $1F35         ; Clear the shared chain marker.
01:9A3B   8   8   REP #$10          ; Use a word index to load the saved slot pointer.
01:9A3D   8  16   LDX $3D
01:9A3F   8  16   BEQ $01:9A49      ; Zero pointer goes directly to slot cleanup.
01:9A41   8  16   JSR $9C6A         ; Recheck the current item ID at slot +$0A.
01:9A44   8  16   BNE $01:9A49      ; Skip the target write when the ID is no longer eligible.
01:9A46   8  16   STZ $0028,X       ; Clear attachment at target +$28 without touching target coordinates.
01:9A49   8  16   JML $00DB67       ; Tail transfer to shared weapon slot clearing with X still word sized.
```

### 01:A89C

Charged cleanup with a second player counter.

```asm
; Source    M   X   Instruction       Interpretation
01:A89C   8   8   JSR $9B1D         ; Publish the same rope sentinel.
01:A89F   8   8   DEC $0A0D         ; Decrement the common counter.
01:A8A2   8   8   DEC $0A55         ; Also decrement $0A55 on the charged path.
01:A8A5   8   8   STZ $1F35         ; Clear the chain marker.
01:A8A8   8   8   REP #$10          ; Widen X for the slot pointer.
01:A8AA   8  16   LDX $3D
01:A8AC   8  16   BEQ $01:A8B6      ; A null pointer skips the pickup check.
01:A8AE   8  16   JSR $9C6A         ; Recheck item ID using the same predicate as ordinary cleanup.
01:A8B1   8  16   BNE $01:A8B6      ; Skip the attachment write for an ineligible current ID.
01:A8B3   8  16   STZ $0028,X       ; Clear target +$28 for an eligible ID.
01:A8B6   8  16   JML $00DB67       ; Tail transfer to the same slot clearing service.
```

### 01:9C6A

Cleanup predicate on the referenced pickup record.

```asm
; Source    M   X   Instruction       Interpretation
01:9C6A   8  16   LDA $000A,X       ; Load the slot's current ID through absolute indexed addressing. No active-byte check here.
01:9C6D   8  16   CMP #$01
01:9C6F   8  16   BEQ $01:9C79      ; ID $01 returns with Z set.
01:9C71   8  16   CMP #$02
01:9C73   8  16   BEQ $01:9C79      ; ID $02 also returns with Z set.
01:9C75   8  16   CMP #$04
01:9C77   8  16   BEQ $01:9C79      ; The zero-length branch and fallthrough both reach RTS, preserving Z from CMP #$04.
01:9C79   8  16   RTS               ; Z is set for IDs $01, $02 or $04 and clear otherwise.
```

### 00:DB67

Release the hook record after processing its pickup.

```asm
; Source    M   X   Instruction       Interpretation
00:DB67   8  16   REP #$20
00:DB69  16  16   STZ $00           ; Clear the active byte and routine as one word.
00:DB6B  16  16   STZ $02           ; Clear phase and adjacent substate as one word.
00:DB6D  16  16   STZ $0E           ; Clear the word at +$0E.
00:DB6F  16  16   STZ $2C           ; Clear the word at +$2C. These stores spare fractions +$04 and +$07 and the saved pointer +$3D.
00:DB71  16  16   SEP #$20          ; Restore byte accumulator. X width is unchanged on this path.
00:DB73   8  16   RTL
```

## Sources

- `docs/parity/x2-strike-chain/README.md`
- `EnemyExtractor/PlayerWeaponExtractor.StrikeChain.cs`
- `XSharpShared/Engine/Players/X2/X2StrikeChainControl.cs`
- `XSharp/Engine/Entities/Weapons/X2StrikeChainWeapon.cs`
- `XSharp.Tests/X2StrikeChainTests.cs`

## Open questions

- Static only. The existing X2StrikeChainControl.Invalid consumes host inhibition and facing. X2StrikeChainWeapon derives those from player state predicates and wall sliding. Exact equivalence to the eight action bytes and player +$11 bit 6 needs a per-action comparison.
- The host exposes SpecialWeaponGunOrigin through the current player adapter. Compare initial +$3C placement, the $1F44 refresh, and the later charged $01:A79D call to $01:892B when the two selectors differ. No replay has established whether a difference occurs in gameplay.
- The normal data bank $06 is consistent with the startup bank load at $00:8038..803B and the documented muzzle pairs. These helpers do not install or verify DBR. The admissible selector set and every writer of $1F44 are outside this slice.
- Cleanup checks a nonzero saved address and eligible ID without checking occupancy or attachment ownership. The host instead keeps a collector reference. Slot reuse before cleanup is a test case, not a demonstrated divergence.
- Resetting player integer position in the host may involve additional physics. Confirm fractional retention, distance boundaries 11, 12, 63, 64, 127 and 128, and gun equality in both directions. No emulator or managed tests were run.
