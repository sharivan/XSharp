# X3 — Horizontal hatch, vertical travel and stage-dependent release

The USA X3 type zero ID $06 reaches $01:DCC7 through $80:F4E6. Two native placements use this route. Stage $01 index 124 at $3C:D508, position (8135,2040) uses parameter $00, while stage $0D index 17 at $3C:FB6D, position (1911,2760) uses $82. Contact clears multiple pools, including the active item itself. The controller immediately reconstructs its own header as $FF,$04. It then survives the restricted scan with the saved velocity, original Y and sequence cursor intact. On stage $01 the same six opening cells are written twice, once on contact and again at the sequence marker. The player then descends toward camera target 2048. Stage $0D bypasses both writes and the opening wait, ascends toward camera target 2560 and closes only three cells. The movement step precedes each camera equality test, even if the camera was already at its target. The final animation marker releases six gates and restores Y speed before the optional stage $0D wait on player bit 2.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Item direct page | +$13 | 1 | Countdown decremented on each step. Nonzero after decrement means the old marker remains available for testing. | `04:B94E`, `04:B950`, `04:B99E` |
| Item direct page | +$14 | 2 | Sequence cursor. Advanced by three on expiry. This word and the countdown survive $04:D487. | `04:B958`, `04:B961`, `04:B998` |
| Global scratch page | $0010 | 3 | Work pointer constructed from two immediate words. The scene byte index is 32 * (Yhigh & 31) + (Xhigh & 31). | `04:BF32`, `04:BF37`, `04:BF65` |
| Item direct page | +$00 | 1 | Activity. A zero slot is skipped. $FF reactivates this slot after the item-wide clear and keeps it running on restricted scans. | `80:DAA8`, `80:DACA`, `04:D48C`, `01:DD5B` |
| Item direct page | +$01 | 1 | Even byte offset, $00 through $0A, into the six bank-$01 handler words. A new state generally starts on the next call. | `01:DCC7`, `01:DCDB`, `01:DD5F`, `01:DD9D`, `01:DDB9`, `01:DDED`, `01:DE6B` |
| Item direct page | +$05 | 2 | Integer world X. The map writers choose X minus 16, X and X plus 16. | `80:DAF2`, `01:DE98`, `01:DF39`, `01:DFEE` |
| Item direct page | +$08 | 2 | Integer world Y. Repositioned for the closing phase independently of the saved map reference. | `80:DAF6`, `01:DCF1`, `01:DE02`, `01:DE08` |
| Item direct page | +$0A | 1 | Type zero selector six before the table index is doubled. | `80:DB00`, `80:DB02` |
| Item direct page | +$0B | 1 | Bits 0 through 5 select the normal opening row pair. Bit 7 chooses the second request after the camera wait. Stage $0D bypasses both opening writes. Bit 6 has no independent test in this controller. | `01:DE0C`, `01:DF20`, `01:DF22` |
| Item direct page | +$0E | 1 | Visibility bit 7 is cleared on each dispatched call and the entire byte is reset during cleanup. | `80:DAD5`, `80:DAFE`, `04:D492` |
| Item direct page | +$0F | 1 | Sequence marker. Bit 7 ends each animated wait after the update. The item-wide clear resets this byte on contact. | `04:D492`, `01:DD8F`, `01:DE22` |
| Item direct page | +$11 | 1 | Runtime attribute from the resource entry with bit 5 forced on. The overlap helper also uses this byte for direction. | `01:DCE9`, `04:CC8D` |
| Item direct page | +$12 | 1 | Companion attribute initialized to four. | `01:DCED` |
| Item direct page | +$16 | 1 | Group $1B selected once. Opening sequence two and closing sequence three use the same group. | `01:DCFE`, `01:DD02`, `01:DDE7` |
| Item direct page | +$18 | 1 | Cached runtime byte from $7F:8238. | `01:DCDD`, `01:DCE1` |
| Item direct page | +$1A | 2 | Saved placement Y. The ordinary camera target uses Y plus eight and patch rows use Y and Y plus sixteen. | `01:DCF3`, `01:DDA7`, `01:DDFC`, `01:DE06`, `01:DEA1`, `01:DF42`, `01:DFF7` |
| Item direct page | +$1C | 2 | Player vertical speed saved after player preparation and restored on both closing paths before the extra wait. | `01:DD28`, `01:DE56` |
| Item direct page | +$20 | 2 | Short contact descriptor address in DBR $06. Both this and the player descriptor must be nonzero. | `01:DCF8`, `04:CC5D`, `04:CC95` |
| Item direct page | +$22 | 4 | Ordinary snapshot of two integer coordinate words. The restricted dispatch enters after these stores. | `80:DAF4`, `80:DAF8`, `80:DAD0` |
| Item direct page | +$27 | 2 | Scratch word for scaling, then indirect data pointer. Closing strides by six per stage. Opening strides by twelve per parameter. Two increments advance to each following word. | `01:DE88`, `01:DE91`, `01:DE93`, `01:DEC1`, `01:DF32`, `01:DF34`, `01:DFE7` |
| Low RAM mirror | $0000 | 2 | World X argument for a map update. | `01:DE9E`, `01:DF3F`, `01:DFF4`, `00:BB7C` |
| Low RAM mirror | $0002 | 2 | World Y argument shared by the map and refresh calls. | `01:DEA3`, `01:DF44`, `01:DFF9`, `00:BB93` |
| Low RAM mirror | $0008 | 2 | Requested map word consumed with D zero. | `01:DE95`, `01:DF36`, `01:DFEB`, `04:BECF` |
| Low RAM mirror | $09DF | 3 | Player Y with an eight-bit fraction in the lowest byte. Movement is Y minus the signed Q8 velocity. | `01:DDD3`, `02:D815`, `02:D81A`, `02:D826`, `02:D82E` |
| Low RAM mirror | $09E6 | 1 | Player flag byte. Contact sets bit zero. | `01:DD34` |
| Low RAM mirror | $09F4 | 2 | Signed player Y velocity. Normal $FF40 moves down by 0.75 pixel per integration. Special $00C0 moves up by 0.75 pixel. | `01:DD25`, `01:DDA4`, `01:DDC0`, `02:D818`, `01:DE58` |
| Low RAM mirror | $0A03 | 1 | Player flag byte. Stage $0D waits specifically for bit 2 after the six pool gates are clear. | `01:DE6E`, `01:DE71` |
| Low RAM mirror | $0A08 | 1 | Nonzero requests an additional check at $0A43 before contact. | `01:DD07`, `01:DD0A` |
| Low RAM mirror | $0A43 | 1 | Zero denies a test when $0A08 is nonzero. | `01:DD0C`, `01:DD0F` |
| Low RAM mirror | $1E60 | 2 | Current camera Y. Equality with the first target ends the movement state. There is no timeout here. | `01:DDDB`, `01:DDDE` |
| Low RAM mirror | $1E78 | 2 | First Y bound and exact comparison target. | `01:DDAD`, `01:DDC6`, `01:DDDE` |
| Low RAM mirror | $1E7E | 2 | Second Y bound forced equal to the first. | `01:DDB0`, `01:DDC9` |
| Low RAM mirror | $1F25 | 6 | Six individual bytes written to one and later zero. The fourth is sampled after every item slot and can change the remaining scan mid-pass. | `01:DD37`, `01:DD3A`, `01:DD3D`, `01:DD40`, `01:DD43`, `01:DD46`, `80:DAAF`, `80:DADD`, `01:DE42`, `01:DE51` |
| Low RAM mirror | $1FAE | 1 | Stage ID controls patch count, direction, target and retirement independently of the parameter. | `01:DD61`, `01:DD84`, `01:DDF1`, `01:DE2B`, `01:DE5D`, `01:DE81`, `01:DFD7` |
| ROM data bank $06 | $D515 | 4 | Zero center offsets and half extents 12 and 13 for contact with the player's current descriptor. | `01:DCF5`, `04:CC9C`, `04:CCA7` |
| ROM data bank $06 | $D51F | 6 | Three closing map words for stage one, $0380, $0381 and $0382. The same word serves both rows of each column. | `01:DE8E`, `01:DE93`, `01:DECD`, `01:DEFD` |
| ROM data bank $06 | $D567 | 6 | Three closing map words for stage $0D, one through three in order, applied to one row. | `01:DFE4`, `01:DFE9`, `01:E00D`, `01:E027` |
| ROM data bank $06 | $D573 | 12 | Opening record zero contains $021B, $021B, $0139 twice in row order. It is applied both on contact and on the first animation marker. | `01:DD68`, `01:DD98`, `01:DF2F`, `01:DF34`, `01:DF83`, `01:DFBC` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F4A7` | `E6 F4` | `80` | `80:F4E6` | `80:DB04` | Type zero ID six indexes bank $80 table $F49B at byte offset $0C. |
| `01:DCCD` | `D9 DC` | `01` | `01:DCD9` | `01:DCC9` | State zero caches the anchor and initializes the first sequence. |
| `01:DCCF` | `07 DD` | `01` | `01:DD07` | `01:DCC9` | State two waits for player contact. |
| `01:DCD1` | `84 DD` | `01` | `01:DD84` | `01:DCC9` | State four selects the upward or downward branch. |
| `01:DCD3` | `CF DD` | `01` | `01:DDCF` | `01:DCC9` | State six moves the player and waits for camera equality. |
| `01:DCD5` | `1E DE` | `01` | `01:DE1E` | `01:DCC9` | State eight restores the map and shared state. |
| `01:DCD7` | `6E DE` | `01` | `01:DE6E` | `01:DCC9` | State $0A waits on the player flag after stage $0D restoration. |
| `01:DCF6` | `15 D5` | `06` | `06:D515` | `01:DCF5` | Contact descriptor word stored at +$20. The overlap helper reads this through DBR $06. |
| `80:F4E7` | `C7 DC 01` | encoded | `01:DCC7` | `80:F4E6` | Enter the six-way controller in bank $01 with the slot still in D. |
| `01:DD03` | `67 B9 04` | encoded | `04:B967` | `01:DD02` | Initialize sequence two once. The contact wait below does not step it. |
| `01:DD17` | `5C CC 04` | encoded | `04:CC5C` | `01:DD16` | Test this slot against the player at $09D8. |
| `01:DD20` | `E8 D0 04` | encoded | `04:D0E8` | `01:DD1F` | Enter the shared player preparation path before taking the velocity snapshot. |
| `01:DD2D` | `D0 B6 04` | encoded | `04:B6D0` | `01:DD2C` | Refresh the player palette with both registers wide. |
| `01:DD4A` | `94 D3 04` | encoded | `04:D394` | `01:DD49` | Clear the fifteen enemy slot headers and associated status words. |
| `01:DD4E` | `A3 D4 04` | encoded | `04:D4A3` | `01:DD4D` | Clear eight enemy projectile headers and flags. |
| `01:DD52` | `87 D4 04` | encoded | `04:D487` | `01:DD51` | Clear all sixteen item headers, including this one. The anchor and contact descriptor survive. |
| `01:DD56` | `C9 D4 04` | encoded | `04:D4C9` | `01:DD55` | Run the additional selective reset, including the nine $10D8 records. |
| `01:DD69` | `1E DF` | `01` | `01:DF1E` | `01:DD68` | Apply the first map change. |
| `01:DD6C` | `36 D6 02` | encoded | `02:D636` | `01:DD6B` | Refresh visibility without advancing the sequence. |
| `01:DD74` | `6D 85 00` | encoded | `00:856D` | `01:DD73` | Send the first driver command. |
| `01:DD7A` | `6D 85 00` | encoded | `00:856D` | `01:DD79` | Send the second driver command. |
| `01:DD80` | `2B 80 01` | encoded | `01:802B` | `01:DD7F` | Issue the common transition request and return. |
| `01:DD8C` | `4A B9 04` | encoded | `04:B94A` | `01:DD8B` | Advance first, then check +$0F in this same update. |
| `01:DD94` | `36 D6 02` | encoded | `02:D636` | `01:DD93` | Refresh until the marker is present. |
| `01:DD99` | `1E DF` | `01` | `01:DF1E` | `01:DD98` | Change the map a second time before the move. |
| `01:DDD5` | `12 D8 02` | encoded | `02:D812` | `01:DDD4` | Integrate the player's Y displacement. |
| `01:DDE8` | `67 B9 04` | encoded | `04:B967` | `01:DDE7` | Start sequence three. |
| `01:DE13` | `2B 80 01` | encoded | `01:802B` | `01:DE12` | Dispatch request $37 only for a negative parameter. |
| `01:DE1A` | `2B 80 01` | encoded | `01:802B` | `01:DE19` | Dispatch request $36. |
| `01:DE1F` | `4A B9 04` | encoded | `04:B94A` | `01:DE1E` | Step the current sequence. |
| `01:DE27` | `36 D6 02` | encoded | `02:D636` | `01:DE26` | Refresh only while the marker is absent. |
| `01:DE33` | `7F DE` | `01` | `01:DE7F` | `01:DE32` | Apply the stage-indexed map changes. |
| `01:DE38` | `D5 DF` | `01` | `01:DFD5` | `01:DE37` | Stage $0D uses the alternate restoration path. |
| `01:DE3B` | `30 D1 04` | encoded | `04:D130` | `01:DE3A` | Reconfigure the player before unlocking the pools. |
| `01:DE3F` | `CA D1 04` | encoded | `04:D1CA` | `01:DE3E` | Run the second release service. |
| `01:DE65` | `28 D9 02` | encoded | `02:D928` | `01:DE64` | Otherwise clear the slot header and flag words. |
| `01:DE77` | `EF D1 04` | encoded | `04:D1EF` | `01:DE76` | Invoke the deferred player service. |
| `01:DE7B` | `28 D9 02` | encoded | `02:D928` | `01:DE7A` | Clear the event slot only after the extra gate. |
| `80:DAAD` | `F0 DA` | `80` | `80:DAF0` | `80:DAAC` | Save both position snapshots before calling the controller. |
| `80:DAD1` | `FA DA` | `80` | `80:DAFA` | `80:DAD0` | Bypass the snapshots and enter the common dispatch. |
| `80:DADA` | `11 D6 02` | encoded | `02:D611` | `80:DAD9` | Refresh the restricted display path. |
| `01:DEA7` | `C0 BE 04` | encoded | `04:BEC0` | `01:DEA6` | Write the map word. |
| `01:DEAB` | `6C BB 00` | encoded | `00:BB6C` | `01:DEAA` | Offer that coordinate to the refresh service. |
| `01:DF18` | `6C BB 00` | encoded | `00:BB6C` | `01:DF17` | Refresh the sixth coordinate. |
| `01:DF48` | `C0 BE 04` | encoded | `04:BEC0` | `01:DF47` | Write with the saved Y in $0002. |
| `01:DF4C` | `6C BB 00` | encoded | `00:BB6C` | `01:DF4B` | Follow each map write with the same refresh service. |
| `01:DFCF` | `6C BB 00` | encoded | `00:BB6C` | `01:DFCE` | Final refresh after the sixth map write. |
| `01:DFFD` | `C0 BE 04` | encoded | `04:BEC0` | `01:DFFC` | Write the left cell. |
| `01:E001` | `6C BB 00` | encoded | `00:BB6C` | `01:E000` | Refresh the left coordinate. |
| `01:E031` | `6C BB 00` | encoded | `00:BB6C` | `01:E030` | No second row follows. |
| `04:BEC1` | `C4 BE` | `04` | `04:BEC4` | `04:BEC0` | Long-to-near wrapper. |
| `04:BECD` | `2F BF` | `04` | `04:BF2F` | `04:BECC` | Derive an even runtime map offset. |
| `00:BB6D` | `70 BB` | `00` | `00:BB70` | `00:BB6C` | Call the refresh worker after the WRAM write has already taken effect. |
| `00:BB7A` | `9E BC` | `00` | `00:BC9E` | `00:BB79` | Prepare the coordinate data before the tests. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DAF0

Cache the normal coordinates and dispatch under the item program bank.

```asm
; Source    M   X   Instruction       Interpretation
80:DAF0   8   8   REP #$20
80:DAF2  16   8   LDA $05
80:DAF4  16   8   STA $22           ; Snapshot the X word only on the normal call.
80:DAF6  16   8   LDA $08
80:DAF8  16   8   STA $24           ; Save the Y word at +$24.
80:DAFA  16   8   SEP #$20          ; The restricted scan joins here and leaves both snapshots unchanged.
80:DAFC   8   8   LDA #$80
80:DAFE   8   8   TRB $0E           ; Clear bit 7 before calling this controller.
80:DB00   8   8   LDA $0A
80:DB02   8   8   ASL A             ; Scale the family-local selector by two as a byte.
80:DB03   8   8   TAX
80:DB04   8   8   JMP ($F49B,X)     ; Program bank $80 supplies the indexed word and its target.
```

### 80:F4E6

Short bridge for type zero ID $06.

```asm
; Source    M   X   Instruction       Interpretation
80:F4E6   8   8   JSL $01DCC7       ; Enter the six-way controller in bank $01 with the slot still in D.
80:F4EA   8   8   RTS               ; Return to the scanner after the long return at $01:DCCC.
```

### 01:DCC7

Use the state directly as a byte offset.

```asm
; Source    M   X   Instruction       Interpretation
01:DCC7   8   8   LDX $01           ; No selector bounds check or doubling here.
01:DCC9   8   8   JSR ($DCCD,X)     ; A local handler returns by RTS to the common RTL.
01:DCCC   8   8   RTL
```

### 01:DCD9

Set up an contact trigger at the placed Y coordinate.

```asm
; Source    M   X   Instruction       Interpretation
01:DCD9   8   8   LDA #$02
01:DCDB   8   8   STA $01           ; Schedule contact testing on the next dispatch.
01:DCDD   8   8   LDA $7F8238       ; Read the runtime entry at resource index $38.
01:DCE1   8   8   STA $18
01:DCE3   8   8   LDA $7F8338
01:DCE7   8   8   ORA #$20          ; Force attribute bit 5 alongside the paired runtime flags.
01:DCE9   8   8   STA $11
01:DCEB   8   8   LDA #$04
01:DCED   8   8   STA $12           ; Write four to the companion attribute byte.
01:DCEF   8   8   REP #$20
01:DCF1  16   8   LDA $08
01:DCF3  16   8   STA $1A           ; Keep the initial world Y even when the controller later changes +$08.
01:DCF5  16   8   LDA #$D515
01:DCF8  16   8   STA $20           ; Keep a 16-bit contact descriptor address.
01:DCFA  16   8   SEP #$20
01:DCFC   8   8   LDA #$1B
01:DCFE   8   8   STA $16           ; Select group $1B.
01:DD00   8   8   LDA #$02
01:DD02   8   8   JSL $04B967       ; Initialize sequence two once. The contact wait below does not step it.
01:DD06   8   8   RTS
```

### 01:DD07

Reject the player-state exception before testing contact.

```asm
; Source    M   X   Instruction       Interpretation
01:DD07   8   8   LDA $0A08
01:DD0A   8   8   BEQ $01:DD11      ; Zero at $0A08 is sufficient for the overlap call.
01:DD0C   8   8   LDA $0A43
01:DD0F   8   8   BEQ $01:DD1E      ; Nonzero at $0A08 with zero at $0A43 skips the trigger.
01:DD11   8   8   REP #$10
01:DD13   8  16   LDX #$09D8        ; Use 16-bit X for the player direct page.
01:DD16   8  16   JSL $04CC5C       ; Test this slot against the player at $09D8.
01:DD1A   8  16   SEP #$10
01:DD1C   8   8   BCS $01:DD1F      ; Only carry set enters the transition.
01:DD1E   8   8   RTS
```

### 01:DD1F

Seize the transition and choose the first visible branch.

```asm
; Source    M   X   Instruction       Interpretation
01:DD1F   8   8   JSL $04D0E8       ; Enter the shared player preparation path before taking the velocity snapshot.
01:DD23   8   8   REP #$20
01:DD25  16   8   LDA $09F4
01:DD28  16   8   STA $1C           ; Store the player vertical velocity word.
01:DD2A  16   8   REP #$30
01:DD2C  16  16   JSL $04B6D0       ; Refresh the player palette with both registers wide.
01:DD30  16  16   SEP #$30
01:DD32   8   8   LDA #$01
01:DD34   8   8   TSB $09E6         ; Set player +$0E bit zero without clobbering the other bits.
01:DD37   8   8   STA $1F25         ; Write one to six consecutive global gates through $1F2A.
01:DD3A   8   8   STA $1F26
01:DD3D   8   8   STA $1F27
01:DD40   8   8   STA $1F28         ; Restrict this controller's own scan.
01:DD43   8   8   STA $1F29
01:DD46   8   8   STA $1F2A
01:DD49   8   8   JSL $04D394       ; Clear the fifteen enemy slot headers and associated status words.
01:DD4D   8   8   JSL $04D4A3       ; Clear eight enemy projectile headers and flags.
01:DD51   8   8   JSL $04D487       ; Clear all sixteen item headers, including this one. The anchor and contact descriptor survive.
01:DD55   8   8   JSL $04D4C9       ; Run the additional selective reset, including the nine $10D8 records.
01:DD59   8   8   LDA #$FF
01:DD5B   8   8   STA $00           ; Negative activation ensures execution on the restricted pass.
01:DD5D   8   8   LDA #$04
01:DD5F   8   8   STA $01           ; Arm the opening test.
01:DD61   8   8   LDA $1FAE
01:DD64   8   8   CMP #$0D
01:DD66   8   8   BEQ $01:DD6F      ; Stage $0D skips both the initial patch and the visibility call.
01:DD68   8   8   JSR $DF1E         ; Apply the first map change.
01:DD6B   8   8   JSL $02D636       ; Refresh visibility without advancing the sequence.
01:DD6F   8   8   LDY #$01
01:DD71   8   8   LDA #$F6
01:DD73   8   8   JSL $00856D       ; Send the first driver command.
01:DD77   8   8   LDA #$F1
01:DD79   8   8   JSL $00856D       ; Send the second driver command.
01:DD7D   8   8   LDA #$36
01:DD7F   8   8   JSL $01802B       ; Issue the common transition request and return.
01:DD83   8   8   RTS
```

### 01:DD84

Await the opening marker on stages other than $0D.

```asm
; Source    M   X   Instruction       Interpretation
01:DD84   8   8   LDA $1FAE
01:DD87   8   8   CMP #$0D
01:DD89   8   8   BEQ $01:DDB7      ; Stage $0D bypasses this animation gate.
01:DD8B   8   8   JSL $04B94A       ; Advance first, then check +$0F in this same update.
01:DD8F   8   8   LDA $0F
01:DD91   8   8   BMI $01:DD98      ; Bit 7 set skips the visibility refresh.
01:DD93   8   8   JSL $02D636       ; Refresh until the marker is present.
01:DD97   8   8   RTS
```

### 01:DD98

Start downward travel.

```asm
; Source    M   X   Instruction       Interpretation
01:DD98   8   8   JSR $DF1E         ; Change the map a second time before the move.
01:DD9B   8   8   LDA #$06
01:DD9D   8   8   STA $01           ; Select state six.
01:DD9F   8   8   REP #$20
01:DDA1  16   8   LDA #$FF40
01:DDA4  16   8   STA $09F4         ; Set player Y velocity to -$00C0 in Q8 units. The integrator subtracts it.
01:DDA7  16   8   LDA $1A
01:DDA9  16   8   CLC
01:DDAA  16   8   ADC #$0008        ; Add eight pixels to the saved Y.
01:DDAD  16   8   STA $1E78         ; Write the same camera Y target to both limits.
01:DDB0  16   8   STA $1E7E
01:DDB3  16   8   SEP #$20
01:DDB5   8   8   BRA $01:DDCE      ; Defer the first integration until state six.
```

### 01:DDB7

Stage $0D starts upward travel.

```asm
; Source    M   X   Instruction       Interpretation
01:DDB7   8   8   LDA #$06
01:DDB9   8   8   STA $01           ; Enter the same motion state immediately.
01:DDBB   8   8   REP #$20
01:DDBD  16   8   LDA #$00C0
01:DDC0  16   8   STA $09F4         ; Use +$00C0 for the opposite vertical direction.
01:DDC3  16   8   LDA #$0A00
01:DDC6  16   8   STA $1E78         ; Both limits become the fixed coordinate $0A00.
01:DDC9  16   8   STA $1E7E
01:DDCC  16   8   SEP #$20
01:DDCE   8   8   RTS
```

### 01:DDCF

Move first, then compare the exact camera Y coordinate.

```asm
; Source    M   X   Instruction       Interpretation
01:DDCF   8   8   PHD
01:DDD0   8   8   PEA $09D8
01:DDD3   8   8   PLD               ; Switch D to the player for just one call.
01:DDD4   8   8   JSL $02D812       ; Integrate the player's Y displacement.
01:DDD8   8   8   PLD               ; Restore the event slot before reading its saved position.
01:DDD9   8   8   REP #$20
01:DDDB  16   8   LDA $1E60
01:DDDE  16   8   CMP $1E78         ; Compare whole coordinates. A crossing alone does not satisfy this test.
01:DDE1  16   8   SEP #$20
01:DDE3   8   8   BNE $01:DE16      ; Unequal skips all sequence changes.
01:DDE5   8   8   LDA #$03
01:DDE7   8   8   JSL $04B967       ; Start sequence three.
01:DDEB   8   8   LDA #$08
01:DDED   8   8   STA $01           ; Arm the closing wait.
01:DDEF   8   8   REP #$20
01:DDF1  16   8   LDA $1FAE
01:DDF4  16   8   AND #$00FF        ; Narrow the stage word to its low byte.
01:DDF7  16   8   CMP #$000D
01:DDFA  16   8   BEQ $01:DE06      ; The special branch keeps the original Y.
01:DDFC  16   8   LDA $1A
01:DDFE  16   8   CLC
01:DDFF  16   8   ADC #$0010        ; Add sixteen to the original event Y on the normal path.
01:DE02  16   8   STA $08
01:DE04  16   8   BRA $01:DE0A      ; Keep the 16-bit accumulator until the join.
```

### 01:DE06

Restore the placed Y on stage $0D.

```asm
; Source    M   X   Instruction       Interpretation
01:DE06  16   8   LDA $1A
01:DE08  16   8   STA $08           ; The upward path does not apply the sixteen-pixel shift.
```

### 01:DE0A

Select a request from the sign of the original parameter.

```asm
; Source    M   X   Instruction       Interpretation
01:DE0A  16   8   SEP #$20
01:DE0C   8   8   LDA $0B
01:DE0E   8   8   BPL $01:DE17      ; A clear top bit selects the alternative at $01:DE17.
01:DE10   8   8   LDA #$37
01:DE12   8   8   JSL $01802B       ; Dispatch request $37 only for a negative parameter.
01:DE16   8   8   RTS               ; Also serves as the return when the target comparison failed.
```

### 01:DE17

Handle a nonnegative parameter.

```asm
; Source    M   X   Instruction       Interpretation
01:DE17   8   8   LDA #$36
01:DE19   8   8   JSL $01802B       ; Dispatch request $36.
01:DE1D   8   8   RTS
```

### 01:DE1E

Wait for the closing marker.

```asm
; Source    M   X   Instruction       Interpretation
01:DE1E   8   8   JSL $04B94A       ; Step the current sequence.
01:DE22   8   8   LDA $0F
01:DE24   8   8   BMI $01:DE2B      ; Branch on the new sign bit before calling the visibility service.
01:DE26   8   8   JSL $02D636       ; Refresh only while the marker is absent.
01:DE2A   8   8   RTS
```

### 01:DE2B

Select the normal restoration path.

```asm
; Source    M   X   Instruction       Interpretation
01:DE2B   8   8   LDA $1FAE
01:DE2E   8   8   CMP #$0D
01:DE30   8   8   BEQ $01:DE37      ; Stage $0D uses a separate patch sequence.
01:DE32   8   8   JSR $DE7F         ; Apply the stage-indexed map changes.
01:DE35   8   8   BRA $01:DE3A
```

### 01:DE37

Restore player motion and release the global gates.

```asm
; Source    M   X   Instruction       Interpretation
01:DE37   8   8   JSR $DFD5         ; Stage $0D uses the alternate restoration path.
01:DE3A   8   8   JSL $04D130       ; Reconfigure the player before unlocking the pools.
01:DE3E   8   8   JSL $04D1CA       ; Run the second release service.
01:DE42   8   8   STZ $1F25         ; Clear six consecutive gate bytes without restoring their old values.
01:DE45   8   8   STZ $1F26
01:DE48   8   8   STZ $1F27
01:DE4B   8   8   STZ $1F28         ; Re-enable ordinary family-zero scans.
01:DE4E   8   8   STZ $1F29
01:DE51   8   8   STZ $1F2A
01:DE54   8   8   REP #$20
01:DE56  16   8   LDA $1C
01:DE58  16   8   STA $09F4         ; Restore the entire saved vertical speed.
01:DE5B  16   8   SEP #$20
01:DE5D   8   8   LDA $1FAE
01:DE60   8   8   CMP #$0D
01:DE62   8   8   BEQ $01:DE69      ; Stage $0D retains the slot.
01:DE64   8   8   JSL $02D928       ; Otherwise clear the slot header and flag words.
01:DE68   8   8   RTS
```

### 01:DE69

Set the extra wait for stage $0D.

```asm
; Source    M   X   Instruction       Interpretation
01:DE69   8   8   LDA #$0A
01:DE6B   8   8   STA $01           ; Arm state $0A after the shared gates are already clear.
01:DE6D   8   8   RTS
```

### 01:DE6E

Check player contact bit 2.

```asm
; Source    M   X   Instruction       Interpretation
01:DE6E   8   8   LDA $0A03
01:DE71   8   8   BIT #$04
01:DE73   8   8   BNE $01:DE76      ; Keep waiting until $0A03 has bit 2 set.
01:DE75   8   8   RTS
```

### 01:DE76

Finish the special branch.

```asm
; Source    M   X   Instruction       Interpretation
01:DE76   8   8   JSL $04D1EF       ; Invoke the deferred player service.
01:DE7A   8   8   JSL $02D928       ; Clear the event slot only after the extra gate.
01:DE7E   8   8   RTS
```

### 80:DAA0

Normal scan of sixteen $30-byte items.

```asm
; Source    M   X   Instruction       Interpretation
80:DAA0   8   8   REP #$20
80:DAA2  16   8   LDA #$1518        ; Begin at $1518.
80:DAA5  16   8   TCD
80:DAA6  16   8   SEP #$30          ; Both operand classes are byte wide for the item dispatch.
80:DAA8   8   8   LDA $00
80:DAAA   8   8   BEQ $80:DAAF
80:DAAC   8   8   JSR $DAF0         ; Save both position snapshots before calling the controller.
80:DAAF   8   8   LDA $1F28
80:DAB2   8   8   BNE $80:DADD      ; A gate set inside this call switches to restricted progression immediately.
80:DAB4   8   8   REP #$21
80:DAB6  16   8   TDC
80:DAB7  16   8   ADC #$0030        ; Move to the next slot without revisiting the current one.
80:DABA  16   8   CMP #$1818        ; End at exclusive $1818.
80:DABD  16   8   BCC $80:DAA5
80:DABF  16   8   SEP #$30
80:DAC1   8   8   RTS
```

### 80:DAC2

Restricted item scan.

```asm
; Source    M   X   Instruction       Interpretation
80:DAC2   8   8   REP #$20
80:DAC4  16   8   LDA #$1518
80:DAC7  16   8   TCD
80:DAC8  16   8   SEP #$30
80:DACA   8   8   LDA $00
80:DACC   8   8   BEQ $80:DADD
80:DACE   8   8   BPL $80:DAD5      ; Positive activity never reaches this controller here.
80:DAD0   8   8   JSR $DAFA         ; Bypass the snapshots and enter the common dispatch.
80:DAD3   8   8   BRA $80:DADD
```

### 80:DAD5

Check the restricted draw flag and sample the gate again.

```asm
; Source    M   X   Instruction       Interpretation
80:DAD5   8   8   LDA $0E
80:DAD7   8   8   BPL $80:DADD      ; A positive item with clear visibility receives no call.
80:DAD9   8   8   JSL $02D611       ; Refresh the restricted display path.
80:DADD   8   8   LDA $1F28
80:DAE0   8   8   BEQ $80:DAAF      ; The release in state eight switches back to ordinary progression here.
80:DAE2   8   8   REP #$21
80:DAE4  16   8   TDC
80:DAE5  16   8   ADC #$0030
80:DAE8  16   8   CMP #$1818
80:DAEB  16   8   BCC $80:DAC7
80:DAED  16   8   SEP #$30
80:DAEF   8   8   RTS
```

### 04:D487

Clear the item pool, including this trigger.

```asm
; Source    M   X   Instruction       Interpretation
04:D487   8   8   REP #$30
04:D489  16  16   LDX #$1518        ; First of sixteen item slots.
04:D48C  16  16   STZ $0000,X       ; Erase activity and state together.
04:D48F  16  16   STZ $0002,X       ; Erase the next two bytes.
04:D492  16  16   STZ $000E,X       ; Erase the visibility and sequence flags, preserving the countdown and cursor.
04:D495  16  16   TXA
04:D496  16  16   CLC
04:D497  16  16   ADC #$0030        ; Advance by one $30-byte record.
04:D49A  16  16   TAX
04:D49B  16  16   CMP #$1818        ; No effect slots are included.
04:D49E  16  16   BCC $04:D48C
04:D4A0  16  16   SEP #$30
04:D4A2   8   8   RTL
```

### 02:D812

Integrate the low word of player Y and the positive-speed borrow.

```asm
; Source    M   X   Instruction       Interpretation
02:D812   8   8   PHP
02:D813   8   8   REP #$20
02:D815  16   8   LDA $07           ; The fraction precedes the integer Y word.
02:D817  16   8   SEC
02:D818  16   8   SBC $1C           ; Subtract the signed Q8 velocity from the fraction and low Y.
02:D81A  16   8   STA $07
02:D81C  16   8   SEP #$20
02:D81E   8   8   BIT $1D
02:D820   8   8   BMI $02:D82A      ; Negative speed uses $FF as the extension instead.
02:D822   8   8   LDA $09
02:D824   8   8   SBC #$00          ; Propagate the borrow into the top byte.
02:D826   8   8   STA $09
02:D828   8   8   PLP
```

### 02:D829

Return after restoring status.

```asm
; Source    M   X   Instruction       Interpretation
02:D829   8   8   RTL               ; Long return on the nonnegative path.
```

### 02:D82A

Sign extend a negative velocity.

```asm
; Source    M   X   Instruction       Interpretation
02:D82A   8   8   LDA $09
02:D82C   8   8   SBC #$FF          ; Subtract $FF and the outstanding borrow.
02:D82E   8   8   STA $09
02:D830   8   8   PLP
```

### 02:D831

Return after restoring status.

```asm
; Source    M   X   Instruction       Interpretation
02:D831   8   8   RTL               ; Long return on the negative path.
```

### 01:DE7F

Select three stage words and repeat each across the two rows of its own column.

```asm
; Source    M   X   Instruction       Interpretation
01:DE7F   8   8   REP #$20
01:DE81  16   8   LDA $1FAE
01:DE84  16   8   AND #$00FF        ; Mask off the adjacent global byte.
01:DE87  16   8   ASL A
01:DE88  16   8   STA $27
01:DE8A  16   8   ASL A
01:DE8B  16   8   ADC $27           ; Add twice the stage to four times the stage. The shifts on this bounded value leave carry clear.
01:DE8D  16   8   CLC
01:DE8E  16   8   ADC #$D519        ; Form $D519 + 6 * stage with the data bank inherited from the caller.
01:DE91  16   8   STA $27
01:DE93  16   8   LDA ($27)         ; Read the left word.
01:DE95  16   8   STA $0008
01:DE98  16   8   LDA $05
01:DE9A  16   8   SEC
01:DE9B  16   8   SBC #$0010        ; World X minus sixteen.
01:DE9E  16   8   STA $0000
01:DEA1  16   8   LDA $1A
01:DEA3  16   8   STA $0002         ; Use saved Y, independently of the display Y adjustment.
01:DEA6  16   8   JSL $04BEC0       ; Write the map word.
01:DEAA  16   8   JSL $00BB6C       ; Offer that coordinate to the refresh service.
01:DEAE  16   8   LDA $1A
01:DEB0  16   8   CLC
01:DEB1  16   8   ADC #$0010        ; Repeat the word sixteen pixels lower.
01:DEB4  16   8   STA $0002
01:DEB7  16   8   JSL $04BEC0
01:DEBB  16   8   JSL $00BB6C
01:DEBF  16   8   INC $27
01:DEC1  16   8   INC $27           ; Second increment advances the pointer one word.
01:DEC3  16   8   LDA $05
01:DEC5  16   8   STA $0000
01:DEC8  16   8   LDA $1A
01:DECA  16   8   STA $0002
01:DECD  16   8   LDA ($27)         ; Read the middle word for X.
01:DECF  16   8   STA $0008
01:DED2  16   8   JSL $04BEC0
01:DED6  16   8   JSL $00BB6C
01:DEDA  16   8   LDA $1A
01:DEDC  16   8   CLC
01:DEDD  16   8   ADC #$0010        ; Repeat at saved Y plus sixteen.
01:DEE0  16   8   STA $0002
01:DEE3  16   8   JSL $04BEC0
01:DEE7  16   8   JSL $00BB6C
01:DEEB  16   8   INC $27
01:DEED  16   8   INC $27           ; Advance one more word.
01:DEEF  16   8   LDA $05
01:DEF1  16   8   CLC
01:DEF2  16   8   ADC #$0010        ; Last column is X plus sixteen.
01:DEF5  16   8   STA $0000
01:DEF8  16   8   LDA $1A
01:DEFA  16   8   STA $0002
01:DEFD  16   8   LDA ($27)         ; Read the right word.
01:DEFF  16   8   STA $0008
01:DF02  16   8   JSL $04BEC0
01:DF06  16   8   JSL $00BB6C
01:DF0A  16   8   LDA $1A
01:DF0C  16   8   CLC
01:DF0D  16   8   ADC #$0010        ; Last write at saved Y plus sixteen.
01:DF10  16   8   STA $0002
01:DF13  16   8   JSL $04BEC0
01:DF17  16   8   JSL $00BB6C       ; Refresh the sixth coordinate.
01:DF1B  16   8   SEP #$20
01:DF1D   8   8   RTS
```

### 01:DF1E

Select six independent words for the two opening calls.

```asm
; Source    M   X   Instruction       Interpretation
01:DF1E   8   8   REP #$20
01:DF20  16   8   LDA $0B
01:DF22  16   8   AND #$003F        ; Only the six low bits of the parameter select a record.
01:DF25  16   8   ASL A
01:DF26  16   8   ASL A
01:DF27  16   8   STA $0000
01:DF2A  16   8   ASL A
01:DF2B  16   8   ADC $0000         ; Form twelve times the index. The masked shifts leave carry clear.
01:DF2E  16   8   CLC
01:DF2F  16   8   ADC #$D573        ; Add the table base without embedding a bank byte.
01:DF32  16   8   STA $27
01:DF34  16   8   LDA ($27)         ; Read the top left word.
01:DF36  16   8   STA $0008
01:DF39  16   8   LDA $05
01:DF3B  16   8   SEC
01:DF3C  16   8   SBC #$0010        ; X minus sixteen.
01:DF3F  16   8   STA $0000
01:DF42  16   8   LDA $1A
01:DF44  16   8   STA $0002
01:DF47  16   8   JSL $04BEC0       ; Write with the saved Y in $0002.
01:DF4B  16   8   JSL $00BB6C       ; Follow each map write with the same refresh service.
01:DF4F  16   8   INC $27
01:DF51  16   8   INC $27
01:DF53  16   8   LDA ($27)         ; Top center word.
01:DF55  16   8   STA $0008
01:DF58  16   8   LDA $05
01:DF5A  16   8   STA $0000
01:DF5D  16   8   JSL $04BEC0
01:DF61  16   8   JSL $00BB6C
01:DF65  16   8   INC $27
01:DF67  16   8   INC $27
01:DF69  16   8   LDA ($27)         ; Top right word.
01:DF6B  16   8   STA $0008
01:DF6E  16   8   LDA $05
01:DF70  16   8   CLC
01:DF71  16   8   ADC #$0010
01:DF74  16   8   STA $0000
01:DF77  16   8   JSL $04BEC0
01:DF7B  16   8   JSL $00BB6C
01:DF7F  16   8   INC $27
01:DF81  16   8   INC $27
01:DF83  16   8   LDA ($27)         ; Lower left word.
01:DF85  16   8   STA $0008
01:DF88  16   8   LDA $05
01:DF8A  16   8   SEC
01:DF8B  16   8   SBC #$0010
01:DF8E  16   8   STA $0000
01:DF91  16   8   LDA $1A
01:DF93  16   8   CLC
01:DF94  16   8   ADC #$0010        ; Move down by sixteen pixels.
01:DF97  16   8   STA $0002
01:DF9A  16   8   JSL $04BEC0
01:DF9E  16   8   JSL $00BB6C
01:DFA2  16   8   INC $27
01:DFA4  16   8   INC $27
01:DFA6  16   8   LDA ($27)         ; Lower center word.
01:DFA8  16   8   STA $0008
01:DFAB  16   8   LDA $05
01:DFAD  16   8   STA $0000
01:DFB0  16   8   JSL $04BEC0
01:DFB4  16   8   JSL $00BB6C
01:DFB8  16   8   INC $27
01:DFBA  16   8   INC $27
01:DFBC  16   8   LDA ($27)         ; Lower right word.
01:DFBE  16   8   STA $0008
01:DFC1  16   8   LDA $05
01:DFC3  16   8   CLC
01:DFC4  16   8   ADC #$0010
01:DFC7  16   8   STA $0000
01:DFCA  16   8   JSL $04BEC0
01:DFCE  16   8   JSL $00BB6C       ; Final refresh after the sixth map write.
01:DFD2  16   8   SEP #$20
01:DFD4   8   8   RTS
```

### 01:DFD5

Apply only one row on stage $0D.

```asm
; Source    M   X   Instruction       Interpretation
01:DFD5   8   8   REP #$20
01:DFD7  16   8   LDA $1FAE
01:DFDA  16   8   AND #$00FF
01:DFDD  16   8   ASL A
01:DFDE  16   8   STA $27
01:DFE0  16   8   ASL A
01:DFE1  16   8   ADC $27           ; Scale the stage by six again.
01:DFE3  16   8   CLC
01:DFE4  16   8   ADC #$D519        ; Same table base as the ordinary closing routine.
01:DFE7  16   8   STA $27
01:DFE9  16   8   LDA ($27)         ; Left word.
01:DFEB  16   8   STA $0008
01:DFEE  16   8   LDA $05
01:DFF0  16   8   SEC
01:DFF1  16   8   SBC #$0010
01:DFF4  16   8   STA $0000
01:DFF7  16   8   LDA $1A
01:DFF9  16   8   STA $0002         ; Preserve the saved Y for all three writes.
01:DFFC  16   8   JSL $04BEC0       ; Write the left cell.
01:E000  16   8   JSL $00BB6C       ; Refresh the left coordinate.
01:E004  16   8   INC $27
01:E006  16   8   INC $27
01:E008  16   8   LDA $05
01:E00A  16   8   STA $0000
01:E00D  16   8   LDA ($27)         ; Center word.
01:E00F  16   8   STA $0008
01:E012  16   8   JSL $04BEC0
01:E016  16   8   JSL $00BB6C
01:E01A  16   8   INC $27
01:E01C  16   8   INC $27
01:E01E  16   8   LDA $05
01:E020  16   8   CLC
01:E021  16   8   ADC #$0010
01:E024  16   8   STA $0000
01:E027  16   8   LDA ($27)         ; Right word.
01:E029  16   8   STA $0008
01:E02C  16   8   JSL $04BEC0
01:E030  16   8   JSL $00BB6C       ; No second row follows.
01:E034  16   8   SEP #$20
01:E036   8   8   RTS
```

### 04:BEC0

Enter the map service from the patch loops.

```asm
; Source    M   X   Instruction       Interpretation
04:BEC0  16   8   JSR $BEC4         ; Long-to-near wrapper.
04:BEC3  16   8   RTL
```

### 04:BEC4

Resolve a coordinate pair under D zero.

```asm
; Source    M   X   Instruction       Interpretation
04:BEC4  16   8   PHP
04:BEC5  16   8   PHD
04:BEC6  16   8   REP #$30
04:BEC8  16  16   LDA #$0000
04:BECB  16  16   TCD               ; Use the global scratch page.
04:BECC  16  16   JSR $BF2F         ; Derive an even runtime map offset.
04:BECF  16  16   LDA $08           ; Read the requested map word.
04:BED1  16  16   STA $7E2800,X     ; Store in the work map before the caller requests a refresh.
04:BED5  16  16   PLD
04:BED6  16  16   PLP               ; Recover the caller's width flags.
```

### 04:BED7

Return to the map wrapper.

```asm
; Source    M   X   Instruction       Interpretation
04:BED7  16   8   RTS               ; Resume with the event direct page restored.
```

### 00:BB6C

Enter the separate refresh path.

```asm
; Source    M   X   Instruction       Interpretation
00:BB6C  16   8   JSR $BB70         ; Call the refresh worker after the WRAM write has already taken effect.
00:BB6F  16   8   RTL
```

### 00:BB70

Check the first horizontal refresh limit.

```asm
; Source    M   X   Instruction       Interpretation
00:BB70  16   8   PHB
00:BB71  16   8   PHD
00:BB72  16   8   PHP
00:BB73  16   8   REP #$30
00:BB75  16  16   LDA #$0000
00:BB78  16  16   TCD
00:BB79  16  16   JSR $BC9E         ; Prepare the coordinate data before the tests.
00:BB7C  16  16   LDA $00
00:BB7E  16  16   SEC
00:BB7F  16  16   SBC $1FE4         ; Subtract the horizontal reference.
00:BB82  16  16   CLC
00:BB83  16  16   ADC #$0010
00:BB86  16  16   BPL $00:BB8B      ; Reject a negative difference after the sixteen-pixel margin.
00:BB88  16  16   JMP $BC5C
```

### 00:BB8B

Check the opposite horizontal limit.

```asm
; Source    M   X   Instruction       Interpretation
00:BB8B  16  16   CMP #$0120
00:BB8E  16  16   BMI $00:BB93      ; Continue only if the compare leaves the negative flag set.
00:BB90  16  16   JMP $BC5C
```

### 00:BB93

Check the vertical margin.

```asm
; Source    M   X   Instruction       Interpretation
00:BB93  16  16   LDA $02
00:BB95  16  16   SEC
00:BB96  16  16   SBC $1FE6         ; Subtract the vertical reference.
00:BB99  16  16   CLC
00:BB9A  16  16   ADC #$0010
00:BB9D  16  16   BPL $00:BBA2      ; A negative adjusted difference rejects this update.
00:BB9F  16  16   JMP $BC5C
```

### 80:8038

Establish the ordinary X3 data bank.

```asm
; Source    M   X   Instruction       Interpretation
80:8038   8   8   LDA #$06          ; Push bank six through the accumulator.
80:803A   8   8   PHA
80:803B   8   8   PLB               ; The short data addresses below assume this bank has been restored by other routines.
```

### 04:CC5C

Test for a contact descriptor on the current item.

```asm
; Source    M   X   Instruction       Interpretation
04:CC5C   8  16   PHY
04:CC5D   8  16   LDY $20           ; Both index registers are 16-bit. Reject a null descriptor.
04:CC5F   8  16   BNE $04:CC64
04:CC61   8  16   PLY
04:CC62   8  16   CLC               ; No descriptor returns carry clear.
04:CC63   8  16   RTL
```

### 04:CC64

Test the player descriptor.

```asm
; Source    M   X   Instruction       Interpretation
04:CC64   8  16   LDY $0020,X       ; Resolve the other object's short descriptor through X.
04:CC67   8  16   BNE $04:CC6C
04:CC69   8  16   PLY
04:CC6A   8  16   CLC               ; No player descriptor also fails.
04:CC6B   8  16   RTL
```

### 04:CC6C

Compare absolute center separations with the sums of the two half extents.

```asm
; Source    M   X   Instruction       Interpretation
04:CC6C   8  16   REP #$20
04:CC6E  16  16   PHX
04:CC6F  16  16   LDA $0005,X       ; Capture the player coordinates.
04:CC72  16  16   STA $0004
04:CC75  16  16   LDA $0008,X
04:CC78  16  16   STA $0006
04:CC7B  16  16   LDA $05           ; Capture the item coordinates independently.
04:CC7D  16  16   STA $000C
04:CC80  16  16   LDA $08
04:CC82  16  16   STA $000E
04:CC85  16  16   SEP #$20
04:CC87   8  16   LDA $0011,X       ; Fetch the player's orientation byte.
04:CC8A   8  16   STA $0008
04:CC8D   8  16   LDA $11           ; Fetch the item orientation.
04:CC8F   8  16   STA $0009
04:CC92   8  16   LDY $0020,X       ; Y receives the player descriptor.
04:CC95   8  16   LDX $20           ; X receives $D515 on this item path.
04:CC97   8  16   PHD
04:CC98   8  16   PEA $0000
04:CC9B   8  16   PLD               ; Switch to D zero for globals.
04:CC9C   8  16   LDA $0002,X       ; Add the half widths as bytes.
04:CC9F   8  16   CLC
04:CCA0   8  16   ADC $0002,Y
04:CCA3   8  16   STA $00
04:CCA5   8  16   STZ $01
04:CCA7   8  16   LDA $0003,X       ; Do the same for half heights.
04:CCAA   8  16   CLC
04:CCAB   8  16   ADC $0003,Y
04:CCAE   8  16   STA $02
04:CCB0   8  16   STZ $03
04:CCB2   8  16   REP #$21
04:CCB4  16  16   LDA $0000,Y       ; Sign extend the player's X displacement.
04:CCB7  16  16   AND #$00FF
04:CCBA  16  16   BIT #$0080
04:CCBD  16  16   BEQ $04:CCC2
04:CCBF  16  16   ORA #$FF00
04:CCC2  16  16   BIT $07           ; Bit 6 of the player's orientation reverses the horizontal offset.
04:CCC4  16  16   BVC $04:CCCA
04:CCC6  16  16   EOR #$FFFF
04:CCC9  16  16   INC A
04:CCCA  16  16   STA $0A
04:CCCC  16  16   STZ $10
04:CCCE  16  16   LDA $0000,X       ; Fetch the item's horizontal displacement, zero for this event.
04:CCD1  16  16   AND #$00FF
04:CCD4  16  16   BIT #$0080
04:CCD7  16  16   BEQ $04:CCDC
04:CCD9  16  16   ORA #$FF00
04:CCDC  16  16   BIT $08
04:CCDE  16  16   BVC $04:CCE4
04:CCE0  16  16   EOR #$FFFF
04:CCE3  16  16   INC A
04:CCE4  16  16   ADC $0C           ; Add the world X to the local offset.
04:CCE6  16  16   SEC
04:CCE7  16  16   SBC $04
04:CCE9  16  16   SEC
04:CCEA  16  16   SBC $0A           ; Complete the horizontal center difference.
04:CCEC  16  16   BPL $04:CCF4
04:CCEE  16  16   DEC $10           ; Record a negative difference and take its magnitude.
04:CCF0  16  16   EOR #$FFFF
04:CCF3  16  16   INC A
04:CCF4  16  16   STA $04
04:CCF6  16  16   LDA $00
04:CCF8  16  16   SEC
04:CCF9  16  16   SBC $04           ; Carry means the separation is no larger than the sum. Equality passes.
04:CCFB  16  16   INC A             ; Adjust the overlap result without changing carry.
04:CCFC  16  16   STA $04
04:CCFE  16  16   BIT $0F
04:CD00  16  16   BMI $04:CD06
04:CD02  16  16   EOR #$FFFF
04:CD05  16  16   INC A
04:CD06  16  16   STA $00
04:CD08  16  16   BCC $04:CD5F      ; Reject a horizontal miss before the Y calculation.
04:CD0A  16  16   LDA $0001,Y       ; Load the player Y offset.
04:CD0D  16  16   AND #$00FF
04:CD10  16  16   BIT #$0080
04:CD13  16  16   BEQ $04:CD18
04:CD15  16  16   ORA #$FF00
04:CD18  16  16   BIT $07           ; Use bit 7 for a vertical flip.
04:CD1A  16  16   BPL $04:CD20
04:CD1C  16  16   EOR #$FFFF
04:CD1F  16  16   INC A
04:CD20  16  16   STA $0A
04:CD22  16  16   STZ $10
04:CD24  16  16   LDA $0001,X       ; Load the item's Y offset.
04:CD27  16  16   AND #$00FF
04:CD2A  16  16   BIT #$0080
04:CD2D  16  16   BEQ $04:CD32
04:CD2F  16  16   ORA #$FF00
04:CD32  16  16   BIT $08
04:CD34  16  16   BPL $04:CD3A
04:CD36  16  16   EOR #$FFFF
04:CD39  16  16   INC A
04:CD3A  16  16   CLC
04:CD3B  16  16   ADC $0E
04:CD3D  16  16   SEC
04:CD3E  16  16   SBC $06
04:CD40  16  16   SEC
04:CD41  16  16   SBC $0A           ; Complete the vertical center difference.
04:CD43  16  16   BPL $04:CD4B
04:CD45  16  16   DEC $10
04:CD47  16  16   EOR #$FFFF
04:CD4A  16  16   INC A
04:CD4B  16  16   STA $06
04:CD4D  16  16   LDA $02
04:CD4F  16  16   SEC
04:CD50  16  16   SBC $06           ; This subtraction supplies the carry returned to the trigger when X passed.
04:CD52  16  16   INC A
04:CD53  16  16   STA $06
04:CD55  16  16   BIT $0F
04:CD57  16  16   BMI $04:CD5D
04:CD59  16  16   EOR #$FFFF
04:CD5C  16  16   INC A
04:CD5D  16  16   STA $02
04:CD5F  16  16   SEP #$20
04:CD61   8  16   PLD               ; Restore D and both index registers.
04:CD62   8  16   PLX
04:CD63   8  16   PLY
04:CD64   8  16   RTL
```

### 04:D1EF

Stage $0D invokes a conditional player release.

```asm
; Source    M   X   Instruction       Interpretation
04:D1EF   8   8   LDA $09DA
04:D1F2   8   8   CMP #$1E          ; Only player state $1E receives an additional change.
04:D1F4   8   8   BEQ $04:D1F7
04:D1F6   8   8   RTL
```

### 04:D1F7

Check the alternate release bit.

```asm
; Source    M   X   Instruction       Interpretation
04:D1F7   8   8   LDA $0A7D
04:D1FA   8   8   BIT #$10
04:D1FC   8   8   BNE $04:D211      ; Bit 4 defers to the other branch.
04:D1FE   8   8   LDA #$80
04:D200   8   8   STA $0A7B         ; Otherwise request $80.
04:D203   8   8   LDA #$80
04:D205   8   8   TRB $0A7D
04:D208   8   8   STZ $0A46         ; Clear $0A46 and then bit 5 of $0A7D.
04:D20B   8   8   LDA #$20
04:D20D   8   8   TRB $0A7D
04:D210   8   8   RTL
```

### 04:D211

Use the alternate player latch.

```asm
; Source    M   X   Instruction       Interpretation
04:D211   8   8   LDA #$40
04:D213   8   8   TSB $0A84         ; Set bit 6 of $0A84.
04:D216   8   8   RTL
```

### 04:B94A

Advance the sequence only on countdown expiry.

```asm
; Source    M   X   Instruction       Interpretation
04:B94A   8   8   PHP
04:B94B   8   8   PHB
04:B94C   8   8   SEP #$30
04:B94E   8   8   DEC $13           ; Decrement first. A zero initial count would wrap.
04:B950   8   8   BNE $04:B9AF      ; A nonzero result leaves the current marker intact.
04:B952   8   8   LDA #$3F
04:B954   8   8   PHA
04:B955   8   8   PLB
04:B956   8   8   REP #$21
04:B958  16   8   LDA $14
04:B95A  16   8   ADC #$0003        ; Move the cursor three bytes.
04:B95D  16   8   LDY $0F
04:B95F  16   8   BPL $04:B998      ; A nonnegative old marker continues to the new entry.
04:B961  16   8   STA $14
04:B963  16   8   ADC ($14)         ; A negative marker redirects through an additional word.
04:B965  16   8   BRA $04:B998
```

### 04:B998

Read one sequence entry after initialization or a step.

```asm
; Source    M   X   Instruction       Interpretation
04:B998  16  16   STA $14           ; Save the selected short cursor. The sequential path can enter with eight-bit indices, which are normalized immediately.
04:B99A  16  16   SEP #$30
04:B99C   8   8   LDA ($14)
04:B99E   8   8   STA $13           ; Copy the first byte to the countdown.
04:B9A0   8   8   LDY #$01
04:B9A2   8   8   LDA ($14),Y
04:B9A4   8   8   STA $0F           ; Copy the second byte to the flags that govern the waits.
04:B9A6   8   8   INY
04:B9A7   8   8   LDA ($14),Y
04:B9A9   8   8   STA $17
04:B9AB   8   8   LDA #$80
04:B9AD   8   8   TSB $17           ; Mark the new selector pending.
04:B9AF   8   8   PLB
04:B9B0   8   8   PLP               ; Restore the service caller's widths.
```

### 04:B9B1

Return from the sequence service.

```asm
; Source    M   X   Instruction       Interpretation
04:B9B1   8   8   RTL               ; Both hatch callers entered with byte widths.
```

### 04:BF2F

Combine the scene byte and the local cell coordinates.

```asm
; Source    M   X   Instruction       Interpretation
04:BF2F  16  16   LDA #$E800
04:BF32  16  16   STA $10           ; Seed the low word of $7E:E800.
04:BF34  16  16   LDA #$007E
04:BF37  16  16   STA $12           ; Store the bank and a zero high scratch byte.
04:BF39  16  16   LDA $02
04:BF3B  16  16   AND #$00F0        ; Use Y bits 4 through 7 for the local row.
04:BF3E  16  16   ASL A
04:BF3F  16  16   STA $04
04:BF41  16  16   LDA $00
04:BF43  16  16   AND #$00FF
04:BF46  16  16   LSR A
04:BF47  16  16   LSR A
04:BF48  16  16   LSR A
04:BF49  16  16   AND #$FFFE        ; Turn X bits 4 through 7 into a word offset.
04:BF4C  16  16   CLC
04:BF4D  16  16   ADC $04
04:BF4F  16  16   STA $06           ; Save the local row plus column offset.
04:BF51  16  16   LDA $00
04:BF53  16  16   XBA
04:BF54  16  16   AND #$001F        ; Use the low five bits of the high X byte as the scene column.
04:BF57  16  16   STA $04
04:BF59  16  16   LDA $02
04:BF5B  16  16   AND #$1F00        ; Scale the scene row by 32 after the shifts.
04:BF5E  16  16   LSR A
04:BF5F  16  16   LSR A
04:BF60  16  16   LSR A
04:BF61  16  16   CLC
04:BF62  16  16   ADC $04
04:BF64  16  16   TAY
04:BF65  16  16   LDA [$10],Y       ; Read the scene number from the runtime directory.
04:BF67  16  16   AND #$00FF        ; Keep a single byte.
04:BF6A  16  16   TAY
04:BF6B  16  16   XBA
04:BF6C  16  16   ASL A             ; Multiply the scene number by $200 modulo $10000.
04:BF6D  16  16   CLC
04:BF6E  16  16   ADC $06           ; Add the local cell offset before returning X.
04:BF70  16  16   TAX
04:BF71  16  16   RTS
```

## Sources

- `MegaEDXCore/MegaEDX/BossDoorMaps.cs`
- `XSharp/Engine/Entities/Objects/BossDoor.cs`
- `tools/levels/test_native_boss_doors.py`
- `docs/parity/native-code/x3/x3-boss-door.md`
- `docs/parity/native-code/x3/x3-service-04b6d0.md`
- `docs/parity/native-code/x3/x3-service-04d4c9.md`
- `docs/parity/native-code/x3/x3-service-01802b.md`
- `MegaEDXCore/Research/mmx3-room-doors.json`
- `XSharp.LevelSandbox/Assets/Levels/X3/01.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X3/13.xlevel`

## Open questions

- The USA image, both native event lists and the two package entity lists were inspected statically. Neither package contains a boss_door entity at the corresponding hatch origin. The stage $01 native record also has flag value 4. Actual activation, camera timing and player state at entry still require a trace.
- BossDoorMaps.ReadBossDoorMaps recognizes the X2 ID $06 hatch and X3 ID $11 room doors. BossDoor.FloorPanel is specific to X2 stage zero. The horizontal hatch regression covers X2. The X3 room-door symbol catalog also registered in HunterBaseStudio covers the 25 ID $11 doors. These paths do not establish coverage for the two X3 ID $06 hatches.
- DBR $06 follows startup and the checked descriptor and patch records. This review does not prove every intermediate bank restore. The program bank independently selects the two indexed dispatch tables. The table bases in ADC immediates are part of calculated addresses.
- There is no local timeout for contact, either marker, camera equality or the final player bit. This review does not measure rendered timing, prove the gates are eventually satisfied, decode driver data or identify every downstream player-state effect.
