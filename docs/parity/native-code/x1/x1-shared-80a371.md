# X1 — Delayed follower, five pose scripts and the post-submission X copy

X1 USA v1.0, $80:A371 at headerless file offset $002371. The fourth modal record at $0EA8 sets up and waits for 255 decrements. Four successive timed intervals each advance the current pose, then submit. At their boundaries the next selector is installed before submission. A final negative marker selects phase $0E on uninterrupted visit 738 and still submits once. Every visit, including the idle handler, overwrites integer X from $0E6D after the local call. The view test can therefore see a different X than the output pass.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| D = $0EA8 | +$01 | 1 | Phase byte. Idle $0E still copies integer X. | `80:A375`, `80:A396`, `80:A3C5`, `80:A43A` |
| D = $0EA8 | +$05 | 2 | Integer X used for gate before the copy and output afterward. | `80:A3B8`, `80:A37F`, `80:A43C` |
| D = $0EA8 | +$08 | 2 | Integer Y fixed at 208. | `80:A3B3` |
| D = $0EA8 | +$0F | 1 | High marker bit terminates only phase $0C. | `80:A434`, `80:A436` |
| D = $0EA8 | +$12 | 1 | Queue displacement zero. | `80:A39C`, `82:8117` |
| D = $0EA8 | +$16 | 1 | Pose group $AD. | `80:A3A2`, `80:A3A6` |
| D = $0EA8 | +$1F | 1 | Byte countdown 255, 127, 127, 90, 90. It is never decremented in the marker phase. | `80:A3AC`, `80:A3BB`, `80:A3C1`, `80:A3D2`, `80:A3ED`, `80:A408`, `80:A41D` |
| Low WRAM | $0E6D | 2 | Integer X at moving record +$05, read after the follower's own local action. | `80:A37C` |
| Low WRAM | $0960 | 64 | First standard actor list, up to 32 pointers. Count at $E8. | `82:810B`, `82:8117`, `80:D619` |
| Group $AD | $AF:E8F3 | 21 | Selector five has seven three-byte rows of duration eight. First six markers zero. Row seven at $AF:E905 is marked $80. | `80:A423`, `80:A430`, `80:A434` |
| Group $AD at $AF:E88C | +$0002 | 2 | Selector $01. Add the word to the group base for $AF:E8C7. Initial duration 8, marker $00 and image $01. | `80:A3A6` |
| Group $AD at $AF:E88C | +$0004 | 2 | Selector $02. Add the word to the group base for $AF:E8D2. Initial duration 8, marker $00 and image $04. | `80:A3D6` |
| Group $AD at $AF:E88C | +$0006 | 2 | Selector $03. Add the word to the group base for $AF:E8DD. Initial duration 8, marker $00 and image $07. | `80:A3F1` |
| Group $AD at $AF:E88C | +$0008 | 2 | Selector $04. Add the word to the group base for $AF:E8E8. Initial duration 8, marker $00 and image $0A. | `80:A40C` |
| Group $AD at $AF:E88C | +$000A | 2 | Selector $05. Add the word to the group base for $AF:E8F3. Initial duration 8, marker $00 and image $0D. | `80:A423` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:A058` | `71 A3` | `80` | `80:A371` | `80:A057` | Call the companion. |
| `80:A384` | `94 A3` | `80` | `80:A394` | `80:A377` | Offset $00. Setup. |
| `80:A386` | `BB A3` | `80` | `80:A3BB` | `80:A377` | Offset $02. Delay. |
| `80:A388` | `C8 A3` | `80` | `80:A3C8` | `80:A377` | Offset $04. Selector one. |
| `80:A38A` | `E3 A3` | `80` | `80:A3E3` | `80:A377` | Offset $06. Selector two. |
| `80:A38C` | `FE A3` | `80` | `80:A3FE` | `80:A377` | Offset $08. Selector three. |
| `80:A38E` | `19 A4` | `80` | `80:A419` | `80:A377` | Offset $0A. Selector four. |
| `80:A390` | `30 A4` | `80` | `80:A430` | `80:A377` | Offset $0C. Selector five. |
| `80:A392` | `40 A4` | `80` | `80:A440` | `80:A377` | Offset $0E. Idle. |
| `80:A3A7` | `07 8F 84` | encoded | `84:8F07` | `80:A3A6` | Install selector 1. |
| `80:A3C9` | `EA 8E 84` | encoded | `84:8EEA` | `80:A3C8` | Tick selector 1. |
| `80:A3DF` | `B4 80 82` | encoded | `82:80B4` | `80:A3DE` | Standard gate and pointer insertion. |
| `80:A3D7` | `07 8F 84` | encoded | `84:8F07` | `80:A3D6` | Install selector 2. |
| `80:A3E4` | `EA 8E 84` | encoded | `84:8EEA` | `80:A3E3` | Tick selector 2. |
| `80:A3FA` | `B4 80 82` | encoded | `82:80B4` | `80:A3F9` | Standard gate and pointer insertion. |
| `80:A3F2` | `07 8F 84` | encoded | `84:8F07` | `80:A3F1` | Install selector 3. |
| `80:A3FF` | `EA 8E 84` | encoded | `84:8EEA` | `80:A3FE` | Tick selector 3. |
| `80:A415` | `B4 80 82` | encoded | `82:80B4` | `80:A414` | Standard gate and pointer insertion. |
| `80:A40D` | `07 8F 84` | encoded | `84:8F07` | `80:A40C` | Install selector 4. |
| `80:A41A` | `EA 8E 84` | encoded | `84:8EEA` | `80:A419` | Tick selector 4. |
| `80:A42C` | `B4 80 82` | encoded | `82:80B4` | `80:A42B` | Standard gate and pointer insertion. |
| `80:A424` | `07 8F 84` | encoded | `84:8F07` | `80:A423` | Install selector 5. |
| `80:A431` | `EA 8E 84` | encoded | `84:8EEA` | `80:A430` | Tick selector 5. |
| `80:A43D` | `B4 80 82` | encoded | `82:80B4` | `80:A43C` | Standard gate and pointer insertion. |
| `AF:A207` | `8C E8 AF` | encoded | `AF:E88C` | `80:A3A6` | Group $AD. Each selector addresses a relative word from this base. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:A057

One of the five short calls in x1-shared-80891b. The outer dispatcher and its companions are in program bank $80.

```asm
; Source    M   X   Instruction       Interpretation
80:A057   8   8   JSR $A371         ; Update after the $0E68 movement and $1928 pool scan.
```

### 80:A371

M8/X8 entry with DBR $86. Replace D on every visit.

```asm
; Source    M   X   Instruction       Interpretation
80:A371   8   8   PEA $0EA8
80:A374   8   8   PLD               ; D = $0EA8.
80:A375   8   8   LDX $01           ; Read phase from $0EA9.
80:A377   8   8   JSR ($A384,X)     ; Call an even-indexed local handler. Initial setup returns M16, the remaining phases M8.
80:A37A   8   8   REP #$20          ; Normalize the accumulator to word width after every local return.
```

### 80:A37C

Unconditional copy after the local handler.

```asm
; Source    M   X   Instruction       Interpretation
80:A37C  16   8   LDA $0E6D         ; Read the moving record's updated integer X. N/Z describe this word on return.
80:A37F  16   8   STA $05           ; Overwrite integer X only. The fraction and vertical position remain local.
80:A381  16   8   SEP #$20          ; Return M8/X8, B:A = copied word, D = $0EA8. No single C/V result across handlers.
80:A383   8   8   RTS
```

### 80:A394

Offset zero initializes without advancing or submitting.

```asm
; Source    M   X   Instruction       Interpretation
80:A394   8   8   LDA #$02
80:A396   8   8   STA $01           ; Select delay.
80:A398   8   8   LDA #$29
80:A39A   8   8   STA $11           ; Display attributes $29.
80:A39C   8   8   STZ $12           ; Zero selects queue $0960, count $E8.
80:A39E   8   8   STZ $18
80:A3A0   8   8   LDA #$AD
80:A3A2   8   8   STA $16           ; Group $AD.
80:A3A4   8   8   LDA #$01
80:A3A6   8   8   JSL $848F07       ; Selector one.
80:A3AA   8   8   LDA #$FF
80:A3AC   8   8   STA $1F           ; 255 visits before the timed phases.
80:A3AE   8   8   REP #$20
80:A3B0  16   8   LDA #$00D0
80:A3B3  16   8   STA $08           ; Integer Y fixed at 208.
80:A3B5  16   8   LDA #$0060
80:A3B8  16   8   STA $05           ; The apparent X of 96 is overwritten immediately at $80:A37F.
80:A3BA  16   8   RTS               ; Return to the wrapper with M16.
```

### 80:A3BB

Offset two. No pose ticks and no submissions.

```asm
; Source    M   X   Instruction       Interpretation
80:A3BB   8   8   DEC $1F           ; First decrement on visit two.
80:A3BD   8   8   BNE $80:A3C7
80:A3BF   8   8   LDA #$7F
80:A3C1   8   8   STA $1F           ; At zero load 127.
80:A3C3   8   8   LDA #$04
80:A3C5   8   8   STA $01           ; Select phase four on visit 256. The first submission is on visit 257.
80:A3C7   8   8   RTS
```

### 80:A3C8

Offset 4. Spend 127 visits on selector 1.

```asm
; Source    M   X   Instruction       Interpretation
80:A3C8   8   8   JSL $848EEA       ; Advance the pose even if its own marker is negative.
80:A3CC   8   8   DEC $1F           ; The phase count is independent of the pose duration.
80:A3CE   8   8   BNE $80:A3DE
80:A3D0   8   8   LDA #$7F
80:A3D2   8   8   STA $1F           ; Next timed interval 127.
80:A3D4   8   8   LDA #$02
80:A3D6   8   8   JSL $848F07       ; On visit 383 install selector 2 before the queue test.
80:A3DA   8   8   LDA #$06
80:A3DC   8   8   STA $01           ; New offset 6.
80:A3DE   8   8   JSL $8280B4       ; Attempt submission using the previous copied X.
80:A3E2   8   8   RTS
```

### 80:A3E3

Offset 6. Spend 127 visits on selector 2.

```asm
; Source    M   X   Instruction       Interpretation
80:A3E3   8   8   JSL $848EEA       ; Advance the pose even if its own marker is negative.
80:A3E7   8   8   DEC $1F           ; The phase count is independent of the pose duration.
80:A3E9   8   8   BNE $80:A3F9
80:A3EB   8   8   LDA #$5A
80:A3ED   8   8   STA $1F           ; Next timed interval 90.
80:A3EF   8   8   LDA #$03
80:A3F1   8   8   JSL $848F07       ; On visit 510 install selector 3 before the queue test.
80:A3F5   8   8   LDA #$08
80:A3F7   8   8   STA $01           ; New offset 8.
80:A3F9   8   8   JSL $8280B4       ; Attempt submission using the previous copied X.
80:A3FD   8   8   RTS
```

### 80:A3FE

Offset 8. Spend 90 visits on selector 3.

```asm
; Source    M   X   Instruction       Interpretation
80:A3FE   8   8   JSL $848EEA       ; Advance the pose even if its own marker is negative.
80:A402   8   8   DEC $1F           ; The phase count is independent of the pose duration.
80:A404   8   8   BNE $80:A414
80:A406   8   8   LDA #$5A
80:A408   8   8   STA $1F           ; Next timed interval 90.
80:A40A   8   8   LDA #$04
80:A40C   8   8   JSL $848F07       ; On visit 600 install selector 4 before the queue test.
80:A410   8   8   LDA #$0A
80:A412   8   8   STA $01           ; New offset 10.
80:A414   8   8   JSL $8280B4       ; Attempt submission using the previous copied X.
80:A418   8   8   RTS
```

### 80:A419

Offset $0A. Selector four runs for 90 visits.

```asm
; Source    M   X   Instruction       Interpretation
80:A419   8   8   JSL $848EEA       ; Advance before spending the count.
80:A41D   8   8   DEC $1F
80:A41F   8   8   BNE $80:A42B
80:A421   8   8   LDA #$05
80:A423   8   8   JSL $848F07       ; On visit 690 install selector five. The timer remains zero.
80:A427   8   8   LDA #$0C
80:A429   8   8   STA $01           ; Now use the frame marker.
80:A42B   8   8   JSL $8280B4       ; Submit including on the phase change.
80:A42F   8   8   RTS
```

### 80:A430

Offsets $0C and $0E. The latter enters at the RTS.

```asm
; Source    M   X   Instruction       Interpretation
80:A430   8   8   JSL $848EEA       ; Advance selector five once.
80:A434   8   8   LDA $0F
80:A436   8   8   BPL $80:A43C      ; Nonnegative marker continues this phase.
80:A438   8   8   LDA #$0E
80:A43A   8   8   STA $01           ; After 48 ticks the seventh row starts on visit 738. Its marker sets phase $0E.
80:A43C   8   8   JSL $8280B4       ; Submit on this final visit too.
80:A440   8   8   RTS               ; Subsequent offset $0E calls skip submission and still return to the X copy.
```

### 82:810B

Pointer insertion from x1-service-8280b4.

```asm
; Source    M   X   Instruction       Interpretation
82:810B   8   8   LDA $00E8
82:810E   8   8   CMP #$20
82:8110   8   8   BCS $82:811F      ; Full list leaves the actor view byte set.
82:8112   8   8   ASL A
82:8113   8   8   TAX
82:8114   8   8   REP #$20
82:8116  16   8   TDC               ; D supplies the actor address.
82:8117  16   8   STA $0960,X       ; Only a pointer is stored, so the wrapper's later X change is visible.
82:811A  16   8   SEP #$20
82:811C   8   8   INC $00E8
82:811F   8   8   RTL
```

### 80:D613

Display consumer under D zero, X16.

```asm
; Source    M   X   Instruction       Interpretation
80:D613   8  16   CMP $E8
80:D615   8  16   BCS $80:D623
80:D617   8  16   ASL A
80:D618   8  16   TAY
80:D619   8  16   LDX $0960,Y       ; Reload the queued address.
80:D61C   8  16   JSR $D6BD         ; The output routine uses the live X word at $80:D6E3.
80:D61F   8  16   INC $0E
80:D621   8  16   BRA $80:D60E
```

## Sources

- `docs/parity/native-code/x1/x1-shared-80891b.md`
- `docs/parity/native-code/x1/x1-actor-3e.md`
- `docs/parity/native-code/x1/x1-service-848fca.md`
- `docs/parity/native-code/x1/x1-service-8280b4.md`
- `XSharp/Engine/Entities/Sprite.cs`
- `XSharp/Engine/X1TransferTiming.cs`
- `XSharp/Engine/Entities/Effects/X1SmallExplosionEffect.cs`
- `tools/parity/test_x1_scene_services.py`

## Open questions

- Regression case. Track all phase boundaries through visit 739, clearing the pointer count after each pass. There are 482 submission attempts from visit 257 through 738 inclusive. Then place old X just inside the gate and new X just outside, and reverse them. Only the old X decides this visit's admission.
- Sprite.InX1Viewport reads the current origin. X1SmallExplosionEffect checks visibility in its own post-camera update. Neither policy by itself represents a pre-copy admission followed by a later live-coordinate read. Verify the motion, admission and rendering order separately before reusing a managed visibility helper.
- The synthetic crossing demonstrates an ordering distinction. No out-of-range crossing was observed in the ordinary centered setup. The first and last visible items still depend on the camera, queue capacity and output clipping. Other games' timing remains unverified.
