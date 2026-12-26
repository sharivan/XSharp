# X2 — Neo Sigma window return, health publication and exact fill condition

Entry `$2A:E0DE` at file offset `$1560DE` in the unheadered image. The completed thirteenth pair advances the opening to action six. D addresses $0D18 in the probe, DBR=$06, byte widths. $E0E0 calls a selected short-return worker before tail-jumping to $00:D859. The first step requests pose $11 and message selector $35. The existing $E0FE consumer waits for the window lock to clear before starting pose one and a 60-visit wait. Its expiry writes D as the word at $1F1F. Action eight uses a second call table at $E142, retaining the same submission tail. It requests pose two and eventually a single $2F child with parameter zero. Any nonzero response at $1F60 permits the HP fill. The $2F child note lists the $E174 continuation and the $E19E release.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor at D | +$02 | 1 | Main action six advances to eight. | `2A:E134` |
| Actor at D | +$03 | 1 | Secondary selector, reset on each main transition. | `2A:E0DE`, `2A:E136`, `2A:E152` |
| Actor at D | +$34 | 1 | Post-message countdown, then shared with the fill controller documented in the $2F listing. | `2A:E126` |
| Low WRAM | $1F1F | 2 | Actor word published before HP fill. | `2A:E12D` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `2A:E0E7` | `ED E0` | `2A` | `2A:E0ED` | `2A:E0E0` | Message setup |
| `2A:E0E9` | `FE E0` | `2A` | `2A:E0FE` | `2A:E0E0` | Wait for close |
| `2A:E0EB` | `22 E1` | `2A` | `2A:E122` | `2A:E0E0` | Post-message delay |
| `2A:E0E4` | `59 D8 00` | encoded | `00:D859` | `2A:E0E3` | Submit the actor after its return. |
| `2A:E0F0` | `90 C6 08` | encoded | `08:C690` | `2A:E0EF` | Initialize it before the small-window request. |
| `2A:E123` | `73 C6 08` | encoded | `08:C673` | `2A:E122` | Advance pose one. |
| `2A:E14D` | `90 C6 08` | encoded | `08:C690` | `2A:E14C` | Initialize this pose. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 2A:E0DE

Run a message step and tail-submit

```asm
; Source    M   X   Instruction       Interpretation
2A:E0DE   8   8   LDX $03           ; Read the even step selector.
2A:E0E0   8   8   JSR ($E0E7,X)     ; Call the corresponding near worker.
2A:E0E3   8   8   JML $00D859       ; Submit the actor after its return.
```

### 2A:E0ED

Set the initial talking pose before $E0F3

```asm
; Source    M   X   Instruction       Interpretation
2A:E0ED   8   8   LDA #$11          ; Select pose $11.
2A:E0EF   8   8   JSL $08C690       ; Initialize it before the small-window request.
```

### 2A:E122

Advance the pose before testing delay expiry

```asm
; Source    M   X   Instruction       Interpretation
2A:E122   8   8   JSL $08C673       ; Advance pose one.
2A:E126   8   8   DEC $34           ; Decrement the 60-visit count.
2A:E128   8   8   BNE $2A:E138      ; Continue waiting on nonzero.
2A:E12A   8   8   REP #$20          ; Temporarily widen A for D.
2A:E12C  16   8   TDC               ; Read the owner address.
2A:E12D  16   8   STA $1F1F         ; Store the full word in the shared boss field.
2A:E130  16   8   SEP #$20          ; Resume byte A.
2A:E132   8   8   LDA #$08          ; Choose action eight.
2A:E134   8   8   STA $02           ; Store the action offset.
2A:E136   8   8   STZ $03           ; Enter its first substep.
2A:E138   8   8   RTS               ; Resume at $E0E3.
```

### 2A:E14A

Start the pre-fill animation

```asm
; Source    M   X   Instruction       Interpretation
2A:E14A   8   8   LDA #$02          ; Choose pose two.
2A:E14C   8   8   JSL $08C690       ; Initialize this pose.
2A:E150   8   8   LDA #$02          ; Load the marker wait offset.
2A:E152   8   8   STA $03           ; Store substep two.
2A:E154   8   8   RTS               ; Resume at $E13E.
```

## Sources

- `docs/bosses/X2.md`
- `XSharp.Bosses.X2/Module.cs`
- `XSharp/Engine/Entities/Enemies/Bosses/Sigma/NeoSigma.cs`
- `docs/parity/native-code/x2/x2-additional-checkpoints-05.md`
- `docs/parity/native-code/x2/x2-pool-fa37-2f.md`
- `docs/parity/native-code/x2/x2-pool-fa37-30.md`
- `docs/parity/native-code/x2/x2-shared-02e7b4.md`
- `docs/parity/native-code/x2/x2-service-08c690.md`
- `docs/parity/native-code/x2/x2-service-00d834.md`
- `tools/parity/test_x2_bank29_hologram.py`
- `tools/parity/test_x2_bank2a_neo.py`

## Open questions

- Count visits from the first regular scan of the original stage 05 event. The parent requests the message on 384. The small window actor starts the worker on 475. With Start held for the text worker, $0060 stays two through 558, clears on 559 and $1F3F bit seven remains set through 608. On visit 609 the small scan clears the lock after the parent has checked it. The next parent scan on 610 arms the delay, which expires on 670. No message data or asset is exported. Status and task bytes are replayed from a separate ROM worker after each small-object scan.
- Pose two starts on 671. Its negative marker on 679 admits a $2F request and clears $1F60. The child signals one on 688 before the parent runs. The first 30-count wait ends on 718. Every second visit through 780 increments masked health and sets its high bit. Only the following expiry on 782 sees 32, posts player command $80, sets $1F60=$FF and enters mode two with zeroed action and substep. On 783 the player consumes the command before the first combat decision. The earlier scan order and the extra equality test both affect the observed release.
- Direct controls accept responses 1,2,$FF, leave zero waiting and compare HP after masking with $7F. Raw 32 and $A0 release without any increment. Raw 33 instead increments to $A2. This last input is a boundary probe only. Verify natural text latency, interrupted schedules and capacity during the single request separately. NeoSigma has no matching controller in this engine snapshot. Compare the word at $1F1F and the final high-bit HP write separately from mode two.
