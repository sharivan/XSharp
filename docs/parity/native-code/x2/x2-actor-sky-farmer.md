# X2 — Sky Farmer rotor damage and falling body

X2 USA SHA-1 637079014421563283CDED6AEAA0604597B2E33C. Type 3 ID $21 owns two links. Its mandatory rotor uses a type 1 visual slot. The optional WeatherSeed uses another type 3 slot. The carrier itself runs the weapon scan twice, saving body HP before borrowing the same descriptor and HP fields for the one-HP rotor. Any nonzero second result retires the rotor, releases the seed and schedules a falling body. The seven type 3 ID $21 placements in the thirteen package streams all occur in X2/02, at native indices 74, 76, 78, 79, 81, 83 and 85. Two have parameter zero and five have one. No standalone type 3 ID $24 placement was found. Static ROM review with DP at the current slot. Both ordinary dispatchers set M8/X8. Absolute ROM data use the bank $06 convention established at $00:8038..803B.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Carrier DP | +$01 | 1 | Even main phase. $00 initializes, $02 flies, $04 retires and $06 falls. | `02:BCBD`, `02:BDA8`, `02:C008` |
| Carrier DP | +$02 | 1 | Flight table byte offset or, in main phase $06, a zero versus nonzero falling initialization flag. | `02:BD4A`, `02:BFA6`, `02:C00A`, `02:BEEE`, `02:BF08` |
| Carrier DP | +$03 | 1 | First-visit latch in patrol and ascent. Even byte offset in pursuit. | `02:BDB3`, `02:BDD3`, `02:BE46`, `02:BED4` |
| Carrier DP | +$0B | 1 | Original placement parameter. Zero selects the short drop test and any nonzero value the facing-sensitive test. | `02:BF5D` |
| Carrier DP | +$0F | 1 | Animation control byte. Bit 7 ends the drop, bit 6 releases the seed on the nonnegative path and the low nibble selects an anchor offset. | `02:BE1C`, `02:BE27`, `02:BD6C` |
| Carrier DP | +$1A | 2 | Signed 8.8 horizontal speed, negated after the patrol move. Set to zero on entry to the falling physics. | `02:BDC7`, `02:BE13`, `02:BEF4` |
| Carrier DP | +$1C | 2 | Signed 8.8 velocity with positive upward. The falling branch begins at -512 subpixels. | `02:BEF9`, `02:BE37`, `02:BE6D` |
| Carrier DP | +$1E | 1 | Vertical acceleration magnitude in subpixels per update squared. $40 is subtracted in the fall. $18 is added on ascent. | `02:BF06`, `02:BE3D` |
| Carrier DP | +$20 | 2 | Descriptor word in data bank $06. Alternates $C913 for the body and $C91D for the rotor. The rotor child never owns this scan. | `02:BD40`, `02:BD44`, `02:BFDB`, `02:BFDF`, `02:BEFE` |
| Carrier DP | +$27 | 1 | Working HP/status. Reloaded from +$3F before body processing and overwritten with one for the rotor pass. | `02:BCDF`, `02:BD48`, `02:BD8C`, `02:BFE3` |
| Carrier DP | +$28 | 1 | Weapon response row two, retained for the second scan. | `02:BCE9` |
| Carrier DP | +$2B | 1 | Terrain flags. Patrol and approach test $07. Falling checks floor bit $04 alone. | `02:BE05`, `02:BE8C`, `02:BF16` |
| Carrier DP | +$34 | 2 | Required type 1 rotor address in the $1818..$1CF8 pool with $20-byte stride. Stored only on successful allocation. | `02:BCFA`, `02:BD7E`, `02:BFF7`, `02:BEDE` |
| Carrier DP | +$36 | 2 | Optional seed address in the $0D18..$1098 type 3 pool with $40-byte stride. A separate flag guards access. | `02:BD0C`, `02:BD65`, `02:BFB1`, `02:BFC6` |
| Carrier DP | +$38 | 2 | Patrol counter initialized to 300. Expiry preempts movement and the release test. | `02:BD28`, `02:BDDE` |
| Carrier DP | +$3A | 1 | Attachment flag, cleared on setup, loss or release and incremented on allocation. | `02:BD04`, `02:BD0E`, `02:BD5F`, `02:BFBD`, `02:BFD4` |
| Carrier DP | +$3B | 1 | Player facing mask during the extended release check. Later reused for the full approach angle. | `02:BF7B`, `02:BE59`, `02:BEBA` |
| Carrier DP | +$3C | 2 | Player integer Y sampled once before pursuit. | `02:BE63`, `02:BE94` |
| Carrier DP | +$3E | 1 | Approach pause count, decremented once per wait update. | `02:BEA8`, `02:BEAF` |
| Carrier DP | +$3F | 1 | Persistent body HP/status across rotor checks. | `02:BCE1`, `02:BD46`, `02:BD8E` |
| Rotor type 1 slot | +$01 | 1 | Own phase byte. The parent writes $04 before either removal path. The rotor executes its own retirement. | `02:BF24`, `02:BF3B`, `02:BEE2`, `02:BFFB` |
| Seed type 3 slot | +$02 | 2 | Two separate byte substates set to $02 and $00 on release. | `02:BFB5`, `02:BFB8` |
| WRAM | $1F53 | 1 | Stage-specific weather value used here. Two suppresses the parent. Three gives seed parameter zero. Other admitted values select parameter one. | `02:BCCA`, `02:BD18` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:FBD0` | `03 FD` | `00` | `00:FD03` | `00:D225` | Type 3 ID $21, word offset $42 in the bank-zero program table. |
| `00:FD04` | `BD BC 02` | encoded | `02:BCBD` | `00:FD03` | Long call from the body veneer. |
| `00:F68F` | `6D F7` | `00` | `00:F76D` | `00:D01C` | Type 1 ID $1E, word offset $3C in its separate table. |
| `00:F76E` | `24 BF 02` | encoded | `02:BF24` | `00:F76D` | Long call from the rotor veneer. |
| `02:BCC2` | `CA BC` | `02` | `02:BCCA` | `02:BCBF` | Main phase $00 checks weather and allocates child slots. |
| `02:BCC4` | `31 BD` | `02` | `02:BD31` | `02:BCBF` | Main phase $02 processes flight and interaction. |
| `02:BCC6` | `DC BE` | `02` | `02:BEDC` | `02:BCBF` | Main phase $04 retires the linked rotor and body. |
| `02:BCC8` | `EE BE` | `02` | `02:BEEE` | `02:BCBF` | Main phase $06 initializes and integrates the falling body. |
| `02:BDAB` | `B3 BD` | `02` | `02:BDB3` | `02:BD4C` | Flight phase $00 begins or continues patrol. |
| `02:BDAD` | `18 BE` | `02` | `02:BE18` | `02:BD4C` | Flight phase $02 checks release markers. |
| `02:BDAF` | `2E BE` | `02` | `02:BE2E` | `02:BD4C` | Flight phase $04 accelerates upward after timeout. |
| `02:BDB1` | `46 BE` | `02` | `02:BE46` | `02:BD4C` | Flight phase $06 dispatches the post-drop sequence. |
| `02:BE4B` | `55 BE` | `02` | `02:BE55` | `02:BE48` | Pursuit phase $00 latches the aim. |
| `02:BE4D` | `80 BE` | `02` | `02:BE80` | `02:BE48` | Pursuit phase $02 approaches. |
| `02:BE4F` | `AF BE` | `02` | `02:BEAF` | `02:BE48` | Pursuit phase $04 waits. |
| `02:BE51` | `B8 BE` | `02` | `02:BEB8` | `02:BE48` | Pursuit phase $06 chooses the diagonal. |
| `02:BE53` | `D7 BE` | `02` | `02:BED7` | `02:BE48` | Pursuit phase $08 escapes. |
| `02:BF29` | `2F BF` | `02` | `02:BF2F` | `02:BF26` | Rotor phase $00 initializes the animation. |
| `02:BF2B` | `3E BF` | `02` | `02:BF3E` | `02:BF26` | Rotor phase $02 advances the animation. |
| `02:BF2D` | `46 BF` | `02` | `02:BF46` | `02:BF26` | Rotor phase $04 clears the visual slot. |
| `02:BCF2` | `97 DA 00` | encoded | `00:DA97` | `02:BCF1` | Required type 1 allocation for the rotor. |
| `02:BD07` | `E5 DA 00` | encoded | `00:DAE5` | `02:BD06` | Optional type 3 allocation for the capsule. |
| `02:BD91` | `D9 BF` | `02` | `02:BFD9` | `02:BD90` | Carrier's second weapon test using the rotor rectangle. |
| `02:BFE6` | `9A D7 08` | encoded | `08:D79A` | `02:BFE5` | Same weapon scan as the body call at $02:BD53. |
| `02:BFF2` | `25 C1 02` | encoded | `02:C125` | `02:BFF1` | Auxiliary type 1 allocation after a rotor hit. |
| `02:C004` | `AB BF` | `02` | `02:BFAB` | `02:C003` | Hand off the capsule on rotor loss. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:D221

Index the type 3 table using the actor ID.

```asm
; Source    M   X   Instruction       Interpretation
00:D221   8   8   LDA $0A           ; Normal and restricted handlers reach this code with byte registers. The normal pass starts at $00:D1C1.
00:D223   8   8   ASL A
00:D224   8   8   TAX
00:D225   8   8   JMP ($FB8E,X)     ; $FB8E + 2 * $21 selects $FBD0. The LoROM $80 mirror maps the same bytes.
```

### 00:FD03

Call the Sky Farmer controller.

```asm
; Source    M   X   Instruction       Interpretation
00:FD03   8   8   JSL $02BCBD       ; The veneer switches program banks for the actor-specific logic.
00:FD07   8   8   RTS               ; Return to the scheduler after the controller or a tail-called helper.
```

### 00:D018

Locate the type 1 rotor independently of the body.

```asm
; Source    M   X   Instruction       Interpretation
00:D018   8   8   LDA $0A           ; The $00:D008 pass uses $20-byte records, selecting byte registers at $D00E.
00:D01A   8   8   ASL A
00:D01B   8   8   TAX
00:D01C   8   8   JSR ($F653,X)     ; $F653 + 2 * $1E gives $F68F.
```

### 00:F76D

Call the independent rotor animation controller.

```asm
; Source    M   X   Instruction       Interpretation
00:F76D   8   8   JSL $02BF24       ; The child's DP is its own type 1 slot.
00:F771   8   8   RTS               ; Return to the type 1 pass.
```

### 02:BCBD

Dispatch the carrier by even byte offset.

```asm
; Source    M   X   Instruction       Interpretation
02:BCBD   8   8   LDX $01           ; Read main state from the current type 3 slot.
02:BCBF   8   8   JMP ($BCC2,X)     ; Four bank-$02 words cover initialization, active flight, retirement and falling.
```

### 02:BCCA

Suppress the entire actor in weather mode two.

```asm
; Source    M   X   Instruction       Interpretation
02:BCCA   8   8   LDA $1F53         ; Read the applied stage selector before common initialization.
02:BCCD   8   8   CMP #$02
02:BCCF   8   8   BNE $02:BCD5      ; Only value $02 takes the early exit.
02:BCD1   8   8   JML $00DB4B       ; Release the linked event and retire the slot without child requests.
```

### 02:BCD5

Initialize the body and require a free rotor slot.

```asm
; Source    M   X   Instruction       Interpretation
02:BCD5   8   8   JSL $00DA22       ; $00:DA22 sets +$01 to two and clears initial motion. ID $21 selects the two bytes at $06:A38D, both $2D.
02:BCD9   8   8   LDA $11
02:BCDB   8   8   STA $33           ; Keep the initial attribute mask.
02:BCDD   8   8   LDA #$04
02:BCDF   8   8   STA $27           ; Initialize working HP to four.
02:BCE1   8   8   STA $3F           ; Keep a second copy for subsequent body scans.
02:BCE3   8   8   LDA #$02
02:BCE5   8   8   STA $26           ; Set contact damage to two.
02:BCE7   8   8   LDA #$02
02:BCE9   8   8   STA $28           ; Select weapon response row two.
02:BCEB   8   8   LDA #$04
02:BCED   8   8   STA $12           ; Write four to the presentation field and then +$2F.
02:BCEF   8   8   STA $2F
02:BCF1   8   8   JSL $00DA97       ; Search forty $20-byte slots from $1818 to below $1D18. The first zero header word wins. The allocator leaves M8/X16.
```

### 02:BCF5

Use the rotor allocation result with a word slot index.

```asm
; Source    M   X   Instruction       Interpretation
02:BCF5   8  16   BEQ $02:BCFA      ; Z set means a usable slot pointer in X.
02:BCF7   8  16   JMP $BDA4         ; Failure skips the seed and the +$34 assignment. Branch to the common removal scheduler.
```

### 02:BCFA

Link the rotor, optionally create the seed and set the patrol countdown.

```asm
; Source    M   X   Instruction       Interpretation
02:BCFA   8  16   STX $34           ; Save the word pointer to the type 1 record.
02:BCFC   8  16   LDA #$1E
02:BCFE   8  16   STA $000A,X       ; Assign the rotor ID $1E.
02:BD01   8  16   JSR $BF4A         ; Activate the slot and copy presentation bytes. This helper does not copy coordinates.
02:BD04   8  16   STZ $3A           ; Default to no seed.
02:BD06   8  16   JSL $00DAE5       ; Search the 15 type 3 records at $0D18..$10D7 in $40-byte strides. Both outcomes leave M8/X16.
```

### 02:BD0A

Check the optional seed allocation with word indexes and finish patrol setup.

```asm
; Source    M   X   Instruction       Interpretation
02:BD0A   8  16   BNE $02:BD25      ; A full type 3 pool still allows the patrol.
02:BD0C   8  16   STX $36           ; Save the optional seed slot address.
02:BD0E   8  16   INC $3A           ; Mark the seed present.
02:BD10   8  16   LDA #$24
02:BD12   8  16   STA $000A,X       ; Assign type 3 ID $24.
02:BD15   8  16   STZ $000B,X       ; Start the seed parameter at zero.
02:BD18   8  16   LDA $1F53
02:BD1B   8  16   CMP #$03
02:BD1D   8  16   BEQ $02:BD22      ; Weather $03 retains zero. Other admitted weather values take the increment.
02:BD1F   8  16   INC $000B,X       ; Write parameter one.
02:BD22   8  16   JSR $BF4A         ; Use the same activation helper as the rotor.
02:BD25   8  16   LDX #$012C
02:BD28   8  16   STX $38           ; Store a word countdown of $012C, or 300 patrol updates.
02:BD2A   8  16   SEP #$10          ; Return to byte indexes before resetting the two flight state bytes.
02:BD2C   8   8   STZ $02
02:BD2E   8   8   STZ $03
02:BD30   8   8   RTL
```

### 02:BF4A

Share the parent's presentation state with an allocated child.

```asm
; Source    M   X   Instruction       Interpretation
02:BF4A   8  16   INC $0000,X       ; Set active by incrementing the low byte of the zero header.
02:BF4D   8  16   LDA $18
02:BF4F   8  16   STA $0018,X       ; Copy +$18.
02:BF52   8  16   LDA $16
02:BF54   8  16   STA $0016,X       ; Copy the animation set at +$16.
02:BF57   8  16   LDA $11
02:BF59   8  16   STA $0011,X       ; Copy the attribute byte at +$11. X remains a word index.
02:BF5C   8  16   RTS
```

### 02:BD31

Resolve the body first, publish child coordinates and then test the rotor.

```asm
; Source    M   X   Instruction       Interpretation
02:BD31   8   8   JSL $00D813       ; $00:D813 compares integer camera-relative X and Y against half-open ranges [-64,320) and [-64,288).
02:BD35   8   8   BCS $02:BDA4      ; Carry set queues state $04 without entering the seed check.
02:BD37   8   8   LDA $33
02:BD39   8   8   TSB $11           ; Restore bits saved at initialization.
02:BD3B   8   8   JSR $BFC0         ; Discard an absent or wrong-ID seed link.
02:BD3E   8   8   LDA #$13
02:BD40   8   8   STA $20           ; Install the low byte of the body descriptor.
02:BD42   8   8   LDA #$C9
02:BD44   8   8   STA $21           ; Complete $C913. The $06 bank record has center offset (0,2) and radii (9,12).
02:BD46   8   8   LDA $3F
02:BD48   8   8   STA $27           ; Restore body HP over the rotor's temporary value.
02:BD4A   8   8   LDX $02
02:BD4C   8   8   JSR ($BDAB,X)     ; Dispatch patrol, release, ascent or pursuit before the two interaction calls.
02:BD4F   8   8   JSL $08D752       ; Process player contact on the body rectangle.
02:BD53   8   8   JSL $08D79A       ; Scan weapons. $08:D7D0 and $08:DB70 restore byte registers for the rejection and response paths.
02:BD57   8   8   BEQ $02:BD5F      ; A zero result still proceeds to child tracking and the rotor test.
02:BD59   8   8   BMI $02:BD97      ; A negative body result exits through the destruction path first.
02:BD5B   8   8   LDA #$0E
02:BD5D   8   8   TRB $11           ; A positive result clears attribute bits $0E.
02:BD5F   8   8   LDA $3A
02:BD61   8   8   REP #$30          ; Widen A and indexes without changing Z from the seed flag.
02:BD63  16  16   BEQ $02:BD7E      ; Without a live seed skip its coordinate writes.
02:BD65  16  16   LDX $36
02:BD67  16  16   LDA $05
02:BD69  16  16   STA $0005,X       ; Copy integer X, preserving the seed's fractional byte.
02:BD6C  16  16   LDA $0F
02:BD6E  16  16   AND #$000F        ; Use only the low nibble of the animation flags as the offset index.
02:BD71  16  16   TAY
02:BD72  16  16   LDA $C922,Y       ; Read the word at $06:C922 + Y, then keep its low byte. The first five offsets are 16, 17, 21, 25 and 27.
02:BD75  16  16   AND #$00FF
02:BD78  16  16   CLC
02:BD79  16  16   ADC $08
02:BD7B  16  16   STA $0008,X       ; Add the unsigned offset to body Y and store the seed integer Y.
02:BD7E  16  16   LDX $34           ; Load the rotor pointer unconditionally.
02:BD80  16  16   LDA $05
02:BD82  16  16   STA $0005,X       ; Copy body integer X to the rotor.
02:BD85  16  16   LDA $08
02:BD87  16  16   STA $0008,X       ; Copy body integer Y without adding the hitbox offset.
02:BD8A  16  16   SEP #$30          ; Restore both byte widths.
02:BD8C   8   8   LDA $27
02:BD8E   8   8   STA $3F           ; Preserve the body HP/status byte before repurposing +$27.
02:BD90   8   8   JSR $BFD9         ; Test the rotor in the carrier's own DP.
02:BD93   8   8   JML $00D859       ; Even a rotor hit rejoins this presentation call before the falling phase begins.
```

### 02:BD97

Release the seed on a negative body response.

```asm
; Source    M   X   Instruction       Interpretation
02:BD97   8   8   JSR $BFAB         ; Set the live seed's release substate before the body effect.
02:BD9A   8   8   JSL $08E0F0       ; Request the common impact effect.
02:BD9E   8   8   LDA #$02
02:BDA0   8   8   JSL $08DFF5       ; Run the drop routine with selector two, then fall through to retirement scheduling.
```

### 02:BDA4

Queue retirement without clearing the actor yet.

```asm
; Source    M   X   Instruction       Interpretation
02:BDA4   8  16   SEP #$30          ; Normalize A and index widths. Rotor allocation failure arrives with X16. Camera rejection arrives with X8.
02:BDA6   8   8   LDA #$04
02:BDA8   8   8   STA $01           ; Set the main state to $04 for the next visit.
02:BDAA   8   8   RTL
```

### 02:BEDC

Retire the rotor and then the body.

```asm
; Source    M   X   Instruction       Interpretation
02:BEDC   8   8   REP #$10
02:BEDE   8  16   LDX $34           ; Read the word at +$34 without an active or ID test.
02:BEE0   8  16   LDA #$04
02:BEE2   8  16   STA $0001,X       ; Schedule rotor phase $04.
02:BEE5   8  16   STZ $0002,X       ; Clear the rotor's +$02 byte.
02:BEE8   8  16   SEP #$10
02:BEEA   8   8   JML $00DB4B       ; The actor exits via $00:DB4B. This path does not walk the seed pointer.
```

### 02:BFAB

Release a seed that is still marked present.

```asm
; Source    M   X   Instruction       Interpretation
02:BFAB   8   8   LDA $3A
02:BFAD   8   8   BEQ $02:BFBF      ; A cleared flag makes repeated releases harmless.
02:BFAF   8   8   REP #$10
02:BFB1   8  16   LDX $36           ; Use the retained word pointer.
02:BFB3   8  16   LDA #$02
02:BFB5   8  16   STA $0002,X       ; Select child substate $02.
02:BFB8   8  16   STZ $0003,X       ; Clear its inner state.
02:BFBB   8  16   SEP #$10
02:BFBD   8   8   STZ $3A           ; Clear the parent's attachment flag, leaving the pointer word untouched.
02:BFBF   8   8   RTS
```

### 02:BFC0

Validate the optional link before flight.

```asm
; Source    M   X   Instruction       Interpretation
02:BFC0   8   8   LDA $3A
02:BFC2   8   8   BEQ $02:BFD8      ; Skip the check if already detached.
02:BFC4   8   8   REP #$10
02:BFC6   8  16   LDX $36           ; Load the seed pointer with word indexes.
02:BFC8   8  16   LDA $0000,X
02:BFCB   8  16   BEQ $02:BFD4      ; An inactive record loses the link.
02:BFCD   8  16   LDA $000A,X
02:BFD0   8  16   CMP #$24
02:BFD2   8  16   BEQ $02:BFD6      ; Only ID $24 passes the second check.
02:BFD4   8  16   STZ $3A           ; Clear the attachment flag without allocating a replacement.
02:BFD6   8  16   SEP #$10          ; Restore byte indexes.
02:BFD8   8   8   RTS
```

### 02:BFD9

Test a second rectangle on the carrier for rotor damage.

```asm
; Source    M   X   Instruction       Interpretation
02:BFD9   8   8   LDA #$1D
02:BFDB   8   8   STA $20           ; Replace the low descriptor byte.
02:BFDD   8   8   LDA #$C9
02:BFDF   8   8   STA $21           ; The resulting $06:C91D rectangle has center offset (0,-20) and radii (16,4).
02:BFE1   8   8   LDA #$01
02:BFE3   8   8   STA $27           ; Force working HP to one, leaving saved body HP at +$3F.
02:BFE5   8   8   JSL $08D79A       ; Run the same weapon scan again. Its admission checks still observe this carrier's +$30 and +$0E.
02:BFE9   8   8   BEQ $02:C00E      ; Only a zero result spares the rotor. There is no additional sign test here.
02:BFEB   8   8   JSL $08E0F0       ; Request an impact effect using the carrier position.
02:BFEF   8   8   LDA #$58
02:BFF1   8   8   JSL $02C125       ; Attempt another type 1 child with argument $58. Its allocation is optional.
02:BFF5   8   8   REP #$10
02:BFF7   8  16   LDX $34           ; Reload the rotor pointer after the optional effect.
02:BFF9   8  16   LDA #$04
02:BFFB   8  16   STA $0001,X       ; Set the rotor's own phase to $04.
02:BFFE   8  16   STZ $0002,X       ; Clear the rotor's +$02.
02:C001   8  16   SEP #$10
02:C003   8   8   JSR $BFAB         ; Hand off a still-attached seed immediately.
02:C006   8   8   LDA #$06
02:C008   8   8   STA $01           ; Select body phase $06. This differs from the ordinary body death route to $04.
02:C00A   8   8   STZ $02           ; Reset both local state bytes for the falling branch.
02:C00C   8   8   STZ $03
02:C00E   8   8   RTS
```

### 02:C125

Attempt the auxiliary type 1 effect before scheduling rotor removal.

```asm
; Source    M   X   Instruction       Interpretation
02:C125   8   8   STA $0000         ; Preserve the caller's $58 in scratch.
02:C128   8   8   LDA #$2B
02:C12A   8   8   STA $0001         ; Prepare ID $2B.
02:C12D   8   8   JSL $00DA97       ; Request a type 1 slot. The original rotor has not yet received its retirement command.
```

### 02:C131

Consume the auxiliary slot allocation with a word index and restore byte widths.

```asm
; Source    M   X   Instruction       Interpretation
02:C131   8  16   BNE $02:C15E      ; Failure skips the random draw and all child stores, then returns to the rotor-removal path.
02:C133   8  16   INC $0000,X       ; Activate the new record.
02:C136   8  16   LDA $0001
02:C139   8  16   STA $000A,X       ; Write ID $2B.
02:C13C   8  16   LDA $0000
02:C13F   8  16   ORA #$80          ; Set the high bit on $58.
02:C141   8  16   STA $000B,X       ; Store parameter $D8.
02:C144   8  16   JSL $08CB42       ; Read the shared random generator with the word slot index still in X.
02:C148   8  16   AND #$40
02:C14A   8  16   EOR $11           ; XOR the selected random bit $40 with the parent's attribute byte.
02:C14C   8  16   STA $0011,X       ; Write the resulting child attribute.
02:C14F   8  16   REP #$20
02:C151  16  16   STZ $000C,X       ; Clear the child link word.
02:C154  16  16   LDA $05
02:C156  16  16   STA $0005,X       ; Copy parent integer X.
02:C159  16  16   LDA $08
02:C15B  16  16   STA $0008,X       ; Copy parent integer Y.
02:C15E  16  16   SEP #$30          ; Normalize both widths on success and exhaustion.
02:C160   8   8   RTL
```

### 02:BEEE

Initialize falling motion on the first visit after rotor loss.

```asm
; Source    M   X   Instruction       Interpretation
02:BEEE   8   8   LDA $02
02:BEF0   8   8   BNE $02:BF0E      ; Nonzero +$02 skips the setup and performs the physics update.
02:BEF2   8   8   REP #$20
02:BEF4  16   8   STZ $1A           ; Cancel horizontal speed as a word.
02:BEF6  16   8   LDA #$FE00
02:BEF9  16   8   STA $1C           ; Write signed upward velocity $FE00, equivalent to two pixels per update downward.
02:BEFB  16   8   LDA #$C913
02:BEFE  16   8   STA $20           ; Restore the body descriptor at $06:C913.
02:BF00  16   8   SEP #$20
02:BF02   8   8   STZ $1F           ; Clear +$1F.
02:BF04   8   8   LDA #$40
02:BF06   8   8   STA $1E           ; Set gravity to $40 subpixels per update squared.
02:BF08   8   8   INC $02           ; Advance the one-time flag.
02:BF0A   8   8   JML $00D859       ; Call the presentation helper without moving on this initialization visit.
```

### 02:BF0E

Move the unpowered body until terrain supplies a floor bit.

```asm
; Source    M   X   Instruction       Interpretation
02:BF0E   8   8   JSL $00D98D       ; $00:D98D subtracts $40 before movement. The first free step uses $FDC0, or 2.25 pixels downward.
02:BF12   8   8   JSL $08CD5E       ; Resolve terrain with the restored body descriptor.
02:BF16   8   8   LDA $2B
02:BF18   8   8   BIT #$04          ; Test the floor bit only. Side flags alone leave the body falling.
02:BF1A   8   8   BEQ $02:BF0A      ; With no floor, return through presentation without revisiting the two weapon scans.
02:BF1C   8   8   JSL $08E0F0       ; Request the impact effect on landing.
02:BF20   8   8   JML $00DB4B       ; Retire the body and release its linked event directly. No call to the body drop routine appears here.
```

### 02:BF24

Dispatch the type 1 rotor by its independent phase.

```asm
; Source    M   X   Instruction       Interpretation
02:BF24   8   8   LDX $01           ; Read +$01 from the $20-byte rotor record.
02:BF26   8   8   JMP ($BF29,X)     ; Three word entries cover setup, update and retirement.
```

### 02:BF2F

Start rotor animation.

```asm
; Source    M   X   Instruction       Interpretation
02:BF2F   8   8   LDA #$04
02:BF31   8   8   STA $12           ; Store four in rotor +$12.
02:BF33   8   8   LDA #$02
02:BF35   8   8   JSL $08C690       ; Request selector two on the animation set copied by the carrier.
02:BF39   8   8   LDA #$02
02:BF3B   8   8   STA $01           ; Switch to phase $02.
02:BF3D   8   8   RTL
```

### 02:BF3E

Update the visible rotor.

```asm
; Source    M   X   Instruction       Interpretation
02:BF3E   8   8   JSL $08C673       ; Advance its animation independently of the body.
02:BF42   8   8   JML $00D859       ; Queue presentation. The rotor has no local weapon scan here.
```

### 02:BF46

Retire the rotor locally.

```asm
; Source    M   X   Instruction       Interpretation
02:BF46   8   8   JML $00DB5C       ; Use local clear $00:DB5C, bypassing the placement-link handling at $00:DB4B.
```

### 02:BDB3

Initialize patrol velocity on the first active visit.

```asm
; Source    M   X   Instruction       Interpretation
02:BDB3   8   8   LDA $03
02:BDB5   8   8   BNE $02:BDDC      ; Later visits go straight to the word countdown.
02:BDB7   8   8   JSL $08DD6A       ; Obtain the 32-direction aim.
02:BDBB   8   8   REP #$10
02:BDBD   8  16   LDX #$0300
02:BDC0   8  16   BIT #$10
02:BDC2   8  16   BEQ $02:BDC7      ; Keep $0300 unless aim bit $10 selects $FD00.
02:BDC4   8  16   LDX #$FD00
02:BDC7   8  16   STX $1A           ; Store signed X speed of three pixels per update.
02:BDC9   8  16   SEP #$10
02:BDCB   8   8   STZ $1C           ; Clear both Y velocity bytes and both acceleration bytes.
02:BDCD   8   8   STZ $1D
02:BDCF   8   8   STZ $1F
02:BDD1   8   8   STZ $1E
02:BDD3   8   8   INC $03           ; Mark patrol initialized without decrementing the timer.
02:BDD5   8   8   LDA #$00
02:BDD7   8   8   JSL $08C690       ; Request animation zero.
02:BDDB   8   8   RTS
```

### 02:BDDC

Expire before the horizontal step or drop test.

```asm
; Source    M   X   Instruction       Interpretation
02:BDDC   8   8   REP #$20
02:BDDE  16   8   DEC $38           ; Decrement the 16-bit remaining count.
02:BDE0  16   8   BNE $02:BDEB      ; A nonzero count continues in word A.
02:BDE2  16   8   SEP #$20
02:BDE4   8   8   LDA #$04
02:BDE6   8   8   STA $02           ; Zero selects ascent for a future update.
02:BDE8   8   8   STZ $03           ; Clear the nested phase without applying the final horizontal step.
02:BDEA   8   8   RTS
```

### 02:BDEB

Try a release before moving, then decide whether to reverse.

```asm
; Source    M   X   Instruction       Interpretation
02:BDEB  16   8   LDX $3A
02:BDED  16   8   BEQ $02:BDF2      ; Byte X checks the seed flag while A is a word.
02:BDEF  16   8   JSR $BF5D         ; A drop request changes state and animation without skipping this movement.
02:BDF2  16   8   SEP #$20          ; Normalize A whether or not the release helper changed widths.
02:BDF4   8   8   JSL $00D9E3       ; Integrate X first.
02:BDF8   8   8   JSL $08C673       ; Advance the selected animation on the same visit.
02:BDFC   8   8   JSR $C00F         ; Test the weather-zone X limits.
02:BDFF   8   8   BCS $02:BE0B      ; An out-of-range X bypasses the terrain solver and reverses unconditionally.
02:BE01   8   8   JSL $08CD5E       ; Inside the range use the terrain solver.
02:BE05   8   8   LDA $2B
02:BE07   8   8   BIT #$07
02:BE09   8   8   BEQ $02:BE17      ; Ignore flags outside bits $01,$02,$04.
02:BE0B   8   8   REP #$20
02:BE0D  16   8   LDA $1A
02:BE0F  16   8   EOR #$FFFF        ; Complement and increment the velocity word.
02:BE12  16   8   INC A
02:BE13  16   8   STA $1A           ; The reversed speed applies after this update's movement.
02:BE15  16   8   SEP #$20
02:BE17   8   8   RTS
```

### 02:C00F

Test the absolute patrol interval.

```asm
; Source    M   X   Instruction       Interpretation
02:C00F   8   8   REP #$20
02:C011  16   8   LDA $05
02:C013  16   8   CMP #$0B88
02:C016  16   8   BCC $02:C021      ; Reject X below $0B88.
02:C018  16   8   CMP #$12F0
02:C01B  16   8   BCS $02:C021      ; Reject X at least $12F0.
02:C01D  16   8   SEP #$20
02:C01F   8   8   CLC               ; Clear carry only for X in [2952,4848).
02:C020   8   8   RTS
```

### 02:C021

Signal a patrol-limit reversal.

```asm
; Source    M   X   Instruction       Interpretation
02:C021  16   8   SEP #$21          ; Force M8 and set carry.
02:C023   8   8   RTS
```

### 02:BF5D

Use the short release radius for parameter zero.

```asm
; Source    M   X   Instruction       Interpretation
02:BF5D  16   8   LDX $0B
02:BF5F  16   8   BNE $02:BF74      ; Any nonzero parameter selects the facing-sensitive test.
02:BF61  16   8   LDA $09DD
02:BF64  16   8   SEC
02:BF65  16   8   SBC $05           ; Compute player minus body X in integer pixels.
02:BF67  16   8   BPL $02:BF6D      ; Negate only a negative difference.
02:BF69  16   8   EOR #$FFFF
02:BF6C  16   8   INC A
02:BF6D  16   8   CMP #$0009
02:BF70  16   8   BCC $02:BF9C      ; Unsigned absolute distance below nine requests release.
02:BF72  16   8   BRA $02:BFAA      ; Otherwise return with A still wide.
```

### 02:BF74

Check the player's facing for an extended release.

```asm
; Source    M   X   Instruction       Interpretation
02:BF74  16   8   SEP #$20
02:BF76   8   8   LDA $09E9
02:BF79   8   8   AND #$40
02:BF7B   8   8   STA $3B           ; Retain player bit $40 in local scratch.
02:BF7D   8   8   REP #$20
02:BF7F  16   8   LDA $05
02:BF81  16   8   SEC
02:BF82  16   8   SBC $09DD         ; Subtract player X from actor X.
02:BF85  16   8   BEQ $02:BF9C      ; Equality qualifies in either direction.
02:BF87  16   8   BCS $02:BF93      ; A positive unsigned difference goes to the right-side test.
02:BF89  16   8   LDX $3B
02:BF8B  16   8   BNE $02:BFAA      ; A carrier left of the player needs the facing bit clear.
02:BF8D  16   8   EOR #$FFFF
02:BF90  16   8   INC A
02:BF91  16   8   BRA $02:BF97      ; The negated magnitude joins the common comparison.
```

### 02:BF93

Use an inclusive 72-pixel radius and start the drop animation.

```asm
; Source    M   X   Instruction       Interpretation
02:BF93  16   8   LDX $3B
02:BF95  16   8   BEQ $02:BFAA      ; A carrier right of the player needs the facing bit set.
02:BF97  16   8   CMP #$0049
02:BF9A  16   8   BCS $02:BFAA      ; Reject distances of $49 or more.
02:BF9C  16   8   SEP #$20
02:BF9E   8   8   LDA #$01
02:BFA0   8   8   JSL $08C690       ; Request selector one.
02:BFA4   8   8   LDA #$02
02:BFA6   8   8   STA $02           ; Set flight phase $02.
02:BFA8   8   8   STZ $03           ; Reset the nested state.
02:BFAA   8   8   RTS               ; The caller normalizes A after this return, including the M16 rejection paths.
```

### 02:BE18

Process the release animation markers.

```asm
; Source    M   X   Instruction       Interpretation
02:BE18   8   8   JSL $08C673       ; Advance first.
02:BE1C   8   8   LDA $0F
02:BE1E   8   8   BPL $02:BE27      ; Only a nonnegative marker reaches the release-bit test.
02:BE20   8   8   LDA #$06
02:BE22   8   8   STA $02           ; A negative marker selects pursuit.
02:BE24   8   8   STZ $03           ; Begin pursuit at its initial state.
02:BE26   8   8   RTS
```

### 02:BE27

Release before the tracking tail copies any new position.

```asm
; Source    M   X   Instruction       Interpretation
02:BE27   8   8   BIT #$40
02:BE29   8   8   BEQ $02:BE26      ; No bit $40 means return with the attachment intact.
02:BE2B   8   8   JMP $BFAB         ; Tail-call the seed handoff. The caller's later +$3A test will skip the coordinate copy.
```

### 02:BE2E

Start and continue the timed ascent.

```asm
; Source    M   X   Instruction       Interpretation
02:BE2E   8   8   LDA $03
02:BE30   8   8   BNE $02:BE41      ; Skip initialization on subsequent visits.
02:BE32   8   8   REP #$20
02:BE34  16   8   LDA #$0180
02:BE37  16   8   STA $1C           ; Load upward speed $0180.
02:BE39  16   8   SEP #$20
02:BE3B   8   8   LDA #$18
02:BE3D   8   8   STA $1E           ; Select positive acceleration $18.
02:BE3F   8   8   INC $03           ; Mark setup complete.
02:BE41   8   8   JSL $00D957       ; Accelerate and move on this same visit. No explicit seed release occurs.
02:BE45   8   8   RTS
```

### 02:BE46

Dispatch the post-drop maneuver.

```asm
; Source    M   X   Instruction       Interpretation
02:BE46   8   8   LDX $03           ; Use the nested phase at +$03.
02:BE48   8   8   JMP ($BE4B,X)     ; Five word entries, from $00 to $08 by twos.
```

### 02:BE55

Latch an approach vector and the player's current height.

```asm
; Source    M   X   Instruction       Interpretation
02:BE55   8   8   JSL $08DD6A       ; Compute a fresh direction once.
02:BE59   8   8   STA $3B           ; Replace the earlier facing scratch with the full angle.
02:BE5B   8   8   ASL A
02:BE5C   8   8   ASL A
02:BE5D   8   8   TAX               ; Multiply the angle by four for two signed velocity words.
02:BE5E   8   8   REP #$20
02:BE60  16   8   LDA $09E0
02:BE63  16   8   STA $3C           ; Latch player integer Y for the entire approach.
02:BE65  16   8   LDA $F324,X       ; Read horizontal velocity at $06:F324 + 4 * angle.
02:BE68  16   8   STA $1A
02:BE6A  16   8   LDA $F326,X       ; Read the upward component two bytes later.
02:BE6D  16   8   STA $1C
02:BE6F  16   8   SEP #$20
02:BE71   8   8   STZ $1F           ; Clear both acceleration bytes.
02:BE73   8   8   STZ $1E
02:BE75   8   8   LDA #$00
02:BE77   8   8   JSL $08C690       ; Restart animation zero.
02:BE7B   8   8   LDA #$02
02:BE7D   8   8   STA $03           ; Select the approach update without moving yet.
02:BE7F   8   8   RTS
```

### 02:BE80

Approach the saved height or stop at a terrain contact.

```asm
; Source    M   X   Instruction       Interpretation
02:BE80   8   8   JSL $00D9AF       ; Integrate velocity.
02:BE84   8   8   JSL $08C673       ; Advance animation before terrain resolution.
02:BE88   8   8   JSL $08CD5E       ; Resolve contacts.
02:BE8C   8   8   LDA $2B
02:BE8E   8   8   BIT #$07
02:BE90   8   8   BNE $02:BEA6      ; Any of the low three flags begins the pause.
02:BE92   8   8   REP #$20
02:BE94  16   8   LDA $3C
02:BE96  16   8   SEC
02:BE97  16   8   SBC $08           ; Subtract current Y from the previously captured target.
02:BE99  16   8   BPL $02:BE9F      ; Take the magnitude of a negative difference.
02:BE9B  16   8   EOR #$FFFF
02:BE9E  16   8   INC A
02:BE9F  16   8   CMP #$0010
02:BEA2  16   8   SEP #$20
02:BEA4   8   8   BCS $02:BEAE      ; Distance at least 16 keeps the approach active.
02:BEA6   8   8   LDA #$1E
02:BEA8   8   8   STA $3E           ; Store the 30-update countdown.
02:BEAA   8   8   LDA #$04
02:BEAC   8   8   STA $03           ; Select the pause.
02:BEAE   8   8   RTS
```

### 02:BEAF

Count down without a movement step.

```asm
; Source    M   X   Instruction       Interpretation
02:BEAF   8   8   DEC $3E           ; Decrement the byte counter.
02:BEB1   8   8   BNE $02:BEB7      ; Return early until it reaches zero.
02:BEB3   8   8   LDA #$06
02:BEB5   8   8   STA $03           ; Queue a separate velocity setup visit.
02:BEB7   8   8   RTS
```

### 02:BEB8

Choose the escape diagonal from the saved approach angle.

```asm
; Source    M   X   Instruction       Interpretation
02:BEB8   8   8   LDX #$10
02:BEBA   8   8   LDA $3B
02:BEBC   8   8   BIT #$10
02:BEBE   8   8   BEQ $02:BEC2      ; A clear bit $10 keeps byte offset $10 for angle four.
02:BEC0   8   8   LDX #$70          ; Otherwise use offset $70 for angle 28.
02:BEC2   8   8   REP #$20
02:BEC4  16   8   LDA $F324,X       ; Horizontal words are $0169 and $FE97 respectively.
02:BEC7  16   8   ASL A
02:BEC8  16   8   STA $1A           ; Doubling gives signed X speed +722 or -722 subpixels.
02:BECA  16   8   LDA $F326,X       ; Both upward words are $0169.
02:BECD  16   8   ASL A
02:BECE  16   8   STA $1C           ; Double to 722 upward subpixels.
02:BED0  16   8   SEP #$20
02:BED2   8   8   LDA #$08
02:BED4   8   8   STA $03           ; Select escape without moving on this visit.
02:BED6   8   8   RTS
```

### 02:BED7

Repeat the escape movement.

```asm
; Source    M   X   Instruction       Interpretation
02:BED7   8   8   JSL $00D9AF       ; Apply velocity, then return to the common body and rotor checks.
02:BEDB   8   8   RTS
```

## Sources

- `docs/enemies/native/review/X2-SkyFarmer.md`
- `docs/enemies/native/review/X2-WeatherSeed.md`
- `XSharp.Enemies.X2/Enemies/Functional/SkyFarmer.cs`
- `XSharp.Tests/X2SkyFarmerReviewTests.cs`
- `XSharp.Enemies.X2/X2ActorDispatcher.cs`
- `EnemyExtractor/RomImage.cs`
- `docs/levels/native-spatial-triggers.md`
- `XSharp.LevelSandbox/Assets/Levels/X2/02.xlevel`

## Open questions

- SkyFarmer.cs provides the body hitbox, a single WeatherSeed reference and flight logic. It has no separate rotor receiver, rotor allocation or falling-body phase. Its OnSpawn attempts a seed directly. The native $1F53 == 2 gate and mandatory rotor allocation precede that attempt. The managed Rainy property alone cannot encode the suppressed third case.
- At $02:BCF7 rotor exhaustion queues state $04 before +$34 is assigned here. That handler dereferences +$34 without a local validation. The prior contents and the reachability of a full type 1 pool at these placements remain unverified.
- The native camera rejection goes straight to state $04 without a local seed release or deletion. Managed OnDeath explicitly kills the attached seed. A later native seed pass can independently retire it, so this is a local cleanup difference only.
- No live run or test execution. Exact rendering, full weapon response rows, global slot reuse order and terrain parity remain unverified. The checks at $02:BFC0 establish active ID $24 only, not a generation match.
