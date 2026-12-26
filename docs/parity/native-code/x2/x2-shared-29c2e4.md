# X2 — Zero, six shared actions from approach through release

Entry `$29:C2E4` at file offset `$14C2E4` in the unheadered image. The last six words of the mode-six table at $29:C0DE and mode-eight table at $29:C3FF are identical. They select $C2E4, $C30C, $C321, $C358, $C3A4 and $C3C8 at action offsets $12..$1C and $14..$1E respectively. D points at the actor with DBR=$06 and byte registers. X is compared with 3752 after movement. The actor turns, pauses 30 visits and selects pose eight. Bit six triggers a conditional map change followed by a mandatory one and an unmasked decrement of +$27. The next delay expires only when decrementing zero. The last window then gates the final exit until $00:D813 reports an out-of-bounds actor.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor at D | +$02 | 1 | Shared action index, two bytes larger on mode eight. | `29:C2F9`, `29:C2FB`, `29:C310`, `29:C312`, `29:C372`, `29:C374`, `29:C3A9`, `29:C3AB` |
| Actor at D | +$05 | 2 | X after movement. | `29:C2EA` |
| Actor at D | +$11 | 1 | Direction at both turns. | `29:C2F3`, `29:C2F7`, `29:C3AD`, `29:C3B1` |
| Actor at D | +$27 | 1 | Unmasked decrement during terrain change. | `29:C340` |
| Actor at D | +$33 | 1 | Thirty visits before pose eight. | `29:C309`, `29:C30C` |
| Low WRAM | $0000 | 9 | Offsets, masks and cadence argument of the common effect. | `29:C380`, `29:C386`, `29:C38C`, `29:C392`, `29:C399` |
| Low WRAM | $002C | 4 | Origin of the relative right-wall program. | `29:C361`, `29:C367` |
| Low WRAM | $1F3F | 1 | Final dialogue lock. | `29:C3A4` |
| Low WRAM | $1F1D | 1 | Encounter gate cleared after actor retirement. | `29:C3E0` |
| Low WRAM | $1F4F | 1 | Cleared after retirement. | `29:C3E3` |
| Long WRAM | $7F:CD90 | 1 | Travel flag. | `29:C2FF`, `29:C3BE`, `29:C3D4` |
| Long WRAM | $7F:CD91 | 1 | Earlier terrain-change flag, only read here. | `29:C325` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `29:C2E5` | `AF D9 00` | encoded | `00:D9AF` | `29:C2E4` | Integrate the actor position. |
| `29:C304` | `90 C6 08` | encoded | `08:C690` | `29:C303` | Select pose zero. |
| `29:C317` | `90 C6 08` | encoded | `08:C690` | `29:C316` | Install it. |
| `29:C31D` | `57 84 00` | encoded | `00:8457` | `29:C31C` | Issue the command. |
| `29:C32E` | `00 A8 2A` | encoded | `2A:A800` | `29:C32D` | Apply 24 words. |
| `29:C337` | `0D C6 29` | encoded | `29:C60D` | `29:C336` | Attempt a small $3F effect. |
| `29:C33D` | `00 A8 2A` | encoded | `2A:A800` | `29:C33C` | Apply 13 words. |
| `29:C349` | `B2 DF 08` | encoded | `08:DFB2` | `29:C348` | Request the shake before arming the delay. |
| `29:C36F` | `11 A8 2A` | encoded | `2A:A811` | `29:C36E` | Apply it at the right wall. |
| `29:C3B6` | `90 C6 08` | encoded | `08:C690` | `29:C3B5` | Install it. |
| `29:C3BA` | `31 C6` | `29` | `29:C631` | `29:C3B9` | Attempt two attached effects. |
| `29:C3C5` | `D6 C6` | `29` | `29:C6D6` | `29:C3C4` | Run the normal mouth helper. |
| `29:C3C9` | `AF D9 00` | encoded | `00:D9AF` | `29:C3C8` | Integrate the departure move. |
| `29:C3CD` | `13 D8 00` | encoded | `00:D813` | `29:C3CC` | Check the camera-relative rectangle. |
| `29:C3D9` | `02 DD 08` | encoded | `08:DD02` | `29:C3D8` | Write player command $80. |
| `29:C3DD` | `5C DB 00` | encoded | `00:DB5C` | `29:C3DC` | Retire the actor. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 29:C2E4

Cross the second X threshold and arm the pose delay

```asm
; Source    M   X   Instruction       Interpretation
29:C2E4   8   8   JSL $00D9AF       ; Integrate the actor position.
29:C2E8   8   8   REP #$20          ; Widen A for X.
29:C2EA  16   8   LDA $05           ; Read the moved coordinate.
29:C2EC  16   8   CMP #$0EA8        ; Compare with 3752.
29:C2EF  16   8   SEP #$20          ; Restore byte A while retaining N.
29:C2F1   8   8   BMI $29:C30B      ; Keep moving if the comparison is negative.
29:C2F3   8   8   LDA $11           ; Read attributes.
29:C2F5   8   8   EOR #$40          ; Invert facing.
29:C2F7   8   8   STA $11           ; Publish it.
29:C2F9   8   8   INC $02           ; Advance the action.
29:C2FB   8   8   INC $02           ; Complete the two-byte index increment.
29:C2FD   8   8   LDA #$00          ; Prepare zero.
29:C2FF   8   8   STA $7FCD90       ; Clear the active effect.
29:C303   8   8   JSL $08C690       ; Select pose zero.
29:C307   8   8   LDA #$1E          ; Load 30.
29:C309   8   8   STA $33           ; Arm the delay.
29:C30B   8   8   RTS               ; Return.
```

### 29:C30C

Select pose eight after 30 visits

```asm
; Source    M   X   Instruction       Interpretation
29:C30C   8   8   DEC $33           ; Decrement the timer.
29:C30E   8   8   BNE $29:C320      ; A nonzero count waits.
29:C310   8   8   INC $02           ; Advance the action.
29:C312   8   8   INC $02           ; Complete the two-byte index increment.
29:C314   8   8   LDA #$08          ; Select pose eight.
29:C316   8   8   JSL $08C690       ; Install it.
29:C31A   8   8   LDA #$19          ; Load command $19.
29:C31C   8   8   JSL $008457       ; Issue the command.
29:C320   8   8   RTS               ; Return.
```

### 29:C325

Marker-triggered conditional and mandatory map calls

```asm
; Source    M   X   Instruction       Interpretation
29:C325   8   8   LDA $7FCD91       ; Inspect the previous change latch after the bit-six gate.
29:C329   8   8   BNE $29:C33A      ; A prior change skips the first program and small effect.
29:C32B   8   8   LDA #$09          ; Choose program nine.
29:C32D   8   8   JSL $2AA800       ; Apply 24 words.
29:C331   8   8   LDA #$06          ; Choose argument six.
29:C333   8   8   STA $0000         ; Pass it through scratch.
29:C336   8   8   JSL $29C60D       ; Attempt a small $3F effect.
29:C33A   8   8   LDA #$0B          ; Select program eleven on both paths.
29:C33C   8   8   JSL $2AA800       ; Apply 13 words.
29:C340   8   8   DEC $27           ; Decrement the full actor byte with wrap.
29:C342   8   8   LDA #$3C          ; Set duration 60.
29:C344   8   8   LDX #$06          ; Select magnitude six.
29:C346   8   8   LDY #$01          ; Set Y to one.
29:C348   8   8   JSL $08DFB2       ; Request the shake before arming the delay.
```

### 29:C35C

On timer underflow update the right wall and proceed to the last window

```asm
; Source    M   X   Instruction       Interpretation
29:C35C   8   8   REP #$20          ; Widen A after the negative timer result.
29:C35E  16   8   LDA #$0EF0        ; Load 3824.
29:C361  16   8   STA $002C         ; Set the relative X origin.
29:C364  16   8   LDA #$01A0        ; Load 416.
29:C367  16   8   STA $002E         ; Set the relative Y origin.
29:C36A  16   8   SEP #$20          ; Restore byte A.
29:C36C   8   8   LDA #$0D          ; Select program thirteen.
29:C36E   8   8   JSL $2AA811       ; Apply it at the right wall.
29:C372   8   8   INC $02           ; Advance the action.
29:C374   8   8   INC $02           ; Complete the index increment before the existing selector $14 request.
```

### 29:C37B

Prepare the masked effect request, including the final underflow visit

```asm
; Source    M   X   Instruction       Interpretation
29:C37B   8   8   REP #$20          ; Use word offsets.
29:C37D  16   8   LDA #$FFC0        ; Load -64.
29:C380  16   8   STA $0000         ; Set the first offset.
29:C383  16   8   LDA #$0026        ; Load 38.
29:C386  16   8   STA $0002         ; Set the second offset.
29:C389  16   8   LDA #$0020        ; Load the X mask $20.
29:C38C  16   8   STA $0004         ; Pass the first mask.
29:C38F  16   8   LDA #$0014        ; Load the Y mask $14.
29:C392  16   8   STA $0006         ; Pass the second mask.
29:C395  16   8   SEP #$20          ; Restore byte A.
29:C397   8   8   LDA #$07          ; Load the period mask seven.
29:C399   8   8   STA $0008         ; Set the mask consumed by $08:E10B.
```

### 29:C3A4

Choose the departure state when the final lock clears

```asm
; Source    M   X   Instruction       Interpretation
29:C3A4   8   8   LDA $1F3F         ; Read the window lock.
29:C3A7   8   8   BMI $29:C3C4      ; Negative selects dialogue.
29:C3A9   8   8   INC $02           ; Increment the action.
29:C3AB   8   8   INC $02           ; Complete the index increment.
29:C3AD   8   8   LDA $11           ; Read attributes.
29:C3AF   8   8   EOR #$40          ; Reverse facing.
29:C3B1   8   8   STA $11           ; Save attributes.
29:C3B3   8   8   LDA #$06          ; Select pose six.
29:C3B5   8   8   JSL $08C690       ; Install it.
29:C3B9   8   8   JSR $C631         ; Attempt two attached effects.
29:C3BC   8   8   LDA #$01          ; Load one.
29:C3BE   8   8   STA $7FCD90       ; Set the travel flag.
29:C3C2   8   8   BRA $29:C3C7      ; Skip dialogue on the departure visit.
```

### 29:C3C4

Continue dialogue or return

```asm
; Source    M   X   Instruction       Interpretation
29:C3C4   8   8   JSR $C6D6         ; Run the normal mouth helper.
29:C3C7   8   8   RTS               ; Return to the mode-specific tail.
```

### 29:C3C8

Move out of bounds, release the player and retire the actor

```asm
; Source    M   X   Instruction       Interpretation
29:C3C8   8   8   JSL $00D9AF       ; Integrate the departure move.
29:C3CC   8   8   JSL $00D813       ; Check the camera-relative rectangle.
29:C3D0   8   8   BCC $29:C3E6      ; Clear carry retains the actor.
29:C3D2   8   8   LDA #$00          ; Prepare zero.
29:C3D4   8   8   STA $7FCD90       ; Clear the travel flag.
29:C3D8   8   8   JSL $08DD02       ; Write player command $80.
29:C3DC   8   8   JSL $00DB5C       ; Retire the actor.
29:C3E0   8   8   STZ $1F1D         ; Clear the encounter gate.
29:C3E3   8   8   STZ $1F4F         ; Clear the mode's global byte.
29:C3E6   8   8   RTS               ; Return.
```

## Sources

- `docs/bosses/X2.md`
- `XSharp.Bosses.X2/Module.cs`
- `docs/parity/native-code/x2/x2-player-states.md`
- `docs/parity/native-code/x2/x2-shared-29c7a7.md`
- `docs/parity/native-code/x2/x2-shared-29c740.md`
- `docs/parity/native-code/x2/x2-shared-02e7b4.md`
- `docs/parity/native-code/x2/x2-shared-2ac082.md`
- `docs/parity/native-code/x2/x2-pool-f653-3f.md`
- `tools/parity/native_map_programs.py`
- `tools/parity/test_x2_bank29_reunion.py`

## Open questions

- The two integrated trials run the player from visit four and independently resume the text worker with Start held. Counting from the original $08 event scan, complete and incomplete paths enter the shared route on 1761 and 1580. They reach X=3754 on 1777 and 1602, select pose eight on 1807 and 1632 and trigger the map action on 1819 and 1644. Here +$27 changes from zero to $FF on the complete route and from one to zero after combat. This arithmetic belongs to the scene. It is not a general HP subtraction rule.
- With $7F:CD91 clear, selector nine at $04:E41B updates 24 words and the actor requests $3F/$06. Selector $0B at $04:E46C always updates 13 words. The control with $7F:CD91 already set omits the first program and effect. Neither branch writes the latch here. Both arms then request the shake. Over the next 61 visits $08:E10B receives base offsets (-64,38), masks ($20,$14) and period mask seven. The zero-to-$FF visit also applies relative program $0D at (3824,416) and asks for selector $14 on 1880 or 1705.
- The last worker starts on 1971 or 1796 with 48 entries. The actor starts its departure on 2069 or 1894. $00:D813 accepts horizontal [-64,320) and vertical [-64,288) relative to the camera. On the 43rd move X advances from 3901 to 3905 at camera X=3584. Visits 2112 and 1937 issue player command $80 before retiring the actor and clearing $1F1D and $1F4F. The following eligible player scan reaches action zero step two. XSharp has no corresponding registered $68 room controller in the reviewed checkout. Verify the load, input recording and subsequent stage transition separately.
