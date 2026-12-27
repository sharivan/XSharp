# X3 — Unconfirmed completion setup and the separately indexed wait

$00:9E59 (headerless file offset $001E59). The reset caller at $00:9E48 clears progression $1FAF and route $1FB3, selects $D3=$0A and writes $B4 to the counter byte $D6. This eight-byte continuation queues selector 3 then tail-enters the brightness loop with no new return link. No natural predecessor for $9E48 was identified. The countdown itself has a different address and a real pointer at $00:9D88. The two experiments deliberately supply different entry points.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Direct page zero in $8691 | +$10 | 2 | Source cursor from the selected directory word. Byte Y advances 30 before the terminator. | `00:9E5B` |
| Direct page zero in $8691 | +$A5 | 1 | Paired-byte queue length, zero to 52 across this call. | `00:9E5B` |
| Direct page zero in $861F | +$B4 | 1 | Brightness shadow, independent of the literal $B4 loaded into the separate wait counter. | `00:9E5E` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:9E5C` | `91 86` | `00` | `00:8691` | `00:9E5B` | Use the low seven bits of A to index the word directory. |
| `00:9E5F` | `1F 86` | `00` | `00:861F` | `00:9E5E` | Enter the brightness loop. No fall-through to $9E61. |
| `06:8DA0` | `BA 8E` | `06` | `06:8EBA` | `00:9E5B` | Word selected by A=3 at this call, read by $00:8699 and $869E in DBR=$06. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:9E59

Synthetic task entry at $9E48, after its reset and state stores. M8/X8, D zero, DBR=$06.

```asm
; Source    M   X   Instruction       Interpretation
00:9E59   8   8   LDA #$03          ; Select index 3 with bit seven clear. Sets neither N nor Z and preserves C.
00:9E5B   8   8   JSR $8691         ; Queue two records using real data, keeping their contents out of this review. The helper clobbers A, X, Y and flags.
00:9E5E   8   8   JMP $861F         ; Jump with the old stack. The helper sets X=2 and Y=1. The tested brightness rises from zero to 15. At the destination RTS, M8/X8, D and DBR are preserved and the final CMP leaves C=Z=1.
```

## Sources

- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-shared-00a52b.md`
- `docs/parity/native-code/x3/x3-shared-03807d.md`
- `docs/parity/native-code/x3/x3-shared-008669.md`
- `docs/parity/native-code/x3/x3-shared-008641.md`
- `docs/parity/native-code/x3/x3-additional-checkpoints-00.md`
- `docs/parity/native-code/x3/x3-stage-route.md`
- `XSharp/Engine/Games/GameManager.cs`

## Open questions

- Regression. test_x3_completion_delay.py registers the reset caller as an artificial task. The queue and first brightness write run on grant 4. The last write occurs on 32. The test stops before the RTS on 34, without supplying an invented caller or executing the countdown. The preceding byte at $9E47 is RTS. No local literal word or relative branch encoding targets $9E48 or $9E59 in this bank. This limited negative result leaves indirect arrivals open.
- A second experiment registers $9987 with $D0..D3=02/04/0A/0A, starting brightness 15 and a supplied $D6. The actual completion dispatcher selects $9E61. DEC precedes the comparison, so zero lasts 256 visits. Seeds 1, 180 and 0 reach the $885C script reset on grants 32, 211 and 287 respectively. $9E68 jumps there with the main return pending. The two progression bytes stay unchanged. These are CPU task grants, without physical display timing.
- CampaignGameManager.CompleteStage records completion by level ID. The synthetic $9E48 run gives no basis to add a 180-visit delay to ordinary completions. Establish a producer of this selector in completion mode before attributing any engine discrepancy. Applicability to X1 and X2 is unverified.
