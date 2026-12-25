# X2 — Opening-stage controller batch and slot retry

Static X2 USA review, SHA-1 637079014421563283CDED6AEAA0604597B2E33C. Two type 2 ID $05 markers appear in stage 00. Native index 20 at $29:D48B has (4560, 640), parameter $00 and packed flags 0. Index 34 at $29:D4F8 has (5472, 832), parameter $00 and packed flags 4, including the end-of-column bit. These were the only matches across 13 packaged X2 native streams. Camera admission supplies a 16-byte parent slot. The first visit snapshots twice the number of other occupied ID $03 slots. The next visit attempts consecutive selectors below six in steps of two, without recounting or checking which selectors already exist. Each success is retained immediately. Allocation failure preserves the cursor for the next visit. Completion selects state $04 and only a later dispatch releases the parent. The constructor itself never compares player coordinates and never reads its source parameter.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Parent type 2 direct page | +$00 | 1 | Active byte tested by the ordinary dispatch loop. The allocator and ID counter test this and the state together as a word. | `00:D066`, `00:DAD0`, `08:DE52`, `00:DB5E` |
| Parent type 2 direct page | +$01 | 1 | Main state expressed as a raw byte offset into a three-word table. Zero snapshots occupancy, two emits children and four releases this parent. | `01:FAE6`, `01:FB01`, `01:FB42`, `00:DB5E` |
| Parent type 2 direct page | +$02 | 2 | Subordinate state bytes cleared on release. | `00:DB60` |
| Parent type 2 direct page | +$05 | 2 | Integer marker X in pixels. Passed to each child unchanged. | `01:FB2E`, `01:FB30` |
| Parent type 2 direct page | +$08 | 2 | Integer marker Y in pixels. Passed to each child unchanged. | `01:FB33`, `01:FB35` |
| Parent type 2 direct page | +$0A | 1 | Outer ID normally $05. Temporarily $03 while the helper compares other records using the caller ID. | `00:D06A`, `01:FAF3`, `08:DE5C`, `01:FAFB` |
| Parent type 2 direct page | +$0C | 2 | Optional address of the camera row in WRAM bank $7E. Release clears the referenced status byte when the offset is nonzero. | `00:DB4F`, `00:DB51`, `00:DB58` |
| Parent type 2 direct page | +$0E | 1 | Initially twice the number of other nonempty ID $03 slots. Then the next child selector. Updated only after successful allocation. Reaching six or greater ends the batch. | `01:FAFD`, `01:FB08`, `01:FB0C`, `01:FB1E`, `01:FB3A`, `01:FB3C`, `00:DB62` |
| Allocated type 2 child at X | +$00 | 1 | Written as 1 after the first-free helper returns. The helper itself only locates the slot. | `01:FB16`, `00:DAFF` |
| Allocated type 2 child at X | +$01 | 3 | Three separate zero stores initialize the dispatch states of the child. | `01:FB23`, `01:FB26`, `01:FB29` |
| Allocated type 2 child at X | +$05 | 2 | Child integer X copied from the constructor position, independent of selector. | `01:FB30` |
| Allocated type 2 child at X | +$08 | 2 | Child integer Y copied from the constructor position, independent of selector. | `01:FB35` |
| Allocated type 2 child at X | +$0A | 1 | Event ID $03, routed through its own type 2 handler when scheduled. | `01:FB1B`, `08:DE59` |
| Allocated type 2 child at X | +$0B | 1 | Child selector $00, $02 or $04. It is determined by the saved cursor, with no scan of existing selectors. | `01:FB1E`, `01:FB20` |
| Absolute low RAM mirror | +$0000 | 32 | Scratch array for up to sixteen matched addresses, two bytes each. The self address is written at the current Y and excluded by suppressing the increment. Only the Y-byte prefix counts other slots. | `08:DE4C`, `08:DE63`, `08:DE6D`, `08:DE6F` |
| Absolute low RAM mirror | +$002C | 2 | Scratch copy of the caller direct-page base for comparing X against self. | `08:DE66`, `08:DE67`, `08:DE6A` |
| Absolute low RAM mirror | +$1D18 | 256 | Sixteen records of 16 bytes, ending immediately before $1E18. The shared count and free search both examine the leading word. | `08:DE4F`, `08:DE73`, `08:DE77`, `00:DACD`, `00:DAD7`, `00:DADB` |
| WRAM $7E plus parent link | +$00 | 1 | Linked status byte. A zero write permits subsequent admission if the reader visits this marker again and finds a free slot. | `00:DB51`, `00:DB58` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F842` | `97 F8` | `80` | `80:F897` | `00:D06E` | ID $05 near word at directory +$0A in the recorded $80 mirror. The ordinary bank-$00 pass uses the identical $00:F842 word and calls $00:F897. |
| `80:F898` | `E6 FA 01` | encoded | `01:FAE6` | `80:F897` | Long call from the event $05 veneer to the constructor. |
| `01:FAEB` | `F1 FA` | `01` | `01:FAF1` | `01:FAE8` | Local state $00. First of three words selected by the raw even offset in X. |
| `01:FAED` | `04 FB` | `01` | `01:FB04` | `01:FAE8` | Local state $02. Begin or resume the allocation loop. |
| `01:FAEF` | `47 FB` | `01` | `01:FB47` | `01:FAE8` | Local state $04. Release the parent through the common teardown. |
| `01:FAF6` | `4A DE 08` | encoded | `08:DE4A` | `01:FAF5` | Count the other occupied type 2 slots whose ID matches the temporary ID. |
| `01:FB0F` | `CB DA 00` | encoded | `00:DACB` | `01:FB0E` | Select the first empty record on each allocation attempt. |
| `01:FB48` | `4B DB 00` | encoded | `00:DB4B` | `01:FB47` | Long tail jump to the release path that checks for a linked camera event. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:D064

Ordinary type 2 slot dispatch with the current record in D.

```asm
; Source    M   X   Instruction       Interpretation
00:D064  16   8   SEP #$30          ; Force both widths to eight bits before the handler. The preceding TCD has installed the slot base. Incoming index width can also be 16 on a repeated iteration.
00:D066   8   8   LDA $00
00:D068   8   8   BEQ $00:D071      ; Skip an inactive slot by testing only its leading byte.
00:D06A   8   8   LDA $0A           ; The outer selector is the slot ID, independent of local state.
00:D06C   8   8   ASL A             ; Multiply ID $05 by two to obtain byte offset $0A.
00:D06D   8   8   TAX
00:D06E   8   8   JSR ($F838,X)     ; Read a near word in the running program bank at $F838 + X. The bank-$00 and bank-$80 LoROM views alias the same bytes.
```

### 00:D071

Return from a normal constructor visit and advance in address order.

```asm
; Source    M   X   Instruction       Interpretation
00:D071   8   8   REP #$21          ; Clear carry and use 16-bit A. The retirement path can return with wide X, which does not change this arithmetic.
00:D073  16   8   TDC
00:D074  16   8   ADC #$0010        ; Step the current direct-page base by one 16-byte record.
00:D077  16   8   CMP #$1E18
00:D07A  16   8   BCC $00:D063      ; Repeat through $00:D063 for every address below the exclusive end $1E18.
00:D07C  16   8   SEP #$30          ; Restore byte registers at the end of the pass.
00:D07E   8   8   RTS
```

### 80:F897

ID $05 veneer at the recorded ROM mirror.

```asm
; Source    M   X   Instruction       Interpretation
80:F897   8   8   JSL $01FAE6       ; Enter bank $01 with byte A and X/Y and the admitted slot in D.
80:F89B   8   8   RTS               ; Return to the slot scanner. States $00 and $02 return narrow. The release tail leaves 16-bit indexes, which do not affect RTS.
```

### 01:FAE6

Select one of three constructor states.

```asm
; Source    M   X   Instruction       Interpretation
01:FAE6   8   8   LDX $01           ; Load the state byte directly as a byte offset. The observed writers select 0, 2 or 4.
01:FAE8   8   8   JMP ($FAEB,X)     ; Jump through the bank-$01 word table at $FAEB without a second multiply or bounds check.
```

### 01:FAF1

State $00 counts existing children once and defers allocation.

```asm
; Source    M   X   Instruction       Interpretation
01:FAF1   8   8   LDA #$03
01:FAF3   8   8   STA $0A           ; Temporarily identify the parent as $03 so the shared counter matches the desired child class.
01:FAF5   8   8   JSL $08DE4A       ; Count other matching slots. The helper excludes the current direct-page address and returns Y in two-byte steps.
01:FAF9   8   8   LDA #$05
01:FAFB   8   8   STA $0A           ; Restore ID $05 before the next outer dispatch.
01:FAFD   8   8   STY $0E           ; Store the low byte of Y as the next selector. Three existing matches already yield six.
01:FAFF   8   8   LDA #$02
01:FB01   8   8   STA $01           ; Advance to state $02.
01:FB03   8   8   RTL               ; End the initialization visit without allocating.
```

### 01:FB04

State $02 allocates as many remaining children as there are free slots.

```asm
; Source    M   X   Instruction       Interpretation
01:FB04   8   8   SEP #$20          ; Select byte A explicitly.
01:FB06   8   8   REP #$10          ; Use 16-bit indexes to address full slot bases. Repeated iterations restart at $01:FB08.
01:FB08   8  16   LDA $0E
01:FB0A   8  16   CMP #$06
01:FB0C   8  16   BCS $01:FB40      ; An unsigned cursor of six or more completes the batch before any free-slot request.
01:FB0E   8  16   JSL $00DACB       ; Request the first slot whose leading word is zero. The allocator returns byte A and word X/Y.
01:FB12   8  16   BNE $01:FB44      ; Z clear skips the state change. The cursor and previously allocated children survive the failed attempt.
01:FB14   8  16   LDA #$01
01:FB16   8  16   STA $0000,X       ; Publish active byte 1 in the selected record. D still names the parent.
01:FB19   8  16   LDA #$03
01:FB1B   8  16   STA $000A,X       ; Set child event ID $03 for its own later dispatch.
01:FB1E   8  16   LDA $0E
01:FB20   8  16   STA $000B,X       ; Copy the current selector, not the source parameter, into child +$0B.
01:FB23   8  16   STZ $0001,X       ; Start the child at main state zero.
01:FB26   8  16   STZ $0002,X       ; Clear the first subordinate state byte.
01:FB29   8  16   STZ $0003,X       ; Clear the second subordinate state byte.
01:FB2C   8  16   REP #$20          ; Use word loads and stores for both integer coordinates.
01:FB2E  16  16   LDA $05
01:FB30  16  16   STA $0005,X       ; Copy integer marker X to the child, leaving offset +$04 unchanged.
01:FB33  16  16   LDA $08
01:FB35  16  16   STA $0008,X       ; Copy integer marker Y to the child, leaving +$07 unchanged.
01:FB38  16  16   SEP #$20          ; Narrow A before the cursor updates.
01:FB3A   8  16   INC $0E           ; Increment only the parent cursor byte.
01:FB3C   8  16   INC $0E           ; The second increment advances one selector step.
01:FB3E   8  16   BRA $01:FB08      ; Attempt the next child immediately in this same visit.
```

### 01:FB40

Mark a completed batch for retirement.

```asm
; Source    M   X   Instruction       Interpretation
01:FB40   8  16   LDA #$04
01:FB42   8  16   STA $01           ; Record state $04. Even if no child was needed, retirement is deferred until a later dispatch.
```

### 01:FB44

Shared return after completion or a full pool.

```asm
; Source    M   X   Instruction       Interpretation
01:FB44   8  16   SEP #$10          ; Restore narrow indexes without changing the pending cursor or any child.
01:FB46   8   8   RTL
```

### 01:FB47

State $04 releases the constructor.

```asm
; Source    M   X   Instruction       Interpretation
01:FB47   8   8   JML $00DB4B       ; Tail-call the shared linked-event release. Its RTL returns to the original veneer.
```

### 08:DE4A

Count other same-ID slots in the shared type 2 pool.

```asm
; Source    M   X   Instruction       Interpretation
08:DE4A   8   8   REP #$30          ; Force word accumulator and indexes for scanning.
08:DE4C  16  16   LDY #$0000        ; Y begins as a byte displacement into a scratch word list.
08:DE4F  16  16   LDX #$1D18        ; Scan 16 records from $1D18 through $1E08.
08:DE52  16  16   LDA $0000,X
08:DE55  16  16   BEQ $08:DE71      ; A zero leading word is free. This test includes the state byte as well as the active byte.
08:DE57  16  16   SEP #$20          ; Read and compare the ID as a byte.
08:DE59   8  16   LDA $000A,X
08:DE5C   8  16   CMP $0A           ; The current direct-page ID was temporarily set to $03 by the constructor.
08:DE5E   8  16   REP #$20          ; Restore word A without disturbing the comparison result.
08:DE60  16  16   BNE $08:DE71      ; Ignore another ID.
08:DE62  16  16   TXA
08:DE63  16  16   STA $0000,Y       ; Store the matched address into absolute scratch before checking for self. A self entry does not advance Y.
08:DE66  16  16   TDC
08:DE67  16  16   STA $002C         ; Save the parent direct-page base in a separate absolute scratch word.
08:DE6A  16  16   CPX $002C
08:DE6D  16  16   BEQ $08:DE71      ; Suppress the current slot from the counted prefix even though it matched by ID.
08:DE6F  16  16   INY               ; Advance the output by two bytes for every other match.
08:DE70  16  16   INY
08:DE71  16  16   TXA
08:DE72  16  16   CLC
08:DE73  16  16   ADC #$0010        ; Move to the next 16-byte slot.
08:DE76  16  16   TAX
08:DE77  16  16   CMP #$1E18
08:DE7A  16  16   BCC $08:DE52      ; Continue while the address is below $1E18.
08:DE7C  16  16   SEP #$30          ; Return with byte registers. At most 15 other entries produce Y = 30.
08:DE7E   8   8   RTL
```

### 00:DACB

First-free search used once per attempted child.

```asm
; Source    M   X   Instruction       Interpretation
00:DACB   8  16   REP #$30          ; Force word A and indexes on each invocation.
00:DACD  16  16   LDX #$1D18        ; Always restart at the first record, including retries.
00:DAD0  16  16   LDA $0000,X
00:DAD3  16  16   BEQ $00:DAFF      ; Both the active and state bytes must be zero. Return X and Z set on a free word.
00:DAD5  16  16   TXA
00:DAD6  16  16   CLC
00:DAD7  16  16   ADC #$0010        ; Skip one occupied record.
00:DADA  16  16   TAX
00:DADB  16  16   CPX #$1E18
00:DADE  16  16   BCC $00:DAD0      ; Test all slots below $1E18.
00:DAE0  16  16   SEP #$20          ; Restore byte A while leaving X wide.
00:DAE2   8  16   LDA #$01          ; The nonzero byte clears Z so the constructor branches to its retry return.
00:DAE4   8  16   RTL
```

### 00:DAFF

Free slot selected.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; SEP sets Z and the byte accumulator flag. X still contains the full candidate address. No reservation or slot clearing takes place here.
00:DB01   8  16   RTL
```

### 00:DB4B

Release a linked parent and clear only three words of slot state.

```asm
; Source    M   X   Instruction       Interpretation
00:DB4B   8   8   SEP #$20
00:DB4D   8   8   REP #$10          ; Use a word index for the optional row link.
00:DB4F   8  16   LDX $0C           ; Load the bank-$7E offset from the parent.
00:DB51   8  16   BEQ $00:DB5C      ; A null link bypasses the status clear.
00:DB53   8  16   PHB               ; Preserve the incoming data bank.
00:DB54   8  16   LDA #$7E
00:DB56   8  16   PHA
00:DB57   8  16   PLB               ; Set DBR to $7E for the single-byte status write.
00:DB58   8  16   STZ $0000,X       ; Allow the linked row to be considered by a future camera scan.
00:DB5B   8  16   PLB               ; Restore DBR before clearing the direct-page slot.
00:DB5C   8  16   REP #$20          ; Switch to word stores.
00:DB5E  16  16   STZ $00           ; Clear active byte and main state together.
00:DB60  16  16   STZ $02           ; Clear both subordinate state bytes.
00:DB62  16  16   STZ $0E           ; Clear the cursor and adjacent byte. The coordinates, ID, parameter and row link are left in memory.
00:DB64  16  16   SEP #$20          ; Return with byte A and word indexes.
00:DB66   8  16   RTL
```

## Sources

- `docs/levels/native-event-handlers-source.json`
- `docs/levels/type2-runtime-coverage.md`
- `docs/levels/x2-event-review.md`
- `docs/levels/x2-open-event-audit.md`
- `docs/levels/native-spatial-triggers.md`
- `docs/parity/native-code/x2/x2-proximity.md`
- `docs/parity/native-code/x2/x2-dynamic-trigger.md`
- `MegaEDXCore/MegaEDX/MMXCore.cs`
- `ROMExporter/MegaEDX/MMXCoreLoader.cs`
- `XSharp/Engine/IO/LevelEntityLoader.cs`
- `XSharp.LevelSandbox/Assets/Levels/X2/00.xlevel`
- `tools/parity/test_x2_open_event_audit.py`

## Open questions

- The reviewed exporter handles type 2 ID $05 for Type == 0, which is X1. The X2 package preserves these two native rows, but the reviewed exporter and loader did not establish an X2 constructor route. A similarly numbered enemy or X1 spawner does not verify the X2 allocation sequence.
- The snapshot is not a hard population limit. One surviving child with selector $04 would seed a cursor of $02, which permits another $04. A second admitted constructor or a change in occupancy between visits could also invalidate the initial count. Whether those cases occur during ordinary play has not been measured.
- No child event link is written here. The common free path leaves the old +$0C word intact. The child handler at $01:F6BA must be considered separately before inferring any later use of a residual link or uninitialized fields.
- Static analysis only. Camera admission and the ascending regular slot pass explain potential ordering. A new child at an unvisited higher address can be dispatched later in the same ordinary pass, while a lower address has already been examined. Real camera timing, slot occupancy, child behavior and marker readmission have not been observed in a live session.
