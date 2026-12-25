# X2 — Overdrive Ostrich and the two extra stage 07 checkpoint selectors

X2 USA SHA-1 637079014421563283CDED6AEAA0604597B2E33C. Stage $07 has five physical records, while the default 07.xlevel has IDs 0, 1 and 2. Its two type 2 ID $0B placements 5 and 92 supply parameters 1 and 2. Overdrive Ostrich placement 99 can set checkpoint 3 after its introduction gates. A separate $D1=6, $D2=4 sequence explicitly pairs stage 7 with checkpoint 4 and calls the initializer. The level initializer tests for exactly these two IDs in stage 07. It temporarily adds 256 pixels to background X for a second row pass. Both records select the same scroll-control program. A live restart at either stored spawn position remains unverified.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Overdrive Ostrich body direct page | +$0B | 1 | Role selector. Masking out bit 7 leaves the byte offset into the three-word event table. Placement 99 in stage 07 has subtype zero. | `08:E6F9`, `08:E6FB`, `08:E6FE` |
| Overdrive Ostrich body direct page | +$01 | 1 | Lifetime offset. Zero enters the introduction phase table. | `08:E708`, `08:E70A` |
| Overdrive Ostrich body direct page | +$02 | 1 | Introduction phase offset. Phase two selects the checkpoint-decision code. The common continuation writes four. | `08:E715`, `08:E717`, `08:E784`, `08:E74B` |
| WRAM low mirror | $0A03 | 1 | Player contact flags. Bit 2 admits the introduction from phase zero. | `08:E722`, `08:E725`, `08:E727` |
| WRAM low mirror | $1FC3 | 1 | The stage completion test reads bit 6 via BIT. A set bit under stage 07 diverts the actor before the selector write. | `08:E759`, `08:E75C`, `08:E75E` |
| WRAM low mirror | $1FAD | 1 | Current stage. The separate bank $00 setup writes 7 before writing checkpoint 4. The resolver takes only the low byte of the word loaded here. | `00:A56A`, `00:E69C`, `00:E69F`, `08:E2DF` |
| WRAM low mirror | $1FB4 | 1 | Stage-relative checkpoint ID. The stage 07 body path writes 3. The separate initializer writes 4. The resolver masks the byte and doubles it for word indexing. | `08:E77F`, `00:A56F`, `00:E692`, `00:E695`, `00:E699`, `00:9EC3`, `00:9EC8`, `00:9ECC` |
| LoROM data bank $06 | $A4D3 | 2 | Stage 07 slot at directory base plus twice 7. Its value $0062 is a relative list offset, yielding $06:A527. | `00:E6A3`, `00:E6A4` |
| LoROM data bank $06 | $A527 | 10 | Five little-endian 16-bit displacements relative to $A4C5. The next list starts at $A531. Entry 3 at $A52D stores $0551. Entry 4 at $A52F stores $0570. The resolver itself does not check the list length. | `00:E699`, `00:E6A4`, `00:E6A8`, `00:E6AC` |
| WRAM low mirror | $1F18 | 4 | Consecutive one-byte object, tile, palette and fourth selectors. Record 3 supplies $00, $00, $02, $00. Record 4 supplies $0D, $00, $00, $00. | `00:9D7E`, `00:9D84`, `00:9D8A`, `00:9D90` |
| WRAM low mirror | $0040 | 1 | First phase-two readiness gate. A nonzero byte causes an immediate return. | `08:E74E`, `08:E751` |
| WRAM low mirror | $1F38 | 1 | Second phase-two readiness gate, tested after prior completion and before stage-specific handling. | `08:E761`, `08:E764` |
| Bank $00 sequence direct page | $D2 | 1 | Outer sequence byte displacement. The preceding branch changes it from $02 to $04 and clears two nested steps. | `00:A250`, `00:A252`, `00:A54F` |
| Bank $00 sequence direct page | $D3 | 1 | Second-level byte displacement. Offset $04 during the preceding branch hands off to offset $00 in the stage 07 branch. | `00:A356`, `00:A358`, `00:A551`, `00:A556` |
| Bank $00 sequence direct page | $D4 | 1 | Nested setup guard. Zero takes the paired stage and checkpoint stores. Incrementing the byte bypasses them next time. | `00:A553`, `00:A561`, `00:A563`, `00:A589` |
| LoROM data bank $06 | $AA16 | 31 | Stage 07 ID 3. Player (6120,792), camera (6056,792), background (0,256). Horizontal camera range 6056 to 7680 pixels. Initial and deferred top and bottom all equal 792. Both parameter words are zero. Selector $10, delay 8 and player +$69 value $40. | `00:E6AC`, `00:9D7B`, `00:E5F1`, `00:E5FD`, `00:E627`, `00:E630`, `00:E639`, `00:E64E`, `00:E663`, `00:E668`, `00:E66F`, `00:E674` |
| LoROM data bank $06 | $AA35 | 31 | Stage 07 ID 4. Player (7952,1174), camera (7680,1040), background (0,256). Horizontal camera range 0 to 7936 pixels. Initial and deferred top and bottom all equal 1040. Both parameter words are zero. Selector $10, delay 8 and player +$69 value zero. | `00:E6AC`, `00:9D7B`, `00:E5F1`, `00:E5FD`, `00:E627`, `00:E630`, `00:E639`, `00:E64E`, `00:E663`, `00:E668`, `00:E66F`, `00:E674` |
| WRAM low mirror | $1E9D | 2 | Background X in pixels, initialized to zero by both extra records. A separate guard for stage 07 and ID 3 or 4 adds $0100 around a second call to $B350 and then subtracts $0100. | `00:E612`, `00:9ED0`, `00:9ED6`, `00:9EDB`, `00:9EE3`, `00:9EE9` |
| WRAM low mirror | $1FB2 | 1 | Sequence flag set to one on entry into branch $D1=6. If still nonzero at stage load, it skips the stage 07 resource pair. The later additional background pass checks stage and checkpoint independently. | `00:9B2E`, `00:9E27`, `00:9E2A`, `00:9EC3` |
| Bank $00 sequence direct page | $D1 | 1 | Main sequence byte. The value six reaches the $D2 dispatcher via the word at $00:96B9. | `00:9B22`, `00:96AE`, `00:96B0`, `00:9D16` |
| WRAM low mirror | $1FAE | 1 | At $D1=4, $D2=$0A and $D3=2, value five takes a branch to the initializer that sets $D1=6. The stage 07 setup later clears this byte after its loader returns. | `00:9A67`, `00:9A6A`, `00:9A6C`, `00:A57D` |
| Bank $00 sequence direct page | $D5 | 1 | Inner phase offset within the $D2=2 branch. The final steps progress through countdown, contact, countdown and a $0060 gate before $D3 becomes four. | `00:A4EE`, `00:A4F0`, `00:A505`, `00:A519`, `00:A530`, `00:A53E` |
| WRAM low mirror | $1FE0 | 4 | Two 16-bit pixel coordinates used by the background pass. At the record origin the two reviewed passes start with X=0 and X=256 if the intervening calls preserve the coordinates. Both Y values start at 256, with row offsets 240 down to zero in steps of 16. | `00:B809`, `00:B80C`, `00:B812`, `00:B370`, `00:B375`, `00:B378`, `00:B37F` |
| LoROM data bank $06 | $A4BF | 6 | The shared program has a count of one, a width of one, little-endian destination $1E99, value $0C and a zero terminator. Both extra records replace the default control $02 with $0C. | `00:E5E9`, `00:E651`, `01:8219`, `01:821E`, `01:8225`, `01:822F`, `01:8234`, `01:8239`, `01:823D`, `01:8240` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:9645` | `AE 96` | `00` | `00:96AE` | `00:963B` | Mode byte offset $02 selects the nested sequence. |
| `00:96B7` | `85 97` | `00` | `00:9785` | `00:96B0` | Offset $04 in the $D1 table selects the $978A dispatch. |
| `00:96B9` | `16 9D` | `00` | `00:9D16` | `00:96B0` | Offset $06 of the table at $96B3 selects the jump to $A250. |
| `00:9794` | `0D 9A` | `00` | `00:9A0D` | `00:9787` | Offset $0A in the $D2 table reaches the $9A12 dispatch. |
| `00:9A12` | `36 9A` | `00` | `00:9A36` | `00:9A0F` | Offset zero starts the countdown. |
| `00:9A14` | `47 9A` | `00` | `00:9A47` | `00:9A0F` | Offset two waits on the countdown before testing $1FAE. |
| `00:9A6F` | `20 9B` | `00` | `00:9B20` | `00:9A6E` | Branch taken when $1FAE equals five. |
| `00:9CC7` | `5B E6 00` | encoded | `00:E65B` | `00:9CC6` | This example establishes the player loader's slot and incoming byte widths. |
| `00:9D17` | `50 A2` | `00` | `00:A250` | `00:9D16` | Direct dispatcher link for the higher-level phase. |
| `00:9D79` | `90 E6` | `00` | `00:E690` | `00:9D78` | Resolve the record offset before reading the selector bytes. |
| `00:9E83` | `E2 E5` | `00` | `00:E5E2` | `00:9E82` | Call the checkpoint camera copy before the initial pass. |
| `00:9E89` | `50 B3` | `00` | `00:B350` | `00:9E88` | The ordinary first pass is independent of the extra stage 07 checks. |
| `00:9EDC` | `50 B3` | `00` | `00:B350` | `00:9EDB` | The second call occurs only after the stage and both candidate IDs have been tested. |
| `00:A255` | `5B A2` | `00` | `00:A25B` | `00:A252` | Outer byte offset zero selects the first branch. |
| `00:A257` | `56 A3` | `00` | `00:A356` | `00:A252` | Outer byte offset $02 contains the preceding sequence. |
| `00:A259` | `56 A5` | `00` | `00:A556` | `00:A252` | Outer byte offset $04 contains the stage 07 sequence. |
| `00:A264` | `4D A3` | `00` | `00:A34D` | `00:A25D` | The first branch's step four selects the handoff to outer offset two. |
| `00:A35D` | `BD A3` | `00` | `00:A3BD` | `00:A358` | Step $02 selects the nested sequence. |
| `00:A35F` | `48 A5` | `00` | `00:A548` | `00:A358` | Step $04 selects the handoff to the stage 07 sequence. |
| `00:A3CC` | `B6 A4` | `00` | `00:A4B6` | `00:A3BF` | Offset $04 controls the vertical transition leading into offset $06. |
| `00:A3CE` | `EE A4` | `00` | `00:A4EE` | `00:A3BF` | Nested offset $06 uses the $D5 step table. |
| `00:A4F3` | `FB A4` | `00` | `00:A4FB` | `00:A4F0` | Nested offset zero waits on $E0. |
| `00:A4F5` | `08 A5` | `00` | `00:A508` | `00:A4F0` | Nested offset two checks contact. |
| `00:A4F7` | `1C A5` | `00` | `00:A51C` | `00:A4F0` | Nested offset four runs the final countdown. |
| `00:A4F9` | `33 A5` | `00` | `00:A533` | `00:A4F0` | The last of four words leads to the $0060 wait. |
| `00:A55B` | `61 A5` | `00` | `00:A561` | `00:A558` | The sequence's offset-zero handler tests a second phase byte. |
| `00:A57B` | `B5 A6` | `00` | `00:A6B5` | `00:A57A` | Call the setup routine after both selector bytes have been assigned. |
| `00:A6B6` | `74 DB` | `00` | `00:DB74` | `00:A6B5` | The first call clears a high WRAM range, leaving $1FAD and $1FB4 intact. |
| `00:A6B9` | `67 9D` | `00` | `00:9D67` | `00:A6B8` | Initialize the selected stage and record with the common routine. |
| `00:B355` | `03 B8` | `00` | `00:B803` | `00:B354` | Copy the current background X and Y before the row loop. |
| `00:B35B` | `6E B3` | `00` | `00:B36E` | `00:B35A` | Process the first row of each pair. |
| `00:B360` | `6E B3` | `00` | `00:B36E` | `00:B35F` | Process the second row of each pair. |
| `00:E5ED` | `90 E6` | `00` | `00:E690` | `00:E5EC` | Resolve the checkpoint a second time for the camera copy. |
| `00:E656` | `0B 82 01` | encoded | `01:820B` | `00:E655` | The write-list interpreter receives $0010 in Y for either of these records. |
| `00:E661` | `90 E6` | `00` | `00:E690` | `00:E660` | Read the record anew before copying the player fields. |
| `00:FBF8` | `63 FD` | `00` | `00:FD63` | `00:D225` | Type 3 ID $35 has its entry at $FB8E plus $6A in the event scheduler bank. |
| `00:FD64` | `F9 E6 08` | encoded | `08:E6F9` | `00:FD63` | Handler for the packaged type 3 placement 99 at (6184,908). |
| `01:820C` | `0F 82` | `01` | `01:820F` | `01:820B` | The short parser call runs in program bank $01. |
| `06:A433` | `BF A4` | `06` | `06:A4BF` | `01:8219` | Record selector $10 indexes the data-bank word table at $06:A423. The split reads at $01:8219 and $01:821E reconstruct this pointer. |
| `08:E702` | `08 E7` | `08` | `08:E708` | `08:E6FE` | Role offset $00 selects the body in program bank $08. |
| `08:E70D` | `15 E7` | `08` | `08:E715` | `08:E70A` | The first lifetime table word leads to the introduction selector. |
| `08:E71A` | `22 E7` | `08` | `08:E722` | `08:E717` | Introduction phase $00. |
| `08:E71C` | `4E E7` | `08` | `08:E74E` | `08:E717` | Introduction phase $02 includes the branch that selects checkpoint 3. |
| `08:E73B` | `DF E2 08` | encoded | `08:E2DF` | `08:E73A` | Check the rematch stage during phase zero. |
| `08:E754` | `DF E2 08` | encoded | `08:E2DF` | `08:E753` | Read the stage before checking the completion flag. |
| `08:E75F` | `95 F0` | `08` | `08:F095` | `08:E75E` | Ordinary completion diverts directly to retirement. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:9639

Dispatch the current sequence once per return through the shared helper.

```asm
; Source    M   X   Instruction       Interpretation
00:9639   8   8   LDX $D0           ; Use the direct-page mode byte as a table index.
00:963B   8   8   JSR ($9643,X)     ; Offset two enters the second-level dispatch used by the stage 07 sequence.
00:963E   8   8   JSR $815F         ; Synchronize after the selected handler returns.
00:9641   8   8   BRA $00:9639      ; Re-read the mode for the next dispatch.
```

### 00:96AE

Select the active branch of the mode using $D1.

```asm
; Source    M   X   Instruction       Interpretation
00:96AE   8   8   LDX $D1           ; Read the next byte offset.
00:96B0   8   8   JMP ($96B3,X)     ; Offset $06 leads through the jump at $00:9D16 to the $D2 sequence.
```

### 00:976C

Distinguish a second generic index-three write from the boss-specific store.

```asm
; Source    M   X   Instruction       Interpretation
00:976C   8   8   STZ $1FB4         ; Clear the checkpoint first.
00:976F   8   8   LDA $1FB2         ; Read the sequence flag without testing the stage here.
00:9772   8   8   BEQ $00:9779      ; When zero leave checkpoint zero.
00:9774   8   8   LDA #$03
00:9776   8   8   STA $1FB4         ; Otherwise set checkpoint three. This alone does not establish stage 07 on this route.
00:9779   8   8   JSR $9FE9         ; Invoke the shared setup routine.
00:977C   8   8   LDA #$04
00:977E   8   8   STA $D1           ; Select the next dispatch level.
00:9780   8   8   STZ $D2           ; Clear $D2.
00:9782   8   8   STZ $D3           ; Clear $D3.
00:9784   8   8   RTS
```

### 00:9785

Within the $D1=4 branch, select the current $D2 handler.

```asm
; Source    M   X   Instruction       Interpretation
00:9785   8   8   LDX $D2           ; Use $D2 as the word-table displacement.
00:9787   8   8   JMP ($978A,X)     ; Offset $0A selects the branch containing the $1FAE test.
```

### 00:9A0D

Select the countdown step in this branch.

```asm
; Source    M   X   Instruction       Interpretation
00:9A0D   8   8   LDX $D3           ; Read the $D3 displacement.
00:9A0F   8   8   JMP ($9A12,X)     ; The first word sets a countdown and the next word handles its expiry.
```

### 00:9A36

Arm the 60-step wait before choosing the sequence.

```asm
; Source    M   X   Instruction       Interpretation
00:9A36   8   8   STZ $1FB5         ; Clear the setup flag.
00:9A39   8   8   LDA #$02
00:9A3B   8   8   STA $D3           ; Set the next step to offset two.
00:9A3D   8   8   LDY #$02
00:9A3F   8   8   JSR $84EF         ; Invoke the helper with Y=2.
00:9A42   8   8   LDA #$3C
00:9A44   8   8   STA $D6           ; Write 60 to the byte timer.
00:9A46   8   8   RTS
```

### 00:9A47

A specific $1FAE value selects the sequence after the timer expires.

```asm
; Source    M   X   Instruction       Interpretation
00:9A47   8   8   DEC $D6           ; Predecrement the timer.
00:9A49   8   8   BNE $00:9A46      ; Nonzero returns via $9A46.
00:9A4B   8   8   LDA #$04
00:9A4D   8   8   STA $D3           ; Install step four before the setup calls.
00:9A4F   8   8   LDA #$3C
00:9A51   8   8   STA $D6           ; Reload the timer with 60.
00:9A53   8   8   JSR $8619         ; Call the shared setup helper.
00:9A56   8   8   STZ $09D1         ; Clear the shared byte.
00:9A59   8   8   JSR $A1CC         ; Run initialization before the optional call.
00:9A5C   8   8   LDA $1FD4
00:9A5F   8   8   BNE $00:9A64      ; Skip the optional helper when $1FD4 is nonzero.
00:9A61   8   8   JSR $A7AC         ; Conditional setup call.
00:9A64   8   8   JSR $A1CC         ; Run shared initialization again.
00:9A67   8   8   LDA $1FAE         ; Read $1FAE after those calls.
00:9A6A   8   8   CMP #$05
00:9A6C   8   8   BNE $00:9A71      ; Values other than five bypass this transition.
00:9A6E   8   8   JMP $9B20         ; For five, select the branch that sets $D1 to six and $1FB2 to one.
```

### 00:9B20

Prepare the sequence by switching $D1 and resetting its nested bytes.

```asm
; Source    M   X   Instruction       Interpretation
00:9B20   8   8   LDA #$06
00:9B22   8   8   STA $D1           ; Set $D1 to 6, selecting the jump to $A250 on the next dispatch.
00:9B24   8   8   STZ $D2           ; Begin at outer offset zero. The later stage 07 branch requires offset four.
00:9B26   8   8   STZ $D3           ; Clear the nested step.
00:9B28   8   8   STZ $D4           ; Clear the next step.
00:9B2A   8   8   STZ $D5           ; Clear the innermost step.
00:9B2C   8   8   LDA #$01
00:9B2E   8   8   STA $1FB2         ; Set $1FB2 to one. Later level setup tests the current value separately.
00:9B31   8   8   RTS
```

### 00:9CC1

One verified caller for the player field loader.

```asm
; Source    M   X   Instruction       Interpretation
00:9CC1   8   8   PHD               ; Preserve direct page.
00:9CC2   8   8   PEA $09D8         ; Push the player slot address as an immediate word.
00:9CC5   8   8   PLD               ; Make $09D8 the active direct page.
00:9CC6   8   8   JSL $00E65B       ; Load the record's player data using this slot. This call is independent of the camera setup.
00:9CCA   8   8   PLD               ; Restore direct page.
```

### 00:9D16

Enter the three-way bank $00 sequence dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
00:9D16   8   8   JMP $A250         ; Transfer to the $D2 selector without changing the existing direct page.
```

### 00:9D67

Enter the level initializer retaining the current checkpoint.

```asm
; Source    M   X   Instruction       Interpretation
00:9D67   8   8   REP #$10          ; Select 16-bit index registers while leaving A byte-sized.
00:9D69   8  16   LDA #$A0
00:9D6B   8  16   STA $09FF         ; Set the player health byte to $A0.
00:9D6E   8  16   REP #$10
00:9D70   8  16   LDA #$09
00:9D72   8  16   STA $00CF         ; Store $09 to the display mode mirror.
00:9D75   8  16   STZ $09D1         ; Clear $09D1 before the resolver call.
```

### 00:9D78

Read the first four bytes of the chosen record.

```asm
; Source    M   X   Instruction       Interpretation
00:9D78   8  16   JSR $E690         ; Resolve relative offsets with a word-sized index.
00:9D7B   8  16   LDA $A4C5,X       ; Address the physical record from $06:A4C5 plus X.
00:9D7E   8  16   STA $1F18         ; Object selector is $00 for checkpoint 3 or $0D for checkpoint 4.
00:9D81   8  16   LDA $A4C6,X
00:9D84   8  16   STA $1F19         ; Both background tile selectors are zero.
00:9D87   8  16   LDA $A4C7,X
00:9D8A   8  16   STA $1F1A         ; Palette selector is $02 for checkpoint 3 or zero for checkpoint 4.
00:9D8D   8  16   LDA $A4C8,X
00:9D90   8  16   STA $1F1B         ; Store the fourth selector, zero in both records.
00:9D93   8  16   SEP #$10          ; Return the index registers to byte width.
```

### 00:9E20

A separate stage 07 resource gate depends on $1FB2, independently of the checkpoint ID.

```asm
; Source    M   X   Instruction       Interpretation
00:9E20   8   8   LDA $1FAD
00:9E23   8   8   CMP #$07
00:9E25   8   8   BNE $00:9E40      ; Other stages skip these calls.
00:9E27   8   8   LDA $1FB2
00:9E2A   8   8   BNE $00:9E40      ; A nonzero $1FB2 skips this group even in stage 07.
00:9E2C   8   8   LDA #$13
00:9E2E   8   8   STA $C1           ; Set the main-screen mirror to $13 on the ungated path.
00:9E30   8   8   LDY #$76
00:9E32   8   8   JSR $AFB6         ; Submit the first group with Y=$76.
00:9E35   8   8   JSR $815F         ; Call the synchronization helper.
00:9E38   8   8   LDY #$74
00:9E3A   8   8   JSR $AFB6         ; Submit the second group with Y=$74.
00:9E3D   8   8   JSR $815F         ; Synchronize before returning to the remaining stage checks.
```

### 00:9E82

Install the camera state before testing for a stage-specific second pass.

```asm
; Source    M   X   Instruction       Interpretation
00:9E82   8   8   JSR $E5E2         ; Read camera geometry and scroll-control program using the selected checkpoint.
00:9E85   8   8   JSR $B347         ; Call the first setup path.
00:9E88   8   8   JSR $B350         ; Run the initial $B350 pass at the background X loaded from the record.
00:9E8B   8   8   JSR $815F         ; Synchronize after this pass.
00:9E8E   8   8   LDA $1FAD
00:9E91   8   8   BNE $00:9EBC      ; Stage 07 is nonzero and bypasses the stage-zero special case.
```

### 00:9EBC

Only stage 07 IDs 3 and 4 run a second pass with background X displaced by 256 pixels.

```asm
; Source    M   X   Instruction       Interpretation
00:9EBC   8   8   LDA $1FAD
00:9EBF   8   8   CMP #$07
00:9EC1   8   8   BNE $00:9EEE      ; Other stages skip this checkpoint-sensitive block.
00:9EC3   8   8   LDA $1FB4         ; Read the current checkpoint as a byte.
00:9EC6   8   8   CMP #$04
00:9EC8   8   8   BEQ $00:9ECE      ; Value four enters the extra pass directly.
00:9ECA   8   8   CMP #$03
00:9ECC   8   8   BNE $00:9EEE      ; After rejecting four, only value three also enters.
00:9ECE   8   8   REP #$21          ; Widen A and clear carry for 16-bit wrapped addition.
00:9ED0  16   8   LDA $1E9D
00:9ED3  16   8   ADC #$0100
00:9ED6  16   8   STA $1E9D         ; Add $0100 to $1E9D. Both records store background X zero.
00:9ED9  16   8   SEP #$20          ; Restore byte A for the calls.
00:9EDB   8   8   JSR $B350         ; Repeat the same $B350 operation used in the initial pass.
00:9EDE   8   8   JSR $815F         ; Synchronize again while the displaced background X is in effect.
00:9EE1   8   8   REP #$21          ; Clear carry and widen A again.
00:9EE3  16   8   LDA $1E9D
00:9EE6  16   8   ADC #$FF00        ; Adding $FF00 subtracts $0100 modulo 65536.
00:9EE9  16   8   STA $1E9D         ; Write the adjusted background X. With an unchanged intermediate value the original is restored.
00:9EEC  16   8   SEP #$20          ; Narrow A before rejoining the ordinary path at $9EEE.
```

### 00:A250

The separate sequence indexes a three-word table by $D2.

```asm
; Source    M   X   Instruction       Interpretation
00:A250   8   8   LDX $D2           ; Load the outer byte displacement.
00:A252   8   8   JMP ($A255,X)     ; Offset $02 selects the preceding sequence and $04 selects the stage 07 sequence.
```

### 00:A25B

First branch of the separate sequence.

```asm
; Source    M   X   Instruction       Interpretation
00:A25B   8   8   LDX $D3           ; Use $D3 to select a step of the $D2=0 branch.
00:A25D   8   8   JMP ($A260,X)     ; Step four selects the next outer phase.
```

### 00:A34D

Move from the initial branch to outer phase two.

```asm
; Source    M   X   Instruction       Interpretation
00:A34D   8   8   LDA #$02
00:A34F   8   8   STA $D2           ; Write two to $D2.
00:A351   8   8   STZ $D3           ; Reset $D3 for entry to the dispatch at $A356.
00:A353   8   8   STZ $D4           ; Reset $D4.
00:A355   8   8   RTS
```

### 00:A356

Select the step that hands control to the stage 07 sequence.

```asm
; Source    M   X   Instruction       Interpretation
00:A356   8   8   LDX $D3           ; The preceding outer branch uses $D3 as a byte displacement.
00:A358   8   8   JMP ($A35B,X)     ; When $D3 is four, dispatch to the handoff at $00:A548.
```

### 00:A3BD

The $D2=2, $D3=2 branch invokes the current $D4 step before updating the scene.

```asm
; Source    M   X   Instruction       Interpretation
00:A3BD   8   8   LDX $D4           ; Load the nested step.
00:A3BF   8   8   JSR ($A3C8,X)     ; Offset $06 selects the last nested dispatch at $A4EE.
00:A3C2   8   8   JSR $CE73         ; Run the scene update after the nested step returns.
00:A3C5   8   8   JMP $D25A         ; Transfer to the remaining update group.
```

### 00:A4B6

Delay the vertical transition in the preceding branch.

```asm
; Source    M   X   Instruction       Interpretation
00:A4B6   8   8   LDA $D5
00:A4B8   8   8   BNE $00:A4C1      ; A nonzero local phase enters the vertical update.
00:A4BA   8   8   DEC $E0
00:A4BC   8   8   BNE $00:A4C0      ; Wait until the byte timer reaches zero.
00:A4BE   8   8   INC $D5           ; Set the local phase to one for the next update.
00:A4C0   8   8   RTS
```

### 00:A4C1

Advance on odd ticks to camera Y $02E8, then arm the final transition steps.

```asm
; Source    M   X   Instruction       Interpretation
00:A4C1   8   8   LDA $09CC
00:A4C4   8   8   LSR A
00:A4C5   8   8   BCC $00:A4ED      ; Skip movement on even values of $09CC.
00:A4C7   8   8   REP #$20          ; Use word A for coordinates.
00:A4C9  16   8   INC $09E0         ; Advance the player's integer Y by one pixel.
00:A4CC  16   8   LDA $1E60
00:A4CF  16   8   STA $1E7C         ; Keep the previous camera Y.
00:A4D2  16   8   INC A
00:A4D3  16   8   STA $1E60         ; Advance camera Y by one pixel.
00:A4D6  16   8   STA $1E6A         ; Set the effective minimum to this Y.
00:A4D9  16   8   STA $1E6C         ; Set the effective maximum to this Y.
00:A4DC  16   8   CMP #$02E8        ; Test equality with $02E8.
00:A4DF  16   8   SEP #$20          ; Return A to byte width without altering the comparison result.
00:A4E1   8   8   BNE $00:A4ED      ; Keep the present phase until equality.
00:A4E3   8   8   LDA #$78
00:A4E5   8   8   STA $E0           ; Seed the following wait with 120.
00:A4E7   8   8   LDA #$06
00:A4E9   8   8   STA $D4           ; Select $D4=6 for the last nested branch.
00:A4EB   8   8   STZ $D5           ; Reset $D5 to the initial wait step.
00:A4ED   8   8   RTS
```

### 00:A4EE

Dispatch the final nested step of the preceding branch.

```asm
; Source    M   X   Instruction       Interpretation
00:A4EE   8   8   LDX $D5           ; Read the byte at $D5.
00:A4F0   8   8   JMP ($A4F3,X)     ; Offset six selects the transition gate.
```

### 00:A4FB

Wait on the $E0 countdown before advancing the nested sequence.

```asm
; Source    M   X   Instruction       Interpretation
00:A4FB   8   8   DEC $E0
00:A4FD   8   8   BNE $00:A507      ; Return while the timer is nonzero.
00:A4FF   8   8   JSL $08DC9C       ; Call the player helper when the timer expires.
00:A503   8   8   LDA #$02
00:A505   8   8   STA $D5           ; Select step $02.
00:A507   8   8   RTS
```

### 00:A508

Wait for player ground contact before the final timer.

```asm
; Source    M   X   Instruction       Interpretation
00:A508   8   8   LDA $0A03
00:A50B   8   8   BIT #$04          ; Test player contact bit 2.
00:A50D   8   8   BEQ $00:A51B      ; Without contact preserve the current step.
00:A50F   8   8   LDA #$3C
00:A511   8   8   STA $E0           ; Seed a 60-update timer on contact.
00:A513   8   8   JSL $15F979       ; Invoke the transition helper.
00:A517   8   8   LDA #$04
00:A519   8   8   STA $D5           ; Set step $04.
00:A51B   8   8   RTS
```

### 00:A51C

Commit step six after the final timed wait.

```asm
; Source    M   X   Instruction       Interpretation
00:A51C   8   8   DEC $E0
00:A51E   8   8   BNE $00:A532      ; Return while the second countdown is positive.
00:A520   8   8   LDA #$61
00:A522   8   8   JSL $00EA07       ; Invoke the shared request helper.
00:A526   8   8   LDA #$01
00:A528   8   8   STA $1F48         ; Write one to the first transition byte.
00:A52B   8   8   STA $1F4B         ; Write one to the second transition byte.
00:A52E   8   8   LDA #$06
00:A530   8   8   STA $D5           ; Select $D5=6. The next step checks $0060.
00:A532   8   8   RTS
```

### 00:A533

Finish the preceding branch once $0060 is clear.

```asm
; Source    M   X   Instruction       Interpretation
00:A533   8   8   LDA $0060
00:A536   8   8   BNE $00:A532      ; A nonzero byte returns through $00:A532 and leaves $D3 unchanged.
00:A538   8   8   LDA #$04
00:A53A   8   8   STA $D3           ; Set $D3 to four. At $D2=2 this selects the handoff at $A548.
00:A53C   8   8   STZ $D4           ; Clear $D4.
00:A53E   8   8   STZ $D5           ; Clear $D5.
00:A540   8   8   LDY #$02
00:A542   8   8   JSR $84EF         ; Call the shared helper with Y=2.
00:A545   8   8   JMP $8619         ; Transfer to the common exit helper.
```

### 00:A548

Set the exact entry conditions for the stage 07 initializer.

```asm
; Source    M   X   Instruction       Interpretation
00:A548   8   8   LDA #$FF
00:A54A   8   8   STA $1F54         ; Publish $FF to the shared sequence byte.
00:A54D   8   8   LDA #$04
00:A54F   8   8   STA $D2           ; Set $D2 to four, selecting the word at $00:A259.
00:A551   8   8   STZ $D3           ; Clear $D3, selecting the word at $00:A55B.
00:A553   8   8   STZ $D4           ; Clear $D4 so the new phase executes its selector writes.
00:A555   8   8   RTS
```

### 00:A556

Separate bank $00 sequence with local step $D3.

```asm
; Source    M   X   Instruction       Interpretation
00:A556   8   8   LDX $D3           ; Use the current step as a byte index.
00:A558   8   8   JMP ($A55B,X)     ; The first of three words reaches the stage and checkpoint setup path.
```

### 00:A561

On the first substep, write the stage and checkpoint explicitly.

```asm
; Source    M   X   Instruction       Interpretation
00:A561   8   8   LDX $D4           ; Read the nested step.
00:A563   8   8   BNE $00:A58E      ; A nonzero step bypasses both writes.
00:A565   8   8   JSR $A1CC         ; Call common setup before overwriting the selectors.
00:A568   8   8   LDA #$07
00:A56A   8   8   STA $1FAD         ; Write stage $07 unconditionally on this branch.
00:A56D   8   8   LDA #$04
00:A56F   8   8   STA $1FB4         ; Set checkpoint 4. This is independent of the two stage checkpoint-trigger parameters.
00:A572   8   8   LDY #$12
00:A574   8   8   JSR $AFB6         ; Call shared setup with Y=$12.
00:A577   8   8   JSR $815F         ; Wait at the common synchronization helper.
00:A57A   8   8   JSR $A6B5         ; Call the next setup routine with the new selection.
00:A57D   8   8   STZ $1FAE         ; Clear $1FAE after the call.
00:A580   8   8   STZ $1F54         ; Clear $1F54.
00:A583   8   8   LDY #$0E
00:A585   8   8   JSL $018011       ; Call the shared operation with Y=$0E.
00:A589   8   8   INC $D4           ; Advance the nested step so the selector pair is not written again on the next pass.
00:A58B   8   8   JMP $815F         ; Tail-call the same synchronization helper.
```

### 00:A6B5

Use the ordinary level initializer from the bank $00 sequence.

```asm
; Source    M   X   Instruction       Interpretation
00:A6B5   8   8   JSR $DB74         ; Run the preceding shared initialization routine.
00:A6B8   8   8   JSR $9D67         ; Enter the initialization routine that resolves and reads the four selectors.
00:A6BB   8   8   LDA #$04
00:A6BD   8   8   STA $1F23         ; Write $04 to $1F23 after it returns.
00:A6C0   8   8   STA $1F22         ; Copy the same byte to $1F22.
00:A6C3   8   8   JMP $815F         ; Tail-call the common helper.
```

### 00:B350

Prepare a background pass and process two row offsets per pair.

```asm
; Source    M   X   Instruction       Interpretation
00:B350   8   8   PHB               ; Preserve the data bank and status for this pass.
00:B351   8   8   PHP
00:B352   8   8   REP #$30          ; Use word registers while staging the coordinates.
00:B354  16  16   JSR $B803         ; Copy the current background coordinates into scratch, including the displaced X on the extra pass.
00:B357  16  16   LDA #$00F0        ; Start the row offset at 240 pixels.
00:B35A  16  16   JSR $B36E         ; Process one row and subtract 16 from the offset.
00:B35D  16  16   BMI $00:B36B      ; Stop if the resulting offset has bit 15 set.
00:B35F  16  16   JSR $B36E         ; Process a second row.
00:B362  16  16   BMI $00:B36B      ; Stop at the negative sentinel without making the intervening call.
00:B364  16  16   PHA               ; Save the next offset around the helper.
00:B365  16  16   JSR $815F         ; Invoke the common synchronization routine between pairs.
00:B368  16  16   PLA
00:B369  16  16   BRA $00:B35A      ; Repeat at the first row call.
```

### 00:B36B

Restore the status saved by the background pass.

```asm
; Source    M   X   Instruction       Interpretation
00:B36B  16  16   PLP               ; Both stage 07 callers entered with byte A and indices.
```

### 00:B36C

Return from the background pass.

```asm
; Source    M   X   Instruction       Interpretation
00:B36C   8   8   PLB               ; Restore the saved data bank.
00:B36D   8   8   RTS
```

### 00:B36E

Build one row coordinate from the saved origin.

```asm
; Source    M   X   Instruction       Interpretation
00:B36E  16  16   PHA               ; Save the current row offset.
00:B36F  16  16   CLC
00:B370  16  16   ADC $1FE2         ; Add the staged background Y.
00:B373  16  16   STA $02           ; Use the result as the row Y word.
00:B375  16  16   LDA $1FE0         ; Load the staged X from the setup routine.
00:B378  16  16   STA $00           ; Use this pass's X at direct offset zero.
00:B37A  16  16   JSR $B441         ; Pass the prepared coordinate pair to the row helper.
00:B37D  16  16   PLA               ; Restore the row offset.
00:B37E  16  16   SEC
00:B37F  16  16   SBC #$0010        ; Subtract 16. The caller checks the result's sign.
00:B382  16  16   RTS
```

### 00:B803

Read the active origin, separately from its undisplaced companion copy.

```asm
; Source    M   X   Instruction       Interpretation
00:B803  16  16   LDA #$5800
00:B806  16  16   STA $1FDE         ; Write the background pass constant $5800.
00:B809  16  16   LDA $1E9D         ; Read the primary X word adjusted by the checkpoint-specific branch.
00:B80C  16  16   STA $1FE0         ; Stage this pass's X at $1FE0.
00:B80F  16  16   LDA $1EA0
00:B812  16  16   STA $1FE2         ; Stage its Y at $1FE2.
00:B815  16  16   LDA $1EBA
00:B818  16  16   STA $1FE4         ; Stage the second X separately at $1FE4.
00:B81B  16  16   LDA $1EBC
00:B81E  16  16   STA $1FE6         ; Stage the second Y at $1FE6.
00:B821  16  16   LDA #$EC00
00:B824  16  16   STA $1FED         ; Set the pass parameter to $EC00.
00:B827  16  16   LDA #$A600
00:B82A  16  16   STA $1FE8         ; Set the next parameter to $A600.
00:B82D  16  16   LDA $09C8
00:B830  16  16   STA $1FEA         ; Copy the first two bytes starting at $09C8.
00:B833  16  16   LDA $09C9
00:B836  16  16   STA $1FEB         ; Copy the overlapping word starting at $09C9.
00:B839  16  16   RTS
```

### 00:D21B

Look up the event ID in the normal slot dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
00:D21B  16   8   SEP #$20          ; On the ordinary slot path A was widened for position snapshots. Restore byte A.
00:D21D   8   8   LDA #$80
00:D21F   8   8   TRB $0E           ; Clear the slot's bit 7 in +$0E.
00:D221   8   8   LDA $0A           ; Read ID $35 for Overdrive Ostrich.
00:D223   8   8   ASL A             ; Double the event ID, yielding $6A.
00:D224   8   8   TAX
00:D225   8   8   JMP ($FB8E,X)     ; Jump through the word at $00:FBF8 for this event.
```

### 00:DB74

Clear a separate WRAM region without overwriting either selector.

```asm
; Source    M   X   Instruction       Interpretation
00:DB74   8   8   PHB               ; Save the caller's data bank.
00:DB75   8   8   PHD               ; Preserve direct page.
00:DB76   8   8   LDA #$7E
00:DB78   8   8   PHA
00:DB79   8   8   PLB               ; Use data bank $7E.
00:DB7A   8   8   REP #$30          ; Clear words using a 16-bit index.
00:DB7C  16  16   LDX #$03FE
00:DB7F  16  16   STZ $FA02,X       ; Store zero from $7E:FE00 down through $7E:FA02 in steps of two.
00:DB82  16  16   DEX
00:DB83  16  16   DEX
00:DB84  16  16   BPL $00:DB7F      ; Loop through index zero inclusive for 512 words.
00:DB86  16  16   SEP #$30          ; Restore byte widths.
00:DB88   8   8   PLD
00:DB89   8   8   PLB               ; Restore the caller's data bank.
00:DB8A   8   8   RTS
```

### 00:E5E2

Copy the selected camera bounds, background origin and optional scroll-control program.

```asm
; Source    M   X   Instruction       Interpretation
00:E5E2   8   8   PHP               ; Preserve entry flags and widths.
00:E5E3   8   8   SEP #$20
00:E5E5   8   8   REP #$10          ; Use a 16-bit record displacement.
00:E5E7   8  16   LDA #$02
00:E5E9   8  16   STA $1E99         ; Set control $02 before applying the selected program.
00:E5EC   8  16   JSR $E690         ; Resolve the same stage and checkpoint for the geometry copy.
00:E5EF   8  16   REP #$20          ; Copy integer fields as 16-bit words.
00:E5F1  16  16   LDA $A4CD,X
00:E5F4  16  16   STA $1E5D         ; Primary camera X is $17A8 for index 3 or $1E00 for index 4.
00:E5F7  16  16   STA $1E7A         ; Copy X to the second camera coordinate.
00:E5FA  16  16   STA $00B5         ; Publish horizontal scroll.
00:E5FD  16  16   LDA $A4CF,X
00:E600  16  16   STA $1E60         ; Camera Y is $0318 or $0410 respectively.
00:E603  16  16   STA $1E7C         ; Copy Y to the second camera coordinate.
00:E606  16  16   STA $00B7         ; Publish vertical scroll.
00:E609  16  16   STA $1E6A         ; Seed the effective minimum Y with camera Y.
00:E60C  16  16   STA $1E78         ; Seed the requested minimum Y with that same word.
00:E60F  16  16   LDA $A4D1,X
00:E612  16  16   STA $1E9D         ; Both stage 07 extra records initially set background X to zero.
00:E615  16  16   STA $1EBA         ; Copy the second background X word.
00:E618  16  16   STA $00B9         ; Update the background X mirror.
00:E61B  16  16   LDA $A4D3,X
00:E61E  16  16   STA $1EA0         ; Set background Y to $0100 in both records.
00:E621  16  16   STA $1EBC         ; Copy the second background Y word.
00:E624  16  16   STA $00BB         ; Update the background Y mirror.
00:E627  16  16   LDA $A4D5,X
00:E62A  16  16   STA $1E66         ; Effective left is $17A8 or $0000.
00:E62D  16  16   STA $1E6E         ; Store requested left.
00:E630  16  16   LDA $A4D7,X
00:E633  16  16   STA $1E68         ; Effective right is $1E00 or $1F00.
00:E636  16  16   STA $1E70         ; Store requested right.
00:E639  16  16   LDA $A4DB,X
00:E63C  16  16   STA $1E6C         ; Effective bottom equals the initial camera Y for these two records.
00:E63F  16  16   STA $1E7E         ; Store requested bottom.
00:E642  16  16   LDA $A4DD,X
00:E645  16  16   STA $1EA2         ; Store the first zero parameter.
00:E648  16  16   LDA $A4DF,X
00:E64B  16  16   STA $1EA4         ; Store the second zero parameter.
00:E64E  16  16   LDA $A4E1,X
00:E651  16  16   AND #$00FF        ; Keep only the selector at record +$1C.
00:E654  16  16   TAY               ; Both records use byte offset $10 in the write-list table.
00:E655  16  16   JSL $01820B       ; Execute the write-list interpreter. The selected program changes $1E99 to $0C.
00:E659  16  16   PLP               ; Restore the caller's processor flags.
```

### 00:E65A

Return from the camera copy after PLP.

```asm
; Source    M   X   Instruction       Interpretation
00:E65A   8   8   RTS               ; At the $00:9E82 call site, A and both indices are back to byte width.
```

### 00:E65B

Read the spawn and teleport bytes when the player initializer requests this record.

```asm
; Source    M   X   Instruction       Interpretation
00:E65B   8   8   PHP
00:E65C   8   8   SEP #$20          ; Read byte values with a word index.
00:E65E   8   8   REP #$10
00:E660   8  16   JSR $E690         ; Resolve the active stage and checkpoint independently of the earlier selector copy.
00:E663   8  16   LDA $A4E2,X
00:E666   8  16   STA $64           ; Both records write eight to player +$64.
00:E668   8  16   LDA $A4E3,X
00:E66B   8  16   STA $69           ; Player +$69 receives $40 for index 3 and zero for index 4.
00:E66D   8  16   REP #$20          ; Widen A for the integer spawn coordinates.
00:E66F  16  16   LDA $A4C9,X
00:E672  16  16   STA $05           ; Store X=$17E8 or $1F10.
00:E674  16  16   LDA $A4CB,X
00:E677  16  16   STA $08           ; Store Y=$0318 or $0496.
00:E679  16  16   PLP               ; Restore the caller's status before returning.
```

### 00:E67A

Return from the separate player copy after PLP.

```asm
; Source    M   X   Instruction       Interpretation
00:E67A   8   8   RTL               ; Return with the caller's widths.
```

### 00:E690

Resolve the two relative word offsets against the same directory base.

```asm
; Source    M   X   Instruction       Interpretation
00:E690   8  16   REP #$20          ; Widen A while the caller already has word indices.
00:E692  16  16   LDA $1FB4         ; Read the checkpoint byte and its neighbor as a word.
00:E695  16  16   AND #$00FF        ; Discard the neighboring byte.
00:E698  16  16   ASL A
00:E699  16  16   STA $0000         ; Store twice the ID in absolute scratch. This is 6 or 8 here.
00:E69C  16  16   LDA $1FAD         ; Read the stage selector word.
00:E69F  16  16   AND #$00FF        ; Only stage byte $07 survives here.
00:E6A2  16  16   ASL A
00:E6A3  16  16   TAX               ; Use byte offset $0E for the stage directory.
00:E6A4  16  16   LDA $A4C5,X       ; The stage word at $06:A4D3 is $0062. Its list begins at $06:A527.
00:E6A7  16  16   CLC
00:E6A8  16  16   ADC $0000         ; Add the doubled selector to $0062, producing $0068 or $006A.
00:E6AB  16  16   TAX
00:E6AC  16  16   LDA $A4C5,X       ; Read $0551 at $06:A52D or $0570 at $06:A52F. Both are offsets relative to $06:A4C5.
00:E6AF  16  16   TAX               ; Return the record offset in X, resolving to $06:AA16 or $06:AA35 when indexed from the base.
00:E6B0  16  16   SEP #$20          ; Narrow A for the selector byte reads.
00:E6B2   8  16   RTS
```

### 00:FD63

Type 3 event $35 invokes the shared Overdrive Ostrich handler.

```asm
; Source    M   X   Instruction       Interpretation
00:FD63   8   8   JSL $08E6F9       ; The word at $00:FB8E plus twice $35 reaches this long-call stub.
00:FD67   8   8   RTS               ; Return to the event scan after the handler returns.
```

### 01:820B

Enter the scroll-control write-list interpreter with the selector in word Y.

```asm
; Source    M   X   Instruction       Interpretation
01:820B  16  16   JSR $820F         ; Call the local parser using the low byte of Y.
01:820E  16  16   RTL
```

### 01:820F

Read the bank-relative program pointer and its first count and width.

```asm
; Source    M   X   Instruction       Interpretation
01:820F  16  16   PHD               ; Save the caller's direct page.
01:8210  16  16   PHP               ; Save status for the return.
01:8211  16  16   REP #$20
01:8213  16  16   LDA #$0000
01:8216  16  16   TCD               ; Use direct page zero for interpreter scratch.
01:8217  16  16   SEP #$30          ; Narrow both A and index registers.
01:8219   8   8   LDA $A423,Y       ; At Y=$10 read the low program byte at $06:A433.
01:821C   8   8   STA $10           ; Store the low pointer byte.
01:821E   8   8   LDA $A424,Y       ; Read its high byte at $06:A434.
01:8221   8   8   STA $11           ; Complete the pointer $A4BF in DBR $06.
01:8223   8   8   LDY #$00
01:8225   8   8   LDA ($10),Y       ; The first count is one. The later zero count ends the list.
01:8227   8   8   BEQ $01:8253      ; Stop on the zero terminator.
01:8229   8   8   INY
01:822A   8   8   STA $00           ; Store the number of destinations.
01:822C   8   8   LDA ($10),Y
01:822E   8   8   INY
01:822F   8   8   STA $02           ; Store the width, one byte for this group.
```

### 01:8231

Read destination $1E99 and write one byte from the selected list.

```asm
; Source    M   X   Instruction       Interpretation
01:8231   8   8   LDA ($10),Y
01:8233   8   8   INY
01:8234   8   8   STA $14           ; Save the low destination byte.
01:8236   8   8   LDA ($10),Y
01:8238   8   8   INY
01:8239   8   8   STA $15           ; Save the high destination byte.
01:823B   8   8   LDX $02           ; Load the payload width.
01:823D   8   8   LDA ($10),Y       ; Read the byte $0C.
01:823F   8   8   INY
01:8240   8   8   STA ($14)         ; Write the byte through the destination pointer.
01:8242   8   8   DEX
01:8243   8   8   BEQ $01:824D      ; One byte exhausts this destination, skipping the address increment.
```

### 01:824D

Finish the single destination.

```asm
; Source    M   X   Instruction       Interpretation
01:824D   8   8   DEC $00           ; The only group decreases from one to zero.
01:824F   8   8   BNE $01:8231      ; A remaining count would read another destination.
01:8251   8   8   BRA $01:8225      ; Read the next count at the terminator.
```

### 01:8253

Restore the caller's word widths.

```asm
; Source    M   X   Instruction       Interpretation
01:8253   8   8   PLP               ; Restore status saved before narrowing both registers.
```

### 01:8254

Finish the list interpreter.

```asm
; Source    M   X   Instruction       Interpretation
01:8254  16  16   PLD               ; Restore the previous direct page.
01:8255  16  16   RTS
```

### 08:E2DF

Return the rematch comparison in Z.

```asm
; Source    M   X   Instruction       Interpretation
08:E2DF   8   8   LDA $1FAD         ; Load the stage byte.
08:E2E2   8   8   CMP #$0C          ; Only stage $0C sets Z.
08:E2E4   8   8   RTL
```

### 08:E6F9

Decode the actor role using an existing byte displacement.

```asm
; Source    M   X   Instruction       Interpretation
08:E6F9   8   8   LDA $0B           ; Read the event subtype from the actor slot.
08:E6FB   8   8   AND #$7F          ; Ignore bit 7, leaving the role table byte offset.
08:E6FD   8   8   TAX
08:E6FE   8   8   JSR ($E702,X)     ; Subtype zero at stage 07 placement 99 calls the body role.
08:E701   8   8   RTL               ; Return to the event stub.
```

### 08:E708

Select the body lifetime.

```asm
; Source    M   X   Instruction       Interpretation
08:E708   8   8   LDX $01           ; Read lifetime +$01.
08:E70A   8   8   JMP ($E70D,X)     ; Offset zero enters the initial body state dispatch.
```

### 08:E715

Select the introduction step by byte offset.

```asm
; Source    M   X   Instruction       Interpretation
08:E715   8   8   LDX $02           ; Read the introduction phase from +$02.
08:E717   8   8   JMP ($E71A,X)     ; The first two offsets lead to the initial gate and the stage-specific checkpoint decision.
```

### 08:E722

Gate the body introduction on player contact bit 2.

```asm
; Source    M   X   Instruction       Interpretation
08:E722   8   8   LDA $0A03         ; Read $0A03, corresponding to the player slot at $09D8 plus $2B.
08:E725   8   8   AND #$04          ; Keep only the ground-contact bit.
08:E727   8   8   BNE $08:E72A      ; Advance to the stage gate only when that bit is set.
08:E729   8   8   RTS               ; Otherwise return without touching the checkpoint.
```

### 08:E72A

Enter the waiting phase, bypassing the player-state gate specifically in stage 07.

```asm
; Source    M   X   Instruction       Interpretation
08:E72A   8   8   LDA $1FAD
08:E72D   8   8   CMP #$07
08:E72F   8   8   BEQ $08:E736      ; Stage $07 jumps directly to the player lock.
08:E731   8   8   LDA $09DA
08:E734   8   8   BNE $08:E74D      ; Other stages wait for player +$02 to become zero.
08:E736   8   8   JSL $08DCDD       ; Request player control lock.
08:E73A   8   8   JSL $08E2DF       ; Test for the stage $0C rematch.
08:E73E   8   8   BEQ $08:E749      ; A rematch bypasses the resource change.
08:E740   8   8   LDA #$00
08:E742   8   8   STA $1F18         ; Ordinary entry sets the object selector to zero.
08:E745   8   8   JSL $00AD18       ; Invoke the object-load helper before setting the next phase.
08:E749   8   8   LDA #$02
08:E74B   8   8   STA $02           ; Store phase $02 for a later dispatch.
08:E74D   8   8   RTS               ; Return to the role dispatcher.
```

### 08:E74E

Wait for the shared gate and exclude a previously cleared ordinary fight.

```asm
; Source    M   X   Instruction       Interpretation
08:E74E   8   8   LDA $0040         ; Test the absolute byte at $0040.
08:E751   8   8   BNE $08:E74D      ; If nonzero, return through $08:E74D.
08:E753   8   8   JSL $08E2DF       ; Compare the stage against $0C in the shared helper.
08:E757   8   8   BEQ $08:E761      ; Skip the completion flag on a rematch.
08:E759   8   8   BIT $1FC3         ; Load V from bit 6 of $1FC3.
08:E75C   8   8   BVC $08:E761      ; A clear completion bit continues toward the stage comparison.
08:E75E   8   8   JMP $F095         ; When the bit is set outside a rematch, branch away before writing checkpoint 3.
```

### 08:E761

Wait for the second gate and keep the rematch path out of the stage 07 store.

```asm
; Source    M   X   Instruction       Interpretation
08:E761   8   8   LDA $1F38
08:E764   8   8   BNE $08:E74D      ; Return if $1F38 remains nonzero.
08:E766   8   8   LDA $1FAD         ; Reload stage after the two readiness checks.
08:E769   8   8   CMP #$07
08:E76B   8   8   BEQ $08:E77D      ; Stage $07 alone reaches the checkpoint-three store.
08:E76D   8   8   REP #$10          ; On other stages widen both index registers.
08:E76F   8  16   LDY #$0182
08:E772   8  16   LDX #$0050
08:E775   8  16   JSL $018000       ; Call a separate transfer helper with Y=$0182 and X=$0050.
08:E779   8  16   SEP #$10          ; Restore byte indices.
08:E77B   8   8   BRA $08:E782      ; Rejoin at the phase change after skipping the checkpoint write.
```

### 08:E77D

Write selector 3 on the stage 07 branch and join common setup.

```asm
; Source    M   X   Instruction       Interpretation
08:E77D   8   8   LDA #$03          ; Use the literal checkpoint ID 3.
08:E77F   8   8   STA $1FB4         ; Store the selector as one byte. No geometry is copied by this instruction.
08:E782   8   8   LDA #$04
08:E784   8   8   STA $02           ; Advance the actor's local phase to $04 on the common path.
08:E786   8   8   LDA #$04
08:E788   8   8   STA $00A3         ; Write $04 to the shared setup byte.
```

### 08:F095

Exit taken when the ordinary completion bit is already set.

```asm
; Source    M   X   Instruction       Interpretation
08:F095   8   8   JSL $08E2DF       ; Recheck the rematch stage for this shared exit.
08:F099   8   8   BEQ $08:F0A8      ; A rematch takes a different completion branch.
08:F09B   8   8   LDA #$FF
08:F09D   8   8   STA $1FC3         ; Store $FF in the ordinary completion byte.
08:F0A0   8   8   INC $1F36         ; Advance the shared completion counter.
08:F0A3   8   8   JSL $00DB5C       ; Retire the body without selecting checkpoint 3.
08:F0A7   8   8   RTS
```

## Sources

- `docs/parity/native-checkpoints/README.md`
- `docs/parity/native-code/x2/x2-checkpoint-loader.md`
- `docs/levels/type2-runtime-coverage.md`
- `docs/bosses/X2.md`
- `docs/bosses/review/X2-OverdriveOstrich.md`
- `XSharp.Bosses.X2/Controllers/OverdriveOstrichControl.cs`
- `XSharp.LevelSandbox/Assets/Levels/X2/07.xlevel`
- `XSharp.Tests/X2CheckpointTeleportTests.cs`
- `tools/parity/native_checkpoints.py`
- `XSharp.Bosses.X2/OverdriveOstrich.cs`

## Open questions

- This is static evidence from the local ROM and level package. It does not establish a player route, input sequence, death timing or restart behavior in a live fight.
- OverdriveOstrichControl.Open emits Request.LoadIntro after its readiness checks. The host switch in OverdriveOstrich.cs has no matching case that assigns checkpoint 3. This comparison is limited to those classes and the default stage package. Other runtime mechanisms were not exercised.
- The seven nested resource snapshots in the inspected 07.xlevel contain no checkpoints/checkpoints.json entry. They are not independent lists of the physical stage records.
- The $D1=6 sequence contains additional intermediate actions outside this listing. The code proves the local handoffs and selector assignment when those steps run. It does not identify a manual route through every preceding action. The separate store at $00:9776 is not stage-specific.
- The bank $00 stage 07 initializer calls the selector and camera readers. The player fields are described for a separate player-load call. There is no assumption that the stage 07 sequence actually spawns the player at the stored location. The relative loads assume the normal DBR $06.
