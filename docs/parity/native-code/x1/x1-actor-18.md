# X1 — Cave weapon scanner and falling rocks

X1 USA 1.0, SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. Type 3 selector $18 has two stage 02 placements at $85:884F and $85:88AD, matching native indices 19 and 31 at (1472,608) and (3104,608). Both carry subtype one. The surviving controller probes a three-by-three grid for each eligible player weapon and replaces collision class $34 with foreground map $0226. Separate type zero records $0D at $85:8856 and $85:88B4, indices 20 and 32 at the same X and Y 616, correspond to a 48-byte producer that explicitly spawns regular $18 with subtype zero. Those actors search upward, fall and bounce, then either settle into map $0227 or break on contact. An actor $34 overlap is a Crag Man check, separate from the collision-class comparison. The package retains both regular entries as original_object records. At $83:BBD2 (file $01BBD2) D addresses a common actor, M8/X8, DBR $86. A camera step admits the actual stage 02 scanner and generator together. With seed $1234, camera X=1216 on visit one then 1536, top 512 and player held at (1792,630) from visit two, the generator runs before this handler. Its first falling rock enters $0EA8 at (1672,616) on visit 30, changes to phase four on 46, bounces on 69 with up-positive speed 496/256 and settles at Y=728 on 82. The test keeps the intervening map writes and reuses $0EA8 on 90. A second rock in $0EE8 settles immediately left of the first on 112. The first edit replaces map $0287 at $7E:63B0 with $0227. The second replaces $0286 at $7E:63AE with $0227. Collision class changes from zero to $34. Each edit queues two eight-byte updates. The screen destinations are VRAM words $5350/$5370 for the right cell and $534E/$536E for the left.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Regular actor $18 direct page | +$01 | 1 | Even phase offset. Zero chooses the role, two waits for a marker, four falls and bounces, six scans the weapon pool. | `83:BBD2`, `83:BC23`, `83:BCB0` |
| Regular actor $18 direct page | +$0A | 1 | Regular type $18. Temporarily changed to $34 during the matching actor query. | `80:D556`, `83:BBF3`, `83:BF23`, `83:BF2B`, `83:EFDB` |
| Regular actor $18 direct page | +$0B | 1 | Nonzero means a single weapon scanner shared by the two placements. Zero means a moving actor created by the separate type $0D producer. | `83:BBE3`, `83:BBFA`, `83:EFDE` |
| Regular actor $18 direct page | +$05 | 2 | Integer world X. Falling actors are admitted only from 1504 through 3103. The scanner overwrites its initial X with grid centers. | `83:BC3D`, `83:BDAD`, `83:BDD3`, `83:BE20`, `83:EFF8` |
| Regular actor $18 direct page | +$08 | 2 | Integer world Y. Falling actors step upward by sixteen during the search. Scanner Y follows the grid. | `83:BC8C`, `83:BDC8`, `83:BDE9`, `83:BE0A`, `83:EFE5` |
| Regular actor $18 direct page | +$1C | 2 | Signed upward speed in 1/256 pixels per update. The first downward value is -512. Rebound takes the quarter magnitude using two logical shifts. | `83:BCB7`, `83:BCD3`, `83:BCE4` |
| Regular actor $18 direct page | +$20 | 2 | DBR-relative descriptor, $CA9C for falling actors and $CAA6 for scanners. | `83:BC1D`, `83:BC3B` |
| Regular actor $18 direct page | +$29 | 2 | Signed point-test displacements, X zero and Y minus nine during the ceiling search. | `83:BC76`, `83:BC7A` |
| Regular actor $18 direct page | +$33 | 1 | Fragment group base 0, 4, 8 or 12. This is independent of the weapon contact coordinates. | `83:BED0`, `83:BEE3` |
| Regular actor $18 direct page | +$34 | 2 | Saved weapon-slot address across map indexing and effect allocation. The helper reloads it on all exits. | `83:BE4E`, `83:BE95`, `83:BEC0` |
| Regular actor $18 direct page | +$36 | 2 | Only the low byte is cleared and tested. The rebound increments both bytes as one word. | `83:BCBB`, `83:BCDB`, `83:BCE6` |
| Player weapon at $1228 + $40*n, n = 0..7 | +$01 | 1 | Weapon phase overwritten with six on a qualifying class $34 contact. | `83:BE9D` |
| Player weapon record | +$20 | 2 | Data-bank descriptor offset. Center X is negated if facing bit 6 is set. Both X and Y centers are signed bytes. | `83:BD83`, `83:BD89`, `83:BD8E`, `83:BDAF` |
| Player weapon record | +$33 | 4 | Two integer contact words, X at +$33 and Y at +$35. Multiple successes can replace the saved point. | `83:BEA5`, `83:BEAB` |
| Low WRAM scratch | $0000 | 4 | Contact point X and Y, or the falling actor origin on direct breakup. Also reused by the matching actor collector outside these calls. | `83:BD5B`, `83:BD60`, `83:BEA2`, `83:BEA8`, `83:BF0A`, `83:BF10`, `83:BF33` |
| Low WRAM scratch | $0008 | 2 | Foreground replacement ID. Settling uses $0227 and weapon removal uses $0226. | `83:BCF1`, `83:BEB1` |
| Low WRAM mirror | $0B92 | 3 | Little-endian 24-bit collision-table base copied to scratch $10..$12, indexed by the current map number. | `83:BE86`, `83:BE8B`, `83:BE90` |
| ROM data bank $86 | $CA9C | 10 | Combat center (0,0) with half extents (9,8). The terrain group at +5 has center (0,0) and half extents (7,7). | `83:BC38`, `83:BC3B` |
| ROM data bank $86 | $CAA6 | 4 | Scanner overlap rectangle with center (0,0) and half extents (8,8). | `83:BC1A`, `83:BC1D`, `83:BE6C` |
| ROM data bank $86 | $CAAA | 32 | Sixteen signed X-speed words. Word index = four times the random row plus the descending column. | `83:BEFE`, `83:BF01` |
| ROM data bank $86 | $CACA | 32 | Sixteen upward-speed words indexed in parallel with the X speeds. | `83:BF04`, `83:BF07` |
| ROM data bank $86 | $CAEA | 16 | Four groups of four subtype bytes, each a rotation of values four through seven. Unlike speed offsets, the byte index is not doubled. | `83:BEE6`, `83:BEE9` |
| Producer type $0D in the 48-byte pool | +$1A | 1 | Countdown initialized and reloaded with 30. The initial visit decrements it to 29 after the uniqueness test. | `83:EF7B`, `83:EFAE`, `83:EFB4` |
| Producer type $0D in the 48-byte pool | +$0B | 1 | Prior masked high nibble. A repeated offset is rejected before attempting terrain or allocation. | `83:EF77`, `83:EFBC`, `83:EFC0` |
| Low WRAM mirror | $1F3F | 1 | Nonzero disables the producer. The scanner uses its independent camera lifetime test. | `83:EF35`, `83:EF38` |
| WRAM, controlled stage 02 foreground | $7E:63AE | 4 | Adjacent little-endian map index words at (1656,728) and (1672,728). A successful contact replaces the selected word before the next probe. | `83:BD00`, `83:BE81`, `83:BEB4` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F923` | `3F FA` | `80` | `80:FA3F` | `80:D55A` | Regular actor $18 at $F8F3 + 2*$18. |
| `80:FA40` | `D2 BB 83` | encoded | `83:BBD2` | `80:FA3F` | Only assigned long-call bridge for selector $18. |
| `83:BBD7` | `DF BB` | `83` | `83:BBDF` | `83:BBD4` | Phase $00. Subtype split. |
| `83:BBD9` | `A6 BC` | `83` | `83:BCA6` | `83:BBD4` | Phase $02. Wait for a marker. |
| `83:BBDB` | `BF BC` | `83` | `83:BCBF` | `83:BBD4` | Phase $04. Falling and bouncing. |
| `83:BBDD` | `6A BD` | `83` | `83:BD6A` | `83:BBD4` | Phase $06. Scan player weapons. |
| `83:BBE0` | `7D 82 82` | encoded | `82:827D` | `83:BBDF` | Shared regular-object initializer. |
| `83:BC0B` | `87 83 82` | encoded | `82:8387` | `83:BC0A` | Retire a duplicate, clearing the optional link first. |
| `83:BC61` | `86 90 84` | encoded | `84:9086` | `83:BC60` | One close-range draw, independent of the source spawn draw. |
| `83:BC7D` | `A0 90 84` | encoded | `84:90A0` | `83:BC7C` | Point collision at the actor position plus signed +$29 and +$2A. |
| `83:BD01` | `11 91 84` | encoded | `84:9111` | `83:BD00` | Write $0227 on settling. |
| `83:BD05` | `D7 B8 80` | encoded | `80:B8D7` | `83:BD04` | Request the map refresh after the write. |
| `83:BD12` | `0E 9C 84` | encoded | `84:9C0E` | `83:BD11` | Player overlap with word X and byte A. |
| `83:BD39` | `2A 9F 84` | encoded | `84:9F2A` | `83:BD38` | Apply the one-point damage request. |
| `83:BD45` | `21 BF` | `83` | `83:BF21` | `83:BD44` | The collision query temporarily substitutes regular ID $34. |
| `83:BD64` | `C3 BE` | `83` | `83:BEC3` | `83:BD63` | Direct actor breakup enters with word A and byte indices. |
| `83:BD7F` | `25 BE` | `83` | `83:BE25` | `83:BD7E` | Advance the weapon record without testing terrain. |
| `83:BDCB` | `4B BE` | `83` | `83:BE4B` | `83:BDCA` | Grid probe 1 of nine. |
| `83:BDD6` | `4B BE` | `83` | `83:BE4B` | `83:BDD5` | Grid probe 2 of nine. |
| `83:BDE1` | `4B BE` | `83` | `83:BE4B` | `83:BDE0` | Grid probe 3 of nine. |
| `83:BDEC` | `4B BE` | `83` | `83:BE4B` | `83:BDEB` | Grid probe 4 of nine. |
| `83:BDF7` | `4B BE` | `83` | `83:BE4B` | `83:BDF6` | Grid probe 5 of nine. |
| `83:BE02` | `4B BE` | `83` | `83:BE4B` | `83:BE01` | Grid probe 6 of nine. |
| `83:BE0D` | `4B BE` | `83` | `83:BE4B` | `83:BE0C` | Grid probe 7 of nine. |
| `83:BE18` | `4B BE` | `83` | `83:BE4B` | `83:BE17` | Grid probe 8 of nine. |
| `83:BE23` | `4B BE` | `83` | `83:BE4B` | `83:BE22` | Grid probe 9 of nine. |
| `83:BE35` | `6F BD` | `83` | `83:BD6F` | `83:BE34` | Next candidate without reinitializing X. |
| `83:BE6D` | `0E 9C 84` | encoded | `84:9C0E` | `83:BE6C` | Collision gate against the current weapon. |
| `83:BE73` | `44 A5 84` | encoded | `84:A544` | `83:BE72` | Compute an overlap-dependent point. |
| `83:BE7E` | `56 91 84` | encoded | `84:9156` | `83:BE7D` | Index into the foreground map in WRAM. |
| `83:BEB5` | `11 91 84` | encoded | `84:9111` | `83:BEB4` | Write $0226 at the contact coordinates. |
| `83:BEB9` | `D7 B8 80` | encoded | `80:B8D7` | `83:BEB8` | Refresh the changed cell when eligible. |
| `83:BEBD` | `C3 BE` | `83` | `83:BEC3` | `83:BEBC` | Fragment helper entered from the weapon path with word indices. |
| `83:BEC9` | `86 90 84` | encoded | `84:9086` | `83:BEC8` | One pattern draw for the whole batch. |
| `83:BED3` | `D3 82 82` | encoded | `82:82D3` | `83:BED2` | Small effect pool from $1928 to below $1D08 in $20-byte strides. |
| `83:BF26` | `D0 A1 84` | encoded | `84:A1D0` | `83:BF25` | Matching-slot collector scans $0E68 through $11E8 in $40-byte strides. |
| `83:BF37` | `0E 9C 84` | encoded | `84:9C0E` | `83:BF36` | Check the first collected type $34 record only. |
| `80:F350` | `9D F3` | `80` | `80:F39D` | `80:D358` | Type $0D in the 48-byte pool. This differs from the type 3 selector $18. |
| `80:F39E` | `35 EF 83` | encoded | `83:EF35` | `80:F39D` | Producer that creates regular $18 records with subtype zero. |
| `83:EF69` | `6D EF` | `83` | `83:EF6D` | `83:EF5E` | Initial producer phase. |
| `83:EF6B` | `AE EF` | `83` | `83:EFAE` | `83:EF5E` | Timed producer phase. |
| `83:EFD1` | `21 83 82` | encoded | `82:8321` | `83:EFD0` | Regular allocation for the falling subtype. |
| `83:BC1B` | `A6 CA` | `86` | `86:CAA6` | `83:BC1D` | Eight-pixel extents for the moving scanner center. |
| `83:BC39` | `9C CA` | `86` | `86:CA9C` | `83:BC3B` | Generated rock contact and terrain descriptor base. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `86:CAAA` | `034AAA` | `83:BEFE` | 16 | 2 | 2 | 32 | Horizontal signed velocities. Double the current selector before reading the word. |
| `86:CACA` | `034ACA` | `83:BF04` | 16 | 2 | 2 | 32 | Up-positive signed velocities with the same doubled selector. |
| `86:CAEA` | `034AEA` | `83:BEE6` | 16 | 1 | 1 | 16 | Undoubled subtype index. Four rows of four entries, visited from column three to zero. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D550

Dispatch a regular type 3 actor by byte ID.

```asm
; Source    M   X   Instruction       Interpretation
80:D550  16   8   SEP #$20          ; Return A to byte width after saving positions. The normal pass sets byte indices at $80:D506.
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E           ; Clear display bit 7.
80:D556   8   8   LDA $0A           ; Read the actor ID.
80:D558   8   8   ASL A
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; The doubled ID indexes program-bank words at $80:F8F3. Both stage placements use $18.
```

### 80:FA3F

Bridge the regular slot into bank $83.

```asm
; Source    M   X   Instruction       Interpretation
80:FA3F   8   8   JSL $83BBD2       ; Enter with byte A and X and D pointing to the 64-byte actor.
80:FA43   8   8   RTS               ; Short return to the original slot sweep.
```

### 83:BBD2

Dispatch four even phase offsets.

```asm
; Source    M   X   Instruction       Interpretation
83:BBD2   8   8   LDX $01           ; Read the phase, not the subtype.
83:BBD4   8   8   JMP ($BBD7,X)     ; Four little-endian words in program bank $83 cover offsets $00 through $06. No explicit range check.
```

### 83:BBDF

Keep one nonzero-subtype controller in the regular pool.

```asm
; Source    M   X   Instruction       Interpretation
83:BBDF   8   8   JSL $82827D       ; Shared initializer selects phase two, clears velocities and initializes response row three. Returns byte A and X.
83:BBE3   8   8   LDA $0B
83:BBE5   8   8   BEQ $83:BC26      ; Subtype zero skips the duplicate scan and initializes the falling actor.
83:BBE7   8   8   REP #$10          ; Use word indices for absolute WRAM record addresses.
83:BBE9   8  16   LDX #$0E68        ; Start with the first regular record.
83:BBEC   8  16   SEP #$20          ; Reassert byte A on each candidate.
83:BBEE   8  16   LDA $0000,X
83:BBF1   8  16   BEQ $83:BC0E      ; Skip inactive slots.
83:BBF3   8  16   LDA $000A,X
83:BBF6   8  16   CMP #$18
83:BBF8   8  16   BNE $83:BC0E      ; Require the same ID $18.
83:BBFA   8  16   LDA $000B,X
83:BBFD   8  16   BEQ $83:BC0E      ; Subtype-zero falling actors do not suppress the controller.
83:BBFF   8  16   REP #$20
83:BC01  16  16   TDC
83:BC02  16  16   STA $0000         ; Save current D in absolute scratch for comparison with X.
83:BC05  16  16   CPX $0000
83:BC08  16  16   BEQ $83:BC0E      ; Ignore the current record itself.
83:BC0A  16  16   JML $828387       ; Any other occupied nonzero-subtype match retires this record through linked cleanup. No position comparison.
```

### 83:BC0E

Finish the uniqueness scan and install the tile probe.

```asm
; Source    M   X   Instruction       Interpretation
83:BC0E   8  16   REP #$21          ; Clear carry and normalize A after either byte tests or a word self-comparison.
83:BC10  16  16   TXA
83:BC11  16  16   ADC #$0040        ; Advance one 64-byte record.
83:BC14  16  16   TAX
83:BC15  16  16   CMP #$1228
83:BC18  16  16   BCC $83:BBEC      ; Loop below $1228. The fifteen candidates end at $11E8.
83:BC1A  16  16   LDA #$CAA6
83:BC1D  16  16   STA $20           ; Store descriptor offset $CAA6. Its combat center is zero and its half extents are 8 by 8.
83:BC1F  16  16   SEP #$30          ; Return to byte A and indices.
83:BC21   8   8   LDA #$06
83:BC23   8   8   STA $01           ; Enter scanner phase six. The next dispatch begins the weapon pass.
83:BC25   8   8   RTL
```

### 83:BC26

Limit subtype zero to a narrower horizontal interval.

```asm
; Source    M   X   Instruction       Interpretation
83:BC26   8   8   LDA #$04
83:BC28   8   8   STA $12           ; Store local parameter four.
83:BC2A   8   8   LDA #$01
83:BC2C   8   8   STA $27           ; Set health to one.
83:BC2E   8   8   STA $26           ; Set contact damage to one.
83:BC30   8   8   LDA #$00
83:BC32   8   8   JSL $848F07       ; Select script zero.
83:BC36   8   8   REP #$20
83:BC38  16   8   LDA #$CA9C
83:BC3B  16   8   STA $20           ; Install descriptor $CA9C, distinct from the controller probe.
83:BC3D  16   8   LDA $05
83:BC3F  16   8   CMP #$0C20
83:BC42  16   8   BCS $83:BC49      ; Reject X at or beyond 3104.
83:BC44  16   8   CMP #$05E0
83:BC47  16   8   BCS $83:BC4D      ; Accept X at least 1504. Neither static subtype-one placement is inside this interval.
83:BC49  16   8   JML $828398       ; Free a rejected actor. This entry also receives byte A from a failed proximity draw.
```

### 83:BC4D

Apply a close-range random gate and search upward for terrain.

```asm
; Source    M   X   Instruction       Interpretation
83:BC4D  16   8   LDA $05
83:BC4F  16   8   SEC
83:BC50  16   8   SBC $0BAD         ; Compute integer X separation from the player.
83:BC53  16   8   BCS $83:BC59      ; An unsigned borrow requires negation for the absolute distance.
83:BC55  16   8   EOR #$FFFF
83:BC58  16   8   INC A
83:BC59  16   8   CMP #$0018        ; Use all 16 bits before narrowing A.
83:BC5C  16   8   SEP #$20
83:BC5E   8   8   BCS $83:BC6A      ; At least 24 pixels bypasses the random call.
83:BC60   8   8   JSL $849086       ; Draw only at distances 0 through 23.
83:BC64   8   8   AND #$0F
83:BC66   8   8   CMP #$0A
83:BC68   8   8   BCC $83:BC49      ; Low nibble 0 through 9 rejects. Values 10 through 15 continue.
83:BC6A   8   8   LDA #$20
83:BC6C   8   8   JSL $8088CD       ; Issue the external request before terrain validation.
83:BC70   8   8   LDA #$14
83:BC72   8   8   JSL $84A333       ; Request shake with argument 20.
83:BC76   8   8   STZ $29           ; Use zero horizontal displacement.
83:BC78   8   8   LDA #$F7
83:BC7A   8   8   STA $2A           ; Probe nine pixels above the candidate origin.
83:BC7C   8   8   JSL $8490A0       ; The signed offset terrain helper returns the collision byte.
83:BC80   8   8   CMP #$34
83:BC82   8   8   BCS $83:BC92      ; A byte at least $34 ends the search.
83:BC84   8   8   REP #$20
83:BC86  16   8   LDA $08
83:BC88  16   8   SEC
83:BC89  16   8   SBC #$0010
83:BC8C  16   8   STA $08           ; Otherwise move the integer Y word up 16 pixels, leaving the fraction unchanged.
83:BC8E  16   8   SEP #$20
83:BC90   8   8   BRA $83:BC7C      ; Repeat. There is no explicit iteration bound in this loop.
```

### 83:BC92

Reject exactly collision class $34.

```asm
; Source    M   X   Instruction       Interpretation
83:BC92   8   8   CMP #$34
83:BC94   8   8   BNE $83:BC9A      ; Because the prior test established at least $34, only a larger class reaches initialization.
83:BC96   8   8   JML $828398       ; Equality releases the actor.
```

### 83:BC9A

Arm the falling actor.

```asm
; Source    M   X   Instruction       Interpretation
83:BC9A   8   8   LDA #$40
83:BC9C   8   8   STA $1E           ; Set downward acceleration to 64 subpixels per update squared.
83:BC9E   8   8   LDA #$FF
83:BCA0   8   8   STA $2F           ; Set airborne probe control to $FF.
83:BCA2   8   8   JML $8280B4       ; Exit through the display helper, still in inherited phase two.
```

### 83:BCA6

Wait for a nonzero script marker.

```asm
; Source    M   X   Instruction       Interpretation
83:BCA6   8   8   JSL $848EEA       ; Advance the script before reading its marker.
83:BCAA   8   8   LDA $0F
83:BCAC   8   8   BEQ $83:BD0C      ; Zero still reaches the common player and weapon checks.
83:BCAE   8   8   LDA #$04
83:BCB0   8   8   STA $01           ; Switch to phase four.
83:BCB2   8   8   REP #$20
83:BCB4  16   8   LDA #$FE00
83:BCB7  16   8   STA $1C           ; Set signed upward speed to -512 subpixels, a downward initial motion.
83:BCB9  16   8   SEP #$20
83:BCBB   8   8   STZ $36           ; Clear the low bounce-count byte.
83:BCBD   8   8   BRA $83:BD0C      ; Test contact now. Integration starts on a later dispatch.
```

### 83:BCBF

Bounce once unconditionally on ground and settle on a later weak rebound.

```asm
; Source    M   X   Instruction       Interpretation
83:BCBF   8   8   JSL $848EEA       ; Advance animation.
83:BCC3   8   8   JSL $8281E8       ; Apply gravity and motion.
83:BCC7   8   8   JSL $8491BE       ; Refresh terrain before the ground check.
83:BCCB   8   8   LDA $2B
83:BCCD   8   8   AND #$04
83:BCCF   8   8   BEQ $83:BD0C      ; No ground contact goes directly to the overlap checks.
83:BCD1   8   8   REP #$20
83:BCD3  16   8   LDA $1C
83:BCD5  16   8   EOR #$FFFF
83:BCD8  16   8   INC A             ; Negate the stored vertical word modulo 65536.
83:BCD9  16   8   LSR A
83:BCDA  16   8   LSR A             ; Two logical shifts divide the resulting unsigned magnitude by four.
83:BCDB  16   8   LDX $36           ; X is still eight bits, so the test reads only +$36.
83:BCDD  16   8   BEQ $83:BCE4      ; A zero low counter forces the first rebound even when its calculated speed is below $0100.
83:BCDF  16   8   CMP #$0100
83:BCE2  16   8   BCC $83:BCEC      ; On later impacts only speeds strictly below 256 settle. Exactly 256 still bounces.
83:BCE4  16   8   STA $1C           ; Commit the upward rebound.
83:BCE6  16   8   INC $36           ; A is wide. Increment the word at +$36 even though the test uses only its low byte.
83:BCE8  16   8   SEP #$20
83:BCEA   8   8   BRA $83:BD0C      ; Contact follows the accepted rebound.
```

### 83:BCEC

A settled actor writes foreground map $0227 and retires.

```asm
; Source    M   X   Instruction       Interpretation
83:BCEC  16   8   REP #$20
83:BCEE  16   8   LDA #$0227
83:BCF1  16   8   STA $0008         ; Set the replacement map word in absolute scratch.
83:BCF4  16   8   LDA $05
83:BCF6  16   8   STA $0000         ; Copy the actor integer X.
83:BCF9  16   8   LDA $08
83:BCFB  16   8   STA $0002         ; Copy the actor integer Y.
83:BCFE  16   8   SEP #$20
83:BD00   8   8   JSL $849111       ; Update the foreground map in WRAM.
83:BD04   8   8   JSL $80B8D7       ; Request the associated conditional map refresh.
83:BD08   8   8   JML $828398       ; Clear the slot before reaching the ordinary overlap path.
```

### 83:BD0C

Prioritize player overlap over projectile and Crag Man checks.

```asm
; Source    M   X   Instruction       Interpretation
83:BD0C   8   8   REP #$10
83:BD0E   8  16   LDX #$0BA8        ; The player record starts at $0BA8.
83:BD11   8  16   JSL $849C0E       ; Use the current descriptor and return the overlap in carry.
83:BD15   8  16   SEP #$10
83:BD17   8   8   BCC $83:BD3E      ; Only a miss proceeds to player weapons.
83:BD19   8   8   LDA $0C32
83:BD1C   8   8   ORA $1F0C
83:BD1F   8   8   BNE $83:BD57      ; Nonzero $0C32 or $1F0C skips damage but still breaks the actor.
83:BD21   8   8   REP #$20
83:BD23  16   8   LDA $0BB0
83:BD26  16   8   CMP $08           ; Compare unsigned player Y against the falling actor Y.
83:BD28  16   8   SEP #$20
83:BD2A   8   8   BCC $83:BD33      ; A player above the actor reaches damage without the equipment test.
83:BD2C   8   8   LDA $1F99
83:BD2F   8   8   AND #$01
83:BD31   8   8   BNE $83:BD57      ; At equal or greater Y, equipment bit zero suppresses damage but does not save the actor.
83:BD33   8   8   LDA #$01
83:BD35   8   8   STA $0BCE         ; Store damage one.
83:BD38   8   8   JSL $849F2A       ; Invoke the player damage routine.
83:BD3C   8   8   BRA $83:BD57      ; All overlapping cases converge on breakup.
```

### 83:BD3E

Check other contacts and camera range when there was no player overlap.

```asm
; Source    M   X   Instruction       Interpretation
83:BD3E   8   8   JSL $849B43       ; Run the weapon hit service.
83:BD42   8   8   BNE $83:BD57      ; Any reported hit breaks the actor.
83:BD44   8   8   JSR $BF21         ; If no weapon hit, try the first matching actor $34.
83:BD47   8   8   BNE $83:BD57      ; Its overlap also causes breakup.
83:BD49   8   8   JSL $82806E       ; Only after all misses test the usual camera margin.
83:BD4D   8   8   BCS $83:BD53      ; Carry set retires without a fragment batch.
83:BD4F   8   8   JML $8280B4       ; Otherwise display the live actor.
```

### 83:BD53

Retire the out-of-range actor.

```asm
; Source    M   X   Instruction       Interpretation
83:BD53   8   8   JML $828398       ; No map replacement or fragment call on this path.
```

### 83:BD57

Break at the falling actor coordinates.

```asm
; Source    M   X   Instruction       Interpretation
83:BD57   8   8   REP #$20
83:BD59  16   8   LDA $05
83:BD5B  16   8   STA $0000         ; Write integer X to scratch.
83:BD5E  16   8   LDA $08
83:BD60  16   8   STA $0002         ; Write integer Y to scratch.
83:BD63  16   8   JSR $BEC3         ; Run the same four-fragment batch used by the separate scanner.
83:BD66  16   8   JML $828398       ; Release the falling actor after the attempts.
```

### 83:BD6A

Begin the nonzero-subtype weapon pass.

```asm
; Source    M   X   Instruction       Interpretation
83:BD6A   8   8   REP #$10
83:BD6C   8  16   LDX #$1228        ; First of eight player-weapon records, word X and byte A.
83:BD6F   8  16   LDA $0000,X
83:BD72   8  16   BEQ $83:BD7E      ; Require nonzero activity.
83:BD74   8  16   LDA $000E,X
83:BD77   8  16   BEQ $83:BD7E      ; Require nonzero display byte.
83:BD79   8  16   LDA $0030,X
83:BD7C   8  16   BEQ $83:BD81      ; Only +$30 equal to zero allows the nine probes.
83:BD7E   8  16   JMP $BE25         ; Skip this record. There is no weapon-type comparison in the filter.
```

### 83:BD81

Form the upper-left probe center from the weapon descriptor.

```asm
; Source    M   X   Instruction       Interpretation
83:BD81   8  16   REP #$20
83:BD83  16  16   LDA $0020,X       ; Read the descriptor word from the weapon, not the scanner.
83:BD86  16  16   TAY               ; Use that offset in Y with the active data bank.
83:BD87  16  16   REP #$20
83:BD89  16  16   LDA $0010,X
83:BD8C  16  16   ASL A
83:BD8D  16  16   ASL A             ; Two shifts of the word at weapon +$10 move bit 6 of +$11 into carry.
83:BD8E  16  16   LDA $0000,Y       ; Read the local horizontal center. The following mask keeps only the first byte.
83:BD91  16  16   BCC $83:BD97      ; Mirrored weapons negate the byte before sign extension.
83:BD93  16  16   EOR #$00FF
83:BD96  16  16   INC A
83:BD97  16  16   AND #$00FF
83:BD9A  16  16   BIT #$0080
83:BD9D  16  16   BEQ $83:BDA2      ; A clear bit 7 skips sign extension.
83:BD9F  16  16   ORA #$FF00
83:BDA2  16  16   CLC
83:BDA3  16  16   ADC $0005,X       ; Add weapon integer X to the signed center.
83:BDA6  16  16   AND #$FFF0        ; Round down to a multiple of sixteen.
83:BDA9  16  16   SEC
83:BDAA  16  16   SBC #$0008
83:BDAD  16  16   STA $05           ; Move the scanner to that multiple minus eight, the previous cell center.
83:BDAF  16  16   LDA $0001,Y       ; Read signed vertical center at descriptor +1.
83:BDB2  16  16   AND #$00FF
83:BDB5  16  16   BIT #$0080
83:BDB8  16  16   BEQ $83:BDBD      ; Sign-extend without a facing adjustment.
83:BDBA  16  16   ORA #$FF00
83:BDBD  16  16   CLC
83:BDBE  16  16   ADC $0008,X       ; Add the weapon integer Y.
83:BDC1  16  16   AND #$FFF0
83:BDC4  16  16   SEC
83:BDC5  16  16   SBC #$0008
83:BDC8  16  16   STA $08           ; Compute the same aligned Y minus eight. The scanner overwrites its original placement coordinates.
```

### 83:BDCA

Visit a three-by-three grid in alternating row order.

```asm
; Source    M   X   Instruction       Interpretation
83:BDCA  16  16   JSR $BE4B         ; Top left. Each call preserves the incoming widths and restores the weapon base to X.
83:BDCD  16  16   LDA $05
83:BDCF  16  16   CLC
83:BDD0  16  16   ADC #$0010
83:BDD3  16  16   STA $05           ; Advance one cell to the right.
83:BDD5  16  16   JSR $BE4B         ; Top center.
83:BDD8  16  16   LDA $05
83:BDDA  16  16   CLC
83:BDDB  16  16   ADC #$0010
83:BDDE  16  16   STA $05
83:BDE0  16  16   JSR $BE4B         ; Top right.
83:BDE3  16  16   LDA $08
83:BDE5  16  16   CLC
83:BDE6  16  16   ADC #$0010
83:BDE9  16  16   STA $08           ; Move down one row.
83:BDEB  16  16   JSR $BE4B         ; Middle right.
83:BDEE  16  16   LDA $05
83:BDF0  16  16   SEC
83:BDF1  16  16   SBC #$0010
83:BDF4  16  16   STA $05
83:BDF6  16  16   JSR $BE4B         ; Middle center.
83:BDF9  16  16   LDA $05
83:BDFB  16  16   SEC
83:BDFC  16  16   SBC #$0010
83:BDFF  16  16   STA $05
83:BE01  16  16   JSR $BE4B         ; Middle left.
83:BE04  16  16   LDA $08
83:BE06  16  16   CLC
83:BE07  16  16   ADC #$0010
83:BE0A  16  16   STA $08           ; Move down to the bottom row.
83:BE0C  16  16   JSR $BE4B         ; Bottom left.
83:BE0F  16  16   LDA $05
83:BE11  16  16   CLC
83:BE12  16  16   ADC #$0010
83:BE15  16  16   STA $05
83:BE17  16  16   JSR $BE4B         ; Bottom center.
83:BE1A  16  16   LDA $05
83:BE1C  16  16   CLC
83:BE1D  16  16   ADC #$0010
83:BE20  16  16   STA $05
83:BE22  16  16   JSR $BE4B         ; Bottom right. There is no break on success or repeat of the outer eligibility test inside these nine calls.
```

### 83:BE25

Advance the weapon cursor.

```asm
; Source    M   X   Instruction       Interpretation
83:BE25  16  16   REP #$20          ; REP normalizes byte A from an ineligible slot and word A from the completed grid.
83:BE27  16  16   TXA
83:BE28  16  16   CLC
83:BE29  16  16   ADC #$0040        ; Advance by $40.
83:BE2C  16  16   TAX
83:BE2D  16  16   SEP #$20
83:BE2F   8  16   CPX #$1428
83:BE32   8  16   BCS $83:BE37      ; Stop at $1428 after the last base $13E8.
83:BE34   8  16   JMP $BD6F         ; Test the next record with byte A and word indices.
```

### 83:BE37

Apply the scanner lifetime test after all eight weapon candidates.

```asm
; Source    M   X   Instruction       Interpretation
83:BE37   8  16   REP #$20
83:BE39  16  16   LDA $1E4D         ; Read camera X, independent of the temporary probe center.
83:BE3C  16  16   CMP #$0440
83:BE3F  16  16   BCC $83:BE47      ; Retire below 1088.
83:BE41  16  16   CMP #$0CA0
83:BE44  16  16   BCS $83:BE47      ; Retire at or above 3232.
83:BE46  16  16   RTL               ; Return with word A and word indices inside the interval.
```

### 83:BE47

Retire the scanner outside its camera interval.

```asm
; Source    M   X   Instruction       Interpretation
83:BE47  16  16   JML $828387       ; Use the linked cleanup entry.
```

### 83:BE4B

Replace only collision class $34 at an overlapping probe.

```asm
; Source    M   X   Instruction       Interpretation
83:BE4B  16  16   PHP               ; Save status before changing operand widths.
83:BE4C  16  16   REP #$30
83:BE4E  16  16   STX $34           ; Preserve the 16-bit weapon address at scanner +$34.
83:BE50  16  16   LDA $0005,X
83:BE53  16  16   CMP #$0C50
83:BE56  16  16   BCS $83:BEBF      ; Reject raw weapon X at or above 3152.
83:BE58  16  16   CMP #$05B0
83:BE5B  16  16   BCC $83:BEBF      ; Reject raw X below 1456.
83:BE5D  16  16   LDA $0008,X
83:BE60  16  16   CMP #$02F0
83:BE63  16  16   BCS $83:BEBF      ; Reject raw weapon Y at or above 752.
83:BE65  16  16   CMP #$0250
83:BE68  16  16   BCC $83:BEBF      ; Reject raw Y below 592. These four limits use the weapon origin, not the adjusted center.
83:BE6A  16  16   SEP #$20
83:BE6C   8  16   JSL $849C0E       ; Test the scanner rectangle against the weapon with word X.
83:BE70   8  16   BCC $83:BEBF      ; No overlap means no map lookup.
83:BE72   8  16   JSL $84A544       ; The overlap service computes a contact point in absolute scratch words $0000 and $0002.
83:BE76   8  16   PHD
83:BE77   8  16   REP #$20
83:BE79  16  16   LDA #$0000
83:BE7C  16  16   TCD               ; Temporarily set D to zero, saving the scanner page on the stack.
83:BE7D  16  16   JSL $849156       ; Compute a foreground map word offset from the contact point.
83:BE81  16  16   LDA $7E2000,X     ; Read the current map number at $7E:2000 plus X, then use it as the Y index.
83:BE85  16  16   TAY
83:BE86  16  16   LDA $0B92
83:BE89  16  16   STA $10           ; Copy the low word of the collision table base.
83:BE8B  16  16   LDA $0B94
83:BE8E  16  16   STA $12           ; Copy the bank byte from $0B94 and its neighbor. The long-indirect read needs only the three-byte pointer.
83:BE90  16  16   LDA [$10],Y       ; Read a word at the long base plus map number. Only the low byte is tested.
83:BE92  16  16   SEP #$20
83:BE94   8  16   PLD               ; Restore scanner D before reading its saved weapon pointer.
83:BE95   8  16   LDX $34           ; Recover the weapon base after the map lookup.
83:BE97   8  16   CMP #$34
83:BE99   8  16   BNE $83:BEBF      ; Only class $34 qualifies, distinct from the actor ID $34 used by the falling path.
83:BE9B   8  16   LDA #$06
83:BE9D   8  16   STA $0001,X       ; Force weapon phase six.
83:BEA0   8  16   REP #$20
83:BEA2  16  16   LDA $0000
83:BEA5  16  16   STA $0033,X       ; Save the contact X in weapon +$33.
83:BEA8  16  16   LDA $0002
83:BEAB  16  16   STA $0035,X       ; Save contact Y in weapon +$35.
83:BEAE  16  16   LDA #$0226
83:BEB1  16  16   STA $0008         ; Stage replacement map $0226.
83:BEB4  16  16   JSL $849111       ; Commit the new map before the next grid probe.
83:BEB8  16  16   JSL $80B8D7       ; Request a conditional display refresh.
83:BEBC  16  16   JSR $BEC3         ; Attempt the debris batch, leaving the controller alive.
83:BEBF  16  16   PLP               ; Restore the word widths saved at the start of the grid probe.
```

### 83:BEC0

Recover the weapon index after every grid call.

```asm
; Source    M   X   Instruction       Interpretation
83:BEC0  16  16   LDX $34           ; Reload word X from scanner +$34, including allocation failure and missed overlaps.
83:BEC2  16  16   RTS
```

### 83:BEC3

Choose a four-fragment row before checking effect capacity.

```asm
; Source    M   X   Instruction       Interpretation
83:BEC3  16  16   PHP               ; Save word A with either byte indices from a falling actor or word indices from the scanner.
83:BEC4  16  16   SEP #$30          ; Normalize both widths before loading the loop count.
83:BEC6   8   8   LDY #$03          ; Start at column three.
83:BEC8   8   8   JSL $849086       ; Consume exactly one random sample even when no slot is free.
83:BECC   8   8   AND #$03
83:BECE   8   8   ASL A
83:BECF   8   8   ASL A
83:BED0   8   8   STA $33           ; Four times the low two bits gives byte base 0, 4, 8 or 12.
83:BED2   8   8   JSL $8282D3       ; The small-effect allocator widens both indices, returning Z set on a free word. Later loop calls already have word indices.
```

### 83:BED6

Populate up to four independent type $2B effects.

```asm
; Source    M   X   Instruction       Interpretation
83:BED6   8  16   BNE $83:BF1F      ; A full pool abandons all remaining attempts.
83:BED8   8  16   INC $0000,X       ; Activate the free slot using word X.
83:BEDB   8  16   LDA #$2B
83:BEDD   8  16   STA $000A,X       ; Set effect type $2B.
83:BEE0   8  16   PHY               ; Preserve the current word Y countdown.
83:BEE1   8  16   TYA
83:BEE2   8  16   CLC
83:BEE3   8  16   ADC $33
83:BEE5   8  16   TAY               ; Form pattern base plus column. The successful allocator found a zero word before returning byte A.
83:BEE6   8  16   LDA $CAEA,Y       ; Read one of 16 subtype bytes, using DBR $86.
83:BEE9   8  16   STA $000B,X       ; Write the subtype.
83:BEEC   8  16   LDA $11
83:BEEE   8  16   STA $0011,X       ; Copy source flags.
83:BEF1   8  16   LDA #$40
83:BEF3   8  16   STA $001E,X       ; Set downward acceleration to 64.
83:BEF6   8  16   STZ $001F,X       ; Clear horizontal deceleration.
83:BEF9   8  16   TYA
83:BEFA   8  16   ASL A             ; Double the entry index to address word tables.
83:BEFB   8  16   TAY
83:BEFC   8  16   REP #$20
83:BEFE  16  16   LDA $CAAA,Y
83:BF01  16  16   STA $001A,X       ; Write signed horizontal speed.
83:BF04  16  16   LDA $CACA,Y
83:BF07  16  16   STA $001C,X       ; Write signed upward speed.
83:BF0A  16  16   LDA $0000
83:BF0D  16  16   STA $0005,X       ; Copy integer X from shared scratch.
83:BF10  16  16   LDA $0002
83:BF13  16  16   STA $0008,X       ; Copy integer Y from shared scratch.
83:BF16  16  16   STZ $000C,X       ; Explicitly clear the child link word.
83:BF19  16  16   SEP #$20
83:BF1B   8  16   PLY               ; Restore the word loop column.
83:BF1C   8  16   DEY
83:BF1D   8  16   BPL $83:BED2      ; Process columns 3, 2, 1, 0, ending when word Y becomes negative.
83:BF1F   8  16   PLP               ; Restore the caller status on either success or exhaustion.
```

### 83:BF20

Return to either fragment caller.

```asm
; Source    M   X   Instruction       Interpretation
83:BF20  16  16   RTS               ; RTS is independent of the restored index width.
```

### 83:BF21

Test only the first returned regular actor of type $34.

```asm
; Source    M   X   Instruction       Interpretation
83:BF21   8   8   LDA #$34
83:BF23   8   8   STA $0A           ; Temporarily change this record to ID $34 so the generic same-type collector finds Crag Man records.
83:BF25   8   8   JSL $84A1D0       ; The collector excludes its own D address, writes word addresses from $0000, and returns byte Y as a byte count.
83:BF29   8   8   LDA #$18
83:BF2B   8   8   STA $0A           ; Restore the real ID $18 before testing the list.
83:BF2D   8   8   CPY #$00
83:BF2F   8   8   BEQ $83:BF41      ; No candidates means no contact.
83:BF31   8   8   REP #$10
83:BF33   8  16   LDX $0000         ; Load only the first saved address. Additional matches are never tested here.
83:BF36   8  16   JSL $849C0E       ; Use the falling actor descriptor against that first candidate.
83:BF3A   8  16   SEP #$10
83:BF3C   8   8   BCC $83:BF41      ; No overlap returns zero.
83:BF3E   8   8   LDA #$01          ; Overlap returns one to request breakup.
83:BF40   8   8   RTS
```

### 83:BF41

Return a negative result for the actor query.

```asm
; Source    M   X   Instruction       Interpretation
83:BF41   8   8   LDA #$00          ; Set A to zero on empty list or missed overlap.
83:BF43   8   8   RTS
```

### 80:D34E

Resolve the associated 48-byte spawner independently of the regular ID.

```asm
; Source    M   X   Instruction       Interpretation
80:D34E  16   8   SEP #$20          ; Restore byte A before reading the 48-byte record type.
80:D350   8   8   LDA #$80
80:D352   8   8   TRB $0E           ; Clear the display bit.
80:D354   8   8   LDA $0A           ; Read type $0D for the associated producer.
80:D356   8   8   ASL A
80:D357   8   8   TAX
80:D358   8   8   JMP ($F336,X)     ; The separate directory at $80:F336 is indexed by twice this byte.
```

### 80:F39D

Reach the camera-relative producer.

```asm
; Source    M   X   Instruction       Interpretation
80:F39D   8   8   JSL $83EF35       ; Enter with byte widths and the 48-byte producer as direct page.
80:F3A1   8   8   RTS
```

### 83:EF35

Gate production on the completion byte and camera coordinates.

```asm
; Source    M   X   Instruction       Interpretation
83:EF35   8   8   LDA $1F3F
83:EF38   8   8   BNE $83:EF65      ; Any nonzero $1F3F retires the producer. The stage 02 type 2 room event sets bit zero on its normal exit.
83:EF3A   8   8   REP #$20
83:EF3C  16   8   LDA $1E4D
83:EF3F  16   8   CMP #$0440
83:EF42  16   8   BCC $83:EF61      ; Camera X below $0440 triggers cleanup.
83:EF44  16   8   CMP #$0CA0
83:EF47  16   8   BCS $83:EF61      ; Camera X at or above $0CA0 also triggers cleanup.
83:EF49  16   8   AND #$FFF0
83:EF4C  16   8   CLC
83:EF4D  16   8   ADC #$0088
83:EF50  16   8   STA $05           ; Set producer integer X to (camera X AND $FFF0) + 136.
83:EF52  16   8   LDA $1E50
83:EF55  16   8   CMP #$0140
83:EF58  16   8   BCC $83:EF61      ; Camera Y below 320 prevents operation.
83:EF5A  16   8   SEP #$20          ; Narrow A before reading the producer phase.
83:EF5C   8   8   LDX $01
83:EF5E   8   8   JMP ($EF69,X)     ; Two words at $83:EF69 select initialization or the timed path.
```

### 83:EF61

Retire the producer outside the camera window.

```asm
; Source    M   X   Instruction       Interpretation
83:EF61  16   8   JML $828387       ; Use linked cleanup for camera rejection.
```

### 83:EF65

Retire after the global completion test.

```asm
; Source    M   X   Instruction       Interpretation
83:EF65   8   8   JML $828398       ; This rejection enters the direct record clear.
```

### 83:EF6D

Initialize the producer and reject duplicates in its own pool.

```asm
; Source    M   X   Instruction       Interpretation
83:EF6D   8   8   LDA #$02
83:EF6F   8   8   STA $01           ; Set phase two.
83:EF71   8   8   JSL $849086       ; Select an initial previous offset.
83:EF75   8   8   AND #$F0
83:EF77   8   8   STA $0B           ; Remember only the high nibble.
83:EF79   8   8   LDA #$1E
83:EF7B   8   8   STA $1A           ; Load 30 controller visits.
83:EF7D   8   8   REP #$10
83:EF7F   8  16   LDX #$1628        ; Scan the first 48-byte record.
83:EF82   8  16   LDA $0000,X
83:EF85   8  16   BEQ $83:EF9D      ; Skip zero active bytes.
83:EF87   8  16   LDA $000A,X
83:EF8A   8  16   CMP #$0D
83:EF8C   8  16   BNE $83:EF9D      ; Skip any type other than $0D.
83:EF8E   8  16   REP #$20
83:EF90  16  16   TDC
83:EF91  16  16   STA $0000         ; Save the current producer address.
83:EF94  16  16   CPX $0000
83:EF97  16  16   BEQ $83:EF9D      ; Ignore self.
83:EF99  16  16   JML $828387       ; A duplicate producer exits through linked cleanup.
```

### 83:EF9D

Finish the sixteen-slot producer check.

```asm
; Source    M   X   Instruction       Interpretation
83:EF9D   8  16   REP #$20          ; Widen A after byte slot tests or a word self-comparison.
83:EF9F  16  16   TXA
83:EFA0  16  16   CLC
83:EFA1  16  16   ADC #$0030        ; Advance $30 bytes.
83:EFA4  16  16   TAX
83:EFA5  16  16   SEP #$20
83:EFA7   8  16   CPX #$1928
83:EFAA   8  16   BCC $83:EF82      ; Continue below $1928.
83:EFAC   8  16   SEP #$10          ; Restore byte indices and fall through to the first countdown decrement.
```

### 83:EFAE

Choose a different horizontal offset every 30 eligible visits.

```asm
; Source    M   X   Instruction       Interpretation
83:EFAE   8   8   DEC $1A
83:EFB0   8   8   BNE $83:EFFD      ; Wait until the counter reaches zero.
83:EFB2   8   8   LDA #$1E
83:EFB4   8   8   STA $1A           ; Reload before the random, terrain and pool checks. A rejected spawn still spends the interval.
83:EFB6   8   8   JSL $849086       ; Draw the next high nibble.
83:EFBA   8   8   AND #$F0
83:EFBC   8   8   CMP $0B
83:EFBE   8   8   BEQ $83:EFB6      ; Reroll immediately while it repeats the previous value.
83:EFC0   8   8   STA $0B           ; Remember the new offset even if later checks fail.
83:EFC2   8   8   STA $29           ; Use the byte as a signed X offset from -128 through 112 in steps of 16.
83:EFC4   8   8   LDA #$20
83:EFC6   8   8   STA $2A           ; Use a terrain probe 32 pixels below the producer.
83:EFC8   8   8   JSL $8490A0       ; Read the collision class at that offset.
83:EFCC   8   8   CMP #$34
83:EFCE   8   8   BCS $83:EFFD      ; A result at least $34 skips the regular actor request.
83:EFD0   8   8   JSL $828321       ; Find a regular slot, returning byte A and word indices with Z set on success.
```

### 83:EFD4

Publish the subtype-zero falling actor.

```asm
; Source    M   X   Instruction       Interpretation
83:EFD4   8  16   BNE $83:EFFB      ; Failure bypasses all slot writes.
83:EFD6   8  16   INC $0000,X       ; Activate the allocated record.
83:EFD9   8  16   LDA #$18
83:EFDB   8  16   STA $000A,X       ; Select $18 in the regular directory.
83:EFDE   8  16   STZ $000B,X       ; Zero subtype selects the falling branch, unlike both static regular placements.
83:EFE1   8  16   REP #$20
83:EFE3  16  16   LDA $08
83:EFE5  16  16   STA $0008,X       ; Inherit integer producer Y, without applying the +32 probe displacement.
83:EFE8  16  16   LDA $29
83:EFEA  16  16   AND #$00FF
83:EFED  16  16   BIT #$0080
83:EFF0  16  16   BEQ $83:EFF5      ; Sign-extend the offset only when bit 7 is set.
83:EFF2  16  16   ORA #$FF00
83:EFF5  16  16   CLC
83:EFF6  16  16   ADC $05
83:EFF8  16  16   STA $0005,X       ; Store the camera-relative X plus that signed offset.
83:EFFB  16  16   SEP #$30          ; Restore byte A and indices on both allocation paths.
```

### 83:EFFD

End this producer visit.

```asm
; Source    M   X   Instruction       Interpretation
83:EFFD   8   8   RTL               ; All wait and successful initialization paths return to the 48-byte pool.
```

## Sources

- `XSharp.LevelSandbox/Assets/Levels/X1/02.xlevel`
- `ROMExporter/MegaEDX/MMXCoreLoader.cs`
- `XSharp/Engine/IO/LevelEntityLoader.cs`
- `XSharp/Engine/BaseEngine.cs`
- `XSharp/Engine/StageProgress.cs`
- `XSharp.Enemies.X1/Roster.cs`
- `docs/parity/native-code/x1/x1-actor-crag-man.md`
- `docs/parity/native-code/x1/x1-event-1d.md`
- `docs/levels/x1-chameleon-arena.md`
- `tools/parity/test_x1_cave.py`
- `tools/parity/native_x1_cave.py`
- `XSharp.Enemies.X1/Enemies/Functional/CragMan.cs`

## Open questions

- The reviewed LevelEntityLoader forwards these unqualified original_object entries to BaseEngine.AddObjectEvent. Its X1 switch has no $18 case, and the reviewed optional roster did not identify an $18 definition. The packaged records alone do not demonstrate a running controller. No runtime module trace was taken. CragMan.RequestFallingRock creates a rock for the separate $34 actor. Do not use that call alone as evidence for the $18/01 weapon scanner or type zero generator.
- Regression case. From the state after 112, introduce one ID zero player shot, descriptor $BE1D, at Y=728. At X=1663 or 1665 the scanner sees two overlapping grid positions and edits the right then left cell. Both become $0226 with class zero. Each individual edit sets phase six, overwrites projectile +$33/+35 and emits a separate burst of four children. The final impact X is 1663 or 1662 respectively. At exactly X=1664 the contact still overlaps twice but only the right cell changes, leaving the left solid. The next candidate observes the first write.
- A second control fires at (1672,728) on visit 83. Four ID $2B effects are initialized on the same pass after the edit. The per-burst probes stop before that effect sweep, preserving original subtypes four through seven. With zero through eight free slots the allocator abandons each remaining suffix at the first failure. Neither the map changes nor the last weapon contact is rolled back. No renderer, later projectile phase, live player input or full encounter was measured.
- The CPU reads $86:CA9C..CA9F, $86:CAA1..CAA4 and $86:CAA6..CAA9. The two other bytes in this interval lack a vertical-path witness. The regeneration test checks all 80 indexed bytes using four explicit RNG seeds on the first settlement. The 14-byte descriptor area and the three complete fragment arrays have no literal copies in the reviewed X2 or X3 images.
