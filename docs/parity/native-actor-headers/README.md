# Which actor headers does the CPU actually read?

Each [type 3 placement](../native-placements/README.md) enters a controlled first visit. A second series tries every [dispatch word](../native-dispatch/README.md) with subtype zero. The two series share the same byte accounting. Only the field reads observed inside a completed initializer qualify. The JSON records name the game, revision, stage, event indices, bridge, handler, exact JSL, effective header and matching resource sets.

| Game | Placed events | Initializer | Returned earlier | Stopped | With a matching set | Event/set pairs |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| [X1](x1.json) | 581 | 441 | 139 | 1 | 441 | 871 |
| [X2](x2.json) | 550 | 470 | 63 | 17 | 470 | 1,704 |
| [X3](x3.json) | 559 | 506 | 41 | 12 | 501 | 993 |

| Game | Subtype-zero visits | Initializer | Distinct rows from placements | Extra rows | Placed bytes | Total bytes |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| X1 | 108 | 78 | 51 | 27 | 102 | 156 |
| X2 | 110 | 64 | 47 | 17 | 94 | 128 |
| X3 | 110 | 66 | 57 | 8 | 285 | 325 |

The ranges tagged `placement` have at least one source event. `subtypeZero` ranges have only the synthetic witness. Both report bus address, unheadered file offset, length and SHA-256. Neither grants bytes for absent rows, extraction candidates or later flag lookups. Merge physical overlaps before adding these figures to any other coverage.

## Calling convention and evidence boundary

| Game | Event copy | Actor loop | D | DBR | Initializer | Table | File | Bytes/row |
| --- | --- | --- | --- | --- | --- | --- | --- | ---: |
| X1 | `80:DD6E` | `80:D500` | `0E68` | `86` | `82:827D` | `86:A5E4` | `0325E4` | 2 |
| X2 | `00:DD59` | `00:D1C1` | `0D18` | `06` | `00:DA22` | `06:A34D` | `03234D` | 2 |
| X3 | `00:DF43` | `00:DCC0` | `0D18` | `06` | `02:E15C` | `06:E28E` | `03628E` | 5 |

The event copy starts after selection, duplicate and free-slot checks. With D zero, M8, X16, DBR set to the event bank and X set to the empty first slot, it takes the event word at $18 and a marker at $14 ($FA02 + 5 × event index). It installs activity, integer X/Y, ID, subtype, backlink and the live marker. The test sets the numeric stage byte and selects the actor bank separately before the loop. The subtype-zero control skips this copy and starts at (128,96), stage zero. Unspecified WRAM starts clear.

The loop selects D and dispatches with M8/X8. We check the indirect bridge through PBR and the actual handler before classifying a result. A return reaches the next slot check without a completed initializer. Probes stop before the initializer RTL, or earlier at the $2142 polls (X1 $80:8701, X2 $00:83B6, X3 $00:8410), the X2 $6B00,X wave sample at $05:87D9 or the unloaded X2 WRAM entries $7E:2683/$7E:2689. Those cases and later visits may reach additional headers.

### What the caller receives

* [X1](../native-code/x1/x1-actor-4b.md) and [X2](../native-code/x2/x2-service-00da22.md) double the decremented ID byte in +$0A. +$01 becomes 2, +$28 becomes 3 and only the low byte at +$30 clears. +$26 and +$27 survive. ASL sets C from bit 7 of ID minus one. V survives in the isolated calls.
* [X3](../native-code/x3/x3-actor-hangerter.md) clears the whole +$30 word at $02:E15C. Entry $02:E158 takes A low instead of the ID and skips that clear. Both mask the high byte, compute 5 × (ID − 1) in 16 bits, save that word at $0000 and read the header with M8/X16. Offsets 2,3,4 supply contact, HP and receiver at +$26..28 before offsets 0,1. +$01 becomes 2 and +$10 clears. The tested offsets leave ADC carry and overflow clear.
* All three clear words +$1A, +$1C, +$1E and copy offset 0 to assembly group +$16. Offset 1 is a resource key. The two long reads at $7F8200 + key and $7F8300 + key supply +$18 and +$11. The helper returns M8/X8 with X = key, A low = attribute, N/Z from the attribute and Y preserved. Callers can immediately overwrite these fields.

## Linking headers to resource tasks

For each reached row, `sets` lists the same-numbered stage's [object selectors](../native-object-programs/README.md) that write both runtime bytes for the key. The last record for each key wins. Tile = destination word shifted right four. Its low byte goes to $7F82xx, its high byte OR (adjustment >> 3) OR $20 to $7F83xx. The task forces $7F830A = 4 at the end, even on an empty list. A forced attribute alone cannot establish both bytes. X3 stage $0E follows the physical directory, the Vile-alive variant of 11.xlevel. JSON stage, ID, subtype, key, field and selector strings are hexadecimal. Event indices, coordinates, HP, contact and counts are decimal.

Full replay runs the real task once per selected stage and set with the resource worker and wait boundary hooks from the object-program tests. It transfers only that task's final metadata into fresh actor memory and repeats every matching placement. Matching shows the set can supply the read. Establishing the live set, stale values from earlier tasks, camera chronology, visibility and pixel output still requires a scene trace.

### X3 placements without a matching set

| Stage | Event | Source | ID | Key | +$12 after each dispatch |
| --- | ---: | --- | --- | --- | --- |
| 05 | 143 | `3C:E484` | [3A](../native-code/x3/x3-actor-3a.md) | 00 | `0C` |
| 06 | 108 | `3C:E7F0` | [2A](../native-code/x3/x3-actor-2a.md) | 47 | `0C` |
| 06 | 14 | `3C:E529` | [3C](../native-code/x3/x3-actor-3c.md) | 62 | `0C` |
| 09 | 38 | `3C:F0E9` | [40](../native-code/x3/x3-actor-trapper.md) | BF | `0C` |
| 0A | 128 | `3C:F5B6` | [5A](../native-code/x3/x3-actor-5a.md) | AB | `00` → `0C` |

The five tests seed tile $59 and attribute $69 to expose writes even for key zero. The first four end the first dispatch at class $0C. Press Disposer ($5A) first ends with +$02 = 2 and class zero. Its second visit advances +$02 to 4, replaces the tile and attribute with $00 and $09, sets +$26/27 to $06/$00 and reaches class $0C. A separate [submission selector](../native-code/x3/x3-shared-02d5da.md) probe from $02:D663 at that class follows the pointer at $02:D678 to RTL $02:D68E with no writes. This checks the class in isolation. It does not establish which visits invoke the output pass or what a linked actor draws.

## Cases where indexing by actor ID loses information

[EnemyExtractorService.cs](../../../EnemyExtractor/EnemyExtractorService.cs) accepts IDs 1..106 and computes a row per ID from [RomImage.cs](../../../EnemyExtractor/RomImage.cs). Its nominal address appears as `extractorAddress`, with the $86 mirror for X2/X3. The following cases need caller context before those fields can describe a live slot.

* **X1 $6A.** The nominal address $86:A6B6 begins the [board cursor X table](../native-code/x1/x1-shared-818000.md) read by $81:8050. The last X1 row proved here is $69 at $86:A6B4. The [two $68 creators](../native-code/x1/x1-actor-6a.md) in stage $0C, events 0 and 4, run separately with set zero and cameras (0,960) and (0,1280). After setup and 100 phase-two visits each, the actor loop reaches child $0EA8 in the same pass. +$16 = $2C, +$18 = $00 and +$11 = $69/$29 come from the corresponding parent. The child reaches $88:D940 with descriptor $D802, contact 2, HP 2 and receiver 3 without calling $82:827D. This fixture runs one actor at a time until the spawn and omits display consumers. In X2, synthetic ID $6A calls $00:DA22 at $02:CC58 and reads $06:A41F.
* **X3 $4B.** [Stage 01](../native-code/x3/x3-actor-4b.md) event 107 ($80) clears $7F:CD90 and retires. Events 108, 110 and 112 ($01,$02,$04) load A = $13 and call $02:E158 at $05:C399. The effective row is $06:E2E8, group $2C, key $2B. The nominal row $86:E400 contributes no observed read. The caller changes +$26/27/28 from $00/$0A/$0E to $08/$08/$0F before $05:C3AD. Its byte STZ changes a seeded +$30 word from $ABCD to $AB00.

### X3 uses a shorter index when recovering flags

A separate [reaction probe](../native-code/x3/x3-shared-02ddfe.md) runs $02:DEA3 for each placed ID with a completed header path. D below $1318 selects the slot ID and computes 5 × (ID − 1) modulo 256. It reads $06:E28F plus this byte and ORs $7F8300[key] AND $0E into +$11. D at or above $1318 copies +$10 to +$11 directly. PHP/PLP restores status. ID $34 still addresses $06:E38E. At $35 the offset wraps to four. The lookup now takes $67 from $06:E293 instead of the initializer's key $8A. For $4B recovery uses the slot ID even though initialization used $13.

When keys differ, `restoreSets` gives selectors writing that attribute. `disjoint` lists cases in which both lists have entries but no shared selector. For example, [Hangerter](../native-code/x3/x3-actor-hangerter.md) at $3C:D32C, stage 01 event 61, takes key $49 from set $06. Recovery would read key $02, written by $00/$02/$05/$0B. This is a conditional helper result. A live hit reaching that path and any prior value of $7F8302 remain open. [Hangerter.cs](../../../XSharp.Enemies.X3/Enemies/Functional/Hangerter.cs) specifies HP 5, damage 1 and receiver 02, consistent with the initial fields. Its own collision pass still needs a separate behavioral comparison.

## Reproduce

Run `python -B tools/parity/native_actor_headers.py` to verify or add `--write` to regenerate. Use `--execute-all` to replay every matching event/set pair through the native metadata producer and actor. The files must be identical. `python -B tools/parity/test_native_actor_headers.py` checks the boundaries and regressions. No art, palette values or audio are exported.
