# X2 — Flame Stag paired shots, second marker and rest

Entry `$04:C6B9` at file offset `$0246B9` in the unheadered image. X2 USA, DBR=$06, binary arithmetic and M8/X8 at dispatch. D selects the type 3 ID $38 body or its indicated companion. Action ten enters $04:C5FA, waiting for the trail count before facing the player once. Its two allocation paths are listed in x2-pool-fa37-1a and the intervening timer and retry logic in x2-pool-f653-26. The second shot always leaves a fresh swing script at age zero. The following phase advances the script and enters a forty-visit rest on the terminal marker. No script tick occurs during rest, even when the phase resets.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 3 ID $38 role 0 | +$02 | 1 | Action cleared for a new decision. | `04:C6CE` |
| Type 3 ID $38 role 0 | +$03 | 1 | Even phase, including eight for the rest. | `04:C612`, `04:C6BF`, `04:C6D0` |
| Type 3 ID $38 role 0 | +$05 | 2 | Integer X compared once before firing. | `04:C620` |
| Type 3 ID $38 role 0 | +$0F | 1 | Negative bit triggers rest. | `04:C6B9` |
| Type 3 ID $38 role 0 | +$11 | 1 | Facing bit copied to the two shots. | `04:C61C`, `04:C62A` |
| Type 3 ID $38 role 0 | +$34 | 1 | Post-shot rest timer in owner visits. | `04:C6C3`, `04:C6CA` |
| Low WRAM | $09DD | 2 | Player X at the first shot. | `04:C622` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `04:C605` | `B9 C6` | `04` | `04:C6B9` | `04:C5FC` | Offset six waits for the second terminal marker. |
| `04:C607` | `CA C6` | `04` | `04:C6CA` | `04:C5FC` | Offset eight counts the post-shot rest. |
| `04:C617` | `90 C6 08` | encoded | `08:C690` | `04:C616` | Select script six. |
| `04:C6C6` | `73 C6 08` | encoded | `08:C673` | `04:C6C5` | Advance once even after entering rest. This is the last tick until the next choice. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 04:C5FC

Anchor the two remaining phase pointers.

```asm
; Source    M   X   Instruction       Interpretation
04:C5FC   8   8   JMP ($C5FF,X)     ; The first three entries are in x2-pool-f653-26. X8 is the even byte substep.
```

### 04:C610

Prepare the first shot after observing no active trail.

```asm
; Source    M   X   Instruction       Interpretation
04:C610   8   8   LDA #$02          ; Running from $C60A with no trail, select phase two before allocation.
04:C612   8   8   STA $03
04:C614   8   8   LDA #$06
04:C616   8   8   JSL $08C690       ; Select script six.
04:C61A   8   8   LDA #$40
04:C61C   8   8   TRB $11           ; Clear facing bit six and start with the left side.
04:C61E   8   8   REP #$20          ; Use word positions but keep X8.
04:C620  16   8   LDA $05
04:C622  16   8   CMP $09DD
04:C625  16   8   BPL $04:C62C      ; Compare body X against player X. Equality retains left.
04:C627  16   8   LDA #$0040
04:C62A  16   8   TSB $11           ; The word mask affects only horizontal flip in the low byte.
04:C62C  16   8   SEP #$20          ; Restore M8 before the shot allocation at $04:C62E.
```

### 04:C6B9

Finish the second windup and start the forty-visit rest.

```asm
; Source    M   X   Instruction       Interpretation
04:C6B9   8   8   LDA $0F           ; Inspect the previous terminal flag in A8.
04:C6BB   8   8   BPL $04:C6C5      ; Until negative, advance the swing and remain in this phase.
04:C6BD   8   8   LDA #$08
04:C6BF   8   8   STA $03           ; On terminal entry select substep eight.
04:C6C1   8   8   LDA #$28
04:C6C3   8   8   STA $34           ; Timer forty cannot decrement until the next dispatch.
04:C6C5   8   8   JSL $08C673       ; Advance once even after entering rest. This is the last tick until the next choice.
04:C6C9   8   8   RTS               ; The post-action receiver tail still runs.
```

### 04:C6CA

Count down and schedule the next random decision.

```asm
; Source    M   X   Instruction       Interpretation
04:C6CA   8   8   DEC $34           ; Test the byte after subtracting one.
04:C6CC   8   8   BNE $04:C6D2      ; Nonzero returns without any script update.
04:C6CE   8   8   STZ $02           ; Clear action and substep together on timeout.
04:C6D0   8   8   STZ $03
04:C6D2   8   8   RTS               ; Return without consuming random on the timeout scan.
```

## Sources

- `docs/parity/native-code/x2/x2-flame-stag.md`
- `docs/parity/native-code/x2/x2-pool-fa37-1a.md`
- `docs/parity/native-code/x2/x2-pool-f653-26.md`
- `docs/parity/native-code/x2/x2-service-08c690.md`
- `docs/parity/native-code/x2/x2-service-08d865.md`
- `docs/bosses/review/X2-FlameStag.md`
- `docs/bosses/review/flame-stag/Timing.md`
- `docs/bosses/review/flame-stag/Contact.md`
- `XSharp.Bosses.X2/Controllers/FlameStagControl.cs`
- `XSharp.Bosses.X2/Controllers/FlameStagContact.cs`
- `XSharp.Tests/X2FlameStagControlTests.cs`
- `XSharp.Tests/X2FlameStagContactTests.cs`
- `tools/parity/test_x2_bank04_stag_fire.py`

## Open questions

- Use fire_samples(image,False,blocked,saved) after the regular stage 04 decision setup, with player and body (100,256), draw twelve at n=-1, terrain clear and no active trail. Both failed and successful shots keep the same phase schedule. Shot one at n0 ticks the new script immediately. At n24 the first terminal marker sets timer 30. Shot two at n54 selects the swing and returns before ticking. On n74 set timer 40, hold pose 31 and flags $A4 through n114, then return to action zero. A trail on n0 and n55 shifts the shots to n1 and n56 and the final decision to n116.
- With room, shot one and shot two occupy $1318 and $1358 with negative headers, arguments four and six and owner $0D18. They preserve the first facing and receive integer (100,256). Both choose left for player X=100 and right at 101. Each success requests command $73. Failure suppresses the command and proceeds. The independent Buster controls use position (100,259) at n0 or n54.
- The eight hostile slots are occupied in a synthetic control. The failed $00:DB1C probe leaves X16. It persists through the combat return and $04:C0AC executes LDX +$35 as a word, including the saved bits at +$36. With zero flash and saved value eight the chosen receiver becomes five. The stage 04 key $5D loader produces that saved value in test_real_stage_four_loader_delivers_key_5d_to_both_roles. The controls supply the same saved byte in isolation. Successful allocation or saved zero restores receiver fourteen in the absence of flash.
- The test injects a column-zero Buster via the player-shot scan and restores the target player coordinates before the body dispatch. The body receives a genuine overlap at $08:DA9B. Both paths mark shot +$30=1. The narrow path and the wide path with saved zero produce raw HP $9F and flash 59. With the wide nonzero high byte the body returns HP $A0 and flash zero. FlameStagContact.Receiver uses only Flash, and its Response for column zero is one for row fourteen and zero for row five. No in-play source of eight simultaneous hostile records in this room is established.
