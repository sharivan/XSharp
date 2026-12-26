# X2 — Hanged Reploid gravity uses the raw field parameter

Entry `$01:C2F6` at file offset `$00C2F6` in the unheadered image. The active ID $11 caller at $01:BE25 updates +$1E before its movement dispatch. Assume D on the actor, DBR=$06 and binary arithmetic. The helper forces byte registers and widens A only for unsigned world-X comparisons. It initializes downward acceleration to 64 and substitutes 64, 32 or 128 according to $1F53 only inside a half-open interval. The interval uses $1F54 directly as a byte displacement. The field owner stores the raw parameter there, although the separate player predicate multiplies that parameter by nine. No actor Y or player coordinate participates in this helper.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| ID $11 actor | +$05 | 2 | Current integer X. Placement X is only an initial value. | `01:C2FE` |
| ID $11 actor | +$1E | 1 | Vertical magnitude in units of 1/256 pixel per update squared. | `01:C2FA`, `01:C315`, `01:BF96` |
| ID $11 actor | +$2B | 1 | Bit two suppresses the airborne step. | `01:BF90`, `01:BF92` |
| Field owner | +$0B | 1 | Raw parameter zero through three in the stage-one placement stream. | `29:D003`, `29:D00C` |
| Low WRAM | $1F54 | 1 | Raw owner parameter reused as an unscaled displacement into two word operands. | `29:D005`, `01:C300` |
| Low WRAM | $1F53 | 1 | Global field mode, sampled only after both comparisons pass. | `29:D0AD`, `01:C30F` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `01:BE26` | `F6 C2` | `01` | `01:C2F6` | `01:BE25` | Select the vertical magnitude for this call. |
| `29:D0B6` | `98 D2` | `29` | `29:D298` | `29:D0B5` | Evaluate the player X with the full row stride. |
| `01:BF8D` | `5E CD 08` | encoded | `08:CD5E` | `01:BF8C` | Refresh the contact flags. |
| `01:BF97` | `8D D9 00` | encoded | `00:D98D` | `01:BF96` | Use +$1E to reduce the signed upward speed and integrate position. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:E9DA` | `0369DA` | `01:C303` | 4 | 1 | 2 | 5 | Four overlapping left-edge words, including unaligned parameters one and three. |
| `06:E9DC` | `0369DC` | `01:C308` | 4 | 1 | 2 | 5 | Four overlapping right-edge words, likewise with a one-byte stride. |
| `06:C31D` | `03431D` | `01:C312` | 3 | 1 | 1 | 3 | Acceleration magnitudes for neutral, upward and downward field modes. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 01:BE21

Already reviewed active actor preamble.

```asm
; Source    M   X   Instruction       Interpretation
01:BE21   8   8   LDA $34           ; Merge the saved attribute before updating acceleration.
01:BE23   8   8   TSB $11
01:BE25   8   8   JSR $C2F6         ; Select the vertical magnitude for this call.
01:BE28   8   8   LDX $02           ; The child action replaces X immediately after return.
01:BE2A   8   8   JSR ($BE45,X)     ; Use the actor action as an even program-bank table offset.
```

### 01:C2F6

Unsigned test and three-way magnitude lookup.

```asm
; Source    M   X   Instruction       Interpretation
01:C2F6   8   8   SEP #$30          ; Normalize both register widths.
01:C2F8   8   8   LDA #$40
01:C2FA   8   8   STA $1E           ; Write 64 before checking either bound.
01:C2FC   8   8   REP #$20
01:C2FE  16   8   LDA $05           ; Load the integer actor X as a word.
01:C300  16   8   LDX $1F54         ; X remains a byte despite word A. Use the raw owner parameter.
01:C303  16   8   CMP $E9DA,X
01:C306  16   8   BCC $01:C317      ; C clear rejects below the left edge.
01:C308  16   8   CMP $E9DC,X
01:C30B  16   8   BCS $01:C317      ; C set rejects equality with the right edge and greater coordinates.
01:C30D  16   8   SEP #$20
01:C30F   8   8   LDX $1F53         ; Switch to the global mode only inside the interval.
01:C312   8   8   LDA $C31D,X       ; Select the magnitude from the data bank. N and Z now describe this byte.
01:C315   8   8   STA $1E           ; Overwrite only the vertical acceleration byte.
01:C317   8   8   SEP #$20
01:C319   8   8   RTS               ; Return M8/X8 with Y untouched. Outside, flags describe the rejecting word CMP. Inside, C is clear.
```

### 29:D003

Field owner retains the unscaled parameter before its own dispatch.

```asm
; Source    M   X   Instruction       Interpretation
29:D003   8   8   LDA $0B
29:D005   8   8   STA $1F54         ; Save +$0B before multiplying by nine.
29:D008   8   8   ASL A
29:D009   8   8   ASL A
29:D00A   8   8   ASL A
29:D00B   8   8   CLC
29:D00C   8   8   ADC $0B           ; Only the subsequent lookup uses the nine-byte stride.
29:D00E   8   8   TAX
29:D00F   8   8   LDA $E9D9,X
29:D012   8   8   STA $02           ; Install the field pattern as a byte offset.
29:D014   8   8   STZ $03
29:D016   8   8   LDA #$02
29:D018   8   8   STA $01
29:D01A   8   8   RTL               ; Return after promoting the owner to its active state.
```

### 29:D0AB

The upward owner publishes the global mode first.

```asm
; Source    M   X   Instruction       Interpretation
29:D0AB   8   8   LDA #$01
29:D0AD   8   8   STA $1F53         ; Set mode one before the separate player test.
29:D0B0   8   8   LDA #$20
29:D0B2   8   8   STA $0000         ; Prepare the player magnitude of 32 in absolute scratch.
29:D0B5   8   8   JSR $D298         ; Evaluate the player X with the full row stride.
```

### 01:BF8C

Airborne continuation exercising the selected magnitude.

```asm
; Source    M   X   Instruction       Interpretation
01:BF8C   8   8   JSL $08CD5E       ; Refresh the contact flags.
01:BF90   8   8   LDA $2B
01:BF92   8   8   BIT #$04
01:BF94   8   8   BNE $01:BF9B      ; A floor flag skips the free movement here.
01:BF96   8   8   JSL $00D98D       ; Use +$1E to reduce the signed upward speed and integrate position.
01:BF9A   8   8   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-actor-hanged-reploid.md`
- `docs/parity/native-code/x2/x2-actor-pararoid-s38.md`
- `docs/parity/native-code/x2/x2-actor-pararoid-v1.md`
- `docs/parity/native-placements/x2.md`
- `XSharp.Enemies.X2/Enemies/Functional/HangedReploid.cs`
- `XSharp.Enemies.X2/Enemies/Functional/HangedReploidMotion.cs`
- `XSharp/Engine/Entities/Logical/MagneticField.cs`
- `tools/parity/test_x2_banks01_03.py`

## Open questions

- HangedReploid calls motion.Advance with the collision and shot hooks and omits the gravity argument. HangedReploidMotion.Advance defaults to 64. MagneticField assigns player.FieldGravity. In a bounded native call with owner parameter zero, global mode one, actor X=1696 and player X=1728, the actor receives 32 while the player receives 64. The next airborne step from rest subtracts 32 from upward speed.
- The four raw intervals in parameter order are [928,1728), [$C003,$1806), [1728,792) and [$1806,$C003). The middle two are empty. Test both edges of every pair for all three known global modes, including word wrap neighbors. Seven of fifteen stage-one ID $11 placement X values pass the first window, at source indices 13, 14, 17, 18, 37, 40 and 41. No placement passes the other three.
- The placement intersection is a spatial screen only. Field assignment order, camera activity, release timing and actor movement may alter the observed modes. The movement probe supplies a no-contact terrain response. Capture the concurrent field and actor states before inferring a visible divergence. No range guard exists here for other mode bytes.
