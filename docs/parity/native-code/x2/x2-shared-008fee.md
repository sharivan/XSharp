# X2 — Playback pause sign branch and post-restoration ramp

Entry `$00:8FEE` at file offset `$000FEE` in the unheadered image. The admitted phase-four path tests the full $1F37 byte at $00:8F9A. BNE preserves N from the load, so $8FEE only tests the sign of a known nonzero value. Positive enters $C0B0 via $9012. Negative restores the count and pointer snapshot, conditionally runs cleanup when bit six is set, then calls display preparation. The continuation at $00:9003 (file $001003) clears the pause byte and copies D+$D6 to $09D1 before a custom rising ramp. The caller uses D=0, DBR=$06 and M8/X8 in binary mode. On the negative route the $85FD service returns directly to the caller with X=1, Y=2 and Z=1 from the final comparison.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $1F37 | 1 | Zero permits gameplay. Positive invokes pause processing. Negative requests restoration. | `00:8F9A`, `00:8F9D`, `00:8FEE`, `00:9003` |
| D | $D6 | 1 | Low byte of scene scratch used after snapshot restoration. | `00:9006` |
| Low WRAM | $09D1 | 1 | Byte restored from scratch immediately before the brightness ramp. | `00:9008` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:9010` | `FD 85` | `00` | `00:85FD` | `00:900F` | Tail-call the rising service and return through it. |
| `00:9013` | `B0 C0` | `00` | `00:C0B0` | `00:9012` | Tail-call the pause dispatcher with the state byte still live. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:8F9A

Existing caller, included for the live sign flag.

```asm
; Source    M   X   Instruction       Interpretation
00:8F9A   8   8   LDA $1F37         ; Load sets N and Z from the control byte.
00:8F9D   8   8   BNE $00:8FEE      ; Zero stays on the ordinary gameplay route. Nonzero branches without changing flags.
```

### 00:8FEE

Positive versus negative pause control.

```asm
; Source    M   X   Instruction       Interpretation
00:8FEE   8   8   BPL $00:9012      ; BPL consumes N from $8F9A. The negative continuation at $8FF0 is reviewed with the snapshot loader.
```

### 00:9003

After the final display call at $9000.

```asm
; Source    M   X   Instruction       Interpretation
00:9003   8   8   STZ $1F37         ; Clear the whole pause byte.
00:9006   8   8   LDA $D6           ; Load only the low scratch byte.
00:9008   8   8   STA $09D1         ; Restore one byte. The adjacent field stays intact.
```

### 00:900B

Existing custom ramp entry, repeated to pin its arguments.

```asm
; Source    M   X   Instruction       Interpretation
00:900B   8   8   LDX #$01          ; One scheduler count per change.
00:900D   8   8   LDY #$02          ; Two brightness levels per change.
00:900F   8   8   JMP $85FD         ; Tail-call the rising service and return through it.
```

### 00:9012

Positive route.

```asm
; Source    M   X   Instruction       Interpretation
00:9012   8   8   JMP $C0B0         ; Tail-call the pause dispatcher with the state byte still live.
```

## Sources

- `docs/parity/native-code/x2/x2-shared-008fdb.md`
- `docs/parity/native-code/x2/x2-shared-0087fc.md`
- `docs/parity/native-code/x2/x2-proximity.md`
- `docs/parity/native-code/x2/x2-checkpoint-loader.md`
- `docs/parity/native-code/x2/x2-service-7e2686.md`
- `docs/parity/native-code/x2/x2-service-00d834.md`
- `docs/parity/native-code/x2/x2-pause-open.md`
- `docs/parity/native-code/x2/x2-pause-return.md`
- `docs/parity/native-code/x2/x2-shared-0085f7.md`
- `XSharpShared/Engine/Menus/NativePauseMenuClock.cs`
- `XSharpShared/Engine/Menus/X2PauseMenuController.cs`
- `tools/parity/test_x2_bank00_playback.py`

## Open questions

- Regression enters through the real indexed playback handler with four positive and four negative controls. Positive $40 follows the pause controller. Negative $C0 and $FF select the cleanup call. The negative probe runs both native block moves, intercepts cleanup, display preparation and waits, then checks the low-byte restore and all brightness steps. Starting at zero requests eight waits at levels 2,4,6,8,10,12,14,15. Starting at $80 requests seven, starting at three because CMP left carry set.
- NativePauseMenuTiming.X2 places the ordinary closing ramp at frame 42 and gameplay at frame 51. NativePauseMenuClock uses an even progression capped by scene brightness. The zero-start ramp agrees at brightness 15. The $80 fixture and the full-byte control sign require independent observation before assuming the ordinary clock covers the demo route.
- No input sample or menu action is synthesized inside $C0B0. X2PauseMenuController handles mapped equipment choices, separately from the playback gate. Confirm entry brightness, the actual $D6 source and interrupt publication on a live return.
