# X2 — Animation selection, countdown and relative loops

The X2 USA routine at $08:C690 immediately resolves a sheet and a selector into a live record. $08:C673 separately decrements the duration and replaces that record only on expiry. Bank-local callers use JSL/RTS veneers at $08:C65A and $08:C65F. The same entry can be assigned and advanced in one actor update, so the two calls must remain distinct in XSharp. This service does not enqueue a draw. It writes the actor's timer, flags, script pointer and image index. The existing X2 C# helper uses an entry index and a precomputed loop for the three-byte records. An offline walk of all 133 player, 11 Strike Chain and two Item Tracer selector bindings found exact agreement on entry addresses, durations, flags, raw image indices and next addresses for all 609 record visits up to the first repeat per selector. Counts include aliases. Eighteen player bindings start inside an existing script. For example, selector $0A on sheet zero begins at $2F:A580 but loops back to $2F:A57D, one record before its starting point.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor direct page | +$0F | 1 | Full record flags byte. Bit 7 selects relative redirection on expiry. Bit 6 is tested separately by the illustrated player caller. Other bits pass through unchanged. | `08:C686`, `08:C688`, `08:C6CD`, `08:ACF1`, `01:98DF`, `01:98E1` |
| Actor direct page | +$13 | 1 | Unsigned count of advance calls remaining. Load from byte zero of the selected record. A zero starting value wraps to $FF on the first decrement. | `08:C677`, `08:C679`, `08:C6C7` |
| Actor direct page | +$14 | 2 | Little-endian word holding a table base during selection, the address of a branch word during redirection, and the active record offset on return. The next advance uses bank $2F. | `08:C681`, `08:C68A`, `08:C68C`, `08:C6A9`, `08:C6BD`, `08:C6BF`, `08:C6C1` |
| Actor direct page | +$16 | 1 | Sheet identifier. Its value times three indexes the directory at $2F:A000. A word load includes +$17 but the mask drops that high byte. | `08:C697`, `08:C699`, `08:C6A1`, `08:C6A5`, `01:89A4` |
| Actor direct page | +$17 | 1 | Image index with bit 7 forced on when a record is loaded. The service leaves the low seven bits as read. The non-expiry path does not refresh it. The packing path masks away that high bit. | `08:C6D0`, `08:C6D2`, `08:C6D6`, `00:D479`, `00:D47B` |
| Absolute low work RAM mirror | $000C | 2 | Zero-extended sheet identifier used as the second addend in (sheet * 2) + sheet. These absolute stores are distinct from actor direct-page accesses. | `08:C69C`, `08:C6A1` |
| Absolute low work RAM mirror | $000E | 2 | Temporary selector word. The original bank receives the write and the selected bank supplies the read. Only the low byte contributes to the selector index. Actor +$0E is a different location when D is nonzero. | `08:C694`, `08:C6B2`, `08:C6B5`, `08:C6B8` |
| Sheet directory at $2F:A000 | +$00 | 3 | Three-byte stride. Bytes zero and one give the selector table offset. Byte two supplies its bank, read separately into DB. No local sheet range check occurs. | `08:C6A4`, `08:C6A5`, `08:C6A9`, `08:C6AD`, `08:C6B2` |
| Selector table in the selected bank | +2 * selector | 2 | Little-endian displacement added to the table base modulo $10000. At $2F:A222 and $2F:A25C the word $031E selects $2F:A540. At $2F:A234 and $2F:A236 the words $035B and $035E select $2F:A57D and the following record at $2F:A580. Selecting $0A therefore starts one record later than $09. Both reach the marker at $2F:A598 and return to $2F:A57D, which is before the first record of selector $0A. | `08:C6BB`, `08:C6BD`, `08:C6BF`, `08:96CE`, `08:9763` |
| Animation record at DB:(actor +$14) | +$00 | 1 | Duration in advance calls. No automatic decrement occurs inside selection itself. | `08:C6C5`, `08:C6C7`, `01:990F`, `01:9913` |
| Animation record at DB:(actor +$14) | +$01 | 1 | Flags copied into actor +$0F. The service tests the live copy for redirection rather than rereading this source byte on expiry. | `08:C6CB`, `08:C6CD`, `08:C686` |
| Animation record at DB:(actor +$14) | +$02 | 1 | Raw image index before the load marks the live byte with $80. None of the checked selectors used an index with this bit set. | `08:C6D0`, `08:C6D2`, `08:C6D6` |
| After a record with flag $80 set | +$03 | 2 | Little-endian displacement from the address of this word. On Item Tracer selector one, the word $FFEB at $2F:D8CF redirects to $2F:D8BA. The record at $2F:D8CC is the source of the branch. The addition wraps within sixteen bits. | `08:C683`, `08:C688`, `08:C68A`, `08:C68C`, `08:C6C1` |
| Item Tracer direct page | +$02 | 1 | Even phase offset used for the local JSR table at $01:89C7. On target lock, phase two writes four and changes the selector before the shared advance. | `01:89B5`, `01:89B7`, `01:8A19` |
| Item Tracer direct page | +$3B | 1 | Phase countdown, separate from the animation timer at +$13. The lock transition writes $78 here before selecting the new record. | `01:8A1D`, `01:8A21` |
| Player direct page | +$6F | 1 | Byte selector offset added to the neutral base and the walk-start base. | `08:96C9`, `08:9761` |
| Player direct page | +$73 | 1 | Second byte offset used on the neutral selection path. | `08:96CC` |
| Ordinary Strike Chain direct page | +$02 | 1 | Byte offset into the local phase table. At zero, the old record marker can trigger a switch to two and an immediate select-and-advance pair. | `01:98BD`, `01:98BF`, `01:98E1`, `01:98FE`, `01:990F`, `01:9913` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `08:C65B` | `90 C6 08` | encoded | `08:C690` | `08:C65A` | Enter the shared selector and return to the local RTS. |
| `08:C660` | `73 C6 08` | encoded | `08:C673` | `08:C65F` | Enter the shared countdown and return to the local RTS. |
| `08:96CF` | `5A C6` | `08` | `08:C65A` | `08:96CE` | Neutral player selection through the bank-local wrapper. |
| `08:9764` | `5A C6` | `08` | `08:C65A` | `08:9763` | Walk-start selection through the bank-local wrapper. |
| `08:ACFB` | `5F C6` | `08` | `08:C65F` | `08:ACFA` | Speed Burner tail jump to the bank-local advance wrapper. |
| `01:89A9` | `90 C6 08` | encoded | `08:C690` | `01:89A8` | Item Tracer startup transfers directly to the selector by JML. |
| `01:89C9` | `00 8A` | `01` | `01:8A00` | `01:89B7` | The second word at $01:89C7, selected by phase offset two, leads to the optional selector change. |
| `01:89BB` | `73 C6 08` | encoded | `08:C673` | `01:89BA` | Advance the current script after the selected phase returns. |
| `01:89C3` | `59 D8 00` | encoded | `00:D859` | `01:89C2` | Camera and queue call made after animation advance for the visible path. |
| `01:8A22` | `90 C6 08` | encoded | `08:C690` | `01:8A21` | Replace the active selector with one at target lock. |
| `01:9910` | `90 C6 08` | encoded | `08:C690` | `01:990F` | Strike Chain enters the selector through a long subroutine call. |
| `01:9914` | `73 C6 08` | encoded | `08:C673` | `01:9913` | Advance immediately after returning from selection. |
| `2F:A000` | `22 A2 2F` | encoded | `2F:A222` | `08:C6A5` | Sheet $00. The low word comes from this instruction and the bank byte from $08:C6AD. The local player metadata covers selectors $00..84. |
| `2F:A0D5` | `F4 EE 2F` | encoded | `2F:EEF4` | `08:C6A5` | Sheet $47. The table starts at $2F:EEF4. Its bank byte comes from $08:C6AD. The Strike Chain metadata covers selectors $00..0A. |
| `2F:A1B9` | `9F D8 2F` | encoded | `2F:D89F` | `08:C6A5` | Sheet $93. The table starts at $2F:D89F and its bank byte comes from $08:C6AD. Item Tracer uses selectors zero and one. |
| `01:98A6` | `90 C6 08` | encoded | `08:C690` | `01:98A5` | Initial Strike Chain selector on sheet $47. |
| `01:98D5` | `DF 98` | `01` | `01:98DF` | `01:98BF` | Offset zero of the local phase table, which reaches the old marker check before advancing. |
| `2F:A048` | `22 A2 2F` | encoded | `2F:A222` | `08:C6A5` | Sheet $18 shares the selector table of sheet zero. $08:C6AD supplies the bank byte. This alias only establishes script addressing. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 08:C65A

Bridge a bank-$08 subroutine call to the long selector service.

```asm
; Source    M   X   Instruction       Interpretation
08:C65A   8   8   JSL $08C690       ; Pass the selector in A and the active actor in D. The example player paths use byte widths.
08:C65E   8   8   RTS               ; The long call has consumed its own return address. RTS now returns to the local caller.
```

### 08:C65F

Bridge a bank-$08 jump or call to the long advance service.

```asm
; Source    M   X   Instruction       Interpretation
08:C65F   8   8   JSL $08C673       ; Use the current actor's existing countdown and script pointer.
08:C663   8   8   RTS               ; A caller using JMP here returns through the stack frame it already owns.
```

### 08:C673

Tick the countdown and optionally redirect from the end of a record.

```asm
; Source    M   X   Instruction       Interpretation
08:C673   8   8   PHP               ; Save status and DB in the same order as the selection path. Entry widths shown follow the byte-width callers below.
08:C674   8   8   PHB
08:C675   8   8   SEP #$30          ; Set both widths to eight bits before the countdown.
08:C677   8   8   DEC $13           ; Subtract one modulo 256. An initial zero becomes $FF and does not expire on this call.
08:C679   8   8   BNE $08:C6D8      ; A remaining count takes the shared return. The script pointer, flags and image index are untouched.
08:C67B   8   8   LDA #$2F          ; Use bank $2F for every subsequent advance. Only the offset word was retained in the actor.
08:C67D   8   8   PHA
08:C67E   8   8   PLB               ; Install the data bank before indirect script reads.
08:C67F   8   8   REP #$21          ; Widen A and clear carry. Y is still a byte.
08:C681  16   8   LDA $14           ; Read the offset of the current three-byte record.
08:C683  16   8   ADC #$0003        ; Compute the word address immediately beyond it.
08:C686  16   8   LDY $0F           ; Load the actor's current flags, making their bit 7 the sign condition.
08:C688  16   8   BPL $08:C6C1      ; Bit 7 clear means the next record starts at current + 3.
08:C68A  16   8   STA $14           ; With bit 7 set, temporarily point at the following displacement word.
08:C68C  16   8   ADC ($14)         ; Add the little-endian displacement to its own address. The ADC also sees the carry from +3, zero in the checked paths.
08:C68E  16   8   BRA $08:C6C1      ; Join selection at the commit of the resolved offset. This route still has byte indices.
```

### 08:C690

Resolve a sheet through a long pointer and a selector through a relative word.

```asm
; Source    M   X   Instruction       Interpretation
08:C690   8   8   PHP               ; Preserve the caller's status before changing widths.
08:C691   8   8   PHB               ; Save the caller's data bank for the common epilogue.
08:C692   8   8   REP #$30          ; Widen A and X/Y. The high half of A need not be initialized by a byte caller.
08:C694  16  16   STA $000E         ; Save both bytes of A in absolute scratch DB:$000E. Only the low byte selects a script.
08:C697  16  16   LDA $16           ; Read the actor's sheet byte and the adjacent image byte together.
08:C699  16  16   AND #$00FF        ; Discard the image byte.
08:C69C  16  16   STA $000C         ; Remember the zero-extended sheet number in absolute scratch DB:$000C.
08:C69F  16  16   ASL A             ; Double the sheet number.
08:C6A0  16  16   CLC
08:C6A1  16  16   ADC $000C         ; Add the original number to form a three-byte table displacement.
08:C6A4  16  16   TAX               ; Use that displacement as the sixteen-bit X index.
08:C6A5  16  16   LDA $2FA000,X     ; Read the low word of the long pointer at $2F:A000 + 3 * sheet.
08:C6A9  16  16   STA $14           ; Temporarily use actor +$14 as the selector table base.
08:C6AB  16  16   SEP #$20
08:C6AD   8  16   LDA $2FA002,X     ; Read the third pointer byte from the same entry.
08:C6B1   8  16   PHA
08:C6B2   8  16   PLB               ; Switch DB to the table's bank. In the checked sheets this is $2F.
08:C6B3   8  16   REP #$20
08:C6B5  16  16   LDA $000E         ; Reload the absolute scratch word through the new DB. Banks $06 and $2F both mirror low work RAM.
08:C6B8  16  16   AND #$00FF        ; Discard the hidden high byte from the original call.
08:C6BB  16  16   ASL A             ; Double the byte selector. The result is at most $01FE, so ASL clears carry.
08:C6BC  16  16   TAY               ; Use Y as the byte offset of a selector word.
08:C6BD  16  16   LDA ($14),Y       ; Read a displacement through DB:(actor +$14),Y. Its origin is the table base, independent of the entry's own location.
08:C6BF  16  16   ADC $14           ; Add the table base to get the first live record. TAY and LDA have preserved the clear carry.
```

### 08:C6C1

Load the selected three-byte record and restore the caller's bank and status.

```asm
; Source    M   X   Instruction       Interpretation
08:C6C1  16  16   STA $14           ; Store the new offset. Selection enters with X16, countdown expiry with X8. This direct-page store only depends on M16.
08:C6C3  16  16   SEP #$30          ; Narrow both register widths before consuming individual bytes.
08:C6C5   8   8   LDA ($14)         ; Read duration from offset zero.
08:C6C7   8   8   STA $13           ; Write the new duration, measured in calls to the advance service.
08:C6C9   8   8   LDY #$01
08:C6CB   8   8   LDA ($14),Y       ; Read the complete flags byte at offset one.
08:C6CD   8   8   STA $0F           ; Publish all flags to the caller, including bits 6 and 7.
08:C6CF   8   8   INY
08:C6D0   8   8   LDA ($14),Y       ; Read the image index at offset two.
08:C6D2   8   8   STA $17           ; Write it to the actor before applying the high-bit mask.
08:C6D4   8   8   LDA #$80
08:C6D6   8   8   TSB $17           ; Force bit 7 while retaining the underlying low seven bits.
08:C6D8   8   8   PLB               ; Both return routes restore DB. The non-expiring counter bypasses every record write.
08:C6D9   8   8   PLP               ; Restore the saved status. The flags produced by the countdown and TSB do not report an advance to the caller.
```

### 08:C6DA

Return to a byte-width caller after PLP.

```asm
; Source    M   X   Instruction       Interpretation
08:C6DA   8   8   RTL               ; RTL consumes a long return address. The local wrappers then execute their own RTS. Other callers recover their own widths.
```

### 01:89A2

Select Item Tracer sheet $93 and return through the long selector.

```asm
; Source    M   X   Instruction       Interpretation
01:89A2   8   8   LDA #$93          ; The initialization path has already selected M8 with SEP at $01:899C.
01:89A4   8   8   STA $16           ; Set the actor's sheet before resolving its selector.
01:89A6   8   8   LDA #$00          ; Choose the first word in $2F:D89F.
01:89A8   8   8   JML $08C690       ; JML reuses the controller's long return. This branch does not immediately decrement the new timer.
```

### 01:89B5

Run the active Item Tracer phase before advancing the current record.

```asm
; Source    M   X   Instruction       Interpretation
01:89B5   8   8   LDX $02           ; Use the active phase byte as a byte displacement into a local word table.
01:89B7   8   8   JSR ($89C7,X)     ; Offset two invokes $01:8A00. It can replace the record before returning.
01:89BA   8   8   JSL $08C673       ; Decrement the active record even when the phase has just selected a different one.
01:89BE   8   8   BIT $10           ; This BIT reads actor +$10. It is separate from the script flags at +$0F.
01:89C0   8   8   BVS $01:89C6      ; A hidden actor returns without invoking the display submission routine.
01:89C2   8   8   JML $00D859       ; Visible actors delegate separately to the camera and queue service.
```

### 01:8A00

Locate the target-lock path from the phase-two table entry.

```asm
; Source    M   X   Instruction       Interpretation
01:8A00   8   8   JSR $8A77         ; Prepare the current horizontal and vertical deltas.
01:8A03   8   8   LDA #$02
01:8A05   8   8   LDY #$15
01:8A07   8   8   JSL $7E2683       ; Invoke the work RAM helper with the illustrated byte parameters. Its implementation is outside this note.
01:8A0B   8   8   REP #$20          ; Widen A before comparing the returned word.
01:8A0D  16   8   LDA $7F80
01:8A10  16   8   CMP #$000C        ; Unsigned result below twelve admits the selector replacement.
01:8A13  16   8   SEP #$20          ; Restore byte data without changing the comparison carry.
01:8A15   8   8   BCS $01:8A26      ; At twelve or above the phase branches to the pursuit path without selecting the lock record.
```

### 01:8A17

Replace the Item Tracer selector upon target lock.

```asm
; Source    M   X   Instruction       Interpretation
01:8A17   8   8   LDA #$04
01:8A19   8   8   STA $02           ; Enter phase four after the preceding distance comparison succeeds.
01:8A1B   8   8   LDA #$78
01:8A1D   8   8   STA $3B           ; Initialize the independent phase timer to $78.
01:8A1F   8   8   LDA #$01          ; Select the second word at $2F:D8A1.
01:8A21   8   8   JSL $08C690       ; Load its first record now. The phase caller will advance it on this same update.
01:8A25   8   8   RTS               ; Return to $01:89BA.
```

### 01:989D

Establish the ordinary Strike Chain sheet before later selector changes.

```asm
; Source    M   X   Instruction       Interpretation
01:989D  16   8   SEP #$20          ; Return A to byte mode after the word writes in initialization. X is already eight-bit.
01:989F   8   8   LDA #$47          ; Select sheet $47 in the startup path.
01:98A1   8   8   STA $16           ; Store it in the same actor field read by the shared selector.
01:98A3   8   8   LDA #$00          ; Start with selector zero.
01:98A5   8   8   JSL $08C690       ; Resolve the first entry through $2F:EEF4. The later selector-three call uses the same directory slot.
```

### 01:98BD

Locate the Strike Chain phase that tests the live marker before advancing.

```asm
; Source    M   X   Instruction       Interpretation
01:98BD   8   8   LDX $02           ; Use the phase byte directly as a table offset.
01:98BF   8   8   JSR ($98D5,X)     ; Offset zero selects the marker test at $01:98DF.
```

### 01:98DF

Test the old record before deciding between a tick and a new selector.

```asm
; Source    M   X   Instruction       Interpretation
01:98DF   8   8   LDA $0F           ; Read the last published record flags from the actor.
01:98E1   8   8   BPL $01:9913      ; When bit 7 is clear, jump directly into the advance call at $01:9913. This bypasses selection.
01:98E3   8   8   JSL $08CD5E       ; On a marked record call the contact helper before continuing.
01:98E7   8   8   LDA $2B           ; Read the resulting contact byte.
01:98E9   8   8   BEQ $01:98FC      ; Zero permits the launch and selector-three path. Nonzero takes the separate exit outside these blocks.
```

### 01:98FC

Prepare the Strike Chain transition before selecting a new animation.

```asm
; Source    M   X   Instruction       Interpretation
01:98FC   8   8   LDA #$02
01:98FE   8   8   STA $02           ; Change the phase offset to two.
01:9900   8   8   LDA #$10
01:9902   8   8   STA $37           ; Set the independent phase counter to $10.
01:9904   8   8   JSR $9C01         ; Run the first launch helper.
01:9907   8   8   JSR $9A9D         ; Run the second launch helper.
01:990A   8   8   JSR $9ABF         ; Return to the selector-three load at $01:990D after this call.
```

### 01:990D

Show a direct select and advance pair on Strike Chain.

```asm
; Source    M   X   Instruction       Interpretation
01:990D   8   8   LDA #$03          ; Use selector three of the active sheet.
01:990F   8   8   JSL $08C690       ; Install the initial countdown and flags before the next call.
01:9913   8   8   JSL $08C673       ; Tick the new countdown immediately. A one-call record could expire here.
01:9917   8   8   RTS               ; Return to the local state dispatcher.
```

### 08:96C6

Select a player record through the local wrapper with two byte offsets.

```asm
; Source    M   X   Instruction       Interpretation
08:96C6   8   8   LDA #$00          ; Start the neutral selector at zero with A8.
08:96C8   8   8   CLC
08:96C9   8   8   ADC $6F           ; Add the first player offset.
08:96CB   8   8   CLC               ; Clear carry between the two byte additions.
08:96CC   8   8   ADC $73           ; Add the second offset to the low byte.
08:96CE   8   8   JSR $C65A         ; When both are zero and sheet zero is active, this selects the table word at $2F:A222.
```

### 08:975E

Submit a different player selector that can share the neutral entry point.

```asm
; Source    M   X   Instruction       Interpretation
08:975E   8   8   LDA #$1D          ; Use selector $1D as the base for walk startup.
08:9760   8   8   CLC
08:9761   8   8   ADC $6F           ; Apply only the first offset on this path.
08:9763   8   8   JSR $C65A         ; With offset zero and sheet zero active, $2F:A25C contains the same displacement as $2F:A222.
```

### 08:ACF1

Read bit 6 of the outgoing record before advancing.

```asm
; Source    M   X   Instruction       Interpretation
08:ACF1   8   8   BIT $0F           ; BIT copies bit 6 of the active flags byte to V. This test is independent of the loop bit.
08:ACF3   8   8   BVC $08:ACFA      ; Skip the optional call when that bit is clear.
08:ACF5   8   8   LDA #$01
08:ACF7   8   8   JSR $C232         ; Pass parameter one before advancing. The side effects of this call are outside this note.
08:ACFA   8   8   JMP $C65F         ; Tail-jump to the local bridge, which returns through the existing caller's stack.
```

### 00:D479

Check how the ordinary actor packer consumes the index published by the animation service.

```asm
; Source    M   X   Instruction       Interpretation
00:D479  16  16   LDA $17,X         ; REP at $00:D452 selected a word accumulator. PLX at $00:D477 restores the actor offset with word indices.
00:D47B  16  16   AND #$007F        ; Retain only the low seven bits of actor +$17. The high marker set at $08:C6D6 is ignored in this index.
00:D47E  16  16   STA $14           ; Save the masked index in direct-page scratch.
00:D480  16  16   ASL A
00:D481  16  16   CLC
00:D482  16  16   ADC $14           ; Form three times the low seven bits after the shift and carry clear.
00:D484  16  16   TAY               ; Transfer the three-byte table displacement to Y. The target data is outside this review.
```

## Sources

- `XSharpShared/Engine/Players/X2/NativeAnimation.cs`
- `XSharpShared/Engine/Players/X2/BusterAnimationData.cs`
- `XSharpShared/Engine/Players/X2/X2PlayerAnimationData.cs`
- `XSharpShared/Engine/Players/X2/X2ItemTracerControl.cs`
- `XSharpShared/Engine/Players/X2/X2ItemTracerData.g.cs`
- `XSharpShared/Engine/Players/X2/X2StrikeChainControl.cs`
- `XSharpShared/Engine/Players/X2/X2StrikeChainData.g.cs`
- `tools/parity/extract_x2_item_tracer.py`
- `tools/parity/extract_x2_strike_chain_source.py`
- `docs/parity/x2-item-tracer/README.md`
- `docs/parity/x2-strike-chain/README.md`
- `docs/parity/native-code/x2/x2-player-states.md`
- `docs/parity/native-code/x2/x2-item-tracer.md`
- `docs/parity/native-code/x2/x2-strike-chain.md`

## Open questions

- Static review of the pinned X2 USA image and generated metadata only. The C# helpers were read without executing a build, emulator or live game. Rendering, draw-queue order and actor-specific update cadence remain unverified.
- The ROM has no local selector bound. XSharp uses a generated set of IDs. The checked ranges are the bindings of sheets $00, $47 and $93. Sheet $18 points to the same selector table as $00. No distinct drawing data or other directory entries were compared.
- NativeAnimation.Frame exposes the raw index. Actor +$17 in work RAM includes a high marker after $08:C6D6. The native packer masks this bit at $00:D47B. Compare low seven bits for the packed index and retain the high bit separately for a RAM-state comparison.
- NativeAnimation.Advance consults the flags in the current generated entry. Native $08:C686 reads the live +$0F byte. A caller that overwrites bit 7 during a record could change the native route. No such external write is established here.
- Reading the saved selector after PLB requires the selected bank to expose the same low RAM mirror as the incoming bank. Only the checked bank-$2F sheets and the normal low-RAM mirrors are considered here.
- The comparison used the local generated C# tables as data. For each selector, the walk started with the offset at table + 2 * selector, compared it with Address + 3 * InitialEntry and checked successive native words against the stored Loop or the following index until an address repeated. None of the 609 visits supplied a zero duration, a pre-set image high bit or a carry on the initial +3 addition.
