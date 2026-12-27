# X3 — Unused by the eight rematch pads, effect $10 action $1A

$01:ECCC (headerless file offset $00ECCC). The X3 stage $0C pads hide the player and return at $01:EC8C. The X2 counterpart calls its overlay issuer there. A similar issuer still exists in X3. Direct invocation initializes an effect whose first marker already requests removal. The active action $02:F3F6 (file $0173F6) follows player coordinates only when its marker is artificially changed in this test. No natural X3 call to $01:ECCC is established.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Small effect D=$1818+$20*n | +$00 | 2 | Allocation increments the low byte. The high byte gates descriptor consumption. | `01:ECD2`, `02:F263`, `02:F267` |
| Small effect D=$1818+$20*n | +$02 | 1 | Action offset $1A persists through initialization. | `01:ECE1`, `02:F2A7` |
| Small effect D=$1818+$20*n | +$0A | 2 | ID $10 and initial parameter $2C. Parameter cleared on first dispatch. | `01:ECD7`, `01:ECDC`, `02:F26B` |
| Small effect D=$1818+$20*n | +$0F | 1 | Negative immediately after selecting group $82 and selector zero. Release takes precedence over copy and animation. | `02:F2A3`, `02:F3F6` |
| Small effect D=$1818+$20*n | +$11 | 1 | Initial $30 allows the first descriptor lookup to merge attribute bits. | `01:ECE6` |
| Player D=$09D8 | +$05 | 2 | Integer X read only on the artificial nonterminal path. | `02:F400`, `02:F403` |
| Player D=$09D8 | +$08 | 2 | Integer Y read only on the artificial nonterminal path. | `02:F405`, `02:F408` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `01:ECCD` | `59 D8 02` | encoded | `02:D859` | `01:ECCC` | First free small slot or Z clear. No child allocation inside the shared allocator. |
| `02:F2A4` | `67 B9 04` | encoded | `04:B967` | `02:F2A3` | Initialize the script, preserving the caller widths and data bank. |
| `02:F2C6` | `F6 F3` | `02` | `02:F3F6` | `02:F2A9` | Action $1A checks the marker before adopting the player position. |
| `02:F3FB` | `28 D9 02` | encoded | `02:D928` | `02:F3FA` | Immediate release without a list request. |
| `02:F40D` | `4A B9 04` | encoded | `04:B94A` | `02:F40C` | Script tick. |
| `02:F411` | `36 D6 02` | encoded | `02:D636` | `02:F410` | Camera and queue checks. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:D98E` | `03598E` | `02:F270`, `02:F29B`, `02:F2A0`, `02:F296` | 1 | 4 | 1 + 1 + 1 + 1 | 4 | Operand `06:D8DE`, first byte index 176. Effect $10 parameter $2C selects the four metadata fields at $06:D98E..D991. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 01:ECCC

Direct service entry only. A short caller would supply binary arithmetic and M8/X8, with DBR=$06 for the low WRAM mirror. D is unchanged.

```asm
; Source    M   X   Instruction       Interpretation
01:ECCC   8   8   JSL $02D859       ; The allocator scans 40 words at $1818 through $1CF8 in steps of $20. Free requires both bytes zero. It returns M8/X16.
01:ECD0   8   8   BNE $01:ECE9      ; Z clear fails with X=$1D18. No retry, countdown or slot write on failure.
01:ECD2   8   8   INC $0000,X       ; Z set returns a free address. Increment the first byte, leaving the zero phase byte as found.
01:ECD5   8   8   LDA #$10
01:ECD7   8   8   STA $000A,X       ; Effect family $10 via $00:F5FF. No pose or parent link here.
01:ECDA   8   8   LDA #$2C
01:ECDC   8   8   STA $000B,X       ; First-pass parameter $2C. It will be consumed once.
01:ECDF   8   8   LDA #$1A
01:ECE1   8   8   STA $0002,X       ; Byte offset $1A into $02:F2AC, independent of the descriptor.
01:ECE4   8   8   LDA #$30
01:ECE6   8   8   STA $0011,X       ; Set the initial attribute byte to $30. Leave fractions, priority and previous marker untouched.
01:ECE9   8   8   SEP #$10          ; Reduce both indices, truncating the returned slot address. Both routes leave Z clear, so it is too late to test for success.
01:ECEB   8   8   RTS               ; RTS. The preceding pad routine ends at $01:ECCB with RTL. There is no fallthrough.
```

### 02:F263

Shared effect setup, repeated to verify the parameter-specific table read. The resource remap path is listed in x3-shared-07fd20.

```asm
; Source    M   X   Instruction       Interpretation
02:F263   8   8   LDA $01           ; Here D denotes the effect slot. The normal low-bank sweep reaches it through $00:DB1B and $00:F5FF.
02:F265   8   8   BNE $02:F2A7      ; After the first dispatch, bypass all selection and jump to the action.
02:F267   8   8   INC $01           ; The first dispatch sets +$01 to one.
02:F269   8   8   LDA $0B
02:F26B   8   8   STZ $0B           ; Consume +$0B immediately. The two shifts make Y=$B0 for this request.
02:F26D   8   8   ASL A
02:F26E   8   8   ASL A
02:F26F   8   8   TAY
02:F270   8   8   LDA $D8DE,Y       ; With DBR=$06, $06:D98E selects index $8F. The resource and low attribute bits come from $7F:828F and $7F:838F.
02:F273   8   8   CMP #$FF
02:F275   8   8   BEQ $02:F296      ; This row is not $FF. The emitted $30 also has bits 1..3 clear so both lookups run.
```

### 02:F296

Remaining descriptor fields. These are selectors, not recovered visual output.

```asm
; Source    M   X   Instruction       Interpretation
02:F296   8   8   LDA $D8E1,Y       ; Priority zero.
02:F299   8   8   STA $12
02:F29B   8   8   LDA $D8DF,Y       ; Script group $82.
02:F29E   8   8   STA $16
02:F2A0   8   8   LDA $D8E0,Y       ; Selector zero.
02:F2A3   8   8   JML $04B967       ; Tail through $04:B967 to the sweep caller. The selection leaves +$14=$A11F, +$13=$FF and +$0F=$80. No submission here.
```

### 02:F2A7

Reuse the active dispatch to bind the distinct action pointer.

```asm
; Source    M   X   Instruction       Interpretation
02:F2A7   8   8   LDX $02           ; X receives byte offset $1A from the issuer. No second shift.
02:F2A9   8   8   JMP ($F2AC,X)     ; PBR=$02 supplies the bank of the pointer and of its target.
```

### 02:F3F6

Marker test after initialization.

```asm
; Source    M   X   Instruction       Interpretation
02:F3F6   8   8   LDA $0F           ; N follows bit 7 of +$0F. No wait for +$13 to expire.
02:F3F8   8   8   BPL $02:F3FE      ; A nonnegative marker is required for either coordinate copy.
02:F3FA   8   8   JML $02D928       ; The observed $80 goes here on the first active pass. Clear words at +$00,+$02,+$0E. Keep the untouched integer position and duration.
```

### 02:F3FE

Artificial nonnegative marker. No occupancy, identity or visibility test on the fixed player record.

```asm
; Source    M   X   Instruction       Interpretation
02:F3FE   8   8   REP #$20          ; Select 16-bit A only.
02:F400  16   8   LDA $09DD         ; Read integer X through the low WRAM mirror.
02:F403  16   8   STA $05           ; Leave effect fraction +$04 unchanged.
02:F405  16   8   LDA $09E0         ; Read integer Y at the same fixed record.
02:F408  16   8   STA $08           ; Leave +$07 unchanged.
02:F40A  16   8   SEP #$20          ; Return to M8/X8.
02:F40C   8   8   JSL $04B94A       ; Advance the effect script. No second marker test until the next dispatch.
02:F410   8   8   JML $02D636       ; Try ordinary submission after advancing the script.
```

## Sources

- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-additional-checkpoints-12.md`
- `docs/parity/native-code/x3/x3-shared-04b209.md`
- `docs/parity/native-code/x3/x3-actor-notor-banger.md`
- `docs/parity/native-code/x3/x3-shared-04b66b.md`
- `docs/parity/native-code/x3/x3-shared-07fd20.md`
- `docs/parity/native-code/x2/x2-additional-checkpoints-12.md`
- `docs/parity/native-code/x2/x2-shared-03ec5e.md`
- `tools/parity/test_x3_gauntlet.py`
- `tools/parity/test_x2_late_effects.py`
- `XSharp/Engine/Entities/Objects/VileTransporter.cs`
- `XSharp/Engine/VileStageTransfer.cs`

## Open questions

- Regression. test_x3_small_effect_steps.py reuses test_x3_gauntlet with contact and floor supplied. On all eight stage $0C placements, t26 from t0 initialization passes $01:EC82, $01:EC86, $01:EC89 and RTL $01:EC8C. The pad does not call $01:ECCC or $02:D859 before the reload request on t50. Consuming a player request separately can reach the material effect at $04:B295, ID $10 parameter $14. Do not count it as this overlay.
- The word $ECCC does not occur literally in bank $01 of the selected X3 image. Relative and computed destinations remain open. The X2 stage 12 route in test_x2_late_effects has a JSR at $2A:F0AB. The last 28 bytes of the X2 issuer at $2A:F0E8 match X3 $01:ECD0, but the X2 overlay copies the player for 17 visits. The shared initialization parameters do not guarantee the same script or even a live caller.
- Direct issuer controls cover free slots 0 and 39 and a pool full of nonzero phase bytes. With a free slot and the ordinary scan, +$10 is not a lifetime. The script duration $FF survives release. With $1F29 set for a pass the positive slot waits an extra scan before initialization. Forcing the marker to $00 or $7F after setup replaces only integer coordinates. Forcing $80 or $FF releases before either copy.
- XSharp. VileTransporter switches from Oscillating to Hidden without requesting this actor. Its own route uses VileStageTransfer and stage 9. The absence of the X2 call in the X3 rematch pads gives no reason to transplant the X2 overlay into that managed controller. No managed rematch or video comparison is claimed.
