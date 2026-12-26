# X2 — Agile Flyer and its two linked side actors

The X2 USA type-3 $59 word at $80:FC40 reaches $80:FE17 and $15:F000. The bank-$29 stage $0B stream and package 11 agree on one placement, event 104, parameter 0, at (3200,3200). This matches the documented Agile Flyer assignment. Its same-ID left and right actors exchange commands with the parent. Separately, the sixth projectile of a six-shot volley transfers its position and speed to a waiting $5D actor. Both the linked pair and this relay assume successful allocations in places where the native allocators can return an out-of-pool index. Static analysis does not establish pool pressure during play. The weapon receiver at $15:F58C, file $0AF58C, and the defeat callback at $15:F4AF, file $0AF4AF, run with DBR=$06, D at the parent, M8 X8 and decimal clear. This background actor waits for dialogue and the first negative side acknowledgement before entering a second freeze through $2A:BFCB.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor slot | +$0A | 1 | Actor ID, doubled for the bridge. Role 0 creates two further $59 slots and can separately request $5D. | `80:D221`, `15:F555`, `15:F430` |
| Actor slot | +$0B | 1 | Parameter is already an even byte offset. Placement selects owner 0. The initializer explicitly passes 2 and 4 to the side allocator. | `15:F000`, `15:F0E7`, `15:F0EE`, `15:F55B` |
| Actor slot | +$01 | 1 | Lifetime index. Parent values 0, 2, 4 and 6 cover intro through exit. Linked actors stop at 4. | `15:F00B`, `15:F168`, `15:F5E2`, `15:F4F8`, `15:F5F2`, `15:F645` |
| Parent slot | +$02 | 1 | Even index reused for introduction, action and defeat dispatch. Active actions span 0 through $0C. | `15:F018`, `15:F1A4`, `15:F210`, `15:F4AF` |
| Parent slot | +$03 | 1 | Action substate. A few branches use a one-byte boolean, others use an even jump index. | `15:F1BE`, `15:F1D2`, `15:F240`, `15:F320`, `15:F417` |
| Parent slot | +$05 | 2 | Integer X. Setup uses $0C78. The drift picker tests $0C58 and $0CA8 before choosing direction. | `15:F0C9`, `15:F51F`, `15:F524`, `15:F533` |
| Parent slot | +$08 | 2 | Integer Y. Entrance runs from $0BE8 to $0C28. Each completed arena shift subtracts 16. | `15:F0CE`, `15:F109`, `15:F2BD` |
| Parent slot | +$1A | 2 | Signed horizontal speed in 1/256 pixel units. The charge reverses its word at side contact. | `15:F542`, `15:F33F`, `15:F3AD` |
| Parent slot | +$1F | 1 | Unsigned acceleration magnitude. Charge starts with $20 and disables it at speed thresholds. | `15:F347`, `15:F38D`, `15:F3D4` |
| Parent slot | +$20 | 2 | Bank-$06 contact descriptor pointer, initialized to $D97F. | `15:F0D9` |
| Parent slot | +$27 | 1 | Low seven bits fill to 32. Bit 7 marks updates and is masked before comparison. | `15:F074`, `15:F143`, `15:F14E` |
| Parent slot | +$28 | 1 | Weapon receiver selector. Normally $1E, cleared during charge setup and temporarily 5 after a positive hit. | `15:F07C`, `15:F358`, `15:F5A0`, `15:F5AC` |
| Parent slot | +$30 | 1 | Nonzero blocks the shared weapon scan after the player health check. | `15:F17B`, `15:F58C` |
| Parent slot | +$33 | 1 | Reusable countdown for fill, drift and defeat. The final service also tests its sign. | `15:F141`, `15:F515`, `15:F4C6`, `15:F501` |
| Parent slot | +$34 | 1 | Random drift segment count, later the eight-update arena shift counter. | `15:F1CC`, `15:F257`, `15:F2B4`, `15:F2D6` |
| Parent slot | +$36 | 1 | Hit response countdown initially 60, decremented in the same update. | `15:F59C`, `15:F5A6` |
| Parent slot | +$37 | 1 | Suppresses clearing $00CB..$00CD during the charge. | `15:F17D`, `15:F354`, `15:F404` |
| Parent slot | +$38 | 1 | Nonzero changes attack thresholds and the post-charge action. Set by the Y-limit equality test. | `15:F06F`, `15:F1EC`, `15:F319`, `15:F40C` |
| Parent slot | +$39 | 2 | Returned left actor slot, subsequently used for indexed position writes. | `15:F0EC`, `15:F569`, `15:F573` |
| Parent slot | +$3B | 2 | Returned right actor slot. | `15:F0F3`, `15:F56B`, `15:F57A` |
| Side actor slot | +$3D | 2 | Parent direct page copied on successful creation. Side length uses the parent's integer X. | `15:F561`, `15:F7DB`, `15:F7DD` |
| Side actor slot | +$35 | 1 | Negative hides the side. Otherwise a selector for geometry and extent, including 6 during hold. | `15:F624`, `15:F6E6`, `15:F7F7`, `15:F895` |
| Side actor slot | +$20 | 2 | Temporary terrain pointer $D92F + 10*i or contact pointer $D989 + 5*i, in bank $06. | `15:F890`, `15:F8AD` |
| Side actor slot | +$39 | 2 | Y reference for the eight-offset jitter sequence. | `15:F70D`, `15:F72F`, `15:F750` |
| Side actor slot | +$3B | 1 | Offset index wrapping at eight. | `15:F71C`, `15:F73A`, `15:F75D` |
| Side actor slot | +$3C | 1 | Countdown of 30. There are 29 jitter writes before the restore. | `15:F720`, `15:F729` |
| Side actor slot | +$3F | 1 | Allow a nongrounded descent to be interrupted by player overlap. | `15:F668`, `15:F6FE`, `15:F8B5` |
| WRAM | $1F53 | 1 | Role 2 command and response. 2 deploy, 4 hold, 6 descend, 0 landed or inactive, 8 interrupted. | `15:F21B`, `15:F634`, `15:F6E0`, `15:F26C`, `15:F7A1`, `15:F8EE` |
| WRAM | $1F54 | 1 | Role 4 command and response. During descent each actor also tests its peer for interruption. | `15:F21E`, `15:F63D`, `15:F6DC`, `15:F26F`, `15:F760`, `15:F769`, `15:F79D`, `15:F8EA` |
| WRAM | $1F55 | 2 | Arena Y reference beginning at $0CB0. Used by landings and volley spawn geometry. | `15:F0D3`, `15:F2C1`, `15:F821`, `29:CE63` |
| WRAM | $1E78 | 2 | Requested camera minimum Y. Initially $0C00 and decreased with the maximum. | `15:F03D`, `15:F2CE`, `15:F30F` |
| WRAM | $1E7E | 2 | Requested camera maximum Y. Mirrored from the minimum on each shift step. | `15:F040`, `15:F2D1` |
| WRAM | $1F5E | 1 | Side retirement handshake. Parent requests 1, each side acknowledges with $FF. | `15:F071`, `15:F4E7`, `15:F62F`, `15:F7D2`, `15:F4EF` |
| Projectile slot | +$0B | 1 | Projectile parameter. The side requests 0, the six-shot attack requests 6. The subtype-0 split uses 2 and 4. | `15:F460`, `15:F6BF`, `15:F844`, `29:CCD6`, `29:CD20`, `29:CD25` |
| Projectile slot | +$37 | 1 | One of eight rows of six launch codes. Last byte is $80 OR row index. Its high bit selects the handoff route. | `15:F46D`, `15:F470`, `29:CE52`, `29:CE90` |
| Projectile slot | +$38 | 2 | Exact X target from the last word in an eight-byte movement record. | `29:CE78`, `29:CEAE` |
| WRAM | $1F57 | 1 | Volley handshake. $59 resets it, $5D sets 1 when ready, the tagged projectile clears it at target X and $5D writes $FF on release. | `15:F422`, `29:B5FD`, `15:F43E`, `29:CEB4`, `29:B615`, `29:B6D7`, `15:F49D` |
| WRAM | $1F58 | 2 | Projectile X transferred to $5D, which offsets it eight pixels in the direction of travel. | `29:CEBB`, `29:B625` |
| WRAM | $1F5A | 2 | Projectile Y transferred unchanged to $5D. | `29:CEC0`, `29:B62E` |
| WRAM | $1F5C | 2 | Signed horizontal speed copied from the projectile to $5D. | `29:CEC5`, `29:B61C`, `29:B62A` |
| WRAM | $1FAE | 1 | Checkpoint byte set to 3 on final release. | `15:F50C` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `29:D3E7` | `21 FA` | `29` | `29:FA21` | `00:DBA1` | Stage $0B stream in the stage reader's bank $29. The next word is $FD30. |
| `80:FC40` | `17 FE` | `80` | `80:FE17` | `80:D225` | Parameter-independent $59 word in the bank-$80 mirror. |
| `80:FE18` | `00 F0 15` | encoded | `15:F000` | `80:FE17` | Controller bank is encoded in the long call. |
| `15:F005` | `0B F0` | `15` | `15:F00B` | `15:F002` | Offset $00. Placed parent. |
| `15:F007` | `F2 F5` | `15` | `15:F5F2` | `15:F002` | Offset $02. Left actor. |
| `15:F009` | `F2 F5` | `15` | `15:F5F2` | `15:F002` | Offset $04. Right actor. |
| `15:F010` | `18 F0` | `15` | `15:F018` | `15:F00D` | Offset $00. Intro. |
| `15:F012` | `72 F1` | `15` | `15:F172` | `15:F00D` | Offset $02. Active. |
| `15:F014` | `AF F4` | `15` | `15:F4AF` | `15:F00D` | Offset $04. Defeat. |
| `15:F016` | `FF F4` | `15` | `15:F4FF` | `15:F00D` | Offset $06. Exit. |
| `15:F01D` | `29 F0` | `15` | `15:F029` | `15:F01A` | Offset $00. Room setup. |
| `15:F01F` | `64 F0` | `15` | `15:F064` | `15:F01A` | Offset $02. Wait. |
| `15:F021` | `C4 F0` | `15` | `15:F0C4` | `15:F01A` | Offset $04. Allocate sides. |
| `15:F023` | `02 F1` | `15` | `15:F102` | `15:F01A` | Offset $06. Drop. |
| `15:F025` | `1A F1` | `15` | `15:F11A` | `15:F01A` | Offset $08. Decrement. |
| `15:F027` | `3B F1` | `15` | `15:F13B` | `15:F01A` | Offset $0A. Fill health. |
| `15:F1B0` | `BE F1` | `15` | `15:F1BE` | `15:F1A6` | Offset $00. Drift. |
| `15:F1B2` | `EC F1` | `15` | `15:F1EC` | `15:F1A6` | Offset $02. Select. |
| `15:F1B4` | `15 F2` | `15` | `15:F215` | `15:F1A6` | Offset $04. Deploy. |
| `15:F1B6` | `39 F2` | `15` | `15:F239` | `15:F1A6` | Offset $06. Pause. |
| `15:F1B8` | `40 F2` | `15` | `15:F240` | `15:F1A6` | Offset $08. Paired descent. |
| `15:F1BA` | `20 F3` | `15` | `15:F320` | `15:F1A6` | Offset $0A. Charge. |
| `15:F1BC` | `17 F4` | `15` | `15:F417` | `15:F1A6` | Offset $0C. Volley. |
| `15:F245` | `4D F2` | `15` | `15:F24D` | `15:F242` | Offset $00. Budget. |
| `15:F247` | `62 F2` | `15` | `15:F262` | `15:F242` | Offset $02. Issue descent. |
| `15:F249` | `7F F2` | `15` | `15:F27F` | `15:F242` | Offset $04. Compare replies. |
| `15:F24B` | `BB F2` | `15` | `15:F2BB` | `15:F242` | Offset $06. Move arena. |
| `15:F325` | `2F F3` | `15` | `15:F32F` | `15:F322` | Offset $00. Initialize. |
| `15:F327` | `5F F3` | `15` | `15:F35F` | `15:F322` | Offset $02. Ramp. |
| `15:F329` | `73 F3` | `15` | `15:F373` | `15:F322` | Offset $04. Charge. |
| `15:F32B` | `BA F3` | `15` | `15:F3BA` | `15:F322` | Offset $06. Return. |
| `15:F32D` | `F7 F3` | `15` | `15:F3F7` | `15:F322` | Offset $08. Recover. |
| `15:F41C` | `22 F4` | `15` | `15:F422` | `15:F419` | Offset $00. Actor request. |
| `15:F41E` | `3E F4` | `15` | `15:F43E` | `15:F419` | Offset $02. Volley. |
| `15:F420` | `99 F4` | `15` | `15:F499` | `15:F419` | Offset $04. Wait. |
| `15:F4B8` | `C0 F4` | `15` | `15:F4C0` | `15:F4B1` | Offset $00. Delay. |
| `15:F4BA` | `CD F4` | `15` | `15:F4CD` | `15:F4B1` | Offset $02. Trigger. |
| `15:F4BC` | `E0 F4` | `15` | `15:F4E0` | `15:F4B1` | Offset $04. Notify sides. |
| `15:F4BE` | `EF F4` | `15` | `15:F4EF` | `15:F4B1` | Offset $06. Wait. |
| `15:F5F7` | `FD F5` | `15` | `15:F5FD` | `15:F5F4` | Offset $00. Initialize. |
| `15:F5F9` | `2F F6` | `15` | `15:F62F` | `15:F5F4` | Offset $02. Read command. |
| `15:F5FB` | `A5 F7` | `15` | `15:F7A5` | `15:F5F4` | Offset $04. Retire. |
| `15:F651` | `5B F6` | `15` | `15:F65B` | `15:F640` | Offset $00. Inactive. |
| `15:F653` | `60 F6` | `15` | `15:F660` | `15:F640` | Offset $02. Move outward. |
| `15:F655` | `E4 F6` | `15` | `15:F6E4` | `15:F640` | Offset $04. Hold. |
| `15:F657` | `F4 F6` | `15` | `15:F6F4` | `15:F640` | Offset $06. Descend. |
| `15:F659` | `5B F6` | `15` | `15:F65B` | `15:F640` | Offset $08. Interrupt. |
| `15:F66D` | `71 F6` | `15` | `15:F671` | `15:F665` | Offset $00. Start. |
| `15:F66F` | `96 F6` | `15` | `15:F696` | `15:F665` | Offset $02. Move. |
| `15:F703` | `09 F7` | `15` | `15:F709` | `15:F6F9` | Offset $00. Prepare. |
| `15:F705` | `29 F7` | `15` | `15:F729` | `15:F6F9` | Offset $02. Jitter. |
| `15:F707` | `60 F7` | `15` | `15:F760` | `15:F6F9` | Offset $04. Fall. |
| `15:F7AA` | `B0 F7` | `15` | `15:F7B0` | `15:F7A7` | Offset $00. Test selector. |
| `15:F7AC` | `C7 F7` | `15` | `15:F7C7` | `15:F7A7` | Offset $02. Wait. |
| `15:F7AE` | `D0 F7` | `15` | `15:F7D0` | `15:F7A7` | Offset $04. Acknowledge. |
| `15:F0D7` | `7F D9` | `06` | `06:D97F` | `15:F0D6` | Parent descriptor. |
| `15:F1CA` | `B1 D9` | `06` | `06:D9B1` | `15:F1C9` | Eight initial drift counts. |
| `15:F255` | `B9 D9` | `06` | `06:D9B9` | `15:F254` | Eight paired drift counts. |
| `15:F7EC` | `C1 D9` | `06` | `06:D9C1` | `15:F7EB` | Left selector row. |
| `15:F7F5` | `C7 D9` | `06` | `06:D9C7` | `15:F7F4` | Right selector row. |
| `15:F46E` | `CD D9` | `06` | `06:D9CD` | `15:F46D` | Eight volley rows of six bytes. |
| `15:F740` | `FD D9` | `06` | `06:D9FD` | `15:F73F` | Eight signed Y offsets. |
| `15:F88E` | `2F D9` | `06` | `06:D92F` | `15:F88D` | Side terrain records. |
| `15:F8AB` | `89 D9` | `06` | `06:D989` | `15:F8AA` | Side contact records. |
| `15:F0EA` | `47 F5` | `15` | `15:F547` | `15:F0E9` | First side request. |
| `15:F0F1` | `47 F5` | `15` | `15:F547` | `15:F0F0` | Second side request. |
| `15:F463` | `30 F8` | `15` | `15:F830` | `15:F462` | Volley projectile helper. |
| `15:F6C2` | `30 F8` | `15` | `15:F830` | `15:F6C1` | Deployment projectile helper. |
| `80:FC48` | `2B FE` | `80` | `80:FE2B` | `80:D225` | Separate type-3 $5D actor. |
| `80:FE2C` | `A3 B5 29` | encoded | `29:B5A3` | `80:FE2B` | Hazard controller. |
| `29:B5A8` | `AE B5` | `29` | `29:B5AE` | `29:B5A5` | Offset $00. Initialize. |
| `29:B5AA` | `07 B6` | `29` | `29:B607` | `29:B5A5` | Offset $02. Run. |
| `29:B5AC` | `D5 B6` | `29` | `29:B6D5` | `29:B5A5` | Offset $04. Release. |
| `29:B5B9` | `F7 B5` | `29` | `29:B5F7` | `29:B5B0` | Raise the ready byte. |
| `29:B60C` | `12 B6` | `29` | `29:B612` | `29:B609` | Offset $00. Receive. |
| `29:B60E` | `42 B6` | `29` | `29:B642` | `29:B609` | Offset $02. Act. |
| `29:B610` | `C9 B6` | `29` | `29:B6C9` | `29:B609` | Offset $04. Countdown. |
| `80:FA8B` | `6A FB` | `80` | `80:FB6A` | `80:D1BE` | Projectile $2A uses its own table. |
| `80:FB6B` | `D6 CC 29` | encoded | `29:CCD6` | `80:FB6A` | Enter the parameter router. |
| `29:CCDB` | `E3 CC` | `29` | `29:CCE3` | `29:CCD8` | Offset $00. Deploy. |
| `29:CCDD` | `6B CD` | `29` | `29:CD6B` | `29:CCD8` | Offset $02. Secondary 2. |
| `29:CCDF` | `6B CD` | `29` | `29:CD6B` | `29:CCD8` | Offset $04. Secondary 4. |
| `29:CCE1` | `33 CE` | `29` | `29:CE33` | `29:CCD8` | Offset $06. Volley. |
| `29:CCEA` | `18 CD` | `29` | `29:CD18` | `29:CCE5` | Active deployment projectile. |
| `29:CE38` | `3E CE` | `29` | `29:CE3E` | `29:CE35` | Offset $00. Setup. |
| `29:CE3A` | `8E CE` | `29` | `29:CE8E` | `29:CE35` | Offset $02. Move. |
| `29:CE3C` | `32 CD` | `29` | `29:CD32` | `29:CE35` | Offset $04. Retire. |
| `29:CE5F` | `97 E1` | `06` | `06:E197` | `29:CE5E` | Eight four-word projectile records. |
| `29:B64E` | `56 B6` | `29` | `29:B656` | `29:B644` | Offset $00. Start. |
| `29:B650` | `74 B6` | `29` | `29:B674` | `29:B644` | Offset $02. Transition. |
| `29:B652` | `97 B6` | `29` | `29:B697` | `29:B644` | Offset $04. Travel. |
| `29:B654` | `B7 B6` | `29` | `29:B6B7` | `29:B644` | Offset $06. Range check. |
| `15:F426` | `E5 DA 00` | encoded | `00:DAE5` | `15:F425` | Arena actor allocation. |
| `15:F834` | `1C DB 00` | encoded | `00:DB1C` | `15:F833` | Projectile pool allocation. |
| `15:F54B` | `E5 DA 00` | encoded | `00:DAE5` | `15:F54A` | Side allocation. |
| `15:F1AE` | `8C F5` | `15` | `15:F58C` | `15:F1AD` | Shared weapon response after each parent action. |
| `15:F8CD` | `DD F8` | `15` | `15:F8DD` | `15:F8CC` | Interrupt on player overlap. |
| `15:F224` | `67 F5` | `15` | `15:F567` | `15:F223` | Command both side positions. |
| `15:F0C0` | `6D E2 00` | encoded | `00:E26D` | `15:F0BF` | Common parent presentation path. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:D9C1` | `0359C1` | `15:F7EB` | 6 | 1 | 1 | 6 | Left side lengths one through six. The request loop steps by two and includes the final odd offset. |
| `06:D9C7` | `0359C7` | `15:F7F4` | 6 | 1 | 1 | 6 | Right side lengths six through one. Both sides together request five effects across every column. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:DB94

Stage directory lookup.

```asm
; Source    M   X   Instruction       Interpretation
00:DB94  16   8   SEP #$30
00:DB96   8   8   LDA #$29
00:DB98   8   8   PHA
00:DB99   8   8   PLB               ; DBR becomes $29.
00:DB9A   8   8   LDA $1FAD
00:DB9D   8   8   ASL A
00:DB9E   8   8   TAX
00:DB9F   8   8   REP #$20
00:DBA1  16   8   LDA $D3D1,X       ; Read word at $D3D1 + twice stage $0B. The last seven-byte event starts at $29:FD28.
00:DBA4  16   8   STA $10
```

### 80:D211

Enemy dispatch in the assigned LoROM mirror.

```asm
; Source    M   X   Instruction       Interpretation
80:D211   8   8   REP #$20
80:D213  16   8   LDA $05
80:D215  16   8   STA $22
80:D217  16   8   LDA $08
80:D219  16   8   STA $24
80:D21B  16   8   SEP #$20
80:D21D   8   8   LDA #$80
80:D21F   8   8   TRB $0E           ; Clear presentation bit 7.
80:D221   8   8   LDA $0A
80:D223   8   8   ASL A
80:D224   8   8   TAX
80:D225   8   8   JMP ($FB8E,X)     ; Byte X holds twice ID $59, selecting $FB8E+$B2.
```

### 80:FE17

Type-3 $59 bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FE17   8   8   JSL $15F000       ; Enter bank $15 with the actor direct page and byte A/X, then return to the scheduler.
80:FE1B   8   8   RTS
```

### 15:F000

Route by parameter.

```asm
; Source    M   X   Instruction       Interpretation
15:F000   8   8   LDX $0B
15:F002   8   8   JMP ($F005,X)     ; Parameter 0 owns the fight. Even offsets 2 and 4 share the side controller.
```

### 15:F00B

Parent lifetime.

```asm
; Source    M   X   Instruction       Interpretation
15:F00B   8   8   LDX $01
15:F00D   8   8   JMP ($F010,X)     ; Four program-bank words indexed by +$01.
```

### 15:F018

Introduction.

```asm
; Source    M   X   Instruction       Interpretation
15:F018   8   8   LDX $02
15:F01A   8   8   JMP ($F01D,X)     ; Six offsets from 0 to $0A.
```

### 15:F029

Room lock setup.

```asm
; Source    M   X   Instruction       Interpretation
15:F029   8   8   LDA #$30
15:F02B   8   8   STA $0A7A
15:F02E   8   8   JSL $08DCDD
15:F032   8   8   REP #$20
15:F034  16   8   LDA #$0C00
15:F037  16   8   STA $1E6E         ; Set both X limits and both Y limits to $0C00.
15:F03A  16   8   STA $1E70
15:F03D  16   8   STA $1E78
15:F040  16   8   STA $1E7E
15:F043  16   8   SEP #$20
15:F045   8   8   LDA #$02
15:F047   8   8   STA $1F18
15:F04A   8   8   LDA #$62
15:F04C   8   8   JSL $00849D
15:F050   8   8   LDA $001F39
15:F054   8   8   BEQ $15:F05C
15:F056   8   8   LDA #$26
15:F058   8   8   JSL $008457
15:F05C   8   8   LDA #$02
15:F05E   8   8   STA $02           ; Continue at offset 2 before the service tail.
15:F060   8   8   JML $00AD18
```

### 15:F064

Wait for $0040 to clear.

```asm
; Source    M   X   Instruction       Interpretation
15:F064   8   8   LDA $0040
15:F067   8   8   BNE $15:F0C3      ; Nonzero returns without advancing.
15:F069   8   8   JSL $00DA22
15:F06D   8   8   STZ $01           ; Undo the generic initializer's lifetime change.
15:F06F   8   8   STZ $38
15:F071   8   8   STZ $1F5E
15:F074   8   8   STZ $27           ; Begin with empty health.
15:F076   8   8   LDA #$04
15:F078   8   8   STA $26
15:F07A   8   8   LDA #$1E
15:F07C   8   8   STA $28
15:F07E   8   8   LDA #$01
15:F080   8   8   STA $2F
15:F082   8   8   STA $0E
15:F084   8   8   LDA #$0A
15:F086   8   8   STA $1E99
15:F089   8   8   STA $1EAA
15:F08C   8   8   STZ $36
15:F08E   8   8   STZ $37
15:F090   8   8   STZ $00C9
15:F093   8   8   LDA #$02
15:F095   8   8   STA $00CA
15:F098   8   8   LDA #$1F
15:F09A   8   8   STA $00CB
15:F09D   8   8   STA $00CC
15:F0A0   8   8   STA $00CD
15:F0A3   8   8   REP #$20
15:F0A5  16   8   LDA #$0C78
15:F0A8  16   8   STA $05
15:F0AA  16   8   LDA #$0B40
15:F0AD  16   8   STA $08           ; Set the initial staging position to ($0C78,$0B40).
15:F0AF  16   8   LDA #$0668
15:F0B2  16   8   STA $12
15:F0B4  16   8   LDA #$0538
15:F0B7  16   8   STA $14
15:F0B9  16   8   SEP #$20
15:F0BB   8   8   LDA #$04
15:F0BD   8   8   STA $02
15:F0BF   8   8   JML $00E26D
```

### 15:F0C3

Busy return.

```asm
; Source    M   X   Instruction       Interpretation
15:F0C3   8   8   RTL               ; Preserve the current introduction step.
```

### 15:F0C4

Establish the fight coordinates.

```asm
; Source    M   X   Instruction       Interpretation
15:F0C4   8   8   REP #$20
15:F0C6  16   8   LDA #$0C78
15:F0C9  16   8   STA $05
15:F0CB  16   8   LDA #$0BE8
15:F0CE  16   8   STA $08           ; Restart Y at $0BE8.
15:F0D0  16   8   LDA #$0CB0
15:F0D3  16   8   STA $1F55
15:F0D6  16   8   LDA #$D97F
15:F0D9  16   8   STA $20           ; Install the $D97F contact pointer.
15:F0DB  16   8   TDC
15:F0DC  16   8   STA $1F1F         ; Publish the parent slot.
15:F0DF  16   8   STZ $1C
15:F0E1  16   8   SEP #$20
15:F0E3   8   8   STZ $1F
15:F0E5   8   8   STZ $1E
15:F0E7   8   8   LDA #$02
15:F0E9   8   8   JSR $F547         ; Request role 2. The allocator returns word X.
```

### 15:F0EC

Save both side links.

```asm
; Source    M   X   Instruction       Interpretation
15:F0EC   8  16   STX $39           ; Store the first returned X without testing success.
15:F0EE   8  16   LDA #$04
15:F0F0   8  16   JSR $F547
15:F0F3   8  16   STX $3B           ; Same unchecked word store for role 4.
15:F0F5   8  16   SEP #$10          ; Restore byte indexes before resetting the commands.
15:F0F7   8   8   STZ $1F53
15:F0FA   8   8   STZ $1F54
15:F0FD   8   8   LDA #$06
15:F0FF   8   8   STA $02
15:F101   8   8   RTL
```

### 15:F102

Entrance drop.

```asm
; Source    M   X   Instruction       Interpretation
15:F102   8   8   REP #$21
15:F104  16   8   LDA $08
15:F106  16   8   ADC #$0002
15:F109  16   8   STA $08
15:F10B  16   8   CMP #$0C28        ; Exact target $0C28 after 32 additions of 2.
15:F10E  16   8   SEP #$20
15:F110   8   8   BNE $15:F116
15:F112   8   8   LDA #$08
15:F114   8   8   STA $02
15:F116   8   8   JML $00E26D
```

### 15:F11A

Lower the three equal counters.

```asm
; Source    M   X   Instruction       Interpretation
15:F11A   8   8   LDA $09CC
15:F11D   8   8   LSR A
15:F11E   8   8   BCC $15:F137      ; Only odd global frames subtract 1 from the initial 31.
15:F120   8   8   LDA $00CB
15:F123   8   8   DEC A
15:F124   8   8   STA $00CB
15:F127   8   8   STA $00CC
15:F12A   8   8   STA $00CD
15:F12D   8   8   BNE $15:F137
15:F12F   8   8   LDA #$02
15:F131   8   8   STA $33           ; Prime the two-update health cadence at zero.
15:F133   8   8   LDA #$0A
15:F135   8   8   STA $02
15:F137   8   8   JML $00E26D
```

### 15:F13B

Health fill.

```asm
; Source    M   X   Instruction       Interpretation
15:F13B   8   8   DEC $33
15:F13D   8   8   BNE $15:F16E
15:F13F   8   8   LDA #$02
15:F141   8   8   STA $33
15:F143   8   8   LDA $27
15:F145   8   8   AND #$7F
15:F147   8   8   CMP #$20          ; Test the low seven bits before incrementing. Starting at zero takes 32 increments and one further comparison.
15:F149   8   8   BEQ $15:F156
15:F14B   8   8   INC A
15:F14C   8   8   ORA #$80
15:F14E   8   8   STA $27           ; Set bit 7 alongside each increment.
15:F150   8   8   LDA #$15
15:F152   8   8   JML $00851E
```

### 15:F156

Complete introduction.

```asm
; Source    M   X   Instruction       Interpretation
15:F156   8   8   JSL $08DD02
15:F15A   8   8   LDA $001F39
15:F15E   8   8   BEQ $15:F166
15:F160   8   8   LDA #$1B
15:F162   8   8   JSL $008457
15:F166   8   8   LDA #$02
15:F168   8   8   STA $01           ; Enter active lifetime 2 with zeroed action and substate.
15:F16A   8   8   STZ $02
15:F16C   8   8   STZ $03
15:F16E   8   8   JML $00E26D
```

### 15:F172

Active parent update.

```asm
; Source    M   X   Instruction       Interpretation
15:F172   8   8   LDA $09FF
15:F175   8   8   AND #$7F
15:F177   8   8   BNE $15:F17D
15:F179   8   8   LDA #$01
15:F17B   8   8   STA $30           ; Set exclusion when the player's low seven health bits are zero.
15:F17D   8   8   LDA $37
15:F17F   8   8   BNE $15:F18A
15:F181   8   8   STZ $00CB
15:F184   8   8   STZ $00CC
15:F187   8   8   STZ $00CD
15:F18A   8   8   REP #$20
15:F18C  16   8   LDA $08
15:F18E  16   8   SEC
15:F18F  16   8   SBC $09E0
15:F192  16   8   BMI $15:F1A2
15:F194  16   8   CMP #$0080
15:F197  16   8   BCC $15:F1A2
15:F199  16   8   LDA $08
15:F19B  16   8   SEC
15:F19C  16   8   SBC #$0080
15:F19F  16   8   STA $09E0         ; If boss Y minus player Y is nonnegative and at least 128, set player Y to boss Y minus 128.
15:F1A2  16   8   SEP #$20
15:F1A4   8   8   LDX $02
15:F1A6   8   8   JSR ($F1B0,X)     ; Call an action before player contact and the weapon scan.
15:F1A9   8   8   JSL $08D752
15:F1AD   8   8   JMP $F58C
```

### 15:F1BE

Drift budget.

```asm
; Source    M   X   Instruction       Interpretation
15:F1BE   8   8   LDA $03
15:F1C0   8   8   BNE $15:F1D5
15:F1C2   8   8   JSL $08CB42
15:F1C6   8   8   AND #$07
15:F1C8   8   8   TAX
15:F1C9   8   8   LDA $D9B1,X       ; Random low three bits choose one of eight counts from 8 through 23.
15:F1CC   8   8   STA $34
15:F1CE   8   8   LDA #$01
15:F1D0   8   8   STA $33           ; First countdown starts at 1.
15:F1D2   8   8   INC $03
15:F1D4   8   8   RTS
```

### 15:F1D5

End a drift segment.

```asm
; Source    M   X   Instruction       Interpretation
15:F1D5   8   8   DEC $33
15:F1D7   8   8   BNE $15:F1E7
15:F1D9   8   8   DEC $34
15:F1DB   8   8   BNE $15:F1E4      ; Only a nonfinal segment resamples speed.
15:F1DD   8   8   LDA #$02
15:F1DF   8   8   STA $02           ; Next action selects an attack.
15:F1E1   8   8   STZ $03
15:F1E3   8   8   RTS
```

### 15:F1E4

Resample then move.

```asm
; Source    M   X   Instruction       Interpretation
15:F1E4   8   8   JSR $F513
15:F1E7   8   8   JSL $00D9AF       ; The ordinary branch can enter here directly to keep velocity.
15:F1EB   8   8   RTS
```

### 15:F1EC

Initial phase attack thresholds.

```asm
; Source    M   X   Instruction       Interpretation
15:F1EC   8   8   LDA $38
15:F1EE   8   8   BNE $15:F204
15:F1F0   8   8   JSL $08CB42
15:F1F4   8   8   LDX #$04
15:F1F6   8   8   CMP #$6C          ; Unsigned roll $00..$6B selects action 4.
15:F1F8   8   8   BCC $15:F210
15:F1FA   8   8   LDX #$0A
15:F1FC   8   8   CMP #$AA          ; $6C..$A9 selects $0A. The remaining values select $0C.
15:F1FE   8   8   BCC $15:F210
15:F200   8   8   LDX #$0C
15:F202   8   8   BRA $15:F210
```

### 15:F204

Reduced action set and shared commit.

```asm
; Source    M   X   Instruction       Interpretation
15:F204   8   8   JSL $08CB42
15:F208   8   8   LDX #$0A
15:F20A   8   8   CMP #$30          ; With +$38 set, values below $30 select $0A, others $0C.
15:F20C   8   8   BCC $15:F210
15:F20E   8   8   LDX #$0C
15:F210   8   8   STX $02           ; Both phases store the chosen even offset.
15:F212   8   8   STZ $03
15:F214   8   8   RTS
```

### 15:F215

Deploy the pair.

```asm
; Source    M   X   Instruction       Interpretation
15:F215   8   8   LDA $03
15:F217   8   8   BNE $15:F226
15:F219   8   8   LDA #$02
15:F21B   8   8   STA $1F53
15:F21E   8   8   STA $1F54         ; Set both commands to 2.
15:F221   8   8   INC $03
15:F223   8   8   JMP $F567         ; Position linked slots once on entry.
```

### 15:F226

Wait for deployment.

```asm
; Source    M   X   Instruction       Interpretation
15:F226   8   8   LDA #$04
15:F228   8   8   CMP $1F53
15:F22B   8   8   BNE $15:F238
15:F22D   8   8   CMP $1F54         ; Require both command bytes to equal 4.
15:F230   8   8   BNE $15:F238
15:F232   8   8   LDA #$06
15:F234   8   8   STA $02
15:F236   8   8   STZ $03
15:F238   8   8   RTS
```

### 15:F239

One-update handoff.

```asm
; Source    M   X   Instruction       Interpretation
15:F239   8   8   LDA #$08
15:F23B   8   8   STA $02           ; Advance from action 6 to action 8.
15:F23D   8   8   STZ $03
15:F23F   8   8   RTS
```

### 15:F240

Side attack substates.

```asm
; Source    M   X   Instruction       Interpretation
15:F240   8   8   LDX $03
15:F242   8   8   JMP ($F245,X)     ; Dispatch four steps through +$03.
```

### 15:F24D

Second drift budget.

```asm
; Source    M   X   Instruction       Interpretation
15:F24D   8   8   JSL $08CB42
15:F251   8   8   AND #$07
15:F253   8   8   TAX
15:F254   8   8   LDA $D9B9,X       ; Choose among eight counts from 4 through 13.
15:F257   8   8   STA $34
15:F259   8   8   LDA #$01
15:F25B   8   8   STA $33
15:F25D   8   8   LDA #$02
15:F25F   8   8   STA $03
15:F261   8   8   RTS
```

### 15:F262

Count segments and issue descent.

```asm
; Source    M   X   Instruction       Interpretation
15:F262   8   8   DEC $33
15:F264   8   8   BNE $15:F27A
15:F266   8   8   DEC $34
15:F268   8   8   BNE $15:F277
15:F26A   8   8   LDA #$06
15:F26C   8   8   STA $1F53         ; Set both commands to 6 at expiry.
15:F26F   8   8   STA $1F54
15:F272   8   8   LDA #$04
15:F274   8   8   STA $03
15:F276   8   8   RTS
```

### 15:F277

Short drift motion.

```asm
; Source    M   X   Instruction       Interpretation
15:F277   8   8   JSR $F513
15:F27A   8   8   JSL $00D9AF       ; Apply the selected velocity unless expiry already changed the commands.
15:F27E   8   8   RTS
```

### 15:F27F

Both sides report 8.

```asm
; Source    M   X   Instruction       Interpretation
15:F27F   8   8   LDA #$08
15:F281   8   8   CMP $1F53
15:F284   8   8   BNE $15:F290
15:F286   8   8   CMP $1F54
15:F289   8   8   BNE $15:F290
15:F28B   8   8   STZ $02           ; Return to drift without moving the arena.
15:F28D   8   8   STZ $03
15:F28F   8   8   RTS
```

### 15:F290

Check for two zero responses.

```asm
; Source    M   X   Instruction       Interpretation
15:F290   8   8   LDA $1F53
15:F293   8   8   ORA $1F54
15:F296   8   8   BNE $15:F2BA      ; Mixed responses keep waiting.
15:F298   8   8   REP #$20
15:F29A  16   8   LDA #$0C10
15:F29D  16   8   STA $002C
15:F2A0  16   8   LDA $1F55
15:F2A3  16   8   SEC
15:F2A4  16   8   SBC #$0100
15:F2A7  16   8   STA $002E
15:F2AA  16   8   SEP #$20
15:F2AC   8   8   LDA #$08
15:F2AE   8   8   JSL $2AA811       ; Invoke $2A:A811 with selector 8 before beginning the shift.
15:F2B2   8   8   LDA #$08
15:F2B4   8   8   STA $34
15:F2B6   8   8   LDA #$06
15:F2B8   8   8   STA $03
15:F2BA   8   8   RTS
```

### 15:F2BB

Raise the arena.

```asm
; Source    M   X   Instruction       Interpretation
15:F2BB   8   8   REP #$20
15:F2BD  16   8   DEC $08           ; Subtract 2 from parent Y and the shared Y reference each update.
15:F2BF  16   8   DEC $08
15:F2C1  16   8   DEC $1F55
15:F2C4  16   8   DEC $1F55
15:F2C7  16   8   LDA $1E78
15:F2CA  16   8   SEC
15:F2CB  16   8   SBC #$0002
15:F2CE  16   8   STA $1E78         ; Move both vertical limits in lockstep for eight updates.
15:F2D1  16   8   STA $1E7E
15:F2D4  16   8   SEP #$20
15:F2D6   8   8   DEC $34
15:F2D8   8   8   BNE $15:F31F
15:F2DA   8   8   REP #$20
15:F2DC  16   8   LDA #$0C10
15:F2DF  16   8   STA $002C
15:F2E2  16   8   LDA $1F55
15:F2E5  16   8   CLC
15:F2E6  16   8   ADC #$0040
15:F2E9  16   8   STA $002E
15:F2EC  16   8   SEP #$20
15:F2EE   8   8   LDA #$09
15:F2F0   8   8   JSL $2AA811
15:F2F4   8   8   REP #$20
15:F2F6  16   8   LDA #$0C10
15:F2F9  16   8   STA $2C           ; This is direct page +$2C, unlike absolute $002C at $F2DF.
15:F2FB  16   8   LDA $1F55
15:F2FE  16   8   CLC
15:F2FF  16   8   ADC #$0050
15:F302  16   8   STA $002E
15:F305  16   8   SEP #$20
15:F307   8   8   LDA #$08
15:F309   8   8   JSL $2AA811
15:F30D   8   8   REP #$20
15:F30F  16   8   LDA $1E78
15:F312  16   8   CMP #$0200        ; Only exact $0200 increments +$38. From $0C00 this would require 160 uninterrupted 16-pixel shifts.
15:F315  16   8   SEP #$20
15:F317   8   8   BNE $15:F31B
15:F319   8   8   INC $38
15:F31B   8   8   STZ $02
15:F31D   8   8   STZ $03
15:F31F   8   8   RTS
```

### 15:F320

Horizontal charge substates.

```asm
; Source    M   X   Instruction       Interpretation
15:F320   8   8   LDX $03
15:F322   8   8   JMP ($F325,X)     ; Five entries cover startup, ramp, travel, return and recovery.
```

### 15:F32F

Choose the initial direction.

```asm
; Source    M   X   Instruction       Interpretation
15:F32F   8   8   REP #$30
15:F331  16  16   LDX #$0200
15:F334  16  16   LDA $09DD
15:F337  16  16   CMP #$0C80        ; Player X below $0C80 selects signed $FE00. Otherwise use $0200.
15:F33A  16  16   BCS $15:F33F
15:F33C  16  16   LDX #$FE00
15:F33F  16  16   STX $1A
15:F341  16  16   STZ $1C
15:F343  16  16   SEP #$30
15:F345   8   8   LDA #$20
15:F347   8   8   STA $1F
15:F349   8   8   STZ $1E
15:F34B   8   8   STZ $00CB
15:F34E   8   8   STZ $00CC
15:F351   8   8   STZ $00CD
15:F354   8   8   INC $37
15:F356   8   8   STZ $36
15:F358   8   8   STZ $28           ; Set +$28 to zero and preserve the ramp via +$37.
15:F35A   8   8   LDA #$02
15:F35C   8   8   STA $03
15:F35E   8   8   RTS
```

### 15:F35F

Ramp up.

```asm
; Source    M   X   Instruction       Interpretation
15:F35F   8   8   LDA $00CB
15:F362   8   8   INC A
15:F363   8   8   INC A
15:F364   8   8   STA $00CB
15:F367   8   8   CMP #$20          ; Advance by two until 32, then leave 31.
15:F369   8   8   BNE $15:F372
15:F36B   8   8   DEC $00CB
15:F36E   8   8   LDA #$04
15:F370   8   8   STA $03
15:F372   8   8   RTS
```

### 15:F373

Outbound negative velocity.

```asm
; Source    M   X   Instruction       Interpretation
15:F373   8   8   LDA $1B
15:F375   8   8   BPL $15:F37D
15:F377   8   8   JSL $00D919       ; Use the negative acceleration variant.
15:F37B   8   8   BRA $15:F381
```

### 15:F37D

Outbound positive velocity and impact.

```asm
; Source    M   X   Instruction       Interpretation
15:F37D   8   8   JSL $00D93A
15:F381   8   8   REP #$20
15:F383  16   8   JSR $F5E9
15:F386  16   8   CMP #$0400        ; At magnitude $0400 or above clear acceleration.
15:F389  16   8   SEP #$20
15:F38B   8   8   BCC $15:F38F
15:F38D   8   8   STZ $1F
15:F38F   8   8   JSL $08CD5E
15:F393   8   8   LDA $2B
15:F395   8   8   BIT #$03          ; Either horizontal collision bit reverses the word velocity.
15:F397   8   8   BEQ $15:F3B9
15:F399   8   8   LDA #$1E
15:F39B   8   8   JSL $08DF87
15:F39F   8   8   LDA #$22
15:F3A1   8   8   JSL $00851E
15:F3A5   8   8   REP #$20
15:F3A7  16   8   LDA $1A
15:F3A9  16   8   EOR #$FFFF
15:F3AC  16   8   INC A
15:F3AD  16   8   STA $1A
15:F3AF  16   8   SEP #$20
15:F3B1   8   8   LDA #$20
15:F3B3   8   8   STA $1F
15:F3B5   8   8   LDA #$06
15:F3B7   8   8   STA $03           ; Enter return step 6.
15:F3B9   8   8   RTS
```

### 15:F3BA

Return with negative velocity.

```asm
; Source    M   X   Instruction       Interpretation
15:F3BA   8   8   LDA $1B
15:F3BC   8   8   BPL $15:F3C4
15:F3BE   8   8   JSL $00D93A       ; Select the opposite acceleration variant.
15:F3C2   8   8   BRA $15:F3C8
```

### 15:F3C4

Return with positive velocity and common target test.

```asm
; Source    M   X   Instruction       Interpretation
15:F3C4   8   8   JSL $00D919
15:F3C8   8   8   REP #$20
15:F3CA  16   8   JSR $F5E9
15:F3CD  16   8   CMP #$0200        ; Stop acceleration below magnitude $0200.
15:F3D0  16   8   BCS $15:F3D6
15:F3D2  16   8   LDX #$00
15:F3D4  16   8   STX $1F
15:F3D6  16   8   LDA $05
15:F3D8  16   8   SEC
15:F3D9  16   8   SBC #$0C78
15:F3DC  16   8   BPL $15:F3E2
15:F3DE  16   8   EOR #$FFFF
15:F3E1  16   8   INC A
15:F3E2  16   8   CMP #$0004        ; Snap to $0C78 only at absolute distance below four pixels.
15:F3E5  16   8   BCS $15:F3F4
15:F3E7  16   8   LDA #$0C78
15:F3EA  16   8   STA $05
15:F3EC  16   8   SEP #$20
15:F3EE   8   8   STZ $1F
15:F3F0   8   8   LDA #$08
15:F3F2   8   8   STA $03
15:F3F4   8   8   SEP #$20
15:F3F6   8   8   RTS
```

### 15:F3F7

Recover from the charge.

```asm
; Source    M   X   Instruction       Interpretation
15:F3F7   8   8   LDA $00CB
15:F3FA   8   8   DEC A
15:F3FB   8   8   DEC A
15:F3FC   8   8   STA $00CB
15:F3FF   8   8   BPL $15:F416
15:F401   8   8   STZ $00CB
15:F404   8   8   STZ $37           ; Clear the ramp latch after the counter goes negative.
15:F406   8   8   LDA #$1E
15:F408   8   8   STA $28
15:F40A   8   8   LDA #$00
15:F40C   8   8   LDX $38
15:F40E   8   8   BNE $15:F412
15:F410   8   8   LDA #$04
15:F412   8   8   STA $02           ; Select paired deployment when +$38 is zero, otherwise drift.
15:F414   8   8   STZ $03
15:F416   8   8   RTS
```

### 15:F417

Separate hazard attack.

```asm
; Source    M   X   Instruction       Interpretation
15:F417   8   8   LDX $03
15:F419   8   8   JMP ($F41C,X)     ; Three offsets for request, volley and wait.
```

### 15:F422

Request a separate actor.

```asm
; Source    M   X   Instruction       Interpretation
15:F422   8   8   STZ $1F57         ; Reset the handshake then call the enemy allocator.
15:F425   8   8   JSL $00DAE5
```

### 15:F429

Admission result.

```asm
; Source    M   X   Instruction       Interpretation
15:F429   8  16   BNE $15:F43A      ; Allocation failure takes the reset branch.
15:F42B   8  16   INC $0000,X
15:F42E   8  16   LDA #$5D
15:F430   8  16   STA $000A,X       ; Assign ID $5D on success.
15:F433   8  16   SEP #$10
15:F435   8   8   LDA #$02
15:F437   8   8   STA $03
15:F439   8   8   RTS
```

### 15:F43A

Declined admission.

```asm
; Source    M   X   Instruction       Interpretation
15:F43A   8  16   SEP #$10
15:F43C   8   8   BRA $15:F4A2      ; Return to action zero through $F4A2.
```

### 15:F43E

Six projectile requests.

```asm
; Source    M   X   Instruction       Interpretation
15:F43E   8   8   LDA $1F57
15:F441   8   8   BEQ $15:F498      ; Wait for $1F57 nonzero.
15:F443   8   8   JSL $08CB42
15:F447   8   8   AND #$07
15:F449   8   8   ASL A
15:F44A   8   8   STA $0002
15:F44D   8   8   ASL A
15:F44E   8   8   CLC
15:F44F   8   8   ADC $0002         ; Multiply a three-bit draw by six to choose a row.
15:F452   8   8   STA $0002
15:F455   8   8   STZ $0003
15:F458   8   8   REP #$10
15:F45A   8  16   LDA #$06
15:F45C   8  16   PHA
15:F45D   8  16   LDX #$0000
15:F460   8  16   LDA #$06
15:F462   8  16   JSR $F830
15:F465   8  16   CPX #$0000        ; The guard tests X against zero. Exhaustion instead leaves $1518.
15:F468   8  16   BEQ $15:F473
15:F46A   8  16   LDY $0002
15:F46D   8  16   LDA $D9CD,Y
15:F470   8  16   STA $0037,X       ; Write one pattern byte at +$37, then consume the row in order.
15:F473   8  16   INC $0002
15:F476   8  16   PLA
15:F477   8  16   DEC A
15:F478   8  16   BNE $15:F45C      ; Repeat for all six columns.
15:F47A   8  16   REP #$30
15:F47C  16  16   LDX #$0200
15:F47F  16  16   LDA $09DD
15:F482  16  16   CMP #$0C80
15:F485  16  16   BCS $15:F48A
15:F487  16  16   LDX #$FE00
15:F48A  16  16   STX $1A
15:F48C  16  16   STZ $1C
15:F48E  16  16   SEP #$30
15:F490   8   8   LDA #$01
15:F492   8   8   STA $33
15:F494   8   8   LDA #$04
15:F496   8   8   STA $03
15:F498   8   8   RTS
```

### 15:F499

Poll completion between drift segments.

```asm
; Source    M   X   Instruction       Interpretation
15:F499   8   8   DEC $33
15:F49B   8   8   BNE $15:F4AA
15:F49D   8   8   LDA $1F57
15:F4A0   8   8   BPL $15:F4A7      ; A negative $1F57 ends this action.
15:F4A2   8   8   STZ $02
15:F4A4   8   8   STZ $03
15:F4A6   8   8   RTS
```

### 15:F4A7

Resume drift pending completion.

```asm
; Source    M   X   Instruction       Interpretation
15:F4A7   8   8   JSR $F513
15:F4AA   8   8   JSL $00D9AF       ; Keep moving between polls.
15:F4AE   8   8   RTS
```

### 15:F4AF

Parent defeat sequence.

```asm
; Source    M   X   Instruction       Interpretation
15:F4AF   8   8   LDX $02
15:F4B1   8   8   JSR ($F4B8,X)     ; Four indexed calls share the common presentation tail.
15:F4B4   8   8   JML $00E26D
```

### 15:F4C0

Begin defeat.

```asm
; Source    M   X   Instruction       Interpretation
15:F4C0   8   8   JSL $2AC082
15:F4C4   8   8   LDA #$1E
15:F4C6   8   8   STA $33           ; Wait 30 updates.
15:F4C8   8   8   LDA #$02
15:F4CA   8   8   STA $02
15:F4CC   8   8   RTS
```

### 15:F4CD

Defeat service calls.

```asm
; Source    M   X   Instruction       Interpretation
15:F4CD   8   8   DEC $33
15:F4CF   8   8   BNE $15:F4DF
15:F4D1   8   8   JSL $2AC0AE
15:F4D5   8   8   LDA #$38
15:F4D7   8   8   JSL $02E7B4       ; Request dialogue $38 after the first 30-count hold. A failed allocation leaves the old sign at $1F3F.
15:F4DB   8   8   LDA #$04
15:F4DD   8   8   STA $02
15:F4DF   8   8   RTS
```

### 15:F4E0

Request side retirement.

```asm
; Source    M   X   Instruction       Interpretation
15:F4E0   8   8   LDA $1F3F
15:F4E3   8   8   BMI $15:F4EE      ; Wait for bit 7 clear.
15:F4E5   8   8   LDA #$01
15:F4E7   8   8   STA $1F5E         ; Set $1F5E to 1.
15:F4EA   8   8   LDA #$06
15:F4EC   8   8   STA $02
15:F4EE   8   8   RTS
```

### 15:F4EF

Wait for an acknowledgement.

```asm
; Source    M   X   Instruction       Interpretation
15:F4EF   8   8   LDA $1F5E
15:F4F2   8   8   BPL $15:F4FE      ; One negative reply advances the parent. Both sides share this byte.
15:F4F4   8   8   STZ $33
15:F4F6   8   8   LDA #$06
15:F4F8   8   8   STA $01
15:F4FA   8   8   STZ $02
15:F4FC   8   8   STZ $03
15:F4FE   8   8   RTS
```

### 15:F4FF

Poll final sequence.

```asm
; Source    M   X   Instruction       Interpretation
15:F4FF   8   8   LDA $33
15:F501   8   8   BMI $15:F507      ; A negative +$33 bypasses the service.
15:F503   8   8   JML $2ABFCB
```

### 15:F507

Release parent.

```asm
; Source    M   X   Instruction       Interpretation
15:F507   8   8   INC $1F36
15:F50A   8   8   LDA #$03
15:F50C   8   8   STA $1FAE         ; Write checkpoint 3 before clearing the slot.
15:F50F   8   8   JML $00DB5C
```

### 15:F513

Eight-update velocity picker.

```asm
; Source    M   X   Instruction       Interpretation
15:F513   8   8   LDA #$08
15:F515   8   8   STA $33
15:F517   8   8   JSL $08CB42
15:F51B   8   8   AND #$0F
15:F51D   8   8   REP #$10
15:F51F   8  16   LDY $05
15:F521   8  16   LDX #$0200
15:F524   8  16   CPY #$0CA8
15:F527   8  16   BNE $15:F52C
15:F529   8  16   LDX #$FE00
15:F52C   8  16   CMP #$06          ; Values 0..5 request +$0200 except at $0CA8.
15:F52E   8  16   BCC $15:F542
15:F530   8  16   LDX #$FE00
15:F533   8  16   CPY #$0C58
15:F536   8  16   BNE $15:F53B
15:F538   8  16   LDX #$0200
15:F53B   8  16   CMP #$0C
15:F53D   8  16   BCC $15:F542      ; Values 6..11 request -$0200 except at $0C58. Higher values stop.
15:F53F   8  16   LDX #$0000
15:F542   8  16   STX $1A
15:F544   8  16   SEP #$10
15:F546   8   8   RTS
```

### 15:F547

Allocate a linked actor.

```asm
; Source    M   X   Instruction       Interpretation
15:F547   8   8   STA $0000
15:F54A   8   8   JSL $00DAE5       ; The first call enters with byte X, the second with word X. The allocator returns word X on both paths.
```

### 15:F54E

Initialize a successful child.

```asm
; Source    M   X   Instruction       Interpretation
15:F54E   8  16   BNE $15:F566      ; A failed search skips the child writes, still returning X.
15:F550   8  16   INC $0000,X
15:F553   8  16   LDA #$59
15:F555   8  16   STA $000A,X       ; Reuse ID $59.
15:F558   8  16   LDA $0000
15:F55B   8  16   STA $000B,X
15:F55E   8  16   REP #$20
15:F560  16  16   TDC
15:F561  16  16   STA $003D,X       ; Copy the parent's direct-page address into child +$3D.
15:F564  16  16   SEP #$20
15:F566   8  16   RTS
```

### 15:F567

Position both slots by stored addresses.

```asm
; Source    M   X   Instruction       Interpretation
15:F567   8   8   REP #$30
15:F569  16  16   LDX $39
15:F56B  16  16   LDY $3B
15:F56D  16  16   LDA $05
15:F56F  16  16   SEC
15:F570  16  16   SBC #$0020
15:F573  16  16   STA $0005,X       ; Left X is parent X minus 32.
15:F576  16  16   CLC
15:F577  16  16   ADC #$0040
15:F57A  16  16   STA $0005,Y       ; Right X is parent X plus 32.
15:F57D  16  16   LDA $08
15:F57F  16  16   CLC
15:F580  16  16   ADC #$0003
15:F583  16  16   STA $0008,X
15:F586  16  16   STA $0008,Y       ; Both Y values equal parent Y plus 3.
15:F589  16  16   SEP #$30
15:F58B   8   8   RTS
```

### 15:F58C

Weapon hit response.

```asm
; Source    M   X   Instruction       Interpretation
15:F58C   8   8   JSL $08D79A
15:F590   8   8   BEQ $15:F5A2
15:F592   8   8   BMI $15:F5C4      ; A negative result routes to defeat. A positive result selects receiver 5.
15:F594   8   8   LDA #$21
15:F596   8   8   JSL $00851E
15:F59A   8   8   LDA #$3C
15:F59C   8   8   STA $36
15:F59E   8   8   LDA #$05
15:F5A0   8   8   STA $28
15:F5A2   8   8   LDA $36
15:F5A4   8   8   BEQ $15:F5C0
15:F5A6   8   8   DEC $36           ; Count down from 60 including the current update.
15:F5A8   8   8   BNE $15:F5AE
15:F5AA   8   8   LDA #$1E
15:F5AC   8   8   STA $28           ; Restore receiver $1E at zero.
15:F5AE   8   8   LDA $09CC
15:F5B1   8   8   LSR A
15:F5B2   8   8   LSR A
15:F5B3   8   8   BCC $15:F5C0
15:F5B5   8   8   LDA #$1F
15:F5B7   8   8   STA $00CB
15:F5BA   8   8   STA $00CC
15:F5BD   8   8   STA $00CD
15:F5C0   8   8   JML $00E26D
```

### 15:F5C4

Lethal branch.

```asm
; Source    M   X   Instruction       Interpretation
15:F5C4   8   8   LDA #$21
15:F5C6   8   8   JSL $00851E
15:F5CA   8   8   LDA #$01
15:F5CC   8   8   STA $1F1D         ; Set the shared combat lock.
15:F5CF   8   8   STZ $00C9
15:F5D2   8   8   STZ $00CA
15:F5D5   8   8   STZ $00CB
15:F5D8   8   8   STZ $00CC
15:F5DB   8   8   STZ $00CD
15:F5DE   8   8   STZ $37
15:F5E0   8   8   LDA #$04
15:F5E2   8   8   STA $01           ; Enter lifetime 4 and reset both action bytes.
15:F5E4   8   8   STZ $02
15:F5E6   8   8   STZ $03
15:F5E8   8   8   RTL
```

### 15:F5E9

Magnitude of X velocity.

```asm
; Source    M   X   Instruction       Interpretation
15:F5E9  16   8   LDA $1A
15:F5EB  16   8   BPL $15:F5F1
15:F5ED  16   8   EOR #$FFFF        ; Negate only negative words.
15:F5F0  16   8   INC A
15:F5F1  16   8   RTS
```

### 15:F5F2

Shared side actor lifetime.

```asm
; Source    M   X   Instruction       Interpretation
15:F5F2   8   8   LDX $01
15:F5F4   8   8   JMP ($F5F7,X)     ; Three program-bank targets.
```

### 15:F5FD

Side setup.

```asm
; Source    M   X   Instruction       Interpretation
15:F5FD   8   8   JSL $00DA22
15:F601   8   8   LDA $11
15:F603   8   8   CLC
15:F604   8   8   ADC #$04
15:F606   8   8   STA $11
15:F608   8   8   LDA $0B
15:F60A   8   8   AND #$04
15:F60C   8   8   ASL A
15:F60D   8   8   ASL A
15:F60E   8   8   ASL A
15:F60F   8   8   ASL A
15:F610   8   8   TSB $11           ; Role 4 contributes bit 6 to the flags.
15:F612   8   8   LDA #$04
15:F614   8   8   STA $27
15:F616   8   8   STA $26
15:F618   8   8   LDA #$04
15:F61A   8   8   STA $12
15:F61C   8   8   STA $2F
15:F61E   8   8   STZ $1F
15:F620   8   8   STZ $1E
15:F622   8   8   LDA #$FF
15:F624   8   8   STA $35           ; Initialize the selector to negative for a hidden side.
15:F626   8   8   LDA #$02
15:F628   8   8   STA $01
15:F62A   8   8   STZ $02
15:F62C   8   8   STZ $03
15:F62E   8   8   RTL
```

### 15:F62F

Route each side by command.

```asm
; Source    M   X   Instruction       Interpretation
15:F62F   8   8   LDA $1F5E
15:F632   8   8   BNE $15:F643      ; Nonzero $1F5E overrides normal activity.
15:F634   8   8   LDX $1F53
15:F637   8   8   LDA $0B
15:F639   8   8   CMP #$02
15:F63B   8   8   BEQ $15:F640
15:F63D   8   8   LDX $1F54         ; Role 4 uses $1F54. Role 2 retains $1F53.
15:F640   8   8   JMP ($F651,X)
```

### 15:F643

Start side retirement.

```asm
; Source    M   X   Instruction       Interpretation
15:F643   8   8   LDA #$04
15:F645   8   8   STA $01           ; Select lifetime 4 for the next update.
15:F647   8   8   STZ $02
15:F649   8   8   LDA $35
15:F64B   8   8   BMI $15:F65F
15:F64D   8   8   JML $00D859
```

### 15:F65B

Inactive or interrupted.

```asm
; Source    M   X   Instruction       Interpretation
15:F65B   8   8   LDA #$FF
15:F65D   8   8   STA $35           ; Either command 0 or 8 sets selector $FF.
15:F65F   8   8   RTL
```

### 15:F660

Deployment call.

```asm
; Source    M   X   Instruction       Interpretation
15:F660   8   8   JSR $F867
15:F663   8   8   LDX $02
15:F665   8   8   JSR ($F66D,X)     ; Run the motion step then disable the special interrupt test.
15:F668   8   8   STZ $3F
15:F66A   8   8   JMP $F895
```

### 15:F671

Launch outwards.

```asm
; Source    M   X   Instruction       Interpretation
15:F671   8   8   LDA #$00
15:F673   8   8   STA $35
15:F675   8   8   JSL $08C690
15:F679   8   8   REP #$20
15:F67B  16   8   LDA #$0400
15:F67E  16   8   LDX $0B
15:F680  16   8   CPX #$02
15:F682  16   8   BNE $15:F687
15:F684  16   8   LDA #$FC00
15:F687  16   8   STA $1A           ; Role 2 moves at -4 pixels per update and role 4 at +4.
15:F689  16   8   STZ $1C
15:F68B  16   8   SEP #$20
15:F68D   8   8   LDA #$04
15:F68F   8   8   STA $33           ; Test progress in groups of four updates.
15:F691   8   8   LDA #$02
15:F693   8   8   STA $02
15:F695   8   8   RTS
```

### 15:F696

Advance toward the wall.

```asm
; Source    M   X   Instruction       Interpretation
15:F696   8   8   JSL $00D9AF
15:F69A   8   8   DEC $33
15:F69C   8   8   BNE $15:F6E3
15:F69E   8   8   LDA #$04
15:F6A0   8   8   STA $33
15:F6A2   8   8   REP #$20
15:F6A4  16   8   LDA #$0C18
15:F6A7  16   8   LDX $0B
15:F6A9  16   8   CPX #$02
15:F6AB  16   8   BEQ $15:F6B0
15:F6AD  16   8   LDA #$0CE8
15:F6B0  16   8   CMP $05           ; Compare exact X against $0C18 or $0CE8 every fourth update.
15:F6B2  16   8   SEP #$20
15:F6B4   8   8   BEQ $15:F6BF
15:F6B6   8   8   INC $35           ; Advance selector while short of the target.
15:F6B8   8   8   LDA $35
15:F6BA   8   8   JSL $08C690
15:F6BE   8   8   RTS
```

### 15:F6BF

Reached target.

```asm
; Source    M   X   Instruction       Interpretation
15:F6BF   8   8   LDA #$00
15:F6C1   8   8   JSR $F830         ; Request projectile $2A subtype 0.
15:F6C4   8   8   SEP #$10
15:F6C6   8   8   LDA #$1E
15:F6C8   8   8   JSL $08DF87
15:F6CC   8   8   LDA #$22
15:F6CE   8   8   JSL $00851E
15:F6D2   8   8   STZ $02
15:F6D4   8   8   LDA #$04
15:F6D6   8   8   LDX $0B
15:F6D8   8   8   CPX #$02
15:F6DA   8   8   BEQ $15:F6E0
15:F6DC   8   8   STA $1F54         ; Role 4 reports command 4.
15:F6DF   8   8   RTS
```

### 15:F6E0

Other deployment return.

```asm
; Source    M   X   Instruction       Interpretation
15:F6E0   8   8   STA $1F53         ; Role 2 reports command 4.
15:F6E3   8   8   RTS
```

### 15:F6E4

Hold position.

```asm
; Source    M   X   Instruction       Interpretation
15:F6E4   8   8   LDA #$06
15:F6E6   8   8   STA $35           ; Both sides use selector 6 until commanded to descend.
15:F6E8   8   8   JSL $08C690
15:F6EC   8   8   JSR $F867
15:F6EF   8   8   STZ $3F
15:F6F1   8   8   JMP $F895
```

### 15:F6F4

Side descent.

```asm
; Source    M   X   Instruction       Interpretation
15:F6F4   8   8   JSR $F867
15:F6F7   8   8   LDX $02
15:F6F9   8   8   JSR ($F703,X)
15:F6FC   8   8   LDA #$01
15:F6FE   8   8   STA $3F           ; Enable special overlap handling after the step.
15:F700   8   8   JMP $F895
```

### 15:F709

Begin descent.

```asm
; Source    M   X   Instruction       Interpretation
15:F709   8   8   REP #$20
15:F70B  16   8   LDA $08
15:F70D  16   8   STA $39           ; Save Y before jitter.
15:F70F  16   8   STZ $1A
15:F711  16   8   LDA #$FDC0
15:F714  16   8   STA $1C           ; Load signed velocity $FDC0.
15:F716  16   8   SEP #$20
15:F718   8   8   LDA #$40
15:F71A   8   8   STA $1E
15:F71C   8   8   STZ $3B
15:F71E   8   8   LDA #$1E
15:F720   8   8   STA $3C           ; Start a 30-update predecrement timer.
15:F722   8   8   LDA #$02
15:F724   8   8   STA $02
15:F726   8   8   JMP $F7D9
```

### 15:F729

End jitter.

```asm
; Source    M   X   Instruction       Interpretation
15:F729   8   8   DEC $3C
15:F72B   8   8   BNE $15:F73A
15:F72D   8   8   REP #$20
15:F72F  16   8   LDA $39
15:F731  16   8   STA $08           ; Restore exact Y on expiry and enter the fall.
15:F733  16   8   SEP #$20
15:F735   8   8   LDA #$04
15:F737   8   8   STA $02
15:F739   8   8   RTS
```

### 15:F73A

Jitter loop.

```asm
; Source    M   X   Instruction       Interpretation
15:F73A   8   8   LDX $3B
15:F73C   8   8   STZ $0001
15:F73F   8   8   LDA $D9FD,X       ; Sign-extend an eight-entry offset from bank $06.
15:F742   8   8   BPL $15:F747
15:F744   8   8   DEC $0001
15:F747   8   8   STA $0000
15:F74A   8   8   REP #$20
15:F74C  16   8   LDA $0000
15:F74F  16   8   CLC
15:F750  16   8   ADC $39
15:F752  16   8   STA $08           ; Add to saved Y on each sample.
15:F754  16   8   SEP #$20
15:F756   8   8   INX
15:F757   8   8   CPX #$08
15:F759   8   8   BNE $15:F75D
15:F75B   8   8   LDX #$00
15:F75D   8   8   STX $3B
15:F75F   8   8   RTS
```

### 15:F760

Peer interruption.

```asm
; Source    M   X   Instruction       Interpretation
15:F760   8   8   LDA $1F54
15:F763   8   8   LDX $0B
15:F765   8   8   CPX #$02
15:F767   8   8   BEQ $15:F76C
15:F769   8   8   LDA $1F53
15:F76C   8   8   CMP #$08          ; A peer already at command 8 propagates that state.
15:F76E   8   8   BNE $15:F773
15:F770   8   8   JMP $F8DD
```

### 15:F773

Fall and test terrain.

```asm
; Source    M   X   Instruction       Interpretation
15:F773   8   8   JSL $00D98D       ; Apply downward acceleration through the common integrator.
15:F777   8   8   JSR $F87B
15:F77A   8   8   JSL $08CD5E
15:F77E   8   8   LDA $2B
15:F780   8   8   BIT #$04          ; Contact bit 2 selects landing.
15:F782   8   8   BEQ $15:F7A4
15:F784   8   8   STZ $1E
15:F786   8   8   LDA #$1E
15:F788   8   8   JSL $08DFA9
15:F78C   8   8   LDA #$34
15:F78E   8   8   JSL $00851E
15:F792   8   8   JSR $F7FE
15:F795   8   8   STZ $02
15:F797   8   8   LDA $0B
15:F799   8   8   CMP #$02
15:F79B   8   8   BEQ $15:F7A1
15:F79D   8   8   STZ $1F54         ; Clear the right command on landing.
15:F7A0   8   8   RTS
```

### 15:F7A1

Left landing return.

```asm
; Source    M   X   Instruction       Interpretation
15:F7A1   8   8   STZ $1F53         ; Clear the left command.
15:F7A4   8   8   RTS
```

### 15:F7A5

Side retirement substates.

```asm
; Source    M   X   Instruction       Interpretation
15:F7A5   8   8   LDX $02
15:F7A7   8   8   JMP ($F7AA,X)     ; Commands no longer select the path.
```

### 15:F7B0

Optional delay before release.

```asm
; Source    M   X   Instruction       Interpretation
15:F7B0   8   8   LDA #$04
15:F7B2   8   8   STA $02
15:F7B4   8   8   LDA $35
15:F7B6   8   8   BMI $15:F7C6      ; A negative selector skips the delay.
15:F7B8   8   8   JSR $F7D9
15:F7BB   8   8   JSR $F8F2
15:F7BE   8   8   LDA #$1E
15:F7C0   8   8   STA $33           ; Otherwise load 30.
15:F7C2   8   8   LDA #$02
15:F7C4   8   8   STA $02
15:F7C6   8   8   RTL
```

### 15:F7C7

Retirement timer.

```asm
; Source    M   X   Instruction       Interpretation
15:F7C7   8   8   DEC $33
15:F7C9   8   8   BNE $15:F7CF
15:F7CB   8   8   LDA #$04
15:F7CD   8   8   STA $02           ; Advance to the release step.
15:F7CF   8   8   RTL
```

### 15:F7D0

Acknowledge and free.

```asm
; Source    M   X   Instruction       Interpretation
15:F7D0   8   8   LDA #$FF
15:F7D2   8   8   STA $1F5E         ; The first negative acknowledgement is sufficient. The parent tests this before the two sides on the next actor pass.
15:F7D5   8   8   JML $00DB5C
```

### 15:F7D9

Choose side length from parent X.

```asm
; Source    M   X   Instruction       Interpretation
15:F7D9   8   8   REP #$30
15:F7DB  16  16   LDX $3D
15:F7DD  16  16   LDA $0005,X       ; Read the parent through the back-link.
15:F7E0  16  16   SEC
15:F7E1  16  16   SBC #$0C58
15:F7E4  16  16   LSR A
15:F7E5  16  16   LSR A
15:F7E6  16  16   LSR A
15:F7E7  16  16   LSR A
15:F7E8  16  16   SEP #$30
15:F7EA   8   8   TAX
15:F7EB   8   8   LDA $D9C1,X       ; Index from (parent X minus $0C58) shifted right four times. Six adjacent columns cover $0C58..$0CA8.
15:F7EE   8   8   LDY $0B
15:F7F0   8   8   CPY #$02
15:F7F2   8   8   BEQ $15:F7F7
15:F7F4   8   8   LDA $D9C7,X       ; The right side uses the reversed row.
15:F7F7   8   8   STA $35
15:F7F9   8   8   JSL $08C690
15:F7FD   8   8   RTS
```

### 15:F7FE

Right landing coordinate.

```asm
; Source    M   X   Instruction       Interpretation
15:F7FE   8   8   REP #$20
15:F800  16   8   LDX $0B
15:F802  16   8   CPX #$02
15:F804  16   8   BEQ $15:F81B
15:F806  16   8   LDA $35
15:F808  16   8   AND #$00FF
15:F80B  16   8   ASL A
15:F80C  16   8   ASL A
15:F80D  16   8   ASL A
15:F80E  16   8   ASL A
15:F80F  16   8   STA $0000
15:F812  16   8   LDA #$0CE0
15:F815  16   8   SEC
15:F816  16   8   SBC $0000         ; Subtract sixteen times the selector from $0CE0.
15:F819  16   8   BRA $15:F81E
```

### 15:F81B

Left coordinate and common landing call.

```asm
; Source    M   X   Instruction       Interpretation
15:F81B  16   8   LDA #$0C10        ; Left uses fixed X $0C10.
15:F81E  16   8   STA $002C
15:F821  16   8   LDA $1F55
15:F824  16   8   STA $002E         ; Both sides use $1F55 as Y.
15:F827  16   8   SEP #$20
15:F829   8   8   LDA $35
15:F82B   8   8   JSL $2AA811
15:F82F   8   8   RTS
```

### 15:F830

Spawn a projectile.

```asm
; Source    M   X   Instruction       Interpretation
15:F830   8  16   STA $0000
15:F833   8  16   JSL $00DB1C       ; The volley enters with word X and a side enters with byte X. The allocator overrides X width.
```

### 15:F837

Projectile initialization.

```asm
; Source    M   X   Instruction       Interpretation
15:F837   8  16   BNE $15:F866      ; On failure, return the allocator's X unchanged.
15:F839   8  16   INC $0000,X
15:F83C   8  16   LDA #$2A
15:F83E   8  16   STA $000A,X       ; ID $2A receives the caller's parameter and position.
15:F841   8  16   LDA $0000
15:F844   8  16   STA $000B,X
15:F847   8  16   LDA $18
15:F849   8  16   STA $0018,X
15:F84C   8  16   LDA $16
15:F84E   8  16   STA $0016,X
15:F851   8  16   LDA $11
15:F853   8  16   DEC A
15:F854   8  16   DEC A
15:F855   8  16   STA $0011,X
15:F858   8  16   REP #$20
15:F85A  16  16   LDA $05
15:F85C  16  16   STA $0005,X
15:F85F  16  16   LDA $08
15:F861  16  16   STA $0008,X       ; Last coordinate copy on success.
15:F864  16  16   SEP #$20
15:F866   8  16   RTS
```

### 15:F867

Side terrain prepass.

```asm
; Source    M   X   Instruction       Interpretation
15:F867   8   8   LDA #$80
15:F869   8   8   STA $2C
15:F86B   8   8   LDA $35
15:F86D   8   8   BMI $15:F87A      ; Skip when the selector is negative.
15:F86F   8   8   JSR $F87B
15:F872   8   8   JSL $08CC7F
15:F876   8   8   JSL $08D651
15:F87A   8   8   RTS
```

### 15:F87B

Terrain descriptor.

```asm
; Source    M   X   Instruction       Interpretation
15:F87B   8   8   REP #$20
15:F87D  16   8   LDA $35
15:F87F  16   8   AND #$00FF
15:F882  16   8   STA $0000
15:F885  16   8   ASL A
15:F886  16   8   ASL A
15:F887  16   8   CLC
15:F888  16   8   ADC $0000
15:F88B  16   8   ASL A
15:F88C  16   8   CLC
15:F88D  16   8   ADC #$D92F        ; Add ten times selector to $D92F.
15:F890  16   8   STA $20
15:F892  16   8   SEP #$20
15:F894   8   8   RTS
```

### 15:F895

Side contact descriptor and interrupt.

```asm
; Source    M   X   Instruction       Interpretation
15:F895   8   8   LDA $35
15:F897   8   8   BMI $15:F8D9
15:F899   8   8   REP #$20
15:F89B  16   8   LDA $35
15:F89D  16   8   AND #$00FF
15:F8A0  16   8   STA $0000
15:F8A3  16   8   ASL A
15:F8A4  16   8   ASL A
15:F8A5  16   8   CLC
15:F8A6  16   8   ADC $0000
15:F8A9  16   8   CLC
15:F8AA  16   8   ADC #$D989        ; Use a distinct five-byte stride at $D989.
15:F8AD  16   8   STA $20
15:F8AF  16   8   SEP #$20
15:F8B1   8   8   JSL $08D752
15:F8B5   8   8   LDA $3F
15:F8B7   8   8   BEQ $15:F8CF      ; Only descent enables the extra test.
15:F8B9   8   8   LDA $2B
15:F8BB   8   8   BIT #$04
15:F8BD   8   8   BNE $15:F8CF      ; Skip if already grounded.
15:F8BF   8   8   REP #$10
15:F8C1   8  16   LDX #$09D8
15:F8C4   8  16   JSL $08D865
15:F8C8   8  16   SEP #$10
15:F8CA   8   8   BCC $15:F8CF
15:F8CC   8   8   JSR $F8DD         ; Overlap with the player takes the interruption path.
15:F8CF   8   8   LDA $2C
15:F8D1   8   8   AND #$7F
15:F8D3   8   8   BEQ $15:F8D9
15:F8D5   8   8   JSL $08CD2E
15:F8D9   8   8   JML $00D859
```

### 15:F8DD

Mark side interrupted.

```asm
; Source    M   X   Instruction       Interpretation
15:F8DD   8   8   JSR $F8F2
15:F8E0   8   8   STZ $02
15:F8E2   8   8   LDA #$08
15:F8E4   8   8   LDX $0B
15:F8E6   8   8   CPX #$02
15:F8E8   8   8   BEQ $15:F8EE
15:F8EA   8   8   STA $1F54         ; Right command becomes 8.
15:F8ED   8   8   RTS
```

### 15:F8EE

Mark left interrupted.

```asm
; Source    M   X   Instruction       Interpretation
15:F8EE   8   8   STA $1F53         ; Left command becomes 8.
15:F8F1   8   8   RTS
```

### 15:F8F2

Emit side-relative service requests.

```asm
; Source    M   X   Instruction       Interpretation
15:F8F2   8   8   REP #$20
15:F8F4  16   8   LDX #$FF
15:F8F6  16   8   INX
15:F8F7  16   8   INX
15:F8F8  16   8   PHX
15:F8F9  16   8   TXA
15:F8FA  16   8   AND #$00FF
15:F8FD  16   8   ASL A
15:F8FE  16   8   ASL A
15:F8FF  16   8   ASL A
15:F900  16   8   ASL A
15:F901  16   8   SEC
15:F902  16   8   SBC #$0008        ; Odd indices 1, 3 and onward give 16*i minus 8 pixels.
15:F905  16   8   LDY $0B
15:F907  16   8   CPY #$02
15:F909  16   8   BEQ $15:F90F
15:F90B  16   8   EOR #$FFFF
15:F90E  16   8   INC A
15:F90F  16   8   CLC
15:F910  16   8   ADC $05           ; Apply the sign selected by role and add the side origin.
15:F912  16   8   STA $0000
15:F915  16   8   LDA $08
15:F917  16   8   STA $0002
15:F91A  16   8   LDA #$0508
15:F91D  16   8   STA $0004
15:F920  16   8   JSL $08E0BE       ; Request type one $02/$05 for odd indices from one up to the first index greater than or equal to the selected length.
15:F924  16   8   PLX
15:F925  16   8   CPX $35
15:F927  16   8   BCC $15:F8F6      ; Continue while the odd index is below +$35.
15:F929  16   8   SEP #$20
15:F92B   8   8   RTS
```

### 00:8036

Default data bank.

```asm
; Source    M   X   Instruction       Interpretation
00:8036  16  16   SEP #$30
00:8038   8   8   LDA #$06
00:803A   8   8   PHA
00:803B   8   8   PLB               ; Normal setup selects $06 for local, non-long table loads.
```

### 00:DAE5

Type-3 allocation limits.

```asm
; Source    M   X   Instruction       Interpretation
00:DAE5   8   8   REP #$30
00:DAE7  16  16   LDX #$0D18
00:DAEA  16  16   LDA $0000,X
00:DAED  16  16   BEQ $00:DAFF
00:DAEF  16  16   TXA
00:DAF0  16  16   CLC
00:DAF1  16  16   ADC #$0040
00:DAF4  16  16   TAX
00:DAF5  16  16   CPX #$10D8        ; Scan from $0D18 by $40. On exhaustion X remains $10D8.
00:DAF8  16  16   BCC $00:DAEA
00:DAFA  16  16   SEP #$20
00:DAFC   8  16   LDA #$01
00:DAFE   8  16   RTL
```

### 00:DAFF

Free-slot return.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Force Z and byte A while preserving word X.
00:DB01   8  16   RTL
```

### 00:DB1C

Projectile allocation limits.

```asm
; Source    M   X   Instruction       Interpretation
00:DB1C   8   8   REP #$30
00:DB1E  16  16   LDX #$1318
00:DB21  16  16   LDA $0000,X
00:DB24  16  16   BEQ $00:DAFF
00:DB26  16  16   TXA
00:DB27  16  16   CLC
00:DB28  16  16   ADC #$0040
00:DB2B  16  16   TAX
00:DB2C  16  16   CPX #$1518        ; Scan from $1318 by $40. On exhaustion X remains $1518.
00:DB2F  16  16   BCC $00:DB21
00:DB31  16  16   SEP #$20
00:DB33   8  16   LDA #$01
00:DB35   8  16   RTL
```

### 80:FE2B

Actor $5D bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FE2B   8   8   JSL $29B5A3       ; Enter its bank-$29 lifetime table.
80:FE2F   8   8   RTS
```

### 29:B5A3

Actor $5D lifetime.

```asm
; Source    M   X   Instruction       Interpretation
29:B5A3   8   8   LDX $01
29:B5A5   8   8   JMP ($B5A8,X)     ; Three indexed words cover setup, action and release.
```

### 29:B5AE

Actor $5D initialization.

```asm
; Source    M   X   Instruction       Interpretation
29:B5AE   8   8   LDX $02
29:B5B0   8   8   JSR ($B5B7,X)     ; Dispatch before the local service.
29:B5B3   8   8   JSR $B766
29:B5B6   8   8   RTL
```

### 29:B5F7

Ready signal.

```asm
; Source    M   X   Instruction       Interpretation
29:B5F7   8   8   LDA $33
29:B5F9   8   8   BNE $29:B606
29:B5FB   8   8   LDA #$01
29:B5FD   8   8   STA $1F57         ; When +$33 is zero, acknowledge the request and enter active state.
29:B600   8   8   LDA #$02
29:B602   8   8   STA $01
29:B604   8   8   STZ $02
29:B606   8   8   RTS
```

### 29:B607

Actor $5D active selection.

```asm
; Source    M   X   Instruction       Interpretation
29:B607   8   8   LDX $02
29:B609   8   8   JMP ($B60C,X)     ; Dispatch by +$02.
```

### 29:B612

Consume the projectile handoff.

```asm
; Source    M   X   Instruction       Interpretation
29:B612   8   8   LDA $1F57
29:B615   8   8   BNE $29:B641      ; While $1F57 is nonzero, wait.
29:B617   8   8   REP #$30
29:B619  16  16   LDA #$0008
29:B61C  16  16   LDX $1F5C
29:B61F  16  16   BPL $29:B624
29:B621  16  16   LDA #$FFF8
29:B624  16  16   CLC
29:B625  16  16   ADC $1F58
29:B628  16  16   STA $05           ; Add eight or subtract eight pixels based on the velocity sign.
29:B62A  16  16   STX $1A
29:B62C  16  16   STZ $1C
29:B62E  16  16   LDA $1F5A
29:B631  16  16   STA $08           ; Copy the published Y.
29:B633  16  16   SEP #$30
29:B635   8   8   LDA #$10
29:B637   8   8   STA $1F
29:B639   8   8   STZ $1E
29:B63B   8   8   LDA #$02
29:B63D   8   8   STA $02
29:B63F   8   8   STZ $03
29:B641   8   8   RTL
```

### 29:B6C9

Actor $5D retirement timer.

```asm
; Source    M   X   Instruction       Interpretation
29:B6C9   8   8   JSR $B6DE
29:B6CC   8   8   DEC $3D
29:B6CE   8   8   BNE $29:B6D4
29:B6D0   8   8   LDA #$04
29:B6D2   8   8   STA $01           ; Select release at zero.
29:B6D4   8   8   RTL
```

### 29:B6D5

Signal completion.

```asm
; Source    M   X   Instruction       Interpretation
29:B6D5   8   8   LDA #$FF
29:B6D7   8   8   STA $1F57         ; Write $FF before clearing this slot.
29:B6DA   8   8   JML $00DB5C
```

### 80:D1AA

Projectile dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:D1AA   8   8   REP #$20
80:D1AC  16   8   LDA $05
80:D1AE  16   8   STA $22
80:D1B0  16   8   LDA $08
80:D1B2  16   8   STA $24
80:D1B4  16   8   SEP #$20
80:D1B6   8   8   LDA #$80
80:D1B8   8   8   TRB $0E
80:D1BA   8   8   LDA $0A
80:D1BC   8   8   ASL A
80:D1BD   8   8   TAX
80:D1BE   8   8   JMP ($FA37,X)     ; Double ID $2A to select offset $54.
```

### 80:FB6A

Projectile $2A bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FB6A   8   8   JSL $29CCD6       ; Enter the bank-$29 parameter dispatch.
80:FB6E   8   8   RTS
```

### 29:CCD6

Projectile parameter dispatch.

```asm
; Source    M   X   Instruction       Interpretation
29:CCD6   8   8   LDX $0B
29:CCD8   8   8   JMP ($CCDB,X)     ; Subtypes 0 and 6 follow separate paths.
```

### 29:CCE3

Projectile subtype 0.

```asm
; Source    M   X   Instruction       Interpretation
29:CCE3   8   8   LDX $01
29:CCE5   8   8   JMP ($CCE8,X)     ; Select the active routine at lifetime 2.
```

### 29:CD18

Deployment projectile split.

```asm
; Source    M   X   Instruction       Interpretation
29:CD18   8   8   JSL $08C673
29:CD1C   8   8   LDA $0F
29:CD1E   8   8   BPL $29:CD2E      ; The terminal marker triggers two further $2A attempts with subtypes 2 and 4.
29:CD20   8   8   LDA #$02
29:CD22   8   8   JSR $CD36
29:CD25   8   8   LDA #$04
29:CD27   8   8   JSR $CD36
29:CD2A   8   8   LDA #$04
29:CD2C   8   8   STA $01
29:CD2E   8   8   JML $00D859
```

### 29:CE33

Projectile subtype 6.

```asm
; Source    M   X   Instruction       Interpretation
29:CE33   8   8   LDX $01
29:CE35   8   8   JMP ($CE38,X)     ; Indexed lifetime controls movement and handoff.
```

### 29:B642

Actor $5D action.

```asm
; Source    M   X   Instruction       Interpretation
29:B642   8   8   LDX $03
29:B644   8   8   JSR ($B64E,X)     ; Four substeps use +$03 for the action after the handoff.
29:B647   8   8   JSR $B766
29:B64A   8   8   JML $00D859
```

### 29:B6B7

Late active step.

```asm
; Source    M   X   Instruction       Interpretation
29:B6B7   8   8   JSL $29B75A
29:B6BB   8   8   JSL $00D813       ; Out-of-range carry selects retirement.
29:B6BF   8   8   BCS $29:B6C4
29:B6C1   8   8   JMP $B72F
```

### 29:B6C4

Direct retirement path.

```asm
; Source    M   X   Instruction       Interpretation
29:B6C4   8   8   LDA #$04
29:B6C6   8   8   STA $01           ; Select lifetime 4 for the $FF notification.
29:B6C8   8   8   RTS
```

### 29:CE3E

Projectile row interpretation.

```asm
; Source    M   X   Instruction       Interpretation
29:CE3E   8   8   LDA $11
29:CE40   8   8   INC A
29:CE41   8   8   INC A
29:CE42   8   8   STA $11
29:CE44   8   8   LDA #$04
29:CE46   8   8   STA $12
29:CE48   8   8   LDA #$01
29:CE4A   8   8   STA $26
29:CE4C   8   8   STA $27
29:CE4E   8   8   STZ $30
29:CE50   8   8   STZ $28
29:CE52   8   8   LDA $37
29:CE54   8   8   AND #$7F          ; The low seven bits select an eight-byte row.
29:CE56   8   8   ASL A
29:CE57   8   8   ASL A
29:CE58   8   8   ASL A
29:CE59   8   8   TAX
29:CE5A   8   8   REP #$20
29:CE5C  16   8   LDY #$00
29:CE5E  16   8   LDA $E197,X
29:CE61  16   8   STA $05
29:CE63  16   8   LDA $1F55
29:CE66  16   8   SEC
29:CE67  16   8   SBC $E199,X       ; Y equals $1F55 minus the second word.
29:CE6A  16   8   STA $08
29:CE6C  16   8   LDA $E19B,X
29:CE6F  16   8   BMI $29:CE73
29:CE71  16   8   LDY #$40
29:CE73  16   8   STA $1A           ; Store signed X speed.
29:CE75  16   8   LDA $E19D,X
29:CE78  16   8   STA $38           ; Cache the exact handoff X.
29:CE7A  16   8   STZ $1C
29:CE7C  16   8   SEP #$20
29:CE7E   8   8   TYA
29:CE7F   8   8   TSB $11
29:CE81   8   8   LDA #$0A
29:CE83   8   8   JSL $08C690
29:CE87   8   8   LDA #$02
29:CE89   8   8   STA $01
29:CE8B   8   8   STZ $02
29:CE8D   8   8   RTL
```

### 29:CE8E

Ordinary projectile movement.

```asm
; Source    M   X   Instruction       Interpretation
29:CE8E   8   8   LDA $37
29:CE90   8   8   BMI $29:CEA2      ; The final column alone carries bit 7. Other shots take the retention check.
29:CE92   8   8   JSL $00D813
29:CE96   8   8   BCS $29:CECA
29:CE98   8   8   JSL $08C673
29:CE9C   8   8   JSL $00D9AF
29:CEA0   8   8   BRA $29:CECE
```

### 29:CEA2

Tagged projectile handoff.

```asm
; Source    M   X   Instruction       Interpretation
29:CEA2   8   8   JSL $08C673
29:CEA6   8   8   JSL $00D9AF
29:CEAA   8   8   REP #$20
29:CEAC  16   8   LDA $05
29:CEAE  16   8   CMP $38           ; Require exact X after movement. The eight rows yield 20, 22, 20, 22, 22, 24, 22 and 24 movement calls respectively at four pixels per call.
29:CEB0  16   8   SEP #$20
29:CEB2   8   8   BNE $29:CECE
29:CEB4   8   8   STZ $1F57         ; Clear the gate and publish three words for $5D.
29:CEB7   8   8   REP #$20
29:CEB9  16   8   LDA $05
29:CEBB  16   8   STA $1F58
29:CEBE  16   8   LDA $08
29:CEC0  16   8   STA $1F5A
29:CEC3  16   8   LDA $1A
29:CEC5  16   8   STA $1F5C
29:CEC8  16   8   SEP #$20
29:CECA   8   8   LDA #$04
29:CECC   8   8   STA $01           ; Then retire the projectile.
29:CECE   8   8   JML $00D859
```

### 00:DA22

Common ID metadata.

```asm
; Source    M   X   Instruction       Interpretation
00:DA22   8   8   LDA #$02
00:DA24   8   8   STA $01
00:DA26   8   8   LDA #$03
00:DA28   8   8   STA $28
00:DA2A   8   8   LDA $0A
00:DA2C   8   8   DEC A
00:DA2D   8   8   ASL A
00:DA2E   8   8   TAX
00:DA2F   8   8   LDA $A34D,X       ; ID $59 indexes the byte pair $81 and $8D at $06:A3FD, consistent with the boss inventory.
00:DA32   8   8   STA $16
00:DA34   8   8   LDA $A34E,X
```

## Sources

- `docs/bosses/X2.md`
- `XSharp.LevelSandbox/Assets/Levels/X2/11.xlevel`
- `docs/parity/native-code/x2/x2-proximity.md`
- `docs/parity/native-code/x2/x2-fortress-boss.md`
- `docs/parity/native-code/x2/x2-service-00d98d.md`
- `docs/parity/native-code/x2/x2-boss-damage.md`
- `docs/parity/native-code/x2/x2-camera-scroll.md`
- `docs/parity/native-code/x2/x2-shared-02e7b4.md`
- `docs/parity/native-code/x2/x2-shared-2ac082.md`
- `docs/parity/native-code/x2/x2-shared-0093a8.md`
- `docs/parity/native-code/x2/x2-boss-victory.md`
- `docs/parity/native-code/x2/x2-pool-f653-02.md`
- `XSharp.Bosses.X2/Module.cs`
- `tools/parity/test_x2_boss_exceptions.py`

## Open questions

- Clock origin. Start the initialized parent at (3192,3112) with its real linked sides in commands zero or four. A centered buster at t0 reduces one HP to $80. An offset of +78 misses. HP 24 gives $97 and timer 59. The lethal branch clears $C9..CD and enters lifetime four. It skips both the ordinary $00:E26D tail and an OBJ submit. With both sides idle t1 publishes $0D18 at $1F42 through the background tail, with no sprite packet. This identifies the CPU presentation request only.
- The first freeze begins on t1 and releases at t31 with dialogue $38. The test supplies the last close step at $02:E642 after t36. This is a chosen control, independent of actual reading time. t37 signals both sides. On t38 each deployed side requests $02/$05 effects at $15:F920. At parent X=$0C78 counts are two on the left and three on the right. Both idle gives zero. Across all six columns the two selectors sum to seven and a deployed pair always requests five.
- With either side idle, the first acknowledgement is t39, entry to lifetime six t40, common setup t41 and task registration R=102. Two deployed sides instead give 69, 70, 71 and R=132. Removing both responders leaves $1F5E=1 and no task through the tested t89. A full small pool leaves $1F3F unchanged. Its previous sign alone decides whether the next parent visit can progress.
- With $09CC=t the ordinary burst requests begin at t103 or 133 and the first independent $09/$80 opportunity is t104 or 136. Final palette restoration occurs at R+520 under the measured shared task schedule. The parent observes status five at R+489, status $FF at R+521, and its own negative +$33 one visit after R+581. Victory V is t684 or 714, writes three to $1FAE and increments $1F36. Grounded player V+1 selects $1A/$00. V+2 runs $08:B0C2 to $1A/$04. The fixture supplies the measured status sequence, retains requested effects and excludes unrelated actors. No live rendering or module implementation was established. The roaming $36 selector is separate.
- Check full pools independently. If side allocation fails, X=$10D8 is saved and later used by $15:F567. If the sixth volley allocation fails, X=$1518 passes the zero test at $15:F465 and its +$37 write addresses $154F. There may be no tagged projectile to clear $1F57. These are conditional paths, not observed failures.
- Peer command 8, landing command 0, or asynchronous retirement can depend on scheduler order. The parent waits on mixed descent replies and accepts the first negative shutdown byte. No simultaneous completion is assumed.
- The 160-shift calculation assumes unchanged camera limits between attacks. Other writers and the complete internal behavior of $5D remain outside this review.
