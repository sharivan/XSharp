# X1 — Room observes retirement, then a deferred pre-owned Body capsule

X1 USA v1.0, $87:FC19 at headerless file offset $03FC19. Even with Body already owned, the room follows the active actor through all 120 defeat visits. The same slot is later reused for a capsule. The capsule removes itself before the room tests ownership on that visit.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $1F08 | 1 | Requested group. | `87:FC16` |
| Low WRAM | $1F99 | 1 | Body ownership bit two. | `87:CABF`, `87:FC44` |
| Actor direct page | +$34 | 1 | Final actor countdown. | `81:CECC`, `81:CEF0` |
| Room direct page | +$0C | 2 | Low-WRAM address shared by successive occupants. | `87:FC08`, `87:FC30` |
| Room direct page | +$07 | 1 | Time to capsule, then to first row. | `87:FC12`, `87:FC1E`, `87:FC55` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `81:CEED` | `C6 A4 84` | encoded | `84:A4C6` | `81:CEEC` | Clock-gated scattered effects. |
| `81:CEF5` | `98 83 82` | encoded | `82:8398` | `81:CEF4` | Free the enemy. |
| `87:FC1A` | `87 B0 80` | encoded | `80:B087` | `87:FC19` | Request the group. |
| `87:FC23` | `21 83 82` | encoded | `82:8321` | `87:FC22` | Find the capsule slot. |
| `87:CAC5` | `98 83 82` | encoded | `82:8398` | `87:CAC4` | Free the capsule. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 81:CEC6

RT-55J defeat handler.

```asm
; Source    M   X   Instruction       Interpretation
81:CEC6   8   8   LDA $02
81:CEC8   8   8   BNE $81:CED0
81:CECA   8   8   LDA #$78
81:CECC   8   8   STA $34           ; Initialize 120 once.
81:CECE   8   8   INC $02
81:CED0   8   8   REP #$20
81:CED2  16   8   LDA #$FFE1
81:CED5  16   8   STA $0000         ; Signed base offset −31.
81:CED8  16   8   STA $0002
81:CEDB  16   8   LDA #$003F
81:CEDE  16   8   STA $0004         ; Mask each random displacement by 63.
81:CEE1  16   8   STA $0006
81:CEE4  16   8   LDA #$0003
81:CEE7  16   8   STA $0008         ; Use a clock mask of three.
81:CEEA  16   8   SEP #$20
81:CEEC   8   8   JSL $84A4C6       ; Request an effect before the decrement.
81:CEF0   8   8   DEC $34
81:CEF2   8   8   BNE $81:CEF8
81:CEF4   8   8   JSL $828398       ; Free on the final visit.
81:CEF8   8   8   RTS
```

### 84:A4C6

Only one clock residue continues.

```asm
; Source    M   X   Instruction       Interpretation
84:A4C6   8   8   PHP
84:A4C7   8   8   SEP #$30
84:A4C9   8   8   LDA $0B9C         ; Scheduler clock.
84:A4CC   8   8   AND $0008
84:A4CF   8   8   BNE $84:A518      ; Return if either low bit is set.
```

### 84:A484

Independent effect activation after the omitted device paths.

```asm
; Source    M   X   Instruction       Interpretation
84:A484   8  16   INC $0000,X       ; Activate the allocated slot.
84:A487   8  16   LDA #$02
84:A489   8  16   STA $000A,X       ; Selector two.
84:A48C   8  16   LDA $0004
84:A48F   8  16   STA $0016,X
84:A492   8  16   LDA $0005
84:A495   8  16   STA $000B,X
84:A498   8  16   STZ $0018,X
84:A49B   8  16   REP #$20
84:A49D  16  16   LDA $0000
84:A4A0  16  16   STA $0005,X       ; Copy the selected X coordinate.
84:A4A3  16  16   LDA $0002
84:A4A6  16  16   STA $0008,X
84:A4A9  16  16   PLP               ; Restore caller status.
```

### 87:FC08

Room phase six in the later pool.

```asm
; Source    M   X   Instruction       Interpretation
87:FC08   8   8   LDA ($0C)         ; Test the first byte at the tracked address.
87:FC0A   8   8   BNE $87:FC1D      ; Health zero still waits while the slot is active.
87:FC0C   8   8   LDA #$08
87:FC0E   8   8   STA $01
87:FC10   8   8   LDA #$60
87:FC12   8   8   STA $07           ; Delay 96.
87:FC14   8   8   LDA #$09
87:FC16   8   8   STA $1F08         ; Request group nine.
87:FC19   8   8   JSL $80B087       ; The probe records the request and omits the loading work.
87:FC1D   8   8   RTL
```

### 87:FC1E

Room phase eight.

```asm
; Source    M   X   Instruction       Interpretation
87:FC1E   8   8   DEC $07
87:FC20   8   8   BNE $87:FC36      ; Wait for zero.
87:FC22   8   8   JSL $828321       ; Regular actor allocation.
```

### 87:FC26

Successful reuse of the previous actor slot.

```asm
; Source    M   X   Instruction       Interpretation
87:FC26   8  16   BNE $87:FC37
87:FC28   8  16   INC $0000,X
87:FC2B   8  16   LDA #$4D
87:FC2D   8  16   STA $000A,X       ; Capsule $4D.
87:FC30   8  16   STX $0C           ; Track $0E68 again.
87:FC32   8  16   LDA #$0A
87:FC34   8  16   STA $01           ; Phase ten.
87:FC36   8  16   RTL
```

### 87:CA86

Capsule init.

```asm
; Source    M   X   Instruction       Interpretation
87:CA86   8   8   LDX $1F7A
87:CA89   8   8   CPX #$03
87:CA8B   8   8   BNE $87:CAB9      ; Stage two follows the stage lookup.
```

### 87:CAB9

Ownership check in the actor pass.

```asm
; Source    M   X   Instruction       Interpretation
87:CAB9   8   8   LDY $D362,X
87:CABC   8   8   LDA $D3D5,Y       ; Obtain the stage-specific mask.
87:CABF   8   8   AND $1F99         ; Body is present.
87:CAC2   8   8   BEQ $87:CAC8
87:CAC4   8   8   JML $828398       ; Free immediately.
```

### 87:FC44

Room ownership check after the capsule.

```asm
; Source    M   X   Instruction       Interpretation
87:FC44   8   8   LDA $1F99
87:FC47   8   8   AND #$04          ; Test Body independently of the capsule slot.
87:FC49   8   8   BEQ $87:FC63
87:FC4B   8   8   LDA #$0C
87:FC4D   8   8   STA $01
87:FC4F   8   8   LDA #$06
87:FC51   8   8   STA $04           ; Six edits.
87:FC53   8   8   LDA #$B4
87:FC55   8   8   STA $07           ; Initial delay 180.
87:FC57   8   8   REP #$20
87:FC59  16   8   LDA #$0610
87:FC5C  16   8   STA $05           ; X 1552.
87:FC5E  16   8   LDA #$0110
87:FC61  16   8   STA $08           ; Y 272.
87:FC63  16   8   RTL
```

## Sources

- `docs/parity/native-code/x1/x1-event-1d.md`
- `docs/parity/native-code/x1/x1-shared-81cc0c.md`
- `docs/parity/native-code/x1/x1-shared-81cd5c.md`
- `docs/parity/native-code/x1/x1-pool-f3cf-0d.md`
- `docs/parity/native-code/x1/x1-pool-f6a5-04.md`
- `docs/parity/native-code/x1/x1-service-84a4ab.md`
- `docs/parity/native-code/x1/x1-life-cycle.md`
- `docs/parity/native-code/x1/x1-actor-18.md`
- `docs/parity/native-code/x1/x1-pool-f336-0d.md`
- `tools/parity/test_x1_chameleon_axemax.py`
- `tools/parity/test_x1_sky_claw_capture.py`
- `tools/parity/test_x1_rt55j.py`
- `tools/parity/native_x1_cave.py`
- `docs/levels/x1-chameleon-arena.md`
- `tools/parity/test_x1_cave_body.py`

## Open questions

- Use stage 02 checkpoint zero with Body already owned, maximum health 32, the full-health command enabled and one spare. Use the foreground, READY and player windows from test_x1_chameleon_axemax. Execute the reset seed store. Hold right from visit 175 through 250, then align once in the upper corridor with player (1510,431) and camera (1278,256), before marker 23. The route to this alignment and acquisition are open. Visit numbers count scheduler calls. Omit cartridge operations, interrupts, concurrent uploads and presentation.
- Right through 369, idle through 769, right through 828, left through 879, right through 882. Start the four-visit attack commands on 883 and 1085. Jump from 1038 through 1082, adding right through 1060. Otherwise idle until 1858. Use the separate fall suffix at $81:8542 after stopping at $81:8526 on visit 1061, retaining WRAM and the CPU return stack.
- For all ten links, supply only each quotient requested at $81:F266, with no timing model. For allocated effects stop at $84:A46D and enter $84:A484 independently with the same WRAM and CPU return stack. Do not supply the external read or counter update. The probe rejects any reader of that effect counter. Group requests from $87:FC19 and $83:FE15 are recorded and the loading work omitted.
- Count the first defeat visit on 1107. The 30 allocations occur every fourth visit from 1110 through 1226. The final activation precedes the room request on 1226. The capsule is allocated on 1322. Actor retirement at $87:CAC4 precedes the room read at $87:FC44 on 1323.
- Only the pre-owned path is exercised here. The capsule acquisition sequence and allocation failure require other conditions.
