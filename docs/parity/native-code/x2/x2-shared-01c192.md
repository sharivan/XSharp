# X2 — Hanged Reploid surviving head, weapon priority, body burst and fall

Entry `$01:C192` at file offset `$00C192` in the unheadered image. X2 type 3 ID $11, live state eight. An accepted body strike enters step zero via $01:BF35. The surviving head first explodes the lost body, attempts five fragments on the next visit, waits for a negative marker and enters steps six and eight. Those two steps poll the head before the shared support-first checks. A head hit at either step therefore requests a burst and a row-zero item draw immediately. A support hit can send the head into a separate falling path. D is the actor slot, DBR=$06, M/X=8/8 at the step entries and after their reviewed RTS instructions. $01:C0F3 still runs after a direct kill. The enclosing actor handler then ticks animation and checks retention.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor D | +$01 | 1 | Major mode four after the direct kill. | `01:C19E` |
| Actor D | +$02 | 1 | Switch action from surviving head to the final cleanup target. | `01:C1A0` |
| Actor D | +$03 | 1 | Even displacement into $01:C12E. Read again after the handler, including the destruction path. | `01:C0EE`, `01:C0F3`, `01:C161`, `01:C173`, `01:C183`, `01:C25C` |
| Actor D | +$08 | 2 | Integer Y. Temporarily offset by twelve only for the body effect request. | `01:C13E`, `01:C145`, `01:C151` |
| Actor D | +$0F | 1 | Negative marker releases step four. | `01:C176`, `01:C178` |
| Actor D | +$1A | 2 | Horizontal velocity reused as Y scratch. Cleared on both success and failure. | `01:C140`, `01:C14F`, `01:C153` |
| Actor D | +$20 | 2 | Descriptor offset for the falling head. | `01:C244`, `01:C247` |
| Actor D | +$27 | 1 | One health point restored before shared receiver processing. | `01:C15D`, `01:C0FB`, `01:C102` |
| Actor D | +$2B | 1 | Terrain contact bit two suppresses falling and schedules the burst. | `01:C24F`, `01:C251`, `01:C253` |
| Actor D | +$33 | 1 | Constant 40 in the surviving-head setup. The retained capture keeps this value through the firing cycles. | `01:C16F` |
| Actor D | +$35 | 1 | Countdown seeded with six and consumed on the next visit. | `01:C159`, `01:C164` |
| Actor D | +$36 | 2 | Support effect slot address or zero. The direct head hit releases it before effect allocation. | `01:C18F`, `01:C192` |
| WRAM | $09D6 | 2 | Item draw seed consumed at the direct hit, one visit later for the falling-head landing path. | `01:C198` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `01:C12E` | `3C C1` | `01` | `01:C13C` | `01:C0F0` | Body burst. |
| `01:C130` | `64 C1` | `01` | `01:C164` | `01:C0F0` | Publish debris. |
| `01:C132` | `76 C1` | `01` | `01:C176` | `01:C0F0` | Wait for marker. |
| `01:C134` | `86 C1` | `01` | `01:C186` | `01:C0F0` | Watch the player. |
| `01:C136` | `D6 C1` | `01` | `01:C1D6` | `01:C0F0` | Firing phase. |
| `01:C138` | `42 C2` | `01` | `01:C242` | `01:C0F0` | Falling head. |
| `01:C13A` | `5F C2` | `01` | `01:C25F` | `01:C0F0` | Explode and retire. |
| `01:C245` | `EA C2` | `06` | `06:C2EA` | `01:C244` | Immediate offset of the head descriptor in DBR $06. |
| `01:C0FC` | `98 C2` | `01` | `01:C298` | `01:C0FB` | Probe receiver zero (support) after the selected handler returns. |
| `01:C103` | `98 C2` | `01` | `01:C298` | `01:C102` | Probe receiver two (head) after a missed or skipped support test. |
| `01:C14A` | `F0 E0 08` | encoded | `08:E0F0` | `01:C149` | Request positional command $23 and try a type-two effect at the displaced coordinate. |
| `01:C165` | `BD C2` | `01` | `01:C2BD` | `01:C164` | Predecrement +$35 down to zero, including on allocation failure. Publish ID $2B subtypes $98..$94 where possible. |
| `01:C16A` | `90 C6 08` | encoded | `08:C690` | `01:C169` | Install selector seven after the allocation loop. |
| `01:C17E` | `90 C6 08` | encoded | `08:C690` | `01:C17D` | Install selector six. |
| `01:C18B` | `98 C2` | `01` | `01:C298` | `01:C18A` | Probe receiver two now. The same early poll occurs in step eight at $01:C1D8. |
| `01:C190` | `AC C2` | `01` | `01:C2AC` | `01:C18F` | Clear all four leading bytes of the linked slot and the link word. A burst can reuse this freed slot. |
| `01:C193` | `F0 E0 08` | encoded | `08:E0F0` | `01:C192` | Attempt an explosion at the original head actor coordinates. |
| `01:C199` | `F5 DF 08` | encoded | `08:DFF5` | `01:C198` | Roll item row zero before selecting retirement. |
| `01:C24C` | `5E CD 08` | encoded | `08:CD5E` | `01:C24B` | Resolve contact at the current position. |
| `01:C256` | `8D D9 00` | encoded | `00:D98D` | `01:C255` | Integrate once, then return to the post-step receiver checks. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 01:C0EE

Bind the step table and shared support check.

```asm
; Source    M   X   Instruction       Interpretation
01:C0EE   8   8   LDX $03           ; Use the even step byte as a word-table displacement.
01:C0F0   8   8   JSR ($C12E,X)     ; Return here even if a step has switched the major routine to four.
01:C0F3   8   8   LDA $03
01:C0F5   8   8   CMP #$0A          ; Compare the updated step against ten.
01:C0F7   8   8   BCS $01:C100      ; Steps ten and twelve skip support.
01:C0F9   8   8   LDA #$00
01:C0FB   8   8   JSR $C298         ; Probe receiver zero (support) after the selected handler returns.
01:C0FE   8   8   BNE $01:C114      ; A nonzero result unlinks and enters step ten. Otherwise the shared code tries the head.
```

### 01:C100

Shared head check after the step.

```asm
; Source    M   X   Instruction       Interpretation
01:C100   8   8   LDA #$02
01:C102   8   8   JSR $C298         ; Probe receiver two (head) after a missed or skipped support test.
01:C105   8   8   BNE $01:C126      ; A hit here unlinks and sets step twelve for a later visit.
```

### 01:C13C

Step zero bursts twelve pixels below the actor.

```asm
; Source    M   X   Instruction       Interpretation
01:C13C   8   8   REP #$21          ; A16 and C clear. Use the horizontal velocity word to save the integer Y.
01:C13E  16   8   LDA $08
01:C140  16   8   STA $1A
01:C142  16   8   ADC #$000C        ; Add twelve without changing the fractional Y byte.
01:C145  16   8   STA $08
01:C147  16   8   SEP #$20
01:C149   8   8   JSL $08E0F0       ; Request positional command $23 and try a type-two effect at the displaced coordinate.
01:C14D   8   8   REP #$20
01:C14F  16   8   LDA $1A
01:C151  16   8   STA $08           ; Restore Y even if no effect slot was available.
01:C153  16   8   STZ $1A           ; Clear the temporary word. The vertical velocity survives this handler.
01:C155  16   8   SEP #$20
01:C157   8   8   LDA #$06
01:C159   8   8   STA $35           ; The predecrement fragment loop needs six for five attempts.
01:C15B   8   8   LDA #$01
01:C15D   8   8   STA $27           ; Restore one HP, allowing a new hit in the shared post-step polls.
01:C15F   8   8   LDA #$02
01:C161   8   8   STA $03           ; Next step two creates fragments.
01:C163   8   8   RTS
```

### 01:C164

Step two consumes the five fragment attempts.

```asm
; Source    M   X   Instruction       Interpretation
01:C164   8   8   JSR $C2BD         ; Predecrement +$35 down to zero, including on allocation failure. Publish ID $2B subtypes $98..$94 where possible.
01:C167   8   8   LDA #$07
01:C169   8   8   JSL $08C690       ; Install selector seven after the allocation loop.
01:C16D   8   8   LDA #$28
01:C16F   8   8   STA $33           ; Write 40 to +$33. The next marker check does not decrement this value.
01:C171   8   8   LDA #$04
01:C173   8   8   STA $03           ; Step four waits for script completion.
01:C175   8   8   RTS
```

### 01:C176

Step four waits on animation bit seven.

```asm
; Source    M   X   Instruction       Interpretation
01:C176   8   8   LDA $0F
01:C178   8   8   BMI $01:C17B      ; N clear returns immediately and still allows the common checks.
01:C17A   8   8   RTS
```

### 01:C17B

Switch to watching.

```asm
; Source    M   X   Instruction       Interpretation
01:C17B   8   8   LDA #$06
01:C17D   8   8   JSL $08C690       ; Install selector six.
01:C181   8   8   LDA #$06
01:C183   8   8   STA $03           ; The next state-specific head check occurs one visit later.
01:C185   8   8   RTS
```

### 01:C186

Step six tests head before the common support-first suffix.

```asm
; Source    M   X   Instruction       Interpretation
01:C186   8   8   SEP #$20
01:C188   8   8   LDA #$02
01:C18A   8   8   JSR $C298         ; Probe receiver two now. The same early poll occurs in step eight at $01:C1D8.
01:C18D   8   8   BEQ $01:C1A3      ; Z set continues into the known facing and proximity code. A head hit takes the fallthrough.
01:C18F   8   8   JSR $C2AC         ; Clear all four leading bytes of the linked slot and the link word. A burst can reuse this freed slot.
```

### 01:C192

Commit the direct head hit in the same visit.

```asm
; Source    M   X   Instruction       Interpretation
01:C192   8   8   JSL $08E0F0       ; Attempt an explosion at the original head actor coordinates.
01:C196   8   8   LDA #$00
01:C198   8   8   JSL $08DFF5       ; Roll item row zero before selecting retirement.
01:C19C   8   8   LDA #$04
01:C19E   8   8   STA $01           ; Switch major mode to four.
01:C1A0   8   8   STA $02           ; Also select action four, leaving the step intact. The next major dispatch goes to $01:C294.
01:C1A2   8   8   RTS
```

### 01:C242

Step ten tests terrain before integration.

```asm
; Source    M   X   Instruction       Interpretation
01:C242   8   8   REP #$20
01:C244  16   8   LDA #$C2EA        ; Install $06:C2EA, dy=−13, half extents (5,5).
01:C247  16   8   STA $20
01:C249  16   8   SEP #$20
01:C24B   8   8   JSL $08CD5E       ; Resolve contact at the current position.
01:C24F   8   8   LDA $2B
01:C251   8   8   BIT #$04
01:C253   8   8   BNE $01:C25A      ; Bit two selects landing. Only the non-floor path applies gravity.
01:C255   8   8   JSL $00D98D       ; Integrate once, then return to the post-step receiver checks.
01:C259   8   8   RTS
```

### 01:C25A

Defer destruction to the next visit.

```asm
; Source    M   X   Instruction       Interpretation
01:C25A   8   8   LDA #$0C          ; Step twelve at $01:C25F requests an explosion and row-zero draw on the next dispatch.
01:C25C   8   8   STA $03
01:C25E   8   8   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-actor-hanged-reploid.md`
- `docs/parity/native-code/x2/x2-pool-f653-0f.md`
- `docs/parity/native-code/x2/x2-pool-fa37-03.md`
- `docs/parity/native-code/x2/x2-shared-01c2f6.md`
- `XSharp.Enemies.X2/Enemies/Functional/HangedReploidMotion.cs`
- `XSharp.Enemies.X2/Enemies/Functional/HangedReploid.cs`
- `XSharp.Tests/Fixtures/Enemies/hanged-reploid-maps.txt`
- `docs/enemies/native/hanged-reploid-validation.md`
- `XSharp.Tests/HangedReploidDamageTests.cs`
- `docs/enemies/native/captures/hanged-reploid-head-actors.csv`
- `docs/enemies/native/captures/hanged-reploid-head-zones.csv`
- `docs/enemies/native/captures/hanged-reploid-head-cues.csv`
- `tools/parity/test_x2_bank01_reploid.py`

## Open questions

- The regression uses a source capture with 733 actor visits after the initial record, plus 593 projectile rows including setup and terminal records. With the reconstructed opening collision map, camera (player X − 128,760), captured player positions, a reserved effect slot and a synthetic ID $02 body overlap at frame 16803, each $00:D15A hostile-shot pass precedes $00:D211. All 17 actor/shot fields, active hostile slots and 13 command requests match. The first parent request is $23 on frame 16804. The first projectile is allocated at $1318 in mode zero on 16902 and issues $41 on 16920. Twelve impacts alternate between $1318 and $1358.
- The head_overlap_samples comparison starts from (373,872), lets the hanging actor sway to (374,872) and enters state eight through a real body receiver. For each of steps 0, 6 and 8, an independent ID $02 candidate in $1118 at X=374 uses $06:B5EA, facing left, dx=−6, dy=0 and half extents (19,9). A vertical sweep of Y=810..890 gives support at 814..862 and head at 863..873 in step zero. Steps six and eight instead give support at 814..844 and head at 845..873. Every other sample misses. At Y=859, step zero sets step ten. Steps six and eight request command $23 and roll row zero, producing item ID $02 subtype $02 and seed $02D2 from $00D0.
- XSharp HangedReploid.SelectHitZone checks SupportBox first for every step below ten. A separate .NET comparison of the 243 inputs returns support at 815..861 and head at 862..872 in all three steps. The 41 disagreements include 34 where both receivers overlap strictly (845..861 at steps six and eight), two outer edges at 814 and 873 on all three steps, and the support edge 862 on step zero. The ROM counts edge equality. The role of the active step is independently visible at Y=859, away from both edges. The engine test on the retained body-hit capture alone cannot reveal this priority issue.
- These tests supply the weapon candidate and position. They do not demonstrate how often a live shot reaches this arrangement. Neither the captured head path nor the synthetic contacts establish full-game scheduling, a common X1/X3 damage order, rendered output or command playback. For a falling-head check use Y=963 and 964 above the same platform. The latter snaps to 967 and schedules step twelve, with the burst and item delayed one visit.
