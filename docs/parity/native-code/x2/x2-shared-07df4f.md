# X2 — Strike Chain on the Counter Hunter I wall and both carrier mounts

X2 USA, $07:DF4F at headerless file offset $03DF4F. The stage 09 type 3 marker 75 is a candidate for field report B51. Among 32 direct Barite Lasers in 13 streams it is the only right-facing one with two higher, mount-requesting $2C markers to its right inside the same 256 by 224 span. The hook can hit the wall laser before or during a pull. A regular hit takes its four HP in one pass. A charged shot needs four separate overlaps.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Receiver direct page | +$0B | 1 | Bit seven distinguishes the attached child. Bit six supplies facing. | `07:DF0E`, `07:DF38`, `07:DF61` |
| Receiver direct page | +$27 | 1 | The body and both mounts start with four HP. | `07:DF08` |
| Receiver direct page | +$28 | 1 | The common initializer selects response row three. | `00:DA28` |
| Strike Chain direct page | +$02 | 1 | Terrain latch chooses phase six after weapon and actor contacts. | `01:9940`, `01:A7B4` |
| Strike Chain direct page | +$2B | 1 | Horizontal contact flags from the last step. | `01:992E`, `01:A7A2` |
| Strike Chain direct page | +$2D | 1 | The observed wall reports $3B. | `01:9934`, `01:A7A8` |
| Low WRAM | $09DD | 2 | Player X receives a four or six pixel signed displacement. | `01:99B7`, `01:A824` |
| Low WRAM | $09E0 | 2 | Player Y receives hook Y minus the signed vertical gun offset. | `01:99D5`, `01:A842` |
| Low WRAM | $1F44 | 1 | Gun pose index eight stays constant without another player update. | `08:B78D`, `01:99BC`, `01:A829` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `08:98DA` | `E7 B6` | `08` | `08:B6E7` | `08:98D9` | Falling activation. |
| `07:DF1D` | `90 C6 08` | encoded | `08:C690` | `07:DF1C` | Mounted setup. |
| `07:DF21` | `E3 D9 00` | encoded | `00:D9E3` | `07:DF20` | Horizontal step. |
| `07:DF25` | `5E CD 08` | encoded | `08:CD5E` | `07:DF24` | Terrain probes. |
| `07:DF35` | `93 E0` | `07` | `07:E093` | `07:DF34` | Attachment sequence. |
| `07:DF43` | `4B DB 00` | encoded | `00:DB4B` | `07:DF42` | Wall retirement. |
| `07:DF50` | `9A D7 08` | encoded | `08:D79A` | `07:DF4F` | Weapon scan. |
| `07:DF58` | `F0 E0 08` | encoded | `08:E0F0` | `07:DF57` | Defeat effects. |
| `07:DF5E` | `F5 DF 08` | encoded | `08:DFF5` | `07:DF5D` | Receiver drop. |
| `07:DF66` | `5C DB 00` | encoded | `00:DB5C` | `07:DF65` | Child retirement. |
| `07:DF6E` | `5E CD 08` | encoded | `08:CD5E` | `07:DF6D` | Terrain refresh. |
| `07:DF72` | `52 D7 08` | encoded | `08:D752` | `07:DF71` | Player contact. |
| `07:DF76` | `59 D8 00` | encoded | `00:D859` | `07:DF75` | Submission. |
| `01:9945` | `90 C6 08` | encoded | `08:C690` | `01:9944` | Regular pull animation. |
| `01:A7B9` | `90 C6 08` | encoded | `08:C690` | `01:A7B8` | Charged pull animation. |
| `01:9991` | `47 9B` | `01` | `01:9B47` | `01:9990` | Regular gun comparison. |
| `01:9996` | `91 9B` | `01` | `01:9B91` | `01:9995` | Regular pull checks. |
| `01:A7FE` | `47 9B` | `01` | `01:9B47` | `01:A7FD` | Charged gun comparison. |
| `01:A803` | `91 9B` | `01` | `01:9B91` | `01:A802` | Charged pull checks. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 08:98CD

D at the player. Supply a pending charged request or a fresh Shot edge.

```asm
; Source    M   X   Instruction       Interpretation
08:98CD   8   8   LDA $59           ; Read the pending request.
08:98CF   8   8   BNE $08:98D7      ; A nonzero request can skip the edge check.
08:98D1   8   8   LDA $3B
08:98D3   8   8   BIT #$40          ; The ordinary shot needs bit six.
08:98D5   8   8   BEQ $08:98DC
08:98D7   8   8   LDA #$04          ; Use the falling pose base.
08:98D9   8   8   JSR $B6E7         ; Set the pose scratch and let the weapon allocator install the ID.
```

### 08:B781

After the pose helper. X still names the weapon.

```asm
; Source    M   X   Instruction       Interpretation
08:B781   8  16   LDA $0F           ; Read the low pose nibble after the call.
08:B783   8  16   AND #$0F
08:B785   8  16   CLC
08:B786   8  16   ADC $0000
08:B789   8  16   ASL A             ; In these trials the byte index becomes eight. The offsets are 25 horizontally and minus eight vertically.
08:B78A   8  16   STA $003C,X       ; Save the pose for initial placement.
08:B78D   8  16   STA $1F44         ; Publish the pose used on return and pull.
```

### 00:DA22

Common enemy setup with byte registers.

```asm
; Source    M   X   Instruction       Interpretation
00:DA22   8   8   LDA #$02
00:DA24   8   8   STA $01           ; Select active processing.
00:DA26   8   8   LDA #$03
00:DA28   8   8   STA $28           ; Response row three survives wall and mounted setup.
```

### 07:DEFD

After selecting signed wall-search speed. Receive a word shape pointer, then install body stats.

```asm
; Source    M   X   Instruction       Interpretation
07:DEFD  16   8   STA $1A           ; The right-facing laser moves left toward the wall.
07:DEFF  16   8   LDA #$CD8A        ; Both mount sources and the wall use the same receiver shape.
07:DF02  16   8   STA $20
07:DF04  16   8   SEP #$20
07:DF06   8   8   LDA #$04
07:DF08   8   8   STA $27           ; Store four HP separately from the contact value two at +$26.
07:DF0A   8   8   LDA #$02
07:DF0C   8   8   STA $26
07:DF0E   8   8   LDA $0B
07:DF10   8   8   BPL $07:DF20      ; The direct marker with source $41 continues into wall search.
07:DF12   8   8   LDA #$02
07:DF14   8   8   STA $01
07:DF16   8   8   LDA #$0A
07:DF18   8   8   STA $02           ; Sources $80 and $C0 enter carrier tracking.
07:DF1A   8   8   LDA #$02
07:DF1C   8   8   JML $08C690       ; Use sequence two for the mounted child.
```

### 07:DF20

Wall search. The first active receiver at marker 75 is at X=1831.

```asm
; Source    M   X   Instruction       Interpretation
07:DF20   8   8   JSL $00D9E3       ; Advance toward the wall.
07:DF24   8   8   JSL $08CD5E       ; Refresh contacts at the new position.
07:DF28   8   8   LDA $2B
07:DF2A   8   8   BIT #$03
07:DF2C   8   8   BEQ $07:DF37      ; Wait for a horizontal bit.
07:DF2E   8   8   LDA #$02
07:DF30   8   8   STA $01
07:DF32   8   8   STZ $02
07:DF34   8   8   JSR $E093         ; Source bit zero selects fixed height.
07:DF37   8   8   RTL
```

### 07:DF38

Retirement entry. Mounted defeat bypasses the placement pointer.

```asm
; Source    M   X   Instruction       Interpretation
07:DF38   8   8   LDA $0B
07:DF3A   8   8   BMI $07:DF46      ; The child uses parent validation in its phase.
07:DF3C   8   8   JSL $00D813
07:DF40   8   8   BCC $07:DF46      ; The controlled wall remains inside the camera window.
07:DF42   8   8   JML $00DB4B       ; A defeated direct marker also arrives here.
```

### 07:DF46

After phase execution, with D on the laser and DBR $06.

```asm
; Source    M   X   Instruction       Interpretation
07:DF46   8   8   LDX $02
07:DF48   8   8   JSR ($DF79,X)     ; Dispatch the phase selected by the even byte offset in X.
07:DF4B   8   8   LDA $34
07:DF4D   8   8   STA $11           ; Restore cached attributes before the weapon test.
07:DF4F   8   8   JSL $08D79A       ; Scan weapons. Both mounts and the wall read row three.
07:DF53   8   8   BEQ $07:DF6D      ; Zero means no health response.
07:DF55   8   8   BPL $07:DF69      ; Positive feedback masks display attributes but permits another overlap next visit.
07:DF57   8   8   JSL $08E0F0       ; Negative schedules the defeat effects.
07:DF5B   8   8   LDA #$02
07:DF5D   8   8   JSL $08DFF5       ; The receiver requests drop class two independently of the charged hook request.
07:DF61   8   8   LDA $0B
07:DF63   8   8   BPL $07:DF42      ; Wall source $41 clears the linked placement status.
07:DF65   8   8   JML $00DB5C       ; Sources $80 and $C0 retain their parent slots when defeated.
```

### 07:DF69

Positive or zero return to the ordinary tail.

```asm
; Source    M   X   Instruction       Interpretation
07:DF69   8   8   LDA #$0E
07:DF6B   8   8   TRB $11           ; Mask bits one through three. This does not set the +$30 damage gate.
07:DF6D   8   8   JSL $08CD5E       ; Maintain terrain contacts.
07:DF71   8   8   JSL $08D752       ; Check the player.
07:DF75   8   8   JML $00D859       ; Attempt submission.
```

### 01:992E

Regular extension. Compare the retained side material before spending another movement tick.

```asm
; Source    M   X   Instruction       Interpretation
01:992E   8   8   LDA $2B           ; Read the last terrain flags.
01:9930   8   8   BIT #$03
01:9932   8   8   BEQ $01:9949      ; Only a side contact can latch.
01:9934   8   8   LDA $2D
01:9936   8   8   CMP #$39
01:9938   8   8   BEQ $01:9949      ; Exclude $39.
01:993A   8   8   CMP #$3A
01:993C   8   8   BEQ $01:9949      ; Exclude $3A.
01:993E   8   8   LDA #$06
01:9940   8   8   STA $02           ; Store phase six. The observed $3B wall is eligible.
01:9942   8   8   LDA #$02
01:9944   8   8   JSL $08C690       ; Install the pull pose.
01:9948   8   8   RTS
```

### 01:A7A2

Charged extension. Compare the retained side material before spending another movement tick.

```asm
; Source    M   X   Instruction       Interpretation
01:A7A2   8   8   LDA $2B           ; Read the last terrain flags.
01:A7A4   8   8   BIT #$03
01:A7A6   8   8   BEQ $01:A7BD      ; Only a side contact can latch.
01:A7A8   8   8   LDA $2D
01:A7AA   8   8   CMP #$39
01:A7AC   8   8   BEQ $01:A7BD      ; Exclude $39.
01:A7AE   8   8   CMP #$3A
01:A7B0   8   8   BEQ $01:A7BD      ; Exclude $3A.
01:A7B2   8   8   LDA #$06
01:A7B4   8   8   STA $02           ; Store phase six. The observed $3B wall is eligible.
01:A7B6   8   8   LDA #$09
01:A7B8   8   8   JSL $08C690       ; Install the pull pose.
01:A7BC   8   8   RTS
```

### 01:9990

Regular pull. A crossing or a distance or player-side rejection requests cleanup.

```asm
; Source    M   X   Instruction       Interpretation
01:9990   8   8   JSR $9B47         ; Recompute the gun and compare it to the anchor.
01:9993   8   8   BNE $01:999A
01:9995   8   8   JSR $9B91         ; Check distance and player contacts next.
01:9998   8   8   BEQ $01:99A5      ; Continue only on zero.
01:999A   8   8   LDA #$0A
01:999C   8   8   STA $01           ; Request cleanup.
01:999E   8   8   STZ $09F4         ; Clear both bytes of player vertical speed.
01:99A1   8   8   STZ $09F5
01:99A4   8   8   RTS
```

### 01:99A5

Regular leftward displacement.

```asm
; Source    M   X   Instruction       Interpretation
01:99A5   8   8   REP #$21          ; Widen A and clear carry.
01:99A7  16   8   LDA $1A
01:99A9  16   8   BPL $01:99B0      ; A nonnegative high byte has a separate zero-extension path.
01:99AB  16   8   ORA #$00FF        ; Fill the low byte before exchanging halves.
01:99AE  16   8   BRA $01:99B3
```

### 01:99B3

Regular pull with the fall offset retained throughout the scan slice.

```asm
; Source    M   X   Instruction       Interpretation
01:99B3  16   8   XBA               ; Exchange bytes to sign-extend the whole-pixel step.
01:99B4  16   8   ADC $09DD
01:99B7  16   8   STA $09DD         ; Write player X. The regular path subtracts four, the charged path six.
01:99BA  16   8   SEP #$20
01:99BC   8   8   LDX $1F44         ; Pose index eight is retained.
01:99BF   8   8   STZ $0003
01:99C2   8   8   LDA $B5F7,X
01:99C5   8   8   STA $0002
01:99C8   8   8   BPL $01:99CD      ; The vertical offset is negative.
01:99CA   8   8   DEC $0003
01:99CD   8   8   REP #$20
01:99CF  16   8   LDA $08
01:99D1  16   8   SEC
01:99D2  16   8   SBC $0002
01:99D5  16   8   STA $09E0         ; Align the player to hook Y plus eight.
01:99D8  16   8   SEP #$20
01:99DA   8   8   RTS
```

### 01:A7FD

Charged pull. A crossing or a distance or player-side rejection requests cleanup.

```asm
; Source    M   X   Instruction       Interpretation
01:A7FD   8   8   JSR $9B47         ; Recompute the gun and compare it to the anchor.
01:A800   8   8   BNE $01:A807
01:A802   8   8   JSR $9B91         ; Check distance and player contacts next.
01:A805   8   8   BEQ $01:A812      ; Continue only on zero.
01:A807   8   8   LDA #$0A
01:A809   8   8   STA $01           ; Request cleanup.
01:A80B   8   8   STZ $09F4         ; Clear both bytes of player vertical speed.
01:A80E   8   8   STZ $09F5
01:A811   8   8   RTS
```

### 01:A812

Charged leftward displacement.

```asm
; Source    M   X   Instruction       Interpretation
01:A812   8   8   REP #$21          ; Widen A and clear carry.
01:A814  16   8   LDA $1A
01:A816  16   8   BPL $01:A81D      ; A nonnegative high byte has a separate zero-extension path.
01:A818  16   8   ORA #$00FF        ; Fill the low byte before exchanging halves.
01:A81B  16   8   BRA $01:A820
```

### 01:A820

Charged pull with the fall offset retained throughout the scan slice.

```asm
; Source    M   X   Instruction       Interpretation
01:A820  16   8   XBA               ; Exchange bytes to sign-extend the whole-pixel step.
01:A821  16   8   ADC $09DD
01:A824  16   8   STA $09DD         ; Write player X. The regular path subtracts four, the charged path six.
01:A827  16   8   SEP #$20
01:A829   8   8   LDX $1F44         ; Pose index eight is retained.
01:A82C   8   8   STZ $0003
01:A82F   8   8   LDA $B5F7,X
01:A832   8   8   STA $0002
01:A835   8   8   BPL $01:A83A      ; The vertical offset is negative.
01:A837   8   8   DEC $0003
01:A83A   8   8   REP #$20
01:A83C  16   8   LDA $08
01:A83E  16   8   SEC
01:A83F  16   8   SBC $0002
01:A842  16   8   STA $09E0         ; Align the player to hook Y plus eight.
01:A845  16   8   SEP #$20
01:A847   8   8   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-actor-barite-laser.md`
- `docs/parity/native-code/x2/x2-actor-refleczer.md`
- `docs/parity/native-code/x2/x2-strike-chain.md`
- `docs/parity/native-code/x2/x2-shared-01a874.md`
- `docs/parity/native-code/x2/x2-service-019bcf.md`
- `docs/parity/native-code/x2/x2-shared-0898cd.md`
- `docs/parity/native-placements/x2.md`
- `tools/parity/test_x2_solar_flight.py`
- `tools/parity/test_x2_solar_chain.py`
- `XSharp/Engine/Entities/Weapons/X2StrikeChainWeapon.cs`
- `XSharpShared/Engine/Players/X2/X2StrikeChainControl.cs`
- `XSharp/Engine/Entities/Enemies/Enemy.cs`
- `XSharp.Enemies.Common/ContentEnemy.cs`
- `XSharp.Enemies.Common/Native/OriginalAnimatedEnemy.cs`
- `XSharp.Enemies.X2/Enemies/Functional/BariteLaser.cs`
- `tools/parity/test_x2_strike_receivers.py`

## Open questions

- The fixture loads the stage foreground, places type 3 markers and runs four preparatory object passes in stages 06 and 09, five in 02 and sixteen in 08. Supply a falling player with Shot held and an edge for ordinary or request four for charged. The fall branch at $08:98CD writes pose base four before allocation. Age zero is the first $00:CEAB..CF10 pass after this request. The camera is fixed. The player can be displaced by the original object code. No intervening player physics, event admission, screen updates, scene services or late effect scans. The controls isolate collisions and leave a full playthrough unverified.
- Stage 09. Camera (1792,1120), player (1888,1318), admission order 75, 74, 84 and 78. The wall record starts at (1832,1312). The elevated carrier records at (1848,1200) and (1960,1168) request inward-facing lasers. After four passes the two child positions are (1862,1199) and (1946,1167). The unarmed carrier is at (1912,1295). The mounts move with their carriers. The setup supplies plausible relative positions. The text report alone cannot verify the exact screenshot, colors, supporting platform or original camera.
- Marker 75. The regular tip at X=1847 kills on age seven. Phase two resumes without moving until the next pass. Phase six starts on age 13 with tip X=1831. Ages 14–22 pull the player from X=1888 to 1852. The charged tip X values at ages 15–18 are 1845, 1839, 1836 and 1836. The first three hits leave 3, 2 and 1 HP. Phase six starts on 17. The last hit preserves that phase and the first pull runs on 18. Five pulls leave X=1858. Each shot requests cleanup on age 23 and clears on 24.
- With only marker 75 and the player starting at X=1923, the ordinary tip kills at X=1846 on age 16. It reverses at X=1838 on 19 and crosses the gun at X=1902 on 35. Enemy contact alone does not guarantee a terrain latch.
- Separate controls on 74 and 84 place the player 88 pixels from the carrier and six below, facing the mount. Normal kills on age 12. Charged hits four times at ages 17–20. Each parent stays active after the child retires. Stage 06 marker 14 is another wall candidate, Refleczer. It has five HP, dies on one ordinary overlap and takes five consecutive charged contacts, including two during pull.
- Source comparison with XSharp master 999a448e642383ac27becbd99b747a622864db12 for docs/parity/cloud-reviews/field-reports-2026-12-27.md B51. X2StrikeChainControl distinguishes lethal selector six from ordinary damage selector eight. The receiver values matter for both damage and continuing motion. See the $08:DB02 comparison. No managed encounter has been run here.
