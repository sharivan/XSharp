# X2 — Raider Killer room lock and scanner-dependent attacks

X2 USA SHA-1 637079014421563283CDED6AEAA0604597B2E33C. The roster identifies type 3 ID $33 as Raider Killer. Stage $05 row 97 at $29:E875 is the sole placement, parameter zero, X=5824 and Y=1460. Its $06:A3B1 initialization pair is $3D/$50. Earlier in this stage, row 78 at $29:E7E7 places type 3 ID $3D at (4240,1608) with parameter zero. That scanner resets and can increment $1F59. ID $33 consumes this shared count both to repeat an introductory sequence and to index four attack-selection words. The link is through shared memory. No scanner pointer is required. The miniboss separately owns a jump effect and can create a projectile that clears its parent's outstanding flag on retirement.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 3 slot at D | +$01 | 1 | Even main offset, zero, two or four. | `03:9E84`, `03:9EFA`, `03:A0E8`, `03:A138` |
| Type 3 slot at D | +$02 | 1 | Even phase or combat action. Defeat uses this as a nonzero flag. | `03:9E94`, `03:A0F6`, `03:A15A`, `03:A46D` |
| Type 3 slot at D | +$03 | 1 | Action-local step. Intro phase zero uses a boolean. | `03:9ED8`, `03:9FD3`, `03:A1A6`, `03:A246`, `03:A32D`, `03:A3C8` |
| Type 3 slot at D | +$0F | 1 | Animation marker. Negative, zero and positive have separate firing paths. | `03:A1F2`, `03:A366`, `03:A405` |
| Type 3 slot at D | +$11 | 1 | Attributes. Bit six is facing. Bits one through three select a staging lane. | `03:A047`, `03:A0F4`, `03:A28A`, `03:A435` |
| Type 3 slot at D | +$1A | 4 | Two signed 8.8 velocities, X then upward Y. | `03:A288`, `03:A295`, `03:A2BD` |
| Type 3 slot at D | +$1E | 1 | Unsigned gravity per movement update. | `03:A276`, `03:A286` |
| Type 3 slot at D | +$20 | 2 | Bank-relative contact descriptor changes with jump step. | `03:A14E`, `03:A29A`, `03:A2CC`, `03:A359` |
| Type 3 slot at D | +$26 | 3 | Damage, HP and resistance row, initially 4,32,$16. | `03:9F0C`, `03:9F08`, `03:9F10`, `03:A113` |
| Type 3 slot at D | +$33 | 1 | Initial attribute mask. | `03:9EFE`, `03:A0F2` |
| Type 3 slot at D | +$34 | 3 | Volley count, delay and variant. During defeat these become outer timer, inner timer and reload. | `03:A1BD`, `03:A1E7`, `03:A1C5`, `03:A465`, `03:A469`, `03:A46B` |
| Type 3 slot at D | +$37 | 1 | Hit response countdown. | `03:A10F`, `03:A119` |
| Type 3 slot at D | +$38 | 1 | Outstanding special flag. | `03:9F14`, `03:A238`, `03:A41E`, `03:E1B1` |
| Type 3 slot at D | +$3A | 2 | Jump child slot address. | `03:A572`, `03:A59E` |
| Type 3 slot at D | +$3C | 4 | Cycle index, subtraction, initial delay and completed scanner pass count. | `03:9F6C`, `03:9FB7`, `03:9EE9`, `03:A09F` |
| WRAM | $1F58 | 1 | Intro child acknowledgment. | `03:9FEE`, `03:A012`, `03:C72A`, `03:C776` |
| WRAM | $1F59 | 1 | Scanner count doubles as pass limit and action selector. | `03:9FE6`, `03:A0A5`, `03:A152`, `03:A1C9`, `03:C223`, `03:C523`, `03:C52B` |
| WRAM | $1E6E | 4 | Requested minimum and maximum X. | `03:9EC2`, `03:9EC5`, `03:A4D1` |
| WRAM | $7F:CD94 | 4 | Saved requested minimum and maximum Y. | `03:9EB4`, `03:9EBB`, `03:A4D4`, `03:A4DB` |
| DB=$06 | $CE78 | 18 | Three six-byte records hold subtype, child +$37, signed X delta, signed Y delta. The pairs are (0,0,47,-10), (0,1,47,14) and (2,0,21,15). | `03:A53A`, `03:A540`, `03:A54F`, `03:A55D` |
| Intro child ID $43 | +$34 | 1 | Hold timer. Its expiry path differs from the scanner's hold and leaves $1F59 unchanged. | `03:C765`, `03:C767`, `03:C76B` |
| Projectile ID $15 subtype six | +$01 | 1 | Primary byte offset zero, two or four. State four clears the owner flag. | `03:E0A8`, `03:E139`, `03:E198` |
| Projectile ID $15 subtype six | +$1A | 2 | Signed 8.8 horizontal speed updated with signed +$1F and added to fractional X. | `03:E101`, `03:E1FA`, `03:E1FF`, `03:E205`, `03:E20A` |
| Projectile ID $15 subtype six | +$1F | 1 | Signed acceleration of +16 or -16 subpixels per active update. | `03:E105`, `03:E1F2`, `03:E1F8` |
| Projectile ID $15 subtype six | +$38 | 2 | Raw pointer to the parent slot. The parent field at the same offset is a one-byte gate. | `03:A455`, `03:E1AF`, `03:E1B1` |
| WRAM | $00BD | 2 | Projectile threshold coordinate given by (((X minus requested minimum X) XOR $00FF) + 21) modulo 65536. | `03:E183`, `03:E1BF`, `03:E1C2`, `03:E1D9` |
| WRAM | $1F4F | 1 | Nonzero throughout the introduction. Pause admission tests this byte. | `03:9E91`, `03:A0E3` |
| WRAM | $1F45 | 1 | Secondary control byte held across the room introduction. | `03:9ED5`, `03:A0E0` |
| WRAM | $1E78 | 2 | Requested minimum Y locked to $0510 before combat and restored on defeat. | `03:9EB1`, `03:9ECB`, `03:A4D8` |
| WRAM | $1E7E | 2 | Requested maximum Y likewise locked to $0510 and restored from a separate word. | `03:9EB8`, `03:9ECE`, `03:A4DF` |
| WRAM | $0A33 | 1 | Player +$5B at D=$09D8, the Buster charge display level. On the tested recovery and volley paths any nonzero level can trigger the count-three override when +$38 is clear. | `03:A23A`, `03:A321` |
| DB=$06 | $CE70 | 8 | Byte lookup for a volley count of two to four. | `03:A1B7`, `03:A1BA` |
| DB=$06 | $CE9C | 40 | Ten four-byte auxiliary displacement pairs. Callers supply offsets from zero through $24 by fours. The first signed word is mirrored with facing, the second is added to Y. | `03:A604`, `03:A630`, `03:A633`, `03:A641` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:FA61` | `01 FB` | `00` | `00:FB01` | `00:D1BE` | ID $15 via $FA37 + $2A. |
| `00:FB02` | `41 DF 03` | encoded | `03:DF41` | `00:FB01` | Projectile entry. |
| `00:FC14` | `A9 FD` | `00` | `00:FDA9` | `00:D225` | ID $43 via $FB8E + $86. |
| `00:FDAA` | `0B C7 03` | encoded | `03:C70B` | `00:FDA9` | Dynamic $43 child. |
| `03:9E89` | `8F 9E` | `03` | `03:9E8F` | `03:9E86` | Intro. |
| `03:9E8B` | `F2 A0` | `03` | `03:A0F2` | `03:9E86` | Combat. |
| `03:9E8D` | `5B A4` | `03` | `03:A45B` | `03:9E86` | Defeat. |
| `03:9E99` | `A3 9E` | `03` | `03:9EA3` | `03:9E96` | Lock. |
| `03:9E9B` | `F2 9E` | `03` | `03:9EF2` | `03:9E96` | Delay. |
| `03:9E9D` | `23 9F` | `03` | `03:9F23` | `03:9E96` | Window. |
| `03:9E9F` | `D3 9F` | `03` | `03:9FD3` | `03:9E96` | Scanner passes. |
| `03:9EA1` | `AF A0` | `03` | `03:A0AF` | `03:9E96` | Begin fight. |
| `03:9EA8` | `DD DC 08` | encoded | `08:DCDD` | `03:9EA7` | Player setup. |
| `03:9EAC` | `21 DF 08` | encoded | `08:DF21` | `03:9EAB` | Clear selected slots and player state. |
| `03:9EF7` | `22 DA 00` | encoded | `00:DA22` | `03:9EF6` | Common type 3 defaults. |
| `03:9F28` | `2E 9F` | `03` | `03:9F2E` | `03:9F25` | Setup. |
| `03:9F2A` | `7C 9F` | `03` | `03:9F7C` | `03:9F25` | Expansion. |
| `03:9F2C` | `AB 9F` | `03` | `03:9FAB` | `03:9F25` | Attenuation. |
| `03:9FDC` | `E6 9F` | `03` | `03:9FE6` | `03:9FD5` | Request ID $43. |
| `03:9FDE` | `12 A0` | `03` | `03:A012` | `03:9FD5` | Check acknowledgment. |
| `03:9FE0` | `32 A0` | `03` | `03:A032` | `03:9FD5` | Countdown. |
| `03:9FE2` | `47 A0` | `03` | `03:A047` | `03:9FD5` | Transfer. |
| `03:9FE4` | `8B A0` | `03` | `03:A08B` | `03:9FD5` | Count up. |
| `03:9FF2` | `E5 DA 00` | encoded | `00:DAE5` | `03:9FF1` | Type 3 allocator. |
| `03:A0DD` | `02 DD 08` | encoded | `08:DD02` | `03:A0DC` | Release player-control setup. |
| `03:A0FC` | `52 D7 08` | encoded | `08:D752` | `03:A0FB` | Contact with the player. |
| `03:A100` | `9A D7 08` | encoded | `08:D79A` | `03:A0FF` | Check incoming attacks. |
| `03:A13F` | `49 A1` | `03` | `03:A149` | `03:A0F8` | Choose. |
| `03:A141` | `A6 A1` | `03` | `03:A1A6` | `03:A0F8` | Ground volley. |
| `03:A143` | `46 A2` | `03` | `03:A246` | `03:A0F8` | Plain jump. |
| `03:A145` | `2D A3` | `03` | `03:A32D` | `03:A0F8` | Firing jump. |
| `03:A147` | `C8 A3` | `03` | `03:A3C8` | `03:A0F8` | Special. |
| `03:A15F` | `67 A1` | `03` | `03:A167` | `03:A157` | Count zero. |
| `03:A161` | `67 A1` | `03` | `03:A167` | `03:A157` | Count one. |
| `03:A163` | `76 A1` | `03` | `03:A176` | `03:A157` | Count two. |
| `03:A165` | `8B A1` | `03` | `03:A18B` | `03:A157` | Count three. |
| `03:A1AB` | `B3 A1` | `03` | `03:A1B3` | `03:A1A8` | Draw length. |
| `03:A1AD` | `BF A1` | `03` | `03:A1BF` | `03:A1A8` | Select variant. |
| `03:A1AF` | `EE A1` | `03` | `03:A1EE` | `03:A1A8` | Marker. |
| `03:A1B1` | `19 A2` | `03` | `03:A219` | `03:A1A8` | Delay. |
| `03:A1C0` | `A8 81 04` | encoded | `04:81A8` | `03:A1BF` | Face player using X comparison. |
| `03:A212` | `19 A5` | `03` | `03:A519` | `03:A211` | Ground projectile. |
| `03:A24B` | `55 A2` | `03` | `03:A255` | `03:A248` | Prepare. |
| `03:A24D` | `64 A2` | `03` | `03:A264` | `03:A248` | Launch. |
| `03:A24F` | `B1 A2` | `03` | `03:A2B1` | `03:A248` | Ascent. |
| `03:A251` | `D9 A2` | `03` | `03:A2D9` | `03:A248` | Landing. |
| `03:A253` | `08 A3` | `03` | `03:A308` | `03:A248` | Recover. |
| `03:A2AD` | `69 A5 03` | encoded | `03:A569` | `03:A2AC` | Make jump effect. |
| `03:A2B6` | `8D D9 00` | encoded | `00:D98D` | `03:A2B5` | Apply gravity and both displacements. |
| `03:A2BA` | `5E CD 08` | encoded | `08:CD5E` | `03:A2B9` | Terrain pass. |
| `03:A2D5` | `9C A5 03` | encoded | `03:A59C` | `03:A2D4` | Stop jump effect. |
| `03:A2F8` | `BA A5` | `03` | `03:A5BA` | `03:A2F7` | Landing effects. |
| `03:A332` | `55 A2` | `03` | `03:A255` | `03:A32F` | Prepare. |
| `03:A334` | `64 A2` | `03` | `03:A264` | `03:A32F` | Launch. |
| `03:A336` | `3E A3` | `03` | `03:A33E` | `03:A32F` | Ascent. |
| `03:A338` | `62 A3` | `03` | `03:A362` | `03:A32F` | Fire. |
| `03:A33A` | `99 A3` | `03` | `03:A399` | `03:A32F` | Landing. |
| `03:A33C` | `08 A3` | `03` | `03:A308` | `03:A32F` | Recover. |
| `03:A37F` | `19 A5` | `03` | `03:A519` | `03:A37E` | Air projectile. |
| `03:A395` | `9C A5 03` | encoded | `03:A59C` | `03:A394` | Release jump effect after the firing hold. |
| `03:A3CD` | `D1 A3` | `03` | `03:A3D1` | `03:A3CA` | Admission. |
| `03:A3CF` | `01 A4` | `03` | `03:A401` | `03:A3CA` | Marker. |
| `03:A417` | `1C DB 00` | encoded | `00:DB1C` | `03:A416` | Special projectile pool. |
| `03:A4E5` | `5C DB 00` | encoded | `00:DB5C` | `03:A4E4` | Type 3 cleanup. |
| `03:A520` | `1C DB 00` | encoded | `00:DB1C` | `03:A51F` | Ordinary projectile pool. |
| `03:A56D` | `97 DA 00` | encoded | `00:DA97` | `03:A56C` | Type 1 slot for the linked jump effect. |
| `03:A596` | `D4 E2 08` | encoded | `08:E2D4` | `03:A595` | Copy the parent's integer X and Y as words. |
| `03:A60B` | `97 DA 00` | encoded | `00:DA97` | `03:A60A` | Allocate an ordinary auxiliary effect. |
| `03:C710` | `16 C7` | `03` | `03:C716` | `03:C70D` | Set the wait byte. |
| `03:C712` | `3E C7` | `03` | `03:C73E` | `03:C70D` | Active phase. |
| `03:C714` | `92 C5` | `03` | `03:C592` | `03:C70D` | Cleanup. |
| `03:C743` | `4E C2` | `03` | `03:C24E` | `03:C740` | Shared preparation. |
| `03:C745` | `49 C7` | `03` | `03:C749` | `03:C740` | Child hold. |
| `03:C747` | `88 C7` | `03` | `03:C788` | `03:C740` | Exit sequence. |
| `03:C752` | `81 C4` | `03` | `03:C481` | `03:C74B` | Shared entry. |
| `03:C754` | `DF C4` | `03` | `03:C4DF` | `03:C74B` | Initialize display controls. |
| `03:C756` | `F5 C4` | `03` | `03:C4F5` | `03:C74B` | Delay setup. |
| `03:C758` | `5E C7` | `03` | `03:C75E` | `03:C74B` | Hold without scanner increment. |
| `03:C75A` | `33 C5` | `03` | `03:C533` | `03:C74B` | Shared controls reset. |
| `03:C75C` | `6E C7` | `03` | `03:C76E` | `03:C74B` | Clear the wait. |
| `03:DF46` | `4E DF` | `03` | `03:DF4E` | `03:DF43` | Parameter zero. |
| `03:DF48` | `CE DF` | `03` | `03:DFCE` | `03:DF43` | Parameter two. |
| `03:DF4A` | `19 E0` | `03` | `03:E019` | `03:DF43` | Parameter four, not generated by this actor's reviewed records. |
| `03:DF4C` | `A8 E0` | `03` | `03:E0A8` | `03:DF43` | Parameter six with an owner pointer. |
| `03:E0AD` | `B3 E0` | `03` | `03:E0B3` | `03:E0AA` | Prepare. |
| `03:E0AF` | `45 E1` | `03` | `03:E145` | `03:E0AA` | Move. |
| `03:E0B1` | `A5 E1` | `03` | `03:E1A5` | `03:E0AA` | Release owner. |
| `03:E0B8` | `BE E0` | `03` | `03:E0BE` | `03:E0B5` | Initialize. |
| `03:E0BA` | `10 E1` | `03` | `03:E110` | `03:E0B5` | Fade. |
| `03:E0BC` | `33 E1` | `03` | `03:E133` | `03:E0B5` | Delay. |
| `03:E15B` | `F0 E1` | `03` | `03:E1F0` | `03:E15A` | Integrate X. |
| `03:E15E` | `BA E1` | `03` | `03:E1BA` | `03:E15D` | Refresh transformed coordinates. |
| `03:E1B7` | `67 DB 00` | encoded | `00:DB67` | `03:E1B6` | Projectile retirement. |
| `80:FBF4` | `59 FD` | `80` | `80:FD59` | `00:D225` | ID $33 in the ROM mirror of the bank zero table. |
| `80:FD5A` | `84 9E 03` | encoded | `03:9E84` | `80:FD59` | Type 3 ID $33 long call. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:D1BA

Enemy projectile dispatch for the special child.

```asm
; Source    M   X   Instruction       Interpretation
00:D1BA   8   8   LDA $0A           ; The slot pass from $00:D15A uses $1318 through $14D8 at stride $40.
00:D1BC   8   8   ASL A             ; Double the projectile ID.
00:D1BD   8   8   TAX
00:D1BE   8   8   JMP ($FA37,X)     ; Program-bank word $FA37 + $2A selects the ID $15 bridge.
```

### 00:D221

Identify the type 3 entry after the ordinary slot snapshot.

```asm
; Source    M   X   Instruction       Interpretation
00:D221   8   8   LDA $0A           ; Read slot +$0A with the index width set to eight by the slot pass.
00:D223   8   8   ASL A             ; Double ID $33 to $66.
00:D224   8   8   TAX
00:D225   8   8   JMP ($FB8E,X)     ; Program-bank table $FB8E + $66 gives $FBF4. Its $FD59 word is also visible in the inventory mirror at $80:FBF4.
```

### 00:FB01

Enemy projectile ID $15 bridge.

```asm
; Source    M   X   Instruction       Interpretation
00:FB01   8   8   JSL $03DF41       ; Enter the child controller with its own direct page.
00:FB05   8   8   RTS
```

### 00:FDA9

Type 3 ID $43 bridge for the requested introduction child.

```asm
; Source    M   X   Instruction       Interpretation
00:FDA9   8   8   JSL $03C70B       ; Enter the child's bank $03 controller.
00:FDAD   8   8   RTS
```

### 03:9E84

Select one of three main states.

```asm
; Source    M   X   Instruction       Interpretation
03:9E84   8   8   LDX $01           ; Read the primary byte offset.
03:9E86   8   8   JMP ($9E89,X)     ; Select introduction, active fight or delayed teardown.
```

### 03:9E8F

Reassert the pause gate throughout the introduction.

```asm
; Source    M   X   Instruction       Interpretation
03:9E8F   8   8   LDA #$7F
03:9E91   8   8   STA $1F4F         ; Write $7F to the gate checked by $00:9F3E.
03:9E94   8   8   LDX $02
03:9E96   8   8   JMP ($9E99,X)     ; Dispatch one of five introduction phases using +$02.
```

### 03:9EA3

Save the vertical requests and lock the room.

```asm
; Source    M   X   Instruction       Interpretation
03:9EA3   8   8   LDA $03
03:9EA5   8   8   BNE $03:9EDB      ; Subsequent calls test camera X.
03:9EA7   8   8   JSL $08DCDD       ; Enter the player-control setup.
03:9EAB   8   8   JSL $08DF21       ; Reset player and projectile state. The helper restores D and byte widths.
03:9EAF   8   8   REP #$20
03:9EB1  16   8   LDA $1E78
03:9EB4  16   8   STA $7FCD94       ; Save the previous requested minimum Y in bank $7F.
03:9EB8  16   8   LDA $1E7E
03:9EBB  16   8   STA $7FCD96       ; Save the previous requested maximum Y separately.
03:9EBF  16   8   LDA #$1600
03:9EC2  16   8   STA $1E6E         ; Request minimum X=$1600.
03:9EC5  16   8   STA $1E70         ; Maximum X matches it.
03:9EC8  16   8   LDA #$0510
03:9ECB  16   8   STA $1E78         ; Request minimum Y=$0510.
03:9ECE  16   8   STA $1E7E         ; Maximum Y matches it.
03:9ED1  16   8   SEP #$20
03:9ED3   8   8   LDA #$01
03:9ED5   8   8   STA $1F45         ; Set the secondary control byte.
03:9ED8   8   8   STA $03           ; Record that setup ran.
03:9EDA   8   8   RTL
```

### 03:9EDB

Wait for camera X to reach the lock.

```asm
; Source    M   X   Instruction       Interpretation
03:9EDB   8   8   REP #$20
03:9EDD  16   8   LDA $1E5D
03:9EE0  16   8   CMP #$1600
03:9EE3  16   8   SEP #$20
03:9EE5   8   8   BCC $03:9EF1      ; Carry clear means camera X is below $1600.
03:9EE7   8   8   LDA #$1E
03:9EE9   8   8   STA $3E           ; Arm a 30-call delay even if the camera has passed the threshold.
03:9EEB   8   8   LDA #$02
03:9EED   8   8   STA $02           ; Select initialization.
03:9EEF   8   8   STZ $03           ; Reset step.
03:9EF1   8   8   RTL
```

### 03:9EF2

Initialize combat data after the countdown.

```asm
; Source    M   X   Instruction       Interpretation
03:9EF2   8   8   DEC $3E
03:9EF4   8   8   BNE $03:9F22      ; Wait while +$3E remains nonzero.
03:9EF6   8   8   JSL $00DA22       ; Common initialization uses 2*(ID-1) at $06:A34D, giving $06:A3B1 for ID $33.
03:9EFA   8   8   STZ $01           ; Undo the standard main state two to continue the introduction.
03:9EFC   8   8   LDA $11
03:9EFE   8   8   STA $33           ; Keep the initial attribute mask.
03:9F00   8   8   LDA #$04
03:9F02   8   8   STA $12           ; Set +$12 to four.
03:9F04   8   8   STZ $2F           ; Clear +$2F.
03:9F06   8   8   LDA #$20
03:9F08   8   8   STA $27           ; Set 32 HP.
03:9F0A   8   8   LDA #$04
03:9F0C   8   8   STA $26           ; Set contact damage four.
03:9F0E   8   8   LDA #$16
03:9F10   8   8   STA $28           ; Choose resistance row $16.
03:9F12   8   8   STZ $37           ; Clear the hit countdown.
03:9F14   8   8   STZ $38           ; Clear the outstanding projectile flag.
03:9F16   8   8   LDA #$00
03:9F18   8   8   JSL $08C690       ; Initialize script zero.
03:9F1C   8   8   LDA #$04
03:9F1E   8   8   STA $02           ; Enter the window sequence.
03:9F20   8   8   STZ $03           ; Clear its step.
03:9F22   8   8   RTL
```

### 03:9F23

Select an introduction window step.

```asm
; Source    M   X   Instruction       Interpretation
03:9F23   8   8   LDX $03
03:9F25   8   8   JMP ($9F28,X)     ; Three local words index setup, expansion and attenuation.
```

### 03:9F2E

Initialize window bounds and control mirrors.

```asm
; Source    M   X   Instruction       Interpretation
03:9F2E   8   8   LDA #$10
03:9F30   8   8   STA $1FA8         ; Store $10 in the main-screen window mirror.
03:9F33   8   8   STA $212E         ; Write the same value to $212E.
03:9F36   8   8   LDA #$0F
03:9F38   8   8   STA $00C8         ; Set $C8 to $0F.
03:9F3B   8   8   LDA #$01
03:9F3D   8   8   STA $1FAB         ; Mirror one in $1FAB.
03:9F40   8   8   STA $212B         ; Set $212B.
03:9F43   8   8   LDA #$00
03:9F45   8   8   STA $2128         ; Begin window two at zero.
03:9F48   8   8   LDA #$88
03:9F4A   8   8   STA $2129         ; End it at $88.
03:9F4D   8   8   LDA #$B8
03:9F4F   8   8   STA $2126         ; Start the first pair together at $B8.
03:9F52   8   8   STA $2127
03:9F55   8   8   STA $7FCD98       ; Save its left edge.
03:9F59   8   8   STA $7FCD99       ; Save its right edge.
03:9F5D   8   8   STZ $00C9
03:9F60   8   8   LDA #$10
03:9F62   8   8   STA $00CA         ; Set the operation byte to $10.
03:9F65   8   8   LDA #$0A
03:9F67   8   8   STA $00CE         ; Store $0A in $CE.
03:9F6A   8   8   LDA #$14
03:9F6C   8   8   STA $3C           ; Seed the three-byte cycle at offset twenty.
03:9F6E   8   8   JSR $A4E8         ; Update control bytes.
03:9F71   8   8   LDA #$79
03:9F73   8   8   JSL $00851E       ; Submit a system command.
03:9F77   8   8   LDA #$02
03:9F79   8   8   STA $03           ; Select expansion.
03:9F7B   8   8   RTL
```

### 03:9F7C

Expand only on odd logic ticks.

```asm
; Source    M   X   Instruction       Interpretation
03:9F7C   8   8   LDA $09CC
03:9F7F   8   8   LSR A
03:9F80   8   8   BCC $03:9FA7      ; Skip even $09CC values.
03:9F82   8   8   JSR $A4E8         ; Advance the component cycle.
03:9F85   8   8   LDA $7FCD98
03:9F89   8   8   DEC A
03:9F8A   8   8   STA $7FCD98       ; Decrement the left edge.
03:9F8E   8   8   STA $2126         ; Publish the left edge.
03:9F91   8   8   LDA $7FCD99
03:9F95   8   8   INC A
03:9F96   8   8   STA $7FCD99       ; Increment the right edge.
03:9F9A   8   8   STA $2127         ; Publish the right edge.
03:9F9D   8   8   CMP #$E0
03:9F9F   8   8   BNE $03:9FA7      ; Stop at $E0 after forty admitted ticks. The left edge then equals $90.
03:9FA1   8   8   STZ $3D           ; Begin attenuation at zero.
03:9FA3   8   8   LDA #$04
03:9FA5   8   8   STA $03           ; Set step four.
03:9FA7   8   8   JML $00D859       ; Tail-call the screen eligibility and presentation service.
```

### 03:9FAB

Run 32 admitted attenuation steps.

```asm
; Source    M   X   Instruction       Interpretation
03:9FAB   8   8   LDA $09CC
03:9FAE   8   8   LSR A
03:9FAF   8   8   BCC $03:9FCF      ; Even logic ticks only run presentation.
03:9FB1   8   8   JSR $A4E8         ; Advance the cycle.
03:9FB4   8   8   JSR $A506         ; Apply the current subtraction.
03:9FB7   8   8   INC $3D           ; Increment after applying it.
03:9FB9   8   8   LDA $3D
03:9FBB   8   8   CMP #$20
03:9FBD   8   8   BNE $03:9FCF      ; Repeat until $20.
03:9FBF   8   8   STZ $3F           ; Clear completed scanner passes.
03:9FC1   8   8   LDA #$14
03:9FC3   8   8   STA $3C           ; Reset the cycle.
03:9FC5   8   8   LDA #$1F
03:9FC7   8   8   STA $3D           ; Initialize the next subtraction to $1F.
03:9FC9   8   8   LDA #$06
03:9FCB   8   8   STA $02           ; Select scanner-dependent introduction phase six.
03:9FCD   8   8   STZ $03           ; Reset its step.
03:9FCF   8   8   JML $00D859       ; Present the actor.
```

### 03:9FD3

Dispatch the scanner-dependent sequence.

```asm
; Source    M   X   Instruction       Interpretation
03:9FD3   8   8   LDX $03
03:9FD5   8   8   JSR ($9FDC,X)     ; Five steps use offsets zero through eight.
03:9FD8   8   8   JML $00D859       ; Every local return reaches the presentation service.
```

### 03:9FE6

Bypass the repeat sequence at scanner count zero.

```asm
; Source    M   X   Instruction       Interpretation
03:9FE6   8   8   LDA $1F59
03:9FE9   8   8   BNE $03:9FEE      ; Nonzero requests a child.
03:9FEB   8   8   JMP $A0AA         ; Zero jumps to the common phase-eight transition.
```

### 03:9FEE

Request one dynamic type 3 ID $43.

```asm
; Source    M   X   Instruction       Interpretation
03:9FEE   8   8   STZ $1F58         ; Clear the shared acknowledgment before allocation.
03:9FF1   8   8   JSL $00DAE5       ; The type 3 allocator returns M8/X16 and sets Z on success.
```

### 03:9FF5

Copy coordinates on success and advance even on failure.

```asm
; Source    M   X   Instruction       Interpretation
03:9FF5   8  16   BNE $03:A00B      ; Failed allocation skips the child writes.
03:9FF7   8  16   INC $0000,X       ; Activate the slot.
03:9FFA   8  16   LDA #$43
03:9FFC   8  16   STA $000A,X       ; Install ID $43.
03:9FFF   8  16   REP #$20
03:A001  16  16   LDA $05
03:A003  16  16   STA $0005,X       ; Copy integer X.
03:A006  16  16   LDA $08
03:A008  16  16   STA $0008,X       ; Copy integer Y. No parent link is written here.
03:A00B  16  16   SEP #$30          ; Restore byte mode on either path.
03:A00D   8   8   LDA #$02
03:A00F   8   8   STA $03           ; Select the acknowledgment test.
03:A011   8   8   RTS
```

### 03:A012

Wait only while the child marker is nonzero.

```asm
; Source    M   X   Instruction       Interpretation
03:A012   8   8   LDA $1F58
03:A015   8   8   BNE $03:A031      ; A nonzero $1F58 delays advancement.
03:A017   8   8   STZ $00C9         ; Reset control flags.
03:A01A   8   8   LDA #$10
03:A01C   8   8   STA $00CA         ; Restore the operation byte.
03:A01F   8   8   LDA #$14
03:A021   8   8   STA $3C           ; Reset component index.
03:A023   8   8   LDA #$1F
03:A025   8   8   STA $3D           ; Begin subtraction at 31.
03:A027   8   8   LDA #$79
03:A029   8   8   JSL $00851E       ; Submit the system command.
03:A02D   8   8   LDA #$04
03:A02F   8   8   STA $03           ; Select countdown step four.
03:A031   8   8   RTS
```

### 03:A032

Count through 31 to zero on odd ticks.

```asm
; Source    M   X   Instruction       Interpretation
03:A032   8   8   LDA $09CC
03:A035   8   8   LSR A
03:A036   8   8   BCC $03:A046      ; Skip even counter values.
03:A038   8   8   JSR $A4E8         ; Refresh components.
03:A03B   8   8   JSR $A506         ; Apply subtraction.
03:A03E   8   8   DEC $3D           ; Decrement the mask afterward.
03:A040   8   8   BPL $03:A046      ; Continue until the byte wraps negative.
03:A042   8   8   LDA #$06
03:A044   8   8   STA $03           ; Select the next transfer.
03:A046   8   8   RTS
```

### 03:A047

Construct an indirect source and queue a 32-byte update.

```asm
; Source    M   X   Instruction       Interpretation
03:A047   8   8   LDA $11
03:A049   8   8   AND #$0E          ; Use bits 1 through 3 of +$11.
03:A04B   8   8   ASL A
03:A04C   8   8   ASL A
03:A04D   8   8   ASL A
03:A04E   8   8   ASL A
03:A04F   8   8   TAX               ; The destination offset is that masked byte shifted left four.
03:A050   8   8   LDA $3F
03:A052   8   8   STA $0002         ; Save the zero-based pass before changing D.
03:A055   8   8   PHD
03:A056   8   8   PEA $0000
03:A059   8   8   PLD               ; Use direct page zero for scratch.
03:A05A   8   8   LDA #$00
03:A05C   8   8   STA $10
03:A05E   8   8   LDA #$BD
03:A060   8   8   STA $11           ; The indirect source low word is $BD00.
03:A062   8   8   LDA #$05
03:A064   8   8   STA $12           ; Its bank is $05.
03:A066   8   8   LDA #$20
03:A068   8   8   STA $00           ; Set byte count $20.
03:A06A   8   8   LDY $02
03:A06C   8   8   INY               ; Index the selector table with pass plus one.
03:A06D   8   8   LDA $CEC4,Y       ; DB=$06 supplies offsets $40, $60 and $80 for the first three passes.
03:A070   8   8   TAY
03:A071   8   8   LDA [$10],Y       ; Read via the constructed long pointer and byte Y.
03:A073   8   8   STA $0400,X       ; Write to the low-memory staging area at $0400+X.
03:A076   8   8   INY
03:A077   8   8   INX
03:A078   8   8   DEC $00
03:A07A   8   8   BNE $03:A071      ; Copy exactly 32 bytes.
03:A07C   8   8   INC $00A1         ; Signal the update.
03:A07F   8   8   PLD               ; Restore the actor direct page.
03:A080   8   8   LDA #$14
03:A082   8   8   STA $3C           ; Reset the cycle.
03:A084   8   8   STZ $3D           ; Clear subtraction.
03:A086   8   8   LDA #$08
03:A088   8   8   STA $03           ; Enter step eight.
03:A08A   8   8   RTS
```

### 03:A08B

Repeat according to the live scanner count.

```asm
; Source    M   X   Instruction       Interpretation
03:A08B   8   8   LDA $09CC
03:A08E   8   8   LSR A
03:A08F   8   8   BCC $03:A0AE      ; Skip even logic ticks.
03:A091   8   8   JSR $A4E8         ; Refresh components.
03:A094   8   8   JSR $A506         ; Apply the subtraction.
03:A097   8   8   INC $3D           ; Increment afterward.
03:A099   8   8   LDA $3D
03:A09B   8   8   CMP #$20
03:A09D   8   8   BNE $03:A0AE      ; Wait for $20.
03:A09F   8   8   INC $3F           ; Count one completed pass.
03:A0A1   8   8   STZ $03           ; Default to another child request.
03:A0A3   8   8   LDA $3F
03:A0A5   8   8   CMP $1F59         ; Compare against the current shared count, not a saved limit.
03:A0A8   8   8   BNE $03:A0AE      ; Repeat unless equal.
03:A0AA   8   8   LDA #$08
03:A0AC   8   8   STA $02           ; Enter phase eight, also reached directly when count is zero.
03:A0AE   8   8   RTS
```

### 03:A0AF

Restore screen controls and begin the fight.

```asm
; Source    M   X   Instruction       Interpretation
03:A0AF   8   8   STZ $00C8         ; Clear $C8.
03:A0B2   8   8   STZ $212E         ; Disable the window mask.
03:A0B5   8   8   STZ $1FA8         ; Clear its mirror.
03:A0B8   8   8   STZ $212B         ; Clear the window setting.
03:A0BB   8   8   STZ $1FAB         ; Clear its mirror.
03:A0BE   8   8   LDA #$00
03:A0C0   8   8   STA $2126         ; Reset both low window edges to zero.
03:A0C3   8   8   STA $2128
03:A0C6   8   8   DEC A
03:A0C7   8   8   STA $2127         ; Reset both high edges to $FF.
03:A0CA   8   8   STA $2129
03:A0CD   8   8   STZ $00C9         ; Clear the five control bytes through $CD.
03:A0D0   8   8   STZ $00CA
03:A0D3   8   8   STZ $00CB
03:A0D6   8   8   STZ $00CC
03:A0D9   8   8   STZ $00CD
03:A0DC   8   8   JSL $08DD02       ; Release the introduction player controls.
03:A0E0   8   8   STZ $1F45         ; Clear the secondary control byte.
03:A0E3   8   8   STZ $1F4F         ; Reopen the pause gate.
03:A0E6   8   8   LDA #$02
03:A0E8   8   8   STA $01           ; Main state two begins combat.
03:A0EA   8   8   STZ $02           ; Clear action.
03:A0EC   8   8   STZ $03           ; Clear step.
03:A0EE   8   8   JML $00D859       ; Tail-call presentation.
```

### 03:A0F2

Run the selected combat action before the two contact services.

```asm
; Source    M   X   Instruction       Interpretation
03:A0F2   8   8   LDA $33
03:A0F4   8   8   TSB $11           ; Merge saved attributes back into +$11.
03:A0F6   8   8   LDX $02
03:A0F8   8   8   JSR ($A13F,X)     ; Call one of five actions.
03:A0FB   8   8   JSL $08D752       ; Check player contact.
03:A0FF   8   8   JSL $08D79A       ; Scan eligible attack slots and use the returned flags.
03:A103   8   8   BEQ $03:A115      ; Zero skips the new hit response.
03:A105   8   8   BMI $03:A130      ; Negative selects delayed destruction.
03:A107   8   8   LDA #$21
03:A109   8   8   JSL $00851E       ; Submit a system command.
03:A10D   8   8   LDA #$1E
03:A10F   8   8   STA $37           ; Reload 30 on a positive result.
03:A111   8   8   LDA #$05
03:A113   8   8   STA $28           ; Select resistance row five.
03:A115   8   8   LDA $37
03:A117   8   8   BEQ $03:A12C      ; A zero timer skips the status mask.
03:A119   8   8   DEC $37           ; Decrement on the hit call too, leaving 29.
03:A11B   8   8   BNE $03:A121      ; Nonzero retains row five.
03:A11D   8   8   LDA #$16
03:A11F   8   8   STA $28           ; Restore row $16 at zero.
03:A121   8   8   LDA $09CC
03:A124   8   8   LSR A
03:A125   8   8   LSR A
03:A126   8   8   BCC $03:A12C      ; Test bit one of $09CC, including on expiry.
03:A128   8   8   LDA #$0E
03:A12A   8   8   TRB $11           ; Clear bits one through three of the actor attributes when set.
03:A12C   8   8   JML $00D859       ; Finish through the presentation service.
```

### 03:A130

Schedule the defeat sequence.

```asm
; Source    M   X   Instruction       Interpretation
03:A130   8   8   LDA #$21
03:A132   8   8   JSL $00851E       ; Submit the system command.
03:A136   8   8   LDA #$04
03:A138   8   8   STA $01           ; Set primary state four.
03:A13A   8   8   STZ $02           ; Clear phase.
03:A13C   8   8   STZ $03           ; Clear step.
03:A13E   8   8   RTL
```

### 03:A149

Reset the standing box and choose an action from the scanner count.

```asm
; Source    M   X   Instruction       Interpretation
03:A149   8   8   REP #$20
03:A14B  16   8   LDA #$CE26
03:A14E  16   8   STA $20           ; Install descriptor $CE26.
03:A150  16   8   SEP #$20
03:A152   8   8   LDA $1F59         ; Read the shared count.
03:A155   8   8   ASL A             ; Double it for the four-word table.
03:A156   8   8   TAX
03:A157   8   8   JSR ($A15F,X)     ; Select the corresponding decision helper.
03:A15A   8   8   STX $02           ; Store the returned even offset as the new action.
03:A15C   8   8   STZ $03           ; Clear step.
03:A15E   8   8   RTS
```

### 03:A167

Counts zero and one share the same action thresholds.

```asm
; Source    M   X   Instruction       Interpretation
03:A167   8   8   JSL $08CB42       ; Draw one random byte.
03:A16B   8   8   AND #$0F          ; Keep its low nibble.
03:A16D   8   8   LDX #$06
03:A16F   8   8   CMP #$0A
03:A171   8   8   BCC $03:A175      ; Values 0..9 keep action six. Values 10..15 select two.
03:A173   8   8   LDX #$02
03:A175   8   8   RTS
```

### 03:A176

Count two admits the plain jump.

```asm
; Source    M   X   Instruction       Interpretation
03:A176   8   8   JSL $08CB42       ; Draw the low nibble.
03:A17A   8   8   AND #$0F
03:A17C   8   8   LDX #$04
03:A17E   8   8   CMP #$06
03:A180   8   8   BCC $03:A18A      ; Values 0..5 select four.
03:A182   8   8   LDX #$06
03:A184   8   8   CMP #$0D
03:A186   8   8   BCC $03:A18A      ; Values 6..12 select six. Values 13..15 select two.
03:A188   8   8   LDX #$02
03:A18A   8   8   RTS
```

### 03:A18B

Count three adds the special projectile.

```asm
; Source    M   X   Instruction       Interpretation
03:A18B   8   8   JSL $08CB42       ; Draw the low nibble.
03:A18F   8   8   AND #$0F
03:A191   8   8   LDX #$08
03:A193   8   8   CMP #$04
03:A195   8   8   BCC $03:A15A      ; Values 0..3 branch to the common store with X=8.
03:A197   8   8   LDX #$04
03:A199   8   8   CMP #$08
03:A19B   8   8   BCC $03:A15A      ; Values 4..7 select four.
03:A19D   8   8   LDX #$06
03:A19F   8   8   CMP #$0D
03:A1A1   8   8   BCC $03:A15A      ; Values 8..12 select six. These three branches enter the store before the inner RTS returns to it again.
03:A1A3   8   8   LDX #$02          ; Values 13..15 return X=2 normally.
03:A1A5   8   8   RTS
```

### 03:A1A6

Ground volley substeps.

```asm
; Source    M   X   Instruction       Interpretation
03:A1A6   8   8   LDX $03
03:A1A8   8   8   JMP ($A1AB,X)     ; Four word entries. Step two bypasses the initial count draw.
```

### 03:A1B3

Choose the number of ground attacks.

```asm
; Source    M   X   Instruction       Interpretation
03:A1B3   8   8   JSL $08CB42       ; Draw a random byte.
03:A1B7   8   8   AND #$07          ; Mask to eight possible indices.
03:A1B9   8   8   TAX
03:A1BA   8   8   LDA $CE70,X       ; DB=$06 table values are 2,3,4,4,3,2,2,3.
03:A1BD   8   8   STA $34           ; Store the remaining cycle count.
```

### 03:A1BF

Face the player and select the firing variant.

```asm
; Source    M   X   Instruction       Interpretation
03:A1BF   8   8   JSL $0481A8       ; Update +$11 bit 6 by comparing player and actor X.
03:A1C3   8   8   LDA #$01
03:A1C5   8   8   STA $36           ; Default +$36 to one.
03:A1C7   8   8   LDX #$08
03:A1C9   8   8   LDA $1F59
03:A1CC   8   8   BEQ $03:A1E0      ; Count zero forces script eight without a second draw.
03:A1CE   8   8   JSL $08CB42       ; Otherwise draw a nibble.
03:A1D2   8   8   STZ $36           ; Start with variant zero.
03:A1D4   8   8   LDX #$07
03:A1D6   8   8   AND #$0F
03:A1D8   8   8   CMP #$09
03:A1DA   8   8   BCS $03:A1E0      ; Values 9..15 keep script seven.
03:A1DC   8   8   INC $36           ; Values 0..8 use variant one and script eight.
03:A1DE   8   8   LDX #$08
03:A1E0   8   8   TXA
03:A1E1   8   8   JSL $08C690       ; Start the selected script.
03:A1E5   8   8   LDA #$14
03:A1E7   8   8   STA $35           ; Seed a 20-call inter-attack delay.
03:A1E9   8   8   LDA #$04
03:A1EB   8   8   STA $03           ; Advance to step four.
03:A1ED   8   8   RTS
```

### 03:A1EE

Branch on the current script marker.

```asm
; Source    M   X   Instruction       Interpretation
03:A1EE   8   8   JSL $08C673       ; Advance the animation.
03:A1F2   8   8   LDA $0F
03:A1F4   8   8   BMI $03:A214      ; Negative moves to cooldown.
03:A1F6   8   8   BEQ $03:A218      ; Zero returns without firing.
03:A1F8   8   8   LDA #$77
03:A1FA   8   8   JSL $00851E       ; Positive issues a system command.
03:A1FE   8   8   LDX #$18
03:A200   8   8   LDA $36
03:A202   8   8   BEQ $03:A206      ; Select auxiliary offset $18 or $1C by variant.
03:A204   8   8   LDX #$1C
03:A206   8   8   JSR $A5EA         ; Request the auxiliary effect.
03:A209   8   8   LDA #$00
03:A20B   8   8   LDX $36
03:A20D   8   8   BEQ $03:A211      ; Choose projectile record byte offset zero or six.
03:A20F   8   8   LDA #$06
03:A211   8   8   JMP $A519         ; Tail-call the normal projectile constructor.
```

### 03:A214

Enter the volley delay.

```asm
; Source    M   X   Instruction       Interpretation
03:A214   8   8   LDA #$06
03:A216   8   8   STA $03           ; Set step six for a negative marker. A zero marker enters directly at RTS.
03:A218   8   8   RTS
```

### 03:A219

Count down while facing the player.

```asm
; Source    M   X   Instruction       Interpretation
03:A219   8   8   JSL $0481A8       ; Refresh facing.
03:A21D   8   8   DEC $35           ; Count one delay call.
03:A21F   8   8   BNE $03:A22F      ; Before expiry check the special override.
03:A221   8   8   DEC $34           ; Expiry decrements the volley counter.
03:A223   8   8   BNE $03:A22A      ; Remaining volleys go back to step two.
03:A225   8   8   STZ $02           ; Otherwise return to action selection.
03:A227   8   8   STZ $03           ; Clear step.
03:A229   8   8   RTS
```

### 03:A22A

Repeat without resampling the volley length.

```asm
; Source    M   X   Instruction       Interpretation
03:A22A   8   8   LDA #$02
03:A22C   8   8   STA $03           ; Set step two.
03:A22E   8   8   RTS
```

### 03:A22F

Allow an early special attack during the delay.

```asm
; Source    M   X   Instruction       Interpretation
03:A22F   8   8   LDA $1F59
03:A232   8   8   CMP #$03
03:A234   8   8   BCC $03:A245      ; Count below three suppresses the override.
03:A236   8   8   LDA $38
03:A238   8   8   BNE $03:A245      ; An existing special also suppresses it.
03:A23A   8   8   LDA $0A33
03:A23D   8   8   BEQ $03:A245      ; Require a nonzero Buster charge display level at $0A33.
03:A23F   8   8   LDA #$08
03:A241   8   8   STA $02           ; Switch directly to action eight.
03:A243   8   8   STZ $03           ; Reset its step.
03:A245   8   8   RTS
```

### 03:A246

Plain jump handler.

```asm
; Source    M   X   Instruction       Interpretation
03:A246   8   8   LDX $03
03:A248   8   8   JMP ($A24B,X)     ; Five entries include shared windup, launch and recovery.
```

### 03:A255

Common jump preparation.

```asm
; Source    M   X   Instruction       Interpretation
03:A255   8   8   JSL $0481A8       ; Face the player.
03:A259   8   8   LDA #$01
03:A25B   8   8   JSL $08C690       ; Select the windup script.
03:A25F   8   8   LDA #$02
03:A261   8   8   STA $03           ; Enter step two.
03:A263   8   8   RTS
```

### 03:A264

Apply the action-specific 8.8 launch values.

```asm
; Source    M   X   Instruction       Interpretation
03:A264   8   8   JSL $08C673       ; Advance windup.
03:A268   8   8   LDA $0F
03:A26A   8   8   BPL $03:A263      ; Wait for marker bit 7.
03:A26C   8   8   REP #$10          ; Use word index registers for the speeds.
03:A26E   8  16   LDX #$0300
03:A271   8  16   LDY #$0580
03:A274   8  16   LDA #$40
03:A276   8  16   STA $1E           ; Set gravity $40 for action four.
03:A278   8  16   LDA $02
03:A27A   8  16   CMP #$04
03:A27C   8  16   BEQ $03:A288      ; Action four keeps horizontal magnitude $0300 and upward speed $0580.
03:A27E   8  16   LDX #$01C0
03:A281   8  16   LDY #$0600
03:A284   8  16   LDA #$30
03:A286   8  16   STA $1E           ; Action six uses $01C0, $0600 and gravity $30.
03:A288   8  16   STY $1C           ; Store upward velocity.
03:A28A   8  16   BIT $11           ; Save the facing bit in V.
03:A28C   8  16   REP #$20
03:A28E  16  16   TXA
03:A28F  16  16   BVS $03:A295      ; Keep positive X for set bit 6. Otherwise negate the word.
03:A291  16  16   EOR #$FFFF
03:A294  16  16   INC A
03:A295  16  16   STA $1A           ; Store horizontal velocity.
03:A297  16  16   LDA #$CE30
03:A29A  16  16   STA $20           ; Select descriptor $CE30.
03:A29C  16  16   SEP #$30
03:A29E   8   8   STZ $1F           ; Clear the byte above gravity.
03:A2A0   8   8   LDA #$02
03:A2A2   8   8   JSL $08C690       ; Select movement script two.
03:A2A6   8   8   LDA #$04
03:A2A8   8   8   STA $03           ; Enter step four.
03:A2AA   8   8   LDA #$1D
03:A2AC   8   8   JSL $03A569       ; Request a linked type 1 ID $10 child with parameter $1D.
03:A2B0   8   8   RTS
```

### 03:A2B1

Plain jump ascent.

```asm
; Source    M   X   Instruction       Interpretation
03:A2B1   8   8   JSL $08C673       ; Advance the script.
03:A2B5   8   8   JSL $00D98D       ; Apply gravity before integrating position.
03:A2B9   8   8   JSL $08CD5E       ; Resolve terrain.
03:A2BD   8   8   LDA $1D
03:A2BF   8   8   BPL $03:A307      ; Keep this step while the velocity high byte is nonnegative.
03:A2C1   8   8   LDA #$03
03:A2C3   8   8   JSL $08C690       ; Select script three on descent.
03:A2C7   8   8   REP #$20
03:A2C9  16   8   LDA #$CE3A
03:A2CC  16   8   STA $20           ; Use descriptor $CE3A.
03:A2CE  16   8   SEP #$20
03:A2D0   8   8   LDA #$06
03:A2D2   8   8   STA $03           ; Advance to landing step six.
03:A2D4   8   8   JSL $03A59C       ; Signal the linked child.
03:A2D8   8   8   RTS
```

### 03:A2D9

Plain jump landing.

```asm
; Source    M   X   Instruction       Interpretation
03:A2D9   8   8   JSL $08C673       ; Advance animation.
03:A2DD   8   8   JSL $00D98D       ; Advance motion.
03:A2E1   8   8   JSL $08CD5E       ; Resolve terrain.
03:A2E5   8   8   LDA $2B
03:A2E7   8   8   BIT #$04
03:A2E9   8   8   BEQ $03:A307      ; Require contact bit two.
03:A2EB   8   8   LDA #$04
03:A2ED   8   8   JSL $08C690       ; Start script four.
03:A2F1   8   8   LDA #$33
03:A2F3   8   8   JSL $00851E       ; Submit a system command.
03:A2F7   8   8   JSR $A5BA         ; Request six landing effects.
03:A2FA   8   8   REP #$20
03:A2FC  16   8   LDA #$CE26
03:A2FF  16   8   STA $20           ; Restore $CE26.
03:A301  16   8   SEP #$20
03:A303   8   8   LDA #$08
03:A305   8   8   STA $03           ; Select recovery step eight.
03:A307   8   8   RTS
```

### 03:A308

Both jump variants normally proceed to the ground volley.

```asm
; Source    M   X   Instruction       Interpretation
03:A308   8   8   JSL $08C673       ; Advance the recovery script.
03:A30C   8   8   LDA $0F
03:A30E   8   8   BPL $03:A32C      ; Wait for its sign marker.
03:A310   8   8   JSL $0481A8       ; Face the player.
03:A314   8   8   LDA #$02
03:A316   8   8   LDX $1F59
03:A319   8   8   CPX #$03
03:A31B   8   8   BCC $03:A328      ; Count below three keeps action two.
03:A31D   8   8   LDX $38
03:A31F   8   8   BNE $03:A328      ; A live special keeps action two.
03:A321   8   8   LDX $0A33
03:A324   8   8   BEQ $03:A328      ; A zero display level at player +$5B keeps action two.
03:A326   8   8   LDA #$08          ; Otherwise choose eight.
03:A328   8   8   STA $02           ; Publish next action.
03:A32A   8   8   STZ $03           ; Clear step.
03:A32C   8   8   RTS
```

### 03:A32D

Jump with an airborne volley.

```asm
; Source    M   X   Instruction       Interpretation
03:A32D   8   8   LDX $03
03:A32F   8   8   JMP ($A332,X)     ; Six entries share windup, launch and recovery with action four.
```

### 03:A33E

Alternate ascent.

```asm
; Source    M   X   Instruction       Interpretation
03:A33E   8   8   JSL $08C673       ; Advance script.
03:A342   8   8   JSL $00D98D       ; Advance motion.
03:A346   8   8   JSL $08CD5E       ; Resolve terrain.
03:A34A   8   8   LDA $1D
03:A34C   8   8   BPL $03:A361      ; Continue until upward velocity becomes negative.
03:A34E   8   8   LDA #$05
03:A350   8   8   JSL $08C690       ; Start script five.
03:A354   8   8   REP #$20
03:A356  16   8   LDA #$CE44
03:A359  16   8   STA $20           ; Install $CE44.
03:A35B  16   8   SEP #$20
03:A35D   8   8   LDA #$06
03:A35F   8   8   STA $03           ; Enter the airborne firing step.
03:A361   8   8   RTS
```

### 03:A362

Hold position for the airborne volley.

```asm
; Source    M   X   Instruction       Interpretation
03:A362   8   8   JSL $08C673       ; Advance the script without calling the motion helper here.
03:A366   8   8   LDA $0F
03:A368   8   8   BMI $03:A381      ; Negative resumes descent.
03:A36A   8   8   BEQ $03:A361      ; Zero waits.
03:A36C   8   8   LDA #$76
03:A36E   8   8   JSL $00851E       ; Positive submits a system command.
03:A372   8   8   LDX #$20
03:A374   8   8   JSR $A5EA         ; Request an effect at table offset $20.
03:A377   8   8   LDX #$24
03:A379   8   8   JSR $A5EA         ; Request another at $24.
03:A37C   8   8   LDA #$0C
03:A37E   8   8   JMP $A519         ; Construct the projectile at record offset twelve.
```

### 03:A381

Leave the firing hold.

```asm
; Source    M   X   Instruction       Interpretation
03:A381   8   8   LDA #$03
03:A383   8   8   JSL $08C690       ; Set script three.
03:A387   8   8   REP #$20
03:A389  16   8   LDA #$CE3A
03:A38C  16   8   STA $20           ; Restore $CE3A.
03:A38E  16   8   SEP #$20
03:A390   8   8   LDA #$08
03:A392   8   8   STA $03           ; Select landing step eight.
03:A394   8   8   JSL $03A59C       ; Signal the jump child.
03:A398   8   8   RTS
```

### 03:A399

Alternate landing.

```asm
; Source    M   X   Instruction       Interpretation
03:A399   8   8   JSL $08C673       ; Advance script.
03:A39D   8   8   JSL $00D98D       ; Integrate the retained velocity.
03:A3A1   8   8   JSL $08CD5E       ; Resolve terrain.
03:A3A5   8   8   LDA $2B
03:A3A7   8   8   BIT #$04
03:A3A9   8   8   BEQ $03:A3C7      ; Require contact bit two.
03:A3AB   8   8   LDA #$04
03:A3AD   8   8   JSL $08C690       ; Select script four.
03:A3B1   8   8   JSR $A5BA         ; Request the landing effects.
03:A3B4   8   8   LDA #$33
03:A3B6   8   8   JSL $00851E       ; Submit a system command.
03:A3BA   8   8   REP #$20
03:A3BC  16   8   LDA #$CE26
03:A3BF  16   8   STA $20           ; Restore $CE26.
03:A3C1  16   8   SEP #$20
03:A3C3   8   8   LDA #$0A
03:A3C5   8   8   STA $03           ; Select recovery step ten.
03:A3C7   8   8   RTS
```

### 03:A3C8

Special action dispatch.

```asm
; Source    M   X   Instruction       Interpretation
03:A3C8   8   8   LDX $03
03:A3CA   8   8   JMP ($A3CD,X)     ; Select admission or animation processing.
```

### 03:A3D1

Check the outstanding flag and left-facing clearance.

```asm
; Source    M   X   Instruction       Interpretation
03:A3D1   8   8   LDA $38
03:A3D3   8   8   BNE $03:A3FA      ; Reject a pending special immediately.
03:A3D5   8   8   REP #$20
03:A3D7  16   8   LDA $05
03:A3D9  16   8   SEC
03:A3DA  16   8   SBC $1E5D         ; Compute actor X minus camera X modulo 65536.
03:A3DD  16   8   BIT $10           ; Word BIT maps +$11 bit 6 into V.
03:A3DF  16   8   BVS $03:A3E8      ; Set V chooses the right-facing test.
03:A3E1  16   8   CMP #$0030
03:A3E4  16   8   BCC $03:A3FA      ; Clear V requires unsigned relative X at least $30.
03:A3E6  16   8   BRA $03:A3ED      ; Enter setup on acceptance.
```

### 03:A3E8

Right-facing clearance and setup.

```asm
; Source    M   X   Instruction       Interpretation
03:A3E8  16   8   CMP #$00C8
03:A3EB  16   8   BCS $03:A3FA      ; Reject unsigned relative X at or above $C8.
03:A3ED  16   8   SEP #$20
03:A3EF   8   8   LDA #$09
03:A3F1   8   8   JSL $08C690       ; Select script nine.
03:A3F5   8   8   LDA #$02
03:A3F7   8   8   STA $03           ; Enter step two.
03:A3F9   8   8   RTS
```

### 03:A3FA

Reject an ineligible special.

```asm
; Source    M   X   Instruction       Interpretation
03:A3FA   8   8   SEP #$20          ; Force byte A even after a word coordinate check.
03:A3FC   8   8   STZ $02           ; Return to selection.
03:A3FE   8   8   STZ $03           ; Reset step.
03:A400   8   8   RTS
```

### 03:A401

Special marker test.

```asm
; Source    M   X   Instruction       Interpretation
03:A401   8   8   JSL $08C673       ; Advance the script.
03:A405   8   8   LDA $0F
03:A407   8   8   BEQ $03:A45A      ; Zero returns immediately.
03:A409   8   8   BPL $03:A410      ; Positive attempts a projectile allocation.
03:A40B   8   8   STZ $02           ; Negative resumes action selection.
03:A40D   8   8   STZ $03           ; Reset step.
03:A40F   8   8   RTS
```

### 03:A410

Request an enemy projectile slot.

```asm
; Source    M   X   Instruction       Interpretation
03:A410   8   8   LDA #$78
03:A412   8   8   JSL $00851E       ; Submit a system command.
03:A416   8   8   JSL $00DB1C       ; $00:DB1C scans eight $40-byte slots from $1318. Return M8/X16 with Z set on success.
```

### 03:A41A

Initialize the linked special projectile.

```asm
; Source    M   X   Instruction       Interpretation
03:A41A   8  16   BNE $03:A458      ; Failure skips all writes including the outstanding flag.
03:A41C   8  16   LDA #$01
03:A41E   8  16   STA $38           ; Set parent +$38 to one.
03:A420   8  16   INC $0000,X       ; Activate the child.
03:A423   8  16   LDA #$15
03:A425   8  16   STA $000A,X       ; Set child ID $15.
03:A428   8  16   LDA #$06
03:A42A   8  16   STA $000B,X       ; Parameter six selects the linked variant.
03:A42D   8  16   STZ $0004,X       ; Clear fractional X.
03:A430   8  16   STZ $0007,X       ; Clear fractional Y.
03:A433   8  16   LDA $11
03:A435   8  16   AND #$40
03:A437   8  16   STA $0011,X       ; Copy facing only.
03:A43A   8  16   BIT $11
03:A43C   8  16   REP #$21
03:A43E  16  16   LDA #$FFE4
03:A441  16  16   BVC $03:A446      ; Clear facing keeps -28, set facing selects +28.
03:A443  16  16   LDA #$001C
03:A446  16  16   ADC $05
03:A448  16  16   STA $0005,X       ; Write child X.
03:A44B  16  16   LDA $08
03:A44D  16  16   SEC
03:A44E  16  16   SBC #$0008
03:A451  16  16   STA $0008,X       ; Write parent Y minus eight.
03:A454  16  16   TDC
03:A455  16  16   STA $0038,X       ; Save parent D as a word in child +$38.
03:A458  16  16   SEP #$30          ; Restore byte mode on both exits.
03:A45A   8   8   RTS
```

### 03:A45B

Start the delayed defeat sequence.

```asm
; Source    M   X   Instruction       Interpretation
03:A45B   8   8   LDA $02
03:A45D   8   8   BNE $03:A470      ; Nonzero phase enters the running timer.
03:A45F   8   8   JSL $03A59C       ; Stop a linked jump effect if present.
03:A463   8   8   LDA #$3C
03:A465   8   8   STA $34           ; Start sixty calls.
03:A467   8   8   LDA #$07
03:A469   8   8   STA $35           ; Set inner timer seven.
03:A46B   8   8   STA $36           ; Store seven as its reload.
03:A46D   8   8   INC $02           ; Use one as an initialized flag.
03:A46F   8   8   RTL
```

### 03:A470

Run four 60-call periods, reducing the inner reload by two.

```asm
; Source    M   X   Instruction       Interpretation
03:A470   8   8   DEC $34           ; Count down the current period.
03:A472   8   8   BNE $03:A482      ; Skip reload until expiry.
03:A474   8   8   LDA $36
03:A476   8   8   DEC A
03:A477   8   8   DEC A             ; Subtract two from seven, five, three and one.
03:A478   8   8   BMI $03:A4B4      ; The fourth expiry branches to teardown before the ordinary effect call.
03:A47A   8   8   STA $35           ; Reset the countdown.
03:A47C   8   8   STA $36           ; Save the smaller period.
03:A47E   8   8   LDA #$3C
03:A480   8   8   STA $34           ; Reload sixty.
03:A482   8   8   REP #$20
03:A484  16   8   LDA #$FFE9
03:A487  16   8   STA $0000         ; Set signed rectangle origin X to -23.
03:A48A  16   8   LDA #$FFE7
03:A48D  16   8   STA $0002         ; Set Y to -25.
03:A490  16   8   LDA #$002C
03:A493  16   8   STA $0004         ; Width 44.
03:A496  16   8   LDA #$0030
03:A499  16   8   STA $0006         ; Height 48.
03:A49C  16   8   SEP #$20
03:A49E   8   8   LDA #$03
03:A4A0   8   8   STA $0008         ; Set effect argument three.
03:A4A3   8   8   JSL $08E10B       ; Request the effect.
03:A4A7   8   8   DEC $35
03:A4A9   8   8   BMI $03:A4AF      ; Inner underflow skips this presentation call.
03:A4AB   8   8   JML $00D859       ; Run the normal presentation path otherwise.
```

### 03:A4AF

Reload the inner counter.

```asm
; Source    M   X   Instruction       Interpretation
03:A4AF   8   8   LDA $36
03:A4B1   8   8   STA $35           ; Use the current decreasing period.
03:A4B3   8   8   RTL
```

### 03:A4B4

Teardown and asymmetric requested camera release.

```asm
; Source    M   X   Instruction       Interpretation
03:A4B4   8   8   JSL $08E0F0       ; Request the terminal effect.
03:A4B8   8   8   LDA #$01
03:A4BA   8   8   JSL $08DFF5       ; Pass one to the secondary helper.
03:A4BE   8   8   LDX #$0C
03:A4C0   8   8   PHX               ; Save X across each request.
03:A4C1   8   8   LDA $CE4E,X       ; Read thirteen selectors in reverse order at DB:$CE4E.
03:A4C4   8   8   JSL $02C125       ; Request a type 1 effect through the shared helper.
03:A4C8   8   8   PLX
03:A4C9   8   8   DEX
03:A4CA   8   8   BPL $03:A4C0      ; Repeat down to index zero.
03:A4CC   8   8   REP #$20
03:A4CE  16   8   LDA #$1B00
03:A4D1  16   8   STA $1E70         ; Set requested maximum X to $1B00. Minimum X is not restored here.
03:A4D4  16   8   LDA $7FCD94       ; Reload saved minimum Y.
03:A4D8  16   8   STA $1E78         ; Restore minimum Y.
03:A4DB  16   8   LDA $7FCD96       ; Reload saved maximum Y.
03:A4DF  16   8   STA $1E7E         ; Restore maximum Y.
03:A4E2  16   8   SEP #$20
03:A4E4   8   8   JML $00DB5C       ; Clear the actor without a linked stage-row release call.
```

### 03:A4E8

Advance the seven-entry control cycle.

```asm
; Source    M   X   Instruction       Interpretation
03:A4E8   8   8   LDX $3C
03:A4EA   8   8   LDA $CE5B,X       ; Read backwards from DB:$CE5B plus the actor index.
03:A4ED   8   8   STA $00CD         ; Update the third component.
03:A4F0   8   8   DEX
03:A4F1   8   8   LDA $CE5B,X
03:A4F4   8   8   STA $00CC         ; Update the second.
03:A4F7   8   8   DEX
03:A4F8   8   8   LDA $CE5B,X
03:A4FB   8   8   STA $00CB         ; Update the first.
03:A4FE   8   8   DEX
03:A4FF   8   8   BPL $03:A503      ; Retain the index if nonnegative.
03:A501   8   8   LDX #$14          ; Otherwise wrap to twenty.
03:A503   8   8   STX $3C           ; Save the next index.
03:A505   8   8   RTS
```

### 03:A506

Apply the current control subtraction.

```asm
; Source    M   X   Instruction       Interpretation
03:A506   8   8   LDX #$02
03:A508   8   8   LDA $00CB,X
03:A50B   8   8   SEC
03:A50C   8   8   SBC $3D           ; Subtract +$3D from the current component.
03:A50E   8   8   BPL $03:A512      ; Keep nonnegative byte results, otherwise substitute zero.
03:A510   8   8   LDA #$00
03:A512   8   8   STA $00CB,X       ; Write the component back.
03:A515   8   8   DEX
03:A516   8   8   BPL $03:A508      ; Repeat through index zero.
03:A518   8   8   RTS
```

### 03:A519

Construct an ordinary projectile from a byte offset.

```asm
; Source    M   X   Instruction       Interpretation
03:A519   8   8   STA $0000         ; Save record offset zero, six or twelve.
03:A51C   8   8   STZ $0001         ; Zero the high byte for word Y.
03:A51F   8   8   JSL $00DB1C       ; Request a projectile slot. Return M8/X16.
```

### 03:A523

Expand a six-byte projectile record.

```asm
; Source    M   X   Instruction       Interpretation
03:A523   8  16   BNE $03:A566      ; Failure returns without child writes.
03:A525   8  16   INC $0000,X       ; Activate the chosen slot.
03:A528   8  16   LDA #$15
03:A52A   8  16   STA $000A,X       ; Install ID $15.
03:A52D   8  16   LDA $18
03:A52F   8  16   STA $0018,X       ; Copy +$18.
03:A532   8  16   LDA $16
03:A534   8  16   STA $0016,X       ; Copy the assembly selector.
03:A537   8  16   LDY $0000         ; Load the byte offset as word Y.
03:A53A   8  16   LDA $CE78,Y
03:A53D   8  16   STA $000B,X       ; Record byte zero becomes child subtype.
03:A540   8  16   LDA $CE79,Y
03:A543   8  16   STA $0037,X       ; Record byte one becomes child +$37.
03:A546   8  16   LDA $11
03:A548   8  16   STA $0011,X       ; Copy attributes.
03:A54B   8  16   BIT $11
03:A54D   8  16   REP #$21
03:A54F  16  16   LDA $CE7A,Y
03:A552  16  16   BVS $03:A558      ; Keep signed X for set facing and negate otherwise.
03:A554  16  16   EOR #$FFFF
03:A557  16  16   INC A
03:A558  16  16   ADC $05
03:A55A  16  16   STA $0005,X       ; Store parent-relative X.
03:A55D  16  16   LDA $CE7C,Y
03:A560  16  16   CLC
03:A561  16  16   ADC $08
03:A563  16  16   STA $0008,X       ; Add the signed Y word without mirroring.
03:A566  16  16   SEP #$30          ; Return in byte mode.
03:A568   8   8   RTS
```

### 03:A569

Request a linked type 1 effect.

```asm
; Source    M   X   Instruction       Interpretation
03:A569   8   8   STA $0000         ; Save argument $1D.
03:A56C   8   8   JSL $00DA97       ; The type 1 allocator returns M8/X16.
```

### 03:A570

Link parent and jump effect in both directions.

```asm
; Source    M   X   Instruction       Interpretation
03:A570   8  16   BNE $03:A599      ; Failure skips all writes.
03:A572   8  16   STX $3A           ; Save the new slot address in parent +$3A.
03:A574   8  16   INC $0000,X       ; Activate it.
03:A577   8  16   LDA #$10
03:A579   8  16   STA $000A,X       ; Child ID $10.
03:A57C   8  16   LDA $0000
03:A57F   8  16   STA $000B,X       ; Pass the requested parameter.
03:A582   8  16   LDA #$16
03:A584   8  16   STA $0002,X       ; Select offset $16.
03:A587   8  16   STZ $0003,X       ; Clear child step.
03:A58A   8  16   LDA $11
03:A58C   8  16   STA $0011,X       ; Copy attributes.
03:A58F   8  16   REP #$20
03:A591  16  16   TDC
03:A592  16  16   STA $000C,X       ; Store parent D in child +$0C.
03:A595  16  16   JSL $08E2D4       ; Copy integer X and Y using M16/X16.
03:A599  16  16   SEP #$30          ; Restore byte mode.
03:A59B   8   8   RTL
```

### 03:A59C

Stop a previously linked effect.

```asm
; Source    M   X   Instruction       Interpretation
03:A59C   8   8   REP #$10
03:A59E   8  16   LDX $3A           ; Read the two-byte stored slot address.
03:A5A0   8  16   BEQ $03:A5B7      ; Reject a null link.
03:A5A2   8  16   LDA $0000,X
03:A5A5   8  16   BEQ $03:A5B7      ; Skip inactive records.
03:A5A7   8  16   LDA $000A,X
03:A5AA   8  16   CMP #$10
03:A5AC   8  16   BNE $03:A5B7      ; Skip other IDs. No owner comparison is made.
03:A5AE   8  16   LDA #$01
03:A5B0   8  16   STA $0003,X       ; Set child +$03 to one.
03:A5B3   8  16   STZ $3A           ; Clear the parent's low link byte.
03:A5B5   8  16   STZ $3B           ; Clear the high byte. The early exits retain the stored value.
03:A5B7   8  16   SEP #$10          ; Return X8.
03:A5B9   8   8   RTL
```

### 03:A5BA

Request six landing effects from four-byte displacement rows.

```asm
; Source    M   X   Instruction       Interpretation
03:A5BA   8   8   LDA #$1E
03:A5BC   8   8   LDX #$10
03:A5BE   8   8   JSR $A5DB         ; Parameter $1E and displacement offset $10.
03:A5C1   8   8   LDA #$1E
03:A5C3   8   8   LDX #$14
03:A5C5   8   8   JSR $A5DB         ; Same parameter with offset $14.
03:A5C8   8   8   LDX #$00
03:A5CA   8   8   JSR $A5D9         ; Use parameter $14 at offset zero.
03:A5CD   8   8   LDX #$04
03:A5CF   8   8   JSR $A5D9         ; Offset four.
03:A5D2   8   8   LDX #$08
03:A5D4   8   8   JSR $A5D9         ; Offset eight.
03:A5D7   8   8   LDX #$0C          ; Fall through with offset twelve.
03:A5D9   8   8   LDA #$14
03:A5DB   8   8   JSR $A601         ; Allocate and initialize a type 1 child. Only the success path returns both registers wide.
```

### 03:A5DE

Landing effect continuation for successful allocations.

```asm
; Source    M   X   Instruction       Interpretation
03:A5DE  16  16   STZ $001A,X       ; Zero child X speed.
03:A5E1  16  16   LDA #$0100
03:A5E4  16  16   STA $001C,X       ; Write upward speed $0100, or $0080 from the shot-effect branch.
03:A5E7  16  16   SEP #$30          ; Restore byte widths. The failed helper allocation branches directly here.
03:A5E9   8   8   RTS
```

### 03:A5EA

Request a shot effect with caller-supplied displacement offset.

```asm
; Source    M   X   Instruction       Interpretation
03:A5EA   8   8   LDA #$1E
03:A5EC   8   8   JSR $A601         ; Call the shared constructor with parameter $1E.
```

### 03:A5EF

Shot effect continuation on allocation success.

```asm
; Source    M   X   Instruction       Interpretation
03:A5EF  16  16   BIT $10           ; Word BIT tests actor +$11 bit 6 through V.
03:A5F1  16  16   LDA #$0080
03:A5F4  16  16   BVC $03:A5F9      ; Use +$80 when clear and -$80 when set.
03:A5F6  16  16   LDA #$FF80
03:A5F9  16  16   STA $001A,X       ; Write horizontal speed.
03:A5FC  16  16   LDA #$0080
03:A5FF  16  16   BRA $03:A5E4      ; Rejoin the common Y-speed store with $0080.
```

### 03:A601

Shared auxiliary effect allocator.

```asm
; Source    M   X   Instruction       Interpretation
03:A601   8   8   STA $0000         ; Save the effect parameter.
03:A604   8   8   STX $0002         ; Save the displacement byte offset.
03:A607   8   8   STZ $0003         ; Clear its high byte.
03:A60A   8   8   JSL $00DA97       ; Request a type 1 slot, returning M8/X16.
```

### 03:A60E

Set relative positions for type 1 effects.

```asm
; Source    M   X   Instruction       Interpretation
03:A60E   8  16   BNE $03:A5E7      ; Nonzero branches to the shared byte-mode RTS. This path differs from the wide success ABI.
03:A610   8  16   INC $0000,X       ; Activate the child.
03:A613   8  16   LDA #$10
03:A615   8  16   STA $000A,X       ; Write ID $10.
03:A618   8  16   LDA $0000
03:A61B   8  16   STA $000B,X       ; Publish the saved parameter.
03:A61E   8  16   LDA #$10
03:A620   8  16   STA $0002,X       ; Select state $10.
03:A623   8  16   LDA $11
03:A625   8  16   AND #$F0
03:A627   8  16   ORA #$04
03:A629   8  16   STA $0011,X       ; Combine high attribute nibble with bit two.
03:A62C   8  16   BIT $11
03:A62E   8  16   REP #$21
03:A630  16  16   LDY $0002         ; Use the offset as a word index.
03:A633  16  16   LDA $CE9C,Y
03:A636  16  16   BVS $03:A63C      ; Mirror X only for clear facing.
03:A638  16  16   EOR #$FFFF
03:A63B  16  16   INC A
03:A63C  16  16   ADC $05
03:A63E  16  16   STA $0005,X       ; Store integer X.
03:A641  16  16   LDA $CE9E,Y
03:A644  16  16   CLC
03:A645  16  16   ADC $08
03:A647  16  16   STA $0008,X       ; Store integer Y.
03:A64A  16  16   RTS               ; Return M16/X16 to the requesting velocity setter.
```

### 03:C21D

Scanner ID $3D resets the shared count for the placed subtype.

```asm
; Source    M   X   Instruction       Interpretation
03:C21D   8   8   LDA $0B           ; Read the scanner parameter.
03:C21F   8   8   BNE $03:C226      ; A nonzero variant bypasses the reset.
03:C221   8   8   STZ $33           ; Initialize local variant zero.
03:C223   8   8   STZ $1F59         ; Stage $05 row 78 has parameter zero and can clear the same $1F59 read at $03:A152.
```

### 03:C51F

The scanner's own completed hold increments the count.

```asm
; Source    M   X   Instruction       Interpretation
03:C51F   8   8   DEC $34           ; This is the $3D hold step, distinct from the $43 hold at $03:C75E.
03:C521   8   8   BNE $03:C532      ; Return until the timer expires.
03:C523   8   8   LDA $1F59         ; Read the shared byte.
03:C526   8   8   CMP #$03
03:C528   8   8   BEQ $03:C52E      ; Skip the increment on equality with three. This is not a general clamp on arbitrary bytes.
03:C52A   8   8   INC A
03:C52B   8   8   STA $1F59         ; Write the incremented value before advancing the local step.
03:C52E   8   8   LDA #$08
03:C530   8   8   STA $03           ; Continue at step eight.
03:C532   8   8   RTS
```

### 03:C70B

Dispatch the dynamically requested intro actor.

```asm
; Source    M   X   Instruction       Interpretation
03:C70B   8   8   LDX $01
03:C70D   8   8   JMP ($C710,X)     ; Three primary states are addressed by an even byte offset.
```

### 03:C716

The child publishes the wait signal only when initialized.

```asm
; Source    M   X   Instruction       Interpretation
03:C716   8   8   JSL $00DA22       ; Load defaults for ID $43.
03:C71A   8   8   STZ $12           ; Clear +$12.
03:C71C   8   8   LDA #$01
03:C71E   8   8   STA $2F           ; Set +$2F.
03:C720   8   8   LDA #$0A
03:C722   8   8   JSL $08C690       ; Select script ten.
03:C726   8   8   LDA #$02
03:C728   8   8   STA $33           ; Store variant two.
03:C72A   8   8   STA $1F58         ; Set the shared acknowledgment byte to two.
03:C72D   8   8   LDA #$18
03:C72F   8   8   STA $36           ; Seed 24 calls.
03:C731   8   8   LDA #$07
03:C733   8   8   STA $37           ; Start the shift mask at seven.
03:C735   8   8   LDA #$02
03:C737   8   8   STA $01           ; Select the active state.
03:C739   8   8   STZ $02           ; Begin with the shared preparation phase.
03:C73B   8   8   STZ $03           ; Clear the step.
03:C73D   8   8   RTL
```

### 03:C73E

Select preparation, hold or exit for ID $43.

```asm
; Source    M   X   Instruction       Interpretation
03:C73E   8   8   LDX $02
03:C740   8   8   JMP ($C743,X)     ; The first entry is shared with the scanner, the middle entry has its own dispatch.
```

### 03:C749

The $43 hold uses a distinct countdown destination.

```asm
; Source    M   X   Instruction       Interpretation
03:C749   8   8   LDX $03
03:C74B   8   8   JSR ($C752,X)     ; Step six selects $C75E instead of the scanner's count increment. Step $0A releases the wait.
03:C74E   8   8   JML $00D859       ; Present the child after the step.
```

### 03:C75E

ID $43 does not increment the scanner result at its own timer expiry.

```asm
; Source    M   X   Instruction       Interpretation
03:C75E   8   8   JSL $08C673       ; Advance the action.
03:C762   8   8   JSR $C5FA         ; Call the shared scanner step helper.
03:C765   8   8   DEC $34           ; Count down +$34.
03:C767   8   8   BNE $03:C76D      ; Continue until zero.
03:C769   8   8   LDA #$08
03:C76B   8   8   STA $03           ; Select step eight directly without an increment of $1F59.
03:C76D   8   8   RTS
```

### 03:C76E

Release the shared child wait before final exit.

```asm
; Source    M   X   Instruction       Interpretation
03:C76E   8   8   JSL $08C673       ; Advance the script.
03:C772   8   8   LDA $0F
03:C774   8   8   BPL $03:C787      ; Wait until +$0F has bit seven set.
03:C776   8   8   STZ $1F58         ; Clear $1F58 for the parent's next test.
03:C779   8   8   LDA #$20
03:C77B   8   8   STA $36           ; Set 32 calls.
03:C77D   8   8   LDA #$03
03:C77F   8   8   STA $37           ; Seed a new shift mask of three.
03:C781   8   8   LDA #$04
03:C783   8   8   STA $02           ; Enter phase four.
03:C785   8   8   STZ $03           ; Clear the step.
03:C787   8   8   RTS
```

### 03:DF41

Separate ordinary projectile variants from the owner-linked special.

```asm
; Source    M   X   Instruction       Interpretation
03:DF41   8   8   LDX $0B           ; The child parameter already holds a byte offset.
03:DF43   8   8   JMP ($DF46,X)     ; Offsets zero and two come from the firing records. The special uses six.
```

### 03:E0A8

Subtype six dispatch.

```asm
; Source    M   X   Instruction       Interpretation
03:E0A8   8   8   LDX $01
03:E0AA   8   8   JMP ($E0AD,X)     ; Select setup, active movement or release according to +$01.
```

### 03:E0B3

Subtype six setup dispatch.

```asm
; Source    M   X   Instruction       Interpretation
03:E0B3   8   8   LDX $02
03:E0B5   8   8   JMP ($E0B8,X)     ; Three stages initialize, fade and delay before moving.
```

### 03:E0BE

Configure the linked projectile's own hit points, heading and movement.

```asm
; Source    M   X   Instruction       Interpretation
03:E0BE   8   8   LDA #$04
03:E0C0   8   8   TSB $00C1         ; Set mask bit two.
03:E0C3   8   8   LDA #$13
03:E0C5   8   8   STA $00C2         ; Set the secondary display mask.
03:E0C8   8   8   STZ $00C9         ; Reset the control byte.
03:E0CB   8   8   LDA #$84
03:E0CD   8   8   STA $00CA         ; Publish the new operation.
03:E0D0   8   8   LDA #$1F
03:E0D2   8   8   STA $00CB         ; Seed all three components to 31.
03:E0D5   8   8   STA $00CC
03:E0D8   8   8   STA $00CD
03:E0DB   8   8   STZ $3B           ; Clear the flash timer.
03:E0DD   8   8   LDA #$02
03:E0DF   8   8   STA $26           ; Set damage two.
03:E0E1   8   8   LDA #$0A
03:E0E3   8   8   STA $27           ; Set ten HP.
03:E0E5   8   8   STZ $30           ; Clear the receiver inhibit byte.
03:E0E7   8   8   STZ $28           ; Start with row zero.
03:E0E9   8   8   JSR $E1BA         ; Compute control coordinates.
03:E0EC   8   8   REP #$20
03:E0EE  16   8   LDA #$E07D
03:E0F1  16   8   STA $20           ; Install DB:$E07D.
03:E0F3  16   8   LDA #$0100
03:E0F6  16   8   LDY #$10
03:E0F8  16   8   LDX $11
03:E0FA  16   8   BNE $03:E101      ; Nonzero +$11 selects X speed +$0100 and signed increment +$10. The parent copied facing only.
03:E0FC  16   8   LDA #$FF00
03:E0FF  16   8   LDY #$F0
03:E101  16   8   STA $1A           ; The opposite branch gives -$0100.
03:E103  16   8   STZ $1C           ; Set vertical speed zero.
03:E105  16   8   STY $1F           ; Store signed horizontal acceleration in +$1F.
03:E107  16   8   SEP #$20
03:E109   8   8   STZ $1E           ; Clear +$1E.
03:E10B   8   8   LDA #$02
03:E10D   8   8   STA $02           ; Enter the fade.
03:E10F   8   8   RTL
```

### 03:E110

Advance the component countdown.

```asm
; Source    M   X   Instruction       Interpretation
03:E110   8   8   LDA $00CB
03:E113   8   8   DEC A
03:E114   8   8   STA $00CB
03:E117   8   8   STA $00CC         ; Write the updated value to the component mirrors.
03:E11A   8   8   STA $00CD
03:E11D   8   8   BNE $03:E13D      ; Nonzero rejoins the common hit check.
03:E11F   8   8   LDA #$02
03:E121   8   8   STA $00C9         ; Set the first control byte.
03:E124   8   8   LDA #$04
03:E126   8   8   STA $00CA         ; Set the operation byte.
03:E129   8   8   LDA #$1E
03:E12B   8   8   STA $3A           ; Start a 30-call delay.
03:E12D   8   8   LDA #$04
03:E12F   8   8   STA $02           ; Set step four.
03:E131   8   8   BRA $03:E13D      ; Rejoin the hit check.
```

### 03:E133

Transition to active movement.

```asm
; Source    M   X   Instruction       Interpretation
03:E133   8   8   DEC $3A           ; Count down the delay.
03:E135   8   8   BNE $03:E13D      ; Before expiry continue the common contact pass.
03:E137   8   8   LDA #$02
03:E139   8   8   STA $01           ; Main state two begins movement on the next dispatch.
03:E13B   8   8   STZ $02           ; Reset the local step.
03:E13D   8   8   LDA #$01
03:E13F   8   8   STA $0E           ; Set +$0E to one.
03:E141   8   8   JML $08D79A       ; Tail-call the incoming contact service.
```

### 03:E145

Apply the active receiver row and count down a hit flash.

```asm
; Source    M   X   Instruction       Interpretation
03:E145   8   8   LDA #$03
03:E147   8   8   STA $28           ; Select row three.
03:E149   8   8   LDA $3B
03:E14B   8   8   BEQ $03:E151      ; Zero clears the component bytes.
03:E14D   8   8   DEC $3B           ; Otherwise count down.
03:E14F   8   8   BRA $03:E15A      ; Skip the clears while counting.
```

### 03:E151

Move the child and test hit response and the first exit boundary.

```asm
; Source    M   X   Instruction       Interpretation
03:E151   8   8   STZ $00CB         ; Clear the three components.
03:E154   8   8   STZ $00CC
03:E157   8   8   STZ $00CD
03:E15A   8   8   JSR $E1F0         ; Integrate the signed X increment and velocity.
03:E15D   8   8   JSR $E1BA         ; Recompute the control coordinates after movement.
03:E160   8   8   LDA #$01
03:E162   8   8   STA $0E           ; Set +$0E.
03:E164   8   8   JSL $08D752       ; Check the player.
03:E168   8   8   JSL $08D79A       ; Check incoming attacks.
03:E16C   8   8   BMI $03:E19F      ; Negative selects the effect and retirement path.
03:E16E   8   8   BEQ $03:E17F      ; Zero goes straight to the boundary test.
03:E170   8   8   LDA #$1F
03:E172   8   8   STA $00CB         ; Positive restores the three component values to 31.
03:E175   8   8   STA $00CC
03:E178   8   8   STA $00CD
03:E17B   8   8   LDA #$04
03:E17D   8   8   STA $3B           ; Start a four-call flash.
03:E17F   8   8   BIT $11           ; Test the facing bit in byte mode.
03:E181   8   8   REP #$20
03:E183  16   8   LDA $00BD         ; Use the derived $00BD word, not the actor's world X directly.
03:E186  16   8   BVS $03:E18F      ; Set facing branches to the low threshold.
03:E188  16   8   CMP #$00F8
03:E18B  16   8   BCC $03:E19A      ; Clear facing stays active below $F8.
03:E18D  16   8   BRA $03:E194      ; Otherwise request retirement.
```

### 03:E18F

Complete the boundary check.

```asm
; Source    M   X   Instruction       Interpretation
03:E18F  16   8   CMP #$0030
03:E192  16   8   BCS $03:E19A      ; Set facing stays active at or above $30.
03:E194  16   8   SEP #$20
03:E196   8   8   LDA #$04
03:E198   8   8   STA $01           ; Otherwise select release state four.
03:E19A   8   8   SEP #$20          ; Both continuing and retiring paths restore byte A.
03:E19C   8   8   STZ $28           ; Clear the temporary receiver row.
03:E19E   8   8   RTL
```

### 03:E19F

Alternate hit-triggered release.

```asm
; Source    M   X   Instruction       Interpretation
03:E19F   8   8   JSL $08E0F0       ; Request an effect.
03:E1A3   8   8   BRA $03:E196      ; Join the main-state-four store with byte A.
```

### 03:E1A5

Return ownership to Raider Killer.

```asm
; Source    M   X   Instruction       Interpretation
03:E1A5   8   8   LDA #$04
03:E1A7   8   8   TRB $00C1         ; Remove bit two from the main mask.
03:E1AA   8   8   STZ $00C2         ; Clear the secondary mask.
03:E1AD   8   8   REP #$10
03:E1AF   8  16   LDX $38           ; Load the parent's raw address from child +$38.
03:E1B1   8  16   STZ $0038,X       ; Clear one byte at parent +$38. This routine performs no identity or generation check.
03:E1B4   8  16   SEP #$10
03:E1B6   8   8   JML $00DB67       ; Use the projectile cleanup routine.
```

### 03:E1BA

Compute camera-relative control coordinates for subtype six.

```asm
; Source    M   X   Instruction       Interpretation
03:E1BA   8   8   REP #$20
03:E1BC  16   8   LDA $05
03:E1BE  16   8   SEC
03:E1BF  16   8   SBC $1E6E         ; Subtract requested minimum X.
03:E1C2  16   8   EOR #$00FF        ; Complement only the low byte before incrementing the full word.
03:E1C5  16   8   INC A
03:E1C6  16   8   STA $0000         ; Save the result.
03:E1C9  16   8   LDA $08
03:E1CB  16   8   SEC
03:E1CC  16   8   SBC $1E78         ; Subtract requested minimum Y.
03:E1CF  16   8   STA $0002         ; Save relative Y.
03:E1D2  16   8   LDA $0000
03:E1D5  16   8   CLC
03:E1D6  16   8   ADC #$0014
03:E1D9  16   8   STA $00BD         ; Store the transformed X plus twenty. This word controls retirement.
03:E1DC  16   8   LDA #$0020
03:E1DF  16   8   LDX $11
03:E1E1  16   8   BEQ $03:E1E6      ; Use $20 for zero facing and $120 otherwise.
03:E1E3  16   8   LDA #$0120
03:E1E6  16   8   SEC
03:E1E7  16   8   SBC $0002         ; Subtract the saved relative Y.
03:E1EA  16   8   STA $00BF         ; Publish the second coordinate.
03:E1ED  16   8   SEP #$20
03:E1EF   8   8   RTS
```

### 03:E1F0

Add signed acceleration to velocity, then velocity to the fractional X coordinate.

```asm
; Source    M   X   Instruction       Interpretation
03:E1F0   8   8   LDX #$00
03:E1F2   8   8   LDA $1F
03:E1F4   8   8   BPL $03:E1F7      ; Skip sign extension for a nonnegative acceleration byte.
03:E1F6   8   8   DEX
03:E1F7   8   8   CLC
03:E1F8   8   8   ADC $1A
03:E1FA   8   8   STA $1A           ; Write the new low velocity byte.
03:E1FC   8   8   TXA
03:E1FD   8   8   ADC $1B
03:E1FF   8   8   STA $1B           ; Write its high byte with sign and carry.
03:E201   8   8   LDX #$00
03:E203   8   8   REP #$21          ; Select word arithmetic and clear carry.
03:E205  16   8   LDA $1A
03:E207  16   8   BPL $03:E20A      ; Select sign extension from the updated velocity.
03:E209  16   8   DEX
03:E20A  16   8   ADC $04
03:E20C  16   8   STA $04           ; Store the fractional and low integer bytes together.
03:E20E  16   8   SEP #$20
03:E210   8   8   TXA
03:E211   8   8   ADC $06
03:E213   8   8   STA $06           ; Propagate the sign and carry to high X.
03:E215   8   8   RTS
```

### 80:FD59

Stage $05 row 97 bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FD59   8   8   JSL $039E84       ; JSL into bank $03 with the $40-byte slot still in D.
80:FD5D   8   8   RTS               ; RTS returns to the original local dispatcher.
```

## Sources

- `docs/bosses/X2.md`
- `docs/enemies/common-enemy-roster.md`
- `docs/parity/native-code/x2/x2-boot-scheduler.md`
- `docs/parity/native-code/x2/x2-proximity.md`
- `docs/parity/native-code/x2/x2-service-00da22.md`
- `docs/parity/native-code/x2/x2-service-00d98d.md`
- `docs/parity/native-code/x2/x2-service-08c690.md`
- `docs/parity/native-code/x2/x2-pause-open.md`
- `MegaEDXCore/Research/mmx2-usa-runtime.json`
- `XSharp.Enemies.X2/Roster.cs`
- `tools/parity/test_x2_scanner_route.py`
- `tools/parity/test_x2_raider_special.py`
- `tools/parity/native_notes/x2-shared-08be18.json`

## Open questions

- The X2 boss registration and encounter inventory reviewed have no matching Raider Killer controller. test_x2_scanner_route.py follows the CP1 pad route in x2-actor-3d through the first 3065 ordinary CPU visits, including both resource jobs. At t2023 the scanner count is two and player HP is ten. The camera is at (5568,1296) and the player at (5696,1471). Admission puts $33/00 at (5824,1460) in $0D18. The lock request at t2024 reaches X=5632 by t2056. Initialization runs after 30 more visits. The intro sets up its window on 2087 and reaches the repeated section at 2230. Physical frames, visible composition, the complete fight and level cleanup remain open.
- DB=$06 follows the startup convention at $00:8038..803B. The local indexed control tables use the program bank. Data reads at $CE70, $CE78, $CE9C and $CEC4 use DB. The code does not locally bound every index. The action table assumes $1F59 stays within zero through three.
- The two $43 requests at t2231 and 2545 both initialize $0D58 on the same pass with a retained +$0B of seven. $1F58 is two on [2231,2415) and [2545,2729). The parent sees zero on 2416 and 2730. It stages a palette at 2481 and 2795. The completed count increments on 2544 and 2858. Intro release on 2859 precedes the $1F59 read on 2860. Controlled tests in the same module compare free earlier, later and absent slots. See x2-actor-43 for the resulting acknowledgment order.
- With player D=$09D8, $0A33 is +$5B, the Buster charge display level checked by $08:BE18. See x2-buster-storage and x2-shared-08be18. The reads at $03:A23A and $03:A321 require a count of at least three and no busy special. On the volley path the decaying +$35 must also stay nonzero. At expiry a remaining shot advances to step two without testing the display level. The marker path only checks it after recovery ends. test_x2_raider_special.py varies all four counts, both busy states and the native levels at counters 19, 20 and 80.
- The auxiliary effect setup at $03:A601 returns M16/X16 on success. On allocation failure it branches to $03:A5E7, restoring M8/X8 before RTS. The following word-sized caller instructions are annotated for success only. No execution under pool exhaustion or rare alternate paths was attempted.
- At t2860 the count-two selector reaches $03:A176 and chooses action four. Movement proceeds through recovery and a ground volley beginning on 2956. The ordinary shots take $1318 on 2989 and 3063. For controlled input nibbles 0..15, counts zero and one return action six below ten and two otherwise. Count two selects four below six, six below thirteen and two otherwise. Count three selects eight below four, four below eight, six below thirteen and two otherwise. These are partitions of the accepted RNG result. They do not estimate play frequencies.
- In the same module, test_checkpoint_one_three_captures_and_four_shot_inputs starts with the x2-actor-3d checkpoint-one setup through t756. Then hold $0100 through t2109, substituting $8180 on [890,1042) and [1250,1790) except multiples of 20. Give zero through t3329. The resource jobs start at 363 and 1921. $1F59 increments on 602, 907 and 1249. The player reaches admission on 2105 at (5697,1471) with 11 HP. Three $43 requests at 2313, 2627 and 2941 receive releases at 2497, 2811 and 3125. After intro release on 3255 the count-three selector chooses action four on 3256. The four test branches copy this entire machine at the end of t3329 with the player at (5693,1464), HP seven, $09D6=$F246 and $09CC=2.
- Holding $4000 from t3331 makes the native counter reach 20 on t3351. $0A33 becomes four before $03:A321, immediately selecting eight. $03:A41E claims a linked shot at 3398. Starting one pass later gives 19 and zero on 3351. The ground volley emits on 3385, but its first delay pass on 3406 takes $03:A23A with level four and +$35=19. The special follows on 3453. Both neutral input and holding only on [3330,3351) instead emit on 3385 and 3459. The latter reaches level four on 3350 then clears the level on 3351 before the marker while retaining counter 20. A controller needs the current display level after processing player input. The counter alone cannot distinguish the release.
- All four branches lose four HP on t3411 inside $03:A0FB's call to $08:D752. At 3503 the immediate-special body is airborne at (5689,1384) with descriptor $CE30 and the player still has three HP. The other three branches reach $08:D9E9 between $03:A0FB and $03:A0FF with $CE26. The subtraction underflows and $08:D9F0 clears HP, ending the pass at $D2=6. The immediate branch also reaches zero, 65 passes later at 3568, while holding Shot. This time the body is at (5672,1438) with $CE3A. These are body contacts during CPU simulation. No video frame, full fight victory or reset behavior is inferred.
