# X3 — Pose changes queue VRAM transfers for bosses and claws

Static X3 USA review. The common tail at $04:BCA2 consumes a pending pose once and appends eight-byte VRAM jobs to $0500. Both Toxic Seahorse paths and both Crush Crawfish paths tick the script first. That service sets +$17 bit 7 on loading a record at $04:B9AD. The producer selects a relative list in bank $05, expands six-byte records and publishes the byte cursor only on the final record. The alternate $04:BC95 entry adds $1000 to the destination bias. The producer runs at its ROM address. The matching consumer reads the queue at ROM $08:8249, relocated to $7E:2249 within the $08:819D to $7E:219D routine. Static checks of all 42 Toxic Seahorse indices found 25 indices with two jobs adding 32 to $1F38, four indices with shorter pairs adding 30, and 13 empty selections. These counts are per index, with seven distinct list starts including the empty case. A second caller at $03:AD58 combines +$18 = $20 with the alternate bias. Assembly zero selector $7B resolves through $3F:CB64 and $3F:CC5A to $3F:CF1C. The first two pose indices $33 and $34 each request three jobs at VRAM words $7200, $7300 and $7400. Their respective accounting increments are 37 and 34.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor direct page | +$02 | 1 | Alternate caller's phase offset in bytes. Two increments select the second dispatch word. | `03:AD0F`, `03:AD26`, `03:AD28` |
| Actor direct page | +$0F | 1 | Script flags. The alternate caller skips both services after bit 7 is already set. | `03:AD60`, `03:AD62` |
| Actor direct page | +$10 | 1 | Unsigned index into the source displacement table. The adjacent byte is masked out before doubling. | `04:BCB9`, `04:BCBB` |
| Actor direct page | +$16 | 1 | Assembly selector. Value zero resolves through the first three-byte entry of the script table. | `03:BB6A` |
| Actor direct page | +$17 | 1 | Bit 7 means a transfer check is pending. Bits 0 through 6 are the pose index. Clearing the flag precedes the empty-list test. | `04:BCAB`, `04:BCAD`, `04:BCB1`, `04:BCC7` |
| Actor direct page | +$18 | 1 | Unsigned destination adjustment in units of sixteen VRAM words. A word read from +$17 picks this up as its high byte. | `03:AD2C`, `04:BD13`, `04:BD15`, `04:BD1C` |
| Actor direct page | +$31 | 2 | Little-endian base of a bank-$05 table of relative words. Each selected offset is relative to the table base itself, including the zero-pose entry. | `13:E56E`, `03:BB6E`, `03:BB72`, `04:BCCF`, `04:BCD1` |
| Shared low memory | $0000 | 2 | Source displacement added modulo 65536 to the record's source low word. The bank byte is copied separately. | `04:BCC4`, `04:BD0D` |
| Shared low memory | $0002 | 2 | Destination adjustment in VRAM words. The largest bias is $1FF0, so the destination sum cannot overflow into the next ADC. | `04:BD1F`, `04:BD28`, `04:BD3E` |
| Shared low memory | $0006 | 2 | Extra VRAM bias selected by the entry point. Zero at $04:BCA2 and $1000 at $04:BC95. | `04:BC98`, `04:BC9D`, `04:BCA5`, `04:BCA8`, `04:BD1C` |
| Shared low memory | $00A4 | 1 | Next free byte offset into the queue, zero-extended into Y. Each record occupies eight bytes. Only the final job publishes the new cursor. | `04:BCD4`, `04:BCD7`, `04:BD49` |
| Shared low memory | $1F38 | 1 | Unsigned modulo-256 accounting. Each record adds floor(length byte divided by two). For even lengths this equals the number of 32-byte units. | `04:BCEC`, `04:BCEE`, `04:BCF1` |
| WRAM bank $7F | $8000 | 2 | First word of the source displacement table, indexed by twice the unsigned byte at actor +$10. The largest addressable word starts at $81FE. | `04:BCBE`, `04:BCC0` |
| Bank $05 pose tables | $F34E | 84 | The 42 Toxic Seahorse pose entries are relative words. Poses 6 and 17 through 19 decimal select $05:F3C6. That list contains lengths $20 and $1C. The 13 empty indices point to $05:F3EA. | `13:E56B`, `13:E56E`, `04:BCCF`, `04:BCD1` |
| Bank $05 pose tables | $CE45 | 2 | First relative word of the alternate table. For poses $33 and $34 the words at $CEAB and $CEAD resolve to $D14E and $D160. No actor-specific bound is enforced in this helper. | `03:BB6E`, `03:BB72`, `04:BCCF`, `04:BCD1` |
| Bank $05 list record indexed by X | +$00 | 1 | Length in units of sixteen bytes. Only the first record can encode an empty list. Subsequent records are processed until the destination marker. | `04:BCDD`, `04:BCE9`, `04:BCFA`, `04:BD06` |
| Bank $05 list record indexed by X | +$01 | 2 | Little-endian source offset before applying the displacement. | `04:BD09`, `04:BD0D` |
| Bank $05 list record indexed by X | +$03 | 1 | Source bank copied directly, independent of the source low-word addition. | `04:BCF4`, `04:BCF7` |
| Bank $05 list record indexed by X | +$04 | 2 | Bits 0 through 14 select a VRAM word address. Bit 15 marks the last six-byte record and is removed before adding the adjustment. | `04:BD22`, `04:BD25`, `04:BD3A` |
| VRAM queue entry at $0500 plus Y | +$00 | 1 | VRAM control value $80, consumed at ROM $08:8249 and written to $2115. | `04:BCE6` |
| VRAM queue entry at $0500 plus Y | +$01 | 2 | Adjusted VRAM word address for $2116 and $2117. | `04:BD2B`, `04:BD41` |
| VRAM queue entry at $0500 plus Y | +$03 | 2 | Transfer size in bytes, loaded into $4305 and $4306. | `04:BD06` |
| VRAM queue entry at $0500 plus Y | +$05 | 2 | Adjusted source low word for $4302 and $4303. | `04:BD10` |
| VRAM queue entry at $0500 plus Y | +$07 | 1 | Source bank for $4304. This occupies the eighth and last byte. | `04:BCF7` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `13:E59F` | `4A B9 04` | encoded | `04:B94A` | `13:E59E` | Tick the entrance script immediately before checking the pending bit. |
| `13:E5A3` | `A2 BC 04` | encoded | `04:BCA2` | `13:E5A2` | Tail-transfer from the Toxic Seahorse entrance. |
| `13:E6C1` | `4A B9 04` | encoded | `04:B94A` | `13:E6C0` | Tick the combat script. |
| `13:E6C5` | `A2 BC 04` | encoded | `04:BCA2` | `13:E6C4` | Tail-transfer from Toxic Seahorse combat. |
| `03:D270` | `4A B9 04` | encoded | `04:B94A` | `03:D26F` | Tick the Crush Crawfish body script. |
| `03:D274` | `A2 BC 04` | encoded | `04:BCA2` | `03:D273` | Tail-transfer from the Crush Crawfish body. |
| `08:A811` | `4A B9 04` | encoded | `04:B94A` | `08:A810` | Tick the detached claw script. |
| `08:A815` | `A2 BC 04` | encoded | `04:BCA2` | `08:A814` | Tail-transfer from the detached claw. |
| `03:AD55` | `67 B9 04` | encoded | `04:B967` | `03:AD54` | Load the initial record of assembly zero selector $7B. |
| `03:AD59` | `95 BC 04` | encoded | `04:BC95` | `03:AD58` | Queue the initial transfer with the extra $1000 destination bias. |
| `03:AD65` | `4A B9 04` | encoded | `04:B94A` | `03:AD64` | Tick the alternate caller script while bit 7 is clear. |
| `03:AD69` | `95 BC 04` | encoded | `04:BC95` | `03:AD68` | Check the pending bit again with the same bias. |
| `03:AD14` | `26 AD` | `03` | `03:AD26` | `03:AD11` | Program-bank dispatch offset zero initializes the alternate transfer path. |
| `03:AD16` | `60 AD` | `03` | `03:AD60` | `03:AD11` | Program-bank dispatch offset two handles subsequent script updates. |
| `03:AD3A` | `66 BB` | `03` | `03:BB66` | `03:AD39` | Install the assembly and transfer table for the alternate entry. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 13:E56B

Install a concrete bank-$05 pose table for Toxic Seahorse.

```asm
; Source    M   X   Instruction       Interpretation
13:E56B  16   8   LDA #$F34E        ; A is a word after REP #$21 at $13:E551. The immediate contains the low word of $05:F34E.
13:E56E  16   8   STA $31           ; Save the pointer in the actor, with the data bank supplied by the common tail.
```

### 13:E59E

Clock the entrance before issuing any pending transfers.

```asm
; Source    M   X   Instruction       Interpretation
13:E59E   8   8   JSL $04B94A       ; The script clock preserves the caller widths with PHP and PLP.
13:E5A2   8   8   JML $04BCA2       ; Tail-transfer with byte registers. The producer returns to the original long caller.
```

### 13:E6C0

Use the same producer after the combat update.

```asm
; Source    M   X   Instruction       Interpretation
13:E6C0   8   8   JSL $04B94A       ; Advance the selected script after contact and visibility processing.
13:E6C4   8   8   JML $04BCA2       ; Consume the resulting pose latch through the normal zero-bias entry.
```

### 03:D26F

Clock the Crush Crawfish body before its tail transfer.

```asm
; Source    M   X   Instruction       Interpretation
03:D26F   8   8   JSL $04B94A       ; Advance the body script with byte registers.
03:D273   8   8   JML $04BCA2       ; Use the same producer for the body.
```

### 08:A810

Clock the independently updated claw before its tail transfer.

```asm
; Source    M   X   Instruction       Interpretation
08:A810   8   8   JSL $04B94A       ; Advance the claw's own script after its contact checks.
08:A814   8   8   JML $04BCA2       ; The claw's current direct page supplies the selection and offsets.
```

### 03:AD0F

Locate the two alternate caller phases in their actor dispatch.

```asm
; Source    M   X   Instruction       Interpretation
03:AD0F   8   8   LDX $02           ; Use the byte offset in +$02. The two byte increments at $03:AD26 and the explicit SEP #$30 in the setup helper support an 8-bit actor dispatch.
03:AD11   8   8   JMP ($AD14,X)     ; Index a bank-$03 word table. Only its first two entries are followed here.
```

### 03:AD26

Install the extra destination offset before the alternate upload.

```asm
; Source    M   X   Instruction       Interpretation
03:AD26   8   8   INC $02
03:AD28   8   8   INC $02           ; The second increment advances the selector from zero to two.
03:AD2A   8   8   LDA #$20
03:AD2C   8   8   STA $18           ; Store $20 as the tile adjustment. This contributes $0200 in VRAM word units.
03:AD2E   8   8   LDA $09E9
03:AD31   8   8   AND #$30
03:AD33   8   8   ORA #$01
03:AD35   8   8   ORA $11
03:AD37   8   8   STA $11           ; Merge the selected bits into actor attributes.
03:AD39   8   8   JSR $BB66         ; Set assembly zero and the transfer table at $CE45. The callee forces both widths to eight bits.
03:AD3C   8   8   STZ $1A           ; Clear four movement bytes through +$1D.
03:AD3E   8   8   STZ $1B
03:AD40   8   8   STZ $1C
03:AD42   8   8   STZ $1D
03:AD44   8   8   LDA #$40
03:AD46   8   8   STA $1E           ; Store $40 at +$1E and clear its neighbor.
03:AD48   8   8   STZ $1F
03:AD4A   8   8   LDA #$04
03:AD4C   8   8   STA $20
03:AD4E   8   8   LDA #$B4
03:AD50   8   8   STA $21           ; Finish the separate $B404 descriptor. The transfer list pointer is still +$31.
```

### 03:AD52

Demonstrate the alternate destination bias at a direct caller.

```asm
; Source    M   X   Instruction       Interpretation
03:AD52   8   8   LDA #$7B          ; A one-byte immediate supplies the script selector.
03:AD54   8   8   JSL $04B967       ; Initialize the script. The setup restores the saved flags at $04:B9B0.
03:AD58   8   8   JSL $04BC95       ; Call the $1000-bias producer, which returns here instead of ending the update.
03:AD5C   8   8   JML $02D636       ; Continue through the common visibility routine.
```

### 03:AD60

Keep the alternate producer active until the script end marker.

```asm
; Source    M   X   Instruction       Interpretation
03:AD60   8   8   LDA $0F
03:AD62   8   8   BMI $03:AD6C      ; A set script bit 7 skips both the clock and the producer.
03:AD64   8   8   JSL $04B94A       ; Otherwise advance the script, which sets a fresh +$17 latch on a new frame.
03:AD68   8   8   JSL $04BC95       ; Run the same $1000-bias entry. Frames without a new latch produce no queue traffic.
03:AD6C   8   8   JML $02D636       ; Both branches finish through the shared visibility helper.
```

### 03:BB66

Select the alternate caller's assembly and table.

```asm
; Source    M   X   Instruction       Interpretation
03:BB66   8   8   SEP #$30          ; Force 8-bit A and indexes before writing separate pointer bytes.
03:BB68   8   8   LDA #$00
03:BB6A   8   8   STA $16           ; Set assembly zero. Its three-byte entry at $3F:8000 points to $3F:CB64.
03:BB6C   8   8   LDA #$45
03:BB6E   8   8   STA $31           ; Write table low byte $45.
03:BB70   8   8   LDA #$CE
03:BB72   8   8   STA $32           ; Complete the word $CE45, used with bank $05 inside the producer.
03:BB74   8   8   RTS
```

### 04:BC93

Return immediately when the pending bit is clear.

```asm
; Source    M   X   Instruction       Interpretation
04:BC93   8   8   PLP               ; Restore the flags saved by either entry. No data-bank constants have been pushed on this branch.
```

### 04:BC94

Return to a byte-register caller.

```asm
; Source    M   X   Instruction       Interpretation
04:BC94   8   8   RTL               ; RTL follows PLP. The documented callers enter with M and X set.
```

### 04:BC95

Prepare the alternate destination bias.

```asm
; Source    M   X   Instruction       Interpretation
04:BC95   8   8   PHP               ; Preserve caller flags.
04:BC96   8   8   SEP #$30          ; Force byte A and indexes before two separate scratch writes.
04:BC98   8   8   STZ $0006         ; Clear the low byte of the destination bias.
04:BC9B   8   8   LDA #$10
04:BC9D   8   8   STA $0007         ; Set its high byte to $10.
04:BCA0   8   8   BRA $04:BCAB      ; Join the normal entry at the pending check.
```

### 04:BCA2

Prepare the normal zero-bias entry.

```asm
; Source    M   X   Instruction       Interpretation
04:BCA2   8   8   PHP               ; Preserve status for the common exits.
04:BCA3   8   8   SEP #$30          ; Force both widths to eight bits before checking a one-byte flag.
04:BCA5   8   8   STZ $0006         ; Clear the low scratch byte.
04:BCA8   8   8   STZ $0007         ; Clear the high byte, selecting a zero bias.
```

### 04:BCAB

Consume the pending bit and resolve a table-relative transfer list.

```asm
; Source    M   X   Instruction       Interpretation
04:BCAB   8   8   LDA $17
04:BCAD   8   8   BPL $04:BC93      ; No pending update branches to PLP and RTL without touching DBR or the queue.
04:BCAF   8   8   AND #$7F
04:BCB1   8   8   STA $17           ; Clear bit 7 in place before checking for an empty list.
04:BCB3   8   8   PEA $0605         ; Push $06 then $05. The low byte is pulled first and the high byte remains for the exit.
04:BCB6   8   8   PLB               ; Select data bank $05 for the relative table and list reads.
04:BCB7   8   8   REP #$30          ; Widen both A and the indexes.
04:BCB9  16  16   LDA $10
04:BCBB  16  16   AND #$00FF        ; Keep only the byte at +$10 and double it for the word index.
04:BCBE  16  16   ASL A
04:BCBF  16  16   TAX
04:BCC0  16  16   LDA $7F8000,X     ; Load the source displacement from $7F:8000 plus twice the index.
04:BCC4  16  16   STA $0000         ; Save the 16-bit displacement in scratch.
04:BCC7  16  16   LDA $17
04:BCC9  16  16   AND #$00FF        ; Keep the acknowledged pose, now in the range 0 through 127.
04:BCCC  16  16   ASL A             ; Double the pose for a word offset.
04:BCCD  16  16   TAY
04:BCCE  16  16   CLC
04:BCCF  16  16   LDA ($31),Y       ; Read the relative word at DBR $05, actor table +$31 plus Y.
04:BCD1  16  16   ADC $31           ; Add the table base with carry cleared at $04:BCCE. X receives the list offset within bank $05.
04:BCD3  16  16   TAX
04:BCD4  16  16   LDA $00A4
04:BCD7  16  16   AND #$00FF        ; Zero-extend the queue byte cursor into Y.
04:BCDA  16  16   TAY
04:BCDB  16  16   SEP #$20          ; Narrow A only. X and Y remain 16-bit offsets.
04:BCDD   8  16   LDA $0000,X
04:BCE0   8  16   BEQ $04:BD4C      ; A zero first length leaves the cursor and accounting unchanged but consumes the pose latch.
```

### 04:BCE2

Expand one six-byte list record into an eight-byte queue entry.

```asm
; Source    M   X   Instruction       Interpretation
04:BCE2   8  16   SEP #$20          ; Force A to a byte again on the wide back edge.
04:BCE4   8  16   LDA #$80
04:BCE6   8  16   STA $0500,Y       ; Each job writes $80 to the byte consumed by $2115.
04:BCE9   8  16   LDA $0000,X
04:BCEC   8  16   LSR A             ; Divide the length byte by two, discarding any odd bit.
04:BCED   8  16   CLC               ; Clear the discarded bit before adding the old accounting byte.
04:BCEE   8  16   ADC $1F38
04:BCF1   8  16   STA $1F38         ; Accumulate the per-record increment modulo 256.
04:BCF4   8  16   LDA $0003,X
04:BCF7   8  16   STA $0507,Y       ; Copy the source bank unchanged from record byte 3.
04:BCFA   8  16   LDA $0000,X
04:BCFD   8  16   REP #$21          ; Widen A and clear carry for length arithmetic.
04:BCFF  16  16   AND #$00FF        ; Zero-extend the length before four left shifts.
04:BD02  16  16   ASL A
04:BD03  16  16   ASL A
04:BD04  16  16   ASL A
04:BD05  16  16   ASL A
04:BD06  16  16   STA $0503,Y       ; Write the byte count as sixteen times the first record byte.
04:BD09  16  16   LDA $0001,X
04:BD0C  16  16   CLC
04:BD0D  16  16   ADC $0000         ; Add the source displacement to the low word only.
04:BD10  16  16   STA $0505,Y       ; Store the resulting 16-bit source address independently of the bank.
04:BD13  16  16   LDA $17
04:BD15  16  16   AND #$FF00        ; Keep the adjacent +$18 byte from this 16-bit load of +$17.
04:BD18  16  16   LSR A
04:BD19  16  16   LSR A
04:BD1A  16  16   LSR A
04:BD1B  16  16   LSR A
04:BD1C  16  16   ORA $0006         ; Combine the shifted byte, now +$18 times sixteen, with the entry bias using OR.
04:BD1F  16  16   STA $0002         ; Save the destination adjustment word.
04:BD22  16  16   LDA $0004,X       ; Read destination and end flag together.
04:BD25  16  16   BMI $04:BD3A      ; Bit 15 selects the final record path.
```

### 04:BD27

Continue a list without publishing a partial cursor.

```asm
; Source    M   X   Instruction       Interpretation
04:BD27  16  16   CLC
04:BD28  16  16   ADC $0002         ; Add the destination adjustment to an unflagged word.
04:BD2B  16  16   STA $0501,Y       ; Write the destination. Its maximum is $7FFF plus $1FF0, leaving carry clear.
04:BD2E  16  16   TYA
04:BD2F  16  16   ADC #$0008        ; Advance Y by eight. This ADC inherits the destination carry.
04:BD32  16  16   TAY
04:BD33  16  16   TXA
04:BD34  16  16   ADC #$0006        ; Advance X by six for the next record, assuming Y did not wrap.
04:BD37  16  16   TAX
04:BD38  16  16   BRA $04:BCE2      ; Repeat at the width reset, bypassing the initial empty-list check.
```

### 04:BD3A

Finish the final destination and publish the queue end.

```asm
; Source    M   X   Instruction       Interpretation
04:BD3A  16  16   AND #$7FFF        ; Strip the end marker before computing the address.
04:BD3D  16  16   CLC
04:BD3E  16  16   ADC $0002         ; Add the adjustment. The bounded sum leaves carry clear for the cursor update.
04:BD41  16  16   STA $0501,Y       ; Store the last VRAM destination word.
04:BD44  16  16   SEP #$20          ; Narrow A, keeping X and Y wide.
04:BD46   8  16   TYA
04:BD47   8  16   ADC #$08          ; Advance the low byte of Y by the final eight-byte slot.
04:BD49   8  16   STA $00A4         ; Publish the new byte cursor once for the entire list.
```

### 04:BD4C

Return from an empty or completed pending selection.

```asm
; Source    M   X   Instruction       Interpretation
04:BD4C   8  16   PLB               ; Pull the remaining constant $06 into DBR, including on the empty-list branch.
04:BD4D   8  16   PLP               ; Restore status from the entry PHP.
```

### 04:BD4E

Resume the long caller.

```asm
; Source    M   X   Instruction       Interpretation
04:BD4E   8   8   RTL               ; The illustrated callers recover byte widths. The pending path has installed DBR $06.
```

## Sources

- `docs/bosses/review/toxic-seahorse/Art.md`
- `docs/bosses/review/crush-crawfish/Art.md`
- `EnemyExtractor/X3DynamicSpriteTiles.cs`
- `docs/parity/native-code/x3/x3-toxic-seahorse.md`
- `docs/parity/native-code/x3/x3-crush-crawfish.md`
- `docs/parity/native-code/x3/x3-wall-contact.md`

## Open questions

- X3DynamicSpriteTiles.ForFrame reconstructs supported direct-ROM poses individually. It does not simulate the pending latch, deferred queue, runtime source displacement, destination bias or global counter. Its explicit 128-record validation cap is an extractor safeguard. The native loop relies on the terminator, with no corresponding local count limit.
- The initial zero-length check occurs only before the loop. No local producer check enforces queue capacity or prevents address wrap. The byte cursor represents normal aligned offsets $00 through $F8. This review does not establish how competing writers or frame scheduling limit aggregate demand.
- The alternate entry and normal callers assume low WRAM mirrors for initial scratch writes. On the pending path the stacked constants select data bank $05 and then $06. The early nonpending path leaves DBR unchanged. No live bank or DMA trace was taken.
- Static descriptor and consumer checks establish memory layout only. They do not establish visible timing, retained graphics, rendering fidelity or complete actor parity.
- The full actor identity and other states reached through $03:AD14 were not inferred from this caller sample. Only offsets zero and two were followed. Script selection and the WRAM queue consumer are cited as external services.
