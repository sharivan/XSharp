# X3 — Carry Arm transport, attachment and projectile handoff in the $FA2F actor pool

The X3 type 3 dispatch selects ID $0A at $80FA43. Across 1,637 placement tuples there are zero direct matches. The 54 occurrences of ID $0A in type 0 belong to another dispatch. Stage $01 event 76 at (5008,1408) has type 3 ID $0F parameter 0. Its timed handler can seed type 3 ID $0A parameter 0. That carrier allocates another type 3 ID $0A with parameter 2, then small object $04 and projectile $0C. Its attachment coordinates release by setting a bit in the carrier. The projectile reads that shared byte independently. This adds three allocation gates and a pre-release collision call path to check in XSharp where the payload models linked parts together.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Arena direct page | +$36 | 1 | Byte cadence. Spawn at zero, then increment every timed tick, including failed attempts. | `07:B198`, `07:B1B0`, `07:B1BB` |
| Arena direct page | +$38 | 2 | Remaining timed window in ticks, checked before decrement. | `07:B17F`, `07:B183` |
| Actor direct page | +$01 | 1 | Phase byte, used directly as a byte offset into the six-word table. | `07:9EB6`, `07:9F60`, `07:A10C` |
| Actor direct page | +$02 | 1 | Live role 0 or 2, reused for cleanup progress. | `07:9F46`, `07:9F66`, `07:A021`, `07:A110`, `07:A296` |
| Actor direct page | +$03 | 1 | Even byte offset into the role-specific step table. | `07:9F48`, `07:A059`, `07:A085`, `07:A09C`, `07:A0BE`, `07:A0CE`, `07:A16F`, `07:A18C` |
| Actor direct page | +$05 | 2 | Integer X. Center by one unit per step. Copy to the attachment and projectile. | `07:9FCF`, `07:A077`, `07:A07B`, `07:A11F`, `07:A21C` |
| Actor direct page | +$08 | 2 | Integer Y. Attachment adds 24 and projectile adds 42 more. | `07:9FDB`, `07:A092`, `07:A0C6`, `07:A128`, `07:A221` |
| Actor direct page | +$0A | 1 | Type 3 ID, used by both roles. | `80:DD20`, `07:9F13` |
| Actor direct page | +$0B | 1 | Even initialization parameter, distinct from the mutable role byte. | `07:9F44`, `07:9F64`, `07:9F73`, `07:A015`, `07:A28C` |
| Actor direct page | +$0F | 1 | Sign bit tested during attachment sequence transitions. | `07:A1B2`, `07:A1CF` |
| Actor direct page | +$11 | 1 | Flags inherited by children. Bits $0E can be cleared after combat. | `07:9ED6`, `07:9F7E`, `07:A12F`, `07:A202` |
| Actor direct page | +$20 | 2 | Hitbox offset, $BD0B on carrier and $BD0F on attachment. | `07:9EF2`, `07:A118` |
| Actor direct page | +$26 | 1 | Contact copied to attachment and projectile. | `07:9F0E`, `07:9F33` |
| Actor direct page | +$27 | 1 | HP copied into both combat records. | `07:9F09`, `07:9F2E` |
| Actor direct page | +$28 | 1 | Additional combat byte copied to attachment then cleared in its initialization. | `07:9F01`, `07:9F54` |
| Carrier direct page | +$1A | 2 | Horizontal velocity word, negated on departure. | `07:9FEB`, `07:A0D4`, `07:A0DA` |
| Carrier direct page | +$1C | 2 | Vertical velocity word, also negated. | `07:9FF1`, `07:A0DC`, `07:A0E2` |
| Carrier direct page | +$1F | 1 | Reservation bit 1 or 2, mirrored by the projectile. | `07:9FAD`, `04:F80F` |
| Carrier direct page | +$34 | 1 | Dwell 60 ticks then lift 16 ticks, both predecremented. | `07:A05F`, `07:A0B0`, `07:A0BC`, `07:A0CA` |
| Carrier direct page | +$35 | 1 | Shared signals. Bit $01 departure, $10 release request, $20 acknowledged, $40 attachment destruction, $80 carrier destruction. Mask $28 stops position copying. | `07:9EE2`, `07:A0B8`, `07:A108`, `07:A163`, `07:A16C`, `07:A187`, `07:A210`, `04:F845` |
| Carrier direct page | +$36 | 2 | Attachment slot address, stored on successful allocation. | `07:9EFF` |
| Carrier direct page | +$38 | 2 | Projectile slot address. Read through the carrier link when copying position. | `07:9F40`, `07:A217` |
| Carrier direct page | +$3A | 2 | Bay X word from two-entry table. | `07:9FB7`, `07:A073`, `07:A07F` |
| Carrier direct page | +$3C | 2 | Bay Y word $0546. | `07:9FBF`, `07:A096` |
| Carrier direct page | +$3E | 2 | Approach Y threshold $0510. | `07:9FF6`, `07:A050` |
| Allocated child slot | +$00 | 1 | Activation byte incremented after writing ID and parameter. | `07:9F7B` |
| Allocated child slot | +$0A | 1 | Pool-specific ID. Actor $0A, small object $04 or projectile $0C. | `07:9F70` |
| Allocated child slot | +$0B | 1 | Inherited parameter plus two. | `07:9F78` |
| Allocated child slot | +$1A | 2 | Parent direct page saved from TDC. This field replaces velocity in the attachment role. | `07:9F9F`, `07:A11A`, `07:A20E`, `04:F80D` |
| Projectile direct page | +$1F | 1 | Bay mask retained through retirement for TRB. | `04:F812`, `04:F8D5` |
| Projectile direct page | +$28 | 1 | Allocator sets 3. Initialization saves it and clears this byte. | `02:D8FC`, `04:F7F3`, `04:F7F7` |
| Projectile direct page | +$37 | 1 | Saved initial +$28. | `04:F7F5` |
| WRAM | +$1F54 | 1 | Shared reservation byte. Low two bits track bays and bit 2 gates other arena work. | `07:B19C`, `07:9FA6`, `04:F814`, `04:F8D7` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `04:F800` | `67 B9 04` | encoded | `04:B967` | `04:F7FF` | Start sequence 2. |
| `04:F869` | `31 CB 04` | encoded | `04:CB31` | `04:F868` | Player contact pass even from the no-signal branch. |
| `04:F86D` | `74 CB 04` | encoded | `04:CB74` | `04:F86C` | Weapon pass. |
| `04:F8DB` | `33 D9 02` | encoded | `02:D933` | `04:F8DA` | Projectile cleanup. |
| `07:9ED1` | `5C E1 02` | encoded | `02:E15C` | `07:9ED0` | Read the normal actor record. ID $0A selects $06E2BB with contact 2 and HP 18. |
| `07:9EE7` | `67 B9 04` | encoded | `04:B967` | `07:9EE6` | Initialize sequence 1. |
| `07:9EEB` | `A4 9F` | `07` | `07:9FA4` | `07:9EEA` | Pick target and motion before pool requests. |
| `07:9EF7` | `A7 D8 02` | encoded | `02:D8A7` | `07:9EF6` | Request a second normal actor. Returns M8 X16. |
| `07:9F19` | `6B 9F` | `07` | `07:9F6B` | `07:9F18` | Clone the actor ID into the linked slot. |
| `07:9F1C` | `59 D8 02` | encoded | `02:D859` | `07:9F1B` | Search $1818 to $1D18 exclusive by $20. Returns M8 X16. |
| `07:9F26` | `6B 9F` | `07` | `07:9F6B` | `07:9F25` | Initialize small slot with ID 4. |
| `07:9F29` | `DE D8 02` | encoded | `02:D8DE` | `07:9F28` | Search eight projectile records at $1318 with stride $40. Returns M8 X16. |
| `07:9F3B` | `6B 9F` | `07` | `07:9F6B` | `07:9F3A` | Initialize projectile $0C. |
| `07:9F59` | `67 B9 04` | encoded | `04:B967` | `07:9F58` | Initialize sequence 8. |
| `07:9FC5` | `35 BE 04` | encoded | `04:BE35` | `07:9FC4` | Draw random value before allocation. Low byte offsets camera X. |
| `07:9FE1` | `23 D3 04` | encoded | `04:D323` | `07:9FE0` | Compute direction from source and target scratch words. |
| `07:A00A` | `3F DB 02` | encoded | `02:DB3F` | `07:A009` | Negative +$33 or expired +$30 takes the external transition. |
| `07:A01A` | `F6 DD 02` | encoded | `02:DDF6` | `07:A019` | Parameter zero takes the external handler. |
| `07:A040` | `8E D7 02` | encoded | `02:D78E` | `07:A03F` | Integrate motion. |
| `07:A044` | `4A B9 04` | encoded | `04:B94A` | `07:A043` | Advance sequence. |
| `07:A048` | `EF A1` | `07` | `07:A1EF` | `07:A047` | Test combat before height. |
| `07:A055` | `00 A1` | `07` | `07:A100` | `07:A054` | Stay in approach while Y minus threshold has its sign bit set. |
| `07:A08A` | `4A B9 04` | encoded | `04:B94A` | `07:A089` | Advance sequence. Reached with M16 on mismatch or M8 after the state increment. |
| `07:A0A1` | `4A B9 04` | encoded | `04:B94A` | `07:A0A0` | Advance sequence on both comparison outcomes. M width may differ on match. |
| `07:A0A8` | `4A B9 04` | encoded | `04:B94A` | `07:A0A7` | Advance sequence before combat and the countdown. |
| `07:A0E5` | `4A B9 04` | encoded | `04:B94A` | `07:A0E4` | Advance sequence and return to the common draw. |
| `07:A0EB` | `8E D7 02` | encoded | `02:D78E` | `07:A0EA` | Integrate reversed velocity and test bounds before combat. |
| `07:A0EF` | `8A D5 02` | encoded | `02:D58A` | `07:A0EE` | Carry set takes the departure cleanup. |
| `07:A0F9` | `EF A1` | `07` | `07:A1EF` | `07:A0F8` | Onscreen combat, carry set takes $A064. |
| `07:A103` | `36 D6 02` | encoded | `02:D636` | `07:A102` | Tail to the shared submission routine after normalizing widths. |
| `07:A15D` | `EF A1` | `07` | `07:A1EF` | `07:A15C` | Test combat before checking the carrier request. |
| `07:A174` | `4A B9 04` | encoded | `04:B94A` | `07:A173` | Advance sequence on the transition. |
| `07:A178` | `0C A2` | `07` | `07:A20C` | `07:A177` | Update payload position unless disconnected. Returns M8 X8. |
| `07:A17B` | `36 D6 02` | encoded | `02:D636` | `07:A17A` | Draw attachment. |
| `07:A191` | `67 B9 04` | encoded | `04:B967` | `07:A190` | Initialize sequence 2. |
| `07:A19A` | `D5 DE 02` | encoded | `02:DED5` | `07:A199` | First paired effect request. |
| `07:A1A1` | `D5 DE 02` | encoded | `02:DED5` | `07:A1A0` | Second paired effect request. |
| `07:A1A7` | `54 A2` | `07` | `07:A254` | `07:A1A6` | Local fragment helper. |
| `07:A1AB` | `0C A2` | `07` | `07:A20C` | `07:A1AA` | Recheck payload connection. |
| `07:A1AE` | `EF A1` | `07` | `07:A1EF` | `07:A1AD` | Process combat before testing the marker. |
| `07:A1C7` | `EF A1` | `07` | `07:A1EF` | `07:A1C6` | Combat can still reach the destruction path. |
| `07:A1E4` | `4A B9 04` | encoded | `04:B94A` | `07:A1E3` | Advance sequence before drawing. |
| `07:A1EC` | `36 D6 02` | encoded | `02:D636` | `07:A1EB` | Submit without a new combat call. |
| `07:A1F3` | `31 CB 04` | encoded | `04:CB31` | `07:A1F2` | Player contact pass. |
| `07:A1F7` | `74 CB 04` | encoded | `04:CB74` | `07:A1F6` | Weapon pass. |
| `07:A291` | `75 A2` | `07` | `07:A275` | `07:A290` | First effect for parameter zero. |
| `07:A294` | `2D A2` | `07` | `07:A22D` | `07:A293` | Second effect. |
| `07:A2A0` | `28 D9 02` | encoded | `02:D928` | `07:A29F` | Exit via the shared cleanup routine. |
| `07:B18A` | `17 B4` | `07` | `07:B417` | `07:B189` | Separate projectile check. |
| `07:B1AA` | `EE B3` | `07` | `07:B3EE` | `07:B1A9` | Mask 3 selects the other object. |
| `07:B1B9` | `99 B3` | `07` | `07:B399` | `07:B1B8` | Mask 0, 1 or 2 attempts a carrier. |
| `07:B39A` | `A7 D8 02` | encoded | `02:D8A7` | `07:B399` | Search 15 slots at $0D18 up to $10D8 exclusive, stride $40. Result M8 X16. |
| `80:FB3A` | `B6 9E 07` | encoded | `07:9EB6` | `80:FB39` | Long call to the shared carrier and attachment controller. |
| `80:FB53` | `30 B0 07` | encoded | `07:B030` | `80:FB52` | Arena entry from the same table. |
| `80:FA43` | `39 FB` | `80` | `80:FB39` | `80:DD24` | Type 3 ID $0A, base $FA2F plus twice the ID. |
| `80:FA4D` | `52 FB` | `80` | `80:FB52` | `80:DD24` | Type 3 ID $0F, the arena controller. |
| `07:B037` | `81 B0` | `07` | `07:B081` | `07:B032` | Arena phase 2. |
| `07:B092` | `7D B1` | `07` | `07:B17D` | `07:B083` | Timed arena state $0C. |
| `07:9EBB` | `C7 9E` | `07` | `07:9EC7` | `07:9EB8` | Phase $00, Initialization by parameter |
| `07:9EBD` | `21 A0` | `07` | `07:A021` | `07:9EB8` | Phase $02, Active role dispatch |
| `07:9EBF` | `88 A2` | `07` | `07:A288` | `07:9EB8` | Phase $04, First retirement tick |
| `07:9EC1` | `FB 9F` | `07` | `07:9FFB` | `07:9EB8` | Phase $06, Parameter-sensitive phase 6 |
| `07:9EC3` | `0D A0` | `07` | `07:A00D` | `07:9EB8` | Phase $08, Resume active phase |
| `07:9EC5` | `15 A0` | `07` | `07:A015` | `07:9EB8` | Phase $0A, Phase $0A routing |
| `07:9ECC` | `D0 9E` | `07` | `07:9ED0` | `07:9EC9` | Parameter $00, Carrier initialization |
| `07:9ECE` | `52 9F` | `07` | `07:9F52` | `07:9EC9` | Parameter $02, Attachment initialization |
| `07:A026` | `2A A0` | `07` | `07:A02A` | `07:A023` | Role $00, Carrier step selection |
| `07:A028` | `13 A1` | `07` | `07:A113` | `07:A023` | Role $02, Attachment tracking |
| `07:A033` | `3F A0` | `07` | `07:A03F` | `07:A030` | Carrier step $00, Approach |
| `07:A035` | `6F A0` | `07` | `07:A06F` | `07:A030` | Carrier step $02, Center horizontally |
| `07:A037` | `90 A0` | `07` | `07:A090` | `07:A030` | Carrier step $04, Lower toward bay |
| `07:A039` | `A7 A0` | `07` | `07:A0A7` | `07:A030` | Carrier step $06, Hold in bay |
| `07:A03B` | `C4 A0` | `07` | `07:A0C4` | `07:A030` | Carrier step $08, Lift and reverse |
| `07:A03D` | `EA A0` | `07` | `07:A0EA` | `07:A030` | Carrier step $0A, Depart |
| `07:A150` | `5A A1` | `07` | `07:A15A` | `07:A144` | Attachment step $00, Wait for release |
| `07:A152` | `AA A1` | `07` | `07:A1AA` | `07:A144` | Attachment step $02, Release transition |
| `07:A154` | `C6 A1` | `07` | `07:A1C6` | `07:A144` | Attachment step $04, After release |
| `07:A156` | `CF A1` | `07` | `07:A1CF` | `07:A144` | Attachment step $06, Destruction marker |
| `07:A158` | `EB A1` | `07` | `07:A1EB` | `07:A144` | Attachment step $08, Terminal attachment step |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 02:D8F8

Projectile allocation success

```asm
; Source    M   X   Instruction       Interpretation
02:D8F8  16  16   SEP #$20
02:D8FA   8  16   LDA #$03
02:D8FC   8  16   STA $0028,X       ; Seed +$28 with 3.
02:D8FF   8  16   SEP #$22          ; Return M8 X16 with Z set.
02:D901   8  16   RTL
```

### 04:F7F3

Projectile field initialization

```asm
; Source    M   X   Instruction       Interpretation
04:F7F3   8   8   LDA $28
04:F7F5   8   8   STA $37           ; Cache +$28 at +$37.
04:F7F7   8   8   STZ $28           ; Clear +$28. The contact byte at +$26 is distinct.
04:F7F9   8   8   LDA #$2C
04:F7FB   8   8   STA $16
04:F7FD   8   8   LDA #$02
04:F7FF   8   8   JSL $04B967       ; Start sequence 2.
04:F803   8   8   LDA #$53
04:F805   8   8   STA $20
04:F807   8   8   LDA #$D2
04:F809   8   8   STA $21
```

### 04:F80B

Projectile reservation

```asm
; Source    M   X   Instruction       Interpretation
04:F80B   8   8   REP #$10
04:F80D   8  16   LDX $1A           ; Obtain carrier link.
04:F80F   8  16   LDA $001F,X
04:F812   8  16   STA $1F           ; Cache the bay bit and set it in the shared occupancy mask.
04:F814   8  16   TSB $1F54
04:F817   8  16   RTL
```

### 04:F841

Projectile signal priority

```asm
; Source    M   X   Instruction       Interpretation
04:F841   8   8   REP #$10
04:F843   8  16   LDX $1A
04:F845   8  16   LDA $0035,X       ; Read carrier signals.
04:F848   8  16   BIT #$20
04:F84A   8  16   BNE $04:F85F      ; Acknowledgement $20 wins over $C0 destruction and bit 0 departure.
04:F84C   8  16   BIT #$C0
04:F84E   8  16   BNE $04:F858
04:F850   8  16   BIT #$01
04:F852   8  16   BEQ $04:F863      ; Zero signals still route to collision.
04:F854   8  16   INC $02           ; Departure selects role 1 for cleanup.
04:F856   8  16   BRA $04:F85A
```

### 04:F858

Projectile retirement

```asm
; Source    M   X   Instruction       Interpretation
04:F858   8  16   STZ $02           ; Clear role on the $C0 path.
04:F85A   8  16   LDA #$04
04:F85C   8  16   STA $01           ; Phase 4 on departure or destruction.
04:F85E   8  16   RTL
```

### 04:F85F

Projectile release

```asm
; Source    M   X   Instruction       Interpretation
04:F85F   8  16   INC $02           ; Increment twice before the combat jump.
04:F861   8  16   INC $02
04:F863   8  16   JMP $F866
```

### 04:F866

Projectile combat

```asm
; Source    M   X   Instruction       Interpretation
04:F866   8  16   SEP #$20
04:F868   8  16   JSL $04CB31       ; Player contact pass even from the no-signal branch.
04:F86C   8  16   JSL $04CB74       ; Weapon pass.
04:F870   8  16   BEQ $04:F892      ; Zero bypasses destruction. Overflow or a negative result takes the other path.
04:F872   8  16   BVS $04:F87C
04:F874   8  16   BMI $04:F87C
04:F876   8  16   LDA #$0E
04:F878   8  16   TRB $11
04:F87A   8  16   BRA $04:F892
```

### 04:F8D5

Free the bay

```asm
; Source    M   X   Instruction       Interpretation
04:F8D5   8   8   LDA $1F
04:F8D7   8   8   TRB $1F54         ; Clear the cached reservation bits.
04:F8DA   8   8   JML $02D933       ; Projectile cleanup.
```

### 07:9EB6

Shared phase dispatch

```asm
; Source    M   X   Instruction       Interpretation
07:9EB6   8   8   LDX $01           ; Phase already counts bytes.
07:9EB8   8   8   JMP ($9EBB,X)     ; Six program-bank words, no local range guard.
```

### 07:9EC7

Initialization by parameter

```asm
; Source    M   X   Instruction       Interpretation
07:9EC7   8   8   LDX $0B
07:9EC9   8   8   JMP ($9ECC,X)     ; Two words at $9ECC for 0 and 2.
```

### 07:9ED0

Carrier initialization

```asm
; Source    M   X   Instruction       Interpretation
07:9ED0   8   8   JSL $02E15C       ; Read the normal actor record. ID $0A selects $06E2BB with contact 2 and HP 18.
07:9ED4   8   8   LDA #$30
07:9ED6   8   8   TSB $11           ; Set bits $30 and cache the result twice.
07:9ED8   8   8   LDA $11
07:9EDA   8   8   STA $10
07:9EDC   8   8   STA $2F
07:9EDE   8   8   LDA #$04
07:9EE0   8   8   STA $12
07:9EE2   8   8   STZ $35           ; Reset carrier signals.
07:9EE4   8   8   LDA #$01
07:9EE6   8   8   JSL $04B967       ; Initialize sequence 1.
07:9EEA   8   8   JSR $9FA4         ; Pick target and motion before pool requests.
07:9EED   8   8   REP #$20
07:9EEF  16   8   LDA #$BD0B
07:9EF2  16   8   STA $20           ; Install $BD0B hitbox offset.
07:9EF4  16   8   SEP #$20
07:9EF6   8   8   JSL $02D8A7       ; Request a second normal actor. Returns M8 X16.
```

### 07:9EFA

Attachment reservation

```asm
; Source    M   X   Instruction       Interpretation
07:9EFA   8  16   REP #$30
07:9EFC  16  16   BNE $07:9F4B      ; Z clear reaches the common address with M16. See width caveat.
07:9EFE  16  16   TXA
07:9EFF  16  16   STA $36           ; Save actor slot address.
07:9F01  16  16   LDA $28
07:9F03  16  16   AND #$00FF
07:9F06  16  16   STA $0028,X       ; Zero-extend the byte at +$28 before overlapping word copies of +$27 and +$26.
07:9F09  16  16   LDA $27
07:9F0B  16  16   STA $0027,X
07:9F0E  16  16   LDA $26
07:9F10  16  16   STA $0026,X
07:9F13  16  16   LDA $0A
07:9F15  16  16   AND #$00FF
07:9F18  16  16   JSR $9F6B         ; Clone the actor ID into the linked slot.
07:9F1B  16  16   JSL $02D859       ; Search $1818 to $1D18 exclusive by $20. Returns M8 X16.
```

### 07:9F1F

Small object and projectile setup

```asm
; Source    M   X   Instruction       Interpretation
07:9F1F   8  16   BNE $07:9F4B      ; No small slot enters M8 failure.
07:9F21   8  16   SEP #$20
07:9F23   8  16   LDA #$04
07:9F25   8  16   JSR $9F6B         ; Initialize small slot with ID 4.
07:9F28   8  16   JSL $02D8DE       ; Search eight projectile records at $1318 with stride $40. Returns M8 X16.
07:9F2C   8  16   BNE $07:9F4B      ; No projectile enters M8 failure.
07:9F2E   8  16   LDA $27
07:9F30   8  16   STA $0027,X       ; Copy HP.
07:9F33   8  16   LDA $26
07:9F35   8  16   STA $0026,X       ; Copy contact byte.
07:9F38   8  16   LDA #$0C
07:9F3A   8  16   JSR $9F6B         ; Initialize projectile $0C.
07:9F3D   8  16   REP #$20
07:9F3F  16  16   TXA
07:9F40  16  16   STA $38           ; Save its address for indirect attachment access.
07:9F42  16  16   SEP #$20
07:9F44   8  16   LDA $0B
07:9F46   8  16   STA $02
07:9F48   8  16   STZ $03           ; Begin step zero.
07:9F4A   8  16   RTL
```

### 07:9F4B

Later allocation failures

```asm
; Source    M   X   Instruction       Interpretation
07:9F4B   8  16   LDA #$04          ; M8 paths choose phase 4 and increment the role byte. No rollback here.
07:9F4D   8  16   STA $01
07:9F4F   8  16   INC $02
07:9F51   8  16   RTL
```

### 07:9F52

Attachment initialization

```asm
; Source    M   X   Instruction       Interpretation
07:9F52   8   8   LDA #$00
07:9F54   8   8   STA $28           ; Clear child +$28.
07:9F56   8   8   LDA #$08
07:9F58   8   8   JSL $04B967       ; Initialize sequence 8.
07:9F5C   8   8   SEP #$20
07:9F5E   8   8   LDA #$02
07:9F60   8   8   STA $01           ; Enter phase 2.
07:9F62   8   8   STA $2F
07:9F64   8   8   LDA $0B
07:9F66   8   8   STA $02           ; Parameter 2 becomes the live role.
07:9F68   8   8   STZ $03
07:9F6A   8   8   RTL
```

### 07:9F6B

Shared child setup

```asm
; Source    M   X   Instruction       Interpretation
07:9F6B  16  16   PHP               ; Save caller widths. First call M16 X16, later calls M8 X16.
07:9F6C  16  16   SEP #$20
07:9F6E   8  16   REP #$10
07:9F70   8  16   STA $000A,X       ; Byte ID is local to the selected pool.
07:9F73   8  16   LDA $0B
07:9F75   8  16   CLC
07:9F76   8  16   ADC #$02          ; Child parameter is carrier parameter plus 2.
07:9F78   8  16   STA $000B,X
07:9F7B   8  16   INC $0000,X       ; Activate after assigning identity.
07:9F7E   8  16   LDA $11
07:9F80   8  16   STA $0011,X       ; Copy display state and three related attributes.
07:9F83   8  16   LDA $18
07:9F85   8  16   STA $0018,X
07:9F88   8  16   LDA $16
07:9F8A   8  16   STA $0016,X
07:9F8D   8  16   LDA $12
07:9F8F   8  16   STA $0012,X
07:9F92   8  16   REP #$20
07:9F94  16  16   LDA $05
07:9F96  16  16   STA $0005,X       ; Copy integer X and Y only.
07:9F99  16  16   LDA $08
07:9F9B  16  16   STA $0008,X
07:9F9E  16  16   TDC
07:9F9F  16  16   STA $001A,X       ; Save the carrier direct page as a word backlink.
07:9FA2  16  16   PLP
```

### 07:9FA3

Restore caller

```asm
; Source    M   X   Instruction       Interpretation
07:9FA3  16  16   RTS               ; First call returns wide, later callers get M8 X16.
```

### 07:9FA4

Bay and vector

```asm
; Source    M   X   Instruction       Interpretation
07:9FA4   8   8   LDA #$01
07:9FA6   8   8   BIT $1F54         ; If bit 0 is clear choose 1, else 2.
07:9FA9   8   8   BEQ $07:9FAD
07:9FAB   8   8   LDA #$02
07:9FAD   8   8   STA $1F
07:9FAF   8   8   AND #$02
07:9FB1   8   8   TAX
07:9FB2   8   8   REP #$20
07:9FB4  16   8   LDA $BD17,X       ; Assuming DBR $06, offsets 0 and 2 read $14B0 or $14E8.
07:9FB7  16   8   STA $3A
07:9FB9  16   8   STA $0004
07:9FBC  16   8   LDA #$0546
07:9FBF  16   8   STA $3C           ; Both bays use Y $0546.
07:9FC1  16   8   STA $0006
07:9FC4  16   8   JSL $04BE35       ; Draw random value before allocation. Low byte offsets camera X.
07:9FC8  16   8   AND #$00FF
07:9FCB  16   8   CLC
07:9FCC  16   8   ADC $1E5D
07:9FCF  16   8   STA $05
07:9FD1  16   8   STA $0000
07:9FD4  16   8   LDA $1E60
07:9FD7  16   8   CLC
07:9FD8  16   8   ADC #$FFA0        ; Start 96 above camera Y.
07:9FDB  16   8   STA $08
07:9FDD  16   8   STA $0002
07:9FE0  16   8   JSL $04D323       ; Compute direction from source and target scratch words.
07:9FE4  16   8   ASL A
07:9FE5  16   8   ASL A
07:9FE6  16   8   TAX
07:9FE7  16   8   LDA $06E18E,X     ; Four-byte stride selects a pair of velocity words.
07:9FEB  16   8   STA $1A
07:9FED  16   8   LDA $06E190,X
07:9FF1  16   8   STA $1C
07:9FF3  16   8   LDA #$0510
07:9FF6  16   8   STA $3E           ; Approach threshold $0510.
07:9FF8  16   8   SEP #$20
07:9FFA   8   8   RTS
```

### 07:9FFB

Parameter-sensitive phase 6

```asm
; Source    M   X   Instruction       Interpretation
07:9FFB   8   8   LDA $0B           ; Test role parameter before timer handling.
07:9FFD   8   8   BEQ $07:A001
07:9FFF   8   8   BRA $07:A00D
```

### 07:A001

Phase 6 timer

```asm
; Source    M   X   Instruction       Interpretation
07:A001   8   8   LDA $33           ; Check signed flag and countdown before returning to activity.
07:A003   8   8   BMI $07:A009
07:A005   8   8   DEC $30
07:A007   8   8   BNE $07:A021
07:A009   8   8   JML $02DB3F       ; Negative +$33 or expired +$30 takes the external transition.
```

### 07:A00D

Resume active phase

```asm
; Source    M   X   Instruction       Interpretation
07:A00D   8   8   LDA #$02          ; Return to phase 2 and clear timer.
07:A00F   8   8   STA $01
07:A011   8   8   STZ $30
07:A013   8   8   BRA $07:A021
```

### 07:A015

Phase $0A routing

```asm
; Source    M   X   Instruction       Interpretation
07:A015   8   8   LDA $0B
07:A017   8   8   BNE $07:A01D
07:A019   8   8   JML $02DDF6       ; Parameter zero takes the external handler.
```

### 07:A01D

Restore attachment role

```asm
; Source    M   X   Instruction       Interpretation
07:A01D   8   8   LDA #$02          ; Parameter nonzero sets role 2.
07:A01F   8   8   STA $02
```

### 07:A021

Active role dispatch

```asm
; Source    M   X   Instruction       Interpretation
07:A021   8   8   LDX $02
07:A023   8   8   JMP ($A026,X)     ; Two words separate transport from attachment.
```

### 07:A02A

Carrier step selection

```asm
; Source    M   X   Instruction       Interpretation
07:A02A   8   8   LDA $10
07:A02C   8   8   TSB $11
07:A02E   8   8   LDX $03
07:A030   8   8   JMP ($A033,X)     ; Six program-bank words indexed by the step byte.
```

### 07:A03F

Approach

```asm
; Source    M   X   Instruction       Interpretation
07:A03F   8   8   JSL $02D78E       ; Integrate motion.
07:A043   8   8   JSL $04B94A       ; Advance sequence.
07:A047   8   8   JSR $A1EF         ; Test combat before height.
07:A04A   8   8   BCS $07:A064
07:A04C   8   8   REP #$20
07:A04E  16   8   LDA $08
07:A050  16   8   CMP $3E
07:A052  16   8   BPL $07:A057
07:A054  16   8   JMP $A100         ; Stay in approach while Y minus threshold has its sign bit set.
```

### 07:A057

Arm the dwell

```asm
; Source    M   X   Instruction       Interpretation
07:A057  16   8   SEP #$20          ; Advance to horizontal centering and seed the timer for the later hold.
07:A059   8   8   INC $03
07:A05B   8   8   INC $03
07:A05D   8   8   LDA #$3C
07:A05F   8   8   STA $34           ; Load 60 ticks.
07:A061   8   8   JMP $A100
```

### 07:A064

Lethal path

```asm
; Source    M   X   Instruction       Interpretation
07:A064   8   8   LDA #$80          ; Replace status with $80 and enter phase 4 with role 0.
07:A066   8   8   STA $35
07:A068   8   8   LDA #$04
07:A06A   8   8   STA $01
07:A06C   8   8   STZ $02
07:A06E   8   8   RTL
```

### 07:A06F

Center horizontally

```asm
; Source    M   X   Instruction       Interpretation
07:A06F   8   8   REP #$20          ; Use a word comparison. Equality on entry takes the decrement side.
07:A071  16   8   LDA $05
07:A073  16   8   CMP $3A
07:A075  16   8   BPL $07:A07B
07:A077  16   8   INC $05
07:A079  16   8   BRA $07:A07D
```

### 07:A07B

Centering check

```asm
; Source    M   X   Instruction       Interpretation
07:A07B  16   8   DEC $05           ; Decrement integer X.
07:A07D  16   8   LDA $05           ; Compare after the one-pixel adjustment and advance on equality.
07:A07F  16   8   CMP $3A
07:A081  16   8   BNE $07:A089
07:A083  16   8   SEP #$20
07:A085   8   8   INC $03
07:A087   8   8   INC $03
```

### 07:A089

Centering tail

```asm
; Source    M   X   Instruction       Interpretation
07:A089  16   8   JSL $04B94A       ; Advance sequence. Reached with M16 on mismatch or M8 after the state increment.
07:A08D  16   8   JMP $A100
```

### 07:A090

Lower toward bay

```asm
; Source    M   X   Instruction       Interpretation
07:A090   8   8   REP #$20          ; Increment integer Y before testing for an exact match.
07:A092  16   8   INC $08
07:A094  16   8   LDA $08
07:A096  16   8   CMP $3C
07:A098  16   8   BNE $07:A0A0
07:A09A  16   8   SEP #$20
07:A09C   8   8   INC $03
07:A09E   8   8   INC $03
```

### 07:A0A0

Lowering tail

```asm
; Source    M   X   Instruction       Interpretation
07:A0A0  16   8   JSL $04B94A       ; Advance sequence on both comparison outcomes. M width may differ on match.
07:A0A4  16   8   JMP $A100
```

### 07:A0A7

Hold in bay

```asm
; Source    M   X   Instruction       Interpretation
07:A0A7   8   8   JSL $04B94A       ; Advance sequence before combat and the countdown.
07:A0AB   8   8   JSR $A1EF
07:A0AE   8   8   BCS $07:A064
07:A0B0   8   8   DEC $34           ; Decrement only after surviving the combat pass. Zero triggers release.
07:A0B2   8   8   BEQ $07:A0B6
07:A0B4   8   8   BRA $07:A100
```

### 07:A0B6

Release request

```asm
; Source    M   X   Instruction       Interpretation
07:A0B6   8   8   LDA #$10          ; Raise status bit $10 and reuse this value as a 16-tick lift timer.
07:A0B8   8   8   TSB $35
07:A0BA   8   8   LDA #$10
07:A0BC   8   8   STA $34
07:A0BE   8   8   INC $03
07:A0C0   8   8   INC $03
07:A0C2   8   8   BRA $07:A100
```

### 07:A0C4

Lift and reverse

```asm
; Source    M   X   Instruction       Interpretation
07:A0C4   8   8   REP #$20          ; Decrement integer Y by one. Negate both velocity words on the final tick.
07:A0C6  16   8   DEC $08
07:A0C8  16   8   SEP #$20
07:A0CA   8   8   DEC $34
07:A0CC   8   8   BNE $07:A0E4
07:A0CE   8   8   INC $03
07:A0D0   8   8   INC $03
07:A0D2   8   8   REP #$20
07:A0D4  16   8   LDA $1A
07:A0D6  16   8   EOR #$FFFF
07:A0D9  16   8   INC A
07:A0DA  16   8   STA $1A
07:A0DC  16   8   LDA $1C
07:A0DE  16   8   EOR #$FFFF
07:A0E1  16   8   INC A
07:A0E2  16   8   STA $1C
```

### 07:A0E4

Lift tail

```asm
; Source    M   X   Instruction       Interpretation
07:A0E4  16   8   JSL $04B94A       ; Advance sequence and return to the common draw.
07:A0E8  16   8   BRA $07:A100      ; Nonterminal lifts arrive M8, terminal lift M16. Both normalize at $A100.
```

### 07:A0EA

Depart

```asm
; Source    M   X   Instruction       Interpretation
07:A0EA   8   8   JSL $02D78E       ; Integrate reversed velocity and test bounds before combat.
07:A0EE   8   8   JSL $02D58A       ; Carry set takes the departure cleanup.
07:A0F2   8   8   BCS $07:A106
07:A0F4   8   8   JSL $04B94A
07:A0F8   8   8   JSR $A1EF         ; Onscreen combat, carry set takes $A064.
07:A0FB   8   8   BCC $07:A100
07:A0FD   8   8   JMP $A064
```

### 07:A100

Common draw

```asm
; Source    M   X   Instruction       Interpretation
07:A100   8   8   SEP #$30
07:A102   8   8   JML $02D636       ; Tail to the shared submission routine after normalizing widths.
```

### 07:A106

Departure outside bounds

```asm
; Source    M   X   Instruction       Interpretation
07:A106   8   8   LDA #$01          ; Set bit 0 in shared status and select phase 4 with role 1.
07:A108   8   8   TSB $35
07:A10A   8   8   LDA #$04
07:A10C   8   8   STA $01
07:A10E   8   8   LDA #$01
07:A110   8   8   STA $02
07:A112   8   8   RTL
```

### 07:A113

Attachment tracking

```asm
; Source    M   X   Instruction       Interpretation
07:A113   8   8   REP #$30
07:A115  16  16   LDA #$BD0F
07:A118  16  16   STA $20           ; Install $BD0F hitbox offset.
07:A11A  16  16   LDX $1A           ; Load carrier pointer, then copy integer coordinates.
07:A11C  16  16   LDA $0005,X
07:A11F  16  16   STA $05
07:A121  16  16   LDA $0008,X
07:A124  16  16   CLC
07:A125  16  16   ADC #$0018        ; Attachment Y is carrier Y plus 24.
07:A128  16  16   STA $08
07:A12A  16  16   SEP #$20
07:A12C   8  16   LDA $0011,X
07:A12F   8  16   STA $11
07:A131   8  16   LDA $0001,X
07:A134   8  16   CMP #$04
07:A136   8  16   BEQ $07:A147      ; Carrier in phase 4 requests removal.
07:A138   8  16   CMP #$02
07:A13A   8  16   BEQ $07:A140      ; Only phase 2 invokes the attachment steps.
07:A13C   8  16   JML $02D636
```

### 07:A140

Attachment step dispatch

```asm
; Source    M   X   Instruction       Interpretation
07:A140   8  16   SEP #$10
07:A142   8   8   LDX $03
07:A144   8   8   JMP ($A150,X)     ; Five words indexed after narrowing X.
```

### 07:A147

Retire attachment

```asm
; Source    M   X   Instruction       Interpretation
07:A147   8  16   LDA #$04          ; Select phase 4 and role 1.
07:A149   8  16   STA $01
07:A14B   8  16   LDA #$01
07:A14D   8  16   STA $02
07:A14F   8  16   RTL
```

### 07:A15A

Wait for release

```asm
; Source    M   X   Instruction       Interpretation
07:A15A   8   8   REP #$10
07:A15C   8  16   JSR $A1EF         ; Test combat before checking the carrier request.
07:A15F   8  16   BCS $07:A17E
07:A161   8  16   LDX $1A
07:A163   8  16   LDA $0035,X
07:A166   8  16   BIT #$10
07:A168   8  16   BEQ $07:A177      ; Without bit $10 skip the state change.
07:A16A   8  16   ORA #$20
07:A16C   8  16   STA $0035,X       ; Set carrier bit $20 to acknowledge.
07:A16F   8  16   INC $03
07:A171   8  16   INC $03
07:A173   8  16   JSL $04B94A       ; Advance sequence on the transition.
07:A177   8  16   JSR $A20C         ; Update payload position unless disconnected. Returns M8 X8.
```

### 07:A17A

Waiting tail

```asm
; Source    M   X   Instruction       Interpretation
07:A17A   8   8   JML $02D636       ; Draw attachment.
```

### 07:A17E

Attachment destroyed

```asm
; Source    M   X   Instruction       Interpretation
07:A17E   8   8   REP #$10          ; Set carrier bit $40, enter step 6, initialize sequence 2 and emit effects.
07:A180   8  16   LDX $1A
07:A182   8  16   LDA $0035,X
07:A185   8  16   ORA #$40
07:A187   8  16   STA $0035,X
07:A18A   8  16   LDA #$06
07:A18C   8  16   STA $03
07:A18E   8  16   LDA #$02
07:A190   8  16   JSL $04B967       ; Initialize sequence 2.
07:A194   8  16   REP #$20
07:A196  16  16   LDA #$0FF0
07:A199  16  16   JSL $02DED5       ; First paired effect request.
07:A19D  16  16   LDA #$1010
07:A1A0  16  16   JSL $02DED5       ; Second paired effect request.
07:A1A4  16  16   SEP #$20
07:A1A6   8  16   JSR $A254         ; Local fragment helper.
07:A1A9   8  16   RTL
```

### 07:A1AA

Release transition

```asm
; Source    M   X   Instruction       Interpretation
07:A1AA   8   8   JSR $A20C         ; Recheck payload connection.
07:A1AD   8   8   JSR $A1EF         ; Process combat before testing the marker.
07:A1B0   8   8   BCS $07:A17E
07:A1B2   8   8   LDA $0F
07:A1B4   8   8   BMI $07:A1BE      ; Negative marker advances to the next step.
07:A1B6   8   8   JSL $04B94A
07:A1BA   8   8   JML $02D636
```

### 07:A1BE

Release marker

```asm
; Source    M   X   Instruction       Interpretation
07:A1BE   8   8   INC $03           ; Advance by one word index.
07:A1C0   8   8   INC $03
07:A1C2   8   8   JML $02D636
```

### 07:A1C6

After release

```asm
; Source    M   X   Instruction       Interpretation
07:A1C6   8   8   JSR $A1EF         ; Combat can still reach the destruction path.
07:A1C9   8   8   BCS $07:A17E
07:A1CB   8   8   JML $02D636
```

### 07:A1CF

Destruction marker

```asm
; Source    M   X   Instruction       Interpretation
07:A1CF   8   8   LDA $0F           ; Check marker sign and frame before changing the attribute and step.
07:A1D1   8   8   BMI $07:A1E3
07:A1D3   8   8   LDA $13
07:A1D5   8   8   CMP #$01
07:A1D7   8   8   BNE $07:A1E3
07:A1D9   8   8   LDA #$0E
07:A1DB   8   8   STA $17           ; Write $0E only for a nonnegative marker and frame 1.
07:A1DD   8   8   INC $03
07:A1DF   8   8   INC $03
07:A1E1   8   8   BRA $07:A1E7
```

### 07:A1E3

Advance destruction

```asm
; Source    M   X   Instruction       Interpretation
07:A1E3   8   8   JSL $04B94A       ; Advance sequence before drawing.
07:A1E7   8   8   JML $02D636
```

### 07:A1EB

Terminal attachment step

```asm
; Source    M   X   Instruction       Interpretation
07:A1EB   8   8   JML $02D636       ; Submit without a new combat call.
```

### 07:A1EF

Common combat

```asm
; Source    M   X   Instruction       Interpretation
07:A1EF   8   8   PHP               ; Save caller flags. Widths vary by caller.
07:A1F0   8   8   SEP #$20
07:A1F2   8   8   JSL $04CB31       ; Player contact pass.
07:A1F6   8   8   JSL $04CB74       ; Weapon pass.
07:A1FA   8   8   BEQ $07:A209      ; Zero or overflow clears the carry result.
07:A1FC   8   8   BVS $07:A209
07:A1FE   8   8   BMI $07:A206      ; A remaining negative result selects carry set.
07:A200   8   8   LDA #$0E
07:A202   8   8   TRB $11           ; Clear bits $0E on the other path.
07:A204   8   8   BRA $07:A209
```

### 07:A206

Restore before fatal result

```asm
; Source    M   X   Instruction       Interpretation
07:A206   8   8   PLP               ; Restore saved status before overriding carry.
```

### 07:A207

Fatal return

```asm
; Source    M   X   Instruction       Interpretation
07:A207   8   8   SEC               ; Set carry.
07:A208   8   8   RTS
```

### 07:A209

Restore before nonfatal result

```asm
; Source    M   X   Instruction       Interpretation
07:A209   8   8   PLP               ; Restore original widths.
```

### 07:A20A

Nonfatal return

```asm
; Source    M   X   Instruction       Interpretation
07:A20A   8   8   CLC               ; Clear carry.
07:A20B   8   8   RTS
```

### 07:A20C

Position held projectile

```asm
; Source    M   X   Instruction       Interpretation
07:A20C   8   8   REP #$10
07:A20E   8  16   LDX $1A           ; Indirect through the carrier.
07:A210   8  16   LDA $0035,X
07:A213   8  16   BIT #$28          ; Either bit in $28 inhibits the copy.
07:A215   8  16   BNE $07:A22A
07:A217   8  16   LDY $0038,X       ; Read the stored projectile pointer.
07:A21A   8  16   REP #$20
07:A21C  16  16   LDA $05
07:A21E  16  16   STA $0005,Y
07:A221  16  16   LDA $08
07:A223  16  16   CLC
07:A224  16  16   ADC #$002A        ; Integer Y adds 42, totaling 66 below the carrier.
07:A227  16  16   STA $0008,Y
07:A22A  16  16   SEP #$30          ; Restore byte registers even on skipped copy.
07:A22C   8   8   RTS
```

### 07:A288

First retirement tick

```asm
; Source    M   X   Instruction       Interpretation
07:A288   8   8   LDA $02
07:A28A   8   8   BNE $07:A299      ; Nonzero roles bypass both carrier effects.
07:A28C   8   8   LDA $0B
07:A28E   8   8   BNE $07:A296
07:A290   8   8   JSR $A275         ; First effect for parameter zero.
07:A293   8   8   JSR $A22D         ; Second effect.
07:A296   8   8   INC $02           ; Increment role once.
07:A298   8   8   RTL
```

### 07:A299

Retirement delay

```asm
; Source    M   X   Instruction       Interpretation
07:A299   8   8   DEC A             ; Role 1 increments to 2 before removal.
07:A29A   8   8   BNE $07:A29F
07:A29C   8   8   INC $02
07:A29E   8   8   RTL
```

### 07:A29F

Slot removal

```asm
; Source    M   X   Instruction       Interpretation
07:A29F   8   8   JML $02D928       ; Exit via the shared cleanup routine.
```

### 07:B030

Arena phase

```asm
; Source    M   X   Instruction       Interpretation
07:B030   8   8   LDX $01
07:B032   8   8   JMP ($B035,X)     ; Direct phase offset into bank $07.
```

### 07:B081

Arena substate

```asm
; Source    M   X   Instruction       Interpretation
07:B081   8   8   LDX $02
07:B083   8   8   JMP ($B086,X)     ; Operand $B086 plus $0C selects the timed window.
```

### 07:B17D

Arena window

```asm
; Source    M   X   Instruction       Interpretation
07:B17D   8   8   REP #$20
07:B17F  16   8   LDA $38
07:B181  16   8   BEQ $07:B187      ; Zero before the decrement closes spawning.
07:B183  16   8   DEC $38           ; A tick starting at 1 still reaches the cadence gate.
07:B185  16   8   BRA $07:B196
```

### 07:B187

Window elapsed

```asm
; Source    M   X   Instruction       Interpretation
07:B187  16   8   SEP #$20
07:B189   8   8   JSR $B417         ; Separate projectile check.
07:B18C   8   8   BCS $07:B193
07:B18E   8   8   LDA $1F54
07:B191   8   8   BEQ $07:B1BF      ; Zero occupancy and carry clear permit exit.
07:B193   8   8   JMP $B14E
```

### 07:B196

Spawn selection

```asm
; Source    M   X   Instruction       Interpretation
07:B196  16   8   SEP #$20
07:B198   8   8   LDA $36
07:B19A   8   8   BNE $07:B1BB      ; Nonzero cadence skips attempts.
07:B19C   8   8   LDA $1F54
07:B19F   8   8   AND #$07          ; Low three bits represent two bays and a separate reservation.
07:B1A1   8   8   CMP #$07
07:B1A3   8   8   BEQ $07:B1AE
07:B1A5   8   8   CMP #$03
07:B1A7   8   8   BNE $07:B1B4
07:B1A9   8   8   JSR $B3EE         ; Mask 3 selects the other object.
07:B1AC   8   8   BRA $07:B1BB
```

### 07:B1AE

Occupancy delay

```asm
; Source    M   X   Instruction       Interpretation
07:B1AE   8   8   LDA #$C4
07:B1B0   8   8   STA $36           ; Common increment immediately changes $C4 to $C5.
07:B1B2   8   8   BRA $07:B1BB
```

### 07:B1B4

Carrier attempt

```asm
; Source    M   X   Instruction       Interpretation
07:B1B4   8   8   BIT #$04
07:B1B6   8   8   BNE $07:B1AE      ; Bit 2 set selects the delay.
07:B1B8   8   8   JSR $B399         ; Mask 0, 1 or 2 attempts a carrier.
07:B1BB   8   8   INC $36           ; Increment even after failure. Byte wrap reopens the gate.
07:B1BD   8   8   BRA $07:B14E
```

### 07:B399

Reserve a normal actor

```asm
; Source    M   X   Instruction       Interpretation
07:B399   8   8   JSL $02D8A7       ; Search 15 slots at $0D18 up to $10D8 exclusive, stride $40. Result M8 X16.
```

### 07:B39D

Seed carrier

```asm
; Source    M   X   Instruction       Interpretation
07:B39D   8  16   BNE $07:B3AA      ; Nonzero result bypasses all stores.
07:B39F   8  16   INC $0000,X       ; Mark slot active.
07:B3A2   8  16   LDA #$0A
07:B3A4   8  16   STA $000A,X       ; Assign $0A in the actor pool.
07:B3A7   8  16   STZ $000B,X       ; Parameter zero selects the carrier.
07:B3AA   8  16   SEP #$30
07:B3AC   8   8   RTS
```

### 80:DD20

Actor selection

```asm
; Source    M   X   Instruction       Interpretation
80:DD20   8   8   LDA $0A           ; Actor ID from direct page.
80:DD22   8   8   ASL A
80:DD23   8   8   TAX
80:DD24   8   8   JMP ($FA2F,X)     ; Bank $80 word table, byte index is twice the ID.
```

### 80:FB39

Actor ID $0A bridge

```asm
; Source    M   X   Instruction       Interpretation
80:FB39   8   8   JSL $079EB6       ; Long call to the shared carrier and attachment controller.
80:FB3D   8   8   RTS               ; Return to the pool walker.
```

### 80:FB52

Actor ID $0F bridge

```asm
; Source    M   X   Instruction       Interpretation
80:FB52   8   8   JSL $07B030       ; Arena entry from the same table.
80:FB56   8   8   RTS
```

## Sources

- `docs/enemies/native/review/X3-CarryArm.md`
- `XSharp.Enemies.X3/Enemies/Functional/CarryArm.cs`
- `XSharp.Enemies.X3/Enemies/Functional/CarryArmArena.cs`
- `XSharp.Enemies.X3/Enemies/Functional/CarryArmPayload.cs`
- `XSharp.Tests/X3CarryArmReviewTests.cs`
- `EnemyExtractor/RomImage.cs`

## Open questions

- $079EFC can branch to $079F4B after REP #$30 with M16. The annotated immediate at $079F4B applies to the two later M8 failures only. Whether exhaustion of the first allocation is reachable and what happens on that width-sensitive path need a trace. Neither later branch explicitly undoes prior reservations here.
- The pre-release projectile reaches both collision helpers. Actual response depends on their gates and other slot state. Compare with XSharp contact suppression and HitResponse before concluding that a player or projectile can register damage.
- No dynamic evidence for update order across pools, active-slot reuse, helper clobbers outside the observed width contracts, exact movement rounding, marker timing, effect children or the full cleanup chain. The slot scan establishes a caller without proving all possible callers.
