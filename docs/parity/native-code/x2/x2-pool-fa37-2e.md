# X2 — Projectile $2E, five selector paths and the type 3 $68 replacement

X2 USA SHA-1 637079014421563283CDED6AEAA0604597B2E33C. The $FA37 pool is populated dynamically. All seven direct JSL sites for $29:C5C9 in this image supply even selectors 00, 02, 04, 06 or 08. They belong to the $29:BA44 controller reached when type 3 $08 changes to $68 at variant four. The sole placed type 3 $08 is stage 05 row 47, parameter zero at (3704,392). No type 3 $68 row was found. The ordinary $08 controller bypasses these calls. A separate literal $2E at $03:E7F9 follows $00:DA97 and belongs to a different pool. The first three projectile selectors share a weapon scan and horizontal motion. Selector 06 launches upward in pairs. Selector 08 replaces the spawn position, synchronizes with scene bytes and later attempts type 1 $3F children.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Parent type 3 slot | +$0A | 1 | At variant four the placed $08 rewrites this byte to $68 before any projectile exists. Index this ID in $FB8E, not $FA37. | `29:8005`, `29:8009`, `80:D221`, `80:D225` |
| Parent type 3 slot | +$0B | 1 | Retained placement parameter, zero in the known stage 05 row. Bit 7 is masked by the replacement. | `29:BA44`, `29:BA46`, `29:BA49` |
| Parent type 3 slot | +$03 | 1 | Nested step within a family chosen by parent +$01 and +$02. Marker-gated requests still advance on allocation failure. | `29:BB78`, `29:BB9D`, `29:BE28`, `29:BE6B`, `29:BE7D`, `29:BFA8`, `29:C249` |
| Parent type 3 slot | +$33 | 1 | Selector 06 pair timer starts at one and reloads four. Attempt pairs on visits 1, 5 and 9, then exit on visit 13 under uninterrupted scheduling. | `29:BFF2`, `29:C038`, `29:C046`, `29:C08F` |
| Parent type 3 slot | +$36 | 1 | Increment before testing for four. The first three indexes supply offsets of 16, 32 and 48 in each direction. | `29:BFF4`, `29:C03C`, `29:C040`, `29:C04F`, `29:C058` |
| Low WRAM | $0000 | 1 | Temporary selector passed to either constructor. The projectile copies it into +$0B and dispatches the low nibble. The auxiliary child uses the full byte. | `29:C5DA`, `29:C5DD`, `2A:E717`, `2A:E719`, `2A:E9F1`, `02:E947` |
| Low WRAM | $0002 | 2 | Signed X offset. Negated in place on success with child +$11 bit 6 set. The pair caller relies on this mutation. | `29:C5EE`, `29:C5F7`, `29:C5FC`, `29:C058`, `29:C070`, `29:C077` |
| Low WRAM | $0004 | 2 | Signed Y displacement added to the parent integer coordinate. Selector 08 replaces its resulting position. | `29:BE5B`, `29:C05E`, `29:C605`, `29:C608`, `2A:E8F3` |
| Low WRAM | $0006 | 1 | Supplied attribute copied before the constructor tests orientation. The paired caller forces bit 6 for the first and clears it for the second. | `29:C067`, `29:C080`, `29:C5E3`, `29:C5E6`, `2A:EA00` |
| Low WRAM | $1FAE | 1 | Exact comparison with four controls the in-place replacement. Distinct from a checkpoint index. | `29:8000`, `29:8003`, `29:8005` |
| Low WRAM | $1F26 | 1 | Nonzero switches remaining projectile processing to the restricted walk. Checked again after every record. | `80:D169`, `80:D16C`, `80:D197`, `80:D19A` |
| Projectile D=$1318+$40*i, i=0..7 | +$00 | 1 | Zero skips the slot. Allocation tests the two-byte header then writes one to the low byte. The restricted pass requires bit 7 for a full update. | `00:DB21`, `29:C5D2`, `80:D162`, `80:D184`, `80:D188`, `00:DB69` |
| Projectile D=$1318+$40*i, i=0..7 | +$01 | 1 | State offset zero initializes and selects two. Every initial path runs its active update before returning. | `2A:E72C`, `2A:E737`, `2A:E7B6`, `2A:E80C`, `2A:E864`, `2A:E8CD` |
| Projectile D=$1318+$40*i, i=0..7 | +$02 | 1 | Nested selector 08 phase, cleared by the constructor. The five word entries are indexed directly by 00, 02, 04, 06 and 08. | `29:C5E0`, `2A:E937`, `2A:E939`, `2A:E96A`, `2A:E96F`, `2A:E9A1`, `2A:E9AB`, `2A:E9D5` |
| Projectile D=$1318+$40*i, i=0..7 | +$05 | 2 | Integer X from parent X plus the scratch offset. Selector 08 overwrites it with $0EC8. The fractional byte at +$04 is not set by these stores. | `29:C5FF`, `80:D1AC`, `2A:E8EE`, `00:D816` |
| Projectile D=$1318+$40*i, i=0..7 | +$08 | 2 | Integer Y from the paired word offset. Selector 08 writes $00E0 initially and after each reset. Its fractional byte at +$07 is preserved. | `29:C608`, `80:D1B0`, `2A:E8F3`, `2A:E97F`, `00:D825` |
| Projectile D=$1318+$40*i, i=0..7 | +$0A | 1 | Projectile ID $2E doubled only by the $FA37 dispatcher. The same numeric ID from the type 1 allocator is unrelated. | `29:C5D7`, `80:D1BA`, `80:D1BC`, `80:D1BE` |
| Projectile D=$1318+$40*i, i=0..7 | +$0B | 1 | Low nibble is a byte offset into the five-word bank $2A table, independent of stage placement and routine bytes. | `29:C5DD`, `2A:E717`, `2A:E719`, `2A:E71C` |
| Projectile D=$1318+$40*i, i=0..7 | +$11 | 1 | Bit 6 affects spawn reversal and horizontal direction. Horizontal initialization adds four to the byte before the word BIT at +$10. | `29:C5E6`, `29:C5EB`, `2A:E744`, `2A:E762`, `2A:E7E1`, `2A:E839` |
| Projectile D=$1318+$40*i, i=0..7 | +$1A | 2 | Signed horizontal velocity in 1/256 units. Magnitudes $0580, $0600 and $0680. Selector 08 initially uses the field as the next downward velocity source. | `2A:E769`, `2A:E7E8`, `2A:E840`, `2A:E88D`, `2A:E8FA`, `2A:E987` |
| Projectile D=$1318+$40*i, i=0..7 | +$1C | 2 | Signed upward velocity. Zero for horizontal shots. Selector 06 subtracts acceleration before movement. Selector 08 starts negative and later accelerates upward. | `2A:E76B`, `2A:E892`, `2A:E8A4`, `2A:E8F8`, `2A:E989`, `2A:E9C5`, `2A:EA09` |
| Projectile D=$1318+$40*i, i=0..7 | +$1E | 1 | Unsigned acceleration $40 on selector 06 and the final selector 08 phase. The movement call selects the sign. | `2A:E898`, `2A:E8A4`, `2A:E9D1`, `2A:EA09` |
| Projectile D=$1318+$40*i, i=0..7 | +$20 | 2 | Collision address in the caller data bank. Selector order supplies $E213, $E218, $E21D, $E222 and $E227. The stored words carry no explicit bank. | `2A:E75D`, `2A:E7DC`, `2A:E834`, `2A:E88B`, `2A:E8FF` |
| Projectile D=$1318+$40*i, i=0..7 | +$26 | 1 | Contact damage initialized to two, four, three or two for the first four selectors. The scene path skips this write. | `2A:E750`, `2A:E7CF`, `2A:E825`, `2A:E87C` |
| Projectile D=$1318+$40*i, i=0..7 | +$27 | 1 | Receiver value. Horizontal selectors start at six, nine and eleven. A nonzero scan response followed by a masked value below two releases early. | `2A:E754`, `2A:E7D3`, `2A:E829`, `2A:E789`, `2A:E78B`, `2A:E78F` |
| Projectile D=$1318+$40*i, i=0..7 | +$28 | 1 | Wrapper writes three each visit and zero on return. Selector 04 also clears it early during initialization. | `2A:E715`, `2A:E71F`, `2A:E82B`, `2A:E882` |
| Projectile D=$1318+$40*i, i=0..7 | +$37 | 1 | Signed reset countdown in selector 08, decremented only for qualifying terrain reports. Seven resets precede the phase change. | `2A:E8E5`, `2A:E964`, `2A:E966` |
| Projectile D=$1318+$40*i, i=0..7 | +$38 | 1 | Reloaded to ten before phase two. The decrement to nine permits immediate reset. Reused as an auxiliary cadence timer after the phase six launch. | `2A:E973`, `2A:E976`, `2A:E978`, `2A:E9D7`, `2A:E9E7`, `2A:E9ED`, `2A:EA07` |
| Projectile D=$1318+$40*i, i=0..7 | +$39 | 2 | Copy of integer Y before the final launch. No later local read found. | `2A:E9C9`, `2A:E9CB` |
| Projectile D=$1318+$40*i, i=0..7 | +$3B | 1 | Signed DEC/BPL gate. Initial ten delays action for ten visits. Movement and allocation proceed only while the decremented byte is negative. | `2A:E9DB`, `2A:E9E3`, `2A:E9E5` |
| Projectile D=$1318+$40*i, i=0..7 | +$3D | 1 | Last observed $1F50 value. A changed value selects a script before $1F51 independently inhibits or permits advance. | `2A:E8E7`, `2A:EA1B`, `2A:EA34`, `2A:EA3D` |
| Low WRAM | $1F3F | 1 | Zero holds phase four. Negative holds phase six. Waiting invokes the script synchronization helper. | `2A:E9A4`, `2A:E9A7`, `2A:E9AE`, `2A:E9B1` |
| Low WRAM | $1F57 | 1 | Nonzero in the phase six decision is consumed and routes the controller back to phase four. | `29:BB3F`, `2A:E9B3`, `2A:E9B8`, `2A:E9BD` |
| Low WRAM | $00CB | 3 | Three bytes seeded to fifteen. Each reset subtracts two independently from every byte. | `2A:E923`, `2A:E926`, `2A:E929`, `2A:E98D`, `2A:E993`, `2A:E999` |
| Auxiliary type 1 slot | +$1E | 1 | Selector eight in the separate $3F record seeds six, decrements immediately and releases on the seventh admitted visit. | `02:EAB6`, `02:EAB8`, `02:EABA`, `02:EACB` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:D167` | `AA D1` | `80` | `80:D1AA` | `80:D166` | Regular pass with saved coordinates. |
| `80:D18B` | `B4 D1` | `80` | `80:D1B4` | `80:D18A` | Restricted pass without the snapshot. |
| `80:FA93` | `7E FB` | `80` | `80:FB7E` | `80:D1BE` | ID $2E selects this bank $80 word. Bank $00 maps the same ROM here. |
| `80:FB7F` | `13 E7 2A` | encoded | `2A:E713` | `80:FB7E` | Long-call operand of the projectile veneer. |
| `2A:E722` | `2C E7` | `2A` | `2A:E72C` | `2A:E71C` | Parameter 00 selects this routine table in bank $2A. |
| `2A:E731` | `35 E7` | `2A` | `2A:E735` | `2A:E72E` | Selector 00 initialization. |
| `2A:E733` | `7F E7` | `2A` | `2A:E77F` | `2A:E72E` | Selector 00 active update. |
| `2A:E724` | `AB E7` | `2A` | `2A:E7AB` | `2A:E71C` | Parameter 02 selects this routine table in bank $2A. |
| `2A:E7B0` | `B4 E7` | `2A` | `2A:E7B4` | `2A:E7AD` | Selector 02 initialization. |
| `2A:E7B2` | `7F E7` | `2A` | `2A:E77F` | `2A:E7AD` | Selector 02 active update. |
| `2A:E726` | `01 E8` | `2A` | `2A:E801` | `2A:E71C` | Parameter 04 selects this routine table in bank $2A. |
| `2A:E806` | `0A E8` | `2A` | `2A:E80A` | `2A:E803` | Selector 04 initialization. |
| `2A:E808` | `7F E7` | `2A` | `2A:E77F` | `2A:E803` | Selector 04 active update. |
| `2A:E728` | `59 E8` | `2A` | `2A:E859` | `2A:E71C` | Parameter 06 selects this routine table in bank $2A. |
| `2A:E85E` | `62 E8` | `2A` | `2A:E862` | `2A:E85B` | Selector 06 initialization. |
| `2A:E860` | `A4 E8` | `2A` | `2A:E8A4` | `2A:E85B` | Selector 06 active update. |
| `2A:E72A` | `C2 E8` | `2A` | `2A:E8C2` | `2A:E71C` | Parameter 08 selects this routine table in bank $2A. |
| `2A:E8C7` | `CB E8` | `2A` | `2A:E8CB` | `2A:E8C4` | Selector 08 initialization. |
| `2A:E8C9` | `37 E9` | `2A` | `2A:E937` | `2A:E8C4` | Selector 08 active update. |
| `2A:E941` | `4B E9` | `2A` | `2A:E94B` | `2A:E939` | Selector 08 phase 00 in the same program bank. |
| `2A:E943` | `76 E9` | `2A` | `2A:E976` | `2A:E939` | Selector 08 phase 02 in the same program bank. |
| `2A:E945` | `A4 E9` | `2A` | `2A:E9A4` | `2A:E939` | Selector 08 phase 04 in the same program bank. |
| `2A:E947` | `AE E9` | `2A` | `2A:E9AE` | `2A:E939` | Selector 08 phase 06 in the same program bank. |
| `2A:E949` | `E3 E9` | `2A` | `2A:E9E3` | `2A:E939` | Selector 08 phase 08 in the same program bank. |
| `80:FB9E` | `8A FC` | `80` | `80:FC8A` | `80:D225` | Type 3 parent directory word. |
| `80:FC5E` | `59 FE` | `80` | `80:FE59` | `80:D225` | Type 3 parent directory word. |
| `29:BA4D` | `4F BA` | `29` | `29:BA4F` | `29:BA49` | Parent routine selected by a bank $29 byte offset. |
| `29:BA54` | `5E BA` | `29` | `29:BA5E` | `29:BA51` | Parent routine selected by a bank $29 byte offset. |
| `29:BA56` | `E6 BC` | `29` | `29:BCE6` | `29:BA51` | Parent routine selected by a bank $29 byte offset. |
| `29:BA5A` | `CF C0` | `29` | `29:C0CF` | `29:BA51` | Parent routine selected by a bank $29 byte offset. |
| `29:BA69` | `21 BB` | `29` | `29:BB21` | `29:BA60` | Parent routine selected by a bank $29 byte offset. |
| `29:BA6B` | `73 BB` | `29` | `29:BB73` | `29:BA60` | Parent routine selected by a bank $29 byte offset. |
| `29:BB82` | `92 BB` | `29` | `29:BB92` | `29:BB7A` | Parent routine selected by a bank $29 byte offset. |
| `29:BD81` | `28 BE` | `29` | `29:BE28` | `29:BCF0` | Parent routine selected by a bank $29 byte offset. |
| `29:BD83` | `7D BE` | `29` | `29:BE7D` | `29:BCF0` | Parent routine selected by a bank $29 byte offset. |
| `29:BD87` | `A8 BF` | `29` | `29:BFA8` | `29:BCF0` | Parent routine selected by a bank $29 byte offset. |
| `29:BE2F` | `49 BE` | `29` | `29:BE49` | `29:BE2A` | Parent routine selected by a bank $29 byte offset. |
| `29:BE84` | `A2 BE` | `29` | `29:BEA2` | `29:BE7F` | Parent routine selected by a bank $29 byte offset. |
| `29:BE86` | `B1 BE` | `29` | `29:BEB1` | `29:BE7F` | Parent routine selected by a bank $29 byte offset. |
| `29:BE88` | `C0 BE` | `29` | `29:BEC0` | `29:BE7F` | Parent routine selected by a bank $29 byte offset. |
| `29:BFB3` | `EC BF` | `29` | `29:BFEC` | `29:BFAA` | Parent routine selected by a bank $29 byte offset. |
| `29:BFB5` | `38 C0` | `29` | `29:C038` | `29:BFAA` | Parent routine selected by a bank $29 byte offset. |
| `29:C0EA` | `49 C2` | `29` | `29:C249` | `29:C0D6` | Parent routine selected by a bank $29 byte offset. |
| `29:C250` | `6B C2` | `29` | `29:C26B` | `29:C24B` | Parent routine selected by a bank $29 byte offset. |
| `29:C252` | `7A C2` | `29` | `29:C27A` | `29:C24B` | Parent routine selected by a bank $29 byte offset. |
| `29:C254` | `89 C2` | `29` | `29:C289` | `29:C24B` | Parent routine selected by a bank $29 byte offset. |
| `80:FC8B` | `00 80 29` | encoded | `29:8000` | `80:FC8A` | Type 3 $08 variant test. |
| `80:FE5A` | `44 BA 29` | encoded | `29:BA44` | `80:FE59` | Replacement type 3 $68. |
| `29:C5CD` | `1C DB 00` | encoded | `00:DB1C` | `29:C5CC` | Physical projectile search. |
| `29:C611` | `97 DA 00` | encoded | `00:DA97` | `29:C610` | Physical type 1 search. |
| `2A:EA04` | `0D C6 29` | encoded | `29:C60D` | `2A:EA03` | Separate type 1 $3F request. |
| `2A:E79E` | `67 DB 00` | encoded | `00:DB67` | `2A:E79D` | Horizontal release. |
| `2A:E8B5` | `67 DB 00` | encoded | `00:DB67` | `2A:E8B4` | Vertical release. |
| `2A:EA14` | `67 DB 00` | encoded | `00:DB67` | `2A:EA13` | Scene release. |
| `29:BB98` | `C9 C5 29` | encoded | `29:C5C9` | `29:BB97` | Selector 08 projectile request. |
| `29:BE66` | `C9 C5 29` | encoded | `29:C5C9` | `29:BE65` | Selector 00 projectile request. |
| `29:C06B` | `C9 C5 29` | encoded | `29:C5C9` | `29:C06A` | Selector 06 first projectile request. |
| `29:C084` | `C9 C5 29` | encoded | `29:C5C9` | `29:C083` | Selector 06 second projectile request. |
| `29:C68F` | `C9 C5 29` | encoded | `29:C5C9` | `29:C68E` | Selector 02 far projectile request. |
| `29:C6B2` | `C9 C5 29` | encoded | `29:C5C9` | `29:C6B1` | Selector 02 near projectile request. |
| `29:C6D2` | `C9 C5 29` | encoded | `29:C5C9` | `29:C6D1` | Selector 04 projectile request. |
| `29:BEA7` | `73 C6` | `29` | `29:C673` | `29:BEA6` | Marker-gated bank $29 request. |
| `29:BEB6` | `93 C6` | `29` | `29:C693` | `29:BEB5` | Marker-gated bank $29 request. |
| `29:BEC5` | `B6 C6` | `29` | `29:C6B6` | `29:BEC4` | Marker-gated bank $29 request. |
| `29:C270` | `73 C6` | `29` | `29:C673` | `29:C26F` | Marker-gated bank $29 request. |
| `29:C27F` | `93 C6` | `29` | `29:C693` | `29:C27E` | Marker-gated bank $29 request. |
| `29:C28E` | `B6 C6` | `29` | `29:C6B6` | `29:C28D` | Marker-gated bank $29 request. |
| `03:E7E8` | `97 DA 00` | encoded | `00:DA97` | `03:E7E7` | The matching immediate uses a different allocator. |
| `80:F6D1` | `12 F8` | `80` | `80:F812` | `80:D01C` | Auxiliary $3F uses offset $7E on either type 1 pass. |
| `80:F813` | `47 E9 02` | encoded | `02:E947` | `80:F812` | Type 1 child entry. |
| `02:E954` | `85 EA` | `02` | `02:EA85` | `02:E949` | Auxiliary parameter eight. |
| `02:EA8A` | `8E EA` | `02` | `02:EA8E` | `02:EA87` | Initial auxiliary visit. |
| `02:EA8C` | `B8 EA` | `02` | `02:EAB8` | `02:EA87` | Auxiliary countdown. |
| `02:EACC` | `5C DB 00` | encoded | `00:DB5C` | `02:EACB` | Release a type 1 record. |
| `2A:E780` | `AF D9 00` | encoded | `00:D9AF` | `2A:E77F` | Integrate without acceleration. |
| `2A:E784` | `9A D7 08` | encoded | `08:D79A` | `2A:E783` | Weapon interaction. |
| `2A:E792` | `52 D7 08` | encoded | `08:D752` | `2A:E791` | Player or vehicle contact. |
| `2A:E798` | `13 D8 00` | encoded | `00:D813` | `2A:E797` | Horizontal retention. |
| `2A:E8A5` | `8D D9 00` | encoded | `00:D98D` | `2A:E8A4` | Subtract acceleration first. |
| `2A:E8A9` | `52 D7 08` | encoded | `08:D752` | `2A:E8A8` | Vertical contact. |
| `2A:E8AF` | `13 D8 00` | encoded | `00:D813` | `2A:E8AE` | Vertical retention. |
| `2A:E94C` | `02 DA 00` | encoded | `00:DA02` | `2A:E94B` | Y-only movement. |
| `2A:E95B` | `5E CD 08` | encoded | `08:CD5E` | `2A:E95A` | Refresh terrain contacts. |
| `2A:EA0A` | `A0 D9 00` | encoded | `00:D9A0` | `2A:EA09` | Add acceleration before motion. |
| `2A:EA0E` | `13 D8 00` | encoded | `00:D813` | `2A:EA0D` | Final retention. |
| `2A:E93D` | `59 D8 00` | encoded | `00:D859` | `2A:E93C` | Presentation after each nested return. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:D813

Wide camera window.

```asm
; Source    M   X   Instruction       Interpretation
00:D813   8   8   REP #$20
00:D815  16   8   SEC
00:D816  16   8   LDA $05
00:D818  16   8   SBC $1E5D
00:D81B  16   8   CLC
00:D81C  16   8   ADC #$0040
00:D81F  16   8   CMP #$0180
00:D822  16   8   BCS $00:D831      ; Carry set if unsigned X minus camera X plus 64 is at least 384.
00:D824  16   8   SEC
00:D825  16   8   LDA $08
00:D827  16   8   SBC $1E60
00:D82A  16   8   CLC
00:D82B  16   8   ADC #$0040
00:D82E  16   8   CMP #$0160        ; Otherwise compare unsigned Y minus camera Y plus 64 against 352.
00:D831  16   8   SEP #$20          ; Restore M8 while preserving the comparison carry.
00:D833   8   8   RTL
```

### 00:DA97

Physical type 1 search.

```asm
; Source    M   X   Instruction       Interpretation
00:DA97   8   8   REP #$30          ; Force both widths wide.
00:DA99  16  16   LDX #$1818
00:DA9C  16  16   LDA $0000,X
00:DA9F  16  16   BEQ $00:DAFF      ; A clear header joins the common success return.
00:DAA1  16  16   TXA
00:DAA2  16  16   CLC
00:DAA3  16  16   ADC #$0020
00:DAA6  16  16   TAX
00:DAA7  16  16   CPX #$1D18
00:DAAA  16  16   BCC $00:DA9C      ; Search forty $20-byte records below $1D18.
00:DAAC  16  16   SEP #$20
00:DAAE   8  16   LDA #$01          ; Failure returns one at M8/X16.
00:DAB0   8  16   RTL
```

### 00:DAFF

Free slot return.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Set Z and M. X remains wide and addresses the available record.
00:DB01   8  16   RTL
```

### 00:DB1C

Physical projectile search.

```asm
; Source    M   X   Instruction       Interpretation
00:DB1C   8   8   REP #$30          ; Set M16/X16 before testing the two-byte header.
00:DB1E  16  16   LDX #$1318
00:DB21  16  16   LDA $0000,X
00:DB24  16  16   BEQ $00:DAFF      ; Only a completely clear header succeeds.
00:DB26  16  16   TXA
00:DB27  16  16   CLC
00:DB28  16  16   ADC #$0040
00:DB2B  16  16   TAX
00:DB2C  16  16   CPX #$1518
00:DB2F  16  16   BCC $00:DB21      ; Walk eight $40-byte slots up to $14D8 inclusive.
00:DB31  16  16   SEP #$20
00:DB33   8  16   LDA #$01          ; On failure return one and Z clear at M8/X16.
00:DB35   8  16   RTL
```

### 00:DB5C

Common type 1 release.

```asm
; Source    M   X   Instruction       Interpretation
00:DB5C   8   8   REP #$20
00:DB5E  16   8   STZ $00           ; Clear the header, +$02 and +$0E words.
00:DB60  16   8   STZ $02
00:DB62  16   8   STZ $0E
00:DB64  16   8   SEP #$20          ; Return with M8 and unchanged X8.
00:DB66   8   8   RTL
```

### 00:DB67

Partial projectile release.

```asm
; Source    M   X   Instruction       Interpretation
00:DB67   8   8   REP #$20
00:DB69  16   8   STZ $00           ; Clear the status and routine together.
00:DB6B  16   8   STZ $02           ; Clear the next two state bytes.
00:DB6D  16   8   STZ $0E           ; Clear the presentation word and then the +$2C word.
00:DB6F  16   8   STZ $2C
00:DB71  16   8   SEP #$20          ; Return to byte A. X remains eight on these calls.
00:DB73   8   8   RTL
```

### 02:E947

Auxiliary parameter dispatch.

```asm
; Source    M   X   Instruction       Interpretation
02:E947   8   8   LDX $0B
02:E949   8   8   JMP ($E94C,X)     ; Use the unscaled parameter byte. Selector eight maps to $EA85.
```

### 02:EA85

Auxiliary state dispatch.

```asm
; Source    M   X   Instruction       Interpretation
02:EA85   8   8   LDX $01
02:EA87   8   8   JMP ($EA8A,X)     ; Choose by routine byte.
```

### 02:EA8E

Initialize and immediately decrement the auxiliary countdown.

```asm
; Source    M   X   Instruction       Interpretation
02:EA8E   8   8   LDA #$02
02:EA90   8   8   STA $01           ; Schedule routine two.
02:EA92   8   8   LDA $7F829B
02:EA96   8   8   STA $18
02:EA98   8   8   LDA $11
02:EA9A   8   8   AND #$C0
02:EA9C   8   8   ORA $7F839B
02:EAA0   8   8   STA $11           ; Combine the supplied upper bits with $7F:839B.
02:EAA2   8   8   LDA #$9B
02:EAA4   8   8   STA $10
02:EAA6   8   8   LDA #$02
02:EAA8   8   8   STA $12           ; Start presentation offset at two.
02:EAAA   8   8   LDA #$94
02:EAAC   8   8   STA $16
02:EAAE   8   8   LDA #$00
02:EAB0   8   8   JSL $08C690       ; Initialize group $94, script zero.
02:EAB4   8   8   LDA #$06
02:EAB6   8   8   STA $1E           ; Seed six before the first decrement.
02:EAB8   8   8   DEC $1E
02:EABA   8   8   BMI $02:EACB      ; The seventh visit underflows to $FF and releases.
02:EABC   8   8   LDA $1E
02:EABE   8   8   AND #$01
02:EAC0   8   8   BEQ $02:EAC7      ; Even results four, two and zero take the presentation path.
02:EAC2   8   8   INC $12           ; Odd results advance +$12 twice, then return.
02:EAC4   8   8   INC $12
02:EAC6   8   8   RTL
```

### 02:EAC7

Auxiliary presentation.

```asm
; Source    M   X   Instruction       Interpretation
02:EAC7   8   8   JML $00D859       ; Tail call to the narrow camera and presentation service.
```

### 02:EACB

Auxiliary release.

```asm
; Source    M   X   Instruction       Interpretation
02:EACB   8   8   JML $00DB5C       ; Use the shorter type 1 cleanup.
```

### 03:E7E7

Exclude the unrelated $2E writer.

```asm
; Source    M   X   Instruction       Interpretation
03:E7E7   8   8   JSL $00DA97       ; This call forces both widths wide inside the allocator, then returns M8/X16 with a type 1 pointer on success.
```

### 03:E7EB

Check this separate result.

```asm
; Source    M   X   Instruction       Interpretation
03:E7EB   8  16   BEQ $03:E7F6      ; Z set reaches the unrelated ID store.
03:E7ED   8  16   STZ $1C           ; Otherwise clear the local motion word and adjust the local counter twice.
03:E7EF   8  16   STZ $1D
03:E7F1   8  16   DEC $1A
03:E7F3   8  16   DEC $1A
03:E7F5   8  16   RTS
```

### 03:E7F6

Separate successful type 1 request.

```asm
; Source    M   X   Instruction       Interpretation
03:E7F6   8  16   INC $0000,X       ; Reached from $03:E7E7 via $00:DA97 and the success branch at $03:E7EB.
03:E7F9   8  16   LDA #$2E
03:E7FB   8  16   STA $000A,X       ; The same literal $2E is written to a $20-byte record. This site is excluded from the projectile producers.
03:E7FE   8  16   LDA $1A
03:E800   8  16   LSR A
03:E801   8  16   STA $000B,X
03:E804   8  16   STZ $0001,X
```

### 29:8000

In-place replacement only on variant four.

```asm
; Source    M   X   Instruction       Interpretation
29:8000   8   8   LDA $1FAE
29:8003   8   8   CMP #$04
29:8005   8   8   BNE $29:800C      ; Any other $1FAE enters the original Chop Register code.
29:8007   8   8   LDA #$68
29:8009   8   8   STA $0A           ; Change the same slot to type 3 $68. Preserve the parameter and return without calling the new handler yet.
29:800B   8   8   RTL
```

### 29:BA44

Read the retained parent parameter.

```asm
; Source    M   X   Instruction       Interpretation
29:BA44   8   8   LDA $0B
29:BA46   8   8   AND #$7F          ; The observed type 3 $08 placement supplies zero. Strip only bit 7.
29:BA48   8   8   TAX
29:BA49   8   8   JSR ($BA4D,X)     ; Call the masked byte offset in bank $29.
29:BA4C   8   8   RTL
```

### 29:BA4F

Parent main states.

```asm
; Source    M   X   Instruction       Interpretation
29:BA4F   8   8   LDX $01
29:BA51   8   8   JMP ($BA54,X)     ; Index by parent +$01, distinct from the child state.
```

### 29:BA5E

Opening state selector.

```asm
; Source    M   X   Instruction       Interpretation
29:BA5E   8   8   LDX $02
29:BA60   8   8   JMP ($BA63,X)     ; Use parent +$02 as a byte offset.
```

### 29:BB21

Opening offset 06 falls through to offset 08.

```asm
; Source    M   X   Instruction       Interpretation
29:BB21   8   8   JSL $00DA22       ; Initialize common fields. $00:DA22 returns at M8/X8.
29:BB25   8   8   STZ $01           ; Keep main state zero. Set +$02 to eight and +$03 to zero.
29:BB27   8   8   LDA #$08
29:BB29   8   8   STA $02
29:BB2B   8   8   STZ $03
29:BB2D   8   8   LDA $11
29:BB2F   8   8   AND #$0E
29:BB31   8   8   STA $34
29:BB33   8   8   LDA #$03
29:BB35   8   8   STA $26
29:BB37   8   8   STZ $27
29:BB39   8   8   STZ $35
29:BB3B   8   8   LDA #$02
29:BB3D   8   8   STA $12
29:BB3F   8   8   STZ $1F57         ; Clear the same scene byte the selector 08 projectile later consumes.
29:BB42   8   8   STZ $3D
29:BB44   8   8   STZ $3E
29:BB46   8   8   STZ $3B
29:BB48   8   8   LDA #$00
29:BB4A   8   8   STA $7FCD90
29:BB4E   8   8   STA $7FCD91       ; Clear the secondary request latch.
29:BB52   8   8   REP #$21
29:BB54  16   8   LDA #$0EB0
29:BB57  16   8   STA $05           ; Position the parent at ($0EB0,$00E0).
29:BB59  16   8   LDA #$00E0
29:BB5C  16   8   STA $08
29:BB5E  16   8   LDA #$DC7F
29:BB61  16   8   STA $20
29:BB63  16   8   SEP #$20
29:BB65   8   8   LDA #$40
29:BB67   8   8   TRB $11           ; Clear facing bit 6.
29:BB69   8   8   LDA #$00
29:BB6B   8   8   JSL $08C690       ; Initialize the parent script.
29:BB6F   8   8   LDA #$14
29:BB71   8   8   STA $33
29:BB73   8   8   LDA #$7F
29:BB75   8   8   STA $1F4F         ; Opening offset eight publishes $7F.
29:BB78   8   8   LDX $03
29:BB7A   8   8   JSR ($BB82,X)     ; Call the nested step using +$03.
29:BB7D   8   8   JSL $00D859       ; Check presentation after the step.
29:BB81   8   8   RTS
```

### 29:BB92

Request selector 08 once.

```asm
; Source    M   X   Instruction       Interpretation
29:BB92   8   8   LDA #$08
29:BB94   8   8   STA $0000         ; Only the selector byte is prepared here. The child replaces its own integer position and attributes.
29:BB97   8   8   JSL $29C5C9       ; Attempt one allocation.
29:BB9B   8   8   LDA #$02
29:BB9D   8   8   STA $03           ; Select the next step even on failure.
29:BB9F   8   8   LDA #$C8
29:BBA1   8   8   STA $33           ; Set the parent timer to 200.
29:BBA3   8   8   RTS
```

### 29:BCE6

Parent main state 02.

```asm
; Source    M   X   Instruction       Interpretation
29:BCE6   8   8   JSL $08E2E5       ; Run the shared parent service.
29:BCEA   8   8   LDA $34
29:BCEC   8   8   TSB $11
29:BCEE   8   8   LDX $02
29:BCF0   8   8   JSR ($BD7F,X)     ; Select a family using parent +$02.
```

### 29:BE28

Single request family.

```asm
; Source    M   X   Instruction       Interpretation
29:BE28   8   8   LDX $03
29:BE2A   8   8   JMP ($BE2D,X)     ; Select the substep by +$03.
```

### 29:BE33

Request selector 00 on a script marker.

```asm
; Source    M   X   Instruction       Interpretation
29:BE33   8   8   LDA #$02
29:BE35   8   8   STA $03           ; Install step two, then initialize the script.
29:BE37   8   8   LDA #$02
29:BE39   8   8   JSL $08C690
29:BE3D   8   8   JSL $08F625
29:BE41   8   8   BCS $29:BE49      ; If the orientation check returns carry clear, toggle +$11 bit 6.
29:BE43   8   8   LDA $11
29:BE45   8   8   EOR #$40
29:BE47   8   8   STA $11
29:BE49   8   8   BIT $0F
29:BE4B   8   8   BVC $29:BE6D      ; Wait for +$0F bit 6.
29:BE4D   8   8   STZ $0000         ; Store selector zero.
29:BE50   8   8   REP #$20
29:BE52  16   8   LDA #$FFE5
29:BE55  16   8   STA $0002         ; Store X offset -27 and Y offset -2.
29:BE58  16   8   LDA #$FFFE
29:BE5B  16   8   STA $0004
29:BE5E  16   8   SEP #$20
29:BE60   8   8   LDA $11
29:BE62   8   8   STA $0006         ; Pass the parent attribute byte.
29:BE65   8   8   JSL $29C5C9       ; Attempt allocation.
29:BE69   8   8   LDA #$04
29:BE6B   8   8   STA $03           ; Advance to step four regardless of availability.
29:BE6D   8   8   JSR $C7A7         ; Run the script advance wrapper.
29:BE70   8   8   RTS
```

### 29:BE7D

Three-request family.

```asm
; Source    M   X   Instruction       Interpretation
29:BE7D   8   8   LDX $03
29:BE7F   8   8   JMP ($BE82,X)     ; Use parent +$03 again.
```

### 29:BE8C

First marker for the three requests.

```asm
; Source    M   X   Instruction       Interpretation
29:BE8C   8   8   LDA #$02
29:BE8E   8   8   STA $03           ; Enter step two and select script three.
29:BE90   8   8   LDA #$03
29:BE92   8   8   JSL $08C690
29:BE96   8   8   JSL $08F625
29:BE9A   8   8   BCS $29:BEA2      ; Carry clear toggles facing.
29:BE9C   8   8   LDA $11
29:BE9E   8   8   EOR #$40
29:BEA0   8   8   STA $11
29:BEA2   8   8   BIT $0F
29:BEA4   8   8   BVC $29:BEAD      ; Wait for bit 6 of the script marker.
29:BEA6   8   8   JSR $C673         ; Call the far-offset selector 02 helper.
29:BEA9   8   8   LDA #$04
29:BEAB   8   8   STA $03           ; Advance to step four after the attempt.
29:BEAD   8   8   JSR $C7A7
29:BEB0   8   8   RTS
```

### 29:BEB1

Second marker.

```asm
; Source    M   X   Instruction       Interpretation
29:BEB1   8   8   BIT $0F
29:BEB3   8   8   BVC $29:BEBC      ; Wait for marker bit 6.
29:BEB5   8   8   JSR $C693         ; Attempt selector 02 with nearer offsets.
29:BEB8   8   8   LDA #$06
29:BEBA   8   8   STA $03           ; Move to step six.
29:BEBC   8   8   JSR $C7A7
29:BEBF   8   8   RTS
```

### 29:BEC0

Third marker.

```asm
; Source    M   X   Instruction       Interpretation
29:BEC0   8   8   BIT $0F
29:BEC2   8   8   BVC $29:BECB      ; Wait for marker bit 6.
29:BEC4   8   8   JSR $C6B6         ; Attempt selector 04.
29:BEC7   8   8   LDA #$08
29:BEC9   8   8   STA $03           ; Advance to step eight.
29:BECB   8   8   JSR $C7A7
29:BECE   8   8   RTS
```

### 29:BFA8

Paired launch family.

```asm
; Source    M   X   Instruction       Interpretation
29:BFA8   8   8   LDX $03
29:BFAA   8   8   JMP ($BFAD,X)     ; Index by parent +$03.
```

### 29:BFEC

Prepare the selector 06 pair cycle.

```asm
; Source    M   X   Instruction       Interpretation
29:BFEC   8   8   BIT $0F
29:BFEE   8   8   BVC $29:C034      ; Wait for marker bit 6.
29:BFF0   8   8   LDA #$01
29:BFF2   8   8   STA $33           ; Initialize the timer to one and the pair index to zero.
29:BFF4   8   8   STZ $36
29:BFF6   8   8   LDA #$3C
29:BFF8   8   8   LDX #$02
29:BFFA   8   8   LDY #$01
29:BFFC   8   8   JSL $08DFB2
29:C000   8   8   LDA #$08
29:C002   8   8   STA $03           ; Install step eight.
29:C004   8   8   LDA #$22
29:C006   8   8   JSL $00851E       ; Submit one control request before separate auxiliary effects.
```

### 29:C038

Request paired selector 06 records at mirrored offsets.

```asm
; Source    M   X   Instruction       Interpretation
29:C038   8   8   DEC $33
29:C03A   8   8   BNE $29:C091      ; Skip the pair until +$33 decrements to zero.
29:C03C   8   8   INC $36           ; Increment the pair index first.
29:C03E   8   8   LDA $36
29:C040   8   8   CMP #$04
29:C042   8   8   BEQ $29:C089      ; Four exits, so normal indexes are one through three.
29:C044   8   8   LDA #$04
29:C046   8   8   STA $33           ; Reload four after each pair.
29:C048   8   8   LDA #$06
29:C04A   8   8   STA $0000         ; Select six.
29:C04D   8   8   REP #$20
29:C04F  16   8   LDA $36
29:C051  16   8   AND #$00FF
29:C054  16   8   ASL A
29:C055  16   8   ASL A
29:C056  16   8   ASL A
29:C057  16   8   ASL A
29:C058  16   8   STA $0002         ; Store sixteen times the index as a word.
29:C05B  16   8   LDA #$0016
29:C05E  16   8   STA $0004         ; Set Y offset +22.
29:C061  16   8   SEP #$20
29:C063   8   8   LDA $11
29:C065   8   8   ORA #$40
29:C067   8   8   STA $0006         ; Force facing bit 6, so the first successful allocation negates the offset in scratch.
29:C06A   8   8   JSL $29C5C9       ; Attempt the first member.
29:C06E   8   8   REP #$20
29:C070  16   8   LDA $0002
29:C073  16   8   EOR #$FFFF
29:C076  16   8   INC A
29:C077  16   8   STA $0002         ; Negate scratch again. This yields the positive offset after a first success.
29:C07A  16   8   SEP #$20
29:C07C   8   8   LDA $11
29:C07E   8   8   AND #$BF
29:C080   8   8   STA $0006         ; Clear facing bit 6 for the second member.
29:C083   8   8   JSL $29C5C9       ; Attempt independently. One free record permits only the first.
29:C087   8   8   BRA $29:C091      ; Both calls finish before the animation step.
```

### 29:C089

End the pair cycle.

```asm
; Source    M   X   Instruction       Interpretation
29:C089   8   8   LDA #$0A
29:C08B   8   8   STA $03           ; Choose step ten and a 30-visit timer.
29:C08D   8   8   LDA #$1E
29:C08F   8   8   STA $33
29:C091   8   8   JSR $C7A7         ; Advance the script.
29:C094   8   8   RTS
```

### 29:C0CF

Parent main state 06.

```asm
; Source    M   X   Instruction       Interpretation
29:C0CF   8   8   LDA #$7F
29:C0D1   8   8   STA $1F4F         ; Publish the phase marker.
29:C0D4   8   8   LDX $02
29:C0D6   8   8   JSR ($C0DE,X)     ; Use +$02. Offset $0C reaches the second three-request family.
29:C0D9   8   8   JSL $00D859
29:C0DD   8   8   RTS
```

### 29:C249

Alternate three-request family.

```asm
; Source    M   X   Instruction       Interpretation
29:C249   8   8   LDX $03
29:C24B   8   8   JMP ($C24E,X)     ; Select by parent +$03.
```

### 29:C26B

Alternate first marker.

```asm
; Source    M   X   Instruction       Interpretation
29:C26B   8   8   BIT $0F
29:C26D   8   8   BVC $29:C276      ; Wait for marker bit 6.
29:C26F   8   8   JSR $C673         ; Use the same selector 02 far helper.
29:C272   8   8   LDA #$04
29:C274   8   8   STA $03           ; Select step four.
29:C276   8   8   JSR $C7A7
29:C279   8   8   RTS
```

### 29:C27A

Alternate second marker.

```asm
; Source    M   X   Instruction       Interpretation
29:C27A   8   8   BIT $0F
29:C27C   8   8   BVC $29:C285      ; Wait for marker bit 6.
29:C27E   8   8   JSR $C693         ; Use the same selector 02 near helper.
29:C281   8   8   LDA #$06
29:C283   8   8   STA $03           ; Select step six.
29:C285   8   8   JSR $C7A7
29:C288   8   8   RTS
```

### 29:C289

Alternate third marker.

```asm
; Source    M   X   Instruction       Interpretation
29:C289   8   8   BIT $0F
29:C28B   8   8   BVC $29:C29E      ; Wait for marker bit 6.
29:C28D   8   8   JSR $C6B6         ; Use selector 04.
29:C290   8   8   LDA #$08
29:C292   8   8   STA $03
29:C294   8   8   LDA #$3C
29:C296   8   8   STA $33           ; Load 60 and select the next family.
29:C298   8   8   LDA #$0E
29:C29A   8   8   STA $02
29:C29C   8   8   STZ $03           ; Reset the step after the attempted allocation.
29:C29E   8   8   JSR $C7A7
29:C2A1   8   8   RTS
```

### 29:C5C9

Allocate the hostile projectile.

```asm
; Source    M   X   Instruction       Interpretation
29:C5C9   8   8   PHP               ; Save caller P at M8/X8.
29:C5CA   8   8   SEP #$20
29:C5CC   8   8   JSL $00DB1C       ; Search $1318..$1517. Both results return M8/X16.
```

### 29:C5D0

Claim a free record.

```asm
; Source    M   X   Instruction       Interpretation
29:C5D0   8  16   BNE $29:C60B      ; Failure goes straight to PLP without writing a child.
29:C5D2   8  16   INC $0000,X       ; Increment status from zero to one.
29:C5D5   8  16   LDA #$2E
29:C5D7   8  16   STA $000A,X       ; Store the pool-local ID $2E.
```

### 29:C5DA

Shared creation tail, also reached by the type 1 helper.

```asm
; Source    M   X   Instruction       Interpretation
29:C5DA   8  16   LDA $0000
29:C5DD   8  16   STA $000B,X       ; Copy the parameter from low WRAM $0000.
29:C5E0   8  16   STZ $0002,X       ; Clear +$02. The free-slot word already guaranteed zero at +$01.
29:C5E3   8  16   LDA $0006
29:C5E6   8  16   STA $0011,X       ; Copy the supplied attribute.
29:C5E9   8  16   REP #$21          ; Set M16 and clear carry before BIT.
29:C5EB  16  16   BIT $0010,X
29:C5EE  16  16   BVC $29:C5FA      ; Bit 6 of the child attribute controls reversal.
29:C5F0  16  16   LDA $0002
29:C5F3  16  16   EOR #$FFFF
29:C5F6  16  16   INC A
29:C5F7  16  16   STA $0002         ; Negate the X offset in place. EOR and INC preserve the cleared carry.
29:C5FA  16  16   LDA $05
29:C5FC  16  16   ADC $0002
29:C5FF  16  16   STA $0005,X       ; Store parent X plus the signed word offset.
29:C602  16  16   LDA $08
29:C604  16  16   CLC
29:C605  16  16   ADC $0004
29:C608  16  16   STA $0008,X       ; Store parent Y plus the independent offset. No parent pointer is installed.
29:C60B  16  16   PLP               ; Restore caller flags and widths. The allocation result in Z is no longer available.
```

### 29:C60C

Common long return after PLP.

```asm
; Source    M   X   Instruction       Interpretation
29:C60C   8   8   RTL               ; All seven projectile sites and the auxiliary site examined here enter at M8/X8.
```

### 29:C60D

Alternate type 1 allocation.

```asm
; Source    M   X   Instruction       Interpretation
29:C60D   8   8   PHP               ; The second entry saves P separately.
29:C60E   8   8   SEP #$20
29:C610   8   8   JSL $00DA97       ; Search $20-byte type 1 records instead. Return M8/X16.
```

### 29:C614

Create type 1 $3F on success.

```asm
; Source    M   X   Instruction       Interpretation
29:C614   8  16   BNE $29:C60B      ; A full pool joins the same status restore.
29:C616   8  16   DEC $0000,X       ; Set negative status by decrementing zero.
29:C619   8  16   LDA #$3F
29:C61B   8  16   STA $000A,X       ; Write $3F as the type 1 ID.
29:C61E   8  16   BRA $29:C5DA      ; Reuse the parameter and coordinate tail.
```

### 29:C673

Selector 02 request helper.

```asm
; Source    M   X   Instruction       Interpretation
29:C673   8   8   LDA #$02
29:C675   8   8   STA $0000         ; Write selector 02 and offsets (-41,0).
29:C678   8   8   REP #$20
29:C67A  16   8   LDA #$FFD7
29:C67D  16   8   STA $0002
29:C680  16   8   STZ $0004
29:C683  16   8   SEP #$20
29:C685   8   8   LDA $11
29:C687   8   8   AND #$40
29:C689   8   8   ORA #$2B
29:C68B   8   8   STA $0006
29:C68E   8   8   JSL $29C5C9       ; Pass ($11 & $40) | $2B to the common allocator. No retry.
29:C692   8   8   RTS
```

### 29:C693

Selector 02 request helper.

```asm
; Source    M   X   Instruction       Interpretation
29:C693   8   8   LDA #$02
29:C695   8   8   STA $0000         ; Write selector 02 and offsets (-27,-2).
29:C698   8   8   REP #$20
29:C69A  16   8   LDA #$FFE5
29:C69D  16   8   STA $0002
29:C6A0  16   8   LDA #$FFFE
29:C6A3  16   8   STA $0004
29:C6A6  16   8   SEP #$20
29:C6A8   8   8   LDA $11
29:C6AA   8   8   AND #$40
29:C6AC   8   8   ORA #$2B
29:C6AE   8   8   STA $0006
29:C6B1   8   8   JSL $29C5C9       ; Pass ($11 & $40) | $2B to the common allocator. No retry.
29:C6B5   8   8   RTS
```

### 29:C6B6

Selector 04 request helper.

```asm
; Source    M   X   Instruction       Interpretation
29:C6B6   8   8   LDA #$04
29:C6B8   8   8   STA $0000         ; Write selector 04 and offsets (-41,0).
29:C6BB   8   8   REP #$20
29:C6BD  16   8   LDA #$FFD7
29:C6C0  16   8   STA $0002
29:C6C3  16   8   STZ $0004
29:C6C6  16   8   SEP #$20
29:C6C8   8   8   LDA $11
29:C6CA   8   8   AND #$40
29:C6CC   8   8   ORA #$2B
29:C6CE   8   8   STA $0006
29:C6D1   8   8   JSL $29C5C9       ; Pass ($11 & $40) | $2B to the common allocator. No retry.
29:C6D5   8   8   RTS
```

### 2A:E713

Set a temporary byte around one parameter-selected call.

```asm
; Source    M   X   Instruction       Interpretation
2A:E713   8   8   LDA #$03
2A:E715   8   8   STA $28           ; Write three before each visit.
2A:E717   8   8   LDA $0B
2A:E719   8   8   AND #$0F          ; Keep only the low nibble. There is no doubling or bounds check.
2A:E71B   8   8   TAX
2A:E71C   8   8   JSR ($E722,X)     ; Call through one of five program-bank words for known even offsets.
2A:E71F   8   8   STZ $28           ; Clear +$28 even when the selected routine just released this slot.
2A:E721   8   8   RTL               ; Return to the bridge.
```

### 2A:E72C

Selector 00 state dispatch.

```asm
; Source    M   X   Instruction       Interpretation
2A:E72C   8   8   LDX $01           ; Read +$01 as a separate byte offset.
2A:E72E   8   8   JMP ($E731,X)     ; Tail jump to initialization at zero or the active handler at two.
```

### 2A:E735

Selector 00 initialization falls directly into motion.

```asm
; Source    M   X   Instruction       Interpretation
2A:E735   8   8   LDA #$02
2A:E737   8   8   STA $01           ; Schedule routine two.
2A:E739   8   8   LDA $7F8239
2A:E73D   8   8   STA $18           ; Use the byte from $7F:8239.
2A:E73F   8   8   LDA $11
2A:E741   8   8   CLC
2A:E742   8   8   ADC #$04
2A:E744   8   8   STA $11           ; Add four to the supplied attribute.
2A:E746   8   8   LDA #$00
2A:E748   8   8   STA $12
2A:E74A   8   8   LDA #$39
2A:E74C   8   8   STA $10           ; Set +$10 to $39 and +$12 to zero.
2A:E74E   8   8   LDA #$02
2A:E750   8   8   STA $26           ; Set damage two, then receiver value six.
2A:E752   8   8   LDA #$06
2A:E754   8   8   STA $27
2A:E756   8   8   STZ $30           ; Clear the weapon scan inhibit.
2A:E758   8   8   REP #$20
2A:E75A  16   8   LDA #$E213
2A:E75D  16   8   STA $20           ; Set the collision address word to $E213.
2A:E75F  16   8   LDA #$FA80
2A:E762  16   8   BIT $10
2A:E764  16   8   BVC $2A:E769      ; Word BIT tests +$11 bit 6 through V. Clear selects -$0580, set selects +$0580.
2A:E766  16   8   LDA #$0580
2A:E769  16   8   STA $1A
2A:E76B  16   8   STZ $1C           ; Clear upward velocity.
2A:E76D  16   8   SEP #$20
2A:E76F   8   8   LDA #$3A
2A:E771   8   8   STA $16
2A:E773   8   8   LDA #$0F
2A:E775   8   8   JSL $08C690       ; Select script $0F in group $3A. The service preserves P.
2A:E779   8   8   LDA #$04
2A:E77B   8   8   JSL $00851E       ; Submit positional request four and fall into the active update.
```

### 2A:E77F

Shared active update for selectors 00, 02 and 04.

```asm
; Source    M   X   Instruction       Interpretation
2A:E77F   8   8   JSL $00D9AF       ; Integrate X and upward velocity. PHP and PLP preserve byte widths.
2A:E783   8   8   JSL $08D79A       ; Test eligible weapons. The no-hit path and resolver return byte widths.
2A:E787   8   8   BEQ $2A:E791      ; Zero response bypasses the receiver threshold.
2A:E789   8   8   LDA $27
2A:E78B   8   8   AND #$7F
2A:E78D   8   8   CMP #$02
2A:E78F   8   8   BMI $2A:E79D      ; After masking bit 7, values zero and one release immediately on a nonzero response.
2A:E791   8   8   JSL $08D752       ; Check player or ride contact.
2A:E795   8   8   BNE $2A:E7A2      ; Nonzero takes the animation path without checking the wider bounds.
2A:E797   8   8   JSL $00D813       ; Return carry set outside the camera retention window.
2A:E79B   8   8   BCC $2A:E7A2      ; Carry clear retains this record.
2A:E79D   8   8   JSL $00DB67       ; Clear the slot header and selected words. RTS returns to the wrapper that clears +$28.
2A:E7A1   8   8   RTS
```

### 2A:E7A2

Shared retained path.

```asm
; Source    M   X   Instruction       Interpretation
2A:E7A2   8   8   JSL $08C673       ; Advance the script, including on the initialization visit.
2A:E7A6   8   8   JSL $00D859       ; Run the narrower presentation test.
2A:E7AA   8   8   RTS
```

### 2A:E7AB

Selector 02 state dispatch.

```asm
; Source    M   X   Instruction       Interpretation
2A:E7AB   8   8   LDX $01           ; Read +$01 as a separate byte offset.
2A:E7AD   8   8   JMP ($E7B0,X)     ; Tail jump to initialization at zero or the active handler at two.
```

### 2A:E7B4

Selector 02 initialization.

```asm
; Source    M   X   Instruction       Interpretation
2A:E7B4   8   8   LDA #$02
2A:E7B6   8   8   STA $01           ; Choose routine two.
2A:E7B8   8   8   LDA $7F8239
2A:E7BC   8   8   STA $18           ; Use the same $7F:8239 source as selector zero.
2A:E7BE   8   8   LDA $11
2A:E7C0   8   8   CLC
2A:E7C1   8   8   ADC #$04
2A:E7C3   8   8   STA $11           ; Add four to the supplied attribute.
2A:E7C5   8   8   LDA #$00
2A:E7C7   8   8   STA $12
2A:E7C9   8   8   LDA #$39
2A:E7CB   8   8   STA $10
2A:E7CD   8   8   LDA #$04
2A:E7CF   8   8   STA $26           ; Install damage four and receiver byte nine.
2A:E7D1   8   8   LDA #$09
2A:E7D3   8   8   STA $27
2A:E7D5   8   8   STZ $30           ; Permit the common weapon scan.
2A:E7D7   8   8   REP #$20
2A:E7D9  16   8   LDA #$E218
2A:E7DC  16   8   STA $20           ; Select collision word $E218.
2A:E7DE  16   8   LDA #$FA00
2A:E7E1  16   8   BIT $10
2A:E7E3  16   8   BVC $2A:E7E8      ; Choose -$0600 or +$0600 using +$11 bit 6.
2A:E7E5  16   8   LDA #$0600
2A:E7E8  16   8   STA $1A
2A:E7EA  16   8   STZ $1C           ; Set upward velocity to zero.
2A:E7EC  16   8   SEP #$20
2A:E7EE   8   8   LDA #$3A
2A:E7F0   8   8   STA $16
2A:E7F2   8   8   LDA #$10
2A:E7F4   8   8   JSL $08C690       ; Select script $10 in group $3A.
2A:E7F8   8   8   LDA #$75
2A:E7FA   8   8   JSL $00851E       ; Submit positional request $75.
2A:E7FE   8   8   JMP $E77F         ; Use the shared update immediately.
```

### 2A:E801

Selector 04 state dispatch.

```asm
; Source    M   X   Instruction       Interpretation
2A:E801   8   8   LDX $01           ; Read +$01 as a separate byte offset.
2A:E803   8   8   JMP ($E806,X)     ; Tail jump to initialization at zero or the active handler at two.
```

### 2A:E80A

Selector 04 initialization.

```asm
; Source    M   X   Instruction       Interpretation
2A:E80A   8   8   LDA #$02
2A:E80C   8   8   STA $01           ; Schedule active routine two.
2A:E80E   8   8   LDA $7F8239
2A:E812   8   8   STA $18           ; Read $7F:8239.
2A:E814   8   8   LDA $11
2A:E816   8   8   CLC
2A:E817   8   8   ADC #$04
2A:E819   8   8   STA $11           ; Add four to +$11.
2A:E81B   8   8   LDA #$00
2A:E81D   8   8   STA $12
2A:E81F   8   8   LDA #$39
2A:E821   8   8   STA $10
2A:E823   8   8   LDA #$03
2A:E825   8   8   STA $26           ; Set damage three and receiver byte eleven.
2A:E827   8   8   LDA #$0B
2A:E829   8   8   STA $27
2A:E82B   8   8   STZ $28           ; Only this horizontal initialization clears the wrapper byte before the first update.
2A:E82D   8   8   STZ $30           ; Permit the weapon scan.
2A:E82F   8   8   REP #$20
2A:E831  16   8   LDA #$E21D
2A:E834  16   8   STA $20           ; Select collision word $E21D.
2A:E836  16   8   LDA #$F980
2A:E839  16   8   BIT $10
2A:E83B  16   8   BVC $2A:E840      ; Choose -$0680 or +$0680 from bit 6.
2A:E83D  16   8   LDA #$0680
2A:E840  16   8   STA $1A
2A:E842  16   8   STZ $1C           ; Zero upward velocity.
2A:E844  16   8   SEP #$20
2A:E846   8   8   LDA #$3A
2A:E848   8   8   STA $16
2A:E84A   8   8   LDA #$11
2A:E84C   8   8   JSL $08C690       ; Select script $11 in group $3A.
2A:E850   8   8   LDA #$76
2A:E852   8   8   JSL $00851E       ; Submit positional request $76.
2A:E856   8   8   JMP $E77F         ; Join the common update.
```

### 2A:E859

Selector 06 state dispatch.

```asm
; Source    M   X   Instruction       Interpretation
2A:E859   8   8   LDX $01           ; Read +$01 as a separate byte offset.
2A:E85B   8   8   JMP ($E85E,X)     ; Tail jump to initialization at zero or the active handler at two.
```

### 2A:E862

Selector 06 initialization.

```asm
; Source    M   X   Instruction       Interpretation
2A:E862   8   8   LDA #$02
2A:E864   8   8   STA $01           ; Schedule routine two.
2A:E866   8   8   LDA #$48
2A:E868   8   8   STA $18
2A:E86A   8   8   LDA $11
2A:E86C   8   8   AND #$F0
2A:E86E   8   8   ORA #$08
2A:E870   8   8   STA $11           ; Preserve the upper attribute nibble and set the lower nibble to eight.
2A:E872   8   8   LDA #$00
2A:E874   8   8   STA $12
2A:E876   8   8   LDA #$85
2A:E878   8   8   STA $10
2A:E87A   8   8   LDA #$02
2A:E87C   8   8   STA $26           ; Set both damage and receiver value to two.
2A:E87E   8   8   STA $27
2A:E880   8   8   LDA #$03
2A:E882   8   8   STA $28           ; Set +$28 to three again.
2A:E884   8   8   STZ $30
2A:E886   8   8   REP #$20
2A:E888  16   8   LDA #$E222
2A:E88B  16   8   STA $20           ; Use collision word $E222.
2A:E88D  16   8   STZ $1A           ; Clear horizontal velocity.
2A:E88F  16   8   LDA #$08E0
2A:E892  16   8   STA $1C           ; Start upward velocity at $08E0.
2A:E894  16   8   SEP #$20
2A:E896   8   8   LDA #$40
2A:E898   8   8   STA $1E           ; Set the byte acceleration to $40.
2A:E89A   8   8   LDA #$7F
2A:E89C   8   8   STA $16
2A:E89E   8   8   LDA #$00
2A:E8A0   8   8   JSL $08C690       ; Select script zero in group $7F and fall through.
```

### 2A:E8A4

Selector 06 upward movement and retention.

```asm
; Source    M   X   Instruction       Interpretation
2A:E8A4   8   8   JSL $00D98D       ; Subtract $40 before integrating, so the first upward displacement uses $08A0.
2A:E8A8   8   8   JSL $08D752       ; Only test player or ride contact. Skip the weapon scan used for horizontal shots.
2A:E8AC   8   8   BNE $2A:E8B9      ; A nonzero result skips the retention test.
2A:E8AE   8   8   JSL $00D813       ; Otherwise evaluate the wide camera window.
2A:E8B2   8   8   BCC $2A:E8B9      ; Carry clear keeps the slot.
2A:E8B4   8   8   JSL $00DB67       ; Release if outside.
2A:E8B8   8   8   RTS
```

### 2A:E8B9

Selector 06 retained path.

```asm
; Source    M   X   Instruction       Interpretation
2A:E8B9   8   8   JSL $08C673       ; Advance the script.
2A:E8BD   8   8   JSL $00D859       ; Evaluate presentation before RTS.
2A:E8C1   8   8   RTS
```

### 2A:E8C2

Selector 08 state dispatch.

```asm
; Source    M   X   Instruction       Interpretation
2A:E8C2   8   8   LDX $01           ; Read +$01 as a separate byte offset.
2A:E8C4   8   8   JMP ($E8C7,X)     ; Tail jump to initialization at zero or the active handler at two.
```

### 2A:E8CB

Selector 08 initialization replaces constructor coordinates.

```asm
; Source    M   X   Instruction       Interpretation
2A:E8CB   8   8   LDA #$02
2A:E8CD   8   8   STA $01           ; Select the active dispatcher.
2A:E8CF   8   8   LDA $7F829B
2A:E8D3   8   8   STA $18           ; Read +$18 and +$11 from the $7F:829B and $7F:839B entries.
2A:E8D5   8   8   LDA $7F839B
2A:E8D9   8   8   STA $11
2A:E8DB   8   8   LDA #$04
2A:E8DD   8   8   STA $12           ; Use presentation offset four.
2A:E8DF   8   8   LDA #$9B
2A:E8E1   8   8   STA $10
2A:E8E3   8   8   LDA #$07
2A:E8E5   8   8   STA $37           ; Start a signed countdown at seven.
2A:E8E7   8   8   STZ $3D           ; Clear the cached scene byte.
2A:E8E9   8   8   REP #$20
2A:E8EB  16   8   LDA #$0EC8
2A:E8EE  16   8   STA $05           ; Replace integer X with $0EC8 and Y with $00E0.
2A:E8F0  16   8   LDA #$00E0
2A:E8F3  16   8   STA $08
2A:E8F5  16   8   LDA #$FA00
2A:E8F8  16   8   STA $1C           ; Write -$0600 to both velocities. Only Y is integrated by the initial phase.
2A:E8FA  16   8   STA $1A
2A:E8FC  16   8   LDA #$E227
2A:E8FF  16   8   STA $20           ; Select collision word $E227.
2A:E901  16   8   SEP #$20
2A:E903   8   8   LDA #$94
2A:E905   8   8   STA $16
2A:E907   8   8   LDA #$00
2A:E909   8   8   JSL $08C690       ; Select script zero in group $94.
2A:E90D   8   8   LDA #$13
2A:E90F   8   8   STA $00C1         ; Write $13 to $C1 followed by $10 to $C2.
2A:E912   8   8   LDA #$10
2A:E914   8   8   STA $00C2
2A:E917   8   8   LDA #$00
2A:E919   8   8   STA $00C9         ; Set $C9/$CA to zero and $90.
2A:E91C   8   8   LDA #$90
2A:E91E   8   8   STA $00CA
2A:E921   8   8   LDA #$0F
2A:E923   8   8   STA $00CB         ; Initialize $CB, $CC and $CD to fifteen.
2A:E926   8   8   STA $00CC
2A:E929   8   8   STA $00CD
2A:E92C   8   8   STZ $00C5         ; Clear $C5 and $C6.
2A:E92F   8   8   STZ $00C6
2A:E932   8   8   LDA #$20
2A:E934   8   8   STA $00C8         ; Set $C8 to $20 before the first nested update.
```

### 2A:E937

Selector 08 active dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
2A:E937   8   8   LDX $02           ; The spawn helper cleared +$02. Read this third independent byte offset.
2A:E939   8   8   JSR ($E941,X)     ; Call one of five phase handlers in bank $2A.
2A:E93C   8   8   JSL $00D859       ; Every returning phase reaches presentation, even the release path.
2A:E940   8   8   RTS
```

### 2A:E94B

Phase 00, descend until the threshold and terrain flag agree.

```asm
; Source    M   X   Instruction       Interpretation
2A:E94B   8   8   JSL $00DA02       ; Integrate only the signed upward velocity into Y.
2A:E94F   8   8   REP #$20
2A:E951  16   8   LDA $08
2A:E953  16   8   CMP #$0150
2A:E956  16   8   SEP #$20
2A:E958   8   8   BMI $2A:E975      ; BMI checks N from the word comparison with $0150. SEP changes M without replacing N.
2A:E95A   8   8   JSL $08CD5E       ; Refresh terrain contacts at the lower position. PHP and PLP preserve widths.
2A:E95E   8   8   LDA $2B
2A:E960   8   8   AND #$04
2A:E962   8   8   BEQ $2A:E975      ; No bit 2 in +$2B means no decrement.
2A:E964   8   8   DEC $37
2A:E966   8   8   BPL $2A:E96D      ; Starting at seven, the first seven reports take the nonnegative branch.
2A:E968   8   8   LDA #$04
2A:E96A   8   8   STA $02           ; The eighth qualifying report underflows to $FF and selects phase four.
2A:E96C   8   8   RTS
```

### 2A:E96D

Prepare a reset.

```asm
; Source    M   X   Instruction       Interpretation
2A:E96D   8   8   LDA #$02
2A:E96F   8   8   STA $02           ; Select phase two.
2A:E971   8   8   LDA #$0A
2A:E973   8   8   STA $38           ; Seed ten in +$38.
2A:E975   8   8   RTS
```

### 2A:E976

Phase 02 resets on the first normal visit.

```asm
; Source    M   X   Instruction       Interpretation
2A:E976   8   8   DEC $38
2A:E978   8   8   BEQ $2A:E9A3      ; Return only if DEC produced zero. The normal seed ten gives nine and proceeds immediately.
2A:E97A   8   8   REP #$20
2A:E97C  16   8   LDA #$00E0
2A:E97F  16   8   STA $08           ; Replace integer Y with $00E0, leaving the fraction alone.
2A:E981  16   8   LDA $1A
2A:E983  16   8   SEC
2A:E984  16   8   SBC #$0180
2A:E987  16   8   STA $1A           ; Subtract $0180 from the horizontal word and copy the result to upward velocity.
2A:E989  16   8   STA $1C
2A:E98B  16   8   SEP #$20
2A:E98D   8   8   DEC $00CB         ; Decrement each of $CB, $CC and $CD twice. Seven resets reduce each from fifteen to one.
2A:E990   8   8   DEC $00CB
2A:E993   8   8   DEC $00CC
2A:E996   8   8   DEC $00CC
2A:E999   8   8   DEC $00CD
2A:E99C   8   8   DEC $00CD
2A:E99F   8   8   LDA #$00
2A:E9A1   8   8   STA $02           ; Return to phase zero.
2A:E9A3   8   8   RTS
```

### 2A:E9A4

Phase 04 waits on the scene byte.

```asm
; Source    M   X   Instruction       Interpretation
2A:E9A4   8   8   LDA $1F3F
2A:E9A7   8   8   BEQ $2A:E9DF      ; While $1F3F is zero call the script synchronization helper.
2A:E9A9   8   8   LDA #$06
2A:E9AB   8   8   STA $02           ; Any nonzero value instead selects phase six.
2A:E9AD   8   8   RTS
```

### 2A:E9AE

Phase 06 checks sign before testing a second flag.

```asm
; Source    M   X   Instruction       Interpretation
2A:E9AE   8   8   LDA $1F3F
2A:E9B1   8   8   BMI $2A:E9DF      ; Negative $1F3F keeps the script synchronization path.
2A:E9B3   8   8   LDA $1F57
2A:E9B6   8   8   BEQ $2A:E9C0      ; A clear $1F57 enters launch preparation.
2A:E9B8   8   8   STZ $1F57         ; Consume a nonzero byte and select phase four again.
2A:E9BB   8   8   LDA #$04
2A:E9BD   8   8   STA $02
2A:E9BF   8   8   RTS
```

### 2A:E9C0

Configure the terminal launch.

```asm
; Source    M   X   Instruction       Interpretation
2A:E9C0   8   8   REP #$20
2A:E9C2  16   8   LDA #$0400
2A:E9C5  16   8   STA $1C           ; Set upward velocity $0400 and horizontal velocity zero.
2A:E9C7  16   8   STZ $1A
2A:E9C9  16   8   LDA $08
2A:E9CB  16   8   STA $39           ; Save integer Y in +$39.
2A:E9CD  16   8   SEP #$20
2A:E9CF   8   8   LDA #$40
2A:E9D1   8   8   STA $1E           ; Set acceleration $40.
2A:E9D3   8   8   LDA #$08
2A:E9D5   8   8   STA $02           ; Select phase eight.
2A:E9D7   8   8   STZ $38           ; Make the first emission eligible immediately after the delay.
2A:E9D9   8   8   LDA #$0A
2A:E9DB   8   8   STA $3B           ; Start the signed delay at ten.
2A:E9DD   8   8   BRA $2A:E9E2      ; Skip the synchronization call.
```

### 2A:E9DF

Synchronize while waiting.

```asm
; Source    M   X   Instruction       Interpretation
2A:E9DF   8   8   JSR $EA18         ; Call the local helper only on the waiting branches.
2A:E9E2   8   8   RTS
```

### 2A:E9E3

Phase 08 delay, repeated auxiliary allocation and release.

```asm
; Source    M   X   Instruction       Interpretation
2A:E9E3   8   8   DEC $3B
2A:E9E5   8   8   BPL $2A:EA17      ; After DEC, nonnegative values return. The first ten visits wait and visit eleven runs. This signed counter keeps decrementing.
2A:E9E7   8   8   LDA $38
2A:E9E9   8   8   BNE $2A:EA07      ; A nonzero +$38 skips allocation.
2A:E9EB   8   8   LDA #$06
2A:E9ED   8   8   STA $38           ; Reload six before the attempt.
2A:E9EF   8   8   LDA #$08
2A:E9F1   8   8   STA $0000         ; Request auxiliary selector eight, zero both word offsets and copy +$11.
2A:E9F4   8   8   REP #$20
2A:E9F6  16   8   STZ $0002
2A:E9F9  16   8   STZ $0004
2A:E9FC  16   8   SEP #$20
2A:E9FE   8   8   LDA $11
2A:EA00   8   8   STA $0006
2A:EA03   8   8   JSL $29C60D       ; Allocate type 1 ID $3F through the second entry. It reuses the projectile scratch values.
2A:EA07   8   8   DEC $38           ; Consume one tick even if allocation failed. Attempts are six active updates apart.
2A:EA09   8   8   JSL $00D9A0       ; Add acceleration to upward velocity before moving.
2A:EA0D   8   8   JSL $00D813       ; Check camera bounds after motion.
2A:EA11   8   8   BCC $2A:EA17      ; Carry clear retains the record.
2A:EA13   8   8   JSL $00DB67       ; Release, then return through the unconditional presentation call.
2A:EA17   8   8   RTS
```

### 2A:EA18

Compare the cached scene byte.

```asm
; Source    M   X   Instruction       Interpretation
2A:EA18   8   8   LDA $1F50
2A:EA1B   8   8   CMP $3D
2A:EA1D   8   8   BEQ $2A:EA31      ; Unchanged skips script selection.
2A:EA1F   8   8   CMP #$02
2A:EA21   8   8   BNE $2A:EA2B      ; Changes other than two select script zero.
2A:EA23   8   8   LDA #$11
2A:EA25   8   8   JSL $08C690       ; For two, choose script $11.
2A:EA29   8   8   BRA $2A:EA31      ; Join the advance check.
```

### 2A:EA2B

Choose script zero or update the cached byte.

```asm
; Source    M   X   Instruction       Interpretation
2A:EA2B   8   8   LDA #$00
2A:EA2D   8   8   JSL $08C690       ; Select script zero.
2A:EA31   8   8   LDA $1F51
2A:EA34   8   8   BNE $2A:EA3A      ; A nonzero $1F51 inhibits script advance, without blocking the cache update.
2A:EA36   8   8   JSL $08C673       ; Advance when enabled.
2A:EA3A   8   8   LDA $1F50
2A:EA3D   8   8   STA $3D           ; Remember the current $1F50 byte.
2A:EA3F   8   8   RTS
```

### 80:D018

Auxiliary type 1 dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:D018   8   8   LDA $0A
80:D01A   8   8   ASL A
80:D01B   8   8   TAX
80:D01C   8   8   JSR ($F653,X)     ; Double the ID from the $20-byte type 1 record and call through $F653.
```

### 80:D03F

Restricted type 1 dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:D03F   8   8   LDA $0A
80:D041   8   8   ASL A
80:D042   8   8   TAX
80:D043   8   8   JSR ($F653,X)     ; The negative status installed by $29:C616 also admits this path.
```

### 80:D15A

Ordinary projectile pass in the assigned bank $80 mirror.

```asm
; Source    M   X   Instruction       Interpretation
80:D15A   8   8   REP #$20
80:D15C  16   8   LDA #$1318        ; Use D=$1318 for the first of eight slots.
80:D15F  16   8   TCD
80:D160  16   8   SEP #$30          ; Set M8/X8 on every iteration.
80:D162   8   8   LDA $00
80:D164   8   8   BEQ $80:D169      ; Skip a zero status.
80:D166   8   8   JSR $D1AA         ; Call the snapshot path, retaining this short return on the stack.
80:D169   8   8   LDA $1F26
80:D16C   8   8   BNE $80:D197      ; A nonzero scheduling byte sends the next slot to the restricted loop.
80:D16E   8   8   REP #$21          ; Widen A and clear carry.
80:D170  16   8   TDC
80:D171  16   8   ADC #$0040
80:D174  16   8   CMP #$1518
80:D177  16   8   BCC $80:D15F      ; Step $40 up to but excluding $1518.
80:D179  16   8   SEP #$30
80:D17B   8   8   RTS
```

### 80:D17C

Restricted pass through the same slots.

```asm
; Source    M   X   Instruction       Interpretation
80:D17C   8   8   REP #$20
80:D17E  16   8   LDA #$1318
80:D181  16   8   TCD
80:D182  16   8   SEP #$30          ; Normalize to byte widths.
80:D184   8   8   LDA $00
80:D186   8   8   BEQ $80:D197      ; Skip an unused record.
80:D188   8   8   BPL $80:D18F      ; A positive status takes only the presentation test. The allocator activates $2E with one.
80:D18A   8   8   JSR $D1B4         ; A negative status permits full dispatch without a snapshot.
80:D18D   8   8   BRA $80:D197      ; Recheck the schedule.
```

### 80:D18F

Restricted presentation and stride.

```asm
; Source    M   X   Instruction       Interpretation
80:D18F   8   8   LDA $0E
80:D191   8   8   BPL $80:D197      ; Skip the call if +$0E bit 7 is clear.
80:D193   8   8   JSL $00D859       ; Use the existing position without advancing the projectile state.
80:D197   8   8   LDA $1F26
80:D19A   8   8   BEQ $80:D169      ; If the schedule clears, use the normal stride.
80:D19C   8   8   REP #$21
80:D19E  16   8   TDC
80:D19F  16   8   ADC #$0040
80:D1A2  16   8   CMP #$1518
80:D1A5  16   8   BCC $80:D181      ; Otherwise continue in steps of $40.
80:D1A7  16   8   SEP #$30
80:D1A9   8   8   RTS
```

### 80:D1AA

Position snapshot and local ID dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:D1AA   8   8   REP #$20
80:D1AC  16   8   LDA $05
80:D1AE  16   8   STA $22           ; Save integer X in +$22.
80:D1B0  16   8   LDA $08
80:D1B2  16   8   STA $24           ; Save integer Y in +$24.
80:D1B4  16   8   SEP #$20          ; Both paths enter the common tail at M8/X8 after this instruction.
80:D1B6   8   8   LDA #$80
80:D1B8   8   8   TRB $0E           ; Clear the sign bit of +$0E.
80:D1BA   8   8   LDA $0A           ; Read the pool-local ID and double it.
80:D1BC   8   8   ASL A
80:D1BD   8   8   TAX
80:D1BE   8   8   JMP ($FA37,X)     ; Jump through a program-bank word. $FA37 + $5C = $FA93.
```

### 80:D211

Type 3 dispatch for the parent.

```asm
; Source    M   X   Instruction       Interpretation
80:D211   8   8   REP #$20
80:D213  16   8   LDA $05
80:D215  16   8   STA $22
80:D217  16   8   LDA $08
80:D219  16   8   STA $24
80:D21B  16   8   SEP #$20          ; The normal snapshot and restricted path both use M8/X8 at the ID read.
80:D21D   8   8   LDA #$80
80:D21F   8   8   TRB $0E
80:D221   8   8   LDA $0A           ; Read the type 3 ID and double it.
80:D223   8   8   ASL A
80:D224   8   8   TAX
80:D225   8   8   JMP ($FB8E,X)     ; Bank $80 word at $FB8E plus twice the ID. This is a separate directory.
```

### 80:F812

Type 1 $3F bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F812   8   8   JSL $02E947       ; This is a different actor from $2E.
80:F816   8   8   RTS               ; Return to the type 1 loop.
```

### 80:FB7E

Projectile bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FB7E   8   8   JSL $2AE713       ; Enter bank $2A at M8/X8 with D still selecting this slot.
80:FB82   8   8   RTS               ; The handler returns via RTL. RTS then resumes the slot loop.
```

### 80:FC8A

Original type 3 $08 veneer.

```asm
; Source    M   X   Instruction       Interpretation
80:FC8A   8   8   JSL $298000       ; Long call to the variant check.
80:FC8E   8   8   RTS               ; Return to the type 3 loop.
```

### 80:FE59

Type 3 $68 veneer.

```asm
; Source    M   X   Instruction       Interpretation
80:FE59   8   8   JSL $29BA44       ; A subsequent eligible pass enters the replacement.
80:FE5D   8   8   RTS               ; Resume the original slot loop.
```

## Sources

- `docs/parity/native-code/x2/x2-actor-chop-register.md`
- `docs/parity/native-code/x2/x2-additional-checkpoints-05.md`
- `docs/parity/native-code/x2/x2-actor-cannon-driver.md`
- `docs/parity/native-code/x2/x2-actor-barite-laser.md`
- `docs/parity/native-code/x2/x2-boss-damage.md`
- `docs/parity/native-code/x2/x2-body-giga-crush.md`
- `docs/parity/native-code/x2/x2-service-00d98d.md`
- `docs/parity/native-code/x2/x2-service-08d865.md`
- `docs/parity/native-code/x2/x2-service-08c690.md`
- `docs/parity/native-code/x2/x2-service-00851e.md`

## Open questions

- The static chain is conditional on $1FAE equaling four and the parent reaching the relevant state. This does not establish a live stage route, the identity of the replacement character or all scene conditions. A direct-call scan cannot exclude additional indirect producers.
- The low-nibble dispatcher has only five verified words. No extra selector validation was found. Script progression, terrain contact values, scene synchronization sources and the eventual use of the saved +$39 word are not fully traced. Timing counts admitted visits and assumes no external writes.
- Shared collision, movement and script services were checked for their caller contracts. All hit outcomes, global register consumers and draw subroutines are outside this listing. No gameplay run or rendered output was used.
