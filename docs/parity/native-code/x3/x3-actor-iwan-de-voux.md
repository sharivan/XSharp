# X3 — Iwan de Voux placement, hanging pieces and first fall

US X3 SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. Event $29 reaches the same controller for both De Voux variants. Roster.cs chooses Iwan outside levels 1 and 2. The default X3/07 package contains six type-3 records for $29. Indices 12, 26 and 115 have subtypes $83, $82 and $88 and bypass the ceiling pieces. Indices 27, 108 and 125 have subtypes $05, $07 and $09. Each successful piece reservation publishes the parent address at $7F:CD9A, $7F:CD9E or $7F:CDA2 respectively. None of these three placements shares an owner word. The stage-6 managed test is a factory check. With no obstruction the direct fall advances 4.125 pixels on its first motion call. The hanging route reaches 4 on call 16, 4.25 on call 17 and clamps to 4 on call 18. The gate compares the old speed before integration.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Enemy direct page | +$01 | 1 | Primary byte offset. 0 initializes, 2 updates and 4 removes. | `07:E9EF`, `07:EA0B`, `07:EA42`, `07:EAC8`, `07:EACF` |
| Enemy direct page | +$02 | 1 | Action offset in the seven-word table. A secondary use during retirement distinguishes defeat from silent removal. | `07:EAA4`, `07:EAE2`, `07:EB29`, `07:EB39`, `07:EBAA`, `07:EC5F` |
| Enemy direct page | +$0B | 1 | Bit 7 bypasses all ceiling pieces. Hanging placements use the remaining seven bits as a shared owner index. | `07:EA17`, `07:EDDB`, `07:EE1D` |
| Enemy direct page | +$05 | 2 | Integer X word in pixels, used for player distance and copied into the shell. | `07:ED3A`, `07:ED57`, `07:EE0B` |
| Enemy direct page | +$08 | 2 | Integer Y in pixels. Shake writes only the low byte and retains the fraction at +$07. | `07:EB23`, `07:EB35`, `07:EB4E`, `07:ED5C` |
| Enemy direct page | +$10 | 1 | Saved attributes copied into both shell flag bytes. Bit 6 changes with horizontal facing. | `07:EA15`, `07:ED63`, `07:EC29`, `07:EC41` |
| Enemy direct page | +$1A | 2 | Signed horizontal speed in 1/256 pixel per update. Reflections negate the whole word. | `07:EA73`, `07:EA75`, `07:EC1F`, `07:EC55` |
| Enemy direct page | +$1C | 2 | Positive-up signed speed in 1/256 pixel per update. $FC00 is downward 4 and $0380 is upward 3.5. | `07:EA6F`, `07:EB62`, `07:EB6C`, `07:EC0E` |
| Enemy direct page | +$1E | 1 | Acceleration subtracted from the positive-up Y speed. Values $20 and $40 differ between direct and delayed starts. | `07:EA64`, `07:EB3D`, `07:EB70`, `07:EC14` |
| Enemy direct page | +$2B | 1 | Contact flags. Bit 2 is the floor result. Bits 0 and 1 select side reflection only without floor contact. | `07:EB7F`, `07:EBE5` |
| Enemy direct page | +$2F | 1 | First-fall probe flag cleared on hanging entry and set by both fall paths. | `07:EA5B`, `07:EA68`, `07:EB41` |
| Enemy direct page | +$35 | 1 | Nonzero gates the core contact pass and admits ball movement in both falling states. | `07:EA2E`, `07:EAA9`, `07:EB51`, `07:EBB7` |
| Enemy direct page | +$36 | 1 | Reused countdown. 30 for shaking, 48 at shell loss and 120 on spike contact. | `07:EB21`, `07:EB2F`, `07:EB5B`, `07:EBB4`, `07:EBC1` |
| Enemy direct page | +$38 | 1 | Before shaking, save only the low integer Y byte. | `07:EB25`, `07:EB33` |
| Enemy direct page | +$3E | 2 | Address of the shell record. This is distinct from the group-indexed ceiling owner word. | `07:ED55` |
| Low WRAM | $09DD | 2 | Integer player X used by the horizontal trigger. | `07:ED3D` |
| Bank $7F | $CD90 + 2 * group | 2 | Word containing the parent direct-page address. No generation or identity tag is tested. Groups 5, 7 and 9 address $CD9A, $CD9E and $CDA2. | `07:EE25`, `02:F68B`, `02:F6BB` |
| Enemy data bank $06 | $C309 + 4 * i | 4 | Four signed word pairs for i = 0 through 3. Pixel offsets are (-7,8), (7,8), (-10,0) and (10,0). | `07:EE0E`, `07:EE17` |
| Enemy data bank $06 | $C319 + i | 1 | Four one-byte selectors in call order. | `07:EDEE` |
| Enemy data bank $06 | $C31D + i | 1 | Signed acceleration sequence 8, -8, 16, -16. The integrator subtracts each value. | `07:EDF4` |
| Enemy data bank $06 | $C321 + 2 * i | 2 | Signed initial horizontal speed words -80, 80, -160 and 160. Initialization clears these before integration. | `07:EE02` |
| Effect direct page | +$01 | 1 | Primary offset for the attached or falling effect. Offset 4 releases the slot. | `02:F65B`, `02:F669`, `02:F6A7`, `02:F6DF` |
| Effect direct page | +$02 | 1 | Action 0 reads owner state. Action 2 is free flight and still checks owner existence. | `02:F699`, `02:F6CF` |
| Effect direct page | +$03 | 1 | Flight counter, initialized to 30 by the parent and decremented before each motion test. | `07:EDE7`, `02:F6D9`, `02:F6E2` |
| Effect direct page | +$0B | 1 | Parent placement group used to resolve the owner at every update. | `07:EDDF`, `02:F684`, `02:F6B4` |
| Effect direct page | +$1A | 2 | The parent seeds the speed, then the effect clears it on entry. | `07:EE05`, `02:F677` |
| Effect direct page | +$1F | 1 | Horizontal acceleration byte retained across the speed reset. | `07:EDF7`, `02:D7DC` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:DCCD` | `10 DD` | `00` | `00:DD10` | `00:DCCC` | Local enemy dispatch subroutine. |
| `00:FA81` | `D4 FB` | `00` | `00:FBD4` | `00:DD24` | Word at $FA2F plus twice $29. |
| `00:FBD5` | `EF E9 07` | encoded | `07:E9EF` | `00:FBD4` | Long call for both stage variants. |
| `07:E9F5` | `01 EA` | `07` | `07:EA01` | `07:E9F1` | Initialization at offset 0. |
| `07:E9F7` | `90 EA` | `07` | `07:EA90` | `07:E9F1` | Active routine at offset 2. |
| `07:E9F9` | `E2 EA` | `07` | `07:EAE2` | `07:E9F1` | Removal at offset 4. |
| `07:EA02` | `5C E1 02` | encoded | `02:E15C` | `07:EA01` | Common five-byte record initializer. |
| `07:EA1C` | `47 EA` | `07` | `07:EA47` | `07:EA1B` | Hanging placement branch. |
| `07:EA21` | `5E EA` | `07` | `07:EA5E` | `07:EA20` | Direct falling branch. |
| `07:EA28` | `FE EC` | `07` | `07:ECFE` | `07:EA27` | Reserve the separate projectile shell. |
| `07:EA4A` | `BC ED` | `07` | `07:EDBC` | `07:EA49` | First of the four fixed piece indices. |
| `07:EAD4` | `17 EB` | `07` | `07:EB17` | `07:EAA6` | Action 0 waits for the player. |
| `07:EAD6` | `2C EB` | `07` | `07:EB2C` | `07:EAA6` | Action 2 counts down the shake. |
| `07:EAD8` | `51 EB` | `07` | `07:EB51` | `07:EAA6` | Action 4 starts the first fall. |
| `07:EADA` | `B7 EB` | `07` | `07:EBB7` | `07:EAA6` | Action 6 performs subsequent flight. |
| `07:EADC` | `35 EC` | `07` | `07:EC35` | `07:EAA6` | Action 8 chooses direction. |
| `07:EADE` | `62 EC` | `07` | `07:EC62` | `07:EAA6` | Action $0A handles the spike timer. |
| `07:EAE0` | `AB EC` | `07` | `07:ECAB` | `07:EAA6` | Action $0C processes reconstruction. |
| `07:EB1B` | `38 ED` | `07` | `07:ED38` | `07:EB1A` | Horizontal proximity test. |
| `07:EB2D` | `53 ED` | `07` | `07:ED53` | `07:EB2C` | Synchronize the shell before the shake. |
| `07:EB75` | `C2 D7 02` | encoded | `02:D7C2` | `07:EB74` | Signed acceleration and movement. |
| `07:EB79` | `F7 C0 04` | encoded | `04:C0F7` | `07:EB78` | Terrain correction after movement. |
| `07:EB7D` | `53 ED` | `07` | `07:ED53` | `07:EB7C` | Synchronize the shell after correction. |
| `07:EDBF` | `59 D8 02` | encoded | `02:D859` | `07:EDBE` | Reserve a small effect record. |
| `00:F551` | `18 F6` | `00` | `00:F618` | `00:DB1B` | Word at $F527 plus twice effect ID $15. |
| `00:F619` | `5B F6 02` | encoded | `02:F65B` | `00:F618` | Ceiling effect long call. |
| `02:F661` | `67 F6` | `02` | `02:F667` | `02:F65D` | Piece initialization. |
| `02:F663` | `82 F6` | `02` | `02:F682` | `02:F65D` | Owner check and update. |
| `02:F665` | `F1 F6` | `02` | `02:F6F1` | `02:F65D` | Final release. |
| `02:F6AA` | `AE F6` | `02` | `02:F6AE` | `02:F69B` | Hanging piece response. |
| `02:F6AC` | `D9 F6` | `02` | `02:F6D9` | `02:F69B` | Free flight. |
| `02:F6ED` | `C2 D7 02` | encoded | `02:D7C2` | `02:F6EC` | Same positive-up integrator used by the body. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:DCC0

Select live enemy slots before event dispatch.

```asm
; Source    M   X   Instruction       Interpretation
00:DCC0   8   8   REP #$20
00:DCC2  16   8   LDA #$0D18        ; Start at $0D18. D is the current enemy record.
00:DCC5  16   8   TCD
00:DCC6  16   8   SEP #$30          ; Select byte A and indices before inspecting the slot.
00:DCC8   8   8   LDA $00
00:DCCA   8   8   BEQ $00:DCCF      ; A zero status skips dispatch.
00:DCCC   8   8   JSR $DD10         ; The active call snapshots position and looks up the event ID.
00:DCCF   8   8   LDA $1F27
00:DCD2   8   8   BNE $00:DCFD      ; A nonzero global gate changes the continuation.
00:DCD4   8   8   REP #$21
00:DCD6  16   8   TDC
00:DCD7  16   8   ADC #$0040        ; Advance by $40 bytes per record.
00:DCDA  16   8   CMP #$10D8
00:DCDD  16   8   BCC $00:DCC5      ; The exclusive bound $10D8 permits 15 ordinary records.
00:DCDF  16   8   SEP #$30
00:DCE1   8   8   RTS
```

### 00:DD10

Dispatch through the bank-zero enemy table.

```asm
; Source    M   X   Instruction       Interpretation
00:DD10   8   8   REP #$20
00:DD12  16   8   LDA $05
00:DD14  16   8   STA $22           ; Save the integer X word at +$22.
00:DD16  16   8   LDA $08
00:DD18  16   8   STA $24           ; Save the integer Y word at +$24.
00:DD1A  16   8   SEP #$20          ; Restore byte A before the ID calculation.
00:DD1C   8   8   LDA #$80
00:DD1E   8   8   TRB $0E           ; Clear the current submission flag.
00:DD20   8   8   LDA $0A           ; Read event $29.
00:DD22   8   8   ASL A             ; Double the ID to byte offset $52.
00:DD23   8   8   TAX
00:DD24   8   8   JMP ($FA2F,X)     ; Read $00:FA81 and jump within program bank $00.
```

### 00:FBD4

Event $29 bridge.

```asm
; Source    M   X   Instruction       Interpretation
00:FBD4   8   8   JSL $07E9EF       ; Both names reach the same long target. This bridge reads no stage selector.
00:FBD8   8   8   RTS
```

### 07:E9EF

Select the primary routine in bank $07.

```asm
; Source    M   X   Instruction       Interpretation
07:E9EF   8   8   LDX $01           ; Index directly with the primary routine byte.
07:E9F1   8   8   JSR ($E9F5,X)     ; The first three entries select initialization, active behavior and final removal.
07:E9F4   8   8   RTL
```

### 07:EA01

Decode the placement after common initialization.

```asm
; Source    M   X   Instruction       Interpretation
07:EA01   8   8   JSL $02E15C       ; The common five-byte row starts at $06:E28E + 5 times ($29 - 1) = $06:E356. The last three bytes give contact 2, HP 10 and receiver 2. The initializer clears both velocity words and both acceleration bytes.
07:EA05   8   8   LDA #$04
07:EA07   8   8   STA $12
07:EA09   8   8   LDA #$02
07:EA0B   8   8   STA $01           ; Select the active routine.
07:EA0D   8   8   STZ $02           ; Default to hanging action zero.
07:EA0F   8   8   JSL $02E13F       ; Invoke shared setup before saving the live attribute byte.
07:EA13   8   8   LDA $11
07:EA15   8   8   STA $10           ; Keep a reusable attribute copy.
07:EA17   8   8   LDA $0B
07:EA19   8   8   BMI $07:EA20      ; Bit 7 of the raw placement selects direct falling.
07:EA1B   8   8   JSR $EA47         ; Bit 7 clear requests four hanging pieces before shell allocation.
07:EA1E   8   8   BRA $07:EA23      ; Rejoin the common shell path.
```

### 07:EA20

Direct placement and the common shell reservation.

```asm
; Source    M   X   Instruction       Interpretation
07:EA20   8   8   JSR $EA5E         ; Bypass the ceiling calls and initialize action 4.
07:EA23   8   8   LDA #$04
07:EA25   8   8   STA $39           ; Seed the local byte with 4 on both paths.
07:EA27   8   8   JSR $ECFE         ; Reserve a separate projectile $13 record. On success the parent and shell hold reciprocal word links at +$3E.
07:EA2A   8   8   BNE $07:EA40      ; Failure takes the silent removal path.
07:EA2C   8   8   LDA #$01
07:EA2E   8   8   STA $35           ; Mark the shell active only after reservation succeeds.
07:EA30   8   8   LDA #$01
07:EA32   8   8   JSL $04B967       ; Select the body pose.
07:EA36   8   8   REP #$20
07:EA38  16   8   LDA #$C2EB
07:EA3B  16   8   STA $20           ; Save the word pointer $C2EB to the core collision record.
07:EA3D  16   8   SEP #$20
07:EA3F   8   8   RTS
```

### 07:EA40

Failed shell acquisition.

```asm
; Source    M   X   Instruction       Interpretation
07:EA40   8   8   LDA #$04
07:EA42   8   8   STA $01           ; Select removal.
07:EA44   8   8   STA $02           ; Keep the secondary byte nonzero so the removal path skips the defeat effects.
07:EA46   8   8   RTS
```

### 07:EA47

Issue four independent ceiling-piece requests.

```asm
; Source    M   X   Instruction       Interpretation
07:EA47   8   8   LDY #$00
07:EA49   8   8   JSR $EDBC         ; Begin with index 0. Neither a failure test nor a short circuit follows a call.
07:EA4C   8   8   LDY #$01
07:EA4E   8   8   JSR $EDBC         ; Attempt index 1.
07:EA51   8   8   LDY #$02
07:EA53   8   8   JSR $EDBC         ; Attempt index 2.
07:EA56   8   8   LDY #$03
07:EA58   8   8   JSR $EDBC         ; Attempt index 3.
07:EA5B   8   8   STZ $2F           ; Clear the falling probe flag while waiting.
07:EA5D   8   8   RTS
```

### 07:EA5E

Prepare a direct falling placement.

```asm
; Source    M   X   Instruction       Interpretation
07:EA5E   8   8   LDA #$04
07:EA60   8   8   STA $02           ; Start at action 4 without a shake.
07:EA62   8   8   LDA #$20
07:EA64   8   8   STA $1E           ; Vertical acceleration is 32 subpixels per update squared.
07:EA66   8   8   LDA #$01
07:EA68   8   8   STA $2F           ; Set the first-fall probe flag.
07:EA6A   8   8   REP #$20
07:EA6C  16   8   LDA #$FC00
07:EA6F  16   8   STA $1C           ; Write signed $FC00 to the positive-up speed word. This is four pixels downward.
07:EA71  16   8   SEP #$20
07:EA73   8   8   STZ $1A           ; Clear both horizontal speed bytes.
07:EA75   8   8   STZ $1B
07:EA77   8   8   RTS
```

### 07:EA90

Dispatch an action and gate core contact on the post-action shell flag.

```asm
; Source    M   X   Instruction       Interpretation
07:EA90   8   8   LDA $10
07:EA92   8   8   TSB $11           ; OR the saved attributes back into the live byte.
07:EA94   8   8   JSL $02D58A       ; Check retention before movement.
07:EA98   8   8   BCS $07:EAC6      ; Out of range enters silent retirement.
07:EA9A   8   8   LDA $02
07:EA9C   8   8   CMP #$0A
07:EA9E   8   8   BEQ $07:EAA4      ; The spike action has its own submission gate.
07:EAA0   8   8   JSL $02D636       ; Other actions submit the position before motion.
07:EAA4   8   8   LDX $02
07:EAA6   8   8   JSR ($EAD4,X)     ; Index the seven-word action table by even byte offset.
07:EAA9   8   8   LDA $35
07:EAAB   8   8   BNE $07:EABD      ; A nonzero shell flag skips both core contact calls.
07:EAAD   8   8   JSL $04CB31       ; Test player contact first.
07:EAB1   8   8   JSL $04CB74       ; Then test the active weapons.
07:EAB5   8   8   BEQ $07:EABD      ; A zero result bypasses local feedback.
07:EAB7   8   8   BMI $07:EACD      ; A negative result selects the defeat route.
07:EAB9   8   8   LDA #$0E
07:EABB   8   8   TRB $11           ; Clear bits 1 through 3 on a surviving core hit.
07:EABD   8   8   LDA $02
07:EABF   8   8   BEQ $07:EAC5      ; The still-hanging action skips pose advance.
07:EAC1   8   8   JSL $04B94A       ; Advance after reading the resulting action.
07:EAC5   8   8   RTS
```

### 07:EAC6

Retire without the defeat branch.

```asm
; Source    M   X   Instruction       Interpretation
07:EAC6   8   8   LDA #$04
07:EAC8   8   8   STA $01           ; Select removal.
07:EACA   8   8   STA $02           ; Leave action 4 to bypass defeat effects.
07:EACC   8   8   RTS
```

### 07:EACD

Defer the defeat branch.

```asm
; Source    M   X   Instruction       Interpretation
07:EACD   8   8   LDA #$04
07:EACF   8   8   STA $01           ; Select removal on the next dispatch.
07:EAD1   8   8   STZ $02           ; Zero action distinguishes a defeated core from a culled body.
07:EAD3   8   8   RTS
```

### 07:EAE2

Resolve the two deferred outcomes.

```asm
; Source    M   X   Instruction       Interpretation
07:EAE2   8   8   LDA $02
07:EAE4   8   8   BNE $07:EB12      ; A nonzero secondary byte bypasses the four effect requests, explosion and drop.
07:EAE6   8   8   LDA #$02
07:EAE8   8   8   STA $0000         ; Build the effect request in scratch.
07:EAEB   8   8   LDA #$2B
07:EAED   8   8   STA $0001
07:EAF0   8   8   LDA #$00
07:EAF2   8   8   JSL $02D96D       ; First request.
07:EAF6   8   8   LDA #$00
07:EAF8   8   8   JSL $02D96D       ; Second request.
07:EAFC   8   8   LDA #$00
07:EAFE   8   8   JSL $02D96D       ; Third request.
07:EB02   8   8   LDA #$00
07:EB04   8   8   JSL $02D96D       ; Fourth request.
07:EB08   8   8   JSL $04D6E0       ; Perform the common explosion.
07:EB0C   8   8   LDA #$00
07:EB0E   8   8   JSL $04D5E5       ; Request the row-zero item roll.
07:EB12   8   8   JSL $02D917       ; Both paths release the actor.
07:EB16   8   8   RTS
```

### 07:EB17

Trigger only on horizontal separation below 128 pixels.

```asm
; Source    M   X   Instruction       Interpretation
07:EB17   8   8   JSR $ED53         ; Synchronize the shell before testing the player.
07:EB1A   8   8   JSR $ED38         ; Return one only inside the integer threshold.
07:EB1D   8   8   BEQ $07:EB2B      ; Zero leaves the hanging action unchanged.
07:EB1F   8   8   LDA #$1E
07:EB21   8   8   STA $36           ; Seed 30. The trigger call does not consume a count.
07:EB23   8   8   LDA $08
07:EB25   8   8   STA $38           ; Save just the low integer Y byte.
07:EB27   8   8   LDA #$02
07:EB29   8   8   STA $02           ; Select shaking at byte offset 2.
07:EB2B   8   8   RTS
```

### 07:ED38

Form the magnitude of a wrapped word difference.

```asm
; Source    M   X   Instruction       Interpretation
07:ED38   8   8   REP #$20
07:ED3A  16   8   LDA $05           ; Use integer actor X and ignore the fractional byte.
07:ED3C  16   8   SEC
07:ED3D  16   8   SBC $09DD         ; Subtract integer player X with no initial borrow.
07:ED40  16   8   BPL $07:ED46      ; Nonnegative results already have the required magnitude.
07:ED42  16   8   EOR #$FFFF        ; Complement and increment the negative result as a word.
07:ED45  16   8   INC A
07:ED46  16   8   CMP #$0080        ; Compare to $0080 before restoring byte A.
07:ED49  16   8   SEP #$20
07:ED4B   8   8   BPL $07:ED50      ; SEP preserved N from the comparison. An exact distance of 128 fails.
07:ED4D   8   8   LDA #$01          ; Return one for magnitudes 0 through 127.
07:ED4F   8   8   RTS
```

### 07:ED50

Outside the trigger range.

```asm
; Source    M   X   Instruction       Interpretation
07:ED50   8   8   LDA #$00          ; Zero also sets Z for the caller.
07:ED52   8   8   RTS
```

### 07:EB2C

End shaking on call 30 without integrating on that call.

```asm
; Source    M   X   Instruction       Interpretation
07:EB2C   8   8   JSR $ED53         ; The shell receives the old integer Y before either toggle or restoration.
07:EB2F   8   8   DEC $36           ; Consume one count without retesting player distance.
07:EB31   8   8   BNE $07:EB4A      ; Positive remaining time enters the toggle path.
07:EB33   8   8   LDA $38
07:EB35   8   8   STA $08           ; Restore the saved low integer byte. The fraction and high byte were never toggled.
07:EB37   8   8   LDA #$04
07:EB39   8   8   STA $02           ; Select the fall for the next dispatch.
07:EB3B   8   8   LDA #$40
07:EB3D   8   8   STA $1E           ; Set vertical acceleration to 64 subpixels per update squared.
07:EB3F   8   8   LDA #$01
07:EB41   8   8   STA $2F           ; Enable the first-fall probe flag.
07:EB43   8   8   LDA #$13
07:EB45   8   8   STA $2A           ; Set the vertical sample offset to 19 pixels.
07:EB47   8   8   STZ $29           ; Clear the horizontal sample offset.
07:EB49   8   8   RTS
```

### 07:EB4A

The 29 positive-count updates toggle one coordinate bit.

```asm
; Source    M   X   Instruction       Interpretation
07:EB4A   8   8   LDA $08
07:EB4C   8   8   EOR #$02          ; XOR bit 1. An initially set bit makes the first movement upward.
07:EB4E   8   8   STA $08           ; Write only the low integer byte.
07:EB50   8   8   RTS
```

### 07:ED53

Copy integer position to the attached shell.

```asm
; Source    M   X   Instruction       Interpretation
07:ED53   8   8   REP #$30
07:ED55  16  16   LDX $3E           ; Read the word projectile address at +$3E.
07:ED57  16  16   LDA $05
07:ED59  16  16   STA $0005,X       ; Leave the shell fraction at +$04 intact.
07:ED5C  16  16   LDA $08
07:ED5E  16  16   STA $0008,X       ; Leave its Y fraction at +$07 intact.
07:ED61  16  16   SEP #$20          ; Narrow A while keeping the word index.
07:ED63   8  16   LDA $10
07:ED65   8  16   STA $0011,X       ; Copy the saved attributes into the live shell byte.
07:ED68   8  16   STA $0010,X       ; Copy them into the shell backup as well.
07:ED6B   8  16   SEP #$30          ; Restore both byte widths for the action code.
07:ED6D   8   8   RTS
```

### 07:EB51

Handle loss of the shell before first-fall motion.

```asm
; Source    M   X   Instruction       Interpretation
07:EB51   8   8   LDA $35
07:EB53   8   8   BNE $07:EB60      ; An attached shell permits integration.
07:EB55   8   8   LDA #$0C
07:EB57   8   8   STA $02           ; Otherwise enter action $0C.
07:EB59   8   8   LDA #$30
07:EB5B   8   8   STA $36           ; Seed 48 calls.
07:EB5D   8   8   STZ $3A           ; Clear the rebuild phase and return without a terrain probe.
07:EB5F   8   8   RTS
```

### 07:EB60

Limit the old speed before adding acceleration, then test the corrected position.

```asm
; Source    M   X   Instruction       Interpretation
07:EB60   8   8   REP #$20
07:EB62  16   8   LDA $1C
07:EB64  16   8   CMP #$FC00        ; Compare the positive-up speed to signed -1024 subpixels.
07:EB67  16   8   BPL $07:EB72      ; For the reachable fall speeds, equality bypasses the clamp. A direct placement therefore takes one step at 4.125 pixels. The delayed route takes a step at 4.25 pixels on motion call 17 if still clear.
07:EB69  16   8   LDA #$FC00
07:EB6C  16   8   STA $1C           ; Clamp to four pixels downward only after an overshoot.
07:EB6E  16   8   SEP #$20
07:EB70   8   8   STZ $1E           ; Zero the acceleration on that clamp path.
07:EB72   8   8   SEP #$20          ; Converge at byte A regardless of the prior branch.
07:EB74   8   8   JSL $02D7C2       ; Update both signed speed words before moving.
07:EB78   8   8   JSL $04C0F7       ; Apply terrain correction before updating the shell.
07:EB7C   8   8   JSR $ED53         ; Copy the resulting integer position.
07:EB7F   8   8   LDA $2B
07:EB81   8   8   BIT #$04
07:EB83   8   8   BEQ $07:EBAD      ; Without floor contact return immediately.
```

### 07:EB87

On the first landing classify the support before choosing a new direction.

```asm
; Source    M   X   Instruction       Interpretation
07:EB87   8   8   JSL $01802B       ; An impact request precedes classification on this first landing.
07:EB8B   8   8   LDA #$13
07:EB8D   8   8   STA $2A           ; Sample 19 pixels below the integer origin.
07:EB8F   8   8   STZ $29           ; Use zero X offset.
07:EB91   8   8   JSL $04BE4F       ; Read the map attribute.
07:EB95   8   8   AND #$7F
07:EB97   8   8   CMP #$3F
07:EB99   8   8   BEQ $07:EBAE      ; Low seven bits equal to $3F select the spike timer without this ordinary reset.
07:EB9B   8   8   JSR $EE2E         ; Request two impact pieces.
07:EB9E   8   8   STZ $1C           ; Clear both vertical speed bytes.
07:EBA0   8   8   STZ $1D
07:EBA2   8   8   STZ $1A           ; Clear both horizontal speed bytes.
07:EBA4   8   8   STZ $1B
07:EBA6   8   8   STZ $1E           ; Cancel vertical acceleration.
07:EBA8   8   8   LDA #$08
07:EBAA   8   8   STA $02           ; Select action 8. Direction choice waits until the next dispatch.
07:EBAC   8   8   RTS
```

### 07:EBAD

Airborne return.

```asm
; Source    M   X   Instruction       Interpretation
07:EBAD   8   8   RTS               ; Keep the first fall active.
```

### 07:EBAE

First spike contact.

```asm
; Source    M   X   Instruction       Interpretation
07:EBAE   8   8   LDA #$0A
07:EBB0   8   8   STA $02           ; Select action $0A without issuing the ordinary impact pieces.
07:EBB2   8   8   LDA #$78
07:EBB4   8   8   STA $36           ; Store 120 in the reused timer byte.
07:EBB6   8   8   RTS
```

### 07:EBB7

The rebound state independently checks the shell.

```asm
; Source    M   X   Instruction       Interpretation
07:EBB7   8   8   LDA $35
07:EBB9   8   8   BNE $07:EBC6      ; A nonzero shell flag permits motion.
07:EBBB   8   8   LDA #$0C
07:EBBD   8   8   STA $02           ; Missing shell selects action $0C before any movement.
07:EBBF   8   8   LDA #$30
07:EBC1   8   8   STA $36           ; Seed 48 as in first fall.
07:EBC3   8   8   STZ $3A           ; Reset the local rebuild phase.
07:EBC5   8   8   RTS
```

### 07:EBC6

Process rebound motion with floor priority over a wall.

```asm
; Source    M   X   Instruction       Interpretation
07:EBC6   8   8   REP #$20
07:EBC8  16   8   LDA $1C
07:EBCA  16   8   CMP #$FC00
07:EBCD  16   8   BPL $07:EBD8      ; As on the first fall, equality with $FC00 bypasses the speed limit.
07:EBCF  16   8   LDA #$FC00
07:EBD2  16   8   STA $1C           ; Clamp to four pixels downward.
07:EBD4  16   8   SEP #$20
07:EBD6   8   8   STZ $1E           ; Disable further acceleration only when clamped.
07:EBD8   8   8   SEP #$20
07:EBDA   8   8   JSL $02D7C2       ; Update position.
07:EBDE   8   8   JSL $04C0F7       ; Resolve terrain.
07:EBE2   8   8   JSR $ED53         ; Copy the corrected integer coordinates to the shell.
07:EBE5   8   8   LDA $2B
07:EBE7   8   8   BIT #$04
07:EBE9   8   8   BNE $07:EBF0      ; A floor hit takes precedence over the following side test.
07:EBEB   8   8   BIT #$03
07:EBED   8   8   BNE $07:EC17      ; Either side bit flips the direction if there was no floor hit.
07:EBEF   8   8   RTS
```

### 07:EBF0

Classify the next floor before the ordinary rebound.

```asm
; Source    M   X   Instruction       Interpretation
07:EBF0   8   8   LDA #$13
07:EBF2   8   8   STA $2A           ; Restore the 19-pixel probe offset.
07:EBF4   8   8   STZ $29
07:EBF6   8   8   JSL $04BE4F       ; Read the support attribute.
07:EBFA   8   8   AND #$7F
07:EBFC   8   8   CMP #$3F
07:EBFE   8   8   BEQ $07:EC2C      ; Spike contact now bypasses the ordinary impact request as well.
```

### 07:EC02

Ordinary rebound.

```asm
; Source    M   X   Instruction       Interpretation
07:EC02   8   8   JSL $01802B
07:EC06   8   8   JSR $EE2E         ; Create impact pieces.
07:EC09   8   8   REP #$20
07:EC0B  16   8   LDA #$0380
07:EC0E  16   8   STA $1C           ; Set positive-up speed to $0380, or 3.5 pixels upward.
07:EC10  16   8   SEP #$20
07:EC12   8   8   LDA #$20
07:EC14   8   8   STA $1E           ; Set downward acceleration to 32 subpixels per update squared.
07:EC16   8   8   RTS
```

### 07:EC17

Side reflection without floor contact.

```asm
; Source    M   X   Instruction       Interpretation
07:EC17   8   8   REP #$20
07:EC19  16   8   LDA $1A
07:EC1B  16   8   EOR #$FFFF
07:EC1E  16   8   INC A
07:EC1F  16   8   STA $1A           ; Negate the entire horizontal speed word.
07:EC21  16   8   SEP #$20
07:EC23   8   8   LDA $11
07:EC25   8   8   EOR #$40          ; Toggle the facing bit.
07:EC27   8   8   STA $11           ; Store the new live attributes.
07:EC29   8   8   STA $10           ; Save the same value for later shell synchronization.
07:EC2B   8   8   RTS
```

### 07:EC2C

Later spike contact.

```asm
; Source    M   X   Instruction       Interpretation
07:EC2C   8   8   LDA #$0A
07:EC2E   8   8   STA $02           ; Enter the spike action.
07:EC30   8   8   LDA #$78
07:EC32   8   8   STA $36           ; Store 120, as on a first spike hit.
07:EC34   8   8   RTS
```

### 07:EC35

Direction choice below 16.

```asm
; Source    M   X   Instruction       Interpretation
07:EC35   8   8   JSL $04D308       ; Query the common direction code on the dispatch following the first landing.
07:EC39   8   8   CMP #$10
07:EC3B   8   8   BCS $07:EC4A      ; Codes at least $10 take the negative-X branch.
07:EC3D   8   8   LDA #$40
07:EC3F   8   8   TSB $11           ; Set bit 6 in both live and saved flags.
07:EC41   8   8   TSB $10
07:EC43   8   8   REP #$20
07:EC45  16   8   LDA #$0080        ; Prepare positive 128 subpixels per update.
07:EC48  16   8   BRA $07:EC55      ; Join the word store.
```

### 07:EC4A

Direction choice at least 16 and common rebound entry.

```asm
; Source    M   X   Instruction       Interpretation
07:EC4A   8   8   LDA #$40
07:EC4C   8   8   TRB $11           ; Clear bit 6 in the live and saved attributes.
07:EC4E   8   8   TRB $10
07:EC50   8   8   REP #$20
07:EC52  16   8   LDA #$FF80        ; Select -128 subpixels per update.
07:EC55  16   8   STA $1A           ; Both branches arrive with word A.
07:EC57  16   8   SEP #$20
07:EC59   8   8   LDA #$20
07:EC5B   8   8   STA $1E           ; Set 32 subpixels of vertical acceleration.
07:EC5D   8   8   LDA #$06
07:EC5F   8   8   STA $02           ; Select action 6 without integrating on the decision call.
07:EC61   8   8   RTS
```

### 02:D7C2

Derive the sign convention for both body and ceiling-piece acceleration.

```asm
; Source    M   X   Instruction       Interpretation
02:D7C2   8   8   PHP               ; Save the caller status for the shared movement tail.
02:D7C3   8   8   REP #$20
02:D7C5  16   8   SEC
02:D7C6  16   8   LDA $1E
02:D7C8  16   8   AND #$00FF        ; Mask the low acceleration byte.
02:D7CB  16   8   BIT #$0080
02:D7CE  16   8   BEQ $02:D7D3      ; A clear sign bit skips the sign extension.
02:D7D0  16   8   ORA #$FF00
02:D7D3  16   8   SBC $1C           ; Form vertical acceleration minus the old signed speed.
02:D7D5  16   8   EOR #$FFFF
02:D7D8  16   8   INC A
02:D7D9  16   8   STA $1C           ; Complement and increment yield old speed minus acceleration.
02:D7DB  16   8   SEC
02:D7DC  16   8   LDA $1F
02:D7DE  16   8   AND #$00FF        ; Select the horizontal acceleration byte.
02:D7E1  16   8   BIT #$0080
02:D7E4  16   8   BEQ $02:D7E9      ; Only negative bytes need the $FF00 extension.
02:D7E6  16   8   ORA #$FF00
02:D7E9  16   8   SBC $1A           ; Subtract the old horizontal speed before negation.
02:D7EB  16   8   EOR #$FFFF
02:D7EE  16   8   INC A
02:D7EF  16   8   STA $1A           ; The new X speed is also old speed minus signed acceleration.
02:D7F1  16   8   BRA $02:D78F      ; The shared tail adds X speed and subtracts Y speed from the two fixed-point coordinates.
```

### 02:D78F

Integrate fractional bytes and propagate carry or borrow through the high integer bytes.

```asm
; Source    M   X   Instruction       Interpretation
02:D78F  16   8   REP #$21
02:D791  16   8   LDA $04
02:D793  16   8   ADC $1A           ; Add horizontal speed to the fraction and low integer byte.
02:D795  16   8   STA $04
02:D797  16   8   SEP #$20
02:D799   8   8   LDA #$00
02:D79B   8   8   BIT $1B
02:D79D   8   8   BPL $02:D7A0      ; For a negative speed generate the $FF high extension.
02:D79F   8   8   DEC A
02:D7A0   8   8   ADC $06
02:D7A2   8   8   STA $06           ; Finish the 24-bit X update.
02:D7A4   8   8   REP #$20
02:D7A6  16   8   SEC
02:D7A7  16   8   LDA $07
02:D7A9  16   8   SBC $1C           ; Subtract the new vertical speed from the low 16 bits of Y.
02:D7AB  16   8   STA $07
02:D7AD  16   8   SEP #$20
02:D7AF   8   8   STZ $0000
02:D7B2   8   8   BIT $1D
02:D7B4   8   8   BPL $02:D7B9      ; A negative vertical speed extends with $FF.
02:D7B6   8   8   DEC $0000
02:D7B9   8   8   LDA $09
02:D7BB   8   8   SBC $0000         ; Apply the high byte and the retained borrow.
02:D7BE   8   8   STA $09           ; Commit the high integer Y byte.
02:D7C0   8   8   PLP               ; Restore the caller status. Both reviewed callers used byte A and indices.
```

### 02:D7C1

Return in the reviewed caller mode.

```asm
; Source    M   X   Instruction       Interpretation
02:D7C1   8   8   RTL               ; Return to the terrain probe or the falling piece.
```

### 07:EDBC

Construct a group-addressed ceiling piece from one of four calls.

```asm
; Source    M   X   Instruction       Interpretation
07:EDBC   8   8   REP #$10
07:EDBE   8  16   JSL $02D859       ; Ask for one $20-byte effect slot using a word index. Success returns a zero word load with byte A restored, leaving its hidden high byte zero.
07:EDC2   8  16   BNE $07:EE2B      ; Failure skips every field and the owner publication, then narrows X and Y.
07:EDC4   8  16   INC $0000,X       ; Mark the small slot active.
07:EDC7   8  16   LDA #$15
07:EDC9   8  16   STA $000A,X       ; Select effect $15.
07:EDCC   8  16   LDA $18
07:EDCE   8  16   STA $0018,X       ; Copy parent +$18.
07:EDD1   8  16   LDA $16
07:EDD3   8  16   STA $0016,X       ; Copy parent +$16.
07:EDD6   8  16   LDA $10
07:EDD8   8  16   STA $0011,X       ; Copy the saved attribute byte.
07:EDDB   8  16   LDA $0B
07:EDDD   8  16   AND #$7F
07:EDDF   8  16   STA $000B,X       ; Copy the low seven placement bits as the group.
07:EDE2   8  16   STZ $0002,X       ; Start attached.
07:EDE5   8  16   LDA #$1E
07:EDE7   8  16   STA $0003,X       ; Seed 30 for the later falling phase.
07:EDEA   8  16   TYA
07:EDEB   8  16   AND #$FF
07:EDED   8  16   TAY
07:EDEE   8  16   LDA $C319,Y       ; Index the four one-byte selectors by caller Y = 0 through 3.
07:EDF1   8  16   STA $0019,X
07:EDF4   8  16   LDA $C31D,Y
07:EDF7   8  16   STA $001F,X       ; Store signed horizontal acceleration 8, -8, 16 or -16.
07:EDFA   8  16   REP #$20
07:EDFC  16  16   TYA
07:EDFD  16  16   AND #$00FF
07:EE00  16  16   ASL A             ; Double the selector for the speed words.
07:EE01  16  16   TAY
07:EE02  16  16   LDA $C321,Y
07:EE05  16  16   STA $001A,X       ; Write the initial speed word. Effect initialization clears this exact field before free flight.
07:EE08  16  16   TYA
07:EE09  16  16   ASL A             ; Double again to form a four-byte coordinate stride.
07:EE0A  16  16   TAY
07:EE0B  16  16   LDA $05
07:EE0D  16  16   CLC
07:EE0E  16  16   ADC $C309,Y
07:EE11  16  16   STA $0005,X       ; Add the signed X offset to the integer parent X.
07:EE14  16  16   LDA $08
07:EE16  16  16   CLC
07:EE17  16  16   ADC $C30B,Y
07:EE1A  16  16   STA $0008,X       ; Add the signed Y offset to the integer parent Y.
07:EE1D  16  16   LDA $0B
07:EE1F  16  16   AND #$00FF        ; Keep the full placement byte for the group index. Bit 7 was already ruled out at $07:EA19.
07:EE22  16  16   ASL A             ; Two bytes per owner address.
07:EE23  16  16   TAX
07:EE24  16  16   TDC               ; Transfer the body direct-page address, not the just-allocated slot.
07:EE25  16  16   STA $7FCD90,X     ; Publish that word after each successful allocation. The three hanging groups in X3/07 address different words.
07:EE29  16  16   SEP #$20
07:EE2B   8  16   SEP #$10          ; Return with byte indices on success and failure.
07:EE2D   8   8   RTS
```

### 00:DB07

Run the ordinary 40-slot effect pass.

```asm
; Source    M   X   Instruction       Interpretation
00:DB07   8   8   REP #$20
00:DB09  16   8   LDA #$1818        ; Start at $1818.
00:DB0C  16   8   TCD
00:DB0D  16   8   SEP #$30          ; Restore byte widths before inspecting an effect.
00:DB0F   8   8   LDA $00
00:DB11   8   8   BEQ $00:DB1E      ; Skip an empty slot.
00:DB13   8   8   LDA #$80
00:DB15   8   8   TRB $0E
00:DB17   8   8   LDA $0A           ; Double the effect ID for the word table.
00:DB19   8   8   ASL A
00:DB1A   8   8   TAX
00:DB1B   8   8   JSR ($F527,X)     ; Effect $15 selects the word at $00:F551.
00:DB1E   8   8   REP #$21
00:DB20  16   8   TDC
00:DB21  16   8   ADC #$0020        ; Advance by $20 per record.
00:DB24  16   8   CMP #$1D18
00:DB27  16   8   BCC $00:DB0C      ; Stop at the exclusive bound $1D18.
00:DB29  16   8   SEP #$30
00:DB2B   8   8   RTS
```

### 00:F618

Enter the ceiling piece.

```asm
; Source    M   X   Instruction       Interpretation
00:F618   8   8   JSL $02F65B       ; Long call to the small effect controller.
00:F61C   8   8   RTS
```

### 02:F65B

Dispatch the piece by primary routine.

```asm
; Source    M   X   Instruction       Interpretation
02:F65B   8   8   LDX $01
02:F65D   8   8   JSR ($F661,X)     ; Offsets 0, 2 and 4 select initialization, update and release.
02:F660   8   8   RTL
```

### 02:F667

Initialize without retaining the speed word from the parent.

```asm
; Source    M   X   Instruction       Interpretation
02:F667   8   8   LDA #$02
02:F669   8   8   STA $01           ; Select update routine 2.
02:F66B   8   8   LDA #$02
02:F66D   8   8   STA $12
02:F66F   8   8   LDA $19
02:F671   8   8   JSL $04B967       ; Apply the parent-supplied selector.
02:F675   8   8   REP #$20
02:F677  16   8   STZ $1A           ; Clear the entire initial X speed word.
02:F679  16   8   STZ $1C           ; Clear Y speed as well.
02:F67B  16   8   SEP #$20
02:F67D   8   8   LDA #$40
02:F67F   8   8   STA $1E           ; Set downward acceleration to 64. The separate signed X acceleration survives.
02:F681   8   8   RTS
```

### 02:F682

Resolve the current owner before both attached and detached motion.

```asm
; Source    M   X   Instruction       Interpretation
02:F682   8   8   REP #$30
02:F684  16  16   LDA $0B
02:F686  16  16   AND #$00FF        ; Keep the piece group byte, then double it.
02:F689  16  16   ASL A
02:F68A  16  16   TAX
02:F68B  16  16   LDA $7FCD90,X     ; Read the owner word anew from bank $7F, even during free flight.
02:F68F  16  16   TAX
02:F690  16  16   SEP #$20
02:F692   8  16   LDA $0000,X       ; Test the current occupant status without checking the event ID.
02:F695   8  16   SEP #$10
02:F697   8   8   BEQ $02:F6A5      ; An empty owner bypasses motion and schedules release.
02:F699   8   8   LDX $02
02:F69B   8   8   JSR ($F6AA,X)     ; Dispatch by the local piece action byte.
02:F69E   8   8   JSL $02D58A       ; Check retention after the selected action.
02:F6A2   8   8   BCS $02:F6A5      ; A failed retention test also schedules release.
02:F6A4   8   8   RTS
```

### 02:F6A5

Defer effect cleanup.

```asm
; Source    M   X   Instruction       Interpretation
02:F6A5   8   8   LDA #$04
02:F6A7   8   8   STA $01           ; Mark primary state 4 for the next dispatch.
02:F6A9   8   8   RTS
```

### 02:F6AE

Respond to the current owner action while attached.

```asm
; Source    M   X   Instruction       Interpretation
02:F6AE   8   8   JSL $02D636       ; Submit before changing the low integer Y byte.
02:F6B2   8   8   REP #$30
02:F6B4  16  16   LDA $0B
02:F6B6  16  16   AND #$00FF
02:F6B9  16  16   ASL A
02:F6BA  16  16   TAX
02:F6BB  16  16   LDA $7FCD90,X     ; Resolve the same owner word a second time.
02:F6BF  16  16   TAX
02:F6C0  16  16   SEP #$20
02:F6C2   8  16   LDA $0002,X       ; Read body action +$02.
02:F6C5   8  16   SEP #$10
02:F6C7   8   8   BEQ $02:F6D1      ; Action 0 leaves the piece hanging.
02:F6C9   8   8   CMP #$02
02:F6CB   8   8   BEQ $02:F6D2      ; Action 2 toggles Y.
02:F6CD   8   8   LDA #$02
02:F6CF   8   8   STA $02           ; Any other action switches to free flight without consuming a motion call yet.
02:F6D1   8   8   RTS
```

### 02:F6D2

Shake a ceiling piece.

```asm
; Source    M   X   Instruction       Interpretation
02:F6D2   8   8   LDA $08
02:F6D4   8   8   EOR #$02          ; Toggle bit 1 of the low integer byte. There is no explicit final restore in this branch.
02:F6D6   8   8   STA $08
02:F6D8   8   8   RTS
```

### 02:F6D9

Test the decremented free-flight count.

```asm
; Source    M   X   Instruction       Interpretation
02:F6D9   8   8   DEC $03           ; Count down from 30 before movement.
02:F6DB   8   8   BNE $02:F6E2      ; Positive remainders 29 through 1 take the movement path.
02:F6DD   8   8   LDA #$04
02:F6DF   8   8   STA $01           ; Zero schedules release without a final movement.
02:F6E1   8   8   RTS
```

### 02:F6E2

Integrate on all 29 positive counts.

```asm
; Source    M   X   Instruction       Interpretation
02:F6E2   8   8   LDA $03
02:F6E4   8   8   AND #$01
02:F6E6   8   8   BNE $02:F6EC      ; Odd counts skip submission but still integrate.
02:F6E8   8   8   JSL $02D636       ; Fourteen even positive counts reach this call if the piece survives.
02:F6EC   8   8   JSL $02D7C2       ; With uninterrupted motion from rest the sum of the first 29 speeds gives 108.75 pixels downward and signed horizontal displacements of -13.59375, 13.59375, -27.1875 and 27.1875 pixels.
02:F6F0   8   8   RTS
```

### 02:F6F1

Release the small slot.

```asm
; Source    M   X   Instruction       Interpretation
02:F6F1   8   8   JSL $02D928       ; Run the common removal helper.
02:F6F5   8   8   RTS
```

## Sources

- `docs/enemies/native/review/X3-IwanDeVoux.md`
- `docs/enemies/native/review/X3-IceDeVoux.md`
- `EnemyExtractor/RomImage.cs`
- `XSharp.Enemies.X3/Roster.cs`
- `XSharp.Enemies.X3/Enemies/Functional/IwanDeVoux.cs`
- `XSharp.Enemies.X3/Enemies/Functional/DeVoux.cs`
- `XSharp.Enemies.X3/Enemies/Functional/DeVouxEffect.cs`
- `XSharp.Tests/X3IwanDeVouxReviewTests.cs`
- `XSharp.Tests/X3DeVouxEffectTests.cs`
- `XSharp.LevelSandbox/Assets/Levels/X3/07.xlevel`
- `docs/parity/native-code/x3/x3-frost-shield.md`

## Open questions

- Static evidence and the packaged events/native.json records establish candidate placements. They do not establish simultaneous activation, live slot reuse, original animation timing or scene parity. Only the X3/07 Iwan records are analyzed as placements here.
- DeVouxEffect.Hang retains an actor reference and stops after the first failed allocation. The ROM makes four independent calls, writes the group word only after success, and later looks up that word again. No duplicate group occurs among the three hanging records in X3/07. Reusing one group before old pieces expire could change which actor they follow.
- The ROM restores only the low integer Y byte after shaking. DeVoux restores the saved full Y coordinate. With no other coordinate writes those operations agree. The ROM distance calculation uses a wrapped 16-bit difference while the managed test uses an absolute difference of floored integers.
- On first spike contact this branch writes the action and timer without an explicit velocity clear. DeVoux.AdvanceBall clears velocity. Prior collision helpers may already change it. No effective motion discrepancy is established.
- The table reads at $C309 and $E28E assume the existing enemy data bank $06 or its mirror. The full scheduler, shell receiver, regeneration and later spike release are separate from the position and effect paths reviewed here.
