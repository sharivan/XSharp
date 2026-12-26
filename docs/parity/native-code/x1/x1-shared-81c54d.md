# X1 — Launch Octopus damage return, interruption and resume

X1 USA v1.0, $81:C54D at headerless file offset $00C54D. Phase four calls an attack before the weapon sweep. A damaging hit may preempt the next action for sixteen visits. Its first visit already spends one of sixty recovery ticks. On a third cutter hit the replacement snapshot resumes a fall, even if no fragment could be allocated. A lethal result wins over the recovery gate. See x1-pool-f3cf-07 for the existing fragment loop and common post-decrement contact path, and x1-pool-f793-1d for the resistance choice.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor direct page | +$01 | 1 | Life phase. Six starts defeat. | `81:C5BA` |
| Actor direct page | +$02 | 1 | Even attack byte offset. | `81:C559`, `81:C55F`, `81:C5BC`, `81:C980` |
| Actor direct page | +$03 | 1 | Step. The ordinary hurt path preserves it. | `81:C5BE`, `81:C997`, `81:C9AC` |
| Actor direct page | +$10 | 1 | Interrupted animation marker. | `81:C567`, `81:C992` |
| Actor direct page | +$2C | 1 | Interrupted image. | `81:C563`, `81:C982` |
| Actor direct page | +$31 | 2 | Interrupted animation cursor. | `81:C56F`, `81:C573`, `81:C986`, `81:C98A` |
| Actor direct page | +$3C | 1 | Recovery countdown, unrelated to the length of the hurt script. | `81:C551`, `81:C557` |
| Actor direct page | +$3D | 1 | Attack for restoration. | `81:C55B`, `81:C97E` |
| Actor direct page | +$3E | 1 | Ticks to restore. | `81:C56B`, `81:C98E` |
| Low WRAM | $0BD8 | 1 | Player restriction bits. | `81:C5C2` |
| Low WRAM | $1F0C | 1 | Room lock, tested by contact and capture. | `81:C5C5` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `81:C578` | `35 CA` | `81` | `81:CA35` | `81:C577` | Pose by arm state, selector five or fourteen. |
| `81:C57D` | `A2 88 80` | encoded | `80:88A2` | `81:C57C` | Queue CPU request $13. Fall through to x1-pool-f3cf-07, whose weapon columns 13 and 22 can replace the snapshot. |
| `81:C5CB` | `35 CA` | `81` | `81:CA35` | `81:C5CA` | Select the hurt pose for the current arm state. |
| `81:C5D0` | `A2 88 80` | encoded | `80:88A2` | `81:C5CF` | Queue CPU request $13. |
| `81:C5D4` | `B4 80 82` | encoded | `82:80B4` | `81:C5D3` | Long tail to presentation under byte widths. |
| `81:C977` | `EA 8E 84` | encoded | `84:8EEA` | `81:C976` | Advance the hurt script for group $76. |
| `81:C99E` | `35 CA` | `81` | `81:CA35` | `81:C99D` | Select the disarmed descent pose via index one. |
| `81:C9AF` | `EA 8E 84` | encoded | `84:8EEA` | `81:C9AE` | Pose advance. |
| `81:C9B3` | `E8 81 82` | encoded | `82:81E8` | `81:C9B2` | Integrate the fall. |
| `81:C9B7` | `BE 91 84` | encoded | `84:91BE` | `81:C9B6` | Determine terrain response. |
| `81:C9C1` | `F7 C9` | `81` | `81:C9F7` | `81:C9C0` | Return to x1-launch-octopus attack selection on landing. |
| `81:C5DF` | `76 C9` | `81` | `81:C976` | `81:C536` | Hurt action. |
| `81:C5E1` | `97 C9` | `81` | `81:C997` | `81:C536` | Fall after loss of arms. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 81:C536

Attack dispatch from x1-launch-octopus. The two final table entries select damage states.

```asm
; Source    M   X   Instruction       Interpretation
81:C536   8   8   JSR ($C5D7,X)     ; X=8 or 10. The handler returns to the pre-existing row selection.
```

### 81:C54D

Return from $84:9B43 at $81:C549. DBR $86 and D the boss slot. A, X and Y are eight bits. Z and N encode the sweep result.

```asm
; Source    M   X   Instruction       Interpretation
81:C54D   8   8   BEQ $81:C58E      ; No accepted damage skips to the existing $C58E countdown, including a reflect result.
81:C54F   8   8   BMI $81:C5B8      ; Negative signals defeat. The recovery timer cannot veto this branch.
81:C551   8   8   LDA $3C
81:C553   8   8   BNE $81:C58E      ; An existing recovery still allows HP loss from an enabled column. Suppress an additional interruption.
81:C555   8   8   LDA #$3C
81:C557   8   8   STA $3C           ; Sixty before the common decrement. The stored value at the end of this visit is 59.
81:C559   8   8   LDA $02
81:C55B   8   8   STA $3D           ; Preserve the attack after the attack handler ran, including a newly selected one.
81:C55D   8   8   LDA #$08
81:C55F   8   8   STA $02           ; Select offset eight for the next dispatch. Leave the interrupted step in place.
81:C561   8   8   LDA $17
81:C563   8   8   STA $2C           ; Save the full image byte including the fresh-pose bit.
81:C565   8   8   LDA $0F
81:C567   8   8   STA $10           ; Save marker.
81:C569   8   8   LDA $13
81:C56B   8   8   STA $3E           ; Save time remaining.
81:C56D   8   8   LDA $14
81:C56F   8   8   STA $31
81:C571   8   8   LDA $15
81:C573   8   8   STA $32           ; Save little-endian script cursor. The group remains unchanged.
81:C575   8   8   LDA #$04
81:C577   8   8   JSR $CA35         ; Pose by arm state, selector five or fourteen.
81:C57A   8   8   LDA #$13
81:C57C   8   8   JSL $8088A2       ; Queue CPU request $13. Fall through to x1-pool-f3cf-07, whose weapon columns 13 and 22 can replace the snapshot.
```

### 81:C5B8

Defeat. No shared $C58E recovery decrement or $C5A5 body call.

```asm
; Source    M   X   Instruction       Interpretation
81:C5B8   8   8   LDA #$06
81:C5BA   8   8   STA $01           ; Phase six.
81:C5BC   8   8   STZ $02
81:C5BE   8   8   STZ $03           ; Clear attack and step together.
81:C5C0   8   8   LDA #$01
81:C5C2   8   8   TSB $0BD8         ; OR in bit zero without erasing a higher lock.
81:C5C5   8   8   TSB $1F0C         ; Also set bit zero in the room lock.
81:C5C8   8   8   LDA #$04
81:C5CA   8   8   JSR $CA35         ; Select the hurt pose for the current arm state.
81:C5CD   8   8   LDA #$13
81:C5CF   8   8   JSL $8088A2       ; Queue CPU request $13.
81:C5D3   8   8   JML $8280B4       ; Long tail to presentation under byte widths.
```

### 81:C976

Attack offset eight from $81:C536. The same-bank RTS resumes at $81:C539 before another sweep.

```asm
; Source    M   X   Instruction       Interpretation
81:C976   8   8   JSL $848EEA       ; Advance the hurt script for group $76.
81:C97A   8   8   LDA $0F
81:C97C   8   8   BPL $81:C996      ; Only a set marker sign bit resumes the saved action.
81:C97E   8   8   LDA $3D
81:C980   8   8   STA $02           ; Either the interrupted attack or offset ten for the disarm fall.
81:C982   8   8   LDA $2C
81:C984   8   8   STA $17           ; Restore pose image with its original fresh bit.
81:C986   8   8   LDA $31
81:C988   8   8   STA $14
81:C98A   8   8   LDA $32
81:C98C   8   8   STA $15           ; Restore cursor.
81:C98E   8   8   LDA $3E
81:C990   8   8   STA $13           ; Restore time remaining.
81:C992   8   8   LDA $10
81:C994   8   8   STA $0F           ; Restore marker without advancing the old script or invoking the resumed attack this visit.
81:C996   8   8   RTS
```

### 81:C997

Attack offset ten, first reached on the visit after disarm restoration.

```asm
; Source    M   X   Instruction       Interpretation
81:C997   8   8   LDA $03
81:C999   8   8   BNE $81:C9AE      ; The zero set by $81:CACE admits setup once.
81:C99B   8   8   LDA #$01
81:C99D   8   8   JSR $CA35         ; Select the disarmed descent pose via index one.
81:C9A0   8   8   REP #$20
81:C9A2  16   8   STZ $1C
81:C9A4  16   8   STZ $1A           ; Clear both velocity words.
81:C9A6  16   8   SEP #$20
81:C9A8   8   8   LDA #$2C
81:C9AA   8   8   STA $1E           ; Vertical speed decrement 44.
81:C9AC   8   8   INC $03           ; Step becomes one. Here it is a latch, not a word-table index.
81:C9AE   8   8   JSL $848EEA
81:C9B2   8   8   JSL $8281E8       ; Integrate the fall.
81:C9B6   8   8   JSL $8491BE       ; Determine terrain response.
81:C9BA   8   8   LDA $2B
81:C9BC   8   8   AND #$04
81:C9BE   8   8   BEQ $81:C9C3      ; Bit two clear keeps falling.
81:C9C0   8   8   JMP $C9F7         ; Return to x1-launch-octopus attack selection on landing.
```

### 81:C9C3

No landing yet.

```asm
; Source    M   X   Instruction       Interpretation
81:C9C3   8   8   RTS               ; Return to the sweep.
```

## Sources

- `docs/parity/native-code/x1/x1-launch-octopus.md`
- `docs/parity/native-code/x1/x1-pool-f3cf-07.md`
- `docs/parity/native-code/x1/x1-pool-f793-1d.md`
- `docs/parity/native-code/x1/x1-service-849b03.md`
- `docs/parity/native-code/x1/x1-shared-8088a2.md`
- `XSharp.Bosses.X1/Controllers/LaunchOctopusControl.cs`
- `XSharp.Bosses.X1/Octopus.cs`
- `XSharp.Tests/X1LaunchOctopusControlTests.cs`
- `tools/parity/test_x1_bank81_actors.py`

## Open questions

- Regression case. Run all thirty overlapping weapon columns with normal, recovering, extended and recovering-extended bodies. Column 27 kills in every row. Extended column 28 can subtract sixteen during recovery without saving another action. After a nonlethal cutter hit visit 17 restores the snapshot with 43 recovery ticks left.
- LaunchOctopusControl.WeaponDamage, Receive and Hurt predict these HP losses and the marker-gated resumption. The disarm branch replaces the saved selector and Octopus.OnThink drops the previous animation reference. The native code also restores a fresh disarmed cursor. Compare the actual managed cursor and remaining ticks on resume.
- The probes supply an overlapping active weapon and stop at presentation. They do not establish when each weapon can reach this boss, when later phases finish or a matching X2 or X3 actor.
