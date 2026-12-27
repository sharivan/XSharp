# X3 — Checkpoint four and the first-update exception to the queued-work gate

$03:BA33 (headerless file offset $01BA33). The first fixed actor uses mode $14. The second uses mode $16 at $03:BA5E (headerless file $01BA5E). Both repeat only while $1F38 is zero, but only $16 bypasses the queued-work test when initializing. Both keep their header and skip even the placement call when bit 6 of $1FB2 is set. D=$0CC8, DBR=$06, M8/X8 on the incoming fixed-slot dispatch.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Fixed actor D=$0CC8 | +$01 | 1 | Mode offset selected by the two checkpoint admissions. | `03:A822` |
| Fixed actor D=$0CC8 | +$02 | 1 | Initialization latch. Starts at zero, becomes 3 after shared setup. A nonzero value skips setup. | `03:BA3B`, `03:BA3F`, `03:BA66`, `03:BA6A` |
| Fixed actor D=$0CC8 | +$11 | 1 | The first setup retains $2C. The second replaces it with $26. | `03:BA44`, `03:BA82` |
| Fixed actor D=$0CC8 | +$13 | 1 | Pose duration byte. In mode $14 the first decrement takes 80 to 79 when the work byte is clear. | `03:BA49`, `03:BA52`, `03:BA91` |
| Fixed actor D=$0CC8 | +$17 | 1 | Pose index and pending bit. A blocked first $14 visit holds $80 until a later advancement admits the transfer. | `03:BA49`, `03:BA56`, `03:BA95` |
| Low WRAM | $1FB2 | 1 | Bit 6 blocks both actors, even their placement tests. It leaves activation and the latch intact. | `03:BA33`, `03:BA5E` |
| Low WRAM | $1F38 | 1 | Shared work count. Any nonzero value blocks a repeat. Mode $16 bypasses this gate for its initial pass. | `03:BA4D`, `03:BA8C` |
| Low WRAM | $00A4 | 1 | Byte cursor of the transfer list, independently of the work estimate. | `03:BA56`, `03:BA95` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `03:A83B` | `33 BA` | `03` | `03:BA33` | `03:A824` | Mode $14 admitted by $00:AC44. |
| `03:A83D` | `5E BA` | `03` | `03:BA5E` | `03:A824` | Mode $16 admitted by $00:AE09. |
| `03:BA42` | `37 BB` | `03` | `03:BB37` | `03:BA41` | Group $4A and descriptor $D6A8. |
| `03:BA45` | `A9 BA` | `03` | `03:BAA9` | `03:BA44` | Enter after the first palette request at $03:BA9D. End with attributes $2C and contact pointer $B40E. |
| `03:BA4A` | `67 B9 04` | encoded | `04:B967` | `03:BA49` | Install selector $50 before testing the work byte. The pending bit can survive this visit. |
| `03:BA53` | `4A B9 04` | encoded | `04:B94A` | `03:BA52` | Advance the script before testing for a pending transfer. |
| `03:BA57` | `A2 BC 04` | encoded | `04:BCA2` | `03:BA56` | Consume the pending bit, if present, through the shared job producer. |
| `03:BA5B` | `36 D6 02` | encoded | `02:D636` | `03:BA5A` | Refresh the placement byte even when work blocked the advance. |
| `03:BA6D` | `37 BB` | `03` | `03:BB37` | `03:BA6C` | Group $4A and descriptor $D6A8. |
| `03:BA70` | `A9 BA` | `03` | `03:BAA9` | `03:BA6F` | First request with X=$0050 and Y=$00D0, then shared setup. |
| `03:BA7B` | `4A 80 01` | encoded | `01:804A` | `03:BA7A` | Repeat the palette entry with X=$0020 and Y=$00D0. |
| `03:BA87` | `67 B9 04` | encoded | `04:B967` | `03:BA86` | Install selector $5C with M8/X16. |
| `03:BA92` | `4A B9 04` | encoded | `04:B94A` | `03:BA91` | First visit M8/X16, later visits M8/X8. All three long calls retain their instruction lengths. |
| `03:BA96` | `A2 BC 04` | encoded | `04:BCA2` | `03:BA95` | In the supplied first visit this adds 22 units of work and sixteen bytes of list records. |
| `03:BA9A` | `36 D6 02` | encoded | `02:D636` | `03:BA99` | Both paths tail through the same placement call. The caller restores M8/X8. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 03:A822

Reuse the outer fixed dispatch for the two late entries.

```asm
; Source    M   X   Instruction       Interpretation
03:A822   8   8   LDX $01           ; Load the mode as a byte offset.
03:A824   8   8   JMP ($A827,X)     ; Read the target word in bank $03, regardless of the data bank.
```

### 03:BA33

Gate the first mode on every call.

```asm
; Source    M   X   Instruction       Interpretation
03:BA33   8   8   LDA $1FB2
03:BA36   8   8   BIT #$40          ; BIT immediate tests bit 6 through Z.
03:BA38   8   8   BEQ $03:BA3B
03:BA3A   8   8   RTL               ; Suppressed. Preserve the header and initialization byte.
```

### 03:BA3B

Mode $14 setup. Both paths continue at the queued-work load.

```asm
; Source    M   X   Instruction       Interpretation
03:BA3B   8   8   LDA $02
03:BA3D   8   8   BNE $03:BA4D      ; Any nonzero +$02 is enough to skip setup.
03:BA3F   8   8   INC $02           ; Increment once. The setup at $03:BAC4 and $03:BAC6 increments twice more.
03:BA41   8   8   JSR $BB37         ; Group $4A and descriptor $D6A8.
03:BA44   8   8   JSR $BAA9         ; Enter after the first palette request at $03:BA9D. End with attributes $2C and contact pointer $B40E.
03:BA47   8   8   LDA #$50
03:BA49   8   8   JSL $04B967       ; Install selector $50 before testing the work byte. The pending bit can survive this visit.
```

### 03:BA4D

Common gate for initial and repeat calls in mode $14.

```asm
; Source    M   X   Instruction       Interpretation
03:BA4D   8   8   LDA $1F38
03:BA50   8   8   BNE $03:BA5A      ; All nonzero values skip both calls below, including values 1 and 63.
03:BA52   8   8   JSL $04B94A       ; Advance the script before testing for a pending transfer.
03:BA56   8   8   JSL $04BCA2       ; Consume the pending bit, if present, through the shared job producer.
03:BA5A   8   8   JML $02D636       ; Refresh the placement byte even when work blocked the advance.
```

### 03:BA5E

Gate the second mode on every call.

```asm
; Source    M   X   Instruction       Interpretation
03:BA5E   8   8   LDA $1FB2
03:BA61   8   8   BIT #$40          ; Same suppression test as $03:BA36.
03:BA63   8   8   BEQ $03:BA66
03:BA65   8   8   RTL               ; Return before the initialization latch or placement service.
```

### 03:BA66

Mode $16 setup. The first visit always advances.

```asm
; Source    M   X   Instruction       Interpretation
03:BA66   8   8   LDA $02
03:BA68   8   8   BNE $03:BA8C      ; Only a repeat visit reaches the load at $03:BA8C.
03:BA6A   8   8   INC $02           ; A single increment is followed by the two in the shared setup.
03:BA6C   8   8   JSR $BB37         ; Group $4A and descriptor $D6A8.
03:BA6F   8   8   JSR $BAA9         ; First request with X=$0050 and Y=$00D0, then shared setup.
03:BA72   8   8   REP #$10          ; Force X16 again after the shared helper restored byte registers.
03:BA74   8  16   LDX #$0020
03:BA77   8  16   LDY #$00D0
03:BA7A   8  16   JSL $01804A       ; Repeat the palette entry with X=$0020 and Y=$00D0.
03:BA7E   8  16   SEP #$20          ; Only the accumulator is set to byte width. X and Y are still words.
03:BA80   8  16   LDA #$26
03:BA82   8  16   STA $11           ; Replace attributes with $26.
03:BA84   8  16   LDA #$5C
03:BA86   8  16   JSL $04B967       ; Install selector $5C with M8/X16.
03:BA8A   8  16   BRA $03:BA91      ; Bypass the queued-work load even if earlier work is pending.
```

### 03:BA8C

Gate repeat visits with byte registers.

```asm
; Source    M   X   Instruction       Interpretation
03:BA8C   8   8   LDA $1F38         ; Read this byte only when already initialized.
03:BA8F   8   8   BNE $03:BA99      ; Branch to the placement tail for every nonzero work count.
```

### 03:BA91

Advance, check transfer and refresh placement.

```asm
; Source    M   X   Instruction       Interpretation
03:BA91   8  16   JSL $04B94A       ; First visit M8/X16, later visits M8/X8. All three long calls retain their instruction lengths.
03:BA95   8  16   JSL $04BCA2       ; In the supplied first visit this adds 22 units of work and sixteen bytes of list records.
03:BA99   8  16   JML $02D636       ; Both paths tail through the same placement call. The caller restores M8/X8.
```

## Sources

- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-shared-00abde.md`
- `docs/parity/native-code/x3/x3-shared-008669.md`
- `docs/parity/native-code/x3/x3-shared-03bb11.md`
- `docs/parity/native-code/x3/x3-shared-03ba9d.md`
- `docs/parity/native-code/x3/x3-service-04bca2.md`
- `docs/parity/native-code/x3/x3-service-7e219d.md`
- `docs/parity/native-code/x3/x3-additional-checkpoints-00.md`
- `tools/parity/test_x3_final_checkpoint.py`
- `XSharp.Tests/X3CapsuleDialogueNativeTaskTests.cs`
- `EnemyExtractor/X3DynamicSpriteTiles.cs`

## Open questions

- Regression. test_x3_final_poses.py reuses the $00:ABDE setup of test_x3_final_checkpoint.py and separately supplies camera bound 264 at $00:ADE2. Stop before the second resource request at $00:B47A. These are CPU call boundaries. The two short cuts do not replay the entire checkpoint. Use the earlier scheduler studies for grant intervals.
- The first setup leaves $1F38=9 and $A4=16. With this list pending the isolated $14 visit sets duration 80 and keeps +$17=$80. The next blocked visit preserves both. Drain through the copied consumer and the next fixed pass leaves duration 79, $1F38=25 and $A4=16. With a pre-drain, the same advance occurs on the first pass. In mode $16 the first visit instead adds 22 units of work even if a synthetic nine were already present. The next blocked visit preserves duration one. The first resumed advance loads duration two and appends 25 units of work.
- In the separate service-pair control, omit the drain between the first two calls, then drain before the third. The observed ($1F38,$A4) pairs for $14 are (42,40), (42,40), (25,16). For $16 with a clear starting list they are (31,32), (65,56), (25,16). These include other callers of the queue. The first two $16 durations both equal one despite the second increase in total work.
- XSharp. X3CapsuleDialogueNativeTaskTests models resource blocking with zero or 64. These fixed gates also hold for a value as low as one. A single busy flag sampled after setup on every visit would miss the first $16 advance. Verify the phase of the consumer relative to the fixed dispatch when comparing managed counters. The probe does not claim a native-frame schedule or a rendered match.
