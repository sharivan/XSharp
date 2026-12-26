# X2 — Dialogue request $02:E7B4, small actor $2A and caller completion signals

X2 USA 637079014421563283cded6aeaa0604597b2e33c. Byte A supplies the message selector. $02:E7B4 stages a fixed window centered at (128,80) with half-extents (88,48), then falls through to the separate prefilled-scratch entry $02:E7CB. The latter allocates a type 1 $2A controller, sets $1F3F bit 7 only on success and always clears bit 0. The return Z reflects the old bit 0, not allocation. The four assigned long calls and thirteen more direct calls use the complete operand B4 E7 02. Eleven immediately set bit 0 again. Boss and event callers generally poll bit 7, while a separate $3F companion waits on $1F4F. The type 1 actor ultimately launches a task and releases the busy bit before its own final cleanup.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Small actor $2A direct page | +$00 | 1 | Header low byte. Incremented to 1 on allocation, unlike $3F companion $FF. | `02:E7D1`, `80:D010`, `80:D039`, `00:DB5E` |
| Small actor $2A direct page | +$01 | 1 | High byte of the tested header. Zero selects initialization, then increments once to activate. | `00:DA9C`, `02:E50F`, `02:E552` |
| Small actor $2A direct page | +$02 | 1 | Unscaled even offset into setup or active table. Relies on zero from slot initialization or prior release. | `02:E516`, `02:E528`, `02:E554`, `02:E5FF`, `02:E632`, `02:E63F`, `02:E66A`, `00:DB60` |
| Small actor $2A direct page | +$04 | 1 | Horizontal window center, $80 standard or $7F for opening sequence. | `02:E7F0`, `02:E70F`, `02:E773` |
| Small actor $2A direct page | +$05 | 1 | Vertical center, $50 standard or $C4 for opening sequence. | `02:E7F6`, `02:E6E2`, `02:E720` |
| Small actor $2A direct page | +$06 | 1 | Caller selector byte submitted to the separate text task. | `02:E808`, `02:E62A`, `00:EA0D` |
| Small actor $2A direct page | +$07 | 1 | Target half-width. The standard entry supplies 88, alternate opening 128. | `02:E7FC`, `02:E5D2`, `02:E60F` |
| Small actor $2A direct page | +$08 | 1 | Target half-height. Standard 48, alternate opening 28. | `02:E802`, `02:E5D6`, `02:E61A` |
| Small actor $2A direct page | +$0A | 1 | Small ID $2A, doubled to index $F653. | `02:E7D6`, `80:D018` |
| Small actor $2A direct page | +$1A | 1 | Current half-width, increased on opening and decreased before the closing predicate. | `02:E5D4`, `02:E5DC`, `02:E618`, `02:E651`, `02:E712` |
| Small actor $2A direct page | +$1B | 1 | Current half-height modified independently of width. | `02:E5D8`, `02:E5DE`, `02:E623`, `02:E65A`, `02:E6E5` |
| Low WRAM | $0000 | 1 | Only the low byte receives center X. Reused as axis count and as companion subtype. | `02:E7B9`, `02:E7ED`, `02:E60C`, `02:E647`, `29:C7B2`, `29:C5DA` |
| Low WRAM | $0002 | 1 | Center Y. The companion code reads a word from this address, including the untouched adjacent byte. | `02:E7BE`, `02:E7F3`, `29:C5FC` |
| Low WRAM | $0004 | 1 | Target half-width byte. Companion placement later adds a full word from here. | `02:E7C3`, `02:E7F9`, `29:C605` |
| Low WRAM | $0006 | 1 | Target half-height byte, later also the low companion flags input. | `02:E7C8`, `02:E7FF`, `29:C5E3` |
| Low WRAM | $0008 | 1 | Message byte preserved across the pool scan. The prefilled variant must establish it itself. | `02:E7B4`, `02:E805`, `29:B482`, `2A:F4CE` |
| Low WRAM | $0060 | 1 | Task record at offset $30 from $0030. Low byte nonzero holds the actor in its task wait. | `00:EA28`, `00:81A8`, `02:E638`, `29:B4B6` |
| Low WRAM | $00C1 | 1 | Bit 2 cleared on successful allocation then enabled by setup. Ordinary cleanup restores the original byte. | `02:E7DC`, `02:E7E5`, `02:E588`, `02:E6BD`, `08:A569` |
| Low WRAM | $1F38 | 1 | Resource gate consulted twice during initial setup and at close admission. | `02:E521`, `02:E531`, `02:E663` |
| Low WRAM | $1F3F | 1 | Bit 7 busy. Bit 0 selects alternate setup. Allocation clears bit 0 even when it cannot allocate, but only sets bit 7 on success. | `02:E7EA`, `02:E80F`, `04:B8C4`, `02:E556`, `02:E66E`, `15:F4E0`, `02:D086`, `2A:EFE9` |
| Low WRAM | $1F45 | 1 | Set to $7F during setup after the shared weapon reset and zeroed in ordinary close. | `08:DF75`, `02:E5E6`, `02:E6A8` |
| Low WRAM | $1F46 | 1 | Selector passed to text task, low six bits index a word directory. | `00:EA0D`, `00:E6CD`, `00:E6D0` |
| Low WRAM | $1F4F | 1 | Slot publication and completion byte. $2A on success, zero on ordinary close, $7F on the paired watcher completion. | `02:E7D9`, `02:E6A5`, `02:EACF`, `02:EAD7` |
| Low WRAM | $1F50 | 1 | Separate visible signal tested by the capsule owner. | `29:B48E`, `2A:E103` |
| Low WRAM | $1F51 | 1 | Mouth signal sampled independently of the busy flag. | `29:B4A1`, `2A:E0FE` |
| Low WRAM | $1FAD | 1 | Stage number used by the predicates and the capsule selector. | `02:E813`, `02:E822`, `29:B47C` |
| Low WRAM | $1FB4 | 1 | Checkpoint, compared to six only on stage five. | `02:E81C`, `02:E81F` |
| WRAM | $7F:CD4B | 1 | Full control shadow copied from $00C1 before the temporary clear. Single global backup, not per slot. | `02:E7DF`, `08:A565` |
| Low WRAM | $0062 | 2 | Task start address written under D=0. $0032 plus X=$30. | `00:EA2B`, `00:81A3`, `00:8145` |
| Low WRAM | $1FD6 | 3 | Three progression low nibbles tested against the current stage to choose the additional dynamic caller argument. | `04:BE6B`, `04:BE76`, `04:BE81` |
| ROM DB $06 | $D01F | 3 | The three successful match indexes return selectors $2F, $2D and $2E. The failed-match $FF result has no local guard here. | `04:BB75`, `04:BE8B` |
| ROM DB $06 | $DA94 | 13 | Stage-indexed bytes. Stages 1, 6, 7, 8 and 11 yield $0D, $0C, $0B, $0E and $19 respectively. | `29:B47C`, `29:B47F` |
| Type $3F companion DP | +$0B | 1 | Subtype $0A dispatches to the $1F4F watcher. | `29:C5DD`, `02:E947` |
| Type $63 actor DP | +$39 | 1 | Serges Tank defeat cursor selects request at two, poll at four. | `02:D045`, `02:D061`, `02:D078`, `02:D08D` |
| Type $59 actor DP | +$02 | 1 | Agile Flyer defeat cursor selects request at two and poll at four. | `15:F4AF`, `15:F4CA`, `15:F4DD`, `15:F4EC` |
| Type 0 event $0E DP | +$01 | 1 | All-clear event enters 2 before requesting and 4 when busy clears. | `2A:EFC1`, `2A:EFDC`, `2A:EFF0` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `2A:EFC6` | `CC EF` | `2A` | `2A:EFCC` | `2A:EFC3` | All-clear phase byte index $00 in program bank. |
| `2A:EFC8` | `E9 EF` | `2A` | `2A:EFE9` | `2A:EFC3` | All-clear phase byte index $02 in program bank. |
| `2A:EFCA` | `FA EF` | `2A` | `2A:EFFA` | `2A:EFC3` | All-clear phase byte index $04 in program bank. |
| `15:F4B8` | `C0 F4` | `15` | `15:F4C0` | `15:F4B1` | Agile Flyer defeat byte index $00 in program bank. |
| `15:F4BA` | `CD F4` | `15` | `15:F4CD` | `15:F4B1` | Agile Flyer defeat byte index $02 in program bank. |
| `15:F4BC` | `E0 F4` | `15` | `15:F4E0` | `15:F4B1` | Agile Flyer defeat byte index $04 in program bank. |
| `15:F4BE` | `EF F4` | `15` | `15:F4EF` | `15:F4B1` | Agile Flyer defeat byte index $06 in program bank. |
| `02:D04F` | `5B D0` | `02` | `02:D05B` | `02:D047` | Actor $63 defeat byte index $00 in program bank. |
| `02:D051` | `6E D0` | `02` | `02:D06E` | `02:D047` | Actor $63 defeat byte index $02 in program bank. |
| `02:D053` | `86 D0` | `02` | `02:D086` | `02:D047` | Actor $63 defeat byte index $04 in program bank. |
| `02:D055` | `90 D0` | `02` | `02:D090` | `02:D047` | Actor $63 defeat byte index $06 in program bank. |
| `02:D057` | `D1 D0` | `02` | `02:D0D1` | `02:D047` | Actor $63 defeat byte index $08 in program bank. |
| `02:D059` | `F0 D0` | `02` | `02:D0F0` | `02:D047` | Actor $63 defeat byte index $0A in program bank. |
| `29:BC21` | `AC C7` | `29` | `29:C7AC` | `29:BC20` | Pass selector $31 to the paired wrapper. |
| `29:C246` | `AC C7` | `29` | `29:C7AC` | `29:C245` | Pass selector $32 to the paired wrapper. |
| `29:C2BA` | `AC C7` | `29` | `29:C7AC` | `29:C2B9` | Pass selector $33 to the paired wrapper. |
| `29:C379` | `AC C7` | `29` | `29:C7AC` | `29:C378` | Pass selector $14 to the paired wrapper. |
| `29:C540` | `AC C7` | `29` | `29:C7AC` | `29:C53F` | Pass selector $34 to the paired wrapper. |
| `80:F6A7` | `A9 F7` | `80` | `80:F7A9` | `80:D01C` | ID $2A at $F653 plus $54. |
| `80:F6D1` | `12 F8` | `80` | `80:F812` | `80:D01C` | Companion ID $3F at $F653 plus $7E. |
| `02:E956` | `CF EA` | `02` | `02:EACF` | `02:E949` | Subtype $0A selects the global watcher. |
| `02:E51B` | `21 E5` | `02` | `02:E521` | `02:E518` | Setup offset byte index $00 in program bank. |
| `02:E51D` | `31 E5` | `02` | `02:E531` | `02:E518` | Setup offset byte index $02 in program bank. |
| `02:E51F` | `52 E5` | `02` | `02:E552` | `02:E518` | Setup offset byte index $04 in program bank. |
| `02:E604` | `0C E6` | `02` | `02:E60C` | `02:E601` | Active offset byte index $00 in program bank. |
| `02:E606` | `38 E6` | `02` | `02:E638` | `02:E601` | Active offset byte index $02 in program bank. |
| `02:E608` | `42 E6` | `02` | `02:E642` | `02:E601` | Active offset byte index $04 in program bank. |
| `02:E60A` | `B6 E6` | `02` | `02:E6B6` | `02:E601` | Active offset byte index $06 in program bank. |
| `00:EA2C` | `B3 E6` | `00` | `00:E6B3` | `00:EA2B` | Immediate task address word placed into record $0062. The bank-zero scheduler uses the same-bank address. |
| `02:E514` | `FF E5` | `02` | `02:E5FF` | `02:E513` | Enter active dispatch. |
| `02:E5CE` | `13 E8` | `02` | `02:E813` | `02:E5CD` | Check pre-opened geometry. |
| `02:E643` | `13 E8` | `02` | `02:E813` | `02:E642` | Check abbreviated close. |
| `02:E677` | `22 E8` | `02` | `02:E822` | `02:E676` | Check only stage five point six. |
| `02:E681` | `13 E8` | `02` | `02:E813` | `02:E680` | Check full restore exception. |
| `02:E6B7` | `13 E8` | `02` | `02:E813` | `02:E6B6` | Check cleanup exception. |
| `02:E5FC` | `E0 E6` | `02` | `02:E6E0` | `02:E5FB` | Setup mask. |
| `02:E635` | `E0 E6` | `02` | `02:E6E0` | `02:E634` | Opening mask. |
| `02:E6B3` | `E0 E6` | `02` | `02:E6E0` | `02:E6B2` | Closing mask. |
| `00:EA2F` | `A0 81` | `00` | `00:81A0` | `00:EA2E` | Register text task. |
| `02:E6F1` | `A1 E7` | `02` | `02:E7A1` | `02:E6F0` | Split a run of at least 128 into an initial 127 and the residual count. |
| `02:E70A` | `A1 E7` | `02` | `02:E7A1` | `02:E709` | Split a run of at least 128 into an initial 127 and the residual count. |
| `02:E72F` | `A1 E7` | `02` | `02:E7A1` | `02:E72E` | Split a run of at least 128 into an initial 127 and the residual count. |
| `02:E757` | `A1 E7` | `02` | `02:E7A1` | `02:E756` | Split a run of at least 128 into an initial 127 and the residual count. |
| `02:E76E` | `A1 E7` | `02` | `02:E7A1` | `02:E76D` | Split a run of at least 128 into an initial 127 and the residual count. |
| `02:E791` | `A1 E7` | `02` | `02:E7A1` | `02:E790` | Split a run of at least 128 into an initial 127 and the residual count. |
| `02:E7CC` | `97 DA 00` | encoded | `00:DA97` | `02:E7CB` | Shared prefilled request / JSL operand. |
| `2A:EFDF` | `DD DC 08` | encoded | `08:DCDD` | `2A:EFDE` | All-clear request / JSL operand. |
| `2A:EFE5` | `B4 E7 02` | encoded | `02:E7B4` | `2A:EFE4` | All-clear request / JSL operand. |
| `2A:F004` | `A9 DF 08` | encoded | `08:DFA9` | `2A:F003` | All-clear poll and common continuation / JSL operand. |
| `2A:F02A` | `0B E1 08` | encoded | `08:E10B` | `2A:F029` | All-clear poll and common continuation / JML operand. |
| `15:F4B5` | `6D E2 00` | encoded | `00:E26D` | `15:F4B4` | Agile Flyer defeat dispatch / JML operand. |
| `15:F4C1` | `82 C0 2A` | encoded | `2A:C082` | `15:F4C0` | Flyer setup / JSL operand. |
| `15:F4D2` | `AE C0 2A` | encoded | `2A:C0AE` | `15:F4D1` | Flyer dialogue / JSL operand. |
| `15:F4D8` | `B4 E7 02` | encoded | `02:E7B4` | `15:F4D7` | Flyer dialogue / JSL operand. |
| `02:D04B` | `59 D8 00` | encoded | `00:D859` | `02:D04A` | Serges Tank actor $63 defeat selector / JSL operand. |
| `02:D064` | `82 C0 2A` | encoded | `2A:C082` | `02:D063` | Serges Tank request / JSL operand. |
| `02:D073` | `AE C0 2A` | encoded | `2A:C0AE` | `02:D072` | Serges Tank request / JSL operand. |
| `02:D082` | `B4 E7 02` | encoded | `02:E7B4` | `02:D081` | Serges Tank request / JSL operand. |
| `29:C7AD` | `B4 E7 02` | encoded | `02:E7B4` | `29:C7AC` | Message plus independent companion / JSL operand. |
| `29:C7B6` | `0D C6 29` | encoded | `29:C60D` | `29:C7B5` | Message plus independent companion / JSL operand. |
| `29:C262` | `90 C6 08` | encoded | `08:C690` | `29:C261` | Selector $32 continuation / JSL operand. |
| `29:C611` | `97 DA 00` | encoded | `00:DA97` | `29:C610` | Companion allocator / JSL operand. |
| `80:F7AA` | `0F E5 02` | encoded | `02:E50F` | `80:F7A9` | Dialogue bridge / JSL operand. |
| `80:F813` | `47 E9 02` | encoded | `02:E947` | `80:F812` | Companion bridge / JSL operand. |
| `02:EADB` | `5C DB 00` | encoded | `00:DB5C` | `02:EADA` | Watcher completion / JML operand. |
| `04:B8BF` | `B4 E7 02` | encoded | `02:E7B4` | `04:B8BE` | Explicit bit-zero override / JSL operand. |
| `04:B8CC` | `59 D8 00` | encoded | `00:D859` | `04:B8CB` | Explicit bit-zero override / JML operand. |
| `04:B8D9` | `59 D8 00` | encoded | `00:D859` | `04:B8D8` | Poll after override / JML operand. |
| `04:BB71` | `69 BE 04` | encoded | `04:BE69` | `04:BB70` | Dynamic message with override / JSL operand. |
| `04:BB79` | `B4 E7 02` | encoded | `02:E7B4` | `04:BB78` | Dynamic message with override / JSL operand. |
| `04:BB95` | `18 AD 00` | encoded | `00:AD18` | `04:BB94` | Dynamic message poll / JSL operand. |
| `04:BAEF` | `B4 E7 02` | encoded | `02:E7B4` | `04:BAEE` | Alternate setup request $1B / JSL operand. |
| `04:BB11` | `B4 E7 02` | encoded | `02:E7B4` | `04:BB10` | Alternate setup request $1B / JSL operand. |
| `04:BB1A` | `BA BC 04` | encoded | `04:BCBA` | `04:BB19` | Alternate setup request $1B / JSL operand. |
| `29:9B9F` | `B4 E7 02` | encoded | `02:E7B4` | `29:9B9E` | Alternate setup request $1E / JSL operand. |
| `29:9BA8` | `59 D8 00` | encoded | `00:D859` | `29:9BA7` | Alternate setup request $1E / JML operand. |
| `29:9DEA` | `B4 E7 02` | encoded | `02:E7B4` | `29:9DE9` | Alternate setup request $1F / JSL operand. |
| `29:9E0C` | `B4 E7 02` | encoded | `02:E7B4` | `29:9E0B` | Alternate setup request $1F / JSL operand. |
| `29:9E15` | `BA BC 04` | encoded | `04:BCBA` | `29:9E14` | Alternate setup request $1F / JSL operand. |
| `29:A361` | `B4 E7 02` | encoded | `02:E7B4` | `29:A360` | Alternate setup request $1C / JSL operand. |
| `29:A36D` | `59 D8 00` | encoded | `00:D859` | `29:A36C` | Alternate setup request $1C / JML operand. |
| `29:A7DA` | `B4 E7 02` | encoded | `02:E7B4` | `29:A7D9` | Alternate setup request $1D / JSL operand. |
| `29:A87D` | `B4 E7 02` | encoded | `02:E7B4` | `29:A87C` | Alternate setup request $39 / JSL operand. |
| `29:A886` | `59 D8 00` | encoded | `00:D859` | `29:A885` | Alternate setup request $39 / JML operand. |
| `29:AE1A` | `B4 E7 02` | encoded | `02:E7B4` | `29:AE19` | Alternate setup request $1D / JSL operand. |
| `29:A899` | `59 D8 00` | encoded | `00:D859` | `29:A898` | Selector $39 continuation / JML operand. |
| `2A:D8AA` | `B4 E7 02` | encoded | `02:E7B4` | `2A:D8A9` | Selector $36 / JSL operand. |
| `2A:D8BF` | `AC 81 00` | encoded | `00:81AC` | `2A:D8BE` | Selector $36 wait / JSL operand. |
| `2A:E0F6` | `B4 E7 02` | encoded | `02:E7B4` | `2A:E0F5` | Selector $35 / JSL operand. |
| `2A:E10B` | `73 C6 08` | encoded | `08:C673` | `2A:E10A` | Selector $35 wait / JSL operand. |
| `2A:E116` | `90 C6 08` | encoded | `08:C690` | `2A:E115` | Selector $35 wait / JSL operand. |
| `29:B486` | `CB E7 02` | encoded | `02:E7CB` | `29:B485` | Prefilled capsule dialogue / JSL operand. |
| `29:B496` | `49 85 00` | encoded | `00:8549` | `29:B495` | Capsule visible signal / JSL operand. |
| `29:B49E` | `90 C6 08` | encoded | `08:C690` | `29:B49D` | Capsule visible signal / JSL operand. |
| `2A:F4E6` | `CB E7 02` | encoded | `02:E7CB` | `2A:F4E5` | Alternate center and extents / JML operand. |
| `00:890B` | `CE F4 2A` | encoded | `2A:F4CE` | `00:890A` | Scripted opening request $00 / JSL operand. |
| `00:89BC` | `CE F4 2A` | encoded | `2A:F4CE` | `00:89BB` | Scripted opening request $01 / JSL operand. |
| `00:89E8` | `CE F4 2A` | encoded | `2A:F4CE` | `00:89E7` | Scripted opening request $0F / JSL operand. |
| `02:E52D` | `07 87 00` | encoded | `00:8707` | `02:E52C` | First resource gate / JSL operand. |
| `02:E562` | `11 80 01` | encoded | `01:8011` | `02:E561` | Setup variant selection / JSL operand. |
| `02:E583` | `DF A4 08` | encoded | `08:A4DF` | `02:E582` | Initialize window controls / JSL operand. |
| `02:E5E1` | `21 DF 08` | encoded | `08:DF21` | `02:E5E0` | Shared preparation and first mask / JSL operand. |
| `02:E62D` | `07 EA 00` | encoded | `00:EA07` | `02:E62C` | Expand and submit / JSL operand. |
| `02:E6D9` | `2D A5 08` | encoded | `08:A52D` | `02:E6D8` | Cleanup on the next eligible visit / JSL operand. |
| `02:E6DD` | `5C DB 00` | encoded | `00:DB5C` | `02:E6DC` | Cleanup on the next eligible visit / JML operand. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 02:E7B4

Standard request using byte A

```asm
; Source    M   X   Instruction       Interpretation
02:E7B4   8   8   STA $0008         ; Save caller selector at absolute $0008. The four reviewed sites enter with M8/X8.
02:E7B7   8   8   LDA #$80
02:E7B9   8   8   STA $0000         ; Center X $80.
02:E7BC   8   8   LDA #$50
02:E7BE   8   8   STA $0002         ; Center Y $50.
02:E7C1   8   8   LDA #$58
02:E7C3   8   8   STA $0004         ; Target half-width $58.
02:E7C6   8   8   LDA #$30
02:E7C8   8   8   STA $0006         ; Target half-height $30. Fall through to the prefilled variant.
```

### 02:E7CB

Shared prefilled request

```asm
; Source    M   X   Instruction       Interpretation
02:E7CB   8   8   JSL $00DA97       ; JSL preserves the staged bytes. Returns M8/X16 with Z indicating a free record.
```

### 00:DA97

First free small record

```asm
; Source    M   X   Instruction       Interpretation
00:DA97   8   8   REP #$30          ; Force word A and X.
00:DA99  16  16   LDX #$1818        ; Begin at $1818.
00:DA9C  16  16   LDA $0000,X       ; Test both header bytes.
00:DA9F  16  16   BEQ $00:DAFF      ; Zero returns through $DAFF.
00:DAA1  16  16   TXA
00:DAA2  16  16   CLC
00:DAA3  16  16   ADC #$0020        ; Add $20 with carry cleared.
00:DAA6  16  16   TAX
00:DAA7  16  16   CPX #$1D18        ; Exclusive upper bound $1D18 after 40 candidates.
00:DAAA  16  16   BCC $00:DA9C
00:DAAC  16  16   SEP #$20
00:DAAE   8  16   LDA #$01          ; Failure A=1, Z clear and carry set.
00:DAB0   8  16   RTL
```

### 00:DAFF

Allocator success

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Force M8 and Z set. X retains the full slot address. First-slot success has not executed any carry-changing arithmetic.
00:DB01   8  16   RTL
```

### 02:E7CF

Successful request

```asm
; Source    M   X   Instruction       Interpretation
02:E7CF   8  16   BNE $02:E80B      ; Failure skips header, control backup and publication.
02:E7D1   8  16   INC $0000,X       ; Increment the zero header low byte to 1. The tested high byte is already zero.
02:E7D4   8  16   LDA #$2A
02:E7D6   8  16   STA $000A,X       ; Write small ID $2A.
02:E7D9   8  16   STA $1F4F         ; Publish $2A globally.
02:E7DC   8  16   LDA $00C1
02:E7DF   8  16   STA $7FCD4B       ; Preserve the entire control byte at $7F:CD4B.
02:E7E3   8  16   LDA #$04
02:E7E5   8  16   TRB $00C1         ; Clear only bit 2 of $00C1.
02:E7E8   8  16   LDA #$80
02:E7EA   8  16   TSB $1F3F         ; Mark the request busy by setting bit 7.
02:E7ED   8  16   LDA $0000
02:E7F0   8  16   STA $0004,X       ; Slot +$04 receives center X.
02:E7F3   8  16   LDA $0002
02:E7F6   8  16   STA $0005,X       ; Slot +$05 receives center Y.
02:E7F9   8  16   LDA $0004
02:E7FC   8  16   STA $0007,X       ; Slot +$07 receives target half-width.
02:E7FF   8  16   LDA $0006
02:E802   8  16   STA $0008,X       ; Slot +$08 receives target half-height.
02:E805   8  16   LDA $0008
02:E808   8  16   STA $0006,X       ; Slot +$06 receives the message byte last. This path does not initialize +$02.
```

### 02:E80B

Exit shared by success and failure

```asm
; Source    M   X   Instruction       Interpretation
02:E80B   8  16   SEP #$10          ; Both paths enter with X16. SEP discards the high index bytes, leaving the low slot byte or $18 on failure.
02:E80D   8   8   LDA #$01          ; A=1 and N clear.
02:E80F   8   8   TRB $1F3F         ; Clear bit zero and set Z if and only if it was already clear. No busy-bit change here.
02:E812   8   8   RTL               ; M8/X8. Carry set on exhaustion, clear after skipping occupied records on success, inherited if the first was free. Do not use carry as a universal success flag.
```

### 2A:EFC1

Stage $0C all-clear event dispatch

```asm
; Source    M   X   Instruction       Interpretation
2A:EFC1   8   8   LDX $01           ; Byte phase for the type 0 event.
2A:EFC3   8   8   JMP ($EFC6,X)     ; Index three local program-bank words.
```

### 2A:EFCC

All-clear request

```asm
; Source    M   X   Instruction       Interpretation
2A:EFCC   8   8   LDA $0A03
2A:EFCF   8   8   BIT #$04
2A:EFD1   8   8   BEQ $2A:EFE8      ; Require player terrain bit 2.
2A:EFD3   8   8   LDA $1FD9
2A:EFD6   8   8   CMP #$FF
2A:EFD8   8   8   BNE $2A:EFE8      ; Require all eight rematch bits.
2A:EFDA   8   8   LDA #$02
2A:EFDC   8   8   STA $01           ; Set phase 2 before requesting.
2A:EFDE   8   8   JSL $08DCDD       ; Request player transition.
2A:EFE2   8   8   LDA #$30          ; Selector $30.
2A:EFE4   8   8   JSL $02E7B4       ; Full long call. No immediate status check.
2A:EFE8   8   8   RTL
```

### 2A:EFE9

All-clear poll and common continuation

```asm
; Source    M   X   Instruction       Interpretation
2A:EFE9   8   8   LDA $1F3F
2A:EFEC   8   8   BMI $2A:EFFA      ; A negative flag skips the phase change but still reaches shared work.
2A:EFEE   8   8   LDA #$04
2A:EFF0   8   8   STA $01           ; Switch to phase four.
2A:EFF2   8   8   INC $1F36         ; Increment $1F36.
2A:EFF5   8   8   LDA #$04
2A:EFF7   8   8   STA $1FAE         ; Write 4 to $1FAE.
2A:EFFA   8   8   LDA $09CC
2A:EFFD   8   8   AND #$3F
2A:EFFF   8   8   BNE $2A:F007      ; Check the low six global tick bits.
2A:F001   8   8   LDA #$40
2A:F003   8   8   JSL $08DFA9
2A:F007   8   8   REP #$20
2A:F009  16   8   LDA #$FF80
2A:F00C  16   8   STA $0000
2A:F00F  16   8   LDA #$FF80
2A:F012  16   8   STA $0002
2A:F015  16   8   LDA #$00FF
2A:F018  16   8   STA $0004
2A:F01B  16   8   LDA #$00FF
2A:F01E  16   8   STA $0006
2A:F021  16   8   LDA #$0001
2A:F024  16   8   STA $0008
2A:F027  16   8   SEP #$20          ; Return to byte A before tail service.
2A:F029   8   8   JML $08E10B
```

### 15:F4AF

Agile Flyer defeat dispatch

```asm
; Source    M   X   Instruction       Interpretation
15:F4AF   8   8   LDX $02
15:F4B1   8   8   JSR ($F4B8,X)     ; +$02 indexes four near subroutines.
15:F4B4   8   8   JML $00E26D       ; Submit after the selected call.
```

### 15:F4C0

Flyer setup

```asm
; Source    M   X   Instruction       Interpretation
15:F4C0   8   8   JSL $2AC082       ; Request common setup.
15:F4C4   8   8   LDA #$1E
15:F4C6   8   8   STA $33           ; Set counter to decimal 30.
15:F4C8   8   8   LDA #$02
15:F4CA   8   8   STA $02           ; Select the separate decrement state.
15:F4CC   8   8   RTS
```

### 15:F4CD

Flyer dialogue

```asm
; Source    M   X   Instruction       Interpretation
15:F4CD   8   8   DEC $33
15:F4CF   8   8   BNE $15:F4DF      ; Wait for zero after decrement. The thirtieth countdown visit reaches the call.
15:F4D1   8   8   JSL $2AC0AE       ; Invoke common release service.
15:F4D5   8   8   LDA #$38          ; Selector $38.
15:F4D7   8   8   JSL $02E7B4       ; Long call. Its flags are overwritten.
15:F4DB   8   8   LDA #$04
15:F4DD   8   8   STA $02           ; Commit phase 4 regardless of capacity.
15:F4DF   8   8   RTS
```

### 15:F4E0

Flyer poll

```asm
; Source    M   X   Instruction       Interpretation
15:F4E0   8   8   LDA $1F3F
15:F4E3   8   8   BMI $15:F4EE      ; Busy holds this phase.
15:F4E5   8   8   LDA #$01
15:F4E7   8   8   STA $1F5E         ; Publish 1 to $1F5E.
15:F4EA   8   8   LDA #$06
15:F4EC   8   8   STA $02           ; Continue at offset six.
15:F4EE   8   8   RTS
```

### 15:F4EF

Flyer acknowledgement

```asm
; Source    M   X   Instruction       Interpretation
15:F4EF   8   8   LDA $1F5E
15:F4F2   8   8   BPL $15:F4FE      ; Wait for negative $1F5E.
15:F4F4   8   8   STZ $33
15:F4F6   8   8   LDA #$06
15:F4F8   8   8   STA $01           ; Select outer phase 6 and reset nested state.
15:F4FA   8   8   STZ $02
15:F4FC   8   8   STZ $03
15:F4FE   8   8   RTS
```

### 02:D045

Serges Tank actor $63 defeat selector

```asm
; Source    M   X   Instruction       Interpretation
02:D045   8   8   LDX $39
02:D047   8   8   JSR ($D04F,X)     ; Dispatch by +$39.
02:D04A   8   8   JSL $00D859       ; Submit after the subroutine.
02:D04E   8   8   RTS
```

### 02:D05B

Serges Tank request

```asm
; Source    M   X   Instruction       Interpretation
02:D05B   8   8   STZ $02
02:D05D   8   8   STZ $03
02:D05F   8   8   LDA #$02
02:D061   8   8   STA $39           ; Set cursor 2.
02:D063   8   8   JSL $2AC082       ; Common setup.
02:D067   8   8   STZ $1EAA
02:D06A   8   8   LDA #$3C
02:D06C   8   8   STA $33           ; Seed 60 and fall through to decrement immediately.
02:D06E   8   8   DEC $33
02:D070   8   8   BPL $02:D085      ; BPL includes zero. The 61st decrement produces $FF, 60 further visits after setup.
02:D072   8   8   JSL $2AC0AE       ; Release service.
02:D076   8   8   LDA #$04
02:D078   8   8   STA $39           ; Set cursor 4 before requesting.
02:D07A   8   8   LDA #$0A
02:D07C   8   8   STA $1EAA         ; Write 10 to $1EAA.
02:D07F   8   8   LDA #$3A          ; Selector $3A.
02:D081   8   8   JSL $02E7B4       ; Call with byte registers and return directly.
02:D085   8   8   RTS
```

### 02:D086

Serges Tank poll

```asm
; Source    M   X   Instruction       Interpretation
02:D086   8   8   LDA $1F3F
02:D089   8   8   BMI $02:D08F      ; Busy waits.
02:D08B   8   8   LDA #$06
02:D08D   8   8   STA $39           ; On clear select step 6.
02:D08F   8   8   RTS
```

### 29:C7AC

Message plus independent companion

```asm
; Source    M   X   Instruction       Interpretation
29:C7AC   8   8   JSL $02E7B4       ; Forward selector A from one of five local callers.
29:C7B0   8   8   LDA #$0A
29:C7B2   8   8   STA $0000         ; Replace only $0000 with companion subtype $0A.
29:C7B5   8   8   JSL $29C60D       ; Unconditionally request a second small actor, even if dialogue allocation failed.
29:C7B9   8   8   RTS               ; No allocation flag consumed.
```

### 29:BC1E

Bank $29 selector $31

```asm
; Source    M   X   Instruction       Interpretation
29:BC1E   8   8   LDA #$31          ; Load message $31 in byte A.
29:BC20   8   8   JSR $C7AC         ; Near call to the paired request wrapper.
```

### 29:C243

Bank $29 selector $32

```asm
; Source    M   X   Instruction       Interpretation
29:C243   8   8   LDA #$32          ; Load message $32 in byte A.
29:C245   8   8   JSR $C7AC         ; Near call to the paired request wrapper.
```

### 29:C2B7

Bank $29 selector $33

```asm
; Source    M   X   Instruction       Interpretation
29:C2B7   8   8   LDA #$33          ; Load message $33 in byte A.
29:C2B9   8   8   JSR $C7AC         ; Near call to the paired request wrapper.
```

### 29:C376

Bank $29 selector $14

```asm
; Source    M   X   Instruction       Interpretation
29:C376   8   8   LDA #$14          ; Load message $14 in byte A.
29:C378   8   8   JSR $C7AC         ; Near call to the paired request wrapper.
```

### 29:C53D

Bank $29 selector $34

```asm
; Source    M   X   Instruction       Interpretation
29:C53D   8   8   LDA #$34          ; Load message $34 in byte A.
29:C53F   8   8   JSR $C7AC         ; Near call to the paired request wrapper.
```

### 29:C256

Selector $32 continuation

```asm
; Source    M   X   Instruction       Interpretation
29:C256   8   8   LDA $1F3F
29:C259   8   8   BMI $29:C267      ; Wait on bit 7.
29:C25B   8   8   LDA #$02
29:C25D   8   8   STA $03           ; Advance cursor on clear.
29:C25F   8   8   LDA #$03
29:C261   8   8   JSL $08C690       ; Select script 3.
29:C265   8   8   BRA $29:C26A
```

### 29:C60D

Companion allocator

```asm
; Source    M   X   Instruction       Interpretation
29:C60D   8   8   PHP               ; Save processor status.
29:C60E   8   8   SEP #$20
29:C610   8   8   JSL $00DA97       ; Scan the same pool, returning X16.
```

### 29:C614

Companion activation

```asm
; Source    M   X   Instruction       Interpretation
29:C614   8  16   BNE $29:C60B      ; On failure restore saved status directly.
29:C616   8  16   DEC $0000,X       ; Decrement zero to $FF. This negative header is eligible in both scans.
29:C619   8  16   LDA #$3F
29:C61B   8  16   STA $000A,X       ; Select type 1 ID $3F.
29:C61E   8  16   BRA $29:C5DA      ; Jump to shared placement.
```

### 29:C5DA

Companion placement

```asm
; Source    M   X   Instruction       Interpretation
29:C5DA   8  16   LDA $0000
29:C5DD   8  16   STA $000B,X       ; Write subtype $0A.
29:C5E0   8  16   STZ $0002,X       ; Explicitly clear +$02.
29:C5E3   8  16   LDA $0006
29:C5E6   8  16   STA $0011,X       ; Copy low scratch $0006 into flags.
29:C5E9   8  16   REP #$21
29:C5EB  16  16   BIT $0010,X       ; Word BIT sees bit 6 of +$11.
29:C5EE  16  16   BVC $29:C5FA
29:C5F0  16  16   LDA $0002
29:C5F3  16  16   EOR #$FFFF
29:C5F6  16  16   INC A
29:C5F7  16  16   STA $0002         ; Conditionally negate horizontal offset word.
29:C5FA  16  16   LDA $05
29:C5FC  16  16   ADC $0002
29:C5FF  16  16   STA $0005,X       ; Add scratch word $0002 to caller integer X.
29:C602  16  16   LDA $08
29:C604  16  16   CLC
29:C605  16  16   ADC $0004
29:C608  16  16   STA $0008,X       ; Likewise $0004 to Y. The request helper filled only low bytes.
29:C60B  16  16   PLP               ; Restore original status from either path.
```

### 29:C60C

Companion return

```asm
; Source    M   X   Instruction       Interpretation
29:C60C   8   8   RTL               ; Return to the paired wrapper in byte mode.
```

### 80:D008

Ordinary type 1 scan

```asm
; Source    M   X   Instruction       Interpretation
80:D008   8   8   REP #$20
80:D00A  16   8   LDA #$1818        ; Same base as allocator.
80:D00D  16   8   TCD
80:D00E  16   8   SEP #$30          ; Establish M8/X8 before header and dispatch.
80:D010   8   8   LDA $00
80:D012   8   8   BEQ $80:D01F      ; Ignore empty headers.
80:D014   8   8   LDA #$80
80:D016   8   8   TRB $0E
80:D018   8   8   LDA $0A           ; Double the local ID.
80:D01A   8   8   ASL A
80:D01B   8   8   TAX
80:D01C   8   8   JSR ($F653,X)     ; Indirect JSR reads a bank $80 word.
80:D01F   8   8   REP #$21
80:D021  16   8   TDC
80:D022  16   8   ADC #$0020        ; Step by $20.
80:D025  16   8   CMP #$1D18        ; Exclusive bound $1D18.
80:D028  16   8   BCC $80:D00D
80:D02A  16   8   SEP #$30
80:D02C   8   8   RTS
```

### 80:D02D

Restricted scan admission

```asm
; Source    M   X   Instruction       Interpretation
80:D02D   8   8   REP #$20
80:D02F  16   8   LDA #$1818
80:D032  16   8   TCD
80:D033  16   8   SEP #$30
80:D035   8   8   LDA $00
80:D037   8   8   BEQ $80:D050
80:D039   8   8   BPL $80:D048      ; Positive dialogue headers bypass logic. Negative $3F companion headers can still run.
80:D03B   8   8   LDA #$80
80:D03D   8   8   TRB $0E
80:D03F   8   8   LDA $0A
80:D041   8   8   ASL A
80:D042   8   8   TAX
80:D043   8   8   JSR ($F653,X)     ; Same directory on this pass.
80:D046   8   8   BRA $80:D050
```

### 80:F7A9

Dialogue bridge

```asm
; Source    M   X   Instruction       Interpretation
80:F7A9   8   8   JSL $02E50F       ; Call $02:E50F in byte mode.
80:F7AD   8   8   RTS
```

### 80:F812

Companion bridge

```asm
; Source    M   X   Instruction       Interpretation
80:F812   8   8   JSL $02E947       ; Call the separate $3F service.
80:F816   8   8   RTS
```

### 02:E947

Companion subtype

```asm
; Source    M   X   Instruction       Interpretation
02:E947   8   8   LDX $0B
02:E949   8   8   JMP ($E94C,X)     ; Raw +$0B selects a word at $E94C.
```

### 02:EACF

Watcher wait

```asm
; Source    M   X   Instruction       Interpretation
02:EACF   8   8   LDA $1F4F
02:EAD2   8   8   BEQ $02:EAD5      ; Wait while $1F4F is nonzero. The service does not read $1F3F here.
02:EAD4   8   8   RTL
```

### 02:EAD5

Watcher completion

```asm
; Source    M   X   Instruction       Interpretation
02:EAD5   8   8   LDA #$7F
02:EAD7   8   8   STA $1F4F         ; Set $1F4F to $7F on seeing zero.
02:EADA   8   8   JML $00DB5C       ; Free the watcher.
```

### 04:B8AC

Explicit bit-zero override

```asm
; Source    M   X   Instruction       Interpretation
04:B8AC   8   8   LDA $1FD6
04:B8AF   8   8   BIT #$20
04:B8B1   8   8   BNE $04:B8C7      ; Skip repeated request if the local control bit was set.
04:B8B3   8   8   LDA #$20
04:B8B5   8   8   TSB $1FD6
04:B8B8   8   8   LDA #$0A
04:B8BA   8   8   STA $02           ; Select action $0A.
04:B8BC   8   8   LDA #$1A          ; Selector $1A.
04:B8BE   8   8   JSL $02E7B4
04:B8C2   8   8   LDA #$01
04:B8C4   8   8   TSB $1F3F         ; Set $1F3F bit zero immediately after the request, even on failure.
04:B8C7   8   8   INC $10
04:B8C9   8   8   INC $10
04:B8CB   8   8   JML $00D859
```

### 04:B8CF

Poll after override

```asm
; Source    M   X   Instruction       Interpretation
04:B8CF   8   8   LDA $1F3F
04:B8D2   8   8   BMI $04:B8D8      ; Wait on bit 7 despite the bit-zero override.
04:B8D4   8   8   LDA #$0C
04:B8D6   8   8   STA $02           ; Select action $0C on completion.
04:B8D8   8   8   JML $00D859
```

### 04:BE69

Dynamic selector index

```asm
; Source    M   X   Instruction       Interpretation
04:BE69   8   8   LDY #$00
04:BE6B   8   8   LDA $1FD6
04:BE6E   8   8   AND #$0F
04:BE70   8   8   CMP $1FAD         ; Compare the low nibble of three progression bytes against stage.
04:BE73   8   8   BEQ $04:BE8D      ; The first match keeps index zero.
04:BE75   8   8   INY
04:BE76   8   8   LDA $1FD7
04:BE79   8   8   AND #$0F
04:BE7B   8   8   CMP $1FAD
04:BE7E   8   8   BEQ $04:BE8D      ; Second match uses one.
04:BE80   8   8   INY
04:BE81   8   8   LDA $1FD8
04:BE84   8   8   AND #$0F
04:BE86   8   8   CMP $1FAD
04:BE89   8   8   BEQ $04:BE8D      ; Third uses two.
04:BE8B   8   8   LDY #$FF          ; Failure returns $FF.
04:BE8D   8   8   TYA               ; Transfer Y to A.
04:BE8E   8   8   RTL
```

### 04:BB70

Dynamic message with override

```asm
; Source    M   X   Instruction       Interpretation
04:BB70   8   8   JSL $04BE69       ; Obtain the stage-match index.
04:BB74   8   8   TAX
04:BB75   8   8   LDA $D01F,X       ; $06:D01F indexed by X8. No local rejection of $FF.
04:BB78   8   8   JSL $02E7B4       ; Ordinary request with the loaded selector.
04:BB7C   8   8   LDA #$01
04:BB7E   8   8   TSB $1F3F         ; Force bit zero on return.
04:BB81   8   8   INC $10
04:BB83   8   8   INC $10
04:BB85   8   8   RTS
```

### 04:BB86

Dynamic message poll

```asm
; Source    M   X   Instruction       Interpretation
04:BB86   8   8   LDA $1F3F
04:BB89   8   8   BMI $04:BB98      ; Busy delays the next service.
04:BB8B   8   8   LDA #$0E
04:BB8D   8   8   STA $02
04:BB8F   8   8   LDA $37
04:BB91   8   8   STA $1F18
04:BB94   8   8   JSL $00AD18       ; Request service on clear.
04:BB98   8   8   RTS
```

### 04:BAEC

Alternate setup request $1B

```asm
; Source    M   X   Instruction       Interpretation
04:BAEC   8   8   LDA #$1B
04:BAEE   8   8   JSL $02E7B4       ; Pass byte $1B to the standard entry.
04:BAF2   8   8   LDA #$01
04:BAF4   8   8   TSB $1F3F         ; Restore bit zero after the callee cleared it. The actor tests it later at $02:E559.
04:BAF7   8   8   LDX #$06
04:BAF9   8   8   STX $02
04:BAFB   8   8   RTS
```

### 04:BB0E

Alternate setup request $1B

```asm
; Source    M   X   Instruction       Interpretation
04:BB0E   8   8   LDA #$1B
04:BB10   8   8   JSL $02E7B4       ; Pass byte $1B to the standard entry.
04:BB14   8   8   LDA #$01
04:BB16   8   8   TSB $1F3F         ; Restore bit zero after the callee cleared it. The actor tests it later at $02:E559.
04:BB19   8   8   JSL $04BCBA
04:BB1D   8   8   LDA #$00
04:BB1F   8   8   JMP $BC2D
```

### 29:9B9C

Alternate setup request $1E

```asm
; Source    M   X   Instruction       Interpretation
29:9B9C   8   8   LDA #$1E
29:9B9E   8   8   JSL $02E7B4       ; Pass byte $1E to the standard entry.
29:9BA2   8   8   LDA #$01
29:9BA4   8   8   TSB $1F3F         ; Restore bit zero after the callee cleared it. The actor tests it later at $02:E559.
29:9BA7   8   8   JML $00D859
```

### 29:9DE7

Alternate setup request $1F

```asm
; Source    M   X   Instruction       Interpretation
29:9DE7   8   8   LDA #$1F
29:9DE9   8   8   JSL $02E7B4       ; Pass byte $1F to the standard entry.
29:9DED   8   8   LDA #$01
29:9DEF   8   8   TSB $1F3F         ; Restore bit zero after the callee cleared it. The actor tests it later at $02:E559.
29:9DF2   8   8   LDX #$06
29:9DF4   8   8   STX $02
29:9DF6   8   8   RTS
```

### 29:9E09

Alternate setup request $1F

```asm
; Source    M   X   Instruction       Interpretation
29:9E09   8   8   LDA #$1F
29:9E0B   8   8   JSL $02E7B4       ; Pass byte $1F to the standard entry.
29:9E0F   8   8   LDA #$01
29:9E11   8   8   TSB $1F3F         ; Restore bit zero after the callee cleared it. The actor tests it later at $02:E559.
29:9E14   8   8   JSL $04BCBA
29:9E18   8   8   RTS
```

### 29:A35E

Alternate setup request $1C

```asm
; Source    M   X   Instruction       Interpretation
29:A35E   8   8   LDA #$1C
29:A360   8   8   JSL $02E7B4       ; Pass byte $1C to the standard entry.
29:A364   8   8   LDA #$01
29:A366   8   8   TSB $1F3F         ; Restore bit zero after the callee cleared it. The actor tests it later at $02:E559.
29:A369   8   8   JSR $AC54
29:A36C   8   8   JML $00D859
```

### 29:A7D7

Alternate setup request $1D

```asm
; Source    M   X   Instruction       Interpretation
29:A7D7   8   8   LDA #$1D
29:A7D9   8   8   JSL $02E7B4       ; Pass byte $1D to the standard entry.
29:A7DD   8   8   LDA #$01
29:A7DF   8   8   TSB $1F3F         ; Restore bit zero after the callee cleared it. The actor tests it later at $02:E559.
29:A7E2   8   8   LDX #$08
29:A7E4   8   8   STX $02
29:A7E6   8   8   RTS
```

### 29:A876

Alternate setup request $39

```asm
; Source    M   X   Instruction       Interpretation
29:A876   8   8   LDA #$04
29:A878   8   8   STA $02
29:A87A   8   8   LDA #$39
29:A87C   8   8   JSL $02E7B4       ; Pass byte $39 to the standard entry.
29:A880   8   8   LDA #$01
29:A882   8   8   TSB $1F3F         ; Restore bit zero after the callee cleared it. The actor tests it later at $02:E559.
29:A885   8   8   JML $00D859
```

### 29:AE17

Alternate setup request $1D

```asm
; Source    M   X   Instruction       Interpretation
29:AE17   8   8   LDA #$1D
29:AE19   8   8   JSL $02E7B4       ; Pass byte $1D to the standard entry.
29:AE1D   8   8   LDA #$01
29:AE1F   8   8   TSB $1F3F         ; Restore bit zero after the callee cleared it. The actor tests it later at $02:E559.
29:AE22   8   8   RTS
```

### 29:A889

Selector $39 continuation

```asm
; Source    M   X   Instruction       Interpretation
29:A889   8   8   LDA $1F3F
29:A88C   8   8   BMI $29:A898      ; Busy leaves state unchanged.
29:A88E   8   8   LDA #$08
29:A890   8   8   STA $01           ; On clear set phase eight and reset local bytes.
29:A892   8   8   STZ $02
29:A894   8   8   STZ $03
29:A896   8   8   STZ $33
29:A898   8   8   JML $00D859
```

### 2A:D8A2

Selector $36

```asm
; Source    M   X   Instruction       Interpretation
2A:D8A2   8   8   LDA #$0A
2A:D8A4   8   8   STA $00CE
2A:D8A7   8   8   LDA #$36          ; Use $36.
2A:D8A9   8   8   JSL $02E7B4
2A:D8AD   8   8   INC $02           ; Advance two bytes without restoring bit zero.
2A:D8AF   8   8   INC $02
2A:D8B1   8   8   RTS
```

### 2A:D8B2

Selector $36 wait

```asm
; Source    M   X   Instruction       Interpretation
2A:D8B2   8   8   LDA $1F3F
2A:D8B5   8   8   BMI $2A:D8C8      ; Wait for bit 7 to clear.
2A:D8B7   8   8   REP #$20
2A:D8B9  16   8   LDX #$20
2A:D8BB  16   8   LDA #$93A8
2A:D8BE  16   8   JSL $0081AC       ; Register the next task.
2A:D8C2  16   8   SEP #$20          ; Return to byte A.
2A:D8C4   8   8   INC $02
2A:D8C6   8   8   INC $02
2A:D8C8   8   8   RTS
```

### 2A:E0F3

Selector $35

```asm
; Source    M   X   Instruction       Interpretation
2A:E0F3   8   8   LDA #$35
2A:E0F5   8   8   JSL $02E7B4       ; Pass $35.
2A:E0F9   8   8   LDA #$02
2A:E0FB   8   8   STA $03           ; Set local step 2.
2A:E0FD   8   8   RTS
```

### 2A:E0FE

Selector $35 wait

```asm
; Source    M   X   Instruction       Interpretation
2A:E0FE   8   8   LDA $1F51
2A:E101   8   8   BNE $2A:E10E
2A:E103   8   8   LDA $1F50
2A:E106   8   8   CMP #$01
2A:E108   8   8   BNE $2A:E10E      ; Mouth state gates a separate tick.
2A:E10A   8   8   JSL $08C673
2A:E10E   8   8   LDA $1F3F
2A:E111   8   8   BMI $2A:E121      ; Bit 7 delays the state change.
2A:E113   8   8   LDA #$01
2A:E115   8   8   JSL $08C690
2A:E119   8   8   LDA #$3C
2A:E11B   8   8   STA $34           ; Start 60 ticks on release.
2A:E11D   8   8   LDA #$04
2A:E11F   8   8   STA $03
2A:E121   8   8   RTS
```

### 29:B468

Prefilled capsule dialogue

```asm
; Source    M   X   Instruction       Interpretation
29:B468   8   8   LDA #$80
29:B46A   8   8   STA $0000         ; Duplicate the standard center and extents in scratch.
29:B46D   8   8   LDA #$50
29:B46F   8   8   STA $0002
29:B472   8   8   LDA #$58
29:B474   8   8   STA $0004
29:B477   8   8   LDA #$30
29:B479   8   8   STA $0006
29:B47C   8   8   LDX $1FAD         ; Select by stage.
29:B47F   8   8   LDA $DA94,X       ; Read $06:DA94,X.
29:B482   8   8   STA $0008         ; Supply the message in $0008 instead of A at the public entry.
29:B485   8   8   JSL $02E7CB       ; Call directly into the allocator at $02:E7CB.
29:B489   8   8   RTS
```

### 29:B48A

Capsule visible signal

```asm
; Source    M   X   Instruction       Interpretation
29:B48A   8   8   LDX $03
29:B48C   8   8   BNE $29:B4AA      ; A nonzero nested step polls printing instead.
29:B48E   8   8   LDA $1F50
29:B491   8   8   BEQ $29:B4A9      ; Wait for $1F50 to become nonzero.
29:B493   8   8   LDA #$5B
29:B495   8   8   JSL $008549
29:B499   8   8   INC $03           ; Set speaking substate.
29:B49B   8   8   LDA #$02
29:B49D   8   8   JSL $08C690
29:B4A1   8   8   LDA $1F51
29:B4A4   8   8   STA $36           ; Save current $1F51.
29:B4A6   8   8   JMP $B571
```

### 29:B4A9

Capsule wait return

```asm
; Source    M   X   Instruction       Interpretation
29:B4A9   8   8   RTS               ; No visible message yet.
```

### 29:B4AA

Capsule busy flag

```asm
; Source    M   X   Instruction       Interpretation
29:B4AA   8   8   LDA $1F3F
29:B4AD   8   8   BMI $29:B4B6      ; Negative keeps the speaking path.
29:B4AF   8   8   LDA #$04
29:B4B1   8   8   STA $02           ; Clear permits dematerialization.
29:B4B3   8   8   STZ $03
29:B4B5   8   8   RTS
```

### 29:B4B6

Capsule task test

```asm
; Source    M   X   Instruction       Interpretation
29:B4B6   8   8   LDA $0060
29:B4B9   8   8   BEQ $29:B4D8      ; $0060 is separate from bit 7. Zero skips dialogue advancement.
29:B4BB   8   8   LDA $1F51         ; Read mouth state while active.
```

### 2A:F4CE

Alternate center and extents

```asm
; Source    M   X   Instruction       Interpretation
2A:F4CE   8   8   STA $0008         ; Store caller selector in $0008.
2A:F4D1   8   8   LDA #$7F
2A:F4D3   8   8   STA $0000         ; Center X $7F.
2A:F4D6   8   8   LDA #$C4
2A:F4D8   8   8   STA $0002         ; Center Y $C4.
2A:F4DB   8   8   LDA #$80
2A:F4DD   8   8   STA $0004         ; Target half-width $80.
2A:F4E0   8   8   LDA #$1C
2A:F4E2   8   8   STA $0006         ; Target half-height $1C.
2A:F4E5   8   8   JML $02E7CB       ; Tail-call the prefilled entry so RTL returns directly to the initial caller.
```

### 00:8908

Scripted opening request $00

```asm
; Source    M   X   Instruction       Interpretation
00:8908   8   8   LDA #$00
00:890A   8   8   JSL $2AF4CE       ; Supply $00 to the alternate window wrapper.
```

### 00:89B9

Scripted opening request $01

```asm
; Source    M   X   Instruction       Interpretation
00:89B9   8   8   LDA #$01
00:89BB   8   8   JSL $2AF4CE       ; Supply $01 to the alternate window wrapper.
```

### 00:89E5

Scripted opening request $0F

```asm
; Source    M   X   Instruction       Interpretation
00:89E5   8   8   LDA #$0F
00:89E7   8   8   JSL $2AF4CE       ; Supply $0F to the alternate window wrapper.
```

### 02:E50F

Window entry

```asm
; Source    M   X   Instruction       Interpretation
02:E50F   8   8   LDX $01
02:E511   8   8   BEQ $02:E516      ; Zero phase dispatches setup.
02:E513   8   8   JMP $E5FF         ; Nonzero jumps to the active dispatcher.
```

### 02:E516

Setup selection

```asm
; Source    M   X   Instruction       Interpretation
02:E516   8   8   LDX $02
02:E518   8   8   JMP ($E51B,X)     ; +$02 indexes three word targets.
```

### 02:E521

First resource gate

```asm
; Source    M   X   Instruction       Interpretation
02:E521   8   8   LDA $1F38
02:E524   8   8   BNE $02:E530      ; Wait for $1F38 zero.
02:E526   8   8   LDA #$02
02:E528   8   8   STA $02           ; Advance before making the request.
02:E52A   8   8   LDY #$0E
02:E52C   8   8   JSL $008707       ; Request index $0E.
02:E530   8   8   RTL
```

### 02:E531

Second resource gate

```asm
; Source    M   X   Instruction       Interpretation
02:E531   8   8   LDA $1F38
02:E534   8   8   BNE $02:E551      ; Wait for $1F38 again.
02:E536   8   8   LDA #$04
02:E538   8   8   STA $02           ; Select final initialization.
02:E53A   8   8   LDA #$04
02:E53C   8   8   TSB $00A3         ; Set shadow bit 2.
02:E53F   8   8   REP #$30
02:E541  16  16   PHB
02:E542  16  16   LDX #$0300
02:E545  16  16   LDY #$BC00
02:E548  16  16   LDA #$001F
02:E54B  16  16   MVN $00,$7F       ; Back up 32 bytes from $00:0300 to $7F:BC00.
02:E54E  16  16   PLB               ; Restore DB and narrow both widths.
02:E54F  16  16   SEP #$30
02:E551   8   8   RTL
```

### 02:E552

Setup variant selection

```asm
; Source    M   X   Instruction       Interpretation
02:E552   8   8   INC $01           ; Change phase to active and reset substate.
02:E554   8   8   STZ $02
02:E556   8   8   LDA $1F3F
02:E559   8   8   LSR A             ; Shift global bit zero into carry.
02:E55A   8   8   BCS $02:E569      ; Set selects the alternate branch.
02:E55C   8   8   REP #$10
02:E55E   8  16   LDY #$011C        ; Clear requests resource $011C with Y16.
02:E561   8  16   JSL $018011
02:E565   8  16   SEP #$10          ; Restore byte indices.
02:E567   8   8   BRA $02:E57D
```

### 02:E569

Initialize window controls

```asm
; Source    M   X   Instruction       Interpretation
02:E569   8   8   REP #$20          ; Alternate branch writes four words to the working buffer.
02:E56B  16   8   LDX #$06
02:E56D  16   8   LDA $05BC20,X
02:E571  16   8   STA $0300,X
02:E574  16   8   DEX
02:E575  16   8   DEX
02:E576  16   8   BPL $02:E56D
02:E578  16   8   SEP #$20
02:E57A   8   8   INC $00A1         ; Signal a pending update.
02:E57D   8   8   LDA #$01
02:E57F   8   8   STA $2105
02:E582   8   8   JSL $08A4DF       ; Save control shadows.
02:E586   8   8   LDA #$04
02:E588   8   8   TSB $00C1         ; Set bit 2 of $00C1 after the earlier clear.
02:E58B   8   8   LDA #$22
02:E58D   8   8   STA $00C5
02:E590   8   8   STZ $00C6
02:E593   8   8   LDA #$02
02:E595   8   8   STA $00C8
02:E598   8   8   STZ $212A
02:E59B   8   8   STZ $1FAA
02:E59E   8   8   STZ $212B
02:E5A1   8   8   STZ $1FAB
02:E5A4   8   8   LDA #$FF
02:E5A6   8   8   STA $2126
02:E5A9   8   8   STZ $2127
02:E5AC   8   8   LDA #$13
02:E5AE   8   8   STA $212E
02:E5B1   8   8   STA $1FA8
02:E5B4   8   8   LDA #$80
02:E5B6   8   8   STA $00C9
02:E5B9   8   8   LDA #$A0
02:E5BB   8   8   STA $00CA
02:E5BE   8   8   LDA #$3F
02:E5C0   8   8   STA $00CB
02:E5C3   8   8   LDA #$5F
02:E5C5   8   8   STA $00CC
02:E5C8   8   8   LDA #$9F
02:E5CA   8   8   STA $00CD
02:E5CD   8   8   JSR $E813         ; Test stage zero or stage five checkpoint six.
02:E5D0   8   8   BNE $02:E5DC      ; Ordinary path starts with zero extents.
02:E5D2   8   8   LDA $07
02:E5D4   8   8   STA $1A           ; Special path starts fully expanded.
02:E5D6   8   8   LDA $08
02:E5D8   8   8   STA $1B
02:E5DA   8   8   BRA $02:E5E0
```

### 02:E5DC

Shared preparation and first mask

```asm
; Source    M   X   Instruction       Interpretation
02:E5DC   8   8   STZ $1A           ; Clear both extents on the ordinary route.
02:E5DE   8   8   STZ $1B
02:E5E0   8   8   JSL $08DF21       ; Clear weapon records and reset player counters.
02:E5E4   8   8   LDA #$7F
02:E5E6   8   8   STA $1F45         ; Publish $7F at $1F45.
02:E5E9   8   8   PHB
02:E5EA   8   8   REP #$30
02:E5EC  16  16   LDX #$EB2A
02:E5EF  16  16   LDY #$08D1
02:E5F2  16  16   LDA #$000D
02:E5F5  16  16   MVN $06,$00       ; Copy 14 control bytes to $00:08D1.
02:E5F8  16  16   SEP #$30
02:E5FA   8   8   PLB
02:E5FB   8   8   JSR $E6E0         ; Initialize the mask runs.
02:E5FE   8   8   RTL
```

### 02:E5FF

Active selection

```asm
; Source    M   X   Instruction       Interpretation
02:E5FF   8   8   LDX $02
02:E601   8   8   JMP ($E604,X)     ; +$02 now indexes four active word targets.
```

### 02:E60C

Expand and submit

```asm
; Source    M   X   Instruction       Interpretation
02:E60C   8   8   STZ $0000         ; Clear changed-axis count.
02:E60F   8   8   LDA $07
02:E611   8   8   CMP $1A
02:E613   8   8   BEQ $02:E61A      ; Equal width skips an increment.
02:E615   8   8   INC $0000
02:E618   8   8   INC $1A           ; Increment width and its change count.
02:E61A   8   8   LDA $08
02:E61C   8   8   CMP $1B
02:E61E   8   8   BEQ $02:E625      ; Do the same independently for height.
02:E620   8   8   INC $0000
02:E623   8   8   INC $1B
02:E625   8   8   LDA $0000
02:E628   8   8   BNE $02:E634      ; Any change defers launch. Even the final growth tick only redraws.
02:E62A   8   8   LDA $06           ; Load selector saved in +$06.
02:E62C   8   8   JSL $00EA07       ; Queue the text task on the first unchanged opening tick, ordinarily visit 89.
02:E630   8   8   LDA #$02
02:E632   8   8   STA $02           ; Select wait.
02:E634   8   8   JSR $E6E0         ; Refresh mask.
02:E637   8   8   RTL
```

### 02:E638

Task wait

```asm
; Source    M   X   Instruction       Interpretation
02:E638   8   8   LDA $0060
02:E63B   8   8   BNE $02:E641      ; Low task byte nonzero holds here.
02:E63D   8   8   LDA #$04
02:E63F   8   8   STA $02           ; Select closing, without decrementing extents this visit.
02:E641   8   8   RTL
```

### 02:E642

Close and release the busy flag

```asm
; Source    M   X   Instruction       Interpretation
02:E642   8   8   JSR $E813
02:E645   8   8   BEQ $02:E663      ; Special route bypasses both decrements.
02:E647   8   8   STZ $0000         ; Ordinary route counts axes that started nonzero.
02:E64A   8   8   LDA $1A
02:E64C   8   8   BEQ $02:E653
02:E64E   8   8   INC $0000
02:E651   8   8   DEC $1A           ; Decrement width.
02:E653   8   8   LDA $1B
02:E655   8   8   BEQ $02:E65C
02:E657   8   8   INC $0000
02:E65A   8   8   DEC $1B           ; Decrement height.
02:E65C   8   8   LDA $0000
02:E65F   8   8   CMP #$01
02:E661   8   8   BNE $02:E6B2      ; Only a change count of exactly one goes to the release test. Ordinary visit 49 changes (40,0) to (39,0).
02:E663   8   8   LDA $1F38
02:E666   8   8   BNE $02:E6B5      ; Nonzero resource status postpones release after the decrement.
02:E668   8   8   LDA #$06
02:E66A   8   8   STA $02           ; Select cleanup before clearing busy.
02:E66C   8   8   LDA #$80
02:E66E   8   8   TRB $1F3F         ; Clear bit 7 with no change to bit zero.
02:E671   8   8   LDA #$09
02:E673   8   8   STA $2105
02:E676   8   8   JSR $E822         ; Alternate predicate excludes stage zero.
02:E679   8   8   BEQ $02:E6B1      ; Stage five checkpoint six skips the rest.
02:E67B   8   8   LDA #$04
02:E67D   8   8   TSB $00A3
02:E680   8   8   JSR $E813
02:E683   8   8   BEQ $02:E6B1      ; Stage zero skips the final resets.
02:E685   8   8   STZ $2123
02:E688   8   8   STZ $00C5
02:E68B   8   8   STZ $00C9
02:E68E   8   8   STZ $00CA
02:E691   8   8   LDA #$E0
02:E693   8   8   STA $2132
02:E696   8   8   LDA #$20
02:E698   8   8   STA $00CB
02:E69B   8   8   LDA #$40
02:E69D   8   8   STA $00CC
02:E6A0   8   8   LDA #$80
02:E6A2   8   8   STA $00CD
02:E6A5   8   8   STZ $1F4F         ; Ordinary close clears $1F4F and $1F45.
02:E6A8   8   8   STZ $1F45
02:E6AB   8   8   STZ $08D1         ; Disable both control channels.
02:E6AE   8   8   STZ $08D8
02:E6B1   8   8   RTL
```

### 02:E6B2

Closing exits

```asm
; Source    M   X   Instruction       Interpretation
02:E6B2   8   8   JSR $E6E0         ; Zero or two changes refresh the mask.
02:E6B5   8   8   RTL               ; A blocked release returns here without refreshing.
```

### 02:E6B6

Cleanup on the next eligible visit

```asm
; Source    M   X   Instruction       Interpretation
02:E6B6   8   8   JSR $E813
02:E6B9   8   8   BEQ $02:E6DC      ; Special path skips restoration and goes directly to slot release.
02:E6BB   8   8   LDA #$04
02:E6BD   8   8   TRB $00C1         ; Clear bit 2 temporarily.
02:E6C0   8   8   STZ $1F2C
02:E6C3   8   8   REP #$30
02:E6C5  16  16   PHB
02:E6C6  16  16   LDX #$BC00
02:E6C9  16  16   LDY #$0300
02:E6CC  16  16   LDA #$001F
02:E6CF  16  16   MVN $7F,$00       ; Restore 32 working bytes from $7F:BC00.
02:E6D2  16  16   PLB
02:E6D3  16  16   SEP #$30
02:E6D5   8   8   INC $00A1         ; Request an update.
02:E6D8   8   8   JSL $08A52D       ; Restore controls including original $00C1.
02:E6DC   8   8   JML $00DB5C       ; Retire the controller after busy has already cleared.
```

### 02:E813

Special-stage predicate

```asm
; Source    M   X   Instruction       Interpretation
02:E813   8   8   LDA $1FAD
02:E816   8   8   BEQ $02:E821      ; Stage zero returns Z set directly.
02:E818   8   8   CMP #$05
02:E81A   8   8   BNE $02:E821      ; Any other stage except five returns Z clear.
02:E81C   8   8   LDA $1FB4
02:E81F   8   8   CMP #$06          ; Stage five returns Z set only for checkpoint six.
02:E821   8   8   RTS
```

### 02:E822

Narrower predicate

```asm
; Source    M   X   Instruction       Interpretation
02:E822   8   8   LDA $1FAD
02:E825   8   8   BRA $02:E818      ; Branch to the compare, skipping stage-zero acceptance.
```

### 00:DB5C

Controller or companion release

```asm
; Source    M   X   Instruction       Interpretation
00:DB5C   8   8   REP #$20
00:DB5E  16   8   STZ $00           ; Clear the header and +$02 word for reuse.
00:DB60  16   8   STZ $02
00:DB62  16   8   STZ $0E           ; Also clear +$0E word.
00:DB64  16   8   SEP #$20
00:DB66   8   8   RTL
```

### 02:E6E0

Compute mask runs from current extents

```asm
; Source    M   X   Instruction       Interpretation
02:E6E0   8   8   LDX #$00
02:E6E2   8   8   LDA $05           ; Center Y minus half-height gives the top run.
02:E6E4   8   8   SEC
02:E6E5   8   8   SBC $1B
02:E6E7   8   8   CMP #$80
02:E6E9   8   8   BCC $02:E6F3      ; Byte counts at least $80 call the split helper.
02:E6EB   8   8   LDY #$FF
02:E6ED   8   8   STY $0000
02:E6F0   8   8   JSR $E7A1
02:E6F3   8   8   STA $0952,X
02:E6F6   8   8   LDA #$FF
02:E6F8   8   8   STA $0953,X
02:E6FB   8   8   INX
02:E6FC   8   8   INX
02:E6FD   8   8   LDA $1B
02:E6FF   8   8   ASL A             ; Double half-height for the center run.
02:E700   8   8   CMP #$80
02:E702   8   8   BCC $02:E70C
02:E704   8   8   LDY #$FF
02:E706   8   8   STY $0000
02:E709   8   8   JSR $E7A1
02:E70C   8   8   STA $0952,X
02:E70F   8   8   LDA $04
02:E711   8   8   SEC
02:E712   8   8   SBC $1A           ; Subtract current half-width from center X.
02:E714   8   8   BPL $02:E718
02:E716   8   8   LDA #$00          ; Negative left endpoint becomes zero.
02:E718   8   8   STA $0953,X
02:E71B   8   8   INX
02:E71C   8   8   INX
02:E71D   8   8   LDA #$E0
02:E71F   8   8   SEC
02:E720   8   8   SBC $05
02:E722   8   8   SEC
02:E723   8   8   SBC $1B           ; Bottom run is 224 minus center Y minus half-height.
02:E725   8   8   CMP #$80
02:E727   8   8   BCC $02:E731
02:E729   8   8   LDY #$FF
02:E72B   8   8   STY $0000
02:E72E   8   8   JSR $E7A1
02:E731   8   8   STA $0952,X
02:E734   8   8   LDA #$FF
02:E736   8   8   STA $0953,X
02:E739   8   8   INX
02:E73A   8   8   INX
02:E73B   8   8   STZ $0952,X       ; Terminate the first run list.
02:E73E   8   8   INX
02:E73F   8   8   REP #$21
02:E741  16   8   TXA
02:E742  16   8   ADC #$0902
02:E745  16   8   STA $08DB         ; Store $0902 plus X as a word at $08DB.
02:E748  16   8   SEP #$20
02:E74A   8   8   LDA $05
02:E74C   8   8   SEC
02:E74D   8   8   SBC $1B           ; Compute the corresponding top run for the other edge.
02:E74F   8   8   CMP #$80
02:E751   8   8   BCC $02:E759
02:E753   8   8   STZ $0000
02:E756   8   8   JSR $E7A1
02:E759   8   8   STA $0952,X
02:E75C   8   8   LDA #$00
02:E75E   8   8   STA $0953,X
02:E761   8   8   INX
02:E762   8   8   INX
02:E763   8   8   LDA $1B
02:E765   8   8   ASL A             ; Double height again.
02:E766   8   8   CMP #$80
02:E768   8   8   BCC $02:E770
02:E76A   8   8   STZ $0000
02:E76D   8   8   JSR $E7A1
02:E770   8   8   STA $0952,X
02:E773   8   8   LDA $04
02:E775   8   8   CLC
02:E776   8   8   ADC $1A           ; Add half-width to center X.
02:E778   8   8   BMI $02:E77C
02:E77A   8   8   LDA #$FF          ; If bit 7 is clear replace this result with $FF.
02:E77C   8   8   STA $0953,X
02:E77F   8   8   INX
02:E780   8   8   INX
02:E781   8   8   LDA #$E0
02:E783   8   8   SEC
02:E784   8   8   SBC $05
02:E786   8   8   SEC
02:E787   8   8   SBC $1B
02:E789   8   8   CMP #$80
02:E78B   8   8   BCC $02:E793
02:E78D   8   8   STZ $0000
02:E790   8   8   JSR $E7A1
02:E793   8   8   STA $0952,X
02:E796   8   8   LDA #$00
02:E798   8   8   STA $0953,X
02:E79B   8   8   INX
02:E79C   8   8   INX
02:E79D   8   8   STZ $0952,X       ; Terminate the second list.
02:E7A0   8   8   RTS
```

### 02:E7A1

Split an oversized run

```asm
; Source    M   X   Instruction       Interpretation
02:E7A1   8   8   PHA               ; Preserve the byte count.
02:E7A2   8   8   LDA #$7F
02:E7A4   8   8   STA $0952,X       ; Emit a 127-count entry.
02:E7A7   8   8   LDA $0000
02:E7AA   8   8   STA $0953,X       ; Companion byte is supplied in absolute scratch $0000.
02:E7AD   8   8   INX
02:E7AE   8   8   INX               ; Advance X by two and restore count.
02:E7AF   8   8   PLA
02:E7B0   8   8   SEC
02:E7B1   8   8   SBC #$7F          ; Return the remaining count minus 127 accounted for by the first entry.
02:E7B3   8   8   RTS
```

### 00:EA07

Queue the text task

```asm
; Source    M   X   Instruction       Interpretation
00:EA07   8   8   PHX
00:EA08   8   8   PHY
00:EA09   8   8   PHP
00:EA0A   8   8   PHD
00:EA0B   8   8   SEP #$30
00:EA0D   8   8   STA $1F46         ; Save selector in $1F46.
00:EA10   8   8   STZ $1F49
00:EA13   8   8   STZ $1F4B
00:EA16   8   8   LDA #$01
00:EA18   8   8   STA $1F47         ; Set $1F47 to 1 and $1F48 to 2.
00:EA1B   8   8   LDA #$02
00:EA1D   8   8   STA $1F48
00:EA20   8   8   REP #$20
00:EA22  16   8   LDA #$0000
00:EA25  16   8   TCD               ; Switch D to zero.
00:EA26  16   8   LDX #$30
00:EA28  16   8   STX $0060         ; Store $30 to the task status byte provisionally.
00:EA2B  16   8   LDA #$E6B3        ; Load the task entry word.
00:EA2E  16   8   JSR $81A0         ; X=$30 selects record $0060.
00:EA31  16   8   PLD
00:EA32  16   8   PLP               ; Restore saved byte context.
```

### 00:EA33

Return to the window

```asm
; Source    M   X   Instruction       Interpretation
00:EA33   8   8   PLY               ; Restore Y and X before RTL.
00:EA34   8   8   PLX
00:EA35   8   8   RTL
```

### 00:81A0

Scheduler registration

```asm
; Source    M   X   Instruction       Interpretation
00:81A0  16   8   PHP
00:81A1  16   8   REP #$20
00:81A3  16   8   STA $32,X         ; Write entry at $0032+X, here $0062.
00:81A5  16   8   LDA #$0101
00:81A8  16   8   STA $30,X         ; Store $0101 at $0030+X, replacing the provisional byte.
00:81AA  16   8   PLP               ; Restore caller status.
```

### 00:81AB

Scheduler registration return

```asm
; Source    M   X   Instruction       Interpretation
00:81AB  16   8   RTS               ; Word A and byte indices for this caller.
```

### 00:E6B3

Task selector consumption

```asm
; Source    M   X   Instruction       Interpretation
00:E6B3   8   8   SEP #$30          ; Set both widths to eight bits.
00:E6B5   8   8   JSR $E9F1
00:E6B8   8   8   LDA $1F46
00:E6BB   8   8   BMI $00:E6C2      ; A negative selector bypasses the resource request.
00:E6BD   8   8   LDY #$0E
00:E6BF   8   8   JSR $8713
00:E6C2   8   8   JSR $815F         ; Yield through the scheduler.
00:E6C5   8   8   LDA #$04
00:E6C7   8   8   TSB $C1
00:E6C9   8   8   LDA #$0A
00:E6CB   8   8   STA $CE
00:E6CD   8   8   LDA $1F46
00:E6D0   8   8   AND #$3F          ; Low six bits select the message.
00:E6D2   8   8   ASL A             ; Double for a word table.
00:E6D3   8   8   TAX
00:E6D4   8   8   REP #$20
00:E6D6  16   8   LDA $27D800,X     ; Fetch the selected program word. No message data is reproduced.
00:E6DA  16   8   STA $68
```

### 08:DF21

Window setup affects actors outside the window

```asm
; Source    M   X   Instruction       Interpretation
08:DF21   8   8   REP #$30
08:DF23  16  16   LDX #$10D8        ; Iterate nine weapon slots.
08:DF26  16  16   STZ $0000,X       ; Clear headers, nested state and visibility words.
08:DF29  16  16   STZ $0002,X
08:DF2C  16  16   STZ $000E,X
08:DF2F  16  16   TXA
08:DF30  16  16   CLC
08:DF31  16  16   ADC #$0040
08:DF34  16  16   TAX
08:DF35  16  16   CMP #$1318
08:DF38  16  16   BCC $08:DF26      ; End before $1318.
08:DF3A  16  16   LDX #$0B48        ; Iterate the $0B48 pool separately.
08:DF3D  16  16   LDA $000A,X
08:DF40  16  16   AND #$00FF
08:DF43  16  16   CMP #$0001
08:DF46  16  16   BEQ $08:DF4E      ; Preserve type 1 in this second pool.
08:DF48  16  16   STZ $0000,X
08:DF4B  16  16   STZ $0002,X
08:DF4E  16  16   TXA
08:DF4F  16  16   CLC
08:DF50  16  16   ADC #$0020
08:DF53  16  16   TAX
08:DF54  16  16   CMP #$0CC8        ; Stop before $0CC8.
08:DF57  16  16   BCC $08:DF3D
08:DF59  16  16   SEP #$30          ; Restore both byte widths.
08:DF5B   8   8   PHD
08:DF5C   8   8   PEA $09D8
08:DF5F   8   8   PLD               ; Set D to player $09D8.
08:DF60   8   8   LDA $33
08:DF62   8   8   LSR A
08:DF63   8   8   TAX
08:DF64   8   8   LDA $AF56,X
08:DF67   8   8   STA $67           ; Restore shot limit from selection.
08:DF69   8   8   STZ $63
08:DF6B   8   8   STZ $35           ; Clear active shot count.
08:DF6D   8   8   STZ $7D
08:DF6F   8   8   STZ $8D
08:DF71   8   8   STZ $AA
08:DF73   8   8   STZ $89
08:DF75   8   8   STZ $1F45         ; Clear global $1F45 before $02:E5E6 overwrites it.
08:DF78   8   8   STZ $1F32
08:DF7B   8   8   STZ $1F64
08:DF7E   8   8   STZ $1F35
08:DF81   8   8   LDA #$04
08:DF83   8   8   TRB $A5
08:DF85   8   8   PLD               ; Restore caller D.
08:DF86   8   8   RTL
```

### 08:A4DF

Save additional control bytes

```asm
; Source    M   X   Instruction       Interpretation
08:A4DF   8   8   LDA $00C8
08:A4E2   8   8   STA $7FCD40       ; Backup area starts at $7F:CD40.
08:A4E6   8   8   LDA $00C5
08:A4E9   8   8   STA $7FCD41
08:A4ED   8   8   LDA $00C6
08:A4F0   8   8   STA $7FCD4A
08:A4F4   8   8   LDA $00C2
08:A4F7   8   8   STA $7FCD49       ; Preserve $00C2 separately. $00C1 was already saved on allocation.
08:A4FB   8   8   LDA $1FA8
08:A4FE   8   8   STA $7FCD42
08:A502   8   8   LDA $00C9
08:A505   8   8   STA $7FCD43
08:A509   8   8   LDA $00CA
08:A50C   8   8   STA $7FCD44
08:A510   8   8   LDA $00CB
08:A513   8   8   STA $7FCD45
08:A517   8   8   LDA $00CC
08:A51A   8   8   STA $7FCD46
08:A51E   8   8   LDA $00CD
08:A521   8   8   STA $7FCD47
08:A525   8   8   LDA $1FAB
08:A528   8   8   STA $7FCD48       ; Save final control shadow.
08:A52C   8   8   RTL
```

### 08:A52D

Restore controls

```asm
; Source    M   X   Instruction       Interpretation
08:A52D   8   8   LDA $7FCD40
08:A531   8   8   STA $00C8         ; Restore $00C8 and related controls.
08:A534   8   8   LDA $7FCD41
08:A538   8   8   STA $00C5
08:A53B   8   8   LDA $7FCD4A
08:A53F   8   8   STA $00C6
08:A542   8   8   LDA $7FCD43
08:A546   8   8   STA $00C9
08:A549   8   8   LDA $7FCD44
08:A54D   8   8   STA $00CA
08:A550   8   8   LDA $7FCD45
08:A554   8   8   STA $00CB
08:A557   8   8   LDA $7FCD46
08:A55B   8   8   STA $00CC
08:A55E   8   8   LDA $7FCD47
08:A562   8   8   STA $00CD
08:A565   8   8   LDA $7FCD4B       ; Reload the saved $00C1 from the allocation path.
08:A569   8   8   STA $00C1         ; Restore the full original control byte.
08:A56C   8   8   LDA $7FCD49
08:A570   8   8   STA $00C2
08:A573   8   8   LDA $7FCD42
08:A577   8   8   STA $1FA8
08:A57A   8   8   STA $212E         ; Restore the primary control register.
08:A57D   8   8   LDA $7FCD48
08:A581   8   8   STA $1FAB
08:A584   8   8   STA $212B         ; Restore the final register.
08:A587   8   8   RTL
```

### 00:8139

Start a registered task

```asm
; Source    M   X   Instruction       Interpretation
00:8139   8   8   STX $A0           ; Store selected slot offset.
00:813B   8   8   LDA #$03
00:813D   8   8   STA $30,X         ; Mark state three.
00:813F   8   8   LDA $37,X
00:8141   8   8   XBA
00:8142   8   8   LDA $36,X
00:8144   8   8   TCS               ; Use the initialized stack.
00:8145   8   8   JMP ($0032,X)     ; Same-bank indexed jump through $0032 plus offset, hence $0062 for this task.
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `docs/parity/native-code/x2/x2-additional-checkpoints-00.md`
- `docs/parity/native-code/x2/x2-additional-checkpoints-05.md`
- `docs/parity/native-code/x2/x2-additional-checkpoints-12.md`
- `docs/parity/native-code/x2/x2-boot-scheduler.md`
- `docs/bosses/X2.md`
- `MegaEDXCore/Research/mmx2-usa-runtime.json`
- `XSharp/Engine/Entities/HUD/X2CapsuleDialogueHUD.cs`
- `XSharp/Engine/Players/X3CapsuleDialogueWindowControl.cs`
- `XSharp/Engine/Players/X2ArmorCapsuleHologramControl.cs`
- `XSharp/Engine/Entities/Objects/ArmorCapsule.X2.cs`
- `XSharp.Tests/X2CapsuleHologramTests.cs`

## Open questions

- With an exhausted pool, the routine still clears bit 0 and returns A=1. If no other window is busy, a later bit-7 poll may advance without a new window. If only one slot is free, the paired wrapper can create the dialogue but miss its watcher. No failure or contention was induced.
- The ordinary X2 capsule HUD instantiates X3CapsuleDialogueWindowControl. Its target extents and first unchanged opening visit match this arithmetic. The HUD passes TextRunning only and rejects duplicate HUDs. No matching slot pressure, $1F38 timing or alternate stage route follows from this ordinary subset. HunterBaseStudio mmx2-usa-runtime.json also labels $1F38, without proving equivalent dialogue execution.
- On the ordinary closing path, sustained $1F38 busy across all 40 one-axis attempts would exhaust the width. The next zero-change case would keep bypassing the gate unless another writer intervened. This conditional edge follows from the arithmetic, not observed gameplay.
- The task handoff, selector and window lifetime are covered. Text payloads, resource content, task completion timing and rendering are outside scope. No emulator, live gameplay or managed tests were run.
