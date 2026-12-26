# X3 — Scene handoff, working memory reset and task suspension

X3 USA revision $00, SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. All ten supplied sites and seven additional direct calls use the bank-zero JSR at $A52B. The helper enters with byte accumulator and indices, prepares display state, clears exactly $09D8 through $1F75, resets output lists, queues common work and tail-jumps into the scheduler. Stage, checkpoint and progress at $1FAE, $1FB5 and $1FAF lie above the cleared interval. Several callers write the stage and checkpoint before this call. Others write them afterward. Checkpoint loading is a separate operation. Direct-page state matters for two dismissal paths.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Direct page D | +$02 | 1 | Shift scratch during both initialization passes. With the screen direct page this is $1E5A. | `00:87F3`, `00:87F9`, `00:8801` |
| Direct page D | +$B5 | 12 | Six word clears through D+$C0. At D=$1E58 they span $1F0D through $1F18. | `00:85CF`, `00:85D1`, `00:85D3`, `00:85D5`, `00:85D7`, `00:85D9` |
| Direct page D | +$C2 | 1 | Cleared relative to D before a separate absolute shadow write. | `00:85E9` |
| Direct page D | +$E4 | 1 | First output counter cleared after the memory sweep. | `00:871B` |
| Direct page D | +$E6 | 1 | Second output counter cleared after the memory sweep. | `00:871D` |
| Direct page D | +$A3 | 1 | Low three output request bits set by the reset. At D=$1E58 this addresses $1EFB. | `00:86FA` |
| Direct page D | +$A0 | 1 | Byte offset of the current task. The normal range is zero through $60 in steps of sixteen. | `00:8178`, `00:813C`, `00:814B` |
| Task at D+$30+X | +$00 | 1 | State one for a fresh entry, two for a wait and three during execution. | `00:817A`, `00:810D`, `00:8131`, `00:8140`, `00:814F`, `00:81AB` |
| Task at D+$30+X | +$01 | 1 | Delay one on the ordinary yield. Normal scans decrement before resuming. The last slot is special. | `00:817A`, `00:8117`, `00:8137` |
| Task at D+$30+X | +$02 | 2 | New entry address written with D zero, selected through the program-bank jump. | `00:81A6`, `00:8148` |
| Task at D+$30+X | +$04 | 2 | Stack pointer after X, Y and status were pushed. Reloaded before PLP, PLY, PLX and RTS. | `00:817D`, `00:8153`, `00:8155` |
| Direct page D | +$10 | 2 | Program pointer in data bank six. The first group at $F505 belongs to the reset selector $20. | `00:B481`, `00:B487`, `00:B4B9`, `00:B4C2` |
| Direct page D | +$98 | 1 | Group selector, $0F on the reset path. | `00:B494`, `00:B4A5`, `00:B736` |
| Direct page D | +$A4 | 1 | Queue displacement in eight-byte steps. Captured before the wait and stored on the sentinel branch. | `00:B485`, `00:B4EF`, `00:B4FC` |
| Direct page D | +$F5 | 2 | Wait condition tested as a word even though the worker setup writes only the low byte at D zero. | `00:B49E`, `00:B729` |
| Direct page D | +$F9 | 2 | Output offset initialized at list entry and replaced with the table word after the worker wait. | `00:B47C`, `00:B4B2`, `00:B743` |
| Queue record at $0500+X | +$00 | 1 | Command byte $80 written after the other fields. | `00:B4EA` |
| Queue record at $0500+X | +$01 | 2 | Destination with high flag stripped. | `00:B4CB` |
| Queue record at $0500+X | +$03 | 2 | Transfer count word. | `00:B4BD` |
| Queue record at $0500+X | +$05 | 2 | Source offset within the output bank. | `00:B4D7` |
| Queue record at $0500+X | +$07 | 1 | Source bank $7F. | `00:B4E5` |
| Low WRAM | $00B4 | 1 | Display shadow, forced blank during each pass and cleared at the end of each pass. | `04:DA59`, `04:DA61`, `00:881C` |
| Low WRAM | $00C3 | 1 | Interrupt control shadow for the masked disable and subsequent re-enable writes. | `04:DA74`, `04:DA6B` |
| Low WRAM | $08D1 | 1 | First of seven descriptor heads separated by seven bytes. | `00:8824`, `00:8827`, `00:882A`, `00:882D`, `00:8830`, `00:8833`, `00:8836` |
| Low WRAM | $09D8 | 5534 | Cleared scene span $09D8 through $1F75. The sweep includes $1E58, $1F22 and $1F36 but excludes the stage selectors. | `00:884B`, `00:884E`, `00:8851`, `00:8857` |
| Low WRAM | $1E58 | 1 | Screen activity byte, also covered by the scene sweep. | `00:ED46`, `00:EEF2`, `00:EEFB`, `00:EFBD` |
| Low WRAM | $1E59 | 1 | Even byte displacement into the active screen table. | `00:ED4A`, `00:EEF6`, `00:EFA4`, `00:EFBF` |
| Low WRAM | $1FAE | 1 | Stage ID retained across the reset. Callers can replace it on either side. | `00:9149`, `00:91E4`, `00:9DCD`, `00:9F04`, `00:A578`, `00:A590`, `00:AB9E`, `00:ADBC` |
| Low WRAM | $1FB5 | 1 | Checkpoint index outside the clear range. Direct routes supply pairs for stages $00, $03 and $0C. | `00:9151`, `00:91EC`, `00:93B2`, `00:9F09`, `00:A57D`, `00:A595`, `00:ABA3`, `00:ADC1` |
| Low WRAM | $1FAF | 1 | Progression byte compared with five after the double reset and explicitly cleared by other routes. | `00:9DD8`, `00:9E4B`, `00:ABC6`, `00:ADCF` |
| Low WRAM | $1FD5 | 1 | Nonzero bypasses only the intermediate sequence between reset calls. | `00:9DC8` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:A52E` | `D7 87` | `00` | `00:87D7` | `00:A52D` | Run the first bounded VRAM initialization pass. |
| `00:A533` | `D7 87` | `00` | `00:87D7` | `00:A532` | Repeat with the second base. |
| `00:A536` | `C5 85` | `00` | `00:85C5` | `00:A535` | Initialize display registers and corresponding work bytes. |
| `00:A539` | `41 88` | `00` | `00:8841` | `00:A538` | Clear the contiguous scene area while preserving the data bank. |
| `00:A53C` | `24 88` | `00` | `00:8824` | `00:A53B` | Clear seven channel heads and disable HDMA. |
| `00:A53F` | `F5 86` | `00` | `00:86F5` | `00:A53E` | Reset the output buffers and yield once before the remaining setup. |
| `00:A544` | `5B 80 01` | encoded | `01:805B` | `00:A543` | Send the control request in bank one. |
| `00:A54A` | `7A B4` | `00` | `00:B47A` | `00:A549` | Queue the selected records and wait for helper work as needed. |
| `00:A54D` | `62 81` | `00` | `00:8162` | `00:A54C` | Yield without pushing another return address. The scheduler RTS resumes the JSR caller of $A52B. |
| `00:87D8` | `74 DA 04` | encoded | `04:DA74` | `00:87D7` | Restrict $4200 to the saved low bit. |
| `00:87DF` | `51 DA 04` | encoded | `04:DA51` | `00:87DE` | Enter forced blank and update the display shadow. |
| `00:8820` | `6B DA 04` | encoded | `04:DA6B` | `00:881F` | Reload $4200 from the shadow with bit seven set. |
| `00:87EB` | `7C 81` | `06` | `06:817C` | `00:87EA` | Address-byte table in data bank six. The code at $00:817C has a different meaning. |
| `00:86F6` | `03 87` | `00` | `00:8703` | `00:86F5` | Initialize the buffers and two direct-page counters. |
| `00:86FD` | `62 81` | `00` | `00:8162` | `00:86FC` | Tail-call the scheduler. The resumed RTS returns to $A541. |
| `00:812C` | `FB 80` | `00` | `00:80FB` | `00:812B` | Return to the pass boundary when the scan is exhausted. |
| `00:813A` | `FB 80` | `00` | `00:80FB` | `00:8139` | Zero returns to the next pass. |
| `00:B499` | `11 B7` | `00` | `00:B711` | `00:B498` | Set up the helper slot. |
| `00:B49C` | `62 81` | `00` | `00:8162` | `00:B49B` | Yield at least once with word A, preserving byte X and Y. |
| `00:B47F` | `C3 F3` | `06` | `06:F3C3` | `00:B47E` | Transfer program directory, addressed by the caller byte displacement in Y. |
| `06:F3E3` | `05 F5` | `06` | `06:F505` | `00:B47E` | The word selected by $20 for this reset. Its group is followed by a $FF terminator. |
| `00:B4AD` | `00 80 7F` | encoded | `7F:8000` | `00:B4AC` | Long-indexed output table holding a word per selector. |
| `00:B723` | `A3 81` | `00` | `00:81A3` | `00:B722` | Install the descriptor. |
| `00:B71E` | `30 B7` | `00` | `00:B730` | `00:B71D` | Installed bank-zero worker address for descriptor $60. |
| `00:B746` | `00 80 7F` | encoded | `7F:8000` | `00:B745` | Worker output word directory used after the wait. |
| `00:A550` | `5E DD` | `00` | `00:DD5E` | `00:A54F` | Prepare the stage systems. |
| `00:A553` | `C9 A1` | `00` | `00:A1C9` | `00:A552` | Enter the stage and checkpoint loader with the caller-selected pair. |
| `00:A55E` | `62 81` | `00` | `00:8162` | `00:A55D` | Yield before adjusting the camera. |
| `00:9147` | `2B A5` | `00` | `00:A52B` | `00:9146` | Reset before writing either selector. |
| `00:9155` | `4F A5` | `00` | `00:A54F` | `00:9154` | Call the loader continuation with the new pair. |
| `00:91E2` | `2B A5` | `00` | `00:A52B` | `00:91E1` | Reset with the previous pair still present. |
| `00:91F0` | `4F A5` | `00` | `00:A54F` | `00:91EF` | Tail-call the separate loader. |
| `00:9308` | `2B A5` | `00` | `00:A52B` | `00:9307` | Call the scene reset. |
| `00:930D` | `7A B4` | `00` | `00:B47A` | `00:930C` | Queue offset $B8. |
| `00:9310` | `62 81` | `00` | `00:8162` | `00:930F` | Yield after that list. |
| `00:9315` | `7A B4` | `00` | `00:B47A` | `00:9314` | Queue offset $B4. |
| `00:9318` | `62 81` | `00` | `00:8162` | `00:9317` | Yield again. |
| `00:93AE` | `2B A5` | `00` | `00:A52B` | `00:93AD` | Call the common reset. |
| `00:9DC0` | `41 86` | `00` | `00:8641` | `00:9DBF` | Run the transition to blank. |
| `00:9DC6` | `2B A5` | `00` | `00:A52B` | `00:9DC5` | First reset after clearing $09D1. |
| `00:9DD3` | `C5 A5` | `00` | `00:A5C5` | `00:9DD2` | Execute the intermediate route when both tests permit it. |
| `00:9DD6` | `2B A5` | `00` | `00:A52B` | `00:9DD5` | Reset again on every incoming branch. |
| `00:9DE0` | `36 9E` | `00` | `00:9E36` | `00:9DDF` | Route progression five to the mode change. |
| `00:9DE3` | `9D A4` | `00` | `00:A49D` | `00:9DE2` | Query the stage ownership state. |
| `00:A60A` | `1C A6` | `00` | `00:A61C` | `00:A5E1` | Offset zero. |
| `00:A60C` | `35 A7` | `00` | `00:A735` | `00:A5E1` | Offset two. |
| `00:A60E` | `AE A7` | `00` | `00:A7AE` | `00:A5E1` | Offset four. |
| `00:A610` | `4A A8` | `00` | `00:A84A` | `00:A5E1` | Offset six. |
| `00:A612` | `65 A8` | `00` | `00:A865` | `00:A5E1` | Offset eight. |
| `00:A614` | `6C A8` | `00` | `00:A86C` | `00:A5E1` | Offset ten. |
| `00:A616` | `A0 A8` | `00` | `00:A8A0` | `00:A5E1` | Offset twelve. |
| `00:A618` | `17 AA` | `00` | `00:AA17` | `00:A5E1` | Offset fourteen. |
| `00:A61A` | `42 AA` | `00` | `00:AA42` | `00:A5E1` | Offset sixteen, including the input override. |
| `00:A5EB` | `9F DB` | `00` | `00:DB9F` | `00:A5EA` | Scan player weapon records. |
| `00:A5EE` | `07 DB` | `00` | `00:DB07` | `00:A5ED` | Scan small effect records. |
| `00:A5F1` | `7F DA` | `00` | `00:DA7F` | `00:A5F0` | Run the next entity pool. |
| `00:A5F4` | `06 DC` | `00` | `00:DC06` | `00:A5F3` | Run the next short-record pool. |
| `00:A5FE` | `59 DD` | `00` | `00:DD59` | `00:A5FD` | Finish the common update. |
| `00:A601` | `6B AA` | `00` | `00:AA6B` | `00:A600` | Run the sequence helper. |
| `00:9E49` | `2B A5` | `00` | `00:A52B` | `00:9E48` | Reset the scene. |
| `00:9EE6` | `61 85` | `00` | `00:8561` | `00:9EE5` | Queue a control request with Y two. |
| `00:9EE9` | `41 86` | `00` | `00:8641` | `00:9EE8` | Complete the transition to blank. |
| `00:9EEF` | `2B A5` | `00` | `00:A52B` | `00:9EEE` | Reset before the intervening screen. |
| `00:9EF2` | `EE EE` | `00` | `00:EEEE` | `00:9EF1` | Call its direct-page dispatcher. |
| `00:9F0D` | `2B A5` | `00` | `00:A52B` | `00:9F0C` | Clear work records without disturbing this pair. |
| `00:9F12` | `7A B4` | `00` | `00:B47A` | `00:9F11` | Queue the extra program at offset $0A. |
| `00:9F15` | `62 81` | `00` | `00:8162` | `00:9F14` | Yield after queuing. |
| `00:9F18` | `4F A5` | `00` | `00:A54F` | `00:9F17` | Tail-call the stage loader with the retained selectors. |
| `00:A581` | `2B A5` | `00` | `00:A52B` | `00:A580` | Clear work records without disturbing this pair. |
| `00:A586` | `7A B4` | `00` | `00:B47A` | `00:A585` | Queue the extra program at offset $0A. |
| `00:A589` | `62 81` | `00` | `00:8162` | `00:A588` | Yield after queuing. |
| `00:A58C` | `4F A5` | `00` | `00:A54F` | `00:A58B` | Tail-call the stage loader with the retained selectors. |
| `00:A599` | `2B A5` | `00` | `00:A52B` | `00:A598` | Clear work records without disturbing this pair. |
| `00:A59E` | `7A B4` | `00` | `00:B47A` | `00:A59D` | Queue the extra program at offset $0A. |
| `00:A5A1` | `62 81` | `00` | `00:8162` | `00:A5A0` | Yield after queuing. |
| `00:A5A4` | `4F A5` | `00` | `00:A54F` | `00:A5A3` | Tail-call the stage loader with the retained selectors. |
| `00:AB8C` | `90 AB` | `00` | `00:AB90` | `00:AB89` | First branch. |
| `00:AB8E` | `A7 AD` | `00` | `00:ADA7` | `00:AB89` | Second branch. |
| `00:AB95` | `9B AB` | `00` | `00:AB9B` | `00:AB92` | Initialize the first branch. |
| `00:AB97` | `55 AC` | `00` | `00:AC55` | `00:AB92` | Second step. |
| `00:AB99` | `8D AD` | `00` | `00:AD8D` | `00:AB92` | Third step. |
| `00:AB9C` | `2B A5` | `00` | `00:A52B` | `00:AB9B` | Reset first. |
| `00:ABA9` | `7A B4` | `00` | `00:B47A` | `00:ABA8` | Queue program $BE. |
| `00:ABAC` | `62 81` | `00` | `00:8162` | `00:ABAB` | Yield. |
| `00:ABB1` | `7A B4` | `00` | `00:B47A` | `00:ABB0` | Queue program $BA. |
| `00:ABB4` | `62 81` | `00` | `00:8162` | `00:ABB3` | Yield. |
| `00:ABB9` | `7A B4` | `00` | `00:B47A` | `00:ABB8` | Queue program $BC. |
| `00:ABBC` | `62 81` | `00` | `00:8162` | `00:ABBB` | Yield. |
| `00:ABCC` | `5B 80 01` | encoded | `01:805B` | `00:ABCB` | Issue the $AC control request. |
| `00:ABD2` | `5B 80 01` | encoded | `01:805B` | `00:ABD1` | Issue the $0E control request. |
| `00:ABDC` | `62 81` | `00` | `00:8162` | `00:ABDB` | Suspend before continuing the route. |
| `00:ADAC` | `B2 AD` | `00` | `00:ADB2` | `00:ADA9` | Nested initialization. |
| `00:ADAE` | `9E AE` | `00` | `00:AE9E` | `00:ADA9` | Second step. |
| `00:ADB0` | `71 B0` | `00` | `00:B071` | `00:ADA9` | Late branch. |
| `00:ADB7` | `4D AE` | `00` | `00:AE4D` | `00:ADB6` | Other values jump past this initialization. |
| `00:ADBA` | `2B A5` | `00` | `00:A52B` | `00:ADB9` | Reset before setting selectors. |
| `00:ADC7` | `7A B4` | `00` | `00:B47A` | `00:ADC6` | Queue offset four. |
| `00:ADCA` | `62 81` | `00` | `00:8162` | `00:ADC9` | Synchronize the task. |
| `00:ADCD` | `1D B1` | `00` | `00:B11D` | `00:ADCC` | Enter the next setup routine. |
| `00:ADD5` | `5B 80 01` | encoded | `01:805B` | `00:ADD4` | Issue a separate control request. |
| `00:ADE0` | `62 81` | `00` | `00:8162` | `00:ADDF` | Yield after the change. |
| `00:B076` | `7C B0` | `00` | `00:B07C` | `00:B073` | Reset before the next list. |
| `00:B078` | `CA B0` | `00` | `00:B0CA` | `00:B073` | Second step. |
| `00:B07A` | `D5 B0` | `00` | `00:B0D5` | `00:B073` | Third step. |
| `00:B07D` | `2B A5` | `00` | `00:A52B` | `00:B07C` | Reset the scene. |
| `00:B08F` | `7A B4` | `00` | `00:B47A` | `00:B08E` | Queue program $2C. |
| `00:B092` | `62 81` | `00` | `00:8162` | `00:B091` | Suspend. |
| `00:BF22` | `2B A5` | `00` | `00:A52B` | `00:BF21` | Invoke the reset with global direct-page addresses. |
| `00:ED7E` | `8C ED` | `00` | `00:ED8C` | `00:ED4C` | State zero. |
| `00:ED80` | `02 EE` | `00` | `00:EE02` | `00:ED4C` | State two. |
| `00:ED82` | `10 EE` | `00` | `00:EE10` | `00:ED4C` | State four. |
| `00:ED84` | `91 EE` | `00` | `00:EE91` | `00:ED4C` | State six. |
| `00:ED86` | `9C EE` | `00` | `00:EE9C` | `00:ED4C` | State eight calls the reset. |
| `00:ED88` | `BC EE` | `00` | `00:EEBC` | `00:ED4C` | State ten. |
| `00:ED8A` | `C5 EE` | `00` | `00:EEC5` | `00:ED4C` | State twelve. |
| `00:EE9F` | `61 85` | `00` | `00:8561` | `00:EE9E` | Issue a request with parameter four. |
| `00:EEA7` | `41 86` | `00` | `00:8641` | `00:EEA6` | Run the transition helper. |
| `00:EEAF` | `62 81` | `00` | `00:8162` | `00:EEAE` | Yield while D is zero. |
| `00:EEB3` | `2B A5` | `00` | `00:A52B` | `00:EEB2` | Call the reset with D=$1E58 on this dispatch path. |
| `00:EF1F` | `27 EF` | `00` | `00:EF27` | `00:EEF8` | Start the screen. |
| `00:EF21` | `83 EF` | `00` | `00:EF83` | `00:EEF8` | Complete transition. |
| `00:EF23` | `94 EF` | `00` | `00:EF94` | `00:EEF8` | Check input. |
| `00:EF25` | `A7 EF` | `00` | `00:EFA7` | `00:EEF8` | Dismiss and reset. |
| `00:EF04` | `22 F3 00` | encoded | `00:F322` | `00:EF03` | Update the first screen component. |
| `00:EF08` | `E4 F3` | `00` | `00:F3E4` | `00:EF07` | Update the second component. |
| `00:EF0B` | `59 DD` | `00` | `00:DD59` | `00:EF0A` | Run the common update. |
| `00:EF0E` | `62 81` | `00` | `00:8162` | `00:EF0D` | Yield before looping. |
| `00:EF17` | `59 DD` | `00` | `00:DD59` | `00:EF16` | Run the common finalizer. |
| `00:EF1A` | `62 81` | `00` | `00:8162` | `00:EF19` | Yield once. |
| `00:EFAA` | `61 85` | `00` | `00:8561` | `00:EFA9` | Submit the control request with Y four. |
| `00:EFB2` | `41 86` | `00` | `00:8641` | `00:EFB1` | Complete the transition. |
| `00:EFBA` | `62 81` | `00` | `00:8162` | `00:EFB9` | Yield with D zero. |
| `00:EFC6` | `2B A5` | `00` | `00:A52B` | `00:EFC5` | Invoke reset after restoring D=$1E58. The reset itself contains no initial TCD or PLD. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:8036

Establish the data bank used by the common path.

```asm
; Source    M   X   Instruction       Interpretation
00:8036   8   8   SEP #$30          ; Set byte widths.
00:8038   8   8   LDA #$06          ; Push bank six.
00:803A   8   8   PHA
00:803B   8   8   PLB               ; Install DBR $06. JSR and JMP still use the current program bank.
```

### 00:A52B

Scene reset in execution order, including its two explicit scheduler boundaries.

```asm
; Source    M   X   Instruction       Interpretation
00:A52B   8   8   LDX #$00          ; Force first index zero. No caller selector is consumed.
00:A52D   8   8   JSR $87D7         ; Run the first bounded VRAM initialization pass.
00:A530   8   8   LDX #$01          ; Select the adjacent address byte.
00:A532   8   8   JSR $87D7         ; Repeat with the second base.
00:A535   8   8   JSR $85C5         ; Initialize display registers and corresponding work bytes.
00:A538   8   8   JSR $8841         ; Clear the contiguous scene area while preserving the data bank.
00:A53B   8   8   JSR $8824         ; Clear seven channel heads and disable HDMA.
00:A53E   8   8   JSR $86F5         ; Reset the output buffers and yield once before the remaining setup.
00:A541   8   8   LDY #$12          ; Supply control argument $12.
00:A543   8   8   JSL $01805B       ; Send the control request in bank one.
00:A547   8   8   LDY #$20          ; Use byte offset $20 in the common transfer directory.
00:A549   8   8   JSR $B47A         ; Queue the selected records and wait for helper work as needed.
00:A54C   8   8   JMP $8162         ; Yield without pushing another return address. The scheduler RTS resumes the JSR caller of $A52B.
```

### 00:87D7

Each invocation initializes 256 consecutive VRAM words while display output is blanked.

```asm
; Source    M   X   Instruction       Interpretation
00:87D7   8   8   JSL $04DA74       ; Restrict $4200 to the saved low bit.
00:87DB   8   8   STZ $420C         ; Disable HDMA before writing.
00:87DE   8   8   JSL $04DA51       ; Enter forced blank and update the display shadow.
00:87E2   8   8   LDA #$80
00:87E4   8   8   STA $2115         ; Select word-address increment after the high-byte write.
00:87E7   8   8   STZ $2116         ; Clear the low VRAM address byte.
00:87EA   8   8   LDA $817C,X       ; DBR $06 gives $10 for X zero and $00 for X one. The bases are $1000 and $0000 in words.
00:87ED   8   8   STA $2117         ; Set the high address byte.
00:87F0   8   8   LDA #$00
00:87F2   8   8   PHA               ; Preserve one of sixteen outer counter values.
00:87F3   8   8   STA $02           ; Use direct-page scratch for the bit tests.
00:87F5   8   8   LDY #$02          ; Run two groups per counter value.
00:87F7   8   8   LDA #$00
00:87F9   8   8   LSR $02           ; Shift the next bit into carry.
00:87FB   8   8   BCC $00:87FE
00:87FD   8   8   DEC A
00:87FE   8   8   XBA
00:87FF   8   8   LDA #$00
00:8801   8   8   LSR $02           ; Shift the second bit for this group.
00:8803   8   8   BCC $00:8806
00:8805   8   8   DEC A
00:8806   8   8   XBA
00:8807   8   8   LDX #$07          ; Eight iterations per group, including zero.
00:8809   8   8   REP #$20          ; Widen only A for the paired port write.
00:880B  16   8   STA $2118         ; Write a word through $2118 and $2119.
00:880E  16   8   DEX
00:880F  16   8   BPL $00:880B      ; Repeat until byte X underflows from zero.
00:8811  16   8   SEP #$20
00:8813   8   8   DEY
00:8814   8   8   BNE $00:87F7      ; Repeat for the other group.
00:8816   8   8   PLA
00:8817   8   8   INC A
00:8818   8   8   CMP #$10
00:881A   8   8   BCC $00:87F2      ; Unsigned carry clear repeats only for counts below sixteen.
00:881C   8   8   STZ $00B4         ; Clear the absolute brightness shadow.
00:881F   8   8   JSL $04DA6B       ; Reload $4200 from the shadow with bit seven set.
00:8823   8   8   RTS
```

### 04:DA74

Gate interrupts during each initialization pass.

```asm
; Source    M   X   Instruction       Interpretation
04:DA74   8   8   LDA $00C3
04:DA77   8   8   AND #$01          ; Keep only bit zero of $00C3.
04:DA79   8   8   STA $4200         ; Write the masked byte to $4200.
04:DA7C   8   8   RTL
```

### 04:DA51

Acknowledge the status flag and set forced blank.

```asm
; Source    M   X   Instruction       Interpretation
04:DA51   8   8   LDA $4210
04:DA54   8   8   BPL $04:DA59      ; Skip the second status read if the high bit is clear.
04:DA56   8   8   LDA $4210
04:DA59   8   8   LDA $00B4
04:DA5C   8   8   ORA #$80          ; Set the top bit of the display shadow.
04:DA5E   8   8   STA $2100         ; Write the result to the display register.
04:DA61   8   8   STA $00B4         ; Keep the shadow in sync for now.
04:DA64   8   8   RTL
```

### 04:DA6B

Re-enable the high interrupt control bit.

```asm
; Source    M   X   Instruction       Interpretation
04:DA6B   8   8   LDA $00C3
04:DA6E   8   8   ORA #$80          ; OR the saved byte with $80.
04:DA70   8   8   STA $4200         ; Write this value to hardware. The shadow itself is unchanged.
04:DA73   8   8   RTL
```

### 00:85C5

Set fixed display defaults, clearing twelve direct-page bytes and multiple absolute shadows.

```asm
; Source    M   X   Instruction       Interpretation
00:85C5   8   8   LDA #$09
00:85C7   8   8   STA $2105         ; Set $2105 to nine.
00:85CA   8   8   STZ $2106         ; Clear $2106.
00:85CD   8   8   REP #$20          ; Switch to word stores.
00:85CF  16   8   STZ $B5           ; Six word clears span D+$B5 through D+$C0 inclusive.
00:85D1  16   8   STZ $B7
00:85D3  16   8   STZ $B9
00:85D5  16   8   STZ $BB
00:85D7  16   8   STZ $BD
00:85D9  16   8   STZ $BF
00:85DB  16   8   SEP #$20          ; Switch back to byte stores.
00:85DD   8   8   STZ $2123         ; Reset the two window controls and their shadows.
00:85E0   8   8   STZ $00C5
00:85E3   8   8   STZ $2124
00:85E6   8   8   STZ $00C6
00:85E9   8   8   STZ $C2           ; Clear D+$C2. This operand is distinct from the absolute clear at $8616.
00:85EB   8   8   STZ $212E
00:85EE   8   8   STZ $1FA9         ; Clear the main window mask shadow.
00:85F1   8   8   STZ $212F
00:85F4   8   8   STZ $1FAA         ; Clear the sub window mask shadow.
00:85F7   8   8   STZ $00C9
00:85FA   8   8   STZ $00CA
00:85FD   8   8   LDA #$E0
00:85FF   8   8   STA $2132         ; Write $E0 to fixed color control.
00:8602   8   8   STA $00CB         ; Mirror this value across $00CB through $00CD.
00:8605   8   8   STA $00CC
00:8608   8   8   STA $00CD
00:860B   8   8   LDA #$17
00:860D   8   8   STA $212C         ; Set the main-screen mask to $17.
00:8610   8   8   STA $00C1         ; Save the main-screen mask.
00:8613   8   8   STZ $212D         ; Clear the sub-screen output mask.
00:8616   8   8   STZ $00C2
00:8619   8   8   LDA #$0A
00:861B   8   8   STA $00CE         ; Install $0A at $00CE.
00:861E   8   8   RTS
```

### 00:8841

Clear scene memory independently of the incoming direct page.

```asm
; Source    M   X   Instruction       Interpretation
00:8841   8   8   PHB               ; Save DBR.
00:8842   8   8   PHP               ; Save the incoming widths.
00:8843   8   8   SEP #$30
00:8845   8   8   LDA #$00
00:8847   8   8   PHA
00:8848   8   8   PLB               ; Install DBR zero through the byte stack.
00:8849   8   8   REP #$30          ; Widen A and both indices.
00:884B  16  16   LDX #$09D8        ; The first word begins at $09D8.
00:884E  16  16   LDY #$0ACF        ; Count $0ACF words, or $159E bytes.
00:8851  16  16   STZ $0000,X       ; The absolute indexed store ignores D. The last write begins at $1F74.
00:8854  16  16   INX               ; Step X twice per word.
00:8855  16  16   INX
00:8856  16  16   DEY
00:8857  16  16   BNE $00:8851      ; Repeat until Y reaches zero.
00:8859  16  16   PLP               ; Restore incoming widths. In byte mode this truncates X to $76.
```

### 00:885A

Restore data bank after the word sweep.

```asm
; Source    M   X   Instruction       Interpretation
00:885A   8   8   PLB               ; Recover the caller bank before subsequent absolute accesses.
00:885B   8   8   RTS               ; No direct-page restoration is needed because this sweep never changed D.
```

### 00:8824

Clear the heads of seven seven-byte descriptors.

```asm
; Source    M   X   Instruction       Interpretation
00:8824   8   8   STZ $08D1         ; The writes are byte-wide and spaced by seven. Intervening bytes are untouched here.
00:8827   8   8   STZ $08D8
00:882A   8   8   STZ $08DF
00:882D   8   8   STZ $08E6
00:8830   8   8   STZ $08ED
00:8833   8   8   STZ $08F4
00:8836   8   8   STZ $08FB         ; Last head at $08FB.
00:8839   8   8   STZ $420C         ; Disable HDMA again.
00:883C   8   8   RTS
```

### 00:86F5

Initialize the output work areas and suspend the current task.

```asm
; Source    M   X   Instruction       Interpretation
00:86F5   8   8   JSR $8703         ; Initialize the buffers and two direct-page counters.
00:86F8   8   8   LDA #$07
00:86FA   8   8   TSB $A3           ; Set the low three bits without replacing the other bits.
00:86FC   8   8   JMP $8162         ; Tail-call the scheduler. The resumed RTS returns to $A541.
```

### 00:8703

Two parallel 64-record ranges and a 32-byte auxiliary area.

```asm
; Source    M   X   Instruction       Interpretation
00:8703   8   8   LDX #$00          ; Byte X starts at zero.
00:8705   8   8   LDA #$E0
00:8707   8   8   STA $6001,X       ; Write $E0 to one byte of each four-byte record.
00:870A   8   8   STA $6101,X       ; Apply the same operation one page higher.
00:870D   8   8   DEX               ; Subtract four using four byte decrements. The first step wraps from zero to $FC.
00:870E   8   8   DEX
00:870F   8   8   DEX
00:8710   8   8   DEX
00:8711   8   8   BNE $00:8707      ; Stop after processing indices zero and $FC down through four.
00:8713   8   8   LDX #$1F
00:8715   8   8   STZ $6200,X       ; Clear $6200 through $621F in reverse.
00:8718   8   8   DEX
00:8719   8   8   BPL $00:8715
00:871B   8   8   STZ $E4           ; Clear D+$E4 and D+$E6.
00:871D   8   8   STZ $E6
00:871F   8   8   RTS
```

### 00:8162

Save the scheduler continuation. This path accepts M8 or M16 with byte indices.

```asm
; Source    M   X   Instruction       Interpretation
00:8162   8   8   PHX               ; Push X and Y before saving P.
00:8163   8   8   PHY
00:8164   8   8   PHP               ; Preserve the incoming flags, including carry.
00:8165   8   8   REP #$20          ; Build a word regardless of caller A width.
00:8167  16   8   SEP #$10          ; Force byte indexing.
00:8169  16   8   LDA #$0102        ; Low byte two marks waiting, high byte one supplies the countdown.
00:816C  16   8   BRA $00:8178      ; Use the common save sequence.
```

### 00:8178

Save the waiting state and stack pointer, then continue with another slot.

```asm
; Source    M   X   Instruction       Interpretation
00:8178  16   8   LDX $A0           ; Read the current byte displacement from D+$A0.
00:817A  16   8   STA $30,X         ; Write status and countdown in one word.
00:817C  16   8   TSC               ; Copy the stack pointer after the index and status pushes.
00:817D  16   8   STA $34,X         ; Save the stack address in this descriptor.
00:817F  16   8   SEP #$30          ; Force byte mode for the scan.
00:8181   8   8   BRA $00:811B      ; Continue with the following task. There is no immediate RTS.
```

### 00:80FB

At the next scheduler pass, normal waiting slots use a predecrement countdown.

```asm
; Source    M   X   Instruction       Interpretation
00:80FB   8   8   REP #$10
00:80FD   8  16   LDX #$02FF        ; Load a separate scheduler stack top.
00:8100   8  16   TXS
00:8101   8  16   SEP #$30
00:8103   8   8   LDA $09CE         ; Poll the absolute pending byte.
00:8106   8   8   BEQ $00:8103
00:8108   8   8   INC $09CB         ; Count the pass.
00:810B   8   8   LDX #$00
00:810D   8   8   LDA $30,X         ; Read each slot status from the current direct page.
00:810F   8   8   CMP #$01
00:8111   8   8   BEQ $00:813C      ; Status one starts fresh.
00:8113   8   8   CMP #$02
00:8115   8   8   BNE $00:811B      ; Skip statuses other than two here.
00:8117   8   8   DEC $31,X         ; Decrement the byte countdown.
00:8119   8   8   BEQ $00:814B      ; Resume on zero.
00:811B   8   8   TXA
00:811C   8   8   CLC
00:811D   8   8   ADC #$10          ; Slots are $10 bytes apart.
00:811F   8   8   TAX
00:8120   8   8   CPX #$60
00:8122   8   8   BEQ $00:812E      ; Offset $60 uses a separate test.
00:8124   8   8   CPX #$70
00:8126   8   8   BNE $00:810D
00:8128   8   8   STZ $09CE
00:812B   8   8   JMP $80FB         ; Return to the pass boundary when the scan is exhausted.
```

### 00:812E

Different resume rule for the final scheduler slot.

```asm
; Source    M   X   Instruction       Interpretation
00:812E   8   8   STZ $09CE         ; Acknowledge the pending byte.
00:8131   8   8   LDA $30,X
00:8133   8   8   CMP #$01
00:8135   8   8   BEQ $00:813C      ; State one starts a task.
00:8137   8   8   BCS $00:814B      ; A larger state resumes without decrementing a countdown.
00:8139   8   8   JMP $80FB         ; Zero returns to the next pass.
```

### 00:813C

Start a task from its initial stack top.

```asm
; Source    M   X   Instruction       Interpretation
00:813C   8   8   STX $A0           ; Set the current displacement.
00:813E   8   8   LDA #$03
00:8140   8   8   STA $30,X         ; Mark state three.
00:8142   8   8   LDA $37,X         ; Assemble the initial stack word from its two bytes.
00:8144   8   8   XBA
00:8145   8   8   LDA $36,X
00:8147   8   8   TCS               ; Install this stack.
00:8148   8   8   JMP ($0032,X)     ; Jump through the program-bank word at $0032 plus X. Its table coincides with D+$32 only for D zero.
```

### 00:814B

Resume through the saved status and task stack.

```asm
; Source    M   X   Instruction       Interpretation
00:814B   8   8   STX $A0           ; Restore the slot displacement.
00:814D   8   8   LDA #$03
00:814F   8   8   STA $30,X         ; Mark state three before the continuation.
00:8151   8   8   REP #$30
00:8153  16  16   LDA $34,X         ; Read the saved stack pointer into A.
00:8155  16  16   TCS               ; Resume on that stack.
00:8156  16  16   PLP               ; PLP restores M, X and carry. The accumulator was not saved.
```

### 00:8157

Restore byte indices on this path.

```asm
; Source    M   X   Instruction       Interpretation
00:8157   8   8   PLY               ; Pull Y and X, replacing N and Z.
00:8158   8   8   PLX
00:8159   8   8   RTS               ; Return to the continuation that was pending at the yield.
```

### 00:B47A

Decode the transfer list. For Y=$20 the selected program consists of one group and one queue record.

```asm
; Source    M   X   Instruction       Interpretation
00:B47A   8   8   REP #$20          ; Word A with byte X and Y.
00:B47C  16   8   STZ $F9           ; Clear the current output offset.
00:B47E  16   8   LDA $F3C3,Y       ; With DBR six, Y=$20 addresses the word at $06:F3E3.
00:B481  16   8   STA $10           ; Save $F505 as a direct-page pointer for this selector.
00:B483  16   8   LDY #$00
00:B485  16   8   LDX $A4           ; Start at the current queue displacement.
00:B487  16   8   LDA ($10),Y       ; Read the group header through the data bank.
00:B489  16   8   INY
00:B48A  16   8   AND #$00FF        ; Retain the low byte.
00:B48D  16   8   CMP #$00FF
00:B490  16   8   BEQ $00:B4FA      ; End on $FF. This comparison sets carry for the normal return.
00:B492  16   8   SEP #$20
00:B494   8   8   STA $98           ; The first group on this route uses selector $0F.
00:B496   8   8   REP #$20
00:B498  16   8   JSR $B711         ; Set up the helper slot.
00:B49B  16   8   JSR $8162         ; Yield at least once with word A, preserving byte X and Y.
00:B49E  16   8   LDA $F5           ; Check both bytes of D+$F5 after resumption.
00:B4A0  16   8   BNE $00:B49B      ; Repeat until that word is zero.
00:B4A2  16   8   PHX               ; Save the one-byte queue cursor before widening X.
00:B4A3  16   8   REP #$10
00:B4A5  16  16   LDA $98
00:B4A7  16  16   AND #$00FF
00:B4AA  16  16   ASL A             ; Double the selector as a word.
00:B4AB  16  16   TAX
00:B4AC  16  16   LDA $7F8000,X     ; Read the table word at $7F8000 plus twice the selector.
00:B4B0  16  16   STA $06
00:B4B2  16  16   STA $F9           ; Preserve this word at D+$F9.
00:B4B4  16  16   SEP #$10
00:B4B6  16   8   PLX               ; Restore the byte queue cursor.
00:B4B7  16   8   STZ $02           ; Zero the local displacement on entry to the record.
00:B4B9  16   8   LDA ($10),Y
00:B4BB  16   8   INY
00:B4BC  16   8   INY
00:B4BD  16   8   STA $0503,X       ; Write the transfer count to queue offset three.
00:B4C0  16   8   STA $08
00:B4C2  16   8   LDA ($10),Y
00:B4C4  16   8   INY
00:B4C5  16   8   INY
00:B4C6  16   8   STA $04           ; Keep the flagged destination word for the loop test.
00:B4C8  16   8   AND #$7FFF        ; Mask off the high flag before storing the destination.
00:B4CB  16   8   STA $0501,X
00:B4CE  16   8   LDA #$0000
00:B4D1  16   8   CLC
00:B4D2  16   8   ADC $06
00:B4D4  16   8   CLC
00:B4D5  16   8   ADC $02
00:B4D7  16   8   STA $0505,X       ; Store the source offset with bank supplied separately.
00:B4DA  16   8   LDA $02
00:B4DC  16   8   CLC
00:B4DD  16   8   ADC $08
00:B4DF  16   8   STA $02           ; Update the local displacement. The nonterminal branch goes back to the clear at $B4B7.
00:B4E1  16   8   SEP #$20
00:B4E3   8   8   LDA #$7F
00:B4E5   8   8   STA $0507,X       ; Set the source bank to $7F.
00:B4E8   8   8   LDA #$80
00:B4EA   8   8   STA $0500,X       ; Write command $80.
00:B4ED   8   8   TXA
00:B4EE   8   8   CLC
00:B4EF   8   8   ADC #$08          ; Advance the byte cursor by eight without a capacity check here.
00:B4F1   8   8   TAX
00:B4F2   8   8   REP #$20
00:B4F4  16   8   LDA $04
00:B4F6  16   8   BPL $00:B4B7      ; A clear high bit reads another record.
00:B4F8  16   8   BRA $00:B487      ; A set high bit returns to the next group header.
```

### 00:B4FA

Finish the transfer program with byte widths.

```asm
; Source    M   X   Instruction       Interpretation
00:B4FA  16   8   SEP #$20          ; Narrow A without changing carry.
00:B4FC   8   8   STX $A4           ; Publish the updated byte cursor.
00:B4FE   8   8   RTS               ; The sentinel path retains carry set. The scheduler saves this carry on the final yield.
```

### 00:B711

Prepare the worker using direct page zero temporarily.

```asm
; Source    M   X   Instruction       Interpretation
00:B711  16   8   PHX               ; Preserve the byte indices and status.
00:B712  16   8   PHY
00:B713  16   8   PHP
00:B714  16   8   PHD               ; Preserve D.
00:B715  16   8   REP #$20
00:B717  16   8   SEP #$10
00:B719  16   8   LDA #$0000
00:B71C  16   8   TCD               ; Use D zero for worker setup.
00:B71D  16   8   LDA #$B730        ; Place the worker entry address in word A.
00:B720  16   8   LDX #$60          ; Choose the final task at displacement $60.
00:B722  16   8   JSR $81A3         ; Install the descriptor.
00:B725  16   8   SEP #$20
00:B727   8   8   LDA #$01
00:B729   8   8   STA $F5           ; Set only the low byte at $00F5.
00:B72B   8   8   PLD               ; Restore the incoming D before the waiting loop.
00:B72C   8   8   PLP               ; Restore M16 and X8 on this call.
```

### 00:B72D

Return to the transfer wait.

```asm
; Source    M   X   Instruction       Interpretation
00:B72D  16   8   PLY               ; Restore byte Y, then byte X.
00:B72E  16   8   PLX
00:B72F  16   8   RTS
```

### 00:81A3

Install a word entry pointer and state for a new task.

```asm
; Source    M   X   Instruction       Interpretation
00:81A3  16   8   PHP
00:81A4  16   8   REP #$20
00:81A6  16   8   STA $32,X         ; Write the entry at descriptor offset two.
00:81A8  16   8   LDA #$0101
00:81AB  16   8   STA $30,X         ; Write status one and counter one.
00:81AD  16   8   PLP               ; Restore the supplied widths.
```

### 00:81AE

Return to the worker installer.

```asm
; Source    M   X   Instruction       Interpretation
00:81AE  16   8   RTS               ; Return to $B725 on this path.
```

### 00:B730

Worker entry establishes D zero and publishes an output-table offset.

```asm
; Source    M   X   Instruction       Interpretation
00:B730   8   8   REP #$30          ; Widen both register groups.
00:B732  16  16   LDA #$0000
00:B735  16  16   TCD               ; Force the global direct page.
00:B736  16  16   LDA $98
00:B738  16  16   AND #$00FF        ; Mask the low selector byte.
00:B73B  16  16   STA $00
00:B73D  16  16   ASL A
00:B73E  16  16   TAX               ; First index equals twice the selector.
00:B73F  16  16   ASL A
00:B740  16  16   ADC $98           ; The full word at $98 is added when constructing the second index.
00:B742  16  16   TAY
00:B743  16  16   LDA $F9
00:B745  16  16   STA $7F8000,X     ; Publish the word at D+$F9 in the table used by $B4AC.
00:B749  16  16   TYX
```

### 00:A54F

Separate stage-loading continuation used after several scene resets.

```asm
; Source    M   X   Instruction       Interpretation
00:A54F   8   8   JSR $DD5E         ; Prepare the stage systems.
00:A552   8   8   JSR $A1C9         ; Enter the stage and checkpoint loader with the caller-selected pair.
00:A555   8   8   LDA #$04
00:A557   8   8   STA $1F23         ; Set the two adjacent control bytes to four.
00:A55A   8   8   STA $1F22
00:A55D   8   8   JSR $8162         ; Yield before adjusting the camera.
00:A560   8   8   REP #$20
00:A562  16   8   LDA $1E60
00:A565  16   8   STA $D6           ; Save the prior camera Y word.
00:A567  16   8   SEC
00:A568  16   8   SBC #$0100
00:A56B  16   8   STA $1E60         ; Move camera Y up $100.
00:A56E  16   8   SEC
00:A56F  16   8   SBC #$0020
00:A572  16   8   STA $1E7C         ; Store the additional $20 margin.
00:A575  16   8   SEP #$20
00:A577   8   8   RTS               ; Return to the route that requested the load.
```

### 00:9140

Stage zero checkpoint five is selected only after the reset.

```asm
; Source    M   X   Instruction       Interpretation
00:9140   8   8   LDA #$02
00:9142   8   8   STA $3A           ; Set route step two.
00:9144   8   8   STZ $3B           ; Clear the nested step.
00:9146   8   8   JSR $A52B         ; Reset before writing either selector.
00:9149   8   8   STZ $1FAE         ; Select stage zero.
00:914C   8   8   STZ $1FD1         ; Clear the equipment byte for this route.
00:914F   8   8   LDA #$05
00:9151   8   8   STA $1FB5         ; Choose checkpoint five.
00:9154   8   8   JSR $A54F         ; Call the loader continuation with the new pair.
```

### 00:91DB

The next route chooses stage zero checkpoint six.

```asm
; Source    M   X   Instruction       Interpretation
00:91DB   8   8   INC $3A           ; Increase the route step by two.
00:91DD   8   8   INC $3A
00:91DF   8   8   STZ $3B           ; Clear its nested step.
00:91E1   8   8   JSR $A52B         ; Reset with the previous pair still present.
00:91E4   8   8   STZ $1FAE         ; Select stage zero.
00:91E7   8   8   STZ $1FD1         ; Clear the same equipment byte.
00:91EA   8   8   LDA #$06
00:91EC   8   8   STA $1FB5         ; Set checkpoint six.
00:91EF   8   8   JMP $A54F         ; Tail-call the separate loader.
```

### 00:9303

Another script uses the common reset and then queues two more programs.

```asm
; Source    M   X   Instruction       Interpretation
00:9303   8   8   INC $3A           ; Advance the step by two.
00:9305   8   8   INC $3A
00:9307   8   8   JSR $A52B         ; Call the scene reset.
00:930A   8   8   LDY #$B8
00:930C   8   8   JSR $B47A         ; Queue offset $B8.
00:930F   8   8   JSR $8162         ; Yield after that list.
00:9312   8   8   LDY #$B4
00:9314   8   8   JSR $B47A         ; Queue offset $B4.
00:9317   8   8   JSR $8162         ; Yield again.
```

### 00:93A9

A separate route overwrites some defaults after the reset.

```asm
; Source    M   X   Instruction       Interpretation
00:93A9   8   8   INC $3A           ; Advance the step by two.
00:93AB   8   8   INC $3A
00:93AD   8   8   JSR $A52B         ; Call the common reset.
00:93B0   8   8   LDA #$01
00:93B2   8   8   STA $1FB5         ; Set checkpoint one.
00:93B5   8   8   LDA #$14
00:93B7   8   8   STA $00C1         ; Replace the default $17 main-screen shadow with $14.
00:93BA   8   8   STZ $00C2         ; Clear the sub-screen shadow.
```

### 00:9DB2

Countdown early return.

```asm
; Source    M   X   Instruction       Interpretation
00:9DB2   8   8   RTS               ; The nonzero branch at $9DB5 returns here.
```

### 00:9DB3

Stage completion runs the common reset twice even when the intermediate sequence is skipped.

```asm
; Source    M   X   Instruction       Interpretation
00:9DB3   8   8   DEC $D6
00:9DB5   8   8   BNE $00:9DB2      ; Return until the byte countdown reaches zero.
00:9DB7   8   8   LDA #$04
00:9DB9   8   8   STA $D3
00:9DBB   8   8   LDA #$3C
00:9DBD   8   8   STA $D6           ; Reload the delay with sixty.
00:9DBF   8   8   JSR $8641         ; Run the transition to blank.
00:9DC2   8   8   STZ $09D1
00:9DC5   8   8   JSR $A52B         ; First reset after clearing $09D1.
00:9DC8   8   8   LDA $1FD5
00:9DCB   8   8   BNE $00:9DD5      ; A nonzero bypass flag skips the intermediate routine only.
00:9DCD   8   8   LDA $1FAE
00:9DD0   8   8   BEQ $00:9DD5      ; Stage zero also skips that routine only.
00:9DD2   8   8   JSR $A5C5         ; Execute the intermediate route when both tests permit it.
00:9DD5   8   8   JSR $A52B         ; Reset again on every incoming branch.
00:9DD8   8   8   LDA $1FAF
00:9DDB   8   8   CMP #$05          ; Compare the retained progression byte with five.
00:9DDD   8   8   BNE $00:9DE2      ; Other values continue to the ownership check.
00:9DDF   8   8   JMP $9E36         ; Route progression five to the mode change.
```

### 00:9DE2

Progression other than five follows the ownership path.

```asm
; Source    M   X   Instruction       Interpretation
00:9DE2   8   8   JSR $A49D         ; Query the stage ownership state.
00:9DE5   8   8   TAY               ; Save the helper result in Y.
```

### 00:A5C5

Optional sequence between the two calls installs another direct page.

```asm
; Source    M   X   Instruction       Interpretation
00:A5C5   8   8   INC $09CC
00:A5C8   8   8   PEA $0D18
00:A5CB   8   8   PLD               ; Use the first actor record at $0D18.
00:A5CC   8   8   LDX $01
00:A5CE   8   8   BEQ $00:A5DF      ; Zero dispatches without the input override.
00:A5D0   8   8   CPX #$0E
00:A5D2   8   8   BEQ $00:A5DF      ; Step $0E also skips that override.
00:A5D4   8   8   LDA $00A9
00:A5D7   8   8   BIT #$D0
00:A5D9   8   8   BEQ $00:A5DF
00:A5DB   8   8   LDX #$10
00:A5DD   8   8   STX $01           ; The masked input can replace the step by $10.
00:A5DF   8   8   LDX $01
00:A5E1   8   8   JSR ($A60A,X)     ; Call a routine using the even byte displacement in +$01.
```

### 00:A5E4

While the completion byte remains zero, run the scene updates then retry.

```asm
; Source    M   X   Instruction       Interpretation
00:A5E4   8   8   SEP #$20
00:A5E6   8   8   LDA $34
00:A5E8   8   8   BNE $00:A605      ; Nonzero +$34 ends this sequence.
00:A5EA   8   8   JSR $DB9F         ; Scan player weapon records.
00:A5ED   8   8   JSR $DB07         ; Scan small effect records.
00:A5F0   8   8   JSR $DA7F         ; Run the next entity pool.
00:A5F3   8   8   JSR $DC06         ; Run the next short-record pool.
00:A5F6   8   8   STZ $1F1E
00:A5F9   8   8   PEA $0000
00:A5FC   8   8   PLD               ; Reset D to zero.
00:A5FD   8   8   JSR $DD59         ; Finish the common update.
00:A600   8   8   JSR $AA6B         ; Run the sequence helper.
00:A603   8   8   BRA $00:A5C5      ; Repeat the temporary scene.
```

### 00:A605

Restore D before the second common reset.

```asm
; Source    M   X   Instruction       Interpretation
00:A605   8   8   PEA $0000
00:A608   8   8   PLD               ; Install D zero on exit.
00:A609   8   8   RTS               ; Return to the unconditional reset at $9DD5.
```

### 00:9E36

Progression five enters the alternate path.

```asm
; Source    M   X   Instruction       Interpretation
00:9E36   8   8   LDA #$06
00:9E38   8   8   STA $D1           ; Set mode six.
00:9E3A   8   8   STZ $D2           ; Reset the subordinate state bytes through $D5.
00:9E3C   8   8   STZ $D3
00:9E3E   8   8   STZ $D4
00:9E40   8   8   STZ $D5
00:9E42   8   8   LDA #$01
00:9E44   8   8   STA $1FB3         ; Set the route flag to one.
00:9E47   8   8   RTS
```

### 00:9E48

An additional caller changes progression only after the reset.

```asm
; Source    M   X   Instruction       Interpretation
00:9E48   8   8   JSR $A52B         ; Reset the scene.
00:9E4B   8   8   STZ $1FAF         ; Clear progression.
00:9E4E   8   8   STZ $1FB3         ; Clear the route flag.
00:9E51   8   8   LDA #$0A
00:9E53   8   8   STA $D3           ; Set step ten.
00:9E55   8   8   LDA #$B4
00:9E57   8   8   STA $D6           ; Set delay $B4.
```

### 00:9EDE

A negative $1F36 enters the intervening screen after reset.

```asm
; Source    M   X   Instruction       Interpretation
00:9EDE   8   8   LDA $1F36
00:9EE1   8   8   BPL $00:9F1A      ; Nonnegative bypasses this route.
00:9EE3   8   8   LDY #$02
00:9EE5   8   8   JSR $8561         ; Queue a control request with Y two.
00:9EE8   8   8   JSR $8641         ; Complete the transition to blank.
00:9EEB   8   8   STZ $09D1
00:9EEE   8   8   JSR $A52B         ; Reset before the intervening screen.
00:9EF1   8   8   JSR $EEEE         ; Call its direct-page dispatcher.
00:9EF4   8   8   STZ $D1           ; Clear the mode bytes on return.
00:9EF6   8   8   STZ $D2
00:9EF8   8   8   RTS
```

### 00:9F1A

Skip path from $9EE1.

```asm
; Source    M   X   Instruction       Interpretation
00:9F1A   8   8   RTS               ; Return without resetting.
```

### 00:9F02

Select stage $03 checkpoint $04 before scene reset.

```asm
; Source    M   X   Instruction       Interpretation
00:9F02   8   8   LDA #$03          ; Set the stage before the reset.
00:9F04   8   8   STA $1FAE
00:9F07   8   8   LDA #$04
00:9F09   8   8   STA $1FB5         ; Store checkpoint $04.
00:9F0C   8   8   JSR $A52B         ; Clear work records without disturbing this pair.
00:9F0F   8   8   LDY #$0A
00:9F11   8   8   JSR $B47A         ; Queue the extra program at offset $0A.
00:9F14   8   8   JSR $8162         ; Yield after queuing.
00:9F17   8   8   JMP $A54F         ; Tail-call the stage loader with the retained selectors.
```

### 00:A578

Select stage $00 checkpoint $03 before scene reset.

```asm
; Source    M   X   Instruction       Interpretation
00:A578   8   8   STZ $1FAE         ; Set the stage before the reset.
00:A57B   8   8   LDA #$03
00:A57D   8   8   STA $1FB5         ; Store checkpoint $03.
00:A580   8   8   JSR $A52B         ; Clear work records without disturbing this pair.
00:A583   8   8   LDY #$0A
00:A585   8   8   JSR $B47A         ; Queue the extra program at offset $0A.
00:A588   8   8   JSR $8162         ; Yield after queuing.
00:A58B   8   8   JMP $A54F         ; Tail-call the stage loader with the retained selectors.
```

### 00:A58E

Select stage $0C checkpoint $07 before scene reset.

```asm
; Source    M   X   Instruction       Interpretation
00:A58E   8   8   LDA #$0C          ; Set the stage before the reset.
00:A590   8   8   STA $1FAE
00:A593   8   8   LDA #$07
00:A595   8   8   STA $1FB5         ; Store checkpoint $07.
00:A598   8   8   JSR $A52B         ; Clear work records without disturbing this pair.
00:A59B   8   8   LDY #$0A
00:A59D   8   8   JSR $B47A         ; Queue the extra program at offset $0A.
00:A5A0   8   8   JSR $8162         ; Yield after queuing.
00:A5A3   8   8   JMP $A54F         ; Tail-call the stage loader with the retained selectors.
```

### 00:AB85

Select the branch containing three further reset sites.

```asm
; Source    M   X   Instruction       Interpretation
00:AB85   8   8   SEP #$30          ; Establish byte mode explicitly.
00:AB87   8   8   LDX $D2
00:AB89   8   8   JMP ($AB8C,X)     ; Dispatch by the byte offset at D+$D2.
```

### 00:AB90

First branch dispatch.

```asm
; Source    M   X   Instruction       Interpretation
00:AB90   8   8   LDX $D3
00:AB92   8   8   JMP ($AB95,X)     ; Step zero selects $AB9B.
```

### 00:AB9B

First stage zero checkpoint four route, followed by three distinct program loads.

```asm
; Source    M   X   Instruction       Interpretation
00:AB9B   8   8   JSR $A52B         ; Reset first.
00:AB9E   8   8   STZ $1FAE         ; Set stage zero.
00:ABA1   8   8   LDA #$04
00:ABA3   8   8   STA $1FB5         ; Set checkpoint four.
00:ABA6   8   8   LDY #$BE
00:ABA8   8   8   JSR $B47A         ; Queue program $BE.
00:ABAB   8   8   JSR $8162         ; Yield.
00:ABAE   8   8   LDY #$BA
00:ABB0   8   8   JSR $B47A         ; Queue program $BA.
00:ABB3   8   8   JSR $8162         ; Yield.
00:ABB6   8   8   LDY #$BC
00:ABB8   8   8   JSR $B47A         ; Queue program $BC.
00:ABBB   8   8   JSR $8162         ; Yield.
00:ABBE   8   8   LDA #$04
00:ABC0   8   8   STA $1F23
00:ABC3   8   8   STA $1F22
00:ABC6   8   8   STZ $1FAF         ; Clear progression.
00:ABC9   8   8   LDY #$AC
00:ABCB   8   8   JSL $01805B       ; Issue the $AC control request.
00:ABCF   8   8   LDY #$0E
00:ABD1   8   8   JSL $01805B       ; Issue the $0E control request.
00:ABD5   8   8   INC $D3           ; Advance the step by two.
00:ABD7   8   8   INC $D3
00:ABD9   8   8   STZ $D4           ; Clear its nested step.
00:ABDB   8   8   JSR $8162         ; Suspend before continuing the route.
```

### 00:ADA7

Second branch dispatch.

```asm
; Source    M   X   Instruction       Interpretation
00:ADA7   8   8   LDX $D3
00:ADA9   8   8   JMP ($ADAC,X)     ; The first and last targets contain reset routes.
```

### 00:ADB2

Run the second initialization only when its nested step is zero.

```asm
; Source    M   X   Instruction       Interpretation
00:ADB2   8   8   LDX $D4
00:ADB4   8   8   BEQ $00:ADB9      ; A zero byte enters the reset.
00:ADB6   8   8   JMP $AE4D         ; Other values jump past this initialization.
```

### 00:ADB9

Second stage zero checkpoint four route.

```asm
; Source    M   X   Instruction       Interpretation
00:ADB9   8   8   JSR $A52B         ; Reset before setting selectors.
00:ADBC   8   8   STZ $1FAE         ; Select stage zero.
00:ADBF   8   8   LDA #$04
00:ADC1   8   8   STA $1FB5         ; Select checkpoint four.
00:ADC4   8   8   LDY #$04
00:ADC6   8   8   JSR $B47A         ; Queue offset four.
00:ADC9   8   8   JSR $8162         ; Synchronize the task.
00:ADCC   8   8   JSR $B11D         ; Enter the next setup routine.
00:ADCF   8   8   STZ $1FAF         ; Clear progression.
00:ADD2   8   8   LDY #$0E
00:ADD4   8   8   JSL $01805B       ; Issue a separate control request.
00:ADD8   8   8   INC $D4           ; Increment the nested step to prevent repeating the reset.
00:ADDA   8   8   LDA #$02
00:ADDC   8   8   STA $1FB3         ; Set the route flag to two.
00:ADDF   8   8   JSR $8162         ; Yield after the change.
```

### 00:B071

Late script branch.

```asm
; Source    M   X   Instruction       Interpretation
00:B071   8   8   LDX $D4
00:B073   8   8   JMP ($B076,X)     ; Dispatch on the nested step.
```

### 00:B07C

Late script step zero resets before changing the control bytes.

```asm
; Source    M   X   Instruction       Interpretation
00:B07C   8   8   JSR $A52B         ; Reset the scene.
00:B07F   8   8   LDA #$04
00:B081   8   8   STA $1F22         ; Set $1F22 and $1F23 to four.
00:B084   8   8   STA $1F23
00:B087   8   8   LDA #$06
00:B089   8   8   STA $1F21         ; Set $1F21 to six.
00:B08C   8   8   LDY #$2C
00:B08E   8   8   JSR $B47A         ; Queue program $2C.
00:B091   8   8   JSR $8162         ; Suspend.
```

### 00:BF17

Additional route explicitly switches D to zero before invoking the reset.

```asm
; Source    M   X   Instruction       Interpretation
00:BF17   8   8   INC $00
00:BF19   8   8   INC $0D58         ; Increment $0D58 before the clear range overwrites that address.
00:BF1C   8   8   PHD               ; Save incoming D.
00:BF1D   8   8   PEA $0000
00:BF20   8   8   PLD               ; Install direct page zero.
00:BF21   8   8   JSR $A52B         ; Invoke the reset with global direct-page addresses.
00:BF24   8   8   LDA #$04
00:BF26   8   8   STA $1F22         ; Reinitialize three adjacent bytes inside the cleared area.
00:BF29   8   8   STA $1F23
00:BF2C   8   8   STA $1F21
00:BF2F   8   8   STA $09FF         ; Write four into the cleared player record.
```

### 00:ED42

One screen dispatcher enters with the screen record as D.

```asm
; Source    M   X   Instruction       Interpretation
00:ED42   8   8   PHP
00:ED43   8   8   PHD
00:ED44   8   8   SEP #$30          ; Both register groups have byte width.
00:ED46   8   8   PEA $1E58
00:ED49   8   8   PLD               ; Set D to $1E58.
00:ED4A   8   8   LDX $01
00:ED4C   8   8   JSR ($ED7E,X)     ; Index the handler table by the record state.
```

### 00:EE9C

First screen dismissal temporarily swaps D for the transition, then calls reset after restoring it.

```asm
; Source    M   X   Instruction       Interpretation
00:EE9C   8   8   LDY #$04
00:EE9E   8   8   JSR $8561         ; Issue a request with parameter four.
00:EEA1   8   8   PHD               ; Save the screen base.
00:EEA2   8   8   PEA $0000
00:EEA5   8   8   PLD               ; Use D zero for the transition.
00:EEA6   8   8   JSR $8641         ; Run the transition helper.
00:EEA9   8   8   LDA #$07
00:EEAB   8   8   TSB $00A3         ; Set the three low bits at absolute $00A3.
00:EEAE   8   8   JSR $8162         ; Yield while D is zero.
00:EEB1   8   8   PLD               ; Restore the screen base.
00:EEB2   8   8   JSR $A52B         ; Call the reset with D=$1E58 on this dispatch path.
00:EEB5   8   8   LDA #$00
00:EEB7   8   8   STA $7FCFE0       ; The continuation clears $7F:CFE0 if this call returns.
00:EEBB   8   8   RTS
```

### 00:EEEE

The second screen dispatcher saves status and direct page.

```asm
; Source    M   X   Instruction       Interpretation
00:EEEE   8   8   PHP
00:EEEF   8   8   PHD
00:EEF0   8   8   SEP #$30          ; Establish byte mode.
00:EEF2   8   8   PEA $1E58
00:EEF5   8   8   PLD               ; Set D to $1E58.
00:EEF6   8   8   LDX $01
00:EEF8   8   8   JSR ($EF1F,X)     ; State six selects the dismissal at $EFA7.
```

### 00:EEFB

Test the active byte after the selected screen step returns.

```asm
; Source    M   X   Instruction       Interpretation
00:EEFB   8   8   LDA $00
00:EEFD   8   8   BEQ $00:EF12      ; Zero branches to finalization.
00:EEFF   8   8   PEA $0000
00:EF02   8   8   PLD               ; Use direct page zero for the updates.
00:EF03   8   8   JSL $00F322       ; Update the first screen component.
00:EF07   8   8   JSR $F3E4         ; Update the second component.
00:EF0A   8   8   JSR $DD59         ; Run the common update.
00:EF0D   8   8   JSR $8162         ; Yield before looping.
00:EF10   8   8   BRA $00:EEF0      ; Reinstall the screen direct page.
```

### 00:EF12

Screen exit after a cleared activity byte.

```asm
; Source    M   X   Instruction       Interpretation
00:EF12   8   8   PEA $0000
00:EF15   8   8   PLD               ; Install D zero.
00:EF16   8   8   JSR $DD59         ; Run the common finalizer.
00:EF19   8   8   JSR $8162         ; Yield once.
00:EF1C   8   8   PLD               ; Restore the outer direct page.
00:EF1D   8   8   PLP               ; Restore original widths.
```

### 00:EF1E

Return to the route caller.

```asm
; Source    M   X   Instruction       Interpretation
00:EF1E   8   8   RTS               ; The route at $9EF1 next clears the mode bytes.
```

### 00:EF94

Accept either of two input masks to select dismissal.

```asm
; Source    M   X   Instruction       Interpretation
00:EF94   8   8   LDA $00A9
00:EF97   8   8   AND #$D0
00:EF99   8   8   BNE $00:EFA2      ; A nonzero $D0 mask selects dismissal.
00:EF9B   8   8   LDA $00A8
00:EF9E   8   8   AND #$C0
00:EFA0   8   8   BEQ $00:EFA6      ; If neither mask matches, keep waiting.
00:EFA2   8   8   LDA #$06
00:EFA4   8   8   STA $01           ; Set the state byte to six for the next iteration.
00:EFA6   8   8   RTS
```

### 00:EFA7

Second dismissal restores D before clearing the record and invoking reset.

```asm
; Source    M   X   Instruction       Interpretation
00:EFA7   8   8   LDY #$04
00:EFA9   8   8   JSR $8561         ; Submit the control request with Y four.
00:EFAC   8   8   PHD               ; Save D after the request helper.
00:EFAD   8   8   PEA $0000
00:EFB0   8   8   PLD               ; Use direct page zero for the transition.
00:EFB1   8   8   JSR $8641         ; Complete the transition.
00:EFB4   8   8   LDA #$07
00:EFB6   8   8   TSB $00A3         ; Set the low three bits of absolute $00A3.
00:EFB9   8   8   JSR $8162         ; Yield with D zero.
00:EFBC   8   8   PLD               ; Recover the screen base from the stack.
00:EFBD   8   8   STZ $00           ; Clear the active byte and three state bytes.
00:EFBF   8   8   STZ $01
00:EFC1   8   8   STZ $02
00:EFC3   8   8   STZ $03
00:EFC5   8   8   JSR $A52B         ; Invoke reset after restoring D=$1E58. The reset itself contains no initial TCD or PLD.
00:EFC8   8   8   RTS               ; Return to the activity test if the scheduler resumes this continuation.
```

### 00:8561

Screen request entry keeps D unchanged.

```asm
; Source    M   X   Instruction       Interpretation
00:8561   8   8   SEP #$30          ; Narrow both register groups.
00:8563   8   8   LDA #$F6
00:8565   8   8   BRA $00:857D      ; Branch to the shared command writer.
```

### 00:857D

The request uses absolute operands throughout and leaves D alone.

```asm
; Source    M   X   Instruction       Interpretation
00:857D   8   8   LDX $09D3         ; Read the byte cursor.
00:8580   8   8   STA $09A2,X       ; Store the request byte.
00:8583   8   8   TYA
00:8584   8   8   STA $09A3,X       ; Store the supplied parameter.
00:8587   8   8   INX
00:8588   8   8   INX
00:8589   8   8   TXA
00:858A   8   8   AND #$1E          ; Keep the even low five-bit displacement.
00:858C   8   8   STA $09D3         ; Save the next cursor.
00:858F   8   8   RTS
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `docs/parity/native-code/x3-calls.md`
- `tools/parity/native_notes/x3-stage-route.json`
- `tools/parity/native_notes/x3-boot-scheduler.json`
- `tools/parity/native_notes/x3-additional-checkpoints-00.json`
- `tools/parity/native_notes/x3-additional-checkpoints-12.json`

## Open questions

- On the $EEB2 and $EFC5 paths PLD restores $1E58 before the call. No instruction before the first yield forces D to zero. The absolute sweep clears $1EF8, which would be D+$A0, and the scheduler save then targets $1E88 and $1E8C for X zero. These differ from the ordinary global task fields. Resumption with this D and any interrupt-side repair remain unverified.
- For normal D zero, each of the two unconditional yields uses countdown one. The transfer group adds at least one wait. Scheduling and worker completion prevent an exact elapsed-time claim. No caller shown uses an A result. Carry follows the successful list sentinel and saved status on that path.
- This review follows request setup and queue structures. The underlying transferred contents, processing algorithms and on-screen output were not reconstructed.
