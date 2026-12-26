# X2 — Vertical probes • static water on the upper and lower faces

Entry `$08:D0F1` at file offset `$0450F1` in the unheadered image. X2 USA. The late player pass at $00:CF10 sets $1F2E=$80 around $08:C314. Its terrain routines dispatch in bank $08 with D=0, DBR=$06, M8/X16 and a doubled low-six-bit index in X. Classes $0D and $0E set bit 0 of $0A48 and update three player parameters. Classes 0, $0F and $10 clear that bit, reset two parameters and leave $0A39 intact. The lower clear is already listed at $08:D22A. All four paths return A low zero with Z set and N clear. This lets the sampler continue. The last sample can reverse the latch written by a preceding one in the same pass.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $1F2E | 1 | Nonzero for the player probes tested here. | `08:D0C4`, `08:D0F1`, `08:D4EB` |
| Player $09D8 | +$70 | 1 | Bit 0 is the static wet latch used by the dust gate at $08:C171. | `08:D0CB`, `08:D0F8`, `08:D4F2` |
| Player $09D8 | +$1E | 1 | Acceleration magnitude 64 dry or 33 wet. | `08:D0D0`, `08:D0FD`, `08:D4F7` |
| Player $09D8 | +$5F | 2 | Signed fall limit in 1/256 pixels per update. | `08:D0D6`, `08:D103`, `08:D4FD` |
| Player $09D8 | +$61 | 2 | Overlaid rate restored at $08:9C58 before the hold test. Only the wet handlers write it here. | `08:D109`, `08:D503` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `08:D044` | `C4 D0` | `08` | `08:D0C4` | `08:D02B` | Material $00. Clear the wet bit in player context. |
| `08:D05E` | `F1 D0` | `08` | `08:D0F1` | `08:D02B` | Material $0D. Set the wet bit in player context. |
| `08:D060` | `F1 D0` | `08` | `08:D0F1` | `08:D02B` | Material $0E. Set the wet bit in player context. |
| `08:D062` | `C4 D0` | `08` | `08:D0C4` | `08:D02B` | Material $0F. Clear the wet bit in player context. |
| `08:D064` | `C4 D0` | `08` | `08:D0C4` | `08:D02B` | Material $10. Clear the wet bit in player context. |
| `08:D1C4` | `EB D4` | `08` | `08:D4EB` | `08:D18E` | Material $0D. Set the wet bit in player context. |
| `08:D1C6` | `EB D4` | `08` | `08:D4EB` | `08:D18E` | Material $0E. Set the wet bit in player context. |
| `08:D1C8` | `2A D2` | `08` | `08:D22A` | `08:D18E` | Material $0F. Clear the wet bit in player context. |
| `08:D1CA` | `2A D2` | `08` | `08:D22A` | `08:D18E` | Material $10. Clear the wet bit in player context. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 08:D02B

Reuse the upward table call for five material entries. X is twice the low six bits.

```asm
; Source    M   X   Instruction       Interpretation
08:D02B   8  16   JSR ($D044,X)     ; JSR through the bank $08 table. $08:D02E branches on Z.
```

### 08:D18E

The lower probes use a separate directory.

```asm
; Source    M   X   Instruction       Interpretation
08:D18E   8  16   JSR ($D1AA,X)     ; Choose the matching lower material routine in bank $08.
```

### 08:D0C4

Upper dry response. The lower counterpart is at $08:D22A.

```asm
; Source    M   X   Instruction       Interpretation
08:D0C4   8  16   LDA $1F2E         ; Require the player context.
08:D0C7   8  16   BEQ $08:D0D9      ; Skip the stores for nonplayer calls.
08:D0C9   8  16   LDA #$01
08:D0CB   8  16   TRB $0A48         ; Clear only bit zero. TRB also replaces Z before the final LDA.
08:D0CE   8  16   LDA #$40
08:D0D0   8  16   STA $09F6         ; Store the low byte of the falling acceleration.
08:D0D3   8  16   LDY #$FA80
08:D0D6   8  16   STY $0A37         ; Store the 16-bit dry fall limit. Leave the saved slide velocity alone.
08:D0D9   8  16   LDA #$00          ; Force Z set to continue the probes.
08:D0DB   8  16   RTS               ; Return with byte A and word indexes.
```

### 08:D0F1

Upper wet response for material $0D or $0E.

```asm
; Source    M   X   Instruction       Interpretation
08:D0F1   8  16   LDA $1F2E         ; Player context is a byte.
08:D0F4   8  16   BEQ $08:D10C      ; Other actors return zero without touching the player.
08:D0F6   8  16   LDA #$01
08:D0F8   8  16   TSB $0A48         ; Set bit zero, preserving the other seven bits.
08:D0FB   8  16   LDA #$21
08:D0FD   8  16   STA $09F6         ; Gravity magnitude becomes 33 subpixels per update squared.
08:D100   8  16   LDY #$FD40
08:D103   8  16   STY $0A37         ; Y is 16-bit. Store minus 704 in the native upward-positive convention.
08:D106   8  16   LDY #$FF00
08:D109   8  16   STY $0A39         ; Saved wall descent rate becomes minus 256.
08:D10C   8  16   LDA #$00          ; The return does not depend on the old bit tested by TSB.
08:D10E   8  16   RTS               ; Return Z set. The sampler may continue to a different cell.
```

### 08:D4EB

Lower wet response for material $0D or $0E.

```asm
; Source    M   X   Instruction       Interpretation
08:D4EB   8  16   LDA $1F2E         ; Player context is a byte.
08:D4EE   8  16   BEQ $08:D506      ; Other actors return zero without touching the player.
08:D4F0   8  16   LDA #$01
08:D4F2   8  16   TSB $0A48         ; Set bit zero, preserving the other seven bits.
08:D4F5   8  16   LDA #$21
08:D4F7   8  16   STA $09F6         ; Gravity magnitude becomes 33 subpixels per update squared.
08:D4FA   8  16   LDY #$FD40
08:D4FD   8  16   STY $0A37         ; Y is 16-bit. Store minus 704 in the native upward-positive convention.
08:D500   8  16   LDY #$FF00
08:D503   8  16   STY $0A39         ; Saved wall descent rate becomes minus 256.
08:D506   8  16   LDA #$00          ; The return does not depend on the old bit tested by TSB.
08:D508   8  16   RTS               ; Return Z set. The sampler may continue to a different cell.
```

## Sources

- `docs/parity/native-code/x2/x2-wall-contact.md`
- `docs/parity/native-code/x2/x2-shared-08d509.md`
- `docs/parity/native-code/x2/x2-actor-disk-boy08.md`
- `docs/parity/native-code/x2/x2-shared-08c00b.md`
- `tools/parity/test_x2_bank08_spikes.py`
- `tools/parity/test_x2_bank08_player.py`
- `tools/parity/test_x2_bank01_pickups.py`
- `XSharp/Engine/Entities/Player.cs`
- `XSharp/Engine/Entities/Sprite.cs`
- `XSharp/Engine/Collision/SpriteCollider.cs`
- `XSharp.Gameplay.X2/PlayerWeaponController.cs`
- `XSharp.Gameplay.X2/X2WallSlideDustControl.cs`
- `tools/parity/test_x3_collision_dynamic.py`
- `XSharpShared/Engine/Collision/CollisionData.cs`
- `tools/parity/test_x2_bank08_slide_water.py`

## Open questions

- At X=3182 in stage 03 the unmodified foreground surface starts at Y=704. With the $A153 shape, neutral X and $1F40=0, a stationary or descending center is wet from integer Y=682. An ascending center becomes wet at 722. At (3182,706) the two directions therefore disagree. All three probes in each tested pass gave the same result and no block. At (397,882) the lower reads are class $0D even with zero shared line. This is a terrain test independent of displayed layer timing.
- A lone $0E cell at (128,192) and a descending player at Y=172 give [14,0,14] at X=128, [14,14,14] at 136, [14,14,0] at 138 and [0,14,0] at 144. The last two end dry with $0A37=$FA80 and still have $0A39=$FF00. With $1F2E=0 the table calls preserve all player fields. With $1F2E=$80 they preserve the high byte at $09F7 and unrelated bits of $0A48.
- The slide initializer saves speed in $0A39 at $08:9BCB. A later wet write can replace it while the eight-visit hold is active. Probe a wall at X=144 next to a surface at Y=192 with the player falling from (136,169). The third $00:CE73 call marks the player wet. With Right held, visit 11 suppresses dust and visit 12 moves down one pixel.
- The historical X2 player reads Underwater via the world collision mask and any dynamic source. In the matched stationary-wall sample from Y=169 the static flag first differs at visit 3. The C# player remains dry on visit 11 and takes a two-pixel step on 12. The native-wall-water comparison uses a synthetic wall and a real Player.Tick. CPU-only controls repeat the emission threshold on original stage 03 and 10 foregrounds. These tests do not establish ordinary access to each starting coordinate.
- X3 $04:C496 and $04:C8BA have the same wet parameter results in test_x3_collision_dynamic. X1 and other hitbox shapes are outside the comparison.
