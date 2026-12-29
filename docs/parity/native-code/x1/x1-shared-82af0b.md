# X1 — Checkpoint one to the second Anglerge camera lock

X1 USA v1.0, $82:AF0B at headerless file offset $012F0B. The player and camera start at (4160,256) and (4032,287). At X 4224 the scanner claims actor $21 with parameter $82 in the first regular slot. The actor commits the four restrictions on visit 307. The last of 78 rise steps enters combat on 385.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor direct page | +$27 | 1 | Health before incoming fire. | `82:AE5D` |
| Actor direct page | +$02 | 1 | Entrance action. | `82:AE7C`, `82:AF2D`, `82:AF85` |
| Actor direct page | +$33 | 3 | Rise in subpixels. Separate low word and sign byte. | `82:AEBC`, `82:AF5C`, `82:AF62`, `82:AF6A` |
| Low WRAM | $1E4D | 2 | Camera left before the foreground step. | `82:AECF`, `82:AEE4` |
| Low WRAM | $1E5E | 2 | Camera left bound. | `82:AEE9`, `82:AF0B` |
| Low WRAM | $1E60 | 2 | Camera right bound. | `82:AEF0`, `82:AF14` |
| Low WRAM | $1E68 | 2 | Camera upper bound. | `82:AEF7`, `82:AF1D` |
| Low WRAM | $1E6E | 2 | Camera lower bound. | `82:AEFE`, `82:AF26` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `82:AEBF` | `0D B4` | `82` | `82:B40D` | `82:AEBE` | Initial scroll calculation. |
| `82:AEC7` | `0D B4` | `82` | `82:B40D` | `82:AEC6` | Repeated scroll calculation. |
| `82:AF55` | `59 B7` | `82` | `82:B759` | `82:AF54` | Linked parts. |
| `82:AF58` | `2F B8` | `82` | `82:B82F` | `82:AF57` | Rise effect gate. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 82:AE57

Body initialization in the scheduler after the admission pass.

```asm
; Source    M   X   Instruction       Interpretation
82:AE57   8   8   LDA #$04
82:AE59   8   8   STA $26           ; Contact value four.
82:AE5B   8   8   LDA #$40
82:AE5D   8   8   STA $27           ; First update on 286. The low seven bits start at 64.
82:AE5F   8   8   STA $29           ; Separate nonzero part latch permits a later scan.
82:AE61   8   8   LDA #$07
82:AE63   8   8   STA $28           ; Row seven supplies the first response.
82:AE65   8   8   STZ $2C
82:AE67   8   8   STZ $3A
82:AE69   8   8   STZ $2A
82:AE6B   8   8   STZ $19           ; No proposal has repeated.
82:AE6D   8   8   LDA #$FF
82:AE6F   8   8   STA $18           ; No action matches this sentinel.
82:AE71   8   8   LDA $0B
82:AE73   8   8   BMI $82:AE7A      ; Parameter $82 takes the entrance branch.
```

### 82:AE7A

Displace all three parts before testing the approach.

```asm
; Source    M   X   Instruction       Interpretation
82:AE7A   8   8   LDA #$02
82:AE7C   8   8   STA $02
82:AE7E   8   8   STA $0BA1         ; Select the guarded entrance.
82:AE81   8   8   REP #$31          ; Widen both registers and clear carry.
82:AE83  16  16   LDX $1A
82:AE85  16  16   LDA $0008,X
82:AE88  16  16   ADC #$0050
82:AE8B  16  16   STA $0008,X       ; Eye Y gains 80.
82:AE8E  16  16   LDX $1C
82:AE90  16  16   LDA $0008,X
82:AE93  16  16   CLC
82:AE94  16  16   ADC #$0050
82:AE97  16  16   STA $0008,X       ; Middle component in the separate $1628 pool.
82:AE9A  16  16   LDX $0F
82:AE9C  16  16   LDA $0008,X
82:AE9F  16  16   CLC
82:AEA0  16  16   ADC #$0050
82:AEA3  16  16   STA $0008,X       ; Third component.
82:AEA6  16  16   LDA $0B
82:AEA8  16  16   AND #$007F        ; Retain variant two here.
82:AEAB  16  16   ASL A
82:AEAC  16  16   TAX
82:AEAD  16  16   LDA $CBEC,X
82:AEB0  16  16   STA $1F28
82:AEB3  16  16   LDA $CBF2,X
82:AEB6  16  16   STA $1F2A
82:AEB9  16  16   LDA #$0050
82:AEBC  16  16   STA $34           ; Load the integer word of the 24-bit rise.
82:AEBE  16  16   JSR $B40D         ; Set up the initial shadow.
82:AEC1  16  16   SEP #$30
82:AEC3   8   8   RTL
```

### 82:AEC4

The saved camera left already exceeds 4382 minus 288.

```asm
; Source    M   X   Instruction       Interpretation
82:AEC4   8   8   REP #$20
82:AEC6  16   8   JSR $B40D         ; The first of two comparisons follows the scroll update.
82:AEC9  16   8   LDA $05
82:AECB  16   8   CLC
82:AECC  16   8   ADC #$FEE0
82:AECF  16   8   CMP $1E4D
82:AED2  16   8   BCC $82:AEDE      ; Take the closer check.
```

### 82:AEDE

Compare the previous camera position before the later foreground step.

```asm
; Source    M   X   Instruction       Interpretation
82:AEDE  16   8   LDA $05
82:AEE0  16   8   CLC
82:AEE1  16   8   ADC #$FF00        ; 4382 minus 256 gives 4126.
82:AEE4  16   8   CMP $1E4D
82:AEE7  16   8   BCS $82:AF3B      ; At the end of 306 camera X is 4127. On 307 the unsigned comparison permits the lock.
82:AEE9  16   8   LDA $1E5E
82:AEEC  16   8   STA $7FD61A       ; Save the original left limit 4032.
82:AEF0  16   8   LDA $1E60
82:AEF3  16   8   STA $7FD61C       ; Original right limit 6912.
82:AEF7  16   8   LDA $1E68
82:AEFA  16   8   STA $7FD61E       ; Original upper limit 287.
82:AEFE  16   8   LDA $1E6E
82:AF01  16   8   STA $7FD620       ; Original lower limit 543.
82:AF05  16   8   LDA $05
82:AF07  16   8   CLC
82:AF08  16   8   ADC #$FF60
82:AF0B  16   8   STA $1E5E         ; New left limit 4222.
82:AF0E  16   8   LDA $05
82:AF10  16   8   CLC
82:AF11  16   8   ADC #$FF70
82:AF14  16   8   STA $1E60         ; New right limit 4238.
82:AF17  16   8   LDA $08
82:AF19  16   8   CLC
82:AF1A  16   8   ADC #$FF30
82:AF1D  16   8   STA $1E68         ; New upper limit 425.
82:AF20  16   8   LDA $08
82:AF22  16   8   CLC
82:AF23  16   8   ADC #$FF80
82:AF26  16   8   STA $1E6E         ; New lower limit 505.
82:AF29  16   8   SEP #$20
82:AF2B   8   8   LDA #$04
82:AF2D   8   8   STA $02           ; Select the rise with byte A.
82:AF2F   8   8   LDA #$3C
82:AF31   8   8   JSL $84A333
82:AF35   8   8   LDA #$30
82:AF37   8   8   JSL $8088A2
```

### 82:AF3B

The wait and lock paths share a width-independent return.

```asm
; Source    M   X   Instruction       Interpretation
82:AF3B   8   8   RTL               ; Return to the ordinary scheduler.
```

### 82:AF54

Rise on visits 308 through 385 before weapon handling can run.

```asm
; Source    M   X   Instruction       Interpretation
82:AF54   8   8   JSR $B759         ; Apply the part adjustment.
82:AF57   8   8   JSR $B82F         ; Try a small effect on the scheduled ticks.
82:AF5A   8   8   REP #$20
82:AF5C  16   8   LDA $33
82:AF5E  16   8   SEC
82:AF5F  16   8   SBC #$0108        ; Spend 264 subpixels per update.
82:AF62  16   8   STA $33
82:AF64  16   8   SEP #$20
82:AF66   8   8   LDA $35
82:AF68   8   8   SBC #$00          ; Propagate borrow through the signed high byte.
82:AF6A   8   8   STA $35
82:AF6C   8   8   BPL $82:AF8B      ; After 77 updates 152 subpixels remain. Update 78 crosses zero.
82:AF6E   8   8   REP #$10
82:AF70   8  16   LDX $1A
82:AF72   8  16   LDA $08
82:AF74   8  16   CLC
82:AF75   8  16   ADC #$08
82:AF77   8  16   STA $0008,X       ; The final eye correction is a byte store.
82:AF7A   8  16   LDX $1C
82:AF7C   8  16   STZ $002B,X
82:AF7F   8  16   SEP #$10
82:AF81   8   8   LDA #$02
82:AF83   8   8   STA $01           ; Set outer phase two.
82:AF85   8   8   STZ $02           ; Start the idle action.
82:AF87   8   8   STZ $0BA1         ; Drop the entrance flag.
82:AF8A   8   8   RTL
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
- Walk right through 329 with jump from 288 through 325. Press shot on 357, 364 and 371. From 376 through 925 press right only with integer X below 4322 and shoot every tenth visit with remainder two. Leave the miniboss with sixteen player HP.
- Use the action and facing windows from the Sky Claw test and the fall suffix at $81:8542 on the listed falls. Retain the stack and WRAM over independent contact and effect suffixes at $84:9D23 and $84:A484. Omit the external reads and local counter updates. Four contacts and sixteen effects cannot set the sign bit from zero. Only $80:9A75 and $82:E416 may consult the respective counters.
- A11 and A12 in docs/parity/cloud-reviews/field-reports-2026-12-27.md. Source comparison to XSharp master 999a448e642383ac27becbd99b747a622864db12 under XSharp.Objects.X1. X1Anglerge.cs Enter and SaveCamera use both distance thresholds, an 80-pixel rise and the four actor-relative limits. This approach covers the second placement and its high-bit parameter. The earlier stage placement is outside this checkpoint.
