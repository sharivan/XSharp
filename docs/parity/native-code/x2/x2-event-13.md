# X2 — One-time eligibility check and camera lock past the event X

X2 USA, SHA-1 637079014421563283cded6aeaa0604597b2e33c. Of the 35 type 2 words only selector $13 calls $01:FCB2. The $80 dispatcher and veneer addresses use the LoROM mirror of bank $00. Dispatch sets eight-bit A and indexes with D at the current 16-byte slot. On the first update a zero +$01 is incremented and $1FC3 bit $40 must be set. Later updates skip this test. Whenever the unsigned player X exceeds event X, the routine copies current camera X and Y into both requested limits per axis, increments $1F36 and clears the slot. This path precedes culling and requires no crossing history, Y test or +$0B parameter. Equality still waits. Only an out-of-window wait clears the optional backing latch. The immediate return and direct cleanup keep byte indexes. The external-latch helper returns with word indexes, so the veneer RTS and the dispatcher arithmetic show the ordinary byte-index path until SEP normalizes both paths.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 2 slot at D, stride $10 | +$00 | 1 | Activation flag. The regular pass accepts any nonzero byte and the sign-filtered pass requires bit seven. Word cleanup clears activation and the initialization byte together. | `80:D066`, `80:D087`, `00:DB5E` |
| Type 2 slot at D, stride $10 | +$01 | 1 | Initialization latch. Zero increments to one before testing the global condition. Nonzero bypasses that condition until the slot is cleared. | `01:FCB2`, `01:FCB6`, `00:DB5E` |
| Type 2 slot at D, stride $10 | +$02 | 2 | Additional local state word cleared by either retirement path. No interpretation of the bytes is needed by this handler. | `00:DB60` |
| Type 2 slot at D, stride $10 | +$05 | 2 | Integer event X in pixels. This is the strict horizontal activation threshold and also the horizontal culling coordinate. | `01:FCC5`, `00:D816` |
| Type 2 slot at D, stride $10 | +$08 | 2 | Integer event Y in pixels, used only in the waiting-path retention check. It does not gate firing. | `00:D825` |
| Type 2 slot at D, stride $10 | +$0A | 1 | Event selector. The dispatcher doubles this byte to index the program-bank word table. Selector $13 gives offset $26. | `80:D06A`, `80:D08B` |
| Type 2 slot at D, stride $10 | +$0C | 2 | Optional word address of an activation byte in bank $7E. Null skips the external clear. Direct cleanup at $00:DB5C never reads this field. | `00:DB4F`, `00:DB58` |
| Type 2 slot at D, stride $10 | +$0E | 2 | Trailing word cleared by local cleanup. Its earlier contents have no effect on this handler. | `00:DB62` |
| Player at $09D8 | +$05 | 2 | Current integer player X at $09DD. The comparison is unsigned and does not sample a previous X. | `01:FCC7` |
| Low WRAM | $1FC3 | 1 | Bit $40 permits initial admission. This is the high byte of the packed resource word at $1FB8 + $0A. Its gameplay meaning is not assumed from the bit position alone. | `01:FCB8`, `01:FCBB` |
| Low WRAM | $1E5D | 2 | Current camera X in pixels. Captured for both requested horizontal limits on firing and subtracted for culling while waiting. | `01:FCCC`, `00:D818` |
| Low WRAM | $1E60 | 2 | Current camera Y in pixels, captured for both requested vertical limits and used for the vertical retention check. | `01:FCD5`, `00:D827` |
| Low WRAM | $1E70 | 2 | Requested maximum camera X, written before the minimum. | `01:FCCF` |
| Low WRAM | $1E6E | 2 | Requested minimum camera X. The pair becomes equal to the current camera X. | `01:FCD2` |
| Low WRAM | $1E7E | 2 | Requested maximum camera Y, written before the minimum. | `01:FCD8` |
| Low WRAM | $1E78 | 2 | Requested minimum camera Y. The pair becomes equal to the current camera Y. | `01:FCDB` |
| Low WRAM | $1F36 | 1 | Shared control and completion gate. The handler increments the byte after all four camera writes. Other X2 routines test this byte to suppress control or charging. | `01:FCE0` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F85E` | `D5 F8` | `80` | `80:F8D5` | `80:D06E` | Entry $13 of 35 consecutive little-endian program-bank words. Offset $26 from $80:F838. The sign-filtered pass at $80:D08F uses the same entry. Bank $00 is a LoROM mirror of these addresses. |
| `80:F8D6` | `B2 FC 01` | encoded | `01:FCB2` | `80:F8D5` | Only matching long-call veneer among the 35 X2 type 2 directory entries. |
| `01:FCC0` | `5C DB 00` | encoded | `00:DB5C` | `01:FCBF` | Local cleanup after a failed initial condition. |
| `01:FCE4` | `5C DB 00` | encoded | `00:DB5C` | `01:FCE3` | Local cleanup immediately after firing. |
| `01:FCEA` | `13 D8 00` | encoded | `00:D813` | `01:FCE9` | Shared padded camera window. |
| `01:FCF0` | `4B DB 00` | encoded | `00:DB4B` | `01:FCEF` | Off-screen exit also clears the optional backing byte. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:D813

Camera-relative culling uses unsigned comparisons on wrapped word differences.

```asm
; Source    M   X   Instruction       Interpretation
00:D813   8   8   REP #$20          ; Widen A but preserve the caller index width.
00:D815  16   8   SEC
00:D816  16   8   LDA $05
00:D818  16   8   SBC $1E5D         ; Subtract the camera X from local integer X.
00:D81B  16   8   CLC
00:D81C  16   8   ADC #$0040        ; Bias by 64 pixels, discarding any previous carry.
00:D81F  16   8   CMP #$0180        ; Unsigned limit 384 accepts relative X from -64 through +319.
00:D822  16   8   BCS $00:D831      ; Too far on X immediately returns carry set and skips Y.
00:D824  16   8   SEC
00:D825  16   8   LDA $08
00:D827  16   8   SBC $1E60         ; Subtract the current camera Y from local integer Y.
00:D82A  16   8   CLC
00:D82B  16   8   ADC #$0040        ; Use the same 64-pixel bias on the vertical axis.
00:D82E  16   8   CMP #$0160        ; Unsigned limit 352 accepts relative Y from -64 through +287.
00:D831  16   8   SEP #$20          ; Restore byte A without modifying comparison carry.
00:D833   8   8   RTL               ; Carry clear requires both coordinates in range.
```

### 00:DB4B

Rearm the backing activation byte on out-of-window retirement.

```asm
; Source    M   X   Instruction       Interpretation
00:DB4B   8   8   SEP #$20          ; Force byte stores.
00:DB4D   8   8   REP #$10          ; Use word indexes for the external address.
00:DB4F   8  16   LDX $0C           ; Load the optional latch offset from local +$0C.
00:DB51   8  16   BEQ $00:DB5C      ; Null skips the external write and enters local cleanup.
00:DB53   8  16   PHB               ; Save the original data bank.
00:DB54   8  16   LDA #$7E
00:DB56   8  16   PHA
00:DB57   8  16   PLB               ; Temporarily use bank $7E.
00:DB58   8  16   STZ $0000,X       ; Clear one byte at $7E:0000 plus X.
00:DB5B   8  16   PLB               ; Restore DBR before falling through to local cleanup.
```

### 00:DB5C

Clear the local activation and state words without touching the external latch.

```asm
; Source    M   X   Instruction       Interpretation
00:DB5C   8   8   REP #$20          ; Widen A only. The direct jumps can arrive with byte indexes and the latch path with word indexes.
00:DB5E  16   8   STZ $00           ; Clear local +$00 and +$01, including the initialization byte.
00:DB60  16   8   STZ $02           ; Clear local +$02 and +$03.
00:DB62  16   8   STZ $0E           ; Clear local +$0E and +$0F. Coordinate and pointer words are untouched.
00:DB64  16   8   SEP #$20          ; Narrow A while leaving the incoming index width unchanged.
00:DB66   8   8   RTL               ; Return to the long-call veneer.
```

### 01:FCB2

Check a persistent condition once when this slot starts.

```asm
; Source    M   X   Instruction       Interpretation
01:FCB2   8   8   LDA $01           ; Read the slot-local initialization byte.
01:FCB4   8   8   BNE $01:FCC3      ; Any nonzero value skips the global bit test for this update.
01:FCB6   8   8   INC $01           ; Increment zero to one before checking the gate.
01:FCB8   8   8   LDA $1FC3         ; Read one byte at $1FC3.
01:FCBB   8   8   AND #$40          ; Mask only bit six.
01:FCBD   8   8   BNE $01:FCC3      ; A set bit permits the threshold test on this same update.
01:FCBF   8   8   JML $00DB5C       ; An absent bit retires the local record directly. This path does not clear its external latch.
```

### 01:FCC3

Compare integer positions, then lock camera coordinates and advance the shared gate.

```asm
; Source    M   X   Instruction       Interpretation
01:FCC3   8   8   REP #$20          ; Use word A for integer positions and each camera copy.
01:FCC5  16   8   LDA $05           ; Read event X, not a delta from the previously sampled player position.
01:FCC7  16   8   CMP $09DD         ; Compare the event against the current player integer X.
01:FCCA  16   8   BCS $01:FCE7      ; Unsigned event X greater than or equal to player X continues waiting. Equality does not fire.
01:FCCC  16   8   LDA $1E5D         ; Capture the current horizontal camera coordinate.
01:FCCF  16   8   STA $1E70         ; Set requested maximum X to current camera X.
01:FCD2  16   8   STA $1E6E         ; Set requested minimum X to that same value.
01:FCD5  16   8   LDA $1E60         ; Capture the current vertical camera coordinate.
01:FCD8  16   8   STA $1E7E         ; Set requested maximum Y to current camera Y.
01:FCDB  16   8   STA $1E78         ; Set requested minimum Y to the same value.
01:FCDE  16   8   SEP #$20          ; Narrow A before changing the global byte.
01:FCE0   8   8   INC $1F36         ; Increment modulo 256. A preexisting nonzero value is not rejected.
01:FCE3   8   8   JML $00DB5C       ; Retire the local slot without rearming its external latch.
```

### 01:FCE7

Only the waiting path checks the camera-relative activation window.

```asm
; Source    M   X   Instruction       Interpretation
01:FCE7  16   8   SEP #$20          ; Enter from the word comparison and return A to byte width.
01:FCE9   8   8   JSL $00D813       ; Check both axes against a padded camera window.
01:FCED   8   8   BCC $01:FCF3      ; Carry clear keeps this slot alive.
01:FCEF   8   8   JML $00DB4B       ; Outside the window, clear the external latch if present and then retire locally.
```

### 01:FCF3

Continue waiting on a later update.

```asm
; Source    M   X   Instruction       Interpretation
01:FCF3   8   8   RTL               ; Return with the local initialization byte already nonzero.
```

### 80:D05E

Normal type 2 dispatch in the $80 LoROM mirror.

```asm
; Source    M   X   Instruction       Interpretation
80:D05E   8   8   REP #$20          ; Use word A to prepare D. The entry width shown is the byte caller convention.
80:D060  16   8   LDA #$1D18        ; The first of sixteen local records begins at $1D18.
80:D063  16   8   TCD               ; Select the current event as the direct page.
80:D064  16   8   SEP #$30          ; Force eight-bit accumulator and indexes before reading any record.
80:D066   8   8   LDA $00
80:D068   8   8   BEQ $80:D071      ; Zero skips this iteration.
80:D06A   8   8   LDA $0A           ; Read the event selector from the slot.
80:D06C   8   8   ASL A             ; Double the byte for a word-table offset. Selector $13 produces $26.
80:D06D   8   8   TAX
80:D06E   8   8   JSR ($F838,X)     ; Index the program-bank directory at $F838. Entry $13 uses word $F8D5 at $F85E.
80:D071   8   8   REP #$21          ; Clear carry and widen A. The index width can differ after a release helper, but no index is used before the next SEP.
80:D073  16   8   TDC
80:D074  16   8   ADC #$0010        ; Advance by sixteen bytes.
80:D077  16   8   CMP #$1E18        ; $1E18 is the exclusive pool end.
80:D07A  16   8   BCC $80:D063      ; Repeat until all sixteen addresses have been considered.
80:D07C  16   8   SEP #$30          ; Normalize both widths before returning.
80:D07E   8   8   RTS
```

### 80:D07F

Alternate pass dispatches only records with the high activation bit set.

```asm
; Source    M   X   Instruction       Interpretation
80:D07F   8   8   REP #$20          ; Use a word to initialize D.
80:D081  16   8   LDA #$1D18
80:D084  16   8   TCD               ; Install this record as D.
80:D085  16   8   SEP #$30          ; Select byte widths before examining the slot.
80:D087   8   8   LDA $00
80:D089   8   8   BPL $80:D092      ; Skip all +$00 values with bit $80 clear, including zero.
80:D08B   8   8   LDA $0A
80:D08D   8   8   ASL A             ; Double the same selector as the regular pass.
80:D08E   8   8   TAX
80:D08F   8   8   JSR ($F838,X)     ; Use the identical table word and veneer on selector $13.
80:D092   8   8   REP #$21          ; Widen A and clear carry even after a helper that returned with wide indexes.
80:D094  16   8   TDC
80:D095  16   8   ADC #$0010        ; Advance by the same $10-byte stride.
80:D098  16   8   CMP #$1E18
80:D09B  16   8   BCC $80:D084      ; Continue while the address is below $1E18.
80:D09D  16   8   SEP #$30          ; Restore both byte widths.
80:D09F   8   8   RTS
```

### 80:F8D5

Type 2 selector $13 calls the handler in bank $01.

```asm
; Source    M   X   Instruction       Interpretation
80:F8D5   8   8   JSL $01FCB2       ; Call the event with its local record in D.
80:F8D9   8   8   RTS               ; The long return lands here. RTS resumes the dispatcher.
```

## Sources

- `docs/levels/native-event-handlers-source.json`
- `docs/levels/native-event-handlers.md`
- `docs/levels/type2-runtime-coverage.md`
- `docs/parity/native-code/x2/x2-checkpoint-loader.md`
- `docs/parity/native-code/x2/x2-proximity.md`
- `ROMExporter/MegaEDX/MMXCoreLoader.cs`
- `XSharp/Engine/IO/LevelEntityLoader.cs`
- `docs/levels/x2-event-review.md`
- `docs/parity/native-code/x2/x2-dynamic-trigger.md`
- `docs/parity/native-code/x2/x2-weapon-slots.md`

## Open questions

- All thirteen X2 events/native.json arrays were inspected. Their 529 type 2 placements cover 17 selectors and include zero $13 rows. The type 2 export switch in MMXCoreLoader.cs has a generic camera-lock case for $00 and no $13 branch. No dedicated $13 route was identified in LevelEntityLoader.cs. This is a dormant handler in those streams and does not establish a missed event in a playable stage.
- The three direct JSL calls to the type 2 allocator at $00:DACB found at $01:FB0E, $01:FE32 and $04:DC3A write selectors $03, $1B and $06 respectively. This limited check cannot exclude indirect creation or a later selector rewrite. No stage activation or external-latch lifetime was observed dynamically.
- The bit test is exact. The reason for requiring $1FC3 bit six and the downstream interpretation of the incremented $1F36 remain open. These are requested camera limits. The update that applies them to effective bounds is outside this handler. No emulator run, host execution or frame comparison was performed.
