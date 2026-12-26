# X1 — Chill Penguin freeze timer and four-way ice fragments

X1 USA 1.0, SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. No type 1 stage row selects ID $08 directly. The ordinary scan can visit this record after the separate projectile pass. Chill Penguin enemy $02 produces a $1428-pool snow projectile $1A. Player overlap can produce a $1928-pool record $08 with subtype zero, inheriting the boss address rather than a snow slot. The block immediately follows player position and starts a 300-count timer. Timer expiry or interrupted freezing can produce up to four further $08 records in descending subtype order. Every child checks the linked owner health before dispatch. The 16-bit test at $81:BEC7 covers $0BE3 and $0BE4, so the fresh high input byte alone describes only the case where the adjacent byte is zero.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Small record D=$1928 + $20 * i, 0 <= i < 31 | +$00 | 1 | Occupancy. Nonzero passes the ordinary scan. The restricted scan dispatches only if bit 7 is set. | `80:D363`, `80:D388`, `80:D38C`, `82:839A` |
| Small record D=$1928 + $20 * i, 0 <= i < 31 | +$0A | 1 | Pool-local ID doubled for the $80:F3CF directory. | `80:D36B`, `80:D392` |
| Small record D=$1928 + $20 * i, 0 <= i < 31 | +$01 | 1 | Even phase offset zero, two or four. | `81:BE1D`, `81:BE3E`, `81:BE7F` |
| Small record D=$1928 + $20 * i, 0 <= i < 31 | +$05 | 2 | Integer X, copied from the player for the block and set to X +/- 8 for fragments. | `81:BE98`, `81:BFB7` |
| Small record D=$1928 + $20 * i, 0 <= i < 31 | +$08 | 2 | Integer Y, copied from the player or offset by four for a fragment. | `81:BE9D`, `81:BFD0` |
| Small record D=$1928 + $20 * i, 0 <= i < 31 | +$0B | 1 | Zero selects block, any nonzero value selects fragment. The burst generates 4,3,2,1. | `81:BD3A`, `81:BE2E`, `81:BFA5` |
| Small record D=$1928 + $20 * i, 0 <= i < 31 | +$0C | 2 | DB-relative address of the owner enemy. Inherited from the snow source and forwarded to fragments. The indirect check reads offset $27 of that linked record. | `81:BD41`, `81:BE13`, `81:BFBC` |
| Small record D=$1928 + $20 * i, 0 <= i < 31 | +$0E | 1 | Visibility result. Fragment motion explicitly checks it before retaining a record. | `81:BF03` |
| Small record D=$1928 + $20 * i, 0 <= i < 31 | +$11 | 1 | Block facing is replaced by player bit 6 each visit. | `81:BEA3`, `81:BEAA` |
| Small record D=$1928 + $20 * i, 0 <= i < 31 | +$1A | 2 | Block countdown, 300 initially and consumed immediately. Fragment records use this word as signed VX in 1/256 pixel units. | `81:BE6D`, `81:BED9`, `81:BEDB`, `81:BFEB` |
| Small record D=$1928 + $20 * i, 0 <= i < 31 | +$1C | 2 | Initial fragment upward velocity in units of 1/256 pixel. | `81:C002` |
| Small record D=$1928 + $20 * i, 0 <= i < 31 | +$1E | 1 | Fragment acceleration magnitude of 64. | `81:BE8D` |
| Projectile slot at $1428 + $40 * i, i=0..7 | +$0C | 2 | Owner direct page stored by the projectile producer. This is what eventually reaches the small record. | `81:BF4C`, `81:BC7D`, `81:BD3F` |
| Projectile slot at $1428 + $40 * i, i=0..7 | +$34 | 1 | Snow lifetime. A 40-count predecrement allows 39 post-motion collision checks. | `81:BCD1`, `81:BD14` |
| Low WRAM | $0BE3 | 2 | A nonzero word accelerates the countdown once. The byte at $0BE3 corresponds to fresh high input bits. The separate adjacent byte also participates. | `81:BEC7`, `81:BECA`, `81:F5CF` |
| Low WRAM | $0C16 | 1 | Action marker. Checked before allocation, again at initialization and every attached visit. | `81:BD1C`, `81:BE40`, `81:BEAC`, `84:9FEE`, `84:A004` |
| Low WRAM | $0C32 | 1 | Admission veto and separate timeout restoration veto. | `81:BE45`, `81:BEE1` |
| Low WRAM | $0000 | 1 | Descending subtype counter. The word reads used for parity are unaffected by the neighboring high byte. | `81:BF91`, `81:BFA2`, `81:BFDF`, `81:C007` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F3DF` | `7F F4` | `80` | `80:F47F` | `80:D36F` | Word at byte offset $10. Small ID $08, common to blocks and fragments. |
| `80:F3DF` | `7F F4` | `80` | `80:F47F` | `80:D396` | Word at byte offset $10. Small ID $08, common to blocks and fragments. |
| `80:F8F7` | `D1 F9` | `80` | `80:F9D1` | `80:D55A` | Word at byte offset $04. Enemy ID $02 is Chill Penguin in the catalog. |
| `81:B515` | `1F B6` | `81` | `81:B61F` | `81:B50E` | Word at byte offset $04. Boss combat. |
| `81:B6F1` | `F2 B9` | `81` | `81:B9F2` | `81:B62E` | Word at byte offset $08. Snow and sculpture action. |
| `81:B9F9` | `44 BA` | `81` | `81:BA44` | `81:B9F4` | Word at byte offset $02. Wait for the next emission window. |
| `81:B9FB` | `61 BA` | `81` | `81:BA61` | `81:B9F4` | Word at byte offset $04. First emission window. |
| `81:B9FD` | `8B BA` | `81` | `81:BA8B` | `81:B9F4` | Word at byte offset $06. Second emission window. |
| `80:F7C7` | `76 F8` | `80` | `80:F876` | `80:D4FD` | Word at byte offset $34. Projectile ID $1A in the separate projectile table. |
| `81:BC8C` | `98 BC` | `81` | `81:BC98` | `81:BC89` | Word at byte offset $00. Initial subtype decision. |
| `81:BC8E` | `0C BD` | `81` | `81:BD0C` | `81:BC89` | Word at byte offset $02. Active snow. |
| `81:BC90` | `4A BD` | `81` | `81:BD4A` | `81:BC89` | Word at byte offset $04. Sculpture start. |
| `81:BE22` | `28 BE` | `81` | `81:BE28` | `81:BE1F` | Word at byte offset $00. Initialize according to subtype. |
| `81:BE24` | `93 BE` | `81` | `81:BE93` | `81:BE1F` | Word at byte offset $02. Follow player and consume time. |
| `81:BE26` | `FB BE` | `81` | `81:BEFB` | `81:BE1F` | Word at byte offset $04. Advance fragment. |
| `80:F480` | `11 BE 81` | encoded | `81:BE11` | `80:F47F` | Small ID $08 bridge. |
| `80:F9D2` | `0C B5 81` | encoded | `81:B50C` | `80:F9D1` | Chill Penguin bridge. |
| `80:F877` | `7B BC 81` | encoded | `81:BC7B` | `80:F876` | Projectile $1A bridge. |
| `80:D299` | `80 D3` | `80` | `80:D380` | `80:D298` | Restricted small pool pass. |
| `80:D29E` | `5B D3` | `80` | `80:D35B` | `80:D29D` | Ordinary small pool pass. |
| `81:BA66` | `0C BF` | `81` | `81:BF0C` | `81:BA65` | First snow window. |
| `81:BA90` | `0C BF` | `81` | `81:BF0C` | `81:BA8F` | Second snow window. |
| `81:BF19` | `58 83 82` | encoded | `82:8358` | `81:BF18` | Request snow slot. |
| `81:BD27` | `0E 9C 84` | encoded | `84:9C0E` | `81:BD26` | Current player overlap test. |
| `81:BD2D` | `D3 82 82` | encoded | `82:82D3` | `81:BD2C` | Request freeze block. |
| `81:BE1A` | `98 83 82` | encoded | `82:8398` | `81:BE19` | Retire on dead owner. |
| `81:BE5B` | `E6 9F 84` | encoded | `84:9FE6` | `81:BE5A` | Set player action. |
| `81:BEBF` | `8F BF` | `81` | `81:BF8F` | `81:BEBE` | Interrupt burst. |
| `81:BEE7` | `FE 9F 84` | encoded | `84:9FFE` | `81:BEE6` | Conditional timeout restoration. |
| `81:BEF1` | `8F BF` | `81` | `81:BF8F` | `81:BEF0` | Timeout burst. |
| `81:BF95` | `D3 82 82` | encoded | `82:82D3` | `81:BF94` | Request fragment. |
| `81:BFD4` | `86 90 84` | encoded | `84:9086` | `81:BFD3` | Horizontal random sample. |
| `81:BFEF` | `86 90 84` | encoded | `84:9086` | `81:BFEE` | Vertical random sample. |
| `81:BB95` | `8F BF` | `81` | `81:BF8F` | `81:BB94` | Another projectile burst. |
| `81:BD5B` | `8F BF` | `81` | `81:BF8F` | `81:BD5A` | Sculpture burst. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:801B

Establish the normal data-bank convention.

```asm
; Source    M   X   Instruction       Interpretation
80:801B   8   8   LDA #$86
80:801D   8   8   PHA
80:801E   8   8   PLB               ; PLB consumes the pushed byte $86. Low addresses use the WRAM mirror.
```

### 80:D35B

Normal scan of 31 small records.

```asm
; Source    M   X   Instruction       Interpretation
80:D35B   8   8   REP #$20          ; The following path uses 16-bit A and 8-bit indexes.
```

### 80:D35D

Normal scan of 31 small records.

```asm
; Source    M   X   Instruction       Interpretation
80:D35D  16   8   LDA #$1928        ; Select the base $1928.
80:D360  16   8   TCD               ; Bind the candidate as direct page.
80:D361  16   8   SEP #$30          ; Force byte A and indexes before each visit.
```

### 80:D363

Normal scan of 31 small records.

```asm
; Source    M   X   Instruction       Interpretation
80:D363   8   8   LDA $00
80:D365   8   8   BEQ $80:D372      ; Skip a zero leading byte.
80:D367   8   8   LDA #$80
80:D369   8   8   TRB $0E           ; Clear bit 7 of +$0E before running the handler.
80:D36B   8   8   LDA $0A
80:D36D   8   8   ASL A             ; Double the local ID to a byte offset.
80:D36E   8   8   TAX
80:D36F   8   8   JSR ($F3CF,X)     ; The indirect call reads a word in program bank $80.
80:D372   8   8   REP #$21          ; Widen A and clear carry independent of the handler return widths.
```

### 80:D374

Normal scan of 31 small records.

```asm
; Source    M   X   Instruction       Interpretation
80:D374  16   8   TDC
80:D375  16   8   ADC #$0020        ; Step by $20 bytes.
80:D378  16   8   CMP #$1D08
80:D37B  16   8   BCC $80:D360      ; Stop before $1D08.
80:D37D  16   8   SEP #$30
```

### 80:D37F

Normal scan of 31 small records.

```asm
; Source    M   X   Instruction       Interpretation
80:D37F   8   8   RTS               ; Return to the local caller.
```

### 80:D380

Restricted scan of the same bank.

```asm
; Source    M   X   Instruction       Interpretation
80:D380   8   8   REP #$20          ; The following path uses 16-bit A and 8-bit indexes.
```

### 80:D382

Restricted scan of the same bank.

```asm
; Source    M   X   Instruction       Interpretation
80:D382  16   8   LDA #$1928        ; Use the same initial record.
80:D385  16   8   TCD
80:D386  16   8   SEP #$30          ; Reestablish byte widths.
```

### 80:D388

Restricted scan of the same bank.

```asm
; Source    M   X   Instruction       Interpretation
80:D388   8   8   LDA $00
80:D38A   8   8   BEQ $80:D3A3      ; Zero skips the record.
80:D38C   8   8   BPL $80:D39B      ; A positive activity byte bypasses the handler.
80:D38E   8   8   LDA #$80
80:D390   8   8   TRB $0E           ; For negative activity clear bit 7 of +$0E.
80:D392   8   8   LDA $0A
80:D394   8   8   ASL A             ; Double the one-byte selector.
80:D395   8   8   TAX
80:D396   8   8   JSR ($F3CF,X)     ; Use the same bank $80 table as the normal pass.
80:D399   8   8   BRA $80:D3A3
```

### 80:D39B

Restricted scan of the same bank.

```asm
; Source    M   X   Instruction       Interpretation
80:D39B   8   8   LDA $0E
80:D39D   8   8   BPL $80:D3A3      ; A positive record gets only a visibility call if its +$0E has bit 7 set.
80:D39F   8   8   JSL $8280B4
80:D3A3   8   8   REP #$21
```

### 80:D3A5

Restricted scan of the same bank.

```asm
; Source    M   X   Instruction       Interpretation
80:D3A5  16   8   TDC
80:D3A6  16   8   ADC #$0020
80:D3A9  16   8   CMP #$1D08        ; Same exclusive upper bound.
80:D3AC  16   8   BCC $80:D385
80:D3AE  16   8   SEP #$30
```

### 80:D3B0

Restricted scan of the same bank.

```asm
; Source    M   X   Instruction       Interpretation
80:D3B0   8   8   RTS               ; Return to the local caller.
```

### 82:82D3

Reserve the first zero leading word in the small pool.

```asm
; Source    M   X   Instruction       Interpretation
82:82D3   8   8   REP #$30          ; The following path uses 16-bit A and 16-bit indexes.
```

### 82:82D5

Reserve the first zero leading word in the small pool.

```asm
; Source    M   X   Instruction       Interpretation
82:82D5  16  16   LDX #$1928        ; Start at $1928.
82:82D8  16  16   LDA $0000,X
82:82DB  16  16   BEQ $82:833B      ; A zero word selects the shared success return.
82:82DD  16  16   TXA
82:82DE  16  16   CLC
82:82DF  16  16   ADC #$0020        ; Add 32.
82:82E2  16  16   TAX
82:82E3  16  16   CPX #$1D08
82:82E6  16  16   BCC $82:82D8      ; Reject an address at or above $1D08.
82:82E8  16  16   SEP #$20
```

### 82:82EA

Reserve the first zero leading word in the small pool.

```asm
; Source    M   X   Instruction       Interpretation
82:82EA   8  16   LDA #$01          ; Return A=1 and Z clear with word X on failure.
82:82EC   8  16   RTL
```

### 82:833B

Signal an available slot.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Set M and Z. X still holds the 16-bit slot address. The caller is responsible for claiming it.
```

### 82:833D

Signal an available slot.

```asm
; Source    M   X   Instruction       Interpretation
82:833D   8  16   RTL               ; Return to the long-call site.
```

### 82:8398

Release an unlinked small record.

```asm
; Source    M   X   Instruction       Interpretation
82:8398   8   8   REP #$20          ; The following path uses 16-bit A and 8-bit indexes.
```

### 82:839A

Release an unlinked small record.

```asm
; Source    M   X   Instruction       Interpretation
82:839A  16   8   STZ $00           ; Clear the leading word including phase.
82:839C  16   8   STZ $02           ; Reset +$02 and +$03.
82:839E  16   8   STZ $0E           ; Clear activity and animation flags. The other fields are not wiped.
82:83A0  16   8   SEP #$20          ; Return with byte A.
```

### 82:83A2

Release an unlinked small record.

```asm
; Source    M   X   Instruction       Interpretation
82:83A2   8   8   RTL               ; Return to the long-call site.
```

### 80:F47F

Bridge for small-pool ID $08.

```asm
; Source    M   X   Instruction       Interpretation
80:F47F   8   8   JSL $81BE11       ; Call the owner-gated body using the full 24-bit address.
80:F483   8   8   RTS               ; Return to either scan.
```

### 80:D24D

The normal projectile pass precedes the small effects pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D24D   8   8   LDX $1F14
80:D250   8   8   BEQ $80:D257      ; A zero flag selects the ordinary $1428 bank.
80:D252   8   8   JSR $D4C0         ; Otherwise use its restricted pass.
80:D255   8   8   BRA $80:D25A
```

### 80:D257

The normal projectile pass precedes the small effects pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D257   8   8   JSR $D4A3         ; Call the ordinary projectile scan.
```

### 80:D293

Select the later small-record pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D293   8   8   LDX $1F17
80:D296   8   8   BEQ $80:D29D      ; A zero flag selects the normal call.
80:D298   8   8   JSR $D380         ; Nonzero selects restricted processing.
80:D29B   8   8   BRA $80:D2A0
```

### 80:D29D

Select the later small-record pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D29D   8   8   JSR $D35B         ; A new positive record can now receive its first normal update.
```

### 80:D550

Resolve the encounter owner in the enemy pool.

```asm
; Source    M   X   Instruction       Interpretation
80:D550   8   8   SEP #$20
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E
80:D556   8   8   LDA $0A           ; Read the enemy ID in byte mode.
80:D558   8   8   ASL A
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; ID $02 indexes the $F8F3 table at offset four.
```

### 80:F9D1

Chill Penguin enemy bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F9D1   8   8   JSL $81B50C       ; Call the boss controller with D bound to its enemy slot.
80:F9D5   8   8   RTS
```

### 81:B50C

Select the current boss phase.

```asm
; Source    M   X   Instruction       Interpretation
81:B50C   8   8   LDX $01
81:B50E   8   8   JMP ($B511,X)     ; Main offset four reaches combat.
```

### 81:B61F

Resolve the snow action in boss combat.

```asm
; Source    M   X   Instruction       Interpretation
81:B61F   8   8   LDA $33
81:B621   8   8   TSB $11
81:B623   8   8   REP #$20          ; The following path uses 16-bit A and 8-bit indexes.
```

### 81:B625

Resolve the snow action in boss combat.

```asm
; Source    M   X   Instruction       Interpretation
81:B625  16   8   LDA #$C42D
81:B628  16   8   STA $20           ; Install the body descriptor.
81:B62A  16   8   SEP #$20
```

### 81:B62C

Resolve the snow action in boss combat.

```asm
; Source    M   X   Instruction       Interpretation
81:B62C   8   8   LDX $02
81:B62E   8   8   JSR ($B6E9,X)     ; Offset eight selects the snow and sculpture controller.
```

### 81:B9F2

Select one of five steps in the attack.

```asm
; Source    M   X   Instruction       Interpretation
81:B9F2   8   8   LDX $03
81:B9F4   8   8   JMP ($B9F7,X)     ; Steps four and six share the snow producer.
```

### 81:BA44

Both attack windows call the snow emission helper.

```asm
; Source    M   X   Instruction       Interpretation
81:BA44   8   8   JSL $848EEA
81:BA48   8   8   LDA $0F
81:BA4A   8   8   BEQ $81:BA60      ; Wait for the flag byte to change.
81:BA4C   8   8   LDA #$04
81:BA4E   8   8   STA $03           ; Select step four.
81:BA50   8   8   LDA #$0E
81:BA52   8   8   JSL $848F07
81:BA56   8   8   LDA #$3C
81:BA58   8   8   STA $34           ; Seed 60 visits.
81:BA5A   8   8   LDA #$72
81:BA5C   8   8   JSL $8088A2
81:BA60   8   8   RTS
```

### 81:BA61

Both attack windows call the snow emission helper.

```asm
; Source    M   X   Instruction       Interpretation
81:BA61   8   8   JSL $848EEA
81:BA65   8   8   JSR $BF0C         ; Try a snow projectile before decrementing the timer.
81:BA68   8   8   DEC $34
81:BA6A   8   8   BNE $81:BA8A      ; On expiration also run two different subtype-one producers.
81:BA6C   8   8   LDA #$30
81:BA6E   8   8   STA $0000
81:BA71   8   8   STZ $0001
81:BA74   8   8   JSR $BF52         ; First sculpture offset 48.
81:BA77   8   8   LDA #$50
81:BA79   8   8   STA $0000
81:BA7C   8   8   STZ $0001
81:BA7F   8   8   JSR $BF52         ; Second offset 80.
81:BA82   8   8   LDA #$06
81:BA84   8   8   STA $03           ; Select step six.
81:BA86   8   8   LDA #$3C
81:BA88   8   8   STA $34           ; Seed 60 more visits.
81:BA8A   8   8   RTS
```

### 81:BA8B

Both attack windows call the snow emission helper.

```asm
; Source    M   X   Instruction       Interpretation
81:BA8B   8   8   JSL $848EEA
81:BA8F   8   8   JSR $BF0C         ; Try another snow emission during step six.
81:BA92   8   8   DEC $34
81:BA94   8   8   BNE $81:BAA8
81:BA96   8   8   LDA #$08
81:BA98   8   8   STA $03           ; At expiration advance to step eight.
81:BA9A   8   8   LDA #$1E
81:BA9C   8   8   STA $34
81:BA9E   8   8   LDA #$00
81:BAA0   8   8   JSL $848F07
81:BAA4   8   8   LDA #$01
81:BAA6   8   8   STA $38
81:BAA8   8   8   RTS
```

### 81:BF0C

Emit projectile $1A subtype zero and link it to the boss.

```asm
; Source    M   X   Instruction       Interpretation
81:BF0C   8   8   LDA $17
81:BF0E   8   8   BPL $81:BF51      ; Require bit 7 of +$17.
81:BF10   8   8   AND #$7F
81:BF12   8   8   STA $17           ; Consume that bit before checking the second flag.
81:BF14   8   8   LDA $0F
81:BF16   8   8   BPL $81:BF51      ; Require bit 7 of +$0F.
81:BF18   8   8   JSL $828358       ; Ask the separate $1428 allocator for a free record.
```

### 81:BF1C

Emit projectile $1A subtype zero and link it to the boss.

```asm
; Source    M   X   Instruction       Interpretation
81:BF1C   8  16   BNE $81:BF4F      ; Failure skips writes without restoring the consumed bit.
81:BF1E   8  16   INC $0000,X
81:BF21   8  16   LDA #$1A
81:BF23   8  16   STA $000A,X       ; Write projectile ID $1A.
81:BF26   8  16   STZ $000B,X       ; Subtype zero is snow.
81:BF29   8  16   LDA $11
81:BF2B   8  16   AND #$40
81:BF2D   8  16   STA $0011,X       ; Copy only the facing bit.
81:BF30   8  16   ASL A
81:BF31   8  16   ASL A
81:BF32   8  16   REP #$20
```

### 81:BF34

Emit projectile $1A subtype zero and link it to the boss.

```asm
; Source    M   X   Instruction       Interpretation
81:BF34  16  16   LDA #$001A
81:BF37  16  16   BCS $81:BF3C      ; Select the sign of the 26-pixel muzzle offset.
81:BF39  16  16   LDA #$FFE6
81:BF3C  16  16   CLC
81:BF3D  16  16   ADC $05
81:BF3F  16  16   STA $0005,X       ; Store signed-offset integer X.
81:BF42  16  16   LDA $08
81:BF44  16  16   SEC
81:BF45  16  16   SBC #$0002
81:BF48  16  16   STA $0008,X       ; Set Y to boss Y minus two.
81:BF4B  16  16   TDC
81:BF4C  16  16   STA $000C,X       ; Store the current boss direct page, not the snow address.
81:BF4F  16  16   SEP #$30
```

### 81:BF51

Emit projectile $1A subtype zero and link it to the boss.

```asm
; Source    M   X   Instruction       Interpretation
81:BF51   8   8   RTS               ; Return to the local caller.
```

### 80:D4F3

Look up the newly created projectile in the projectile bank.

```asm
; Source    M   X   Instruction       Interpretation
80:D4F3   8   8   SEP #$20
80:D4F5   8   8   LDA #$80
80:D4F7   8   8   TRB $0E
80:D4F9   8   8   LDA $0A           ; Read its ID.
80:D4FB   8   8   ASL A
80:D4FC   8   8   TAX
80:D4FD   8   8   JMP ($F793,X)     ; The $F793 table uses offset $34 for projectile $1A.
```

### 80:F876

Bridge to the snow and sculpture controller.

```asm
; Source    M   X   Instruction       Interpretation
80:F876   8   8   JSL $81BC7B       ; Call with the projectile as direct page.
80:F87A   8   8   RTS
```

### 81:BC7B

Projectile owner check and state selection.

```asm
; Source    M   X   Instruction       Interpretation
81:BC7B   8   8   LDY #$27
81:BC7D   8   8   LDA ($0C),Y       ; Follow +$0C to boss health.
81:BC7F   8   8   AND #$7F
81:BC81   8   8   BNE $81:BC87      ; The low seven bits must be nonzero.
81:BC83   8   8   JML $8283A3       ; Release the projectile if its owner is dead.
```

### 81:BC87

Projectile owner check and state selection.

```asm
; Source    M   X   Instruction       Interpretation
81:BC87   8   8   LDX $01
81:BC89   8   8   JMP ($BC8C,X)     ; Use phase to select the subtype initializer or active handler.
```

### 81:BC98

Initialize subtype-zero snow.

```asm
; Source    M   X   Instruction       Interpretation
81:BC98   8   8   LDA $0B
81:BC9A   8   8   BNE $81:BCD7      ; Other subtypes use the sculpture path.
81:BC9C   8   8   LDA #$02
81:BC9E   8   8   STA $01           ; Phase two is the moving snow handler.
81:BCA0   8   8   LDA $7F8261
81:BCA4   8   8   STA $18
81:BCA6   8   8   LDA $7F8362
81:BCAA   8   8   ORA #$01
81:BCAC   8   8   TSB $11
81:BCAE   8   8   LDA #$67
81:BCB0   8   8   STA $16
81:BCB2   8   8   LDA #$0F
81:BCB4   8   8   JSL $848F07
81:BCB8   8   8   LDA $11
81:BCBA   8   8   ASL A
81:BCBB   8   8   ASL A
81:BCBC   8   8   REP #$20          ; Widen A while retaining the facing carry.
```

### 81:BCBE

Initialize subtype-zero snow.

```asm
; Source    M   X   Instruction       Interpretation
81:BCBE  16   8   LDA #$0200
81:BCC1  16   8   BCS $81:BCC6
81:BCC3  16   8   LDA #$FE00
81:BCC6  16   8   STA $1A           ; Signed VX is plus or minus 512 subpixels.
81:BCC8  16   8   LDA #$C447
81:BCCB  16   8   STA $20           ; Set the snow descriptor to $C447.
81:BCCD  16   8   SEP #$20
```

### 81:BCCF

Initialize subtype-zero snow.

```asm
; Source    M   X   Instruction       Interpretation
81:BCCF   8   8   LDA #$28
81:BCD1   8   8   STA $34           ; Seed 40 before the first movement visit.
81:BCD3   8   8   JML $8280B4       ; The initialization visit does not integrate motion.
```

### 81:BD0C

After moving the snow, attempt to create the block.

```asm
; Source    M   X   Instruction       Interpretation
81:BD0C   8   8   JSL $82823E       ; Integrate horizontal motion.
81:BD10   8   8   JSL $848EEA
81:BD14   8   8   DEC $34           ; Predecrement after animation.
81:BD16   8   8   BNE $81:BD1C      ; Only the first 39 movement visits can test overlap.
81:BD18   8   8   JML $8283A3       ; Expiration retires the projectile before testing the player.
```

### 81:BD1C

After moving the snow, attempt to create the block.

```asm
; Source    M   X   Instruction       Interpretation
81:BD1C   8   8   LDA $0C16
81:BD1F   8   8   BNE $81:BD46      ; Skip when the player-state marker is already nonzero.
81:BD21   8   8   REP #$10
```

### 81:BD23

After moving the snow, attempt to create the block.

```asm
; Source    M   X   Instruction       Interpretation
81:BD23   8  16   LDX #$0BA8        ; Set X to the player record.
81:BD26   8  16   JSL $849C0E       ; Test the current boxes.
81:BD2A   8  16   BCC $81:BD44      ; Carry clear means no contact.
81:BD2C   8  16   JSL $8282D3       ; Search the small bank only after contact.
```

### 81:BD30

After moving the snow, attempt to create the block.

```asm
; Source    M   X   Instruction       Interpretation
81:BD30   8  16   BNE $81:BD44      ; Failure leaves the snow active.
81:BD32   8  16   INC $0000,X       ; Claim the first byte of the available word.
81:BD35   8  16   LDA #$08
81:BD37   8  16   STA $000A,X       ; Set family 1 ID $08.
81:BD3A   8  16   STZ $000B,X       ; Clear the subtype for a block.
81:BD3D   8  16   REP #$20
```

### 81:BD3F

After moving the snow, attempt to create the block.

```asm
; Source    M   X   Instruction       Interpretation
81:BD3F  16  16   LDA $0C
81:BD41  16  16   STA $000C,X       ; Copy the boss pointer from snow +$0C.
81:BD44  16  16   SEP #$30          ; Normalize the widths.
```

### 81:BD46

After moving the snow, attempt to create the block.

```asm
; Source    M   X   Instruction       Interpretation
81:BD46   8   8   JML $8280B4       ; Continue projectile visibility processing.
```

### 81:BE11

Check the shared owner first, then dispatch the small record.

```asm
; Source    M   X   Instruction       Interpretation
81:BE11   8   8   LDY #$27          ; Offset $27 selects owner health.
81:BE13   8   8   LDA ($0C),Y       ; ($0C),Y follows the stored 16-bit pointer using the normal DB mirror.
81:BE15   8   8   AND #$7F
81:BE17   8   8   BNE $81:BE1D      ; Proceed only if the low seven bits are nonzero.
81:BE19   8   8   JML $828398       ; Release without player cleanup or fragmentation if owner health is zero.
```

### 81:BE1D

Check the shared owner first, then dispatch the small record.

```asm
; Source    M   X   Instruction       Interpretation
81:BE1D   8   8   LDX $01
81:BE1F   8   8   JMP ($BE22,X)     ; Three little-endian words select initialization, attachment and fragment motion.
```

### 81:BE28

Admit a subtype-zero block and begin the first countdown visit.

```asm
; Source    M   X   Instruction       Interpretation
81:BE28   8   8   LDA $7F8362
81:BE2C   8   8   STA $11           ; Initialize flags.
81:BE2E   8   8   LDA $0B
81:BE30   8   8   BNE $81:BE71      ; A nonzero subtype skips every player gate and enters fragment setup.
81:BE32   8   8   LDA #$02
81:BE34   8   8   STA $12
81:BE36   8   8   LDA $7F8262
81:BE3A   8   8   STA $18
81:BE3C   8   8   LDA #$02
81:BE3E   8   8   STA $01           ; Choose attached phase two.
81:BE40   8   8   LDA $0C16
81:BE43   8   8   BNE $81:BE56      ; Reject a nonzero player marker.
81:BE45   8   8   LDA $0C32
81:BE48   8   8   BNE $81:BE56      ; Also reject nonzero $0C32.
81:BE4A   8   8   LDA $0BCF
81:BE4D   8   8   AND #$7F
81:BE4F   8   8   BEQ $81:BE56      ; Reject zero low player health.
81:BE51   8   8   LDA $1F0C
81:BE54   8   8   BEQ $81:BE5A      ; Require $1F0C clear.
81:BE56   8   8   JML $828398       ; Retire failed requests without fragments.
```

### 81:BE5A

Admit a subtype-zero block and begin the first countdown visit.

```asm
; Source    M   X   Instruction       Interpretation
81:BE5A   8   8   JSL $849FE6       ; Set the player action and marker to $1E.
81:BE5E   8   8   LDA #$68
81:BE60   8   8   STA $16
81:BE62   8   8   LDA #$01
81:BE64   8   8   JSL $848F07
81:BE68   8   8   REP #$20
```

### 81:BE6A

Admit a subtype-zero block and begin the first countdown visit.

```asm
; Source    M   X   Instruction       Interpretation
81:BE6A  16   8   LDA #$012C
81:BE6D  16   8   STA $1A           ; Store decimal 300 as a word.
81:BE6F  16   8   BRA $81:BE93      ; Enter the attachment update immediately with word A.
```

### 81:BE71

Initialize all nonzero subtypes as fragments.

```asm
; Source    M   X   Instruction       Interpretation
81:BE71   8   8   LDA $7F8261
81:BE75   8   8   STA $18
81:BE77   8   8   LDA #$01
81:BE79   8   8   TSB $11           ; Set flag bit zero.
81:BE7B   8   8   STZ $12
81:BE7D   8   8   LDA #$04
81:BE7F   8   8   STA $01           ; Select phase four.
81:BE81   8   8   LDA #$67
81:BE83   8   8   STA $16
81:BE85   8   8   LDA #$0B
81:BE87   8   8   JSL $848F07       ; Request selector eleven.
81:BE8B   8   8   LDA #$40
81:BE8D   8   8   STA $1E           ; Acceleration is 64 subpixels per enabled visit.
81:BE8F   8   8   JML $8280B4       ; Tail-call visibility without first integrating motion.
```

### 81:BE93

Follow the player, consume input and distinguish interruption from timeout.

```asm
; Source    M   X   Instruction       Interpretation
81:BE93   8   8   REP #$20          ; The following path uses 16-bit A and 8-bit indexes.
```

### 81:BE95

Follow the player, consume input and distinguish interruption from timeout.

```asm
; Source    M   X   Instruction       Interpretation
81:BE95  16   8   LDA $0BAD
81:BE98  16   8   STA $05           ; Copy player integer X.
81:BE9A  16   8   LDA $0BB0
81:BE9D  16   8   STA $08           ; Copy player integer Y.
81:BE9F  16   8   SEP #$20
```

### 81:BEA1

Follow the player, consume input and distinguish interruption from timeout.

```asm
; Source    M   X   Instruction       Interpretation
81:BEA1   8   8   LDA #$40
81:BEA3   8   8   TRB $11           ; Clear the old facing bit.
81:BEA5   8   8   LDA $0BB9
81:BEA8   8   8   AND #$40
81:BEAA   8   8   TSB $11           ; Copy only player bit 6.
81:BEAC   8   8   LDA $0C16
81:BEAF   8   8   BEQ $81:BEB8      ; A zero marker takes the immediate break path.
81:BEB1   8   8   LDA $0BCF
81:BEB4   8   8   AND #$7F
81:BEB6   8   8   BNE $81:BEC5      ; Continue only if low-seven-bit health is nonzero.
81:BEB8   8   8   LDA #$4C
81:BEBA   8   8   JSL $8088A2
81:BEBE   8   8   JSR $BF8F         ; Break immediately without calling the normal unlock routine.
81:BEC1   8   8   JML $828398       ; The old record is still occupied while fragments allocate.
```

### 81:BEC5

Follow the player, consume input and distinguish interruption from timeout.

```asm
; Source    M   X   Instruction       Interpretation
81:BEC5   8   8   REP #$20          ; The following path uses 16-bit A and 8-bit indexes.
```

### 81:BEC7

Follow the player, consume input and distinguish interruption from timeout.

```asm
; Source    M   X   Instruction       Interpretation
81:BEC7  16   8   LDA $0BE3         ; M=16 reads a word starting at $0BE3. The low button byte at $0BE2 is outside this test.
81:BECA  16   8   BEQ $81:BEDB      ; Zero skips only the extra cost.
81:BECC  16   8   LDA $1A
81:BECE  16   8   SEC
81:BECF  16   8   SBC #$000A        ; Subtract ten exactly once regardless of how many bits are set.
81:BED2  16   8   BEQ $81:BED6      ; A zero result joins the minimum-one path.
81:BED4  16   8   BPL $81:BED9      ; A positive result survives as the intermediate counter.
81:BED6  16   8   LDA #$0001        ; Clamp to one before the mandatory decrement.
81:BED9  16   8   STA $1A
81:BEDB  16   8   DEC $1A           ; Always consume one tick, including on initialization.
81:BEDD  16   8   SEP #$20
```

### 81:BEDF

Follow the player, consume input and distinguish interruption from timeout.

```asm
; Source    M   X   Instruction       Interpretation
81:BEDF   8   8   BNE $81:BEF7      ; If time remains, continue visibility processing.
81:BEE1   8   8   LDA $0C32
81:BEE4   8   8   BNE $81:BEEA      ; Nonzero $0C32 bypasses explicit action restoration.
81:BEE6   8   8   JSL $849FFE       ; Otherwise reset the player action, substate and marker.
81:BEEA   8   8   LDA #$4C
81:BEEC   8   8   JSL $8088A2
81:BEF0   8   8   JSR $BF8F         ; Attempt fragments on timeout.
81:BEF3   8   8   JML $828398       ; Release after attempting the burst.
```

### 81:BEF7

Follow the player, consume input and distinguish interruption from timeout.

```asm
; Source    M   X   Instruction       Interpretation
81:BEF7   8   8   JML $8280B4       ; Surviving blocks tail-call visibility.
```

### 81:BEFB

Advance an independent fragment after the owner check.

```asm
; Source    M   X   Instruction       Interpretation
81:BEFB   8   8   JSL $8281E8       ; Update velocity and position.
81:BEFF   8   8   JSL $8280B4       ; Refresh visibility at the new origin.
81:BF03   8   8   LDA $0E
81:BF05   8   8   BNE $81:BF0B      ; Nonzero +$0E keeps the record.
81:BF07   8   8   JML $828398       ; Otherwise retire immediately.
```

### 81:BF0B

Advance an independent fragment after the owner check.

```asm
; Source    M   X   Instruction       Interpretation
81:BF0B   8   8   RTL               ; Return to the long-call site.
```

### 81:BF8F

Emit up to four related records in descending subtype order.

```asm
; Source    M   X   Instruction       Interpretation
81:BF8F   8   8   LDA #$04
81:BF91   8   8   STA $0000         ; Absolute scratch $0000 holds the byte counter starting at four.
81:BF94   8   8   JSL $8282D3       ; Try the same pool used by the block itself.
```

### 81:BF98

Emit up to four related records in descending subtype order.

```asm
; Source    M   X   Instruction       Interpretation
81:BF98   8  16   BNE $81:C00C      ; Stop immediately on exhaustion. Earlier children remain and this failed attempt consumes no random draws.
81:BF9A   8  16   INC $0000,X       ; Claim the chosen slot.
81:BF9D   8  16   LDA #$08
81:BF9F   8  16   STA $000A,X       ; Reuse pool-local ID $08.
81:BFA2   8  16   LDA $0000
81:BFA5   8  16   STA $000B,X       ; Copy subtype four through one.
81:BFA8   8  16   DEC A
81:BFA9   8  16   LSR A             ; Carry gets the low bit of subtype minus one.
81:BFAA   8  16   REP #$20
```

### 81:BFAC

Emit up to four related records in descending subtype order.

```asm
; Source    M   X   Instruction       Interpretation
81:BFAC  16  16   LDA #$0008
81:BFAF  16  16   BCS $81:BFB4      ; Even subtype selects +8. Odd selects -8.
81:BFB1  16  16   LDA #$FFF8
81:BFB4  16  16   CLC
81:BFB5  16  16   ADC $05
81:BFB7  16  16   STA $0005,X       ; Set integer X only.
81:BFBA  16  16   LDA $0C
81:BFBC  16  16   STA $000C,X       ; Forward the owner pointer through every generation.
81:BFBF  16  16   LDA $0000
81:BFC2  16  16   DEC A
81:BFC3  16  16   LSR A
81:BFC4  16  16   LSR A             ; The second shift tests bit one of subtype minus one.
81:BFC5  16  16   LDA #$0004
81:BFC8  16  16   BCS $81:BFCD      ; Subtypes four and three use +4. Two and one use -4.
81:BFCA  16  16   LDA #$FFFC
81:BFCD  16  16   CLC
81:BFCE  16  16   ADC $08
81:BFD0  16  16   STA $0008,X       ; Write integer fragment Y.
81:BFD3  16  16   JSL $849086       ; First generator call, with word A restored before masking.
81:BFD7  16  16   AND #$01FF
81:BFDA  16  16   CLC
81:BFDB  16  16   ADC #$0080        ; Add 128 to the low nine bits. The unsigned speed range is 128 through 639.
81:BFDE  16  16   PHA
81:BFDF  16  16   LDA $0000
81:BFE2  16  16   INC A
81:BFE3  16  16   LSR A             ; Test parity of subtype plus one.
81:BFE4  16  16   PLA
81:BFE5  16  16   BCS $81:BFEB      ; Even subtype keeps positive VX. Otherwise negate it.
81:BFE7  16  16   EOR #$FFFF
81:BFEA  16  16   INC A
81:BFEB  16  16   STA $001A,X       ; Write signed VX.
81:BFEE  16  16   JSL $849086       ; Second generator call.
81:BFF2  16  16   AND #$03FF        ; Start with ten bits of upward speed.
81:BFF5  16  16   PHA
81:BFF6  16  16   LDA $0000
81:BFF9  16  16   DEC A
81:BFFA  16  16   LSR A
81:BFFB  16  16   LSR A             ; Put bit one of subtype minus one into carry.
81:BFFC  16  16   PLA
81:BFFD  16  16   BCS $81:C002      ; Subtypes two and one retain only nine bits.
81:BFFF  16  16   AND #$01FF
81:C002  16  16   STA $001C,X       ; Write nonnegative initial VY. The two lower fragments allow 0..1023 and the two upper ones 0..511.
81:C005  16  16   SEP #$20
```

### 81:C007

Emit up to four related records in descending subtype order.

```asm
; Source    M   X   Instruction       Interpretation
81:C007   8  16   DEC $0000         ; Decrement the byte counter only on a completed record.
81:C00A   8  16   BNE $81:BF94      ; Try another record unless subtype one was just emitted.
81:C00C   8  16   SEP #$30          ; Normalize widths on both exits.
```

### 81:C00E

Emit up to four related records in descending subtype order.

```asm
; Source    M   X   Instruction       Interpretation
81:C00E   8   8   RTS               ; Return to the local caller.
```

### 84:9FE6

Enter the player action used by this block.

```asm
; Source    M   X   Instruction       Interpretation
84:9FE6   8   8   LDA #$1E
84:9FE8   8   8   STA $0BAA         ; Select player action $1E.
84:9FEB   8   8   STZ $0BAB         ; Reset its substate.
84:9FEE   8   8   STA $0C16         ; Store the same value at $0C16.
84:9FF1   8   8   RTL
```

### 84:9FFE

Clear the action on eligible timeout.

```asm
; Source    M   X   Instruction       Interpretation
84:9FFE   8   8   STZ $0BAA         ; Reset the player action.
84:A001   8   8   STZ $0BAB         ; Reset its substate.
84:A004   8   8   STZ $0C16         ; Clear the marker.
84:A007   8   8   RTL
```

### 81:F5CB

A separate code path can write the adjacent byte.

```asm
; Source    M   X   Instruction       Interpretation
81:F5CB  16   8   SEP #$20          ; Normalize A to a byte.
```

### 81:F5CD

A separate code path can write the adjacent byte.

```asm
; Source    M   X   Instruction       Interpretation
81:F5CD   8   8   LDA #$01
81:F5CF   8   8   STA $0BE4         ; Store one at $0BE4. This establishes a writer, not a simultaneous freeze trigger.
81:F5D2   8   8   LDA #$08
81:F5D4   8   8   STA $0BD7
81:F5D7   8   8   BRA $81:F5DF
```

### 81:BB77

An independent parent path can also emit the same fragments.

```asm
; Source    M   X   Instruction       Interpretation
81:BB77   8   8   LDY #$27
81:BB79   8   8   LDA ($0C),Y
81:BB7B   8   8   AND #$7F          ; Read health through the same owner field.
81:BB7D   8   8   BNE $81:BB83
81:BB7F   8   8   JML $8283A3       ; Retire when the owner is gone.
```

### 81:BB83

An independent parent path can also emit the same fragments.

```asm
; Source    M   X   Instruction       Interpretation
81:BB83   8   8   LDX $01
81:BB85   8   8   JSR ($BBDC,X)     ; Advance the projectile state.
81:BB88   8   8   LDA $2B
81:BB8A   8   8   AND #$03
81:BB8C   8   8   BEQ $81:BB9B      ; Only a side-contact mask hit reaches the burst here.
81:BB8E   8   8   LDA #$78
81:BB90   8   8   JSL $8088A2
81:BB94   8   8   JSR $BF8F         ; Use the same helper without a subtype-zero block.
81:BB97   8   8   JML $8283A3       ; Release the projectile after the fragment attempts.
```

### 81:BD4A

A sculpture path also calls the burst helper.

```asm
; Source    M   X   Instruction       Interpretation
81:BD4A   8   8   JSL $848EEA
81:BD4E   8   8   LDA $0F
81:BD50   8   8   BPL $81:BD75      ; Wait when animation bit 7 is clear.
81:BD52   8   8   JSL $8491BE       ; Terrain resolution refreshes +$2B.
81:BD56   8   8   LDA $2B
81:BD58   8   8   BEQ $81:BD61      ; No contact skips the burst.
81:BD5A   8   8   JSR $BF8F         ; Call the same four-way emitter.
81:BD5D   8   8   JML $8283A3       ; Release the sculpture.
```

### 82:8358

The upstream projectile pool is separate.

```asm
; Source    M   X   Instruction       Interpretation
82:8358   8   8   REP #$30          ; The following path uses 16-bit A and 16-bit indexes.
```

### 82:835A

The upstream projectile pool is separate.

```asm
; Source    M   X   Instruction       Interpretation
82:835A  16  16   LDX #$1428        ; Search at $1428.
82:835D  16  16   LDA $0000,X
82:8360  16  16   BEQ $82:833B      ; Free leading word uses the same Z-set return.
82:8362  16  16   TXA
82:8363  16  16   CLC
82:8364  16  16   ADC #$0040        ; Step 64.
82:8367  16  16   TAX
82:8368  16  16   CPX #$1628
82:836B  16  16   BCC $82:835D      ; Stop before $1628 after eight candidates.
82:836D  16  16   SEP #$20
```

### 82:836F

The upstream projectile pool is separate.

```asm
; Source    M   X   Instruction       Interpretation
82:836F   8  16   LDA #$01
82:8371   8  16   RTL               ; Return to the long-call site.
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `EnemyExtractor/Data/catalog.json`
- `docs/parity/penguin-fight/README.md`
- `XSharp/Engine/Entities/Enemies/Bosses/ChillPenguin/ChillPenguin.cs`
- `XSharp/Engine/Entities/Enemies/Bosses/ChillPenguin/PenguinSnow.cs`
- `XSharp/Engine/Entities/Enemies/Bosses/ChillPenguin/PenguinFrozenBlock.cs`
- `XSharp/Engine/Entities/Enemies/Bosses/ChillPenguin/PenguinIce.cs`
- `XSharp/Engine/Entities/Enemies/Bosses/ChillPenguin/PenguinIceExplosionEffect.cs`
- `XSharp.Tests/ChillPenguinAttackTests.cs`

## Open questions

- Static analysis only. The local Penguin fight document reports 299 at update 1856 and 288 at 1857, consistent with immediate countdown followed by an accelerated tick. This review did not replay that movie. Placement of the boss does not prove the timing or success of any particular snow or fragment allocation.
- PenguinFrozenBlock.AdvanceTimer uses a fresh high-button mask. A nonzero $0BE4 alone would also satisfy this image’s 16-bit branch. The separate writer shown here does not prove that combination occurs during Penguin combat. Likewise the host initial value 299 describes a first visit without the extra subtraction.
- PenguinIce.SpawnFragments requests four managed effects. The native loop may stop sooner, consumes two generator calls per success and tries to allocate before clearing the old block. No assertion is made about equivalent pool pressure elsewhere in the host. The native fragment entry only loads acceleration on its initialization visit.
- The owner test reads the saved slot directly and checks the low seven health bits, without an ID or generation check. Owner death at entry skips the ordinary block cleanup, so this routine alone cannot establish who restores player control in a simultaneous boss defeat.
- Other attacks can enter the shared fragment loop. Their complete behavior, animation timing, other owners and slot reuse after retirement are outside the reviewed path. Status interpretations are limited to the demonstrated branches.
