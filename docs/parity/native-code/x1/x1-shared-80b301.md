# X1 — Stage transfer lists, worker completion and VRAM queue publication

On X1 USA 1.0, $80:B301 takes an even byte offset in Y8, waits for a staging task and appends eight-byte DMA records. It returns after publishing the byte cursor, before any guaranteed queue drain. D is zero, DBR is normally $86 and short calls stay in program bank $80. At the terminating $FF compare A is $00FF, C and Z are set and N is clear. The M8/X8 return preserves those flags, with X holding the new queue cursor and Y just past the terminator. V is unspecified. The six reviewed callers use side effects and supply fresh inputs after returning. Across the 60 directory words, 44 distinct lists each contain one resource. Selectors $22, $2A and $48 request respectively $08A0, $0140 and $0200 more bytes than the staging worker writes. XSharp EnemyExtractor reads the five-byte directory and decodes the declared size. A native transfer simulation should retain a separate staging buffer, transfer counts and queue cursor. The reviewed C# decoder rejects unaligned X1 sizes while the native worker rounds positive ordinary sizes up to eight. All 44 lists use aligned lengths.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| D=$0000 | +$02 | 1 | Worker output countdown, initialized to eight per group. The caller reuses this scratch after the worker finishes. | `80:B2BF`, `80:B2D8`, `80:B2DA` |
| D=$0000 | +$02 | 2 | After staging, accumulated byte displacement within the current resource. Starts at zero before the first transfer pair. | `80:B33E`, `80:B35C`, `80:B366` |
| D=$0000 | +$04 | 2 | Unmasked VRAM destination. Bit 15 selects the last pair for this resource. | `80:B34D`, `80:B37B`, `80:B37D` |
| D=$0000 | +$06 | 2 | Starting source offset from the worker cache. | `80:B337`, `80:B359` |
| D=$0000 | +$08 | 2 | Current byte count used to advance the source for the next pair. | `80:B347`, `80:B364` |
| D=$0000 | +$10 | 2 | List address in DBR $86. Y indexes the ID, length and destination fields. | `80:B308`, `80:B30E`, `80:B340`, `80:B349` |
| Task $0030 + X | +$00 | 2 | State and countdown bytes. Registration writes $0101 and the wait writes $0102. | `80:8143`, `80:8118`, `80:80B5`, `80:80DE`, `80:80FC` |
| Task $0030 + X | +$02 | 2 | Entry in program bank $80. Worker X = $60 resolves to low RAM $0092. | `80:813E`, `80:80E6` |
| Task $0030 + X | +$04 | 2 | Saved S for a suspended task. Distinct from the fresh task stack at +$06. | `80:811B`, `80:8136`, `80:80F1`, `80:80F3` |
| D=$0000 | +$98 | 1 | ID of the staged resource. Worker uses 2*ID for its cache and 5*ID for the size and source descriptor. | `80:B31B`, `80:B277`, `80:B27F`, `80:B284` |
| D=$0000 | +$A0 | 1 | Active scheduler displacement, a multiple of sixteen. | `80:80DA`, `80:80E9`, `80:8116`, `80:80FA` |
| D=$0000 | +$A3 | 1 | Queue end in bytes. A saved X cursor survives each wait and is committed once after the sentinel. The consumer clears it. | `80:B30C`, `80:B383`, `80:8332`, `80:836F`, `80:8373` |
| D=$0000 | +$F1 | 1 | Directory displacement used by the sibling task. | `80:B3A9` |
| D=$0000 | +$F2 | 2 | Sibling list word in DBR. | `80:B3AE`, `80:B3B4` |
| D=$0000 | +$F4 | 1 | Pending byte. The M16 wait also reads the zero low byte of the adjacent indirect pointer. | `80:B26A`, `80:B325`, `80:B296`, `80:B2FC` |
| D=$0000 | +$F5 | 3 | Long source base with low word zero. Y16 is the source address. Each wrap increments the bank and reloads Y with $8000. | `80:B296`, `80:B29D`, `80:B2A5`, `80:B2AC`, `80:B2AF` |
| D=$0000 | +$F8 | 2 | Staging offset. The direct service restores the cached start over the worker end. The sibling leaves the end in place. | `80:B303`, `80:B285`, `80:B2FA`, `80:B339`, `80:B3DD` |
| D=$0000 | +$FA | 2 | Remaining eight-byte groups. Every multiple of 32 before decrement permits a conditional scheduling checkpoint. | `80:B294`, `80:B2DC`, `80:B2DE`, `80:B2EF` |
| Low WRAM | $1F7A | 1 | Stage byte doubled and increased by four to form a directory offset. | `80:9952`, `80:9C24`, `80:9C53` |
| Bank $7F | $8000 + 2*ID | 2 | Starting source word sampled before writing the first group. | `80:B287`, `80:B333`, `80:B3D9` |
| Queue $0500 + X | +$00 | 1 | VRAM control $80. | `80:B371`, `80:8342`, `80:8345` |
| Queue $0500 + X | +$01 | 2 | VRAM word address with the list flag removed. | `80:B352`, `80:834A`, `80:834D` |
| Queue $0500 + X | +$03 | 2 | Transfer length in bytes from the pair, independent of the staging length. | `80:B344`, `80:8350`, `80:8353` |
| Queue $0500 + X | +$05 | 3 | Source offset and bank. The bank stays $7F even when the source displacement changes. | `80:B35E`, `80:B36C`, `80:8356`, `80:835E` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:994D` | `01 B3` | `80` | `80:B301` | `80:994C` | Checkpoint common list. |
| `80:995B` | `01 B3` | `80` | `80:B301` | `80:995A` | Checkpoint stage list. |
| `80:999C` | `01 B3` | `80` | `80:B301` | `80:999B` | Preload common list. |
| `80:99AD` | `01 B3` | `80` | `80:B301` | `80:99AC` | Preload second list. |
| `80:9C42` | `01 B3` | `80` | `80:B301` | `80:9C41` | Transition common list. |
| `80:9C5C` | `01 B3` | `80` | `80:B301` | `80:9C5B` | Transition stage list. |
| `80:9E49` | `01 B3` | `80` | `80:B301` | `80:9E48` | Two-record list. |
| `80:9950` | `00 81` | `80` | `80:8100` | `80:994F` | Explicit scheduling handoff. |
| `80:99A2` | `00 81` | `80` | `80:8100` | `80:99A1` | Explicit scheduling handoff. |
| `80:9C51` | `00 81` | `80` | `80:8100` | `80:9C50` | Explicit scheduling handoff. |
| `80:8A4D` | `00 81` | `80` | `80:8100` | `80:8A4C` | Explicit scheduling handoff. |
| `80:999F` | `45 8A` | `80` | `80:8A45` | `80:999E` | Intervening preload work. |
| `80:993F` | `11 80 82` | encoded | `82:8011` | `80:993E` | Adjacent long setup helper with saved status. |
| `80:9C3C` | `11 80 82` | encoded | `82:8011` | `80:9C3B` | Adjacent long setup helper with saved status. |
| `80:9E56` | `11 80 82` | encoded | `82:8011` | `80:9E55` | Adjacent long setup helper with saved status. |
| `80:9E50` | `00 80 82` | encoded | `82:8000` | `80:9E4F` | Adjacent long helper with explicit X argument. |
| `80:B320` | `52 B2` | `80` | `80:B252` | `80:B31F` | Register a worker. |
| `80:B323` | `00 81` | `80` | `80:8100` | `80:B322` | Wait using saved M16/X8. |
| `86:F56F` | `E7 F5` | `86` | `86:F5E7` | `80:B305` | Y = $00. ID $0A, two $0800 transfers to $6800 and $6C00, with source displacements zero and $0800. |
| `86:F573` | `F7 F5` | `86` | `86:F5F7` | `80:B305` | Y = $04. Stage zero, ID $1B, $4800 bytes to VRAM word $1100. |
| `86:F585` | `2D F6` | `86` | `86:F62D` | `80:B305` | Y = $16. Stage nine, ID $91, $7D20 bytes to word $1100. |
| `86:F587` | `2D F6` | `86` | `86:F62D` | `80:B305` | Y = $18. Stage ten shares the stage-nine list. |
| `86:F58D` | `3F F6` | `86` | `86:F63F` | `80:B305` | Y = $1E. Alias of the common setup list. |
| `86:F58F` | `3F F6` | `86` | `86:F63F` | `80:B305` | Y = $20. Common ID $0F, $0F00 bytes to word $0080. |
| `86:F591` | `45 F6` | `86` | `86:F645` | `80:B305` | Y = $22. ID $11, two $0600 requests against a $0360 staging length. |
| `86:F599` | `61 F6` | `86` | `86:F661` | `80:B305` | Y = $2A. ID $17, $0400 bytes to word $6000 after staging $02C0. |
| `86:F5B7` | `91 F6` | `86` | `86:F691` | `80:B305` | Y = $48. ID $52, $2100 bytes to word $1100 after staging $1F00. |
| `80:B264` | `3B 81` | `80` | `80:813B` | `80:B263` | Register the worker. |
| `80:B25F` | `71 B2` | `80` | `80:B271` | `80:B25E` | The loaded word is stored at $0092. JMP ($0032,X) with X = $60 at $80:80E6 interprets it in program bank $80. |
| `80:B2E7` | `21 81` | `80` | `80:8121` | `80:B2E6` | Periodic conditional handoff. |
| `80:B2FF` | `F8 80` | `80` | `80:80F8` | `80:B2FE` | Task exit. |
| `80:8139` | `99 80` | `80` | `80:8099` | `80:8138` | Wait for the scheduler event. |
| `80:B39C` | `3B 81` | `80` | `80:813B` | `80:B39B` | Install the sibling task. |
| `80:B397` | `A3 B3` | `80` | `80:B3A3` | `80:B396` | The sibling entry word is stored at $0042 and dispatched in bank $80 with X = $10. |
| `80:B3C6` | `52 B2` | `80` | `80:B252` | `80:B3C5` | Sibling worker registration. |
| `80:B3C9` | `00 81` | `80` | `80:8100` | `80:B3C8` | Sibling wait. |
| `80:B42A` | `F8 80` | `80` | `80:80F8` | `80:B429` | Retire the sibling task. |
| `80:8408` | `C8 82` | `80` | `80:82C8` | `80:8407` | Gated NMI display call. |
| `80:845C` | `C8 82` | `80` | `80:82C8` | `80:845B` | Alternate NMI display call. |
| `80:B387` | `8A B3` | `80` | `80:B38A` | `80:B386` | Register the sibling list task. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:801B

Set the usual absolute and indirect data bank at startup.

```asm
; Source    M   X   Instruction       Interpretation
80:801B   8   8   LDA #$86          ; Push the byte $86.
80:801D   8   8   PHA
80:801E   8   8   PLB               ; DBR supplies $86 for the list and resource directories. It does not set the program bank.
```

### 80:993C

Checkpoint setup requests a common list, yields, then selects by stage.

```asm
; Source    M   X   Instruction       Interpretation
80:993C   8   8   LDY #$12
80:993E   8   8   JSL $828011       ; This long helper saves status and direct page.
80:9942   8   8   JSR $8100
80:9945   8   8   LDX #$01
80:9947   8   8   JSR $8B90
80:994A   8   8   LDY #$20          ; Load the byte displacement $20.
80:994C   8   8   JSR $B301         ; Submit common resources before another explicit yield.
80:994F   8   8   JSR $8100
80:9952   8   8   LDA $1F7A         ; Read the current stage byte.
80:9955   8   8   ASL A
80:9956   8   8   CLC
80:9957   8   8   ADC #$04
80:9959   8   8   TAY               ; Y8 = (stage * 2 + 4) modulo 256.
80:995A   8   8   JSR $B301         ; Submit the stage list.
80:995D   8   8   STZ $1F81         ; Checkpoint selection continues without testing returned flags.
80:9960   8   8   LDA $1F7F
80:9963   8   8   BEQ $80:996A
80:9965   8   8   LDA #$03
80:9967   8   8   STA $1F81
80:996A   8   8   JSR $9F0F
```

### 80:9989

First checkpoint preload uses two fixed byte offsets.

```asm
; Source    M   X   Instruction       Interpretation
80:9989   8   8   LDX $D4
80:998B   8   8   BNE $80:99D7      ; A set preload latch bypasses both requests.
80:998D   8   8   INC $D4           ; Mark the first visit before the calls.
80:998F   8   8   LDX #$00
80:9991   8   8   JSR $8B90
80:9994   8   8   LDX #$01
80:9996   8   8   JSR $8B90
80:9999   8   8   LDY #$20
80:999B   8   8   JSR $B301         ; The first submission uses $20.
80:999E   8   8   JSR $8A45         ; The helper itself tail-calls the scheduler.
80:99A1   8   8   JSR $8100         ; Yield once more.
80:99A4   8   8   LDA #$00
80:99A6   8   8   STA $7F8400       ; Clear a separate byte at $7F:8400.
80:99AA   8   8   LDY #$2A
80:99AC   8   8   JSR $B301         ; Y = $2A selects a $0400-byte transfer from a $02C0-byte resource.
80:99AF   8   8   LDA $1F82
80:99B2   8   8   BNE $80:99B7      ; Subsequent work depends on $1F82, not return status.
80:99B4   8   8   JSR $DB70
80:99B7   8   8   JSR $9DB4
80:99BA   8   8   LDA #$01
80:99BC   8   8   STA $1F82
```

### 80:9C1D

The stage-nine transition also derives its second list from the current stage.

```asm
; Source    M   X   Instruction       Interpretation
80:9C1D   8   8   BIT $1F7C
80:9C20   8   8   BVS $80:9C0E      ; A prior visit marked by bit 6 skips this route.
80:9C22   8   8   LDA #$09
80:9C24   8   8   STA $1F7A         ; Write stage 9.
80:9C27   8   8   LDA #$40
80:9C29   8   8   TSB $1F7C         ; Set the route bit.
80:9C2C   8   8   STZ $1F08
80:9C2F   8   8   LDX #$00
80:9C31   8   8   JSR $8B90
80:9C34   8   8   LDX #$01
80:9C36   8   8   JSR $8B90
80:9C39   8   8   LDY #$12
80:9C3B   8   8   JSL $828011
80:9C3F   8   8   LDY #$20
80:9C41   8   8   JSR $B301         ; First Y is $20.
80:9C44   8   8   JSR $891B
80:9C47   8   8   JSR $DB55
80:9C4A   8   8   JSR $8BCB
80:9C4D   8   8   JSR $8A45
80:9C50   8   8   JSR $8100         ; Yield before sampling the stage again.
80:9C53   8   8   LDA $1F7A
80:9C56   8   8   ASL A
80:9C57   8   8   CLC
80:9C58   8   8   ADC #$04
80:9C5A   8   8   TAY               ; If the stage is still 9, Y is $16.
80:9C5B   8   8   JSR $B301         ; Dispatch using that computed byte.
80:9C5E   8   8   LDA #$03
80:9C60   8   8   STA $1F81         ; Set checkpoint selector three unconditionally.
```

### 80:9E46

An additional direct caller demonstrates the two-record list at offset zero.

```asm
; Source    M   X   Instruction       Interpretation
80:9E46   8   8   LDY #$00          ; Offset zero is a valid list.
80:9E48   8   8   JSR $B301         ; Append two descriptors for one staged resource.
80:9E4B   8   8   LDX #$20
80:9E4D   8   8   LDY #$1C
80:9E4F   8   8   JSL $828000       ; Reload the following helper arguments.
80:9E53   8   8   LDY #$A0
80:9E55   8   8   JSL $828011
80:9E59   8   8   JSR $8100         ; Yield before the next group setup.
80:9E5C   8   8   JSR $B08B
80:9E5F   8   8   JSR $8100
```

### 80:8A45

This helper adds a scheduling handoff between the two preload calls.

```asm
; Source    M   X   Instruction       Interpretation
80:8A45   8   8   JSR $8A4F
80:8A48   8   8   LDA #$07
80:8A4A   8   8   TSB $A2           ; Set three transfer flags in $A2.
80:8A4C   8   8   JMP $8100         ; Tail-call the scheduling helper with the current short return.
```

### 80:B301

Read a near list pointer and wait for each requested worker.

```asm
; Source    M   X   Instruction       Interpretation
80:B301   8   8   REP #$20          ; Force M16 but rely on the caller for X8. The immediate LDY at $B30A is one byte.
80:B303  16   8   STZ $F8           ; Start staging at offset zero for every call.
80:B305  16   8   LDA $F56F,Y       ; DBR:$F56F + Y holds an absolute word in bank $86. Do not double the input again.
80:B308  16   8   STA $10           ; Save the list address on direct page zero.
80:B30A  16   8   LDY #$00
80:B30C  16   8   LDX $A3           ; Snapshot queue cursor $A3 in X8 before yielding.
80:B30E  16   8   LDA ($10),Y       ; Read a word through DBR and keep only its first byte.
80:B310  16   8   INY               ; Y advances by one even on the sentinel.
80:B311  16   8   AND #$00FF
80:B314  16   8   CMP #$00FF
80:B317  16   8   BEQ $80:B381      ; $FF ends the entire list. The equality comparison sets C and Z.
80:B319  16   8   SEP #$20
80:B31B   8   8   STA $98           ; Save the resource ID byte.
80:B31D   8   8   REP #$20
80:B31F  16   8   JSR $B252         ; Schedule one worker and set pending.
80:B322  16   8   JSR $8100         ; Yield at least once before testing completion.
80:B325  16   8   LDA $F4           ; M16 reads both pending $F4 and the low byte of the worker pointer at $F5. The worker clears $F5.
80:B327  16   8   BNE $80:B322      ; Repeat the yield while the combined word is nonzero.
80:B329  16   8   PHX               ; Save the original queue cursor as a byte.
80:B32A  16   8   REP #$10
80:B32C  16  16   LDA $98
80:B32E  16  16   AND #$00FF
80:B331  16  16   ASL A
80:B332  16  16   TAX               ; X16 = twice the zero-extended ID.
80:B333  16  16   LDA $7F8000,X     ; Read the recorded starting offset in bank $7F.
80:B337  16  16   STA $06           ; Use this offset as the transfer base.
80:B339  16  16   STA $F8           ; Restore the start to $F8, replacing the worker end. The sibling at $B3A3 omits this store.
80:B33B  16  16   SEP #$10
80:B33D  16   8   PLX               ; Restore the saved queue cursor with X8. Do not reload $A3 after the wait.
```

### 80:B33E

Each resource is followed by one or more four-byte transfer pairs.

```asm
; Source    M   X   Instruction       Interpretation
80:B33E  16   8   STZ $02           ; Reset the running source displacement for this resource.
80:B340  16   8   LDA ($10),Y       ; Fetch an unscaled 16-bit byte count.
80:B342  16   8   INY
80:B343  16   8   INY
80:B344  16   8   STA $0503,X       ; Queue the count unchanged.
80:B347  16   8   STA $08
80:B349  16   8   LDA ($10),Y       ; Fetch a VRAM word address containing a high end bit.
80:B34B  16   8   INY
80:B34C  16   8   INY
80:B34D  16   8   STA $04           ; Keep the original word for the list test.
80:B34F  16   8   AND #$7FFF
80:B352  16   8   STA $0501,X       ; Store destination & $7FFF.
80:B355  16   8   LDA #$0000
80:B358  16   8   CLC
80:B359  16   8   ADC $06
80:B35B  16   8   CLC
80:B35C  16   8   ADC $02
80:B35E  16   8   STA $0505,X       ; Write base plus all prior byte counts modulo $10000.
80:B361  16   8   LDA $02
80:B363  16   8   CLC
80:B364  16   8   ADC $08
80:B366  16   8   STA $02           ; Advance the source displacement by this count.
80:B368  16   8   SEP #$20
80:B36A   8   8   LDA #$7F
80:B36C   8   8   STA $0507,X       ; Source bank $7F.
80:B36F   8   8   LDA #$80
80:B371   8   8   STA $0500,X       ; Write VRAM control $80 after the other fields.
80:B374   8   8   TXA
80:B375   8   8   CLC
80:B376   8   8   ADC #$08          ; Advance the local cursor by eight in byte mode with no overflow check.
80:B378   8   8   TAX
80:B379   8   8   REP #$20
80:B37B  16   8   LDA $04
80:B37D  16   8   BPL $80:B340      ; Bit 15 clear reads another pair for this same ID.
80:B37F  16   8   BRA $80:B30E      ; Bit 15 set resumes the outer ID loop. Only $FF ends the list.
```

### 80:B381

Publish the updated cursor and return to the short caller.

```asm
; Source    M   X   Instruction       Interpretation
80:B381  16   8   SEP #$20          ; Restore M8. A is still $FF and Y points past the terminator.
80:B383   8   8   STX $A3           ; Only now does $A3 reflect the added records. X8 holds the end offset.
80:B385   8   8   RTS               ; RTS leaves the compare flags intact.
```

### 80:B252

Register the worker at scheduler displacement $60 while protecting caller state.

```asm
; Source    M   X   Instruction       Interpretation
80:B252  16   8   PHX               ; Save X and Y at their original widths.
80:B253  16   8   PHY
80:B254  16   8   PHP
80:B255  16   8   PHD
80:B256  16   8   REP #$20
80:B258  16   8   SEP #$10
80:B25A  16   8   LDA #$0000
80:B25D  16   8   TCD               ; Force direct page zero for registration.
80:B25E  16   8   LDA #$B271        ; Pass program word $B271 as data.
80:B261  16   8   LDX #$60          ; Use the last task record at $0090.
80:B263  16   8   JSR $813B         ; Install the entry and state before setting pending.
80:B266  16   8   SEP #$20
80:B268   8   8   LDA #$01
80:B26A   8   8   STA $F4           ; Set the busy byte to one.
80:B26C   8   8   PLD
80:B26D   8   8   PLP               ; Restore M16/X8 for $B301.
```

### 80:B26E

Restore list Y and queue X.

```asm
; Source    M   X   Instruction       Interpretation
80:B26E  16   8   PLY
80:B26F  16   8   PLX
80:B270  16   8   RTS               ; Return to the submitter. No wait has taken place yet.
```

### 80:813B

Install a local task address in the scheduler record selected by X.

```asm
; Source    M   X   Instruction       Interpretation
80:813B  16   8   PHP
80:813C  16   8   REP #$20
80:813E  16   8   STA $32,X         ; Store the word at $32+X.
80:8140  16   8   LDA #$0101
80:8143  16   8   STA $30,X         ; The low state and initial countdown both become one.
80:8145  16   8   PLP               ; Restore the registering routine status.
```

### 80:8146

Return to registration.

```asm
; Source    M   X   Instruction       Interpretation
80:8146  16   8   RTS               ; The $B252 and $B38A calls both resume with M16/X8.
```

### 80:B271

Fresh worker entry. Index the five-byte size and source directory, then process eight output positions per block.

```asm
; Source    M   X   Instruction       Interpretation
80:B271   8   8   REP #$30
80:B273  16  16   LDA #$0000
80:B276  16  16   TCD               ; Reset D to zero.
80:B277  16  16   LDA $98
80:B279  16  16   AND #$00FF        ; Zero-extend the shared resource byte.
80:B27C  16  16   STA $00
80:B27E  16  16   ASL A
80:B27F  16  16   TAX               ; X = 2 * ID for the starting-offset cache.
80:B280  16  16   ASL A
80:B281  16  16   CLC
80:B282  16  16   ADC $00
80:B284  16  16   TAY               ; Y = 5 * ID for $86:F6F7. With an eight-bit ID the preceding addition cannot carry.
80:B285  16  16   LDA $F8
80:B287  16  16   STA $7F8000,X     ; Record the starting offset before writing any output.
80:B28B  16  16   LDA $F6F7,Y       ; Fetch the declared length word.
80:B28E  16  16   ADC #$0007        ; Compute (length + 7) >> 3 using 16-bit arithmetic.
80:B291  16  16   LSR A
80:B292  16  16   LSR A
80:B293  16  16   LSR A
80:B294  16  16   STA $FA           ; Remaining output groups of eight.
80:B296  16  16   STZ $F5           ; Zero both low pointer bytes, including $F5 next to pending.
80:B298  16  16   SEP #$20
80:B29A   8  16   LDA $F6FB,Y
80:B29D   8  16   STA $F7           ; Install the directory source bank.
80:B29F   8  16   LDX $F6F9,Y       ; Load the source word at directory offset two.
80:B2A2   8  16   TXY
80:B2A3   8  16   LDX $F8           ; Use the staging offset as output X16.
80:B2A5   8  16   LDA [$F5],Y
80:B2A7   8  16   STA $00
80:B2A9   8  16   INY
80:B2AA   8  16   BNE $80:B2B1      ; On a Y wrap continue at $8000 in the next bank.
80:B2AC   8  16   LDY #$8000
80:B2AF   8  16   INC $F7
80:B2B1   8  16   LDA [$F5],Y       ; Read the shared byte for this group.
80:B2B3   8  16   STA $01
80:B2B5   8  16   INY
80:B2B6   8  16   BNE $80:B2BD
80:B2B8   8  16   LDY #$8000
80:B2BB   8  16   INC $F7
80:B2BD   8  16   LDA #$08
80:B2BF   8  16   STA $02           ; Eight output positions.
80:B2C1   8  16   ASL $00           ; Select the high control bit first.
80:B2C3   8  16   BCS $80:B2C9      ; Carry set advances the source for a new value.
80:B2C5   8  16   LDA $01
80:B2C7   8  16   BRA $80:B2D3      ; Clear carry reuses the shared byte.
```

### 80:B2C9

Advance the input when selected, then commit one staging byte.

```asm
; Source    M   X   Instruction       Interpretation
80:B2C9   8  16   LDA [$F5],Y
80:B2CB   8  16   INY
80:B2CC   8  16   BNE $80:B2D3      ; Handle the same bank boundary on the extra input read.
80:B2CE   8  16   LDY #$8000
80:B2D1   8  16   INC $F7
80:B2D3   8  16   STA $7F0000,X     ; Write at $7F:0000 plus X16.
80:B2D7   8  16   INX
80:B2D8   8  16   DEC $02
80:B2DA   8  16   BNE $80:B2C1      ; Repeat until all eight positions are written.
80:B2DC   8  16   LDA $FA
80:B2DE   8  16   AND #$1F          ; Test remaining group count modulo 32 before decrementing.
80:B2E0   8  16   BNE $80:B2ED      ; Skip the scheduling check except at multiples of 32.
80:B2E2   8  16   PHX
80:B2E3   8  16   PHY
80:B2E4   8  16   PHP
80:B2E5   8  16   PHB
80:B2E6   8  16   JSR $8121         ; The conditional scheduling helper may return immediately.
80:B2E9   8  16   PLB
80:B2EA   8  16   PLP               ; Restore byte A and word indexes.
```

### 80:B2EB

Finish only after the final group and a range check.

```asm
; Source    M   X   Instruction       Interpretation
80:B2EB   8  16   PLY
80:B2EC   8  16   PLX
80:B2ED   8  16   REP #$20
80:B2EF  16  16   DEC $FA           ; Decrement the entire group word. No initial zero check.
80:B2F1  16  16   SEP #$20
80:B2F3   8  16   BNE $80:B2A5      ; Repeat on a nonzero count.
80:B2F5   8  16   CPX #$8000        ; Compare the final X against $8000.
80:B2F8   8  16   BCS $80:B2F8      ; Carry set repeats this branch without clearing pending.
80:B2FA   8  16   STX $F8           ; Record the end offset.
80:B2FC   8  16   STZ $F4           ; Only then clear pending.
80:B2FE   8  16   JMP $80F8         ; Retire the worker via a same-bank jump.
```

### 80:8100

Unconditional scheduler handoff from $B322.

```asm
; Source    M   X   Instruction       Interpretation
80:8100  16   8   PHX               ; Save both byte indexes before forcing widths. $B322 enters in M16/X8 and the outer setup callers in M8/X8.
80:8101  16   8   PHY
80:8102  16   8   PHP               ; Save status before width changes.
80:8103  16   8   REP #$20
80:8105  16   8   SEP #$10
80:8107  16   8   LDA #$0102        ; Set state two and countdown one.
80:810A  16   8   BRA $80:8116      ; Join the stack-saving path.
```

### 80:8116

Save the sleeping task context.

```asm
; Source    M   X   Instruction       Interpretation
80:8116  16   8   LDX $A0           ; Identify the current task by its byte displacement.
80:8118  16   8   STA $30,X         ; Install the wait word.
80:811A  16   8   TSC
80:811B  16   8   STA $34,X         ; Record S after the pushes.
80:811D  16   8   SEP #$30
80:811F   8   8   BRA $80:80B9      ; Continue scheduling without returning locally.
```

### 80:8121

Conditional worker checkpoint.

```asm
; Source    M   X   Instruction       Interpretation
80:8121   8  16   BIT $0B9D         ; Test the sign of the scheduler event byte.
80:8124   8  16   BMI $80:8127      ; Only negative values enter the handoff.
80:8126   8  16   RTS               ; Otherwise continue the worker immediately.
```

### 80:8127

When pending, save the worker with sixteen-bit indexes.

```asm
; Source    M   X   Instruction       Interpretation
80:8127   8  16   PHX
80:8128   8  16   PHY
80:8129   8  16   PHP               ; Capture M8/X16 before narrowing the indexes.
80:812A   8  16   REP #$20
80:812C  16  16   SEP #$10
80:812E  16   8   LDX $A0
80:8130  16   8   LDA #$0102
80:8133  16   8   STA $30,X
80:8135  16   8   TSC
80:8136  16   8   STA $34,X         ; Save the worker stack.
80:8138  16   8   JMP $8099         ; Go to the event wait instead of the regular next-slot entry.
```

### 80:8099

Start or resume ordinary tasks using the scheduler event.

```asm
; Source    M   X   Instruction       Interpretation
80:8099  16   8   REP #$10          ; This worker handoff arrives M16/X8. Other paths enter M8/X8 before the same width reset.
80:809B  16  16   LDX #$02FF
80:809E  16  16   TXS
80:809F  16  16   SEP #$30
80:80A1   8   8   LDA $0B9D
80:80A4   8   8   BEQ $80:80A1      ; Wait for a posted event.
80:80A6   8   8   INC $0B9B
80:80A9   8   8   LDX #$00
80:80AB   8   8   LDA $30,X
80:80AD   8   8   CMP #$01
80:80AF   8   8   BEQ $80:80DA      ; One starts a task.
80:80B1   8   8   CMP #$02
80:80B3   8   8   BNE $80:80B9      ; Skip other states except two.
80:80B5   8   8   DEC $31,X
80:80B7   8   8   BEQ $80:80E9      ; Resume when the byte countdown reaches zero.
```

### 80:80B9

Advance X by one task record.

```asm
; Source    M   X   Instruction       Interpretation
80:80B9   8   8   TXA
80:80BA   8   8   CLC
80:80BB   8   8   ADC #$10
80:80BD   8   8   TAX
80:80BE   8   8   CPX #$60
80:80C0   8   8   BEQ $80:80CC      ; Special handling for the last record at offset $60.
80:80C2   8   8   CPX #$70
80:80C4   8   8   BNE $80:80AB      ; Loop for ordinary records.
80:80C6   8   8   STZ $0B9D
80:80C9   8   8   JMP $8099         ; Restart the event wait.
```

### 80:80CC

The worker slot distinguishes zero, one and values above one.

```asm
; Source    M   X   Instruction       Interpretation
80:80CC   8   8   STZ $0B9D
80:80CF   8   8   LDA $30,X
80:80D1   8   8   CMP #$01
80:80D3   8   8   BEQ $80:80DA      ; One selects a fresh context.
80:80D5   8   8   BCS $80:80E9      ; Larger values go directly to restore without the ordinary countdown.
80:80D7   8   8   JMP $8099
```

### 80:80DA

Load the fresh task stack and enter the program-bank word.

```asm
; Source    M   X   Instruction       Interpretation
80:80DA   8   8   STX $A0
80:80DC   8   8   LDA #$03
80:80DE   8   8   STA $30,X         ; Mark running.
80:80E0   8   8   LDA $37,X
80:80E2   8   8   XBA
80:80E3   8   8   LDA $36,X
80:80E5   8   8   TCS               ; Install the full stack from the saved high and low bytes.
80:80E6   8   8   JMP ($0032,X)     ; JMP reads low WRAM at $0032 + X. X = $60 selects $0092 and the target bank stays $80.
```

### 80:80E9

Resume through the stack saved by a scheduler call.

```asm
; Source    M   X   Instruction       Interpretation
80:80E9   8   8   STX $A0
80:80EB   8   8   LDA #$03
80:80ED   8   8   STA $30,X         ; Mark the task active.
80:80EF   8   8   REP #$30
80:80F1  16  16   LDA $34,X
80:80F3  16  16   TCS               ; Switch stacks before restoring P.
80:80F4  16  16   PLP               ; Restore M16/X8 for $B322 or M8/X16 for the worker checkpoint.
```

### 80:80F5

Restore the matching index widths before the short return.

```asm
; Source    M   X   Instruction       Interpretation
80:80F5  16   8   PLY               ; The list reader restores byte Y and X. The worker restores word Y and X.
80:80F6  16   8   PLX
80:80F7  16   8   RTS               ; Resume after the original JSR.
```

### 80:80F8

End a task and resume traversal.

```asm
; Source    M   X   Instruction       Interpretation
80:80F8   8  16   SEP #$30          ; M8/X16 from the worker or M8/X8 from the sibling task.
80:80FA   8   8   LDX $A0
80:80FC   8   8   STZ $30,X         ; Mark the record inactive.
80:80FE   8   8   BRA $80:80B9
```

### 80:B38A

Related registration path for a separate list task.

```asm
; Source    M   X   Instruction       Interpretation
80:B38A   8   8   PHX               ; Byte-width wrapper context assumed. PHP captures the original status.
80:B38B   8   8   PHY
80:B38C   8   8   PHP
80:B38D   8   8   PHD
80:B38E   8   8   REP #$20
80:B390  16   8   SEP #$10
80:B392  16   8   LDA #$0000
80:B395  16   8   TCD
80:B396  16   8   LDA #$B3A3        ; Select the sibling entry $B3A3.
80:B399  16   8   LDX #$10          ; Register at displacement $10 instead of $60.
80:B39B  16   8   JSR $813B         ; The same helper now installs the entry at $0042.
80:B39E  16   8   PLD
80:B39F  16   8   PLP
```

### 80:B3A0

Restore the registering caller after PLP.

```asm
; Source    M   X   Instruction       Interpretation
80:B3A0   8   8   PLY
80:B3A1   8   8   PLX
80:B3A2   8   8   RTS               ; Short return to the wrapper.
```

### 80:B3A3

Compare the scheduled variant with the directly called reader.

```asm
; Source    M   X   Instruction       Interpretation
80:B3A3   8   8   REP #$20
80:B3A5  16   8   SEP #$10          ; Force X8 explicitly.
80:B3A7  16   8   STZ $F8
80:B3A9  16   8   LDY $F1           ; Take the directory displacement from $F1 rather than incoming Y.
80:B3AB  16   8   LDA $F56F,Y
80:B3AE  16   8   STA $F2           ; Store the list word at $F2.
80:B3B0  16   8   LDY #$00
80:B3B2  16   8   LDX $A3
80:B3B4  16   8   LDA ($F2),Y
80:B3B6  16   8   INY
80:B3B7  16   8   AND #$00FF
80:B3BA  16   8   CMP #$00FF
80:B3BD  16   8   BEQ $80:B425      ; Stop at the same $FF terminator.
80:B3BF  16   8   SEP #$20
80:B3C1   8   8   STA $98
80:B3C3   8   8   REP #$20
80:B3C5  16   8   JSR $B252         ; Register the same staging worker.
80:B3C8  16   8   JSR $8100
80:B3CB  16   8   LDA $F4
80:B3CD  16   8   BNE $80:B3C8      ; Wait while the pending word is nonzero.
80:B3CF  16   8   PHX
80:B3D0  16   8   REP #$10
80:B3D2  16  16   LDA $98
80:B3D4  16  16   AND #$00FF
80:B3D7  16  16   ASL A
80:B3D8  16  16   TAX
80:B3D9  16  16   LDA $7F8000,X     ; Recover the resource starting offset.
80:B3DD  16  16   STA $06           ; Store only $06. The worker end remains in $F8. The verified lists contain no second ID to expose this during a list.
80:B3DF  16  16   SEP #$10
80:B3E1  16   8   PLX
80:B3E2  16   8   STZ $02           ; Reset displacement for the new ID.
80:B3E4  16   8   LDA ($F2),Y
80:B3E6  16   8   INY
80:B3E7  16   8   INY
80:B3E8  16   8   STA $0503,X       ; Queue the raw transfer length.
80:B3EB  16   8   STA $08
80:B3ED  16   8   LDA ($F2),Y
80:B3EF  16   8   INY
80:B3F0  16   8   INY
80:B3F1  16   8   STA $04
80:B3F3  16   8   AND #$7FFF
80:B3F6  16   8   STA $0501,X       ; Queue the masked destination.
80:B3F9  16   8   LDA #$0000
80:B3FC  16   8   CLC
80:B3FD  16   8   ADC $06
80:B3FF  16   8   CLC
80:B400  16   8   ADC $02
80:B402  16   8   STA $0505,X       ; Queue the base plus displacement.
80:B405  16   8   LDA $02
80:B407  16   8   CLC
80:B408  16   8   ADC $08
80:B40A  16   8   STA $02
80:B40C  16   8   SEP #$20
80:B40E   8   8   LDA #$7F
80:B410   8   8   STA $0507,X       ; Set source bank $7F.
80:B413   8   8   LDA #$80
80:B415   8   8   STA $0500,X       ; Set control $80.
80:B418   8   8   TXA
80:B419   8   8   CLC
80:B41A   8   8   ADC #$08
80:B41C   8   8   TAX
80:B41D   8   8   REP #$20
80:B41F  16   8   LDA $04
80:B421  16   8   BPL $80:B3E4      ; Repeat pairs while the raw destination is nonnegative.
80:B423  16   8   BRA $80:B3B4      ; Resume the outer loop.
```

### 80:B425

Publish and terminate the task.

```asm
; Source    M   X   Instruction       Interpretation
80:B425  16   8   SEP #$20
80:B427   8   8   STX $A3           ; Commit the byte cursor.
80:B429   8   8   JMP $80F8         ; Jump to scheduler task retirement rather than using RTS.
```

### 80:83FC

Normal NMI path gates the consumer on two pending flags.

```asm
; Source    M   X   Instruction       Interpretation
80:83FC   8   8   LDA $0B9D
80:83FF   8   8   ORA $0BA0
80:8402   8   8   BNE $80:8421      ; If either byte is set, skip both transfer calls.
80:8404   8   8   JSR $81E3
80:8407   8   8   JSR $82C8         ; The second display routine drains this queue.
```

### 80:8458

The alternate NMI path calls the consumer directly.

```asm
; Source    M   X   Instruction       Interpretation
80:8458   8   8   JSR $81E3
80:845B   8   8   JSR $82C8         ; No $83FC test on this path.
```

### 80:82C8

Select whether to run an earlier transfer pass.

```asm
; Source    M   X   Instruction       Interpretation
80:82C8   8   8   LDA $A2
80:82CA   8   8   BEQ $80:8332      ; Zero $A2 goes directly to $8332 already in byte mode.
80:82CC   8   8   REP #$10          ; Otherwise use wide indexes in the preceding pass.
```

### 80:8330

Restore byte registers for the queue after the earlier pass.

```asm
; Source    M   X   Instruction       Interpretation
80:8330   8  16   SEP #$30          ; The direct branch bypasses this reset.
```

### 80:8332

The consumer uses the byte cursor as an exclusive queue limit.

```asm
; Source    M   X   Instruction       Interpretation
80:8332   8   8   LDA $A3
80:8334   8   8   BEQ $80:8378      ; A zero end offset suppresses this queue.
80:8336   8   8   LDA #$18
80:8338   8   8   STA $4301         ; Target VRAM data registers starting at $2118.
80:833B   8   8   LDA #$01
80:833D   8   8   STA $4300         ; Select DMA mode 1 on channel zero.
80:8340   8   8   LDX #$00
80:8342   8   8   LDA $0500,X
80:8345   8   8   STA $2115         ; Transfer the control byte to $2115.
80:8348   8   8   REP #$21          ; Clear carry and use word transfers for three fields.
80:834A  16   8   LDA $0501,X
80:834D  16   8   STA $2116         ; Program the VRAM word destination.
80:8350  16   8   LDA $0503,X
80:8353  16   8   STA $4305         ; Program the byte count.
80:8356  16   8   LDA $0505,X
80:8359  16   8   STA $4302         ; Program the source low word.
80:835C  16   8   SEP #$20
80:835E   8   8   LDA $0507,X
80:8361   8   8   STA $4304         ; Program the source bank.
80:8364   8   8   LDA #$01
80:8366   8   8   STA $420B         ; Start channel zero.
80:8369   8   8   TXA
80:836A   8   8   ADC #$08          ; Advance X by eight using the carry cleared at $8348.
80:836C   8   8   BCS $80:836C      ; A carry enters a self-loop.
80:836E   8   8   TAX
80:836F   8   8   CPX $A3
80:8371   8   8   BNE $80:8342      ; Continue until X equals the published cursor.
80:8373   8   8   STZ $A3           ; Clear the consumed queue cursor.
80:8375   8   8   STZ $1F25
```

### 80:B386

Long wrapper for the sibling registration path.

```asm
; Source    M   X   Instruction       Interpretation
80:B386   8   8   JSR $B38A         ; The initial widths on this unconfirmed route do not affect these opcodes. The registrar saves them.
80:B389   8   8   RTL               ; Return to a long caller.
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `EnemyExtractor/EnemyExtractorService.cs`
- `EnemyExtractor/GraphicsDecoder.cs`
- `docs/parity/native-code/x1/x1-boss-victory.md`
- `docs/parity/native-code/x1/x1-checkpoint-loader.md`
- `docs/parity/native-code/x1/x1-life-cycle.md`
- `docs/parity/native-code/x1/x1-service-80b087.md`
- `docs/parity/native-code/x1/x1-interrupts.md`

## Open questions

- Only descriptor structure and controller code were inspected. The three extra transfer ranges read beyond what the selected worker just wrote. Prior WRAM contents and other intervening writers were not traced, so no claim about their values or the resulting display.
- The 60-word extent follows the first list address and exact fit of the parsed lists before $86:F6F7. There is no bounds check for odd or invalid Y, an overflowing queue, malformed descriptors or an already occupied worker.
- Static control flow only. The number of scheduling passes, intervening interrupts and drain order require a runtime trace. The adjacent $B386 wrapper is decoded for comparison with no caller established here.
