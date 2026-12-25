# X3 — Snow Rider terrain probes and pilot handoff

X3 USA, SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. The 15 type 3 event streams contain seven ID $23 placements, all in Blizzard Buffalo. Package rows 84 and 91 are mounted, while rows 81, 82, 83, 85 and 88 use parameter two for direct pilots. The mounted terrain test differs from both the old review and SnowRider.UpdateController. After moving, a nonzero collision mask at Y+10 immediately stops the rider. Only a clear upper sample reaches Y+18, where a nonzero mask allows travel. XSharp continues if either probe is nonzero. X3SnowRiderChecksBothForwardCellsAfterMoving expects travel even for upper-only support. The native branch is observable in static collision data from both foreground rows 2 and 14. For marker 91 at (5168,910), assume a leftward start, zero starting fraction, unchanged terrain and uninterrupted riding. After 44 moves the probe column is X=5026 with upper and lower bytes $00 and $BB. After 45 moves X is 5055.5 and the upper probe at (5023,920) resolves through scene 29, block 684 and map 174 to $14:D8AE = $3B. The native stop branch skips the lower probe. The resulting position and branch are a conditional calculation, without evidence of live admission or uninterrupted motion.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Enemy slot at D | +$00 | 1 | Occupancy byte in a 64-byte enemy record. The ordinary pass visits $0D18 through $1098. | `00:DCC8`, `02:D92A` |
| Enemy slot at D | +$01 | 1 | Even main-state byte offset. Destruction sets four and a mounted ejection resets it to zero without deallocation. | `07:DE81`, `07:DF7E`, `07:DFCC` |
| Enemy slot at D | +$02 | 1 | Active state offset zero to fourteen in steps of two. Exit code zero means break and two means retirement. | `07:DF54`, `07:DF74`, `07:DF7A`, `07:DF91` |
| Enemy slot at D | +$04 | 3 | Fraction then integer X. Only the integer word passes to a shot. | `00:DD12`, `07:E157` |
| Enemy slot at D | +$07 | 3 | Fraction then integer Y with positive screen direction downward. | `00:DD16`, `07:E15C` |
| Enemy slot at D | +$0A | 1 | Event $23 indexes the dispatch table and the five-byte properties record by different formulas. | `00:DD20`, `02:E160` |
| Enemy slot at D | +$0B | 1 | Form zero is mounted, two is on foot and synthetic $80 requests ejection on the next initialization. | `07:DEAF`, `07:DEB9`, `07:DF4B`, `07:DFCA` |
| Enemy slot at D | +$0C | 2 | Optional rearm offset in bank $7E. Ejection retains the marker until the pilot or an ordinary camera exit releases it. | `02:D91B`, `02:D924` |
| Enemy slot at D | +$0F | 1 | Animation flags. Bit seven signals completion. Exactly one triggers a shot while aiming is locked. | `07:E071`, `07:E09B`, `07:E0AE` |
| Enemy slot at D | +$10 | 2 | Saved and current flags. Bit six marks the rightward direction. | `07:DEAB`, `07:DF3F`, `07:E010`, `07:E012` |
| Enemy slot at D | +$1A | 2 | Signed X velocity in 1/256 pixels per update. $FD80 and $0280 give minus and plus 640. | `07:DEE9`, `07:E008`, `07:E03E` |
| Enemy slot at D | +$1C | 2 | Upward-positive signed vertical velocity. The first integrated negative result selects descent. | `07:DF04`, `07:E049`, `02:D7D9` |
| Enemy slot at D | +$1E | 2 | Vertical and horizontal signed acceleration bytes subtracted before motion on the pilot path. | `07:DEFB`, `07:DEFD`, `02:D7C6`, `02:D7DC` |
| Enemy slot at D | +$20 | 2 | Address in bank $06. Mounted $C1A0 and pilot $C1AA are ten bytes apart, with two five-byte boxes each. | `07:DEF0`, `07:DF0B` |
| Enemy slot at D | +$26 | 3 | Contact damage, HP and receiver are restored to 3, 9 and 2 on both initializations. | `02:E182`, `02:E187`, `02:E18C` |
| Enemy slot at D | +$29 | 2 | Signed probe offsets in pixels. X is plus sixteen or minus thirty-two. Y is ten then conditionally eighteen. | `07:E192`, `07:E196`, `07:E1A0`, `04:BE6B`, `04:BE7E` |
| Enemy slot at D | +$2F | 1 | Set only on launch and cleared at landing. Persists into descent despite normal weapon processing resuming. | `07:DE9F`, `07:DF19`, `07:E064` |
| Enemy slot at D | +$35 | 1 | Stop timer or tracking timer, reused as a fragment selector on break. | `07:DFF2`, `07:DFFA`, `07:E08C`, `07:E0BC` |
| Enemy slot at D | +$36 | 1 | Sixteen-movement trail counter frozen during the stop. | `07:DECD`, `07:E168`, `07:E171` |
| Enemy slot at D | +$38 | 2 | Signed horizontal acceleration in subpixels per update squared. Reversed before accelerating from rest. | `07:DEDA`, `07:DEE4`, `07:E006`, `07:E03C` |
| Enemy slot at D | +$3A | 1 | Distinguishes ejection from direct foot initialization after normalizing the form. | `07:DEAD`, `07:DEB5`, `07:DF0F` |
| Enemy slot at D | +$3B | 1 | Rear capture latch sampled and toggled through a projectile address. Only mounted setup explicitly zeros it. | `07:DEC9`, `08:BD3E`, `08:BE0D` |
| Enemy slot at D | +$3E | 1 | Mounted firing timer reset even after allocation failure. Reused for debris on break. | `07:DEA3`, `07:E10A`, `07:E120`, `07:E0C8` |
| Projectile slot | +$0B | 1 | Zero selects rear ice. Two selects the pilot bullet. The profile addresses are eight bytes apart. | `07:E116`, `07:E12D`, `08:BC7C`, `08:BD03` |
| Projectile slot | +$39 | 1 | Pilot lifetime initialized to 66, allowing 65 moves before a terminal pass and later slot release. | `08:BCE2`, `08:BDDF`, `08:BDE5` |
| Projectile slot | +$3A | 1 | Capture window of 30 updates. The final input is counted before testing for eight presses. | `08:BD64`, `08:BE61`, `08:BE6D` |
| Projectile slot | +$3C | 2 | Enemy slot base copied from D. The native latch path has no owner-generation test. | `07:E162`, `08:BD3C`, `08:BE06` |
| Low WRAM | $09C2 | 3 | Foreground collision directory pointer used after resolving a live map ID. | `04:BEAD`, `04:BEB0`, `04:BEB5`, `04:BEB7` |
| ROM bank $06 | $D113 | 16 | Two eight-byte muzzle records. Signed X for left, Y, X for right. Rear offsets are +32,-8,-32 and pilot offsets are -22,-4,+22. | `08:BE15`, `08:BE1D`, `08:BE2F` |
| ROM bank $06 | $D123 | 16 | Signed velocity words at offsets zero and two for each eight-byte record. Rear speed opposes facing by two pixels and pilot speed follows facing by three. | `08:BE25`, `08:BE3F` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:DCCD` | `10 DD` | `00` | `00:DD10` | `00:DCCC` | Run the enemy dispatcher. |
| `00:FA75` | `B6 FB` | `00` | `00:FBB6` | `00:DD24` | Enemy ID $23 selects the shared rider and pilot veneer. |
| `00:FBB7` | `81 DE 07` | encoded | `07:DE81` | `00:FBB6` | Long call shared by all forms. |
| `07:DE87` | `93 DE` | `07` | `07:DE93` | `07:DE83` | Initialize either form. |
| `07:DE89` | `3D DF` | `07` | `07:DF3D` | `07:DE83` | Active controller. |
| `07:DE8B` | `91 DF` | `07` | `07:DF91` | `07:DE83` | Break or retire. |
| `07:DE8D` | `25 DF` | `07` | `07:DF25` | `07:DE83` | Check a secondary timer. |
| `07:DE8F` | `32 DF` | `07` | `07:DF32` | `07:DE83` | Resume the active path. |
| `07:DE91` | `38 DF` | `07` | `07:DF38` | `07:DE83` | Invoke the shared status handler. |
| `07:DE94` | `5C E1 02` | encoded | `02:E15C` | `07:DE93` | Read event properties and clear movement words. |
| `07:DEA6` | `3F E1 02` | encoded | `02:E13F` | `07:DEA5` | Face the player, including right on an X tie. |
| `07:DEC1` | `67 B9 04` | encoded | `04:B967` | `07:DEC0` | Start the script returned in A. |
| `07:DEC5` | `C9 DE` | `07` | `07:DEC9` | `07:DEBD` | Mounted setup for parameter zero. |
| `07:DEC7` | `F9 DE` | `07` | `07:DEF9` | `07:DEBD` | Direct and ejected pilots both use offset two. |
| `07:DF2E` | `3F DB 02` | encoded | `02:DB3F` | `07:DF2D` | Invoke the common status service. |
| `07:DF39` | `F6 DD 02` | encoded | `02:DDF6` | `07:DF38` | Invoke the separate shared status service. |
| `07:DF42` | `36 D6 02` | encoded | `02:D636` | `07:DF41` | Refresh the inner camera indication. |
| `07:DF46` | `8A D5 02` | encoded | `02:D58A` | `07:DF45` | Test the wider camera rectangle. |
| `07:DF50` | `DC E0` | `07` | `07:E0DC` | `07:DF4F` | A mounted rider receives a second player-distance test. |
| `07:DF60` | `74 CB 04` | encoded | `04:CB74` | `07:DF5F` | Process weapon interaction even on the first transition to descent. |
| `07:DF6C` | `4A B9 04` | encoded | `04:B94A` | `07:DF6B` | Advance animation after the state handler. |
| `07:DF70` | `31 CB 04` | encoded | `04:CB31` | `07:DF6F` | Then test player contact. |
| `07:DF81` | `D4 DF` | `07` | `07:DFD4` | `07:DF56` | Cruise with terrain checks. |
| `07:DF83` | `F5 DF` | `07` | `07:DFF5` | `07:DF56` | Stop and reverse. |
| `07:DF85` | `19 E0` | `07` | `07:E019` | `07:DF56` | Accelerate. |
| `07:DF87` | `43 E0` | `07` | `07:E043` | `07:DF56` | Rise after ejection. |
| `07:DF89` | `54 E0` | `07` | `07:E054` | `07:DF56` | Fall and sweep. |
| `07:DF8B` | `71 E0` | `07` | `07:E071` | `07:DF56` | Wait for animation end. |
| `07:DF8D` | `84 E0` | `07` | `07:E084` | `07:DF56` | Track the player. |
| `07:DF8F` | `9B E0` | `07` | `07:E09B` | `07:DF56` | Fire on the selected flag. |
| `07:DF96` | `B6 E0` | `07` | `07:E0B6` | `07:DF95` | Select four fragment IDs by current form. |
| `07:DFA5` | `C0 D9 02` | encoded | `02:D9C0` | `07:DFA4` | Submit the first fragment. |
| `07:DFAB` | `C0 D9 02` | encoded | `02:D9C0` | `07:DFAA` | Submit the second independently. |
| `07:DFB1` | `C0 D9 02` | encoded | `02:D9C0` | `07:DFB0` | Submit the third independently. |
| `07:DFB7` | `C0 D9 02` | encoded | `02:D9C0` | `07:DFB6` | Submit the fourth independently. |
| `07:DFBB` | `E0 D6 04` | encoded | `04:D6E0` | `07:DFBA` | Invoke the first shared break service. |
| `07:DFC1` | `E5 D5 04` | encoded | `04:D5E5` | `07:DFC0` | Invoke the second shared break service with A zero. |
| `07:DFD0` | `17 D9 02` | encoded | `02:D917` | `07:DFCF` | Rearm the source marker where present and clear the slot. |
| `07:DFD5` | `F3 D7 02` | encoded | `02:D7F3` | `07:DFD4` | Integrate signed X before probing. |
| `07:DFD9` | `0A E1` | `07` | `07:E10A` | `07:DFD8` | Consume the firing timer. |
| `07:DFDC` | `68 E1` | `07` | `07:E168` | `07:DFDB` | Advance the trail clock. |
| `07:DFE1` | `92 E1` | `07` | `07:E192` | `07:DFE0` | Probe Y plus ten. |
| `07:DFE8` | `92 E1` | `07` | `07:E192` | `07:DFE7` | Only a clear upper sample reaches Y plus eighteen. |
| `07:DFF8` | `0A E1` | `07` | `07:E10A` | `07:DFF7` | Attempt timed fire without moving or advancing the trail clock. |
| `07:E01C` | `F3 D7 02` | encoded | `02:D7F3` | `07:E01B` | Integrate even the first zero-speed step. |
| `07:E020` | `0A E1` | `07` | `07:E10A` | `07:E01F` | Run the shot clock. |
| `07:E023` | `68 E1` | `07` | `07:E168` | `07:E022` | Run the trail clock. |
| `07:E044` | `C2 D7 02` | encoded | `02:D7C2` | `07:E043` | Subtract acceleration and then integrate the updated velocity. |
| `07:E057` | `C2 D7 02` | encoded | `02:D7C2` | `07:E056` | Integrate acceleration first. |
| `07:E05B` | `F7 C0 04` | encoded | `04:C0F7` | `07:E05A` | Sweep the pilot collision box. |
| `07:E069` | `67 B9 04` | encoded | `04:B967` | `07:E068` | Select landing script nine. |
| `07:E078` | `67 B9 04` | encoded | `04:B967` | `07:E077` | Select standing script ten. |
| `07:E085` | `3F E1 02` | encoded | `02:E13F` | `07:E084` | Recompute facing before the timer. |
| `07:E093` | `67 B9 04` | encoded | `04:B967` | `07:E092` | Start the shooting script. |
| `07:E0A6` | `67 B9 04` | encoded | `04:B967` | `07:E0A5` | Restore the standing script. |
| `07:E0B3` | `23 E1` | `07` | `07:E123` | `07:E0B2` | Attempt one pilot bullet before animation advances. |
| `07:E16D` | `74 E1` | `07` | `07:E174` | `07:E16C` | Submit the trail request. |
| `07:E18E` | `8A DF 02` | encoded | `02:DF8A` | `07:E18D` | Submit the movement trail effect. |
| `07:E1A3` | `4F BE 04` | encoded | `04:BE4F` | `07:E1A2` | Read the collision byte at the signed offsets. |
| `04:BE50` | `53 BE` | `04` | `04:BE53` | `04:BE4F` | Read the foreground collision property. |
| `04:BEA6` | `2F BF` | `04` | `04:BF2F` | `04:BEA5` | Resolve the map word offset through the scene grid. |
| `07:E111` | `DE D8 02` | encoded | `02:D8DE` | `07:E110` | Request a free projectile slot. |
| `07:E11A` | `36 E1` | `07` | `07:E136` | `07:E119` | Link the rear pellet to the current actor. |
| `07:E126` | `DE D8 02` | encoded | `02:D8DE` | `07:E125` | Request a projectile record. |
| `07:E131` | `36 E1` | `07` | `07:E136` | `07:E130` | Use the same ownership and position copy as the rider. |
| `00:F8DA` | `3E F9` | `00` | `00:F93E` | `00:DCBD` | ID one indexes the second word of $00:F8D8. |
| `00:F93F` | `6B BC 08` | encoded | `08:BC6B` | `00:F93E` | Enter the shared pellet and bullet routine. |
| `08:BC70` | `7C BC` | `08` | `08:BC7C` | `08:BC6D` | Initialize the selected projectile. |
| `08:BC72` | `FD BC` | `08` | `08:BCFD` | `08:BC6D` | Dispatch a flight update. |
| `08:BC74` | `09 BD` | `08` | `08:BD09` | `08:BC6D` | Retire on the dispatch following a terminal update. |
| `08:BC88` | `13 BE` | `08` | `08:BE13` | `08:BC87` | Left-facing muzzle and speed. |
| `08:BC8D` | `2D BE` | `08` | `08:BE2D` | `08:BC8C` | Right-facing muzzle and speed. |
| `08:BCAB` | `67 B9 04` | encoded | `04:B967` | `08:BCAA` | Enter the animation setup as a tail call. |
| `08:BCAE` | `B2 BC` | `08` | `08:BCB2` | `08:BCA7` | Rear pellet. |
| `08:BCB0` | `C9 BC` | `08` | `08:BCC9` | `08:BCA7` | Pilot bullet. |
| `08:BCBC` | `47 BE` | `08` | `08:BE47` | `08:BCBB` | Set the upward launch and acceleration. |
| `08:BD00` | `36 D6 02` | encoded | `02:D636` | `08:BCFF` | Sample camera range before motion. |
| `08:BD0F` | `13 BD` | `08` | `08:BD13` | `08:BD05` | Pellet phase dispatcher. |
| `08:BD11` | `DF BD` | `08` | `08:BDDF` | `08:BD05` | Timed pilot bullet. |
| `08:BD0C` | `33 D9 02` | encoded | `02:D933` | `08:BD0B` | Clear slot words at offsets zero, two, fourteen and $2C via the common release. |
| `08:BD19` | `1F BD` | `08` | `08:BD1F` | `08:BD15` | Flight. |
| `08:BD1B` | `75 BD` | `08` | `08:BD75` | `08:BD15` | Capture. |
| `08:BD1D` | `BC BD` | `08` | `08:BDBC` | `08:BD15` | Shatter. |
| `08:BD24` | `F7 C0 04` | encoded | `04:C0F7` | `08:BD23` | Sweep the preceding displacement. |
| `08:BD33` | `4A B9 04` | encoded | `04:B94A` | `08:BD32` | Advance the free-flight script. |
| `08:BD37` | `F8 D6 02` | encoded | `02:D6F8` | `08:BD36` | Integrate before contact. |
| `08:BD52` | `31 CB 04` | encoded | `04:CB31` | `08:BD51` | Test player contact. |
| `08:BD5C` | `04 BE` | `08` | `08:BE04` | `08:BD5B` | Toggle the owner latch. |
| `08:BD5F` | `CA D1 04` | encoded | `04:D1CA` | `08:BD5E` | Request capture. |
| `08:BD71` | `67 B9 04` | encoded | `04:B967` | `08:BD70` | Start the capture script. |
| `08:BDA9` | `F5 BD` | `08` | `08:BDF5` | `08:BDA8` | Advance capture presentation. |
| `08:BDAC` | `57 BE` | `08` | `08:BE57` | `08:BDAB` | Check the input window. |
| `08:BDB1` | `EF D1 04` | encoded | `04:D1EF` | `08:BDB0` | Request release. |
| `08:BDB5` | `04 BE` | `08` | `08:BE04` | `08:BDB4` | Toggle the same owner byte. |
| `08:BDCB` | `C0 D9 02` | encoded | `02:D9C0` | `08:BDCA` | Submit selector three. |
| `08:BDD1` | `C0 D9 02` | encoded | `02:D9C0` | `08:BDD0` | Submit again. |
| `08:BDD7` | `C0 D9 02` | encoded | `02:D9C0` | `08:BDD6` | Submit a third time. |
| `08:BDE9` | `F3 D7 02` | encoded | `02:D7F3` | `08:BDE8` | Move horizontally. |
| `08:BDED` | `31 CB 04` | encoded | `04:CB31` | `08:BDEC` | Check player contact. |
| `08:BDF1` | `4A B9 04` | encoded | `04:B94A` | `08:BDF0` | Advance animation unconditionally. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:DCC0

Ordinary enemy pass. The first SEP normalizes both widths.

```asm
; Source    M   X   Instruction       Interpretation
00:DCC0   8   8   REP #$20
00:DCC2  16   8   LDA #$0D18        ; First enemy slot.
00:DCC5  16   8   TCD               ; Use each slot as direct page D.
00:DCC6  16   8   SEP #$30          ; Force byte registers.
00:DCC8   8   8   LDA $00
00:DCCA   8   8   BEQ $00:DCCF      ; Skip inactive slots.
00:DCCC   8   8   JSR $DD10         ; Run the enemy dispatcher.
00:DCCF   8   8   LDA $1F27
00:DCD2   8   8   BNE $00:DCFD      ; A nonzero restriction diverts the pass.
00:DCD4   8   8   REP #$21
00:DCD6  16   8   TDC
00:DCD7  16   8   ADC #$0040        ; Advance by 64 bytes.
00:DCDA  16   8   CMP #$10D8        ; Exclusive endpoint after fifteen slots.
00:DCDD  16   8   BCC $00:DCC5      ; Continue within the pool.
00:DCDF  16   8   SEP #$30
00:DCE1   8   8   RTS
```

### 00:DD10

Save integer coordinates then index the two-byte event directory.

```asm
; Source    M   X   Instruction       Interpretation
00:DD10   8   8   REP #$20
00:DD12  16   8   LDA $05
00:DD14  16   8   STA $22           ; Preserve pre-update X.
00:DD16  16   8   LDA $08
00:DD18  16   8   STA $24           ; Preserve pre-update Y.
00:DD1A  16   8   SEP #$20
00:DD1C   8   8   LDA #$80
00:DD1E   8   8   TRB $0E           ; Clear the high range flag.
00:DD20   8   8   LDA $0A           ; Load the event ID.
00:DD22   8   8   ASL A             ; Double ID $23 to byte offset $46.
00:DD23   8   8   TAX
00:DD24   8   8   JMP ($FA2F,X)     ; Jump through bank zero at $FA75 for this ID.
```

### 00:FBB6

Enter bank seven and return through the slot loop.

```asm
; Source    M   X   Instruction       Interpretation
00:FBB6   8   8   JSL $07DE81       ; Long call shared by all forms.
00:FBBA   8   8   RTS               ; RTS is independent of the returned index width.
```

### 07:DE81

Primary offset in slot byte one.

```asm
; Source    M   X   Instruction       Interpretation
07:DE81   8   8   LDX $01           ; Read the primary state.
07:DE83   8   8   JSR ($DE87,X)     ; Index six program-bank words without a bounds check.
07:DE86   8   8   RTL               ; Return to the veneer.
```

### 07:DE93

Initialize the shared record before splitting by form.

```asm
; Source    M   X   Instruction       Interpretation
07:DE93   8   8   JSL $02E15C       ; Read event properties and clear movement words.
07:DE97   8   8   LDA #$06
07:DE99   8   8   STA $12           ; Set slot byte $12.
07:DE9B   8   8   LDA #$02
07:DE9D   8   8   STA $01           ; Select the active primary state.
07:DE9F   8   8   STZ $2F           ; Clear the airborne flag.
07:DEA1   8   8   LDA #$30
07:DEA3   8   8   STA $3E           ; Start the mounted firing clock at 48.
07:DEA5   8   8   JSL $02E13F       ; Face the player, including right on an X tie.
07:DEA9   8   8   LDA $11
07:DEAB   8   8   STA $10           ; Preserve the resulting flags.
07:DEAD   8   8   STZ $3A           ; Clear the ejection marker.
07:DEAF   8   8   LDA $0B
07:DEB1   8   8   CMP #$80
07:DEB3   8   8   BNE $07:DEBB      ; Ordinary parameters zero and two pass through.
07:DEB5   8   8   STA $3A           ; Preserve synthetic parameter $80 as a launch flag.
07:DEB7   8   8   LDA #$02
07:DEB9   8   8   STA $0B           ; Normalize the form to two.
07:DEBB   8   8   LDX $0B
07:DEBD   8   8   JSR ($DEC5,X)     ; Select the form using a byte offset.
07:DEC0   8   8   JSL $04B967       ; Start the script returned in A.
07:DEC4   8   8   RTS
```

### 07:DEC9

Mounted defaults and positive motion.

```asm
; Source    M   X   Instruction       Interpretation
07:DEC9   8   8   STZ $3B           ; Clear the rider latch only in mounted setup.
07:DECB   8   8   LDA #$10
07:DECD   8   8   STA $36           ; Begin the sixteen-move trail interval.
07:DECF   8   8   LDA $10
07:DED1   8   8   BIT #$40          ; Test facing bit 6.
07:DED3   8   8   REP #$20
07:DED5  16   8   BEQ $07:DEE1      ; Clear bit selects negative motion. REP preserves Z.
07:DED7  16   8   LDA #$0010
07:DEDA  16   8   STA $38           ; Save positive acceleration.
07:DEDC  16   8   LDA #$0280
07:DEDF  16   8   BRA $07:DEE9      ; Join with positive speed $0280.
```

### 07:DEE1

Negative motion and shared vehicle setup.

```asm
; Source    M   X   Instruction       Interpretation
07:DEE1  16   8   LDA #$FFF0
07:DEE4  16   8   STA $38           ; Save signed acceleration minus 16.
07:DEE6  16   8   LDA #$FD80
07:DEE9  16   8   STA $1A           ; Store signed speed in 1/256 pixels per update.
07:DEEB  16   8   STZ $1C           ; Clear vertical speed.
07:DEED  16   8   LDA #$C1A0
07:DEF0  16   8   STA $20           ; Select the mounted collision pair at $06:C1A0.
07:DEF2  16   8   SEP #$20
07:DEF4   8   8   STZ $02           ; Enter riding state zero.
07:DEF6   8   8   LDA #$00          ; Return script zero.
07:DEF8   8   8   RTS
```

### 07:DEF9

Both pilot forms receive the same stored launch velocity.

```asm
; Source    M   X   Instruction       Interpretation
07:DEF9   8   8   LDA #$40
07:DEFB   8   8   STA $1E           ; Set vertical acceleration to $40.
07:DEFD   8   8   STZ $1F           ; Clear horizontal acceleration.
07:DEFF   8   8   REP #$20
07:DF01  16   8   LDA #$0560
07:DF04  16   8   STA $1C           ; Store positive-up speed $0560 even for a standing placement.
07:DF06  16   8   STZ $1A           ; Clear horizontal velocity.
07:DF08  16   8   LDA #$C1AA
07:DF0B  16   8   STA $20           ; Select the pilot collision pair at $06:C1AA.
07:DF0D  16   8   SEP #$20
07:DF0F   8   8   LDA $3A
07:DF11   8   8   BEQ $07:DF1E      ; A clear launch flag bypasses aerial motion.
07:DF13   8   8   LDA #$06
07:DF15   8   8   STA $02           ; Choose rising state six.
07:DF17   8   8   LDA #$01
07:DF19   8   8   STA $2F           ; Set the airborne flag until ground contact.
07:DF1B   8   8   LDA #$08          ; Return script eight.
07:DF1D   8   8   RTS
```

### 07:DF1E

Direct foot placement skips integration.

```asm
; Source    M   X   Instruction       Interpretation
07:DF1E   8   8   LDA #$0A
07:DF20   8   8   STA $02           ; Enter state $0A despite the latent velocity word.
07:DF22   8   8   LDA #$0A          ; Return the standing script.
07:DF24   8   8   RTS
```

### 07:DF25

Primary offset six tests a status byte and timer.

```asm
; Source    M   X   Instruction       Interpretation
07:DF25   8   8   LDA $33
07:DF27   8   8   BMI $07:DF2D      ; A set sign bypasses the decrement.
07:DF29   8   8   DEC $30           ; Decrement the byte clock.
07:DF2B   8   8   BNE $07:DF3D      ; A nonzero timer joins active processing.
07:DF2D   8   8   JSL $02DB3F       ; Invoke the common status service.
07:DF31   8   8   RTS
```

### 07:DF32

Primary offset eight resumes ordinary processing.

```asm
; Source    M   X   Instruction       Interpretation
07:DF32   8   8   LDA #$02
07:DF34   8   8   STA $01           ; Restore active state two.
07:DF36   8   8   BRA $07:DF3D      ; Run the active path immediately.
```

### 07:DF38

Primary offset ten.

```asm
; Source    M   X   Instruction       Interpretation
07:DF38   8   8   JSL $02DDF6       ; Invoke the separate shared status service.
07:DF3C   8   8   RTS
```

### 07:DF3D

Visibility, retirement and post-update damage order.

```asm
; Source    M   X   Instruction       Interpretation
07:DF3D   8   8   LDA $10
07:DF3F   8   8   TSB $11           ; OR saved flags into the current flags.
07:DF41   8   8   JSL $02D636       ; Refresh the inner camera indication.
07:DF45   8   8   JSL $02D58A       ; Test the wider camera rectangle.
07:DF49   8   8   BCC $07:DF54      ; Carry clear enters the active controller directly.
07:DF4B   8   8   LDA $0B
07:DF4D   8   8   BNE $07:DF78      ; Outside the rectangle a pilot always retires.
07:DF4F   8   8   JSR $E0DC         ; A mounted rider receives a second player-distance test.
07:DF52   8   8   BEQ $07:DF78      ; Zero chooses retirement, skipping destruction effects.
07:DF54   8   8   LDX $02
07:DF56   8   8   JSR ($DF81,X)     ; Dispatch one active state.
07:DF59   8   8   LDA $02
07:DF5B   8   8   CMP #$06
07:DF5D   8   8   BEQ $07:DF6B      ; Re-read the state after motion. Only rising state six skips weapon damage.
07:DF5F   8   8   JSL $04CB74       ; Process weapon interaction even on the first transition to descent.
07:DF63   8   8   BEQ $07:DF6B      ; Zero proceeds to animation.
07:DF65   8   8   BMI $07:DF74      ; A negative result chooses the break path.
07:DF67   8   8   LDA #$0E
07:DF69   8   8   TRB $11           ; Clear bits one through three after the positive result.
07:DF6B   8   8   JSL $04B94A       ; Advance animation after the state handler.
07:DF6F   8   8   JSL $04CB31       ; Then test player contact.
07:DF73   8   8   RTS
```

### 07:DF74

Select lethal damage.

```asm
; Source    M   X   Instruction       Interpretation
07:DF74   8   8   STZ $02           ; Zero distinguishes break from retirement.
07:DF76   8   8   BRA $07:DF7C      ; Share the primary-state write.
```

### 07:DF78

Defer release to the next primary dispatch.

```asm
; Source    M   X   Instruction       Interpretation
07:DF78   8   8   LDA #$02
07:DF7A   8   8   STA $02           ; Secondary offset two suppresses debris and ejection.
07:DF7C   8   8   LDA #$04
07:DF7E   8   8   STA $01           ; Primary offset four handles either exit reason.
07:DF80   8   8   RTS
```

### 07:DF91

Handle a break without allocating another enemy.

```asm
; Source    M   X   Instruction       Interpretation
07:DF91   8   8   LDA $02
07:DF93   8   8   BNE $07:DFCF      ; A nonzero reason bypasses every effect and the form change.
07:DF95   8   8   JSR $E0B6         ; Select four fragment IDs by current form.
07:DF98   8   8   LDA #$02
07:DF9A   8   8   STA $0000         ; Set the effect request category.
07:DF9D   8   8   LDA #$2B
07:DF9F   8   8   STA $0001         ; Use the common fragment type $2B.
07:DFA2   8   8   LDA $35
07:DFA4   8   8   JSL $02D9C0       ; Submit the first fragment.
07:DFA8   8   8   LDA $36
07:DFAA   8   8   JSL $02D9C0       ; Submit the second independently.
07:DFAE   8   8   LDA $37
07:DFB0   8   8   JSL $02D9C0       ; Submit the third independently.
07:DFB4   8   8   LDA $3E
07:DFB6   8   8   JSL $02D9C0       ; Submit the fourth independently.
07:DFBA   8   8   JSL $04D6E0       ; Invoke the first shared break service.
07:DFBE   8   8   LDA #$00
07:DFC0   8   8   JSL $04D5E5       ; Invoke the second shared break service with A zero.
07:DFC4   8   8   LDA $0B
07:DFC6   8   8   BNE $07:DFCF      ; An already dismounted pilot releases its slot.
07:DFC8   8   8   LDA #$80
07:DFCA   8   8   STA $0B           ; Write the special launch parameter in the same record.
07:DFCC   8   8   STZ $01           ; Restart initialization, leaving the placement link and position in place.
07:DFCE   8   8   RTS
```

### 07:DFCF

Release without launching a pilot.

```asm
; Source    M   X   Instruction       Interpretation
07:DFCF   8   8   JSL $02D917       ; Rearm the source marker where present and clear the slot.
```

### 07:DFD3

Release return.

```asm
; Source    M   X   Instruction       Interpretation
07:DFD3   8  16   RTS               ; The release routine leaves 16-bit indexes. RTS ignores width.
```

### 07:E0B6

Mounted fragment request values.

```asm
; Source    M   X   Instruction       Interpretation
07:E0B6   8   8   LDA $0B
07:E0B8   8   8   BNE $07:E0CB      ; Any nonzero form chooses pilot fragments.
07:E0BA   8   8   LDA #$04
07:E0BC   8   8   STA $35           ; Overwrite the turn clock with selector four.
07:E0BE   8   8   LDA #$05
07:E0C0   8   8   STA $36           ; Replace the trail clock.
07:E0C2   8   8   LDA #$06
07:E0C4   8   8   STA $37           ; Third selector.
07:E0C6   8   8   LDA #$07
07:E0C8   8   8   STA $3E           ; Replace the shot clock with selector seven.
07:E0CA   8   8   RTS
```

### 07:E0CB

Pilot fragment request values.

```asm
; Source    M   X   Instruction       Interpretation
07:E0CB   8   8   LDA #$0D
07:E0CD   8   8   STA $35           ; Begin with selector thirteen.
07:E0CF   8   8   LDA #$0E
07:E0D1   8   8   STA $36           ; Second pilot selector.
07:E0D3   8   8   LDA #$0F
07:E0D5   8   8   STA $37           ; Third pilot selector.
07:E0D7   8   8   LDA #$10
07:E0D9   8   8   STA $3E           ; Final selector sixteen.
07:E0DB   8   8   RTS
```

### 07:E0DC

The mounted fallback requires each integer distance to be below 336 pixels.

```asm
; Source    M   X   Instruction       Interpretation
07:E0DC   8   8   REP #$20
07:E0DE  16   8   LDA $09DD
07:E0E1  16   8   SEC
07:E0E2  16   8   SBC $05           ; Subtract actor X from player X.
07:E0E4  16   8   BPL $07:E0EA      ; Negate negative word differences only.
07:E0E6  16   8   EOR #$FFFF
07:E0E9  16   8   INC A
07:E0EA  16   8   CMP #$0150
07:E0ED  16   8   BPL $07:E105      ; A nonnegative comparison result rejects equality as well as larger magnitudes.
07:E0EF  16   8   LDA $09E0
07:E0F2  16   8   SEC
07:E0F3  16   8   SBC $08           ; Repeat on Y.
07:E0F5  16   8   BPL $07:E0FB      ; Keep a nonnegative difference.
07:E0F7  16   8   EOR #$FFFF
07:E0FA  16   8   INC A
07:E0FB  16   8   CMP #$0150
07:E0FE  16   8   BPL $07:E105      ; Reject vertical distances at or above $0150.
07:E100  16   8   SEP #$20
07:E102   8   8   LDA #$01          ; Return one to keep updating.
07:E104   8   8   RTS
```

### 07:E105

Player-distance rejection.

```asm
; Source    M   X   Instruction       Interpretation
07:E105  16   8   SEP #$20
07:E107   8   8   LDA #$00          ; Return zero to select the nonlethal exit.
07:E109   8   8   RTS
```

### 07:DFD4

Cruise requires a clear upper probe and a supporting lower probe.

```asm
; Source    M   X   Instruction       Interpretation
07:DFD4   8   8   JSL $02D7F3       ; Integrate signed X before probing.
07:DFD8   8   8   JSR $E10A         ; Consume the firing timer.
07:DFDB   8   8   JSR $E168         ; Advance the trail clock.
07:DFDE   8   8   LDA #$0A
07:DFE0   8   8   JSR $E192         ; Probe Y plus ten.
07:DFE3   8   8   BNE $07:DFEC      ; Nonzero low bits immediately stop the rider and skip the second probe.
07:DFE5   8   8   LDA #$12
07:DFE7   8   8   JSR $E192         ; Only a clear upper sample reaches Y plus eighteen.
07:DFEA   8   8   BNE $07:DFF4      ; Nonzero low bits here keep the rider cruising. A second zero falls through to stop.
07:DFEC   8   8   LDA #$02
07:DFEE   8   8   STA $02           ; Select stopped state two.
07:DFF0   8   8   LDA #$80
07:DFF2   8   8   STA $35           ; Set the byte timer to $80 without clearing stored velocity.
07:DFF4   8   8   RTS
```

### 07:DFF5

Stop for 129 dispatches while the firing clock continues.

```asm
; Source    M   X   Instruction       Interpretation
07:DFF5   8   8   SEP #$20
07:DFF7   8   8   JSR $E10A         ; Attempt timed fire without moving or advancing the trail clock.
07:DFFA   8   8   DEC $35           ; Decrement $80 to $7F on entry.
07:DFFC   8   8   BPL $07:E018      ; BPL continues through zero. The next decrement to $FF turns.
07:DFFE   8   8   REP #$20
07:E000  16   8   LDA $38
07:E002  16   8   EOR #$FFFF
07:E005  16   8   INC A
07:E006  16   8   STA $38           ; Negate the acceleration word.
07:E008  16   8   STZ $1A           ; Zero velocity at reversal.
07:E00A  16   8   SEP #$20
07:E00C   8   8   LDA $11
07:E00E   8   8   EOR #$40          ; Toggle facing bit six.
07:E010   8   8   STA $11           ; Commit the new orientation.
07:E012   8   8   STA $10           ; Save it for the next active pass.
07:E014   8   8   LDA #$04
07:E016   8   8   STA $02           ; Enter acceleration.
07:E018   8   8   RTS
```

### 07:E019

Move before testing the current speed magnitude.

```asm
; Source    M   X   Instruction       Interpretation
07:E019   8   8   SEP #$20
07:E01B   8   8   JSL $02D7F3       ; Integrate even the first zero-speed step.
07:E01F   8   8   JSR $E10A         ; Run the shot clock.
07:E022   8   8   JSR $E168         ; Run the trail clock.
07:E025   8   8   REP #$20
07:E027  16   8   LDA $1A
07:E029  16   8   BPL $07:E02F      ; Skip negation for nonnegative velocity.
07:E02B  16   8   EOR #$FFFF
07:E02E  16   8   INC A
07:E02F  16   8   CMP #$0280
07:E032  16   8   BMI $07:E039      ; Branch on the sign of magnitude minus $0280 for reachable speeds.
07:E034  16   8   SEP #$20
07:E036   8   8   STZ $02           ; Return to cruise after one full-speed movement. No probes on this pass.
07:E038   8   8   RTS
```

### 07:E039

Build speed for the next pass.

```asm
; Source    M   X   Instruction       Interpretation
07:E039  16   8   LDA $1A
07:E03B  16   8   CLC
07:E03C  16   8   ADC $38           ; Add signed acceleration after movement.
07:E03E  16   8   STA $1A           ; Store the new word without clamping.
07:E040  16   8   SEP #$20
07:E042   8   8   RTS
```

### 07:E043

Rising pilot uses positive-up vertical velocity.

```asm
; Source    M   X   Instruction       Interpretation
07:E043   8   8   JSL $02D7C2       ; Subtract acceleration and then integrate the updated velocity.
07:E047   8   8   REP #$20
07:E049  16   8   LDA $1C           ; Test the sign of the updated word.
07:E04B  16   8   SEP #$20
07:E04D   8   8   BPL $07:E053      ; Keep rising for zero or positive speed. SEP does not change N.
07:E04F   8   8   LDA #$08
07:E051   8   8   STA $02           ; Negative speed selects descent, enabling weapon processing this pass.
07:E053   8   8   RTS
```

### 07:E054

Descending pilot checks terrain after moving.

```asm
; Source    M   X   Instruction       Interpretation
07:E054   8   8   SEP #$20
07:E056   8   8   JSL $02D7C2       ; Integrate acceleration first.
07:E05A   8   8   JSL $04C0F7       ; Sweep the pilot collision box.
07:E05E   8   8   LDA $2B
07:E060   8   8   BIT #$04
07:E062   8   8   BEQ $07:E070      ; Require floor bit two.
07:E064   8   8   STZ $2F           ; Clear the airborne byte.
07:E066   8   8   LDA #$09
07:E068   8   8   JSL $04B967       ; Select landing script nine.
07:E06C   8   8   LDA #$0A
07:E06E   8   8   STA $02           ; Enter the animation wait.
07:E070   8   8   RTS
```

### 07:E071

Landing or initial standing pose.

```asm
; Source    M   X   Instruction       Interpretation
07:E071   8   8   LDA $0F
07:E073   8   8   BPL $07:E083      ; Stay here until bit seven is set.
07:E075   8   8   LDA #$0A
07:E077   8   8   JSL $04B967       ; Select standing script ten.
07:E07B   8   8   LDA #$3C
07:E07D   8   8   STA $35           ; Set the 60-count byte clock.
07:E07F   8   8   LDA #$0C
07:E081   8   8   STA $02           ; Begin tracking.
07:E083   8   8   RTS
```

### 07:E084

Tracking includes the final countdown tick.

```asm
; Source    M   X   Instruction       Interpretation
07:E084   8   8   JSL $02E13F       ; Recompute facing before the timer.
07:E088   8   8   LDA $11
07:E08A   8   8   STA $10           ; Save flags for the windup.
07:E08C   8   8   DEC $35           ; Decrement the byte timer.
07:E08E   8   8   BPL $07:E09A      ; Continue through zero. Starting at 60 takes 61 visits to underflow.
07:E090   8   8   LDA #$0B
07:E092   8   8   JSL $04B967       ; Start the shooting script.
07:E096   8   8   LDA #$0E
07:E098   8   8   STA $02           ; Freeze aim in state fourteen.
07:E09A   8   8   RTS
```

### 07:E09B

Shooting gives an animation end priority over a fire pulse.

```asm
; Source    M   X   Instruction       Interpretation
07:E09B   8   8   LDA $0F
07:E09D   8   8   BPL $07:E0AE      ; Nonnegative flags reach the exact-value test.
07:E09F   8   8   LDA #$3C
07:E0A1   8   8   STA $35           ; Restart the tracking timer.
07:E0A3   8   8   LDA #$0A
07:E0A5   8   8   JSL $04B967       ; Restore the standing script.
07:E0A9   8   8   LDA #$0C
07:E0AB   8   8   STA $02           ; Return to tracking.
07:E0AD   8   8   RTS
```

### 07:E0AE

Check the entire animation event byte.

```asm
; Source    M   X   Instruction       Interpretation
07:E0AE   8   8   CMP #$01
07:E0B0   8   8   BNE $07:E0B5      ; Only value one fires, not every value with bit zero set.
07:E0B2   8   8   JSR $E123         ; Attempt one pilot bullet before animation advances.
07:E0B5   8   8   RTS
```

### 07:E168

Trail clock counts cruise and acceleration updates only.

```asm
; Source    M   X   Instruction       Interpretation
07:E168   8   8   DEC $36           ; Decrement the movement clock.
07:E16A   8   8   BNE $07:E173      ; Skip when still positive.
07:E16C   8   8   JSR $E174         ; Submit the trail request.
07:E16F   8   8   LDA #$10
07:E171   8   8   STA $36           ; Reset even if the request failed.
07:E173   8   8   RTS
```

### 07:E174

Build the shared trail request.

```asm
; Source    M   X   Instruction       Interpretation
07:E174   8   8   REP #$20
07:E176  16   8   LDA #$001C
07:E179  16   8   STA $0000         ; Horizontal distance 28.
07:E17C  16   8   LDA #$0010
07:E17F  16   8   STA $0002         ; Vertical offset 16.
07:E182  16   8   STZ $0004         ; Clear horizontal motion.
07:E185  16   8   LDA #$00C0
07:E188  16   8   STA $0006         ; Supply vertical speed $00C0.
07:E18B  16   8   SEP #$20
07:E18D   8   8   JSL $02DF8A       ; Submit the movement trail effect.
07:E191   8   8   RTS
```

### 07:E192

Choose the signed horizontal probe offset and leave Z from BIT.

```asm
; Source    M   X   Instruction       Interpretation
07:E192   8   8   STA $2A           ; Store the caller-supplied vertical offset.
07:E194   8   8   LDA #$E0
07:E196   8   8   STA $29           ; Default horizontal offset $E0 is minus 32.
07:E198   8   8   LDA $11
07:E19A   8   8   BIT #$40
07:E19C   8   8   BEQ $07:E1A2      ; Keep the default with bit six clear.
07:E19E   8   8   LDA #$10
07:E1A0   8   8   STA $29           ; Right-facing offset is plus sixteen.
07:E1A2   8   8   JSL $04BE4F       ; Read the collision byte at the signed offsets.
07:E1A6   8   8   BIT #$03          ; Test the low two bits. RTS preserves Z for the opposite branches at $07:DFE3 and $07:DFEA.
07:E1A8   8   8   RTS
```

### 04:BE4F

Call the map reader with D still identifying the rider.

```asm
; Source    M   X   Instruction       Interpretation
04:BE4F   8   8   JSR $BE53         ; Read the foreground collision property.
04:BE52   8   8   RTL               ; Return A for the caller to test.
```

### 04:BE53

Switch from the direct-page actor to an indexed actor.

```asm
; Source    M   X   Instruction       Interpretation
04:BE53   8   8   PHD
04:BE54   8   8   PHX
04:BE55   8   8   PHP
04:BE56   8   8   REP #$30          ; Enable word indexes before copying D to X.
04:BE58  16  16   TDC
04:BE59  16  16   TAX
04:BE5A  16  16   LDA #$0000
04:BE5D  16  16   TCD               ; Set D to zero for scratch storage.
04:BE5E  16  16   SEP #$20
04:BE60   8  16   BRA $04:BE69      ; Join the indexed collision sampler with byte A.
```

### 04:BE69

Read the actual collision table byte without reversing the low bits.

```asm
; Source    M   X   Instruction       Interpretation
04:BE69   8  16   STZ $01           ; Clear the high byte for signed X extension.
04:BE6B   8  16   LDA $29,X
04:BE6D   8  16   BPL $04:BE71      ; A nonnegative offset needs no extension.
04:BE6F   8  16   DEC $01           ; Extend negative X offsets with $FF.
04:BE71   8  16   CLC
04:BE72   8  16   ADC $05,X
04:BE74   8  16   STA $00           ; Save sampled X low.
04:BE76   8  16   LDA $06,X
04:BE78   8  16   ADC $01
04:BE7A   8  16   STA $01           ; Save its high byte including carry.
04:BE7C   8  16   STZ $03           ; Clear high Y.
04:BE7E   8  16   LDA $2A,X
04:BE80   8  16   BPL $04:BE84      ; Test Y offset sign.
04:BE82   8  16   DEC $03           ; Sign extend negative Y.
04:BE84   8  16   CLC
04:BE85   8  16   ADC $08,X
04:BE87   8  16   STA $02           ; Save sampled Y low.
04:BE89   8  16   AND #$F0
04:BE8B   8  16   STA $0A           ; Cache the aligned Y row.
04:BE8D   8  16   LDA $09,X
04:BE8F   8  16   ADC $03
04:BE91   8  16   STA $03           ; Save Y high.
04:BE93   8  16   STA $0B           ; Duplicate high Y.
04:BE95   8  16   LDA $00
04:BE97   8  16   AND #$0F
04:BE99   8  16   INC A
04:BE9A   8  16   STA $0C           ; Cache the in-cell X plus one.
04:BE9C   8  16   LDA $02
04:BE9E   8  16   AND #$0F
04:BEA0   8  16   INC A
04:BEA1   8  16   STA $0E           ; Cache the in-cell Y plus one.
04:BEA3   8  16   REP #$20
04:BEA5  16  16   JSR $BF2F         ; Resolve the map word offset through the scene grid.
04:BEA8  16  16   LDA $7E2800,X     ; Load the map ID.
04:BEAC  16  16   TAY
04:BEAD  16  16   LDA $09C2
04:BEB0  16  16   STA $10           ; Use the persistent collision address.
04:BEB2  16  16   LDA $09C4
04:BEB5  16  16   STA $12           ; Install the collision bank.
04:BEB7  16  16   LDA [$10],Y       ; Index by the map ID.
04:BEB9  16  16   AND #$00FF        ; Keep exactly one byte.
04:BEBC  16  16   PLP               ; Restore caller widths.
```

### 04:BEBD

Restore X and D before returning to the probe.

```asm
; Source    M   X   Instruction       Interpretation
04:BEBD   8   8   PLX
04:BEBE   8   8   PLD               ; Restore the actor direct page. The later BIT sets the relevant flags.
04:BEBF   8   8   RTS
```

### 04:BF2F

Convert sampled pixel coordinates into scene and map offsets.

```asm
; Source    M   X   Instruction       Interpretation
04:BF2F  16  16   LDA #$E800
04:BF32  16  16   STA $10           ; Set grid base $E800.
04:BF34  16  16   LDA #$007E
04:BF37  16  16   STA $12           ; Select WRAM bank $7E.
04:BF39  16  16   LDA $02
04:BF3B  16  16   AND #$00F0
04:BF3E  16  16   ASL A
04:BF3F  16  16   STA $04           ; Each in-scene map row contributes 32 bytes.
04:BF41  16  16   LDA $00
04:BF43  16  16   AND #$00FF
04:BF46  16  16   LSR A
04:BF47  16  16   LSR A
04:BF48  16  16   LSR A
04:BF49  16  16   AND #$FFFE
04:BF4C  16  16   CLC
04:BF4D  16  16   ADC $04
04:BF4F  16  16   STA $06           ; Add two bytes per map column.
04:BF51  16  16   LDA $00
04:BF53  16  16   XBA
04:BF54  16  16   AND #$001F
04:BF57  16  16   STA $04           ; Save the scene column.
04:BF59  16  16   LDA $02
04:BF5B  16  16   AND #$1F00
04:BF5E  16  16   LSR A
04:BF5F  16  16   LSR A
04:BF60  16  16   LSR A
04:BF61  16  16   CLC
04:BF62  16  16   ADC $04           ; Add the scene row times 32.
04:BF64  16  16   TAY
04:BF65  16  16   LDA [$10],Y       ; Read the scene ID.
04:BF67  16  16   AND #$00FF
04:BF6A  16  16   TAY
04:BF6B  16  16   XBA
04:BF6C  16  16   ASL A             ; Scale the scene ID by $0200 after XBA.
04:BF6D  16  16   CLC
04:BF6E  16  16   ADC $06           ; Add the map offset within the scene.
04:BF70  16  16   TAX               ; Return X for the $7E:2800 read.
04:BF71  16  16   RTS
```

### 07:E10A

Mounted timer and allocation.

```asm
; Source    M   X   Instruction       Interpretation
07:E10A   8   8   DEC $3E           ; Count down even during a stop.
07:E10C   8   8   BNE $07:E122      ; Only zero attempts allocation.
07:E10E   8   8   REP #$10
07:E110   8  16   JSL $02D8DE       ; Request a free projectile slot.
07:E114   8  16   BNE $07:E11C      ; Failure still resets the clock.
07:E116   8  16   STZ $000B,X       ; Write projectile parameter zero.
07:E119   8  16   JSR $E136         ; Link the rear pellet to the current actor.
```

### 07:E11C

Restart the 48-count interval.

```asm
; Source    M   X   Instruction       Interpretation
07:E11C   8  16   SEP #$30          ; Normalize byte widths. Failure arrives with word indexes and success with byte indexes.
07:E11E   8   8   LDA #$30
07:E120   8   8   STA $3E           ; Reset on either outcome.
07:E122   8   8   RTS
```

### 07:E123

Pilot firing consumes one animation opportunity.

```asm
; Source    M   X   Instruction       Interpretation
07:E123   8   8   REP #$10
07:E125   8  16   JSL $02D8DE       ; Request a projectile record.
07:E129   8  16   BNE $07:E133      ; Failure ends the opportunity without retry logic.
07:E12B   8  16   LDA #$02
07:E12D   8  16   STA $000B,X       ; Select parameter two.
07:E130   8  16   JSR $E136         ; Use the same ownership and position copy as the rider.
```

### 07:E133

Converge after a pilot allocation attempt.

```asm
; Source    M   X   Instruction       Interpretation
07:E133   8  16   SEP #$30          ; Set byte widths on either outcome, including word X on failure.
07:E135   8   8   RTS
```

### 07:E136

Initialize a projectile with an address link to the shooter.

```asm
; Source    M   X   Instruction       Interpretation
07:E136   8  16   REP #$10
07:E138   8  16   LDA #$01
07:E13A   8  16   STA $000A,X       ; Write event ID one.
07:E13D   8  16   INC $0000,X       ; Make the free record active.
07:E140   8  16   LDA $18
07:E142   8  16   STA $0018,X       ; Copy byte $18.
07:E145   8  16   LDA $16
07:E147   8  16   STA $0016,X       ; Copy byte $16.
07:E14A   8  16   LDA $11
07:E14C   8  16   STA $0011,X       ; Inherit facing and flags.
07:E14F   8  16   STZ $0001,X       ; Reset primary state.
07:E152   8  16   STZ $0002,X       ; Reset secondary state.
07:E155   8  16   REP #$20
07:E157  16  16   LDA $05
07:E159  16  16   STA $0005,X       ; Copy integer X without the fraction at offset four.
07:E15C  16  16   LDA $08
07:E15E  16  16   STA $0008,X       ; Copy integer Y without offset seven.
07:E161  16  16   TDC               ; Read the current enemy base from D.
07:E162  16  16   STA $003C,X       ; Store the 16-bit owner address in projectile offset $3C.
07:E165  16  16   SEP #$30          ; Restore byte widths.
07:E167   8   8   RTS
```

### 02:D8DE

Scan the eight enemy projectile records.

```asm
; Source    M   X   Instruction       Interpretation
02:D8DE   8  16   REP #$30
02:D8E0  16  16   LDX #$1318        ; Start at $1318.
02:D8E3  16  16   LDA $0000,X
02:D8E6  16  16   BEQ $02:D8F8      ; A zero first word identifies a free record.
02:D8E8  16  16   TXA
02:D8E9  16  16   CLC
02:D8EA  16  16   ADC #$0040        ; Step by 64 bytes.
02:D8ED  16  16   TAX
02:D8EE  16  16   CPX #$1518
02:D8F1  16  16   BCC $02:D8E3      ; Test against exclusive end $1518.
02:D8F3  16  16   SEP #$20
02:D8F5   8  16   LDA #$01          ; Return Z clear on exhaustion.
02:D8F7   8  16   RTL
```

### 02:D8F8

Allocation success preserves the slot address in word X.

```asm
; Source    M   X   Instruction       Interpretation
02:D8F8  16  16   SEP #$20
02:D8FA   8  16   LDA #$03
02:D8FC   8  16   STA $0028,X       ; Set a default receiver before projectile initialization.
02:D8FF   8  16   SEP #$22          ; Force Z set and byte A.
02:D901   8  16   RTL
```

### 00:DCA9

Projectile slot dispatch.

```asm
; Source    M   X   Instruction       Interpretation
00:DCA9   8   8   REP #$20
00:DCAB  16   8   LDA $05
00:DCAD  16   8   STA $22           ; Save previous integer X.
00:DCAF  16   8   LDA $08
00:DCB1  16   8   STA $24           ; Save previous integer Y.
00:DCB3  16   8   SEP #$20
00:DCB5   8   8   LDA #$80
00:DCB7   8   8   TRB $0E           ; Remove the range sign.
00:DCB9   8   8   LDA $0A           ; Read ID one.
00:DCBB   8   8   ASL A
00:DCBC   8   8   TAX
00:DCBD   8   8   JMP ($F8D8,X)     ; Index the projectile directory.
```

### 00:F93E

Projectile long-call veneer.

```asm
; Source    M   X   Instruction       Interpretation
00:F93E   8   8   JSL $08BC6B       ; Enter the shared pellet and bullet routine.
00:F942   8   8   RTS
```

### 08:BC6B

Projectile primary dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
08:BC6B   8   8   LDX $01
08:BC6D   8   8   JMP ($BC70,X)     ; Jump through bank eight by the primary offset.
```

### 08:BC7C

Select muzzle data by form and firing direction.

```asm
; Source    M   X   Instruction       Interpretation
08:BC7C   8   8   LDA $0B
08:BC7E   8   8   ASL A
08:BC7F   8   8   ASL A
08:BC80   8   8   TAY               ; Four times parameter zero or two gives offsets zero or eight.
08:BC81   8   8   LDA $11
08:BC83   8   8   BIT #$40
08:BC85   8   8   BNE $08:BC8C      ; Bit six selects the right-facing branch.
08:BC87   8   8   JSR $BE13         ; Left-facing muzzle and speed.
08:BC8A   8   8   BRA $08:BC8F      ; Resume initialization.
```

### 08:BC8C

Set shared projectile state then initialize the form.

```asm
; Source    M   X   Instruction       Interpretation
08:BC8C   8   8   JSR $BE2D         ; Right-facing muzzle and speed.
08:BC8F   8   8   SEP #$30
08:BC91   8   8   LDA #$04
08:BC93   8   8   STA $27           ; Temporary value four.
08:BC95   8   8   LDA #$02
08:BC97   8   8   STA $28           ; Receiver two.
08:BC99   8   8   LDA #$10
08:BC9B   8   8   STA $27           ; Overwrite offset $27 with sixteen.
08:BC9D   8   8   STZ $18           ; Clear the inherited $18 byte.
08:BC9F   8   8   LDA #$02
08:BCA1   8   8   STA $01           ; Set primary state two.
08:BCA3   8   8   STZ $02           ; Start substate zero.
08:BCA5   8   8   LDX $0B
08:BCA7   8   8   JSR ($BCAE,X)     ; Initialize by parameter.
08:BCAA   8   8   JML $04B967       ; Enter the animation setup as a tail call.
```

### 08:BCB2

Rear pellet geometry and initial flags.

```asm
; Source    M   X   Instruction       Interpretation
08:BCB2   8   8   REP #$20
08:BCB4  16   8   LDA #$D0FF
08:BCB7  16   8   STA $20           ; Select the $06:D0FF pair.
08:BCB9  16   8   SEP #$20
08:BCBB   8   8   JSR $BE47         ; Set the upward launch and acceleration.
08:BCBE   8   8   STZ $3B           ; Clear the local latch sample.
08:BCC0   8   8   STZ $26           ; Clear direct damage.
08:BCC2   8   8   LDA #$02
08:BCC4   8   8   STA $12           ; Set byte $12.
08:BCC6   8   8   LDA #$01
08:BCC8   8   8   RTS
```

### 08:BCC9

Pilot bullet lifetime.

```asm
; Source    M   X   Instruction       Interpretation
08:BCC9   8   8   REP #$20
08:BCCB  16   8   LDA #$D109
08:BCCE  16   8   STA $20           ; Select $06:D109 for contact.
08:BCD0  16   8   STZ $1C           ; Clear vertical velocity.
08:BCD2  16   8   SEP #$20
08:BCD4   8   8   STZ $1F           ; Clear horizontal acceleration.
08:BCD6   8   8   STZ $1E           ; Clear vertical acceleration.
08:BCD8   8   8   LDA #$04
08:BCDA   8   8   STA $12           ; Write byte $12.
08:BCDC   8   8   LDA #$02
08:BCDE   8   8   STA $26           ; Two contact damage.
08:BCE0   8   8   LDA #$42
08:BCE2   8   8   STA $39           ; Load 66 into the lifetime byte.
08:BCE4   8   8   LDA #$0C
08:BCE6   8   8   RTS
```

### 08:BCFD

Refresh visibility and dispatch the current form.

```asm
; Source    M   X   Instruction       Interpretation
08:BCFD   8   8   SEP #$20
08:BCFF   8   8   JSL $02D636       ; Sample camera range before motion.
08:BD03   8   8   LDX $0B
08:BD05   8   8   JSR ($BD0F,X)     ; Use projectile parameter as a byte offset.
08:BD08   8   8   RTL
```

### 08:BD09

Terminal dispatch.

```asm
; Source    M   X   Instruction       Interpretation
08:BD09   8   8   SEP #$20
08:BD0B   8   8   JML $02D933       ; Clear slot words at offsets zero, two, fourteen and $2C via the common release.
```

### 08:BD13

Pellet substate dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
08:BD13   8   8   LDX $02
08:BD15   8   8   JSR ($BD19,X)     ; Choose free flight, capture or shattering.
08:BD18   8   8   RTS
```

### 08:BD1F

Retire a pellet before motion on either exit.

```asm
; Source    M   X   Instruction       Interpretation
08:BD1F   8   8   LDA $0E
08:BD21   8   8   BEQ $08:BD2D      ; Zero range indicator selects retirement.
08:BD23   8   8   JSL $04C0F7       ; Sweep the preceding displacement.
08:BD27   8   8   LDA $2B
08:BD29   8   8   AND #$0F
08:BD2B   8   8   BEQ $08:BD32      ; Clear low collision nibble permits continued flight.
08:BD2D   8   8   LDA #$04
08:BD2F   8   8   STA $01           ; Set primary offset four. No move or contact follows.
08:BD31   8   8   RTS
```

### 08:BD32

Capture uses an unchecked owner address.

```asm
; Source    M   X   Instruction       Interpretation
08:BD32   8   8   JSL $04B94A       ; Advance the free-flight script.
08:BD36   8   8   JSL $02D6F8       ; Integrate before contact.
08:BD3A   8   8   REP #$10
08:BD3C   8  16   LDX $3C           ; Read the stored enemy base.
08:BD3E   8  16   LDA $003B,X       ; Sample offset $3B directly without validating ID or generation.
08:BD41   8  16   STA $3B           ; Store the sample locally.
08:BD43   8  16   SEP #$10
08:BD45   8   8   LDA $09FF
08:BD48   8   8   BEQ $08:BD74      ; Reject zero player health.
08:BD4A   8   8   BMI $08:BD74      ; Reject negative health.
08:BD4C   8   8   LDA $0A08
08:BD4F   8   8   BNE $08:BD74      ; Skip immune players.
08:BD51   8   8   JSL $04CB31       ; Test player contact.
08:BD55   8   8   BEQ $08:BD74      ; Skip misses.
08:BD57   8   8   LDA $3B
08:BD59   8   8   BNE $08:BD74      ; Reject an occupied owner latch.
08:BD5B   8   8   JSR $BE04         ; Toggle the owner latch.
08:BD5E   8   8   JSL $04D1CA       ; Request capture.
08:BD62   8   8   LDA #$1E
08:BD64   8   8   STA $3A           ; Start the 30-count interval.
08:BD66   8   8   STZ $38           ; Clear new-press count.
08:BD68   8   8   STZ $34           ; Reset the capture phase flag.
08:BD6A   8   8   LDA #$02
08:BD6C   8   8   STA $02           ; Enter capture.
08:BD6E   8   8   LDA #$02
08:BD70   8   8   JSL $04B967       ; Start the capture script.
08:BD74   8   8   RTS
```

### 08:BD75

Continue capture only in the expected player action.

```asm
; Source    M   X   Instruction       Interpretation
08:BD75   8   8   SEP #$20
08:BD77   8   8   LDA $09DA
08:BD7A   8   8   CMP #$1E
08:BD7C   8   8   BNE $08:BDB4      ; Loss of action skips the release request but still toggles the latch.
08:BD7E   8   8   LDA $0A14
08:BD81   8   8   AND #$01
08:BD83   8   8   BNE $08:BDB0      ; A set low bit forces release.
08:BD85   8   8   LDA $0A8E
08:BD88   8   8   REP #$20
08:BD8A  16   8   BNE $08:BD90      ; Nonzero character byte adds eight.
08:BD8C  16   8   STZ $35           ; Otherwise use zero offset.
08:BD8E  16   8   BRA $08:BD95      ; Join the anchor calculation.
```

### 08:BD90

Anchor and release the capture.

```asm
; Source    M   X   Instruction       Interpretation
08:BD90  16   8   LDA #$0008
08:BD93  16   8   STA $35           ; Store the alternate character adjustment.
08:BD95  16   8   LDA $09DD
08:BD98  16   8   STA $05           ; Follow integer X.
08:BD9A  16   8   LDA $09E0
08:BD9D  16   8   SEC
08:BD9E  16   8   SBC #$0001
08:BDA1  16   8   CLC
08:BDA2  16   8   ADC $35
08:BDA4  16   8   STA $08           ; Set integer Y to player Y minus one plus adjustment.
08:BDA6  16   8   SEP #$20
08:BDA8   8   8   JSR $BDF5         ; Advance capture presentation.
08:BDAB   8   8   JSR $BE57         ; Check the input window.
08:BDAE   8   8   BCC $08:BDBB      ; Carry clear retains capture.
08:BDB0   8   8   JSL $04D1EF       ; Request release.
08:BDB4   8   8   JSR $BE04         ; Toggle the same owner byte.
08:BDB7   8   8   LDA #$04
08:BDB9   8   8   STA $02           ; Enter shatter for the next dispatch.
08:BDBB   8   8   RTS
```

### 08:BDBC

Shattering requests three independent effects.

```asm
; Source    M   X   Instruction       Interpretation
08:BDBC   8   8   SEP #$20
08:BDBE   8   8   LDA #$02
08:BDC0   8   8   STA $0000         ; Set effect category.
08:BDC3   8   8   LDA #$2B
08:BDC5   8   8   STA $0001         ; Select effect $2B.
08:BDC8   8   8   LDA #$03
08:BDCA   8   8   JSL $02D9C0       ; Submit selector three.
08:BDCE   8   8   LDA #$03
08:BDD0   8   8   JSL $02D9C0       ; Submit again.
08:BDD4   8   8   LDA #$03
08:BDD6   8   8   JSL $02D9C0       ; Submit a third time.
08:BDDA   8   8   LDA #$04
08:BDDC   8   8   STA $01           ; Schedule retirement.
08:BDDE   8   8   RTS
```

### 08:BDDF

Pilot bullet terminal decision.

```asm
; Source    M   X   Instruction       Interpretation
08:BDDF   8   8   DEC $39           ; Decrement before motion.
08:BDE1   8   8   BNE $08:BDE8      ; Sixty-five nonzero results reach movement.
08:BDE3   8   8   LDA #$04
08:BDE5   8   8   STA $01           ; Zero schedules retirement without moving.
08:BDE7   8   8   RTS
```

### 08:BDE8

Pilot bullet continues even after contact.

```asm
; Source    M   X   Instruction       Interpretation
08:BDE8   8   8   JSL $02D7F3       ; Move horizontally.
08:BDEC   8   8   JSL $04CB31       ; Check player contact.
08:BDF0   8   8   JSL $04B94A       ; Advance animation unconditionally.
08:BDF4   8   8   RTS
```

### 08:BE04

Toggle the live slot latch.

```asm
; Source    M   X   Instruction       Interpretation
08:BE04   8   8   REP #$10
08:BE06   8  16   LDX $3C           ; Reload the raw owner pointer.
08:BE08   8  16   LDA $003B,X
08:BE0B   8  16   EOR #$01          ; XOR bit zero, preserving the other bits.
08:BE0D   8  16   STA $003B,X       ; Write back through the same address.
08:BE10   8  16   SEP #$10
08:BE12   8   8   RTS
```

### 08:BE13

Left-facing muzzle.

```asm
; Source    M   X   Instruction       Interpretation
08:BE13   8   8   REP #$20
08:BE15  16   8   LDA $D113,Y       ; Read X from the bank-six record.
08:BE18  16   8   CLC
08:BE19  16   8   ADC $05
08:BE1B  16   8   STA $05           ; Apply signed X.
08:BE1D  16   8   LDA $D115,Y
08:BE20  16   8   CLC
08:BE21  16   8   ADC $08
08:BE23  16   8   STA $08           ; Apply signed Y.
08:BE25  16   8   LDA $D123,Y
08:BE28  16   8   STA $1A           ; Set horizontal speed.
08:BE2A  16   8   SEP #$20
08:BE2C   8   8   RTS
```

### 08:BE2D

Right-facing muzzle.

```asm
; Source    M   X   Instruction       Interpretation
08:BE2D   8   8   REP #$20
08:BE2F  16   8   LDA $D117,Y       ; Use the second X word for this form.
08:BE32  16   8   CLC
08:BE33  16   8   ADC $05
08:BE35  16   8   STA $05           ; Store integer X.
08:BE37  16   8   LDA $D115,Y
08:BE3A  16   8   CLC
08:BE3B  16   8   ADC $08
08:BE3D  16   8   STA $08           ; Store integer Y.
08:BE3F  16   8   LDA $D125,Y
08:BE42  16   8   STA $1A           ; Set signed horizontal speed.
08:BE44  16   8   SEP #$20
08:BE46   8   8   RTS
```

### 08:BE47

Launch the rear pellet.

```asm
; Source    M   X   Instruction       Interpretation
08:BE47   8   8   REP #$20
08:BE49  16   8   LDA #$0400
08:BE4C  16   8   STA $1C           ; Positive-up speed $0400.
08:BE4E  16   8   SEP #$20
08:BE50   8   8   LDA #$40
08:BE52   8   8   STA $1E           ; Set vertical acceleration $40.
08:BE54   8   8   STZ $1F           ; Zero horizontal acceleration.
08:BE56   8   8   RTS
```

### 08:BE57

Count at most one new input per capture update.

```asm
; Source    M   X   Instruction       Interpretation
08:BE57   8   8   LDA $00AC
08:BE5A   8   8   ORA $00AD
08:BE5D   8   8   BEQ $08:BE61      ; No new bits skips the increment.
08:BE5F   8   8   INC $38           ; Count before decrementing the remaining time.
08:BE61   8   8   DEC $3A
08:BE63   8   8   BNE $08:BE71      ; Wait until the end of the window.
08:BE65   8   8   LDA $38
08:BE67   8   8   CMP #$08
08:BE69   8   8   BPL $08:BE73      ; BPL after comparing with eight accepts eight through thirty possible presses.
08:BE6B   8   8   LDA #$1E
08:BE6D   8   8   STA $3A           ; Reset the interval on failure.
08:BE6F   8   8   STZ $38           ; Clear its count.
08:BE71   8   8   CLC
08:BE72   8   8   RTS
```

### 08:BE73

Successful window.

```asm
; Source    M   X   Instruction       Interpretation
08:BE73   8   8   SEC               ; Return carry set for release.
08:BE74   8   8   RTS
```

### 02:E15C

Resolve the common packed five-byte record using the normal DBR $06.

```asm
; Source    M   X   Instruction       Interpretation
02:E15C   8   8   REP #$30
02:E15E  16  16   STZ $30           ; Clear both timer bytes.
02:E160  16  16   LDA $0A
02:E162  16  16   AND #$00FF        ; Isolate ID $23.
02:E165  16  16   DEC A             ; Convert to a zero-based index.
02:E166  16  16   STA $0000         ; Save the index.
02:E169  16  16   ASL A
02:E16A  16  16   ASL A
02:E16B  16  16   CLC
02:E16C  16  16   ADC $0000         ; Add it to four times itself.
02:E16F  16  16   STA $0000         ; Offset $00AA selects $06:E338.
02:E172  16  16   TAX
02:E173  16  16   STZ $1A           ; Clear horizontal velocity.
02:E175  16  16   STZ $1C           ; Clear vertical velocity.
02:E177  16  16   STZ $1E           ; Clear accelerations.
02:E179  16  16   SEP #$20
02:E17B   8  16   LDA #$02
02:E17D   8  16   STA $01           ; Enter primary state two.
02:E17F   8  16   LDA $E290,X       ; Read contact damage.
02:E182   8  16   STA $26           ; Set three.
02:E184   8  16   LDA $E291,X       ; Read HP.
02:E187   8  16   STA $27           ; Set nine on each fresh initialization.
02:E189   8  16   LDA $E292,X       ; Read receiver ID.
02:E18C   8  16   STA $28           ; Set two.
02:E18E   8  16   LDA $E28E,X       ; Read the assembly ID.
02:E191   8  16   STA $16           ; Store $21.
02:E193   8  16   LDA $E28F,X       ; Load resource index $12.
02:E196   8  16   XBA
02:E197   8  16   LDA #$00
02:E199   8  16   XBA
02:E19A   8  16   TAX
02:E19B   8  16   LDA $7F8200,X
02:E19F   8  16   STA $18           ; Save the first lookup result.
02:E1A1   8  16   LDA $7F8300,X
02:E1A5   8  16   STA $11           ; Save initial flags.
02:E1A7   8  16   STZ $10           ; Reset saved flags.
02:E1A9   8  16   SEP #$30          ; Return with both widths eight.
02:E1AB   8   8   RTL
```

### 02:D58A

Outer camera gate using unsigned biased differences.

```asm
; Source    M   X   Instruction       Interpretation
02:D58A   8   8   REP #$20
02:D58C  16   8   SEC
02:D58D  16   8   LDA $05
02:D58F  16   8   SBC $1E5D         ; Subtract camera left.
02:D592  16   8   CLC
02:D593  16   8   ADC #$0040
02:D596  16   8   CMP #$0180        ; Compare actor X minus left plus 64 with 384.
02:D599  16   8   BCS $02:D5A8      ; Out-of-range X keeps carry set and skips Y.
02:D59B  16   8   SEC
02:D59C  16   8   LDA $08
02:D59E  16   8   SBC $1E60         ; Subtract camera top.
02:D5A1  16   8   CLC
02:D5A2  16   8   ADC #$0040
02:D5A5  16   8   CMP #$0160        ; Compare actor Y minus top plus 64 with 352.
02:D5A8  16   8   SEP #$20          ; Restore byte A while retaining the comparison carry.
02:D5AA   8   8   RTL
```

### 02:D917

Marker rearm and release for either form.

```asm
; Source    M   X   Instruction       Interpretation
02:D917   8   8   SEP #$20
02:D919   8   8   REP #$10
02:D91B   8  16   LDX $0C           ; Read the optional marker address.
02:D91D   8  16   BEQ $02:D928      ; A zero pointer skips rearm.
02:D91F   8  16   PHB
02:D920   8  16   LDA #$7E
02:D922   8  16   PHA
02:D923   8  16   PLB               ; Set DBR to $7E.
02:D924   8  16   STZ $0000,X       ; Clear one byte at the marker.
02:D927   8  16   PLB               ; Restore DBR.
02:D928   8  16   REP #$20
02:D92A  16  16   STZ $00           ; Clear status and primary state.
02:D92C  16  16   STZ $02           ; Clear secondary state and its neighbor.
02:D92E  16  16   STZ $0E           ; Clear range and animation flags.
02:D930  16  16   SEP #$20          ; Restore byte A and retain word indexes.
02:D932   8  16   RTL
```

### 02:D7C2

Pilot acceleration precedes displacement.

```asm
; Source    M   X   Instruction       Interpretation
02:D7C2   8   8   PHP               ; Save caller widths for the shared motion tail.
02:D7C3   8   8   REP #$20
02:D7C5  16   8   SEC
02:D7C6  16   8   LDA $1E
02:D7C8  16   8   AND #$00FF
02:D7CB  16   8   BIT #$0080
02:D7CE  16   8   BEQ $02:D7D3      ; Extend a signed byte.
02:D7D0  16   8   ORA #$FF00
02:D7D3  16   8   SBC $1C           ; Form acceleration minus old vertical speed.
02:D7D5  16   8   EOR #$FFFF
02:D7D8  16   8   INC A
02:D7D9  16   8   STA $1C           ; Store its two's-complement negation.
02:D7DB  16   8   SEC
02:D7DC  16   8   LDA $1F
02:D7DE  16   8   AND #$00FF
02:D7E1  16   8   BIT #$0080
02:D7E4  16   8   BEQ $02:D7E9      ; Repeat sign extension for horizontal acceleration.
02:D7E6  16   8   ORA #$FF00
02:D7E9  16   8   SBC $1A
02:D7EB  16   8   EOR #$FFFF
02:D7EE  16   8   INC A
02:D7EF  16   8   STA $1A           ; Save the updated horizontal speed.
02:D7F1  16   8   BRA $02:D78F      ; Enter the common position integrator.
```

### 02:D78F

Add horizontal displacement and subtract native vertical displacement.

```asm
; Source    M   X   Instruction       Interpretation
02:D78F  16   8   REP #$21
02:D791  16   8   LDA $04
02:D793  16   8   ADC $1A
02:D795  16   8   STA $04           ; Add velocity to fraction and low X.
02:D797  16   8   SEP #$20
02:D799   8   8   LDA #$00
02:D79B   8   8   BIT $1B
02:D79D   8   8   BPL $02:D7A0      ; Choose X sign extension.
02:D79F   8   8   DEC A
02:D7A0   8   8   ADC $06
02:D7A2   8   8   STA $06           ; Store high X with carry.
02:D7A4   8   8   REP #$20
02:D7A6  16   8   SEC
02:D7A7  16   8   LDA $07
02:D7A9  16   8   SBC $1C
02:D7AB  16   8   STA $07           ; Subtract upward velocity from fraction and low Y.
02:D7AD  16   8   SEP #$20
02:D7AF   8   8   STZ $0000         ; Clear extension scratch.
02:D7B2   8   8   BIT $1D
02:D7B4   8   8   BPL $02:D7B9      ; Choose Y sign extension.
02:D7B6   8   8   DEC $0000         ; Set negative extension.
02:D7B9   8   8   LDA $09
02:D7BB   8   8   SBC $0000
02:D7BE   8   8   STA $09           ; Store high Y after borrow propagation.
02:D7C0   8   8   PLP               ; Restore caller widths.
```

### 02:D7C1

Return to the pilot.

```asm
; Source    M   X   Instruction       Interpretation
02:D7C1   8   8   RTL               ; Pilot state handlers use byte registers.
```

## Sources

- `docs/enemies/native/review/X3-SnowRider.md`
- `docs/enemies/native/review/X3-SnowRiderPilot.md`
- `XSharp.Enemies.X3/Enemies/Functional/SnowRider.cs`
- `XSharp.Enemies.X3/Enemies/Functional/SnowRiderPilot.cs`
- `XSharp.Enemies.X3/Roster.cs`
- `XSharp.Tests/X3SnowRiderReviewTests.cs`
- `XSharp.Tests/X3SnowRiderPilotReviewTests.cs`
- `MegaEDXCore/MegaEDX/MMXCore.cs`
- `docs/levels/native-stage-variants.md`
- `XSharp.Enemies.Common/ContentEnemyRegistration.cs`

## Open questions

- X3EnemyRoster.Register sends ID $23 through SnowRider.Data. ContentEnemyRegistration.Create passes the subtype to that actor. This registration has no subtype-two pilot choice. Direct pilot tests construct the pilot explicitly. A separate runtime override and actual package playback were not established.
- The ROM changes form in place. SnowRider.OnBroke creates a pilot and transfers the camera slot if creation succeeds. A separate entity limit and the managed launcher reference can differ from raw-address reuse. The native owner write is $07:E162. The earlier $07:E15C loads Y.
- The normal data bank $06 follows startup at $00:8038. Program-relative calls use their local banks. Converging returns can have different index widths after retirement. The animation and generic status services were not independently timed. This work is static and no tests or emulator sessions ran.
