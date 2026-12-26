# X1 — Intro passenger, post-integration limit and release after the landing

X1 USA v1.0, $83:D68E at headerless file offset $01D68E. The clamp timer promotes actor $32 to action $24. The airborne branch subtracts gravity before motion and limits the stored rate afterward. Floor is sampled before motion, so the landing branch runs one visit after first contact. The two final holds are 176 and 60 passenger visits. A coupled CPU test reproduces all 417 gameplay updates after the allocation sample in passenger.csv.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Group $52 at $AF:C600 | +$0006 | 2 | Selector $03. Add the word to the group base for $AF:C66E. Initial duration 8, marker $80 and image $0C. | `83:D663`, `83:D689` |
| Group $52 at $AF:C600 | +$0008 | 2 | Selector $04. Add the word to the group base for $AF:C673. Initial duration 2, marker $00 and image $10. | `83:D663`, `83:D689` |
| D = passenger at $0EA8 during the coupled probe | +$02 | 1 | Passenger action. | `83:CFB4` |
| D = passenger at $0EA8 during the coupled probe | +$03 | 1 | Even byte substate. | `83:D63B`, `83:D64C`, `83:D66F`, `83:D6A6`, `83:D6B7` |
| D = passenger at $0EA8 during the coupled probe | +$0F | 1 | Pose end bit. | `83:D6A0` |
| D = passenger at $0EA8 during the coupled probe | +$1C | 2 | Upward rate in 1/256 pixels. | `83:D650`, `83:D654`, `83:D697`, `83:D69B` |
| D = passenger at $0EA8 during the coupled probe | +$2B | 1 | Floor mask four. | `83:D667` |
| D = passenger at $0EA8 during the coupled probe | +$34 | 1 | Offset in the clamp correction table, later a hold timer. | `83:D0CE`, `83:D6AA`, `83:D6B1`, `83:D6BB`, `83:D6C6` |
| D = passenger at $0EA8 during the coupled probe | +$35 | 1 | Remaining clamp corrections. | `83:D0D0` |
| Low WRAM | $1F26 | 1 | Nonzero enables the CPU request. | `83:D6CA` |
| Low WRAM | $0BD8 | 1 | Additional player control byte. | `83:D6DA` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `83:D03E` | `90 D0` | `83` | `83:D090` | `83:CFB6` | Action $02. Sample the clamp. |
| `83:D060` | `3B D6` | `83` | `83:D63B` | `83:CFB6` | Action $24. Drop and landing. |
| `83:D640` | `4A D6` | `83` | `83:D64A` | `83:D63D` | Offset $00. Launch. |
| `83:D642` | `67 D6` | `83` | `83:D667` | `83:D63D` | Offset $02. Fall. |
| `83:D644` | `A0 D6` | `83` | `83:D6A0` | `83:D63D` | Offset $04. Finish landing. |
| `83:D646` | `B1 D6` | `83` | `83:D6B1` | `83:D63D` | Offset $06. First hold. |
| `83:D648` | `C6 D6` | `83` | `83:D6C6` | `83:D63D` | Offset $08. Final hold. |
| `83:D0D7` | `F1 86` | `83` | `83:86F1` | `83:D0D6` | Schedule action $24 for the next visit. |
| `83:D659` | `A2 88 80` | encoded | `80:88A2` | `83:D658` | Queue CPU command $38. |
| `83:D65F` | `18 CD` | `83` | `83:CD18` | `83:D65E` | Ask for attached effect $2C/$0C. |
| `83:D664` | `07 8F 84` | encoded | `84:8F07` | `83:D663` | Group $52 pose three. Fall through without a separate wait. |
| `83:D674` | `A2 88 80` | encoded | `80:88A2` | `83:D673` | Queue CPU command $39. |
| `83:D67E` | `3C A3 84` | encoded | `84:A33C` | `83:D67D` | Seed a ten-count shake with X = 2 and Y = 1. |
| `83:D682` | `41 CD` | `83` | `83:CD41` | `83:D681` | Request stationary effect $10/$0B. |
| `83:D685` | `6C CD` | `83` | `83:CD6C` | `83:D684` | Try the material-dependent dust pair. |
| `83:D68A` | `07 8F 84` | encoded | `84:8F07` | `83:D689` | Start selector four without advancing on this visit. |
| `83:D68F` | `74 81 82` | encoded | `82:8174` | `83:D68E` | $82:8174 subtracts low +$1E from +$1C. Both axes integrate before return. |
| `83:D6AD` | `EA 8E 84` | encoded | `84:8EEA` | `83:D6AC` | Advance even on terminal entry. The final two-count timer becomes one. |
| `83:D6C2` | `7F 88 80` | encoded | `80:887F` | `83:D6C1` | Publish CPU request $F6 with parameter 2. |
| `83:D6D3` | `A2 87 80` | encoded | `80:87A2` | `83:D6D2` | Request $24 before release. The test observes this boundary and returns immediately. |
| `83:D6D7` | `FE 9F 84` | encoded | `84:9FFE` | `83:D6D6` | Clear $0BAA, $0BAB and $0C16. |
| `83:D6E0` | `F1 86` | `83` | `83:86F1` | `83:D6DF` | Enter action four with substate zero. |
| `AF:A0F6` | `00 C6 AF` | encoded | `AF:C600` | `83:D663` | Group $52. Each selector addresses a relative word from this base. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 83:CFB4

Actor $32 in x1-actor-scrap. M8/X8, DBR $86, binary mode and D at the passenger. Return to visibility, weapon contact, recoil, body checks and terrain.

```asm
; Source    M   X   Instruction       Interpretation
83:CFB4   8   8   LDX $02           ; Even action byte. X is a byte offset.
83:CFB6   8   8   JSR ($D03C,X)     ; Short call within this program bank.
```

### 83:D0CE

End of the seven timer matches in x1-pool-f3cf-2d. The ordinary actor pass precedes the small-effect pass.

```asm
; Source    M   X   Instruction       Interpretation
83:D0CE   8   8   INC $34           ; Advance in $86:CFF3.
83:D0D0   8   8   DEC $35           ; Count remaining matches.
83:D0D2   8   8   BNE $83:D0D9
83:D0D4   8   8   LDA #$24
83:D0D6   8   8   JSR $86F1         ; Schedule action $24 for the next visit.
83:D0D9   8   8   RTS
```

### 83:D63B

Outer action already selected. Indexed JMP retains the return address from $83:CFB6.

```asm
; Source    M   X   Instruction       Interpretation
83:D63B   8   8   LDX $03           ; Read an even byte offset.
83:D63D   8   8   JMP ($D640,X)     ; Five handlers.
```

### 83:D64A

First drop visit.

```asm
; Source    M   X   Instruction       Interpretation
83:D64A   8   8   LDA #$02
83:D64C   8   8   STA $03           ; Commit airborne substate two.
83:D64E   8   8   LDA #$00
83:D650   8   8   STA $1C           ; Low byte of the rate.
83:D652   8   8   LDA #$05
83:D654   8   8   STA $1D           ; High byte completes upward +1280 in 1/256 pixels.
83:D656   8   8   LDA #$38
83:D658   8   8   JSL $8088A2       ; Queue CPU command $38.
83:D65C   8   8   LDA #$0C
83:D65E   8   8   JSR $CD18         ; Ask for attached effect $2C/$0C.
83:D661   8   8   LDA #$03
83:D663   8   8   JSL $848F07       ; Group $52 pose three. Fall through without a separate wait.
```

### 83:D667

Floor branch already described with the shared effects in x1-shared-83cd41.

```asm
; Source    M   X   Instruction       Interpretation
83:D667   8   8   LDA $2B
83:D669   8   8   BIT #$04          ; Test previous terrain result.
83:D66B   8   8   BEQ $83:D68E      ; No support yet. Integrate.
83:D66D   8   8   LDA #$04
83:D66F   8   8   STA $03           ; First supported entry.
83:D671   8   8   LDA #$39
83:D673   8   8   JSL $8088A2       ; Queue CPU command $39.
83:D677   8   8   LDX #$02
83:D679   8   8   LDY #$01
83:D67B   8   8   LDA #$0A
83:D67D   8   8   JSL $84A33C       ; Seed a ten-count shake with X = 2 and Y = 1.
83:D681   8   8   JSR $CD41         ; Request stationary effect $10/$0B.
83:D684   8   8   JSR $CD6C         ; Try the material-dependent dust pair.
83:D687   8   8   LDA #$04
83:D689   8   8   JSL $848F07       ; Start selector four without advancing on this visit.
83:D68D   8   8   RTS
```

### 83:D68E

Airborne. Unlike ordinary landing, this action leaves terrain resolution to the final response pass after RTS.

```asm
; Source    M   X   Instruction       Interpretation
83:D68E   8   8   JSL $828174       ; $82:8174 subtracts low +$1E from +$1C. Both axes integrate before return.
83:D692   8   8   REP #$20          ; Widen A alone.
83:D694  16   8   LDA #$FA80        ; Signed -1408, downward 5.5 pixels.
83:D697  16   8   CMP $1C           ; Compare the limit minus the new rate.
83:D699  16   8   BMI $83:D69D      ; N set skips the store. This is a sign test, valid for the observed nonoverflowing range.
83:D69B  16   8   STA $1C           ; Replace the stored rate. Keep the displacement already taken.
83:D69D  16   8   SEP #$20          ; Return with M8/X8.
83:D69F   8   8   RTS
```

### 83:D6A0

Landing sequence. Its terminal branch still advances, unlike ordinary landing at $83:D3B7.

```asm
; Source    M   X   Instruction       Interpretation
83:D6A0   8   8   LDA $0F           ; Read the current marker.
83:D6A2   8   8   BPL $83:D6AC      ; Nonnegative waits.
83:D6A4   8   8   LDA #$06
83:D6A6   8   8   STA $03           ; Schedule the quiet interval.
83:D6A8   8   8   LDA #$B0
83:D6AA   8   8   STA $34           ; Load 176 without decrementing.
83:D6AC   8   8   JSL $848EEA       ; Advance even on terminal entry. The final two-count timer becomes one.
83:D6B0   8   8   RTS
```

### 83:D6B1

First hold.

```asm
; Source    M   X   Instruction       Interpretation
83:D6B1   8   8   DEC $34           ; Count down modulo 256.
83:D6B3   8   8   BNE $83:D6C5      ; Return unless zero.
83:D6B5   8   8   LDA #$08
83:D6B7   8   8   STA $03           ; Select the final hold.
83:D6B9   8   8   LDA #$3C
83:D6BB   8   8   STA $34           ; Load 60.
83:D6BD   8   8   LDY #$02
83:D6BF   8   8   LDA #$F6
83:D6C1   8   8   JSL $80887F       ; Publish CPU request $F6 with parameter 2.
83:D6C5   8   8   RTS
```

### 83:D6C6

Second hold.

```asm
; Source    M   X   Instruction       Interpretation
83:D6C6   8   8   DEC $34           ; Predecrement. An artificial zero wraps to 255.
83:D6C8   8   8   BNE $83:D6E2      ; Keep control locked.
83:D6CA   8   8   LDA $001F26       ; Read the absolute long gate in bank zero.
83:D6CE   8   8   BEQ $83:D6D6      ; Zero skips the device call.
83:D6D0   8   8   LDA #$24
83:D6D2   8   8   JSL $8087A2       ; Request $24 before release. The test observes this boundary and returns immediately.
83:D6D6   8   8   JSL $849FFE       ; Clear $0BAA, $0BAB and $0C16.
83:D6DA   8   8   STZ $0BD8         ; Also clear $0BD8.
83:D6DD   8   8   LDA #$04
83:D6DF   8   8   JMP $86F1         ; Enter action four with substate zero.
```

### 83:D6E2

Hold continues.

```asm
; Source    M   X   Instruction       Interpretation
83:D6E2   8   8   RTS               ; Return to $83:CFB9.
```

## Sources

- `docs/parity/native-code/x1/x1-pool-f3cf-2d.md`
- `docs/parity/native-code/x1/x1-actor-scrap.md`
- `docs/parity/native-code/x1/x1-shared-83cd41.md`
- `docs/parity/native-code/x1/x1-shared-84a026.md`
- `docs/parity/native-code/x1/x1-shared-8088a2.md`
- `docs/parity/x1-intro/README.md`
- `XSharp.Tests/IntroRoadAttackerTests.cs`
- `tools/parity/native_layouts.py`
- `docs/parity/x1-intro/passenger.csv`
- `XSharp.Enemies.X1/Enemies/Functional/RoadAttackerArrival.cs`
- `XSharp.Enemies.X1/Enemies/Functional/RoadAttackerCarrier.cs`
- `tools/parity/test_x1_bank83_riders.py`

## Open questions

- Regression case. Call $88:9750 and $88:9773 with the carrier at (7490,320). The new passenger at $0EA8 keeps fractions (244,38) and a link to small slot $1928. Dispatch the passenger before its clamp against the ROM stage 00 foreground. Compare action, step, X, Y, upward rate, image, image timer, floor and lock on all 417 advancing clocks of the 427-row capture, selecting the last observation of a repeated clock.
- The first jump step is +1216 upward on frame 320. Frames 361 and 362 move down 1408 then 1472 subpixels with the same final stored rate -1408. Floor appears on 376 at Y 414 + 38/256. Setup follows on 377. Holds start on 392 and 568. The release test observes clock 209 once and returns to combat. The device transfer duration and intervening display frames are not executed.
- RoadAttackerArrival.AdvanceLanding and RoadAttackerPassengerLandsOnTheShippedIntroRoad use this order and the same nine fields. RoadAttackerCarrier requests the transfer on handoff. Its missing-road abort at Y 768 is a separate safeguard with no corresponding test here. The probe isolates the two actors, fixes camera and player coordinates and does not measure carrier ascent or the host scheduler.
