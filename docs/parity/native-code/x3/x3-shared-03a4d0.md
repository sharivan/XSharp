# X3 — Ride Armor destruction phases, release routes and effect attempts

$03:A4D0 (headerless file offset $01A4D0). X3 vehicle +$3E is a raw offset into three words. Offset two initiates destruction, releases any pilot and attempts seven fragments immediately. Offset four counts 30 further visits. The last visit requests a final effect and selects main mode four, whose handler retires the fixed record on the next dispatch. The camera gate at $03:A549 affects only the intermediate requests. D=$0CC8, DBR=$06, binary M8/X8 at entry and exit. X3-CHIMERA-EJECT-7 follows the seven requests from $03:A63D (file $01A63D) through the small-effect dispatcher. On an unrestricted pass, the same scheduler visit resolves all successful requests into animation records. Motion and alternating submissions begin one pass later.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Vehicle $0CC8 | +$3E | 1 | Destruction phase. Offset two advances to four before any release. | `03:A4D0`, `03:A4DD` |
| Vehicle $0CC8 | +$02 | 1 | Actions $26 and $28 use the alternate release when occupied. | `03:A4EF`, `03:A4F1`, `03:A4F5` |
| Vehicle $0CC8 | +$0B | 1 | Occupancy bit six and submission inhibit bit two. | `03:A4EB`, `03:A1D5`, `03:A507` |
| Vehicle $0CC8 | +$10 | 1 | Unsigned magnitude for the horizontal base offset. | `03:A503`, `03:A522`, `03:A524` |
| Vehicle $0CC8 | +$33 | 1 | Overlay flags. Bit six also determines displacement sign. | `03:A4E1`, `03:A527` |
| Vehicle $0CC8 | +$3C | 2 | Saved player target for special release. | `03:A1D9`, `03:A1DB` |
| Vehicle $0CC8 | +$4F | 1 | Destruction countdown. The setup visit does not decrement it. | `03:A50D`, `03:A513` |
| Low WRAM | $1F4F | 1 | Pre-decremented by the special helper. An accepted request increments it again. | `04:D240`, `04:D249` |
| Low WRAM | $0000 | 2 | Category and attribute bytes during the initial burst. Reused as a signed X offset on later visits. | `03:A645`, `03:A64A`, `03:A533` |
| Low WRAM | $0002 | 7 | Y offset word, two mask words and frame mask byte for the intermediate helper. | `03:A536`, `03:A53C`, `03:A53F`, `03:A546` |
| Small effect $1818 + $20 × slot | +$00 | 2 | $02:D859 scans physical slots 0 through 39 on every attempt. Only word $0000 is free. The constructor stores $01 in the low byte. Initialization increments the high byte from zero to one. | `03:A64F`, `03:A673`, `00:DB1B` |
| Small effect $1818 + $20 × slot | +$04 | 3 | 24-bit X in subpixels. Only the upper two bytes come from vehicle +$05. There is no per-piece displacement. | `02:DA05` |
| Small effect $1818 + $20 × slot | +$07 | 3 | 24-bit Y in subpixels. Only the upper two bytes come from vehicle +$08, after the current action and terrain work if entered from the warning pass. | `02:DA0A` |
| Small effect $1818 + $20 × slot | +$0A | 2 | ID $2B and selector $13..$19. Once the script is latched, +$0B becomes $00 for even slots or $20 for odd slots. It no longer identifies the requested piece. | `03:A64F`, `03:A673`, `00:DB17`, `02:FD92` |
| Small effect $1818 + $20 × slot | +$0C | 2 | A previous vertical limit may survive release at $02:D928. If nonzero and unsigned below Y, $02:FDAD clamps Y, clears the limit and replaces the upward velocity with the logical half of its 16-bit negation before motion. | `02:DA00`, `00:F67C` |
| Small effect $1818 + $20 × slot | +$0E | 1 | The regular scan clears bit seven. A successful position check at $02:D636 sets $81 before checking the output queue capacity. Inspect the queue to establish actual insertion. | `00:DB1B`, `00:F67C` |
| Small effect $1818 + $20 × slot | +$0F | 1 | Marker $80 for all seven. On forced expiry $04:B963 uses a signed displacement of −3 from the next triplet to reload the same record. | `04:B9A4` |
| Small effect $1818 + $20 × slot | +$10 | 1 | Cleared on setup. Incremented before the retention check on subsequent visits. An odd result admits even physical slots to submission, an even result admits odd ones. | `02:FD62`, `02:FD92` |
| Small effect $1818 + $20 × slot | +$11 | 1 | Both normal orientations yield $29. Body bit six is not inherited as a fragment flip. | `03:A64A`, `02:D9F9` |
| Small effect $1818 + $20 × slot | +$12 | 1 | Copied vehicle category. Models 0, 1 and 2 use $04, selecting count $00EB and pointers $07C0. Model 3 uses $02, selecting $00EA and $0780. Both queues hold 32 pointers. | `03:A645`, `00:F67C` |
| Small effect $1818 + $20 × slot | +$13 | 3 | Timer $FF and 16-bit cursor $D6FF + 5 × request index. Motion visits decrement the timer via $04:B94A. | `04:B998`, `04:B99E` |
| Small effect $1818 + $20 × slot | +$16 | 1 | Inherited group from the vehicle’s $06:B517 table in x3-shared-039683. Model order is $1E, $22, $3B, $3C. | `04:B97C`, `04:B984` |
| Small effect $1818 + $20 × slot | +$17 | 1 | Raw image $AF..$B5 includes bit seven. The index before that flag is $2F..$35. This is independent of the adjacent animation marker. | `04:B9A9`, `04:B9AD` |
| Small effect $1818 + $20 × slot | +$18 | 1 | Vehicle +$18 copied from the runtime byte at $7F:8225. The regression uses a synthetic $6D to distinguish inheritance from a hardcoded value. | `03:A64F`, `03:A673` |
| Small effect $1818 + $20 × slot | +$1A | 2 | Signed horizontal speed. $02:D6F8 adds it to X after subtracting zero horizontal deceleration. | `02:FD77`, `02:FD7A` |
| Small effect $1818 + $20 × slot | +$1C | 2 | Signed upward speed. Subtract $30 before subtracting the result from Y. A nonpositive incoming value sets activity bit six for $2B. | `02:FD84`, `02:FD87` |
| Small effect $1818 + $20 × slot | +$1E | 2 | Two acceleration bytes $30 and $00. The first application is on the pass after initialization. | `02:FD6D` |
| Low WRAM | $0002 | 2 | Selector and ID while searching. A successful constructor replaces both bytes with its chosen slot address. A refusal leaves the original pair and returns low A=$01 with C set. | `03:A64F`, `03:A673`, `03:A677` |
| Low WRAM | $000C | 2 | Cleared on successful construction. Reused by the script selector as separate scratch storage. | `02:DA00`, `04:B97C` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `03:A4D5` | `12 A5` | `03` | `03:A512` | `03:A4D2` | Offset zero returns immediately. |
| `03:A4D7` | `DB A4` | `03` | `03:A4DB` | `03:A4D2` | Offset two enters setup. |
| `03:A4D9` | `13 A5` | `03` | `03:A513` | `03:A4D2` | Offset four counts down. |
| `03:9511` | `D0 A4` | `03` | `03:A4D0` | `03:9510` | Phase table. |
| `03:9514` | `4E A4` | `03` | `03:A44E` | `03:9513` | Final limits. |
| `03:A4FA` | `CA A1` | `03` | `03:A1CA` | `03:A4F9` | Special release. |
| `03:A4FF` | `E3 A1` | `03` | `03:A1E3` | `03:A4FE` | Ordinary release. |
| `03:A510` | `3D A6` | `03` | `03:A63D` | `03:A50F` | Fragment burst. |
| `03:A1DC` | `3A D2 04` | encoded | `04:D23A` | `03:A1DB` | Target entry. |
| `03:A640` | `00 80 01` | encoded | `01:8000` | `03:A63F` | Command. |
| `03:A518` | `E0 D6 04` | encoded | `04:D6E0` | `03:A517` | Final effect. |
| `03:A54A` | `8A D5 02` | encoded | `02:D58A` | `03:A549` | Camera gate. |
| `03:A550` | `FB D6 04` | encoded | `04:D6FB` | `03:A54F` | Timed effects. |
| `03:A650` | `C0 D9 02` | encoded | `02:D9C0` | `03:A64F` | Selector $13. At $3F:D5AF, the relative word $0176 selects $3F:D6FF from $3F:D589. |
| `03:A656` | `C0 D9 02` | encoded | `02:D9C0` | `03:A655` | Selector $14. At $3F:D5B1, the relative word $017B selects $3F:D704 from $3F:D589. |
| `03:A65C` | `C0 D9 02` | encoded | `02:D9C0` | `03:A65B` | Selector $15. At $3F:D5B3, the relative word $0180 selects $3F:D709 from $3F:D589. |
| `03:A662` | `C0 D9 02` | encoded | `02:D9C0` | `03:A661` | Selector $16. At $3F:D5B5, the relative word $0185 selects $3F:D70E from $3F:D589. |
| `03:A668` | `C0 D9 02` | encoded | `02:D9C0` | `03:A667` | Selector $17. At $3F:D5B7, the relative word $018A selects $3F:D713 from $3F:D589. |
| `03:A66E` | `C0 D9 02` | encoded | `02:D9C0` | `03:A66D` | Selector $18. At $3F:D5B9, the relative word $018F selects $3F:D718 from $3F:D589. |
| `03:A674` | `C0 D9 02` | encoded | `02:D9C0` | `03:A673` | Selector $19. At $3F:D5BB, the relative word $0194 selects $3F:D71D from $3F:D589. |
| `00:F57D` | `7C F6` | `00` | `00:F67C` | `00:DB1B` | Small-effect ID $2B. The directory is mirrored at $80:F527. |
| `00:F67D` | `2B FD 02` | encoded | `02:FD2B` | `00:F67C` | Enter directly at the latch test. |
| `02:FD5F` | `67 B9 04` | encoded | `04:B967` | `02:FD5E` | Select the pose only once for this slot. |
| `02:FD70` | `35 BE 04` | encoded | `04:BE35` | `02:FD6F` | Horizontal index draw. |
| `02:FD7D` | `35 BE 04` | encoded | `04:BE35` | `02:FD7C` | Vertical index draw. |
| `3F:805A` | `89 D5 3F` | encoded | `3F:D589` | `04:B97C` | Vehicle model 0, group $1E. The adjacent bank byte is consumed at $04:B984. |
| `3F:8066` | `89 D5 3F` | encoded | `3F:D589` | `04:B97C` | Vehicle model 1, group $22. The adjacent bank byte is consumed at $04:B984. |
| `3F:80B1` | `89 D5 3F` | encoded | `3F:D589` | `04:B97C` | Vehicle model 2, group $3B. The adjacent bank byte is consumed at $04:B984. |
| `3F:80B4` | `89 D5 3F` | encoded | `3F:D589` | `04:B97C` | Vehicle model 3, group $3C. The adjacent bank byte is consumed at $04:B984. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:DAE6` | `035AE6` | `02:FD77` | 8 | 2 | 2 | 16 | Signed X subpixels per visit. Mask the first draw with $000E. The three seeded runs exercise all eight distinct words. |
| `06:DAF6` | `035AF6` | `02:FD84` | 8 | 2 | 2 | 16 | Upward Y subpixels per visit before gravity. Mask the second draw with $000E. All eight distinct words occur in the same runs. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 03:9510

Dispatch after the ordinary warning pass or directly while destruction is active.

```asm
; Source    M   X   Instruction       Interpretation
03:9510   8   8   JSR $A4D0         ; Read the current phase, including any change on this visit.
03:9513   8   8   JMP $A44E         ; Final boundary helper still runs.
```

### 03:A4D0

No bounds or alignment check.

```asm
; Source    M   X   Instruction       Interpretation
03:A4D0   8   8   LDX $3E
03:A4D2   8   8   JMP ($A4D5,X)     ; JMP through a program-bank word, reusing the return address of the caller’s JSR.
```

### 03:A4DB

Setup and special pilot release.

```asm
; Source    M   X   Instruction       Interpretation
03:A4DB   8   8   LDA #$04
03:A4DD   8   8   STA $3E           ; Advance to offset four before any downstream work.
03:A4DF   8   8   LDA #$29
03:A4E1   8   8   ORA $33
03:A4E3   8   8   STA $11           ; Seed attributes from $29 OR saved orientation.
03:A4E5   8   8   LDA #$FF
03:A4E7   8   8   STA $26           ; Cooldown becomes $FF.
03:A4E9   8   8   LDA #$0D
03:A4EB   8   8   BIT $0B
03:A4ED   8   8   BVC $03:A503      ; No pilot leaves A=$0D for +$10.
03:A4EF   8   8   LDA $02
03:A4F1   8   8   CMP #$28
03:A4F3   8   8   BEQ $03:A4F9      ; Occupied actions $28 and $26 select the special release.
03:A4F5   8   8   CMP #$26
03:A4F7   8   8   BNE $03:A4FE
03:A4F9   8   8   JSR $A1CA         ; Clear occupancy before forwarding the saved target.
03:A4FC   8   8   BRA $03:A501
```

### 03:A4FE

Ordinary pilot release and common preparation.

```asm
; Source    M   X   Instruction       Interpretation
03:A4FE   8   8   JSR $A1E3         ; The previously reviewed ordinary release sets $0A7B to $86 and joins the player reset.
03:A501   8   8   LDA #$00          ; Both piloted releases use zero displacement.
03:A503   8   8   STA $10           ; Reuse the old tap-window armed byte for a horizontal offset magnitude.
03:A505   8   8   LDA #$04
03:A507   8   8   TSB $0B           ; Set bit two, suppressing ordinary vehicle submission.
03:A509   8   8   STZ $0E           ; Clear submission status.
03:A50B   8   8   LDA #$1E
03:A50D   8   8   STA $4F           ; Thirty further dispatch visits, starting next time.
03:A50F   8   8   JSR $A63D         ; Request seven fragments even when the pool is already full.
03:A512   8   8   RTS               ; Also the idle phase. On that path X is zero with Z set from LDX, other registers and C/V unchanged.
```

### 03:A1CA

Special occupied release at $03:A1CA, file $01A1CA.

```asm
; Source    M   X   Instruction       Interpretation
03:A1CA   8   8   STZ $0A08         ; Clear three player attachment fields.
03:A1CD   8   8   STZ $0A3C
03:A1D0   8   8   STZ $0A54
03:A1D3   8   8   LDA #$40
03:A1D5   8   8   TRB $0B           ; Remove the mounted flag before the target helper tests it at $04:D25A.
03:A1D7   8   8   REP #$20
03:A1D9  16   8   LDA $3C           ; Forward the entire +$3C word.
03:A1DB  16   8   JSL $04D23A
03:A1DF  16   8   SEP #$20
03:A1E1   8   8   BRA $03:A1F6      ; Join the ordinary player reset at $A1F6, bypassing the initial $86 write.
```

### 04:D23A

Alternate target entry at $04:D23A, file $02523A.

```asm
; Source    M   X   Instruction       Interpretation
04:D23A  16   8   PHP               ; Save M16/X8 before narrowing A. The hidden high byte retains the target high byte.
04:D23B  16   8   SEP #$20
04:D23D   8   8   STZ $0A46
04:D240   8   8   DEC $1F4F         ; Pre-decrement $1F4F modulo 256.
04:D243   8   8   STZ $0CF8         ; Clear vehicle +$30 and the companion gate.
04:D246   8   8   STZ $1F1D
04:D249   8   8   BRA $04:D24C      ; Reuse the $04:D24C body. Clear $0A7D bit four permits a player $E6 request with target $0A88 and an increment of $1F4F. Set bit four skips the request and leaves the earlier decrement in place.
```

### 03:A63D

Seven attempts at $03:A63D, file $01A63D. D still points to the vehicle. $02:D9C0 allocates with X16, using the caller’s M8/X8 again on return. The fragment constructor is shared with x3-actor-mud-pourer but the incoming scratch bytes and positions differ.

```asm
; Source    M   X   Instruction       Interpretation
03:A63D   8   8   LDA #$29
03:A63F   8   8   JSL $018000       ; Issue CPU command $29 before the first attempt.
03:A643   8   8   LDA $12
03:A645   8   8   STA $0000         ; Supply category through absolute byte zero.
03:A648   8   8   LDA $11
03:A64A   8   8   STA $0001         ; Supply the live flags through byte one. The constructor XORs its high-two-bit mask with those same flags, clearing those bits in the child.
03:A64D   8   8   LDA #$13
03:A64F   8   8   JSL $02D9C0       ; ID $2B, selector $13. $3F:D6FF gives marker $80, image $2F latched as $AF. No carry branch between constructors.
03:A653   8   8   LDA #$14
03:A655   8   8   JSL $02D9C0       ; ID $2B, selector $14. $3F:D704 gives marker $80, image $30 latched as $B0.
03:A659   8   8   LDA #$15
03:A65B   8   8   JSL $02D9C0       ; ID $2B, selector $15. $3F:D709 gives marker $80, image $31 latched as $B1.
03:A65F   8   8   LDA #$16
03:A661   8   8   JSL $02D9C0       ; ID $2B, selector $16. $3F:D70E gives marker $80, image $32 latched as $B2.
03:A665   8   8   LDA #$17
03:A667   8   8   JSL $02D9C0       ; ID $2B, selector $17. $3F:D713 gives marker $80, image $33 latched as $B3.
03:A66B   8   8   LDA #$18
03:A66D   8   8   JSL $02D9C0       ; ID $2B, selector $18. $3F:D718 gives marker $80, image $34 latched as $B4.
03:A671   8   8   LDA #$19
03:A673   8   8   JSL $02D9C0       ; ID $2B, selector $19. $3F:D71D gives marker $80, image $35 latched as $B5. Attempted even after six failures.
03:A677   8   8   RTS               ; C reports the final constructor’s failure only.
```

### 03:A513

Count down, then request retirement.

```asm
; Source    M   X   Instruction       Interpretation
03:A513   8   8   DEC $4F           ; Pre-decrement +$4F. Visits 1..29 of this phase take the intermediate path.
03:A515   8   8   BNE $03:A520
03:A517   8   8   JSL $04D6E0       ; At zero issue command $23 and try a final type two effect at the vehicle origin. The local $02:D58A gate is bypassed.
03:A51B   8   8   LDA #$04
03:A51D   8   8   STA $01           ; Set main mode four even if the effect could not allocate. A low=4, N and Z clear.
03:A51F   8   8   RTS
```

### 03:A520

Intermediate bursts.

```asm
; Source    M   X   Instruction       Interpretation
03:A520   8   8   REP #$20
03:A522  16   8   LDA $10
03:A524  16   8   AND #$00FF        ; Zero-extend +$10, normally zero after a release or 13 when unoccupied.
03:A527  16   8   BIT $32           ; Word BIT uses +$33 bit six as V. Negate the magnitude when set.
03:A529  16   8   BVC $03:A52F
03:A52B  16   8   EOR #$FFFF
03:A52E  16   8   INC A
03:A52F  16   8   SEC
03:A530  16   8   SBC #$000D        ; Subtract another 13. This yields −13 when initially occupied, zero or −26 otherwise.
03:A533  16   8   STA $0000
03:A536  16   8   STZ $0002         ; Y base offset zero.
03:A539  16   8   LDA #$001F
03:A53C  16   8   STA $0004
03:A53F  16   8   STA $0006         ; Five random bits per coordinate.
03:A542  16   8   SEP #$20
03:A544   8   8   LDA #$07
03:A546   8   8   STA $0008         ; Low three frame-counter bits gate the position draws.
03:A549   8   8   JSL $02D58A
03:A54D   8   8   BCS $03:A553      ; Skip the burst on camera rejection, after already spending the countdown tick.
03:A54F   8   8   JSL $04D6FB       ; The existing helper separately draws a CPU command on $09CC multiples of 16, then positions on multiples of eight. Capacity is checked after those draws.
03:A553   8   8   RTS               ; No returned success contract. A, X, Y and arithmetic flags can change. D, DBR and M8/X8 survive.
```

### 02:D9F4

Constructor excerpt, successful allocation. D = $0CC8, X = chosen slot. The vehicle never offsets its own position between attempts.

```asm
; Source    M   X   Instruction       Interpretation
02:D9F4   8  16   LDA $0001         ; $03:A64A saved the same vehicle flags read at $02:D9F9.
02:D9F7   8  16   AND #$C0
02:D9F9   8  16   EOR $11           ; ($0001 AND $C0) XOR vehicle +$11, giving $29 for either normal facing.
02:D9FB   8  16   STA $0011,X
02:D9FE   8  16   REP #$20
02:DA00  16  16   STZ $000C         ; Absolute word $000C. The slot’s +$0C word survives.
02:DA03  16  16   LDA $05
02:DA05  16  16   STA $0005,X       ; Copy the integer X word only. The old +$04 fraction survives.
02:DA08  16  16   LDA $08
02:DA0A  16  16   STA $0008,X       ; Copy the integer Y word only. The old +$07 fraction survives.
```

### 00:DB17

Unrestricted small-effect pass. The scheduler at $00:D957 processes the fixed vehicle at $00:D980 before this later pass at $00:DA20. D now identifies one $20-byte effect. The high byte of the activity word did matter to allocation but only the low byte gates dispatch.

```asm
; Source    M   X   Instruction       Interpretation
00:DB17   8   8   LDA $0A           ; ID $2B, independent of the hostile projectile with the same numeric ID.
00:DB19   8   8   ASL A
00:DB1A   8   8   TAX
00:DB1B   8   8   JSR ($F527,X)     ; X=$56 addresses $00:F57D, program bank $00.
```

### 00:F67C

The $2B bridge bypasses the $02:FD23 override used by effects $36 and $37. The shared initialization and update are in x3-pool-f527-36.

```asm
; Source    M   X   Instruction       Interpretation
00:F67C   8   8   JSL $02FD2B       ; An inactive +$01 takes the initialization path. A nonzero byte updates.
00:F680   8   8   RTS
```

### 02:FD5D

Selector and motion excerpt for this vehicle. Y holds +$0B AND $7F. Inherited +$11=$29 already supplies a nonzero low nibble. This first pass initializes without moving or submitting.

```asm
; Source    M   X   Instruction       Interpretation
02:FD5D   8  16   TYA               ; Selectors $13 through $19 in allocation order.
02:FD5E   8  16   JSL $04B967       ; Resolve a script through the inherited group. DBR returns to $06.
02:FD62   8  16   STZ $10           ; Zero the alternating submission counter.
02:FD64   8  16   REP #$20
02:FD66  16  16   BIT $0A           ; Word BIT tests original +$0B bit seven as N. It is clear in all seven requests.
02:FD68  16  16   BMI $02:FD89
02:FD6A  16  16   LDA #$0030
02:FD6D  16  16   STA $1E           ; Gravity $30 and horizontal deceleration zero.
02:FD6F  16  16   JSL $04BE35       ; First draw for this slot. No parent-side velocity draws.
02:FD73  16  16   AND #$000E
02:FD76  16  16   TAX
02:FD77  16  16   LDA $DAE6,X       ; Eight signed horizontal words at $06:DAE6.
02:FD7A  16  16   STA $1A
02:FD7C  16  16   JSL $04BE35       ; Second draw for this slot.
02:FD80  16  16   AND #$000E
02:FD83  16  16   TAX
02:FD84  16  16   LDA $DAF6,X       ; Eight upward-positive words at $06:DAF6.
02:FD87  16  16   STA $1C
02:FD89  16  16   TDC
02:FD8A  16  16   SEC
02:FD8B  16  16   SBC #$1818        ; Subtract the first small-effect address from D.
02:FD8E  16  16   SEP #$20
02:FD90   8  16   AND #$20
02:FD92   8  16   STA $0B           ; Replace the selector with physical slot parity ($00 or $20).
02:FD94   8  16   RTL               ; M8/X16. The dispatcher narrows the indexes at the next iteration or at loop exit.
```

### 04:B97C

Directory excerpt. X is three times the inherited group. $000E contains the selector supplied to $04:B967. All four vehicle groups share a single script base.

```asm
; Source    M   X   Instruction       Interpretation
04:B97C  16  16   LDA $3F8000,X     ; Low word at $3F:8000 plus X.
04:B980  16  16   STA $14
04:B982  16  16   SEP #$20
04:B984   8  16   LDA $3F8002,X     ; Bank at $3F:8002 plus X.
04:B988   8  16   PHA
04:B989   8  16   PLB               ; Use bank $3F temporarily.
04:B98A   8  16   REP #$20
04:B98C  16  16   LDA $000E
04:B98F  16  16   AND #$00FF
04:B992  16  16   ASL A
04:B993  16  16   TAY
04:B994  16  16   LDA ($14),Y       ; Relative word at $3F:D5AF through $3F:D5BB in steps of two.
04:B996  16  16   ADC $14           ; Add $D589. The doubled byte selector did not set carry.
04:B998  16  16   STA $14
04:B99A  16  16   SEP #$30
04:B99C   8   8   LDA ($14)
04:B99E   8   8   STA $13           ; Load duration $FF.
04:B9A0   8   8   LDY #$01
04:B9A2   8   8   LDA ($14),Y
04:B9A4   8   8   STA $0F           ; Load marker $80. The negative marker selects a relative loop on expiry.
04:B9A6   8   8   INY
04:B9A7   8   8   LDA ($14),Y
04:B9A9   8   8   STA $17           ; Load image index $2F through $35.
04:B9AB   8   8   LDA #$80
04:B9AD   8   8   TSB $17           ; Set bit seven of the stored image. The loader then restores DBR and P.
```

## Sources

- `docs/parity/native-code/x3/x3-pool-f7a8-19.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-shared-03a25c.md`
- `docs/parity/native-code/x3/x3-service-04d4c9.md`
- `docs/parity/native-code/x3/x3-service-018000.md`
- `docs/parity/native-code/x3/x3-actor-escanail.md`
- `docs/parity/native-code/x3/x3-actor-14.md`
- `docs/parity/native-code/x3/x3-shared-07cb3f.md`
- `XSharp/Engine/Entities/Objects/ChimeraRideArmor.Combat.cs`
- `XSharp/Engine/Entities/SnesObjectPoolController.cs`
- `docs/parity/native-code/x3/x3-shared-039683.md`
- `docs/parity/native-code/x3/x3-event-dispatch.md`
- `docs/parity/native-code/x3/x3-actor-mud-pourer.md`
- `docs/parity/native-code/x3/x3-pool-f527-36.md`
- `docs/parity/native-code/x3/x3-actor-notor-banger.md`
- `docs/parity/native-code/x3/x3-actor-caterkiller.md`
- `docs/parity/native-code/x1/x1-shared-83cc52.md`
- `docs/parity/native-code/x2/x2-shared-038ab1.md`
- `tools/parity/test_x3_banks01_03.py`
- `tools/parity/test_x3_ejection.py`

## Open questions

- Regression. Exercise both release entries, rejection through $0A7D bit four, an unoccupied vehicle in each orientation, and zero through seven free records. Verify all seven attempts and the final constructor carry, the first signed base offsets, the separate random draw gates and the camera-independent terminal request.
- ChimeraRideArmor.Combat.UpdateWarning dismounts and plays $29 but does not request seven type $2B fragments there. UpdateExplosion centers every intermediate burst at X−13 before randomness. That matches occupied release. Test an empty vehicle and both facings for the other native bases, and check the special target action with a pilot.
- The camera-independent statement concerns the local final phase only. The earlier vehicle retention gate can still retire an offscreen record. The probe verifies CPU-side requests without inferring rendered or audible output.
- X3-CHIMERA-EJECT-7. Run test_x3_ejection.py. Set vehicle model zero, action two, +$0B=$C0, +$3E=2, integer position (112,80), fractions $AB and $CD, camera (0,0), seed $1234 and zeroed slots. Gate unrelated passes with $1F24=$1F2B=1. At $00:D957 the unrestricted vehicle and effect passes run in that order. The first differing field against UpdateWarning is the setup write of $01 at $1818. The managed code requests no corresponding small effect.
- Capacity. Each request restarts its scan at $1818. $02:D9D1 takes the failure branch to $02:DA18 on Z clear. PLP then SEC returns without reserving a slot. Success restores P and clears C at $02:DA16. No caller retry or cancellation occurs. With n free slots the first min(n,7) selectors succeed in physical order. An older uninitialized child in slot one between new slots zero and two consumes the second velocity pair, so the second new effect takes the third pair. All seven requests run even for n=0. $1F29 nonzero selects $00:DB2C and defers initialization of the fresh positive activities.
- Trace. With seven admissions, age zero has origins (28672,20480) in subpixels. The seed reaches $5C9B after fourteen draws. Initial (vx,vy) pairs with screen Y positive down are (−384,−1280), (384,−1024), (256,−896), (−512,−1152), (384,−512), (128,−1152), (512,−1152). No motion occurs on initialization. Then vy increases by 48 before integration. At age one slot zero is at (28288,19248).
- Presentation. In ejection_trace the next scans isolate $00:DB07 with empty output queues. The insertion masks for ages 0..3 are $00, $55, $2A, $55. With the fixed camera, the seven records retire at ages 82, 74, 70, 78, 60, 78, 78. The pre-motion retention gate accepts X in [−64,320) and Y in [−64,288). Post-motion submission needs X in [−32,288) and Y in [−32,256), the matching slot parity and queue space.
- Comparison. X1’s fixed Ride Armor can make 18 pieces and stops each group on refusal (x1-shared-83cc52). The X2 Rabbit source gate in x2-shared-038ab1 accepts Y in [−128,352), wider than the X3 vehicle gate [−96,320) at $03:A5EC. Neither source gate specifies fragment visibility. XSharp’s SnesObjectPoolController.ReserveAtUntilDeath already applies retained fractions. Verify retained +$0C in real rooms and measure actual rendered presentation separately. A synthetic stale limit and forced script expiry only establish CPU behavior.
