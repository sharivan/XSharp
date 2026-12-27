# X3 — Blizzard Buffalo, loading gate, approach and health clock

$03:C8B8 (headerless file offset $01C8B8). Stage 02 placement 124 and stage 0C placement 75 share an entrance. The room-specific gate precedes three mirror clears. After the loader grants entry, orient from the old position, move 64 times in the supplied rooms, then consume two old pose markers. Full HP alone does not release the player until the next alternate admission.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| $06:0000 | $0040 | 1 | Shared busy byte. The neighboring phase is not included. | `03:C8F0` |
| $06:0000 | $1F54 | 3 | Body phase, action and step mirrors. Intro only updates the middle byte after zeroing all three. | `03:C8B8`, `03:C8BB`, `03:C8BE`, `03:C94D` |
| $06:0000 | $1F1F | 2 | Pointer to the current body page in low WRAM. | `03:C944` |
| $7F:0000 | $CD90 | 1 | Auxiliary latch cleared before the request. | `03:C8C7` |
| Type 3 ID $52, D | +$01 | 3 | Phase, action and step. Intro actions 00,02,04 use steps 00 through 08 in the final action. | `03:C8C3`, `03:C94B`, `03:C950`, `03:C952`, `03:C95A`, `03:C9DC`, `03:C9DE`, `03:C9E0` |
| Type 3 ID $52, D | +$05 | 2 | Integer world X, seeded from left + 320. | `03:C932` |
| Type 3 ID $52, D | +$08 | 2 | World Y assembled from two sources. | `03:C91D`, `03:C923`, `03:C928` |
| Type 3 ID $52, D | +$0F | 1 | Prior pose marker, tested before the common tick. | `03:C9A2`, `03:C9B1` |
| Type 3 ID $52, D | +$1A | 2 | 8.8 speed used by the following movement steps. | `03:C937` |
| Type 3 ID $52, D | +$20 | 2 | Descriptor at $06:EA8D. | `03:C941` |
| Type 3 ID $52, D | +$31 | 2 | Relative pointer table in bank $05. | `03:C93C` |
| Type 3 ID $52, D | +$3D | 1 | Attached helper flags. Arrival clears every bit. | `03:C995` |
| Type 3 ID $52, D | +$27 | 1 | Status bit 7 plus HP in bits 0 through 6. | `03:C9C6`, `03:C9D1` |
| Type 3 ID $52, D | +$39 | 1 | Countdown reused by the initial combat wait. | `03:C9BB`, `03:C9BE`, `03:C9C4`, `03:C9E4` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `03:C911` | `3F E1 02` | encoded | `02:E13F` | `03:C910` | Orient with respect to the old X. |
| `03:C93A` | `DD F0` | `05` | `05:F0DD` | `03:C939` | Base for $04:BCCF after its DBR change. |
| `03:C93F` | `8D EA` | `06` | `06:EA8D` | `03:C93E` | $04:CC5C and $04:C0F7 use the descriptor from +$20. |
| `03:C957` | `67 B9 04` | encoded | `04:B967` | `03:C956` | Pose selector helper. |
| `03:C99E` | `67 B9 04` | encoded | `04:B967` | `03:C99D` | Pose selector helper. |
| `03:C9A9` | `67 B9 04` | encoded | `04:B967` | `03:C9A8` | Pose selector helper. |
| `03:C9D6` | `2B 80 01` | encoded | `01:802B` | `03:C9D5` | Increment command. |
| `03:C96D` | `80 C9` | `03` | `03:C980` | `03:C95C` | Move until threshold. |
| `03:C96F` | `A2 C9` | `03` | `03:C9A2` | `03:C95C` | Brake. |
| `03:C971` | `B1 C9` | `03` | `03:C9B1` | `03:C95C` | Announce. |
| `03:C973` | `BE C9` | `03` | `03:C9BE` | `03:C95C` | Refill. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 03:C8B8

After $04:D1CA returns. Keep the activation separate from the synchronous request.

```asm
; Source    M   X   Instruction       Interpretation
03:C8B8   8   8   STZ $1F54         ; M8/X8, D is the actor ($0D18 in both tests), DBR=$06. $03:C8A1 rejects the cleared stage 02 bit 6 of $1FC8. For stage $0C it tests $09DA instead.
03:C8BB   8   8   STZ $1F55         ; Clear command mirror in addition to phase and substate. Later the combat tail copies all three.
03:C8BE   8   8   STZ $1F56
03:C8C1   8   8   LDA #$02
03:C8C3   8   8   STA $02           ; Next +2 is two. The call to $00:850F uses selector $5F and is intercepted in the body test.
03:C8C5   8   8   LDA #$00
03:C8C7   8   8   STA $7FCD90       ; Byte store to long WRAM. Do not assume the helper allocator clears its latch on failure. The rematch path posts $1F18=5 and calls $00:B1DC after the window setup.
```

### 03:C8F0

Both rooms poll the same status, independent of the adjacent byte.

```asm
; Source    M   X   Instruction       Interpretation
03:C8F0   8   8   LDA $0040         ; Read absolute $0040, not actor +$40. The control with $0041=1 proceeds.
03:C8F3   8   8   BNE $03:C8EF      ; Z clear returns immediately by the existing RTL. On zero, $02:E15C loads the type-3 row. The existing stores clear HP and preserve normal receiver $13.
```

### 03:C910

Choose facing before replacing placement coordinates.

```asm
; Source    M   X   Instruction       Interpretation
03:C910   8   8   JSL $02E13F       ; $02:E13F subtracts owner X from player X in M16. Negative clears facing bit 6, including a wrapped negative. BPL sets it on equality. PLP restores caller P.
03:C914   8   8   LDA $1FAE
03:C917   8   8   CMP #$0C          ; Stage number $0C chooses 159. Every other selector takes 143 here.
03:C919   8   8   BEQ $03:C921
03:C91B   8   8   LDA #$8F
03:C91D   8   8   STA $08
03:C91F   8   8   BRA $03:C925      ; Only the low Y byte has been written.
```

### 03:C921

Prepare the placement-specific first pose. Both paths continue at $C925.

```asm
; Source    M   X   Instruction       Interpretation
03:C921   8   8   LDA #$9F          ; For the rematch Y low byte is $9F.
03:C923   8   8   STA $08
03:C925   8   8   LDA $1E61         ; Take only the foreground Y high byte. Camera Y within its 256-pixel page has no effect.
03:C928   8   8   STA $09
03:C92A   8   8   REP #$21          ; Clear carry and switch to M16 while retaining 8-bit indexes.
03:C92C  16   8   LDA #$0140
03:C92F  16   8   ADC $1E5D
03:C932  16   8   STA $05           ; Add 320 to the camera left modulo 65536. This store overwrites the orientation source.
03:C934  16   8   LDA #$FE00
03:C937  16   8   STA $1A           ; Signed 8.8 horizontal velocity -2. Facing right on placement equality does not change this velocity.
03:C939  16   8   LDA #$F0DD
03:C93C  16   8   STA $31           ; Relative table read via +$31 in DBR=$05 at $04:BCCF after a pose change.
03:C93E  16   8   LDA #$EA8D
03:C941  16   8   STA $20           ; Body descriptor in DBR=$06. Contact and terrain share the pointer but read different fields.
03:C943  16   8   TDC
03:C944  16   8   STA $1F1F         ; Publish D as a word. Tests use slot $0D18.
03:C947  16   8   SEP #$20          ; Return to byte accumulator before stores to consecutive state fields.
03:C949   8   8   LDA #$04
03:C94B   8   8   STA $02
03:C94D   8   8   STA $1F55         ; Only command four is mirrored now. Phase and substate are zero.
03:C950   8   8   STZ $03
03:C952   8   8   STZ $01
03:C954   8   8   LDA #$05
03:C956   8   8   JML $04B967       ; Tail-call pose selector five. No advancement of this new pose on this visit.
```

### 03:C95A

Reuse the known step dispatch to identify the four remaining words.

```asm
; Source    M   X   Instruction       Interpretation
03:C95A   8   8   LDX $03           ; Zero requests the part-zero helper once. The word at $C96B and $C975 are covered by x3-pool-f527-1b.
03:C95C   8   8   JSR ($C96B,X)     ; Program bank $03, even byte index. All steps return before $02:D636, $04:B94A and $04:BCA2 on this visit.
```

### 03:C995

Finish the two-pixel movement after the existing integration and trail call.

```asm
; Source    M   X   Instruction       Interpretation
03:C995   8   8   STZ $3D           ; $C98F compares camera X + 192 against the updated X in M16. BMI at $C993 uses the subtraction sign after SEP, so equality reaches this full-byte clear.
03:C997   8   8   LDA #$04
03:C999   8   8   STA $03           ; Enter step four before selecting the braking pose.
03:C99B   8   8   LDA #$06
03:C99D   8   8   JSL $04B967
03:C9A1   8   8   RTS               ; Common return. While the previous comparison is negative, retain both step two and effect state.
```

### 03:C9A2

Step four tests the old marker before the common animation update.

```asm
; Source    M   X   Instruction       Interpretation
03:C9A2   8   8   LDA $0F           ; Bit 7 of +$0F identifies the final record. Arrival in it during the previous tick enables this branch.
03:C9A4   8   8   BPL $03:C9B0
03:C9A6   8   8   LDA #$0E
03:C9A8   8   8   JSL $04B967       ; Select pose 14, then advance to step six.
03:C9AC   8   8   LDA #$06
03:C9AE   8   8   STA $03
03:C9B0   8   8   RTS
```

### 03:C9B1

Step six tests the second marker.

```asm
; Source    M   X   Instruction       Interpretation
03:C9B1   8   8   LDA $0F
03:C9B3   8   8   BPL $03:C9BD      ; BPL retains the announcement.
03:C9B5   8   8   LDA #$08
03:C9B7   8   8   STA $03
03:C9B9   8   8   LDA #$02
03:C9BB   8   8   STA $39           ; Seed countdown two and return. The first DEC occurs next time.
03:C9BD   8   8   RTS
```

### 03:C9BE

Step eight. Reload before testing HP, including the final alternate visit.

```asm
; Source    M   X   Instruction       Interpretation
03:C9BE   8   8   DEC $39           ; A zero countdown on entry wraps to 255 and misses this grant.
03:C9C0   8   8   BNE $03:C9F6
03:C9C2   8   8   LDA #$02
03:C9C4   8   8   STA $39
03:C9C6   8   8   LDA $27
03:C9C8   8   8   AND #$7F          ; Compare only the low seven bits.
03:C9CA   8   8   CMP #$20
03:C9CC   8   8   BEQ $03:C9DA      ; Only equality at 32 finishes. A synthetic value 33 increments again. This is not a >= comparison.
03:C9CE   8   8   INC A
03:C9CF   8   8   ORA #$80
03:C9D1   8   8   STA $27           ; Store incremented HP with bit 7 set. The 32nd increment still takes this branch.
03:C9D3   8   8   LDA #$15
03:C9D5   8   8   JSL $01802B       ; Send the command with A=$15 and return. No further HP test this visit.
03:C9D9   8   8   RTS
```

### 03:C9DA

Enter combat in its waiting action.

```asm
; Source    M   X   Instruction       Interpretation
03:C9DA   8   8   LDA #$02
03:C9DC   8   8   STA $01           ; Phase two, command two, step zero. The intro mirror is not refreshed here.
03:C9DE   8   8   STA $02
03:C9E0   8   8   STZ $03
03:C9E2   8   8   LDA #$1E
03:C9E4   8   8   STA $39           ; Countdown 30 replaces two. $04:D1EF only issues a release request for $09DA=$1E. Its guarded path also depends on $0A7D bit 4.
```

## Sources

- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-blizzard-buffalo.md`
- `docs/parity/native-code/x3/x3-boss-damage.md`
- `docs/parity/native-code/x3/x3-service-03cde0.md`
- `XSharp.Bosses.X3/Controllers/BlizzardBuffaloControl.cs`
- `XSharp.Tests/X3BlizzardBuffaloControlTests.cs`
- `docs/bosses/review/X3-BlizzardBuffalo-details.md`
- `docs/parity/native-code/x3/x3-service-04d8cf.md`
- `docs/parity/native-code/x3/x3-pool-f527-1b.md`
- `docs/parity/native-code/x3/x3-shared-00850f.md`
- `docs/parity/native-code/x3/x3-shared-0084bc.md`
- `docs/parity/native-code/x3/x3-shared-03cfd9.md`
- `docs/parity/native-code/x3/x3-shared-03bb75.md`

## Open questions

- Regression. test_x3_buffalo_successors runs the $00:DD10 owner trampoline on the original static rooms. First admission t0, loader clear t1, helper t2, brake t66, announce t79, refill t149, 32 HP writes t151,153,...,213 and combat t215. The lock request is accepted synthetically in the separate release case. The rematch grant, player clock, other actors and synchronous command completion are supplied conditions.
- XSharp. BlizzardBuffaloControl reproduces the intended full-HP clock. Its Filling branch uses Health < 32. At injected HP 33 the CPU would keep incrementing. Normal entry resets HP, so this is a boundary observation only. The game-level loader duration and the relative timing of the player release still need a room trace.
