# X1 — Shotgun Ice sled breakup and deferred debris velocities

X1 USA v1.0, $83:A55B at headerless file offset $01A55B. Broken sleds request up to six records in the separate twelve-slot effect pool. Only the effect updates draw random speeds. Partial admission therefore retains the prefix of the requests but later draws follow the actual pool scan order. The ordinary projectile split in x1-pool-f6a5-0e uses a different pool.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor direct page | +$38 | 1 | Outstanding requests. Zero after a complete burst. | `83:A55D`, `83:A568`, `83:A579`, `83:A594` |
| Actor direct page | +$11 | 1 | Sled flags. Only bit six is toggled. | `83:A56F` |
| Actor direct page | +$05 | 2 | Sled integer X. | `83:A588` |
| Actor direct page | +$08 | 2 | Sled integer Y. | `83:A58D` |
| Effect D or X = $0C98 + 32*i | +$00 | 2 | Activity then primary offset. | `83:A565`, `87:8278` |
| Effect D or X = $0C98 + 32*i | +$05 | 2 | Integer X. | `83:A58A` |
| Effect D or X = $0C98 + 32*i | +$08 | 2 | Integer Y. | `83:A58F` |
| Effect D or X = $0C98 + 32*i | +$0A | 2 | ID two then subtype one or two. | `83:A576`, `83:A583`, `87:824B` |
| Effect D or X = $0C98 + 32*i | +$11 | 1 | Alternating facing and other inherited flags. | `83:A571`, `87:8281` |
| Effect D or X = $0C98 + 32*i | +$1A | 4 | Signed horizontal then upward-positive vertical velocity, both 8.8. | `87:8290`, `87:829D` |
| Effect D or X = $0C98 + 32*i | +$1E | 1 | Gravity applied on later visits. | `87:82A3` |
| Low WRAM | $0C25 | 1 | Charged ownership cleared on both retirements. | `83:A43C`, `83:A4FE` |
| Low WRAM | $0BDD | 1 | Player shot count. | `83:A43F`, `83:A501` |
| Low WRAM | $1F31 | 1 | Effect count. | `87:8254`, `87:82C4` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `83:A39F` | `A9 A3` | `83` | `83:A3A9` | `83:A39C` | Offset $00. Initialize. |
| `83:A3A1` | `29 A4` | `83` | `83:A429` | `83:A39C` | Offset $02. Active. |
| `83:A3A3` | `F5 A4` | `83` | `83:A4F5` | `83:A39C` | Offset $04. Break. |
| `83:A3A5` | `23 A4` | `83` | `83:A423` | `83:A39C` | Offset $06. Resume. |
| `83:A3A7` | `F1 A4` | `83` | `83:A4F1` | `83:A39C` | Offset $08. Extra request then break. |
| `80:F77B` | `89 F7` | `80` | `80:F789` | `80:D4A0` | Effect ID two. |
| `87:823B` | `41 82` | `87` | `87:8241` | `87:8238` | Offset $00. Initialize. |
| `87:823D` | `A9 82` | `87` | `87:82A9` | `87:8238` | Offset $02. Trail. |
| `87:823F` | `B8 82` | `87` | `87:82B8` | `87:8238` | Offset $04. Debris. |
| `83:A443` | `A3 83 82` | encoded | `82:83A3` | `83:A442` | Clear weapon. |
| `83:A4F2` | `1A A5 84` | encoded | `84:A51A` | `83:A4F1` | Attempt a separate small effect $09 with parameter one. |
| `83:A4F8` | `A2 88 80` | encoded | `80:88A2` | `83:A4F7` | Submit CPU command $4C before any debris allocation. |
| `83:A4FC` | `5B A5` | `83` | `83:A55B` | `83:A4FB` | Request six fragments. |
| `83:A505` | `A3 83 82` | encoded | `82:83A3` | `83:A504` | Return through the weapon release service. |
| `83:A560` | `ED 82 82` | encoded | `82:82ED` | `83:A55F` | First call with byte indexes, subsequent calls with word indexes. Both outcomes return M8/X16. |
| `80:D45D` | `96 D4` | `80` | `80:D496` | `80:D45C` | Dispatch on nonzero. |
| `80:F78A` | `36 82 87` | encoded | `87:8236` | `80:F789` | Enter trail or debris. |
| `87:8251` | `07 8F 84` | encoded | `84:8F07` | `87:8250` | Pose selection. |
| `87:827B` | `86 90 84` | encoded | `84:9086` | `87:827A` | First draw. |
| `87:8293` | `86 90 84` | encoded | `84:9086` | `87:8292` | Second draw at word width. |
| `87:82A6` | `B4 80 82` | encoded | `82:80B4` | `87:82A5` | Present without integrating yet. |
| `87:82B9` | `E8 81 82` | encoded | `82:81E8` | `87:82B8` | Apply gravity and integrate both axes. |
| `87:82BD` | `B4 80 82` | encoded | `82:80B4` | `87:82BC` | Test visibility at the new origin. |
| `87:82C8` | `98 83 82` | encoded | `82:8398` | `87:82C7` | Retire. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `86:BDD7` | `033DD7` | `87:824D` | 3 | 1 | 1 | 3 | Script choices for trail and both debris parameters. |
| `86:BDDA` | `033DDA` | `87:8287` | 8 | 2 | 2 | 16 | Horizontal magnitudes $0080 through $0400, in $0080 steps. |
| `86:BDEA` | `033DEA` | `87:829A` | 8 | 2 | 2 | 16 | Upward speeds $0200 through $0580, in $0080 steps. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 83:A391

Sled dispatch from x1-shotgun-ice. Weapon D, DBR $86, M8/X8 and binary arithmetic.

```asm
; Source    M   X   Instruction       Interpretation
83:A391   8   8   LDA $1F49
83:A394   8   8   BEQ $83:A39A      ; Any nonzero external break overrides the current routine.
83:A396   8   8   LDA #$04
83:A398   8   8   STA $01
83:A39A   8   8   LDX $01
83:A39C   8   8   JMP ($A39F,X)     ; Table indexed by byte offset.
```

### 83:A43C

Out-of-range route.

```asm
; Source    M   X   Instruction       Interpretation
83:A43C   8   8   STZ $0C25         ; Release ownership immediately without debris.
83:A43F   8   8   DEC $0BDD
83:A442   8   8   JML $8283A3       ; Clear weapon.
```

### 83:A4F1

Offset eight adds a request before joining offset four.

```asm
; Source    M   X   Instruction       Interpretation
83:A4F1   8   8   JSL $84A51A       ; Attempt a separate small effect $09 with parameter one.
83:A4F5   8   8   LDA #$4C
83:A4F7   8   8   JSL $8088A2       ; Submit CPU command $4C before any debris allocation.
83:A4FB   8   8   JSR $A55B         ; Request six fragments.
83:A4FE   8   8   STZ $0C25         ; Clear ownership even if none fit.
83:A501   8   8   DEC $0BDD         ; Decrement the shot byte with wrapping.
83:A504   8   8   JML $8283A3       ; Return through the weapon release service.
```

### 83:A55B

Producer.

```asm
; Source    M   X   Instruction       Interpretation
83:A55B   8   8   LDA #$06
83:A55D   8   8   STA $38           ; Start at six.
83:A55F   8   8   JSL $8282ED       ; First call with byte indexes, subsequent calls with word indexes. Both outcomes return M8/X16.
```

### 83:A563

Allocation result.

```asm
; Source    M   X   Instruction       Interpretation
83:A563   8  16   BNE $83:A598      ; A nonzero result exits immediately, leaving the unmet count in +$38.
83:A565   8  16   INC $0000,X       ; Activate an all-zero leading word by changing only the low byte.
83:A568   8  16   LDA $38
83:A56A   8  16   ROR A
83:A56B   8  16   ROR A
83:A56C   8  16   ROR A             ; After three rotates the original bit zero is in bit six, independent of incoming C.
83:A56D   8  16   AND #$40
83:A56F   8  16   EOR $11           ; Toggle facing on counts five, three and one. Preserve all other flag bits.
83:A571   8  16   STA $0011,X
83:A574   8  16   LDA #$02
83:A576   8  16   STA $000A,X       ; ID two in the $0C98 pool.
83:A579   8  16   LDA $38
83:A57B   8  16   CMP #$03
83:A57D   8  16   LDA #$01          ; LDA preserves the comparison carry.
83:A57F   8  16   BCS $83:A583
83:A581   8  16   LDA #$02
83:A583   8  16   STA $000B,X       ; Counts six through three produce subtype one. Two and one produce subtype two.
83:A586   8  16   REP #$20
83:A588  16  16   LDA $05
83:A58A  16  16   STA $0005,X       ; Write integer X and preserve the slot fraction.
83:A58D  16  16   LDA $08
83:A58F  16  16   STA $0008,X       ; Do the same for Y.
83:A592  16  16   SEP #$20
83:A594   8  16   DEC $38
83:A596   8  16   BNE $83:A55F      ; Only successful allocations decrement the counter.
83:A598   8  16   SEP #$30          ; Normalize both widths, preserving Z. Z set for six successes and clear for an early miss.
83:A59A   8   8   RTS               ; D and DBR unchanged. A and X are scratch.
```

### 82:82ED

Allocator from x1-pool-f6a5-02.

```asm
; Source    M   X   Instruction       Interpretation
82:82ED   8   8   REP #$30
82:82EF  16  16   LDX #$0C98        ; Start at $0C98.
82:82F2  16  16   LDA $0000,X
82:82F5  16  16   BEQ $82:833B      ; Both leading bytes must be zero.
82:82F7  16  16   TXA
82:82F8  16  16   CLC
82:82F9  16  16   ADC #$0020        ; Stride 32.
82:82FC  16  16   TAX
82:82FD  16  16   CPX #$0E18        ; Exclusive bound $0E18.
82:8300  16  16   BCC $82:82F2
82:8302  16  16   SEP #$20
82:8304   8  16   LDA #$01          ; Exhaustion returns one.
82:8306   8  16   RTL
```

### 82:833B

Free slot.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Set M and Z together with X still wide.
82:833D   8  16   RTL
```

### 80:D452

Ordinary effect pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D452  16   8   LDA #$0C98
80:D455  16   8   TCD               ; D follows the ascending slot address.
80:D456  16   8   SEP #$30
80:D458   8   8   LDA $00           ; Test only the low activity byte.
80:D45A   8   8   BEQ $80:D45F
80:D45C   8   8   JSR $D496         ; Dispatch on nonzero.
80:D45F   8   8   REP #$21
80:D461  16   8   TDC
80:D462  16   8   ADC #$0020
80:D465  16   8   CMP #$0E18
80:D468  16   8   BCC $80:D455      ; Twelve records.
80:D46A  16   8   SEP #$30
80:D46C   8   8   RTS
```

### 80:D496

Effect relay.

```asm
; Source    M   X   Instruction       Interpretation
80:D496   8   8   SEP #$20
80:D498   8   8   LDA #$80
80:D49A   8   8   TRB $0E           ; Clear visibility high bit.
80:D49C   8   8   LDA $0A
80:D49E   8   8   ASL A             ; Double the ID.
80:D49F   8   8   TAX
80:D4A0   8   8   JMP ($F777,X)     ; ID two selects $80:F789.
```

### 80:F789

ID two.

```asm
; Source    M   X   Instruction       Interpretation
80:F789   8   8   JSL $878236       ; Enter trail or debris.
80:F78D   8   8   RTS
```

### 87:8236

Consumer in x1-pool-f6a5-0e.

```asm
; Source    M   X   Instruction       Interpretation
87:8236   8   8   LDX $01
87:8238   8   8   JMP ($823B,X)     ; Index by primary offset.
```

### 87:8241

Debris initialization.

```asm
; Source    M   X   Instruction       Interpretation
87:8241   8   8   STZ $12
87:8243   8   8   LDA #$02
87:8245   8   8   STA $18
87:8247   8   8   LDA #$44
87:8249   8   8   STA $16           ; Script group $44.
87:824B   8   8   LDX $0B
87:824D   8   8   LDA $BDD7,X       ; Parameters one and two choose selectors two and four.
87:8250   8   8   JSL $848F07
87:8254   8   8   INC $1F31         ; Increment the effect counter at initialization.
87:8257   8   8   LDA $0B
87:8259   8   8   BNE $87:8276      ; Both nonzero subtypes skip the timed trail path.
```

### 87:8276

Both random draws belong to the consumer.

```asm
; Source    M   X   Instruction       Interpretation
87:8276   8   8   LDA #$04
87:8278   8   8   STA $01           ; Choose offset four.
87:827A   8   8   JSL $849086       ; First draw.
87:827E   8   8   AND #$0E
87:8280   8   8   TAX
87:8281   8   8   LDA $11
87:8283   8   8   ASL A
87:8284   8   8   ASL A             ; Carry receives bit six of the flags.
87:8285   8   8   REP #$20
87:8287  16   8   LDA $BDDA,X       ; One of eight positive horizontal magnitudes.
87:828A  16   8   BCS $87:8290      ; Keep positive for right-facing, negate for left.
87:828C  16   8   EOR #$FFFF
87:828F  16   8   INC A
87:8290  16   8   STA $1A
87:8292  16   8   JSL $849086       ; Second draw at word width.
87:8296  16   8   AND #$000E
87:8299  16   8   TAX
87:829A  16   8   LDA $BDEA,X       ; One of eight upward speeds.
87:829D  16   8   STA $1C
87:829F  16   8   SEP #$20
87:82A1   8   8   LDA #$30
87:82A3   8   8   STA $1E           ; Gravity $30.
87:82A5   8   8   JML $8280B4       ; Present without integrating yet.
```

### 87:82B8

Following debris visits.

```asm
; Source    M   X   Instruction       Interpretation
87:82B8   8   8   JSL $8281E8       ; Apply gravity and integrate both axes.
87:82BC   8   8   JSL $8280B4       ; Test visibility at the new origin.
87:82C0   8   8   LDA $0E
87:82C2   8   8   BNE $87:82CB
87:82C4   8   8   DEC $1F31         ; If outside decrement the effect count.
87:82C7   8   8   JML $828398       ; Retire.
```

### 87:82CB

Visible.

```asm
; Source    M   X   Instruction       Interpretation
87:82CB   8   8   RTL               ; Remain active.
```

## Sources

- `docs/parity/native-code/x1/x1-shotgun-ice.md`
- `docs/parity/native-code/x1/x1-pool-f6a5-0e.md`
- `docs/parity/native-code/x1/x1-pool-f6a5-02.md`
- `docs/parity/native-code/x1/x1-shared-8088a2.md`
- `XSharp/Engine/NativeShotgunIce.cs`
- `XSharp/Engine/Entities/Weapons/X1ShotgunIceWeapon.cs`
- `XSharp/Engine/Players/X1ShotgunIceParticle.cs`
- `XSharp/Engine/Entities/Effects/X1ShotgunIceEffect.cs`
- `XSharp.Tests/ShotgunIceTests.cs`
- `tools/parity/test_x1_bank03.py`

## Open questions

- Regression case. Seed five sparse leading words to zero and retain both fraction bytes. Expect the four subtype-one records and one subtype-two record. The sixth request fails with +$38 still one. There are no draws before the ordinary effect pass. Supply two independent draws for each newly admitted effect during its own initialization.
- X1ShotgunIceParticle.BeginDebris matches direction alternation, subtype order and speed masks. NativeShotgunIce.SpawnIceParticle makes the 12-slot limit conditional on UseOriginalObjectSlots. The managed weapon loop continues calling the void helper for all requested fragments. The native loop stops on the first allocation miss. Compare actual reservations and RNG order when other effects occupy the intervening slots.
- Only phase and command metadata are recorded. The ordinary slot pass is distinct from the restricted pass. Check the first eligible update and retained fractional bytes in a live crowded scene. The other games use separate weapon tables.
