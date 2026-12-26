# X2 — Ride Chaser post-action terrain pass, rider synchronization and blink gates

Entry `$02:A0B1` at file offset `$0120B1` in the unheadered image. The stage 7 type 1 ID $35 request produces the singleton at D=$0CC8. With DBR=$06, decimal clear, A and indices eight bits, the active $02:A074 path saves the preceding contact union in +$19 before local action dispatch at $02:A0AE. The return at $02:A0B1 resolves terrain and mirrors integer coordinates while mounted. Only then does it check prior side contact, constrain vehicle X, service the two timers and choose a submission path by parity. The $02:A48D entry doubles as the fallthrough from mounting at $02:A43C. The initial successful boarding visit synchronizes twice.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Ride Chaser | $05 | 2 | Integer X after terrain and again after the late bounds correction. | `02:A493`, `02:A64F`, `02:A661`, `02:A675` |
| Ride Chaser | $08 | 2 | Integer Y for the rider, independent of both fraction bytes. | `02:A498` |
| Ride Chaser | $0F | 1 | Bit six of the animation marker reverses the facing projection. | `02:A49F` |
| Ride Chaser | $10 | 1 | Bit six selects mounted synchronization and blink writes. | `02:A48D`, `02:A7AD` |
| Ride Chaser | $11 | 1 | Lower six attribute bits survive the facing merge. | `02:A0C8`, `02:A0CE` |
| Ride Chaser | $26 | 1 | Late display countdown with odd effect visits and a live expiry reset. | `02:A0DF`, `02:A796`, `02:A79A`, `02:A7B1` |
| Ride Chaser | $27 | 1 | Damage sign flag cleared after the mirror step. | `02:A0C6` |
| Ride Chaser | $2C | 1 | Second contact byte reset before new terrain sampling. | `02:A0B1` |
| Ride Chaser | $30 | 1 | Latch cleared on countdown expiry with nonzero player HP. | `02:A7AA` |
| Ride Chaser | $33 | 1 | Facing byte shared by the attribute merge and rider projection. | `02:A0CC`, `02:A4A3` |
| Ride Chaser | $35 | 2 | Current grade followed by its preceding value. | `02:A0B7`, `02:A0B9`, `02:A0BF` |
| Low WRAM | $0000 | 2 | Right screen edge scratch, valid only during this bounds test. | `02:A64C`, `02:A655` |
| Low WRAM | $09DD | 2 | Player integer X before the vehicle clamp. | `02:A495` |
| Low WRAM | $09E0 | 2 | Player integer Y after the terrain pass. | `02:A49A` |
| Low WRAM | $09E6 | 1 | Player display byte. Odd mounted counts write one then zero. | `02:A7A7`, `02:A7B7`, `02:A7BD` |
| Low WRAM | $09FF | 1 | Low seven player HP bits gate expiry stores. | `02:A79E` |
| Low WRAM | $0A41 | 1 | Projected rider direction, including marker reversal. | `02:A4A5` |
| Low WRAM | $1E66 | 2 | Left screen origin limit. | `02:A669`, `02:A66E` |
| Low WRAM | $1E68 | 2 | Right screen origin limit. | `02:A645`, `02:A65A` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `02:A0B4` | `5E CD 08` | encoded | `08:CD5E` | `02:A0B3` | Resolve current foreground contact and related position corrections. |
| `02:A0BC` | `FA D6 08` | encoded | `08:D6FA` | `02:A0BB` | Classify current +$2E. Zero material produces grade four. |
| `02:A0C2` | `8D A4` | `02` | `02:A48D` | `02:A0C1` | Update mounted rider before either camera limit is applied. |
| `02:A0D1` | `A5 A6` | `02` | `02:A6A5` | `02:A0D0` | Prior side contact in +$19 bits 0 or 1 selects outer phase four and clears action. |
| `02:A0D4` | `43 A6` | `02` | `02:A643` | `02:A0D3` | Limit only vehicle integer X. |
| `02:A0D7` | `96 A7` | `02` | `02:A796` | `02:A0D6` | Decrement +$26 and handle expiry. |
| `02:A0DA` | `10 A8` | `02` | `02:A810` | `02:A0D9` | Process the separate +$3E and +$3F pair documented with weapon $25. |
| `02:A0DD` | `AD A7` | `02` | `02:A7AD` | `02:A0DC` | Apply the surviving countdown to the mounted player. |
| `02:A0E5` | `59 D8 00` | encoded | `00:D859` | `02:A0E4` | Tail into the shared submission path on even counts including zero. |
| `02:A0E9` | `C1 A7` | `02` | `02:A7C1` | `02:A0E8` | Try the additional $31 effect at counts of at least 100. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 02:A0B1

Vehicle callback return, terrain refresh and prior-contact decision.

```asm
; Source    M   X   Instruction       Interpretation
02:A0B1   8   8   STZ $2C           ; Clear the second contact byte after +$19 captured both old bytes.
02:A0B3   8   8   JSL $08CD5E       ; Resolve current foreground contact and related position corrections.
02:A0B7   8   8   LDA $35           ; Age the previous terrain grade before installing its replacement.
02:A0B9   8   8   STA $36
02:A0BB   8   8   JSL $08D6FA       ; Classify current +$2E. Zero material produces grade four.
02:A0BF   8   8   STA $35
02:A0C1   8   8   JSR $A48D         ; Update mounted rider before either camera limit is applied.
02:A0C4   8   8   LDA #$80
02:A0C6   8   8   TRB $27           ; Acknowledge the sign bit of the vehicle health byte without changing the magnitude.
02:A0C8   8   8   LDA $11
02:A0CA   8   8   AND #$3F          ; Retain the low six attribute bits, then merge the facing value.
02:A0CC   8   8   ORA $33
02:A0CE   8   8   STA $11
02:A0D0   8   8   JSR $A6A5         ; Prior side contact in +$19 bits 0 or 1 selects outer phase four and clears action.
```

### 02:A0D3

Sequential timer calls and even submission.

```asm
; Source    M   X   Instruction       Interpretation
02:A0D3   8   8   JSR $A643         ; Limit only vehicle integer X.
02:A0D6   8   8   JSR $A796         ; Decrement +$26 and handle expiry.
02:A0D9   8   8   JSR $A810         ; Process the separate +$3E and +$3F pair documented with weapon $25.
02:A0DC   8   8   JSR $A7AD         ; Apply the surviving countdown to the mounted player.
02:A0DF   8   8   LDA $26
02:A0E1   8   8   LSR A             ; Put the low bit of the post-decrement value into C.
02:A0E2   8   8   BCS $02:A0E8
02:A0E4   8   8   JML $00D859       ; Tail into the shared submission path on even counts including zero.
```

### 02:A0E8

Odd counts skip the shared submission.

```asm
; Source    M   X   Instruction       Interpretation
02:A0E8   8   8   JSR $A7C1         ; Try the additional $31 effect at counts of at least 100.
02:A0EB   8   8   RTL               ; Return to the singleton caller with byte widths.
```

### 02:A13E

Common boarding callback return.

```asm
; Source    M   X   Instruction       Interpretation
02:A13E   8   8   RTS               ; Failed eligibility or successful pose selection at $02:A13B both rejoin $02:A0B1.
```

### 02:A48D

Common sync also falls through from the boarding path after it sets bit six.

```asm
; Source    M   X   Instruction       Interpretation
02:A48D   8   8   BIT $10           ; Memory BIT exposes the mounted bit in V.
02:A48F   8   8   BVC $02:A4A8      ; When clear skip all three player stores.
02:A491   8   8   REP #$20          ; Only the next two coordinate transfers need word A.
02:A493  16   8   LDA $05
02:A495  16   8   STA $09DD         ; Copy integer X, preserving $09DC.
02:A498  16   8   LDA $08
02:A49A  16   8   STA $09E0         ; Copy integer Y, preserving $09DF.
02:A49D  16   8   SEP #$20
02:A49F   8   8   LDA $0F           ; Isolate animation marker bit six.
02:A4A1   8   8   AND #$40
02:A4A3   8   8   EOR $33           ; Toggle the vehicle direction only for the marked animation phase.
02:A4A5   8   8   STA $0A41         ; Player-facing byte can switch before the physical turn ends.
02:A4A8   8   8   RTS               ; Return with A and indices narrow. X and Y are untouched.
```

### 02:A643

Two N-based camera tests in right then left order.

```asm
; Source    M   X   Instruction       Interpretation
02:A643   8   8   REP #$20          ; Make A wide for the entire pair.
02:A645  16   8   LDA $1E68
02:A648  16   8   CLC
02:A649  16   8   ADC #$0100        ; Construct the right screen edge from its reference plus 256.
02:A64C  16   8   STA $0000         ; Absolute scratch word at $0000, outside the direct page.
02:A64F  16   8   LDA $05
02:A651  16   8   CLC
02:A652  16   8   ADC #$0010
02:A655  16   8   CMP $0000         ; Compare X+16 with the right edge, testing N on the 16-bit difference.
02:A658  16   8   BMI $02:A663
02:A65A  16   8   LDA $1E68
02:A65D  16   8   CLC
02:A65E  16   8   ADC #$00F0
02:A661  16   8   STA $05           ; Write right reference plus 240 even at equality.
02:A663  16   8   LDA $05
02:A665  16   8   SEC
02:A666  16   8   SBC #$0010        ; Read the resulting X and subtract 16.
02:A669  16   8   CMP $1E66
02:A66C  16   8   BPL $02:A677      ; Nonnegative difference from the left reference also accepts equality.
02:A66E  16   8   LDA $1E66
02:A671  16   8   CLC
02:A672  16   8   ADC #$0010
02:A675  16   8   STA $05           ; Write left reference plus 16. The fractional byte is unchanged.
02:A677  16   8   SEP #$20          ; Restore byte A. The signed interpretation assumes ordinary stage coordinate differences.
02:A679   8   8   RTS
```

### 02:A796

Countdown expiry checks living HP independently of mount status.

```asm
; Source    M   X   Instruction       Interpretation
02:A796   8   8   LDA $26
02:A798   8   8   BEQ $02:A7AC      ; Keep an inactive counter at zero.
02:A79A   8   8   DEC $26           ; Only 1 to 0 reaches the masked HP check.
02:A79C   8   8   BNE $02:A7AC
02:A79E   8   8   LDA $09FF
02:A7A1   8   8   AND #$7F          ; The player health sign flag alone cannot authorize the reset.
02:A7A3   8   8   BEQ $02:A7AC
02:A7A5   8   8   LDA #$01
02:A7A7   8   8   STA $09E6         ; Set player display byte to one.
02:A7AA   8   8   STZ $30           ; Clear the local latch only on live expiry.
02:A7AC   8   8   RTS
```

### 02:A7AD

Blink phase uses the updated countdown.

```asm
; Source    M   X   Instruction       Interpretation
02:A7AD   8   8   BIT $10
02:A7AF   8   8   BVC $02:A7C0      ; V clear leaves the separate rider byte alone.
02:A7B1   8   8   LDA $26
02:A7B3   8   8   BEQ $02:A7C0      ; Zero also leaves the byte as the expiry routine set it.
02:A7B5   8   8   LDX #$01
02:A7B7   8   8   STX $09E6         ; Start visible for every nonzero mounted count. X becomes one.
02:A7BA   8   8   LSR A             ; Transfer countdown parity to carry.
02:A7BB   8   8   BCC $02:A7C0
02:A7BD   8   8   STZ $09E6         ; An odd value causes a second store, this time zero.
02:A7C0   8   8   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-pool-f653-35.md`
- `docs/parity/native-code/x2/x2-pool-f90d-24.md`
- `docs/parity/native-code/x2/x2-pool-f90d-25.md`
- `docs/parity/native-code/x2/x2-shared-02a305.md`
- `docs/parity/native-code/x2/x2-shared-02a381.md`
- `docs/parity/native-code/x2/x2-shared-02a4ca.md`
- `docs/parity/native-code/x2/x2-shared-02a5e3.md`
- `docs/parity/native-code/x2/x2-shared-02a6b2.md`
- `docs/parity/native-code/x2/x2-shared-02a82b.md`
- `docs/parity/native-code/x2/x2-pool-f653-31.md`
- `docs/parity/native-code/x2/x2-actor-road-rider.md`
- `docs/enemies/native/review/X2-RoadRider.md`
- `XSharp.Enemies.X2/Enemies/Functional/RoadRiderMotion.cs`
- `XSharp/Engine/Entities/IPlayerVehicle.cs`
- `XSharp.Tests/PlayerVehiclePhysicsTests.cs`
- `tools/parity/test_x2_bank02_vehicle.py`

## Open questions

- The test seeds both real requests at $29:ED49 and $29:EEE2 in an available $1818 slot, maps stage 7 terrain, places the player at each origin with HP=16, and runs $00:D008 then the vehicle slice $00:CE92 through the call returning to $00:CE9F. Visit zero settles three pixels lower. Visit one initializes idle. Visit two installs descriptor $B2F8 and action 2. The trace records two $02:A49F visits then one on visit three. Neither player subpixel byte changes.
- With synthetic bounds $1E66=96 and $1E68=320, integer X=111 and 561 reach the rider unchanged but become 112 and 560 in the vehicle. Right equality stores and left equality skips. Initial timer 101 becomes 100 and submits. Initial 102 becomes 101, skips submission and allocates type 1 ID $31 using two RNG draws when the slot is free. This isolates the late call. Damage processing upstream can schedule another effect.
- IPlayerVehicle exposes ReadRiderInput and RiderDetached. The RoadRider review limits that enemy implementation to the unmounted speed column. The distinct player Ride Chaser still needs a comparison of integer mirroring, the late camera clamp and two independent display gates. Neither the synthetic bounds nor the seeded overlap prove a particular scrolling route or final rendered pixels.
