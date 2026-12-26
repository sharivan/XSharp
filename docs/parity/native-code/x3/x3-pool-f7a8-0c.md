# X3 — Gravity Well, ordinary shot and field receivers

X3 USA SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. Weapon selector $0C in the nine-record pool takes $80:F7C0 to $80:F830 and $01:A3CD. It decelerates towards a point 64 pixels ahead, opens, repeatedly marks eligible entities and converts flagged effects, closes and homes back to the player. Each full field can request up to 179 scans before the 180th countdown update closes it. Player overlap queues a distinct retirement tick. The numeric selector belongs to the $F7A8 weapon table, with no stage-placement family.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Current slot at D | +$00 | 1 | Occupancy. Positive and negative values are treated differently in the restricted scan. | `80:DBA7`, `80:DBC9`, `02:D935` |
| Current slot at D | +$01 | 1 | Primary dispatch displacement. $04, $06 and $08 restore normal processing. $0A releases the slot. | `01:A3CD`, `01:A3E0`, `01:A598`, `01:A5A1` |
| Current slot at D | +$02 | 1 | Phase byte from $00 through $08 in steps of two. The two launch increments use a word, also touching +$03. | `01:A452`, `01:A499`, `01:A49B`, `01:A4BF`, `01:A4F0`, `01:A52A`, `02:D937` |
| Current slot at D | +$04 | 3 | Horizontal position, fractional byte then integer word. The endpoint test uses the integer word only. | `02:D791`, `02:D795`, `02:D7A2`, `01:A430`, `01:A486` |
| Current slot at D | +$07 | 3 | Vertical position in the same format, updated by subtracting positive-up velocity. | `02:D7A7`, `02:D7AB`, `02:D7BE`, `02:D648` |
| Current slot at D | +$0A | 1 | Weapon selector $0C doubles as the reaction column and the converted effect parameter. | `80:DBFF`, `01:A5E2`, `01:A650` |
| Current slot at D | +$0E | 1 | Previously submitted visibility. Dispatcher removes bit seven, leaving one when visible and zero when hidden. | `80:DBFD`, `01:A4E6`, `02:D658`, `02:D65F` |
| Current slot at D | +$0F | 1 | Negative animation marker required for opening and closing completion. | `01:A4B3`, `01:A520` |
| Current slot at D | +$10 | 1 | Initialized to $FF. The adjacent facing bit is read by word BIT at this address. | `01:A3E4`, `01:8CA7` |
| Current slot at D | +$11 | 1 | Attributes derived from player +$11. Bit six selects velocity sign, displacement and clamp direction. | `01:A3FC`, `01:A46F`, `01:8CA7` |
| Current slot at D | +$12 | 1 | Output selector initialized to zero. | `01:A3EA` |
| Current slot at D | +$13 | 1 | Remaining animation count must equal one with the marker set. | `01:A4B7`, `01:A524` |
| Current slot at D | +$16 | 1 | Assembly selector $0F. | `01:A442` |
| Current slot at D | +$18 | 1 | Cleared on launch. | `01:A3E8` |
| Current slot at D | +$1A | 2 | Signed 8.8 horizontal velocity, clamped after motion and replaced by the doubled vector during return. | `01:A41B`, `01:A478`, `01:A484`, `01:A589`, `02:D793`, `02:D7EF` |
| Current slot at D | +$1C | 2 | Signed positive-up 8.8 vertical velocity. It begins at zero. | `01:A41D`, `01:A590`, `02:D7A9`, `02:D7D9` |
| Current slot at D | +$1E | 1 | Zero vertical acceleration operand. | `01:A410`, `02:D7C6` |
| Current slot at D | +$1F | 1 | Signed horizontal operand subtracted from velocity each launch update. | `01:A40E`, `02:D7DC` |
| Current slot at D | +$20 | 2 | Collision record in bank $06. Both variants have zero offsets and half extents eight by eight. | `01:A437`, `01:A4D6`, `01:A540` |
| Current slot at D | +$22 | 2 | Previous integer X, updated by the normal scan before dispatch. | `80:DBF3` |
| Current slot at D | +$24 | 2 | Previous integer Y, updated by the normal scan before dispatch. | `80:DBF7` |
| Current slot at D | +$27 | 1 | Launch initialization writes $FF. | `01:A3E6` |
| Current slot at D | +$29 | 2 | Horizontal and vertical probe offset bytes, both cleared. | `01:A404`, `01:A406` |
| Current slot at D | +$2C | 2 | Cleared by shared retirement. | `02:D93B` |
| Current slot at D | +$30 | 1 | Local gate begins at one, becomes zero on field entry and increments on closing. | `01:A3F3`, `01:A4BD`, `01:A4EE` |
| Current slot at D | +$31 | 2 | Frame transfer directory word $E31D. | `01:A43C` |
| Current slot at D | +$37 | 2 | Launch target at integer X plus or minus 64. | `01:A432`, `01:A489` |
| Current slot at D | +$39 | 1 | Cleared on launch. | `01:A402` |
| Current slot at D | +$3A | 1 | Field lifetime. Initial value 180. A visibility failure closes without decrement. | `01:A4C5`, `01:A4EA` |
| Current slot at D | +$3C | 2 | Direction-dependent limiting velocity, $FF00 or $0100. | `01:A426`, `01:A476`, `01:A47E` |
| Low WRAM | $09CC | 1 | Global clock, low two bits gate return retargeting. | `01:A55E` |
| Low WRAM | $09E9 | 1 | Player facing and attribute source. | `01:A3F5` |
| Low WRAM | $0A0D | 1 | Active player weapon count. The release decrements without an explicit zero check. | `01:A5A4` |
| Low WRAM | $1FFF | 1 | Launch clears bit three. | `01:A3EE` |
| Low WRAM | $0000 | 2 | Scratch selector word for the field scan. The motion helper separately uses the low byte as a sign extension. | `01:A5E4`, `01:A5E7`, `01:A5F9`, `02:D7AF` |
| Low WRAM | $0002 | 1 | Requested receiver countdown of sixty, distinct from the field lifetime. | `01:A508`, `01:A60B` |
| Low WRAM | $0010 | 2 | Scratch record stride for the first two scans. | `01:A5B0`, `01:A5C3`, `01:A61A` |
| Low WRAM | $0014 | 2 | Exclusive upper address of each $40-byte range. | `01:A5B6`, `01:A5C9`, `01:A61D` |
| Actor or projectile at Y | +$00 | 1 | Skip only the zero occupancy byte. | `01:A5D1` |
| Actor or projectile at Y | +$01 | 1 | Require state two and write state six after a nonzero response. | `01:A5D6`, `01:A613` |
| Actor or projectile at Y | +$28 | 1 | Receiver class selects a relative word offset at $06:E4A5. | `01:A5EC` |
| Actor or projectile at Y | +$30 | 1 | A nonzero byte blocks a repeated request. A successful write puts sixty here. | `01:A5DD`, `01:A60E` |
| Actor or projectile at Y | +$33 | 1 | Full reaction byte from the selected row and column. This loop does not interpret the value as damage. | `01:A608` |
| Small effect at Y | +$00 | 1 | Require bit six, then clear bits seven and six. | `01:A62F`, `01:A63D`, `01:A642` |
| Small effect at Y | +$01 | 1 | Nonzero required. Cleared along with the two following state bytes. | `01:A638`, `01:A657` |
| Small effect at Y | +$02 | 1 | First additional state byte reset on conversion. | `01:A65A` |
| Small effect at Y | +$03 | 1 | Second additional state byte reset on conversion. | `01:A65D` |
| Small effect at Y | +$0A | 1 | Old selector copied out before replacement by $07. | `01:A645`, `01:A64D` |
| Small effect at Y | +$0B | 1 | Parameter overwritten with source weapon selector $0C. | `01:A652` |
| Small effect at Y | +$10 | 1 | Saved original effect selector. | `01:A648` |
| Player at $09D8 | +$33 | 1 | Selection $0C maps to index six in the normal row. | `04:A521`, `04:A53A`, `04:A566` |
| Player at $09D8 | +$35 | 1 | Active shot count, also addressed as absolute $0A0D at retirement. | `04:A474`, `04:A4E6`, `01:A5A4` |
| Allocated weapon at Y | +$0A | 1 | The selector write occurs before activation. | `04:A547`, `04:A54F` |
| Low WRAM | $0004 | 2 | Row displacement zero for ordinary fire or eleven for charged after the debit helper. Scratch is subsequently reused. | `04:A53E`, `04:A596`, `04:A5CD` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:DBAC` | `EF DB` | `80` | `80:DBEF` | `80:DBAB` | Preserve previous coordinates before dispatch. |
| `80:DBD0` | `F9 DB` | `80` | `80:DBF9` | `80:DBCF` | Negative occupancy enters dispatch after the previous-position copies. |
| `80:DBD9` | `36 D6 02` | encoded | `02:D636` | `80:DBD8` | Submit without invoking the controller. |
| `01:A3D2` | `DE A3` | `01` | `01:A3DE` | `01:A3CF` | $00 initializes the launch. |
| `01:A3D4` | `52 A4` | `01` | `01:A452` | `01:A3CF` | $02 selects the phase. |
| `01:A3D6` | `94 A5` | `01` | `01:A594` | `01:A3CF` | $04 restores normal dispatch. |
| `01:A3D8` | `94 A5` | `01` | `01:A594` | `01:A3CF` | $06 restores normal dispatch. |
| `01:A3DA` | `94 A5` | `01` | `01:A594` | `01:A3CF` | $08 restores normal dispatch. |
| `01:A3DC` | `A4 A5` | `01` | `01:A5A4` | `01:A3CF` | $0A retires the weapon slot. |
| `01:A3FF` | `99 8B 01` | encoded | `01:8B99` | `01:A3FE` | Resolve the starting position from player pose data. |
| `01:A40B` | `A4 8C 01` | encoded | `01:8CA4` | `01:A40A` | Apply the facing sign to the low acceleration byte. |
| `01:A418` | `A4 8C 01` | encoded | `01:8CA4` | `01:A417` | Mirror the initial horizontal velocity $FC00 when facing bit six is set. |
| `01:A423` | `A4 8C 01` | encoded | `01:8CA4` | `01:A422` | Mirror the limiting velocity $FF00. |
| `01:A42C` | `A4 8C 01` | encoded | `01:8CA4` | `01:A42B` | Mirror the launch displacement of minus 64 pixels. |
| `01:A447` | `67 B9 04` | encoded | `04:B967` | `01:A446` | Begin sequence zero. |
| `01:A44B` | `A2 BC 04` | encoded | `04:BCA2` | `01:A44A` | Process the current frame. |
| `01:A44F` | `36 D6 02` | encoded | `02:D636` | `01:A44E` | Tail-call the visibility and output helper. |
| `01:A457` | `61 A4` | `01` | `01:A461` | `01:A454` | $00 decelerating launch. |
| `01:A459` | `B3 A4` | `01` | `01:A4B3` | `01:A454` | $02 opening sequence. |
| `01:A45B` | `E6 A4` | `01` | `01:A4E6` | `01:A454` | $04 field scan. |
| `01:A45D` | `20 A5` | `01` | `01:A520` | `01:A454` | $06 closing sequence. |
| `01:A45F` | `50 A5` | `01` | `01:A550` | `01:A454` | $08 return to player. |
| `01:A462` | `4A B9 04` | encoded | `04:B94A` | `01:A461` | Advance sequence zero. |
| `01:A466` | `A2 BC 04` | encoded | `04:BCA2` | `01:A465` | Process the frame. |
| `01:A46A` | `C2 D7 02` | encoded | `02:D7C2` | `01:A469` | Subtract signed acceleration from each velocity and move. |
| `01:A496` | `36 D6 02` | encoded | `02:D636` | `01:A495` | Submit the moved record. |
| `01:A4A1` | `67 B9 04` | encoded | `04:B967` | `01:A4A0` | Begin sequence one with a word operand. |
| `01:A4A5` | `A2 BC 04` | encoded | `04:BCA2` | `01:A4A4` | Process the first opening frame. |
| `01:A4AC` | `2B 80 01` | encoded | `01:802B` | `01:A4AB` | Submit control request $0038. |
| `01:A4B0` | `36 D6 02` | encoded | `02:D636` | `01:A4AF` | Tail-call output. |
| `01:A4CA` | `67 B9 04` | encoded | `04:B967` | `01:A4C9` | Begin sequence two. |
| `01:A4CE` | `A2 BC 04` | encoded | `04:BCA2` | `01:A4CD` | Process its first frame. |
| `01:A4DB` | `4A B9 04` | encoded | `04:B94A` | `01:A4DA` | Advance the existing sequence while waiting. |
| `01:A4DF` | `A2 BC 04` | encoded | `04:BCA2` | `01:A4DE` | Process the new frame. |
| `01:A4E3` | `36 D6 02` | encoded | `02:D636` | `01:A4E2` | Both paths submit here. The unconditional long jump accepts either A width. |
| `01:A4F7` | `2B 80 01` | encoded | `01:802B` | `01:A4F6` | Submit control request $39. |
| `01:A4FD` | `67 B9 04` | encoded | `04:B967` | `01:A4FC` | Begin sequence three. |
| `01:A501` | `A2 BC 04` | encoded | `04:BCA2` | `01:A500` | Process its first frame. The expanded collision pointer persists. |
| `01:A50C` | `AB A5` | `01` | `01:A5AB` | `01:A50B` | Scan actor records first. |
| `01:A50F` | `BE A5` | `01` | `01:A5BE` | `01:A50E` | Scan projectile records second. |
| `01:A512` | `28 A6` | `01` | `01:A628` | `01:A511` | Convert flagged effects last. |
| `01:A515` | `4A B9 04` | encoded | `04:B94A` | `01:A514` | Advance sequence two. |
| `01:A519` | `A2 BC 04` | encoded | `04:BCA2` | `01:A518` | Process the frame. |
| `01:A51D` | `36 D6 02` | encoded | `02:D636` | `01:A51C` | Submit the field or the first closing frame. |
| `01:A531` | `67 B9 04` | encoded | `04:B967` | `01:A530` | Restart sequence zero. |
| `01:A535` | `A2 BC 04` | encoded | `04:BCA2` | `01:A534` | Process the frame. |
| `01:A539` | `78 A5` | `01` | `01:A578` | `01:A538` | Calculate the initial return vector before the first return overlap test. |
| `01:A545` | `4A B9 04` | encoded | `04:B94A` | `01:A544` | Advance sequence three. |
| `01:A549` | `A2 BC 04` | encoded | `04:BCA2` | `01:A548` | Process the frame. |
| `01:A54D` | `36 D6 02` | encoded | `02:D636` | `01:A54C` | Both paths submit here. The long jump is independent of A width. |
| `01:A556` | `5C CC 04` | encoded | `04:CC5C` | `01:A555` | Test the two collision records, returning contact in carry. |
| `01:A55C` | `9D A5` | `01` | `01:A59D` | `01:A55B` | Contact jumps to a deferred retirement request. |
| `01:A566` | `78 A5` | `01` | `01:A578` | `01:A565` | Recompute the vector from current positions. |
| `01:A569` | `8E D7 02` | encoded | `02:D78E` | `01:A568` | Move using the selected velocity with no acceleration. |
| `01:A56D` | `4A B9 04` | encoded | `04:B94A` | `01:A56C` | Advance sequence zero. |
| `01:A571` | `A2 BC 04` | encoded | `04:BCA2` | `01:A570` | Process the frame. |
| `01:A575` | `36 D6 02` | encoded | `02:D636` | `01:A574` | Submit the returning shot. |
| `01:A57C` | `08 D3 04` | encoded | `04:D308` | `01:A57B` | Derive a direction index towards the player. |
| `01:A59B` | `52 A4` | `01` | `01:A452` | `01:A59A` | Resume the phase dispatcher on this update. |
| `01:A5A8` | `33 D9 02` | encoded | `02:D933` | `01:A5A7` | Release this slot with the shared long-tail cleanup. |
| `01:A435` | `E0 B9` | `06` | `06:B9E0` | `01:A434` | Initial collision pointer with zero offsets and radii eight by eight. |
| `01:A4D4` | `E5 B9` | `06` | `06:B9E5` | `01:A4D3` | Expanded collision pointer. Its two radii are also eight. |
| `01:A53E` | `E0 B9` | `06` | `06:B9E0` | `01:A53D` | Restore the initial pointer when the return starts. |
| `01:A43A` | `1D E3` | `05` | `05:E31D` | `01:A439` | Transfer table address stored as a word, with bank from the frame helper. |
| `01:A585` | `8E E1 06` | encoded | `06:E18E` | `01:A584` | Four-byte direction records, horizontal component. |
| `01:A58C` | `90 E1 06` | encoded | `06:E190` | `01:A58B` | Vertical component two bytes later. |
| `01:A5F5` | `A5 E4 06` | encoded | `06:E4A5` | `01:A5F4` | Relative reaction directory indexed by twice the receiver class. |
| `01:A5FE` | `A5 E4 06` | encoded | `06:E4A5` | `01:A5FD` | Reaction byte indexed by the relative row address plus weapon selector. |
| `04:A44B` | `C4 D8 02` | encoded | `02:D8C4` | `04:A44A` | Look for an empty weapon slot using a word X result. |
| `04:A451` | `CA A4` | `04` | `04:A4CA` | `04:A450` | Resolve the weapon ID into the available record. |
| `04:A45A` | `29 B8` | `04` | `04:B829` | `04:A459` | Run the shared firing helper. |
| `04:A46D` | `2B 80 01` | encoded | `01:802B` | `04:A46C` | Submit the conditional control request. |
| `04:A530` | `5A A5` | `04` | `04:A55A` | `04:A52F` | Check energy and select the charge-row offset. |
| `04:A543` | `8B B3` | `06` | `06:B38B` | `04:A542` | Weapon ID directory indexed by half the selection plus charge row offset. |
| `04:A56C` | `52 B3` | `06` | `06:B352` | `04:A56B` | Word cost indexed by the even player selection. |
| `04:A5A5` | `68 B3` | `06` | `06:B368` | `04:A5A4` | Additional charge cost indexed the same way. |
| `01:8B9D` | `A0 8B` | `01` | `01:8BA0` | `01:8B9C` | Resolve offsets with the shot as D. |
| `01:8BB9` | `61 91` | `39` | `39:9161` | `01:8BB8` | Player pose lookup address assembled with bank $39 in direct-page scratch. |
| `01:8BBE` | `D9 91` | `39` | `39:91D9` | `01:8BBD` | Player pose lookup address assembled with bank $39 in direct-page scratch. |
| `01:8BCC` | `00 90` | `39` | `39:9000` | `01:8BCB` | Player pose lookup address assembled with bank $39 in direct-page scratch. |
| `01:8BD1` | `64 90` | `39` | `39:9064` | `01:8BD0` | Player pose lookup address assembled with bank $39 in direct-page scratch. |
| `04:D390` | `2C B4` | `06` | `06:B42C` | `04:D38F` | Direction lookup indexed by octant bits and a bounded slope step. |
| `80:F7C0` | `30 F8` | `80` | `80:F830` | `80:DC03` | Selector $0C uses byte offset $18 from $F7A8 in the current program bank. |
| `80:F831` | `CD A3 01` | encoded | `01:A3CD` | `80:F830` | Enter the controller in bank $01. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DB9F

Normal player weapon scan, nine slots of $40 bytes.

```asm
; Source    M   X   Instruction       Interpretation
80:DB9F   8   8   REP #$20
80:DBA1  16   8   LDA #$10D8        ; Begin at $10D8.
80:DBA4  16   8   TCD               ; Put the slot base into D.
80:DBA5  16   8   SEP #$30
80:DBA7   8   8   LDA $00
80:DBA9   8   8   BEQ $80:DBAE      ; Skip empty records.
80:DBAB   8   8   JSR $DBEF         ; Preserve previous coordinates before dispatch.
80:DBAE   8   8   LDA $1F25
80:DBB1   8   8   BNE $80:DBDC      ; Switch to the restricted stride if $1F25 is set.
80:DBB3   8   8   REP #$21          ; Widen A and clear carry.
80:DBB5  16   8   TDC
80:DBB6  16   8   ADC #$0040
80:DBB9  16   8   CMP #$1318        ; Exclude $1318, the next pool.
80:DBBC  16   8   BCC $80:DBA4      ; Continue while the next address is lower.
80:DBBE  16   8   SEP #$30
80:DBC0   8   8   RTS
```

### 80:DBC1

Restricted scan.

```asm
; Source    M   X   Instruction       Interpretation
80:DBC1   8   8   REP #$20
80:DBC3  16   8   LDA #$10D8        ; Restart at $10D8.
80:DBC6  16   8   TCD
80:DBC7  16   8   SEP #$30
80:DBC9   8   8   LDA $00
80:DBCB   8   8   BEQ $80:DBDC      ; Skip empty records.
80:DBCD   8   8   BPL $80:DBD4      ; Positive occupancy uses the output branch only.
80:DBCF   8   8   JSR $DBF9         ; Negative occupancy enters dispatch after the previous-position copies.
80:DBD2   8   8   BRA $80:DBDC      ; Continue to the shared flag test.
```

### 80:DBD4

Conditional output and restricted scan advance.

```asm
; Source    M   X   Instruction       Interpretation
80:DBD4   8   8   LDA $0E
80:DBD6   8   8   BPL $80:DBDC      ; A clear sign suppresses output.
80:DBD8   8   8   JSL $02D636       ; Submit without invoking the controller.
80:DBDC   8   8   LDA $1F25
80:DBDF   8   8   BEQ $80:DBAE      ; Switch to the normal stride when the flag clears.
80:DBE1   8   8   REP #$21
80:DBE3  16   8   TDC
80:DBE4  16   8   ADC #$0040        ; Add $40 to D.
80:DBE7  16   8   CMP #$1318
80:DBEA  16   8   BCC $80:DBC6      ; Loop until $1318.
80:DBEC  16   8   SEP #$30
80:DBEE   8   8   RTS
```

### 80:DBEF

Save integer coordinates in a normal scan and dispatch by doubled selector.

```asm
; Source    M   X   Instruction       Interpretation
80:DBEF   8   8   REP #$20
80:DBF1  16   8   LDA $05
80:DBF3  16   8   STA $22           ; Preserve integer X.
80:DBF5  16   8   LDA $08
80:DBF7  16   8   STA $24           ; Preserve integer Y.
80:DBF9  16   8   SEP #$20          ; Both paths use byte A here.
80:DBFB   8   8   LDA #$80
80:DBFD   8   8   TRB $0E           ; Clear bit seven while retaining the low bits of +$0E.
80:DBFF   8   8   LDA $0A
80:DC01   8   8   ASL A             ; Multiply the selector by two as a byte.
80:DC02   8   8   TAX
80:DC03   8   8   JMP ($F7A8,X)     ; Jump to the bank $80 bridge. Its RTS returns to the JSR in the scan.
```

### 01:A3CD

Primary state already contains the byte displacement.

```asm
; Source    M   X   Instruction       Interpretation
01:A3CD   8   8   LDX $01           ; Load +$01 without doubling.
01:A3CF   8   8   JMP ($A3D2,X)     ; Select one of six program-bank words.
```

### 01:A3DE

Launch an ordinary Gravity Well.

```asm
; Source    M   X   Instruction       Interpretation
01:A3DE   8   8   LDA #$02
01:A3E0   8   8   STA $01           ; Select normal processing for the next update.
01:A3E2   8   8   LDA #$FF
01:A3E4   8   8   STA $10           ; Set +$10 to $FF.
01:A3E6   8   8   STA $27           ; Set +$27 to $FF.
01:A3E8   8   8   STZ $18           ; Clear +$18.
01:A3EA   8   8   STZ $12           ; Clear +$12.
01:A3EC   8   8   LDA #$08
01:A3EE   8   8   TRB $1FFF         ; Reset bit three of $1FFF.
01:A3F1   8   8   LDA #$01
01:A3F3   8   8   STA $30           ; Set the local gate to one.
01:A3F5   8   8   LDA $09E9
01:A3F8   8   8   AND #$70
01:A3FA   8   8   ORA #$06
01:A3FC   8   8   STA $11           ; Use player attribute bits four to six with low bits $06.
01:A3FE   8   8   JSL $018B99       ; Resolve the starting position from player pose data.
01:A402   8   8   STZ $39           ; Clear local scratch.
01:A404   8   8   STZ $29           ; Clear the horizontal probe offset.
01:A406   8   8   STZ $2A           ; Clear the vertical probe offset.
01:A408   8   8   LDA #$E0
01:A40A   8   8   JSL $018CA4       ; Apply the facing sign to the low acceleration byte.
01:A40E   8   8   STA $1F           ; Store $E0 or $20 as a signed byte.
01:A410   8   8   STZ $1E           ; Zero the vertical acceleration operand.
01:A412   8   8   REP #$20
01:A414  16   8   LDA #$FC00
01:A417  16   8   JSL $018CA4       ; Mirror the initial horizontal velocity $FC00 when facing bit six is set.
01:A41B  16   8   STA $1A           ; Store signed 8.8 velocity.
01:A41D  16   8   STZ $1C           ; Zero vertical velocity.
01:A41F  16   8   LDA #$FF00
01:A422  16   8   JSL $018CA4       ; Mirror the limiting velocity $FF00.
01:A426  16   8   STA $3C           ; Save the signed one-pixel speed limit.
01:A428  16   8   LDA #$FFC0
01:A42B  16   8   JSL $018CA4       ; Mirror the launch displacement of minus 64 pixels.
01:A42F  16   8   CLC
01:A430  16   8   ADC $05
01:A432  16   8   STA $37           ; Set target X relative to the starting integer X.
01:A434  16   8   LDA #$B9E0
01:A437  16   8   STA $20           ; Set the bank $06 collision record to $B9E0.
01:A439  16   8   LDA #$E31D
01:A43C  16   8   STA $31           ; Store the bank $05 transfer table address $E31D.
01:A43E  16   8   SEP #$20
01:A440   8   8   LDA #$0F
01:A442   8   8   STA $16           ; Select assembly $0F.
01:A444   8   8   LDA #$00
01:A446   8   8   JSL $04B967       ; Begin sequence zero.
01:A44A   8   8   JSL $04BCA2       ; Process the current frame.
01:A44E   8   8   JML $02D636       ; Tail-call the visibility and output helper.
```

### 01:A452

Normal phase dispatch also uses an unscaled byte index.

```asm
; Source    M   X   Instruction       Interpretation
01:A452   8   8   LDX $02           ; Select by +$02.
01:A454   8   8   JMP ($A457,X)     ; Enter the local phase table.
```

### 01:A461

Launch integrates acceleration and position before the horizontal speed clamp.

```asm
; Source    M   X   Instruction       Interpretation
01:A461   8   8   JSL $04B94A       ; Advance sequence zero.
01:A465   8   8   JSL $04BCA2       ; Process the frame.
01:A469   8   8   JSL $02D7C2       ; Subtract signed acceleration from each velocity and move.
01:A46D   8   8   REP #$20
01:A46F  16   8   LDA $11
01:A471  16   8   BIT #$0040        ; Inspect bit six of +$11 in a word.
01:A474  16   8   BNE $01:A47E      ; A set bit selects the positive-facing comparison.
01:A476  16   8   LDA $3C
01:A478  16   8   CMP $1A           ; Compute N from limit minus velocity.
01:A47A  16   8   BMI $01:A484      ; For a clear facing bit, store the limit only when the subtraction has N set.
01:A47C  16   8   BRA $01:A486      ; Otherwise leave the integrated velocity unchanged.
```

### 01:A47E

Apply the opposite clamp, then test the exact carry-sensitive arrival condition.

```asm
; Source    M   X   Instruction       Interpretation
01:A47E  16   8   LDA $3C
01:A480  16   8   CMP $1A           ; Compare the limit with velocity.
01:A482  16   8   BMI $01:A486      ; Skip the store for N set on this facing.
01:A484  16   8   STA $1A           ; Store the signed limit.
01:A486  16   8   LDA $05
01:A488  16   8   SEC
01:A489  16   8   SBC $37           ; Subtract target X with no borrow in.
01:A48B  16   8   ADC #$0002        ; Use the outgoing carry of SBC. The tested word is X minus target plus two plus the unsigned no-borrow bit.
01:A48E  16   8   BMI $01:A495      ; Negative results take the output path.
01:A490  16   8   CMP #$0004
01:A493  16   8   BEQ $01:A499      ; Equality to four alone opens the well. With ordinary nonwrapping coordinates this tests X equal to target plus one.
```

### 01:A495

Continue the launch when the equality test fails.

```asm
; Source    M   X   Instruction       Interpretation
01:A495  16   8   JML $02D636       ; Submit the moved record.
```

### 01:A499

Open the well while A remains sixteen bits.

```asm
; Source    M   X   Instruction       Interpretation
01:A499  16   8   INC $02           ; These two increments affect the word at +$02, initially a low byte of zero.
01:A49B  16   8   INC $02
01:A49D  16   8   LDA #$0001
01:A4A0  16   8   JSL $04B967       ; Begin sequence one with a word operand.
01:A4A4  16   8   JSL $04BCA2       ; Process the first opening frame.
01:A4A8  16   8   LDA #$0038
01:A4AB  16   8   JSL $01802B       ; Submit control request $0038.
01:A4AF  16   8   JML $02D636       ; Tail-call output.
```

### 01:A4B3

Wait for the sequence-one end marker, then arm the field.

```asm
; Source    M   X   Instruction       Interpretation
01:A4B3   8   8   LDA $0F
01:A4B5   8   8   BPL $01:A4DA      ; A clear sign waits.
01:A4B7   8   8   LDA $13
01:A4B9   8   8   CMP #$01
01:A4BB   8   8   BNE $01:A4DA      ; A different +$13 value also waits.
01:A4BD   8   8   STZ $30           ; Clear the local gate.
01:A4BF   8   8   INC $02           ; Advance the byte phase by two.
01:A4C1   8   8   INC $02
01:A4C3   8   8   LDA #$B4
01:A4C5   8   8   STA $3A           ; Set the countdown to $B4.
01:A4C7   8   8   LDA #$02
01:A4C9   8   8   JSL $04B967       ; Begin sequence two.
01:A4CD   8   8   JSL $04BCA2       ; Process its first frame.
01:A4D1   8   8   REP #$20
01:A4D3  16   8   LDA #$B9E5
01:A4D6  16   8   STA $20           ; Replace the collision record with $06:B9E5.
01:A4D8  16   8   BRA $01:A4E2      ; Join the output tail with A wide.
```

### 01:A4DA

Opening wait branch and output tail.

```asm
; Source    M   X   Instruction       Interpretation
01:A4DA   8   8   JSL $04B94A       ; Advance the existing sequence while waiting.
01:A4DE   8   8   JSL $04BCA2       ; Process the new frame.
01:A4E2   8   8   JML $02D636       ; Both paths submit here. The unconditional long jump accepts either A width.
```

### 01:A4E6

Field expiry is checked before any scan.

```asm
; Source    M   X   Instruction       Interpretation
01:A4E6   8   8   LDA $0E
01:A4E8   8   8   BEQ $01:A4EE      ; A zero +$0E closes immediately and preserves the countdown.
01:A4EA   8   8   DEC $3A           ; Otherwise decrement the byte first.
01:A4EC   8   8   BNE $01:A506      ; Only a nonzero result can run the three scans.
01:A4EE   8   8   INC $30           ; Increment the gate on either exit.
01:A4F0   8   8   INC $02           ; Advance to phase six.
01:A4F2   8   8   INC $02
01:A4F4   8   8   LDA #$39
01:A4F6   8   8   JSL $01802B       ; Submit control request $39.
01:A4FA   8   8   LDA #$03
01:A4FC   8   8   JSL $04B967       ; Begin sequence three.
01:A500   8   8   JSL $04BCA2       ; Process its first frame. The expanded collision pointer persists.
01:A504   8   8   BRA $01:A51C      ; Skip the receiver scans and join output.
```

### 01:A506

Mark eligible records in three distinct ranges, then advance the field animation.

```asm
; Source    M   X   Instruction       Interpretation
01:A506   8   8   LDA #$3C
01:A508   8   8   STA $0002         ; Write the receiver countdown $3C to absolute scratch $0002.
01:A50B   8   8   JSR $A5AB         ; Scan actor records first.
01:A50E   8   8   JSR $A5BE         ; Scan projectile records second.
01:A511   8   8   JSR $A628         ; Convert flagged effects last.
01:A514   8   8   JSL $04B94A       ; Advance sequence two.
01:A518   8   8   JSL $04BCA2       ; Process the frame.
01:A51C   8   8   JML $02D636       ; Submit the field or the first closing frame.
```

### 01:A520

Closing uses the same pair of completion tests as opening.

```asm
; Source    M   X   Instruction       Interpretation
01:A520   8   8   LDA $0F
01:A522   8   8   BPL $01:A544      ; Wait if +$0F is nonnegative.
01:A524   8   8   LDA $13
01:A526   8   8   CMP #$01
01:A528   8   8   BNE $01:A544      ; Wait if +$13 differs from one.
01:A52A   8   8   INC $02           ; Advance to phase eight.
01:A52C   8   8   INC $02
01:A52E   8   8   LDA #$00
01:A530   8   8   JSL $04B967       ; Restart sequence zero.
01:A534   8   8   JSL $04BCA2       ; Process the frame.
01:A538   8   8   JSR $A578         ; Calculate the initial return vector before the first return overlap test.
01:A53B   8   8   REP #$20
01:A53D  16   8   LDA #$B9E0
01:A540  16   8   STA $20           ; Restore $06:B9E0 for return collision.
01:A542  16   8   BRA $01:A54C      ; Join output with a word accumulator.
```

### 01:A544

Closing wait branch and output.

```asm
; Source    M   X   Instruction       Interpretation
01:A544   8   8   JSL $04B94A       ; Advance sequence three.
01:A548   8   8   JSL $04BCA2       ; Process the frame.
01:A54C   8   8   JML $02D636       ; Both paths submit here. The long jump is independent of A width.
```

### 01:A550

Test player collision before any return movement.

```asm
; Source    M   X   Instruction       Interpretation
01:A550   8   8   REP #$10          ; Widen both index registers.
01:A552   8  16   LDX #$09D8        ; Compare against the player slot at $09D8.
01:A555   8  16   JSL $04CC5C       ; Test the two collision records, returning contact in carry.
01:A559   8  16   BCC $01:A55E      ; A clear carry allows movement.
01:A55B   8  16   JMP $A59D         ; Contact jumps to a deferred retirement request.
```

### 01:A55E

Recalculate the return velocity every fourth clock value.

```asm
; Source    M   X   Instruction       Interpretation
01:A55E   8  16   LDA $09CC
01:A561   8  16   AND #$03          ; Test only the two low clock bits.
01:A563   8  16   BNE $01:A568      ; Nonzero leaves the previous vector in force.
01:A565   8  16   JSR $A578         ; Recompute the vector from current positions.
01:A568   8  16   JSL $02D78E       ; Move using the selected velocity with no acceleration.
01:A56C   8  16   JSL $04B94A       ; Advance sequence zero.
01:A570   8  16   JSL $04BCA2       ; Process the frame.
01:A574   8  16   JML $02D636       ; Submit the returning shot.
```

### 01:A578

Compute a four-byte vector table offset and double the two components.

```asm
; Source    M   X   Instruction       Interpretation
01:A578   8   8   PHP               ; Save the incoming widths.
01:A579   8   8   SEP #$30
01:A57B   8   8   JSL $04D308       ; Derive a direction index towards the player.
01:A57F   8   8   ASL A             ; Shift twice in byte mode.
01:A580   8   8   ASL A
01:A581   8   8   TAX
01:A582   8   8   REP #$20
01:A584  16   8   LDA $06E18E,X     ; Read the signed X component.
01:A588  16   8   ASL A
01:A589  16   8   STA $1A           ; Double the word before storing it.
01:A58B  16   8   LDA $06E190,X     ; Read the signed Y component from the same record.
01:A58F  16   8   ASL A
01:A590  16   8   STA $1C           ; Double the word before storing it.
01:A592  16   8   PLP               ; Restore caller status.
```

### 01:A593

The vector helper returns to either caller.

```asm
; Source    M   X   Instruction       Interpretation
01:A593   8   8   RTS               ; RTS is independent of the restored index width.
```

### 01:A594

Three external states share the same normalization path.

```asm
; Source    M   X   Instruction       Interpretation
01:A594   8   8   SEP #$20
01:A596   8   8   LDA #$02
01:A598   8   8   STA $01           ; Reset primary state to $02 while preserving the current phase.
01:A59A   8   8   JMP $A452         ; Resume the phase dispatcher on this update.
```

### 01:A59D

Overlap requests cleanup and returns without a further movement or output.

```asm
; Source    M   X   Instruction       Interpretation
01:A59D   8  16   SEP #$20
01:A59F   8  16   LDA #$0A
01:A5A1   8  16   STA $01           ; Set the primary state to $0A.
01:A5A3   8  16   RTL               ; Defer release until the next full controller call.
```

### 01:A5A4

Clean up once after the deferred request.

```asm
; Source    M   X   Instruction       Interpretation
01:A5A4   8   8   DEC $0A0D         ; Decrement the active player weapon count.
01:A5A7   8   8   JML $02D933       ; Release this slot with the shared long-tail cleanup.
```

### 01:A5AB

First range, sixteen actor records at $0D18 through $10D7.

```asm
; Source    M   X   Instruction       Interpretation
01:A5AB   8   8   REP #$30
01:A5AD  16  16   LDA #$0040
01:A5B0  16  16   STA $0010         ; Store the $40-byte stride.
01:A5B3  16  16   LDA #$10D8
01:A5B6  16  16   STA $0014         ; Store the exclusive limit $10D8.
01:A5B9  16  16   LDY #$0D18        ; Start with Y at the first actor slot.
01:A5BC  16  16   BRA $01:A5CF      ; Branch to the shared eligibility loop.
```

### 01:A5BE

Second range, eight projectile records at $1318 through $1517.

```asm
; Source    M   X   Instruction       Interpretation
01:A5BE   8   8   REP #$30
01:A5C0  16  16   LDA #$0040
01:A5C3  16  16   STA $0010         ; Use the same $40-byte stride.
01:A5C6  16  16   LDA #$1518
01:A5C9  16  16   STA $0014         ; Store limit $1518.
01:A5CC  16  16   LDY #$1318        ; Start with Y at $1318 and fall through.
```

### 01:A5CF

Require occupancy, primary state two and a clear receiver gate, then resolve the response byte.

```asm
; Source    M   X   Instruction       Interpretation
01:A5CF  16  16   SEP #$20          ; Keep word indices while narrowing A.
01:A5D1   8  16   LDA $0000,Y
01:A5D4   8  16   BEQ $01:A616      ; Skip empty records.
01:A5D6   8  16   LDA $0001,Y
01:A5D9   8  16   CMP #$02
01:A5DB   8  16   BNE $01:A616      ; Require routine $02.
01:A5DD   8  16   LDA $0030,Y
01:A5E0   8  16   BNE $01:A616      ; Skip a nonzero receiver +$30.
01:A5E2   8  16   LDA $0A
01:A5E4   8  16   STA $0000         ; Put the source selector $0C in scratch.
01:A5E7   8  16   STZ $0001         ; Clear its high byte.
01:A5EA   8  16   REP #$20
01:A5EC  16  16   LDA $0028,Y       ; Read receiver +$28 as a word.
01:A5EF  16  16   AND #$00FF        ; Mask to its low byte.
01:A5F2  16  16   ASL A             ; Scale by two for the word directory.
01:A5F3  16  16   TAX
01:A5F4  16  16   LDA $06E4A5,X     ; Fetch the byte offset of the reaction row.
01:A5F8  16  16   CLC
01:A5F9  16  16   ADC $0000         ; Add the zero-extended projectile selector to that relative offset.
01:A5FC  16  16   TAX
01:A5FD  16  16   LDA $06E4A5,X     ; Read the cell from the same $06:E4A5 base.
01:A601  16  16   AND #$00FF        ; Mask to one byte. There is no coordinate or distance test in this loop.
```

### 01:A604

A zero reaction is ignored. Nonzero values are copied without masking off any flags.

```asm
; Source    M   X   Instruction       Interpretation
01:A604  16  16   BEQ $01:A616      ; Skip the writes if the byte is zero.
01:A606  16  16   SEP #$20
01:A608   8  16   STA $0033,Y       ; Store the reaction byte.
01:A60B   8  16   LDA $0002
01:A60E   8  16   STA $0030,Y       ; Copy $3C from scratch into the receiver gate.
01:A611   8  16   LDA #$06
01:A613   8  16   STA $0001,Y       ; Request primary state six. The receiver controls its subsequent behavior.
```

### 01:A616

Common stride reached with A in either width.

```asm
; Source    M   X   Instruction       Interpretation
01:A616   8  16   REP #$20          ; Force a word accumulator.
01:A618  16  16   TYA
01:A619  16  16   CLC
01:A61A  16  16   ADC $0010         ; Advance Y by the selected stride.
01:A61D  16  16   CMP $0014
01:A620  16  16   BCS $01:A625      ; Stop at or above the limit.
01:A622  16  16   TAY
01:A623  16  16   BRA $01:A5CF      ; Continue at the eligibility checks.
```

### 01:A625

Restore byte mode before the next range.

```asm
; Source    M   X   Instruction       Interpretation
01:A625  16  16   SEP #$30          ; Both register widths return to eight bits.
01:A627   8   8   RTS
```

### 01:A628

Third range converts selected small effects in place.

```asm
; Source    M   X   Instruction       Interpretation
01:A628   8   8   REP #$30
01:A62A  16  16   LDY #$1818        ; Begin at $1818.
01:A62D  16  16   SEP #$20
01:A62F   8  16   LDA $0000,Y
01:A632   8  16   BEQ $01:A660      ; Skip empty effects.
01:A634   8  16   BIT #$40
01:A636   8  16   BEQ $01:A660      ; Require bit six of occupancy.
01:A638   8  16   LDA $0001,Y
01:A63B   8  16   BEQ $01:A660      ; Require nonzero +$01.
01:A63D   8  16   LDA $0000,Y
01:A640   8  16   AND #$3F          ; Clear both high occupancy bits. There is no second check if this leaves zero.
01:A642   8  16   STA $0000,Y
01:A645   8  16   LDA $000A,Y
01:A648   8  16   STA $0010,Y       ; Save the original effect selector at +$10.
01:A64B   8  16   LDA #$07
01:A64D   8  16   STA $000A,Y       ; Replace it with effect selector $07.
01:A650   8  16   LDA $0A
01:A652   8  16   STA $000B,Y       ; Pass the source weapon selector as +$0B.
01:A655   8  16   LDA #$00
01:A657   8  16   STA $0001,Y       ; Clear initialization.
01:A65A   8  16   STA $0002,Y       ; Clear both following state bytes.
01:A65D   8  16   STA $0003,Y
01:A660   8  16   REP #$20
01:A662  16  16   TYA
01:A663  16  16   CLC
01:A664  16  16   ADC #$0020        ; Use the smaller $20-byte effect stride.
01:A667  16  16   CMP #$1D18
01:A66A  16  16   BCS $01:A66F      ; Stop before $1D18 after forty records.
01:A66C  16  16   TAY
01:A66D  16  16   BRA $01:A62D      ; Repeat without allocating a new slot.
```

### 01:A66F

Finish scanning before advancing the weapon animation.

```asm
; Source    M   X   Instruction       Interpretation
01:A66F  16  16   SEP #$30          ; Restore both widths.
01:A671   8   8   RTS
```

### 01:8CA4

Common facing helper, shown for word input.

```asm
; Source    M   X   Instruction       Interpretation
01:8CA4  16   8   PHP               ; Save flags and incoming widths. The first launch call uses byte A.
01:8CA5  16   8   REP #$20          ; Force a word test.
01:8CA7  16   8   BIT $10           ; BIT reads +$10 and +$11 together, placing bit six of +$11 in V.
01:8CA9  16   8   BVC $01:8CB1      ; No negation if that bit is clear.
01:8CAB  16   8   EOR #$FFFF        ; Complement the word.
01:8CAE  16   8   INC A             ; Add one to finish two-complement negation.
01:8CAF  16   8   PLP               ; Restore caller flags.
```

### 01:8CB0

Return after negation.

```asm
; Source    M   X   Instruction       Interpretation
01:8CB0  16   8   RTL               ; Byte callers consume only A low.
```

### 01:8CB1

Unchanged value case.

```asm
; Source    M   X   Instruction       Interpretation
01:8CB1  16   8   PLP               ; Restore caller flags before returning.
```

### 01:8CB2

Return without negation.

```asm
; Source    M   X   Instruction       Interpretation
01:8CB2  16   8   RTL               ; The facing bit was clear.
```

### 02:D7C2

Subtract two sign-extended acceleration operands before moving.

```asm
; Source    M   X   Instruction       Interpretation
02:D7C2   8   8   PHP               ; Save the caller status.
02:D7C3   8   8   REP #$20
02:D7C5  16   8   SEC
02:D7C6  16   8   LDA $1E
02:D7C8  16   8   AND #$00FF
02:D7CB  16   8   BIT #$0080        ; Test the sign bit of the low byte at +$1E.
02:D7CE  16   8   BEQ $02:D7D3
02:D7D0  16   8   ORA #$FF00        ; Sign-extend a negative byte.
02:D7D3  16   8   SBC $1C           ; Subtract velocity from the acceleration operand.
02:D7D5  16   8   EOR #$FFFF
02:D7D8  16   8   INC A
02:D7D9  16   8   STA $1C           ; Store the negation of that difference as the new vertical velocity.
02:D7DB  16   8   SEC
02:D7DC  16   8   LDA $1F
02:D7DE  16   8   AND #$00FF        ; Mask the horizontal acceleration to one byte.
02:D7E1  16   8   BIT #$0080
02:D7E4  16   8   BEQ $02:D7E9
02:D7E6  16   8   ORA #$FF00        ; Sign-extend negative values.
02:D7E9  16   8   SBC $1A           ; Subtract the old horizontal velocity.
02:D7EB  16   8   EOR #$FFFF
02:D7EE  16   8   INC A
02:D7EF  16   8   STA $1A           ; Negate and store. The launch sheds 32 subpixels per update before the post-movement clamp.
02:D7F1  16   8   BRA $02:D78F      ; Enter the motion helper after its PHP, reusing the saved status.
```

### 02:D78E

Apply 8.8 velocities to positions with sixteen integer bits and eight fractional bits.

```asm
; Source    M   X   Instruction       Interpretation
02:D78E   8  16   PHP               ; Save flags on the no-acceleration path.
02:D78F   8  16   REP #$21          ; Widen A and clear carry.
02:D791  16  16   LDA $04
02:D793  16  16   ADC $1A           ; Add horizontal velocity to the low position word.
02:D795  16  16   STA $04
02:D797  16  16   SEP #$20
02:D799   8  16   LDA #$00
02:D79B   8  16   BIT $1B           ; Test its sign.
02:D79D   8  16   BPL $02:D7A0
02:D79F   8  16   DEC A
02:D7A0   8  16   ADC $06           ; Add that sign extension and the retained carry to the high byte.
02:D7A2   8  16   STA $06
02:D7A4   8  16   REP #$20
02:D7A6  16  16   SEC
02:D7A7  16  16   LDA $07
02:D7A9  16  16   SBC $1C           ; Subtract vertical velocity from the low Y position word.
02:D7AB  16  16   STA $07
02:D7AD  16  16   SEP #$20
02:D7AF   8  16   STZ $0000
02:D7B2   8  16   BIT $1D           ; Test the vertical sign.
02:D7B4   8  16   BPL $02:D7B9
02:D7B6   8  16   DEC $0000
02:D7B9   8  16   LDA $09
02:D7BB   8  16   SBC $0000         ; Subtract the sign extension with the retained borrow.
02:D7BE   8  16   STA $09
02:D7C0   8  16   PLP               ; Restore caller widths.
```

### 02:D7C1

Return from either motion path.

```asm
; Source    M   X   Instruction       Interpretation
02:D7C1   8  16   RTL               ; Both entries have saved exactly one status byte.
```

### 02:D636

Visibility margin test controls the next field update.

```asm
; Source    M   X   Instruction       Interpretation
02:D636   8   8   REP #$20          ; Normalize accumulator width.
02:D638  16   8   SEC
02:D639  16   8   LDA $05
02:D63B  16   8   SBC $1E5D         ; Subtract camera X.
02:D63E  16   8   CLC
02:D63F  16   8   ADC #$0020
02:D642  16   8   CMP #$0140        ; Require unsigned X difference biased by 32 to be less than 320.
02:D645  16   8   BCS $02:D656
02:D647  16   8   SEC
02:D648  16   8   LDA $08
02:D64A  16   8   SBC $1E60         ; Subtract camera Y.
02:D64D  16   8   CLC
02:D64E  16   8   ADC #$0020
02:D651  16   8   CMP #$0120        ; Require unsigned Y difference biased by 32 to be less than 288.
02:D654  16   8   BCC $02:D65B      ; On success set the visible and output bits.
02:D656  16   8   SEP #$20
02:D658   8   8   STZ $0E           ; Failure clears the full visibility byte. The field checks it on a later update.
02:D65A   8   8   RTL
```

### 02:D65B

Visible result before the output queue dispatch.

```asm
; Source    M   X   Instruction       Interpretation
02:D65B  16   8   SEP #$20
02:D65D   8   8   LDA #$81
02:D65F   8   8   STA $0E           ; Set +$0E to $81, leaving one when the next weapon dispatch clears bit seven.
02:D661   8   8   SEP #$30          ; Normalize the index width.
```

### 02:D933

Retirement clears four words and leaves data in the released record.

```asm
; Source    M   X   Instruction       Interpretation
02:D933   8   8   REP #$20
02:D935  16   8   STZ $00           ; Clear occupancy and primary state.
02:D937  16   8   STZ $02           ; Clear phase and the following byte.
02:D939  16   8   STZ $0E           ; Clear visibility and animation flags.
02:D93B  16   8   STZ $2C           ; Clear the word at +$2C. Neither the collision pointer nor the field timer is erased.
02:D93D  16   8   SEP #$20
02:D93F   8   8   RTL               ; Return to the weapon bridge.
```

### 04:A44A

One player-side allocation route, with the player as direct page.

```asm
; Source    M   X   Instruction       Interpretation
04:A44A   8   8   JSL $02D8C4       ; Look for an empty weapon slot using a word X result.
```

### 04:A44E

Only successful allocation and selection reach activation.

```asm
; Source    M   X   Instruction       Interpretation
04:A44E   8  16   BNE $04:A4C5      ; Branch away on pool exhaustion.
04:A450   8  16   JSR $A4CA         ; Resolve the weapon ID into the available record.
04:A453   8  16   BEQ $04:A4C5      ; A zero result leaves it inactive.
04:A455   8  16   INC A
04:A456   8  16   STA $1F1E         ; Record the incremented selector.
04:A459   8  16   JSR $B829         ; Run the shared firing helper.
04:A45C   8  16   BIT $87
04:A45E   8  16   BVC $04:A470
04:A460   8  16   LDA #$40
04:A462   8  16   TRB $87
04:A464   8  16   LDA $33
04:A466   8  16   CMP #$12
04:A468   8  16   BEQ $04:A470
04:A46A   8  16   LDA #$03
04:A46C   8  16   JSL $01802B       ; Submit the conditional control request.
04:A470   8  16   LDA $3D
04:A472   8  16   BNE $04:A4C5      ; A nonzero player +$3D also bypasses the activation writes.
04:A474   8  16   INC $35           ; Increment player +$35 at $0A0D.
04:A476   8  16   INC $0000,X       ; Activate the weapon slot.
04:A479   8  16   STZ $0018,X       ; Clear the per-shot byte.
04:A47C   8  16   LDA $59
04:A47E   8  16   BEQ $04:A485
04:A480   8  16   LDA $A9
04:A482   8  16   STA $0018,X
04:A485   8  16   LDY #$0000
04:A488   8  16   LDA $33
04:A48A   8  16   BNE $04:A48E      ; A nonzero player selection leaves Y at zero.
04:A48C   8  16   LDY $B6
04:A48E   8  16   TYA
04:A48F   8  16   STA $000B,X       ; Write this low byte to the shot parameter.
```

### 02:D8C4

Find the first unoccupied word in the weapon pool.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C4   8   8   REP #$30
02:D8C6  16  16   LDX #$10D8        ; Begin at $10D8.
02:D8C9  16  16   LDA $0000,X
02:D8CC  16  16   BEQ $02:D8C1      ; A zero word branches to a shared success exit.
02:D8CE  16  16   TXA
02:D8CF  16  16   CLC
02:D8D0  16  16   ADC #$0040        ; Step $40 bytes.
02:D8D3  16  16   TAX
02:D8D4  16  16   CPX #$1318        ; Exclude $1318.
02:D8D7  16  16   BCC $02:D8C9
02:D8D9  16  16   SEP #$20
02:D8DB   8  16   LDA #$01          ; Return a nonzero byte on failure.
02:D8DD   8  16   RTL
```

### 02:D8C1

Common allocation success exit.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C1  16  16   SEP #$22          ; Force Z set and byte A, leaving X wide.
02:D8C3   8  16   RTL
```

### 04:A4CA

Check the player fields before selecting a free weapon record.

```asm
; Source    M   X   Instruction       Interpretation
04:A4CA   8  16   LDA $59
04:A4CC   8  16   BEQ $04:A4F7      ; Values zero and one of player +$59 bypass the later restrictions.
04:A4CE   8  16   CMP #$01
04:A4D0   8  16   BEQ $04:A4F7
04:A4D2   8  16   LDA $33           ; Test the selected weapon.
04:A4D4   8  16   BEQ $04:A4F7
04:A4D6   8  16   CMP #$04
04:A4D8   8  16   BEQ $04:A4F0
04:A4DA   8  16   CMP #$10
04:A4DC   8  16   BEQ $04:A4F0
04:A4DE   8  16   CMP #$06
04:A4E0   8  16   BEQ $04:A4F3
04:A4E2   8  16   CMP #$12
04:A4E4   8  16   BEQ $04:A4F3
04:A4E6   8  16   LDA $35
04:A4E8   8  16   BNE $04:A4F0      ; With selection $0C on this path a nonzero active count rejects the request.
04:A4EA   8  16   LDA $7D
04:A4EC   8  16   ORA $AA
04:A4EE   8  16   BEQ $04:A4F7      ; Both additional fields must be clear to continue on that path.
04:A4F0   8  16   LDA #$00          ; Return zero for rejection.
04:A4F2   8  16   RTS
```

### 04:A4F3

Prepare a default selector, then overwrite it for a special weapon.

```asm
; Source    M   X   Instruction       Interpretation
04:A4F3   8  16   LDA $3C
04:A4F5   8  16   BNE $04:A4F0
04:A4F7   8  16   TXY               ; Preserve the free-record index in Y.
04:A4F8   8  16   LDA $B6
04:A4FA   8  16   ASL A
04:A4FB   8  16   ASL A
04:A4FC   8  16   STA $0006
04:A4FF   8  16   LDA $59
04:A501   8  16   LSR A
04:A502   8  16   CLC
04:A503   8  16   ADC $0006
04:A506   8  16   TAX
04:A507   8  16   LDA $B336,X
04:A50A   8  16   STA $000A,Y       ; Store the preliminary selector.
04:A50D   8  16   BNE $04:A51C
04:A50F   8  16   LDA $55
04:A511   8  16   BEQ $04:A51C
04:A513   8  16   LDA $63
04:A515   8  16   BNE $04:A51C
04:A517   8  16   LDA #$06
04:A519   8  16   STA $000A,Y
04:A51C   8  16   LDA #$00
04:A51E   8  16   STA $0012,Y
04:A521   8  16   LDA $33
04:A523   8  16   BEQ $04:A54A      ; Selection zero keeps the preliminary value.
04:A525   8  16   SEP #$20
04:A527   8  16   LDA $AC
04:A529   8  16   BIT #$08
04:A52B   8  16   BNE $04:A534      ; Bit three set bypasses the debit helper and uses existing scratch.
04:A52D   8  16   LDA $59
04:A52F   8  16   JSR $A55A         ; Check energy and select the charge-row offset.
04:A532   8  16   BCS $04:A553      ; Carry set skips the normal selector write.
04:A534   8  16   LDA $33
04:A536   8  16   CMP #$12
04:A538   8  16   BEQ $04:A54A
04:A53A   8  16   LDA $33
04:A53C   8  16   LSR A             ; Halve the even selection byte.
04:A53D   8  16   CLC
04:A53E   8  16   ADC $0004         ; Add the row displacement, normally zero for ordinary fire.
04:A541   8  16   TAX
04:A542   8  16   LDA $B38B,X       ; With X equal to six, $06:B391 contains $0C. The charged row at $06:B39C contains $15.
04:A545   8  16   BMI $04:A553      ; Negative table entries skip the write.
04:A547   8  16   STA $000A,Y       ; Install the selected controller ID in the free weapon record.
04:A54A   8  16   LDA #$00
04:A54C   8  16   STA $0012,Y
04:A54F   8  16   LDA $000A,Y       ; Reload the installed byte.
04:A552   8  16   TYX               ; Recover X from Y.
04:A553   8  16   SEP #$20
04:A555   8  16   RTS
```

### 04:A55A

Energy helper also selects ordinary or charged weapon rows.

```asm
; Source    M   X   Instruction       Interpretation
04:A55A   8  16   PHY
04:A55B   8  16   PHP               ; Save caller status for both exits.
04:A55C   8  16   REP #$20
04:A55E  16  16   SEP #$10
04:A560  16   8   AND #$00FF
04:A563  16   8   STA $0006         ; Save the original charge choice.
04:A566  16   8   LDX $0A0B         ; Read the weapon selection at player +$33.
04:A569  16   8   BEQ $04:A5D0
04:A56B  16   8   LDA $B352,X       ; Read the normal energy cost.
04:A56E  16   8   STA $0002
04:A571  16   8   LDA $1FD1
04:A574  16   8   AND #$0005
04:A577  16   8   CMP #$0005
04:A57A  16   8   BNE $04:A57F
04:A57C  16   8   LSR $0002         ; Halve it when both tested equipment bits are present.
04:A57F  16   8   LDA $1FB9,X
04:A582  16   8   AND #$3FFF
04:A585  16   8   BEQ $04:A5D4      ; A zero balance goes to the failed exit.
04:A587  16   8   SEC
04:A588  16   8   SBC $0002
04:A58B  16   8   BPL $04:A590      ; Clamp a negative remainder to zero.
04:A58D  16   8   LDA #$0000
04:A590  16   8   ORA #$C000
04:A593  16   8   STA $1FB9,X
04:A596  16   8   STZ $0004         ; Clear the weapon row displacement for an ordinary launch.
04:A599  16   8   LDA $0006
04:A59C  16   8   AND #$00FF
04:A59F  16   8   CMP #$0004
04:A5A2  16   8   BNE $04:A5D0      ; Only charge value four reaches the extra debit.
04:A5A4  16   8   LDA $B368,X       ; Read the additional cost.
04:A5A7  16   8   STA $0002
04:A5AA  16   8   LDA $1FD1
04:A5AD  16   8   BIT #$0001
04:A5B0  16   8   BEQ $04:A5B5
04:A5B2  16   8   LSR $0002
04:A5B5  16   8   LDA $1FB9,X
04:A5B8  16   8   AND #$3FFF
04:A5BB  16   8   SEC
04:A5BC  16   8   SBC $0002
04:A5BF  16   8   BPL $04:A5C4
04:A5C1  16   8   LDA #$0000
04:A5C4  16   8   ORA #$C000
04:A5C7  16   8   STA $1FB9,X
04:A5CA  16   8   LDA #$000B
04:A5CD  16   8   STA $0004         ; Set displacement eleven for the charged row.
04:A5D0  16   8   PLP               ; Restore caller status.
```

### 04:A5D1

Debit success.

```asm
; Source    M   X   Instruction       Interpretation
04:A5D1   8  16   PLY
04:A5D2   8  16   CLC               ; Clear carry to allow selection.
04:A5D3   8  16   RTS
```

### 04:A5D4

Debit failure.

```asm
; Source    M   X   Instruction       Interpretation
04:A5D4  16   8   PLP               ; Restore caller status.
```

### 04:A5D5

Debit rejection flags.

```asm
; Source    M   X   Instruction       Interpretation
04:A5D5   8  16   PLY
04:A5D6   8  16   SEP #$03          ; Set carry and zero together.
04:A5D8   8  16   RTS
```

### 01:8B99

Launch uses the shared pose-dependent origin helper.

```asm
; Source    M   X   Instruction       Interpretation
01:8B99   8   8   STZ $0004         ; Clear absolute scratch $0004.
01:8B9C   8   8   JSR $8BA0         ; Resolve offsets with the shot as D.
01:8B9F   8   8   RTL
```

### 01:8BA0

Preserve the shot address as a word index and select a player-pose directory.

```asm
; Source    M   X   Instruction       Interpretation
01:8BA0   8   8   PHD
01:8BA1   8   8   REP #$30
01:8BA3  16  16   TDC
01:8BA4  16  16   TAX               ; Keep the destination slot in X.
01:8BA5  16  16   LDA #$0000
01:8BA8  16  16   TCD               ; Set D to zero for scratch.
01:8BA9  16  16   LDA $0A8E
01:8BAC  16  16   AND #$00FF
01:8BAF  16  16   BEQ $01:8BC4      ; Select the second pair when $0A8E low is zero.
01:8BB1  16  16   LDA #$0039
01:8BB4  16  16   STA $12           ; Set the directory bank to $39.
01:8BB6  16  16   STA $16
01:8BB8  16  16   LDA #$9161
01:8BBB  16  16   STA $10           ; Use $39:9161 for the index bytes.
01:8BBD  16  16   LDA #$91D9
01:8BC0  16  16   STA $14           ; Use $39:91D9 for the offsets.
01:8BC2  16  16   BRA $01:8BD5      ; Join the lookup.
```

### 01:8BC4

Default player-pose pair and shared lookup.

```asm
; Source    M   X   Instruction       Interpretation
01:8BC4  16  16   LDA #$0039
01:8BC7  16  16   STA $12
01:8BC9  16  16   STA $16
01:8BCB  16  16   LDA #$9000
01:8BCE  16  16   STA $10           ; Use $39:9000 for the index bytes.
01:8BD0  16  16   LDA #$9064
01:8BD3  16  16   STA $14           ; Use $39:9064 for the offsets.
01:8BD5  16  16   LDA $09EF
01:8BD8  16  16   AND #$007F        ; Mask player pose to seven bits.
01:8BDB  16  16   TAY
01:8BDC  16  16   LDA [$10],Y       ; Read the offset index.
01:8BDE  16  16   AND #$00FF
01:8BE1  16  16   TAY
01:8BE2  16  16   BNE $01:8BE7      ; A nonzero entry supplies a coordinate pair.
01:8BE4  16  16   SEC
01:8BE5  16  16   BRA $01:8C20      ; A zero entry skips both position writes and returns carry set. The launcher does not branch on it.
```

### 01:8BE7

Read vertical then horizontal offsets. Coordinates change only at integer precision.

```asm
; Source    M   X   Instruction       Interpretation
01:8BE7  16  16   LDA [$14],Y
01:8BE9  16  16   AND #$00FF
01:8BEC  16  16   BIT #$0080
01:8BEF  16  16   BEQ $01:8BF4
01:8BF1  16  16   ORA #$FF00        ; Sign-extend the vertical byte.
01:8BF4  16  16   STA $02
01:8BF6  16  16   BIT $03
01:8BF8  16  16   BMI $01:8C01      ; Test the sign in word $03, whose high byte was cleared by the wrapper.
01:8BFA  16  16   CLC
01:8BFB  16  16   ADC $09E0
01:8BFE  16  16   STA $0008,X       ; Write player Y plus offset.
01:8C01  16  16   INY
01:8C02  16  16   LDA [$14],Y
01:8C04  16  16   AND #$00FF
01:8C07  16  16   BIT #$0080
01:8C0A  16  16   BEQ $01:8C0F
01:8C0C  16  16   ORA #$FF00        ; Sign-extend the horizontal byte.
01:8C0F  16  16   BIT $0010,X
01:8C12  16  16   BVC $01:8C18      ; Negate it only when slot +$11 bit six is set.
01:8C14  16  16   EOR #$FFFF
01:8C17  16  16   INC A
01:8C18  16  16   CLC
01:8C19  16  16   ADC $09DD
01:8C1C  16  16   STA $0005,X       ; Write player X plus the adjusted offset.
01:8C1F  16  16   CLC
01:8C20  16  16   SEP #$30          ; Restore byte widths.
01:8C22   8   8   PLD               ; Recover D.
01:8C23   8   8   RTS
```

### 04:D308

Set up player-relative direction scratch.

```asm
; Source    M   X   Instruction       Interpretation
04:D308   8   8   PHP
04:D309   8   8   REP #$20
04:D30B  16   8   LDA $05
04:D30D  16   8   STA $0000         ; Copy current X.
04:D310  16   8   LDA $08
04:D312  16   8   STA $0002         ; Copy current Y.
04:D315  16   8   LDA $09DD
04:D318  16   8   STA $0004         ; Copy player X.
04:D31B  16   8   LDA $09E0
04:D31E  16   8   STA $0006         ; Copy player Y.
04:D321  16   8   BRA $04:D326      ; Skip the alternate entry which saves its own status.
```

### 04:D326

Construct a direction index from the signs, dominant axis and quantized slope.

```asm
; Source    M   X   Instruction       Interpretation
04:D326  16   8   SEP #$10
04:D328  16   8   PHD
04:D329  16   8   LDA #$0000
04:D32C  16   8   TCD               ; Use direct page zero.
04:D32D  16   8   LDX #$00
04:D32F  16   8   LDA $04
04:D331  16   8   SEC
04:D332  16   8   SBC $00           ; Compute player X minus shot X.
04:D334  16   8   STA $08
04:D336  16   8   BPL $04:D344
04:D338  16   8   EOR #$FFFF
04:D33B  16   8   INC A
04:D33C  16   8   STA $08
04:D33E  16   8   TXA
04:D33F  16   8   CLC
04:D340  16   8   ADC #$0020        ; Add $20 for a negative X difference after taking the magnitude.
04:D343  16   8   TAX
04:D344  16   8   LDA $02
04:D346  16   8   SEC
04:D347  16   8   SBC $06           ; Compute shot Y minus player Y.
04:D349  16   8   STA $0A
04:D34B  16   8   BPL $04:D359
04:D34D  16   8   EOR #$FFFF
04:D350  16   8   INC A
04:D351  16   8   STA $0A
04:D353  16   8   TXA
04:D354  16   8   CLC
04:D355  16   8   ADC #$0010        ; Add $10 for a negative Y difference.
04:D358  16   8   TAX
04:D359  16   8   LDA $0A
04:D35B  16   8   CMP $08
04:D35D  16   8   BCS $04:D36D      ; Keep larger Y magnitudes in place.
04:D35F  16   8   PHA
04:D360  16   8   LDA $08
04:D362  16   8   STA $0A
04:D364  16   8   PLA
04:D365  16   8   STA $08
04:D367  16   8   TXA
04:D368  16   8   CLC
04:D369  16   8   ADC #$0008        ; A swap for a larger X magnitude adds eight.
04:D36C  16   8   TAX
04:D36D  16   8   LDA $08
04:D36F  16   8   ASL A             ; Multiply the smaller magnitude by eight.
04:D370  16   8   ASL A
04:D371  16   8   ASL A
04:D372  16   8   STA $08
04:D374  16   8   LDA $0A
04:D376  16   8   ASL A             ; Double the larger magnitude.
04:D377  16   8   STA $0C
04:D379  16   8   LDY #$04          ; Limit the slope search to four increments.
04:D37B  16   8   LDA $0A
04:D37D  16   8   CMP $08
04:D37F  16   8   BCS $04:D38C      ; Stop when the current odd multiple meets or exceeds the scaled smaller magnitude.
04:D381  16   8   LDA $0A
04:D383  16   8   CLC
04:D384  16   8   ADC $0C
04:D386  16   8   STA $0A
04:D388  16   8   INX               ; Advance the table index.
04:D389  16   8   DEY
04:D38A  16   8   BNE $04:D37B
04:D38C  16   8   PLD               ; Restore D.
04:D38D  16   8   SEP #$20
04:D38F   8   8   LDA $B42C,X       ; Return the direction byte at $06:B42C plus X.
04:D392   8   8   PLP               ; Restore status.
```

### 04:D393

Return direction to the shot.

```asm
; Source    M   X   Instruction       Interpretation
04:D393   8   8   RTL               ; The caller scales this byte by four.
```

### 80:F830

Long-call bridge in bank $80, mirrored in bank zero.

```asm
; Source    M   X   Instruction       Interpretation
80:F830   8   8   JSL $01A3CD       ; Enter the controller in bank $01.
80:F834   8   8   RTS               ; Return to the calling pool scan.
```

## Sources

- `docs/parity/x3-gravity-well/README.md`
- `EnemyExtractor/RomImage.cs`
- `XSharp/Engine/Players/X3GravityWellControl.cs`
- `XSharp/Engine/Entities/Weapons/X3GravityWellWeapon.cs`
- `XSharp.Tests/GravityWellReceiverTests.cs`

## Open questions

- The captured player route shows one way to emit the ordinary weapon. The charged selector $15, other firing routes and special handlers that change the firing prerequisites remain outside this trace.
- XSharp StepOrdinary uses target plus one for the opening test and a prior visibility flag for expiry. The native equality includes the SBC carry at coordinate wrap. The branch trace does not establish runtime equivalence at those edges.
- The field loop writes requests into two fixed ranges regardless of distance and converts eligible small effects separately. X3GravityWellWeapon uses engine entities. Parity of pool limits, scan order and all receiver-specific reactions remains unverified.
- The animation marker, player-overlap helper and control requests are described by their caller contracts. This static review does not measure animation durations or playback.
