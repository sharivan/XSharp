# X1 — First boss dispatch and physical landing from the airport retry

X1 USA v1.0, $87:D884 at headerless file offset $03D884. The first actor update on 408 consumes the first of sixty delay ticks. The position is installed on 468 at camera left plus 208 and camera top. Real floor resolution arrests the descent at Y 196 before the health fill.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor direct page | +$34 | 1 | Admission delay. | `87:D87B`, `87:D888` |
| Actor direct page | +$05 | 2 | Initial X. | `87:D8EA` |
| Actor direct page | +$08 | 2 | Initial Y. | `87:D8EF` |
| Actor direct page | +$1C | 2 | Signed upward velocity. | `87:D8F4` |
| Actor direct page | +$2F | 1 | Airborne byte. | `87:D8FF`, `87:D92A` |
| Low WRAM | $1E4D | 2 | Camera left. | `87:D8E3` |
| Low WRAM | $1E50 | 2 | Camera top. | `87:D8EC` |
| Low WRAM | $1F0E | 2 | Published boss direct page. | `87:D937` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `87:D861` | `69 D8` | `87` | `87:D869` | `87:D85E` | Admission. |
| `87:D863` | `BE D8` | `87` | `87:D8BE` | `87:D85E` | Entry. |
| `87:D865` | `A1 D9` | `87` | `87:D9A1` | `87:D85E` | First attack. |
| `87:D8C7` | `D1 D8` | `87` | `87:D8D1` | `87:D8C0` | Place. |
| `87:D8C9` | `02 D9` | `87` | `87:D902` | `87:D8C0` | Descend. |
| `87:D8CB` | `3D D9` | `87` | `87:D93D` | `87:D8C0` | Landing. |
| `87:D8CD` | `4A D9` | `87` | `87:D94A` | `87:D8C0` | Fill. |
| `87:D8CF` | `92 D9` | `87` | `87:D992` | `87:D8C0` | Release. |
| `87:D870` | `D3 AA 84` | encoded | `84:AAD3` | `87:D86F` | Completion check. |
| `87:D88E` | `7D 82 82` | encoded | `82:827D` | `87:D88D` | Body setup. |
| `87:D903` | `5D 82 82` | encoded | `82:825D` | `87:D902` | Vertical integration. |
| `87:D91D` | `BE 91 84` | encoded | `84:91BE` | `87:D91C` | Floor test. |
| `87:D931` | `07 8F 84` | encoded | `84:8F07` | `87:D930` | Landing sequence. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 87:D85C

Body on the following regular pass.

```asm
; Source    M   X   Instruction       Interpretation
87:D85C   8   8   LDX $01
87:D85E   8   8   JMP ($D861,X)     ; Dispatch by outer offset.
```

### 87:D869

Test completion exactly once.

```asm
; Source    M   X   Instruction       Interpretation
87:D869   8   8   LDA $02
87:D86B   8   8   BNE $87:D888      ; The recurring wait bypasses the admission check.
87:D86D   8   8   INC $02
87:D86F   8   8   JSL $84AAD3       ; Check stage completion.
87:D873   8   8   BEQ $87:D879      ; This fresh stage allows the entry.
```

### 87:D879

Load sixty and immediately spend one.

```asm
; Source    M   X   Instruction       Interpretation
87:D879   8   8   LDA #$3C
87:D87B   8   8   STA $34           ; Set the delay.
87:D87D   8   8   LDA $1F26
87:D880   8   8   BEQ $87:D888      ; The checkpoint reaches the external call.
87:D882   8   8   LDA #$2E
87:D884   8   8   JSL $8087A2       ; Observe the call site only.
87:D888   8   8   DEC $34           ; 59 after visit 408.
87:D88A   8   8   BEQ $87:D88D      ; Reach zero on 467.
87:D88C   8   8   RTL
```

### 87:D88D

Set up the body before placement.

```asm
; Source    M   X   Instruction       Interpretation
87:D88D   8   8   JSL $82827D       ; Shared setup on 467.
87:D891   8   8   LDA $11
87:D893   8   8   ORA #$30
87:D895   8   8   STA $11
87:D897   8   8   AND #$0E
87:D899   8   8   STA $33
87:D89B   8   8   LDA #$83
87:D89D   8   8   STA $10
87:D89F   8   8   LDA #$02
87:D8A1   8   8   STA $12
87:D8A3   8   8   STZ $27           ; Health is initially zero.
87:D8A5   8   8   STZ $36
87:D8A7   8   8   STZ $37
87:D8A9   8   8   LDA #$04
87:D8AB   8   8   STA $26           ; Contact damage four.
87:D8AD   8   8   REP #$20
87:D8AF  16   8   LDA #$D407
87:D8B2  16   8   STA $20           ; Body descriptor.
87:D8B4  16   8   LDA #$B32E
87:D8B7  16   8   STA $31
87:D8B9  16   8   SEP #$20
87:D8BB   8   8   STZ $02           ; Enter with substep zero.
87:D8BD   8   8   RTL
```

### 87:D8BE

Dispatch the five entry substeps.

```asm
; Source    M   X   Instruction       Interpretation
87:D8BE   8   8   LDX $02
87:D8C0   8   8   JSR ($D8C7,X)     ; The first placement has its own visit.
87:D8C3   8   8   JML $8280B4
```

### 87:D8D1

Position from the live camera on 468.

```asm
; Source    M   X   Instruction       Interpretation
87:D8D1   8   8   LDA #$02
87:D8D3   8   8   STA $02           ; The next state is descent.
87:D8D5   8   8   LDA #$05
87:D8D7   8   8   STA $38
87:D8D9   8   8   JSL $848F07
87:D8DD   8   8   LDA #$01
87:D8DF   8   8   TSB $11
87:D8E1   8   8   REP #$20
87:D8E3  16   8   LDA $1E4D
87:D8E6  16   8   CLC
87:D8E7  16   8   ADC #$00D0        ; Add 208 to the camera left.
87:D8EA  16   8   STA $05           ; X 7216.
87:D8EC  16   8   LDA $1E50
87:D8EF  16   8   STA $08           ; Y 47.
87:D8F1  16   8   LDA #$FF00
87:D8F4  16   8   STA $1C           ; Signed upward velocity −256.
87:D8F6  16   8   LDA #$D407
87:D8F9  16   8   STA $20
87:D8FB  16   8   SEP #$20
87:D8FD   8   8   LDA #$FF
87:D8FF   8   8   STA $2F           ; Set the airborne byte.
87:D901   8   8   RTS
```

### 87:D902

One-pixel descent and ordinary floor test.

```asm
; Source    M   X   Instruction       Interpretation
87:D902   8   8   JSL $82825D       ; Move before the floor query.
87:D906   8   8   JSL $848EEA
87:D90A   8   8   LDA $17
87:D90C   8   8   BPL $87:D91C
87:D90E   8   8   AND #$7F
87:D910   8   8   STA $17
87:D912   8   8   LDA $0F
87:D914   8   8   BPL $87:D91C
87:D916   8   8   LDA #$58
87:D918   8   8   JSL $8088A2
87:D91C   8   8   JSL $8491BE       ; Use the original terrain service.
87:D920   8   8   LDA $2B
87:D922   8   8   AND #$04
87:D924   8   8   BEQ $87:D93C      ; Bit two confirms landing.
87:D926   8   8   LDA #$04
87:D928   8   8   STA $02           ; Switch to substep four.
87:D92A   8   8   STZ $2F           ; Clear airborne.
87:D92C   8   8   LDA #$0B
87:D92E   8   8   STA $38
87:D930   8   8   JSL $848F07       ; Install selector eleven.
87:D934   8   8   REP #$20
87:D936  16   8   TDC
87:D937  16   8   STA $1F0E         ; Publish the boss record.
87:D93A  16   8   SEP #$20
87:D93C   8   8   RTS
```

## Sources

- `docs/parity/native-code/x1/x1-event-20.md`
- `docs/parity/native-code/x1/x1-pool-f3cf-2f.md`
- `docs/parity/native-code/x1/x1-shared-87de3f.md`
- `docs/parity/native-code/x1/x1-shared-87dde0.md`
- `tools/parity/test_x1_chameleon_axemax.py`
- `tools/parity/test_x1_sky_claw_capture.py`
- `tools/parity/test_x1_eagle_scroll.py`
- `tools/parity/test_x1_boss_victory.py`
- `XSharp.Bosses.X1/Controllers/StormEagleControl.cs`
- `tools/parity/test_x1_eagle_checkpoint.py`

## Open questions

- A17, stage 05 checkpoint two. Use the stage preload, READY and bounded player actions from the prior controls. Execute the reset seed store and hold right from 175 through 759. The initial player X is 6800 with camera (6672,0). This fixture starts the checkpoint with zero previous X, the crossing case of test_x1_eagle_scroll. The $2F latch $1F45 is two when READY releases.
- No actor, HP, gate, alignment, terrain or camera adjustment during the approach. Observe the calls to $80:87A2 on 408 and 728 at the caller and omit the external operation. The clock numbers refer to scheduler visits. Interrupts, asynchronous transfers, hardware responses and presentation are outside this test.
- Comparison with XSharp master 999a448e642383ac27becbd99b747a622864db12, XSharp.Bosses.X1/Controllers/StormEagleControl.cs and XSharp.Tests/X1AirportCheckpointTests.cs. Admission, EntryDelay and Entrance agree on sixty delay visits followed by position placement. The initial boarding case in X1AirportRoutesTests uses a different camera origin and can place the same actor at X 6192.
