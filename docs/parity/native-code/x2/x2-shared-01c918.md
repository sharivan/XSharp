# X2 — Pararoid body reacquires its own hitbox and saved HP on action $0E

Entry `$01:C918` at file offset `$00C918` in the unheadered image. X2 USA. The ID $12 action dispatcher uses byte index $0E at $01:C477, one enemy pass after the chassis reaches $04:89BC in the ordinary ascending slot order. D=$0D18, DBR=$06, M8/X8, decimal clear. The body installs contact descriptor $06:C320, copies the saved byte $7F:CDB7 into +$27, restores damage and response fields and selects animation $18. It commits action four and clears the substep, the linked-controller phase and the byte at +$33. RTS returns with A.low=4, byte indexes, N=Z=0 and the current D. The outer caller still ticks the selected animation on this visit.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Body at D | +$02 | 1 | Action offset $0E on entry, four on return. | `01:C475`, `01:C93B` |
| Body at D | +$03 | 1 | Substep reset for the next action. | `01:C93D` |
| Body at D | +$12 | 1 | Display group zero. | `01:C937` |
| Body at D | +$20 | 2 | Near address of the collision record in bank $06. | `01:C91D` |
| Body at D | +$26 | 1 | Contact damage restored to two. | `01:C929` |
| Body at D | +$27 | 1 | Restored HP byte at the body, distinct from the armor's HP. | `01:C925` |
| Body at D | +$28 | 1 | Weapon-response row two. | `01:C92D` |
| Body at D | +$33 | 1 | Pending hit counter cleared after the handoff. | `01:C941` |
| Body at D | +$39 | 1 | Attached phase cleared again on the receiving side. | `01:C93F` |
| WRAM | $7F:CDB7 | 1 | Source of the saved body HP. | `01:C921` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `01:C47F` | `8F C4` | `01` | `01:C48F` | `01:C477` | Action offset $00. Choose a script. |
| `01:C481` | `B8 C4` | `01` | `01:C4B8` | `01:C477` | Action offset $02. Short jump. |
| `01:C483` | `EF C4` | `01` | `01:C4EF` | `01:C477` | Action offset $04. High jump after release. |
| `01:C485` | `26 C5` | `01` | `01:C526` | `01:C477` | Action offset $06. Jump and exit flight. |
| `01:C487` | `F2 C5` | `01` | `01:C5F2` | `01:C477` | Action offset $08. Descend and rebuild. |
| `01:C489` | `26 C7` | `01` | `01:C726` | `01:C477` | Action offset $0A. Wait. |
| `01:C48B` | `23 C8` | `01` | `01:C823` | `01:C477` | Action offset $0C. Opening sequence. |
| `01:C48D` | `18 C9` | `01` | `01:C918` | `01:C477` | Action offset $0E, body release handler. |
| `01:C91B` | `20 C3` | `06` | `06:C320` | `01:C91A` | The immediate descriptor offset is used under DBR=$06. |
| `01:C47B` | `73 C6 08` | encoded | `08:C673` | `01:C47A` | Advance the selected animation after the action handler returns. |
| `01:C932` | `90 C6 08` | encoded | `08:C690` | `01:C931` | Bind its initial animation record. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 01:C475

Body dispatch and common animation tick.

```asm
; Source    M   X   Instruction       Interpretation
01:C475   8   8   LDX $02           ; Load the action byte with byte indexes.
01:C477   8   8   JSR ($C47F,X)     ; Use it directly as a word-table displacement.
01:C47A   8   8   JSL $08C673       ; Advance the selected animation after the action handler returns.
01:C47E   8   8   RTS               ; Return to the surrounding body routine.
```

### 01:C918

Action $0E, reached on the next enemy scan in the fixture.

```asm
; Source    M   X   Instruction       Interpretation
01:C918   8   8   REP #$20          ; Select word A while retaining byte indexes.
01:C91A  16   8   LDA #$C320        ; Load the offset of the detached contact descriptor.
01:C91D  16   8   STA $20           ; Publish $C320 with the caller's DBR=$06.
01:C91F  16   8   SEP #$20          ; Select byte A.
01:C921   8   8   LDA $7FCDB7       ; Read the saved body HP directly from bank $7F.
01:C925   8   8   STA $27           ; Restore that byte without comparing it to the armor HP.
01:C927   8   8   LDA #$02          ; Load two.
01:C929   8   8   STA $26           ; Set the body contact damage.
01:C92B   8   8   LDA #$02          ; Reload two.
01:C92D   8   8   STA $28           ; Select the body's weapon-response row.
01:C92F   8   8   LDA #$18          ; Load the detached selector $18.
01:C931   8   8   JSL $08C690       ; Bind its initial animation record.
01:C935   8   8   LDA #$00          ; Choose draw group zero.
01:C937   8   8   STA $12           ; Publish the group.
01:C939   8   8   LDA #$04          ; Select the next body action.
01:C93B   8   8   STA $02           ; Store four. It is not dispatched recursively.
01:C93D   8   8   STZ $03           ; Clear the new substep.
01:C93F   8   8   STZ $39           ; Clear the attached-controller phase.
01:C941   8   8   STZ $33           ; Reset the byte incremented while the linked chassis reports bit zero.
01:C943   8   8   RTS               ; Return to $01:C47A for the common animation tick.
```

## Sources

- `docs/parity/native-code/x2/x2-actor-15.md`
- `docs/parity/native-code/x2/x2-actor-pararoid-s38.md`
- `docs/parity/native-code/x2/x2-shared-048516.md`
- `docs/parity/native-code/x2/x2-shared-048607.md`
- `docs/parity/native-code/x2/x2-shared-01c8b7.md`
- `docs/parity/native-code/x2/x2-service-08c690.md`
- `tools/parity/test_x2_bank04_pararoid.py`
- `XSharp.Tests/Fixtures/Enemies/pararoid-s38-junk.csv`
- `tests/XSharp.LevelSmoke/PararoidS38Smoke.cs`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidS38.cs`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidS38Armor.cs`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidS38Junk.cs`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidS38JunkMotion.cs`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidS38Free.cs`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidS38FreeMotion.cs`
- `tools/parity/test_x2_pararoid_release.py`
- `tools/parity/test_x2_pararoid_free.py`
- `tools/parity/native_pararoid_choice.py`

## Open questions

- In the controlled first-room regression the armor reaches zero while the body retains 36 HP. The supplied saved byte is also 36. The listing establishes the source of the copy. No test in this module varies the saved byte independently. The call preceding the chassis request still uses the attached body path. The next scan observes the $0E request, executes $01:C918 exactly once and leaves +$02=4. In the wait scenario the chassis posts $0E on visit 131. On 132 the body still has integer Y=426. The earlier slot no longer follows the chassis when it moves through Y=427 on that visit.
- Seeds 301, 305 and 308 are supplied before the choice at logic tick 190. The armor receives the same ID $02 weapon-pool contact on the following pass. For the three lethal cases the first free body visit is 253, 269 or 132. PararoidS38.DetachArmor clears invincibility and starts a separate free controller. In the native-chassis-detach study this managed handoff always follows 225 updates. The study isolates the armor timer and compares handoff timing. It does not establish the rest of the free controller trajectory or a full room replay.
- test_x2_pararoid_free.py separately starts from the stage 1 second-room request at archived frame 19040. The pending action $0E selects $01:C918, preserving script base seven. x2-shared-01c48f follows the subsequent choice. The eight dispatch words here include the seven other actions for context. Body sampling uses the captured player coordinates, without replaying the damage that produced the original request.
