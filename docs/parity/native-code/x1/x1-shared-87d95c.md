# X1 — Health fill, room expansion and first weapon pass

X1 USA v1.0, $87:D95C at headerless file offset $03D95C. The first fill tick is on visit 666 and the last on 728. The boss regains 32 HP on alternate updates while the player remains at (7041,207). The horizontal limits expand to 6656 and 7168 before the delay expires on 758.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor direct page | +$34 | 1 | Fill tick and subsequent delay. | `87:D94A`, `87:D94C`, `87:D968`, `87:D992` |
| Actor direct page | +$27 | 1 | Low health plus transient bit. | `87:D957`, `87:D95C`, `87:D98F` |
| Actor direct page | +$02 | 1 | Entry substep before combat. | `87:D947`, `87:D964`, `87:D99E` |
| Low WRAM | $1E5E | 2 | Lower horizontal limit. | `87:D976` |
| Low WRAM | $1E60 | 2 | Upper horizontal limit. | `87:D97D` |
| Low WRAM | $0BAA | 2 | Player action and substep. | `84:9FFE`, `84:A001` |
| Low WRAM | $0C16 | 1 | Hold mirror. | `84:A004` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `87:D93E` | `EA 8E 84` | encoded | `84:8EEA` | `87:D93D` | Landing clock. |
| `87:D997` | `FE 9F 84` | encoded | `84:9FFE` | `87:D996` | Player release. |
| `87:D9AB` | `3F DE` | `87` | `87:DE3F` | `87:D9AA` | Fresh marker test. |
| `87:D9B8` | `43 9B 84` | encoded | `84:9B43` | `87:D9B7` | Weapon pass. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 87:D93D

Wait for the landing marker.

```asm
; Source    M   X   Instruction       Interpretation
87:D93D   8   8   JSL $848EEA       ; Update the sequence first.
87:D941   8   8   LDA $0F
87:D943   8   8   BPL $87:D949      ; Wait until the marker is negative.
87:D945   8   8   LDA #$06
87:D947   8   8   STA $02           ; Choose substep six for the next scheduler visit.
87:D949   8   8   RTS
```

### 87:D94A

Odd timer values add one low health point.

```asm
; Source    M   X   Instruction       Interpretation
87:D94A   8   8   INC $34           ; Increment first.
87:D94C   8   8   LDA $34
87:D94E   8   8   LSR A             ; Low bit enters carry.
87:D94F   8   8   BCC $87:D98D      ; Even ages bypass the increment.
87:D951   8   8   LDA #$0C
87:D953   8   8   JSL $8088CD
87:D957   8   8   LDA $27
87:D959   8   8   AND #$7F          ; Remove the previous transient bit.
87:D95B   8   8   INC A
87:D95C   8   8   STA $27           ; 32 visits from 666 through 728 inclusive, every other update.
87:D95E   8   8   CMP #$20
87:D960   8   8   BCC $87:D98D      ; Only the last increment continues.
87:D962   8   8   LDA #$08
87:D964   8   8   STA $02           ; Select substep eight.
87:D966   8   8   LDA #$1E
87:D968   8   8   STA $34           ; Load thirty without spending a tick here.
87:D96A   8   8   REP #$20
87:D96C  16   8   LDA $1E4D
87:D96F  16   8   AND #$FF00        ; Mask camera left to its high byte.
87:D972  16   8   SEC
87:D973  16   8   SBC #$0100
87:D976  16   8   STA $1E5E         ; Subtract one page for the lower limit 6656.
87:D979  16   8   CLC
87:D97A  16   8   ADC #$0200
87:D97D  16   8   STA $1E60         ; Add two pages for the upper limit 7168.
87:D980  16   8   SEP #$20
87:D982   8   8   LDA $1F26
87:D985   8   8   BEQ $87:D98D
87:D987   8   8   LDA #$1E
87:D989   8   8   JSL $8087A2       ; Observe the external request at the caller.
87:D98D   8   8   LDA #$80
87:D98F   8   8   TSB $27           ; Set the transient high bit even on visits without an increment.
87:D991   8   8   RTS
```

### 87:D992

Player release is separate from the first combat update.

```asm
; Source    M   X   Instruction       Interpretation
87:D992   8   8   DEC $34           ; First decrement on 729.
87:D994   8   8   BNE $87:D9A0
87:D996   8   8   JSL $849FFE       ; Return control on 758.
87:D99A   8   8   LDA #$04
87:D99C   8   8   STA $01           ; Outer offset four.
87:D99E   8   8   STZ $02           ; Action zero.
87:D9A0   8   8   RTS
```

### 84:9FFE

Clear the paired hold fields.

```asm
; Source    M   X   Instruction       Interpretation
84:9FFE   8   8   STZ $0BAA         ; Reset the action.
84:A001   8   8   STZ $0BAB         ; Reset its substep.
84:A004   8   8   STZ $0C16         ; Clear the mirrored field.
84:A007   8   8   RTL
```

### 87:D9A1

The next regular dispatch enters the attack.

```asm
; Source    M   X   Instruction       Interpretation
87:D9A1   8   8   LDA $33
87:D9A3   8   8   TSB $11
87:D9A5   8   8   LDX $02
87:D9A7   8   8   JSR ($DA22,X)     ; Run the action before checking weapons.
87:D9AA   8   8   JSR $DE3F
87:D9AD   8   8   LDA #$07
87:D9AF   8   8   LDX $37
87:D9B1   8   8   BEQ $87:D9B5      ; The pending hit counter is clear.
```

### 87:D9B5

First ordinary weapon pass.

```asm
; Source    M   X   Instruction       Interpretation
87:D9B5   8   8   STA $28           ; Response row seven.
87:D9B7   8   8   JSL $849B43       ; This occurs on visit 759, body visit 352.
87:D9BB   8   8   BEQ $87:DA00
```

## Sources

- `docs/parity/native-code/x1/x1-event-20.md`
- `docs/parity/native-code/x1/x1-pool-f3cf-2f.md`
- `docs/parity/native-code/x1/x1-shared-87de3f.md`
- `docs/parity/native-code/x1/x1-shared-87dde0.md`
- `tools/parity/test_x1_chameleon_axemax.py`
- `tools/parity/test_x1_sky_claw_capture.py`
- `tools/parity/test_x1_eagle_scroll.py`
- `tools/parity/test_x1_boss_victory.py`
- `XSharp.Bosses.X1/Controllers/StormEagleControl.cs`
- `tools/parity/test_x1_eagle_checkpoint.py`

## Open questions

- A17, stage 05 checkpoint two. Use the stage preload, READY and bounded player actions from the prior controls. Execute the reset seed store and hold right from 175 through 759. The initial player X is 6800 with camera (6672,0). This fixture starts the checkpoint with zero previous X, the crossing case of test_x1_eagle_scroll. The $2F latch $1F45 is two when READY releases.
- No actor, HP, gate, alignment, terrain or camera adjustment during the approach. Observe the calls to $80:87A2 on 408 and 728 at the caller and omit the external operation. The clock numbers refer to scheduler visits. Interrupts, asynchronous transfers, hardware responses and presentation are outside this test.
- The independently initialized room in test_x1_boss_victory also reaches its first weapon check on actor visit 352. Here the original scheduler carries the same player and floor through that check. No projectile is supplied.
- Comparison with XSharp master 999a448e642383ac27becbd99b747a622864db12, XSharp.Bosses.X1/Controllers/StormEagleControl.cs and XSharp.Tests/X1AirportCheckpointTests.cs. Landing, Filling and ReleaseDelay agree on alternating health increments, the two-page constraint width, thirty further visits and the next dispatch for combat.
