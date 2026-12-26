# X1 — Rangda Bangda eye commands and attack timing

X1 USA 1.0, SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. No type 3 ID $5E occurs in the thirteen stage streams. The source is the stage $0A room actor $5D at index 76, parameter zero, (5344,128). It allocates right then left and keeps their slot addresses. Each eye publishes idle, busy or destroyed in its own status byte. Commands $02, $04, $06 and $08 select one shot, chase, split and volley. The split integrates 59 updates per leg. Chase integrates its outbound count in full and one fewer step on return, then overwrites only the integer coordinates. The hit countdown is decremented on its start update. A control starting at the $5D room uses the $88:AE0B eye dispatch (file $042E0B). Right command two and left command eight each admit the weapon service 29 scans after issue.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Room direct page | +$33 | 2 | Saved left eye slot address, allocated second. | `88:ACFA`, `88:AAFD`, `88:AB32` |
| Room direct page | +$35 | 2 | Saved right eye slot address, allocated first. | `88:ACF6`, `88:AB0A`, `88:AB4A` |
| Room direct page | +$39 | 1 | Remaining activation rounds. | `88:AADA`, `88:AB67` |
| Room direct page | +$3A | 1 | Repeat seed copied to the commanded eyes. | `88:AB1D`, `88:AB45`, `88:AB55` |
| Eye direct page, $40-byte enemy pool | +$01 | 1 | Lifecycle offsets zero, two and four. | `88:AE0B`, `88:AE16`, `88:AE5A` |
| Eye direct page, $40-byte enemy pool | +$02 | 1 | Room-supplied command offset from zero through eight in even steps. | `88:AB02`, `88:AB0F`, `88:AE41`, `88:AF65` |
| Eye direct page, $40-byte enemy pool | +$03 | 1 | Step offset in a command-specific directory. Idle uses one as its latch. | `88:AB05`, `88:AE97`, `88:AEAD`, `88:AF6E`, `88:AFDD`, `88:B0AB` |
| Eye direct page, $40-byte enemy pool | +$05 | 2 | Integer X. Restoring this word leaves the fraction unchanged. | `88:AD08`, `88:B174`, `88:B1B9` |
| Eye direct page, $40-byte enemy pool | +$08 | 2 | Integer Y. The socket is at Y 83. | `88:AD0E`, `88:B179`, `88:B1BE` |
| Eye direct page, $40-byte enemy pool | +$0B | 1 | Side index. Zero is left and one is right. | `88:ACF1`, `88:AE9D`, `88:B133`, `88:B169` |
| Eye direct page, $40-byte enemy pool | +$0F | 1 | Bit 7 terminates the opening and closing scripts. | `88:AED9`, `88:AF61`, `88:AF96`, `88:B00B`, `88:B0D5` |
| Eye direct page, $40-byte enemy pool | +$1A | 4 | Signed VX and upward VY, in units of 1/256 pixel per update. | `88:AEF1`, `88:AEF6`, `88:B15A`, `88:B162` |
| Eye direct page, $40-byte enemy pool | +$27 | 1 | Initial health ten. | `88:AE24` |
| Eye direct page, $40-byte enemy pool | +$28 | 1 | Receiver row seven switches to five during recovery. | `88:AE20`, `88:AE6F`, `88:AE83` |
| Eye direct page, $40-byte enemy pool | +$33 | 1 | Bit 6 blocks both contact passes. | `88:AE4A`, `88:AEA4`, `88:AEE3`, `88:AF50` |
| Eye direct page, $40-byte enemy pool | +$34 | 2 | Chase outbound counter. Split reuses the low byte for its eye offset. | `88:AF16`, `88:AF27`, `88:B032` |
| Eye direct page, $40-byte enemy pool | +$36 | 2 | Independent return countdown for chase. | `88:AF18`, `88:AF44` |
| Eye direct page, $40-byte enemy pool | +$38 | 1 | Countdown in controller dispatches. Also temporary storage for the second split shot offset. | `88:AF33`, `88:B037`, `88:B05E`, `88:B107` |
| Eye direct page, $40-byte enemy pool | +$39 | 1 | Signed heading adjustment in units of 1/32 turn. | `88:B046`, `88:B143`, `88:B19F` |
| Eye direct page, $40-byte enemy pool | +$3A | 1 | Repeat count from two through five, decremented before each potential burst. | `88:AB1F`, `88:AB47`, `88:AB57`, `88:B0EE` |
| Eye direct page, $40-byte enemy pool | +$3B | 1 | Saved flags restored to +$11 before each command update. | `88:AE3A`, `88:AE3D`, `88:AECE` |
| Eye direct page, $40-byte enemy pool | +$3C | 1 | Countdown from sixty. It also decrements while contact is suppressed. | `88:AE34`, `88:AE73`, `88:AE7D` |
| Low WRAM | $1F3F | 2 | Left then right status bytes. Zero idle, one busy, $80 destroyed. | `88:AE9F`, `88:B1CC`, `88:B137`, `88:AAE1`, `88:AAE4` |
| ROM bank $86 | $D4EC | 8 | Two four-byte records of socket X and Y. The same table initializes and restores the eye. | `88:AD05`, `88:AD0B`, `88:B171`, `88:B176` |
| ROM bank $86 | $D504 | 32 | Sixteen pairs of command bytes indexed by random bits 1 through 4 and side. | `88:AAEF`, `88:AAFF`, `88:AB0C` |
| ROM bank $86 | $D53B | 32 | Eight rows of four bytes. Signed offsets zero and plus or minus two are used in order 2, 1, 0. The fourth byte is unused here. | `88:B02F`, `88:B034`, `88:B039` |
| ROM bank $86 | $EEB7 | 128 | 32 velocity pairs, two signed words each. Both moving eyes and projectiles read this table. | `88:AEEE`, `88:AEF3`, `88:B050`, `88:B055`, `88:B1AD`, `88:B1B3` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F9AF` | `9D FB` | `80` | `80:FB9D` | `80:D55A` | ID 5E selects the bank $80 word at 80F9AF. |
| `80:FB9E` | `0B AE 88` | encoded | `88:AE0B` | `80:FB9D` | Three-byte controller address for ID 5E selects the bank $80 word at 80F9AF. |
| `80:F9AD` | `98 FB` | `80` | `80:FB98` | `80:D55A` | Adjacent room entry for $5D. |
| `80:FB99` | `85 A9 88` | encoded | `88:A985` | `80:FB98` | Stage $0A room controller. |
| `88:A98A` | `90 A9` | `88` | `88:A990` | `88:A987` | Introduction offset zero. |
| `88:A999` | `E0 A9` | `88` | `88:A9E0` | `88:A992` | Introduction offset four. |
| `88:A9F5` | `DD AC` | `88` | `88:ACDD` | `88:A9F4` | Construct both eyes from the room slot. |
| `88:ACE3` | `21 83 82` | encoded | `82:8321` | `88:ACE2` | Find a free enemy record. |
| `88:AE10` | `16 AE` | `88` | `88:AE16` | `88:AE0D` | Eye lifecycle offset 00. Initialize. |
| `88:AE12` | `3D AE` | `88` | `88:AE3D` | `88:AE0D` | Eye lifecycle offset 02. Run the command and contact tail. |
| `88:AE14` | `33 B1` | `88` | `88:B133` | `88:AE0D` | Eye lifecycle offset 04. Publish destruction and release. |
| `88:AE89` | `93 AE` | `88` | `88:AE93` | `88:AE43` | Eye command offset 00. Idle. |
| `88:AE8B` | `6E AF` | `88` | `88:AF6E` | `88:AE43` | Eye command offset 02. Single shot. |
| `88:AE8D` | `AD AE` | `88` | `88:AEAD` | `88:AE43` | Eye command offset 04. Chase. |
| `88:AE8F` | `DD AF` | `88` | `88:AFDD` | `88:AE43` | Eye command offset 06. Split. |
| `88:AE91` | `AB B0` | `88` | `88:B0AB` | `88:AE43` | Eye command offset 08. Volley. |
| `88:AEB2` | `BE AE` | `88` | `88:AEBE` | `88:AEAF` | Chase offset 00. Start. |
| `88:AEB4` | `D9 AE` | `88` | `88:AED9` | `88:AEAF` | Chase offset 02. Aim. |
| `88:AEB6` | `21 AF` | `88` | `88:AF21` | `88:AEAF` | Chase offset 04. Advance. |
| `88:AEB8` | `36 AF` | `88` | `88:AF36` | `88:AEAF` | Chase offset 06. Pause. |
| `88:AEBA` | `42 AF` | `88` | `88:AF42` | `88:AEAF` | Chase offset 08. Return. |
| `88:AEBC` | `61 AF` | `88` | `88:AF61` | `88:AEAF` | Chase offset 0A. Close. |
| `88:AF73` | `7D AF` | `88` | `88:AF7D` | `88:AF70` | Single shot offset 00. Start. |
| `88:AF75` | `96 AF` | `88` | `88:AF96` | `88:AF70` | Single shot offset 02. Open. |
| `88:AF77` | `AB AF` | `88` | `88:AFAB` | `88:AF70` | Single shot offset 04. Fire. |
| `88:AF79` | `BD AF` | `88` | `88:AFBD` | `88:AF70` | Single shot offset 06. Wait. |
| `88:AF7B` | `D0 AF` | `88` | `88:AFD0` | `88:AF70` | Single shot offset 08. Close. |
| `88:AFE2` | `F0 AF` | `88` | `88:AFF0` | `88:AFDF` | Split offset 00. Start. |
| `88:AFE4` | `0B B0` | `88` | `88:B00B` | `88:AFDF` | Split offset 02. Open. |
| `88:AFE6` | `20 B0` | `88` | `88:B020` | `88:AFDF` | Split offset 04. Launch. |
| `88:AFE8` | `61 B0` | `88` | `88:B061` | `88:AFDF` | Split offset 06. Advance. |
| `88:AFEA` | `75 B0` | `88` | `88:B075` | `88:AFDF` | Split offset 08. Wait. |
| `88:AFEC` | `83 B0` | `88` | `88:B083` | `88:AFDF` | Split offset 0A. Return. |
| `88:AFEE` | `9E B0` | `88` | `88:B09E` | `88:AFDF` | Split offset 0C. Close. |
| `88:B0B0` | `BA B0` | `88` | `88:B0BA` | `88:B0AD` | Volley offset 00. Start. |
| `88:B0B2` | `D5 B0` | `88` | `88:B0D5` | `88:B0AD` | Volley offset 02. Open. |
| `88:B0B4` | `EA B0` | `88` | `88:B0EA` | `88:B0AD` | Volley offset 04. Test count. |
| `88:B0B6` | `19 B1` | `88` | `88:B119` | `88:B0AD` | Volley offset 06. Delay. |
| `88:B0B8` | `26 B1` | `88` | `88:B126` | `88:B0AD` | Volley offset 08. Close. |
| `88:AAC6` | `CC AA` | `88` | `88:AACC` | `88:AAC3` | Room step offset 00. Choose the count. |
| `88:AAC8` | `DD AA` | `88` | `88:AADD` | `88:AAC3` | Room step offset 02. Issue an eye command. |
| `88:AACA` | `5D AB` | `88` | `88:AB5D` | `88:AAC3` | Room step offset 04. Wait for completion. |
| `80:F7DF` | `B2 F8` | `80` | `80:F8B2` | `80:D4FD` | Projectile $26 in bank $80. |
| `80:F8B3` | `00 80 88` | encoded | `88:8000` | `80:F8B2` | Eye shot controller. |
| `88:AE17` | `7D 82 82` | encoded | `82:827D` | `88:AE16` | Initialize enemy fields. |
| `88:AE51` | `43 9B 84` | encoded | `84:9B43` | `88:AE50` | Weapon classification. |
| `88:AE5D` | `D0 B1` | `88` | `88:B1D0` | `88:AE5C` | Destruction effects. |
| `88:AE60` | `AB A4 84` | encoded | `84:A4AB` | `88:AE5F` | Shared destruction path. |
| `88:AE76` | `03 9B 84` | encoded | `84:9B03` | `88:AE75` | Body test. |
| `88:AE86` | `B4 80 82` | encoded | `82:80B4` | `88:AE85` | Queue eligibility. |
| `88:AF0F` | `B0 CE 80` | encoded | `80:CEB0` | `88:AF0E` | Compute distance. |
| `88:B182` | `58 83 82` | encoded | `82:8358` | `88:B181` | Search projectile slots. |
| `88:B1DE` | `D3 82 82` | encoded | `82:82D3` | `88:B1DD` | Search small effect slots. |
| `88:B13B` | `98 83 82` | encoded | `82:8398` | `88:B13A` | Release the eye. |
| `88:AFBA` | `7E B1` | `88` | `88:B17E` | `88:AFB9` | Request an aimed projectile. |
| `88:B03D` | `7E B1` | `88` | `88:B17E` | `88:B03C` | Request an aimed projectile. |
| `88:B042` | `7E B1` | `88` | `88:B17E` | `88:B041` | Request an aimed projectile. |
| `88:B10C` | `7E B1` | `88` | `88:B17E` | `88:B10B` | Request an aimed projectile. |
| `88:B111` | `7E B1` | `88` | `88:B17E` | `88:B110` | Request an aimed projectile. |
| `88:B116` | `7E B1` | `88` | `88:B17E` | `88:B115` | Request an aimed projectile. |
| `88:AF3F` | `52 B1` | `88` | `88:B152` | `88:AF3E` | Reverse both velocity words. |
| `88:B06E` | `52 B1` | `88` | `88:B152` | `88:B06D` | Reverse both velocity words. |
| `88:AF53` | `67 B1` | `88` | `88:B167` | `88:AF52` | Restore socket integers. |
| `88:B090` | `67 B1` | `88` | `88:B167` | `88:B08F` | Restore socket integers. |
| `88:B049` | `3E B1` | `88` | `88:B13E` | `88:B048` | Wrap a heading offset. |
| `88:B1A2` | `3E B1` | `88` | `88:B13E` | `88:B1A1` | Wrap a heading offset. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D556

Index the enemy directory from the current direct page.

```asm
; Source    M   X   Instruction       Interpretation
80:D556   8   8   LDA $0A           ; The enemy sweep uses byte A and X and records of $40 bytes at $0E68 through $11E8.
80:D558   8   8   ASL A
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; Double the ID to index the word directory in the current program bank.
```

### 80:FB9D

Bridge the local table to the long controller.

```asm
; Source    M   X   Instruction       Interpretation
80:FB9D   8   8   JSL $88AE0B       ; Long call with D on the current slot. ID 5E selects the bank $80 word at 80F9AF.
80:FBA1   8   8   RTS               ; Return to the slot sweep after the long return.
```

### 80:FB98

Enter the parent room.

```asm
; Source    M   X   Instruction       Interpretation
80:FB98   8   8   JSL $88A985       ; The preceding selector $5D enters the room, which constructs both eyes.
80:FB9C   8   8   RTS
```

### 88:A985

Select room lifecycle.

```asm
; Source    M   X   Instruction       Interpretation
88:A985   8   8   LDX $01
88:A987   8   8   JMP ($A98A,X)     ; The introduction and active pass use different local tables.
```

### 88:A990

Select the room introduction step.

```asm
; Source    M   X   Instruction       Interpretation
88:A990   8   8   LDX $02
88:A992   8   8   JMP ($A995,X)     ; Offset four tests the camera word for entry into the component setup.
```

### 88:A9E0

Gate the eye construction on the camera.

```asm
; Source    M   X   Instruction       Interpretation
88:A9E0   8   8   REP #$20
88:A9E2  16   8   LDA $1E56
88:A9E5  16   8   CMP #$1400
88:A9E8  16   8   SEP #$20
88:A9EA   8   8   BNE $88:A9FA      ; Wait for the word at $1E56 to equal $1400.
88:A9EC   8   8   LDA #$06
88:A9EE   8   8   STA $02           ; Select introduction step six.
88:A9F0   8   8   LDA #$08
88:A9F2   8   8   STA $3B           ; Store eight for the following sequence.
88:A9F4   8   8   JSR $ACDD         ; Attempt both eyes.
88:A9F7   8   8   JSR $AD1A         ; The next component call runs without a success test for the eyes.
88:A9FA   8   8   RTL
```

### 88:ACDD

Allocate the right eye first.

```asm
; Source    M   X   Instruction       Interpretation
88:ACDD   8   8   REP #$10
88:ACDF   8  16   LDY #$0001        ; Start Y at one and descend through zero.
88:ACE2   8  16   JSL $828321       ; The first-free enemy search scans $0E68 to below $1228 by $40 and preserves Y. It returns M8, X16 and Z set for a free slot.
88:ACE6   8  16   BNE $88:AD17      ; Abort on exhaustion without rolling back an earlier successful allocation.
88:ACE8   8  16   INC $0000,X       ; Set the low status byte to one.
88:ACEB   8  16   LDA #$5E
88:ACED   8  16   STA $000A,X       ; Assign the enemy ID $5E.
88:ACF0   8  16   TYA
88:ACF1   8  16   STA $000B,X       ; Write the eye index. STA retains Z from TYA.
88:ACF4   8  16   BEQ $88:ACFA      ; Zero selects the left pointer field.
88:ACF6   8  16   STX $35           ; Save the right slot address at room +$35.
88:ACF8   8  16   BRA $88:ACFC
```

### 88:ACFA

Save the left slot and initialize both integer socket positions.

```asm
; Source    M   X   Instruction       Interpretation
88:ACFA   8  16   STX $33           ; Store the left slot at +$33.
88:ACFC   8  16   PHY               ; Both sides save the loop index before computing a four-byte displacement.
88:ACFD   8  16   REP #$20
88:ACFF  16  16   AND #$00FF
88:AD02  16  16   ASL A
88:AD03  16  16   ASL A
88:AD04  16  16   TAY
88:AD05  16  16   LDA $D4EC,Y       ; The $86D4EC records contain integer X and Y words.
88:AD08  16  16   STA $0005,X       ; Right X is 5304 and left X is 5192.
88:AD0B  16  16   LDA $D4EE,Y
88:AD0E  16  16   STA $0008,X       ; Both use Y = 83.
88:AD11  16  16   SEP #$20
88:AD13   8  16   PLY
88:AD14   8  16   DEY
88:AD15   8  16   BPL $88:ACE2      ; Continue with index zero after the right slot.
88:AD17   8  16   SEP #$10          ; Restore byte indexes on completion or failed allocation.
88:AD19   8   8   RTS
```

### 88:AADD

Issue a room command while both eyes are available.

```asm
; Source    M   X   Instruction       Interpretation
88:AADD   8   8   LDA #$04
88:AADF   8   8   STA $03           ; Prepare to watch completion.
88:AAE1   8   8   LDA $1F3F
88:AAE4   8   8   ORA $1F40
88:AAE7   8   8   BMI $88:AB25      ; Bit 7 in either status selects the alternate command path.
88:AAE9   8   8   REP #$10
88:AAEB   8  16   JSL $849086       ; Draw one pair index.
88:AAEF   8  16   AND #$1E          ; Use bits 1 through 4 for a two-byte row.
88:AAF1   8  16   XBA
88:AAF2   8  16   LDA #$00
88:AAF4   8  16   XBA
88:AAF5   8  16   TAY
88:AAF6   8  16   JSL $849086       ; Make an independent side draw.
88:AAFA   8  16   LSR A
88:AAFB   8  16   BCS $88:AB0A      ; An odd value chooses the right slot.
88:AAFD   8  16   LDX $33
88:AAFF   8  16   LDA $D504,Y       ; The first byte of the selected pair controls the left eye.
88:AB02   8  16   STA $0002,X       ; Write its command.
88:AB05   8  16   STZ $0003,X       ; Reset the selected eye substate.
88:AB08   8  16   BRA $88:AB15
```

### 88:AB0A

Issue the right command and initialize a shared repeat count.

```asm
; Source    M   X   Instruction       Interpretation
88:AB0A   8  16   LDX $35           ; Read the right address.
88:AB0C   8  16   LDA $D505,Y       ; Use the second byte of the pair.
88:AB0F   8  16   STA $0002,X       ; Store the right command.
88:AB12   8  16   STZ $0003,X       ; Clear its substate.
88:AB15   8  16   JSL $849086       ; Both sides draw a repeat seed here.
88:AB19   8  16   AND #$03
88:AB1B   8  16   INC A
88:AB1C   8  16   INC A
88:AB1D   8  16   STA $3A           ; Save 2 + (draw & 3) on the room.
88:AB1F   8  16   STA $003A,X       ; Copy the same byte to the selected eye, even for a non-volley command.
88:AB22   8  16   SEP #$10
88:AB24   8   8   RTS
```

### 88:AB25

Broadcast a command when an eye status has bit 7 set.

```asm
; Source    M   X   Instruction       Interpretation
88:AB25   8   8   REP #$10
88:AB27   8  16   JSL $849086
88:AB2B   8  16   AND #$01          ; Choose one of two entries.
88:AB2D   8  16   XBA
88:AB2E   8  16   LDA #$00
88:AB30   8  16   XBA
88:AB31   8  16   TAY
88:AB32   8  16   LDX $33
88:AB34   8  16   LDA $D524,Y       ; The two bytes at $86D524 are split and volley.
88:AB37   8  16   STA $0002,X       ; Write the saved left address even in the one-survivor branch.
88:AB3A   8  16   STZ $0003,X       ; Reset its step.
88:AB3D   8  16   JSL $849086       ; Draw the repeat seed once.
88:AB41   8  16   AND #$03
88:AB43   8  16   INC A
88:AB44   8  16   INC A
88:AB45   8  16   STA $3A
88:AB47   8  16   STA $003A,X       ; Copy the repeat seed to the left slot.
88:AB4A   8  16   LDX $35           ; Reuse Y for the same command on the saved right address.
88:AB4C   8  16   LDA $D524,Y
88:AB4F   8  16   STA $0002,X       ; Both slots receive the same command.
88:AB52   8  16   STZ $0003,X       ; Reset the right step.
88:AB55   8  16   LDA $3A
88:AB57   8  16   STA $003A,X       ; Reuse the count from the room.
88:AB5A   8  16   SEP #$10
88:AB5C   8   8   RTS
```

### 88:AB5D

Wait for the eye status bytes.

```asm
; Source    M   X   Instruction       Interpretation
88:AB5D   8   8   LDA $1F3F
88:AB60   8   8   ORA $1F40
88:AB63   8   8   AND #$7F          ; Mask away the destroyed bit after combining both statuses.
88:AB65   8   8   BNE $88:AB76      ; Any remaining low bit delays the round countdown.
88:AB67   8   8   DEC $39           ; Count one completed round when neither eye is busy.
88:AB69   8   8   BNE $88:AB72      ; Nonzero rounds return to selection.
88:AB6B   8   8   LDA #$02
88:AB6D   8   8   STA $02           ; Exhaustion switches the room command.
88:AB6F   8   8   STZ $03           ; Reset room step.
88:AB71   8   8   RTS
```

### 88:AB72

Return to the room command selector.

```asm
; Source    M   X   Instruction       Interpretation
88:AB72   8   8   LDA #$02
88:AB74   8   8   STA $03           ; Another round uses room step two.
88:AB76   8   8   RTS
```

### 88:AE0B

Dispatch the eye lifecycle.

```asm
; Source    M   X   Instruction       Interpretation
88:AE0B   8   8   LDX $01
88:AE0D   8   8   JMP ($AE10,X)     ; Use the already scaled offset in +$01 to tail-jump in bank $88.
```

### 88:AE16

Initialize a new eye.

```asm
; Source    M   X   Instruction       Interpretation
88:AE16   8   8   JSL $82827D       ; The shared initializer sets phase two. The $5E metadata pair at $86A69E is $9B, $8F.
88:AE1A   8   8   LDA #$06
88:AE1C   8   8   STA $12           ; Use the idle queue selector six.
88:AE1E   8   8   LDA #$07
88:AE20   8   8   STA $28           ; Start on receiver row seven.
88:AE22   8   8   LDA #$0A
88:AE24   8   8   STA $27           ; Initialize ten health points.
88:AE26   8   8   LDA #$06
88:AE28   8   8   STA $26           ; Set body damage to six.
88:AE2A   8   8   LDA #$37
88:AE2C   8   8   STA $20           ; Low pointer byte $37.
88:AE2E   8   8   LDA #$D5
88:AE30   8   8   STA $21           ; High pointer byte $D5. The record in bank $86 is centered with half extents twelve.
88:AE32   8   8   STZ $33           ; Clear the local suppression flags.
88:AE34   8   8   STZ $3C           ; Clear hit recovery.
88:AE36   8   8   LDA $11
88:AE38   8   8   AND #$EF
88:AE3A   8   8   STA $3B           ; Save the initial flag byte with bit 4 clear.
88:AE3C   8   8   RTL
```

### 88:AE3D

Execute the selected attack and apply contact and hit recovery.

```asm
; Source    M   X   Instruction       Interpretation
88:AE3D   8   8   LDA $3B
88:AE3F   8   8   STA $11           ; Reload saved flags before every active command update.
88:AE41   8   8   LDX $02
88:AE43   8   8   JSR ($AE89,X)     ; Call the command table. A local step returns directly to $AE46.
88:AE46   8   8   LDA #$01
88:AE48   8   8   STA $30           ; Initially suppress the weapon path.
88:AE4A   8   8   BIT $33
88:AE4C   8   8   BVS $88:AE79      ; When bit 6 of +$33 is set skip both collision helpers, including body damage.
88:AE4E   8   8   STZ $30           ; Otherwise clear the gate before weapon checks.
88:AE50   8   8   JSL $849B43       ; The weapon helper returns a classification in byte A. The controlled room uses real weapon ID zero centered on (5304,83) or (5192,83), descriptor $D537.
88:AE54   8   8   BEQ $88:AE75      ; Zero bypasses hit handling but still reaches body contact.
88:AE56   8   8   BPL $88:AE63      ; A positive result skips the destruction setup.
88:AE58   8   8   LDA #$04          ; On the last HP the right hit is at t133 and the left at t166. HP two survives at one.
88:AE5A   8   8   STA $01           ; A negative result schedules primary phase four for the following dispatch.
88:AE5C   8   8   JSR $B1D0         ; Attempt the local burst.
88:AE5F   8   8   JSL $84A4AB       ; Run the shared destruction service before the common nonzero-hit path.
88:AE63   8   8   LDA #$0E
88:AE65   8   8   TRB $11           ; Clear flag bits 1 through 3 on this update.
88:AE67   8   8   LDA #$13
88:AE69   8   8   JSL $8088A2       ; Submit the hit request.
88:AE6D   8   8   LDA #$05
88:AE6F   8   8   STA $28           ; Switch to receiver row five.
88:AE71   8   8   LDA #$3C
88:AE73   8   8   STA $3C           ; Initialize sixty ticks.
88:AE75   8   8   JSL $849B03       ; Run body contact when allowed, including after hit handling.
88:AE79   8   8   LDA $3C
88:AE7B   8   8   BEQ $88:AE85      ; Skip recovery work when the counter is already zero.
88:AE7D   8   8   DEC $3C           ; A newly loaded sixty becomes 59 during the hit update itself.
88:AE7F   8   8   BNE $88:AE85      ; Keep the alternate receiver until the decrement reaches zero.
88:AE81   8   8   LDA #$07
88:AE83   8   8   STA $28           ; Restore receiver seven.
88:AE85   8   8   JML $8280B4       ; Tail transfer to the queue helper.
```

### 88:AE93

Publish idle once per completed command.

```asm
; Source    M   X   Instruction       Interpretation
88:AE93   8   8   LDX $03
88:AE95   8   8   BNE $88:AEAC      ; Skip repeated idle setup.
88:AE97   8   8   INC $03           ; Latch entry until the room resets +$03.
88:AE99   8   8   LDA #$06
88:AE9B   8   8   STA $12           ; Restore the closed queue selector.
88:AE9D   8   8   LDX $0B
88:AE9F   8   8   STZ $1F3F,X       ; Clear the status for this side.
88:AEA2   8   8   LDA #$40
88:AEA4   8   8   TSB $33           ; Set bit 6 to block both contact paths.
88:AEA6   8   8   LDA #$00
88:AEA8   8   8   JSL $848F07       ; Select script zero.
88:AEAC   8   8   RTS
```

### 88:AEAD

Chase step selection.

```asm
; Source    M   X   Instruction       Interpretation
88:AEAD   8   8   LDX $03
88:AEAF   8   8   JMP ($AEB2,X)     ; Jump through a bank $88 word at byte offset +$03.
```

### 88:AEBE

Chase opening.

```asm
; Source    M   X   Instruction       Interpretation
88:AEBE   8   8   LDA #$02
88:AEC0   8   8   STA $03           ; Enter step two.
88:AEC2   8   8   LDA #$04
88:AEC4   8   8   STA $12           ; Use queue selector four.
88:AEC6   8   8   LDA $11
88:AEC8   8   8   AND #$F1
88:AECA   8   8   ORA #$0A
88:AECC   8   8   STA $11           ; Store the working flag byte for the attack.
88:AECE   8   8   STA $3B           ; Persist flags for the next update.
88:AED0   8   8   LDA #$01
88:AED2   8   8   JSL $848F07       ; Select script one.
88:AED6   8   8   JMP $B1C8         ; Publish busy for this eye.
```

### 88:AF61

Chase closing.

```asm
; Source    M   X   Instruction       Interpretation
88:AF61   8   8   LDA $0F
88:AF63   8   8   BPL $88:AF69      ; Wait for bit 7 of the script flags.
88:AF65   8   8   STZ $02           ; Return the command to idle on completion.
88:AF67   8   8   STZ $03           ; Clear the step so idle publishes on its next update.
88:AF69   8   8   JSL $848EEA       ; Advance the script even on the transition.
88:AF6D   8   8   RTS
```

### 88:AF6E

Single shot step selection.

```asm
; Source    M   X   Instruction       Interpretation
88:AF6E   8   8   LDX $03
88:AF70   8   8   JMP ($AF73,X)     ; Jump through a bank $88 word at byte offset +$03.
```

### 88:AF7D

Single shot opening.

```asm
; Source    M   X   Instruction       Interpretation
88:AF7D   8   8   LDA #$02
88:AF7F   8   8   STA $03           ; Enter step two.
88:AF81   8   8   LDA #$04
88:AF83   8   8   STA $12           ; Use queue selector four.
88:AF85   8   8   LDA $11
88:AF87   8   8   AND #$F9
88:AF89   8   8   STA $11           ; Store the working flag byte for the attack.
88:AF8B   8   8   STA $3B           ; Persist flags for the next update.
88:AF8D   8   8   LDA #$01
88:AF8F   8   8   JSL $848F07       ; Select script one.
88:AF93   8   8   JMP $B1C8         ; Publish busy for this eye.
```

### 88:AFD0

Single shot closing.

```asm
; Source    M   X   Instruction       Interpretation
88:AFD0   8   8   LDA $0F
88:AFD2   8   8   BPL $88:AFD8      ; Wait for bit 7 of the script flags.
88:AFD4   8   8   STZ $02           ; Return the command to idle on completion.
88:AFD6   8   8   STZ $03           ; Clear the step so idle publishes on its next update.
88:AFD8   8   8   JSL $848EEA       ; Advance the script even on the transition.
88:AFDC   8   8   RTS
```

### 88:AFDD

Split step selection.

```asm
; Source    M   X   Instruction       Interpretation
88:AFDD   8   8   LDX $03
88:AFDF   8   8   JMP ($AFE2,X)     ; Jump through a bank $88 word at byte offset +$03.
```

### 88:AFF0

Split opening.

```asm
; Source    M   X   Instruction       Interpretation
88:AFF0   8   8   LDA #$02
88:AFF2   8   8   STA $03           ; Enter step two.
88:AFF4   8   8   LDA #$04
88:AFF6   8   8   STA $12           ; Use queue selector four.
88:AFF8   8   8   LDA $11
88:AFFA   8   8   AND #$F1
88:AFFC   8   8   ORA #$0C
88:AFFE   8   8   STA $11           ; Store the working flag byte for the attack.
88:B000   8   8   STA $3B           ; Persist flags for the next update.
88:B002   8   8   LDA #$01
88:B004   8   8   JSL $848F07       ; Select script one.
88:B008   8   8   JMP $B1C8         ; Publish busy for this eye.
```

### 88:B09E

Split closing.

```asm
; Source    M   X   Instruction       Interpretation
88:B09E   8   8   LDA $0F
88:B0A0   8   8   BPL $88:B0A6      ; Wait for bit 7 of the script flags.
88:B0A2   8   8   STZ $02           ; Return the command to idle on completion.
88:B0A4   8   8   STZ $03           ; Clear the step so idle publishes on its next update.
88:B0A6   8   8   JSL $848EEA       ; Advance the script even on the transition.
88:B0AA   8   8   RTS
```

### 88:B0AB

Volley step selection.

```asm
; Source    M   X   Instruction       Interpretation
88:B0AB   8   8   LDX $03
88:B0AD   8   8   JMP ($B0B0,X)     ; Jump through a bank $88 word at byte offset +$03.
```

### 88:B0BA

Volley opening.

```asm
; Source    M   X   Instruction       Interpretation
88:B0BA   8   8   LDA #$02
88:B0BC   8   8   STA $03           ; Enter step two.
88:B0BE   8   8   LDA #$04
88:B0C0   8   8   STA $12           ; Use queue selector four.
88:B0C2   8   8   LDA $11
88:B0C4   8   8   AND #$F1
88:B0C6   8   8   ORA #$0C
88:B0C8   8   8   STA $11           ; Store the working flag byte for the attack.
88:B0CA   8   8   STA $3B           ; Persist flags for the next update.
88:B0CC   8   8   LDA #$01
88:B0CE   8   8   JSL $848F07       ; Select script one.
88:B0D2   8   8   JMP $B1C8         ; Publish busy for this eye.
```

### 88:B126

Volley closing.

```asm
; Source    M   X   Instruction       Interpretation
88:B126   8   8   LDA $0F
88:B128   8   8   BPL $88:B12E      ; Wait for bit 7 of the script flags.
88:B12A   8   8   STZ $02           ; Return the command to idle on completion.
88:B12C   8   8   STZ $03           ; Clear the step so idle publishes on its next update.
88:B12E   8   8   JSL $848EEA       ; Advance the script even on the transition.
88:B132   8   8   RTS
```

### 88:AED9

Aim a chase and set two independent word counters.

```asm
; Source    M   X   Instruction       Interpretation
88:AED9   8   8   LDA $0F
88:AEDB   8   8   BPL $88:AF1C      ; Until the script exposes bit 7 only advance it.
88:AEDD   8   8   LDA #$04
88:AEDF   8   8   STA $03           ; Enter the outbound phase.
88:AEE1   8   8   LDA #$40
88:AEE3   8   8   TRB $33           ; Clear suppression before the common contact tail.
88:AEE5   8   8   JSL $84A07C       ; Quantize the player direction to one of 32 headings.
88:AEE9   8   8   ASL A
88:AEEA   8   8   ASL A
88:AEEB   8   8   TAX               ; Four bytes per vector.
88:AEEC   8   8   REP #$20
88:AEEE  16   8   LDA $EEB7,X
88:AEF1  16   8   STA $1A           ; Store signed horizontal velocity.
88:AEF3  16   8   LDA $EEB9,X
88:AEF6  16   8   STA $1C           ; Store signed upward velocity.
88:AEF8  16   8   LDA $05
88:AEFA  16   8   STA $0000         ; Stage the integer eye coordinates for distance.
88:AEFD  16   8   LDA $08
88:AEFF  16   8   STA $0002         ; Eye Y.
88:AF02  16   8   LDA $0BAD
88:AF05  16   8   STA $0004         ; Player X.
88:AF08  16   8   LDA $0BB0
88:AF0B  16   8   STA $0006         ; Player Y.
88:AF0E  16   8   JSL $80CEB0       ; The distance service replaces $0000 with a word and restores the caller widths.
88:AF12  16   8   LDA $0000
88:AF15  16   8   LSR A             ; Truncate by two without a minimum check.
88:AF16  16   8   STA $34           ; Set outbound count.
88:AF18  16   8   STA $36           ; Use the same initial value for return.
88:AF1A  16   8   SEP #$20
88:AF1C   8   8   JSL $848EEA       ; Advance the opening script.
88:AF20   8   8   RTS
```

### 88:AF21

Integrate before counting down the outbound chase.

```asm
; Source    M   X   Instruction       Interpretation
88:AF21   8   8   JSL $82820A       ; Move by signed VX and subtract signed upward VY.
88:AF25   8   8   REP #$20
88:AF27  16   8   DEC $34           ; Decrement the 16-bit count. Initial zero wraps to $FFFF.
88:AF29  16   8   SEP #$20
88:AF2B   8   8   BNE $88:AF35      ; Use the zero flag retained through SEP.
88:AF2D   8   8   LDA #$06
88:AF2F   8   8   STA $03           ; Select the hold.
88:AF31   8   8   LDA #$3C
88:AF33   8   8   STA $38           ; Load sixty updates.
88:AF35   8   8   RTS
```

### 88:AF36

Reverse at the end of the chase hold.

```asm
; Source    M   X   Instruction       Interpretation
88:AF36   8   8   DEC $38
88:AF38   8   8   BNE $88:AF41      ; No movement during this hold.
88:AF3A   8   8   LDA #$08
88:AF3C   8   8   STA $03           ; Select the return step.
88:AF3E   8   8   JMP $B152         ; Negate both velocities on the expiry tick.
```

### 88:AF41

Return during the hold.

```asm
; Source    M   X   Instruction       Interpretation
88:AF41   8   8   RTS               ; Leave the current step intact.
```

### 88:AF42

Consume the return count before stepping.

```asm
; Source    M   X   Instruction       Interpretation
88:AF42   8   8   REP #$20
88:AF44  16   8   DEC $36           ; Use the second word counter.
88:AF46  16   8   SEP #$20
88:AF48   8   8   BNE $88:AF5C      ; Only nonzero results move. A positive initial count N gives N - 1 return integrations.
88:AF4A   8   8   LDA #$0A
88:AF4C   8   8   STA $03           ; Select closing.
88:AF4E   8   8   LDA #$40
88:AF50   8   8   TSB $33           ; Suppress contact immediately.
88:AF52   8   8   JSR $B167         ; Snap integer coordinates to the socket.
88:AF55   8   8   LDA #$10
88:AF57   8   8   JSL $848F07       ; Select script $10.
88:AF5B   8   8   RTS
```

### 88:AF5C

Move inward on a nonfinal chase step.

```asm
; Source    M   X   Instruction       Interpretation
88:AF5C   8   8   JSL $82820A       ; Integrate the negated velocity.
88:AF60   8   8   RTS
```

### 88:AF96

Single shot exposure.

```asm
; Source    M   X   Instruction       Interpretation
88:AF96   8   8   LDA $0F
88:AF98   8   8   BPL $88:AFA6      ; Wait for bit 7 before exposing the eye.
88:AF9A   8   8   LDA #$04
88:AF9C   8   8   STA $03           ; Select step four.
88:AF9E   8   8   LDA #$40
88:AFA0   8   8   TRB $33           ; Clear the contact suppression bit.
88:AFA2   8   8   LDA #$0F
88:AFA4   8   8   STA $38           ; Arm a fifteen-update delay.
88:AFA6   8   8   JSL $848EEA       ; Advance the opening script.
88:AFAA   8   8   RTS
```

### 88:B00B

Split exposure.

```asm
; Source    M   X   Instruction       Interpretation
88:B00B   8   8   LDA $0F
88:B00D   8   8   BPL $88:B01B      ; Wait for bit 7 before exposing the eye.
88:B00F   8   8   LDA #$04
88:B011   8   8   STA $03           ; Select step four.
88:B013   8   8   LDA #$40
88:B015   8   8   TRB $33           ; Clear the contact suppression bit.
88:B017   8   8   LDA #$0F
88:B019   8   8   STA $38           ; Arm a fifteen-update delay.
88:B01B   8   8   JSL $848EEA       ; Advance the opening script.
88:B01F   8   8   RTS
```

### 88:B0D5

Volley exposure.

```asm
; Source    M   X   Instruction       Interpretation
88:B0D5   8   8   LDA $0F
88:B0D7   8   8   BPL $88:B0E5      ; Wait for bit 7 before exposing the eye.
88:B0D9   8   8   LDA #$04
88:B0DB   8   8   STA $03           ; Select step four.
88:B0DD   8   8   LDA #$40
88:B0DF   8   8   TRB $33           ; Clear the contact suppression bit.
88:B0E1   8   8   LDA #$0F
88:B0E3   8   8   STA $38           ; Arm a fifteen-update delay.
88:B0E5   8   8   JSL $848EEA       ; Advance the opening script.
88:B0E9   8   8   RTS
```

### 88:AFAB

Attempt one aimed shot.

```asm
; Source    M   X   Instruction       Interpretation
88:AFAB   8   8   DEC $38
88:AFAD   8   8   BNE $88:AFBC      ; Wait for fifteen decrements.
88:AFAF   8   8   LDA #$06
88:AFB1   8   8   STA $03           ; Select the recovery hold.
88:AFB3   8   8   LDA #$3C
88:AFB5   8   8   STA $38           ; Set sixty ticks before requesting the projectile.
88:AFB7   8   8   LDA #$00
88:AFB9   8   8   JSR $B17E         ; Use zero heading offset. Exhaustion does not repeat this step.
88:AFBC   8   8   RTS
```

### 88:AFBD

Close after the single shot.

```asm
; Source    M   X   Instruction       Interpretation
88:AFBD   8   8   DEC $38
88:AFBF   8   8   BNE $88:AFCF      ; Remain exposed while the countdown is nonzero.
88:AFC1   8   8   LDA #$08
88:AFC3   8   8   STA $03           ; Select closing.
88:AFC5   8   8   LDA #$40
88:AFC7   8   8   TSB $33           ; Block both checks.
88:AFC9   8   8   LDA #$10
88:AFCB   8   8   JSL $848F07       ; Start the closing script.
88:AFCF   8   8   RTS
```

### 88:B020

Assign the split headings from one RNG draw.

```asm
; Source    M   X   Instruction       Interpretation
88:B020   8   8   DEC $38
88:B022   8   8   BNE $88:B060      ; Wait for the initial fifteen updates.
88:B024   8   8   LDA #$06
88:B026   8   8   STA $03           ; Set the outbound step.
88:B028   8   8   JSL $849086       ; Consume one draw.
88:B02C   8   8   AND #$1C          ; Select one of eight four-byte rows using bits 2 through 4.
88:B02E   8   8   TAX
88:B02F   8   8   LDA $D53B,X
88:B032   8   8   STA $34           ; Keep row byte zero as the moving eye offset.
88:B034   8   8   LDA $D53C,X
88:B037   8   8   STA $38           ; Temporarily save byte one for the second projectile.
88:B039   8   8   LDA $D53D,X
88:B03C   8   8   JSR $B17E         ; Attempt the first projectile with row byte two.
88:B03F   8   8   LDA $38
88:B041   8   8   JSR $B17E         ; Attempt the second with byte one even if the first failed.
88:B044   8   8   LDA $34
88:B046   8   8   STA $39           ; Copy the eye offset into the heading helper argument.
88:B048   8   8   JSR $B13E         ; Compute the eye heading independently of allocation success.
88:B04B   8   8   ASL A
88:B04C   8   8   ASL A
88:B04D   8   8   TAX
88:B04E   8   8   REP #$20
88:B050  16   8   LDA $EEB7,X
88:B053  16   8   STA $1A           ; Set VX from the selected vector.
88:B055  16   8   LDA $EEB9,X
88:B058  16   8   STA $1C           ; Set the upward velocity.
88:B05A  16   8   SEP #$20
88:B05C   8   8   LDA #$3C
88:B05E   8   8   STA $38           ; Replace the temporary offset with a sixty-tick count.
88:B060   8   8   RTS
```

### 88:B061

Reverse at the end of the split outward leg.

```asm
; Source    M   X   Instruction       Interpretation
88:B061   8   8   DEC $38
88:B063   8   8   BNE $88:B070      ; Nonzero takes one step. The counter gives 59 integrations.
88:B065   8   8   LDA #$08
88:B067   8   8   STA $03           ; Select the hold.
88:B069   8   8   LDA #$3C
88:B06B   8   8   STA $38           ; Reload sixty.
88:B06D   8   8   JMP $B152         ; Negate the velocity before the stationary hold.
```

### 88:B070

Move the split eye outward.

```asm
; Source    M   X   Instruction       Interpretation
88:B070   8   8   JSL $82820A       ; Advance only on nonzero countdown results.
88:B074   8   8   RTS
```

### 88:B075

Hold the split position.

```asm
; Source    M   X   Instruction       Interpretation
88:B075   8   8   DEC $38
88:B077   8   8   BNE $88:B082      ; Stay still for the full countdown.
88:B079   8   8   LDA #$0A
88:B07B   8   8   STA $03           ; Select the return leg.
88:B07D   8   8   LDA #$3C
88:B07F   8   8   STA $38           ; Reset to sixty.
88:B081   8   8   RTS
```

### 88:B082

Remain in the split hold.

```asm
; Source    M   X   Instruction       Interpretation
88:B082   8   8   RTS               ; Return with the current step unchanged.
```

### 88:B083

Finish the split return.

```asm
; Source    M   X   Instruction       Interpretation
88:B083   8   8   DEC $38
88:B085   8   8   BNE $88:B099      ; The return also takes 59 integrations.
88:B087   8   8   LDA #$0C
88:B089   8   8   STA $03           ; Select the closing step.
88:B08B   8   8   LDA #$40
88:B08D   8   8   TSB $33           ; Suppress both contact paths.
88:B08F   8   8   JSR $B167         ; Restore integer socket position.
88:B092   8   8   LDA #$10
88:B094   8   8   JSL $848F07       ; Select script $10.
88:B098   8   8   RTS
```

### 88:B099

Move the split eye back.

```asm
; Source    M   X   Instruction       Interpretation
88:B099   8   8   JSL $82820A       ; Integrate the reversed split velocity.
88:B09D   8   8   RTS
```

### 88:B0EA

Test the volley repeat count before each burst.

```asm
; Source    M   X   Instruction       Interpretation
88:B0EA   8   8   DEC $38
88:B0EC   8   8   BNE $88:B118      ; Wait fifteen ticks initially, one tick after each hold.
88:B0EE   8   8   DEC $3A           ; Predecrement the supplied count of two through five.
88:B0F0   8   8   BNE $88:B101      ; Only nonzero takes a burst. The room seed therefore yields one through four bursts.
88:B0F2   8   8   LDA #$08
88:B0F4   8   8   STA $03           ; Select closing without shooting.
88:B0F6   8   8   LDA #$40
88:B0F8   8   8   TSB $33           ; Block both contacts.
88:B0FA   8   8   LDA #$10
88:B0FC   8   8   JSL $848F07       ; Load the closing script.
88:B100   8   8   RTS
```

### 88:B101

Attempt three projectile slots independently.

```asm
; Source    M   X   Instruction       Interpretation
88:B101   8   8   LDA #$06
88:B103   8   8   STA $03           ; Select the hold.
88:B105   8   8   LDA #$5A
88:B107   8   8   STA $38           ; Set 90 ticks.
88:B109   8   8   LDA #$00
88:B10B   8   8   JSR $B17E         ; First offset zero.
88:B10E   8   8   LDA #$02
88:B110   8   8   JSR $B17E         ; Second offset +2.
88:B113   8   8   LDA #$FE
88:B115   8   8   JMP $B17E         ; Tail jump on the last offset -2. Each failed attempt returns independently.
```

### 88:B118

Wait before a burst.

```asm
; Source    M   X   Instruction       Interpretation
88:B118   8   8   RTS               ; The repeat byte remains unchanged.
```

### 88:B119

Space successive bursts.

```asm
; Source    M   X   Instruction       Interpretation
88:B119   8   8   DEC $38
88:B11B   8   8   BNE $88:B125      ; Wait until the 90th decrement.
88:B11D   8   8   LDA #$04
88:B11F   8   8   STA $03           ; Return to the repeat test.
88:B121   8   8   LDA #$01
88:B123   8   8   STA $38           ; Insert one more decrement on the next update, giving 91 ticks between attempts.
88:B125   8   8   RTS
```

### 88:B133

Publish the destroyed state on the following lifecycle dispatch.

```asm
; Source    M   X   Instruction       Interpretation
88:B133   8   8   LDX $0B
88:B135   8   8   LDA #$80          ; Index zero selects left and one selects right.
88:B137   8   8   STA $1F3F,X       ; Store $80 in the matching room status. The status appears one update after impact at t134 or t167. Both cleanup paths leave +$27 at $80.
88:B13A   8   8   JML $828398       ; Clear the local slot without following an event link.
```

### 88:B13E

Wrap a signed spread offset into the heading range.

```asm
; Source    M   X   Instruction       Interpretation
88:B13E   8   8   JSL $84A07C       ; The aim service restores caller status. It is used with both byte and word indexes.
88:B142   8   8   CLC
88:B143   8   8   ADC $39           ; Add signed offset zero or plus or minus two.
88:B145   8   8   BPL $88:B14A      ; Negative byte results require addition of 32.
88:B147   8   8   CLC
88:B148   8   8   ADC #$20
88:B14A   8   8   CMP #$20
88:B14C   8   8   BMI $88:B151      ; For these bounded inputs a value below 32 is ready.
88:B14E   8   8   SEC
88:B14F   8   8   SBC #$20          ; Subtract 32 once for upper wrap.
88:B151   8   8   RTS
```

### 88:B152

Negate both motion words.

```asm
; Source    M   X   Instruction       Interpretation
88:B152   8   8   REP #$20
88:B154  16   8   LDA $1A
88:B156  16   8   EOR #$FFFF
88:B159  16   8   INC A
88:B15A  16   8   STA $1A           ; Negate VX using complement plus one.
88:B15C  16   8   LDA $1C
88:B15E  16   8   EOR #$FFFF
88:B161  16   8   INC A
88:B162  16   8   STA $1C           ; Negate the upward velocity in the same way.
88:B164  16   8   SEP #$20
88:B166   8   8   RTS
```

### 88:B167

Restore the integer socket only.

```asm
; Source    M   X   Instruction       Interpretation
88:B167   8   8   REP #$20
88:B169  16   8   LDA $0B
88:B16B  16   8   AND #$00FF        ; Keep the one-byte side index.
88:B16E  16   8   ASL A
88:B16F  16   8   ASL A
88:B170  16   8   TAX               ; Multiply by four for the socket row.
88:B171  16   8   LDA $D4EC,X
88:B174  16   8   STA $05           ; Replace integer X without clearing +$04.
88:B176  16   8   LDA $D4EE,X
88:B179  16   8   STA $08           ; Replace integer Y without clearing +$07. Velocity is untouched.
88:B17B  16   8   SEP #$20
88:B17D   8   8   RTS
```

### 88:B17E

Request a shot slot.

```asm
; Source    M   X   Instruction       Interpretation
88:B17E   8   8   STA $0000         ; Save the signed angle byte in absolute scratch.
88:B181   8   8   JSL $828358       ; Scan eight $40-byte projectile slots from $1428. The allocator returns M8 and X16.
```

### 88:B185

Commit a shot after successful allocation.

```asm
; Source    M   X   Instruction       Interpretation
88:B185   8  16   BNE $88:B1C5      ; Failure jumps straight to width restoration.
88:B187   8  16   INC $0000,X       ; Activate the free slot.
88:B18A   8  16   LDA #$26
88:B18C   8  16   STA $000A,X       ; Set projectile ID $26.
88:B18F   8  16   LDA $11
88:B191   8  16   AND #$F9
88:B193   8  16   STA $0011,X       ; Copy the flags with bits 1 and 2 cleared.
88:B196   8  16   LDA $18
88:B198   8  16   STA $0018,X       ; Copy the metadata byte.
88:B19B   8  16   PHX               ; Save the word slot index around aim selection.
88:B19C   8  16   LDA $0000
88:B19F   8  16   STA $39           ; Pass the saved angle offset to the helper.
88:B1A1   8  16   JSR $B13E         ; Use the adjusted heading.
88:B1A4   8  16   PLX               ; Restore the selected slot.
88:B1A5   8  16   REP #$20
88:B1A7  16  16   AND #$00FF
88:B1AA  16  16   ASL A
88:B1AB  16  16   ASL A
88:B1AC  16  16   TAY               ; Use a four-byte stride in the heading table.
88:B1AD  16  16   LDA $EEB7,Y
88:B1B0  16  16   STA $001A,X       ; Set projectile VX.
88:B1B3  16  16   LDA $EEB9,Y
88:B1B6  16  16   STA $001C,X       ; Set projectile upward velocity.
88:B1B9  16  16   LDA $05
88:B1BB  16  16   STA $0005,X       ; Copy integer X.
88:B1BE  16  16   LDA $08
88:B1C0  16  16   STA $0008,X       ; Copy integer Y.
88:B1C3  16  16   SEP #$20
88:B1C5   8  16   SEP #$10          ; Both outcomes restore byte indexes.
88:B1C7   8   8   RTS
```

### 88:B1C8

Publish the busy status.

```asm
; Source    M   X   Instruction       Interpretation
88:B1C8   8   8   LDX $0B
88:B1CA   8   8   LDA #$01
88:B1CC   8   8   STA $1F3F,X       ; Store one for the selected side as soon as opening begins.
88:B1CF   8   8   RTS
```

### 88:B1D0

Create up to sixteen destruction effects.

```asm
; Source    M   X   Instruction       Interpretation
88:B1D0   8   8   REP #$10
88:B1D2   8  16   LDA $11
88:B1D4   8  16   ORA #$20
88:B1D6   8  16   STA $7F838F       ; Publish flags with bit 5 set to the runtime table entry $7F838F.
88:B1DA   8  16   LDY #$000F        ; Start the descending loop at fifteen.
88:B1DD   8  16   JSL $8282D3       ; Search the small pool at $1928, stride $20, stopping below $1D08.
88:B1E1   8  16   BNE $88:B213      ; On exhaustion stop immediately before any RNG draw for that attempt.
88:B1E3   8  16   INC $0000,X       ; Activate one slot.
88:B1E6   8  16   LDA #$2B
88:B1E8   8  16   STA $000A,X       ; Use small-pool ID $2B.
88:B1EB   8  16   LDA $11
88:B1ED   8  16   STA $0011,X       ; Copy the current flags.
88:B1F0   8  16   EOR #$40
88:B1F2   8  16   STA $11           ; Alternate bit 6 for the next effect.
88:B1F4   8  16   JSL $849086       ; Draw once per successful allocation.
88:B1F8   8  16   AND #$01
88:B1FA   8  16   CLC
88:B1FB   8  16   ADC #$5B
88:B1FD   8  16   ORA #$80
88:B1FF   8  16   STA $000B,X       ; Set subtype $DB or $DC.
88:B202   8  16   REP #$20
88:B204  16  16   LDA $05
88:B206  16  16   STA $0005,X       ; Copy integer X.
88:B209  16  16   LDA $08
88:B20B  16  16   STA $0008,X       ; Copy integer Y.
88:B20E  16  16   SEP #$20
88:B210   8  16   DEY
88:B211   8  16   BPL $88:B1DD      ; Loop through zero for at most sixteen successful draws.
88:B213   8  16   SEP #$10          ; Restore byte indexes.
88:B215   8   8   RTS
```

### 88:AACC

Choose the room eye sequence length.

```asm
; Source    M   X   Instruction       Interpretation
88:AACC   8   8   LDA #$02
88:AACE   8   8   STA $03           ; Select the command-issuing step.
88:AAD0   8   8   JSL $849086       ; Draw once.
88:AAD4   8   8   AND #$0F          ; Mask the index to sixteen byte entries.
88:AAD6   8   8   TAX
88:AAD7   8   8   LDA $D4F4,X
88:AADA   8   8   STA $39           ; Set one through three rounds.
88:AADC   8   8   RTS
```

### 88:AAC1

Select a room eye sequence step.

```asm
; Source    M   X   Instruction       Interpretation
88:AAC1   8   8   LDX $03
88:AAC3   8   8   JMP ($AAC6,X)     ; Use an even byte offset into a three-word directory.
```

### 80:D4F9

Index the projectile table.

```asm
; Source    M   X   Instruction       Interpretation
80:D4F9   8   8   LDA $0A
80:D4FB   8   8   ASL A
80:D4FC   8   8   TAX
80:D4FD   8   8   JMP ($F793,X)     ; Twice ID $26 selects offset $4C from $80F793.
```

### 80:F8B2

Bridge the eye projectile.

```asm
; Source    M   X   Instruction       Interpretation
80:F8B2   8   8   JSL $888000       ; Independent projectile slot in D.
80:F8B6   8   8   RTS
```

### 88:8000

Initialize and advance the independent projectile.

```asm
; Source    M   X   Instruction       Interpretation
88:8000   8   8   LDX $01
88:8002   8   8   BNE $88:8024      ; Skip initialization after the first dispatch.
88:8004   8   8   INC $01           ; Set phase one.
88:8006   8   8   STZ $30           ; Clear the local contact delay.
88:8008   8   8   STZ $12           ; Use queue selector zero.
88:800A   8   8   LDA #$02
88:800C   8   8   STA $26           ; Set contact damage two.
88:800E   8   8   STA $27           ; Set health two.
88:8010   8   8   STA $28           ; Set receiver two.
88:8012   8   8   LDA #$C5
88:8014   8   8   STA $20
88:8016   8   8   LDA #$C3
88:8018   8   8   STA $21           ; Finish the contact pointer at $C3C5 in DBR $86.
88:801A   8   8   LDA #$9B
88:801C   8   8   STA $16           ; Select group $9B.
88:801E   8   8   LDA #$0F
88:8020   8   8   JSL $848F07       ; Start the script.
88:8024   8   8   JSL $848EEA       ; Advance even on the first dispatch.
88:8028   8   8   JSL $82820A       ; Integrate motion before queue eligibility.
88:802C   8   8   JSL $8280B4       ; Refresh the queue flag.
88:8030   8   8   LDA $0E
88:8032   8   8   BNE $88:8038      ; Nonzero takes the contact path.
88:8034   8   8   JML $8283A3       ; Otherwise release locally.
```

### 88:8038

Test projectile body contact.

```asm
; Source    M   X   Instruction       Interpretation
88:8038   8   8   JML $849B03       ; Tail transfer only for a retained projectile.
```

## Sources

- `docs/bosses/encounters/X1-Rangda.md`
- `MegaEDXCore/Research/mmx1-rangda-bangda.json`
- `XSharp.Bosses.X1/RangdaRoom.cs`
- `XSharp.Bosses.X1/RangdaPart.cs`
- `XSharp.Bosses.X1/Controllers/RangdaPattern.cs`
- `XSharp.Bosses.X1/RangdaShot.cs`
- `XSharp.Tests/X1RangdaTests.cs`
- `EnemyExtractor/RomImage.cs`
- `MegaEDXCore/MegaEDX/MMXCore.cs`
- `tools/parity/test_x1_fortress_victory.py`
- `docs/parity/native-code/x1/x1-actor-5d.md`
- `docs/parity/native-code/x1/x1-rangda-bangda.md`

## Open questions

- The stage 10 fixture drives regular slots in order with DBR $86. Separate launch controls use HP two and a horizontal miss. It does not establish weapon travel time, other command timings or a live route.
- RangdaPart.CloseEye resets the entire position and velocity. The local ROM return writes integer X and Y only and retains the fractions and reversed velocities. The first movement of a later command may therefore need a fractional-state test.
- RangdaPart clamps chase duration to at least one. The ROM shifts the distance and decrements a word before checking zero. A computed zero wraps to $FFFF on the first decrement. A live zero-distance chase was not demonstrated.
- RangdaRoom selects only the surviving eye in its solo branch. Native control writes both saved addresses, demonstrated both for an empty right slot and an injected different occupant. Live reuse in this specific interval still needs measurement.
- RangdaPart.Begin sets a 28-count delay. Measure the order of managed thought and collision relative to Begin before comparing against the two 29-visit native intervals. Closing and recovery after pursuit are separate cases.
