# X2 — Palette descriptor copying and caller status

X2 US $01:8011 takes Y as a byte offset into a word table. The related entry at $01:8000 adds twice the low seven bits of X to the destination byte offset. Both routines copy bank $05 words into the $0300 palette buffer and signal $00A1, then restore the caller direct page and status. Carry survives the whole call. The capsule request with X=$30 and Y=$40 therefore updates palette slots $B0..$BF, followed by an independent $0100 request for slots $90..$9F. Later $0162 loads two ranges before the selected-weapon palette can replace the second. Neither entry allocates an object. With the normal counter initialization and one uninterrupted sequence of 255 charge and 128 recession calls, the last particle step decrements 8 to 7 and bypasses allocation. The bounded descriptor calculation therefore supplies clear carry through to $29:9601. This yields $0100 plus the selected low weapon byte. Computing these counters from the native initialization gives 163 pulse requests during charge and 26 during recession, before the two final restore calls. The 98 particle bursts are scheduling opportunities, with zero to four actors each depending on slot availability.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $0000 | 2 | Word copy countdown. The list supplies an unsigned byte count in words. The high byte stays zero on ordinary iterations. | `01:802F`, `01:8039`, `01:8061` |
| Low WRAM | $0002 | 2 | Extra destination displacement in bytes. Plain entry clears it. Alternate entry computes (X low byte times 2) modulo 256. | `01:8006`, `01:8009`, `01:800C`, `01:8017`, `01:801A`, `01:804B` |
| Low WRAM | $0010 | 2 | Little-endian in-bank descriptor pointer. The table supplies it and the walker advances it by four per nonzero record. | `01:8024`, `01:8029`, `01:8035`, `01:8053` |
| Low WRAM | $0014 | 3 | Long source pointer. Each record supplies the word and the walker sets the bank byte to $05 once. | `01:802D`, `01:8040`, `01:8058` |
| Low WRAM | $00A1 | 1 | Ordinary full-buffer request, set by both palette entries. The buster clears it immediately. Regular and alternate interrupt consumers are in the code copied from $08:8079 and $08:84F4 to $7E:2079 and $7E:24F4. | `01:8069`, `08:C411` |
| Low WRAM | $00A2 | 1 | Separate request incremented by the buster path. In the regular interrupt copy, ROM $08:809A..80B9 sends $60 bytes from $0420 to slots $90..$BF when $A2 is set. The alternate $7E:24F4 routine ignores this byte. | `08:C414` |
| Low WRAM | $0300 | 512 | Palette staging buffer for 256 words. The indexed store does not independently enforce this range. | `01:805A` |
| Low WRAM | $0A0B | 2 | Selected weapon in the low byte. The capsule masks off the adjacent byte, while the hatch uses both bytes. | `29:95FB`, `01:DCF6` |
| ROM bank $06 | $817A + Y | 2 | One little-endian word per even selector, relative to the table base in DBR $06. No range or alignment test precedes the loads. | `01:8021`, `01:8026` |
| Palette descriptor | +$00 | 1 | Number of source words. Zero ends the entire list. | `01:8035`, `01:8037` |
| Palette descriptor | +$01 | 2 | Little-endian source offset in bank $05. The code reads the unaligned word at index 1. | `01:803E`, `01:8040` |
| Palette descriptor | +$03 | 1 | Starting destination word index before bias. The walker masks off the following byte after its word read. | `01:8044`, `01:8046`, `01:8049` |
| Capsule direct page | +$33 | 1 | Remaining phase calls. Charge starts at 255 and recession at 128. Particles update before the countdown test. | `29:95A4`, `29:95C4`, `29:95CE`, `29:95E6` |
| Capsule direct page | +$34 | 1 | Pulse level. Starts at 1 and ranges through 7. The old level controls the interval and the new one is copied to children. | `29:95BC`, `29:96DB`, `29:9703`, `29:9737`, `29:9744` |
| Capsule direct page | +$35 | 1 | Calls until the next particle emission, reloaded as nine minus the previous level. | `29:95B8`, `29:96D4`, `29:96DD` |
| Capsule direct page | +$36 | 1 | Emissions until the next level adjustment. Initially 8, then 3 during charge or 1 during recession. | `29:95B4`, `29:96DF`, `29:973B`, `29:9748` |
| Capsule direct page | +$20 | 2 | Body descriptor offset. The last bounded increment ensures a clear carry immediately before the final status-preserving overlap call. | `29:93A6`, `29:93BC`, `29:97B6`, `29:97BC` |
| Capsule direct page | +$37 | 1 | Remaining palette calls. Decremented only on nonterminal beam updates and reloaded before the period changes. | `29:95AA`, `29:9771`, `29:9777` |
| Capsule direct page | +$38 | 1 | Palette period between one and eight updates. Adjusted once per three resource changes. | `29:95A8`, `29:9775`, `29:97AA`, `29:97B3` |
| Capsule direct page | +$39 | 1 | Two-bit resource phase. Increment before scaling and adding $0162. | `29:95B0`, `29:978C`, `29:9791` |
| Capsule direct page | +$3A | 1 | Palette change counter, reloaded to three. | `29:95AE`, `29:9779`, `29:977F` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `29:957A` | `00 80 01` | encoded | `01:8000` | `29:9579` | Capsule setup with an explicit slot bias. |
| `29:9583` | `11 80 01` | encoded | `01:8011` | `29:9582` | Capsule setup with the default player selector. |
| `29:95F8` | `11 80 01` | encoded | `01:8011` | `29:95F7` | Two-record restore on expiry. |
| `29:9606` | `11 80 01` | encoded | `01:8011` | `29:9605` | Weapon-specific overlay on expiry. |
| `08:C40C` | `11 80 01` | encoded | `01:8011` | `08:C40B` | Buster restore after explicitly clearing carry. |
| `01:DCFF` | `11 80 01` | encoded | `01:8011` | `01:DCFE` | Hatch restore using the full selector input word. |
| `06:81BA` | `18 84` | `06` | `06:8418` | `01:8021` | Selector $0040 supplies a descriptor list in DBR $06. The high byte is read separately at $01:8026. |
| `06:8419` | `60 B1` | `05` | `05:B160` | `01:803E` | Record 1 supplies the source word. The fixed bank $05 completes the pointer at $14 for 16 words starting at slot $80 before bias. |
| `06:827A` | `9D 85` | `06` | `06:859D` | `01:8021` | Selector $0100 supplies a descriptor list in DBR $06. The high byte is read separately at $01:8026. |
| `06:859E` | `00 B1` | `05` | `05:B100` | `01:803E` | Record 1 supplies the source word. The fixed bank $05 completes the pointer at $14 for 16 words starting at slot $90 before bias. |
| `06:827C` | `A2 85` | `06` | `06:85A2` | `01:8021` | Selector $0102 supplies a descriptor list in DBR $06. The high byte is read separately at $01:8026. |
| `06:85A3` | `A0 CC` | `05` | `05:CCA0` | `01:803E` | Record 1 supplies the source word. The fixed bank $05 completes the pointer at $14 for 16 words starting at slot $90 before bias. |
| `06:827E` | `A7 85` | `06` | `06:85A7` | `01:8021` | Selector $0104 supplies a descriptor list in DBR $06. The high byte is read separately at $01:8026. |
| `06:85A8` | `60 CC` | `05` | `05:CC60` | `01:803E` | Record 1 supplies the source word. The fixed bank $05 completes the pointer at $14 for 16 words starting at slot $90 before bias. |
| `06:8280` | `AC 85` | `06` | `06:85AC` | `01:8021` | Selector $0106 supplies a descriptor list in DBR $06. The high byte is read separately at $01:8026. |
| `06:85AD` | `C0 CC` | `05` | `05:CCC0` | `01:803E` | Record 1 supplies the source word. The fixed bank $05 completes the pointer at $14 for 16 words starting at slot $90 before bias. |
| `06:8282` | `B1 85` | `06` | `06:85B1` | `01:8021` | Selector $0108 supplies a descriptor list in DBR $06. The high byte is read separately at $01:8026. |
| `06:85B2` | `00 CD` | `05` | `05:CD00` | `01:803E` | Record 1 supplies the source word. The fixed bank $05 completes the pointer at $14 for 16 words starting at slot $90 before bias. |
| `06:8284` | `B6 85` | `06` | `06:85B6` | `01:8021` | Selector $010A supplies a descriptor list in DBR $06. The high byte is read separately at $01:8026. |
| `06:85B7` | `40 CC` | `05` | `05:CC40` | `01:803E` | Record 1 supplies the source word. The fixed bank $05 completes the pointer at $14 for 16 words starting at slot $90 before bias. |
| `06:8286` | `BB 85` | `06` | `06:85BB` | `01:8021` | Selector $010C supplies a descriptor list in DBR $06. The high byte is read separately at $01:8026. |
| `06:85BC` | `E0 CC` | `05` | `05:CCE0` | `01:803E` | Record 1 supplies the source word. The fixed bank $05 completes the pointer at $14 for 16 words starting at slot $90 before bias. |
| `06:8288` | `C0 85` | `06` | `06:85C0` | `01:8021` | Selector $010E supplies a descriptor list in DBR $06. The high byte is read separately at $01:8026. |
| `06:85C1` | `20 CC` | `05` | `05:CC20` | `01:803E` | Record 1 supplies the source word. The fixed bank $05 completes the pointer at $14 for 16 words starting at slot $90 before bias. |
| `06:828A` | `C5 85` | `06` | `06:85C5` | `01:8021` | Selector $0110 supplies a descriptor list in DBR $06. The high byte is read separately at $01:8026. |
| `06:85C6` | `80 CC` | `05` | `05:CC80` | `01:803E` | Record 1 supplies the source word. The fixed bank $05 completes the pointer at $14 for 16 words starting at slot $90 before bias. |
| `06:828C` | `CA 85` | `06` | `06:85CA` | `01:8021` | Selector $0112 supplies a descriptor list in DBR $06. The high byte is read separately at $01:8026. |
| `06:85CB` | `00 B1` | `05` | `05:B100` | `01:803E` | Record 1 supplies the source word. The fixed bank $05 completes the pointer at $14 for 16 words starting at slot $90 before bias. |
| `06:828E` | `CA 85` | `06` | `06:85CA` | `01:8021` | Selector $0114 supplies a descriptor list in DBR $06. The high byte is read separately at $01:8026. |
| `06:82DC` | `8D 86` | `06` | `06:868D` | `01:8021` | Selector $0162 supplies a descriptor list in DBR $06. The high byte is read separately at $01:8026. |
| `06:868E` | `20 BB` | `05` | `05:BB20` | `01:803E` | Record 1 supplies the source word. The fixed bank $05 completes the pointer at $14 for 16 words starting at slot $C0 before bias. |
| `06:8692` | `00 B1` | `05` | `05:B100` | `01:803E` | Record 2 supplies the source word. The fixed bank $05 completes the pointer at $14 for 16 words starting at slot $90 before bias. |
| `29:95C2` | `D1 96` | `29` | `29:96D1` | `29:95C1` | Charge step with phase argument zero. |
| `29:95E4` | `D1 96` | `29` | `29:96D1` | `29:95E3` | Recession step with phase argument one. |
| `29:96E9` | `31 97` | `29` | `29:9731` | `29:96E8` | Increase the level after the repeat counter expires. |
| `29:96EE` | `3E 97` | `29` | `29:973E` | `29:96ED` | Decrease the level during recession. |
| `29:96F6` | `97 DA 00` | encoded | `00:DA97` | `29:96F5` | Allocate a small actor for a scheduled emission. |
| `29:9713` | `42 CB 08` | encoded | `08:CB42` | `29:9712` | Advance the random stream for the horizontal displacement. |
| `29:93E0` | `0B 95` | `29` | `29:950B` | `29:93CD` | Bank $29 body phase 8 dispatches to the acquisition table. |
| `29:9510` | `22 95` | `29` | `29:9522` | `29:950D` | Acquisition table byte offset 0 selects this stage in the setup, warmup, charge and recession sequence. |
| `29:9512` | `9A 95` | `29` | `29:959A` | `29:950D` | Acquisition table byte offset 2 selects this stage in the setup, warmup, charge and recession sequence. |
| `29:9514` | `BF 95` | `29` | `29:95BF` | `29:950D` | Acquisition table byte offset 4 selects this stage in the setup, warmup, charge and recession sequence. |
| `29:9516` | `E1 95` | `29` | `29:95E1` | `29:950D` | Acquisition table byte offset 6 selects this stage in the setup, warmup, charge and recession sequence. |
| `29:93C3` | `B6 97` | `29` | `29:97B6` | `29:93C2` | Final descriptor step immediately before the status-preserving overlap service. |
| `29:93C6` | `51 D6 08` | encoded | `08:D651` | `29:93C5` | Status-preserving overlap check before dispatch. |
| `29:95DF` | `71 97` | `29` | `29:9771` | `29:95DE` | Tail call from the nonterminal charge phase. |
| `29:960F` | `71 97` | `29` | `29:9771` | `29:960E` | Tail call from the nonterminal recession phase. |
| `29:9785` | `AD 97` | `29` | `29:97AD` | `29:9784` | Increase the palette period. |
| `29:978A` | `A4 97` | `29` | `29:97A4` | `29:9789` | Decrease the palette period. |
| `29:979E` | `11 80 01` | encoded | `01:8011` | `29:979D` | Load both palette ranges on a pulse event. |
| `06:82DE` | `96 86` | `06` | `06:8696` | `01:8021` | Selector $0164 supplies a descriptor list in DBR $06. The high byte is read separately at $01:8026. |
| `06:8697` | `40 BB` | `05` | `05:BB40` | `01:803E` | Record 1 supplies the source word. The fixed bank $05 completes the pointer at $14 for 16 words starting at slot $C0 before bias. |
| `06:869B` | `E0 B9` | `05` | `05:B9E0` | `01:803E` | Record 2 supplies the source word. The fixed bank $05 completes the pointer at $14 for 16 words starting at slot $90 before bias. |
| `06:82E0` | `9F 86` | `06` | `06:869F` | `01:8021` | Selector $0166 supplies a descriptor list in DBR $06. The high byte is read separately at $01:8026. |
| `06:86A0` | `60 BB` | `05` | `05:BB60` | `01:803E` | Record 1 supplies the source word. The fixed bank $05 completes the pointer at $14 for 16 words starting at slot $C0 before bias. |
| `06:86A4` | `C0 B9` | `05` | `05:B9C0` | `01:803E` | Record 2 supplies the source word. The fixed bank $05 completes the pointer at $14 for 16 words starting at slot $90 before bias. |
| `06:82E2` | `96 86` | `06` | `06:8696` | `01:8021` | Selector $0168 supplies a descriptor list in DBR $06. The high byte is read separately at $01:8026. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:8036

Establish the default data bank after the interrupt code copy.

```asm
; Source    M   X   Instruction       Interpretation
00:8036  16  16   SEP #$30          ; REP #$30 at $00:801E held through the copy loop. Select byte registers here.
00:8038   8   8   LDA #$06          ; Select bank $06.
00:803A   8   8   PHA
00:803B   8   8   PLB               ; Install DBR from the byte pushed by PHA.
```

### 01:8000

Alternate entry for an additional destination offset.

```asm
; Source    M   X   Instruction       Interpretation
01:8000   8   8   PHP               ; Save status. The capsule setup caller at $29:9579 enters with byte registers.
01:8001   8   8   PHD               ; Preserve the actor direct page before switching to scratch RAM.
01:8002   8   8   SEP #$20
01:8004   8   8   REP #$10          ; Force word indices. The caller supplied an eight-bit X, so its upper byte is zero.
01:8006   8  16   STX $0002         ; Write both bytes of X using absolute low RAM before the direct page is changed.
01:8009   8  16   STZ $0003         ; Byte-width STZ discards the stored high byte.
01:800C   8  16   ASL $0002         ; Byte-width ASL doubles only the low byte. Original X bit 7 is shifted out.
01:800F   8  16   BRA $01:801D      ; Bypass the zero-offset initialization and share the descriptor walker.
```

### 01:8011

Long call with no extra destination offset.

```asm
; Source    M   X   Instruction       Interpretation
01:8011  16  16   PHP               ; Save status before changing widths. Callers use M8/X16 and M16/X16. The buster path supplies M16/X16 here.
01:8012  16  16   PHD               ; Save D, which may identify an actor.
01:8013  16  16   SEP #$20          ; Use byte accumulator loads for the two halves of the table pointer.
01:8015   8  16   REP #$10          ; Y is a word-sized byte offset. The table reader does not scale it.
01:8017   8  16   STZ $0002         ; Clear the low byte of the destination bias.
01:801A   8  16   STZ $0003         ; Clear its high byte.
```

### 01:801D

Set direct page to zero and construct two independent pointers.

```asm
; Source    M   X   Instruction       Interpretation
01:801D   8  16   PEA $0000         ; Push word zero.
01:8020   8  16   PLD               ; Install zero in D. The previously saved D remains on the stack.
01:8021   8  16   LDA $817A,Y       ; Read the low byte at DBR:$817A + Y. With DBR $06 and Y=$0100 this is $06:827A.
01:8024   8  16   STA $10           ; Set the low byte of the descriptor address.
01:8026   8  16   LDA $817B,Y       ; Read the high byte at the next table address.
01:8029   8  16   STA $11           ; Finish the in-bank pointer at $10.
01:802B   8  16   LDA #$05          ; The source data bank is always $05 on this path.
01:802D   8  16   STA $16           ; Set the bank byte of the long data pointer at $14.
01:802F   8  16   STZ $01           ; Clear the high byte of the word countdown once for the whole list.
```

### 01:8031

Walk four-byte records and copy words to the staging buffer.

```asm
; Source    M   X   Instruction       Interpretation
01:8031   8  16   SEP #$30          ; Normalize both widths after each record. The first pass has word indices, later passes have a word accumulator too.
01:8033   8   8   LDY #$00
01:8035   8   8   LDA ($10),Y       ; Read the count through the short pointer using DBR.
01:8037   8   8   BEQ $01:8067      ; A zero count terminates the list without reading any other field.
01:8039   8   8   STA $00           ; Write the low count byte. Its high byte is zero after setup or a completed copy.
01:803B   8   8   INY
01:803C   8   8   REP #$31          ; Widen A, X and Y and clear carry.
01:803E  16  16   LDA ($10),Y       ; Read the unaligned word at record offset 1.
01:8040  16  16   STA $14           ; Supply the low sixteen bits of the long source pointer.
01:8042  16  16   INY
01:8043  16  16   INY
01:8044  16  16   LDA ($10),Y       ; Read a word at offset 3, including the next count byte.
01:8046  16  16   AND #$00FF        ; Keep just the destination slot byte.
01:8049  16  16   ASL A             ; Convert the slot to a byte offset.
01:804A  16  16   CLC
01:804B  16  16   ADC $02           ; Add the optional even offset at $0002. The sum is at most $02FC, so carry is clear for the following pointer add.
01:804D  16  16   TAX               ; Use X as the byte offset from $0300.
01:804E  16  16   LDA $10
01:8050  16  16   ADC #$0004        ; Advance the list address by four. The source copy has not started yet.
01:8053  16  16   STA $10           ; Store only the low word in the in-bank list pointer.
01:8055  16  16   LDY #$0000        ; Reset the long-source byte index.
01:8058  16  16   LDA [$14],Y       ; Use the explicit $05 bank via direct-page long indirect indexing.
01:805A  16  16   STA $0300,X       ; Copy one word to DBR:$0300 + X. Both source and destination advance by two.
01:805D  16  16   INY
01:805E  16  16   INY
01:805F  16  16   INX
01:8060  16  16   INX
01:8061  16  16   DEC $00           ; Decrement the 16-bit word count.
01:8063  16  16   BNE $01:8058      ; Repeat until the full record has been copied.
01:8065  16  16   BRA $01:8031      ; Read the next count from the already advanced list pointer.
```

### 01:8067

Signal an update and restore D and the original status.

```asm
; Source    M   X   Instruction       Interpretation
01:8067   8   8   LDA #$01
01:8069   8   8   STA $A1           ; Set $00A1 even if the first count was zero.
01:806B   8   8   PLD               ; Restore the incoming direct page.
01:806C   8   8   PLP               ; Restore original flags and widths including carry. The routine did not save A, X or Y.
```

### 01:806D

Return with the widths of the selected buster call site.

```asm
; Source    M   X   Instruction       Interpretation
01:806D  16  16   RTL               ; RTL has no width-dependent operand. Other callers can return with byte A or byte indices.
```

### 01:DCF4

Compare the hatch request with the two masked selectors.

```asm
; Source    M   X   Instruction       Interpretation
01:DCF4  16   8   REP #$30          ; Widen both registers after a word-sized speed copy.
01:DCF6  16  16   LDA $0A0B         ; Use the entire word at $0A0B, including its high byte.
01:DCF9  16  16   CLC               ; Clear carry before adding the selector base.
01:DCFA  16  16   ADC #$0100
01:DCFD  16  16   TAY
01:DCFE  16  16   JSL $018011       ; Send the resulting Y value without an explicit high-byte mask.
01:DD02  16  16   SEP #$30          ; Restore byte registers.
```

### 08:C400

Compare the buster selection path with the capsule caller.

```asm
; Source    M   X   Instruction       Interpretation
08:C400   8   8   REP #$31          ; REP #$31 explicitly clears carry.
08:C402  16  16   LDA $33
08:C404  16  16   AND #$00FF        ; Isolate the weapon byte.
08:C407  16  16   ADC #$0100        ; Add $0100 without an extra carry.
08:C40A  16  16   TAY
08:C40B  16  16   JSL $018011       ; Select the weapon palette directly by byte offset.
08:C40F  16  16   SEP #$30          ; The helper restored both wide registers before this SEP.
08:C411   8   8   STZ $00A1         ; Cancel the ordinary $A1 notification immediately after the copy.
08:C414   8   8   INC $00A2         ; Increment the separate $A2 request byte.
08:C417   8   8   RTS
```

### 29:939C

Derive the carry reaching the capsule body phase dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
29:939C   8   8   REP #$21          ; Clear carry and widen A before forming the first contact descriptor.
29:939E  16   8   LDA $0F
29:93A0  16   8   AND #$000F
29:93A3  16   8   ADC #$D6C9        ; The masked offset is at most 15, so this addition cannot wrap.
29:93A6  16   8   STA $20           ; Write the first descriptor.
29:93A8  16   8   JSL $08CC7F       ; Test the first solid. The outer status save preserves word A.
29:93AC  16   8   JSR $97B6         ; Point to the companion descriptor.
29:93AF  16   8   JSL $08D651       ; Publish overlap with a status-preserving call.
29:93B3  16   8   LDA $0F
29:93B5  16   8   AND #$000F
29:93B8  16   8   CLC               ; Explicitly discard any previous carry.
29:93B9  16   8   ADC #$D6CD        ; Second descriptor lies in $D6CD..$D6DC.
29:93BC  16   8   STA $20           ; Write it before the second solid test.
29:93BE  16   8   JSL $08CC7F       ; The solid helper restores status.
29:93C2  16   8   JSR $97B6         ; The last descriptor add clears carry and cannot wrap for these values.
29:93C5  16   8   JSL $08D651       ; The overlap helper saves flags at $08:D651 and restores them at $08:D671. The caller regains the clear carry and word accumulator.
29:93C9  16   8   SEP #$20          ; The previous call restored a word accumulator. This SEP narrows it without changing C.
29:93CB   8   8   LDX $02
29:93CD   8   8   JSR ($93D8,X)     ; Body phase 8 selects $29:950B. LDX and JSR do not modify carry.
```

### 29:950B

Preserve carry on the acquisition substate dispatch.

```asm
; Source    M   X   Instruction       Interpretation
29:950B   8   8   LDX $03           ; Use the even substate byte unchanged.
29:950D   8   8   JMP ($9510,X)     ; The fourth entry reaches the receding beam with no carry-changing instruction.
```

### 29:9575

Issue the two capsule setup requests with different destination rules.

```asm
; Source    M   X   Instruction       Interpretation
29:9575   8   8   LDX #$30          ; X=$30 contributes a bias of $60 bytes.
29:9577   8   8   LDY #$40          ; Y=$40 selects the word at $06:81BA.
29:9579   8   8   JSL $018000       ; The record starts at slot $80. Bias places its sixteen words in $0460..$047F.
29:957D   8   8   REP #$10          ; The previous PHP and PLP pair restored byte indices. Widen them for the next selector.
29:957F   8  16   LDY #$0100        ; Y=$0100 selects $06:859D.
29:9582   8  16   JSL $018011       ; Copy sixteen words at $0420..$043F with no bias.
29:9586   8  16   SEP #$10          ; Return to byte indices.
```

### 29:959A

Seed the beam and particle countdowns after the setup delay.

```asm
; Source    M   X   Instruction       Interpretation
29:959A   8   8   DEC $33
29:959C   8   8   BNE $29:95BE      ; Stay in the delay until the countdown reaches zero.
29:959E   8   8   LDA #$04
29:95A0   8   8   STA $03           ; Choose charging.
29:95A2   8   8   LDA #$FF
29:95A4   8   8   STA $33           ; Set 255 charge calls.
29:95A6   8   8   LDA #$08
29:95A8   8   8   STA $38           ; Initialize the palette timing pair.
29:95AA   8   8   STA $37           ; Store 8 in the second timing byte too.
29:95AC   8   8   LDA #$03
29:95AE   8   8   STA $3A           ; Set +$3A to 3.
29:95B0   8   8   STZ $39           ; Clear +$39.
29:95B2   8   8   LDA #$08
29:95B4   8   8   STA $36           ; Set the particle repeat count to 8.
29:95B6   8   8   LDA #$08
29:95B8   8   8   STA $35           ; Set the first particle delay to 8.
29:95BA   8   8   LDA #$01
29:95BC   8   8   STA $34           ; Start at level 1.
29:95BE   8   8   RTS
```

### 29:95BF

Step particles before deciding whether to change phase.

```asm
; Source    M   X   Instruction       Interpretation
29:95BF   8   8   LDA #$00
29:95C1   8   8   JSR $96D1         ; Zero argument selects rising intensity.
29:95C4   8   8   DEC $33
29:95C6   8   8   BNE $29:95D1      ; Only nonterminal charge calls reach the palette-clock path.
29:95C8   8   8   LDA #$06
29:95CA   8   8   STA $03           ; Select recession.
29:95CC   8   8   LDA #$80
29:95CE   8   8   STA $33           ; Set 128 calls without resetting the particle counters.
29:95D0   8   8   RTS
```

### 29:95D1

Run the charge palette clock only on nonterminal updates.

```asm
; Source    M   X   Instruction       Interpretation
29:95D1   8   8   LDA $33
29:95D3   8   8   CMP #$14
29:95D5   8   8   BNE $29:95DC      ; At 20 remaining calls also request the incoming overlay.
29:95D7   8   8   LDA #$00
29:95D9   8   8   JSR $974B         ; Run the separate overlay request.
29:95DC   8   8   LDX #$00          ; Direction zero shortens the pulse interval.
29:95DE   8   8   JMP $9771         ; Tail-call the palette clock.
```

### 29:95E1

Restore two palette ranges, then select the weapon palette on beam expiry.

```asm
; Source    M   X   Instruction       Interpretation
29:95E1   8   8   LDA #$01
29:95E3   8   8   JSR $96D1         ; Run the capsule helper before testing the countdown.
29:95E6   8   8   DEC $33
29:95E8   8   8   BNE $29:960C      ; A nonzero delay leaves both restoration calls for a later update.
29:95EA   8   8   LDA #$08
29:95EC   8   8   STA $03           ; Advance the phase on expiry.
29:95EE   8   8   LDA #$1E
29:95F0   8   8   STA $33           ; Load the subsequent delay of 30.
29:95F2   8   8   REP #$30          ; REP widens A and indices without clearing carry.
29:95F4  16  16   LDY #$0162        ; Select a two-record list.
29:95F7  16  16   JSL $018011       ; Load slots $C0..$CF followed by $90..$9F. The loader restores its incoming carry.
29:95FB  16  16   LDA $0A0B
29:95FE  16  16   AND #$00FF        ; Keep only the selected weapon byte. Neither LDA nor AND changes carry.
29:9601  16  16   ADC #$0100        ; Add $0100 to the weapon byte. There is no local CLC. The ordinary last particle step, phase logic and first palette load all preserve the clear carry from dispatch.
29:9604  16  16   TAY
29:9605  16  16   JSL $018011       ; A normal even selector updates the second range again.
29:9609  16  16   SEP #$30          ; Restore byte registers.
29:960B   8   8   RTS
```

### 29:960C

Run the receding palette clock only on nonterminal updates.

```asm
; Source    M   X   Instruction       Interpretation
29:960C   8   8   LDX #$01          ; Direction one lengthens the interval.
29:960E   8   8   JMP $9771         ; Enter the same clock with the opposite direction.
```

### 29:96D1

Check whether the palette caller can inherit carry through the particle gate.

```asm
; Source    M   X   Instruction       Interpretation
29:96D1   8   8   STA $0000         ; Save the phase argument before updating the particle counters.
29:96D4   8   8   DEC $35           ; Decrement the delay. DEC leaves carry unchanged.
29:96D6   8   8   BNE $29:9730      ; With a nonzero result return immediately. For the initialized 255 and 128 call sequence, the last recession call decrements 8 to 7 here.
29:96D8   8   8   LDA #$09
29:96DA   8   8   SEC
29:96DB   8   8   SBC $34           ; On an emission subtract the current level from nine.
29:96DD   8   8   STA $35           ; Reload the delay before changing the level.
29:96DF   8   8   DEC $36
29:96E1   8   8   BNE $29:96F0      ; Retain the level while the repeat count remains nonzero.
29:96E3   8   8   LDA $0000
29:96E6   8   8   BNE $29:96ED      ; A nonzero argument selects the level decrease.
29:96E8   8   8   JSR $9731         ; During charge, increase the level and reset the repeat count.
29:96EB   8   8   BRA $29:96F0      ; Join the allocation loop.
```

### 29:96ED

Update the falling level and attempt up to four small actors.

```asm
; Source    M   X   Instruction       Interpretation
29:96ED   8   8   JSR $973E         ; Apply the recession step before allocating.
29:96F0   8   8   REP #$10          ; Widen X and Y.
29:96F2   8  16   LDY #$0003        ; Count successful attempts down from 3 through 0.
29:96F5   8  16   JSL $00DA97       ; The small actor allocator returns byte A, word indices and Z set on success.
29:96F9   8  16   BNE $29:972E      ; A full pool ends the loop without changing the particle clocks.
29:96FB   8  16   INC $0000,X       ; Claim the free slot.
29:96FE   8  16   LDA #$39
29:9700   8  16   STA $000A,X       ; Write class $39.
29:9703   8  16   LDA $34
29:9705   8  16   STA $000B,X       ; Write the current level.
29:9708   8  16   REP #$21
29:970A  16  16   LDA $08
29:970C  16  16   ADC #$FFE8
29:970F  16  16   STA $0008,X       ; Place the actor 24 pixels above the capsule.
29:9712  16  16   JSL $08CB42       ; Only a successful allocation draws. A is word-sized on return and the following mask uses only its low five bits.
29:9716  16  16   AND #$001F
29:9719  16  16   STA $0000         ; Reuse scratch word zero for the draw modulo 32.
29:971C  16  16   LDA $05
29:971E  16  16   CLC
29:971F  16  16   ADC #$FFF0
29:9722  16  16   CLC
29:9723  16  16   ADC $0000
29:9726  16  16   STA $0005,X       ; Store body X plus a displacement in the inclusive range -16..15.
29:9729  16  16   SEP #$20
29:972B   8  16   DEY
29:972C   8  16   BPL $29:96F5      ; Repeat while the decremented word index remains nonnegative.
29:972E   8  16   SEP #$10          ; Restore byte indices.
29:9730   8   8   RTS               ; The non-emission branch reaches this return directly without touching carry.
```

### 29:9731

Increase the pulse level up to seven.

```asm
; Source    M   X   Instruction       Interpretation
29:9731   8   8   LDA $34
29:9733   8   8   CMP #$07
29:9735   8   8   BEQ $29:9739      ; At level seven skip the increment.
29:9737   8   8   INC $34           ; Add one at lower levels.
29:9739   8   8   LDA #$03
29:973B   8   8   STA $36           ; Reload three emissions per level.
29:973D   8   8   RTS
```

### 29:973E

Decrease the pulse level to one.

```asm
; Source    M   X   Instruction       Interpretation
29:973E   8   8   LDA $34
29:9740   8   8   CMP #$01
29:9742   8   8   BEQ $29:9746      ; At one skip the decrement.
29:9744   8   8   DEC $34           ; Subtract one at higher levels.
29:9746   8   8   LDA #$01
29:9748   8   8   STA $36           ; Reload one emission per level.
29:974A   8   8   RTS
```

### 29:9771

Schedule pulse palette changes independently of the particle gate.

```asm
; Source    M   X   Instruction       Interpretation
29:9771   8   8   DEC $37           ; Count down until the next palette change.
29:9773   8   8   BNE $29:97A3      ; Return without a lookup if time remains.
29:9775   8   8   LDA $38
29:9777   8   8   STA $37           ; Reload from the old period before adjusting it.
29:9779   8   8   DEC $3A
29:977B   8   8   BNE $29:978C      ; Every third change updates the period.
29:977D   8   8   LDA #$03
29:977F   8   8   STA $3A           ; Start the next set of three.
29:9781   8   8   TXA
29:9782   8   8   BEQ $29:9789      ; X zero takes the faster charge path.
29:9784   8   8   JSR $97AD         ; On recession slow the pulse.
29:9787   8   8   BRA $29:978C      ; Join the shared selector update.
```

### 29:9789

Cycle the four resource selectors.

```asm
; Source    M   X   Instruction       Interpretation
29:9789   8   8   JSR $97A4         ; On charge shorten the period.
29:978C   8   8   LDA $39
29:978E   8   8   INC A
29:978F   8   8   AND #$03          ; Keep a two-bit phase after incrementing.
29:9791   8   8   STA $39           ; Store it for the next pulse.
29:9793   8   8   REP #$31          ; Widen both registers and clear carry.
29:9795  16  16   AND #$00FF
29:9798  16  16   ASL A             ; Double a value in 0..3. Carry remains clear.
29:9799  16  16   ADC #$0162        ; Select $0162, $0164, $0166 or $0168. An initial phase of zero first advances to $0164.
29:979C  16  16   TAY
29:979D  16  16   JSL $018011       ; The second and fourth selectors share one two-record list.
29:97A1  16  16   SEP #$30          ; Narrow the registers after returning from the loader.
29:97A3   8   8   RTS
```

### 29:97A4

Shorten the charge period down to one.

```asm
; Source    M   X   Instruction       Interpretation
29:97A4   8   8   LDA $38
29:97A6   8   8   CMP #$01
29:97A8   8   8   BEQ $29:97AC      ; Hold a period of one.
29:97AA   8   8   DEC $38           ; Otherwise decrement the byte.
29:97AC   8   8   RTS
```

### 29:97AD

Lengthen the recession period up to eight.

```asm
; Source    M   X   Instruction       Interpretation
29:97AD   8   8   LDA $38
29:97AF   8   8   CMP #$08
29:97B1   8   8   BEQ $29:97B5      ; Hold a period of eight.
29:97B3   8   8   INC $38           ; Otherwise increment the byte.
29:97B5   8   8   RTS
```

### 29:97B6

Advance a descriptor by a bounded word offset.

```asm
; Source    M   X   Instruction       Interpretation
29:97B6  16   8   LDA $20
29:97B8  16   8   CLC               ; Clear carry explicitly.
29:97B9  16   8   ADC #$0010        ; The second pass produces $D6DD..$D6EC in binary mode.
29:97BC  16   8   STA $20           ; Store the adjusted descriptor and leave the clear output carry intact.
29:97BE  16   8   RTS
```

## Sources

- `MegaEDXCore/Research/mmx2-usa-runtime.json`
- `tools/parity/extract_x2_capsule_world.py`
- `tools/parity/extract_x2_strike_chain_source.py`
- `docs/parity/x2-capsule-world.md`
- `XSharp.Tests/NativeX2CapsuleAcquisitionMachine.cs`
- `XSharp/Engine/Players/X2ArmorCapsuleAcquisitionControl.cs`
- `XSharp/Engine/Players/ArmorCapsulePulseClock.cs`
- `XSharp/Engine/Players/X3ArmorCapsulePulseControl.cs`
- `docs/parity/native-code/x2/x2-capsule.md`
- `docs/parity/native-code/x2/x2-buster-storage.md`
- `docs/parity/native-code/x2/x2-intro-door.md`
- `docs/parity/native-code/x2/x2-interrupts.md`

## Open questions

- The table uses DBR $06 from normal initialization and a zero direct page during the copy. Intervening bank switches were not traced for every caller. The loader performs no local selector or destination validation. Only the specified descriptors were checked.
- The capsule test machine records the $01:8011 selector but omits $01:8000 as a temporary object-graphics request. This misses the palette write at $0460..$047F. No displayed result or full scene parity is established here.
- The counter calculation assumes the initialized capsule sequence without external writes to its clock bytes. Other entry states can change the carry reaching the final ADC. No replay of the acquisition or its interrupt schedule was performed.
