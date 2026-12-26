# X2 — Overdrive Ostrich landing, turn, call and hold

Entry `$08:E887` at file offset `$046887` in the unheadered image. X2 USA. D selects type 3 ID $35 and DBR=$06. Decimal clear. Action 6 uses JSR ($E808,X), M8 X8 on these steps. The prior step at $08:E851 sets step 4, Y velocity −768, gravity 64, horizontal velocity zero and $1F1F=D. Falling starts one actor scan later. The collision helper can correct Y before step 6 selects the landing pose. Later steps test the previous pose marker. The call sends its bit-6 request before checking bit 7. The hold loads 60 visits, keeps advancing the terminal pose and sets a two-visit counter on expiry. Each RTS rejoins the primary display check at $08:E803.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 3 ID $35 at D | +$03 | 1 | Even displacement into $08:E808. Steps 4, 6, 8, 10 and 12 advance to 6, 8, 10, 12 and 14. | `08:E7FE`, `08:E897`, `08:E8B0`, `08:E8C8`, `08:E8E3`, `08:E8F7` |
| Type 3 ID $35 at D | +$0F | 1 | Animation marker before the pose step. Zero admits dust. Bit 6 cues the call, bit 7 ends the pose. | `08:E8A3`, `08:E8AA`, `08:E8C2`, `08:E8DA`, `08:E8DD` |
| Type 3 ID $35 at D | +$11 | 1 | Facing bit $40, toggled at Turn completion. | `08:E8CA`, `08:E8CE` |
| Type 3 ID $35 at D | +$1C | 2 | Signed upward velocity in 1/256 pixel units. Shared integration subtracts the byte at +$1E before moving. | `08:E887` |
| Type 3 ID $35 at D | +$2B | 1 | Terrain result. Bit 2 is floor contact. | `08:E88B`, `08:E88F`, `08:E891` |
| Type 3 ID $35 at D | +$34 | 1 | Hold and fill countdown. The value 20 left by the approach is replaced only on entry to Hold. | `08:E8E7`, `08:E8ED`, `08:E8F3` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `08:E80C` | `87 E8` | `08` | `08:E887` | `08:E800` | Step 4, Fall. |
| `08:E80E` | `A3 E8` | `08` | `08:E8A3` | `08:E800` | Step 6, Land. |
| `08:E810` | `C2 E8` | `08` | `08:E8C2` | `08:E800` | Step 8, Turn. |
| `08:E812` | `DA E8` | `08` | `08:E8DA` | `08:E800` | Step 10, Call. |
| `08:E814` | `ED E8` | `08` | `08:E8ED` | `08:E800` | Step 12, Hold. |
| `08:E888` | `8D D9 00` | encoded | `00:D98D` | `08:E887` | Subtract +$1E from signed upward velocity before both 24-bit moves. |
| `08:E88C` | `5E CD 08` | encoded | `08:CD5E` | `08:E88B` | Resolve terrain before reading the new grounded flag. |
| `08:E89C` | `90 C6 08` | encoded | `08:C690` | `08:E89B` | Select landing pose $12 in group $49. |
| `08:E8A0` | `C9 F6` | `08` | `08:F6C9` | `08:E89F` | Advance once on both paths, including the first landing visit. |
| `08:E8A8` | `CE F4` | `08` | `08:F4CE` | `08:E8A7` | $09CC modulo eight zero admits one offset draw and a dust attempt. |
| `08:E8B5` | `90 C6 08` | encoded | `08:C690` | `08:E8B4` | Load pose $0D. |
| `08:E8BB` | `1E 85 00` | encoded | `00:851E` | `08:E8BA` | Send command $71 once. |
| `08:E8BF` | `C9 F6` | `08` | `08:F6C9` | `08:E8BE` | Advance the active landing or turn pose. |
| `08:E8D3` | `90 C6 08` | encoded | `08:C690` | `08:E8D2` | Select pose 5 after the reversal. |
| `08:E8D7` | `C9 F6` | `08` | `08:F6C9` | `08:E8D6` | Advance once. |
| `08:E8DB` | `BE F6` | `08` | `08:F6BE` | `08:E8DA` | Enqueue command $7B when BIT +$0F has V set. |
| `08:E8EA` | `C9 F6` | `08` | `08:F6C9` | `08:E8E9` | Advance even on transition to Hold. |
| `08:E8FA` | `73 C6 08` | encoded | `08:C673` | `08:E8F9` | Call the pose advance directly. Its PHP and PLP preserve caller widths. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 08:E7FE

Existing index site for the new step words

```asm
; Source    M   X   Instruction       Interpretation
08:E7FE   8   8   LDX $03           ; X is the current byte displacement, already even.
08:E800   8   8   JSR ($E808,X)     ; Call a near pointer in bank $08. The primary display check follows at $08:E803.
```

### 08:E887

Step 4, accelerated drop until contact

```asm
; Source    M   X   Instruction       Interpretation
08:E887   8   8   JSL $00D98D       ; Subtract +$1E from signed upward velocity before both 24-bit moves.
08:E88B   8   8   JSL $08CD5E       ; Resolve terrain before reading the new grounded flag.
08:E88F   8   8   LDA $2B           ; Read collision results from the primary slot.
08:E891   8   8   AND #$04          ; Keep only floor bit 2.
08:E893   8   8   BEQ $08:E89F      ; Z stays in step 4 and still advances the animation.
08:E895   8   8   LDA #$06
08:E897   8   8   STA $03           ; Select landing step 6 on contact.
08:E899   8   8   LDA #$12
08:E89B   8   8   JSL $08C690       ; Select landing pose $12 in group $49.
08:E89F   8   8   JSR $F6C9         ; Advance once on both paths, including the first landing visit.
08:E8A2   8   8   RTS               ; Return to the primary display test.
```

### 08:E8A3

Step 6, landing dust and terminal marker

```asm
; Source    M   X   Instruction       Interpretation
08:E8A3   8   8   LDA $0F           ; Read the previous animation marker.
08:E8A5   8   8   BNE $08:E8AA      ; Any nonzero marker suppresses dust, including $40.
08:E8A7   8   8   JSR $F4CE         ; $09CC modulo eight zero admits one offset draw and a dust attempt.
08:E8AA   8   8   BIT $0F           ; BIT recovers N from the slot after the optional call.
08:E8AC   8   8   BPL $08:E8BE      ; N clear continues the landing.
08:E8AE   8   8   LDA #$08
08:E8B0   8   8   STA $03           ; Move to Turn on the first negative input.
08:E8B2   8   8   LDA #$0D
08:E8B4   8   8   JSL $08C690       ; Load pose $0D.
08:E8B8   8   8   LDA #$71
08:E8BA   8   8   JSL $00851E       ; Send command $71 once.
08:E8BE   8   8   JSR $F6C9         ; Advance the active landing or turn pose.
08:E8C1   8   8   RTS
```

### 08:E8C2

Step 8, reverse once at the end of Turn

```asm
; Source    M   X   Instruction       Interpretation
08:E8C2   8   8   LDA $0F           ; Read the current marker before advancing.
08:E8C4   8   8   BPL $08:E8D6      ; N clear skips both reversal and selection.
08:E8C6   8   8   LDA #$0A
08:E8C8   8   8   STA $03           ; Move to Call.
08:E8CA   8   8   LDA $11
08:E8CC   8   8   EOR #$40          ; Toggle exactly bit 6.
08:E8CE   8   8   STA $11           ; Retain all other orientation and attribute bits.
08:E8D0   8   8   LDA #$05
08:E8D2   8   8   JSL $08C690       ; Select pose 5 after the reversal.
08:E8D6   8   8   JSR $F6C9         ; Advance once.
08:E8D9   8   8   RTS
```

### 08:E8DA

Step $0A, call then test completion

```asm
; Source    M   X   Instruction       Interpretation
08:E8DA   8   8   JSR $F6BE         ; Enqueue command $7B when BIT +$0F has V set.
08:E8DD   8   8   LDA $0F           ; Read the same marker after handling its bit 6.
08:E8DF   8   8   BPL $08:E8E9      ; N clear skips the counter load.
08:E8E1   8   8   LDA #$0C
08:E8E3   8   8   STA $03           ; Enter Hold on a negative marker.
08:E8E5   8   8   LDA #$3C
08:E8E7   8   8   STA $34           ; Count down 60 visits beginning next time.
08:E8E9   8   8   JSR $F6C9         ; Advance even on transition to Hold.
08:E8EC   8   8   RTS
```

### 08:E8ED

Step $0C, count from 60 to zero

```asm
; Source    M   X   Instruction       Interpretation
08:E8ED   8   8   DEC $34           ; Byte predecrement, wrapping from zero if seeded out of sequence.
08:E8EF   8   8   BNE $08:E8F9      ; Any nonzero residual skips both stores.
08:E8F1   8   8   LDA #$02
08:E8F3   8   8   STA $34           ; Reload two visits for the fill cadence.
08:E8F5   8   8   LDA #$0E
08:E8F7   8   8   STA $03           ; Step $0E begins on the following scan.
08:E8F9   8   8   JSL $08C673       ; Call the pose advance directly. Its PHP and PLP preserve caller widths.
08:E8FD   8   8   RTS               ; Rejoin the outer display check.
```

## Sources

- `docs/parity/native-code/x2/x2-overdrive-ostrich.md`
- `docs/parity/native-code/x2/x2-shared-08e9e9.md`
- `docs/parity/native-code/x2/x2-actor-tiranos.md`
- `docs/parity/native-code/x2/x2-additional-checkpoints-07.md`
- `docs/parity/native-code/x2/x2-service-00da22.md`
- `docs/bosses/review/X2-OverdriveOstrich.md`
- `XSharp.Bosses.X2/OverdriveOstrich.cs`
- `XSharp.Bosses.X2/Controllers/OverdriveOstrichControl.cs`
- `XSharp.Tests/X2OverdriveOstrichControlTests.cs`
- `docs/parity/native-code/x2/x2-pool-f653-24.md`
- `docs/parity/native-code/x2/x2-service-00d98d.md`
- `docs/parity/native-code/x2/x2-service-08c690.md`
- `docs/parity/native-code/x2/x2-service-00851e.md`
- `docs/parity/native-code/x2/x2-camera-scroll.md`
- `docs/parity/native-code/x2/x2-service-00d25a.md`
- `docs/parity/native-code/x2/x2-additional-checkpoints-12.md`
- `docs/parity/native-code/x2/x2-pool-f653-36.md`
- `XSharp.Bosses.X2/OverdriveTerrain.cs`
- `XSharp.Bosses.X2/Controllers/OverdriveRunnerControl.cs`
- `XSharp/Engine/Entities/NativeCameraBoundsControl.cs`
- `XSharp/Engine/Entities/Enemies/Bosses/Boss.cs`
- `XSharpShared/Engine/Parity/X2SceneMemory.cs`
- `tools/parity/test_x2_crab_rematch.py`
- `tools/parity/test_x2_ostrich_rematch.py`
- `tools/parity/test_x2_bank08_ostrich_runner.py`
- `tools/parity/native_ostrich_battle.py`
- `tools/parity/test_x2_bank08_ostrich_opening.py`

## Open questions

- Stage 7 uses event 99, player at (6184,908), camera (6048,792), a ready locked room, D=$0D18, $09D6=$0D37, $09CC=t and empty later slots. Take t0 as the first ready pass through $08:E78B. The body reads the handoff at t173 at (6226,775), starts moving at 174 and reaches corrected Y=925 on visit 197. On moves i=1..23 its Y in units of 1/256 is 775×256 + 768i + 32i(i+1). Move 24 has upward velocity −2304. The scan then retains the corrected position. The dust draws occur on 200, 208, 216, 224, 232. Landing first ends on 257. Turn starts on 258, Call on 276, its single command on 298, Hold on 318, Fill on 378.
- The same steps follow pad 8 in the stage-twelve test. From the first unfaded room pass, Fall starts at t206 at (1714,1791) and reaches Y=1981 at t235 after 29 moves. Turn, Call, Hold and Fill begin on 296, 314, 356, 416. The 61, 18, 42 and 60 visit intervals from Land to Fill agree across both rooms. See $08:E8FE for controls, input windows and release timing.
- The isolated .NET 9 runner then body order from OverdriveOstrich.OnThink reaches the stage-seven phases on 174, 198, 259, 277, 319, 379. Matching immediate later-slot visits and delaying the message read by one scan restores all six transitions. Both managed cases consume five dust draws at the same absolute visits. This comparison measures call counts with a zero-returning callback. Coordinates of individual particles and their presentation remain open.
- OverdriveOstrichControl returns early on nonterminal Hold visits. The CPU still calls $08:C673 on visits 319..378. Pose 23, marker $80 and duration 1 remain stable here, so the extra CPU calls alone do not demonstrate a visible mismatch.
