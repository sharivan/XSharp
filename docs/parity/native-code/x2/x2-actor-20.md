# X2 — Weapon hits that request weather changes

The X2 USA type 3 actor $20 is stationary, accepts weapon hits and requests weather changes. Four stage $02 rows all use subtype zero. Its 64 HP and ordinary hit response are separate from the eight weapon IDs that feed the weather queue. Mapped hits include lethal hits and select a local indication for 60 updates, even when the queue rejects the request. The global 600-count clock is also refreshed on rejection. The live and depleted states have different placement release rules. XSharp imports the four rows and computes automatic weather candidates. The reviewed factories and selector do not implement this actor or the native queue. The title describes the behavior without assigning a character name.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 3 actor D | +$00 | 1 | Activation byte in a $40-byte slot. The normal scan accepts nonzero. The restricted scan at $00:D1E3 updates only negative values. Both retirement entries clear it. | `80:D211`, `04:9969`, `04:99D1` |
| Type 3 actor D | +$01 | 1 | Even primary offset. Zero initializes, two handles live hits, four handles depletion and six only draws. | `04:98C5`, `04:98D9`, `04:9975` |
| Type 3 actor D | +$02 | 1 | Even depleted substate. Zero schedules effects once, two bypasses them. | `04:98DB`, `04:9977`, `04:997B`, `04:9986` |
| Type 3 actor D | +$05 | 2 | Integer X saved at +$22 before normal dispatch and passed to effects. | `80:D213`, `80:D215`, `01:B14C` |
| Type 3 actor D | +$08 | 2 | Integer Y saved at +$24 before normal dispatch and passed to effects. | `80:D217`, `80:D219`, `01:B151` |
| Type 3 actor D | +$0A | 1 | Type 3 ID $20 yields word offset $40. Stage $02 is the only matching stream. The four records all set +$0B to zero and the handler does not branch on it. | `80:D221`, `80:D223`, `80:D225` |
| Type 3 actor D | +$0C | 2 | Optional placement link. $00:DB4B clears the referenced byte in bank $7E when nonzero. $00:DB5C skips that operation. | `04:9969`, `04:99D1` |
| Type 3 actor D | +$0E | 1 | Visibility state. Clear bit 7 before dispatch. The weapon scanner requires a nonzero value. The inner window sets $81 inside and zero outside. | `80:D21F`, `04:9928`, `04:996E`, `04:99CC` |
| Type 3 actor D | +$11 | 1 | Attribute byte. Save mask $0E in +$33, OR the saved bits back during live and draw-only updates, then remove the mask on surviving hits. | `04:98DF`, `04:990F`, `04:995D`, `04:99D8`, `01:B13C` |
| Type 3 actor D | +$12 | 1 | Even draw queue offset four for the inner draw service. | `04:98ED`, `04:996E` |
| Type 3 actor D | +$1A | 4 | Two consecutive word velocities reset during initialization. | `04:98F1`, `04:98F3` |
| Type 3 actor D | +$20 | 2 | Collision descriptor address $C8B9 with DB=$06. The first four bytes describe centered bounds. | `04:98F5`, `04:98F8`, `04:9920` |
| Type 3 actor D | +$26 | 1 | Contact damage initialized to zero. Player separation and contact flags are still serviced. | `04:98E5`, `04:9920`, `04:9924` |
| Type 3 actor D | +$27 | 1 | Bit 7 marks a hit. Low seven bits hold HP starting at 64. Test zero after the queue path, otherwise use bits 5 and 6 for the pose lookup. | `04:98E9`, `04:9928`, `04:9948`, `04:994A`, `04:9954` |
| Type 3 actor D | +$28 | 1 | Damage row one. For mapped pairs $07/$10, $08/$11, $0C/$15 and $0E/$17 the row values in decimal are (1,3), (2,5), (20,5) and (5,1). | `04:98FE`, `04:9928`, `04:9935` |
| Type 3 actor D | +$2C | 1 | Set bit 7 before invoking the two player overlap routines. No local clear here. | `04:991E` |
| Type 3 actor D | +$33 | 1 | Saved subset of the initial attribute byte. | `04:98E3`, `04:990D`, `04:99D6` |
| Type 3 actor D | +$36 | 3 | Feedback source pointer constructed from low word $B820 and bank $05. The indexed load uses byte offsets. | `04:9A03`, `04:9A09`, `04:9A15` |
| Type 3 actor D | +$39 | 1 | Actor-local feedback countdown, reset to 60 by a mapped hit. A positive value skips the default write on the same tick it decrements. | `04:9902`, `04:9911`, `04:9915`, `04:9946` |
| Small effect X | +$0A | 1 | ID $2B in a $20-byte slot from $1818 through $1CF8. The five plus five requests are independent and may fail. | `01:B12E`, `01:B139`, `00:D018`, `00:D01C` |
| Small effect X | +$0B | 1 | Low seven bits come from Y ($36 then $37). Bit 7 is set. No persistent owner link is established. | `04:9988`, `04:999E`, `01:B144`, `01:B149` |
| Shared WRAM | $0000 | 2 | The low byte holds a weather candidate until enqueued. The feedback transfer later reuses the word as a countdown. | `04:993A`, `07:FD3E`, `07:FD8A`, `04:9A10`, `04:9A1E` |
| Shared WRAM | $1F2F | 1 | Weapon ID written by $08:DAC9. Read twice for the weather request and its local indication. | `04:992E`, `04:99E5` |
| Shared WRAM | $7F:CD90 | 16 | Circular list of even weather codes, indexed by the low nibble for writes. Codes $04 and $06 can be inserted between low and high modes. | `07:FD39`, `07:FD5E`, `07:FD79`, `07:FD8D`, `07:F7E1`, `07:F7FE` |
| Shared WRAM | $7F:CDA0 | 1 | Head index. The comparison path reads the following index before masking and publishing the new head. | `07:F727`, `07:FD2E`, `07:F7E9` |
| Shared WRAM | $7F:CDA1 | 1 | Index of last committed code. Region changes may shorten the queue. | `07:F72B`, `07:FD27`, `07:FD92`, `07:F7B9` |
| Shared WRAM | $7F:CDA2 | 1 | Nonzero blocks normal head advance while the current substate is active. | `07:F723`, `07:F7C7` |
| Shared WRAM | $7F:CDA3 | 1 | Published active code, distinct from the tail candidate. | `07:F72F`, `07:F808` |
| Shared WRAM | $7F:CDB0 | 2 | Global delay before another same-region automatic submission. Starts at one and is reset to 600 by every writer invocation. | `07:F73F`, `07:F77C`, `07:F79A`, `07:FD9B` |
| Shared WRAM | $1F53 | 1 | Applied value at the start of each mode. Codes $00/$02/$04/$06/$08/$0A initially write 1/0/1/1/3/2. | `07:F71E`, `07:F82D`, `07:F87E`, `07:F991`, `07:FA09`, `07:FA83`, `07:FC1E` |
| Weather owner D | +$02 | 1 | Active mode, indexed as an even byte offset in $07:F810. | `07:F718`, `07:F7ED`, `07:F802`, `07:F806` |
| Weather owner D | +$03 | 1 | Substate copied from +$0B on the regular path. Six requests departure and eight bypasses queue processing for player state $58. | `07:F766`, `07:F76D`, `07:F7F3`, `07:F804`, `07:F81C` |
| Weather owner D | +$0B | 1 | Saved owner substate. This byte belongs to the weather controller and is separate from the actor subtype. | `07:F76B`, `07:F7F5` |
| Weather owner D | +$10 | 1 | Previous automatic region index used to decide when to reset the tail. | `07:F785`, `07:F789`, `07:F7A2` |
| Weather owner D | +$1F | 1 | Local gate on consuming a following code while the substate is nonzero. | `07:F7CD` |
| Weather helper D | +$37 | 2 | Link to the $1818-pool owner. Require an active slot with ID $19 and use its +$02 mode for the motion gate. | `07:F756`, `08:FD50`, `08:FD52`, `08:FD57`, `08:FD5E` |
| Player WRAM | $09DC | 3 | Horizontal position with one fractional byte. The mode $08 helper conditionally subtracts $80 in 24-bit arithmetic. | `08:FD8A`, `08:FD90`, `08:FD95`, `08:FD9A` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:FCFF` | `C5 98 04` | encoded | `04:98C5` | `80:FCFE` | The long operand explicitly selects bank $04 in either program mirror. |
| `04:98D4` | `22 DA 00` | encoded | `00:DA22` | `04:98D3` | $00:DA22 uses DB=$06 (established at $00:8038) and 2*(ID-1). $06:A38B supplies $31 and index $3C for the lookups into $7F:8200 and $7F:8300. The service clears +$30 and motion words. |
| `04:9907` | `90 C6 08` | encoded | `08:C690` | `04:9906` | Select pose zero. |
| `04:990B` | `DF 99` | `04` | `04:99DF` | `04:990A` | Attempt the default indication now. Fall through and repeat the default path on this first live update. |
| `04:991A` | `DF 99` | `04` | `04:99DF` | `04:9919` | This call falls through to the same collision path as a running timer. |
| `04:9921` | `7F CC 08` | encoded | `08:CC7F` | `04:9920` | $08:CC7F tests $0CD8 bit 6, $0A3C and masked player HP before resolving player overlap. PHP and PLP preserve caller widths. |
| `04:9925` | `51 D6 08` | encoded | `08:D651` | `04:9924` | $08:D651 sets bits $80 and $40 in player $0A04 on overlap, then clears $40 for a negative scratch word at $0000. |
| `04:9929` | `9A D7 08` | encoded | `08:D79A` | `04:9928` | $08:D79A clears HP bit 7 and gates on nonzero HP, zero +$30 and nonzero +$0E. A hit records weapon ID at $1F2F via $08:DAC9. The normal return restores byte widths and pulls the result into A at $08:DB77. |
| `04:993E` | `27 FD 07` | encoded | `07:FD27` | `04:993D` | The writer at $07:FD27 refreshes the global clock even on a rejected request. |
| `04:9942` | `E3 99` | `04` | `04:99E3` | `04:9941` | Recompute the local indication from weapon ID independently of queue acceptance. |
| `04:9958` | `90 C6 08` | encoded | `08:C690` | `04:9957` | Choose a damage pose or arm the depletion state. |
| `04:9960` | `73 C6 08` | encoded | `08:C673` | `04:995F` | Runs on a hit, a miss and the update that first detects depletion. |
| `04:9964` | `13 D8 00` | encoded | `00:D813` | `04:9963` | $00:D813 returns byte A and sets carry when unsigned 16-bit (X-left+64) >= 384 or (Y-top+64) >= 352. |
| `04:996A` | `4B DB 00` | encoded | `00:DB4B` | `04:9969` | $00:DB4B zeros the byte at $7E:[+$0C] when linked, then clears three local words. Even a lethal hit can take this exit before the effects phase. |
| `04:996F` | `59 D8 00` | encoded | `00:D859` | `04:996E` | The inner unsigned tests use X-left+32 < 320 and Y-top+16 < 256. Outside that window +$0E becomes zero. |
| `04:998B` | `2B B1 01` | encoded | `01:B12B` | `04:998A` | Attempt two groups of effects once, then request a drop. |
| `04:998F` | `2B B1 01` | encoded | `01:B12B` | `04:998E` | Attempt two groups of effects once, then request a drop. |
| `04:9993` | `2B B1 01` | encoded | `01:B12B` | `04:9992` | Attempt two groups of effects once, then request a drop. |
| `04:9997` | `2B B1 01` | encoded | `01:B12B` | `04:9996` | Attempt two groups of effects once, then request a drop. |
| `04:999B` | `2B B1 01` | encoded | `01:B12B` | `04:999A` | Attempt two groups of effects once, then request a drop. |
| `04:99A1` | `2B B1 01` | encoded | `01:B12B` | `04:99A0` | Attempt two groups of effects once, then request a drop. |
| `04:99A5` | `2B B1 01` | encoded | `01:B12B` | `04:99A4` | Attempt two groups of effects once, then request a drop. |
| `04:99A9` | `2B B1 01` | encoded | `01:B12B` | `04:99A8` | Attempt two groups of effects once, then request a drop. |
| `04:99AD` | `2B B1 01` | encoded | `01:B12B` | `04:99AC` | Attempt two groups of effects once, then request a drop. |
| `04:99B1` | `2B B1 01` | encoded | `01:B12B` | `04:99B0` | Attempt two groups of effects once, then request a drop. |
| `04:99B7` | `90 C6 08` | encoded | `08:C690` | `04:99B6` | Set pose four. The residual loop has no local step call. |
| `04:99BD` | `1E 85 00` | encoded | `00:851E` | `04:99BC` | Send one command with argument $2C. |
| `04:99C3` | `F5 DF 08` | encoded | `08:DFF5` | `04:99C2` | A=9 selects the eight-byte row at DB:$B0DE. The first weight $FF returns immediately through $08:E035 for RNG bytes below $FF. Byte $FF selects $08:E02A, which attempts ID 2 subtype 2 in the $1518 pool. Both outcomes return M8/X8. |
| `04:99C7` | `13 D8 00` | encoded | `00:D813` | `04:99C6` | Use the same outer test as the live state without rechecking weapon hits or the local timer. |
| `04:99CD` | `59 D8 00` | encoded | `00:D859` | `04:99CC` | Inside, attempt the same inner draw. |
| `04:99D2` | `5C DB 00` | encoded | `00:DB5C` | `04:99D1` | Enter $00:DB5C directly. This zeros words at +$00, +$02 and +$0E with no write through +$0C. |
| `04:99DB` | `59 D8 00` | encoded | `00:D859` | `04:99DA` | Only the inner draw check is present. No local HP, queue, outer retirement or phase update. |
| `01:B12F` | `97 DA 00` | encoded | `00:DA97` | `01:B12E` | $00:DA97 scans 40 slots from $1818 to $1D18 exclusive at stride $20. A zero first word returns Z set and X16 pointing to the slot. Both outcomes keep Y and return M8/X16. |
| `07:F6DB` | `E2 F6` | `07` | `07:F6E2` | `07:F6DA` | Clear this owner at or past the limit in the ordinary coordinate range. |
| `07:F6E5` | `5C DB 00` | encoded | `00:DB5C` | `07:F6E4` | Retire a duplicate or out-of-range weather owner. |
| `07:F746` | `1C DB 00` | encoded | `00:DB1C` | `07:F745` | The distinct allocator $00:DB1C searches eight $40-byte slots from $1318. It returns Z set and X16 on success, Z clear and X16 otherwise. |
| `07:F783` | `03 FF` | `07` | `07:FF03` | `07:F782` | $07:FF03 uses player coordinates and optionally RNG. It supplies $0000 and normally X as region. The high-Y path writes candidate zero without setting X. The end sentinel can leave candidate scratch unchanged. |
| `07:F7BE` | `27 FD 07` | encoded | `07:FD27` | `07:F7BD` | The automatic path uses the same $0000 scratch byte and refreshes the clock. |
| `00:FB16` | `4C FD 08` | encoded | `08:FD4C` | `00:FB15` | ID $19 in this pool calls the owner validator, not the owner itself. |
| `08:FDA3` | `67 DB 00` | encoded | `00:DB67` | `08:FDA2` | Release a weather helper with a stale owner. |
| `00:F755` | `C9 F6 07` | encoded | `07:F6C9` | `00:F754` | Use the bank $07 long target, then return through the near dispatch. |
| `00:F7AF` | `68 F0 01` | encoded | `01:F068` | `00:F7AE` | The slots created with $B6 and $B7 in +$0B enter $01:F068 through this bridge. Their subsequent effects are outside this review. |
| `80:FBCE` | `FE FC` | `80` | `80:FCFE` | `80:D225` | Type 3 ID $20 selects the same-bank near bridge at byte offset $40. |
| `04:98CB` | `D3 98` | `04` | `04:98D3` | `04:98C7` | Phase $00 initializes the object and enters the live update. |
| `04:98CD` | `0D 99` | `04` | `04:990D` | `04:98C7` | Phase $02 handles weapon hits and weather requests. |
| `04:98CF` | `7B 99` | `04` | `04:997B` | `04:98C7` | Phase $04 routes depletion and residual drawing. |
| `04:98D1` | `D6 99` | `04` | `04:99D6` | `04:98C7` | Phase $06 restores attributes and draws. No transition to it in this routine. |
| `04:9980` | `84 99` | `04` | `04:9984` | `04:997D` | Substate $00 attempts effects once, changes pose and requests a drop. |
| `04:9982` | `C6 99` | `04` | `04:99C6` | `04:997D` | Substate $02 keeps the depleted target until it leaves the outer window. |
| `07:F6DE` | `E9 F6` | `07` | `07:F6E9` | `07:F6CB` | Weather owner phase $00 checks for another owner. |
| `07:F6E0` | `5D F7` | `07` | `07:F75D` | `07:F6CB` | Weather owner phase $02 checks for a forced substate before servicing the queue. |
| `07:F810` | `1C F8` | `07` | `07:F81C` | `07:F80D` | Mode $00 uses the substate table at $07:F821. Its initial write to $1F53 is 1. |
| `07:F812` | `6F F8` | `07` | `07:F86F` | `07:F80D` | Mode $02 uses the substate table at $07:F874. Its initial write to $1F53 is 0. |
| `07:F814` | `80 F9` | `07` | `07:F980` | `07:F80D` | Mode $04 uses the substate table at $07:F985. Its initial write to $1F53 is 1. |
| `07:F816` | `F8 F9` | `07` | `07:F9F8` | `07:F80D` | Mode $06 uses the substate table at $07:F9FD. Its initial write to $1F53 is 1. |
| `07:F818` | `72 FA` | `07` | `07:FA72` | `07:F80D` | Mode $08 uses the substate table at $07:FA77. Its initial write to $1F53 is 3. |
| `07:F81A` | `0D FC` | `07` | `07:FC0D` | `07:F80D` | Mode $0A uses the substate table at $07:FC12. Its initial write to $1F53 is 2. |
| `07:F821` | `2B F8` | `07` | `07:F82B` | `07:F81E` | Mode $00 entry from substate zero. |
| `07:F874` | `7E F8` | `07` | `07:F87E` | `07:F871` | Mode $02 entry from substate zero. |
| `07:F985` | `8F F9` | `07` | `07:F98F` | `07:F982` | Mode $04 entry from substate zero. |
| `07:F9FD` | `07 FA` | `07` | `07:FA07` | `07:F9FA` | Mode $06 entry from substate zero. |
| `07:FA77` | `81 FA` | `07` | `07:FA81` | `07:FA74` | Mode $08 entry from substate zero. |
| `07:FC12` | `1C FC` | `07` | `07:FC1C` | `07:FC0F` | Mode $0A entry from substate zero. |
| `00:FA69` | `15 FB` | `00` | `00:FB15` | `00:D1BE` | ID $19 in the $1318 pool selects the weather motion helper. |
| `00:F685` | `54 F7` | `00` | `00:F754` | `00:D01C` | Small-slot ID $19 selects the weather controller. |
| `00:F6A9` | `AE F7` | `00` | `00:F7AE` | `00:D01C` | Small-slot ID $2B selects the independent effect controller. |
| `04:98F6` | `B9 C8` | `06` | `06:C8B9` | `04:98F5` | Immediate word used for the collision descriptor at +$20, with DB=$06. |
| `04:9936` | `CB C8` | `06` | `06:C8CB` | `04:9935` | Weapon-to-weather map, one byte per column from zero through $22. |
| `04:9955` | `C3 C8` | `06` | `06:C8C3` | `04:9954` | Two pose bytes indexed by masked HP divided by 32. |
| `04:99ED` | `CB C8` | `06` | `06:C8CB` | `04:99EC` | Second lookup of the weapon map for the local indication. |
| `04:99F4` | `C5 C8` | `06` | `06:C8C5` | `04:99F3` | Six feedback source offsets indexed by the halved weather code. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D211

Save the previous position and dispatch an active actor in the bank $80 mirror.

```asm
; Source    M   X   Instruction       Interpretation
80:D211   8   8   REP #$20          ; The ordinary $00:D1C1 pass starts at D=$0D18 and advances $40 up to $10D8 exclusive. $00:D1C7 selects M8/X8 before testing active +$00. The alternate pass can enter $D21B directly.
80:D213  16   8   LDA $05
80:D215  16   8   STA $22           ; The normal call saves the integer coordinates before updating.
80:D217  16   8   LDA $08
80:D219  16   8   STA $24
80:D21B  16   8   SEP #$20          ; Restore byte A. The ordinary path arrives here with M16/X8.
80:D21D   8   8   LDA #$80
80:D21F   8   8   TRB $0E           ; Clear only the high bit of the prior visibility byte.
80:D221   8   8   LDA $0A
80:D223   8   8   ASL A
80:D224   8   8   TAX
80:D225   8   8   JMP ($FB8E,X)     ; The word at $80:FB8E + 2*$20 selects $FCFE. This listing uses the bank $80 alias of the $00:D225 code and table. The actual indirect jump stays in the executing program bank.
```

### 80:FCFE

Call across banks, then return to the near actor scan.

```asm
; Source    M   X   Instruction       Interpretation
80:FCFE   8   8   JSL $0498C5       ; The long operand explicitly selects bank $04 in either program mirror.
80:FD02   8   8   RTS               ; RTS is width independent. The linked release path can leave X16 until the scanner resets the register widths.
```

### 04:98C5

Select one of four primary phases by byte offset.

```asm
; Source    M   X   Instruction       Interpretation
04:98C5   8   8   LDX $01           ; M8/X8 from the actor pass. +$01 is already an even table offset. No local bounds check.
04:98C7   8   8   JSR ($98CB,X)     ; Call through the word in program bank $04, then return long to the bridge.
04:98CA   8   8   RTL
```

### 04:98D3

Initialize a stationary target and immediately run the live state.

```asm
; Source    M   X   Instruction       Interpretation
04:98D3   8   8   JSL $00DA22       ; $00:DA22 uses DB=$06 (established at $00:8038) and 2*(ID-1). $06:A38B supplies $31 and index $3C for the lookups into $7F:8200 and $7F:8300. The service clears +$30 and motion words.
04:98D7   8   8   LDA #$02
04:98D9   8   8   STA $01           ; Restate phase $02 and clear both substate bytes.
04:98DB   8   8   STZ $02
04:98DD   8   8   STZ $03
04:98DF   8   8   LDA $11
04:98E1   8   8   AND #$0E
04:98E3   8   8   STA $33           ; Keep attribute bits 1 through 3 for later restoration.
04:98E5   8   8   STZ $26           ; Zero contact damage. HP starts at $40.
04:98E7   8   8   LDA #$40
04:98E9   8   8   STA $27
04:98EB   8   8   LDA #$04
04:98ED   8   8   STA $12           ; Set draw queue offset four.
04:98EF   8   8   REP #$20
04:98F1  16   8   STZ $1A           ; Clear both velocity words. No local movement integration follows.
04:98F3  16   8   STZ $1C
04:98F5  16   8   LDA #$C8B9
04:98F8  16   8   STA $20           ; Store the 16-bit data address of the collision descriptor. Its first four bytes give signed offsets (0,0) and extents (14,16).
04:98FA  16   8   SEP #$20
04:98FC   8   8   LDA #$01
04:98FE   8   8   STA $28           ; Override the default damage row with row one.
04:9900   8   8   STZ $34
04:9902   8   8   STZ $39           ; No timed indication at start.
04:9904   8   8   LDA #$00
04:9906   8   8   JSL $08C690       ; Select pose zero.
04:990A   8   8   JSR $99DF         ; Attempt the default indication now. Fall through and repeat the default path on this first live update.
```

### 04:990D

Restore saved bits and service the feedback timer.

```asm
; Source    M   X   Instruction       Interpretation
04:990D   8   8   LDA $33
04:990F   8   8   TSB $11           ; OR saved bits into +$11 without replacing other bits.
04:9911   8   8   LDA $39
04:9913   8   8   BEQ $04:9919      ; Zero selects the default indication.
04:9915   8   8   DEC $39           ; Positive values decrement instead, including the update that takes one to zero.
04:9917   8   8   BRA $04:991C
```

### 04:9919

Refresh default feedback when the counter was already zero.

```asm
; Source    M   X   Instruction       Interpretation
04:9919   8   8   JSR $99DF         ; This call falls through to the same collision path as a running timer.
```

### 04:991C

Resolve overlap and gate weather requests on weapon contact.

```asm
; Source    M   X   Instruction       Interpretation
04:991C   8   8   LDA #$80
04:991E   8   8   TSB $2C           ; Set bit 7 of +$2C before the player services.
04:9920   8   8   JSL $08CC7F       ; $08:CC7F tests $0CD8 bit 6, $0A3C and masked player HP before resolving player overlap. PHP and PLP preserve caller widths.
04:9924   8   8   JSL $08D651       ; $08:D651 sets bits $80 and $40 in player $0A04 on overlap, then clears $40 for a negative scratch word at $0000.
04:9928   8   8   JSL $08D79A       ; $08:D79A clears HP bit 7 and gates on nonzero HP, zero +$30 and nonzero +$0E. A hit records weapon ID at $1F2F via $08:DAC9. The normal return restores byte widths and pulls the result into A at $08:DB77.
04:992C   8   8   BEQ $04:995F      ; Z set bypasses both the mapping and HP tests. A nonzero result can be lethal.
04:992E   8   8   LDX $1F2F
04:9931   8   8   CPX #$23
04:9933   8   8   BPL $04:9948      ; BPL tests N after byte subtraction of $23. Within normal weapon columns only $00..$22 pass. This is not a general unsigned bound.
04:9935   8   8   LDA $C8CB,X       ; DB=$06. Columns $07/$10 request $0A, $08/$11 request $08, $0C/$15 request $00, $0E/$17 request $02. All other columns below $23 contain $FF.
04:9938   8   8   BMI $04:9948      ; Negative entries still use the ordinary damage and destruction paths.
04:993A   8   8   STA $0000         ; Absolute scratch byte carries the requested even weather code. Zero is a valid request.
04:993D   8   8   JSL $07FD27       ; The writer at $07:FD27 refreshes the global clock even on a rejected request.
04:9941   8   8   JSR $99E3         ; Recompute the local indication from weapon ID independently of queue acceptance.
04:9944   8   8   LDA #$3C
04:9946   8   8   STA $39           ; Reload 60 updates even if the player HP gate skipped the local copy.
```

### 04:9948

Choose a damage pose or arm the depletion state.

```asm
; Source    M   X   Instruction       Interpretation
04:9948   8   8   LDA $27
04:994A   8   8   AND #$7F          ; Discard the transient hit bit. Row one uses the word at $06:F3A6 relative to $06:F3A4, giving $06:F40A plus weapon ID. All 35 ordinary columns subtract positive damage.
04:994C   8   8   BEQ $04:9973      ; Zero HP arms phase four. A mapped request has already run by this point.
04:994E   8   8   LSR A
04:994F   8   8   LSR A
04:9950   8   8   LSR A
04:9951   8   8   LSR A
04:9952   8   8   LSR A
04:9953   8   8   TAX
04:9954   8   8   LDA $C8C3,X       ; Five shifts divide remaining HP by 32. For 1..31 select pose one, for 32..63 pose zero. Initial 64 is outside the two-byte table but a no-hit update skips this lookup.
04:9957   8   8   JSL $08C690
04:995B   8   8   LDA #$0E
04:995D   8   8   TRB $11           ; Clear attribute bits 1 through 3 for this surviving hit. The next live update ORs the saved bits back in.
```

### 04:995F

Advance the pose and choose between drawing and linked retirement.

```asm
; Source    M   X   Instruction       Interpretation
04:995F   8   8   JSL $08C673       ; Runs on a hit, a miss and the update that first detects depletion.
04:9963   8   8   JSL $00D813       ; $00:D813 returns byte A and sets carry when unsigned 16-bit (X-left+64) >= 384 or (Y-top+64) >= 352.
04:9967   8   8   BCC $04:996E
04:9969   8   8   JSL $00DB4B       ; $00:DB4B zeros the byte at $7E:[+$0C] when linked, then clears three local words. Even a lethal hit can take this exit before the effects phase.
```

### 04:996D

Return after linked retirement.

```asm
; Source    M   X   Instruction       Interpretation
04:996D   8  16   RTS               ; The service returns M8/X16. Both this RTS and the outer RTL are width independent.
```

### 04:996E

Submit a live or newly depleted target if it is in the inner window.

```asm
; Source    M   X   Instruction       Interpretation
04:996E   8   8   JSL $00D859       ; The inner unsigned tests use X-left+32 < 320 and Y-top+16 < 256. Outside that window +$0E becomes zero.
04:9972   8   8   RTS
```

### 04:9973

Schedule depletion for the following update.

```asm
; Source    M   X   Instruction       Interpretation
04:9973   8   8   LDA #$04
04:9975   8   8   STA $01           ; Phase four with substate zero.
04:9977   8   8   STZ $02
04:9979   8   8   BRA $04:995F      ; Use the ordinary pose and outer-window check once more.
```

### 04:997B

Dispatch depleted substates by even offset.

```asm
; Source    M   X   Instruction       Interpretation
04:997B   8   8   LDX $02           ; M8/X8 on the next actor pass. The substate table follows the indexed jump.
04:997D   8   8   JMP ($9980,X)
```

### 04:9984

Attempt two groups of effects once, then request a drop.

```asm
; Source    M   X   Instruction       Interpretation
04:9984   8   8   LDA #$02
04:9986   8   8   STA $02           ; Advance the substate before allocating anything. No retry loop on pool exhaustion.
04:9988   8   8   LDY #$36          ; Supply $36 in Y for five successive calls. Each successful allocation receives subtype $B6.
04:998A   8   8   JSL $01B12B
04:998E   8   8   JSL $01B12B
04:9992   8   8   JSL $01B12B
04:9996   8   8   JSL $01B12B
04:999A   8   8   JSL $01B12B
04:999E   8   8   LDY #$37          ; The second group of five uses $37 and therefore subtype $B7.
04:99A0   8   8   JSL $01B12B
04:99A4   8   8   JSL $01B12B
04:99A8   8   8   JSL $01B12B
04:99AC   8   8   JSL $01B12B
04:99B0   8   8   JSL $01B12B
04:99B4   8   8   LDA #$04
04:99B6   8   8   JSL $08C690       ; Set pose four. The residual loop has no local step call.
04:99BA   8   8   LDA #$2C
04:99BC   8   8   JSL $00851E       ; Send one command with argument $2C.
04:99C0   8   8   LDA #$09
04:99C2   8   8   JSL $08DFF5       ; A=9 selects the eight-byte row at DB:$B0DE. The first weight $FF returns immediately through $08:E035 for RNG bytes below $FF. Byte $FF selects $08:E02A, which attempts ID 2 subtype 2 in the $1518 pool. Both outcomes return M8/X8.
```

### 04:99C6

Keep the depleted target while inside the outer window.

```asm
; Source    M   X   Instruction       Interpretation
04:99C6   8   8   JSL $00D813       ; Use the same outer test as the live state without rechecking weapon hits or the local timer.
04:99CA   8   8   BCS $04:99D1      ; Outside, clear the slot without rearming the placement.
04:99CC   8   8   JSL $00D859       ; Inside, attempt the same inner draw.
04:99D0   8   8   RTS
```

### 04:99D1

Clear the depleted slot locally.

```asm
; Source    M   X   Instruction       Interpretation
04:99D1   8   8   JSL $00DB5C       ; Enter $00:DB5C directly. This zeros words at +$00, +$02 and +$0E with no write through +$0C.
04:99D5   8   8   RTS
```

### 04:99D6

Restore attributes and draw in phase six.

```asm
; Source    M   X   Instruction       Interpretation
04:99D6   8   8   LDA $33
04:99D8   8   8   TSB $11           ; Restore the saved bits as in the live state.
04:99DA   8   8   JSL $00D859       ; Only the inner draw check is present. No local HP, queue, outer retirement or phase update.
04:99DE   8   8   RTS
```

### 04:99DF

Choose the default feedback source.

```asm
; Source    M   X   Instruction       Interpretation
04:99DF   8   8   LDY #$00          ; Use source offset zero. The shared guard applies to both default and mapped requests.
04:99E1   8   8   BRA $04:99F7
```

### 04:99E3

Translate a mapped weapon ID into a feedback source offset.

```asm
; Source    M   X   Instruction       Interpretation
04:99E3   8   8   LDY #$00
04:99E5   8   8   LDX $1F2F         ; Reload the last weapon ID because the queue writer clobbers X.
04:99E8   8   8   CPX #$23
04:99EA   8   8   BPL $04:99F7      ; Repeat the byte subtraction sign test.
04:99EC   8   8   LDA $C8CB,X
04:99EF   8   8   BMI $04:99F7      ; A negative map result falls back to offset zero.
04:99F1   8   8   LSR A             ; The request is an even byte offset in a word table. Halve it for this byte lookup.
04:99F2   8   8   TAX
04:99F3   8   8   LDA $C8C5,X       ; Codes $00, $02, $08 and $0A select byte offsets $40, $20, $80 and $60 respectively.
04:99F6   8   8   TAY
```

### 04:99F7

Gate the local indication and publish its update.

```asm
; Source    M   X   Instruction       Interpretation
04:99F7   8   8   LDA $09FF
04:99FA   8   8   AND #$7F          ; Only the low seven bits of player HP matter.
04:99FC   8   8   BEQ $04:9A28      ; Skip the whole transfer if zero. This does not skip the caller timer reload.
04:99FE   8   8   REP #$20
04:9A00  16   8   LDA #$B820
04:9A03  16   8   STA $36           ; Build a split long pointer at +$36..+$38. The low word and bank are separate instructions.
04:9A05  16   8   SEP #$20
04:9A07   8   8   LDA #$05
04:9A09   8   8   STA $38           ; The bank byte completes $05:B820. Y is a byte offset.
04:9A0B   8   8   REP #$20
04:9A0D  16   8   LDA #$0010
04:9A10  16   8   STA $0000         ; The previous queue argument in scratch can now be overwritten by a word counter of 16.
04:9A13  16   8   LDX #$00
04:9A15  16   8   LDA [$36],Y       ; M16 and X8 here. Advance both byte indices by two for each word.
04:9A17  16   8   STA $04A0,X       ; Every instance uses the same $04A0 staging area. Local timers do not provide independent output buffers.
04:9A1A  16   8   INX
04:9A1B  16   8   INX
04:9A1C  16   8   INY
04:9A1D  16   8   INY
04:9A1E  16   8   DEC $0000
04:9A21  16   8   BNE $04:9A15
04:9A23  16   8   SEP #$20
04:9A25   8   8   INC $00A1         ; Increment the byte update indicator only after a completed loop.
04:9A28   8   8   RTS
```

### 01:B12B

Save caller flags and look for a free small effect slot.

```asm
; Source    M   X   Instruction       Interpretation
01:B12B   8   8   PHP
01:B12C   8   8   SEP #$30
01:B12E   8   8   JSL $00DA97       ; $00:DA97 scans 40 slots from $1818 to $1D18 exclusive at stride $20. A zero first word returns Z set and X16 pointing to the slot. Both outcomes keep Y and return M8/X16.
```

### 01:B132

Populate one effect slot or leave the pool untouched.

```asm
; Source    M   X   Instruction       Interpretation
01:B132   8  16   BNE $01:B156      ; Z clear skips this attempt. PLP sees M8 on failure and M16 on success.
01:B134   8  16   INC $0000,X
01:B137   8  16   LDA #$2B
01:B139   8  16   STA $000A,X       ; Small effect ID $2B belongs to this pool. A type 3 placement with the same ID uses another dispatch table.
01:B13C   8  16   LDA $11
01:B13E   8  16   STA $0011,X
01:B141   8  16   TYA
01:B142   8  16   ORA #$80
01:B144   8  16   STA $000B,X       ; Write caller Y with bit 7 set. The source attribute byte was copied unchanged.
01:B147   8  16   REP #$20
01:B149  16  16   STZ $000C,X       ; Clear the placement word. The following stores copy integer coordinates only. No parent pointer is written.
01:B14C  16  16   LDA $05
01:B14E  16  16   STA $0005,X
01:B151  16  16   LDA $08
01:B153  16  16   STA $0008,X
01:B156  16  16   PLP               ; Restore caller status. Neither path changes the low byte of Y, allowing the repeated calls.
```

### 01:B157

Return after the saved status has been restored.

```asm
; Source    M   X   Instruction       Interpretation
01:B157   8   8   RTL               ; For these calls the restored widths are M8/X8.
```

### 07:FD27

Check queue capacity and compare against the last requested code.

```asm
; Source    M   X   Instruction       Interpretation
07:FD27   8   8   LDA $7FCDA1       ; M8/X8. The low nibble indexes a 16-byte queue. Head and tail initially identify the active zero entry.
07:FD2B   8   8   INC A
07:FD2C   8   8   AND #$0F
07:FD2E   8   8   CMP $7FCDA0
07:FD32   8   8   BEQ $07:FD96      ; A next index equal to the head rejects the request.
07:FD34   8   8   LDA $7FCDA1
07:FD38   8   8   TAX
07:FD39   8   8   LDA $7FCD90,X     ; Compare against the tail value, which may differ from the currently active mode.
07:FD3D   8   8   INX
07:FD3E   8   8   CMP $0000
07:FD41   8   8   BEQ $07:FD96      ; Equal requests leave the tail untouched but still refresh the global timer.
07:FD43   8   8   CMP #$04
07:FD45   8   8   BPL $07:FD65      ; For the six normal codes, values $04 and higher take the other path.
07:FD47   8   8   LDA $0000
07:FD4A   8   8   CMP #$08
07:FD4C   8   8   BMI $07:FD86      ; Between $00 and $02 append only the new code.
07:FD4E   8   8   TXA
07:FD4F   8   8   INC A
07:FD50   8   8   AND #$0F
07:FD52   8   8   CMP $7FCDA0
07:FD56   8   8   BEQ $07:FD96      ; Moving from $00 or $02 to $08 or $0A needs room for a second entry.
07:FD58   8   8   TXA
07:FD59   8   8   AND #$0F
07:FD5B   8   8   TAX
07:FD5C   8   8   LDA #$04
07:FD5E   8   8   STA $7FCD90,X     ; Queue $04 first and move to the following index.
07:FD62   8   8   INX
07:FD63   8   8   BRA $07:FD86
```

### 07:FD65

Handle transition tails and outgoing high weather modes.

```asm
; Source    M   X   Instruction       Interpretation
07:FD65   8   8   CMP #$08
07:FD67   8   8   BMI $07:FD96      ; Tail $04 or $06 suppresses further requests here.
07:FD69   8   8   TXA
07:FD6A   8   8   INC A
07:FD6B   8   8   AND #$0F
07:FD6D   8   8   CMP $7FCDA0
07:FD71   8   8   BEQ $07:FD96      ; A high tail always tests for two free entries, including a change between high modes.
07:FD73   8   8   TXA
07:FD74   8   8   AND #$0F
07:FD76   8   8   TAX
07:FD77   8   8   LDA #$06
07:FD79   8   8   STA $7FCD90,X     ; Write $06 before the requested code when leaving the high group.
07:FD7D   8   8   INX
07:FD7E   8   8   LDA $0000
07:FD81   8   8   CMP #$08
07:FD83   8   8   BMI $07:FD86
07:FD85   8   8   DEX               ; For a different high mode back up one index, so the next store replaces the provisional $06.
```

### 07:FD86

Commit the requested code and its masked tail.

```asm
; Source    M   X   Instruction       Interpretation
07:FD86   8   8   TXA
07:FD87   8   8   AND #$0F
07:FD89   8   8   TAX
07:FD8A   8   8   LDA $0000
07:FD8D   8   8   STA $7FCD90,X     ; Write scratch $0000 after any transition entry.
07:FD91   8   8   TXA
07:FD92   8   8   STA $7FCDA1       ; Record the index of the entry just written.
```

### 07:FD96

Reload the automatic selection clock even after rejection.

```asm
; Source    M   X   Instruction       Interpretation
07:FD96   8   8   REP #$20
07:FD98  16   8   LDA #$0258
07:FD9B  16   8   STA $7FCDB0       ; A word write sets 600 updates. The actor feedback timer is separate.
07:FD9F  16   8   SEP #$20          ; Return with M8 and the caller index width unchanged.
07:FDA1   8   8   RTL
```

### 07:F6C9

Dispatch the separate weather owner and test its X limit after the update.

```asm
; Source    M   X   Instruction       Interpretation
07:F6C9   8   8   LDX $01           ; Different D from type 3 ID $20. The weather owner observes the shared queue even when no switch is present.
07:F6CB   8   8   JSR ($F6DE,X)     ; Two phase entries, initialization and regular processing.
07:F6CE   8   8   REP #$20
07:F6D0  16   8   LDA $09DD
07:F6D3  16   8   CMP #$1780
07:F6D6  16   8   SEP #$20          ; SEP restores byte A without altering the sign from the player X comparison.
07:F6D8   8   8   BMI $07:F6DD      ; Skip release when bit 15 of player X minus $1780 is set.
07:F6DA   8   8   JSR $F6E2         ; Clear this owner at or past the limit in the ordinary coordinate range.
07:F6DD   8   8   RTL
```

### 07:F6E2

Retire a duplicate or out-of-range weather owner.

```asm
; Source    M   X   Instruction       Interpretation
07:F6E2  16  16   SEP #$30          ; Both widths are forced to eight bits. Duplicate detection reaches this with M16/X16. The X-limit check can call with M8/X8.
07:F6E4   8   8   JSL $00DB5C
07:F6E8   8   8   RTS
```

### 07:F6E9

Find an existing small-slot owner before resetting shared weather state.

```asm
; Source    M   X   Instruction       Interpretation
07:F6E9   8   8   REP #$30
07:F6EB  16  16   LDX #$1818        ; Scan $1818 through $1CF8 at stride $20.
07:F6EE  16  16   LDA $0000,X
07:F6F1  16  16   BEQ $07:F707
07:F6F3  16  16   TDC
07:F6F4  16  16   STA $0000
07:F6F7  16  16   CPX $0000
07:F6FA  16  16   BEQ $07:F707      ; Skip the current D.
07:F6FC  16  16   LDA $000A,X
07:F6FF  16  16   AND #$00FF
07:F702  16  16   CMP #$0019
07:F705  16  16   BEQ $07:F6E2      ; Another occupied slot with low ID $19 retires this instance before queue initialization.
07:F707  16  16   TXA
07:F708  16  16   CLC
07:F709  16  16   ADC #$0020
07:F70C  16  16   TAX
07:F70D  16  16   CPX #$1D18
07:F710  16  16   BCC $07:F6EE
07:F712  16  16   SEP #$30
07:F714   8   8   LDA #$02
07:F716   8   8   STA $01           ; Set regular processing as the next phase.
07:F718   8   8   STZ $02
07:F71A   8   8   STZ $03
07:F71C   8   8   LDA #$01
07:F71E   8   8   STA $1F53         ; Initial applied value one.
07:F721   8   8   LDA #$00
07:F723   8   8   STA $7FCDA2       ; Clear the busy flag, head, tail, public mode and first queue entry.
07:F727   8   8   STA $7FCDA0
07:F72B   8   8   STA $7FCDA1
07:F72F   8   8   STA $7FCDA3
07:F733   8   8   STA $7FCD90
07:F737   8   8   STZ $1F55
07:F73A   8   8   REP #$20
07:F73C  16   8   LDA #$0001
07:F73F  16   8   STA $7FCDB0       ; Seed the global word clock at one. The first ordinary tick can count it down immediately.
07:F743  16   8   SEP #$20
07:F745   8   8   JSL $00DB1C       ; The distinct allocator $00:DB1C searches eight $40-byte slots from $1318. It returns Z set and X16 on success, Z clear and X16 otherwise.
```

### 07:F749

Optionally attach a larger helper to the weather owner.

```asm
; Source    M   X   Instruction       Interpretation
07:F749   8  16   BNE $07:F75B      ; Failure does not stop weather processing.
07:F74B   8  16   INC $0000,X
07:F74E   8  16   LDA #$19
07:F750   8  16   STA $000A,X       ; Use ID $19 in the separate $1318 pool.
07:F753   8  16   REP #$20
07:F755  16  16   TDC
07:F756  16  16   STA $0037,X       ; Store the small-slot owner D at helper +$37. This link does not point to the damageable actor.
07:F759  16  16   SEP #$20
07:F75B   8  16   SEP #$10          ; Both allocator outcomes rejoin in byte index mode.
```

### 07:F75D

Bypass ordinary weather selection for player state $58.

```asm
; Source    M   X   Instruction       Interpretation
07:F75D   8   8   LDA $09DA
07:F760   8   8   CMP #$58
07:F762   8   8   BNE $07:F76B      ; All other values service the shared timer and selector.
07:F764   8   8   LDA #$08
07:F766   8   8   STA $03           ; Use substate offset eight for the current weather. The queue has not advanced.
07:F768   8   8   BRL $07:F806
```

### 07:F76B

Run the automatic selector even while a mapped hit has delayed normal enqueues.

```asm
; Source    M   X   Instruction       Interpretation
07:F76B   8   8   LDA $0B
07:F76D   8   8   STA $03           ; Reload transient substate from the saved substate.
07:F76F   8   8   REP #$20
07:F771  16   8   LDA $7FCDB0
07:F775  16   8   BEQ $07:F780      ; Decrement the 16-bit timer only if positive.
07:F777  16   8   LDA $7FCDB0
07:F77B  16   8   DEC A
07:F77C  16   8   STA $7FCDB0
07:F780  16   8   SEP #$20
07:F782   8   8   JSR $FF03         ; $07:FF03 uses player coordinates and optionally RNG. It supplies $0000 and normally X as region. The high-Y path writes candidate zero without setting X. The end sentinel can leave candidate scratch unchanged.
07:F785   8   8   CPX $10
07:F787   8   8   BNE $07:F7A2      ; A changed region bypasses the nonzero clock gate.
07:F789   8   8   STX $10
07:F78B   8   8   LDA $7FCDB0
07:F78F   8   8   ORA $7FCDB1
07:F793   8   8   BNE $07:F7C1      ; When the region matches and the clock remains positive, skip the automatic enqueue but still run the consumer.
07:F795   8   8   REP #$20
07:F797  16   8   LDA #$0258
07:F79A  16   8   STA $7FCDB0       ; A zero clock in the same region primes 600 before calling the same writer as the damaged actor.
07:F79E  16   8   SEP #$20
07:F7A0   8   8   BRA $07:F7BD
```

### 07:F7A2

Rebase the queue tail on a changed automatic region.

```asm
; Source    M   X   Instruction       Interpretation
07:F7A2   8   8   STX $10           ; Store the selector index in the owner.
07:F7A4   8   8   LDA $7FCDA0
07:F7A8   8   8   TAX
07:F7A9   8   8   LDA $7FCD90,X     ; Read the current head entry. Preserve one following entry when that byte is $04 or $06.
07:F7AD   8   8   CMP #$04
07:F7AF   8   8   BEQ $07:F7B5
07:F7B1   8   8   CMP #$06
07:F7B3   8   8   BNE $07:F7B6
07:F7B5   8   8   INX
07:F7B6   8   8   TXA
07:F7B7   8   8   AND #$0F
07:F7B9   8   8   STA $7FCDA1       ; Replace the old tail with the masked head or its successor. This can discard pending requests even during the 600-count interval.
```

### 07:F7BD

Submit the automatic candidate to the same writer.

```asm
; Source    M   X   Instruction       Interpretation
07:F7BD   8   8   JSL $07FD27       ; The automatic path uses the same $0000 scratch byte and refreshes the clock.
```

### 07:F7C1

Decide whether to begin leaving the current weather.

```asm
; Source    M   X   Instruction       Interpretation
07:F7C1   8   8   SEP #$20
07:F7C3   8   8   LDA $03
07:F7C5   8   8   BEQ $07:F7F9      ; Zero substate loads the head directly.
07:F7C7   8   8   LDA $7FCDA2
07:F7CB   8   8   BNE $07:F806      ; A shared busy value blocks head advance.
07:F7CD   8   8   LDA $1F
07:F7CF   8   8   BNE $07:F806      ; The local +$1F gate must also be clear.
07:F7D1   8   8   LDA $7FCDA0
07:F7D5   8   8   CMP $7FCDA1
07:F7D9   8   8   BEQ $07:F806      ; Head equals tail when no later code is pending.
07:F7DB   8   8   LDA $7FCDA0
07:F7DF   8   8   TAX
07:F7E0   8   8   INX
07:F7E1   8   8   LDA $7FCD90,X     ; The comparison read increments X before masking. At head $0F this would read $7F:CDA0. The actual stored head is masked afterwards.
07:F7E5   8   8   TAY
07:F7E6   8   8   TXA
07:F7E7   8   8   AND #$0F
07:F7E9   8   8   STA $7FCDA0
07:F7ED   8   8   CPY $02           ; Equal codes consume the index without requesting a departure.
07:F7EF   8   8   BEQ $07:F806
07:F7F1   8   8   LDA #$06
07:F7F3   8   8   STA $03
07:F7F5   8   8   STA $0B           ; A different code sets both substate bytes to six and still dispatches the old mode on this update.
07:F7F7   8   8   BRA $07:F806
```

### 07:F7F9

Load the code at the current head when the owner substate reaches zero.

```asm
; Source    M   X   Instruction       Interpretation
07:F7F9   8   8   LDA $7FCDA0
07:F7FD   8   8   TAX
07:F7FE   8   8   LDA $7FCD90,X
07:F802   8   8   STA $02           ; Replace the active mode with the queue entry.
07:F804   8   8   STZ $03           ; Dispatch its initial substate.
```

### 07:F806

Publish the code and dispatch an even weather mode.

```asm
; Source    M   X   Instruction       Interpretation
07:F806   8   8   LDA $02
07:F808   8   8   STA $7FCDA3       ; Publish the controller code separately from the applied value at $1F53.
07:F80C   8   8   TAX
07:F80D   8   8   JMP ($F810,X)     ; Each mode then uses its own substate table. Only the entry writes to $1F53 are followed here.
```

### 07:F81C

Weather mode $00 substate dispatch.

```asm
; Source    M   X   Instruction       Interpretation
07:F81C   8   8   LDX $03
07:F81E   8   8   JMP ($F821,X)     ; Use +$03 as an even byte offset in the table at $07:F821.
```

### 07:F82B

Mode $00 initial applied value.

```asm
; Source    M   X   Instruction       Interpretation
07:F82B   8   8   LDA #$01
07:F82D   8   8   STA $1F53         ; Write 1 to $1F53 on initial entry. Later phases continue beyond this write.
```

### 07:F86F

Weather mode $02 substate dispatch.

```asm
; Source    M   X   Instruction       Interpretation
07:F86F   8   8   LDX $03
07:F871   8   8   JMP ($F874,X)     ; Use +$03 as an even byte offset in the table at $07:F874.
```

### 07:F87E

Mode $02 initial applied value.

```asm
; Source    M   X   Instruction       Interpretation
07:F87E   8   8   STZ $1F53         ; Write 0 to $1F53 on initial entry. Later phases continue beyond this write.
```

### 07:F980

Weather mode $04 substate dispatch.

```asm
; Source    M   X   Instruction       Interpretation
07:F980   8   8   LDX $03
07:F982   8   8   JMP ($F985,X)     ; Use +$03 as an even byte offset in the table at $07:F985.
```

### 07:F98F

Mode $04 initial applied value.

```asm
; Source    M   X   Instruction       Interpretation
07:F98F   8   8   LDA #$01
07:F991   8   8   STA $1F53         ; Write 1 to $1F53 on initial entry. Later phases continue beyond this write.
```

### 07:F9F8

Weather mode $06 substate dispatch.

```asm
; Source    M   X   Instruction       Interpretation
07:F9F8   8   8   LDX $03
07:F9FA   8   8   JMP ($F9FD,X)     ; Use +$03 as an even byte offset in the table at $07:F9FD.
```

### 07:FA07

Mode $06 initial applied value.

```asm
; Source    M   X   Instruction       Interpretation
07:FA07   8   8   LDA #$01
07:FA09   8   8   STA $1F53         ; Write 1 to $1F53 on initial entry. Later phases continue beyond this write.
```

### 07:FA72

Weather mode $08 substate dispatch.

```asm
; Source    M   X   Instruction       Interpretation
07:FA72   8   8   LDX $03
07:FA74   8   8   JMP ($FA77,X)     ; Use +$03 as an even byte offset in the table at $07:FA77.
```

### 07:FA81

Mode $08 initial applied value.

```asm
; Source    M   X   Instruction       Interpretation
07:FA81   8   8   LDA #$03
07:FA83   8   8   STA $1F53         ; Write 3 to $1F53 on initial entry. Later phases continue beyond this write.
```

### 07:FC0D

Weather mode $0A substate dispatch.

```asm
; Source    M   X   Instruction       Interpretation
07:FC0D   8   8   LDX $03
07:FC0F   8   8   JMP ($FC12,X)     ; Use +$03 as an even byte offset in the table at $07:FC12.
```

### 07:FC1C

Mode $0A initial applied value.

```asm
; Source    M   X   Instruction       Interpretation
07:FC1C   8   8   LDA #$02
07:FC1E   8   8   STA $1F53         ; Write 2 to $1F53 on initial entry. Later phases continue beyond this write.
```

### 00:D1B4

Dispatch the $1318-pool helper in its own table.

```asm
; Source    M   X   Instruction       Interpretation
00:D1B4  16   8   SEP #$20          ; The ordinary $00:D15A scan sets M8/X8 for active slots. $00:D1AA saves coordinates as words before arriving here. The alternate pass can enter with M8 already set.
00:D1B6   8   8   LDA #$80
00:D1B8   8   8   TRB $0E
00:D1BA   8   8   LDA $0A
00:D1BC   8   8   ASL A
00:D1BD   8   8   TAX
00:D1BE   8   8   JMP ($FA37,X)     ; Read a near word at $FA37 + 2*ID. This is a different table from the weather owner and the type 3 actor.
```

### 00:FB15

Call the linked weather helper.

```asm
; Source    M   X   Instruction       Interpretation
00:FB15   8   8   JSL $08FD4C       ; ID $19 in this pool calls the owner validator, not the owner itself.
00:FB19   8   8   RTS               ; Returns with either index width. A non-$08 owner mode branches directly to the long return with X16.
```

### 08:FD4C

Validate the weather owner before applying a player X correction.

```asm
; Source    M   X   Instruction       Interpretation
08:FD4C   8   8   STZ $28           ; Clear the helper field at +$28 on entry.
08:FD4E   8   8   REP #$10
08:FD50   8  16   LDX $37           ; Read the word copied from the owner direct page at $07:F756.
08:FD52   8  16   LDA $0000,X
08:FD55   8  16   BEQ $08:FDA0      ; Inactive owner or wrong ID retires the helper.
08:FD57   8  16   LDA $000A,X
08:FD5A   8  16   CMP #$19
08:FD5C   8  16   BNE $08:FDA0
08:FD5E   8  16   LDA $0002,X
08:FD61   8  16   CMP #$08
08:FD63   8  16   BNE $08:FD9F      ; Only owner mode $08 reaches the player gates. Other modes return M8/X16.
08:FD65   8  16   LDA $09FF
08:FD68   8  16   AND #$7F
08:FD6A   8  16   BEQ $08:FD9D      ; Require nonzero masked HP. Exclude player states $10, $12, $4A and $4C.
08:FD6C   8  16   LDA $09DA
08:FD6F   8  16   CMP #$10
08:FD71   8  16   BEQ $08:FD9D
08:FD73   8  16   CMP #$12
08:FD75   8  16   BEQ $08:FD9D
08:FD77   8  16   CMP #$4A
08:FD79   8  16   BEQ $08:FD9D
08:FD7B   8  16   CMP #$4C
08:FD7D   8  16   BEQ $08:FD9D
08:FD7F   8  16   REP #$20
08:FD81  16  16   LDA $09F2
08:FD84  16  16   ORA $09F4
08:FD87  16  16   BEQ $08:FD9D      ; At least one of the two player motion words must be nonzero.
08:FD89  16  16   SEC
08:FD8A  16  16   LDA $09DC
08:FD8D  16  16   SBC #$0080        ; Subtract $0080 from the low word of the 24-bit player X coordinate at $09DC.
08:FD90  16  16   STA $09DC
08:FD93  16  16   SEP #$20
08:FD95   8  16   LDA $09DE
08:FD98   8  16   SBC #$00          ; Propagate borrow into the high byte. The full delta is minus half a pixel.
08:FD9A   8  16   STA $09DE
08:FD9D   8  16   SEP #$30          ; Normalize to byte widths after the player tests. The zero-motion branch arrives with M16.
08:FD9F   8   8   RTL               ; The early mode mismatch bypasses the SEP at $FD9D.
```

### 08:FDA0

Release a weather helper with a stale owner.

```asm
; Source    M   X   Instruction       Interpretation
08:FDA0   8  16   SEP #$10          ; On either failed owner check normalize X to eight bits and transfer to $00:DB67. This clears words +$00, +$02, +$0E and +$2C.
08:FDA2   8   8   JML $00DB67
```

### 00:D010

Route small-slot actors including both the weather owner and the depletion effects.

```asm
; Source    M   X   Instruction       Interpretation
00:D010   8   8   LDA $00           ; The $00:D008 scan starts D at $1818. SEP at $00:D00E restores M8/X8 before any slot fields are read.
00:D012   8   8   BEQ $00:D01F      ; Skip inactive slots.
00:D014   8   8   LDA #$80
00:D016   8   8   TRB $0E
00:D018   8   8   LDA $0A           ; The two relevant IDs are $19 for the queue consumer and $2B for the effects.
00:D01A   8   8   ASL A
00:D01B   8   8   TAX
00:D01C   8   8   JSR ($F653,X)     ; Double the ID for a near call through the bank $00 word table. Each bridge returns to $D01F.
```

### 00:D01F

Advance the small-slot scan after the near call.

```asm
; Source    M   X   Instruction       Interpretation
00:D01F   8   8   REP #$21          ; For the weather owner and skipped slots both registers are byte width. REP sets word A and clears carry. The scan steps by $20 and stops at $1D18.
00:D021  16   8   TDC
00:D022  16   8   ADC #$0020
00:D025  16   8   CMP #$1D18
```

### 00:F754

Call the small-slot weather owner.

```asm
; Source    M   X   Instruction       Interpretation
00:F754   8   8   JSL $07F6C9       ; Use the bank $07 long target, then return through the near dispatch.
00:F758   8   8   RTS
```

### 00:F7AE

Call the small effect controller.

```asm
; Source    M   X   Instruction       Interpretation
00:F7AE   8   8   JSL $01F068       ; The slots created with $B6 and $B7 in +$0B enter $01:F068 through this bridge. Their subsequent effects are outside this review.
00:F7B2   8   8   RTS
```

## Sources

- `XSharp.LevelSandbox/Assets/Levels/X2/02.xlevel`
- `docs/levels/native-spatial-triggers.md`
- `docs/parity/gap-weather-selection-source.json`
- `XSharp/Engine/IO/LevelEntityLoader.cs`
- `XSharp/Engine/BaseEngine.cs`
- `XSharp.Enemies.X2/Module.cs`
- `XSharp.Enemies.X2/Roster.cs`
- `XSharp.Gameplay.X2/Module.cs`
- `XSharp.Gameplay.X2/WeatherSelectionController.cs`
- `XSharp.Gameplay.X2/X2WeatherSelection.cs`
- `XSharp.Tests/X2WeatherSelectionTests.cs`

## Open questions

- Static evidence on X2 USA SHA-1 637079014421563283CDED6AEAA0604597B2E33C. The thirteen packed event streams and level packages agree on stage $02 only. Decimal ordinals 8, 22, 72 and 82 start at $29:DB0C, $29:DB76, $29:DCEE and $29:DD3D and place the actor at (720,848), (1456,864), (3136,336) and (4304,336). Native flags are 4,4,0,4. The ID $2B placement sharing the third origin is a separate actor. Camera order, actual hits and slot availability have not been traced.
- The stage package has four original_object records with decimal ID 32 and subtype 0. LevelEntityLoader routes eligible objects to BaseEngine.AddObjectEvent. The reviewed X2 roster registered through definition.Art.EventId has no matching ID. The explicit $20 fallback in BaseEngine is restricted to X1. This bounds the factory comparison to the checked sources.
- WeatherSelectionController in the stage $02 gameplay module records the automatic candidate and region. X2WeatherSelection.TrySelect and its tests address the $07:FF03 path with choices $00, $02 and $08. The reviewed code does not model a hit-driven $0A request, queue trimming, delayed transitions, linked motion helper or the switch retirement distinction. The existing weather capture documents selector callbacks and does not establish an observed weapon hit.
- No local writer selects actor phase six. The queue comparison at head $0F and simultaneous writes to $04A0 from multiple instances are static edge cases. Their reachability and visible effects remain unverified. Only the initial $1F53 writes of the mode handlers are covered. Later weather phases and the exact duration of their busy gates remain separate work.
- The effect dispatch reaches $01:F068 in a separate small-slot pool. The controller-specific allocation parameters and its two subtype values are established here. Later effect behavior and the actual RNG byte at the drop site are unobserved.
