# X1 — Respawn marker admission, side test and retirement

X1 USA 1.0, header revision $00, SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. The type 2 ID $0B word at $80:F5C6 selects the $80:F62D veneer and the 78-byte handler at $81:FF12. This entry differs from the documented USA Rev 1 address $81:FF22. Checkpoint progression is checked only on the first dispatch of a slot. An admitted marker then tests the player coordinate before the camera margin. The placement comparison matched all 20 records across the 13 base stage streams, their packaged native events and exported markers. Decimal stages 0 through 10 have markers. Stages 11 and 12 have none. Nineteen test player X strictly greater than the marker. The exception is stage 4 at (4192, 544), whose $C1 parameter accepts integer player Y at or below the numeric threshold of 544, including equality. In the first stage 03 demonstration the candidate at $85:8E9F (file $028E9F, index 152) is admitted, retires on a camera retreat and is admitted again. Only the second approach advances checkpoint zero to one. The earlier file record at $85:8D55 is candidate two in a different vertical band.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Event direct page D = $1D08 + $10 * slot, 0 through 15 | +$00 | 1 | Active byte. The placement copy increments it and the ordinary pass checks for nonzero before dispatch. The separate sign-only pass at $80:D3D2 skips a fresh value of one. | `80:DDA0`, `80:D3B9`, `80:D3BB`, `82:839A` |
| Event direct page D = $1D08 + $10 * slot, 0 through 15 | +$01 | 1 | Initialization latch. Zero admits a progression test. The first visit increments it to one. It is cleared with the active byte on release. | `81:FF12`, `81:FF14`, `81:FF16`, `82:839A` |
| Event direct page D = $1D08 + $10 * slot, 0 through 15 | +$02 | 1 | Cached axis. $00 selects integer X and $40 selects integer Y. Any nonzero value takes the Y arm. | `81:FF2B`, `81:FF2F`, `81:FF31`, `82:839C` |
| Event direct page D = $1D08 + $10 * slot, 0 through 15 | +$05 | 2 | Unsigned marker X in integer pixels, assembled from 13 source bits. Used in the X-side comparison and the camera check. | `80:DD96`, `80:DD9B`, `80:DD9D`, `81:FF33`, `82:8071` |
| Event direct page D = $1D08 + $10 * slot, 0 through 15 | +$08 | 2 | Little-endian marker Y in integer pixels. Both the vertical-side comparison and the camera check use this word. | `80:DD7E`, `80:DD84`, `81:FF3A`, `82:8080` |
| Event direct page D = $1D08 + $10 * slot, 0 through 15 | +$0A | 1 | Type 2 event ID $0B, doubled to select directory word offset $16. | `80:DD8A`, `80:D3BD`, `80:D3BF`, `80:D3C1` |
| Event direct page D = $1D08 + $10 * slot, 0 through 15 | +$0B | 1 | Source parameter. Bits 0..5 select the respawn point. Bit 6 selects Y. Bit 7 chooses player <= marker when set and player > marker when clear. Only the axis is separately latched. | `80:DD90`, `81:FF18`, `81:FF1A`, `81:FF29`, `81:FF44`, `81:FF46`, `81:FF4A`, `81:FF4C` |
| Event direct page D = $1D08 + $10 * slot, 0 through 15 | +$0C | 2 | Little-endian offset of the placement reservation in bank $7E. Zero bypasses external rearming. The link bytes themselves survive slot release. Index 152 uses $FCFA. The adjacent earlier column records at indices 148 and 151 link through $FCE6 and $FCF5. | `80:DDA7`, `82:838B`, `82:838D`, `82:8394` |
| Event direct page D = $1D08 + $10 * slot, 0 through 15 | +$0E | 2 | Final pair of bytes cleared on every retirement path. No reads of this pair occur in the marker handler. | `82:839E` |
| Low WRAM | $1F81 | 1 | Current checkpoint index. First visit rejects points at or below this byte. An already initialized marker can write a lower point if progression changes independently while it waits. | `81:FF1C`, `81:FF1F`, `81:FF21`, `81:FF4E` |
| Low WRAM | $0BAD | 2 | Player integer X word, read as the right-hand operand of an unsigned comparison. Fractional X is ignored. | `81:FF35` |
| Low WRAM | $0BB0 | 2 | Player integer Y word. The marker supplies the left-hand operand of CMP. | `81:FF3C` |
| Low WRAM | $1E4D | 2 | Integer camera X subtracted from the marker coordinate for retention only. | `82:8073` |
| Low WRAM | $1E50 | 2 | Integer camera Y used after the horizontal margin has passed. | `82:8082` |
| Placement scanner direct page | +$18 | 2 | Address of the seven-byte source record in DB $85. For example the stage 4 marker uses $85:9048. Its parameter is byte 4 and X occupies the low 13 bits of bytes 5..6. | `80:DD7B`, `80:DD87`, `80:DD8D`, `80:DD93`, `80:DD99` |
| Placement scanner direct page | +$14 | 2 | Address of a five-byte WRAM reservation. The slot receives this offset for subsequent release. | `80:DDA5`, `80:DDA7` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F5C6` | `2D F6` | `80` | `80:F62D` | `80:D3C1` | Bank $80 word at $F5B0 + 2 * $0B. The inventory has 35 entries, with no local bounds check in the shown dispatch. |
| `80:F62E` | `12 FF 81` | encoded | `81:FF12` | `80:F62D` | Three-byte operand in the JSL followed by RTS veneer for the only ID mapped to this target. |
| `81:FF24` | `87 83 82` | encoded | `82:8387` | `81:FF23` | Tail release for an equal or older point at initial dispatch. |
| `81:FF52` | `87 83 82` | encoded | `82:8387` | `81:FF51` | Tail release after a successful point write. |
| `81:FF56` | `6E 80 82` | encoded | `82:806E` | `81:FF55` | Shared scroll-margin test, reached only when the player is on the rejected side. |
| `81:FF5C` | `87 83 82` | encoded | `82:8387` | `81:FF5B` | Tail release for a rejected side outside the camera margins. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D3B7

Active slot dispatch excerpt. TCD at $80:D3B6 selects a record in $1D08..$1DF8 with stride $10. SEP makes the dispatch independent of the preceding handler return width.

```asm
; Source    M   X   Instruction       Interpretation
80:D3B7  16   8   SEP #$30          ; Use byte accumulator and indexes for the slot and ID checks.
80:D3B9   8   8   LDA $00           ; Read the low active byte of the slot.
80:D3BB   8   8   BEQ $80:D3C4      ; Skip a zero active byte.
80:D3BD   8   8   LDA $0A           ; Fetch the event ID from +$0A.
80:D3BF   8   8   ASL A             ; Double $0B into byte offset $16 for this marker.
80:D3C0   8   8   TAX
80:D3C1   8   8   JSR ($F5B0,X)     ; Read a little-endian word at $80:F5B0 + X. The $0B entry at $80:F5C6 calls the veneer.
```

### 80:F62D

Bank $80 veneer for ID $0B. The long return lands at the local RTS on every path.

```asm
; Source    M   X   Instruction       Interpretation
80:F62D   8   8   JSL $81FF12       ; Call the checkpoint handler in bank $81 with A and X in byte mode.
80:F631   8   8   RTS               ; Return to the event loop. X is 8 bits on a retained marker and 16 bits after retirement. The RTS instruction has the same length for either width.
```

### 81:FF12

First visit only. The dispatcher enters with both widths at eight bits and D pointing at the event slot.

```asm
; Source    M   X   Instruction       Interpretation
81:FF12   8   8   LDA $01           ; Read the slot initialization byte.
81:FF14   8   8   BNE $81:FF2D      ; Any nonzero value skips the progression test and axis latch.
81:FF16   8   8   INC $01           ; Turn the initial zero into one before testing admission.
81:FF18   8   8   LDA $0B           ; Load the placement parameter.
81:FF1A   8   8   AND #$3F          ; Keep only the six-bit checkpoint number.
81:FF1C   8   8   CMP $1F81         ; Compare the candidate against the unsigned current checkpoint.
81:FF1F   8   8   BEQ $81:FF23      ; An equal value takes the release path immediately.
81:FF21   8   8   BCS $81:FF27      ; After equality has been excluded, carry set means strictly greater. A smaller value falls through to release.
81:FF23   8   8   JML $828387       ; Tail jump to the common release routine. Its RTL consumes the return from the veneer JSL.
```

### 81:FF27

Successful admission caches only bit 6 and proceeds directly to the first coordinate test.

```asm
; Source    M   X   Instruction       Interpretation
81:FF27   8   8   LDA $0B           ; Reload the full parameter after the masked comparison.
81:FF29   8   8   AND #$40          ; Select X with $00 and Y with $40.
81:FF2B   8   8   STA $02           ; Save the axis in this slot. Subsequent visits skip this write.
```

### 81:FF2D

Compare horizontal coordinates as unsigned words. REP widens only A, so LDX still reads a single byte.

```asm
; Source    M   X   Instruction       Interpretation
81:FF2D   8   8   REP #$20          ; Enable word loads and comparisons without widening X.
81:FF2F  16   8   LDX $02           ; Fetch just the axis latch. Slot +$03 does not participate.
81:FF31  16   8   BNE $81:FF3A      ; A nonzero latch selects the vertical path.
81:FF33  16   8   LDA $05           ; Load marker X in integer pixels.
81:FF35  16   8   CMP $0BAD         ; Carry is set when marker X is greater than or equal to the player integer X.
81:FF38  16   8   BRA $81:FF3F      ; Skip the vertical comparison while preserving carry.
```

### 81:FF3A

Vertical arm entered after the same REP #$20.

```asm
; Source    M   X   Instruction       Interpretation
81:FF3A  16   8   LDA $08           ; Load the marker Y word.
81:FF3C  16   8   CMP $0BB0         ; Carry is set when marker Y is greater than or equal to the player integer Y.
```

### 81:FF3F

Test the accepted side. SEP and LDA preserve the unsigned comparison carry. This test can succeed on the initial visit without any previous player sample.

```asm
; Source    M   X   Instruction       Interpretation
81:FF3F  16   8   SEP #$20          ; Narrow A before moving carry to bit 7.
81:FF41   8   8   LDA #$00          ; Zero A without clearing carry.
81:FF43   8   8   ROR A             ; Rotate the comparison carry into bit 7.
81:FF44   8   8   EOR $0B           ; Compare it with the live direction flag by XOR.
81:FF46   8   8   AND #$80          ; Ignore the checkpoint and axis bits in this result.
81:FF48   8   8   BNE $81:FF55      ; A mismatch goes to camera retention. Bit 7 clear accepts player > marker. Bit 7 set accepts player <= marker.
81:FF4A   8   8   LDA $0B           ; Reload the current parameter on the accepted side.
81:FF4C   8   8   AND #$3F          ; Discard both control bits.
81:FF4E   8   8   STA $1F81         ; Write the respawn index directly. There is no second comparison with $1F81 here. The stage 03 demonstration reaches this store with player X=8018, marker X=8016 and current checkpoint zero.
81:FF51   8   8   JML $828387       ; Release immediately after the write, before any camera test.
```

### 81:FF55

Only the rejected side reaches the camera check.

```asm
; Source    M   X   Instruction       Interpretation
81:FF55   8   8   JSL $82806E       ; Test both event coordinates against the scroll margins, regardless of the latched crossing axis.
81:FF59   8   8   BCC $81:FF5F      ; Clear carry keeps the marker alive and returns without changing the point.
81:FF5B   8   8   JML $828387       ; A failed margin check releases the placement and slot.
```

### 81:FF5F

Waiting marker exit with both widths short.

```asm
; Source    M   X   Instruction       Interpretation
81:FF5F   8   8   RTL               ; Keep the first-visit flag, axis and reservation for the next dispatch.
```

### 82:806E

Camera retention called by this marker. Arithmetic wraps to 16 bits. In signed pixel offsets the accepted intervals are -64 through 319 horizontally and -64 through 287 vertically.

```asm
; Source    M   X   Instruction       Interpretation
82:806E   8   8   REP #$20          ; Use word A for both dimensions.
82:8070  16   8   SEC
82:8071  16   8   LDA $05
82:8073  16   8   SBC $1E4D         ; Compute event X minus camera X.
82:8076  16   8   CLC
82:8077  16   8   ADC #$0040        ; Bias the horizontal offset by 64 pixels with fresh carry clear.
82:807A  16   8   CMP #$0180        ; Unsigned comparison against 384. Offset +320 already fails.
82:807D  16   8   BCS $82:808C      ; Return carry set on a horizontal miss without testing Y.
82:807F  16   8   SEC
82:8080  16   8   LDA $08
82:8082  16   8   SBC $1E50         ; Compute event Y minus camera Y.
82:8085  16   8   CLC
82:8086  16   8   ADC #$0040        ; Add the same 64-pixel bias.
82:8089  16   8   CMP #$0160        ; Unsigned comparison against 352. Offset +288 already fails.
82:808C  16   8   SEP #$20          ; Restore byte A. SEP #$20 leaves carry untouched.
82:808E   8   8   RTL               ; Carry clear means both biased coordinates passed.
```

### 82:8387

Shared retirement target of all three long jumps. It returns through the original long call, leaving X wide.

```asm
; Source    M   X   Instruction       Interpretation
82:8387   8   8   SEP #$20          ; Force byte A for the optional placement flag store.
82:8389   8   8   REP #$10          ; Widen indexes for the full reservation address.
82:838B   8  16   LDX $0C           ; Read the little-endian link word from slot +$0C.
82:838D   8  16   BEQ $82:8398      ; A null pointer skips only the external flag clear.
82:838F   8  16   PHB               ; Preserve DB before changing the data bank.
82:8390   8  16   LDA #$7E
82:8392   8  16   PHA
82:8393   8  16   PLB               ; Use bank $7E for the linked flag.
82:8394   8  16   STZ $0000,X       ; Clear one byte at $7E:0000 + X, allowing the linked placement to be scanned again.
82:8397   8  16   PLB               ; Restore the previous DB.
82:8398   8  16   REP #$20          ; Widen A for the following three word stores.
82:839A  16  16   STZ $00           ; Clear slot +$00 and +$01, including the initialization latch.
82:839C  16  16   STZ $02           ; Clear +$02 and +$03, including the axis latch.
82:839E  16  16   STZ $0E           ; Clear +$0E and +$0F. Coordinates, ID, parameter and link word remain in the inactive record.
82:83A0  16  16   SEP #$20          ; Restore byte A. Index width remains 16.
82:83A2   8  16   RTL               ; Return to $80:F631 on this marker path.
```

### 80:DD78

Placement copy after successful allocation. X is the 16-bit slot address, DB is $85 again after PLB at $80:DD77. The preceding admission code marks a five-byte WRAM reservation busy. The source record is seven bytes.

```asm
; Source    M   X   Instruction       Interpretation
80:DD78   8  16   LDY #$0001        ; Start reading the bank $85 source record at byte 1, after the type byte. Each of the 20 marker records has type byte $02.
80:DD7B   8  16   LDA ($18),Y       ; Read the low Y byte through the bank-relative source pointer.
80:DD7D   8  16   INY
80:DD7E   8  16   STA $0008,X       ; Store it at slot +$08.
80:DD81   8  16   LDA ($18),Y
80:DD83   8  16   INY
80:DD84   8  16   STA $0009,X       ; Store the high Y byte at +$09.
80:DD87   8  16   LDA ($18),Y
80:DD89   8  16   INY
80:DD8A   8  16   STA $000A,X       ; Copy source byte 3 to slot +$0A. The marker ID is $0B.
80:DD8D   8  16   LDA ($18),Y
80:DD8F   8  16   INY
80:DD90   8  16   STA $000B,X       ; Copy all eight bits of source byte 4 to slot +$0B.
80:DD93   8  16   LDA ($18),Y
80:DD95   8  16   INY
80:DD96   8  16   STA $0005,X       ; Store source byte 5 as the low X byte.
80:DD99   8  16   LDA ($18),Y
80:DD9B   8  16   AND #$1F          ; Remove the three high flag bits from source byte 6.
80:DD9D   8  16   STA $0006,X       ; Store the remaining five bits as the high X byte.
80:DDA0   8  16   INC $0000,X       ; Increment the newly allocated active byte. The first-free test required +$00 and +$01 both zero.
80:DDA3   8  16   REP #$20          ; Widen A before copying the placement link.
80:DDA5  16  16   LDA $14           ; Read the current five-byte reservation address from the scanner direct page.
80:DDA7  16  16   STA $000C,X       ; Store that word at slot +$0C for the $7E rearm path.
```

## Sources

- `docs/levels/native-event-handlers-source.json`
- `docs/levels/type2-runtime-coverage.md`
- `docs/levels/native-spatial-triggers.md`
- `docs/parity/native-code/x1/x1-checkpoint-loader.md`
- `docs/parity/native-code/x1/x1-camera-lock.md`
- `docs/parity/x1-intro/checkpoint-restart.md`
- `MegaEDXCore/MegaEDX/MMXCore.cs`
- `ROMExporter/MegaEDX/MMXCoreLoader.cs`
- `XSharp/Engine/IO/LevelEntityLoader.cs`
- `XSharp/Engine/Entities/Triggers/CheckpointTriggerOnce.cs`
- `XSharp.Tests/StreamedCheckpointTests.cs`
- `tools/parity/test_native_event_handlers.py`
- `XSharp.LevelSandbox/Assets/Levels/X1/00.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X1/04.xlevel`
- `tools/parity/test_x1_attract_edges.py`
- `tools/parity/native_attract_inputs.py`
- `docs/parity/native-code/x1/x1-shared-80e3df.md`

## Open questions

- XSharp routes matched markers through LevelEntityLoader and CheckpointTriggerOnce. Its OnThink checks current progression on every update. Native code checks it only when +$01 is zero. A stale marker could theoretically write an older index in the ROM. No recorded instance of that ordering is claimed.
- All 13 stage streams were read via the bank $85 word directory at $85:82C2. The parameters are $01 nine times, $02 eight times and $03, $04 and $C1 once each. No placed marker in these streams exercises past-Y or at-or-before-X. Their semantics follow from the instructions.
- The stage 1 records at $85:8697 and $85:869E share X = 4160 and point 1 but have different Y coordinates, 432 and 600. The X-side comparison ignores Y, while activation and retention can distinguish the two. Simultaneous residency was not tested.
- The placement path uses the first free record. checkpoint_trace in test_x1_attract_edges.py executes the real column scans for preceding indices 148 and 151 before 152. These occupy slots $1D08 and $1D18, leaving $1D28 for $0B. The test supplies sampled camera and player positions and runs ordinary passes. Other placements and intermediate motion are not reconstructed. The second marker at (4864,2666) is a separate artificial crossing from checkpoint one.
- Regression case. In the first Snes9x sample the right-edge step 7739 to 7745 at frame 13716 sets $7E:FCFA. The next event pass initializes the slot. At frames 14006 and 14007 camera X falls from 7698 to 7695. The marker passes from +318 to +321, freeing its reservation without a checkpoint write. A separate boundary test retains +319 and releases +320.
- The next approach from camera 7742 to 7744 at frame 14602 claims the same address, with initialization on the next visit. The observed player coordinates (8014,1359) then (8018,1359) at frames 14677..14678 straddle the strict threshold. The equality control at X=8016 retains the slot. X=8017 writes one and frees it. The playback header retains the original checkpoint zero even after the live checkpoint changes.
