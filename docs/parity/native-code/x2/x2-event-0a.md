# X2 — Unplaced camera lock with overlapping call targets

X2 USA, headerless LoROM SHA-1 637079014421563283CDED6AEAA0604597B2E33C. Type 2 ID $0A has a real veneer and a five-word state table. Player X at least 3840 arms the next visit. It requests a single camera origin at (3840, 1024), changes only the low transition-step byte and increments five scheduling flags. A separate state tests the actual camera for exact equality. The near-call operands resolve inside other bank-$01 instructions and a door dispatch table, so a complete successful transition is unproved. Re-extracting all 13 X2 packages reproduced the inventory exactly. No ID $0A appeared in 529 type 2 records across stages 0 through 12.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 2 slot DP | +$00 | 1 | Status byte. The standard pass at $00:D05E tests nonzero and the restricted pass at $00:D07F tests bit 7. The threshold writes $FF. | `01:FBFA` |
| Type 2 slot DP | +$01 | 1 | Phase stored as an even byte offset into the five-word table. Visible writes are $02, $04 and conditionally $06. | `01:FBD8`, `01:FBF6`, `01:FC1A`, `01:FC60` |
| WRAM | $09DD | 2 | Unsigned integer player X in pixels. The fractional byte at $09DC is ignored. | `01:FBEA` |
| WRAM | $1E6E | 2 | Requested minimum camera X in pixels, set to 3840. | `01:FC05` |
| WRAM | $1E70 | 2 | Requested maximum camera X in pixels, set to 3840. | `01:FC02` |
| WRAM | $1E78 | 2 | Requested minimum camera Y in pixels, set to 1024. | `01:FC0E` |
| WRAM | $1E7E | 2 | Requested maximum camera Y in pixels, set to 1024. | `01:FC0B` |
| WRAM | $1E62 | 2 | Camera boundary transition step word. Only the low byte is written here. The resulting word is two only when the old high byte was zero. | `01:FC15` |
| WRAM | $1E5D | 2 | Actual integer camera X. Compared for equality with $0F00. | `01:FC3A`, `01:FC3D` |
| WRAM | $1E60 | 2 | Actual integer camera Y. Compared for equality with $0400. | `01:FC42`, `01:FC45` |
| WRAM | $1F25..$1F29 | 5 | Five independent scheduler flags. Each is incremented as a byte before the calls. The conditional cleanup sequence contains five zero stores in byte mode. | `01:FC1C`, `01:FC1F`, `01:FC22`, `01:FC25`, `01:FC28`, `01:FC4F`, `01:FC52`, `01:FC55`, `01:FC58`, `01:FC5B` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F8AD` | `D8 FB 01` | encoded | `01:FBD8` | `80:F8AC` | ID $0A veneer long-call operand. Its three bytes select program bank $01. |
| `01:FBDE` | `E8 FB` | `01` | `01:FBE8` | `01:FBDA` | Phase $00 checks the player's X threshold. |
| `01:FBE0` | `FD FB` | `01` | `01:FBFD` | `01:FBDA` | Phase $02 writes requested limits and scheduling flags. |
| `01:FBE2` | `38 FC` | `01` | `01:FC38` | `01:FBDA` | Phase $04 compares the current camera coordinates. |
| `01:FBE4` | `63 FC` | `01` | `01:FC63` | `01:FBDA` | Phase $06 goes directly to RTS. |
| `01:FBE6` | `63 FC` | `01` | `01:FC63` | `01:FBDA` | Phase $08 aliases phase $06. No local transition to $08 is visible. |
| `01:FC2C` | `64 DC` | `01` | `01:DC64` | `01:FC2B` | Encoded JSR destination in an overlapping instruction stream. The $01:DC54 sequence uses this byte as a store operand. Inside the item at `01:DC63`. |
| `01:FC2F` | `F6 DD` | `01` | `01:DDF6` | `01:FC2E` | Encoded JSR into the operand of the stage load in the hatch restoration routine. Inside the item at `01:DDF5`. |
| `01:FC32` | `E9 DE` | `01` | `01:DEE9` | `01:FC31` | Encoded JSR into a store operand in the hatch opening routine. Inside the item at `01:DEE8`. |
| `01:FC35` | `05 DF` | `01` | `01:DF05` | `01:FC34` | Encoded JSR into the hatch cell sequence. The normal caller provides a larger direct-page record. |
| `01:FC4D` | `9C DC` | `01` | `01:DC9C` | `01:FC4C` | Encoded JSR into the high byte of the second hatch dispatch word. No callable entry is established. Inside the item at `01:DC9B`. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:F8AC

Enter the type 2 handler through the ROM veneer.

```asm
; Source    M   X   Instruction       Interpretation
80:F8AC   8   8   JSL $01FBD8       ; The little-endian word at $80:F838 + 2 * $0A = $80:F84C is $F8AC. The $00 bank mirror has the same bytes. Both slot passes select byte A and indexes before dispatch.
80:F8B0   8   8   RTS               ; The handler returns long to this near return. RTS is independent of accumulator width.
```

### 01:FBD8

Dispatch on the slot phase as a raw byte offset.

```asm
; Source    M   X   Instruction       Interpretation
01:FBD8   8   8   LDX $01           ; DP is one of sixteen $10-byte slots at $1D18..$1E08. Read phase +$01 with X8.
01:FBDA   8   8   JSR ($FBDE,X)     ; Five bank-$01 words occupy $FBDE..$FBE7. Offsets $00,$02,$04,$06,$08 are aligned. The instruction does not check bounds.
01:FBDD   8   8   RTL               ; Return to the veneer. A can be wide on a failed camera comparison. RTL consumes no immediate operand.
```

### 01:FBE8

Wait for player integer X to reach the fixed threshold.

```asm
; Source    M   X   Instruction       Interpretation
01:FBE8   8   8   REP #$20          ; Widen the accumulator only.
01:FBEA  16   8   LDA $09DD         ; Read the player's integer X word. The marker position and its parameter are not inputs to this comparison.
01:FBED  16   8   CMP #$0F00        ; Unsigned threshold $0F00 is 3840 pixels.
01:FBF0  16   8   SEP #$20          ; Restore byte A without disturbing comparison carry.
01:FBF2   8   8   BCC $01:FBFC      ; Below threshold return without changing phase or status. Equality arms the request.
01:FBF4   8   8   LDA #$02
01:FBF6   8   8   STA $01           ; Schedule phase $02 on the next eligible dispatch.
01:FBF8   8   8   LDA #$FF
01:FBFA   8   8   STA $00           ; Write $FF to the slot status, making it eligible in both the nonzero and sign-bit passes.
01:FBFC   8   8   RTS               ; Return to the outer RTL. No fall-through to the camera writes.
```

### 01:FBFD

Request a point camera lock and increment the scheduling flags.

```asm
; Source    M   X   Instruction       Interpretation
01:FBFD   8   8   REP #$20          ; Use word A for all four requested limits.
01:FBFF  16   8   LDA #$0F00
01:FC02  16   8   STA $1E70         ; Set requested maximum X to $0F00.
01:FC05  16   8   STA $1E6E         ; Set requested minimum X to the same value.
01:FC08  16   8   LDA #$0400
01:FC0B  16   8   STA $1E7E         ; Set requested maximum Y to $0400.
01:FC0E  16   8   STA $1E78         ; Set requested minimum Y to the same value.
01:FC11  16   8   SEP #$20          ; Switch to byte stores and increments.
01:FC13   8   8   LDA #$02
01:FC15   8   8   STA $1E62         ; Only $1E62 receives two. The high byte at $1E63 is preserved.
01:FC18   8   8   LDA #$04
01:FC1A   8   8   STA $01           ; Commit phase $04 before making any near calls.
01:FC1C   8   8   INC $1F25         ; Increment the first scheduler flag in place. All five increments wrap as bytes.
01:FC1F   8   8   INC $1F26         ; Increment the flag tested at $00:CECA.
01:FC22   8   8   INC $1F27         ; Increment the flag tested at $00:CE92.
01:FC25   8   8   INC $1F28         ; Increment the flag tested at $00:CED7.
01:FC28   8   8   INC $1F29         ; Increment the fifth flag, tested at $00:CF2F.
01:FC2B   8   8   JSR $DC64         ; Near call uses bank $01. Its target $DC64 is also the low operand byte of STZ $1F2A at $01:DC63.
```

### 01:FC2E

Second encoded near call, conditional on the first return.

```asm
; Source    M   X   Instruction       Interpretation
01:FC2E   8   8   JSR $DDF6         ; $01:DDF6 lies inside LDA $1FAD at $01:DDF5 on the hatch restoration path beginning at $01:DDF3.
```

### 01:FC31

Identify the third near-call destination without assuming a return.

```asm
; Source    M   X   Instruction       Interpretation
01:FC31   8   8   JSR $DEE9         ; $01:DEE9 is the low operand byte of the upper-right cell's STA $0000 at $01:DEE8 in the hatch opening code.
```

### 01:FC34

Record the remaining conditional tail of phase $02.

```asm
; Source    M   X   Instruction       Interpretation
01:FC34   8   8   JSR $DF05         ; $01:DF05 is an instruction boundary within the lower-left cell write. The regular hatch path reaches it with word A and uses +$1A outside this event's $10-byte slot.
01:FC37   8   8   RTS               ; A near return is encoded here. There is no evidence all calls return to it.
```

### 01:FC38

Check the actual camera coordinates for exact equality.

```asm
; Source    M   X   Instruction       Interpretation
01:FC38   8   8   REP #$20          ; Force word A before both comparisons.
01:FC3A  16   8   LDA $1E5D         ; Read actual integer X.
01:FC3D  16   8   CMP #$0F00
01:FC40  16   8   BNE $01:FC62      ; Any X other than $0F00 immediately returns at $FC62 with word A.
01:FC42  16   8   LDA $1E60         ; Read actual integer Y only when X matches.
01:FC45  16   8   CMP #$0400
01:FC48  16   8   BNE $01:FC62      ; Any Y other than $0400 takes the same word-mode return.
01:FC4A  16   8   SEP #$20          ; Only the exact match restores byte A locally.
01:FC4C   8   8   JSR $DC9C         ; The near call targets the high byte of the $DCD1 pointer at $01:DC9B in the hatch table. Its return and post-call widths are unknown.
```

### 01:FC4F

Conditional cleanup bytes assuming a byte-mode return.

```asm
; Source    M   X   Instruction       Interpretation
01:FC4F   8   8   STZ $1F25         ; Under M8 these five stores clear the flags outright, without reversing the previous increments arithmetically.
01:FC52   8   8   STZ $1F26         ; Clear the second flag.
01:FC55   8   8   STZ $1F27         ; Clear the third flag.
01:FC58   8   8   STZ $1F28         ; Clear the fourth flag.
01:FC5B   8   8   STZ $1F29         ; Clear the fifth flag. No restoration of previous camera requests appears here.
01:FC5E   8   8   LDA #$06
01:FC60   8   8   STA $01           ; The encoded next phase is $06. This store does not free the slot.
```

### 01:FC62

Shared return shown for the two mismatch branches.

```asm
; Source    M   X   Instruction       Interpretation
01:FC62  16   8   RTS               ; RTS has the same encoding in either width. The slot walkers reestablish word A at $00:D071 and $00:D092 after dispatch.
```

### 01:FC63

Shared no-operation phase.

```asm
; Source    M   X   Instruction       Interpretation
01:FC63   8   8   RTS               ; Both $06 and $08 return immediately. There is no local status clear, distance test or retirement call.
```

## Sources

- `docs/levels/native-event-handlers-source.json`
- `docs/levels/type2-runtime-coverage.md`
- `docs/levels/native-spatial-triggers.md`
- `tools/parity/extract_native_event_handlers.py`
- `MegaEDXCore/Research/mmx2-usa-runtime.json`
- `MegaEDXCore/Research/mmx2-intro-hatch.json`
- `docs/bosses/review/x2-intro-door/Logic.md`
- `XSharp/Engine/Entities/NativeCameraBoundsControl.cs`
- `ROMExporter/MegaEDX/MMXCoreLoader.cs`

## Open questions

- No runtime activation, completion or retirement was observed. The package inventory contains no placement. The three direct long calls to allocator $00:DACB at $01:FB0E, $01:FE32 and $04:DC3A initialize IDs $03, $1B and $06 respectively. This does not exclude an indirect or prebuilt slot.
- The state-$02 and state-$04 near calls use program bank $01. Four operands coincide with bytes inside instructions or a pointer table. The fifth enters the middle of an existing hatch update. These are operand findings only. No callable ABI, later call execution, successful cleanup or intended replacement destinations have been inferred.
- The instructions following those calls are decoded conditionally. The clears and phase write after $01:FC4C assume a return with byte A, which cannot be established from the table-byte destination. The mismatch path is independently verifiable and returns with word A.
- NativeCameraBoundsControl tracks requested and effective bounds separately and reads the step word at $1E62. That shared model does not establish a dedicated implementation of this unplaced controller. No XSharp parity or gameplay result is claimed.
