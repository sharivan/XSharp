# X2 — Capsule admission, stage 7 state and Shoryuken routing

X2 USA SHA-1 637079014421563283CDED6AEAA0604597B2E33C. Type 3 ID $4D resolves through $80:FC28 and $80:FDDB. The five records have subtype zero. Stage, inventory and health drive the controller. Markers for stages 1, 6 and 7 differ from the installed body coordinates. Stage 11 uses the Arms index but has distinct admission and a separate ownership write. The initialization at $29:9358 sets active offset $02 before the stage 7 camera branch. No write in that branch selects the rising state at offset zero. This differs from the managed stage 7 initialization. The body saves four camera words and a separate $5C actor restores them. The earlier capsule study covers the overlay award and acquisition in depth.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Enemy slot | +$01 | 1 | Even routine offset 0 initialize, 2 active, 4 local removal. The pool uses a $40-byte stride. | `29:9300`, `29:96C6`, `80:D1D8` |
| Enemy slot | +$02 | 1 | Even offset 0 rise, 2 idle, 4 camera and opening, 6 open, 8 acquisition. Initialization explicitly chooses 2. | `29:9358`, `29:93CB`, `29:943B`, `29:94D0`, `29:94FC` |
| Enemy slot | +$03 | 1 | Phase-local latch or word-table byte offset, including acquisition offsets 0 through $10 in steps of two. | `29:93E2`, `29:9485`, `29:950B`, `29:9677` |
| Enemy slot | +$05 | 2 | Integer X overwritten from stage data and later copied to the player and hologram. | `29:9368`, `29:9528`, `29:97DF` |
| Enemy slot | +$08 | 2 | Integer Y overwritten from stage data. The hologram receives Y plus 10. | `29:936D`, `29:97D7`, `29:97DC` |
| Enemy slot | +$0F | 1 | Low nibble selects a byte offset for the two collider pairs. Bit 7 ends opening. | `29:9350`, `29:939E`, `29:93B3`, `29:94CA` |
| Enemy slot | +$20 | 2 | DB-relative collision pointer. Outer and inner contacts use $D6E9 and $D6ED. | `29:9372`, `29:93A6`, `29:93BC`, `29:9425`, `29:94EE` |
| Enemy slot | +$2C | 1 | Bit 7 suppresses the crush branch in the shared solid helper. | `29:939A` |
| Enemy slot | +$33 | 1 | Update countdown loaded with 20, 255, 128, 30, 30 and 60 in sequence. | `29:9540`, `29:95A4`, `29:95CE`, `29:95F0`, `29:961B`, `29:962D` |
| Enemy slot | +$34 | 3 | Three bytes for intensity 1..7, burst countdown and intensity-change divider. | `29:95BC`, `29:96D4`, `29:96DF`, `29:9737`, `29:9744` |
| Enemy slot | +$37 | 4 | Secondary countdown, reload interval 1..8, cycle index and period-change divider. | `29:9771`, `29:9775`, `29:9779`, `29:9791` |
| Enemy slot | +$3B | 4 | Exit-script cursor, remaining duration and a two-byte held-input word. | `29:963F`, `29:9660`, `29:966B`, `29:9698`, `29:969D` |
| Low WRAM | $1FAD | 1 | Stage index 1 Body, 6 Helmet, 7 Legs, 8 Arms, 11 special. All five source parameters are zero. | `29:930B`, `29:935C`, `29:9762`, `01:CE0A` |
| Low WRAM | $1FB1 | 1 | Bit 7 is Shoryuken ownership. Reject at initialization and set from the special overlay branch. | `29:9312`, `29:9315`, `01:CE13` |
| Low WRAM | $1FD0 | 1 | Armor bits in the low nibble and tank flags in the high nibble. Stage 11 requires every bit. | `29:9317`, `29:9333` |
| Low WRAM | $1FD3 | 1 | All eight heart flags must be set on stage 11. | `29:931A`, `29:931D` |
| Low WRAM | $09FF | 1 | Health masked with $7F must equal decimal 32 on stage 11. | `29:9321`, `29:9324`, `29:9326` |
| Low WRAM | $1F53 | 1 | Accepted stage 7 writes the stage number here without changing the local phase. | `29:9382` |
| Low WRAM | $1F27 | 2 | Adjacent scheduler bytes read as one word on the stage 7 return from initialization. The ordinary byte-width path reads just the first. | `80:D1D0`, `29:9385`, `29:938D` |
| WRAM | $7F:F000 | 8 | Four saved camera words from $1E6E, $1E70, $1E78 and $1E7E. Restored by the closing child. | `29:9448`, `29:944F`, `29:9456`, `29:945D`, `29:B513`, `29:B51A`, `29:B521`, `29:B528` |
| WRAM | $7F:F008 | 6 | Backup of the six control bytes at $7E:FFC0 during the scripted exit. | `29:964B`, `29:9687`, `29:968B` |
| ROM DB $06 | $D6F1 | 48 | Stage-indexed XY word pairs, four bytes each through stage 11. Markers to bodies in pixels are 1 (1568,1154) to (1600,1154), 6 (3744,1408) to (3744,1426), 7 (7112,4818) to (7112,4802). Stages 8 and 11 retain (1480,658) and (1664,2898). | `29:9365`, `29:936A` |
| ROM DB $06 | $D721 | 12 | One byte per stage through 11. Stages 1, 6, 7, 8, 11 select indexes 2, 0, 3, 1, 1. Other entries are not validated routes. | `29:932D`, `29:9768` |
| ROM DB $06 | $D7DF | 4 | Four ownership masks $01, $02, $04, $08 in Helmet, Arms, Body and Legs order. | `29:9330` |
| ROM DB $06 | $D79F | 48 | Four-byte camera XY targets. Stages 1, 6, 7, 8 and 11 use (1408,1024), (3680,1280), (6912,4640), (1280,512) and (1536,2816). | `29:946A`, `29:9475`, `29:949B` |
| ROM DB $06 | $D72D | 12 | Stage-indexed relative byte offsets to duration and held-word triples. Stage 11 starts at +$45 with seven records totaling 84 updates and a terminator at +$5A. Counting initialization and sentinel yields 609 scheduled acquisition calls. | `29:9667`, `29:966E`, `29:9671`, `29:9695`, `29:969A` |
| ROM DB $06 | $D6C9 | 40 | Ten four-byte boxes with signed offsets and unsigned half-extents. Last two are outer (0,8,34,27) and inner (0,10,2,20). | `29:936F`, `29:93A3`, `29:93B9`, `29:9425`, `29:94EE` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:D1CE` | `11 D2` | `80` | `80:D211` | `80:D1CD` | The normal dispatcher eventually returns here through the bridge's RTS. |
| `80:FDDC` | `00 93 29` | encoded | `29:9300` | `80:FDDB` | The directory word selects this long call to $29:9300. |
| `29:9339` | `5C DB 00` | encoded | `00:DB5C` | `29:9338` | Reject by local slot cleanup without rearming the linked camera row. |
| `29:933D` | `22 DA 00` | encoded | `00:DA22` | `29:933C` | The shared initializer sets main routine two and returns byte widths. |
| `29:938F` | `13 D8 00` | encoded | `00:D813` | `29:938E` | Carry clear requires camera-relative integer X in [-64,319] and Y in [-64,287]. |
| `29:9395` | `4B DB 00` | encoded | `00:DB4B` | `29:9394` | A miss uses linked release. This differs from the admission rejection's local cleanup. |
| `29:93A9` | `7F CC 08` | encoded | `08:CC7F` | `29:93A8` | The solid helper saves and restores status. |
| `29:93AD` | `B6 97` | `29` | `29:97B6` | `29:93AC` | Move this pointer forward 16 bytes for the secondary test. |
| `29:93B0` | `51 D6 08` | encoded | `08:D651` | `29:93AF` | Apply the companion contact flags. PHP and PLP preserve the caller's word A. |
| `29:93C3` | `B6 97` | `29` | `29:97B6` | `29:93C2` | Apply the same 16-byte displacement. |
| `29:93C6` | `51 D6 08` | encoded | `08:D651` | `29:93C5` | Run both pairs before reading the phase. |
| `29:93D1` | `B8 C9 08` | encoded | `08:C9B8` | `29:93D0` | Request presentation work. Animation advancement belongs to individual states. |
| `29:93D5` | `34 D8 00` | encoded | `00:D834` | `29:93D4` | Tail-call the wider submission-window check. |
| `29:93F9` | `87 DF 08` | encoded | `08:DF87` | `29:93F8` | Request shake with amplitude $40. |
| `29:9403` | `5C CB 08` | encoded | `08:CB5C` | `29:9402` | Probe before moving. |
| `29:9411` | `02 DA 00` | encoded | `00:DA02` | `29:9410` | Subtract velocity even on the transition update. |
| `29:9415` | `73 C6 08` | encoded | `08:C673` | `29:9414` | Tick the local animation. |
| `29:9422` | `90 C6 08` | encoded | `08:C690` | `29:9421` | Select the initial idle sequence once. |
| `29:942E` | `52 D7 08` | encoded | `08:D752` | `29:942D` | Request the shared contact test. |
| `29:9440` | `DD DC 08` | encoded | `08:DCDD` | `29:943F` | Start player control changes. |
| `29:9481` | `73 C6 08` | encoded | `08:C673` | `29:9480` | Advance idle animation even on the trigger update. |
| `29:94C7` | `90 C6 08` | encoded | `08:C690` | `29:94C6` | Start sequence one and fall through. |
| `29:94D9` | `BF 97` | `29` | `29:97BF` | `29:94D8` | Tail-jump to the single allocation attempt for actor $5C. |
| `29:94DC` | `73 C6 08` | encoded | `08:C673` | `29:94DB` | Advance only while the marker is absent. |
| `29:97C0` | `E5 DA 00` | encoded | `00:DAE5` | `29:97BF` | The enemy allocator scans 15 records. It returns byte A and word X, with Z set on success. |
| `29:94E9` | `90 C6 08` | encoded | `08:C690` | `29:94E8` | Select sequence two. |
| `29:9507` | `73 C6 08` | encoded | `08:C673` | `29:9506` | Tick this state even on capture. |
| `29:9593` | `DD DC 08` | encoded | `08:DCDD` | `29:9592` | Run the player control helper before returning. |
| `29:95C2` | `D1 96` | `29` | `29:96D1` | `29:95C1` | Mode zero updates the particle clock before decrementing the phase timer. |
| `29:95DA` | `4B 97` | `29` | `29:974B` | `29:95D9` | Request direction zero. A failed allocation does not pause or rewind the countdown. |
| `29:95DF` | `71 97` | `29` | `29:9771` | `29:95DE` | Tail-call the second clock in mode zero. |
| `29:95E4` | `D1 96` | `29` | `29:96D1` | `29:95E3` | Mode one still updates particles on the last recede call. |
| `29:960F` | `71 97` | `29` | `29:9771` | `29:960E` | Mode one changes the period toward eight. |
| `29:9620` | `4B 97` | `29` | `29:974B` | `29:961F` | Request direction one for the outgoing overlay. |
| `29:9630` | `15 DD 08` | encoded | `08:DD15` | `29:962F` | Request the player exit action. |
| `29:96C9` | `73 C6 08` | encoded | `08:C673` | `29:96C8` | Advance this state once. |
| `29:96CE` | `5C DB 00` | encoded | `00:DB5C` | `29:96CD` | Main routine four clears the body without the linked-row reset. |
| `29:96E9` | `31 97` | `29` | `29:9731` | `29:96E8` | Increase toward seven. |
| `29:96EE` | `3E 97` | `29` | `29:973E` | `29:96ED` | Use a minimum of one. |
| `29:96F6` | `97 DA 00` | encoded | `00:DA97` | `29:96F5` | Search the 40 small records at $1818 with stride $20. X remains 16 bits. |
| `29:9713` | `42 CB 08` | encoded | `08:CB42` | `29:9712` | Consume one draw for each claimed record. |
| `29:974F` | `E5 DA 00` | encoded | `00:DAE5` | `29:974E` | The enemy search returns byte A and a word slot address. |
| `29:9785` | `AD 97` | `29` | `29:97AD` | `29:9784` | Mode one lengthens it. |
| `29:978A` | `A4 97` | `29` | `29:97A4` | `29:9789` | Shorten the period on the expanding branch. |
| `29:B50A` | `02 DD 08` | encoded | `08:DD02` | `29:B509` | Release player control. |
| `80:FE27` | `C4 B3 29` | encoded | `29:B3C4` | `80:FE26` | The enemy word at $80:FC46 selects this long call. |
| `29:B3D0` | `22 DA 00` | encoded | `00:DA22` | `29:B3CF` | Common setup selects routine two. |
| `29:B4EF` | `90 C6 08` | encoded | `08:C690` | `29:B4EE` | Begin the closing sequence. |
| `29:B4F4` | `73 C6 08` | encoded | `08:C673` | `29:B4F3` | Update before checking flags. |
| `80:FDE1` | `45 CD 01` | encoded | `01:CD45` | `80:FDE0` | The enemy word at $80:FC2A selects the overlay reviewed separately. Its part-one handler is included here. |
| `80:D1F2` | `1B D2` | `80` | `80:D21B` | `80:D1F1` | Skip position backup. |
| `80:D1FB` | `34 D8 00` | encoded | `00:D834` | `80:D1FA` | Use the submission path alone. |
| `80:FC28` | `DB FD` | `80` | `80:FDDB` | `80:D225` | ID $4D capsule body. |
| `80:FC2A` | `E0 FD` | `80` | `80:FDE0` | `80:D225` | ID $4E overlay. |
| `80:FC46` | `26 FE` | `80` | `80:FE26` | `80:D225` | ID $5C hologram. |
| `29:9305` | `0B 93` | `29` | `29:930B` | `29:9302` | Initialization. |
| `29:9307` | `8E 93` | `29` | `29:938E` | `29:9302` | Active body. |
| `29:9309` | `CD 96` | `29` | `29:96CD` | `29:9302` | Local removal. |
| `29:93D8` | `E2 93` | `29` | `29:93E2` | `29:93CD` | Conditional rise. |
| `29:93DA` | `19 94` | `29` | `29:9419` | `29:93CD` | Idle and outer contact. |
| `29:93DC` | `85 94` | `29` | `29:9485` | `29:93CD` | Opening dispatcher. |
| `29:93DE` | `E0 94` | `29` | `29:94E0` | `29:93CD` | Open and inner contact. |
| `29:93E0` | `0B 95` | `29` | `29:950B` | `29:93CD` | Acquisition dispatcher. |
| `29:948A` | `90 94` | `29` | `29:9490` | `29:9487` | Wait for camera. |
| `29:948C` | `BA 94` | `29` | `29:94BA` | `29:9487` | Start opening. |
| `29:948E` | `CA 94` | `29` | `29:94CA` | `29:9487` | Check opening marker. |
| `29:9510` | `22 95` | `29` | `29:9522` | `29:950D` | Align and initialize. |
| `29:9512` | `9A 95` | `29` | `29:959A` | `29:950D` | Warmup. |
| `29:9514` | `BF 95` | `29` | `29:95BF` | `29:950D` | Charge. |
| `29:9516` | `E1 95` | `29` | `29:95E1` | `29:950D` | Recede. |
| `29:9518` | `11 96` | `29` | `29:9611` | `29:950D` | First 30-tick wait. |
| `29:951A` | `23 96` | `29` | `29:9623` | `29:950D` | Second 30-tick wait. |
| `29:951C` | `34 96` | `29` | `29:9634` | `29:950D` | Release wait. |
| `29:951E` | `60 96` | `29` | `29:9660` | `29:950D` | Exit script. |
| `29:9520` | `BE 96` | `29` | `29:96BE` | `29:950D` | Wait for despawn. |
| `29:932E` | `21 D7` | `06` | `06:D721` | `29:932D` | Stage to part lookup. |
| `29:9331` | `DF D7` | `06` | `06:D7DF` | `29:9330` | Part to mask lookup. |
| `29:9366` | `F1 D6` | `06` | `06:D6F1` | `29:9365` | Body X base. |
| `29:936B` | `F3 D6` | `06` | `06:D6F3` | `29:936A` | Body Y base. |
| `29:9370` | `C9 D6` | `06` | `06:D6C9` | `29:936F` | Collision table base. |
| `29:946B` | `9F D7` | `06` | `06:D79F` | `29:946A` | Camera X base. |
| `29:9476` | `A1 D7` | `06` | `06:D7A1` | `29:9475` | Camera Y base. |
| `29:9668` | `2D D7` | `06` | `06:D72D` | `29:9667` | Relative exit offsets. |
| `29:9769` | `21 D7` | `06` | `06:D721` | `29:9768` | Overlay part lookup. |
| `29:B3C9` | `CF B3` | `29` | `29:B3CF` | `29:B3C6` | Hologram initialization. |
| `29:B3CB` | `16 B4` | `29` | `29:B416` | `29:B3C6` | Active hologram. |
| `29:B443` | `DE B4` | `29` | `29:B4DE` | `29:B418` | Hologram release. |
| `01:CDF9` | `0A CE` | `01` | `01:CE0A` | `01:CDF4` | Index one distinguishes stage 11. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D1C1

Enter the regular enemy slot pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D1C1   8   8   REP #$20
80:D1C3  16   8   LDA #$0D18        ; First slot $0D18. Records have stride $40.
80:D1C6  16   8   TCD               ; Direct page is the current enemy record.
80:D1C7  16   8   SEP #$30          ; A and indexes are bytes before dispatch.
80:D1C9   8   8   LDA $00
80:D1CB   8   8   BEQ $80:D1D0      ; Skip an inactive slot.
80:D1CD   8   8   JSR $D211         ; The normal dispatcher eventually returns here through the bridge's RTS.
```

### 80:D1D0

Trace the stage 7 word-width return specifically.

```asm
; Source    M   X   Instruction       Interpretation
80:D1D0  16   8   LDA $1F27         ; After $29:938A the accumulator remains 16 bits, so this load reads both $1F27 and $1F28. Byte returns from other stages read only $1F27.
80:D1D3  16   8   BNE $80:D1FE      ; A nonzero test redirects to alternate scheduling.
80:D1D5  16   8   REP #$21
80:D1D7  16   8   TDC
80:D1D8  16   8   ADC #$0040        ; Advance 64 bytes.
80:D1DB  16   8   CMP #$10D8
80:D1DE  16   8   BCC $80:D1C6      ; Repeat below $10D8. Fifteen slots are possible.
80:D1E0  16   8   SEP #$30          ; Restore both widths to bytes.
80:D1E2   8   8   RTS
```

### 80:D211

Index the program-bank enemy directory.

```asm
; Source    M   X   Instruction       Interpretation
80:D211   8   8   REP #$20
80:D213  16   8   LDA $05
80:D215  16   8   STA $22           ; Save the previous integer X before the actor runs.
80:D217  16   8   LDA $08
80:D219  16   8   STA $24           ; Save previous integer Y.
80:D21B  16   8   SEP #$20          ; Narrow the accumulator.
80:D21D   8   8   LDA #$80
80:D21F   8   8   TRB $0E
80:D221   8   8   LDA $0A
80:D223   8   8   ASL A             ; Double ID $4D to get offset $9A.
80:D224   8   8   TAX
80:D225   8   8   JMP ($FB8E,X)     ; $FB8E + $9A selects $FC28 in the program bank. The low-bank mirror gives the same physical ROM bytes.
```

### 80:FDDB

Bridge to bank $29.

```asm
; Source    M   X   Instruction       Interpretation
80:FDDB   8   8   JSL $299300       ; The directory word selects this long call to $29:9300.
80:FDDF   8   8   RTS               ; RTS keeps the width left by the controller. Byte mode here describes the ordinary return. Stage 7 initialization can instead return with word A.
```

### 29:9300

Dispatch the main routine.

```asm
; Source    M   X   Instruction       Interpretation
29:9300   8   8   LDX $01           ; The type 3 iterator supplied byte indexes.
29:9302   8   8   JMP ($9305,X)     ; Offsets 0, 2 and 4 select initialization, active processing and local retirement.
```

### 29:930B

Separate stage 11 admission from ordinary ownership.

```asm
; Source    M   X   Instruction       Interpretation
29:930B   8   8   LDA $1FAD
29:930E   8   8   CMP #$0B
29:9310   8   8   BNE $29:932A      ; Only stage $0B checks the special flag and full inventory.
29:9312   8   8   LDA $1FB1
29:9315   8   8   BMI $29:9338      ; An existing bit 7 at $1FB1 rejects the special capsule.
29:9317   8   8   LDA $1FD0
29:931A   8   8   AND $1FD3         ; AND the armor and tank mask with the heart mask.
29:931D   8   8   CMP #$FF
29:931F   8   8   BNE $29:9338      ; The result can equal $FF only when both bytes are $FF.
29:9321   8   8   LDA $09FF
29:9324   8   8   AND #$7F          ; Keep the low seven health bits.
29:9326   8   8   CMP #$20
29:9328   8   8   BEQ $29:933C      ; Exactly 32 admits immediately. Other health values fall into the ordinary test.
29:932A   8   8   LDX $1FAD
29:932D   8   8   LDY $D721,X       ; Load the part index by stage. Stage 11 shares index one with stage 8.
29:9330   8   8   LDA $D7DF,Y       ; The selected mask is $02 for both. Since $1FD0 is already $FF on the special fallback, that fallback always rejects.
29:9333   8   8   AND $1FD0
29:9336   8   8   BEQ $29:933C      ; Ordinary stages enter only when the selected ownership bit is clear.
29:9338   8   8   JML $00DB5C       ; Reject by local slot cleanup without rearming the linked camera row.
```

### 29:933C

Install a body profile and replace marker coordinates.

```asm
; Source    M   X   Instruction       Interpretation
29:933C   8   8   JSL $00DA22       ; The shared initializer sets main routine two and returns byte widths.
29:9340   8   8   LDA #$20
29:9342   8   8   STA $18
29:9344   8   8   STZ $26           ; Clear contact damage.
29:9346   8   8   LDA #$02
29:9348   8   8   STA $12
29:934A   8   8   STA $30           ; Set the interaction control byte to two.
29:934C   8   8   LDA #$01
29:934E   8   8   STA $27           ; Initialize the contact flag to one.
29:9350   8   8   STZ $0F           ; Clear the byte used as a collider offset source.
29:9352   8   8   LDA #$88
29:9354   8   8   STA $10
29:9356   8   8   LDA #$02
29:9358   8   8   STA $02           ; Every admitted stage receives active phase $02. No stage-dependent test precedes this write on the accepted path.
29:935A   8   8   REP #$20
29:935C  16   8   LDA $1FAD
29:935F  16   8   AND #$00FF        ; Zero-extend the stage byte.
29:9362  16   8   ASL A
29:9363  16   8   ASL A             ; Two shifts index four-byte coordinate records with byte X.
29:9364  16   8   TAX
29:9365  16   8   LDA $D6F1,X
29:9368  16   8   STA $05           ; Overwrite integer X from the table.
29:936A  16   8   LDA $D6F3,X
29:936D  16   8   STA $08           ; Overwrite integer Y, including stage 7's 4818 to 4802 change.
29:936F  16   8   LDA #$D6C9
29:9372  16   8   STA $20           ; Set the initial box pointer to DB:$D6C9.
29:9374  16   8   LDA #$A35E
29:9377  16   8   STA $31           ; Install the secondary word $A35E.
29:9379  16   8   SEP #$20
29:937B   8   8   LDA $1FAD
29:937E   8   8   CMP #$07
29:9380   8   8   BNE $29:938D      ; Other stages skip the camera writes and return with byte A.
```

### 29:9382

Isolate the admitted stage 7 branch.

```asm
; Source    M   X   Instruction       Interpretation
29:9382   8   8   STA $1F53         ; A still holds seven. Write that value to absolute $1F53, not direct-page +$02.
29:9385   8   8   REP #$20          ; Select 16-bit A.
29:9387  16   8   LDA #$1640
29:938A  16   8   STA $1E6E         ; Install minimum X $1640, decimal 5696.
29:938D  16   8   RTL               ; RTL has no matching SEP on this path. The other predecessor arrives with 8-bit A.
```

### 29:938E

Check the camera before every active state.

```asm
; Source    M   X   Instruction       Interpretation
29:938E   8   8   JSL $00D813       ; Carry clear requires camera-relative integer X in [-64,319] and Y in [-64,287].
29:9392   8   8   BCC $29:9398      ; In-range records run the compound solid checks.
29:9394   8   8   JML $00DB4B       ; A miss uses linked release. This differs from the admission rejection's local cleanup.
```

### 29:9398

Process two compound solids before state dispatch.

```asm
; Source    M   X   Instruction       Interpretation
29:9398   8   8   LDA #$80
29:939A   8   8   TSB $2C           ; Set bit 7 in +$2C to bypass the crush branch at $08:CD02.
29:939C   8   8   REP #$21          ; Select word A and clear carry.
29:939E  16   8   LDA $0F
29:93A0  16   8   AND #$000F        ; Use the low nibble directly as a byte offset.
29:93A3  16   8   ADC #$D6C9
29:93A6  16   8   STA $20           ; First pointer is DB:$D6C9 plus the nibble.
29:93A8  16   8   JSL $08CC7F       ; The solid helper saves and restores status.
29:93AC  16   8   JSR $97B6         ; Move this pointer forward 16 bytes for the secondary test.
29:93AF  16   8   JSL $08D651       ; Apply the companion contact flags. PHP and PLP preserve the caller's word A.
29:93B3  16   8   LDA $0F
29:93B5  16   8   AND #$000F
29:93B8  16   8   CLC
29:93B9  16   8   ADC #$D6CD
29:93BC  16   8   STA $20           ; Start the second pair at DB:$D6CD plus the same nibble.
29:93BE  16   8   JSL $08CC7F
29:93C2  16   8   JSR $97B6         ; Apply the same 16-byte displacement.
29:93C5  16   8   JSL $08D651       ; Run both pairs before reading the phase.
29:93C9  16   8   SEP #$20          ; Narrow A before byte dispatch.
29:93CB   8   8   LDX $02
29:93CD   8   8   JSR ($93D8,X)     ; Phase $02 selects idle. Offset zero is the distinct rising program.
29:93D0   8   8   JSL $08C9B8       ; Request presentation work. Animation advancement belongs to individual states.
29:93D4   8   8   JML $00D834       ; Tail-call the wider submission-window check.
```

### 29:97B6

Select the second box in a pair.

```asm
; Source    M   X   Instruction       Interpretation
29:97B6  16   8   LDA $20
29:97B8  16   8   CLC
29:97B9  16   8   ADC #$0010        ; Add $10 bytes to the current DB-relative address.
29:97BC  16   8   STA $20           ; Store the updated word in the same field.
29:97BE  16   8   RTS
```

### 29:93E2

Describe the conditional rise program independently of reachability.

```asm
; Source    M   X   Instruction       Interpretation
29:93E2   8   8   LDX $03
29:93E4   8   8   BNE $29:9402      ; Only the first visit seeds the rise.
29:93E6   8   8   INC $03
29:93E8   8   8   REP #$20
29:93EA  16   8   LDA #$0200
29:93ED  16   8   STA $1C           ; Set positive-up speed to $0200, two pixels per update.
29:93EF  16   8   LDA #$2C00
29:93F2  16   8   STA $29           ; Store X offset zero and Y offset 44 as the low and high bytes.
29:93F4  16   8   SEP #$20
29:93F6   8   8   LDA #$40
29:93F8   8   8   JSL $08DF87       ; Request shake with amplitude $40.
29:93FC   8   8   LDA #$00
29:93FE   8   8   JSL $08C690
29:9402   8   8   JSL $08CB5C       ; Probe before moving.
29:9406   8   8   CMP #$33
29:9408   8   8   BCS $29:9410      ; Unsigned material at least $33 leaves the rising phase selected.
29:940A   8   8   LDA #$02
29:940C   8   8   STA $02           ; A smaller result sets idle.
29:940E   8   8   STZ $03           ; Reset the entry latch.
29:9410   8   8   JSL $00DA02       ; Subtract velocity even on the transition update.
29:9414   8   8   JSL $08C673       ; Tick the local animation.
29:9418   8   8   RTS
```

### 29:9419

Detect outer contact and save the camera state.

```asm
; Source    M   X   Instruction       Interpretation
29:9419   8   8   LDX $03
29:941B   8   8   BNE $29:9425      ; An existing entry latch skips initialization.
29:941D   8   8   INC $03
29:941F   8   8   LDA #$00
29:9421   8   8   JSL $08C690       ; Select the initial idle sequence once.
29:9425   8   8   LDA #$E9
29:9427   8   8   STA $20
29:9429   8   8   LDA #$D6
29:942B   8   8   STA $21           ; Install the outer contact box at DB:$D6E9.
29:942D   8   8   JSL $08D752       ; Request the shared contact test.
29:9431   8   8   BEQ $29:9480      ; A zero result only advances animation.
29:9433   8   8   LDA #$F1
29:9435   8   8   JSL $0084FB
29:9439   8   8   LDA #$04
29:943B   8   8   STA $02           ; Enter camera wait on nonzero contact.
29:943D   8   8   STZ $03           ; Clear the inner state.
29:943F   8   8   JSL $08DCDD       ; Start player control changes.
29:9443   8   8   REP #$20
29:9445  16   8   LDA $1E6E
29:9448  16   8   STA $7FF000       ; Save the first horizontal bound.
29:944C  16   8   LDA $1E70
29:944F  16   8   STA $7FF002       ; Save the second horizontal bound.
29:9453  16   8   LDA $1E78
29:9456  16   8   STA $7FF004       ; Save the first vertical bound.
29:945A  16   8   LDA $1E7E
29:945D  16   8   STA $7FF006       ; Save the second vertical bound.
29:9461  16   8   LDA $1FAD
29:9464  16   8   AND #$00FF
29:9467  16   8   ASL A
29:9468  16   8   ASL A
29:9469  16   8   TAX
29:946A  16   8   LDA $D79F,X       ; Index the second stage table at four bytes per stage.
29:946D  16   8   BEQ $29:947E      ; Zero target X bypasses all four writes.
29:946F  16   8   STA $1E6E
29:9472  16   8   STA $1E70         ; Set both horizontal bounds to the same target.
29:9475  16   8   LDA $D7A1,X
29:9478  16   8   STA $1E78
29:947B  16   8   STA $1E7E         ; Set both vertical bounds to target Y.
29:947E  16   8   SEP #$20
29:9480   8   8   JSL $08C673       ; Advance idle animation even on the trigger update.
29:9484   8   8   RTS
```

### 29:9485

Dispatch the opening substate.

```asm
; Source    M   X   Instruction       Interpretation
29:9485   8   8   LDX $03
29:9487   8   8   JMP ($948A,X)     ; Offsets 0, 2 and 4 select camera wait, start and marker check.
```

### 29:9490

Wait for exact camera convergence.

```asm
; Source    M   X   Instruction       Interpretation
29:9490   8   8   REP #$20
29:9492  16   8   LDA $1FAD
29:9495  16   8   AND #$00FF
29:9498  16   8   ASL A
29:9499  16   8   ASL A
29:949A  16   8   TAX
29:949B  16   8   LDA $D79F,X
29:949E  16   8   BEQ $29:94B3      ; Zero target X skips the position comparison.
29:94A0  16   8   LDA $1E5D
29:94A3  16   8   CMP $1E7A         ; Compare camera X with $1E7A.
29:94A6  16   8   BNE $29:94B0      ; A mismatch returns without an animation tick.
29:94A8  16   8   LDA $1E60
29:94AB  16   8   CMP $1E7C         ; Compare camera Y with $1E7C.
29:94AE  16   8   BEQ $29:94B3      ; Both axes must match to proceed.
29:94B0  16   8   SEP #$20
29:94B2   8   8   RTS
```

### 29:94B3

Advance the camera-wait substate.

```asm
; Source    M   X   Instruction       Interpretation
29:94B3  16   8   SEP #$20
29:94B5   8   8   LDA #$02
29:94B7   8   8   STA $03           ; Schedule opening start, then return without a local tick.
29:94B9   8   8   RTS
```

### 29:94BA

Open and launch a child on the end marker.

```asm
; Source    M   X   Instruction       Interpretation
29:94BA   8   8   LDA #$04
29:94BC   8   8   STA $03           ; Subsequent updates enter the marker check directly.
29:94BE   8   8   LDA #$5C
29:94C0   8   8   JSL $00851E
29:94C4   8   8   LDA #$01
29:94C6   8   8   JSL $08C690       ; Start sequence one and fall through.
29:94CA   8   8   LDA $0F
29:94CC   8   8   BPL $29:94DB      ; A clear end bit selects an animation tick.
29:94CE   8   8   LDA #$06
29:94D0   8   8   STA $02           ; Enter phase six before requesting the child.
29:94D2   8   8   STZ $03           ; Reset its entry latch.
29:94D4   8   8   JSL $08DF21
29:94D8   8   8   JMP $97BF         ; Tail-jump to the single allocation attempt for actor $5C.
```

### 29:94DB

Continue opening.

```asm
; Source    M   X   Instruction       Interpretation
29:94DB   8   8   JSL $08C673       ; Advance only while the marker is absent.
29:94DF   8   8   RTS
```

### 29:97BF

Request a hologram slot.

```asm
; Source    M   X   Instruction       Interpretation
29:97BF   8   8   JSL $00DAE5       ; The enemy allocator scans 15 records. It returns byte A and word X, with Z set on success.
```

### 29:97C3

Seed child $5C without an owner address.

```asm
; Source    M   X   Instruction       Interpretation
29:97C3   8  16   BNE $29:97E4      ; Failure skips every write. Phase six was already selected and no retry is scheduled.
29:97C5   8  16   INC $0000,X       ; Activate the first zero-header record.
29:97C8   8  16   LDA #$5C
29:97CA   8  16   STA $000A,X       ; Set actor ID $5C.
29:97CD   8  16   LDA $11
29:97CF   8  16   STA $0011,X       ; Copy the live flags.
29:97D2   8  16   STZ $000B,X       ; Select subtype zero.
29:97D5   8  16   REP #$21
29:97D7  16  16   LDA $08
29:97D9  16  16   ADC #$000A
29:97DC  16  16   STA $0008,X       ; Child integer Y is body Y plus ten.
29:97DF  16  16   LDA $05
29:97E1  16  16   STA $0005,X       ; Copy integer X. The saved camera block is global rather than an object pointer.
```

### 29:97E4

Restore byte widths on both allocation outcomes.

```asm
; Source    M   X   Instruction       Interpretation
29:97E4  16  16   SEP #$30          ; Success has word A, failure has byte A. SEP normalizes both.
29:97E6   8   8   RTS
```

### 29:94E0

Require the inner contact before acquisition.

```asm
; Source    M   X   Instruction       Interpretation
29:94E0   8   8   LDX $03
29:94E2   8   8   BNE $29:94EC      ; Initialize the open state once.
29:94E4   8   8   INC $03
29:94E6   8   8   LDA #$02
29:94E8   8   8   JSL $08C690       ; Select sequence two.
29:94EC   8   8   LDA #$ED
29:94EE   8   8   STA $20
29:94F0   8   8   LDA #$D6
29:94F2   8   8   STA $21           ; Switch to the narrower box at DB:$D6ED.
29:94F4   8   8   JSL $08D752
29:94F8   8   8   BEQ $29:9506      ; No contact remains open.
29:94FA   8   8   LDA #$08
29:94FC   8   8   STA $02           ; Enter phase eight.
29:94FE   8   8   STZ $03           ; Reset acquisition offset.
29:9500   8   8   STA $0A08         ; Store eight in the player-side mode byte.
29:9503   8   8   INC $1F4F         ; Increment the scene counter once.
29:9506   8   8   JSL $08C673       ; Tick this state even on capture.
29:950A   8   8   RTS
```

### 29:950B

Dispatch nine acquisition steps.

```asm
; Source    M   X   Instruction       Interpretation
29:950B   8   8   LDX $03
29:950D   8   8   JMP ($9510,X)     ; Even offsets $00..$10 use the program-bank table. Scheduling below counts calls to this phase.
```

### 29:9522

Center the player and arm the first 20 updates.

```asm
; Source    M   X   Instruction       Interpretation
29:9522   8   8   LDA #$02
29:9524   8   8   STA $03           ; Set substate two.
29:9526   8   8   REP #$20
29:9528  16   8   LDA $05
29:952A  16   8   STA $09DD         ; Copy integer capsule X to the player.
29:952D  16   8   STZ $00A8         ; Clear held input, previous held input and edge words.
29:9530  16   8   STZ $00AA
29:9533  16   8   STZ $00AC
29:9536  16   8   STZ $0A0E         ; Also clear player-local input words.
29:9539  16   8   STZ $0A10
29:953C  16   8   SEP #$20
29:953E   8   8   LDA #$14
29:9540   8   8   STA $33           ; Load timer 20. The same byte is copied into two external controls.
29:9542   8   8   STA $1F63
29:9545   8   8   STA $1F45
29:9548   8   8   STZ $0A0B         ; Reset weapon selection.
29:954B   8   8   STZ $0A30
29:954E   8   8   STZ $0A31
29:9551   8   8   STZ $0A32
29:9554   8   8   STZ $0A33
29:9557   8   8   STZ $0A66
29:955A   8   8   STZ $0A67
29:955D   8   8   STZ $1F32
29:9560   8   8   STZ $1F64
29:9563   8   8   STZ $1F35         ; Clear the scheduler flag.
29:9566   8   8   LDA #$04
29:9568   8   8   TRB $0A7D         ; Clear bit two of the player flag byte.
29:956B   8   8   LDA #$04
29:956D   8   8   STA $1F23         ; Set the forced player control mode.
29:9570   8   8   LDA #$03
29:9572   8   8   STA $0A3F
29:9575   8   8   LDX #$30
29:9577   8   8   LDY #$40
29:9579   8   8   JSL $018000
29:957D   8   8   REP #$10          ; Temporarily widen indexes for the resource request.
29:957F   8  16   LDY #$0100
29:9582   8  16   JSL $018011
29:9586   8  16   SEP #$10
29:9588   8   8   JSL $08DF21
29:958C   8   8   LDA #$1B
29:958E   8   8   JSL $00851E
29:9592   8   8   JSL $08DCDD       ; Run the player control helper before returning.
29:9596   8   8   STZ $0A46
29:9599   8   8   RTS
```

### 29:959A

Complete warmup and seed separate pulse counters.

```asm
; Source    M   X   Instruction       Interpretation
29:959A   8   8   DEC $33
29:959C   8   8   BNE $29:95BE      ; Nonzero time returns immediately.
29:959E   8   8   LDA #$04
29:95A0   8   8   STA $03           ; Advance to charge.
29:95A2   8   8   LDA #$FF
29:95A4   8   8   STA $33           ; Start 255 updates.
29:95A6   8   8   LDA #$08
29:95A8   8   8   STA $38
29:95AA   8   8   STA $37           ; Both secondary pulse interval and countdown start at eight.
29:95AC   8   8   LDA #$03
29:95AE   8   8   STA $3A           ; Initialize the period-change divider to three.
29:95B0   8   8   STZ $39           ; Reset the cycle index.
29:95B2   8   8   LDA #$08
29:95B4   8   8   STA $36           ; Initial burst divider eight.
29:95B6   8   8   LDA #$08
29:95B8   8   8   STA $35           ; Initial particle countdown eight.
29:95BA   8   8   LDA #$01
29:95BC   8   8   STA $34           ; Initial intensity one.
29:95BE   8   8   RTS
```

### 29:95BF

Run the expanding pulse.

```asm
; Source    M   X   Instruction       Interpretation
29:95BF   8   8   LDA #$00
29:95C1   8   8   JSR $96D1         ; Mode zero updates the particle clock before decrementing the phase timer.
29:95C4   8   8   DEC $33
29:95C6   8   8   BNE $29:95D1      ; Only nonterminal ticks reach the overlay condition.
29:95C8   8   8   LDA #$06
29:95CA   8   8   STA $03           ; Enter recede without waiting on an overlay.
29:95CC   8   8   LDA #$80
29:95CE   8   8   STA $33           ; Start 128 updates.
29:95D0   8   8   RTS
```

### 29:95D1

Attempt the inbound overlay exactly once.

```asm
; Source    M   X   Instruction       Interpretation
29:95D1   8   8   LDA $33
29:95D3   8   8   CMP #$14
29:95D5   8   8   BNE $29:95DC      ; Only the tick leaving 20 charge updates takes this branch.
29:95D7   8   8   LDA #$00
29:95D9   8   8   JSR $974B         ; Request direction zero. A failed allocation does not pause or rewind the countdown.
29:95DC   8   8   LDX #$00
29:95DE   8   8   JMP $9771         ; Tail-call the second clock in mode zero.
```

### 29:95E1

Finish the receding pulse on its own countdown.

```asm
; Source    M   X   Instruction       Interpretation
29:95E1   8   8   LDA #$01
29:95E3   8   8   JSR $96D1         ; Mode one still updates particles on the last recede call.
29:95E6   8   8   DEC $33
29:95E8   8   8   BNE $29:960C      ; Only nonterminal updates service the secondary clock.
29:95EA   8   8   LDA #$08
29:95EC   8   8   STA $03           ; Advance to the first delay.
29:95EE   8   8   LDA #$1E
29:95F0   8   8   STA $33           ; Start 30 ticks.
29:95F2   8   8   REP #$30          ; Both register widths become 16 bits for the restore requests.
29:95F4  16  16   LDY #$0162
29:95F7  16  16   JSL $018011
29:95FB  16  16   LDA $0A0B
29:95FE  16  16   AND #$00FF
29:9601  16  16   ADC #$0100
29:9604  16  16   TAY
29:9605  16  16   JSL $018011
29:9609  16  16   SEP #$30          ; Restore byte mode.
29:960B   8   8   RTS
```

### 29:960C

Advance the secondary pulse in reverse.

```asm
; Source    M   X   Instruction       Interpretation
29:960C   8   8   LDX #$01
29:960E   8   8   JMP $9771         ; Mode one changes the period toward eight.
```

### 29:9611

End the first delay.

```asm
; Source    M   X   Instruction       Interpretation
29:9611   8   8   DEC $33
29:9613   8   8   BNE $29:9622      ; Wait for zero.
29:9615   8   8   LDA #$0A
29:9617   8   8   STA $03
29:9619   8   8   LDA #$1E
29:961B   8   8   STA $33           ; Start another 30 calls.
29:961D   8   8   LDA #$01
29:961F   8   8   JSR $974B         ; Request direction one for the outgoing overlay.
29:9622   8   8   RTS
```

### 29:9623

End the second delay.

```asm
; Source    M   X   Instruction       Interpretation
29:9623   8   8   DEC $33
29:9625   8   8   BNE $29:9633      ; Wait for zero.
29:9627   8   8   LDA #$0C
29:9629   8   8   STA $03
29:962B   8   8   LDA #$3C
29:962D   8   8   STA $33           ; Set 60 ticks until release.
29:962F   8   8   JSL $08DD15       ; Request the player exit action.
29:9633   8   8   RTS
```

### 29:9634

Prepare the scripted exit.

```asm
; Source    M   X   Instruction       Interpretation
29:9634   8   8   DEC $33
29:9636   8   8   BNE $29:965F      ; Wait for the final 60 ticks.
29:9638   8   8   STZ $0A08         ; Clear the player mode.
29:963B   8   8   LDA #$0E
29:963D   8   8   STA $03           ; Enter substate $0E.
29:963F   8   8   STZ $3B           ; Start at record offset zero.
29:9641   8   8   LDA #$01
29:9643   8   8   STA $3C           ; Seed a one-tick countdown to force first fetch.
29:9645   8   8   LDX #$05
29:9647   8   8   LDA $7EFFC0,X
29:964B   8   8   STA $7FF008,X     ; Back up six control bytes, index five down to zero.
29:964F   8   8   DEX
29:9650   8   8   BPL $29:9647
29:9652   8   8   LDX #$05
29:9654   8   8   LDA $06F1F9,X
29:9658   8   8   STA $7EFFC0,X     ; Install the temporary control block from bank $06.
29:965C   8   8   DEX
29:965D   8   8   BPL $29:9654      ; Stop after copying byte zero.
29:965F   8   8   RTS
```

### 29:9660

Fetch a duration or finish the exit program.

```asm
; Source    M   X   Instruction       Interpretation
29:9660   8   8   DEC $3C
29:9662   8   8   BNE $29:96A5      ; Reuse the prior word until the current duration expires.
29:9664   8   8   LDX $1FAD
29:9667   8   8   LDA $D72D,X       ; The stage selects an unsigned byte offset relative to DB:$D72D.
29:966A   8   8   CLC
29:966B   8   8   ADC $3B           ; Add the current byte cursor, advancing in threes.
29:966D   8   8   TAX
29:966E   8   8   LDA $D72D,X       ; Read the indexed duration from the same base.
29:9671   8   8   CMP #$FF
29:9673   8   8   BNE $29:9693      ; A value other than $FF starts a record.
29:9675   8   8   LDA #$10
29:9677   8   8   STA $03           ; The sentinel selects substate $10.
29:9679   8   8   STZ $1F63
29:967C   8   8   STZ $1F45
29:967F   8   8   STZ $0A08
29:9682   8   8   DEC $1F4F         ; Balance the increment at $29:9503.
29:9685   8   8   LDX #$05
29:9687   8   8   LDA $7FF008,X
29:968B   8   8   STA $7EFFC0,X     ; Restore the six saved bytes. No held-input synthesis occurs on the sentinel call.
29:968F   8   8   DEX
29:9690   8   8   BPL $29:9687
29:9692   8   8   RTS
```

### 29:9693

Apply a held word and synthesize new button edges.

```asm
; Source    M   X   Instruction       Interpretation
29:9693   8   8   STA $3C           ; Load the duration byte.
29:9695   8   8   LDA $D72E,X
29:9698   8   8   STA $3D           ; Store held-word low byte.
29:969A   8   8   LDA $D72F,X
29:969D   8   8   STA $3E           ; Store held-word high byte.
29:969F   8   8   INC $3B
29:96A1   8   8   INC $3B
29:96A3   8   8   INC $3B           ; The third increment completes the three-byte stride.
29:96A5   8   8   REP #$20
29:96A7  16   8   LDA $00A8
29:96AA  16   8   STA $00AA         ; Save the previous held word.
29:96AD  16   8   LDA $3D
29:96AF  16   8   STA $00A8         ; Apply the new word.
29:96B2  16   8   EOR $00AA
29:96B5  16   8   AND $00A8
29:96B8  16   8   STA $00AC         ; Pressed bits are (new XOR previous) AND new.
29:96BB  16   8   SEP #$20
29:96BD   8   8   RTS
```

### 29:96BE

Handle the completed scene.

```asm
; Source    M   X   Instruction       Interpretation
29:96BE   8   8   JSL $00D813
29:96C2   8   8   BCC $29:96C8      ; An in-bounds body remains active.
29:96C4   8   8   LDA #$04
29:96C6   8   8   STA $01           ; An outside result here would request main routine four. The earlier outer gate normally catches an unchanged outside position first.
29:96C8   8   8   JSL $08C673       ; Advance this state once.
29:96CC   8   8   RTS
```

### 29:96CD

Local termination.

```asm
; Source    M   X   Instruction       Interpretation
29:96CD   8   8   JML $00DB5C       ; Main routine four clears the body without the linked-row reset.
```

### 29:96D1

Clock the particle burst before the phase countdown.

```asm
; Source    M   X   Instruction       Interpretation
29:96D1   8   8   STA $0000         ; Save the mode in low scratch.
29:96D4   8   8   DEC $35
29:96D6   8   8   BNE $29:9730      ; An unexpired countdown skips the entire burst.
29:96D8   8   8   LDA #$09
29:96DA   8   8   SEC
29:96DB   8   8   SBC $34
29:96DD   8   8   STA $35           ; Reload 9 minus the current intensity before changing it.
29:96DF   8   8   DEC $36
29:96E1   8   8   BNE $29:96F0      ; Only an expired divider changes intensity.
29:96E3   8   8   LDA $0000
29:96E6   8   8   BNE $29:96ED      ; Nonzero mode uses the decreasing branch.
29:96E8   8   8   JSR $9731         ; Increase toward seven.
29:96EB   8   8   BRA $29:96F0      ; Proceed to the shared allocation loop.
```

### 29:96ED

Decrease intensity for recede.

```asm
; Source    M   X   Instruction       Interpretation
29:96ED   8   8   JSR $973E         ; Use a minimum of one.
```

### 29:96F0

Allocate at most four independent small effects.

```asm
; Source    M   X   Instruction       Interpretation
29:96F0   8   8   REP #$10
29:96F2   8  16   LDY #$0003        ; Y counts 3, 2, 1, 0.
29:96F5   8  16   JSL $00DA97       ; Search the 40 small records at $1818 with stride $20. X remains 16 bits.
29:96F9   8  16   BNE $29:972E      ; A failure aborts the remaining attempts before the random draw.
29:96FB   8  16   INC $0000,X
29:96FE   8  16   LDA #$39
29:9700   8  16   STA $000A,X       ; Install small ID $39.
29:9703   8  16   LDA $34
29:9705   8  16   STA $000B,X       ; Pass the current intensity as the subtype.
29:9708   8  16   REP #$21
29:970A  16  16   LDA $08
29:970C  16  16   ADC #$FFE8
29:970F  16  16   STA $0008,X       ; Write integer body Y minus 24.
29:9712  16  16   JSL $08CB42       ; Consume one draw for each claimed record.
29:9716  16  16   AND #$001F        ; Select the low five bits.
29:9719  16  16   STA $0000
29:971C  16  16   LDA $05
29:971E  16  16   CLC
29:971F  16  16   ADC #$FFF0
29:9722  16  16   CLC
29:9723  16  16   ADC $0000
29:9726  16  16   STA $0005,X       ; Write integer body X plus an offset from -16 through 15.
29:9729  16  16   SEP #$20
29:972B   8  16   DEY
29:972C   8  16   BPL $29:96F5      ; Repeat while Y is nonnegative.
29:972E   8  16   SEP #$10
29:9730   8   8   RTS
```

### 29:9731

Increase the burst intensity.

```asm
; Source    M   X   Instruction       Interpretation
29:9731   8   8   LDA $34
29:9733   8   8   CMP #$07
29:9735   8   8   BEQ $29:9739      ; Hold at seven.
29:9737   8   8   INC $34
29:9739   8   8   LDA #$03
29:973B   8   8   STA $36           ; Reload the divider with three.
29:973D   8   8   RTS
```

### 29:973E

Decrease the burst intensity.

```asm
; Source    M   X   Instruction       Interpretation
29:973E   8   8   LDA $34
29:9740   8   8   CMP #$01
29:9742   8   8   BEQ $29:9746      ; Hold at one.
29:9744   8   8   DEC $34
29:9746   8   8   LDA #$01
29:9748   8   8   STA $36           ; Reload the divider with one.
29:974A   8   8   RTS
```

### 29:974B

Prepare an overlay request.

```asm
; Source    M   X   Instruction       Interpretation
29:974B   8   8   STA $0000         ; Store inbound or outbound selector separately from the part index.
29:974E   8   8   JSL $00DAE5       ; The enemy search returns byte A and a word slot address.
```

### 29:9752

Initialize the $4E overlay if allocation succeeded.

```asm
; Source    M   X   Instruction       Interpretation
29:9752   8  16   BNE $29:976E      ; Failure goes directly to index-width restoration.
29:9754   8  16   INC $0000,X
29:9757   8  16   LDA #$4E
29:9759   8  16   STA $000A,X       ; Write ID $4E.
29:975C   8  16   LDA $0000
29:975F   8  16   STA $0003,X       ; Copy direction zero or one into the child at +$03.
29:9762   8  16   LDA $1FAD
29:9765   8  16   AND #$FF
29:9767   8  16   TAY               ; The successful zero header load left a zero accumulator high byte for the word Y transfer.
29:9768   8  16   LDA $D721,Y       ; Stages 8 and 11 both select part one.
29:976B   8  16   STA $000B,X       ; Pass the part through +$0B. The eventual reward tests the global stage separately.
29:976E   8  16   SEP #$10
29:9770   8   8   RTS
```

### 29:9771

Advance the second pulse clock.

```asm
; Source    M   X   Instruction       Interpretation
29:9771   8   8   DEC $37
29:9773   8   8   BNE $29:97A3      ; No step before the interval expires.
29:9775   8   8   LDA $38
29:9777   8   8   STA $37           ; Reload the current period before its possible change.
29:9779   8   8   DEC $3A
29:977B   8   8   BNE $29:978C      ; A period change occurs every third advance.
29:977D   8   8   LDA #$03
29:977F   8   8   STA $3A
29:9781   8   8   TXA
29:9782   8   8   BEQ $29:9789      ; Mode zero shortens the period.
29:9784   8   8   JSR $97AD         ; Mode one lengthens it.
29:9787   8   8   BRA $29:978C      ; Join the four-position cycle.
```

### 29:9789

Update the four-position cycle.

```asm
; Source    M   X   Instruction       Interpretation
29:9789   8   8   JSR $97A4         ; Shorten the period on the expanding branch.
29:978C   8   8   LDA $39
29:978E   8   8   INC A
29:978F   8   8   AND #$03          ; Wrap the next index modulo four.
29:9791   8   8   STA $39
29:9793   8   8   REP #$31          ; Widen both widths and clear carry for the indexed request.
29:9795  16  16   AND #$00FF
29:9798  16  16   ASL A
29:9799  16  16   ADC #$0162
29:979C  16  16   TAY
29:979D  16  16   JSL $018011
29:97A1  16  16   SEP #$30          ; Restore byte widths.
29:97A3   8   8   RTS
```

### 29:97A4

Bound the shortest interval.

```asm
; Source    M   X   Instruction       Interpretation
29:97A4   8   8   LDA $38
29:97A6   8   8   CMP #$01
29:97A8   8   8   BEQ $29:97AC      ; Do not decrement below one.
29:97AA   8   8   DEC $38
29:97AC   8   8   RTS
```

### 29:97AD

Bound the longest interval.

```asm
; Source    M   X   Instruction       Interpretation
29:97AD   8   8   LDA $38
29:97AF   8   8   CMP #$08
29:97B1   8   8   BEQ $29:97B5      ; Do not increment above eight.
29:97B3   8   8   INC $38
29:97B5   8   8   RTS
```

### 29:B501

Identify the $5C child's camera restoration writes.

```asm
; Source    M   X   Instruction       Interpretation
29:B501   8   8   LDA $0F
29:B503   8   8   BPL $29:B52D      ; Return while the child's end marker is clear.
29:B505   8   8   LDA #$04
29:B507   8   8   STA $01           ; Schedule retirement on its end marker.
29:B509   8   8   JSL $08DD02       ; Release player control.
29:B50D   8   8   REP #$20
29:B50F  16   8   LDA $7FF000
29:B513  16   8   STA $1E6E         ; Restore the first bound saved at $29:9448.
29:B516  16   8   LDA $7FF002
29:B51A  16   8   STA $1E70         ; Restore the second bound.
29:B51D  16   8   LDA $7FF004
29:B521  16   8   STA $1E78         ; Restore the third bound.
29:B524  16   8   LDA $7FF006
29:B528  16   8   STA $1E7E         ; Restore the fourth bound from the global snapshot.
29:B52B  16   8   SEP #$20
29:B52D   8   8   RTS
```

### 01:CDF0

Resolve the $4E reward branch on an award marker.

```asm
; Source    M   X   Instruction       Interpretation
01:CDF0   8   8   LDA $0B
01:CDF2   8   8   ASL A             ; Double the overlay part index to select a program-bank word.
01:CDF3   8   8   TAX
01:CDF4   8   8   JMP ($CDF7,X)     ; Index one selects $01:CE0A for both Arms and Shoryuken.
```

### 01:CE0A

Distinguish the stage 11 reward from ordinary Arms.

```asm
; Source    M   X   Instruction       Interpretation
01:CE0A   8   8   LDA $1FAD
01:CE0D   8   8   CMP #$0B
01:CE0F   8   8   BNE $01:CE17      ; Other stages take the ordinary arm path at $01:CE17.
01:CE11   8   8   LDA #$80
01:CE13   8   8   TSB $1FB1         ; Set bit 7 of the same byte checked at $29:9312.
01:CE16   8   8   RTS
```

### 80:FE26

Verify the $5C child bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FE26   8   8   JSL $29B3C4       ; The enemy word at $80:FC46 selects this long call.
80:FE2A   8   8   RTS
```

### 29:B3C4

Locate the hologram's main states.

```asm
; Source    M   X   Instruction       Interpretation
29:B3C4   8   8   LDX $01
29:B3C6   8   8   JMP ($B3C9,X)     ; Routine zero selects initialization. Routine two dispatches the child's own state.
```

### 29:B3CF

Verify subtype zero enters the normal child path.

```asm
; Source    M   X   Instruction       Interpretation
29:B3CF   8   8   JSL $00DA22       ; Common setup selects routine two.
29:B3D3   8   8   LDA #$89
29:B3D5   8   8   STA $10
29:B3D7   8   8   STZ $18
29:B3D9   8   8   LDA #$04
29:B3DB   8   8   STA $12
29:B3DD   8   8   LDA $0B
29:B3DF   8   8   BEQ $29:B3E6      ; The parent wrote zero. A nonzero subtype instead forces child phase six.
29:B3E1   8   8   LDA #$06
29:B3E3   8   8   STA $02           ; Alternate child phase for nonzero subtype only.
29:B3E5   8   8   RTL
```

### 29:B416

Connect the hologram state table to its release branch.

```asm
; Source    M   X   Instruction       Interpretation
29:B416   8   8   LDX $02
29:B418   8   8   JSR ($B43F,X)     ; Child offset four selects $29:B4DE. The later end marker restores the saved bounds.
```

### 29:B4DE

Enter the child's closing phase.

```asm
; Source    M   X   Instruction       Interpretation
29:B4DE   8   8   LDX $03
29:B4E0   8   8   BNE $29:B4F3      ; After the first visit jump to marker processing.
29:B4E2   8   8   INC $03           ; Latch the one-time setup.
29:B4E4   8   8   LDY #$10
29:B4E6   8   8   LDA #$F5
29:B4E8   8   8   JSL $0084FB
29:B4EC   8   8   LDA #$05
29:B4EE   8   8   JSL $08C690       ; Begin the closing sequence.
29:B4F2   8   8   RTS
```

### 29:B4F3

Advance the child's closing sequence.

```asm
; Source    M   X   Instruction       Interpretation
29:B4F3   8   8   JSL $08C673       ; Update before checking flags.
29:B4F7   8   8   BIT $0F
29:B4F9   8   8   BVC $29:B501      ; Both paths reach the end flag at $29:B501.
29:B4FB   8   8   LDA #$F1
29:B4FD   8   8   JSL $0084FB
```

### 80:FDE0

Check the separate $4E overlay bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FDE0   8   8   JSL $01CD45       ; The enemy word at $80:FC2A selects the overlay reviewed separately. Its part-one handler is included here.
80:FDE4   8   8   RTS
```

### 80:D1E3

Alternate enemy pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D1E3   8   8   REP #$20
80:D1E5  16   8   LDA #$0D18
80:D1E8  16   8   TCD
80:D1E9  16   8   SEP #$30
80:D1EB   8   8   LDA $00
80:D1ED   8   8   BEQ $80:D1FE
80:D1EF   8   8   BPL $80:D1F6      ; Only a negative active byte reaches the alternate controller dispatch.
80:D1F1   8   8   JSR $D21B         ; Skip position backup.
80:D1F4   8   8   BRA $80:D1FE      ; Join the gate with the width returned by the controller.
```

### 80:D1F6

Handle submission without running the body.

```asm
; Source    M   X   Instruction       Interpretation
80:D1F6   8   8   LDA $0E
80:D1F8   8   8   BPL $80:D1FE      ; Skip when the previous submission bit is clear.
80:D1FA   8   8   JSL $00D834       ; Use the submission path alone.
```

### 80:D1FE

Continue on the word-width branch from $80:D1D3.

```asm
; Source    M   X   Instruction       Interpretation
80:D1FE  16   8   LDA $1F27         ; The illustrated stage 7 path repeats the word test. Other arrivals can use byte A.
80:D201  16   8   BEQ $80:D1D0      ; Zero returns to ordinary iteration.
80:D203  16   8   REP #$21
80:D205  16   8   TDC
80:D206  16   8   ADC #$0040
80:D209  16   8   CMP #$10D8
80:D20C  16   8   BCC $80:D1E8      ; Otherwise carry on in the alternate pass.
80:D20E  16   8   SEP #$30
80:D210   8   8   RTS
```

### 01:CE17

Resolve the ordinary part-one alternative.

```asm
; Source    M   X   Instruction       Interpretation
01:CE17   8   8   INC $0AE8         ; Increment the separate arm record outside stage 11.
01:CE1A   8   8   STZ $0AF2
01:CE1D   8   8   STZ $0AF3
01:CE20   8   8   STZ $0AE9         ; Reset its routine byte.
01:CE23   8   8   LDA #$5D
01:CE25   8   8   STA $0AF8
01:CE28   8   8   RTS
```

### 29:B3E6

Initialize the subtype-zero hologram.

```asm
; Source    M   X   Instruction       Interpretation
29:B3E6   8   8   LDA #$03
29:B3E8   8   8   STA $34
29:B3EA   8   8   STZ $35
29:B3EC   8   8   LDA $1FAD
29:B3EF   8   8   CMP #$0B
29:B3F1   8   8   BEQ $29:B3F7      ; Stages 11 and 6 share the facing adjustment.
29:B3F3   8   8   CMP #$06
29:B3F5   8   8   BNE $29:B3FD      ; Other stages skip the toggle.
29:B3F7   8   8   LDA $11
29:B3F9   8   8   EOR #$40
29:B3FB   8   8   STA $11           ; Store the adjusted flags.
29:B3FD   8   8   LDA $11
29:B3FF   8   8   AND #$40
29:B401   8   8   EOR #$40
29:B403   8   8   STA $0A41         ; Set the opposite direction in the player state.
29:B406   8   8   LDY #$02
29:B408   8   8   LDA #$F6
29:B40A   8   8   JSL $0084FB
29:B40E   8   8   REP #$20
29:B410  16   8   LDA #$A387
29:B413  16   8   STA $31
29:B415  16   8   RTL               ; This path also returns with word A.
```

### 08:CBC4

Check the material width at the end of the rise probe.

```asm
; Source    M   X   Instruction       Interpretation
08:CBC4  16  16   LDA [$10],Y       ; Read the indirect material word.
08:CBC6  16  16   AND #$00FF        ; Keep all eight low bits, including bits 6 and 7.
08:CBC9  16  16   PLP               ; Restore the byte accumulator mode saved for this call.
```

## Sources

- `docs/parity/x2-capsule-world.md`
- `docs/parity/x2-capsule-world-source.json`
- `docs/parity/native-code/x2/x2-capsule.md`
- `docs/parity/native-code/x2/x2-boot-scheduler.md`
- `docs/parity/native-code/x2/x2-wheel-gator.md`
- `docs/parity/secret-techniques.md`
- `tools/parity/extract_x2_capsule_world.py`
- `ROMExporter/MegaEDX/MMXCoreLoader.cs`
- `ROMExporter/MegaEDX/X2CapsulePlacement.cs`
- `XSharp/Engine/IO/LevelEntityLoader.cs`
- `XSharp/Engine/BaseEngine.cs`
- `XSharp/Engine/Entities/Objects/ArmorCapsule.X2.cs`
- `XSharp/Engine/Entities/Objects/ArmorCapsule.Configuration.cs`
- `XSharp/Engine/Players/X2ArmorCapsuleWorldControl.cs`
- `XSharp/Engine/Players/X2CapsuleWorldData.g.cs`
- `XSharp/Engine/Players/X2ArmorCapsuleAcquisitionControl.cs`
- `XSharp/Engine/Players/SecretCapsulePolicy.cs`
- `XSharp.Tests/X2CapsuleWorldTests.cs`
- `XSharp.Tests/SecretCapsulePolicyTests.cs`
- `XSharp.LevelSandbox/Assets/Levels/X2/01.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X2/06.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X2/07.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X2/08.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X2/11.xlevel`

## Open questions

- Stage 7 is marked Rises by extract_x2_capsule_world.py and the generated binding. X2ArmorCapsuleWorldControl.Advance enters Rising from Phase.Initialize, and X2CapsuleWorldTests expects the three supplied probes to move Y by -6. The ROM initialization writes +$02=$02 on every admitted stage. The next ordinary dispatch therefore selects $29:9419 unless another writer intervenes. No writer resetting that phase between those calls was established. The rise handler exists, but this review cannot confirm it executes in normal play.
- On the admitted stage 7 path, $29:9385 widens A and the return at $29:938D retains that width. The long-call bridge does not restore status. Consequently the regular post-dispatch read of $1F27 also includes $1F28 on this path. Actual flag values and visible consequences were not measured.
- The stage 11 package retains original_object 77 at (1664,2898). Stages 1, 6 and 7 export shifted func_capsule origins from the body table. Stage 8 alone exports func_capsule at the unmodified marker. The loader routes that row to AddObjectEvent. SecretCapsulePolicy covers the special gate, but the reviewed ordinary scene maps only the four armor parts to stages 1, 6, 7 and 8. A connected stage 11 acquisition scene was not established.
- On $5C allocation failure the body is already in phase six. This path skips creating the actor that normally restores camera bounds. No failure capture or independent recovery path was established. The managed scene also has an explicit release path at acquisition completion.
- All five placements, stage tables and script durations were checked offline. No live trigger, child scheduling, camera convergence, graphics or whole-scene comparison was performed.
- The rise branch compares the material byte against $33. The X2 scene adapter masks collision data with $3F before calling the managed controller. If both received raw $40, the ROM comparison would continue rising and the adapter would pass zero. Neither the use of the rise branch nor such a material at the capsule was established.
