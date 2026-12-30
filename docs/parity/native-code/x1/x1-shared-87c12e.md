# X1 — The first rising deck step moves the player two pixels

X1 USA v1.0, $87:C12E at headerless file offset $03C12E. Count the real capture at (6208,354) as visit zero. The integer player Y is 339 through visit 16. The next visit first changes it to 338 during contact and then to 337 during carry. The moving deck is at 351. The centered rider remains 14 pixels above it through the end of the route.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor direct page | +$22 | 2 | Integer X before dispatch. | `80:D54A`, `82:C714` |
| Actor direct page | +$24 | 2 | Integer Y before dispatch. | `80:D54E`, `82:C720` |
| Actor direct page | +$20 | 2 | Current collision rectangle. | `87:C12E` |
| Actor direct page | +$33 | 2 | Saved deck Y, then duration in its low byte. | `87:C14F`, `87:C157` |
| Low WRAM | $0BB0 | 2 | Integer Y of the rider. | `87:C151`, `82:C723`, `82:C726` |
| Low WRAM | $1E5E | 2 | Left bound. | `87:C133` |
| Low WRAM | $1E60 | 2 | Right bound. | `87:C139` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `87:C11A` | `33 A3 84` | encoded | `84:A333` | `87:C119` | Start the shake. |
| `87:C11E` | `EA 8E 84` | encoded | `84:8EEA` | `87:C11D` | Advance the folding sequence. |
| `87:C141` | `15 C2` | `87` | `87:C215` | `87:C140` | Set initial velocity. |
| `87:C15C` | `15 C2` | `87` | `87:C215` | `87:C15B` | Select replacement velocity. |
| `87:C16D` | `0A 82 82` | encoded | `82:820A` | `87:C16C` | Integrate the deck position. |
| `87:C108` | `0E C1` | `87` | `87:C10E` | `87:C105` | Start folding. |
| `87:C10A` | `1D C1` | `87` | `87:C11D` | `87:C105` | Continue folding. |
| `87:C10C` | `57 C1` | `87` | `87:C157` | `87:C105` | Move. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D546

The normal actor dispatcher records the position before movement.

```asm
; Source    M   X   Instruction       Interpretation
80:D546   8   8   REP #$20
80:D548  16   8   LDA $05
80:D54A  16   8   STA $22           ; Current X becomes the earlier reference X.
80:D54C  16   8   LDA $08
80:D54E  16   8   STA $24           ; Current Y becomes the earlier reference Y.
```

### 87:C103

Select the folding or movement routine.

```asm
; Source    M   X   Instruction       Interpretation
87:C103   8   8   LDX $03
87:C105   8   8   JMP ($C108,X)     ; Three even offsets.
```

### 87:C10E

The last folding call switches rectangles after the contact test.

```asm
; Source    M   X   Instruction       Interpretation
87:C10E   8   8   LDA #$02
87:C110   8   8   STA $03           ; Advance the inner state.
87:C112   8   8   LDA #$10
87:C114   8   8   TRB $0BB9         ; Change the player priority bit.
87:C117   8   8   LDA #$10
87:C119   8   8   JSL $84A333       ; Set the vertical shake duration.
87:C11D   8   8   JSL $848EEA       ; Tick before checking the marker.
87:C121   8   8   LDX $0F
87:C123   8   8   BPL $87:C143      ; Visits one through fifteen still position the player from the table.
87:C125   8   8   LDA #$04
87:C127   8   8   STA $03           ; Visit 16 selects motion.
87:C129   8   8   REP #$20
87:C12B  16   8   LDA #$D2A0
87:C12E  16   8   STA $20           ; Install $D2A0 in place of $D29C.
87:C130  16   8   LDA #$1760
87:C133  16   8   STA $1E5E         ; Lock the left camera bound to 5984.
87:C136  16   8   LDA #$1760
87:C139  16   8   STA $1E60         ; Lock the right camera bound to the same value.
87:C13C  16   8   SEP #$20
87:C13E   8   8   STZ $35
87:C140   8   8   JMP $C215         ; Load the first route row without moving yet.
```

### 87:C143

Initial offsets from the saved Y of 352.

```asm
; Source    M   X   Instruction       Interpretation
87:C143   8   8   REP #$21
87:C145  16   8   LDA $D2A4,X
87:C148  16   8   AND #$00FF        ; Keep only one byte of the indexed word.
87:C14B  16   8   EOR #$FFFF
87:C14E  16   8   INC A
87:C14F  16   8   ADC $33           ; Subtract 0, 5, 9 or 13 from the saved coordinate.
87:C151  16   8   STA $0BB0         ; Visits 12 through 15 write 339. Visit 16 leaves it alone.
87:C154  16   8   SEP #$20
87:C156   8   8   RTS
```

### 87:C157

Predecrement the duration and install a replacement on expiry.

```asm
; Source    M   X   Instruction       Interpretation
87:C157   8   8   DEC $33
87:C159   8   8   BNE $87:C16C      ; The first nonzero case is visit 17.
87:C15B   8   8   JSR $C215         ; Select the next row on visits 80, 160 and 228.
87:C15E   8   8   BPL $87:C16C      ; The final negative row skips motion on visit 228.
87:C160   8   8   LDA #$40
87:C162   8   8   STA $0C11
87:C165   8   8   LDA #$04
87:C167   8   8   STA $02           ; Select arrival.
87:C169   8   8   STZ $03
87:C16B   8   8   RTS
```

### 87:C16C

Move after contact.

```asm
; Source    M   X   Instruction       Interpretation
87:C16C   8   8   JSL $82820A       ; Subtract one pixel from Y on 17 through 79, move left twice as fast on 80 through 159, then rise one pixel on 160 through 227.
87:C170   8   8   RTS
```

### 82:C70E

Apply the integer displacement to the corrected player.

```asm
; Source    M   X   Instruction       Interpretation
82:C70E   8   8   PHP
82:C70F   8   8   REP #$20
82:C711  16   8   LDA $05
82:C713  16   8   SEC
82:C714  16   8   SBC $22           ; Subtract the pre-dispatch actor X.
82:C716  16   8   CLC
82:C717  16   8   ADC $0BAD
82:C71A  16   8   STA $0BAD         ; The centered rider tracks X through the full horizontal segment.
82:C71D  16   8   LDA $08
82:C71F  16   8   SEC
82:C720  16   8   SBC $24           ; The new Y minus the snapshot is negative one on the first moving visit.
82:C722  16   8   CLC
82:C723  16   8   ADC $0BB0         ; The player is already at 338 from the preceding overlap.
82:C726  16   8   STA $0BB0         ; The second store on 17 writes 337.
82:C729  16   8   SEP #$20
82:C72B   8   8   PLP
```

### 82:C72C

Long return after restoration of byte widths.

```asm
; Source    M   X   Instruction       Interpretation
82:C72C   8   8   RTL               ; The actor continues to the visibility test.
```

## Sources

- `docs/parity/native-code/x1/x1-shared-87c242.md`
- `docs/parity/native-code/x1/x1-shared-849ff2.md`
- `docs/parity/native-code/x1/x1-actor-28.md`
- `tools/parity/test_x1_banks07_08.py`
- `tools/parity/test_x1_boarding_overlap.py`

## Open questions

- A17. Independent stage 05 actor dispatches with D $0E68, DB $86 and the original event 97 coordinates (5632,208). Give the player the standing rectangle $A552 and 16 HP for the centered run. The dispatcher snapshots the body position on each call. The test clears the work count and leaves contact, descent, carry and route updates to the CPU. No injected latch or contact hook. These calls omit player updates, terrain, the outer scheduler and presentation.
- The control from the first overlap counts 230 calls including visit zero. Visit 17 has both Y writes. Visit 18 keeps 337 during contact and changes it to 336 during carry. On 227 the deck and player are at (6048,221) and (6048,207). Visit 229 changes both vertical camera limits to 47. The test stops before the opening commands.
- Comparison with XSharp 999a448e642383ac27becbd99b747a622864db12, XSharp.Bosses.X1/EagleBoarding.cs and XSharp.Tests/X1AirportRoutesTests.cs. X1AirportRoutesTests.cs line 270 expects the rider at deck Y minus 13 from visit 12 through 410. EagleBoarding.cs lines 121 through 124 add only the movement delta after folding. The centered CPU case agrees through 16. At 17 it gives 337 where the managed test expects 338, then 207 against 208 at 227. The earlier isolated folding test hooks the contact service and checks player Y only through 16.
- An independent .NET 9 run of the matching 999a448e actor confirms this offset through 228. Use the CommonEnemyIntegrationTests player in an empty fixture with the encounter hold, deck at (6208,352), player at (6208,339), phase Moving and first delay 64. Tick only the actor. The managed player reaches Y 338 on 17 and 208 on 227. The local fixture lacked Airport.Programs.bin, so this comparison begins after folding. It does not measure a complete engine scene.
