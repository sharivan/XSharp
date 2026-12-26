# X2 — Rabbit Ride Armor terminal flashes, forced ejection and retirement

Entry `$03:899A` at file offset `$01899A` in the unheadered image. The $03:80F4 call follows the ordinary action, terrain and rider update. D=$0CC8, DBR=$06, byte A and indices, decimal clear. A lethal hit sets +$10 bit seven and initializes +$32 and +$47 to 30 before the first countdown call. Decrement +$32 first. At zero reload the old +$47, then reduce +$47. The thirty intervals are 30, 30, 29 through 2. On active update 494 the new +$3E offset two dispatches immediately through $03:89B3. Mounted ejection and the seventeen-request fragment sequence occur on that update. Stage four of this local sequence precedes the switch to outer phase four by another thirty updates.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Rabbit at $0CC8 | $01 | 1 | Outer phase, set to four on late update thirty. | `03:89F6` |
| Rabbit at $0CC8 | $0B | 1 | Unsigned offset fixed at ejection or empty destruction. | `03:89D9`, `03:89FB` |
| Rabbit at $0CC8 | $0E | 1 | Display byte cleared on entry to the fragment path. | `03:89DF` |
| Rabbit at $0CC8 | $10 | 1 | Terminal sign, mounted bit six and suppression bit two. | `03:899A`, `03:89D0`, `03:89DD` |
| Rabbit at $0CC8 | $11 | 1 | Palette bits cleared on each flash. The fragment callback reconstructs the attribute. | `03:89A4`, `03:89C8` |
| Rabbit at $0CC8 | $26 | 1 | Regular display timer reused as a long nonzero interval. | `03:89CC` |
| Rabbit at $0CC8 | $2C | 1 | Thirty-update delay set at $03:89E3. | `03:89EC` |
| Rabbit at $0CC8 | $32 | 1 | Remaining interval, reloaded before lowering the next period. | `03:899E`, `03:89A8` |
| Rabbit at $0CC8 | $33 | 1 | Facing merged into attributes and read through the high byte of word +$32. | `03:89C6`, `03:8A00` |
| Rabbit at $0CC8 | $3E | 1 | Local destructive callback offset zero, two or four. | `03:89B0`, `03:89B3`, `03:89C0` |
| Rabbit at $0CC8 | $47 | 1 | Countdown reload and remaining number of flashes. | `03:89A6`, `03:89AA` |
| Low WRAM | $0000 | 9 | Two signed offsets, two spread masks and a frame mask. | `03:8A0C`, `03:8A0F`, `03:8A15`, `03:8A18`, `03:8A1F` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `03:89B8` | `EB 89` | `03` | `03:89EB` | `03:89B5` | Ordinary no-op. |
| `03:89BA` | `BE 89` | `03` | `03:89BE` | `03:89B5` | Immediate ejection and fragments. |
| `03:89BC` | `EC 89` | `03` | `03:89EC` | `03:89B5` | Periodic attempts and delayed retirement. |
| `03:89D5` | `B4 87` | `03` | `03:87B4` | `03:89D4` | Launch the player through the common exit before the fragment requests. |
| `03:89F1` | `F0 E0 08` | encoded | `08:E0F0` | `03:89F0` | Send the final centered effect request. |
| `03:8A23` | `13 D8 00` | encoded | `00:D813` | `03:8A22` | Require camera-relative X in [−64,320) and Y in [−64,288). |
| `03:8A29` | `0B E1 08` | encoded | `08:E10B` | `03:8A28` | Apply the shared effect routine with its own frame gates. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 03:899A

Shrinking lethal interval.

```asm
; Source    M   X   Instruction       Interpretation
03:899A   8   8   LDA $10
03:899C   8   8   BPL $03:89B2      ; Bit seven clear leaves all counters alone.
03:899E   8   8   DEC $32           ; Count the first hit visit as interval time.
03:89A0   8   8   BNE $03:89B2
03:89A2   8   8   LDA #$0E
03:89A4   8   8   TRB $11           ; Clear the attribute palette bits when a flash is due.
03:89A6   8   8   LDA $47
03:89A8   8   8   STA $32           ; Copy the old reload before decrementing it.
03:89AA   8   8   DEC $47
03:89AC   8   8   BNE $03:89B2      ; The final reload writes one, which will never be counted down.
03:89AE   8   8   LDA #$02
03:89B0   8   8   STA $3E           ; Enable the first destructive callback before the late dispatch.
03:89B2   8   8   RTS
```

### 03:89B3

Three word pointers in bank $03.

```asm
; Source    M   X   Instruction       Interpretation
03:89B3   8   8   LDX $3E           ; Read the even offset as a byte with no scaling.
03:89B5   8   8   JMP ($89B8,X)     ; The indexed jump returns to $03:8109 on RTS.
```

### 03:89BE

First destructive visit. The existing fragment sequence continues at $03:89E1.

```asm
; Source    M   X   Instruction       Interpretation
03:89BE   8   8   LDA #$04
03:89C0   8   8   STA $3E           ; Switch to the late countdown before any calls.
03:89C2   8   8   LDA $7F8325       ; Rebuild the attribute from long WRAM and facing.
03:89C6   8   8   ORA $33
03:89C8   8   8   STA $11
03:89CA   8   8   LDA #$FF
03:89CC   8   8   STA $26           ; Set the ordinary display timer to $FF. Its pre-action decrement still runs later.
03:89CE   8   8   LDA #$0D          ; The empty branch keeps the displacement parameter thirteen.
03:89D0   8   8   BIT $10
03:89D2   8   8   BVC $03:89D9      ; V comes from the current mount bit.
03:89D4   8   8   JSR $87B4         ; Launch the player through the common exit before the fragment requests.
03:89D7   8   8   LDA #$00
03:89D9   8   8   STA $0B           ; After ejection use zero. The double-tap recognizer has already stopped using this byte.
03:89DB   8   8   LDA #$04
03:89DD   8   8   TSB $10           ; Suppress normal submission.
03:89DF   8   8   STZ $0E           ; Clear the display byte, then set +$2C=30 and dispatch the two fragment groups.
```

### 03:89EB

No local destruction active.

```asm
; Source    M   X   Instruction       Interpretation
03:89EB   8   8   RTS               ; Return immediately.
```

### 03:89EC

Thirtieth late update.

```asm
; Source    M   X   Instruction       Interpretation
03:89EC   8   8   DEC $2C           ; The first decrement occurs on the update following the fragments.
03:89EE   8   8   BNE $03:89F9      ; Counts 29 through one use the inner camera path.
03:89F0   8   8   JSL $08E0F0       ; Send the final centered effect request.
03:89F4   8   8   LDA #$04
03:89F6   8   8   STA $01           ; Schedule phase four. The header is still active this visit.
03:89F8   8   8   RTS
```

### 03:89F9

Periodic effect arguments and inner camera gate.

```asm
; Source    M   X   Instruction       Interpretation
03:89F9   8   8   REP #$20
03:89FB  16   8   LDA $0B
03:89FD  16   8   AND #$00FF        ; Isolate the low byte displacement.
03:8A00  16   8   BIT $32           ; Word BIT exposes facing through +$33 bit six.
03:8A02  16   8   BVC $03:8A08
03:8A04  16   8   EOR #$FFFF        ; Negate on facing $40.
03:8A07  16   8   INC A
03:8A08  16   8   SEC
03:8A09  16   8   SBC #$000D        ; Subtract thirteen. Former riders get −13, empty armor gets zero or −26.
03:8A0C  16   8   STA $0000         ; Write the X displacement to absolute scratch and zero the Y displacement.
03:8A0F  16   8   STZ $0002
03:8A12  16   8   LDA #$001F
03:8A15  16   8   STA $0004         ; Set each spread mask to 31.
03:8A18  16   8   STA $0006
03:8A1B  16   8   SEP #$20
03:8A1D   8   8   LDA #$07
03:8A1F   8   8   STA $0008         ; Set the frame mask to seven.
03:8A22   8   8   JSL $00D813       ; Require camera-relative X in [−64,320) and Y in [−64,288).
03:8A26   8   8   BCS $03:8A2C      ; Carry set skips only this periodic attempt.
03:8A28   8   8   JSL $08E10B       ; Apply the shared effect routine with its own frame gates.
03:8A2C   8   8   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-pool-f90d-19.md`
- `docs/parity/native-code/x2/x2-shared-038ab1.md`
- `XSharp.Enemies.X2/Enemies/Functional/RideroidG.cs`
- `XSharp/Engine/Entities/Player.cs`
- `XSharp/Engine/Entities/IPlayerVehicle.cs`
- `docs/parity/native-code/x2/x2-shared-038b11.md`
- `docs/parity/native-code/x2/x2-shared-038b7c.md`
- `docs/parity/native-code/x2/x2-actor-rideroid-g.md`
- `tools/parity/test_x2_bank03_rabbit.py`

## Open questions

- The lethal test starts from the stage 6 empty armor after boarding and the player action change. HP 2 and power 2 produce exactly $80 at $0CEF. The first vehicle update leaves +$32=29, +$47=30. Visit 493 ends at 1 and 1. On 494 display submission is still attempted before +$0E clears and the player receives command $86. At 524 the source is still allocated with outer phase four. Only visit 525 clears the slot header. The nonlethal HP 3 control never starts this timer.
- The late calls use the inner camera test independently of the outer one. A relative X of 320 or Y of 288 suppresses the periodic request. The test checks the exact argument block for both empty facings. The final call uses a distinct fixed effect route. These are active singleton visits with the camera kept in range. Freeze, early camera removal and shared allocation pressure can shorten or extend the wall-clock sequence.
- RideroidG uses enemy controller timing and its own break path. The player vehicle skips the additional two ID $37 calls seen at $03:9CB0 for the occupied enemy. An engine comparison should record the player launch, fragment requests, phase switch and slot clearance separately. Effect lifetimes and pixel output remain open.
