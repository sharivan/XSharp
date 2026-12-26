# X3 — Direct-page preserving yield during the optional stage weapon sequence

Static X3 USA SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. All three supplied calls and a fourth at $80:A600 are short JSRs to $AA6B. The wrapper preserves D across the scheduler by temporarily selecting page zero. The saved stack restores X, Y, M/X and carry. The final PLD sets N and Z from D. A contains the saved stack word on the traced resume path. At $A958 the caller uses M16/X8 and subtracts four only after each resume. If $00B7 retains its $0100 seed and no other writer intervenes, there are 64 suspensions here plus two M8/X8 suspensions bracketing $AA7B. The outer input test and object passes do not run again between those 66 yields. At $A600 D is already zero and the next resume restarts the outer loop. For stages 1 through 8 the setup directory at $06:9C6D, ownership bits at $06:892C and offsets at $06:BCBA independently agree with XSharp NativeStageExitRules slots 2,7,6,1,3,4,8,5. FrameAdmission.cs distinguishes held updates from video samples. This static comparison establishes slot agreement only.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Task at $0030+X, stride $10 | +$00 | 1 | Status 01 starts, 02 waits and 03 runs. A selected retirement clears both this byte and its countdown. | `80:810D`, `80:8140`, `80:814F`, `80:817A`, `80:81C9` |
| Task at $0030+X, stride $10 | +$01 | 1 | Delay decremented only in an ordinary waiting slot. $0102 seeds a single pass. Offset $60 has a separate rule. | `80:8117`, `80:8137`, `80:8169`, `80:817A` |
| Task at $0030+X, stride $10 | +$02 | 2 | Program-bank entry word installed during registration. Read only on the cold start path. | `00:81A6`, `80:8148` |
| Task at $0030+X, stride $10 | +$04 | 2 | Suspended S. Restoring this stack recovers P, Y, X, the pending short returns and saved D. | `80:817C`, `80:817D`, `80:8153`, `80:8155` |
| Task at $0030+X, stride $10 | +$06 | 2 | Initial stack top, distinct from suspended S. | `80:8142`, `80:8145`, `80:8147` |
| Low WRAM | $00A0 | 1 | Current descriptor displacement saved on start and resume. The wrapper selects D zero so the scheduler reads this byte. | `80:813C`, `80:814B`, `80:8178` |
| Low WRAM | $09CE | 1 | Nonzero admits a scheduler pass. The conditional variant at $8187 tests bit 7 instead. | `80:8103`, `80:812E`, `80:8189` |
| Low WRAM | $09CB | 1 | Admitted scheduler passes, distinct from outer script visits. | `80:8108` |
| Low WRAM | $09CC | 1 | Incremented at the outer script head. The nested scroll resumes below this point. | `80:A5C5` |
| Low WRAM | $00A9 | 1 | Input override masked by $D0 on eligible primary states only. | `80:A5D4`, `80:A5D7` |
| Script D=$0D18 | +$01 | 1 | Even primary displacement into $A60A. Offset $0C contains the three assigned calls, $10 terminates. | `80:A5CC`, `80:A5DD`, `80:A89A`, `80:AA02` |
| Script D=$0D18 | +$02 | 1 | Inner word displacement. At 06 the state remains suspended until both player-setup waits finish. The next dispatch is 08. | `80:A8A0`, `80:A925`, `80:A97F` |
| Script D=$0D18 | +$1C | 2 | Sign bit of this script word can suppress weapon-record adjustments. | `80:AB42`, `80:AB44` |
| Script D=$0D18 | +$34 | 1 | Completion flag. Nonzero exits before the ordinary object work and fourth yield site. | `80:A5E6`, `80:A5E8`, `80:AA68` |
| Script D=$0D18 | +$35 | 1 | Local timer. Signed pretest through zero at offsets 02 and 06 differs from the post-decrement zero tests at offsets 04, 0A and 0E. | `80:A8D6`, `80:A904`, `80:A92A`, `80:A9AC`, `80:A9FC` |
| Script D=$0D18 | +$36 | 1 | Two-iteration counter after the player reaches the Y threshold. | `80:A9A5`, `80:A9D2`, `80:A9D4` |
| Script D=$0D18 | +$37 | 1 | Saved stage at $0D4F. Restored at exit and used to select a subsequent request. | `80:A6A2`, `80:AA7D`, `80:A9E0`, `80:AA5B` |
| Script D=$0D18 | +$40 | 1 | $0D58 is the helper's base before readiness. Player setup reuses this byte as the stage lookup index. | `07:B443`, `07:B5ED`, `80:AA7F`, `80:AAAD` |
| Low WRAM | $08A7 | 1 | Readiness byte incremented by the helper. Any nonzero result allows the inner wait to start. | `07:B5E8`, `80:A93C`, `80:A93F` |
| Low WRAM | $00B7 | 2 | Scroll word seeded to $0100. Nested loop subtracts four and tests the whole word. Exit scroll tests only its low byte. | `80:A6E2`, `80:A95B`, `80:A962`, `80:A965`, `80:AA23` |
| Low WRAM | $00B9 | 2 | Second scroll word. Phase 04 performs 64 decrements of four. The later exit arm conditionally steps it. | `80:A6E5`, `80:A8FF`, `80:AA2F` |
| Low WRAM | $1FE1 | 1 | Bit 1 is set before the first byte-width wait. Other bits are preserved. | `80:A96B` |
| Low WRAM | $1FAE | 1 | Stage. Saved before $10 substitution, changed to 01 for player work and restored from script +37 at exit. | `80:A69F`, `80:A6A7`, `80:AA83`, `80:AB0E`, `80:AA5D` |
| Low WRAM | $1FD5 | 1 | Optional sequence bypass, set on stage zero, ineligible stages and already-owned slot masks. | `80:9A4B`, `80:9A55`, `80:9A6B`, `80:9DC8` |
| Player D=$09D8 | +$33 | 1 | Even selection from $06:9C6D[stage]+2. Used for the indexed high-byte store and separate service requests. | `80:AAB0`, `80:AAB5`, `80:AABD`, `80:AAD1`, `80:AAE1` |
| Low WRAM | $1FBC | 1 | First high byte of eight weapon words, stride two. The stage selection writes $FF at $1FBA+selection. The ownership scan tests bit 6. | `80:AABA`, `80:A4A5`, `80:A4A8` |
| Low WRAM | $1F46 | 1 | Request saved before registering descriptor $30. The initial call uses $82 and the repeat uses $82 plus stage. | `80:A977`, `80:A9E3`, `00:E981` |
| Weapon at X, stride $40 | +$20 | 2 | Word cleared on the admitted Y threshold branch in the script-specific scan. | `80:AB66` |
| Weapon at X, stride $40 | +$2B | 1 | Contact byte ORed with $04 on that same branch. | `80:AB6B`, `80:AB6E`, `80:AB70` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:A60A` | `1C A6` | `80` | `80:A61C` | `80:A5E1` | Displacement $00. Initialize and save the stage. |
| `80:A60C` | `35 A7` | `80` | `80:A735` | `80:A5E1` | Displacement $02. First counter. |
| `80:A60E` | `AE A7` | `80` | `80:A7AE` | `80:A5E1` | Displacement $04. Transition. |
| `80:A610` | `4A A8` | `80` | `80:A84A` | `80:A5E1` | Displacement $06. Signed countdown. |
| `80:A612` | `65 A8` | `80` | `80:A865` | `80:A5E1` | Displacement $08. Set next routine. |
| `80:A614` | `6C A8` | `80` | `80:A86C` | `80:A5E1` | Displacement $0A. Wait before the nested sequence. |
| `80:A616` | `A0 A8` | `80` | `80:A8A0` | `80:A5E1` | Displacement $0C. Dispatch the inner sequence. |
| `80:A618` | `17 AA` | `80` | `80:AA17` | `80:A5E1` | Displacement $0E. Exit scroll. |
| `80:A61A` | `42 AA` | `80` | `80:AA42` | `80:A5E1` | Displacement $10. Set the completion flag. |
| `80:A871` | `77 A8` | `80` | `80:A877` | `80:A86E` | Displacement $00. First substate. |
| `80:A873` | `89 A8` | `80` | `80:A889` | `80:A86E` | Displacement $02. Start the delay. |
| `80:A875` | `94 A8` | `80` | `80:A894` | `80:A86E` | Displacement $04. Wait for expiry. |
| `80:A8A5` | `B5 A8` | `80` | `80:A8B5` | `80:A8A2` | Displacement $00. Initialize a countdown. |
| `80:A8A7` | `D4 A8` | `80` | `80:A8D4` | `80:A8A2` | Displacement $02. Wait for negative. |
| `80:A8A9` | `F6 A8` | `80` | `80:A8F6` | `80:A8A2` | Displacement $04. Step $00B9. |
| `80:A8AB` | `28 A9` | `80` | `80:A928` | `80:A8A2` | Displacement $06. Check readiness and suspend inside this handler. |
| `80:A8AD` | `82 A9` | `80` | `80:A982` | `80:A8A2` | Displacement $08. Advance the player. |
| `80:A8AF` | `AC A9` | `80` | `80:A9AC` | `80:A8A2` | Displacement $0A. Timed flag. |
| `80:A8B1` | `C0 A9` | `80` | `80:A9C0` | `80:A8A2` | Displacement $0C. Check the count or timeout. |
| `80:A8B3` | `FC A9` | `80` | `80:A9FC` | `80:A8A2` | Displacement $0E. Finish the sequence. |
| `80:AAB1` | `6D 9C` | `06` | `06:9C6D` | `80:AAB0` | Stage-indexed byte offsets. Add two to obtain the player selection. |
| `80:9A5E` | `1D 89` | `06` | `06:891D` | `80:9A5D` | Stage eligibility bytes. |
| `80:9A69` | `2C 89` | `06` | `06:892C` | `80:9A68` | Per-stage bit in the packed ownership mask. |
| `07:B450` | `5F B4` | `07` | `07:B45F` | `07:B44B` | Displacement $00. Initial phase. |
| `07:B452` | `1F B5` | `07` | `07:B51F` | `07:B44B` | Displacement $02. Active phase. |
| `07:B454` | `DF B5` | `07` | `07:B5DF` | `07:B44B` | Displacement $04. Signal readiness. |
| `07:B456` | `1F B5` | `07` | `07:B51F` | `07:B44B` | Displacement $06. Active alias. |
| `07:B458` | `1F B5` | `07` | `07:B51F` | `07:B44B` | Displacement $08. Active alias. |
| `07:B45A` | `1F B5` | `07` | `07:B51F` | `07:B44B` | Displacement $0A. Active alias. |
| `00:B510` | `1C B5` | `80` | `80:B51C` | `80:8148` | Task word copied by $00:81A6 into $0042. Target shown using the assigned scheduler mirror. |
| `00:E9A0` | `24 E6` | `80` | `80:E624` | `80:8148` | Task word copied by $00:81A6 into $0062. Target shown using the assigned scheduler mirror. |
| `80:AA71` | `62 81` | `80` | `80:8162` | `80:AA70` | Wait one ordinary scheduler pass. |
| `80:8184` | `6E 81` | `80` | `80:816E` | `80:8183` | Program-bank call. |
| `80:81A1` | `FB 80` | `80` | `80:80FB` | `80:81A0` | Program-bank tail transfer. |
| `80:812C` | `FB 80` | `80` | `80:80FB` | `80:812B` | Program-bank tail transfer. |
| `80:813A` | `FB 80` | `80` | `80:80FB` | `80:8139` | Program-bank tail transfer. |
| `80:9DD3` | `C5 A5` | `80` | `80:A5C5` | `80:9DD2` | Program-bank call. |
| `80:9DD6` | `2B A5` | `80` | `80:A52B` | `80:9DD5` | Program-bank call. |
| `80:A5EB` | `9F DB` | `80` | `80:DB9F` | `80:A5EA` | Program-bank call. |
| `80:A5EE` | `07 DB` | `80` | `80:DB07` | `80:A5ED` | Program-bank call. |
| `80:A5F1` | `7F DA` | `80` | `80:DA7F` | `80:A5F0` | Program-bank call. |
| `80:A5F4` | `06 DC` | `80` | `80:DC06` | `80:A5F3` | Program-bank call. |
| `80:A5FE` | `59 DD` | `80` | `80:DD59` | `80:A5FD` | Program-bank call. |
| `80:A601` | `6B AA` | `80` | `80:AA6B` | `80:A600` | Suspend the task with D preserved at M8/X8. |
| `80:A626` | `41 88` | `80` | `80:8841` | `80:A625` | Program-bank call. |
| `80:A631` | `24 88` | `80` | `80:8824` | `80:A630` | Program-bank call. |
| `80:A634` | `F5 86` | `80` | `80:86F5` | `80:A633` | Program-bank call. |
| `80:A6AE` | `E0 B1` | `80` | `80:B1E0` | `80:A6AD` | Program-bank call. |
| `80:A6B1` | `62 81` | `80` | `80:8162` | `80:A6B0` | Wait one ordinary scheduler pass. |
| `80:A959` | `6B AA` | `80` | `80:AA6B` | `80:A958` | Suspend the task with D preserved at M16/X8. |
| `80:A96F` | `6B AA` | `80` | `80:AA6B` | `80:A96E` | Suspend the task with D preserved at M8/X8. |
| `80:A972` | `7B AA` | `80` | `80:AA7B` | `80:A971` | Configure the player between the two byte waits. |
| `80:A975` | `6B AA` | `80` | `80:AA6B` | `80:A974` | Suspend the task with D preserved at M8/X8. |
| `80:A983` | `12 AB` | `80` | `80:AB12` | `80:A982` | Advance the scripted player and inspect weapon records. |
| `80:A9BE` | `12 AB` | `80` | `80:AB12` | `80:A9BD` | Advance the scripted player and inspect weapon records. |
| `80:A9FA` | `12 AB` | `80` | `80:AB12` | `80:A9F9` | Advance the scripted player and inspect weapon records. |
| `80:AA15` | `12 AB` | `80` | `80:AB12` | `80:AA14` | Advance the scripted player and inspect weapon records. |
| `80:AA35` | `12 AB` | `80` | `80:AB12` | `80:AA34` | Advance the scripted player and inspect weapon records. |
| `80:AA40` | `12 AB` | `80` | `80:AB12` | `80:AA3F` | Advance the scripted player and inspect weapon records. |
| `80:AA45` | `61 85` | `80` | `80:8561` | `80:AA44` | Program-bank call. |
| `80:AA4C` | `41 86` | `80` | `80:8641` | `80:AA4B` | Program-bank call. |
| `80:AA55` | `C0 81` | `80` | `80:81C0` | `80:AA54` | Program-bank call. |
| `80:AB31` | `34 AB` | `80` | `80:AB34` | `80:AB30` | Program-bank call. |
| `80:9A63` | `9D A4` | `80` | `80:A49D` | `80:9A62` | Program-bank call. |
| `00:B500` | `03 B5` | `00` | `00:B503` | `00:B4FF` | Program-bank call. |
| `00:B515` | `A3 81` | `00` | `00:81A3` | `00:B514` | Register the selected task. |
| `00:E9A3` | `A3 81` | `00` | `00:81A3` | `00:E9A2` | Register the selected task. |
| `80:DD5A` | `A0 8D 03` | encoded | `03:8DA0` | `80:DD59` | Long call using the bank encoded in the instruction. |
| `80:A90B` | `00 80 01` | encoded | `01:8000` | `80:A90A` | Long call using the bank encoded in the instruction. |
| `80:A939` | `40 B4 07` | encoded | `07:B440` | `80:A938` | Long call using the bank encoded in the instruction. |
| `80:A952` | `FF B4 00` | encoded | `00:B4FF` | `80:A951` | Long call using the bank encoded in the instruction. |
| `80:A97A` | `7B E9 00` | encoded | `00:E97B` | `80:A979` | Long call using the bank encoded in the instruction. |
| `80:AA98` | `00 80 04` | encoded | `04:8000` | `80:AA97` | Long call using the bank encoded in the instruction. |
| `80:AAC4` | `2F 87 00` | encoded | `00:872F` | `80:AAC3` | Long call using the bank encoded in the instruction. |
| `80:AAD8` | `4A 80 01` | encoded | `01:804A` | `80:AAD7` | Long call using the bank encoded in the instruction. |
| `80:AAEB` | `5B 80 01` | encoded | `01:805B` | `80:AAEA` | Long call using the bank encoded in the instruction. |
| `80:A9EA` | `7B E9 00` | encoded | `00:E97B` | `80:A9E9` | Long call using the bank encoded in the instruction. |
| `80:AA11` | `D6 D2 04` | encoded | `04:D2D6` | `80:AA10` | Long call using the bank encoded in the instruction. |
| `80:AB22` | `00 80 04` | encoded | `04:8000` | `80:AB21` | Long call using the bank encoded in the instruction. |
| `07:B5E0` | `E7 DA 02` | encoded | `02:DAE7` | `07:B5DF` | Long call using the bank encoded in the instruction. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:AA6B

Suspend one ordinary task pass while retaining the caller's direct page.

```asm
; Source    M   X   Instruction       Interpretation
80:AA6B  16   8   PHD               ; PHD saves the 16-bit D value. M16/X8 shown for $A958. The same bytes accept M8/X8 from $A600, $A96E and $A974.
80:AA6C  16   8   PEA $0000         ; Push the literal word zero without touching A.
80:AA6F  16   8   PLD               ; PLD gives the scheduler D=0 and sets Z.
80:AA70  16   8   JSR $8162         ; Enter the one-count path. Return occurs only after the task resumes.
80:AA73  16   8   PLD               ; Restore D from this task's stack. N and Z now reflect D, independent of the countdown.
80:AA74  16   8   RTS               ; Return with caller widths and carry restored. A is scratch.
```

### 80:8162

One-count yield selected by the direct-page wrapper.

```asm
; Source    M   X   Instruction       Interpretation
80:8162  16   8   PHX               ; Save X and Y using their incoming widths. All four reviewed calls use byte indexes.
80:8163  16   8   PHY
80:8164  16   8   PHP               ; Save the caller status, including the M bit.
80:8165  16   8   REP #$20          ; Use a word for the wait descriptor regardless of incoming M.
80:8167  16   8   SEP #$10
80:8169  16   8   LDA #$0102        ; $0102 stores status 02 then countdown 01.
80:816C  16   8   BRA $80:8178      ; Skip the variable-delay entry.
```

### 80:816E

Adjacent variable-delay entry for comparison.

```asm
; Source    M   X   Instruction       Interpretation
80:816E   8   8   PHX               ; Same save order as $8162.
80:816F   8   8   PHY
80:8170   8   8   PHP
80:8171   8   8   SEP #$30
80:8173   8   8   XBA               ; Move incoming low A to the high byte.
80:8174   8   8   LDA #$02          ; Set the low byte to waiting status 02.
80:8176   8   8   REP #$20          ; Use the combined word. Initial zero takes 256 decrements in an ordinary slot.
```

### 80:8178

Commit the wait, preserving the task stack.

```asm
; Source    M   X   Instruction       Interpretation
80:8178  16   8   LDX $A0           ; $A0 is the current descriptor offset relative to D=0.
80:817A  16   8   STA $30,X         ; Save status and delay together.
80:817C  16   8   TSC               ; Read S after saving X, Y and P.
80:817D  16   8   STA $34,X         ; Save the stack position, including the pending short returns and saved D.
80:817F  16   8   SEP #$30
80:8181   8   8   BRA $80:811B      ; Advance from this descriptor. No immediate RTS.
```

### 80:8183

Long-call adapter to the variable path.

```asm
; Source    M   X   Instruction       Interpretation
80:8183   8   8   JSR $816E         ; No direct-page setup here.
80:8186   8   8   RTL               ; Long return after resumption.
```

### 80:8187

Conditional variant with a gate test.

```asm
; Source    M   X   Instruction       Interpretation
80:8187   8   8   SEP #$20          ; Force byte A even on the immediate return.
80:8189   8   8   BIT $09CE
80:818C   8   8   BMI $80:818F      ; Only bit 7 set at $09CE takes the yield path.
80:818E   8   8   RTS               ; Return immediately if bit 7 is clear.
```

### 80:818F

Conditional yield restarts the scheduler scan.

```asm
; Source    M   X   Instruction       Interpretation
80:818F   8   8   PHX
80:8190   8   8   PHY
80:8191   8   8   PHP
80:8192   8   8   REP #$20
80:8194  16   8   SEP #$10
80:8196  16   8   LDX $A0
80:8198  16   8   LDA #$0102        ; Same one-count descriptor.
80:819B  16   8   STA $30,X
80:819D  16   8   TSC
80:819E  16   8   STA $34,X         ; Same saved-stack offset.
80:81A0  16   8   JMP $80FB         ; Restart at $80FB instead of advancing to the next descriptor.
```

### 80:80FB

Task admission, countdown and descriptor stride.

```asm
; Source    M   X   Instruction       Interpretation
80:80FB   8   8   REP #$10
80:80FD   8  16   LDX #$02FF
80:8100   8  16   TXS               ; Reset the scheduler stack.
80:8101   8  16   SEP #$30
80:8103   8   8   LDA $09CE
80:8106   8   8   BEQ $80:8103      ; Poll until a pass is admitted. This is not a guaranteed video-frame duration.
80:8108   8   8   INC $09CB         ; Count one admitted pass.
80:810B   8   8   LDX #$00
80:810D   8   8   LDA $30,X
80:810F   8   8   CMP #$01
80:8111   8   8   BEQ $80:813C      ; Status 01 starts a new task.
80:8113   8   8   CMP #$02
80:8115   8   8   BNE $80:811B      ; Only status 02 decrements a normal countdown.
80:8117   8   8   DEC $31,X
80:8119   8   8   BEQ $80:814B      ; Resume on post-decrement zero.
80:811B   8   8   TXA
80:811C   8   8   CLC
80:811D   8   8   ADC #$10          ; Advance by $10 bytes. The ordinary yield rejoins at $811B.
80:811F   8   8   TAX
80:8120   8   8   CPX #$60
80:8122   8   8   BEQ $80:812E      ; Offset $60 has its own admission rule.
80:8124   8   8   CPX #$70
80:8126   8   8   BNE $80:810D      ; Stop at exclusive offset $70.
80:8128   8   8   STZ $09CE         ; Clear the pending byte.
80:812B   8   8   JMP $80FB
```

### 80:812E

Final descriptor at offset $60.

```asm
; Source    M   X   Instruction       Interpretation
80:812E   8   8   STZ $09CE         ; Clear the pending byte before checking status.
80:8131   8   8   LDA $30,X
80:8133   8   8   CMP #$01
80:8135   8   8   BEQ $80:813C      ; One starts the task.
80:8137   8   8   BCS $80:814B      ; Unsigned higher values resume without the normal decrement.
80:8139   8   8   JMP $80FB
```

### 80:813C

Start a newly registered task.

```asm
; Source    M   X   Instruction       Interpretation
80:813C   8   8   STX $A0           ; Publish its byte offset.
80:813E   8   8   LDA #$03
80:8140   8   8   STA $30,X         ; Set running status 03.
80:8142   8   8   LDA $37,X
80:8144   8   8   XBA
80:8145   8   8   LDA $36,X
80:8147   8   8   TCS               ; Install the initial stack from +06 and +07.
80:8148   8   8   JMP ($0032,X)     ; Read the live program-bank address at $0032+X. The word is populated at registration.
```

### 80:814B

Resume a suspended task.

```asm
; Source    M   X   Instruction       Interpretation
80:814B   8   8   STX $A0
80:814D   8   8   LDA #$03
80:814F   8   8   STA $30,X         ; Mark running before the stack switch.
80:8151   8   8   REP #$30
80:8153  16  16   LDA $34,X         ; Load the saved stack word into A. No saved A is pulled later.
80:8155  16  16   TCS               ; Restore S.
80:8156  16  16   PLP               ; Restore status before pulling the indexes.
```

### 80:8157

Finish resumption on the $A958 path.

```asm
; Source    M   X   Instruction       Interpretation
80:8157  16   8   PLY               ; M16/X8 shown. The byte callers resume M8/X8 with the same instruction sizes.
80:8158  16   8   PLX
80:8159  16   8   RTS               ; This short return reaches $AA73 for the wrapper's call.
```

### 80:9DC8

Stage completion gate in the assigned bank-$80 mirror.

```asm
; Source    M   X   Instruction       Interpretation
80:9DC8   8   8   LDA $1FD5
80:9DCB   8   8   BNE $80:9DD5      ; Bypass the optional sequence when $1FD5 is set.
80:9DCD   8   8   LDA $1FAE
80:9DD0   8   8   BEQ $80:9DD5      ; Stage zero also skips it.
80:9DD2   8   8   JSR $A5C5         ; Enter the script. The earlier stage-route review labels the same ROM bytes in bank $00.
80:9DD5   8   8   JSR $A52B         ; Continue with common transition setup.
```

### 80:A5C5

Outer script pass with D=$0D18.

```asm
; Source    M   X   Instruction       Interpretation
80:A5C5   8   8   INC $09CC         ; Only a fresh outer pass increments $09CC here.
80:A5C8   8   8   PEA $0D18
80:A5CB   8   8   PLD               ; Set D to the script record.
80:A5CC   8   8   LDX $01
80:A5CE   8   8   BEQ $80:A5DF      ; Offset 00 skips the input override.
80:A5D0   8   8   CPX #$0E
80:A5D2   8   8   BEQ $80:A5DF      ; So does offset 0E.
80:A5D4   8   8   LDA $00A9
80:A5D7   8   8   BIT #$D0          ; Otherwise test any $D0 bit in the absolute input byte.
80:A5D9   8   8   BEQ $80:A5DF
80:A5DB   8   8   LDX #$10
80:A5DD   8   8   STX $01           ; Force exit displacement 10 when set.
80:A5DF   8   8   LDX $01
80:A5E1   8   8   JSR ($A60A,X)     ; Use the even primary byte directly. Return through the saved short call.
```

### 80:A5E4

Common continuation after each primary state returns.

```asm
; Source    M   X   Instruction       Interpretation
80:A5E4   8   8   SEP #$20          ; Normalize A to byte width. The $A9AB return can arrive with M16.
80:A5E6   8   8   LDA $34
80:A5E8   8   8   BNE $80:A605      ; Bypass the passes and yield when +34 is nonzero.
80:A5EA   8   8   JSR $DB9F         ; Run ordinary object passes only after control returns from the state.
80:A5ED   8   8   JSR $DB07
80:A5F0   8   8   JSR $DA7F
80:A5F3   8   8   JSR $DC06
80:A5F6   8   8   STZ $1F1E
80:A5F9   8   8   PEA $0000
80:A5FC   8   8   PLD               ; D=0 before the final service.
80:A5FD   8   8   JSR $DD59
80:A600   8   8   JSR $AA6B         ; Fourth verified call to $AA6B. Here it preserves a zero direct page.
80:A603   8   8   BRA $80:A5C5      ; Only now re-enter the input check and primary dispatch.
```

### 80:A605

Return from the script.

```asm
; Source    M   X   Instruction       Interpretation
80:A605   8   8   PEA $0000
80:A608   8   8   PLD               ; Restore D=0 for the stage route.
80:A609   8   8   RTS
```

### 80:DD59

Last service before the outer yield.

```asm
; Source    M   X   Instruction       Interpretation
80:DD59   8   8   JSL $038DA0       ; The long call uses a bank-$03 helper with saved status.
80:DD5D   8   8   RTS
```

### 80:A61C

Initialize the script with a zero direct page for the clear helpers.

```asm
; Source    M   X   Instruction       Interpretation
80:A61C   8   8   LDA #$09
80:A61E   8   8   STA $00CF
80:A621   8   8   PEA $0000
80:A624   8   8   PLD               ; Switch away from the script record.
80:A625   8   8   JSR $8841         ; The clear region includes the script and player records.
80:A628   8   8   LDA #$04
80:A62A   8   8   STA $1F22
80:A62D   8   8   STA $1F23
80:A630   8   8   JSR $8824
80:A633   8   8   JSR $86F5         ; The common setup can yield before initialization continues.
```

### 80:A69D

Preserve the stage and wait for setup.

```asm
; Source    M   X   Instruction       Interpretation
80:A69D  16  16   SEP #$30          ; Return to byte A and indexes.
80:A69F   8   8   LDA $1FAE
80:A6A2   8   8   STA $0D4F         ; $0D4F is +37 in the script.
80:A6A5   8   8   LDA #$10
80:A6A7   8   8   STA $1FAE         ; Substitute stage $10.
80:A6AA   8   8   STZ $1F18
80:A6AD   8   8   JSR $B1E0
80:A6B0   8   8   JSR $8162         ; D is already zero, so call the scheduler directly.
80:A6B3   8   8   LDA $0040
80:A6B6   8   8   BNE $80:A6B0      ; Repeat the wait while $0040 remains nonzero.
```

### 80:A6CD

Seed both scroll words.

```asm
; Source    M   X   Instruction       Interpretation
80:A6CD   8   8   PEA $0D18
80:A6D0   8   8   PLD               ; Reinstall D=$0D18.
80:A6D1   8   8   INC $00
80:A6D3   8   8   REP #$20          ; Set M16.
80:A6D5  16   8   LDA #$0080
80:A6D8  16   8   STA $05
80:A6DA  16   8   LDA #$0080
80:A6DD  16   8   STA $08
80:A6DF  16   8   LDA #$0100
80:A6E2  16   8   STA $00B7         ; Write $0100 to $00B7.
80:A6E5  16   8   STA $00B9         ; Write the same initial word to $00B9.
80:A6E8  16   8   SEP #$20
```

### 80:A865

Select the preliminary sequence.

```asm
; Source    M   X   Instruction       Interpretation
80:A865   8   8   LDA #$0A
80:A867   8   8   STA $01           ; Set primary offset $0A.
80:A869   8   8   STZ $02           ; Reset the substate.
80:A86B   8   8   RTS
```

### 80:A86C

Preliminary sequence dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:A86C   8   8   LDX $02
80:A86E   8   8   JMP ($A871,X)     ; Three words selected by +02.
```

### 80:A889

Start the byte timer.

```asm
; Source    M   X   Instruction       Interpretation
80:A889   8   8   LDA #$34
80:A88B   8   8   LDA #$1E
80:A88D   8   8   STA $35           ; Set the count to 30.
80:A88F   8   8   LDA #$04
80:A891   8   8   STA $02           ; Advance to offset 04.
80:A893   8   8   RTS
```

### 80:A894

Enter the primary $0C handler on expiry.

```asm
; Source    M   X   Instruction       Interpretation
80:A894   8   8   DEC $35
80:A896   8   8   BNE $80:A89E      ; Wait for post-decrement zero.
80:A898   8   8   LDA #$0C
80:A89A   8   8   STA $01           ; Set primary $0C.
80:A89C   8   8   STZ $02           ; Begin the new directory at zero.
80:A89E   8   8   RTS
```

### 80:A8A0

Dispatch the sequence containing all three assigned calls.

```asm
; Source    M   X   Instruction       Interpretation
80:A8A0   8   8   LDX $02
80:A8A2   8   8   JMP ($A8A5,X)     ; Use the even substate without doubling.
```

### 80:A8B5

Initialize offset 00.

```asm
; Source    M   X   Instruction       Interpretation
80:A8B5   8   8   LDA #$1F
80:A8B7   8   8   STA $35           ; Seed 31.
80:A8B9   8   8   STA $00CB
80:A8BC   8   8   STA $00CC
80:A8BF   8   8   STA $00CD
80:A8C2   8   8   STZ $00C9
80:A8C5   8   8   LDA #$81
80:A8C7   8   8   STA $00CA
80:A8CA   8   8   LDA #$17
80:A8CC   8   8   STA $00C1
80:A8CF   8   8   LDA #$02
80:A8D1   8   8   STA $02           ; Select offset 02.
80:A8D3   8   8   RTS
```

### 80:A8D4

Signed timer at offset 02.

```asm
; Source    M   X   Instruction       Interpretation
80:A8D4   8   8   LDA $35
80:A8D6   8   8   BMI $80:A8E5      ; Negative goes to setup. Zero still takes one more decrement.
80:A8D8   8   8   STA $00CB
80:A8DB   8   8   STA $00CC
80:A8DE   8   8   STA $00CD
80:A8E1   8   8   DEC A
80:A8E2   8   8   STA $35           ; The next pass after zero sees $FF.
80:A8E4   8   8   RTS
```

### 80:A8E5

Set up the first scroll.

```asm
; Source    M   X   Instruction       Interpretation
80:A8E5   8   8   STZ $00CA
80:A8E8   8   8   LDA #$72
80:A8EA   8   8   STA $09E9
80:A8ED   8   8   LDA #$40
80:A8EF   8   8   STA $35           ; Seed 64 outer updates.
80:A8F1   8   8   LDA #$04
80:A8F3   8   8   STA $02           ; Select offset 04.
80:A8F5   8   8   RTS
```

### 80:A8F6

Offset 04 advances $00B9 once per normal state call.

```asm
; Source    M   X   Instruction       Interpretation
80:A8F6   8   8   REP #$20
80:A8F8  16   8   LDA $00B9
80:A8FB  16   8   SEC
80:A8FC  16   8   SBC #$0004        ; Subtract four as a word with carry set.
80:A8FF  16   8   STA $00B9
80:A902  16   8   SEP #$20
80:A904   8   8   DEC $35
80:A906   8   8   BNE $80:A927      ; Return until the timer expires. This branch depends on DEC, not on the scroll.
80:A908   8   8   LDA #$1D
80:A90A   8   8   JSL $018000       ; Issue the external request.
80:A90E   8   8   LDA #$1F
80:A910   8   8   STA $35           ; Reset the signed byte countdown to $1F.
80:A912   8   8   STA $00CB
80:A915   8   8   STA $00CC
80:A918   8   8   STA $00CD
80:A91B   8   8   STZ $00C9
80:A91E   8   8   LDA #$3F
80:A920   8   8   STA $00CA
80:A923   8   8   LDA #$06
80:A925   8   8   STA $02           ; Select offset 06.
80:A927   8   8   RTS
```

### 80:A928

Offset 06 waits through zero.

```asm
; Source    M   X   Instruction       Interpretation
80:A928   8   8   LDA $35
80:A92A   8   8   BMI $80:A938      ; Only a negative count reaches the readiness test.
80:A92C   8   8   STA $00CB
80:A92F   8   8   STA $00CC
80:A932   8   8   STA $00CD
80:A935   8   8   DEC $35           ; Starting at $1F, 32 nonnegative visits precede that first test.
80:A937   8   8   RTS
```

### 80:A938

Readiness test before entering the nested wait.

```asm
; Source    M   X   Instruction       Interpretation
80:A938   8   8   JSL $07B440       ; The long-call helper temporarily selects D=$0D58.
80:A93C   8   8   LDA $08A7
80:A93F   8   8   BNE $80:A942      ; Nonzero $08A7 enters setup.
80:A941   8   8   RTS               ; Otherwise return to the ordinary outer pass.
```

### 80:A942

Set a request and launch another task before the first wait.

```asm
; Source    M   X   Instruction       Interpretation
80:A942   8   8   LDA #$04
80:A944   8   8   TSB $00A3         ; Set bit 2 without clearing pending bits.
80:A947   8   8   LDA #$20
80:A949   8   8   STA $00F2         ; Write request byte $20.
80:A94C   8   8   PHD               ; Save script D separately from the upcoming yield.
80:A94D   8   8   PEA $0000
80:A950   8   8   PLD               ; Use page zero for the launch.
80:A951   8   8   JSL $00B4FF       ; Explicit bank $00, even when the calling code is labeled in the $80 mirror.
80:A955   8   8   PLD               ; Restore D=$0D18.
80:A956   8   8   REP #$20          ; Select word A for the next loop.
```

### 80:A958

Wait before each four-unit subtraction.

```asm
; Source    M   X   Instruction       Interpretation
80:A958  16   8   JSR $AA6B         ; M16/X8. Suspend inside the state. The outer +01 input check is not revisited by this back edge.
80:A95B  16   8   LDA $00B7         ; Reload the entire scroll word after resumption.
80:A95E  16   8   SEC               ; Incoming carry is irrelevant.
80:A95F  16   8   SBC #$0004        ; Subtract four modulo 65536.
80:A962  16   8   STA $00B7
80:A965  16   8   BNE $80:A958      ; STA does not change Z. Repeat until the full subtraction result is zero.
80:A967  16   8   SEP #$20          ; Return to byte A before setting flags.
```

### 80:A969

Two additional single waits surround player setup.

```asm
; Source    M   X   Instruction       Interpretation
80:A969   8   8   LDA #$02
80:A96B   8   8   TSB $1FE1         ; Set bit 1 of $1FE1.
80:A96E   8   8   JSR $AA6B         ; First M8/X8 suspension.
80:A971   8   8   JSR $AA7B         ; Configure the player and return D=$0D18.
80:A974   8   8   JSR $AA6B         ; Second M8/X8 suspension.
80:A977   8   8   LDA #$82          ; Overwrite scratch A after the wait.
80:A979   8   8   JSL $00E97B       ; Start the next service with request $82.
80:A97D   8   8   LDA #$08
80:A97F   8   8   STA $02           ; Advance to substate 08 only after both suspensions.
80:A981   8   8   RTS               ; Now return to $A5E4, allowing the ordinary outer update.
```

### 80:AA7B

Configure player data between the two byte-width suspensions.

```asm
; Source    M   X   Instruction       Interpretation
80:AA7B   8   8   SEP #$20
80:AA7D   8   8   LDA $37           ; Read +37 while D=$0D18.
80:AA7F   8   8   STA $40           ; Store it at +40, absolute $0D58, the previous helper's record base.
80:AA81   8   8   LDA #$01
80:AA83   8   8   STA $1FAE         ; Use stage one temporarily.
80:AA86   8   8   STZ $1FB5
80:AA89   8   8   PEA $09D8
80:AA8C   8   8   PLD               ; Select player D=$09D8.
80:AA8D   8   8   STZ $01           ; Clear three player state bytes.
80:AA8F   8   8   STZ $02
80:AA91   8   8   STZ $03
80:AA93   8   8   LDA #$10
80:AA95   8   8   TSB $7E           ; Set bit 4.
80:AA97   8   8   JSL $048000       ; Invoke the player controller.
80:AA9B   8   8   PEA $09D8
80:AA9E   8   8   PLD               ; Restore player D explicitly.
80:AA9F   8   8   LDA #$40
80:AAA1   8   8   STA $69
80:AAA3   8   8   STZ $2F
80:AAA5   8   8   LDA #$01
80:AAA7   8   8   STA $64
80:AAA9   8   8   LDA #$10
80:AAAB   8   8   STA $27
80:AAAD   8   8   LDX $0D58         ; Load the saved stage from $0D58 into byte X.
80:AAB0   8   8   LDA $9C6D,X       ; With DB=$06 read a byte from $9C6D plus stage.
80:AAB3   8   8   INC A
80:AAB4   8   8   INC A
80:AAB5   8   8   STA $33           ; Two increments convert the table value to the even player selection.
80:AAB7   8   8   TAX
80:AAB8   8   8   LDA #$FF
80:AABA   8   8   STA $1FBA,X       ; Write $FF to $1FBA plus that selection. This is one byte.
80:AABD   8   8   LDA $33
80:AABF   8   8   CLC
80:AAC0   8   8   ADC #$3E
80:AAC2   8   8   TAY
80:AAC3   8   8   JSL $00872F       ; Pass selection plus $3E through Y.
80:AAC7   8   8   PEA $09D8
80:AACA   8   8   PLD               ; Reinstall player D.
80:AACB   8   8   LDA #$01
80:AACD   8   8   STA $67
80:AACF   8   8   LDX #$30
80:AAD1   8   8   LDA $33
80:AAD3   8   8   CLC
80:AAD4   8   8   ADC #$40
80:AAD6   8   8   TAY
80:AAD7   8   8   JSL $01804A       ; Use selection plus $40 for this separate request.
80:AADB   8   8   PEA $09D8
80:AADE   8   8   PLD               ; Reinstall player D.
```

### 80:AADF

Widen registers for the final player setup.

```asm
; Source    M   X   Instruction       Interpretation
80:AADF   8   8   REP #$31          ; REP #$31 makes M and X word-sized and clears carry.
80:AAE1  16  16   LDA $33
80:AAE3  16  16   AND #$00FF        ; Mask selection to its low byte.
80:AAE6  16  16   ADC #$0100        ; Compute $0100 plus selection.
80:AAE9  16  16   TAY
80:AAEA  16  16   JSL $01805B       ; Send the 16-bit Y request.
80:AAEE  16  16   PEA $09D8
80:AAF1  16  16   PLD
80:AAF2  16  16   LDA #$0040
80:AAF5  16  16   STA $05           ; Player X=$0040.
80:AAF7  16  16   LDA #$0000
80:AAFA  16  16   STA $08           ; Player Y=0.
80:AAFC  16  16   STZ $36
80:AAFE  16  16   STZ $38
80:AB00  16  16   STZ $3A           ; Three consecutive word clears.
80:AB02  16  16   SEP #$30          ; Restore M8/X8 before returning to the script.
```

### 80:AB04

Restore script context.

```asm
; Source    M   X   Instruction       Interpretation
80:AB04   8   8   LDA #$01
80:AB06   8   8   STA $7C
80:AB08   8   8   PEA $0D18
80:AB0B   8   8   PLD               ; D=$0D18 for the second byte-width suspension.
80:AB0C   8   8   LDA #$10
80:AB0E   8   8   STA $1FAE         ; Restore temporary stage $10.
80:AB11   8   8   RTS
```

### 80:A982

First substate after the nested suspensions.

```asm
; Source    M   X   Instruction       Interpretation
80:A982   8   8   JSR $AB12         ; Advance player and inspect weapon records.
80:A985   8   8   REP #$20
80:A987  16   8   LDA #$00A0
80:A98A  16   8   CMP $09E0
80:A98D  16   8   BCS $80:A9AB      ; BCS after $00A0 CMP player Y takes the direct return for unsigned Y at most $00A0.
80:A98F  16   8   STA $09E0         ; Otherwise clamp Y.
80:A992  16   8   LDA $09DD
80:A995  16   8   STA $09FA
80:A998  16   8   SEP #$20
80:A99A   8   8   LDA #$04
80:A99C   8   8   STA $0A03
80:A99F   8   8   LDA #$3C
80:A9A1   8   8   STA $35           ; Set a 60-pass delay.
80:A9A3   8   8   LDA #$02
80:A9A5   8   8   STA $36           ; Allow two iterations.
80:A9A7   8   8   LDA #$0A
80:A9A9   8   8   STA $02           ; Select offset 0A.
```

### 80:A9AB

Return to the outer width normalization.

```asm
; Source    M   X   Instruction       Interpretation
80:A9AB  16   8   RTS               ; M16 on the BCS path, M8 on ordinary fallthrough. The same RTS works for either.
```

### 80:A9AC

Delay then pulse a player byte.

```asm
; Source    M   X   Instruction       Interpretation
80:A9AC   8   8   DEC $35
80:A9AE   8   8   BNE $80:A9BD      ; While the timer is nonzero go straight to the player update.
80:A9B0   8   8   LDA #$40
80:A9B2   8   8   STA $0A13         ; Write $40.
80:A9B5   8   8   LDA #$96
80:A9B7   8   8   STA $35           ; Start a 150-visit timeout.
80:A9B9   8   8   LDA #$0C
80:A9BB   8   8   STA $02           ; Use the count-check phase next.
80:A9BD   8   8   JMP $AB12
```

### 80:A9C0

Wait for weapon count zero or expiry.

```asm
; Source    M   X   Instruction       Interpretation
80:A9C0   8   8   STZ $0A13
80:A9C3   8   8   LDA $0A0D
80:A9C6   8   8   BEQ $80:A9CC      ; Zero count skips the timer decrement.
80:A9C8   8   8   DEC $35
80:A9CA   8   8   BNE $80:A9F9      ; Nonzero count waits while the decremented timer remains nonzero.
80:A9CC   8   8   STZ $0A0F
80:A9CF   8   8   STZ $0A11
80:A9D2   8   8   DEC $36
80:A9D4   8   8   BNE $80:A9E0      ; The first iteration starts a separate task.
80:A9D6   8   8   LDA #$78
80:A9D8   8   8   STA $35           ; The second starts 120 passes.
80:A9DA   8   8   LDA #$0E
80:A9DC   8   8   STA $02           ; Select 0E.
80:A9DE   8   8   BRA $80:A9F9
```

### 80:A9E0

Repeat the timed phase with a stage-dependent request.

```asm
; Source    M   X   Instruction       Interpretation
80:A9E0   8   8   LDA $37
80:A9E2   8   8   CLC
80:A9E3   8   8   ADC #$82          ; This second request uses $82 plus saved stage.
80:A9E5   8   8   PEA $0000
80:A9E8   8   8   PLD               ; Call with D zero.
80:A9E9   8   8   JSL $00E97B
80:A9ED   8   8   PEA $0D18
80:A9F0   8   8   PLD               ; Restore D to the script record.
80:A9F1   8   8   LDA #$3C
80:A9F3   8   8   STA $35
80:A9F5   8   8   LDA #$0A
80:A9F7   8   8   STA $02           ; Repeat offset 0A after loading 60.
80:A9F9   8   8   JMP $AB12
```

### 80:A9FC

Finish the inner sequence.

```asm
; Source    M   X   Instruction       Interpretation
80:A9FC   8   8   DEC $35
80:A9FE   8   8   BNE $80:AA14      ; Continue player updates until expiry.
80:AA00   8   8   LDA #$0E
80:AA02   8   8   STA $01           ; Move primary offset to 0E.
80:AA04   8   8   STZ $02
80:AA06   8   8   LDA #$20
80:AA08   8   8   TSB $1F5F         ; Set bit 5 of the global flag.
80:AA0B   8   8   LDA #$04
80:AA0D   8   8   STA $00A3
80:AA10   8   8   JSL $04D2D6
80:AA14   8   8   JMP $AB12         ; Tail into the same player update.
```

### 80:AA17

Later scroll terminates on a different condition.

```asm
; Source    M   X   Instruction       Interpretation
80:AA17   8   8   REP #$20
80:AA19  16   8   LDA $00B7
80:AA1C  16   8   SEC
80:AA1D  16   8   SBC #$0004
80:AA20  16   8   STA $00B7         ; Store the full word after subtracting four.
80:AA23  16   8   AND #$00FF        ; Mask to its low byte only.
80:AA26  16   8   BEQ $80:AA37      ; A zero low byte exits without decrementing $00B9.
80:AA28  16   8   LDA $00B9
80:AA2B  16   8   SEC
80:AA2C  16   8   SBC #$0004
80:AA2F  16   8   STA $00B9         ; Otherwise step the second word too.
80:AA32  16   8   SEP #$20
80:AA34   8   8   JMP $AB12         ; Update the player. There is no nested $AA6B call here.
```

### 80:AA37

Low-byte exit arm.

```asm
; Source    M   X   Instruction       Interpretation
80:AA37  16   8   SEP #$20          ; Arrive with word A.
80:AA39   8   8   INC $01
80:AA3B   8   8   INC $01           ; Two increments advance primary offset to 10.
80:AA3D   8   8   STZ $02
80:AA3F   8   8   JMP $AB12         ; Update once more.
```

### 80:AA42

Completion and input-override target.

```asm
; Source    M   X   Instruction       Interpretation
80:AA42   8   8   LDY #$02
80:AA44   8   8   JSR $8561
80:AA47   8   8   PEA $0000
80:AA4A   8   8   PLD               ; D=0 before the fade.
80:AA4B   8   8   JSR $8641
80:AA4E   8   8   PEA $0000
80:AA51   8   8   PLD
80:AA52   8   8   LDA #$08
80:AA54   8   8   JSR $81C0         ; Clear task mask 08, selecting descriptor offset $30.
80:AA57   8   8   PEA $0D18
80:AA5A   8   8   PLD               ; Recover script D.
80:AA5B   8   8   LDA $37
80:AA5D   8   8   STA $1FAE         ; Restore the saved stage.
80:AA60   8   8   STZ $1FB5         ; Reset the checkpoint.
80:AA63   8   8   STZ $0A54
80:AA66   8   8   LDA #$01
80:AA68   8   8   STA $34           ; Set +34 so $A5E8 bypasses the outer yield.
80:AA6A   8   8   RTS
```

### 80:AB12

Common update outside the nested suspension loop.

```asm
; Source    M   X   Instruction       Interpretation
80:AB12   8   8   PHD               ; Save script D.
80:AB13   8   8   LDA #$01
80:AB15   8   8   STA $1FAE         ; Temporarily use stage 01.
80:AB18   8   8   STZ $1FB5
80:AB1B   8   8   STZ $0A97
80:AB1E   8   8   STZ $0A99
80:AB21   8   8   JSL $048000       ; Step the player.
80:AB25   8   8   LDA #$72
80:AB27   8   8   STA $09E9
80:AB2A   8   8   LDA #$10
80:AB2C   8   8   STA $1FAE         ; Restore stage $10.
80:AB2F   8   8   PLD               ; Restore script D before the weapon scan.
80:AB30   8   8   JSR $AB34
80:AB33   8   8   RTS
```

### 80:AB34

Inspect active weapon records.

```asm
; Source    M   X   Instruction       Interpretation
80:AB34   8   8   REP #$30
80:AB36  16  16   LDX #$10D8        ; Start at $10D8.
80:AB39  16  16   SEP #$20
80:AB3B   8  16   LDA $0000,X
80:AB3E   8  16   BEQ $80:AB73      ; Skip inactive slots.
80:AB40   8  16   REP #$20
80:AB42  16  16   LDA $1C
80:AB44  16  16   BMI $80:AB73      ; Also skip if script +1C is negative.
80:AB46  16  16   LDA $000A,X
80:AB49  16  16   AND #$00FF
80:AB4C  16  16   CMP #$0018
80:AB4F  16  16   BNE $80:AB5E      ; Separate the ID $18 case.
80:AB51  16  16   LDA #$00B0
80:AB54  16  16   CMP $0008,X
80:AB57  16  16   BPL $80:AB73      ; BPL tests N clear after $00B0 minus Y, with no overflow correction.
80:AB59  16  16   STA $0008,X       ; Otherwise set Y to $00B0.
80:AB5C  16  16   BRA $80:AB66
```

### 80:AB5E

Apply the contact override.

```asm
; Source    M   X   Instruction       Interpretation
80:AB5E  16  16   LDA $0008,X
80:AB61  16  16   CMP #$00A8
80:AB64  16  16   BMI $80:AB73      ; Other IDs skip when the subtraction Y-$00A8 sets N.
80:AB66  16  16   STZ $0020,X       ; Clear +20 as a word.
80:AB69  16  16   SEP #$20
80:AB6B   8  16   LDA $002B,X
80:AB6E   8  16   ORA #$04
80:AB70   8  16   STA $002B,X       ; Set bit 2 in the contact byte.
```

### 80:AB73

Next weapon record.

```asm
; Source    M   X   Instruction       Interpretation
80:AB73   8  16   REP #$20          ; Normalize both M8 and M16 predecessors.
80:AB75  16  16   TXA
80:AB76  16  16   CLC
80:AB77  16  16   ADC #$0040        ; Stride $40.
80:AB7A  16  16   CMP #$1318
80:AB7D  16  16   BCS $80:AB82      ; Stop at or beyond $1318.
80:AB7F  16  16   TAX
80:AB80  16  16   BRA $80:AB39
```

### 80:AB82

Return from the scan.

```asm
; Source    M   X   Instruction       Interpretation
80:AB82  16  16   SEP #$30          ; Restore byte widths.
80:AB84   8   8   RTS
```

### 80:9A4B

Stage-route bypass default.

```asm
; Source    M   X   Instruction       Interpretation
80:9A4B   8   8   STZ $1FD5
80:9A4E   8   8   LDX $1FAE
80:9A51   8   8   BNE $80:9A5D      ; Nonzero stage tests the directory.
80:9A53   8   8   LDA #$01
80:9A55   8   8   STA $1FD5         ; Set the optional sequence bypass.
80:9A58   8   8   LDA #$04
80:9A5A   8   8   STA $D2           ; Move to the normal initialization path.
80:9A5C   8   8   RTS
```

### 80:9A5D

Stage eligibility and ownership test.

```asm
; Source    M   X   Instruction       Interpretation
80:9A5D   8   8   LDA $891D,X
80:9A60   8   8   BEQ $80:9A53      ; Zero table entry also sets the bypass.
80:9A62   8   8   JSR $A49D         ; Build the eight-bit owned mask.
80:9A65   8   8   LDX $1FAE
80:9A68   8   8   AND $892C,X       ; Test the stage-specific bit.
80:9A6B   8   8   BNE $80:9A53      ; Already owned skips the optional route.
80:9A6D   8   8   LDA #$02
80:9A6F   8   8   STA $D2           ; Otherwise retain the cleared bypass.
80:9A71   8   8   RTS
```

### 80:A49D

Pack weapon ownership bits across eight slots.

```asm
; Source    M   X   Instruction       Interpretation
80:A49D   8   8   STZ $00
80:A49F   8   8   STZ $01
80:A4A1   8   8   LDX #$0E          ; Start from displacement 14.
80:A4A3   8   8   ASL $00
80:A4A5   8   8   BIT $1FBC,X       ; Test bit 6 of each high byte through V.
80:A4A8   8   8   BVC $80:A4B0      ; Skip the set and count if bit 6 is clear.
80:A4AA   8   8   LDA #$01
80:A4AC   8   8   TSB $00
80:A4AE   8   8   INC $01
80:A4B0   8   8   DEX
80:A4B1   8   8   DEX               ; Step backwards by two.
80:A4B2   8   8   BPL $80:A4A3
80:A4B4   8   8   LDA $00
80:A4B6   8   8   CMP #$FF          ; Return the mask and compare with all bits set.
80:A4B8   8   8   RTS
```

### 07:B440

Readiness helper dispatch.

```asm
; Source    M   X   Instruction       Interpretation
07:B440   8   8   REP #$20
07:B442  16   8   PHD               ; Save D before selecting the independent $0D58 record.
07:B443  16   8   LDA #$0D58
07:B446  16   8   TCD
07:B447  16   8   SEP #$20          ; Return to byte A.
07:B449   8   8   LDX $01
07:B44B   8   8   JSR ($B450,X)     ; Dispatch by the record's own primary state.
```

### 07:B44E

Return to the script after the selected helper.

```asm
; Source    M   X   Instruction       Interpretation
07:B44E   8   8   PLD               ; Restore the incoming direct page.
07:B44F   8   8   RTL
```

### 07:B5DF

Signal the waiting script.

```asm
; Source    M   X   Instruction       Interpretation
07:B5DF   8   8   JSL $02DAE7
07:B5E3   8   8   LDA #$17
07:B5E5   8   8   STA $00C1
07:B5E8   8   8   INC $08A7         ; Increment the byte polled at $80:A93C.
07:B5EB   8   8   REP #$20
07:B5ED  16   8   STZ $00           ; Clear the helper record's first word before its later reuse.
07:B5EF  16   8   STZ $02
07:B5F1  16   8   STZ $0E
```

### 00:B4FF

First launch bridge in the explicitly selected bank $00.

```asm
; Source    M   X   Instruction       Interpretation
00:B4FF   8   8   JSR $B503         ; Short call stays in bank zero.
00:B502   8   8   RTL
```

### 00:B503

Register the service preceding the scroll.

```asm
; Source    M   X   Instruction       Interpretation
00:B503   8   8   PHX
00:B504   8   8   PHY
00:B505   8   8   PHP
00:B506   8   8   PHD
00:B507   8   8   REP #$20
00:B509  16   8   SEP #$10
00:B50B  16   8   LDA #$0000
00:B50E  16   8   TCD               ; Direct page zero for descriptor writes.
00:B50F  16   8   LDA #$B51C        ; Task entry word $B51C.
00:B512  16   8   LDX #$10          ; Select offset $10.
00:B514  16   8   JSR $81A3
00:B517  16   8   PLD               ; Restore D and status.
00:B518  16   8   PLP
```

### 00:B519

Return to the first launch bridge.

```asm
; Source    M   X   Instruction       Interpretation
00:B519   8   8   PLY               ; Pull the original byte indexes.
00:B51A   8   8   PLX
00:B51B   8   8   RTS
```

### 00:E97B

Register a task after the last suspension.

```asm
; Source    M   X   Instruction       Interpretation
00:E97B   8   8   PHX
00:E97C   8   8   PHY
00:E97D   8   8   PHP
00:E97E   8   8   PHD
00:E97F   8   8   SEP #$30
00:E981   8   8   STA $1F46         ; Store the caller's request byte at $1F46.
00:E984   8   8   STZ $1F49
00:E987   8   8   STZ $1F4B
00:E98A   8   8   LDA #$01
00:E98C   8   8   STA $1F47
00:E98F   8   8   LDA #$02
00:E991   8   8   STA $1F48
00:E994   8   8   REP #$20
00:E996  16   8   LDA #$0000
00:E999  16   8   TCD               ; Use D zero.
00:E99A  16   8   LDX #$30          ; Descriptor displacement $30.
00:E99C  16   8   STX $0060         ; The following registration rewrites this status byte.
00:E99F  16   8   LDA #$E624        ; Use task entry $E624.
00:E9A2  16   8   JSR $81A3
00:E9A5  16   8   PLD
00:E9A6  16   8   PLP               ; Restore the saved flags.
```

### 00:E9A7

Return to the script.

```asm
; Source    M   X   Instruction       Interpretation
00:E9A7   8   8   PLY
00:E9A8   8   8   PLX
00:E9A9   8   8   RTL               ; Long return leaves the selected task pending.
```

### 00:81A3

Task registration used by both explicit bank-zero services.

```asm
; Source    M   X   Instruction       Interpretation
00:81A3  16   8   PHP
00:81A4  16   8   REP #$20
00:81A6  16   8   STA $32,X         ; Write the entry word to +02 in the selected descriptor.
00:81A8  16   8   LDA #$0101
00:81AB  16   8   STA $30,X         ; Initialize status and countdown to one.
00:81AD  16   8   PLP               ; Restore caller widths.
```

### 00:81AE

Return with the caller's original widths.

```asm
; Source    M   X   Instruction       Interpretation
00:81AE  16   8   RTS               ; The two service callers use M16/X8.
```

### 80:81C0

Retire tasks selected by low mask bits.

```asm
; Source    M   X   Instruction       Interpretation
80:81C0   8   8   PHP
80:81C1   8   8   REP #$30
80:81C3  16  16   LDX #$0000        ; Start at descriptor zero.
80:81C6  16  16   LSR A             ; Shift one selection bit into carry.
80:81C7  16  16   BCC $80:81CB
80:81C9  16  16   STZ $30,X         ; Clear both status and countdown only if set.
80:81CB  16  16   PHA
80:81CC  16  16   CLC
80:81CD  16  16   TXA
80:81CE  16  16   ADC #$0010
80:81D1  16  16   TAX
80:81D2  16  16   PLA
80:81D3  16  16   CPX #$0070        ; Scan seven descriptors.
80:81D6  16  16   BCC $80:81C6
80:81D8  16  16   PLP               ; Restore caller flags.
```

### 80:81D9

Return to the exit state.

```asm
; Source    M   X   Instruction       Interpretation
80:81D9   8   8   RTS               ; Incoming registers are byte width.
```

## Sources

- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-stage-route.md`
- `XSharpShared/Engine/Menus/NativeStageExitRules.cs`
- `XSharp/Engine/StageProgress.cs`
- `XSharp/Engine/FrameAdmission.cs`

## Open questions

- The assigned $80 mirror and the $00 labels in the stage-route review share the same ROM bytes. Short transfers keep the current program bank. The assigned mirror is used for the script and scheduler listings. Both task-launch JSLs encode bank $00 explicitly. No live program-bank capture was taken.
- The count assumes ordinary slot resumption, normal binary arithmetic and an unchanged seed. An initial word not divisible by four cannot reach zero by repeated four-unit decrements alone. No runtime timing, intervening write or equivalent managed continuation was verified.
- The script setup uses DB=$06 for the checked directories. The external requests and display contents are outside the review.
