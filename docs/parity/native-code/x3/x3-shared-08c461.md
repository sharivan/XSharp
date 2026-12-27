# X3 — Drill Waying bit retention after two ordered weapon hits

$08:C461 (headerless file offset $044461). The zero store at this address overrides the provisional bit role after a hub death. Following the first two hits through both walkers proves the consequence. The bit and hub keep their projectile slots through the base's 96-visit collapse. The shaft frees one visit later. The result holds in either bit and hub order. Use DBR=$06, D on each visited record and M8/X8 at the controller entries. X widens for links and narrows before each return.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Bit | +$08 | 2 | Integer Y skips the last spin if the lower hub just died. | `08:C479`, `08:C47F` |
| Bit | +$3E | 2 | Address of the hub read before movement and again on return. | `08:C44A`, `08:C733` |
| Bit | +$02 | 1 | Role. The provisional four becomes zero only on hub loss. | `08:C73E`, `08:C461`, `08:C523` |
| Bit | +$35 | 1 | Spin countdown or provisional 48. | `08:C483`, `08:C742` |
| Hub | +$01 | 1 | Mode four visible to later records during this same sweep. | `08:C398`, `08:C44C`, `08:C735`, `07:F101` |
| Projectile | +$3C | 2 | Link to the base. Still read after its header clears. | `08:C352`, `08:C60C` |
| Base | +$3B | 1 | Signal zero, one for redraw, two for terminal release. | `07:F0EC`, `08:C359`, `08:C60E` |
| Base | +$36 | 1 | Collapse countdown. Only the base advances it. | `07:F10A`, `07:F0E6` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `08:C464` | `6E C4` | `08` | `08:C46E` | `08:C445` | Spin. |
| `08:C466` | `8C C4` | `08` | `08:C48C` | `08:C445` | Release. |
| `08:C468` | `A7 C4` | `08` | `08:C4A7` | `08:C445` | Bore. |
| `08:C46A` | `EE C4` | `08` | `08:C4EE` | `08:C445` | Pause. |
| `08:C46C` | `06 C5` | `08` | `08:C506` | `08:C445` | Vibrate. |
| `08:C376` | `31 CB 04` | encoded | `04:CB31` | `08:C375` | Player overlap. |
| `08:C37E` | `3F E1 02` | encoded | `02:E13F` | `08:C37D` | Face X. |
| `08:C386` | `74 CB 04` | encoded | `04:CB74` | `08:C385` | Ordered weapon scan. |
| `08:C46F` | `2E C7` | `08` | `08:C72E` | `08:C46E` | Hub-mode predicate. |
| `08:C34E` | `49 C7` | `08` | `08:C749` | `08:C34D` | Check the redraw signal. |
| `08:C363` | `33 D9 02` | encoded | `02:D933` | `08:C362` | Free a projectile slot. |
| `08:C608` | `49 C7` | `08` | `08:C749` | `08:C607` | Check shaft redraw. |
| `07:F0E4` | `59 F1` | `07` | `07:F159` | `07:F0E3` | Blink and decrement. |
| `07:F0EF` | `17 D9 02` | encoded | `02:D917` | `07:F0EE` | Free the base. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 08:C375

After the hub action, select the first weapon response.

```asm
; Source    M   X   Instruction       Interpretation
08:C375   8   8   JSL $04CB31       ; Player contact precedes weapon contact. No active player is needed for the slot test.
08:C379   8   8   LDA $10
08:C37B   8   8   TSB $11
08:C37D   8   8   JSL $02E13F       ; Update orientation before damage.
08:C381   8   8   LDA $11
08:C383   8   8   STA $10
08:C385   8   8   JSL $04CB74       ; The first eligible contact wins. The earlier test weapon leaves 12 HP.
08:C389   8   8   BEQ $08:C391      ; A zero result skips both reactions.
08:C38B   8   8   BMI $08:C392      ; The negative result from the second contact enters the following block.
08:C38D   8   8   LDA #$0E
08:C38F   8   8   TRB $11
08:C391   8   8   RTS
```

### 08:C392

Enter collapse immediately in the current hub slot.

```asm
; Source    M   X   Instruction       Interpretation
08:C392   8   8   LDA #$60
08:C394   8   8   STA $35
08:C396   8   8   LDA #$04
08:C398   8   8   STA $01           ; A later bit can observe this new mode in the same projectile sweep.
08:C39A   8   8   STZ $02           ; Role zero keeps this record until base signal two.
08:C39C   8   8   RTS
```

### 08:C443

Call the current bit phase, then test the hub again.

```asm
; Source    M   X   Instruction       Interpretation
08:C443   8   8   LDX $03
08:C445   8   8   JSR ($C464,X)     ; All active phases begin by checking the hub. A spin marker alone is insufficient.
08:C448   8   8   REP #$10
08:C44A   8  16   LDX $3E
08:C44C   8  16   LDA $0001,X
08:C44F   8  16   CMP #$04
08:C451   8  16   BEQ $08:C45B      ; A disabled hub overrides even the provisional role written by the phase.
08:C453   8  16   LDA $0011,X
08:C456   8  16   STA $11
08:C458   8  16   SEP #$10
08:C45A   8   8   RTS
```

### 08:C45B

Override the provisional role.

```asm
; Source    M   X   Instruction       Interpretation
08:C45B   8  16   SEP #$10
08:C45D   8   8   LDA #$04
08:C45F   8   8   STA $01           ; Mode four dispatches through $08:C349 next time.
08:C461   8   8   STZ $02           ; A zero role forces the same base wait as the disabled hub.
08:C463   8   8   RTS
```

### 08:C46E

Observe the hub before applying a spin displacement.

```asm
; Source    M   X   Instruction       Interpretation
08:C46E   8   8   JSR $C72E
08:C471   8   8   BNE $08:C48B      ; Z=0 skips both the position store and count change.
08:C473   8   8   LDA $0F
08:C475   8   8   BEQ $08:C48B      ; An active hub also needs a nonzero marker.
08:C477   8   8   REP #$20
08:C479  16   8   LDA $08
08:C47B  16   8   SEC
08:C47C  16   8   SBC #$0002
08:C47F  16   8   STA $08           ; Move up two integer pixels only when both conditions passed.
08:C481  16   8   SEP #$20
08:C483   8   8   DEC $35
08:C485   8   8   BNE $08:C48B
08:C487   8   8   LDA #$02
08:C489   8   8   STA $03
08:C48B   8   8   RTS
```

### 08:C72E

Return a byte predicate in A from the hub-mode comparison.

```asm
; Source    M   X   Instruction       Interpretation
08:C72E   8   8   LDA #$00
08:C730   8   8   TAY
08:C731   8   8   REP #$10
08:C733   8  16   LDX $3E
08:C735   8  16   LDA $0001,X
08:C738   8  16   CMP #$04          ; Mode four sets the provisional pair to four and four.
08:C73A   8  16   BNE $08:C745
08:C73C   8  16   STA $01
08:C73E   8  16   STA $02
08:C740   8  16   LDA #$30
08:C742   8  16   STA $35           ; Also set the bit timer to 48.
08:C744   8  16   INY
08:C745   8  16   SEP #$10
08:C747   8   8   TYA               ; TYA sets Z for the calling phase. Y is one on the disabled path.
08:C748   8   8   RTS
```

### 08:C51F

Natural vibration expiry is a separate case.

```asm
; Source    M   X   Instruction       Interpretation
08:C51F   8   8   LDA #$04
08:C521   8   8   STA $01
08:C523   8   8   STA $02           ; Role four survives when the common tail sees a healthy hub. That releases the bit next visit.
08:C525   8   8   RTS
```

### 08:C349

Mode four can mean either immediate release or waiting for the base.

```asm
; Source    M   X   Instruction       Interpretation
08:C349   8   8   LDA $02
08:C34B   8   8   BNE $08:C362      ; Nonzero role skips all base reads.
08:C34D   8   8   JSR $C749         ; Signal one requests submission.
08:C350   8   8   REP #$10
08:C352   8  16   LDX $3C
08:C354   8  16   LDA $0011,X
08:C357   8  16   STA $11
08:C359   8  16   LDA $003B,X       ; Re-read the base after the redraw check. The released base still has its terminal signal.
08:C35C   8  16   SEP #$10
08:C35E   8   8   CMP #$02
08:C360   8   8   BNE $08:C366      ; Retain this slot until signal two.
08:C362   8   8   JSL $02D933       ; Release the projectile record.
08:C366   8   8   RTS
```

### 08:C607

A collapsing shaft requires one more dispatch than a waiting hub.

```asm
; Source    M   X   Instruction       Interpretation
08:C607   8   8   JSR $C749
08:C60A   8   8   REP #$10
08:C60C   8  16   LDX $3C
08:C60E   8  16   LDA $003B,X       ; On the same terminal signal as the hub, switch modes instead of releasing.
08:C611   8  16   SEP #$10
08:C613   8   8   CMP #$02
08:C615   8   8   BNE $08:C61D
08:C617   8   8   LDA #$04
08:C619   8   8   STA $01
08:C61B   8   8   STA $02           ; The nonzero role causes release on the following visit.
08:C61D   8   8   RTS
```

### 07:F0F8

The enemy sweep sees the dead hub after all projectile slots.

```asm
; Source    M   X   Instruction       Interpretation
07:F0F8   8   8   REP #$10
07:F0FA   8  16   LDX $3E
07:F0FC   8  16   LDA $0011,X
07:F0FF   8  16   STA $11
07:F101   8  16   LDA $0001,X
07:F104   8  16   CMP #$04          ; Test the hub mode through the base's +$3E link.
07:F106   8  16   BNE $07:F112
07:F108   8  16   LDA #$60
07:F10A   8  16   STA $36           ; Initialize the 96-visit base count without decrementing on the damaging visit.
07:F10C   8  16   LDA #$04
07:F10E   8  16   STA $01
07:F110   8  16   STA $02
07:F112   8  16   SEP #$10
07:F114   8   8   RTS
```

### 07:F0E3

The final base visit posts a persistent signal.

```asm
; Source    M   X   Instruction       Interpretation
07:F0E3   8   8   JSR $F159         ; The blink routine decrements the counter after setting the redraw signal.
07:F0E6   8   8   LDA $36
07:F0E8   8   8   BNE $07:F0F2
07:F0EA   8   8   LDA #$02
07:F0EC   8   8   STA $3B           ; Publish two when the counter reaches zero.
07:F0EE   8   8   JSL $02D917       ; Release the enemy record. The projectile sweep will read +$3B on the next visit.
07:F0F2   8   8   RTS
```

## Sources

- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-actor-drill-waying.md`
- `docs/parity/native-code/x3/x3-shared-02d5da.md`
- `XSharp.Enemies.X3/Enemies/Functional/DrillWaying.cs`
- `XSharp/Engine/Entities/SnesObjectPoolController.cs`
- `XSharp.Tests/X3DrillWayingReviewTests.cs`

## Open questions

- Regression. test_x3_drill_shaft.release_rows starts at stage 7 marker 10. Two synthetic overlapping weapon records at $10D8 and $1118 supply columns zero and two. The projectile and enemy sweeps run in the original order. The first hit leaves 12 of 15 HP at k−1. The second hits on k0. The tests set no dead flags or interrupted states.
- The hub usually occupies $1318 and the bit $1358. Reserving $1318 during setup only reverses those roles. The lower bit initializes one visit later. Delay both hits by one to move a spin marker across the interruption. Only the lower bit with that delay writes Y on k0. A higher bit with the same delay already moved at k−1.
- The bit, hub and shaft consume signal one from the preceding base sweep. On k96 the base is released. On k97 both hub and bit release, raising the free count from five to seven. On k98 the shaft releases the last slot. Without hits the bit alone releases on absolute visit 89, or 90 when initialized later.
- XSharp. DrillWaying.AdvanceBit applies spin before testing Disabled. DrillWayingPart.Retire relinquishes the bit on its next visit. The managed comparison native_x3_drill_release.py measures k1 for a higher bit and k2 for a lower one. The slot discrepancy lasts 96 or 95 visits. This tests ordered overlaps and release, leaving projectile flight, actual player input, drop effects and room transitions unmeasured.
