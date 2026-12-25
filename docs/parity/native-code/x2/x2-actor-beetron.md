# X2 — Beetron linked encounter and terrain exits

X2 USA, SHA-1 637079014421563283cded6aeaa0604597b2e33c. Stage 04 has two $22 placements. Beetron allocates two type 1 companions, then waits for a horizontal player contact with $33. A rightward charge reaching terrain $33 releases both companions and selects one of three six-cell foreground changes by Y. An ordinary collision instead reverses the full speed and waits for two animation events. Expiry enters a separate 180-update departure with a different marker release. These encounter routes extend beyond the standalone managed controller.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Beetron direct page | +$00 | 1 | Parent occupancy in a type 3 record. Fifteen slots at $0D18 through $1098 with a 64-byte stride. | `00:D1C9`, `00:D1D8`, `00:D1DB` |
| Beetron direct page | +$01 | 1 | Primary byte displacement: zero for setup, two for active control, four for departure. | `07:D0B6`, `07:D10B`, `07:D1B1`, `07:D213`, `07:D37B` |
| Beetron direct page | +$02 | 1 | Action byte used by each primary table. Active $04 is the attack and $06 is the special terrain branch. | `07:D0C1`, `07:D10F`, `07:D16D`, `07:D1CF`, `07:D230`, `07:D258`, `07:D421` |
| Beetron direct page | +$03 | 1 | Even byte displacement in a nested action. Charge uses zero through eight in steps of two. | `07:D30F`, `07:D341`, `07:D372`, `07:D400`, `07:D452`, `07:D478` |
| Beetron direct page | +$05 | 2 | Integer actor X in pixels. Placement X is saved before the activation test. Parent copies omit the fractional byte. | `07:D0FF`, `07:D155`, `07:D23D`, `07:D5EA`, `07:D698` |
| Beetron direct page | +$08 | 2 | Integer actor Y in pixels, increasing downward. Setup overwrites it with camera Y minus 32 after activation. | `07:D0F7`, `07:D188`, `07:D245`, `07:D5EF`, `07:D6A7` |
| Beetron direct page | +$0A | 1 | Type 3 ID $22, doubled for the bank-local dispatch word. | `00:D221`, `00:D223` |
| Beetron direct page | +$0F | 1 | Animation status. Bit seven gates the start of charge and two separate recovery waits. | `07:D344`, `07:D42F`, `07:D455` |
| Beetron direct page | +$11 | 1 | Flags ORed with $40 on entry. Mask $F1 passes selected bits to the children. | `07:D0D4`, `07:D133`, `07:D135`, `07:D1CA`, `07:D41D` |
| Beetron direct page | +$1A | 2 | Signed horizontal velocity in subpixels per update. The ordinary collision negates it before any post-movement cap. | `07:D18A`, `07:D360`, `07:D39D`, `07:D3BC`, `07:D3C2`, `07:D426` |
| Beetron direct page | +$1C | 2 | Signed vertical velocity in subpixels per update. Positive values move upward. | `07:D18C`, `07:D252`, `07:D2E0`, `07:D2EB`, `07:D362` |
| Beetron direct page | +$1E | 1 | Vertical acceleration magnitude. Eight during tracking and zero during charge. | `07:D192`, `07:D36A`, `07:D468` |
| Beetron direct page | +$1F | 1 | Horizontal acceleration magnitude. $18 during charge and rebound. | `07:D194`, `07:D36E`, `07:D464` |
| Beetron direct page | +$20 | 2 | Current interaction descriptor offset, initialized to $C928. | `07:D0F5` |
| Beetron direct page | +$2B | 1 | Terrain contact bits. Right $01 after the charge sweep selects the material test. Vertical bits $0C stop alternate tracking. | `07:D299`, `07:D38E`, `07:D390` |
| Beetron direct page | +$2C | 1 | Interaction byte. Any low-seven-bit result redirects tracking to the alternate action. | `07:D220`, `07:D222`, `07:D2B5` |
| Beetron direct page | +$2D | 1 | Contact result. Equality with $33 selects the special exit after a right-side hit. | `07:D3B4`, `07:D3B6` |
| Beetron direct page | +$33 | 1 | Action timer. Charge begins at 120, and expiry is checked before displacement. Upon entering primary $04 action zero, the old charge timer becomes a 180-update movement timer. | `07:D368`, `07:D375`, `07:D534`, `07:D5AB` |
| Beetron direct page | +$34 | 1 | Setup allocation count reused as an effect attempt counter. A word read includes adjacent +$35 but the AND mask discards it. Burst countdown from six through zero, followed on special impact by an independent 16-attempt countdown. | `07:D0EE`, `07:D14C`, `07:D14F`, `07:D164`, `07:D3CA`, `07:D3F8`, `07:D71E`, `07:D75C`, `07:D4C9`, `07:D514` |
| Beetron direct page | +$35 | 1 | Saved orientation and flag byte reapplied before dispatch. | `07:D0D6`, `07:D1C8` |
| Beetron direct page | +$36 | 2 | Address of the first type 1 record. The parent stores it by indexed STX with Y=0. | `07:D153`, `07:D1A0`, `07:D32F`, `07:D405`, `07:D415`, `07:D5E6` |
| Beetron direct page | +$38 | 2 | Address of the second record, stored with Y=2 and synchronized first. | `07:D153`, `07:D1A5`, `07:D27E`, `07:D336`, `07:D40D`, `07:D417`, `07:D5E6` |
| Beetron direct page | +$3A | 1 | Vertical direction selector in tracking, repurposed in the material-specific action. | `07:D198`, `07:D25F`, `07:D26C`, `07:D2C9`, `07:D2F2`, `07:D474` |
| Beetron direct page | +$3B | 1 | Prior direction used for link updates. The negative interaction route repurposes it as a later burst flag. | `07:D235`, `07:D275`, `07:D28A`, `07:D1FF`, `07:D207` |
| Beetron direct page | +$3C | 2 | Original placement Y minus $0140, the reference for the alternate vertical action. | `07:D0FD`, `07:D2CF`, `07:D2F8` |
| Beetron direct page | +$3E | 1 | Local flags. Bit $02 marks the attack, bit $01 is set when actual charge begins. | `07:D19A`, `07:D32D`, `07:D34B`, `07:D436`, `07:D45C` |
| Linked type 1 record | +$0B | 1 | Companion parameter. Starts at $11 or $12 and changes independently of parent animation. | `07:D130`, `07:D280`, `07:D333`, `07:D33A`, `07:D359`, `07:D444`, `07:D44B` |
| Low WRAM | $0A03 | 1 | Player contact byte. At least one of bits zero and one is required for activation. | `07:D170`, `07:D173` |
| Low WRAM | $0A05 | 1 | Player terrain byte. The activation condition requires $33, independently of the later Beetron terrain test. | `07:D177`, `07:D17A` |
| Low WRAM | $1F5E | 4 | Shared original integer X and Y words. The special bounds helper checks both absolute differences against $0300. | `07:D101`, `07:D106`, `07:D672`, `07:D683` |
| ROM $04:DE24 | +$08 | 2 | Stage 04 supplies a relative byte displacement of $007A. Add the selector times two and then add the directory base to locate an absolute pointer word. | `2A:A82F`, `2A:A833` |
| ROM $04:E1E6 | +$00 | 27 | Three consecutive nine-byte foreground records, each header $01, control $8D, two coordinate words, a relative source word and a zero terminator. The six target Y coordinates start at 1264, 1520 or 2704 with stride 16 and fixed X 1776, 1776 or 384. | `2A:A847`, `2A:A873`, `2A:A893`, `2A:A89C`, `2A:A8A5`, `2A:A8D9` |
| ROM $06:C95A | +$00 | 35 | Seven packed five-byte burst rows. Each contains a parameter and two signed 16-bit pixel displacements. In order they are $C4 (-18,5), $C5 (9,-7), $C6 (0,8), $C7 (42,0), $C8 (48,0), $CB (-8,-24) and $CA (-16,-8). | `07:D738`, `07:D743`, `07:D74C`, `07:D75B`, `07:D75E` |
| ROM $06:C97D | +$00 | 12 | Three pairs of integer pixel words indexed by the same Y band as the map records. X and Y origins are (1784,1288), (1784,1544), (392,2728). Each pair equals its map start plus (8,24). | `07:D4B5`, `07:D4B9`, `07:D4BF` |
| Low WRAM | $09D6 | 2 | Random state advanced once per successful column placement. Only its low nibble contributes to the X offset. | `07:D4EB`, `07:D4EE`, `08:CB45`, `08:CB50`, `08:CB57` |
| Beetron direct page | +$0C | 2 | Offset of the marker status in WRAM bank $7E. The direct release path clears a nonzero link target. Timed release skips that write. | `00:DB4F`, `00:DB58`, `07:D5D5`, `07:D5DC` |
| Linked type 1 record | +$03 | 1 | A visibility gate for action $0C. Setup leaves it clear, contact sets one, and timed departure alternates the first link according to $09CC. | `07:D147`, `07:D1A2`, `07:D1A7`, `07:D5B3`, `07:D5BD`, `03:EBAA` |
| Linked type 1 record | +$02 | 1 | Beetron assigns $0C before the companion runs. The separate companion dispatcher reads the raw offset on later visits. | `07:D144`, `03:EB03` |
| Beetron direct page | +$27 | 1 | Health and a high flag. Initialization sets $30. A zero or negative subtraction can produce the $FF return value consumed by the active tail. | `07:D0E4`, `08:DAFF`, `08:DB09`, `08:DB28`, `08:DB36` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `07:D0BB` | `C1 D0` | `07` | `07:D0C1` | `07:D0B8` | State $00 prepares the encounter and links. |
| `07:D0BD` | `B8 D1` | `07` | `07:D1B8` | `07:D0B8` | State $02 runs active behavior. |
| `07:D0BF` | `27 D5` | `07` | `07:D527` | `07:D0B8` | State $04 handles departure, timeout and retirement routes. |
| `07:D0C6` | `CC D0` | `07` | `07:D0CC` | `07:D0C3` | Initialize the parent. |
| `07:D0C8` | `12 D1` | `07` | `07:D112` | `07:D0C3` | Allocate a single linked slot per successful visit. |
| `07:D0CA` | `70 D1` | `07` | `07:D170` | `07:D0C3` | Wait for the player contact predicate. |
| `07:D216` | `1E D2` | `07` | `07:D21E` | `07:D1D1` | Action $00, align or transition on contact. |
| `07:D218` | `88 D2` | `07` | `07:D288` | `07:D1D1` | Action $02, secondary vertical control. |
| `07:D21A` | `0F D3` | `07` | `07:D30F` | `07:D1D1` | Action $04, attack and ordinary rebound. |
| `07:D21C` | `7B D4` | `07` | `07:D47B` | `07:D1D1` | Action $06, special terrain aftermath. |
| `00:FBD2` | `08 FD` | `00` | `00:FD08` | `00:D225` | Type 3 ID $22. Bank $00 and bank $80 map the same word in this image. |
| `07:D2C3` | `C7 D2` | `07` | `07:D2C7` | `07:D28E` | Initial ascent toward spawn Y minus 320. |
| `07:D2C5` | `F0 D2` | `07` | `07:D2F0` | `07:D28E` | Vertical adjustment around the stored reference. |
| `07:D317` | `21 D3` | `07` | `07:D321` | `07:D311` | Initialize attack and linked actors. |
| `07:D319` | `44 D3` | `07` | `07:D344` | `07:D311` | Wait for the first animation completion. |
| `07:D31B` | `75 D3` | `07` | `07:D375` | `07:D311` | Run the charge countdown, movement and wall check. |
| `07:D31D` | `26 D4` | `07` | `07:D426` | `07:D311` | Reverse motion and wait for the impact animation. |
| `07:D31F` | `55 D4` | `07` | `07:D455` | `07:D311` | Await completion of the recovery animation. |
| `00:FD09` | `B6 D0 07` | encoded | `07:D0B6` | `00:FD08` | Beetron actor entry. |
| `07:D0CD` | `22 DA 00` | encoded | `00:DA22` | `07:D0CC` | Common type 3 defaults. |
| `07:D117` | `97 DA 00` | encoded | `00:DA97` | `07:D116` | Attempt one linked allocation. |
| `07:D1AD` | `E0 D5` | `07` | `07:D5E0` | `07:D1AC` | Synchronize companion positions. |
| `07:D1BF` | `95 D6` | `07` | `07:D695` | `07:D1BE` | Ordinary camera-relative bounds. |
| `07:D1C4` | `70 D6` | `07` | `07:D670` | `07:D1C3` | Alternate bounds from saved coordinates. |
| `07:D26F` | `2B D6` | `07` | `07:D62B` | `07:D26E` | Standard tracking integrator. |
| `07:D315` | `E0 D5` | `07` | `07:D5E0` | `07:D314` | Synchronize any remaining links after the attack. |
| `07:D383` | `74 D9 00` | encoded | `00:D974` | `07:D382` | Charge integrator. |
| `07:D38B` | `5E CD 08` | encoded | `08:CD5E` | `07:D38A` | Sweep before the velocity cap. |
| `07:D3CD` | `97 DA 00` | encoded | `00:DA97` | `07:D3CC` | Ordinary impact slot attempt. |
| `07:D42B` | `3A D9 00` | encoded | `00:D93A` | `07:D42A` | Integrate the rebound. |
| `07:D52C` | `32 D5` | `07` | `07:D532` | `07:D529` | Timed path initialization after charge expiry or a negative interaction. |
| `07:D52E` | `58 D5` | `07` | `07:D558` | `07:D529` | Timed motion and countdown. |
| `07:D530` | `D9 D5` | `07` | `07:D5D9` | `07:D529` | Direct removal after a bounds rejection or special completion. |
| `00:F673` | `2B F7` | `00` | `00:F72B` | `00:D01C` | Type 1 ID $10 from the two persistent links. |
| `00:F6A9` | `AE F7` | `00` | `00:F7AE` | `00:D01C` | Type 1 ID $2B from the impact and departure attempts. |
| `00:F72C` | `C3 EA 03` | encoded | `03:EAC3` | `00:F72B` | Persistent companion handler. |
| `00:F7AF` | `68 F0 01` | encoded | `01:F068` | `00:F7AE` | Impact record handler. |
| `07:D48A` | `17 D7` | `07` | `07:D717` | `07:D489` | Seven independent burst attempts. |
| `07:D4AC` | `00 A8 2A` | encoded | `2A:A800` | `07:D4AB` | Stage change from the unsigned Y band. |
| `07:D4CC` | `97 DA 00` | encoded | `00:DA97` | `07:D4CB` | Attempt the next column effect. |
| `07:D4E8` | `42 CB 08` | encoded | `08:CB42` | `07:D4E7` | Advance once per successful column effect. |
| `07:D51B` | `F0 E0 08` | encoded | `08:E0F0` | `07:D51A` | Request encounter feedback after the column attempts. |
| `07:D559` | `19 D9 00` | encoded | `00:D919` | `07:D558` | Timed departure integrator. |
| `07:D565` | `E0 D5` | `07` | `07:D5E0` | `07:D564` | Synchronize the remaining companion. |
| `07:D5A6` | `0B E1 08` | encoded | `08:E10B` | `07:D5A5` | Submit the periodic departure effect parameters. |
| `07:D5C6` | `FE D6` | `07` | `07:D6FE` | `07:D5C5` | Clean up timed departure links. |
| `07:D5CD` | `17 D7` | `07` | `07:D717` | `07:D5CC` | Optional burst at expiry. |
| `07:D5D6` | `5C DB 00` | encoded | `00:DB5C` | `07:D5D5` | Timed release retains the source marker status. |
| `07:D5DA` | `FE D6` | `07` | `07:D6FE` | `07:D5D9` | Direct release of linked records. |
| `07:D5DD` | `4B DB 00` | encoded | `00:DB4B` | `07:D5DC` | Release the event link on the direct removal path. |
| `07:D724` | `97 DA 00` | encoded | `00:DA97` | `07:D723` | Attempt each row of the packed burst. |
| `04:DE9E` | `E6 E1` | `04` | `04:E1E6` | `2A:A833` | Selector zero. X 1776 and Y 1264. |
| `04:DEA0` | `EF E1` | `04` | `04:E1EF` | `2A:A833` | Selector one. X 1776 and Y 1520. |
| `04:DEA2` | `F8 E1` | `04` | `04:E1F8` | `2A:A833` | Selector two. X 384 and Y 2704. |
| `03:EB14` | `98 EB` | `03` | `03:EB98` | `03:EB05` | Companion action $0C at table base $EB08 plus twelve bytes. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:FD08

Type 3 ID $22 veneer in bank $00, mirrored at $80:FD08.

```asm
; Source    M   X   Instruction       Interpretation
00:FD08   8   8   JSL $07D0B6       ; Enter the bank-$07 handler with the slot in D.
00:FD0C   8   8   RTS               ; Return from the long call to the slot pass.
```

### 07:D0B6

Top level dispatch. Three word pointers in program bank $07 use raw even state bytes.

```asm
; Source    M   X   Instruction       Interpretation
07:D0B6   8   8   LDX $01           ; Read slot +$01, not the placement parameter.
07:D0B8   8   8   JMP ($D0BB,X)     ; Dispatch offsets $00, $02 or $04. No local range check precedes the table.
```

### 07:D0C1

Setup action table.

```asm
; Source    M   X   Instruction       Interpretation
07:D0C1   8   8   LDX $02           ; Read an even offset in +$02.
07:D0C3   8   8   JMP ($D0C6,X)     ; Tail-dispatch the three stages of setup.
```

### 07:D0CC

Initialize a placed type 3 record and retain its original integer position.

```asm
; Source    M   X   Instruction       Interpretation
07:D0CC   8   8   JSL $00DA22       ; Use the shared type 3 setup before overriding local fields.
07:D0D0   8   8   LDA $11
07:D0D2   8   8   ORA #$40
07:D0D4   8   8   STA $11           ; Set orientation bit $40.
07:D0D6   8   8   STA $35           ; Keep the resulting flags for reuse during active processing.
07:D0D8   8   8   LDA #$00
07:D0DA   8   8   JSL $08C690       ; Select animation zero.
07:D0DE   8   8   LDA #$02
07:D0E0   8   8   STA $12           ; Set +$12 to two.
07:D0E2   8   8   LDA #$30
07:D0E4   8   8   STA $27           ; Write $30 into +$27.
07:D0E6   8   8   LDA #$04
07:D0E8   8   8   STA $26           ; Write $04 into +$26.
07:D0EA   8   8   LDA #$02
07:D0EC   8   8   STA $28           ; Set +$28 to two.
07:D0EE   8   8   STZ $34           ; Clear the linked-slot allocation index.
07:D0F0   8   8   REP #$20          ; Widen A for shape and position words.
07:D0F2  16   8   LDA #$C928
07:D0F5  16   8   STA $20           ; Install the $C928 descriptor offset.
07:D0F7  16   8   LDA $08
07:D0F9  16   8   SEC
07:D0FA  16   8   SBC #$0140
07:D0FD  16   8   STA $3C           ; Save the original Y minus 320 pixels in +$3C.
07:D0FF  16   8   LDA $05
07:D101  16   8   STA $1F5E         ; Save integer spawn X in shared $1F5E.
07:D104  16   8   LDA $08
07:D106  16   8   STA $1F60         ; Save integer spawn Y in shared $1F60.
07:D109  16   8   SEP #$20          ; Restore byte A.
07:D10B   8   8   STZ $01           ; Return to primary state zero after the shared initializer.
07:D10D   8   8   LDA #$02
07:D10F   8   8   STA $02           ; Schedule the first allocation attempt at action $02.
07:D111   8   8   RTL
```

### 07:D112

Small-slot admission. The call returns with M8/X16.

```asm
; Source    M   X   Instruction       Interpretation
07:D112   8   8   SEP #$20
07:D114   8   8   REP #$10          ; Use a word index for the returned slot address.
07:D116   8  16   JSL $00DA97       ; Ask the type 1 pool for its first free record.
07:D11A   8  16   BEQ $07:D11F      ; Z set reaches initialization. Failure leaves +$34 and all existing links untouched.
07:D11C   8  16   SEP #$10          ; Restore X8 on failure.
07:D11E   8   8   RTL               ; Retry on a later dispatch. No fallback timer is started.
```

### 07:D170

Player-side activation predicate after both links have been allocated.

```asm
; Source    M   X   Instruction       Interpretation
07:D170   8   8   LDA $0A03         ; Read player +$2B at $09D8 + $2B.
07:D173   8   8   BIT #$03
07:D175   8   8   BEQ $07:D17E      ; Wait unless at least one horizontal contact bit is set.
07:D177   8   8   LDA $0A05         ; Read player +$2D independently of the parent terrain result.
07:D17A   8   8   CMP #$33
07:D17C   8   8   BEQ $07:D17F      ; Only exact value $33 with horizontal contact admits the encounter.
07:D17E   8   8   RTL               ; Remain in setup with both links present.
```

### 07:D17F

Release the encounter from above the camera.

```asm
; Source    M   X   Instruction       Interpretation
07:D17F   8   8   REP #$20          ; Select A16 for coordinates and velocities.
07:D181  16   8   LDA $1E60         ; Read camera Y.
07:D184  16   8   SEC
07:D185  16   8   SBC #$0020
07:D188  16   8   STA $08           ; Set the integer parent Y to camera Y minus 32 pixels. The original X remains unchanged.
07:D18A  16   8   STZ $1A           ; Clear VX.
07:D18C  16   8   STZ $1C           ; Clear VY.
07:D18E  16   8   SEP #$20          ; Return to byte acceleration fields.
07:D190   8   8   LDA #$08
07:D192   8   8   STA $1E           ; Use a magnitude of eight subpixels per update squared for vertical tracking.
07:D194   8   8   STZ $1F           ; No horizontal acceleration yet.
07:D196   8   8   LDA #$01
07:D198   8   8   STA $3A           ; Set the initial vertical control byte to one.
07:D19A   8   8   STZ $3E           ; Clear phase flags.
07:D19C   8   8   REP #$10          ; Select word indexes for the linked records.
07:D19E   8  16   LDA #$01
07:D1A0   8  16   LDX $36
07:D1A2   8  16   STA $0003,X       ; Write one at the first linked record plus three.
07:D1A5   8  16   LDX $38
07:D1A7   8  16   STA $0003,X       ; Apply the same byte to the second record.
07:D1AA   8  16   SEP #$10          ; Restore X8.
07:D1AC   8   8   JSR $D5E0         ; Synchronize integer positions in the two linked slots.
07:D1AF   8   8   LDA #$02
07:D1B1   8   8   STA $01           ; Set primary state $02.
07:D1B3   8   8   STZ $02           ; Clear the action.
07:D1B5   8   8   STZ $03           ; Clear the substate.
07:D1B7   8   8   RTL
```

### 07:D1B8

Select the active bounds check.

```asm
; Source    M   X   Instruction       Interpretation
07:D1B8   8   8   LDA $02
07:D1BA   8   8   CMP #$06
07:D1BC   8   8   BCS $07:D1C3      ; Actions at or above $06 use shared spawn bounds.
07:D1BE   8   8   JSR $D695         ; Earlier actions use the camera-relative window.
07:D1C1   8   8   BRA $07:D1C6      ; Both tests return their rejection in carry.
```

### 07:D1C3

Active control order, including the special terrain action.

```asm
; Source    M   X   Instruction       Interpretation
07:D1C3   8   8   JSR $D670         ; Compare against the saved spawn words instead of camera coordinates.
07:D1C6   8   8   BCS $07:D20D      ; An out-of-window result skips action dispatch.
07:D1C8   8   8   LDA $35
07:D1CA   8   8   TSB $11           ; Reapply the saved flag bits.
07:D1CC   8   8   JSR $D5FA         ; Prepare the interaction descriptor and test the player.
07:D1CF   8   8   LDX $02           ; Read action $00, $02, $04 or $06.
07:D1D1   8   8   JSR ($D216,X)     ; Call a word selected by a byte displacement into the four-entry table.
07:D1D4   8   8   JSR $D611         ; Process the resulting player-contact flags after the action returns.
07:D1D7   8   8   JSR $D6B6         ; Run the descriptor-dependent interaction checks.
07:D1DA   8   8   BEQ $07:D1E2      ; Zero continues to the common update tail.
07:D1DC   8   8   BMI $07:D1EE      ; A negative result takes a primary state change.
07:D1DE   8   8   LDA #$0E
07:D1E0   8   8   TRB $11           ; Clear bits $0E on the remaining nonzero path.
07:D1E2   8   8   JSL $08D752       ; Run the ordinary object update helper.
07:D1E6   8   8   JSL $08C673       ; Advance animation.
07:D1EA   8   8   JML $00D859       ; Tail-call the shared presentation helper.
```

### 07:D670

Action $06 bounds check uses absolute differences in integer pixels.

```asm
; Source    M   X   Instruction       Interpretation
07:D670   8   8   REP #$20          ; Widen A for both differences.
07:D672  16   8   LDA $1F5E
07:D675  16   8   SEC
07:D676  16   8   SBC $05           ; Subtract current X from the shared saved spawn X.
07:D678  16   8   BPL $07:D67E      ; Keep a nonnegative result, otherwise negate the word.
07:D67A  16   8   EOR #$FFFF
07:D67D  16   8   INC A
07:D67E  16   8   CMP #$0300
07:D681  16   8   BCS $07:D692      ; An unsigned magnitude of at least $0300 (768) rejects immediately.
07:D683  16   8   LDA $1F60
07:D686  16   8   SEC
07:D687  16   8   SBC $08           ; Subtract current Y from the saved spawn Y.
07:D689  16   8   BPL $07:D68F      ; Form the absolute Y difference by the same rule.
07:D68B  16   8   EOR #$FFFF
07:D68E  16   8   INC A
07:D68F  16   8   CMP #$0300        ; The inner range is strictly below 768 on both axes.
07:D692  16   8   SEP #$20          ; Return byte A with carry preserved.
07:D694   8   8   RTS
```

### 07:D695

Ordinary action bounds check in integer pixels, using 16-bit wraparound and unsigned compares.

```asm
; Source    M   X   Instruction       Interpretation
07:D695   8   8   REP #$20
07:D697  16   8   SEC
07:D698  16   8   LDA $05
07:D69A  16   8   SBC $1E5D         ; Subtract camera X.
07:D69D  16   8   CLC
07:D69E  16   8   ADC #$0040        ; Bias by 64 before comparison.
07:D6A1  16   8   CMP #$0180
07:D6A4  16   8   BCS $07:D6B3      ; Keep relative X from -64 through 319. A miss returns carry set.
07:D6A6  16   8   SEC
07:D6A7  16   8   LDA $08
07:D6A9  16   8   SBC $1E60         ; Subtract camera Y.
07:D6AC  16   8   CLC
07:D6AD  16   8   ADC #$0200        ; Bias by 512.
07:D6B0  16   8   CMP #$0500        ; Keep relative Y from -512 through 767.
07:D6B3  16   8   SEP #$20          ; Restore byte A and keep the final carry.
07:D6B5   8   8   RTS
```

### 07:D5E0

Copy coordinates to linked slots in reverse order. Both A and indexes widen after saving flags.

```asm
; Source    M   X   Instruction       Interpretation
07:D5E0   8   8   PHP
07:D5E1   8   8   REP #$30
07:D5E3  16  16   LDY #$0002        ; Use word offsets two then zero.
07:D5E6  16  16   LDX $36,Y         ; Load +$38 on the first iteration and +$36 on the second.
07:D5E8  16  16   BEQ $07:D5F4      ; Skip a null link, including the pair cleared on a $33 impact.
07:D5EA  16  16   LDA $05
07:D5EC  16  16   STA $0005,X       ; Copy the parent integer X without the fractional byte.
07:D5EF  16  16   LDA $08
07:D5F1  16  16   STA $0008,X       ; Copy the parent integer Y.
07:D5F4  16  16   DEY
07:D5F5  16  16   DEY
07:D5F6  16  16   BPL $07:D5E6      ; Two decrements produce the next pointer offset.
07:D5F8  16  16   PLP               ; Restore the incoming widths.
```

### 07:D5F9

Return after restoring flags.

```asm
; Source    M   X   Instruction       Interpretation
07:D5F9   8   8   RTS               ; M8/X8 for the ordinary call and the charge tail shown here.
```

### 00:D1C1

Ordinary type 3 loop. The player-independent object records are $40 bytes apart.

```asm
; Source    M   X   Instruction       Interpretation
00:D1C1   8   8   REP #$20          ; Use A16 to form the direct page.
00:D1C3  16   8   LDA #$0D18
00:D1C6  16   8   TCD               ; Install one slot from the $0D18 pool as D.
00:D1C7  16   8   SEP #$30          ; Force A8/X8 at each iteration.
00:D1C9   8   8   LDA $00
00:D1CB   8   8   BEQ $00:D1D0      ; Skip a zero occupancy byte.
00:D1CD   8   8   JSR $D211         ; Dispatch the active record.
00:D1D0   8   8   LDA $1F27
00:D1D3   8   8   BNE $00:D1FE      ; A nonzero $1F27 leaves the ordinary loop.
00:D1D5   8   8   REP #$21
00:D1D7  16   8   TDC
00:D1D8  16   8   ADC #$0040        ; Add $40 to the current slot address.
00:D1DB  16   8   CMP #$10D8
00:D1DE  16   8   BCC $00:D1C6      ; Loop below $10D8, covering fifteen records.
00:D1E0  16   8   SEP #$30          ; Restore byte widths on normal completion.
00:D1E2   8   8   RTS
```

### 00:D211

Snapshot and dispatch.

```asm
; Source    M   X   Instruction       Interpretation
00:D211   8   8   REP #$20
00:D213  16   8   LDA $05
00:D215  16   8   STA $22           ; Keep previous integer X at +$22.
00:D217  16   8   LDA $08
00:D219  16   8   STA $24           ; Keep previous integer Y at +$24.
00:D21B  16   8   SEP #$20          ; Return to byte A.
00:D21D   8   8   LDA #$80
00:D21F   8   8   TRB $0E           ; Clear bit seven in +$0E.
00:D221   8   8   LDA $0A           ; Read the actor ID.
00:D223   8   8   ASL A             ; Double the ID to obtain the word displacement.
00:D224   8   8   TAX
00:D225   8   8   JMP ($FB8E,X)     ; The $22 selector uses byte offset $44 in the program-bank directory at $FB8E.
```

### 07:D11F

Populate the new type 1 record. M8/X16 at allocation success.

```asm
; Source    M   X   Instruction       Interpretation
07:D11F   8  16   SEP #$20
07:D121   8  16   REP #$10
07:D123   8  16   INC $0000,X       ; Activate one returned small record.
07:D126   8  16   LDA #$10
07:D128   8  16   STA $000A,X       ; Both linked records have type 1 ID $10.
07:D12B   8  16   LDA $34
07:D12D   8  16   CLC
07:D12E   8  16   ADC #$11          ; Use the count before incrementing, producing parameters $11 and $12.
07:D130   8  16   STA $000B,X       ; Store the initial parameter in the linked slot.
07:D133   8  16   LDA $11
07:D135   8  16   AND #$F1
07:D137   8  16   STA $0011,X       ; Copy parent flags after masking with $F1.
07:D13A   8  16   LDA $18
07:D13C   8  16   STA $0018,X       ; Copy the parent byte at +$18.
07:D13F   8  16   STZ $0001,X       ; Initialize the linked record state to zero.
07:D142   8  16   LDA #$0C
07:D144   8  16   STA $0002,X       ; Seed its action with $0C.
07:D147   8  16   STZ $0003,X       ; Leave the child substate at zero during setup.
07:D14A   8  16   REP #$20          ; Widen A while keeping word indexes.
07:D14C  16  16   LDA $34
07:D14E  16  16   ASL A
07:D14F  16  16   AND #$00FE        ; Mask the doubled count. The adjacent +$35 does not participate in the final displacement.
07:D152  16  16   TAY
07:D153  16  16   STX $36,Y         ; Write a 16-bit slot address to parent +$36 or +$38.
07:D155  16  16   LDA $05
07:D157  16  16   STA $0005,X       ; Copy the integer parent X.
07:D15A  16  16   LDA $08
07:D15C  16  16   STA $0008,X       ; Copy the integer parent Y.
07:D15F  16  16   SEP #$30          ; Restore both byte widths.
07:D161   8   8   LDA $34
07:D163   8   8   INC A
07:D164   8   8   STA $34           ; Increment the count only after success.
07:D166   8   8   CMP #$02
07:D168   8   8   BEQ $07:D16B      ; Two successful allocations complete this setup stage.
07:D16A   8   8   RTL               ; The first success returns before attempting the other slot.
```

### 07:D16B

Finish link creation.

```asm
; Source    M   X   Instruction       Interpretation
07:D16B   8   8   LDA #$04
07:D16D   8   8   STA $02           ; Wait at action $04 for player contact on a later update.
07:D16F   8   8   RTL
```

### 07:D1EE

Negative interaction result requests the timed departure.

```asm
; Source    M   X   Instruction       Interpretation
07:D1EE   8   8   LDA $02
07:D1F0   8   8   CMP #$04
07:D1F2   8   8   BNE $07:D1FF      ; Only an interrupted attack rewrites the first linked parameter.
07:D1F4   8   8   REP #$10
07:D1F6   8  16   LDX $36
07:D1F8   8  16   LDA #$0B
07:D1FA   8  16   STA $000B,X       ; Send $0B to link one before changing state.
07:D1FD   8  16   SEP #$10
07:D1FF   8   8   STZ $3B           ; Initialize the later burst-selection byte to zero.
07:D201   8   8   LDA $02
07:D203   8   8   CMP #$06
07:D205   8   8   BEQ $07:D209      ; Action $06 skips the increment.
07:D207   8   8   INC $3B           ; Other actions set +$3B to one.
07:D209   8   8   STZ $02           ; Choose action zero under the next primary state.
07:D20B   8   8   BRA $07:D211      ; Join the primary state writer.
```

### 07:D20D

Bounds rejection and common departure writer.

```asm
; Source    M   X   Instruction       Interpretation
07:D20D   8   8   LDA #$04
07:D20F   8   8   STA $02           ; Out-of-bounds selects action $04 for direct retirement, bypassing the timed path.
07:D211   8   8   LDA #$04
07:D213   8   8   STA $01           ; Both incoming branches request primary state $04.
07:D215   8   8   RTL
```

### 07:D21E

Action $00 prioritizes contact over target alignment.

```asm
; Source    M   X   Instruction       Interpretation
07:D21E   8   8   SEP #$20
07:D220   8   8   LDA $2C
07:D222   8   8   AND #$7F          ; Ignore bit 7 in the interaction byte.
07:D224   8   8   BEQ $07:D233      ; Without low-seven-bit contact proceed to the position test.
07:D226   8   8   STZ $1C           ; Clear VY low.
07:D228   8   8   STZ $1D           ; Clear VY high.
07:D22A   8   8   LDA #$FF
07:D22C   8   8   STA $3A           ; Initialize the vertical selector to $FF.
07:D22E   8   8   LDA #$02
07:D230   8   8   STA $02           ; Use action $02 instead of the normal alignment gate.
07:D232   8   8   RTS
```

### 07:D233

Integer target selection. Compare in word mode and retain the sign of player X minus actor X.

```asm
; Source    M   X   Instruction       Interpretation
07:D233   8   8   LDA $3A
07:D235   8   8   STA $3B           ; Preserve the old vertical selector.
07:D237   8   8   REP #$20          ; Use A16 for whole-pixel comparisons.
07:D239  16   8   LDA $09DD
07:D23C  16   8   SEC
07:D23D  16   8   SBC $05
07:D23F  16   8   BMI $07:D25D      ; Negative X difference keeps the actor tracking vertically.
07:D241  16   8   LDA $09E0
07:D244  16   8   SEC
07:D245  16   8   SBC $08
07:D247  16   8   BPL $07:D24D      ; Negate the Y difference only when it is negative.
07:D249  16   8   EOR #$FFFF
07:D24C  16   8   INC A
07:D24D  16   8   CMP #$0008
07:D250  16   8   BCS $07:D25D      ; Absolute differences of eight or more continue tracking.
07:D252  16   8   STZ $1C           ; Alignment within seven pixels clears VY.
07:D254  16   8   SEP #$20
07:D256   8   8   LDA #$04
07:D258   8   8   STA $02           ; Schedule the attack at action $04.
07:D25A   8   8   STZ $03           ; Start from substate zero.
07:D25C   8   8   RTS
```

### 07:D25D

Track vertically until the target gate opens.

```asm
; Source    M   X   Instruction       Interpretation
07:D25D  16   8   SEP #$20          ; Restore byte A from the taken comparison branches.
07:D25F   8   8   STZ $3A           ; Default to selector zero.
07:D261   8   8   REP #$20
07:D263  16   8   LDA $09E0
07:D266  16   8   CMP $08
07:D268  16   8   SEP #$20
07:D26A   8   8   BCS $07:D26E      ; Equal or greater player Y keeps zero, otherwise use one.
07:D26C   8   8   INC $3A
07:D26E   8   8   JSR $D62B         ; Run the direction-dependent acceleration and terrain helper.
07:D271   8   8   SEP #$20
07:D273   8   8   LDA $3A
07:D275   8   8   CMP $3B
07:D277   8   8   BEQ $07:D285      ; Only a changed selector updates the linked parameter.
07:D279   8   8   REP #$10
07:D27B   8  16   CLC
07:D27C   8  16   ADC #$0C          ; Convert zero or one into $0C or $0D.
07:D27E   8  16   LDX $38
07:D280   8  16   STA $000B,X       ; Write to the second linked slot.
07:D283   8  16   SEP #$10
07:D285   8   8   JMP $D5E0         ; Resynchronize the linked positions.
```

### 07:D288

Alternate vertical action entered from interaction.

```asm
; Source    M   X   Instruction       Interpretation
07:D288   8   8   LDA $3A
07:D28A   8   8   STA $3B           ; Save the preceding vertical selector.
07:D28C   8   8   LDX $03
07:D28E   8   8   JSR ($D2C3,X)     ; Select climb or adjustment by byte offsets zero and two.
07:D291   8   8   LDA #$01
07:D293   8   8   STA $2F           ; Set the collision selector.
07:D295   8   8   JSL $08CD5E       ; Run the sweep before checking either vertical contact.
07:D299   8   8   LDA $2B
07:D29B   8   8   BIT #$0C
07:D29D   8   8   BEQ $07:D2A3      ; No ceiling or floor contact keeps the current velocity.
07:D29F   8   8   STZ $1C           ; Clear the low byte of VY.
07:D2A1   8   8   STZ $1D           ; Clear the high byte of VY.
07:D2A3   8   8   LDA $3A
07:D2A5   8   8   CMP $3B
07:D2A7   8   8   BEQ $07:D2B3      ; An unchanged selector skips the linked parameter update.
07:D2A9   8   8   REP #$10
07:D2AB   8  16   CLC
07:D2AC   8  16   ADC #$0C
07:D2AE   8  16   LDX $38
07:D2B0   8  16   STA $000B,X       ; Publish $0C or $0D in the second linked record.
07:D2B3   8  16   SEP #$10          ; Use X8 after either path.
07:D2B5   8   8   LDA $2C
07:D2B7   8   8   AND #$7F
07:D2B9   8   8   BEQ $07:D2BE      ; Losing low-seven-bit contact restores ordinary alignment.
07:D2BB   8   8   JMP $D5E0         ; While contact persists, synchronize both linked positions.
```

### 07:D2BE

Leave alternate vertical control.

```asm
; Source    M   X   Instruction       Interpretation
07:D2BE   8   8   STZ $02           ; Return to action $00.
07:D2C0   8   8   STZ $03           ; Reset its substate.
07:D2C2   8   8   RTS
```

### 07:D2C7

Alternate climb gate.

```asm
; Source    M   X   Instruction       Interpretation
07:D2C7   8   8   LDA #$01
07:D2C9   8   8   STA $3A           ; Choose selector one.
07:D2CB   8   8   REP #$20
07:D2CD  16   8   LDA $08
07:D2CF  16   8   CMP $3C           ; Compare current integer Y to the stored spawn-relative target.
07:D2D1  16   8   SEP #$20
07:D2D3   8   8   BCS $07:D2DA      ; Equal or greater Y advances the climb.
07:D2D5   8   8   LDA #$02
07:D2D7   8   8   STA $03           ; Crossing above the reference changes substate without a movement call here.
07:D2D9   8   8   RTS
```

### 07:D2DA

Climb step and post-step cap.

```asm
; Source    M   X   Instruction       Interpretation
07:D2DA   8   8   JSL $00D974       ; Apply positive native Y acceleration then integrate.
07:D2DE   8   8   REP #$20
07:D2E0  16   8   LDA $1C
07:D2E2  16   8   BMI $07:D2ED      ; Negative VY skips the upward cap.
07:D2E4  16   8   LDA #$0180
07:D2E7  16   8   CMP $1C
07:D2E9  16   8   BCS $07:D2ED      ; At or below $0180 retain VY.
07:D2EB  16   8   STA $1C           ; Cap stored upward velocity at 384 subpixels per update.
07:D2ED  16   8   SEP #$20          ; Restore A8.
07:D2EF   8   8   RTS
```

### 07:D2F0

Adjust the sign of vertical acceleration around the stored target.

```asm
; Source    M   X   Instruction       Interpretation
07:D2F0   8   8   SEP #$20
07:D2F2   8   8   STZ $3A           ; Start with selector zero.
07:D2F4   8   8   REP #$20
07:D2F6  16   8   LDA $08           ; Compare integer Y again.
07:D2F8  16   8   CMP $3C
07:D2FA  16   8   SEP #$20
07:D2FC   8   8   BCC $07:D300      ; A smaller coordinate keeps zero.
07:D2FE   8   8   INC $3A           ; An equal or greater coordinate selects one.
07:D300   8   8   LDA $3A
07:D302   8   8   BNE $07:D30A      ; Nonzero takes the positive native Y acceleration path.
07:D304   8   8   JSL $00D93A       ; Subtract vertical acceleration before movement.
07:D308   8   8   BRA $07:D30E      ; Join the shared return.
```

### 07:D30A

Other side of vertical adjustment.

```asm
; Source    M   X   Instruction       Interpretation
07:D30A   8   8   JSL $00D974       ; Add vertical acceleration before movement.
07:D30E   8   8   RTS
```

### 07:D321

Request the attack animation and coordinate the linked state change.

```asm
; Source    M   X   Instruction       Interpretation
07:D321   8   8   SEP #$20
07:D323   8   8   REP #$10          ; Use word indexes for slot access.
07:D325   8  16   LDA #$03
07:D327   8  16   JSL $08C690       ; Request selector $03.
07:D32B   8  16   LDA #$02
07:D32D   8  16   TSB $3E           ; Set local phase bit $02.
07:D32F   8  16   LDX $36
07:D331   8  16   LDA #$09
07:D333   8  16   STA $000B,X       ; First linked record gets parameter $09.
07:D336   8  16   LDX $38
07:D338   8  16   LDA #$0F
07:D33A   8  16   STA $000B,X       ; Second linked record gets parameter $0F.
07:D33D   8  16   SEP #$10          ; Restore byte indexes.
07:D33F   8   8   LDA #$02
07:D341   8   8   STA $03           ; Advance to the animation wait at offset $02.
07:D343   8   8   RTS
```

### 07:D434

Advance from the first recovery gate.

```asm
; Source    M   X   Instruction       Interpretation
07:D434   8   8   LDA #$01
07:D436   8   8   TRB $3E           ; Clear phase bit $01.
07:D438   8   8   LDA #$04
07:D43A   8   8   JSL $08C690       ; Select animation $04.
07:D43E   8   8   REP #$10
07:D440   8  16   LDX $38
07:D442   8  16   LDA #$10
07:D444   8  16   STA $000B,X       ; Set the second linked parameter to $10.
07:D447   8  16   LDX $36
07:D449   8  16   LDA #$0B
07:D44B   8  16   STA $000B,X       ; Set the first linked parameter to $0B.
07:D44E   8  16   SEP #$10
07:D450   8   8   LDA #$08
07:D452   8   8   STA $03           ; Wait in substate $08.
07:D454   8   8   RTS
```

### 07:D455

Second recovery gate.

```asm
; Source    M   X   Instruction       Interpretation
07:D455   8   8   LDA $0F
07:D457   8   8   BMI $07:D45A      ; A second animation sign flag must arrive before tracking resumes.
07:D459   8   8   RTS
```

### 07:D45A

Restore alignment only after both recovery waits.

```asm
; Source    M   X   Instruction       Interpretation
07:D45A   8   8   LDA #$02
07:D45C   8   8   TRB $3E           ; Clear phase bit $02.
07:D45E   8   8   LDA #$00
07:D460   8   8   JSL $08C690       ; Request the base animation.
07:D464   8   8   STZ $1F           ; Remove horizontal acceleration.
07:D466   8   8   LDA #$08
07:D468   8   8   STA $1E           ; Restore vertical acceleration eight.
07:D46A   8   8   REP #$20
07:D46C  16   8   STZ $1A           ; Clear VX.
07:D46E  16   8   STZ $1C           ; Clear VY.
07:D470  16   8   SEP #$20
07:D472   8   8   LDA #$FF
07:D474   8   8   STA $3A           ; Seed vertical selector $FF.
07:D476   8   8   STZ $02           ; Set action zero.
07:D478   8   8   STZ $03           ; Set substate zero.
07:D47A   8   8   RTS
```

### 07:D30F

Charge action uses a five-entry bank-$07 subtable.

```asm
; Source    M   X   Instruction       Interpretation
07:D30F   8   8   LDX $03           ; Load the raw substate offset. Expected values are $00, $02, $04, $06 and $08.
07:D311   8   8   JSR ($D317,X)     ; Call the selected word target and return to the shared link update.
07:D314   8   8   JMP $D5E0         ; Copy the parent position to each remaining companion after the substate returns.
```

### 07:D344

Animation gate before takeoff.

```asm
; Source    M   X   Instruction       Interpretation
07:D344   8   8   LDA $0F
07:D346   8   8   BMI $07:D349      ; Bit 7 of +$0F advances to the charge initializer. There is no local twelve-update countdown here.
07:D348   8   8   RTS               ; Return until the animation signal arrives.
```

### 07:D349

Arm the moving phase after the animation event.

```asm
; Source    M   X   Instruction       Interpretation
07:D349   8   8   LDA #$01
07:D34B   8   8   TSB $3E           ; Set bit zero of the local flag byte.
07:D34D   8   8   LDA #$05
07:D34F   8   8   JSL $08C690       ; Select animation $05.
07:D353   8   8   REP #$10          ; Use X16 for the second linked slot.
07:D355   8  16   LDX $38
07:D357   8  16   LDA #$0E
07:D359   8  16   STA $000B,X       ; Write parameter $0E into the second linked record.
07:D35C   8  16   REP #$20          ; Select A16 while still addressing the linked record with X16.
07:D35E  16  16   SEP #$10          ; Return indexes to byte width while retaining A16 for the velocity reset.
```

### 07:D360

A16 from the preceding REP. Two word stores reset both velocities.

```asm
; Source    M   X   Instruction       Interpretation
07:D360  16   8   STZ $1A           ; Zero both bytes of VX.
07:D362  16   8   STZ $1C           ; Zero both bytes of VY.
07:D364  16   8   SEP #$20          ; Return A to eight bits.
07:D366   8   8   LDA #$78
07:D368   8   8   STA $33           ; Load the charge timer with decimal 120.
07:D36A   8   8   STZ $1E           ; Disable vertical acceleration.
07:D36C   8   8   LDA #$18
07:D36E   8   8   STA $1F           ; Horizontal acceleration is $18, decimal 24 subpixels per update squared.
07:D370   8   8   LDA #$04
07:D372   8   8   STA $03           ; Select the moving substate for a later update.
07:D374   8   8   RTS
```

### 07:D375

Timeout precedes the movement call.

```asm
; Source    M   X   Instruction       Interpretation
07:D375   8   8   DEC $33           ; Predecrement. At most 119 uninterrupted updates reach motion.
07:D377   8   8   BNE $07:D382      ; A nonzero result enters movement.
07:D379   8   8   LDA #$04
07:D37B   8   8   STA $01           ; Expiry switches the primary state to $04.
07:D37D   8   8   STZ $02           ; Reset the action.
07:D37F   8   8   STZ $03           ; Reset the substate without a movement or velocity write in this branch.
07:D381   8   8   RTS
```

### 07:D382

Accelerate and move first. Only the unobstructed path caps the stored horizontal speed.

```asm
; Source    M   X   Instruction       Interpretation
07:D382   8   8   JSL $00D974       ; Integrate the acceleration and both position coordinates.
07:D386   8   8   LDA #$01
07:D388   8   8   STA $2F           ; Set the direction byte for the horizontal sweep.
07:D38A   8   8   JSL $08CD5E       ; Perform the right-side terrain test after movement.
07:D38E   8   8   LDA $2B
07:D390   8   8   BIT #$01
07:D392   8   8   BNE $07:D3A2      ; A right contact bypasses the speed cap and takes the impact path.
07:D394   8   8   REP #$20          ; Use a word for the velocity comparison.
07:D396  16   8   LDA #$0400
07:D399  16   8   CMP $1A
07:D39B  16   8   BCS $07:D39F      ; Unsigned speed at or below $0400 needs no cap.
07:D39D  16   8   STA $1A           ; Cap the stored word after displacement.
07:D39F  16   8   SEP #$20          ; Restore M8.
07:D3A1   8   8   RTS
```

### 07:D3A2

Common impact actions precede the material-specific split.

```asm
; Source    M   X   Instruction       Interpretation
07:D3A2   8   8   LDA #$22
07:D3A4   8   8   JSL $00851E       ; Call the common request service once for this impact.
07:D3A8   8   8   LDA #$3C
07:D3AA   8   8   JSL $08DF87       ; Pass $3C to the encounter effect service.
07:D3AE   8   8   LDA #$06
07:D3B0   8   8   JSL $08C690       ; Select animation $06.
07:D3B4   8   8   LDA $2D           ; Read the terrain result byte for this sweep.
07:D3B6   8   8   CMP #$33
07:D3B8   8   8   BEQ $07:D403      ; Only exact value $33 removes the linked pair here. Other results continue into reversal.
```

### 07:D3BA

Ordinary impact reverses the entire incoming word and starts three independent slot attempts.

```asm
; Source    M   X   Instruction       Interpretation
07:D3BA   8   8   REP #$20
07:D3BC  16   8   LDA $1A
07:D3BE  16   8   EOR #$FFFF
07:D3C1  16   8   INC A
07:D3C2  16   8   STA $1A           ; Store the two-complement negation of the post-integration speed, before any clear-path cap.
07:D3C4  16   8   SEP #$20
07:D3C6   8   8   REP #$10          ; Use X16 for slot addresses.
07:D3C8   8  16   LDA #$03
07:D3CA   8  16   STA $34           ; Set three attempts, independent of successes.
07:D3CC   8  16   JSL $00DA97       ; Request a type 1 slot. Return M8/X16, with Z set on success.
07:D3D0   8  16   BNE $07:D3F6      ; On failure consume the attempt without undoing earlier allocations.
```

### 07:D3D2

Successful impact allocation. A8/X16 on entry.

```asm
; Source    M   X   Instruction       Interpretation
07:D3D2   8  16   INC $0000,X       ; Activate the returned record.
07:D3D5   8  16   LDA #$2B
07:D3D7   8  16   STA $000A,X       ; Give it ID $2B.
07:D3DA   8  16   LDA $11
07:D3DC   8  16   AND #$F1          ; Preserve parent bits 7 through 4 and bit zero.
07:D3DE   8  16   STA $0011,X       ; Copy the masked flags.
07:D3E1   8  16   LDA #$CC
07:D3E3   8  16   STA $000B,X       ; Write parameter $CC.
07:D3E6   8  16   REP #$20          ; Switch to word A for positions.
07:D3E8  16  16   LDA $05
07:D3EA  16  16   CLC
07:D3EB  16  16   ADC #$0034        ; Add $34, decimal 52, to the integer parent X.
07:D3EE  16  16   STA $0005,X       ; Place the new object 52 pixels to the right.
07:D3F1  16  16   LDA $08
07:D3F3  16  16   STA $0008,X       ; Copy the parent integer Y. Neither fraction is assigned in this branch.
```

### 07:D3F6

Merge the successful A16 and failed A8 paths. SEP forces M8 in both cases.

```asm
; Source    M   X   Instruction       Interpretation
07:D3F6  16  16   SEP #$20          ; Restore byte A after the successful word copies.
07:D3F8   8  16   DEC $34           ; Count one attempt in both cases.
07:D3FA   8  16   BNE $07:D3CC      ; Try again while the remaining count is nonzero.
07:D3FC   8  16   SEP #$10          ; Restore byte indexes.
07:D3FE   8   8   LDA #$06
07:D400   8   8   STA $03           ; Select rebound regardless of available type 1 slots.
07:D402   8   8   RTS
```

### 07:D403

Special terrain $33 bypasses reversal, the three optional allocations and the ordinary rebound.

```asm
; Source    M   X   Instruction       Interpretation
07:D403   8   8   REP #$30          ; Use A16/X16 for the paired teardown.
07:D405  16  16   LDX $36           ; Read the first linked slot address. There is no local null check here.
07:D407  16  16   STZ $0000,X       ; Clear the first two bytes of the first link.
07:D40A  16  16   STZ $0002,X       ; Clear the next two bytes of the first link.
07:D40D  16  16   LDX $38           ; Load the second slot address.
07:D40F  16  16   STZ $0000,X       ; Clear its first two bytes.
07:D412  16  16   STZ $0002,X       ; Clear its second word.
07:D415  16  16   STZ $36           ; Zero the first pointer in the parent.
07:D417  16  16   STZ $38           ; Zero the second pointer in the parent.
07:D419  16  16   SEP #$30          ; Return to M8/X8.
07:D41B   8   8   LDA #$0E
07:D41D   8   8   TRB $11           ; Clear parent flag bits $0E.
07:D41F   8   8   LDA #$06
07:D421   8   8   STA $02           ; Request action $06 within the active primary state.
07:D423   8   8   STZ $03           ; Start that action at substate zero.
07:D425   8   8   RTS
```

### 07:D426

Ordinary rebound tests the old velocity sign before integrating.

```asm
; Source    M   X   Instruction       Interpretation
07:D426   8   8   LDA $1B
07:D428   8   8   BPL $07:D42F      ; A nonnegative high byte leaves motion and checks the animation gate.
07:D42A   8   8   JSL $00D93A       ; Apply the still-positive horizontal acceleration. A final step can cross zero.
07:D42E   8   8   RTS
```

### 07:D42F

First post-impact animation gate.

```asm
; Source    M   X   Instruction       Interpretation
07:D42F   8   8   LDA $0F
07:D431   8   8   BMI $07:D434      ; Wait for +$0F bit 7 even when reverse motion has ended.
07:D433   8   8   RTS               ; Return without a local velocity update.
```

### 07:D47B

Special impact action. It executes after the previous charge step selected action $06, provided bounds and intervening checks still permit it.

```asm
; Source    M   X   Instruction       Interpretation
07:D47B   8   8   LDA #$07
07:D47D   8   8   JSL $08C690       ; Select animation $07.
07:D481   8   8   LDA #$04
07:D483   8   8   TSB $3E           ; Set bit $04 for the changed body descriptor.
07:D485   8   8   LDA #$02
07:D487   8   8   TRB $3E           ; Clear attack flag $02.
07:D489   8   8   JSR $D717         ; Attempt the seven-row burst before selecting the stage change.
07:D48C   8   8   REP #$20          ; Widen A for unsigned integer Y.
07:D48E  16   8   LDA $08
07:D490  16   8   CMP #$0580
07:D493  16   8   BCS $07:D49A      ; At or above $0580 in unsigned numerical order, continue to the next threshold.
07:D495  16   8   LDA #$0000        ; Y below 1408 selects zero.
07:D498  16   8   BRA $07:D4A7      ; Join the common selector store.
```

### 07:D49A

Second Y cutoff with A16 inherited from the first compare.

```asm
; Source    M   X   Instruction       Interpretation
07:D49A  16   8   CMP #$0680
07:D49D  16   8   BCS $07:D4A4      ; Y values at least $0680 branch to selector two.
07:D49F  16   8   LDA #$0001        ; Y from 1408 through 1663 selects one.
07:D4A2  16   8   BRA $07:D4A7      ; Join the common selector store.
```

### 07:D4A4

Apply the stage command and obtain the origin for the second effect series.

```asm
; Source    M   X   Instruction       Interpretation
07:D4A4  16   8   LDA #$0002        ; Y at least 1664 selects two.
07:D4A7  16   8   SEP #$20          ; Select byte A for all three incoming cases.
07:D4A9   8   8   STA $3A           ; Save the selector in the earlier tracking byte.
07:D4AB   8   8   JSL $2AA800       ; Issue the stage-dependent update before attempting more allocations.
07:D4AF   8   8   REP #$30          ; Use 16-bit A and indexes for the coordinate table.
07:D4B1  16  16   LDA $3A
07:D4B3  16  16   ASL A
07:D4B4  16  16   ASL A
07:D4B5  16  16   AND #$007F        ; The two shifts and mask give offsets 0, 4 and 8. Adjacent +$3B is masked out.
07:D4B8  16  16   TAX
07:D4B9  16  16   LDA $C97D,X       ; DBR=$06 gives X origins 1784, 1784 and 392.
07:D4BC  16  16   STA $0000         ; Save the selected X in absolute scratch.
07:D4BF  16  16   LDA $C97F,X       ; Read the paired Y at offset two, respectively 1288, 1544 and 2728.
07:D4C2  16  16   STA $0002         ; This scratch Y advances only after successful allocations.
07:D4C5  16  16   SEP #$20          ; Restore M8 while keeping X16.
07:D4C7   8  16   LDA #$10
07:D4C9   8  16   STA $34           ; Set decimal 16 attempts.
```

### 07:D4CB

One stage-effect attempt. The success path advances random state and the vertical placement cursor.

```asm
; Source    M   X   Instruction       Interpretation
07:D4CB   8  16   JSL $00DA97       ; Request a type 1 slot.
07:D4CF   8  16   BNE $07:D514      ; On failure skip the random call, stores and Y increment.
07:D4D1   8  16   INC $0000,X       ; Activate a returned slot.
07:D4D4   8  16   LDA #$2B
07:D4D6   8  16   STA $000A,X       ; Use ID $2B again.
07:D4D9   8  16   LDA $11
07:D4DB   8  16   AND #$F1
07:D4DD   8  16   STA $0011,X       ; Inherit masked parent flags.
07:D4E0   8  16   LDA #$CC
07:D4E2   8  16   STA $000B,X       ; Select parameter $CC.
07:D4E5   8  16   REP #$20          ; Use A16 for random and coordinate words.
07:D4E7  16  16   JSL $08CB42       ; Advance the common random state. Its saved status restores M16/X16.
07:D4EB  16  16   LDA $09D6
07:D4EE  16  16   AND #$000F        ; Use the low four bits of $09D6.
07:D4F1  16  16   SEC
07:D4F2  16  16   SBC #$0008        ; Subtract eight, giving an offset of -8 through +7.
07:D4F5  16  16   CLC
07:D4F6  16  16   ADC $0000
07:D4F9  16  16   STA $0005,X       ; Store the selected base X plus jitter.
07:D4FC  16  16   LDA $0002
07:D4FF  16  16   STA $0008,X       ; Place at the current scratch Y.
07:D502  16  16   CLC
07:D503  16  16   ADC #$0004
07:D506  16  16   STA $0002         ; Advance scratch Y by four pixels for the next successful placement.
07:D509  16  16   STZ $000C,X       ; Clear the child link word.
07:D50C  16  16   STZ $0002,X       ; Clear the two child action bytes.
07:D50F  16  16   SEP #$20          ; Return to A8 for the remaining state byte.
07:D511   8  16   STZ $0001,X       ; Clear the child primary state.
```

### 07:D514

Complete the special series even when every allocation fails.

```asm
; Source    M   X   Instruction       Interpretation
07:D514   8  16   DEC $34           ; Consume each attempt regardless of success.
07:D516   8  16   BNE $07:D4CB      ; Repeat until the original 16 attempts are exhausted.
07:D518   8  16   SEP #$10          ; Restore byte indexes.
07:D51A   8   8   JSL $08E0F0       ; Call the encounter effect helper at the original actor position.
07:D51E   8   8   LDA #$04
07:D520   8   8   STA $01           ; Switch the primary state to $04.
07:D522   8   8   STA $02           ; Use its direct retirement action $04.
07:D524   8   8   STZ $03           ; Reset the substate before returning to the active common tail. A later negative interaction result can still override the action.
07:D526   8   8   RTS
```

### 07:D717

Shared seven-row burst requested on special impact and conditionally near timed retirement.

```asm
; Source    M   X   Instruction       Interpretation
07:D717   8   8   PHP               ; Save incoming widths.
07:D718   8   8   SEP #$20
07:D71A   8   8   REP #$10          ; Use word indexes with byte A.
07:D71C   8  16   LDA #$06
07:D71E   8  16   STA $34           ; Seed six. The loop tests nonnegative after decrement, so seven attempts run.
07:D720   8  16   LDY #$0000        ; Start with byte displacement zero.
07:D723   8  16   JSL $00DA97       ; Request a type 1 effect slot.
07:D727   8  16   BNE $07:D755      ; On pool exhaustion skip the record but still advance the table cursor.
```

### 07:D729

Populate one successful burst slot. Indexed data reads use DBR=$06.

```asm
; Source    M   X   Instruction       Interpretation
07:D729   8  16   INC $0000,X       ; Activate the returned slot.
07:D72C   8  16   LDA #$2B
07:D72E   8  16   STA $000A,X       ; Use type 1 ID $2B.
07:D731   8  16   LDA $11
07:D733   8  16   AND #$F1
07:D735   8  16   STA $0011,X       ; Copy parent bits selected by $F1.
07:D738   8  16   LDA $C95A,Y       ; Read the parameter at row byte zero.
07:D73B   8  16   STA $000B,X       ; Store the parameter in the effect slot.
07:D73E   8  16   REP #$20          ; Switch to A16 for the unaligned displacement words.
07:D740  16  16   LDA $05
07:D742  16  16   CLC
07:D743  16  16   ADC $C95B,Y       ; Add signed row displacement X to parent integer X.
07:D746  16  16   STA $0005,X       ; Write the effect X.
07:D749  16  16   LDA $08
07:D74B  16  16   CLC
07:D74C  16  16   ADC $C95D,Y       ; Add signed row displacement Y to parent integer Y.
07:D74F  16  16   STA $0008,X       ; Write the effect Y.
07:D752  16  16   STZ $000C,X       ; Clear the link word.
```

### 07:D755

Burst loop join. Success enters M16 and failure M8. SEP establishes a common byte accumulator.

```asm
; Source    M   X   Instruction       Interpretation
07:D755  16  16   SEP #$20          ; Use byte A for the counter.
07:D757   8  16   INY               ; Five INY instructions advance to the next packed record regardless of allocation success.
07:D758   8  16   INY
07:D759   8  16   INY
07:D75A   8  16   INY
07:D75B   8  16   INY
07:D75C   8  16   DEC $34           ; Decrement once for the current table row.
07:D75E   8  16   BPL $07:D723      ; Repeat while the result has bit seven clear, visiting offsets $00 through $1E in steps of five.
07:D760   8  16   PLP               ; Restore the caller flags.
```

### 07:D761

Return after restoring the status.

```asm
; Source    M   X   Instruction       Interpretation
07:D761   8   8   RTS               ; The two ordinary callers shown here use M8/X8.
```

### 07:D527

Primary state $04 separates timed departure from direct removal.

```asm
; Source    M   X   Instruction       Interpretation
07:D527   8   8   LDX $02           ; Read action $00, $02 or $04.
07:D529   8   8   JMP ($D52C,X)     ; Use the program-bank word table to jump to the selected handler.
```

### 07:D532

Timed departure initializes on its own update.

```asm
; Source    M   X   Instruction       Interpretation
07:D532   8   8   LDA #$B4
07:D534   8   8   STA $33           ; Start a 180-update timer. No decrement occurs during this initialization.
07:D536   8   8   REP #$30          ; Use word stores and indexes for link cleanup.
07:D538  16  16   LDX $38
07:D53A  16  16   BEQ $07:D546      ; Skip child teardown if the second link is already zero.
07:D53C  16  16   STZ $0000,X       ; Clear the occupancy and primary state of the second record.
07:D53F  16  16   STZ $0002,X       ; Clear both action bytes.
07:D542  16  16   STZ $38           ; Remove the second pointer.
07:D544  16  16   STZ $39           ; This is still a word store. It also zeros +$3A.
07:D546  16  16   LDA #$C93C
07:D549  16  16   STA $20           ; Use shape offset $C93C.
07:D54B  16  16   SEP #$30          ; Restore byte widths.
07:D54D   8   8   LDA #$20
07:D54F   8   8   STA $1E           ; Set downward acceleration to 32 subpixels per update squared.
07:D551   8   8   STZ $1F           ; Clear horizontal acceleration. The incoming horizontal velocity itself survives here.
07:D553   8   8   LDA #$02
07:D555   8   8   STA $02           ; Select the timed update.
07:D557   8   8   RTL
```

### 07:D558

Timed motion and effect request before decrement.

```asm
; Source    M   X   Instruction       Interpretation
07:D558   8   8   JSL $00D919       ; Integrate gravity and both positions using current velocities.
07:D55C   8   8   LDA #$01
07:D55E   8   8   STA $2F           ; Select terrain checking.
07:D560   8   8   JSL $08CD5E       ; Resolve the terrain sweep.
07:D564   8   8   JSR $D5E0         ; Synchronize the first link if still present.
07:D567   8   8   REP #$20          ; Use A16 for the velocity cap and contact masks.
07:D569  16   8   LDA $1C
07:D56B  16   8   BPL $07:D577      ; Nonnegative native VY needs no falling cap.
07:D56D  16   8   CMP #$FA00
07:D570  16   8   BCS $07:D577      ; Retain negative VY down to $FA00, which is -1536 subpixels per update.
07:D572  16   8   LDA #$FA00
07:D575  16   8   STA $1C           ; Cap stored falling speed after motion.
07:D577  16   8   LDA $2B
07:D579  16   8   BIT #$0004
07:D57C  16   8   BEQ $07:D580      ; Vertical bit $04 clears VY.
07:D57E  16   8   STZ $1C           ; Clear both VY bytes on floor contact.
07:D580  16   8   BIT #$0003
07:D583  16   8   BEQ $07:D587      ; Either horizontal contact clears VX.
07:D585  16   8   STZ $1A           ; Clear both VX bytes.
07:D587  16   8   LDA #$FFF8
07:D58A  16   8   STA $0000         ; Set the first signed effect argument to -8.
07:D58D  16   8   LDA #$FFFE
07:D590  16   8   STA $0002         ; Set the second argument to -2.
07:D593  16   8   LDA #$001C
07:D596  16   8   STA $0004         ; Store 28.
07:D599  16   8   LDA #$000C
07:D59C  16   8   STA $0006         ; Store 12.
07:D59F  16   8   LDA #$0007
07:D5A2  16   8   STA $0008         ; Store seven.
07:D5A5  16   8   JSL $08E10B       ; Pass the five scratch words to the shared effect service.
07:D5A9  16   8   SEP #$20          ; Restore byte A for the counter.
07:D5AB   8   8   DEC $33           ; Decrement only after integrating this update.
07:D5AD   8   8   BEQ $07:D5C5      ; The 180th such call takes the timed exit.
```

### 07:D5AF

First linked record follows the frame parity during timed departure.

```asm
; Source    M   X   Instruction       Interpretation
07:D5AF   8   8   REP #$10          ; Widen X to access the stored first link.
07:D5B1   8  16   LDX $36           ; Read the first link without checking for zero here.
07:D5B3   8  16   STZ $0003,X       ; Reset its substate on every nonterminal update.
07:D5B6   8  16   LDA $09CC
07:D5B9   8  16   BIT #$01
07:D5BB   8  16   BEQ $07:D5C4      ; An even $09CC returns directly.
07:D5BD   8  16   INC $0003,X       ; On an odd byte set the linked substate to one.
07:D5C0   8  16   JML $00D859       ; Call the presentation tail only on that odd path.
```

### 07:D5C4

Even-update return.

```asm
; Source    M   X   Instruction       Interpretation
07:D5C4   8  16   RTL               ; Return with X still wide. The next slot pass resets widths.
```

### 07:D5C5

Timed removal leaves the source status untouched.

```asm
; Source    M   X   Instruction       Interpretation
07:D5C5   8   8   JSR $D6FE         ; Release both nonzero companion pointers. This branch bypasses the REP at $D5AF.
07:D5C8   8   8   LDA $3B
07:D5CA   8   8   BEQ $07:D5CF      ; A zero +$3B suppresses the optional seven-row burst.
07:D5CC   8   8   JSR $D717         ; Otherwise call the packed burst helper.
07:D5CF   8   8   LDA #$00
07:D5D1   8   8   JSL $08DFF5       ; Call the shared encounter helper with A zero.
07:D5D5   8   8   JML $00DB5C       ; Release through $00:DB5C without the linked event-status clear.
```

### 07:D5D9

Direct removal permits later camera re-admission.

```asm
; Source    M   X   Instruction       Interpretation
07:D5D9   8   8   JSR $D6FE         ; Release any remaining linked records.
07:D5DC   8   8   JML $00DB4B       ; Use the link-aware release, clearing the WRAM source status if linked.
```

### 07:D6FE

Conditional linked cleanup shared by both retirement routes.

```asm
; Source    M   X   Instruction       Interpretation
07:D6FE   8   8   PHP               ; Save status before widening both registers.
07:D6FF   8   8   REP #$30
07:D701  16  16   LDX $36
07:D703  16  16   BEQ $07:D70B      ; Skip a missing first record.
07:D705  16  16   STZ $0000,X       ; Clear the first record occupancy and primary state.
07:D708  16  16   STZ $0002,X       ; Clear its two action bytes.
07:D70B  16  16   LDX $38
07:D70D  16  16   BEQ $07:D715      ; Skip a missing second record.
07:D70F  16  16   STZ $0000,X       ; Clear its occupancy and primary state.
07:D712  16  16   STZ $0002,X       ; Clear its two action bytes. This routine leaves the parent pointer words as they were.
07:D715  16  16   PLP               ; Restore caller widths.
```

### 07:D716

Return to the selected retirement path.

```asm
; Source    M   X   Instruction       Interpretation
07:D716   8   8   RTS               ; Return with caller M8/X8.
```

### 00:D008

Type 1 update path for the companion and impact actors.

```asm
; Source    M   X   Instruction       Interpretation
00:D008   8   8   REP #$20
00:D00A  16   8   LDA #$1818        ; Select the small actor pool.
00:D00D  16   8   TCD               ; Install the current record in D.
00:D00E  16   8   SEP #$30          ; Restore M8/X8 before examining the record.
00:D010   8   8   LDA $00
00:D012   8   8   BEQ $00:D01F      ; Skip inactive byte zero.
00:D014   8   8   LDA #$80
00:D016   8   8   TRB $0E           ; Clear bit seven at +$0E.
00:D018   8   8   LDA $0A
00:D01A   8   8   ASL A             ; Double the actor ID.
00:D01B   8   8   TAX
00:D01C   8   8   JSR ($F653,X)     ; Dispatch through the type 1 table, separate from the parent type 3 table.
00:D01F   8   8   REP #$21
00:D021  16   8   TDC
00:D022  16   8   ADC #$0020        ; Advance in 32-byte increments.
00:D025  16   8   CMP #$1D18
00:D028  16   8   BCC $00:D00D      ; Stop before $1D18 after at most forty slots.
00:D02A  16   8   SEP #$30          ; Restore byte widths.
00:D02C   8   8   RTS
```

### 00:F72B

Type 1 ID $10 veneer.

```asm
; Source    M   X   Instruction       Interpretation
00:F72B   8   8   JSL $03EAC3       ; Enter the companion handler, distinct from a type 3 $10 placement.
00:F72F   8   8   RTS
```

### 00:F7AE

Type 1 ID $2B veneer.

```asm
; Source    M   X   Instruction       Interpretation
00:F7AE   8   8   JSL $01F068       ; Dispatch the transient records allocated by the Beetron paths.
00:F7B2   8   8   RTS
```

### 00:DA97

Type 1 slot allocation from a link or burst request. M8/X16 on the reviewed calls.

```asm
; Source    M   X   Instruction       Interpretation
00:DA97   8  16   REP #$30          ; Widen both registers for scanning.
00:DA99  16  16   LDX #$1818        ; First small-effect slot at $1818.
00:DA9C  16  16   LDA $0000,X       ; Require a zero leading word.
00:DA9F  16  16   BEQ $00:DAFF      ; Return success with the free record address in X.
00:DAA1  16  16   TXA
00:DAA2  16  16   CLC
00:DAA3  16  16   ADC #$0020        ; Advance a 32-byte slot.
00:DAA6  16  16   TAX
00:DAA7  16  16   CPX #$1D18
00:DAAA  16  16   BCC $00:DA9C      ; Stop before exclusive end $1D18.
00:DAAC  16  16   SEP #$20          ; Keep X16 for return.
00:DAAE   8  16   LDA #$01          ; A nonzero value clears Z to signal failure.
00:DAB0   8  16   RTL
```

### 00:DAFF

Allocator success.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Set M and Z simultaneously, preserving the X16 address.
00:DB01   8  16   RTL
```

### 00:DB4B

Direct release enters here to clear the linked camera status.

```asm
; Source    M   X   Instruction       Interpretation
00:DB4B   8   8   SEP #$20
00:DB4D   8   8   REP #$10          ; Use a word index to address the status.
00:DB4F   8  16   LDX $0C           ; Read the event link, if any.
00:DB51   8  16   BEQ $00:DB5C      ; Skip the status write for a null link.
00:DB53   8  16   PHB
00:DB54   8  16   LDA #$7E
00:DB56   8  16   PHA
00:DB57   8  16   PLB               ; Use bank $7E for the linked byte.
00:DB58   8  16   STZ $0000,X       ; Clear the event status so a later admission is possible.
00:DB5B   8  16   PLB               ; Restore the original data bank.
```

### 00:DB5C

Common release. Shown with X16 from $DB4B. The timed call can enter with X8, which does not alter the direct-page stores.

```asm
; Source    M   X   Instruction       Interpretation
00:DB5C   8  16   REP #$20          ; Select word stores for the slot cleanup.
00:DB5E  16  16   STZ $00           ; Clear the occupancy and primary state.
00:DB60  16  16   STZ $02           ; Clear action and substate.
00:DB62  16  16   STZ $0E           ; Clear the +$0E word.
00:DB64  16  16   SEP #$20          ; Return A to byte width.
00:DB66   8  16   RTL
```

### 07:D5FA

Player interaction before dispatch.

```asm
; Source    M   X   Instruction       Interpretation
07:D5FA   8   8   PHP               ; Preserve flags across the descriptor change.
07:D5FB   8   8   REP #$20
07:D5FD  16   8   LDA #$C932
07:D600  16   8   STA $20           ; Select the $C932 descriptor.
07:D602  16   8   SEP #$20
07:D604   8   8   LDA #$80
07:D606   8   8   STA $2C           ; Seed +$2C with only bit seven set.
07:D608   8   8   JSL $08CC7F       ; Check player interaction.
07:D60C   8   8   JSR $D6E8         ; Restore the descriptor selected by local bit $04.
07:D60F   8   8   PLP               ; Restore caller status.
```

### 07:D610

Return after PLP.

```asm
; Source    M   X   Instruction       Interpretation
07:D610   8   8   RTS               ; Return with caller M8/X8.
```

### 07:D611

Post-action interaction pass.

```asm
; Source    M   X   Instruction       Interpretation
07:D611   8   8   PHP
07:D612   8   8   SEP #$20
07:D614   8   8   LDA $2C
07:D616   8   8   AND #$7F
07:D618   8   8   BEQ $07:D629      ; Ignore bit seven and skip the pass if no low bits are present.
07:D61A   8   8   JSL $08CD2E       ; Process the recorded contact.
07:D61E   8   8   LDA $0A03
07:D621   8   8   BIT #$08
07:D623   8   8   BEQ $07:D629      ; Unless player contact bit $08 is set, skip the second operation.
07:D625   8   8   JSL $08DBE4       ; Invoke the additional player contact helper.
07:D629   8   8   PLP               ; Restore status.
```

### 07:D62A

Return after PLP.

```asm
; Source    M   X   Instruction       Interpretation
07:D62A   8   8   RTS               ; Resume the interaction tail with M8/X8.
```

### 07:D62B

Tracking with selector nonzero. Positive VY is upward.

```asm
; Source    M   X   Instruction       Interpretation
07:D62B   8   8   PHP               ; Save caller status.
07:D62C   8   8   SEP #$20
07:D62E   8   8   LDA $3A
07:D630   8   8   BEQ $07:D647      ; Zero selects the alternate acceleration sign.
07:D632   8   8   JSL $00D974       ; Integrate before the speed limit.
07:D636   8   8   REP #$20
07:D638  16   8   LDA $1C
07:D63A  16   8   BMI $07:D65A      ; Leave negative VY alone on this path.
07:D63C  16   8   LDA #$0300
07:D63F  16   8   CMP $1C
07:D641  16   8   BCS $07:D65A      ; No change through positive $0300.
07:D643  16   8   STA $1C           ; Cap positive stored velocity to 768 subpixels per update.
07:D645  16   8   BRA $07:D65A      ; Join the common terrain sweep.
```

### 07:D647

Tracking with selector zero and the shared terrain test.

```asm
; Source    M   X   Instruction       Interpretation
07:D647   8   8   JSL $00D93A       ; Subtract the acceleration magnitude from VY and integrate.
07:D64B   8   8   REP #$20
07:D64D  16   8   LDA $1C
07:D64F  16   8   BPL $07:D65A      ; A nonnegative VY needs no negative cap.
07:D651  16   8   LDA #$FD00
07:D654  16   8   CMP $1C
07:D656  16   8   BCC $07:D65A      ; If unsigned $FD00 is below the negative velocity word, its magnitude is already small enough.
07:D658  16   8   STA $1C           ; Cap negative stored velocity to -768 subpixels per update.
07:D65A  16   8   SEP #$20          ; Use byte fields for contact processing.
07:D65C   8   8   LDA #$01
07:D65E   8   8   STA $2F           ; Set the collision selector.
07:D660   8   8   JSL $08CD5E       ; Test the updated position.
07:D664   8   8   LDA $2B
07:D666   8   8   BIT #$0C
07:D668   8   8   BEQ $07:D66E      ; Neither vertical bit set keeps the stored velocity.
07:D66A   8   8   STZ $1C           ; Clear VY low for either contact.
07:D66C   8   8   STZ $1D           ; Clear VY high.
07:D66E   8   8   PLP               ; Restore the caller status.
```

### 07:D66F

Return after PLP.

```asm
; Source    M   X   Instruction       Interpretation
07:D66F   8   8   RTS               ; Return to the tracking action with M8/X8.
```

### 07:D6B6

Multiple interaction descriptors selected by phase.

```asm
; Source    M   X   Instruction       Interpretation
07:D6B6   8   8   LDA $3E
07:D6B8   8   8   BIT #$02
07:D6BA   8   8   BEQ $07:D6CF      ; Skip the additional attack probe unless flag $02 is set.
07:D6BC   8   8   STZ $28           ; Temporarily select response byte zero.
07:D6BE   8   8   REP #$20
07:D6C0  16   8   LDA #$C950
07:D6C3  16   8   STA $20           ; Install $C950 for the first probe.
07:D6C5  16   8   SEP #$20
07:D6C7   8   8   JSL $08D79A       ; Call the shared hit routine.
07:D6CB   8   8   LDA #$03
07:D6CD   8   8   STA $28           ; Set response byte three after that call.
07:D6CF   8   8   REP #$20
07:D6D1  16   8   LDA #$C946
07:D6D4  16   8   STA $20           ; Install $C946 for the common probe.
07:D6D6  16   8   SEP #$20
07:D6D8   8   8   JSL $08D79A       ; Check for a hit.
07:D6DC   8   8   BNE $07:D6E7      ; Return immediately on nonzero, preserving its flags for the caller.
07:D6DE   8   8   SEP #$20
07:D6E0   8   8   JSR $D6E8         ; Otherwise select the body descriptor.
07:D6E3   8   8   JSL $08D79A       ; The body check supplies the final flags.
07:D6E7   8   8   RTS
```

### 07:D6E8

Choose the base body descriptor.

```asm
; Source    M   X   Instruction       Interpretation
07:D6E8   8   8   PHP               ; Save widths.
07:D6E9   8   8   REP #$20
07:D6EB  16   8   LDA $3E
07:D6ED  16   8   BIT #$0004        ; Only low-byte mask $04 participates in this word test.
07:D6F0  16   8   BNE $07:D6F7      ; Bit set selects the changed body.
07:D6F2  16   8   LDA #$C928
07:D6F5  16   8   BRA $07:D6FA      ; Otherwise use $C928.
```

### 07:D6F7

Changed body or common store. A16 from REP at $D6E9.

```asm
; Source    M   X   Instruction       Interpretation
07:D6F7  16   8   LDA #$C93C        ; Select $C93C after the special transition.
07:D6FA  16   8   STA $20           ; Store the selected descriptor offset.
07:D6FC  16   8   PLP               ; Restore status.
```

### 07:D6FD

Return after PLP.

```asm
; Source    M   X   Instruction       Interpretation
07:D6FD   8   8   RTS               ; Both local callers supply M8/X8.
```

### 08:CB42

Shared random update as called from a successful special effect allocation.

```asm
; Source    M   X   Instruction       Interpretation
08:CB42  16  16   PHP               ; Save entry status with A16/X16.
08:CB43  16  16   REP #$20
08:CB45  16  16   LDA $09D6
08:CB48  16  16   ASL A
08:CB49  16  16   CLC
08:CB4A  16  16   ADC $09D6         ; Build three times the original random word modulo 65536.
08:CB4D  16  16   XBA               ; Swap the two bytes.
08:CB4E  16  16   SEP #$20
08:CB50   8  16   STA $09D7         ; Store the high byte of the product in the high state byte.
08:CB53   8  16   CLC
08:CB54   8  16   ADC $09D6         ; Add that byte to the prior low state byte with carry cleared.
08:CB57   8  16   STA $09D6         ; Store the new low byte.
08:CB5A   8  16   PLP               ; Restore M16/X16 for the caller.
```

### 08:CB5B

Return after PLP.

```asm
; Source    M   X   Instruction       Interpretation
08:CB5B  16  16   RTL               ; Return to the low-nibble placement calculation.
```

### 2A:A800

Stage-change entry taken by the $33 impact, with no caller coordinate displacement.

```asm
; Source    M   X   Instruction       Interpretation
2A:A800   8   8   PHP               ; Save parent status.
2A:A801   8   8   SEP #$30          ; Select byte registers.
2A:A803   8   8   STZ $002C         ; Clear X displacement low.
2A:A806   8   8   STZ $002D         ; Clear X displacement high.
2A:A809   8   8   STZ $002E         ; Clear Y displacement low.
2A:A80C   8   8   STZ $002F         ; Clear Y displacement high.
2A:A80F   8   8   BRA $2A:A814      ; Join the common selector calculation.
```

### 2A:A814

Resolve the stage-relative directory and then an absolute recipe word. The two lookup levels have different bases.

```asm
; Source    M   X   Instruction       Interpretation
2A:A814   8   8   XBA
2A:A815   8   8   LDA #$00
2A:A817   8   8   XBA               ; The two XBA operations zero-extend the byte selector.
2A:A818   8   8   ASL A
2A:A819   8   8   TAY               ; Keep twice the selector in Y.
2A:A81A   8   8   PHD               ; Save the current actor direct page.
2A:A81B   8   8   PHB
2A:A81C   8   8   LDA #$04
2A:A81E   8   8   PHA
2A:A81F   8   8   PLB               ; Set DBR to $04.
2A:A820   8   8   PEA $0000
2A:A823   8   8   PLD               ; Use direct page zero for the stage-change scratch fields.
2A:A824   8   8   REP #$31          ; Widen A and indexes and clear carry.
2A:A826  16  16   LDA $1FAD
2A:A829  16  16   AND #$00FF
2A:A82C  16  16   ASL A             ; Double the masked stage byte. Stage 04 gives eight with carry clear.
2A:A82D  16  16   TAX
2A:A82E  16  16   TYA
2A:A82F  16  16   ADC $DE24,X       ; Add the relative stage offset $007A at $04:DE2C to the doubled selector.
2A:A832  16  16   TAX
2A:A833  16  16   LDA $DE24,X       ; Read the chosen word from $04:DE9E, $04:DEA0 or $04:DEA2.
2A:A836  16  16   STA $20           ; Keep the absolute offset of the selected bank-$04 record.
2A:A838  16  16   LDX #$5000
2A:A83B  16  16   STX $1FDE         ; Set the initial stage-change destination control word.
2A:A83E  16  16   LDX $09C5
2A:A841  16  16   STX $1FEA         ; Copy the corresponding current control word.
2A:A844  16  16   LDX #$0000        ; Begin at layer bias zero.
2A:A847  16  16   LDA ($20)
2A:A849  16  16   BNE $2A:A84E      ; Each of the three selected records starts with a nonzero word.
2A:A84B  16  16   JMP $A8EB         ; Only an empty record jumps directly to the epilogue.
```

### 2A:A84E

Layer choice.

```asm
; Source    M   X   Instruction       Interpretation
2A:A84E  16  16   LSR A
2A:A84F  16  16   BCS $2A:A860      ; Header bit zero is set on all three records. Branch with X still zero for foreground.
```

### 2A:A860

Interpret the single vertical strip used by all three selectors.

```asm
; Source    M   X   Instruction       Interpretation
2A:A860  16  16   STX $28           ; Save zero layer bias.
2A:A862  16  16   LDY #$0001        ; Start at record offset one.
2A:A865  16  16   REP #$20
2A:A867  16  16   STZ $1FE2         ; Reset the first-cell flag.
2A:A86A  16  16   STZ $1FE0         ; Reset the per-strip count.
2A:A86D  16  16   LDX #$0020
2A:A870  16  16   STZ $1FE6         ; Default to the horizontal coordinate.
2A:A873  16  16   LDA ($20),Y       ; Read the control at offset one, then the terminator at offset eight on the next iteration.
2A:A875  16  16   AND #$007F
2A:A878  16  16   BEQ $2A:A8EB      ; Masked zero ends each of the three lists.
2A:A87A  16  16   LSR A             ; Control $8D becomes $0D after the mask. Shift yields six cells and carry one.
2A:A87B  16  16   BCC $2A:A886      ; Carry set retains the vertical path.
2A:A87D  16  16   LDX #$0001
2A:A880  16  16   INC $1FE6
2A:A883  16  16   INC $1FE6         ; Select Y at scratch offset two.
2A:A886  16  16   STX $08
2A:A888  16  16   STA $0A           ; Store the six-cell count.
2A:A88A  16  16   LDA ($20),Y
2A:A88C  16  16   AND #$0081
2A:A88F  16  16   STA $1FE4         ; Keep status bits seven and zero separately.
2A:A892  16  16   INY
2A:A893  16  16   LDA ($20),Y
2A:A895  16  16   CLC
2A:A896  16  16   ADC $2C
2A:A898  16  16   STA $00           ; The X displacement is zero, so the record supplies the integer X directly.
2A:A89A  16  16   INY
2A:A89B  16  16   INY
2A:A89C  16  16   LDA ($20),Y
2A:A89E  16  16   CLC
2A:A89F  16  16   ADC $2E
2A:A8A1  16  16   STA $02           ; Store the unshifted Y base.
2A:A8A3  16  16   INY
2A:A8A4  16  16   INY
2A:A8A5  16  16   LDA ($20),Y
2A:A8A7  16  16   CLC
2A:A8A8  16  16   ADC $20           ; Add the record-relative source displacement. Selector zero yields $04:E237, the other two yield $04:E243.
2A:A8AA  16  16   STA $24           ; Store the calculated source offset for six consecutive words.
2A:A8AC  16  16   INY
2A:A8AD  16  16   INY
2A:A8AE  16  16   PHY               ; Save the next control position.
2A:A8AF  16  16   LDA $28
2A:A8B1  16  16   BNE $2A:A8B9      ; A nonzero bias would select the other layer. None of these records takes that branch.
2A:A8B3  16  16   JSL $08CC28       ; Resolve the foreground coordinate into a map offset.
2A:A8B7  16  16   BRA $2A:A8BD      ; Continue at the common store.
```

### 2A:A8BD

Foreground map write loop for the selected strip.

```asm
; Source    M   X   Instruction       Interpretation
2A:A8BD  16  16   PLY               ; Restore the cursor to the record terminator.
2A:A8BE  16  16   CLC
2A:A8BF  16  16   ADC $28
2A:A8C1  16  16   TAX
2A:A8C2  16  16   LDA ($24)         ; Fetch one source word through the calculated pointer in bank $04.
2A:A8C4  16  16   STA $7E2800,X     ; Write the foreground map at $7E:2800 plus the calculated byte offset.
2A:A8C8  16  16   JSR $A8EF         ; The per-cell helper runs after the WRAM update.
2A:A8CB  16  16   INC $24
2A:A8CD  16  16   INC $24           ; Two increments advance by one 16-bit element.
2A:A8CF  16  16   PHX
2A:A8D0  16  16   LDX $1FE6         ; Load index two for these vertical strips.
2A:A8D3  16  16   LDA $00,X
2A:A8D5  16  16   CLC
2A:A8D6  16  16   ADC #$0010
2A:A8D9  16  16   STA $00,X         ; Advance Y by 16 pixels.
2A:A8DB  16  16   PLX
2A:A8DC  16  16   DEC $0A
2A:A8DE  16  16   BNE $2A:A8AE      ; Repeat until six cells have been submitted.
2A:A8E0  16  16   LDA $1FE0
2A:A8E3  16  16   BEQ $2A:A8E8      ; Skip the strip-end helper if the count remains zero.
2A:A8E5  16  16   JSR $A95A         ; Otherwise process the pending strip-end work.
2A:A8E8  16  16   JMP $A867         ; Inspect the following control byte, zero at offset eight.
```

### 2A:A8EB

Map service epilogue.

```asm
; Source    M   X   Instruction       Interpretation
2A:A8EB  16  16   PLB               ; Restore the inherited data bank before the $C97D lookups in bank $07 code.
2A:A8EC  16  16   PLD               ; Restore the parent direct page.
2A:A8ED  16  16   PLP               ; Restore incoming status.
```

### 2A:A8EE

Return after PLP.

```asm
; Source    M   X   Instruction       Interpretation
2A:A8EE   8   8   RTL               ; Return with the M8/X8 supplied by Beetron.
```

### 03:EAC3

Type 1 ID $10 consumes its initial parameter as a four-byte row selector.

```asm
; Source    M   X   Instruction       Interpretation
03:EAC3   8   8   LDA $01
03:EAC5   8   8   BNE $03:EB03      ; An initialized slot uses its action table.
03:EAC7   8   8   INC $01           ; Mark the slot initialized.
03:EAC9   8   8   LDA $0B
03:EACB   8   8   STZ $0B           ; Consume the initial $11 or $12 parameter immediately after loading it.
03:EACD   8   8   ASL A
03:EACE   8   8   ASL A
03:EACF   8   8   TAY               ; Two shifts give byte offsets $44 and $48 for the two Beetron links.
03:EAD0   8   8   LDA $E7EF,Y       ; Use the indexed metadata row.
03:EAD3   8   8   TAX
03:EAD4   8   8   LDA #$02
03:EAD6   8   8   STA $7F82FE       ; Set the shared byte to two.
03:EADA   8   8   LDA $7F8200,X
03:EADE   8   8   STA $18           ; Load the indexed runtime slot byte.
03:EAE0   8   8   LDA $11
03:EAE2   8   8   BIT #$0E
03:EAE4   8   8   BNE $03:EAF2      ; An existing flag mask skips the default flag assignment.
03:EAE6   8   8   AND #$70
03:EAE8   8   8   STA $11           ; Preserve selected high flag bits.
03:EAEA   8   8   LDA $7F8300,X
03:EAEE   8   8   AND #$0F
03:EAF0   8   8   TSB $11           ; Apply the low nibble.
03:EAF2   8   8   LDA $E7F2,Y
03:EAF5   8   8   STA $12           ; Set +$12 from row byte three.
03:EAF7   8   8   LDA $E7F0,Y
03:EAFA   8   8   STA $16           ; Set +$16 from row byte one.
03:EAFC   8   8   LDA $E7F1,Y
03:EAFF   8   8   JML $08C690       ; Submit the initial selector from row byte two.
```

### 03:EB03

Initialized companion dispatch.

```asm
; Source    M   X   Instruction       Interpretation
03:EB03   8   8   LDX $02           ; Read the action byte seeded by Beetron.
03:EB05   8   8   JMP ($EB08,X)     ; Offset $0C selects the parameter-controlled update.
```

### 03:EB98

A nonzero new parameter requests a new animation for the companion.

```asm
; Source    M   X   Instruction       Interpretation
03:EB98   8   8   LDA $0B
03:EB9A   8   8   BEQ $03:EBA6      ; No new value goes to the ordinary advance.
03:EB9C   8   8   AND #$7F          ; Discard the high bit.
03:EB9E   8   8   JSL $08C690       ; Submit the remaining seven bits.
03:EBA2   8   8   STZ $0B           ; Clear the request byte after consumption.
03:EBA4   8   8   BRA $03:EBAA      ; Skip ordinary advancement on the same update.
```

### 03:EBA6

Companion display gate.

```asm
; Source    M   X   Instruction       Interpretation
03:EBA6   8   8   JSL $08C673       ; Advance normally while no parameter is pending.
03:EBAA   8   8   LDA $03           ; Read the byte controlled by the parent at activation and during departure.
03:EBAC   8   8   BNE $03:EBAF      ; A nonzero value reaches presentation.
03:EBAE   8   8   RTL               ; Remain allocated and return without presentation on zero.
```

### 03:EBAF

Show the linked record.

```asm
; Source    M   X   Instruction       Interpretation
03:EBAF   8   8   JML $00D859       ; Tail-call presentation for a nonzero +$03.
```

### 08:DAFD

Common damage path leading to a negative result. A8/X16 in the hit handler.

```asm
; Source    M   X   Instruction       Interpretation
08:DAFD   8  16   LDA $27
08:DAFF   8  16   AND #$7F          ; Use the low seven bits of +$27.
08:DB01   8  16   SEC
08:DB02   8  16   SBC $F3A4,Y       ; Subtract the indexed damage byte with carry set.
08:DB05   8  16   BMI $08:DB28      ; A negative result selects the zero-health branch.
08:DB07   8  16   BEQ $08:DB28      ; So does an exact zero.
08:DB09   8  16   STA $27           ; Otherwise keep the remaining value.
```

### 08:DB28

One producer of the negative result at the Beetron interaction tail.

```asm
; Source    M   X   Instruction       Interpretation
08:DB28   8  16   STZ $27           ; Clear remaining health.
08:DB2A   8  16   LDA #$FF
08:DB2C   8  16   STA $0004         ; Publish $FF in the result scratch byte.
08:DB2F   8  16   LDA #$06
08:DB31   8  16   STA $0001,X       ; Set action byte one of the incoming projectile record to $06.
08:DB34   8  16   LDA #$80
08:DB36   8  16   TSB $27           ; Set the high flag in the target health byte.
```

### 08:DB54

Preserve the result across the common hit helper.

```asm
; Source    M   X   Instruction       Interpretation
08:DB54   8  16   LDA $0004
08:DB57   8  16   PHA               ; Push the primary result from $0004.
08:DB58   8  16   LDA $0005
08:DB5B   8  16   PHA               ; Push the secondary flag from $0005.
08:DB5C   8  16   PHX
08:DB5D   8  16   JSL $08E191       ; Run the hit feedback helper with X saved.
08:DB61   8  16   PLX
08:DB62   8  16   REP #$20
08:DB64  16  16   LDA $0000
08:DB67  16  16   STA $0033,X       ; Copy the first returned word to the projectile.
08:DB6A  16  16   LDA $0002
08:DB6D  16  16   STA $0035,X       ; Copy the next word.
08:DB70  16  16   SEP #$30          ; Restore byte widths.
08:DB72   8   8   PLA
08:DB73   8   8   BEQ $08:DB77      ; Only a nonzero secondary flag sets V here.
08:DB75   8   8   SEP #$40
08:DB77   8   8   PLA               ; Pop the primary result last. A value of $FF sets N for the negative return path.
08:DB78   8   8   RTL
```

## Sources

- `docs/enemies/native/review/X2-Beetron.md`
- `docs/enemies/native/beetron-terrain-impact-source.json`
- `docs/enemies/common-enemy-roster.md`
- `EnemyExtractor/Data/catalog.json`
- `XSharp.Enemies.X2/Enemies/Functional/Beetron.cs`
- `XSharp.Tests/X2BeetronReviewTests.cs`
- `XSharp.Tests/BeetronControlTests.cs`
- `XSharp.LevelSandbox/Assets/Levels/X2/04.xlevel`
- `docs/parity/native-code/x2/x2-proximity.md`
- `docs/parity/native-code/x2/x2-boot-scheduler.md`
- `docs/enemies/native/conversion-progress.json`
- `docs/parity/native-code/x2/x2-sea-canthller.md`

## Open questions

- The current stage 04 package has original_object entries for both $22 rows, index 2 at (280,2656) and index 45 at (1688,1536), both parameter zero. This is placement evidence. Actual runtime admission, slot competition and a live comparison were not measured.
- Beetron.cs lines 45-63 and 105-130 start in Align with a 192-pixel player range, and lines 65-70 use a fixed twelve-update windup. The reviewed ROM starts with the linked allocation and contact gate, uses camera bounds and tests animation bit seven. No exact animation duration is inferred from that status test.
- Beetron.cs lines 72-95 return to Align after a stationary 32-update timeout or when rebound X stops being negative. The native timeout selects primary $04 and the ordinary rebound waits for two animation events. The managed terrain path at lines 150-162 uses BlockedRight without testing for the $33 special branch. The retained tests cover ordinary charge and rebound rather than these full encounter branches.
- The stage 04 scripts, table strides and destination coordinates are statically resolved. No rendered map, animation duration, slot occupancy history or live trajectory was tested. The first three coordinates and Y cutoffs describe alternatives selected by the current actor Y, not a fixed association between one placement and one row.
- The seven packed attempts can consume at most seven type 1 slots before the 16 column attempts. When both stages execute without intervening allocation, successes depend on the free records. Failed column attempts advance neither the random state here nor the scratch Y. The standalone controller has no corresponding child allocation or explicit foreground mutation in its impact branch.
- The negative branch after the interaction checks is described by its returned flags. External hit rules, presentation helpers, precise reachability of intermediate branches, and uses of the global position pair outside this actor remain unresolved.
- Both original stage 04 rows are confirmed at $29:E29F and $29:E3E3. The linked records are type 1 ID $10, not two more $22 placements. Their explicit +$03 display gate and one-shot parameter processing are separate from the transient $2B effect behavior. Individual effect trajectories are outside this review.
