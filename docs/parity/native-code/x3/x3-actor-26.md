# X3 — Type 3 $26 vertical lift and its linked $1E motor

X3 USA selects the vertical lift at $80:FA7B via $80:FBC5. The five recorded events agree with BaseEngine.AddVerticalLift and X3VerticalLiftControl. Stage $01 event 58 uses argument $03 at (3472,1992). Stage $05 events 26, 30, 46 and 61 use $02 at (1224,1464), $84 at (1224,2736), $01 at (1480,1944) and $00 at (1736,2745). Event indexes and coordinates are decimal. In route order 0 through 4 the signed words at $06:C1DC give home minus target Y of 640, 624, 656, 528 and -280 pixels. The first four lifts rise initially. Route $84 descends once if the progress checks pass. Boarding chooses the direction and requests one optional motor. Later updates move at 240/256 pixel per tick, test integer Y before integrating and retain overshoot. Two static differences from VerticalLift.AdvanceDeck deserve traces. The restricted lift can decrement an already zero timer at the bottom. The native descent also writes both passenger positions when either top contact qualifies.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Lift direct page | +$01 | 1 | Primary byte offset into six words in bank $07. The ordinary path goes 0 to 2 to 4. Modes 6 and 8 rejoin 2. Mode $0A delegates. | `07:E3DE`, `07:E3FA`, `07:E441`, `07:E447`, `07:E462` |
| Lift direct page | +$02 | 1 | Active action offset. Zero rises, 2 descends and 4 waits. Also seeds the motor selector. | `07:E3FE`, `07:E45A`, `07:E4BF`, `07:E4D3`, `07:E575`, `07:E603`, `07:E630` |
| Lift direct page | +$04 | 3 | X in units of 1/256 pixel. The low fractional byte is omitted from the previous-coordinate and child copies. | `80:DD12`, `07:E63B`, `04:C082` |
| Lift direct page | +$07 | 3 | Y in units of 1/256 pixel. The 16-bit endpoint tests read only the integer portion at +$08. | `07:E41B`, `07:E505`, `07:E59A`, `07:E5B4`, `04:C08E` |
| Lift direct page | +$0A | 1 | Type 3 ID $26. ID times two selects a bank $80 word. The shared initializer uses ID minus one for its five-byte record. | `80:DD20`, `07:E3F0` |
| Lift direct page | +$0B | 1 | Event argument. Bits 0 to 6 select a signed word at $06:C1DC. Bit 7 reverses the first trip. The low value 4 also gates boarding. | `07:E427`, `07:E493`, `07:E4F8`, `07:E57E`, `07:E58F`, `07:E5F3` |
| Lift direct page | +$0C | 2 | Optional low address of the event marker in $7E, consumed by the lift release service. | `07:E47A` |
| Lift direct page | +$1A | 2 | Signed X speed in 1/256 pixel units, cleared on initialization. | `07:E404`, `07:E53E` |
| Lift direct page | +$1C | 2 | Signed speed subtracted from Y. The start writes +$00F0 for rising, -$00F0 for descending. Waiting bypasses integration. | `07:E402`, `07:E4C6`, `07:E4DD`, `07:E53E`, `07:E5B4` |
| Lift direct page | +$20 | 2 | Collision descriptor address in bank $06. $C1D2 on stage 1, otherwise $C1C8. Each pair consists of two five-byte records. | `07:E411`, `07:E416`, `07:E419` |
| Lift direct page | +$22 | 2 | Integer X saved by normal dispatch, used in both passenger delta calculations. | `80:DD14`, `04:C085`, `04:C0C3` |
| Lift direct page | +$24 | 2 | Integer Y saved by normal dispatch, used to transfer motion without subpixel drift. | `80:DD18`, `04:C091`, `04:C0CF` |
| Lift direct page | +$2C | 1 | Contact byte seeded with $80. Bit 0 indicates a top contact. Only the waiting path explicitly removes this bit between probes. | `07:E481`, `07:E48D`, `07:E4B5`, `07:E51E`, `07:E5B8` |
| Lift direct page | +$35 | 1 | Nonzero selects downward departure. Set when initialized with bit 7 or at the upper stop. Clear after descent. Route 4 cannot leave again while clear. | `07:E42B`, `07:E436`, `07:E49B`, `07:E4CD`, `07:E567`, `07:E5ED` |
| Lift direct page | +$36 | 1 | Byte delay initialized to zero and set to $90 at both endpoints. The route 4 lower stop can decrement through zero. | `07:E425`, `07:E4B1`, `07:E4F5`, `07:E56B`, `07:E5F1` |
| Lift direct page | +$37 | 2 | Home integer Y copied at spawn and retained for all endpoint comparisons. | `07:E41D`, `07:E502`, `07:E516`, `07:E587`, `07:E597` |
| Lift direct page | +$39 | 1 | First probe flags. Holds the player result while waiting and the armor result during motion and on both stop ticks. | `07:E489`, `07:E4BA`, `07:E526`, `07:E54D`, `07:E5AE`, `07:E5BD`, `07:E5D5` |
| Lift direct page | +$3E | 2 | Child slot address. Endpoints clear the word. Offscreen retirement clears the low byte, which is sufficient for both child liveness checks. | `07:E649`, `07:E579`, `07:E607`, `07:E478`, `02:F747`, `02:F76C`, `02:F790` |
| WRAM | $1FBC | 1 | First of eight acquisition bytes at stride 2 through $1FCA. Only bit 6 of each is counted. | `07:E650`, `07:E652`, `07:E657`, `07:E65A` |
| WRAM | $1FD8 | 1 | Either Vile outcome flag (bits 4 and 5) blocks route 4. With both clear the acquisition count still has to be 2 through 7. | `07:E4AA`, `07:E4AD`, `07:E4AF` |
| Motor direct page | +$01 | 1 | Primary byte offset 0 for initialization, 2 for running, 4 for release. | `02:F730`, `02:F750`, `02:F785` |
| Motor direct page | +$02 | 1 | Action offset 0 follows the owner and 2 uses independent upward movement. | `02:F752`, `02:F77B`, `02:F7BA` |
| Motor direct page | +$0A | 1 | Effect ID $1E. The motor uses a different word table from the deck. | `07:E619`, `80:DB17`, `80:DB1B` |
| Motor direct page | +$1B | 2 | Initial 16-bit deck direct page address. It overlaps the future speed fields, so the motor copies it to +$1E before using those fields. | `07:E646`, `02:F740`, `02:F75C`, `02:F7B2`, `02:F7B4` |
| Motor direct page | +$1E | 2 | Initially a one-byte sequence selector 4 or 5. After setup the same space holds the full owner pointer. | `07:E636`, `02:F754`, `02:F75E`, `02:F765`, `02:F78E` |
| Player slot | +$08 | 2 | Integer Y at $09E0. The transfer writes this word regardless of which top bit admitted the pair of calls. | `07:E5C2`, `04:C094`, `04:C097` |
| Vehicle slot | +$08 | 2 | Integer Y at $0CD0. The transfer writes before changing D for the vehicle service. | `07:E5C6`, `04:C0D2`, `04:C0D5`, `04:C0DD` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:FA7B` | `C5 FB` | `80` | `80:FBC5` | `80:DD24` | Type 3 entry $26 at $FA2F + 2 * $26 in program bank $80. |
| `80:FBC6` | `DE E3 07` | encoded | `07:E3DE` | `80:FBC5` | The full three-byte bridge operand selects the vertical lift. |
| `07:E3E4` | `F0 E3` | `07` | `07:E3F0` | `07:E3E0` | Deck mode $00 initialize. Byte displacement in a six-word near table. |
| `07:E3E6` | `50 E4` | `07` | `07:E450` | `07:E3E0` | Deck mode $02 active. Byte displacement in a six-word near table. |
| `07:E3E8` | `74 E4` | `07` | `07:E474` | `07:E3E0` | Deck mode $04 release. Byte displacement in a six-word near table. |
| `07:E3EA` | `3F E4` | `07` | `07:E43F` | `07:E3E0` | Deck mode $06 restore active. Byte displacement in a six-word near table. |
| `07:E3EC` | `45 E4` | `07` | `07:E445` | `07:E3E0` | Deck mode $08 restore active. Byte displacement in a six-word near table. |
| `07:E3EE` | `4B E4` | `07` | `07:E44B` | `07:E3E0` | Deck mode $0A shared actor service. Byte displacement in a six-word near table. |
| `07:E46E` | `F8 E4` | `07` | `07:E4F8` | `07:E45C` | Deck action $00 rise. Three word entries in bank $07. |
| `07:E470` | `7E E5` | `07` | `07:E57E` | `07:E45C` | Deck action $02 descend. Three word entries in bank $07. |
| `07:E472` | `7F E4` | `07` | `07:E47F` | `07:E45C` | Deck action $04 wait. Three word entries in bank $07. |
| `07:E3F1` | `5C E1 02` | encoded | `02:E15C` | `07:E3F0` | Initialize the type 3 object record. |
| `07:E430` | `67 B9 04` | encoded | `04:B967` | `07:E42F` | Set the initial deck selector. |
| `07:E44C` | `F6 DD 02` | encoded | `02:DDF6` | `07:E44B` | Common actor handler for primary mode $0A. |
| `07:E451` | `36 D6 02` | encoded | `02:D636` | `07:E450` | Update visibility for the relative window [-32,288) by [-32,256). |
| `07:E455` | `8A D5 02` | encoded | `02:D58A` | `07:E454` | Compute the separate retirement window and return carry. |
| `07:E47B` | `17 D9 02` | encoded | `02:D917` | `07:E47A` | Clear an optional event marker before releasing the deck. |
| `07:E484` | `AE BF 04` | encoded | `04:BFAE` | `07:E483` | Probe player contact while waiting. |
| `07:E490` | `72 BF 04` | encoded | `04:BF72` | `07:E48F` | Probe the fixed vehicle slot while waiting. |
| `07:E4A0` | `4E E6` | `07` | `07:E64E` | `07:E49F` | Count acquired weapon flags, returning A in 0 through 8. |
| `07:E4EA` | `0C E6` | `07` | `07:E60C` | `07:E4E9` | Reserve one motor on a successful departure. |
| `07:E53F` | `8E D7 02` | encoded | `02:D78E` | `07:E53E` | Integrate upward movement after transfers. |
| `07:E5B5` | `8E D7 02` | encoded | `02:D78E` | `07:E5B4` | Integrate downward movement before transfers. |
| `07:E5C3` | `7F C0 04` | encoded | `04:C07F` | `07:E5C2` | Apply the deck delta to the player. |
| `07:E5C7` | `BD C0 04` | encoded | `04:C0BD` | `07:E5C6` | Apply the deck delta to the vehicle. |
| `07:E60F` | `59 D8 02` | encoded | `02:D859` | `07:E60E` | Search the small effect pool with X16. |
| `04:C0DE` | `F7 C0 04` | encoded | `04:C0F7` | `04:C0DD` | Process the vehicle with D set to $0CC8. |
| `80:F563` | `40 F6` | `80` | `80:F640` | `80:DB1B` | Effect $1E at $F527 + 2 * $1E. Word in program bank $80. |
| `80:F641` | `30 F7 02` | encoded | `02:F730` | `80:F640` | Three-byte JSL operand selects the motor controller. |
| `02:F736` | `3C F7` | `02` | `02:F73C` | `02:F732` | Motor mode $00 initialize in the three-word table. |
| `02:F738` | `63 F7` | `02` | `02:F763` | `02:F732` | Motor mode $02 run in the three-word table. |
| `02:F73A` | `C2 F7` | `02` | `02:F7C2` | `02:F732` | Motor mode $04 release in the three-word table. |
| `02:F788` | `8C F7` | `02` | `02:F78C` | `02:F77D` | Motor action $00 follow the owner in the two-word table. |
| `02:F78A` | `BD F7` | `02` | `02:F7BD` | `02:F77D` | Motor action $02 integrate independently in the two-word table. |
| `02:F778` | `4A B9 04` | encoded | `04:B94A` | `02:F777` | Advance the child sequence before its action. |
| `02:F7C3` | `28 D9 02` | encoded | `02:D928` | `02:F7C2` | Direct long call to release without an event marker. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DD10

Save integer positions on normal type 3 dispatch, then index the bank $80 word table with byte registers.

```asm
; Source    M   X   Instruction       Interpretation
80:DD10   8   8   REP #$20          ; D selects the current $40-byte actor. Widen A for two coordinate copies.
80:DD12  16   8   LDA $05
80:DD14  16   8   STA $22           ; Old integer X for the passenger helpers.
80:DD16  16   8   LDA $08
80:DD18  16   8   STA $24           ; Old integer Y for the passenger helpers.
80:DD1A  16   8   SEP #$20          ; Return to M8. The alternate header path can join here with X8.
80:DD1C   8   8   LDA #$80
80:DD1E   8   8   TRB $0E           ; Clear bit 7 before invoking the object.
80:DD20   8   8   LDA $0A
80:DD22   8   8   ASL A             ; ID $26 becomes byte displacement $4C.
80:DD23   8   8   TAX
80:DD24   8   8   JMP ($FA2F,X)     ; The word at $80:FA7B selects the same-bank bridge.
```

### 80:FBC5

Enter the lift in bank $07 and return through the bank $80 dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
80:FBC5   8   8   JSL $07E3DE       ; JSL carries the bank explicitly. D still points at the deck.
80:FBC9   8   8   RTS               ; The deck returns with RTL. This RTS unwinds the earlier near call.
```

### 07:E3DE

Dispatch by the primary mode with M8 and X8 from the type 3 caller.

```asm
; Source    M   X   Instruction       Interpretation
07:E3DE   8   8   LDX $01           ; The mode is already an even byte displacement.
07:E3E0   8   8   JSR ($E3E4,X)     ; Six bank $07 words precede the first routine. No additional shift.
07:E3E3   8   8   RTL               ; Return across the bridge.
```

### 07:E3F0

Initialize a waiting deck and select the narrow contact box only on stage $01.

```asm
; Source    M   X   Instruction       Interpretation
07:E3F0   8   8   JSL $02E15C       ; Shared setup uses 5 * (ID - 1) at DB $06, here $06:E347. It writes +$26 through +$28 as 1, 1, 0 and leaves M8/X8.
07:E3F4   8   8   LDA #$06
07:E3F6   8   8   STA $12           ; Set local priority to 6.
07:E3F8   8   8   LDA #$02
07:E3FA   8   8   STA $01           ; Select the active mode.
07:E3FC   8   8   LDA #$04
07:E3FE   8   8   STA $02           ; Start in the waiting action.
07:E400   8   8   REP #$20          ; Widen A for both velocity words and the collision pointer.
07:E402  16   8   STZ $1C           ; Set native vertical speed to zero.
07:E404  16   8   STZ $1A           ; No horizontal drive.
07:E406  16   8   LDA $1FAE
07:E409  16   8   AND #$00FF        ; Only the low byte of the current level participates.
07:E40C  16   8   CMP #$0001
07:E40F  16   8   BNE $07:E416      ; Other stages take the wide descriptor.
07:E411  16   8   LDA #$C1D2        ; Both five-byte records at $06:C1D2 have half-extents 18 by 8.
07:E414  16   8   BRA $07:E419      ; Join the common pointer store with M16.
```

### 07:E416

Install the collision pointer and home Y, then choose the initial direction from the event argument.

```asm
; Source    M   X   Instruction       Interpretation
07:E416  16   8   LDA #$C1C8        ; Both records at $06:C1C8 have half-extents 32 by 8.
07:E419  16   8   STA $20           ; Store a 16-bit address in the collision data bank $06.
07:E41B  16   8   LDA $08
07:E41D  16   8   STA $37           ; Remember the spawn integer Y without its fractional byte.
07:E41F  16   8   SEP #$20          ; Restore byte operations.
07:E421   8   8   STZ $1F
07:E423   8   8   STZ $1E
07:E425   8   8   STZ $36           ; Boarding can start without an initial pause.
07:E427   8   8   LDA $0B
07:E429   8   8   BMI $07:E434      ; A negative argument selects the downward first trip.
07:E42B   8   8   STZ $35           ; Clear the departure flag for an initial rise.
07:E42D   8   8   LDA #$00
07:E42F   8   8   JSL $04B967       ; Select idle state 0. The selector service restores P.
07:E433   8   8   RTS
```

### 07:E434

Set up the initially descending variant.

```asm
; Source    M   X   Instruction       Interpretation
07:E434   8   8   LDA #$01
07:E436   8   8   STA $35           ; Set the downward departure flag for $84.
07:E438   8   8   LDA #$01
07:E43A   8   8   JSL $04B967       ; Use idle selector 1.
07:E43E   8   8   RTS
```

### 07:E43F

Recover from primary mode $06.

```asm
; Source    M   X   Instruction       Interpretation
07:E43F   8   8   LDA #$02          ; Restore primary mode 2.
07:E441   8   8   STA $01
07:E443   8   8   BRA $07:E450      ; Run the active phase immediately.
```

### 07:E445

Recover from primary mode $08.

```asm
; Source    M   X   Instruction       Interpretation
07:E445   8   8   LDA #$02          ; Restore primary mode 2.
07:E447   8   8   STA $01
07:E449   8   8   BRA $07:E450      ; Run the same active handler on this update.
```

### 07:E44B

Forward primary mode $0A to the common actor service.

```asm
; Source    M   X   Instruction       Interpretation
07:E44B   8   8   JSL $02DDF6       ; The shared damage handler writes zero to $7F:CFE0 before joining $02:DE04. Its common return restores M8/X8. There is no local follow-up except RTS.
07:E44F   8   8   RTS
```

### 07:E450

Check the camera windows before dispatching an active deck.

```asm
; Source    M   X   Instruction       Interpretation
07:E450   8   8   JSL $02D636       ; Refresh the tighter visibility test in the shared service.
07:E454   8   8   JSL $02D58A       ; Carry indicates outside the larger active window, relative X in [-64,320) and Y in [-64,288) for an inside result.
07:E458   8   8   BCS $07:E460      ; An outside result skips contact and motion.
07:E45A   8   8   LDX $02           ; The action is already a byte offset.
07:E45C   8   8   JSR ($E46E,X)     ; Use the three words at $07:E46E. Skip their bytes when decoding.
07:E45F   8   8   RTS
```

### 07:E460

Schedule release without freeing the slot this tick.

```asm
; Source    M   X   Instruction       Interpretation
07:E460   8   8   LDA #$04          ; Use value 4 for both dispatch fields.
07:E462   8   8   STA $01           ; Primary mode 4 will release on the next dispatch.
07:E464   8   8   STA $02           ; Replace the old action as well.
07:E466   8   8   RTS
```

### 07:E474

Retire the deck and signal the motor before rearming its event.

```asm
; Source    M   X   Instruction       Interpretation
07:E474   8   8   LDA $02
07:E476   8   8   BNE $07:E478      ; Zero displacement. Both outcomes continue at the same store.
07:E478   8   8   STZ $3E           ; M8 clears only the low byte of the link. That suffices for the motor tests.
07:E47A   8   8   JSL $02D917       ; A nonzero +$0C points to a marker cleared in bank $7E. Common release clears three words at +$00, +$02 and +$0E and returns M8/X16.
```

### 07:E47E

Return from event release with 16-bit indexes.

```asm
; Source    M   X   Instruction       Interpretation
07:E47E   8  16   RTS               ; No further indexing before the controller RTL.
```

### 07:E47F

Probe the player first on a stationary deck.

```asm
; Source    M   X   Instruction       Interpretation
07:E47F   8   8   LDA #$80
07:E481   8   8   STA $2C           ; Begin with $80 and no top bit.
07:E483   8   8   JSL $04BFAE       ; $04:BFAE skips for $0CD3 bit 6, nonzero $0A3C or zero low seven HP bits at $09FF. Otherwise it probes $09D8 and restores P.
07:E487   8   8   LDA $2C
07:E489   8   8   STA $39           ; Save the player result before the second probe.
07:E48B   8   8   LDA #$01
07:E48D   8   8   TRB $2C           ; Clear only bit zero in the live byte for the vehicle.
07:E48F   8   8   JSL $04BF72       ; $04:BF72 requires a live $0CC8 slot with HP at $0CEF. It temporarily adds five to that slot's box pointer at $0CE8 and restores it and P.
```

### 07:E493

Apply the one-way route and progress checks ahead of the timer.

```asm
; Source    M   X   Instruction       Interpretation
07:E493   8   8   LDA $0B
07:E495   8   8   AND #$7F          ; Mask out the initial direction bit.
07:E497   8   8   CMP #$04
07:E499   8   8   BNE $07:E4B1      ; Routes 0 through 3 bypass all progress checks.
07:E49B   8   8   LDA $35
07:E49D   8   8   BEQ $07:E4F5      ; Route 4 with the direction flag clear goes straight to DEC, even at timer zero.
07:E49F   8   8   JSR $E64E         ; Count bit 6 across the eight acquisition bytes.
07:E4A2   8   8   CMP #$02
07:E4A4   8   8   BMI $07:E4F7      ; A count of 0 or 1 returns without decrementing.
07:E4A6   8   8   CMP #$08
07:E4A8   8   8   BEQ $07:E4F7      ; All eight acquired also bypass the timer and departure.
07:E4AA   8   8   LDA $1FD8
07:E4AD   8   8   BIT #$30          ; Test the Vile outcome flags together.
07:E4AF   8   8   BNE $07:E4F7      ; Either flag blocks this downward departure without consuming a delay tick.
```

### 07:E4B1

Require zero delay and top contact to depart.

```asm
; Source    M   X   Instruction       Interpretation
07:E4B1   8   8   LDA $36
07:E4B3   8   8   BNE $07:E4F5      ; Consume one nonzero delay tick and return.
07:E4B5   8   8   LDA $2C
07:E4B7   8   8   LSR A
07:E4B8   8   8   BCS $07:E4BF      ; An armor top contact suffices.
07:E4BA   8   8   LDA $39
07:E4BC   8   8   LSR A
07:E4BD   8   8   BCC $07:E4EC      ; When the saved player top bit is also clear, skip starting but still call both transfer helpers.
```

### 07:E4BF

Select motion, request one motor and transfer the current integer delta.

```asm
; Source    M   X   Instruction       Interpretation
07:E4BF   8   8   STZ $02           ; Default to action 0, rising.
07:E4C1   8   8   REP #$20
07:E4C3  16   8   LDA #$00F0
07:E4C6  16   8   STA $1C           ; Set native vertical velocity to +$00F0. The integrator subtracts it from Y.
07:E4C8  16   8   SEP #$20
07:E4CA   8   8   LDA #$02
07:E4CC   8   8   XBA               ; Preserve the rising selector in the hidden accumulator byte.
07:E4CD   8   8   LDA $35
07:E4CF   8   8   BEQ $07:E4E4      ; Direction zero skips the negation.
07:E4D1   8   8   LDA #$02
07:E4D3   8   8   STA $02           ; Use action 2 on descent.
07:E4D5   8   8   REP #$20
07:E4D7  16   8   LDA $1C
07:E4D9  16   8   EOR #$FFFF
07:E4DC  16   8   INC A
07:E4DD  16   8   STA $1C           ; Store -$00F0 after a 16-bit two's complement.
07:E4DF  16   8   SEP #$20
07:E4E1   8   8   LDA #$03
07:E4E3   8   8   XBA               ; Stash selector 3 on the descending path.
07:E4E4   8   8   XBA               ; Recover 2 or 3 in the low byte.
07:E4E5   8   8   JSL $04B967       ; Change the deck selector before requesting the child.
07:E4E9   8   8   JSR $E60C         ; Allocation failure leaves motion armed. This path has no retry loop.
07:E4EC   8   8   JSL $04C07F       ; Apply integer displacement to the player. There is no integration on the start tick.
07:E4F0   8   8   JSL $04C0BD       ; Apply it to the vehicle and run its follow-up even if the displacement is zero.
07:E4F4   8   8   RTS
```

### 07:E4F5

Consume a byte of delay, or return directly at $E4F7.

```asm
; Source    M   X   Instruction       Interpretation
07:E4F5   8   8   DEC $36           ; Decrement modulo 256. The route 4 bottom path repeatedly takes this branch without a zero test.
07:E4F7   8   8   RTS               ; Entry here leaves the timer unchanged.
```

### 07:E4F8

Check an ordinary rising trip against its signed travel word.

```asm
; Source    M   X   Instruction       Interpretation
07:E4F8   8   8   LDA $0B
07:E4FA   8   8   BMI $07:E511      ; An initially descending argument instead tests a return past home.
07:E4FC   8   8   AND #$7F
07:E4FE   8   8   ASL A             ; Multiply the lower seven bits by two for the word displacement.
07:E4FF   8   8   TAX
07:E500   8   8   REP #$20
07:E502  16   8   LDA $37
07:E504  16   8   SEC
07:E505  16   8   SBC $08           ; Compute home minus current integer Y.
07:E507  16   8   SEC
07:E508  16   8   SBC $C1DC,X       ; With DB $06 subtract the route word independently of the preceding borrow.
07:E50B  16   8   SEP #$20
07:E50D   8   8   BPL $07:E543      ; N clear means Y at or above the target for the recorded ranges. The stop retains both integer and fractional overshoot.
07:E50F   8   8   BRA $07:E51C      ; Join the rising contact path with M8/X8.
```

### 07:E511

Probe occupants and transfer displacement before integrating the rise.

```asm
; Source    M   X   Instruction       Interpretation
07:E511   8   8   REP #$20
07:E513  16   8   LDA $08
07:E515  16   8   SEC
07:E516  16   8   SBC $37
07:E518  16   8   SEP #$20
07:E51A   8   8   BMI $07:E543      ; For a reversed route the return would require integer Y strictly less than home.
07:E51C   8   8   LDA #$80
07:E51E   8   8   STA $2C           ; Start a fresh contact byte.
07:E520   8   8   JSL $04BF72       ; Moving decks probe the vehicle first.
07:E524   8   8   LDA $2C
07:E526   8   8   STA $39           ; Save its flags. There is no equivalent of the waiting path's TRB here.
07:E528   8   8   JSL $04BFAE       ; Run the player probe next.
07:E52C   8   8   LDA $2C
07:E52E   8   8   LSR A
07:E52F   8   8   BCS $07:E536      ; A live top bit selects the pair of transfer calls.
07:E531   8   8   LDA $39
07:E533   8   8   LSR A
07:E534   8   8   BCC $07:E53E      ; If neither top bit qualifies, integrate immediately.
07:E536   8   8   JSL $04C07F       ; Transfer to player before moving. A normal type 3 position snapshot usually yields zero here.
07:E53A   8   8   JSL $04C0BD       ; Transfer to the vehicle as well.
07:E53E   8   8   JSL $02D78E       ; $02:D78E adds VX and subtracts VY from the 24-bit positions. It restores P.
07:E542   8   8   RTS
```

### 07:E543

Handle the upper endpoint without another integration or position clamp.

```asm
; Source    M   X   Instruction       Interpretation
07:E543   8   8   LDA #$80
07:E545   8   8   STA $2C
07:E547   8   8   JSL $04BF72       ; Vehicle probe still runs on the stop tick.
07:E54B   8   8   LDA $2C
07:E54D   8   8   STA $39           ; Retain its contact result.
07:E54F   8   8   JSL $04BFAE       ; Player probe runs second.
07:E553   8   8   LDA $2C
07:E555   8   8   LSR A
07:E556   8   8   BCS $07:E55D      ; Use the same pair of transfers if a top bit is set.
07:E558   8   8   LDA $39
07:E55A   8   8   LSR A
07:E55B   8   8   BCC $07:E565      ; Otherwise skip directly to reversal.
07:E55D   8   8   JSL $04C07F       ; Apply the integer delta to the player.
07:E561   8   8   JSL $04C0BD       ; Apply the same delta to the vehicle.
07:E565   8   8   LDA #$01
07:E567   8   8   STA $35           ; Next departure goes down.
07:E569   8   8   LDA #$90
07:E56B   8   8   STA $36           ; Load $90 waiting updates.
07:E56D   8   8   LDA #$01
07:E56F   8   8   JSL $04B967       ; Select idle state 1.
07:E573   8   8   LDA #$04
07:E575   8   8   STA $02           ; Enter action 4.
07:E577   8   8   REP #$20
07:E579  16   8   STZ $3E           ; Clear the entire motor link with M16. No write here zeroes +$1C.
07:E57B  16   8   SEP #$20
07:E57D   8   8   RTS
```

### 07:E57E

Check the downward return to the original home.

```asm
; Source    M   X   Instruction       Interpretation
07:E57E   8   8   LDA $0B
07:E580   8   8   BMI $07:E58F      ; Argument bit 7 selects the outbound descending trip instead.
07:E582   8   8   REP #$20
07:E584  16   8   LDA $08
07:E586  16   8   SEC
07:E587  16   8   SBC $37           ; Subtract home from integer Y.
07:E589  16   8   SEP #$20
07:E58B   8   8   BPL $07:E5CB      ; N clear stops at or below home in screen coordinates.
07:E58D   8   8   BRA $07:E5A4      ; Otherwise continue into the common descending path.
```

### 07:E58F

Check the outbound descending trip and transfer the integer displacement after integration.

```asm
; Source    M   X   Instruction       Interpretation
07:E58F   8   8   LDA $0B
07:E591   8   8   AND #$7F
07:E593   8   8   ASL A             ; Index the same signed table as the rising path.
07:E594   8   8   TAX
07:E595   8   8   REP #$20
07:E597  16   8   LDA $37
07:E599  16   8   SEC
07:E59A  16   8   SBC $08           ; Form home minus current Y.
07:E59C  16   8   SEC
07:E59D  16   8   SBC $C1DC,X       ; Subtract the signed route word. For $84 this adds 280.
07:E5A0  16   8   SEP #$20
07:E5A2   8   8   BMI $07:E5CB      ; Stop only when integer Y exceeds home + 280. Equality moves once more.
07:E5A4   8   8   LDA #$80
07:E5A6   8   8   STA $2C           ; Reset the contact byte.
07:E5A8   8   8   JSL $04BF72       ; Probe armor before moving.
07:E5AC   8   8   LDA $2C
07:E5AE   8   8   STA $39           ; Retain the armor contact flags.
07:E5B0   8   8   JSL $04BFAE       ; Probe the player before moving.
07:E5B4   8   8   JSL $02D78E       ; Integrate first on descent, preserving the previous integer Y at +$24.
07:E5B8   8   8   LDA $2C
07:E5BA   8   8   LSR A
07:E5BB   8   8   BCS $07:E5C2      ; The live top bit selects both transfers.
07:E5BD   8   8   LDA $39
07:E5BF   8   8   LSR A
07:E5C0   8   8   BCC $07:E5CA      ; Only skip the pair when the saved bit is clear too.
07:E5C2   8   8   JSL $04C07F       ; The player's integer coordinates receive the deck delta even if armor alone supplied the bit.
07:E5C6   8   8   JSL $04C0BD       ; The vehicle receives the same delta. No independent contact gate intervenes.
07:E5CA   8   8   RTS
```

### 07:E5CB

Handle the lower endpoint with another pair of probes and no integration.

```asm
; Source    M   X   Instruction       Interpretation
07:E5CB   8   8   LDA #$80
07:E5CD   8   8   STA $2C
07:E5CF   8   8   JSL $04BF72       ; Run the vehicle probe.
07:E5D3   8   8   LDA $2C
07:E5D5   8   8   STA $39           ; Save the first result.
07:E5D7   8   8   JSL $04BFAE       ; Run the player probe.
07:E5DB   8   8   LDA $2C
07:E5DD   8   8   LSR A
07:E5DE   8   8   BCS $07:E5E5      ; If supported, enter both transfers.
07:E5E0   8   8   LDA $39
07:E5E2   8   8   LSR A
07:E5E3   8   8   BCC $07:E5ED      ; Otherwise proceed to the direction change.
07:E5E5   8   8   JSL $04C07F       ; Transfer to the player.
07:E5E9   8   8   JSL $04C0BD       ; Transfer to the vehicle.
07:E5ED   8   8   STZ $35           ; Clear the departure flag. For route 4 this permanently selects the timer-only path while this deck remains active.
07:E5EF   8   8   LDA #$90
07:E5F1   8   8   STA $36           ; Store $90, including on the restricted route.
07:E5F3   8   8   LDA $0B
07:E5F5   8   8   BMI $07:E5FB      ; Preserve idle selector 1 for an initially descending argument.
07:E5F7   8   8   LDA #$00
07:E5F9   8   8   BRA $07:E5FD      ; Ordinary return to home uses selector 0.
```

### 07:E5FB

Finish lower-end waiting setup and unlink the child.

```asm
; Source    M   X   Instruction       Interpretation
07:E5FB   8   8   LDA #$01          ; Load selector 1 for $84.
07:E5FD   8   8   JSL $04B967       ; Apply the idle selector common to both paths.
07:E601   8   8   LDA #$04
07:E603   8   8   STA $02           ; Wait for another eligible contact.
07:E605   8   8   REP #$20
07:E607  16   8   STZ $3E           ; M16 clears both link bytes. The position and previous velocity survive.
07:E609  16   8   SEP #$20
07:E60B   8   8   RTS
```

### 07:E60C

Reserve an optional $20-byte motor in the small effect pool.

```asm
; Source    M   X   Instruction       Interpretation
07:E60C   8   8   REP #$10          ; Widen indexes to hold a full slot address.
07:E60E   8  16   JSL $02D859       ; $02:D859 searches for a zero header word from $1818 to below $1D18 in steps of $20. Zero flag set returns the slot in X with M8/X16.
07:E612   8  16   BNE $07:E64B      ; On exhaustion normalize widths and return directly.
07:E614   8  16   INC $0000,X       ; Activate the free slot by incrementing its header.
07:E617   8  16   LDA #$1E
07:E619   8  16   STA $000A,X       ; Child ID $1E indexes the small effect table.
07:E61C   8  16   LDA $18
07:E61E   8  16   STA $0018,X       ; Copy +$18.
07:E621   8  16   LDA $11
07:E623   8  16   STA $0011,X       ; Copy +$11.
07:E626   8  16   LDA $16
07:E628   8  16   STA $0016,X       ; Copy +$16.
07:E62B   8  16   LDA #$04
07:E62D   8  16   STA $0012,X       ; Use child priority 4.
07:E630   8  16   LDA $02
07:E632   8  16   LSR A             ; Convert motion action 0 or 2 to 0 or 1.
07:E633   8  16   CLC
07:E634   8  16   ADC #$04
07:E636   8  16   STA $001E,X       ; Temporary child selector 4 or 5.
07:E639   8  16   REP #$20
07:E63B  16  16   LDA $05
07:E63D  16  16   STA $0005,X       ; Copy only integer X.
07:E640  16  16   LDA $08
07:E642  16  16   STA $0008,X       ; Copy only integer Y.
07:E645  16  16   TDC               ; Read the deck's direct page into the 16-bit accumulator.
07:E646  16  16   STA $001B,X       ; Child +$1B receives the owner address.
07:E649  16  16   STX $3E           ; Deck +$3E receives the 16-bit child address.
07:E64B  16  16   SEP #$30          ; Normalize M8/X8 on success and failure.
07:E64D   8   8   RTS
```

### 07:E64E

Count acquired weapons, reading one byte every two addresses.

```asm
; Source    M   X   Instruction       Interpretation
07:E64E   8   8   LDA #$00
07:E650   8   8   LDX #$0E          ; Start at $1FCA.
07:E652   8   8   BIT $1FBC,X       ; BIT copies the selected byte's bit 6 to V.
07:E655   8   8   BVC $07:E658      ; Only a set bit contributes.
07:E657   8   8   INC A             ; Increment the byte count.
07:E658   8   8   DEX
07:E659   8   8   DEX
07:E65A   8   8   BPL $07:E652      ; Repeat through $1FBC, returning A between 0 and 8.
07:E65C   8   8   RTS
```

### 04:C07F

Trace the actual raw player writes made by the paired lift transfers.

```asm
; Source    M   X   Instruction       Interpretation
04:C07F   8   8   PHP               ; D remains the deck throughout. Save P for the M8/X8 caller.
04:C080   8   8   REP #$20
04:C082  16   8   LDA $05
04:C084  16   8   SEC
04:C085  16   8   SBC $22           ; Subtract the deck's previous integer X.
04:C087  16   8   CLC
04:C088  16   8   ADC $09DD
04:C08B  16   8   STA $09DD         ; Write the displaced player X with no contact test in this routine.
04:C08E  16   8   LDA $08
04:C090  16   8   SEC
04:C091  16   8   SBC $24           ; Current deck Y minus the integer snapshot.
04:C093  16   8   CLC
04:C094  16   8   ADC $09E0
04:C097  16   8   STA $09E0         ; Add that signed delta to player integer Y, leaving $09DF untouched.
04:C09A  16   8   SEP #$20
04:C09C   8   8   PLP               ; Restore caller widths.
```

### 04:C09D

Return after restoring the lift status.

```asm
; Source    M   X   Instruction       Interpretation
04:C09D   8   8   RTL               ; Long return to the deck.
```

### 04:C0BD

Trace the corresponding vehicle writes and the following vehicle service.

```asm
; Source    M   X   Instruction       Interpretation
04:C0BD   8   8   PHP
04:C0BE   8   8   REP #$20
04:C0C0  16   8   LDA $05
04:C0C2  16   8   SEC
04:C0C3  16   8   SBC $22           ; Measure integer X displacement again.
04:C0C5  16   8   CLC
04:C0C6  16   8   ADC $0CCD
04:C0C9  16   8   STA $0CCD         ; Apply X to the vehicle slot.
04:C0CC  16   8   LDA $08
04:C0CE  16   8   SEC
04:C0CF  16   8   SBC $24           ; The deck's Y snapshot is still the basis.
04:C0D1  16   8   CLC
04:C0D2  16   8   ADC $0CD0
04:C0D5  16   8   STA $0CD0         ; Update vehicle integer Y unconditionally, preserving $0CCF.
04:C0D8  16   8   PHD               ; Save the deck direct page.
04:C0D9  16   8   PEA $0CC8
04:C0DC  16   8   PLD               ; Switch D to the fixed $0CC8 vehicle slot.
04:C0DD  16   8   JSL $04C0F7       ; Run the terrain follow-up only after writing both vehicle coordinates.
04:C0E1  16   8   PLD               ; Restore the deck direct page.
04:C0E2  16   8   SEP #$20
04:C0E4   8   8   PLP               ; Restore the caller's P.
```

### 04:C0E5

Return after vehicle processing.

```asm
; Source    M   X   Instruction       Interpretation
04:C0E5   8   8   RTL               ; Resume with D restored.
```

### 80:DB0F

Resolve the spawned motor through the ordinary small effect loop.

```asm
; Source    M   X   Instruction       Interpretation
80:DB0F   8   8   LDA $00           ; The preceding SEP #$30 selected M8/X8. D points at a $20-byte slot.
80:DB11   8   8   BEQ $80:DB1E      ; Skip an inactive slot.
80:DB13   8   8   LDA #$80
80:DB15   8   8   TRB $0E           ; Clear flag bit 7.
80:DB17   8   8   LDA $0A           ; The motor supplies ID $1E.
80:DB19   8   8   ASL A             ; Double for the word table.
80:DB1A   8   8   TAX
80:DB1B   8   8   JSR ($F527,X)     ; Displacement $3C selects $80:F563 in bank $80.
```

### 80:F640

Bridge the motor into bank $02.

```asm
; Source    M   X   Instruction       Interpretation
80:F640   8   8   JSL $02F730       ; Long call to the child controller.
80:F644   8   8   RTS               ; Return to the small effect loop.
```

### 02:F730

Dispatch the motor by its own primary mode.

```asm
; Source    M   X   Instruction       Interpretation
02:F730   8   8   LDX $01           ; M8/X8, D now selects the child.
02:F732   8   8   JSR ($F736,X)     ; Offset 0 initializes, 2 runs, 4 removes.
02:F735   8   8   RTL               ; Return to $80:F644.
```

### 02:F73C

Validate the initial owner reference and repurpose the selector bytes.

```asm
; Source    M   X   Instruction       Interpretation
02:F73C   8   8   SEP #$20
02:F73E   8   8   REP #$10
02:F740   8  16   LDX $1B           ; Read the full owner D from child +$1B.
02:F742   8  16   LDA $0000,X
02:F745   8  16   BEQ $02:F781      ; An inactive owner schedules removal with X still wide.
02:F747   8  16   LDA $003E,X       ; Read only the low byte of owner +$3E.
02:F74A   8  16   SEP #$10
02:F74C   8   8   BEQ $02:F781      ; Zero schedules removal with X already narrow.
02:F74E   8   8   LDA #$02
02:F750   8   8   STA $01           ; Select the running mode.
02:F752   8   8   STZ $02           ; Start attached.
02:F754   8   8   LDA $1E           ; Read the temporary selector before overwriting it.
02:F756   8   8   JSL $04B967       ; Initialize the motor sequence.
02:F75A   8   8   REP #$20
02:F75C  16   8   LDA $1B
02:F75E  16   8   STA $1E           ; Reuse +$1E and +$1F for the 16-bit owner address.
02:F760  16   8   SEP #$20
02:F762   8   8   RTS
```

### 02:F763

Check the owner, then update the motor before following the deck.

```asm
; Source    M   X   Instruction       Interpretation
02:F763   8   8   REP #$10
02:F765   8  16   LDX $1E           ; The owner address now comes from +$1E.
02:F767   8  16   LDA $0000,X
02:F76A   8  16   BEQ $02:F781      ; Stop on owner inactivity.
02:F76C   8  16   LDA $003E,X       ; Check the low link byte only. There is no pointer equality check against this motor.
02:F76F   8  16   SEP #$10
02:F771   8   8   BEQ $02:F781      ; A cleared link retires the child.
02:F773   8   8   JSL $02D636       ; Refresh visibility at the child's current position.
02:F777   8   8   JSL $04B94A       ; Advance the active sequence before copying the owner coordinates.
02:F77B   8   8   LDX $02
02:F77D   8   8   JSR ($F788,X)     ; Dispatch by action 0 or 2.
02:F780   8   8   RTS
```

### 02:F781

Normalize either index width on the child removal path.

```asm
; Source    M   X   Instruction       Interpretation
02:F781   8  16   SEP #$10          ; An inactive owner branches here with X16. A zero link arrives with X8. Both leave X8.
02:F783   8   8   LDA #$04
02:F785   8   8   STA $01           ; Schedule mode 4 for the next child dispatch.
02:F787   8   8   RTS
```

### 02:F78C

Follow only the integer deck coordinates unless the low link byte is exactly one.

```asm
; Source    M   X   Instruction       Interpretation
02:F78C   8   8   REP #$30
02:F78E  16  16   LDX $1E           ; Reload owner D in X.
02:F790  16  16   LDA $003E,X       ; Read the word, then test only its low byte.
02:F793  16  16   AND #$00FF
02:F796  16  16   CMP #$0001
02:F799  16  16   BEQ $02:F7AF      ; The special value 1 selects independent motion. Normal $20-stride slot addresses starting at $1818 cannot yield that value.
02:F79B  16  16   LDA $0005,X
02:F79E  16  16   STA $05           ; Copy the owner's X word without the fractional byte.
02:F7A0  16  16   LDA $0008,X
02:F7A3  16  16   STA $08           ; Copy the owner's Y word without the fractional byte.
02:F7A5  16  16   SEP #$20
02:F7A7   8  16   LDA $0011,X
02:F7AA   8  16   STA $11           ; Refresh the shared attribute byte.
02:F7AC   8  16   SEP #$10          ; Leave M8/X8.
02:F7AE   8   8   RTS
```

### 02:F7AF

Select detached upward motion with both registers still wide at entry.

```asm
; Source    M   X   Instruction       Interpretation
02:F7AF  16  16   LDA #$0300
02:F7B2  16  16   STA $1C           ; Positive native speed $0300 subtracts three pixels from Y per integration.
02:F7B4  16  16   STZ $1A           ; No horizontal speed.
02:F7B6  16  16   SEP #$30
02:F7B8   8   8   LDA #$02
02:F7BA   8   8   STA $02           ; Action 2 first integrates on a subsequent running dispatch.
02:F7BC   8   8   RTS
```

### 02:F7BD

Integrate detached motion while the ownership gates continue to pass.

```asm
; Source    M   X   Instruction       Interpretation
02:F7BD   8   8   JSL $02D78E       ; Use the same fixed-point integrator as the deck.
02:F7C1   8   8   RTS
```

### 02:F7C2

Free a small slot directly.

```asm
; Source    M   X   Instruction       Interpretation
02:F7C2   8   8   JSL $02D928       ; Clear header, mode/action and flags via $02:D928. No event marker is rearmed.
02:F7C6   8   8   RTS
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `docs/parity/x23-movies/README.md`
- `docs/parity/native-code/x3/x3-doppler-route.md`
- `XSharp/Engine/BaseEngine.cs`
- `XSharp/Engine/StageProgress.cs`
- `XSharpShared/Engine/Parity/X3VerticalLiftControl.cs`
- `XSharp/Engine/Entities/Objects/VerticalLift.cs`
- `XSharp/Engine/Entities/Effects/VerticalLiftMotor.cs`
- `XSharp/Engine/Demos/X3LiftStart.cs`
- `XSharp.Tests/X3LiftImportTests.cs`
- `XSharp.Tests/X3LiftVehicleTests.cs`
- `XSharp.Tests/X3VerticalLiftTests.cs`
- `XSharp.Tests/X3LiftMotorTests.cs`

## Open questions

- This is a static review of the supplied image and source. The five placements and prior Catfish samples support identification. They do not demonstrate every route, gate, motor allocation failure, simultaneous contact or later correction in a complete frame.
- Trace $07:E5C2 and $07:E5C6 with an empty descending vehicle on the deck and an unmounted player elsewhere. The raw stores move both slots. X3LiftVehicleCanBoardAndKeepItsFractions expects the distant player to stay put. Establish whether later physics cancels a write and whether this arrangement occurs on the recorded routes.
- After the $84 stop with +$35 zero, count 145 active waiting dispatches. The byte at +$36 decrements from $90 to zero over 144 and then wraps to $FF. XSharp clamps at zero. Both paths prevent a return trip. The imported nonzero delay case alone cannot expose that difference.
- No assigned placement establishes a route 4 with bit 7 clear, a reversed route 0 through 3, a motor link of $01, or the external paths into deck modes $06, $08 and $0A. No range check is apparent before the travel lookup. Do not extend the table beyond the five verified routes.
- Effects of external damage handling, vehicle terrain correction, event rearming and the relative schedule of the two object pools on the last visible update have not been measured here.
