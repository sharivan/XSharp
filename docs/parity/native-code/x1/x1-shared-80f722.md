# X1 — Ordinary Cutter bridge, suspended flight and the pending refill byte

X1 USA v1.0, $80:F722 at headerless file offset $007722. Weapon actor $0D enters $82:83B0 through a near pointer and a long call. On a normal catch, its refund updates the packed energy byte before the equipped HUD normalizes it. A separate small-ammo pickup can suspend an in-flight blade after movement 17. The pass that clears the gates has already skipped the weapon update.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor direct page | +$0A | 1 | Pool selector, distinct from weapon equipment byte. | `80:D449` |
| Actor direct page | +$0E | 1 | Submission bit cleared for each dispatched update. | `80:D447` |
| Actor direct page | +$22 | 2 | Previous integer X. | `80:D43D` |
| Actor direct page | +$24 | 2 | Previous integer Y. | `80:D441` |
| Actor direct page | +$39 | 1 | Nonzero suppresses the refund. | `82:84D3` |
| Low WRAM | $0BDB | 1 | Equipped byte offset. Cutter uses $0E. | `80:D960` |
| Low WRAM | $1F94 | 1 | Cutter energy high byte. The low six bits hold units and bit seven requests refresh. This is $1F86 plus $0E. | `82:84D7`, `82:84DC`, `80:D964`, `80:D974` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F6BF` | `22 F7` | `80` | `80:F722` | `80:D44D` | ID $0D near pointer. |
| `80:F723` | `B0 83 82` | encoded | `82:83B0` | `80:F722` | Long destination shared with x1-boomerang-cutter. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D439

Weapon dispatch. The normal scan enters at $D439, a permitted restricted update at $D443. D is a $40-byte slot in $1228..13E8, DBR $86, M8/X8 and binary mode.

```asm
; Source    M   X   Instruction       Interpretation
80:D439   8   8   REP #$20
80:D43B  16   8   LDA $05
80:D43D  16   8   STA $22           ; Save previous integer X.
80:D43F  16   8   LDA $08
80:D441  16   8   STA $24           ; Save previous integer Y.
80:D443  16   8   SEP #$20
80:D445   8   8   LDA #$80
80:D447   8   8   TRB $0E           ; Clear bit seven of the submission byte.
80:D449   8   8   LDA $0A           ; Read actor ID $0D. The equipped offset at $0BDB is separately $0E.
80:D44B   8   8   ASL A
80:D44C   8   8   TAX
80:D44D   8   8   JMP ($F6A5,X)     ; Index the program-bank table by $1A, keeping the original near return address.
```

### 80:F722

Ordinary blade only. See x1-boomerang-cutter for motion and x1-shared-828538 for transport.

```asm
; Source    M   X   Instruction       Interpretation
80:F722   8   8   JSL $8283B0       ; Call the ordinary controller with D unchanged.
80:F726   8   8   RTS               ; Return near to the slot scan after the controller returns long.
```

### 82:84D3

Catch tail from x1-boomerang-cutter. Enter with M8/X8 after the position displacement.

```asm
; Source    M   X   Instruction       Interpretation
82:84D3   8   8   LDA $39
82:84D5   8   8   BNE $82:84DF      ; Any nonzero contact count skips both energy writes.
82:84D7   8   8   INC $1F94         ; Increment the entire high byte. A clean $5C becomes $5D.
82:84DA   8   8   LDA #$80
82:84DC   8   8   TSB $1F94         ; Mark pending, giving $DD in the full-entry control. There is no cap in this handler.
82:84DF   8   8   RTS
```

### 80:D960

Corresponding equipped HUD refresh from x1-shared-80d90b. D zero, M8/X16 with high accumulator byte already zero.

```asm
; Source    M   X   Instruction       Interpretation
80:D960   8  16   LDA $0BDB
80:D963   8  16   TAY               ; Y receives the selected byte offset. Only when equipped does $0E select $1F94.
80:D964   8  16   LDA $1F86,Y
80:D967   8  16   BMI $80:D96C      ; N set admits the pending update.
80:D969   8  16   JMP $DA0F
```

### 80:D96C

Active HUD refresh.

```asm
; Source    M   X   Instruction       Interpretation
80:D96C   8  16   AND #$3F
80:D96E   8  16   CMP #$1C          ; After masking flags, compare the whole units with 28.
80:D970   8  16   BCC $80:D979
80:D972   8  16   LDA #$5C
80:D974   8  16   STA $1F86,Y       ; The HUD replaces a full or overfull high byte with $5C. The low fraction survives.
80:D977   8  16   LDA #$1C
```

## Sources

- `docs/parity/native-code/x1/x1-boomerang-cutter.md`
- `docs/parity/native-code/x1/x1-shared-828538.md`
- `docs/parity/native-code/x1/x1-pool-f6a5-0e.md`
- `docs/parity/native-code/x1/x1-pool-f336-01.md`
- `docs/parity/native-code/x1/x1-shared-80d90b.md`
- `docs/parity/native-code/x1/x1-shared-819ffa.md`
- `tools/parity/test_x1_bank83_weapons.py`
- `tools/parity/test_x1_bank81_effects.py`
- `docs/parity/x1-boomerang-cutter/README.md`
- `XSharp/Engine/Entities/Weapons/X1BoomerangCutterWeapon.cs`
- `XSharp/Engine/Players/X1BoomerangCutterControl.cs`
- `tools/parity/test_x1_scene_bridges.py`

## Open questions

- test_refill_freezes_the_weapon_after_movement_seventeen prepares a small ammo pickup on flat support and a moving blade. Set player X=222 before the pass at $80:D233. Movement 17 puts the blade at X=204.5. Item contact follows the weapon scan and selects a two-point refill with 27 units equipped. Subsequent restricted passes hold the positive-status weapon. The fourth adds one point, hits the cap and selects cleanup. The fifth clears all seven gates after skipping the blade again. This probe stops at $81:E0EF before invoking the external release helper.
- test_catch_writes_a_pending_29_and_the_equipped_hud_clamps_it is independent. With 28 units before movement 18, the catch writes $5D then $DD to $1F94. Selecting offset $0E and refreshing via $80:D90B gives $5C. Selecting zero leaves the pending $DD intact. The independent $5B80 control yields $DC80 then $5C80. The low fraction is untouched. No uninterrupted pickup-to-catch playthrough or alternate-equipment reachability is inferred.
- X1BoomerangCutterWeapon.OnThink calls TrySetWeaponEnergy with a 28-unit maximum at catch. The equipped full-integer result agrees after the native HUD refresh. The transient register values and isolated fractional control distinguish the operations. A visible difference would require a reader before normalization. The ordinary Cutter is X1-specific.
