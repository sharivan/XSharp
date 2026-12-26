# X2 — Wall-slide dust • independent water gates, pool timing and particle origin

Entry `$08:C182` at file offset `$044182` in the unheadered image. X2 USA. After the wall-slide movement, $08:C171 checks player +$70 bit 0, the already-decremented +$77 and the low two bits of $09CC. With D=$09D8, DBR=$06, M8/X8 and decimal mode clear, the surviving path checks the shared waterline and attempts a 32-byte slot before drawing random jitter. The assigned ID and parameter are $10/$0D. The source Y is the integer center plus 12. X uses the stored side in +$4E, while the copied orientation comes from +$11. The caller has integrated position, and the terrain resolution at $00:CF10 is still pending. Both success and failure return M8/X8.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player at D | +$05 | 2 | Pre-correction X integer. | `08:C1C8` |
| Player at D | +$08 | 2 | Pre-correction Y integer. Shared-line test uses the same word. | `08:C1A7` |
| Player at D | +$11 | 1 | Source attributes including the current facing bit. | `08:C19C` |
| Player at D | +$4D | 2 | Only high-byte bit 6 controls the retained side. | `08:C1BC` |
| Low WRAM | $0000 | 2 | Jitter scratch from the RNG accumulator low two bits. | `08:C1B6`, `08:C1C4` |
| Effect at X | +$00 | 1 | Activation on a free record. | `08:C18F` |
| Effect at X | +$05 | 2 | Integer X after side offset and jitter. | `08:C1CA` |
| Effect at X | +$08 | 2 | Integer Y plus 12. | `08:C1AC` |
| Effect at X | +$0A | 1 | Effect ID $10. | `08:C194` |
| Effect at X | +$0B | 1 | Subtype $0D. | `08:C199` |
| Effect at X | +$11 | 1 | Inherited attributes with low bits adjusted. | `08:C1A2` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `08:C183` | `1D C0` | `08` | `08:C01D` | `08:C182` | Call the previously reviewed word comparison at $08:C01D. |
| `08:C18A` | `97 DA 00` | encoded | `00:DA97` | `08:C189` | Scan $1818..$1CF8. Return with M8/X16 and Z set on success. |
| `08:C1B0` | `42 CB 08` | encoded | `08:CB42` | `08:C1AF` | Advance $09D6 once. PHP and PLP in the helper restore M16/X16. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 08:C182

The common water helper returns Z for a disabled line or equality. Its nonzero compare is unsigned.

```asm
; Source    M   X   Instruction       Interpretation
08:C182   8   8   JSR $C01D         ; Call the previously reviewed word comparison at $08:C01D.
08:C185   8   8   BEQ $08:C189      ; Accept zero or equality even if carry was previously clear.
08:C187   8   8   BCC $08:C1CD      ; Reject a nonzero line strictly below the player Y in numerical order.
08:C189   8   8   JSL $00DA97       ; Scan $1818..$1CF8. Return with M8/X16 and Z set on success.
```

### 08:C18D

With a free slot, write identity, attributes and Y before consuming one RNG call.

```asm
; Source    M   X   Instruction       Interpretation
08:C18D   8  16   BNE $08:C1CD      ; Exhaustion skips all initialization and the random draw.
08:C18F   8  16   INC $0000,X       ; Activate the free byte by incrementing it.
08:C192   8  16   LDA #$10
08:C194   8  16   STA $000A,X       ; Small-effect ID $10.
08:C197   8  16   LDA #$0D
08:C199   8  16   STA $000B,X       ; Parameter $0D selects this dust script.
08:C19C   8  16   LDA $11
08:C19E   8  16   AND #$F1          ; Clear bits 1..3 while keeping facing, high attributes and bit zero.
08:C1A0   8  16   ORA #$04
08:C1A2   8  16   STA $0011,X       ; Force bit two in the child copy.
08:C1A5   8  16   REP #$21          ; REP clears carry and widens A.
08:C1A7  16  16   LDA $08
08:C1A9  16  16   ADC #$000C
08:C1AC  16  16   STA $0008,X       ; Store integer Y plus 12. Leave the fractional byte untouched.
08:C1AF  16  16   JSL $08CB42       ; Advance $09D6 once. PHP and PLP in the helper restore M16/X16.
08:C1B3  16  16   AND #$0003        ; Use accumulator bits 0..1 only.
08:C1B6  16  16   STA $0000         ; Save jitter at absolute low WRAM.
08:C1B9  16  16   LDA #$000C
08:C1BC  16  16   BIT $4D           ; Word BIT puts bit six of the high byte +$4E into V.
```

### 08:C1BE

Use the retained wall side to choose a signed offset. Carries do not propagate across the two additions.

```asm
; Source    M   X   Instruction       Interpretation
08:C1BE  16  16   BVS $08:C1C3      ; V=1 retains positive 12.
08:C1C0  16  16   LDA #$FFF4        ; Otherwise use minus 12.
08:C1C3  16  16   CLC
08:C1C4  16  16   ADC $0000         ; Add the nonnegative jitter word.
08:C1C7  16  16   CLC               ; Clear carry before adding world X.
08:C1C8  16  16   ADC $05
08:C1CA  16  16   STA $0005,X       ; Store the wrapped integer X. Leave the low fraction in place.
```

### 08:C1CD

Success arrives M16/X16. Early gates arrive M8/X8 or M8/X16. SEP normalizes every case.

```asm
; Source    M   X   Instruction       Interpretation
08:C1CD  16  16   SEP #$30          ; Return both widths to eight.
08:C1CF   8   8   RTS               ; RTS to the action caller. No common Boolean is guaranteed.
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
- `docs/parity/native-code/x2/x2-pool-f653-44.md`
- `docs/parity/x2-wall-slide-dust-source.json`
- `XSharp.Tests/Fixtures/X2/wall-slide-dust-gap.csv`
- `XSharp.Tests/X2WallSlideDustTests.cs`
- `XSharp.Gameplay.X2/NativeWallSlideDust.cs`
- `tools/parity/test_x2_bank08_slide_water.py`

## Open questions

- Use player Y=100, zero delay and a four-aligned logic counter. With +$70 bit 0 clear, $1F40=0, 100 or 101 reaches $00:DA97, while 99 skips it. The zero-line case works with either incoming carry because BEQ precedes BCC. A full pool or either water gate preserves seed 35201. An accepted request advances to 39965 and uses jitter 1. The extreme X=$FFFF right-wall control wraps to 12.
- The existing Stag fixture supplies the position before movement and the seed. A bounded replay of the eight retained calls with the same origin and side reaches the first draw at counter 128. The left-wall effect has (5674,132) and +$11=$44. Mirroring just the direction and held input yields (5700,132) and $04. The first $00:D008 pass initializes duration 6 and address $C69B without $00:D859. Passes 2..25 reach the submission routine. Pass 25 has +$0F=$80, duration 2 and address $C6AD. Pass 26 clears the slot without consuming that duration.
- The full player-pass test starts in a fall at X=136, seed 35201, $09CC=117. Hold toward either adjacent wall, next to a static $0E surface at Y=192. Contact requests the slide on visit 3. Calls 4..11 decrement the hold from 8 to 0. Starting at Y=168 gives one draw on 11 and a two-pixel descent on 12. Starting at Y=169 gives no draw and a one-pixel descent. See $08:D0F1 and $08:D4EB for the static latch and rate stores.
- X2WallSlideDustControl.Step accepts one submerged Boolean. The controller timing and location agree in the dry controls. In the native-wall-water recording, initial Y=169..174 on both sides produces 12 additional managed requests at visit 11. At Y=169 the positions and velocities agree through 11. The managed player still reports dry after the third pass and requests a particle at (122,182) or (151,182) with the same seed. Inspect the static fluid sampling before changing the age gate or random arithmetic.
- The managed comparison drives the real X2 player and invokes Step with its reported values. It assumes a free slot. It does not measure live player input, the complete host update, rendering, other titles or a route into these supplied poses.
