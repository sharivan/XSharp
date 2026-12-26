# X2 — Deferred staging wrapper, selector lifetime and accumulated transfer offset

At $00:B03B, file $00303B, a long-call wrapper installs a task at slot offset $10. It restores D and the original index values. PLY and PLX update N and Z after PLP. The task reads $F2 only on entry at $00:B058 under D zero and DBR $06. REP and SEP establish M16/X8 for list lookup. Each staging job starts at the previous worker end. The first pair clears $02 but a continuing pair skips that clear, matching X1 and X3 scheduled readers. A zero-length list is represented by a single $FF identifier. The task exits by jumping to scheduler teardown. The verified entry context is synthetic and no live registration is assumed.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Direct page zero | $0098 | 1 | Byte identifier used by the staging worker. | `00:B087` |
| WRAM bank $7F | $8000 + 2*ID | 2 | Starting displacement returned by the worker. | `00:B08E` |
| Direct page zero | $0006 | 2 | Worker-provided source base for one resource. | `00:B092`, `00:B0B2` |
| Direct page zero | $0002 | 2 | Per-resource byte count. The task preserves it between pairs. | `00:B097`, `00:B0B5`, `00:B0BF` |
| Direct page zero | $0004 | 2 | Packed VRAM address with bit 15 marking the last transfer for the current resource. | `00:B0A6`, `00:B0D4` |
| Direct page zero | $0008 | 2 | Byte count in this transfer. | `00:B0A0`, `00:B0BD` |
| Direct page zero | $00F3 | 2 | Near list pointer under DBR $06. | `00:B099`, `00:B0A2` |
| Low WRAM | $0500 + X | 8 | Mode, destination word, length word and source offset plus bank. | `00:B09D`, `00:B0AB`, `00:B0B7`, `00:B0C5`, `00:B0CA` |
| Low WRAM | $00A4 | 1 | Only updated when the list ends. | `00:B0DC` |
| Direct page zero | $00F2 | 1 | Selector in byte units. The registration helper does not cache it. | `00:B05E` |
| Direct page zero | $00F5 | 2 | Worker busy word, zero resumes publication. | `00:B080`, `00:B082` |
| Direct page zero | $00F9 | 2 | Cleared at entry. The worker's final output position survives. | `00:B05C` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:B03C` | `3F B0` | `00` | `00:B03F` | `00:B03B` | Local helper. |
| `00:B04C` | `58 B0` | `00` | `00:B058` | `00:B04B` | Immediate task pointer. |
| `00:B051` | `A0 81` | `00` | `00:81A0` | `00:B050` | Scheduler setup. |
| `00:B061` | `31 F8` | `06` | `06:F831` | `00:B060` | Near pointer directory indexed by byte displacement. |
| `00:B07B` | `3F B2` | `00` | `00:B23F` | `00:B07A` | Launch staging. |
| `00:B07E` | `5F 81` | `00` | `00:815F` | `00:B07D` | Yield while the worker is busy. |
| `00:B0DF` | `57 81` | `00` | `00:8157` | `00:B0DE` | Jump to teardown. |
| `00:B08F` | `00 80 7F` | encoded | `7F:8000` | `00:B08E` | Worker-provided near source table. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:B03B

Long wrapper in the byte-width fixture.

```asm
; Source    M   X   Instruction       Interpretation
00:B03B   8   8   JSR $B03F         ; Call the nearby registration helper.
00:B03E   8   8   RTL               ; Return through the long frame.
```

### 00:B03F

Save the caller indices and create a scheduler job under direct page zero.

```asm
; Source    M   X   Instruction       Interpretation
00:B03F   8   8   PHX               ; Preserve X at the incoming width.
00:B040   8   8   PHY               ; Preserve Y.
00:B041   8   8   PHP               ; Save status before changing widths.
00:B042   8   8   PHD               ; Save the previous direct page.
00:B043   8   8   REP #$20          ; A16 for the entry word.
00:B045  16   8   SEP #$10          ; Only a byte-sized slot offset is needed.
00:B047  16   8   LDA #$0000        ; Select direct page zero.
00:B04A  16   8   TCD               ; D now addresses scheduler state.
00:B04B  16   8   LDA #$B058        ; Load the near task address. The program bank remains zero.
00:B04E  16   8   LDX #$10          ; Select $0030 + $10 = $0040.
00:B050  16   8   JSR $81A0         ; Write $B058 at $42 and $0101 at $40 via the scheduler.
00:B053  16   8   PLD               ; Restore D.
00:B054  16   8   PLP               ; Restore the original widths.
```

### 00:B055

The second test also exercises word index pushes and pulls.

```asm
; Source    M   X   Instruction       Interpretation
00:B055   8   8   PLY               ; Restore Y with the caller width.
00:B056   8   8   PLX               ; Restore X, setting N and Z.
00:B057   8   8   RTS               ; Return to the local caller.
```

### 00:B058

Resolve the selector at execution time and retain the current queue cursor.

```asm
; Source    M   X   Instruction       Interpretation
00:B058   8   8   REP #$20          ; Use word A.
00:B05A  16   8   SEP #$10          ; Use byte indices independently of incoming P.
00:B05C  16   8   STZ $F9           ; Start the first resource at offset zero.
00:B05E  16   8   LDY $F2           ; Read the even byte displacement from $F2.
00:B060  16   8   LDA $F831,Y       ; Resolve a near list pointer relative to DBR $06.
00:B063  16   8   STA $F3           ; Store the near address.
00:B065  16   8   LDY #$00          ; Start at byte zero of the list.
00:B067  16   8   LDX $A4           ; Keep the public queue cursor private until $FF.
```

### 00:B069

Read one resource ID, launch the worker and wait at least once.

```asm
; Source    M   X   Instruction       Interpretation
00:B069  16   8   LDA ($F3),Y       ; Read two bytes but consume only the first.
00:B06B  16   8   INY               ; Advance Y once, including for the terminator.
00:B06C  16   8   AND #$00FF        ; Drop the neighboring byte.
00:B06F  16   8   CMP #$00FF        ; Only $FF ends the list.
00:B072  16   8   BEQ $00:B0DA      ; Z set commits X and retires.
00:B074  16   8   SEP #$20          ; Select byte A.
00:B076   8   8   STA $98           ; Pass the resource ID without touching the next byte.
00:B078   8   8   REP #$20          ; Return to word A.
00:B07A  16   8   JSR $B23F         ; Launch a staging worker using the current $F9.
00:B07D  16   8   JSR $815F         ; Suspend at least once. The scheduler must retain X and Y.
00:B080  16   8   LDA $F5           ; Check the complete busy word.
00:B082  16   8   BNE $00:B07D      ; Nonzero in either byte repeats the wait without a timeout.
```

### 00:B084

Look up the completed staging request.

```asm
; Source    M   X   Instruction       Interpretation
00:B084  16   8   PHX               ; Save the private queue cursor as one byte across the lookup.
00:B085  16   8   REP #$10          ; Set X16 and Y16. A already holds words.
00:B087  16  16   LDA $98           ; Read the requested resource and an adjacent scratch byte.
00:B089  16  16   AND #$00FF        ; Discard the neighboring byte.
00:B08C  16  16   ASL A             ; Convert the byte identifier to a word displacement.
00:B08D  16  16   TAX               ; Use a full index for the upper half of the publication table.
00:B08E  16  16   LDA $7F8000,X     ; Read the staging start from $7F:8000 + 2*ID, after the busy word has cleared.
00:B092  16  16   STA $06           ; Store the source base in $06. The worker end remains in $F9.
00:B094  16  16   SEP #$10          ; Narrow both index registers. The list cursor in Y was already in the byte domain.
00:B096  16   8   PLX               ; Restore the old queue position.
```

### 00:B097

Build the queue header and test the unmasked destination sign.

```asm
; Source    M   X   Instruction       Interpretation
00:B097  16   8   STZ $02           ; Clear the displacement once per resource. The second descriptor enters two bytes later.
00:B099  16   8   LDA ($F3),Y       ; Read the size at the current list offset in Y.
00:B09B  16   8   INY               ; Step past the low byte.
00:B09C  16   8   INY               ; Y now indexes the destination word.
00:B09D  16   8   STA $0503,X       ; Write the transfer byte count into the private queue entry.
00:B0A0  16   8   STA $08           ; Keep the same count for the displacement calculation.
00:B0A2  16   8   LDA ($F3),Y       ; Fetch the packed destination with the final-pair bit still present.
00:B0A4  16   8   INY               ; Advance Y by one.
00:B0A5  16   8   INY               ; Y now points to another pair or the next resource byte.
00:B0A6  16   8   STA $04           ; Retain all 16 bits for the loop decision.
00:B0A8  16   8   AND #$7FFF        ; Remove the final flag from the actual VRAM word.
00:B0AB  16   8   STA $0501,X       ; Store the destination at record +1.
00:B0AE  16   8   LDA #$0000        ; Begin building the source offset.
00:B0B1  16   8   CLC               ; No input carry.
00:B0B2  16   8   ADC $06           ; Use the word published by the worker.
00:B0B4  16   8   CLC               ; Do not add the previous carry a second time.
00:B0B5  16   8   ADC $02           ; Add the running byte displacement.
00:B0B7  16   8   STA $0505,X       ; Commit the offset at record +5. The bank is fixed.
00:B0BA  16   8   LDA $02           ; Reload the accumulated displacement.
00:B0BC  16   8   CLC               ; Clear carry before counting bytes.
00:B0BD  16   8   ADC $08           ; Advance by the transfer size.
00:B0BF  16   8   STA $02           ; This result reaches the next pair for the same resource.
00:B0C1  16   8   SEP #$20          ; M8 for single-byte header fields.
00:B0C3   8   8   LDA #$7F          ; Use the WRAM staging bank.
00:B0C5   8   8   STA $0507,X       ; Complete the long source with bank $7F.
00:B0C8   8   8   LDA #$80          ; Set the transfer mode.
00:B0CA   8   8   STA $0500,X       ; Write the first header byte last.
00:B0CD   8   8   TXA               ; Use the private queue position for byte arithmetic.
00:B0CE   8   8   CLC               ; Clear incoming carry.
00:B0CF   8   8   ADC #$08          ; Advance by eight modulo 256 with no capacity check.
00:B0D1   8   8   TAX               ; Keep the updated cursor in X until the final ID.
00:B0D2   8   8   REP #$20          ; Use word width for the loop flag.
00:B0D4  16   8   LDA $04           ; N is bit 15 of the unmasked destination.
00:B0D6  16   8   BPL $00:B099      ; With bit 15 clear, resume after the clear at $B097. The running source offset survives.
00:B0D8  16   8   BRA $00:B069      ; Another resource or the final $FF follows a marked pair.
```

### 00:B0DA

Publish only after the terminator compare.

```asm
; Source    M   X   Instruction       Interpretation
00:B0DA  16   8   SEP #$20          ; The matching byte was $FF. Z and C remain set.
00:B0DC   8   8   STX $A4           ; Publish the low queue cursor at $A4. The status bits are unchanged.
00:B0DE   8   8   JMP $8157         ; Jump to task retirement with byte registers.
```

## Sources

- `docs/parity/native-code/x2/x2-boot-scheduler.md`
- `docs/parity/native-code/x2/x2-resource-worker.md`
- `tools/parity/native_notes/x2-service-00afde.json`
- `docs/parity/native-code/x1/x1-shared-80b301.md`
- `docs/parity/native-code/x3/x3-shared-00a52b.md`
- `docs/parity/native-code/x3/x3-event-11.md`
- `tools/parity/test_native_stage_jobs.py`
- `docs/parity/native-stage-jobs/x2.md`
- `MegaEDXCore/MegaEDX/MMXCore.cs`

## Open questions

- No external long call to $00:B03B has been established. Both the injected wrapper call and the independently seeded task are execution evidence. Verify the original scheduling path before inferring reachability.
- Exercise selectors $3C and $76 with a queue cursor of $F8. Both emit two headers at $05F8 and $0500. Only the deferred path addresses $7F:0800 for the second transfer. No staged bytes beyond the known output receive ROM credit.
- The fixture supplies the busy transition and staging metadata. Slot replacement, interrupt delay and scene admission remain unmeasured.
