# X3 — Stage 00 scripted checkpoint selection

Static review of USA X3 SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC, also recorded by X3/00.xlevel. The stage 00 directory has seven entries. The default package contains only 0, 1 and 2. Its only type 2 events with IDs $02 or $0B are $0B subtypes 1 and 2 at indices 3 and 88, consistent with MMXCore.LoadCheckpoints using the highest low nibble plus one. No alternate checkpoint list was present in the stage 00 archive. The four other selectors have explicit bank-zero writers. Checkpoint 3 has an all-eight-clear path and a temporary redirect with a saved return. Progression 5 selects a sequence writing checkpoint 4 twice, with an explicit stage load on the later path. A separate $38/$39/$3A sequence uses checkpoints 5 and 6 in order unless interrupted. The reviewed code establishes conditional selection and loader calls. A runtime playthrough of any route is unverified. Control bytes and program-bank table displacements use byte A and byte indices, corroborated by the immediate operands and SEP #$30 at $00:AB85. Word camera arithmetic and DB=$06 record access are identified separately.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $1FAE | 1 | Stage ID. The explicit selector pairs in the bank-zero scripts use stage zero. The temporary route saves and restores the original stage. | `00:9149`, `00:91E4`, `00:A578`, `00:AB9E`, `00:ADBC`, `00:A0B8`, `00:A16C`, `00:E60D` |
| Low WRAM | $1FB5 | 1 | Checkpoint index. The bank-zero scripts install 3, 4, 5 and 6 directly. The resolver uses only the low byte of the word read. | `00:A57D`, `00:ABA3`, `00:ADC1`, `00:9A7F`, `00:9151`, `00:91EC`, `00:A172`, `00:E603` |
| Low WRAM | $1FAF | 1 | Progression value. Five selects the branch that writes checkpoint 4. Zero is required by the all-clear route to checkpoint 3. Two actor-side writers of value 5 are shown separately. | `00:9DD8`, `00:9DDB`, `00:9DF8`, `00:ABC6`, `00:ADCF`, `03:B975`, `07:97B4` |
| Low WRAM | $1FB0 | 1 | Bit 6 affects the special two-clear case. Bit 7 blocks the all-clear checkpoint 3 request. On successful setup bits 5 through 7 are set together. | `00:9DEC`, `00:9DEF`, `00:9DFD`, `00:9E00`, `00:9E2E` |
| Low WRAM | $1FB3 | 1 | Nonzero selects 4 instead of 0 in the independent checkpoint reset route. The progression-5 sequence writes 1 initially and 2 after its explicit load. | `00:9A78`, `00:9A7B`, `00:9E44`, `00:ADDC` |
| Low WRAM | $1FBC | 15 | Eight byte values at offsets 0, 2, 4, 6, 8, 10, 12 and 14. Ownership is bit 6. The loop reads the highest address first, so the final mask maps bit 0 to $1FBC and bit 7 to $1FCA. | `00:A4A1`, `00:A4A3`, `00:A4A5`, `00:A4B2`, `00:A4B6` |
| Low WRAM | $1F36 | 1 | A sign test controls the temporary return and can advance a running word timer into progression testing. The dedicated actor writes 1 on expiry, which does not by itself satisfy the sign test. | `00:9D6D`, `00:9D70`, `00:A158`, `00:A15B`, `03:B867`, `03:B970`, `07:97C3` |
| Low WRAM | $00E0 | 2 | Temporary stage and checkpoint bytes respectively. Both are restored before resuming at $9A85, which skips the selector reset. | `00:A0BB`, `00:A0C1`, `00:A169`, `00:A16C`, `00:A16F`, `00:A172` |
| Low WRAM | $1E60 | 2 | Primary camera Y in pixels. The $A54F wrapper saves it and subtracts 256. The two checkpoint 3 transitions add 32 per dispatch until the overshoot branch restores the target. | `00:E571`, `00:A562`, `00:A56B`, `00:9E74`, `00:9E84`, `00:A0EE`, `00:A0FE` |
| Low WRAM | $1E7C | 2 | Paired camera Y. The $A54F wrapper initially writes saved Y minus 288 modulo 65536, then the two checkpoint 3 continuations copy the saved target. | `00:E574`, `00:A572`, `00:9E87`, `00:A101` |
| Script direct page | $38 | 4 | Four consecutive nested offsets at $38 through $3B. The first sequence uses $39 = 2 to run $3A, where 0 selects checkpoint 5 and 6 selects checkpoint 6. Offset 2 indexes another table by $3B. | `00:8864`, `00:88BB`, `00:88EB`, `00:9115`, `00:9163`, `00:9142`, `00:91CD`, `00:91D8` |
| Script direct page | $D0 | 5 | Offsets for nested dispatch tables at $D0 through $D4. They are raw byte offsets, so a two-byte entry advances an even selector by two. The branch guard at $ADB2 instead checks $D4 only for zero. | `00:9987`, `00:99F9`, `00:9AD6`, `00:9D79`, `00:AB87`, `00:AB90`, `00:AC55`, `00:ADB2` |
| Script direct page | $D6 | 2 | Phase-dependent scratch. At $9D61 it is a word timer. At $9DB0 and $A0CB the low byte counts down from 60. The $A54F wrapper overwrites the word with camera Y for the scroll. | `00:9D61`, `00:9DB0`, `00:A0CB`, `00:A565`, `00:9E77`, `00:A0F1` |
| Script direct page | $D8 | 2 | Two independent bytes in the checkpoint 5 sequence. $D8 starts at 48. $D9 starts at 128 and is replaced with 96 before the last delay leading to checkpoint 6. | `00:9172`, `00:9186`, `00:9190`, `00:91BE`, `00:91C4`, `00:91D2` |
| Actor slot $0CC8 | +$01 | 3 | Phase $12, action $2C and substep 6 form the dedicated actor route to the progression-5 countdown. These are byte offsets in three separate tables. | `03:A822`, `03:B53D`, `03:B86A` |
| Actor slot $0CC8 | +$3C | 1 | A byte countdown seeded with $F0. The substep tests for zero after decrement and publishes the value 5 only then. | `03:B962`, `03:B96A`, `03:B96C`, `03:B975` |
| Directory $06:A8E4 | +$0000 | 4 | The first two little-endian row offsets are $001E and $002C. Their 14-byte difference bounds seven stage-zero entries. The actor and campaign scripts use primary selectors, independent of the package count. | `00:E615`, `00:E619` |
| Directory $06:A8E4 | +$0024 | 8 | Stage 00 checkpoint words 3 through 6 are at $06:A908, $06:A90A, $06:A90C and $06:A90E. Relative displacements $00E8, $0108, $0128 and $0148 resolve against the directory base. | `00:E609`, `00:E619`, `00:E61D`, `00:E620` |
| Directory $06:A8E4 | +$00E8 | 32 | Checkpoint 3 at $06:A9CC. Selectors $0E/$00/$08, player (7008,512), camera (6912,512). Horizontal origin limits are both 6912. The two vertical limits are 512. The record has player +$69 = $40. These positions are record values before any script adjustment. | `00:E61D`, `00:A1E7`, `00:A1ED`, `00:A1F3`, `00:E562`, `00:E56E`, `00:E5E0`, `00:E5E5`, `00:E5F6` |
| Directory $06:A8E4 | +$0108 | 32 | Checkpoint 4 at $06:A9EC. Selectors $00/$00/$00, player (704,1872), camera (512,1792). Horizontal origin limits 256 through 512. Vertical limits both 1792. Player +$69 = 0. These positions are record values before any script adjustment. | `00:E61D`, `00:A1E7`, `00:A1ED`, `00:A1F3`, `00:E562`, `00:E56E`, `00:E5E0`, `00:E5E5`, `00:E5F6` |
| Directory $06:A8E4 | +$0128 | 32 | Checkpoint 5 at $06:AA0C. Selectors $0A/$00/$00, player (448,1872), camera (256,1792). The limits match checkpoint 4. Player +$69 = 0. These positions are record values before any script adjustment. | `00:E61D`, `00:A1E7`, `00:A1ED`, `00:A1F3`, `00:E562`, `00:E56E`, `00:E5E0`, `00:E5E5`, `00:E5F6` |
| Directory $06:A8E4 | +$0148 | 32 | Checkpoint 6 at $06:AA2C. Selectors $06/$00/$00, player (7040,256), camera (6912,256). Horizontal origin limits 6912 through 7168. Stored top and bottom are 1536. Initial top is 256. Player +$69 = $40. These positions are record values before any script adjustment. | `00:E61D`, `00:A1E7`, `00:A1ED`, `00:A1F3`, `00:E562`, `00:E56E`, `00:E5E0`, `00:E5E5`, `00:E5F6` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:83B7` | `5C 88` | `00` | `00:885C` | `00:83B6` | Reset the outer scripted sequence. |
| `00:886E` | `BB 88` | `00` | `00:88BB` | `00:8866` | Outer offset zero enters the script controller. |
| `00:88E1` | `E9 88` | `00` | `00:88E9` | `00:88BD` | Secondary offset zero arms the script. |
| `00:88E3` | `0E 89` | `00` | `00:890E` | `00:88BD` | Secondary offset two executes the script. |
| `00:890F` | `15 91 00` | encoded | `00:9115` | `00:890E` | Nested script invocation. |
| `00:911B` | `33 91` | `00` | `00:9133` | `00:9117` | Checkpoint 5 setup. |
| `00:911D` | `63 91` | `00` | `00:9163` | `00:9117` | Timed steps after selecting checkpoint 5. |
| `00:911F` | `D2 91` | `00` | `00:91D2` | `00:9117` | Delayed advance to offset six. |
| `00:9121` | `DB 91` | `00` | `00:91DB` | `00:9117` | Checkpoint 6 setup. |
| `00:9168` | `70 91` | `00` | `00:9170` | `00:9165` | Seed the first count. |
| `00:916A` | `86 91` | `00` | `00:9186` | `00:9165` | Wait on $D8. |
| `00:916C` | `9D 91` | `00` | `00:919D` | `00:9165` | Poll the external status. |
| `00:916E` | `AE 91` | `00` | `00:91AE` | `00:9165` | Wait on $D9 and return to the main table. |
| `00:9155` | `4F A5` | `00` | `00:A54F` | `00:9154` | Load checkpoint 5 and apply the camera shift. |
| `00:91F0` | `4F A5` | `00` | `00:A54F` | `00:91EF` | Use the same camera shift after loading checkpoint 6. |
| `00:9993` | `F9 99` | `00` | `00:99F9` | `00:9989` | Active $D0 offset 2. |
| `00:9A00` | `40 9A` | `00` | `00:9A40` | `00:99FB` | Stage preparation at offset 2. |
| `00:9A02` | `D6 9A` | `00` | `00:9AD6` | `00:99FB` | Stage processing at offset 4. |
| `00:9A04` | `78 A1` | `00` | `00:A178` | `00:99FB` | Progression-5 sequence at offset 6. |
| `00:9AE1` | `DE 9C` | `00` | `00:9CDE` | `00:9AD8` | Offset $06 tests the interrupt status. |
| `00:9AE3` | `5F 9D` | `00` | `00:9D5F` | `00:9AD8` | Offset $08 tests the progression timer. |
| `00:9AE5` | `79 9D` | `00` | `00:9D79` | `00:9AD8` | Offset $0A enters the progression table. |
| `00:9AEB` | `A5 A0` | `00` | `00:A0A5` | `00:9AD8` | Offset $10 enters the temporary redirect. |
| `00:A0AA` | `B4 A0` | `00` | `00:A0B4` | `00:A0A7` | Save the previous pair. |
| `00:A0AC` | `CE A0` | `00` | `00:A0CE` | `00:A0A7` | Wait and load checkpoint 3. |
| `00:A0AE` | `E6 A0` | `00` | `00:A0E6` | `00:A0A7` | Update the camera. |
| `00:A0B0` | `2A A1` | `00` | `00:A12A` | `00:A0A7` | Wait on the low nibble of $B4. |
| `00:A0B2` | `44 A1` | `00` | `00:A144` | `00:A0A7` | Wait for the return flag. |
| `00:A0E3` | `78 A5` | `00` | `00:A578` | `00:A0E2` | Temporary checkpoint 3 call. |
| `00:9D7E` | `A2 9D` | `00` | `00:9DA2` | `00:9D7B` | Progression setup at offset zero. |
| `00:9D80` | `B3 9D` | `00` | `00:9DB3` | `00:9D7B` | Countdown and progression decision at offset two. |
| `00:9D96` | `6C 9E` | `00` | `00:9E6C` | `00:9D7B` | Checkpoint 3 camera phase at offset $18. |
| `00:9DE0` | `36 9E` | `00` | `00:9E36` | `00:9DDF` | Progression 5 transfers to the other checkpoint sequence. |
| `00:9DF4` | `9D A4` | `00` | `00:A49D` | `00:9DF3` | Recompute ownership and return the comparison flags. |
| `00:9E2A` | `78 A5` | `00` | `00:A578` | `00:9E29` | All-eight-clear checkpoint 3 call. |
| `00:A58C` | `4F A5` | `00` | `00:A54F` | `00:A58B` | Common load and shift for checkpoint 3. |
| `00:A179` | `85 AB` | `00` | `00:AB85` | `00:A178` | Transfer to the two-branch sequence. |
| `00:AB8C` | `90 AB` | `00` | `00:AB90` | `00:AB89` | First branch. |
| `00:AB8E` | `A7 AD` | `00` | `00:ADA7` | `00:AB89` | Second branch. |
| `00:AB95` | `9B AB` | `00` | `00:AB9B` | `00:AB92` | First stage-zero checkpoint 4 write. |
| `00:AB97` | `55 AC` | `00` | `00:AC55` | `00:AB92` | Intermediate update. |
| `00:AB99` | `8D AD` | `00` | `00:AD8D` | `00:AB92` | Wait before branch change. |
| `00:AC6E` | `73 AD` | `00` | `00:AD73` | `00:AC57` | Final intermediate entry, offset $0E. |
| `00:ADAC` | `B2 AD` | `00` | `00:ADB2` | `00:ADA9` | Second branch starts with the one-time guard. |
| `00:ADCD` | `1D B1` | `00` | `00:B11D` | `00:ADCC` | Load checkpoint 4 through the no-shift path. |
| `00:B121` | `C9 A1` | `00` | `00:A1C9` | `00:B120` | Perform the full stage load. |
| `00:9A45` | `4B 9A` | `00` | `00:9A4B` | `00:9A42` | Stage check at offset 0. |
| `00:9A49` | `75 9A` | `00` | `00:9A75` | `00:9A42` | Stage preparation at offset 4. |
| `80:DA73` | `7A DA` | `80` | `80:DA7A` | `80:DA48` | Dedicated $0CC8 slot ID 1. |
| `80:DA7B` | `22 A8 03` | encoded | `03:A822` | `80:DA7A` | Bank-$03 actor controller. |
| `03:A839` | `3D B5` | `03` | `03:B53D` | `03:A824` | State offset $12 of the dedicated actor. |
| `03:B56E` | `63 B8` | `03` | `03:B863` | `03:B53F` | Action offset $2C. |
| `03:B875` | `65 B9` | `03` | `03:B965` | `03:B86C` | Substep offset 6 writes progression 5 on timer expiry. |
| `80:FA37` | `1B FB` | `80` | `80:FB1B` | `80:DD24` | Ordinary ID 4, program-bank word at $FA2F plus 8. |
| `80:FB1C` | `9F 97 07` | encoded | `07:979F` | `80:FB1B` | Stage-dependent progression writer. |
| `03:B873` | `3C B9` | `03` | `03:B93C` | `03:B86C` | Substep offset 4 updates the two bounds before the final countdown. |
| `00:A553` | `C9 A1` | `00` | `00:A1C9` | `00:A552` | Shared resource and camera load for checkpoints 3, 5 and 6. |
| `00:A1E5` | `01 E6` | `00` | `00:E601` | `00:A1E4` | Record lookup for setup. |
| `00:A283` | `52 E5` | `00` | `00:E552` | `00:A282` | Camera reader. |
| `00:E558` | `01 E6` | `00` | `00:E601` | `00:E557` | Camera lookup. |
| `00:E5D2` | `01 E6` | `00` | `00:E601` | `00:E5D1` | Player lookup. |
| `00:E5F2` | `01 E6` | `00` | `00:E601` | `00:E5F1` | Deferred top lookup. |
| `00:E616` | `E4 A8` | `06` | `06:A8E4` | `00:E615` | Absolute indexed base for the stage row with DB=$06. |
| `00:E61E` | `E4 A8` | `06` | `06:A8E4` | `00:E61D` | Same bank-$06 base for the record displacement. |
| `00:9E92` | `CC E5 00` | encoded | `00:E5CC` | `00:9E91` | Load player coordinates on the progression branch. |
| `00:A10C` | `CC E5 00` | encoded | `00:E5CC` | `00:A10B` | Load player coordinates on the temporary branch. |
| `04:9242` | `EC E5 00` | encoded | `00:E5EC` | `04:9241` | Conditionally replace the camera top. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:83B3

Enter the first bank-zero sequence.

```asm
; Source    M   X   Instruction       Interpretation
00:83B3   8   8   STZ $1FAE         ; Clear the stage byte. The two record writers also explicitly clear it.
00:83B6   8   8   JMP $885C         ; Transfer to the dispatcher reset.
```

### 00:885C

Reset the outer dispatch and step its selected function.

```asm
; Source    M   X   Instruction       Interpretation
00:885C   8   8   STZ $38           ; Start with offset zero at $38.
00:885E   8   8   STZ $39           ; Reset the second dispatch offset.
00:8860   8   8   STZ $3A           ; Start the script at step zero.
00:8862   8   8   STZ $3C           ; Reset $3C. The initial script step clears $3B separately.
00:8864   8   8   LDX $38
00:8866   8   8   JSR ($886E,X)     ; Use the even offset in the bank-zero word table at $886E.
00:8869   8   8   JSR $8162         ; Run the shared frame service after the selected routine.
00:886C   8   8   BRA $00:8864      ; Repeat with the current outer selector.
```

### 00:88BB

Run the second dispatch before checking for a skip.

```asm
; Source    M   X   Instruction       Interpretation
00:88BB   8   8   LDX $39
00:88BD   8   8   JSR ($88E1,X)     ; Offset 0 initializes the sequence. Offset 2 invokes the script.
00:88C0   8   8   LDX $39
00:88C2   8   8   BEQ $00:88E0      ; An unchanged zero state skips the interruption test.
00:88C4   8   8   LDA $AD
00:88C6   8   8   BIT #$10
00:88C8   8   8   BEQ $00:88E0      ; Continue normally if bit $10 of the input byte is clear.
00:88CA   8   8   LDA #$01
00:88CC   8   8   TRB $1FB2         ; The interruption clears bit 0 of $1FB2.
00:88CF   8   8   LDA #$F1
00:88D1   8   8   JSR $8579         ; Call the external transition service.
00:88D4   8   8   LDA #$02
00:88D6   8   8   STA $38           ; Switch $38 to the next outer entry.
00:88D8   8   8   STZ $39           ; Clear the secondary selector.
00:88DA   8   8   STZ $3A           ; Discard the current main script step.
00:88DC   8   8   STZ $3B           ; Discard its substep.
00:88DE   8   8   STZ $3C           ; Clear the remaining sequence byte.
00:88E0   8   8   RTS
```

### 00:88E9

Arm the checkpoint 5 script for the next dispatch.

```asm
; Source    M   X   Instruction       Interpretation
00:88E9   8   8   LDA #$02
00:88EB   8   8   STA $39           ; Select the second word of $88E1.
00:88ED   8   8   LDA #$3C
00:88EF   8   8   STA $D6           ; Seed a separate byte timer with 60.
00:88F1   8   8   STZ $09D1         ; Clear the shared $09D1 byte.
00:88F4   8   8   STZ $C4           ; First clear of $C4.
00:88F6   8   8   STZ $C4           ; The second clear writes the same byte.
00:88F8   8   8   LDX #$00
00:88FA   8   8   JSR $87D7         ; Run setup with X zero.
00:88FD   8   8   LDX #$01
00:88FF   8   8   JSR $87D7         ; Repeat setup with X one.
00:8902   8   8   JSR $85C5         ; Continue the shared reset sequence.
00:8905   8   8   JSR $8841         ; Run the next preparation helper.
00:8908   8   8   JSR $8824         ; Finish the local preparation calls.
00:890B   8   8   JMP $86F5         ; Tail-call the shared setup return.
```

### 00:890E

Enter the nested script.

```asm
; Source    M   X   Instruction       Interpretation
00:890E   8   8   JSL $009115       ; Use a long call even though the selected script resides in the same program bank.
00:8912   8   8   RTS
```

### 00:9115

Dispatch by the even byte in $3A.

```asm
; Source    M   X   Instruction       Interpretation
00:9115   8   8   LDX $3A           ; Fetch the current byte offset without doubling.
00:9117   8   8   JSR ($911B,X)     ; Index the table at $911B. Offsets 0, 2, 4 and 6 lead from checkpoint 5 to checkpoint 6.
00:911A   8   8   RTL
```

### 00:9133

Select and load stage 00 checkpoint 5.

```asm
; Source    M   X   Instruction       Interpretation
00:9133   8   8   LDA #$02
00:9135   8   8   LDX #$00
00:9137   8   8   JSL $7E26A6       ; Run the existing work-RAM setup service at $7E:26A6. Its internals are external to this selector.
00:913B   8   8   LDA #$01
00:913D   8   8   STA $7F4C         ; Write 1 at $7F4C.
00:9140   8   8   LDA #$02
00:9142   8   8   STA $3A           ; Select the timing subtable for the following dispatch.
00:9144   8   8   STZ $3B           ; Reset that table to its first entry.
00:9146   8   8   JSR $A52B         ; Prepare the stage context before installing the requested pair.
00:9149   8   8   STZ $1FAE         ; Select stage zero.
00:914C   8   8   STZ $1FD1         ; Clear $1FD1.
00:914F   8   8   LDA #$05
00:9151   8   8   STA $1FB5         ; Write checkpoint 5, pointing to $06:AA0C.
00:9154   8   8   JSR $A54F         ; Load the selected record and shift camera Y one page above its initial position.
00:9157   8   8   LDA #$25
00:9159   8   8   JSR $84CA         ; Call an external service after loading.
00:915C   8   8   JSR $9571         ; Continue the post-load setup.
00:915F   8   8   JSR $95BD         ; Run the final setup helper before returning.
00:9162   8   8   RTS
```

### 00:9163

Dispatch the checkpoint 5 timing sequence.

```asm
; Source    M   X   Instruction       Interpretation
00:9163   8   8   LDX $3B
00:9165   8   8   JMP ($9168,X)     ; Index four program-bank words by offsets 0, 2, 4 and 6 in $3B.
```

### 00:9170

Start the first wait.

```asm
; Source    M   X   Instruction       Interpretation
00:9170   8   8   LDA #$30
00:9172   8   8   STA $D8           ; Seed a byte countdown with 48.
00:9174   8   8   REP #$10          ; Use a 16-bit Y argument for the next call.
00:9176   8  16   LDY #$011C
00:9179   8  16   JSL $01805B       ; Invoke a separate service with word indices.
00:917D   8  16   SEP #$10          ; Restore byte indices before selecting the next phase.
00:917F   8   8   LDA #$02
00:9181   8   8   STA $3B           ; Set $3B to 2.
00:9183   8   8   JMP $8669         ; Tail-call the shared transition helper.
```

### 00:9186

Expire the first wait and prepare a second counter.

```asm
; Source    M   X   Instruction       Interpretation
00:9186   8   8   DEC $D8
00:9188   8   8   BNE $00:919C      ; Return while the decremented count is nonzero.
00:918A   8   8   LDA #$04
00:918C   8   8   STA $D8           ; Replace $D8 with 4.
00:918E   8   8   LDA #$80
00:9190   8   8   STA $D9           ; Seed $D9 with 128 before entering the status wait.
00:9192   8   8   LDA #$3E
00:9194   8   8   JSL $00E97B       ; Call the external request service.
00:9198   8   8   LDA #$04
00:919A   8   8   STA $3B           ; Select offset 4 in the subtable.
00:919C   8   8   RTS
```

### 00:919D

Wait for the external status to clear.

```asm
; Source    M   X   Instruction       Interpretation
00:919D   8   8   JSR $9619         ; Step the local service.
00:91A0   8   8   JSL $08D53F       ; Run the second update service.
00:91A4   8   8   LDA $0060
00:91A7   8   8   BNE $00:91AD      ; Nonzero $0060 leaves the substep unchanged.
00:91A9   8   8   INC $3B
00:91AB   8   8   INC $3B           ; The paired increments advance $3B from 4 to 6.
00:91AD   8   8   RTS
```

### 00:91AE

Finish the checkpoint 5 timing sequence.

```asm
; Source    M   X   Instruction       Interpretation
00:91AE   8   8   JSR $9619         ; Continue the two per-dispatch services.
00:91B1   8   8   JSL $08D53F       ; Run the second update before reading the counter.
00:91B5   8   8   LDA $D9
00:91B7   8   8   CMP #$20
00:91B9   8   8   BNE $00:91BE      ; Only a pre-decrement value of 32 invokes the transition helper.
00:91BB   8   8   JSR $867B         ; Call the transition helper.
00:91BE   8   8   DEC $D9           ; Decrement the 128-count wait after the comparison.
00:91C0   8   8   BNE $00:91D1      ; Return until it expires.
00:91C2   8   8   LDA #$60
00:91C4   8   8   STA $D9           ; Seed the next wait with 96.
00:91C6   8   8   LDA #$80
00:91C8   8   8   STA $1F36         ; Set the high bit by replacing the transition byte with $80.
00:91CB   8   8   LDA #$04
00:91CD   8   8   STA $3A           ; Select main step 4.
00:91CF   8   8   STZ $3B           ; Clear the nested substep.
00:91D1   8   8   RTS
```

### 00:91D2

Advance the main step on expiry.

```asm
; Source    M   X   Instruction       Interpretation
00:91D2   8   8   DEC $D9
00:91D4   8   8   BNE $00:91DA      ; While $D9 remains nonzero the sequence stays at offset 4.
00:91D6   8   8   INC $3A
00:91D8   8   8   INC $3A           ; The second increment makes the byte offset 6. The table also uses this countdown helper at later offsets.
00:91DA   8   8   RTS
```

### 00:91DB

Select and load stage 00 checkpoint 6.

```asm
; Source    M   X   Instruction       Interpretation
00:91DB   8   8   INC $3A
00:91DD   8   8   INC $3A           ; Advance main offset 6 to 8 for the following dispatch.
00:91DF   8   8   STZ $3B           ; Reset the nested step.
00:91E1   8   8   JSR $A52B         ; Prepare the load before setting the selectors.
00:91E4   8   8   STZ $1FAE         ; Force stage zero again.
00:91E7   8   8   STZ $1FD1         ; Clear $1FD1.
00:91EA   8   8   LDA #$06
00:91EC   8   8   STA $1FB5         ; Write checkpoint 6, pointing to $06:AA2C.
00:91EF   8   8   JMP $A54F         ; Tail-call the shared loader with the camera shift.
```

### 00:997F

Initialize the separate $D0 dispatch loop.

```asm
; Source    M   X   Instruction       Interpretation
00:997F   8   8   STZ $D0           ; Clear the outer selector.
00:9981   8   8   STZ $D1           ; Reset the next selector.
00:9983   8   8   STZ $D2           ; Clear the local phase.
00:9985   8   8   STZ $D3           ; Clear the substep.
00:9987   8   8   LDX $D0
00:9989   8   8   JSR ($9991,X)     ; Offset 2 selects the main $D1 dispatcher via the second table word.
00:998C   8   8   JSR $8162         ; Run the shared frame service between dispatches.
00:998F   8   8   BRA $00:9987      ; Repeat without modifying the selector here.
```

### 00:99DB

Activate the $D1 dispatcher after initialization.

```asm
; Source    M   X   Instruction       Interpretation
00:99DB   8   8   LDA #$02
00:99DD   8   8   STA $D0           ; Set the outer offset to 2.
00:99DF   8   8   STZ $D1           ; Reset the inner selector.
00:99E1   8   8   STZ $D2           ; Clear the phase offset.
```

### 00:99F9

Select stage preparation, stage processing or the progression-5 branch.

```asm
; Source    M   X   Instruction       Interpretation
00:99F9   8   8   LDX $D1
00:99FB   8   8   JMP ($99FE,X)     ; Dispatch a raw byte offset. Entries +2, +4 and +6 provide the three routes traced here.
```

### 00:9AD6

Dispatch stage-processing phases.

```asm
; Source    M   X   Instruction       Interpretation
00:9AD6   8   8   LDX $D2
00:9AD8   8   8   JMP ($9ADB,X)     ; The table at $9ADB uses stride two. Offsets $06 and $08 lead to two different causes of checkpoint 3 selection.
```

### 00:9CDE

Schedule a temporary redirect to checkpoint 3 from a nonzero stage.

```asm
; Source    M   X   Instruction       Interpretation
00:9CDE   8   8   DEC $D6
00:9CE0   8   8   BEQ $00:9CF3      ; Timer expiry proceeds directly to the status check preparation.
00:9CE2   8   8   INC $09CC         ; Increment the global frame counter while the timer is running.
00:9CE5   8   8   JSR $D957         ; Run the first stage service.
00:9CE8   8   8   JSR $DE3A         ; Run the intermediate update.
00:9CEB   8   8   JSR $DD59         ; Run the next stage service.
00:9CEE   8   8   LDA $1F1C
00:9CF1   8   8   BEQ $00:9D5E      ; With time remaining, zero $1F1C returns without redirecting.
00:9CF3   8   8   LDY #$04
00:9CF5   8   8   JSR $8561         ; Prepare the transition.
00:9CF8   8   8   LDA #$F1
00:9CFA   8   8   JSR $8579         ; Run the secondary transition helper.
00:9CFD   8   8   LDA #$04
00:9CFF   8   8   JSR $81C0         ; Complete setup before reading the stage status again.
00:9D02   8   8   LDA $1F1C
00:9D05   8   8   BPL $00:9D1C      ; A clear high bit of $1F1C selects a different path.
00:9D07   8   8   JSR $8641         ; Run the common reset service before the stage check.
00:9D0A   8   8   LDA $1FAE
00:9D0D   8   8   BEQ $00:9D56      ; Stage zero bypasses the temporary redirect.
00:9D0F   8   8   LDA #$40
00:9D11   8   8   TSB $1FB2         ; Set bit 6 in $1FB2.
00:9D14   8   8   LDA #$10
00:9D16   8   8   STA $D2           ; Select offset $10 of the current $D2 table.
00:9D18   8   8   STZ $D3           ; Reset the temporary sequence to its first substep.
00:9D1A   8   8   BRA $00:9D40      ; Join shared end-of-dispatch preparation.
```

### 00:A0A5

Dispatch the temporary stage switch.

```asm
; Source    M   X   Instruction       Interpretation
00:A0A5   8   8   LDX $D3
00:A0A7   8   8   JMP ($A0AA,X)     ; Five words select save, wait, camera, readiness and restore phases.
```

### 00:A0B4

Save the original stage and checkpoint.

```asm
; Source    M   X   Instruction       Interpretation
00:A0B4   8   8   LDA #$02
00:A0B6   8   8   STA $D3           ; Schedule the wait at offset two.
00:A0B8   8   8   LDA $1FAE
00:A0BB   8   8   STA $00E0         ; Preserve the stage in absolute scratch $00E0.
00:A0BE   8   8   LDA $1FB5
00:A0C1   8   8   STA $00E1         ; Preserve the checkpoint at $00E1.
00:A0C4   8   8   LDY #$02
00:A0C6   8   8   JSR $8561         ; Prepare the delayed switch.
00:A0C9   8   8   LDA #$3C
00:A0CB   8   8   STA $D6           ; Set a 60-dispatch byte countdown.
00:A0CD   8   8   RTS
```

### 00:A0CE

Load checkpoint 3 when the wait expires.

```asm
; Source    M   X   Instruction       Interpretation
00:A0CE   8   8   DEC $D6
00:A0D0   8   8   BNE $00:A0E5      ; Return until the count reaches zero.
00:A0D2   8   8   LDA #$04
00:A0D4   8   8   STA $D3           ; Select the camera phase.
00:A0D6   8   8   LDA #$3C
00:A0D8   8   8   STA $D6           ; This byte is later replaced by a word camera target in $00:A565.
00:A0DA   8   8   STZ $09D1         ; Clear $09D1.
00:A0DD   8   8   LDA #$2C
00:A0DF   8   8   JSR $84CA         ; Call an external service before stage setup.
00:A0E2   8   8   JSR $A578         ; Select stage 00 checkpoint 3. The saved pair remains available to the restore phase.
00:A0E5   8   8   RTS
```

### 00:A12A

Advance once the low nibble reaches all ones.

```asm
; Source    M   X   Instruction       Interpretation
00:A12A   8   8   LDA $B4
00:A12C   8   8   AND #$0F
00:A12E   8   8   CMP #$0F
00:A130   8   8   BNE $00:A136      ; A value other than 15 leaves the current offset unchanged.
00:A132   8   8   INC $D3
00:A134   8   8   INC $D3           ; The paired increments select the final substep at offset 8.
00:A136   8   8   LDA #$01
00:A138   8   8   STA $1F45         ; Set $1F45 to 1.
00:A13B   8   8   STA $1F4F         ; Set $1F4F likewise.
00:A13E   8   8   JSR $D957         ; Step stage processing.
00:A141   8   8   JMP $DD59         ; Tail-call the common update.
```

### 00:A144

Wait for a negative transition byte.

```asm
; Source    M   X   Instruction       Interpretation
00:A144   8   8   INC $09CC         ; Increment the frame byte.
00:A147   8   8   JSR $E49E         ; Update the stage.
00:A14A   8   8   LDA #$01
00:A14C   8   8   STA $1F45         ; Set $1F45.
00:A14F   8   8   STA $1F4F         ; Set $1F4F.
00:A152   8   8   JSR $D957         ; Run the first stage service.
00:A155   8   8   JSR $DD59         ; Run the second service before checking the transition.
00:A158   8   8   LDA $1F36
00:A15B   8   8   BMI $00:A15E      ; A set bit 7 in $1F36 permits restoring the saved pair.
00:A15D   8   8   RTS
```

### 00:A15E

Restore both saved selectors before re-entering stage setup.

```asm
; Source    M   X   Instruction       Interpretation
00:A15E   8   8   LDY #$02
00:A160   8   8   JSR $8561         ; Begin the return transition.
00:A163   8   8   JSR $8641         ; Call the reset service.
00:A166   8   8   STZ $09D1         ; Clear $09D1.
00:A169   8   8   LDA $00E0
00:A16C   8   8   STA $1FAE         ; Restore the original stage.
00:A16F   8   8   LDA $00E1
00:A172   8   8   STA $1FB5         ; Restore the original checkpoint.
00:A175   8   8   JMP $9A85         ; Enter $9A85 directly, bypassing the checkpoint reset at $9A75.
```

### 00:9D5F

Select the separate progression branch.

```asm
; Source    M   X   Instruction       Interpretation
00:9D5F   8   8   REP #$20
00:9D61  16   8   DEC $D6           ; Count down a word at $D6 on this path.
00:9D63  16   8   SEP #$20
00:9D65   8   8   BEQ $00:9D72      ; Zero after decrement advances regardless of $1F36.
00:9D67   8   8   JSR $D957         ; Run the stage services when the timer remains nonzero.
00:9D6A   8   8   JSR $DD59         ; Complete the second service before checking $1F36.
00:9D6D   8   8   LDA $1F36
00:9D70   8   8   BPL $00:9D78      ; A clear high bit holds the current phase.
00:9D72   8   8   LDA #$0A
00:9D74   8   8   STA $D2           ; Select offset $0A of $9ADB.
00:9D76   8   8   STZ $D3           ; Start that table at substep zero.
00:9D78   8   8   RTS
```

### 00:9D79

Dispatch progression substeps.

```asm
; Source    M   X   Instruction       Interpretation
00:9D79   8   8   LDX $D3
00:9D7B   8   8   JMP ($9D7E,X)     ; Offsets zero and two set up and test a delay. Offset $18 resumes after the checkpoint 3 load.
```

### 00:9DA2

Initialize the progression delay.

```asm
; Source    M   X   Instruction       Interpretation
00:9DA2   8   8   STZ $1FB6         ; Reset $1FB6.
00:9DA5   8   8   LDA #$02
00:9DA7   8   8   STA $D3           ; Schedule substep 2.
00:9DA9   8   8   LDY #$02
00:9DAB   8   8   JSR $8561         ; Prepare the transition.
00:9DAE   8   8   LDA #$3C
00:9DB0   8   8   STA $D6           ; Use the low byte of $D6 for a new 60-dispatch delay.
00:9DB2   8   8   RTS
```

### 00:9DB3

Check progression 5 before testing campaign ownership.

```asm
; Source    M   X   Instruction       Interpretation
00:9DB3   8   8   DEC $D6
00:9DB5   8   8   BNE $00:9DB2      ; Return through $9DB2 while the countdown is nonzero.
00:9DB7   8   8   LDA #$04
00:9DB9   8   8   STA $D3           ; Select substep 4 provisionally.
00:9DBB   8   8   LDA #$3C
00:9DBD   8   8   STA $D6           ; Refresh the low timer byte.
00:9DBF   8   8   JSR $8641         ; Call the reset helper.
00:9DC2   8   8   STZ $09D1         ; Clear the temporary status byte.
00:9DC5   8   8   JSR $A52B         ; Run initial preparation.
00:9DC8   8   8   LDA $1FD5
00:9DCB   8   8   BNE $00:9DD5      ; Nonzero $1FD5 skips the optional helper.
00:9DCD   8   8   LDA $1FAE
00:9DD0   8   8   BEQ $00:9DD5      ; Stage zero skips it as well.
00:9DD2   8   8   JSR $A5C5         ; Run the optional setup before testing progression.
00:9DD5   8   8   JSR $A52B         ; Prepare the next stage context.
00:9DD8   8   8   LDA $1FAF
00:9DDB   8   8   CMP #$05
00:9DDD   8   8   BNE $00:9DE2      ; Values other than 5 fall through to the eight-clear test.
00:9DDF   8   8   JMP $9E36         ; Progression 5 goes to the sequence that selects checkpoint 4.
```

### 00:9DE2

Test the two-clear branch first.

```asm
; Source    M   X   Instruction       Interpretation
00:9DE2   8   8   JSR $A49D         ; Build the clear mask and count.
00:9DE5   8   8   TAY
00:9DE6   8   8   LDA $01
00:9DE8   8   8   CMP #$02
00:9DEA   8   8   BNE $00:9DF3      ; Counts other than two proceed to the second ownership check.
00:9DEC   8   8   BIT $1FB0
00:9DEF   8   8   BVS $00:9DF3      ; For exactly two clears, set bit 6 of $1FB0 also continues to the second check.
00:9DF1   8   8   BRA $00:9E0A      ; Two clears with that bit absent take a different setup at $9E0A.
```

### 00:9DF3

Require all eight clears, progression zero and a clear high bit.

```asm
; Source    M   X   Instruction       Interpretation
00:9DF3   8   8   JSR $A49D         ; Recompute the mask and return flags from a comparison with $FF.
00:9DF6   8   8   BNE $00:9E02      ; Reject if any of the eight ownership bits is absent.
00:9DF8   8   8   LDA $1FAF
00:9DFB   8   8   BNE $00:9E02      ; Require $1FAF equal to zero.
00:9DFD   8   8   LDA $1FB0
00:9E00   8   8   BPL $00:9E24      ; Bit 7 clear selects checkpoint 3.
00:9E02   8   8   JSR $EEEE         ; The rejected branch runs a different service.
00:9E05   8   8   STZ $D1           ; Reset $D1 on the rejected branch.
00:9E07   8   8   STZ $D2           ; Clear the current phase.
00:9E09   8   8   RTS
```

### 00:A49D

Build the eight-bit mask and count from spaced ownership bytes.

```asm
; Source    M   X   Instruction       Interpretation
00:A49D   8   8   STZ $00           ; Zero the mask.
00:A49F   8   8   STZ $01           ; Zero the population count.
00:A4A1   8   8   LDX #$0E          ; Begin with offset 14. The first inspected byte is $1FCA.
00:A4A3   8   8   ASL $00           ; Shift earlier results left by one bit.
00:A4A5   8   8   BIT $1FBC,X       ; BIT copies the ownership byte’s bit 6 to V.
00:A4A8   8   8   BVC $00:A4B0      ; A clear ownership bit contributes zero.
00:A4AA   8   8   LDA #$01
00:A4AC   8   8   TSB $00           ; Set bit 0 of the mask for an owned entry.
00:A4AE   8   8   INC $01           ; Count that entry.
00:A4B0   8   8   DEX
00:A4B1   8   8   DEX
00:A4B2   8   8   BPL $00:A4A3      ; Step down by two, ending after offset zero at $1FBC.
00:A4B4   8   8   LDA $00
00:A4B6   8   8   CMP #$FF          ; Return Z set only for mask $FF. The separate count is still in $01.
00:A4B8   8   8   RTS
```

### 00:9E24

Load checkpoint 3 on the all-clear branch.

```asm
; Source    M   X   Instruction       Interpretation
00:9E24   8   8   LDA #$21
00:9E26   8   8   JSR $84CA         ; Invoke the preceding external service.
00:9E29   8   8   JSR $A578         ; Call the stage-zero checkpoint 3 setup after the service at $9E26.
00:9E2C   8   8   LDA #$E0
00:9E2E   8   8   TSB $1FB0         ; Set bits 5 through 7 in $1FB0, including the high bit tested by the gate.
00:9E31   8   8   LDA #$18
00:9E33   8   8   STA $D3           ; Resume at $D3 offset $18, which uses the camera transition handler.
00:9E35   8   8   RTS
```

### 00:A578

Install stage 00 checkpoint 3 for either caller.

```asm
; Source    M   X   Instruction       Interpretation
00:A578   8   8   STZ $1FAE         ; Override the stage with zero.
00:A57B   8   8   LDA #$03
00:A57D   8   8   STA $1FB5         ; Select record 3 at $06:A9CC.
00:A580   8   8   JSR $A52B         ; Prepare the stage context.
00:A583   8   8   LDY #$0A
00:A585   8   8   JSR $B47A         ; Issue the secondary setup request.
00:A588   8   8   JSR $8162         ; Run the frame service.
00:A58B   8   8   JMP $A54F         ; Use the common camera-shifting loader.
```

### 00:9E36

Schedule the progression-5 sequence.

```asm
; Source    M   X   Instruction       Interpretation
00:9E36   8   8   LDA #$06
00:9E38   8   8   STA $D1           ; Choose main offset 6, which routes through $00:A178.
00:9E3A   8   8   STZ $D2           ; Initialize the first branch.
00:9E3C   8   8   STZ $D3           ; Select the first substep.
00:9E3E   8   8   STZ $D4           ; Clear the inner offset.
00:9E40   8   8   STZ $D5           ; Clear the remaining sequence byte.
00:9E42   8   8   LDA #$01
00:9E44   8   8   STA $1FB3         ; Set $1FB3 to one. This byte also affects stage preparation at $9A78.
00:9E47   8   8   RTS
```

### 00:A178

Enter the checkpoint 4 sequence.

```asm
; Source    M   X   Instruction       Interpretation
00:A178   8   8   JMP $AB85         ; Jump within bank zero to the two-way dispatch.
```

### 00:AB85

Dispatch the two checkpoint 4 branches.

```asm
; Source    M   X   Instruction       Interpretation
00:AB85   8   8   SEP #$30          ; Force byte A and byte indices.
00:AB87   8   8   LDX $D2
00:AB89   8   8   JMP ($AB8C,X)     ; Use the raw $D2 offset in the two-word table at $AB8C.
```

### 00:AB90

Choose a first-branch phase.

```asm
; Source    M   X   Instruction       Interpretation
00:AB90   8   8   LDX $D3
00:AB92   8   8   JMP ($AB95,X)     ; Offset zero installs the selectors. Offsets 2 and 4 manage the intervening waits.
```

### 00:AB9B

Install checkpoint 4 before the intermediate sequence.

```asm
; Source    M   X   Instruction       Interpretation
00:AB9B   8   8   JSR $A52B         ; Prepare before installing the pair.
00:AB9E   8   8   STZ $1FAE         ; Select stage zero.
00:ABA1   8   8   LDA #$04
00:ABA3   8   8   STA $1FB5         ; Select checkpoint 4. The explicit call through $B11D occurs in the later branch.
00:ABA6   8   8   LDY #$BE
00:ABA8   8   8   JSR $B47A         ; Issue the first setup request.
00:ABAB   8   8   JSR $8162         ; Run the frame service.
00:ABAE   8   8   LDY #$BA
00:ABB0   8   8   JSR $B47A         ; Issue the second setup request.
00:ABB3   8   8   JSR $8162         ; Run the frame service.
00:ABB6   8   8   LDY #$BC
00:ABB8   8   8   JSR $B47A         ; Issue the third setup request.
00:ABBB   8   8   JSR $8162         ; Run the frame service.
00:ABBE   8   8   LDA #$04
00:ABC0   8   8   STA $1F23         ; Set $1F23 to 4.
00:ABC3   8   8   STA $1F22         ; Also set $1F22 to 4.
00:ABC6   8   8   STZ $1FAF         ; Clear the progression byte after using value 5 to enter the sequence.
00:ABC9   8   8   LDY #$AC
00:ABCB   8   8   JSL $01805B       ; Invoke the external setup service.
00:ABCF   8   8   LDY #$0E
00:ABD1   8   8   JSL $01805B       ; Invoke it again with the next argument.
00:ABD5   8   8   INC $D3
00:ABD7   8   8   INC $D3           ; The paired increments select substep 2.
00:ABD9   8   8   STZ $D4           ; Reset the nested offset.
```

### 00:AC55

Run the intermediate state table.

```asm
; Source    M   X   Instruction       Interpretation
00:AC55   8   8   LDX $D4
00:AC57   8   8   JSR ($AC60,X)     ; Use the even $D4 byte to select one of eight words. Only the final entry is followed here.
00:AC5A   8   8   JSR $D957         ; Run the shared update.
00:AC5D   8   8   JMP $DD59         ; Tail-call the second update.
```

### 00:AD73

Finish the last intermediate substep.

```asm
; Source    M   X   Instruction       Interpretation
00:AD73   8   8   LDA $0060
00:AD76   8   8   BNE $00:AD8C      ; Wait while the status at $0060 is nonzero.
00:AD78   8   8   INC $D3
00:AD7A   8   8   INC $D3           ; Advance $D3 from 2 to 4.
00:AD7C   8   8   STZ $D4           ; Reset the nested offset before switching branch.
00:AD7E   8   8   LDA #$04
00:AD80   8   8   TRB $00C1         ; Clear bit 2 of $00C1.
00:AD83   8   8   LDA #$B4
00:AD85   8   8   STA $DE           ; Seed the next delay with 180 dispatches.
00:AD87   8   8   LDY #$02
00:AD89   8   8   JSR $8561         ; Call the transition helper.
00:AD8C   8   8   RTS
```

### 00:AD8D

Wait for the branch change.

```asm
; Source    M   X   Instruction       Interpretation
00:AD8D   8   8   DEC $DE
00:AD8F   8   8   BEQ $00:AD97      ; On zero, switch to the second $D2 table entry.
00:AD91   8   8   JSR $D957         ; Otherwise update while the wait runs.
00:AD94   8   8   JMP $DD59         ; Tail-call the companion update.
```

### 00:AD97

Select the second branch.

```asm
; Source    M   X   Instruction       Interpretation
00:AD97   8   8   INC $D2
00:AD99   8   8   INC $D2           ; Advance $D2 by two.
00:AD9B   8   8   STZ $D3           ; Reset $D3 to select the first word of $ADAC.
00:AD9D   8   8   JSR $8641         ; Run the transition helper.
00:ADA0   8   8   STZ $08D1         ; Clear the first work byte.
00:ADA3   8   8   STZ $08D8         ; Clear the second work byte.
00:ADA6   8   8   RTS
```

### 00:ADA7

Dispatch the second branch.

```asm
; Source    M   X   Instruction       Interpretation
00:ADA7   8   8   LDX $D3
00:ADA9   8   8   JMP ($ADAC,X)     ; At offset zero select the guard for the explicit stage load.
```

### 00:ADB2

Check for the first update of this branch.

```asm
; Source    M   X   Instruction       Interpretation
00:ADB2   8   8   LDX $D4
00:ADB4   8   8   BEQ $00:ADB9      ; Only zero $D4 enters the one-time checkpoint setup.
00:ADB6   8   8   JMP $AE4D         ; Later updates jump past the load.
```

### 00:ADB9

Install and load stage 00 checkpoint 4.

```asm
; Source    M   X   Instruction       Interpretation
00:ADB9   8   8   JSR $A52B         ; Prepare the context a second time.
00:ADBC   8   8   STZ $1FAE         ; Reassert stage zero.
00:ADBF   8   8   LDA #$04
00:ADC1   8   8   STA $1FB5         ; Reassert checkpoint 4, selecting $06:A9EC.
00:ADC4   8   8   LDY #$04
00:ADC6   8   8   JSR $B47A         ; Issue a stage request.
00:ADC9   8   8   JSR $8162         ; Call the frame service.
00:ADCC   8   8   JSR $B11D         ; Run $B11D, which calls the record loader without the subtraction at $A568.
00:ADCF   8   8   STZ $1FAF         ; Reset the progression byte.
00:ADD2   8   8   LDY #$0E
00:ADD4   8   8   JSL $01805B       ; Invoke the external service.
00:ADD8   8   8   INC $D4           ; Increment the one-time guard.
00:ADDA   8   8   LDA #$02
00:ADDC   8   8   STA $1FB3         ; Set $1FB3 to 2.
00:ADDF   8   8   JSR $8162         ; Run the next frame service.
```

### 00:B11D

Load the checkpoint 4 stage context.

```asm
; Source    M   X   Instruction       Interpretation
00:B11D   8   8   JSR $DD5E         ; Rebuild the event context.
00:B120   8   8   JSR $A1C9         ; Call the full resource and camera loader.
00:B123   8   8   LDA #$04
00:B125   8   8   STA $1F23         ; Store 4 at $1F23.
00:B128   8   8   STA $1F22         ; Store the same value at $1F22.
00:B12B   8   8   JMP $8162         ; Return by way of the frame service without applying the $A54F camera shift.
```

### 00:9A40

Check the independent stage preparation route.

```asm
; Source    M   X   Instruction       Interpretation
00:9A40   8   8   LDX $D2
00:9A42   8   8   JMP ($9A45,X)     ; Use the raw phase offset at $D2 for a three-word table.
```

### 00:9A4B

Select the ordinary checkpoint reset phase for stage zero.

```asm
; Source    M   X   Instruction       Interpretation
00:9A4B   8   8   STZ $1FD5         ; Clear the stage-specific marker.
00:9A4E   8   8   LDX $1FAE
00:9A51   8   8   BNE $00:9A5D      ; Other stages follow a separate preparation path.
00:9A53   8   8   LDA #$01
00:9A55   8   8   STA $1FD5         ; Mark the stage-zero case.
00:9A58   8   8   LDA #$04
00:9A5A   8   8   STA $D2           ; Offset 4 selects the checkpoint reset at $9A75.
00:9A5C   8   8   RTS
```

### 00:9A75

Select 0 or 4 from $1FB3 without changing the current stage.

```asm
; Source    M   X   Instruction       Interpretation
00:9A75   8   8   STZ $1FB5         ; Default the checkpoint to zero.
00:9A78   8   8   LDA $1FB3
00:9A7B   8   8   BEQ $00:9A82      ; If $1FB3 is zero leave this default unchanged.
00:9A7D   8   8   LDA #$04
00:9A7F   8   8   STA $1FB5         ; Otherwise install 4. This is record 00/4 only when $1FAE is still zero.
00:9A82   8   8   JSR $A3BC         ; Call the shared preparation helper.
```

### 80:DA3B

Follow an independently verified writer of progression 5 through the dedicated $0CC8 slot.

```asm
; Source    M   X   Instruction       Interpretation
80:DA3B   8   8   LDA $0CC8
80:DA3E   8   8   BEQ $80:DA4D      ; An inactive slot returns.
80:DA40   8   8   PEA $0CC8
80:DA43   8   8   PLD               ; Use $0CC8 as the actor direct page.
80:DA44   8   8   LDA $0A
80:DA46   8   8   ASL A             ; Double the slot ID into a byte offset.
80:DA47   8   8   TAX
80:DA48   8   8   JSR ($DA71,X)     ; ID 1 selects the second program-bank dispatch word.
80:DA4B   8   8   SEP #$30          ; Restore byte registers.
80:DA4D   8   8   RTS
```

### 80:DA7A

Dedicated actor ID 1 wrapper.

```asm
; Source    M   X   Instruction       Interpretation
80:DA7A   8   8   JSL $03A822       ; Call the bank-$03 controller with the same slot selected.
80:DA7E   8   8   RTS
```

### 03:A822

Select the relevant actor state.

```asm
; Source    M   X   Instruction       Interpretation
03:A822   8   8   LDX $01
03:A824   8   8   JMP ($A827,X)     ; Offset $12 selects the tenth word in the phase table.
```

### 03:B53D

Select the last action of this actor phase.

```asm
; Source    M   X   Instruction       Interpretation
03:B53D   8   8   LDX $02
03:B53F   8   8   JMP ($B542,X)     ; Offset $2C in the action table reaches $03:B863.
```

### 03:B863

Index the final four substeps.

```asm
; Source    M   X   Instruction       Interpretation
03:B863   8   8   JSL $02D636       ; Call the visibility helper.
03:B867   8   8   STZ $1F36         ; Clear the transition byte before the substep.
03:B86A   8   8   LDX $03
03:B86C   8   8   JMP ($B86F,X)     ; Offset 4 prepares a timer. Offset 6 can set the progression byte to 5.
```

### 03:B957

Seed the final actor delay on a zero X result.

```asm
; Source    M   X   Instruction       Interpretation
03:B957   8   8   SEP #$30          ; Set both widths to byte before testing the returned X low byte.
03:B959   8   8   TXA
03:B95A   8   8   BNE $03:B964      ; A nonzero result does not advance.
03:B95C   8   8   INC $03
03:B95E   8   8   INC $03           ; Move from substep 4 to 6.
03:B960   8   8   LDA #$F0
03:B962   8   8   STA $3C           ; Initialize a 240-dispatch byte countdown.
03:B964   8   8   RTL
```

### 03:B965

Request progression 5 on countdown expiry.

```asm
; Source    M   X   Instruction       Interpretation
03:B965   8   8   LDA #$80
03:B967   8   8   TSB $1F5F         ; Set bit 7 in $1F5F.
03:B96A   8   8   DEC $3C
03:B96C   8   8   BNE $03:B978      ; Nonzero remaining count skips both global stores.
03:B96E   8   8   LDA #$01
03:B970   8   8   STA $1F36         ; Replace the transition byte with 1.
03:B973   8   8   LDA #$05
03:B975   8   8   STA $1FAF         ; Store progression 5. This produces the value tested at $00:9DDB.
03:B978   8   8   JML $04B4BC       ; Continue through the shared actor service.
```

### 80:DD1C

Check another progression writer in the ordinary actor dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
80:DD1C   8   8   LDA #$80
80:DD1E   8   8   TRB $0E           ; Clear the prior visibility high bit.
80:DD20   8   8   LDA $0A           ; Read the current actor ID.
80:DD22   8   8   ASL A             ; Double the ID for the word table.
80:DD23   8   8   TAX
80:DD24   8   8   JMP ($FA2F,X)     ; Entry $04 indexes the word at $80:FA37.
```

### 80:FB1B

Ordinary actor ID 4 wrapper.

```asm
; Source    M   X   Instruction       Interpretation
80:FB1B   8   8   JSL $07979F       ; Call $07:979F. The existence of this entry does not prove placement.
80:FB1F   8   8   RTS
```

### 07:979F

Test the previous transition flag.

```asm
; Source    M   X   Instruction       Interpretation
07:979F   8   8   LDA $1FD3
07:97A2   8   8   BNE $07:97AB      ; Only a previously nonzero $1FD3 reaches the stage test.
07:97A4   8   8   LDA #$01
07:97A6   8   8   STA $1FD3         ; Otherwise set it to 1.
07:97A9   8   8   BRA $07:97C3      ; Skip the progression write and enter the common exit.
```

### 07:97AB

Select the stage $0D outcome.

```asm
; Source    M   X   Instruction       Interpretation
07:97AB   8   8   LDA $1FAE
07:97AE   8   8   CMP #$0D
07:97B0   8   8   BNE $07:97B9      ; Other stages use a different ownership write.
07:97B2   8   8   LDA #$05
07:97B4   8   8   STA $1FAF         ; On stage $0D with $1FD3 already nonzero, write progression 5.
07:97B7   8   8   BRA $07:97C3      ; Join the transition increment.
```

### 07:97C3

Leave the ordinary actor branch.

```asm
; Source    M   X   Instruction       Interpretation
07:97C3   8   8   INC $1F36         ; Increment the shared transition byte.
07:97C6   8   8   JML $02D928       ; Release the current actor.
```

### 03:B93C

Check when the final actor countdown is armed.

```asm
; Source    M   X   Instruction       Interpretation
03:B93C   8   8   REP #$20
03:B93E  16   8   LDA $41
03:B940  16   8   SEC
03:B941  16   8   SBC #$0004
03:B944  16   8   STA $41           ; Subtract four from the word at +$41.
03:B946  16   8   LDA $43
03:B948  16   8   CLC
03:B949  16   8   ADC #$0004
03:B94C  16   8   STA $43           ; Add four to the word at +$43.
03:B94E  16   8   PHD
03:B94F  16   8   PEA $0D05
03:B952  16   8   PLD               ; Temporarily select $0D05 as the direct page.
03:B953  16   8   JSR $B984         ; Run the bounds helper. The continuation tests its X result with byte widths.
```

### 03:B956

Restore the actor direct page.

```asm
; Source    M   X   Instruction       Interpretation
03:B956   8   8   PLD               ; Recover the direct page saved before the bounds check.
```

### 00:A54F

Load the selected scene and offset the primary camera.

```asm
; Source    M   X   Instruction       Interpretation
00:A54F   8   8   JSR $DD5E         ; Reset the event context before the load.
00:A552   8   8   JSR $A1C9         ; Enter the full stage loader with the current stage and checkpoint bytes.
00:A555   8   8   LDA #$04
00:A557   8   8   STA $1F23         ; Set $1F23 to 4.
00:A55A   8   8   STA $1F22         ; Set $1F22 to the same value.
00:A55D   8   8   JSR $8162         ; Run the frame service before saving the camera word.
00:A560   8   8   REP #$20
00:A562  16   8   LDA $1E60
00:A565  16   8   STA $D6           ; Store the current camera Y in the word $D6/$D7, replacing any previous timer.
00:A567  16   8   SEC
00:A568  16   8   SBC #$0100
00:A56B  16   8   STA $1E60         ; Install saved Y minus 256 pixels, modulo 65536.
00:A56E  16   8   SEC
00:A56F  16   8   SBC #$0020
00:A572  16   8   STA $1E7C         ; Install saved Y minus 288 in the paired camera word. For an unchanged checkpoint 6 Y of 256 the result is $FFE0.
00:A575  16   8   SEP #$20
00:A577   8   8   RTS
```

### 00:A1C9

Resolve the record before copying its resource selectors.

```asm
; Source    M   X   Instruction       Interpretation
00:A1C9   8   8   REP #$10          ; Widen indices before using the two-level directory.
00:A1CB   8  16   LDA #$A0
00:A1CD   8  16   STA $09FF         ; Install the default player health byte.
00:A1D0   8  16   REP #$10
00:A1D2   8  16   LDA #$09
00:A1D4   8  16   STA $00CF         ; Set the context byte at $00CF.
00:A1D7   8  16   LDA #$51
00:A1D9   8  16   STA $2107         ; Write the first hardware setup byte.
00:A1DC   8  16   LDA #$59
00:A1DE   8  16   STA $2108         ; Write the second hardware setup byte.
00:A1E1   8  16   STZ $09D1         ; Clear $09D1.
00:A1E4   8  16   JSR $E601         ; Resolve both selectors to a record displacement in X.
00:A1E7   8  16   LDA $A8E4,X
00:A1EA   8  16   STA $1F18         ; Copy the object selector.
00:A1ED   8  16   LDA $A8E5,X
00:A1F0   8  16   STA $1F19         ; Copy the tile selector.
00:A1F3   8  16   LDA $A8E6,X
00:A1F6   8  16   STA $1F1A         ; Copy the palette selector.
00:A1F9   8  16   LDA $A8E7,X
00:A1FC   8  16   STA $1F1B         ; Copy the record’s fourth byte.
```

### 00:E601

Read relative offsets from the physical checkpoint directory.

```asm
; Source    M   X   Instruction       Interpretation
00:E601   8  16   REP #$20          ; Switch to word A with word indices already selected.
00:E603  16  16   LDA $1FB5
00:E606  16  16   AND #$00FF        ; Mask away the adjacent byte and retain the checkpoint.
00:E609  16  16   ASL A
00:E60A  16  16   STA $0000         ; Save twice the checkpoint as a byte displacement.
00:E60D  16  16   LDA $1FAE
00:E610  16  16   AND #$00FF        ; Mask the stage to its low byte.
00:E613  16  16   ASL A
00:E614  16  16   TAX
00:E615  16  16   LDA $A8E4,X       ; Read the stage row displacement from DB=$06. Stage 00 returns $001E.
00:E618  16  16   CLC
00:E619  16  16   ADC $0000         ; Add the checkpoint displacement. No count or package-range check is present.
00:E61C  16  16   TAX
00:E61D  16  16   LDA $A8E4,X       ; Read another word relative to $06:A8E4. The result remains a displacement, not an absolute address.
00:E620  16  16   TAX               ; Return that displacement in X.
00:E621  16  16   SEP #$20          ; Restore byte A while retaining word X.
00:E623   8  16   RTS
```

### 00:A282

Include the extra setup request for checkpoint 3.

```asm
; Source    M   X   Instruction       Interpretation
00:A282   8   8   JSR $E552         ; Initialize camera state from the selected record.
00:A285   8   8   JSR $B819         ; Continue stage initialization.
00:A288   8   8   JSR $B822         ; Run the paired helper.
00:A28B   8   8   JSR $8162         ; Call the frame service before checking the stage.
00:A28E   8   8   LDA $1FAE
00:A291   8   8   BNE $00:A2AA      ; Nonzero stages skip both local requests.
00:A293   8   8   LDY #$04
00:A295   8   8   JSR $B47A         ; Stage zero requests setup offset $04.
00:A298   8   8   JSR $8162         ; Run the frame service.
00:A29B   8   8   LDA $1FB5
00:A29E   8   8   CMP #$03
00:A2A0   8   8   BNE $00:A2AA      ; Only checkpoint 3 continues to the additional request.
00:A2A2   8   8   LDY #$62
00:A2A4   8   8   JSR $B47A         ; Request setup offset $62. Its payload is outside this review.
00:A2A7   8   8   JSR $8162         ; Run the frame service again.
```

### 00:E552

Seed camera coordinates and the immediate top limits.

```asm
; Source    M   X   Instruction       Interpretation
00:E552   8   8   PHP
00:E553   8   8   SEP #$20
00:E555   8   8   REP #$10
00:E557   8  16   JSR $E601         ; Resolve the selectors again for the camera.
00:E55A   8  16   LDA $A903,X
00:E55D   8  16   STA $1E99         ; The secondary control byte is 2 on all four records.
00:E560   8  16   REP #$20
00:E562  16  16   LDA $A8EC,X
00:E565  16  16   STA $1E5D         ; Install integer camera X.
00:E568  16  16   STA $1E7A         ; Set its paired value.
00:E56B  16  16   STA $00B5         ; Set the X output mirror.
00:E56E  16  16   LDA $A8EE,X
00:E571  16  16   STA $1E60         ; Camera Y is 512, 1792, 1792 or 256 for checkpoints 3 through 6, respectively.
00:E574  16  16   STA $1E7C         ; Copy the same Y to its paired location.
00:E577  16  16   STA $00B7         ; Set the Y output mirror.
00:E57A  16  16   STA $1E6A         ; Seed the first top limit from camera Y.
00:E57D  16  16   STA $1E78         ; Seed the second top limit from the same word. Checkpoint 6 therefore starts at 256 before any deferred top read.
```

### 00:9E6C

Move toward the saved target on the progression checkpoint 3 route.

```asm
; Source    M   X   Instruction       Interpretation
00:9E6C   8   8   REP #$21          ; Select word A and clear carry for the 32-pixel step.
00:9E6E  16   8   LDA $1E60
00:9E71  16   8   ADC #$0020
00:9E74  16   8   STA $1E60         ; Write the proposed camera Y.
00:9E77  16   8   CMP $D6
00:9E79  16   8   BEQ $00:9E7D      ; Equality still takes the waiting exit.
00:9E7B  16   8   BPL $00:9E82      ; Only a nonzero difference with bit 15 clear reaches the clamp. With undisturbed inputs, the ninth step after the 256-pixel shift reaches this path.
00:9E7D  16   8   SEP #$20
00:9E7F   8   8   JMP $DE3A         ; Tail-call the stage service without advancing the substep.
```

### 00:9E82

Clamp and apply player coordinates on the progression route.

```asm
; Source    M   X   Instruction       Interpretation
00:9E82  16   8   LDA $D6           ; The taken branch arrives with word A. The waiting exit restores byte A separately.
00:9E84  16   8   STA $1E60         ; Restore the saved Y target.
00:9E87  16   8   STA $1E7C         ; Make the paired camera word agree.
00:9E8A  16   8   SEP #$20
00:9E8C   8   8   PHD
00:9E8D   8   8   PEA $09D8
00:9E90   8   8   PLD
00:9E91   8   8   JSL $00E5CC       ; Use direct page $09D8 to load the player fields for the currently selected checkpoint.
00:9E95   8   8   PLD
00:9E96   8   8   REP #$20
00:9E98  16   8   STZ $1E80
00:9E9B  16   8   LDA #$00E0
00:9E9E  16   8   STA $1E82
00:9EA1  16   8   STZ $1E84
00:9EA4  16   8   STA $1E86
00:9EA7  16   8   SEP #$20
00:9EA9   8   8   INC $D3
00:9EAB   8   8   INC $D3           ; Advance the substep by two in total.
00:9EAD   8   8   JMP $8669         ; Tail-call the common transition.
```

### 00:A0E6

Move toward the saved target on the temporary checkpoint 3 route.

```asm
; Source    M   X   Instruction       Interpretation
00:A0E6   8   8   REP #$21          ; Select word A and clear carry for the 32-pixel step.
00:A0E8  16   8   LDA $1E60
00:A0EB  16   8   ADC #$0020
00:A0EE  16   8   STA $1E60         ; Write the proposed camera Y.
00:A0F1  16   8   CMP $D6
00:A0F3  16   8   BEQ $00:A0F7      ; Equality still takes the waiting exit.
00:A0F5  16   8   BPL $00:A0FC      ; Only a nonzero difference with bit 15 clear reaches the clamp. With undisturbed inputs, the ninth step after the 256-pixel shift reaches this path.
00:A0F7  16   8   SEP #$20
00:A0F9   8   8   JMP $DE3A         ; Tail-call the stage service without advancing the substep.
```

### 00:A0FC

Clamp and apply player coordinates on the temporary route.

```asm
; Source    M   X   Instruction       Interpretation
00:A0FC  16   8   LDA $D6           ; The taken branch arrives with word A. The waiting exit restores byte A separately.
00:A0FE  16   8   STA $1E60         ; Restore the saved Y target.
00:A101  16   8   STA $1E7C         ; Make the paired camera word agree.
00:A104  16   8   SEP #$20
00:A106   8   8   PHD
00:A107   8   8   PEA $09D8
00:A10A   8   8   PLD
00:A10B   8   8   JSL $00E5CC       ; Use direct page $09D8 to load the player fields for the currently selected checkpoint.
00:A10F   8   8   PLD
00:A110   8   8   REP #$20
00:A112  16   8   STZ $1E80
00:A115  16   8   LDA #$00E0
00:A118  16   8   STA $1E82
00:A11B  16   8   STZ $1E84
00:A11E  16   8   STA $1E86
00:A121  16   8   SEP #$20
00:A123   8   8   INC $D3
00:A125   8   8   INC $D3           ; Advance the substep by two in total.
00:A127   8   8   JMP $8669         ; Tail-call the common transition.
```

### 00:E5CC

Load the selected player position on the two checkpoint 3 routes.

```asm
; Source    M   X   Instruction       Interpretation
00:E5CC   8   8   PHP
00:E5CD   8   8   SEP #$20
00:E5CF   8   8   REP #$10
00:E5D1   8  16   JSR $E601         ; Read the current stage and checkpoint once more.
00:E5D4   8  16   LDA $A901,X
00:E5D7   8  16   STA $64           ; Install the player guard byte. All four records contain 12.
00:E5D9   8  16   LDA $A902,X
00:E5DC   8  16   STA $69           ; Write the +$69 control byte from record +$1E.
00:E5DE   8  16   REP #$20
00:E5E0  16  16   LDA $A8E8,X
00:E5E3  16  16   STA $05           ; Install integer player X, 7008 for checkpoint 3.
00:E5E5  16  16   LDA $A8EA,X
00:E5E8  16  16   STA $08           ; Install integer player Y, 512 for checkpoint 3.
00:E5EA  16  16   PLP               ; Restore the caller flags.
```

### 00:E5EB

Return to the script.

```asm
; Source    M   X   Instruction       Interpretation
00:E5EB   8   8   RTL               ; Both reviewed checkpoint 3 calls entered with byte registers.
```

### 04:9230

Check whether a stored camera top may later replace the initial value.

```asm
; Source    M   X   Instruction       Interpretation
04:9230   8   8   LDA $0F
04:9232   8   8   BPL $04:9248      ; A nonnegative player +$0F bypasses this decision.
04:9234   8   8   LDA #$80
04:9236   8   8   TRB $C3           ; Test and clear the high bit at player +$C3.
04:9238   8   8   BEQ $04:9241      ; A previously clear bit permits the deferred top read.
04:923A   8   8   LDA #$50
04:923C   8   8   JSR $B8F4         ; The other path invokes a separate player helper.
04:923F   8   8   BRA $04:9245      ; Skip the deferred read.
```

### 04:9241

Request the conditional top read.

```asm
; Source    M   X   Instruction       Interpretation
04:9241   8   8   JSL $00E5EC       ; Resolve the current record when this branch runs. Its execution for checkpoint 6 has not been established.
04:9245   8   8   JMP $A81C         ; Continue through the common player handler.
```

### 00:E5EC

Apply the stored top only if requested.

```asm
; Source    M   X   Instruction       Interpretation
00:E5EC   8   8   PHP
00:E5ED   8   8   SEP #$20
00:E5EF   8   8   REP #$10
00:E5F1   8  16   JSR $E601         ; Read the selectors again. They need not match a previous load.
00:E5F4   8  16   REP #$20
00:E5F6  16  16   LDA $A8F8,X       ; Fetch record +$14. For checkpoint 6 this is 1536 rather than the initial 256.
00:E5F9  16  16   STA $1E6A         ; Replace the first minimum Y.
00:E5FC  16  16   STA $1E78         ; Replace its pair.
00:E5FF  16  16   PLP               ; Restore caller flags and widths.
```

### 00:E600

Return to the player branch.

```asm
; Source    M   X   Instruction       Interpretation
00:E600   8   8   RTL               ; Return with the caller’s byte widths restored.
```

## Sources

- `docs/parity/native-checkpoints/README.md`
- `docs/parity/native-code/x3/x3-checkpoint-loader.md`
- `docs/parity/native-code/x3/x3-fortress-boss.md`
- `docs/parity/native-code/x3/x3-ride-dock.md`
- `MegaEDXCore/MegaEDX/MMXCore.cs`
- `XSharp.LevelSandbox/Assets/Levels/X3/00.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X3/13.xlevel`

## Open questions

- The verified routes are conditional dispatches. They do not establish controller-only reachability, real frame timing, exact scene identity or a need to expose four additional manual restart points. No emulator, build or gameplay test was used.
- The $1FAF writers establish two ways to produce value 5. The full paths into actor $0CC8 state $12 and through every intermediate $D4 step have not been replayed. Ordinary ID 4 was absent from the type 3 placements in X3/13.xlevel. A spawn or another stage-$0D activation would be needed to prove that separate writer executes.
- The first $00:ABA3 write establishes the pair. The later $00:ADC1 route calls the loader explicitly. Neither a first-phase actor spawn nor every intermediate setup service is inferred from the earlier write. The independent $9A7F write also requires a nonzero $1FB3 while the current stage is zero.
- Checkpoint 6's immediate camera seed, wrapper shift and stored top are separate effects. The later $04:9241 top read depends on player state and the selectors still being current. The code here does not prove that the sequence runs that player action.
- The mask and count at $00:A49D operate on the current state bytes. Earlier stage logic can change those bytes. The alternate trigger at $9D02 is described by its sign test without assuming what produced it.
