# X2 — Saved firing pose, initial muzzle position and X-only buster tracking

The X2 USA long-call helper at $01:892B reads the pose byte cached in the weapon, takes facing from weapon +$11 bit 6, and adds signed pixel offsets to the player's current integer coordinates. The horizontal table byte is unsigned until facing is applied. The vertical byte is sign-extended. Neither the player's fractions nor the slot's fractions are copied. The slot retains its original fractions. Two busters use different entry points to track only X during preparation. ID $01 skips Y at $01:891D after an explicit initial Y write in its caller. ID $03 initializes through $01:892B, then jumps to $01:8C07, whose return leaves A wide. X2BusterControl.cs reflects this distinction. The interpretation of $01:88ED in x2-arm-buster-source.json would incorrectly imply Y tracking if applied to the actual ID $03 preparation path.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player direct page | +$0F | 1 | Animation flag byte. Low nibble is sampled twice around the script selection call on the phase-dependent path. | `08:B775`, `08:B777`, `08:B781`, `08:B783` |
| Player direct page | +$13 | 1 | Animation countdown preserved across a phase-dependent request. | `08:B76F`, `08:B793` |
| Global low RAM | $1F44 | 1 | Shared mirror of the doubled selector. $01:892B obtains its own saved copy from the weapon. | `08:B78D`, `01:892B` |
| Weapon direct page | +$3C | 1 | Even byte offset, equal to twice the selected pair number modulo 256 on the reviewed producer. All three placement routines use the byte without scaling. | `08:B78A`, `01:892B`, `01:88ED`, `01:8C07` |
| Weapon direct page | +$11 | 1 | Facing occupies bit 6. A 16-bit BIT at +$10 reads it into V. A set bit selects positive displacement. | `01:9871`, `01:A6F3`, `01:8AEB`, `01:88E9`, `01:8949`, `01:890B`, `01:8C25` |
| Weapon direct page | +$38 | 1 | Strike Chain's separate copy of facing, either $00 or $40. The shared placement code reads +$11 instead. | `01:9875`, `01:A6F7` |
| Weapon direct page | +$05 | 2 | Integer X in pixels, computed with word wrap. The adjacent fraction at +$04 is never part of these stores. | `01:8955`, `01:8917`, `01:8C31` |
| Weapon direct page | +$08 | 2 | Integer Y in pixels, with fraction at +$07 preserved. ID $01 initializes it in the caller. ID $03 initializes it in the long helper. Neither reviewed buster preparation branch follows later player Y motion. | `01:895E`, `01:8926`, `01:867E` |
| Global low RAM | $09DD | 2 | Player integer X in pixels. Only the two integer bytes are read when adding the facing-dependent displacement. | `01:8952`, `01:8914`, `01:8C2E` |
| Global low RAM | $09E0 | 2 | Player integer Y in pixels. The initial placement reads this word at execution time. | `01:8957`, `01:891F`, `01:8678` |
| Global low RAM | $0000 | 2 | Request phase uses low byte for controller base and high byte for saved countdown. In the later placement phase the same word holds zero-extended horizontal magnitude. | `08:B6E7`, `08:B771`, `08:B786`, `08:B790`, `01:8930`, `01:8933`, `01:8946` |
| Global low RAM | $0002 | 2 | Sign-extended vertical displacement in pixels. ID $01 consumes the scratch word in its initializer even though the common buster routine skips the Y store. | `01:8936`, `01:893C`, `01:8941`, `01:895B`, `01:88FE`, `01:8903`, `01:867B` |
| Data bank $06, gun offset pairs | $B5F6 | 146 | The 73 pairs in the arm-buster extraction occupy $B5F6 through $B687. Within each two-byte entry, horizontal magnitude is unsigned and vertical displacement is signed. The next documented table begins at $B688. This span comes from local extraction metadata. | `01:892D`, `01:8939`, `01:88EF`, `01:88FB`, `01:8C09`, `01:8C15` |
| Weapon direct page | +$0A | 1 | Weapon ID, dispatched as a doubled byte offset. ID $01 selects the semi-charged preparation branch and ID $03 selects the charged branch. | `00:D100`, `01:88D3`, `01:8919`, `01:891B` |
| Weapon direct page | +$01 | 1 | Even main routine offset. Both reviewed initializers set two for active updates. | `01:8658`, `01:88CF`, `01:8AC7`, `01:8AD9` |
| Weapon direct page | +$02 | 1 | Even secondary offset. Zero prepares the shot and two selects the following phase on the next dispatch. | `01:86AD`, `01:86DB`, `01:8B04`, `01:8B3A` |
| Weapon direct page | +$03 | 1 | First-entry latch for each preparation or flight phase. | `01:86C9`, `01:86CD`, `01:86DD`, `01:8B26`, `01:8B2A`, `01:8B3C` |
| Weapon direct page | +$0F | 1 | Animation flag byte. Bit 7 selects the next state. The low seven bits also supply the ID $01 collision descriptor byte offset. | `01:86D5`, `01:86E8`, `01:86EA`, `01:8B34` |
| Global low RAM | $09E9 | 1 | Player flags sampled during weapon initialization. Bit 6 supplies firing direction. | `01:986A`, `01:A6EC`, `01:88E1`, `01:8AE4` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `08:97D9` | `E7 B6` | `08` | `08:B6E7` | `08:97D8` | Walking request supplies base nine. |
| `08:B77E` | `5A C6` | `08` | `08:C65A` | `08:B77D` | Select the firing script between two flag samples. |
| `01:892E` | `F6 B5` | `06` | `06:B5F6` | `01:892D` | Absolute indexed operand names the horizontal column. DB supplies bank $06. X is the already doubled offset. |
| `01:893A` | `F7 B5` | `06` | `06:B5F7` | `01:8939` | Absolute indexed operand selects the vertical column of the same two-byte records. |
| `01:9878` | `2B 89 01` | encoded | `01:892B` | `01:9877` | Ordinary Strike Chain placement. |
| `01:A6FA` | `2B 89 01` | encoded | `01:892B` | `01:A6F9` | Charged Strike Chain placement. |
| `01:A79E` | `2B 89 01` | encoded | `01:892B` | `01:A79D` | Charged placement after the animation advance. |
| `00:F90F` | `5E F9` | `00` | `00:F95E` | `00:D104` | ID $01, indexed word at $F90D + 2. |
| `00:F913` | `68 F9` | `00` | `00:F968` | `00:D104` | ID $03, indexed word at $F90D + 6. |
| `00:F95F` | `58 86 01` | encoded | `01:8658` | `00:F95E` | Long operand for the semi-charged buster. |
| `00:F969` | `C7 8A 01` | encoded | `01:8AC7` | `00:F968` | Long operand for the charged buster. |
| `01:8662` | `6C 86` | `01` | `01:866C` | `01:865A` | Program-bank main table, byte offset zero for ID $01 initialization. |
| `01:8664` | `AD 86` | `01` | `01:86AD` | `01:865A` | Main table, byte offset two for ID $01 activity. |
| `01:866D` | `CD 88` | `01` | `01:88CD` | `01:866C` | Local initializer falls through to the buster placement calculation. |
| `01:86C5` | `C9 86` | `01` | `01:86C9` | `01:86AF` | Secondary table, first word for ID $01 preparation. |
| `01:86E4` | `ED 88` | `01` | `01:88ED` | `01:86E3` | Direct re-entry below the shared initializer preserves existing slot flags. |
| `01:8ACD` | `D7 8A` | `01` | `01:8AD7` | `01:8AC9` | Program-bank main table, first word for ID $03 initialization. |
| `01:8ACF` | `04 8B` | `01` | `01:8B04` | `01:8AC9` | Main table, byte offset two for ID $03 activity. |
| `01:8AEE` | `2B 89 01` | encoded | `01:892B` | `01:8AED` | The charged buster initially writes both integer coordinates. |
| `01:8B22` | `26 8B` | `01` | `01:8B26` | `01:8B06` | Secondary table, first word for ID $03 preparation. |
| `01:8B43` | `07 8C` | `01` | `01:8C07` | `01:8B42` | Local JMP operand. The tail target returns via the earlier indexed JSR. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:8036

Establish the initial data bank. REP #$30 at $00:801E precedes this setup.

```asm
; Source    M   X   Instruction       Interpretation
00:8036  16  16   SEP #$30          ; Use byte A and indexes for the bank change.
00:8038   8   8   LDA #$06          ; Select $06 for data accessed outside the program bank.
00:803A   8   8   PHA
00:803B   8   8   PLB               ; Pop the bank byte into DB. The reviewed placement code inherits DB.
```

### 08:97CC

Walking controller supplies selector base nine to a phase-dependent request.

```asm
; Source    M   X   Instruction       Interpretation
08:97CC   8   8   LDA $59
08:97CE   8   8   BNE $08:97D6      ; A nonzero +$59 takes the request path immediately.
08:97D0   8   8   LDA $3B
08:97D2   8   8   BIT #$40          ; Otherwise test controller flag $40.
08:97D4   8   8   BEQ $08:97DB      ; Skip the call when neither condition holds.
08:97D6   8   8   LDA #$09          ; This selector is a pair number before phase addition and doubling.
08:97D8   8   8   JSR $B6E7         ; Enter the phase-aware request routine with A = 9.
```

### 08:B6E7

Save the incoming controller base before checking admission.

```asm
; Source    M   X   Instruction       Interpretation
08:B6E7   8   8   STA $0000         ; The byte at global $0000 belongs to the player request here. Placement reuses the same scratch later.
```

### 08:B76F

Accepted phase-dependent request. The word-sized slot index survives the animation selection call.

```asm
; Source    M   X   Instruction       Interpretation
08:B76F   8  16   LDA $13           ; Read the previous animation countdown. The successful allocator path leaves X wide, as also shown by LDY #$0000 at $08:B746.
08:B771   8  16   STA $0001         ; Save the countdown for restoration after script selection.
08:B774   8  16   PHX               ; Preserve the slot address on the stack.
08:B775   8  16   LDA $0F           ; Sample the outgoing animation flag.
08:B777   8  16   AND #$0F          ; Only its low nibble contributes to the selector.
08:B779   8  16   CLC
08:B77A   8  16   ADC $0000         ; Add the saved controller base without carry in.
08:B77D   8  16   JSR $C65A         ; The wrapper calls $08:C690, which stores a script flag into +$0F at $08:C6CD and restores processor status.
08:B780   8  16   PLX               ; Recover the 16-bit weapon slot index.
08:B781   8  16   LDA $0F           ; Read +$0F again after the call. Do not assume the two flag samples are equal.
08:B783   8  16   AND #$0F          ; Keep just the new low nibble.
08:B785   8  16   CLC
08:B786   8  16   ADC $0000         ; Add the original controller base again.
08:B789   8  16   ASL A             ; Double the sum in byte A. This produces an even byte offset, with wrap at 256.
08:B78A   8  16   STA $003C,X       ; Publish the selected offset to the weapon record before the later weapon pass.
08:B78D   8  16   STA $1F44         ; Mirror the same offset in global $1F44. The long placement helper uses the slot copy.
08:B790   8  16   LDA $0001         ; Recover the saved countdown.
08:B793   8  16   STA $13           ; Restore timing even though the active script changed.
```

### 01:892B

Shared long-call placement. D addresses the weapon slot and DB selects the $06 table. No index-width change occurs here.

```asm
; Source    M   X   Instruction       Interpretation
01:892B   8   8   LDX $3C           ; Read the saved byte offset directly into X. There is no further doubling or range check.
01:892D   8   8   LDA $B5F6,X       ; Fetch unsigned horizontal magnitude from DB:$B5F6 + X.
01:8930   8   8   STA $0000         ; Store the magnitude in the low scratch byte.
01:8933   8   8   STZ $0001         ; Zero-extend horizontal magnitude to a word.
01:8936   8   8   STZ $0003         ; Start with a zero high byte for vertical displacement.
01:8939   8   8   LDA $B5F7,X       ; Read the adjacent signed vertical byte.
01:893C   8   8   STA $0002         ; Store vertical displacement low byte. STA leaves the load's sign flag intact.
01:893F   8   8   BPL $01:8944      ; A nonnegative offset needs no sign extension.
01:8941   8   8   DEC $0003         ; Decrement zero to $FF for a negative vertical displacement.
01:8944   8   8   REP #$20          ; Widen A for word arithmetic. X stays 8-bit.
01:8946  16   8   LDA $0000
01:8949  16   8   BIT $10           ; BIT reads a word at +$10. V now reflects bit 6 of +$11.
01:894B  16   8   BVS $01:8951      ; The set bit keeps positive horizontal magnitude for right-facing shots.
01:894D  16   8   EOR #$FFFF        ; Complement then increment to negate the word for left-facing shots.
01:8950  16   8   INC A
01:8951  16   8   CLC               ; Clear carry before adding the signed displacement.
01:8952  16   8   ADC $09DD         ; Use the player integer X at execution time.
01:8955  16   8   STA $05           ; Replace only the weapon's integer X. Slot +$04 survives.
01:8957  16   8   LDA $09E0         ; Fetch the current player integer Y.
01:895A  16   8   CLC
01:895B  16   8   ADC $0002         ; Add the sign-extended vertical displacement independently of facing.
01:895E  16   8   STA $08           ; Replace only the weapon's integer Y. Slot +$07 survives.
01:8960  16   8   SEP #$20          ; Restore byte A for these callers. The routine ends with RTL.
01:8962   8   8   RTL
```

### 01:986A

Ordinary Strike Chain supplies direction immediately before the long placement call.

```asm
; Source    M   X   Instruction       Interpretation
01:986A   8   8   LDA $09E9         ; Read the player flags in the weapon pass.
01:986D   8   8   AND #$70          ; Retain the three bits in mask $70.
01:986F   8   8   ORA #$06
01:9871   8   8   STA $11           ; Store the merged flags, including facing at bit 6.
01:9873   8   8   AND #$40
01:9875   8   8   STA $38           ; Cache a separate facing-only byte. The shared helper reads +$11 instead.
01:9877   8   8   JSL $01892B       ; Place both integer coordinates using the saved slot pose.
```

### 01:A6EC

Charged Strike Chain uses the same interface.

```asm
; Source    M   X   Instruction       Interpretation
01:A6EC   8   8   LDA $09E9         ; Read current player flags.
01:A6EF   8   8   AND #$70
01:A6F1   8   8   ORA #$06
01:A6F3   8   8   STA $11           ; Copy the facing bit into the weapon's flag byte.
01:A6F5   8   8   AND #$40
01:A6F7   8   8   STA $38           ; Store an isolated copy at +$38.
01:A6F9   8   8   JSL $01892B       ; Run the full placement before the charged velocity setup.
```

### 01:A799

A second charged launch path can refresh both coordinates.

```asm
; Source    M   X   Instruction       Interpretation
01:A799   8   8   JSL $08C673       ; Advance the animation through a status-preserving helper.
01:A79D   8   8   JSL $01892B       ; Repeat the long placement, rereading the current player words while indexing with the slot's saved pose.
01:A7A1   8   8   RTS               ; Return to the local caller.
```

### 00:D100

Identify the buster IDs by the weapon dispatch table. The scheduler narrows A at $00:D0FA and uses byte indexes.

```asm
; Source    M   X   Instruction       Interpretation
00:D100   8   8   LDA $0A           ; Read the slot ID after the scheduler has selected its direct page.
00:D102   8   8   ASL A             ; Double the ID to select a word in the program bank.
00:D103   8   8   TAX
00:D104   8   8   JMP ($F90D,X)     ; ID $01 selects $00:F95E and ID $03 selects $00:F968.
```

### 00:F95E

ID $01 trampoline.

```asm
; Source    M   X   Instruction       Interpretation
00:F95E   8   8   JSL $018658       ; Call the semi-charged buster state machine.
00:F962   8   8   RTS
```

### 00:F968

ID $03 trampoline.

```asm
; Source    M   X   Instruction       Interpretation
00:F968   8   8   JSL $018AC7       ; Call the charged buster state machine.
00:F96C   8   8   RTS
```

### 01:8658

Semi-charged buster dispatch.

```asm
; Source    M   X   Instruction       Interpretation
01:8658   8   8   LDX $01           ; Read an even routine offset from the slot.
01:865A   8   8   JSR ($8662,X)     ; Offset zero initializes. Offset two enters the active substate dispatcher.
```

### 01:866C

ID $01 initializes X through the common buster code and then sets Y explicitly.

```asm
; Source    M   X   Instruction       Interpretation
01:866C   8   8   JSR $88CD         ; The shared buster initializer signs the Y offset and leaves it in scratch for this caller.
01:866F   8   8   INC $0A55         ; Increment the global byte without altering placement scratch.
01:8672   8   8   LDA #$FF
01:8674   8   8   STA $10           ; Store $FF in the low byte of the flag pair.
01:8676   8   8   REP #$21          ; Widen A and clear carry before the explicit Y calculation.
01:8678  16   8   LDA $09E0         ; Read the current player integer Y.
01:867B  16   8   ADC $0002         ; Consume the offset left by $01:88ED.
01:867E  16   8   STA $08           ; Initialize integer Y even though the ID comparison in $01:891D skipped its store.
01:8680  16   8   LDA #$B5DE
01:8683  16   8   STA $20           ; Bind the initial collision descriptor.
01:8685  16   8   LDA #$9BFC
01:8688  16   8   STA $31           ; Write the secondary table address into the slot.
01:868A  16   8   LDA #$0600
01:868D  16   8   BIT $10           ; Test the same facing bit as the placement routine.
01:868F  16   8   BVS $01:8694      ; Keep +$0600 for a rightward shot. Otherwise use -$0600.
01:8691  16   8   LDA #$FA00
01:8694  16   8   STA $1A           ; Store signed horizontal speed in 1/256 pixel units per update.
01:8696  16   8   STZ $1C           ; Clear vertical speed.
```

### 01:86AD

Active ID $01 substate dispatch.

```asm
; Source    M   X   Instruction       Interpretation
01:86AD   8   8   LDX $02           ; Read the even secondary state.
01:86AF   8   8   JSR ($86C5,X)     ; Secondary state zero selects the preparation path.
```

### 01:86C9

During ID $01 preparation, continue tracking the player's integer X after advancing the animation.

```asm
; Source    M   X   Instruction       Interpretation
01:86C9   8   8   LDX $03
01:86CB   8   8   BNE $01:86D5      ; Skip script initialization when the substate latch has already advanced.
01:86CD   8   8   INC $03           ; Mark initialization done.
01:86CF   8   8   LDA #$00
01:86D1   8   8   JSL $08C690       ; Start script zero via the status-preserving selector.
01:86D5   8   8   LDA $0F
01:86D7   8   8   BPL $01:86DF      ; While the marker is clear, skip the transition but still advance and refresh X.
01:86D9   8   8   LDA #$02
01:86DB   8   8   STA $02           ; Select the next secondary state before this update's tracking.
01:86DD   8   8   STZ $03           ; Clear the latch for the next state.
01:86DF   8   8   JSL $08C673       ; Advance the animation with caller widths restored on return.
01:86E3   8   8   JSR $88ED         ; Enter the shared arithmetic below its initializer. ID $01 skips the Y write.
01:86E6   8   8   REP #$20          ; Widen A again after the helper's SEP #$20.
01:86E8  16   8   LDA $0F
01:86EA  16   8   AND #$007F        ; Only the low seven flag bits contribute to the collision descriptor offset.
01:86ED  16   8   CLC
01:86EE  16   8   ADC #$B5DE        ; Add that byte offset to the semi-charged descriptor base.
01:86F1  16   8   STA $20           ; Store the descriptor address.
01:86F3  16   8   SEP #$20          ; Restore byte A for the caller.
01:86F5   8   8   RTS
```

### 01:88CD

Buster-specific initializer. Later tracking calls enter at $01:88ED below these writes.

```asm
; Source    M   X   Instruction       Interpretation
01:88CD   8   8   LDA #$02
01:88CF   8   8   STA $01           ; Set the active routine to two.
01:88D1   8   8   LDY #$04          ; Default the low flag bits to $04.
01:88D3   8   8   LDA $0A
01:88D5   8   8   CMP #$01
01:88D7   8   8   BNE $01:88DB      ; ID $01 selects $06 instead.
01:88D9   8   8   LDY #$06
01:88DB   8   8   STY $0000         ; Save the low-bit contribution in shared scratch.
01:88DE   8   8   LDX $1FAD
01:88E1   8   8   LDA $09E9
01:88E4   8   8   AND #$70          ; Retain player flag bits 4 through 6.
01:88E6   8   8   ORA $0000
01:88E9   8   8   STA $11           ; Publish the facing bit and local low bits together.
01:88EB   8   8   STZ $30           ; Clear the slot contact inhibit and fall through.
```

### 01:88ED

Local buster calculation. ID $01 skips the final Y write, while the signed offset remains available to its initializer.

```asm
; Source    M   X   Instruction       Interpretation
01:88ED   8   8   LDX $3C           ; Use the pose saved in the weapon.
01:88EF   8   8   LDA $B5F6,X       ; Read horizontal magnitude.
01:88F2   8   8   STA $0000         ; Store its low byte.
01:88F5   8   8   STZ $0001         ; Zero-extend the horizontal magnitude.
01:88F8   8   8   STZ $0003         ; Initialize the vertical high byte to zero.
01:88FB   8   8   LDA $B5F7,X       ; Fetch signed vertical displacement.
01:88FE   8   8   STA $0002         ; Retain the offset even on the ID $01 path.
01:8901   8   8   BPL $01:8906      ; Skip the high-byte decrement for nonnegative offsets.
01:8903   8   8   DEC $0003         ; Sign-extend negative Y.
01:8906   8   8   REP #$20          ; Switch to word arithmetic.
01:8908  16   8   LDA $0000
01:890B  16   8   BIT $10           ; Test slot +$11 bit 6 through the high byte of the flag word.
01:890D  16   8   BVS $01:8913      ; Right-facing uses the magnitude unchanged.
01:890F  16   8   EOR #$FFFF        ; Complement and increment to form the left-facing offset.
01:8912  16   8   INC A
01:8913  16   8   CLC
01:8914  16   8   ADC $09DD         ; Add the player's current integer X.
01:8917  16   8   STA $05           ; Write only the integer word at +$05.
01:8919  16   8   LDX $0A           ; Read weapon ID with X still 8-bit.
01:891B  16   8   CPX #$01
01:891D  16   8   BEQ $01:8928      ; ID $01 skips all Y arithmetic here, including on repeated preparation updates.
01:891F  16   8   LDA $09E0         ; The fall-through path reads the player's Y. ID $03 uses a different routine during preparation.
01:8922  16   8   CLC
01:8923  16   8   ADC $0002
01:8926  16   8   STA $08           ; Only the fall-through path stores integer Y.
01:8928  16   8   SEP #$20          ; Restore byte A before the local return.
01:892A   8   8   RTS
```

### 01:8AC7

Charged buster dispatch.

```asm
; Source    M   X   Instruction       Interpretation
01:8AC7   8   8   LDX $01           ; Select an even routine offset from +$01.
01:8AC9   8   8   JSR ($8ACD,X)     ; Offset zero selects the full initial placement. Offset two enters the secondary dispatch.
01:8ACC   8   8   RTL
```

### 01:8AD7

ID $03 uses the shared long-call helper at initialization, before X-only tracking begins.

```asm
; Source    M   X   Instruction       Interpretation
01:8AD7   8   8   LDA #$02
01:8AD9   8   8   STA $01           ; Advance the main routine to two.
01:8ADB   8   8   STA $30           ; Set the initial contact inhibit.
01:8ADD   8   8   INC $0A55         ; Increment the same global byte touched in ID $01 initialization.
01:8AE0   8   8   LDA #$FF
01:8AE2   8   8   STA $10           ; Write the low byte of the flag pair.
01:8AE4   8   8   LDA $09E9         ; Read the player's current flags.
01:8AE7   8   8   AND #$70
01:8AE9   8   8   ORA #$06
01:8AEB   8   8   STA $11           ; Copy facing into weapon +$11.
01:8AED   8   8   JSL $01892B       ; Set integer X and Y once through the long-call placement helper.
01:8AF1   8   8   LDA #$C1
01:8AF3   8   8   STA $31           ; Store the low byte of a secondary table address.
01:8AF5   8   8   LDA #$9C
01:8AF7   8   8   STA $32           ; Complete the word $9CC1.
01:8AF9   8   8   LDA #$9E
01:8AFB   8   8   STA $16           ; Select the charged sprite record.
01:8AFD   8   8   RTS
```

### 01:8B04

Select ID $03 preparation or flight.

```asm
; Source    M   X   Instruction       Interpretation
01:8B04   8   8   LDX $02           ; Load the secondary routine byte.
01:8B06   8   8   JSR ($8B22,X)     ; Offset zero calls $8B26. That path returns here with a wide accumulator through the tail jump to $8C07.
```

### 01:8B26

ID $03 preparation switches state at the marker but still executes one last horizontal refresh on that update.

```asm
; Source    M   X   Instruction       Interpretation
01:8B26   8   8   LDX $03
01:8B28   8   8   BNE $01:8B34      ; Skip first-entry setup on subsequent updates.
01:8B2A   8   8   INC $03           ; Advance the initialization latch.
01:8B2C   8   8   STZ $30           ; Clear the contact inhibit.
01:8B2E   8   8   LDA #$00
01:8B30   8   8   JSL $08C690       ; Start the preparation script with byte widths restored on return.
01:8B34   8   8   LDA $0F
01:8B36   8   8   BPL $01:8B3E      ; A clear marker skips the transition.
01:8B38   8   8   LDA #$02
01:8B3A   8   8   STA $02           ; Select the flight substate for the following dispatch.
01:8B3C   8   8   STZ $03           ; Reset its entry latch.
01:8B3E   8   8   JSL $08C673       ; Advance the animation before repositioning.
01:8B42   8   8   JMP $8C07         ; Tail-jump to the separate X-only calculation. This path never reaches the conditional Y store at $01:8926.
```

### 01:8C07

Charged X-only tracking helper. It prepares both offsets but consumes only X.

```asm
; Source    M   X   Instruction       Interpretation
01:8C07   8   8   LDX $3C           ; Read the same slot pose as the initial placement.
01:8C09   8   8   LDA $B5F6,X       ; Fetch horizontal magnitude.
01:8C0C   8   8   STA $0000         ; Prepare horizontal scratch.
01:8C0F   8   8   STZ $0001         ; Zero-extend it.
01:8C12   8   8   STZ $0003         ; Clear vertical high byte.
01:8C15   8   8   LDA $B5F7,X       ; Fetch the second byte of the same pair.
01:8C18   8   8   STA $0002         ; Write the Y offset to scratch only.
01:8C1B   8   8   BPL $01:8C20      ; Skip sign extension for nonnegative Y.
01:8C1D   8   8   DEC $0003         ; Complete the signed scratch word for negative Y.
01:8C20   8   8   REP #$20          ; Widen A. No matching SEP occurs before this RTS.
01:8C22  16   8   LDA $0000
01:8C25  16   8   BIT $10           ; Read facing from the high byte of the flags.
01:8C27  16   8   BVS $01:8C2D      ; Keep the positive magnitude for rightward placement.
01:8C29  16   8   EOR #$FFFF        ; Negate the horizontal displacement for leftward placement.
01:8C2C  16   8   INC A
01:8C2D  16   8   CLC
01:8C2E  16   8   ADC $09DD         ; Read the current player X, without reading player Y.
01:8C31  16   8   STA $05           ; Replace only integer X. Launch Y and both slot fractions survive.
01:8C33  16   8   RTS               ; Return directly to $01:8B09 with 16-bit A and 8-bit indexes.
```

## Sources

- `docs/parity/x2-strike-chain/README.md`
- `docs/parity/x2-arm-buster-source.json`
- `docs/parity/x2-buster-flight-source.json`
- `XSharp/Engine/Entities/PlayerGunOrigin.cs`
- `XSharpShared/Engine/Players/X2/X2BusterControl.cs`
- `XSharpShared/Engine/Players/X2/BusterAnimationData.cs`
- `XSharpShared/Engine/Players/X2/X2ArmBusterControl.cs`
- `XSharpShared/Engine/Players/X2/X2ArmBusterData.g.cs`
- `XSharp.Tests/X2WeaponLaunchTests.cs`
- `XSharp.Tests/X2BusterControlTests.cs`
- `XSharp.Tests/X2ArmBusterTests.cs`

## Open questions

- The occupancy checks, weapon selection and fixed-pose request path between the sampled controller inputs and placement are outside this review. No claim is made that every request writes a fresh +$3C.
- Two managed tables matched the local ROM prefix byte for byte. BusterAnimationData has 64 pairs and X2ArmBusterData has 73 pairs. The code at $01:892B has no parity or bounds check on its byte index. The managed limits do not prove which offsets are reachable for each pose.
- The project metadata describes observations after player integration and before world pushout. This review establishes which words the code reads. The precise update schedule, all live DB values and all player poses have not been traced here.
- X2WeaponLaunchOrigin in PlayerGunOrigin.cs can return the reserved origin when integration, scheduling or pose prerequisites are missing. Its fraction retention depends on original object slots. The native placement helper writes integer words unconditionally.
