# X3 — Toxic Seahorse foreground overlap from marker admission to the upper door

$39:B9FD (headerless file offset $1CB9FD). Stage $04 record #6 at $3C:DCBF (file $1E5CBF) can outlive its source column. Its parameter $80 selects the foreground path. Admission, the next eligible visit, and actual display publication are distinct. The CP0 route first installs the slot at t334. The t335 visit writes TM/TS/CGWSEL/CGADSUB=$13/$10/$02/$4B and the ensuing visits make no further writes to those four shadows through t934. A separate door fixture holds those values 187 visits beyond X=2032. This extends the handler and water-controller reviews with the real admission path, delayed release and color samples. Counts below use gameplay visits, not master cycles.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $1E5D | 2 | Foreground X. The rightward crossing is quantized into 32-pixel columns before adding the screen width for admission. | `00:DE66`, `00:DE70` |
| Low WRAM | $1E60 | 2 | Camera Y determines which rows of column 36 can enter. Once #6 is live, a change of Y alone does not end it. | `00:DE79`, `00:DE7D`, `00:DF10` |
| Bank $7E compact row #6 at $FA20 | +$00 | 5 | Claim flag, Y=$0780, source=$DCBF. The adjacent rows #5 and #7 select $00/$01 and $00/$00. With only one slot free, #5 consumes it and both later rows remain unclaimed. | `00:DF0B`, `00:DF23`, `00:DF27`, `00:DF4A`, `02:D924` |
| Event slot D=$1D28 | +$00 | 2 | Active byte one qualifies for the ordinary pass only. The local byte at +1 runs 0 to 2 to free, with state 4 also pointing directly to release. | `00:DF75`, `00:DB67`, `00:DB88`, `39:B9D4`, `39:B9FA`, `02:D92A` |
| Event slot D=$1D28 | +$0A | 4 | Selector $08, parameter $80, and short link $FA20. The link is eligible again after release but must be scanned again. | `00:DF5F`, `00:DF65`, `00:DF7C`, `39:B6C4`, `02:D91B` |
| Low WRAM | $1F2A | 1 | Per-pass dispatch restriction. Door item #34 writes one at t24 and zero at t327 in the upper fixture. | `01:E11A`, `00:DA23`, `01:E241` |
| Low WRAM | $09DD | 2 | Unsigned X in pixels. Tests at 1023 + 255/256 and 2032 leave the band. The upper fixture crosses at t140 during the hold and persists until t327. | `39:BA6F`, `39:BA72`, `39:BA77` |
| Low WRAM | $00C1 | 2 | TM, TS. Initially $17/$00 in the isolated preparation, live $13/$10, after exit $13/$00. | `39:B9E6`, `39:B9EB`, `39:BA05`, `39:BA08` |
| Low WRAM | $00C9 | 2 | CGWSEL, CGADSUB. $02/$4B enables the selected half-add with a real sub-screen operand. Zero on exit. | `39:B9F0`, `39:B9F5`, `39:BA0B`, `39:BA0E` |
| Palette actor D=$1858 | +$13 | 3 | Remaining delay followed by a short cursor in bank $05. No changes to the event state when the palette advances. | `04:BC0A`, `04:BC19`, `04:BC5C` |
| Low WRAM | $03E2 | 30 | Program $02 writes fifteen words. In the t919 sample colors $76 and $78 are $0905 and $1947. OBJ colors $97 and $99 at $042E and $0432 are $7E00 and $40C4, outside this update. | `04:BC42`, `04:BC4F`, `04:BC80` |
| Player record D=$09D8 | +$16 | 2 | The group and masked pose choose the rendering assembly independently of marker $89. For the measured shift use the earlier record, not the newer pose. | `03:8FA5`, `03:8FBF`, `03:8FC1` |
| Cx4 output request at $06:6220 | +$00 | 10 | At old count zero, world X and Y, low attribute bits, tile offset, reflection bits, then three pointer bytes. Other actor overlap and actual OAM order require a separate capture. | `03:8F89`, `03:8F90`, `03:8F95`, `03:8F9C`, `03:8FA1`, `03:8FD7`, `03:8FDC` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:9C52` | `57 D9` | `00` | `00:D957` | `00:9C51` | Gameplay pass, including dispatch. |
| `00:9C55` | `3A DE` | `00` | `00:DE3A` | `00:9C54` | Movement scan, after dispatch. |
| `00:DE88` | `D3 DE` | `00` | `00:DED3` | `00:DE87` | Column reader with D=0 and word registers. |
| `00:DF3C` | `32 D8 02` | encoded | `02:D832` | `00:DF3B` | Pool allocation with X=4. |
| `00:DA29` | `7E DB` | `00` | `00:DB7E` | `00:DA28` | Restricted sweep. |
| `00:DA2E` | `5D DB` | `00` | `00:DB5D` | `00:DA2D` | Ordinary sweep. |
| `00:F6DF` | `38 F7` | `00` | `00:F738` | `00:DB6D` | Family 2, selector eight. |
| `00:F739` | `C4 B6 39` | encoded | `39:B6C4` | `00:F738` | Read the parameter sign in bank $39. |
| `39:B6C9` | `D4 B9` | `39` | `39:B9D4` | `39:B6C8` | Branch to the horizontal band. |
| `39:B9D9` | `DF B9` | `39` | `39:B9DF` | `39:B9D6` | Initial visit. |
| `39:B9DB` | `FD B9` | `39` | `39:B9FD` | `39:B9D6` | Recheck on an eligible pass. |
| `39:B9DD` | `03 BA` | `39` | `39:BA03` | `39:B9D6` | Release directly if state four is supplied. |
| `39:B9E0` | `6D BA` | `39` | `39:BA6D` | `39:B9DF` | Initial integer-X test. |
| `39:B9FE` | `6D BA` | `39` | `39:BA6D` | `39:B9FD` | Repeat the same test with no new setup. |
| `39:BA12` | `17 D9 02` | encoded | `02:D917` | `39:BA11` | Clear the marker and free the slot. |
| `01:E220` | `69 E2` | `01` | `01:E269` | `01:E21F` | Restore closed foreground. |
| `01:E22F` | `EF D1 04` | encoded | `04:D1EF` | `01:E22E` | Ordinary player release for the earlier door. |
| `05:8004` | `AB 83` | `05` | `05:83AB` | `04:BC39` | Program $02, reached from family 1 marker #8. |
| `05:83BA` | `18 CD` | `0C` | `0C:CD18` | `04:BC62` | Colors active at t919. |
| `05:83BD` | `38 CD` | `0C` | `0C:CD38` | `04:BC62` | Colors selected on expiration at t921. |
| `0D:8000` | `31 82 0D` | encoded | `0D:8231` | `03:8FB1` | Player group zero. |
| `0D:8255` | `A2 BA 0D` | encoded | `0D:BAA2` | `03:8FCB` | Selector $0C at t919. |
| `0D:8273` | `D4 BB 0D` | encoded | `0D:BBD4` | `03:8FCB` | Selector $16 at t920. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:9C51

Use the gameplay caller with D=0 and DBR=$06. Number visits from zero at $00:9C40 after READY.

```asm
; Source    M   X   Instruction       Interpretation
00:9C51   8   8   JSR $D957         ; Run all eligible passes first. At t334 no #6 slot exists yet.
00:9C54   8   8   JSR $DE3A         ; Only now scan movement. The new record cannot be dispatched by the sweep that just returned.
```

### 00:DE61

Rightward camera movement in the map scan. D=0 and both register widths are 16 bits.

```asm
; Source    M   X   Instruction       Interpretation
00:DE61  16  16   AND #$FFE0        ; Old camera X, rounded down to a 32-pixel boundary.
00:DE64  16  16   STA $00
00:DE66  16  16   LDA $1E5D
00:DE69  16  16   AND #$FFE0
00:DE6C  16  16   CMP $00
00:DE6E  16  16   BEQ $00:DE8A      ; 896 to 897 stays in column 28, even if a slot just became available.
00:DE70  16  16   LDA $1E5D
00:DE73  16  16   CLC
00:DE74  16  16   ADC #$0100        ; 895 to 896 visits 896 + 256 = 1152 in column 36. The CP0 input instead reaches 897, still in the same column.
00:DE77  16  16   STA $00
00:DE79  16  16   LDA $1E60
00:DE7C  16  16   SEC
00:DE7D  16  16   SBC #$0020        ; Top is camera Y minus 32.
00:DE80  16  16   STA $02
00:DE82  16  16   LDA #$0120        ; Height 288. A marker at Y=1920 fits with camera Y from 1665 to 1952 inclusive.
00:DE85  16  16   STA $04
00:DE87  16  16   JSR $DED3         ; $7E:F848 points to $FA1B. The three rows have the same Y and links $FA1B, $FA20, $FA25.
```

### 00:DF0B

Reach the first in-range row with DBR=$7E and Y=1.

```asm
; Source    M   X   Instruction       Interpretation
00:DF0B  16  16   LDA ($14),Y       ; Read the cached ordinate at compact offset +1.
00:DF0D  16  16   SEC
00:DF0E  16  16   SBC $02
00:DF10  16  16   CMP $04
00:DF12  16  16   BCC $00:DF1E      ; Carry clear admits this unsigned difference. The following rows are also tested in order.
```

### 00:DF1E

For each matching row, select the pool using the low nibble of the original header.

```asm
; Source    M   X   Instruction       Interpretation
00:DF1E  16  16   LDA ($14)
00:DF20  16  16   AND #$00FF
00:DF23  16  16   BNE $00:DF82      ; Any nonzero compact marker blocks the allocation.
00:DF25  16  16   INY
00:DF26  16  16   INY
00:DF27  16  16   LDA ($14),Y       ; Row #6 points to $DCBF in bank $3C.
00:DF29  16  16   STA $18
00:DF2B  16  16   PHB
00:DF2C  16  16   SEP #$20
00:DF2E   8  16   LDA #$3C
00:DF30   8  16   PHA
00:DF31   8  16   PLB               ; Switch DBR to the ROM bank with a low WRAM mirror.
00:DF32   8  16   REP #$20
00:DF34  16  16   LDA ($18)
00:DF36  16  16   AND #$000F
00:DF39  16  16   ASL A
00:DF3A  16  16   TAX
00:DF3B  16  16   JSL $02D832       ; Family 2 sets X=4. The allocator checks an entire leading word and returns with M8/X16.
```

### 00:DF3F

Allocate #5 before #6 and #7. Only the success path sets the compact byte and enables dispatch.

```asm
; Source    M   X   Instruction       Interpretation
00:DF3F   8  16   BNE $00:DF7F      ; Z clear means no free slot. Continue to the next row without a claim.
00:DF41   8  16   SEP #$20
00:DF43   8  16   PHB
00:DF44   8  16   LDA #$7E
00:DF46   8  16   PHA
00:DF47   8  16   PLB
00:DF48   8  16   LDA #$01
00:DF4A   8  16   STA ($14)         ; Claim $7E:FA20 before filling $1D28.
00:DF4C   8  16   PLB
00:DF4D   8  16   LDY #$0001
00:DF50   8  16   LDA ($18),Y
00:DF52   8  16   INY
00:DF53   8  16   STA $0008,X
00:DF56   8  16   LDA ($18),Y
00:DF58   8  16   INY
00:DF59   8  16   STA $0009,X
00:DF5C   8  16   LDA ($18),Y
00:DF5E   8  16   INY
00:DF5F   8  16   STA $000A,X       ; Offset +$0A becomes $08.
00:DF62   8  16   LDA ($18),Y
00:DF64   8  16   INY
00:DF65   8  16   STA $000B,X       ; The controlling $80 comes from source offset 4.
00:DF68   8  16   LDA ($18),Y
00:DF6A   8  16   INY
00:DF6B   8  16   STA $0005,X
00:DF6E   8  16   LDA ($18),Y
00:DF70   8  16   AND #$1F          ; Remove high position flags.
00:DF72   8  16   STA $0006,X
00:DF75   8  16   INC $0000,X       ; Increment to one. This value is positive and fails the restricted pass.
00:DF78   8  16   REP #$20
00:DF7A  16  16   LDA $14
00:DF7C  16  16   STA $000C,X       ; Save the compact link at $1D34. This is a short WRAM pointer.
```

### 00:DA23

Select one of two event passes after the item and effect updates.

```asm
; Source    M   X   Instruction       Interpretation
00:DA23   8   8   LDX $1F2A         ; Read the current gate, including any door store during this same visit.
00:DA26   8   8   BEQ $00:DA2D
00:DA28   8   8   JSR $DB7E         ; Nonzero selects the high-bit-only scan. #6 cannot recheck the player's position.
00:DA2B   8   8   BRA $00:DA30
```

### 00:DA2D

The ordinary sweep accepts #6.

```asm
; Source    M   X   Instruction       Interpretation
00:DA2D   8   8   JSR $DB5D         ; A zero gate lets the live slot run before the next movement scan.
```

### 00:DB62

The ordinary sweep visits slots in $10-byte increments and installs each address as D.

```asm
; Source    M   X   Instruction       Interpretation
00:DB62  16   8   TCD               ; D=$1D28 for #6 in this run. DBR remains $06.
00:DB63  16   8   SEP #$30
00:DB65   8   8   LDA $00
00:DB67   8   8   BEQ $00:DB70      ; The low active byte is one.
00:DB69   8   8   LDA $0A
00:DB6B   8   8   ASL A
00:DB6C   8   8   TAX
00:DB6D   8   8   JSR ($F6CF,X)     ; $08 doubles to $10 and selects $00:F6DF.
```

### 00:DB83

The door hold uses the same slots and widths.

```asm
; Source    M   X   Instruction       Interpretation
00:DB83  16   8   TCD
00:DB84  16   8   SEP #$30
00:DB86   8   8   LDA $00           ; Load the active byte only, ignoring the negative parameter at +$0B.
00:DB88   8   8   BPL $00:DB91      ; N=0 skips #6, including after X has reached $07F0.
```

### 00:F738

Preserve the local return while dispatching to bank $39.

```asm
; Source    M   X   Instruction       Interpretation
00:F738   8   8   JSL $39B6C4       ; After RTL, RTS returns to the scheduler.
00:F73C   8   8   RTS
```

### 39:B6C4

Distinguish the two stage $04 markers by the parameter sign.

```asm
; Source    M   X   Instruction       Interpretation
39:B6C4   8   8   LDA $0B
39:B6C6   8   8   BPL $39:B6CB      ; Parameter zero takes the separate window path used by #49.
39:B6C8   8   8   JMP $B9D4         ; #6 reaches the band directly. No rectangle, HDMA claim or physical-water test.
```

### 39:B9D4

Dispatch an unscaled local state byte.

```asm
; Source    M   X   Instruction       Interpretation
39:B9D4   8   8   LDX $01           ; Use a byte displacement of zero, two or four in bank $39.
39:B9D6   8   8   JMP ($B9D9,X)
```

### 39:B9DF

Initial ordinary visit, t335. X=1026 + 185/256, Y=1919 and camera (898,1792).

```asm
; Source    M   X   Instruction       Interpretation
39:B9DF   8   8   JSR $BA6D
39:B9E2   8   8   BCS $39:BA03      ; An out-of-range initial visit writes the inactive masks and retires immediately.
39:B9E4   8   8   LDA #$13
39:B9E6   8   8   STA $00C1         ; TM=$13 enables BG1, BG2 and OBJ on main, dropping the baseline BG3 bit.
39:B9E9   8   8   LDA #$10
39:B9EB   8   8   STA $00C2         ; TS=$10 enables only OBJ on sub.
39:B9EE   8   8   LDA #$02
39:B9F0   8   8   STA $00C9         ; CGWSEL=$02 selects sub as the second operand.
39:B9F3   8   8   LDA #$4B
39:B9F5   8   8   STA $00CA         ; CGADSUB=$4B selects half-add on BG1, BG2 and unavailable BG4. A main OBJ winner is not a selected first operand.
39:B9F8   8   8   LDA #$02
39:B9FA   8   8   STA $01           ; Advance to state two once.
39:B9FC   8   8   RTL
```

### 39:B9FD

Recurring visit. The in-range path never reapplies the masks.

```asm
; Source    M   X   Instruction       Interpretation
39:B9FD   8   8   JSR $BA6D         ; Recheck the player only when this slot actually runs.
39:BA00   8   8   BCS $39:BA03      ; Either exterior edge goes directly to release.
39:BA02   8   8   RTL               ; M8/X8, D unchanged, X=2, carry clear. The earlier compare set N/Z.
```

### 39:BA03

Leave the band by replacing the shadows and rearming the source.

```asm
; Source    M   X   Instruction       Interpretation
39:BA03   8   8   LDA #$13
39:BA05   8   8   STA $00C1         ; TM stays $13. Do not restore the $17 seen before entry.
39:BA08   8   8   STZ $00C2         ; Drop the sub-screen OBJ selection.
39:BA0B   8   8   STZ $00C9         ; Clear both color control mirrors in order.
39:BA0E   8   8   STZ $00CA
39:BA11   8   8   JML $02D917       ; Transfer to the linked retirement path. The outer call still expects RTL.
```

### 39:BA6D

The actual horizontal interval uses unsigned integer X only.

```asm
; Source    M   X   Instruction       Interpretation
39:BA6D   8   8   REP #$20
39:BA6F  16   8   LDA $09DD         ; Ignore the fraction at $09DC, camera, marker and player Y.
39:BA72  16   8   CMP #$0400
39:BA75  16   8   BCC $39:BA80      ; X below 1024 fails.
39:BA77  16   8   CMP #$07F0
39:BA7A  16   8   BCS $39:BA80      ; X at least 2032 fails.
39:BA7C  16   8   SEP #$20
39:BA7E   8   8   CLC               ; Carry clear means inside the half-open range.
39:BA7F   8   8   RTS
```

### 39:BA80

Outside. Restore M8 before returning carry set.

```asm
; Source    M   X   Instruction       Interpretation
39:BA80  16   8   SEP #$20          ; Incoming A is still 16-bit. X and Y keep their byte widths.
39:BA82   8   8   SEC
39:BA83   8   8   RTS
```

### 02:D917

The linked exit rearms the source before freeing the record.

```asm
; Source    M   X   Instruction       Interpretation
02:D917   8   8   SEP #$20
02:D919   8   8   REP #$10
02:D91B   8  16   LDX $0C           ; Use 16-bit X to follow $FA20.
02:D91D   8  16   BEQ $02:D928
02:D91F   8  16   PHB
02:D920   8  16   LDA #$7E
02:D922   8  16   PHA
02:D923   8  16   PLB
02:D924   8  16   STZ $0000,X       ; Set the compact marker back to zero in DBR $7E.
02:D927   8  16   PLB
02:D928   8  16   REP #$20
02:D92A  16  16   STZ $00           ; Clear +0..3 and +$0E..0F. +$0A..0D still read $8008 and $FA20 on return.
02:D92C  16  16   STZ $02
02:D92E  16  16   STZ $0E
02:D930  16  16   SEP #$20
02:D932   8  16   RTL               ; M8/X16. DBR restored. No automatic admission occurs if player X immediately reenters the interval.
```

### 01:E109

Separate upper-door fixture. D=$1518, item #34, ID $11, parameter $09.

```asm
; Source    M   X   Instruction       Interpretation
01:E109   8   8   LDA #$01          ; At t24 the player reaches X=2021 + 112/256. This path also sets up action $18.
01:E10B   8   8   TSB $09E6
01:E10E   8   8   STA $1F25
01:E111   8   8   STA $1F26
01:E114   8   8   STA $1F28
01:E117   8   8   STA $1F29
01:E11A   8   8   STA $1F2A         ; The ensuing type-2 sweep sees $1F2A=1 on this very visit.
```

### 01:E217

At t327, end the 303 restricted passes. The item executes before the event gate.

```asm
; Source    M   X   Instruction       Interpretation
01:E217   8   8   LDA $0B
01:E219   8   8   AND #$1F
01:E21B   8   8   CMP #$11
01:E21D   8   8   BEQ $01:E22E
01:E21F   8   8   JSR $E269         ; Reinstall the closed panel at the saved anchor.
01:E222   8   8   LDA $0A
01:E224   8   8   CMP #$11
01:E226   8   8   BNE $01:E22E
01:E228   8   8   LDA $0B
01:E22A   8   8   CMP #$0A
01:E22C   8   8   BEQ $01:E23B      ; Parameter $09 uses the ordinary wait release. Parameter $0A at the later water door takes this branch instead.
01:E22E   8   8   JSL $04D1EF       ; The pending player action becomes $80 in this case.
01:E232   8   8   STZ $1F25
01:E235   8   8   STZ $1F26
01:E238   8   8   STZ $1F27
01:E23B   8   8   STZ $1F29
01:E23E   8   8   STZ $1F28
01:E241   8   8   STZ $1F2A         ; The next gate now reads zero. X=2074 + 232/256, Y=687. This same visit retires #6.
```

### 02:FEF1

A different actor selects the cycling colors behind the player. Track the family 1 program $02 at D=$1858.

```asm
; Source    M   X   Instruction       Interpretation
02:FEF1   8   8   LDA $09FF
02:FEF4   8   8   AND #$7F          ; Test HP bits 0..6 only. Eight on this passage after an earlier hit.
02:FEF6   8   8   BEQ $02:FF25
02:FEF8   8   8   BIT $1F5F
02:FEFB   8   8   BMI $02:FF25      ; The scene inhibit bit would also hold the color update.
02:FEFD   8   8   REP #$30
02:FEFF  16  16   LDA $0B
02:FF01  16  16   AND #$00FF
02:FF04  16  16   ASL A
02:FF05  16  16   ASL A
02:FF06  16  16   ASL A
02:FF07  16  16   TAX               ; Parameter two gives X=$10, independent of #6.
02:FF08  16  16   LDA $09DD
02:FF0B  16  16   CMP $DBE1,X       ; $06:DBF1..DBF8 select X in [1024,2432) and Y in [256,2304).
02:FF0E  16  16   BCC $02:FF25
02:FF10  16  16   CMP $DBE3,X
02:FF13  16  16   BCS $02:FF25
02:FF15  16  16   LDA $09E0
02:FF18  16  16   CMP $DBE5,X
02:FF1B  16  16   BCC $02:FF25
02:FF1D  16  16   CMP $DBE7,X
02:FF20  16  16   BCS $02:FF25
02:FF22  16  16   SEP #$31          ; Return M8/X8 with carry set on the overlap route.
02:FF24   8   8   RTS
```

### 04:BC2D

Load the colors once on program admission.

```asm
; Source    M   X   Instruction       Interpretation
04:BC2D   8   8   PHP
04:BC2E   8   8   PEA $0605
04:BC31   8   8   PLB               ; DBR=$05 reads the program header. The final PLB later restores $06.
04:BC32   8   8   REP #$30
04:BC34  16  16   AND #$00FF
04:BC37  16  16   ASL A
04:BC38  16  16   TAX
04:BC39  16  16   LDA $8000,X       ; The selector at D+$0B indexes a word. $05:8004 supplies $83AB.
04:BC3C  16  16   STA $14
04:BC3E  16  16   SEP #$20
04:BC40   8  16   LDA ($14)
04:BC42   8  16   STA $0F           ; Start at byte offset $E2 from $0300.
04:BC44   8  16   REP #$20
04:BC46  16  16   LDA $14
04:BC48  16  16   INC A
04:BC49  16  16   STA $14
04:BC4B  16  16   SEP #$20
04:BC4D   8  16   LDA ($14)
04:BC4F   8  16   STA $18           ; Fifteen words update colors $71..7F. Color zero of this row is outside the write.
04:BC51   8  16   REP #$20
04:BC53  16  16   LDA $14
04:BC55  16  16   INC A
04:BC56  16  16   STA $14
```

### 04:BC02

Recurring palette clock while #6 stays active.

```asm
; Source    M   X   Instruction       Interpretation
04:BC02   8   8   PHP
04:BC03   8   8   SEP #$30
04:BC05   8   8   LDA $1F2C
04:BC08   8   8   BNE $04:BC00      ; Hold the timer if the scene has disabled palette updates.
04:BC0A   8   8   DEC $13           ; At t919 and t920 the ending counts are two and one respectively.
04:BC0C   8   8   BNE $04:BC00
04:BC0E   8   8   PEA $0605
04:BC11   8   8   PLB
04:BC12   8   8   REP #$21
04:BC14  16   8   LDA $14
04:BC16  16   8   ADC #$0003        ; The expiration at t921 advances $83B9 to $83BC.
04:BC19  16   8   STA $14
04:BC1B  16   8   LDA ($14)
04:BC1D  16   8   AND #$00FF
04:BC20  16   8   BNE $04:BC58      ; A positive duration selects the next source without reading a relative jump.
```

### 04:BC58

The sample uses two consecutive instructions in the palette program. This copy is independent of the four color-math mirrors.

```asm
; Source    M   X   Instruction       Interpretation
04:BC58  16   8   SEP #$30          ; The recurring route enters M16/X8. First admission can instead arrive M16/X16. SEP normalizes both.
04:BC5A   8   8   LDA ($14)
04:BC5C   8   8   STA $13           ; Reload six visits.
04:BC5E   8   8   LDY #$01
04:BC60   8   8   REP #$20
04:BC62  16   8   LDA ($14),Y       ; $05:83BA selects $CD18. The following $05:83BD selects $CD38.
04:BC64  16   8   STA $0010
04:BC67  16   8   LDA #$000C
04:BC6A  16   8   STA $0012         ; Source bank $0C.
04:BC6D  16   8   LDA $18
04:BC6F  16   8   AND #$00FF
04:BC72  16   8   STA $0002
04:BC75  16   8   LDX $0F
04:BC77  16   8   LDY #$00
04:BC79  16   8   PHD
04:BC7A  16   8   PEA $0000
04:BC7D  16   8   PLD               ; D=0 for the global long pointer.
04:BC7E  16   8   LDA [$10],Y
04:BC80  16   8   STA $0300,X       ; The player reaches the overlap with colors $71..73=$1D8B,$1DAC,$19CE. The next phase starts with $1D69,$1D8B,$1DAC.
04:BC83  16   8   INX
04:BC84  16   8   INX
04:BC85  16   8   INY
04:BC86  16   8   INY
04:BC87  16   8   DEC $0002
04:BC8A  16   8   BNE $04:BC7E
04:BC8C  16   8   PLD
04:BC8D  16   8   SEP #$20
04:BC8F   8   8   INC $00A1         ; Request publication once after copying. This operation does not change the live color-math mode.
04:BC92   8   8   PLB
04:BC93   8   8   PLP
```

### 03:8F85

Player record on a fork with X=$09D8 and count zero. This packs the actor without a hardware response.

```asm
; Source    M   X   Instruction       Interpretation
03:8F85   8  16   LDA $11,X
03:8F87   8  16   AND #$C0
03:8F89   8  16   STA $6226,Y       ; Attribute $62 splits into $40 here and $22 at offset four.
03:8F8C   8  16   LDA $11,X
03:8F8E   8  16   AND #$3F
03:8F90   8  16   STA $6224,Y
03:8F93   8  16   LDA $18,X
03:8F95   8  16   STA $6225,Y
03:8F98   8  16   REP #$20
03:8F9A  16  16   LDA $05,X
03:8F9C  16  16   STA $6220,Y       ; The t919 record contains X=1668. The t920 record already contains X=1670.
03:8F9F  16  16   LDA $08,X
03:8FA1  16  16   STA $6222,Y
03:8FA4  16  16   PHX
03:8FA5  16  16   LDA $16,X
03:8FA7  16  16   AND #$00FF
03:8FAA  16  16   STA $14
03:8FAC  16  16   ASL A
03:8FAD  16  16   CLC
03:8FAE  16  16   ADC $14
03:8FB0  16  16   TAX
03:8FB1  16  16   LDA $0D8000,X     ; Group zero selects $0D:8231.
03:8FB5  16  16   STA $1C
03:8FB7  16  16   LDA $0D8002,X
03:8FBB  16  16   STA $1E
03:8FBD  16  16   PLX
03:8FBE  16  16   PHY
03:8FBF  16  16   LDA $17,X
03:8FC1  16  16   AND #$007F        ; Read the pose byte, not the animation marker at +$0F.
03:8FC4  16  16   STA $14
03:8FC6  16  16   ASL A
03:8FC7  16  16   CLC
03:8FC8  16  16   ADC $14
03:8FCA  16  16   TAY
03:8FCB  16  16   LDA [$1C],Y       ; t919 uses pose $0C. t920 uses pose $16. Read each long pointer in overlapping words.
03:8FCD  16  16   STA $18
03:8FCF  16  16   INY
03:8FD0  16  16   LDA [$1C],Y
03:8FD2  16  16   STA $19
03:8FD4  16  16   PLY
03:8FD5  16  16   LDA $18
03:8FD7  16  16   STA $6227,Y       ; The two submitted assembly addresses are $0D:BAA2 and $0D:BBD4.
03:8FDA  16  16   LDA $19
03:8FDC  16  16   STA $6228,Y
03:8FDF  16  16   SEP #$20
03:8FE1   8  16   RTS               ; Return M8/X16. Display acceptance requires the Cx4 and subsequent transfer.
```

## Sources

- `docs/parity/native-code/x3/x3-event-07.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-event-dispatch.md`
- `docs/parity/native-code/x3/x3-proximity.md`
- `docs/parity/native-code/x3/x3-shared-39b89f.md`
- `docs/parity/native-code/x3/x3-shared-009b44.md`
- `docs/parity/native-code/x3/x3-boss-door.md`
- `docs/parity/native-code/x3/x3-map-animation.md`
- `docs/parity/native-code/x3/x3-shared-00dd55.md`
- `docs/parity/native-code/x3/x3-shared-0085c5.md`
- `docs/parity/native-code/x1/x1-event-04.md`
- `docs/parity/native-sprite-assemblies/README.md`
- `tools/parity/test_native_event_handlers.py`
- `tools/parity/test_x3_water_math.py`
- `XSharp/Engine/Entities/Logical/ForegroundBlend.cs`
- `XSharp/Engine/Entities/Triggers/ForegroundBlendTrigger.cs`
- `XSharp/Engine/SnesColorComposition.cs`
- `XSharp/Engine/BaseEngine.cs`
- `XSharp.Tests/ForegroundBlendTests.cs`
- `XSharp.LevelSandbox/Assets/Levels/X3/04.xlevel`

## Open questions

- Regression. Run tools/parity/test_x3_foreground_band.py. The CP0 fixture sets the controller map, waits through READY, copies the interrupt code and initializes the PPU shadows. It supplies free output queues, one visit counter and a completed object worker per pass. There is no interrupt between gameplay visits. Hold Right except for Left at t453..525. Hold Dash from t82,135,217,281 and Jump from t85,137,219,283 through t114,168,248,308 respectively. Pulse Shot every eight visits from t600.
- Lower approach. After the earlier hit the player has eight HP. At t334 the player is at (1025 + 65/256,1919) and camera (897,1792). The screen is still unmodified. At t335 the four shadows change once. By t916 the player is at (1664 + 41/256,2191) and the camera at (1536,2048). Neither a local Y interval nor standing at the original marker is required to keep the effect.
- Overlap projection. Starting from the t919 CPU record and palette, use BG1 world (1536+u,2048+v+1) with resource $10 and the player submission with source $2D:A4A0. X faces right. X parts five and nine use the reflected local X and unshifted screen Y. Opaque sub pixels give RGB5 floor((main+sub)/2) per channel. At screen (131,137), $7EB9, index $76 plus OBJ $99 gives $0905 and $40C4 yielding $24E4. At (135,131), $7EA9, $72 plus $99 yields $2D28. At (138,130), $7EA8, $78 plus $97 yields $49A3. At (128,142), $7EB9, $71 has no player contribution and stays $1D8B with zero fixed color. Without color math, the first three high BG1 samples alone would be $0905, $1DAC and $1947.
- Timing limit. The t920 game step has already advanced to pose $16 and requests $2D:CD00. The t921 step updates the palette. The isolated CPU calculation uses t919, with no Cx4 execution, PPU or competing OBJ. Use an independent capture for actual winning pixels and the relation between gameplay and video. Do not infer that a later frame has the same inputs.
- Upper control. Start again, admit #6 at camera (896,1792), then skip the climb. Admit #34/#35 at (1760,512) and supply player (1991,623), camera (1792,512), full HP and Right. Door #34 starts restricting the ordinary pass at t24. X crosses 2031 + 220/256 to 2032 + 80/256 at t140. The effect is still active through t326. The release path runs after the door clears the gate at t327. These visit numbers are local to the prepared doorway.
- Cross-title control. X1 stage 02 uses separate ID $04 crossings. Its $81:FA66 also selects $13/$10/$02/$4B. $81:FA7D restores $17 on main, where this X3 marker leaves $13. No common X2 gate is established by this comparison.
- XSharp. ForegroundBlend.Composite implements the five-bit channel average and transparent-object bypass. BaseEngine selects DrawBlendedLayers(false,false,true) when the active ForegroundBlend has BlendUpperBackground=false and both actors and upper foreground are enabled. ForegroundBlendTrigger responds to crossings. In this checkout X3/04 retains native #6 but lacks a corresponding foreground blend entity in entities/entities.json. Compare later engine changes against both the missed allocation and door hold. A pure horizontal range check would lose the admission delay and change early during the restricted sweep.
