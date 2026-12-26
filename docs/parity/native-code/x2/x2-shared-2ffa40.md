# X2 — Stage 05/7 role six, 61-visit shake cadence

Entry `$2F:FA40` at file offset `$17FA40` in the unheadered image. $00:A2E1 requests type $6B role six at the same phase boundary as roles two and twelve. The $2F:F887 dispatch enters this table with D on the owner, DBR=$06 and byte registers. The active mode distinguishes a zero first-call flag from a nonzero wait. On issuance the long tail to $08:DFB2 receives A=60, X from the strength byte and Y=1. It stores A at $1E8A, X at $1E93, Y at $1E8F and $1E91, clears $1E95 and sets mask two at $1E88. The timer consumes 60 later visits before rearming. The next visit issues again.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor at D | +$01 | 1 | Mode offsets zero, two, four. | `2F:FA40`, `2F:FA51`, `2F:FA7D` |
| Actor at D | +$02 | 1 | Nonzero while the timer is active. | `2F:FA54`, `2F:FA58`, `2F:FA78` |
| Actor at D | +$33 | 1 | Sixty-count local wait. | `2F:FA5C`, `2F:FA6B` |
| Actor at D | +$35 | 1 | Request strength from one through four under normal progression. | `2F:FA4D`, `2F:FA5E`, `2F:FA6F`, `2F:FA76` |
| Low WRAM | $1F54 | 1 | Negative exits only on the wait path. | `2F:FA66` |
| Low WRAM | $1E93 | 1 | Camera X argument written by $08:DFB2. | `2F:FA62` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `2F:FA45` | `4B FA` | `2F` | `2F:FA4B` | `2F:FA42` | Initialize strength |
| `2F:FA47` | `54 FA` | `2F` | `2F:FA54` | `2F:FA42` | Start or wait |
| `2F:FA49` | `8D F9` | `2F` | `2F:F98D` | `2F:FA42` | Common retirement |
| `2F:FA63` | `B2 DF 08` | encoded | `08:DFB2` | `2F:FA62` | Tail-call the camera service, which returns to the dispatcher. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 2F:FA40

Dispatch the three modes

```asm
; Source    M   X   Instruction       Interpretation
2F:FA40   8   8   LDX $01           ; Read the current mode.
2F:FA42   8   8   JMP ($FA45,X)     ; Jump through init, active and common cleanup words.
```

### 2F:FA4B

Initialize the strength selector

```asm
; Source    M   X   Instruction       Interpretation
2F:FA4B   8   8   LDA #$01          ; Load one.
2F:FA4D   8   8   STA $35           ; Start at strength one.
2F:FA4F   8   8   LDA #$02          ; Prepare mode two.
2F:FA51   8   8   STA $01           ; Advance the actor mode.
2F:FA53   8   8   RTL               ; Return long.
```

### 2F:FA54

Send the request before any sign check

```asm
; Source    M   X   Instruction       Interpretation
2F:FA54   8   8   LDA $02           ; Test whether a wait is already in progress.
2F:FA56   8   8   BNE $2F:FA66      ; Nonzero selects the timer path.
2F:FA58   8   8   INC $02           ; Mark the request issued.
2F:FA5A   8   8   LDA #$3C          ; Load 60.
2F:FA5C   8   8   STA $33           ; Save it as the local timer and keep A for the request.
2F:FA5E   8   8   LDX $35           ; Load the current X argument.
2F:FA60   8   8   LDY #$01          ; Use Y=1.
2F:FA62   8   8   JML $08DFB2       ; Tail-call the camera service, which returns to the dispatcher.
```

### 2F:FA66

Poll for exit or advance the strength

```asm
; Source    M   X   Instruction       Interpretation
2F:FA66   8   8   LDA $1F54         ; Read the shared exit byte.
2F:FA69   8   8   BMI $2F:FA7B      ; A negative exits before modifying the countdown.
2F:FA6B   8   8   DEC $33           ; Decrement the remaining wait.
2F:FA6D   8   8   BNE $2F:FA7A      ; Nonzero retains the active request.
2F:FA6F   8   8   LDA $35           ; Read current strength.
2F:FA71   8   8   CMP #$04          ; Compare to four.
2F:FA73   8   8   BEQ $2F:FA78      ; Only equality suppresses the increment.
2F:FA75   8   8   INC A             ; Add one.
2F:FA76   8   8   STA $35           ; Store the new strength.
2F:FA78   8   8   STZ $02           ; Clear the start flag for the next visit.
2F:FA7A   8   8   RTL               ; Return.
```

### 2F:FA7B

Select release without another decrement

```asm
; Source    M   X   Instruction       Interpretation
2F:FA7B   8   8   LDA #$04          ; Load cleanup offset four.
2F:FA7D   8   8   STA $01           ; Change mode.
2F:FA7F   8   8   RTL               ; Leave the timer and start flag unchanged.
```

## Sources

- `docs/parity/native-code/x2/x2-additional-checkpoints-05.md`
- `docs/parity/native-code/x2/x2-additional-checkpoints-03.md`
- `docs/parity/native-code/x2/x2-shared-00a6ed.md`
- `docs/parity/native-code/x2/x2-shared-00a702.md`
- `docs/parity/native-code/x2/x2-shared-2ff991.md`
- `docs/parity/native-code/x2/x2-shared-2ffb34.md`
- `XSharp.Enemies.X2/Module.cs`
- `XSharp/Engine/BaseEngine.cs`
- `tools/parity/test_x2_bank00_services.py`
- `tools/parity/test_x2_late_successors.py`

## Open questions

- In the scene probe, role six at $0D98 initializes on 59. It posts on 60,121,182,243,304,365,426,487 with X=1,2,3,4,4,4,4,4. Equality at four holds that value. The scene closes on 517. The sign check precedes the decrement, leaving 31 in the slot's timer while the outer mode becomes four. A further admitted dispatch reaches the common release.
- Negative $1F54 at initialization still permits the first request on the next visit. The wait then consumes the signal without decrementing 60. The test isolates these writes from the role-zero 126-visit polling cycle. XSharp has other camera-shake producers. No equivalent type $6B scene controller is established here. Verify the camera displacement and overlap of simultaneous requests separately.
