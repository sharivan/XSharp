# X3 — One pending background anchor between primary and secondary scroll

$00:DD27 (headerless file offset $005D27). The victory worker can tail-call $00:E480 (file $006480) to save the old secondary coordinates and replace a single pending pointer with D. $00:DA10 consumes it after primary follow and before the separate background dispatcher. A nonzero $1F2B postpones the entire camera sequence. A nonzero $1F3A only blocks this producer. The two services are byte-identical to X2 USA $00:E26D and $00:D228 respectively. The caller and state gates still need separate treatment. Normal DBR=$06, binary M8/X8.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $1F72 | 1 | Worker completion gate for this producer. | `3F:E393`, `3F:E396` |
| Low WRAM | $1EAA | 1 | Secondary +$12. Steers the worker to the pending-anchor route and suppresses normal sample capture. | `3F:E398`, `3F:E39B`, `00:E0CE`, `00:E0D0` |
| Low WRAM | $1F3A | 1 | Submission gate only. An existing pending word can still be consumed. | `00:E483`, `00:E486` |
| Low WRAM | $1F2B | 1 | Frame pass gate, independent of the submission gate. | `00:DA08`, `00:DA0B` |
| Low WRAM | $1F42 | 2 | Pending D. Each accepted producer replaces the word. Zero means no pending record. | `00:E497`, `00:DD29`, `00:DD2C`, `00:DD49` |
| Low WRAM | $1EBA | 4 | Old secondary X and Y saved on successful submission. | `00:E48D`, `00:E493`, `00:E0D4`, `00:E0D8` |
| Low WRAM | $1E9D | 2 | Result X before mode processing. | `00:E48A`, `00:DD38` |
| Low WRAM | $1EA0 | 2 | Result Y before mode processing. | `00:E490`, `00:DD46` |
| Submitted record | +$05 | 2 | Integer X read at consumption time. | `00:DD35` |
| Submitted record | +$08 | 2 | Integer Y read at consumption time. | `00:DD43` |
| Submitted record | +$12 | 4 | Two reference words added to current primary X and Y before subtraction. | `00:DD2E`, `00:DD31`, `00:DD3B`, `00:DD3F` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `3F:E39E` | `80 E4 00` | encoded | `00:E480` | `3F:E39D` | Pending reference. |
| `3F:E3A2` | `36 D6 02` | encoded | `02:D636` | `3F:E3A1` | Ordinary submission. |
| `00:DA0E` | `C6 DF` | `00` | `00:DFC6` | `00:DA0D` | Primary. |
| `00:DA11` | `27 DD` | `00` | `00:DD27` | `00:DA10` | Consume. |
| `00:DA14` | `C6 E0` | `00` | `00:E0C6` | `00:DA13` | Secondary. |
| `00:E0E4` | `89 B8` | `00` | `00:B889` | `00:E0E3` | Optional strips. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 3F:E393

Existing victory worker presentation choice.

```asm
; Source    M   X   Instruction       Interpretation
3F:E393   8   8   LDA $1F72
3F:E396   8   8   BNE $3F:E3A5      ; A nonzero completion byte bypasses both presentation paths.
3F:E398   8   8   LDA $1EAA
3F:E39B   8   8   BEQ $3F:E3A1      ; Zero at $1EAA selects the ordinary path.
3F:E39D   8   8   JML $00E480       ; Forward the live worker direct page to the long submission entry.
```

### 3F:E3A1

Ordinary presentation.

```asm
; Source    M   X   Instruction       Interpretation
3F:E3A1   8   8   JML $02D636       ; Enter the existing display submission path instead.
```

### 3F:E3A5

Finished worker.

```asm
; Source    M   X   Instruction       Interpretation
3F:E3A5   8   8   RTL               ; No new anchor or display request.
```

### 00:E480

Submit at most one live reference.

```asm
; Source    M   X   Instruction       Interpretation
00:E480   8   8   PHP
00:E481   8   8   SEP #$30          ; Force byte registers. PLP later restores widths but cannot recover high index bytes discarded here.
00:E483   8   8   LDA $1F3A
00:E486   8   8   BNE $00:E49C      ; A nonzero gate returns without changing any pending pointer or backup coordinates.
00:E488   8   8   REP #$20
00:E48A  16   8   LDA $1E9D
00:E48D  16   8   STA $1EBA         ; Save secondary X and Y before any later camera changes.
00:E490  16   8   LDA $1EA0
00:E493  16   8   STA $1EBC
00:E496  16   8   TDC               ; Capture D itself, without copying the actor fields.
00:E497  16   8   STA $1F42         ; Overwrite the prior pointer. Submitting D zero would leave the empty sentinel.
00:E49A  16   8   SEP #$20
00:E49C   8   8   PLP               ; Restore entry status even when the submission was blocked.
```

### 00:E49D

Long return.

```asm
; Source    M   X   Instruction       Interpretation
00:E49D   8   8   RTL               ; On acceptance B:A=D. On rejection the low byte holds $1F3A. D and DBR unchanged.
```

### 00:DA08

Existing ordinary update order.

```asm
; Source    M   X   Instruction       Interpretation
00:DA08   8   8   LDX $1F2B
00:DA0B   8   8   BNE $00:DA16      ; Skip all three calls when $1F2B is nonzero. Pending state survives that skip.
00:DA0D   8   8   JSR $DFC6         ; Follow and constrain primary scroll first.
00:DA10   8   8   JSR $DD27         ; Resolve the pending pointer using the updated primary scroll.
00:DA13   8   8   JSR $E0C6         ; Secondary dispatch still runs and can override the computed coordinates.
```

### 00:DD27

Consume once using current actor fields.

```asm
; Source    M   X   Instruction       Interpretation
00:DD27   8   8   REP #$31          ; Use 16-bit A/X/Y and clear carry for the first addition.
00:DD29  16  16   LDX $1F42
00:DD2C  16  16   BEQ $00:DD4C      ; No pointer. Leave A, both secondary coordinates and the pending word untouched.
00:DD2E  16  16   LDA $0012,X       ; Reference X at +$12. X is a near low-WRAM address.
00:DD31  16  16   ADC $1E5D
00:DD34  16  16   SEC
00:DD35  16  16   SBC $0005,X       ; Subtract actor X from the wrapped sum with primary X.
00:DD38  16  16   STA $1E9D         ; Store without clamping or testing actor activity.
00:DD3B  16  16   LDA $0014,X
00:DD3E  16  16   CLC               ; Discard the horizontal subtraction carry before the vertical sum.
00:DD3F  16  16   ADC $1E60
00:DD42  16  16   SEC
00:DD43  16  16   SBC $0008,X       ; Reference Y plus primary Y minus actor Y.
00:DD46  16  16   STA $1EA0
00:DD49  16  16   STZ $1F42         ; Clear both pointer bytes after both outputs are committed.
00:DD4C  16  16   SEP #$30          ; Always exit with M8/X8. On the empty path X=0, Z set, N/C clear, V unchanged.
00:DD4E   8   8   RTS               ; After consumption B:A holds the Y result, X the low pointer byte and N/Z/C/V describe the final word subtraction. D and DBR are unchanged.
```

### 00:E0CE

Existing secondary handoff.

```asm
; Source    M   X   Instruction       Interpretation
00:E0CE  16   8   LDX $12
00:E0D0  16   8   BNE $00:E0DA      ; Nonzero $1EAA prevents the normal snapshot from replacing the one captured at submission.
00:E0D2  16   8   LDA $05
00:E0D4  16   8   STA $22
00:E0D6  16   8   LDA $08
00:E0D8  16   8   STA $24
00:E0DA  16   8   LDX $01
00:E0DC  16   8   JSR ($E0F3,X)     ; Use the selected background mode. Offset $0C returns without positioning.
00:E0DF  16   8   LDX $00
00:E0E1  16   8   BEQ $00:E0E6
00:E0E3  16   8   JSR $B889         ; Optional motion-based queue updates precede publication.
00:E0E6  16   8   LDA $05
00:E0E8  16   8   STA $00B9
00:E0EB  16   8   LDA $08
00:E0ED  16   8   STA $00BB         ; The result now resides at $00B9/$00BB.
```

## Sources

- `docs/parity/native-code/x3/x3-actor-meta-capsule.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-boss-victory.md`
- `docs/parity/native-code/x3/x3-camera-scroll.md`
- `docs/parity/native-code/x3/x3-shared-00b87b.md`
- `docs/parity/native-code/x2/x2-actor-1c.md`
- `XSharp/Engine/Entities/Logical/BackgroundFollow.cs`
- `XSharp.Enemies.X2/Enemies/Functional/GreenhousePlatform.cs`

## Open questions

- Regression. Compare all 30 producer and 40 consumer bytes against X2. Replace a pending record, reject another without erasing the old one and skip a frame with $1F2B. Supply coordinates only after acceptance. Verify the hold-mode publication of $FFF8 and $0006, the preserved backup and the empty repeat.
- BackgroundFollow.ApplyCameraAnchor adds an offset after rounding the camera down, and rejects rising or interrupted states. GreenhousePlatform uses this operation for X2. The X3 path accepts a deferred live record with wrapped words. Verify the victory worker’s exact reference fields, last-writer precedence and later mode changes in XSharp before claiming matching behavior.
- The focused test supplies a synthetic record and passive mode. It does not establish which victory sequences elect this path or the lifetime of a deferred pointer across scene changes.
