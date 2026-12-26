# X3 — Gravity Well pull, capture window and four signed speed bands

$02:DB76 (headerless file offset $015B76). Reaction one continues the table at $02:DB50. The ordinary scan at $01:A506 uses column 12, sets primary mode six and supplies 60 in +$30. Blady decrements this delay on each ordinary pass until the 60th visit enters $02:DB3F. Call this t0. The next 30 pulls require a qualifying source. The final 29 pulls retain the field slot as a coordinate source even if its active byte becomes zero. The t60 visit selects defeat. Enemy movement uses signed 16.8 coordinates and leaves both velocity words untouched.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Captured actor D | +$01 | 2 | 04/00 starts the defeat routine. The source-loss handler instead requests mode eight. | `02:DBD3`, `02:DBD5` |
| Captured actor D | +$04 | 6 | 16.8 X and Y, fractional byte first on each axis. Stored velocity words are not rewritten. | `02:DD68`, `02:DD6D`, `02:DDA2`, `02:DDB0`, `02:DDBA`, `02:DDCE` |
| Captured actor D | +$30 | 1 | Delay, then two countdowns of 30. The decrement precedes the speed checks. | `02:DB9F`, `02:DBAF`, `02:DBCD`, `02:DBE2`, `02:DC3C` |
| Captured actor D | +$33 | 1 | Inner phase bits 3..4 change from eight to $10 at the end of the checked phase. | `02:DBA5`, `02:DBAB` |
| WRAM | $10DD | 5 | Integer X at $10DD and Y at $10E0. The intervening fraction is ignored. | `02:DD5C`, `02:DD62` |
| WRAM | $0008 | 2 | Fast phase debris selector. Zero except on the two boundary visits. | `02:DBDF`, `02:DC05`, `02:DC1D`, `02:DC32` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `02:DB6C` | `76 DB` | `02` | `02:DB76` | `02:DB50` | Reaction one, ordinary pull on reviewed actors $03 and $1F. |
| `02:DB7C` | `82 DB` | `02` | `02:DB82` | `02:DB79` | Install 30 and phase one, preserving the reaction code. |
| `02:DB7E` | `92 DB` | `02` | `02:DB92` | `02:DB79` | Require an active source and apply the slow vector. |
| `02:DB80` | `CD DB` | `02` | `02:DBCD` | `02:DB79` | Faster pull followed by defeat. |
| `02:DB93` | `D3 DD` | `02` | `02:DDD3` | `02:DB92` | Check the first weapon slot. |
| `02:DBB4` | `5C DD` | `02` | `02:DD5C` | `02:DBB3` | Slow phase direction. |
| `02:DBC9` | `7D DD` | `02` | `02:DD7D` | `02:DBC8` | Apply quarter speed. |
| `02:DBDC` | `5C DD` | `02` | `02:DD5C` | `02:DBDB` | Fast phase direction. |
| `02:DC30` | `7D DD` | `02` | `02:DD7D` | `02:DC2F` | Apply the selected speed. |
| `02:DC38` | `4D DC` | `02` | `02:DC4D` | `02:DC37` | Request a moving part. |
| `02:DC43` | `A7 DE` | `02` | `02:DEA7` | `02:DC42` | Restore the palette bits. |
| `02:DD73` | `23 D3 04` | encoded | `04:D323` | `02:DD72` | Resolve relative direction from four integer words. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:E10E` | `03610E` | `02:DBB6`, `02:DBBF` | 32 | 4 | 2 + 2 | 128 | Signed X and upward Y, nominal magnitude 384 subpixels per pass. |
| `06:E18E` | `03618E` | `02:DC08`, `02:DC0F` | 32 | 4 | 2 + 2 | 128 | Faster signed X and upward Y, nominal magnitude 512 subpixels per pass. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 02:DB50

Recover the indexed call site from the reviewed common wrapper.

```asm
; Source    M   X   Instruction       Interpretation
02:DB50   8   8   JSR ($DB6C,X)     ; M8/X8, DBR $06, D = captured slot. PHP at $02:DB4F saves widths. X = 2 × ((+$33 & 7) − 1), scratch $0000 = (+$33 & $18) >> 2.
02:DB53   8   8   BCS $02:DB58      ; Carry set requests $02:D636. Both paths restore P before the outer $02:D58A camera check.
```

### 02:DB76

Reaction one indexes three reachable inner states.

```asm
; Source    M   X   Instruction       Interpretation
02:DB76   8   8   LDX $0000         ; Reload the phase displacement with X8.
02:DB79   8   8   JMP ($DB7C,X)     ; Use the word in program bank $02 directly. No phase bounds check. Phase zero reaches the existing $02:DB82 setup.
```

### 02:DB92

The first movement phase samples the weapon before decrement.

```asm
; Source    M   X   Instruction       Interpretation
02:DB92   8   8   JSR $DDD3         ; $02:DDD3 accepts an active $10D8 record with +$30 zero, ID $15 or ID $0C with +$0E nonzero.
02:DB95   8   8   BCS $02:DB9F      ; Carry clear falls through to $02:DB97. Set +$01 to eight, clear the delay, request a draw and wait for the next enemy pass to resume.
```

### 02:DB9F

Slow pull through the transition tick.

```asm
; Source    M   X   Instruction       Interpretation
02:DB9F   8   8   DEC $30           ; The first 30 active visits count down from 30. Test the source even at one.
02:DBA1   8   8   BNE $02:DBB1
02:DBA3   8   8   LDA #$18          ; On expiry replace phase 1 by phase 2, retaining the other bits.
02:DBA5   8   8   TRB $33
02:DBA7   8   8   LDA #$10
02:DBA9   8   8   ORA $33
02:DBAB   8   8   STA $33
02:DBAD   8   8   LDA #$1E          ; Reload 30. The advance below still uses quarter speed.
02:DBAF   8   8   STA $30
02:DBB1   8   8   REP #$30
02:DBB3  16  16   JSR $DD5C         ; Choose an angle from integer positions and scale its index by four.
02:DBB6  16  16   LDA $06E10E,X     ; Signed 8.8 horizontal speed. The logical shifts lose the sign bits. $02:DD7D repairs them after both lookups.
02:DBBA  16  16   LSR A
02:DBBB  16  16   LSR A
02:DBBC  16  16   STA $0004
02:DBBF  16  16   LDA $06E110,X     ; Signed upward speed, also divided by four.
02:DBC3  16  16   LSR A
02:DBC4  16  16   LSR A
02:DBC5  16  16   STA $0006
02:DBC8  16  16   JSR $DD7D         ; Apply both displacements once.
02:DBCB  16  16   SEC               ; Request a post. The wrapper restores M8/X8 after this wide return.
02:DBCC  16  16   RTS
```

### 02:DBCD

A zero result on the second countdown ends movement.

```asm
; Source    M   X   Instruction       Interpretation
02:DBCD   8   8   DEC $30           ; No active-source test in this phase.
02:DBCF   8   8   BNE $02:DBD9
02:DBD1   8   8   LDA #$04          ; Shared with shake expiry. Select 04/00 and clear carry to skip the visibility request.
02:DBD3   8   8   STA $01
02:DBD5   8   8   STZ $02
02:DBD7   8   8   CLC
02:DBD8   8   8   RTS
```

### 02:DBD9

Choose the speed band by post-decrement value.

```asm
; Source    M   X   Instruction       Interpretation
02:DBD9   8   8   REP #$30
02:DBDB  16  16   JSR $DD5C         ; Read coordinates even if the source has been retired. Keep the index in Y too.
02:DBDE  16  16   TXY
02:DBDF  16  16   STZ $0008         ; Clear the fragment selector after the angle helper has finished using scratch.
02:DBE2  16  16   LDA $30
02:DBE4  16  16   AND #$00FF
02:DBE7  16  16   CMP #$0016        ; For counts 22..29 use the first vector table at full speed.
02:DBEA  16  16   BPL $02:DC18
02:DBEC  16  16   CMP #$000E        ; For 14..21 use the second table unscaled.
02:DBEF  16  16   BPL $02:DC03
02:DBF1  16  16   LDA $06E18E,X     ; For counts 1..13 double both signed components from $06:E18E.
02:DBF5  16  16   ASL A
02:DBF6  16  16   STA $0004
02:DBF9  16  16   LDA $06E190,X
02:DBFD  16  16   ASL A
02:DBFE  16  16   STA $0006
02:DC01  16  16   BRA $02:DC2E
```

### 02:DC03

Middle band.

```asm
; Source    M   X   Instruction       Interpretation
02:DC03  16  16   BNE $02:DC08      ; Only equality with 14 requests fragment index one.
02:DC05  16  16   INC $0008
02:DC08  16  16   LDA $06E18E,X     ; Unscaled second-table components.
02:DC0C  16  16   STA $0004
02:DC0F  16  16   LDA $06E190,X
02:DC13  16  16   STA $0006
02:DC16  16  16   BRA $02:DC2E
```

### 02:DC18

First fast band and the common advance.

```asm
; Source    M   X   Instruction       Interpretation
02:DC18  16  16   BNE $02:DC20      ; Only equality with 22 requests fragment index two.
02:DC1A  16  16   LDA #$0002
02:DC1D  16  16   STA $0008
02:DC20  16  16   LDA $06E10E,X     ; Use the same table as slow pull without the shift.
02:DC24  16  16   STA $0004
02:DC27  16  16   LDA $06E110,X
02:DC2B  16  16   STA $0006
02:DC2E  16  16   TYX
02:DC2F  16  16   JSR $DD7D         ; Move first. A successful fragment copies the new integer position.
02:DC32  16  16   LDA $0008         ; Scratch $0008 holds zero, one or two.
02:DC35  16  16   BEQ $02:DC3A
```

### 02:DC37

The two milestones share a request with the shake handler.

```asm
; Source    M   X   Instruction       Interpretation
02:DC37  16  16   JSR $DC4D         ; Try a fragment after motion at t38 and t46.
02:DC3A  16  16   SEP #$20          ; Also reached directly without a request. SEP normalizes M even when $02:DC4D already returned byte A.
02:DC3C   8  16   LDA $30
02:DC3E   8  16   AND #$01
02:DC40   8  16   BEQ $02:DC47      ; Use the remaining-count parity.
02:DC42   8  16   JSR $DEA7         ; Odd. Restore the attribute bits via the actor header or projectile path.
02:DC45   8  16   SEC
02:DC46   8  16   RTS
```

### 02:DC47

Even remaining counts clear attribute bits 1..3.

```asm
; Source    M   X   Instruction       Interpretation
02:DC47   8  16   LDA #$0E
02:DC49   8  16   TRB $11           ; Preserve unrelated bits. Return carry set to request the usual visibility call.
02:DC4B   8  16   SEC
02:DC4C   8  16   RTS
```

### 02:DD5C

Aim at the first weapon slot from the current integer body position.

```asm
; Source    M   X   Instruction       Interpretation
02:DD5C  16  16   LDA $10DD         ; M16/X16. Pass the field position in $0004/06 and the actor in $0000/02.
02:DD5F  16  16   STA $0004
02:DD62  16  16   LDA $10E0
02:DD65  16  16   STA $0006
02:DD68  16  16   LDA $05
02:DD6A  16  16   STA $0000
02:DD6D  16  16   LDA $08
02:DD6F  16  16   STA $0002
02:DD72  16  16   JSL $04D323       ; The 32-direction helper uses $06:B42C. Only the low five bits of its result matter.
02:DD76  16  16   AND #$001F
02:DD79  16  16   ASL A             ; Two signed words per angle. X is a byte displacement from 0 to 124.
02:DD7A  16  16   ASL A
02:DD7B  16  16   TAX
02:DD7C  16  16   RTS
```

### 02:DD7D

Correct a shifted sign and apply two independent 24-bit displacements.

```asm
; Source    M   X   Instruction       Interpretation
02:DD7D  16  16   PHP               ; Preserve width and flags around movement.
02:DD7E  16  16   REP #$20
02:DD80  16  16   LDA $0004
02:DD83  16  16   BIT #$E000        ; With the reviewed tables, bits 13..15 nonzero identify a negative component, including after two logical shifts.
02:DD86  16  16   BEQ $02:DD8E
02:DD88  16  16   ORA #$C000        ; Restore the high two bits to obtain arithmetic right shift, rounding negative fractions down.
02:DD8B  16  16   STA $0004
02:DD8E  16  16   LDA $0006
02:DD91  16  16   BIT #$E000        ; Repair the vertical component independently.
02:DD94  16  16   BEQ $02:DD9C
02:DD96  16  16   ORA #$C000
02:DD99  16  16   STA $0006
02:DD9C  16  16   CLC               ; X += dx. Add the low two bytes first.
02:DD9D  16  16   LDA $04
02:DD9F  16  16   ADC $0004
02:DDA2  16  16   STA $04
02:DDA4  16  16   SEP #$20
02:DDA6   8  16   LDA #$00
02:DDA8   8  16   BIT $0005         ; BIT preserves carry. Convert a negative high byte to a sign extension of $FF.
02:DDAB   8  16   BPL $02:DDAE
02:DDAD   8  16   DEC A
02:DDAE   8  16   ADC $06           ; Apply the retained carry to the high position byte.
02:DDB0   8  16   STA $06
02:DDB2   8  16   REP #$20
02:DDB4  16  16   SEC               ; Y -= dy. A positive vector moves upward.
02:DDB5  16  16   LDA $07
02:DDB7  16  16   SBC $0006
02:DDBA  16  16   STA $07
02:DDBC  16  16   SEP #$20
02:DDBE   8  16   STZ $0000         ; Use scratch zero or $FF for sign extension without losing the borrow.
02:DDC1   8  16   BIT $0007
02:DDC4   8  16   BPL $02:DDC9
02:DDC6   8  16   DEC $0000
02:DDC9   8  16   LDA $09
02:DDCB   8  16   SBC $0000         ; Propagate subtraction through the third byte. Both positions wrap modulo 2^24.
02:DDCE   8  16   STA $09
02:DDD0   8  16   PLP
```

### 02:DDD1

Return to the movement or fragment caller.

```asm
; Source    M   X   Instruction       Interpretation
02:DDD1  16  16   RTS               ; The observed displacement callers entered with M16/X16.
```

## Sources

- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-service-02df64.md`
- `docs/parity/native-code/x3/x3-actor-blady.md`
- `docs/parity/native-code/x3/x3-actor-tombort.md`
- `docs/parity/native-code/x3/x3-actor-wall-cancer.md`
- `docs/parity/native-code/x3/x3-actor-helit.md`
- `XSharp/Engine/Players/X3GravityReaction.cs`
- `XSharp/Engine/Entities/Enemies/EnemyGravityWell.cs`
- `XSharp/Engine/Players/X3GravityWellData.g.cs`
- `EnemyExtractor/PlayerWeaponExtractor.GravityWell.cs`
- `XSharp.Tests/GravityWellReceiverTests.cs`
- `docs/parity/native-code/x3/x3-actor-trapper.md`
- `XSharpShared/Engine/Enemies/Native/NativeAim32.cs`
- `XSharp/Engine/RNG.cs`

## Open questions

- Regression. test_x3_gravity_reactions checks all 32 sectors at each of four speeds, plus a wrapped diagonal from zero to $FFFF/$FFFF yielding displacement (−68,−67) in 1/256 pixels. An axial pull uses 96 at t1..30, 384 at t31..38, 512 at t39..46 and 1024 at t47..59. The t60 defeat has no additional displacement.
- Stage 03 control. Place the first Blady at its original (3184,2384) marker with the original foreground. Supply player (3088,2384), camera (3056,2272) and active field (3120,2360). Run the real delay. Passes 1..59 execute ordinary movement. At 60 the body at (3125,2391) enters capture. Clearing the source before pass 61 selects mode eight, leaving movement until pass 62 reaches (3124,2392). The route and activation inputs are supplied.
- XSharp. X3GravityReaction.Step uses the same four bands and integer direction selection. EnemyGravityWell calls the ordinary frame during the release visit. docs/parity/native-gravity-reactions compares that timing with a managed test receiver. The controlled late-loss case retains the stored coordinates. Subsequent reuse of the field slot requires separate measurement.
- This is the X3 USA weapon response. NativeAim32 shares the integer selector with X1, but the reaction and speed records are specific to this comparison.
