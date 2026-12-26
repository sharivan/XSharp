# X2 — Ice block map updates at the current integer position

Five M8/X8 calls from type 3 actor $40 use $03:CD05 to publish current X and Y and pass a recipe byte to $2A:A811. Each of the three stage six block recipes writes eight foreground words at X offsets -8 and +8 and Y offsets -24, -8, +8 and +24. Within this service the camera gates deferred display work after each write. Admission and landing use the saved damage byte. Losing support applies replacement two without spending a stage. A supported second depletion applies two immediately and schedules another replacement before release. Airborne depletion defers the map update. Across the thirteen revision-matched X2 packages, all 26 type 3 placements of $40 are in stage six and share eighteen logical indices, with $0A through $11 repeated. The separate type 2 event $11 initializes their shared arrays. The XSharp source extractor handles the same command format for stage seven. The exporter uses NativeBreakableCatalog for $64 and $66. The reviewed catalog omits $40, whose placements remain original_object. A break-only replacement would miss admission, support loss and landing.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Current slot direct page | +$01 | 1 | Main byte offsets 0 setup, 2 active, 4 destruction, 6 distance release. | `03:CB1F`, `03:CBA1`, `03:CC03`, `03:CC97` |
| Current slot direct page | +$02 | 1 | Terrain substate. Zero is supported and two is falling. | `03:CB90`, `03:CBA8`, `03:CC0D`, `03:CC54` |
| Current slot direct page | +$05 | 2 | Whole X in pixels loaded from the fixed logical table. | `03:CB42`, `03:CD0A` |
| Current slot direct page | +$08 | 2 | Whole Y in pixels restored on admission and persisted on landing. | `03:CB48`, `03:CC3D`, `03:CD0F` |
| Current slot direct page | +$0A | 1 | Type 3 actor ID, $40 for this controller. | `80:D221`, `03:CD57` |
| Current slot direct page | +$0B | 1 | Logical block index $00..$11, also the high byte in duplicate comparisons. | `03:CB31`, `03:CB87`, `03:CC45` |
| Current slot direct page | +$1C | 2 | Signed vertical speed with eight fractional bits. Negative moves downward. | `03:CBC5`, `03:CC1D`, `03:CC29` |
| Current slot direct page | +$20 | 2 | Collision descriptor address in gameplay DB. | `03:CB83` |
| Current slot direct page | +$27 | 1 | Health per stage, with transient response flag in bit seven. | `03:CB6A`, `03:CBDD`, `03:CC78`, `08:DB36` |
| Current slot direct page | +$28 | 1 | Weapon response row, doubled for a relative directory word. | `03:CB62`, `08:DAB2` |
| Current slot direct page | +$2B | 1 | Floor contact in bit two. | `03:CBBF`, `03:CC31` |
| Current slot direct page | +$35 | 4 | Two saved placement words X then Y, independent of current position. | `03:CB39`, `03:CB3D`, `03:CD22`, `03:CD33` |
| Shared WRAM | $7FCD90 | 18 | Damage byte by logical index. Zero and one select persistent footprints. Two is transient before $FF. | `04:DD92`, `03:CB89`, `03:CBE6`, `03:CBFD`, `03:CC81` |
| Shared WRAM | $7FCDB0 | 36 | Eighteen little-endian Y words, initially from the stage table. | `04:DDA0`, `03:CB44`, `03:CC3F` |
| Low WRAM at D zero or via absolute addressing | $002C | 4 | Current X and Y words supplied by the wrapper. | `03:CD0C`, `03:CD11`, `2A:A896`, `2A:A89F` |
| Low WRAM at D zero or via absolute addressing | $0000 | 4 | Per-cell X and Y, stepped independently by sixteen pixels. | `2A:A898`, `2A:A8A1`, `2A:A8D9` |
| Low WRAM at D zero or via absolute addressing | $0008 | 2 | Second display destination stride, $20 for rows and 1 for columns. | `2A:A886`, `2A:A95B` |
| Low WRAM at D zero or via absolute addressing | $000A | 2 | Remaining word writes in this command. | `2A:A888`, `2A:A8DC` |
| Low WRAM at D zero or via absolute addressing | $0020 | 2 | Bank $04 program base. Source displacements are relative to this address. | `2A:A836`, `2A:A8A8` |
| Low WRAM at D zero or via absolute addressing | $0024 | 2 | Source address for the current map word. | `2A:A8AA`, `2A:A8C2`, `2A:A8CB` |
| Low WRAM at D zero or via absolute addressing | $0028 | 2 | Map bias, zero or $7E00. | `2A:A860`, `2A:A8BF` |
| Low WRAM at D zero or via absolute addressing | $1FAD | 1 | Stage index isolated from a word read. | `2A:A826` |
| Low WRAM at D zero or via absolute addressing | $1FE0 | 2 | Number of camera-accepted cells in this run. | `2A:A86A`, `2A:A8F6`, `2A:A8E0` |
| Low WRAM at D zero or via absolute addressing | $1FE6 | 2 | Offset of the coordinate to advance, zero for X or two for Y. | `2A:A870`, `2A:A883`, `2A:A8D0` |
| WRAM map indexed by X | $7E2800 | 2 | Word at indexed address. Screen directory byte times $200 plus even cell offset and map bias. | `08:CC72`, `08:CC7B`, `2A:A8C4` |
| Low WRAM at D zero or via absolute addressing | $1FE4 | 2 | Control bits seven and zero retained for display submission. | `2A:A88F` |
| Low WRAM at D zero or via absolute addressing | $001C | 2 | First accepted source address in DB $04, advanced when splitting a run. | `2A:A903`, `2A:A9C6`, `2A:AA38` |
| Low WRAM at D zero or via absolute addressing | $000C | 2 | Display address of the first accepted cell. | `2A:AB3C`, `2A:A98A`, `2A:A9F4` |
| Current slot direct page | +$0C | 2 | Optional marker address in bank $7E. A release clears the marker if this word is nonzero. | `00:DB4F`, `00:DB58` |
| Weapon slot | +$0A | 1 | Actual weapon ID used directly as a response column. | `08:DAA0`, `02:B049` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:FC0E` | `9A FD` | `80` | `80:FD9A` | `80:D225` | Bank $80 dispatch word at $FB8E plus twice $40. |
| `03:CB24` | `2C CB` | `03` | `03:CB2C` | `03:CB21` | Even offset 0. Reject duplicates and distinguish placed from active coordinates. |
| `03:CB26` | `9A CB` | `03` | `03:CB9A` | `03:CB21` | Even offset 2. Gate active behavior by the original placement. |
| `03:CB28` | `9E CC` | `03` | `03:CC9E` | `03:CB21` | Even offset 4. Apply the terminal replacement and request an effect. |
| `03:CB2A` | `A7 CC` | `03` | `03:CCA7` | `03:CB21` | Even offset 6. Release on destruction or distance. |
| `03:CBAD` | `B1 CB` | `03` | `03:CBB1` | `03:CBAA` | Even offset 0. Test support before resolving weapon damage. |
| `03:CBAF` | `13 CC` | `03` | `03:CC13` | `03:CBAA` | Even offset 2. Apply falling motion and cap the stored vertical speed. |
| `04:DD75` | `7B DD` | `04` | `04:DD7B` | `04:DD72` | Even offset 0. Filter initializer instances. |
| `04:DD77` | `8C DD` | `04` | `04:DD8C` | `04:DD72` | Even offset 2. Initialize the shared arrays in the separate type 2 event $11. |
| `04:DD79` | `AF DD` | `04` | `04:DDAF` | `04:DD72` | Even offset 4. Hold the initialized state. |
| `08:DB79` | `7D DB` | `08` | `08:DB7D` | `08:DADF` | Response $80 selects offset zero in program bank $08. |
| `03:CB40` | `0D D5` | `06` | `06:D50D` | `03:CB3F` | Logical X words. DB $06 assumed from setup at $00:8038 and $08:800D. |
| `04:DD9E` | `7C F1` | `06` | `06:F17C` | `04:DD9D` | Initial Y words. DB $06 assumed from setup at $00:8038 and $08:800D. |
| `03:CB81` | `03 D5` | `06` | `06:D503` | `03:CB80` | Descriptor with zero signed offsets and half extents 15 and 32. DB $06 assumed from setup at $00:8038 and $08:800D. |
| `08:DABA` | `A4 F3` | `06` | `06:F3A4` | `08:DAB9` | Relative response directory. DB $06 assumed from setup at $00:8038 and $08:800D. |
| `08:DAD5` | `A4 F3` | `06` | `06:F3A4` | `08:DAD4` | Same base with row displacement and weapon column added. DB $06 assumed from setup at $00:8038 and $08:800D. |
| `2A:A830` | `24 DE` | `04` | `04:DE24` | `2A:A82F` | Stage-relative directory. DB $04 is explicit. |
| `2A:A834` | `24 DE` | `04` | `04:DE24` | `2A:A833` | Read the selected recipe word. DB $04 is explicit. |
| `04:DE64` | `B2 E5` | `04` | `04:E5B2` | `2A:A833` | Intact, alternating relative sources $5A/$5E. Four commands with control $84 and a zero terminator at $E5CF. |
| `04:DE66` | `D0 E5` | `04` | `04:E5D0` | `2A:A833` | Damaged, alternating $44/$48. Four commands with control $84 and a zero terminator at $E5ED. |
| `04:DE68` | `EE E5` | `04` | `04:E5EE` | `2A:A833` | Replacement, relative source $2E for every row. Four commands with control $84 and a zero terminator at $E60B. |
| `80:FD9B` | `1F CB 03` | encoded | `03:CB1F` | `80:FD9A` | The full operand selects $03:CB1F and fixes the program bank of every local CD05 call. |
| `03:CB2D` | `41 CD` | `03` | `03:CD41` | `03:CB2C` | The duplicate guard compares the two-byte ID and selector pair and returns M8/X8. |
| `03:CB59` | `4B DB 00` | encoded | `00:DB4B` | `03:CB58` | Release the placement marker and clear the current slot. No map update is issued. |
| `03:CB5D` | `22 DA 00` | encoded | `00:DA22` | `03:CB5C` | $00:DA22 sets main state two and type 3 defaults, restoring byte A at $00:DA4E. |
| `03:CB8E` | `05 CD` | `03` | `03:CD05` | `03:CB8D` | The first update installs the map at the logical position before the program starts. |
| `03:CB97` | `90 C6 08` | encoded | `08:C690` | `03:CB96` | Initialize sequence zero even on reentry with a nonzero map state. |
| `03:CB9B` | `1C CD` | `03` | `03:CD1C` | `03:CB9A` | The adjacent CD1C service uses the saved placement, unlike the current coordinates used by CD05. |
| `03:CBB8` | `19 D9 00` | encoded | `00:D919` | `03:CBB7` | Apply acceleration and motion before terrain resolution. |
| `03:CBBC` | `5E CD 08` | encoded | `08:CD5E` | `03:CBBB` | Recompute terrain contacts. PHP and PLP preserve the entry widths. |
| `03:CBCA` | `9A D7 08` | encoded | `08:D79A` | `03:CBC9` | The common scan returns zero, a surviving response or a negative depletion response in byte A. |
| `03:CBD5` | `1E 85 00` | encoded | `00:851E` | `03:CBD4` | Post the impact request. |
| `03:CBD9` | `AB CC` | `03` | `03:CCAB` | `03:CBD8` | Try up to six small effects. This returns M8/X8 even on allocation failure. |
| `03:CBEB` | `05 CD` | `03` | `03:CD05` | `03:CBEA` | Apply the new state before testing for destruction, including the transition to two. |
| `03:CBF8` | `90 C6 08` | encoded | `08:C690` | `03:CBF7` | Pass the surviving state as program selector. PLP at $08:C6D9 restores M8/X8. |
| `03:CC09` | `05 CD` | `03` | `03:CD05` | `03:CC08` | Pass constant two at the current integer position. The shared damage byte remains unchanged. |
| `03:CC10` | `34 D8 00` | encoded | `00:D834` | `03:CC0F` | Use the wide camera submission service. |
| `03:CC18` | `19 D9 00` | encoded | `00:D919` | `03:CC17` | Integrate first. This update can move farther than the subsequently clamped speed. |
| `03:CC2E` | `5E CD 08` | encoded | `08:CD5E` | `03:CC2D` | Resolve terrain after movement. |
| `03:CC4C` | `05 CD` | `03` | `03:CD05` | `03:CC4B` | Apply the saved state at the new Y. This does not refer to the placement coordinates. |
| `03:CC51` | `1E 85 00` | encoded | `00:851E` | `03:CC50` | Request the landing cue. |
| `03:CC5E` | `65 D8 08` | encoded | `08:D865` | `03:CC5D` | Check overlap with $0CC8 through the shared descriptor service. |
| `03:CC66` | `9A D7 08` | encoded | `08:D79A` | `03:CC65` | Otherwise check weapons as on the supported path. |
| `03:CC70` | `1E 85 00` | encoded | `00:851E` | `03:CC6F` | Request impact feedback. |
| `03:CC74` | `AB CC` | `03` | `03:CCAB` | `03:CC73` | Try the same six effects. |
| `03:CC8A` | `90 C6 08` | encoded | `08:C690` | `03:CC89` | A surviving airborne transition updates the program only. |
| `03:CC9B` | `34 D8 00` | encoded | `00:D834` | `03:CC9A` | The wide camera service runs independently of map replacement. |
| `03:CCA1` | `05 CD` | `03` | `03:CD05` | `03:CCA0` | Always pass two. Reading the shared byte here would instead produce $FF. |
| `03:CCA4` | `F0 E0 08` | encoded | `08:E0F0` | `03:CCA3` | Post a cue and try an effect at the block center. The service saves status, restoring it at $08:E0EE. |
| `03:CCA8` | `4B DB 00` | encoded | `00:DB4B` | `03:CCA7` | State six enters here directly. $00:DB4B clears the placement marker and actor words, leaving the shared damage and Y arrays intact. It returns M8/X16. |
| `03:CCB4` | `97 DA 00` | encoded | `00:DA97` | `03:CCB3` | Allocate a small object. The allocator returns M8/X16. |
| `03:CD18` | `11 A8 2A` | encoded | `2A:A811` | `03:CD17` | Long call with M8/X8. The service saves status before touching flags and restores DB, D and P. Treat A, X and Y as consumed. |
| `04:DD7C` | `4A DE 08` | encoded | `08:DE4A` | `04:DD7B` | Check for a duplicate through Y. |
| `04:DD84` | `4B DB 00` | encoded | `00:DB4B` | `04:DD83` | Release the redundant instance. |
| `2A:A84C` | `EB A8` | `2A` | `2A:A8EB` | `2A:A84B` | An empty program restores the saved registers immediately. |
| `2A:A8B4` | `28 CC 08` | encoded | `08:CC28` | `2A:A8B3` | Convert primary map coordinates to a byte index using the directory at $7E:E800. |
| `2A:A8BA` | `2C CC 08` | encoded | `08:CC2C` | `2A:A8B9` | Use the alternate directory at $7E:EC00. |
| `2A:A8C9` | `EF A8` | `2A` | `2A:A8EF` | `2A:A8C8` | Accumulate display work only after the write. |
| `2A:A8E6` | `5A A9` | `2A` | `2A:A95A` | `2A:A8E5` | Submit the accepted run and preserve the command offset. |
| `2A:A8E9` | `67 A8` | `2A` | `2A:A867` | `2A:A8E8` | Reset per-command counters. |
| `08:CC29` | `3C CC` | `08` | `08:CC3C` | `08:CC28` | Select the first screen directory and return via RTL. |
| `08:CC2D` | `30 CC` | `08` | `08:CC30` | `08:CC2C` | Select the second screen directory and return via RTL. |
| `2A:A8F0` | `09 A9` | `2A` | `2A:A909` | `2A:A8EF` | Compare the current cell with camera bounds. |
| `2A:A906` | `19 AB` | `2A` | `2A:AB19` | `2A:A905` | Compute the initial display destination. |
| `2A:A961` | `84 A9` | `2A` | `2A:A984` | `2A:A960` | Test row boundary crossing. Carry clear requests two segments. |
| `2A:A968` | `E9 A9` | `2A` | `2A:A9E9` | `2A:A967` | Test column wrapping. |
| `2A:A96D` | `43 AA` | `2A` | `2A:AA43` | `2A:A96C` | Queue the wrapped part first and recover the initial destination, source and count. |
| `2A:A980` | `43 AA` | `2A` | `2A:AA43` | `2A:A97F` | Queue the initial or unsplit part. The service at AA43 advances $00A6 and exits in word mode at AACA. |
| `08:D7BC` | `65 D8 08` | encoded | `08:D865` | `08:D7BB` | Check both descriptors and return carry set for overlap. |
| `08:D7C2` | `9B DA` | `08` | `08:DA9B` | `08:D7C1` | Tail transfer in bank $08 with A8 and X16. |
| `08:DAFA` | `1E 85 00` | encoded | `00:851E` | `08:DAF9` | Extra feedback for $19 and $1A. |
| `08:DB0E` | `1E 85 00` | encoded | `00:851E` | `08:DB0D` | Request ordinary hit feedback. |
| `08:DB5E` | `91 E1 08` | encoded | `08:E191` | `08:DB5D` | Preserve the word weapon index across contact coordinate calculation. |
| `08:DB9F` | `1E 85 00` | encoded | `00:851E` | `08:DB9E` | Post response feedback. |
| `02:B020` | `5C CB 08` | encoded | `08:CB5C` | `02:B01F` | The alternate B01D entry samples terrain. Either masked value $0E or $0D also selects conversion. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D21B

Select the type 3 actor in the bank $80 mirror.

```asm
; Source    M   X   Instruction       Interpretation
80:D21B  16   8   SEP #$20          ; The normal path saves word positions at D211. The restricted call at D1F1 enters with byte A. D1C7 and D1E9 both select byte indexes.
80:D21D   8   8   LDA #$80
80:D21F   8   8   TRB $0E           ; Clear the high camera flag.
80:D221   8   8   LDA $0A           ; Read the type 3 ID.
80:D223   8   8   ASL A
80:D224   8   8   TAX
80:D225   8   8   JMP ($FB8E,X)     ; Twice $40 selects the word at $80:FC0E.
```

### 80:FD9A

Bridge to the ice block in bank $03.

```asm
; Source    M   X   Instruction       Interpretation
80:FD9A   8   8   JSL $03CB1F       ; The full operand selects $03:CB1F and fixes the program bank of every local CD05 call.
80:FD9E   8   8   RTS               ; The marker-aware release can return M8/X16. RTS does not use operand widths.
```

### 03:CB1F

Dispatch the block main state.

```asm
; Source    M   X   Instruction       Interpretation
03:CB1F   8   8   LDX $01           ; The even state byte is an offset into four bank $03 words.
03:CB21   8   8   JMP ($CB24,X)     ; Select setup, active, destructive retirement or distance retirement.
```

### 03:CB2C

Reject duplicates and distinguish placed from active coordinates.

```asm
; Source    M   X   Instruction       Interpretation
03:CB2C   8   8   JSR $CD41         ; The duplicate guard compares the two-byte ID and selector pair and returns M8/X8.
03:CB2F   8   8   BNE $03:CB58      ; A duplicate returns with Z clear and releases its own placement.
03:CB31   8   8   LDA $0B
03:CB33   8   8   ASL A             ; Double the logical selector for the coordinate words.
03:CB34   8   8   TAX
03:CB35   8   8   REP #$20
03:CB37  16   8   LDA $05
03:CB39  16   8   STA $35           ; Save original placement X for distance tests.
03:CB3B  16   8   LDA $08
03:CB3D  16   8   STA $37           ; Save original placement Y separately.
03:CB3F  16   8   LDA $D50D,X       ; Read the fixed logical X through the inherited data bank.
03:CB42  16   8   STA $05           ; Replace the current integer X.
03:CB44  16   8   LDA $7FCDB0,X     ; Read the persisted integer Y at twice the selector.
03:CB48  16   8   STA $08           ; Replace integer Y. Neither fractional byte is written here.
03:CB4A  16   8   STZ $1A           ; Clear horizontal and vertical speed words.
03:CB4C  16   8   STZ $1C
03:CB4E  16   8   SEP #$20
```

### 03:CB50

Test the shared damage state.

```asm
; Source    M   X   Instruction       Interpretation
03:CB50   8   8   LDX $0B
03:CB52   8   8   LDA $7FCD90,X     ; Now use the undoubled logical selector.
03:CB56   8   8   BPL $03:CB5C      ; A nonnegative byte permits setup. A negative byte such as $FF suppresses the actor.
03:CB58   8   8   JML $00DB4B       ; Release the placement marker and clear the current slot. No map update is issued.
```

### 03:CB5C

Configure contact and motion defaults.

```asm
; Source    M   X   Instruction       Interpretation
03:CB5C   8   8   JSL $00DA22       ; $00:DA22 sets main state two and type 3 defaults, restoring byte A at $00:DA4E.
03:CB60   8   8   LDA #$15
03:CB62   8   8   STA $28           ; Choose response row $15.
03:CB64   8   8   LDA #$04
03:CB66   8   8   STA $12           ; Set camera priority offset four.
03:CB68   8   8   LDA #$08
03:CB6A   8   8   STA $27           ; Initialize eight health units per damage stage.
03:CB6C   8   8   LDA #$FF
03:CB6E   8   8   STA $26           ; Set contact damage byte $FF.
03:CB70   8   8   LDA $11
03:CB72   8   8   STA $34           ; Keep the default attributes for the active-state merge.
03:CB74   8   8   LDA #$40
03:CB76   8   8   STA $1E           ; Set vertical acceleration to $40 raw units and clear horizontal acceleration.
03:CB78   8   8   STZ $1F
03:CB7A   8   8   LDA $0B
03:CB7C   8   8   ASL A
03:CB7D   8   8   TAX
03:CB7E   8   8   REP #$20
03:CB80  16   8   LDA #$D503
03:CB83  16   8   STA $20           ; Use descriptor $D503, independent of the selector.
03:CB85  16   8   SEP #$20
```

### 03:CB87

Install the persisted map state on admission.

```asm
; Source    M   X   Instruction       Interpretation
03:CB87   8   8   LDX $0B
03:CB89   8   8   LDA $7FCD90,X     ; Pass the current damage byte in A.
03:CB8D   8   8   JSR $CD05         ; The first update installs the map at the logical position before the program starts.
03:CB90   8   8   STZ $02           ; Discard the result, clear both subordinate states and choose program zero.
03:CB92   8   8   STZ $03
03:CB94   8   8   LDA #$00
03:CB96   8   8   JML $08C690       ; Initialize sequence zero even on reentry with a nonzero map state.
```

### 03:CB9A

Gate active behavior by the original placement.

```asm
; Source    M   X   Instruction       Interpretation
03:CB9A   8   8   JSR $CD1C         ; The adjacent CD1C service uses the saved placement, unlike the current coordinates used by CD05.
03:CB9D   8   8   BCC $03:CBA4      ; Carry clear means both axis distances are below 256.
03:CB9F   8   8   LDA #$06
03:CBA1   8   8   STA $01           ; Select main offset six for the next dispatch. This exit never requests recipe two.
03:CBA3   8   8   RTL
```

### 03:CBA4

Dispatch terrain behavior.

```asm
; Source    M   X   Instruction       Interpretation
03:CBA4   8   8   LDA $34
03:CBA6   8   8   TSB $11           ; Reapply saved attribute bits.
03:CBA8   8   8   LDX $02
03:CBAA   8   8   JMP ($CBAD,X)     ; Use +$02 directly. Offset zero checks support and two handles falling.
```

### 03:CBB1

Test support before resolving weapon damage.

```asm
; Source    M   X   Instruction       Interpretation
03:CBB1   8   8   STZ $2F           ; Clear the local terrain option.
03:CBB3   8   8   LDA #$01
03:CBB5   8   8   STA $0E           ; Force camera eligibility for the weapon check.
03:CBB7   8   8   JSL $00D919       ; Apply acceleration and motion before terrain resolution.
03:CBBB   8   8   JSL $08CD5E       ; Recompute terrain contacts. PHP and PLP preserve the entry widths.
03:CBBF   8   8   LDA $2B
03:CBC1   8   8   BIT #$04
03:CBC3   8   8   BEQ $03:CC06      ; No floor bit branches to the temporary map replacement.
03:CBC5   8   8   STZ $1C           ; Clear both vertical speed bytes while supported.
03:CBC7   8   8   STZ $1D
03:CBC9   8   8   JSL $08D79A       ; The common scan returns zero, a surviving response or a negative depletion response in byte A.
03:CBCD   8   8   BEQ $03:CBD1      ; Return on zero.
03:CBCF   8   8   BMI $03:CBD2      ; Only a negative result enters the supported damage transition.
03:CBD1   8   8   RTL
```

### 03:CBD2

Commit a supported damage transition immediately.

```asm
; Source    M   X   Instruction       Interpretation
03:CBD2   8   8   LDA #$2C
03:CBD4   8   8   JSL $00851E       ; Post the impact request.
03:CBD8   8   8   JSR $CCAB         ; Try up to six small effects. This returns M8/X8 even on allocation failure.
03:CBDB   8   8   LDA #$08
03:CBDD   8   8   STA $27           ; Reset health to eight before updating the damage stage.
03:CBDF   8   8   LDX $0B
03:CBE1   8   8   LDA $7FCD90,X
03:CBE5   8   8   INC A             ; Increment the persisted state in A.
03:CBE6   8   8   STA $7FCD90,X     ; Store the incremented byte. STA leaves the value in A for the helper.
03:CBEA   8   8   JSR $CD05         ; Apply the new state before testing for destruction, including the transition to two.
03:CBED   8   8   LDX $0B           ; Reload X because the map helper uses the index registers.
03:CBEF   8   8   LDA $7FCD90,X     ; Reload the state from WRAM. The helper does not return the recipe in A.
03:CBF3   8   8   CMP #$02
03:CBF5   8   8   BEQ $03:CBFB      ; Only exact equality to two takes the destructive branch.
03:CBF7   8   8   JML $08C690       ; Pass the surviving state as program selector. PLP at $08:C6D9 restores M8/X8.
```

### 03:CBFB

Persist destruction after applying recipe two.

```asm
; Source    M   X   Instruction       Interpretation
03:CBFB   8   8   LDA #$FF
03:CBFD   8   8   STA $7FCD90,X     ; Replace the stored two with the negative sentinel $FF.
03:CC01   8   8   LDA #$04
03:CC03   8   8   STA $01           ; Set main offset four. This schedules a second recipe-two call on the next admitted update.
03:CC05   8   8   RTL
```

### 03:CC06

Replace the supported footprint when falling begins.

```asm
; Source    M   X   Instruction       Interpretation
03:CC06   8   8   LDA #$02
03:CC08   8   8   JSR $CD05         ; Pass constant two at the current integer position. The shared damage byte remains unchanged.
03:CC0B   8   8   LDA #$02          ; Reload two explicitly because A was consumed.
03:CC0D   8   8   STA $02           ; Set falling state two.
03:CC0F   8   8   JML $00D834       ; Use the wide camera submission service.
```

### 03:CC13

Apply falling motion and cap the stored vertical speed.

```asm
; Source    M   X   Instruction       Interpretation
03:CC13   8   8   LDA #$01
03:CC15   8   8   STA $2F           ; Set the terrain option for falling.
03:CC17   8   8   JSL $00D919       ; Integrate first. This update can move farther than the subsequently clamped speed.
03:CC1B   8   8   REP #$20
03:CC1D  16   8   LDA $1C
03:CC1F  16   8   BPL $03:CC2B      ; Nonnegative upward speeds bypass the clamp.
03:CC21  16   8   CMP #$FC00
03:CC24  16   8   BCS $03:CC2B      ; Keep negative velocities no more negative than $FC00.
03:CC26  16   8   LDA #$FC00
03:CC29  16   8   STA $1C           ; Clamp the stored word to minus four pixels per update.
03:CC2B  16   8   SEP #$20
03:CC2D   8   8   JSL $08CD5E       ; Resolve terrain after movement.
03:CC31   8   8   LDA $2B
03:CC33   8   8   BIT #$04
03:CC35   8   8   BEQ $03:CC58      ; A missing floor bit takes the airborne contact checks.
```

### 03:CC37

Restore the damage-dependent footprint after landing.

```asm
; Source    M   X   Instruction       Interpretation
03:CC37   8   8   LDA $0B
03:CC39   8   8   ASL A             ; Scale the selector for the persisted Y word.
03:CC3A   8   8   TAX
03:CC3B   8   8   REP #$20
03:CC3D  16   8   LDA $08
03:CC3F  16   8   STA $7FCDB0,X     ; Save current whole Y after contact resolution.
03:CC43  16   8   SEP #$20
03:CC45   8   8   LDX $0B           ; Switch back to the single-byte index.
03:CC47   8   8   LDA $7FCD90,X     ; Retrieve damage state without incrementing it.
03:CC4B   8   8   JSR $CD05         ; Apply the saved state at the new Y. This does not refer to the placement coordinates.
03:CC4E   8   8   LDA #$22
03:CC50   8   8   JSL $00851E       ; Request the landing cue.
03:CC54   8   8   STZ $02           ; Return to supported substate zero.
03:CC56   8   8   BRA $03:CC9A      ; Skip airborne damage handling and submit to the camera.
```

### 03:CC58

Test the secondary contact record before airborne weapon damage.

```asm
; Source    M   X   Instruction       Interpretation
03:CC58   8   8   REP #$10          ; Use a word index for the second contact base.
03:CC5A   8  16   LDX #$0CC8
03:CC5D   8  16   JSL $08D865       ; Check overlap with $0CC8 through the shared descriptor service.
03:CC61   8  16   SEP #$10          ; Restore byte X without changing carry.
03:CC63   8   8   BCS $03:CC6D      ; Carry set advances damage directly without the weapon scan.
03:CC65   8   8   JSL $08D79A       ; Otherwise check weapons as on the supported path.
03:CC69   8   8   BEQ $03:CC9A      ; Zero and positive results submit to the camera without advancing damage.
03:CC6B   8   8   BPL $03:CC9A
```

### 03:CC6D

Persist airborne damage without stamping the map.

```asm
; Source    M   X   Instruction       Interpretation
03:CC6D   8   8   LDA #$2C
03:CC6F   8   8   JSL $00851E       ; Request impact feedback.
03:CC73   8   8   JSR $CCAB         ; Try the same six effects.
03:CC76   8   8   LDA #$08
03:CC78   8   8   STA $27           ; Restore eight health units.
03:CC7A   8   8   LDX $0B
03:CC7C   8   8   LDA $7FCD90,X
03:CC80   8   8   INC A
03:CC81   8   8   STA $7FCD90,X     ; Write the incremented state. There is no CD05 call here.
03:CC85   8   8   CMP #$02
03:CC87   8   8   BEQ $03:CC8F      ; A second depletion schedules destructive retirement.
03:CC89   8   8   JSL $08C690       ; A surviving airborne transition updates the program only.
03:CC8D   8   8   BRA $03:CC9A
```

### 03:CC8F

Mark airborne destruction.

```asm
; Source    M   X   Instruction       Interpretation
03:CC8F   8   8   LDA #$FF
03:CC91   8   8   STA $7FCD90,X     ; Persist the negative sentinel.
03:CC95   8   8   LDA #$04
03:CC97   8   8   STA $01           ; Set main state four for the later replacement and release.
03:CC99   8   8   RTL
```

### 03:CC9A

Submit a still-active falling object.

```asm
; Source    M   X   Instruction       Interpretation
03:CC9A   8   8   JML $00D834       ; The wide camera service runs independently of map replacement.
```

### 03:CC9E

Apply the terminal replacement and request an effect.

```asm
; Source    M   X   Instruction       Interpretation
03:CC9E   8   8   LDA #$02
03:CCA0   8   8   JSR $CD05         ; Always pass two. Reading the shared byte here would instead produce $FF.
03:CCA3   8   8   JSL $08E0F0       ; Post a cue and try an effect at the block center. The service saves status, restoring it at $08:E0EE.
```

### 03:CCA7

Release on destruction or distance.

```asm
; Source    M   X   Instruction       Interpretation
03:CCA7   8   8   JML $00DB4B       ; State six enters here directly. $00:DB4B clears the placement marker and actor words, leaving the shared damage and Y arrays intact. It returns M8/X16.
```

### 03:CCAB

Generate the two rows of impact effects.

```asm
; Source    M   X   Instruction       Interpretation
03:CCAB   8   8   SEP #$20
03:CCAD   8   8   REP #$10          ; Use word X for type 1 slots.
03:CCAF   8  16   LDA #$05
03:CCB1   8  16   STA $33           ; Count down from five through zero.
03:CCB3   8  16   JSL $00DA97       ; Allocate a small object. The allocator returns M8/X16.
03:CCB7   8  16   BNE $03:CD02      ; Failure exits immediately without undoing earlier allocations or cancelling damage.
03:CCB9   8  16   INC $0000,X
03:CCBC   8  16   LDA #$2B
03:CCBE   8  16   STA $000A,X       ; Set small-object selector $2B.
03:CCC1   8  16   LDA $33
03:CCC3   8  16   CMP #$03
03:CCC5   8  16   BCC $03:CCCA      ; Subtract three for the upper counter range.
03:CCC7   8  16   SEC
03:CCC8   8  16   SBC #$03
03:CCCA   8  16   CLC
03:CCCB   8  16   ADC #$EF
03:CCCD   8  16   STA $000B,X       ; The parameter sequence is $F1, $F0, $EF, repeated once.
03:CCD0   8  16   LDA $11
03:CCD2   8  16   AND #$F1
03:CCD4   8  16   STA $0011,X       ; Pass attributes with bits one through three cleared.
03:CCD7   8  16   REP #$20
```

### 03:CCD9

Place the second trio above the block.

```asm
; Source    M   X   Instruction       Interpretation
03:CCD9  16  16   LDA $05
03:CCDB  16  16   STA $0005,X       ; Copy the integer X word.
03:CCDE  16  16   LDA $33
03:CCE0  16  16   AND #$00FF
03:CCE3  16  16   CMP #$0003
03:CCE6  16  16   BCS $03:CCF0      ; Counters five through three take the positive Y branch.
03:CCE8  16  16   LDA $08
03:CCEA  16  16   SEC
03:CCEB  16  16   SBC #$0010        ; The remaining three use Y minus 16.
03:CCEE  16  16   BRA $03:CCF6
```

### 03:CCF0

Place the first trio below and complete the loop.

```asm
; Source    M   X   Instruction       Interpretation
03:CCF0  16  16   LDA $08
03:CCF2  16  16   CLC
03:CCF3  16  16   ADC #$0010        ; Add sixteen to Y for the first trio.
03:CCF6  16  16   STA $0008,X
03:CCF9  16  16   STZ $000C,X       ; Clear the child event pointer.
03:CCFC  16  16   SEP #$20
03:CCFE   8  16   DEC $33
03:CD00   8  16   BPL $03:CCB3      ; Use signed byte underflow to stop after the sixth allocation.
03:CD02   8  16   SEP #$10          ; Both loop completion and allocation failure enter with M8/X16. Restore byte indexes.
03:CD04   8   8   RTS
```

### 03:CD05

Apply a map recipe at the current whole-pixel coordinates.

```asm
; Source    M   X   Instruction       Interpretation
03:CD05   8   8   SEP #$20          ; All five local callers enter with byte A and indexes. DB still maps low WRAM and D points at the block.
03:CD07   8   8   PHA               ; Preserve exactly one byte of A. This is the recipe selector, separate from the persistent-array index at +$0B.
03:CD08   8   8   REP #$20
03:CD0A  16   8   LDA $05           ; Load integer X, omitting +$04.
03:CD0C  16   8   STA $002C         ; Write absolute $002C. D is the current block, so +$2C is a separate field.
03:CD0F  16   8   LDA $08           ; Load integer Y, omitting +$07.
03:CD11  16   8   STA $002E         ; Publish Y at absolute $002E.
03:CD14  16   8   SEP #$20
03:CD16   8   8   PLA               ; Restore the byte argument and set N/Z from it. The wrapper has kept input C/V.
03:CD17   8   8   JSL $2AA811       ; Long call with M8/X8. The service saves status before touching flags and restores DB, D and P. Treat A, X and Y as consumed.
03:CD1B   8   8   RTS               ; Return locally with M8/X8 and selector N/Z. Carry is inherited, so there is no success flag.
```

### 03:CD1C

Measure placement-to-player distances independently of the map origin.

```asm
; Source    M   X   Instruction       Interpretation
03:CD1C   8   8   REP #$20
03:CD1E  16   8   LDA $09DD
03:CD21  16   8   SEC
03:CD22  16   8   SBC $35           ; Subtract saved X from player X in a word.
03:CD24  16   8   BPL $03:CD2A      ; Negate the word on negative differences.
03:CD26  16   8   EOR #$FFFF
03:CD29  16   8   INC A
03:CD2A  16   8   CMP #$0100
03:CD2D  16   8   BCS $03:CD3E      ; At least 256 skips the Y test and preserves carry set.
03:CD2F  16   8   LDA $09E0
03:CD32  16   8   SEC
03:CD33  16   8   SBC $37           ; Use saved Y even after landing elsewhere.
03:CD35  16   8   BPL $03:CD3B
03:CD37  16   8   EOR #$FFFF
03:CD3A  16   8   INC A
03:CD3B  16   8   CMP #$0100
03:CD3E  16   8   SEP #$20          ; Restore byte A, preserving carry from the last comparison.
03:CD40   8   8   RTS
```

### 03:CD41

Reject a second slot holding the same logical block.

```asm
; Source    M   X   Instruction       Interpretation
03:CD41   8   8   REP #$30
03:CD43  16  16   TDC
03:CD44  16  16   STA $0000         ; Save the current D in absolute scratch.
03:CD47  16  16   LDX #$0D18
03:CD4A  16  16   LDY #$000F        ; Scan fifteen slots starting at $0D18.
03:CD4D  16  16   CPX $0000
03:CD50  16  16   BEQ $03:CD5E      ; Exclude self.
03:CD52  16  16   LDA $0000,X
03:CD55  16  16   BEQ $03:CD5E      ; Ignore a zero first word.
03:CD57  16  16   LDA $0A
03:CD59  16  16   CMP $000A,X       ; Compare ID and selector in one word.
03:CD5C  16  16   BEQ $03:CD6A      ; An exact match fails the guard.
03:CD5E  16  16   TXA
03:CD5F  16  16   CLC
03:CD60  16  16   ADC #$0040        ; Advance by $40 bytes per slot.
03:CD63  16  16   TAX
03:CD64  16  16   DEY
03:CD65  16  16   BNE $03:CD4D
03:CD67  16  16   SEP #$32          ; Set Z explicitly and return with both widths eight.
03:CD69   8   8   RTS
```

### 03:CD6A

Report a duplicate.

```asm
; Source    M   X   Instruction       Interpretation
03:CD6A  16  16   SEP #$30
03:CD6C   8   8   REP #$02          ; Force Z clear before returning with byte registers.
03:CD6E   8   8   RTS
```

### 04:DD8C

Initialize the shared arrays in the separate type 2 event $11.

```asm
; Source    M   X   Instruction       Interpretation
04:DD8C   8   8   SEP #$30
04:DD8E   8   8   LDX #$11
04:DD90   8   8   LDA #$00
04:DD92   8   8   STA $7FCD90,X     ; Fill eighteen single-byte damage states with zero in descending order.
04:DD96   8   8   DEX
04:DD97   8   8   BPL $04:DD92
04:DD99   8   8   REP #$20
04:DD9B  16   8   LDX #$22
04:DD9D  16   8   LDA $F17C,X       ; Read eighteen Y words from assumed DB $06.
04:DDA0  16   8   STA $7FCDB0,X     ; Save these at even offsets $22 through zero.
04:DDA4  16   8   DEX
04:DDA5  16   8   DEX
04:DDA6  16   8   BPL $04:DD9D
04:DDA8  16   8   SEP #$30
04:DDAA   8   8   LDA #$04
04:DDAC   8   8   STA $01           ; Move the initializer itself to state four.
04:DDAE   8   8   RTL
```

### 04:DD70

Dispatch the independent array initializer.

```asm
; Source    M   X   Instruction       Interpretation
04:DD70   8   8   LDX $01
04:DD72   8   8   JMP ($DD75,X)     ; Use the even state offset.
```

### 04:DD7B

Filter initializer instances.

```asm
; Source    M   X   Instruction       Interpretation
04:DD7B   8   8   JSL $08DE4A       ; Check for a duplicate through Y.
04:DD7F   8   8   CPY #$00
04:DD81   8   8   BEQ $04:DD87
04:DD83   8   8   JML $00DB4B       ; Release the redundant instance.
```

### 04:DD87

Schedule array setup.

```asm
; Source    M   X   Instruction       Interpretation
04:DD87   8   8   LDA #$02
04:DD89   8   8   STA $01           ; Run initialization on the next admitted pass.
04:DD8B   8   8   RTL
```

### 04:DDAF

Hold the initialized state.

```asm
; Source    M   X   Instruction       Interpretation
04:DDAF   8   8   RTL               ; Leave both arrays intact.
```

### 00:DB4B

Release a slot and its optional placement marker.

```asm
; Source    M   X   Instruction       Interpretation
00:DB4B   8   8   SEP #$20
00:DB4D   8   8   REP #$10
00:DB4F   8  16   LDX $0C
00:DB51   8  16   BEQ $00:DB5C      ; Skip a null event address.
00:DB53   8  16   PHB
00:DB54   8  16   LDA #$7E
00:DB56   8  16   PHA
00:DB57   8  16   PLB
00:DB58   8  16   STZ $0000,X       ; Clear the byte at bank $7E and the saved index.
00:DB5B   8  16   PLB
00:DB5C   8  16   REP #$20
00:DB5E  16  16   STZ $00           ; Clear the first two words and the word at +$0E.
00:DB60  16  16   STZ $02
00:DB62  16  16   STZ $0E
00:DB64  16  16   SEP #$20          ; Leave indexes wide and restore byte A.
00:DB66   8  16   RTL
```

### 2A:A811

Compute a stage-specific recipe address.

```asm
; Source    M   X   Instruction       Interpretation
2A:A811   8   8   PHP               ; Save P including the flags left by PLA.
2A:A812   8   8   SEP #$30
2A:A814   8   8   XBA
2A:A815   8   8   LDA #$00
2A:A817   8   8   XBA
2A:A818   8   8   ASL A             ; Double the byte selector into eight-bit Y after clearing hidden B. Bit seven is lost.
2A:A819   8   8   TAY
2A:A81A   8   8   PHD
2A:A81B   8   8   PHB
2A:A81C   8   8   LDA #$04
2A:A81E   8   8   PHA
2A:A81F   8   8   PLB               ; Set DB explicitly to $04.
2A:A820   8   8   PEA $0000
2A:A823   8   8   PLD               ; Set D to zero, making direct offsets global scratch.
2A:A824   8   8   REP #$31          ; Select word A and indexes and clear carry.
2A:A826  16  16   LDA $1FAD
2A:A829  16  16   AND #$00FF
2A:A82C  16  16   ASL A             ; Double the masked stage byte. Carry must now be clear.
2A:A82D  16  16   TAX
2A:A82E  16  16   TYA
2A:A82F  16  16   ADC $DE24,X       ; Add twice the recipe index to the relative directory offset. Stage six reads $0040 at $04:DE30.
2A:A832  16  16   TAX
2A:A833  16  16   LDA $DE24,X       ; Read a word at base plus the resulting offset. Entries $04:DE64..DE69 resolve recipes zero through two.
2A:A836  16  16   STA $20           ; Save a DB-relative program pointer.
2A:A838  16  16   LDX #$5000
2A:A83B  16  16   STX $1FDE         ; Default to the primary display base.
2A:A83E  16  16   LDX $09C5
2A:A841  16  16   STX $1FEA
2A:A844  16  16   LDX #$0000
2A:A847  16  16   LDA ($20)
2A:A849  16  16   BNE $2A:A84E      ; The initial zero test spans the header and first command.
2A:A84B  16  16   JMP $A8EB         ; An empty program restores the saved registers immediately.
```

### 2A:A84E

Select the map and read each seven-byte command.

```asm
; Source    M   X   Instruction       Interpretation
2A:A84E  16  16   LSR A
2A:A84F  16  16   BCS $2A:A860      ; Header bit zero set keeps the primary map, including every reviewed ice recipe.
2A:A851  16  16   LDX #$5800
2A:A854  16  16   STX $1FDE
2A:A857  16  16   LDX $09C8
2A:A85A  16  16   STX $1FEA
2A:A85D  16  16   LDX #$7E00        ; The alternate map adds $7E00 to the byte index and uses display base $5800.
2A:A860  16  16   STX $28
2A:A862  16  16   LDY #$0001        ; Skip the one-byte header.
2A:A865  16  16   REP #$20
2A:A867  16  16   STZ $1FE2         ; Clear the first-accepted marker and accepted count for this command.
2A:A86A  16  16   STZ $1FE0
2A:A86D  16  16   LDX #$0020
2A:A870  16  16   STZ $1FE6
2A:A873  16  16   LDA ($20),Y
2A:A875  16  16   AND #$007F
2A:A878  16  16   BEQ $2A:A8EB      ; A control byte with bits zero through six clear ends the program.
2A:A87A  16  16   LSR A
2A:A87B  16  16   BCC $2A:A886      ; Low bit clear selects a row. Set selects a column, display step one and coordinate offset two.
2A:A87D  16  16   LDX #$0001
2A:A880  16  16   INC $1FE6
2A:A883  16  16   INC $1FE6
2A:A886  16  16   STX $08
2A:A888  16  16   STA $0A           ; Bits one through six hold the number of word writes. The loop writes before decrementing.
2A:A88A  16  16   LDA ($20),Y
2A:A88C  16  16   AND #$0081
2A:A88F  16  16   STA $1FE4         ; Retain direction and high flag separately.
2A:A892  16  16   INY
2A:A893  16  16   LDA ($20),Y
2A:A895  16  16   CLC
2A:A896  16  16   ADC $2C           ; Add the signed displacement at command +1 to absolute block X modulo 65536.
2A:A898  16  16   STA $00
2A:A89A  16  16   INY
2A:A89B  16  16   INY
2A:A89C  16  16   LDA ($20),Y
2A:A89E  16  16   CLC
2A:A89F  16  16   ADC $2E           ; Repeat for Y with the word at +3.
2A:A8A1  16  16   STA $02
2A:A8A3  16  16   INY
2A:A8A4  16  16   INY
2A:A8A5  16  16   LDA ($20),Y
2A:A8A7  16  16   CLC
2A:A8A8  16  16   ADC $20           ; Compute the source as program base plus the relative word at +5.
2A:A8AA  16  16   STA $24
2A:A8AC  16  16   INY
2A:A8AD  16  16   INY
2A:A8AE  16  16   PHY               ; Save the next command offset across each screen lookup.
2A:A8AF  16  16   LDA $28
2A:A8B1  16  16   BNE $2A:A8B9      ; Nonzero map bias selects the alternate resolver.
2A:A8B3  16  16   JSL $08CC28       ; Convert primary map coordinates to a byte index using the directory at $7E:E800.
2A:A8B7  16  16   BRA $2A:A8BD
```

### 2A:A8B9

Write each map cell before testing display bounds.

```asm
; Source    M   X   Instruction       Interpretation
2A:A8B9  16  16   JSL $08CC2C       ; Use the alternate directory at $7E:EC00.
2A:A8BD  16  16   PLY               ; Recover the next command offset. Both variants return a word in A.
2A:A8BE  16  16   CLC
2A:A8BF  16  16   ADC $28           ; Add map bias and move the result to X.
2A:A8C1  16  16   TAX
2A:A8C2  16  16   LDA ($24)         ; Read a source word through DB $04.
2A:A8C4  16  16   STA $7E2800,X     ; Store a full word in WRAM regardless of camera visibility.
2A:A8C8  16  16   JSR $A8EF         ; Accumulate display work only after the write.
2A:A8CB  16  16   INC $24           ; Advance the source by two bytes.
2A:A8CD  16  16   INC $24
2A:A8CF  16  16   PHX
2A:A8D0  16  16   LDX $1FE6
2A:A8D3  16  16   LDA $00,X
2A:A8D5  16  16   CLC
2A:A8D6  16  16   ADC #$0010
2A:A8D9  16  16   STA $00,X         ; Advance X or Y by sixteen pixels.
2A:A8DB  16  16   PLX
2A:A8DC  16  16   DEC $0A
2A:A8DE  16  16   BNE $2A:A8AE      ; Repeat the map lookup for every cell, including crossings between screens.
2A:A8E0  16  16   LDA $1FE0
2A:A8E3  16  16   BEQ $2A:A8E8      ; No accepted cells skips display work, leaving the map changed.
2A:A8E5  16  16   JSR $A95A         ; Submit the accepted run and preserve the command offset.
2A:A8E8  16  16   JMP $A867         ; Reset per-command counters.
```

### 2A:A8EB

Restore caller context.

```asm
; Source    M   X   Instruction       Interpretation
2A:A8EB  16  16   PLB               ; Recover the original DB and actor D.
2A:A8EC  16  16   PLD
2A:A8ED  16  16   PLP               ; Restore P last, superseding the flags from PLB and PLD.
```

### 2A:A8EE

Return to CD1B.

```asm
; Source    M   X   Instruction       Interpretation
2A:A8EE   8   8   RTL               ; M8/X8 for the five CD05 paths. Ordinary command termination leaves low A zero.
```

### 08:CC28

Primary coordinate entry.

```asm
; Source    M   X   Instruction       Interpretation
08:CC28  16  16   JSR $CC3C         ; Select the first screen directory and return via RTL.
08:CC2B  16  16   RTL
```

### 08:CC2C

Alternate coordinate entry.

```asm
; Source    M   X   Instruction       Interpretation
08:CC2C  16  16   JSR $CC30         ; Select the second screen directory and return via RTL.
08:CC2F  16  16   RTL
```

### 08:CC30

Build the alternate long pointer.

```asm
; Source    M   X   Instruction       Interpretation
08:CC30  16  16   LDA #$EC00
08:CC33  16  16   STA $10
08:CC35  16  16   LDA #$007E
08:CC38  16  16   STA $12           ; Complete $7E:EC00 at scratch $10.
08:CC3A  16  16   BRA $08:CC46
```

### 08:CC3C

Resolve screen and cell from integer pixels.

```asm
; Source    M   X   Instruction       Interpretation
08:CC3C  16  16   LDA #$E800
08:CC3F  16  16   STA $10
08:CC41  16  16   LDA #$007E
08:CC44  16  16   STA $12           ; Complete $7E:E800. The other entry joins at CC46.
08:CC46  16  16   LDA $02
08:CC48  16  16   AND #$00F0
08:CC4B  16  16   ASL A
08:CC4C  16  16   STA $04
08:CC4E  16  16   LDA $00
08:CC50  16  16   AND #$00FF
08:CC53  16  16   LSR A
08:CC54  16  16   LSR A
08:CC55  16  16   LSR A
08:CC56  16  16   AND #$FFFE
08:CC59  16  16   CLC
08:CC5A  16  16   ADC $04
08:CC5C  16  16   STA $06           ; In-screen byte offset is twice the row-major index in a 16 by 16 array of cells.
08:CC5E  16  16   LDA $00
08:CC60  16  16   XBA
08:CC61  16  16   AND #$001F
08:CC64  16  16   STA $04
08:CC66  16  16   LDA $02
08:CC68  16  16   AND #$1F00
08:CC6B  16  16   LSR A
08:CC6C  16  16   LSR A
08:CC6D  16  16   LSR A
08:CC6E  16  16   CLC
08:CC6F  16  16   ADC $04
08:CC71  16  16   TAY               ; Use five bits of each high coordinate byte with a 32-screen row stride.
08:CC72  16  16   LDA [$10],Y       ; Read the low byte via the long directory pointer.
08:CC74  16  16   AND #$00FF
08:CC77  16  16   TAY
08:CC78  16  16   XBA
08:CC79  16  16   ASL A
08:CC7A  16  16   CLC
08:CC7B  16  16   ADC $06           ; Add screen number times 512 to the byte offset modulo 65536.
08:CC7D  16  16   TAX               ; Return the index in A and X with Y holding the screen number.
08:CC7E  16  16   RTS
```

### 2A:A8EF

Collect accepted cells for display.

```asm
; Source    M   X   Instruction       Interpretation
2A:A8EF  16  16   JSR $A909         ; Compare the current cell with camera bounds.
2A:A8F2  16  16   BEQ $2A:A8F6      ; Accept equality before examining carry, including the horizontal early return.
2A:A8F4  16  16   BCS $2A:A908      ; Reject only an unsigned greater result.
2A:A8F6  16  16   INC $1FE0
2A:A8F9  16  16   LDA $1FE2
2A:A8FC  16  16   BNE $2A:A908      ; Count every accepted cell and capture the first one only.
2A:A8FE  16  16   INC $1FE2
2A:A901  16  16   LDA $24
2A:A903  16  16   STA $1C           ; Remember the source word address before it advances.
2A:A905  16  16   JSR $AB19         ; Compute the initial display destination.
2A:A908  16  16   RTS
```

### 2A:A909

Compare aligned coordinates with the selected camera.

```asm
; Source    M   X   Instruction       Interpretation
2A:A909  16  16   LDA #$1E5D
2A:A90C  16  16   STA $14
2A:A90E  16  16   LDA #$1E60
2A:A911  16  16   STA $18
2A:A913  16  16   LDA $28
2A:A915  16  16   BEQ $2A:A921      ; Use $1E5D and $1E60 on the primary map, $1E9D and $1EA0 otherwise.
2A:A917  16  16   LDA #$1E9D
2A:A91A  16  16   STA $14
2A:A91C  16  16   LDA #$1EA0
2A:A91F  16  16   STA $18
2A:A921  16  16   LDA ($14)
2A:A923  16  16   CLC
2A:A924  16  16   ADC #$0080
2A:A927  16  16   STA $22
2A:A929  16  16   LDA $00
2A:A92B  16  16   AND #$FFF0
2A:A92E  16  16   CLC
2A:A92F  16  16   ADC #$0008
2A:A932  16  16   SEC
2A:A933  16  16   SBC $22
2A:A935  16  16   CLC
2A:A936  16  16   ADC #$0098
2A:A939  16  16   CMP #$0130        ; Compare aligned X minus camera X plus 32 as a word.
2A:A93C  16  16   BCS $2A:A959      ; Relative X of 272 returns equality without checking Y. Larger unsigned results are rejected.
2A:A93E  16  16   LDA ($18)
2A:A940  16  16   CLC
2A:A941  16  16   ADC #$0070
2A:A944  16  16   STA $22
2A:A946  16  16   LDA $02
2A:A948  16  16   AND #$FFF0
2A:A94B  16  16   CLC
2A:A94C  16  16   ADC #$0008
2A:A94F  16  16   SEC
2A:A950  16  16   SBC $22
2A:A952  16  16   CLC
2A:A953  16  16   ADC #$0078
2A:A956  16  16   CMP #$00F0        ; Otherwise compare aligned Y minus camera Y plus 16. Relative Y from minus 16 through 224 passes.
2A:A959  16  16   RTS
```

### 2A:AB19

Compute the first accepted display offset.

```asm
; Source    M   X   Instruction       Interpretation
2A:AB19  16  16   LDA $00
2A:AB1B  16  16   AND #$0100
2A:AB1E  16  16   ASL A
2A:AB1F  16  16   ASL A
2A:AB20  16  16   CLC
2A:AB21  16  16   ADC $1FDE         ; Add $0400 when X bit eight is set.
2A:AB24  16  16   STA $0C
2A:AB26  16  16   LDA $00
2A:AB28  16  16   AND #$00F0
2A:AB2B  16  16   LSR A
2A:AB2C  16  16   LSR A
2A:AB2D  16  16   LSR A
2A:AB2E  16  16   STA $0E
2A:AB30  16  16   LDA $02
2A:AB32  16  16   AND #$00F0
2A:AB35  16  16   ASL A
2A:AB36  16  16   ASL A
2A:AB37  16  16   CLC
2A:AB38  16  16   ADC $0E
2A:AB3A  16  16   ADC $0C
2A:AB3C  16  16   STA $0C           ; Add twice the in-screen column and 64 times the row.
2A:AB3E  16  16   RTS
```

### 2A:A95A

Select horizontal or vertical display splitting.

```asm
; Source    M   X   Instruction       Interpretation
2A:A95A  16  16   PHY               ; Save the next command offset.
2A:A95B  16  16   LDA $08
2A:A95D  16  16   LSR A
2A:A95E  16  16   BCS $2A:A967      ; Odd display step selects a column.
2A:A960  16  16   JSR $A984         ; Test row boundary crossing. Carry clear requests two segments.
2A:A963  16  16   BCS $2A:A97F
2A:A965  16  16   BRA $2A:A96C
```

### 2A:A967

Queue one or two display segments.

```asm
; Source    M   X   Instruction       Interpretation
2A:A967  16  16   JSR $A9E9         ; Test column wrapping.
2A:A96A  16  16   BCS $2A:A97F
2A:A96C  16  16   JSR $AA43         ; Queue the wrapped part first and recover the initial destination, source and count.
2A:A96F  16  16   LDA $0012
2A:A972  16  16   STA $0C
2A:A974  16  16   LDA $001E
2A:A977  16  16   STA $1C
2A:A979  16  16   LDA $0026
2A:A97C  16  16   STA $1FE0
2A:A97F  16  16   JSR $AA43         ; Queue the initial or unsplit part. The service at AA43 advances $00A6 and exits in word mode at AACA.
2A:A982  16  16   PLY               ; Restore the next command offset.
2A:A983  16  16   RTS
```

### 08:D79A

Find the first eligible overlapping weapon.

```asm
; Source    M   X   Instruction       Interpretation
08:D79A   8   8   REP #$50          ; Enter with byte A and indexes. Clear overflow and widen the indexes.
08:D79C   8  16   LDA $27
08:D79E   8  16   AND #$7F
08:D7A0   8  16   STA $27
08:D7A2   8  16   BEQ $08:D7D0      ; Reject zero health after stripping the transient flag.
08:D7A4   8  16   LDA $30
08:D7A6   8  16   BNE $08:D7D0      ; Skip during the actor cooldown.
08:D7A8   8  16   LDA $0E
08:D7AA   8  16   BEQ $08:D7D0      ; Require camera eligibility.
08:D7AC   8  16   LDX #$10D8
08:D7AF   8  16   SEP #$20
08:D7B1   8  16   LDA $0000,X
08:D7B4   8  16   BEQ $08:D7C4      ; Skip inactive weapons.
08:D7B6   8  16   LDA $0030,X
08:D7B9   8  16   BNE $08:D7C4      ; Ignore weapons on cooldown.
08:D7BB   8  16   JSL $08D865       ; Check both descriptors and return carry set for overlap.
08:D7BF   8  16   BCC $08:D7C4
08:D7C1   8  16   JMP $DA9B         ; Tail transfer in bank $08 with A8 and X16.
```

### 08:D7C4

Advance the nine-slot weapon scan.

```asm
; Source    M   X   Instruction       Interpretation
08:D7C4   8  16   REP #$21
08:D7C6  16  16   TXA
08:D7C7  16  16   ADC #$0040
08:D7CA  16  16   TAX
08:D7CB  16  16   CMP #$1318
08:D7CE  16  16   BCC $08:D7AF      ; Loop with word A. The header at D7AF also accepts byte A and immediately sets M8.
08:D7D0  16  16   SEP #$30          ; Scan exhaustion reaches here with word A. Early rejections arrive with byte A. Both return zero in M8/X8.
08:D7D2   8   8   LDA #$00
08:D7D4   8   8   RTL
```

### 08:DA9B

Index the response by the actual colliding weapon ID.

```asm
; Source    M   X   Instruction       Interpretation
08:DA9B   8  16   REP #$20
08:DA9D  16  16   STX $1F30
08:DAA0  16  16   LDA $000A,X       ; Use the low byte of the weapon ID/parameter word.
08:DAA3  16  16   AND #$00FF
08:DAA6  16  16   STA $0000
08:DAA9  16  16   CMP #$0007
08:DAAC  16  16   BNE $08:DAB2
08:DAAE  16  16   TDC
08:DAAF  16  16   STA $0038,X
08:DAB2  16  16   LDA $28
08:DAB4  16  16   AND #$00FF
08:DAB7  16  16   ASL A
08:DAB8  16  16   TAY
08:DAB9  16  16   LDA $F3A4,Y       ; Row $15 reads $0311 from $06:F3CE.
08:DABC  16  16   CLC
08:DABD  16  16   ADC $0000         ; Add the weapon ID unchanged. Alias $23 therefore has a separate column from $0E.
08:DAC0  16  16   TAY
08:DAC1  16  16   SEP #$20
08:DAC3   8  16   STZ $0005
08:DAC6   8  16   LDA $0000
08:DAC9   8  16   STA $1F2F
08:DACC   8  16   LDA #$01
08:DACE   8  16   STA $0004
08:DAD1   8  16   LDA #$00
08:DAD3   8  16   XBA
08:DAD4   8  16   LDA $F3A4,Y       ; At $06:F6B5 the Spin Wheel columns $0A/$13 and Speed Burner $0E/$17 all select $80. ID $23 instead selects one.
08:DAD7   8  16   BPL $08:DAE7      ; Nonnegative entries take the subtraction path.
08:DAD9   8  16   STX $0000
08:DADC   8  16   AND #$7F
08:DADE   8  16   TAX
08:DADF   8  16   JSR ($DB79,X)     ; Special entries index a local word by their masked byte. Only offset zero occurs in this row.
```

### 08:DAE2

Rejoin after the special response.

```asm
; Source    M   X   Instruction       Interpretation
08:DAE2   8  16   LDX $0000
08:DAE5   8  16   BRA $08:DB38      ; Bypass health subtraction.
```

### 08:DAE7

Subtract ordinary damage from receiver health.

```asm
; Source    M   X   Instruction       Interpretation
08:DAE7   8  16   BNE $08:DAEC
08:DAE9   8  16   STZ $0004         ; Zero damage clears the default surviving result.
08:DAEC   8  16   LDA $1F2F
08:DAEF   8  16   CMP #$19
08:DAF1   8  16   BEQ $08:DAF7
08:DAF3   8  16   CMP #$1A
08:DAF5   8  16   BNE $08:DAFD
08:DAF7   8  16   LDA #$34
08:DAF9   8  16   JSL $00851E       ; Extra feedback for $19 and $1A.
08:DAFD   8  16   LDA $27
08:DAFF   8  16   AND #$7F
08:DB01   8  16   SEC
08:DB02   8  16   SBC $F3A4,Y       ; Subtract the same row byte from seven-bit health.
08:DB05   8  16   BMI $08:DB28      ; Negative and exact zero both deplete one stage.
08:DB07   8  16   BEQ $08:DB28
08:DB09   8  16   STA $27
08:DB0B   8  16   LDA #$20
08:DB0D   8  16   JSL $00851E       ; Request ordinary hit feedback.
08:DB11   8  16   LDA #$08
08:DB13   8  16   STA $0001,X
08:DB16   8  16   STZ $0002,X
08:DB19   8  16   STZ $0003,X
08:DB1C   8  16   LDA $000A,X
08:DB1F   8  16   CMP #$0F
08:DB21   8  16   BEQ $08:DB34      ; Exempt $0F from the per-weapon cooldown increment.
08:DB23   8  16   INC $0030,X
08:DB26   8  16   BRA $08:DB34
```

### 08:DB28

Prepare the result and hit direction.

```asm
; Source    M   X   Instruction       Interpretation
08:DB28   8  16   STZ $27
08:DB2A   8  16   LDA #$FF
08:DB2C   8  16   STA $0004         ; Return $FF on depletion and select weapon state six.
08:DB2F   8  16   LDA #$06
08:DB31   8  16   STA $0001,X
08:DB34   8  16   LDA #$80
08:DB36   8  16   TSB $27           ; Set the transient health bit on the arithmetic path.
08:DB38   8  16   LDA #$00
08:DB3A   8  16   STA $1F2D
08:DB3D   8  16   LDY $001A,X
08:DB40   8  16   BEQ $08:DB4B      ; A stationary weapon uses relative X for direction.
08:DB42   8  16   BPL $08:DB54
08:DB44   8  16   LDA #$40
08:DB46   8  16   STA $1F2D
08:DB49   8  16   BRA $08:DB54
```

### 08:DB4B

Resolve direction from stationary X.

```asm
; Source    M   X   Instruction       Interpretation
08:DB4B   8  16   LDY $0005,X
08:DB4E   8  16   CPY $05
08:DB50   8  16   BCC $08:DB54      ; A weapon left of the block keeps the default.
08:DB52   8  16   BRA $08:DB44
```

### 08:DB54

Restore the response byte after processing contact.

```asm
; Source    M   X   Instruction       Interpretation
08:DB54   8  16   LDA $0004
08:DB57   8  16   PHA               ; Push the result before the auxiliary flag.
08:DB58   8  16   LDA $0005
08:DB5B   8  16   PHA
08:DB5C   8  16   PHX
08:DB5D   8  16   JSL $08E191       ; Preserve the word weapon index across contact coordinate calculation.
08:DB61   8  16   PLX
08:DB62   8  16   REP #$20
08:DB64  16  16   LDA $0000
08:DB67  16  16   STA $0033,X
08:DB6A  16  16   LDA $0002
08:DB6D  16  16   STA $0035,X
08:DB70  16  16   SEP #$30          ; Restore byte indexes and A.
08:DB72   8   8   PLA
08:DB73   8   8   BEQ $08:DB77
08:DB75   8   8   SEP #$40          ; Signal the special response via V when the auxiliary byte is set.
08:DB77   8   8   PLA               ; Restore N/Z from the result used by both supported and falling logic.
08:DB78   8   8   RTL
```

### 08:DB7D

Handle the row $15 special response.

```asm
; Source    M   X   Instruction       Interpretation
08:DB7D   8  16   LDX $0000
08:DB80   8  16   LDA #$04
08:DB82   8  16   STA $0001,X       ; Set weapon state four.
08:DB85   8  16   STZ $0002,X
08:DB88   8  16   LDA $000A,X
08:DB8B   8  16   CMP #$04
08:DB8D   8  16   BEQ $08:DB96
08:DB8F   8  16   CMP #$0F
08:DB91   8  16   BEQ $08:DB96      ; Only $04 and $0F bypass the cooldown increment in this path.
08:DB93   8  16   INC $0030,X
08:DB96   8  16   STZ $0004         ; Return zero with the auxiliary byte set. This does not advance map damage.
08:DB99   8  16   INC $0005
08:DB9C   8  16   LDA #$2A
08:DB9E   8  16   JSL $00851E       ; Post response feedback.
08:DBA2   8  16   RTS
```

### 2A:A984

Split an accepted horizontal run at a 32-word boundary.

```asm
; Source    M   X   Instruction       Interpretation
2A:A984  16  16   LDA $1FE0
2A:A987  16  16   ASL A
2A:A988  16  16   DEC A
2A:A989  16  16   CLC
2A:A98A  16  16   ADC $0C
2A:A98C  16  16   STA $22           ; Save the final display word address, start plus twice the count minus one.
2A:A98E  16  16   LDA $0C
2A:A990  16  16   ORA #$001F
2A:A993  16  16   CMP $22
2A:A995  16  16   BCS $2A:A9E8      ; Carry set keeps a single segment within the current row.
2A:A997  16  16   LDA $0C
2A:A999  16  16   STA $0012
2A:A99C  16  16   LDA $1C
2A:A99E  16  16   STA $001E
2A:A9A1  16  16   LDA $1FE0
2A:A9A4  16  16   STA $0026
2A:A9A7  16  16   LDA $0C
2A:A9A9  16  16   ORA #$001F
2A:A9AC  16  16   INC A
2A:A9AD  16  16   SEC
2A:A9AE  16  16   SBC $0C
2A:A9B0  16  16   LSR A
2A:A9B1  16  16   STA $0026         ; Count cells before the boundary.
2A:A9B4  16  16   EOR #$FFFF
2A:A9B7  16  16   INC A
2A:A9B8  16  16   CLC
2A:A9B9  16  16   ADC $1FE0
2A:A9BC  16  16   STA $1FE0         ; Use the remainder for the wrapped part.
2A:A9BF  16  16   LDA $0026
2A:A9C2  16  16   ASL A
2A:A9C3  16  16   CLC
2A:A9C4  16  16   ADC $1C
2A:A9C6  16  16   STA $1C           ; Start its source after the first part.
2A:A9C8  16  16   LDX #$5800
2A:A9CB  16  16   LDA $28
2A:A9CD  16  16   BEQ $2A:A9D2
2A:A9CF  16  16   LDX #$6000
2A:A9D2  16  16   STX $22
2A:A9D4  16  16   LDA $0C
2A:A9D6  16  16   AND #$FFE0
2A:A9D9  16  16   CLC
2A:A9DA  16  16   ADC #$0400
2A:A9DD  16  16   CMP $22
2A:A9DF  16  16   BCC $2A:A9E5      ; Wrap the next page inside the selected window.
2A:A9E1  16  16   SEC
2A:A9E2  16  16   SBC #$0800
2A:A9E5  16  16   STA $0C
2A:A9E7  16  16   CLC               ; Carry clear requests split submission.
2A:A9E8  16  16   RTS
```

### 2A:A9E9

Split a vertical run using the row stride.

```asm
; Source    M   X   Instruction       Interpretation
2A:A9E9  16  16   LDA $1FE0
2A:A9EC  16  16   DEC A
2A:A9ED  16  16   ASL A
2A:A9EE  16  16   ASL A
2A:A9EF  16  16   ASL A
2A:A9F0  16  16   ASL A
2A:A9F1  16  16   ASL A
2A:A9F2  16  16   ASL A
2A:A9F3  16  16   CLC
2A:A9F4  16  16   ADC $0C
2A:A9F6  16  16   STA $22           ; Calculate the last starting address using a stride of 64.
2A:A9F8  16  16   LDA $0C
2A:A9FA  16  16   ORA #$03E0
2A:A9FD  16  16   CMP $22
2A:A9FF  16  16   BCS $2A:AA42      ; Carry set leaves the entire run together.
2A:AA01  16  16   LDA $0C
2A:AA03  16  16   STA $0012
2A:AA06  16  16   LDA $1C
2A:AA08  16  16   STA $001E
2A:AA0B  16  16   LDA $1FE0
2A:AA0E  16  16   STA $0026
2A:AA11  16  16   LDA $0C
2A:AA13  16  16   ORA #$03E0
2A:AA16  16  16   CLC
2A:AA17  16  16   ADC #$0020
2A:AA1A  16  16   SEC
2A:AA1B  16  16   SBC $0C
2A:AA1D  16  16   LSR A
2A:AA1E  16  16   LSR A
2A:AA1F  16  16   LSR A
2A:AA20  16  16   LSR A
2A:AA21  16  16   LSR A
2A:AA22  16  16   LSR A
2A:AA23  16  16   STA $0026         ; Store the initial count for later submission.
2A:AA26  16  16   EOR #$FFFF
2A:AA29  16  16   INC A
2A:AA2A  16  16   CLC
2A:AA2B  16  16   ADC $1FE0
2A:AA2E  16  16   STA $1FE0         ; Keep the remaining count for the wrapped part.
2A:AA31  16  16   LDA $0026
2A:AA34  16  16   ASL A
2A:AA35  16  16   CLC
2A:AA36  16  16   ADC $1C
2A:AA38  16  16   STA $1C           ; Advance the source by twice the initial count.
2A:AA3A  16  16   LDA $0C
2A:AA3C  16  16   AND #$FC1F        ; Clear the row bits to wrap vertically.
2A:AA3F  16  16   STA $0C
2A:AA41  16  16   CLC               ; Carry clear requests two submissions.
2A:AA42  16  16   RTS
```

### 02:B018

Identify the separate Speed Burner alias path.

```asm
; Source    M   X   Instruction       Interpretation
02:B018   8   8   LDA $0A48
02:B01B   8   8   BNE $02:B03F      ; A nonzero global enters conversion.
02:B01D   8   8   STZ $29
02:B01F   8   8   JSL $08CB5C       ; The alternate B01D entry samples terrain. Either masked value $0E or $0D also selects conversion.
02:B023   8   8   AND #$3F
02:B025   8   8   CMP #$0E
02:B027   8   8   BEQ $02:B03F
02:B029   8   8   CMP #$0D
02:B02B   8   8   BEQ $02:B03F
02:B02D   8   8   REP #$20
02:B02F  16   8   LDA $1F40
02:B032  16   8   BEQ $02:B036
02:B034  16   8   CMP $08
02:B036  16   8   SEP #$20
02:B038   8   8   BEQ $02:B03C
02:B03A   8   8   BCC $02:B03F      ; A nonzero $1F40 numerically less than integer Y also reaches conversion.
02:B03C   8   8   LDA #$00
02:B03E   8   8   RTS
```

### 02:B03F

Change the weapon ID used by the row lookup.

```asm
; Source    M   X   Instruction       Interpretation
02:B03F   8   8   LDA #$0E
02:B041   8   8   STA $01           ; Set the main state to $0E and clear the substate.
02:B043   8   8   STZ $02
02:B045   8   8   STA $0B           ; Keep $0E as a parameter.
02:B047   8   8   LDA #$23
02:B049   8   8   STA $0A           ; Write $23 as the new ID. Actual overlap would require separate evidence.
02:B04B   8   8   RTS
```

## Sources

- `tools/parity/native_notes/x2-event-11.json`
- `docs/levels/x2-event-review.md`
- `docs/parity/x2-spin-wheel/drillable-blocks.md`
- `docs/parity/x2-spin-wheel/drillable-block-source.json`
- `docs/parity/x2-speed-burner/README.md`
- `tools/parity/extract_breakable_source.py`
- `tools/levels/x2-breakables.json`
- `XSharpShared/Engine/Levels/NativeBreakableCatalog.cs`
- `ROMExporter/MegaEDX/MMXCoreLoader.cs`
- `XSharp/Engine/Entities/Objects/Breakable.cs`

## Open questions

- Static X2 USA analysis for SHA1 637079014421563283CDED6AEAA0604597B2E33C. DB $06 for inherited tables follows initialization. Individual frame scheduling, terrain outcomes and eventual display consumption were not tested.
- The family audit describes Speed Burner acceptance too broadly. The conversion at $02:B03F..B04B writes ID $23, whose row entry deals one. Ordinary $0E and charged $17 select the special response. Actual overlap after conversion remains unverified.
