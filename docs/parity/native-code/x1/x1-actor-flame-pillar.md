# X1 — Flame Pillar floor changes and warning slots

X1 USA 1.0, SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. The eight type 3 records with ID $47 in stage 04 match package indices 17,18,20,23,26,30,35,40. All have Y 933 and parameter zero. Each parameter becomes a mutable patch index. It persists through a complete descent and repeat wait. The first blocking sample starts a two-update pause. The pending change is committed without moving or probing again. A later blocking sample with a nonzero index commits immediately. Warning sparks consume two allocation attempts even on failure. Fragment emission instead stops on the first failure, drawing two RNG values only after each success. The surface effect leaves a slot address in the pillar, but no read of that link occurs in the ordinary cycle. Indexed data assumes DBR $86 as established at $80:801B..801E. Both ordinary dispatch loops select byte registers before looking up their program-bank words.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Pillar direct page | +$00 | 1 | Enemy occupancy in fifteen 64-byte slots at $0E68..$11E8. The ordinary pass skips zero. | `80:D508`, `80:D50A` |
| Pillar direct page | +$01 | 1 | Even phase offset. The shared initializer supplies 2 after startup. The ordinary cycle advances through 4 and 6 back to 2. Entry 8 is unresolved. | `87:BD70`, `87:BDF6`, `87:BEC5`, `87:BEEA` |
| Pillar direct page | +$05 | 2 | Integer center X in pixels, reused for floor changes, sparks and debris. | `87:BE83`, `87:BF70`, `87:C00E` |
| Pillar direct page | +$07 | 3 | Y with one fractional byte and two integer bytes. Culling and return reset replace the word at +$08 only. | `87:BD80`, `87:BD86`, `87:BD9F`, `87:BEE4` |
| Pillar direct page | +$0A | 1 | Type 3 enemy ID $47. Double this byte for the bank $80 dispatch table. | `80:D556`, `80:D558` |
| Pillar direct page | +$0B | 1 | Source parameter doubles as the next patch index. Initially zero for the eight stage 04 rows. Incremented after each submission and retained on return. | `87:BE76`, `87:BE97`, `87:BE9D`, `87:BEAB` |
| Pillar direct page | +$1C | 2 | Signed upward speed in 1/256 pixel per update. Launch $0100, acceleration stop at exactly $0200 and descent $FE00. | `87:BE03`, `87:BE4A`, `87:BEBF` |
| Pillar direct page | +$1E | 1 | Unsigned rise increment of 128 subpixels per update squared. | `87:BE09`, `87:BE53` |
| Pillar direct page | +$20 | 2 | Contact pointer into assumed data bank $86. The stored word selects a 14 by 61 pixel half-extent box centered on the moving actor. | `87:BDD6`, `87:BD7A` |
| Pillar direct page | +$29 | 2 | Signed byte offsets X and Y for the material probe. X is cleared before sampling, Y starts at -37. | `87:BDE9`, `87:BE60`, `87:BE62` |
| Pillar direct page | +$33 | 1 | Remaining wait. Initial count 48 and repeat count 90 both use the same post-decrement thresholds. | `87:BDED`, `87:BDF0`, `87:BE14`, `87:BEEE` |
| Pillar direct page | +$34 | 2 | Base integer Y, initialized to 1059 and reused for both unsigned height comparisons. | `87:BDE1`, `87:BEB2`, `87:BED8`, `87:BEE2` |
| Pillar direct page | +$36 | 2 | Temporary moving Y during the camera tests. Restored only if the record survives. | `87:BD82`, `87:BD9D` |
| Pillar direct page | +$38 | 2 | Original event Y, 933 on stage 04. Supplies the camera reference even when the active position is hidden. | `87:BDDA`, `87:BD84` |
| Pillar direct page | +$3A | 1 | Remaining spark attempts. Two selects the first origin, one the second. Decremented on failure as well as success. | `87:BE2B`, `87:BF37`, `87:BF93`, `87:BFDB` |
| Pillar direct page | +$3B | 2 | Low byte is the two-count pause. It is tested with a low-byte mask but decremented as a full word. Adjacent +$3C starts at zero. | `87:BDCD`, `87:BDCF`, `87:BE39`, `87:BE40`, `87:BE7C` |
| Pillar direct page | +$3D | 2 | Surface slot address, zero initially. A successful allocation stores X16. A failure or expiry does not clear this parent word here. | `87:BDE3`, `87:C048`, `87:C075` |
| WRAM | $1F96 | 1 | Bit 6 suppresses the hazard after its current phase returns. | `87:BD75`, `87:BD78` |
| Small effect slot at $1928 + 32*n | +$00 | 1 | Occupancy. The search tests a word including phase. Success increments this low byte. | `82:82D8`, `87:BF22`, `87:BFF0`, `87:C04A` |
| Small effect slot at $1928 + 32*n | +$01 | 1 | Initialization latch set once independently by spark and surface controllers. | `86:E3A0`, `86:E3A4`, `87:F42A`, `87:F42E` |
| Small effect slot at $1928 + 32*n | +$02 | 1 | Surface state offset zero selects the countdown handler. | `87:C059`, `87:F45C` |
| Small effect slot at $1928 + 32*n | +$03 | 1 | Surface timer. Starts at 140. The initialization call consumes no tick. | `87:C065`, `87:F463` |
| Small effect slot at $1928 + 32*n | +$0A | 1 | Effect ID $35 for sparks, $2B for fragments or $36 for the surface. | `87:BF27`, `87:BFF5`, `87:C04F`, `80:D36B` |
| Small effect slot at $1928 + 32*n | +$0B | 1 | Spark base selector, fragment variant or surface parameter depending on ID. Spark descent requests leave the stored base unchanged. | `87:BFBC`, `87:BFCA`, `87:BFD2`, `87:BFFB`, `87:C054`, `86:E3AC` |
| Small effect slot at $1928 + 32*n | +$1A | 2 | Signed X velocity in 1/256 pixel per update. Sparks use zero or opposing unit speeds. Fragments draw a table index. | `87:BF8D`, `87:BFA0`, `87:BFA9`, `87:C028` |
| Small effect slot at $1928 + 32*n | +$1C | 2 | Signed upward velocity. Sparks test its previous sign before accelerating. Fragments use an independent draw. | `87:BFAF`, `86:E3B4`, `86:E3CC`, `87:C036` |
| Small effect slot at $1928 + 32*n | +$1E | 1 | Unsigned gravity byte. Sparks use $20 and fragments use $40. | `87:BF2F`, `87:C003` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F981` | `2A FB` | `80` | `80:FB2A` | `80:D55A` | ID $47 at byte offset $8E in the table based at $80:F8F3. |
| `80:FB2B` | `70 BD 87` | encoded | `87:BD70` | `80:FB2A` | Long call for the enemy controller. |
| `87:BDAB` | `B5 BD` | `87` | `87:BDB5` | `87:BD72` | Offset zero initializes the pillar. |
| `87:BDAD` | `F0 BD` | `87` | `87:BDF0` | `87:BD72` | Offset 2 waits and emits warnings. |
| `87:BDAF` | `37 BE` | `87` | `87:BE37` | `87:BD72` | Offset 4 rises, pauses and changes the floor. |
| `87:BDB1` | `CE BE` | `87` | `87:BECE` | `87:BD72` | Offset 6 returns to the hidden base. |
| `87:BDB3` | `F3 BE` | `87` | `87:BEF3` | `87:BD72` | Offset 8 has a target but no established writer in the normal cycle. |
| `87:BDD4` | `82 D2` | `86` | `86:D282` | `87:BDD3` | Immediate descriptor offset installed at +$20, interpreted through DBR $86. |
| `87:BE2E` | `17 BF` | `87` | `87:BF17` | `87:BE2D` | Attempt the pair of warnings. |
| `87:BE34` | `42 C0` | `87` | `87:C042` | `87:BE33` | Request the single surface effect. |
| `87:BEAE` | `E5 BF` | `87` | `87:BFE5` | `87:BEAD` | Begin floor fragment allocation. |
| `87:BF1A` | `D3 82 82` | encoded | `82:82D3` | `87:BF19` | Allocate a spark before writing its parameters. |
| `87:BFEB` | `D3 82 82` | encoded | `82:82D3` | `87:BFEA` | Allocate a fragment before taking either random draw. |
| `87:C045` | `D3 82 82` | encoded | `82:82D3` | `87:C044` | Allocate the surface before publishing the parent link. |
| `80:F439` | `54 F5` | `80` | `80:F554` | `80:D36F` | Effect $35 uses offset $6A in the table at $80:F3CF. |
| `80:F43B` | `59 F5` | `80` | `80:F559` | `80:D36F` | Effect $36 uses offset $6C in the same directory. |
| `80:F555` | `A0 E3 86` | encoded | `86:E3A0` | `80:F554` | Long call for the initialized or fresh spark. |
| `80:F55A` | `2A F4 87` | encoded | `87:F42A` | `80:F559` | Long call for the surface. |
| `87:F461` | `63 F4` | `87` | `87:F463` | `87:F45E` | Verified offset zero in the surface controller. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D500

Scan ordinary enemy records.

```asm
; Source    M   X   Instruction       Interpretation
80:D500   8   8   REP #$20
80:D502  16   8   LDA #$0E68        ; First slot at $0E68.
80:D505  16   8   TCD               ; Set D to the current slot.
80:D506  16   8   SEP #$30          ; Reassert M8/X8 before dispatch.
80:D508   8   8   LDA $00
80:D50A   8   8   BEQ $80:D50F      ; Skip zero occupancy.
80:D50C   8   8   JSR $D546         ; Snapshot and dispatch this enemy.
80:D50F   8   8   REP #$21
80:D511  16   8   TDC
80:D512  16   8   ADC #$0040        ; Advance by $40 bytes.
80:D515  16   8   CMP #$1228
80:D518  16   8   BCC $80:D505      ; The exclusive end $1228 gives fifteen slots.
80:D51A  16   8   SEP #$30
80:D51C   8   8   RTS
```

### 80:D546

Snapshot position and index the enemy directory.

```asm
; Source    M   X   Instruction       Interpretation
80:D546   8   8   REP #$20
80:D548  16   8   LDA $05
80:D54A  16   8   STA $22           ; Remember integer X.
80:D54C  16   8   LDA $08
80:D54E  16   8   STA $24           ; Remember integer Y.
80:D550  16   8   SEP #$20
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E           ; Clear bit 7 of the prior display state.
80:D556   8   8   LDA $0A           ; Read the type 3 selector. $47 becomes offset $8E.
80:D558   8   8   ASL A
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; Index the program-bank table. ID $4C instead uses $80:F98B and goes through $80:FB43 to $87:C994.
```

### 80:FB2A

Call the pillar with D still pointing at its enemy slot.

```asm
; Source    M   X   Instruction       Interpretation
80:FB2A   8   8   JSL $87BD70       ; Long target for $47. The veneer returns to the scan with RTS.
80:FB2E   8   8   RTS
```

### 87:BD70

Choose a pillar phase by byte offset.

```asm
; Source    M   X   Instruction       Interpretation
87:BD70   8   8   LDX $01           ; Use an even offset already in bytes.
87:BD72   8   8   JSR ($BDAB,X)     ; Five consecutive words at $87:BDAB cover offsets 0 through 8. Ordinary writes reach the first four.
```

### 87:BD75

The stage flag gates contact and presentation after the phase has run.

```asm
; Source    M   X   Instruction       Interpretation
87:BD75   8   8   BIT $1F96         ; Memory BIT puts $1F96 bit 6 into V.
87:BD78   8   8   BVS $87:BDA6      ; The Penguin flag bypasses contact and both window tests.
87:BD7A   8   8   JSL $849B03       ; Check player contact with current moving Y.
87:BD7E   8   8   REP #$20
87:BD80  16   8   LDA $08
87:BD82  16   8   STA $36           ; Temporarily save moving integer Y.
87:BD84  16   8   LDA $38
87:BD86  16   8   STA $08           ; Replace it with placed event Y for both camera-relative checks.
87:BD88  16   8   SEP #$20
87:BD8A   8   8   JSL $8280B4       ; Run the display gate with the event coordinate.
87:BD8E   8   8   JSL $82806E       ; Check the larger retention window.
87:BD92   8   8   BCC $87:BD9B      ; A live slot must regain its moving Y.
87:BD94   8   8   JSL $828387       ; Offscreen release clears the linked event claim when present and leaves wide indexes.
```

### 87:BD98

Exit after linked release.

```asm
; Source    M   X   Instruction       Interpretation
87:BD98   8  16   JMP $BDAA         ; Skip restoration of the deleted slot. JMP is independent of index width.
```

### 87:BD9B

Restore the surviving actor.

```asm
; Source    M   X   Instruction       Interpretation
87:BD9B   8   8   REP #$20
87:BD9D  16   8   LDA $36
87:BD9F  16   8   STA $08           ; Restore only integer Y. The fraction at +$07 was never exchanged.
87:BDA1  16   8   SEP #$20
87:BDA3   8   8   JMP $BDAA         ; Join the common return.
```

### 87:BDA6

Release without rearming when the stage flag is set.

```asm
; Source    M   X   Instruction       Interpretation
87:BDA6   8   8   JSL $828398       ; Common release clears the slot without clearing the source claim.
87:BDAA   8   8   RTL               ; Return to the veneer. The linked exit can reach this RTL with X16.
```

### 87:BDB5

Initialize phase 2 and the first wait.

```asm
; Source    M   X   Instruction       Interpretation
87:BDB5   8   8   JSL $82827D       ; The shared initializer selects phase 2, clears velocities and uses ID $47 to select the pair at $86:A670.
87:BDB9   8   8   LDA #$0C
87:BDBB   8   8   STA $27           ; Set the life byte to 12.
87:BDBD   8   8   LDA #$02
87:BDBF   8   8   STA $26           ; Set contact damage to 2.
87:BDC1   8   8   LDA #$04
87:BDC3   8   8   STA $12           ; Set the presentation selector to 4.
87:BDC5   8   8   LDA #$01
87:BDC7   8   8   STA $30           ; Store the actor flag value 1.
87:BDC9   8   8   LDA #$05
87:BDCB   8   8   STA $28           ; Override the shared mode with 5.
87:BDCD   8   8   STZ $3B           ; Clear the pause low byte.
87:BDCF   8   8   STZ $3C           ; Clear its adjacent high byte.
87:BDD1   8   8   REP #$20
87:BDD3  16   8   LDA #$D282        ; The bank-relative descriptor begins with offsets 0,0 and half-extents 14,61.
87:BDD6  16   8   STA $20           ; Store the contact descriptor word.
87:BDD8  16   8   LDA $08
87:BDDA  16   8   STA $38           ; Keep the original event height for the camera checks.
87:BDDC  16   8   LDA #$0423
87:BDDF  16   8   STA $08           ; Replace integer Y with literal 1059.
87:BDE1  16   8   STA $34           ; Save the same word as the return reference.
87:BDE3  16   8   STZ $3D           ; Clear the two-byte surface slot link.
87:BDE5  16   8   SEP #$20
87:BDE7   8   8   LDA #$DB
87:BDE9   8   8   STA $2A           ; Use signed probe displacement -37.
87:BDEB   8   8   LDA #$30
87:BDED   8   8   STA $33           ; Load 48 waiting updates. Initialization returns before decrementing.
87:BDEF   8   8   RTS
```

### 87:BDF0

Advance the waiting phase. Zero begins emergence without integrating.

```asm
; Source    M   X   Instruction       Interpretation
87:BDF0   8   8   DEC $33           ; Decrement the byte before checking thresholds.
87:BDF2   8   8   BNE $87:BE14      ; Only nonzero values enter the warning comparisons.
87:BDF4   8   8   LDA #$04
87:BDF6   8   8   STA $01           ; Select rising phase 4.
87:BDF8   8   8   LDA #$3F
87:BDFA   8   8   JSL $8088A2       ; Issue the existing command before setting velocity.
87:BDFE   8   8   REP #$20
87:BE00  16   8   LDA #$0100
87:BE03  16   8   STA $1C           ; Replace any retained return velocity with +$0100 in upward-positive units.
87:BE05  16   8   SEP #$20
87:BE07   8   8   LDA #$80
87:BE09   8   8   STA $1E           ; Set the unsigned vertical increment to $80.
87:BE0B   8   8   LDA #$00
87:BE0D   8   8   JSL $848F07       ; Initialize sequence zero.
87:BE11   8   8   JMP $BE36         ; Skip all warning paths on this update.
```

### 87:BE14

Select the warning using the decremented wait.

```asm
; Source    M   X   Instruction       Interpretation
87:BE14   8   8   LDA $33
87:BE16   8   8   CMP #$12
87:BE18   8   8   BEQ $87:BE29      ; 18 requests a stationary-X pair.
87:BE1A   8   8   CMP #$10
87:BE1C   8   8   BEQ $87:BE29      ; 16 requests an inward pair.
87:BE1E   8   8   CMP #$07
87:BE20   8   8   BEQ $87:BE29      ; 7 requests a second inward pair.
87:BE22   8   8   CMP #$13
87:BE24   8   8   BEQ $87:BE33      ; 19 requests the surface effect.
87:BE26   8   8   JMP $BE36         ; All other positive waits return.
```

### 87:BE29

Try to emit two sparks.

```asm
; Source    M   X   Instruction       Interpretation
87:BE29   8   8   LDA #$02
87:BE2B   8   8   STA $3A           ; Set a two-attempt budget on the parent.
87:BE2D   8   8   JSR $BF17         ; The callee decrements it even if no slot is free.
87:BE30   8   8   JMP $BE36         ; Skip the surface request.
```

### 87:BE33

Start a surface effect or return directly.

```asm
; Source    M   X   Instruction       Interpretation
87:BE33   8   8   JSR $C042         ; One allocation attempt. Failure leaves the previous link unchanged.
87:BE36   8   8   RTS               ; Rejoin the parent post-phase checks.
```

### 87:BE37

Handle pending edits before any rising motion.

```asm
; Source    M   X   Instruction       Interpretation
87:BE37   8   8   REP #$20
87:BE39  16   8   LDA $3B
87:BE3B  16   8   AND #$00FF        ; Test only the low delay byte even though A is now wide.
87:BE3E  16   8   BEQ $87:BE4A      ; No pending delay permits integration.
87:BE40  16   8   DEC $3B           ; DEC operates on the whole word at +$3B..3C. The high byte was cleared during initialization.
87:BE42  16   8   BEQ $87:BE47      ; Only a zero word proceeds to the pending patch.
87:BE44  16   8   JMP $BEC7         ; A remaining count skips movement, probing and height comparison but still advances animation.
```

### 87:BE47

Commit the deferred edit.

```asm
; Source    M   X   Instruction       Interpretation
87:BE47  16   8   JMP $BE81         ; Use the previous position without resampling the map.
```

### 87:BE4A

Choose acceleration by exact speed equality.

```asm
; Source    M   X   Instruction       Interpretation
87:BE4A  16   8   LDA $1C
87:BE4C  16   8   CMP #$0200
87:BE4F  16   8   BEQ $87:BE5A      ; Only exactly +$0200 selects unaccelerated motion.
87:BE51  16   8   SEP #$20
87:BE53   8   8   JSL $8281FB       ; Add unsigned +$1E first, then integrate. Ordinary rise begins at +$0180, then +$0200.
87:BE57   8   8   JMP $BE60         ; Both speed paths join the same probe.
```

### 87:BE5A

Move at constant speed and decide whether the sampled byte needs an edit.

```asm
; Source    M   X   Instruction       Interpretation
87:BE5A  16   8   SEP #$20
87:BE5C   8   8   JSL $82820A       ; Apply the stored velocities without changing them.
87:BE60   8   8   STZ $29           ; Center X for the probe. Y still uses -37.
87:BE62   8   8   JSL $8490A0       ; Read the raw material at the moved position.
87:BE66   8   8   CMP #$3F
87:BE68   8   8   BEQ $87:BEB0      ; Pass $3F unchanged.
87:BE6A   8   8   CMP #$00
87:BE6C   8   8   BEQ $87:BEB0      ; Pass zero.
87:BE6E   8   8   CMP #$3E
87:BE70   8   8   BEQ $87:BEB0      ; Pass $3E.
87:BE72   8   8   CMP #$33
87:BE74   8   8   BEQ $87:BEB0      ; Pass $33. No six-bit masking occurs here.
87:BE76   8   8   LDA $0B
87:BE78   8   8   BNE $87:BE81      ; A nonzero patch index commits now.
87:BE7A   8   8   LDA #$02
87:BE7C   8   8   STA $3B           ; At index zero, arm a two-count delay after the blocking movement.
87:BE7E   8   8   JMP $BEC7         ; Advance animation without testing height on this blocking tick.
```

### 87:BE81

Submit an edit. Entry is M8 from the direct path or M16 from the delayed path. REP normalizes both.

```asm
; Source    M   X   Instruction       Interpretation
87:BE81   8   8   REP #$20
87:BE83  16   8   LDA $05
87:BE85  16   8   SEC
87:BE86  16   8   SBC #$0020
87:BE89  16   8   STA $002C         ; Pass X minus 32 in shared coordinate scratch.
87:BE8C  16   8   LDA $08
87:BE8E  16   8   SEC
87:BE8F  16   8   SBC #$0025
87:BE92  16   8   STA $002E         ; Pass current integer Y minus 37.
87:BE95  16   8   SEP #$20
87:BE97   8   8   LDA $0B           ; Read the current index before incrementing it.
87:BE99   8   8   JSL $848011       ; Call the stage map change service with the unmasked byte.
87:BE9D   8   8   LDA $0B
87:BE9F   8   8   BNE $87:BEAB      ; Only index zero starts the horizontal shake.
87:BEA1   8   8   LDA #$20
87:BEA3   8   8   LDX #$06
87:BEA5   8   8   LDY #$01
87:BEA7   8   8   JSL $84A31A       ; Arguments are duration 32, amplitude 6 and period 1.
87:BEAB   8   8   INC $0B           ; Increment the index as a byte before the debris request.
87:BEAD   8   8   JSR $BFE5         ; Try the fragment burst even when this edit did not restart the shake.
```

### 87:BEB0

Compare whole-pixel ascent after a pass-through or committed edit.

```asm
; Source    M   X   Instruction       Interpretation
87:BEB0   8   8   REP #$20
87:BEB2  16   8   LDA $34
87:BEB4  16   8   SEC
87:BEB5  16   8   SBC $08           ; Compute base minus whole Y modulo 65536.
87:BEB7  16   8   CMP #$0080
87:BEBA  16   8   BCC $87:BEC7      ; Distances below 128 retain the current phase.
87:BEBC  16   8   LDA #$FE00
87:BEBF  16   8   STA $1C           ; Set upward velocity to -$0200 for descent.
87:BEC1  16   8   SEP #$20
87:BEC3   8   8   LDA #$06
87:BEC5   8   8   STA $01           ; Select phase 6.
87:BEC7   8   8   SEP #$20          ; Normalize A8 on all exits, including word-width delay and comparison branches.
87:BEC9   8   8   JSL $848EEA       ; Advance the current sequence once.
87:BECD   8   8   RTS
```

### 87:BECE

Descend and retain the fractional Y byte when the base is crossed.

```asm
; Source    M   X   Instruction       Interpretation
87:BECE   8   8   JSL $82825D       ; Integrate Y alone, subtracting the signed velocity.
87:BED2   8   8   JSL $848EEA       ; Advance the sequence before checking the return distance.
87:BED6   8   8   REP #$20
87:BED8  16   8   LDA $34
87:BEDA  16   8   SEC
87:BEDB  16   8   SBC $08           ; Compute the same unsigned whole-pixel difference.
87:BEDD  16   8   CMP #$0080
87:BEE0  16   8   BCC $87:BEF0      ; A zero difference still descends on the next update. Underflow after passing the base fails the branch.
87:BEE2  16   8   LDA $34
87:BEE4  16   8   STA $08           ; Restore only the integer Y word. Both +$07 and the velocity survive.
87:BEE6  16   8   SEP #$20
87:BEE8   8   8   LDA #$02
87:BEEA   8   8   STA $01           ; Return to phase 2 without resetting the patch index.
87:BEEC   8   8   LDA #$5A
87:BEEE   8   8   STA $33           ; Load 90 updates for later waits.
87:BEF0   8   8   SEP #$20          ; Normalize A on both the waiting and continuing descent routes.
87:BEF2   8   8   RTS
```

### 87:BEF3

Additional table target with no demonstrated entrance from the ordinary cycle.

```asm
; Source    M   X   Instruction       Interpretation
87:BEF3   8   8   REP #$20
87:BEF5  16   8   SEP #$20
87:BEF7   8   8   LDA #$01
87:BEF9   8   8   STA $28           ; Change mode to 1.
87:BEFB   8   8   LDA #$80
87:BEFD   8   8   STA $2C           ; Replace the local contact byte with $80.
87:BEFF   8   8   JSL $82D7D0       ; Call the overlap and displacement helper with this actor.
87:BF03   8   8   JMP $BF16         ; Skip the sequence at $87:BF06. No return to a normal phase is demonstrated on this path.
```

### 87:BF16

Return from the additional target.

```asm
; Source    M   X   Instruction       Interpretation
87:BF16   8   8   RTS               ; Continue to the same post-phase stage check.
```

### 87:BF17

Attempt a spark. REP selects X16 both on the initial call and on the wide-index loop back.

```asm
; Source    M   X   Instruction       Interpretation
87:BF17   8   8   REP #$10
87:BF19   8  16   JSL $8282D3       ; Search the 31-slot small-effect pool.
87:BF1D   8  16   BEQ $87:BF22      ; Z set means the candidate X is free.
87:BF1F   8  16   JMP $BFD5         ; On failure consume an attempt without writing a child.
```

### 87:BF22

Publish a spark and choose the first or second origin.

```asm
; Source    M   X   Instruction       Interpretation
87:BF22   8  16   INC $0000,X       ; Increment the free occupancy byte.
87:BF25   8  16   LDA #$35
87:BF27   8  16   STA $000A,X       ; Use small-effect ID $35.
87:BF2A   8  16   STZ $001F,X       ; Clear horizontal acceleration.
87:BF2D   8  16   LDA #$20
87:BF2F   8  16   STA $001E,X       ; Subtract $20 from upward velocity each child update.
87:BF32   8  16   LDA $18
87:BF34   8  16   STA $0018,X       ; Copy the parent auxiliary display byte.
87:BF37   8  16   LDA $3A
87:BF39   8  16   CMP #$01
87:BF3B   8  16   BEQ $87:BF52      ; The final attempt uses the second origin.
87:BF3D   8  16   LDA $11
87:BF3F   8  16   STA $0011,X       ; Copy the parent attributes for the first attempt.
87:BF42   8  16   REP #$20
87:BF44  16  16   LDA #$0000
87:BF47  16  16   STA $0000         ; Use zero vertical subtraction.
87:BF4A  16  16   STA $0002         ; Use zero horizontal subtraction.
87:BF4D  16  16   SEP #$20
87:BF4F   8  16   JMP $BF69         ; Join the common coordinate writer.
```

### 87:BF52

Offset the second spark regardless of whether the first allocation succeeded.

```asm
; Source    M   X   Instruction       Interpretation
87:BF52   8  16   LDA $11
87:BF54   8  16   ORA #$40
87:BF56   8  16   STA $0011,X       ; Set attribute bit 6 by OR, without toggling any existing bit.
87:BF59   8  16   REP #$20
87:BF5B  16  16   LDA #$FFF4
87:BF5E  16  16   STA $0000         ; Subtract -12 from the reference Y.
87:BF61  16  16   LDA #$FFF0
87:BF64  16  16   STA $0002         ; Subtract -16 from the pillar X.
87:BF67  16  16   SEP #$20
```

### 87:BF69

Copy the integer origin and select initial horizontal speed.

```asm
; Source    M   X   Instruction       Interpretation
87:BF69   8  16   LDA $16
87:BF6B   8  16   STA $0016,X       ; Inherit the parent sequence family.
87:BF6E   8  16   REP #$20
87:BF70  16  16   LDA $05
87:BF72  16  16   SEC
87:BF73  16  16   SBC $0002
87:BF76  16  16   STA $0005,X       ; Write integer X or X plus 16, leaving +$04 outside the store.
87:BF79  16  16   LDA #$03D9
87:BF7C  16  16   SEC
87:BF7D  16  16   SBC $0000
87:BF80  16  16   STA $0008,X       ; Write absolute Y of 985 or 997. The fractional byte is untouched.
87:BF83  16  16   LDA $33
87:BF85  16  16   AND #$00FF        ; Keep only the wait byte, excluding the adjacent base low byte.
87:BF88  16  16   CMP #$0012
87:BF8B  16  16   BNE $87:BF93      ; Waits other than 18 have opposing horizontal speeds.
87:BF8D  16  16   STZ $001A,X       ; Clear both speed bytes at wait 18.
87:BF90  16  16   JMP $BFAC         ; Join the vertical setup.
```

### 87:BF93

Choose a signed inward speed from the remaining budget.

```asm
; Source    M   X   Instruction       Interpretation
87:BF93  16  16   LDA $3A
87:BF95  16  16   AND #$00FF        ; Ignore the adjacent pause byte.
87:BF98  16  16   CMP #$0002
87:BF9B  16  16   BNE $87:BFA6      ; The final attempt goes left.
87:BF9D  16  16   LDA #$0100
87:BFA0  16  16   STA $001A,X       ; The first attempt moves right at one pixel per update.
87:BFA3  16  16   JMP $BFAC         ; Continue with the common vertical setup.
```

### 87:BFA6

Use negative horizontal speed for the second spark.

```asm
; Source    M   X   Instruction       Interpretation
87:BFA6  16  16   LDA #$FF00
87:BFA9  16  16   STA $001A,X       ; Store -$0100.
```

### 87:BFAC

Assign the upward launch and first warning selector.

```asm
; Source    M   X   Instruction       Interpretation
87:BFAC  16  16   LDA #$0200
87:BFAF  16  16   STA $001C,X       ; Both attempts start at +$0200 upward.
87:BFB2  16  16   SEP #$20
87:BFB4   8  16   LDA $33
87:BFB6   8  16   CMP #$12
87:BFB8   8  16   BNE $87:BFC2      ; Only wait 18 uses selector 6.
87:BFBA   8  16   LDA #$06
87:BFBC   8  16   STA $000B,X       ; Store the base selector in the child parameter.
87:BFBF   8  16   JMP $BFD5         ; Consume this attempt.
```

### 87:BFC2

Distinguish the two moving warnings.

```asm
; Source    M   X   Instruction       Interpretation
87:BFC2   8  16   LDA $33
87:BFC4   8  16   CMP #$10
87:BFC6   8  16   BNE $87:BFD0      ; The final warning at 7 uses selector 7.
87:BFC8   8  16   LDA #$04
87:BFCA   8  16   STA $000B,X       ; Wait 16 uses selector 4.
87:BFCD   8  16   JMP $BFD5         ; Finish this attempt.
```

### 87:BFD0

Finish a spark attempt, successful or otherwise.

```asm
; Source    M   X   Instruction       Interpretation
87:BFD0   8  16   LDA #$07
87:BFD2   8  16   STA $000B,X       ; Write selector 7 on the final warning.
87:BFD5   8  16   LDX #$0005
87:BFD8   8  16   STX $0000         ; Write scratch word 5 even on the allocation failure path.
87:BFDB   8  16   DEC $3A           ; Decrement the parent budget once.
87:BFDD   8  16   BEQ $87:BFE2      ; Zero ends the pair.
87:BFDF   8  16   JMP $BF17         ; Retry after the first attempt with X still wide.
```

### 87:BFE2

Return from the pair.

```asm
; Source    M   X   Instruction       Interpretation
87:BFE2   8  16   SEP #$10          ; Restore byte indexes for parent logic.
87:BFE4   8   8   RTS
```

### 87:BFE5

Spawn up to five floor fragments using descending indices. DBR $86 supplies the three data tables.

```asm
; Source    M   X   Instruction       Interpretation
87:BFE5   8   8   REP #$10
87:BFE7   8  16   LDY #$0004        ; Start the byte table at index 4 and process down through zero.
87:BFEA   8  16   JSL $8282D3       ; Allocate before drawing either random value.
87:BFEE   8  16   BNE $87:C03F      ; A failure ends the entire burst immediately.
87:BFF0   8  16   INC $0000,X       ; Occupy this small-effect slot.
87:BFF3   8  16   LDA #$2B
87:BFF5   8  16   STA $000A,X       ; Assign ID $2B.
87:BFF8   8  16   LDA $D287,Y       ; Read one variant byte from $86:D287..D28B.
87:BFFB   8  16   STA $000B,X       ; The descending sequence is $36,$38,$37,$38,$36.
87:BFFE   8  16   STZ $001F,X       ; Clear horizontal acceleration.
87:C001   8  16   LDA #$40
87:C003   8  16   STA $001E,X       ; Set vertical deceleration $40.
87:C006   8  16   REP #$20
87:C008  16  16   LDA #$0C80
87:C00B  16  16   STA $000C,X       ; Store the fragment threshold $0C80 at +$0C.
87:C00E  16  16   LDA $05
87:C010  16  16   STA $0005,X       ; Copy integer parent X.
87:C013  16  16   LDA $08
87:C015  16  16   SEC
87:C016  16  16   SBC #$0025
87:C019  16  16   STA $0008,X       ; Write parent integer Y minus 37.
87:C01C  16  16   PHY               ; Preserve the descending variant index while Y indexes speeds.
87:C01D  16  16   JSL $849086       ; Draw the horizontal speed index.
87:C021  16  16   AND #$0006        ; Mask to the four word offsets 0, 2, 4 and 6.
87:C024  16  16   TAY
87:C025  16  16   LDA $D28C,Y       ; The signed speeds at $86:D28C are +256,+768,-256,-512 in subpixels per update.
87:C028  16  16   STA $001A,X       ; Write horizontal speed.
87:C02B  16  16   JSL $849086       ; Take a separate draw for vertical speed.
87:C02F  16  16   AND #$0006
87:C032  16  16   TAY
87:C033  16  16   LDA $D294,Y       ; The four upward velocities at $86:D294 are 768,1280,384,512.
87:C036  16  16   STA $001C,X       ; Write upward speed.
87:C039  16  16   PLY               ; Recover the variant index.
87:C03A  16  16   SEP #$20
87:C03C   8  16   DEY
87:C03D   8  16   BPL $87:BFEA      ; Loop until the signed word index becomes negative.
87:C03F   8  16   SEP #$10          ; Return with byte indexes on exhaustion or completion.
87:C041   8   8   RTS
```

### 87:C042

Allocate the single surface effect and publish its slot address on success.

```asm
; Source    M   X   Instruction       Interpretation
87:C042   8   8   REP #$10
87:C044   8  16   JSL $8282D3       ; Ask for one small-effect record.
87:C048   8  16   BNE $87:C077      ; Failure skips all stores, including the parent link.
87:C04A   8  16   INC $0000,X       ; Mark the chosen slot occupied.
87:C04D   8  16   LDA #$36
87:C04F   8  16   STA $000A,X       ; Select small-effect ID $36.
87:C052   8  16   LDA #$00
87:C054   8  16   STA $000B,X       ; Choose parameter zero.
87:C057   8  16   LDA #$00
87:C059   8  16   STA $0002,X       ; Select state offset zero in the child.
87:C05C   8  16   LDA $11
87:C05E   8  16   ORA #$10
87:C060   8  16   STA $0011,X       ; Copy parent attributes with bit 4 set.
87:C063   8  16   LDA #$8C
87:C065   8  16   STA $0003,X       ; Set the countdown to 140.
87:C068   8  16   REP #$20
87:C06A  16  16   LDA $05
87:C06C  16  16   STA $0005,X       ; Copy integer X.
87:C06F  16  16   LDA #$03DE
87:C072  16  16   STA $0008,X       ; Set absolute integer Y to 990.
87:C075  16  16   STX $3D           ; Write the child address into parent +$3D..3E. This store uses the wide X register.
87:C077  16  16   SEP #$30          ; Normalize both widths. A was still wide after success and already byte-sized after failure.
87:C079   8   8   RTS
```

### 82:82D3

All three producers share this allocation search.

```asm
; Source    M   X   Instruction       Interpretation
82:82D3   8  16   REP #$30          ; Use 16-bit A and indexes for the scan.
82:82D5  16  16   LDX #$1928        ; Start at $1928.
82:82D8  16  16   LDA $0000,X
82:82DB  16  16   BEQ $82:833B      ; A zero occupancy and phase word means success.
82:82DD  16  16   TXA
82:82DE  16  16   CLC
82:82DF  16  16   ADC #$0020        ; Advance 32 bytes.
82:82E2  16  16   TAX
82:82E3  16  16   CPX #$1D08
82:82E6  16  16   BCC $82:82D8      ; Stop before $1D08. This gives 31 candidate slots ending at $1CE8.
82:82E8  16  16   SEP #$20
82:82EA   8  16   LDA #$01          ; A full pool returns A8 equal to 1 and Z clear.
82:82EC   8  16   RTL
```

### 82:833B

Signal a free small-effect slot.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Set M and Z together. X16 remains the selected record address.
82:833D   8  16   RTL
```

### 80:D35B

Dispatch ordinary small effects in ascending slot order.

```asm
; Source    M   X   Instruction       Interpretation
80:D35B   8   8   REP #$20
80:D35D  16   8   LDA #$1928        ; First effect address.
80:D360  16   8   TCD               ; Use the child as direct page.
80:D361  16   8   SEP #$30          ; Set M8/X8 for dispatch.
80:D363   8   8   LDA $00
80:D365   8   8   BEQ $80:D372      ; Skip vacant records.
80:D367   8   8   LDA #$80
80:D369   8   8   TRB $0E           ; Clear display bit 7.
80:D36B   8   8   LDA $0A           ; Read effect ID.
80:D36D   8   8   ASL A
80:D36E   8   8   TAX
80:D36F   8   8   JSR ($F3CF,X)     ; Index the word table at $80:F3CF with twice the ID.
80:D372   8   8   REP #$21
80:D374  16   8   TDC
80:D375  16   8   ADC #$0020        ; Advance one 32-byte slot.
80:D378  16   8   CMP #$1D08
80:D37B  16   8   BCC $80:D360      ; Repeat while below $1D08.
80:D37D  16   8   SEP #$30
80:D37F   8   8   RTS
```

### 80:F554

Spark veneer.

```asm
; Source    M   X   Instruction       Interpretation
80:F554   8   8   JSL $86E3A0       ; Effect $35 selects the spark update in bank $86.
80:F558   8   8   RTS
```

### 80:F559

Surface veneer.

```asm
; Source    M   X   Instruction       Interpretation
80:F559   8   8   JSL $87F42A       ; Effect $36 selects the surface update in bank $87.
80:F55D   8   8   RTS
```

### 86:E3A0

Start a spark and inspect the previous signed velocity before gravity.

```asm
; Source    M   X   Instruction       Interpretation
86:E3A0   8   8   LDA $01
86:E3A2   8   8   BNE $86:E3AC      ; A nonzero phase skips initial sequence setup.
86:E3A4   8   8   INC $01           ; Mark the first update consumed.
86:E3A6   8   8   LDA $0B
86:E3A8   8   8   JSL $848F07       ; Set the sequence from +$0B, then continue into ordinary motion immediately.
86:E3AC   8   8   LDA $0B
86:E3AE   8   8   CMP #$04
86:E3B0   8   8   BNE $86:E3C2      ; Only selector 4 uses the first signed-speed check.
86:E3B2   8   8   REP #$20
86:E3B4  16   8   LDA $1C
86:E3B6  16   8   BPL $86:E3D7      ; A nonnegative velocity, including zero, keeps the original sequence.
86:E3B8  16   8   LDA #$0005
86:E3BB  16   8   JSL $848F07       ; Request 5 while descending. The sequence helper restores the incoming M16 and leaves +$0B at 4.
86:E3BF  16   8   JMP $E3D7         ; Proceed to the common movement tail.
```

### 86:E3C2

Repeat the test for selector 6.

```asm
; Source    M   X   Instruction       Interpretation
86:E3C2   8   8   SEP #$20
86:E3C4   8   8   LDA $0B
86:E3C6   8   8   CMP #$06
86:E3C8   8   8   BNE $86:E3D7      ; Selector 7 skips the signed-speed check.
86:E3CA   8   8   REP #$20
86:E3CC  16   8   LDA $1C
86:E3CE  16   8   BPL $86:E3D7      ; When entry speed is nonnegative, go directly to movement.
86:E3D0  16   8   LDA #$0007
86:E3D3  16   8   JSL $848F07       ; Request 7 on negative entry speed. The original selector remains 6.
```

### 86:E3D7

Integrate sparks and release them when outside the display window.

```asm
; Source    M   X   Instruction       Interpretation
86:E3D7  16   8   SEP #$20          ; Normalize A8 after either a word speed test or a byte selector test.
86:E3D9   8   8   JSL $828174       ; Subtract $20 from upward speed before moving. From +$0200 the first negative entry is update 18 when the initialization update counts as one.
86:E3DD   8   8   JSL $8280B4       ; Refresh the display byte.
86:E3E1   8   8   LDA $0E
86:E3E3   8   8   BNE $86:E3E9      ; Nonzero leaves the spark alive.
86:E3E5   8   8   JML $828398       ; A zero display byte releases the child without consulting the parent.
```

### 86:E3E9

Return a live spark.

```asm
; Source    M   X   Instruction       Interpretation
86:E3E9   8   8   RTL               ; No parent pointer is read.
```

### 87:F42A

Initialize the surface effect without decrementing its lifetime.

```asm
; Source    M   X   Instruction       Interpretation
87:F42A   8   8   LDA $01
87:F42C   8   8   BNE $87:F45C      ; An initialized record dispatches by its local state.
87:F42E   8   8   INC $01           ; Mark the first update.
87:F430   8   8   LDA $0B
87:F432   8   8   ASL A
87:F433   8   8   ASL A
87:F434   8   8   TAY               ; Multiply the parameter by four. The pillar supplies zero.
87:F435   8   8   LDA $E39C,Y       ; Read the first byte of the record at $86:E39C.
87:F438   8   8   TAX
87:F439   8   8   LDA $7F8200,X
87:F43D   8   8   STA $18           ; Set the child display field through the indexed WRAM lookup.
87:F43F   8   8   LDA $11
87:F441   8   8   AND #$70
87:F443   8   8   ORA $7F8300,X
87:F447   8   8   STA $11           ; Merge selected inherited attributes.
87:F449   8   8   LDA $E39F,Y
87:F44C   8   8   AND #$0F
87:F44E   8   8   STA $12           ; Store the low nibble of the last record byte.
87:F450   8   8   LDA $E39D,Y
87:F453   8   8   STA $16           ; Use the sequence family from the second record byte.
87:F455   8   8   LDA $E39E,Y       ; Read selector 8 for this parameter.
87:F458   8   8   JML $848F07       ; Tail-call the sequence initializer without a display submission here.
```

### 87:F45C

Dispatch the initialized surface effect.

```asm
; Source    M   X   Instruction       Interpretation
87:F45C   8   8   LDX $02           ; The pillar supplies byte offset zero.
87:F45E   8   8   JMP ($F461,X)     ; The verified table entry leads directly to the countdown.
```

### 87:F463

Advance the surface lifetime before presentation.

```asm
; Source    M   X   Instruction       Interpretation
87:F463   8   8   DEC $03           ; Decrement the one-byte counter.
87:F465   8   8   BEQ $87:F472      ; Zero bypasses both sequence and display work.
87:F467   8   8   JSL $848EEA       ; Advance the sequence on a surviving update.
87:F46B   8   8   JSL $8280B4       ; Submit through the display-window test.
87:F46F   8   8   JMP $F476         ; Return without changing the stored parent link.
```

### 87:F472

Expire the surface child.

```asm
; Source    M   X   Instruction       Interpretation
87:F472   8   8   JSL $828398       ; Release the child. This route does not clear the parent link.
87:F476   8   8   RTL               ; Return to the effect veneer.
```

## Sources

- `docs/enemies/native/review/X1-FlamePillar.md`
- `docs/enemies/native/flame-pillar-source.json`
- `docs/parity/x1-terrain-debris-source.json`
- `XSharp.LevelSandbox/Assets/Levels/X1/04.xlevel`
- `XSharp.Enemies.Common/Native/FlamePillarControl.cs`
- `XSharp.Enemies.X1/Enemies/Functional/FlamePillar.cs`
- `XSharp.Enemies.X1/Enemies/Functional/FlamePillarEffect.cs`
- `XSharp/Engine/X1SmallEffectSlots.cs`
- `XSharpShared/Engine/Players/X1/X1TerrainDebrisControl.cs`
- `XSharp.Tests/FlamePillarControlTests.cs`
- `XSharp.Tests/X1FlamePillarReviewTests.cs`

## Open questions

- The dispatch word for phase 8 is present. No transition to 8 was identified in the normal 0, 2, 4, 6 cycle. The alternate path calls a player overlap service. The nearby code at $87:BF06 is skipped by the jump at $87:BF03. Its incoming edge remains unresolved.
- The ROM uses literal heights for the hidden base and warning effects. The managed control and FlamePillarEffect use positions relative to the event for custom maps. FlamePillar.ApplyTerrainPatch restricts edits to original stage 04 data and indices 0 and 1. No equivalent index ceiling occurs at the native call site. Reaching a third edit on the stock map is unproven.
- The spark code leaves the stored selector at 4 or 6 when requesting 5 or 7 again on subsequent descending steps. FlamePillarSpark.Advance changes its selector once. The managed and native states differ internally. Visible differences and any actual pool exhaustion require runtime evidence.
- Static review and local source hash checks only. No gameplay, rendered output, collision replay or engine tests were run. The eight placements establish where a pillar may spawn. They do not prove reservation on any particular update.
