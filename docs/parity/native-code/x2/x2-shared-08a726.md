# X2 — Player action $16 selects a capture pose while retaining both velocity words

Entry `$08:A726` at file offset `$042726` in the unheadered image. X2 USA, D=$09D8, DBR=$06, M8/X8 and binary arithmetic. $08:9631 dispatches offset $16 through $08:964A after an accepted $96 request. The setup branch increments phase zero to one and selects script $6D. Later nonzero phases only advance it. The actor issuing capture owns the coordinate writes. The two captures in the Flame Stag checkpoint case preserve different movement words while active.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player at $09D8 | +$03 | 1 | Phase. Zero initializes and one advances. Other nonzero values also skip setup. | `08:A726`, `08:A728`, `08:A72A` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `08:A72F` | `5A C6` | `08` | `08:C65A` | `08:A72E` | The shared setup wrapper calls $08:C690 and returns to the player pass. |
| `08:A732` | `5F C6` | `08` | `08:C65F` | `08:A731` | The wrapper calls $08:C673. No speed or coordinate change is requested here. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 08:A726

Select a script once on capture.

```asm
; Source    M   X   Instruction       Interpretation
08:A726   8   8   LDX $03           ; Read the player phase in X8.
08:A728   8   8   BNE $08:A731      ; Any nonzero phase bypasses setup.
08:A72A   8   8   INC $03           ; The accepted request normally cleared this byte. Increment to one.
08:A72C   8   8   LDA #$6D          ; A8 selects script $6D for the current player group.
08:A72E   8   8   JMP $C65A         ; The shared setup wrapper calls $08:C690 and returns to the player pass.
```

### 08:A731

Advance on subsequent visits.

```asm
; Source    M   X   Instruction       Interpretation
08:A731   8   8   JMP $C65F         ; The wrapper calls $08:C673. No speed or coordinate change is requested here.
```

## Sources

- `docs/parity/native-code/x2/x2-service-08dc3c.md`
- `docs/parity/native-code/x2/x2-player-states.md`
- `docs/parity/native-code/x2/x2-service-08c690.md`
- `docs/parity/native-code/x2/x2-life-cycle.md`
- `docs/parity/native-code/x2/x2-pool-f653-0e.md`
- `docs/parity/native-code/x2/x2-flame-stag.md`
- `docs/parity/native-code/x2/x2-shared-04c722.md`
- `docs/parity/native-code/x2/x2-additional-checkpoints-12.md`
- `docs/bosses/review/flame-stag/Contact.md`
- `docs/bosses/review/flame-stag/Terrain.md`
- `XSharp.Bosses.X2/Controllers/FlameStagControl.cs`
- `XSharp.Bosses.X2/FlameStag.cs`
- `XSharp.Tests/X2FlameStagTerrainTests.cs`
- `XSharp.Tests/X2FlameStagControlTests.cs`
- `XSharp/Engine/Entities/Player.cs`
- `XSharp/Engine/Entities/PlayerCaptureDamage.cs`
- `XSharp.Tests/CapturedPlayerDamageTests.cs`
- `tools/parity/test_x2_bank04_stag_carry.py`

## Open questions

- Use carry_samples(image) in test_x2_bank04_stag_carry.py. The stage 12 hub pad, checkpoint, powered decision and local clock n are detailed in x2-shared-04c7ce. The fixture starts at the hub and seeds the decision RNG. Rendering, sound commands and cooperative waits are outside the measurements. The ordinary player update precedes the actor in the same active gameplay pass.
- At n60 the player remains in hurt with $96 pending. At n61 the filter accepts it, $08:C664 clears the old phase and $08:A72A increments to one. The movement words remain $FF76 and $0040 throughout the 49 lift stores on n61..109. $88 is pending at n110. At n111 fall phase two has horizontal zero and upward $FFC0. The n130 contact during the descent causes the second $96 at n131. At n132 action $16 phase one now retains zero and $FAC0. Those words survive through the impact pass n157.
- With $09CC=79 at the end of n157 the body at (1322,1435) has already asked for release and damage. $0A7B receives $88 then $8E. HP12 becomes seven. The player is still at (1328,1455) in action $16 phase one. On n158 the accepted hurt goes through $08:99D6 and $08:BE74 before the separate body landing. It leaves action $0E, phase two, horizontal $FF76 and upward $0200. At n159 player Y=1453. With $1FD0 mask $04 the same request leaves eight HP and upward $0100, so player Y=1454 on n159. These controls change armor or HP only immediately before impact.
- HP6 unarmored or HP5 armored survives with one. HP5 unarmored or HP4 armored instead adds a third write $8C and the stage enters $D2=6. Its next update increments $09CC twice, first at $00:998A and again at $00:CE8C. The resulting player state is $0C phase two at clock 81. The surviving case counts once and enters hurt at 80. The controls stop before the end of the death scene.
- The managed Player.TryCapture and SetCapturedPose zero the live velocity. ReleaseCaptureIntoFall leaves a living player in fall with zero velocity. The tests OnlyTheCaptorCanReleaseIntoFallOrAwardEnergy and AuthorizedCapturedDamageDebitsHpWithoutHurtPoseKnockbackOrAudio describe that contract. FlameStag.ApplyCapture uses those two separate operations. Native capture does not integrate the retained speeds in this handler. Its nonlethal impact subsequently selects hurt and reloads velocities from the movement table. Recheck actor order in the host when comparing the next full frame.
