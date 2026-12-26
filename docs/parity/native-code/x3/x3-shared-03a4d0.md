# X3 — Ride Armor destruction phases, release routes and effect attempts

$03:A4D0 (headerless file offset $01A4D0). X3 vehicle +$3E is a raw offset into three words. Offset two initiates destruction, releases any pilot and attempts seven fragments immediately. Offset four counts 30 further visits. The last visit requests a final effect and selects main mode four, whose handler retires the fixed record on the next dispatch. The camera gate at $03:A549 affects only the intermediate requests. D=$0CC8, DBR=$06, binary M8/X8 at entry and exit.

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
| `03:A650` | `C0 D9 02` | encoded | `02:D9C0` | `03:A64F` | Variant $13. |
| `03:A656` | `C0 D9 02` | encoded | `02:D9C0` | `03:A655` | Variant $14. |
| `03:A65C` | `C0 D9 02` | encoded | `02:D9C0` | `03:A65B` | Variant $15. |
| `03:A662` | `C0 D9 02` | encoded | `02:D9C0` | `03:A661` | Variant $16. |
| `03:A668` | `C0 D9 02` | encoded | `02:D9C0` | `03:A667` | Variant $17. |
| `03:A66E` | `C0 D9 02` | encoded | `02:D9C0` | `03:A66D` | Variant $18. |
| `03:A674` | `C0 D9 02` | encoded | `02:D9C0` | `03:A673` | Variant $19. |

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

Seven attempts at $03:A63D, file $01A63D.

```asm
; Source    M   X   Instruction       Interpretation
03:A63D   8   8   LDA #$29
03:A63F   8   8   JSL $018000       ; Issue CPU command $29 before the first attempt.
03:A643   8   8   LDA $12
03:A645   8   8   STA $0000         ; Supply category through absolute byte zero.
03:A648   8   8   LDA $11
03:A64A   8   8   STA $0001         ; Supply the live flags through byte one. The constructor XORs its high-two-bit mask with those same flags, clearing those bits in the child.
03:A64D   8   8   LDA #$13
03:A64F   8   8   JSL $02D9C0       ; Type $2B, first variant $13. No carry branch between constructors.
03:A653   8   8   LDA #$14
03:A655   8   8   JSL $02D9C0
03:A659   8   8   LDA #$15
03:A65B   8   8   JSL $02D9C0
03:A65F   8   8   LDA #$16
03:A661   8   8   JSL $02D9C0
03:A665   8   8   LDA #$17
03:A667   8   8   JSL $02D9C0
03:A66B   8   8   LDA #$18
03:A66D   8   8   JSL $02D9C0
03:A671   8   8   LDA #$19
03:A673   8   8   JSL $02D9C0       ; Variant $19 is attempted even after six failures.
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

## Open questions

- Regression. Exercise both release entries, rejection through $0A7D bit four, an unoccupied vehicle in each orientation, and zero through seven free records. Verify all seven attempts and the final constructor carry, the first signed base offsets, the separate random draw gates and the camera-independent terminal request.
- ChimeraRideArmor.Combat.UpdateWarning dismounts and plays $29 but does not request seven type $2B fragments there. UpdateExplosion centers every intermediate burst at X−13 before randomness. That matches occupied release. Test an empty vehicle and both facings for the other native bases, and check the special target action with a pilot.
- The camera-independent statement concerns the local final phase only. The earlier vehicle retention gate can still retire an offscreen record. The probe verifies CPU-side requests without inferring rendered or audible output.
