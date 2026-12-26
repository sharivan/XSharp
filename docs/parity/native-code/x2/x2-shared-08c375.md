# X2 — Wall kick and death requests for type-one effect $10

Entry `$08:C375` at file offset `$044375` in the unheadered image. The wall-kick JSR at $08:9AC1 and death JSR at $08:A671 reach separate constructors. The latter starts at $08:C3C9, file $0443C9. Both enter with D=$09D8, DBR=$06 and byte registers. The long allocator $00:DA97 scans 40 records from $1818 in $20-byte strides. A zero status word returns Z=1 and a word X pointing to the slot, with A eight bits. Failure returns A.low=1 and Z=0. The wall route increments the low status byte to one, selects $10/$0E, applies signed offsets and replaces attribute bits one through three with $04. The death route decrements that byte to $FF, selects $10/$11 and copies attributes and both integer coordinates directly. Neither touches the fractional bytes. Both return short with M8/X8, discarding the high index halves.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player at $09D8 | +$4F | 1 | Saved side copied into +$69 on entry. | `08:9AA7`, `08:9AA9` |
| Player at $09D8 | +$68 | 2 | Word BIT supplies direction from high byte bit six. | `08:C396` |
| Player at $09D8 | +$81 | 1 | Retained wall probe number. | `08:C3A2`, `08:C3A4`, `08:C3A8` |
| Type-one slot at X | +$00 | 1 | Low status one for kick, $FF for death. | `08:C37B`, `08:C3CF` |
| Type-one slot at X | +$05 | 2 | Integer X with or without side correction. | `08:C39F`, `08:C3E4` |
| Type-one slot at X | +$08 | 2 | Integer Y with or without height correction. | `08:C3B9`, `08:C3E9` |
| Type-one slot at X | +$0A | 2 | Type $10 and respective subtypes $0E and $11. | `08:C380`, `08:C385`, `08:C3D4`, `08:C3D8` |
| Type-one slot at X | +$11 | 1 | Filtered or direct attributes. | `08:C38E`, `08:C3DD` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `08:9AC2` | `75 C3` | `08` | `08:C375` | `08:9AC1` | Attempt the kick effect once. |
| `08:A672` | `C9 C3` | `08` | `08:C3C9` | `08:A671` | Attempt the death effect before $08:B97C. |
| `08:C376` | `97 DA 00` | encoded | `00:DA97` | `08:C375` | Return X16 and M8, Z set only when a record was found. |
| `08:C3CA` | `97 DA 00` | encoded | `00:DA97` | `08:C3C9` | Use the same word-status scan as the kick. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:AF85` | `032F85` | `08:C3A8` | 3 | 1 | 2 | 4 | Overlapping word reads. Low bytes 18, 0 and -16 give the kick height. The last high byte belongs to the charge selector table. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 08:9AA7

Kick entry immediately before animation selection.

```asm
; Source    M   X   Instruction       Interpretation
08:9AA7   8   8   LDA $4F
08:9AA9   8   8   STA $69           ; Copy the retained wall direction to +$69.
08:9AAB   8   8   LDA $36
08:9AAD   8   8   BIT #$80          ; An independent input bit can seed +$56.
08:9AAF   8   8   BEQ $08:9AB5
08:9AB1   8   8   LDA #$10
08:9AB3   8   8   STA $56
08:9AB5   8   8   STZ $79           ; Clear the two movement bytes.
08:9AB7   8   8   STZ $7A
08:9AB9   8   8   LDA $11
08:9ABB   8   8   AND #$3F
08:9ABD   8   8   ORA $69           ; Combine the low six attribute bits with direction.
08:9ABF   8   8   STA $11
08:9AC1   8   8   JSR $C375         ; Attempt the kick effect once.
```

### 08:A671

Death setup before the sequence reset.

```asm
; Source    M   X   Instruction       Interpretation
08:A671   8   8   JSR $C3C9         ; Attempt the death effect before $08:B97C.
```

### 08:C375

Wall effect allocator.

```asm
; Source    M   X   Instruction       Interpretation
08:C375   8   8   JSL $00DA97       ; Return X16 and M8, Z set only when a record was found.
```

### 08:C379

Successful kick record.

```asm
; Source    M   X   Instruction       Interpretation
08:C379   8  16   BNE $08:C3BC      ; On exhaustion skip all writes.
08:C37B   8  16   INC $0000,X       ; Zero becomes status one.
08:C37E   8  16   LDA #$10
08:C380   8  16   STA $000A,X       ; Type $10.
08:C383   8  16   LDA #$0E
08:C385   8  16   STA $000B,X       ; Subtype $0E.
08:C388   8  16   LDA $11
08:C38A   8  16   AND #$F1          ; Clear attribute bits one to three.
08:C38C   8  16   ORA #$04          ; Select bit two while retaining orientation.
08:C38E   8  16   STA $0011,X
```

### 08:C391

Whole-pixel origin construction.

```asm
; Source    M   X   Instruction       Interpretation
08:C391   8  16   REP #$21          ; Word A and clear carry.
08:C393  16  16   LDA #$FFF2        ; Start at minus fourteen pixels.
08:C396  16  16   BIT $68           ; V comes from bit six of +$69.
08:C398  16  16   BVC $08:C39D
08:C39A  16  16   LDA #$000E        ; Use plus fourteen for a right-side wall.
08:C39D  16  16   ADC $05           ; Add to current integer X with wrap.
08:C39F  16  16   STA $0005,X
08:C3A2  16  16   LDA $81
08:C3A4  16  16   AND #$00FF        ; Discard the adjacent byte of the saved probe index.
08:C3A7  16  16   TAY
08:C3A8  16  16   LDA $AF85,Y       ; Word read at $06:AF85 plus 0, 1 or 2.
08:C3AB  16  16   AND #$00FF        ; The last word includes $AF88, then discards that high byte.
08:C3AE  16  16   BIT #$0080
08:C3B1  16  16   BEQ $08:C3B6
08:C3B3  16  16   ORA #$FF00        ; Sign-extend the negative displacement.
08:C3B6  16  16   CLC
08:C3B7  16  16   ADC $08           ; Apply the retained height to the current integer Y.
08:C3B9  16  16   STA $0008,X
```

### 08:C3BC

Kick return. Failure reaches SEP with M8, success with M16. The instruction size is fixed.

```asm
; Source    M   X   Instruction       Interpretation
08:C3BC  16  16   SEP #$30          ; Truncate X and Y then return.
08:C3BE   8   8   RTS
```

### 08:C3C9

Death effect allocator.

```asm
; Source    M   X   Instruction       Interpretation
08:C3C9   8   8   JSL $00DA97       ; Use the same word-status scan as the kick.
```

### 08:C3CD

Death record initialization.

```asm
; Source    M   X   Instruction       Interpretation
08:C3CD   8  16   BNE $08:C3EC      ; On failure go straight to SEP.
08:C3CF   8  16   DEC $0000,X       ; Decrement the low status byte from zero to $FF.
08:C3D2   8  16   LDA #$10
08:C3D4   8  16   STA $000A,X       ; Type $10.
08:C3D7   8  16   INC A             ; Increment A to form subtype $11.
08:C3D8   8  16   STA $000B,X
08:C3DB   8  16   LDA $11
08:C3DD   8  16   STA $0011,X       ; Copy the entire attribute byte.
08:C3E0   8  16   REP #$20
08:C3E2  16  16   LDA $05
08:C3E4  16  16   STA $0005,X       ; Copy integer X.
08:C3E7  16  16   LDA $08
08:C3E9  16  16   STA $0008,X       ; Copy integer Y.
```

### 08:C3EC

Death return. Failure reaches SEP with M8 and success with M16.

```asm
; Source    M   X   Instruction       Interpretation
08:C3EC  16  16   SEP #$30          ; Force byte registers.
08:C3EE   8   8   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-wall-contact.md`
- `docs/parity/native-code/x2/x2-service-08b97c.md`
- `docs/parity/native-code/x2/x2-pool-f653-0e.md`
- `docs/parity/native-code/x1/x1-shared-819e0e.md`
- `tools/parity/test_x1_control_transfers.py`
- `XSharp.Gameplay.X2/X2WallKickDustControl.cs`
- `XSharp.Tests/X2WallKickDustTests.cs`
- `XSharp.Tests/Fixtures/X2/wall-kick-dust-gap.json`
- `XSharp/Engine/BaseEngine.cs`
- `tools/parity/test_x2_bank08_player.py`
- `docs/parity/native-code/x2/x2-actor-crash-roader.md`
- `tools/parity/test_x3_banks03_04.py`

## Open questions

- Run $08:D673 and $08:BA47 on all 24 wall-kick fixture sample sets, then enter $08:9AA7 at the current player position. The chosen sample, facing and integer effect coordinates agree. The two retained fractions are verified with independent sentinels. In reserve tests a status word of $0100 blocks allocation, the final free record $1CF8 succeeds, and exhaustion leaves all 40 records intact.
- X2WallKickDustControl separates pending side and height from the later integer origin. Its ordinary offsets agree with the captures. The constructor adds as 16-bit words. With X=5 and Y=1 and the left high-wall offsets the native result is $FFF7,$FFF1, while direct managed integer arithmetic gives negative coordinates before any host normalization. Test the resulting culling and slot reuse near the world origin.
- The death constructor shares its store pattern with X1 $81:9E0E and X3 $04:B66B. In test_x2_effect_10_retires_on_second_dispatch, X and Y are 128 and $1818 is free. Both $00:D008 and $00:D02D first admit status $FF. Initialization via $03:EAC3 reads row $06:E833 and sets +$14=$E7F7, +$16=$32, +$0F=$80, +$13=16 and +$17=$8C. On the second visit $03:EB28 sees the negative marker and $03:EB2C releases via $00:DB5C with duration 16 still intact. Neither visit calls $00:D859. BaseEngine.StartDyingEffect controls the later fade. Verify the actual dispatch order relative to that fade before inferring visible timing.
