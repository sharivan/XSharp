# X3 — Dash effect $0B allocation, scheduling and retirement

In X3 USA, the $04:86F4 tail jump passes subtype zero to $04:B497 when action $0E sets marker bit zero and $1FD1 bit two is clear. Ground, horizontal air and upward dashes pass 1, 2 and 3 through three short calls. It reserves a small effect slot only when player +$B6 is zero and the allocator finds space. The producer writes neither position nor animation state. The first effect update takes the integer player position, retains the slot fractions and sets bit 7 of the active byte. That bit determines whether the alternate pool pass can run the effect. Subtypes 0, 1 and 2 return directly after animation setup. Subtype 3 immediately tests the current player action and animation marker and can advance its clock in the same call. Subsequent updates only track player coordinates for subtype zero.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| X3 player direct page $09D8 | +$0F | 1 | Player animation flags. Bit 6 triggers a request, with no edge filtering in the reviewed callers. | `04:8AA8`, `04:8B22` |
| X3 player direct page $09D8 | +$69 | 1 | Flags combined with +$A2 before the effect is initialized. Only bits 4..6 survive the effect mask. | `04:B4AE` |
| X3 player direct page $09D8 | +$A2 | 1 | Other source byte for the new effect flags. | `04:B4AC` |
| X3 player direct page $09D8 | +$B6 | 1 | Any nonzero value at $0A8E suppresses the request before scratch or pool access. | `04:B497` |
| Shared low RAM | $0000 | 1 | Temporary subtype byte used across the pool search. The inhibited path leaves it unchanged. | `04:B49B`, `04:B4B3` |
| Shared low RAM | $1F29 | 1 | Pool control. Zero selects a full update. A nonzero value only dispatches handlers for records with bit 7 of +$00 set. | `80:DA16` |
| Shared low RAM | $09DA | 1 | Current player action at +$02. This is compared with the subtype-specific lifetime gate on every continuing effect update. | `01:F613` |
| Shared low RAM | $09DD | 2 | Integer player X in pixels. Sampled at effect initialization and again only for subtype zero. | `01:F5D6`, `01:F607` |
| Shared low RAM | $09E0 | 2 | Integer player Y in pixels, sampled independently of the prior contents of the effect slot. | `01:F5DB`, `01:F60C` |
| X3 effect slot at $1818 + $20 times slot index | +$00 | 1 | Active byte. Allocation changes zero to one. Initialization sets bit 7. The restricted pass dispatches only active records with that bit set. The allocator tests this byte together with +$01. | `04:B4A4`, `80:DB0F`, `80:DB34`, `01:F5C4`, `02:D92A` |
| X3 effect slot at $1818 + $20 times slot index | +$01 | 1 | Initialization latch. Zero on allocation, incremented once when first dispatched. The word clear at removal resets both +$00 and +$01. | `01:F5BC`, `01:F5C0`, `02:D92A` |
| X3 effect slot at $1818 + $20 times slot index | +$05 | 2 | Whole-pixel X. The producer does not assign it and initialization does not overwrite the fractional byte at +$04. | `01:F5D9`, `01:F60A` |
| X3 effect slot at $1818 + $20 times slot index | +$08 | 2 | Whole-pixel Y. The fractional byte at +$07 is left untouched. | `01:F5DE`, `01:F60F` |
| X3 effect slot at $1818 + $20 times slot index | +$0A | 1 | Effect ID $0B doubles to $16 for the bank $80 dispatch word. | `04:B4A9`, `80:DB17`, `80:DB3E` |
| X3 effect slot at $1818 + $20 times slot index | +$0B | 1 | Subtype byte. Requests 1 and 2 select group $60 and subtype 3 uses $39. The separate subtype-zero update refreshes coordinates. | `04:B4B6`, `01:F5E2`, `01:F5F8`, `01:F601` |
| X3 effect slot at $1818 + $20 times slot index | +$0E | 1 | Visibility. The full pass clears bit 7 before dispatch. Positive slots on the restricted pass can receive visibility processing only when this bit is already set. | `80:DB15`, `80:DB3C`, `80:DB47`, `02:D92E` |
| X3 effect slot at $1818 + $20 times slot index | +$0F | 1 | Current effect animation flags. A set bit 7 ends this effect at the next lifetime test before decrementing the remaining duration. | `01:F61B`, `04:B9A4`, `02:D92E` |
| X3 effect slot at $1818 + $20 times slot index | +$11 | 1 | Producer writes player +$A2 OR +$69. The handler keeps mask $70 and forces $02. | `04:B4B0`, `01:F5CC`, `01:F5D2` |
| X3 effect slot at $1818 + $20 times slot index | +$12 | 1 | Visibility-service index set to $02. | `01:F5CA` |
| X3 effect slot at $1818 + $20 times slot index | +$13 | 1 | Remaining duration in calls to the effect clock. Only the vertical subtype among the three reviewed callers can decrement it immediately after setup. | `04:B94E`, `04:B99E` |
| X3 effect slot at $1818 + $20 times slot index | +$14 | 2 | Group address during setup, then the current three-byte animation entry in bank $3F. | `04:B980`, `04:B994`, `04:B998`, `04:B958` |
| X3 effect slot at $1818 + $20 times slot index | +$16 | 1 | Animation group. $39 uses selector zero, $60 uses a subtype-indexed selector. | `01:F5EA`, `01:F5F6`, `04:B96E` |
| ROM bank $06 | $D8C7 | 3 | Three byte selectors for subtypes 0..2 in group $60. These are 0, 1 and 1. Subtype 3 bypasses this table. | `01:F5FA` |
| ROM bank $06 | $D8CA | 4 | Required player action by subtype 0..3. The four entries read $0E, $14, $54 and $68. No local range check precedes this comparison. | `01:F616` |
| ROM bank $3F | $DDA2 | 2 | Group $39 selector zero has offset $0002 and starts at $3F:DDA4. The marker is at $3F:DDB3 after five unmarked rows with duration two each. | `04:B994`, `04:B996` |
| ROM bank $3F | $DA11 | 4 | Group $60 selector words $0004 and $0015 lead to $3F:DA15 and $3F:DA26. Selector one reaches the marker at $3F:DA38 after unmarked durations 4, 2, 2, 2, 2 and 2. | `04:B994`, `04:B996` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `04:8AAF` | `97 B4` | `04` | `04:B497` | `04:8AAE` | Grounded dash passes subtype one. |
| `04:8B29` | `97 B4` | `04` | `04:B497` | `04:8B28` | Forward air dash passes subtype two. |
| `04:8C6E` | `97 B4` | `04` | `04:B497` | `04:8C6D` | Upward dash passes subtype three. |
| `04:B49F` | `59 D8 02` | encoded | `02:D859` | `04:B49E` | Search for the first free $20-byte effect record and return with a wide X index. |
| `80:DA1C` | `2C DB` | `80` | `80:DB2C` | `80:DA1B` | Restricted pass through the small-effect pool. |
| `80:DA21` | `07 DB` | `80` | `80:DB07` | `80:DA20` | Full pass through the small-effect pool. |
| `80:F5E7` | `BC F5 01` | encoded | `01:F5BC` | `80:F5E6` | The bank $80 call stub enters the effect handler in bank $01. |
| `01:F5EF` | `67 B9 04` | encoded | `04:B967` | `01:F5EE` | Install the vertical selector, then resume the effect handler. |
| `01:F5FE` | `67 B9 04` | encoded | `04:B967` | `01:F5FD` | Other subtypes use a tail jump that ends their first update. |
| `01:F620` | `28 D9 02` | encoded | `02:D928` | `01:F61F` | Release a record on an action mismatch or a marked animation. |
| `01:F624` | `36 D6 02` | encoded | `02:D636` | `01:F623` | Refresh visibility before advancing a surviving effect. |
| `01:F628` | `4A B9 04` | encoded | `04:B94A` | `01:F627` | Tail-call the frame clock and return to the stub. |
| `80:F53D` | `E6 F5` | `80` | `80:F5E6` | `80:DB1B` | The full effect pass doubles ID $0B and reads this bank-relative word at $80:F527 + $16. The restricted pass at $80:DB42 reads the same word. |
| `3F:80AB` | `A2 DD 3F` | encoded | `3F:DDA2` | `04:B97C` | Group $39 uses the long pointer at $3F:8000 + 3 times $39. The low word is read here and the bank at $04:B984. |
| `3F:8120` | `11 DA 3F` | encoded | `3F:DA11` | `04:B97C` | Group $60 uses the same three-byte directory format. The high byte read at $04:B984 selects bank $3F. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 04:8000

Establish the player direct page and the byte-mode calling convention.

```asm
; Source    M   X   Instruction       Interpretation
04:8000   8   8   PHP               ; Save incoming status.
04:8001   8   8   PHD               ; Preserve the preceding direct page.
04:8002   8   8   SEP #$30          ; Use eight-bit accumulator and indices for player dispatch.
04:8004   8   8   PEA $09D8         ; Push the player record address $09D8.
04:8007   8   8   PLD               ; Install the player record as the direct page.
```

### 04:8AA8

Ground dash requests subtype one.

```asm
; Source    M   X   Instruction       Interpretation
04:8AA8   8   8   BIT $0F           ; BIT copies bit 6 of the current animation flags to V.
04:8AAA   8   8   BVC $04:8AB1      ; Skip the request when V is clear.
04:8AAC   8   8   LDA #$01          ; The byte immediate selects subtype 1.
04:8AAE   8   8   JSR $B497         ; Request effect $0B, then resume the player animation path.
```

### 04:8B22

Forward air dash requests subtype two.

```asm
; Source    M   X   Instruction       Interpretation
04:8B22   8   8   BIT $0F           ; Read the current animation flag byte.
04:8B24   8   8   BVC $04:8B2B      ; Skip the effect when bit 6 is clear.
04:8B26   8   8   LDA #$02          ; Pass subtype 2.
04:8B28   8   8   JSR $B497         ; Call the shared producer with byte registers.
```

### 04:8C6B

Upward dash requests subtype three on the taken event path.

```asm
; Source    M   X   Instruction       Interpretation
04:8C6B   8   8   LDA #$03          ; The event gate at $04:8C61 tests bit 6 before the animation step. The selected branch supplies byte 3.
04:8C6D   8   8   JSR $B497         ; Request a slot on each qualifying update. This call has no previous-event comparison.
04:8C70   8   8   JMP $B8FB         ; Continue to the animation update independent of allocation success.
```

### 04:B497

Gate the request and search the small-effect pool.

```asm
; Source    M   X   Instruction       Interpretation
04:B497   8   8   LDY $B6           ; Read player +$B6 into Y without destroying the subtype in A.
04:B499   8   8   BNE $04:B4B9      ; Any nonzero value skips the scratch write and allocation.
04:B49B   8   8   STA $0000         ; Store the byte subtype in absolute $0000 across the search.
04:B49E   8   8   JSL $02D859       ; The allocator tests zero words at $1818 through $1CF8 in steps of $20. Both exits return M8/X16, with Z set on success.
```

### 04:B4A2

Use the 16-bit slot address with byte stores.

```asm
; Source    M   X   Instruction       Interpretation
04:B4A2   8  16   BNE $04:B4B9      ; An exhausted pool returns Z clear. No effect record is changed on failure.
04:B4A4   8  16   INC $0000,X       ; Increment the free slot low byte from zero to one. The high byte +$01 remains zero until dispatch.
04:B4A7   8  16   LDA #$0B
04:B4A9   8  16   STA $000A,X       ; Assign effect ID $0B to the new slot.
04:B4AC   8  16   LDA $A2           ; Read player +$A2.
04:B4AE   8  16   ORA $69           ; Combine with player +$69 using a bitwise OR.
04:B4B0   8  16   STA $0011,X       ; Save the raw combined flags, masked later during effect initialization.
04:B4B3   8  16   LDA $0000         ; Recover the subtype after the allocator changed A.
04:B4B6   8  16   STA $000B,X       ; Save the subtype in the record. Neither coordinate is copied on this path.
```

### 04:B4B9

Return through the same index-width reset on all paths.

```asm
; Source    M   X   Instruction       Interpretation
04:B4B9   8  16   SEP #$10          ; SEP #$10 restores eight-bit indices after the allocator and is harmless on the already narrow inhibited path.
04:B4BB   8   8   RTS               ; The caller does not receive a usable 16-bit slot address in X.
```

### 80:DA16

Choose the small-effect pass in the main scheduler.

```asm
; Source    M   X   Instruction       Interpretation
80:DA16   8   8   LDX $1F29         ; Inspect the byte at $1F29 separately from the following pool control at $1F2A.
80:DA19   8   8   BEQ $80:DA20      ; When zero call the full pass at $80:DA20.
80:DA1B   8   8   JSR $DB2C         ; A nonzero control selects the restricted pass.
80:DA1E   8   8   BRA $80:DA23      ; Skip the full pass after returning.
```

### 80:DA20

Schedule every occupied effect slot.

```asm
; Source    M   X   Instruction       Interpretation
80:DA20   8   8   JSR $DB07         ; Call the full pass. Its effects can include positive, newly allocated slots.
```

### 80:DB07

Visit all 40 small slots and dispatch each nonzero active byte.

```asm
; Source    M   X   Instruction       Interpretation
80:DB07   8   8   REP #$20          ; Widen A for a direct-page address.
80:DB09  16   8   LDA #$1818        ; Begin at $1818.
80:DB0C  16   8   TCD               ; Each iteration makes the effect record the direct page.
80:DB0D  16   8   SEP #$30          ; Reduce both register widths before reading the active byte and dispatch index.
80:DB0F   8   8   LDA $00
80:DB11   8   8   BEQ $80:DB1E      ; Skip a slot whose low active byte is zero.
80:DB13   8   8   LDA #$80
80:DB15   8   8   TRB $0E           ; Clear bit 7 of +$0E before dispatch, preserving its other bits.
80:DB17   8   8   LDA $0A           ; Use the effect ID in +$0A.
80:DB19   8   8   ASL A             ; Double in byte mode. ID $0B yields a byte index of $16.
80:DB1A   8   8   TAX
80:DB1B   8   8   JSR ($F527,X)     ; Read the program-bank word at $80:F527 + $16. There is no local range check.
80:DB1E   8   8   REP #$21          ; Set M16 and clear carry before stepping from the current direct page.
80:DB20  16   8   TDC
80:DB21  16   8   ADC #$0020        ; Advance by one $20-byte slot.
80:DB24  16   8   CMP #$1D18
80:DB27  16   8   BCC $80:DB0C      ; Continue while the next address is below $1D18.
80:DB29  16   8   SEP #$30          ; Return to byte mode after the last record.
80:DB2B   8   8   RTS               ; Return to the selected scheduler path.
```

### 80:DB2C

Restrict dispatch to active slots with bit 7 already set.

```asm
; Source    M   X   Instruction       Interpretation
80:DB2C   8   8   REP #$20
80:DB2E  16   8   LDA #$1818        ; Start at the same pool base.
80:DB31  16   8   TCD               ; Use the current record as direct page.
80:DB32  16   8   SEP #$30          ; Restore byte registers for slot flags.
80:DB34   8   8   LDA $00
80:DB36   8   8   BEQ $80:DB4F      ; Skip empty slots.
80:DB38   8   8   BPL $80:DB47      ; A positive status skips the handler. A new $01 slot cannot initialize in this pass.
80:DB3A   8   8   LDA #$80
80:DB3C   8   8   TRB $0E           ; Clear the prior visibility high bit for a dispatched slot.
80:DB3E   8   8   LDA $0A
80:DB40   8   8   ASL A
80:DB41   8   8   TAX
80:DB42   8   8   JSR ($F527,X)     ; Resolve the same effect word as in the full pass. Initialized $81 slots qualify.
80:DB45   8   8   BRA $80:DB4F      ; Advance without the alternate visibility-only path.
```

### 80:DB47

Refresh visibility conditionally for a positive slot, then step the pool.

```asm
; Source    M   X   Instruction       Interpretation
80:DB47   8   8   LDA $0E           ; Test the visibility byte on the nondispatch path.
80:DB49   8   8   BPL $80:DB4F      ; Leave the slot alone unless +$0E has bit 7 set.
80:DB4B   8   8   JSL $02D636       ; Refresh visibility without calling the effect handler.
80:DB4F   8   8   REP #$21          ; Clear carry and widen A for address addition.
80:DB51  16   8   TDC
80:DB52  16   8   ADC #$0020        ; Advance $20 bytes.
80:DB55  16   8   CMP #$1D18
80:DB58  16   8   BCC $80:DB31      ; Loop below the exclusive bound $1D18.
80:DB5A  16   8   SEP #$30          ; Restore byte widths.
80:DB5C   8   8   RTS               ; Return after the restricted pass.
```

### 80:F5E6

Bridge the short indexed call to the long effect routine.

```asm
; Source    M   X   Instruction       Interpretation
80:F5E6   8   8   JSL $01F5BC       ; The selected directory entry reaches this bank $80 stub. Call effect $0B in bank $01.
80:F5EA   8   8   RTS               ; Return to the caller of the indexed JSR.
```

### 01:F5BC

Initialize an effect at the current player position and split by subtype.

```asm
; Source    M   X   Instruction       Interpretation
01:F5BC   8   8   LDA $01
01:F5BE   8   8   BNE $01:F601      ; An initialized slot skips the setup and enters the update at $01:F601.
01:F5C0   8   8   INC $01           ; Set +$01 to one.
01:F5C2   8   8   LDA #$80
01:F5C4   8   8   TSB $00           ; Set bit 7 of the active byte, taking a fresh $01 record to $81.
01:F5C6   8   8   STZ $18           ; Clear +$18.
01:F5C8   8   8   LDA #$02
01:F5CA   8   8   STA $12           ; Set +$12 to two for the visibility service.
01:F5CC   8   8   LDA $11
01:F5CE   8   8   AND #$70          ; Retain only bits 4 through 6 of the producer flags.
01:F5D0   8   8   ORA #$02
01:F5D2   8   8   STA $11           ; Write the masked flags with bit 1 forced on.
01:F5D4   8   8   REP #$20          ; Use word copies for whole pixels.
01:F5D6  16   8   LDA $09DD
01:F5D9  16   8   STA $05           ; Copy player integer X into the slot, leaving +$04 untouched.
01:F5DB  16   8   LDA $09E0
01:F5DE  16   8   STA $08           ; Copy player integer Y, leaving +$07 untouched.
01:F5E0  16   8   SEP #$20          ; Return to a byte subtype test.
01:F5E2   8   8   LDA $0B
01:F5E4   8   8   CMP #$03
01:F5E6   8   8   BNE $01:F5F4      ; Every subtype other than three takes the table-selected initialization path.
01:F5E8   8   8   LDA #$39
01:F5EA   8   8   STA $16           ; Subtype 3 selects group $39.
01:F5EC   8   8   LDA #$00
01:F5EE   8   8   JSL $04B967       ; Install selector zero and return to this handler.
01:F5F2   8   8   BRA $01:F601      ; Run the ordinary lifetime check in this same dispatch.
```

### 01:F5F4

Initialize the other subtypes and return without an immediate update.

```asm
; Source    M   X   Instruction       Interpretation
01:F5F4   8   8   LDA #$60
01:F5F6   8   8   STA $16           ; Assign group $60.
01:F5F8   8   8   LDX $0B           ; Use the unscaled subtype as a byte index.
01:F5FA   8   8   LDA $D8C7,X       ; With DBR $06, subtypes 0, 1 and 2 read selectors 0, 1 and 1.
01:F5FD   8   8   JML $04B967       ; This tail call returns directly to the bank $80 stub. No player-state comparison occurs on this first dispatch.
```

### 01:F601

Track only subtype zero and test lifetime before animation advancement.

```asm
; Source    M   X   Instruction       Interpretation
01:F601   8   8   LDX $0B           ; Select the subtype as an eight-bit index.
01:F603   8   8   BNE $01:F613      ; All three observed dash requests retain the original position after initialization.
01:F605   8   8   REP #$20
01:F607  16   8   LDA $09DD
01:F60A  16   8   STA $05           ; Subtype zero alone follows the current player integer X.
01:F60C  16   8   LDA $09E0
01:F60F  16   8   STA $08           ; Refresh its integer Y as well.
01:F611  16   8   SEP #$20
01:F613   8   8   LDA $09DA         ; Read the current action at player +$02.
01:F616   8   8   CMP $D8CA,X       ; Compare against the byte at $06:D8CA plus subtype. Rows 0 through 3 require $0E, $14, $54 and $68 respectively.
01:F619   8   8   BNE $01:F61F      ; Retire immediately when the action differs.
01:F61B   8   8   LDA $0F
01:F61D   8   8   BPL $01:F623      ; Bit 7 clear permits visibility and animation processing. No countdown check precedes this test.
01:F61F   8   8   JML $02D928       ; A mismatched action or an already marked animation returns through the slot clear routine.
```

### 01:F623

Refresh visibility before advancing a surviving effect.

```asm
; Source    M   X   Instruction       Interpretation
01:F623   8   8   JSL $02D636       ; Update the visibility field. There is no conditional test of its result in this handler.
01:F627   8   8   JML $04B94A       ; Tail-call the animation clock. A marker reached here is observed on the next dispatch.
```

### 02:D928

Retire the effect by clearing three words.

```asm
; Source    M   X   Instruction       Interpretation
02:D928   8   8   REP #$20          ; Widen only the accumulator.
02:D92A  16   8   STZ $00           ; Clear both active and initialization bytes so the allocator sees a zero word.
02:D92C  16   8   STZ $02           ; Clear +$02 and +$03. The fractional coordinate at +$04 survives.
02:D92E  16   8   STZ $0E           ; Clear visibility and animation flags together. Neither coordinate word is erased.
02:D930  16   8   SEP #$20          ; Restore the byte accumulator.
02:D932   8   8   RTL               ; Return through the bank $80 stub.
```

### 04:B94A

Resolve the effect clock on the surviving path.

```asm
; Source    M   X   Instruction       Interpretation
04:B94A   8   8   PHP               ; Save the caller status, M8/X8 on the reviewed effect path.
04:B94B   8   8   PHB               ; Save the caller data bank.
04:B94C   8   8   SEP #$30
04:B94E   8   8   DEC $13           ; Decrement the remaining duration immediately on entry.
04:B950   8   8   BNE $04:B9AF      ; When nonzero, restore the caller data bank and flags without changing the current row.
04:B952   8   8   LDA #$3F
04:B954   8   8   PHA
04:B955   8   8   PLB               ; Use bank $3F for animation data.
04:B956   8   8   REP #$21          ; Widen A and clear carry for a three-byte entry stride.
04:B958  16   8   LDA $14
04:B95A  16   8   ADC #$0003        ; Advance the script pointer by one three-byte entry.
04:B95D  16   8   LDY $0F
04:B95F  16   8   BPL $04:B998      ; A nonnegative flag byte selects the next entry directly. The effect lifetime test already excluded negative flags.
```

### 04:B967

Resolve the group directory and relative selector offset.

```asm
; Source    M   X   Instruction       Interpretation
04:B967   8   8   PHP               ; Save caller widths.
04:B968   8   8   PHB               ; Save the caller data bank.
04:B969   8   8   REP #$30          ; Use word arithmetic for the group and selector offsets.
04:B96B  16  16   STA $000E         ; Stash the incoming selector in scratch. Only the low byte will be used.
04:B96E  16  16   LDA $16
04:B970  16  16   AND #$00FF        ; Mask the group to one byte.
04:B973  16  16   STA $000C         ; Save the group index.
04:B976  16  16   ASL A
04:B977  16  16   CLC
04:B978  16  16   ADC $000C         ; Double plus the saved value gives a three-byte directory stride.
04:B97B  16  16   TAX
04:B97C  16  16   LDA $3F8000,X     ; Read the low word of the long group pointer at $3F:8000 + 3 times the group.
04:B980  16  16   STA $14           ; Install the low word in the effect record.
04:B982  16  16   SEP #$20
04:B984   8  16   LDA $3F8002,X     ; Read the third byte of the same directory pointer.
04:B988   8  16   PHA
04:B989   8  16   PLB               ; Use that byte as DBR. The reviewed groups both select $3F.
04:B98A   8  16   REP #$20
04:B98C  16  16   LDA $000E
04:B98F  16  16   AND #$00FF        ; Mask the selector to one byte before doubling.
04:B992  16  16   ASL A
04:B993  16  16   TAY               ; Y is the byte offset of the relative selector word.
04:B994  16  16   LDA ($14),Y       ; The word at group base plus Y is relative to the group base, not to the individual word.
04:B996  16  16   ADC $14           ; Add the relative offset. Doubling the masked byte left carry clear.
```

### 04:B998

Install or advance the animation row without consuming its duration.

```asm
; Source    M   X   Instruction       Interpretation
04:B998  16  16   STA $14           ; Store the resolved address. The selector path arrives with X16 and the clock path can arrive with X8. This store is independent of the index width.
04:B99A  16  16   SEP #$30          ; Return to byte accumulator and indices.
04:B99C   8   8   LDA ($14)
04:B99E   8   8   STA $13           ; Load the entire initial countdown. The dash effect may immediately call the clock separately.
04:B9A0   8   8   LDY #$01
04:B9A2   8   8   LDA ($14),Y
04:B9A4   8   8   STA $0F           ; Publish the second byte as flags including the marker bit.
04:B9A6   8   8   INY
04:B9A7   8   8   LDA ($14),Y
04:B9A9   8   8   STA $17           ; Store the third row byte.
04:B9AB   8   8   LDA #$80
04:B9AD   8   8   TSB $17           ; Set bit 7 on the new entry in +$17.
04:B9AF   8   8   PLB               ; Restore DBR before the state comparisons or subsequent calls.
04:B9B0   8   8   PLP               ; Restore the widths saved by the active animation entry point.
```

### 04:B9B1

Return to the bank $80 stub or to the subtype-three continuation.

```asm
; Source    M   X   Instruction       Interpretation
04:B9B1   8   8   RTL               ; Long return with the original byte widths for this effect.
```

## Sources

- `XSharp/Engine/Players/ArmorAirDashControl.cs`
- `XSharp/Engine/Players/X3ArmorDashData.cs`
- `XSharp/Engine/Players/X3ArmorCapsuleWorldControl.cs`
- `docs/parity/x23-movies/README.md`
- `docs/parity/x3-frost-shield/README.md`
- `docs/parity/command-dash/README.md`
- `docs/parity/native-code/x3/x3-shared-009b44.md`
- `tools/parity/test_x3_movement_sparks.py`
- `tools/parity/test_x3_catfish_sparks.py`
- `docs/parity/native-x3-catfish-sparks/README.md`

## Open questions

- The six Catfish runs contain 87 allocations and 1,039 occupied observations. Twelve of the 66 ground requests follow a same-update $31 dust reservation. Those records take the next free word. The synthetic control also checks an exhausted bank.
- At XSharp 999a448e, X3GroundDashSpark covers subtype 1. ArmorAirDashControl.Advance models the movement and upward event test. Its snapshot contains no native $0B effect slot or allocation outcome. Live managed slot comparisons remain open.
- The two updates with flags $44 produced two allocations on each of six upward dashes in the Catfish recordings. Other scenes can encounter the character gate or slot pressure.
- The launch gate matches the $0A8E interaction guard described in X3ArmorCapsuleWorldControl. Its broader meaning remains unconfirmed. The two Frost Shield tail jumps and one Tornado Fang tail jump all selected subtype zero.
- The indexed short reads use the usual X3 DBR $06 set at $80:8038..803B. These selector and action values agree with the dash states. This review did not trace every intervening bank change. The $80 dispatch directory is program-bank relative. No relocated WRAM code is needed for the traced entry.
