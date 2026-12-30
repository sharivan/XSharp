# X1 — Anglerge map restoration, three independent requests and two items

X1 USA v1.0, $82:B393 at headerless file offset $013393. After the final blow on 791, the body spends 792 in setup. Visits 793 through 912 each process the 27-cell map. On the last visit the camera limits return, the map clears, and two parameter-two item records survive three drop draws.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor direct page | +$16 | 1 | Defeat countdown. | `82:B34A`, `82:B35C` |
| Actor direct page | +$05 | 2 | Body X, then cumulative drop X. | `82:B362`, `82:B80A`, `82:B80C`, `84:A3E8` |
| Actor direct page | +$08 | 2 | Body Y, then cumulative drop Y. | `82:B367`, `82:B812`, `82:B818`, `84:A3ED` |
| Low WRAM | $1F25 | 1 | Low byte of the budget gate. | `82:B39C` |
| Low WRAM | $0B9C | 1 | Clock bit one selects the footprint. | `82:B3B6` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `82:B390` | `11 80 84` | encoded | `84:8011` | `82:B38F` | Final map update. |
| `82:B394` | `00 B8` | `82` | `82:B800` | `82:B393` | Three attempts. |
| `82:B397` | `98 83 82` | encoded | `82:8398` | `82:B396` | Actor release. |
| `82:B3C2` | `11 80 84` | encoded | `84:8011` | `82:B3C1` | Per-visit update. |
| `82:B3DF` | `C6 A4 84` | encoded | `84:A4C6` | `82:B3DE` | Effect request. |
| `82:B822` | `7F A3 84` | encoded | `84:A37F` | `82:B821` | Weighted drop draw. |
| `84:A385` | `86 90 84` | encoded | `84:9086` | `84:A384` | Next random draw. |
| `84:A3B7` | `CD A3` | `84` | `84:A3CD` | `84:A3B6` | Item two. |
| `84:A3D3` | `B9 82 82` | encoded | `82:82B9` | `84:A3D2` | Find a free record. |
| `84:A397` | `BF A3` | `84` | `84:A3BF` | `84:A394` | No item. |
| `84:A399` | `B4 A3` | `84` | `84:A3B4` | `84:A394` | Parameter two. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 82:B342

The lethal pellet leaves a separate setup visit.

```asm
; Source    M   X   Instruction       Interpretation
82:B342   8   8   LDX $03
82:B344   8   8   BNE $82:B35C      ; Only later calls spend the timer.
82:B346   8   8   INC $03
82:B348   8   8   LDA #$78
82:B34A   8   8   STA $16           ; Load 120 on 792.
82:B34C   8   8   LDA #$21
82:B34E   8   8   JSL $8088A2
82:B352   8   8   LDA $02
82:B354   8   8   CMP #$02
82:B356   8   8   BNE $82:B35B      ; The earlier scan already finished.
```

### 82:B35C

After the last decrement, apply the final map and stage the drops.

```asm
; Source    M   X   Instruction       Interpretation
82:B35C   8   8   DEC $16           ; Count down through visit 912.
82:B35E   8   8   BNE $82:B39A      ; 119 nonzero results.
82:B360   8   8   REP #$21
82:B362  16   8   LDA $05
82:B364  16   8   STA $002C
82:B367  16   8   LDA $08
82:B369  16   8   ADC #$FFE0        ; Map origin is 32 above body Y.
82:B36C  16   8   STA $002E
82:B36F  16   8   LDA $7FD61A
82:B373  16   8   STA $1E5E         ; Restore left 4032.
82:B376  16   8   LDA $7FD61C
82:B37A  16   8   STA $1E60         ; Restore right 6912.
82:B37D  16   8   LDA $7FD61E
82:B381  16   8   STA $1E68         ; Restore top 287.
82:B384  16   8   LDA $7FD620
82:B388  16   8   STA $1E6E         ; Restore bottom 543.
82:B38B  16   8   SEP #$20
82:B38D   8   8   LDA #$00
82:B38F   8   8   JSL $848011       ; Final selector zero clears the body footprint regardless of clock phase.
82:B393   8   8   JSR $B800         ; The actor is still available as the coordinate base.
82:B396   8   8   JML $828398       ; Release after all three attempts.
```

### 82:B39A

Alternate the footprint by bit one of the global clock.

```asm
; Source    M   X   Instruction       Interpretation
82:B39A   8   8   REP #$21
82:B39C  16   8   LDA $1F25
82:B39F  16   8   AND #$00FF        ; Only the low budget byte is compared.
82:B3A2  16   8   CMP #$0020
82:B3A5  16   8   BCS $82:B3C5      ; The update is admitted on each of the 119 visits.
82:B3A7  16   8   LDA $05
82:B3A9  16   8   STA $002C
82:B3AC  16   8   LDA $08
82:B3AE  16   8   ADC #$FFE0
82:B3B1  16   8   STA $002E
82:B3B4  16   8   LDX #$00
82:B3B6  16   8   LDA $0B9C
82:B3B9  16   8   BIT #$0002        ; The pair of successive clear or restore calls follows bit one.
82:B3BC  16   8   BEQ $82:B3C0
82:B3BE  16   8   LDX #$05          ; Selector five restores the original 27 words.
82:B3C0  16   8   TXA
82:B3C1  16   8   JSL $848011       ; Selector zero writes map one. The observed queue size is 248.
82:B3C5  16   8   STZ $0000
82:B3C8  16   8   LDA #$FFE0
82:B3CB  16   8   STA $0002
82:B3CE  16   8   LDA #$003F
82:B3D1  16   8   STA $0004
82:B3D4  16   8   STA $0006
82:B3D7  16   8   SEP #$20
82:B3D9   8   8   LDA #$07
82:B3DB   8   8   STA $0008
82:B3DE   8   8   JSL $84A4C6       ; The bounded effect window is entered every eighth visit from 798 to 910.
82:B3E2   8   8   RTL
```

### 82:B800

Apply cumulative position deltas and select rows three, five and one.

```asm
; Source    M   X   Instruction       Interpretation
82:B800   8   8   LDX #$02
82:B802   8   8   LDY #$04          ; Y offsets four, two and zero index overlapping pairs of words.
82:B804   8   8   REP #$20
82:B806  16   8   LDA $CBDD,Y
82:B809  16   8   CLC
82:B80A  16   8   ADC $05
82:B80C  16   8   STA $05           ; X values 4396, 4428 and 4448.
82:B80E  16   8   LDA $CBDF,Y
82:B811  16   8   CLC
82:B812  16   8   ADC $08
82:B814  16   8   SEC
82:B815  16   8   SBC #$0020        ; Subtract 32 after each Y delta.
82:B818  16   8   STA $08           ; Y values 593, 575 and 575.
82:B81A  16   8   SEP #$20
82:B81C   8   8   LDA $CBE9,X       ; Use the independent byte index two, one and zero.
82:B81F   8   8   PHX
82:B820   8   8   PHY
82:B821   8   8   JSL $84A37F       ; Row three selects no item. Both later draws select the same item variant.
82:B825   8   8   PLY
82:B826   8   8   PLX
82:B827   8   8   DEY
82:B828   8   8   DEY
82:B829   8   8   DEX
82:B82A   8   8   BPL $82:B804      ; The next iteration uses the modified actor position.
82:B82C   8   8   SEP #$20
82:B82E   8   8   RTS
```

### 84:A37F

Consume each request's own draw.

```asm
; Source    M   X   Instruction       Interpretation
84:A37F   8   8   ASL A
84:A380   8   8   ASL A
84:A381   8   8   ASL A
84:A382   8   8   DEC A
84:A383   8   8   TAX
84:A384   8   8   JSL $849086       ; Low results $4E, $28 and $B6.
84:A388   8   8   INX
84:A389   8   8   SEC
84:A38A   8   8   SBC $BB9F,X       ; Subtract weights for the current row.
84:A38D   8   8   BCS $84:A388
84:A38F   8   8   TXA
84:A390   8   8   AND #$07          ; Keep the first underflow column modulo eight.
84:A392   8   8   ASL A
84:A393   8   8   TAX
84:A394   8   8   JMP ($A397,X)     ; Column zero then column one twice.
```

### 84:A3B4

The two nonempty outcomes agree.

```asm
; Source    M   X   Instruction       Interpretation
84:A3B4   8   8   LDA #$02          ; Parameter two.
84:A3B6   8   8   JMP $A3CD         ; Request item two.
```

### 84:A3CD

Allocate consecutive records in the ordinary object pool.

```asm
; Source    M   X   Instruction       Interpretation
84:A3CD   8   8   REP #$10
84:A3CF   8  16   STA $0000
84:A3D2   8  16   JSL $8282B9       ; Resolve $1628, then $1658.
84:A3D6   8  16   BNE $84:A3F4
84:A3D8   8  16   INC $0000,X       ; Activate the free record.
84:A3DB   8  16   LDA #$02
84:A3DD   8  16   STA $000A,X       ; Both records receive type two.
84:A3E0   8  16   LDA $0000
84:A3E3   8  16   STA $000B,X       ; Parameter two from the branch above.
84:A3E6   8  16   REP #$20
84:A3E8  16  16   LDA $05
84:A3EA  16  16   STA $0005,X       ; Copy the current actor X.
84:A3ED  16  16   LDA $08
84:A3EF  16  16   STA $0008,X       ; Copy the current actor Y.
84:A3F2  16  16   SEP #$20
84:A3F4   8  16   SEP #$10
84:A3F6   8   8   RTL
```

## Sources

- `docs/parity/native-code/x1/x1-actor-21.md`
- `docs/parity/native-code/x1/x1-pool-f3cf-16.md`
- `docs/parity/native-code/x1/x1-pool-f336-0c.md`
- `docs/parity/native-code/x1/x1-actor-28.md`
- `docs/parity/native-code/x1/x1-actor-4b.md`
- `docs/parity/native-code/x1/x1-shared-82e3ff.md`
- `docs/parity/native-code/x1/x1-service-84a4ab.md`
- `docs/parity/native-code/x1/x1-actor-30.md`
- `tools/parity/test_x1_chameleon_axemax.py`
- `tools/parity/test_x1_sky_claw_capture.py`
- `tools/parity/test_x1_cave_path.py`
- `tools/parity/test_x1_anglerge.py`
- `tools/parity/test_x1_anglerge_window.py`
- `tools/parity/native_x1_stage01_columns.py`
- `tools/parity/test_x1_launch_course.py`

## Open questions

- Stage 01 checkpoint one. Use the foreground, player and READY setup of test_x1_chameleon_axemax. Execute the reset seed store. Starting on visit 175, supply controller words and consume the queues. Retain the camera, terrain, scan cursor, HP, inventory, actors and draws through visit 2419. There is no real-time interrupt, device feedback, concurrent transfer, scanline or display model.
- Walk right through 329 with jump from 288 through 325. Press shot on 357, 364 and 371. From 376 through 925 press right only with integer X below 4322 and shoot every tenth visit with remainder two. Leave the miniboss with sixteen player HP.
- Use the action and facing windows from the Sky Claw test and the fall suffix at $81:8542 on the listed falls. Retain the stack and WRAM over independent contact and effect suffixes at $84:9D23 and $84:A484. Omit the external reads and local counter updates. Four contacts and sixteen effects cannot set the sign bit from zero. Only $80:9A75 and $82:E416 may consult the respective counters.
- The test reads the actual 5, 8, 8 and 6-word rows on every update. The selector-five input comprises 27 distinct original map indices. The final item records are (4428,575) and (4448,575). Different draws can yield other outcomes.
- A11 and A12 in docs/parity/cloud-reviews/field-reports-2026-12-27.md. Source comparison to XSharp master 999a448e642383ac27becbd99b747a622864db12 under XSharp.Objects.X1. X1Anglerge.cs Defeat uses the map and 120 decrements. Its expiry block calls ReleaseCamera, BodyMap and Kill without an explicit equivalent of these three drop draws. Indirect item creation and downstream random state in a managed run remain to be checked.
