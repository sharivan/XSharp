# X3 — Tunnel Rhino entrance, rematch and combat controller

X3 USA SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. The X3 boss module and Tunnel Rhino review identify selector $55. ROM and packaged events agree on parameter zero at stage $07 index 137 ($3C:EC85, X 5920, Y 384) and stage $0C index 76 ($3C:FAB3, X 3968, Y 896). The rematch pad at $3C:F934 uses type zero ID $0D and parameter seven. Its table lookups select checkpoint eight and room $0A. It checks the same $1FDA mask $40 that the boss sets on rematch completion. The native checkpoint offset at $06:A962 resolves to $06:AF6C, with camera (3840,768) and player (3888,768). If the camera stays there, initialization relocates the actor from (3968,896) to (4048,736) after facing the player. The normal type 3 pool has $40-byte records from $0D18 through $10D7. D selects the actor and ordinary data tables use the bank $06 context. Program-bank jumps index the body tables by byte offset.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Body direct page | +$01 | 1 | Primary byte offset into six words. Zero enters the room, two drives the fight and four dispatches defeat. | `3F:E5E4`, `3F:E603`, `3F:E6E4`, `3F:E776`, `3F:E7CA` |
| Body direct page | +$02 | 1 | Even byte offset into the entrance table in state zero or the seven-action table in state two. | `3F:E617`, `3F:E650`, `3F:E6E0`, `3F:E79B`, `3F:E80E`, `3F:E814`, `3F:EB96` |
| Body direct page | +$03 | 1 | Substate. Normally an even table offset. The recovery action increments it to one to mark an armed countdown. | `3F:E6E6`, `3F:E85D`, `3F:E926`, `3F:E9F4`, `3F:EA62`, `3F:EACE` |
| Body direct page | +$05 | 2 | Integer X in pixels. Relocation preserves the fractional byte at +$04. Charge braking reads bit 7 of this word. | `3F:E6C1`, `3F:E8C1`, `3F:E8C7`, `3F:EB50` |
| Body direct page | +$08 | 2 | Integer Y in pixels. The entrance starts 32 pixels above the camera top. The floor test compares the moved Y against camera top plus 152. | `3F:E6CA`, `3F:E720` |
| Body direct page | +$0F | 1 | Current script marker. Bit 7 is terminal and bit 6 permits firing. Reads precede script advancement. | `3F:E74B`, `3F:E87A`, `3F:E96D`, `3F:EA29`, `3F:EA42`, `3F:EA7A` |
| Body direct page | +$1A..$1D | 4 | Signed 8.8 velocity words. The drop subtracts the Y word. Charge and rush integrate X alone. | `3F:E6CF`, `3F:E6D1`, `3F:E714`, `3F:E889`, `3F:E8EF`, `3F:E8F7`, `3F:E949`, `3F:E94B` |
| Body direct page | +$20 | 2 | Low address $EC87 in data bank $06. Both five-byte contact records begin with X offset zero, Y offset -3 and radii 30 and 26. The final bytes are zero and four. | `3F:E6D3`, `3F:E6D6`, `3F:E98C` |
| Body direct page | +$26 | 1 | Player contact damage. Normal mode uses three, armored mode five. | `3F:E6A9`, `3F:E959`, `3F:E9E8`, `3F:EAB2`, `3F:EADF` |
| Body direct page | +$27 | 1 | HP in the low seven bits. The fill pulse sets bit 7. The chooser masks this bit before the threshold at twelve. | `3F:E69F`, `3F:E762`, `3F:E76B`, `3F:E7B2`, `3F:EBA1`, `3F:EBA3` |
| Body direct page | +$28 | 1 | Current receiver. $18 normally, $0D for the rush and one during ordinary hit flash. $1F57 mirrors the normal or armored value. | `3F:E69A`, `3F:E830`, `3F:E95D`, `3F:E9EC`, `3F:EAB6` |
| Body direct page | +$35 | 1 | Forced-wall flag. Incremented after a line volley, checked before braking and cleared on normal impact. | `3F:E6A5`, `3F:E890`, `3F:E8B6`, `3F:EA59` |
| Body direct page | +$36 | 1 | Local player restraint latch, separate from the player state byte. | `3F:E77C`, `3F:E7A0`, `3F:E914`, `3F:EADB`, `3F:EB66`, `3F:EB81` |
| Body direct page | +$39 | 1 | Update countdown reused for landing, HP intervals, wall holds, recoil and recovery delays. | `3F:E736`, `3F:E758`, `3F:E804`, `3F:E8A4`, `3F:E9A3`, `3F:EAD2` |
| Body direct page | +$3A | 1 | Descending drill number, later reset to zero as the even defeat table offset. | `3F:E7D0`, `3F:EA0B`, `3F:EA32`, `3F:EA73`, `3F:EAE4`, `3F:EC42` |
| Body direct page | +$3B | 1 | Choice byte shared by braking and low-HP action selection. Rush setup stores two. Its truth value also gates the optional brake draw. | `3F:E6A1`, `3F:E894`, `3F:E955`, `3F:EB56`, `3F:EB60`, `3F:EBD6` |
| Body direct page | +$3D | 1 | Outstanding drill count. Line volleys set three before requesting any slots. Spread writes three after its allocation loop. Both paths can reserve more than were created. | `3F:E8FE`, `3F:EA0D`, `3F:EA85`, `3F:EBC9`, `08:AE06`, `08:AE0B` |
| Drill slot | +$0B | 1 | Line or spread number from the descending body cursor. | `3F:EC12`, `3F:EC3F` |
| Drill slot | +$38 | 2 | Body slot address copied from D. This field belongs to the child rather than the body mask at the same offset. | `3F:EC76`, `3F:EC77`, `08:AE04` |
| Drill slot | +$3C | 1 | Role offset. Zero for a line drill, two for the carry helper, four for spread. | `3F:EBEE`, `3F:EC0D`, `3F:EC3A` |
| Encounter state | $1F54..$1F56 | 3 | Mirror of the body state, action and substate. Cleared on admission and published after contact processing. | `3F:E645`, `3F:E648`, `3F:E64B`, `3F:E7DA`, `3F:E7DF`, `3F:E7E4` |
| Campaign state | $1FCA | 1 | Outside stage $0C, admission tests bit 6 and the completed path stores $FF. | `3F:E629`, `3F:E62C`, `3F:EB12` |
| Campaign state | $1FDA | 1 | Rematch completion mask. The boss sets bit 6 at the end of the rematch. | `3F:EB20`, `01:EBF8`, `01:EC10` |
| Campaign state | $1FE0 | 1 | Room selector tested against $0A on stage $0C only. | `3F:E631`, `3F:E634`, `01:ECC3` |
| Type zero pad | +$0B | 1 | Seven at stage $0C event 25. The activation mask uses this value directly and the destination tables use its predecessor. | `01:EBF3`, `01:EC0B`, `01:ECB7`, `01:ECB9` |
| Rematch configuration | $06:D850 | 1 | Mask $40 for pad seven at (968,1330). Tests the bit written by the boss. | `01:EBF5`, `01:EBF8`, `01:EC0D`, `01:EC10`, `3F:EB20` |
| Rematch configuration | $06:D870 | 1 | Checkpoint table byte at index six, value eight. | `01:ECBA`, `01:ECBD` |
| Rematch configuration | $06:D87C | 1 | Room table byte at index six, value $0A. | `01:ECC0`, `01:ECC3`, `3F:E634` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:FAD9` | `B0 FC` | `80` | `80:FCB0` | `80:DD24` | Program-bank word for selector $55 at byte offset $AA. The dispatch and veneer use the bank $80 LoROM mirror here. |
| `80:FCB1` | `E4 E5 3F` | encoded | `3F:E5E4` | `80:FCB0` | Long call operand in the type 3 selector $55 bridge. |
| `3F:E5E9` | `17 E6` | `3F` | `3F:E617` | `3F:E5E6` | Admission and entrance. Byte offset $00 from the start of the table. |
| `3F:E5EB` | `93 E7` | `3F` | `3F:E793` | `3F:E5E6` | Active update. Byte offset $02 from the start of the table. |
| `3F:E5ED` | `E4 EA` | `3F` | `3F:EAE4` | `3F:E5E6` | Defeat. Byte offset $04 from the start of the table. |
| `3F:E5EF` | `F5 E5` | `3F` | `3F:E5F5` | `3F:E5E6` | Timer alternate. Byte offset $06 from the start of the table. |
| `3F:E5F1` | `01 E6` | `3F` | `3F:E601` | `3F:E5E6` | Restore active state. Byte offset $08 from the start of the table. |
| `3F:E5F3` | `07 E6` | `3F` | `3F:E607` | `3F:E5E6` | Shared status handling. Byte offset $0A from the start of the table. |
| `3F:E61C` | `22 E6` | `3F` | `3F:E622` | `3F:E619` | Route admission. Byte offset $00 from the start of the table. |
| `3F:E61E` | `75 E6` | `3F` | `3F:E675` | `3F:E619` | Wait before actor initialization. Byte offset $02 from the start of the table. |
| `3F:E620` | `E6 E6` | `3F` | `3F:E6E6` | `3F:E619` | Entrance and health preparation. Byte offset $04 from the start of the table. |
| `3F:E6F3` | `FD E6` | `3F` | `3F:E6FD` | `3F:E6E8` | Start descent at byte offset $00. |
| `3F:E6F5` | `14 E7` | `3F` | `3F:E714` | `3F:E6E8` | Wait for ground at byte offset $02. |
| `3F:E6F7` | `39 E7` | `3F` | `3F:E739` | `3F:E6E8` | Count down at byte offset $04. |
| `3F:E6F9` | `4B E7` | `3F` | `3F:E74B` | `3F:E6E8` | Wait for terminal pose at byte offset $06. |
| `3F:E6FB` | `58 E7` | `3F` | `3F:E758` | `3F:E6E8` | Fill HP at byte offset $08. |
| `3F:E84F` | `5D E8` | `3F` | `3F:E85D` | `3F:E79D` | Normal charge at byte offset $00. |
| `3F:E851` | `26 E9` | `3F` | `3F:E926` | `3F:E79D` | Armored rush at byte offset $02. |
| `3F:E853` | `F4 E9` | `3F` | `3F:E9F4` | `3F:E79D` | Line drill volley at byte offset $04. |
| `3F:E855` | `62 EA` | `3F` | `3F:EA62` | `3F:E79D` | Spread drill attack at byte offset $06. |
| `3F:E857` | `9A EA` | `3F` | `3F:EA9A` | `3F:E79D` | Timed recoil at byte offset $08. |
| `3F:E859` | `AA EA` | `3F` | `3F:EAAA` | `3F:E79D` | End armored reaction at byte offset $0A. |
| `3F:E85B` | `BE EA` | `3F` | `3F:EABE` | `3F:E79D` | Alternate recovery at byte offset $0C. |
| `3F:E862` | `6C E8` | `3F` | `3F:E86C` | `3F:E85F` | Prepare charge at byte offset $00. |
| `3F:E864` | `7A E8` | `3F` | `3F:E87A` | `3F:E85F` | Wait for opening at byte offset $02. |
| `3F:E866` | `89 E8` | `3F` | `3F:E889` | `3F:E85F` | Travel at byte offset $04. |
| `3F:E868` | `DC E8` | `3F` | `3F:E8DC` | `3F:E85F` | Decelerate at byte offset $06. |
| `3F:E86A` | `10 E9` | `3F` | `3F:E910` | `3F:E85F` | Wall recovery at byte offset $08. |
| `3F:E92B` | `35 E9` | `3F` | `3F:E935` | `3F:E928` | Prepare armored charge at byte offset $00. |
| `3F:E92D` | `69 E9` | `3F` | `3F:E969` | `3F:E928` | Wait for opening at byte offset $02. |
| `3F:E92F` | `7C E9` | `3F` | `3F:E97C` | `3F:E928` | Travel at byte offset $04. |
| `3F:E931` | `BA E9` | `3F` | `3F:E9BA` | `3F:E928` | Wall recovery at byte offset $06. |
| `3F:E933` | `DC E9` | `3F` | `3F:E9DC` | `3F:E928` | Restore receiver at byte offset $08. |
| `3F:E9F9` | `05 EA` | `3F` | `3F:EA05` | `3F:E9F6` | Prepare volley at byte offset $00. |
| `3F:E9FB` | `1A EA` | `3F` | `3F:EA1A` | `3F:E9F6` | Wait for opening at byte offset $02. |
| `3F:E9FD` | `29 EA` | `3F` | `3F:EA29` | `3F:E9F6` | First release at byte offset $04. |
| `3F:E9FF` | `39 EA` | `3F` | `3F:EA39` | `3F:E9F6` | Wait for terminal flag at byte offset $06. |
| `3F:EA01` | `42 EA` | `3F` | `3F:EA42` | `3F:E9F6` | Further releases at byte offset $08. |
| `3F:EA03` | `55 EA` | `3F` | `3F:EA55` | `3F:E9F6` | Finish at byte offset $0A. |
| `3F:EA67` | `6D EA` | `3F` | `3F:EA6D` | `3F:EA64` | Prepare at byte offset $00. |
| `3F:EA69` | `7A EA` | `3F` | `3F:EA7A` | `3F:EA64` | Release at byte offset $02. |
| `3F:EA6B` | `92 EA` | `3F` | `3F:EA92` | `3F:EA64` | Finish at byte offset $04. |
| `3F:EAE9` | `EF EA` | `3F` | `3F:EAEF` | `3F:EAE6` | Begin defeat at byte offset $00. |
| `3F:EAEB` | `06 EB` | `3F` | `3F:EB06` | `3F:EAE6` | Continue defeat at byte offset $02. |
| `3F:EAED` | `0A EB` | `3F` | `3F:EB0A` | `3F:EAE6` | Apply stage result at byte offset $04. |
| `3F:E86D` | `27 EB` | `3F` | `3F:EB27` | `3F:E86C` | Facing and brake selection. |
| `3F:E995` | `E1 EB` | `3F` | `3F:EBE1` | `3F:E994` | Request a carry helper on overlap. |
| `3F:EA30` | `02 EC` | `3F` | `3F:EC02` | `3F:EA2F` | First line drill request. |
| `3F:EA81` | `1A EC` | `3F` | `3F:EC1A` | `3F:EA80` | Start the spread loop. |
| `3F:EC23` | `48 EC` | `3F` | `3F:EC48` | `3F:EC22` | Common child slot setup. |
| `3F:E7B0` | `EF E7` | `3F` | `3F:E7EF` | `3F:E7AF` | Local weapon reaction. |
| `3F:E7F6` | `38 E8` | `3F` | `3F:E838` | `3F:E7F5` | Column whitelist. |
| `3F:E62F` | `0A EB` | `3F` | `3F:EB0A` | `3F:E62E` | Already-completed ordinary stage takes the result path. |
| `3F:E697` | `5C E1 02` | encoded | `02:E15C` | `3F:E696` | Enemy definition loader using five bytes per ID. |
| `3F:EB03` | `BA E0 02` | encoded | `02:E0BA` | `3F:EB02` | Common defeat setup. |
| `3F:EB07` | `E6 E0 02` | encoded | `02:E0E6` | `3F:EB06` | Common defeat continuation. |
| `3F:EB1B` | `E1 D8 04` | encoded | `04:D8E1` | `3F:EB1A` | Rematch checkpoint and transition writes. |
| `3F:EC1D` | `DE D8 02` | encoded | `02:D8DE` | `3F:EC1C` | Eight-slot projectile allocator. |
| `80:F4B5` | `04 F5` | `80` | `80:F504` | `80:DB04` | Type zero pad word in the same LoROM bank mirror. |
| `80:F505` | `B8 EB 01` | encoded | `01:EBB8` | `80:F504` | Pad controller long address. |
| `01:EC09` | `B3 EC` | `01` | `01:ECB3` | `01:EC00` | Pad substate six runs the final countdown and table reads. |
| `80:F9F8` | `9B AB 08` | encoded | `08:AB9B` | `80:F9F7` | Long address for all three drill roles. |
| `08:ABA0` | `AC AB` | `08` | `08:ABAC` | `08:AB9D` | Initialize the child without yet running its role. |
| `08:ABA2` | `CF AB` | `08` | `08:ABCF` | `08:AB9D` | Dispatch the active child or suppress it on boss defeat. |
| `08:ABE4` | `EA AB` | `08` | `08:ABEA` | `08:ABE1` | Line drill. |
| `08:ABE6` | `ED AC` | `08` | `08:ACED` | `08:ABE1` | Carry helper. |
| `08:ABE8` | `4C AD` | `08` | `08:AD4C` | `08:ABE1` | Spread drill. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DD10

Resolve the type 3 slot ID in the ordinary actor pass.

```asm
; Source    M   X   Instruction       Interpretation
80:DD10   8   8   REP #$20
80:DD12  16   8   LDA $05
80:DD14  16   8   STA $22           ; Save the integer X word at +$22.
80:DD16  16   8   LDA $08
80:DD18  16   8   STA $24           ; Save the integer Y word at +$24.
80:DD1A  16   8   SEP #$20          ; Restore byte A. The slot pass established byte X at $00:DCC6.
80:DD1C   8   8   LDA #$80
80:DD1E   8   8   TRB $0E           ; Clear bit 7 of the display status.
80:DD20   8   8   LDA $0A           ; Read the actor ID from direct page +$0A.
80:DD22   8   8   ASL A
80:DD23   8   8   TAX
80:DD24   8   8   JMP ($FA2F,X)     ; Twice $55 gives $AA, selecting the word at $80:FAD9 from the $FA2F table. The bank $00 mirror has identical code and data.
```

### 80:FCB0

Call the bank $3F handler and return to the slot pass.

```asm
; Source    M   X   Instruction       Interpretation
80:FCB0   8   8   JSL $3FE5E4       ; The three operand bytes select $3F:E5E4.
80:FCB4   8   8   RTS               ; RTS returns to the actor loop once the long call returns.
```

### 3F:E5E4

Dispatch the main state through six program-bank words.

```asm
; Source    M   X   Instruction       Interpretation
3F:E5E4   8   8   LDX $01           ; Read +$01 as an eight-bit offset.
3F:E5E6   8   8   JMP ($E5E9,X)     ; The offset already counts bytes. No bounds check precedes the jump.
```

### 3F:E617

Dispatch three admission and entrance states.

```asm
; Source    M   X   Instruction       Interpretation
3F:E617   8   8   LDX $02           ; Use +$02 while main state is zero.
3F:E619   8   8   JMP ($E61C,X)     ; Index the second table by even byte offsets.
```

### 3F:E5F5

Handle the alternate timer state.

```asm
; Source    M   X   Instruction       Interpretation
3F:E5F5   8   8   LDA $33
3F:E5F7   8   8   BMI $3F:E5FD      ; Bit 7 of +$33 bypasses the timer.
3F:E5F9   8   8   DEC $30
3F:E5FB   8   8   BNE $3F:E614      ; A nonzero post-decrement count continues to active processing.
3F:E5FD   8   8   JML $02DB3F       ; Otherwise tail-call the shared status handler.
```

### 3F:E601

Reenter the active state.

```asm
; Source    M   X   Instruction       Interpretation
3F:E601   8   8   LDA #$02
3F:E603   8   8   STA $01           ; Restore main state two before resuming.
3F:E605   8   8   BRA $3F:E614
```

### 3F:E607

Check the main state after external processing.

```asm
; Source    M   X   Instruction       Interpretation
3F:E607   8   8   JSL $02DDFE       ; Run the shared status update.
3F:E60B   8   8   LDA $01
3F:E60D   8   8   CMP #$04
3F:E60F   8   8   BNE $3F:E614      ; Anything except state four joins normal active processing.
3F:E611   8   8   JMP $E7C8         ; State four branches to local defeat setup.
```

### 3F:E614

Join the active handler.

```asm
; Source    M   X   Instruction       Interpretation
3F:E614   8   8   JMP $E793         ; Use the program-bank continuation at $3F:E793.
```

### 3F:E622

Check the selected stage before admitting the boss.

```asm
; Source    M   X   Instruction       Interpretation
3F:E622   8   8   LDA $1FAE
3F:E625   8   8   CMP #$0C
3F:E627   8   8   BEQ $3F:E631      ; Stage $0C uses a dedicated rematch selector.
3F:E629   8   8   BIT $1FCA         ; BIT absolute puts bit 6 of $1FCA in V.
3F:E62C   8   8   BVC $3F:E641      ; V clear enters the normal encounter directly, bypassing the $09DA wait.
3F:E62E   8   8   JMP $EB0A         ; An already-set completion bit jumps to the stage result handler.
```

### 3F:E631

Reject unrelated rematch rooms.

```asm
; Source    M   X   Instruction       Interpretation
3F:E631   8   8   LDA $1FE0
3F:E634   8   8   CMP #$0A
3F:E636   8   8   BEQ $3F:E63C      ; Only selector $0A continues to the remaining player-state check.
3F:E638   8   8   JML $02D928       ; Remove the unrelated actor through $02:D928 without requesting a stage result.
```

### 3F:E63C

Start the encounter once its stage gates admit it.

```asm
; Source    M   X   Instruction       Interpretation
3F:E63C   8   8   LDA $09DA
3F:E63F   8   8   BNE $3F:E674      ; In the matching rematch wait for $09DA to clear.
3F:E641   8   8   JSL $04D1CA       ; Run the shared control-lock helper.
3F:E645   8   8   STZ $1F54         ; Reset the three global state mirrors.
3F:E648   8   8   STZ $1F55
3F:E64B   8   8   STZ $1F56
3F:E64E   8   8   LDA #$02
3F:E650   8   8   STA $02           ; Advance to initialization substate two.
3F:E652   8   8   LDA #$5D
3F:E654   8   8   JSL $00850F       ; Pass a fixed argument to the transition service.
3F:E658   8   8   LDA $001F39
3F:E65C   8   8   BEQ $3F:E664      ; The zero flag here skips only an optional command.
3F:E65E   8   8   LDA #$27
3F:E660   8   8   JSL $0084BC
3F:E664   8   8   LDA $1FAE
3F:E667   8   8   CMP #$0C
3F:E669   8   8   BNE $3F:E674      ; The rematch alone runs the additional request.
3F:E66B   8   8   LDA #$0A
3F:E66D   8   8   STA $1F18         ; Set $1F18 to $0A before the shared command.
3F:E670   8   8   JSL $00B1DC       ; Call the bank-zero request helper.
3F:E674   8   8   RTL
```

### 3F:E675

Wait for the player and set the initial slot fields.

```asm
; Source    M   X   Instruction       Interpretation
3F:E675   8   8   LDA $0040
3F:E678   8   8   BNE $3F:E674      ; A busy $0040 returns immediately.
3F:E67A   8   8   LDA $0A03
3F:E67D   8   8   BIT #$04
3F:E67F   8   8   BEQ $3F:E674      ; Wait for bit 2 of $0A03.
3F:E681   8   8   REP #$20
3F:E683  16   8   LDX #$1E          ; Use byte X with word A for a descending sixteen-word copy.
3F:E685  16   8   LDA $0480,X
3F:E688  16   8   STA $04A0,X       ; Copy $0480..049F to $04A0..04BF.
3F:E68B  16   8   DEX
3F:E68C  16   8   DEX
3F:E68D  16   8   BPL $3F:E685      ; The final two DEX instructions wrap X to $FE and stop the loop.
3F:E68F  16   8   SEP #$20
3F:E691   8   8   LDA #$01
3F:E693   8   8   STA $00A1         ; Request the display refresh.
3F:E696   8   8   JSL $02E15C       ; Load the five-byte definition for ID $55 at $06:E432.
3F:E69A   8   8   LDA $28
3F:E69C   8   8   STA $1F57         ; Mirror the initial receiver $18.
3F:E69F   8   8   STZ $27           ; Start HP at zero and clear local flags.
3F:E6A1   8   8   STZ $3B
3F:E6A3   8   8   STZ $37
3F:E6A5   8   8   STZ $35
3F:E6A7   8   8   LDA #$03
3F:E6A9   8   8   STA $26           ; Override the contact byte with three.
3F:E6AB   8   8   LDA #$06
3F:E6AD   8   8   STA $12
3F:E6AF   8   8   LDA #$29
3F:E6B1   8   8   STA $11
3F:E6B3   8   8   STA $38           ; Keep the initial $29 mask.
3F:E6B5   8   8   JSL $02E13F       ; Call the facing helper before installing the entry position.
3F:E6B9   8   8   REP #$21          ; Widen A and clear carry for camera-relative placement.
3F:E6BB  16   8   LDA #$00D0
3F:E6BE  16   8   ADC $1E5D
3F:E6C1  16   8   STA $05           ; Set X to camera left plus $D0.
3F:E6C3  16   8   LDA #$FFE0
3F:E6C6  16   8   CLC
3F:E6C7  16   8   ADC $1E60
3F:E6CA  16   8   STA $08           ; Set Y to camera top minus $20.
3F:E6CC  16   8   LDA #$FD00
3F:E6CF  16   8   STA $1C           ; Native Y speed $FD00 yields downward motion of three pixels per update.
3F:E6D1  16   8   STZ $1A
3F:E6D3  16   8   LDA #$EC87
3F:E6D6  16   8   STA $20           ; Use the contact records at $06:EC87.
3F:E6D8  16   8   TDC
3F:E6D9  16   8   STA $1F1F         ; Publish the current direct page as the boss slot address.
3F:E6DC  16   8   SEP #$20
3F:E6DE   8   8   LDA #$04
3F:E6E0   8   8   STA $02           ; Choose substate four.
3F:E6E2   8   8   STZ $03
3F:E6E4   8   8   STZ $01           ; Undo the generic state-two assignment. Fall through into the entrance dispatcher now.
```

### 3F:E6E6

Run the entrance substate before display and pose advancement.

```asm
; Source    M   X   Instruction       Interpretation
3F:E6E6   8   8   LDX $03
3F:E6E8   8   8   JSR ($E6F3,X)     ; Use the even byte offset in +$03 to select a local word.
3F:E6EB   8   8   JSL $02D636       ; Submit after the selected entrance update.
3F:E6EF   8   8   JML $04B94A       ; Tail-call the animation advance.
```

### 3F:E6FD

Start descent and retain the display state for defeat.

```asm
; Source    M   X   Instruction       Interpretation
3F:E6FD   8   8   LDA #$08
3F:E6FF   8   8   JSL $04B967       ; Select script eight.
3F:E703   8   8   LDA #$02
3F:E705   8   8   STA $03           ; Schedule the descent update.
3F:E707   8   8   LDX #$1F
3F:E709   8   8   LDA $0480,X
3F:E70C   8   8   STA $7FCAC0,X     ; Save 32 bytes at $7F:CAC0..CADF in descending byte order.
3F:E710   8   8   DEX
3F:E711   8   8   BPL $3F:E709      ; Stop after X underflows from zero.
3F:E713   8   8   RTS
```

### 3F:E714

Move before deciding whether to test the floor.

```asm
; Source    M   X   Instruction       Interpretation
3F:E714   8   8   JSL $02D78E       ; Integrate the native signed words.
3F:E718   8   8   REP #$21          ; Set word A and clear carry.
3F:E71A  16   8   LDA $1E60
3F:E71D  16   8   ADC #$0098
3F:E720  16   8   CMP $08           ; Compare camera top plus 152 to the updated Y word.
3F:E722  16   8   SEP #$20
3F:E724   8   8   BPL $3F:E738      ; Skip the probe while the difference has N clear, including equality.
3F:E726   8   8   JSL $04C0F7       ; Resolve terrain once the boss has descended far enough.
3F:E72A   8   8   LDA $2B
3F:E72C   8   8   BIT #$04
3F:E72E   8   8   BEQ $3F:E738      ; Require floor bit 2 before advancing.
3F:E730   8   8   LDA #$04
3F:E732   8   8   STA $03
3F:E734   8   8   LDA #$14
3F:E736   8   8   STA $39           ; Set the landing countdown to 20.
3F:E738   8   8   RTS
```

### 3F:E739

Count the landing delay.

```asm
; Source    M   X   Instruction       Interpretation
3F:E739   8   8   LDA $39
3F:E73B   8   8   BEQ $3F:E740      ; Only an already-zero timer advances.
3F:E73D   8   8   DEC $39           ; Decrement and return even when the new value is zero.
3F:E73F   8   8   RTS
```

### 3F:E740

Begin the post-landing pose.

```asm
; Source    M   X   Instruction       Interpretation
3F:E740   8   8   LDA #$0B
3F:E742   8   8   JSL $04B967       ; Select script $0B.
3F:E746   8   8   LDA #$06
3F:E748   8   8   STA $03           ; Substate six waits for the current pose flag.
3F:E74A   8   8   RTS
```

### 3F:E74B

Arm the HP clock.

```asm
; Source    M   X   Instruction       Interpretation
3F:E74B   8   8   LDA $0F
3F:E74D   8   8   BPL $3F:E757      ; Bit 7 clear keeps waiting.
3F:E74F   8   8   LDA #$08
3F:E751   8   8   STA $03           ; Select substate eight.
3F:E753   8   8   LDA #$02
3F:E755   8   8   STA $39           ; Initialize a two-update interval.
3F:E757   8   8   RTS
```

### 3F:E758

Increase the low seven bits of HP every two updates.

```asm
; Source    M   X   Instruction       Interpretation
3F:E758   8   8   DEC $39
3F:E75A   8   8   BNE $3F:E792      ; Skip the fill operation on odd updates of each pair.
3F:E75C   8   8   LDA #$02
3F:E75E   8   8   STA $39
3F:E760   8   8   LDA $27
3F:E762   8   8   AND #$7F          ; Ignore bit 7 for the comparison.
3F:E764   8   8   CMP #$20
3F:E766   8   8   BEQ $3F:E774      ; Release only if HP was already 32 on this check.
3F:E768   8   8   INC A
3F:E769   8   8   ORA #$80
3F:E76B   8   8   STA $27           ; Increment once and set bit 7.
3F:E76D   8   8   LDA #$15
3F:E76F   8   8   JSL $01802B       ; Issue one shared command per increment.
3F:E773   8   8   RTS
```

### 3F:E774

Enter normal combat after a final two-update interval.

```asm
; Source    M   X   Instruction       Interpretation
3F:E774   8   8   LDA #$02
3F:E776   8   8   STA $01           ; Main state two selects combat.
3F:E778   8   8   STZ $02           ; Clear action and substate to select the ordinary charge.
3F:E77A   8   8   STZ $03
3F:E77C   8   8   STZ $36           ; Clear the local control latch.
3F:E77E   8   8   LDA #$1E
3F:E780   8   8   STA $39           ; Store 30 in the shared timer byte.
3F:E782   8   8   JSL $04D1EF       ; Run the player-control release helper.
3F:E786   8   8   LDA $001F39
3F:E78A   8   8   BEQ $3F:E792      ; Skip the optional command if the global gate is clear.
3F:E78C   8   8   LDA #$1A
3F:E78E   8   8   JSL $0084BC
3F:E792   8   8   RTS
```

### 3F:E793

Process the chosen attack before weapons and player contact.

```asm
; Source    M   X   Instruction       Interpretation
3F:E793   8   8   JSL $04D8D5       ; Check player status through the common boss prepass.
3F:E797   8   8   JSL $02DF64       ; Run the shared flash update.
3F:E79B   8   8   LDX $02
3F:E79D   8   8   JSR ($E84F,X)     ; Dispatch +$02 through seven words in bank $3F.
3F:E7A0   8   8   LDA $36
3F:E7A2   8   8   BNE $3F:E7A7      ; With the local latch set, skip the independent player-state check.
3F:E7A4   8   8   JSR $EB88         ; Otherwise service $09DA = $1E.
3F:E7A7   8   8   JSL $04CB74       ; Classify the weapon interaction.
3F:E7AB   8   8   BMI $3F:E7C8      ; Negative result branches directly to defeat.
3F:E7AD   8   8   BEQ $3F:E7B2      ; Zero skips the reaction helper.
3F:E7AF   8   8   JSR $E7EF         ; Process a nonzero, nonnegative result, retaining the incoming V flag.
3F:E7B2   8   8   LDA $27
3F:E7B4   8   8   BEQ $3F:E7C8      ; Check the raw HP byte for zero.
3F:E7B6   8   8   LDA $09DA
3F:E7B9   8   8   CMP #$74
3F:E7BB   8   8   BEQ $3F:E7D8      ; Player state $74 bypasses ordinary contact.
3F:E7BD   8   8   LDA $0A43
3F:E7C0   8   8   BNE $3F:E7D8      ; A nonzero $0A43 also bypasses contact.
3F:E7C2   8   8   JSL $04CB31       ; Only the remaining path calls player contact.
3F:E7C6   8   8   BRA $3F:E7D8
```

### 3F:E7C8

Install the defeat state or publish the active state.

```asm
; Source    M   X   Instruction       Interpretation
3F:E7C8   8   8   LDA #$04
3F:E7CA   8   8   STA $01           ; Set main state four.
3F:E7CC   8   8   STZ $02
3F:E7CE   8   8   STZ $03
3F:E7D0   8   8   STZ $3A           ; Reuse the release cursor as defeat offset zero after clearing action and substate.
3F:E7D2   8   8   LDA #$0A
3F:E7D4   8   8   JSL $04B967       ; Select script $0A.
3F:E7D8   8   8   LDA $01
3F:E7DA   8   8   STA $1F54         ; Publish all three updated state bytes at $1F54..$1F56. Active paths join at $3F:E7D8.
3F:E7DD   8   8   LDA $02
3F:E7DF   8   8   STA $1F55
3F:E7E2   8   8   LDA $03
3F:E7E4   8   8   STA $1F56
3F:E7E7   8   8   JSL $02D636       ; Submit the body.
3F:E7EB   8   8   JML $04B94A       ; End with shared animation advancement.
```

### 3F:E7EF

Account for V and Z in the hit result.

```asm
; Source    M   X   Instruction       Interpretation
3F:E7EF   8   8   ORA #$00          ; ORA zero sets N and Z from A but preserves V.
3F:E7F1   8   8   BVS $3F:E7F5      ; V set forces the restricted column test.
3F:E7F3   8   8   BNE $3F:E7FB      ; With V clear and A nonzero, also permit the fallback reaction.
3F:E7F5   8   8   JSR $E838
3F:E7F8   8   8   BCS $3F:E802      ; A matching column selects the special action. A miss returns here.
3F:E7FA   8   8   RTS
```

### 3F:E7FB

Test columns before fallback.

```asm
; Source    M   X   Instruction       Interpretation
3F:E7FB   8   8   JSR $E838
3F:E7FE   8   8   BCS $3F:E802      ; Matching columns enter the same special action path.
3F:E800   8   8   BRA $3F:E824      ; A miss jumps past the script change to the common flash and receiver stores.
```

### 3F:E802

Select the special reaction by current action.

```asm
; Source    M   X   Instruction       Interpretation
3F:E802   8   8   LDA #$1E
3F:E804   8   8   STA $39           ; Store 30 in the action timer.
3F:E806   8   8   LDA $02
3F:E808   8   8   CMP #$02
3F:E80A   8   8   BEQ $3F:E812      ; Action two uses the separate armored reaction.
3F:E80C   8   8   LDA #$08
3F:E80E   8   8   STA $02           ; Other actions select offset eight.
3F:E810   8   8   BRA $3F:E81E
```

### 3F:E812

Handle the armored reaction.

```asm
; Source    M   X   Instruction       Interpretation
3F:E812   8   8   LDA #$0A
3F:E814   8   8   STA $02           ; Select action $0A.
3F:E816   8   8   LDA #$0A
3F:E818   8   8   JSL $04B967       ; Request script $0A, then return with carry set before the ordinary receiver changes.
3F:E81C   8   8   SEC
3F:E81D   8   8   RTS
```

### 3F:E81E

Apply ordinary recoil or shared fallback hit effects.

```asm
; Source    M   X   Instruction       Interpretation
3F:E81E   8   8   LDA #$0A
3F:E820   8   8   JSL $04B967       ; Request script $0A before the common fallback.
3F:E824   8   8   LDA #$21
3F:E826   8   8   JSL $018000       ; The fallback branch joins at $3F:E824.
3F:E82A   8   8   LDA #$3C
3F:E82C   8   8   STA $37           ; Set the flash countdown to 60.
3F:E82E   8   8   LDA #$01
3F:E830   8   8   STA $28           ; Set the local receiver to one.
3F:E832   8   8   LDA #$0E
3F:E834   8   8   TRB $11           ; Clear mask $0E from the flags.
3F:E836   8   8   SEC
3F:E837   8   8   RTS
```

### 3F:E838

Test the last weapon column.

```asm
; Source    M   X   Instruction       Interpretation
3F:E838   8   8   LDA $1F2F         ; Read the global column.
3F:E83B   8   8   CMP #$07
3F:E83D   8   8   BEQ $3F:E84D      ; Columns $07, $10, $18 and $21 branch to the carry-set return.
3F:E83F   8   8   CMP #$10
3F:E841   8   8   BEQ $3F:E84D
3F:E843   8   8   CMP #$18
3F:E845   8   8   BEQ $3F:E84D
3F:E847   8   8   CMP #$21
3F:E849   8   8   BEQ $3F:E84D
3F:E84B   8   8   CLC               ; All other values clear carry.
3F:E84C   8   8   RTS
```

### 3F:E84D

Return a recognized column.

```asm
; Source    M   X   Instruction       Interpretation
3F:E84D   8   8   SEC               ; Signal the special reaction with carry set.
3F:E84E   8   8   RTS
```

### 3F:E85D

Dispatch the ordinary charge.

```asm
; Source    M   X   Instruction       Interpretation
3F:E85D   8   8   LDX $03
3F:E85F   8   8   JMP ($E862,X)     ; Five words indexed by the current even substate.
```

### 3F:E86C

Start a charge.

```asm
; Source    M   X   Instruction       Interpretation
3F:E86C   8   8   JSR $EB27         ; Choose facing, speed and whether to brake.
3F:E86F   8   8   LDA #$02
3F:E871   8   8   STA $03           ; Advance to windup.
3F:E873   8   8   LDA #$01
3F:E875   8   8   JSL $04B967       ; Select script one.
3F:E879   8   8   RTS
```

### 3F:E87A

Wait for windup completion.

```asm
; Source    M   X   Instruction       Interpretation
3F:E87A   8   8   LDA $0F
3F:E87C   8   8   BPL $3F:E888      ; Return while bit 7 is clear.
3F:E87E   8   8   LDA #$04
3F:E880   8   8   STA $03           ; Advance to horizontal travel.
3F:E882   8   8   LDA #$02
3F:E884   8   8   JSL $04B967       ; Select script two.
3F:E888   8   8   RTS
```

### 3F:E889

Move, then choose the wall test or the braking test.

```asm
; Source    M   X   Instruction       Interpretation
3F:E889   8   8   JSL $02D7F3       ; Integrate X alone, leaving the descent Y word unused.
3F:E88D   8   8   JSR $EC7D         ; Check the task counter for a movement effect.
3F:E890   8   8   LDA $35
3F:E892   8   8   BNE $3F:E898      ; A nonzero +$35 forces the wall path.
3F:E894   8   8   LDA $3B
3F:E896   8   8   BNE $3F:E8BD      ; Otherwise +$3B nonzero replaces the wall test with a half-screen test.
3F:E898   8   8   JSL $04C0F7       ; Resolve terrain.
3F:E89C   8   8   LDA $2B
3F:E89E   8   8   BIT #$03
3F:E8A0   8   8   BEQ $3F:E8DB      ; Neither side bit set means no impact.
3F:E8A2   8   8   LDA #$3C
3F:E8A4   8   8   STA $39           ; Count 60 subsequent wall updates.
3F:E8A6   8   8   LDA #$32
3F:E8A8   8   8   LDX #$02
3F:E8AA   8   8   LDY #$01
3F:E8AC   8   8   JSL $04D580       ; Pass duration 50, strength two and Y one to horizontal shake.
3F:E8B0   8   8   LDA #$49
3F:E8B2   8   8   JSL $01802B
3F:E8B6   8   8   STZ $35           ; Clear the forced-wall flag.
3F:E8B8   8   8   LDA #$08
3F:E8BA   8   8   STA $03           ; Select wall recovery at offset eight.
3F:E8BC   8   8   RTS
```

### 3F:E8BD

Check the leftward braking boundary.

```asm
; Source    M   X   Instruction       Interpretation
3F:E8BD   8   8   LDA $1B
3F:E8BF   8   8   BPL $3F:E8C7      ; Use the velocity sign to select a side.
3F:E8C1   8   8   LDA $05
3F:E8C3   8   8   BMI $3F:E8DB      ; Negative speed keeps moving while bit 7 of the low X position byte is set.
3F:E8C5   8   8   BRA $3F:E8CB      ; When it clears, start braking.
```

### 3F:E8C7

Check rightward travel or begin braking.

```asm
; Source    M   X   Instruction       Interpretation
3F:E8C7   8   8   LDA $05
3F:E8C9   8   8   BPL $3F:E8DB      ; Positive speed waits until low X bit 7 becomes set.
3F:E8CB   8   8   LDA #$05
3F:E8CD   8   8   JSL $04B967       ; Select script five.
3F:E8D1   8   8   LDA #$72
3F:E8D3   8   8   JSL $018000
3F:E8D7   8   8   LDA #$06
3F:E8D9   8   8   STA $03           ; Switch to substate six without decelerating on this update.
3F:E8DB   8   8   RTS
```

### 3F:E8DC

Move before reducing positive speed.

```asm
; Source    M   X   Instruction       Interpretation
3F:E8DC   8   8   JSL $02D7F3       ; Advance X with the old speed.
3F:E8E0   8   8   JSR $EC7D         ; Run the same periodic effect check.
3F:E8E3   8   8   REP #$20
3F:E8E5  16   8   LDA $1A
3F:E8E7  16   8   BEQ $3F:E8FC      ; Only an already-zero speed reaches the drill decision.
3F:E8E9  16   8   BMI $3F:E8F3      ; Negative speed uses addition.
3F:E8EB  16   8   SEC
3F:E8EC  16   8   SBC #$0040        ; Reduce positive speed by 64 subpixels.
3F:E8EF  16   8   STA $1A
3F:E8F1  16   8   BRA $3F:E8F9
```

### 3F:E8F3

Bring negative speed toward zero.

```asm
; Source    M   X   Instruction       Interpretation
3F:E8F3  16   8   CLC
3F:E8F4  16   8   ADC #$0040        ; Add 64 subpixels without clamping.
3F:E8F7  16   8   STA $1A
3F:E8F9  16   8   SEP #$20          ; Both nonzero paths restore byte A.
3F:E8FB   8   8   RTS
```

### 3F:E8FC

Check outstanding drill reservations when braking has stopped.

```asm
; Source    M   X   Instruction       Interpretation
3F:E8FC  16   8   SEP #$20
3F:E8FE   8   8   LDA $3D
3F:E900   8   8   BEQ $3F:E907      ; Zero selects spread drills.
3F:E902   8   8   STZ $39           ; A nonzero reservation clears the countdown.
3F:E904   8   8   JMP $EB94         ; Enter the recovery gate instead of allocating another spread.
```

### 3F:E907

Enter spread mode.

```asm
; Source    M   X   Instruction       Interpretation
3F:E907   8   8   LDA #$06
3F:E909   8   8   STA $02           ; Action $06 starts the spread.
3F:E90B   8   8   STZ $03           ; Reset its substate and clear the contact byte.
3F:E90D   8   8   STZ $2B
3F:E90F   8   8   RTS
```

### 3F:E910

Handle the normal wall countdown.

```asm
; Source    M   X   Instruction       Interpretation
3F:E910   8   8   DEC $39
3F:E912   8   8   BNE $3F:E923      ; A nonzero count goes to the restraint handler.
3F:E914   8   8   LDA $36
3F:E916   8   8   BEQ $3F:E91E      ; Skip release when no control latch is set.
3F:E918   8   8   STZ $36
3F:E91A   8   8   JSL $04D1EF       ; Release on expiry if the latch was set.
3F:E91E   8   8   STZ $36
3F:E920   8   8   JMP $EB94         ; Enter the common recovery action.
```

### 3F:E923

Continue waiting after impact.

```asm
; Source    M   X   Instruction       Interpretation
3F:E923   8   8   JMP $EB66         ; Tail-call the restraint helper.
```

### 3F:E926

Dispatch the armored rush.

```asm
; Source    M   X   Instruction       Interpretation
3F:E926   8   8   LDX $03
3F:E928   8   8   JMP ($E92B,X)     ; Five substate words start at $3F:E92B.
```

### 3F:E935

Begin rush setup.

```asm
; Source    M   X   Instruction       Interpretation
3F:E935   8   8   JSL $13F7D6       ; Refresh the transient display state.
3F:E939   8   8   JSL $02E13F       ; Face the player.
3F:E93D   8   8   LDA $11
3F:E93F   8   8   BIT #$40
3F:E941   8   8   BEQ $3F:E947      ; Bit 6 clear selects the negative speed.
3F:E943   8   8   LDA #$05          ; Positive speed is five pixels per update.
3F:E945   8   8   BRA $3F:E949
```

### 3F:E947

Set the rush speed, damage and receiver.

```asm
; Source    M   X   Instruction       Interpretation
3F:E947   8   8   LDA #$FB          ; Signed high byte $FB means -5.
3F:E949   8   8   STA $1B
3F:E94B   8   8   STZ $1A           ; Clear the low byte to make speed integral.
3F:E94D   8   8   LDA #$1E
3F:E94F   8   8   STA $39
3F:E951   8   8   LDA #$02
3F:E953   8   8   STA $03
3F:E955   8   8   STA $3B           ; Store two in both the substate and +$3B.
3F:E957   8   8   LDA #$05
3F:E959   8   8   STA $26           ; Raise contact damage to five.
3F:E95B   8   8   LDA #$0D
3F:E95D   8   8   STA $28           ; Select receiver $0D.
3F:E95F   8   8   STA $1F57         ; Keep that receiver in the restoration mirror as well.
3F:E962   8   8   LDA #$01
3F:E964   8   8   JSL $04B967       ; Start windup.
3F:E968   8   8   RTS
```

### 3F:E969

Wait for rush windup.

```asm
; Source    M   X   Instruction       Interpretation
3F:E969   8   8   JSL $13F7D6       ; Continue the display update.
3F:E96D   8   8   LDA $0F
3F:E96F   8   8   BPL $3F:E97B      ; Wait for bit 7.
3F:E971   8   8   LDA #$04
3F:E973   8   8   STA $03
3F:E975   8   8   LDA #$03
3F:E977   8   8   JSL $04B967       ; Begin script three for travel.
3F:E97B   8   8   RTS
```

### 3F:E97C

Resolve the player overlap before the rush wall probe.

```asm
; Source    M   X   Instruction       Interpretation
3F:E97C   8   8   JSL $13F7D6
3F:E980   8   8   JSL $02D7F3       ; Move along X by five.
3F:E984   8   8   JSR $EC7D
3F:E987   8   8   REP #$10          ; Use a 16-bit index for the player slot.
3F:E989   8  16   LDX #$09D8
3F:E98C   8  16   JSL $04CC5C       ; Test against the record at $09D8.
3F:E990   8  16   SEP #$10
3F:E992   8   8   BCC $3F:E997      ; Clear carry skips the carry-object request. SEP preserved C.
3F:E994   8   8   JSR $EBE1         ; Attempt the carry child on overlap.
3F:E997   8   8   JSL $04C0F7       ; Test terrain after any child request.
3F:E99B   8   8   LDA $2B
3F:E99D   8   8   BIT #$03
3F:E99F   8   8   BEQ $3F:E9B9      ; Both side bits clear skip impact.
3F:E9A1   8   8   LDA #$3C
3F:E9A3   8   8   STA $39           ; Restart a 60-tick wall countdown.
3F:E9A5   8   8   LDA #$3C
3F:E9A7   8   8   LDX #$03
3F:E9A9   8   8   LDY #$01
3F:E9AB   8   8   JSL $04D580       ; Horizontal shake uses duration 60, strength three and Y one.
3F:E9AF   8   8   LDA #$49
3F:E9B1   8   8   JSL $01802B
3F:E9B5   8   8   LDA #$06
3F:E9B7   8   8   STA $03           ; Offset six owns the wall delay.
3F:E9B9   8   8   RTS
```

### 3F:E9BA

Count down the armored wall stop.

```asm
; Source    M   X   Instruction       Interpretation
3F:E9BA   8   8   JSL $13F7D6
3F:E9BE   8   8   DEC $39           ; Decrement after refreshing the transient display state.
3F:E9C0   8   8   BNE $3F:E9D9      ; Until zero, run the shared restraint logic.
3F:E9C2   8   8   LDA $36
3F:E9C4   8   8   BEQ $3F:E9CC
3F:E9C6   8   8   STZ $36
3F:E9C8   8   8   JSL $04D1EF       ; Release a latched player on expiry.
3F:E9CC   8   8   STZ $36
3F:E9CE   8   8   LDA #$08
3F:E9D0   8   8   STA $03           ; Advance to offset eight.
3F:E9D2   8   8   LDA #$04
3F:E9D4   8   8   JSL $04B967       ; Start recovery script four.
3F:E9D8   8   8   RTS
```

### 3F:E9D9

Share the restrained-player check.

```asm
; Source    M   X   Instruction       Interpretation
3F:E9D9   8   8   JMP $EB66         ; Continue through the same helper as an ordinary impact.
```

### 3F:E9DC

Restore ordinary damage and receiver after the rush.

```asm
; Source    M   X   Instruction       Interpretation
3F:E9DC   8   8   JSL $13F7FC       ; The helper checks completion of the display transition.
3F:E9E0   8   8   BCS $3F:E9D9      ; Carry set defers restoration.
3F:E9E2   8   8   LDA $0F
3F:E9E4   8   8   BPL $3F:E9D9      ; The terminal script flag is required as well.
3F:E9E6   8   8   LDA #$03
3F:E9E8   8   8   STA $26           ; Return contact damage to three.
3F:E9EA   8   8   LDA #$18
3F:E9EC   8   8   STA $28
3F:E9EE   8   8   STA $1F57         ; Restore receiver $18 both locally and in its saved mirror.
3F:E9F1   8   8   JMP $EB94         ; Enter the recovery gate.
```

### 3F:E9F4

Dispatch the line volley.

```asm
; Source    M   X   Instruction       Interpretation
3F:E9F4   8   8   LDX $03
3F:E9F6   8   8   JMP ($E9F9,X)     ; Choose one of six release stages.
```

### 3F:EA05

Prepare a three-drill line.

```asm
; Source    M   X   Instruction       Interpretation
3F:EA05   8   8   JSL $02E13F       ; Face the player.
3F:EA09   8   8   LDA #$03
3F:EA0B   8   8   STA $3A           ; Set the descending selector to three.
3F:EA0D   8   8   STA $3D           ; Reserve three outstanding drills before checking capacity.
3F:EA0F   8   8   LDA #$02
3F:EA11   8   8   STA $03
3F:EA13   8   8   LDA #$06
3F:EA15   8   8   JSL $04B967       ; Select opening script six.
3F:EA19   8   8   RTS
```

### 3F:EA1A

Wait for the end of the opening motion.

```asm
; Source    M   X   Instruction       Interpretation
3F:EA1A   8   8   LDA $0F
3F:EA1C   8   8   BPL $3F:EA28      ; Wait on bit 7.
3F:EA1E   8   8   LDA #$04
3F:EA20   8   8   STA $03
3F:EA22   8   8   LDA #$07
3F:EA24   8   8   JSL $04B967       ; Select the release script.
3F:EA28   8   8   RTS
```

### 3F:EA29

Request the first line drill.

```asm
; Source    M   X   Instruction       Interpretation
3F:EA29   8   8   LDA $0F
3F:EA2B   8   8   BIT #$40
3F:EA2D   8   8   BEQ $3F:EA38      ; Wait for marker bit 6.
3F:EA2F   8   8   JSR $EC02         ; Attempt selector three.
3F:EA32   8   8   DEC $3A           ; Decrement the cursor even if allocation failed.
3F:EA34   8   8   LDA #$06
3F:EA36   8   8   STA $03
3F:EA38   8   8   RTS
```

### 3F:EA39

Separate the release markers.

```asm
; Source    M   X   Instruction       Interpretation
3F:EA39   8   8   LDA $0F
3F:EA3B   8   8   BPL $3F:EA41      ; Require bit 7 before accepting another bit 6.
3F:EA3D   8   8   LDA #$08
3F:EA3F   8   8   STA $03           ; Advance to the second release state.
3F:EA41   8   8   RTS
```

### 3F:EA42

Request two line drills on one update.

```asm
; Source    M   X   Instruction       Interpretation
3F:EA42   8   8   LDA $0F
3F:EA44   8   8   BIT #$40
3F:EA46   8   8   BEQ $3F:EA54      ; Wait for bit 6 again.
3F:EA48   8   8   JSR $EC02         ; Attempt selector two.
3F:EA4B   8   8   DEC $3A
3F:EA4D   8   8   JSR $EC02         ; Attempt selector one regardless of the preceding allocation result.
3F:EA50   8   8   LDA #$0A
3F:EA52   8   8   STA $03           ; Enter the terminal wait.
3F:EA54   8   8   RTS
```

### 3F:EA55

Return from the volley to a wall-bound charge.

```asm
; Source    M   X   Instruction       Interpretation
3F:EA55   8   8   LDA $0F
3F:EA57   8   8   BPL $3F:EA41      ; Bit 7 clear leaves the action unchanged.
3F:EA59   8   8   INC $35           ; Set the forced-wall path by incrementing +$35.
3F:EA5B   8   8   STZ $3B           ; Clear the brake selector, substate and action.
3F:EA5D   8   8   STZ $03
3F:EA5F   8   8   STZ $02
3F:EA61   8   8   RTS
```

### 3F:EA62

Dispatch the spread volley.

```asm
; Source    M   X   Instruction       Interpretation
3F:EA62   8   8   LDX $03
3F:EA64   8   8   JMP ($EA67,X)     ; Three even offsets govern the spread.
```

### 3F:EA6D

Arm the spread cursor.

```asm
; Source    M   X   Instruction       Interpretation
3F:EA6D   8   8   JSL $02E13F       ; Face the player.
3F:EA71   8   8   LDA #$03
3F:EA73   8   8   STA $3A           ; Start at selector three while retaining the prior braking script.
3F:EA75   8   8   LDA #$02
3F:EA77   8   8   STA $03
3F:EA79   8   8   RTS
```

### 3F:EA7A

Allocate on the current script marker.

```asm
; Source    M   X   Instruction       Interpretation
3F:EA7A   8   8   LDA $0F
3F:EA7C   8   8   BIT #$40
3F:EA7E   8   8   BEQ $3F:EA91      ; Require bit 6.
3F:EA80   8   8   JSR $EC1A         ; Attempt up to three spread requests.
3F:EA83   8   8   LDA #$03
3F:EA85   8   8   STA $3D           ; Write three even if the helper returned early on allocation failure.
3F:EA87   8   8   LDA #$70
3F:EA89   8   8   JSL $01802B
3F:EA8D   8   8   LDA #$04
3F:EA8F   8   8   STA $03           ; Select terminal wait.
3F:EA91   8   8   RTS
```

### 3F:EA92

Leave the spread on the terminal flag.

```asm
; Source    M   X   Instruction       Interpretation
3F:EA92   8   8   LDA $0F
3F:EA94   8   8   BPL $3F:EA99      ; Return if bit 7 is clear.
3F:EA96   8   8   JMP $EB94         ; Enter recovery.
```

### 3F:EA99

Wait without a state change.

```asm
; Source    M   X   Instruction       Interpretation
3F:EA99   8   8   RTS               ; Return to the post-action checks.
```

### 3F:EA9A

Resolve ordinary stagger.

```asm
; Source    M   X   Instruction       Interpretation
3F:EA9A   8   8   DEC $39
3F:EA9C   8   8   BNE $3F:EAA9      ; Wait for the countdown set at $3F:E804.
3F:EA9E   8   8   LDA #$1E
3F:EAA0   8   8   STA $39
3F:EAA2   8   8   LDA #$5A
3F:EAA4   8   8   STA $37           ; Load a 90-tick flash after resetting the timer to 30.
3F:EAA6   8   8   JMP $EBA1         ; Choose immediately without the player-state gate.
```

### 3F:EAA9

Defer a reaction.

```asm
; Source    M   X   Instruction       Interpretation
3F:EAA9   8   8   RTS               ; Return to the post-action checks.
```

### 3F:EAAA

Restore the staggered rush.

```asm
; Source    M   X   Instruction       Interpretation
3F:EAAA   8   8   JSL $13F7FC
3F:EAAE   8   8   BCS $3F:EAA9      ; Wait for the transition helper to return carry clear.
3F:EAB0   8   8   LDA #$03
3F:EAB2   8   8   STA $26           ; Restore ordinary damage.
3F:EAB4   8   8   LDA #$18
3F:EAB6   8   8   STA $28
3F:EAB8   8   8   STA $1F57         ; Set both receiver bytes to $18.
3F:EABB   8   8   JMP $EBA1         ; Go straight to selection without checking the terminal pose.
```

### 3F:EABE

Start recovery once the player is available.

```asm
; Source    M   X   Instruction       Interpretation
3F:EABE   8   8   LDA $03
3F:EAC0   8   8   BNE $3F:EAD5      ; An existing countdown skips the two player gates.
3F:EAC2   8   8   LDA $09DA
3F:EAC5   8   8   CMP #$74
3F:EAC7   8   8   BEQ $3F:EAD4      ; State $74 keeps waiting.
3F:EAC9   8   8   LDA $0A43
3F:EACC   8   8   BNE $3F:EAD4      ; Nonzero $0A43 also delays startup.
3F:EACE   8   8   INC $03           ; Use one as the armed flag. This particular substate is not a table offset.
3F:EAD0   8   8   LDA #$1E
3F:EAD2   8   8   STA $39           ; Start 30 ticks without decrementing on the same update.
3F:EAD4   8   8   RTS
```

### 3F:EAD5

Finish the recovery delay.

```asm
; Source    M   X   Instruction       Interpretation
3F:EAD5   8   8   DEC $39
3F:EAD7   8   8   BNE $3F:EAD4      ; Wait until zero.
3F:EAD9   8   8   LDA #$00
3F:EADB   8   8   STA $36           ; Clear the restraint latch.
3F:EADD   8   8   LDA #$03
3F:EADF   8   8   STA $26           ; Restore contact three.
3F:EAE1   8   8   JMP $EBA1         ; Select the next attack.
```

### 3F:EAE4

Dispatch defeat using the old drill cursor.

```asm
; Source    M   X   Instruction       Interpretation
3F:EAE4   8   8   LDX $3A
3F:EAE6   8   8   JMP ($EAE9,X)     ; Offsets zero, two and four select setup, continuation and result.
```

### 3F:EAEF

Begin defeat.

```asm
; Source    M   X   Instruction       Interpretation
3F:EAEF   8   8   LDX #$1F
3F:EAF1   8   8   LDA $7FCAC0,X
3F:EAF5   8   8   STA $0480,X       ; Restore the 32-byte block saved during entry.
3F:EAF8   8   8   DEX
3F:EAF9   8   8   BPL $3F:EAF1
3F:EAFB   8   8   LDA #$01
3F:EAFD   8   8   STA $00A1         ; Mark the display state pending.
3F:EB00   8   8   STZ $0B           ; Clear the parameter.
3F:EB02   8   8   JML $02E0BA       ; $02:E0BA advances +$3A twice, writes 60 at +$39, clears the boss pointer and requests control lock.
```

### 3F:EB06

Run the defeat continuation.

```asm
; Source    M   X   Instruction       Interpretation
3F:EB06   8   8   JML $02E0E6       ; $02:E0E6 decrements +$39 while nonzero. Later it calls $3F:E1C9 and advances +$3A twice only when +$34 has bit 7 set.
```

### 3F:EB0A

Resolve a normal-stage result.

```asm
; Source    M   X   Instruction       Interpretation
3F:EB0A   8   8   JSL $04D8CF       ; $04:D8CF compares $1FAE against $0C and returns with those flags.
3F:EB0E   8   8   BEQ $3F:EB1A      ; The rematch leaves the ordinary stage flag untouched.
3F:EB10   8   8   LDA #$FF
3F:EB12   8   8   STA $1FCA         ; Set the complete byte to $FF, not just bit 6.
3F:EB15   8   8   INC $1F36         ; Increment the stage transition byte.
3F:EB18   8   8   BRA $3F:EB23
```

### 3F:EB1A

Resolve the rematch or finish either result.

```asm
; Source    M   X   Instruction       Interpretation
3F:EB1A   8   8   JSL $04D8E1       ; $04:D8E1 writes $01 to $1FB5 and $80 to $1F36.
3F:EB1E   8   8   LDA #$40
3F:EB20   8   8   TSB $1FDA         ; Set bit 6 of the rematch completion byte without disturbing other bits.
3F:EB23   8   8   JML $02D928       ; Both outcomes remove the slot without the marker-rearm prelude.
```

### 3F:EB27

Choose facing after an earlier impact.

```asm
; Source    M   X   Instruction       Interpretation
3F:EB27   8   8   LDA $2B
3F:EB29   8   8   BIT #$03
3F:EB2B   8   8   BEQ $3F:EB3C      ; Without lateral contact turn toward the player.
3F:EB2D   8   8   LDA $11
3F:EB2F   8   8   ASL A
3F:EB30   8   8   EOR $05           ; Compare the shifted facing bit with bit 7 of the low X byte using EOR.
3F:EB32   8   8   BMI $3F:EB40      ; An unequal pair preserves facing.
3F:EB34   8   8   LDA $11
3F:EB36   8   8   EOR #$40          ; Otherwise reverse bit 6.
3F:EB38   8   8   STA $11
3F:EB3A   8   8   BRA $3F:EB40
```

### 3F:EB3C

Convert facing to horizontal speed.

```asm
; Source    M   X   Instruction       Interpretation
3F:EB3C   8   8   JSL $02E13F       ; Call the facing helper on a clear path.
3F:EB40   8   8   STZ $1A           ; Zero the fractional velocity byte.
3F:EB42   8   8   LDA $11
3F:EB44   8   8   BIT #$40
3F:EB46   8   8   BEQ $3F:EB4C      ; Clear bit 6 selects -4.
3F:EB48   8   8   LDA #$04          ; Set bit 6 selects +4.
3F:EB4A   8   8   BRA $3F:EB4E
```

### 3F:EB4C

Gate the optional brake draw.

```asm
; Source    M   X   Instruction       Interpretation
3F:EB4C   8   8   LDA #$FC
3F:EB4E   8   8   STA $1B           ; Store the signed speed high byte.
3F:EB50   8   8   EOR $05
3F:EB52   8   8   BIT #$80
3F:EB54   8   8   BNE $3F:EB63      ; If its sign differs from low X bit 7, clear the brake selector.
3F:EB56   8   8   LDA $3B
3F:EB58   8   8   BNE $3F:EB63      ; An existing selector also suppresses the draw and clears the selector.
3F:EB5A   8   8   JSL $04BE35       ; Draw only with matching bits and a zero selector.
3F:EB5E   8   8   AND #$01
3F:EB60   8   8   STA $3B           ; Keep just the low random bit.
3F:EB62   8   8   RTS
```

### 3F:EB63

Disallow braking this time.

```asm
; Source    M   X   Instruction       Interpretation
3F:EB63   8   8   STZ $3B           ; Zero selects the wall probe during travel.
3F:EB65   8   8   RTS
```

### 3F:EB66

Release an impact restraint on grounding.

```asm
; Source    M   X   Instruction       Interpretation
3F:EB66   8   8   LDA $36
3F:EB68   8   8   BEQ $3F:EB78      ; A clear latch selects the acquisition check.
3F:EB6A   8   8   LDA $0A03
3F:EB6D   8   8   BIT #$04
3F:EB6F   8   8   BEQ $3F:EB87      ; Bit 2 clear retains restraint.
3F:EB71   8   8   STZ $36           ; Clear the latch before the release call.
3F:EB73   8   8   JSL $04D1EF
3F:EB77   8   8   RTS
```

### 3F:EB78

Acquire restraint during impact.

```asm
; Source    M   X   Instruction       Interpretation
3F:EB78   8   8   LDA $09DA
3F:EB7B   8   8   CMP #$12
3F:EB7D   8   8   BNE $3F:EB87      ; Only player state $12 sets the latch.
3F:EB7F   8   8   LDA #$01
3F:EB81   8   8   STA $36
3F:EB83   8   8   JSL $04D1CA       ; Request the lock.
3F:EB87   8   8   RTS
```

### 3F:EB88

Service a player left in the locked state.

```asm
; Source    M   X   Instruction       Interpretation
3F:EB88   8   8   LDA $09DA
3F:EB8B   8   8   CMP #$1E
3F:EB8D   8   8   BNE $3F:EB93      ; Only player state $1E reaches the release helper.
3F:EB8F   8   8   JSL $04D1EF       ; Attempt release when the local latch is clear.
3F:EB93   8   8   RTS
```

### 3F:EB94

Enter the common recovery gate.

```asm
; Source    M   X   Instruction       Interpretation
3F:EB94   8   8   LDA #$0C
3F:EB96   8   8   STA $02           ; Select action $0C.
3F:EB98   8   8   STZ $03           ; Clear the timer-armed flag.
3F:EB9A   8   8   LDA #$00
3F:EB9C   8   8   JSL $04B967       ; Select script zero.
3F:EBA0   8   8   RTS
```

### 3F:EBA1

Choose the next action according to masked HP and available reservations.

```asm
; Source    M   X   Instruction       Interpretation
3F:EBA1   8   8   LDA $27
3F:EBA3   8   8   AND #$7F          ; Ignore HP bit 7.
3F:EBA5   8   8   CMP #$0C
3F:EBA7   8   8   BMI $3F:EBD6      ; With the masked range, BMI means HP below twelve. That bypasses both random reads here.
3F:EBA9   8   8   JSL $04BE35       ; First draw supplies two bits.
3F:EBAD   8   8   AND #$03
3F:EBAF   8   8   BEQ $3F:EBC9      ; Zero attempts the line volley.
3F:EBB1   8   8   JSL $04BE35       ; Only a nonzero first result draws the next bit.
3F:EBB5   8   8   AND #$01
3F:EBB7   8   8   BEQ $3F:EBC2      ; A zero bit clears the selector.
3F:EBB9   8   8   LDA #$01
3F:EBBB   8   8   STA $3B
3F:EBBD   8   8   STZ $02           ; Set action and substate to zero for a normal charge.
3F:EBBF   8   8   STZ $03
3F:EBC1   8   8   RTS
```

### 3F:EBC2

Choose a normal charge with the selector clear.

```asm
; Source    M   X   Instruction       Interpretation
3F:EBC2   8   8   STZ $3B           ; Reset +$3B, the action and its substate.
3F:EBC4   8   8   STZ $02
3F:EBC6   8   8   STZ $03
3F:EBC8   8   8   RTS
```

### 3F:EBC9

Admit a line volley only with no outstanding drills.

```asm
; Source    M   X   Instruction       Interpretation
3F:EBC9   8   8   LDA $3D
3F:EBCB   8   8   BNE $3F:EBC2      ; An outstanding count forces a charge.
3F:EBCD   8   8   STZ $3B
3F:EBCF   8   8   STZ $03
3F:EBD1   8   8   LDA #$04
3F:EBD3   8   8   STA $02           ; Select action four.
3F:EBD5   8   8   RTS
```

### 3F:EBD6

Choose below twelve HP.

```asm
; Source    M   X   Instruction       Interpretation
3F:EBD6   8   8   LDA $3B
3F:EBD8   8   8   BNE $3F:EBC9      ; A nonzero selector checks the same volley admission gate.
3F:EBDA   8   8   LDA #$02
3F:EBDC   8   8   STA $02           ; Zero selects action two, the armored rush.
3F:EBDE   8   8   STZ $03
3F:EBE0   8   8   RTS
```

### 3F:EBE1

Create the carry object only on successful overlap allocation.

```asm
; Source    M   X   Instruction       Interpretation
3F:EBE1   8   8   REP #$10
3F:EBE3   8  16   JSL $02D8DE       ; Try one of the eight projectile slots with word indexes.
3F:EBE7   8  16   BNE $3F:EBFF      ; Failure skips the child writes.
3F:EBE9   8  16   JSR $EC48         ; Initialize a common drill.
3F:EBEC   8  16   LDA #$02
3F:EBEE   8  16   STA $003C,X       ; Set role offset two.
3F:EBF1   8  16   REP #$20
3F:EBF3  16  16   LDA $09DD
3F:EBF6  16  16   STA $0005,X       ; Replace the body X with player X.
3F:EBF9  16  16   LDA $09E0
3F:EBFC  16  16   STA $0008,X       ; Replace Y with the player word.
```

### 3F:EBFF

Normalize widths after allocation.

```asm
; Source    M   X   Instruction       Interpretation
3F:EBFF  16  16   SEP #$30          ; Restore both byte widths. Some paths arrive with byte A and others with word A.
3F:EC01   8   8   RTS
```

### 3F:EC02

Allocate one line drill.

```asm
; Source    M   X   Instruction       Interpretation
3F:EC02   8   8   REP #$10
3F:EC04   8  16   JSL $02D8DE
3F:EC08   8  16   BNE $3F:EBFF      ; A nonzero status returns through the shared width restore.
3F:EC0A   8  16   JSR $EC48         ; Fill the common child fields.
3F:EC0D   8  16   STZ $003C,X       ; Set role zero.
3F:EC10   8  16   LDA $3A
3F:EC12   8  16   STA $000B,X       ; Pass the descending selector at child +$0B.
3F:EC15   8  16   BRA $3F:EBFF
```

### 3F:EC1A

Allocate the next spread drill.

```asm
; Source    M   X   Instruction       Interpretation
3F:EC1A   8   8   REP #$10
3F:EC1C   8  16   JSL $02D8DE
3F:EC20   8  16   BNE $3F:EBFF      ; The first failed reservation exits the entire loop.
3F:EC22   8  16   JSR $EC48         ; Create a drill with integer body coordinates.
3F:EC25   8  16   LDA $11
3F:EC27   8  16   BIT #$40
3F:EC29   8  16   BEQ $3F:EC2F      ; Clear facing selects -4.
3F:EC2B   8  16   LDA #$04          ; Set facing selects +4.
3F:EC2D   8  16   BRA $3F:EC31
```

### 3F:EC2F

Adjust only the low byte of X and consume a spread selector.

```asm
; Source    M   X   Instruction       Interpretation
3F:EC2F   8  16   LDA #$FC
3F:EC31   8  16   CLC
3F:EC32   8  16   ADC $0005,X       ; Add in byte mode without carrying into X high.
3F:EC35   8  16   STA $0005,X
3F:EC38   8  16   LDA #$04
3F:EC3A   8  16   STA $003C,X       ; Choose role four.
3F:EC3D   8  16   LDA $3A
3F:EC3F   8  16   STA $000B,X       ; Write the current selector.
3F:EC42   8  16   DEC $3A
3F:EC44   8  16   BNE $3F:EC1A      ; Repeat after success until the cursor reaches zero.
3F:EC46   8  16   BRA $3F:EBFF
```

### 3F:EC48

Write the common projectile record.

```asm
; Source    M   X   Instruction       Interpretation
3F:EC48   8  16   REP #$10
3F:EC4A   8  16   LDA #$41
3F:EC4C   8  16   STA $0000,X       ; Set active flags $41.
3F:EC4F   8  16   LDA #$26
3F:EC51   8  16   STA $000A,X       ; Write projectile ID $26.
3F:EC54   8  16   STZ $0001,X       ; Initialize main state zero.
3F:EC57   8  16   LDA $18
3F:EC59   8  16   STA $0018,X
3F:EC5C   8  16   LDA $16
3F:EC5E   8  16   STA $0016,X
3F:EC61   8  16   LDA $11
3F:EC63   8  16   ORA $38           ; Merge the stored mask and add two.
3F:EC65   8  16   INC A
3F:EC66   8  16   INC A
3F:EC67   8  16   STA $0011,X
3F:EC6A   8  16   REP #$20
3F:EC6C  16  16   LDA $05
3F:EC6E  16  16   STA $0005,X       ; Copy integer X and Y without overwriting the fractional bytes.
3F:EC71  16  16   LDA $08
3F:EC73  16  16   STA $0008,X
3F:EC76  16  16   TDC               ; Read the actual body address from D.
3F:EC77  16  16   STA $0038,X       ; Publish the owner word at child +$38.
3F:EC7A  16  16   SEP #$20          ; Restore byte A, leaving X wide for caller-specific writes.
3F:EC7C   8  16   RTS
```

### 3F:EC7D

Gate a movement effect on the task clock.

```asm
; Source    M   X   Instruction       Interpretation
3F:EC7D   8   8   LDA $09CB
3F:EC80   8   8   AND #$03
3F:EC82   8   8   BNE $3F:ECA1      ; Only every fourth $09CB value passes.
3F:EC84   8   8   REP #$20
3F:EC86  16   8   LDA #$001C
3F:EC89  16   8   STA $0000         ; Set four scratch words to $001C, $0014, zero and $00C0.
3F:EC8C  16   8   LDA #$0014
3F:EC8F  16   8   STA $0002
3F:EC92  16   8   STZ $0004
3F:EC95  16   8   LDA #$00C0
3F:EC98  16   8   STA $0006
3F:EC9B  16   8   SEP #$20
3F:EC9D   8   8   JSL $02DF8A       ; Request the effect after restoring byte A.
3F:ECA1   8   8   RTS
```

### 80:DB00

Resolve the rematch pad ID in the type zero directory.

```asm
; Source    M   X   Instruction       Interpretation
80:DB00   8   8   LDA $0A
80:DB02   8   8   ASL A
80:DB03   8   8   TAX
80:DB04   8   8   JMP ($F49B,X)     ; ID $0D doubled gives byte offset $1A from $F49B.
```

### 80:F504

Call the rematch pad controller.

```asm
; Source    M   X   Instruction       Interpretation
80:F504   8   8   JSL $01EBB8       ; The pad handler is independent of the boss actor.
80:F508   8   8   RTS
```

### 01:EBB8

Distinguish rematch pads from the stage nine transporter.

```asm
; Source    M   X   Instruction       Interpretation
01:EBB8   8   8   LDX $01
01:EBBA   8   8   BNE $01:EBFE      ; An initialized pad enters the secondary dispatch.
01:EBBC   8   8   INC $01
01:EBBE   8   8   REP #$20
01:EBC0  16   8   LDA #$D846
01:EBC3  16   8   STA $20           ; Install a contact pointer.
01:EBC5  16   8   SEP #$20
01:EBC7   8   8   LDA $0A
01:EBC9   8   8   CMP #$1A
01:EBCB   8   8   BNE $01:EBF3      ; ID $0D is not $1A and therefore selects the completion mask test.
```

### 01:EBF3

Check completion with the original parameter.

```asm
; Source    M   X   Instruction       Interpretation
01:EBF3   8   8   LDX $0B
01:EBF5   8   8   LDA $D849,X       ; Parameter seven selects $06:D850 = $40 without subtracting one here.
01:EBF8   8   8   BIT $1FDA
01:EBFB   8   8   BNE $01:EBE6      ; A completed rematch branches to the removal tail at $01:EBE6.
01:EBFD   8   8   RTL
```

### 01:EBFE

Dispatch the pad by state.

```asm
; Source    M   X   Instruction       Interpretation
01:EBFE   8   8   LDX $02
01:EC00   8   8   JMP ($EC03,X)     ; The fourth word selects the actual room write.
```

### 01:EC0B

Recheck completion and player contact.

```asm
; Source    M   X   Instruction       Interpretation
01:EC0B   8   8   LDX $0B
01:EC0D   8   8   LDA $D849,X
01:EC10   8   8   BIT $1FDA
01:EC13   8   8   BNE $01:EC4B      ; A set bit blocks reuse.
01:EC15   8   8   LDA $0A60
01:EC18   8   8   BNE $01:EC4B      ; Wait for $0A60 to clear.
01:EC1A   8   8   REP #$10
01:EC1C   8  16   LDX #$09D8
01:EC1F   8  16   JSL $04CC5C       ; Check contact with the player slot at $09D8.
01:EC23   8  16   SEP #$10
01:EC25   8   8   BCC $01:EC4B      ; Carry clear rejects contact.
01:EC27   8   8   LDA $0A
01:EC29   8   8   CMP #$1A
01:EC2B   8   8   BNE $01:EC35      ; ID $0D bypasses the $1A-specific test.
```

### 01:EC35

Center the player on the pad.

```asm
; Source    M   X   Instruction       Interpretation
01:EC35   8   8   LDA #$02
01:EC37   8   8   STA $02           ; Enter substate two.
01:EC39   8   8   REP #$20
01:EC3B  16   8   LDA $05
01:EC3D  16   8   STA $09DD         ; Transfer both integer position words to the player.
01:EC40  16   8   LDA $08
01:EC42  16   8   STA $09E0
01:EC45  16   8   SEP #$20
01:EC47   8   8   JSL $04D1CA       ; Request control lock.
01:EC4B   8   8   RTL
```

### 01:EC4C

Wait for ground before starting the transition.

```asm
; Source    M   X   Instruction       Interpretation
01:EC4C   8   8   LDA $0A03
01:EC4F   8   8   BIT #$04
01:EC51   8   8   BEQ $01:EC71      ; Player bit 2 must be set.
01:EC53   8   8   LDA $0A
01:EC55   8   8   CMP #$1A
01:EC57   8   8   BNE $01:EC5E      ; Skip the $1A-only write for this rematch pad.
01:EC59   8   8   LDA #$02
01:EC5B   8   8   TSB $1F5D
01:EC5E   8   8   LDA #$04
01:EC60   8   8   STA $02           ; Select substate four.
01:EC62   8   8   STZ $26
01:EC64   8   8   REP #$20
01:EC66  16   8   LDA $1E5D
01:EC69  16   8   STA $1E6E         ; Pin both horizontal limits to the current camera X.
01:EC6C  16   8   STA $1E70
01:EC6F  16   8   SEP #$20
01:EC71   8   8   RTL
```

### 01:EC72

Arm the final phase after 24 counts.

```asm
; Source    M   X   Instruction       Interpretation
01:EC72   8   8   INC $26
01:EC74   8   8   LDA $26
01:EC76   8   8   CMP #$18
01:EC78   8   8   BCC $01:EC8D      ; Earlier updates branch to the position oscillation.
01:EC7A   8   8   LDA #$06
01:EC7C   8   8   STA $02           ; Select substate six.
01:EC7E   8   8   LDA #$18
01:EC80   8   8   STA $10           ; Install a 24-tick countdown.
01:EC82   8   8   JSL $04D19E       ; Invoke the shared transition helper.
01:EC86   8   8   INC $0A07
01:EC89   8   8   STZ $09E6
01:EC8C   8   8   RTL
```

### 01:ECB3

Write the rematch room checked at $3F:E631.

```asm
; Source    M   X   Instruction       Interpretation
01:ECB3   8   8   DEC $10
01:ECB5   8   8   BNE $01:EC8D      ; Nonzero countdown branches to the position oscillation.
01:ECB7   8   8   LDX $0B
01:ECB9   8   8   DEX               ; Parameter seven becomes table index six.
01:ECBA   8   8   LDA $D86A,X       ; $06:D870 gives checkpoint eight.
01:ECBD   8   8   STA $1FB5
01:ECC0   8   8   LDA $D876,X       ; $06:D87C gives room $0A.
01:ECC3   8   8   STA $1FE0         ; Write the room before requesting transition.
01:ECC6   8   8   LDA #$80
01:ECC8   8   8   STA $1F36         ; Request the transition with $80.
01:ECCB   8   8   RTL
```

### 80:F9F7

Enter the projectile from the ID $26 bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F9F7   8   8   JSL $08AB9B       ; The projectile table word at $80:F924 selects this veneer.
80:F9FB   8   8   RTS
```

### 08:AB9B

Select a projectile main state.

```asm
; Source    M   X   Instruction       Interpretation
08:AB9B   8   8   LDX $01
08:AB9D   8   8   JMP ($ABA0,X)     ; Index the bank $08 state table.
```

### 08:ABAC

Initialize the new drill.

```asm
; Source    M   X   Instruction       Interpretation
08:ABAC   8   8   LDA #$02
08:ABAE   8   8   STA $01           ; Set main state two.
08:ABB0   8   8   STZ $02           ; Clear action and substate.
08:ABB2   8   8   STZ $03
08:ABB4   8   8   LDA #$0D
08:ABB6   8   8   STA $28           ; Set receiver $0D.
08:ABB8   8   8   RTL
```

### 08:ABCF

Check the global boss state before role dispatch.

```asm
; Source    M   X   Instruction       Interpretation
08:ABCF   8   8   LDA $1F54
08:ABD2   8   8   CMP #$04
08:ABD4   8   8   BNE $08:ABDF      ; If the published main state is not four, continue with the role.
08:ABD6   8   8   STA $01
08:ABD8   8   8   LDA #$06
08:ABDA   8   8   STA $3C           ; Otherwise replace the role with six and go directly to removal.
08:ABDC   8   8   JMP $AE15
```

### 08:ABDF

Choose the role through the body-provided byte offset.

```asm
; Source    M   X   Instruction       Interpretation
08:ABDF   8   8   LDX $3C
08:ABE1   8   8   JMP ($ABE4,X)     ; Read a bank $08 word using +$3C.
```

### 08:AE02

Return one reservation without underflow.

```asm
; Source    M   X   Instruction       Interpretation
08:AE02   8   8   REP #$10
08:AE04   8  16   LDX $38           ; Use the owner word supplied at $3F:EC77.
08:AE06   8  16   LDA $003D,X
08:AE09   8  16   BEQ $08:AE0E      ; Leave an already-zero count intact.
08:AE0B   8  16   DEC $003D,X       ; Decrement one byte at owner +$3D.
08:AE0E   8  16   SEP #$10
08:AE10   8   8   LDA #$04
08:AE12   8   8   STA $01           ; Schedule state four on the drill.
08:AE14   8   8   RTS
```

## Sources

- `MegaEDXCore/MegaEDX/MMXCore.cs`
- `EnemyExtractor/RomImage.cs`
- `docs/bosses/review/X3-TunnelRhino.md`
- `docs/bosses/encounters/X3-TunnelRhino.md`
- `docs/bosses/review/tunnel-rhino/README.md`
- `docs/bosses/review/tunnel-rhino/Drills.md`
- `docs/bosses/review/tunnel-rhino/Contact.md`
- `XSharp.Bosses.X3/Controllers/TunnelRhinoControl.cs`
- `XSharp.Bosses.X3/TunnelRhino.cs`
- `XSharp.Bosses.X3/Module.cs`
- `docs/levels/native-stage-variants.md`
- `docs/parity/native-checkpoints/README.md`
- `XSharp.LevelSandbox/Assets/Levels/X3/07.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X3/12.xlevel`

## Open questions

- XSharp.Bosses.X3/Module.cs returns null for this registration when the variant is nonzero or CurrentStage equals 12. TunnelRhinoControl.Tick has a separate rematch predicate, but the registered callback excludes the packaged rematch. No alternate host route is established here. The packaged stage 12 checkpoint list also contains only IDs 0, 1 and 2. Restoring the native rematch requires the checkpoint-eight route as well as the room selector.
- Static evidence only. The pad chain does not establish a completed round trip or exact frame timing. Player-control requests can fail their own gates. The attack helpers consume external collision, script and RNG state.
- The slot counter can remain nonzero after partial allocation. The reviewed removal path decrements it for a retiring drill. Additional child physics, offscreen scheduling and simultaneous contacts were not replayed.
- The three bytes at $3F:EC17..EC19 lie between an unconditional branch and the spread entry. No direct reference was identified in the reviewed bank, so they are not counted as executed instructions.
