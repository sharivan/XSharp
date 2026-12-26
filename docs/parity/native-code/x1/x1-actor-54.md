# X1 — Snowball growth, terrain samples and delayed breakup

X1 USA 1.0, headerless SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. Type 3 ID $54 selects Snowball at $87:E037. In X1/08.xlevel, the five decimal tuples (stage, event index, ID, subtype, X, Y) are (8,75,84,0,6463,623), (8,79,84,0,6873,557), (8,80,84,0,7057,498), (8,82,84,0,7226,431) and (8,84,84,0,7280,408). All have match 0 and flags 4. The controller admits placements at or to the right of the player. It reads the preceding terrain result during movement, resolves new terrain before contact and schedules breakup on a left wall or a negative weapon response. The terrain helpers store lateral samples at +$2D and vertical samples at +$2E. The existing receipt labels +$30 and +$2F as side and below, but these are a weapon-receiver gate and a vertical-probe modifier on the reviewed paths.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Regular slot at $0E68 + $40 * i, 0 <= i < 15 | +$01 | 1 | Even primary offset. Zero admits the actor, two updates it, four emits fragments and retires it. | `87:E03B`, `87:E088`, `87:E104` |
| Regular slot at $0E68 + $40 * i, 0 <= i < 15 | +$02 | 1 | Motion offset zero for falling or two for rolling. The terrain mask can switch the next update between them. | `87:E08A`, `87:E0E3`, `87:E141`, `87:E181` |
| Regular slot at $0E68 + $40 * i, 0 <= i < 15 | +$05 | 2 | Integer X in pixels. The preceding byte +$04 is a separate fraction. Child stores copy only the integer. | `87:E048`, `87:E1AF`, `87:E213` |
| Regular slot at $0E68 + $40 * i, 0 <= i < 15 | +$08 | 2 | Integer Y in pixels, with fraction at +$07. Growth applies integer shifts before terrain processing. | `87:E0B2`, `87:E0CE`, `87:E218` |
| Regular slot at $0E68 + $40 * i, 0 <= i < 15 | +$0E | 1 | Previous visibility. Dispatch clears bit 7. A zero remainder prevents weapon checks. | `80:D554`, `84:9B51`, `84:9B53` |
| Regular slot at $0E68 + $40 * i, 0 <= i < 15 | +$1A | 2 | Horizontal velocity in signed 8.8 pixels per update. Initial value -128 subpixels. The unsigned rolling cap is applied before acceleration. | `87:E075`, `87:E169`, `87:E173` |
| Regular slot at $0E68 + $40 * i, 0 <= i < 15 | +$1C | 2 | Upward velocity in signed 8.8 pixels per update. Negative values move down. A fast landing stores half the negated value. | `87:E077`, `87:E121`, `87:E14C`, `87:E155`, `87:E187` |
| Regular slot at $0E68 + $40 * i, 0 <= i < 15 | +$1E | 2 | Separate byte magnitudes for vertical gravity and leftward acceleration, initially $40 and $0C. | `87:E06A`, `87:E06E`, `87:E131`, `87:E177` |
| Regular slot at $0E68 + $40 * i, 0 <= i < 15 | +$20 | 2 | Same-bank descriptor address. DBR $86 gives $D439, $D443 or $D44D. No index calculation is required on growth. | `87:E07C`, `87:E0B7`, `87:E0D3`, `84:91C2` |
| ROM at DBR $86 | $D439 | 30 | Three ten-byte descriptors. Combat center offsets are zero. Half widths and heights at bytes 2 and 3 are 8, 11 or 14. Terrain bytes 5 to 9 encode center X zero, center Y 8, 4 or 0, matching half extents and inset 8. | `87:E07C`, `87:E0B7`, `87:E0D3`, `84:92BB`, `84:92CA`, `84:925D`, `84:9261` |
| Regular slot at $0E68 + $40 * i, 0 <= i < 15 | +$26 | 1 | Contact damage increases from one to two to three independently of health. | `87:E062`, `87:E0BD`, `87:E0D9` |
| Regular slot at $0E68 + $40 * i, 0 <= i < 15 | +$27 | 1 | Health starts at four. The ordinary receiver masks bit 7 before subtraction. | `87:E066`, `84:9B49`, `84:9E69`, `84:9E94` |
| Regular slot at $0E68 + $40 * i, 0 <= i < 15 | +$2B | 1 | Terrain contact flags. Bit 2 is the preceding floor result during motion. Bit 1 is evaluated after fresh terrain processing for left-wall breakup. | `87:E090`, `87:E139`, `87:E17B`, `84:91D3`, `87:E0F0` |
| Regular slot at $0E68 + $40 * i, 0 <= i < 15 | +$2D | 1 | Unmasked lateral terrain result written before masking the class to six bits. | `84:9315`, `84:9320`, `84:9324` |
| Regular slot at $0E68 + $40 * i, 0 <= i < 15 | +$2E | 1 | Vertical sample code written by upper and lower probes. Different from the extension flag at +$2F. | `84:9484`, `84:95D3`, `84:95D7` |
| Regular slot at $0E68 + $40 * i, 0 <= i < 15 | +$2F | 1 | Zero permits a four- or six-pixel vertical probe extension. Nonzero suppresses it. | `87:E092`, `84:924F`, `84:9253` |
| Regular slot at $0E68 + $40 * i, 0 <= i < 15 | +$30 | 1 | Cleared initially. A nonzero value skips projectile scanning in the shared receiver. | `87:E094`, `84:9B4D`, `84:9B4F` |
| Regular slot at $0E68 + $40 * i, 0 <= i < 15 | +$33 | 1 | Growth step independent of visible size. At breakup the byte is overwritten with 6 + 2 * (step & 3), then decremented per admitted child. | `87:E08C`, `87:E09F`, `87:E1C7`, `87:E1CE`, `87:E22A` |
| Regular slot at $0E68 + $40 * i, 0 <= i < 15 | +$34 | 1 | Accumulated grounded rolling visits. Dust checks precede the increment. Equality with 28 is consumed at active entry. | `87:E097`, `87:E09D`, `87:E18F`, `87:E1C2` |
| Regular slot at $0E68 + $40 * i, 0 <= i < 15 | +$35 | 1 | Saved attribute bits $0E restored with TSB at every primary dispatch. | `87:E037`, `87:E039`, `87:E05E`, `87:E10B` |
| Small slot at $1928 + $20 * i, 0 <= i < 31 | +$0A | 2 | ID then subtype. Dust uses $10 and $27. Fragments use $2B and $48 through $4B. Their bit 7 stays clear before replacement by the parity mask. | `87:E1A0`, `87:E1A5`, `87:E1DB`, `87:E1EF`, `83:F980`, `83:F9AC` |
| Small slot at $1928 + $20 * i, 0 <= i < 31 | +$1A | 6 | Signed 8.8 horizontal and upward words followed by gravity $40 and zero horizontal acceleration. This setup persists through fragment initialization. | `87:E202`, `87:E210`, `87:E222`, `87:E227`, `83:F982` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F99B` | `6B FB` | `80` | `80:FB6B` | `80:D55A` | Regular actor $54 bridge. |
| `87:E040` | `46 E0` | `87` | `87:E046` | `87:E03D` | Primary offset zero for admission. |
| `87:E042` | `97 E0` | `87` | `87:E097` | `87:E03D` | Primary offset two for active updates. |
| `87:E044` | `C5 E1` | `87` | `87:E1C5` | `87:E03D` | Primary offset four for breakup. |
| `87:E11B` | `1F E1` | `87` | `87:E11F` | `87:E0E5` | Motion offset zero for falling. |
| `87:E11D` | `67 E1` | `87` | `87:E167` | `87:E0E5` | Motion offset two for rolling. |
| `80:F3EF` | `A7 F4` | `80` | `80:F4A7` | `80:D36F` | Dust child selector in the small-pool table. |
| `80:F425` | `22 F5` | `80` | `80:F522` | `80:D36F` | Fragment selector in the small-pool table. |
| `80:FB6C` | `37 E0 87` | encoded | `87:E037` | `80:FB6B` | Long call to Snowball. |
| `80:F4A8` | `9E ED 82` | encoded | `82:ED9E` | `80:F4A7` | Dust initialization and update. |
| `80:F523` | `45 F9 83` | encoded | `83:F945` | `80:F522` | Shared fragment body. |
| `87:E0ED` | `BE 91 84` | encoded | `84:91BE` | `87:E0EC` | Resolve terrain after movement or resize. |
| `87:E0FB` | `43 9B 84` | encoded | `84:9B43` | `87:E0FA` | Weapon receiver after player contact. |
| `87:E196` | `D3 82 82` | encoded | `82:82D3` | `87:E195` | Optional dust allocation. |
| `87:E1D1` | `D3 82 82` | encoded | `82:82D3` | `87:E1D0` | Reserve before each group of three draws. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D550

Regular enemy dispatch. The ordinary loop at $80:D500 steps through fifteen $40-byte records from $0E68. SEP at $80:D506 sets byte indexes. This local SEP normalizes A after the word position snapshot.

```asm
; Source    M   X   Instruction       Interpretation
80:D550  16   8   SEP #$20          ; Return to byte A. The alternate scan can enter with A already narrow.
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E           ; Clear bit 7 of the previous visibility byte before the actor runs.
80:D556   8   8   LDA $0A           ; Read the regular enemy selector at +$0A.
80:D558   8   8   ASL A             ; Double ID $54 to form the byte offset $A8.
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; Read a bank $80 word from $F8F3 plus X. Slot $F99B resolves to $FB6B.
```

### 80:FB6B

Bridge from the regular enemy scan to Snowball.

```asm
; Source    M   X   Instruction       Interpretation
80:FB6B   8   8   JSL $87E037       ; Call $87:E037 with D at the selected record and byte register widths.
80:FB6F   8   8   RTS               ; Return to the scanner. Widths shown follow the initialization path. RTS has no width-dependent operand on other exits.
```

### 87:E037

Refresh attributes before selecting a primary routine.

```asm
; Source    M   X   Instruction       Interpretation
87:E037   8   8   LDA $35           ; Read the cached attribute mask, including on the first visit.
87:E039   8   8   TSB $11           ; OR these bits into the actor attributes. This can restore the bits cleared after a nonlethal response.
87:E03B   8   8   LDX $01           ; Read the primary byte offset.
87:E03D   8   8   JMP ($E040,X)     ; Jump through three bank $87 words for initialization, active updates and breakup. No local range check.
```

### 87:E046

Accept only placements at or to the right of the integer player X.

```asm
; Source    M   X   Instruction       Interpretation
87:E046   8   8   REP #$20          ; Use a word subtraction with carry preset.
87:E048  16   8   LDA $05
87:E04A  16   8   SEC
87:E04B  16   8   SBC $0BAD         ; Subtract player X from the slot X.
87:E04E  16   8   SEP #$20
87:E050   8   8   BCS $87:E056      ; No borrow admits equality as well as larger unsigned coordinates. SEP preserves carry.
87:E052   8   8   JML $828387       ; On rejection use the linked-slot release at $82:8387. No growth or allocation occurs.
```

### 87:E056

Initialize the small body and return without moving or drawing.

```asm
; Source    M   X   Instruction       Interpretation
87:E056   8   8   JSL $82827D       ; The common initializer writes resistance row three and resets the motion words. The actor does not override that row.
87:E05A   8   8   LDA $11
87:E05C   8   8   AND #$0E
87:E05E   8   8   STA $35           ; Cache only attribute bits 1 through 3.
87:E060   8   8   LDA #$01
87:E062   8   8   STA $26           ; Set contact damage to one.
87:E064   8   8   LDA #$04
87:E066   8   8   STA $27           ; Start with four HP. Later size transitions do not refill health.
87:E068   8   8   LDA #$0C
87:E06A   8   8   STA $1F           ; Set horizontal acceleration magnitude to 12 subpixels per update squared.
87:E06C   8   8   LDA #$40
87:E06E   8   8   STA $1E           ; Set gravity to 64 in the same units.
87:E070   8   8   REP #$20          ; Use word stores for signed 8.8 velocities and the box pointer.
87:E072  16   8   LDA #$FF80
87:E075  16   8   STA $1A           ; Initial horizontal velocity is -128 subpixels per update.
87:E077  16   8   STZ $1C           ; Start with zero upward speed.
87:E079  16   8   LDA #$D439
87:E07C  16   8   STA $20           ; Point at the small descriptor in DBR $86.
87:E07E  16   8   SEP #$20          ; Use byte A for selector and state fields.
87:E080   8   8   LDA #$00
87:E082   8   8   JSL $848F07       ; Initialize program zero. The selector service saves and restores caller status.
87:E086   8   8   LDA #$02
87:E088   8   8   STA $01           ; Primary offset two selects normal processing.
87:E08A   8   8   STZ $02           ; Start in falling motion at secondary offset zero.
87:E08C   8   8   STZ $33           ; Clear the growth counter.
87:E08E   8   8   STZ $34           ; Clear the grounded rolling count.
87:E090   8   8   STZ $2B           ; Clear the contact mask used by the next movement pass.
87:E092   8   8   STZ $2F           ; Clear the vertical-probe modifier. The sampled vertical code is stored separately.
87:E094   8   8   STZ $30           ; Clear the local weapon admission gate.
87:E096   8   8   RTL               ; End the initialization visit here.
```

### 87:E097

Check the grounded count before movement and handle the first growth transition.

```asm
; Source    M   X   Instruction       Interpretation
87:E097   8   8   LDA $34
87:E099   8   8   CMP #$1C          ; Compare the byte count with exactly 28.
87:E09B   8   8   BNE $87:E0E3      ; Any other value enters the normal movement path.
87:E09D   8   8   STZ $34           ; Reset the count even after both visible growth transitions have already occurred.
87:E09F   8   8   INC $33           ; Increment the independent growth byte modulo 256.
87:E0A1   8   8   LDA $33
87:E0A3   8   8   CMP #$02
87:E0A5   8   8   BEQ $87:E0C7      ; Growth value two selects the second transition.
87:E0A7   8   8   CMP #$01
87:E0A9   8   8   BNE $87:E0E3      ; Values other than one or two still run normal movement on this visit.
87:E0AB   8   8   REP #$21          ; REP clears both M and carry.
87:E0AD  16   8   LDA $08
87:E0AF  16   8   SBC #$0003        ; SBC with clear carry subtracts four from integer Y.
87:E0B2  16   8   STA $08           ; Store only the integer portion, retaining the fraction.
87:E0B4  16   8   LDA #$D443
87:E0B7  16   8   STA $20           ; Select the ten-byte medium descriptor at $86:D443.
87:E0B9  16   8   SEP #$20
87:E0BB   8   8   LDA #$02
87:E0BD   8   8   STA $26           ; Raise contact damage to two.
87:E0BF   8   8   LDA #$01
87:E0C1   8   8   JSL $848F07       ; Initialize the medium program.
87:E0C5   8   8   BRA $87:E0EC      ; Skip both movement and the animation clock, but still resolve current terrain.
```

### 87:E0C7

Apply the second size transition.

```asm
; Source    M   X   Instruction       Interpretation
87:E0C7   8   8   REP #$21          ; Again widen A while clearing carry.
87:E0C9  16   8   LDA $08
87:E0CB  16   8   SBC #$0007        ; The extra borrow subtracts eight from the integer coordinate.
87:E0CE  16   8   STA $08           ; Commit the upward shift.
87:E0D0  16   8   LDA #$D44D
87:E0D3  16   8   STA $20           ; Select the large descriptor at $86:D44D.
87:E0D5  16   8   SEP #$20
87:E0D7   8   8   LDA #$03
87:E0D9   8   8   STA $26           ; Contact damage becomes three.
87:E0DB   8   8   LDA #$02
87:E0DD   8   8   JSL $848F07       ; Initialize program two.
87:E0E1   8   8   BRA $87:E0EC      ; Continue with terrain resolution only.
```

### 87:E0E3

Resolve movement and combat in a fixed order. Resize branches enter at $87:E0EC.

```asm
; Source    M   X   Instruction       Interpretation
87:E0E3   8   8   LDX $02           ; Use secondary offset zero for falling or two for rolling.
87:E0E5   8   8   JSR ($E11B,X)     ; Both motion handlers return with byte widths. They inspect the previous terrain flags.
87:E0E8   8   8   JSL $848EEA       ; Advance the existing program after motion.
87:E0EC   8   8   JSL $8491BE       ; Resolve terrain via $84:91BE. Horizontal processing precedes vertical and the service restores caller status.
87:E0F0   8   8   LDA $2B           ; Now read the newly resolved contact mask.
87:E0F2   8   8   BIT #$02
87:E0F4   8   8   BNE $87:E102      ; Bit 1 indicates a left wall. Skip both combat calls and schedule breakup.
87:E0F6   8   8   JSL $849B03       ; Run player contact before the weapon receiver. The shared service also checks prior visibility.
87:E0FA   8   8   JSL $849B43       ; The weapon service returns zero for no response, a positive ordinary hit or a negative destruction result.
87:E0FE   8   8   BEQ $87:E10D      ; Zero goes directly to camera handling.
87:E100   8   8   BPL $87:E109      ; A nonnegative nonzero result clears selected attribute bits.
87:E102   8   8   LDA #$04
87:E104   8   8   STA $01           ; A negative weapon result or left wall selects primary offset four.
87:E106   8   8   STZ $02           ; Reset motion offset.
87:E108   8   8   RTL               ; Return before drawing or allocating fragments. The next admitted dispatch enters breakup.
```

### 87:E109

Nonlethal response and body retirement.

```asm
; Source    M   X   Instruction       Interpretation
87:E109   8   8   LDA #$0E
87:E10B   8   8   TRB $11           ; Clear bits 1 through 3 for this visit. The entry TSB can set them again on the next visit.
87:E10D   8   8   JSL $82806E       ; Unsigned checks use camera-relative X plus 64 below 384 and Y plus 64 below 352.
87:E111   8   8   BCC $87:E117      ; Inside both margins proceeds to the narrower visibility check.
87:E113   8   8   JML $828387       ; Outside either margin releases the placement without breakup.
```

### 87:E117

Draw eligibility is distinct from retirement.

```asm
; Source    M   X   Instruction       Interpretation
87:E117   8   8   JML $8280B4       ; The final service accepts relative X from -32 through 287 and Y from -16 through 239.
```

### 87:E11F

Falling uses a signed velocity guard followed by an unsigned comparison.

```asm
; Source    M   X   Instruction       Interpretation
87:E11F   8   8   REP #$20
87:E121  16   8   LDA $1C
87:E123  16   8   BPL $87:E12F      ; Nonnegative upward speed bypasses the downward limit.
87:E125  16   8   CMP #$F800
87:E128  16   8   BCS $87:E12F      ; Negative speeds at least $F800 in unsigned order also bypass the correction. Exactly -2048 can receive another gravity step.
87:E12A  16   8   LDA #$F840
87:E12D  16   8   STA $1C           ; Replace a more negative value by $F840 before gravity.
87:E12F  16   8   SEP #$20
87:E131   8   8   JSL $8281E8       ; Subtract gravity, then add horizontal velocity to X and subtract upward speed from Y. The helper restores status.
87:E135   8   8   LDA $1D
87:E137   8   8   BPL $87:E164      ; If the updated velocity is nonnegative, no landing response is possible here.
87:E139   8   8   LDA $2B
87:E13B   8   8   BIT #$04
87:E13D   8   8   BEQ $87:E164      ; Bit 2 of the preceding contact mask must also indicate floor contact.
87:E13F   8   8   LDA #$02
87:E141   8   8   STA $02           ; Select rolling for the next motion visit.
87:E143   8   8   REP #$20
87:E145  16   8   LDA $1C
87:E147  16   8   CMP #$FC00        ; Compare the negative speed with -1024 in unsigned word order.
87:E14A  16   8   BCC $87:E150      ; Strictly faster downward motion selects a rebound.
87:E14C  16   8   STZ $1C           ; Clear stored vertical velocity without changing A. The impact comparison still sees the incoming word.
87:E14E  16   8   BRA $87:E157      ; Join the impact test.
```

### 87:E150

Convert a fast fall into a positive rebound and test for a hard impact.

```asm
; Source    M   X   Instruction       Interpretation
87:E150  16   8   EOR #$FFFF
87:E153  16   8   INC A             ; Complete the negation of the negative velocity.
87:E154  16   8   LSR A             ; Take half the magnitude with truncation.
87:E155  16   8   STA $1C           ; Store the rebound for the following update.
87:E157  16   8   CMP #$FD00        ; On a stopped landing A is still the old negative value. On a rebound A is positive and below $FD00 in unsigned order.
87:E15A  16   8   BCS $87:E164      ; Skip the request for incoming downward speeds up to and including 768 subpixels per update.
87:E15C  16   8   SEP #$20
87:E15E   8   8   LDA #$57
87:E160   8   8   JSL $8088A2       ; Make one impact request. This is separate from the later breakup path.
```

### 87:E164

Shared falling exit.

```asm
; Source    M   X   Instruction       Interpretation
87:E164   8   8   SEP #$20          ; Normalize A to byte mode. The no-impact branch from $87:E15A can also arrive with word A.
87:E166   8   8   RTS
```

### 87:E167

Rolling accelerates before evaluating previous floor support.

```asm
; Source    M   X   Instruction       Interpretation
87:E167   8   8   REP #$20
87:E169  16   8   LDA $1A
87:E16B  16   8   CMP #$FC00        ; Unsigned comparison with $FC00. There is no sign precheck on this path.
87:E16E  16   8   BCS $87:E175      ; Values at or above $FC00 retain their current word.
87:E170  16   8   LDA #$FC18
87:E173  16   8   STA $1A           ; Otherwise reset the word to $FC18 before subtracting 12.
87:E175  16   8   SEP #$20
87:E177   8   8   JSL $828174       ; Subtract gravity and horizontal acceleration before moving. With uninterrupted rolling, the limiting speed magnitudes repeat 1036, 1012 and 1024.
87:E17B   8   8   LDA $2B
87:E17D   8   8   BIT #$04
87:E17F   8   8   BNE $87:E185      ; Previous floor bit set allows the grounded work.
87:E181   8   8   STZ $02           ; Losing support switches to falling without resetting accumulated grounded visits.
87:E183   8   8   BRA $87:E1C4      ; Return without incrementing the grounded count.
```

### 87:E185

Count grounded rolling visits independently of dust allocation.

```asm
; Source    M   X   Instruction       Interpretation
87:E185   8   8   REP #$10          ; Use word X and byte A.
87:E187   8  16   LDX $1C
87:E189   8  16   BPL $87:E18F      ; Keep upward motion when its sign is clear.
87:E18B   8  16   STZ $1C           ; Clear the low byte of a negative vertical speed.
87:E18D   8  16   STZ $1D           ; Clear its high byte too.
87:E18F   8  16   LDA $34
87:E191   8  16   AND #$03          ; Inspect the two low bits of the preincrement count.
87:E193   8  16   BNE $87:E1C0      ; Try dust only at multiples of four, including zero.
87:E195   8  16   JSL $8282D3       ; Reserve the first free record in the 31-slot small pool. The helper returns byte A and word X.
87:E199   8  16   BNE $87:E1C0      ; A failed reservation still counts this grounded visit.
87:E19B   8  16   INC $0000,X       ; Mark the child occupied.
87:E19E   8  16   LDA #$10
87:E1A0   8  16   STA $000A,X       ; Assign small actor $10.
87:E1A3   8  16   LDA #$27
87:E1A5   8  16   STA $000B,X       ; Assign subtype $27.
87:E1A8   8  16   LDA $11
87:E1AA   8  16   STA $0011,X       ; Copy the current body attribute byte.
87:E1AD   8  16   REP #$21          ; Widen A and clear carry for the offset calculation.
87:E1AF  16  16   LDA $05
87:E1B1  16  16   ADC #$0010
87:E1B4  16  16   STA $0005,X       ; Store child integer X equal to body X plus 16.
87:E1B7  16  16   LDA $08
87:E1B9  16  16   CLC
87:E1BA  16  16   ADC #$0004
87:E1BD  16  16   STA $0008,X       ; Store child integer Y equal to body Y plus four.
87:E1C0  16  16   SEP #$30          ; Normalize A and indexes. Failed and skipped requests arrive here with byte A.
87:E1C2   8   8   INC $34           ; Increment on all grounded rolling visits. A new value of 28 is consumed only at the next active entry.
87:E1C4   8   8   RTS
```

### 87:E1C5

Breakup reserves each small child before its three random draws. A failed reservation ends the loop.

```asm
; Source    M   X   Instruction       Interpretation
87:E1C5   8   8   REP #$10          ; Keep A narrow and widen indexes for addressing the small pool.
87:E1C7   8  16   LDA $33
87:E1C9   8  16   AND #$03          ; Retain the low two growth bits. The counter keeps advancing after the second size change.
87:E1CB   8  16   ASL A             ; Doubling zero through three always clears carry.
87:E1CC   8  16   ADC #$06          ; Add six for 6, 8, 10 or 12 requested fragments.
87:E1CE   8  16   STA $33           ; Reuse the growth byte as the remaining loop count.
87:E1D0   8  16   JSL $8282D3       ; Reserve a small slot before consuming any random values for this fragment.
87:E1D4   8  16   BNE $87:E22E      ; On failure stop immediately and continue with the common final request.
87:E1D6   8  16   INC $0000,X       ; Set the first byte of the reserved record.
87:E1D9   8  16   LDA #$2B
87:E1DB   8  16   STA $000A,X       ; Select small actor $2B.
87:E1DE   8  16   LDA $11
87:E1E0   8  16   STA $0011,X       ; Copy the body attribute byte.
87:E1E3   8  16   JSL $849086       ; The random service preserves status. In byte mode the hidden B byte still holds the low byte of three times the old seed.
87:E1E7   8  16   LDA #$00
87:E1E9   8  16   XBA               ; Exchange the zeroed low byte with B before selecting the variant.
87:E1EA   8  16   AND #$03
87:E1EC   8  16   CLC
87:E1ED   8  16   ADC #$48          ; Add $48 to two retained bits.
87:E1EF   8  16   STA $000B,X       ; The subtype range $48 through $4B has bit 7 clear. The fragment initializer therefore preserves the velocities assigned below.
87:E1F2   8  16   REP #$20          ; Use word A for the other two draws.
87:E1F4  16  16   JSL $849086       ; Second draw supplies horizontal motion.
87:E1F8  16  16   AND #$07FF        ; Take eleven bits of the returned accumulator.
87:E1FB  16  16   LSR A             ; Use bit zero for the sign and the other ten bits for magnitude.
87:E1FC  16  16   BCC $87:E202      ; A clear low bit keeps the magnitude positive or zero.
87:E1FE  16  16   EOR #$FFFF
87:E201  16  16   INC A             ; Complete the negative branch by incrementing the complement.
87:E202  16  16   STA $001A,X       ; Store signed horizontal motion in the range -1023 through 1023 subpixels per update.
87:E205  16  16   JSL $849086       ; Third draw supplies initial upward motion.
87:E209  16  16   AND #$03FF
87:E20C  16  16   CLC
87:E20D  16  16   ADC #$0200
87:E210  16  16   STA $001C,X       ; Ten masked bits plus 512 yield 512 through 1535 upward subpixels per update.
87:E213  16  16   LDA $05
87:E215  16  16   STA $0005,X       ; Copy only the integer X coordinate.
87:E218  16  16   LDA $08
87:E21A  16  16   STA $0008,X       ; Copy only the integer Y coordinate.
87:E21D  16  16   STZ $000C,X       ; Clear the optional child bounce-height word.
87:E220  16  16   SEP #$20          ; Return to byte A for the acceleration fields.
87:E222   8  16   STZ $001F,X       ; The fragment has zero horizontal acceleration.
87:E225   8  16   LDA #$40
87:E227   8  16   STA $001E,X       ; Set gravity to 64 subpixels per update squared.
87:E22A   8  16   DEC $33           ; Count only completed allocations.
87:E22C   8  16   BNE $87:E1D0      ; Repeat for another child while any are outstanding.
87:E22E   8  16   SEP #$30          ; Both completion and exhaustion restore byte widths.
87:E230   8   8   LDA #$57
87:E232   8   8   JSL $8088A2       ; Issue one final breakup request even when no child was available.
87:E236   8   8   JML $828387       ; Clear the linked placement if present and release the body. The children have no stored parent link here.
```

### 84:91BE

Terrain call context. Once D becomes zero, indexed direct-page accesses address actor fields through X.

```asm
; Source    M   X   Instruction       Interpretation
84:91BE   8   8   PHP
84:91BF   8   8   PHD               ; Preserve the caller direct page.
84:91C0   8   8   REP #$30          ; Use word registers for the pointer and actor address.
84:91C2  16  16   LDA $20
84:91C4  16  16   BEQ $84:91DB      ; Skip both axes if the descriptor is null.
84:91C6  16  16   TDC
84:91C7  16  16   TAX               ; X now contains the original slot base.
84:91C8  16  16   LDA #$0000
84:91CB  16  16   TCD               ; Install direct page zero so +$2D,X and +$2E,X are actor bytes and unindexed scratch is separate.
84:91CC  16  16   STZ $14           ; Clear work scratch.
84:91CE  16  16   LDA $2B,X
84:91D0  16  16   AND #$FF00        ; Preserve the high byte adjacent to the contact mask.
84:91D3  16  16   STA $2B,X         ; Clear only the low contact byte in the slot.
84:91D5  16  16   JSR $92AC         ; Run horizontal probes first. Their shared return at $84:9305 restores word registers.
84:91D8  16  16   JSR $91ED         ; Run vertical probes next.
84:91DB  16  16   PLD               ; Restore the direct page.
84:91DC  16  16   PLP               ; Restore the byte widths of the Snowball caller.
```

### 84:91DD

Return from the terrain service.

```asm
; Source    M   X   Instruction       Interpretation
84:91DD   8   8   RTL               ; The actor can now read the newly calculated +$2B.
```

### 84:92AC

First lateral probe uses displacement rather than stored velocity.

```asm
; Source    M   X   Instruction       Interpretation
84:92AC  16  16   REP #$30
84:92AE  16  16   LDA $05,X
84:92B0  16  16   SEC
84:92B1  16  16   SBC $22,X         ; Subtract the previous integer X snapshot.
84:92B3  16  16   STA $00           ; Store the displacement word in scratch.
84:92B5  16  16   SEP #$20
84:92B7   8  16   BEQ $84:9305      ; An unchanged integer coordinate skips horizontal probes. SEP preserved the zero flag.
84:92B9   8  16   LDY $20,X         ; Y addresses the selected descriptor in DBR $86.
84:92BB   8  16   LDA $0005,Y       ; Read the terrain center X offset at descriptor byte five.
84:92BE   8  16   BIT $11,X
84:92C0   8  16   BVC $84:92C5      ; Skip mirroring if actor attribute bit 6 is clear.
84:92C2   8  16   EOR #$FF
84:92C4   8  16   INC A
84:92C5   8  16   BIT $00           ; Inspect the sign of the low displacement byte.
84:92C7   8  16   BPL $84:92CF      ; A nonnegative sign adds the half width.
84:92C9   8  16   SEC
84:92CA   8  16   SBC $0007,Y       ; For left movement subtract the half width at descriptor byte seven.
84:92CD   8  16   BRA $84:92D3      ; Join the common sample setup.
```

### 84:92CF

Complete the first lateral probe.

```asm
; Source    M   X   Instruction       Interpretation
84:92CF   8  16   CLC
84:92D0   8  16   ADC $0007,Y       ; Add the half width on the rightward path.
84:92D3   8  16   STA $29,X         ; Set the actor probe X offset.
84:92D5   8  16   LDA $0006,Y
84:92D8   8  16   STA $2A,X         ; Set the probe Y offset to descriptor byte six.
84:92DA   8  16   JSR $9315         ; Read the first side sample. Further side probes use this same helper.
```

### 84:9315

Identify the lateral terrain byte before class dispatch.

```asm
; Source    M   X   Instruction       Interpretation
84:9315   8  16   JSR $90B3         ; Read the sampled terrain code via $84:90B3.
84:9318   8  16   LDY $05,X
84:931A   8  16   STY $10           ; Save integer X to absolute scratch through the zero direct page.
84:931C   8  16   LDY $08,X
84:931E   8  16   STY $12           ; Save integer Y similarly.
84:9320   8  16   STA $2D,X         ; Store the raw lateral sample in actor +$2D. The intervening index loads and stores leave A intact.
84:9322   8  16   STX $2C           ; Save the slot index in global scratch before reusing X.
84:9324   8  16   AND #$3F          ; Only after the store mask the terrain code to six bits.
```

### 84:91ED

Choose a vertical probe from the integer Y comparison.

```asm
; Source    M   X   Instruction       Interpretation
84:91ED  16  16   LDA $08,X
84:91EF  16  16   CMP $24,X         ; Compare current Y with the previous integer Y snapshot.
84:91F1  16  16   BEQ $84:91E5      ; An unchanged coordinate uses a separate velocity-dependent path.
84:91F3  16  16   BPL $84:9242      ; For a nonzero result with sign clear, branch to the bottom probes.
84:91F5  16  16   SEP #$20
84:91F7   8  16   LDY $20,X
84:91F9   8  16   LDA $0006,Y       ; Fetch the terrain center Y.
84:91FC   8  16   SEC
84:91FD   8  16   SBC $0008,Y       ; Subtract the terrain half height for the upper probe.
84:9200   8  16   STA $2A,X         ; Write the vertical probe offset.
84:9202   8  16   LDA $0005,Y
84:9205   8  16   BIT $11,X
84:9207   8  16   BVC $84:920C      ; Mirror the horizontal center only when bit 6 is set.
84:9209   8  16   EOR #$FF
84:920B   8  16   INC A
84:920C   8  16   STA $29,X         ; Write the horizontal probe offset.
84:920E   8  16   JSR $9473         ; Call the upper sample helper.
```

### 84:9473

Upper probes use the same vertical sample byte as lower probes.

```asm
; Source    M   X   Instruction       Interpretation
84:9473   8  16   LDA #$F7
84:9475   8  16   AND $2B,X
84:9477   8  16   STA $2B,X         ; Clear the ceiling bit before this sample.
84:9479   8  16   JSR $90B3         ; Fetch the terrain code.
84:947C   8  16   LDY $05,X
84:947E   8  16   STY $10           ; Save integer X in scratch.
84:9480   8  16   LDY $08,X
84:9482   8  16   STY $12           ; Save integer Y in scratch.
84:9484   8  16   STA $2E,X         ; Write the raw ceiling sample to +$2E.
```

### 84:9242

Select the vertical probe extension before querying the bottom center.

```asm
; Source    M   X   Instruction       Interpretation
84:9242  16  16   SEP #$20
84:9244   8  16   LDY #$0004        ; The default extension is four pixels.
84:9247   8  16   LDA $1F1C
84:924A   8  16   BEQ $84:924F      ; If $1F1C is zero keep the default.
84:924C   8  16   LDY #$0006        ; Otherwise use six pixels.
84:924F   8  16   LDA $2F,X         ; Read actor +$2F before the terrain lookup.
84:9251   8  16   BEQ $84:9256      ; Zero keeps the selected extension.
84:9253   8  16   LDY #$0000        ; Nonzero suppresses the extension entirely.
84:9256   8  16   TYA
84:9257   8  16   ORA #$80
84:9259   8  16   STA $08           ; Store the extension and the first-probe bit in scratch.
84:925B   8  16   LDY $20,X
84:925D   8  16   LDA $0006,Y
84:9260   8  16   CLC
84:9261   8  16   ADC $0008,Y       ; Add descriptor half height to terrain center Y.
84:9264   8  16   STA $2A,X         ; Set the base bottom offset.
84:9266   8  16   LDA $0005,Y
84:9269   8  16   BIT $11,X
84:926B   8  16   BVC $84:9270      ; Skip mirroring with attribute bit 6 clear.
84:926D   8  16   EOR #$FF
84:926F   8  16   INC A
84:9270   8  16   STA $29,X         ; Set the center X offset.
84:9272   8  16   JSR $95C4         ; Query this bottom probe.
```

### 84:95C4

Bottom probe records the unmasked sample.

```asm
; Source    M   X   Instruction       Interpretation
84:95C4   8  16   LDA $2A,X
84:95C6   8  16   PHA               ; Save the original vertical probe offset.
84:95C7   8  16   LDA $08
84:95C9   8  16   AND #$7F          ; Strip the high mode bit from the extension.
84:95CB   8  16   CLC
84:95CC   8  16   ADC $2A,X
84:95CE   8  16   STA $2A,X         ; Write the adjusted Y for this lookup.
84:95D0   8  16   JSR $90B3         ; Use the common terrain sampler.
84:95D3   8  16   STA $2E,X         ; Write the full bottom sample to +$2E, the same field used for the ceiling.
84:95D5   8  16   STA $18           ; Keep a separate scratch copy.
84:95D7   8  16   AND #$3F          ; Mask the low six class bits only after both writes.
```

### 84:9B43

Weapon receiver preconditions after the player contact service.

```asm
; Source    M   X   Instruction       Interpretation
84:9B43   8   8   REP #$10          ; Widen indexes for the projectile scan.
84:9B45   8  16   LDA $27
84:9B47   8  16   AND #$7F
84:9B49   8  16   STA $27           ; Retain the low seven health bits.
84:9B4B   8  16   BEQ $84:9B79      ; Zero health skips weapon admission.
84:9B4D   8  16   LDA $30           ; Read +$30 as an independent admission gate.
84:9B4F   8  16   BNE $84:9B79      ; A nonzero byte returns no result without scanning projectiles.
84:9B51   8  16   LDA $0E
84:9B53   8  16   BEQ $84:9B79      ; Residual visibility must also be nonzero.
```

### 84:9E69

Ordinary damage path after a successful weapon overlap. The row offset and column are already combined in Y.

```asm
; Source    M   X   Instruction       Interpretation
84:9E69   8  16   LDA $27
84:9E6B   8  16   AND #$7F          ; Use the seven-bit HP value.
84:9E6D   8  16   SEC
84:9E6E   8  16   SBC $EF37,Y       ; Subtract the selected damage. Row three at $86:EF3D holds offset $00A0 from $86:EF37, resolving to $86:EFD7.
84:9E71   8  16   BMI $84:9E94      ; A negative byte result enters the lethal path.
84:9E73   8  16   BEQ $84:9E94      ; Exactly zero also enters it.
```

### 84:9E94

Lethal response selects the negative return result on the ordinary path.

```asm
; Source    M   X   Instruction       Interpretation
84:9E94   8  16   STZ $27           ; Clear the health byte.
84:9E96   8  16   LDA #$FF
84:9E98   8  16   STA $0004         ; Set the saved response to $FF. The common tail saves this at $84:9EC0 and restores it to A at $84:9EE3 immediately before RTL.
84:9E9B   8  16   LDA #$06
84:9E9D   8  16   STA $0001,X       ; Update the attacking slot primary state.
84:9EA0   8  16   LDA #$80
84:9EA2   8  16   TSB $27           ; Set bit 7 of the defeated actor health byte. The low seven bits remain zero.
```

### 80:D36B

Identify the two child selectors in the separate small-pool scan.

```asm
; Source    M   X   Instruction       Interpretation
80:D36B   8   8   LDA $0A           ; Read the child ID. The scan established byte widths and D at a $20-byte slot.
80:D36D   8   8   ASL A             ; Double the ID to index the word directory.
80:D36E   8   8   TAX
80:D36F   8   8   JSR ($F3CF,X)     ; Select dust or a fragment using the program bank $80 table.
```

### 80:F4A7

Dust bridge for small ID $10.

```asm
; Source    M   X   Instruction       Interpretation
80:F4A7   8   8   JSL $82ED9E       ; The child reads subtype $27 at +$0B. The four-byte parameter stride gives $86:DDBD from $DD21 plus $9C.
80:F4AB   8   8   RTS               ; Return after the child dispatch.
```

### 80:F522

Debris bridge for small ID $2B.

```asm
; Source    M   X   Instruction       Interpretation
80:F522   8   8   JSL $83F945       ; The common debris initializer tests subtype bit 7 before deciding whether to replace motion.
80:F526   8   8   RTS               ; Return to the small-pool loop. RTS does not depend on the returned widths.
```

### 83:F97E

Fragment initialization has word indexes and byte A from $83:F955 before this test.

```asm
; Source    M   X   Instruction       Interpretation
83:F97E   8  16   REP #$20          ; Widen A so the BIT high byte comes from the subtype.
83:F980  16  16   BIT $0A           ; Read a word spanning child ID +$0A and variant +$0B.
83:F982  16  16   BPL $83:F9A3      ; All four Snowball variants leave bit 15 clear. Branch over both optional random speed calls and the gravity override.
```

### 83:F9A3

Convert the slot index into the later flicker selector.

```asm
; Source    M   X   Instruction       Interpretation
83:F9A3  16  16   TDC
83:F9A4  16  16   SEC
83:F9A5  16  16   SBC #$1928        ; Subtract the $1928 pool base from the child direct page.
83:F9A8  16  16   SEP #$20
83:F9AA   8  16   AND #$20          ; Bit 5 of this difference is the parity of a $20-byte slot index.
83:F9AC   8  16   STA $0B           ; Replace the subtype with this parity mask.
83:F9AE   8  16   LDA $E027,Y       ; The original parameter offset remains in Y for the final selector lookup.
83:F9B1   8  16   JML $848F07       ; Initialize the child program without changing the caller-provided velocities.
```

## Sources

- `docs/enemies/native/snowball-controller.md`
- `docs/enemies/native/snowball-controller-source.json`
- `tools/parity/extract_x1_snowball_controller.py`
- `XSharp.LevelSandbox/Assets/Levels/X1/08.xlevel`
- `XSharpShared/Engine/Enemies/X1/X1SnowballControl.cs`
- `XSharpShared/Engine/Enemies/X1/X1EnemyTerrain.cs`
- `XSharp/Engine/Entities/Enemies/Snowball/Snowball.cs`
- `XSharp/Engine/Entities/Sprite.cs`
- `XSharp/Engine/Entities/Enemies/Enemy.cs`
- `XSharp.Tests/X1SnowballControlTests.cs`

## Open questions

- The placement tuples were checked against the packaged native event array. They do not prove camera admission, simultaneous occupancy, or that a particular playthrough visits all five records.
- The mismatch in the source receipt is a field-label issue. X1EnemyTerrain carries Side, Below and Airborne as separate managed values. This review does not demonstrate a motion error in that resolver or require changing its arithmetic.
- Native primary four delays both lethal weapon and wall breakup until a later admitted dispatch. X1SnowballControl models the wall delay. For an accepted lethal hit, Sprite.ApplyHurt calls Break in the damage path, Enemy.OnBroke calls OnExplode and Snowball.OnExplode requests fragments there. No equivalent deferred weapon flag appears in the reviewed adapter. Relative engine frame timing and the complete shared receiver rules remain unmeasured.
- The shared helper can leave position fractions in recycled small slots. The managed host creates helpers at integral origins and only imposes the 31-slot cap in original-slot mode. No emulator, managed tests, full-stage timing or other revision was checked.
