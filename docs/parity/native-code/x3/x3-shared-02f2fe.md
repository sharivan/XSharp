# X3 — Current spray, first motion and pre-move lifetime

$02:F2FE (headerless file offset $0172FE). Stage $04 water current. Event $0E requests a $10 effect with parameter $10 and motion $08 at $39:BC14 (file $1CBC14). The ordinary effect sweep has already run. The first later sweep consumes the parameter and leaves the timer at 255. Subsequent calls check the old integer coordinates and old countdown before moving. Publication tests the new position against a narrower margin.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Small effect D=$1818+32*n, n=0..39 | +$01 | 1 | First visit sets one. Later visits bypass descriptor setup. | `02:F263`, `02:F267` |
| Small effect D=$1818+32*n, n=0..39 | +$02 | 1 | Motion byte offset $08 from $39:BC22. | `02:F2A7` |
| Small effect D=$1818+32*n, n=0..39 | +$03 | 1 | Unsigned remaining moves. Zero on entry goes to release. A failure of the rectangle test takes precedence. | `02:F304`, `02:F30C` |
| Small effect D=$1818+32*n, n=0..39 | +$04 | 6 | Two interleaved fractional byte and integer word positions, both tested without their fractions. The drift preserves Y in this case. | `02:F2FE`, `02:F312`, `02:F316` |
| Small effect D=$1818+32*n, n=0..39 | +$0B | 1 | Initial argument, changed from $10 to zero on the setup visit. | `02:F269`, `02:F26B` |
| Small effect D=$1818+32*n, n=0..39 | +$0E | 1 | Set to $81 on placement in the smaller rectangle, independent of remaining lifetime. | `02:F316` |
| Small effect D=$1818+32*n, n=0..39 | +$12 | 1 | Zero offset into the placement table at $02:D66C. | `02:F299` |
| Small effect D=$1818+32*n, n=0..39 | +$16 | 1 | Group selector $1A. | `02:F29E` |
| Small effect D=$1818+32*n, n=0..39 | +$1A | 6 | X velocity from the selected threshold, zero Y velocity and two zero acceleration bytes. | `02:F312` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `02:F2B4` | `FE F2` | `02` | `02:F2FE` | `02:F2A9` | Effect motion $08. One entry among distinct motion implementations. |
| `02:F2A4` | `67 B9 04` | encoded | `04:B967` | `02:F2A3` | Initialize the chosen pose. |
| `02:F2FF` | `8A D5 02` | encoded | `02:D58A` | `02:F2FE` | Test old coordinates, margin 64. |
| `02:F309` | `28 D9 02` | encoded | `02:D928` | `02:F308` | Release the effect. |
| `02:F30F` | `4A B9 04` | encoded | `04:B94A` | `02:F30E` | Advance pose. |
| `02:F313` | `C2 D7 02` | encoded | `02:D7C2` | `02:F312` | Integrate drift. |
| `02:F317` | `36 D6 02` | encoded | `02:D636` | `02:F316` | Test new coordinates, margin 32. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:D91E` | `03591E` | `02:F270`, `02:F29B`, `02:F2A0`, `02:F296` | 1 | 4 | 1 + 1 + 1 + 1 | 4 | Operand `06:D8DE`, first byte index 64. The $10 current parameter selects the four bytes at $06:D91E..D921. Only this row is required for the present proof. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 02:F263

Reused $10 root for the first-index proof. See x3-shared-07fd20 for the resource lookup between these fragments.

```asm
; Source    M   X   Instruction       Interpretation
02:F263   8   8   LDA $01           ; D is a $20-byte small-effect slot. Entry from $00:F5FF with M8, X8 and DBR=$06.
02:F265   8   8   BNE $02:F2A7      ; A nonzero initialization byte goes to the motion table on later visits.
02:F267   8   8   INC $01           ; The first visit changes zero to one.
02:F269   8   8   LDA $0B           ; The current set +$0B to $10, independently of effect ID.
02:F26B   8   8   STZ $0B           ; Consume the parameter even if the external lookup is bypassed.
02:F26D   8   8   ASL A
02:F26E   8   8   ASL A             ; Y receives the low byte of four times the parameter. Here Y=$40.
02:F26F   8   8   TAY
02:F270   8   8   LDA $D8DE,Y       ; $06:D91E selects resource slot $18. The next reads use bank $7F explicitly.
02:F273   8   8   CMP #$FF
02:F275   8   8   BEQ $02:F296      ; $FF would skip the lookup. For this request, +$11 bits 1..3 determine only the second external lookup.
```

### 02:F296

Remaining fields of the indexed record. No motion or queue request on this pass.

```asm
; Source    M   X   Instruction       Interpretation
02:F296   8   8   LDA $D8E1,Y       ; The fourth byte is zero, selecting the $0740 pointer list on a later eligible placement.
02:F299   8   8   STA $12
02:F29B   8   8   LDA $D8DF,Y       ; Second byte selects group $1A.
02:F29E   8   8   STA $16
02:F2A0   8   8   LDA $D8E0,Y       ; Third byte selects script 2.
02:F2A3   8   8   JML $04B967       ; Tail transfer to the shared initialization service. It returns through the caller of $02:F263.
```

### 02:F2A7

Reused motion dispatch with the current-specific table edge.

```asm
; Source    M   X   Instruction       Interpretation
02:F2A7   8   8   LDX $02           ; Offset eight, already a byte displacement.
02:F2A9   8   8   JMP ($F2AC,X)     ; Program-bank word. No range test.
```

### 02:F2FE

Two independent retirement gates before movement.

```asm
; Source    M   X   Instruction       Interpretation
02:F2FE   8   8   JSL $02D58A       ; Check 16-bit wrapped differences. C is clear inside X [-64,320) and Y [-64,288) relative to the camera.
02:F302   8   8   BCS $02:F308      ; A failed coordinate test bypasses even the timer load.
02:F304   8   8   LDA $03           ; Only zero retires. Values with bit 7 set remain valid.
02:F306   8   8   BNE $02:F30C      ; Z clear admits the visit that decrements one to zero.
```

### 02:F308

Shared effect release.

```asm
; Source    M   X   Instruction       Interpretation
02:F308   8   8   JML $02D928       ; Clear words at +$00, +$02 and +$0E without touching the last fractions or velocities. An event can reclaim this slot later in this pass.
```

### 02:F30C

Countdown, animation, signed motion and publication, in order.

```asm
; Source    M   X   Instruction       Interpretation
02:F30C   8   8   DEC $03           ; Decrement without a second zero check.
02:F30E   8   8   JSL $04B94A       ; Advance the script once. No marker test in this motion.
02:F312   8   8   JSL $02D7C2       ; The producer cleared both acceleration bytes and vertical velocity. Signed 8.8 X drift remains constant.
02:F316   8   8   JML $02D636       ; Test new integer coordinates against X [-32,288) and Y [-32,256). Outside clears +$0E without retiring.
```

## Sources

- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-event-0e.md`
- `docs/parity/native-code/x3/x3-actor-drimole-w.md`
- `docs/parity/native-code/x3/x3-pool-f49b-12.md`
- `docs/parity/native-code/x3/x3-shared-07fd20.md`
- `docs/parity/native-code/x3/x3-actor-48.md`
- `docs/parity/native-code/x3/x3-actor-3c.md`
- `docs/parity/native-code/x3/x3-actor-ganseki-carrier.md`
- `XSharp/Engine/Entities/Effects/CurrentParticle.cs`
- `XSharp/Engine/Entities/Logical/CurrentParticles.cs`
- `XSharp.Tests/CurrentParticleTests.cs`
- `tools/parity/test_native_event_handlers.py`
- `docs/parity/x23-movies/README.md`

## Open questions

- Regression. test_x3_secondaries.py crosses X3/04 marker 72, then sets player (3432+17/256,1140), camera (3200,1024), seed $08E6 and stale effect fractions 128 and 64. In the ordinary paired sweep the event runs after all 40 effects. With a free first slot it writes integer (3472,1166), word $1010 at +$0A and signed velocity -128. The new effect cannot initialize until the next pass.
- With both $7F lookup bytes supplied as 55 and 35, the original $30 attributes become $33. A synthetic $3E skips only the low nibble merge. Both select 55 at +$18. These are controls on pointer use without any assumed visual result.
- In the isolated continuation, setup does not publish. Each of the following 255 moves subtracts 128 subpixels and publishes to $0740 with the list drained between visits. The next visit removes the slot without moving. If integer X is exactly 64 pixels left of the camera with fraction zero, this visit still moves to a point whose integer part is one pixel farther left. Removal is next time. The right, top and bottom boundaries and the separate margin of 32 have independent controls.
- With every other header word artificially occupied, start a visit with countdown zero in the first slot. The same pass releases it before $39:BC1A writes a fresh header there. Both fractions survive this reuse. The full-pool control consumes the first RNG draw only.
- XSharp. CurrentParticle.OnThink and CurrentParticleTests use an initial setup visit, 255 moves at most and the same order of two margins for the native 256 by 224 viewport. The managed comparison is by source. Script assets, queue pressure during rendering, live appearance and the behavior of an altered viewport are outside this test.
