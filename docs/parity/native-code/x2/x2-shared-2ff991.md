# X2 — Stage 05/7 role two uses three position requests before one spatial request

Entry `$2F:F991` at file offset `$17F991` in the unheadered image. The expanding-window caller at $00:A2DC requests type $6B role two. With D on its record, DBR=$06, M8/X8 and binary arithmetic, $2F:F887 indexes by +$0B and dispatches to this secondary table. Initialization sets Y to camera Y plus 128, level zero, a 35-visit level timer and a one-visit burst timer. Active visits first test $1F54, then advance levels before decrementing the burst timer. At each expiry the actor attempts three type-two effects and sends one spatial request using the last source X. The active handler returns long via $15:F9D3 or a local RTL with M8/X8. A negative scene signal selects retirement before either timer is touched. The next dispatch clears the slot through $2F:F98D.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type $6B | +$01 | 1 | Outer state zero, two or four. | `2F:F991`, `2F:F9B5`, `2F:F9E1` |
| Type $6B | +$02 | 1 | Level update selector. Offset two calls a bare RTS. | `2F:F9B7`, `2F:F9BF`, `2F:F9FA` |
| Type $6B | +$05 | 2 | Source X recomputed from camera left on each effect request. | `2F:FDD8`, `2F:F9DB` |
| Type $6B | +$08 | 2 | Source Y retained from initialization. | `2F:F9AF`, `2F:FDF1` |
| Type $6B | +$0B | 1 | Role two, a byte offset into the shared table. | `2F:F887` |
| Type $6B | +$33 | 1 | Level timer. Its last reload remains 25. | `2F:F9A0`, `2F:F9E8`, `2F:F9EE` |
| Type $6B | +$35 | 1 | Level zero through twelve. | `2F:F99C`, `2F:F9C8`, `2F:F9F0`, `2F:F9F2`, `2F:FDCA` |
| Type $6B | +$37 | 1 | Countdown to a burst of three effects. | `2F:F9A4`, `2F:F9C4`, `2F:F9CD` |
| Low WRAM | $1E5D | 2 | Camera left reloaded for each request. | `2F:FDD5` |
| Low WRAM | $1E60 | 2 | Camera top when the actor initializes. | `2F:F9A8` |
| Low WRAM | $1F54 | 1 | Bit seven selects release on the next visit. | `2F:F9BA`, `2F:F9BD` |
| Low WRAM | $0000 | 8 | Four little-endian words in order X bias, Y bias, X mask and Y mask. Overwritten by the callee. | `2F:FDDA`, `2F:FDE0`, `2F:FDE6`, `2F:FDEC` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `2F:F88E` | `91 F9` | `2F` | `2F:F991` | `2F:F889` | Role two. |
| `2F:F996` | `9C F9` | `2F` | `2F:F99C` | `2F:F993` | Role-two state 0. |
| `2F:F998` | `BA F9` | `2F` | `2F:F9BA` | `2F:F993` | Role-two state 2. |
| `2F:F99A` | `8D F9` | `2F` | `2F:F98D` | `2F:F993` | Role-two state 4. |
| `2F:F9E4` | `E8 F9` | `2F` | `2F:F9E8` | `2F:F9C1` | Level update offset 0. |
| `2F:F9E6` | `FC F9` | `2F` | `2F:F9FC` | `2F:F9C1` | Level update offset 2. |
| `00:A2DF` | `C6 A6` | `00` | `00:A6C6` | `00:A2DE` | Attempt the first of the three large-actor requests. |
| `2F:F9D0` | `CA FD 2F` | encoded | `2F:FDCA` | `2F:F9CF` | First pair of draws. |
| `2F:F9D4` | `CA FD 2F` | encoded | `2F:FDCA` | `2F:F9D3` | Second pair of draws. |
| `2F:F9D8` | `CA FD 2F` | encoded | `2F:FDCA` | `2F:F9D7` | Third pair of draws. |
| `2F:F9DC` | `D3 F9 15` | encoded | `15:F9D3` | `2F:F9DB` | Seventh draw selects the request after all three allocation attempts. |
| `2F:FDF2` | `E3 F9 15` | encoded | `15:F9E3` | `2F:FDF1` | Two draws precede the attempt to allocate a type-two effect. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:DCCE` | `035CCE` | `2F:F9CA` | 13 | 1 | 1 | 13 | Burst interval per level. |
| `06:DCDB` | `035CDB` | `2F:FDD1`, `2F:FDE3` | 13 | 4 | 2 + 2 | 52 | Camera-relative source X and horizontal mask for each of thirteen levels. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:A2DC

Role request within the expanding-window caller.

```asm
; Source    M   X   Instruction       Interpretation
00:A2DC   8   8   LDA #$02          ; Pass role two.
00:A2DE   8   8   JSR $A6C6         ; Attempt the first of the three large-actor requests.
```

### 2F:F887

Shared type $6B entry.

```asm
; Source    M   X   Instruction       Interpretation
2F:F887   8   8   LDX $0B           ; Byte offset +$0B.
2F:F889   8   8   JMP ($F88C,X)     ; Role two selects the second word.
```

### 2F:F991

Role-two phase dispatch.

```asm
; Source    M   X   Instruction       Interpretation
2F:F991   8   8   LDX $01           ; Read the byte offset at +$01.
2F:F993   8   8   JMP ($F996,X)     ; Select initialization, active work or release.
```

### 2F:F99C

Initialize the two independent timers.

```asm
; Source    M   X   Instruction       Interpretation
2F:F99C   8   8   STZ $35           ; Start at level zero.
2F:F99E   8   8   LDA #$23
2F:F9A0   8   8   STA $33           ; First level lasts 35 visits.
2F:F9A2   8   8   LDA #$01
2F:F9A4   8   8   STA $37           ; First active visit is due.
2F:F9A6   8   8   REP #$20
2F:F9A8  16   8   LDA $1E60         ; Use the current camera top.
2F:F9AB  16   8   CLC
2F:F9AC  16   8   ADC #$0080        ; Wrap the sum at 16 bits.
2F:F9AF  16   8   STA $08           ; Keep this Y for subsequent bursts.
2F:F9B1  16   8   SEP #$20
2F:F9B3   8   8   LDA #$02
2F:F9B5   8   8   STA $01           ; Select the active phase.
2F:F9B7   8   8   STZ $02           ; Enable level progression.
2F:F9B9   8   8   RTL
```

### 2F:F9BA

Advance level before sampling the burst period.

```asm
; Source    M   X   Instruction       Interpretation
2F:F9BA   8   8   LDA $1F54
2F:F9BD   8   8   BMI $2F:F9DF      ; A negative exit flag preempts the entire visit.
2F:F9BF   8   8   LDX $02
2F:F9C1   8   8   JSR ($F9E4,X)     ; Update the level unless +$02 selects the empty return.
2F:F9C4   8   8   DEC $37           ; Decrement the independent activation counter.
2F:F9C6   8   8   BNE $2F:F9E3      ; Return while nonzero.
2F:F9C8   8   8   LDX $35
2F:F9CA   8   8   LDA $DCCE,X       ; Read a one-byte period for the current level.
2F:F9CD   8   8   STA $37           ; Reload before the allocations.
2F:F9CF   8   8   JSL $2FFDCA       ; First pair of draws.
2F:F9D3   8   8   JSL $2FFDCA       ; Second pair of draws.
2F:F9D7   8   8   JSL $2FFDCA       ; Third pair of draws.
2F:F9DB   8   8   JML $15F9D3       ; Seventh draw selects the request after all three allocation attempts.
```

### 2F:F9DF

Select release or use the common local return.

```asm
; Source    M   X   Instruction       Interpretation
2F:F9DF   8   8   LDA #$04
2F:F9E1   8   8   STA $01           ; Change +$01 to four for the next actor visit.
2F:F9E3   8   8   RTL               ; Return without drawing.
```

### 2F:F9E8

Level subroutine and final no-op entry.

```asm
; Source    M   X   Instruction       Interpretation
2F:F9E8   8   8   DEC $33           ; The initial timer is 35.
2F:F9EA   8   8   BNE $2F:F9FC
2F:F9EC   8   8   LDA #$19
2F:F9EE   8   8   STA $33           ; Following intervals are 25.
2F:F9F0   8   8   INC $35           ; Increment the level once.
2F:F9F2   8   8   LDA $35
2F:F9F4   8   8   CMP #$0C          ; Twelve is the final level.
2F:F9F6   8   8   BNE $2F:F9FC
2F:F9F8   8   8   LDA #$02
2F:F9FA   8   8   STA $02           ; Select the bare RTS thereafter.
2F:F9FC   8   8   RTS               ; Shared short return to $2F:F9C4.
```

### 2F:FDCA

Build the displacement and mask scratch words for one effect.

```asm
; Source    M   X   Instruction       Interpretation
2F:FDCA   8   8   LDA $35
2F:FDCC   8   8   ASL A
2F:FDCD   8   8   ASL A
2F:FDCE   8   8   TAX               ; Four bytes per level.
2F:FDCF   8   8   REP #$20
2F:FDD1  16   8   LDA $DCDB,X       ; Read a positive X offset.
2F:FDD4  16   8   CLC
2F:FDD5  16   8   ADC $1E5D         ; Add the current camera left.
2F:FDD8  16   8   STA $05           ; Update the source X itself. The later spatial request uses it too.
2F:FDDA  16   8   STZ $0000         ; X bias zero.
2F:FDDD  16   8   LDA #$FFE9
2F:FDE0  16   8   STA $0002         ; Y bias minus 23.
2F:FDE3  16   8   LDA $DCDD,X       ; Read the level-dependent mask for X.
2F:FDE6  16   8   STA $0004
2F:FDE9  16   8   LDA #$002F
2F:FDEC  16   8   STA $0006         ; Y mask $002F at every level.
2F:FDEF  16   8   SEP #$20
2F:FDF1   8   8   JML $15F9E3       ; Two draws precede the attempt to allocate a type-two effect.
```

## Sources

- `docs/parity/native-code/x2/x2-additional-checkpoints-05.md`
- `docs/parity/native-code/x2/x2-additional-checkpoints-03.md`
- `docs/parity/native-code/x2/x2-shared-00a702.md`
- `docs/parity/native-code/x2/x2-shared-00a6ed.md`
- `docs/parity/native-code/x2/x2-service-00851e.md`
- `docs/parity/native-code/x2/x2-shared-03909e.md`
- `XSharp/Engine/RNG.cs`
- `XSharp.Enemies.X2/Enemies/Functional/CannonDriverEffects.cs`
- `XSharpShared/Engine/Players/X2/X2GigaWindowControl.cs`
- `tools/parity/test_x2_banks15_29.py`

## Open questions

- The 316-visit regression fills every small slot. The level rises on visit 35 and every 25 thereafter, reaching twelve on visit 310. The timer then remains 25 because the inner selector switches to the existing RTS. A burst consumes seven draws even under total exhaustion. A separate run forces one burst at each level with space and checks all three coordinate pairs. A negative signal on a due visit suppresses both counters and every draw.
- Level i in 0..12 reloads the interval to max(7,10-floor(i/3)). Source X is current camera X plus 231 minus 8i. The horizontal mask is 23 plus 8i. Source Y remains the initialization word. Each Y request adds -23 and a draw masked by 47. Bit masks leave holes in several rows. No modulo reduction is used.
- XSharp RNG.NextValue has the correct low byte for these masks. CannonDriverEffects is an example of a reserve-before-draw policy for another actor. Applying it here changes subsequent RNG state under exhaustion. X2GigaWindowControl only models its own player effect. Compare actual scene scheduling, competing type $6B roles and the write to $1F54 before associating the isolated 310th visit with a video frame.
