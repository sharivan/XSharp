# X1 — Capsule exit request and the one-visit crystal marker

X1 USA v1.0, $84:A01D at headerless file offset $02201D. This distinct entry between $84:A014 and $84:A026 completes the capsule handoff begun in x1-actor-4e. Actor $4D waits 30 visits after the outgoing overlay attempt, requests player action $38, then waits another 60. The independent player handler requests the crystal on its tenth visit and idle on visit 59 in both standard pose groups. Failed effect allocation does not alter those two deadlines.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor direct page | +$03 | 1 | Parent acquisition offset $08, $0A, $0C or $0E on this path. | `87:CCB2`, `87:CDA1`, `87:CDB3`, `87:CDCA` |
| Actor direct page | +$33 | 1 | Parent countdown. Independent of the player's pose clock. | `87:CD9B`, `87:CDA5`, `87:CDAD`, `87:CDB7`, `87:CDBE` |
| D = $0BA8 | +$02 | 2 | Action and one-time latch. | `84:A01F`, `84:A022`, `81:829C`, `81:92ED`, `81:95D2` |
| D = $0BA8 | +$0F | 1 | Eight visits before marker one is published on the tick at visit nine. Consume it before the next tick. | `81:92F6`, `81:92FD`, `81:9309` |
| D = $0BA8 | +$30 | 1 | Protection input cleared by the parent after 60 visits. | `87:CDC2` |
| Small slot X | +$0A | 2 | ID and subtype. | `81:9A9A`, `81:9A9F` |
| Small slot X | +$05 and +$08 | 2 | Integer position words. | `81:9AB7`, `81:9ABC` |
| Group $00 at $AF:A210 | +$009C | 2 | Selector $4E. Add the word to the group base for $AF:A2C5. Initial duration 8, marker $00 and image $50. | `81:92F1` |
| Group $18 at $AF:A210 | +$009C | 2 | Selector $4E. Add the word to the group base for $AF:A2C5. Initial duration 8, marker $00 and image $50. | `81:92F1` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `81:82D9` | `E9 92` | `81` | `81:92E9` | `81:829E` | Player action $38. |
| `87:CCBF` | `9B CD` | `87` | `87:CD9B` | `87:CCB4` | Offset eight. |
| `87:CCC1` | `AD CD` | `87` | `87:CDAD` | `87:CCB4` | Offset ten. |
| `87:CCC3` | `BE CD` | `87` | `87:CDBE` | `87:CCB4` | Offset twelve. |
| `87:CDAA` | `CD CE` | `87` | `87:CECD` | `87:CDA9` | Outgoing overlay. Failure does not retry. |
| `87:CDBA` | `1D A0 84` | encoded | `84:A01D` | `87:CDB9` | Request action $38 once. |
| `81:92F2` | `07 8F 84` | encoded | `84:8F07` | `81:92F1` | Select $4E. No tick here. |
| `81:92FB` | `CC 95` | `81` | `81:95CC` | `81:92FA` | Negative requests idle immediately, without ticking. |
| `81:9303` | `CD 88 80` | encoded | `80:88CD` | `81:9302` | Request $2D on carry. |
| `81:9307` | `89 9A` | `81` | `81:9A89` | `81:9306` | Attempt the auxiliary effect. |
| `81:930A` | `EA 8E 84` | encoded | `84:8EEA` | `81:9309` | Tick even after a full pool. |
| `81:9A8C` | `7B 8A 80` | encoded | `80:8A7B` | `81:9A8B` | Submit resource selector $16 before testing capacity. |
| `81:9A90` | `D3 82 82` | encoded | `82:82D3` | `81:9A8F` | Find a free small slot. Return X16 and Z set on success. |
| `AF:A000` | `10 A2 AF` | encoded | `AF:A210` | `81:92F1` | Group $00. Each selector addresses a relative word from this base. |
| `AF:A048` | `10 A2 AF` | encoded | `AF:A210` | `81:92F1` | Group $18. Each selector addresses a relative word from this base. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `86:EE20` | `036E20` | `87:CDE1` | 6 | 1 | 1 | 6 | Default bindings copied after the final countdown. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 87:CCB2

Parent $4D acquisition dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
87:CCB2   8   8   LDX $03
87:CCB4   8   8   JMP ($CCB7,X)     ; The acquisition offset is +$03. The child uses its own direct page.
```

### 87:CD9B

Parent offset eight from x1-actor-4e.

```asm
; Source    M   X   Instruction       Interpretation
87:CD9B   8   8   DEC $33
87:CD9D   8   8   BNE $87:CDAC
87:CD9F   8   8   LDA #$0A
87:CDA1   8   8   STA $03           ; Advance to $0A before the allocation attempt.
87:CDA3   8   8   LDA #$1E
87:CDA5   8   8   STA $33           ; Seed a 30-visit wait.
87:CDA7   8   8   LDA #$01
87:CDA9   8   8   JSR $CECD         ; Outgoing overlay. Failure does not retry.
87:CDAC   8   8   RTS
```

### 87:CDAD

Offset $0A.

```asm
; Source    M   X   Instruction       Interpretation
87:CDAD   8   8   DEC $33           ; Predecrement.
87:CDAF   8   8   BNE $87:CDBD
87:CDB1   8   8   LDA #$0C
87:CDB3   8   8   STA $03           ; Advance to $0C.
87:CDB5   8   8   LDA #$3C
87:CDB7   8   8   STA $33           ; Independent 60-visit wait.
87:CDB9   8   8   JSL $84A01D       ; Request action $38 once.
87:CDBD   8   8   RTS
```

### 87:CDBE

Offset $0C.

```asm
; Source    M   X   Instruction       Interpretation
87:CDBE   8   8   DEC $33
87:CDC0   8   8   BNE $87:CDEC      ; Early return while pending.
87:CDC2   8   8   STZ $0BD8         ; Clear player +$30.
87:CDC5   8   8   STZ $1F3B
87:CDC8   8   8   LDA #$0E
87:CDCA   8   8   STA $03           ; Advance to walkout.
87:CDCC   8   8   STZ $3B
87:CDCE   8   8   LDA #$01
87:CDD0   8   8   STA $3C           ; Prime walkout countdown for the following visit.
87:CDD2   8   8   LDX #$05
87:CDD4   8   8   LDA $7EFFC0,X     ; Back up six input bindings.
87:CDD8   8   8   STA $7FF008,X
87:CDDC   8   8   DEX
87:CDDD   8   8   BPL $87:CDD4
87:CDDF   8   8   LDX #$05
87:CDE1   8   8   LDA $86EE20,X     ; Install defaults in descending order, as in x1-service-80e596.
87:CDE5   8   8   STA $7EFFC0,X
87:CDE9   8   8   DEX
87:CDEA   8   8   BPL $87:CDE1
87:CDEC   8   8   RTS
```

### 84:A01D

Request action $38 by long call. M8/X8 with actor D and DBR $86. PBR changes for this call, D and DBR do not.

```asm
; Source    M   X   Instruction       Interpretation
84:A01D   8   8   LDA #$38          ; A low = $38. N and Z clear. C, V, hidden B and both indices are unchanged on RTL.
84:A01F   8   8   STA $0BAA         ; Absolute player action.
84:A022   8   8   STZ $0BAB         ; Clear substate. Leave player +$6E unchanged.
84:A025   8   8   RTL
```

### 81:829C

Player D=$0BA8 after common preparation. M8/X8, DBR $86.

```asm
; Source    M   X   Instruction       Interpretation
81:829C   8   8   LDX $02
81:829E   8   8   JMP ($82A1,X)     ; Even byte offset in the player action table.
```

### 81:92E9

Initial player visit.

```asm
; Source    M   X   Instruction       Interpretation
81:92E9   8   8   LDX $03
81:92EB   8   8   BNE $81:92F6
81:92ED   8   8   INC $03           ; Use +$03 as a latch, not a table offset.
81:92EF   8   8   LDA #$4E
81:92F1   8   8   JSL $848F07       ; Select $4E. No tick here.
81:92F5   8   8   RTS
```

### 81:92F6

Every following visit.

```asm
; Source    M   X   Instruction       Interpretation
81:92F6   8   8   LDA $0F
81:92F8   8   8   BPL $81:92FD      ; Test sign before bit zero.
81:92FA   8   8   JMP $95CC         ; Negative requests idle immediately, without ticking.
```

### 81:92FD

Nonnegative marker.

```asm
; Source    M   X   Instruction       Interpretation
81:92FD   8   8   LSR A             ; Move bit zero into C.
81:92FE   8   8   BCC $81:9309
81:9300   8   8   LDA #$2D
81:9302   8   8   JSL $8088CD       ; Request $2D on carry.
81:9306   8   8   JSR $9A89         ; Attempt the auxiliary effect.
81:9309   8   8   JSL $848EEA       ; Tick even after a full pool.
81:930D   8   8   RTS
```

### 81:9A89

Marker service from x1-service-8196dc.

```asm
; Source    M   X   Instruction       Interpretation
81:9A89   8   8   LDY #$16
81:9A8B   8   8   JSL $808A7B       ; Submit resource selector $16 before testing capacity.
81:9A8F   8   8   JSL $8282D3       ; Find a free small slot. Return X16 and Z set on success.
```

### 81:9A93

Auxiliary effect.

```asm
; Source    M   X   Instruction       Interpretation
81:9A93   8  16   BNE $81:9ABF      ; On failure skip all effect writes.
81:9A95   8  16   INC $0000,X
81:9A98   8  16   LDA #$10
81:9A9A   8  16   STA $000A,X       ; ID $10.
81:9A9D   8  16   LDA #$2D
81:9A9F   8  16   STA $000B,X       ; Subtype $2D.
81:9AA2   8  16   LDA $11
81:9AA4   8  16   STA $0011,X       ; Copy attributes.
81:9AA7   8  16   LDA #$30
81:9AA9   8  16   STA $7F839B       ; Set the two control bytes only on success.
81:9AAD   8  16   LDA #$08
81:9AAF   8  16   STA $7F829B
81:9AB3   8  16   REP #$21
81:9AB5  16  16   LDA $05
81:9AB7  16  16   STA $0005,X       ; Copy integer X and Y. Fractional bytes are left alone.
81:9ABA  16  16   LDA $08
81:9ABC  16  16   STA $0008,X
81:9ABF  16  16   SEP #$30          ; Return M8/X8.
81:9AC1   8   8   RTS
```

### 81:95CC

Idle request.

```asm
; Source    M   X   Instruction       Interpretation
81:95CC   8   8   SEP #$30
81:95CE   8   8   STZ $55           ; Clear +$55 and +$2F.
81:95D0   8   8   STZ $2F
81:95D2   8   8   STZ $02           ; Clear player action and substate. Retain speeds for the next controller visit.
81:95D4   8   8   STZ $03
81:95D6   8   8   RTS
```

## Sources

- `docs/parity/native-code/x1/x1-actor-4e.md`
- `docs/parity/native-code/x1/x1-player-states.md`
- `docs/parity/native-code/x1/x1-service-8196dc.md`
- `docs/parity/native-code/x1/x1-service-80e596.md`
- `XSharp/Engine/Players/X1ArmorCapsuleAcquisitionControl.cs`
- `XSharp/Engine/Players/X1CapsulePlayerAnimation.cs`
- `XSharp/Engine/Entities/Objects/X1CapsulePlayerScene.cs`
- `XSharp/Engine/Players/X1CapsulePlayerData.g.cs`
- `tests/XSharp.LevelSmoke/X1CapsulePlayerSmoke.cs`
- `tools/parity/test_x1_bank03.py`

## Open questions

- Regression case. On visit nine marker one is visible. Visit ten requests $2D and tries one effect. Occupy all 32 small slots and verify no effect writes, no retry and unchanged idle timing. Selector $4E durations 8, 1 and 48 precede a negative marker published on visit 58. The controller clears the action on 59 despite that entry's duration of 32.
- X1ArmorCapsuleAcquisitionControl requests the exit pose between the same 30 and 60 counts. X1CapsulePlayerAnimation checks sign and the one-visit marker before ticking. X1CapsulePlayerScene requests the command before TryCreate and separates IdleInitialization. The managed entity budget and the native 32-slot pool are different admission mechanisms.
- The probes test each scheduler independently. Measure the ordering between body and player updates, the occupied slot distribution and the first normal movement after walkout before claiming end-to-end parity. Other titles' capsule sequences are outside this measurement.
