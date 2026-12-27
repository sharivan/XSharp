# X3 — Stage 01 checkpoint one after both doors and on restart

$00:9B44 (headerless file offset $001B44). The $06:AA4C and $06:AA6C records start different event sets. After passage from the first record, program slots 03..05 survive both door closures, stop advancing at integer X=2943 and keep their cursors. Placement #46 selects palette 02 at X=2944. Only a later X>2944 can save checkpoint 01 through #49. Both doors have restored all six foreground cells by then. The tested restart begins with the same seven color rows already installed, only program 06 waiting and the second door still idle in its slot. The match concerns the shadow palette and map cells. A sampled high-priority BG1 pixel uses a changed color before the switch. No composed framebuffer or interrupt latency was measured. This is an integration trace using the earlier checkpoint, event, palette, door and actor listings. Enter the sweep with D=0, DBR=$06, byte A and indexes, binary arithmetic. The event passes change D to the active slot. The listed long calls use that slot unless stated otherwise.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| D=0 | +$D6 | 2 | Camera target Y. Eight scans and a ninth restore at both entry points. | `00:9B49`, `00:9B67`, `00:9B72` |
| Low WRAM | +$1E5D | 2 | Foreground X. At CP1 the initial span of columns includes #42 and #46..50. The first three programs are far outside it. | `00:DE46`, `00:DEB2`, `01:E1C8` |
| Low WRAM | +$1E7A | 4 | Prior X then Y. Movement selects the admission strip, separate from the actor gate. | `00:DE43`, `00:DE8D` |
| Low WRAM | +$1EA2 | 4 | Bias X,Y for BG2. Before READY, CP1 starts BG2 at (1024,512). Each early READY pass approaches (896,608) by 16 per axis, settling Y on the sixth visit and X on the eighth. The passage installs the same pair of biases at #43. | `03:F6B0`, `03:F6B6` |
| Low WRAM | +$1F18 | 4 | Object, background, palette and extra selectors. CP0 (0,0,0,3), CP1 (5,0,2,3). Phase after crossing X=2880 on passage is (5,0,1,3). | `39:C030`, `39:C05A` |
| Low WRAM | +$1FB5 | 1 | Checkpoint. CP1 spawn X=2880, Y=1280 is different from marker X=2944, Y=1408. Retirement clears the marker latch. | `3D:FF27`, `3D:FF59` |
| WRAM $7E | +$FA02 | 5 | First marker. Stride five, first byte active, then Y and source offset. #38,#42,#49 are (1,1,0) after passage and (0,1,0) on restart. | `00:DF4A`, `00:DF7C`, `02:D924`, `01:E053` |
| Palette slot D | +$00 | 2 | Live and phase. At CP0, $1818,$1838,$1858 receive $0001, then $0281 and $0481. CP1 instead has one waiting slot for program 06. | `00:DF75`, `02:FECA`, `02:FECE`, `02:FED9` |
| Palette slot D | +$13 | 3 | Byte countdown and word pointer into bank $05. On passage 03,04,05 freeze at $8196,$81B3,$81C4 with ten remaining in this timing. A phase two cursor can contain stale bytes. | `04:BC3C`, `04:BC56`, `04:BC5C` |
| Low WRAM | +$0300 | 256 | Foreground and background color shadow. Resource list 2 rewrites every word from $0320 through $03FE, while 06 begins in the universal row at index 1. | `04:BC80`, `00:B6F6` |
| Door D | +$1A | 2 | Home X=2552 and 2808. The six cells for each are top, middle, bottom in each of two columns, starting at $7E:651E and $7E:671E respectively. | `01:E199`, `01:E1DE` |
| Door D | +$01 | 1 | Mode 2 idle, 4 opening, 6 crossing, 8 closing. On completion mode $0A immediately retires the slot. | `01:E137`, `01:E18F`, `01:E1DA`, `01:E053` |
| Player D=$09D8 | +$1A | 5 | Horizontal and upward words followed by the motion byte. The room hit delays the camera crossing, which changes the sampled palette phase. | `04:AF7F`, `04:AF84`, `04:AF8B` |
| Low WRAM | +$09FF | 1 | HP read by each palette actor. The measured $10 to $8D hit still permits advancement. A lone bit 7 fails. | `02:FEF1`, `02:FEF4` |
| Low WRAM | +$1F5F | 1 | Bit zero holds the second door. Bit seven separately freezes the three programs. | `01:E0AE`, `02:FEF8` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:9B70` | `3A DE` | `00` | `00:DE3A` | `00:9B6F` | Eight sweeps before placement. |
| `00:9C0C` | `07 DB` | `00` | `00:DB07` | `00:9C0B` | READY actor visits. |
| `00:9C52` | `57 D9` | `00` | `00:D957` | `00:9C51` | Gameplay scheduling before movement scan. |
| `00:9C55` | `3A DE` | `00` | `00:DE3A` | `00:9C54` | Admission after motion. |
| `00:DEC1` | `D3 DE` | `00` | `00:DED3` | `00:DEC0` | Column processing during vertical movement. |
| `00:DF3C` | `32 D8 02` | encoded | `02:D832` | `00:DF3B` | Slot allocation before latching. |
| `00:A26F` | `5B 80 01` | encoded | `01:805B` | `00:A26E` | Load the base palette for stage 01. |
| `06:81E2` | `72 84` | `06` | `06:8472` | `01:806B` | Stage-wide palette header for Y=$62. |
| `06:8473` | `3E BF` | `0C` | `0C:BF3E` | `01:8075` | First palette source, destination zero. The worker supplies bank $0C. |
| `02:FE71` | `77 FE` | `02` | `02:FE77` | `02:FE6E` | Initialization and duplicate check. |
| `02:FE73` | `D1 FE` | `02` | `02:FED1` | `02:FE6E` | First eligible color write. |
| `02:FE75` | `E1 FE` | `02` | `02:FEE1` | `02:FE6E` | Continuation gate. |
| `05:8006` | `8E 81` | `05` | `05:818E` | `04:BC39` | 03 at CGRAM $1C, four words. |
| `05:8008` | `9F 81` | `05` | `05:819F` | `04:BC39` | 04 at $41, fifteen words. |
| `05:800A` | `BC 81` | `05` | `05:81BC` | `04:BC39` | 05 at $6C, four words. |
| `05:800C` | `EF 81` | `05` | `05:81EF` | `04:BC39` | 06 at $01, fifteen words. |
| `01:E140` | `17 E3` | `01` | `01:E317` | `01:E13F` | Install the open foreground pattern. |
| `01:E18B` | `17 E3` | `01` | `01:E317` | `01:E18A` | Install the open foreground pattern. |
| `01:E220` | `69 E2` | `01` | `01:E269` | `01:E21F` | Restore both columns from the three-word closed pattern. |
| `01:E054` | `28 D9 02` | encoded | `02:D928` | `01:E053` | Retain the placement latch. |
| `3D:FF5D` | `17 D9 02` | encoded | `02:D917` | `3D:FF5C` | Clear the latch after triggering. |
| `39:C05E` | `7A B6 00` | encoded | `00:B67A` | `39:C05D` | Apply the new color list. |
| `04:8662` | `67 AF` | `04` | `04:AF67` | `04:8661` | Resolve the observed recoil vector. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:DBF9` | `035BF9` | `02:FF0B`, `02:FF10`, `02:FF18`, `02:FF1D` | 4 | 8 | 2 + 2 + 2 + 2 | 32 | Operand `06:DBE1`, first byte index 24. Four adjacent left, right, top and bottom rectangles for programs 03..06. |
| `06:B29C` | `03329C` | `04:AF74`, `04:AF81`, `04:AF88` | 1 | 5 | 2 + 2 + 1 | 5 | Operand `06:B272`, first byte index 42. One five-byte read for the observed action $0E. No claim about the sixth byte. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:9B44

Save the target camera, then rewind one screen for admission.

```asm
; Source    M   X   Instruction       Interpretation
00:9B44   8   8   REP #$20
00:9B46  16   8   LDA $1E60
00:9B49  16   8   STA $D6           ; D=0. Target Y=1024 at CP0 or 1280 at CP1.
00:9B4B  16   8   SEC
00:9B4C  16   8   SBC #$0100
00:9B4F  16   8   STA $1E60         ; Entry polls will add 32 to 768 or 1024.
00:9B52  16   8   SEC
00:9B53  16   8   SBC #$0020
00:9B56  16   8   STA $1E7C         ; A lower previous Y selects the descending scan.
00:9B59  16   8   SEP #$20
00:9B5B   8   8   RTS
```

### 00:9B5C

Eight descending scans. Each adds 32 and visits ten columns.

```asm
; Source    M   X   Instruction       Interpretation
00:9B5C   8   8   REP #$21          ; Clear C for the word addition.
00:9B5E  16   8   LDA $1E60
00:9B61  16   8   ADC #$0020
00:9B64  16   8   STA $1E60
00:9B67  16   8   CMP $D6
00:9B69  16   8   BEQ $00:9B6D      ; Equality still scans, which admits records on the last strip.
00:9B6B  16   8   BPL $00:9B72      ; A strictly positive difference reaches the restore path.
00:9B6D  16   8   SEP #$20
00:9B6F   8   8   JMP $DE3A         ; Tail-call the movement scan. Its RTS serves this setup step.
```

### 00:9B72

The ninth increment restores both samples before the player is installed.

```asm
; Source    M   X   Instruction       Interpretation
00:9B72  16   8   LDA $D6
00:9B74  16   8   STA $1E60
00:9B77  16   8   STA $1E7C         ; Do not re-admit a row on the next stationary visit.
00:9B7A  16   8   SEP #$20
00:9B7C   8   8   JSL $04DBA6
00:9B80   8   8   PHD
00:9B81   8   8   PEA $09D8
00:9B84   8   8   PLD
00:9B85   8   8   JSL $00E5CC       ; D=$09D8. Use the checkpoint spawn, not the checkpoint marker coordinates.
00:9B89   8   8   PLD
```

### 00:9C09

READY already dispatches the $1818 pool.

```asm
; Source    M   X   Instruction       Interpretation
00:9C09   8   8   PHP
00:9C0A   8   8   PHD
00:9C0B   8   8   JSR $DB07         ; The first actor pass arms the slots. On CP0 the next writes all three frames.
00:9C0E   8   8   JSR $DFC6
00:9C11   8   8   JSR $E0C6
00:9C14   8   8   PLD               ; Recover D and P before the display packer at $9C16, omitted here.
00:9C15   8   8   PLP
```

### 00:9C40

Each numbered visit in stage01_checkpoint stops at $9C57.

```asm
; Source    M   X   Instruction       Interpretation
00:9C40   8   8   LDA $1F24
00:9C43   8   8   BNE $00:9C48
00:9C45   8   8   JSR $E49E         ; Map the supplied raw input if unlocked.
00:9C48   8   8   LDA $1F37
00:9C4B   8   8   BNE $00:9C9A
00:9C4D   8   8   JSL $04BE35
00:9C51   8   8   JSR $D957         ; The player, door, room, palette and checkpoint visits occur inside this call.
00:9C54   8   8   JSR $DE3A         ; Only then admit new records at the changed camera edges.
```

### 00:DE3A

Horizontal entry from the left-moving edge.

```asm
; Source    M   X   Instruction       Interpretation
00:DE3A   8   8   PHB
00:DE3B   8   8   PHD
00:DE3C   8   8   PHP
00:DE3D   8   8   REP #$30
00:DE3F  16  16   LDA #$0000
00:DE42  16  16   TCD               ; Save DBR, D and P, then work with D=0 and word registers.
00:DE43  16  16   LDA $1E7A
00:DE46  16  16   CMP $1E5D
00:DE49  16  16   BMI $00:DE61      ; For the stage coordinates here, a lower prior X means moving right.
00:DE4B  16  16   AND #$FFE0
00:DE4E  16  16   STA $00
00:DE50  16  16   LDA $1E5D
00:DE53  16  16   AND #$FFE0
00:DE56  16  16   CMP $00
00:DE58  16  16   BEQ $00:DE8A      ; X=384 after 385 stays in column $0C and does not rescan.
00:DE5A  16  16   LDA $1E5D
00:DE5D  16  16   STA $00           ; X=415 after 416 selects column $0C on the left.
00:DE5F  16  16   BRA $00:DE79
```

### 00:DE61

Moving right and up use different strips.

```asm
; Source    M   X   Instruction       Interpretation
00:DE61  16  16   AND #$FFE0
00:DE64  16  16   STA $00
00:DE66  16  16   LDA $1E5D
00:DE69  16  16   AND #$FFE0
00:DE6C  16  16   CMP $00
00:DE6E  16  16   BEQ $00:DE8A
00:DE70  16  16   LDA $1E5D
00:DE73  16  16   CLC
00:DE74  16  16   ADC #$0100        ; X=128 after 127 brings X=384 onto the right edge.
00:DE77  16  16   STA $00
00:DE79  16  16   LDA $1E60
00:DE7C  16  16   SEC
00:DE7D  16  16   SBC #$0020
00:DE80  16  16   STA $02
00:DE82  16  16   LDA #$0120        ; Y=1152 is in [cameraY-32,cameraY+256) exactly at 897..1184.
00:DE85  16  16   STA $04
00:DE87  16  16   JSR $DED3
00:DE8A  16  16   LDA $1E60
00:DE8D  16  16   CMP $1E7C
00:DE90  16  16   BEQ $00:DECF      ; Unchanged Y skips the vertical pass.
00:DE92  16  16   BPL $00:DEA4
00:DE94  16  16   LDA $1E60
00:DE97  16  16   SEC               ; A one-pixel move up reaches Y=1152 when cameraY is 1153..1184.
00:DE98  16  16   SBC #$0020
00:DE9B  16  16   STA $02
00:DE9D  16  16   LDA #$0020
00:DEA0  16  16   STA $04
00:DEA2  16  16   BRA $00:DEB2
```

### 00:DEA4

The downward edge sweeps from cameraY+240 over 32 rows.

```asm
; Source    M   X   Instruction       Interpretation
00:DEA4  16  16   LDA $1E60
00:DEA7  16  16   CLC
00:DEA8  16  16   ADC #$00F0        ; Y=1152 enters for cameraY 881..912 inclusive. The entry path from CP0 passes Y=896.
00:DEAB  16  16   STA $02
00:DEAD  16  16   LDA #$0020
00:DEB0  16  16   STA $04
00:DEB2  16  16   LDA $1E5D
00:DEB5  16  16   SEC
00:DEB6  16  16   SBC #$0020        ; Start one column to the left.
00:DEB9  16  16   STA $00
00:DEBB  16  16   LDA #$000A
00:DEBE  16  16   STA $06
00:DEC0  16  16   JSR $DED3         ; Ten columns at X=256 include column $0C. At X=2816 they cover $57..60.
00:DEC3  16  16   LDA $00
00:DEC5  16  16   CLC
00:DEC6  16  16   ADC #$0020
00:DEC9  16  16   STA $00
00:DECB  16  16   DEC $06
00:DECD  16  16   BNE $00:DEC0
00:DECF  16  16   PLP               ; Restore P, followed by PLD, PLB and RTS.
```

### 00:DED3

Select the column in WRAM.

```asm
; Source    M   X   Instruction       Interpretation
00:DED3  16  16   PHB
00:DED4  16  16   SEP #$20
00:DED6   8  16   LDA #$7E
00:DED8   8  16   PHA
00:DED9   8  16   PLB               ; DBR=$7E while inspecting the column offsets at $F800.
00:DEDA   8  16   REP #$20
00:DEDC  16  16   LDA $00
00:DEDE  16  16   AND #$FFE0
00:DEE1  16  16   BIT #$E000        ; Reject aligned X outside $0000..1FFF.
00:DEE4  16  16   BEQ $00:DEE9
00:DEE6  16  16   JMP $DF9D
```

### 00:DF0B

Find the first record in range.

```asm
; Source    M   X   Instruction       Interpretation
00:DF0B  16  16   LDA ($14),Y
00:DF0D  16  16   SEC
00:DF0E  16  16   SBC $02
00:DF10  16  16   CMP $04           ; Subtract the leading row and compare unsigned. This makes the far edge exclusive.
00:DF12  16  16   BCC $00:DF1E
00:DF14  16  16   LDA $14
00:DF16  16  16   CLC
00:DF17  16  16   ADC #$0005        ; Stride over latch, Y word and source offset.
00:DF1A  16  16   STA $14
00:DF1C  16  16   BRA $00:DF04
```

### 00:DF1E

Check the latch and allocate against the source event.

```asm
; Source    M   X   Instruction       Interpretation
00:DF1E  16  16   LDA ($14)
00:DF20  16  16   AND #$00FF
00:DF23  16  16   BNE $00:DF82      ; A completed door still has a nonzero latch.
00:DF25  16  16   INY
00:DF26  16  16   INY
00:DF27  16  16   LDA ($14),Y
00:DF29  16  16   STA $18
00:DF2B  16  16   PHB
00:DF2C  16  16   SEP #$20
00:DF2E   8  16   LDA #$3C
00:DF30   8  16   PHA
00:DF31   8  16   PLB               ; Read the full record in bank $3C.
00:DF32   8  16   REP #$20
00:DF34  16  16   LDA ($18)
00:DF36  16  16   AND #$000F
00:DF39  16  16   ASL A
00:DF3A  16  16   TAX
00:DF3B  16  16   JSL $02D832
00:DF3F  16  16   BNE $00:DF7F      ; A failed search skips publication.
00:DF41  16  16   SEP #$20
00:DF43   8  16   PHB
00:DF44   8  16   LDA #$7E
00:DF46   8  16   PHA
00:DF47   8  16   PLB
00:DF48   8  16   LDA #$01
00:DF4A   8  16   STA ($14)         ; Latch $7E:FA02 + 5 times the source index.
00:DF4C   8  16   PLB
```

### 00:DF75

Publish a live slot with a removable reference to the latch.

```asm
; Source    M   X   Instruction       Interpretation
00:DF75   8  16   INC $0000,X       ; X is still a word slot address. The activation is a byte increment.
00:DF78   8  16   REP #$20
00:DF7A  16  16   LDA $14
00:DF7C  16  16   STA $000C,X       ; Save the marker for $02:D917.
00:DF7F  16  16   REP #$20
00:DF81  16  16   PLB
```

### 02:FE6C

Family 1, ID $33, is reached through $00:F6A4.

```asm
; Source    M   X   Instruction       Interpretation
02:FE6C   8   8   LDX $01           ; D selects the $20-byte slot. Read phase 0, 2 or 4 as a byte offset.
02:FE6E   8   8   JMP ($FE71,X)
```

### 02:FEC6

After duplicate suppression the slot remains eligible in restricted passes.

```asm
; Source    M   X   Instruction       Interpretation
02:FEC6  16  16   SEP #$30
02:FEC8   8   8   LDA #$80
02:FECA   8   8   TSB $00           ; Set bit 7. Status $81 survives $00:DB2C.
02:FECC   8   8   LDA #$02
02:FECE   8   8   STA $01           ; Arm phase 2 and return without a color write.
02:FED0   8   8   RTL
```

### 02:FED1

First-write gate.

```asm
; Source    M   X   Instruction       Interpretation
02:FED1   8   8   JSR $FEEF
02:FED4   8   8   BCS $02:FED7      ; Carry clear leaves the cursor and delay uninitialized, possibly with stale bytes.
02:FED6   8   8   RTL
```

### 02:FED7

Initialize once on admission.

```asm
; Source    M   X   Instruction       Interpretation
02:FED7   8   8   LDA #$04
02:FED9   8   8   STA $01
02:FEDB   8   8   LDA $0B
02:FEDD   8   8   JML $04BC2D       ; A=program. Tail-call the initializer before checking $1F2C.
```

### 02:FEE1

Each subsequent actor visit retests the player.

```asm
; Source    M   X   Instruction       Interpretation
02:FEE1   8   8   JSR $FEEF
02:FEE4   8   8   BCC $02:FEEA      ; Return without decrement on a miss, even when the delay is one.
02:FEE6   8   8   JML $04BC02
```

### 02:FEEF

Integer player rectangle, independent of the camera scan.

```asm
; Source    M   X   Instruction       Interpretation
02:FEEF   8   8   SEP #$20
02:FEF1   8   8   LDA $09FF
02:FEF4   8   8   AND #$7F          ; Zero masked health prevents admission.
02:FEF6   8   8   BEQ $02:FF25
02:FEF8   8   8   BIT $1F5F
02:FEFB   8   8   BMI $02:FF25      ; The negative bit blocks. The room lock in bit zero alone does not.
02:FEFD   8   8   REP #$30
02:FEFF  16  16   LDA $0B
02:FF01  16  16   AND #$00FF
02:FF04  16  16   ASL A
02:FF05  16  16   ASL A
02:FF06  16  16   ASL A
02:FF07  16  16   TAX               ; Use the parameter as an unsigned eight-byte table index.
02:FF08  16  16   LDA $09DD
02:FF0B  16  16   CMP $DBE1,X       ; 03..05 start at 256, 06 starts at 3072.
02:FF0E  16  16   BCC $02:FF25
02:FF10  16  16   CMP $DBE3,X       ; Equality with 2943 freezes 03..05.
02:FF13  16  16   BCS $02:FF25
02:FF15  16  16   LDA $09E0
02:FF18  16  16   CMP $DBE5,X
02:FF1B  16  16   BCC $02:FF25
02:FF1D  16  16   CMP $DBE7,X       ; All four use [256,1535) in Y.
02:FF20  16  16   BCS $02:FF25
02:FF22  16  16   SEP #$31          ; Carry set returns with byte A and indexes.
02:FF24   8   8   RTS
```

### 02:FF25

A missed gate is non-destructive.

```asm
; Source    M   X   Instruction       Interpretation
02:FF25   8   8   SEP #$30
02:FF27   8   8   REP #$01          ; The health, lock and position failure paths all return carry clear.
02:FF29   8   8   RTS
```

### 04:BC2D

Resolve a script offset, unpack a frame and copy full color words.

```asm
; Source    M   X   Instruction       Interpretation
04:BC2D   8   8   PHP
04:BC2E   8   8   PEA $0605
04:BC31   8   8   PLB               ; Use bank $05. The other stacked byte will return DBR to $06.
04:BC32   8   8   REP #$30
04:BC34  16  16   AND #$00FF
04:BC37  16  16   ASL A
04:BC38  16  16   TAX
04:BC39  16  16   LDA $8000,X       ; Directory words for 03..06 are at $05:8006..800D.
04:BC3C  16  16   STA $14
04:BC3E  16  16   SEP #$20
04:BC40   8  16   LDA ($14)
04:BC42   8  16   STA $0F           ; Byte offset relative to $0300.
04:BC44   8  16   REP #$20
04:BC46  16  16   LDA $14
04:BC48  16  16   INC A
04:BC49  16  16   STA $14
04:BC4B  16  16   SEP #$20
04:BC4D   8  16   LDA ($14)
04:BC4F   8  16   STA $18           ; Count in words, unlike the destination offset.
04:BC51   8  16   REP #$20
04:BC53  16  16   LDA $14
04:BC55  16  16   INC A
04:BC56  16  16   STA $14
04:BC58  16  16   SEP #$30
04:BC5A   8   8   LDA ($14)
04:BC5C   8   8   STA $13           ; The first duration for each of these programs is 16.
04:BC5E   8   8   LDY #$01
04:BC60   8   8   REP #$20
04:BC62  16   8   LDA ($14),Y
04:BC64  16   8   STA $0010         ; Source offset from the three-byte delay and address record.
04:BC67  16   8   LDA #$000C
04:BC6A  16   8   STA $0012         ; Use $0C as the source bank.
04:BC6D  16   8   LDA $18
04:BC6F  16   8   AND #$00FF
04:BC72  16   8   STA $0002
04:BC75  16   8   LDX $0F
04:BC77  16   8   LDY #$00
04:BC79  16   8   PHD
04:BC7A  16   8   PEA $0000
04:BC7D  16   8   PLD               ; Switch to D=0 for [$10],Y.
04:BC7E  16   8   LDA [$10],Y
04:BC80  16   8   STA $0300,X       ; Indices $1C..1F, $41..4F and $6C..6F get 23 words in total.
04:BC83  16   8   INX
04:BC84  16   8   INX
04:BC85  16   8   INY
04:BC86  16   8   INY
04:BC87  16   8   DEC $0002
04:BC8A  16   8   BNE $04:BC7E
04:BC8C  16   8   PLD
04:BC8D  16   8   SEP #$20
04:BC8F   8   8   INC $00A1         ; Increment the publication byte once per frame, not per word.
04:BC92   8   8   PLB
04:BC93   8   8   PLP               ; Restore entry P before RTL.
```

### 00:A25B

The stage-wide base color list precedes the checkpoint overrides.

```asm
; Source    M   X   Instruction       Interpretation
00:A25B   8   8   LDA #$04
00:A25D   8   8   TRB $00C1         ; Clear bit two in the shadow byte on both routes.
00:A260   8   8   LDA $1FAE
00:A263   8   8   CMP #$0E          ; Stage 01 uses its own index. Only $0E uses the $0B substitution.
00:A265   8   8   BNE $00:A269
00:A267   8   8   LDA #$0B
00:A269   8   8   ASL A
00:A26A   8   8   CLC
00:A26B   8   8   ADC #$60
00:A26D   8   8   TAY               ; Y=$62 on both routes.
00:A26E   8   8   JSL $01805B       ; Load the 128 background colors before the additional $1F1A list.
00:A272   8   8   LDA $1FB6
00:A275   8   8   BEQ $00:A277
```

### 01:806B

Stage one selects $06:8472.

```asm
; Source    M   X   Instruction       Interpretation
01:806B   8  16   LDA $8180,Y       ; Read $06:81E2 and $06:81E3 with word Y=$0062.
01:806E   8  16   STA $10
01:8070   8  16   LDA $8181,Y
01:8073   8  16   STA $11
01:8075   8  16   LDA #$0C          ; The next two bytes in the list point to $0C:BF3E, followed by destination index zero.
01:8077   8  16   STA $16
01:8079   8  16   STZ $01
01:807B   8  16   SEP #$30
01:807D   8   8   LDY #$00
01:807F   8   8   LDA ($10),Y
01:8081   8   8   BEQ $01:80B1
01:8083   8   8   STA $00           ; First count=$80, followed by a zero-count terminator after this entry.
```

### 01:E0AE

A closed intermediate door waits for room and player eligibility.

```asm
; Source    M   X   Instruction       Interpretation
01:E0AE   8   8   LDA $1F5F
01:E0B1   8   8   BIT #$01
01:E0B3   8   8   BNE $01:E0F0      ; The second door waits through t1230, which includes the later release of this bit.
01:E0B5   8   8   LDA $09DA
01:E0B8   8   8   CMP #$58
01:E0BA   8   8   BEQ $01:E0F0
01:E0BC   8   8   CMP #$12
01:E0BE   8   8   BEQ $01:E0F0
01:E0C0   8   8   LDA $0A7D
01:E0C3   8   8   BIT #$10
01:E0C5   8   8   BNE $01:E0F0      ; The tested player has no $10 inhibit.
01:E0C7   8   8   LDA $0A08
01:E0CA   8   8   BEQ $01:E0D1
01:E0CC   8   8   LDA $0A43
01:E0CF   8   8   BEQ $01:E0F0
01:E0D1   8   8   REP #$20
01:E0D3  16   8   LDA $08
01:E0D5  16   8   SEC
01:E0D6  16   8   SBC #$0008
01:E0D9  16   8   CMP $09E0
01:E0DC  16   8   BMI $01:E0E1      ; Both Y values are 1431. The negative difference 1423-1439 permits testing overlap.
01:E0DE  16   8   SEP #$20
01:E0E0   8   8   RTS
```

### 01:E0E1

Accept player overlap as a separate condition.

```asm
; Source    M   X   Instruction       Interpretation
01:E0E1  16   8   SEP #$20
01:E0E3   8   8   REP #$10
01:E0E5   8  16   LDX #$09D8
01:E0E8   8  16   JSL $04CC5C       ; D=item and X=$09D8.
01:E0EC   8  16   SEP #$10
01:E0EE   8   8   BCS $01:E0F1      ; The carry branch is taken at X=2534+64/256 and X=2793+134/256.
01:E0F0   8   8   RTS
```

### 01:E0F1

Begin the opening hold.

```asm
; Source    M   X   Instruction       Interpretation
01:E0F1   8   8   JSL $04D0E8       ; Post $98 at t30 or t1231, after the player pass.
01:E0F5   8   8   LDA #$80
01:E0F7   8   8   TSB $1F5D         ; Set bit 7 in the global transition byte.
01:E0FA   8   8   REP #$20
01:E0FC  16   8   LDA $09F2
01:E0FF  16   8   STA $1C           ; Save horizontal velocity in this door.
```

### 01:E131

Start panel animation and replace six map cells.

```asm
; Source    M   X   Instruction       Interpretation
01:E131   8   8   LDA #$FF
01:E133   8   8   STA $00
01:E135   8   8   LDA #$04
01:E137   8   8   STA $01           ; Enter mode 4. Both parameters 00 and 01 have bit 6 clear.
01:E139   8   8   LDA $0B
01:E13B   8   8   BIT #$40
01:E13D   8   8   BNE $01:E14E
01:E13F   8   8   JSR $E317         ; Apply the open map at t30 or t1231.
```

### 01:E167

A negative opening marker ends the hold.

```asm
; Source    M   X   Instruction       Interpretation
01:E167   8   8   LDA $0B
01:E169   8   8   BIT #$40
01:E16B   8   8   BNE $01:E182
01:E16D   8   8   JSL $04B94A       ; Advance the panel before testing.
01:E171   8   8   LDA $0F
01:E173   8   8   BMI $01:E182      ; Each opening takes 92 further visits.
```

### 01:E182

Start the crossing with the panel still open.

```asm
; Source    M   X   Instruction       Interpretation
01:E182   8   8   JSL $04D130
01:E186   8   8   JSL $04D19E       ; The last pending request is $9C.
01:E18A   8   8   JSR $E317         ; Reapply the open cells.
01:E18D   8   8   LDA #$06
01:E18F   8   8   STA $01
01:E191   8   8   REP #$20
01:E193  16   8   LDA #$0074
01:E196  16   8   STA $09F2         ; Use the word $0074 in the movement pass.
01:E199  16   8   LDA $1A
01:E19B  16   8   CLC
01:E19C  16   8   ADC #$0008
01:E19F  16   8   STA $1E70         ; The two targets are 2560 and 2816.
01:E1A2  16   8   STA $1E6E
01:E1A5  16   8   SEP #$20
```

### 01:E1BC

Move the player and test scroll equality.

```asm
; Source    M   X   Instruction       Interpretation
01:E1BC   8   8   PHD
01:E1BD   8   8   PEA $09D8
01:E1C0   8   8   PLD
01:E1C1   8   8   JSL $02D7F3       ; With player D, integrate even on the visit reaching the target.
01:E1C5   8   8   PLD
01:E1C6   8   8   REP #$20
01:E1C8  16   8   LDA $1E5D
01:E1CB  16   8   CMP $1E70
01:E1CE  16   8   SEP #$20
01:E1D0   8   8   BNE $01:E1FA      ; At t240 or t1441 the camera is equal and the branch falls through.
```

### 01:E1D2

The step to mode eight posts another pending action.

```asm
; Source    M   X   Instruction       Interpretation
01:E1D2   8   8   LDA #$01
01:E1D4   8   8   JSL $04B967
01:E1D8   8   8   LDA #$08
01:E1DA   8   8   STA $01           ; Marker zero starts closing.
01:E1DC   8   8   REP #$20
01:E1DE  16   8   LDA $1A
01:E1E0  16   8   CLC
01:E1E1  16   8   ADC #$0010
01:E1E4  16   8   STA $05           ; Panel X is home+16. The map still uses home.
01:E1E6  16   8   SEP #$20
01:E1E8   8   8   JSL $04D1B9
01:E1EC   8   8   JSL $04D1CA       ; The resulting pending value is $9E.
```

### 01:E202

Advance the closing sequence.

```asm
; Source    M   X   Instruction       Interpretation
01:E202   8   8   JSL $04B94A
01:E206   8   8   LDA $0F
01:E208   8   8   BMI $01:E217      ; The negative marker commits the close 93 visits after scroll equality.
```

### 01:E217

Intermediate parameters zero and one restore the map before release.

```asm
; Source    M   X   Instruction       Interpretation
01:E217   8   8   LDA $0B
01:E219   8   8   AND #$1F
01:E21B   8   8   CMP #$11
01:E21D   8   8   BEQ $01:E22E
01:E21F   8   8   JSR $E269         ; Enter the six-cell restore at t333 or t1534.
01:E222   8   8   LDA $0A
01:E224   8   8   CMP #$11
01:E226   8   8   BNE $01:E22E
01:E228   8   8   LDA $0B
01:E22A   8   8   CMP #$0A
01:E22C   8   8   BEQ $01:E23B
01:E22E   8   8   JSL $04D1EF       ; Room logic can replace the pending action in the same visit.
```

### 01:E269

Select the closed stage row.

```asm
; Source    M   X   Instruction       Interpretation
01:E269   8   8   REP #$20
01:E26B  16   8   LDA #$D59F
01:E26E  16   8   LDX $0A
01:E270  16   8   CPX #$07
01:E272  16   8   BEQ $01:E277
01:E274  16   8   LDA #$D5F9        ; Both actors are ID $11. Select the intermediate base.
01:E277  16   8   STA $0000
01:E27A  16   8   LDA $1FAE
01:E27D  16   8   AND #$00FF
01:E280  16   8   ASL A
01:E281  16   8   STA $27
01:E283  16   8   ASL A
01:E284  16   8   ADC $27           ; Six bytes per stage.
01:E286  16   8   CLC
01:E287  16   8   ADC $0000
01:E28A  16   8   STA $27
01:E28C  16   8   LDA ($27)         ; $06:D5FF holds maps $000F,$001F,$002F, each used in both columns.
01:E28E  16   8   STA $0008
```

### 01:E053

Mode $0A retires in this visit.

```asm
; Source    M   X   Instruction       Interpretation
01:E053   8   8   JML $02D928       ; Bypass $02:D917. #38 and #42 stay latched although their slots are free.
```

### 03:F6AD

A camera offset event changes the background only after this visit’s follow pass.

```asm
; Source    M   X   Instruction       Interpretation
03:F6AD  16   8   LDA #$FE00
03:F6B0  16   8   STA $1EA2         ; Placement #43 installs -512 at t1534.
03:F6B3  16   8   LDA #$FFE0
03:F6B6  16   8   STA $1EA4         ; Bias -32 replaces zero. BG2 still reads (768,640) here, then reaches (896,608).
03:F6B9  16   8   RTS
```

### 39:C02A

Object resource selection.

```asm
; Source    M   X   Instruction       Interpretation
39:C02A   8   8   SEP #$30
39:C02C   8   8   LDA $0B
39:C02E   8   8   AND #$0F
39:C030   8   8   STA $1F18         ; Placements #36 and #45 write 4 and 5 at t15 and t1561 in the approach.
39:C033   8   8   JSL $00B1DC
39:C037   8   8   RTS
```

### 39:C054

Forward crossing for placements #39 and #46.

```asm
; Source    M   X   Instruction       Interpretation
39:C054   8   8   SEP #$30
39:C056   8   8   LDA $0B
39:C058   8   8   AND #$0F          ; Take the low nibble. #46 parameter $12 requests palette two.
39:C05A   8   8   STA $1F1A         ; At X=2944 on either route. CP1 already has the same selector.
39:C05D   8   8   JSL $00B67A       ; Load whole rows. Frozen program cursors do not prevent another writer touching the same color.
39:C061   8   8   RTS
```

### 00:B6D0

Follow the three-byte palette entries selected by the stage directory.

```asm
; Source    M   X   Instruction       Interpretation
00:B6D0  16  16   LDA $A172,Y       ; Stage 01 lists 1 and 2 begin at $06:A273 and $06:A27B.
00:B6D3  16  16   CMP #$FFFF
00:B6D6  16  16   BEQ $00:B708      ; $FFFF ends a list.
00:B6D8  16  16   STA $10
00:B6DA  16  16   LDA #$000C
00:B6DD  16  16   STA $12
00:B6DF  16  16   LDA $A174,Y       ; Destination CGRAM index. ASL converts it to a byte offset.
00:B6E2  16  16   AND #$00FF
00:B6E5  16  16   ASL A
00:B6E6  16  16   TAX
00:B6E7  16  16   PEA $060C
00:B6EA  16  16   PLB               ; DBR=$0C. A low WRAM mirror still reaches the shadow.
00:B6EB  16  16   PHY
00:B6EC  16  16   LDA #$0010
00:B6EF  16  16   STA $02
00:B6F1  16  16   LDY #$0000
00:B6F4  16  16   LDA ($10),Y
00:B6F6  16  16   STA $0300,X       ; Each entry writes 16 words. List 2 covers indices $40,$60,$10,$20,$30,$50,$70 in order.
00:B6F9  16  16   INX
00:B6FA  16  16   INX
00:B6FB  16  16   INY
00:B6FC  16  16   INY
00:B6FD  16  16   DEC $02
00:B6FF  16  16   BNE $00:B6F4
00:B701  16  16   PLY
00:B702  16  16   INY
00:B703  16  16   INY
00:B704  16  16   INY
00:B705  16  16   PLB               ; Return to the stage bank.
00:B706  16  16   BRA $00:B6D0
```

### 3D:FF1D

Placement #49 decides whether a checkpoint is still needed.

```asm
; Source    M   X   Instruction       Interpretation
3D:FF1D   8   8   LDA $01
3D:FF1F   8   8   BNE $3D:FF38
3D:FF21   8   8   INC $01           ; The phase increments once, then the active slot goes directly to $FF38.
3D:FF23   8   8   LDA $0B
3D:FF25   8   8   AND #$3F
3D:FF27   8   8   CMP $1FB5
3D:FF2A   8   8   BEQ $3D:FF2E      ; An already saved 01 takes this branch on restart.
3D:FF2C   8   8   BCS $3D:FF32      ; Continue only for a greater target index.
```

### 3D:FF2E

Skip the completed marker.

```asm
; Source    M   X   Instruction       Interpretation
3D:FF2E   8   8   JML $02D917       ; Release both the record and its latch.
```

### 3D:FF32

The tested parameter is $01.

```asm
; Source    M   X   Instruction       Interpretation
3D:FF32   8   8   LDA $0B
3D:FF34   8   8   AND #$40
3D:FF36   8   8   STA $02           ; Axis bit 6 is zero, choosing X.
3D:FF38   8   8   REP #$20
3D:FF3A  16   8   LDX $02
3D:FF3C  16   8   BNE $3D:FF45
3D:FF3E  16   8   LDA $05
3D:FF40  16   8   CMP $09DD         ; Carry set for 2944 >= player integer X. Fraction $FF does not count.
3D:FF43  16   8   BRA $3D:FF4A
```

### 3D:FF4A

Compare polarity and conditionally publish.

```asm
; Source    M   X   Instruction       Interpretation
3D:FF4A  16   8   SEP #$20
3D:FF4C   8   8   LDA #$00
3D:FF4E   8   8   ROR A             ; Move carry into bit 7.
3D:FF4F   8   8   EOR $0B
3D:FF51   8   8   AND #$80
3D:FF53   8   8   BNE $3D:FF60      ; Parameter bit 7 clear means skip the store while the player is at or left of this X.
3D:FF55   8   8   LDA $0B
3D:FF57   8   8   AND #$3F
3D:FF59   8   8   STA $1FB5         ; Publish point one at t1606, one visit after the palette switch.
3D:FF5C   8   8   JML $02D917       ; Release also clears latch #49.
```

### 3D:FF60

Failed threshold with an active record.

```asm
; Source    M   X   Instruction       Interpretation
3D:FF60   8   8   JSL $02D58A
3D:FF64   8   8   BCC $3D:FF6A      ; Return at $FF6A while the marker stays in range.
```

### 02:D917

Contrast the two retirement entries.

```asm
; Source    M   X   Instruction       Interpretation
02:D917   8   8   SEP #$20
02:D919   8   8   REP #$10
02:D91B   8  16   LDX $0C           ; #49 uses an offset into $7E:FA02 + 5*i.
02:D91D   8  16   BEQ $02:D928
02:D91F   8  16   PHB
02:D920   8  16   LDA #$7E
02:D922   8  16   PHA
02:D923   8  16   PLB
02:D924   8  16   STZ $0000,X       ; Clear the latch when an offset is present.
02:D927   8  16   PLB
02:D928   8  16   REP #$20          ; The door enters here, preserving the latch.
02:D92A  16  16   STZ $00
02:D92C  16  16   STZ $02
02:D92E  16  16   STZ $0E
02:D930  16  16   SEP #$20
02:D932   8  16   RTL               ; A is narrow. Entry via $D917 leaves indexes wide.
```

### 04:861C

An actual player interruption in the passage changes arrival time.

```asm
; Source    M   X   Instruction       Interpretation
04:861C   8   8   LDA #$02
04:861E   8   8   STA $03           ; Action $0E, D=$09D8. Enter substate two on t907 after HP changed at t906.
04:8620   8   8   LDA $33
04:8622   8   8   CMP #$12
04:8624   8   8   BEQ $04:862F
04:8626   8   8   LDA $7E
04:8628   8   8   LSR A
04:8629   8   8   BCC $04:8637      ; Here the selected weapon at +$33 ($0A0B) is not Hyper Charge ($12) and +$7E bit 0 is clear. See x3-shared-04862b for the other stock cases.
```

### 04:8637

Initialize the unarmored reaction.

```asm
; Source    M   X   Instruction       Interpretation
04:8637   8   8   JSR $9CF7         ; Clear +$7E bit 0.
04:863A   8   8   LDA #$08
04:863C   8   8   STA $2F
04:863E   8   8   STA $30
04:8640   8   8   STZ $88
04:8642   8   8   LDA #$80
04:8644   8   8   TRB $87
04:8646   8   8   LDA #$10
04:8648   8   8   TRB $AC
04:864A   8   8   BEQ $04:8652      ; Bypass the +$7C adjustment if +$AC bit 4 was clear.
04:864C   8   8   LDA $7C
04:864E   8   8   BEQ $04:8652
04:8650   8   8   DEC $7C
04:8652   8   8   REP #$20
04:8654  16   8   STZ $79
04:8656  16   8   JSR $B645
04:8659  16   8   SEP #$20
04:865B   8   8   STZ $6E
04:865D   8   8   STZ $64
04:865F   8   8   STZ $50
04:8661   8   8   JSR $AF67         ; Read velocities with byte A, byte indexes and DBR=$06.
04:8664   8   8   LDX #$7A
04:8666   8   8   LDA $1FD1
04:8669   8   8   BIT #$04
04:866B   8   8   BEQ $04:8675      ; With $1FD1 bit 2 clear, retain the full upward word and animation $7A.
04:866D   8   8   REP #$20
04:866F  16   8   LSR $1C
04:8671  16   8   SEP #$20
04:8673   8   8   LDX #$83
04:8675   8   8   STX $AD
04:8677   8   8   JSR $A63C
04:867A   8   8   LDA $AD
04:867C   8   8   JSR $B8F4         ; End t907 with image $33 and marker zero. The player is still at X=2676.
04:867F   8   8   RTS
```

### 04:AF67

The reaction uses an even action number times three as its byte offset.

```asm
; Source    M   X   Instruction       Interpretation
04:AF67   8   8   LDA $02
04:AF69   8   8   STA $0000
04:AF6C   8   8   ASL A
04:AF6D   8   8   CLC
04:AF6E   8   8   ADC $0000
04:AF71   8   8   TAX               ; X=$2A for action $0E. Only five bytes of this six-byte interval are read here.
04:AF72   8   8   REP #$20
04:AF74  16   8   LDA $B272,X
04:AF77  16   8   BIT $68
04:AF79  16   8   BVS $04:AF7F      ; Bit 6 of +$69 set selects the loaded word. Otherwise negate it.
04:AF7B  16   8   EOR #$FFFF
04:AF7E  16   8   INC A
04:AF7F  16   8   STA $1A           ; The tested direction gives $FF76, or -138/256 pixels.
04:AF81  16   8   LDA $B274,X
04:AF84  16   8   STA $1C           ; Upward velocity starts at $0200.
04:AF86  16   8   SEP #$20
04:AF88   8   8   LDA $B276,X
04:AF8B   8   8   STA $1E           ; The next byte is $40.
04:AF8D   8   8   RTS
```

### 04:8680

Finish at ground contact and a negative animation marker.

```asm
; Source    M   X   Instruction       Interpretation
04:8680   8   8   REP #$20
04:8682  16   8   LDA #$FA80
04:8685  16   8   CMP $1C
04:8687  16   8   BMI $04:868B      ; The sign of $FA80 minus the current Y velocity controls the clamp.
04:8689  16   8   STA $1C
04:868B  16   8   SEP #$20
04:868D   8   8   LDA $0F
04:868F   8   8   BPL $04:86B3      ; While the marker is nonnegative, continue at $86B3.
04:8691   8   8   JSR $87FA
04:8694   8   8   LDA #$3C
04:8696   8   8   STA $6B           ; On t937 store 60 in the player timer.
04:8698   8   8   LDA $5E
04:869A   8   8   BIT #$04
04:869C   8   8   BEQ $04:86A7      ; Ground bit 2 is set. The other path would transfer to action setup at $A75B.
04:869E   8   8   LDA #$09
04:86A0   8   8   JSL $01802B
04:86A4   8   8   JMP $A6EA         ; Return to action zero at X=2661, with marker $80. Right is still held.
```

### 04:86CD

One continuation of the hurt animation.

```asm
; Source    M   X   Instruction       Interpretation
04:86CD   8   8   LDA $5E
04:86CF   8   8   BIT #$04
04:86D1   8   8   BEQ $04:86D9
04:86D3   8   8   STZ $2F           ; When grounded clear +$2F and both velocity bytes at +$1C.
04:86D5   8   8   STZ $1C
04:86D7   8   8   STZ $1D
04:86D9   8   8   JSR $B86C
04:86DC   8   8   LDA #$02
04:86DE   8   8   BIT $0F
04:86E0   8   8   BVC $04:86E4
04:86E2   8   8   LDA #$02
04:86E4   8   8   STA $11           ; Both preceding routes assign 2.
04:86E6   8   8   LDA $0F
04:86E8   8   8   LSR A
04:86E9   8   8   BCC $04:86F7      ; Marker bit zero clear skips the optional helper.
04:86EB   8   8   LDA $1FD1
04:86EE   8   8   BIT #$04
04:86F0   8   8   BNE $04:86F7      ; The body bit also skips it.
04:86F2   8   8   LDA #$00
04:86F4   8   8   JMP $B497
```

### 04:86F7

Continuation returns to player scheduling.

```asm
; Source    M   X   Instruction       Interpretation
04:86F7   8   8   RTS               ; No new action requested here.
```

## Sources

- `docs/parity/native-code/x3/x3-additional-checkpoints-14.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-shared-0084ca.md`
- `docs/parity/native-code/x3/x3-shared-008669.md`
- `docs/parity/native-code/x3/x3-event-dispatch.md`
- `docs/parity/native-code/x3/x3-proximity.md`
- `docs/parity/native-code/x3/x3-map-animation.md`
- `docs/parity/native-code/x3/x3-event-0b.md`
- `docs/parity/native-code/x3/x3-event-14.md`
- `docs/parity/native-code/x3/x3-event-04.md`
- `docs/parity/native-code/x3/x3-camera-scroll.md`
- `docs/parity/native-code/x3/x3-actor-2c.md`
- `docs/parity/native-code/x3/x3-actor-4f.md`
- `docs/parity/native-code/x3/x3-boss-door.md`
- `docs/parity/native-code/x3/x3-service-01e317.md`
- `docs/parity/native-code/x3/x3-shared-00b67a.md`
- `docs/parity/native-stage-jobs/x3.md`
- `docs/parity/native-placements/x3.md`
- `ROMExporter/LevelWriter.Animations.cs`
- `XSharp/Engine/Entities/Logical/PaletteAnimation.cs`
- `XSharp/Engine/Entities/Objects/BossDoor.cs`
- `docs/parity/native-code/x3/x3-service-04d06f.md`
- `docs/parity/native-code/x3/x3-service-04a63c.md`

## Open questions

- Regression. In test_x3_stage01_checkpoint.stage01_checkpoint the entry polls are followed by 164 READY visits. Skip the earlier platform section on CP0, set (2495,1439) with camera (2304,1280) and hold Right. Set only the room actor HP to zero immediately before t990. The real door passes post $98, $9C and $9E at t30,122,240 and t1231,1323,1441. Closed cells return at t333 and t1534. The open pattern is $138,$148,$148 then $139,$149,$149. Both restore $0F,$1F,$2F in each column. At t1603..1606 the player X in pixels and 256ths is (2942,14),(2943,134),(2944,254),(2946,118). Only the last saves 01. Program 06 first writes at X=3072 on t1692.
- Restart. On an independent CP1 start, initial Y=1280 reaches contact Y=1439 at t21. Landing image $3D appears at t22, image zero with marker $80 at t29 and action zero at t30. Hold Right from t40. List 2 is requested again at t86 when X=(2944,56). The same palette was already present from t0. Slot #42 remains idle with closed cells through the sampled crossing.
- Layer evidence. At the common pre-switch camera (2816,1280), BG1 world (2911,1404) reads map $0CC, descriptor $269D and nonzero index $1C using job $06:F4B7. BG2 world (984,644) reads $3A5, descriptor $1365 and index $41. With the tested history, CGRAM shadow entries $1C,$41,$6C,$6E change from $04CA,$0D2D,$04CA,$0D90 to $0D90,$4630,$3E10,$1D08 on t1605. Compare the digest over $0320..03FF against the CP1 path in the test. These are layer-local witnesses. OBJ overlap, pixel priority between layers, brightness and upload time require a PPU observation.
- XSharp. LevelWriter.Animations selects camera-column spawn and GateByCamera=false. Preserve this distinction in PaletteAnimation.AdvanceSequence. If applying a frozen frame overwrites palette list 2 after leaving the rectangle, compare its publication order against the native unchanged cursor and changed colors. Compare closed cells independently from the presence of a BossDoor instance. A runtime mismatch is not yet established.
- Scope. The counters belong to these inputs, including the supplied gameplay tick byte, output queue resets, READY without the display packer, retained CP0 palette history and controlled defeat. A complete uninterrupted approach from level start may have other phases or hit timing. Preserve strict thresholds and compare the current cursor phases before expecting the four pre-switch words.
