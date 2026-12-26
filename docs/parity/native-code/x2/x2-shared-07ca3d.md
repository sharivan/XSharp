# X2 — Bubble Crab simultaneous contact, death pose and water shutdown

Entry `$07:CA3D` at file offset `$03CA3D` in the unheadered image. X2 USA. Type three ID $1E, D at the body, DBR=$06, M8 X8, decimal clear. $07:C2EF resolves player contact before the weapon receiver. The zero test reads the raw player HP byte, so a fresh lethal contact leaving $80 can still admit a simultaneous lethal shot. The previously traced $07:C33F branch applies the hit direction, locks control, clears $1EAA and sets $7F:CD91 to $FF. $07:C360 selects the death pose and submits on the hit visit. Mode four restores attributes, advances the sprite and polls the shared machine. A negative +$33 takes the room completion branch before either update.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| D at body | +$01 | 1 | Defeat mode four. | `07:C0A9` |
| D at body | +$11 | 1 | Attributes restored on each callback. | `07:CA3D`, `07:CA43` |
| D at body | +$28 | 1 | Damage row eight or five. | `07:C2F7` |
| D at body | +$2F | 1 | Airborne selector for the terminal pose. | `07:C364` |
| D at body | +$30 | 1 | Weapon inhibit set for literal zero player HP. | `07:C308` |
| D at body | +$33 | 1 | Signed completion status. | `07:CA45` |
| D at body | +$38 | 1 | Count of reported contacts. | `07:C2FF` |
| D at body | +$39 | 1 | Flash timer selecting the alternate damage row. | `07:C2F1` |
| D at body | +$3A | 1 | Saved attribute bits. | `07:CA41` |
| Low WRAM | $09FF | 1 | Post-contact player HP including pending-hit sign. | `07:C301` |
| Low WRAM | $1F36 | 1 | Stage completion signal. | `07:CA5C` |
| Low WRAM | $1FBD | 1 | Ordinary stage-three completion byte. | `07:CA59` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `07:C0B2` | `3D CA` | `07` | `07:CA3D` | `07:C0AB` | Bubble Crab defeat callback at offset four. |
| `07:C2FA` | `52 D7 08` | encoded | `08:D752` | `07:C2F9` | Run player or vehicle contact. |
| `07:C30B` | `9A D7 08` | encoded | `08:D79A` | `07:C30A` | Resolve the weapon and enter the separately traced $07:C310 hit path on success. |
| `07:C339` | `70 CA` | `07` | `07:CA70` | `07:C338` | Refresh flash attributes and timer. |
| `07:C33C` | `59 D8 00` | encoded | `00:D859` | `07:C33B` | Submit the body through the ordinary queue. |
| `07:C36C` | `90 C6 08` | encoded | `08:C690` | `07:C36B` | Reset the selected animation. |
| `07:C370` | `59 D8 00` | encoded | `00:D859` | `07:C36F` | Submit immediately on the hit visit. |
| `07:CA4A` | `73 C6 08` | encoded | `08:C673` | `07:CA49` | Advance the animation. |
| `07:CA4E` | `CB BF 2A` | encoded | `2A:BFCB` | `07:CA4D` | Tail into the shared task. A new $FF takes effect on the next visit. |
| `07:CA52` | `DF E2 08` | encoded | `08:E2DF` | `07:CA51` | Test for stage $0C. |
| `07:CA60` | `5C DB 00` | encoded | `00:DB5C` | `07:CA5F` | Retire the body. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 07:C0A9

Body callback dispatch.

```asm
; Source    M   X   Instruction       Interpretation
07:C0A9   8   8   LDX $01           ; Read the top-level byte offset.
07:C0AB   8   8   JMP ($C0AE,X)     ; Dispatch through the current program bank. The lethal receiver stores offset four.
```

### 07:C2EF

Select damage row, resolve player contact and test a weapon.

```asm
; Source    M   X   Instruction       Interpretation
07:C2EF   8   8   LDA #$08          ; Normal damage row eight.
07:C2F1   8   8   LDX $39           ; Read the hit-flash timer.
07:C2F3   8   8   BEQ $07:C2F7
07:C2F5   8   8   LDA #$05          ; A nonzero timer substitutes row five.
07:C2F7   8   8   STA $28           ; Publish the row before contact.
07:C2F9   8   8   JSL $08D752       ; Run player or vehicle contact.
07:C2FD   8   8   BEQ $07:C301      ; Z skips the contact count.
07:C2FF   8   8   INC $38           ; Count a reported overlap.
07:C301   8   8   LDA $09FF         ; Read raw player HP after contact.
07:C304   8   8   BNE $07:C30A      ; Even $80 is nonzero.
07:C306   8   8   LDA #$01
07:C308   8   8   STA $30           ; A literal zero latches the body weapon inhibit.
07:C30A   8   8   JSL $08D79A       ; Resolve the weapon and enter the separately traced $07:C310 hit path on success.
07:C30E   8   8   BEQ $07:C338      ; Z jumps to the ordinary flash and submit tail.
```

### 07:C338

Ordinary miss and surviving-hit tail.

```asm
; Source    M   X   Instruction       Interpretation
07:C338   8   8   JSR $CA70         ; Refresh flash attributes and timer.
07:C33B   8   8   JML $00D859       ; Submit the body through the ordinary queue.
```

### 07:C360

Lethal tail after the window and water writes.

```asm
; Source    M   X   Instruction       Interpretation
07:C360   8   8   SEP #$20          ; Explicitly enforce byte A.
07:C362   8   8   LDX #$11          ; Default pose $11.
07:C364   8   8   LDA $2F
07:C366   8   8   BEQ $07:C36A      ; Zero +$2F retains the default.
07:C368   8   8   LDX #$1A          ; Nonzero uses pose $1A.
07:C36A   8   8   TXA
07:C36B   8   8   JSL $08C690       ; Reset the selected animation.
07:C36F   8   8   JML $00D859       ; Submit immediately on the hit visit.
```

### 07:CA3D

Mode four polls the shared task until the status sign changes.

```asm
; Source    M   X   Instruction       Interpretation
07:CA3D   8   8   LDA $11           ; Restore attribute bits before even the terminal test.
07:CA3F   8   8   AND #$F1          ; Clear bits one through three.
07:CA41   8   8   ORA $3A           ; Merge the saved attribute byte.
07:CA43   8   8   STA $11
07:CA45   8   8   LDA $33
07:CA47   8   8   BMI $07:CA51      ; Negative +$33 skips both sprite and machine updates.
07:CA49   8   8   JSL $08C673       ; Advance the animation.
07:CA4D   8   8   JML $2ABFCB       ; Tail into the shared task. A new $FF takes effect on the next visit.
```

### 07:CA51

Retire or take the existing rematch tail.

```asm
; Source    M   X   Instruction       Interpretation
07:CA51   8   8   JSL $08E2DF       ; Test for stage $0C.
07:CA55   8   8   BEQ $07:CA63      ; Z selects $07:CA63 with rematch mask $04.
07:CA57   8   8   LDA #$FF
07:CA59   8   8   STA $1FBD         ; Publish the ordinary stage-three completion byte.
07:CA5C   8   8   INC $1F36         ; Advance the stage signal.
07:CA5F   8   8   JML $00DB5C       ; Retire the body.
```

## Sources

- `docs/parity/native-code/x2/x2-boss-damage.md`
- `docs/parity/native-code/x2/x2-shared-2ac082.md`
- `docs/parity/native-code/x2/x2-shared-0093a8.md`
- `docs/parity/native-code/x2/x2-boss-victory.md`
- `docs/parity/native-code/x2/x2-additional-checkpoints-12.md`
- `tools/parity/test_x2_bank00_defeat.py`
- `XSharp/Engine/Entities/Enemies/Bosses/Boss.cs`
- `docs/parity/native-code/x2/x2-bubble-crab.md`
- `docs/parity/native-code/x2/x2-shared-07c34d.md`
- `docs/parity/native-code/x2/x2-pool-fa37-09.md`
- `XSharp.Bosses.X2/Controllers/BubbleCrabControl.cs`
- `XSharp.Bosses.X2/BubbleCrab.cs`
- `tools/parity/test_x2_boss_victory.py`

## Open questions

- Seed event 155 at (3968,663), positive player HP, aligned buster and boss HP one. With +$39 zero the damage row is eight and the hit leaves HP $80. With +$39 one row five leaves $81. With no player overlap and raw $09FF=0, +$30 becomes one and the shot is ignored. With explicit overlap, player shape $A153 and contact power three, HP 16 becomes $8D and HP one becomes $80. Both increment +$38, leave +$30 clear, take the lethal hit, clear $1EAA and store the signed water stop. The player commands differ at $0A7B, respectively $8E and $8C. Which game-over path wins the subsequent race remains open.
- With +$2F zero the first pose pointer +$14 is $E196, frame $19 and device list source $0E:ECD7 at t0. Set +$2F=1 to obtain $E21A and $0E:F04B instead. $11=$EF with +$3A=4 becomes $E5 on the next poll. With a living player and continuous admission the first shared visit is t1, task registration t62, first burst t63 and first $09/$80 request t64 when $09CC=t. Final palette restoration occurs at t582 and the positive stage signal at t644. The isolated stage-$0C terminal route sets the reload signal and bit two instead.
- BubbleCrabControl runs TouchPlayer before ReceiveWeapon and selects pose 26 or 17 from airborne. BubbleCrab passes the defeat flag to priorWater.Advance. Preserve the distinction between the immediate window clear and the signed request consumed by the water controller on its own schedule. The engine host must be exercised separately on the simultaneous-contact case.
