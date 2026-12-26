# X2 — Capsule hologram, three visible visits and one hidden transfer path

Entry `$29:B41F` at file offset `$14B41F` in the unheadered image. The capsule's $29:97BF request creates a $5C world child. On active visits the $29:B416 dispatcher executes the selected action first. D points to that child with DBR=$06 and byte registers. Role zero reaches $29:B41F. A zero +$35 submits the pose before +$34 is decremented. On expiration the inverted low bit indexes durations three and one at $06:DA92. Every path enters $08:C9B8 to process the pending transfer, including a hidden visit. Nonzero role, the linked portrait, bypasses this clock and the transfer call.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor at D | +$02 | 1 | World action changes to two before window allocation. | `29:B45E` |
| Actor at D | +$03 | 1 | First pose latch, reset for the next action. | `29:B447`, `29:B44B`, `29:B460` |
| Actor at D | +$0F | 1 | Negative pose marker after advancement. | `29:B458` |
| Actor at D | +$34 | 1 | Blink countdown consumed after possible submission. | `29:B427`, `29:B435` |
| Actor at D | +$35 | 1 | Zero visible, one hidden in the ordinary two-state cycle. | `29:B41F`, `29:B42B`, `29:B42F` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `29:B424` | `59 D8 00` | encoded | `00:D859` | `29:B423` | Submit the old visible state. |
| `29:B438` | `B8 C9 08` | encoded | `08:C9B8` | `29:B437` | Process pending transfers even when submission was skipped. |
| `29:B450` | `90 C6 08` | encoded | `08:C690` | `29:B44F` | Install the pose without advancing it again. |
| `29:B455` | `73 C6 08` | encoded | `08:C673` | `29:B454` | Advance the current materialization. |
| `29:B465` | `90 C6 08` | encoded | `08:C690` | `29:B464` | Install the pose and fall through to the existing window setup. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:DA92` | `035A92` | `29:B432` | 2 | 1 | 1 | 2 | Two duration bytes selected by the new blink state. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 29:B41F

Read the old visibility bit before advancing the blink clock

```asm
; Source    M   X   Instruction       Interpretation
29:B41F   8   8   LDA $35           ; Read the world-only blink state after the action.
29:B421   8   8   BNE $29:B427      ; Hidden suppresses only display submission.
29:B423   8   8   JSL $00D859       ; Submit the old visible state.
29:B427   8   8   DEC $34           ; Decrement the dwell counter on either path.
29:B429   8   8   BNE $29:B437      ; A nonzero result preserves the current state.
29:B42B   8   8   LDA $35           ; Read the just-consumed state.
29:B42D   8   8   EOR #$01          ; Toggle its low bit.
29:B42F   8   8   STA $35           ; Publish the state for the next visit.
29:B431   8   8   TAX               ; Select the corresponding duration byte.
29:B432   8   8   LDA $DA92,X       ; Read three for visible or one for hidden.
29:B435   8   8   STA $34           ; Reload the counter.
29:B437   8   8   JML $08C9B8       ; Process pending transfers even when submission was skipped.
```

### 29:B447

Begin materialization on the first active visit

```asm
; Source    M   X   Instruction       Interpretation
29:B447   8   8   LDX $03           ; Read the local phase latch.
29:B449   8   8   BNE $29:B454      ; Nonzero enters normal advancement.
29:B44B   8   8   INC $03           ; Mark the pose started.
29:B44D   8   8   LDA #$00          ; Select animation zero.
29:B44F   8   8   JSL $08C690       ; Install the pose without advancing it again.
29:B453   8   8   RTS               ; Return to role selection.
```

### 29:B454

React to the completion marker before the window request

```asm
; Source    M   X   Instruction       Interpretation
29:B454   8   8   JSL $08C673       ; Advance the current materialization.
29:B458   8   8   LDA $0F           ; Test the updated marker.
29:B45A   8   8   BPL $29:B489      ; A nonnegative result reaches the existing short return.
29:B45C   8   8   LDA #$02          ; Select the dialogue action.
29:B45E   8   8   STA $02           ; Commit action two.
29:B460   8   8   STZ $03           ; Clear its phase.
29:B462   8   8   LDA #$01          ; Select pose one.
29:B464   8   8   JSL $08C690       ; Install the pose and fall through to the existing window setup.
```

## Sources

- `docs/parity/native-code/x2/x2-actor-4d.md`
- `docs/parity/native-code/x2/x2-shared-29b571.md`
- `docs/parity/native-code/x2/x2-shared-02e7b4.md`
- `docs/parity/native-code/x2/x2-shared-00ea07.md`
- `docs/parity/native-code/x2/x2-service-08c690.md`
- `docs/parity/native-code/x2/x2-service-08c9b8.md`
- `tools/parity/extract_x2_capsule_hologram.py`
- `tools/parity/native_dialogue_programs.py`
- `XSharp/Engine/Players/X2ArmorCapsuleHologramControl.cs`
- `XSharp/Engine/Players/X3CapsuleDialogueWindowControl.cs`
- `XSharp/Engine/Entities/HUD/X2CapsuleDialogueHUD.cs`
- `XSharp.Tests/X2CapsuleHologramTests.cs`
- `tools/parity/test_x2_bank29_hologram.py`

## Open questions

- Visit one initializes the world child at $0D58. The first pose starts on two. The completion flag on visit 38 selects pose one and calls $02:E7CB from $29:B485. The resulting small $2A in $1838 runs later on the same scan. The world pose transfer has already incremented $1F38 from zero to eight and then sixteen at $08:CA01. Consequently $02:E524 waits. The first font request, palette backup and initialization are on 39, 40 and 41. Half-width first reaches 88 on 129 and the first unchanged pass registers the text task on 130. This holds across stages 1, 6, 7, 8 and 11.
- The stage 01 Start-held trial observes hidden transfer requests on 169 and 297. The portrait still submits on 169. Clearing only $1F38 before the first small scan moves the font request and every subsequent measured transition one visit earlier. The HUD supplies TextRunning to X3CapsuleDialogueWindowControl, leaving ResourceBusy false. The controlled .NET comparison reproduces the measured visit numbers when the opening request carries that busy input.
- The test runs $00:CEE4 through $00:CF3C, isolating the parent and reserving the first small record with nonzero header words. It supplies one consumption boundary between visits. No graphics, actual DMA timing, concurrent window or rendered visibility is inferred. Observe $1F38 at the small window check before assigning this delay to an unrelated scene.
