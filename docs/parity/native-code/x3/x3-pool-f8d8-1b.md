# X3 — Press Disposer projectile $1B and its four variants

Stage $0A record 128 places type 3 $5A, parameter 0, at (5856,1600). Its Press Disposer controllers request nozzle shots, cargo and the flood. Armed cargo requests a turret shot. These runtime slots use the $F8D8 pool, independent of stage ID $1B. The dispatch code uses bank $80, mirrored at $00. Absolute data offsets assume DBR $06 from $008036. Both slot passes enter the bridge with M8 X8. The main state, variant and action tables consume even byte offsets directly. Active control checks the core through $7FCD98, including for variants which store a different link at +$3E. For angle rows $18 to $1B the signed X,Y word pairs at $06:E1EE are (-512,0), (-496,124), (-457,228), (-409,307). Turret motion triples each component. Cargo applies $02D7C2 after its local action, including on that action scheduling release. The RNG path for unarmed cargo consumes two draws, the armed path one. The presence check at $13CFAD repeats the bit 0 test with unchanged A, so the path shown cannot select $7FCD94.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Projectile | +$00 | 1 | Activity. Cargo and flood set bit 6. | `80:DC61`, `80:DC83`, `08:CF5C`, `08:CF86` |
| Projectile | +$01 | 1 | Even main state including 4 for deferred removal. | `08:CEFD`, `08:CF11`, `08:D053` |
| Projectile | +$02 | 1 | Variant handler offset during activity. Zero on owner loss selects special retirement. | `08:CF4D`, `08:CF77`, `08:CFB4`, `08:CFF9`, `08:D049`, `08:D055`, `08:D064` |
| Projectile | +$03 | 1 | Action offset local to the selected handler. | `08:CF13`, `08:D084`, `08:D0EC`, `08:D1C0` |
| Projectile | +$0A | 1 | Pool ID doubled by dispatcher. | `80:DCB9`, `08:D358`, `13:CD6A`, `13:CDDD`, `13:CE1E` |
| Projectile | +$0B | 1 | Unscaled creation variant retained through retirement. | `08:CF1F`, `08:D068`, `08:D073`, `08:D36C`, `13:CD82`, `13:CDF1`, `13:CE36` |
| Projectile | +$0E | 1 | Submission status with previous bit 7 used by the selective pass. | `80:DC8E`, `80:DCB7`, `08:D010` |
| Projectile | +$10 | 1 | Saved flag mask ORed into +$11. | `08:CF1B`, `08:CFFC`, `08:D02A` |
| Projectile | +$11 | 1 | Current flags inherited at creation. | `08:CF19`, `08:D02C` |
| Projectile | +$12 | 1 | Submission selector 6 or 4 initially. | `08:CF17`, `08:CF82`, `08:CFC3`, `08:D221` |
| Projectile | +$20 | 2 | Collision descriptor offset in assumed bank $06. | `08:CF40`, `08:CFA5`, `08:CFED`, `08:D3DE`, `08:D3F6`, `08:D23A` |
| Projectile | +$22 | 4 | Two old integer position words updated only on normal dispatch. | `80:DCAD`, `80:DCB1` |
| Projectile | +$26 | 1 | Contact damage 2, 4, 3 or 4 by variant. | `08:CF2F`, `08:CF52`, `08:CF7C`, `08:CFB9` |
| Projectile | +$27 | 1 | Initial health 1, 16, 3 or 1. | `08:CF33`, `08:CF56`, `08:CF7E`, `08:CFBD` |
| Projectile | +$28 | 1 | Receiver selector 1 except cargo 3. | `08:CF39`, `08:CF60`, `08:CF8A`, `08:CFC7` |
| Projectile | +$30 | 1 | Cooldown also decremented in state 6. | `08:CF35`, `08:CF58`, `08:CFBF`, `08:D004` |
| Projectile | +$33 | 1 | Negative bypasses state 6 countdown. | `08:D000` |
| WRAM | $7FCD98 | 2 | Core direct page used to test activity and state. | `08:D030`, `08:D037`, `08:D03C`, `13:C697` |
| Projectile | +$0F | 1 | Script status. Negative completes a phase. Armed cargo tests exact value 1. | `08:D19E`, `08:D1D6`, `08:D215` |
| Projectile | +$1A | 2 | Signed 8.8 X speed. Nozzle aims left by eight subpixels per pixel of distance within the room. | `08:D27D`, `08:D0A6`, `08:CFDE` |
| Projectile | +$1C | 2 | Signed vertical speed. Falling cargo can replace it with $FD00. | `08:D27F`, `08:D290`, `08:CFE8` |
| Projectile | +$1E | 2 | Vertical and horizontal acceleration bytes. | `08:D266`, `08:D268`, `08:CF6C`, `08:CF6E` |
| Projectile | +$2B | 1 | Terrain flags. Bit 2 indicates floor and bit 1 stops nozzle X. | `08:D09A`, `08:D121` |
| Projectile | +$34 | 1 | Countdown reused for residue 120, armed reload 60 and pour 96. | `08:D0B1`, `08:D139`, `08:D1E2` |
| Projectile | +$36 | 1 | Bit 7 marks armed cargo. Low seven bits sequence wait, fire and reload. | `08:D3D1`, `08:D3E9`, `08:D17F`, `08:D1B1` |
| Projectile | +$37 | 1 | Nonzero forces cargo cleanup before motion. | `08:CF70`, `08:D0E8`, `13:D15F` |
| Projectile | +$3B | 1 | Marker set to 2 for selected exits and final flood. | `08:CF1D`, `08:D10E`, `08:D240`, `08:D261` |
| WRAM | $7FCD91 | 1 | Cargo presence flag cleared by cleanup. | `08:D07B`, `08:D3AF`, `13:CD9E`, `13:C6A3`, `13:C6E1`, `13:CFAD` |
| WRAM | $7FCD97 | 1 | Flood completion changes cargo handling. | `08:D21B`, `08:D170`, `08:D409`, `13:CD57`, `13:C909`, `13:C967`, `13:C710` |
| WRAM | $7FCD9A | 2 | Flood scroll mirrored to $00BF. | `08:CF9B`, `08:D42E`, `08:D438`, `08:D43C` |
| Projectile | +$05 | 2 | Integer X. Turret and nozzle start eight left of the emitter. | `08:D377`, `13:CDFC`, `13:CE3E` |
| Projectile | +$08 | 2 | Integer Y. Flood starts at $0694. | `08:D37C`, `13:CE44` |
| Projectile | +$3E | 2 | Immediate creator for cargo, nozzle and flood. Turret initialization does not set it. | `13:CD92`, `13:CE05`, `13:CE48` |
| Projectile | +$35 | 1 | Cargo marker set to 1. | `13:CDA7` |
| WRAM | $7FCD92 | 2 | Published cargo slot. Core can increment its +$37 word. | `13:CDAD`, `13:D14F`, `13:D15F`, `13:CFBD`, `13:CEF6` |
| WRAM | $7FCD96 | 1 | Nozzle destruction gate used for cargo and flood. | `13:CD51`, `13:C90F`, `13:C70C`, `13:CEDE` |
| Owner | +$39 | 1 | Per-part countdown with separate reloads for nozzle, core and dispenser. | `13:C8E2`, `13:CA29`, `13:CC8E`, `13:CCA0` |
| Owner | +$3A | 1 | Dispenser tracks an attempted drop. | `13:CC92`, `13:CCA2` |
| Low RAM | $1F26 | 1 | Chooses the loop continuation after a projectile slot. | `80:DC68`, `80:DC96` |
| Owner | +$3E | 2 | Slot link to core on nozzle and dispenser. Separate from projectile +$3E. | `13:C984`, `13:CC51` |
| WRAM | $7FCD90 | 1 | Mode 3 sets the destruction signal at $13CEDE. Other paths request modes 4 through 6. | `13:CECA`, `13:CEDE`, `13:CF33`, `13:CF3C`, `13:CF44` |
| Low RAM | $00BF | 2 | Scroll mirror advanced during flood setup and pour. | `08:CF9F`, `08:D43C` |
| Low RAM | $00C1 | 2 | Flood setup writes $17 and $13 individually. | `08:CF8E`, `08:CF93` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F90E` | `C0 F9` | `80` | `80:F9C0` | `80:DCBD` | Projectile $1B. |
| `80:F9C1` | `FD CE 08` | encoded | `08:CEFD` | `80:F9C0` | Press Disposer projectile. |
| `08:CF03` | `0F CF` | `08` | `08:CF0F` | `08:CEFF` | Initialize. |
| `08:CF05` | `2A D0` | `08` | `08:D02A` | `08:CEFF` | Active. |
| `08:CF07` | `60 D0` | `08` | `08:D060` | `08:CEFF` | Retire. |
| `08:CF09` | `FC CF` | `08` | `08:CFFC` | `08:CEFF` | Timed response. |
| `08:CF0B` | `17 D0` | `08` | `08:D017` | `08:CEFF` | Resume. |
| `08:CF0D` | `21 D0` | `08` | `08:D021` | `08:CEFF` | Shared response. |
| `08:CF25` | `2D CF` | `08` | `08:CF2D` | `08:CF21` | Set up nozzle. |
| `08:CF27` | `50 CF` | `08` | `08:CF50` | `08:CF21` | Set up cargo. |
| `08:CF29` | `7A CF` | `08` | `08:CF7A` | `08:CF21` | Set up flood. |
| `08:CF2B` | `B7 CF` | `08` | `08:CFB7` | `08:CF21` | Set up turret. |
| `08:D058` | `84 D0` | `08` | `08:D084` | `08:D04B` | Run nozzle. |
| `08:D05A` | `E0 D0` | `08` | `08:D0E0` | `08:D04B` | Run cargo. |
| `08:D05C` | `C0 D1` | `08` | `08:D1C0` | `08:D04B` | Run flood. |
| `08:D05E` | `48 D2` | `08` | `08:D248` | `08:D04B` | Run turret. |
| `08:D092` | `96 D0` | `08` | `08:D096` | `08:D086` | Nozzle flight. |
| `08:D094` | `B8 D0` | `08` | `08:D0B8` | `08:D086` | Residue. |
| `08:D111` | `17 D1` | `08` | `08:D117` | `08:D0EE` | Cargo falls. |
| `08:D113` | `44 D1` | `08` | `08:D144` | `08:D0EE` | Unarmed. |
| `08:D115` | `6D D1` | `08` | `08:D16D` | `08:D0EE` | Armed. |
| `08:D1CE` | `D6 D1` | `08` | `08:D1D6` | `08:D1C2` | Flood startup. |
| `08:D1D0` | `FD D1` | `08` | `08:D1FD` | `08:D1C2` | Pour. |
| `08:D1D2` | `15 D2` | `08` | `08:D215` | `08:D1C2` | Finish wait. |
| `08:D1D4` | `47 D2` | `08` | `08:D247` | `08:D1C2` | Stationary. |
| `80:FAE3` | `C9 FC` | `80` | `80:FCC9` | `80:DD24` | Enemy ID $5A. |
| `80:FCCA` | `FD C5 13` | encoded | `13:C5FD` | `80:FCC9` | Owner. |
| `13:C603` | `0F C6` | `13` | `13:C60F` | `13:C5FF` | Owner initialization. |
| `13:C617` | `5B C6` | `13` | `13:C65B` | `13:C611` | Core setup publishes D at $13C697. |
| `13:C605` | `C5 C7` | `13` | `13:C7C5` | `13:C5FF` | Owner active. |
| `13:C7CB` | `D5 C7` | `13` | `13:C7D5` | `13:C7C7` | Core. |
| `13:C7CD` | `7B C9` | `13` | `13:C97B` | `13:C7C7` | Nozzle. |
| `13:C7D3` | `4F CC` | `13` | `13:CC4F` | `13:C7C7` | Dispenser. |
| `13:C867` | `DC C8` | `13` | `13:C8DC` | `13:C7E2` | Descent. |
| `13:C86D` | `67 C9` | `13` | `13:C967` | `13:C7E2` | Flood wait. |
| `13:C9BD` | `25 CA` | `13` | `13:CA25` | `13:C996` | Nozzle fire. |
| `13:CC73` | `8E CC` | `13` | `13:CC8E` | `13:CC69` | Cargo check. |
| `13:C923` | `11 CE` | `13` | `13:CE11` | `13:C922` | Allocate flood. |
| `13:CA2E` | `D0 CD` | `13` | `13:CDD0` | `13:CA2D` | Allocate nozzle. |
| `13:CC9C` | `51 CD` | `13` | `13:CD51` | `13:CC9B` | Allocate cargo. |
| `08:D1A7` | `4B D3` | `08` | `08:D34B` | `08:D1A6` | Allocate turret. |
| `13:CC97` | `AD CF` | `13` | `13:CFAD` | `13:CC96` | Cargo admission. |
| `13:C8E0` | `3B D1` | `13` | `13:D13B` | `13:C8DF` | Cargo removal signal. |
| `08:CF45` | `64 D2` | `08` | `08:D264` | `08:CF44` | Nozzle velocity. |
| `08:CF73` | `C1 D3` | `08` | `08:D3C1` | `08:CF72` | Cargo random selection. |
| `08:CFB0` | `67 D4` | `08` | `08:D467` | `08:CFAF` | Flood setup effect. |
| `80:DC93` | `36 D6 02` | encoded | `02:D636` | `80:DC92` | Resubmit. |
| `08:CF4A` | `67 B9 04` | encoded | `04:B967` | `08:CF49` | Script 11. |
| `08:CFAC` | `67 B9 04` | encoded | `04:B967` | `08:CFAB` | Script 15. |
| `08:CFCA` | `08 D3 04` | encoded | `04:D308` | `08:CFC9` | Choose direction to player. |
| `08:CFF4` | `67 B9 04` | encoded | `04:B967` | `08:CFF3` | Script 14. |
| `08:D009` | `8A D5 02` | encoded | `02:D58A` | `08:D008` | Check extended camera bounds. |
| `08:D013` | `3F DB 02` | encoded | `02:DB3F` | `08:D012` | Shared response. |
| `08:D026` | `F6 DD 02` | encoded | `02:DDF6` | `08:D025` | Call shared handler. |
| `08:D046` | `36 D6 02` | encoded | `02:D636` | `08:D045` | Submit before movement. |
| `08:D080` | `33 D9 02` | encoded | `02:D933` | `08:D07F` | Clear slot words including +$2C. |
| `08:D08A` | `4A B9 04` | encoded | `04:B94A` | `08:D089` | Advance script. |
| `08:D08E` | `31 CB 04` | encoded | `04:CB31` | `08:D08D` | Test player even after scheduling removal. |
| `08:D097` | `F7 C0 04` | encoded | `04:C0F7` | `08:D096` | Check terrain. |
| `08:D0AB` | `C2 D7 02` | encoded | `02:D7C2` | `08:D0AA` | Apply acceleration and move. |
| `08:D0B9` | `F7 C0 04` | encoded | `04:C0F7` | `08:D0B8` | Update terrain. |
| `08:D0F2` | `C2 D7 02` | encoded | `02:D7C2` | `08:D0F1` | Accelerate and move even after action cleanup. |
| `08:D0F6` | `74 CB 04` | encoded | `04:CB74` | `08:D0F5` | Then scan weapons. |
| `08:D11E` | `F7 C0 04` | encoded | `04:C0F7` | `08:D11D` | Terrain test. |
| `08:D140` | `31 CB 04` | encoded | `04:CB31` | `08:D13F` | Player contact. |
| `08:D149` | `AE BF 04` | encoded | `04:BFAE` | `08:D148` | Check overlap. |
| `08:D153` | `F7 C0 04` | encoded | `04:C0F7` | `08:D152` | Test terrain before flooding. |
| `08:D165` | `7F C0 04` | encoded | `04:C07F` | `08:D164` | Conditional service. |
| `08:D177` | `F7 C0 04` | encoded | `04:C0F7` | `08:D176` | Test terrain before flooding. |
| `08:D199` | `67 B9 04` | encoded | `04:B967` | `08:D198` | Select script 5. |
| `08:D1AE` | `67 B9 04` | encoded | `04:B967` | `08:D1AD` | Restore script 4. |
| `08:D1B4` | `31 CB 04` | encoded | `04:CB31` | `08:D1B3` | Contact. |
| `08:D1B8` | `4A B9 04` | encoded | `04:B94A` | `08:D1B7` | Advance. |
| `08:D1C6` | `31 CB 04` | encoded | `04:CB31` | `08:D1C5` | Contact precedes animation. |
| `08:D1CA` | `4A B9 04` | encoded | `04:B94A` | `08:D1C9` | Advance even in stationary phase. |
| `08:D1DD` | `67 B9 04` | encoded | `04:B967` | `08:D1DC` | Start script 16. |
| `08:D203` | `2B 80 01` | encoded | `01:802B` | `08:D202` | Request cue. |
| `08:D20D` | `67 B9 04` | encoded | `04:B967` | `08:D20C` | Start script 17. |
| `08:D249` | `8E D7 02` | encoded | `02:D78E` | `08:D248` | Move first. |
| `08:D251` | `31 CB 04` | encoded | `04:CB31` | `08:D250` | Check player. |
| `08:D255` | `36 D6 02` | encoded | `02:D636` | `08:D254` | Submit new position. |
| `08:D3C2` | `35 BE 04` | encoded | `04:BE35` | `08:D3C1` | Sample once. |
| `08:D3CA` | `35 BE 04` | encoded | `04:BE35` | `08:D3C9` | Other case consumes another sample. |
| `08:D3D6` | `67 B9 04` | encoded | `04:B967` | `08:D3D5` | Script 6. |
| `08:D3EE` | `67 B9 04` | encoded | `04:B967` | `08:D3ED` | Script 4. |
| `08:D34E` | `DE D8 02` | encoded | `02:D8DE` | `08:D34D` | Allocate in same pool. |
| `08:D384` | `2B 80 01` | encoded | `01:802B` | `08:D383` | Cue on success. |
| `08:D397` | `C0 D9 02` | encoded | `02:D9C0` | `08:D396` | Request $2B subcode 7. |
| `08:D39D` | `C0 D9 02` | encoded | `02:D9C0` | `08:D39C` | Request 8. |
| `08:D3A3` | `C0 D9 02` | encoded | `02:D9C0` | `08:D3A2` | Request 9. |
| `08:D3A9` | `C0 D9 02` | encoded | `02:D9C0` | `08:D3A8` | Request 10. Failures unchecked. |
| `08:D29D` | `59 D8 02` | encoded | `02:D859` | `08:D29C` | Allocate in $1818 pool. |
| `08:D2CA` | `35 BE 04` | encoded | `04:BE35` | `08:D2C9` | Advance generator. |
| `08:D2F1` | `67 B9 04` | encoded | `04:B967` | `08:D2F0` | Start script 0. |
| `08:D2FA` | `59 D8 02` | encoded | `02:D859` | `08:D2F9` | Allocate in $1818 pool. |
| `08:D345` | `2B 80 01` | encoded | `01:802B` | `08:D344` | Cue on success. |
| `08:D46A` | `59 D8 02` | encoded | `02:D859` | `08:D469` | Allocate in $1818 pool. |
| `13:C7D6` | `D5 D8 04` | encoded | `04:D8D5` | `13:C7D5` | Common setup. |
| `13:C7DA` | `64 DF 02` | encoded | `02:DF64` | `13:C7D9` | Restore or mask owner flags. |
| `13:C8E9` | `2B 80 01` | encoded | `01:802B` | `13:C8E8` | Request cue. |
| `13:C8EF` | `99 D5 04` | encoded | `04:D599` | `13:C8EE` | Request shake. |
| `13:C99A` | `36 D6 02` | encoded | `02:D636` | `13:C999` | Submit, possibly with X16 after a full pool. |
| `13:C99E` | `74 CB 04` | encoded | `04:CB74` | `13:C99D` | Scan weapons. |
| `13:CA26` | `8E D7 02` | encoded | `02:D78E` | `13:CA25` | Move. |
| `13:CC6D` | `36 D6 02` | encoded | `02:D636` | `13:CC6C` | Submit with X16 on an allocation miss or X8 on ordinary paths. |
| `13:CD5E` | `DE D8 02` | encoded | `02:D8DE` | `13:CD5D` | Returns M8 X16. |
| `13:CDD1` | `DE D8 02` | encoded | `02:D8DE` | `13:CDD0` | Returns M8 X16. |
| `13:CE0D` | `2B 80 01` | encoded | `01:802B` | `13:CE0C` | Cue on success. |
| `13:CE12` | `DE D8 02` | encoded | `02:D8DE` | `13:CE11` | Returns M8 X16. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DC59

Full pass.

```asm
; Source    M   X   Instruction       Interpretation
80:DC59   8   8   REP #$20
80:DC5B  16   8   LDA #$1318        ; Eight slots from $1318.
80:DC5E  16   8   TCD
80:DC5F  16   8   SEP #$30
80:DC61   8   8   LDA $00
80:DC63   8   8   BEQ $80:DC68      ; Skip zero activity.
80:DC65   8   8   JSR $DCA9         ; Snapshot and dispatch.
80:DC68   8   8   LDA $1F26
80:DC6B   8   8   BNE $80:DC96      ; Mode switch.
80:DC6D   8   8   REP #$21
80:DC6F  16   8   TDC
80:DC70  16   8   ADC #$0040        ; Advance by $40.
80:DC73  16   8   CMP #$1518
80:DC76  16   8   BCC $80:DC5E      ; Stop before $1518.
80:DC78  16   8   SEP #$30
80:DC7A   8   8   RTS
```

### 80:DC7B

Selective pass.

```asm
; Source    M   X   Instruction       Interpretation
80:DC7B   8   8   REP #$20
80:DC7D  16   8   LDA #$1318
80:DC80  16   8   TCD
80:DC81  16   8   SEP #$30
80:DC83   8   8   LDA $00
80:DC85   8   8   BEQ $80:DC96      ; Skip empty.
80:DC87   8   8   BPL $80:DC8E      ; Positive tests prior submission.
80:DC89   8   8   JSR $DCB3         ; Negative skips snapshot.
80:DC8C   8   8   BRA $80:DC96
```

### 80:DC8E

Selective continuation.

```asm
; Source    M   X   Instruction       Interpretation
80:DC8E   8   8   LDA $0E
80:DC90   8   8   BPL $80:DC96      ; Skip unless bit 7.
80:DC92   8   8   JSL $02D636       ; Resubmit.
80:DC96   8   8   LDA $1F26
80:DC99   8   8   BEQ $80:DC68      ; Return to full pass on zero.
80:DC9B   8   8   REP #$21
80:DC9D  16   8   TDC
80:DC9E  16   8   ADC #$0040
80:DCA1  16   8   CMP #$1518
80:DCA4  16   8   BCC $80:DC80      ; Next slot.
80:DCA6  16   8   SEP #$30
80:DCA8   8   8   RTS
```

### 80:DCA9

Snapshot and dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:DCA9   8   8   REP #$20
80:DCAB  16   8   LDA $05
80:DCAD  16   8   STA $22           ; Save X.
80:DCAF  16   8   LDA $08
80:DCB1  16   8   STA $24           ; Save Y.
80:DCB3  16   8   SEP #$20
80:DCB5   8   8   LDA #$80
80:DCB7   8   8   TRB $0E           ; Clear submission bit.
80:DCB9   8   8   LDA $0A
80:DCBB   8   8   ASL A             ; Double ID.
80:DCBC   8   8   TAX
80:DCBD   8   8   JMP ($F8D8,X)     ; $1B selects offset $36.
```

### 80:F9C0

Projectile bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F9C0   8   8   JSL $08CEFD       ; Enter M8 X8.
80:F9C4   8   8   RTS               ; Return to slot loop.
```

### 08:CEFD

Projectile entry.

```asm
; Source    M   X   Instruction       Interpretation
08:CEFD   8   8   LDX $01           ; Read state.
08:CEFF   8   8   JSR ($CF03,X)     ; Six words with no local bounds check.
08:CF02   8   8   RTL
```

### 08:CF0F

Common setup.

```asm
; Source    M   X   Instruction       Interpretation
08:CF0F   8   8   LDA #$02
08:CF11   8   8   STA $01           ; Activate.
08:CF13   8   8   STZ $03           ; Reset action.
08:CF15   8   8   LDA #$06
08:CF17   8   8   STA $12           ; Default selector 6.
08:CF19   8   8   LDA $11
08:CF1B   8   8   STA $10           ; Preserve flags.
08:CF1D   8   8   STZ $3B           ; Clear +$3B.
08:CF1F   8   8   LDX $0B
08:CF21   8   8   JSR ($CF25,X)     ; Select initializer by variant.
08:CF24   8   8   RTS
```

### 08:CF2D

Nozzle setup.

```asm
; Source    M   X   Instruction       Interpretation
08:CF2D   8   8   LDA #$02
08:CF2F   8   8   STA $26           ; Damage 2.
08:CF31   8   8   LDA #$01
08:CF33   8   8   STA $27           ; Health 1.
08:CF35   8   8   STZ $30           ; Clear cooldown.
08:CF37   8   8   LDA #$01
08:CF39   8   8   STA $28           ; Receiver 1.
08:CF3B   8   8   REP #$20
08:CF3D  16   8   LDA #$D469
08:CF40  16   8   STA $20           ; Store $D469.
08:CF42  16   8   SEP #$20
08:CF44   8   8   JSR $D264         ; Calculate speed.
08:CF47   8   8   LDA #$0B
08:CF49   8   8   JSL $04B967       ; Script 11.
08:CF4D   8   8   STZ $02           ; Select nozzle.
08:CF4F   8   8   RTS
```

### 08:CF50

Cargo setup.

```asm
; Source    M   X   Instruction       Interpretation
08:CF50   8   8   LDA #$04
08:CF52   8   8   STA $26           ; Damage 4.
08:CF54   8   8   LDA #$10
08:CF56   8   8   STA $27           ; Health 16.
08:CF58   8   8   STZ $30
08:CF5A   8   8   LDA #$40
08:CF5C   8   8   TSB $00           ; Set bit 6.
08:CF5E   8   8   LDA #$03
08:CF60   8   8   STA $28           ; Receiver 3.
08:CF62   8   8   REP #$20
08:CF64  16   8   STZ $1C           ; Zero both speeds.
08:CF66  16   8   STZ $1A
08:CF68  16   8   SEP #$20
08:CF6A   8   8   LDA #$40
08:CF6C   8   8   STA $1E           ; Gravity $40.
08:CF6E   8   8   STZ $1F
08:CF70   8   8   STZ $37           ; Reset forced removal.
08:CF72   8   8   JSR $D3C1         ; Pick variant.
08:CF75   8   8   LDA #$02
08:CF77   8   8   STA $02           ; Select cargo.
08:CF79   8   8   RTS
```

### 08:CF7A

Flood setup.

```asm
; Source    M   X   Instruction       Interpretation
08:CF7A   8   8   LDA #$03
08:CF7C   8   8   STA $26
08:CF7E   8   8   STA $27           ; Damage and health 3.
08:CF80   8   8   LDA #$04
08:CF82   8   8   STA $12           ; Selector 4.
08:CF84   8   8   LDA #$40
08:CF86   8   8   TSB $00           ; Set bit 6.
08:CF88   8   8   LDA #$01
08:CF8A   8   8   STA $28           ; Receiver 1.
08:CF8C   8   8   LDA #$17
08:CF8E   8   8   STA $00C1         ; Seed two control bytes.
08:CF91   8   8   LDA #$13
08:CF93   8   8   STA $00C2
08:CF96   8   8   REP #$20
08:CF98  16   8   LDA #$0138
08:CF9B  16   8   STA $7FCD9A       ; Start at $0138.
08:CF9F  16   8   STA $00BF         ; Mirror it.
08:CFA2  16   8   LDA #$D47D
08:CFA5  16   8   STA $20           ; Descriptor $D47D.
08:CFA7  16   8   SEP #$20
08:CFA9   8   8   LDA #$0F
08:CFAB   8   8   JSL $04B967       ; Script 15.
08:CFAF   8   8   JSR $D467         ; Request linked effect.
08:CFB2   8   8   LDA #$04
08:CFB4   8   8   STA $02           ; Select flood.
08:CFB6   8   8   RTS
```

### 08:CFB7

Turret shot setup.

```asm
; Source    M   X   Instruction       Interpretation
08:CFB7   8   8   LDA #$04
08:CFB9   8   8   STA $26           ; Damage 4.
08:CFBB   8   8   LDA #$01
08:CFBD   8   8   STA $27
08:CFBF   8   8   STA $30           ; Health and cooldown 1.
08:CFC1   8   8   LDA #$04
08:CFC3   8   8   STA $12           ; Selector 4.
08:CFC5   8   8   LDA #$01
08:CFC7   8   8   STA $28           ; Receiver 1.
08:CFC9   8   8   JSL $04D308       ; Choose direction to player.
08:CFCD   8   8   ORA #$18
08:CFCF   8   8   AND #$1B          ; Restrict to $18 through $1B.
08:CFD1   8   8   ASL A
08:CFD2   8   8   ASL A
08:CFD3   8   8   TAX               ; Four-byte stride.
08:CFD4   8   8   REP #$20
08:CFD6  16   8   LDA $E18E,X
08:CFD9  16   8   ASL A
08:CFDA  16   8   CLC
08:CFDB  16   8   ADC $E18E,X
08:CFDE  16   8   STA $1A           ; Triple table X component.
08:CFE0  16   8   LDA $E190,X
08:CFE3  16   8   ASL A
08:CFE4  16   8   CLC
08:CFE5  16   8   ADC $E190,X
08:CFE8  16   8   STA $1C           ; Triple table Y component.
08:CFEA  16   8   LDA #$D491
08:CFED  16   8   STA $20           ; Descriptor $D491.
08:CFEF  16   8   SEP #$20
08:CFF1   8   8   LDA #$0E
08:CFF3   8   8   JSL $04B967       ; Script 14.
08:CFF7   8   8   LDA #$06
08:CFF9   8   8   STA $02           ; Select turret.
08:CFFB   8   8   RTS
```

### 08:CFFC

Timed response.

```asm
; Source    M   X   Instruction       Interpretation
08:CFFC   8   8   LDA $10
08:CFFE   8   8   TSB $11           ; Restore flag bits.
08:D000   8   8   LDA $33
08:D002   8   8   BMI $08:D008      ; Negative bypasses countdown.
08:D004   8   8   DEC $30           ; Zero wraps to $FF.
08:D006   8   8   BNE $08:D02A      ; While nonzero run active logic.
08:D008   8   8   JSL $02D58A       ; Check extended camera bounds.
08:D00C   8   8   BCS $08:D012      ; Carry set skips write.
08:D00E   8   8   LDA #$01
08:D010   8   8   STA $0E           ; Force status 1 when inside.
08:D012   8   8   JSL $02DB3F       ; Shared response.
08:D016   8   8   RTS
```

### 08:D017

Resume.

```asm
; Source    M   X   Instruction       Interpretation
08:D017   8   8   LDA $10
08:D019   8   8   TSB $11           ; Restore bits.
08:D01B   8   8   LDA #$02
08:D01D   8   8   STA $01           ; Restore state 2.
08:D01F   8   8   BRA $08:D02A      ; Run it now.
```

### 08:D021

Other response.

```asm
; Source    M   X   Instruction       Interpretation
08:D021   8   8   LDA $10
08:D023   8   8   TSB $11           ; Restore bits.
08:D025   8   8   JSL $02DDF6       ; Call shared handler.
08:D029   8   8   RTS
```

### 08:D02A

Check core and dispatch.

```asm
; Source    M   X   Instruction       Interpretation
08:D02A   8   8   LDA $10
08:D02C   8   8   TSB $11           ; OR saved flags.
08:D02E   8   8   REP #$30
08:D030  16  16   LDA $7FCD98       ; Read global core slot.
08:D034  16  16   TAX
08:D035  16  16   SEP #$20
08:D037   8  16   LDA $0000,X
08:D03A   8  16   BEQ $08:D04F      ; Empty retires.
08:D03C   8  16   LDA $0001,X
08:D03F   8  16   CMP #$04
08:D041   8  16   BEQ $08:D04F      ; Core state 4 retires.
08:D043   8  16   SEP #$10          ; Narrow X.
08:D045   8   8   JSL $02D636       ; Submit before movement.
08:D049   8   8   LDX $02
08:D04B   8   8   JSR ($D058,X)     ; Run variant logic.
08:D04E   8   8   RTS
```

### 08:D04F

Invalid core.

```asm
; Source    M   X   Instruction       Interpretation
08:D04F   8  16   SEP #$10          ; Narrow X.
08:D051   8   8   LDA #$04
08:D053   8   8   STA $01           ; Schedule state 4.
08:D055   8   8   STZ $02           ; Clear substate for retirement.
08:D057   8   8   RTS
```

### 08:D060

Retirement with zero substate.

```asm
; Source    M   X   Instruction       Interpretation
08:D060   8   8   LDA $10
08:D062   8   8   TSB $11
08:D064   8   8   LDA $02
08:D066   8   8   BNE $08:D073      ; Nonzero takes alternate path.
08:D068   8   8   LDA $0B
08:D06A   8   8   CMP #$02
08:D06C   8   8   BNE $08:D07F      ; Only cargo runs special cleanup.
08:D06E   8   8   JSR $D3AD         ; Clear cargo and request effects.
08:D071   8   8   BRA $08:D07F      ; Join slot clear.
```

### 08:D073

Other retirement and common release.

```asm
; Source    M   X   Instruction       Interpretation
08:D073   8   8   LDA $0B
08:D075   8   8   CMP #$02
08:D077   8   8   BNE $08:D07F      ; Only cargo resets the shared flag.
08:D079   8   8   LDA #$00
08:D07B   8   8   STA $7FCD91       ; Clear it.
08:D07F   8   8   JSL $02D933       ; Clear slot words including +$2C.
08:D083   8   8   RTS
```

### 08:D084

Nozzle.

```asm
; Source    M   X   Instruction       Interpretation
08:D084   8   8   LDX $03
08:D086   8   8   JSR ($D092,X)     ; Two actions.
08:D089   8   8   JSL $04B94A       ; Advance script.
08:D08D   8   8   JSL $04CB31       ; Test player even after scheduling removal.
08:D091   8   8   RTS
```

### 08:D096

In flight.

```asm
; Source    M   X   Instruction       Interpretation
08:D096   8   8   JSL $04C0F7       ; Check terrain.
08:D09A   8   8   LDA $2B
08:D09C   8   8   BIT #$04
08:D09E   8   8   BNE $08:D0AF      ; Bit 2 takes priority.
08:D0A0   8   8   BIT #$02
08:D0A2   8   8   BEQ $08:D0AA      ; Bit 1 clear keeps X speed.
08:D0A4   8   8   REP #$20
08:D0A6  16   8   STZ $1A           ; Stop X.
08:D0A8  16   8   SEP #$20
08:D0AA   8   8   JSL $02D7C2       ; Apply acceleration and move.
08:D0AE   8   8   RTS
```

### 08:D0AF

Floor hit.

```asm
; Source    M   X   Instruction       Interpretation
08:D0AF   8   8   LDA #$78
08:D0B1   8   8   STA $34           ; Hold for 120 updates.
08:D0B3   8   8   LDA #$02
08:D0B5   8   8   STA $03           ; Switch to residue.
08:D0B7   8   8   RTS
```

### 08:D0B8

Residue.

```asm
; Source    M   X   Instruction       Interpretation
08:D0B8   8   8   JSL $04C0F7       ; Update terrain.
08:D0BC   8   8   DEC $34           ; Count down.
08:D0BE   8   8   BNE $08:D0C7      ; Nonzero may emit effects.
08:D0C0   8   8   LDA #$04
08:D0C2   8   8   STA $01           ; Schedule removal.
08:D0C4   8   8   STA $02           ; Use ordinary release.
08:D0C6   8   8   RTS
```

### 08:D0C7

Residue effects.

```asm
; Source    M   X   Instruction       Interpretation
08:D0C7   8   8   LDA $09CC
08:D0CA   8   8   AND #$0F
08:D0CC   8   8   BNE $08:D0DF      ; Every sixteenth $09CC value.
08:D0CE   8   8   STZ $0001
08:D0D1   8   8   LDA #$07
08:D0D3   8   8   STA $0000         ; Use mask 7.
08:D0D6   8   8   JSR $D299         ; Three independent requests.
08:D0D9   8   8   JSR $D299
08:D0DC   8   8   JSR $D299
08:D0DF   8   8   RTS
```

### 08:D0E0

Cargo.

```asm
; Source    M   X   Instruction       Interpretation
08:D0E0   8   8   LDA $10
08:D0E2   8   8   TSB $11
08:D0E4   8   8   LDA $0E
08:D0E6   8   8   BEQ $08:D106      ; Failed submission retires.
08:D0E8   8   8   LDA $37
08:D0EA   8   8   BNE $08:D102      ; Forced removal byte bypasses motion.
08:D0EC   8   8   LDX $03
08:D0EE   8   8   JSR ($D111,X)     ; Run action.
08:D0F1   8   8   JSL $02D7C2       ; Accelerate and move even after action cleanup.
08:D0F5   8   8   JSL $04CB74       ; Then scan weapons.
08:D0F9   8   8   BMI $08:D102      ; Negative triggers cleanup.
08:D0FB   8   8   BEQ $08:D101      ; Zero returns.
08:D0FD   8   8   LDA #$0E
08:D0FF   8   8   TRB $11           ; Positive clears flag bits 1 through 3.
08:D101   8   8   RTS
```

### 08:D102

Cargo removal request.

```asm
; Source    M   X   Instruction       Interpretation
08:D102   8   8   JSR $D3AD         ; Clear flag and issue effects.
08:D105   8   8   RTS
```

### 08:D106

Offscreen cargo.

```asm
; Source    M   X   Instruction       Interpretation
08:D106   8   8   LDA #$04
08:D108   8   8   STA $01           ; Set state 4.
08:D10A   8   8   STA $02           ; Set substate 4.
08:D10C   8   8   LDA #$02
08:D10E   8   8   STA $3B           ; Mark +$3B.
08:D110   8   8   RTS
```

### 08:D117

Falling cargo.

```asm
; Source    M   X   Instruction       Interpretation
08:D117   8   8   JSR $D284         ; Check vertical speed.
08:D11A   8   8   JSR $D442         ; Check flood signal.
08:D11D   8   8   JSL $04C0F7       ; Terrain test.
08:D121   8   8   LDA $2B
08:D123   8   8   BIT #$04
08:D125   8   8   BEQ $08:D13F      ; No floor skips transition.
08:D127   8   8   REP #$20
08:D129  16   8   STZ $1C           ; Stop vertical movement.
08:D12B  16   8   SEP #$20
08:D12D   8   8   STZ $1E           ; Disable gravity.
08:D12F   8   8   LDA #$02
08:D131   8   8   STA $03           ; Default to action 2.
08:D133   8   8   LDA $36
08:D135   8   8   BPL $08:D13F      ; Positive or zero stays there.
08:D137   8   8   LDA #$3C
08:D139   8   8   STA $34           ; Armed waits 60.
08:D13B   8   8   LDA #$04
08:D13D   8   8   STA $03           ; Armed uses action 4.
08:D13F   8   8   JSL $04CB31       ; Player contact.
08:D143   8   8   RTS
```

### 08:D144

Unarmed cargo.

```asm
; Source    M   X   Instruction       Interpretation
08:D144   8   8   LDA #$80
08:D146   8   8   STA $2C           ; Seed flags.
08:D148   8   8   JSL $04BFAE       ; Check overlap.
08:D14C   8   8   LDA $7FCD97
08:D150   8   8   BNE $08:D156      ; Flood skips terrain.
08:D152   8   8   JSL $04C0F7       ; Test terrain before flooding.
08:D156   8   8   JSR $D3FB         ; Compare to camera plus 232.
08:D159   8   8   BPL $08:D169      ; At or beyond limit request removal.
08:D15B   8   8   JSR $D409         ; Flood adjustment.
08:D15E   8   8   LDA $2C
08:D160   8   8   AND #$01
08:D162   8   8   BEQ $08:D168      ; Bit 0 gates service.
08:D164   8   8   JSL $04C07F       ; Conditional service.
08:D168   8   8   RTS
```

### 08:D169

Unarmed limit.

```asm
; Source    M   X   Instruction       Interpretation
08:D169   8   8   JSR $D3AD         ; Request cleanup.
08:D16C   8   8   RTS
```

### 08:D16D

Armed cargo.

```asm
; Source    M   X   Instruction       Interpretation
08:D16D   8   8   JSR $D409         ; Flood adjustment first.
08:D170   8   8   LDA $7FCD97
08:D174   8   8   BNE $08:D1B3      ; Flood skips boundary and firing checks.
08:D176   8   8   JSL $04C0F7       ; Test terrain before flooding.
08:D17A   8   8   JSR $D3FB         ; Test horizontal limit.
08:D17D   8   8   BPL $08:D1BC      ; At or beyond limit request removal.
08:D17F   8   8   LDA $36
08:D181   8   8   AND #$7F
08:D183   8   8   BEQ $08:D192      ; Low seven bits zero count down.
08:D185   8   8   CMP #$01
08:D187   8   8   BEQ $08:D19E      ; One inspects firing marker.
08:D189   8   8   LDA #$7F
08:D18B   8   8   TRB $36           ; Otherwise clear low bits.
08:D18D   8   8   LDA #$3C
08:D18F   8   8   STA $34           ; Reload 60 and return early.
08:D191   8   8   RTS
```

### 08:D192

Cooldown.

```asm
; Source    M   X   Instruction       Interpretation
08:D192   8   8   DEC $34
08:D194   8   8   BNE $08:D1B3      ; Nonzero still updates contact and script.
08:D196   8   8   LDA #$05
08:D198   8   8   JSL $04B967       ; Select script 5.
08:D19C   8   8   BRA $08:D1B1      ; Increment phase.
```

### 08:D19E

Firing.

```asm
; Source    M   X   Instruction       Interpretation
08:D19E   8   8   LDA $0F
08:D1A0   8   8   BMI $08:D1AB      ; Negative ends cycle.
08:D1A2   8   8   CMP #$01
08:D1A4   8   8   BNE $08:D1B3      ; Only value 1 requests a shot.
08:D1A6   8   8   JSR $D34B         ; No local one-shot latch.
08:D1A9   8   8   BRA $08:D1B3      ; Continue regardless of success.
```

### 08:D1AB

End firing and common tail.

```asm
; Source    M   X   Instruction       Interpretation
08:D1AB   8   8   LDA #$04
08:D1AD   8   8   JSL $04B967       ; Restore script 4.
08:D1B1   8   8   INC $36           ; Increment phase.
08:D1B3   8   8   JSL $04CB31       ; Contact.
08:D1B7   8   8   JSL $04B94A       ; Advance.
08:D1BB   8   8   RTS
```

### 08:D1BC

Armed limit.

```asm
; Source    M   X   Instruction       Interpretation
08:D1BC   8   8   JSR $D3AD         ; Request cleanup.
08:D1BF   8   8   RTS
```

### 08:D1C0

Flood.

```asm
; Source    M   X   Instruction       Interpretation
08:D1C0   8   8   LDX $03
08:D1C2   8   8   JSR ($D1CE,X)     ; Four actions.
08:D1C5   8   8   JSL $04CB31       ; Contact precedes animation.
08:D1C9   8   8   JSL $04B94A       ; Advance even in stationary phase.
08:D1CD   8   8   RTS
```

### 08:D1D6

Wait for script 15.

```asm
; Source    M   X   Instruction       Interpretation
08:D1D6   8   8   LDA $0F
08:D1D8   8   8   BPL $08:D1FC      ; Nonnegative waits.
08:D1DA   8   8   LDA #$10
08:D1DC   8   8   JSL $04B967       ; Start script 16.
08:D1E0   8   8   LDA #$60
08:D1E2   8   8   STA $34           ; Load 96.
08:D1E4   8   8   LDA #$01
08:D1E6   8   8   STA $08ED         ; Set both control bytes.
08:D1E9   8   8   STA $08F4
08:D1EC   8   8   LDA #$02
08:D1EE   8   8   STA $03           ; Enter pour.
08:D1F0   8   8   REP #$10
08:D1F2   8  16   LDY #$0001
08:D1F5   8  16   SEP #$10
08:D1F7   8   8   LDY #$01
08:D1F9   8   8   JSR $D2F7         ; Request effect variant 1.
08:D1FC   8   8   RTS
```

### 08:D1FD

Pour.

```asm
; Source    M   X   Instruction       Interpretation
08:D1FD   8   8   JSR $D42C         ; Update scroll.
08:D200   8   8   LDA #$42
08:D202   8   8   JSL $01802B       ; Request cue.
08:D206   8   8   DEC $34           ; Count down.
08:D208   8   8   BNE $08:D214      ; Nonzero keeps pouring.
08:D20A   8   8   LDA #$11
08:D20C   8   8   JSL $04B967       ; Start script 17.
08:D210   8   8   LDA #$04
08:D212   8   8   STA $03           ; Enter finish wait.
08:D214   8   8   RTS
```

### 08:D215

Finish.

```asm
; Source    M   X   Instruction       Interpretation
08:D215   8   8   LDA $0F
08:D217   8   8   BPL $08:D246      ; Nonnegative waits.
08:D219   8   8   LDA #$01
08:D21B   8   8   STA $7FCD97       ; Publish flood completion.
08:D21F   8   8   LDA #$0C
08:D221   8   8   STA $12           ; Selector $0C.
08:D223   8   8   REP #$20
08:D225  16   8   LDA $1E5D
08:D228  16   8   CLC
08:D229  16   8   ADC #$0080
08:D22C  16   8   STA $05           ; Camera X plus 128.
08:D22E  16   8   LDA $1E60
08:D231  16   8   CLC
08:D232  16   8   ADC #$00B8
08:D235  16   8   STA $08           ; Camera Y plus 184.
08:D237  16   8   LDA #$D49B
08:D23A  16   8   STA $20           ; Wide descriptor $D49B.
08:D23C  16   8   SEP #$20
08:D23E   8   8   LDA #$02
08:D240   8   8   STA $3B           ; Set marker.
08:D242   8   8   LDA #$06
08:D244   8   8   STA $03           ; Enter stationary action.
08:D246   8   8   RTS
```

### 08:D247

Stationary flood.

```asm
; Source    M   X   Instruction       Interpretation
08:D247   8   8   RTS               ; Return to common tail.
```

### 08:D248

Turret shot.

```asm
; Source    M   X   Instruction       Interpretation
08:D248   8   8   JSL $02D78E       ; Move first.
08:D24C   8   8   LDA $0E
08:D24E   8   8   BEQ $08:D259      ; Test earlier submission status.
08:D250   8   8   JSL $04CB31       ; Check player.
08:D254   8   8   JSL $02D636       ; Submit new position.
08:D258   8   8   RTS
```

### 08:D259

Turret exit.

```asm
; Source    M   X   Instruction       Interpretation
08:D259   8   8   LDA #$04
08:D25B   8   8   STA $01           ; Schedule removal.
08:D25D   8   8   STA $02           ; Use ordinary path.
08:D25F   8   8   LDA #$02
08:D261   8   8   STA $3B           ; Set marker.
08:D263   8   8   RTS
```

### 08:D264

Nozzle speed.

```asm
; Source    M   X   Instruction       Interpretation
08:D264   8   8   LDA #$40
08:D266   8   8   STA $1E           ; Set gravity $40.
08:D268   8   8   STZ $1F
08:D26A   8   8   REP #$20
08:D26C  16   8   STZ $1A
08:D26E  16   8   LDA $05
08:D270  16   8   SEC
08:D271  16   8   SBC $09DD         ; Subtract player X.
08:D274  16   8   ASL A
08:D275  16   8   ASL A
08:D276  16   8   ASL A             ; Multiply word by eight.
08:D277  16   8   BMI $08:D27D      ; Keep negative values.
08:D279  16   8   EOR #$FFFF
08:D27C  16   8   INC A             ; Negate nonnegative values.
08:D27D  16   8   STA $1A           ; Store speed.
08:D27F  16   8   STZ $1C           ; Reset Y speed.
08:D281  16   8   SEP #$20
08:D283   8   8   RTS
```

### 08:D284

Cargo speed check.

```asm
; Source    M   X   Instruction       Interpretation
08:D284   8   8   REP #$20
08:D286  16   8   LDA $1C
08:D288  16   8   CMP #$0300
08:D28B  16   8   BMI $08:D296      ; Negative subtraction result skips change.
08:D28D  16   8   LDA #$FD00
08:D290  16   8   STA $1C           ; At threshold write $FD00.
08:D292  16   8   SEP #$20
08:D294   8   8   STZ $1E           ; Stop gravity.
08:D296   8   8   SEP #$20          ; Taken branch enters with M16, fallthrough M8.
08:D298   8   8   RTS
```

### 08:D3AD

Cargo cleanup.

```asm
; Source    M   X   Instruction       Interpretation
08:D3AD   8   8   LDA #$00
08:D3AF   8   8   STA $7FCD91       ; Clear cargo flag.
08:D3B3   8   8   LDA #$04
08:D3B5   8   8   STA $01           ; Set state 4.
08:D3B7   8   8   STA $02           ; Ordinary release.
08:D3B9   8   8   LDA #$02
08:D3BB   8   8   STA $3B           ; Set marker.
08:D3BD   8   8   JSR $D38A         ; Request effects.
08:D3C0   8   8   RTS
```

### 08:D3C1

Random cargo choice.

```asm
; Source    M   X   Instruction       Interpretation
08:D3C1   8   8   JSL $04BE35       ; Sample once.
08:D3C5   8   8   AND #$01
08:D3C7   8   8   BEQ $08:D3E3      ; Low bit zero arms cargo.
08:D3C9   8   8   JSL $04BE35       ; Other case consumes another sample.
08:D3CD   8   8   AND #$C0
08:D3CF   8   8   TSB $11           ; OR two high bits into flags.
08:D3D1   8   8   STZ $36           ; Unarmed.
08:D3D3   8   8   LDA #$06
08:D3D5   8   8   JSL $04B967       ; Script 6.
08:D3D9   8   8   REP #$20
08:D3DB  16   8   LDA #$D473
08:D3DE  16   8   STA $20           ; Descriptor $D473.
08:D3E0  16   8   SEP #$20
08:D3E2   8   8   RTS
```

### 08:D3E3

Armed choice.

```asm
; Source    M   X   Instruction       Interpretation
08:D3E3   8   8   LDA #$40
08:D3E5   8   8   TRB $11           ; Clear bit 6.
08:D3E7   8   8   LDA #$80
08:D3E9   8   8   STA $36           ; Arm high bit.
08:D3EB   8   8   LDA #$04
08:D3ED   8   8   JSL $04B967       ; Script 4.
08:D3F1   8   8   REP #$20
08:D3F3  16   8   LDA #$D487
08:D3F6  16   8   STA $20           ; Descriptor $D487.
08:D3F8  16   8   SEP #$20
08:D3FA   8   8   RTS
```

### 08:D3FB

Horizontal check.

```asm
; Source    M   X   Instruction       Interpretation
08:D3FB   8   8   REP #$20
08:D3FD  16   8   LDA $05
08:D3FF  16   8   SEC
08:D400  16   8   SBC $1E5D         ; Subtract camera X.
08:D403  16   8   CMP #$00E8        ; Return N from comparison with $E8.
08:D406  16   8   SEP #$20
08:D408   8   8   RTS
```

### 08:D409

Flood adjustment.

```asm
; Source    M   X   Instruction       Interpretation
08:D409   8   8   LDA $7FCD97
08:D40D   8   8   BEQ $08:D42B      ; No flood skips it.
08:D40F   8   8   REP #$20
08:D411  16   8   INC $08           ; Increment integer Y.
08:D413  16   8   LDA #$000F
08:D416  16   8   STA $0000         ; Use mask 15.
08:D419  16   8   SEP #$20
08:D41B   8   8   LDA $09CB
08:D41E   8   8   AND #$0F
08:D420   8   8   BNE $08:D42B      ; Every sixteenth $09CB value.
08:D422   8   8   JSR $D299         ; Three effect requests.
08:D425   8   8   JSR $D299
08:D428   8   8   JSR $D299
08:D42B   8   8   RTS
```

### 08:D42C

Flood scroll.

```asm
; Source    M   X   Instruction       Interpretation
08:D42C   8   8   REP #$20
08:D42E  16   8   LDA $7FCD9A
08:D432  16   8   CMP #$0150        ; Compare to $0150.
08:D435  16   8   BPL $08:D43F      ; Stop increasing at limit.
08:D437  16   8   INC A
08:D438  16   8   STA $7FCD9A       ; Increment for first 24 of 96 updates.
08:D43C  16   8   STA $00BF         ; Mirror new value.
08:D43F  16   8   SEP #$20
08:D441   8   8   RTS
```

### 08:D442

Flood effect condition.

```asm
; Source    M   X   Instruction       Interpretation
08:D442   8   8   LDA $7FCD97
08:D446   8   8   BEQ $08:D466      ; Require flood.
08:D448   8   8   REP #$20
08:D44A  16   8   LDA $08
08:D44C  16   8   AND #$00FF
08:D44F  16   8   CLC
08:D450  16   8   ADC #$0008        ; Add eight to Y low byte in word mode.
08:D453  16   8   CMP #$00B0
08:D456  16   8   SEP #$20
08:D458   8   8   BMI $08:D466      ; Below $B0 skips request.
08:D45A   8   8   REP #$10
08:D45C   8  16   LDY #$0000
08:D45F   8  16   SEP #$10
08:D461   8   8   LDY #$00
08:D463   8   8   JSR $D2F7         ; Request variant 0.
08:D466   8   8   RTS
```

### 08:D34B

Request turret shot from cargo.

```asm
; Source    M   X   Instruction       Interpretation
08:D34B   8   8   REP #$10
08:D34D   8  16   JSL $02D8DE       ; Allocate in same pool.
08:D351   8  16   BNE $08:D387      ; Full skips shot and cue.
08:D353   8  16   INC $0000,X
08:D356   8  16   LDA #$1B
08:D358   8  16   STA $000A,X       ; ID $1B.
08:D35B   8  16   LDA $18
08:D35D   8  16   STA $0018,X
08:D360   8  16   LDA $16
08:D362   8  16   STA $0016,X
08:D365   8  16   LDA $10
08:D367   8  16   STA $0011,X       ; Use saved flags.
08:D36A   8  16   LDA #$06
08:D36C   8  16   STA $000B,X       ; Variant 6.
08:D36F   8  16   REP #$20
08:D371  16  16   LDA $05
08:D373  16  16   SEC
08:D374  16  16   SBC #$0008
08:D377  16  16   STA $0005,X       ; X minus eight.
08:D37A  16  16   LDA $08
08:D37C  16  16   STA $0008,X       ; Same Y.
08:D37F  16  16   SEP #$30
08:D381   8   8   LDA #$2E
08:D383   8   8   JSL $01802B       ; Cue on success.
08:D387   8   8   SEP #$10          ; Failure enters X16, success X8.
08:D389   8   8   RTS
```

### 08:D38A

Cargo effect requests.

```asm
; Source    M   X   Instruction       Interpretation
08:D38A   8   8   LDA #$02
08:D38C   8   8   STA $0000         ; Selector 2.
08:D38F   8   8   LDA #$2B
08:D391   8   8   STA $0001
08:D394   8   8   LDA #$07
08:D396   8   8   JSL $02D9C0       ; Request $2B subcode 7.
08:D39A   8   8   LDA #$08
08:D39C   8   8   JSL $02D9C0       ; Request 8.
08:D3A0   8   8   LDA #$09
08:D3A2   8   8   JSL $02D9C0       ; Request 9.
08:D3A6   8   8   LDA #$0A
08:D3A8   8   8   JSL $02D9C0       ; Request 10. Failures unchecked.
08:D3AC   8   8   RTS
```

### 08:D299

Small effects.

```asm
; Source    M   X   Instruction       Interpretation
08:D299   8   8   PHP               ; Save entry width.
08:D29A   8   8   REP #$10
08:D29C   8  16   JSL $02D859       ; Allocate in $1818 pool.
08:D2A0   8  16   BNE $08:D2F5      ; Failure goes to PLP with X16.
08:D2A2   8  16   INC $0000,X
08:D2A5   8  16   LDA #$10
08:D2A7   8  16   STA $000A,X       ; ID $10.
08:D2AA   8  16   LDA #$01
08:D2AC   8  16   STA $0001,X
08:D2AF   8  16   LDA #$10
08:D2B1   8  16   STA $0002,X
08:D2B4   8  16   STZ $0003,X
08:D2B7   8  16   STZ $0018,X
08:D2BA   8  16   LDA #$24
08:D2BC   8  16   STA $0011,X
08:D2BF   8  16   LDA #$17
08:D2C1   8  16   STA $0016,X
08:D2C4   8  16   LDA #$02
08:D2C6   8  16   STA $0012,X
08:D2C9   8  16   JSL $04BE35       ; Advance generator.
08:D2CD   8  16   LDA $09D7
08:D2D0   8  16   REP #$20
08:D2D2  16  16   AND $0000         ; Mask low byte.
08:D2D5  16  16   CLC
08:D2D6  16  16   ADC $05
08:D2D8  16  16   STA $0005,X       ; Offset X.
08:D2DB  16  16   LDA $08
08:D2DD  16  16   STA $0008,X
08:D2E0  16  16   LDA #$0100
08:D2E3  16  16   STA $001C,X       ; Set upward speed.
08:D2E6  16  16   STZ $001A,X
08:D2E9  16  16   PHD
08:D2EA  16  16   TXA
08:D2EB  16  16   TCD               ; Temporarily select effect direct page.
08:D2EC  16  16   SEP #$30
08:D2EE   8   8   LDA #$00
08:D2F0   8   8   JSL $04B967       ; Start script 0.
08:D2F4   8   8   PLD               ; Restore caller direct page.
08:D2F5   8   8   PLP               ; Restore widths.
```

### 08:D2F6

After PLP.

```asm
; Source    M   X   Instruction       Interpretation
08:D2F6   8   8   RTS               ; Return.
```

### 08:D2F7

Flood effect.

```asm
; Source    M   X   Instruction       Interpretation
08:D2F7   8   8   REP #$10
08:D2F9   8  16   JSL $02D859       ; Allocate in $1818 pool.
08:D2FD   8  16   BNE $08:D348      ; Full skips cue.
08:D2FF   8  16   INC $0000,X
08:D302   8  16   LDA #$2F
08:D304   8  16   STA $000A,X       ; ID $2F.
08:D307   8  16   LDA $18
08:D309   8  16   STA $0018,X
08:D30C   8  16   LDA $16
08:D30E   8  16   STA $0016,X
08:D311   8  16   LDA #$3B
08:D313   8  16   STA $0011,X
08:D316   8  16   TYA
08:D317   8  16   STA $000B,X       ; Copy Y argument.
08:D31A   8  16   LDA $D4C1,Y       ; Per-variant byte.
08:D31D   8  16   STA $001F,X
08:D320   8  16   REP #$20
08:D322  16  16   TYA
08:D323  16  16   AND #$00FF
08:D326  16  16   ASL A             ; Double index for X offsets.
08:D327  16  16   TAY
08:D328  16  16   LDA $05
08:D32A  16  16   SEC
08:D32B  16  16   SBC $D4C3,Y       ; Subtract word.
08:D32E  16  16   STA $0005,X
08:D331  16  16   LDA $001E60
08:D335  16  16   CLC
08:D336  16  16   ADC #$00B0
08:D339  16  16   STA $0008,X       ; Camera Y plus 176.
08:D33C  16  16   TDC
08:D33D  16  16   STA $001C,X       ; Parent link.
08:D340  16  16   SEP #$30
08:D342   8   8   LDA #$42
08:D344   8   8   JSL $01802B       ; Cue on success.
08:D348   8   8   SEP #$10          ; Failure enters X16, success X8.
08:D34A   8   8   RTS
```

### 08:D467

Flood setup effect.

```asm
; Source    M   X   Instruction       Interpretation
08:D467   8   8   REP #$10
08:D469   8  16   JSL $02D859       ; Allocate in $1818 pool.
08:D46D   8  16   BNE $08:D49F      ; Failure joins SEP with M8. Success arrives with M16.
08:D46F   8  16   INC $0000,X
08:D472   8  16   LDA #$16
08:D474   8  16   STA $000A,X       ; ID $16.
08:D477   8  16   LDA $18
08:D479   8  16   STA $0018,X
08:D47C   8  16   LDA $16
08:D47E   8  16   STA $0016,X
08:D481   8  16   LDA $10
08:D483   8  16   STA $0011,X
08:D486   8  16   LDA #$14
08:D488   8  16   STA $000B,X       ; Subcode $14.
08:D48B   8  16   REP #$20
08:D48D  16  16   LDA $05
08:D48F  16  16   STA $0005,X
08:D492  16  16   LDA $08
08:D494  16  16   CLC
08:D495  16  16   ADC #$003A
08:D498  16  16   STA $0008,X       ; Y plus 58.
08:D49B  16  16   TDC
08:D49C  16  16   STA $001E,X       ; Parent link.
08:D49F  16  16   SEP #$30
08:D4A1   8   8   RTS
```

### 02:D8DE

Projectile allocator.

```asm
; Source    M   X   Instruction       Interpretation
02:D8DE   8   8   REP #$30
02:D8E0  16  16   LDX #$1318        ; First slot.
02:D8E3  16  16   LDA $0000,X
02:D8E6  16  16   BEQ $02:D8F8      ; Zero activity and state word qualifies.
02:D8E8  16  16   TXA
02:D8E9  16  16   CLC
02:D8EA  16  16   ADC #$0040        ; Advance $40.
02:D8ED  16  16   TAX
02:D8EE  16  16   CPX #$1518
02:D8F1  16  16   BCC $02:D8E3      ; Search eight slots.
02:D8F3  16  16   SEP #$20
02:D8F5   8  16   LDA #$01          ; Full returns A 1 with Z clear and X16.
02:D8F7   8  16   RTL
```

### 02:D8F8

Allocator success.

```asm
; Source    M   X   Instruction       Interpretation
02:D8F8  16  16   SEP #$20
02:D8FA   8  16   LDA #$03          ; Default receiver.
02:D8FC   8  16   STA $0028,X
02:D8FF   8  16   SEP #$22          ; Return M8 X16 and set Z.
02:D901   8  16   RTL
```

### 80:DD20

Enemy dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
80:DD20   8   8   LDA $0A
80:DD22   8   8   ASL A
80:DD23   8   8   TAX
80:DD24   8   8   JMP ($FA2F,X)     ; ID $5A selects parent.
```

### 80:FCC9

Core bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FCC9   8   8   JSL $13C5FD       ; Enter Press Disposer.
80:FCCD   8   8   RTS
```

### 13:C5FD

Owner state.

```asm
; Source    M   X   Instruction       Interpretation
13:C5FD   8   8   LDX $01
13:C5FF   8   8   JSR ($C603,X)     ; State 0 initializes and 2 updates.
13:C602   8   8   RTL
```

### 13:C60F

Owner setup.

```asm
; Source    M   X   Instruction       Interpretation
13:C60F   8   8   LDX $02
13:C611   8   8   JSR ($C615,X)     ; Offset 2 publishes core.
13:C614   8   8   RTS
```

### 13:C65B

Core reference.

```asm
; Source    M   X   Instruction       Interpretation
13:C65B   8   8   LDA #$06
13:C65D   8   8   STA $26
13:C65F   8   8   STZ $27           ; Clear health.
13:C661   8   8   STZ $18
13:C663   8   8   LDA #$0C
13:C665   8   8   STA $12
13:C667   8   8   STZ $2F
13:C669   8   8   LDA #$09
13:C66B   8   8   STA $11
13:C66D   8   8   STA $38
13:C66F   8   8   LDA $28
13:C671   8   8   STA $1F57
13:C674   8   8   REP #$21          ; Word A and clear carry.
13:C676  16   8   LDA #$00D0
13:C679  16   8   ADC $1E5D
13:C67C  16   8   STA $05           ; Position at camera X plus 208.
13:C67E  16   8   LDA #$0040
13:C681  16   8   CLC
13:C682  16   8   ADC $1E60
13:C685  16   8   STA $08           ; Camera Y plus 64.
13:C687  16   8   LDA #$CE57
13:C68A  16   8   STA $20
13:C68C  16   8   LDA #$FD00
13:C68F  16   8   STA $1C
13:C691  16   8   STZ $1A
13:C693  16   8   TDC               ; Capture direct page.
13:C694  16   8   STA $1F1F
13:C697  16   8   STA $7FCD98       ; Publish to all projectiles.
13:C69B  16   8   SEP #$20          ; Resume byte A.
13:C69D   8   8   LDA #$04
13:C69F   8   8   STA $02
13:C6A1   8   8   LDA #$01
13:C6A3   8   8   STA $7FCD91       ; Initialize cargo byte.
13:C6A7   8   8   LDA #$1E
13:C6A9   8   8   STA $39           ; Start 30 ticks.
13:C6AB   8   8   RTS
```

### 13:C7C5

Owner action.

```asm
; Source    M   X   Instruction       Interpretation
13:C7C5   8   8   LDX $02
13:C7C7   8   8   JSR ($C7CB,X)     ; Core, nozzle and dispenser have separate paths.
13:C7CA   8   8   RTS
```

### 13:C7D5

Core step.

```asm
; Source    M   X   Instruction       Interpretation
13:C7D5   8   8   JSL $04D8D5       ; Common setup.
13:C7D9   8   8   JSL $02DF64       ; Restore or mask owner flags.
13:C7DD   8   8   JSR $D299         ; Core control helper.
13:C7E0   8   8   LDX $03
13:C7E2   8   8   JSR ($C863,X)     ; Step 4 handles descent.
```

### 13:C8DC

Descent.

```asm
; Source    M   X   Instruction       Interpretation
13:C8DC   8   8   JSR $CF8C
13:C8DF   8   8   JSR $D13B         ; Check cargo overlap condition.
13:C8E2   8   8   DEC $39
13:C8E4   8   8   BNE $13:C91E      ; Nonzero continues movement.
13:C8E6   8   8   LDA #$49
13:C8E8   8   8   JSL $01802B       ; Request cue.
13:C8EC   8   8   LDA #$3C
13:C8EE   8   8   JSL $04D599       ; Request shake.
13:C8F2   8   8   REP #$20
13:C8F4  16   8   LDA #$01B0
13:C8F7  16   8   STA $1EA4         ; Publish position.
13:C8FA  16   8   LDA #$0040
13:C8FD  16   8   CLC
13:C8FE  16   8   ADC $1E60
13:C901  16   8   CLC
13:C902  16   8   ADC #$0050
13:C905  16   8   STA $08           ; Set Y.
13:C907  16   8   SEP #$20
13:C909   8   8   LDA $7FCD97
13:C90D   8   8   BNE $13:C915      ; Already flooded skips request.
13:C90F   8   8   LDA $7FCD96
13:C913   8   8   BNE $13:C922      ; Nonzero destruction flag requests flood.
13:C915   8   8   LDA #$06
13:C917   8   8   STA $03
13:C919   8   8   LDA #$78
13:C91B   8   8   STA $39           ; Otherwise wait 120.
13:C91D   8   8   RTS
```

### 13:C91E

Still descending.

```asm
; Source    M   X   Instruction       Interpretation
13:C91E   8   8   JSR $CF4D         ; Move.
13:C921   8   8   RTS
```

### 13:C922

Request flood.

```asm
; Source    M   X   Instruction       Interpretation
13:C922   8   8   JSR $CE11         ; Attempt allocation.
13:C925   8   8   LDA #$0A
13:C927   8   8   STA $03           ; Enter wait even on failure.
13:C929   8   8   RTS
```

### 13:C967

Wait for flood.

```asm
; Source    M   X   Instruction       Interpretation
13:C967   8   8   LDA $7FCD97
13:C96B   8   8   BEQ $13:C97A      ; Zero keeps waiting.
13:C96D   8   8   LDA #$32
13:C96F   8   8   STA $39           ; Reload 50.
13:C971   8   8   LDY #$0D
13:C973   8   8   JSR $CF6B         ; Issue control request.
13:C976   8   8   LDA #$06
13:C978   8   8   STA $03           ; Advance.
13:C97A   8   8   RTS
```

### 13:C994

Nozzle step.

```asm
; Source    M   X   Instruction       Interpretation
13:C994   8   8   LDX $03
13:C996   8   8   JSR ($C9B9,X)     ; Step 4 fires.
13:C999   8   8   JSL $02D636       ; Submit, possibly with X16 after a full pool.
13:C99D   8   8   JSL $04CB74       ; Scan weapons.
13:C9A1   8   8   BMI $13:C9B0      ; Negative schedules a break.
13:C9A3   8   8   BEQ $13:C9A9      ; Zero returns.
13:C9A5   8   8   LDA #$0E
13:C9A7   8   8   TRB $11           ; Positive clears flag bits.
13:C9A9   8   8   RTS
```

### 13:CA25

Fire gate.

```asm
; Source    M   X   Instruction       Interpretation
13:CA25   8   8   JSL $02D78E       ; Move.
13:CA29   8   8   DEC $39
13:CA2B   8   8   BNE $13:CA34      ; Wait for expiry.
13:CA2D   8   8   JSR $CDD0         ; Attempt nozzle shot.
13:CA30   8   8   LDA #$06
13:CA32   8   8   STA $03           ; Advance even on failure.
13:CA34   8   8   RTS
```

### 13:CC65

Dispenser step.

```asm
; Source    M   X   Instruction       Interpretation
13:CC65   8  16   SEP #$10          ; Narrow index.
13:CC67   8   8   LDX $03
13:CC69   8   8   JSR ($CC71,X)     ; Step 2 checks cargo.
13:CC6C   8   8   JSL $02D636       ; Submit with X16 on an allocation miss or X8 on ordinary paths.
13:CC70   8   8   RTS
```

### 13:CC8E

Drop gate.

```asm
; Source    M   X   Instruction       Interpretation
13:CC8E   8   8   DEC $39
13:CC90   8   8   BNE $13:CCAC      ; Wait for expiry.
13:CC92   8   8   LDA $3A
13:CC94   8   8   BNE $13:CCA5      ; Prior drop skips request.
13:CC96   8   8   JSR $CFAD         ; Test availability.
13:CC99   8   8   BNE $13:CCA5      ; Busy skips request.
13:CC9B   8   8   JSR $CD51         ; Try cargo.
13:CC9E   8   8   LDA #$1E
13:CCA0   8   8   STA $39           ; Reload 30 even on failure.
13:CCA2   8   8   INC $3A           ; Mark attempt.
13:CCA4   8   8   RTS
```

### 13:CCA5

Skip drop.

```asm
; Source    M   X   Instruction       Interpretation
13:CCA5   8   8   LDA #$78
13:CCA7   8   8   STA $39           ; Wait 120.
13:CCA9   8   8   STZ $03           ; Restart.
13:CCAB   8   8   RTS
```

### 13:CCAC

Dispenser waiting.

```asm
; Source    M   X   Instruction       Interpretation
13:CCAC   8   8   REP #$20          ; Timer still running.
13:CCAE  16   8   LDA $05
13:CCB0  16   8   EOR #$0001
13:CCB3  16   8   STA $05           ; Toggle low X bit.
13:CCB5  16   8   SEP #$20
13:CCB7   8   8   RTS
```

### 13:CD51

Cargo precondition.

```asm
; Source    M   X   Instruction       Interpretation
13:CD51   8   8   LDA $7FCD96
13:CD55   8   8   BEQ $13:CD5D      ; Clear permits request.
13:CD57   8   8   LDA $7FCD97
13:CD5B   8   8   BEQ $13:CDCF      ; Destroyed nozzle without flood suppresses it.
```

### 13:CD5D

Cargo allocator call.

```asm
; Source    M   X   Instruction       Interpretation
13:CD5D   8   8   JSL $02D8DE       ; Returns M8 X16.
```

### 13:CD61

Cargo creation.

```asm
; Source    M   X   Instruction       Interpretation
13:CD61   8  16   BNE $13:CDCF      ; Full skips all writes.
13:CD63   8  16   REP #$10
13:CD65   8  16   INC $0000,X
13:CD68   8  16   LDA #$1B
13:CD6A   8  16   STA $000A,X       ; Install $1B.
13:CD6D   8  16   LDA $18
13:CD6F   8  16   STA $0018,X
13:CD72   8  16   LDA $16
13:CD74   8  16   STA $0016,X
13:CD77   8  16   LDA $11
13:CD79   8  16   ORA $38
13:CD7B   8  16   AND #$EF
13:CD7D   8  16   STA $0011,X       ; Combine flags and clear bit 4.
13:CD80   8  16   LDA #$02
13:CD82   8  16   STA $000B,X       ; Variant 2.
13:CD85   8  16   REP #$20
13:CD87  16  16   LDA $05
13:CD89  16  16   STA $0005,X       ; Copy X.
13:CD8C  16  16   LDA $08
13:CD8E  16  16   STA $0008,X       ; Copy Y.
13:CD91  16  16   TDC
13:CD92  16  16   STA $003E,X       ; Store dispenser link.
13:CD95  16  16   PHX
13:CD96  16  16   SEP #$30
13:CD98   8   8   LDA $7FCD91
13:CD9C   8   8   ORA #$01
13:CD9E   8   8   STA $7FCD91       ; Set cargo bit 0.
13:CDA2   8   8   REP #$10
13:CDA4   8  16   PLX
13:CDA5   8  16   LDA #$01
13:CDA7   8  16   STA $0035,X       ; Set marker 1.
13:CDAA   8  16   REP #$20
13:CDAC  16  16   TXA
13:CDAD  16  16   STA $7FCD92       ; Publish slot address.
13:CDB1  16  16   SEP #$30
13:CDB3   8   8   RTS
```

### 13:CDCF

Shared cargo failure return.

```asm
; Source    M   X   Instruction       Interpretation
13:CDCF   8  16   RTS               ; Early gate may enter X8, allocator failure X16.
```

### 13:CDD0

Nozzle allocator call.

```asm
; Source    M   X   Instruction       Interpretation
13:CDD0   8   8   JSL $02D8DE       ; Returns M8 X16.
```

### 13:CDD4

Nozzle creation.

```asm
; Source    M   X   Instruction       Interpretation
13:CDD4   8  16   BNE $13:CE10      ; Failure reaches RTS with X16.
13:CDD6   8  16   REP #$10
13:CDD8   8  16   INC $0000,X
13:CDDB   8  16   LDA #$1B
13:CDDD   8  16   STA $000A,X       ; ID $1B.
13:CDE0   8  16   LDA $18
13:CDE2   8  16   STA $0018,X
13:CDE5   8  16   LDA $16
13:CDE7   8  16   STA $0016,X
13:CDEA   8  16   LDA $38
13:CDEC   8  16   INC A
13:CDED   8  16   INC A
13:CDEE   8  16   STA $0011,X       ; Flags plus two.
13:CDF1   8  16   STZ $000B,X       ; Variant 0.
13:CDF4   8  16   REP #$20
13:CDF6  16  16   LDA $05
13:CDF8  16  16   SEC
13:CDF9  16  16   SBC #$0008
13:CDFC  16  16   STA $0005,X       ; X minus eight.
13:CDFF  16  16   LDA $08
13:CE01  16  16   STA $0008,X
13:CE04  16  16   TDC
13:CE05  16  16   STA $003E,X       ; Store nozzle link.
13:CE08  16  16   SEP #$30
13:CE0A   8   8   LDA #$42
13:CE0C   8   8   JSL $01802B       ; Cue on success.
13:CE10   8   8   RTS
```

### 13:CE11

Flood allocator call.

```asm
; Source    M   X   Instruction       Interpretation
13:CE11   8   8   JSL $02D8DE       ; Returns M8 X16.
```

### 13:CE15

Flood creation.

```asm
; Source    M   X   Instruction       Interpretation
13:CE15   8  16   BNE $13:CE4D      ; Failure reaches RTS with X16.
13:CE17   8  16   REP #$10
13:CE19   8  16   INC $0000,X
13:CE1C   8  16   LDA #$1B
13:CE1E   8  16   STA $000A,X       ; ID $1B.
13:CE21   8  16   LDA $18
13:CE23   8  16   STA $0018,X
13:CE26   8  16   LDA $16
13:CE28   8  16   STA $0016,X
13:CE2B   8  16   LDA $38
13:CE2D   8  16   INC A
13:CE2E   8  16   INC A
13:CE2F   8  16   ORA #$30
13:CE31   8  16   STA $0011,X
13:CE34   8  16   LDA #$04
13:CE36   8  16   STA $000B,X       ; Variant 4.
13:CE39   8  16   REP #$20
13:CE3B  16  16   LDA #$16B5
13:CE3E  16  16   STA $0005,X       ; X 5813.
13:CE41  16  16   LDA #$0694
13:CE44  16  16   STA $0008,X       ; Y 1684.
13:CE47  16  16   TDC
13:CE48  16  16   STA $003E,X       ; Store owner.
13:CE4B  16  16   SEP #$30
13:CE4D   8   8   RTS
```

### 13:D13B

Core signals cargo removal.

```asm
; Source    M   X   Instruction       Interpretation
13:D13B   8   8   LDA $7FCD91
13:D13F   8   8   BEQ $13:D162      ; Zero skips check.
13:D141   8   8   REP #$20
13:D143  16   8   LDA $08
13:D145  16   8   AND #$00FF
13:D148  16   8   CMP #$0070
13:D14B  16   8   BMI $13:D162      ; Require core Y low at least 112.
13:D14D  16   8   REP #$30
13:D14F  16  16   LDA $7FCD92       ; Read published cargo slot.
13:D153  16  16   TAX
13:D154  16  16   LDA $0005,X
13:D157  16  16   AND #$00FF
13:D15A  16  16   CMP #$00C8
13:D15D  16  16   BMI $13:D162      ; Require cargo X low at least 200.
13:D15F  16  16   INC $0037,X       ; Increment word starting at +$37.
13:D162  16  16   SEP #$30          ; Restore bytes for all entries.
13:D164   8   8   RTS
```

### 13:C6DF

Release initial lock.

```asm
; Source    M   X   Instruction       Interpretation
13:C6DF   8   8   LDA #$00
13:C6E1   8   8   STA $7FCD91       ; Clear cargo flag.
13:C6E5   8   8   RTS
```

### 13:C70A

Reset flood gates.

```asm
; Source    M   X   Instruction       Interpretation
13:C70A   8   8   LDA #$00
13:C70C   8   8   STA $7FCD96       ; Clear nozzle destruction.
13:C710   8   8   STA $7FCD97       ; Clear flood completion.
13:C714   8   8   RTS
```

### 13:C97B

Nozzle tests owner.

```asm
; Source    M   X   Instruction       Interpretation
13:C97B   8   8   LDA $38
13:C97D   8   8   TSB $11
13:C97F   8   8   JSR $D165         ; Apply owner vertical delta.
13:C982   8   8   REP #$10
13:C984   8  16   LDX $3E           ; Read core link.
13:C986   8  16   LDA $0000,X
13:C989   8  16   BEQ $13:C9AA      ; Inactive retires.
13:C98B   8  16   LDA $0001,X
13:C98E   8  16   CMP #$04
13:C990   8  16   BEQ $13:C9AA      ; State 4 retires.
13:C992   8  16   SEP #$10          ; Narrow index.
```

### 13:C9AA

Nozzle owner gone.

```asm
; Source    M   X   Instruction       Interpretation
13:C9AA   8  16   SEP #$10          ; Narrow X.
13:C9AC   8   8   JSR $CEB7         ; Schedule release.
13:C9AF   8   8   RTS
```

### 13:C9B0

Nozzle destruction timer.

```asm
; Source    M   X   Instruction       Interpretation
13:C9B0   8   8   LDA #$20
13:C9B2   8   8   STA $39           ; Set 32.
13:C9B4   8   8   LDA #$0A
13:C9B6   8   8   STA $03           ; Select breaking.
13:C9B8   8   8   RTS
```

### 13:CC4F

Dispenser owner check.

```asm
; Source    M   X   Instruction       Interpretation
13:CC4F   8   8   REP #$10
13:CC51   8  16   LDX $3E           ; Read core link.
13:CC53   8  16   LDA $0000,X
13:CC56   8  16   BEQ $13:CC5F      ; Inactive retires.
13:CC58   8  16   LDA $0001,X
13:CC5B   8  16   CMP #$04
13:CC5D   8  16   BNE $13:CC65      ; Continue if state differs from 4.
13:CC5F   8  16   SEP #$10
13:CC61   8   8   JSR $CEB7         ; Schedule release.
13:CC64   8   8   RTS
```

### 13:CEB7

Attachment release.

```asm
; Source    M   X   Instruction       Interpretation
13:CEB7   8   8   LDA #$04
13:CEB9   8   8   STA $01           ; Set state 4.
13:CEBB   8   8   STZ $02           ; Reset substate.
13:CEBD   8   8   STZ $03
13:CEBF   8   8   LDA #$04
13:CEC1   8   8   STA $3B           ; Select release step.
13:CEC3   8   8   RTS
```

### 13:CFAD

Cargo admission result.

```asm
; Source    M   X   Instruction       Interpretation
13:CFAD   8   8   LDA $7FCD91
13:CFB1   8   8   BEQ $13:CFDC      ; Empty allows creation.
13:CFB3   8   8   BIT #$01
13:CFB5   8   8   BNE $13:CFE1      ; Bit 0 blocks creation.
13:CFB7   8   8   BIT #$01          ; Repeat same test.
13:CFB9   8   8   REP #$30
13:CFBB  16  16   BNE $13:CFC4      ; REP changes widths but preserves Z, so this edge is dead from $13CFAD.
13:CFBD  16  16   LDA $7FCD92       ; Read slot through $7FCD92.
13:CFC1  16  16   TAX
13:CFC2  16  16   BRA $13:CFC9      ; Compare distance.
```

### 13:CFC4

Alternate slot word and shared comparison.

```asm
; Source    M   X   Instruction       Interpretation
13:CFC4  16  16   LDA $7FCD94       ; Alternate word on the untaken branch.
13:CFC8  16  16   TAX
13:CFC9  16  16   LDA $0005,X       ; Read cargo X.
13:CFCC  16  16   SEP #$10
13:CFCE  16   8   SEC
13:CFCF  16   8   SBC $05           ; Subtract dispenser X.
13:CFD1  16   8   BPL $13:CFD7      ; Nonnegative is already absolute.
13:CFD3  16   8   EOR #$FFFF
13:CFD6  16   8   INC A
13:CFD7  16   8   CMP #$0024        ; Check distance 36.
13:CFDA  16   8   BMI $13:CFE1      ; Below threshold blocks creation.
13:CFDC  16   8   SEP #$20          ; Early zero entry M8 or ordinary fallthrough M16.
13:CFDE   8   8   LDA #$00          ; A zero permits a drop.
13:CFE0   8   8   RTS
```

### 13:CFE1

Reject.

```asm
; Source    M   X   Instruction       Interpretation
13:CFE1  16   8   SEP #$20          ; Early status branch arrives with M8.
13:CFE3   8   8   LDA #$01          ; A one suppresses a drop.
13:CFE5   8   8   RTS
```

### 13:CECA

Nozzle signal.

```asm
; Source    M   X   Instruction       Interpretation
13:CECA   8   8   LDA $7FCD90
13:CECE   8   8   BEQ $13:CEE4
13:CED0   8   8   CMP #$05
13:CED2   8   8   BEQ $13:CF48      ; Modes 5 and 6 bypass this path.
13:CED4   8   8   CMP #$06
13:CED6   8   8   BEQ $13:CF48
13:CED8   8   8   CMP #$03
13:CEDA   8   8   BNE $13:CEE4      ; Only mode 3 sets it.
13:CEDC   8   8   LDA #$01
13:CEDE   8   8   STA $7FCD96       ; Mark destruction.
13:CEE2   8   8   BRA $13:CF3A
```

### 13:CEE4

Check core trigger.

```asm
; Source    M   X   Instruction       Interpretation
13:CEE4   8   8   LDA $7FCD96
13:CEE8   8   8   BNE $13:CF31      ; Destruction signal selects request 4.
13:CEEA   8   8   REP #$20
13:CEEC  16   8   LDA $09DD
13:CEEF  16   8   CMP #$16D0
13:CEF2  16   8   BPL $13:CF07      ; At X $16D0 check player Y.
13:CEF4  16   8   REP #$10
13:CEF6  16  16   LDA $7FCD92       ; Otherwise load cargo slot without testing the presence byte here.
13:CEFA  16  16   TAX
13:CEFB  16  16   LDA $0005,X
13:CEFE  16  16   SEP #$10
13:CF00  16   8   CMP #$16C0
13:CF03  16   8   BPL $13:CF11      ; Cargo X at least $16C0 passes.
13:CF05  16   8   BRA $13:CF48      ; Otherwise reject.
```

### 13:CF07

Player trigger.

```asm
; Source    M   X   Instruction       Interpretation
13:CF07  16   8   LDA $09E0
13:CF0A  16   8   CMP #$0680
13:CF0D  16   8   BPL $13:CF11      ; Require Y at least $0680.
13:CF0F  16   8   BRA $13:CF48
```

### 13:CF11

Resolve current mode.

```asm
; Source    M   X   Instruction       Interpretation
13:CF11  16   8   SEP #$20          ; Narrow A.
13:CF13   8   8   LDA $7FCD90
13:CF17   8   8   CMP #$01
13:CF19   8   8   BEQ $13:CF3A      ; Mode 1 requests 6.
13:CF1B   8   8   CMP #$06
13:CF1D   8   8   BEQ $13:CF48      ; Mode 6 returns zero.
13:CF1F   8   8   LDA $7FCD97
13:CF23   8   8   BNE $13:CF31      ; Completed flood skips second mode test.
13:CF25   8   8   LDA $7FCD90
13:CF29   8   8   CMP #$02
13:CF2B   8   8   BEQ $13:CF42      ; Mode 2 requests 5.
13:CF2D   8   8   CMP #$05
13:CF2F   8   8   BEQ $13:CF48      ; Mode 5 returns zero.
13:CF31   8   8   LDA #$04
13:CF33   8   8   STA $7FCD90       ; Set mode 4.
13:CF37   8   8   LDA #$01          ; Return one.
13:CF39   8   8   RTS
```

### 13:CF3A

Request mode 6.

```asm
; Source    M   X   Instruction       Interpretation
13:CF3A   8   8   LDA #$06
13:CF3C   8   8   STA $7FCD90       ; Set shared mode.
13:CF40   8   8   BRA $13:CF48
```

### 13:CF42

Request mode 5 or return zero.

```asm
; Source    M   X   Instruction       Interpretation
13:CF42   8   8   LDA #$05
13:CF44   8   8   STA $7FCD90       ; Set shared mode.
13:CF48   8   8   SEP #$20          ; Both M16 and M8 paths converge at SEP.
13:CF4A   8   8   LDA #$00          ; Zero rejects.
13:CF4C   8   8   RTS
```

## Sources

- `docs/bosses/X3.md`
- `docs/bosses/encounters/X3-PressDisposer.md`
- `XSharp.Bosses.X3/PressDisposerShot.cs`
- `XSharp.Bosses.X3/PressDisposer.cs`
- `XSharp.Bosses.X3/Controllers/PressDisposerControl.cs`

## Open questions

- Static analysis cannot establish exact runtime scheduling, pool occupancy or stale links. Compare full-pool flood failure, landing, a script marker held across updates and cargo during flooding with a trace.
- XSharp PressDisposer.cs calls FinishFlood when allocation fails. The reviewed ROM path writes step $0A even on failure and polls $7FCD97 at $13C967. No recovery path has been verified. PressDisposerShot.cs consumes script events and kills flooded cargo directly, while $08D19E tests the live status byte and $08D409 increments Y when flooded.
- PressDisposerShot.cs samples the generator once when choosing cargo. The unarmed ROM branch at $08D3C9 advances it again. Verify downstream random state and compare the $13CEE4 cargo check with no live cargo reference before treating either behavior as equivalent.
