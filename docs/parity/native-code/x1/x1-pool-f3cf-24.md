# X1 — X1 type 1 ID $24 nine-member fragment burst

No type 1 ID $24 placements occur in the stage tuples. Emitter state 4 at $82:E664 tests +$2B and on a nonzero result requests two ID $22 records before up to nine ID $24 records. The latter descend from parameter 8 through 0, ending at the first full-pool result. The word at $80:F417 in the $80:F3CF table selects $80:F4FF and its long call to $82:F689. Byte A and indices follow SEP #$30 at $80:D361 or $80:D386. Initialization reads six contiguous nine-byte columns using DBR $86, matches the parent position plus signed offsets, then immediately integrates. For XSharp, distinguish the outer lifetime bounds from the smaller submission rectangle and preserve the descending order when capacity is scarce. The producer is the Bee Blader deck. $82:F689 maps to file $017689. In test_x1_bee_capacity the stage 00 slots from rows 40 and 48 emit the nine variants at ages 82 and 73 after the controlled lethal hit. The deck at Y=616 passes attributes $2C from the selector-four metadata. The moving pieces all retire on their birth pass with a fixed camera Y=256. A separate controlled rise of camera Y to 400 retains them. Both runs consume the launch columns at $86:DF16..DF4B (file $035F16..035F4B). Two overlapping word reads include the next column’s first byte at X=8. The adjacent control seeds old fractions $87 and $A1 and queue byte four. Every variant preserves that byte and incorporates the old fractions before moving. With two free records the two $22/03 requests take both. Three free records also admit $24/08. Neither explosion attempt is conditional on the other succeeding.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Emitter direct page | +$2B | 1 | Nonzero after both services is required to trigger the emission sequence. | `82:E682` |
| Small actor direct page | +$00 | 1 | Occupancy byte cleared on retirement. | `82:839A` |
| Small actor direct page | +$01 | 1 | First pass guard. Set before loading the columns. | `82:F689`, `82:F68D` |
| Small actor direct page | +$04 | 3 | X with fraction first and integer at +$05. Integration adds signed velocity. | `82:F6C6`, `82:820D`, `82:8211`, `82:821E` |
| Small actor direct page | +$07 | 3 | Y with fraction first and integer at +$08. Integration subtracts signed velocity. | `82:F6D9`, `82:8223`, `82:8227`, `82:823A` |
| Small actor direct page | +$0A | 1 | Small-pool ID $24. | `80:D36B`, `80:D392` |
| Small actor direct page | +$0B | 1 | Column index. The observed producer supplies 8 down through 0. This handler does not mask the index. | `82:F695`, `82:F69E` |
| Small actor direct page | +$0E | 1 | Zero outside the inner rectangle or $81 on a submission. | `82:80D6`, `82:80DD` |
| Small actor direct page | +$12 | 1 | Shared presentation dispatch byte offset. | `82:80E1` |
| Small actor direct page | +$16 | 1 | Fixed group $27. | `82:F693` |
| Small actor direct page | +$18 | 1 | Cleared on initialization. | `82:F68F` |
| Small actor direct page | +$1A | 2 | Signed X velocity in units of 1/256. Fraction starts at zero. | `82:F6A8`, `82:F6AA`, `82:820F` |
| Small actor direct page | +$1C | 2 | Signed Y velocity in units of 1/256. Subtract +$1E before movement. | `82:F6AF`, `82:F6B1`, `82:81F1`, `82:81F7`, `82:8225` |
| Small actor direct page | +$1E | 1 | Unsigned per-tick decrement of vertical velocity. | `82:F6A3`, `82:81EC` |
| Emitter destination indexed by X | +$00 | 1 | Activate a free slot. | `82:E6FD` |
| Emitter destination indexed by X | +$0A | 1 | Local ID $24. | `82:E702` |
| Emitter destination indexed by X | +$0B | 1 | Descending member number from Y. | `82:E706` |
| Emitter destination indexed by X | +$11 | 1 | Attribute copied from the emitter. | `82:E70B` |
| Emitter destination indexed by X | +$05 | 2 | Initial integer X from the emitter. | `82:E712` |
| Emitter destination indexed by X | +$08 | 2 | Initial integer Y from the emitter. | `82:E717` |
| Assumed DBR $86 | $DF16 | 9 | Sequence number by member 0 through 8, stride one. Decimal values 2, 3, 2, 3, 2, 1, 3, 1, 3. | `82:F697` |
| Assumed DBR $86 | $DF1F | 9 | Signed X origin offset by member 0 through 8, stride one. Decimal values 2, 22, 35, 60, 64, -70, -60, 58, 74. | `82:F6B5` |
| Assumed DBR $86 | $DF28 | 9 | Signed Y origin offset by member 0 through 8, stride one. Decimal values -22, -22, -22, -22, -22, 10, 12, 10, 14. | `82:F6C8` |
| Assumed DBR $86 | $DF31 | 9 | Signed whole X velocity by member 0 through 8, stride one. Decimal values 1, 1, 2, 1, -2, -3, 1, 1, 1. | `82:F6A5` |
| Assumed DBR $86 | $DF3A | 9 | Signed whole upward Y velocity by member 0 through 8, stride one. Decimal values 0, 1, 1, 2, -1, 0, 2, 1, 0. | `82:F6AC` |
| Assumed DBR $86 | $DF43 | 9 | Unsigned downward acceleration in 1/256 units by member 0 through 8, stride one. Decimal values 48, 72, 56, 72, 66, 80, 48, 68, 64. | `82:F6A0` |
| Low RAM | $1E4D | 2 | Camera X used by both rectangles. | `82:8073`, `82:80B9` |
| Low RAM | $1E50 | 2 | Camera Y used by both rectangles. | `82:8082`, `82:80C8` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F417` | `FF F4` | `80` | `80:F4FF` | `80:D36F` | Local ID $24 selects this word in table $F3CF. |
| `80:F500` | `89 F6 82` | encoded | `82:F689` | `80:F4FF` | Long entry of the selected controller. |
| `82:E5D8` | `64 E6` | `82` | `82:E664` | `82:E5D1` | Third word of the emitter table, indexed by four. |
| `82:E665` | `E8 81 82` | encoded | `82:81E8` | `82:E664` | Emitter motion. |
| `82:E67B` | `77 AB 84` | encoded | `84:AB77` | `82:E67A` | First check before the emission gate. |
| `82:E67F` | `BE 91 84` | encoded | `84:91BE` | `82:E67E` | Second check before the emission gate. |
| `82:E68D` | `3C A3 84` | encoded | `84:A33C` | `82:E68C` | Emitter service. |
| `82:E6AF` | `75 FE 83` | encoded | `83:FE75` | `82:E6AE` | Adjusted origin service. |
| `82:E6B5` | `CD 88 80` | encoded | `80:88CD` | `82:E6B4` | Control command. |
| `82:E6BB` | `CD E6` | `82` | `82:E6CD` | `82:E6BA` | First preceding allocation. |
| `82:E6C0` | `CD E6` | `82` | `82:E6CD` | `82:E6BF` | Second preceding allocation. |
| `82:E6C3` | `F3 E6` | `82` | `82:E6F3` | `82:E6C2` | ID $24 burst producer. |
| `82:E6C6` | `98 83 82` | encoded | `82:8398` | `82:E6C5` | Emitter release. |
| `82:E6CA` | `8F 80 82` | encoded | `82:808F` | `82:E6C9` | Emitter continuation. |
| `82:E6CE` | `D3 82 82` | encoded | `82:82D3` | `82:E6CD` | Small-slot search. |
| `82:F69B` | `07 8F 84` | encoded | `84:8F07` | `82:F69A` | Start the selected sequence. |
| `82:F6DE` | `E8 81 82` | encoded | `82:81E8` | `82:F6DD` | Vertical update followed by signed integration. |
| `82:F6E2` | `6E 80 82` | encoded | `82:806E` | `82:F6E1` | Outer camera test. |
| `82:F6E8` | `B4 80 82` | encoded | `82:80B4` | `82:F6E7` | Inner camera test. |
| `82:F6EC` | `98 83 82` | encoded | `82:8398` | `82:F6EB` | Release the current record. |
| `82:E6F8` | `D3 82 82` | encoded | `82:82D3` | `82:E6F7` | Reserve a small slot. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `86:DF16` | `035F16` | `82:F697` | 9 | 1 | 1 | 9 | Pose selector for the admission script. |
| `86:DF1F` | `035F1F` | `82:F6B5` | 9 | 1 | 2 | 10 | Signed whole-pixel X offset. The final M16 load also reads the first byte of the next column before masking to eight bits. |
| `86:DF28` | `035F28` | `82:F6C8` | 9 | 1 | 2 | 10 | Signed whole-pixel Y offset. The final M16 load also reads the first byte of the next column before masking to eight bits. |
| `86:DF31` | `035F31` | `82:F6A5` | 9 | 1 | 1 | 9 | Signed horizontal launch speed, whole pixels. |
| `86:DF3A` | `035F3A` | `82:F6AC` | 9 | 1 | 1 | 9 | Signed upward launch speed, whole pixels. |
| `86:DF43` | `035F43` | `82:F6A0` | 9 | 1 | 1 | 9 | Gravity applied before the first displacement, in 1/256 pixel units. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D36B

Dispatch an active slot using a doubled byte ID.

```asm
; Source    M   X   Instruction       Interpretation
80:D36B   8   8   LDA $0A           ; Read the current direct-page ID.
80:D36D   8   8   ASL A             ; Double it for a word index.
80:D36E   8   8   TAX
80:D36F   8   8   JSR ($F3CF,X)     ; Index the $80:F3CF program-bank table.
```

### 80:D392

Dispatch an active slot using a doubled byte ID.

```asm
; Source    M   X   Instruction       Interpretation
80:D392   8   8   LDA $0A           ; Read the current direct-page ID.
80:D394   8   8   ASL A             ; Double it for a word index.
80:D395   8   8   TAX
80:D396   8   8   JSR ($F3CF,X)     ; Index the $80:F3CF program-bank table.
```

### 80:F4FF

Long-call bridge for local ID $24.

```asm
; Source    M   X   Instruction       Interpretation
80:F4FF   8   8   JSL $82F689       ; Enter this controller with the slot as direct page.
80:F503   8   8   RTS               ; Return to the slot dispatcher.
```

### 82:F689

Initialize one member of the burst.

```asm
; Source    M   X   Instruction       Interpretation
82:F689   8   8   LDA $01           ; Nonzero skips setup and continues motion.
82:F68B   8   8   BNE $82:F6DD
82:F68D   8   8   INC $01           ; Mark the first pass and clear +$18.
82:F68F   8   8   STZ $18
82:F691   8   8   LDA #$27
82:F693   8   8   STA $16           ; Selector $27.
82:F695   8   8   LDX $0B           ; Use the parameter directly as an unsigned byte index.
82:F697   8   8   LDA $DF16,X       ; Load the initial sequence from DB:$DF16 plus X.
82:F69A   8   8   JSL $848F07
82:F69E   8   8   LDX $0B           ; Reload the parameter after the sequence service.
82:F6A0   8   8   LDA $DF43,X
82:F6A3   8   8   STA $1E           ; Vertical increment from the sixth column.
82:F6A5   8   8   LDA $DF31,X
82:F6A8   8   8   STA $1B           ; Store the high byte of horizontal velocity, then zero its fraction.
82:F6AA   8   8   STZ $1A
82:F6AC   8   8   LDA $DF3A,X
82:F6AF   8   8   STA $1D           ; Repeat for vertical velocity.
82:F6B1   8   8   STZ $1C
```

### 82:F6B3

Apply signed offsets to the initial integer coordinates.

```asm
; Source    M   X   Instruction       Interpretation
82:F6B3   8   8   REP #$20          ; Only A becomes a word.
82:F6B5  16   8   LDA $DF1F,X       ; Word fetch, masked to one byte. Adjacent entries are one byte apart.
82:F6B8  16   8   AND #$00FF
82:F6BB  16   8   BIT #$0080
82:F6BE  16   8   BEQ $82:F6C3      ; Skip extension for positive values and zero.
82:F6C0  16   8   ORA #$FF00        ; Expand bit 7 into the high byte.
82:F6C3  16   8   CLC
82:F6C4  16   8   ADC $05
82:F6C6  16   8   STA $05           ; Store displaced X.
82:F6C8  16   8   LDA $DF28,X       ; Load the corresponding vertical offset.
82:F6CB  16   8   AND #$00FF
82:F6CE  16   8   BIT #$0080
82:F6D1  16   8   BEQ $82:F6D6
82:F6D3  16   8   ORA #$FF00        ; Sign extend the vertical displacement.
82:F6D6  16   8   CLC
82:F6D7  16   8   ADC $08
82:F6D9  16   8   STA $08           ; Store displaced Y without changing the subpixel byte.
82:F6DB  16   8   SEP #$20          ; Restore byte A for the first motion update.
```

### 82:F6DD

Move on the initialization call as well as later calls.

```asm
; Source    M   X   Instruction       Interpretation
82:F6DD   8   8   JSL $8281E8       ; Update velocity and position before checking camera bounds.
82:F6E1   8   8   JSL $82806E       ; Test the larger retention rectangle.
82:F6E5   8   8   BCS $82:F6EB      ; Carry set means out of bounds. Retire immediately.
82:F6E7   8   8   JML $8280B4       ; Tail-call the tighter submission test while retained.
```

### 82:F6EB

Retire only this record.

```asm
; Source    M   X   Instruction       Interpretation
82:F6EB   8   8   JML $828398       ; Tail to the three-word clear routine.
```

### 82:81E8

Update vertical velocity before displacement.

```asm
; Source    M   X   Instruction       Interpretation
82:81E8   8   8   PHP               ; Save flags for the common motion path.
82:81E9   8   8   REP #$20
82:81EB  16   8   SEC
82:81EC  16   8   LDA $1E
82:81EE  16   8   AND #$00FF        ; Zero-extend +$1E to a word.
82:81F1  16   8   SBC $1C           ; Subtract the old vertical velocity from the increment.
82:81F3  16   8   EOR #$FFFF        ; Negate in two steps. The result is old velocity minus increment modulo 65536.
82:81F6  16   8   INC A
82:81F7  16   8   STA $1C
82:81F9  16   8   BRA $82:820B      ; Continue at the shared integration code.
```

### 82:806E

Test retention in wrapping word coordinates.

```asm
; Source    M   X   Instruction       Interpretation
82:806E   8   8   REP #$20
82:8070  16   8   SEC
82:8071  16   8   LDA $05
82:8073  16   8   SBC $1E4D         ; Subtract camera X.
82:8076  16   8   CLC
82:8077  16   8   ADC #$0040
82:807A  16   8   CMP #$0180        ; Retain horizontal deltas from -64 to +319 inclusive.
82:807D  16   8   BCS $82:808C      ; An unsigned value at or above $0180 exits with carry set.
82:807F  16   8   SEC
82:8080  16   8   LDA $08
82:8082  16   8   SBC $1E50         ; Subtract camera Y.
82:8085  16   8   CLC
82:8086  16   8   ADC #$0040
82:8089  16   8   CMP #$0160        ; Vertical deltas must be -64 through +287 inclusive.
82:808C  16   8   SEP #$20          ; Restore byte A without modifying carry.
82:808E   8   8   RTL
```

### 82:8398

Clear occupancy, local state and status.

```asm
; Source    M   X   Instruction       Interpretation
82:8398   8   8   REP #$20          ; Each STZ clears a word.
82:839A  16   8   STZ $00
82:839C  16   8   STZ $02
82:839E  16   8   STZ $0E           ; Final word starts at +$0E.
82:83A0  16   8   SEP #$20
82:83A2   8   8   RTL
```

### 82:E6F3

Start nine descending member indices.

```asm
; Source    M   X   Instruction       Interpretation
82:E6F3   8   8   LDY #$08          ; Byte Y starts at 8.
```

### 82:E6F5

Attempt the next small-slot allocation.

```asm
; Source    M   X   Instruction       Interpretation
82:E6F5   8   8   SEP #$20          ; Ensure byte A for both loop edges.
82:E6F7   8   8   JSL $8282D3       ; The allocator returns with A byte and indices word sized.
```

### 82:E6FB

Initialize a slot and continue until exhausted or after index zero.

```asm
; Source    M   X   Instruction       Interpretation
82:E6FB   8  16   BNE $82:E71D      ; A failed allocation abandons the rest of the burst.
82:E6FD   8  16   INC $0000,X       ; Claim this free record.
82:E700   8  16   LDA #$24
82:E702   8  16   STA $000A,X       ; Type $24 selects the $80:F417 word.
82:E705   8  16   TYA               ; A receives the low byte of the descending index.
82:E706   8  16   STA $000B,X
82:E709   8  16   LDA $11
82:E70B   8  16   STA $0011,X       ; Inherit the parent attribute.
82:E70E   8  16   REP #$20
82:E710  16  16   LDA $05
82:E712  16  16   STA $0005,X       ; Copy the parent integer X.
82:E715  16  16   LDA $08
82:E717  16  16   STA $0008,X       ; Copy the parent integer Y.
82:E71A  16  16   DEY               ; Decrement word Y. Zero becomes $FFFF so the BPL ends the loop.
82:E71B  16  16   BPL $82:E6F5
```

### 82:E71D

Return to parent with byte registers.

```asm
; Source    M   X   Instruction       Interpretation
82:E71D  16  16   SEP #$30          ; SEP also handles the failure exit with A already a byte.
82:E71F   8   8   RTS
```

### 82:82D3

Look for an empty two-byte header.

```asm
; Source    M   X   Instruction       Interpretation
82:82D3   8   8   REP #$30          ; Enter word mode.
82:82D5  16  16   LDX #$1928
82:82D8  16  16   LDA $0000,X       ; First zero word wins.
82:82DB  16  16   BEQ $82:833B
82:82DD  16  16   TXA
82:82DE  16  16   CLC
82:82DF  16  16   ADC #$0020        ; Each record spans $20 bytes.
82:82E2  16  16   TAX
82:82E3  16  16   CPX #$1D08
82:82E6  16  16   BCC $82:82D8
82:82E8  16  16   SEP #$20          ; Full pool returns A=1 with Z clear and X still a word.
82:82EA   8  16   LDA #$01
82:82EC   8  16   RTL
```

### 82:833B

Report success with a word-sized index.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Set Z and restore byte A while leaving X at the free record.
82:833D   8  16   RTL
```

### 82:E5CF

Emitter main-state table.

```asm
; Source    M   X   Instruction       Interpretation
82:E5CF   8   8   LDX $01           ; Even byte offset supplied by the emitter state.
82:E5D1   8   8   JMP ($E5D4,X)     ; State 4 selects the impact check.
```

### 82:E664

Trace the emitter through the impact gate to the burst.

```asm
; Source    M   X   Instruction       Interpretation
82:E664   8   8   JSL $8281E8       ; Advance the emitter through the same motion service.
82:E668   8   8   REP #$20
82:E66A  16   8   LDA $1C
82:E66C  16   8   CMP #$FB00
82:E66F  16   8   BPL $82:E678      ; Use the sign of the subtraction against $FB00.
82:E671  16   8   LDA #$FB00
82:E674  16   8   STA $1C           ; Clamp the vertical word and clear +$1E/$1F.
82:E676  16   8   STZ $1E
82:E678  16   8   SEP #$20
82:E67A   8   8   JSL $84AB77       ; Run two probes before checking +$2B.
82:E67E   8   8   JSL $8491BE
82:E682   8   8   LDA $2B
82:E684   8   8   BEQ $82:E6C9      ; Zero bypasses all burst allocations.
82:E686   8   8   LDA #$30
82:E688   8   8   LDX #$03
82:E68A   8   8   LDY #$01
82:E68C   8   8   JSL $84A33C       ; Pass A=$30, X=3 and Y=1 to the shared service.
82:E690   8   8   REP #$20
82:E692  16   8   LDA $05
82:E694  16   8   SEC
82:E695  16   8   SBC #$0070
82:E698  16   8   STA $002C         ; Save emitter X minus $70.
82:E69B  16   8   LDA $08
82:E69D  16   8   SEC
82:E69E  16   8   SBC #$0018
82:E6A1  16   8   STA $002E         ; Save emitter Y minus $18.
82:E6A4  16   8   SEP #$20
82:E6A6   8   8   LDA #$01
82:E6A8   8   8   STA $0001
82:E6AB   8   8   STZ $0000
82:E6AE   8   8   JSL $83FE75       ; Call the shared routine with the adjusted origin.
82:E6B2   8   8   LDA #$25
82:E6B4   8   8   JSL $8088CD       ; Send command $25.
82:E6B8   8   8   LDY #$00
82:E6BA   8   8   JSR $E6CD         ; Attempt an ID $22 child with attribute zero first.
82:E6BD   8   8   LDY #$40
82:E6BF   8   8   JSR $E6CD         ; Repeat with attribute $40 before the ID $24 burst.
82:E6C2   8   8   JSR $E6F3         ; Attempt indices 8 through 0 from the remaining capacity.
82:E6C5   8   8   JML $828398       ; Retire the emitter even after allocation failure.
```

### 82:E6C9

No impact this update.

```asm
; Source    M   X   Instruction       Interpretation
82:E6C9   8   8   JML $82808F       ; Continue the emitter without creating fragments.
```

### 82:E6CD

Try to allocate a preceding child.

```asm
; Source    M   X   Instruction       Interpretation
82:E6CD   8   8   JSL $8282D3       ; Normalize to byte A and word indices on return.
```

### 82:E6D1

Give the two preceding requests priority over the nine members.

```asm
; Source    M   X   Instruction       Interpretation
82:E6D1   8  16   BNE $82:E6F0      ; Full pool skips all writes.
82:E6D3   8  16   INC $0000,X
82:E6D6   8  16   LDA #$22          ; Set the local ID to $22.
82:E6D8   8  16   STA $000A,X
82:E6DB   8  16   LDA #$03          ; Set its parameter to 3.
82:E6DD   8  16   STA $000B,X
82:E6E0   8  16   TYA               ; Use Y as the attribute.
82:E6E1   8  16   STA $0011,X
82:E6E4   8  16   REP #$20
82:E6E6  16  16   LDA $05
82:E6E8  16  16   STA $0005,X
82:E6EB  16  16   LDA $08
82:E6ED  16  16   STA $0008,X
82:E6F0  16  16   SEP #$30          ; Restore both classes to bytes.
82:E6F2   8   8   RTS
```

### 82:820B

Propagate carry for X and borrow for Y into the third bytes.

```asm
; Source    M   X   Instruction       Interpretation
82:820B  16   8   REP #$21
82:820D  16   8   LDA $04
82:820F  16   8   ADC $1A           ; Add the signed 8.8 X velocity to the low 16 position bits.
82:8211  16   8   STA $04
82:8213  16   8   SEP #$20
82:8215   8   8   LDA #$00
82:8217   8   8   BIT $1B           ; The velocity sign selects $00 or $FF without losing carry.
82:8219   8   8   BPL $82:821C
82:821B   8   8   DEC A
82:821C   8   8   ADC $06           ; Extend the signed addition through the high X byte.
82:821E   8   8   STA $06
82:8220   8   8   REP #$20
82:8222  16   8   SEC
82:8223  16   8   LDA $07
82:8225  16   8   SBC $1C           ; Subtract vertical velocity from the low 16 Y bits. Positive velocity moves upward.
82:8227  16   8   STA $07
82:8229  16   8   SEP #$20
82:822B   8   8   STZ $0000
82:822E   8   8   BIT $1D           ; Build the sign extension in scratch while preserving borrow.
82:8230   8   8   BPL $82:8235
82:8232   8   8   DEC $0000
82:8235   8   8   LDA $09
82:8237   8   8   SBC $0000         ; Complete the 24-bit subtraction.
82:823A   8   8   STA $09
82:823C   8   8   PLP               ; Restore caller status.
```

### 82:823D

Return from the shared integrator.

```asm
; Source    M   X   Instruction       Interpretation
82:823D   8   8   RTL               ; The saved caller had byte A and indices.
```

### 82:80B4

Keep a separate submission rectangle inside the retention bounds.

```asm
; Source    M   X   Instruction       Interpretation
82:80B4   8   8   REP #$20
82:80B6  16   8   SEC
82:80B7  16   8   LDA $05
82:80B9  16   8   SBC $1E4D
82:80BC  16   8   CLC
82:80BD  16   8   ADC #$0020
82:80C0  16   8   CMP #$0140        ; Accept relative X from -32 through +287.
82:80C3  16   8   BCS $82:80D4
82:80C5  16   8   SEC
82:80C6  16   8   LDA $08
82:80C8  16   8   SBC $1E50
82:80CB  16   8   CLC
82:80CC  16   8   ADC #$0010
82:80CF  16   8   CMP #$0100        ; Accept relative Y from -16 through +239.
82:80D2  16   8   BCC $82:80D9
82:80D4  16   8   SEP #$20
82:80D6   8   8   STZ $0E           ; Outside this inner rectangle clear +$0E but keep the slot alive.
82:80D8   8   8   RTL
```

### 82:80D9

Mark the slot and select the presentation handler.

```asm
; Source    M   X   Instruction       Interpretation
82:80D9  16   8   SEP #$20
82:80DB   8   8   LDA #$81
82:80DD   8   8   STA $0E           ; Write $81 to +$0E.
82:80DF   8   8   SEP #$30
82:80E1   8   8   LDX $12           ; Use +$12 as a byte offset. A negative value selects $0A.
82:80E3   8   8   BPL $82:80E7
82:80E5   8   8   LDX #$0A
82:80E7   8   8   JMP ($80EA,X)     ; Hand off to the shared presentation dispatch.
```

## Sources

- `docs/parity/native-code/x1/x1-actor-amenhopper.md`
- `docs/parity/native-code/x1/x1-actor-batton-bone.md`
- `EnemyExtractor/Cpu65816.cs`
- `tools/parity/test_x1_bee_capacity.py`
- `tools/parity/native_bee_capacity.py`
- `docs/parity/x1-intro/bee-blader.csv`
- `XSharp.Bosses.X1/BeeBlader.cs`
- `XSharp.Bosses.X1/BeeBladerDeck.cs`
- `XSharp.Bosses.X1/BeeBladerMotion.cs`
- `XSharp.Bosses.X1/HighwayImpactDebrisMotion.cs`

## Open questions

- This CPU probe reuses the controlled camera, collision and clock boundaries of x1-event-1b. It confirms the DBR $86 reads at their use sites. The queued register values, actual graphics submission and visible output during ordinary play need a separate capture.
- BeeBlader.LandDeck requests two independent effects then a descending $24 burst. The separate capacity comparison uses the real callbacks and the large pools. It does not run the small-effect renderer or establish how often the 31-record pool fills in an unmodified fight.
