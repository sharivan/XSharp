# X1 — Two bomb trigger paths with the same player

X1 USA v1.0, $87:C95C at headerless file offset $03C95C. On 1792 a zero-damage proximity check starts a blast without body damage. The later blast contact drops HP from 16 to 13 on 1795. On 1887 a second bomb passes both the proximity and body checks during one scheduler call. HP immediately drops from 13 to 10.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor direct page | +$02 | 1 | Bomb action. | `87:C78E`, `87:C94C`, `87:C966` |
| Actor direct page | +$20 | 2 | Temporary then restored descriptor. | `87:C956`, `87:C95A`, `87:C96C`, `87:C970` |
| Actor direct page | +$26 | 1 | Temporary and restored contact value. | `87:C95C`, `87:C974` |
| Actor direct page | +$33 | 1 | One-visit delay. | `87:C8BE`, `87:C8C7`, `87:C8D0` |
| Low WRAM | $1F3F | 6 | Occupancy indexed by subtype. | `87:C8DF` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `87:C7A7` | `B6 C8` | `87` | `87:C8B6` | `87:C790` | Trigger delay. |
| `87:C78C` | `4C C9` | `87` | `87:C94C` | `87:C78B` | Proximity check. |
| `87:C794` | `43 9B 84` | encoded | `84:9B43` | `87:C793` | Weapon check. |
| `87:C798` | `03 9B 84` | encoded | `84:9B03` | `87:C797` | Body contact. |
| `87:C95F` | `03 9B 84` | encoded | `84:9B03` | `87:C95E` | Zero-damage contact. |
| `87:C8D9` | `45 A4 84` | encoded | `84:A445` | `87:C8D8` | Blast request. |
| `84:A446` | `21 83 82` | encoded | `82:8321` | `84:A445` | Regular allocation. |
| `87:C8E3` | `98 83 82` | encoded | `82:8398` | `87:C8E2` | Record retirement. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 87:C78B

The ordinary bomb update contains two player checks.

```asm
; Source    M   X   Instruction       Interpretation
87:C78B   8   8   JSR $C94C         ; Try the proximity record.
87:C78E   8   8   LDX $02
87:C790   8   8   JSR ($C79F,X)     ; Dispatch can now see action eight.
87:C793   8   8   JSL $849B43       ; Weapon check.
87:C797   8   8   JSL $849B03       ; Check the ordinary body even on entry to action eight.
87:C79B   8   8   JML $8280B4       ; Leave the actor update.
```

### 87:C94C

Temporarily replace both the descriptor and contact value.

```asm
; Source    M   X   Instruction       Interpretation
87:C94C   8   8   LDA $02
87:C94E   8   8   BEQ $87:C976      ; Skip action zero.
87:C950   8   8   CMP #$08
87:C952   8   8   BEQ $87:C976      ; Skip an already armed bomb.
87:C954   8   8   LDA #$FD
87:C956   8   8   STA $20
87:C958   8   8   LDA #$D2
87:C95A   8   8   STA $21           ; Complete $D2FD.
87:C95C   8   8   STZ $26           ; No damage on the first probe.
87:C95E   8   8   JSL $849B03       ; Overlap at (5514,604) on 1792 and (5530,582) on 1887.
87:C962   8   8   BEQ $87:C96A
87:C964   8   8   LDA #$08
87:C966   8   8   STA $02           ; Arm action eight.
87:C968   8   8   STZ $03           ; Reset the substep.
87:C96A   8   8   LDA #$F9
87:C96C   8   8   STA $20
87:C96E   8   8   LDA #$D2
87:C970   8   8   STA $21           ; Restore $D2F9.
87:C972   8   8   LDA #$03
87:C974   8   8   STA $26           ; Restore damage three.
87:C976   8   8   RTS
```

### 87:C8B6

Arm the terminal delay.

```asm
; Source    M   X   Instruction       Interpretation
87:C8B6   8   8   LDX $03
87:C8B8   8   8   BNE $87:C8C1
87:C8BA   8   8   INC $03
87:C8BC   8   8   LDA #$01
87:C8BE   8   8   STA $33           ; One visit until allocation.
87:C8C0   8   8   RTS
```

### 87:C8C1

Spend the terminal delay.

```asm
; Source    M   X   Instruction       Interpretation
87:C8C1   8   8   LDA $7F8379
87:C8C5   8   8   STA $11
87:C8C7   8   8   LDA $33
87:C8C9   8   8   LSR A
87:C8CA   8   8   BCC $87:C8D0
87:C8CC   8   8   LDA #$0E
87:C8CE   8   8   TRB $11
87:C8D0   8   8   DEC $33           ; Reach zero on 1793 and 1888.
87:C8D2   8   8   BNE $87:C8DC
87:C8D4   8   8   LDA #$04
87:C8D6   8   8   STA $01           ; Select retirement.
87:C8D8   8   8   JSL $84A445       ; Allocate the blast after the new phase is stored.
87:C8DC   8   8   RTS
```

### 84:A445

Use the same regular actor pool as the source.

```asm
; Source    M   X   Instruction       Interpretation
84:A445   8   8   JSL $828321       ; Returns with word X.
```

### 84:A449

Create actor $4A.

```asm
; Source    M   X   Instruction       Interpretation
84:A449   8  16   BNE $84:A45F
84:A44B   8  16   INC $0000,X       ; The first blast occupies $1068.
84:A44E   8  16   LDA #$4A
84:A450   8  16   STA $000A,X       ; Set ID $4A.
84:A453   8  16   REP #$20
84:A455  16  16   LDA $05
84:A457  16  16   STA $0005,X       ; Copy integer X 5514.
84:A45A  16  16   LDA $08
84:A45C  16  16   STA $0008,X       ; Copy integer Y 604.
84:A45F  16  16   SEP #$30
84:A461   8   8   RTL
```

### 87:C8DD

Release the logical and physical slots.

```asm
; Source    M   X   Instruction       Interpretation
87:C8DD   8   8   LDX $0B
87:C8DF   8   8   STZ $1F3F,X       ; The first slot is free on 1794. The second is free on 1889.
87:C8E2   8   8   JML $828398       ; On the following visit the roster refills the vacancy.
```

## Sources

- `docs/parity/native-code/x1/x1-actor-21.md`
- `docs/parity/native-code/x1/x1-pool-f3cf-16.md`
- `docs/parity/native-code/x1/x1-pool-f336-0c.md`
- `docs/parity/native-code/x1/x1-actor-28.md`
- `docs/parity/native-code/x1/x1-actor-4b.md`
- `docs/parity/native-code/x1/x1-shared-82e3ff.md`
- `docs/parity/native-code/x1/x1-service-84a4ab.md`
- `tools/parity/test_x1_chameleon_axemax.py`
- `tools/parity/test_x1_sky_claw_capture.py`
- `tools/parity/test_x1_cave_path.py`
- `tools/parity/test_x1_anglerge.py`
- `tools/parity/test_x1_anglerge_window.py`
- `tools/parity/native_x1_stage01_columns.py`
- `tools/parity/test_x1_launch_course.py`

## Open questions

- Stage 01 checkpoint one. Use the foreground, player and READY setup of test_x1_chameleon_axemax. Execute the reset seed store. Starting on visit 175, supply controller words and consume the queues. Retain the camera, terrain, scan cursor, HP, inventory, actors and draws through visit 2419. There is no real-time interrupt, device feedback, concurrent transfer, scanline or display model.
- Continue right with the jump intervals in JUMPS. Release all buttons from 1826 through 1853. Tap left on 2308, walk right twice, then idle. A second path omits the 1355 through 1403 jump on a copy after visit 1354 and stops at $80:9AD6 on 1568.
- Use the action and facing windows from the Sky Claw test and the fall suffix at $81:8542 on the listed falls. Retain the stack and WRAM over independent contact and effect suffixes at $84:9D23 and $84:A484. Omit the external reads and local counter updates. Four contacts and sixteen effects cannot set the sign bit from zero. Only $80:9A75 and $82:E416 may consult the respective counters.
- The first three contact sources at the boundary are $0F28/$D2FD, $1068/$D2F5 and $0EE8/$D2FD. On the last visit the same $0EE8 slot reaches $84:9D07 again from $84:9B25, now with $D2F9, the player in X and a balanced pending long return at stack $01F0. Retain that stack through the second independent $84:9D23 window.
- A11 and A12 in docs/parity/cloud-reviews/field-reports-2026-12-27.md. Source comparison to XSharp master 999a448e642383ac27becbd99b747a622864db12 under XSharp.Objects.X1. X1ShipBomb.cs OnThink likewise separates the trigger from the later body test. The two paths distinguish delayed blast damage from same-visit body damage. Projectile destruction of an armed bomb and allocation failure remain separate.
