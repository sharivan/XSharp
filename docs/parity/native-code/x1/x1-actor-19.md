# X1 — Bomb Been carrier decisions, salvo and bomb fuse

X1 USA 1.0, SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. The $19 dispatch resolves to $82:9F4B. Both level packages use original_object ID 25, routed by BaseEngine to BombBeen. ROM and package tuples match. Each tuple below gives decimal row, X and Y followed by the bus address. Stage $00 has (57,4192,286,$85:84A0), (60,4288,304,$85:84B7), (64,4528,272,$85:84D6), (67,4589,304,$85:84ED), (71,4784,288,$85:850D), (72,4816,314,$85:8515). Stage $08 has (2,570,1091,$85:9A27), (5,809,1101,$85:9A3F), (8,1010,1059,$85:9A57), (10,1205,1068,$85:9A67). All ten are type 3 with parameter zero. The carrier rolls its decision before checking the flight corridor. Crossing an edge can override an attack on the same update. Allocation failure closes the bay immediately. Children are independent 64-byte records with their own floor and wall fuses. Program-bank word tables and the absolute data reads from DBR $86 serve different purposes. The latter assume the normal startup bank selected at $80:801B..801E. The carrier starts at file $011F4B and child $0B at $010C4C. All ten marker claims were reproduced separately by single right-edge camera steps. The stage $00 row 57 marker at file $0284A0 was followed for 294 more visits through the original foreground. The supplied player (4064,399), viewport (3936,256), seed $1234 and initially empty projectile records isolate one salvo. Age zero ends at the first body dispatch. The carrier first pauses on 90 and requests bombs on 115, 139 and 187. Their initialization visits are 116, 140 and 188. A floor contact on 138 leads to a blast on 218, the middle bomb leaves the live area on 185 and the third reaches a wall on 214 and starts its blast on 294. The child pass precedes the carrier pass. A slot released earlier in the same update is eligible.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Carrier direct page | +$01 | 1 | Byte offset in the six-word phase table. The normal progression uses 0, 2, 4, 6 and 8. Escape uses 10. | `82:9F4B`, `82:9FFE`, `82:A017`, `82:A07F`, `82:A0A1`, `82:A0D5` |
| Carrier direct page | +$02 | 1 | Shot ordinal from zero through two. Doubled for the post-launch table. Only the first two successes increment it. | `82:A019`, `82:A048`, `82:A064`, `82:A079` |
| Carrier direct page | +$05 | 2 | Integer carrier X in pixels. Used in unsigned initial facing and corridor comparisons and the later signed aim difference. | `82:9FA9`, `82:A023`, `82:A054`, `82:A0BC`, `82:A0C3` |
| Carrier direct page | +$08 | 2 | Integer carrier Y in pixels. The release adds ten before writing the child position. | `82:A059`, `82:A05C` |
| Carrier direct page | +$0A | 1 | Type 3 ID $19, used at byte offset $32 of the enemy directory. | `80:D556`, `80:D558` |
| Carrier direct page | +$11 | 1 | Bit 6 selects the initial horizontal direction. Bits 1 through 3 are restored from +$33 and cleared on a hit. | `82:9FBA`, `82:9FC7`, `82:9F52`, `82:9F66` |
| Carrier direct page | +$1A | 2 | Signed horizontal speed in 1/256 pixel per update. Paused during phases 4, 6 and 8. Cleared on escape. | `82:9FB4`, `82:9FC1`, `82:9FDD`, `82:A0CF` |
| Carrier direct page | +$1C | 2 | Signed upward velocity set to +256 subpixels per update during escape. | `82:A0CD`, `82:A0AC` |
| Carrier direct page | +$20 | 2 | Bank-relative carrier descriptor word $CAFA. Center offsets are zero and half-extents are 7 by 11. | `82:9FA7` |
| Carrier direct page | +$27 | 1 | Health starts at two. The fatal hit check uses bits 0 to 6. | `82:9F90`, `82:9F68`, `82:9F6A` |
| Carrier direct page | +$33 | 1 | Cached attribute bits $0E. ORed back into +$11 after each phase. | `82:9F9A`, `82:9F50` |
| Carrier direct page | +$34 | 1 | Bay group 0 through 2. Increments on opening and decrements on closure. | `82:9FCB`, `82:A00F`, `82:A02E`, `82:A091` |
| Carrier direct page | +$35 | 1 | Opening interval or release delay in updates. Seed eight for opening, one before the first release, then 24 and 48. | `82:A002`, `82:A00B`, `82:A01B`, `82:A039`, `82:A077` |
| Carrier direct page | +$37 | 1 | Decision history. Zero forces the first attack. Bit 7 records attack, low bits count one or two consecutive choices. | `82:9FA0`, `82:9FED`, `82:9FF5` |
| Carrier direct page | +$38 | 1 | Flight decision counter of 90 or closing interval of eight. Independent of +$35. | `82:9F9E`, `82:9FE5`, `82:A083`, `82:A08A`, `82:A0A5` |
| Carrier direct page | +$39 | 1 | Aim retained across the salvo. Bit 7 is the sign of player X minus carrier X at the end of opening. | `82:A02A`, `82:A046` |
| Carrier direct page | +$3A | 1 | Corridor table byte offset zero for the Intro and two for any nonzero stage. | `82:9FD1`, `82:9FDA`, `82:A0B5` |
| DBR $86 | $CAFE | 4 | Two inclusive upper X words, $12E0 and $05A0. | `82:A0B9` |
| DBR $86 | $CB02 | 4 | Two exclusive lower X words, $0F80 and zero. | `82:A0C0` |
| DBR $86 | $C11F | 6 | Three little-endian positive X speed magnitudes, selected by byte offsets 0, 2 and 4. The sign is applied afterward. | `82:8C7D` |
| DBR $86 | $C125 | 4 | Fuse duration bytes 40,20,10,10. Initial duration is immediate. The two reload paths read offsets 1 through 3 only. | `82:8CB7`, `82:8D0B`, `82:8D4A` |
| Bomb child at $1428 + 64*n | +$00 | 1 | Occupancy set to one on publication. Allocation requires the first word to be zero. | `82:835D`, `82:A043`, `82:83A5` |
| Bomb child at $1428 + 64*n | +$01 | 1 | Even phase. Zero initializes, 2 flies, 4 sits on a floor, 6 attaches to a side and 8 runs the blast. | `82:8C4C`, `82:8CC1`, `82:8CD5`, `82:8D73` |
| Bomb child at $1428 + 64*n | +$04 | 3 | X fraction and integer word. Only integer bytes +$05 and +$06 are replaced on allocation. | `82:A056` |
| Bomb child at $1428 + 64*n | +$07 | 3 | Y fraction and integer word. Only +$08 and +$09 receive carrier Y plus 10. | `82:A05F` |
| Bomb child at $1428 + 64*n | +$0A | 1 | Child ID $0B. Temporarily becomes $19 during the shared initializer. | `82:A04F`, `80:D4F9`, `82:8C5D`, `82:8C65` |
| Bomb child at $1428 + 64*n | +$0B | 1 | Packed parameter. Bit 7 negates X speed. Bits 0 and 1 encode the three valid ordinals. | `82:A04A`, `82:8C77`, `82:8C80` |
| Bomb child at $1428 + 64*n | +$11 | 1 | Bit 6 selects the wall probe side. Blast setup replaces bits 1 through 3. | `82:8CD1`, `82:8D18`, `82:8D94` |
| Bomb child at $1428 + 64*n | +$1A | 2 | Signed launch velocity. Latched into the record on initialization and retained through planting and release. | `82:8C88`, `82:8C9B` |
| Bomb child at $1428 + 64*n | +$1E | 1 | Unsigned gravity $40 subpixels per update squared, subtracted from native upward velocity. | `82:8C75`, `82:8C9B` |
| Bomb child at $1428 + 64*n | +$20 | 2 | Contact descriptor offset in bank $86. $C111 uses center (0,2), half-extents (5,6) and terrain half-extents (4,4). The blast replaces it with $C11B. | `82:8C8D`, `82:8D8A` |
| Bomb child at $1428 + 64*n | +$2B | 1 | Terrain bit 2 indicates floor, bit 0 the right side and bit 1 the other side. Floor takes precedence. | `82:8CAD`, `82:8CB9`, `82:8CCB` |
| Bomb child at $1428 + 64*n | +$37 | 1 | Completed supported intervals, starting at zero and entering the blast on the fourth completion. | `82:8CB3`, `82:8CF3`, `82:8D32` |
| Bomb child at $1428 + 64*n | +$38 | 1 | Remaining supported updates for the active fuse interval. Loss of support bypasses the decrement. | `82:8CB7`, `82:8CEF`, `82:8D0E`, `82:8D2E`, `82:8D4D` |
| Flight descriptor at $86:C111 | +$05 | 5 | Terrain center (0,2), half-width and half-height 4, and corner inset 3. At age 117, DBR $86 and Y=$C111, M8/X16, $84:92BB, $92D5, $92CA, $92E5 and $92E9 read $C116..C11A respectively. Left samples use X−4 and Y+2, Y+1 or Y+3. The five indexed reads were traced independently of the rectangle comparison. No reader is inferred for $C115. | `82:8C8D`, `82:8CA9` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:D258` | `A3 D4` | `80` | `80:D4A3` | `80:D257` | Earlier ordinary child scan. |
| `80:D272` | `00 D5` | `80` | `80:D500` | `80:D271` | Later ordinary enemy scan. |
| `80:F925` | `44 FA` | `80` | `80:FA44` | `80:D55A` | Carrier ID $19 in the word table based at $80:F8F3. |
| `80:FA45` | `4B 9F 82` | encoded | `82:9F4B` | `80:FA44` | Long call to the carrier entry. |
| `82:9F7A` | `86 9F` | `82` | `82:9F86` | `82:9F4D` | Carrier offset 0 initializes. |
| `82:9F7C` | `DD 9F` | `82` | `82:9FDD` | `82:9F4D` | Offset 2 flies and chooses attacks. |
| `82:9F7E` | `07 A0` | `82` | `82:A007` | `82:9F4D` | Offset 4 opens and latches aim. |
| `82:9F80` | `39 A0` | `82` | `82:A039` | `82:9F4D` | Offset 6 attempts the salvo. |
| `82:9F82` | `8A A0` | `82` | `82:A08A` | `82:9F4D` | Offset 8 closes. |
| `82:9F84` | `AC A0` | `82` | `82:A0AC` | `82:9F4D` | Offset 10 escapes vertically. |
| `82:9FA5` | `FA CA` | `86` | `86:CAFA` | `82:9FA4` | Immediate data offset installed at carrier +$20. |
| `82:9FF2` | `2B AC 84` | encoded | `84:AC2B` | `82:9FF1` | History-limited choice with mask 3. |
| `82:A03E` | `58 83 82` | encoded | `82:8358` | `82:A03D` | Return a free child address in X16 with Z set. |
| `82:A06B` | `71 A0` | `82` | `82:A071` | `82:A068` | Ordinal zero loads delay 24. |
| `82:A06D` | `75 A0` | `82` | `82:A075` | `82:A068` | Ordinal one loads delay 48. |
| `82:A06F` | `7D A0` | `82` | `82:A07D` | `82:A068` | Ordinal two joins the same close as exhaustion. |
| `80:F7A9` | `2B F8` | `80` | `80:F82B` | `80:D4FD` | ID $0B in the child table based at $80:F793. |
| `80:F82C` | `4C 8C 82` | encoded | `82:8C4C` | `80:F82B` | Long call to the bomb child entry. |
| `82:8C51` | `5B 8C` | `82` | `82:8C5B` | `82:8C4E` | Child offset zero initializes. |
| `82:8C53` | `9B 8C` | `82` | `82:8C9B` | `82:8C4E` | Offset 2 integrates both coordinates. |
| `82:8C55` | `E1 8C` | `82` | `82:8CE1` | `82:8C4E` | Offset 4 checks floor support. |
| `82:8C57` | `18 8D` | `82` | `82:8D18` | `82:8C4E` | Offset 6 checks wall support. |
| `82:8C59` | `57 8D` | `82` | `82:8D57` | `82:8C4E` | Offset 8 advances blast contact. |
| `82:8C8B` | `11 C1` | `86` | `86:C111` | `82:8C8A` | Immediate flight descriptor word. |
| `82:8CFC` | `6B 8D` | `82` | `82:8D6B` | `82:8CFB` | Start blast from the floor. |
| `82:8D3B` | `6B 8D` | `82` | `82:8D6B` | `82:8D3A` | Start blast from the wall. |
| `82:8D88` | `1B C1` | `86` | `86:C11B` | `82:8D87` | Immediate blast descriptor word. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `86:CAFE` | `034AFE` | `82:A0B9` | 2 | 2 | 2 | 4 | Maximum carrier X, inclusive. The stage $00 and $08 selectors read 4832 and 1440. |
| `86:CB02` | `034B02` | `82:A0C0` | 2 | 2 | 2 | 4 | Minimum carrier X, exclusive. Only reached after the maximum check. The two selectors read 3968 and zero. |
| `86:C11F` | `03411F` | `82:8C7D` | 3 | 2 | 2 | 6 | Horizontal speed magnitude by shot ordinal. Both bytes were read at each of ages 116, 140 and 188. |
| `86:C126` | `034126` | `82:8D0B` | 3 | 1 | 1 | 3 | Operand `86:C125`, first byte index 1. Floor reloads on 178, 198 and 208. The wall path uses the same offsets at $82:8D4A on 254, 274 and 284. Entry zero is excluded because the initial 40 is immediate. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D24D

Choose the child pass before the later enemy pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D24D   8   8   LDX $1F14
80:D250   8   8   BEQ $80:D257      ; Zero selects ordinary child processing at $80:D257.
80:D252   8   8   JSR $D4C0         ; A nonzero gate selects an alternate pass.
80:D255   8   8   BRA $80:D25A      ; Skip the ordinary child call on that route.
```

### 80:D257

Run the ordinary child scan.

```asm
; Source    M   X   Instruction       Interpretation
80:D257   8   8   JSR $D4A3         ; This call precedes the enemy scan. A record born in that later pass misses this ordinary scan.
```

### 80:D267

Select the carrier pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D267   8   8   LDX $1F15
80:D26A   8   8   BEQ $80:D271      ; A zero enemy gate reaches the ordinary scan.
80:D26C   8   8   JSR $D51D         ; Otherwise invoke the alternate enemy pass.
80:D26F   8   8   BRA $80:D274      ; Skip the ordinary call.
```

### 80:D271

Run ordinary enemies after children.

```asm
; Source    M   X   Instruction       Interpretation
80:D271   8   8   JSR $D500         ; The carrier can allocate children during this later pass.
```

### 80:D500

Visit fifteen enemy slots in address order.

```asm
; Source    M   X   Instruction       Interpretation
80:D500   8   8   REP #$20
80:D502  16   8   LDA #$0E68        ; Start at $0E68.
80:D505  16   8   TCD               ; D becomes the enemy record.
80:D506  16   8   SEP #$30          ; Select M8/X8 before every slot check.
80:D508   8   8   LDA $00
80:D50A   8   8   BEQ $80:D50F      ; Skip empty records.
80:D50C   8   8   JSR $D546         ; Dispatch the active record.
80:D50F   8   8   REP #$21
80:D511  16   8   TDC
80:D512  16   8   ADC #$0040        ; Add 64 bytes. A linked release can leave X16. The loop sets both widths before the next index use.
80:D515  16   8   CMP #$1228
80:D518  16   8   BCC $80:D505      ; Stop at the exclusive end $1228.
80:D51A  16   8   SEP #$30
80:D51C   8   8   RTS
```

### 80:D556

Dispatch the carrier after the wrapper has cleared bit 7 of +$0E.

```asm
; Source    M   X   Instruction       Interpretation
80:D556   8   8   LDA $0A           ; Read ID $19 in A8.
80:D558   8   8   ASL A             ; Double it to byte offset $32.
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; Look up the bridge word in program bank $80.
```

### 80:FA44

Bridge enemy ID $19 into bank $82.

```asm
; Source    M   X   Instruction       Interpretation
80:FA44   8   8   JSL $829F4B       ; Call the controller with M8/X8 and the enemy slot as direct page.
80:FA48   8   8   RTS               ; Return to the enemy scan. RTS does not depend on the exit index width.
```

### 82:9F4B

Dispatch the current carrier phase.

```asm
; Source    M   X   Instruction       Interpretation
82:9F4B   8   8   LDX $01           ; The phase is already an even byte offset.
82:9F4D   8   8   JSR ($9F7A,X)     ; Call through six program-bank words for phases 0, 2, 4, 6, 8 and 10.
```

### 82:9F50

Run proximity and contact checks after the phase. A failed child request can return X16. No index operand precedes the contact helpers.

```asm
; Source    M   X   Instruction       Interpretation
82:9F50   8   8   LDA $33
82:9F52   8   8   TSB $11           ; OR the saved attribute bits back into +$11.
82:9F54   8   8   JSL $82806E       ; Check the wider retention window before either collision call.
82:9F58   8   8   BCS $82:9F76      ; Offscreen actors jump to release without an explosion.
82:9F5A   8   8   JSL $849B03       ; Check player contact first.
82:9F5E   8   8   JSL $849B43       ; Then check player weapons against an eligible previously submitted actor.
82:9F62   8   8   BEQ $82:9F6E      ; A zero hit result goes directly to the display check.
82:9F64   8   8   LDA #$0E
82:9F66   8   8   TRB $11           ; A hit clears attribute bits 1 through 3 on this update.
82:9F68   8   8   LDA $27
82:9F6A   8   8   AND #$7F          ; Ignore the high health flag.
82:9F6C   8   8   BEQ $82:9F72      ; Zero remaining health enters the death effect.
82:9F6E   8   8   JML $8280B4       ; Make the new display decision last.
```

### 82:9F72

Death and proximity share an exit.

```asm
; Source    M   X   Instruction       Interpretation
82:9F72   8   8   JSL $84A4AB       ; Request the explosion only on the fatal hit route. No drop selector is invoked by this tail.
82:9F76   8   8   JML $828387       ; Rearm a linked placement and release this carrier. There is no child cancellation loop.
```

### 82:9F86

Initialize health, history and velocity. No movement occurs during setup.

```asm
; Source    M   X   Instruction       Interpretation
82:9F86   8   8   JSL $82827D       ; Common enemy setup selects phase 2 and clears both velocity words.
82:9F8A   8   8   LDA #$02
82:9F8C   8   8   STA $12           ; Set display selector 2.
82:9F8E   8   8   LDA #$02
82:9F90   8   8   STA $27           ; Set health 2.
82:9F92   8   8   LDA #$02
82:9F94   8   8   STA $26           ; Set contact damage 2.
82:9F96   8   8   LDA $11
82:9F98   8   8   AND #$0E
82:9F9A   8   8   STA $33           ; Save attribute mask $0E for post-phase restoration.
82:9F9C   8   8   LDA #$5A
82:9F9E   8   8   STA $38           ; Initialize a 90-update flight interval.
82:9FA0   8   8   STZ $37           ; History zero forces the first decision to attack.
82:9FA2   8   8   REP #$20
82:9FA4  16   8   LDA #$CAFA
82:9FA7  16   8   STA $20           ; Install $86:CAFA. A real right-edge claim and the standing player descriptor at $86:A552 put +13 inside and +14 outside the horizontal overlap at Y delta +26.
82:9FA9  16   8   LDA $05
82:9FAB  16   8   SEC
82:9FAC  16   8   SBC $0BAD         ; Subtract player integer X from carrier integer X.
82:9FAF  16   8   BCS $82:9FBE      ; No borrow includes equality. It selects leftward velocity.
82:9FB1  16   8   LDA #$0140
82:9FB4  16   8   STA $1A           ; To the left of the player, move right by 320 subpixels per flight update.
82:9FB6  16   8   SEP #$20
82:9FB8   8   8   LDA #$40
82:9FBA   8   8   TSB $11           ; Set facing bit 6.
82:9FBC   8   8   BRA $82:9FC9      ; Join bay setup.
```

### 82:9FBE

Initialize the leftward branch with A16.

```asm
; Source    M   X   Instruction       Interpretation
82:9FBE  16   8   LDA #$FEC0
82:9FC1  16   8   STA $1A           ; Store -320 subpixels per update.
82:9FC3  16   8   SEP #$20
82:9FC5   8   8   LDA #$40
82:9FC7   8   8   TRB $11           ; Clear facing bit 6.
```

### 82:9FC9

Select the initial bay group and cache the corridor offset.

```asm
; Source    M   X   Instruction       Interpretation
82:9FC9   8   8   LDA #$00
82:9FCB   8   8   STA $34           ; Set the bay group to zero.
82:9FCD   8   8   JSL $848F07       ; Start group zero.
82:9FD1   8   8   STZ $3A           ; Use word offset zero by default.
82:9FD3   8   8   LDA $1F7A
82:9FD6   8   8   BEQ $82:9FDC      ; Stage zero keeps the first corridor.
82:9FD8   8   8   LDA #$02
82:9FDA   8   8   STA $3A           ; Every nonzero stage selects byte offset 2. The second placed stage is $08.
82:9FDC   8   8   RTS
```

### 82:9FDD

Flight integrates horizontally before making the timed decision.

```asm
; Source    M   X   Instruction       Interpretation
82:9FDD   8   8   JSL $82823E       ; Apply stored horizontal velocity, including the fraction.
82:9FE1   8   8   JSL $848EEA       ; Advance the current sequence.
82:9FE5   8   8   DEC $38           ; Age the flight timer.
82:9FE7   8   8   BNE $82:9FF9      ; While time remains go straight to the corridor check.
82:9FE9   8   8   LDA #$5A
82:9FEB   8   8   STA $38           ; Reload 90 before deciding.
82:9FED   8   8   LDA $37
82:9FEF   8   8   LDY #$03          ; Pass mask 3 in Y8.
82:9FF1   8   8   JSL $84AC2B       ; Pass decision history in A to the run-length limiter.
82:9FF5   8   8   STA $37           ; Store the new history even if a boundary later overrides the phase.
82:9FF7   8   8   BMI $82:9FFC      ; Bit 7 set requests an attack.
82:9FF9   8   8   JMP $A0B5         ; A wait decision still checks the flight limits.
```

### 82:9FFC

Request an attack before testing the corridor.

```asm
; Source    M   X   Instruction       Interpretation
82:9FFC   8   8   LDA #$04
82:9FFE   8   8   STA $01           ; Select opening phase 4.
82:A000   8   8   LDA #$08
82:A002   8   8   STA $35           ; Start its separate eight-update timer.
82:A004   8   8   JMP $A0B5         ; A simultaneous edge violation can immediately replace phase 4.
```

### 84:AC2B

Limit consecutive identical choices. This caller uses M8/X8 with mask 3.

```asm
; Source    M   X   Instruction       Interpretation
84:AC2B   8   8   PHD
84:AC2C   8   8   PEA $0000
84:AC2F   8   8   PLD               ; Temporarily select scratch direct page zero.
84:AC30   8   8   STA $00           ; Save incoming history.
84:AC32   8   8   STY $02           ; Save the mask.
84:AC34   8   8   LDA $00
84:AC36   8   8   BEQ $84:AC53      ; Initial history zero bypasses the RNG and starts attack history $81.
84:AC38   8   8   JSL $849086       ; Later decisions always draw once.
84:AC3C   8   8   AND $02
84:AC3E   8   8   BEQ $84:AC4F      ; Masked zero requests an attack. Values 1 through 3 request continued flight.
84:AC40   8   8   LDA $00
84:AC42   8   8   BPL $84:AC46      ; A previous wait retains its count.
84:AC44   8   8   LDA #$00          ; A switch to waiting starts at count zero before incrementing.
84:AC46   8   8   INC A
84:AC47   8   8   STA $00           ; Store the incremented wait count.
84:AC49   8   8   CMP #$03
84:AC4B   8   8   BCC $84:AC5E      ; Counts 1 and 2 are accepted.
84:AC4D   8   8   BRA $84:AC53      ; A third wait is forced to attack count one.
```

### 84:AC4F

Count attacks and return the bounded decision byte.

```asm
; Source    M   X   Instruction       Interpretation
84:AC4F   8   8   LDA $00
84:AC51   8   8   BMI $84:AC55      ; A prior attack continues its count.
84:AC53   8   8   LDA #$80          ; Start a new attack run with the sign bit set.
84:AC55   8   8   INC A
84:AC56   8   8   STA $00           ; Keep the signed history in scratch.
84:AC58   8   8   AND #$7F          ; Compare the low seven bits alone.
84:AC5A   8   8   CMP #$03
84:AC5C   8   8   BCS $84:AC44      ; A third attack is forced to wait count one.
84:AC5E   8   8   PLD               ; Restore the original direct page.
84:AC5F   8   8   LDA $0000         ; Reload the byte through absolute scratch so N describes the result.
84:AC62   8   8   RTL
```

### 82:A0B5

Compare moved integer X with the selected pair of inclusive and exclusive bounds.

```asm
; Source    M   X   Instruction       Interpretation
82:A0B5   8   8   LDX $3A           ; Use byte offset 0 or 2 for two parallel tables.
82:A0B7   8   8   REP #$20
82:A0B9  16   8   LDA $CAFE,X       ; Read the inclusive upper bound at $86:CAFE or $86:CB00.
82:A0BC  16   8   CMP $05
82:A0BE  16   8   BCC $82:A0CA      ; An integer X above the limit exits.
82:A0C0  16   8   LDA $CB02,X       ; Read the exclusive lower bound at $86:CB02 or $86:CB04.
82:A0C3  16   8   CMP $05
82:A0C5  16   8   BCS $82:A0CA      ; Equality with the lower endpoint also exits. Allowed X is 3969 through 4832 in stage 00 and 1 through 1440 in stage 08.
82:A0C7  16   8   SEP #$20
82:A0C9   8   8   RTS
```

### 82:A0CA

Replace flight or a pending opening with vertical escape.

```asm
; Source    M   X   Instruction       Interpretation
82:A0CA  16   8   LDA #$0100
82:A0CD  16   8   STA $1C           ; Set positive upward velocity to one pixel per update.
82:A0CF  16   8   STZ $1A           ; Clear horizontal velocity.
82:A0D1  16   8   SEP #$20
82:A0D3   8   8   LDA #$0A
82:A0D5   8   8   STA $01           ; Select phase $0A, retaining both stored timers.
82:A0D7   8   8   LDA #$00
82:A0D9   8   8   JSL $848F07       ; Initialize group zero. Upward motion waits for the next dispatch.
82:A0DD   8   8   RTS
```

### 82:A0AC

Continue the escape until the common retirement test succeeds.

```asm
; Source    M   X   Instruction       Interpretation
82:A0AC   8   8   JSL $82825D       ; Apply only the Y velocity.
82:A0B0   8   8   JSL $848EEA       ; Advance the sequence. No further attack decision is made here.
82:A0B4   8   8   RTS
```

### 82:A007

Open in three eight-update intervals while retaining X velocity.

```asm
; Source    M   X   Instruction       Interpretation
82:A007   8   8   JSL $848EEA       ; Advance before changing the bay group.
82:A00B   8   8   DEC $35           ; Decrement the separate opening timer.
82:A00D   8   8   BNE $82:A038      ; A positive remainder ends this phase update.
82:A00F   8   8   LDA $34
82:A011   8   8   CMP #$02
82:A013   8   8   BCC $82:A02D      ; Groups zero and one advance by one.
82:A015   8   8   LDA #$06
82:A017   8   8   STA $01           ; At the end of group two select launch phase 6.
82:A019   8   8   STZ $02           ; Start with shot index zero.
82:A01B   8   8   INC $35           ; Increment the expired timer to one so the first request occurs next update.
82:A01D   8   8   REP #$20
82:A01F  16   8   LDA $0BAD
82:A022  16   8   SEC
82:A023  16   8   SBC $05           ; Form player X minus carrier X using integer words.
82:A025  16   8   SEP #$20
82:A027   8   8   XBA               ; Bring the difference high byte into A8.
82:A028   8   8   AND #$80
82:A02A   8   8   STA $39           ; Latch only the sign bit. Equal X selects positive shot speed even though equal X at spawn selected leftward flight.
82:A02C   8   8   RTS
```

### 82:A02D

Advance one opening group.

```asm
; Source    M   X   Instruction       Interpretation
82:A02D   8   8   INC A
82:A02E   8   8   STA $34           ; Store the new bay group.
82:A030   8   8   JSL $848F07       ; Select that group after this tick already advanced the previous sequence.
82:A034   8   8   LDA #$08
82:A036   8   8   STA $35           ; Restart the eight-update interval.
82:A038   8   8   RTS
```

### 82:A039

Wait for a launch opportunity.

```asm
; Source    M   X   Instruction       Interpretation
82:A039   8   8   DEC $35
82:A03B   8   8   BNE $82:A085      ; A nonzero timer skips allocation but advances the sequence.
82:A03D   8   8   JSL $828358       ; The child allocator returns A8 and X16 on both outcomes. Z set means X holds a free address.
```

### 82:8358

Search the dedicated eight-child pool.

```asm
; Source    M   X   Instruction       Interpretation
82:8358   8   8   REP #$30          ; Select word widths.
82:835A  16  16   LDX #$1428        ; First child at $1428.
82:835D  16  16   LDA $0000,X
82:8360  16  16   BEQ $82:833B      ; The occupancy and phase word must be zero together. The success stub sets M and Z and keeps X16.
82:8362  16  16   TXA
82:8363  16  16   CLC
82:8364  16  16   ADC #$0040        ; Advance by $40 bytes.
82:8367  16  16   TAX
82:8368  16  16   CPX #$1628
82:836B  16  16   BCC $82:835D      ; The last possible child is $15E8. Stop before $1628.
82:836D  16  16   SEP #$20
82:836F   8  16   LDA #$01          ; Return a nonzero byte on exhaustion, retaining X16.
82:8371   8  16   RTL
```

### 82:A041

Create one independent child or close the bay on failure.

```asm
; Source    M   X   Instruction       Interpretation
82:A041   8  16   BNE $82:A07D      ; A full pool aborts the remainder of this salvo without advancing the ordinal.
82:A043   8  16   INC $0000,X       ; Set the low occupancy byte to one. The phase stays zero.
82:A046   8  16   LDA $39
82:A048   8  16   ORA $02           ; Combine the previously latched sign with ordinal 0, 1 or 2.
82:A04A   8  16   STA $000B,X       ; Store the packed variant in child +$0B.
82:A04D   8  16   LDA #$0B
82:A04F   8  16   STA $000A,X       ; Set child ID $0B in its own directory.
82:A052   8  16   REP #$20
82:A054  16  16   LDA $05
82:A056  16  16   STA $0005,X       ; Copy only the integer parent X.
82:A059  16  16   LDA $08
82:A05B  16  16   CLC
82:A05C  16  16   ADC #$000A
82:A05F  16  16   STA $0008,X       ; Copy integer Y plus 10. Neither fraction nor either velocity is initialized. At age 187 the pending third shot in $1468 inherits fractions $80,$C0 and raw VX,VY $FE80,$F4C0.
82:A062  16  16   SEP #$30          ; Return both widths to eight bits after successful creation.
82:A064   8   8   LDA $02
82:A066   8   8   ASL A
82:A067   8   8   TAX
82:A068   8   8   JMP ($A06B,X)     ; Dispatch by twice the ordinal. No parent or child pointer has been exchanged.
```

### 82:A071

Delay after the first success.

```asm
; Source    M   X   Instruction       Interpretation
82:A071   8   8   LDA #$18          ; Load 24 for the second release.
82:A073   8   8   BRA $82:A077      ; Use the shared timer and ordinal update.
```

### 82:A075

Delay after the second success.

```asm
; Source    M   X   Instruction       Interpretation
82:A075   8   8   LDA #$30          ; Load 48 for the third release.
82:A077   8   8   STA $35           ; Store the delay. Uninterrupted release offsets are 0, 24 and 72 from the first launch.
82:A079   8   8   INC $02           ; Advance only after a successful nonfinal release.
82:A07B   8   8   BRA $82:A085      ; Join sequence advancement.
```

### 82:A07D

Close after the third release or any failed allocation. X8 on ordinary success, X16 on failure.

```asm
; Source    M   X   Instruction       Interpretation
82:A07D   8   8   LDA #$08
82:A07F   8   8   STA $01           ; Select phase 8.
82:A081   8   8   LDA #$08
82:A083   8   8   STA $38           ; Initialize the closing timer to eight.
82:A085   8   8   JSL $848EEA       ; Advance the sequence on launch and nonlaunch updates. This helper saves and restores P.
82:A089   8   8   RTS
```

### 82:A08A

Close in two eight-update intervals, then resume flight.

```asm
; Source    M   X   Instruction       Interpretation
82:A08A   8   8   DEC $38
82:A08C   8   8   BNE $82:A0A7      ; While the counter remains positive only advance the sequence.
82:A08E   8   8   LDA $34
82:A090   8   8   DEC A
82:A091   8   8   STA $34           ; Step the bay group down from two to one or one to zero.
82:A093   8   8   JSL $848F07       ; Select the new group before advancing it this tick.
82:A097   8   8   LDA #$08
82:A099   8   8   STA $38           ; Reload eight provisionally.
82:A09B   8   8   LDA $34
82:A09D   8   8   BNE $82:A0A7      ; Group one remains in the closing phase.
82:A09F   8   8   LDA #$02
82:A0A1   8   8   STA $01           ; Group zero restores phase 2.
82:A0A3   8   8   LDA #$5A
82:A0A5   8   8   STA $38           ; Replace the provisional timer with 90.
82:A0A7   8   8   JSL $848EEA       ; Tick the current group even when this update selected it.
82:A0AB   8   8   RTS
```

### 80:D4A3

Ordinary child scan uses the same base and upper limit as the allocator.

```asm
; Source    M   X   Instruction       Interpretation
80:D4A3   8   8   REP #$20
80:D4A5  16   8   LDA #$1428        ; Begin at $1428.
80:D4A8  16   8   TCD               ; Select this child as direct page.
80:D4A9  16   8   SEP #$30          ; Force byte registers before checking occupancy.
80:D4AB   8   8   LDA $00
80:D4AD   8   8   BEQ $80:D4B2      ; Vacant slots are skipped.
80:D4AF   8   8   JSR $D4E9         ; The child wrapper records the previous coordinates before dispatch.
80:D4B2   8   8   REP #$21
80:D4B4  16   8   TDC
80:D4B5  16   8   ADC #$0040        ; Advance 64 bytes.
80:D4B8  16   8   CMP #$1628
80:D4BB  16   8   BCC $80:D4A8      ; Repeat below $1628.
80:D4BD  16   8   SEP #$30
80:D4BF   8   8   RTS
```

### 80:D4F9

Select the child bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:D4F9   8   8   LDA $0A           ; ID $0B is read with M8/X8 after $80:D4F3.
80:D4FB   8   8   ASL A
80:D4FC   8   8   TAX
80:D4FD   8   8   JMP ($F793,X)     ; Index the program-bank directory at $80:F793 by byte offset $16.
```

### 80:F82B

Bridge child $0B into bank $82.

```asm
; Source    M   X   Instruction       Interpretation
80:F82B   8   8   JSL $828C4C       ; Call the bomb controller with the child as direct page.
80:F82F   8   8   RTS
```

### 82:8C4C

Dispatch the child independently of the carrier.

```asm
; Source    M   X   Instruction       Interpretation
82:8C4C   8   8   LDX $01           ; Read the child phase as an even byte offset.
82:8C4E   8   8   JMP ($8C51,X)     ; Five word targets cover initialization, flight, floor, wall and blast.
```

### 82:8C5B

Initialize on the first child dispatch without moving.

```asm
; Source    M   X   Instruction       Interpretation
82:8C5B   8   8   LDA #$19
82:8C5D   8   8   STA $0A           ; Temporarily present the carrier ID $19 to shared setup.
82:8C5F   8   8   JSL $82827D       ; Setup selects phase 2 and clears both speed words and acceleration bytes.
82:8C63   8   8   LDA #$0B
82:8C65   8   8   STA $0A           ; Restore the actual child ID $0B.
82:8C67   8   8   STA $28           ; Store $0B as the local mode.
82:8C69   8   8   LDA #$00
82:8C6B   8   8   STA $12           ; Clear the display selector.
82:8C6D   8   8   LDA #$01
82:8C6F   8   8   STA $26           ; Set contact damage to one.
82:8C71   8   8   STA $27           ; Initialize health to one.
82:8C73   8   8   LDA #$40
82:8C75   8   8   STA $1E           ; Subtract $40 subpixels of upward speed on each flight update.
82:8C77   8   8   LDA $0B
82:8C79   8   8   ASL A             ; The byte shift discards the packed direction bit and doubles the ordinal.
82:8C7A   8   8   TAX
82:8C7B   8   8   REP #$20
82:8C7D  16   8   LDA $C11F,X       ; Read one of three magnitudes at $86:C11F, indexed by byte offsets 0, 2 and 4. Values are 128, 384 and 768.
82:8C80  16   8   LDX $0B           ; Reload the original variant into X8 while A remains wide.
82:8C82  16   8   BPL $82:8C88      ; A clear high bit retains positive X speed.
82:8C84  16   8   EOR #$FFFF        ; Otherwise complement and increment to negate the word.
82:8C87  16   8   INC A
82:8C88  16   8   STA $1A           ; Write signed horizontal speed.
82:8C8A  16   8   LDA #$C111
82:8C8D  16   8   STA $20           ; Install $86:C111. The flight rectangle uses +0..3. Terrain uses +5..9 and leaves +4 unresolved here.
82:8C8F  16   8   SEP #$20
82:8C91   8   8   LDA #$03
82:8C93   8   8   JSL $848F07       ; Start group 3.
82:8C97   8   8   JML $8280B4       ; Run the display check without moving.
```

### 82:8C9B

Only flight applies gravity and tests proximity.

```asm
; Source    M   X   Instruction       Interpretation
82:8C9B   8   8   JSL $8281E8       ; Subtract the gravity byte before integrating both velocities.
82:8C9F   8   8   JSL $82806E       ; Check the moved position against the retention window.
82:8CA3   8   8   BCC $82:8CA9      ; Carry clear permits terrain resolution.
82:8CA5   8   8   JML $8283A3       ; Release before terrain on carry set. The bottom limit excludes Y equal to camera top plus 288. At artificial top 290 the second child releases $1468 on 187 before the third request.
```

### 82:8CA9

Plant on floor or side contact.

```asm
; Source    M   X   Instruction       Interpretation
82:8CA9   8   8   JSL $8491BE       ; Resolve terrain using the previous position and $86:C111. On age 117 the left edge uses +5 minus +7. The three vertical offsets are +2, +1 and +3. See x1-terrain-motion at $84:92BB..92FD.
82:8CAD   8   8   LDA $2B
82:8CAF   8   8   BIT #$07
82:8CB1   8   8   BEQ $82:8CDD      ; No bits among $07 means flight continues. A ceiling bit alone cannot start the fuse.
82:8CB3   8   8   STZ $37           ; Reset the fuse stage.
82:8CB5   8   8   LDA #$28
82:8CB7   8   8   STA $38           ; Start with 40 supported updates.
82:8CB9   8   8   LDA $2B
82:8CBB   8   8   BIT #$04
82:8CBD   8   8   BEQ $82:8CCB      ; Only if bit 2 is clear consider side contact. Floor wins on simultaneous contact.
82:8CBF   8   8   LDA #$04
82:8CC1   8   8   STA $01           ; Select phase 4 without erasing either velocity.
82:8CC3   8   8   LDA #$04
82:8CC5   8   8   JSL $848F07       ; Start floor group 4.
82:8CC9   8   8   BRA $82:8CDD      ; Submit immediately without consuming a fuse update.
```

### 82:8CCB

Select wall support when the floor was absent.

```asm
; Source    M   X   Instruction       Interpretation
82:8CCB   8   8   BIT #$01
82:8CCD   8   8   BEQ $82:8CD3      ; A clear bit 0 skips the facing change.
82:8CCF   8   8   LDA #$40
82:8CD1   8   8   TSB $11           ; Right contact sets bit 6. The other side does not explicitly clear a preexisting bit here.
82:8CD3   8   8   LDA #$06
82:8CD5   8   8   STA $01           ; Select phase 6.
82:8CD7   8   8   LDA #$08
82:8CD9   8   8   JSL $848F07       ; Start wall group 8.
82:8CDD   8   8   JML $8280B4       ; Update the display gate.
```

### 82:8CE1

Check floor support before each fuse decrement.

```asm
; Source    M   X   Instruction       Interpretation
82:8CE1   8   8   STZ $29           ; Probe directly below the integer center.
82:8CE3   8   8   LDA #$0C
82:8CE5   8   8   STA $2A           ; Set Y offset to 12 pixels.
82:8CE7   8   8   JSL $8490A0       ; Read the material byte.
82:8CEB   8   8   CMP #$34
82:8CED   8   8   BCC $82:8CFB      ; Below $34 triggers an immediate blast. No low-six-bit mask is applied here.
82:8CEF   8   8   DEC $38           ; Otherwise decrement remaining time.
82:8CF1   8   8   BNE $82:8D10      ; A live timer skips the stage change.
82:8CF3   8   8   INC $37           ; Advance the completed stage count.
82:8CF5   8   8   LDA $37
82:8CF7   8   8   CMP #$04
82:8CF9   8   8   BCC $82:8D02      ; Counts one through three select another interval.
82:8CFB   8   8   JSR $8D6B         ; Loss of support or completion of stage four starts the blast.
82:8CFE   8   8   JML $8280B4       ; Submit the new state without executing its active blast logic yet.
```

### 82:8D02

Select the next floor interval.

```asm
; Source    M   X   Instruction       Interpretation
82:8D02   8   8   CLC
82:8D03   8   8   ADC #$04          ; Add four to the new stage for the floor group.
82:8D05   8   8   JSL $848F07       ; Select this group before advancing.
82:8D09   8   8   LDX $37
82:8D0B   8   8   LDA $C125,X       ; Index the byte table $86:C125 by 1, 2 or 3, giving 20, 10 and 10. Initial 40 was immediate.
82:8D0E   8   8   STA $38           ; Reload the timer.
82:8D10   8   8   JSL $848EEA       ; Advance the group even on this selection update.
82:8D14   8   8   JML $8280B4       ; Apply the display gate.
```

### 82:8D18

Wall support uses a horizontal sample with the same timer logic.

```asm
; Source    M   X   Instruction       Interpretation
82:8D18   8   8   LDA $11
82:8D1A   8   8   ASL A
82:8D1B   8   8   ASL A             ; The second shift places attribute bit 6 into carry.
82:8D1C   8   8   LDA #$08
82:8D1E   8   8   BCS $82:8D22      ; Carry set keeps +8. Otherwise replace with -8.
82:8D20   8   8   LDA #$F8
82:8D22   8   8   STA $29           ; Save the horizontal probe offset.
82:8D24   8   8   STZ $2A           ; Sample at center Y.
82:8D26   8   8   JSL $8490A0       ; Read the raw material.
82:8D2A   8   8   CMP #$34
82:8D2C   8   8   BCC $82:8D3A      ; A value below $34 starts a blast before timer work.
82:8D2E   8   8   DEC $38           ; Decrement only with support.
82:8D30   8   8   BNE $82:8D4F      ; Keep the current stage until zero.
82:8D32   8   8   INC $37           ; Advance the completed stage count.
82:8D34   8   8   LDA $37
82:8D36   8   8   CMP #$04
82:8D38   8   8   BCC $82:8D41      ; Continue through stages one to three.
82:8D3A   8   8   JSR $8D6B         ; Invoke the same blast setup as floor contact.
82:8D3D   8   8   JML $8280B4       ; Return via the display check.
```

### 82:8D41

Select the next wall interval.

```asm
; Source    M   X   Instruction       Interpretation
82:8D41   8   8   CLC
82:8D42   8   8   ADC #$08          ; Use group 8 plus the stage.
82:8D44   8   8   JSL $848F07       ; Select the new group.
82:8D48   8   8   LDX $37
82:8D4A   8   8   LDA $C125,X       ; Read the same three reload values used for the floor.
82:8D4D   8   8   STA $38           ; The four intervals total 80 supported updates.
82:8D4F   8   8   JSL $848EEA       ; Advance the selected group.
82:8D53   8   8   JML $8280B4       ; Submission is independent of whether the fuse remains active.
```

### 82:8D57

Run the blast until its completion flag.

```asm
; Source    M   X   Instruction       Interpretation
82:8D57   8   8   JSL $849B03       ; Check player contact before advancing.
82:8D5B   8   8   JSL $848EEA       ; Update the current sequence.
82:8D5F   8   8   LDA $0F
82:8D61   8   8   BPL $82:8D67      ; A clear high bit of +$0F keeps the blast alive.
82:8D63   8   8   JML $8283A3       ; Otherwise release this child slot.
```

### 82:8D67

Display a surviving blast.

```asm
; Source    M   X   Instruction       Interpretation
82:8D67   8   8   JML $8280B4       ; Only the display gate runs here, without the flight proximity test.
```

### 82:8D6B

Switch the planted child to a blast in the same slot.

```asm
; Source    M   X   Instruction       Interpretation
82:8D6B   8   8   LDA #$23
82:8D6D   8   8   JSL $8088A2       ; Issue the existing event command.
82:8D71   8   8   LDA #$08
82:8D73   8   8   STA $01           ; Set phase 8.
82:8D75   8   8   LDA $7F8222
82:8D79   8   8   STA $18           ; Replace the local display byte.
82:8D7B   8   8   LDA #$25
82:8D7D   8   8   STA $16           ; Switch the sequence family.
82:8D7F   8   8   LDA #$00
82:8D81   8   8   JSL $848F07       ; Initialize group zero.
82:8D85   8   8   REP #$20
82:8D87  16   8   LDA #$C11B
82:8D8A  16   8   STA $20           ; Install $86:C11B. Zero offsets and half-extents 10 by 10 supersede the small flight box.
82:8D8C  16   8   SEP #$20
82:8D8E   8   8   LDA $11
82:8D90   8   8   AND #$F1
82:8D92   8   8   ORA #$04
82:8D94   8   8   STA $11           ; Replace attribute bits 1 through 3 with $04.
82:8D96   8   8   RTS
```

### 82:833B

Shared child allocation success exit.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Set M and Z together. X16 still holds the selected address.
82:833D   8  16   RTL
```

### 82:83A3

Child release preserves motion residue for later allocations.

```asm
; Source    M   X   Instruction       Interpretation
82:83A3   8   8   REP #$20
82:83A5  16   8   STZ $00           ; Clear occupancy and phase.
82:83A7  16   8   STZ $02           ; Clear the local state word.
82:83A9  16   8   STZ $0E           ; Clear display state.
82:83AB  16   8   STZ $2C           ; Clear secondary contacts. Fraction and velocity bytes lie outside all four stores.
82:83AD  16   8   SEP #$20
82:83AF   8   8   RTL
```

### 84:90F9

Material sampler tail reached from the planted child via $84:90A0 and $84:90A4.

```asm
; Source    M   X   Instruction       Interpretation
84:90F9  16  16   LDA $7E2000,X
84:90FD  16  16   TAY               ; Use the map lookup value as a word-sized collision table index.
84:90FE  16  16   LDA $0B92
84:9101  16  16   STA $10           ; Stage data supplies the collision table address.
84:9103  16  16   LDA $0B94
84:9106  16  16   STA $12           ; Copy the word containing its bank byte into scratch.
84:9108  16  16   LDA [$10],Y       ; Read the collision entry through the long pointer.
84:910A  16  16   AND #$00FF        ; Retain all eight bits of this byte, including the high two.
84:910D  16  16   PLP               ; Restore the saved status before restoring the caller registers.
```

## Sources

- `docs/parity/x1-intro/bomb-been.md`
- `docs/parity/native-code/x1/x1-proximity.md`
- `XSharp.LevelSandbox/Assets/Levels/X1/00.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X1/08.xlevel`
- `XSharp/Engine/BaseEngine.cs`
- `XSharp/Engine/Entities/Enemies/BombBeen/BombBeen.cs`
- `XSharp/Engine/Entities/Enemies/BombBeen/BombBeenBomb.cs`
- `XSharp.Tests/BombBeenCarrierTests.cs`
- `XSharp.Tests/BombBeenBombTests.cs`
- `tools/parity/test_x1_carrier_readers.py`
- `tools/parity/native_bomb_salvo.py`
- `tools/parity/test_native_bomb_salvo.py`
- `docs/parity/native-code/x1/x1-terrain-motion.md`
- `XSharp/Engine/Entities/SnesObjectPoolController.cs`
- `XSharp/Engine/Entities/Sprite.cs`

## Open questions

- Some managed comments and the highway document use shifted USA Rev 1 addresses. These probes pin USA 1.0. Individual claims and a selected column do not establish a full route. The player is stationary and no live emulator or player damage comparison was attempted.
- BombBeen.AdvanceCarrierPhase models the two corridors and decision ordering for the native path enabled by SpawnOnCameraColumn and UpdatePlayerPhysicsBeforeActors. It exposes a single remaining counter and sets it to zero on escape. The ROM keeps separate +$35 and +$38 bytes and leaves both untouched when changing to phase $0A.
- BombBeenBomb.AdvanceFuse masks the material with $3F while $82:8CEB compares the full byte with $34. All 605 foreground entries referenced in stage $00 and all 598 in stage $08 are already six-bit values. The maximum values are 59 and 61. A sample such as $40 remains a hypothetical input outside these decoded layouts.
- In native_bomb_salvo the recorded .NET controller agrees on all 1,180 fixed-camera rows, including the fractions at reuse. Clearing only +$04,+$07 at the pending third birth changes the wall center from (4004.5,384.5) to (4004,383.75), preserving the contact visit. The independent synthetic camera controls start on 182. Top 278 retires the second bomb on 186, 279 through 290 on 187, and 291 on 188. At both tested endpoints 279 and 290, $80:D257 frees $1468 before $80:D271 requests the third bomb. The managed DoFrame reserves $14A8 before PostThink releases $1468. X differs by half a pixel for 108 samples through 294. Moving the outgoing bomb’s own step before that one request in the managed top 279 trial restores agreement. Natural reachability of this camera interval and full-scene scheduling remain open.
