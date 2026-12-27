# X3 — Deferred object loads and scatter transfers at boss transitions

On the X3 USA revision, Toxic Seahorse uses a long call and Vile uses a long tail transfer to $00:B1DC. Both install $00:B1FC in scheduler slot $10 and return before that task consumes stage and selector. The task traverses two relative directories, waits for the slot $60 worker, queues remapped transfers, invokes the palette service and yields between six-byte records. Stage $0C selector 7 resolves to one $99 record, seven transfers and six mandatory separator waits. Stage 9 selector 3 resolves to $4F, $5D and $16. The first requests $0580 bytes against a descriptor size of $0560. Keep the worker size and transfer spans separate. These routines execute at their ROM addresses. WRAM holds the scheduler pointer, staging data and queue, with no relocation of the reviewed code. The bridge at $00:B1DC (file $0031DC) also leads to the Crush Crawfish transfer. The four directories selecting $5F leave the last 64 source bytes intact until the final transfer, even when the next worker replaces them one grant later. The stage $0C approach to pad 8 from either checkpoint 0 or 1 identifies an earlier producer for this interval.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $1F18 | 1 | Unsigned object selector written before submission. Only its low byte enters the directory lookup. | `13:E51A`, `05:AA1C`, `00:B20C`, `00:B20F` |
| Low WRAM | $1FAE | 1 | Unsigned stage number used as a word-table index after masking the adjacent byte. | `00:B215`, `00:B218`, `00:B21B` |
| Low WRAM | $0040 | 1 | Status of the second scheduler slot. The preliminary $10 is replaced by one, then three at dispatch. Completion clears it. | `00:B1F1`, `00:81AB`, `00:8140`, `00:B286` |
| Low WRAM | $0042 | 2 | Bank-zero entry word $B1FC stored through the scheduler descriptor at $0030+X for X=$10. | `00:B1EC`, `00:81A6`, `00:8148` |
| $08:8623 relative directory | +$00 | 2 | Two-byte stage offsets relative to $8623. The first offset is $0024, leaving 18 word positions before the first subtable. No bounds check is present here. | `00:B21D` |
| $08:8623 + stage offset | +2 * selector | 2 | Second-level offset is relative to $8623 again. $0C/7 selects $08:905A, 9/3 selects $08:8E91, and 3/$13 selects $08:8A57. | `00:B213`, `00:B221`, `00:B224`, `00:B22A` |
| Bank $08 object record | +$00 | 1 | Unsigned resource ID. Value $FF ends the group, otherwise advance by six bytes after the record. | `00:B22A`, `00:B22D`, `00:B231`, `00:B275`, `00:B27A` |
| Bank $08 object record | +$01 | 2 | Little-endian destination base in VRAM words. Exactly $8000 bypasses scatter submission. | `00:B23D`, `00:B242`, `00:B2F3` |
| Bank $08 object record | +$03 | 2 | Little-endian byte offset in the pointer table at $06:8180. No doubling occurs. | `00:B24A`, `00:B24E`, `00:B251`, `01:806B` |
| Bank $08 object record | +$05 | 1 | Index adjustment. Its upper five bits also merge into the published attribute byte after shifting right three. | `00:B253`, `00:B25A`, `01:8050`, `01:8053`, `01:8056` |
| Direct page zero | +$98 | 1 | Resource ID. The row lookup masks the adjacent byte. The shared worker has an additional dependency on $99 for its separate descriptor index. | `00:B231`, `00:B269`, `00:B2E4`, `00:B2E6` |
| Direct page zero | +$F5 | 1 | Worker busy byte set by the installer. Polling occurs after a mandatory yield. | `00:B233`, `00:B239`, `00:B814` |
| Direct page zero | +$F9 | 2 | Cumulative bank $7F output cursor reset once per group and written at worker completion. | `00:B206`, `00:B812` |
| $7F:8000 source table | +2 * ID | 2 | Staging offset within bank $7F, independent of the destination remap. | `00:B2E9`, `00:B2EB`, `00:B2EF` |
| $08:D7C9 remap directory | +2 * ID | 2 | Word offset relative to $D7C9 in bank $08. ID $4F uses the entry at $08:D867 to reach $08:DB25. | `00:B2FB`, `00:B2FF`, `00:B302` |
| Bank $08 scatter stream | +$00 | 1 | Length in 16-byte units. A first zero bypasses the stream. A single $FF separator is consumed before the next length and forces a wait. | `00:B30D`, `00:B32A`, `00:B33E`, `00:B34F`, `00:B35B` |
| Bank $08 scatter stream | +$01 | 1 | Bit 7 ends the list after this row. Bits 0..6 add to the high byte of the base word address. | `00:B37B`, `00:B37E`, `00:B383`, `00:B39D` |
| Direct page zero | +$48 | 2 | Destination word cached during queue setup. Its value shifted right four is split between the low lookup and the attribute accumulator. | `00:B240`, `00:B245`, `00:B2F1`, `00:B376`, `00:B383`, `00:B3B0` |
| Direct page zero | +$4A | 1 | High part of the shifted destination merged with the adjustment and later with bit 5. | `00:B3BD`, `00:B25A`, `00:B26C`, `00:B26E` |
| Direct page zero | +$EE | 2 | Current resource start offset in bank $7F. | `00:B2EF`, `00:B360` |
| Direct page zero | +$F0 | 2 | Number of source bytes scheduled so far for this resource. | `00:B309`, `00:B363`, `00:B36D` |
| Low WRAM | $1F38 | 1 | Unsigned usage byte checked against $40 before each row. Increment is floor(length / 2), one unit per 32 bytes for even counts. | `00:B315`, `00:B331`, `00:B349`, `00:B34C` |
| Direct page zero | +$A4 | 1 | Queue write cursor in bytes. Reloaded after waits and advanced by eight per row. | `00:B303`, `00:B322`, `00:B33B`, `00:B393`, `00:B3A6` |
| Transfer queue at $0500+X | +$00 | 1 | Command byte $80. | `00:B341` |
| Transfer queue at $0500+X | +$01 | 2 | VRAM word address built one byte at a time. | `00:B378`, `00:B385`, `00:B39F` |
| Transfer queue at $0500+X | +$03 | 2 | Little-endian transfer size in bytes, 16 times the unsigned length. | `00:B35B` |
| Transfer queue at $0500+X | +$05 | 3 | Long source address. Word offset is staging start plus previous row sizes and the bank byte is fixed at $7F. | `00:B365`, `00:B373` |
| Bank $7F | $8200 + ID | 1 | Low eight bits of the base destination shifted right four. | `00:B3B8` |
| Bank $7F | $8300 + ID | 1 | Upper destination bits combined with adjustment bits and $20. The group terminator additionally fixes entry $0A to four. | `00:B270`, `00:B282` |
| $06:8180 auxiliary pointer table | +Y | 2 | Program address in DBR $06. For Y=$0182 the pointer is $86F6. The count is at $86F6 and the first source word begins at $86F7. | `01:806B`, `01:806E`, `01:8070`, `01:8073` |
| Direct page zero | +$14 | 3 | Long pointer assembled from the row source word and fixed high byte $0C. | `01:8077`, `01:808A`, `01:80A2` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `13:E51E` | `DC B1 00` | encoded | `00:B1DC` | `13:E51D` | Call the shared registration bridge from the rematch. |
| `05:AA20` | `DC B1 00` | encoded | `00:B1DC` | `05:AA1F` | Tail-transfer to the same entry from the fortress exit. |
| `00:B1DD` | `E0 B1` | `00` | `00:B1E0` | `00:B1DC` | Register the load and return through RTL. |
| `00:B1F5` | `A3 81` | `00` | `00:81A3` | `00:B1F4` | Populate the scheduler slot selected by X=$10. |
| `00:B234` | `11 B7` | `00` | `00:B711` | `00:B233` | Install the resource worker in the final slot. |
| `00:B237` | `8D B2` | `00` | `00:B28D` | `00:B236` | Yield before each worker poll. |
| `00:B248` | `DB B2` | `00` | `00:B2DB` | `00:B247` | Process the destination and remap script. |
| `00:B262` | `4A 80 01` | encoded | `01:804A` | `00:B261` | Apply the auxiliary program indexed by Y. |
| `00:B27C` | `8D B2` | `00` | `00:B28D` | `00:B27B` | Yield between object records. |
| `00:B28B` | `5A 81` | `00` | `00:815A` | `00:B28A` | Retire the group loader. |
| `00:B293` | `62 81` | `00` | `00:8162` | `00:B292` | Use the shared one-count scheduler yield. |
| `00:B2F9` | `A8 B3` | `00` | `00:B3A8` | `00:B2F8` | Bypass scatter writes for the staging destination. |
| `00:B313` | `A8 B3` | `00` | `00:B3A8` | `00:B312` | Skip an empty script. |
| `00:B31D` | `8D B2` | `00` | `00:B28D` | `00:B31C` | Yield under queue pressure. |
| `00:B32F` | `8D B2` | `00` | `00:B28D` | `00:B32E` | Force a wait at a stream separator. |
| `00:B396` | `15 B3` | `00` | `00:B315` | `00:B395` | Continue with the next row after checking budget. |
| `00:B817` | `5A 81` | `00` | `00:815A` | `00:B816` | Retire the completed worker. |
| `00:B1ED` | `FC B1` | `00` | `00:B1FC` | `00:8148` | The immediate from $00:B1EC is copied into low WRAM $0042 at $00:81A6. The scheduler consumes that word in bank zero for X=$10. |
| `06:8302` | `F6 86` | `06` | `06:86F6` | `01:806B` | Rematch $99 selector $0182. The adjacent high byte is read at $01:8070. |
| `06:826E` | `7E 85` | `06` | `06:857E` | `01:806B` | Fortress $4F selector $00EE. The adjacent high byte is read at $01:8070. |
| `06:8296` | `E1 85` | `06` | `06:85E1` | `01:806B` | Fortress $5D selector $0116. The adjacent high byte is read at $01:8070. |
| `06:8200` | `BD 84` | `06` | `06:84BD` | `01:806B` | Fortress $16 selector $0080. The adjacent high byte is read at $01:8070. |
| `06:818C` | `A8 83` | `06` | `06:83A8` | `01:806B` | Staged $55 selector $000C has a zero first count. The adjacent high byte is read at $01:8070. |
| `06:827E` | `AA 85` | `06` | `06:85AA` | `01:806B` | $5F selector $00FE. The adjacent high byte is read at $01:8070. |
| `06:81B4` | `04 84` | `06` | `06:8404` | `01:806B` | $19 selector $0034. The adjacent high byte is read at $01:8070. |
| `06:8376` | `DB 87` | `06` | `06:87DB` | `01:806B` | $D2 selector $01F6. The adjacent high byte is read at $01:8070. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `08:8623` | `040623` | `00:B21D` | 1 | 2 | 2 | 2 | Stage $00 adds $0024 to the shared directory base. |
| `08:8677` | `040677` | `00:B224` | 1 | 2 | 2 | 2 | Operand `08:8623`, first byte index 84. Stage $00 selector $18 adds $0A45 to the same base for $08:9068. |
| `08:862F` | `04062F` | `00:B21D` | 1 | 2 | 2 | 2 | Operand `08:8623`, first byte index 12. Stage $06 adds $0128 to the shared directory base. |
| `08:875F` | `04075F` | `00:B224` | 1 | 2 | 2 | 2 | Operand `08:8623`, first byte index 316. Stage $06 selector $0A adds $06D4 to the same base for $08:8CF7. |
| `08:863B` | `04063B` | `00:B21D` | 1 | 2 | 2 | 2 | Operand `08:8623`, first byte index 24. Stage $0C adds $01E8 to the shared directory base. |
| `08:881D` | `04081D` | `00:B224` | 1 | 2 | 2 | 2 | Operand `08:8623`, first byte index 506. Stage $0C selector $09 adds $0A45 to the same base for $08:9068. |
| `08:8641` | `040641` | `00:B21D` | 1 | 2 | 2 | 2 | Operand `08:8623`, first byte index 30. Stage $0F adds $022E to the shared directory base. |
| `08:885B` | `04085B` | `00:B224` | 1 | 2 | 2 | 2 | Operand `08:8623`, first byte index 568. Stage $0F selector $05 adds $0B7F to the same base for $08:91A2. |
| `08:9068` | `041068` | `00:B22A`, `00:B23D`, `00:B242`, `00:B24E`, `00:B24A`, `00:B253` | 1 | 6 | 1 + 1 + 1 + 1 + 1 + 1 | 6 | Operand `08:8623`, first byte index 2629. $00/$18 and $0C/$09 share a single $5F job. |
| `08:906E` | `04106E` | `00:B22A` | 1 | 1 | 1 | 1 | Operand `08:8623`, first byte index 2635. Terminating resource ID. No further fields read. |
| `08:8CF7` | `040CF7` | `00:B22A`, `00:B23D`, `00:B242`, `00:B24E`, `00:B24A`, `00:B253` | 2 | 6 | 1 + 1 + 1 + 1 + 1 + 1 | 12 | Operand `08:8623`, first byte index 1748. $06/$0A follows $5F with $19 at offset $1F00, palette $0034, adjustment $70. |
| `08:8D03` | `040D03` | `00:B22A` | 1 | 1 | 1 | 1 | Operand `08:8623`, first byte index 1760. Terminating resource ID. No further fields read. |
| `08:91A2` | `0411A2` | `00:B22A`, `00:B23D`, `00:B242`, `00:B24E`, `00:B24A`, `00:B253` | 2 | 6 | 1 + 1 + 1 + 1 + 1 + 1 | 12 | Operand `08:8623`, first byte index 2943. $0F/$05 follows $5F with $D2 at offset zero, palette $01F6, adjustment $50. |
| `08:91AE` | `0411AE` | `00:B22A` | 1 | 1 | 1 | 1 | Operand `08:8623`, first byte index 2955. Terminating resource ID. No further fields read. |
| `08:D887` | `045887` | `00:B2FB` | 1 | 2 | 2 | 2 | Operand `08:D7C9`, first byte index 190. Resource $5F points to $08:DB88 after adding $D7C9. |
| `08:DB88` | `045B88` | `00:B34F`, `00:B37B` | 1 | 2 | 1 + 1 | 2 | Operand `08:0000`, first byte index 56200. Resource $5F row 1 of 6. Length in units of 16 bytes and destination page with final flag in bit 7. |
| `08:DB8A` | `045B8A` | `00:B327` | 1 | 1 | 1 | 1 | Operand `08:0000`, first byte index 56202. Yield before row 2 of $5F. |
| `08:DB8B` | `045B8B` | `00:B34F`, `00:B37B` | 1 | 2 | 1 + 1 | 2 | Operand `08:0000`, first byte index 56203. Resource $5F row 2 of 6. Length in units of 16 bytes and destination page with final flag in bit 7. |
| `08:DB8D` | `045B8D` | `00:B327` | 1 | 1 | 1 | 1 | Operand `08:0000`, first byte index 56205. Yield before row 3 of $5F. |
| `08:DB8E` | `045B8E` | `00:B34F`, `00:B37B` | 1 | 2 | 1 + 1 | 2 | Operand `08:0000`, first byte index 56206. Resource $5F row 3 of 6. Length in units of 16 bytes and destination page with final flag in bit 7. |
| `08:DB90` | `045B90` | `00:B327` | 1 | 1 | 1 | 1 | Operand `08:0000`, first byte index 56208. Yield before row 4 of $5F. |
| `08:DB91` | `045B91` | `00:B34F`, `00:B37B` | 1 | 2 | 1 + 1 | 2 | Operand `08:0000`, first byte index 56209. Resource $5F row 4 of 6. Length in units of 16 bytes and destination page with final flag in bit 7. |
| `08:DB93` | `045B93` | `00:B327` | 1 | 1 | 1 | 1 | Operand `08:0000`, first byte index 56211. Yield before row 5 of $5F. |
| `08:DB94` | `045B94` | `00:B34F`, `00:B37B` | 1 | 2 | 1 + 1 | 2 | Operand `08:0000`, first byte index 56212. Resource $5F row 5 of 6. Length in units of 16 bytes and destination page with final flag in bit 7. |
| `08:DB96` | `045B96` | `00:B327` | 1 | 1 | 1 | 1 | Operand `08:0000`, first byte index 56214. Yield before row 6 of $5F. |
| `08:DB97` | `045B97` | `00:B34F`, `00:B37B` | 1 | 2 | 1 + 1 | 2 | Operand `08:0000`, first byte index 56215. Resource $5F row 6 of 6. Length in units of 16 bytes and destination page with final flag in bit 7. |
| `08:D7FB` | `0457FB` | `00:B2FB` | 1 | 2 | 2 | 2 | Operand `08:D7C9`, first byte index 50. Resource $19 points to $08:D9F4 after adding $D7C9. |
| `08:D9F4` | `0459F4` | `00:B34F`, `00:B37B` | 1 | 2 | 1 + 1 | 2 | Operand `08:0000`, first byte index 55796. Resource $19 row 1 of 1. Length in units of 16 bytes and destination page with final flag in bit 7. |
| `08:D96D` | `04596D` | `00:B2FB` | 1 | 2 | 2 | 2 | Operand `08:D7C9`, first byte index 420. Resource $D2 points to $08:DDE3 after adding $D7C9. |
| `08:DDE3` | `045DE3` | `00:B34F`, `00:B37B` | 1 | 2 | 1 + 1 | 2 | Operand `08:0000`, first byte index 56803. Resource $D2 row 1 of 4. Length in units of 16 bytes and destination page with final flag in bit 7. |
| `08:DDE5` | `045DE5` | `00:B327` | 1 | 1 | 1 | 1 | Operand `08:0000`, first byte index 56805. Yield before row 2 of $D2. |
| `08:DDE6` | `045DE6` | `00:B34F`, `00:B37B` | 1 | 2 | 1 + 1 | 2 | Operand `08:0000`, first byte index 56806. Resource $D2 row 2 of 4. Length in units of 16 bytes and destination page with final flag in bit 7. |
| `08:DDE8` | `045DE8` | `00:B327` | 1 | 1 | 1 | 1 | Operand `08:0000`, first byte index 56808. Yield before row 3 of $D2. |
| `08:DDE9` | `045DE9` | `00:B34F`, `00:B37B` | 1 | 2 | 1 + 1 | 2 | Operand `08:0000`, first byte index 56809. Resource $D2 row 3 of 4. Length in units of 16 bytes and destination page with final flag in bit 7. |
| `08:DDEB` | `045DEB` | `00:B327` | 1 | 1 | 1 | 1 | Operand `08:0000`, first byte index 56811. Yield before row 4 of $D2. |
| `08:DDEC` | `045DEC` | `00:B34F`, `00:B37B` | 1 | 2 | 1 + 1 | 2 | Operand `08:0000`, first byte index 56812. Resource $D2 row 4 of 4. Length in units of 16 bytes and destination page with final flag in bit 7. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 13:E512

Request the Toxic Seahorse rematch load.

```asm
; Source    M   X   Instruction       Interpretation
13:E512   8   8   JSL $04D8CF       ; Use the stage predicate from the boss entry path.
13:E516   8   8   BNE $13:E521      ; Skip registration on a nonzero result.
13:E518   8   8   LDA #$07
13:E51A   8   8   STA $1F18         ; Write selector 7 as a byte. The adjacent selector at $1F19 is independent.
13:E51D   8   8   JSL $00B1DC       ; A long call returns here to the local RTL. The caller uses the byte-width actor convention.
13:E521   8   8   RTL
```

### 05:AA16

Request the fortress exit load.

```asm
; Source    M   X   Instruction       Interpretation
05:AA16   8   8   LDA #$0C
05:AA18   8   8   STA $3A           ; Publish substate $0C before handing over control.
05:AA1A   8   8   LDA #$03
05:AA1C   8   8   STA $1F18         ; Select object group 3.
05:AA1F   8   8   JML $00B1DC       ; Long tail transfer. The common RTL consumes the existing long return address.
```

### 00:B1DC

Bridge the long caller to a local registration routine.

```asm
; Source    M   X   Instruction       Interpretation
00:B1DC   8   8   JSR $B1E0         ; Call the installer in program bank zero.
00:B1DF   8   8   RTL               ; Return after submission, without walking the object directory.
```

### 00:B1E0

Prepare the scheduler record independently of the caller direct page.

```asm
; Source    M   X   Instruction       Interpretation
00:B1E0   8   8   PHX               ; Save X and Y in their incoming widths. Both sampled callers use byte indexes.
00:B1E1   8   8   PHY
00:B1E2   8   8   PHP               ; Save status before changing M or X.
00:B1E3   8   8   PHD               ; Save the actor direct page.
00:B1E4   8   8   REP #$20          ; Use a word entry pointer and explicitly select byte indexes next.
00:B1E6  16   8   SEP #$10
00:B1E8  16   8   LDA #$0000
00:B1EB  16   8   TCD               ; Set D to zero for scheduler access.
00:B1EC  16   8   LDA #$B1FC        ; Load the word address of the deferred task.
00:B1EF  16   8   LDX #$10          ; Use offset $10 from scheduler base $0030.
00:B1F1  16   8   STX $0040         ; Temporarily store $10 into the slot status at $0040.
00:B1F4  16   8   JSR $81A3         ; Register the entry at $0042 and replace $0040..41 with $0101.
00:B1F7  16   8   PLD               ; Restore the caller direct page.
00:B1F8  16   8   PLP               ; Restore the widths that governed the initial pushes.
```

### 00:B1F9

Restore the sampled caller indexes.

```asm
; Source    M   X   Instruction       Interpretation
00:B1F9   8   8   PLY               ; Pull Y then X using the restored byte widths for these paths.
00:B1FA   8   8   PLX
00:B1FB   8   8   RTS               ; Return to the long-call bridge.
```

### 00:81A3

Trace the two writes of the shared installer for X=$10.

```asm
; Source    M   X   Instruction       Interpretation
00:81A3  16   8   PHP
00:81A4  16   8   REP #$20          ; Select word A. X remains byte-sized.
00:81A6  16   8   STA $32,X         ; Store the supplied $B1FC at D+$32+$10.
00:81A8  16   8   LDA #$0101
00:81AB  16   8   STA $30,X         ; Write status 1 and initial countdown 1 at D+$30+$10.
00:81AD  16   8   PLP               ; Restore installer entry widths before returning.
```

### 00:81AE

Finish the installer.

```asm
; Source    M   X   Instruction       Interpretation
00:81AE  16   8   RTS               ; The call at $00:B1F4 resumes with word A and byte indexes.
```

### 00:813C

Consume the saved pointer during a fresh scheduler dispatch.

```asm
; Source    M   X   Instruction       Interpretation
00:813C   8   8   STX $A0           ; Publish the selected task offset at $A0.
00:813E   8   8   LDA #$03
00:8140   8   8   STA $30,X         ; Mark the slot running with status 3.
00:8142   8   8   LDA $37,X         ; Build the initial stack word from high then low bytes.
00:8144   8   8   XBA
00:8145   8   8   LDA $36,X
00:8147   8   8   TCS               ; Switch to that task stack.
00:8148   8   8   JMP ($0032,X)     ; Read the program-bank word at $0032+X. X=$10 selects the installed $B1FC.
```

### 00:B1FC

Resolve the stage directory and selector relative to the same base.

```asm
; Source    M   X   Instruction       Interpretation
00:B1FC   8   8   REP #$30          ; The fresh scheduler jump enters with byte widths. Widen A, X and Y.
00:B1FE  16  16   LDA #$0000
00:B201  16  16   TCD               ; Set D to zero.
00:B202  16  16   PEA $0608         ; Push $06 then $08. The $06 byte remains for the task exit.
00:B205  16  16   PLB               ; Select DBR $08 for the two directories and records.
00:B206  16  16   STZ $F9           ; Start the bank $7F staging cursor at zero for this group.
00:B208  16  16   STZ $48           ; Clear $48..49 with word A.
00:B20A  16  16   STZ $49           ; This overlapping word clear also resets $4A.
00:B20C  16  16   LDA $1F18         ; Read object selector and neighbor together, then discard the high byte.
00:B20F  16  16   AND #$00FF
00:B212  16  16   ASL A
00:B213  16  16   STA $00           ; Save twice the selector as a word byte offset.
00:B215  16  16   LDA $1FAE         ; Use only the low stage byte at $1FAE.
00:B218  16  16   AND #$00FF
00:B21B  16  16   ASL A
00:B21C  16  16   TAX
00:B21D  16  16   LDA $8623,X       ; Read stage offset at $08:8623 + 2*stage. For $0C, $08:863B holds $01E8. For 9, $08:8635 holds $019A.
00:B220  16  16   CLC
00:B221  16  16   ADC $00           ; Add the doubled selector to the stage offset.
00:B223  16  16   TAX
00:B224  16  16   LDA $8623,X       ; Read another offset from the same base. $08:8819 holds $0A37 for $0C/7. $08:87C3 holds $086E for 9/3.
00:B227  16  16   TAX
00:B228  16  16   SEP #$20          ; Keep word indexes while reading individual record bytes.
```

### 00:B22A

Check the group terminator and launch one worker.

```asm
; Source    M   X   Instruction       Interpretation
00:B22A   8  16   LDA $8623,X       ; Resolve $08:905A for $0C/7 or $08:8E91 for 9/3. Record byte zero is the resource ID.
00:B22D   8  16   CMP #$FF
00:B22F   8  16   BEQ $00:B280      ; ID $FF finishes the group. The samples terminate at $08:9060 and $08:8EA3.
00:B231   8  16   STA $98           ; Only the low selector byte is written.
00:B233   8  16   JSR $B711         ; Install the $00:B730 worker and set $F5. The shared helper saves word indexes and returns M8/X16 for this caller.
```

### 00:B236

Resume after a yield, then prepare transfers and the palette selector.

```asm
; Source    M   X   Instruction       Interpretation
00:B236   8  16   JSR $B28D         ; Always yield once before the first poll.
00:B239   8  16   LDA $F5           ; Poll a single byte, unlike the word read at startup.
00:B23B   8  16   BNE $00:B236      ; Repeat the yield while the worker remains busy.
00:B23D   8  16   LDA $8624,X
00:B240   8  16   STA $48           ; Save record byte 1 as the low destination byte.
00:B242   8  16   LDA $8625,X
00:B245   8  16   STA $49           ; Save record byte 2 as the high destination byte.
00:B247   8  16   JSR $B2DB         ; Queue the scatter rows or take the staging bypass. X and Y return intact.
00:B24A   8  16   LDA $8627,X       ; Load record byte 4 first and exchange into hidden B.
00:B24D   8  16   XBA
00:B24E   8  16   LDA $8626,X       ; Load record byte 3 into A.
00:B251   8  16   TAY               ; TAY transfers the full pair into word Y, already a byte offset into $06:8180.
```

### 00:B252

Select bank six for the auxiliary descriptor program.

```asm
; Source    M   X   Instruction       Interpretation
00:B252   8  16   PHX               ; Save the word record offset while X is repurposed.
00:B253   8  16   LDA $8628,X       ; Read record byte 5 as the color-index adjustment.
00:B256   8  16   TAX               ; The auxiliary routine consumes only the low byte of the transferred X.
00:B257   8  16   LSR A
00:B258   8  16   LSR A
00:B259   8  16   LSR A
00:B25A   8  16   TSB $4A           ; OR the adjustment shifted right three into the high part of the tile base.
00:B25C   8  16   PHB               ; Preserve directory bank $08.
00:B25D   8  16   LDA #$06
00:B25F   8  16   PHA
00:B260   8  16   PLB               ; Set DBR to $06 for the auxiliary lookup.
00:B261   8  16   JSL $01804A       ; Apply the program at Y with the low X adjustment. The routine restores the caller status.
```

### 00:B265

Publish the second resource byte and advance by six.

```asm
; Source    M   X   Instruction       Interpretation
00:B265   8  16   PLB               ; Restore DBR $08.
00:B266   8  16   LDA #$00
00:B268   8  16   XBA               ; Zero the hidden high accumulator before transferring the byte ID into word X.
00:B269   8  16   LDA $98
00:B26B   8  16   TAX
00:B26C   8  16   LDA $4A
00:B26E   8  16   ORA #$20          ; Force bit 5 in the final attribute value.
00:B270   8  16   STA $7F8300,X     ; Publish at $7F:8300+ID. The sampled $99 record yields $29. The fortress records yield $2D, $29 and $2F.
00:B274   8  16   PLX               ; Recover the saved record offset.
00:B275   8  16   INX               ; Six increments advance by one record.
00:B276   8  16   INX
00:B277   8  16   INX
00:B278   8  16   INX
00:B279   8  16   INX
00:B27A   8  16   INX
00:B27B   8  16   JSR $B28D         ; Yield even after the last nonterminal record.
00:B27E   8  16   BRA $00:B22A      ; Check the next ID after resumption.
```

### 00:B280

Terminate the group and remove the scheduled task.

```asm
; Source    M   X   Instruction       Interpretation
00:B280   8  16   LDA #$04
00:B282   8  16   STA $7F830A       ; Write $04 to the fixed attribute entry for ID $0A.
00:B286   8  16   STZ $0040         ; Clear one status byte at $0040 to release the caller gate.
00:B289   8  16   PLB               ; Consume the saved $06 from the original PEA.
00:B28A   8  16   JMP $815A         ; Retire the current task through the scheduler exit.
```

### 00:B28D

Temporarily expose bank six while yielding.

```asm
; Source    M   X   Instruction       Interpretation
00:B28D   8  16   PHB               ; Save the object directory bank on this task stack.
00:B28E   8  16   LDA #$06
00:B290   8  16   PHA
00:B291   8  16   PLB               ; Use DBR $06 while other tasks run.
00:B292   8  16   JSR $8162         ; Request a one-count yield. Stack restoration returns here with byte A and word indexes.
00:B295   8  16   PLB               ; Restore the prior bank before resuming record or scatter reads.
00:B296   8  16   RTS
```

### 00:B2DB

Recover the worker output base and check the special destination.

```asm
; Source    M   X   Instruction       Interpretation
00:B2DB   8  16   PHX               ; Preserve the record and auxiliary indexes plus D.
00:B2DC   8  16   PHY
00:B2DD   8  16   PHD
00:B2DE   8  16   REP #$20          ; Widen A for word arithmetic with the existing word indexes.
00:B2E0  16  16   LDA #$0000
00:B2E3  16  16   TCD               ; Use the global direct page.
00:B2E4  16  16   LDA $98
00:B2E6  16  16   AND #$00FF
00:B2E9  16  16   ASL A             ; Double the unsigned byte ID for the two-byte source table.
00:B2EA  16  16   TAX
00:B2EB  16  16   LDA $7F8000,X     ; Load the staging start recorded by the worker for this resource.
00:B2EF  16  16   STA $EE           ; Save its offset within bank $7F.
00:B2F1  16  16   LDA $48
00:B2F3  16  16   CMP #$8000
00:B2F6  16  16   BNE $00:B2FB      ; Any destination except exactly $8000 enters scatter lookup.
00:B2F8  16  16   JMP $B3A8         ; Skip the queue but still publish the tile base. Stage 3 selector $13 at $08:8A57 uses ID $55 and destination $8000.
```

### 00:B2FB

Locate the remap script and test the first length.

```asm
; Source    M   X   Instruction       Interpretation
00:B2FB  16  16   LDA $D7C9,X       ; Read a word at $08:D7C9 + 2*ID. For $99, $08:D8FB holds $04DD.
00:B2FE  16  16   CLC
00:B2FF  16  16   ADC #$D7C9        ; Add the table origin, yielding $08:DCA6 for $99. The fortress scripts start at $08:DB25, $08:DB7C and $08:D9EB.
00:B302  16  16   TAY
00:B303  16  16   LDA $A4           ; Zero-extend the queue cursor into X.
00:B305  16  16   AND #$00FF
00:B308  16  16   TAX
00:B309  16  16   STZ $F0           ; Reset the word offset within this resource.
00:B30B  16  16   SEP #$20          ; Use byte A with word X and Y for script processing.
00:B30D   8  16   LDA $0000,Y
00:B310   8  16   BNE $00:B315      ; A nonzero first length enters the budget check. This test is outside the row loop.
00:B312   8  16   JMP $B3A8         ; An empty script publishes without any queue writes.
```

### 00:B315

Wait when the current queue budget reaches the threshold.

```asm
; Source    M   X   Instruction       Interpretation
00:B315   8  16   LDA $1F38         ; Sample the used budget before adding the next row.
00:B318   8  16   CMP #$40
00:B31A   8  16   BCC $00:B327      ; Unsigned values below $40 proceed. The next row size is absent from this comparison.
00:B31C   8  16   JSR $B28D         ; Yield when usage is at least $40.
00:B31F   8  16   LDA #$00
00:B321   8  16   XBA
00:B322   8  16   LDA $A4           ; Reload the queue offset after the consumer has had a chance to run.
00:B324   8  16   TAX
00:B325   8  16   BRA $00:B315      ; Recheck the budget without consuming the row.
```

### 00:B327

Handle an explicit separator between transfers.

```asm
; Source    M   X   Instruction       Interpretation
00:B327   8  16   LDA $0000,Y
00:B32A   8  16   CMP #$FF
00:B32C   8  16   BNE $00:B33F      ; A regular count continues directly to the row writer.
00:B32E   8  16   JSR $B28D         ; An $FF separator forces at least one yield even if budget was available.
00:B331   8  16   LDA $1F38
00:B334   8  16   CMP #$40
00:B336   8  16   BCS $00:B32E      ; Repeat the yield until usage is below $40.
00:B338   8  16   LDA #$00
00:B33A   8  16   XBA
00:B33B   8  16   LDA $A4           ; Reload the queue offset after waiting.
00:B33D   8  16   TAX
00:B33E   8  16   INY               ; Consume exactly one separator and immediately interpret the following byte as a count.
```

### 00:B33F

Build an eight-byte queue entry from a scatter pair.

```asm
; Source    M   X   Instruction       Interpretation
00:B33F   8  16   LDA #$80
00:B341   8  16   STA $0500,X       ; Write command $80 at queue offset zero.
00:B344   8  16   LDA $0000,Y
00:B347   8  16   LSR A             ; Divide the row count by two, discarding the low bit.
00:B348   8  16   CLC
00:B349   8  16   ADC $1F38
00:B34C   8  16   STA $1F38         ; Add this charge to the byte budget. A $40 row consumes $20 units.
00:B34F   8  16   LDA $0000,Y
00:B352   8  16   REP #$20          ; Widen A to convert the unsigned length to bytes.
00:B354  16  16   AND #$00FF
00:B357  16  16   ASL A
00:B358  16  16   ASL A
00:B359  16  16   ASL A
00:B35A  16  16   ASL A
00:B35B  16  16   STA $0503,X       ; Store count times 16 as a two-byte transfer size.
00:B35E  16  16   STA $00           ; Keep the byte count for the next source offset.
00:B360  16  16   LDA $EE
00:B362  16  16   CLC
00:B363  16  16   ADC $F0
00:B365  16  16   STA $0505,X       ; Store the low word of the source as staging base plus prior row lengths.
00:B368  16  16   LDA $F0
00:B36A  16  16   CLC
00:B36B  16  16   ADC $00
00:B36D  16  16   STA $F0           ; Advance the source by the requested byte count. There is no comparison against the descriptor size here.
00:B36F  16  16   SEP #$20
00:B371   8  16   LDA #$7F
00:B373   8  16   STA $0507,X       ; Store fixed source bank $7F.
00:B376   8  16   LDA $48
00:B378   8  16   STA $0501,X       ; Use the low byte of the object destination unchanged.
00:B37B   8  16   LDA $0001,Y
00:B37E   8  16   BMI $00:B398      ; Bit 7 of the row destination selects the terminal path. Both paths still write this row.
```

### 00:B380

Publish a nonterminal row and continue in the same script.

```asm
; Source    M   X   Instruction       Interpretation
00:B380   8  16   AND #$7F
00:B382   8  16   CLC
00:B383   8  16   ADC $49
00:B385   8  16   STA $0502,X       ; The high byte is the sum of the seven-bit row offset and the object base high byte.
00:B388   8  16   REP #$21          ; Use a word addition with carry explicitly cleared.
00:B38A  16  16   INY               ; Consume the length and destination pair.
00:B38B  16  16   INY
00:B38C  16  16   TXA
00:B38D  16  16   ADC #$0008
00:B390  16  16   TAX               ; Keep the next offset in word X.
00:B391  16  16   SEP #$20
00:B393   8  16   STA $A4           ; Publish only its low byte in the shared queue cursor.
00:B395   8  16   JMP $B315         ; Return to the budget check without another initial-zero test.
```

### 00:B398

Publish the final scatter row.

```asm
; Source    M   X   Instruction       Interpretation
00:B398   8  16   SEP #$20
00:B39A   8  16   AND #$7F          ; Strip the terminal bit before adding the base high byte.
00:B39C   8  16   CLC
00:B39D   8  16   ADC $49
00:B39F   8  16   STA $0502,X       ; Write the same destination format as for nonterminal rows.
00:B3A2   8  16   CLC
00:B3A3   8  16   TXA
00:B3A4   8  16   ADC #$08
00:B3A6   8  16   STA $A4           ; Publish the low byte of the next offset and fall through without another queue wait.
```

### 00:B3A8

Publish both parts of the tile base and restore the object cursor.

```asm
; Source    M   X   Instruction       Interpretation
00:B3A8   8  16   REP #$20          ; Normalize A to word width. A terminal or empty script arrives at M8. The $8000 bypass already has M16.
00:B3AA  16  16   LDA $98
00:B3AC  16  16   AND #$00FF        ; Retain only the low ID byte.
00:B3AF  16  16   TAX
00:B3B0  16  16   LDA $48           ; Divide the unsigned destination word by 16 using four shifts.
00:B3B2  16  16   LSR A
00:B3B3  16  16   LSR A
00:B3B4  16  16   LSR A
00:B3B5  16  16   LSR A
00:B3B6  16  16   SEP #$20
00:B3B8   8  16   STA $7F8200,X     ; Publish the low result at $7F:8200+ID. The $99 record gives $00, the fortress records $40, $70 and $C0.
00:B3BC   8  16   XBA
00:B3BD   8  16   STA $4A           ; Pass the upper result to the attribute merge at $00:B25A.
00:B3BF   8  16   PLD               ; Restore D, Y and X before returning with byte A.
00:B3C0   8  16   PLY
00:B3C1   8  16   PLX
00:B3C2   8  16   RTS
```

### 00:B80C

Close the worker side of the wait handshake.

```asm
; Source    M   X   Instruction       Interpretation
00:B80C   8  16   PLB               ; Restore the saved data bank on worker completion.
00:B80D   8  16   CPX #$8001
00:B810   8  16   BCS $00:B810      ; An unsigned output cursor of $8001 or above loops here. Equality at $8000 can finish.
00:B812   8  16   STX $F9           ; Commit the word cursor for the next resource in this group.
00:B814   8  16   STZ $F5           ; Clear the byte polled by $00:B239.
00:B816   8  16   JMP $815A         ; Leave the worker through the task exit.
```

### 01:804A

Normalize the adjustment argument to a byte displacement.

```asm
; Source    M   X   Instruction       Interpretation
01:804A   8  16   PHP               ; Save the status that will restore M8/X16 to the object task.
01:804B   8  16   PHD
01:804C   8  16   SEP #$20
01:804E   8  16   REP #$10
01:8050   8  16   STX $0002         ; Write the X word to absolute scratch $0002.
01:8053   8  16   STZ $0003         ; Clear its high byte, removing any hidden accumulator byte transferred by TAX.
01:8056   8  16   ASL $0002         ; Double only the low byte. The sampled $40 adjustment becomes $80 bytes.
01:8059   8  16   BRA $01:8067      ; Enter the shared descriptor reader.
```

### 01:8067

Walk four-byte metadata rows using the byte-offset selector.

```asm
; Source    M   X   Instruction       Interpretation
01:8067   8  16   PEA $0000
01:806A   8  16   PLD               ; Set D to zero for the program pointer and counters.
01:806B   8  16   LDA $8180,Y       ; Read the low pointer byte from $06:8180+Y with DBR supplied by the caller.
01:806E   8  16   STA $10
01:8070   8  16   LDA $8181,Y       ; Read the adjacent high byte into the high half of the program pointer.
01:8073   8  16   STA $11
01:8075   8  16   LDA #$0C
01:8077   8  16   STA $16           ; Set the indirect source bank to $0C.
01:8079   8  16   STZ $01           ; Zero the high count byte before reading any rows.
01:807B   8  16   SEP #$30          ; Begin each row with byte widths.
01:807D   8   8   LDY #$00
01:807F   8   8   LDA ($10),Y
01:8081   8   8   BEQ $01:80B1      ; A zero word-count byte ends the program immediately.
01:8083   8   8   STA $00           ; Save the count for the word copy loop.
01:8085   8   8   INY
01:8086   8   8   REP #$31          ; Use word A and indexes for the row operands.
01:8088  16  16   LDA ($10),Y
01:808A  16  16   STA $14           ; Store the row source word under the fixed bank byte.
01:808C  16  16   INY
01:808D  16  16   INY
01:808E  16  16   LDA ($10),Y
01:8090  16  16   AND #$00FF
01:8093  16  16   ASL A             ; Convert the destination index to a byte offset.
01:8094  16  16   CLC
01:8095  16  16   ADC $02           ; Add the caller adjustment in bytes.
01:8097  16  16   TAX
01:8098  16  16   LDA $10
01:809A  16  16   ADC #$0004
01:809D  16  16   STA $10           ; Advance the metadata pointer by four for these in-range offsets.
01:809F  16  16   LDY #$0000
01:80A2  16  16   LDA [$14],Y       ; Use the constructed long source pointer and word Y.
01:80A4  16  16   STA $0300,X       ; Write one word into low RAM at $0300+X.
01:80A7  16  16   INY
01:80A8  16  16   INY
01:80A9  16  16   INX
01:80AA  16  16   INX
01:80AB  16  16   DEC $00           ; Decrement the remaining word count after advancing both byte indexes by two.
01:80AD  16  16   BNE $01:80A2      ; Repeat until the row is exhausted.
01:80AF  16  16   BRA $01:807B      ; Return to the next count byte.
```

### 01:80B1

Mark the auxiliary update complete.

```asm
; Source    M   X   Instruction       Interpretation
01:80B1   8   8   LDA #$01
01:80B3   8   8   STA $A1           ; Publish $01 even for a program that began with zero count.
01:80B5   8   8   PLD               ; Restore D.
01:80B6   8   8   PLP               ; Restore the caller status.
```

### 01:80B7

Return to the object-task bank restoration.

```asm
; Source    M   X   Instruction       Interpretation
01:80B7   8  16   RTL               ; The sampled caller resumes in M8/X16 at $00:B265.
```

## Sources

- `docs/parity/native-code/x3/x3-toxic-seahorse.md`
- `docs/parity/native-code/x3/x3-doppler-route.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/bosses/review/toxic-seahorse/Art.md`
- `docs/levels/native-level-animation.md`
- `docs/parity/armor-capsules.md`
- `EnemyExtractor/X3StageSpriteUploads.cs`
- `MegaEDXCore/MegaEDX/MMXCore.cs`
- `docs/parity/native-code/x3/x3-resource-worker.md`
- `docs/parity/native-code/x3/x3-shared-00fca6.md`
- `docs/parity/native-code/x3/x3-additional-checkpoints-12.md`
- `docs/parity/native-code/x3/x3-actor-54.md`
- `docs/parity/native-object-programs/x3.md`
- `docs/bosses/review/crush-crawfish/Art.md`
- `EnemyExtractor/X3DynamicSpriteTiles.cs`

## Open questions

- The $99 and $4F cases below are static. A yield is a scheduler request. CPU samples for $5F use a fixed grant schedule and run the copied list consumers. They give neither wall-clock timing nor a capture of physical DMA or displayed pixels.
- At stage 9 selector 3, $08:8E91 selects $4F. With worker high selector byte $99 zero, $06:F8C0 declares $0560 bytes. $08:DB25 requests $0400 plus $0180 bytes. The extra $20 bytes are outside that declared span. The next record selects $5D, but the intervening yield prevents concluding that its data occupies those bytes when read. No runtime corruption or visible defect is inferred.
- X3StageSpriteUploads.Read enumerates static rows, skips $FF without waiting, returns on any zero length and rejects $8000 as a base. Here zero is tested at the head only, $FF forces a yield, and $8000 takes a special publication path. MMXCore.LoadX3StagedTiles handles selected staging cases separately. These are scope differences. Neither extractor alone models the scheduler.
- In a control, register $06/$0A at $00:B1DC and change $1FAE/$1F18 to $0C/$09 before dispatch. The task takes only $08:9068, including the shorter lifetime. This verifies the lookup time under an injected change. No naturally overlapping registrations or safe bounds for malformed directories and cursors follow from it.
- Regression. test_x3_gauntlet_history.py runs four injected stage/selector combinations through the real $00:B1DC registration and a fifth control with the post-registration change. The catalogue search finds $5F at the head of exactly these four lists. At $00:B1FC the task fixes D=0 and DBR=$08 with M=X=16, masks each key to one byte, adds their doubled indices separately, then narrows M for record reads. A terminal resource ID $FF consumes no additional fields. The directory root $08:8623 is at file $040623. $08:9068, $08:8CF7 and $08:91A2 are at $041068, $040CF7 and $0411A2.
- Use scheduler grants g, with $09CE supplied as ready, no decompression interrupts and copied list drains before the next grant. Register at g0. At g1 slot $10 queues $5F, and slot $60 produces $14E0 bytes from $06:F90D (file $03790D) pointing to $22:E10E. The worker ends with $0040=$0102 and $F9=$14E0. The task then publishes five $0400-byte transfers at g2..6 to VRAM words $7400..$7C00 stepping $0200. The five $FF separators yield. At g7 $00:B365 receives A=$1400, Y=$DB97, DBR=$08, D=0, M=X=16 and $00=$0120. The negative page byte ends the script. Channel 0 reads from $7F:1400 for $0120 bytes to VRAM word $7E00. The last $40 bytes map to $7E70..$7E8F and remain unchanged from before registration at publication.
- At $00/$18 and $0C/$09 the job retires at g8. At $06/$0A, $19 replaces those 64 WRAM bytes during g8 (42 writes at $00:B7AC and 22 at $00:B7EB), queues $0160 bytes to word $7F00 at g9 and retires at g10. At $0F/$05, $D2 replaces them at g8 (22 and 42 respectively), instead publishing from $7F:14E0 to word $6000 at g9. $06:FB4C points to $2A:DA50 for $0C20 bytes. Three $0400-byte rows and a $0220-byte row request $0E20. At g12 the row from $7F:20E0 to word $6600 still includes the pre-seeded $7F:2100..22FF at words $6610..$670F. It retires at g13 with $F9=$2100. At every sampled retirement, $0040=0 and the scheduler reaches $00:815A with S=$017F, D=0, DBR=$06, M=8, X=16.
- Optional --complete in test_x3_gauntlet_history.py selects stage $0C in the shared loader, supplies held controller bits at $00:9C28 and starts with checkpoint 0 or overrides it to 1 at $00:9ABC. The two command calls $00:83D5/$00:84CA are intercepted. The CPU runs the scene, pad, short reload, boss and workers. Both paths first populate the 64 bytes at g5 via the $00:9ACA stage request, Y=$1C, $06:F3DF to $06:F4F9 and resource $7B. The descriptor at $06:F999 (file $037999) points to $25:C547 for $48C0 bytes. Within this interval there are 59 writes at $00:B7AC and 5 at $00:B7EB. Its SHA-256 at drain is 4aa6225243db0bc772ce9b6bf3dc83f524fb98da3a6c41a4f4032fddac41f60c. No later write reaches the interval before the final $5F publication.
- For checkpoint 0 and checkpoint 1 respectively, t0 is the first $00:9C28 at g218 and g215. Pad 8 locks the player at (1112,1298) on t894 and t132. After 58 more grants $1FB5/$1FE0 become 6/9. The short reload enters $00:9F26 on the next grant. At g1308 and g543 the selected boss D=$0D98 tail-calls $00:B1DC via $03:D0CF. $5F starts within that grant and publishes its final row at g1314 and g549. These are CPU observations with fixed draining and supplied device status. Earlier room visits may change the outcome. Stage $0C selectors 4, 5, 6, 7, 8, 10 and 11 each have a record whose declared output spans the interval. Their actual order on a return visit is a separate question.
- EnemyExtractor/X3DynamicSpriteTiles.cs deliberately clips the final $5F row to $E0 bytes. The reviewed Crush Crawfish pose set in Art.md uses neither $E7 nor $E8. The CPU does request the remaining bytes from retained WRAM. The sample does not imply a visible discrepancy, supply universal tile values or justify padding. The other three directory selections are injected job controls here. Caller reachability, video timing and displayed output require independent evidence.
