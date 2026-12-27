# X3 — Blast Hornet tracker display clock, target lock and expiry

$08:A2FA (headerless file offset $0422FA). The range and animation tail of projectile $21 role four runs only on odd $09CC. Motion, contact, the old script marker and owner checks run on both parities. Crossing a boundary schedules retirement without suppressing the odd animation step. The next sweep adds the expiry bit unless defeat bypasses normal cleanup. D on the projectile slot $1318 here, DBR=$06, M/X=8 at dispatch.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Tracker | +$01 | 1 | Primary mode two while active, four for retirement. | `08:A116`, `08:A1E1`, `08:A304`, `08:A397` |
| Tracker | +$02 | 1 | Action offset. Zero seeking, two acquiring, four transient, six attached. | `08:A118`, `08:A2EB`, `08:A332`, `08:A35C`, `08:A372` |
| Tracker | +$03 | 1 | Remaining retargets. | `08:A14A` |
| Tracker | +$0B | 1 | Retarget countdown. | `08:A146` |
| Tracker | +$0E | 1 | Submission byte after checking range. | `08:A2FE` |
| Tracker | +$0F | 1 | Sign marker of pose one. | `08:A356` |
| Tracker | +$34 | 2 | Timeout sampled before decrement. | `08:A136`, `08:A318`, `08:A31C` |
| Tracker | +$37 | 1 | Role offset retained until ordinary removal or overwritten on defeat. | `08:A11A`, `08:A1E5`, `08:A1EA`, `08:A4F1` |
| Tracker | +$38 | 2 | Owner record address. | `08:A347`, `08:A366`, `08:A529` |
| Owner X | +$3F | 1 | Lock bit $80 and expired bit $40. | `08:A34E`, `08:A36D`, `08:A530` |
| Owner X | +$3B | 1 | Bee status. Negative ends the tracker. | `08:A38E` |
| Global WRAM | $1F54 | 1 | Published body mode. | `08:A1DA` |
| Global WRAM | $1F56 | 1 | Published body step. | `08:A385` |
| Global WRAM | $09CC | 1 | Only bit zero gates this display path. | `08:A2F3` |
| Low WRAM | $1818 | 1280 | Forty $20-byte effect slots. $02:D859 requires an empty status word for the $02/05 ownerless effect. | `08:A506` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `08:A123` | `25 A1` | `08` | `08:A125` | `08:A11C` | Tracker initializer. |
| `08:A1F3` | `EB A2` | `08` | `08:A2EB` | `08:A1EC` | Tracker action and display tail. |
| `08:A30A` | `12 A3` | `08` | `08:A312` | `08:A2ED` | Move, retarget or expire. |
| `08:A30C` | `54 A3` | `08` | `08:A354` | `08:A2ED` | Await pose marker and follow the player. |
| `08:A30E` | `64 A3` | `08` | `08:A364` | `08:A2ED` | Publish lock. |
| `08:A310` | `9A A3` | `08` | `08:A39A` | `08:A2ED` | Follow during lock. |
| `08:A502` | `27 A5` | `08` | `08:A527` | `08:A4F3` | Normal tracker cleanup. |
| `08:A504` | `06 A5` | `08` | `08:A506` | `08:A4F3` | Defeat bypass. |
| `08:A159` | `67 B9 04` | encoded | `04:B967` | `08:A158` | Initial pose. |
| `08:A1E8` | `F1 A4` | `08` | `08:A4F1` | `08:A1E7` | Owner defeat retirement. |
| `08:A2F1` | `85 A3` | `08` | `08:A385` | `08:A2F0` | Request tests after the action. |
| `08:A2FB` | `36 D6 02` | encoded | `02:D636` | `08:A2FA` | Expanded viewport check. |
| `08:A307` | `4A B9 04` | encoded | `04:B94A` | `08:A306` | Odd script step. |
| `08:A313` | `8E D7 02` | encoded | `02:D78E` | `08:A312` | Move. |
| `08:A321` | `39 A5` | `08` | `08:A539` | `08:A320` | Retarget. |
| `08:A329` | `5C CC 04` | encoded | `04:CC5C` | `08:A328` | Test player overlap. |
| `08:A337` | `2B 80 01` | encoded | `01:802B` | `08:A336` | Contact cue. |
| `08:A33D` | `67 B9 04` | encoded | `04:B967` | `08:A33C` | Select pose one. |
| `08:A361` | `67 B9 04` | encoded | `04:B967` | `08:A360` | Select pose two. |
| `08:A536` | `33 D9 02` | encoded | `02:D933` | `08:A535` | Release. |
| `08:A507` | `E0 D6 04` | encoded | `04:D6E0` | `08:A506` | Common $04:D6E0 command and effect path. The matching PLP restores status after the effect allocator. |
| `08:A50B` | `33 D9 02` | encoded | `02:D933` | `08:A50A` | Projectile deletion, restoring byte A and returning to the scanner. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 08:A112

Enter the role initializer rather than the first seeking visit.

```asm
; Source    M   X   Instruction       Interpretation
08:A112   8   8   LDA #$02
08:A114   8   8   STA $12
08:A116   8   8   STA $01
08:A118   8   8   STZ $02           ; Start action zero. The role is a separate byte.
08:A11A   8   8   LDX $37
08:A11C   8   8   JMP ($A11F,X)     ; Role four enters $08:A125.
```

### 08:A125

Select pose zero with a 300-visit timer.

```asm
; Source    M   X   Instruction       Interpretation
08:A125   8   8   REP #$20
08:A127  16   8   LDA #$EE89
08:A12A  16   8   STA $20           ; Descriptor $06:EE89 has both half-axes six.
08:A12C  16   8   LDA #$FE00
08:A12F  16   8   STA $1A           ; Initial velocity −512. A facing bit can replace the high byte with two.
08:A131  16   8   STZ $1C
08:A133  16   8   LDA #$012C
08:A136  16   8   STA $34           ; Two-byte countdown.
08:A138  16   8   SEP #$20
08:A13A   8   8   LDA $11
08:A13C   8   8   BIT #$40
08:A13E   8   8   BEQ $08:A144
08:A140   8   8   LDA #$02
08:A142   8   8   STA $1B
08:A144   8   8   LDA #$0A
08:A146   8   8   STA $0B           ; The launch parameter is reused as the retarget interval.
08:A148   8   8   LDA #$30
08:A14A   8   8   STA $03           ; The cap of 48 retargets exceeds the 30 available with uninterrupted seeking.
08:A14C   8   8   LDA #$02
08:A14E   8   8   STA $28
08:A150   8   8   LDA #$03
08:A152   8   8   STA $26
08:A154   8   8   STA $27
08:A156   8   8   LDA #$00
08:A158   8   8   JML $04B967       ; No motion, range or pose step on this dispatch.
```

### 08:A1DA

Published defeat preempts tracking.

```asm
; Source    M   X   Instruction       Interpretation
08:A1DA   8   8   LDA $1F54
08:A1DD   8   8   CMP #$04
08:A1DF   8   8   BNE $08:A1EA      ; Only primary four takes this shortcut.
08:A1E1   8   8   STA $01
08:A1E3   8   8   LDA #$06
08:A1E5   8   8   STA $37           ; Change the role to six. The normal role-four expiry writer will not run.
08:A1E7   8   8   JMP $A4F1
```

### 08:A1EA

Otherwise dispatch the live role.

```asm
; Source    M   X   Instruction       Interpretation
08:A1EA   8   8   LDX $37
08:A1EC   8   8   JMP ($A1EF,X)     ; Role four enters the parity-sensitive path.
```

### 08:A2EB

Separate full-rate logic from the display clock.

```asm
; Source    M   X   Instruction       Interpretation
08:A2EB   8   8   LDX $02
08:A2ED   8   8   JSR ($A30A,X)     ; Dispatch the even action offset first.
08:A2F0   8   8   JSR $A385         ; Check the published owner step and the bee count before gating the display.
08:A2F3   8   8   LDA $09CC
08:A2F6   8   8   LSR A             ; LSR transfers bit zero of the byte clock to carry.
08:A2F7   8   8   BCS $08:A2FA
08:A2F9   8   8   RTL               ; Even clock returns with no range test and no pose tick.
```

### 08:A2FA

Check an expanded viewport on odd clocks and always advance the animation.

```asm
; Source    M   X   Instruction       Interpretation
08:A2FA   8   8   JSL $02D636       ; $02:D636 accepts relative integer X from −32 to 287 and Y from −32 to 255 inclusive.
08:A2FE   8   8   LDA $0E
08:A300   8   8   BNE $08:A306      ; An accepted submission leaves a nonzero flag.
08:A302   8   8   LDA #$04
08:A304   8   8   STA $01           ; Defer retirement by setting primary four.
08:A306   8   8   JML $04B94A       ; Even the rejected case executes the script update on this odd visit.
```

### 08:A312

Move before testing the old timer and possible contact.

```asm
; Source    M   X   Instruction       Interpretation
08:A312   8   8   JSL $02D78E       ; Integrate even on the expiry path.
08:A316   8   8   REP #$20
08:A318  16   8   LDA $34
08:A31A  16   8   BEQ $08:A343      ; Zero at entry suppresses both retargeting and contact.
08:A31C  16   8   DEC $34           ; The decrement from one to zero still allows a successful contact.
08:A31E  16   8   SEP #$20
08:A320   8   8   JSR $A539         ; Retarget every ten seeking visits.
08:A323   8   8   REP #$10
08:A325   8  16   LDX #$09D8
08:A328   8  16   JSL $04CC5C
08:A32C   8  16   SEP #$10
08:A32E   8   8   BCC $08:A340      ; Carry clear skips acquisition.
08:A330   8   8   LDA #$02
08:A332   8   8   STA $02
08:A334   8   8   LDA #$72
08:A336   8   8   JSL $01802B       ; One command $72 at contact.
08:A33A   8   8   LDA #$01
08:A33C   8   8   JSL $04B967       ; The current parity determines whether pose one ticks immediately.
08:A340   8   8   SEP #$30
08:A342   8   8   RTS
```

### 08:A343

Mark timeout without freeing or changing the action.

```asm
; Source    M   X   Instruction       Interpretation
08:A343  16   8   SEP #$20
08:A345   8   8   REP #$10
08:A347   8  16   LDX $38
08:A349   8  16   LDA #$40
08:A34B   8  16   ORA $003F,X       ; Preserve other owner bits. The projectile can keep moving on later visits.
08:A34E   8  16   STA $003F,X
08:A351   8  16   SEP #$10
08:A353   8   8   RTS
```

### 08:A354

Acquire the lock and follow only integer coordinates.

```asm
; Source    M   X   Instruction       Interpretation
08:A354   8   8   SEP #$20
08:A356   8   8   LDA $0F
08:A358   8   8   BPL $08:A376      ; N=1 means the preceding odd animation tick already published the marker.
08:A35A   8   8   LDA #$04
08:A35C   8   8   STA $02           ; Step four is transient. Execution falls through to the lock writer.
08:A35E   8   8   LDA #$02
08:A360   8   8   JSL $04B967
08:A364   8   8   REP #$10
08:A366   8  16   LDX $38
08:A368   8  16   LDA $003F,X
08:A36B   8  16   ORA #$80
08:A36D   8  16   STA $003F,X       ; Publish owner +$3F bit seven before the following enemy sweep.
08:A370   8  16   LDA #$06
08:A372   8  16   STA $02           ; Step six takes over on the next visit.
08:A374   8  16   SEP #$10
08:A376   8   8   REP #$20
08:A378  16   8   LDA $09DD
08:A37B  16   8   STA $05           ; Retain the projectile X fraction.
08:A37D  16   8   LDA $09E0
08:A380  16   8   STA $08           ; Retain the projectile Y fraction.
08:A382  16   8   SEP #$20
08:A384   8   8   RTS
```

### 08:A385

Request normal retirement after the current action.

```asm
; Source    M   X   Instruction       Interpretation
08:A385   8   8   LDA $1F56
08:A388   8   8   BEQ $08:A395      ; A zero shared step ends the tracker regardless of the bee count.
08:A38A   8   8   REP #$10
08:A38C   8  16   LDX $38
08:A38E   8  16   LDA $003B,X
08:A391   8  16   SEP #$10
08:A393   8   8   BPL $08:A399      ; A negative owner count, observed as $84 in the control, also requests retirement.
08:A395   8   8   LDA #$04
08:A397   8   8   STA $01
08:A399   8   8   RTS
```

### 08:A39A

Continue following the target with both widths temporarily set to 16 bits.

```asm
; Source    M   X   Instruction       Interpretation
08:A39A   8   8   REP #$30
08:A39C  16  16   LDX $38
08:A39E  16  16   LDA $09DD
08:A3A1  16  16   STA $05           ; Store only the integer positions.
08:A3A3  16  16   LDA $09E0
08:A3A6  16  16   STA $08
08:A3A8  16  16   SEP #$30          ; Return with both widths restored.
08:A3AA   8   8   RTS
```

### 08:A4F1

Select retirement by role.

```asm
; Source    M   X   Instruction       Interpretation
08:A4F1   8   8   LDX $37
08:A4F3   8   8   JMP ($A4FE,X)     ; The role at cleanup decides whether to publish expiry.
```

### 08:A506

Forced cleanup at $08:A506 (headerless file $042506). Every active $21 role reaches this entry when $1F54 is four. The role is already six and D still selects the projectile.

```asm
; Source    M   X   Instruction       Interpretation
08:A506   8   8   JSL $04D6E0       ; Request command $23 at the shot coordinates, then attempt one small effect. Even a full pool returns to the same tail.
08:A50A   8   8   JML $02D933       ; Forget the active slot without bee credit or tracker expiry. The tail clears words +$00, +$02, +$0E and +$2C. The owner address itself remains in +$38.
```

### 08:A527

Preserve any existing lock on normal retirement.

```asm
; Source    M   X   Instruction       Interpretation
08:A527   8   8   REP #$10
08:A529   8  16   LDX $38
08:A52B   8  16   LDA $003F,X
08:A52E   8  16   ORA #$40
08:A530   8  16   STA $003F,X       ; Write expiry bit six. A previously locked owner thus sees both bits.
08:A533   8  16   SEP #$10
08:A535   8   8   JML $02D933       ; Release the projectile slot.
```

## Sources

- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-blast-hornet.md`
- `docs/parity/native-code/x3/x3-shared-399e0f.md`
- `docs/bosses/encounters/X3-BlastHornet.md`
- `XSharp.Bosses.X3/BlastHornet.cs`
- `XSharp.Bosses.X3/Controllers/BlastHornetControl.cs`
- `XSharp.Bosses.X3/BlastHornetProjectile.cs`
- `XSharp.Bosses.X3/Controllers/BlastHornetTrackerControl.cs`
- `XSharp.Tests/X3BlastHornetTrackerControlTests.cs`
- `docs/parity/native-code/x3/x3-pool-f527-1d.md`
- `docs/parity/native-code/x3/x3-pool-f527-02.md`
- `docs/parity/native-code/x3/x3-service-01802b.md`
- `docs/parity/native-code/x3/x3-actor-atareeter.md`
- `XSharp.Bosses.X3/BlastHornetProjectiles.cs`

## Open questions

- Regression. test_x3_hornet_tracker.py uses $39:A211 at a supplied parent position. After initialization the first moving visit reaches an inclusive player overlap. For odd or even first motion, the marker appears on motion 39 or 40 respectively. The next visit grants lock. A separate straight run accepts contact on seeking turn 300 but after timeout turns 301 and 302 move without testing it.
- With both sweeps, select the parent's tracker countdown at one and supply a stationary player at (114,108). Count from the first projectile initialization as zero. Launch clock zero or one gives contact on 90 or 89 and lock on 129 or 128. Both launch bees on 65, 92 and 119. On 146 the locked controller enters the next pose with one unused count. The zero-capacity test in test_x3_banks08_3f.py covers the separate missing-tracker route.
- XSharp. BlastHornetTrackerControlTests models the odd gate and delayed expiry. The host uses Engine.FrameCounter for parity. Test any future clock changes against $09CC on paused and resumed rooms. No live rendering, action choice before the selected attack, or moving-player pursuit is inferred here.
- test_x3_weapon_bridges.py uses $39:A1DA, $39:A1A1 and $39:A211 with both facings. Initialization at $08:A112 skips $1F54. The next scan with $1F54=4 reaches $08:A506 in every case. It neither returns a bee nor sets tracker expiry. The right tracker at (100,101) with player X=114 posts $23 and argument $F9 even when all 40 effect slots are occupied. With 39 reserved, the slot at $1CF8 receives ID 2, parameter 5, selector 8 and the shot position.
- The early-defeat control supplies $1F54=4 before the first projectile dispatch. It tests the difference between a pending initialization and an active role. No room path to that particular ordering is established. This branch differs from interception by a shield and from the ordinary $A527 expiry writer.
- In the .NET 9 fixture at 62966228, BlastHornetProjectile.OnThink invokes Interrupt on owner defeat. Volley and Bee match the command and effect coordinates after initialization. Interrupt omits the tracker effect and command in both orientations. Removal still agrees on visit two. A separate early-defeat input removes all three in XSharp on visit one. The measurement excludes actual damage, hardware output, effect rendering and a complete room trace.
