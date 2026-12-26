# X2 — Flame Stag followers and the two projectile trajectories

X2 USA SHA-1 637079014421563283CDED6AEAA0604597B2E33C. The type 3 boss $38 appears at stage 4 index 103 and stage $0C index 23. Its five attack requests create family $1A in a separate eight-slot pool. Dash, rise and grab follow a parent address. The two independent volleys snapshot facing and integer position. One falls and slides, the other rises and climbs after touching a wall. Their occupancy byte also counts trails. The normal projectile scan precedes the boss scan, so a new slot cannot run in that earlier pass. XSharp models these five children in FlameStagProjectile and checks pooled shots in FlameStagShot. Compare scheduling, the positive rise header under restriction and visibility separately. In particular, the managed Volley method derives both Visible and Contact from retention after motion. The native contact attempt reads prior eligibility before the new narrow submission test, with wider retention checked separately.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Slot direct page | +$00 | 1 | Header. Empty slots require both +$00 and +$01 zero for allocation. Rise sets 1, other roles set $FF. Only negative headers dispatch during the restricted scan. | `00:DB21`, `04:C465`, `04:C5BC`, `04:C634`, `04:C68B`, `04:C6FA`, `80:D188`, `00:DB69` |
| Slot direct page | +$01 | 1 | Role-specific state byte, unscaled and even. Values 0 through 8 index distinct local word tables. | `07:E84B`, `07:E901`, `07:E977`, `07:EAA2`, `07:EBD4` |
| Slot direct page | +$04 | 3 | X in 1/256 pixels. Followers refresh only the integer word at +$05. Shots add forward offsets once. | `07:E896`, `07:E94A`, `07:EC23`, `07:E9E1`, `07:EB34` |
| Slot direct page | +$07 | 3 | Y in 1/256 pixels. Integer word at +$08. Only the first shot adds five pixels at launch. | `07:E89B`, `07:E94F`, `07:E9E9`, `04:C6AA` |
| Slot direct page | +$0A | 1 | Projectile ID $1A in the table at $80:FA37. This is a different namespace from stage events. | `80:D1BA`, `04:C46A`, `04:C5C1`, `04:C639`, `04:C690`, `04:C6FF` |
| Slot direct page | +$0B | 1 | Role in the low four bits. Actual producers store 0 for dash, 2 for rise, 4 and 6 for the volley pair and 8 for grab. | `07:E838`, `07:E83A`, `04:C46D`, `04:C5C6`, `04:C63E`, `04:C695`, `04:C704` |
| Slot direct page | +$0E | 1 | Eligibility byte. Dispatch clears bit 7, contact checks for a nonzero byte and the later submission test writes zero or $81. | `80:D1B8`, `08:D758`, `00:D87B`, `00:D882` |
| Slot direct page | +$0F | 1 | Control bit 7 advances shot startup before the script tick. The second shot must pass two successive marker tests. | `07:E9C4`, `07:EAF1`, `07:EB17` |
| Slot direct page | +$11 | 1 | Facing bit 6 is copied repeatedly by followers and inherited at creation by shots. A16 BIT at +$10 tests this bit through V. | `07:E88F`, `07:E943`, `07:EC1C`, `07:E9D7`, `07:EB2A` |
| Slot direct page | +$12 | 1 | Submission class 4 on followers, zero on shots. | `07:E85F`, `07:E9A3`, `07:EAD0`, `00:D886` |
| Slot direct page | +$16 | 1 | Script set $58 for the three followers and $59 for both independent shots. | `07:E878`, `07:E92C`, `07:EC05`, `07:E9BC`, `07:EAE9` |
| Slot direct page | +$1A | 2 | Horizontal speed in signed subpixels per visit, plus or minus $0500 at launch. The wall climb clears it. | `07:E9F5`, `07:EB40`, `07:EB86`, `00:D9B4` |
| Slot direct page | +$1C | 2 | Signed upward speed, zero at launch and while sliding. The climb sets $0500. | `07:E9F7`, `07:EA4A`, `07:EB42`, `07:EB84`, `00:D9CA` |
| Slot direct page | +$1E | 1 | Unsigned acceleration magnitude, 16 subtracted for shot one and 40 added for shot two before integration. | `07:EA02`, `07:EB4D`, `00:D993`, `00:D9A6` |
| Slot direct page | +$20 | 2 | Bank $06 descriptor. Dash and grab use $E104, rise uses $E109. The two independent shots use $E10E and $E118. | `07:E872`, `07:E926`, `07:EBFF`, `07:E9FC`, `07:EB47` |
| Slot direct page | +$26 | 3 | Contact data initialized to 3, 3, 0 for followers or 2, 2, 0 for shots. Grab has no local player contact call despite this initialization. | `07:E867`, `07:E869`, `07:E86B`, `07:E9AB`, `07:E9AD`, `07:E9AF`, `08:D754` |
| Slot direct page | +$2B | 1 | Post-terrain bits. Mask 3 detects side contact, 4 detects floor and $0C covers both vertical directions. | `07:EA26`, `07:EA3A`, `07:EA74`, `07:EB71`, `07:EBB4`, `08:CD73` |
| Slot direct page | +$37 | 2 | Parent direct-page address inherited from TDC at creation. Only the three follower routines read it here. No generation or owner-ID check precedes these loads. | `04:C473`, `04:C5CC`, `04:C649`, `04:C6A0`, `04:C70A`, `07:E882`, `07:E936`, `07:EC0F` |
| Boss direct page | +$02 | 2 | Packed action and phase. The low byte is the action. The high byte is the phase. Comparisons include $0206, $0406, $0608 and several phases under $0C. | `07:E89D`, `07:E8DB`, `07:E951`, `07:EC2A`, `07:EC70`, `07:ECBA`, `07:ED04` |
| Boss direct page | +$34 | 1 | Reused timer or latch. Dash starts at 20, grab at 40. Rise increments once before allocation. The volley wait starts at 30 and polls each visit while occupied after expiry. | `04:C484`, `04:C5AE`, `04:C668`, `04:C671`, `04:C6B6`, `04:C71B` |
| Absolute work RAM | $09CC | 1 | Global update parity gates submission during rush, rise and late grab phases, without suppressing the preceding script advance. | `07:E8F6`, `07:E96C`, `07:EC8D`, `07:ECD7`, `07:ED1B` |
| Flame Stag work RAM | $7F:CD91 | 1 | Nonzero adds two to the attribute adjustment at initialization. | `07:ED39`, `07:ED5A` |
| Flame Stag work RAM | $7F:CD92 | 1 | Shot cancellation flag sampled during startup only, after each script advance. | `07:EA08`, `07:EB03`, `07:EB53` |
| Flame Stag work RAM | $7F:CD93 | 1 | Shared occupancy byte incremented by both shots and the separate trail. The parent polls it before each shot. Release paths decrement explicitly without saturation. | `04:CA1E`, `04:C60A`, `04:C675`, `07:E996`, `07:EAC3`, `07:EA13`, `07:EA2F`, `07:EA61`, `07:EA7D`, `07:EA99`, `07:EB0E`, `07:EB5E`, `07:EB9D`, `07:EBCB` |
| Collision data | $06:E104 | 10 | Two five-byte contact records. Centers (5,6) and (0,6) share half-extents 24 by 26. | `07:E86F`, `07:E923`, `07:EBFC` |
| Collision data | $06:E10E | 20 | Two ten-byte records. The first center is (0,0) with radii 9 by 6. The second is (-2,0) before reflection with radii 6 by 9. Each repeats its geometry in the terrain half with inset 3. | `07:E9F9`, `07:EB44` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `07:E85B` | `26 ED` | `07` | `07:ED26` | `07:E85A` | Read follower properties. |
| `07:E87D` | `90 C6 08` | encoded | `08:C690` | `07:E87C` | Choose script 3 before the first parent comparison. |
| `07:E90F` | `26 ED` | `07` | `07:ED26` | `07:E90E` | Read follower properties. |
| `07:E931` | `90 C6 08` | encoded | `08:C690` | `07:E930` | Choose script 10 before the first parent comparison. |
| `07:EBE8` | `26 ED` | `07` | `07:ED26` | `07:EBE7` | Read follower properties. |
| `07:EC0A` | `90 C6 08` | encoded | `08:C690` | `07:EC09` | Choose script 3 before the first parent comparison. |
| `80:FA6B` | `1A FB` | `80` | `80:FB1A` | `80:D1BE` | Family $1A uses this program-bank word in the projectile dispatcher. |
| `80:FB1B` | `38 E8 07` | encoded | `07:E838` | `80:FB1A` | Dispatch the five Flame Stag projectile roles through their common entry. |
| `07:E841` | `4B E8` | `07` | `07:E84B` | `07:E83D` | Dash follower. Use the low nibble as the byte offset. |
| `07:E843` | `01 E9` | `07` | `07:E901` | `07:E83D` | Wall rise follower. Use the low nibble as the byte offset. |
| `07:E845` | `77 E9` | `07` | `07:E977` | `07:E83D` | First volley shot. Use the low nibble as the byte offset. |
| `07:E847` | `A2 EA` | `07` | `07:EAA2` | `07:E83D` | Second volley shot. Use the low nibble as the byte offset. |
| `07:E849` | `D4 EB` | `07` | `07:EBD4` | `07:E83D` | Grab follower. Use the low nibble as the byte offset. |
| `07:E850` | `56 E8` | `07` | `07:E856` | `07:E84D` | Setup at state 0. |
| `07:E852` | `80 E8` | `07` | `07:E880` | `07:E84D` | Windup at state 2. |
| `07:E854` | `BE E8` | `07` | `07:E8BE` | `07:E84D` | Dash rush at state 4. |
| `07:E906` | `0A E9` | `07` | `07:E90A` | `07:E903` | Setup at state 0. |
| `07:E908` | `34 E9` | `07` | `07:E934` | `07:E903` | Rise at state 2. |
| `07:E989` | `91 E9` | `07` | `07:E991` | `07:E979` | Setup at state 0. |
| `07:E98B` | `C4 E9` | `07` | `07:E9C4` | `07:E979` | First marker at state 2. |
| `07:E98D` | `1C EA` | `07` | `07:EA1C` | `07:E979` | Falling flight at state 4. |
| `07:E98F` | `6A EA` | `07` | `07:EA6A` | `07:E979` | Horizontal slide at state 6. |
| `07:EAB4` | `BE EA` | `07` | `07:EABE` | `07:EAA4` | Setup at state 0. |
| `07:EAB6` | `F1 EA` | `07` | `07:EAF1` | `07:EAA4` | Initial marker at state 2. |
| `07:EAB8` | `17 EB` | `07` | `07:EB17` | `07:EAA4` | Second marker at state 4. |
| `07:EABA` | `67 EB` | `07` | `07:EB67` | `07:EAA4` | Ascending flight at state 6. |
| `07:EABC` | `A6 EB` | `07` | `07:EBA6` | `07:EAA4` | Wall climb at state 8. |
| `07:EBD9` | `E3 EB` | `07` | `07:EBE3` | `07:EBD6` | Setup at state 0. |
| `07:EBDB` | `0D EC` | `07` | `07:EC0D` | `07:EBD6` | Windup at state 2. |
| `07:EBDD` | `4B EC` | `07` | `07:EC4B` | `07:EBD6` | Rush at state 4. |
| `07:EBDF` | `98 EC` | `07` | `07:EC98` | `07:EBD6` | Capture and lift at state 6. |
| `07:EBE1` | `E2 EC` | `07` | `07:ECE2` | `07:EBD6` | Final phase at state 8. |
| `80:CED5` | `5A D1` | `80` | `80:D15A` | `80:CED4` | Process the attack pool. |
| `80:CEEF` | `C1 D1` | `80` | `80:D1C1` | `80:CEEE` | Run the pool that includes the Flame Stag body. |
| `80:D167` | `AA D1` | `80` | `80:D1AA` | `80:D166` | Enter via coordinate snapshot. |
| `80:D18B` | `B4 D1` | `80` | `80:D1B4` | `80:D18A` | A negative header dispatches after the snapshot stores. |
| `04:C460` | `1C DB 00` | encoded | `00:DB1C` | `04:C45F` | Probe for a free projectile. The allocator returns X16. |
| `04:C5B7` | `1C DB 00` | encoded | `00:DB1C` | `04:C5B6` | Probe once for the rising flame. |
| `04:C62F` | `1C DB 00` | encoded | `00:DB1C` | `04:C62E` | Look for an empty projectile record at the firing point. |
| `04:C686` | `1C DB 00` | encoded | `00:DB1C` | `04:C685` | Attempt the second projectile allocation, returning in X16. |
| `04:C6F5` | `1C DB 00` | encoded | `00:DB1C` | `04:C6F4` | Get a projectile slot with X16 on return. |
| `07:E99F` | `47 ED` | `07` | `07:ED47` | `07:E99E` | Use the common shot attribute setup. |
| `07:EACC` | `47 ED` | `07` | `07:ED47` | `07:EACB` | Use the same shot attribute setup. |
| `07:E8E8` | `67 DB 00` | encoded | `00:DB67` | `07:E8E7` | Clear immediately when the owner leaves the rush. |
| `07:E8EF` | `52 D7 08` | encoded | `08:D752` | `07:E8EE` | Attempt contact on every retained visit. |
| `07:E8F3` | `73 C6 08` | encoded | `08:C673` | `07:E8F2` | Advance script control. |
| `07:E8FD` | `59 D8 00` | encoded | `00:D859` | `07:E8FC` | Submit on even visits of the global counter. |
| `07:E981` | `B8 C9 08` | encoded | `08:C9B8` | `07:E980` | Process pending changes for a surviving shot. |
| `07:EA1D` | `8D D9 00` | encoded | `00:D98D` | `07:EA1C` | Apply gravity before motion. |
| `07:EA21` | `5E CD 08` | encoded | `08:CD5E` | `07:EA20` | Resolve terrain. |
| `07:EA57` | `13 D8 00` | encoded | `00:D813` | `07:EA56` | Check the wider removal window. |
| `07:EA6B` | `AF D9 00` | encoded | `00:D9AF` | `07:EA6A` | Integrate velocity alone. |
| `07:EB68` | `A0 D9 00` | encoded | `00:D9A0` | `07:EB67` | Add acceleration before motion. |
| `07:EBAB` | `5E CD 08` | encoded | `08:CD5E` | `07:EBAA` | Resolve terrain for the first time. |
| `07:EBAF` | `5E CD 08` | encoded | `08:CD5E` | `07:EBAE` | Resolve it again using the first pass's corrected position. The terrain service rebuilds the low status byte. |
| `07:EC57` | `10 ED` | `07` | `07:ED10` | `07:EC56` | Other actions jump to the shared release site, here with X16. |
| `07:E870` | `04 E1` | `06` | `06:E104` | `07:E86F` | Bank $06 descriptor address loaded as a whole word and stored at +$20. |
| `07:E924` | `09 E1` | `06` | `06:E109` | `07:E923` | Bank $06 descriptor address loaded as a whole word and stored at +$20. |
| `07:EBFD` | `04 E1` | `06` | `06:E104` | `07:EBFC` | Bank $06 descriptor address loaded as a whole word and stored at +$20. |
| `07:E9FA` | `0E E1` | `06` | `06:E10E` | `07:E9F9` | Bank $06 descriptor address loaded as a whole word and stored at +$20. |
| `07:EB45` | `18 E1` | `06` | `06:E118` | `07:EB44` | Bank $06 descriptor address loaded as a whole word and stored at +$20. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:CED4

Ordinary schedule before the boss.

```asm
; Source    M   X   Instruction       Interpretation
80:CED4   8   8   JSR $D15A         ; Process the attack pool.
80:CED7   8   8   LDX $1F28
80:CEDA   8   8   BEQ $80:CEE1      ; Choose the intermediate pass.
80:CEDC   8   8   JSR $CFC3
80:CEDF   8   8   BRA $80:CEE4      ; Both paths converge at $CEE4.
```

### 80:CEE1

Choose the enemy scan.

```asm
; Source    M   X   Instruction       Interpretation
80:CEE1   8   8   JSR $CFA1
80:CEE4   8   8   LDA $1F27
80:CEE7   8   8   BEQ $80:CEEE      ; Zero selects the ordinary enemy update.
80:CEE9   8   8   JSR $D1E3         ; Otherwise perform a restricted enemy scan.
80:CEEC   8   8   BRA $80:CEF1
```

### 80:CEEE

Ordinary enemy processing after the projectile scan.

```asm
; Source    M   X   Instruction       Interpretation
80:CEEE   8   8   JSR $D1C1         ; Run the pool that includes the Flame Stag body.
```

### 04:CA15

Other contributor to the shared count.

```asm
; Source    M   X   Instruction       Interpretation
04:CA15   8   8   LDA #$02
04:CA17   8   8   STA $01
04:CA19   8   8   LDA $7FCD93
04:CA1D   8   8   INC A
04:CA1E   8   8   STA $7FCD93       ; The separate trail controller also increments $7F:CD93.
```

### 08:D752

Contact entry before the current submission call.

```asm
; Source    M   X   Instruction       Interpretation
08:D752   8   8   REP #$10
08:D754   8  16   LDA $27
08:D756   8  16   BEQ $08:D7D0      ; A zero damage byte bypasses this path.
08:D758   8  16   LDA $0E
08:D75A   8  16   BEQ $08:D795      ; A zero prior eligibility byte suppresses the check.
08:D75C   8  16   LDA $1F1D
08:D75F   8  16   BNE $08:D795      ; The player lock is another guard.
```

### 80:D1BA

Select a projectile family by its local ID.

```asm
; Source    M   X   Instruction       Interpretation
80:D1BA   8   8   LDA $0A           ; Load ID $1A with the projectile slot as direct page.
80:D1BC   8   8   ASL A             ; Double the ID to byte offset $34.
80:D1BD   8   8   TAX
80:D1BE   8   8   JMP ($FA37,X)     ; Jump through the bank $80 word at $FA6B. This pool has no direct stage placement family.
```

### 80:FB1A

Cross into bank $07 with the projectile slot active.

```asm
; Source    M   X   Instruction       Interpretation
80:FB1A   8   8   JSL $07E838       ; Dispatch the five Flame Stag projectile roles through their common entry.
80:FB1E   8   8   RTS               ; Return to the projectile slot loop.
```

### 07:E838

Select a role using the low nibble of the producer's parameter.

```asm
; Source    M   X   Instruction       Interpretation
07:E838   8   8   LDA $0B
07:E83A   8   8   AND #$0F          ; The high nibble does not participate in the role lookup.
07:E83C   8   8   TAX               ; Use the low nibble unchanged. There is no doubling or validation.
07:E83D   8   8   JSR ($E841,X)     ; Indexed words at $07:E841 cover the five produced byte offsets 0, 2, 4, 6 and 8. Odd offsets or values above 8 are outside the verified contract.
07:E840   8   8   RTL               ; Return to the bridge after the role routine's RTS.
```

### 80:D1AA

Snapshot the projectile's current coordinates before calling its family.

```asm
; Source    M   X   Instruction       Interpretation
80:D1AA   8   8   REP #$20
80:D1AC  16   8   LDA $05
80:D1AE  16   8   STA $22           ; Save integer X at +$22.
80:D1B0  16   8   LDA $08
80:D1B2  16   8   STA $24           ; Save integer Y at +$24.
80:D1B4  16   8   SEP #$20
80:D1B6   8   8   LDA #$80
80:D1B8   8   8   TRB $0E           ; Clear bit 7 of +$0E before dispatch.
```

### 00:DB1C

Search for a free attack slot with A16 and X16.

```asm
; Source    M   X   Instruction       Interpretation
00:DB1C   8   8   REP #$30
00:DB1E  16  16   LDX #$1318        ; First of eight $40-byte records, starting at $1318.
00:DB21  16  16   LDA $0000,X       ; Test header and state as one word.
00:DB24  16  16   BEQ $00:DAFF      ; A zero word takes the shared success exit. The search itself does not reserve the slot.
00:DB26  16  16   TXA
00:DB27  16  16   CLC
00:DB28  16  16   ADC #$0040        ; Advance one slot.
00:DB2B  16  16   TAX
00:DB2C  16  16   CPX #$1518
00:DB2F  16  16   BCC $00:DB21      ; Stop at $1518 exclusive.
00:DB31  16  16   SEP #$20
00:DB33   8  16   LDA #$01          ; Exhaustion returns nonzero A8 and X16.
00:DB35   8  16   RTL
```

### 00:DAFF

Signal allocation success.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Return with Z set, A8 and X16 at the free record.
00:DB01   8  16   RTL
```

### 07:E84B

Dispatch the dash follower.

```asm
; Source    M   X   Instruction       Interpretation
07:E84B   8   8   LDX $01
07:E84D   8   8   JMP ($E850,X)     ; Use state offsets 0, 2 and 4 for setup, windup and rush.
```

### 07:E901

Dispatch the wall-rise follower.

```asm
; Source    M   X   Instruction       Interpretation
07:E901   8   8   LDX $01
07:E903   8   8   JMP ($E906,X)     ; Use offsets 0 and 2 for setup and tracking.
```

### 07:EBD4

Dispatch the grab follower.

```asm
; Source    M   X   Instruction       Interpretation
07:EBD4   8   8   LDX $01
07:EBD6   8   8   JMP ($EBD9,X)     ; Five bank $07 words use offsets 0 through 8 in steps of two.
```

### 07:E880

Dash windup and common update.

```asm
; Source    M   X   Instruction       Interpretation
07:E880   8   8   REP #$30
07:E882  16  16   LDX $37           ; Dereference the parent slot word with X16.
07:E884  16  16   LDA #$0040
07:E887  16  16   TRB $11
07:E889  16  16   LDA $0011,X
07:E88C  16  16   AND #$0040
07:E88F  16  16   TSB $11           ; Replace only facing bit 6 of the follower's attributes.
07:E891  16  16   REP #$20
07:E893  16  16   LDA $0005,X
07:E896  16  16   STA $05           ; Copy the owner's integer X.
07:E898  16  16   LDA $0008,X
07:E89B  16  16   STA $08           ; Copy integer Y.
07:E89D  16  16   LDA $0002,X
07:E8A0  16  16   CMP #$0206        ; Test action 6 and phase 2 as a packed little-endian word.
07:E8A3  16  16   SEP #$20
07:E8A5   8  16   BEQ $07:E8B3      ; Matching windup retains the current script.
07:E8A7   8  16   SEP #$10
07:E8A9   8   8   LDA #$04
07:E8AB   8   8   STA $01           ; Any mismatch advances to state 4 without checking for action 6 again here.
07:E8AD   8   8   LDA #$09
07:E8AF   8   8   JSL $08C690       ; Select script 9.
07:E8B3   8   8   SEP #$10          ; Normalize both paths to X8.
07:E8B5   8   8   JSL $08C673       ; Advance control on the same update.
07:E8B9   8   8   JSL $00D859       ; Submit the follower.
07:E8BD   8   8   RTS
```

### 07:E8BE

Dash rush tracking and cancellation.

```asm
; Source    M   X   Instruction       Interpretation
07:E8BE   8   8   REP #$30
07:E8C0  16  16   LDX $37           ; Follow the same owner pointer.
07:E8C2  16  16   LDA #$0040
07:E8C5  16  16   TRB $11
07:E8C7  16  16   LDA $0011,X
07:E8CA  16  16   AND #$0040
07:E8CD  16  16   TSB $11           ; Refresh facing.
07:E8CF  16  16   REP #$20
07:E8D1  16  16   LDA $0005,X
07:E8D4  16  16   STA $05           ; Follow owner X.
07:E8D6  16  16   LDA $0008,X
07:E8D9  16  16   STA $08           ; Follow owner Y.
07:E8DB  16  16   LDA $0002,X
07:E8DE  16  16   CMP #$0406
07:E8E1  16  16   SEP #$20
07:E8E3   8  16   BEQ $07:E8EC      ; Remain active only for owner word $0406.
07:E8E5   8  16   SEP #$10
07:E8E7   8   8   JSL $00DB67       ; Clear immediately when the owner leaves the rush.
07:E8EB   8   8   RTS
```

### 07:E934

Wall-rise tracking and cancellation.

```asm
; Source    M   X   Instruction       Interpretation
07:E934   8   8   REP #$30
07:E936  16  16   LDX $37           ; Load the owner index.
07:E938  16  16   LDA #$0040
07:E93B  16  16   TRB $11
07:E93D  16  16   LDA $0011,X
07:E940  16  16   AND #$0040
07:E943  16  16   TSB $11           ; Refresh facing bit 6.
07:E945  16  16   REP #$20
07:E947  16  16   LDA $0005,X
07:E94A  16  16   STA $05           ; Copy owner X.
07:E94C  16  16   LDA $0008,X
07:E94F  16  16   STA $08           ; Copy owner Y.
07:E951  16  16   LDA $0002,X
07:E954  16  16   CMP #$0608
07:E957  16  16   SEP #$20
07:E959   8  16   BEQ $07:E962      ; Stay active only while the owner has action 8 and phase 6.
07:E95B   8  16   SEP #$10
07:E95D   8   8   JSL $00DB67       ; Clear the follower immediately on mismatch.
07:E961   8   8   RTS
```

### 07:EC0D

Grab windup.

```asm
; Source    M   X   Instruction       Interpretation
07:EC0D   8   8   REP #$30
07:EC0F  16  16   LDX $37           ; Read the boss slot pointer.
07:EC11  16  16   LDA #$0040
07:EC14  16  16   TRB $11
07:EC16  16  16   LDA $0011,X
07:EC19  16  16   AND #$0040
07:EC1C  16  16   TSB $11           ; Copy facing.
07:EC1E  16  16   REP #$20
07:EC20  16  16   LDA $0005,X
07:EC23  16  16   STA $05           ; Follow boss X.
07:EC25  16  16   LDA $0008,X
07:EC28  16  16   STA $08           ; Follow boss Y.
07:EC2A  16  16   LDA $0002,X
07:EC2D  16  16   CMP #$020C
07:EC30  16  16   SEP #$20
07:EC32   8  16   BEQ $07:EC40      ; Retain the windup script while owner word is $020C.
07:EC34   8  16   SEP #$10
07:EC36   8   8   LDA #$04
07:EC38   8   8   STA $01           ; Any mismatch enters state 4.
07:EC3A   8   8   LDA #$09
07:EC3C   8   8   JSL $08C690       ; Select script 9 for the next phase.
07:EC40   8   8   SEP #$10
07:EC42   8   8   JSL $08C673       ; Advance control even on the script-selection visit.
07:EC46   8   8   JSL $00D859       ; Submit the follower.
07:EC4A   8   8   RTS
```

### 07:EC4B

Check the grab action before looking for a phase change.

```asm
; Source    M   X   Instruction       Interpretation
07:EC4B   8   8   REP #$10
07:EC4D   8  16   LDX $37           ; Load the parent index.
07:EC4F   8  16   LDA $0002,X
07:EC52   8  16   CMP #$0C
07:EC54   8  16   BEQ $07:EC59      ; Continue only for action $0C.
07:EC56   8  16   JMP $ED10         ; Other actions jump to the shared release site, here with X16.
```

### 07:EC98

Follow the lift and check for the final phase.

```asm
; Source    M   X   Instruction       Interpretation
07:EC98   8   8   REP #$10
07:EC9A   8  16   LDX $37
07:EC9C   8  16   LDA $0002,X
07:EC9F   8  16   CMP #$0C
07:ECA1   8  16   BNE $07:ED10      ; Leave if the parent action is no longer $0C.
07:ECA3   8  16   LDA #$40
07:ECA5   8  16   TRB $11
07:ECA7   8  16   LDA $0011,X
07:ECAA   8  16   AND #$40
07:ECAC   8  16   TSB $11           ; Update facing.
07:ECAE   8  16   REP #$20
07:ECB0  16  16   LDA $0005,X
07:ECB3  16  16   STA $05           ; Copy X.
07:ECB5  16  16   LDA $0008,X
07:ECB8  16  16   STA $08           ; Copy Y.
07:ECBA  16  16   LDA $0002,X
07:ECBD  16  16   CMP #$0E0C
07:ECC0  16  16   SEP #$20
07:ECC2   8  16   BNE $07:ECD1      ; A word other than $0E0C skips the final transition.
07:ECC4   8  16   SEP #$10
07:ECC6   8   8   LDA #$08
07:ECC8   8   8   STA $01           ; Move to state 8.
07:ECCA   8   8   LDA #$13
07:ECCC   8   8   JSL $08C690       ; Select script $13 and return immediately without taking the ordinary update tail.
07:ECD0   8   8   RTS
```

### 07:ECE2

Keep the last follower only during parent phase $0E.

```asm
; Source    M   X   Instruction       Interpretation
07:ECE2   8   8   REP #$10
07:ECE4   8  16   LDX $37
07:ECE6   8  16   LDA $0002,X
07:ECE9   8  16   CMP #$0C
07:ECEB   8  16   BNE $07:ED10      ; A change of action also goes straight to the shared clear.
07:ECED   8  16   LDA #$40
07:ECEF   8  16   TRB $11
07:ECF1   8  16   LDA $0011,X
07:ECF4   8  16   AND #$40
07:ECF6   8  16   TSB $11           ; Copy facing bit 6.
07:ECF8   8  16   REP #$20
07:ECFA  16  16   LDA $0005,X
07:ECFD  16  16   STA $05           ; Copy X.
07:ECFF  16  16   LDA $0008,X
07:ED02  16  16   STA $08           ; Copy Y.
07:ED04  16  16   LDA $0002,X
07:ED07  16  16   CMP #$0E0C
07:ED0A  16  16   SEP #$20
07:ED0C   8  16   BEQ $07:ED15      ; A matching packed state $0E0C still updates the follower.
07:ED0E   8  16   SEP #$10          ; Normalize indices on the phase-mismatch path.
```

### 07:ED10

Shared grab retirement.

```asm
; Source    M   X   Instruction       Interpretation
07:ED10   8   8   JSL $00DB67       ; Clear the record. Action failure also reaches this call with X16. The displayed width follows the phase mismatch at $ED0E.
07:ED14   8   8   RTS
```

### 07:ED26

Set follower attributes from the live slot and the power flag.

```asm
; Source    M   X   Instruction       Interpretation
07:ED26   8   8   LDA $7F825D
07:ED2A   8   8   STA $18           ; Cache the base property read from $7F:825D.
07:ED2C   8   8   LDA $11
07:ED2E   8   8   AND #$C0          ; Keep the two high attribute bits.
07:ED30   8   8   ORA $7F835D       ; Combine the other live property with those bits.
07:ED34   8   8   CLC
07:ED35   8   8   ADC #$02
07:ED37   8   8   STA $11           ; Store the result after an addition of two.
07:ED39   8   8   LDA $7FCD91
07:ED3D   8   8   BEQ $07:ED46      ; A zero power flag at $7F:CD91 skips the extra adjustment.
07:ED3F   8   8   LDA $11
07:ED41   8   8   CLC
07:ED42   8   8   ADC #$02
07:ED44   8   8   STA $11           ; A nonzero flag adds two more.
07:ED46   8   8   RTS
```

### 04:C45F

Dash requests a slot before the windup.

```asm
; Source    M   X   Instruction       Interpretation
04:C45F   8   8   JSL $00DB1C       ; Probe for a free projectile. The allocator returns X16.
```

### 04:C463

Start the dash only on successful allocation.

```asm
; Source    M   X   Instruction       Interpretation
04:C463   8  16   BNE $04:C488      ; A full pool skips the windup and leaves the allocation phase selected.
04:C465   8  16   DEC $0000,X       ; Decrement the free header to $FF.
04:C468   8  16   LDA #$1A
04:C46A   8  16   STA $000A,X       ; Store family $1A.
04:C46D   8  16   STZ $000B,X       ; Role zero selects the dash follower.
04:C470   8  16   REP #$20
04:C472  16  16   TDC
04:C473  16  16   STA $0037,X       ; Save the parent's direct page as an unaligned owner word.
04:C476  16  16   SEP #$30
04:C478   8   8   LDA #$02
04:C47A   8   8   STA $03           ; Select boss phase 2.
04:C47C   8   8   LDA #$02
04:C47E   8   8   JSL $08C690
04:C482   8   8   LDA #$14
04:C484   8   8   STA $34           ; Load a 20-visit windup timer.
04:C486   8   8   BRA $04:C48B      ; Join the windup path.
```

### 04:C488

Dash allocation failure.

```asm
; Source    M   X   Instruction       Interpretation
04:C488   8  16   SEP #$10          ; Restore X8 before returning to retry.
04:C48A   8   8   RTS
```

### 04:C5B6

Request a rise follower after the parent has changed phase.

```asm
; Source    M   X   Instruction       Interpretation
04:C5B6   8   8   JSL $00DB1C       ; Probe once for the rising flame.
```

### 04:C5BA

Rise allocation stores a positive header.

```asm
; Source    M   X   Instruction       Interpretation
04:C5BA   8  16   BNE $04:C5A1      ; Failure branches to the parent's script update at $04:C5A1. There is no rollback here.
04:C5BC   8  16   INC $0000,X       ; Increment the empty header to 1. This differs from the negative headers of the other four requests.
04:C5BF   8  16   LDA #$1A
04:C5C1   8  16   STA $000A,X       ; Store family $1A.
04:C5C4   8  16   LDA #$02
04:C5C6   8  16   STA $000B,X       ; Store role 2.
04:C5C9   8  16   REP #$20
04:C5CB  16  16   TDC
04:C5CC  16  16   STA $0037,X       ; Store the boss base for tracking.
04:C5CF  16  16   SEP #$30          ; Return to byte widths for parent motion.
```

### 04:C62E

First volley request.

```asm
; Source    M   X   Instruction       Interpretation
04:C62E   8   8   JSL $00DB1C       ; Look for an empty projectile record at the firing point.
```

### 04:C632

Copy the initial facing and position for the first independent shot.

```asm
; Source    M   X   Instruction       Interpretation
04:C632   8  16   BNE $04:C65E      ; Failure skips initialization and the success cue. Continue at the parent script test with X16.
04:C634   8  16   DEC $0000,X       ; Mark the header $FF.
04:C637   8  16   LDA #$1A
04:C639   8  16   STA $000A,X       ; Assign family $1A.
04:C63C   8  16   LDA #$04
04:C63E   8  16   STA $000B,X       ; Assign role 4.
04:C641   8  16   LDA $11
04:C643   8  16   STA $0011,X       ; Copy attributes including facing.
04:C646   8  16   REP #$20
04:C648  16  16   TDC
04:C649  16  16   STA $0037,X       ; Store the parent word even though the shot will use its own coordinates.
04:C64C  16  16   LDA $05
04:C64E  16  16   STA $0005,X       ; Copy integer X.
04:C651  16  16   LDA $08
04:C653  16  16   STA $0008,X       ; Copy integer Y.
04:C656  16  16   SEP #$30
04:C658   8   8   LDA #$73
04:C65A   8   8   JSL $00851E       ; Issue the control cue only after a successful spawn.
```

### 04:C65E

Continue the parent's volley after the first request.

```asm
; Source    M   X   Instruction       Interpretation
04:C65E   8   8   LDA $0F
04:C660   8   8   BPL $04:C66C      ; A nonterminal script continues directly to advancement.
04:C662   8   8   LDA #$04
04:C664   8   8   STA $03           ; Select the inter-shot delay phase.
04:C666   8   8   LDA #$1E
04:C668   8   8   STA $34           ; Set the delay to 30.
04:C66A   8   8   STZ $35           ; Clear the additional delay byte.
04:C66C   8   8   JSL $08C673       ; Advance the parent script. The failure branch can also enter this path with X16.
04:C670   8   8   RTS
```

### 04:C671

Guard the second request by both timer and shared occupancy.

```asm
; Source    M   X   Instruction       Interpretation
04:C671   8   8   DEC $34
04:C673   8   8   BNE $04:C6B5      ; Leave early until the predecrement reaches zero.
04:C675   8   8   LDA $7FCD93
04:C679   8   8   BNE $04:C6B6      ; Nonzero occupancy takes the separate wait path.
04:C67B   8   8   LDA #$06
04:C67D   8   8   STA $03           ; Select phase 6 before allocation.
04:C67F   8   8   LDA #$07
04:C681   8   8   JSL $08C690       ; Change the boss script.
04:C685   8   8   JSL $00DB1C       ; Attempt the second projectile allocation, returning in X16.
```

### 04:C689

Initialize the second independent shot.

```asm
; Source    M   X   Instruction       Interpretation
04:C689   8  16   BNE $04:C6B5      ; Allocation failure returns without undoing phase 6. The failure path reaches RTS with X16.
04:C68B   8  16   DEC $0000,X       ; Mark the header $FF.
04:C68E   8  16   LDA #$1A
04:C690   8  16   STA $000A,X       ; Store family $1A.
04:C693   8  16   LDA #$06
04:C695   8  16   STA $000B,X       ; Store role 6.
04:C698   8  16   LDA $11
04:C69A   8  16   STA $0011,X       ; Copy facing attributes.
04:C69D   8  16   REP #$20
04:C69F  16  16   TDC
04:C6A0  16  16   STA $0037,X       ; Store the owner word.
04:C6A3  16  16   LDA $05
04:C6A5  16  16   STA $0005,X       ; Copy integer X.
04:C6A8  16  16   LDA $08
04:C6AA  16  16   STA $0008,X       ; Copy integer Y.
04:C6AD  16  16   SEP #$30
04:C6AF   8   8   LDA #$73
04:C6B1   8   8   JSL $00851E       ; Only a successful spawn issues the cue.
04:C6B5   8   8   RTS
```

### 04:C6F4

Attempt to reserve the grab follower before committing the windup.

```asm
; Source    M   X   Instruction       Interpretation
04:C6F4   8   8   JSL $00DB1C       ; Get a projectile slot with X16 on return.
```

### 04:C6F8

Commit grab windup and ownership together.

```asm
; Source    M   X   Instruction       Interpretation
04:C6F8   8  16   BNE $04:C71F      ; A full pool leaves the phase unchanged.
04:C6FA   8  16   DEC $0000,X       ; Mark the slot $FF.
04:C6FD   8  16   LDA #$1A
04:C6FF   8  16   STA $000A,X       ; Store family $1A.
04:C702   8  16   LDA #$08
04:C704   8  16   STA $000B,X       ; Store role 8.
04:C707   8  16   REP #$20
04:C709  16  16   TDC
04:C70A  16  16   STA $0037,X       ; Save the parent's direct page.
04:C70D  16  16   SEP #$30
04:C70F   8   8   LDA #$02
04:C711   8   8   STA $03           ; Begin phase 2.
04:C713   8   8   LDA #$02
04:C715   8   8   JSL $08C690
04:C719   8   8   LDA #$28
04:C71B   8   8   STA $34           ; Initialize the 40-visit windup counter.
04:C71D   8   8   BRA $04:C722      ; Continue into the windup.
```

### 04:C71F

Grab allocation failure.

```asm
; Source    M   X   Instruction       Interpretation
04:C71F   8  16   SEP #$10          ; Reset index width and return for another attempt.
04:C721   8   8   RTS
```

### 07:E977

First shot state machine followed by a live-slot guard.

```asm
; Source    M   X   Instruction       Interpretation
07:E977   8   8   LDX $01
07:E979   8   8   JSR ($E989,X)     ; Index four state words by the unscaled byte at +$01.
07:E97C   8   8   LDA $00
07:E97E   8   8   BEQ $07:E988      ; A cleared slot bypasses both services.
07:E980   8   8   JSL $08C9B8       ; Process pending changes for a surviving shot.
07:E984   8   8   JSL $00D859       ; Test the narrower presentation window and request submission.
07:E988   8   8   RTS
```

### 07:E991

Count the first shot when its controller starts.

```asm
; Source    M   X   Instruction       Interpretation
07:E991   8   8   LDA $7FCD93
07:E995   8   8   INC A
07:E996   8   8   STA $7FCD93       ; Increment the shared occupancy byte on initialization.
07:E99A   8   8   LDA #$02
07:E99C   8   8   STA $01           ; Schedule state 2 and continue into it now.
07:E99E   8   8   JSR $ED47         ; Use the common shot attribute setup.
07:E9A1   8   8   LDA #$00
07:E9A3   8   8   STA $12           ; Set class zero.
07:E9A5   8   8   LDA #$5E
07:E9A7   8   8   STA $10
07:E9A9   8   8   LDA #$02
07:E9AB   8   8   STA $26
07:E9AD   8   8   STA $27           ; Both contact bytes receive 2.
07:E9AF   8   8   STZ $28
07:E9B1   8   8   REP #$20
07:E9B3  16   8   LDA #$A5CB
07:E9B6  16   8   STA $31           ; Store the auxiliary directory offset.
07:E9B8  16   8   SEP #$20
07:E9BA   8   8   LDA #$59
07:E9BC   8   8   STA $16           ; Set control group $59.
07:E9BE   8   8   LDA #$00
07:E9C0   8   8   JSL $08C690       ; Select script zero.
```

### 07:E9C4

First shot windup, launch and possible cancellation.

```asm
; Source    M   X   Instruction       Interpretation
07:E9C4   8   8   LDA $0F
07:E9C6   8   8   BPL $07:EA04      ; A clear terminal bit skips launch but still advances control.
07:E9C8   8   8   LDA #$04
07:E9CA   8   8   STA $01           ; Schedule flight for the next dispatch.
07:E9CC   8   8   LDA #$01
07:E9CE   8   8   JSL $08C690       ; Select script 1 before moving the muzzle.
07:E9D2   8   8   REP #$20
07:E9D4  16   8   LDA #$FFEC
07:E9D7  16   8   BIT $10
07:E9D9  16   8   BVC $07:E9DE      ; Facing bit 6 clear chooses minus 20, set chooses plus 20.
07:E9DB  16   8   LDA #$0014
07:E9DE  16   8   CLC
07:E9DF  16   8   ADC $05
07:E9E1  16   8   STA $05           ; Commit the horizontal offset once.
07:E9E3  16   8   LDA $08
07:E9E5  16   8   CLC
07:E9E6  16   8   ADC #$0005
07:E9E9  16   8   STA $08           ; Move down by five pixels.
07:E9EB  16   8   LDA #$FB00
07:E9EE  16   8   BIT $10
07:E9F0  16   8   BVC $07:E9F5      ; Choose minus or plus five pixels per update using the same bit.
07:E9F2  16   8   LDA #$0500
07:E9F5  16   8   STA $1A           ; Set horizontal velocity.
07:E9F7  16   8   STZ $1C           ; Clear upward speed.
07:E9F9  16   8   LDA #$E10E
07:E9FC  16   8   STA $20           ; Install the first shot box.
07:E9FE  16   8   SEP #$20
07:EA00   8   8   LDA #$10
07:EA02   8   8   STA $1E           ; Set downward acceleration to 16 subpixels per visit.
07:EA04   8   8   JSL $08C673       ; Advance control on the launch visit too.
07:EA08   8   8   LDA $7FCD92
07:EA0C   8   8   BEQ $07:EA1B      ; A nonzero cancel flag enters the release path even after launch setup.
07:EA0E   8   8   LDA $7FCD93
07:EA12   8   8   DEC A
07:EA13   8   8   STA $7FCD93       ; Subtract one from shared occupancy.
07:EA17   8   8   JSL $00DB67       ; Clear the slot so the outer guard skips submission.
07:EA1B   8   8   RTS
```

### 07:EA1C

First shot in free flight.

```asm
; Source    M   X   Instruction       Interpretation
07:EA1C   8   8   JSL $00D98D       ; Apply gravity before motion.
07:EA20   8   8   JSL $08CD5E       ; Resolve terrain.
07:EA24   8   8   LDA $2B
07:EA26   8   8   AND #$03
07:EA28   8   8   BEQ $07:EA38      ; If neither horizontal side is blocked, check the floor next.
07:EA2A   8   8   LDA $7FCD93
07:EA2E   8   8   DEC A
07:EA2F   8   8   STA $7FCD93       ; Either wall retires this shot with priority over landing.
07:EA33   8   8   JSL $00DB67       ; Clear the slot.
07:EA37   8   8   RTS
```

### 07:EA38

Landing converts the shot to a horizontal slide.

```asm
; Source    M   X   Instruction       Interpretation
07:EA38   8   8   LDA $2B
07:EA3A   8   8   AND #$04
07:EA3C   8   8   BEQ $07:EA4E      ; No floor leaves the flight state unchanged.
07:EA3E   8   8   LDA #$06
07:EA40   8   8   STA $01           ; Set state 6.
07:EA42   8   8   LDA #$04
07:EA44   8   8   JSL $08C690       ; Choose script 4 on landing.
07:EA48   8   8   REP #$20
07:EA4A  16   8   STZ $1C           ; Zero vertical speed before the next update.
07:EA4C  16   8   SEP #$20
07:EA4E   8   8   JSL $08D752       ; Attempt contact after terrain correction.
07:EA52   8   8   JSL $08C673       ; Advance control.
07:EA56   8   8   JSL $00D813       ; Check the wider removal window.
07:EA5A   8   8   BCC $07:EA69      ; Carry clear preserves the shot.
07:EA5C   8   8   LDA $7FCD93
07:EA60   8   8   DEC A
07:EA61   8   8   STA $7FCD93       ; On exit decrease occupancy.
07:EA65   8   8   JSL $00DB67       ; Clear the shot.
07:EA69   8   8   RTS
```

### 07:EA6A

Slide without further gravity.

```asm
; Source    M   X   Instruction       Interpretation
07:EA6A   8   8   JSL $00D9AF       ; Integrate velocity alone.
07:EA6E   8   8   JSL $08CD5E       ; Resolve terrain again.
07:EA72   8   8   LDA $2B
07:EA74   8   8   AND #$03
07:EA76   8   8   BEQ $07:EA86      ; With both low bits clear continue to contact. No further floor test changes phase.
07:EA78   8   8   LDA $7FCD93
07:EA7C   8   8   DEC A
07:EA7D   8   8   STA $7FCD93       ; Wall impact removes one occupied count.
07:EA81   8   8   JSL $00DB67       ; Clear the slot.
07:EA85   8   8   RTS
```

### 07:EA86

Contact and culling during the slide.

```asm
; Source    M   X   Instruction       Interpretation
07:EA86   8   8   JSL $08D752       ; Attempt contact.
07:EA8A   8   8   JSL $08C673       ; Advance control.
07:EA8E   8   8   JSL $00D813       ; Apply wide bounds.
07:EA92   8   8   BCC $07:EAA1      ; Carry clear keeps the shot active.
07:EA94   8   8   LDA $7FCD93
07:EA98   8   8   DEC A
07:EA99   8   8   STA $7FCD93       ; Remove the count on exit.
07:EA9D   8   8   JSL $00DB67       ; Clear the slot.
07:EAA1   8   8   RTS
```

### 07:EAA2

Second shot dispatch with five local states.

```asm
; Source    M   X   Instruction       Interpretation
07:EAA2   8   8   LDX $01
07:EAA4   8   8   JSR ($EAB4,X)     ; Use the even byte offset without a shift.
07:EAA7   8   8   LDA $00
07:EAA9   8   8   BEQ $07:EAB3      ; A retired slot skips the two common services.
07:EAAB   8   8   JSL $08C9B8       ; Process pending changes.
07:EAAF   8   8   JSL $00D859       ; Test for submission separately from the wider flight bounds.
07:EAB3   8   8   RTS
```

### 07:EABE

Initialize the second shot.

```asm
; Source    M   X   Instruction       Interpretation
07:EABE   8   8   LDA $7FCD93
07:EAC2   8   8   INC A
07:EAC3   8   8   STA $7FCD93       ; Increment shared occupancy only now, after allocation.
07:EAC7   8   8   LDA #$02
07:EAC9   8   8   STA $01           ; Enter state 2 immediately.
07:EACB   8   8   JSR $ED47         ; Use the same shot attribute setup.
07:EACE   8   8   LDA #$00
07:EAD0   8   8   STA $12           ; Select class zero.
07:EAD2   8   8   LDA #$5E
07:EAD4   8   8   STA $10
07:EAD6   8   8   LDA #$02
07:EAD8   8   8   STA $26
07:EADA   8   8   STA $27           ; Copy the value 2 into both contact bytes.
07:EADC   8   8   STZ $28
07:EADE   8   8   REP #$20
07:EAE0  16   8   LDA #$A5CB
07:EAE3  16   8   STA $31           ; Set the auxiliary directory offset.
07:EAE5  16   8   SEP #$20
07:EAE7   8   8   LDA #$59
07:EAE9   8   8   STA $16           ; Set group $59.
07:EAEB   8   8   LDA #$02
07:EAED   8   8   JSL $08C690       ; Start at script 2.
```

### 07:EAF1

Wait for the first of two terminal markers.

```asm
; Source    M   X   Instruction       Interpretation
07:EAF1   8   8   LDA $0F
07:EAF3   8   8   BPL $07:EAFF      ; A nonnegative control byte skips the change.
07:EAF5   8   8   LDA #$04
07:EAF7   8   8   STA $01           ; Schedule state 4.
07:EAF9   8   8   LDA #$03
07:EAFB   8   8   JSL $08C690       ; Select script 3.
07:EAFF   8   8   JSL $08C673       ; Advance the current script even on the switching visit.
07:EB03   8   8   LDA $7FCD92
07:EB07   8   8   BEQ $07:EB16      ; A nonzero cancel flag retires this waiting shot.
07:EB09   8   8   LDA $7FCD93
07:EB0D   8   8   DEC A
07:EB0E   8   8   STA $7FCD93       ; Remove one occupancy count.
07:EB12   8   8   JSL $00DB67       ; Clear the slot.
07:EB16   8   8   RTS
```

### 07:EB17

Second marker and launch.

```asm
; Source    M   X   Instruction       Interpretation
07:EB17   8   8   LDA $0F
07:EB19   8   8   BPL $07:EB4F      ; Skip launch until the terminal bit appears.
07:EB1B   8   8   LDA #$06
07:EB1D   8   8   STA $01           ; Next dispatch enters free flight.
07:EB1F   8   8   LDA #$01
07:EB21   8   8   JSL $08C690       ; Select script 1.
07:EB25   8   8   REP #$20
07:EB27  16   8   LDA #$FFE4
07:EB2A  16   8   BIT $10
07:EB2C  16   8   BVC $07:EB31      ; Facing bit 6 selects minus or plus 28 pixels.
07:EB2E  16   8   LDA #$001C
07:EB31  16   8   CLC
07:EB32  16   8   ADC $05
07:EB34  16   8   STA $05           ; Shift integer X once. Integer Y is unchanged.
07:EB36  16   8   LDA #$FB00
07:EB39  16   8   BIT $10
07:EB3B  16   8   BVC $07:EB40      ; Choose minus or plus five pixels per update.
07:EB3D  16   8   LDA #$0500
07:EB40  16   8   STA $1A           ; Store horizontal speed.
07:EB42  16   8   STZ $1C           ; Clear vertical speed.
07:EB44  16   8   LDA #$E118
07:EB47  16   8   STA $20           ; Install the second shot box.
07:EB49  16   8   SEP #$20
07:EB4B   8   8   LDA #$28
07:EB4D   8   8   STA $1E           ; Set upward acceleration to 40 subpixels per visit.
07:EB4F   8   8   JSL $08C673       ; Advance the current script.
07:EB53   8   8   LDA $7FCD92
07:EB57   8   8   BEQ $07:EB66      ; The final startup visit still accepts cancellation.
07:EB59   8   8   LDA $7FCD93
07:EB5D   8   8   DEC A
07:EB5E   8   8   STA $7FCD93       ; Remove one count.
07:EB62   8   8   JSL $00DB67       ; Clear the slot.
07:EB66   8   8   RTS
```

### 07:EB67

Second shot accelerates upward until it reaches a wall.

```asm
; Source    M   X   Instruction       Interpretation
07:EB67   8   8   JSL $00D9A0       ; Add acceleration before motion.
07:EB6B   8   8   JSL $08CD5E       ; Correct terrain.
07:EB6F   8   8   LDA $2B
07:EB71   8   8   AND #$03
07:EB73   8   8   BEQ $07:EB8A      ; No horizontal hit skips conversion.
07:EB75   8   8   LDA #$08
07:EB77   8   8   STA $01           ; A side hit schedules state 8.
07:EB79   8   8   LDA #$05
07:EB7B   8   8   JSL $08C690       ; Select script 5.
07:EB7F   8   8   REP #$20
07:EB81  16   8   LDA #$0500
07:EB84  16   8   STA $1C           ; Set upward speed to five pixels per update.
07:EB86  16   8   STZ $1A           ; Stop horizontal motion.
07:EB88  16   8   SEP #$20
07:EB8A   8   8   JSL $08D752       ; Attempt contact even on conversion.
07:EB8E   8   8   JSL $08C673       ; Advance control.
07:EB92   8   8   JSL $00D813       ; Check broad bounds.
07:EB96   8   8   BCC $07:EBA5      ; Keep the shot while carry is clear.
07:EB98   8   8   LDA $7FCD93
07:EB9C   8   8   DEC A
07:EB9D   8   8   STA $7FCD93       ; Decrease occupancy on exit.
07:EBA1   8   8   JSL $00DB67       ; Clear the slot.
07:EBA5   8   8   RTS
```

### 07:EBA6

Climb using constant speed and two separate terrain calls.

```asm
; Source    M   X   Instruction       Interpretation
07:EBA6   8   8   JSL $00D9AF       ; Integrate once without acceleration.
07:EBAA   8   8   JSL $08CD5E       ; Resolve terrain for the first time.
07:EBAE   8   8   JSL $08CD5E       ; Resolve it again using the first pass's corrected position. The terrain service rebuilds the low status byte.
07:EBB2   8   8   LDA $2B
07:EBB4   8   8   AND #$0C
07:EBB6   8   8   BNE $07:EBC6      ; Either vertical bit after the second test retires the shot before contact.
07:EBB8   8   8   JSL $08D752       ; Attempt contact.
07:EBBC   8   8   JSL $08C673       ; Advance control.
07:EBC0   8   8   JSL $00D813       ; Check removal bounds.
07:EBC4   8   8   BCC $07:EBD3      ; Keep the shot on a clear carry.
07:EBC6   8   8   LDA $7FCD93
07:EBCA   8   8   DEC A
07:EBCB   8   8   STA $7FCD93       ; Terrain and window failures share one occupancy decrement.
07:EBCF   8   8   JSL $00DB67       ; Retire the slot.
07:EBD3   8   8   RTS
```

### 07:ED47

Shot attribute setup.

```asm
; Source    M   X   Instruction       Interpretation
07:ED47   8   8   LDA $7F825E
07:ED4B   8   8   STA $18           ; Save the live base property for slot $5E.
07:ED4D   8   8   LDA $11
07:ED4F   8   8   AND #$C0
07:ED51   8   8   ORA $7F835E
07:ED55   8   8   CLC
07:ED56   8   8   ADC #$02
07:ED58   8   8   STA $11           ; Keep the two high attribute bits and add two to the merged result.
07:ED5A   8   8   LDA $7FCD91
07:ED5E   8   8   BEQ $07:ED46      ; If the power byte is zero return through $07:ED46.
07:ED60   8   8   LDA $11
07:ED62   8   8   CLC
07:ED63   8   8   ADC #$02
07:ED65   8   8   STA $11           ; Apply the extra adjustment when powered.
07:ED67   8   8   RTS
```

### 07:E8EC

Active dash rush.

```asm
; Source    M   X   Instruction       Interpretation
07:E8EC   8  16   SEP #$10
07:E8EE   8   8   JSL $08D752       ; Attempt contact on every retained visit.
07:E8F2   8   8   JSL $08C673       ; Advance script control.
07:E8F6   8   8   LDA $09CC
07:E8F9   8   8   LSR A
07:E8FA   8   8   BCS $07:E900      ; Odd global updates skip submission only.
07:E8FC   8   8   JSL $00D859       ; Submit on even visits of the global counter.
07:E900   8   8   RTS
```

### 07:E962

Retained rising flame.

```asm
; Source    M   X   Instruction       Interpretation
07:E962   8  16   SEP #$10
07:E964   8   8   JSL $08D752       ; Check contact regardless of parity.
07:E968   8   8   JSL $08C673       ; Advance the script.
07:E96C   8   8   LDA $09CC
07:E96F   8   8   LSR A
07:E970   8   8   BCS $07:E976      ; Odd global updates skip submission.
07:E972   8   8   JSL $00D859       ; Submit only on even global counts.
07:E976   8   8   RTS
```

### 07:EC59

Track grab during the rush.

```asm
; Source    M   X   Instruction       Interpretation
07:EC59   8  16   LDA #$40
07:EC5B   8  16   TRB $11
07:EC5D   8  16   LDA $0011,X
07:EC60   8  16   AND #$40
07:EC62   8  16   TSB $11           ; Refresh facing.
07:EC64   8  16   REP #$20
07:EC66  16  16   LDA $0005,X
07:EC69  16  16   STA $05           ; Copy X.
07:EC6B  16  16   LDA $0008,X
07:EC6E  16  16   STA $08           ; Copy Y.
07:EC70  16  16   LDA $0002,X
07:EC73  16  16   CMP #$040C
07:EC76  16  16   SEP #$20
07:EC78   8  16   BEQ $07:EC87      ; Packed owner state $040C takes the ordinary rush update.
07:EC7A   8  16   SEP #$10
07:EC7C   8   8   LDA #$06
07:EC7E   8   8   STA $01           ; Other phases of action $0C enter follower state 6.
07:EC80   8   8   LDA #$0A
07:EC82   8   8   JSL $08C690       ; Select script 10 and return without an advancement or submission.
07:EC86   8   8   RTS
```

### 07:EC87

Kept grab rush.

```asm
; Source    M   X   Instruction       Interpretation
07:EC87   8  16   SEP #$10
07:EC89   8   8   JSL $08C673       ; Advance without a player contact call.
07:EC8D   8   8   LDA $09CC
07:EC90   8   8   LSR A
07:EC91   8   8   BCS $07:EC97      ; Skip submission for odd counts.
07:EC93   8   8   JSL $00D859       ; Submit on even counts.
07:EC97   8   8   RTS
```

### 07:ECD1

Kept grab lift.

```asm
; Source    M   X   Instruction       Interpretation
07:ECD1   8  16   SEP #$10
07:ECD3   8   8   JSL $08C673       ; Advance without a contact call.
07:ECD7   8   8   LDA $09CC
07:ECDA   8   8   LSR A
07:ECDB   8   8   BCS $07:ECE1      ; Skip submission for odd counts.
07:ECDD   8   8   JSL $00D859       ; Submit on even counts.
07:ECE1   8   8   RTS
```

### 07:ED15

Kept final grab phase.

```asm
; Source    M   X   Instruction       Interpretation
07:ED15   8  16   SEP #$10
07:ED17   8   8   JSL $08C673       ; Advance without a contact call.
07:ED1B   8   8   LDA $09CC
07:ED1E   8   8   LSR A
07:ED1F   8   8   BCS $07:ED25      ; Skip submission for odd counts.
07:ED21   8   8   JSL $00D859       ; Submit on even counts.
07:ED25   8   8   RTS
```

### 80:D15A

Ordinary projectile loop.

```asm
; Source    M   X   Instruction       Interpretation
80:D15A   8   8   REP #$20
80:D15C  16   8   LDA #$1318
80:D15F  16   8   TCD               ; Each slot becomes the direct page.
80:D160  16   8   SEP #$30          ; Normalize byte widths before activity testing.
80:D162   8   8   LDA $00
80:D164   8   8   BEQ $80:D169      ; Skip empty slots.
80:D166   8   8   JSR $D1AA         ; Enter via coordinate snapshot.
80:D169   8   8   LDA $1F26
80:D16C   8   8   BNE $80:D197      ; Switch to restricted processing when $1F26 becomes nonzero.
80:D16E   8   8   REP #$21
80:D170  16   8   TDC
80:D171  16   8   ADC #$0040        ; Advance by $40 bytes.
80:D174  16   8   CMP #$1518
80:D177  16   8   BCC $80:D15F      ; Iterate up to $1518 exclusive.
80:D179  16   8   SEP #$30
80:D17B   8   8   RTS
```

### 80:D17C

Restricted projectile loop.

```asm
; Source    M   X   Instruction       Interpretation
80:D17C   8   8   REP #$20
80:D17E  16   8   LDA #$1318
80:D181  16   8   TCD
80:D182  16   8   SEP #$30
80:D184   8   8   LDA $00
80:D186   8   8   BEQ $80:D197      ; Skip empty slots.
80:D188   8   8   BPL $80:D18F      ; A positive header bypasses state dispatch.
80:D18A   8   8   JSR $D1B4         ; A negative header dispatches after the snapshot stores.
80:D18D   8   8   BRA $80:D197      ; Continue to the shared increment.
```

### 80:D18F

Restricted positive-header fallback and loop control.

```asm
; Source    M   X   Instruction       Interpretation
80:D18F   8   8   LDA $0E
80:D191   8   8   BPL $80:D197      ; Check the previous submission flag.
80:D193   8   8   JSL $00D859       ; Only retry presentation when bit 7 is set.
80:D197   8   8   LDA $1F26
80:D19A   8   8   BEQ $80:D169      ; A cleared gate returns to ordinary scanning.
80:D19C   8   8   REP #$21
80:D19E  16   8   TDC
80:D19F  16   8   ADC #$0040
80:D1A2  16   8   CMP #$1518
80:D1A5  16   8   BCC $80:D181      ; Continue at the next restricted slot.
80:D1A7  16   8   SEP #$30
80:D1A9   8   8   RTS
```

### 04:C5A6

Wall rise request latch.

```asm
; Source    M   X   Instruction       Interpretation
04:C5A6   8   8   BIT $0F
04:C5A8   8   8   BPL $04:C5F3      ; Wait for the terminal bit.
04:C5AA   8   8   LDA $34
04:C5AC   8   8   BNE $04:C5D1      ; A set latch skips allocation on future visits.
04:C5AE   8   8   INC $34           ; Increment the latch before the one-shot attempt.
04:C5B0   8   8   LDA #$0F
04:C5B2   8   8   JSL $08C690       ; Choose script $0F.
```

### 04:C609

Initial volley wait exit.

```asm
; Source    M   X   Instruction       Interpretation
04:C609   8   8   RTS               ; Return if the shared occupancy byte is nonzero.
```

### 04:C60A

Wait for occupancy to clear and face the player.

```asm
; Source    M   X   Instruction       Interpretation
04:C60A   8   8   LDA $7FCD93
04:C60E   8   8   BNE $04:C609      ; Defer the first shot while another counted record exists.
04:C610   8   8   LDA #$02
04:C612   8   8   STA $03           ; Advance parent phase before trying allocation.
04:C614   8   8   LDA #$06
04:C616   8   8   JSL $08C690       ; Choose script 6.
04:C61A   8   8   LDA #$40
04:C61C   8   8   TRB $11
04:C61E   8   8   REP #$20
04:C620  16   8   LDA $05
04:C622  16   8   CMP $09DD
04:C625  16   8   BPL $04:C62C      ; A nonnegative boss minus player X keeps bit 6 clear.
04:C627  16   8   LDA #$0040
04:C62A  16   8   TSB $11           ; Otherwise face right for the new projectile.
04:C62C  16   8   SEP #$20
```

### 04:C6B6

Retry the second shot's occupancy test.

```asm
; Source    M   X   Instruction       Interpretation
04:C6B6   8   8   INC $34           ; Restore the expired delay from zero to one. The next visit tests occupancy again.
04:C6B8   8   8   RTS
```

### 00:DB67

Shared projectile retirement.

```asm
; Source    M   X   Instruction       Interpretation
00:DB67   8   8   REP #$20
00:DB69  16   8   STZ $00           ; Clear the header and state word.
00:DB6B  16   8   STZ $02           ; Clear the next two bytes.
00:DB6D  16   8   STZ $0E           ; Clear visibility and script flags.
00:DB6F  16   8   STZ $2C           ; Clear the auxiliary word. Neither owner pointer nor shared occupancy is modified here.
00:DB71  16   8   SEP #$20
00:DB73   8   8   RTL
```

### 00:D813

Wider projectile retention window.

```asm
; Source    M   X   Instruction       Interpretation
00:D813   8   8   REP #$20
00:D815  16   8   SEC
00:D816  16   8   LDA $05
00:D818  16   8   SBC $1E5D
00:D81B  16   8   CLC
00:D81C  16   8   ADC #$0040
00:D81F  16   8   CMP #$0180
00:D822  16   8   BCS $00:D831      ; Carry set rejects X outside minus 64 through 319 relative to the camera.
00:D824  16   8   SEC
00:D825  16   8   LDA $08
00:D827  16   8   SBC $1E60
00:D82A  16   8   CLC
00:D82B  16   8   ADC #$0040
00:D82E  16   8   CMP #$0160        ; Carry set rejects Y outside minus 64 through 287.
00:D831  16   8   SEP #$20
00:D833   8   8   RTL               ; Return carry unchanged.
```

### 00:D859

Narrow submission window.

```asm
; Source    M   X   Instruction       Interpretation
00:D859   8   8   REP #$20
00:D85B  16   8   SEC
00:D85C  16   8   LDA $05
00:D85E  16   8   SBC $1E5D
00:D861  16   8   CLC
00:D862  16   8   ADC #$0020
00:D865  16   8   CMP #$0140
00:D868  16   8   BCS $00:D879      ; Reject X outside minus 32 through 287.
00:D86A  16   8   SEC
00:D86B  16   8   LDA $08
00:D86D  16   8   SBC $1E60
00:D870  16   8   CLC
00:D871  16   8   ADC #$0010
00:D874  16   8   CMP #$0100
00:D877  16   8   BCC $00:D87E      ; Accept Y from minus 16 through 239.
00:D879  16   8   SEP #$20
00:D87B   8   8   STZ $0E           ; Clear eligibility without removing the projectile.
00:D87D   8   8   RTL
```

### 00:D87E

In-window submission.

```asm
; Source    M   X   Instruction       Interpretation
00:D87E  16   8   SEP #$20
00:D880   8   8   LDA #$81
00:D882   8   8   STA $0E           ; Set $81 as eligibility for subsequent checks.
00:D884   8   8   SEP #$30
00:D886   8   8   LDX $12
00:D888   8   8   BPL $00:D88C
00:D88A   8   8   LDX #$0A
00:D88C   8   8   JMP ($D88F,X)     ; Dispatch by class.
```

### 00:D9AF

Fixed-point motion shared by the two shots.

```asm
; Source    M   X   Instruction       Interpretation
00:D9AF   8   8   PHP               ; Constant-speed entry saves status. Acceleration paths enter at $D9B0 after saving status themselves.
00:D9B0   8   8   REP #$21
00:D9B2  16   8   LDA $04
00:D9B4  16   8   ADC $1A           ; Add signed horizontal velocity to the low two X bytes.
00:D9B6  16   8   STA $04
00:D9B8  16   8   SEP #$20
00:D9BA   8   8   LDA #$00
00:D9BC   8   8   BIT $1B
00:D9BE   8   8   BPL $00:D9C1
00:D9C0   8   8   DEC A
00:D9C1   8   8   ADC $06
00:D9C3   8   8   STA $06           ; Propagate sign and carry into high X.
00:D9C5   8   8   REP #$20
00:D9C7  16   8   SEC
00:D9C8  16   8   LDA $07
00:D9CA  16   8   SBC $1C           ; Subtract upward velocity from the low two Y bytes.
00:D9CC  16   8   STA $07
00:D9CE  16   8   SEP #$20
00:D9D0   8   8   STZ $0000
00:D9D3   8   8   BIT $1D
00:D9D5   8   8   BPL $00:D9DA
00:D9D7   8   8   DEC $0000
00:D9DA   8   8   LDA $09
00:D9DC   8   8   SBC $0000
00:D9DF   8   8   STA $09           ; Propagate sign and borrow into high Y.
00:D9E1   8   8   PLP               ; Restore caller status.
```

### 00:D9E2

Motion return.

```asm
; Source    M   X   Instruction       Interpretation
00:D9E2   8   8   RTL               ; Restore control to the role's terrain test.
```

### 00:D98D

First shot downward acceleration.

```asm
; Source    M   X   Instruction       Interpretation
00:D98D   8   8   PHP
00:D98E   8   8   REP #$20
00:D990  16   8   SEC
00:D991  16   8   LDA $1E
00:D993  16   8   AND #$00FF        ; Use only the low acceleration byte.
00:D996  16   8   SBC $1C
00:D998  16   8   EOR #$FFFF
00:D99B  16   8   INC A
00:D99C  16   8   STA $1C           ; Store the old upward speed minus the byte.
00:D99E  16   8   BRA $00:D9B0      ; Continue into the common integrator.
```

### 00:D9A0

Second shot upward acceleration.

```asm
; Source    M   X   Instruction       Interpretation
00:D9A0   8   8   PHP
00:D9A1   8   8   REP #$20
00:D9A3  16   8   CLC
00:D9A4  16   8   LDA $1E
00:D9A6  16   8   AND #$00FF        ; Use only the low acceleration byte.
00:D9A9  16   8   ADC $1C
00:D9AB  16   8   STA $1C           ; Store the increased upward speed.
00:D9AD  16   8   BRA $00:D9B0      ; Continue into the same integrator.
```

### 08:CD5E

Terrain service called twice during the climb.

```asm
; Source    M   X   Instruction       Interpretation
08:CD5E   8   8   PHP
08:CD5F   8   8   PHD
08:CD60   8   8   REP #$30
08:CD62  16  16   LDA $20
08:CD64  16  16   BEQ $08:CD7B      ; Skip a missing box.
08:CD66  16  16   TDC
08:CD67  16  16   TAX
08:CD68  16  16   LDA #$0000
08:CD6B  16  16   TCD
08:CD6C  16  16   STZ $14
08:CD6E  16  16   LDA $2B,X
08:CD70  16  16   AND #$FF00
08:CD73  16  16   STA $2B,X         ; Clear the previous low result byte before testing.
08:CD75  16  16   JSR $CE4C         ; Resolve horizontal motion first.
08:CD78  16  16   JSR $CD8D         ; Then resolve vertical motion.
08:CD7B  16  16   PLD
08:CD7C  16  16   PLP               ; Restore caller status and widths.
```

### 07:E856

Initialize the dash follower and continue into tracking.

```asm
; Source    M   X   Instruction       Interpretation
07:E856   8   8   LDA #$02
07:E858   8   8   STA $01           ; Select state 2.
07:E85A   8   8   JSR $ED26         ; Read follower properties.
07:E85D   8   8   LDA #$04
07:E85F   8   8   STA $12           ; Set class 4.
07:E861   8   8   LDA #$5D
07:E863   8   8   STA $10
07:E865   8   8   LDA #$03
07:E867   8   8   STA $26
07:E869   8   8   STA $27           ; Store 3 in the second contact byte.
07:E86B   8   8   STZ $28
07:E86D   8   8   REP #$20
07:E86F  16   8   LDA #$E104
07:E872  16   8   STA $20           ; Write the contact descriptor offset.
07:E874  16   8   SEP #$20
07:E876   8   8   LDA #$58
07:E878   8   8   STA $16           ; Set group $58.
07:E87A   8   8   LDA #$03
07:E87C   8   8   JSL $08C690       ; Choose script 3 before the first parent comparison.
```

### 07:E90A

Initialize the rise follower and continue into tracking.

```asm
; Source    M   X   Instruction       Interpretation
07:E90A   8   8   LDA #$02
07:E90C   8   8   STA $01           ; Select state 2.
07:E90E   8   8   JSR $ED26         ; Read follower properties.
07:E911   8   8   LDA #$04
07:E913   8   8   STA $12           ; Set class 4.
07:E915   8   8   LDA #$5D
07:E917   8   8   STA $10
07:E919   8   8   LDA #$03
07:E91B   8   8   STA $26
07:E91D   8   8   STA $27           ; Store 3 in the second contact byte.
07:E91F   8   8   STZ $28
07:E921   8   8   REP #$20
07:E923  16   8   LDA #$E109
07:E926  16   8   STA $20           ; Write the contact descriptor offset.
07:E928  16   8   SEP #$20
07:E92A   8   8   LDA #$58
07:E92C   8   8   STA $16           ; Set group $58.
07:E92E   8   8   LDA #$0A
07:E930   8   8   JSL $08C690       ; Choose script 10 before the first parent comparison.
```

### 07:EBE3

Initialize the grab follower and continue into tracking.

```asm
; Source    M   X   Instruction       Interpretation
07:EBE3   8   8   LDA #$02
07:EBE5   8   8   STA $01           ; Select state 2.
07:EBE7   8   8   JSR $ED26         ; Read follower properties.
07:EBEA   8   8   LDA #$04
07:EBEC   8   8   STA $12           ; Set class 4.
07:EBEE   8   8   LDA #$5D
07:EBF0   8   8   STA $10
07:EBF2   8   8   LDA #$03
07:EBF4   8   8   STA $26
07:EBF6   8   8   STA $27           ; Store 3 in the second contact byte.
07:EBF8   8   8   STZ $28
07:EBFA   8   8   REP #$20
07:EBFC  16   8   LDA #$E104
07:EBFF  16   8   STA $20           ; Write the contact descriptor offset.
07:EC01  16   8   SEP #$20
07:EC03   8   8   LDA #$58
07:EC05   8   8   STA $16           ; Set group $58.
07:EC07   8   8   LDA #$03
07:EC09   8   8   JSL $08C690       ; Choose script 3 before the first parent comparison.
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `docs/bosses/review/X2-FlameStag.md`
- `docs/bosses/review/flame-stag/Projectiles.md`
- `docs/bosses/review/flame-stag/Terrain.md`
- `docs/bosses/review/flame-stag/Contact.md`
- `XSharp.Bosses.X2/Controllers/FlameStagProjectile.cs`
- `XSharp.Bosses.X2/Controllers/FlameStagControl.cs`
- `XSharp.Bosses.X2/FlameStagShot.cs`

## Open questions

- Static control flow for the five role values produced by the body. The low-nibble mask accepts other offsets without a bounds check. No meaning is assigned to them.
- The normal scheduler order is visible in code. Exact managed entity scheduling, parity under slot pressure and the gameplay outcome of a contact call were not measured. Calls describe attempts, with target availability and contact tests still applicable.
- The parent writes integer coordinates only. The lifetime of fractional residue and reuse of a stale owner index were not tested. No runtime fight, visual or sound output was examined.
