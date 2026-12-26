# X2 — Zero part flags, approach and three launch markers in the fixed scene

Entry `$2F:FB93` at file offset `$17FB93` in the unheadered image. The unconditional $00:A76A call supplies D=$0D18. DBR=$06, M8/X8 and binary arithmetic. The first visit sets integer position (320,128), horizontal speed -4 and selector six on sheet $3A. Subsequent visits use +$02 as a program-bank byte displacement. After moving below integer X=40 both followers switch off and selector three starts. Three marker handlers use different comparisons after animation advancement. The first two test bit six, the third rejects negative values before requiring exact equality with $40. The third handler persists until a negative marker selects state eight. Every initialized visit ends in the smaller draw gate. The first visit returns through the animation setter.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Primary D | +$01 | 2 | Initialization byte and active table offset. | `2F:FB93`, `2F:FBC5`, `2F:FBC7`, `2F:FBCF`, `2F:FC07`, `2F:FC23`, `2F:FC41`, `2F:FC64` |
| Primary D | +$05 | 2 | Integer X initialized to 320 and compared after movement. | `2F:FB9C`, `2F:FBE6`, `2F:FBEC` |
| Primary D | +$08 | 2 | Integer Y fixed at 128 in this sequence. | `2F:FBA1` |
| Primary D | +$1A | 4 | Horizontal and upward signed 8.8 speeds. | `2F:FBA6`, `2F:FBA8`, `2F:FBE6` |
| Low WRAM | $1FD6 | 3 | Recovered part flags. The sign of the three-byte AND selects the attribute. | `2F:FBB2`, `2F:FBB5`, `2F:FBB8`, `2F:FBBB` |
| Primary D | +$11 | 2 | Inventory-dependent attribute, then bit six set. Second byte cleared. | `2F:FBBF`, `2F:FBC1`, `2F:FBFD` |
| Primary D | +$0F | 1 | Animation flags consumed via BIT or LDA. | `2F:FC0E`, `2F:FC2A`, `2F:FC48` |
| Primary D | +$16 | 1 | Animation sheet $3A. | `2F:FBAE`, `2F:FBCB`, `2F:FC01`, `2F:FC68` |
| Fixed slots from $0D98 stride $40 | +$00 | 1 | Activation increments. No search or capacity test. | `2F:FC18`, `2F:FC34`, `2F:FC56` |
| Fixed slots from $0D98 stride $40 | +$0B | 1 | Variant 0, 1 or 2 for the next call in this same pass. | `2F:FC1B`, `2F:FC39`, `2F:FC5B` |
| Low WRAM | $1F54 | 1 | Launch count visible to the next iteration. | `2F:FC1E`, `2F:FC3C`, `2F:FC5E` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `2F:FBD8` | `E2 FB` | `2F` | `2F:FBE2` | `2F:FBD1` | Approach. |
| `2F:FBDA` | `0A FC` | `2F` | `2F:FC0A` | `2F:FBD1` | Launch zero. |
| `2F:FBDC` | `26 FC` | `2F` | `2F:FC26` | `2F:FBD1` | Launch one. |
| `2F:FBDE` | `44 FC` | `2F` | `2F:FC44` | `2F:FBD1` | Launch two or finish. |
| `2F:FBE0` | `6D FC` | `2F` | `2F:FC6D` | `2F:FBD1` | Maintain final script. |
| `2F:FBCC` | `90 C6 08` | encoded | `08:C690` | `2F:FBCB` | Select script six and return long without moving. |
| `2F:FBD5` | `59 D8 00` | encoded | `00:D859` | `2F:FBD4` | Tail to the draw window even on state changes. |
| `2F:FBE3` | `73 C6 08` | encoded | `08:C673` | `2F:FBE2` | Advance script six. |
| `2F:FBE7` | `AF D9 00` | encoded | `00:D9AF` | `2F:FBE6` | Add signed horizontal velocity to the position including its fraction. |
| `2F:FC02` | `90 C6 08` | encoded | `08:C690` | `2F:FC01` | Select script three without advancing it here. |
| `2F:FC0B` | `73 C6 08` | encoded | `08:C673` | `2F:FC0A` | Advance the animation before checking the new flags. |
| `2F:FC15` | `1E 85 00` | encoded | `00:851E` | `2F:FC14` | Submit a spatial request with A=$75 using primary X. |
| `2F:FC27` | `73 C6 08` | encoded | `08:C673` | `2F:FC26` | Advance the animation before checking the new flags. |
| `2F:FC31` | `1E 85 00` | encoded | `00:851E` | `2F:FC30` | Submit a spatial request with A=$75 using primary X. |
| `2F:FC45` | `73 C6 08` | encoded | `08:C673` | `2F:FC44` | Advance before loading flags. |
| `2F:FC53` | `1E 85 00` | encoded | `00:851E` | `2F:FC52` | Submit spatial command $76 at the unchanged X. |
| `2F:FC69` | `90 C6 08` | encoded | `08:C690` | `2F:FC68` | Set selector zero. |
| `2F:FC6E` | `73 C6 08` | encoded | `08:C673` | `2F:FC6D` | Advance the new script. No local exit condition. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 2F:FB93

Primary initialization and inventory test.

```asm
; Source    M   X   Instruction       Interpretation
2F:FB93   8   8   LDA $01           ; A nonzero initialization byte enters the local table.
2F:FB95   8   8   BNE $2F:FBCF
2F:FB97   8   8   REP #$20          ; Use word position and velocity writes, keeping byte indexes.
2F:FB99  16   8   LDA #$0140        ; Start outside the right edge.
2F:FB9C  16   8   STA $05
2F:FB9E  16   8   LDA #$0080
2F:FBA1  16   8   STA $08
2F:FBA3  16   8   LDA #$FC00        ; Signed 8.8 velocity is minus four.
2F:FBA6  16   8   STA $1A
2F:FBA8  16   8   STZ $1C
2F:FBAA  16   8   SEP #$20          ; Return to byte registers.
2F:FBAC   8   8   LDA #$3A
2F:FBAE   8   8   STA $16           ; Sheet $3A points at $2F:E489 via $2F:A0AE, as in x2-shared-29c7a7.
2F:FBB0   8   8   LDX #$30
2F:FBB2   8   8   LDA $1FD6         ; Read head, body and legs bytes before intersection.
2F:FBB5   8   8   AND $1FD7
2F:FBB8   8   8   AND $1FD8
2F:FBBB   8   8   BMI $2F:FBBF      ; Keep X=$30 only when all three sign bits are set.
2F:FBBD   8   8   LDX #$32          ; Every other mask selects $32.
2F:FBBF   8   8   STX $11
2F:FBC1   8   8   STZ $12
2F:FBC3   8   8   STZ $18
2F:FBC5   8   8   INC $01           ; Mark initialized.
2F:FBC7   8   8   STZ $02           ; Zero selects the approach.
2F:FBC9   8   8   LDA #$06
2F:FBCB   8   8   JML $08C690       ; Select script six and return long without moving.
```

### 2F:FBCF

Common initialized visit.

```asm
; Source    M   X   Instruction       Interpretation
2F:FBCF   8   8   LDX $02           ; Five word entries addressed by byte offset.
2F:FBD1   8   8   JSR ($FBD8,X)     ; Call one handler with a short return.
2F:FBD4   8   8   JML $00D859       ; Tail to the draw window even on state changes.
```

### 2F:FBE2

Move before testing X.

```asm
; Source    M   X   Instruction       Interpretation
2F:FBE2   8   8   JSL $08C673       ; Advance script six.
2F:FBE6   8   8   JSL $00D9AF       ; Add signed horizontal velocity to the position including its fraction.
2F:FBEA   8   8   REP #$20
2F:FBEC  16   8   LDA $05
2F:FBEE  16   8   CMP #$0028        ; Compare the resulting integer word with 40.
2F:FBF1  16   8   SEP #$20
2F:FBF3   8   8   BCS $2F:FC09      ; M8 after SEP. Carry holds unsigned comparison result including equality.
2F:FBF5   8   8   STZ $0D58         ; Disable both followers before their turn.
2F:FBF8   8   8   STZ $0E58
2F:FBFB   8   8   LDA #$40
2F:FBFD   8   8   TSB $11           ; Set attribute bit six while preserving the inventory variant.
2F:FBFF   8   8   LDA #$03
2F:FC01   8   8   JSL $08C690       ; Select script three without advancing it here.
2F:FC05   8   8   LDA #$02
2F:FC07   8   8   STA $02           ; Offset two waits for the first bit-six marker.
2F:FC09   8   8   RTS
```

### 2F:FC0A

Launch variant 0 on bit six.

```asm
; Source    M   X   Instruction       Interpretation
2F:FC0A   8   8   JSL $08C673       ; Advance the animation before checking the new flags.
2F:FC0E   8   8   BIT $0F           ; BIT copies bit six to V.
2F:FC10   8   8   BVC $2F:FC25      ; Return immediately if V is clear.
2F:FC12   8   8   LDA #$75
2F:FC14   8   8   JSL $00851E       ; Submit a spatial request with A=$75 using primary X.
2F:FC18   8   8   INC $0D98         ; Increment the active byte in fixed slot $0D98.
2F:FC1B   8   8   STZ $0DA3
2F:FC1E   8   8   INC $1F54         ; Raise the count after writing the variant.
2F:FC21   8   8   LDA #$04
2F:FC23   8   8   STA $02           ; Advance the state by two.
2F:FC25   8   8   RTS
```

### 2F:FC26

Launch variant 1 on bit six.

```asm
; Source    M   X   Instruction       Interpretation
2F:FC26   8   8   JSL $08C673       ; Advance the animation before checking the new flags.
2F:FC2A   8   8   BIT $0F           ; BIT copies bit six to V.
2F:FC2C   8   8   BVC $2F:FC43      ; Return immediately if V is clear.
2F:FC2E   8   8   LDA #$75
2F:FC30   8   8   JSL $00851E       ; Submit a spatial request with A=$75 using primary X.
2F:FC34   8   8   INC $0DD8         ; Increment the active byte in fixed slot $0DD8.
2F:FC37   8   8   LDA #$01
2F:FC39   8   8   STA $0DE3
2F:FC3C   8   8   INC $1F54         ; Raise the count after writing the variant.
2F:FC3F   8   8   LDA #$06
2F:FC41   8   8   STA $02           ; Advance the state by two.
2F:FC43   8   8   RTS
```

### 2F:FC44

Third marker has a different predicate.

```asm
; Source    M   X   Instruction       Interpretation
2F:FC44   8   8   JSL $08C673       ; Advance before loading flags.
2F:FC48   8   8   LDA $0F
2F:FC4A   8   8   BMI $2F:FC62      ; A negative byte wins even if bit six is set.
2F:FC4C   8   8   CMP #$40
2F:FC4E   8   8   BNE $2F:FC6C      ; Only $40 proceeds.
2F:FC50   8   8   LDA #$76
2F:FC52   8   8   JSL $00851E       ; Submit spatial command $76 at the unchanged X.
2F:FC56   8   8   INC $0E18         ; Enable the third launch slot by increment.
2F:FC59   8   8   LDA #$02
2F:FC5B   8   8   STA $0E23         ; Use variant two.
2F:FC5E   8   8   INC $1F54         ; Increment the count but retain state six.
2F:FC61   8   8   RTS
```

### 2F:FC62

Negative marker or ordinary fallthrough return.

```asm
; Source    M   X   Instruction       Interpretation
2F:FC62   8   8   LDA #$08          ; Select the persistent last state.
2F:FC64   8   8   STA $02
2F:FC66   8   8   LDA #$00
2F:FC68   8   8   JSL $08C690       ; Set selector zero.
2F:FC6C   8   8   RTS               ; The nonnegative mismatch also returns here.
```

### 2F:FC6D

Final state.

```asm
; Source    M   X   Instruction       Interpretation
2F:FC6D   8   8   JSL $08C673       ; Advance the new script. No local exit condition.
2F:FC71   8   8   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-shared-29c7a7.md`
- `docs/parity/native-code/x2/x2-service-08c690.md`
- `docs/parity/native-code/x2/x2-service-00851e.md`
- `docs/parity/native-code/x2/x2-service-00d25a.md`
- `tools/parity/test_x2_shared_services.py`
- `XSharpShared/Engine/Players/X2/NativeAnimation.cs`
- `XSharp.Enemies.X2/X2ActorCulling.cs`
- `XSharpShared/Engine/Players/X2/BusterAnimationData.cs`
- `XSharp/Engine/Games/GameManager.cs`
- `XSharpShared/Engine/Menus/X2PauseMenuRaster.cs`
- `tools/parity/test_x2_bank00_scenes.py`

## Open questions

- With zero initial fractions the approach reaches X=40 on visit 71 and 36 on visit 72. Relative to selection of script three as visit one, launches occur at 13, 40 and 60 and the return to selector zero at 94. The integrated counters are 84, 111, 131 and 165. The attack at $29:BE7D gives the same relative numbers by testing before advance but advancing on its initial visit. The separate $29:C249 path uses 14, 41 and 61. Those paths request allocated projectiles. This path increments fixed records directly.
- Forced flags $41 and $C0 activate the first two handlers, while neither fires the third. An injected $FF active byte wraps to zero even though the global count advances. Repeating an exact $40 in the third state could issue another request. With the tested real script its marker lasts only one visit. No scheduler or external pause was injected.
- CampaignContext.ZeroParts can supply the three bits. Only mask seven selects attribute $30. A pause menu projection can hide an incomplete set. NativeAnimation.Advance separates selection and ticking but its Script switch and BusterAnimationData lack this sheet. Observe the live transfer into this scene before assigning a narrative outcome to either attribute.
