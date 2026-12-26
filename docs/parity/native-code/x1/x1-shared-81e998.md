# X1 — Heart-tank admission, motion and same-visit acquisition

X1 USA v1.0, $81:E998 at headerless file offset $00E998. Selector $0B. All eight X1 heart placements share a zero-speed setup, a 55-subpixel downward displacement with no contact and a falling phase which consumes the prior floor flag. A successful contact jumps directly to the acquisition handler, including on the first falling visit. The sub-tank handler instead advances its pose and yields before claiming the item.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Group $38 at $AF:BEB4 | +$0000 | 2 | Selector $00. Add the word to the group base for $AF:BEB6. Initial duration 11, marker $00 and image $00. | `81:E9CC` |
| D = current type-zero slot, $1628 in the probes | +$01 | 1 | Outer routine, entered with JMP. | `81:E99A` |
| D = current type-zero slot, $1628 in the probes | +$02 | 1 | Inner phase. | `81:EA11`, `81:EA32`, `81:EA47`, `81:EA7B`, `81:EA96` |
| D = current type-zero slot, $1628 in the probes | +$03 | 1 | One-shot motion latch, reused for acquisition. | `81:E9E8`, `81:E9EC`, `81:EA34`, `81:EA7D` |
| D = current type-zero slot, $1628 in the probes | +$11 | 1 | Player and resource attributes. | `81:E9B5` |
| D = current type-zero slot, $1628 in the probes | +$18 | 1 | Resource byte. | `81:E9A4` |
| D = current type-zero slot, $1628 in the probes | +$1A | 2 | Horizontal rate. | `81:E9F0` |
| D = current type-zero slot, $1628 in the probes | +$1C | 2 | Upward rate in subpixels. | `81:E9F2`, `81:EA0B`, `81:EA13`, `81:EA4F`, `81:EA59`, `81:EA98` |
| D = current type-zero slot, $1628 in the probes | +$1E | 2 | Vertical and horizontal acceleration bytes. | `81:E9F8`, `81:E9FA` |
| D = current type-zero slot, $1628 in the probes | +$20 | 2 | Collision definition. | `81:E9BE` |
| D = current type-zero slot, $1628 in the probes | +$28 | 1 | Terrain bypass. | `81:E99E` |
| D = current type-zero slot, $1628 in the probes | +$2B | 1 | Ceiling and floor flags. | `81:E9FD`, `81:EA3D`, `81:EA8E` |
| D = current type-zero slot, $1628 in the probes | +$2F | 1 | Terrain mode. | `81:E9B7`, `81:EA43` |
| Low WRAM | $0BB9 | 1 | Player attributes. | `81:E9A6` |
| Low WRAM | $0BCF | 1 | Effective HP in low seven bits. | `81:EA1C`, `81:EA65` |
| Low WRAM | $1F3B | 1 | Shared acquisition marker. | `81:EA36`, `81:EA7F` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F34C` | `93 F3` | `80` | `80:F393` | `80:D358` | Selector $0B. |
| `80:F394` | `82 E9 81` | encoded | `81:E982` | `80:F393` | Enter the handler with D unchanged. |
| `81:E9C3` | `B4 80 82` | encoded | `82:80B4` | `81:E9C2` | Submit the initial center. |
| `81:E9CD` | `07 8F 84` | encoded | `84:8F07` | `81:E9CC` | Group $38, selector zero, preserving old velocities until the next visit. |
| `81:EA04` | `74 81 82` | encoded | `82:8174` | `81:EA03` | Subtract the unsigned gravity byte from the signed upward word and integrate. |
| `81:EA08` | `B4 80 82` | encoded | `82:80B4` | `81:EA07` | Present even on the ordinary zero-seed transition. |
| `81:EA19` | `F9 E0 81` | encoded | `81:E0F9` | `81:EA18` | Terrain first. |
| `81:EA29` | `0E 9C 84` | encoded | `84:9C0E` | `81:EA28` | Word X selects the player, carry reports inclusive contact. |
| `81:EA3A` | `C6 EA` | `81` | `81:EAC6` | `81:EA39` | Enter the handler immediately, without an intervening slot visit. |
| `81:EA4A` | `74 81 82` | encoded | `82:8174` | `81:EA49` | Always integrate, even after selecting support. |
| `81:EA5E` | `B4 80 82` | encoded | `82:80B4` | `81:EA5D` | Submission precedes collision correction. |
| `81:EA62` | `F9 E0 81` | encoded | `81:E0F9` | `81:EA61` | Probe terrain. The next phase sees the floor flags. |
| `81:EA72` | `0E 9C 84` | encoded | `84:9C0E` | `81:EA71` | Word X = $0BA8. SEP does not alter the contact result in C. |
| `81:EA83` | `C6 EA` | `81` | `81:EAC6` | `81:EA82` | Jump directly into x1-life-cycle's acquisition handler. |
| `81:EA86` | `EA 8E 84` | encoded | `84:8EEA` | `81:EA85` | Advance before returning. |
| `81:EA8B` | `F9 E0 81` | encoded | `81:E0F9` | `81:EA8A` | Now terrain precedes presentation. |
| `81:EAC2` | `EA 8E 84` | encoded | `84:8EEA` | `81:EAC1` | Advance the pose only on the miss route. |
| `81:E9E0` | `E8 E9` | `81` | `81:E9E8` | `81:E9DD` | Offset $00. Initial motion. |
| `81:E9E2` | `3D EA` | `81` | `81:EA3D` | `81:E9DD` | Offset $02. Fall. |
| `81:E9E4` | `8A EA` | `81` | `81:EA8A` | `81:E9DD` | Offset $04. Support. |
| `81:E9E6` | `C6 EA` | `81` | `81:EAC6` | `81:E9DD` | Offset $06. Acquisition. |
| `81:E9BC` | `A3 DA` | `86` | `86:DAA3` | `81:E9BB` | DBR-relative collision descriptor. Zero offsets, half extents 6 by 8. |
| `AF:A0A8` | `B4 BE AF` | encoded | `AF:BEB4` | `81:E9CC` | Group $38. Each selector addresses a relative word from this base. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D358

Type zero, at the tail of $80:D344. D is the $30-byte slot, DBR $86, binary mode and byte registers. X is twice the selector.

```asm
; Source    M   X   Instruction       Interpretation
80:D358   8   8   JMP ($F336,X)     ; Program bank $80, local bridge table.
```

### 80:F393

The selected long call returns to this RTS.

```asm
; Source    M   X   Instruction       Interpretation
80:F393   8   8   JSL $81E982       ; Enter the handler with D unchanged.
80:F397   8   8   RTS
```

### 81:E998

The mask test in x1-life-cycle jumped here because +$0B AND $1F9C was zero. The two dispatch levels use JMP and return with RTL.

```asm
; Source    M   X   Instruction       Interpretation
81:E998   8   8   LDA #$02
81:E99A   8   8   STA $01           ; Select active dispatch.
81:E99C   8   8   STZ $12
81:E99E   8   8   STZ $28           ; Clear terrain bypass.
81:E9A0   8   8   LDA $7F8236       ; Resource byte indexed by $36.
81:E9A4   8   8   STA $18
81:E9A6   8   8   LDA $0BB9
81:E9A9   8   8   AND #$30
81:E9AB   8   8   STA $0000         ; Keep only bits four and five of the player attribute byte.
81:E9AE   8   8   LDA $7F8336       ; OR the whole resource attribute byte. This differs from the sub-tank's low-bit test.
81:E9B2   8   8   ORA $0000
81:E9B5   8   8   STA $11
81:E9B7   8   8   STA $2F           ; Also use as the airborne terrain mode.
81:E9B9   8   8   REP #$20
81:E9BB  16   8   LDA #$DAA3        ; Word descriptor, half extents 6 and 8.
81:E9BE  16   8   STA $20
81:E9C0  16   8   SEP #$20
81:E9C2   8   8   JSL $8280B4       ; Submit the initial center.
81:E9C6   8   8   LDA #$38
81:E9C8   8   8   STA $16
81:E9CA   8   8   LDA #$00
81:E9CC   8   8   JSL $848F07       ; Group $38, selector zero, preserving old velocities until the next visit.
81:E9D0   8   8   RTL
```

### 81:E9DD

Table site in x1-life-cycle. The $82:806E retention test must have returned carry clear.

```asm
; Source    M   X   Instruction       Interpretation
81:E9DD   8   8   JMP ($E9E0,X)     ; X is the even byte offset +$02.
```

### 81:E9E8

Initial motion setup.

```asm
; Source    M   X   Instruction       Interpretation
81:E9E8   8   8   LDX $03
81:E9EA   8   8   BNE $81:E9FD      ; A nonzero latch goes directly to motion.
81:E9EC   8   8   INC $03
81:E9EE   8   8   REP #$20
81:E9F0  16   8   STZ $1A           ; Reset both rates.
81:E9F2  16   8   STZ $1C
81:E9F4  16   8   SEP #$20
81:E9F6   8   8   LDA #$37
81:E9F8   8   8   STA $1E           ; Gravity 55. No pose advance, submission or contact.
81:E9FA   8   8   STZ $1F
81:E9FC   8   8   RTL
```

### 81:E9FD

Initial motion.

```asm
; Source    M   X   Instruction       Interpretation
81:E9FD   8   8   LDA $2B
81:E9FF   8   8   BIT #$08
81:EA01   8   8   BNE $81:EA0F      ; Previous ceiling bit skips movement.
81:EA03   8   8   JSL $828174       ; Subtract the unsigned gravity byte from the signed upward word and integrate.
81:EA07   8   8   JSL $8280B4       ; Present even on the ordinary zero-seed transition.
81:EA0B   8   8   LDA $1D
81:EA0D   8   8   BPL $81:EA18      ; Nonnegative high byte reaches a separate contact path.
81:EA0F   8   8   LDA #$02
81:EA11   8   8   STA $02           ; Fall on later visits. Y has moved down 55 subpixels on the normal path.
81:EA13   8   8   STZ $1C           ; Clear the stored rate before exit.
81:EA15   8   8   STZ $1D
81:EA17   8   8   RTL
```

### 81:EA18

Alternate nonnegative-rate case.

```asm
; Source    M   X   Instruction       Interpretation
81:EA18   8   8   JSL $81E0F9       ; Terrain first.
81:EA1C   8   8   LDA $0BCF
81:EA1F   8   8   AND #$7F
81:EA21   8   8   BEQ $81:EA3C      ; Effective HP zero skips contact.
81:EA23   8   8   REP #$10
81:EA25   8  16   LDX #$0BA8
81:EA28   8  16   JSL $849C0E       ; Word X selects the player, carry reports inclusive contact.
81:EA2C   8  16   SEP #$10
81:EA2E   8   8   BCC $81:EA3C      ; No pose advancement on this miss.
81:EA30   8   8   LDA #$06
81:EA32   8   8   STA $02           ; Switch to acquisition.
81:EA34   8   8   STZ $03
81:EA36   8   8   STA $1F3B
81:EA39   8   8   JMP $EAC6         ; Enter the handler immediately, without an intervening slot visit.
```

### 81:EA3C

Alternate motion miss.

```asm
; Source    M   X   Instruction       Interpretation
81:EA3C   8   8   RTL               ; Return directly.
```

### 81:EA3D

Fall and tentative landing.

```asm
; Source    M   X   Instruction       Interpretation
81:EA3D   8   8   LDA $2B
81:EA3F   8   8   BIT #$04
81:EA41   8   8   BEQ $81:EA49      ; Previous floor bit decides the transition.
81:EA43   8   8   STZ $2F           ; If grounded, zero the terrain mode and select phase four.
81:EA45   8   8   LDA #$04
81:EA47   8   8   STA $02
81:EA49   8   8   JSL $828174       ; Always integrate, even after selecting support.
81:EA4D   8   8   REP #$20
81:EA4F  16   8   LDA $1C
81:EA51  16   8   CMP #$FB00        ; Test the sign of rate minus $FB00. N set selects -1280.
81:EA54  16   8   BPL $81:EA5B
81:EA56  16   8   LDA #$FB00
81:EA59  16   8   STA $1C           ; The cap applies to stored speed after integration.
81:EA5B  16   8   SEP #$20
```

### 81:EA5D

Falling contact.

```asm
; Source    M   X   Instruction       Interpretation
81:EA5D   8   8   JSL $8280B4       ; Submission precedes collision correction.
81:EA61   8   8   JSL $81E0F9       ; Probe terrain. The next phase sees the floor flags.
81:EA65   8   8   LDA $0BCF
81:EA68   8   8   AND #$7F
81:EA6A   8   8   BEQ $81:EA85      ; Effective HP zero can still advance the pose.
81:EA6C   8   8   REP #$10
81:EA6E   8  16   LDX #$0BA8
81:EA71   8  16   JSL $849C0E       ; Word X = $0BA8. SEP does not alter the contact result in C.
81:EA75   8  16   SEP #$10
81:EA77   8   8   BCC $81:EA85      ; A miss advances the pose.
81:EA79   8   8   LDA #$06
81:EA7B   8   8   STA $02           ; Override the tentative support phase if necessary.
81:EA7D   8   8   STZ $03
81:EA7F   8   8   STA $1F3B
81:EA82   8   8   JMP $EAC6         ; Jump directly into x1-life-cycle's acquisition handler.
```

### 81:EA85

No live overlap while falling.

```asm
; Source    M   X   Instruction       Interpretation
81:EA85   8   8   JSL $848EEA       ; Advance before returning.
81:EA89   8   8   RTL
```

### 81:EA8A

Support. The successful branch continues in x1-life-cycle at $81:EA9D.

```asm
; Source    M   X   Instruction       Interpretation
81:EA8A   8   8   JSL $81E0F9       ; Now terrain precedes presentation.
81:EA8E   8   8   LDA $2B
81:EA90   8   8   BIT #$04
81:EA92   8   8   BNE $81:EA9D      ; A stable floor continues to submission and the same-visit acquisition test.
81:EA94   8   8   LDA #$02
81:EA96   8   8   STA $02           ; Loss of support switches to falling without probing the player.
81:EA98   8   8   STZ $1C           ; Clear vertical velocity.
81:EA9A   8   8   STZ $1D
81:EA9C   8   8   RTL
```

### 81:EAC1

Supported miss, either masked HP zero or carry clear.

```asm
; Source    M   X   Instruction       Interpretation
81:EAC1   8   8   JSL $848EEA       ; Advance the pose only on the miss route.
81:EAC5   8   8   RTL
```

## Sources

- `docs/parity/native-code/x1/x1-life-cycle.md`
- `docs/parity/native-code/x1/x1-sub-tanks.md`
- `XSharp/Engine/Entities/Items/HeartTank.cs`
- `XSharp/Engine/Entities/Items/Item.cs`
- `XSharp/Engine/NativeX1HeartTank.cs`
- `XSharpShared/Engine/Players/X2/X2BusterControl.cs`
- `XSharp.Tests/X1HeartTankTimingTests.cs`
- `tools/parity/native_placements.py`
- `tools/parity/native_layouts.py`
- `tools/parity/test_x1_bank81_effects.py`
- `tools/parity/test_x1_actor_terrain.py`

## Open questions

- Regression case. Probe every heart placement against its original foreground. Phase four starts on visits 5, 5, 5, 8, 10, 5, 5 and 5 in stage order. The standing player still contacts at horizontal offset 12 and vertical offset +23 from the integer center. At capacity 31 the first increment on post-contact visit 84 reaches 32 and ends the two-point budget. At 32 the mask is still recorded on contact, with no hold.
- HeartTank.OnThink models delayed clearing, the opening 55-subpixel move and the relative order of terrain and presentation. X2BusterControl.Intersects, reused by Item.CheckRecoveryContact, uses inclusive integer edges. NativeX1HeartTank schedules the first increment after 84 updates. Compare enabled profile, camera slot, actual player box and frozen-update order when testing the host.
- These are foreground-only probes without moving geometry or other actors. The health transitions stop before the device-dependent restoration service. The parent code's use of a shared X2 collision helper does not establish native X2 or X3 heart behavior.
- The Heart Tank floor samples use $86:DAA8..DAAB, center (0,0), half extents (6,8). HeartTank.cs supplies side inset zero, whereas $86:DAAC holds three. A retained horizontal speed of 768 subpixels is cleared on visit two. The ordinary flat-floor trial never consumes the inset. Artificially restoring that rate before visit four reaches $84:92E9 and produces side offsets (6,0), (6,-5) and (6,5), with X advancing from 128 to 149 through visit ten. This conditional difference is not evidence of a discrepancy in normal collection. Keep the artificial inset read separate from the four floor bytes in x1-terrain-slopes.
