# X2 — Magna Quartz mobile actor, two-stage shutdown and projectile handoff

X2 USA, SHA-1 637079014421563283CDED6AEAA0604597B2E33C. Type 3 ID $4C has no direct placement. Magna Quartz ($53) requests it when combat begins and again on combat visit 1280 if reached. Its movement starts from the same fixed integer coordinates on each creation. After a timed arc it issues projectile $24 and alternates between waiting and moving toward random camera-relative points. The heading passed to the projectile depends on the player relative to the selected point. The two increments of $1F53 by the parent stop combat and release the child into a fall. No stored owner pointer was needed on either creation path.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor D | +$00 | 1 | Active byte checked by the loop. The allocator tests a word including the mode. | `80:D1C9`, `00:DB5E` |
| Actor D | +$01 | 1 | Lifecycle offsets zero, two and four. | `29:8FC3`, `00:DA24`, `29:9004` |
| Actor D | +$02 | 1 | Action offset, reinterpreted after shutdown. | `29:8FF8`, `29:904C`, `29:9006`, `29:9161`, `29:9191` |
| Actor D | +$03 | 1 | Nested opening or movement offset. | `29:9018`, `29:9023`, `29:904E`, `29:906B`, `29:9078`, `29:90C3`, `29:915A` |
| Actor D | +$04 | 3 | Fraction followed by integer X. | `29:902A`, `00:D9B2`, `00:D9C3` |
| Actor D | +$07 | 3 | Fraction followed by integer Y, increasing downward. | `29:902F`, `00:D9C8`, `00:D9DF` |
| Actor D | +$0A | 1 | ID $4C for this pool. Neither creation site writes a subtype. | `80:D221`, `00:DA2A` |
| Actor D | +$0E | 1 | Visibility status. | `80:D21F`, `00:D87B`, `00:D882` |
| Actor D | +$11 | 1 | Attribute byte. Bit six is selected by a direction pair. | `29:8FD2`, `29:8FF6`, `29:925B`, `29:9263` |
| Actor D | +$12 | 1 | Presentation list offset two. | `29:8FE2`, `00:D886` |
| Actor D | +$1A | 2 | Horizontal velocity in units of 1/256 pixel per motion update. | `00:D9B4`, `29:917E`, `29:92C1`, `29:92F6` |
| Actor D | +$1C | 2 | Positive upward velocity in the same units. | `00:D9CA`, `29:9180`, `29:92CA`, `29:92FB` |
| Actor D | +$1E | 1 | Gravity magnitude used by the fall path. | `29:9186`, `00:D991` |
| Actor D | +$20 | 2 | Data-bank descriptor address $D664, with two five-byte groups. | `29:8FE8`, `29:8FEB` |
| Actor D | +$26 | 1 | Contact damage input. | `29:8FDE` |
| Actor D | +$27 | 1 | Initial HP byte. This controller has no local HP-zero branch. | `29:8FDA` |
| Actor D | +$28 | 1 | Receiver row zero overrides the initializer. | `29:8FE4` |
| Actor D | +$2B | 1 | Terrain flags. Floor mask $04 gates release. | `29:919C`, `08:D199` |
| Actor D | +$33 | 1 | Direction. Initially written as a word and subsequently read as a byte. | `29:8FF0`, `29:905A`, `29:91C7`, `29:9295` |
| Actor D | +$34 | 2 | Future integer X. | `29:90F2`, `29:926C`, `29:92D7` |
| Actor D | +$36 | 2 | Future integer Y. | `29:9117`, `29:9275`, `29:92E2` |
| Actor D | +$38 | 1 | Preserved attribute bits one through three. | `29:8FD6`, `29:8FF4` |
| Actor D | +$39 | 2 | Opening uses index and delay bytes. Travel decrements a word. Wait decrements the low byte. | `29:9043`, `29:903F`, `29:90B4`, `29:90CA`, `29:914D` |
| Parent D | +$37 | 2 | Countdown to the second opportunity. | `2A:CDDE`, `2A:CE18`, `2A:CE31` |
| Shared | $1F53 | 1 | Parent signals. Active exits on nonzero, shutdown requires exactly two. | `2A:CDD0`, `2A:CF46`, `2A:CFCC`, `29:8FFD`, `29:9188` |
| Shared | $09CC | 1 | Counter parity for small requests and shutdown submission. | `29:9084`, `29:9166` |
| Small X | +$1A | 1 | Sequence chosen by direction when allocation succeeds. | `29:90AD`, `02:E8DB` |
| Projectile X | +$38 | 1 | Inherited direction, read after the delay. | `29:920A`, `29:CA34` |
| Projectile D | +$39 | 1 | Four qualifying terrain contacts. | `29:C9B4`, `29:CA00`, `29:CA18` |
| Data bank $06 | $D66E | 27 | Twenty-six delays totaling 75 followed by $FF. | `29:9045` |
| Data bank $06 | $D689 | 32 | Sixteen selector and flag pairs. | `29:9252`, `29:9260`, `29:90AA` |
| Data bank $06 | $D6A9 | 32 | Sixteen signed X and Y pairs. | `29:91CC`, `29:91DF` |
| Cx4 | $7F80 | 3 | First command argument, also read after command $15. | `29:912B`, `29:926E`, `29:92A3`, `29:92DC` |
| Cx4 | $7F83 | 3 | Second argument. | `29:9133`, `29:9277`, `29:92A9`, `29:92E4` |
| Cx4 | $7F86 | 3 | Command-dependent output or magnitude input. | `29:928C`, `29:92BE`, `29:92D4` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:FC26` | `D6 FD` | `80` | `80:FDD6` | `80:D225` | Type 3 $4C mobile actor. Indexed word at byte offset $98. |
| `80:FC34` | `F9 FD` | `80` | `80:FDF9` | `80:D225` | Type 3 $53 parent. Indexed word at byte offset $A6. |
| `2A:CD8A` | `90 CD` | `2A` | `2A:CD90` | `2A:CD86` | Parent setup. Indexed word at byte offset $00. |
| `2A:CD8C` | `16 CE` | `2A` | `2A:CE16` | `2A:CD86` | Parent combat. Indexed word at byte offset $02. |
| `2A:CD8E` | `21 CF` | `2A` | `2A:CF21` | `2A:CD86` | Parent defeat. Indexed word at byte offset $04. |
| `2A:CED5` | `DB CE` | `2A` | `2A:CEDB` | `2A:CE3F` | Opening request. Indexed word at byte offset $00. |
| `2A:CED7` | `F6 CE` | `2A` | `2A:CEF6` | `2A:CE3F` | Normal. Indexed word at byte offset $02. |
| `2A:CED9` | `FB CE` | `2A` | `2A:CEFB` | `2A:CE3F` | Reaction. Indexed word at byte offset $04. |
| `29:8FC8` | `CE 8F` | `29` | `29:8FCE` | `29:8FC5` | Set up and run. Indexed word at byte offset $00. |
| `29:8FCA` | `F4 8F` | `29` | `29:8FF4` | `29:8FC5` | Active. Indexed word at byte offset $02. |
| `29:8FCC` | `61 91` | `29` | `29:9161` | `29:8FC5` | Shutdown. Indexed word at byte offset $04. |
| `29:9014` | `18 90` | `29` | `29:9018` | `29:8FFA` | Opening arc. Indexed word at byte offset $00. |
| `29:9016` | `6B 90` | `29` | `29:906B` | `29:8FFA` | Move and wait. Indexed word at byte offset $02. |
| `29:901D` | `21 90` | `29` | `29:9021` | `29:901A` | Fresh opening. Indexed word at byte offset $00. |
| `29:901F` | `3F 90` | `29` | `29:903F` | `29:901A` | Continue opening. Indexed word at byte offset $02. |
| `29:9070` | `76 90` | `29` | `29:9076` | `29:906D` | First movement. Indexed word at byte offset $00. |
| `29:9072` | `80 90` | `29` | `29:9080` | `29:906D` | Travel. Indexed word at byte offset $02. |
| `29:9074` | `CA 90` | `29` | `29:90CA` | `29:906D` | Wait. Indexed word at byte offset $04. |
| `29:9172` | `78 91` | `29` | `29:9178` | `29:9163` | Stop. Indexed word at byte offset $00. |
| `29:9174` | `88 91` | `29` | `29:9188` | `29:9163` | Poll. Indexed word at byte offset $02. |
| `29:9176` | `94 91` | `29` | `29:9194` | `29:9163` | Fall. Indexed word at byte offset $04. |
| `00:D891` | `C5 D8` | `00` | `00:D8C5` | `00:D88C` | Presentation list two. Indexed word at byte offset $02. |
| `80:F6C7` | `F9 F7` | `80` | `80:F7F9` | `80:D01C` | Small ID $3A. Indexed word at byte offset $74. |
| `02:E8AE` | `B2 E8` | `02` | `02:E8B2` | `02:E8AB` | Subtype zero. Indexed word at byte offset $00. |
| `02:E8B0` | `FC E8` | `02` | `02:E8FC` | `02:E8AB` | Subtype two requested by the projectile. Indexed word at byte offset $02. |
| `02:E8B7` | `BB E8` | `02` | `02:E8BB` | `02:E8B4` | Initialize. Indexed word at byte offset $00. |
| `02:E8B9` | `E5 E8` | `02` | `02:E8E5` | `02:E8B4` | Continue. Indexed word at byte offset $02. |
| `80:FA7F` | `4C FB` | `80` | `80:FB4C` | `80:D1BE` | Projectile ID $24. Indexed word at byte offset $48. |
| `29:C960` | `62 C9` | `29` | `29:C962` | `29:C95D` | Subtype zero. Indexed word at byte offset $00. |
| `29:C967` | `6D C9` | `29` | `29:C96D` | `29:C964` | Initialize. Indexed word at byte offset $00. |
| `29:C969` | `A8 C9` | `29` | `29:C9A8` | `29:C964` | Delay. Indexed word at byte offset $02. |
| `29:C96B` | `CD C9` | `29` | `29:C9CD` | `29:C964` | Moving. Indexed word at byte offset $04. |
| `80:D1CE` | `11 D2` | `80` | `80:D211` | `80:D1CD` | Snapshot and dispatch this slot. |
| `80:FDD7` | `C3 8F 29` | encoded | `29:8FC3` | `80:FDD6` | Call the $4C controller with D still pointing at this actor. |
| `80:FDFA` | `84 CD 2A` | encoded | `2A:CD84` | `80:FDF9` | Enter the Magna Quartz controller. |
| `2A:CE22` | `E5 DA 00` | encoded | `00:DAE5` | `2A:CE21` | Ask for the first empty type 3 slot. |
| `2A:CEDC` | `E5 DA 00` | encoded | `00:DAE5` | `2A:CEDB` | Search the same type 3 pool. Return A8 and X16. |
| `2A:CFD6` | `5C DB 00` | encoded | `00:DB5C` | `2A:CFD5` | Clear the parent record. |
| `29:8FCF` | `22 DA 00` | encoded | `00:DA22` | `29:8FCE` | Initialize type 3 mode, attributes and motion. |
| `29:9009` | `52 D7 08` | encoded | `08:D752` | `29:9008` | Check player contact even on the transition visit. |
| `29:900D` | `9A D7 08` | encoded | `08:D79A` | `29:900C` | Process incoming weapons before submission. |
| `29:9011` | `59 D8 00` | encoded | `00:D859` | `29:9010` | Tail-call the camera and presentation gate. |
| `29:9034` | `4A 92` | `29` | `29:924A` | `29:9033` | Apply the initial direction selector. |
| `29:9037` | `98 92` | `29` | `29:9298` | `29:9036` | Set opening velocity. |
| `29:905D` | `AF D9 00` | encoded | `00:D9AF` | `29:905C` | Integrate the previous velocity first. |
| `29:9061` | `4A 92` | `29` | `29:924A` | `29:9060` | Apply the current selector. |
| `29:9064` | `98 92` | `29` | `29:9298` | `29:9063` | Rebuild velocity for the next visit. |
| `29:9067` | `73 C6 08` | encoded | `08:C673` | `29:9066` | Step the animation clock. |
| `29:9081` | `AF D9 00` | encoded | `00:D9AF` | `29:9080` | Apply velocity before requests. |
| `29:90A0` | `0F 92` | `29` | `29:920F` | `29:909F` | Attempt small ID $3A with wide indexes. |
| `29:90BB` | `AB 91` | `29` | `29:91AB` | `29:90BA` | Try one ID $24 regardless of the parity branch. |
| `29:90C6` | `73 C6 08` | encoded | `08:C673` | `29:90C5` | Continue the clock. |
| `29:90CF` | `5C 91` | `29` | `29:915C` | `29:90CE` | Other visits go straight to the clock. |
| `29:90D2` | `42 CB 08` | encoded | `08:CB42` | `29:90D1` | Advance RNG for X. |
| `29:90F7` | `42 CB 08` | encoded | `08:CB42` | `29:90F6` | Advance RNG independently for Y. |
| `29:911C` | `66 92` | `29` | `29:9266` | `29:911B` | Compute a player-relative heading from the new point. |
| `29:911F` | `4A 92` | `29` | `29:924A` | `29:911E` | Update the selector before moving. |
| `29:9122` | `CF 92` | `29` | `29:92CF` | `29:9121` | Derive travel velocity from the current position to the new point. |
| `29:9143` | `83 26 7E` | encoded | `7E:2683` | `29:9142` | Submit command $15. |
| `29:915D` | `73 C6 08` | encoded | `08:C673` | `29:915C` | Clock also reached directly during waits. |
| `29:916E` | `59 D8 00` | encoded | `00:D859` | `29:916D` | Odd counter still submits after the action, even after slot clearing. |
| `29:9195` | `8D D9 00` | encoded | `00:D98D` | `29:9194` | Apply downward acceleration and integrate. |
| `29:9199` | `5E CD 08` | encoded | `08:CD5E` | `29:9198` | Resolve terrain using the descriptor. |
| `29:91A3` | `F0 E0 08` | encoded | `08:E0F0` | `29:91A2` | Request a termination effect. |
| `29:91A7` | `5C DB 00` | encoded | `00:DB5C` | `29:91A6` | Free this record directly without marker handling. |
| `29:91AF` | `1C DB 00` | encoded | `00:DB1C` | `29:91AE` | Scan eight $40-byte records from $1318. |
| `29:9213` | `97 DA 00` | encoded | `00:DA97` | `29:9212` | Scan small slots with wide X. |
| `29:9256` | `90 C6 08` | encoded | `08:C690` | `29:9255` | Install the sequence. |
| `29:9287` | `83 26 7E` | encoded | `7E:2683` | `29:9286` | Request command $1F. |
| `29:92B9` | `83 26 7E` | encoded | `7E:2683` | `29:92B8` | Request command $10. |
| `29:92EE` | `83 26 7E` | encoded | `7E:2683` | `29:92ED` | Request command $0D. |
| `00:8017` | `41 CE 00` | encoded | `00:CE41` | `00:8016` | Copy the command block with eight-bit A. |
| `80:F7FA` | `A9 E8 02` | encoded | `02:E8A9` | `80:F7F9` | Call the effect controller. |
| `02:E8F5` | `59 D8 00` | encoded | `00:D859` | `02:E8F4` | Use the camera gate. |
| `02:E8F9` | `5C DB 00` | encoded | `00:DB5C` | `02:E8F8` | Clear the small slot. |
| `80:D167` | `AA D1` | `80` | `80:D1AA` | `80:D166` | Visit a live projectile. |
| `80:FB4D` | `5B C9 29` | encoded | `29:C95B` | `80:FB4C` | Call the projectile controller. |
| `29:C9B7` | `32 CA` | `29` | `29:CA32` | `29:C9B6` | Read the direction inherited from $4C. |
| `29:C9C2` | `1E 85 00` | encoded | `00:851E` | `29:C9C1` | Dispatch a cue request. |
| `29:C9CA` | `59 D8 00` | encoded | `00:D859` | `29:C9C9` | Submit through the standard gate. |
| `29:C9E2` | `0F 92` | `29` | `29:920F` | `29:C9E1` | Reuse the parent helper without an unconditional indexed write afterward. |
| `29:C9E7` | `AF D9 00` | encoded | `00:D9AF` | `29:C9E6` | Move before testing terrain. |
| `29:CA1D` | `52 D7 08` | encoded | `08:D752` | `29:CA1C` | Otherwise process contact. |
| `29:CA2B` | `59 D8 00` | encoded | `00:D859` | `29:CA2A` | Normal camera gate. |
| `29:CA2F` | `67 DB 00` | encoded | `00:DB67` | `29:CA2E` | Clear the slot including the extra +$2C word. |
| `29:CA53` | `83 26 7E` | encoded | `7E:2683` | `29:CA52` | Submit Cx4 command $10. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D1C1

Ordinary 15-slot actor pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D1C1   8   8   REP #$20
80:D1C3  16   8   LDA #$0D18
80:D1C6  16   8   TCD               ; Use this 64-byte record as direct page.
80:D1C7  16   8   SEP #$30          ; Dispatch in byte widths.
80:D1C9   8   8   LDA $00
80:D1CB   8   8   BEQ $80:D1D0      ; Skip inactive headers.
80:D1CD   8   8   JSR $D211         ; Snapshot and dispatch this slot.
80:D1D0   8   8   LDA $1F27
80:D1D3   8   8   BNE $80:D1FE      ; A nonzero restriction flag can divert the loop.
80:D1D5   8   8   REP #$21
80:D1D7  16   8   TDC
80:D1D8  16   8   ADC #$0040        ; Advance one record.
80:D1DB  16   8   CMP #$10D8        ; Exclusive end $10D8.
80:D1DE  16   8   BCC $80:D1C6
80:D1E0  16   8   SEP #$30
80:D1E2   8   8   RTS
```

### 80:D211

Directory index by ID only.

```asm
; Source    M   X   Instruction       Interpretation
80:D211   8   8   REP #$20
80:D213  16   8   LDA $05
80:D215  16   8   STA $22           ; Preserve integer X before movement.
80:D217  16   8   LDA $08
80:D219  16   8   STA $24           ; Preserve integer Y.
80:D21B  16   8   SEP #$20
80:D21D   8   8   LDA #$80
80:D21F   8   8   TRB $0E           ; Clear presentation bit seven.
80:D221   8   8   LDA $0A
80:D223   8   8   ASL A
80:D224   8   8   TAX
80:D225   8   8   JMP ($FB8E,X)     ; $FB8E plus twice the ID in program bank $80.
```

### 80:FDD6

Type 3 $4C bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FDD6   8   8   JSL $298FC3       ; Call the $4C controller with D still pointing at this actor.
80:FDDA   8   8   RTS               ; Resume the ordinary slot pass.
```

### 80:FDF9

Type 3 $53 bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FDF9   8   8   JSL $2ACD84       ; Enter the Magna Quartz controller.
80:FDFD   8   8   RTS
```

### 2A:CD84

Parent major dispatch.

```asm
; Source    M   X   Instruction       Interpretation
2A:CD84   8   8   LDX $01
2A:CD86   8   8   JSR ($CD8A,X)     ; The parent uses an indexed call with an even byte offset.
2A:CD89   8   8   RTL
```

### 2A:CDD0

Parent setup excerpt.

```asm
; Source    M   X   Instruction       Interpretation
2A:CDD0   8   8   STZ $1F53         ; Reset the shared signal before combat.
2A:CDD3   8   8   LDA #$00
2A:CDD5   8   8   JSL $08C690
2A:CDD9   8   8   REP #$20
2A:CDDB  16   8   LDA #$0500
2A:CDDE  16   8   STA $37           ; Set the second request timer to $0500.
2A:CDE0  16   8   SEP #$20
```

### 2A:CE03

Parent camera gate.

```asm
; Source    M   X   Instruction       Interpretation
2A:CE03   8   8   REP #$20
2A:CE05  16   8   LDA $1E5D
2A:CE08  16   8   CMP #$0B00        ; Require exact camera X $0B00.
2A:CE0B  16   8   SEP #$20
2A:CE0D   8   8   BNE $2A:CE15      ; Wait on inequality.
2A:CE0F   8   8   LDA #$02
2A:CE11   8   8   STA $01           ; Set combat mode.
2A:CE13   8   8   STZ $02           ; Action zero starts the first request.
2A:CE15   8   8   RTS
```

### 2A:CE16

Parent delayed request.

```asm
; Source    M   X   Instruction       Interpretation
2A:CE16   8   8   REP #$20
2A:CE18  16   8   LDA $37
2A:CE1A  16   8   CMP #$0001        ; Test the word before decrement.
2A:CE1D  16   8   BNE $2A:CE31      ; Other values skip the allocation.
2A:CE1F  16   8   SEP #$20
2A:CE21   8   8   JSL $00DAE5       ; Ask for the first empty type 3 slot.
```

### 2A:CE25

Parent delayed result.

```asm
; Source    M   X   Instruction       Interpretation
2A:CE25   8  16   BNE $2A:CE31      ; Failure jumps to DEC with byte A. The qualifying timer has zero high byte.
2A:CE27   8  16   INC $0000,X       ; Activate the selected record.
2A:CE2A   8  16   LDA #$4C
2A:CE2C   8  16   STA $000A,X       ; Store only ID $4C beside its active header.
2A:CE2F   8  16   REP #$20          ; Success restores word A.
```

### 2A:CE31

Parent countdown and action table.

```asm
; Source    M   X   Instruction       Interpretation
2A:CE31  16   8   DEC $37           ; Usual path shown. After an attempt X is wide and on failure the decrement affects just the low byte of $0001.
2A:CE33  16   8   BPL $2A:CE37      ; Cancel decrements into negative values.
2A:CE35  16   8   INC $37
2A:CE37  16   8   SEP #$30          ; Normalize both widths.
2A:CE39   8   8   LDA $33
2A:CE3B   8   8   TSB $11
2A:CE3D   8   8   LDX $02
2A:CE3F   8   8   JSR ($CED5,X)     ; Offset zero calls the opening request.
```

### 2A:CEDB

Opening request.

```asm
; Source    M   X   Instruction       Interpretation
2A:CEDB   8   8   JSL $00DAE5       ; Search the same type 3 pool. Return A8 and X16.
```

### 2A:CEDF

Opening result.

```asm
; Source    M   X   Instruction       Interpretation
2A:CEDF   8  16   BNE $2A:CEE9      ; Skip both stores if full.
2A:CEE1   8  16   INC $0000,X       ; Mark the returned record active.
2A:CEE4   8  16   LDA #$4C
2A:CEE6   8  16   STA $000A,X       ; No position, subtype or parent pointer is copied.
2A:CEE9   8  16   SEP #$30          ; Normalize even on failure.
2A:CEEB   8   8   LDA #$02
2A:CEED   8   8   STA $02           ; Advance regardless of success.
2A:CEEF   8   8   STZ $03
2A:CEF1   8   8   JSL $08C673
2A:CEF5   8   8   RTS
```

### 2A:CF38

First signal during parent defeat.

```asm
; Source    M   X   Instruction       Interpretation
2A:CF38   8   8   LDA #$02
2A:CF3A   8   8   STA $02
2A:CF3C   8   8   LDA #$00
2A:CF3E   8   8   JSL $08C690
2A:CF42   8   8   LDA $33
2A:CF44   8   8   TSB $11
2A:CF46   8   8   INC $1F53         ; Increment shared state to one.
2A:CF49   8   8   LDA #$78
2A:CF4B   8   8   STA $34           ; Start at 120 visits.
2A:CF4D   8   8   DEC $34           ; Includes this visit.
2A:CF4F   8   8   BNE $2A:CF55
2A:CF51   8   8   LDA #$04
2A:CF53   8   8   STA $02           ; Arm the final action after expiry.
```

### 2A:CFCC

Second signal before parent retirement.

```asm
; Source    M   X   Instruction       Interpretation
2A:CFCC   8   8   INC $1F53         ; Increment the same byte to two.
2A:CFCF   8   8   LDA #$01
2A:CFD1   8   8   JSL $08DFF5
2A:CFD5   8   8   JSL $00DB5C       ; Clear the parent record.
2A:CFD9   8   8   RTS
```

### 00:DAE5

Type 3 allocator.

```asm
; Source    M   X   Instruction       Interpretation
00:DAE5   8   8   REP #$30
00:DAE7  16  16   LDX #$0D18        ; First base $0D18.
00:DAEA  16  16   LDA $0000,X
00:DAED  16  16   BEQ $00:DAFF      ; Test the entire two-byte header for zero.
00:DAEF  16  16   TXA
00:DAF0  16  16   CLC
00:DAF1  16  16   ADC #$0040        ; Step $40.
00:DAF4  16  16   TAX
00:DAF5  16  16   CPX #$10D8
00:DAF8  16  16   BCC $00:DAEA      ; Stop before $10D8.
00:DAFA  16  16   SEP #$20
00:DAFC   8  16   LDA #$01          ; Failure clears Z, leaving X16.
00:DAFE   8  16   RTL
```

### 00:DAFF

Successful common allocator exit.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Successful allocator branches arrive with A16 and X16. Set Z, switch to byte A and leave wide X.
00:DB01   8  16   RTL
```

### 29:8FC3

Three lifecycle entries.

```asm
; Source    M   X   Instruction       Interpretation
29:8FC3   8   8   LDX $01           ; Read +$01 as a byte offset.
29:8FC5   8   8   JMP ($8FC8,X)     ; No scaling or guard.
```

### 29:8FCE

Setup falls through to active dispatch.

```asm
; Source    M   X   Instruction       Interpretation
29:8FCE   8   8   JSL $00DA22       ; Initialize type 3 mode, attributes and motion.
29:8FD2   8   8   LDA $11
29:8FD4   8   8   AND #$0E
29:8FD6   8   8   STA $38           ; Save attribute bits masked by $0E.
29:8FD8   8   8   LDA #$7F
29:8FDA   8   8   STA $27           ; Set HP byte $7F.
29:8FDC   8   8   LDA #$02
29:8FDE   8   8   STA $26           ; Contact value two.
29:8FE0   8   8   LDA #$02
29:8FE2   8   8   STA $12           ; Select list offset two.
29:8FE4   8   8   STZ $28           ; Reset the receiver row to zero.
29:8FE6   8   8   REP #$20
29:8FE8  16   8   LDA #$D664
29:8FEB  16   8   STA $20           ; Install descriptor $06:D664.
29:8FED  16   8   LDA #$0004
29:8FF0  16   8   STA $33           ; Set direction four. The high byte also touches +$34.
29:8FF2  16   8   SEP #$20
```

### 29:8FF4

Ordinary update after setup.

```asm
; Source    M   X   Instruction       Interpretation
29:8FF4   8   8   LDA $38
29:8FF6   8   8   TSB $11           ; Merge saved attributes.
29:8FF8   8   8   LDX $02
29:8FFA   8   8   JSR ($9014,X)     ; Run one local action.
29:8FFD   8   8   LDA $1F53         ; Check the parent signal after the action.
29:9000   8   8   BEQ $29:9008      ; Zero keeps the current lifecycle.
29:9002   8   8   LDA #$04
29:9004   8   8   STA $01           ; Otherwise schedule shutdown.
29:9006   8   8   STZ $02           ; Start its inner table at zero.
29:9008   8   8   JSL $08D752       ; Check player contact even on the transition visit.
29:900C   8   8   JSL $08D79A       ; Process incoming weapons before submission.
29:9010   8   8   JML $00D859       ; Tail-call the camera and presentation gate.
```

### 29:9018

Opening step dispatch.

```asm
; Source    M   X   Instruction       Interpretation
29:9018   8   8   LDX $03
29:901A   8   8   JMP ($901D,X)     ; Fresh setup or clock.
```

### 29:9021

Set the fixed origin and consume the delay program.

```asm
; Source    M   X   Instruction       Interpretation
29:9021   8   8   LDA #$02
29:9023   8   8   STA $03           ; Arm the recurring step.
29:9025   8   8   REP #$20
29:9027  16   8   LDA #$0BB0
29:902A  16   8   STA $05           ; Integer X 2992, fractional byte retained.
29:902C  16   8   LDA #$038C
29:902F  16   8   STA $08           ; Integer Y 908, fractional byte retained.
29:9031  16   8   SEP #$20
29:9033   8   8   JSR $924A         ; Apply the initial direction selector.
29:9036   8   8   JSR $9298         ; Set opening velocity.
29:9039   8   8   STZ $39
29:903B   8   8   STZ $3A
29:903D   8   8   INC $3A           ; First countdown is one.
29:903F   8   8   DEC $3A           ; Decrement before reading.
29:9041   8   8   BNE $29:905C      ; Nonzero skips the table change.
29:9043   8   8   LDX $39
29:9045   8   8   LDA $D66E,X       ; One unsigned duration per index until the negative terminator.
29:9048   8   8   BPL $29:9051
29:904A   8   8   LDA #$02
29:904C   8   8   STA $02           ; The terminator selects action two.
29:904E   8   8   STZ $03           ; Reset its inner step and return without moving.
29:9050   8   8   RTS
```

### 29:9051

Advance the arc.

```asm
; Source    M   X   Instruction       Interpretation
29:9051   8   8   STA $3A           ; Set a fresh delay.
29:9053   8   8   INC $39           ; Advance one table byte.
29:9055   8   8   LDA $33
29:9057   8   8   DEC A
29:9058   8   8   AND #$1F          ; Decrement direction modulo 32.
29:905A   8   8   STA $33
29:905C   8   8   JSL $00D9AF       ; Integrate the previous velocity first.
29:9060   8   8   JSR $924A         ; Apply the current selector.
29:9063   8   8   JSR $9298         ; Rebuild velocity for the next visit.
29:9066   8   8   JSL $08C673       ; Step the animation clock.
29:906A   8   8   RTS
```

### 29:906B

Repeating action dispatch.

```asm
; Source    M   X   Instruction       Interpretation
29:906B   8   8   LDX $03
29:906D   8   8   JMP ($9070,X)     ; Start, motion or wait by even offset.
```

### 29:9076

First movement and parity check.

```asm
; Source    M   X   Instruction       Interpretation
29:9076   8   8   LDA #$04
29:9078   8   8   STA $03           ; Store step four but continue into movement now.
29:907A   8   8   STZ $39
29:907C   8   8   STZ $3A
29:907E   8   8   INC $39           ; Set the word timer to one.
29:9080   8   8   JSL $00D9AF       ; Apply velocity before requests.
29:9084   8   8   LDA $09CC
29:9087   8   8   AND #$01
29:9089   8   8   BEQ $29:90B2      ; Skip small-object work on even $09CC.
```

### 29:908B

Odd-counter request and unconditional selector write.

```asm
; Source    M   X   Instruction       Interpretation
29:908B   8   8   REP #$10
29:908D   8  16   STZ $0000         ; Subtype zero.
29:9090   8  16   REP #$20
29:9092  16  16   STZ $0002         ; Zero both position deltas.
29:9095  16  16   STZ $0004
29:9098  16  16   SEP #$20
29:909A   8  16   LDA $11
29:909C   8  16   STA $0006         ; Copy attributes to scratch.
29:909F   8  16   JSR $920F         ; Attempt small ID $3A with wide indexes.
29:90A2   8  16   LDA #$00
29:90A4   8  16   XBA               ; Clear the hidden high A before TAY.
29:90A5   8  16   LDA $33
29:90A7   8  16   AND #$FE
29:90A9   8  16   TAY
29:90AA   8  16   LDA $D689,Y       ; Lookup the first byte of the even direction pair.
29:90AD   8  16   STA $001A,X       ; No success check here. Full pool leaves X=$1D18, making the effective address $1D32.
29:90B0   8  16   SEP #$10          ; Return to byte indexes.
```

### 29:90B2

Expiry creates a projectile opportunity.

```asm
; Source    M   X   Instruction       Interpretation
29:90B2   8   8   REP #$20
29:90B4  16   8   DEC $39           ; Word decrement, unlike the stationary wait.
29:90B6  16   8   SEP #$20
29:90B8   8   8   BNE $29:90C5      ; Continue while nonzero.
29:90BA   8   8   JSR $91AB         ; Try one ID $24 regardless of the parity branch.
29:90BD   8   8   LDA #$30
29:90BF   8   8   STA $39           ; Write a 48-visit wait into the low byte. The high byte is already zero.
29:90C1   8   8   LDA #$04
29:90C3   8   8   STA $03           ; Step four even if the request failed.
29:90C5   8   8   JSL $08C673       ; Continue the clock.
29:90C9   8   8   RTS
```

### 29:90CA

Wait without motion.

```asm
; Source    M   X   Instruction       Interpretation
29:90CA   8   8   DEC $39           ; Byte decrement.
29:90CC   8   8   BEQ $29:90D1      ; Recompute the target only on zero.
29:90CE   8   8   JMP $915C         ; Other visits go straight to the clock.
```

### 29:90D1

Sample two camera-relative coordinates.

```asm
; Source    M   X   Instruction       Interpretation
29:90D1   8   8   JSL $08CB42       ; Advance RNG for X.
29:90D5   8   8   STA $4202
29:90D8   8   8   LDA #$A0
29:90DA   8   8   STA $4203         ; Multiply the returned byte by 160.
29:90DD   8   8   REP #$20
29:90DF  16   8   LDA $1E5D
29:90E2  16   8   CLC
29:90E3  16   8   ADC #$0010        ; Add 16 to camera X.
29:90E6  16   8   STA $0000
29:90E9  16   8   LDA $4217         ; Take the upper product byte.
29:90EC  16   8   AND #$00FF
29:90EF  16   8   ADC $0000         ; Carry from the camera addition survives LDA and AND.
29:90F2  16   8   STA $34           ; Save target X.
29:90F4  16   8   SEP #$20
29:90F6   8   8   JSL $08CB42       ; Advance RNG independently for Y.
29:90FA   8   8   STA $4202
29:90FD   8   8   LDA #$60
29:90FF   8   8   STA $4203         ; Multiply by 96.
29:9102   8   8   REP #$20
29:9104  16   8   LDA $1E60
29:9107  16   8   CLC
29:9108  16   8   ADC #$0010        ; Add 16 to camera Y.
29:910B  16   8   STA $0000
29:910E  16   8   LDA $4217
29:9111  16   8   AND #$00FF
29:9114  16   8   ADC $0000         ; Add the high product byte with retained carry.
29:9117  16   8   STA $36           ; Save target Y.
29:9119  16   8   SEP #$20
29:911B   8   8   JSR $9266         ; Compute a player-relative heading from the new point.
29:911E   8   8   JSR $924A         ; Update the selector before moving.
29:9121   8   8   JSR $92CF         ; Derive travel velocity from the current position to the new point.
```

### 29:9124

Determine motion duration.

```asm
; Source    M   X   Instruction       Interpretation
29:9124   8   8   REP #$20
29:9126  16   8   LDA $34
29:9128  16   8   SEC
29:9129  16   8   SBC $05
29:912B  16   8   STA $7F80         ; Supply target X minus current X.
29:912E  16   8   LDA $36
29:9130  16   8   SEC
29:9131  16   8   SBC $08
29:9133  16   8   STA $7F83         ; Here Y is target minus current.
29:9136  16   8   SEP #$20
29:9138   8   8   STZ $7F82         ; Clear both extension bytes.
29:913B   8   8   STZ $7F85
29:913E   8   8   LDA #$02
29:9140   8   8   LDY #$15
29:9142   8   8   JSL $7E2683       ; Submit command $15.
29:9146   8   8   REP #$20
29:9148  16   8   LDA $7F80         ; Use the low word from $7F80.
29:914B  16   8   LSR A
29:914C  16   8   LSR A             ; Unsigned divide by four.
29:914D  16   8   STA $39           ; Write the word countdown.
29:914F  16   8   BNE $29:9156      ; Skip fallback unless zero.
29:9151  16   8   LDA #$0010
29:9154  16   8   STA $39           ; Substitute 16 when the shifted result is zero.
29:9156  16   8   SEP #$20
29:9158   8   8   LDA #$02
29:915A   8   8   STA $03           ; Movement starts next dispatch.
29:915C   8   8   JSL $08C673       ; Clock also reached directly during waits.
29:9160   8   8   RTS
```

### 29:9161

Shutdown presentation gate.

```asm
; Source    M   X   Instruction       Interpretation
29:9161   8   8   LDX $02
29:9163   8   8   JSR ($9172,X)     ; Call the shutdown action first.
29:9166   8   8   LDA $09CC
29:9169   8   8   AND #$01
29:916B   8   8   BEQ $29:9171      ; Return on even $09CC.
29:916D   8   8   JML $00D859       ; Odd counter still submits after the action, even after slot clearing.
```

### 29:9171

Even exit.

```asm
; Source    M   X   Instruction       Interpretation
29:9171   8   8   RTL               ; Return to the bridge.
```

### 29:9178

Stop and wait.

```asm
; Source    M   X   Instruction       Interpretation
29:9178   8   8   LDA #$02
29:917A   8   8   STA $02           ; Arm the poll-only entry.
29:917C   8   8   REP #$20
29:917E  16   8   STZ $1A           ; Clear both velocity words.
29:9180  16   8   STZ $1C
29:9182  16   8   SEP #$20
29:9184   8   8   LDA #$20
29:9186   8   8   STA $1E           ; Set acceleration $20.
29:9188   8   8   LDA $1F53
29:918B   8   8   CMP #$02          ; Require exactly two.
29:918D   8   8   BNE $29:9193      ; Other signal values keep polling.
29:918F   8   8   LDA #$04
29:9191   8   8   STA $02           ; Schedule falling for the next visit.
29:9193   8   8   RTS
```

### 29:9194

Fall until terrain contact.

```asm
; Source    M   X   Instruction       Interpretation
29:9194   8   8   JSL $00D98D       ; Apply downward acceleration and integrate.
29:9198   8   8   JSL $08CD5E       ; Resolve terrain using the descriptor.
29:919C   8   8   LDA $2B
29:919E   8   8   AND #$04          ; Test floor flag four.
29:91A0   8   8   BEQ $29:91AA      ; Skip cleanup until set.
29:91A2   8   8   JSL $08E0F0       ; Request a termination effect.
29:91A6   8   8   JSL $00DB5C       ; Free this record directly without marker handling.
29:91AA   8   8   RTS
```

### 29:91AB

Request a hostile projectile.

```asm
; Source    M   X   Instruction       Interpretation
29:91AB   8   8   PHP               ; Save caller widths.
29:91AC   8   8   SEP #$20
29:91AE   8   8   JSL $00DB1C       ; Scan eight $40-byte records from $1318.
```

### 29:91B2

Populate a successful projectile request.

```asm
; Source    M   X   Instruction       Interpretation
29:91B2   8  16   BNE $29:920D      ; Failure skips every child write.
29:91B4   8  16   INC $0000,X       ; Activate the returned slot.
29:91B7   8  16   LDA #$24
29:91B9   8  16   STA $000A,X       ; Set ID $24.
29:91BC   8  16   STZ $000B,X       ; Force subtype zero.
29:91BF   8  16   LDA $11
29:91C1   8  16   STA $0011,X       ; Copy attribute flags.
29:91C4   8  16   LDA #$00
29:91C6   8  16   XBA
29:91C7   8  16   LDA $33
29:91C9   8  16   AND #$1E          ; Mask direction to an even index $00..$1E.
29:91CB   8  16   TAY
29:91CC   8  16   LDA $D6A9,Y       ; Read signed delta X.
29:91CF   8  16   STA $0002
29:91D2   8  16   STZ $0003
29:91D5   8  16   BIT $0002
29:91D8   8  16   BPL $29:91DF      ; Negative bytes need high $FF.
29:91DA   8  16   LDA #$FF
29:91DC   8  16   STA $0003
29:91DF   8  16   LDA $D6AA,Y       ; Read signed delta Y.
29:91E2   8  16   STA $0004
29:91E5   8  16   STZ $0005
29:91E8   8  16   BIT $0004
29:91EB   8  16   BPL $29:91F2      ; Likewise sign extend Y.
29:91ED   8  16   LDA #$FF
29:91EF   8  16   STA $0005
29:91F2   8  16   REP #$20
29:91F4  16  16   LDA $05
29:91F6  16  16   CLC
29:91F7  16  16   ADC $0002
29:91FA  16  16   STA $0005,X       ; Add signed offset to integer X.
29:91FD  16  16   LDA $08
29:91FF  16  16   CLC
29:9200  16  16   ADC $0004
29:9203  16  16   STA $0008,X       ; Add signed offset to integer Y.
29:9206  16  16   SEP #$20
29:9208   8  16   LDA $33
29:920A   8  16   STA $0038,X       ; Preserve the unmasked direction in child +$38.
29:920D   8  16   PLP               ; Restore caller widths.
```

### 29:920E

Projectile helper exit.

```asm
; Source    M   X   Instruction       Interpretation
29:920E   8   8   RTS               ; A8 and X8 here.
```

### 29:920F

Shared small-object request.

```asm
; Source    M   X   Instruction       Interpretation
29:920F   8  16   PHP
29:9210   8  16   SEP #$20
29:9212   8  16   JSL $00DA97       ; Scan small slots with wide X.
29:9216   8  16   BNE $29:9248      ; On failure skip the body, leaving the allocator end address in X.
29:9218   8  16   INC $0000,X
29:921B   8  16   LDA #$3A
29:921D   8  16   STA $000A,X       ; Set ID $3A.
29:9220   8  16   LDA $0000
29:9223   8  16   STA $000B,X       ; Inherit scratch subtype.
29:9226   8  16   LDA $0006
29:9229   8  16   STA $0011,X       ; Copy the supplied attributes.
29:922C   8  16   REP #$20
29:922E  16  16   LDA $0002
29:9231  16  16   BIT $10           ; Test bit six of +$11 using word BIT.
29:9233  16  16   BVC $29:9239      ; Negate horizontal delta when set.
29:9235  16  16   EOR #$FFFF
29:9238  16  16   INC A
29:9239  16  16   CLC
29:923A  16  16   ADC $05
29:923C  16  16   STA $0005,X       ; Write integer X.
29:923F  16  16   LDA $08
29:9241  16  16   CLC
29:9242  16  16   ADC $0004
29:9245  16  16   STA $0008,X       ; Write integer Y.
29:9248  16  16   PLP               ; A16 on success and A8 on failure. PLP restores A8 and keeps wide X without restoring its value.
```

### 29:9249

Small helper exit.

```asm
; Source    M   X   Instruction       Interpretation
29:9249   8  16   RTS               ; Both reviewed callers supplied wide indexes.
```

### 29:924A

Apply a direction pair.

```asm
; Source    M   X   Instruction       Interpretation
29:924A   8   8   LDA $33
29:924C   8   8   LSR A
29:924D   8   8   ASL A             ; Clear only bit zero.
29:924E   8   8   STA $0000
29:9251   8   8   TAX
29:9252   8   8   LDA $D689,X       ; First byte selects the sequence.
29:9255   8   8   JSL $08C690       ; Install the sequence.
29:9259   8   8   LDA #$40
29:925B   8   8   TRB $11           ; Clear attribute bit six.
29:925D   8   8   LDX $0000
29:9260   8   8   LDA $D68A,X       ; Second byte supplies the replacement bit.
29:9263   8   8   TSB $11           ; Merge the new flag.
29:9265   8   8   RTS
```

### 29:9266

Direction relative to a future destination.

```asm
; Source    M   X   Instruction       Interpretation
29:9266   8   8   REP #$20
29:9268  16   8   LDA $09DD
29:926B  16   8   SEC
29:926C  16   8   SBC $34           ; Player X minus target X.
29:926E  16   8   STA $7F80
29:9271  16   8   LDA $09E0
29:9274  16   8   SEC
29:9275  16   8   SBC $36           ; Player Y minus target Y.
29:9277  16   8   STA $7F83
29:927A  16   8   SEP #$20
29:927C   8   8   STZ $7F82
29:927F   8   8   STZ $7F85
29:9282   8   8   LDA #$02
29:9284   8   8   LDY #$1F
29:9286   8   8   JSL $7E2683       ; Request command $1F.
29:928A   8   8   REP #$20
29:928C  16   8   LDA $7F86         ; Read the result word.
29:928F  16   8   LSR A
29:9290  16   8   LSR A
29:9291  16   8   LSR A
29:9292  16   8   LSR A             ; Logical shift right four.
29:9293  16   8   SEP #$20
29:9295   8   8   STA $33           ; Keep only the low byte.
29:9297   8   8   RTS
```

### 29:9298

Velocity during opening.

```asm
; Source    M   X   Instruction       Interpretation
29:9298   8   8   REP #$20
29:929A  16   8   LDA $33
29:929C  16   8   AND #$00FF        ; Use the heading byte only.
29:929F  16   8   ASL A
29:92A0  16   8   ASL A
29:92A1  16   8   ASL A
29:92A2  16   8   ASL A
29:92A3  16   8   STA $7F80         ; Scale by 16.
29:92A6  16   8   LDA #$0400
29:92A9  16   8   STA $7F83         ; Supply $0400.
29:92AC  16   8   SEP #$20
29:92AE   8   8   STZ $7F82
29:92B1   8   8   STZ $7F85
29:92B4   8   8   LDA #$02
29:92B6   8   8   LDY #$10
29:92B8   8   8   JSL $7E2683       ; Request command $10.
29:92BC   8   8   REP #$20
29:92BE  16   8   LDA $7F86
29:92C1  16   8   STA $1A           ; Use the first component as horizontal velocity.
29:92C3  16   8   LDA $7F89
29:92C6  16   8   EOR #$FFFF
29:92C9  16   8   INC A
29:92CA  16   8   STA $1C           ; Negate the second component for upward velocity.
29:92CC  16   8   SEP #$20
29:92CE   8   8   RTS
```

### 29:92CF

Velocity for subsequent travel.

```asm
; Source    M   X   Instruction       Interpretation
29:92CF   8   8   REP #$20
29:92D1  16   8   LDA #$0400
29:92D4  16   8   STA $7F86         ; Supply magnitude $0400.
29:92D7  16   8   LDA $34
29:92D9  16   8   SEC
29:92DA  16   8   SBC $05           ; Target X minus current X.
29:92DC  16   8   STA $7F80
29:92DF  16   8   LDA $08
29:92E1  16   8   SEC
29:92E2  16   8   SBC $36           ; Current Y minus target Y, opposite the duration input.
29:92E4  16   8   STA $7F83
29:92E7  16   8   SEP #$20
29:92E9   8   8   LDA #$02
29:92EB   8   8   LDY #$0D
29:92ED   8   8   JSL $7E2683       ; Request command $0D.
29:92F1   8   8   REP #$20
29:92F3  16   8   LDA $7F89
29:92F6  16   8   STA $1A           ; Save horizontal result.
29:92F8  16   8   LDA $7F8C
29:92FB  16   8   STA $1C           ; Save upward result directly.
29:92FD  16   8   SEP #$20
29:92FF   8   8   RTS
```

### 00:DA22

Actor initialization used by both controllers.

```asm
; Source    M   X   Instruction       Interpretation
00:DA22   8   8   LDA #$02
00:DA24   8   8   STA $01           ; Set mode two.
00:DA26   8   8   LDA #$03
00:DA28   8   8   STA $28
00:DA2A   8   8   LDA $0A
00:DA2C   8   8   DEC A
00:DA2D   8   8   ASL A
00:DA2E   8   8   TAX
00:DA2F   8   8   LDA $A34D,X       ; For $4C, index $96 reads $63 at $06:A3E3.
00:DA32   8   8   STA $16
00:DA34   8   8   LDA $A34E,X       ; The next byte $70 indexes the runtime state.
00:DA37   8   8   TAX
00:DA38   8   8   LDA $7F8200,X
00:DA3C   8   8   STA $18
00:DA3E   8   8   LDA $7F8300,X
00:DA42   8   8   STA $11           ; Store initial attributes.
00:DA44   8   8   STZ $30
00:DA46   8   8   REP #$20
00:DA48  16   8   STZ $1A           ; Clear horizontal, upward and acceleration words.
00:DA4A  16   8   STZ $1C
00:DA4C  16   8   STZ $1E
00:DA4E  16   8   SEP #$20          ; Return A8, X8.
00:DA50   8   8   RTL
```

### 00:DA97

Small allocator.

```asm
; Source    M   X   Instruction       Interpretation
00:DA97   8  16   REP #$30          ; The $29:9212 path already has X16. REP widens A and keeps X16.
00:DA99  16  16   LDX #$1818        ; First small slot.
00:DA9C  16  16   LDA $0000,X
00:DA9F  16  16   BEQ $00:DAFF      ; Empty word selects the common success return.
00:DAA1  16  16   TXA
00:DAA2  16  16   CLC
00:DAA3  16  16   ADC #$0020        ; Stride $20.
00:DAA6  16  16   TAX
00:DAA7  16  16   CPX #$1D18
00:DAAA  16  16   BCC $00:DA9C      ; Forty records, exclusive end $1D18.
00:DAAC  16  16   SEP #$20
00:DAAE   8  16   LDA #$01          ; Failure returns one and leaves X16 at the exclusive end.
00:DAB0   8  16   RTL
```

### 00:DB1C

Projectile allocator.

```asm
; Source    M   X   Instruction       Interpretation
00:DB1C   8   8   REP #$30
00:DB1E  16  16   LDX #$1318        ; First projectile slot.
00:DB21  16  16   LDA $0000,X
00:DB24  16  16   BEQ $00:DAFF      ; Zero header is free.
00:DB26  16  16   TXA
00:DB27  16  16   CLC
00:DB28  16  16   ADC #$0040        ; Stride $40.
00:DB2B  16  16   TAX
00:DB2C  16  16   CPX #$1518
00:DB2F  16  16   BCC $00:DB21      ; Stop before $1518.
00:DB31  16  16   SEP #$20
00:DB33   8  16   LDA #$01          ; Failure returns A8 and X16.
00:DB35   8  16   RTL
```

### 00:DB5C

Direct cleanup.

```asm
; Source    M   X   Instruction       Interpretation
00:DB5C   8   8   REP #$20
00:DB5E  16   8   STZ $00           ; Clear header and major state.
00:DB60  16   8   STZ $02           ; Clear action and step.
00:DB62  16   8   STZ $0E           ; Clear presentation words. Coordinates and list selector remain.
00:DB64  16   8   SEP #$20
00:DB66   8   8   RTL
```

### 00:D98D

Gravity path.

```asm
; Source    M   X   Instruction       Interpretation
00:D98D   8   8   PHP
00:D98E   8   8   REP #$20
00:D990  16   8   SEC
00:D991  16   8   LDA $1E
00:D993  16   8   AND #$00FF        ; Keep acceleration byte.
00:D996  16   8   SBC $1C
00:D998  16   8   EOR #$FFFF
00:D99B  16   8   INC A
00:D99C  16   8   STA $1C           ; Replace upward speed by speed minus acceleration.
00:D99E  16   8   BRA $00:D9B0      ; Use the shared integrator with the saved status already on stack.
```

### 00:D9AF

Fractional motion.

```asm
; Source    M   X   Instruction       Interpretation
00:D9AF   8   8   PHP
00:D9B0   8   8   REP #$21          ; Use word A and clear carry.
00:D9B2  16   8   LDA $04
00:D9B4  16   8   ADC $1A
00:D9B6  16   8   STA $04           ; Add horizontal velocity to the low coordinate word.
00:D9B8  16   8   SEP #$20
00:D9BA   8   8   LDA #$00
00:D9BC   8   8   BIT $1B
00:D9BE   8   8   BPL $00:D9C1
00:D9C0   8   8   DEC A
00:D9C1   8   8   ADC $06
00:D9C3   8   8   STA $06           ; Incorporate carry and sign into the third byte.
00:D9C5   8   8   REP #$20
00:D9C7  16   8   SEC
00:D9C8  16   8   LDA $07
00:D9CA  16   8   SBC $1C           ; Subtract positive-up velocity from Y.
00:D9CC  16   8   STA $07
00:D9CE  16   8   SEP #$20
00:D9D0   8   8   STZ $0000
00:D9D3   8   8   BIT $1D
00:D9D5   8   8   BPL $00:D9DA
00:D9D7   8   8   DEC $0000
00:D9DA   8   8   LDA $09
00:D9DC   8   8   SBC $0000
00:D9DF   8   8   STA $09           ; Propagate borrow into the high byte.
00:D9E1   8   8   PLP               ; Restore caller widths.
```

### 00:D9E2

Integrator exit.

```asm
; Source    M   X   Instruction       Interpretation
00:D9E2   8   8   RTL               ; A8 and X8 on the reviewed paths.
```

### 00:D859

View gate.

```asm
; Source    M   X   Instruction       Interpretation
00:D859   8   8   REP #$20
00:D85B  16   8   SEC
00:D85C  16   8   LDA $05
00:D85E  16   8   SBC $1E5D
00:D861  16   8   CLC
00:D862  16   8   ADC #$0020
00:D865  16   8   CMP #$0140        ; Unsigned X distance plus 32 must be below 320.
00:D868  16   8   BCS $00:D879
00:D86A  16   8   SEC
00:D86B  16   8   LDA $08
00:D86D  16   8   SBC $1E60
00:D870  16   8   CLC
00:D871  16   8   ADC #$0010
00:D874  16   8   CMP #$0100        ; Unsigned Y distance plus 16 must be below 256.
00:D877  16   8   BCC $00:D87E      ; Both inside select the submit path.
00:D879  16   8   SEP #$20
00:D87B   8   8   STZ $0E           ; Otherwise clear visibility without freeing the record.
00:D87D   8   8   RTL
```

### 00:D87E

Queue selection.

```asm
; Source    M   X   Instruction       Interpretation
00:D87E  16   8   SEP #$20          ; Incoming carry branch at $00:D877 preserves word A and byte X. Narrow A here.
00:D880   8   8   LDA #$81
00:D882   8   8   STA $0E           ; Mark the record visible.
00:D884   8   8   SEP #$30
00:D886   8   8   LDX $12           ; Read the list offset.
00:D888   8   8   BPL $00:D88C
00:D88A   8   8   LDX #$0A
00:D88C   8   8   JMP ($D88F,X)     ; Jump via program bank $00.
```

### 00:D8C5

List two.

```asm
; Source    M   X   Instruction       Interpretation
00:D8C5   8   8   LDA $00EA
00:D8C8   8   8   CMP #$20
00:D8CA   8   8   BCS $00:D8D9      ; No append when the counter is at least 32.
00:D8CC   8   8   ASL A
00:D8CD   8   8   TAX
00:D8CE   8   8   REP #$20
00:D8D0  16   8   TDC
00:D8D1  16   8   STA $0780,X       ; Store this direct page in a word slot.
00:D8D4  16   8   SEP #$20
00:D8D6   8   8   INC $00EA         ; Increment count.
00:D8D9   8   8   RTL
```

### 08:D195

Accepted downward terrain probe.

```asm
; Source    M   X   Instruction       Interpretation
08:D195   8  16   LDA #$04
08:D197   8  16   ORA $2B,X         ; Merge bit two ($04).
08:D199   8  16   STA $2B,X         ; Store into the moved record using X while D is zero.
08:D19B   8  16   JSR $D5A9
08:D19E   8  16   JSR $CEA8
08:D1A1   8  16   LDA #$01
08:D1A3   8  16   RTS
```

### 08:CB42

RNG advance.

```asm
; Source    M   X   Instruction       Interpretation
08:CB42   8   8   PHP
08:CB43   8   8   REP #$20
08:CB45  16   8   LDA $09D6
08:CB48  16   8   ASL A
08:CB49  16   8   CLC
08:CB4A  16   8   ADC $09D6         ; Form three times the current word.
08:CB4D  16   8   XBA
08:CB4E  16   8   SEP #$20
08:CB50   8   8   STA $09D7         ; Store the swapped low byte into the high state byte.
08:CB53   8   8   CLC
08:CB54   8   8   ADC $09D6
08:CB57   8   8   STA $09D6         ; Return the updated low byte in A.
08:CB5A   8   8   PLP               ; Restore status.
```

### 08:CB5B

RNG exit.

```asm
; Source    M   X   Instruction       Interpretation
08:CB5B   8   8   RTL               ; Byte caller widths restored.
```

### 00:8016

Startup copies a command stub before assigning the usual data bank.

```asm
; Source    M   X   Instruction       Interpretation
00:8016   8   8   JSL $00CE41       ; Copy the command block with eight-bit A.
00:801A   8   8   LDA #$08
00:801C   8   8   PHA
00:801D   8   8   PLB               ; Select bank $08 for the separate word-copy loop.
00:801E   8   8   REP #$30
00:8020  16  16   LDA #$85DD
00:8023  16  16   SEC
00:8024  16  16   SBC #$8000
00:8027  16  16   AND #$FFFE
00:802A  16  16   TAX
00:802B  16  16   LDA $8000,X
00:802E  16  16   STA $7E2000,X
00:8032  16  16   DEX
00:8033  16  16   DEX
00:8034  16  16   BPL $00:802B      ; Loop leaves both widths at 16.
00:8036  16  16   SEP #$30          ; Narrow both widths.
00:8038   8   8   LDA #$06
00:803A   8   8   PHA
00:803B   8   8   PLB               ; Install data bank $06.
```

### 00:CE41

Command code relocation.

```asm
; Source    M   X   Instruction       Interpretation
00:CE41   8   8   REP #$10
00:CE43   8  16   LDX #$014E        ; Last byte offset $014E.
00:CE46   8  16   LDA $00CCF2,X     ; Read from bank zero.
00:CE4A   8  16   STA $7E2680,X     ; Copy to WRAM, so $7E:2683 corresponds to $00:CCF5.
00:CE4E   8  16   DEX
00:CE4F   8  16   BPL $00:CE46      ; Copy through offset zero inclusive.
00:CE51   8  16   SEP #$10
00:CE53   8   8   RTL
```

### 00:CCF5

Command trampoline in the ROM source.

Executed from `7E:2683` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
00:CCF5  7E:2683   8   8   BRL $00:CD47      ; Relative branch preserves the displacement after relocation and reaches the copy of $00:CD47 at $7E:26D5.
```

### 00:CD47

Copied Cx4 command path.

Executed from `7E:26D5` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
00:CD47  7E:26D5   8   8   PHA
00:CD48  7E:26D6   8   8   LDA $007F5E
00:CD4C  7E:26DA   8   8   AND #$40
00:CD4E  7E:26DC   8   8   BNE $00:CD48      ; Wait until bit six clears.
00:CD50  7E:26DE   8   8   PLA
00:CD51  7E:26DF   8   8   STA $007F4D       ; Supply A, here two.
00:CD55  7E:26E3   8   8   LDA #$00
00:CD57  7E:26E5   8   8   STA $007F4E       ; Clear the high byte.
00:CD5B  7E:26E9   8   8   LDA $0000C3
00:CD5F  7E:26ED   8   8   AND #$01
00:CD61  7E:26EF   8   8   STA $004200       ; Temporarily mask interrupt control.
00:CD65  7E:26F3   8   8   TYA
00:CD66  7E:26F4   8   8   STA $007F4F       ; Y supplies the command.
00:CD6A  7E:26F8   8   8   LDA $007F5E
00:CD6E  7E:26FC   8   8   AND #$40
00:CD70  7E:26FE   8   8   BNE $00:CD6A      ; Poll until done.
00:CD72  7E:2700   8   8   LDA $0000C3
00:CD76  7E:2704   8   8   STA $4200         ; Restore interrupt control.
00:CD79  7E:2707   8   8   RTL               ; Both widths remain eight bits.
```

### 80:D008

Ordinary small-object pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D008   8   8   REP #$20
80:D00A  16   8   LDA #$1818        ; First slot.
80:D00D  16   8   TCD
80:D00E  16   8   SEP #$30
80:D010   8   8   LDA $00
80:D012   8   8   BEQ $80:D01F
80:D014   8   8   LDA #$80
80:D016   8   8   TRB $0E
80:D018   8   8   LDA $0A           ; Read the local ID.
80:D01A   8   8   ASL A
80:D01B   8   8   TAX
80:D01C   8   8   JSR ($F653,X)     ; Use $F653 plus twice the ID.
80:D01F   8   8   REP #$21
80:D021  16   8   TDC
80:D022  16   8   ADC #$0020        ; Stride $20.
80:D025  16   8   CMP #$1D18
80:D028  16   8   BCC $80:D00D      ; Exclusive upper bound $1D18.
80:D02A  16   8   SEP #$30
80:D02C   8   8   RTS
```

### 80:F7F9

Small $3A bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F7F9   8   8   JSL $02E8A9       ; Call the effect controller.
80:F7FD   8   8   RTS
```

### 02:E8A9

Effect subtype.

```asm
; Source    M   X   Instruction       Interpretation
02:E8A9   8   8   LDX $0B
02:E8AB   8   8   JMP ($E8AE,X)     ; The moving actor supplies zero.
```

### 02:E8B2

Effect lifecycle.

```asm
; Source    M   X   Instruction       Interpretation
02:E8B2   8   8   LDX $01
02:E8B4   8   8   JMP ($E8B7,X)     ; Use the major offset.
```

### 02:E8BB

Effect reads the selector stored by its creator.

```asm
; Source    M   X   Instruction       Interpretation
02:E8BB   8   8   LDA #$02
02:E8BD   8   8   STA $01           ; Enter mode two.
02:E8BF   8   8   LDA $7F8270
02:E8C3   8   8   STA $18
02:E8C5   8   8   LDA $11
02:E8C7   8   8   AND #$C0
02:E8C9   8   8   ORA $7F8370
02:E8CD   8   8   STA $11
02:E8CF   8   8   LDA #$70
02:E8D1   8   8   STA $10
02:E8D3   8   8   LDA #$02
02:E8D5   8   8   STA $12
02:E8D7   8   8   LDA #$63
02:E8D9   8   8   STA $16
02:E8DB   8   8   LDA $1A           ; The +$1A byte supplied at $29:90AD is the sequence selector.
02:E8DD   8   8   JSL $08C690
02:E8E1   8   8   LDA #$06
02:E8E3   8   8   STA $1C           ; Seed six and decrement immediately.
02:E8E5   8   8   DEC $1C
02:E8E7   8   8   BMI $02:E8F8      ; Retire on the first negative value.
02:E8E9   8   8   LDA $1C
02:E8EB   8   8   AND #$01
02:E8ED   8   8   BEQ $02:E8F4      ; Even remaining values request presentation.
02:E8EF   8   8   INC $12           ; Odd values advance the list offset by two.
02:E8F1   8   8   INC $12
02:E8F3   8   8   RTL
```

### 02:E8F4

Effect submission.

```asm
; Source    M   X   Instruction       Interpretation
02:E8F4   8   8   JML $00D859       ; Use the camera gate.
```

### 02:E8F8

Effect release.

```asm
; Source    M   X   Instruction       Interpretation
02:E8F8   8   8   JML $00DB5C       ; Clear the small slot.
```

### 80:D15A

Ordinary hostile projectile pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D15A   8   8   REP #$20
80:D15C  16   8   LDA #$1318        ; Start at $1318.
80:D15F  16   8   TCD
80:D160  16   8   SEP #$30
80:D162   8   8   LDA $00
80:D164   8   8   BEQ $80:D169
80:D166   8   8   JSR $D1AA         ; Visit a live projectile.
80:D169   8   8   LDA $1F26
80:D16C   8   8   BNE $80:D197
80:D16E   8   8   REP #$21
80:D170  16   8   TDC
80:D171  16   8   ADC #$0040        ; Stride $40.
80:D174  16   8   CMP #$1518
80:D177  16   8   BCC $80:D15F      ; End before $1518.
80:D179  16   8   SEP #$30
80:D17B   8   8   RTS
```

### 80:D1AA

Projectile directory.

```asm
; Source    M   X   Instruction       Interpretation
80:D1AA   8   8   REP #$20
80:D1AC  16   8   LDA $05
80:D1AE  16   8   STA $22           ; Preserve X.
80:D1B0  16   8   LDA $08
80:D1B2  16   8   STA $24           ; Preserve Y.
80:D1B4  16   8   SEP #$20
80:D1B6   8   8   LDA #$80
80:D1B8   8   8   TRB $0E
80:D1BA   8   8   LDA $0A
80:D1BC   8   8   ASL A
80:D1BD   8   8   TAX
80:D1BE   8   8   JMP ($FA37,X)     ; Use the local projectile ID.
```

### 80:FB4C

Projectile $24 bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FB4C   8   8   JSL $29C95B       ; Call the projectile controller.
80:FB50   8   8   RTS
```

### 29:C95B

Projectile subtype.

```asm
; Source    M   X   Instruction       Interpretation
29:C95B   8   8   LDX $0B
29:C95D   8   8   JMP ($C960,X)     ; Subtype zero selects the following dispatcher.
```

### 29:C962

Projectile lifecycle.

```asm
; Source    M   X   Instruction       Interpretation
29:C962   8   8   LDX $01
29:C964   8   8   JMP ($C967,X)     ; Three indexed entries.
```

### 29:C96D

Projectile startup and delay.

```asm
; Source    M   X   Instruction       Interpretation
29:C96D   8   8   LDA #$02
29:C96F   8   8   STA $01           ; Enter mode two.
29:C971   8   8   LDA $7F8270
29:C975   8   8   STA $18
29:C977   8   8   LDA $11
29:C979   8   8   AND #$C0
29:C97B   8   8   ORA $7F8370
29:C97F   8   8   STA $11
29:C981   8   8   LDA #$70
29:C983   8   8   STA $10
29:C985   8   8   LDA #$00
29:C987   8   8   STA $12
29:C989   8   8   LDA #$02
29:C98B   8   8   STA $26
29:C98D   8   8   STA $27           ; Contact and health start at two.
29:C98F   8   8   STZ $28
29:C991   8   8   REP #$20
29:C993  16   8   LDA #$E177
29:C996  16   8   STA $20           ; Descriptor $06:E177.
29:C998  16   8   SEP #$20
29:C99A   8   8   LDA #$63
29:C99C   8   8   STA $16
29:C99E   8   8   LDA #$04
29:C9A0   8   8   JSL $08C690
29:C9A4   8   8   LDA #$14
29:C9A6   8   8   STA $37           ; Start at 20.
29:C9A8   8   8   DEC $37           ; Decrement on setup too.
29:C9AA   8   8   BPL $29:C9C5      ; Nonnegative stays here. First negative is visit 21.
29:C9AC   8   8   LDA #$04
29:C9AE   8   8   STA $01           ; Enter movement for next visit.
29:C9B0   8   8   STZ $37
29:C9B2   8   8   LDA #$04
29:C9B4   8   8   STA $39           ; Set a four-contact budget.
29:C9B6   8   8   JSR $CA32         ; Read the direction inherited from $4C.
29:C9B9   8   8   LDA #$05
29:C9BB   8   8   JSL $08C690
29:C9BF   8   8   LDA #$2F
29:C9C1   8   8   JSL $00851E       ; Dispatch a cue request.
29:C9C5   8   8   JSL $08C673
29:C9C9   8   8   JML $00D859       ; Submit through the standard gate.
```

### 29:C9CD

Projectile vertical contact takes precedence.

```asm
; Source    M   X   Instruction       Interpretation
29:C9CD   8   8   LDA #$02
29:C9CF   8   8   STA $0000         ; Small request subtype two.
29:C9D2   8   8   REP #$30
29:C9D4  16  16   STZ $0002
29:C9D7  16  16   STZ $0004
29:C9DA  16  16   SEP #$20
29:C9DC   8  16   LDA $11
29:C9DE   8  16   STA $0006
29:C9E1   8  16   JSR $920F         ; Reuse the parent helper without an unconditional indexed write afterward.
29:C9E4   8  16   SEP #$10
29:C9E6   8   8   JSL $00D9AF       ; Move before testing terrain.
29:C9EA   8   8   JSL $08CD5E
29:C9EE   8   8   LDA $2B
29:C9F0   8   8   AND #$0C          ; Test vertical flags first.
29:C9F2   8   8   BEQ $29:CA06
29:C9F4   8   8   REP #$20
29:C9F6  16   8   LDA $1C
29:C9F8  16   8   EOR #$FFFF
29:C9FB  16   8   INC A
29:C9FC  16   8   STA $1C           ; Reverse upward velocity.
29:C9FE  16   8   SEP #$20
29:CA00   8   8   DEC $39
29:CA02   8   8   BEQ $29:CA2E      ; Fourth qualifying collision retires immediately.
29:CA04   8   8   BRA $29:CA1C      ; Skip the horizontal test on vertical contact.
```

### 29:CA06

Horizontal contact and culling.

```asm
; Source    M   X   Instruction       Interpretation
29:CA06   8   8   LDA $2B
29:CA08   8   8   AND #$03          ; Test the two low horizontal flags.
29:CA0A   8   8   BEQ $29:CA1C
29:CA0C   8   8   REP #$20
29:CA0E  16   8   LDA $1A
29:CA10  16   8   EOR #$FFFF
29:CA13  16   8   INC A
29:CA14  16   8   STA $1A           ; Reverse X.
29:CA16  16   8   SEP #$20
29:CA18   8   8   DEC $39
29:CA1A   8   8   BEQ $29:CA2E      ; Retire on budget expiry.
29:CA1C   8   8   JSL $08D752       ; Otherwise process contact.
29:CA20   8   8   JSL $08C673
29:CA24   8   8   JSL $00D813
29:CA28   8   8   BCS $29:CA2E      ; Carry set also retires.
```

### 29:CA2A

Projectile submission.

```asm
; Source    M   X   Instruction       Interpretation
29:CA2A   8   8   JML $00D859       ; Normal camera gate.
```

### 29:CA2E

Projectile termination.

```asm
; Source    M   X   Instruction       Interpretation
29:CA2E   8   8   JML $00DB67       ; Clear the slot including the extra +$2C word.
```

### 29:CA32

Resolve the inherited heading.

```asm
; Source    M   X   Instruction       Interpretation
29:CA32   8   8   REP #$20
29:CA34  16   8   LDA $38
29:CA36  16   8   AND #$00FE        ; Drop bit zero and ignore the adjacent budget byte.
29:CA39  16   8   ASL A
29:CA3A  16   8   ASL A
29:CA3B  16   8   ASL A
29:CA3C  16   8   ASL A
29:CA3D  16   8   STA $7F80         ; Multiply the even direction by 16.
29:CA40  16   8   LDA #$0400
29:CA43  16   8   STA $7F83         ; Use magnitude $0400.
29:CA46  16   8   SEP #$20
29:CA48   8   8   STZ $7F82
29:CA4B   8   8   STZ $7F85
29:CA4E   8   8   LDA #$02
29:CA50   8   8   LDY #$10
29:CA52   8   8   JSL $7E2683       ; Submit Cx4 command $10.
29:CA56   8   8   REP #$20
29:CA58  16   8   LDA $7F86
29:CA5B  16   8   STA $1A           ; Horizontal component.
29:CA5D  16   8   LDA $7F89
29:CA60  16   8   EOR #$FFFF
29:CA63  16   8   INC A
29:CA64  16   8   STA $1C           ; Negative of the second component becomes upward speed.
29:CA66  16   8   SEP #$20
29:CA68   8   8   RTS
```

## Sources

- `docs/bosses/X2.md`
- `docs/bosses/review/morph-moth/Terrain.md`
- `XSharp.LevelSandbox/Assets/Levels/X2/06.xlevel`
- `XSharp.Enemies.X2/X2ActorDispatcher.cs`
- `XSharp.Enemies.X2/Module.cs`
- `XSharp.Enemies.X2/Roster.cs`
- `XSharp.Bosses.X2/Module.cs`
- `XSharp.Objects.X2/Module.cs`
- `docs/enemies/common-enemy-inventory.json`
- `XSharp/Engine/IO/LevelEntityLoader.cs`
- `XSharp/Engine/BaseEngine.cs`
- `XSharp/Engine/Content/EnemyContentRegistry.cs`
- `EnemyExtractor/Cpu65816.cs`

## Open questions

- The stage $06 event at $29:EB73 and package index 80 both identify type 3 ID $53, subtype zero at (2992,908). Its original_object row agrees. No direct $4C event was found. The two $53 creation sites do not check for an existing $4C. Coexistence and the first update time depend on slot occupancy, ascending dispatch order and scheduler restrictions.
- Assuming a fresh state, uninterrupted calls and zero signal, visits 1 through 75 integrate the opening path. Visit 76 reads the terminator and visit 77 moves once and requests the first projectile. The nominal target intervals are camera X plus 16 through 175 and Y plus 16 through 111 absent initial carry. The Cx4 command inputs and returned word uses are established. Exact coprocessor results, rounding and in-game motion were not measured.
- The conditional small-object failure path still reaches the byte write at $29:90AD. Its effective address on exhaustion is $1D32, beyond the small pool. No occurrence or observable consequence in play was established. The projectile failure branch skips all writes. A separate odd-counter gate can queue the actor after retirement because clearing the header preserves position and +$12. Subsequent presentation was not tested.
- XSharp.Enemies.X2/X2ActorDispatcher.cs provides matching $0D18, $1318 and $1818 pools. The boss inventory marks Magna Quartz missing. No equivalent X2 registration for $53 or $4C was found in the reviewed modules. The two like-numbered BaseEngine switch cases are X1-only. The package establishes placement, not execution. HunterBaseStudio documents runtime symbols separately from its X2 stage codec. Neither host was run.
