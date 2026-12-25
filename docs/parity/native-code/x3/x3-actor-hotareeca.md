# X3 — Hotareeca room gates, helper links and projectile receivers

X3 USA SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. Stage 04 contains ID $42, sub-ID zero at (4480, 1408). Body setup waits for object set eight, requests set twelve, then waits for the load flag to clear. An optional effect $1E follows the parent by a linked pair of slot bases. Type $30 shots instead consult room globals. Ballistic initialization writes the HP word across the receiver byte, leaving row zero. Guided initialization leaves row two. The managed projectile requests row two for both. The normal bank-$00 passes select M8/X8 before dispatch. Local width changes below follow the decoded REP, SEP and status restores. Indexed descriptor and response reads assume the established X3 data bank $06.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Body direct page | +$01 | 1 | Routine byte offset. Entry zero, combat two, defeat four, special branches six through ten. | `3D:F884`, `3D:F907`, `3D:F95F`, `3D:F9E9` |
| Body direct page | +$02 | 1 | Entry step, then swim phase and later shared defeat phase. Each table takes even byte offsets. | `3D:F895`, `3D:F8B0`, `3D:F902`, `3D:F949`, `3D:FA38`, `3D:F9EE` |
| Body direct page | +$03 | 1 | Attack offset zero waits and two fires. Cleared on defeat. | `3D:F9C6`, `3D:FB7A`, `3D:FB8B`, `3D:F9F3` |
| Body direct page | +$05 | 2 | Integer X starts at camera left plus 128. | `3D:F8E7`, `3D:FCA5` |
| Body direct page | +$08 | 2 | Integer Y starts at camera top plus 256. The arrival test uses both bytes, later band logic uses the low byte. | `3D:F8F0`, `3D:F930`, `3D:FA51`, `3D:FC1B` |
| Body direct page | +$0B | 1 | Sub-ID zero toggles to one before guided fire. Reused as the defeat flag. | `3D:FB72`, `3D:FB76`, `3D:FB82`, `3D:FBB2`, `3D:FBCB` |
| Body direct page | +$1A | 2 | Signed X velocity in 1/256 pixel units. | `3D:F8F7`, `3D:F93E`, `3D:FA11`, `3D:FB52` |
| Body direct page | +$1C | 2 | Signed upward velocity in 1/256 pixel units. | `3D:F8F5`, `3D:F943`, `3D:FA61`, `3D:FB00` |
| Body direct page | +$20 | 2 | Box offset in DBR $06. Both ten-byte records at $C8D6 and $C8E0 are identical. | `3D:F8FC`, `3D:F988`, `3D:F98C` |
| Body direct page | +$34 | 1 | Completion byte. Negative advances defeat. | `3D:F8CD` |
| Body direct page | +$35 | 1 | Current successful shot index. Failed allocation leaves it unchanged. | `3D:FB70`, `3D:FB87`, `3D:FC85`, `3D:FC8A` |
| Body direct page | +$36 | 1 | Hurt latch cleared after the timer expires. | `3D:F972`, `3D:F9D3`, `3D:FC50` |
| Body direct page | +$39 | 1 | Byte delay shared by readiness, volley timing and defeat. | `3D:F950`, `3D:F959`, `3D:FB68`, `3D:FB95`, `3D:FBBA` |
| Body direct page | +$3A | 1 | Defeat byte offset zero, two or four. | `3D:F8CB`, `3D:FBA1` |
| Body direct page | +$3B | 1 | Hurt timer seeded with ten. | `3D:FC35`, `3D:FC42`, `3D:FC4A` |
| Body direct page | +$3C | 1 | Pending turn waits for marker one. | `3D:F9B5`, `3D:FA15`, `3D:FC0B` |
| Body direct page | +$3D | 1 | Movement countdown. Its low five bits also select the bob delta. | `3D:F984`, `3D:F9C4`, `3D:FA1E`, `3D:FC10` |
| Body direct page | +$3E | 2 | Helper slot address. Legal bases $1818 + $20 times indices 0 through 39 have low bytes $18 through $F8 in steps of $20. Neither zero nor one occurs. | `3D:FCE3`, `3D:FBAC`, `3D:FBAE` |
| Effect $1E direct page | +$1B | 2 | Original parent base written by TDC. Copied to +$1E after script selection. | `3D:FCE0`, `02:F740`, `02:F75C` |
| Effect $1E direct page | +$1E | 2 | Initially script seven in the low byte. Later a full parent pointer. The active path tests only parent status and the low link byte. | `3D:FCDA`, `02:F754`, `02:F75E`, `02:F765`, `02:F78E` |
| Low RAM | $0040 | 1 | Load gate set to $10 and polled for zero before body relocation. | `00:B1F1`, `3D:F8D6` |
| Low RAM | $1F18 | 1 | Object set selector. Entry requires eight and replaces it with twelve. | `3D:F8A2`, `3D:F8B6`, `3D:F8BF` |
| Low RAM | $1F54 | 3 | Room routine, movement step and attack step mirrors. The first byte becomes four on defeat. | `3D:F8C2`, `3D:F904`, `3D:F961`, `3D:FB7C`, `3D:F9EB` |
| Low RAM | $1F5F | 1 | Entry sets bit zero. Final cleanup clears mask $81. | `3D:F8AB`, `3D:FBDD` |
| Low RAM | $0A7D | 1 | Wait flags. Bit $10 selects the alternate path, bit $20 signals alternate wait and bit $80 controls saved state restoration. | `04:D1D1`, `04:D1DF`, `04:D1EB`, `04:D205`, `04:D20D` |
| Long RAM | $7F:CD91 | 1 | Saved object set from the admission check. | `3D:F8B9` |
| Long RAM | $7F:CD92 | 1 | Band zero or one. Index four-byte threshold groups and two-byte speeds independently. | `3D:F97A`, `3D:FA19`, `3D:FAF5`, `3D:FB36` |
| ROM bank $06 | $E3D3 | 5 | Descriptor at $E28E plus five times ($42 minus one). Assembly $23, lookup $15, damage two, HP 32 and receiver $1A. | `02:E17F`, `02:E184`, `02:E189`, `02:E18E`, `02:E193` |
| ROM bank $06 | $C8FE | 8 | Two threshold groups ($68,$70,$78,$70) and ($78,$80,$88,$80). Branches use the sign of an eight-bit subtraction. | `3D:FA4E`, `3D:FA7A`, `3D:FA9A`, `3D:FAC6` |
| Hostile shot direct page | +$01 | 1 | Even lifecycle offset. Initialization increments the shared live count, active dispatch handles contact and cleanup decrements the count. | `3D:FCEA`, `3D:FD52`, `3D:FD9D`, `3D:FDCD`, `3D:FE04`, `3D:FE76` |
| Hostile shot direct page | +$02 | 1 | Guided substep zero steers, two flies at double speed. | `3D:FE07`, `3D:FE30` |
| Hostile shot direct page | +$0B | 1 | Even variant offset set by doubling the body mode. Zero is ballistic and two is guided. | `3D:FC99`, `3D:FD1D`, `3D:FDB7` |
| Hostile shot direct page | +$1A | 2 | Signed horizontal velocity in 1/256 pixel per update. Ballistic drag affects the next displacement. | `3D:FD4D`, `3D:FD85`, `3D:FE91`, `3D:FEA6`, `3D:FF18` |
| Hostile shot direct page | +$1C | 2 | Signed native upward velocity. Guided and ballistic start at $0200. | `3D:FD38`, `3D:FD8A`, `3D:FE97`, `3D:FEAB`, `3D:FEFA` |
| Hostile shot direct page | +$1E | 1 | Ballistic gravity byte, set to 64 and cleared after passing minus 336. | `3D:FD40`, `3D:FF03` |
| Hostile shot direct page | +$20 | 2 | Box offset $F391 in bank $06 with two five-pixel half-extents in each of the two five-byte records. | `3D:FD33`, `3D:FD8F` |
| Hostile shot direct page | +$26 | 1 | Contact damage ends at three ballistic or two guided. | `3D:FD63`, `3D:FDAB` |
| Hostile shot direct page | +$27 | 1 | HP ends at two ballistic or one guided. The ballistic store is a word touching the receiver. | `3D:FD63`, `3D:FD68`, `3D:FDAF` |
| Hostile shot direct page | +$28 | 1 | Ballistic setup temporarily writes two, then zero via the upper HP byte. Guided setup leaves two. | `3D:FD57`, `3D:FD68`, `3D:FDA1`, `3D:FDAF` |
| Hostile shot direct page | +$37 | 1 | Zero-based successful launch ordinal from the owner. Double it to index six ballistic speed words. | `3D:FC87`, `3D:FD44`, `3D:FD46` |
| Hostile shot direct page | +$39 | 1 | Steering lifetime. A negative predecrement result selects committed flight. | `3D:FD95`, `3D:FE2A`, `3D:FE46` |
| Hostile shot direct page | +$3A | 1 | Guided heading. Four times the heading gives the velocity offset. | `3D:FD73`, `3D:FE3F`, `3D:FE56`, `3D:FEB2` |
| Hostile shot direct page | +$3D | 1 | Two-call steering divider. | `3D:FD99`, `3D:FE33`, `3D:FE39` |
| Room shot counter | $7F:CD90 | 1 | Zeroed at combat entry, incremented on child initialization and decremented at final removal. The pre-volley gate uses this shared byte. The managed owner uses its own list. | `3D:F976`, `3D:FB62`, `3D:FD19`, `3D:FE7E` |
| Hotareeca shot tables | $06:C8EA | 2 | Two count bytes, six for ballistic and three for guided. | `3D:FB84` |
| Hotareeca shot tables | $06:F3B7 | 12 | Six little-endian horizontal speed words, 512, 384, 256, minus 256, minus 384 and minus 512 subpixels per update. | `3D:FD4A` |
| Damage response tables | $06:E4A5 | 6 | First three two-byte relative row offsets. Receiver zero leads to $06:E537 and two to $06:E55D. In column $0E their raw responses are $80 and $02 respectively. | `04:CEF3`, `04:CEF7`, `04:CF0E` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:FAB3` | `51 FC` | `00` | `00:FC51` | `00:DD24` | Event $42 selects the Hotareeca wrapper. |
| `00:F563` | `40 F6` | `00` | `00:F640` | `00:DB1B` | Effect $1E selects the linked helper wrapper. |
| `3D:F889` | `95 F8` | `3D` | `3D:F895` | `3D:F886` | Entry. |
| `3D:F88B` | `B1 F9` | `3D` | `3D:F9B1` | `3D:F886` | Combat. |
| `3D:F88D` | `A1 FB` | `3D` | `3D:FBA1` | `3D:F886` | Defeat. |
| `3D:F88F` | `98 F9` | `3D` | `3D:F998` | `3D:F886` | Timed status. |
| `3D:F891` | `A4 F9` | `3D` | `3D:F9A4` | `3D:F886` | Resume. |
| `3D:F893` | `AD F9` | `3D` | `3D:F9AD` | `3D:F886` | Shared status. |
| `3D:F89A` | `A2 F8` | `3D` | `3D:F8A2` | `3D:F897` | Check set. |
| `3D:F89C` | `D6 F8` | `3D` | `3D:F8D6` | `3D:F897` | Wait for load. |
| `3D:F89E` | `26 F9` | `3D` | `3D:F926` | `3D:F897` | Rise. |
| `3D:F8A0` | `57 F9` | `3D` | `3D:F957` | `3D:F897` | Readiness. |
| `3D:FA3E` | `4C FA` | `3D` | `3D:FA4C` | `3D:FA3A` | Rise. |
| `3D:FA40` | `78 FA` | `3D` | `3D:FA78` | `3D:FA3A` | Start fall. |
| `3D:FA42` | `98 FA` | `3D` | `3D:FA98` | `3D:FA3A` | Fall. |
| `3D:FA44` | `C4 FA` | `3D` | `3D:FAC4` | `3D:FA3A` | Start rise. |
| `3D:FA46` | `E2 FA` | `3D` | `3D:FAE2` | `3D:FA3A` | Hover. |
| `3D:FA48` | `05 FB` | `3D` | `3D:FB05` | `3D:FA3A` | Change depth. |
| `3D:FA4A` | `28 FB` | `3D` | `3D:FB28` | `3D:FA3A` | Resume swimming. |
| `3D:FB5E` | `62 FB` | `3D` | `3D:FB62` | `3D:F9C8` | Volley wait. |
| `3D:FB60` | `80 FB` | `3D` | `3D:FB80` | `3D:F9C8` | Firing. |
| `3D:FBA6` | `AC FB` | `3D` | `3D:FBAC` | `3D:FBA3` | Start defeat. |
| `3D:FBA8` | `BD FB` | `3D` | `3D:FBBD` | `3D:FBA3` | Wait for completion. |
| `3D:FBAA` | `C1 FB` | `3D` | `3D:FBC1` | `3D:FBA3` | Restore room. |
| `02:F736` | `3C F7` | `02` | `02:F73C` | `02:F732` | Initialize helper. |
| `02:F738` | `63 F7` | `02` | `02:F763` | `02:F732` | Validate owner and update. |
| `02:F73A` | `C2 F7` | `02` | `02:F7C2` | `02:F732` | Release helper. |
| `02:F788` | `8C F7` | `02` | `02:F78C` | `02:F77D` | Follow attachment. |
| `02:F78A` | `BD F7` | `02` | `02:F7BD` | `02:F77D` | Independent motion. |
| `3F:E1D5` | `09 E2` | `3F` | `3F:E209` | `3F:E1D0` | Intermediate room state. |
| `3F:E1D7` | `68 E2` | `3F` | `3F:E268` | `3F:E1D0` | Final hold. |
| `3F:E212` | `58 E2` | `3F` | `3F:E258` | `3F:E20B` | Check task completion. |
| `00:DCCD` | `10 DD` | `00` | `00:DD10` | `00:DCCC` | Dispatch the active enemy. |
| `00:FC52` | `84 F8 3D` | encoded | `3D:F884` | `00:FC51` | Long call to Hotareeca with D at the enemy slot. |
| `3D:F8B3` | `CA D1 04` | encoded | `04:D1CA` | `3D:F8B2` | Request the player wait state. The actor does not branch on admission. |
| `3D:F8D2` | `DC B1 00` | encoded | `00:B1DC` | `3D:F8D1` | Tail-call the object-load scheduler. |
| `3D:F8DC` | `5C E1 02` | encoded | `02:E15C` | `3D:F8DB` | Load the event descriptor and reset motion. |
| `3D:F91D` | `B2 FC` | `3D` | `3D:FCB2` | `3D:F91C` | Attempt to allocate effect $1E once. Success restores X8. Failure can leave X16, with no following index operand here. |
| `3D:F92B` | `12 D8 02` | encoded | `02:D812` | `3D:F92A` | Integrate only vertical speed. |
| `3D:F953` | `EF D1 04` | encoded | `04:D1EF` | `3D:F952` | Request wait release before the readiness delay. |
| `3D:FCB3` | `59 D8 02` | encoded | `02:D859` | `3D:FCB2` | The allocator returns M8/X16 on both outcomes. |
| `00:F641` | `30 F7 02` | encoded | `02:F730` | `00:F640` | Long call to the linked helper. |
| `02:F757` | `67 B9 04` | encoded | `04:B967` | `02:F756` | Select the script before overwriting its seed. |
| `02:F7C3` | `28 D9 02` | encoded | `02:D928` | `02:F7C2` | Clear the compact record through the shared service. |
| `3D:F9C2` | `F9 F9` | `3D` | `3D:F9F9` | `3D:F9C1` | Apply swimming and terrain response. |
| `3D:FB9A` | `75 FC` | `3D` | `3D:FC75` | `3D:FB99` | Request a hostile projectile slot. |
| `3D:FC78` | `DE D8 02` | encoded | `02:D8DE` | `3D:FC77` | Search the hostile pool with a wide index. |
| `3D:FBB5` | `BA E0 02` | encoded | `02:E0BA` | `3D:FBB4` | Start the common delay and player hold. |
| `3D:FBBE` | `E6 E0 02` | encoded | `02:E0E6` | `3D:FBBD` | Tail-call the shared delay handler. |
| `02:E0EF` | `C9 E1 3F` | encoded | `3F:E1C9` | `02:E0EE` | Call the room state machine. |
| `3D:FBE6` | `E5 D5 04` | encoded | `04:D5E5` | `3D:FBE5` | Request the row-one drop. |
| `3D:FBEA` | `EF D1 04` | encoded | `04:D1EF` | `3D:FBE9` | Attempt to release the player wait. |
| `3D:FBEE` | `28 D9 02` | encoded | `02:D928` | `3D:FBED` | Clear the body header. |
| `00:F938` | `29 FA` | `00` | `00:FA29` | `00:DCBD` | Hostile $30 selects its bank-$00 wrapper. |
| `3D:FCEF` | `14 FD` | `3D` | `3D:FD14` | `3D:FCEC` | Initialize projectile. |
| `3D:FCF1` | `B7 FD` | `3D` | `3D:FDB7` | `3D:FCEC` | Run projectile. |
| `3D:FCF3` | `79 FE` | `3D` | `3D:FE79` | `3D:FCEC` | Release projectile. |
| `3D:FCF5` | `FB FC` | `3D` | `3D:FCFB` | `3D:FCEC` | Timed status. |
| `3D:FCF7` | `07 FD` | `3D` | `3D:FD07` | `3D:FCEC` | Resume. |
| `3D:FCF9` | `0D FD` | `3D` | `3D:FD0D` | `3D:FCEC` | Shared status. |
| `3D:FD22` | `26 FD` | `3D` | `3D:FD26` | `3D:FD1F` | Initialize ballistic. |
| `3D:FD24` | `71 FD` | `3D` | `3D:FD71` | `3D:FD1F` | Initialize guided. |
| `3D:FDBC` | `C0 FD` | `3D` | `3D:FDC0` | `3D:FDB9` | Run ballistic. |
| `3D:FDBE` | `F7 FD` | `3D` | `3D:FDF7` | `3D:FDB9` | Run guided. |
| `3D:FE20` | `24 FE` | `3D` | `3D:FE24` | `3D:FE09` | Steer. |
| `3D:FE22` | `5F FE` | `3D` | `3D:FE5F` | `3D:FE09` | Committed flight. |
| `00:DC66` | `A9 DC` | `00` | `00:DCA9` | `00:DC65` | Call the shot dispatcher. |
| `00:FA2A` | `EA FC 3D` | encoded | `3D:FCEA` | `00:FA29` | Call the shot lifecycle in bank $3D. |
| `3D:FD6E` | `67 B9 04` | encoded | `04:B967` | `3D:FD6D` | Select script $0D. No SEP or receiver rewrite intervenes. |
| `3D:FDB4` | `67 B9 04` | encoded | `04:B967` | `3D:FDB3` | Select script $0B. |
| `3D:FDD1` | `F8 D6 02` | encoded | `02:D6F8` | `3D:FDD0` | Accelerate and move before braking. |
| `3D:FDD5` | `F8 FE` | `3D` | `3D:FEF8` | `3D:FDD4` | Apply the terminal-velocity test. |
| `3D:FDE8` | `74 CB 04` | encoded | `04:CB74` | `3D:FDE7` | Test the first eligible weapon. |
| `3D:FE11` | `74 CB 04` | encoded | `04:CB74` | `3D:FE10` | Test weapons. |
| `3D:FE53` | `1F E1 02` | encoded | `02:E11F` | `3D:FE52` | Call the shared turn helper. |
| `3D:FE59` | `9C FE` | `3D` | `3D:FE9C` | `3D:FE58` | Restore normal-scale components. |
| `3D:FE62` | `86 FE` | `3D` | `3D:FE86` | `3D:FE61` | Load doubled speed before moving. |
| `3D:FE83` | `33 D9 02` | encoded | `02:D933` | `3D:FE82` | Remove the hostile record. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:DCC0

Enter an active enemy with its slot as D.

```asm
; Source    M   X   Instruction       Interpretation
00:DCC0   8   8   REP #$20
00:DCC2  16   8   LDA #$0D18        ; First enemy slot $0D18.
00:DCC5  16   8   TCD               ; Set D to the slot.
00:DCC6  16   8   SEP #$30          ; Force byte registers.
00:DCC8   8   8   LDA $00
00:DCCA   8   8   BEQ $00:DCCF      ; Skip an empty record.
00:DCCC   8   8   JSR $DD10         ; Dispatch the active enemy.
00:DCCF   8   8   LDA $1F27
00:DCD2   8   8   BNE $00:DCFD      ; A changed room gate takes an alternate continuation.
00:DCD4   8   8   REP #$21
00:DCD6  16   8   TDC
00:DCD7  16   8   ADC #$0040        ; Step by $40 bytes.
00:DCDA  16   8   CMP #$10D8        ; Stop before $10D8, after fifteen possible records.
00:DCDD  16   8   BCC $00:DCC5
00:DCDF  16   8   SEP #$30
00:DCE1   8   8   RTS
```

### 00:DD10

Select the enemy wrapper.

```asm
; Source    M   X   Instruction       Interpretation
00:DD10   8   8   REP #$20
00:DD12  16   8   LDA $05
00:DD14  16   8   STA $22           ; Save integer X.
00:DD16  16   8   LDA $08
00:DD18  16   8   STA $24           ; Save integer Y.
00:DD1A  16   8   SEP #$20
00:DD1C   8   8   LDA #$80
00:DD1E   8   8   TRB $0E           ; Clear the visibility bit.
00:DD20   8   8   LDA $0A
00:DD22   8   8   ASL A             ; Double the byte ID.
00:DD23   8   8   TAX
00:DD24   8   8   JMP ($FA2F,X)     ; Index program-bank words at $FA2F.
```

### 00:FC51

Enter event $42.

```asm
; Source    M   X   Instruction       Interpretation
00:FC51   8   8   JSL $3DF884       ; Long call to Hotareeca with D at the enemy slot.
00:FC55   8   8   RTS               ; Return to the enemy pass.
```

### 3D:F884

Select one of six body routines.

```asm
; Source    M   X   Instruction       Interpretation
3D:F884   8   8   LDX $01           ; The routine is already a byte offset.
3D:F886   8   8   JMP ($F889,X)     ; Offsets zero, two and four are entry, combat and defeat.
```

### 3D:F895

Dispatch four arrival steps.

```asm
; Source    M   X   Instruction       Interpretation
3D:F895   8   8   LDX $02           ; Read the entry step.
3D:F897   8   8   JMP ($F89A,X)     ; Index words at $F89A with offsets zero through six.
```

### 3D:F8A2

Swap the object set and request loading.

```asm
; Source    M   X   Instruction       Interpretation
3D:F8A2   8   8   LDA $1F18
3D:F8A5   8   8   CMP #$08
3D:F8A7   8   8   BNE $3D:F8D5      ; Until $1F18 equals eight, return through $F8D5.
3D:F8A9   8   8   LDA #$01
3D:F8AB   8   8   TSB $1F5F         ; Set bit zero without disturbing other bits.
3D:F8AE   8   8   LDA #$02
3D:F8B0   8   8   STA $02           ; Enter load wait.
3D:F8B2   8   8   JSL $04D1CA       ; Request the player wait state. The actor does not branch on admission.
3D:F8B6   8   8   LDA $1F18
3D:F8B9   8   8   STA $7FCD91       ; Save the current set in long RAM.
3D:F8BD   8   8   LDA #$0C
3D:F8BF   8   8   STA $1F18         ; Request set $0C.
3D:F8C2   8   8   STZ $1F54         ; Clear all three room state bytes through $1F56.
3D:F8C5   8   8   STZ $1F55
3D:F8C8   8   8   STZ $1F56
3D:F8CB   8   8   STZ $3A           ; Reset defeat progress, completion and hurt timer.
3D:F8CD   8   8   STZ $34
3D:F8CF   8   8   STZ $3B
3D:F8D1   8   8   JML $00B1DC       ; Tail-call the object-load scheduler.
```

### 3D:F8D5

Keep waiting for the room.

```asm
; Source    M   X   Instruction       Interpretation
3D:F8D5   8   8   RTL               ; The set mismatch makes no body change.
```

### 00:B1DC

Start the object task.

```asm
; Source    M   X   Instruction       Interpretation
00:B1DC   8   8   JSR $B1E0         ; Call the local setup and return long.
00:B1DF   8   8   RTL
```

### 00:B1E0

Publish a nonzero load gate.

```asm
; Source    M   X   Instruction       Interpretation
00:B1E0   8   8   PHX               ; Save the byte indexes and caller context.
00:B1E1   8   8   PHY
00:B1E2   8   8   PHP
00:B1E3   8   8   PHD
00:B1E4   8   8   REP #$20
00:B1E6  16   8   SEP #$10
00:B1E8  16   8   LDA #$0000
00:B1EB  16   8   TCD               ; Temporarily set D to zero.
00:B1EC  16   8   LDA #$B1FC        ; Task entry offset $B1FC.
00:B1EF  16   8   LDX #$10
00:B1F1  16   8   STX $0040         ; Store the byte $10 at $0040.
00:B1F4  16   8   JSR $81A3         ; Schedule the task.
00:B1F7  16   8   PLD               ; Restore actor direct page.
00:B1F8  16   8   PLP               ; Restore status.
```

### 00:B1F9

Return to the object task wrapper.

```asm
; Source    M   X   Instruction       Interpretation
00:B1F9   8   8   PLY               ; Restore the two byte indexes.
00:B1FA   8   8   PLX
00:B1FB   8   8   RTS
```

### 04:D1CA

Request the ordinary player wait.

```asm
; Source    M   X   Instruction       Interpretation
04:D1CA   8   8   LDA $09FF
04:D1CD   8   8   AND #$7F
04:D1CF   8   8   BEQ $04:D1EE      ; Zero low-seven-bit HP bypasses both requests.
04:D1D1   8   8   LDA $0A7D
04:D1D4   8   8   BIT #$10
04:D1D6   8   8   BNE $04:D1E9      ; Bit $10 selects the alternate path.
04:D1D8   8   8   LDA #$9E
04:D1DA   8   8   STA $0A7B         ; Queue action $1E with request bit 7.
04:D1DD   8   8   LDA #$80
04:D1DF   8   8   TRB $0A7D         ; Disable saved-substate restoration.
04:D1E2   8   8   STA $0A46         ; Set the control byte to $80.
04:D1E5   8   8   STZ $0A08         ; Clear the player hurt byte.
04:D1E8   8   8   RTL
```

### 04:D1E9

Request the alternate wait.

```asm
; Source    M   X   Instruction       Interpretation
04:D1E9   8   8   LDA #$20
04:D1EB   8   8   TSB $0A7D         ; Set bit $20 without replacing the pending action.
04:D1EE   8   8   RTL               ; The dead-player path also returns here.
```

### 04:D1EF

Test wait release eligibility.

```asm
; Source    M   X   Instruction       Interpretation
04:D1EF   8   8   LDA $09DA
04:D1F2   8   8   CMP #$1E
04:D1F4   8   8   BEQ $04:D1F7      ; Only current player action $1E proceeds.
04:D1F6   8   8   RTL               ; Other actions return immediately.
```

### 04:D1F7

Request exit from an ordinary wait.

```asm
; Source    M   X   Instruction       Interpretation
04:D1F7   8   8   LDA $0A7D
04:D1FA   8   8   BIT #$10
04:D1FC   8   8   BNE $04:D211      ; Bit $10 uses the alternate release instead.
04:D1FE   8   8   LDA #$80
04:D200   8   8   STA $0A7B         ; Queue action zero with its request bit.
04:D203   8   8   LDA #$80
04:D205   8   8   TRB $0A7D         ; Clear bit 7.
04:D208   8   8   STZ $0A46         ; Clear the control byte.
04:D20B   8   8   LDA #$20
04:D20D   8   8   TRB $0A7D         ; Clear bit $20.
04:D210   8   8   RTL
```

### 04:D211

Request the alternate release.

```asm
; Source    M   X   Instruction       Interpretation
04:D211   8   8   LDA #$40
04:D213   8   8   TSB $0A84         ; Set bit $40 in the separate flag byte.
04:D216   8   8   RTL
```

### 3D:F8D6

Once loading ends, relocate and request one helper.

```asm
; Source    M   X   Instruction       Interpretation
3D:F8D6   8   8   LDA $0040
3D:F8D9   8   8   BNE $3D:F925      ; A nonzero load flag returns before actor setup.
3D:F8DB   8   8   JSL $02E15C       ; Load the event descriptor and reset motion.
3D:F8DF   8   8   REP #$21          ; Widen A and clear carry.
3D:F8E1  16   8   LDA #$0080
3D:F8E4  16   8   ADC $1E5D
3D:F8E7  16   8   STA $05           ; Integer X becomes camera left plus 128.
3D:F8E9  16   8   LDA #$0100
3D:F8EC  16   8   CLC
3D:F8ED  16   8   ADC $1E60
3D:F8F0  16   8   STA $08           ; Integer Y becomes camera top plus 256.
3D:F8F2  16   8   LDA #$0200
3D:F8F5  16   8   STA $1C           ; Native upward speed $0200 equals two pixels per call.
3D:F8F7  16   8   STZ $1A           ; Zero horizontal speed.
3D:F8F9  16   8   LDA #$C8D6
3D:F8FC  16   8   STA $20           ; Choose box record $C8D6.
3D:F8FE  16   8   SEP #$20
3D:F900   8   8   LDA #$04
3D:F902   8   8   STA $02           ; Select the rise.
3D:F904   8   8   STA $1F55         ; Mirror step four globally.
3D:F907   8   8   STZ $01           ; Undo the descriptor helper's routine-two assignment to remain in entry.
3D:F909   8   8   LDA #$06
3D:F90B   8   8   STA $12           ; Set the actor byte at +$12.
3D:F90D   8   8   LDA #$01
3D:F90F   8   8   STA $2F           ; Set the field-immunity flag.
3D:F911   8   8   LDA #$39
3D:F913   8   8   STA $38           ; Initialize both saved and current attributes to $39.
3D:F915   8   8   STA $11
3D:F917   8   8   LDA $28
3D:F919   8   8   STA $1F57         ; Save the receiver byte in room RAM.
3D:F91C   8   8   JSR $FCB2         ; Attempt to allocate effect $1E once. Success restores X8. Failure can leave X16, with no following index operand here.
3D:F91F   8   8   LDA #$00
3D:F921   8   8   JML $04B967       ; Select script zero even after a failed helper request.
```

### 3D:F925

Hold the setup step.

```asm
; Source    M   X   Instruction       Interpretation
3D:F925   8   8   RTL               ; Return while the load flag remains set.
```

### 02:E15C

Resolve the five-byte descriptor for event $42.

```asm
; Source    M   X   Instruction       Interpretation
02:E15C   8   8   REP #$30          ; Both registers become word-wide.
02:E15E  16  16   STZ $30
02:E160  16  16   LDA $0A
02:E162  16  16   AND #$00FF        ; Extract the ID byte.
02:E165  16  16   DEC A             ; Subtract one.
02:E166  16  16   STA $0000
02:E169  16  16   ASL A
02:E16A  16  16   ASL A
02:E16B  16  16   CLC
02:E16C  16  16   ADC $0000         ; Four times the index plus the saved index yields stride five.
02:E16F  16  16   STA $0000
02:E172  16  16   TAX               ; ID $42 selects offset $0145.
02:E173  16  16   STZ $1A           ; Clear velocity and acceleration words.
02:E175  16  16   STZ $1C
02:E177  16  16   STZ $1E
02:E179  16  16   SEP #$20
02:E17B   8  16   LDA #$02
02:E17D   8  16   STA $01           ; Initially select routine two.
02:E17F   8  16   LDA $E290,X
02:E182   8  16   STA $26           ; Copy contact damage two.
02:E184   8  16   LDA $E291,X
02:E187   8  16   STA $27           ; Copy 32 HP.
02:E189   8  16   LDA $E292,X
02:E18C   8  16   STA $28           ; Copy receiver $1A.
02:E18E   8  16   LDA $E28E,X
02:E191   8  16   STA $16           ; Copy assembly $23.
02:E193   8  16   LDA $E28F,X       ; Read lookup index $15.
02:E196   8  16   XBA
02:E197   8  16   LDA #$00
02:E199   8  16   XBA
02:E19A   8  16   TAX               ; Zero-extend the lookup index.
02:E19B   8  16   LDA $7F8200,X
02:E19F   8  16   STA $18           ; Copy the first work-RAM lookup byte.
02:E1A1   8  16   LDA $7F8300,X
02:E1A5   8  16   STA $11           ; Copy the second, overwritten by this actor.
02:E1A7   8  16   STZ $10
02:E1A9   8  16   SEP #$30          ; Restore both byte widths.
02:E1AB   8   8   RTL
```

### 3D:F926

Submit before applying upward displacement.

```asm
; Source    M   X   Instruction       Interpretation
3D:F926   8   8   JSL $02D636       ; Submit the old position.
3D:F92A   8   8   JSL $02D812       ; Integrate only vertical speed.
3D:F92E   8   8   REP #$20
3D:F930  16   8   LDA $08
3D:F932  16   8   CMP #$0570        ; Compare the entire integer Y to $0570.
3D:F935  16   8   SEP #$20
3D:F937   8   8   BNE $3D:F956      ; Any unequal value keeps rising, including one already above the target.
3D:F939   8   8   REP #$20
3D:F93B  16   8   LDA #$FF40
3D:F93E  16   8   STA $1A           ; Store horizontal speed minus 192 subpixels.
3D:F940  16   8   LDA #$00C0
3D:F943  16   8   STA $1C           ; Store upward speed 192 subpixels.
3D:F945  16   8   SEP #$20
3D:F947   8   8   LDA #$06
3D:F949   8   8   STA $02           ; Choose the readiness delay.
3D:F94B   8   8   STA $1F55         ; Mirror six globally.
3D:F94E   8   8   LDA #$1E
3D:F950   8   8   STA $39           ; Load 30.
3D:F952   8   8   JML $04D1EF       ; Request wait release before the readiness delay.
```

### 3D:F956

Remain in the rise.

```asm
; Source    M   X   Instruction       Interpretation
3D:F956   8   8   RTL               ; The actor has no crossing clamp on this path.
```

### 3D:F957

Enable combat on the thirty-first countdown call.

```asm
; Source    M   X   Instruction       Interpretation
3D:F957   8   8   SEP #$30          ; Normalize both widths.
3D:F959   8   8   DEC $39           ; Decrement the byte before checking its sign.
3D:F95B   8   8   BPL $3D:F994      ; Zero still waits and only submits.
3D:F95D   8   8   LDA #$02
3D:F95F   8   8   STA $01           ; Set body routine two.
3D:F961   8   8   STA $1F54         ; Publish combat to the room.
3D:F964   8   8   STZ $02           ; Reset movement and attack steps and their mirrors.
3D:F966   8   8   STZ $1F55
3D:F969   8   8   STZ $03
3D:F96B   8   8   STZ $1F56
3D:F96E   8   8   STZ $3C           ; Reset turn flag, hurt timer and pending hurt byte.
3D:F970   8   8   STZ $3B
3D:F972   8   8   STZ $36
3D:F974   8   8   LDA #$00
3D:F976   8   8   STA $7FCD90       ; Clear the shared shot count.
3D:F97A   8   8   STA $7FCD92       ; Clear the depth band while preserving $7F:CD91.
3D:F97E   8   8   LDA #$1E
3D:F980   8   8   STA $39           ; Set the first volley timer to thirty.
3D:F982   8   8   LDA #$7F
3D:F984   8   8   STA $3D           ; Set movement timer to 127.
3D:F986   8   8   LDA #$E0
3D:F988   8   8   STA $20           ; Install the combat box offset $C8E0 using two writes.
3D:F98A   8   8   LDA #$C8
3D:F98C   8   8   STA $21
3D:F98E   8   8   LDA #$02
3D:F990   8   8   JSL $04B967       ; Start script two.
3D:F994   8   8   JML $02D636       ; Both waiting and activation end in submission.
```

### 3D:F998

Handle body offset six.

```asm
; Source    M   X   Instruction       Interpretation
3D:F998   8   8   LDA $33
3D:F99A   8   8   BMI $3D:F9A0      ; Negative +$33 takes the shared status service.
3D:F99C   8   8   DEC $30
3D:F99E   8   8   BNE $3D:F9B1      ; A nonzero decremented timer runs combat instead.
3D:F9A0   8   8   JML $02DB3F       ; Tail-call the shared service.
```

### 3D:F9A4

Resume combat at offset eight.

```asm
; Source    M   X   Instruction       Interpretation
3D:F9A4   8   8   LDA #$02
3D:F9A6   8   8   STA $01           ; Restore routine two.
3D:F9A8   8   8   STA $1F54         ; Mirror that value.
3D:F9AB   8   8   BRA $3D:F9B1      ; Run the combat path immediately.
```

### 3D:F9AD

Forward body offset ten.

```asm
; Source    M   X   Instruction       Interpretation
3D:F9AD   8   8   JML $02DDF6       ; Use the shared status routine.
```

### 3D:F9B1

Process an in-progress turn.

```asm
; Source    M   X   Instruction       Interpretation
3D:F9B1   8   8   JSL $02D636       ; Submit before moving.
3D:F9B5   8   8   LDA $3C
3D:F9B7   8   8   BEQ $3D:F9C1      ; A clear turn flag chooses regular movement.
3D:F9B9   8   8   JSR $FC0E         ; Apply the bob offset while turning.
3D:F9BC   8   8   JSR $FBF1         ; Check the turn marker.
3D:F9BF   8   8   BRA $3D:F9C4      ; Skip normal movement.
```

### 3D:F9C1

Update movement, volley, damage and player contact in order.

```asm
; Source    M   X   Instruction       Interpretation
3D:F9C1   8   8   JSR $F9F9         ; Apply swimming and terrain response.
3D:F9C4   8   8   DEC $3D           ; Both turn and swimming paths decrement the movement timer.
3D:F9C6   8   8   LDX $03
3D:F9C8   8   8   JSR ($FB5E,X)     ; Dispatch the volley before resolving a weapon hit.
3D:F9CB   8   8   JSL $04CB74       ; Scan player weapons.
3D:F9CF   8   8   BMI $3D:F9E4      ; A negative result bypasses animation advancement and player contact.
3D:F9D1   8   8   BEQ $3D:F9D5      ; Zero skips the new hurt increment.
3D:F9D3   8   8   INC $36           ; Latch a surviving hit.
3D:F9D5   8   8   LDA $36
3D:F9D7   8   8   BEQ $3D:F9DC      ; Skip hurt logic when the latch is clear.
3D:F9D9   8   8   JSR $FC33         ; Update the hurt timer.
3D:F9DC   8   8   JSL $04B94A       ; Advance the script.
3D:F9E0   8   8   JML $04CB31       ; Offer contact last.
```

### 3D:F9E4

Publish defeat before body removal.

```asm
; Source    M   X   Instruction       Interpretation
3D:F9E4   8   8   JSR $FC1E         ; Select directional hurt.
3D:F9E7   8   8   LDA #$04
3D:F9E9   8   8   STA $01           ; Enter routine four.
3D:F9EB   8   8   STA $1F54         ; Publish four for both projectile variants.
3D:F9EE   8   8   STZ $02           ; Reset local movement and its room mirror.
3D:F9F0   8   8   STZ $1F55
3D:F9F3   8   8   STZ $03           ; Clear the volley state and its mirror.
3D:F9F5   8   8   STZ $1F56
3D:F9F8   8   8   RTL
```

### 3D:FCB2

Request a small effect slot.

```asm
; Source    M   X   Instruction       Interpretation
3D:FCB2   8   8   JSL $02D859       ; The allocator returns M8/X16 on both outcomes.
```

### 3D:FCB6

Link the helper to its parent.

```asm
; Source    M   X   Instruction       Interpretation
3D:FCB6   8  16   BNE $3D:FCE9      ; A nonzero allocator result skips every slot and link write.
3D:FCB8   8  16   REP #$10
3D:FCBA   8  16   INC $0000,X       ; Activate the empty record.
3D:FCBD   8  16   LDA #$1E
3D:FCBF   8  16   STA $000A,X       ; Install effect $1E.
3D:FCC2   8  16   LDA $18
3D:FCC4   8  16   STA $0018,X       ; Copy the owner lookup byte.
3D:FCC7   8  16   LDA $38
3D:FCC9   8  16   INC A
3D:FCCA   8  16   INC A
3D:FCCB   8  16   STA $0011,X       ; Add two to the saved attributes.
3D:FCCE   8  16   LDA $16
3D:FCD0   8  16   STA $0016,X       ; Reuse the body assembly.
3D:FCD3   8  16   LDA #$06
3D:FCD5   8  16   STA $0012,X       ; Write six to +$12.
3D:FCD8   8  16   LDA #$07
3D:FCDA   8  16   STA $001E,X       ; Seed script seven at +$1E.
3D:FCDD   8  16   REP #$20
3D:FCDF  16  16   TDC               ; TDC supplies the full enemy base.
3D:FCE0  16  16   STA $001B,X       ; Store the owner pointer at helper +$1B.
3D:FCE3  16  16   STX $3E           ; Store the helper base back at body +$3E.
3D:FCE5  16  16   SEP #$30          ; Restore byte widths on success.
3D:FCE7   8   8   LDA #$00
3D:FCE9   8   8   RTS               ; Failure can arrive with X16. RTS is independent of that width.
```

### 02:D859

Search forty compact effect records.

```asm
; Source    M   X   Instruction       Interpretation
02:D859   8   8   REP #$30
02:D85B  16  16   LDX #$1818        ; First base $1818.
02:D85E  16  16   LDA $0000,X       ; Test both header bytes for vacancy.
02:D861  16  16   BEQ $02:D8C1      ; Take the success exit with the free address in X.
02:D863  16  16   TXA
02:D864  16  16   CLC
02:D865  16  16   ADC #$0020        ; Advance by $20.
02:D868  16  16   TAX
02:D869  16  16   CPX #$1D18        ; Exclusive end $1D18.
02:D86C  16  16   BCC $02:D85E      ; Keep scanning below the limit.
02:D86E  16  16   SEP #$20
02:D870   8  16   LDA #$01          ; Exhaustion reports one with Z clear.
02:D872   8  16   RTL
```

### 02:D8C1

Return a compact slot.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C1  16  16   SEP #$22          ; Force M8 and Z set while preserving wide X.
02:D8C3   8  16   RTL
```

### 00:DB07

Dispatch a compact effect slot.

```asm
; Source    M   X   Instruction       Interpretation
00:DB07   8   8   REP #$20
00:DB09  16   8   LDA #$1818        ; Start at $1818.
00:DB0C  16   8   TCD               ; Install D.
00:DB0D  16   8   SEP #$30          ; Force byte registers.
00:DB0F   8   8   LDA $00
00:DB11   8   8   BEQ $00:DB1E      ; Skip inactive records.
00:DB13   8   8   LDA #$80
00:DB15   8   8   TRB $0E           ; Reset visibility bit 7.
00:DB17   8   8   LDA $0A
00:DB19   8   8   ASL A             ; Double the effect ID.
00:DB1A   8   8   TAX
00:DB1B   8   8   JSR ($F527,X)     ; ID $1E uses $F563.
00:DB1E   8   8   REP #$21
00:DB20  16   8   TDC
00:DB21  16   8   ADC #$0020        ; Advance by $20.
00:DB24  16   8   CMP #$1D18
00:DB27  16   8   BCC $00:DB0C      ; Continue below $1D18.
00:DB29  16   8   SEP #$30
00:DB2B   8   8   RTS
```

### 00:F640

Enter effect $1E.

```asm
; Source    M   X   Instruction       Interpretation
00:F640   8   8   JSL $02F730       ; Long call to the linked helper.
00:F644   8   8   RTS
```

### 02:F730

Choose one of three helper routines.

```asm
; Source    M   X   Instruction       Interpretation
02:F730   8   8   LDX $01           ; Use even lifecycle offset.
02:F732   8   8   JSR ($F736,X)     ; Dispatch through three bank-$02 words.
02:F735   8   8   RTL
```

### 02:F73C

Validate the owner and repurpose the script field as its pointer.

```asm
; Source    M   X   Instruction       Interpretation
02:F73C   8   8   SEP #$20
02:F73E   8   8   REP #$10
02:F740   8  16   LDX $1B           ; Load owner from +$1B as a word.
02:F742   8  16   LDA $0000,X
02:F745   8  16   BEQ $02:F781      ; An inactive owner schedules retirement.
02:F747   8  16   LDA $003E,X       ; Read only the low byte of owner +$3E.
02:F74A   8  16   SEP #$10
02:F74C   8   8   BEQ $02:F781      ; A zero byte also retires the helper.
02:F74E   8   8   LDA #$02
02:F750   8   8   STA $01           ; Select active routine two.
02:F752   8   8   STZ $02           ; Clear the substep.
02:F754   8   8   LDA $1E           ; Read the seeded script seven.
02:F756   8   8   JSL $04B967       ; Select the script before overwriting its seed.
02:F75A   8   8   REP #$20
02:F75C  16   8   LDA $1B
02:F75E  16   8   STA $1E           ; Copy the owner pointer into +$1E and +$1F.
02:F760  16   8   SEP #$20
02:F762   8   8   RTS
```

### 02:F763

Revalidate the link before updating the helper.

```asm
; Source    M   X   Instruction       Interpretation
02:F763   8   8   REP #$10
02:F765   8  16   LDX $1E           ; Read the relocated parent pointer.
02:F767   8  16   LDA $0000,X
02:F76A   8  16   BEQ $02:F781      ; An inactive parent selects retirement.
02:F76C   8  16   LDA $003E,X       ; The low byte is a gate, without a full pointer equality test.
02:F76F   8  16   SEP #$10
02:F771   8   8   BEQ $02:F781      ; Zero indicates a cleared link.
02:F773   8   8   JSL $02D636       ; Submit before copying fresh parent coordinates.
02:F777   8   8   JSL $04B94A       ; Advance the script.
02:F77B   8   8   LDX $02
02:F77D   8   8   JSR ($F788,X)     ; Dispatch follow or free movement.
02:F780   8   8   RTS
```

### 02:F781

Schedule helper cleanup.

```asm
; Source    M   X   Instruction       Interpretation
02:F781   8   8   SEP #$10          ; Normalize either incoming index width.
02:F783   8   8   LDA #$04
02:F785   8   8   STA $01           ; Select routine four for a later pass.
02:F787   8   8   RTS
```

### 02:F78C

Follow the active parent unless the link byte equals one.

```asm
; Source    M   X   Instruction       Interpretation
02:F78C   8   8   REP #$30
02:F78E  16  16   LDX $1E           ; Reload the owner pointer.
02:F790  16  16   LDA $003E,X
02:F793  16  16   AND #$00FF        ; Discard the high byte of owner +$3E.
02:F796  16  16   CMP #$0001
02:F799  16  16   BEQ $02:F7AF      ; One selects independent motion. No normal helper address has low byte one.
02:F79B  16  16   LDA $0005,X
02:F79E  16  16   STA $05           ; Copy parent integer X only.
02:F7A0  16  16   LDA $0008,X
02:F7A3  16  16   STA $08           ; Copy parent integer Y only.
02:F7A5  16  16   SEP #$20
02:F7A7   8  16   LDA $0011,X
02:F7AA   8  16   STA $11           ; Mirror the parent's current flags.
02:F7AC   8  16   SEP #$10
02:F7AE   8   8   RTS
```

### 02:F7AF

Arm the separate motion path.

```asm
; Source    M   X   Instruction       Interpretation
02:F7AF  16  16   LDA #$0300
02:F7B2  16  16   STA $1C           ; Set upward velocity to three pixels per update.
02:F7B4  16  16   STZ $1A           ; Clear horizontal velocity.
02:F7B6  16  16   SEP #$30
02:F7B8   8   8   LDA #$02
02:F7BA   8   8   STA $02           ; Enter substep two. This requires a special owner byte.
02:F7BC   8   8   RTS
```

### 02:F7BD

Move independently if the sentinel was supplied.

```asm
; Source    M   X   Instruction       Interpretation
02:F7BD   8   8   JSL $02D78E       ; Apply both stored velocity words.
02:F7C1   8   8   RTS
```

### 02:F7C2

Retire the helper.

```asm
; Source    M   X   Instruction       Interpretation
02:F7C2   8   8   JSL $02D928       ; Clear the compact record through the shared service.
02:F7C6   8   8   RTS
```

### 3D:F9F9

Advance and resolve terrain before changing the stored velocity.

```asm
; Source    M   X   Instruction       Interpretation
3D:F9F9   8   8   SEP #$30
3D:F9FB   8   8   JSL $02D78E       ; Integrate both components.
3D:F9FF   8   8   JSL $04C0F7       ; Probe terrain at the moved position.
3D:FA03   8   8   LDA $2B
3D:FA05   8   8   BIT #$03
3D:FA07   8   8   BEQ $3D:FA19      ; No side contact reaches the depth logic.
3D:FA09   8   8   REP #$20
3D:FA0B  16   8   LDA $1A
3D:FA0D  16   8   EOR #$FFFF
3D:FA10  16   8   INC A
3D:FA11  16   8   STA $1A           ; Negate signed horizontal velocity in sixteen bits.
3D:FA13  16   8   SEP #$20
3D:FA15   8   8   INC $3C           ; Mark a turn.
3D:FA17   8   8   BRA $3D:FA3D      ; A side hit skips this update's depth handler.
```

### 3D:FA19

Enter hover when the movement clock is negative.

```asm
; Source    M   X   Instruction       Interpretation
3D:FA19   8   8   LDA $7FCD92       ; Load the shared depth band.
3D:FA1D   8   8   TAY
3D:FA1E   8   8   LDA $3D
3D:FA20   8   8   BPL $3D:FA34      ; A nonnegative clock uses the ordinary depth table.
3D:FA22   8   8   STZ $1A           ; Clear all four velocity bytes.
3D:FA24   8   8   STZ $1B
3D:FA26   8   8   STZ $1C
3D:FA28   8   8   STZ $1D
3D:FA2A   8   8   LDA #$3C
3D:FA2C   8   8   STA $3D           ; Set sixty.
3D:FA2E   8   8   LDA #$08
3D:FA30   8   8   STA $02           ; Select hover immediately.
3D:FA32   8   8   BRA $3D:FA38      ; Skip index scaling because hover loads its own index.
```

### 3D:FA34

Dispatch seven swim phases.

```asm
; Source    M   X   Instruction       Interpretation
3D:FA34   8   8   TYA
3D:FA35   8   8   ASL A             ; Multiply the band by four to index four threshold bytes.
3D:FA36   8   8   ASL A
3D:FA37   8   8   TAY
3D:FA38   8   8   LDX $02           ; Load the current phase as an even offset.
3D:FA3A   8   8   JSR ($FA3E,X)     ; Dispatch the selected handler.
3D:FA3D   8   8   RTS
```

### 3D:FA4C

Test the upper boundary of the current band.

```asm
; Source    M   X   Instruction       Interpretation
3D:FA4C   8   8   SEP #$20
3D:FA4E   8   8   LDA $C8FE,Y       ; Compare the first threshold against the low integer Y byte.
3D:FA51   8   8   CMP $08
3D:FA53   8   8   BMI $3D:FA66      ; A negative subtraction result selects braking.
3D:FA55   8   8   LDA #$02
3D:FA57   8   8   STA $02           ; Otherwise select phase two, including equality.
3D:FA59   8   8   REP #$20
3D:FA5B  16   8   LDA $1C
3D:FA5D  16   8   EOR #$FFFF
3D:FA60  16   8   INC A
3D:FA61  16   8   STA $1C           ; Negate signed vertical speed.
3D:FA63  16   8   SEP #$20
3D:FA65   8   8   RTS
```

### 3D:FA66

Brake rising motion.

```asm
; Source    M   X   Instruction       Interpretation
3D:FA66   8   8   REP #$20
3D:FA68  16   8   LDA $1C
3D:FA6A  16   8   CMP #$0040
3D:FA6D  16   8   BMI $3D:FA75      ; For normal speeds, values below 64 skip braking.
3D:FA6F  16   8   SEC
3D:FA70  16   8   SBC #$0010
3D:FA73  16   8   STA $1C           ; Subtract sixteen subpixels from upward velocity.
3D:FA75  16   8   SEP #$20
3D:FA77   8   8   RTS
```

### 3D:FA78

Compare against the first center threshold.

```asm
; Source    M   X   Instruction       Interpretation
3D:FA78   8   8   SEP #$20
3D:FA7A   8   8   LDA $C8FF,Y       ; Use byte one of the current band.
3D:FA7D   8   8   CMP $08
3D:FA7F   8   8   BPL $3D:FA86      ; A nonnegative result includes equality and keeps accelerating.
3D:FA81   8   8   LDA #$04
3D:FA83   8   8   STA $02           ; Crossing downward selects phase four.
3D:FA85   8   8   RTS
```

### 3D:FA86

Accelerate downward.

```asm
; Source    M   X   Instruction       Interpretation
3D:FA86   8   8   REP #$20
3D:FA88  16   8   LDA $1C
3D:FA8A  16   8   CMP #$FF40
3D:FA8D  16   8   BMI $3D:FA95      ; Skip if the difference from minus 192 is negative.
3D:FA8F  16   8   SEC
3D:FA90  16   8   SBC #$0010
3D:FA93  16   8   STA $1C           ; Subtract sixteen, including at exactly minus 192.
3D:FA95  16   8   SEP #$20
3D:FA97   8   8   RTS
```

### 3D:FA98

Reverse at the lower edge.

```asm
; Source    M   X   Instruction       Interpretation
3D:FA98   8   8   SEP #$20
3D:FA9A   8   8   LDA $C900,Y       ; Use threshold byte two.
3D:FA9D   8   8   CMP $08
3D:FA9F   8   8   BPL $3D:FAB2      ; Equality stays in the braking path.
3D:FAA1   8   8   LDA #$06
3D:FAA3   8   8   STA $02           ; Select phase six on crossing.
3D:FAA5   8   8   REP #$20
3D:FAA7  16   8   LDA $1C
3D:FAA9  16   8   EOR #$FFFF
3D:FAAC  16   8   INC A
3D:FAAD  16   8   STA $1C           ; Negate the stored velocity.
3D:FAAF  16   8   SEP #$20
3D:FAB1   8   8   RTS
```

### 3D:FAB2

Brake descending motion.

```asm
; Source    M   X   Instruction       Interpretation
3D:FAB2   8   8   REP #$20
3D:FAB4  16   8   LDA $1C
3D:FAB6  16   8   CMP #$FFC0
3D:FAB9  16   8   BPL $3D:FAC1      ; For ordinary speeds skip when velocity is at least minus 64.
3D:FABB  16   8   SEC
3D:FABC  16   8   SBC #$FFF0        ; Subtracting $FFF0 adds sixteen.
3D:FABF  16   8   STA $1C           ; Store the new speed.
3D:FAC1  16   8   SEP #$20
3D:FAC3   8   8   RTS
```

### 3D:FAC4

Test the return to center.

```asm
; Source    M   X   Instruction       Interpretation
3D:FAC4   8   8   SEP #$20
3D:FAC6   8   8   LDA $C901,Y       ; Use the fourth threshold.
3D:FAC9   8   8   CMP $08
3D:FACB   8   8   BMI $3D:FAD0      ; Negative difference continues acceleration.
3D:FACD   8   8   STZ $02           ; Otherwise resume phase zero.
3D:FACF   8   8   RTS
```

### 3D:FAD0

Accelerate upward.

```asm
; Source    M   X   Instruction       Interpretation
3D:FAD0   8   8   REP #$20
3D:FAD2  16   8   LDA $1C
3D:FAD4  16   8   CMP #$00C0
3D:FAD7  16   8   BPL $3D:FADF      ; At least 192 skips the adjustment in the normal range.
3D:FAD9  16   8   CLC
3D:FADA  16   8   ADC #$0010
3D:FADD  16   8   STA $1C           ; Store the speed plus sixteen.
3D:FADF  16   8   SEP #$20
3D:FAE1   8   8   RTS
```

### 3D:FAE2

Bob until the hold expires.

```asm
; Source    M   X   Instruction       Interpretation
3D:FAE2   8   8   SEP #$20
3D:FAE4   8   8   JSR $FC0E         ; Apply the same offset function as during a turn.
3D:FAE7   8   8   LDA $3D
3D:FAE9   8   8   BMI $3D:FAED      ; A negative timer can finish the hold.
3D:FAEB   8   8   BNE $3D:FB04      ; Positive timers return.
3D:FAED   8   8   LDA #$7F
3D:FAEF   8   8   STA $3D           ; Reload 127.
3D:FAF1   8   8   LDA #$0A
3D:FAF3   8   8   STA $02           ; Select phase $0A.
3D:FAF5   8   8   LDA $7FCD92
3D:FAF9   8   8   ASL A             ; Double the band for a word table.
3D:FAFA   8   8   TAY
3D:FAFB   8   8   REP #$20
3D:FAFD  16   8   LDA $C8FA,Y       ; Select minus 192 for band zero and plus 192 for band one.
3D:FB00  16   8   STA $1C           ; Store the new vertical speed.
3D:FB02  16   8   SEP #$20
3D:FB04   8   8   RTS
```

### 3D:FB05

Move from the upper band toward the lower one.

```asm
; Source    M   X   Instruction       Interpretation
3D:FB05   8   8   SEP #$20
3D:FB07   8   8   LDA $7FCD92
3D:FB0B   8   8   BNE $3D:FB15      ; Nonzero band uses the other threshold.
3D:FB0D   8   8   LDA $08
3D:FB0F   8   8   CMP #$80
3D:FB11   8   8   BMI $3D:FB27      ; Test the sign of low Y minus $80.
3D:FB13   8   8   BRA $3D:FB1B      ; A nonnegative result stops the transition.
```

### 3D:FB15

Finish a depth transition.

```asm
; Source    M   X   Instruction       Interpretation
3D:FB15   8   8   LDA $08
3D:FB17   8   8   CMP #$70
3D:FB19   8   8   BPL $3D:FB27      ; In the return direction only a negative low-Y difference from $70 reaches the stop.
3D:FB1B   8   8   STZ $1C           ; Clear vertical velocity.
3D:FB1D   8   8   STZ $1D
3D:FB1F   8   8   LDA #$01
3D:FB21   8   8   STA $3D           ; Set the clock to one before the common decrement.
3D:FB23   8   8   LDA #$0C
3D:FB25   8   8   STA $02           ; Choose phase $0C.
3D:FB27   8   8   RTS
```

### 3D:FB28

Switch bands and choose travel direction.

```asm
; Source    M   X   Instruction       Interpretation
3D:FB28   8   8   SEP #$20
3D:FB2A   8   8   LDA $3D
3D:FB2C   8   8   BMI $3D:FB30
3D:FB2E   8   8   BNE $3D:FB5D      ; Positive time still waits.
3D:FB30   8   8   LDA $7FCD92
3D:FB34   8   8   EOR #$01
3D:FB36   8   8   STA $7FCD92       ; Toggle only bit zero of the band.
3D:FB3A   8   8   LDA #$7F
3D:FB3C   8   8   STA $3D           ; Reset the movement clock to 127.
3D:FB3E   8   8   STZ $02           ; Select normal swimming.
3D:FB40   8   8   JSL $04D308       ; Read the target heading.
3D:FB44   8   8   CMP #$10
3D:FB46   8   8   REP #$20
3D:FB48  16   8   BPL $3D:FB4F      ; Headings at least sixteen choose negative speed.
3D:FB4A  16   8   LDA #$00C0
3D:FB4D  16   8   BRA $3D:FB52      ; Join with positive speed $00C0.
```

### 3D:FB4F

Finish the direction change.

```asm
; Source    M   X   Instruction       Interpretation
3D:FB4F  16   8   LDA #$FF40        ; Choose minus 192.
3D:FB52  16   8   STA $1A           ; Store horizontal speed.
3D:FB54  16   8   LDA #$00C0
3D:FB57  16   8   STA $1C           ; Set upward speed to 192.
3D:FB59  16   8   SEP #$20
3D:FB5B   8   8   INC $3C           ; Mark a turn.
3D:FB5D   8   8   RTS
```

### 3D:FBF1

End a turn only on the exact script marker.

```asm
; Source    M   X   Instruction       Interpretation
3D:FBF1   8   8   SEP #$20
3D:FBF3   8   8   LDA $0F
3D:FBF5   8   8   CMP #$01
3D:FBF7   8   8   BNE $3D:FC0D      ; A flags byte unequal to one leaves the turn pending.
3D:FBF9   8   8   REP #$20
3D:FBFB  16   8   LDA $1A
3D:FBFD  16   8   SEP #$20
3D:FBFF   8   8   BMI $3D:FC05      ; Negative velocity selects script two.
3D:FC01   8   8   LDA #$01
3D:FC03   8   8   BRA $3D:FC07      ; Positive or zero velocity selects script one.
```

### 3D:FC05

Install the turn script.

```asm
; Source    M   X   Instruction       Interpretation
3D:FC05   8   8   LDA #$02          ; Use script two for the negative path.
3D:FC07   8   8   JSL $04B967       ; Select the requested script.
3D:FC0B   8   8   STZ $3C           ; Clear the turn flag.
3D:FC0D   8   8   RTS
```

### 3D:FC0E

Apply a byte-sized bob offset.

```asm
; Source    M   X   Instruction       Interpretation
3D:FC0E   8   8   SEP #$20
3D:FC10   8   8   LDA $3D
3D:FC12   8   8   AND #$1F          ; Use only five timer bits.
3D:FC14   8   8   TAY
3D:FC15   8   8   LDA $C908,Y       ; Index one of 32 signed byte offsets.
3D:FC18   8   8   CLC
3D:FC19   8   8   ADC $08
3D:FC1B   8   8   STA $08           ; Only the low integer Y byte changes. Carry never propagates to the page.
3D:FC1D   8   8   RTS
```

### 3D:FC1E

Select a directional hurt pose.

```asm
; Source    M   X   Instruction       Interpretation
3D:FC1E   8   8   SEP #$20
3D:FC20   8   8   JSL $04D308       ; Read integer aim.
3D:FC24   8   8   CMP #$10
3D:FC26   8   8   BPL $3D:FC2C      ; Headings sixteen and above choose selector six.
3D:FC28   8   8   LDA #$05
3D:FC2A   8   8   BRA $3D:FC2E      ; The lower half chooses selector five.
```

### 3D:FC2C

Commit the hurt selector.

```asm
; Source    M   X   Instruction       Interpretation
3D:FC2C   8   8   LDA #$06          ; Use six for the upper half.
3D:FC2E   8   8   JSL $04B967       ; Select the hurt script.
3D:FC32   8   8   RTS
```

### 3D:FC33

Start a new hurt interval.

```asm
; Source    M   X   Instruction       Interpretation
3D:FC33   8   8   SEP #$20
3D:FC35   8   8   LDA $3B
3D:FC37   8   8   BNE $3D:FC46      ; An active countdown bypasses initialization.
3D:FC39   8   8   JSR $FC1E         ; Choose the pose once.
3D:FC3C   8   8   LDA #$0E
3D:FC3E   8   8   TRB $11           ; Clear attribute mask $0E.
3D:FC40   8   8   LDA #$0A
3D:FC42   8   8   STA $3B           ; Seed ten.
3D:FC44   8   8   BRA $3D:FC74      ; Return without decrementing on admission.
```

### 3D:FC46

Restore combat after the hurt timer.

```asm
; Source    M   X   Instruction       Interpretation
3D:FC46   8   8   LDA $38
3D:FC48   8   8   TSB $11           ; Reapply saved attributes.
3D:FC4A   8   8   DEC $3B           ; Count down.
3D:FC4C   8   8   BMI $3D:FC50      ; Negative also exits hurt.
3D:FC4E   8   8   BNE $3D:FC74      ; A positive remainder waits.
3D:FC50   8   8   STZ $36           ; Clear the latch.
3D:FC52   8   8   LDA #$E0
3D:FC54   8   8   STA $20           ; Restore the combat box pointer using two byte stores.
3D:FC56   8   8   LDA #$C8
3D:FC58   8   8   STA $21
3D:FC5A   8   8   STZ $3B           ; Clear the timer.
3D:FC5C   8   8   LDA $02
3D:FC5E   8   8   LSR A             ; Halve the phase to index a seven-byte selector row.
3D:FC5F   8   8   TAY
3D:FC60   8   8   REP #$20
3D:FC62  16   8   LDA $1A
3D:FC64  16   8   SEP #$20
3D:FC66   8   8   BMI $3D:FC6D      ; Negative horizontal velocity selects the second row.
3D:FC68   8   8   LDA $C8EC,Y       ; Read the first row.
3D:FC6B   8   8   BRA $3D:FC70      ; Join script selection.
```

### 3D:FC6D

Complete hurt recovery.

```asm
; Source    M   X   Instruction       Interpretation
3D:FC6D   8   8   LDA $C8F3,Y       ; Read the second selector row.
3D:FC70   8   8   JSL $04B967       ; Install the chosen swimming script.
3D:FC74   8   8   RTS
```

### 3D:FB62

Wait for all shots before winding up.

```asm
; Source    M   X   Instruction       Interpretation
3D:FB62   8   8   LDA $7FCD90
3D:FB66   8   8   BNE $3D:FB7F      ; A nonzero shared count freezes the timer.
3D:FB68   8   8   DEC $39
3D:FB6A   8   8   BNE $3D:FB7F      ; Positive time keeps waiting.
3D:FB6C   8   8   LDA #$1E
3D:FB6E   8   8   STA $39           ; Reload thirty for the first attempt.
3D:FB70   8   8   STZ $35           ; Reset the successful shot index.
3D:FB72   8   8   LDA $0B
3D:FB74   8   8   EOR #$01          ; Toggle bit zero before the first shot. Placement sub-ID zero therefore chooses guided fire.
3D:FB76   8   8   STA $0B
3D:FB78   8   8   LDA #$02
3D:FB7A   8   8   STA $03           ; Select firing.
3D:FB7C   8   8   STA $1F56         ; Mirror the attack step.
3D:FB7F   8   8   RTS
```

### 3D:FB80

Match the count before decrementing the next attempt timer.

```asm
; Source    M   X   Instruction       Interpretation
3D:FB80   8   8   SEP #$30
3D:FB82   8   8   LDX $0B
3D:FB84   8   8   LDA $C8EA,X       ; Two count bytes select six ballistic or three guided attempts.
3D:FB87   8   8   CMP $35
3D:FB89   8   8   BNE $3D:FB95      ; Unequal counts enter the timer path.
3D:FB8B   8   8   STZ $03           ; Equality resets the attack step and mirror.
3D:FB8D   8   8   STZ $1F56
3D:FB90   8   8   LDA #$1E
3D:FB92   8   8   STA $39           ; Reload thirty.
3D:FB94   8   8   RTS
```

### 3D:FB95

Attempt one shot every thirty updates.

```asm
; Source    M   X   Instruction       Interpretation
3D:FB95   8   8   DEC $39
3D:FB97   8   8   BNE $3D:FBA0      ; Nonzero skips allocation.
3D:FB99   8   8   JSR $FC75         ; Request a hostile projectile slot.
3D:FB9C   8   8   LDA #$1E
3D:FB9E   8   8   STA $39           ; Reload the timer even after failure.
3D:FBA0   8   8   RTS
```

### 3D:FC75

Commit the volley index only after successful allocation.

```asm
; Source    M   X   Instruction       Interpretation
3D:FC75   8   8   REP #$10
3D:FC77   8  16   JSL $02D8DE       ; Search the hostile pool with a wide index.
3D:FC7B   8  16   BNE $3D:FCAF      ; Failure skips all record writes and the index increment.
3D:FC7D   8  16   INC $0000,X       ; Activate the free record.
3D:FC80   8  16   LDA #$30
3D:FC82   8  16   STA $000A,X       ; Set ID $30.
3D:FC85   8  16   LDA $35
3D:FC87   8  16   STA $0037,X       ; Copy the old shot index.
3D:FC8A   8  16   INC $35           ; Advance the body index only now.
3D:FC8C   8  16   LDA $18
3D:FC8E   8  16   STA $0018,X       ; Copy the lookup byte.
3D:FC91   8  16   LDA $16
3D:FC93   8  16   STA $0016,X       ; Copy the assembly.
3D:FC96   8  16   LDA $0B
3D:FC98   8  16   ASL A
3D:FC99   8  16   STA $000B,X       ; Store twice the mode as the variant offset.
3D:FC9C   8  16   LDA $38
3D:FC9E   8  16   INC A
3D:FC9F   8  16   INC A
3D:FCA0   8  16   STA $0011,X       ; Store attributes plus two.
3D:FCA3   8  16   REP #$20
3D:FCA5  16  16   LDA $05
3D:FCA7  16  16   STA $0005,X       ; Copy integer X without the fraction.
3D:FCAA  16  16   LDA $08
3D:FCAC  16  16   STA $0008,X       ; Copy integer Y without the fraction.
3D:FCAF  16  16   SEP #$30          ; Normalize both widths on either path.
3D:FCB1   8   8   RTS
```

### 3D:FBA1

Dispatch the three defeat steps.

```asm
; Source    M   X   Instruction       Interpretation
3D:FBA1   8   8   LDX $3A           ; Use +$3A as an even offset.
3D:FBA3   8   8   JMP ($FBA6,X)     ; Index the three bank-$3D words.
```

### 3D:FBAC

Disconnect the helper before the shared defeat delay.

```asm
; Source    M   X   Instruction       Interpretation
3D:FBAC   8   8   STZ $3E           ; Clear both bytes of the parent's helper link.
3D:FBAE   8   8   STZ $3F
3D:FBB0   8   8   LDA #$01
3D:FBB2   8   8   STA $0B           ; Set the nonzero completion flag in +$0B.
3D:FBB4   8   8   JSL $02E0BA       ; Start the common delay and player hold.
3D:FBB8   8   8   LDA #$1E
3D:FBBA   8   8   STA $39           ; Override the default sixty with thirty.
3D:FBBC   8   8   RTL
```

### 3D:FBBD

Continue defeat processing.

```asm
; Source    M   X   Instruction       Interpretation
3D:FBBD   8   8   JML $02E0E6       ; Tail-call the shared delay handler.
```

### 02:E0BA

Start the shared defeat path.

```asm
; Source    M   X   Instruction       Interpretation
02:E0BA   8   8   SEP #$30          ; Force both byte widths.
02:E0BC   8   8   STZ $00CB         ; Clear three low RAM bytes.
02:E0BF   8   8   STZ $00CC
02:E0C2   8   8   STZ $00CD
02:E0C5   8   8   STZ $34           ; Clear the completion latch.
02:E0C7   8   8   INC $3A           ; Increment the step twice to two.
02:E0C9   8   8   INC $3A
02:E0CB   8   8   LDA #$3C
02:E0CD   8   8   STA $39           ; Set the default delay to sixty.
02:E0CF   8   8   STZ $1F1F         ; Reset two global bytes.
02:E0D2   8   8   STZ $1F20
02:E0D5   8   8   JSL $04D1CA       ; Request a player wait again.
02:E0D9   8   8   LDA #$7F
02:E0DB   8   8   STA $1F4F         ; Set $1F4F to $7F.
02:E0DE   8   8   LDA $38
02:E0E0   8   8   TSB $11           ; Merge saved attributes.
02:E0E2   8   8   JML $02D636       ; Submit and return to the caller.
```

### 02:E0E6

Count down while submitting.

```asm
; Source    M   X   Instruction       Interpretation
02:E0E6   8   8   LDA $39
02:E0E8   8   8   BEQ $02:E0EE      ; Test zero before decrementing. Thirty decrements precede the first zero-entry call.
02:E0EA   8   8   DEC $39
02:E0EC   8   8   BRA $02:E0E2      ; Reuse the visibility tail.
```

### 02:E0EE

Poll the room sequence.

```asm
; Source    M   X   Instruction       Interpretation
02:E0EE   8   8   JSL $3FE1C9       ; Call the room state machine.
02:E0F2   8   8   LDA $34
02:E0F4   8   8   BPL $02:E0FA      ; Nonnegative +$34 keeps waiting.
02:E0F6   8   8   INC $3A           ; Increment twice to reach cleanup.
02:E0F8   8   8   INC $3A
02:E0FA   8   8   RTL
```

### 3F:E1C9

Dispatch shared room progress.

```asm
; Source    M   X   Instruction       Interpretation
3F:E1C9   8   8   LDA #$7F
3F:E1CB   8   8   STA $1F4F         ; Reassert $1F4F.
3F:E1CE   8   8   LDX $02
3F:E1D0   8   8   JMP ($E1D3,X)     ; The final phase uses offset four.
```

### 3F:E209

Dispatch the intermediate room phase.

```asm
; Source    M   X   Instruction       Interpretation
3F:E209   8   8   LDX $03
3F:E20B   8   8   JMP ($E20E,X)     ; Offset four checks the final task signal.
```

### 3F:E258

Await the high-bit task signal.

```asm
; Source    M   X   Instruction       Interpretation
3F:E258   8   8   LDA $0058
3F:E25B   8   8   BPL $3F:E267      ; Nonnegative $0058 returns.
3F:E25D   8   8   LDA #$3C
3F:E25F   8   8   STA $35           ; Start a final sixty-count hold.
3F:E261   8   8   LDA #$04
3F:E263   8   8   STA $02           ; Select phase four.
3F:E265   8   8   STZ $03           ; Clear the substep.
3F:E267   8   8   RTL
```

### 3F:E268

Conditionally restore global flags before signaling completion.

```asm
; Source    M   X   Instruction       Interpretation
3F:E268   8   8   DEC $35
3F:E26A   8   8   BNE $3F:E28D      ; Wait for zero.
3F:E26C   8   8   LDA $09FF
3F:E26F   8   8   AND #$7F
3F:E271   8   8   BEQ $3F:E289      ; Zero player HP skips both global clears.
3F:E273   8   8   LDA $0B
3F:E275   8   8   BEQ $3F:E289      ; A zero +$0B also skips them.
3F:E277   8   8   LDA $1FAE
3F:E27A   8   8   CMP #$0B
3F:E27C   8   8   BNE $3F:E283      ; Stage $0B alone tests $0CC8.
3F:E27E   8   8   LDA $0CC8
3F:E281   8   8   BNE $3F:E289      ; Nonzero there skips the clears.
3F:E283   8   8   STZ $1F45         ; Clear $1F45.
3F:E286   8   8   STZ $1F4F         ; Clear $1F4F.
3F:E289   8   8   LDA #$FF
3F:E28B   8   8   STA $34           ; Publish $FF to +$34 regardless of those skip conditions.
3F:E28D   8   8   RTL
```

### 3D:FBC1

Complete Hotareeca-specific room cleanup.

```asm
; Source    M   X   Instruction       Interpretation
3D:FBC1   8   8   LDX $1FAE         ; Use the stage index for the shared request.
3D:FBC4   8   8   LDA $890B,X
3D:FBC7   8   8   JSL $0084BC
3D:FBCB   8   8   STZ $0B           ; Reset the mode byte.
3D:FBCD   8   8   REP #$10          ; Widen indexes for the next service.
3D:FBCF   8  16   LDX #$00A0
3D:FBD2   8  16   LDY #$001C
3D:FBD5   8  16   JSL $01804A
3D:FBD9   8  16   SEP #$10          ; Narrow indexes again.
3D:FBDB   8   8   LDA #$81
3D:FBDD   8   8   TRB $1F5F         ; Clear bits zero and seven of $1F5F.
3D:FBE0   8   8   STZ $1F2C         ; Clear $1F2C.
3D:FBE3   8   8   LDA #$01
3D:FBE5   8   8   JSL $04D5E5       ; Request the row-one drop.
3D:FBE9   8   8   JSL $04D1EF       ; Attempt to release the player wait.
3D:FBED   8   8   JML $02D928       ; Clear the body header.
```

### 02:D8DE

Find an empty hostile projectile record.

```asm
; Source    M   X   Instruction       Interpretation
02:D8DE   8  16   REP #$30          ; Widen A and indexes.
02:D8E0  16  16   LDX #$1318        ; Start at $1318.
02:D8E3  16  16   LDA $0000,X       ; Require a zero two-byte header.
02:D8E6  16  16   BEQ $02:D8F8      ; An empty header branches to initialization.
02:D8E8  16  16   TXA
02:D8E9  16  16   CLC
02:D8EA  16  16   ADC #$0040        ; Advance by $40 bytes.
02:D8ED  16  16   TAX
02:D8EE  16  16   CPX #$1518        ; Stop before $1518 for eight available slots.
02:D8F1  16  16   BCC $02:D8E3      ; Continue below the bound.
02:D8F3  16  16   SEP #$20
02:D8F5   8  16   LDA #$01          ; Report nonzero on exhaustion.
02:D8F7   8  16   RTL
```

### 02:D8F8

Initialize the shared receiver default.

```asm
; Source    M   X   Instruction       Interpretation
02:D8F8  16  16   SEP #$20          ; Narrow A before writing a byte.
02:D8FA   8  16   LDA #$03
02:D8FC   8  16   STA $0028,X       ; Seed receiver three, subsequently replaced by the variant initializer.
02:D8FF   8  16   SEP #$22          ; Force Z set and keep the full X address.
02:D901   8  16   RTL
```

### 00:DC59

Process active hostile shots in slot order.

```asm
; Source    M   X   Instruction       Interpretation
00:DC59   8   8   REP #$20
00:DC5B  16   8   LDA #$1318        ; Start at the allocator's first slot.
00:DC5E  16   8   TCD               ; Use that base as D.
00:DC5F  16   8   SEP #$30          ; Restore byte widths before reading the header.
00:DC61   8   8   LDA $00
00:DC63   8   8   BEQ $00:DC68      ; Skip an empty status.
00:DC65   8   8   JSR $DCA9         ; Call the shot dispatcher.
00:DC68   8   8   LDA $1F26
00:DC6B   8   8   BNE $00:DC96      ; An active gate switches to another continuation.
00:DC6D   8   8   REP #$21
00:DC6F  16   8   TDC
00:DC70  16   8   ADC #$0040        ; Increment by $40.
00:DC73  16   8   CMP #$1518        ; Stop before $1518.
00:DC76  16   8   BCC $00:DC5E      ; Install the next slot.
00:DC78  16   8   SEP #$30
00:DC7A   8   8   RTS
```

### 00:DCA9

Resolve a hostile ID through the program-bank table.

```asm
; Source    M   X   Instruction       Interpretation
00:DCA9   8   8   REP #$20
00:DCAB  16   8   LDA $05
00:DCAD  16   8   STA $22           ; Save the old integer X.
00:DCAF  16   8   LDA $08
00:DCB1  16   8   STA $24           ; Save the old integer Y.
00:DCB3  16   8   SEP #$20
00:DCB5   8   8   LDA #$80
00:DCB7   8   8   TRB $0E           ; Reset the visibility bit.
00:DCB9   8   8   LDA $0A           ; Read the shot ID.
00:DCBB   8   8   ASL A             ; Double it for two-byte entries.
00:DCBC   8   8   TAX
00:DCBD   8   8   JMP ($F8D8,X)     ; ID $30 indexes $F8D8 plus $60.
```

### 00:FA29

Enter Hotareeca projectile $30.

```asm
; Source    M   X   Instruction       Interpretation
00:FA29   8   8   JSL $3DFCEA       ; Call the shot lifecycle in bank $3D.
00:FA2D   8   8   RTS               ; Return to the hostile loop.
```

### 3D:FCEA

Select one of six shot routines.

```asm
; Source    M   X   Instruction       Interpretation
3D:FCEA   8   8   LDX $01           ; Load the even routine offset.
3D:FCEC   8   8   JMP ($FCEF,X)     ; Index the program-bank words at $FCEF.
```

### 3D:FCFB

Process the alternate timed state.

```asm
; Source    M   X   Instruction       Interpretation
3D:FCFB   8   8   LDA $33
3D:FCFD   8   8   BMI $3D:FD03      ; Negative +$33 enters the shared service.
3D:FCFF   8   8   DEC $30
3D:FD01   8   8   BNE $3D:FD11      ; Nonzero timer resumes through the jump at $FD11.
3D:FD03   8   8   JML $02DB3F       ; Transfer to the shared status handler.
```

### 3D:FD07

Return to active shot processing.

```asm
; Source    M   X   Instruction       Interpretation
3D:FD07   8   8   LDA #$02
3D:FD09   8   8   STA $01           ; Restore routine two.
3D:FD0B   8   8   BRA $3D:FD11      ; Continue through $FD11.
```

### 3D:FD0D

Forward status offset ten.

```asm
; Source    M   X   Instruction       Interpretation
3D:FD0D   8   8   JML $02DDF6       ; Tail-call the common status routine.
```

### 3D:FD11

Enter the active variant dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
3D:FD11   8   8   JMP $FDB7         ; Resume the selected projectile variant.
```

### 3D:FD14

Register this shot on its own initialization pass.

```asm
; Source    M   X   Instruction       Interpretation
3D:FD14   8   8   LDA $7FCD90       ; Read the shared count after allocation, not during the parent's attempt.
3D:FD18   8   8   INC A
3D:FD19   8   8   STA $7FCD90       ; Store the incremented count.
3D:FD1D   8   8   LDX $0B           ; The copied offset is already twice the parent variant.
3D:FD1F   8   8   JMP ($FD22,X)     ; Zero selects ballistic and two guided.
```

### 3D:FD26

Initialize ballistic motion and resolve overlapping word stores.

```asm
; Source    M   X   Instruction       Interpretation
3D:FD26   8   8   REP #$20          ; Widen A before the integer origin adjustment.
3D:FD28  16   8   LDA $08
3D:FD2A  16   8   CLC
3D:FD2B  16   8   ADC #$FFC8
3D:FD2E  16   8   STA $08           ; Move the shot 56 pixels above the integer owner origin.
3D:FD30  16   8   LDA #$F391
3D:FD33  16   8   STA $20           ; Install box offset $F391.
3D:FD35  16   8   LDA #$0200
3D:FD38  16   8   STA $1C           ; Set upward velocity to 512 subpixels.
3D:FD3A  16   8   STZ $1A
3D:FD3C  16   8   SEP #$20          ; Narrow A for the acceleration bytes.
3D:FD3E   8   8   LDA #$40
3D:FD40   8   8   STA $1E           ; Use a $40 vertical decrement.
3D:FD42   8   8   STZ $1F           ; Clear horizontal acceleration.
3D:FD44   8   8   LDA $37
3D:FD46   8   8   ASL A             ; Double the copied shot ordinal.
3D:FD47   8   8   TAX
3D:FD48   8   8   REP #$20          ; Widen A again. It remains sixteen bits through the final jump.
3D:FD4A  16   8   LDA $F3B7,X       ; Load one of six signed launch velocities.
3D:FD4D  16   8   STA $1A           ; Store horizontal velocity.
3D:FD4F  16   8   LDA #$0002
3D:FD52  16   8   STA $01           ; Set routine two and clear substep zero with one word.
3D:FD54  16   8   LDA #$0002
3D:FD57  16   8   STA $28           ; Write $0002 across +$28 and +$29. The low byte is provisional.
3D:FD59  16   8   STZ $30           ; Clear +$30 and +$31.
3D:FD5B  16   8   LDA #$0001
3D:FD5E  16   8   STA $2F           ; Store $0001 at +$2F, also clearing +$30.
3D:FD60  16   8   LDA #$0003
3D:FD63  16   8   STA $26           ; Write $0003 to +$26 and +$27, temporarily zeroing HP.
3D:FD65  16   8   LDA #$0002
3D:FD68  16   8   STA $27           ; The final $0002 word at +$27 leaves HP two and overwrites receiver +$28 with zero.
3D:FD6A  16   8   LDA #$000D
3D:FD6D  16   8   JML $04B967       ; Select script $0D. No SEP or receiver rewrite intervenes.
```

### 3D:FD71

Initialize guided motion with byte-sized combat fields.

```asm
; Source    M   X   Instruction       Interpretation
3D:FD71   8   8   LDA #$00
3D:FD73   8   8   STA $3A           ; Start heading zero.
3D:FD75   8   8   ASL A
3D:FD76   8   8   ASL A
3D:FD77   8   8   TAX               ; X is four times zero.
3D:FD78   8   8   REP #$20
3D:FD7A  16   8   LDA $08
3D:FD7C  16   8   CLC
3D:FD7D  16   8   ADC #$FFC8
3D:FD80  16   8   STA $08           ; Apply the same minus 56 Y displacement.
3D:FD82  16   8   LDA $E18E,X
3D:FD85  16   8   STA $1A           ; Heading zero supplies initial horizontal speed zero.
3D:FD87  16   8   LDA $E190,X
3D:FD8A  16   8   STA $1C           ; The second word is upward speed $0200.
3D:FD8C  16   8   LDA #$F391
3D:FD8F  16   8   STA $20           ; Use the same shot box.
3D:FD91  16   8   SEP #$20          ; Narrow A before all timer and combat stores.
3D:FD93   8   8   LDA #$3C
3D:FD95   8   8   STA $39           ; Set steering time to sixty.
3D:FD97   8   8   LDA #$02
3D:FD99   8   8   STA $3D           ; Start the turn divider at two.
3D:FD9B   8   8   LDA #$02
3D:FD9D   8   8   STA $01           ; Set routine two with a byte store.
3D:FD9F   8   8   LDA #$02
3D:FDA1   8   8   STA $28           ; Set receiver two.
3D:FDA3   8   8   STZ $30           ; Clear the inhibitor.
3D:FDA5   8   8   LDA #$01
3D:FDA7   8   8   STA $2F           ; Set +$2F to one.
3D:FDA9   8   8   LDA #$02
3D:FDAB   8   8   STA $26           ; Set contact damage two.
3D:FDAD   8   8   LDA #$01
3D:FDAF   8   8   STA $27           ; Write HP one as a byte, preserving receiver two.
3D:FDB1   8   8   LDA #$0B
3D:FDB3   8   8   JML $04B967       ; Select script $0B.
```

### 3D:FDB7

Dispatch the active projectile variant.

```asm
; Source    M   X   Instruction       Interpretation
3D:FDB7   8   8   LDX $0B           ; Use the same variant offset as initialization.
3D:FDB9   8   8   JMP ($FDBC,X)     ; Select one of two bank-$3D words.
```

### 3D:FDC0

Test the shared defeat signal before ballistic movement.

```asm
; Source    M   X   Instruction       Interpretation
3D:FDC0   8   8   LDA $1F54
3D:FDC3   8   8   CMP #$04
3D:FDC5   8   8   BNE $3D:FDD0      ; Only room state four enters impact here.
3D:FDC7   8   8   JSL $04D6E0       ; Run the impact service.
3D:FDCB   8   8   LDA #$04
3D:FDCD   8   8   STA $01           ; Schedule release on a later pass.
3D:FDCF   8   8   RTL               ; Return without testing more contacts.
```

### 3D:FDD0

Retire a ballistic miss silently or handle its first accepted collision.

```asm
; Source    M   X   Instruction       Interpretation
3D:FDD0   8   8   JSL $02D6F8       ; Accelerate and move before braking.
3D:FDD4   8   8   JSR $FEF8         ; Apply the terminal-velocity test.
3D:FDD7   8   8   JSL $04C0F7       ; Resolve terrain.
3D:FDDB   8   8   LDA $2B
3D:FDDD   8   8   BNE $3D:FDC7      ; Nonzero terrain bits run the impact service.
3D:FDDF   8   8   JSL $02D636       ; Submit only after motion and terrain checks.
3D:FDE3   8   8   LDA $0E
3D:FDE5   8   8   BEQ $3D:FDCB      ; Zero visibility branches past the impact call and only schedules release.
3D:FDE7   8   8   JSL $04CB74       ; Test the first eligible weapon.
3D:FDEB   8   8   BMI $3D:FDC7      ; A lethal response preempts player contact.
3D:FDED   8   8   JSL $04CB31       ; Check the player or mount.
3D:FDF1   8   8   BNE $3D:FDC7      ; Nonzero also enters impact.
3D:FDF3   8   8   JML $04B94A       ; Otherwise advance the script.
```

### 3D:FDF7

Test the same global death signal for guided shots.

```asm
; Source    M   X   Instruction       Interpretation
3D:FDF7   8   8   LDA $1F54
3D:FDFA   8   8   CMP #$04
3D:FDFC   8   8   BNE $3D:FE07      ; A room state other than four permits movement.
3D:FDFE   8   8   JSL $04D6E0       ; Run the shared impact service.
3D:FE02   8   8   LDA #$04
3D:FE04   8   8   STA $01           ; Set routine four before returning.
3D:FE06   8   8   RTL
```

### 3D:FE07

Continue through submission after a guided motion subroutine returns.

```asm
; Source    M   X   Instruction       Interpretation
3D:FE07   8   8   LDX $02           ; Read the guided substep.
3D:FE09   8   8   JSR ($FE20,X)     ; Call steering or committed flight.
3D:FE0C   8   8   JSL $02D636       ; Submit after either subroutine, including the terrain-impact return. There is no visibility branch here.
3D:FE10   8   8   JSL $04CB74       ; Test weapons.
3D:FE14   8   8   BMI $3D:FDFE      ; Negative response triggers impact.
3D:FE16   8   8   JSL $04CB31       ; Check player contact.
3D:FE1A   8   8   BNE $3D:FDFE      ; Nonzero triggers impact.
3D:FE1C   8   8   JML $04B94A       ; Advance the script on the remaining path.
```

### 3D:FE24

Move before decrementing the signed steering timer.

```asm
; Source    M   X   Instruction       Interpretation
3D:FE24   8   8   SEP #$20
3D:FE26   8   8   JSL $02D78E       ; Use the stored velocity.
3D:FE2A   8   8   DEC $39           ; Decrement before testing the sign.
3D:FE2C   8   8   BPL $3D:FE33      ; Nonnegative values still allow steering.
3D:FE2E   8   8   LDA #$02
3D:FE30   8   8   STA $02           ; A negative result selects committed flight for the next call.
3D:FE32   8   8   RTS
```

### 3D:FE33

Reconsider aim every second steering call.

```asm
; Source    M   X   Instruction       Interpretation
3D:FE33   8   8   DEC $3D
3D:FE35   8   8   BNE $3D:FE5E      ; Nonzero divider skips the adjustment.
3D:FE37   8   8   LDA #$02
3D:FE39   8   8   STA $3D           ; Reload two.
3D:FE3B   8   8   JSL $04D308       ; Obtain a heading toward the player.
3D:FE3F   8   8   CMP $3A
3D:FE41   8   8   BNE $3D:FE4A      ; Unequal headings take one steering step.
3D:FE43   8   8   JSR $FE86         ; Exact alignment doubles the speed immediately after this movement.
3D:FE46   8   8   STZ $39           ; Clear the timer so the next decrement selects committed flight.
3D:FE48   8   8   BRA $3D:FE5B      ; Join the orientation update.
```

### 3D:FE4A

Update the heading and select the new orientation.

```asm
; Source    M   X   Instruction       Interpretation
3D:FE4A   8   8   STA $0000         ; Save desired heading.
3D:FE4D   8   8   LDA $3A
3D:FE4F   8   8   STA $0002         ; Save the previous heading separately.
3D:FE52   8   8   JSL $02E11F       ; Call the shared turn helper.
3D:FE56   8   8   STA $3A           ; Store its result.
3D:FE58   8   8   JSR $FE9C         ; Restore normal-scale components.
3D:FE5B   8   8   JSR $FEB8         ; Refresh facing and script after either steering result.
3D:FE5E   8   8   RTS
```

### 3D:FE5F

Resolve terrain during committed flight.

```asm
; Source    M   X   Instruction       Interpretation
3D:FE5F   8   8   SEP #$20
3D:FE61   8   8   JSR $FE86         ; Load doubled speed before moving.
3D:FE64   8   8   JSL $02D78E       ; Apply velocity.
3D:FE68   8   8   JSL $04C0F7       ; Test terrain after motion.
3D:FE6C   8   8   LDA $2B
3D:FE6E   8   8   BEQ $3D:FE78      ; No terrain flag returns directly.
3D:FE70   8   8   JSL $04D6E0       ; A collision triggers impact.
3D:FE74   8   8   LDA #$04
3D:FE76   8   8   STA $01           ; Set routine four.
3D:FE78   8   8   RTS               ; RTS returns to $3D:FE0C even on impact.
```

### 3D:FE79

Decrement the room count on the cleanup pass.

```asm
; Source    M   X   Instruction       Interpretation
3D:FE79   8   8   LDA $7FCD90       ; Read the shared count.
3D:FE7D   8   8   DEC A
3D:FE7E   8   8   STA $7FCD90       ; Store count minus one with no zero guard.
3D:FE82   8   8   JML $02D933       ; Remove the hostile record.
```

### 3D:FE86

Set double velocity from heading.

```asm
; Source    M   X   Instruction       Interpretation
3D:FE86   8   8   SEP #$20
3D:FE88   8   8   JSR $FEB0         ; Scale the heading into the component table.
3D:FE8B   8   8   REP #$20
3D:FE8D  16   8   LDA $E18E,X
3D:FE90  16   8   ASL A             ; Double the first signed word.
3D:FE91  16   8   STA $1A           ; Store X speed.
3D:FE93  16   8   LDA $E190,X
3D:FE96  16   8   ASL A             ; Double the second signed word.
3D:FE97  16   8   STA $1C           ; Store upward speed.
3D:FE99  16   8   SEP #$20
3D:FE9B   8   8   RTS
```

### 3D:FE9C

Set normal velocity from heading.

```asm
; Source    M   X   Instruction       Interpretation
3D:FE9C   8   8   SEP #$20
3D:FE9E   8   8   JSR $FEB0         ; Resolve the same four-byte row.
3D:FEA1   8   8   REP #$20
3D:FEA3  16   8   LDA $E18E,X
3D:FEA6  16   8   STA $1A           ; Store X without shifting.
3D:FEA8  16   8   LDA $E190,X
3D:FEAB  16   8   STA $1C           ; Store upward speed without shifting.
3D:FEAD  16   8   SEP #$20
3D:FEAF   8   8   RTS
```

### 3D:FEB0

Convert a heading to a byte offset.

```asm
; Source    M   X   Instruction       Interpretation
3D:FEB0   8   8   SEP #$20
3D:FEB2   8   8   LDA $3A           ; Read the current heading.
3D:FEB4   8   8   ASL A             ; Two shifts give a four-byte stride.
3D:FEB5   8   8   ASL A
3D:FEB6   8   8   TAX               ; Transfer the low byte to X. No bounds check occurs here.
3D:FEB7   8   8   RTS
```

### 3D:FEB8

Apply orientation for the current heading pair.

```asm
; Source    M   X   Instruction       Interpretation
3D:FEB8   8   8   SEP #$20
3D:FEBA   8   8   LDA #$40
3D:FEBC   8   8   TRB $11           ; Clear horizontal flip.
3D:FEBE   8   8   LDA #$80
3D:FEC0   8   8   TRB $11           ; Clear vertical flip.
3D:FEC2   8   8   LDA $3A
3D:FEC4   8   8   AND #$FE          ; Discard the least significant heading bit.
3D:FEC6   8   8   BEQ $3D:FEE8      ; Heading pair zero keeps both flags clear.
3D:FEC8   8   8   CMP #$17
3D:FECA   8   8   BPL $3D:FEE8      ; Even headings from $18 through $1E also skip both flips.
3D:FECC   8   8   CMP #$10
3D:FECE   8   8   BMI $3D:FED6      ; Values below $10 use the other orientation checks.
3D:FED0   8   8   LDA #$80
3D:FED2   8   8   TSB $11           ; Set vertical flip alone.
3D:FED4   8   8   BRA $3D:FEE8      ; Join the selector lookup.
```

### 3D:FED6

Choose both flips for the intermediate heading pairs.

```asm
; Source    M   X   Instruction       Interpretation
3D:FED6   8   8   CMP #$0A
3D:FED8   8   8   BMI $3D:FEE4      ; Below $0A selects only horizontal flip.
3D:FEDA   8   8   LDA #$40
3D:FEDC   8   8   TSB $11           ; Set bit $40.
3D:FEDE   8   8   LDA #$80
3D:FEE0   8   8   TSB $11           ; Add bit $80.
3D:FEE2   8   8   BRA $3D:FEE8      ; Join selector lookup.
```

### 3D:FEE4

Fold the heading to one of eight selector bytes.

```asm
; Source    M   X   Instruction       Interpretation
3D:FEE4   8   8   LDA #$40
3D:FEE6   8   8   TSB $11           ; Set horizontal flip on the final branch.
3D:FEE8   8   8   LDA $3A           ; Reload the heading on all paths.
3D:FEEA   8   8   AND #$FE
3D:FEEC   8   8   AND #$0F          ; Keep only the low nibble of the even heading.
3D:FEEE   8   8   LSR A             ; Halve to index zero through seven.
3D:FEEF   8   8   TAX
3D:FEF0   8   8   LDA $F3AF,X       ; Read the selector byte.
3D:FEF3   8   8   JSL $04B967       ; Install that selector.
3D:FEF7   8   8   RTS
```

### 3D:FEF8

Test the descending velocity after motion.

```asm
; Source    M   X   Instruction       Interpretation
3D:FEF8   8   8   REP #$20
3D:FEFA  16   8   LDA $1C
3D:FEFC  16   8   CMP #$FEB0        ; Compare the signed velocity word against $FEB0, or minus 336.
3D:FEFF  16   8   SEP #$20
3D:FF01   8   8   BPL $3D:FF1A      ; The ordinary range at or above the threshold returns without changing acceleration.
3D:FF03   8   8   STZ $1E           ; Below threshold clear vertical acceleration.
3D:FF05   8   8   REP #$20
3D:FF07  16   8   LDA $1A
3D:FF09  16   8   BEQ $3D:FF1A      ; A zero horizontal component needs no adjustment.
3D:FF0B  16   8   BMI $3D:FF12      ; Negative speed needs a positive increment.
3D:FF0D  16   8   LDA #$FFF0        ; Positive speed takes minus sixteen.
3D:FF10  16   8   BRA $3D:FF15      ; Join the addition.
```

### 3D:FF12

Apply horizontal braking.

```asm
; Source    M   X   Instruction       Interpretation
3D:FF12  16   8   LDA #$0010        ; Negative speed takes plus sixteen.
3D:FF15  16   8   CLC
3D:FF16  16   8   ADC $1A           ; Add to the existing speed without a saturation step.
3D:FF18  16   8   STA $1A           ; Store the result for the next update.
3D:FF1A  16   8   SEP #$20          ; Normalize A on the early and ordinary paths.
3D:FF1C   8   8   RTS
```

### 04:CEDC

Identify the receiver used after an accepted weapon overlap.

```asm
; Source    M   X   Instruction       Interpretation
04:CEDC   8  16   STZ $33           ; Clear receiver scratch.
04:CEDE   8  16   REP #$20          ; Switch to word arithmetic.
04:CEE0  16  16   STX $1F30         ; Remember the weapon base.
04:CEE3  16  16   LDA $000A,X
04:CEE6  16  16   AND #$00FF        ; Use the low byte of weapon ID as the column.
04:CEE9  16  16   STA $0000         ; Save the zero-extended column.
04:CEEC  16  16   LDA $28           ; Read the receiver word.
04:CEEE  16  16   AND #$00FF        ; Keep exactly +$28, including the high byte overwritten by ballistic HP initialization.
04:CEF1  16  16   ASL A             ; Double the receiver for the relative word directory.
04:CEF2  16  16   TAY
04:CEF3  16  16   LDA $E4A5,Y       ; Data bank $06 supplies offsets $0092 and $00B8 for rows zero and two.
04:CEF6  16  16   CLC
04:CEF7  16  16   ADC $0000         ; Add the weapon column to the relative offset.
04:CEFA  16  16   TAY
04:CEFB  16  16   SEP #$20          ; Narrow A to fetch a response byte.
04:CEFD   8  16   STZ $0005
04:CF00   8  16   LDA $0000
04:CF03   8  16   STA $1F2F         ; Publish the selected column.
04:CF06   8  16   LDA #$01
04:CF08   8  16   STA $0004         ; Seed the main result.
04:CF0B   8  16   LDA #$00
04:CF0D   8  16   XBA
04:CF0E   8  16   LDA $E4A5,Y       ; Read the selected response from the same table base.
```

## Sources

- `docs/enemies/native/review/X3-Hotareeca.md`
- `docs/enemies/native/projectile-source.json`
- `XSharp.Enemies.X3/Enemies/Functional/Hotareeca.cs`
- `XSharp.Enemies.X3/Enemies/Functional/HotareecaProjectile.cs`
- `XSharp.Enemies.X3/X3EnemyDamage.cs`
- `XSharp.Enemies.X3/X3EnemyDamageData.g.cs`
- `XSharp.Tests/X3HotareecaReviewTests.cs`
- `docs/parity/native-code/x3/x3-boss-door.md`
- `docs/parity/native-code/x3/x3-buster-hit.md`
- `docs/parity/native-code/x3/x3-ride-dock.md`

## Open questions

- The placement and table entries establish availability. Static decoding cannot establish exact room scheduling, contention, door playback or frame parity. No build or emulator ran.
- EnterRoom in Hotareeca.cs gates only the packaged stage on ObjectTile eight. It uses a translated anchor with a crossing check. The native rise compares integer Y to $0570 for exact equality. The native load gate, wait requests and linked effect require host-level comparison.
- The body saves $1F18 in $7F:CD91 before changing it. The reviewed cleanup contains no direct restore from that byte. External loading tasks and eventual room-state restoration remain unresolved.
- The prior review says both shots retain receiver two. At the native selector handoff, ballistic +$28 is zero because the final HP store is a word. Guided +$28 is two. X3EnemyDamage.TryReceiver02 returns the row-two value for eligible managed attacks. The 38-column rows differ at 29 positions. Verify receiver state again at the actual hit and test special responses before changing gameplay.
- After a guided terrain hit the native motion subroutine schedules retirement and returns to submission and contact checks. The managed terrain branch calls Impact without Submit. Later suppression by shared services or overlapping contact needs a live comparison.
