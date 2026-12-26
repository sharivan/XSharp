# X2 — Immediate staging list continuation and repeated source offsets

The X2 boot scheduler review covers entry $00:AFB6 through the busy test at $00:AFDC. At $00:AFDE, file $002FDE, the worker has cleared both bytes of $F5. D is zero, DBR is $06, decimal mode is clear and M16/X8 are active. Y is one past the resource ID and X is the unpublished queue position. After resolving the worker output, each transfer pair in the direct path reloads the same source. The loop at $B032 jumps to the clear at $AFF3. Compare the deferred task at $00:B058. The X3 direct loop makes the same choice at $00:B4F6. The X1 direct branch at $80:B37D bypasses the clear.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Direct page zero | $0098 | 1 | Byte identifier used by the staging worker. | `00:AFE1` |
| WRAM bank $7F | $8000 + 2*ID | 2 | Starting displacement returned by the worker. | `00:AFE8` |
| Direct page zero | $0006 | 2 | Worker-provided source base for one resource. | `00:AFEC`, `00:B00E` |
| Direct page zero | $0002 | 2 | Count since last clear. The direct loop clears it for every pair. | `00:AFF3`, `00:B011`, `00:B01B` |
| Direct page zero | $0004 | 2 | Packed VRAM address with bit 15 marking the last transfer for the current resource. | `00:B002`, `00:B030` |
| Direct page zero | $0008 | 2 | Byte count in this transfer. | `00:AFFC`, `00:B019` |
| Direct page zero | $0010 | 2 | Near list pointer under DBR $06. | `00:AFF5`, `00:AFFE` |
| Low WRAM | $0500 + X | 8 | Mode, destination word, length word and source offset plus bank. | `00:AFF9`, `00:B007`, `00:B013`, `00:B021`, `00:B026` |
| Low WRAM | $00A4 | 1 | Only updated when the list ends. | `00:B038` |
| Direct page zero | $00F9 | 2 | Staging cursor replaced by the worker start. | `00:AFEE` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `06:F86D` | `67 F9` | `06` | `06:F967` | `00:AFF5` | Near pointer for byte selector $3C, consumed through $10. $00:AFBA loads it. |
| `06:F8A7` | `DF F9` | `06` | `06:F9DF` | `00:AFF5` | Selector $76 has the same two-source distinction. |
| `00:AFE9` | `00 80 7F` | encoded | `7F:8000` | `00:AFE8` | Worker output displacement table indexed by twice the resource byte. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:AFDE

Look up the completed staging request.

```asm
; Source    M   X   Instruction       Interpretation
00:AFDE  16   8   PHX               ; Save the private queue cursor as one byte across the lookup.
00:AFDF  16   8   REP #$10          ; Set X16 and Y16. A already holds words.
00:AFE1  16  16   LDA $98           ; Read the requested resource and an adjacent scratch byte.
00:AFE3  16  16   AND #$00FF        ; Discard the neighboring byte.
00:AFE6  16  16   ASL A             ; Convert the byte identifier to a word displacement.
00:AFE7  16  16   TAX               ; Use a full index for the upper half of the publication table.
00:AFE8  16  16   LDA $7F8000,X     ; Read the staging start from $7F:8000 + 2*ID, after the busy word has cleared.
00:AFEC  16  16   STA $06           ; Save the source base at direct word $06.
00:AFEE  16  16   STA $F9           ; Replace the end at $F9 by the start. The task at $B058 omits this store.
00:AFF0  16  16   SEP #$10          ; Narrow both index registers. The list cursor in Y was already in the byte domain.
00:AFF2  16   8   PLX               ; Restore the old queue position.
```

### 00:AFF3

Build the queue header and test the unmasked destination sign.

```asm
; Source    M   X   Instruction       Interpretation
00:AFF3  16   8   STZ $02           ; Clear the displacement on every pair, including a continuation after a positive destination.
00:AFF5  16   8   LDA ($10),Y       ; Read the size at the current list offset in Y.
00:AFF7  16   8   INY               ; Step past the low byte.
00:AFF8  16   8   INY               ; Y now indexes the destination word.
00:AFF9  16   8   STA $0503,X       ; Write the transfer byte count into the private queue entry.
00:AFFC  16   8   STA $08           ; Keep the same count for the displacement calculation.
00:AFFE  16   8   LDA ($10),Y       ; Fetch the packed destination with the final-pair bit still present.
00:B000  16   8   INY               ; Advance Y by one.
00:B001  16   8   INY               ; Y now points to another pair or the next resource byte.
00:B002  16   8   STA $04           ; Retain all 16 bits for the loop decision.
00:B004  16   8   AND #$7FFF        ; Remove the final flag from the actual VRAM word.
00:B007  16   8   STA $0501,X       ; Store the destination at record +1.
00:B00A  16   8   LDA #$0000        ; Begin building the source offset.
00:B00D  16   8   CLC               ; No input carry.
00:B00E  16   8   ADC $06           ; Use the word published by the worker.
00:B010  16   8   CLC               ; Do not add the previous carry a second time.
00:B011  16   8   ADC $02           ; Add the displacement, reset at $AFF3 even on a second pair.
00:B013  16   8   STA $0505,X       ; Commit the offset at record +5. The bank is fixed.
00:B016  16   8   LDA $02           ; Reload the accumulated displacement.
00:B018  16   8   CLC               ; Clear carry before counting bytes.
00:B019  16   8   ADC $08           ; Advance by the transfer size.
00:B01B  16   8   STA $02           ; The subsequent branch either restarts at STZ or ends this resource.
00:B01D  16   8   SEP #$20          ; M8 for single-byte header fields.
00:B01F   8   8   LDA #$7F          ; Use the WRAM staging bank.
00:B021   8   8   STA $0507,X       ; Complete the long source with bank $7F.
00:B024   8   8   LDA #$80          ; Set the transfer mode.
00:B026   8   8   STA $0500,X       ; Write the first header byte last.
00:B029   8   8   TXA               ; Use the private queue position for byte arithmetic.
00:B02A   8   8   CLC               ; Clear incoming carry.
00:B02B   8   8   ADC #$08          ; Advance by eight modulo 256 with no capacity check.
00:B02D   8   8   TAX               ; Keep the updated cursor in X until the final ID.
00:B02E   8   8   REP #$20          ; Use word width for the loop flag.
00:B030  16   8   LDA $04           ; N is bit 15 of the unmasked destination.
00:B032  16   8   BPL $00:AFF3      ; With bit 15 clear, restart at $AFF3. Both $3C transfers therefore read $7F:0000.
00:B034  16   8   BRA $00:AFC3      ; Another resource or the final $FF follows a marked pair.
```

### 00:B036

Publish only after the terminator compare.

```asm
; Source    M   X   Instruction       Interpretation
00:B036  16   8   SEP #$20          ; The matching byte was $FF. Z and C remain set.
00:B038   8   8   STX $A4           ; Publish the low queue cursor at $A4. The status bits are unchanged.
00:B03A   8   8   RTS               ; Return directly with M8 and X8 and A low $FF.
```

## Sources

- `docs/parity/native-code/x2/x2-boot-scheduler.md`
- `docs/parity/native-code/x2/x2-resource-worker.md`
- `tools/parity/native_notes/x2-service-00b058.json`
- `docs/parity/native-code/x1/x1-shared-80b301.md`
- `docs/parity/native-code/x3/x3-shared-00a52b.md`
- `docs/parity/native-code/x3/x3-event-11.md`
- `tools/parity/test_native_stage_jobs.py`
- `docs/parity/native-stage-jobs/x2.md`
- `MegaEDXCore/MegaEDX/MMXCore.cs`

## Open questions

- At selectors $3C and $76 the two queue entries each request $0800 bytes. Both start at $7F:0000 in this path. The deferred path starts the second at $7F:0800. The resource worker writes only $0800 bytes. Trace earlier WRAM ownership if a caller uses the second path.
- The check substitutes loader launch and suspension with a worker publication at zero after one or three polls. Separate resource tests verify worker output. Confirm interrupt draining between caller visits before drawing a conclusion about visible tiles.
