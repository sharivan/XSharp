# X2 — Stage 04 moving hazard and paired command receiver

X2 USA SHA-1 637079014421563283cded6aeaa0604597b2e33c. No type 3 placement directly selects $31. The stage 04 event at $29:E32F is type 3 ID $2E, index 21, parameter zero at (800,2416). Its first allocation requests a $31 receiver. A later allocation requests a moving $31 hazard. Each stores the owner address. The mover periodically posts commands to the receiver through $1F53 and can independently spawn projectile class $0F. With an uninterrupted valid owner, the first return to the lower wait takes 309 active mover visits after initialization. Subsequent cycles take 468. These are deductions from the code, with no assumption about video timing.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| $31 slot | +$00 | 1 | Increment the activation byte after finding a zero first word. | `07:E26B`, `07:E285`, `80:D1C9` |
| $31 slot | +$01 | 1 | Outer dispatch byte. Zero initializes, two updates, four clears on the next call. | `07:E2FE`, `07:E341`, `07:E41F`, `07:E42C`, `07:E44C` |
| $31 mover | +$02 | 1 | Motion offsets 0 rise, 2 upper hold, 4 fall, 6 lower wait, 8 preparation. | `07:E315`, `07:E344`, `07:E372`, `07:E386`, `07:E3BF`, `07:E3D7`, `07:E3ED` |
| $31 mover | +$05 | 2 | Integer X fixed at $0398. Both coordinates are copied to optional projectiles. | `07:E322`, `07:E502` |
| $31 mover | +$07 | 3 | Subpixel Y followed by the integer at +$08. Initialization and both clamps write only the integer. | `07:E327`, `07:E361`, `07:E36E`, `07:E3A8`, `07:E3B5`, `07:E416`, `07:E4B7` |
| $31 slot | +$0A | 1 | Type 3 ID $31. The pool determines the directory. | `80:D221`, `07:E270`, `07:E28A` |
| $31 slot | +$0B | 1 | Zero selects motion. One is the known nonzero request mode. | `07:E273`, `07:E28F`, `07:E2F7` |
| $31 slot | +$0C | 2 | Raw owner address from TDC. Must be an occupied $2E actor outside state four. No generation check. | `07:E279`, `07:E298`, `07:E4C4` |
| $31 mover | +$0E | 1 | Incremented before player contact, then subject to the visibility service. | `80:D21F`, `07:E349`, `07:E34B`, `07:E353` |
| $31 mover | +$11 | 1 | Bit four set at launch, cleared on lower overshoot. Copied to new projectiles. | `07:E3BB`, `07:E3FB`, `07:E4F6` |
| $31 mover | +$1C | 2 | Signed upward velocity in 1/256 pixel units. Preparation +256, ascent +2048, descent -1024. Both stationary phases bypass integration. | `07:E393`, `07:E3E2`, `07:E3F7` |
| $31 mover | +$20 | 2 | Data bank $06 descriptor $CDE2. Signed center offsets (0,116) and radii (27,122) precede the row-command lookup. | `07:E32C`, `07:E34B` |
| $31 mover | +$26 | 1 | Base contact damage eight, subject to target and damage gates. | `07:E332`, `07:E34B` |
| $31 mover | +$27 | 1 | Initialized to two. Zero bypasses player interaction. | `07:E311`, `07:E34B` |
| $31 mover | +$33 | 1 | Decrement before testing. Initial lower wait, later lower waits, upper hold and preparation use 20, 180, 180 and 9 respectively. | `07:E319`, `07:E376`, `07:E380`, `07:E3C3`, `07:E3D1`, `07:E3DB`, `07:E3E9` |
| $31 mover | +$34 | 2 | Integer Y minus camera Y plus background Y modulo 65536. The test uses the current value without comparing the previous row. | `07:E31D`, `07:E395`, `07:E3E4`, `07:E46C`, `07:E498` |
| $31 receiver | +$31 | 2 | Relative directory base $85B9. At $08:C9C3 the service sets DB to five, doubles the low seven bits of +$17 and reads the indexed word at $08:C9DF. It adds the base and restores DB to six. | `07:E441`, `07:E45F` |
| $31 receiver | +$33 | 1 | Bit seven indicates a pending command. Selectors zero and one are posted as $80 and $81. The low bits remain after acknowledgement. | `07:E3A0`, `07:E410`, `07:E430`, `07:E44F`, `07:E455` |
| Low WRAM | $1F53 | 2 | Receiver address published only by successful allocation. The mover reads this pointer on upper hold expiry and launch. | `07:E292`, `07:E39B`, `07:E40B` |
| Low WRAM | $09CC | 1 | Wrapping logic count. Even values allow projectile attempts, odd values allow active projectile submission, multiples of 32 allow secondary effects. | `07:E4E1`, `02:DE41`, `02:DE50` |
| Low WRAM | $002C | 4 | Two stage command argument words, X $0780 and transformed Y. $2A:A800 clears both words. $2A:A811 retains the supplied arguments on entry. | `07:E479`, `07:E47E`, `07:E4A4`, `07:E4AA`, `07:E3C7`, `07:E3FF` |
| $2E owner | +$02 | 1 | During setup, phase two precedes the receiver call. In the active state, reaching $0660 sets phase two before attempting the mover. | `07:E0C5`, `07:E13D`, `07:E15A`, `07:E19D` |
| $0F projectile | +$1A | 2 | Initial signed horizontal velocity selected from eight words at $06:EE38 with a positive cap of +256. | `02:DDCB`, `02:DDD6` |
| $0F projectile | +$1C | 2 | Initial upward velocity +256 despite a random table index. Visits subtract 64 before motion and clamp afterward. | `02:DDE0`, `02:DDEB`, `02:DDF0`, `02:DE1A`, `02:DE27` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:FBF0` | `4F FD` | `80` | `80:FD4F` | `80:D225` | Only $31 among the 128 byte-doubled indexes selects this bridge. |
| `80:FD50` | `F7 E2 07` | encoded | `07:E2F7` | `80:FD4F` | Type 3 child entry. |
| `07:E2FC` | `1F E4` | `07` | `07:E41F` | `07:E2FB` | Nonzero branch. |
| `07:E303` | `09 E3` | `07` | `07:E309` | `07:E300` | Initialize the mover. |
| `07:E305` | `3A E3` | `07` | `07:E33A` | `07:E300` | Validate its owner and step. |
| `07:E307` | `1B E4` | `07` | `07:E41B` | `07:E300` | Clear the mover. |
| `07:E30A` | `22 DA 00` | encoded | `00:DA22` | `07:E309` | Common type 3 defaults. |
| `07:E337` | `90 C6 08` | encoded | `08:C690` | `07:E336` | Initialize the selected script and restore status. |
| `07:E33B` | `C2 E4` | `07` | `07:E4C2` | `07:E33A` | Test owner record through +$0C. |
| `07:E357` | `61 E3` | `07` | `07:E361` | `07:E346` | Rise. |
| `07:E359` | `80 E3` | `07` | `07:E380` | `07:E346` | Hold above. |
| `07:E35B` | `A8 E3` | `07` | `07:E3A8` | `07:E346` | Fall. |
| `07:E35D` | `D1 E3` | `07` | `07:E3D1` | `07:E346` | Wait below. |
| `07:E35F` | `E9 E3` | `07` | `07:E3E9` | `07:E346` | Prepare a rise. |
| `07:E34C` | `52 D7 08` | encoded | `08:D752` | `07:E34B` | Player contact check. |
| `07:E350` | `73 C6 08` | encoded | `08:C673` | `07:E34F` | Advance with status restoration. |
| `07:E354` | `59 D8 00` | encoded | `00:D859` | `07:E353` | Ordinary visibility and submission. |
| `07:E362` | `02 DA 00` | encoded | `00:DA02` | `07:E361` | Vertical integrator. |
| `07:E37B` | `E1 E4` | `07` | `07:E4E1` | `07:E37A` | Try a secondary spawn. |
| `07:E37E` | `67 E4` | `07` | `07:E467` | `07:E37D` | Update rows during ascent. |
| `07:E38B` | `90 C6 08` | encoded | `08:C690` | `07:E38A` | Switch to selector zero. |
| `07:E3A6` | `E1 E4` | `07` | `07:E4E1` | `07:E3A5` | Secondary spawn tail. |
| `07:E3A9` | `02 DA 00` | encoded | `00:DA02` | `07:E3A8` | Integrate the fall. |
| `07:E3C8` | `00 A8 2A` | encoded | `2A:A800` | `07:E3C7` | Stage command with cleared arguments. |
| `07:E3CF` | `93 E4` | `07` | `07:E493` | `07:E3CE` | Update descending rows. |
| `07:E3F2` | `90 C6 08` | encoded | `08:C690` | `07:E3F1` | Restart selector eight. |
| `07:E400` | `00 A8 2A` | encoded | `2A:A800` | `07:E3FF` | Clear arguments and request command three. |
| `07:E417` | `02 DA 00` | encoded | `00:DA02` | `07:E416` | One upward pixel per preparatory step. |
| `07:E41C` | `5C DB 00` | encoded | `00:DB5C` | `07:E41B` | Clear words +$00, +$02 and +$0E. |
| `07:E424` | `2A E4` | `07` | `07:E42A` | `07:E421` | Initialize and fall through. |
| `07:E426` | `45 E4` | `07` | `07:E445` | `07:E421` | Validate and consume requests. |
| `07:E428` | `63 E4` | `07` | `07:E463` | `07:E421` | Clear the receiver. |
| `07:E446` | `C2 E4` | `07` | `07:E4C2` | `07:E445` | Check the same owner criteria. |
| `07:E458` | `90 C6 08` | encoded | `08:C690` | `07:E457` | Consume a pending selector. |
| `07:E45C` | `73 C6 08` | encoded | `08:C673` | `07:E45B` | Advance on each valid receiver visit. |
| `07:E460` | `B8 C9 08` | encoded | `08:C9B8` | `07:E45F` | Consume changed +$17 through the relative directory at +$31. |
| `07:E464` | `5C DB 00` | encoded | `00:DB5C` | `07:E463` | Clear the receiver slot only. |
| `07:E46A` | `B7 E4` | `07` | `07:E4B7` | `07:E469` | Transform Y into secondary scroll space. |
| `07:E48D` | `11 A8 2A` | encoded | `2A:A811` | `07:E48C` | Retain supplied coordinate arguments on entry. |
| `07:E496` | `B7 E4` | `07` | `07:E4B7` | `07:E495` | Compute transformed Y. |
| `07:E4B1` | `11 A8 2A` | encoded | `2A:A811` | `07:E4B0` | Descending row command. |
| `07:E4E9` | `1C DB 00` | encoded | `00:DB1C` | `07:E4E8` | Eight $40-byte projectile records at $1318 to $1518 exclusive. |
| `07:E503` | `D4 E2 08` | encoded | `08:E2D4` | `07:E502` | Copy the moving child position. |
| `80:FBEA` | `40 FD` | `80` | `80:FD40` | `80:D225` | Owner ID $2E. |
| `80:FD41` | `A1 E0 07` | encoded | `07:E0A1` | `80:FD40` | Owner bridge. |
| `07:E0A6` | `AC E0` | `07` | `07:E0AC` | `07:E0A3` | Owner setup. |
| `07:E0A8` | `43 E1` | `07` | `07:E143` | `07:E0A3` | Owner active. |
| `07:E0AA` | `BE E1` | `07` | `07:E1BE` | `07:E0A3` | Owner retirement. |
| `07:E0CA` | `D0 E0` | `07` | `07:E0D0` | `07:E0C7` | Set up the receiver. |
| `07:E0CC` | `1B E1` | `07` | `07:E11B` | `07:E0C7` | Wait. |
| `07:E0CE` | `2D E1` | `07` | `07:E12D` | `07:E0C7` | Test activation. |
| `07:E118` | `7F E2` | `07` | `07:E27F` | `07:E117` | Create the receiver first. |
| `07:E166` | `6A E1` | `07` | `07:E16A` | `07:E15C` | Owner ascent. |
| `07:E168` | `AA E1` | `07` | `07:E1AA` | `07:E15C` | Subsequent owner activity. |
| `07:E1A0` | `65 E2` | `07` | `07:E265` | `07:E19F` | Allocate the moving child. |
| `07:E266` | `E5 DA 00` | encoded | `00:DAE5` | `07:E265` | Find a free type 3 record. |
| `07:E280` | `E5 DA 00` | encoded | `00:DAE5` | `07:E27F` | Independent allocation for parameter one. |
| `80:FA55` | `E3 FA` | `80` | `80:FAE3` | `80:D1BE` | Projectile class $0F. |
| `80:FAE4` | `9F DD 02` | encoded | `02:DD9F` | `80:FAE3` | Projectile entry. |
| `02:DDA4` | `AC DD` | `02` | `02:DDAC` | `02:DDA1` | Initialize. |
| `02:DDA6` | `07 DE` | `02` | `02:DE07` | `02:DDA1` | Step. |
| `02:DDA8` | `4C DE` | `02` | `02:DE4C` | `02:DDA1` | Submit. |
| `02:DDAA` | `4C DE` | `02` | `02:DE4C` | `02:DDA1` | Submit via alias. |
| `02:DE13` | `67 DB 00` | encoded | `00:DB67` | `02:DE12` | Clear the first two words and words +$0E and +$2C. |
| `02:DE58` | `97 DA 00` | encoded | `00:DA97` | `02:DE57` | Search 40 stage effects in increments of $20. |
| `02:DE2C` | `50 DE` | `02` | `02:DE50` | `02:DE2B` | Try an effect before weapon contact. |
| `02:DE2F` | `9A D7 08` | encoded | `08:D79A` | `02:DE2E` | Scan player weapon records after checking projectile gates. |
| `02:DE1B` | `19 D9 00` | encoded | `00:D919` | `02:DE1A` | Integrate with acceleration. |
| `02:DDC4` | `42 CB 08` | encoded | `08:CB42` | `02:DDC3` | First of three random calls during initialization. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D1C1

Select an occupied type 3 slot in normal mode.

```asm
; Source    M   X   Instruction       Interpretation
80:D1C1   8   8   REP #$20
80:D1C3  16   8   LDA #$0D18        ; Fifteen $40-byte records from $0D18 to $10D8 exclusive.
80:D1C6  16   8   TCD               ; The direct page names the record.
80:D1C7  16   8   SEP #$30
80:D1C9   8   8   LDA $00
80:D1CB   8   8   BEQ $80:D1D0
80:D1CD   8   8   JSR $D211         ; The dispatch jump and bridge RTS preserve this return address.
80:D1D0   8   8   LDA $1F27
80:D1D3   8   8   BNE $80:D1FE      ; A changed $1F27 can switch to restricted traversal.
80:D1D5   8   8   REP #$21
80:D1D7  16   8   TDC
80:D1D8  16   8   ADC #$0040        ; Advance by one record.
80:D1DB  16   8   CMP #$10D8
80:D1DE  16   8   BCC $80:D1C6
80:D1E0  16   8   SEP #$30
80:D1E2   8   8   RTS
```

### 80:D211

Snapshot coordinates and dispatch by the byte ID.

```asm
; Source    M   X   Instruction       Interpretation
80:D211   8   8   REP #$20          ; Save integer coordinates before a normal visit.
80:D213  16   8   LDA $05
80:D215  16   8   STA $22
80:D217  16   8   LDA $08
80:D219  16   8   STA $24
80:D21B  16   8   SEP #$20          ; The negative-activation restricted path at $80:D1F1 joins here, bypassing the snapshot.
80:D21D   8   8   LDA #$80
80:D21F   8   8   TRB $0E           ; Clear the submission bit.
80:D221   8   8   LDA $0A
80:D223   8   8   ASL A
80:D224   8   8   TAX
80:D225   8   8   JMP ($FB8E,X)     ; ID $31 doubles to $62. The word at $FB8E + $62 supplies the same-bank bridge. This high mirror and bank zero share the physical bytes.
```

### 80:FD4F

Bridge into the assigned controller.

```asm
; Source    M   X   Instruction       Interpretation
80:FD4F   8   8   JSL $07E2F7       ; Long call with byte registers and the current slot in D.
80:FD53   8   8   RTS               ; Return to the pool traversal.
```

### 07:E2F7

Split by parameter before the outer dispatch.

```asm
; Source    M   X   Instruction       Interpretation
07:E2F7   8   8   LDA $0B
07:E2F9   8   8   BEQ $07:E2FE      ; Zero selects the moving child. All nonzero parameters select a command receiver. The known creator writes one.
07:E2FB   8   8   JMP $E41F
```

### 07:E2FE

Select the moving child state.

```asm
; Source    M   X   Instruction       Interpretation
07:E2FE   8   8   LDX $01
07:E300   8   8   JMP ($E303,X)     ; Even byte offsets into three little-endian words.
```

### 07:E309

Override the common defaults for the moving child.

```asm
; Source    M   X   Instruction       Interpretation
07:E309   8   8   JSL $00DA22       ; Set +$01 to two, read defaults from $06:A3AD and clear velocity. Return M8 X8.
07:E30D   8   8   LDA #$02
07:E30F   8   8   STA $12
07:E311   8   8   STA $27           ; Enable the contact gate with value two.
07:E313   8   8   LDA #$06
07:E315   8   8   STA $02           ; Start at motion phase six.
07:E317   8   8   LDA #$14
07:E319   8   8   STA $33           ; The first wait lasts 20 visits.
07:E31B   8   8   REP #$20
07:E31D  16   8   STZ $34           ; Reset the auxiliary Y word.
07:E31F  16   8   LDA #$0398
07:E322  16   8   STA $05           ; Use fixed X = 920.
07:E324  16   8   LDA #$0670
07:E327  16   8   STA $08           ; Initial integer Y = 1648. The fractional byte is left alone.
07:E329  16   8   LDA #$CDE2
07:E32C  16   8   STA $20           ; Point +$20 at $06:CDE2.
07:E32E  16   8   SEP #$20
07:E330   8   8   LDA #$08
07:E332   8   8   STA $26           ; Set contact value eight.
07:E334   8   8   LDA #$08
07:E336   8   8   JML $08C690       ; Start selector eight. This visit performs no owner check or movement.
```

### 07:E33A

Validate the moving child owner.

```asm
; Source    M   X   Instruction       Interpretation
07:E33A   8   8   JSR $E4C2
07:E33D   8   8   BNE $07:E344      ; The invalid path sets Z explicitly.
07:E33F   8   8   LDA #$04
07:E341   8   8   STA $01           ; Schedule state four. Clearing waits for the next visit.
07:E343   8   8   RTL
```

### 07:E344

Run a phase and perform contact and submission.

```asm
; Source    M   X   Instruction       Interpretation
07:E344   8   8   LDX $02
07:E346   8   8   JSR ($E357,X)     ; Use the phase as an unscaled byte offset.
07:E349   8   8   INC $0E           ; Increment the submission byte before contacting the player.
07:E34B   8   8   JSL $08D752       ; The shared helper checks +$27 and +$0E and can use $09D8 or $0CC8. The paths for damage input eight return byte registers.
07:E34F   8   8   JSL $08C673       ; Advance the script even after a selector change.
07:E353   8   8   JML $00D859       ; A failed visibility check clears +$0E and leaves this child alive.
```

### 07:E361

Rise and clamp on reaching the upper endpoint.

```asm
; Source    M   X   Instruction       Interpretation
07:E361   8   8   JSL $00DA02       ; Subtract signed velocity from Y and restore status.
07:E365   8   8   REP #$20
07:E367  16   8   LDA #$0560
07:E36A  16   8   CMP $08
07:E36C  16   8   BCC $07:E378      ; Skip clamping only while integer Y exceeds $0560.
07:E36E  16   8   STA $08           ; Clamp at 1376 pixels, preserving the fractional byte.
07:E370  16   8   LDX #$02
07:E372  16   8   STX $02
07:E374  16   8   LDX #$B4
07:E376  16   8   STX $33           ; Set the upper hold timer to 180.
07:E378  16   8   SEP #$20
07:E37A   8   8   JSR $E4E1         ; Try a secondary spawn even on arrival.
07:E37D   8   8   JMP $E467         ; Update the transformed row on every phase-zero visit.
```

### 07:E380

Hold at the upper endpoint.

```asm
; Source    M   X   Instruction       Interpretation
07:E380   8   8   DEC $33
07:E382   8   8   BNE $07:E3A5      ; Wait for the 180th decrement.
07:E384   8   8   LDA #$04
07:E386   8   8   STA $02
07:E388   8   8   LDA #$00
07:E38A   8   8   JSL $08C690       ; Restart the moving script at selector zero.
07:E38E   8   8   REP #$20
07:E390  16   8   LDA #$FC00
07:E393  16   8   STA $1C           ; Install -1024 for four pixels down per subsequent visit.
07:E395  16   8   STZ $34
07:E397  16   8   SEP #$20
07:E399   8   8   REP #$10
07:E39B   8  16   LDX $1F53         ; Read the independently allocated sibling address as a word.
07:E39E   8  16   LDA #$80
07:E3A0   8  16   STA $0033,X       ; Post a selector-zero request with bit seven set. No destination validation occurs here.
07:E3A3   8  16   SEP #$10
07:E3A5   8   8   JMP $E4E1         ; Try spawning on all hold visits, including expiry.
```

### 07:E3A8

Fall past the lower boundary.

```asm
; Source    M   X   Instruction       Interpretation
07:E3A8   8   8   JSL $00DA02       ; Integrate before testing.
07:E3AC   8   8   REP #$20
07:E3AE  16   8   LDA #$0668
07:E3B1  16   8   CMP $08
07:E3B3  16   8   BCS $07:E3CC      ; Equality at $0668 still takes the in-flight row path. Only a strict overshoot ends the fall.
07:E3B5  16   8   STA $08           ; Restore integer Y to 1640.
07:E3B7  16   8   SEP #$20
07:E3B9   8   8   LDA #$10
07:E3BB   8   8   TRB $11           ; Clear attribute bit four.
07:E3BD   8   8   LDA #$06
07:E3BF   8   8   STA $02
07:E3C1   8   8   LDA #$B4
07:E3C3   8   8   STA $33           ; Set the lower wait to 180.
07:E3C5   8   8   LDA #$07
07:E3C7   8   8   JSL $2AA800       ; Issue stage command seven with cleared coordinate arguments. Status is restored.
07:E3CB   8   8   RTS
```

### 07:E3CC

Process a descending row.

```asm
; Source    M   X   Instruction       Interpretation
07:E3CC  16   8   SEP #$20          ; The taken branch at $E3B3 still has a word accumulator.
07:E3CE   8   8   JMP $E493
```

### 07:E3D1

Wait at the lower endpoint.

```asm
; Source    M   X   Instruction       Interpretation
07:E3D1   8   8   DEC $33
07:E3D3   8   8   BNE $07:E3E8      ; Expire after 20 visits at startup or 180 after a fall.
07:E3D5   8   8   LDA #$08
07:E3D7   8   8   STA $02
07:E3D9   8   8   LDA #$09
07:E3DB   8   8   STA $33           ; Load nine for phase eight.
07:E3DD   8   8   REP #$20
07:E3DF  16   8   LDA #$0100
07:E3E2  16   8   STA $1C           ; Set +256 for one pixel up per preparatory integration.
07:E3E4  16   8   STZ $34
07:E3E6  16   8   SEP #$20
07:E3E8   8   8   RTS
```

### 07:E3E9

Count preparatory visits and launch the next ascent.

```asm
; Source    M   X   Instruction       Interpretation
07:E3E9   8   8   DEC $33
07:E3EB   8   8   BNE $07:E416      ; Only the first eight visits integrate. The ninth changes state without moving.
07:E3ED   8   8   STZ $02           ; Select phase zero.
07:E3EF   8   8   LDA #$08
07:E3F1   8   8   JSL $08C690       ; Reinitialize selector eight.
07:E3F5   8   8   LDA #$08
07:E3F7   8   8   STA $1D           ; Write only the high byte. The low byte is zero from phase six, giving +2048.
07:E3F9   8   8   LDA #$10
07:E3FB   8   8   TSB $11           ; Set attribute bit four.
07:E3FD   8   8   LDA #$03
07:E3FF   8   8   JSL $2AA800       ; Issue stage command three.
07:E403   8   8   LDA #$72
07:E405   8   8   JSL $00851E       ; Request cue $72. The service preserves status and both indices.
07:E409   8   8   REP #$10
07:E40B   8  16   LDX $1F53
07:E40E   8  16   LDA #$81
07:E410   8  16   STA $0033,X       ; Write a pending selector-one request through the unchecked global sibling address.
07:E413   8  16   SEP #$10
07:E415   8   8   RTS
```

### 07:E416

Move during preparation.

```asm
; Source    M   X   Instruction       Interpretation
07:E416   8   8   JSL $00DA02       ; First preparation takes Y from 1648 to 1640. Subsequent preparations take Y from 1640 to 1632.
07:E41A   8   8   RTS
```

### 07:E41B

Release the mover.

```asm
; Source    M   X   Instruction       Interpretation
07:E41B   8   8   JML $00DB5C       ; The slot-only release leaves +$0C alone.
```

### 07:E41F

Select the nonzero command receiver state.

```asm
; Source    M   X   Instruction       Interpretation
07:E41F   8   8   LDX $01
07:E421   8   8   JMP ($E424,X)     ; Use +$01 as a byte offset into an independent three-word table.
```

### 07:E42A

Initialize a receiver and immediately validate its owner.

```asm
; Source    M   X   Instruction       Interpretation
07:E42A   8   8   LDA #$02
07:E42C   8   8   STA $01           ; Bypass the common actor initializer.
07:E42E   8   8   LDA #$80
07:E430   8   8   STA $33           ; Install a pending selector-zero request on the first visit.
07:E432   8   8   LDA #$B3
07:E434   8   8   STA $16           ; Use selector group $B3.
07:E436   8   8   LDA #$FF
07:E438   8   8   STA $10           ; Set lookup index $FF.
07:E43A   8   8   STZ $18
07:E43C   8   8   REP #$20
07:E43E  16   8   LDA #$85B9
07:E441  16   8   STA $31           ; Set +$31 to directory base $85B9.
07:E443  16   8   SEP #$20
07:E445   8   8   JSR $E4C2         ; Both initialization and active state validate the parent.
07:E448   8   8   BNE $07:E44F
07:E44A   8   8   LDA #$04
07:E44C   8   8   STA $01           ; On failure schedule release and skip the request.
07:E44E   8   8   RTL
```

### 07:E44F

Consume a pending command and process the current script.

```asm
; Source    M   X   Instruction       Interpretation
07:E44F   8   8   LDA $33
07:E451   8   8   BPL $07:E45B      ; Bit seven clear skips reinitialization.
07:E453   8   8   AND #$7F
07:E455   8   8   STA $33           ; Store the selector without its pending bit.
07:E457   8   8   JSL $08C690       ; Restart at the low seven bits.
07:E45B   8   8   JSL $08C673       ; Advance even after restart.
07:E45F   8   8   JML $08C9B8       ; A separate service gates work on the sign of +$17. This child never performs the moving contact check.
```

### 07:E463

Release the receiver.

```asm
; Source    M   X   Instruction       Interpretation
07:E463   8   8   JML $00DB5C       ; Neither child clears $1F53 here.
```

### 07:E467

Issue a row-dependent command during ascent.

```asm
; Source    M   X   Instruction       Interpretation
07:E467   8   8   REP #$20
07:E469  16   8   JSR $E4B7         ; Call with M16 X8.
07:E46C  16   8   STA $34
07:E46E  16   8   AND #$000F
07:E471  16   8   CMP #$0008
07:E474  16   8   BNE $07:E490      ; Only transformed Y ending in hex eight issues a command.
07:E476  16   8   LDA #$0780
07:E479  16   8   STA $002C         ; Set absolute scratch X to $0780.
07:E47C  16   8   LDA $34
07:E47E  16   8   STA $002E         ; Set absolute scratch Y to the transformed word.
07:E481  16   8   AND #$00FF
07:E484  16   8   LSR A
07:E485  16   8   LSR A
07:E486  16   8   LSR A
07:E487  16   8   LSR A
07:E488  16   8   TAX               ; X is (Y >> 4) & 15, with byte stride.
07:E489  16   8   LDA $CDE6,X       ; Word read at $06:CDE6 + X. Only the low byte is consumed. The 16 effective values are four followed by five repetitions of six, five, four.
07:E48C  16   8   JSL $2AA811       ; The command routine restores status before returning.
07:E490  16   8   SEP #$20
07:E492   8   8   RTS
```

### 07:E493

Issue a fixed command during descent.

```asm
; Source    M   X   Instruction       Interpretation
07:E493   8   8   REP #$20
07:E495  16   8   JSR $E4B7
07:E498  16   8   STA $34
07:E49A  16   8   AND #$000F
07:E49D  16   8   CMP #$0008
07:E4A0  16   8   BNE $07:E4B4      ; Apply the same low-nibble test.
07:E4A2  16   8   LDA $34
07:E4A4  16   8   STA $002E
07:E4A7  16   8   LDA #$0780
07:E4AA  16   8   STA $002C
07:E4AD  16   8   LDA #$0008        ; Use fixed command eight.
07:E4B0  16   8   JSL $2AA811       ; Pass scratch X = $0780 and transformed Y.
07:E4B4  16   8   SEP #$20
07:E4B6   8   8   RTS
```

### 07:E4B7

Compute Y relative to both scroll origins.

```asm
; Source    M   X   Instruction       Interpretation
07:E4B7  16   8   LDA $08
07:E4B9  16   8   SEC
07:E4BA  16   8   SBC $1E60         ; Subtract camera Y.
07:E4BD  16   8   CLC
07:E4BE  16   8   ADC $1EA0         ; Add background Y. Return a wrapping word in A.
07:E4C1  16   8   RTS
```

### 07:E4C2

Validate the owner record.

```asm
; Source    M   X   Instruction       Interpretation
07:E4C2   8   8   REP #$10
07:E4C4   8  16   LDX $0C           ; Assume a valid 16-bit slot address.
07:E4C6   8  16   LDA $0000,X
07:E4C9   8  16   BEQ $07:E4DE      ; Reject an inactive record.
07:E4CB   8  16   LDA $000A,X
07:E4CE   8  16   CMP #$2E
07:E4D0   8  16   BNE $07:E4DE      ; Require actor ID $2E.
07:E4D2   8  16   LDA $0001,X
07:E4D5   8  16   CMP #$04
07:E4D7   8  16   BEQ $07:E4DE      ; Reject outer state four even while active.
07:E4D9   8  16   SEP #$10
07:E4DB   8   8   LDA #$01          ; Return byte one and Z clear with X8.
07:E4DD   8   8   RTS
```

### 07:E4DE

Signal an invalid owner.

```asm
; Source    M   X   Instruction       Interpretation
07:E4DE   8  16   SEP #$12          ; SEP #$12 sets Z and narrows X. A can still contain a nonzero value. Both callers branch on Z.
07:E4E0   8   8   RTS
```

### 07:E4E1

Attempt a secondary spawn on even logic ticks.

```asm
; Source    M   X   Instruction       Interpretation
07:E4E1   8   8   LDA $09CC
07:E4E4   8   8   AND #$01
07:E4E6   8   8   BNE $07:E508      ; Odd $09CC skips allocation and keeps byte registers.
07:E4E8   8   8   JSL $00DB1C       ; The allocator returns M8 X16 and reports success through Z.
```

### 07:E4EC

Populate a projectile slot on success.

```asm
; Source    M   X   Instruction       Interpretation
07:E4EC   8  16   BNE $07:E506      ; A full pool skips all writes. Motion and timers continue.
07:E4EE   8  16   INC $0000,X
07:E4F1   8  16   LDA #$0F
07:E4F3   8  16   STA $000A,X       ; Class $0F in a separate pool.
07:E4F6   8  16   LDA $11
07:E4F8   8  16   STA $0011,X       ; Copy attributes.
07:E4FB   8  16   LDA $18
07:E4FD   8  16   STA $0018,X       ; Copy the resource index.
07:E500   8  16   REP #$20
07:E502  16  16   JSL $08E2D4       ; With M16 X16 the helper copies only integer X and Y. No owner pointer is installed.
07:E506  16  16   SEP #$30          ; Both attempted allocation paths restore byte widths.
07:E508   8   8   RTS
```

### 80:FD40

Confirm the creating actor in the same pool.

```asm
; Source    M   X   Instruction       Interpretation
80:FD40   8   8   JSL $07E0A1       ; Stage 04 event $2E allocates both variants of $31.
80:FD44   8   8   RTS
```

### 07:E0A1

Select owner state.

```asm
; Source    M   X   Instruction       Interpretation
07:E0A1   8   8   LDX $01
07:E0A3   8   8   JMP ($E0A6,X)     ; The receiver precedes the mover. State four invalidates both.
```

### 07:E0AC

Owner entry threshold.

```asm
; Source    M   X   Instruction       Interpretation
07:E0AC   8   8   REP #$20
07:E0AE  16   8   LDA $09DD
07:E0B1  16   8   CMP #$0290
07:E0B4  16   8   SEP #$20
07:E0B6   8   8   BCS $07:E0C5      ; Player X of at least $0290 allows setup. Below it the owner begins cleanup without requesting a receiver.
07:E0B8   8   8   LDA #$04
07:E0BA   8   8   STA $01
07:E0BC   8   8   STZ $02
07:E0BE   8   8   LDA #$40
07:E0C0   8   8   TSB $35
07:E0C2   8   8   JMP $E1BE
```

### 07:E0C5

Select the initial owner phase.

```asm
; Source    M   X   Instruction       Interpretation
07:E0C5   8   8   LDX $02
07:E0C7   8   8   JMP ($E0CA,X)     ; After the separate 33-visit wait in phase two, phase four tests X against $0320.
```

### 07:E113

Allocate the receiver after the owner setup writes.

```asm
; Source    M   X   Instruction       Interpretation
07:E113   8   8   STZ $34
07:E115   8   8   STZ $35
07:E117   8   8   JSR $E27F         ; Owner phase two and timer $21 were installed at $E0DF and $E10C before this call. Allocation failure has no retry in this sequence.
07:E11A   8   8   RTL
```

### 07:E12D

Enter the active owner state.

```asm
; Source    M   X   Instruction       Interpretation
07:E12D   8   8   REP #$20
07:E12F  16   8   LDA $09DD
07:E132  16   8   CMP #$0320
07:E135  16   8   SEP #$20
07:E137   8   8   BCC $07:E13F      ; At player X of at least $0320 move to outer state two, phase zero.
07:E139   8   8   LDA #$02
07:E13B   8   8   STA $01
07:E13D   8   8   STZ $02
07:E13F   8   8   JML $00E26D
```

### 07:E143

Owner end threshold.

```asm
; Source    M   X   Instruction       Interpretation
07:E143   8   8   REP #$20
07:E145  16   8   LDA $09DD
07:E148  16   8   CMP #$0490
07:E14B  16   8   SEP #$20
07:E14D   8   8   BCC $07:E15A      ; Player X below $0490 continues. Otherwise state four invalidates both children.
07:E14F   8   8   LDA #$04
07:E151   8   8   STA $01
07:E153   8   8   STZ $02
07:E155   8   8   LDA #$40
07:E157   8   8   TRB $35
07:E159   8   8   RTL
```

### 07:E15A

Run the owner phase.

```asm
; Source    M   X   Instruction       Interpretation
07:E15A   8   8   LDX $02
07:E15C   8   8   JSR ($E166,X)     ; Only phase zero attempts the spawn.
07:E15F   8   8   JSR $E22A
07:E162   8   8   JML $00E26D
```

### 07:E181

Create the mover when owner ascent reaches $0660.

```asm
; Source    M   X   Instruction       Interpretation
07:E181   8   8   JSL $00D957       ; The $E16A clock check and its fallthrough reach this status-preserving movement call.
07:E185   8   8   REP #$20
07:E187  16   8   LDA #$0140
07:E18A  16   8   CMP $1C
07:E18C  16   8   BCS $07:E190
07:E18E  16   8   STA $1C
07:E190  16   8   LDA #$0660
07:E193  16   8   CMP $08
07:E195  16   8   BCC $07:E1A2      ; While integer Y exceeds $0660 the owner bypasses allocation.
07:E197  16   8   STA $08
07:E199  16   8   SEP #$20
07:E19B   8   8   LDA #$02
07:E19D   8   8   STA $02           ; Advance the phase even if allocation fails.
07:E19F   8   8   JMP $E265         ; Tail jump returns through the creator RTS.
```

### 07:E265

Ask the actor pool for the mover.

```asm
; Source    M   X   Instruction       Interpretation
07:E265   8   8   JSL $00DAE5       ; Both exits return M8 X16. Z set identifies a free first word.
```

### 07:E269

Publish the moving child.

```asm
; Source    M   X   Instruction       Interpretation
07:E269   8  16   BNE $07:E27C      ; A full pool leaves the receiver alone.
07:E26B   8  16   INC $0000,X
07:E26E   8  16   LDA #$31
07:E270   8  16   STA $000A,X
07:E273   8  16   STZ $000B,X       ; Choose parameter zero.
07:E276   8  16   REP #$20
07:E278  16  16   TDC
07:E279  16  16   STA $000C,X       ; Write D as the 16-bit owner address.
07:E27C  16  16   SEP #$30          ; Normalize both exits to byte widths.
07:E27E   8   8   RTS
```

### 07:E27F

Ask the actor pool for the receiver.

```asm
; Source    M   X   Instruction       Interpretation
07:E27F   8   8   JSL $00DAE5       ; The same allocator is used at a different point of the owner lifetime.
```

### 07:E283

Publish the receiver and its global address.

```asm
; Source    M   X   Instruction       Interpretation
07:E283   8  16   BNE $07:E29B      ; Failure leaves $1F53 unchanged.
07:E285   8  16   INC $0000,X
07:E288   8  16   LDA #$31
07:E28A   8  16   STA $000A,X
07:E28D   8  16   LDA #$01
07:E28F   8  16   STA $000B,X       ; Parameter one selects the receiver.
07:E292   8  16   STX $1F53         ; Save the 16-bit address for the future mover.
07:E295   8  16   REP #$20
07:E297  16  16   TDC
07:E298  16  16   STA $000C,X       ; Write the owner address separately.
07:E29B  16  16   SEP #$30          ; Normalize byte widths.
07:E29D   8   8   RTS
```

### 80:D1BA

Identify the independent projectile directory.

```asm
; Source    M   X   Instruction       Interpretation
80:D1BA   8   8   LDA $0A
80:D1BC   8   8   ASL A
80:D1BD   8   8   TAX
80:D1BE   8   8   JMP ($FA37,X)     ; The normal traversal at $D15A uses 64-byte records beginning at $1318. ID $0F doubles to $1E.
```

### 80:FAE3

Secondary projectile bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FAE3   8   8   JSL $02DD9F       ; This pool has a distinct ID space.
80:FAE7   8   8   RTS
```

### 02:DD9F

Dispatch the projectile state.

```asm
; Source    M   X   Instruction       Interpretation
02:DD9F   8   8   LDX $01
02:DDA1   8   8   JMP ($DDA4,X)     ; Ordinary initialization selects offset two. Offsets four and six share a tail.
```

### 02:DDAC

Initialize the projectile and its velocities.

```asm
; Source    M   X   Instruction       Interpretation
02:DDAC   8   8   LDA #$02
02:DDAE   8   8   STA $01
02:DDB0   8   8   STA $12
02:DDB2   8   8   STA $27
02:DDB4   8   8   LDA #$01
02:DDB6   8   8   STA $28
02:DDB8   8   8   LDA #$01
02:DDBA   8   8   STA $26           ; Contact input one.
02:DDBC   8   8   REP #$20
02:DDBE  16   8   LDA #$DF2A
02:DDC1  16   8   STA $20           ; $06:DF2A defines centered four-pixel radii.
02:DDC3  16   8   JSL $08CB42       ; The random helper preserves M16 X8.
02:DDC7  16   8   AND #$000E
02:DDCA  16   8   TAX
02:DDCB  16   8   LDA $EE38,X       ; Choose a signed word with the masked even offset. Negative velocities bypass the cap.
02:DDCE  16   8   CMP #$0100
02:DDD1  16   8   BMI $02:DDD6
02:DDD3  16   8   LDA #$0100
02:DDD6  16   8   STA $1A           ; Store horizontal speed capped above at +256.
02:DDD8  16   8   JSL $08CB42
02:DDDC  16   8   AND #$000E
02:DDDF  16   8   TAX
02:DDE0  16   8   LDA $EE48,X       ; All eight entries exceed +256. The second random draw still advances the seed.
02:DDE3  16   8   CMP #$0100
02:DDE6  16   8   BMI $02:DDEB
02:DDE8  16   8   LDA #$0100
02:DDEB  16   8   STA $1C           ; Thus VY always starts at +256 on this revision.
02:DDED  16   8   LDA #$0040
02:DDF0  16   8   STA $1E           ; Vertical acceleration byte $40, horizontal zero.
02:DDF2  16   8   SEP #$20
02:DDF4   8   8   LDA #$37
02:DDF6   8   8   STA $16
02:DDF8   8   8   JSL $08CB42
02:DDFC   8   8   AND #$01
02:DDFE   8   8   INC A
02:DDFF   8   8   JSL $08C690       ; The third random draw selects one or two.
02:DE03   8   8   JML $00D859       ; Submit the initial state.
```

### 02:DE07

Remove a projectile starting at Y $0680 or greater.

```asm
; Source    M   X   Instruction       Interpretation
02:DE07   8   8   REP #$20
02:DE09  16   8   LDA $08
02:DE0B  16   8   CMP #$0680
02:DE0E  16   8   SEP #$20
02:DE10   8   8   BCC $02:DE16      ; Smaller Y continues to movement. Equality removes before moving.
02:DE12   8   8   JML $00DB67
```

### 02:DE16

Step the projectile and inspect weapon contact.

```asm
; Source    M   X   Instruction       Interpretation
02:DE16   8   8   JSL $08C673
02:DE1A   8   8   JSL $00D919       ; Subtract accelerations, integrate and restore status.
02:DE1E   8   8   REP #$20
02:DE20  16   8   LDA #$FE00
02:DE23  16   8   CMP $1C
02:DE25  16   8   BMI $02:DE29      ; Limit downward velocity to -512 after integration.
02:DE27  16   8   STA $1C
02:DE29  16   8   SEP #$20
02:DE2B   8   8   JSR $DE50
02:DE2E   8   8   JSL $08D79A       ; The hit path publishes the weapon ID at $08:DAC9. Both hit and miss paths return byte registers.
02:DE32   8   8   BEQ $02:DE41      ; A zero result bypasses removal.
02:DE34   8   8   LDA $1F2F
02:DE37   8   8   CMP #$07
02:DE39   8   8   BEQ $02:DE41      ; Weapon ID seven also bypasses removal.
02:DE3B   8   8   JSL $08E0F0       ; Request an impact effect. Its allocation result does not cancel removal.
02:DE3F   8   8   BRA $02:DE12      ; Return to the same release tail.
```

### 02:DE41

Submit on odd logic ticks.

```asm
; Source    M   X   Instruction       Interpretation
02:DE41   8   8   LDA $09CC
02:DE44   8   8   LSR A
02:DE45   8   8   BCC $02:DE4B      ; Skip submission on an even count. Movement is independent of this branch.
02:DE47   8   8   JML $00D859
```

### 02:DE4B

Return without submission.

```asm
; Source    M   X   Instruction       Interpretation
02:DE4B   8   8   RTL               ; Keep the projectile.
```

### 02:DE4C

Submission alias for states four and six.

```asm
; Source    M   X   Instruction       Interpretation
02:DE4C   8   8   JML $00D859       ; Neither alias performs motion here.
```

### 02:DE50

Attempt a secondary effect every 32 logic counts.

```asm
; Source    M   X   Instruction       Interpretation
02:DE50   8   8   LDA $09CC
02:DE53   8   8   AND #$1F
02:DE55   8   8   BNE $02:DE80      ; Skip unless the low five bits of $09CC are zero.
02:DE57   8   8   JSL $00DA97       ; Search the $1818 pool, returning M8 X16.
```

### 02:DE5B

Initialize the effect on success.

```asm
; Source    M   X   Instruction       Interpretation
02:DE5B   8  16   BNE $02:DE7E      ; Failure skips the random call.
02:DE5D   8  16   INC $0000,X
02:DE60   8  16   LDA #$2B
02:DE62   8  16   STA $000A,X       ; Class $2B uses $80:F6A9 and $80:F7AE to reach $01:F068.
02:DE65   8  16   LDA $11
02:DE67   8  16   STA $0011,X
02:DE6A   8  16   JSL $08CB42       ; Sample one extra byte on success only.
02:DE6E   8  16   AND #$03
02:DE70   8  16   CLC
02:DE71   8  16   ADC #$60
02:DE73   8  16   ORA #$80
02:DE75   8  16   STA $000B,X       ; Set the initial subtype in $E0 through $E3.
02:DE78   8  16   REP #$20
02:DE7A  16  16   JSL $08E2D4       ; Copy integer coordinates without a backlink.
02:DE7E  16  16   SEP #$30          ; Normalize both exits to M8 X8.
02:DE80   8   8   RTS
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `MegaEDXCore/Research/mmx2-usa-runtime.json`
- `XSharp.Enemies.X2/X2ActorDispatcher.cs`
- `XSharp.Enemies.X2/Module.cs`
- `XSharp.Enemies.X2/Roster.cs`
- `XSharp.Objects.X2/Module.cs`
- `XSharp.Bosses.X2/Module.cs`
- `XSharp/Engine/BaseEngine.cs`
- `XSharp/Engine/IO/LevelEntityLoader.cs`
- `docs/levels/native-spatial-triggers.md`
- `docs/parity/native-code/x2/x2-proximity.md`
- `docs/parity/native-code/x2/x2-actor-gas-pipe.md`
- `docs/parity/native-code/x2/x2-flame-stag.md`
- `docs/parity/native-code/x2/x2-service-00da22.md`
- `docs/parity/native-code/x2/x2-service-00851e.md`
- `docs/parity/native-code/x2/x2-service-04b2eb.md`
- `XSharp.LevelSandbox/Assets/Levels/X2/04.xlevel`

## Open questions

- First phase lengths are 20 + 9 + 33 + 180 + 67. Subsequent cycles are 180 + 9 + 32 + 180 + 67. The ninth preparation visit posts selector one without moving. Subsequent preparations start eight pixels higher. Descent moves through equality at $0668 and clamps only on the following step. Test phase, timer, Y, velocity and both +$33 values at each boundary.
- The stage 04 package retains the owner as original_object and native event 21. X2ActorDispatcher models matching 15-actor and eight-projectile capacities. The reviewed X2 roster, explicit module registrations and BaseEngine fallbacks did not establish a managed owner or pair. Roster EventId 31 decimal is $1F. The nearby Gas Pipe $30 and stage boss $38 use other handlers.
- The type 3 allocations are independent. A failed receiver allocation leaves $1F53 unchanged. A later mover can still be created. Check this case and reordered slots under pool pressure. Same or later traversal command delivery depends on slot order. A reused $2E address could pass the owner test. None of these outcomes has been observed here.
- Names describe controller roles. HunterBaseStudio docs/X2_RUNTIME_RESEARCH.md identifies the shared USA symbols. No Studio execution is inferred. Actual admission, contact results, secondary effect lifetime, restricted updates and row command frequency with a moving camera remain unmeasured.
