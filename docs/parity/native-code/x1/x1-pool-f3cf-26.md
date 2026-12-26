# X1 — Paired small objects linked to actor $28

X1 USA 1.0 SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. No static type 1 selector $26 row is present. A concrete dynamic path starts at stage 01 event 38, type 0 ID $0C, which requests regular actor $28. That actor attempts two small $26 slots, subtype one then zero. Their update follows the parent at X minus 11 and Y plus 47. Negative parent status masks attribute bits. Exactly zero selects a final presentation and animation pass followed by release on the next active dispatch. Both normal and restricted small-object dispatchers reach the same bank $80 bridge when eligible. The normal sweeps establish byte A and byte indexes. Word-sized links address the low WRAM mirror, and absolute data tables use bank $86.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Small $26 direct page | +$00 | 1 | Activation byte. First-free selection requires the initial word to be zero. The plain producer increment yields one, which bypasses state execution on the restricted scan. | `82:D8ED`, `80:D363`, `80:D388`, `80:D38C`, `82:839A` |
| Small $26 direct page | +$01 | 1 | Even state displacement. Zero initializes, two follows the parent and four releases on the next eligible pass. | `82:F75E`, `82:F76B`, `82:F7AB`, `82:839A` |
| Small $26 direct page | +$05 | 2 | Integer X word, always parent X minus eleven pixels. The preceding fractional byte is untouched by this update. | `82:F78D`, `82:F790`, `82:F793` |
| Small $26 direct page | +$08 | 2 | Integer Y word, always parent Y plus 47 pixels. | `82:F795`, `82:F799`, `82:F79C` |
| Small $26 direct page | +$0A | 1 | Family-one selector $26, doubled to index the small-object table. | `82:D8F2`, `80:D36B`, `80:D392` |
| Small $26 direct page | +$0B | 1 | Script selector copied from the descending count. First allocation uses one, second uses zero. | `82:D8F6`, `82:F77B` |
| Small $26 direct page | +$0C | 2 | Low WRAM address of the regular parent, populated from D. It is used directly as an index without a local ID check. | `82:D8FB`, `82:D8FC`, `82:F78B`, `82:F7A0` |
| Small $26 direct page | +$11 | 1 | Each update rebuilds the attributes from $7F:833F OR $30, then clears $0E when the parent status high bit is set. | `82:F781`, `82:F785`, `82:F787`, `82:F7B1` |
| Small $26 direct page | +$12 | 1 | Presentation queue displacement four. | `82:F775`, `82:F7B5` |
| Small $26 direct page | +$16 | 1 | Assembly selector $3F shared by the two child scripts. | `82:F779`, `82:F77D` |
| Regular actor $28 direct page | +$27 | 1 | Parent life and high-bit status. Positive keeps normal tracking, negative preserves tracking with modified flags, and zero schedules release. | `82:D52E`, `82:D5E8`, `82:F7A0`, `82:F7A3`, `82:F7A7` |
| Type zero $0C direct page | +$1A | 2 | Regular parent address on successful creation. Cleared before the allocation attempt. | `82:EBD2`, `82:EBEF` |
| Low WRAM mirror | $1928 | 992 | 31 small records at 32-byte stride, last base $1CE8 and exclusive end $1D08. | `80:D35D`, `80:D375`, `80:D378`, `82:82D5`, `82:82DF` |
| Normal data bank $86 | $CDAE | 8 | Four adjacent words read for regular parent subtype zero. The first two set coordinates (5472,392). The actor scales the subtype by four before the reads. No other index bound is inferred. | `82:D544`, `82:D546`, `82:D54B`, `82:D550`, `82:D555` |
| Bank $85 stage 01 source | $86D5 | 7 | The placement at native index 38 has family zero, ID $0C, parameter zero, flags four and coordinates (4912,464). It initiates the separate regular-parent path rather than placing a $26 record directly. | `80:D354`, `80:D358`, `82:EBDE` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F41B` | `09 F5` | `80` | `80:F509` | `80:D36F` | Small $26 word at $F3CF plus $4C, also selected by $80:D396 in restricted mode. |
| `82:F763` | `69 F7` | `82` | `82:F769` | `82:F760` | Offset $00. Initialize the selected script. |
| `82:F765` | `81 F7` | `82` | `82:F781` | `82:F760` | Offset $02. Follow parent position and status. |
| `82:F767` | `BD F7` | `82` | `82:F7BD` | `82:F760` | Offset $04. Release the small object. |
| `80:F34E` | `98 F3` | `80` | `80:F398` | `80:D358` | Stage object $0C directory word at $F336 plus $18. |
| `82:EBC6` | `CC EB` | `82` | `82:EBCC` | `82:EBC3` | Initial state of the placed family-zero producer. |
| `80:F943` | `8F FA` | `80` | `80:FA8F` | `80:D55A` | Regular parent $28 dispatch word at $F8F3 plus $50. |
| `82:D51E` | `26 D5` | `82` | `82:D526` | `82:D51B` | Parent initialization entry in the bank $82 lifecycle table. |
| `80:F50A` | `5E F7 82` | encoded | `82:F75E` | `80:F509` | Assigned small-object bridge. |
| `82:F77E` | `07 8F 84` | encoded | `84:8F07` | `82:F77D` | Script selection. |
| `82:F7B6` | `B4 80 82` | encoded | `82:80B4` | `82:F7B5` | Presentation before advance. |
| `82:F7BA` | `EA 8E 84` | encoded | `84:8EEA` | `82:F7B9` | Tail advance of current script. |
| `82:F7BE` | `98 83 82` | encoded | `82:8398` | `82:F7BD` | Delayed release. |
| `80:F399` | `C1 EB 82` | encoded | `82:EBC1` | `80:F398` | Type zero $0C bridge. |
| `82:EBDF` | `21 83 82` | encoded | `82:8321` | `82:EBDE` | First regular allocation. |
| `80:FA90` | `19 D5 82` | encoded | `82:D519` | `80:FA8F` | Parent controller bridge. |
| `82:D564` | `E2 D8` | `82` | `82:D8E2` | `82:D563` | Call the descending pair producer. |
| `82:D8E8` | `D3 82 82` | encoded | `82:82D3` | `82:D8E7` | Small first-free allocation. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D35B

Normal small-object scanner.

```asm
; Source    M   X   Instruction       Interpretation
80:D35B   8   8   REP #$20
80:D35D  16   8   LDA #$1928        ; Start at $1928.
80:D360  16   8   TCD               ; Select the slot direct page.
80:D361  16   8   SEP #$30          ; Normalize both widths to eight.
80:D363   8   8   LDA $00
80:D365   8   8   BEQ $80:D372      ; Skip inactive records.
80:D367   8   8   LDA #$80
80:D369   8   8   TRB $0E           ; Clear the previous presentation bit.
80:D36B   8   8   LDA $0A           ; Load the small ID.
80:D36D   8   8   ASL A             ; Double $26 to byte offset $4C.
80:D36E   8   8   TAX
80:D36F   8   8   JSR ($F3CF,X)     ; Program-bank word at $80:F41B selects the small bridge.
80:D372   8   8   REP #$21          ; Widen A and clear carry.
80:D374  16   8   TDC
80:D375  16   8   ADC #$0020        ; Advance 32 bytes.
80:D378  16   8   CMP #$1D08
80:D37B  16   8   BCC $80:D360      ; Continue below $1D08, scanning 31 records.
80:D37D  16   8   SEP #$30          ; Restore byte widths.
80:D37F   8   8   RTS
```

### 80:D380

Restricted small-object scanner.

```asm
; Source    M   X   Instruction       Interpretation
80:D380   8   8   REP #$20
80:D382  16   8   LDA #$1928        ; Use the same pool base.
80:D385  16   8   TCD               ; Select D.
80:D386  16   8   SEP #$30          ; Normalize both widths.
80:D388   8   8   LDA $00
80:D38A   8   8   BEQ $80:D3A3      ; Skip inactive entries.
80:D38C   8   8   BPL $80:D39B      ; With bit seven clear the restricted pass bypasses state logic. The producer increments a vacant byte to one.
80:D38E   8   8   LDA #$80
80:D390   8   8   TRB $0E           ; Clear the submission bit only for a dispatched record.
80:D392   8   8   LDA $0A
80:D394   8   8   ASL A             ; Double the selector.
80:D395   8   8   TAX
80:D396   8   8   JSR ($F3CF,X)     ; Resolve the same word and bridge.
80:D399   8   8   BRA $80:D3A3      ; Rejoin the loop increment.
```

### 80:D39B

Restricted display-only path.

```asm
; Source    M   X   Instruction       Interpretation
80:D39B   8   8   LDA $0E
80:D39D   8   8   BPL $80:D3A3      ; A clear prior presentation bit skips this record.
80:D39F   8   8   JSL $8280B4       ; Re-submit without state changes.
80:D3A3   8   8   REP #$21          ; Widen A and clear carry.
80:D3A5  16   8   TDC
80:D3A6  16   8   ADC #$0020        ; Step 32 bytes.
80:D3A9  16   8   CMP #$1D08
80:D3AC  16   8   BCC $80:D385      ; Continue while below the end.
80:D3AE  16   8   SEP #$30          ; Restore byte widths.
80:D3B0   8   8   RTS
```

### 80:F509

Small $26 bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F509   8   8   JSL $82F75E       ; Call the linked controller in bank $82.
80:F50D   8   8   RTS               ; Return to whichever loop selected the record.
```

### 82:F75E

Small $26 lifecycle.

```asm
; Source    M   X   Instruction       Interpretation
82:F75E   8   8   LDX $01           ; Main state is an even byte offset.
82:F760   8   8   JMP ($F763,X)     ; Three bank-local words select setup, parent tracking and release.
```

### 82:F769

Select the script using the producer-supplied subtype.

```asm
; Source    M   X   Instruction       Interpretation
82:F769   8   8   LDA #$02
82:F76B   8   8   STA $01           ; Commit state two before script setup.
82:F76D   8   8   LDA $7F823F
82:F771   8   8   STA $18           ; Store the current runtime mapping.
82:F773   8   8   LDA #$04
82:F775   8   8   STA $12           ; Select draw offset four.
82:F777   8   8   LDA #$3F
82:F779   8   8   STA $16           ; Select assembly $3F.
82:F77B   8   8   LDA $0B           ; Read subtype one or zero from the allocator loop.
82:F77D   8   8   JML $848F07       ; Tail-initialize the script. No parent tracking or presentation occurs in this branch.
```

### 82:F781

Both subtypes follow the same integer anchor.

```asm
; Source    M   X   Instruction       Interpretation
82:F781   8   8   LDA $7F833F
82:F785   8   8   ORA #$30          ; Force attribute bits four and five.
82:F787   8   8   STA $11           ; Rebuild the flags each active update.
82:F789   8   8   REP #$31          ; Widen A and indexes and clear carry before the signed X addition.
82:F78B  16  16   LDX $0C           ; Read the parent low address.
82:F78D  16  16   LDA $0005,X       ; Fetch its integer X coordinate.
82:F790  16  16   ADC #$FFF5        ; Add signed -11 modulo 65536.
82:F793  16  16   STA $05           ; Store only integer X.
82:F795  16  16   LDA $0008,X
82:F798  16  16   CLC               ; Clear carry again before Y addition.
82:F799  16  16   ADC #$002F        ; Add 47 to the parent integer Y.
82:F79C  16  16   STA $08           ; Store only integer Y.
82:F79E  16  16   SEP #$20          ; Return to byte A and keep word X for indexed status.
82:F7A0   8  16   LDA $0027,X       ; Read parent +$27, the HP and status byte.
82:F7A3   8  16   BMI $82:F7AF      ; Any high bit, including $80 alone, bypasses the zero test and takes the attribute branch.
82:F7A5   8  16   AND #$7F
82:F7A7   8  16   BNE $82:F7B3      ; Positive values keep tracking.
82:F7A9   8  16   LDA #$04
82:F7AB   8  16   STA $01           ; Exactly zero schedules state four.
82:F7AD   8  16   BRA $82:F7B3      ; The zero result still reaches presentation on this dispatch.
```

### 82:F7AF

Status overlay and final presentation.

```asm
; Source    M   X   Instruction       Interpretation
82:F7AF   8  16   LDA #$0E
82:F7B1   8  16   TRB $11           ; Clear attribute bits one through three on negative status.
82:F7B3   8  16   SEP #$10          ; Restore byte indexes. All tracking outcomes converge here.
82:F7B5   8   8   JSL $8280B4       ; Run the presentation service before animation advancement.
82:F7B9   8   8   JML $848EEA       ; Tail-advance the script even when state four was just scheduled.
```

### 82:F7BD

Release on the next eligible dispatch.

```asm
; Source    M   X   Instruction       Interpretation
82:F7BD   8   8   JML $828398       ; Plain release leaves the stored link alone. It does not treat the parent address as a placement state pointer.
```

### 80:D354

Upstream family-zero directory.

```asm
; Source    M   X   Instruction       Interpretation
80:D354   8   8   LDA $0A           ; From a family-zero record read ID $0C.
80:D356   8   8   ASL A             ; Scale it by two.
80:D357   8   8   TAX
80:D358   8   8   JMP ($F336,X)     ; The bank $80 word at $F34E selects the placement controller.
```

### 80:F398

Type zero $0C bridge for stage 01 row 38.

```asm
; Source    M   X   Instruction       Interpretation
80:F398   8   8   JSL $82EBC1       ; Enter the spawning object in bank $82.
80:F39C   8   8   RTS               ; Return to the scanner.
```

### 82:EBC1

Placement controller state dispatch.

```asm
; Source    M   X   Instruction       Interpretation
82:EBC1   8   8   LDX $01           ; Select the main state.
82:EBC3   8   8   JMP ($EBC6,X)     ; The initial word at $82:EBC6 leads to the regular actor allocation.
```

### 82:EBCC

Create regular actor $28 with subtype zero.

```asm
; Source    M   X   Instruction       Interpretation
82:EBCC   8   8   LDA #$02
82:EBCE   8   8   STA $01           ; Set state two before allocation.
82:EBD0   8   8   REP #$20          ; Widen A for two local words.
82:EBD2  16   8   STZ $1A           ; Clear the future parent link.
82:EBD4  16   8   STZ $1C           ; Clear the next word.
82:EBD6  16   8   SEP #$20          ; Restore byte A.
82:EBD8   8   8   LDA #$02
82:EBDA   8   8   STA $0F           ; Seed the first local selector.
82:EBDC   8   8   STA $10           ; Seed its previous value.
82:EBDE   8   8   JSL $828321       ; The regular allocator normalizes widths and returns byte A with a word slot address in X on success.
82:EBE2   8   8   BNE $82:EBF1      ; Failure skips all initialization writes to the candidate. The state has already advanced.
82:EBE4   8   8   INC $0000,X       ; Activate the new parent.
82:EBE7   8   8   LDA #$28
82:EBE9   8   8   STA $000A,X       ; Commit regular ID $28.
82:EBEC   8   8   STZ $000B,X       ; Force subtype zero independently of the placement parameter.
82:EBEF   8   8   STX $1A           ; Save the full parent address in the originating object.
82:EBF1   8   8   SEP #$10          ; Restore byte indexes.
82:EBF3   8   8   RTL
```

### 80:D550

Normal regular scanner directory.

```asm
; Source    M   X   Instruction       Interpretation
80:D550  16   8   SEP #$20          ; Restore byte A after saving the old coordinates.
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E           ; Clear the old submission bit.
80:D556   8   8   LDA $0A           ; Read regular ID $28.
80:D558   8   8   ASL A             ; Scale by two.
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; Resolve word $80:F943 through the regular directory.
```

### 80:FA8F

Regular actor $28 bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FA8F   8   8   JSL $82D519       ; Call the producer controller.
80:FA93   8   8   RTS               ; Return to the regular scanner.
```

### 82:D519

Regular producer state dispatch.

```asm
; Source    M   X   Instruction       Interpretation
82:D519   8   8   LDX $01           ; Read the parent main state.
82:D51B   8   8   JMP ($D51E,X)     ; Initial state zero reaches the routine containing the child requests.
```

### 82:D526

Parent initialization establishes status and position before requesting children.

```asm
; Source    M   X   Instruction       Interpretation
82:D526   8   8   LDA #$02
82:D528   8   8   STA $01           ; Advance parent state.
82:D52A   8   8   STZ $10           ; Clear local +$10.
82:D52C   8   8   LDA #$40
82:D52E   8   8   STA $27           ; Initialize HP to 64.
82:D530   8   8   LDA #$01
82:D532   8   8   STA $0E           ; Set the local activity byte.
82:D534   8   8   LDA #$08
82:D536   8   8   STA $28           ; Select weapon row eight.
82:D538   8   8   STZ $11           ; Clear attributes.
82:D53A   8   8   STZ $17           ; Reset the local hit flag.
82:D53C   8   8   REP #$20          ; Use word A while retaining byte indexes.
82:D53E  16   8   LDA $0B
82:D540  16   8   AND #$00FF        ; Isolate the subtype supplied by the placement controller.
82:D543  16   8   ASL A
82:D544  16   8   ASL A             ; Multiply subtype by four. The verified caller supplies zero.
82:D545  16   8   TAX
82:D546  16   8   LDA $CDAE,X       ; For subtype zero read X = 5472 from $86:CDAE.
82:D549  16   8   STA $05           ; Commit parent integer X.
82:D54B  16   8   LDA $CDB0,X       ; Read Y = 392 at $86:CDB0.
82:D54E  16   8   STA $08           ; Commit parent integer Y.
82:D550  16   8   LDA $CDB2,X
82:D553  16   8   STA $12           ; Store the first adjacent setup word.
82:D555  16   8   LDA $CDB4,X
82:D558  16   8   STA $14           ; Store the second setup word.
82:D55A  16   8   STZ $1A           ; Clear horizontal speed.
82:D55C  16   8   LDA #$0040
82:D55F  16   8   STA $1C           ; Set the initial vertical speed word to $0040.
82:D561  16   8   SEP #$20          ; Restore byte A.
82:D563   8   8   JSR $D8E2         ; Attempt the small pair while D still identifies this regular actor.
82:D566   8   8   JSR $B7DB         ; Continue parent initialization after either success or failure.
82:D569   8   8   STZ $1F           ; Clear the horizontal acceleration byte.
82:D56B   8   8   LDA #$01
82:D56D   8   8   STA $1E           ; Set the adjacent vertical byte.
82:D56F   8   8   LDA #$41
82:D571   8   8   STA $0F           ; Seed the local countdown.
82:D573   8   8   STZ $16           ; Clear the parent selector.
82:D575   8   8   RTL
```

### 82:D8E2

Producer loop is descending and not atomic.

```asm
; Source    M   X   Instruction       Interpretation
82:D8E2   8   8   REP #$10          ; Use word indexes for the allocator and the decrementing subtype.
82:D8E4   8  16   LDY #$0001        ; Begin with Y equal to one.
82:D8E7   8  16   JSL $8282D3       ; First-free small search returns Z set and 16-bit X on success. Y survives.
82:D8EB   8  16   BNE $82:D904      ; Stop on the first failure. The already admitted subtype one remains if the second search fails.
82:D8ED   8  16   INC $0000,X       ; Activate this record by incrementing the first byte of the vacant word.
82:D8F0   8  16   LDA #$26
82:D8F2   8  16   STA $000A,X       ; Store family-one ID $26.
82:D8F5   8  16   TYA
82:D8F6   8  16   STA $000B,X       ; Save the low byte of the current subtype.
82:D8F9   8  16   REP #$21          ; Widen A for a direct-page address.
82:D8FB  16  16   TDC               ; D is the regular producer address.
82:D8FC  16  16   STA $000C,X       ; Store the word at child +$0C.
82:D8FF  16  16   SEP #$20          ; Restore byte A.
82:D901   8  16   DEY               ; Decrement word Y.
82:D902   8  16   BPL $82:D8E7      ; Zero loops once. After the second success Y wraps to $FFFF and the branch falls through.
82:D904   8  16   SEP #$10          ; Restore byte indexes.
82:D906   8   8   RTS
```

### 82:D5D3

One concrete route to zero parent HP.

```asm
; Source    M   X   Instruction       Interpretation
82:D5D3   8   8   REP #$10          ; Widen indexes for the contact descriptor.
82:D5D5   8  16   LDX #$CD8E
82:D5D8   8  16   STX $20           ; Set the active rectangle address.
82:D5DA   8  16   JSL $849B43       ; The weapon service returns a signed byte result and normalizes the caller to byte indexes.
82:D5DE   8  16   BEQ $82:D5F0      ; No hit bypasses this block.
82:D5E0   8  16   BPL $82:D5EB      ; Positive results take the surviving branch.
82:D5E2   8  16   LDA #$04
82:D5E4   8  16   STA $01           ; Negative results select parent state four.
82:D5E6   8  16   STZ $02           ; Reset the secondary state.
82:D5E8   8  16   STZ $27           ; Clear the byte sampled by the linked children.
82:D5EA   8  16   RTL
```

### 82:82D3

Shared first-free small allocation.

```asm
; Source    M   X   Instruction       Interpretation
82:82D3   8  16   REP #$30          ; Widen both registers while preserving the word-sized Y counter.
82:82D5  16  16   LDX #$1928        ; Begin at $1928.
82:82D8  16  16   LDA $0000,X       ; The active and phase bytes must both be zero.
82:82DB  16  16   BEQ $82:833B      ; Vacant words take the common success path.
82:82DD  16  16   TXA
82:82DE  16  16   CLC
82:82DF  16  16   ADC #$0020        ; Step by 32 bytes.
82:82E2  16  16   TAX
82:82E3  16  16   CPX #$1D08
82:82E6  16  16   BCC $82:82D8      ; Scan below the exclusive end $1D08.
82:82E8  16  16   SEP #$20
82:82EA   8  16   LDA #$01          ; Return one with Z clear if all 31 slots are occupied.
82:82EC   8  16   RTL
```

### 82:833B

Success return for either allocator.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; SEP sets M and Z together, leaving the selected address in word X.
82:833D   8  16   RTL
```

### 82:8398

Plain small-record retirement.

```asm
; Source    M   X   Instruction       Interpretation
82:8398   8   8   REP #$20          ; Select word stores.
82:839A  16   8   STZ $00           ; Clear activation and main state together.
82:839C  16   8   STZ $02           ; Clear the secondary control pair.
82:839E  16   8   STZ $0E           ; Clear the presentation and animation flag pair. No write uses the link at +$0C.
82:83A0  16   8   SEP #$20          ; Restore byte A.
82:83A2   8   8   RTL
```

## Sources

- `XSharp.LevelSandbox/Assets/Levels/X1/01.xlevel`
- `docs/parity/native-code/x1/x1-proximity.md`
- `docs/enemies/native/x1-small-explosion-slots.md`
- `docs/levels/entity-proximity-activation.md`
- `XSharp/Engine/IO/LevelEntityLoader.cs`

## Open questions

- The native source and stage package contain the originating type-zero event, with no matching coordinate pair in the inspected entities array. No separate stage row is required for the two dynamically requested records. An XSharp implementation of this entire chain was not established.
- The child reads the parent position and status without validating its active byte or ID. Actual slot reuse and exhaustion timing need an execution trace. Different outcomes are possible when the actor pool is full or a small-object allocation fails.
- The two subtypes select different scripts. The reviewed code does not assign distinct positions to them. Their visual identity and exact display timing remain unconfirmed. Equal selector numbers in other pools are not evidence of a shared controller.
