# X3 — Worm Seeker-R head, trail and paired shots

X3 USA SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. The only direct type 3 ID $27 placement is stage $08 event #49, subtype zero at (2768,880), between doors #43 and #50. The seven-byte record at $3C:EE02 in stream $3C:EC8D agrees with events/native.json in 08.xlevel. The catalog identifies Worm Seeker-R. The reviewed X3 registries have no explicit $27 entry. The head keeps 64 HP while a distinct byte receives 32. It generates a trail every movement update. Up to five separately allocated segments read the trail and share the head pointer. Paired bouncing shots use a different slot pool. A port needs separate path, trail and defeat clocks, plus the room load and player gates.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Worm Seeker-R direct page | +$00 | 1 | Occupancy. A cleared slot skips post-action work. | `39:9367`, `39:9579` |
| Worm Seeker-R direct page | +$01 | 1 | Even mode. Setup 0, active 2, defeat 4, reentry 6 or 8 and HP check $0A. | `39:9227`, `39:92BC`, `39:933F`, `39:939A` |
| Worm Seeker-R direct page | +$02 | 1 | Even setup or active offset. During defeat the room service takes ownership. | `39:9239`, `39:92FE`, `39:9362`, `39:93E6`, `39:9404`, `39:9549` |
| Worm Seeker-R direct page | +$03 | 1 | Launch mask staged here, copied to the shot and cleared. Later a defeat substep. | `39:939E`, `39:975C`, `39:9766`, `39:9770`, `39:9777` |
| Worm Seeker-R direct page | +$05 | 2 | Integer X. Winding preserves the high byte. | `39:9290`, `39:95B3`, `39:9630` |
| Worm Seeker-R direct page | +$08 | 2 | Integer Y. Restore a page on winding and replay, overwrite only the low byte on vertical runs. | `39:9299`, `39:9493`, `39:95AB`, `39:95BC`, `39:960D`, `39:9628` |
| Worm Seeker-R direct page | +$0B | 1 | Zero identifies the placed head for the flash and player HP checks. Followers and the defeat service use 1. | `39:9356`, `39:94DC`, `39:96E9` |
| Worm Seeker-R direct page | +$0E | 1 | Submission status. The dispatcher clears bit 7. $02:D636 can write $81 or zero. Both collision services gate on this field. | `80:DD1E`, `39:9824`, `39:9374`, `39:937C` |
| Worm Seeker-R direct page | +$11 | 1 | Attributes. Turns replace bits 6 and 7. Feedback clears bits 1 through 3. | `39:9354`, `39:938D`, `39:968F`, `39:9694`, `39:97C8` |
| Worm Seeker-R direct page | +$12 | 1 | Submission selector 4 on the head and 6 on links. | `39:92CE`, `39:9300` |
| Worm Seeker-R direct page | +$20 | 2 | Bank $06 pointer to two five-byte collision records. Head and links have different vertical extents. | `39:92A2`, `39:9316` |
| Worm Seeker-R direct page | +$26 | 1 | Contact damage 4 from the ID $27 row via $02:E15C. | `39:9270`, `39:92F8`, `39:937C` |
| Worm Seeker-R direct page | +$27 | 1 | Slot HP starts at $40. $04:CB74 masks bit 7 and $04:CF3D subtracts direct damage. The head writes a separate right-shifted copy. | `39:9270`, `39:9274`, `39:9277`, `39:9349`, `39:9374` |
| Worm Seeker-R direct page | +$28 | 1 | Receiver. $06:E4A5 plus the word indexed by twice the receiver selects $06:E68D for $21 or $06:E9F7 for $22. The first three head columns deal 3, 5 and 30. All 38 segment entries are zero or $80. The $80 handler at $04:CFEC changes weapon mode without subtracting segment HP. | `39:9283`, `39:9285`, `39:9304`, `39:9374` |
| Worm Seeker-R direct page | +$2F | 1 | Head and links clear the column $12 exclusion flag. | `39:92CA`, `39:931E` |
| Worm Seeker-R direct page | +$30 | 1 | Weapon scan inhibition set by $04:D8D5 for a fallen player and cleared in the surviving mode $0A path. | `39:934D`, `39:935E`, `39:9374` |
| Worm Seeker-R direct page | +$31 | 2 | Relative table base $F2E1 for actors and shots. $04:BCB3 loads DB $05 and $04:BCCF uses (+$31),Y. | `39:92A7`, `39:9311`, `07:FE9D` |
| Worm Seeker-R direct page | +$34 | 2 | Winding phase modulo 384 or vertical index. On defeat only the low byte is cleared and reused as the progress signal. High byte becomes a shared delay. | `39:92AE`, `39:93A0`, `39:9426`, `39:94F7`, `39:9572`, `39:9589`, `39:9601` |
| Worm Seeker-R direct page | +$36 | 1 | Head offset 0 or $B0. Followers cache the prior upper X nibble here. | `39:92D6`, `39:931C`, `39:949B`, `39:95BA`, `39:97BC` |
| Worm Seeker-R direct page | +$37 | 1 | Hit feedback countdown loaded with $60. Head uses $02:DF64 on later updates. | `39:92C2`, `39:935A`, `39:9389` |
| Worm Seeker-R direct page | +$38 | 1 | Cached attributes used during active control and copied to shots. | `39:9281`, `39:9308`, `39:9352`, `39:977C` |
| Worm Seeker-R direct page | +$39 | 2 | Head writer or follower reader index for 288 entries. Low byte also serves as a 60, 30 or 40 count during setup and defeat. | `39:9256`, `39:92AC`, `39:94E0`, `39:9545`, `39:95D6`, `39:962A`, `39:964C` |
| Worm Seeker-R direct page | +$3B | 1 | Ordinal zero at head, then 1 through 5. Reused as an even defeat offset. | `39:92D8`, `39:9320`, `39:94C1`, `39:9667`, `39:97DF` |
| Worm Seeker-R direct page | +$3C | 2 | Head direct page propagated unchanged from predecessor to successor. | `39:92AA`, `39:952F`, `39:9570`, `39:9638`, `39:96F8` |
| Worm Seeker-R direct page | +$3E | 2 | First-link latch tested as a word and incremented as a byte. Followers test predecessor low byte then clear the word after attempting allocation. | `39:92B0`, `39:9654`, `39:9672`, `39:96B9`, `39:96C7` |
| New follower at X | +$3E | 2 | Immediate predecessor direct page captured from D at creation. | `39:96FD`, `39:96FE` |
| WRAM bank $7F | $CD90 | 288 | Circular X trail. Each follower starts at entry zero. | `39:95DA`, `39:962C`, `39:9703` |
| WRAM bank $7F | $CEB0 | 288 | Circular Y trail aligned with X. | `39:95E0`, `39:9632`, `39:970A` |
| WRAM bank $7F | $CFFC | 1 | One-time half-HP mirror written during head setup. | `39:9277` |
| WRAM bank $7F | $CFFD | 1 | Winding half-rate toggle. Vertical steps preserve this byte. | `39:92C6`, `39:9580`, `39:95A1`, `39:972B` |
| WRAM bank $7F | $CFFE | 1 | Turn index 0 through 15. Vertical transitions seed 0, 4, 8 or 12. | `39:92D2`, `39:9415`, `39:941D`, `39:949F`, `39:94B8`, `39:9677`, `39:96A6`, `39:97A2` |
| WRAM bank $7F | $CFFF | 1 | Saved high Y byte shared by head and segments. | `39:92B6`, `39:95A7`, `39:9624` |
| ID $11 projectile direct page | +$03 | 1 | Launch mask. Bit 0 determines horizontal sign. Both normal firing routes have Y below $67 and set bit 1. Its later use is unconfirmed. | `39:9774`, `07:FE83`, `07:FE85` |
| ID $11 projectile direct page | +$0B | 2 | Subtype 0 or 1 from Y. First vertical response tests a word including the next byte. | `39:9759`, `07:FF36` |
| ID $11 projectile direct page | +$1A | 2 | Signed horizontal speed in 1/256 pixel units. | `07:FE93`, `07:FF57` |
| ID $11 projectile direct page | +$1C | 2 | Signed upward speed. Negated on bit 2 and conditionally reduced with two logical shifts. | `07:FE98`, `07:FF2A`, `07:FF47` |
| ID $11 projectile direct page | +$1E | 1 | Vertical acceleration byte $40 subtracted before motion. | `07:FEA8`, `07:FEEA` |
| ID $11 projectile direct page | +$2B | 1 | Terrain flags. Either low bit selects horizontal reversal unless bit 2 selects vertical handling. | `07:FF16`, `07:FF18`, `07:FF1C`, `07:FF4B` |
| ID $11 projectile direct page | +$36 | 1 | Starts at 8. The first response can use the subtype word. At zero request removal. | `07:FEAC`, `07:FF2C`, `07:FF5B` |
| ID $11 projectile direct page | +$3E | 2 | Firing actor pointer. Flight checks occupancy and mode 4 after moving. | `39:978E`, `07:FEF0`, `07:FEF2`, `07:FEF7` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:FA7D` | `CA FB` | `80` | `80:FBCA` | `80:DD24` | Type 3 ID $27 at offset $4E in the word table at $80:FA2F. |
| `80:FBCB` | `25 92 39` | encoded | `39:9225` | `80:FBCA` | Worm Seeker-R controller for both event and linked segments. |
| `39:922D` | `39 92` | `39` | `39:9239` | `39:9229` | Even offset $00 selects initialization. |
| `39:922F` | `52 93` | `39` | `39:9352` | `39:9229` | Even offset $02 selects active control. |
| `39:9231` | `C1 94` | `39` | `39:94C1` | `39:9229` | Even offset $04 selects defeat. |
| `39:9233` | `3D 93` | `39` | `39:933D` | `39:9229` | Even offset $06 selects active reset A. |
| `39:9235` | `43 93` | `39` | `39:9343` | `39:9229` | Even offset $08 selects active reset B. |
| `39:9237` | `49 93` | `39` | `39:9349` | `39:9229` | Even offset $0A selects the HP test and scan reset. |
| `39:923F` | `47 92` | `39` | `39:9247` | `39:923B` | Even offset $00 selects the room request. |
| `39:9241` | `59 92` | `39` | `39:9259` | `39:923B` | Even offset $02 selects the countdown. |
| `39:9243` | `6B 92` | `39` | `39:926B` | `39:923B` | Even offset $04 selects the load gate and head setup. |
| `39:9245` | `F8 92` | `39` | `39:92F8` | `39:923B` | Even offset $06 selects segment setup. |
| `39:93A5` | `AF 93` | `39` | `39:93AF` | `39:9364` | Even offset $00 selects winding. |
| `39:93A7` | `2B 94` | `39` | `39:942B` | `39:9364` | Even offset $02 selects decreasing vertical index. |
| `39:93A9` | `68 94` | `39` | `39:9468` | `39:9364` | Even offset $04 selects increasing vertical index. |
| `39:93AB` | `2D 95` | `39` | `39:952D` | `39:9364` | Even offset $06 selects trail replay. |
| `39:93AD` | `4C 95` | `39` | `39:954C` | `39:9364` | Even offset $08 selects segment removal. |
| `39:94C7` | `CD 94` | `39` | `39:94CD` | `39:94C3` | Even offset $00 selects the delay. |
| `39:94C9` | `EB 94` | `39` | `39:94EB` | `39:94C3` | Even offset $02 selects room defeat processing. |
| `39:94CB` | `23 95` | `39` | `39:9523` | `39:94C3` | Even offset $04 selects release and removal. |
| `80:F8FA` | `8E F9` | `80` | `80:F98E` | `80:DCBD` | Projectile $11 in word table $80:F8D8. |
| `80:F98F` | `55 FE 07` | encoded | `07:FE55` | `80:F98E` | Shot entry for both subtypes. |
| `07:FE5B` | `67 FE` | `07` | `07:FE67` | `07:FE57` | Even offset $00 selects setup. |
| `07:FE5D` | `DE FE` | `07` | `07:FEDE` | `07:FE57` | Even offset $02 selects flight. |
| `07:FE5F` | `D1 FE` | `07` | `07:FED1` | `07:FE57` | Even offset $04 selects effect and removal. |
| `07:FE61` | `B9 FE` | `07` | `07:FEB9` | `07:FE57` | Even offset $06 selects response timer. |
| `07:FE63` | `C6 FE` | `07` | `07:FEC6` | `07:FE57` | Even offset $08 selects return to flight. |
| `07:FE65` | `CC FE` | `07` | `07:FECC` | `07:FE57` | Even offset $0A selects alternate response. |
| `39:9251` | `CA D1 04` | encoded | `04:D1CA` | `39:9250` | Request player wait. |
| `39:9267` | `DC B1 00` | encoded | `00:B1DC` | `39:9266` | Schedule the object load. |
| `39:9271` | `5C E1 02` | encoded | `02:E15C` | `39:9270` | Read actor descriptor in data bank $06. |
| `39:92E5` | `EF D1 04` | encoded | `04:D1EF` | `39:92E4` | Release player wait. |
| `39:935B` | `64 DF 02` | encoded | `02:DF64` | `39:935A` | Head feedback and receiver restoration. |
| `39:9375` | `74 CB 04` | encoded | `04:CB74` | `39:9374` | Check weapons against this actor. |
| `39:937D` | `31 CB 04` | encoded | `04:CB31` | `39:937C` | Player or vehicle contact. |
| `39:93DA` | `35 BE 04` | encoded | `04:BE35` | `39:93D9` | Advance the two-byte generator. |
| `39:94F4` | `C9 E1 3F` | encoded | `3F:E1C9` | `39:94F3` | Room defeat sequence. |
| `39:96CF` | `A7 D8 02` | encoded | `02:D8A7` | `39:96CE` | Find a free type 3 slot. |
| `39:9741` | `DE D8 02` | encoded | `02:D8DE` | `39:9740` | Find a free projectile slot. |
| `07:FEEB` | `C2 D7 02` | encoded | `02:D7C2` | `07:FEEA` | Integrate acceleration and movement. |
| `07:FF13` | `E6 C0 04` | encoded | `04:C0E6` | `07:FF12` | Refresh terrain flags. |
| `39:93B0` | `7E 95` | `39` | `39:957E` | `39:93AF` | Advance the winding path. |
| `39:93B3` | `77 96` | `39` | `39:9677` | `39:93B2` | Check turn threshold. |
| `39:942C` | `F4 95` | `39` | `39:95F4` | `39:942B` | Step vertically. |
| `39:953B` | `15 96` | `39` | `39:9615` | `39:953A` | Read a delayed sample. |
| `39:966E` | `CC 96` | `39` | `39:96CC` | `39:966D` | Create a later segment. |
| `39:9734` | `3E 97` | `39` | `39:973E` | `39:9733` | Try subtype zero. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DD10

Resolve the type 3 selector in the mirrored bank $80 dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:DD10   8   8   REP #$20
80:DD12  16   8   LDA $05
80:DD14  16   8   STA $22           ; Save integer X and Y at +$22 and +$24. Entry $DD1A skips this snapshot.
80:DD16  16   8   LDA $08
80:DD18  16   8   STA $24
80:DD1A  16   8   SEP #$20
80:DD1C   8   8   LDA #$80
80:DD1E   8   8   TRB $0E           ; Clear only submission bit 7.
80:DD20   8   8   LDA $0A
80:DD22   8   8   ASL A
80:DD23   8   8   TAX
80:DD24   8   8   JMP ($FA2F,X)     ; With byte indexes, twice ID $27 selects word $FA7D.
```

### 80:FBCA

Cross into bank $39.

```asm
; Source    M   X   Instruction       Interpretation
80:FBCA   8   8   JSL $399225       ; Long-call the controller, then return to the local dispatcher.
80:FBCE   8   8   RTS
```

### 39:9225

Dispatch the six outer modes.

```asm
; Source    M   X   Instruction       Interpretation
39:9225   8   8   SEP #$30          ; Force byte accumulator and indexes.
39:9227   8   8   LDX $01
39:9229   8   8   JSR ($922D,X)     ; Program bank $39 supplies the table and targets.
39:922C   8   8   RTL
```

### 39:9239

Select staged head setup or immediate follower setup.

```asm
; Source    M   X   Instruction       Interpretation
39:9239   8   8   LDX $02
39:923B   8   8   JSR ($923F,X)     ; The linked child creator seeds step $06.
39:923E   8   8   RTS
```

### 39:9247

Request the room wait and arm a 60-update count.

```asm
; Source    M   X   Instruction       Interpretation
39:9247   8   8   LDA #$01
39:9249   8   8   TSB $1F5F         ; Set bit 0 while preserving the other room flags.
39:924C   8   8   LDA #$02
39:924E   8   8   STA $02
39:9250   8   8   JSL $04D1CA       ; The player service gates its wait request on player status.
39:9254   8   8   LDA #$3C
39:9256   8   8   STA $39           ; Store 60 as a byte. First decrement on the following dispatch.
39:9258   8   8   RTS
```

### 39:9259

Issue the deferred load once.

```asm
; Source    M   X   Instruction       Interpretation
39:9259   8   8   DEC $39
39:925B   8   8   BNE $39:926A      ; Stay at step $02 until the count reaches zero.
39:925D   8   8   LDA #$03
39:925F   8   8   STA $1F18         ; Write selector 3.
39:9262   8   8   LDA #$04
39:9264   8   8   STA $02
39:9266   8   8   JSL $00B1DC       ; Step 4 is active when $00:B1E0 sets $0040 to $10 and schedules $B1FC.
39:926A   8   8   RTS
```

### 39:926B

Initialize the head once the load gate clears.

```asm
; Source    M   X   Instruction       Interpretation
39:926B   8   8   LDA $0040
39:926E   8   8   BNE $39:926A      ; Nonzero $0040 returns without another request.
39:9270   8   8   JSL $02E15C       ; $02:E15C reads five bytes at $06:E28E + 5 * ($27 - 1) = $06:E34C. Assembly $49, resource $4E, contact 4, HP 64 and receiver $21. Returns M8/X8.
39:9274   8   8   LDA $27
39:9276   8   8   LSR A
39:9277   8   8   STA $7FCFFC       ; Only the long mirror receives 32. The slot keeps 64 HP.
39:927B   8   8   JSL $02E13F       ; Apply the player-facing test before replacing the event position.
39:927F   8   8   LDA $11
39:9281   8   8   STA $38           ; Preserve attributes for hit feedback.
39:9283   8   8   LDA $28
39:9285   8   8   STA $1F57         ; Save the receiver for restoration at flash expiry.
39:9288   8   8   REP #$21          ; Clear carry and widen A.
39:928A  16   8   LDA #$00E0
39:928D  16   8   ADC $1E5D
39:9290  16   8   STA $05           ; X becomes camera left plus $E0.
39:9292  16   8   LDA #$0010
39:9295  16   8   CLC
39:9296  16   8   ADC $1E60
39:9299  16   8   STA $08           ; Y becomes camera top plus $10. Clear both speeds.
39:929B  16   8   STZ $1C
39:929D  16   8   STZ $1A
39:929F  16   8   LDA #$C1E6
39:92A2  16   8   STA $20           ; Centered radii 12 by 15 at $06:C1E6.
39:92A4  16   8   LDA #$F2E1
39:92A7  16   8   STA $31
39:92A9  16   8   TDC
39:92AA  16   8   STA $3C           ; Head link points to this direct page. Clear three words.
39:92AC  16   8   STZ $39
39:92AE  16   8   STZ $34
39:92B0  16   8   STZ $3E
39:92B2  16   8   SEP #$20
39:92B4   8   8   LDA $09
39:92B6   8   8   STA $7FCFFF       ; Keep the Y page in shared WRAM.
39:92BA   8   8   LDA #$02
39:92BC   8   8   STA $01           ; Enter active action zero.
39:92BE   8   8   STZ $02
39:92C0   8   8   STZ $03
39:92C2   8   8   STZ $37
39:92C4   8   8   LDA #$00
39:92C6   8   8   STA $7FCFFD       ; First path call advances.
39:92CA   8   8   STZ $2F
39:92CC   8   8   LDA #$04
39:92CE   8   8   STA $12           ; Head submission selector is 4.
39:92D0   8   8   LDA #$00
39:92D2   8   8   STA $7FCFFE       ; Reset the turn index, offset and ordinal.
39:92D6   8   8   STZ $36
39:92D8   8   8   STZ $3B
39:92DA   8   8   LDA #$02
39:92DC   8   8   JSL $04B967       ; Choose sequence 2 and refresh.
39:92E0   8   8   JSL $04BCA2
39:92E4   8   8   JSL $04D1EF       ; Release the player wait if applicable.
39:92E8   8   8   LDA $001F39
39:92EC   8   8   BEQ $39:92F7      ; Nonzero $1F39 rewrites the already cleared phase word.
39:92EE   8   8   REP #$20
39:92F0  16   8   LDA #$0000
39:92F3  16   8   STA $34
39:92F5  16   8   SEP #$20
39:92F7   8   8   RTS
```

### 39:92F8

Initialize a linked segment.

```asm
; Source    M   X   Instruction       Interpretation
39:92F8   8   8   JSL $02E15C       ; The same stats service selects active mode.
39:92FC   8   8   LDA #$06
39:92FE   8   8   STA $02           ; Action and submission selector are both 6.
39:9300   8   8   STA $12
39:9302   8   8   LDA #$22
39:9304   8   8   STA $28           ; Override receiver with $22.
39:9306   8   8   LDA $11
39:9308   8   8   STA $38
39:930A   8   8   REP #$20
39:930C  16   8   STZ $39           ; Read the trail from slot zero.
39:930E  16   8   LDA #$F2E1
39:9311  16   8   STA $31
39:9313  16   8   LDA #$C1F0
39:9316  16   8   STA $20           ; Centered 12 by 11 pair at $06:C1F0.
39:9318  16   8   SEP #$20
39:931A   8   8   LDA #$E0
39:931C   8   8   STA $36           ; Seed the X band cache with $E0.
39:931E   8   8   STZ $2F
39:9320   8   8   LDA $3B
39:9322   8   8   CMP #$01
39:9324   8   8   BEQ $39:932E      ; Ordinal 1 has a dedicated selector.
39:9326   8   8   CMP #$06
39:9328   8   8   BEQ $39:9332      ; Ordinal 6 would take selector 4. The local chain stops at 5.
39:932A   8   8   LDA #$03
39:932C   8   8   BRA $39:9334      ; Others start with selector 3.
```

### 39:932E

Select the first link.

```asm
; Source    M   X   Instruction       Interpretation
39:932E   8   8   LDA #$0D          ; Ordinal 1 starts on $0D.
39:9330   8   8   BRA $39:9334
```

### 39:9332

Apply the chosen sequence.

```asm
; Source    M   X   Instruction       Interpretation
39:9332   8   8   LDA #$04          ; Only ordinal 6 executes this load.
39:9334   8   8   JSL $04B967       ; Join all three paths and refresh.
39:9338   8   8   JSL $04BCA2
39:933C   8   8   RTS
```

### 39:933D

Restore active control from mode 6.

```asm
; Source    M   X   Instruction       Interpretation
39:933D   8   8   LDA #$02
39:933F   8   8   STA $01           ; Continue through active dispatch this update.
39:9341   8   8   BRA $39:9352
```

### 39:9343

Restore active control from mode 8.

```asm
; Source    M   X   Instruction       Interpretation
39:9343   8   8   LDA #$02
39:9345   8   8   STA $01           ; Set mode 2 without changing action.
39:9347   8   8   BRA $39:9352
```

### 39:9349

Recheck mode $0A.

```asm
; Source    M   X   Instruction       Interpretation
39:9349   8   8   LDA $27
39:934B   8   8   BEQ $39:9390      ; Zero HP enters defeat.
39:934D   8   8   STZ $30           ; Otherwise clear scan inhibition and keep +$01.
39:934F   8   8   BRA $39:9352
```

### 39:9352

Run one action before collision checks.

```asm
; Source    M   X   Instruction       Interpretation
39:9352   8   8   LDA $38
39:9354   8   8   TSB $11           ; Merge cached attributes.
39:9356   8   8   LDA $0B
39:9358   8   8   BNE $39:9362      ; Segments bypass both head services.
39:935A   8   8   JSL $02DF64       ; $02:DF64 decrements the flash timer and restores $1F57 to +$28 on expiry.
39:935E   8   8   JSL $04D8D5       ; Set +$30 if player HP low seven bits are zero.
39:9362   8   8   LDX $02
39:9364   8   8   JSR ($93A5,X)     ; Dispatch the current action.
39:9367   8   8   LDA $00
39:9369   8   8   BEQ $39:9380      ; A removed actor skips submission and both collision paths.
39:936B   8   8   JSR $97FF         ; Check low Y before weapons.
39:936E   8   8   LDA $02
39:9370   8   8   CMP #$08
39:9372   8   8   BEQ $39:9380      ; Action 8 skips collisions after the submission helper.
39:9374   8   8   JSL $04CB74       ; $04:CB74 masks HP to seven bits and gates the first-overlap scan on +$30 and +$0E.
39:9378   8   8   BMI $39:9390      ; Negative selects defeat.
39:937A   8   8   BNE $39:9381      ; Positive selects feedback.
39:937C   8   8   JSL $04CB31       ; Only zero proceeds to player or occupied vehicle contact.
39:9380   8   8   RTS
```

### 39:9381

Start hit feedback.

```asm
; Source    M   X   Instruction       Interpretation
39:9381   8   8   LDA #$21
39:9383   8   8   JSL $018000
39:9387   8   8   LDA #$60
39:9389   8   8   STA $37           ; Load a 96-count timer. Only subtype zero calls the local countdown service.
39:938B   8   8   LDA #$0E
39:938D   8   8   TRB $11           ; Clear bits 1 through 3.
39:938F   8   8   RTS
```

### 39:9390

Switch to defeat.

```asm
; Source    M   X   Instruction       Interpretation
39:9390   8   8   LDA #$7F
39:9392   8   8   STA $1F45
39:9395   8   8   STA $1F4F         ; Write $7F to both room bytes.
39:9398   8   8   LDA #$04
39:939A   8   8   STA $01           ; Select mode 4 and clear action and scratch.
39:939C   8   8   STZ $02
39:939E   8   8   STZ $03
39:93A0   8   8   STZ $34           ; Clear only the low phase byte and reset the ordinal for defeat dispatch.
39:93A2   8   8   STZ $3B
39:93A4   8   8   RTS
```

### 39:93AF

Advance the path and test the upper route.

```asm
; Source    M   X   Instruction       Interpretation
39:93AF   8   8   JSR $957E         ; Update low coordinates and record the trail before changing route.
39:93B2   8   8   JSR $9677         ; Check one turn threshold.
39:93B5   8   8   LDA $36
39:93B7   8   8   REP #$20
39:93B9  16   8   AND #$00FF
39:93BC  16   8   BNE $39:93C9      ; Nonzero offset takes the lower route.
39:93BE  16   8   LDA $34
39:93C0  16   8   BEQ $39:93D7      ; Offset zero permits a draw at phase 0 or $C0.
39:93C2  16   8   CMP #$00C0
39:93C5  16   8   BEQ $39:93D7
39:93C7  16   8   BRA $39:9428      ; Other points keep winding.
```

### 39:93C9

Test the lower route.

```asm
; Source    M   X   Instruction       Interpretation
39:93C9  16   8   LDA $34
39:93CB  16   8   CMP #$0060
39:93CE  16   8   BEQ $39:93F5      ; Only phases $60 and $120 can branch here.
39:93D0  16   8   CMP #$0120
39:93D3  16   8   BEQ $39:93F5
39:93D5  16   8   BRA $39:9428
```

### 39:93D7

Consider the increasing vertical run.

```asm
; Source    M   X   Instruction       Interpretation
39:93D7  16   8   SEP #$20
39:93D9   8   8   JSL $04BE35       ; Advance the shared generator. A repeated phase can draw twice if the first test fails.
39:93DD   8   8   LDA $09D7
39:93E0   8   8   BIT #$03
39:93E2   8   8   BEQ $39:9428      ; Stay winding if both low bits of $09D7 are clear.
39:93E4   8   8   LDA #$04
39:93E6   8   8   STA $02           ; Otherwise select action 4 and clear attribute bit 7.
39:93E8   8   8   LDA #$80
39:93EA   8   8   TRB $11
39:93EC   8   8   REP #$20
39:93EE  16   8   LDA #$0003
39:93F1  16   8   STA $34           ; Start at index 3. Next call reads index 4.
39:93F3  16   8   BRA $39:9428
```

### 39:93F5

Consider the decreasing vertical run.

```asm
; Source    M   X   Instruction       Interpretation
39:93F5  16   8   SEP #$20
39:93F7   8   8   JSL $04BE35
39:93FB   8   8   LDA $09D7
39:93FE   8   8   BIT #$01
39:9400   8   8   BEQ $39:9428      ; Stay winding when $09D7 bit 0 is clear.
39:9402   8   8   LDA #$02
39:9404   8   8   STA $02           ; Select action 2.
39:9406   8   8   SEP #$20
39:9408   8   8   JSL $04BE35       ; Draw again. $09D6 bit 0 chooses the exit side.
39:940C   8   8   LDA $09D6
39:940F   8   8   AND #$01
39:9411   8   8   BNE $39:941B
39:9413   8   8   LDA #$0C
39:9415   8   8   STA $7FCFFE       ; Clear selects turn $0C.
39:9419   8   8   BRA $39:9421
```

### 39:941B

Choose the other turn and initialize the reverse index.

```asm
; Source    M   X   Instruction       Interpretation
39:941B   8   8   LDA #$04
39:941D   8   8   STA $7FCFFE       ; Set selects turn 4.
39:9421   8   8   REP #$20
39:9423  16   8   LDA #$007A
39:9426  16   8   STA $34           ; Both cases start at $7A. Next call reads $79.
```

### 39:9428

Normalize accumulator width.

```asm
; Source    M   X   Instruction       Interpretation
39:9428  16   8   SEP #$20          ; Branches arrive with either width. Return M8/X8.
39:942A   8   8   RTS
```

### 39:942B

Run the decreasing vertical index.

```asm
; Source    M   X   Instruction       Interpretation
39:942B   8   8   JSR $95F4         ; Decrement first, update Y and record the sample.
39:942E   8   8   REP #$20
39:9430  16   8   LDA $34
39:9432  16   8   CMP #$0006
39:9435  16   8   BEQ $39:9449      ; End on index 6.
39:9437  16   8   CMP #$0030
39:943A  16   8   SEP #$20
39:943C   8   8   BNE $39:9448      ; Only index $30 launches a pair at Y low $56.
39:943E   8   8   LDY #$00
39:9440   8   8   JSR $973E         ; Try subtype 0, then independently try subtype 1.
39:9443   8   8   LDY #$01
39:9445   8   8   JSR $973E
39:9448   8   8   RTS
```

### 39:9449

Choose upper reentry.

```asm
; Source    M   X   Instruction       Interpretation
39:9449  16   8   SEP #$20          ; Narrow A to read the selector byte.
39:944B   8   8   LDA $7FCFFE
39:944F   8   8   CMP #$0C
39:9451   8   8   REP #$20
39:9453  16   8   BNE $39:945C      ; Widen and branch if selector differs from $0C.
39:9455  16   8   LDA #$0121
39:9458  16   8   STA $34           ; For $0C set phase $121.
39:945A  16   8   BRA $39:9461
```

### 39:945C

Rejoin the upper path.

```asm
; Source    M   X   Instruction       Interpretation
39:945C  16   8   LDA #$0061
39:945F  16   8   STA $34           ; The other phase is $61.
39:9461  16   8   SEP #$20
39:9463   8   8   STZ $36           ; Both reentries clear offset and action and preserve the half-rate toggle.
39:9465   8   8   STZ $02
39:9467   8   8   RTS
```

### 39:9468

Run the increasing vertical index.

```asm
; Source    M   X   Instruction       Interpretation
39:9468   8   8   JSR $95F4         ; Increment first, update Y and record.
39:946B   8   8   REP #$20
39:946D  16   8   LDA $34
39:946F  16   8   CMP #$0078
39:9472  16   8   BEQ $39:9486      ; End on index $78.
39:9474  16   8   CMP #$0030
39:9477  16   8   SEP #$20
39:9479   8   8   BNE $39:9485      ; The same independent attempts occur at $30.
39:947B   8   8   LDY #$00
39:947D   8   8   JSR $973E
39:9480   8   8   LDY #$01
39:9482   8   8   JSR $973E
39:9485   8   8   RTS
```

### 39:9486

Rejoin the offset path.

```asm
; Source    M   X   Instruction       Interpretation
39:9486  16   8   REP #$20
39:9488  16   8   LDA #$0010
39:948B  16   8   CLC
39:948C  16   8   ADC $1E60
39:948F  16   8   CLC
39:9490  16   8   ADC #$00B0
39:9493  16   8   STA $08           ; Snap Y to camera top plus $C0 after recording the last vertical sample.
39:9495  16   8   STZ $34
39:9497  16   8   SEP #$20
39:9499   8   8   LDA #$B0
39:949B   8   8   STA $36           ; Select offset $B0, phase and turn zero.
39:949D   8   8   LDA #$00
39:949F   8   8   STA $7FCFFE
39:94A3   8   8   REP #$20
39:94A5  16   8   LDA $05
39:94A7  16   8   AND #$00FF
39:94AA  16   8   CMP #$00E0
39:94AD  16   8   BEQ $39:94BC      ; X low $E0 retains both defaults.
39:94AF  16   8   LDA #$00C0
39:94B2  16   8   STA $34           ; Otherwise resume at phase $C0 with turn 8.
39:94B4  16   8   SEP #$20
39:94B6   8   8   LDA #$08
39:94B8   8   8   STA $7FCFFE
39:94BC   8   8   SEP #$20
39:94BE   8   8   STZ $02           ; Return to action zero.
39:94C0   8   8   RTS
```

### 39:94C1

Dispatch defeat on the former ordinal.

```asm
; Source    M   X   Instruction       Interpretation
39:94C1   8   8   LDX $3B
39:94C3   8   8   JSR ($94C7,X)     ; Use the three even offsets in $94C7.
39:94C6   8   8   RTS
```

### 39:94CD

Prepare the head for removal.

```asm
; Source    M   X   Instruction       Interpretation
39:94CD   8   8   STZ $00CB         ; Clear $00CB through $00CD.
39:94D0   8   8   STZ $00CC
39:94D3   8   8   STZ $00CD
39:94D6   8   8   LDA #$02
39:94D8   8   8   STA $3B           ; Advance to step 2.
39:94DA   8   8   LDA #$01
39:94DC   8   8   STA $0B           ; Repurpose subtype for the shared service.
39:94DE   8   8   LDA #$1E
39:94E0   8   8   STA $39           ; Arm another 30 updates.
39:94E2   8   8   LDA $38
39:94E4   8   8   TSB $11
39:94E6   8   8   JSL $02D636       ; Submit the actor on entry and during the count.
39:94EA   8   8   RTS
```

### 39:94EB

Wait for the shared sequence.

```asm
; Source    M   X   Instruction       Interpretation
39:94EB   8   8   LDA $39
39:94ED   8   8   BEQ $39:94F3      ; Call the service only on entry with zero count.
39:94EF   8   8   DEC $39
39:94F1   8   8   BRA $39:94E6      ; Even the last decrement returns through submission.
```

### 39:94F3

Monitor the room service.

```asm
; Source    M   X   Instruction       Interpretation
39:94F3   8   8   JSL $3FE1C9       ; $3F:E1C9 uses +$02/03 and +$35. Two 60-count holds surround asynchronous tests for $0058 equal to 5 and then bit 7 set.
39:94F7   8   8   LDA $34
39:94F9   8   8   BMI $39:94FC      ; +$34 = 1 at $3F:E23D releases followers. The later $FF at $3F:E28B completes this path.
39:94FB   8   8   RTS
```

### 39:94FC

Finalize on completion.

```asm
; Source    M   X   Instruction       Interpretation
39:94FC   8   8   LDA #$04
39:94FE   8   8   STA $3B           ; Set step 4 before cleanup.
39:9500   8   8   LDA #$01
39:9502   8   8   JSL $04D5E5       ; Roll the row 1 drop table at $06:B47B.
39:9506   8   8   LDA #$19
39:9508   8   8   JSL $0084BC
39:950C   8   8   JSL $04D1EF       ; Request release of player wait.
39:9510   8   8   STZ $0B
39:9512   8   8   REP #$10          ; Use word indexes for this service, then restore byte indexes.
39:9514   8  16   LDX #$00A0
39:9517   8  16   LDY #$001C
39:951A   8  16   JSL $01804A
39:951E   8  16   SEP #$10
39:9520   8   8   STZ $1F2C         ; Clear $1F2C and fall through.
```

### 39:9523

Clear room bits and free the actor.

```asm
; Source    M   X   Instruction       Interpretation
39:9523   8   8   LDA #$81
39:9525   8   8   TRB $1F5F         ; Clear bits 0 and 7.
39:9528   8   8   JSL $02D928       ; The slot service clears words +$00, +$02 and +$0E.
39:952C   8   8   RTS
```

### 39:952D

Choose following or delayed removal.

```asm
; Source    M   X   Instruction       Interpretation
39:952D   8   8   REP #$10
39:952F   8  16   LDX $3C           ; The word link points directly to the head for every link.
39:9531   8  16   LDA $0001,X
39:9534   8  16   CMP #$04
39:9536   8  16   BEQ $39:9541      ; Test head mode 4 without checking ID or occupancy.
39:9538   8  16   SEP #$10
39:953A   8   8   JSR $9615         ; Replay before selecting orientation.
39:953D   8   8   JSR $9794
39:9540   8   8   RTS
```

### 39:9541

Stop following on head defeat.

```asm
; Source    M   X   Instruction       Interpretation
39:9541   8  16   SEP #$10
39:9543   8   8   LDA #$28
39:9545   8   8   STA $39           ; Wait 40 updates, then poll the head.
39:9547   8   8   LDA #$08
39:9549   8   8   STA $02           ; Action 8 suppresses both collision calls.
39:954B   8   8   RTS
```

### 39:954C

Poll the head during segment defeat.

```asm
; Source    M   X   Instruction       Interpretation
39:954C   8   8   DEC $39
39:954E   8   8   BNE $39:957D      ; Skip effects while the count remains positive.
39:9550   8   8   INC $39           ; Rearm at one for repeated polls.
39:9552   8   8   REP #$20
39:9554  16   8   STZ $0000
39:9557  16   8   STZ $0002
39:955A  16   8   LDA #$0010
39:955D  16   8   STA $0004
39:9560  16   8   STA $0006
39:9563  16   8   SEP #$20
39:9565   8   8   LDA #$1F
39:9567   8   8   STA $0008
39:956A   8   8   JSL $04D6FB       ; The effect call takes zero offsets, $10 masks and a $1F timing mask.
39:956E   8   8   REP #$10
39:9570   8  16   LDX $3C
39:9572   8  16   LDA $0034,X       ; Any nonzero head +$34 low byte permits removal.
39:9575   8  16   SEP #$10
39:9577   8   8   BEQ $39:957D
39:9579   8   8   JSL $02D928       ; $9369 then prevents submission.
39:957D   8   8   RTS
```

### 39:957E

Advance winding every other call.

```asm
; Source    M   X   Instruction       Interpretation
39:957E   8   8   REP #$30
39:9580  16  16   LDA $7FCFFD
39:9584  16  16   AND #$0001        ; The word read also fetches the adjacent turn byte. Only bit 0 survives.
39:9587  16  16   BNE $39:9599      ; Skip increment on the holding half.
39:9589  16  16   INC $34
39:958B  16  16   LDA $34
39:958D  16  16   CMP #$0180
39:9590  16  16   BPL $39:9594      ; Reset on reaching 384.
39:9592  16  16   BRA $39:9599
```

### 39:9594

Sample the winding path.

```asm
; Source    M   X   Instruction       Interpretation
39:9594  16  16   LDA #$0000
39:9597  16  16   STA $34           ; Wrap to zero. Other paths enter at $9599.
39:9599  16  16   SEP #$20
39:959B   8  16   LDA $7FCFFD
39:959F   8  16   EOR #$01
39:95A1   8  16   STA $7FCFFD       ; Toggle every winding update.
39:95A5   8  16   SEP #$20
39:95A7   8  16   LDA $7FCFFF
39:95AB   8  16   STA $09           ; Restore the saved Y page.
39:95AD   8  16   LDX $34
39:95AF   8  16   LDA $399829,X     ; The 384 X bytes span $27 through $E0. Keep the X page.
39:95B3   8  16   STA $05
39:95B5   8  16   LDA $3999A9,X     ; Signed Y values span -25 to 67.
39:95B9   8  16   CLC
39:95BA   8  16   ADC $36
39:95BC   8  16   STA $08           ; Add offset modulo 256. With $B0 the result spans 151 to 243.
39:95BE   8  16   LDA $36
39:95C0   8  16   BNE $39:95C8
39:95C2   8  16   LDA $08
39:95C4   8  16   BPL $39:95C8
39:95C6   8  16   DEC $09           ; Borrow a page only with offset zero and a negative low byte.
39:95C8   8  16   JSR $95D4         ; The writer returns M8/X8.
```

### 39:95CB

Finish winding.

```asm
; Source    M   X   Instruction       Interpretation
39:95CB   8   8   SEP #$10
39:95CD   8   8   JSR $9714         ; Check firing first.
39:95D0   8   8   JSR $96B7         ; Try the first link at phase 8.
39:95D3   8   8   RTS
```

### 39:95D4

Append a position to the head trail.

```asm
; Source    M   X   Instruction       Interpretation
39:95D4   8  16   REP #$10          ; Force word indexes for winding and vertical callers.
39:95D6   8  16   LDX $39
39:95D8   8  16   LDA $05
39:95DA   8  16   STA $7FCD90,X     ; Store only integer low bytes.
39:95DE   8  16   LDA $08
39:95E0   8  16   STA $7FCEB0,X
39:95E4   8  16   REP #$20
39:95E6  16  16   INC $39           ; Advance every call including held samples.
39:95E8  16  16   LDA $39
39:95EA  16  16   CMP #$0120
39:95ED  16  16   BMI $39:95F1
39:95EF  16  16   STZ $39           ; Reset after slot 287.
39:95F1  16  16   SEP #$30          ; Restore both widths.
39:95F3   8   8   RTS
```

### 39:95F4

Choose vertical direction.

```asm
; Source    M   X   Instruction       Interpretation
39:95F4   8   8   LDA $36
39:95F6   8   8   REP #$20
39:95F8  16   8   AND #$00FF
39:95FB  16   8   BNE $39:9601      ; Nonzero offset decrements.
39:95FD  16   8   INC $34           ; Zero offset increments once per call.
39:95FF  16   8   BRA $39:9603
```

### 39:9601

Update only Y low and append.

```asm
; Source    M   X   Instruction       Interpretation
39:9601  16   8   DEC $34           ; Action 2 enters here with nonzero offset.
39:9603  16   8   REP #$10
39:9605  16  16   SEP #$20
39:9607   8  16   LDX $34
39:9609   8  16   LDA $399B29,X     ; Normal runs visit 4 through $78 or $79 down to 6.
39:960D   8  16   STA $08
39:960F   8  16   SEP #$10
39:9611   8   8   JSR $95D4         ; Store new Y and unchanged X.
39:9614   8   8   RTS
```

### 39:9615

Wrap the follower cursor before reading.

```asm
; Source    M   X   Instruction       Interpretation
39:9615   8   8   REP #$30
39:9617  16  16   LDA $39
39:9619  16  16   CMP #$0120        ; Compare against 288. A reader may finish an update at 288.
39:961C  16  16   BPL $39:9620
39:961E  16  16   BRA $39:9622
```

### 39:9620

Read one delayed position and advance the chain.

```asm
; Source    M   X   Instruction       Interpretation
39:9620  16  16   STZ $39           ; Only wrap resets the cursor.
39:9622  16  16   SEP #$20
39:9624   8  16   LDA $7FCFFF
39:9628   8  16   STA $09
39:962A   8  16   LDX $39
39:962C   8  16   LDA $7FCD90,X     ; Copy both trail bytes.
39:9630   8  16   STA $05
39:9632   8  16   LDA $7FCEB0,X
39:9636   8  16   STA $08
39:9638   8  16   LDX $3C
39:963A   8  16   LDA $0036,X       ; Y page depends on current head offset and action. No stored page in the trail.
39:963D   8  16   BNE $39:964A
39:963F   8  16   LDA $0002,X
39:9642   8  16   BNE $39:964A
39:9644   8  16   LDA $08
39:9646   8  16   BPL $39:964A
39:9648   8  16   DEC $09           ; Decrement page only if both head fields are zero and sample negative.
39:964A   8  16   REP #$20
39:964C  16  16   INC $39           ; Increment the word before testing for the next link.
39:964E  16  16   SEP #$30
39:9650   8   8   JSR $9654
39:9653   8   8   RTS
```

### 39:9654

Try to extend the chain at reader position 13.

```asm
; Source    M   X   Instruction       Interpretation
39:9654   8   8   LDA $3E           ; Test only the low predecessor byte. Slots end in $18, $58, $98 or $D8.
39:9656   8   8   BEQ $39:9674
39:9658   8   8   REP #$20
39:965A  16   8   LDA $39
39:965C  16   8   SEC
39:965D  16   8   SBC #$0005        ; Require cursor minus 5 equal to 8.
39:9660  16   8   CMP #$0008
39:9663  16   8   BNE $39:9674
39:9665  16   8   SEP #$20
39:9667   8   8   LDA $3B
39:9669   8   8   CMP #$05
39:966B   8   8   BEQ $39:9674      ; Ordinal 5 stops here. No local attempt creates ordinal 6.
39:966D   8   8   JSR $96CC         ; Attempt one allocation.
39:9670   8   8   REP #$20
39:9672  16   8   STZ $3E           ; Consume the predecessor word even on failure.
39:9674  16   8   SEP #$20
39:9676   8   8   RTS
```

### 39:9677

Match one of sixteen turn thresholds.

```asm
; Source    M   X   Instruction       Interpretation
39:9677   8   8   LDA $7FCFFE       ; Double the turn index only for the word comparison.
39:967B   8   8   ASL A
39:967C   8   8   TAX
39:967D   8   8   REP #$20
39:967F  16   8   LDA $34
39:9681  16   8   CMP $C208,X       ; In bank $06 the first quartet has phases $13, $26, $39, $4C. Add $60 per successive quartet.
39:9684  16   8   BNE $39:96B4      ; Mismatch leaves selector unchanged.
39:9686  16   8   SEP #$20
39:9688   8   8   TXA
39:9689   8   8   LSR A
39:968A   8   8   TAX
39:968B   8   8   LDA $11
39:968D   8   8   AND #$3F
39:968F   8   8   STA $11           ; Clear top bits before merging the mask.
39:9691   8   8   LDA $C228,X       ; $40 for indexes 8 to 10 and 12 to 14, zero elsewhere.
39:9694   8   8   TSB $11
39:9696   8   8   LDA $C238,X       ; Sequence 2 at each quartet end, zero elsewhere.
39:9699   8   8   JSL $04B967
39:969D   8   8   JSL $04BCA2
39:96A1   8   8   LDA $7FCFFE
39:96A5   8   8   INC A
39:96A6   8   8   STA $7FCFFE       ; Advance once after refresh.
39:96AA   8   8   CMP #$10
39:96AC   8   8   BNE $39:96B4
39:96AE   8   8   LDA #$00
39:96B0   8   8   STA $7FCFFE       ; Wrap 16 to zero.
39:96B4   8   8   SEP #$20
39:96B6   8   8   RTS
```

### 39:96B7

Attempt the first follower once.

```asm
; Source    M   X   Instruction       Interpretation
39:96B7   8   8   REP #$20
39:96B9  16   8   LDA $3E
39:96BB  16   8   BNE $39:96C9      ; Nonzero word blocks creation.
39:96BD  16   8   LDA $34
39:96BF  16   8   CMP #$0008
39:96C2  16   8   BNE $39:96C9      ; Require index 8.
39:96C4  16   8   JSR $96CC         ; M16 here. The wrapper returns M8/X8.
```

### 39:96C7

Consume the first opportunity.

```asm
; Source    M   X   Instruction       Interpretation
39:96C7   8   8   INC $3E           ; Byte increment after the call even on failure.
39:96C9   8   8   SEP #$20          ; Skips can arrive M16. Normalize A.
39:96CB   8   8   RTS
```

### 39:96CC

Find an enemy slot.

```asm
; Source    M   X   Instruction       Interpretation
39:96CC  16   8   REP #$10          ; M16 from head or M8 from follower. Neither instruction depends on A width.
39:96CE  16  16   JSL $02D8A7       ; Scan $0D18 through $1098 by $40 for a zero first word. Success sets Z and both exits return M8/X16.
```

### 39:96D2

Seed the linked actor.

```asm
; Source    M   X   Instruction       Interpretation
39:96D2   8  16   BNE $39:9711      ; Full pool skips writes.
39:96D4   8  16   INC $0000,X
39:96D7   8  16   LDA #$27
39:96D9   8  16   STA $000A,X       ; Use the same ID $27.
39:96DC   8  16   LDA #$06
39:96DE   8  16   STA $0002,X       ; Step 6 bypasses the room request.
39:96E1   8  16   LDA $3B
39:96E3   8  16   INC A
39:96E4   8  16   STA $003B,X       ; Ordinal is predecessor plus one.
39:96E7   8  16   LDA #$01
39:96E9   8  16   STA $000B,X       ; Subtype 1 skips head services.
39:96EC   8  16   REP #$20
39:96EE  16  16   LDA $05
39:96F0  16  16   STA $0005,X
39:96F3  16  16   LDA $08
39:96F5  16  16   STA $0008,X
39:96F8  16  16   LDA $3C
39:96FA  16  16   STA $003C,X       ; Propagate the head link.
39:96FD  16  16   TDC
39:96FE  16  16   STA $003E,X       ; Save the immediate predecessor separately.
39:9701  16  16   SEP #$20
39:9703   8  16   LDA $7FCD90       ; After copying integer coordinates replace only low bytes with trail slot zero.
39:9707   8  16   STA $0005,X
39:970A   8  16   LDA $7FCEB0
39:970E   8  16   STA $0008,X
39:9711   8  16   SEP #$30          ; Restore widths on both exits.
39:9713   8   8   RTS
```

### 39:9714

Gate paired winding shots.

```asm
; Source    M   X   Instruction       Interpretation
39:9714   8   8   LDA $36
39:9716   8   8   REP #$30
39:9718  16  16   AND #$00FF
39:971B  16  16   BNE $39:973B      ; Nonzero offset suppresses these shots.
39:971D  16  16   LDA $34
39:971F  16  16   CMP #$0033
39:9722  16  16   BEQ $39:9729      ; Phases $33 and $EF give low coordinates ($B0,$43) and ($51,$43).
39:9724  16  16   CMP #$00EF
39:9727  16  16   BNE $39:973B
39:9729  16  16   SEP #$30
39:972B   8   8   LDA $7FCFFD
39:972F   8   8   BNE $39:973B      ; Use the already toggled byte. Fire only on the held sample.
39:9731   8   8   LDY #$00
39:9733   8   8   JSR $973E         ; Two independent attempts use Y inputs 0 and 1.
39:9736   8   8   LDY #$01
39:9738   8   8   JSR $973E
39:973B   8   8   SEP #$30
39:973D   8   8   RTS
```

### 39:973E

Launch one ID $11 projectile.

```asm
; Source    M   X   Instruction       Interpretation
39:973E   8   8   REP #$10
39:9740   8  16   JSL $02D8DE       ; Scan eight slots from $1318 to $14D8 by $40. Success returns M8/X16 and sets Z.
39:9744   8  16   BNE $39:9791      ; Failure skips all projectile writes.
39:9746   8  16   INC $0000,X
39:9749   8  16   LDA #$11
39:974B   8  16   STA $000A,X       ; ID $11 selects the projectile dispatch.
39:974E   8  16   LDA $18
39:9750   8  16   STA $0018,X
39:9753   8  16   LDA $16
39:9755   8  16   STA $0016,X
39:9758   8  16   TYA
39:9759   8  16   STA $000B,X       ; Y becomes shot subtype.
39:975C   8  16   STZ $03           ; Build a temporary in the firing actor.
39:975E   8  16   LDA $05
39:9760   8  16   CMP #$77
39:9762   8  16   BPL $39:9768      ; Set bit 0 when byte subtraction X minus $77 has N set.
39:9764   8  16   LDA #$01
39:9766   8  16   TSB $03
39:9768   8  16   LDA $08
39:976A   8  16   CMP #$67
39:976C   8  16   BPL $39:9772      ; Set bit 1 when Y minus $67 has N set. Use the subtraction sign.
39:976E   8  16   LDA #$02
39:9770   8  16   TSB $03
39:9772   8  16   LDA $03
39:9774   8  16   STA $0003,X       ; Copy the flags then clear the firing scratch byte.
39:9777   8  16   STZ $03
39:9779   8  16   STZ $0002,X
39:977C   8  16   LDA $38
39:977E   8  16   STA $0011,X       ; Copy cached attributes and integer coordinates.
39:9781   8  16   REP #$20
39:9783  16  16   LDA $05
39:9785  16  16   STA $0005,X
39:9788  16  16   LDA $08
39:978A  16  16   STA $0008,X
39:978D  16  16   TDC
39:978E  16  16   STA $003E,X       ; Save the firing direct page as owner.
39:9791  16  16   SEP #$30
39:9793   8   8   RTS
```

### 39:9794

Select central crossing orientation.

```asm
; Source    M   X   Instruction       Interpretation
39:9794   8   8   LDA $05
39:9796   8   8   AND #$F0
39:9798   8   8   CMP #$80
39:979A   8   8   BNE $39:97B4      ; X low $80 to $8F and Y low $60 take this test. The decreasing run at X $84 passes Y $60 at index $37.
39:979C   8   8   LDA $08
39:979E   8   8   CMP #$60
39:97A0   8   8   BNE $39:97B4
39:97A2   8   8   LDA $7FCFFE
39:97A6   8   8   CMP #$0C
39:97A8   8   8   BNE $39:97B0      ; Turn $0C sets bit 6. Others clear it.
39:97AA   8   8   LDA #$40
39:97AC   8   8   TSB $11
39:97AE   8   8   BRA $39:97B4      ; Continue to the band check.
```

### 39:97B0

React only to a changed X band after the special test.

```asm
; Source    M   X   Instruction       Interpretation
39:97B0   8   8   LDA #$40
39:97B2   8   8   TRB $11           ; Clear center orientation.
39:97B4   8   8   LDA $05
39:97B6   8   8   AND #$F0
39:97B8   8   8   CMP $36
39:97BA   8   8   BEQ $39:97FE      ; Unchanged high nibble skips sequence selection.
39:97BC   8   8   STA $36           ; Cache new band.
39:97BE   8   8   LDA $05
39:97C0   8   8   CMP #$2F
39:97C2   8   8   BNE $39:97CC
39:97C4   8   8   LDA $11
39:97C6   8   8   EOR #$40          ; At X low $2F invert bit 6 on a band change.
39:97C8   8   8   STA $11
39:97CA   8   8   BRA $39:97D6
```

### 39:97CC

Derive a column and choose a segment table.

```asm
; Source    M   X   Instruction       Interpretation
39:97CC   8   8   CMP #$E0
39:97CE   8   8   BNE $39:97D6
39:97D0   8   8   LDA $11
39:97D2   8   8   EOR #$40          ; X low $E0 also flips on band change.
39:97D4   8   8   STA $11
39:97D6   8   8   LDA $05
39:97D8   8   8   LSR A
39:97D9   8   8   LSR A
39:97DA   8   8   LSR A
39:97DB   8   8   LSR A
39:97DC   8   8   DEC A
39:97DD   8   8   DEC A
39:97DE   8   8   TAX               ; Column = (X low >> 4) - 2. Path bounds give 0 to 12.
39:97DF   8   8   LDA $3B
39:97E1   8   8   CMP #$01
39:97E3   8   8   BEQ $39:97EE      ; Ordinal 1 gets the lead table.
39:97E5   8   8   CMP #$05
39:97E7   8   8   BNE $39:97F3      ; Ordinals other than 1 and 5 get the middle table.
39:97E9   8   8   LDA $C255,X       ; Ordinal 5 gets the last-link table.
39:97EC   8   8   BRA $39:97F6
```

### 39:97EE

Fetch the leading link sequence.

```asm
; Source    M   X   Instruction       Interpretation
39:97EE   8   8   LDA $C262,X       ; Use bank $06 and the same column.
39:97F1   8   8   BRA $39:97F6
```

### 39:97F3

Apply a changed band.

```asm
; Source    M   X   Instruction       Interpretation
39:97F3   8   8   LDA $C248,X       ; Middle links use $06:C248.
39:97F6   8   8   JSL $04B967       ; Refresh the chosen sequence for all three classes.
39:97FA   8   8   JSL $04BCA2
39:97FE   8   8   RTS
```

### 39:97FF

Check the effect band on Y low.

```asm
; Source    M   X   Instruction       Interpretation
39:97FF   8   8   LDA $08
39:9801   8   8   CMP #$20
39:9803   8   8   BCC $39:980B      ; Outside [$20,$C0) check the shake timer.
39:9805   8   8   CMP #$C0
39:9807   8   8   BCS $39:980B
39:9809   8   8   BRA $39:981A      ; Otherwise check submission directly.
```

### 39:980B

Handle shake independently of visibility.

```asm
; Source    M   X   Instruction       Interpretation
39:980B   8   8   LDA $1E89
39:980E   8   8   BNE $39:981A      ; Leave active shake untouched.
39:9810   8   8   LDX #$01
39:9812   8   8   LDA #$10
39:9814   8   8   LDY #$01
39:9816   8   8   JSL $04D580       ; $04:D580 writes duration $10 with X=Y=1.
39:981A   8   8   LDA $08
39:981C   8   8   CMP #$18
39:981E   8   8   BCC $39:9828
39:9820   8   8   CMP #$C8
39:9822   8   8   BCS $39:9828      ; Only [$18,$C8) calls the submission service.
39:9824   8   8   JSL $02D636       ; $02:D636 refreshes +$0E using camera bounds. Skipping it leaves the current byte here.
39:9828   8   8   RTS
```

### 80:DCB9

Resolve the projectile selector.

```asm
; Source    M   X   Instruction       Interpretation
80:DCB9   8   8   LDA $0A
80:DCBB   8   8   ASL A
80:DCBC   8   8   TAX
80:DCBD   8   8   JMP ($F8D8,X)     ; ID $11 at offset $22 selects the second veneer.
```

### 80:F98E

Call the linked-shot controller.

```asm
; Source    M   X   Instruction       Interpretation
80:F98E   8   8   JSL $07FE55       ; Return by RTL followed by local RTS.
80:F992   8   8   RTS
```

### 07:FE55

Dispatch by shot mode.

```asm
; Source    M   X   Instruction       Interpretation
07:FE55   8   8   LDX $01
07:FE57   8   8   JSR ($FE5B,X)     ; Use the byte mode as an even offset in bank $07.
07:FE5A   8   8   RTL
```

### 07:FE67

Initialize the bouncing shot.

```asm
; Source    M   X   Instruction       Interpretation
07:FE67   8   8   SEP #$20
07:FE69   8   8   LDA #$02
07:FE6B   8   8   STA $01
07:FE6D   8   8   LDA #$02
07:FE6F   8   8   STA $28           ; Replace receiver 3 with 2.
07:FE71   8   8   LDA #$0A
07:FE73   8   8   STA $27           ; Ten HP and contact damage 2.
07:FE75   8   8   LDA #$02
07:FE77   8   8   STA $26
07:FE79   8   8   STZ $30
07:FE7B   8   8   LDA $11
07:FE7D   8   8   STA $10
07:FE7F   8   8   LDA #$01
07:FE81   8   8   STA $2F           ; Exclude column $12.
07:FE83   8   8   LDA $03
07:FE85   8   8   BIT #$01
07:FE87   8   8   REP #$20
07:FE89  16   8   BNE $07:FE90      ; Only bit 0 is tested here. Clear gives -224/256 pixels per update.
07:FE8B  16   8   LDA #$FF20
07:FE8E  16   8   BRA $07:FE93
```

### 07:FE90

Set speed, gravity and bounce budget.

```asm
; Source    M   X   Instruction       Interpretation
07:FE90  16   8   LDA #$00E0        ; Bit 0 set chooses +224/256 horizontal speed.
07:FE93  16   8   STA $1A
07:FE95  16   8   LDA #$0080
07:FE98  16   8   STA $1C           ; Initial upward speed is 128/256.
07:FE9A  16   8   LDA #$F2E1
07:FE9D  16   8   STA $31
07:FE9F  16   8   LDA #$D2C7
07:FEA2  16   8   STA $20           ; Both halves of $06:D2C7 have centered radii 5 by 5.
07:FEA4  16   8   SEP #$20
07:FEA6   8   8   LDA #$40
07:FEA8   8   8   STA $1E           ; Upward speed loses 64/256 per update.
07:FEAA   8   8   LDA #$08
07:FEAC   8   8   STA $36           ; Begin with eight responses.
07:FEAE   8   8   LDA #$01
07:FEB0   8   8   JSL $04B967       ; Select sequence 1 and refresh.
07:FEB4   8   8   JSL $04BCA2
07:FEB8   8   8   RTS
```

### 07:FEB9

Handle shot mode 6.

```asm
; Source    M   X   Instruction       Interpretation
07:FEB9   8   8   LDA $33
07:FEBB   8   8   BMI $07:FEC1      ; Negative +$33 bypasses the delay.
07:FEBD   8   8   DEC $30
07:FEBF   8   8   BNE $07:FEDE      ; Otherwise a nonzero decremented +$30 still runs flight.
07:FEC1   8   8   JSL $02DB3F       ; Call the shared selector on expiry or negative byte.
07:FEC5   8   8   RTS
```

### 07:FEC6

Resume flight in mode 8.

```asm
; Source    M   X   Instruction       Interpretation
07:FEC6   8   8   LDA #$02
07:FEC8   8   8   STA $01           ; Reset mode and immediately run flight.
07:FECA   8   8   BRA $07:FEDE
```

### 07:FECC

Handle shot mode $0A.

```asm
; Source    M   X   Instruction       Interpretation
07:FECC   8   8   JSL $02DDF6       ; Delegate to the shared response service.
07:FED0   8   8   RTS
```

### 07:FED1

Remove the projectile.

```asm
; Source    M   X   Instruction       Interpretation
07:FED1   8   8   LDA $02
07:FED3   8   8   BNE $07:FED9      ; Nonzero +$02 suppresses the effect.
07:FED5   8   8   JSL $04D6E0
07:FED9   8   8   JSL $02D933       ; Release slot and clear +$2C.
07:FEDD   8   8   RTS
```

### 07:FEDE

Submit and move before owner and collision tests.

```asm
; Source    M   X   Instruction       Interpretation
07:FEDE   8   8   LDA $10
07:FEE0   8   8   TSB $11
07:FEE2   8   8   LDA #$01
07:FEE4   8   8   STA $2F           ; Reassert the column exclusion.
07:FEE6   8   8   JSL $02D636       ; Submit before motion.
07:FEEA   8   8   JSL $02D7C2       ; Subtract signed +$1E and +$1F from VY and VX, then add VX to X and subtract VY from Y.
07:FEEE   8   8   REP #$10
07:FEF0   8  16   LDX $3E
07:FEF2   8  16   LDA $0000,X
07:FEF5   8  16   BEQ $07:FF61      ; Inactive owner ends the shot.
07:FEF7   8  16   LDA $0001,X
07:FEFA   8  16   CMP #$04
07:FEFC   8  16   BEQ $07:FF61      ; Owner mode 4 also ends it. No ID check.
07:FEFE   8  16   SEP #$10
07:FF00   8   8   JSL $04CB31
07:FF04   8   8   BNE $07:FF61      ; Accepted player contact preempts weapons.
07:FF06   8   8   JSL $04CB74
07:FF0A   8   8   BMI $07:FF61      ; Negative weapon result ends flight.
07:FF0C   8   8   BEQ $07:FF12
07:FF0E   8   8   LDA #$0E
07:FF10   8   8   TRB $11           ; Positive clears bits 1 through 3 then continues.
07:FF12   8   8   JSL $04C0E6       ; Refresh +$2B.
07:FF16   8   8   LDA $2B
07:FF18   8   8   BIT #$03
07:FF1A   8   8   BNE $07:FF4B      ; Check low bits first.
07:FF1C   8   8   BIT #$04
07:FF1E   8   8   BNE $07:FF22
07:FF20   8   8   BRA $07:FF69      ; No matching terrain bits means no response spent.
```

### 07:FF22

Reflect vertical speed on terrain bit 2.

```asm
; Source    M   X   Instruction       Interpretation
07:FF22   8   8   REP #$20
07:FF24  16   8   LDA $1C
07:FF26  16   8   EOR #$FFFF
07:FF29  16   8   INC A
07:FF2A  16   8   STA $1C           ; Negate VY.
07:FF2C  16   8   LDA $36
07:FF2E  16   8   AND #$00FF
07:FF31  16   8   CMP #$0008
07:FF34  16   8   BNE $07:FF59      ; After a previous response skip the first-response variation.
07:FF36  16   8   LDA $0B
07:FF38  16   8   BEQ $07:FF51      ; The word at +$0B spans subtype and +$0C. Zero also negates VX.
07:FF3A  16   8   REP #$20
07:FF3C  16   8   LDA $1C
07:FF3E  16   8   LSR A
07:FF3F  16   8   STA $0000
07:FF42  16   8   LSR A
07:FF43  16   8   CLC
07:FF44  16   8   ADC $0000
07:FF47  16   8   STA $1C           ; For nonzero add logical shifts VY >> 1 and VY >> 2 modulo 65536.
07:FF49  16   8   BRA $07:FF59
```

### 07:FF4B

Resolve combined terrain flags.

```asm
; Source    M   X   Instruction       Interpretation
07:FF4B   8   8   BIT #$04
07:FF4D   8   8   BNE $07:FF22      ; Bit 2 takes the vertical branch even with a low bit set.
07:FF4F   8   8   REP #$20
```

### 07:FF51

Spend one response.

```asm
; Source    M   X   Instruction       Interpretation
07:FF51  16   8   LDA $1A
07:FF53  16   8   EOR #$FFFF
07:FF56  16   8   INC A
07:FF57  16   8   STA $1A           ; Low-bit-only contact negates VX. A first vertical response with zero subtype word also enters here.
07:FF59  16   8   SEP #$20
07:FF5B   8   8   DEC $36           ; All response paths spend one count.
07:FF5D   8   8   BEQ $07:FF61      ; The eighth enters removal.
07:FF5F   8   8   BRA $07:FF69
```

### 07:FF61

Queue removal.

```asm
; Source    M   X   Instruction       Interpretation
07:FF61   8  16   SEP #$10          ; Owner checks enter X16, later checks X8. Normalize index width.
07:FF63   8   8   LDA #$04
07:FF65   8   8   STA $01           ; Select mode 4 and enable the effect.
07:FF67   8   8   STZ $02
07:FF69   8   8   RTS
```

## Sources

- `EnemyExtractor/Data/catalog.json`
- `docs/bosses/X3.md`
- `docs/bosses/review/x3-room-doors/Rooms.md`
- `XSharp.LevelSandbox/Assets/Levels/X3/08.xlevel`
- `XSharp.Bosses.X3/Module.cs`
- `XSharp.Enemies.X3/Roster.cs`
- `docs/enemies/native/x3-weapon-scan.md`
- `docs/enemies/native/review/X3-HellCrusher.md`
- `docs/enemies/native/review/X3-Hotareeca.md`
- `docs/bosses/review/x3-room-doors/Timing.md`

## Open questions

- Static analysis only. No gameplay, replay, rendering or timing validation. Initial placement is camera relative and later paths replace low bytes. Check room scroll, door timing and load completion in a live comparison.
- The half-HP store at $7F:CFFC has no direct reader in this controller. A HUD consumer or proportional update remains unverified. Weapon outcomes depend on visibility, active columns and the first eligible overlap.
- A failed allocation shortens the chain. Slot order and reuse can affect delay and motion. The shot tests a word spanning +$0B and +$0C and does not initialize +$1F here. Verify these bytes before assuming two fixed trajectories.
- The isolated RTS at $39:9351 has no demonstrated caller in these tables. The segment alternative for ordinal 6 has no local creator. External spawns, service scheduling, item outcome and terrain correction remain open.
