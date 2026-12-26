# X3 — Ride Armor pilot copy, blink and final boundary checks

$03:A39E (headerless file offset $01A39E). The occupied X3 vehicle copies integer coordinates and one raw flag byte to the player before the visibility helper $03:A4A3 (file $01A4A3). The final check at $03:A44E (file $01A44E) can subsequently change vehicle X or write a main retirement state. That sequence leaves the earlier copied player X untouched. D=$0CC8, DBR=$06, binary M8/X8. No frame-level conclusion follows about a possible later resynchronization.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Vehicle $0CC8 | +$01 | 2 | Main state and action written together on retirement. | `03:A49B`, `03:A49E` |
| Vehicle $0CC8 | +$05 | 2 | Integer X copied before any late correction. | `03:A3A0`, `03:A45E`, `03:A470`, `03:A484` |
| Vehicle $0CC8 | +$08 | 2 | Integer Y copied before the removal check. | `03:A3A5`, `03:A490` |
| Vehicle $0CC8 | +$0B | 1 | Bit six selects the pilot path and horizontal limit checks. Bit two blocks vehicle submission. | `03:A1B8`, `03:94F4`, `03:9503`, `03:A4A3`, `03:A450` |
| Vehicle $0CC8 | +$26 | 1 | Cooldown. Later parity reads see the already decremented byte. | `03:94AF`, `03:94B3`, `03:9507`, `03:A4A7` |
| Player | $09DD | 2 | Integer X only. | `03:A3A2` |
| Player | $09E0 | 2 | Integer Y only. | `03:A3A7` |
| Player | $0A41 | 1 | Full copy of vehicle +$33. | `03:A3AC`, `03:A3AE` |
| Player | $09E6 | 1 | Submission byte controlled by occupancy and cooldown parity. | `03:94BD`, `03:A4AD`, `03:A4B3` |
| Low WRAM | $1E66 | 4 | Left and right camera origins used for the horizontal checks. | `03:A454`, `03:A469`, `03:A478`, `03:A47D` |
| Low WRAM | $1E6C | 2 | Bottom origin used even without a pilot. | `03:A486`, `03:A48A` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `03:A1C2` | `2F 87 00` | encoded | `00:872F` | `03:A1C1` | Setup transfer. |
| `03:A1C8` | `9E A3` | `03` | `03:A39E` | `03:A1C7` | Setup synchronization. |
| `03:959C` | `A2 BC 04` | encoded | `04:BCA2` | `03:959B` | Player-page helper. |
| `03:95A3` | `9E A3` | `03` | `03:A39E` | `03:95A2` | Copy after page restore. |
| `03:94F1` | `F7 C0 04` | encoded | `04:C0F7` | `03:94F0` | Terrain. |
| `03:94F9` | `9E A3` | `03` | `03:A39E` | `03:94F8` | Copy before limits. |
| `03:94FC` | `A3 A4` | `03` | `03:A4A3` | `03:94FB` | Player submission. |
| `03:94FF` | `B7 A4` | `03` | `03:A4B7` | `03:94FE` | Warning. |
| `03:950D` | `11 D6 02` | encoded | `02:D611` | `03:950C` | Owner submission. |
| `03:9511` | `D0 A4` | `03` | `03:A4D0` | `03:9510` | Destruction phase. |
| `03:9514` | `4E A4` | `03` | `03:A44E` | `03:9513` | Final limits. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 03:A1B4

Occupied setup also enters the copy directly.

```asm
; Source    M   X   Instruction       Interpretation
03:A1B4   8   8   SEP #$30
03:A1B6   8   8   LDA #$40
03:A1B8   8   8   TSB $0B           ; Set the occupied bit.
03:A1BA   8   8   LDA #$0A
03:A1BC   8   8   STA $1F22
03:A1BF   8   8   LDY #$5E
03:A1C1   8   8   JSL $00872F       ; Request transfer $5E.
03:A1C5   8   8   SEP #$30
03:A1C7   8   8   JMP $A39E         ; Direct jump returns through the existing caller.
```

### 03:9596

Second direct call site.

```asm
; Source    M   X   Instruction       Interpretation
03:9596   8   8   PHD
03:9597   8   8   PEA $09D8
03:959A   8   8   PLD               ; Temporarily use the player page.
03:959B   8   8   JSL $04BCA2
03:959F   8   8   PLD               ; Restore the vehicle before copying.
03:95A0   8   8   SEP #$20
03:95A2   8   8   JSR $A39E         ; No further occupancy check here.
03:95A5   8   8   RTS
```

### 03:94AF

Earlier cooldown handling.

```asm
; Source    M   X   Instruction       Interpretation
03:94AF   8   8   LDA $26
03:94B1   8   8   BEQ $03:94C2      ; An already zero counter bypasses these writes.
03:94B3   8   8   DEC $26
03:94B5   8   8   BNE $03:94C2      ; On expiry inspect occupancy.
03:94B7   8   8   BIT $0B
03:94B9   8   8   BVC $03:94C2
03:94BB   8   8   LDA #$01
03:94BD   8   8   STA $09E6         ; For an occupied vehicle restore player submission to one.
03:94C0   8   8   STZ $30           ; Clear the vehicle companion byte.
```

### 03:94F0

Late active pass.

```asm
; Source    M   X   Instruction       Interpretation
03:94F0   8   8   JSL $04C0F7       ; Terrain before synchronization.
03:94F4   8   8   BIT $0B
03:94F6   8   8   BVC $03:94FB      ; Only occupied records call the pilot copy here.
03:94F8   8   8   JSR $A39E
03:94FB   8   8   JSR $A4A3         ; Use the current cooldown for the player.
03:94FE   8   8   JSR $A4B7         ; Update the independent warning interval.
03:9501   8   8   LDA $0B
03:9503   8   8   BIT #$04
03:9505   8   8   BNE $03:9510      ; Bit two suppresses owner submission.
03:9507   8   8   LDA $26
03:9509   8   8   LSR A
03:950A   8   8   BCS $03:9510      ; Odd cooldowns suppress that call as well.
03:950C   8   8   JSL $02D611
03:9510   8   8   JSR $A4D0         ; Run the destruction dispatcher even when arriving from a gated action pass.
03:9513   8   8   JMP $A44E         ; The boundary tests use the resulting flags and vehicle coordinates.
```

### 03:A39E

Copy only integer origin and the raw facing byte.

```asm
; Source    M   X   Instruction       Interpretation
03:A39E   8   8   REP #$20
03:A3A0  16   8   LDA $05
03:A3A2  16   8   STA $09DD         ; Leave the player fraction at $09DC alone.
03:A3A5  16   8   LDA $08
03:A3A7  16   8   STA $09E0         ; Leave the player fraction at $09DF alone.
03:A3AA  16   8   SEP #$20
03:A3AC   8   8   LDA $33
03:A3AE   8   8   STA $0A41         ; Copy all eight bits, without a mask.
03:A3B1   8   8   RTS               ; A low and N/Z reflect +$33, B is Y high. C/V, X, Y, D and DBR unchanged.
```

### 03:A4A3

Pilot submission while protected.

```asm
; Source    M   X   Instruction       Interpretation
03:A4A3   8   8   BIT $0B
03:A4A5   8   8   BVC $03:A4B6      ; Memory BIT checks occupation through V.
03:A4A7   8   8   LDA $26
03:A4A9   8   8   BEQ $03:A4B6      ; No write on zero.
03:A4AB   8   8   LDX #$01
03:A4AD   8   8   STX $09E6         ; Always write one first on a nonzero occupied visit.
03:A4B0   8   8   LSR A             ; C receives old bit zero, N clears and Z follows the shifted cooldown.
03:A4B1   8   8   BCC $03:A4B6
03:A4B3   8   8   STZ $09E6         ; Odd values overwrite that one with zero.
03:A4B6   8   8   RTS               ; X=1 on a write, Y and B preserved. With no occupancy only BIT changes N/V/Z.
```

### 03:A44E

Clamp X only when occupied, then test Y unconditionally.

```asm
; Source    M   X   Instruction       Interpretation
03:A44E   8   8   REP #$20
03:A450  16   8   BIT $0A           ; Word BIT at +$0A puts bit six of +$0B into V.
03:A452  16   8   BVC $03:A486
03:A454  16   8   LDA $1E68
03:A457  16   8   CLC
03:A458  16   8   ADC #$0100
03:A45B  16   8   STA $0000         ; Right origin plus 256, with word wrap.
03:A45E  16   8   LDA $05
03:A460  16   8   CLC
03:A461  16   8   ADC #$0010
03:A464  16   8   CMP $0000
03:A467  16   8   BMI $03:A472      ; Branch on N of the comparison, including overflow-sensitive cases. Equality takes the store path.
03:A469  16   8   LDA $1E68
03:A46C  16   8   CLC
03:A46D  16   8   ADC #$00F0
03:A470  16   8   STA $05           ; Use right origin +240 as the maximum center.
03:A472  16   8   LDA $05
03:A474  16   8   SEC
03:A475  16   8   SBC #$0010
03:A478  16   8   CMP $1E66         ; Compare the possibly corrected center minus 16 with the left origin.
03:A47B  16   8   BPL $03:A486
03:A47D  16   8   LDA $1E66
03:A480  16   8   CLC
03:A481  16   8   ADC #$0010
03:A484  16   8   STA $05           ; Use left origin +16 for a low center.
03:A486  16   8   LDA $1E6C
03:A489  16   8   CLC
03:A48A  16   8   ADC #$00E0
03:A48D  16   8   STA $0000         ; Replace scratch with bottom origin +224.
03:A490  16   8   LDA $08
03:A492  16   8   CLC
03:A493  16   8   ADC #$FFE0
03:A496  16   8   CMP $0000
03:A499  16   8   BMI $03:A4A0      ; Compare Y−32 against that value using N. In the ordinary coordinate range equality at Y=bottom+256 retires.
03:A49B  16   8   LDA #$0004
03:A49E  16   8   STA $01           ; Word store $0004 writes main state four and clears the action, leaving the step at +$03 intact.
03:A4A0  16   8   SEP #$20
03:A4A2   8   8   RTS               ; M8/X8 on return. C from the Y comparison, V from the Y addition. N/Z from the compare on keep or LDA #$0004 on retirement. X/Y, D and DBR unchanged.
```

## Sources

- `docs/parity/native-code/x3/x3-pool-f7a8-19.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-shared-03a25c.md`
- `docs/parity/native-code/x3/x3-service-00872f.md`
- `docs/parity/native-code/x3/x3-service-04bca2.md`
- `XSharp/Engine/Entities/Objects/ChimeraRideArmor.cs`

## Open questions

- Regression. With left $0100 and right $0200, check both sides of $0110 and $02F0 and exercise the exact equality store. In the occupied late pass use X=$0320 and confirm that $09DD retains it after the vehicle becomes $02F0. Verify Y=bottom+255 versus +256, the word write and the ordered odd-cooldown writes.
- ChimeraRideArmor.SynchronizeRider preserves the rider fraction and assigns direction, matching the integer-copy intent. OnPostThink synchronizes again. Compare a pilot near the camera limits before and after that callback, and check player visibility separately from InvisibleOnNextFrame on the vehicle.
- The separate early camera-distance test and later global player processing can still affect the final scene. The synthetic late-pass inputs isolate this order only.
