# X2 — Flame Stag room admission, the unchecked head slot and entrance rebound

Entry `$04:BF3E` at file offset `$023F3E` in the unheadered image. X2 USA, DBR=$06, binary arithmetic and M8/X8 at dispatch. D selects the type 3 ID $38 body or its indicated companion. The skipped branch in x2-flame-stag joins an immediate comparison before a second position setup. The comparison cannot supply carry to the position addition because REP clears it. The air descriptor and owner address are installed first. The unguarded allocator then selects a record for role two. Its successful caller falls into the origin reset using the player position on the same visit. Both resets write integer coordinates only. The next visit begins integration.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 3 ID $38 role 0 | +$02 | 1 | Resource wait step two. | `04:BED0` |
| Type 3 ID $38 role 0 | +$03 | 1 | Substep table for introduction. | `04:BF7D`, `04:BFB6`, `04:BFDC`, `04:BFEE`, `04:C001`, `04:C025`, `04:C038` |
| Type 3 ID $38 role 0 | +$05 | 2 | Integer X, first camera-relative then player-relative. | `04:BF4B`, `04:BF98` |
| Type 3 ID $38 role 0 | +$08 | 2 | Integer Y overwritten twice, retaining the old fraction. | `04:BF53`, `04:BFA1` |
| Type 3 ID $38 role 0 | +$0F | 1 | Sign bit gates the three animation waits. | `04:BFFB`, `04:C01F`, `04:C032` |
| Type 3 ID $38 role 0 | +$11 | 1 | Set right facing then toggle on the first wall turn. | `04:BFB2`, `04:C009`, `04:C00D` |
| Type 3 ID $38 role 0 | +$1A | 2 | Signed 8.8 horizontal speed. | `04:BF55`, `04:BFA6`, `04:C014` |
| Type 3 ID $38 role 0 | +$1C | 2 | Signed upward speed, capped after terrain. | `04:BF57`, `04:BFA8`, `04:BFCC`, `04:BFD0`, `04:C016` |
| Type 3 ID $38 role 0 | +$1E | 1 | Gravity magnitude 64. | `04:BFAE` |
| Type 3 ID $38 role 0 | +$20 | 2 | Air collision descriptor at $06:D04E. | `04:BF5C` |
| Type 3 ID $38 role 0 | +$2B | 1 | Floor bit two has priority over either lateral bit. | `04:BFD4`, `04:BFE6` |
| Type 3 ID $38 role 0 | +$34 | 1 | Initial fill counter. | `04:C042` |
| Type 3 ID $38 role 2 | +$33 | 2 | Head back pointer to the body. On failed allocation this store lands in the weapon pool. | `04:BF78` |
| Low WRAM | $09DA | 1 | Player mode tested outside stage four. | `04:BEBB` |
| Low WRAM | $09DD | 2 | Player integer X used after the temporary origin. | `04:BF95` |
| Low WRAM | $09E0 | 2 | Player integer Y before the upward offset. | `04:BF9A` |
| Low WRAM | $1E5D | 2 | Scroll X, masked by $1F00. | `04:BF42` |
| Low WRAM | $1E60 | 2 | Scroll Y, masked by $1F00. | `04:BF4D` |
| Low WRAM | $1F18 | 1 | Ordinary resource selector five. | `04:BEF0` |
| Low WRAM | $1F1F | 2 | Body address from TDC. | `04:BF5F` |
| Low WRAM | $1FC9 | 1 | Clear flag in bit six. | `04:BEC6` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `04:BF5A` | `4E D0` | `06` | `06:D04E` | `04:BF59` | Physical contact descriptor for the entry arc. |
| `04:BF87` | `93 BF` | `04` | `04:BF93` | `04:BF7F` | Entry substep offset $00. |
| `04:BF89` | `BF BF` | `04` | `04:BFBF` | `04:BF7F` | Entry substep offset $02. |
| `04:BF8B` | `FB BF` | `04` | `04:BFFB` | `04:BF7F` | Entry substep offset $04. |
| `04:BF8D` | `1F C0` | `04` | `04:C01F` | `04:BF7F` | Entry substep offset $06. |
| `04:BF8F` | `32 C0` | `04` | `04:C032` | `04:BF7F` | Entry substep offset $08. |
| `04:BF91` | `49 C0` | `04` | `04:C049` | `04:BF7F` | Entry substep offset $0A. |
| `04:BEC1` | `DF E2 08` | encoded | `08:E2DF` | `04:BEC0` | Compare stage to twelve. |
| `04:BECC` | `D8 C2` | `04` | `04:C2D8` | `04:BECB` | Tail into the existing clear and retirement path. |
| `04:BED3` | `DD DC 08` | encoded | `08:DCDD` | `04:BED2` | Request the player pose. |
| `04:BED9` | `9D 84 00` | encoded | `00:849D` | `04:BED8` | Issue the first command. |
| `04:BEE5` | `57 84 00` | encoded | `00:8457` | `04:BEE4` | Issue the conditional command. |
| `04:BEE9` | `DF E2 08` | encoded | `08:E2DF` | `04:BEE8` | Compare the stage again. |
| `04:BEF4` | `18 AD 00` | encoded | `00:AD18` | `04:BEF3` | Request resource loading before returning. |
| `04:BF65` | `E5 DA 00` | encoded | `00:DAE5` | `04:BF64` | Search the fifteen actor records. Return X16 on both outcomes. |
| `04:BF83` | `59 D8 00` | encoded | `00:D859` | `04:BF82` | Submit after the handler, including HP additions. |
| `04:BFBB` | `90 C6 08` | encoded | `08:C690` | `04:BFBA` | Install air animation twelve without ticking. |
| `04:BFC0` | `8D D9 00` | encoded | `00:D98D` | `04:BFBF` | Integrate both axes after gravity. |
| `04:BFC4` | `5E CD 08` | encoded | `08:CD5E` | `04:BFC3` | Correct terrain and publish contacts. |
| `04:BFE1` | `90 C6 08` | encoded | `08:C690` | `04:BFE0` | Install animation sixteen. |
| `04:BFF3` | `90 C6 08` | encoded | `08:C690` | `04:BFF2` | Install animation thirteen. |
| `04:BFF7` | `73 C6 08` | encoded | `08:C673` | `04:BFF6` | Advance once on every path. |
| `04:C006` | `90 C6 08` | encoded | `08:C690` | `04:C005` | Install the air animation. |
| `04:C01B` | `73 C6 08` | encoded | `08:C673` | `04:C01A` | Advance with no motion on this visit. |
| `04:C02A` | `90 C6 08` | encoded | `08:C690` | `04:C029` | Install animation six. |
| `04:C02E` | `73 C6 08` | encoded | `08:C673` | `04:C02D` | Advance the selected animation. |
| `04:C03D` | `90 C6 08` | encoded | `08:C690` | `04:C03C` | Install the swing. |
| `04:C045` | `73 C6 08` | encoded | `08:C673` | `04:C044` | Tick once on transition too. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 04:BEB4

Select ordinary or rematch gate.

```asm
; Source    M   X   Instruction       Interpretation
04:BEB4   8   8   LDA $1FAD         ; Read stage.
04:BEB7   8   8   CMP #$04
04:BEB9   8   8   BEQ $04:BEC0      ; Stage four bypasses the busy check.
04:BEBB   8   8   LDA $09DA
04:BEBE   8   8   BNE $04:BEF7      ; Any nonzero player mode postpones the rematch.
04:BEC0   8   8   JSL $08E2DF       ; Compare stage to twelve.
04:BEC4   8   8   BEQ $04:BECE      ; The rematch skips the clear flag.
04:BEC6   8   8   BIT $1FC9         ; BIT tests bit six through V.
04:BEC9   8   8   BVC $04:BECE
04:BECB   8   8   JMP $C2D8         ; Tail into the existing clear and retirement path.
```

### 04:BECE

Lock now and poll on the next visit.

```asm
; Source    M   X   Instruction       Interpretation
04:BECE   8   8   LDA #$02
04:BED0   8   8   STA $02           ; Set step two.
04:BED2   8   8   JSL $08DCDD       ; Request the player pose.
04:BED6   8   8   LDA #$59
04:BED8   8   8   JSL $00849D       ; Issue the first command.
04:BEDC   8   8   LDA $001F39
04:BEE0   8   8   BEQ $04:BEE8      ; A zero flag skips the second command.
04:BEE2   8   8   LDA #$27
04:BEE4   8   8   JSL $008457       ; Issue the conditional command.
04:BEE8   8   8   JSL $08E2DF       ; Compare the stage again.
04:BEEC   8   8   BEQ $04:BEF7      ; A rematch returns without starting a loader.
04:BEEE   8   8   LDA #$05
04:BEF0   8   8   STA $1F18         ; Install selector five.
04:BEF3   8   8   JSL $00AD18       ; Request resource loading before returning.
```

### 04:BF3E

Post-load origin and allocation.

```asm
; Source    M   X   Instruction       Interpretation
04:BF3E   8   8   CMP #$00          ; A still holds four, on either path.
04:BF40   8   8   REP #$21          ; Widen A and clear carry regardless of CMP.
04:BF42  16   8   LDA $1E5D
04:BF45  16   8   AND #$1F00        ; Keep scroll bits eight through twelve.
04:BF48  16   8   ADC #$00D0        ; Add 208 to this horizontal page origin.
04:BF4B  16   8   STA $05           ; Write temporary integer X only.
04:BF4D  16   8   LDA $1E60
04:BF50  16   8   AND #$1F00
04:BF53  16   8   STA $08           ; Store the vertical page origin.
04:BF55  16   8   STZ $1A           ; Clear both speed words.
04:BF57  16   8   STZ $1C
04:BF59  16   8   LDA #$D04E        ; Prepare the air descriptor in bank six.
04:BF5C  16   8   STA $20
04:BF5E  16   8   TDC
04:BF5F  16   8   STA $1F1F         ; Store the body direct page as owner.
04:BF62  16   8   SEP #$20
04:BF64   8   8   JSL $00DAE5       ; Search the fifteen actor records. Return X16 on both outcomes.
```

### 04:BF68

Unconditional child writes.

```asm
; Source    M   X   Instruction       Interpretation
04:BF68   8  16   INC $0000,X       ; Increment the byte at X without testing Z.
04:BF6B   8  16   LDA #$38
04:BF6D   8  16   STA $000A,X       ; Set ID $38.
04:BF70   8  16   LDA #$02
04:BF72   8  16   STA $000B,X       ; Head role two.
04:BF75   8  16   REP #$20
04:BF77  16  16   TDC
04:BF78  16  16   STA $0033,X       ; Store the owner direct-page word.
04:BF7B  16  16   SEP #$30          ; Restore byte widths before body subdispatch.
```

### 04:BF7D

Existing substep directory.

```asm
; Source    M   X   Instruction       Interpretation
04:BF7D   8   8   LDX $03           ; Read the current introduction substep.
04:BF7F   8   8   JSR ($BF87,X)     ; Call a local handler, starting immediately on the load visit.
04:BF82   8   8   JSL $00D859       ; Submit after the handler, including HP additions.
04:BF86   8   8   RTS               ; Return short to the role dispatcher.
```

### 04:BF93

Overwrite the integer position before submission.

```asm
; Source    M   X   Instruction       Interpretation
04:BF93   8   8   REP #$20
04:BF95  16   8   LDA $09DD         ; Load player integer X.
04:BF98  16   8   STA $05           ; Replace the temporary X.
04:BF9A  16   8   LDA $09E0
04:BF9D  16   8   SEC
04:BF9E  16   8   SBC #$0080        ; Start 128 above player Y.
04:BFA1  16   8   STA $08
04:BFA3  16   8   LDA #$0700
04:BFA6  16   8   STA $1A           ; Set horizontal speed seven.
04:BFA8  16   8   STZ $1C           ; Clear vertical speed.
04:BFAA  16   8   SEP #$20
04:BFAC   8   8   LDA #$40
04:BFAE   8   8   STA $1E           ; Set gravity to 64 subpixels.
04:BFB0   8   8   LDA #$40
04:BFB2   8   8   TSB $11           ; Set right facing without clearing other attributes.
04:BFB4   8   8   LDA #$02
04:BFB6   8   8   STA $03           ; Select movement.
04:BFB8   8   8   LDA #$0C
04:BFBA   8   8   JSL $08C690       ; Install air animation twelve without ticking.
04:BFBE   8   8   RTS               ; Return short.
```

### 04:BFBF

Entry movement, clamp and floor priority.

```asm
; Source    M   X   Instruction       Interpretation
04:BFBF   8   8   JSL $00D98D       ; Integrate both axes after gravity.
04:BFC3   8   8   JSL $08CD5E       ; Correct terrain and publish contacts.
04:BFC7   8   8   REP #$20
04:BFC9  16   8   LDA #$FA00
04:BFCC  16   8   CMP $1C           ; Compare negative six pixels with the post-contact speed.
04:BFCE  16   8   BMI $04:BFD2      ; N set retains the current velocity.
04:BFD0  16   8   STA $1C           ; Otherwise write the cap.
04:BFD2  16   8   SEP #$20
04:BFD4   8   8   LDA $2B
04:BFD6   8   8   AND #$04          ; Check floor before wall.
04:BFD8   8   8   BEQ $04:BFE6
04:BFDA   8   8   LDA #$06
04:BFDC   8   8   STA $03           ; Enter landing.
04:BFDE   8   8   LDA #$10
04:BFE0   8   8   JSL $08C690       ; Install animation sixteen.
04:BFE4   8   8   BRA $04:BFF6      ; Tick the new pose immediately.
```

### 04:BFE6

Wall or airborne continuation.

```asm
; Source    M   X   Instruction       Interpretation
04:BFE6   8   8   LDA $2B
04:BFE8   8   8   AND #$03          ; Either lateral bit indicates a wall.
04:BFEA   8   8   BEQ $04:BFF6      ; No contact keeps the current animation.
04:BFEC   8   8   LDA #$04
04:BFEE   8   8   STA $03           ; Enter the wall wait.
04:BFF0   8   8   LDA #$0D
04:BFF2   8   8   JSL $08C690       ; Install animation thirteen.
04:BFF6   8   8   JSL $08C673       ; Advance once on every path.
04:BFFA   8   8   RTS
```

### 04:BFFB

Turn without moving.

```asm
; Source    M   X   Instruction       Interpretation
04:BFFB   8   8   BIT $0F           ; Check the sign of the preceding animation flags.
04:BFFD   8   8   BPL $04:C01A
04:BFFF   8   8   LDA #$02
04:C001   8   8   STA $03           ; Return to the movement substep.
04:C003   8   8   LDA #$0C
04:C005   8   8   JSL $08C690       ; Install the air animation.
04:C009   8   8   LDA $11
04:C00B   8   8   EOR #$40          ; Toggle horizontal orientation.
04:C00D   8   8   STA $11
04:C00F   8   8   REP #$20
04:C011  16   8   LDA #$FB80
04:C014  16   8   STA $1A           ; Set horizontal speed to −4.5.
04:C016  16   8   STZ $1C           ; Cancel vertical speed.
04:C018  16   8   SEP #$20
04:C01A   8   8   JSL $08C673       ; Advance with no motion on this visit.
04:C01E   8   8   RTS
```

### 04:C01F

Landing marker.

```asm
; Source    M   X   Instruction       Interpretation
04:C01F   8   8   LDA $0F           ; Wait for bit seven.
04:C021   8   8   BPL $04:C02D
04:C023   8   8   LDA #$08
04:C025   8   8   STA $03           ; Select the raise wait.
04:C027   8   8   LDA #$06
04:C029   8   8   JSL $08C690       ; Install animation six.
04:C02D   8   8   JSL $08C673       ; Advance the selected animation.
04:C031   8   8   RTS
```

### 04:C032

Raise marker.

```asm
; Source    M   X   Instruction       Interpretation
04:C032   8   8   LDA $0F           ; Read prior flags before advancing.
04:C034   8   8   BPL $04:C044
04:C036   8   8   LDA #$0A
04:C038   8   8   STA $03           ; Enter the previously reviewed fill routine.
04:C03A   8   8   LDA #$07
04:C03C   8   8   JSL $08C690       ; Install the swing.
04:C040   8   8   LDA #$3C
04:C042   8   8   STA $34           ; Set 60 following visits before the first health point.
04:C044   8   8   JSL $08C673       ; Tick once on transition too.
04:C048   8   8   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-flame-stag.md`
- `docs/parity/native-code/x2/x2-service-00da22.md`
- `docs/parity/native-code/x2/x2-shared-04c250.md`
- `docs/bosses/review/X2-FlameStag.md`
- `docs/bosses/review/flame-stag/Timing.md`
- `docs/bosses/review/flame-stag/Terrain.md`
- `XSharp.Bosses.X2/Controllers/FlameStagControl.cs`
- `XSharp.Bosses.X2/Controllers/FlameStagAnimation.cs`
- `XSharp.Bosses.X2/Controllers/FlameStagProjectile.cs`
- `XSharp.Bosses.X2/FlameStagShot.cs`
- `XSharp.Tests/X2FlameStagTerrainTests.cs`
- `XSharp.Tests/X2FlameStagProjectileTests.cs`
- `XSharp.Tests/X2FlameStagControlTests.cs`
- `tools/parity/test_x2_bank04_stag.py`

## Open questions

- The fixtures enter the original placements 04#103 and 12#23. Stage 04 ignores the player mode and tests bit six of $1FC9, branching to the existing clear path on a win. Stage 12 postpones even its lock request for a busy player, then bypasses both the win bit and the stage loader. Under immediate decode and per-poll queue drain the stage 04 loader takes twelve polls, visiting $00:B25E and $00:AE17 twice each. Key $5D resolves to $00,$29. The next scan yields body +$11=$69, saved +$36=8 and head +$11=$6B.
- For the motion traces supply loader completion before t1, hold the player and camera, and count t0 as admission. With stage 04 player (3384,671) and camera (3328,480), the temporary integer origin is (3536,256) then the player-based value is (3384,543). A separate reuse control retains fractional bytes 143,199 and the old +$3F while +$3E clears. The controller sets whole-pixel coordinates during Load. Whether a reused slot with those bytes reaches this event in play is unknown.
- Under synthetic saturation of all fifteen actor slots the allocator returns X=$10D8 and A=1. $04:BF68 increments the first player weapon occupancy byte, sets ID and parameter to $38,$02 and overwrites the word at +$33 with D. A header $0201 becomes $0202. The fixture ends in the owner routine, before any dispatch of that changed record. The available-slot control leaves the weapon untouched. FlameStagShot.Launch returns on failed creation. This stress case establishes the memory writes only.
- For stage 04 the wall occurs at t26 (3557,624.25), turn t41 and floor t58 (3480.5,663.5). For stage 12 player (1352,1455), camera (1280,1264), those times are 22,37,59 with wall (1493,1384.75) and floor (1394,1447). These are the inputs in EntryHitsTheWallAndReboundsOntoThePackagedFloor. A forced corner sees the integrated fall speed $F9C0 before clamping to $FA00. The floor wins over the wall.
- From landing L the raise starts L+31, fill L+55, first HP L+115, last L+177, release L+179. This is t237 or t238 and leads directly to action four. The tests verify room motion and command boundaries. Player physics, full-stage admission and presentation timing remain unmeasured.
