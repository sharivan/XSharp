# X2 — Violen, contact order and the first accepted buster hit

Entry `$29:A3BE` at file offset `$14A3BE` in the unheadered image. After $29:A3BB dispatches the action, actor $5A resolves terrain and runs the Y=2 Hunter flash helper at $29:A3C2. Then $29:A3C8 tests incoming weapons before outgoing contact. With D on the body, DBR=$06 and byte registers, a zero return skips the damage responses. A positive result starts a 60-visit flash and still checks contact. A negative result installs defeat state four, sets $1F1D=4 and tail-calls the command service without a player collision test. The actor’s action-zero chooser separately parks on action $0E when $09FF masked to seven bits is zero.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor at D | +$01 | 1 | Outer state four after a lethal hit. | `29:A3D2` |
| Actor at D | +$02 | 1 | Death substep cleared on entry. | `29:A3D4` |
| Actor at D | +$03 | 1 | Action $0E initialization marker. | `29:A66B`, `29:A66F` |
| Actor at D | +$11 | 1 | Flash attribute and final facing merge. | `29:A3E7`, `29:A3F5`, `29:A3FB` |
| Actor at D | +$28 | 1 | Receiver row temporarily switched to five after a positive result. | `29:A3EF` |
| Actor at D | +$35 | 1 | 60-count flash timer consumed by the earlier Hunter helper. | `29:A3EB` |
| Low WRAM | $1F1D | 1 | Damage inhibit set to four on the lethal path. | `29:A3D6` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `29:A3BF` | `5E CD 08` | encoded | `08:CD5E` | `29:A3BE` | Resolve terrain before the Hunter flash helper and weapon scan. |
| `29:A3C9` | `9A D7 08` | encoded | `08:D79A` | `29:A3C8` | Check the ordered player weapon pool. |
| `29:A3DC` | `1E 85 00` | encoded | `00:851E` | `29:A3DB` | Tail-call the service. Do not run the outgoing hit or camera tail here. |
| `29:A3E2` | `1E 85 00` | encoded | `00:851E` | `29:A3E1` | Return here after enqueueing it. |
| `29:A3F2` | `52 D7 08` | encoded | `08:D752` | `29:A3F1` | Outgoing contact is still eligible after a surviving hit. |
| `29:A3FE` | `59 D8 00` | encoded | `00:D859` | `29:A3FD` | Tail to camera handling. |
| `29:A674` | `40 AC` | `29` | `29:AC40` | `29:A673` | Tail-call cursor setup. |
| `29:A677` | `54 AC` | `29` | `29:AC54` | `29:A676` | Advance the control cursor without another random choice. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 29:A3BE

Between action dispatch and the existing Y=2 clock note

```asm
; Source    M   X   Instruction       Interpretation
29:A3BE   8   8   JSL $08CD5E       ; Resolve terrain before the Hunter flash helper and weapon scan.
```

### 29:A3C8

Incoming weapon result and lethal early return

```asm
; Source    M   X   Instruction       Interpretation
29:A3C8   8   8   JSL $08D79A       ; Check the ordered player weapon pool.
29:A3CC   8   8   BEQ $29:A3F1      ; Z set bypasses both responses.
29:A3CE   8   8   BPL $29:A3DF      ; With Z clear, nonnegative selects the surviving-hit response.
29:A3D0   8   8   LDA #$04          ; Choose outer state four.
29:A3D2   8   8   STA $01           ; Enter the death dispatcher on the next scan.
29:A3D4   8   8   STZ $02           ; Reset the inner offset to zero.
29:A3D6   8   8   STA $1F1D         ; Publish the same value four as the global contact inhibit.
29:A3D9   8   8   LDA #$21          ; Supply command $21.
29:A3DB   8   8   JML $00851E       ; Tail-call the service. Do not run the outgoing hit or camera tail here.
```

### 29:A3DF

Surviving hit and shared contact tail

```asm
; Source    M   X   Instruction       Interpretation
29:A3DF   8   8   LDA #$21          ; Surviving-hit command.
29:A3E1   8   8   JSL $00851E       ; Return here after enqueueing it.
29:A3E5   8   8   LDA #$0E          ; Mask attribute bits one through three.
29:A3E7   8   8   TRB $11           ; Clear those bits without disturbing the other flags.
29:A3E9   8   8   LDA #$3C          ; Start from 60.
29:A3EB   8   8   STA $35           ; First decrement occurs on a later body scan.
29:A3ED   8   8   LDA #$05          ; Temporary receiver row five.
29:A3EF   8   8   STA $28           ; Expiry in $04:BCD1 will restore the stage-dependent row.
29:A3F1   8   8   JSL $08D752       ; Outgoing contact is still eligible after a surviving hit.
29:A3F5   8   8   LDA $11           ; Read current attributes.
29:A3F7   8   8   AND #$3F          ; Clear the top two bits.
29:A3F9   8   8   ORA $34           ; Merge the facing state.
29:A3FB   8   8   STA $11           ; Commit the resulting attribute.
29:A3FD   8   8   JML $00D859       ; Tail to camera handling.
```

### 29:A66B

Enter action $0E if the selector saw no remaining player HP

```asm
; Source    M   X   Instruction       Interpretation
29:A66B   8   8   LDX $03           ; Test the setup marker through byte X.
29:A66D   8   8   BNE $29:A676      ; An initialized action only advances the existing sequence.
29:A66F   8   8   INC $03           ; Mark the first visit.
29:A671   8   8   LDA #$01          ; Select sequence one.
29:A673   8   8   JMP $AC40         ; Tail-call cursor setup.
```

### 29:A676

Remain in the parked action

```asm
; Source    M   X   Instruction       Interpretation
29:A676   8   8   JMP $AC54         ; Advance the control cursor without another random choice.
```

## Sources

- `docs/parity/native-code/x2/x2-fortress-boss.md`
- `docs/parity/native-code/x2/x2-pool-f653-34.md`
- `docs/parity/native-code/x2/x2-pool-fa37-28.md`
- `docs/parity/native-code/x2/x2-shared-29ae6d.md`
- `docs/parity/native-code/x2/x2-shared-02e7b4.md`
- `docs/parity/native-code/x2/x2-shared-04bcd1.md`
- `XSharp.Bosses.X2/Module.cs`
- `tools/parity/native_placements.py`
- `tools/parity/test_x2_bank01_pickups.py`
- `tools/parity/test_x2_bank01_buster.py`
- `tools/parity/test_x2_bank29_violen.py`

## Open questions

- Stage 09 completes the meter on 122. Action $10 clears +$28 on 123. A real weapon-zero launch at the body center still fails to reduce one HP on 172. On 173 the action restores row $1F before collision. This same-visit change makes that launch lethal. The control is a comparison of those two visits, with one HP injected. It does not measure a complete damage history.
- The boundary control re-enters the last step with +$33=1 and +$2B bit two set, then runs the weapon and body until $29:A3C8. With descriptor $B5DA against $DA05, Y=165 and body X=2768, dx=±19 hits and ±20 misses. The player is moved to the body center after launch for simultaneous contact. Two HP and a hit leave raw $81, +$28=5 and +$35=60. The player’s 16 HP become raw $8D. With one HP the body reaches $80 and player HP stays 16. On misses contact still costs three.
- With player HP byte $80 on an ordinary action choice, offset $0E initializes sequence one once, then only advances its cursor at this site. The RNG seed does not change across those three controlled visits. X2BossesModule has no $5A registration. Compare ordering, flash expiry and the lethal early return when a managed body exists.
