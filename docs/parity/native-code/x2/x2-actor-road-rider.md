# X2 — Road Rider attachment and bouncing projectile

X2 USA SHA-1 637079014421563283CDED6AEAA0604597B2E33C. The stage 07 package has type 3 ID $47 at rows 63, 64 and 67 with subtype zero and row 75 at (4463,4950) with subtype $80. The rider requires a type 1 ID $30 companion. If no slot is free, initialization immediately releases the rider. The companion follows at Y minus 12 and tests the shared counter $09CC every visit. On multiples of 64 it can request hostile projectile $1E, either six pixels per update along the inherited facing or one pixel per update opposite it. Both start with upward speed six and gravity one quarter pixel per update squared. Two floor responses halve the negated vertical speed. A third selects a stationary wait. This indirect firing path extends the earlier body-only review. The absolute ROM reads assume gameplay DBR $06, consistent with $00:8038..803B. Indirect code tables use the current program bank. All addresses here execute in ROM.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Road Rider direct page | +$01 | 1 | Main state byte. Zero initializes and two dispatches normal behavior. | `02:A873`, `02:A875` |
| Road Rider direct page | +$02 | 1 | Movement byte offset. Drive is 0, ascent has aliases 2 and 6, fall is 4. | `02:A927`, `02:A929`, `02:A42C`, `02:A3C4` |
| Road Rider direct page | +$03 | 1 | Entry latch reset when movement state changes. | `02:A42E`, `02:A9A5`, `02:A9D5` |
| Road Rider direct page | +$0B | 1 | Bit 7 selects rear entry. The initial word BIT at +$0A sees this bit as N. | `02:A89C`, `02:A8DC` |
| Road Rider direct page | +$11 | 1 | Published attributes. Facing in bit 6 passes to the linked companion. | `02:A921`, `02:A96A`, `03:F46D` |
| Road Rider direct page | +$19 | 1 | Previous terrain flags saved before movement. Bits 0..1 break the rider, bit 2 is floor and bit 3 ceiling. | `02:A925`, `02:A954`, `02:A97D`, `02:A9BB`, `02:A9EB` |
| Road Rider direct page | +$1A | 2 | Signed horizontal velocity in 1/256 pixel per update units. Rear-entry magnitude may double. | `02:A8B8`, `02:A8F6` |
| Road Rider direct page | +$27 | 1 | HP initialized to eight. The companion inspects only the low seven bits. | `02:A88C`, `03:F487` |
| Road Rider direct page | +$33 | 1 | Direction bit $40 means right. The two rear-entry branches overwrite the ordinary facing choice. | `02:A8D8`, `02:A8E8`, `02:A968` |
| Road Rider direct page | +$3D | 1 | Ground speed table byte offset. Zero unless the mode gate passes. No mask is applied to the copied byte. | `02:A98F`, `02:A996`, `02:A999` |
| Companion direct page, 32-byte slot | +$01 | 1 | Main state offset 0, 2 or 4. A zero owner HP test selects delayed retirement. | `03:F433`, `03:F440`, `03:F490` |
| Companion direct page, 32-byte slot | +$02 | 1 | Firing table byte offset. Zero returns immediately, two chooses subtype 0 and four chooses subtype 1. | `03:F49A`, `03:F533`, `03:F4C4` |
| Companion direct page, 32-byte slot | +$03 | 1 | One-attempt latch. An allocation failure does not clear it. | `03:F535`, `03:F4AD`, `03:F4D1`, `03:F53F` |
| Companion direct page, 32-byte slot | +$05 | 2 | Owner integer X, in pixels. | `03:F460`, `03:F522` |
| Companion direct page, 32-byte slot | +$08 | 2 | Owner integer Y minus twelve, in pixels. | `03:F469`, `08:E2D9` |
| Companion direct page, 32-byte slot | +$0C | 2 | Owner slot address copied from D. Verified only by nonzero active byte and ID $47. | `02:AA3C`, `03:F458`, `03:F4E8`, `03:F4ED` |
| Companion direct page, 32-byte slot | +$10 | 1 | Pose-derived base selector. Zero selects firing sequences 6 and 8, nonzero selects $0A and $0C. | `03:F50A`, `03:F4B1`, `03:F4D5` |
| Companion direct page, 32-byte slot | +$11 | 1 | Inherits the owner facing bit. Forwarded to the projectile before its first update. | `03:F47C`, `03:F528`, `03:F54B` |
| Companion direct page, 32-byte slot | +$1F | 1 | Last owner pose after removing bit 7. Initially $FF. | `03:F444`, `03:F500`, `03:F504` |
| Projectile direct page, 64-byte slot | +$01 | 1 | Main state. Terminal 4 requests a break and frees the slot on the next dispatch. | `04:D63E`, `04:D64B`, `04:D702` |
| Projectile direct page, 64-byte slot | +$02 | 1 | Motion state. Zero moves and rebounds. Two waits on the ground. | `04:D6A2`, `04:D6DD` |
| Projectile direct page, 64-byte slot | +$0B | 1 | Shot parameter. Zero selects +6 and nonzero selects -1 before mirroring. | `03:F551`, `04:D674`, `04:D676` |
| Projectile direct page, 64-byte slot | +$11 | 1 | A word BIT at +$10 selects reflected launch velocity using bit 6 of this byte. Replaced during the first active visit. | `03:F54B`, `04:D67B`, `04:D6A0` |
| Projectile direct page, 64-byte slot | +$1A | 2 | Signed horizontal velocity with 8 fractional bits. | `04:D683`, `00:D936` |
| Projectile direct page, 64-byte slot | +$1C | 2 | Signed upward velocity with 8 fractional bits. Starts at $0600. | `04:D668`, `04:D6ED`, `00:D928` |
| Projectile direct page, 64-byte slot | +$1E | 2 | Low byte is $40 vertical acceleration, high byte is zero horizontal acceleration. | `04:D66D`, `00:D91D`, `00:D92B` |
| Projectile direct page, 64-byte slot | +$20 | 2 | Descriptor at $06:E127. Centered contact half extents 4 by 4 and terrain half extents 4 by 4 with lateral inset 3. | `04:D688`, `04:D6A7` |
| Projectile direct page, 64-byte slot | +$26 | 1 | Positive contact input for the common player interaction path. | `04:D651`, `08:D963` |
| Projectile direct page, 64-byte slot | +$27 | 1 | Projectile HP, initialized to four. | `04:D657`, `08:D754` |
| Projectile direct page, 64-byte slot | +$2B | 1 | Prior terrain flags consumed before the new terrain sample. Bit 2 marks floor contact. No explicit clear in this projectile initializer. | `04:D6D1`, `04:D6FA`, `04:D6A7` |
| Projectile direct page, 64-byte slot | +$37 | 1 | Remaining floor-positive visits, initialized to three. | `04:D68E`, `04:D6D7` |
| Projectile direct page, 64-byte slot | +$38 | 1 | Remaining stationary visits, initialized to 60. | `04:D6E1`, `04:D6F6` |
| Low RAM | +$09CC | 1 | Global phase byte. The child tests its low six bits, independent of the age of the rider. | `03:F511`, `03:F514` |
| Low RAM | +$0CD8 | 1 | Mode bit 6 affects ordinary facing, rear-entry speed and ground routing. | `02:A8D1`, `02:A8EA`, `02:A991` |
| Low RAM | +$0D05 | 1 | Nonzero enables rear-entry doubling when the mode bit is set. Also copied directly into the ground speed offset. | `02:A8F1`, `02:A996` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:FC1C` | `BD FD` | `00` | `00:FDBD` | `00:D225` | Enemy ID $47 at $FB8E + 2 * $47. |
| `02:A878` | `7C A8` | `02` | `02:A87C` | `02:A875` | Rider setup at offset zero. |
| `02:A87A` | `17 A9` | `02` | `02:A917` | `02:A875` | Active body at offset two. |
| `02:A970` | `78 A9` | `02` | `02:A978` | `02:A929` | Drive branch. |
| `02:A972` | `A1 A9` | `02` | `02:A9A1` | `02:A929` | First ascent entry. |
| `02:A974` | `D1 A9` | `02` | `02:A9D1` | `02:A929` | Fall branch. |
| `02:A976` | `A1 A9` | `02` | `02:A9A1` | `02:A929` | Crest offset six aliases ascent. |
| `02:A8BB` | `EE B2` | `06` | `06:B2EE` | `02:A8BA` | Body collision descriptor. |
| `00:F6B3` | `C7 F7` | `00` | `00:F7C7` | `00:D01C` | Type 1 ID $30 at $F653 + $60. |
| `03:F438` | `3E F4` | `03` | `03:F43E` | `03:F435` | Companion initialization. |
| `03:F43A` | `56 F4` | `03` | `03:F456` | `03:F435` | Follow owner. |
| `03:F43C` | `E4 F4` | `03` | `03:F4E4` | `03:F435` | Delayed companion retirement. |
| `03:F4A3` | `CC F4` | `03` | `03:F4CC` | `03:F49C` | No firing sequence active. |
| `03:F4A5` | `A9 F4` | `03` | `03:F4A9` | `03:F49C` | Forward shot. |
| `03:F4A7` | `CD F4` | `03` | `03:F4CD` | `03:F49C` | Reverse shot. |
| `03:F508` | `58 EE` | `06` | `06:EE58` | `03:F507` | Data-bank-relative base of the byte table indexed by masked pose. |
| `00:FA73` | `2E FB` | `00` | `00:FB2E` | `00:D1BE` | Hostile projectile ID $1E at $FA37 + $3C. |
| `04:D643` | `49 D6` | `04` | `04:D649` | `04:D640` | Projectile initialization. |
| `04:D645` | `98 D6` | `04` | `04:D698` | `04:D640` | Active projectile. |
| `04:D647` | `05 D7` | `04` | `04:D705` | `04:D640` | Delayed break. |
| `04:D6CD` | `D1 D6` | `04` | `04:D6D1` | `04:D6A4` | Movement and rebound. |
| `04:D6CF` | `F6 D6` | `04` | `04:D6F6` | `04:D6A4` | Ground wait. |
| `04:D686` | `27 E1` | `06` | `06:E127` | `04:D685` | Projectile descriptor. |
| `00:FDBE` | `73 A8 02` | encoded | `02:A873` | `00:FDBD` | Road Rider long call. |
| `02:A910` | `2B AA` | `02` | `02:AA2B` | `02:A90F` | Allocate the mandatory companion. |
| `02:AA2C` | `97 DA 00` | encoded | `00:DA97` | `02:AA2B` | First free type 1 record. |
| `02:A945` | `4B DB 00` | encoded | `00:DB4B` | `02:A944` | Release a failed or retired rider. |
| `00:F7C8` | `33 F4 03` | encoded | `03:F433` | `00:F7C7` | Companion long call. |
| `03:F47F` | `E8 F4` | `03` | `03:F4E8` | `03:F47E` | Owner check. |
| `03:F484` | `5C DB 00` | encoded | `00:DB5C` | `03:F483` | Detach an invalid owner. |
| `03:F493` | `F8 F4` | `03` | `03:F4F8` | `03:F492` | Synchronize pose. |
| `03:F498` | `11 F5` | `03` | `03:F511` | `03:F497` | Choose shot. |
| `03:F4BE` | `38 F5` | `03` | `03:F538` | `03:F4BD` | Attempt subtype zero. |
| `03:F4E2` | `38 F5` | `03` | `03:F538` | `03:F4E1` | Attempt subtype one. |
| `03:F53C` | `1C DB 00` | encoded | `00:DB1C` | `03:F53B` | Allocate from the projectile pool. |
| `03:F557` | `D4 E2 08` | encoded | `08:E2D4` | `03:F556` | Copy spawn point. |
| `00:D167` | `AA D1` | `00` | `00:D1AA` | `00:D166` | Enter projectile dispatch. |
| `00:FB2F` | `3E D6 04` | encoded | `04:D63E` | `00:FB2E` | Projectile long call. |
| `04:D6C0` | `52 D7 08` | encoded | `08:D752` | `04:D6BF` | Test contact. |
| `04:D6B8` | `67 DB 00` | encoded | `00:DB67` | `04:D6B7` | Release the projectile. |
| `04:D6F2` | `19 D9 00` | encoded | `00:D919` | `04:D6F1` | Integrate motion. |
| `08:D775` | `63 D9` | `08` | `08:D963` | `08:D774` | Player branch after an overlap. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:8038

Data-bank setup used as evidence for the absolute table reads.

```asm
; Source    M   X   Instruction       Interpretation
00:8038   8   8   LDA #$06
00:803A   8   8   PHA
00:803B   8   8   PLB               ; Pop $06 into DBR. The actor calls below do not select the absolute ROM table bank themselves.
```

### 00:D1C7

Regular enemy slot dispatch.

```asm
; Source    M   X   Instruction       Interpretation
00:D1C7  16   8   SEP #$30          ; Force byte widths before selecting a live record.
00:D1C9   8   8   LDA $00
00:D1CB   8   8   BEQ $00:D1D0      ; Skip inactive slots.
00:D1CD   8   8   JSR $D211         ; D holds the current 64-byte enemy record.
```

### 00:D211

Save prior integer coordinates and select the enemy.

```asm
; Source    M   X   Instruction       Interpretation
00:D211   8   8   REP #$20
00:D213  16   8   LDA $05
00:D215  16   8   STA $22           ; Save X for terrain resolution.
00:D217  16   8   LDA $08
00:D219  16   8   STA $24           ; Save Y.
00:D21B  16   8   SEP #$20
00:D21D   8   8   LDA #$80
00:D21F   8   8   TRB $0E           ; Clear bit 7 of the visibility byte.
00:D221   8   8   LDA $0A
00:D223   8   8   ASL A
00:D224   8   8   TAX
00:D225   8   8   JMP ($FB8E,X)     ; ID $47 doubles to $8E and addresses $00:FC1C.
```

### 00:FDBD

Road Rider veneer.

```asm
; Source    M   X   Instruction       Interpretation
00:FDBD   8   8   JSL $02A873       ; Enter bank $02. RTS returns to the slot pass, including after long-tail cleanup.
00:FDC1   8   8   RTS
```

### 02:A873

Dispatch the body.

```asm
; Source    M   X   Instruction       Interpretation
02:A873   8   8   LDX $01
02:A875   8   8   JMP ($A878,X)     ; Main state is the raw byte offset 0 or 2.
```

### 02:A87C

Reject another occupied rider.

```asm
; Source    M   X   Instruction       Interpretation
02:A87C   8   8   JSL $08DE15       ; Scan same-ID records with the current slot excluded.
02:A880   8   8   TYA
02:A881   8   8   BEQ $02:A886      ; Only Y zero continues to setup.
02:A883   8   8   JMP $A944         ; Duplicates take the linked row release path.
```

### 02:A886

Initialize the rider, handle rear entry and require an attachment.

```asm
; Source    M   X   Instruction       Interpretation
02:A886   8   8   JSL $00DA22       ; Common setup sets state 2, loads resource metadata and zeroes velocity words.
02:A88A   8   8   LDA #$08
02:A88C   8   8   STA $27           ; Set eight HP.
02:A88E   8   8   LDA #$04
02:A890   8   8   STA $12
02:A892   8   8   STZ $2F           ; Allow ordinary floor lookahead.
02:A894   8   8   LDA #$02
02:A896   8   8   STA $26           ; Set body contact input to two.
02:A898   8   8   STA $28           ; Select resistance row two.
02:A89A   8   8   REP #$31          ; Widen A and indexes, clearing carry.
02:A89C  16  16   BIT $0A           ; Word BIT sees the sign of the subtype at +$0B.
02:A89E  16  16   BPL $02:A8BA      ; Only a negative subtype shifts the starting X.
02:A8A0  16  16   LDA #$FF00
02:A8A3  16  16   LDY #$0300
02:A8A6  16  16   LDX $09DD
02:A8A9  16  16   CPX $05
02:A8AB  16  16   BCC $02:A8B3      ; Player left of marker keeps -256 and +$0300. Equality selects +256 and -$0300.
02:A8AD  16  16   LDA #$0100
02:A8B0  16  16   LDY #$FD00
02:A8B3  16  16   CLC
02:A8B4  16  16   ADC $05
02:A8B6  16  16   STA $05           ; Replace only the integer X word.
02:A8B8  16  16   STY $1A           ; Install the rear-entry velocity.
02:A8BA  16  16   LDA #$B2EE
02:A8BD  16  16   STA $20           ; Select the bank-$06 body descriptor.
02:A8BF  16  16   LDA #$2000
02:A8C2  16  16   STA $1E           ; Clear vertical acceleration and set horizontal magnitude $20.
02:A8C4  16  16   SEP #$20
02:A8C6   8  16   LDA #$00
02:A8C8   8  16   LDX $09DD
02:A8CB   8  16   CPX $05
02:A8CD   8  16   BCS $02:A8D1      ; Player X at or right of the adjusted position initially selects zero.
02:A8CF   8  16   LDA #$40
02:A8D1   8  16   BIT $0CD8
02:A8D4   8  16   BVS $02:A8D8      ; Bit 6 of $0CD8 suppresses inversion of that provisional direction.
02:A8D6   8  16   EOR #$40
02:A8D8   8  16   STA $33           ; Store direction in bit 6.
02:A8DA   8  16   SEP #$10
02:A8DC   8   8   LDA $0B
02:A8DE   8   8   BPL $02:A8FA      ; Ordinary entries skip the velocity-based override.
02:A8E0   8   8   LDA #$00
02:A8E2   8   8   BIT $1B
02:A8E4   8   8   BMI $02:A8E8      ; Negative horizontal speed selects zero. Nonnegative selects $40.
02:A8E6   8   8   LDA #$40
02:A8E8   8   8   STA $33           ; Rear entries use the velocity sign for direction.
02:A8EA   8   8   BIT $0CD8
02:A8ED   8   8   BVC $02:A8FA      ; Only mode bit 6 permits the extra speed test.
02:A8EF   8   8   REP #$20
02:A8F1  16   8   LDX $0D05         ; Indexes remain byte-sized. Read only the low byte at $0D05.
02:A8F4  16   8   BEQ $02:A8F8      ; Skip the doubling on zero.
02:A8F6  16   8   ASL $1A           ; Double the entire signed velocity word, taking magnitude from three to six.
02:A8F8  16   8   SEP #$20
02:A8FA   8   8   JSL $08CD5E       ; Resolve initial terrain after any repositioning.
02:A8FE   8   8   JSL $08D6FA       ; Classify the sampled floor.
02:A902   8   8   STA $35           ; Seed the current grade.
02:A904   8   8   STA $36           ; Seed its previous value identically.
02:A906   8   8   STZ $3D           ; Reset the movement table offset.
02:A908   8   8   STZ $10           ; Reset local motion flags.
02:A90A   8   8   LDA #$00
02:A90C   8   8   JSR $A619         ; Select the initial body sequence.
02:A90F   8   8   JSR $AA2B         ; Request a linked type 1 actor immediately.
02:A912   8   8   BEQ $02:A917      ; Success enters the live body update on this same visit.
02:A914   8   8   JMP $A944         ; Failure releases the rider instead of waiting for a free companion slot.
```

### 02:A917

Active rider and common break path.

```asm
; Source    M   X   Instruction       Interpretation
02:A917   8   8   JSL $00D813       ; Check the outer camera bounds.
02:A91B   8   8   BCS $02:A944      ; Out of range skips the break effects and directly releases.
02:A91D   8   8   LDA $7F8323
02:A921   8   8   STA $11           ; Refresh the base attributes.
02:A923   8   8   LDA $2B
02:A925   8   8   STA $19           ; Cache prior terrain results before dispatch.
02:A927   8   8   LDX $02
02:A929   8   8   JSR ($A970,X)     ; Select body movement using the even offset at +$02.
02:A92C   8   8   JSL $08D79A       ; Check weapon interaction.
02:A930   8   8   BEQ $02:A94C      ; Zero proceeds to contact and terrain.
02:A932   8   8   BPL $02:A948      ; A positive result takes the attribute-clear path.
02:A934   8   8   JSR $A6B2         ; Negative outcome or cached wall contact requests the first debris batch.
02:A937   8   8   JSR $AA73         ; Request a second batch.
02:A93A   8   8   LDA #$03
02:A93C   8   8   JSL $08DFF5       ; Invoke the drop routine with selector three.
02:A940   8   8   JSL $08E0F0       ; Request the break effect.
02:A944   8   8   JML $00DB4B       ; Release the body and its event link. The companion checks its owner independently.
```

### 02:A948

Contact, grade history and published facing.

```asm
; Source    M   X   Instruction       Interpretation
02:A948   8   8   LDA #$0E
02:A94A   8   8   TRB $11           ; Clear attribute bits 1..3 for a positive interaction result.
02:A94C   8   8   JSL $08D752       ; Check player or vehicle contact.
02:A950   8   8   JSL $08CD5E       ; Refresh terrain flags.
02:A954   8   8   LDA $19
02:A956   8   8   BIT #$03
02:A958   8   8   BNE $02:A934      ; Use the saved lateral bits, not the newly sampled bits, to break.
02:A95A   8   8   LDA $35
02:A95C   8   8   STA $36           ; Keep the prior grade.
02:A95E   8   8   JSL $08D6FA       ; Classify this sample.
02:A962   8   8   STA $35           ; Publish the new grade.
02:A964   8   8   LDA $11
02:A966   8   8   AND #$3F
02:A968   8   8   ORA $33
02:A96A   8   8   STA $11           ; Replace the high attribute bits with the direction. The companion later reads bit 6 here.
02:A96C   8   8   JML $00D859       ; Tail-call visibility processing.
```

### 02:AA2B

Request a companion record.

```asm
; Source    M   X   Instruction       Interpretation
02:AA2B   8   8   JSL $00DA97       ; The type 1 allocator returns byte A and word indexes.
```

### 02:AA2F

Use Z to distinguish a mandatory companion from allocation failure.

```asm
; Source    M   X   Instruction       Interpretation
02:AA2F   8  16   BNE $02:AA42      ; Z clear skips all writes and reaches SEP with Z still clear.
02:AA31   8  16   INC $0000,X       ; Mark the chosen child active.
02:AA34   8  16   LDA #$30
02:AA36   8  16   STA $000A,X       ; Select type 1 ID $30.
02:AA39   8  16   REP #$20
02:AA3B  16  16   TDC
02:AA3C  16  16   STA $000C,X       ; Copy the parent direct-page address into child +$0C as a word.
02:AA3F  16  16   LDY #$0000        ; Explicitly set Z using a 16-bit zero in Y.
02:AA42  16  16   SEP #$30          ; Restore byte widths without changing Z. The parent branches on it at $02:A912.
02:AA44   8   8   RTS
```

### 00:DA97

First free type 1 slot.

```asm
; Source    M   X   Instruction       Interpretation
00:DA97   8   8   REP #$30          ; Force word A and indexes.
00:DA99  16  16   LDX #$1818        ; Scan 40 records at $1818..$1CF8.
00:DA9C  16  16   LDA $0000,X
00:DA9F  16  16   BEQ $00:DAFF      ; The entire leading word must be zero.
00:DAA1  16  16   TXA
00:DAA2  16  16   CLC
00:DAA3  16  16   ADC #$0020        ; Advance by 32 bytes.
00:DAA6  16  16   TAX
00:DAA7  16  16   CPX #$1D18
00:DAAA  16  16   BCC $00:DA9C      ; Stop at $1D18 exclusive.
00:DAAC  16  16   SEP #$20
00:DAAE   8  16   LDA #$01          ; A full pool returns Z clear.
00:DAB0   8  16   RTL
```

### 00:DAFF

Shared free-slot return.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; SEP sets Z and M while leaving X/Y wide. The allocator only locates a slot.
00:DB01   8  16   RTL
```

### 00:D00E

Regular type 1 dispatch.

```asm
; Source    M   X   Instruction       Interpretation
00:D00E  16   8   SEP #$30          ; Narrow registers after installing the child record in D.
00:D010   8   8   LDA $00
00:D012   8   8   BEQ $00:D01F      ; Ignore inactive slots.
00:D014   8   8   LDA #$80
00:D016   8   8   TRB $0E           ; Clear the previous visibility high bit.
00:D018   8   8   LDA $0A
00:D01A   8   8   ASL A
00:D01B   8   8   TAX
00:D01C   8   8   JSR ($F653,X)     ; ID $30 selects offset $60 in the near word table.
```

### 00:F7C7

Companion veneer.

```asm
; Source    M   X   Instruction       Interpretation
00:F7C7   8   8   JSL $03F433       ; Transfer control to the companion in bank $03.
00:F7CB   8   8   RTS
```

### 03:F433

Dispatch the linked companion.

```asm
; Source    M   X   Instruction       Interpretation
03:F433   8   8   LDX $01
03:F435   8   8   JMP ($F438,X)     ; Offsets 0, 2 and 4 select initialization, following and retirement.
```

### 03:F43E

Initialize then fall through to following.

```asm
; Source    M   X   Instruction       Interpretation
03:F43E   8   8   LDA #$02
03:F440   8   8   STA $01           ; Set state 2 for subsequent visits.
03:F442   8   8   LDA #$FF
03:F444   8   8   STA $1F           ; Force an initial pose mismatch with sentinel $FF.
03:F446   8   8   LDA #$78
03:F448   8   8   STA $16           ; Select animation group $78.
03:F44A   8   8   LDA $7F827A
03:F44E   8   8   STA $18           ; Store its resource page.
03:F450   8   8   LDA $7F837A
03:F454   8   8   STA $11           ; Start with its base attributes.
```

### 03:F456

Mirror the owner position and facing before checking identity.

```asm
; Source    M   X   Instruction       Interpretation
03:F456   8   8   REP #$31          ; Select word registers and clear carry.
03:F458  16  16   LDX $0C           ; Load the 16-bit owner slot address.
03:F45A  16  16   LDA $0005,X
03:F45D  16  16   ADC #$0000
03:F460  16  16   STA $05           ; Copy integer X without an offset.
03:F462  16  16   LDA $0008,X
03:F465  16  16   CLC
03:F466  16  16   ADC #$FFF4
03:F469  16  16   STA $08           ; Copy integer Y minus twelve pixels.
03:F46B  16  16   SEP #$20
03:F46D   8  16   LDA $0011,X       ; Read the owner attributes as a byte.
03:F470   8  16   AND #$40
03:F472   8  16   STA $0000         ; Keep owner facing bit 6 in absolute scratch.
03:F475   8  16   LDA $11
03:F477   8  16   AND #$3F
03:F479   8  16   ORA $0000
03:F47C   8  16   STA $11           ; Merge that bit into the low six child attribute bits.
03:F47E   8  16   JSR $F4E8         ; Check that the owner is active and still ID $47.
03:F481   8  16   BEQ $03:F487      ; Only Z set keeps the child.
03:F483   8  16   JML $00DB5C       ; A failed owner check frees the slot without interpreting +$0C as a camera link.
```

### 03:F487

Follow owner health and process this visit even after selecting retirement.

```asm
; Source    M   X   Instruction       Interpretation
03:F487   8  16   LDA $0027,X
03:F48A   8  16   AND #$7F
03:F48C   8  16   BNE $03:F492      ; Only the low seven HP bits prevent retirement.
03:F48E   8  16   LDA #$04
03:F490   8  16   STA $01           ; Queue state 4 for next dispatch. There is no early return here.
03:F492   8  16   JSR $F4F8         ; Synchronize the base sequence to changes in the owner pose.
03:F495   8  16   SEP #$10          ; Narrow the indexes before the firing scheduler.
03:F497   8   8   JSR $F511         ; Possibly replace the firing state on the shared counter boundary.
03:F49A   8   8   LDX $02
03:F49C   8   8   JSR ($F4A3,X)     ; Use the child state at +$02 as an even byte offset.
03:F49F   8   8   JML $00D859       ; Finish through the ordinary visibility service.
```

### 03:F4E4

Delayed retirement.

```asm
; Source    M   X   Instruction       Interpretation
03:F4E4   8   8   JML $00DB5C       ; Free locally without a camera-row write.
```

### 03:F4E8

Check the recorded owner slot.

```asm
; Source    M   X   Instruction       Interpretation
03:F4E8   8  16   LDA $0000,X
03:F4EB   8  16   BEQ $03:F4F5      ; A zero active byte fails.
03:F4ED   8  16   LDA $000A,X
03:F4F0   8  16   CMP #$47
03:F4F2   8  16   BNE $03:F4F5      ; Any ID other than $47 fails. Equality returns with Z set.
03:F4F4   8  16   RTS
```

### 03:F4F5

Rejected owner.

```asm
; Source    M   X   Instruction       Interpretation
03:F4F5   8  16   LDA #$01          ; Return a nonzero result.
03:F4F7   8  16   RTS
```

### 03:F4F8

Select the base sequence from the owner pose.

```asm
; Source    M   X   Instruction       Interpretation
03:F4F8   8  16   LDA #$00
03:F4FA   8  16   XBA               ; Arrange for zero in the hidden high accumulator byte before TAY.
03:F4FB   8  16   LDA $0017,X
03:F4FE   8  16   AND #$7F          ; Discard the pending-upload bit.
03:F500   8  16   CMP $1F
03:F502   8  16   BEQ $03:F510      ; An unchanged pose does not restart the sequence.
03:F504   8  16   STA $1F           ; Remember the new pose.
03:F506   8  16   TAY
03:F507   8  16   LDA $EE58,Y       ; DBR $06 addresses a byte lookup by pose. Pose 0 selects 0 and pose 2 selects 1.
03:F50A   8  16   STA $10           ; Save the selection for the two firing sequences.
03:F50C   8  16   JSL $08C690       ; Set the base sequence. This helper restores caller widths.
03:F510   8  16   RTS
```

### 03:F511

Select the next shot by shared phase and relative side.

```asm
; Source    M   X   Instruction       Interpretation
03:F511   8   8   LDA $09CC
03:F514   8   8   BIT #$3F
03:F516   8   8   BNE $03:F537      ; Only a zero low-six-bit value of $09CC starts or restarts a shot.
03:F518   8   8   REP #$10
03:F51A   8  16   LDA #$00
03:F51C   8  16   LDY #$0002        ; Default to state 2.
03:F51F   8  16   LDX $09DD
03:F522   8  16   CPX $05
03:F524   8  16   BCC $03:F528      ; Player X below child X keeps zero. Equality or greater selects $40.
03:F526   8  16   LDA #$40
03:F528   8  16   EOR $11
03:F52A   8  16   BIT #$40
03:F52C   8  16   BEQ $03:F531      ; Keep state 2 if player side matches inherited facing.
03:F52E   8  16   LDY #$0004        ; Otherwise choose state 4.
03:F531   8  16   SEP #$10
03:F533   8   8   STY $02           ; Overwrite the firing state on this boundary.
03:F535   8   8   STZ $03           ; Reset the one-shot gate even if a prior sequence was active.
03:F537   8   8   RTS
```

### 03:F4A9

State 2 fires subtype zero. Its tail is shared with state 4.

```asm
; Source    M   X   Instruction       Interpretation
03:F4A9   8   8   LDX $03
03:F4AB   8   8   BNE $03:F4C0      ; Skip repeated allocation once the substep has started.
03:F4AD   8   8   INC $03           ; Latch before requesting any projectile.
03:F4AF   8   8   LDA #$06
03:F4B1   8   8   LDX $10
03:F4B3   8   8   BEQ $03:F4B7      ; Choose selector 6 for base zero and $0A otherwise.
03:F4B5   8   8   LDA #$0A
03:F4B7   8   8   JSL $08C690       ; Initialize the firing sequence.
03:F4BB   8   8   LDA #$00
03:F4BD   8   8   JSR $F538         ; Request a projectile with parameter zero.
03:F4C0   8   8   LDX $0F
03:F4C2   8   8   BPL $03:F4C8      ; Keep the state until animation flag bit 7 is set.
03:F4C4   8   8   STZ $02           ; Return to state zero.
03:F4C6   8   8   STZ $03           ; Rearm the local substep.
03:F4C8   8   8   JSL $08C673       ; Advance the animation after the flag test.
03:F4CC   8   8   RTS               ; State zero also targets this bare return.
```

### 03:F4CD

State 4 fires subtype one.

```asm
; Source    M   X   Instruction       Interpretation
03:F4CD   8   8   LDX $03
03:F4CF   8   8   BNE $03:F4C0      ; Later visits use the state 2 animation tail.
03:F4D1   8   8   INC $03           ; Latch before the single request.
03:F4D3   8   8   LDA #$08
03:F4D5   8   8   LDX $10
03:F4D7   8   8   BEQ $03:F4DB      ; Choose selector 8 or $0C according to the base sequence.
03:F4D9   8   8   LDA #$0C
03:F4DB   8   8   JSL $08C690       ; Initialize the firing sequence.
03:F4DF   8   8   LDA #$01
03:F4E1   8   8   JMP $F538         ; Tail-jump with parameter one. This path skips the first-visit advance used by state 2.
```

### 03:F538

Attempt an enemy projectile allocation.

```asm
; Source    M   X   Instruction       Interpretation
03:F538   8   8   STA $0000         ; Store the selected subtype in absolute scratch.
03:F53B   8   8   JSL $00DB1C       ; Obtain an index into the separate eight-slot pool. Both outcomes return word indexes.
```

### 03:F53F

Publish a projectile without linking it to the owner.

```asm
; Source    M   X   Instruction       Interpretation
03:F53F   8  16   BNE $03:F55A      ; Skip creation when full. The substep latch remains set.
03:F541   8  16   INC $0000,X       ; Activate the selected slot.
03:F544   8  16   LDA #$1E
03:F546   8  16   STA $000A,X       ; Use hostile projectile ID $1E.
03:F549   8  16   LDA $11
03:F54B   8  16   STA $0011,X       ; Pass the companion attributes, including the inherited facing.
03:F54E   8  16   LDA $0000
03:F551   8  16   STA $000B,X       ; Pass subtype zero or one.
03:F554   8  16   REP #$20
03:F556  16  16   JSL $08E2D4       ; Copy both integer coordinates via a word-mode helper.
03:F55A  16  16   SEP #$30          ; Restore byte widths on either outcome.
03:F55C   8   8   RTS
```

### 08:E2D4

Copy child coordinates to the projectile.

```asm
; Source    M   X   Instruction       Interpretation
08:E2D4  16  16   LDA $05
08:E2D6  16  16   STA $0005,X       ; Store the X word, leaving the fractional byte alone.
08:E2D9  16  16   LDA $08
08:E2DB  16  16   STA $0008,X       ; Store the Y word the same way.
08:E2DE  16  16   RTL
```

### 00:DB1C

First-free projectile search.

```asm
; Source    M   X   Instruction       Interpretation
00:DB1C   8   8   REP #$30          ; Widen A and indexes.
00:DB1E  16  16   LDX #$1318        ; Start at $1318.
00:DB21  16  16   LDA $0000,X
00:DB24  16  16   BEQ $00:DAFF      ; A zero leading word selects the common success return.
00:DB26  16  16   TXA
00:DB27  16  16   CLC
00:DB28  16  16   ADC #$0040        ; Advance by 64 bytes.
00:DB2B  16  16   TAX
00:DB2C  16  16   CPX #$1518
00:DB2F  16  16   BCC $00:DB21      ; Exclusive end $1518 gives eight candidates.
00:DB31  16  16   SEP #$20
00:DB33   8  16   LDA #$01          ; Failure returns A=1 and Z clear.
00:DB35   8  16   RTL
```

### 00:D15A

Regular hostile projectile pass.

```asm
; Source    M   X   Instruction       Interpretation
00:D15A   8   8   REP #$20
00:D15C  16   8   LDA #$1318
00:D15F  16   8   TCD               ; Use a projectile slot as direct page.
00:D160  16   8   SEP #$30          ; Enter the handler in byte mode.
00:D162   8   8   LDA $00
00:D164   8   8   BEQ $00:D169      ; Skip inactive entries.
00:D166   8   8   JSR $D1AA         ; Call the dispatcher for this occupied slot.
```

### 00:D1AA

Projectile directory.

```asm
; Source    M   X   Instruction       Interpretation
00:D1AA   8   8   REP #$20
00:D1AC  16   8   LDA $05
00:D1AE  16   8   STA $22           ; Save prior X.
00:D1B0  16   8   LDA $08
00:D1B2  16   8   STA $24           ; Save prior Y.
00:D1B4  16   8   SEP #$20
00:D1B6   8   8   LDA #$80
00:D1B8   8   8   TRB $0E           ; Clear the high visibility bit.
00:D1BA   8   8   LDA $0A
00:D1BC   8   8   ASL A
00:D1BD   8   8   TAX
00:D1BE   8   8   JMP ($FA37,X)     ; Twice ID $1E selects byte offset $3C in this distinct table.
```

### 00:FB2E

Projectile veneer.

```asm
; Source    M   X   Instruction       Interpretation
00:FB2E   8   8   JSL $04D63E       ; Dispatch ID $1E to bank $04.
00:FB32   8   8   RTS
```

### 04:D63E

Select the projectile main state.

```asm
; Source    M   X   Instruction       Interpretation
04:D63E   8   8   LDX $01
04:D640   8   8   JMP ($D643,X)     ; Use the raw even state offset into three program-bank words.
```

### 04:D649

Launch from the companion and enter the live path immediately.

```asm
; Source    M   X   Instruction       Interpretation
04:D649   8   8   LDA #$02
04:D64B   8   8   STA $01           ; Set state 2.
04:D64D   8   8   LDA #$03
04:D64F   8   8   STA $28           ; Set resistance selector 3.
04:D651   8   8   STA $26           ; Set raw contact input 3.
04:D653   8   8   STZ $30           ; Clear the interaction inhibit.
04:D655   8   8   LDA #$04
04:D657   8   8   STA $27           ; Set four HP.
04:D659   8   8   LDA #$78
04:D65B   8   8   STA $16           ; Set animation group $78.
04:D65D   8   8   LDA $7F827A
04:D661   8   8   STA $18           ; Set the resource page.
04:D663   8   8   REP #$30
04:D665  16  16   LDA #$0600
04:D668  16  16   STA $1C           ; Upward initial speed $0600 = six pixels per update.
04:D66A  16  16   LDA #$0040
04:D66D  16  16   STA $1E           ; Gravity $40 subpixels per update squared. The word write also clears horizontal acceleration.
04:D66F  16  16   SEP #$10          ; Narrow X/Y only. The accumulator remains 16-bit.
04:D671  16   8   LDA #$0600
04:D674  16   8   LDX $0B
04:D676  16   8   BEQ $04:D67B      ; Subtype zero keeps $0600. Nonzero loads $FF00, minus one pixel per update.
04:D678  16   8   LDA #$FF00
04:D67B  16   8   BIT $10           ; Word BIT at +$10 reads V from bit 6 of inherited +$11.
04:D67D  16   8   BVS $04:D683      ; Right-facing keeps the signed base. Left-facing negates it.
04:D67F  16   8   EOR #$FFFF
04:D682  16   8   INC A
04:D683  16   8   STA $1A           ; Commit horizontal velocity before the active path replaces the attributes.
04:D685  16   8   LDA #$E127
04:D688  16   8   STA $20           ; Install the collision descriptor in bank $06.
04:D68A  16   8   SEP #$20
04:D68C   8   8   LDA #$03
04:D68E   8   8   STA $37           ; Seed the floor contact countdown with three.
04:D690   8   8   STA $0E           ; Seed a nonzero visibility byte to allow the first active pass.
04:D692   8   8   LDA #$0D
04:D694   8   8   JSL $08C690       ; Initialize sequence $0D and fall through.
```

### 04:D698

Advance motion, refresh terrain and check interactions.

```asm
; Source    M   X   Instruction       Interpretation
04:D698   8   8   LDA $0E
04:D69A   8   8   BEQ $04:D6B7      ; A zero visibility latch releases without a break request.
04:D69C   8   8   LDA $7F837A
04:D6A0   8   8   STA $11           ; Replace the launch-time attributes with the resource defaults.
04:D6A2   8   8   LDX $02
04:D6A4   8   8   JSR ($D6CD,X)     ; Call the motion substate before refreshing terrain.
04:D6A7   8   8   JSL $08CD5E       ; Resolve the current contact flags for the next visit.
04:D6AB   8   8   JSL $08D79A       ; Query weapon interactions.
04:D6AF   8   8   BEQ $04:D6BF      ; Zero goes directly to the contact test.
04:D6B1   8   8   BPL $04:D6BB      ; A positive result clears palette bits. A negative one takes the break path.
04:D6B3   8   8   JSL $08E0F0       ; Request break effects.
04:D6B7   8   8   JML $00DB67       ; Release the projectile record.
```

### 04:D6BB

Apply the contact response.

```asm
; Source    M   X   Instruction       Interpretation
04:D6BB   8   8   LDA #$0E
04:D6BD   8   8   TRB $11           ; Clear attribute bits 1..3 for a positive weapon response.
04:D6BF   8   8   JSL $08D752       ; Check player or vehicle contact.
04:D6C3   8   8   BNE $04:D6B3      ; A nonzero result routes to the break path.
04:D6C5   8   8   JSL $08C673       ; Advance the sequence on continuation.
04:D6C9   8   8   JML $00D859       ; Refresh visibility.
```

### 04:D6D1

Count prior floor responses.

```asm
; Source    M   X   Instruction       Interpretation
04:D6D1   8   8   LDA $2B
04:D6D3   8   8   BIT #$04
04:D6D5   8   8   BEQ $04:D6F1      ; Without bit 2, move normally.
04:D6D7   8   8   DEC $37           ; Decrement on every dispatched floor-positive visit, without an edge detector.
04:D6D9   8   8   BNE $04:D6E4      ; Counts two and one rebound.
04:D6DB   8   8   LDA #$02
04:D6DD   8   8   STA $02           ; Count zero selects the stationary substate.
04:D6DF   8   8   LDA #$3C
04:D6E1   8   8   STA $38           ; Load 60 visits. The transition skips movement.
04:D6E3   8   8   RTS
```

### 04:D6E4

Rebound and integrate.

```asm
; Source    M   X   Instruction       Interpretation
04:D6E4   8   8   REP #$20
04:D6E6  16   8   LDA $1C
04:D6E8  16   8   EOR #$FFFF
04:D6EB  16   8   INC A
04:D6EC  16   8   LSR A             ; Negate the 16-bit upward velocity modulo 65536, then shift right logically.
04:D6ED  16   8   STA $1C           ; For downward travel this yields half its magnitude rounded down.
04:D6EF  16   8   SEP #$20
04:D6F1   8   8   JSL $00D919       ; Subtract gravity before integrating. Noncontact visits enter directly here.
04:D6F5   8   8   RTS
```

### 04:D6F6

Wait while floor support persists.

```asm
; Source    M   X   Instruction       Interpretation
04:D6F6   8   8   DEC $38
04:D6F8   8   8   BEQ $04:D700      ; Timeout selects terminal state 4.
04:D6FA   8   8   LDA $2B
04:D6FC   8   8   BIT #$04
04:D6FE   8   8   BNE $04:D704      ; A positive floor latch continues waiting. Loss of support also ends the wait.
04:D700   8   8   LDA #$04
04:D702   8   8   STA $01           ; Set main state 4. The current visit still returns to terrain and interaction tests.
04:D704   8   8   RTS
```

### 04:D705

Deferred break.

```asm
; Source    M   X   Instruction       Interpretation
04:D705   8   8   JSL $08E0F0       ; Request break effects on the next state 4 dispatch.
04:D709   8   8   JML $00DB67       ; Free the projectile.
```

### 00:DB67

Projectile-specific release.

```asm
; Source    M   X   Instruction       Interpretation
00:DB67   8   8   REP #$20
00:DB69  16   8   STZ $00           ; Zero active and main state.
00:DB6B  16   8   STZ $02           ; Zero both substates.
00:DB6D  16   8   STZ $0E           ; Clear the visibility and animation flag word.
00:DB6F  16   8   STZ $2C           ; Clear the word at +$2C. This sequence does not clear +$2B.
00:DB71  16   8   SEP #$20
00:DB73   8   8   RTL
```

### 00:DB4B

Release a body with a possible camera row link.

```asm
; Source    M   X   Instruction       Interpretation
00:DB4B   8   8   SEP #$20
00:DB4D   8   8   REP #$10
00:DB4F   8  16   LDX $0C           ; Load the optional camera link.
00:DB51   8  16   BEQ $00:DB5C      ; Skip the bank change for a null link.
00:DB53   8  16   PHB
00:DB54   8  16   LDA #$7E
00:DB56   8  16   PHA
00:DB57   8  16   PLB               ; Select bank $7E.
00:DB58   8  16   STZ $0000,X       ; Clear the row status for potential readmission.
00:DB5B   8  16   PLB               ; Restore DBR.
```

### 00:DB5C

Local release shared with the companion.

```asm
; Source    M   X   Instruction       Interpretation
00:DB5C   8  16   REP #$20
00:DB5E  16  16   STZ $00           ; Clear active and state. The companion can also enter with byte indexes.
00:DB60  16  16   STZ $02           ; Clear the substate word.
00:DB62  16  16   STZ $0E           ; Clear visibility and animation flags without following a companion owner link.
00:DB64  16  16   SEP #$20
00:DB66   8  16   RTL
```

### 02:A978

Ground drive checks the previous floor bit.

```asm
; Source    M   X   Instruction       Interpretation
02:A978   8   8   JSR $A82B         ; Try the optional effect path.
02:A97B   8   8   LDA $19
02:A97D   8   8   BIT #$04
02:A97F   8   8   BNE $02:A986      ; Only a set floor bit continues to grounded movement.
02:A981   8   8   LDA #$04
02:A983   8   8   JMP $A42C         ; Select falling state 4 and return without airborne motion on this visit.
```

### 02:A986

Grounded movement and mode selection.

```asm
; Source    M   X   Instruction       Interpretation
02:A986   8   8   JSR $AA45         ; Apply the passed-player speed correction.
02:A989   8   8   JSR $AA17         ; Process a grade change.
02:A98C   8   8   JSR $A381         ; Check the crest launch condition.
02:A98F   8   8   STZ $3D           ; Default to the normal speed column.
02:A991   8   8   BIT $0CD8
02:A994   8   8   BVC $02:A99E      ; Only mode bit 6 reads the alternate byte.
02:A996   8   8   LDA $0D05
02:A999   8   8   STA $3D           ; Copy the raw offset from $0D05.
02:A99B   8   8   JSR $A832         ; Request the alternate ground effect.
02:A99E   8   8   JMP $A4CA         ; Tail-dispatch by slope class even after a crest state change.
```

### 02:A9A1

Ascent shared by offsets 2 and 6.

```asm
; Source    M   X   Instruction       Interpretation
02:A9A1   8   8   LDX $03
02:A9A3   8   8   BNE $02:A9B5      ; Skip setup on later visits.
02:A9A5   8   8   INC $03           ; Latch the step.
02:A9A7   8   8   REP #$20
02:A9A9  16   8   LDA #$0040
02:A9AC  16   8   STA $1E           ; Select gravity $40 with zero horizontal acceleration.
02:A9AE  16   8   SEP #$20
02:A9B0   8   8   LDA #$02
02:A9B2   8   8   JSR $A619         ; Select sequence 2.
02:A9B5   8   8   LDA #$01
02:A9B7   8   8   STA $2F           ; Disable floor lookahead.
02:A9B9   8   8   LDA $19
02:A9BB   8   8   BIT #$08
02:A9BD   8   8   BNE $02:A9C7      ; Prior ceiling contact bypasses integration.
02:A9BF   8   8   JSL $00D919       ; Apply motion.
02:A9C3   8   8   LDA $1D
02:A9C5   8   8   BPL $02:A9CC      ; Continue ascent while the signed upward velocity is nonnegative.
02:A9C7   8   8   LDA #$04
02:A9C9   8   8   JSR $A42C         ; Otherwise select falling.
02:A9CC   8   8   JSL $08C673       ; Advance the sequence.
02:A9D0   8   8   RTS
```

### 02:A9D1

Falling and deferred landing.

```asm
; Source    M   X   Instruction       Interpretation
02:A9D1   8   8   LDX $03
02:A9D3   8   8   BNE $02:A9E5      ; Skip setup when already falling.
02:A9D5   8   8   INC $03           ; Latch the step.
02:A9D7   8   8   REP #$20
02:A9D9  16   8   LDA #$0040
02:A9DC  16   8   STA $1E           ; Install gravity $40.
02:A9DE  16   8   SEP #$20
02:A9E0   8   8   LDA #$00
02:A9E2   8   8   JSR $A619         ; Select sequence zero.
02:A9E5   8   8   LDA #$01
02:A9E7   8   8   STA $2F           ; Disable lookahead.
02:A9E9   8   8   LDA $19
02:A9EB   8   8   BIT #$04
02:A9ED   8   8   BEQ $02:AA01      ; No prior floor continues straight to movement.
02:A9EF   8   8   LDA #$00
02:A9F1   8   8   JSR $A42C         ; Landing selects drive state zero.
02:A9F4   8   8   STZ $2F           ; Reenable lookahead.
02:A9F6   8   8   REP #$20
02:A9F8  16   8   LDA #$2000
02:A9FB  16   8   STA $1E           ; Restore the drive acceleration word.
02:A9FD  16   8   STZ $1C           ; Zero vertical speed.
02:A9FF  16   8   SEP #$20
02:AA01   8   8   JSL $00D919       ; Move even on the landing visit.
02:AA05   8   8   REP #$20
02:AA07  16   8   LDA #$FA80
02:AA0A  16   8   CMP $1C
02:AA0C  16   8   BMI $02:AA10      ; Skip the store if the signed difference $FA80 minus velocity has N set.
02:AA0E  16   8   STA $1C           ; Clamp stored descent only after movement.
02:AA10  16   8   SEP #$20
02:AA12   8   8   JSL $08C673       ; Advance the sequence.
02:AA16   8   8   RTS
```

### 02:A42C

Commit the next movement state.

```asm
; Source    M   X   Instruction       Interpretation
02:A42C   8   8   STA $02           ; Use A as the byte offset in the movement directory.
02:A42E   8   8   STZ $03           ; Clear the entry latch.
02:A430   8   8   RTS
```

### 02:A3C4

Crest launch continuation.

```asm
; Source    M   X   Instruction       Interpretation
02:A3C4   8   8   LDA #$06          ; After the launch speed calculation use offset 6, which aliases offset 2.
02:A3C6   8   8   JSR $A42C         ; Commit the state and reset the substep.
02:A3C9   8   8   RTS
```

### 08:D963

Player-contact branch of the common collision path.

```asm
; Source    M   X   Instruction       Interpretation
08:D963   8  16   LDA $26
08:D965   8  16   BEQ $08:D95E      ; Ignore a zero contact input.
08:D967   8  16   BMI $08:D95E      ; Negative values take the same alternate branch.
08:D969   8  16   INC $0A08         ; Increment player-side state on positive contact.
08:D96C   8  16   INC $0A62         ; Increment the adjacent interaction gate at $0A62.
08:D96F   8  16   LDA #$8E
08:D971   8  16   STA $0A7B         ; Write $8E.
08:D974   8  16   LDA #$80
08:D976   8  16   TRB $0A7D         ; Clear bit 7 of $0A7D.
```

### 08:D752

Contact route used by the rider and projectile.

```asm
; Source    M   X   Instruction       Interpretation
08:D752   8   8   REP #$10          ; Use word indexes while reading byte fields.
08:D754   8  16   LDA $27
08:D756   8  16   BEQ $08:D7D0      ; Skip when HP is zero.
08:D758   8  16   LDA $0E
08:D75A   8  16   BEQ $08:D795      ; Visibility gates contact.
08:D75C   8  16   LDA $1F1D
08:D75F   8  16   BNE $08:D795      ; A nonzero global gate also prevents this path.
08:D761   8  16   LDA $0A62
08:D764   8  16   BNE $08:D777      ; Alternate target path when $0A62 is nonzero.
08:D766   8  16   LDA $0A60
08:D769   8  16   BNE $08:D777      ; The second gate likewise selects the alternate target.
08:D76B   8  16   LDX #$09D8        ; Point X at the player.
08:D76E   8  16   JSL $08D865       ; Run the overlap test.
08:D772   8  16   BCC $08:D795      ; A clear carry means no overlap.
08:D774   8  16   JMP $D963         ; Continue through the positive contact input check.
```

### 00:D919

Projectile acceleration step.

```asm
; Source    M   X   Instruction       Interpretation
00:D919   8   8   PHP               ; Save caller widths.
00:D91A   8   8   REP #$20
00:D91C  16   8   SEC
00:D91D  16   8   LDA $1E
00:D91F  16   8   AND #$00FF
00:D922  16   8   SBC $1C
00:D924  16   8   EOR #$FFFF
00:D927  16   8   INC A
00:D928  16   8   STA $1C           ; Compute upward velocity minus the unsigned low acceleration byte modulo 65536.
00:D92A  16   8   SEC
00:D92B  16   8   LDA $1F
00:D92D  16   8   AND #$00FF
00:D930  16   8   SBC $1A
00:D932  16   8   EOR #$FFFF
00:D935  16   8   INC A
00:D936  16   8   STA $1A           ; Subtract the unsigned high acceleration byte from horizontal speed. The projectile sets that byte to zero.
00:D938  16   8   BRA $00:D9B0      ; Integrate both axes with the updated speeds.
```

### 00:D9B0

Position integration for the bouncing projectile.

```asm
; Source    M   X   Instruction       Interpretation
00:D9B0  16   8   REP #$21
00:D9B2  16   8   LDA $04
00:D9B4  16   8   ADC $1A
00:D9B6  16   8   STA $04           ; Add horizontal speed to the fraction and low integer byte.
00:D9B8  16   8   SEP #$20
00:D9BA   8   8   LDA #$00
00:D9BC   8   8   BIT $1B
00:D9BE   8   8   BPL $00:D9C1      ; Select the high sign extension.
00:D9C0   8   8   DEC A
00:D9C1   8   8   ADC $06
00:D9C3   8   8   STA $06           ; Complete horizontal position with carry.
00:D9C5   8   8   REP #$20
00:D9C7  16   8   SEC
00:D9C8  16   8   LDA $07
00:D9CA  16   8   SBC $1C
00:D9CC  16   8   STA $07           ; Subtract upward speed from the vertical fraction and low integer byte.
00:D9CE  16   8   SEP #$20
00:D9D0   8   8   STZ $0000         ; Prepare a zero sign extension.
00:D9D3   8   8   BIT $1D
00:D9D5   8   8   BPL $00:D9DA      ; Extend negative vertical speed with $FF.
00:D9D7   8   8   DEC $0000
00:D9DA   8   8   LDA $09
00:D9DC   8   8   SBC $0000
00:D9DF   8   8   STA $09           ; Complete integer Y with borrow.
00:D9E1   8   8   PLP               ; Restore caller status.
```

### 00:D9E2

Return after the byte-mode movement call.

```asm
; Source    M   X   Instruction       Interpretation
00:D9E2   8   8   RTL               ; Return to the projectile substate.
```

## Sources

- `docs/enemies/native/review/X2-RoadRider.md`
- `XSharp.Enemies.X2/Enemies/Functional/RoadRider.cs`
- `XSharp.Enemies.X2/Enemies/Functional/RoadRiderMotion.cs`
- `XSharp.Enemies.X2/Roster.cs`
- `XSharp.Tests/X2RoadRiderReviewTests.cs`
- `XSharp.LevelSandbox/Assets/Levels/X2/07.xlevel`
- `docs/parity/native-code/x2/x2-boot-scheduler.md`
- `docs/parity/native-code/x2/x2-wire-sponge.md`
- `docs/parity/native-code/x2/x2-proximity.md`

## Open questions

- RoadRider.cs declares EnemyAttack.None and updates RoadRiderMotion without requesting the linked actor or projectile. The reviewed tests cover the body. They do not establish the mandatory companion, its allocation failure or projectile parity. A direct body gun would omit the separate pool, owner validity check and global firing phase.
- Static path only. No emulator or runtime timing comparison. The marker records do not ensure admission. Slot pressure, player position, owner survival and the relative scheduler order determine the observed sequence. A matching slot address and ID can pass the owner check even after slot reuse.
- The owner uses additional movement and break helpers. This note follows the attachment and its projectile. Complete mounted mode semantics, the producer of $0D05, terrain corner cases, damage modifiers, death effects and loot remain separate. The raw value 3 at projectile +$26 is a contact input, not a guarantee of three health points lost.
- The code indexes $06:EE58 by the masked owner pose. Entries for poses 0 and 2 were checked. Other entries, animation durations and the full set of reachable poses are not inferred here.
