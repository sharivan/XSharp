# X3 — Checkpoint lookup, camera initialization and delayed top limit

Stage loading uses a pair of little-endian byte offsets relative to $06:A8E4. The second offset selects a $20-byte record. The resource, camera, player and top-limit readers resolve it independently. Camera initialization seeds both top limits from camera Y. A later player substate can apply the stored minimum Y. These values differ in exactly three of the 53 records in this revision. A loader that immediately sets both limits to the final minimum loses that distinction. Bank $06 follows the initialization at $00:8038 and agrees with MegaEDXCore's $86 mirror, the checked tables and the Neon Tiger checkpoint. Evidence is static. An offline comparison matched all 40 nativeRecord values in the fourteen default checkpoints/checkpoints.json lists, along with their positions, bounds, selectors, scroll and delay. MMXCore.LoadCheckpoints derives the default count from event sub-IDs. The default lists for stages $00 and $0C each contain three records, while the native directory has seven and nine respectively. The three stage $0E records share their geometry with $0B. At checkpoint 2 only +$02 differs ($01 for $0B and $00 for $0E).

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| WRAM | $1FAE | 1 | Zero-based stage selector. The lookup doubles the masked byte, with no remapping in this routine. | `00:E60D`, `00:E610`, `00:E613` |
| WRAM | $1FB5 | 1 | Zero-based checkpoint selector within a stage. The resolver doubles the masked low byte into absolute scratch $0000. | `00:E603`, `00:E606`, `00:E609`, `00:E60A` |
| Checkpoint directory at $06:A8E4 | +$0000 | 30 | Fifteen little-endian row offsets for stages $00 through $0E. The rows start at +$1E, +$2C, +$32, +$38, +$3E, +$44, +$4A, +$50, +$56, +$5C, +$60, +$68, +$6E, +$80 and +$82. The first row begins immediately after these words. | `00:E615`, `00:E619` |
| Checkpoint directory at $06:A8E4 | +$001E | 106 | 53 little-endian record displacements relative to the same base. Row lengths inferred from adjacent offsets and the first record are 7, 3, 3, 3, 3, 3, 3, 3, 3, 2, 4, 3, 9, 1, 3. All 53 entries equal $88 + $20 times their ordinal in this revision. The code reads each entry. Stage $0C checkpoint 6 uses row +$6E and word +$7A = $0648, giving $06:AF2C. | `00:E619`, `00:E61D`, `00:E620` |
| Checkpoint record at $06:A8E4 + X | +$00 | 1 | Object resource selector copied to $1F18. | `00:A1E7`, `00:A1EA` |
| Checkpoint record at $06:A8E4 + X | +$01 | 1 | Tile selector copied to $1F19. | `00:A1ED`, `00:A1F0` |
| Checkpoint record at $06:A8E4 + X | +$02 | 1 | Palette selector copied to $1F1A. | `00:A1F3`, `00:A1F6` |
| Checkpoint record at $06:A8E4 + X | +$03 | 1 | Additional work byte copied to $1F1B, corresponding to byte0 in MMXCore. | `00:A1F9`, `00:A1FC` |
| Checkpoint record at $06:A8E4 + X | +$04 | 4 | Two little-endian player position words, X at +$04 and Y at +$06. The stores cover D+$05 and D+$08, leaving each preceding fractional byte untouched. | `00:E5E0`, `00:E5E3`, `00:E5E5`, `00:E5E8` |
| Checkpoint record at $06:A8E4 + X | +$08 | 4 | Primary camera X and Y in pixels. Both words seed live positions, paired copies and output mirrors. Y also supplies the initial vertical minimum. | `00:E562`, `00:E565`, `00:E56E`, `00:E571`, `00:E57A`, `00:E57D` |
| Checkpoint record at $06:A8E4 + X | +$0C | 4 | Background X and Y words copied into $1E9D and $1EA0 with paired copies and output mirrors. | `00:E580`, `00:E583`, `00:E58C`, `00:E58F` |
| Checkpoint record at $06:A8E4 + X | +$10 | 4 | Left and right camera limits in pixels. They apply to the camera origin. No viewport width is added in this loader. | `00:E598`, `00:E59B`, `00:E59E`, `00:E5A1`, `00:E5A4`, `00:E5A7` |
| Checkpoint record at $06:A8E4 + X | +$14 | 2 | Stored camera top in pixels. The differing camera Y and stored top pairs are $0200 and $0100 at stage $00 checkpoint 2 ($06:A9AC), $0100 and $0600 at $00 checkpoint 6 ($06:AA2C), and $0400 and $0300 at $05 checkpoint 1 ($06:ABEC). The deferred call determines whether the stored value is applied on the reviewed path. | `00:E57A`, `00:E57D`, `04:9238`, `04:9241`, `00:E5F6`, `00:E5F9`, `00:E5FC` |
| Checkpoint record at $06:A8E4 + X | +$16 | 2 | Bottom limit on camera Y copied immediately into the two limit slots. | `00:E5AA`, `00:E5AD`, `00:E5B0` |
| Checkpoint record at $06:A8E4 + X | +$18 | 4 | Two unmodified background parameters, called forceX and forceY in MMXCore, copied into $1EA2 and $1EA4 respectively. | `00:E5B3`, `00:E5B6`, `00:E5B9`, `00:E5BC` |
| Checkpoint record at $06:A8E4 + X | +$1C | 1 | Raw byte offset into the $06:A842 list-pointer table. This byte is zero in all 53 checked records. Entry zero points to $06:A854, a zero count, so this call adds no writes for those records. | `00:E5BF`, `00:E5C2`, `00:E5C5`, `00:E5C6`, `01:828A`, `01:828F`, `01:8298` |
| Checkpoint record at $06:A8E4 + X | +$1D | 1 | Countdown seed for player +$64. Across the directory it takes $08, $0C or $12. Substate two decrements only positive values and can force it to zero. | `00:E5D4`, `00:E5D7`, `04:9218`, `04:921A`, `04:9226` |
| Checkpoint record at $06:A8E4 + X | +$1E | 1 | Player +$69 initializer. Values are $00 and $40. The loader performs no additional masking. | `00:E5D9`, `00:E5DC` |
| Checkpoint record at $06:A8E4 + X | +$1F | 1 | Initial secondary camera selector at $1E99. The 53 records contain $02, $0C or $0E. | `00:E55A`, `00:E55D` |
| Player direct page $09D8 | +$64 | 1 | Remaining guard count. A nonzero value skips the $04:C0F7 call and the following Y comparison in the frame service. | `04:B593`, `04:B595`, `04:B597`, `04:B5A2` |
| Player direct page $09D8 | +$03 | 1 | Even byte offset into the action $22 substate table. The first two phases select $02 and $04 respectively. | `04:91E2`, `04:91E4`, `04:91EF`, `04:9224` |
| Player direct page $09D8 | +$C3 | 1 | Bit 7 is tested and cleared when +$0F has its high bit set. A previously clear bit permits the deferred top reload. | `04:9230`, `04:9232`, `04:9236`, `04:9238`, `04:9241` |
| Camera write list | +$00 per group | 1 | Destination count. Zero ends the list before a width read. Nine pointer words occupy $06:A842 through $06:A853 and their lists terminate before the checkpoint directory. | `01:8296`, `01:8298`, `01:829B`, `01:82BE`, `01:82C2` |
| Camera write list | +$01 per group | 1 | Shared payload size per destination. Each item consists of a two-byte little-endian destination followed by this many data bytes. The nonempty lists in the adjacent table use widths one and two. | `01:829D`, `01:82A0`, `01:82A2`, `01:82A7`, `01:82AC`, `01:82B1`, `01:82B8` |
| Low WRAM | $1F2E | 1 | The frame service sets this to $80 around the gated player check and then clears it. The floor path at $04:C180 and flat-contact update at $04:C5F5 test this byte. | `00:D9F9`, `00:DA01`, `00:DA05` |
| Player direct page $09D8 | +$20 | 2 | Collision descriptor. Zero skips both the horizontal and vertical calls inside $04:C0F7. The caller's separate Y check still follows. | `04:C0FB`, `04:C0FD`, `04:C10E`, `04:C111` |
| Player direct page $09D8 | +$22 | 4 | Integer X and Y history seeded from the newly loaded coordinates. The vertical comparison uses the second word at +$24. | `04:818A`, `04:818E`, `04:C128` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:A553` | `C9 A1` | `00` | `00:A1C9` | `00:A552` | Full loader entry immediately after rebuilding the event directory. |
| `00:9F94` | `D0 A1` | `00` | `00:A1D0` | `00:9F93` | Second entry reuses the shared stage setup while skipping the default $09FF write. |
| `00:A1E5` | `01 E6` | `00` | `00:E601` | `00:A1E4` | Resource reader calls the common offset resolver. |
| `00:A283` | `52 E5` | `00` | `00:E552` | `00:A282` | Camera reader after layout loading. |
| `00:E558` | `01 E6` | `00` | `00:E601` | `00:E557` | Re-resolve the two selectors for the camera block. |
| `00:E616` | `E4 A8` | `06` | `06:A8E4` | `00:E615` | Absolute indexed operand using DB=$06. X is twice the stage number. |
| `00:E61E` | `E4 A8` | `06` | `06:A8E4` | `00:E61D` | The same data-bank base with X now equal to the row displacement plus twice the checkpoint number. |
| `00:A10C` | `CC E5 00` | encoded | `00:E5CC` | `00:A10B` | Long player call after installing D=$09D8. |
| `04:8183` | `CC E5 00` | encoded | `00:E5CC` | `04:8182` | Word-mode player setup uses the same entry. |
| `00:E5D2` | `01 E6` | `00` | `00:E601` | `00:E5D1` | Player record lookup. |
| `04:91E7` | `ED 91` | `04` | `04:91ED` | `04:91E4` | Action $22 substate zero initializes motion and sets the next phase. |
| `04:91E9` | `16 92` | `04` | `04:9216` | `04:91E4` | Substate two updates the guard and checks +$5E bit 2. |
| `04:91EB` | `30 92` | `04` | `04:9230` | `04:91E4` | Substate four conditionally restores the stored camera top. |
| `04:9242` | `EC E5 00` | encoded | `00:E5EC` | `04:9241` | Long call for the deferred top. |
| `00:E5F2` | `01 E6` | `00` | `00:E601` | `00:E5F1` | Resolve selectors at the point of the deferred read. |
| `00:DA02` | `8A B5 04` | encoded | `04:B58A` | `00:DA01` | Frame-service path through the checkpoint countdown guard. |
| `00:E5C7` | `7C 82 01` | encoded | `01:827C` | `00:E5C6` | Optional write list selected by +$1C. |
| `01:827D` | `80 82` | `01` | `01:8280` | `01:827C` | Local subroutine used by the long-call wrapper. |
| `06:A842` | `54 A8` | `06` | `06:A854` | `01:828A` | First table word assembled from the reads at $01:828A and $01:828F with Y=0 and DB=$06. The list begins with the end marker. |
| `04:B598` | `F7 C0 04` | encoded | `04:C0F7` | `04:B597` | Conditional entry into actor collision after loading the checkpoint guard. |
| `04:C10F` | `E5 C1` | `04` | `04:C1E5` | `04:C10E` | Horizontal displacement check. This helper restores word mode on return. |
| `04:C112` | `26 C1` | `04` | `04:C126` | `04:C111` | Vertical displacement test using the same actor index. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:A1C9

Two entry points share the byte-wide load prefix. REP #$10 keeps the record offset 16 bits.

```asm
; Source    M   X   Instruction       Interpretation
00:A1C9   8   8   REP #$10          ; Full entry enables 16-bit indices. The byte immediates and adjacent byte stores require M=8.
00:A1CB   8  16   LDA #$A0
00:A1CD   8  16   STA $09FF         ; Seed player HP at $09FF to $A0. Calling $A1D0 skips this write.
00:A1D0   8  16   REP #$10          ; Shared entry widens X even on the alternate path.
00:A1D2   8  16   LDA #$09
00:A1D4   8  16   STA $00CF
00:A1D7   8  16   LDA #$51
00:A1D9   8  16   STA $2107         ; Set BG1SC to $51.
00:A1DC   8  16   LDA #$59
00:A1DE   8  16   STA $2108         ; Set BG2SC to $59.
00:A1E1   8  16   STZ $09D1         ; Clear the byte at $09D1.
00:A1E4   8  16   JSR $E601         ; Resolve $1FAE and $1FB5 into X. Return with an 8-bit accumulator.
00:A1E7   8  16   LDA $A8E4,X
00:A1EA   8  16   STA $1F18         ; Object resource selector from record +$00.
00:A1ED   8  16   LDA $A8E5,X
00:A1F0   8  16   STA $1F19         ; Tile selector from +$01.
00:A1F3   8  16   LDA $A8E6,X
00:A1F6   8  16   STA $1F1A         ; Palette selector from +$02.
00:A1F9   8  16   LDA $A8E7,X
00:A1FC   8  16   STA $1F1B         ; Copy +$03 to $1F1B as a separate byte.
00:A1FF   8  16   SEP #$10          ; Discard the high byte of X only after the last indexed read.
00:A201   8   8   STZ $1F1C         ; Clear the following work byte independently.
```

### 00:A277

Order of stage expansion and camera load. The nearby LDY and LDX immediates use one-byte operands.

```asm
; Source    M   X   Instruction       Interpretation
00:A277   8   8   JSR $BD0C         ; Run the stage layout loader before restoring the camera.
00:A27A   8   8   LDX #$00
00:A27C   8   8   JSR $87D7         ; Call $87D7 with X=0.
00:A27F   8   8   JSR $8162         ; Call the frame service before camera setup.
00:A282   8   8   JSR $E552         ; Recompute the checkpoint and install camera state.
```

### 00:E601

Shared offset resolver. All four documented callers widen X before this call.

```asm
; Source    M   X   Instruction       Interpretation
00:E601   8  16   REP #$20          ; Read words but retain only each selector's low byte.
00:E603  16  16   LDA $1FB5         ; Start with the checkpoint number.
00:E606  16  16   AND #$00FF
00:E609  16  16   ASL A
00:E60A  16  16   STA $0000         ; Store twice the checkpoint in absolute scratch $0000, independent of player direct page.
00:E60D  16  16   LDA $1FAE         ; Read the stage number.
00:E610  16  16   AND #$00FF
00:E613  16  16   ASL A
00:E614  16  16   TAX
00:E615  16  16   LDA $A8E4,X       ; First lookup at base + twice stage gives a row displacement, not an absolute address.
00:E618  16  16   CLC               ; Clear carry before adding the selector.
00:E619  16  16   ADC $0000         ; Add two bytes for each checkpoint in this row.
00:E61C  16  16   TAX
00:E61D  16  16   LDA $A8E4,X       ; Second lookup at the same base returns the record displacement.
00:E620  16  16   TAX               ; Keep all 16 bits of the displacement. $A8E4,X in the caller adds the base.
00:E621  16  16   SEP #$20          ; Return in byte accumulator mode. No selector bounds check occurs here.
00:E623   8  16   RTS
```

### 00:E552

Load camera and background. PHP preserves the caller mode. SEP and REP establish M=8 and X=16 before lookup.

```asm
; Source    M   X   Instruction       Interpretation
00:E552   8   8   PHP
00:E553   8   8   SEP #$20
00:E555   8   8   REP #$10
00:E557   8  16   JSR $E601         ; Resolve the record independently of the earlier resource reads.
00:E55A   8  16   LDA $A903,X       ; Read the last byte, +$1F, before loading any 16-bit coordinates.
00:E55D   8  16   STA $1E99         ; Set the secondary camera mode at $1E99.
00:E560   8  16   REP #$20          ; All subsequent record reads in this block are words.
00:E562  16  16   LDA $A8EC,X
00:E565  16  16   STA $1E5D         ; Write primary camera X.
00:E568  16  16   STA $1E7A         ; Set the previous X to the same value for delta calculations.
00:E56B  16  16   STA $00B5         ; Mirror X to $00B5.
00:E56E  16  16   LDA $A8EE,X
00:E571  16  16   STA $1E60         ; Install primary Y and copy it to $1E7C and $00B7.
00:E574  16  16   STA $1E7C
00:E577  16  16   STA $00B7
00:E57A  16  16   STA $1E6A         ; Set the effective top to camera Y (+$0A).
00:E57D  16  16   STA $1E78         ; Set the requested top to the same Y. No read of +$14 yet.
00:E580  16  16   LDA $A8F0,X
00:E583  16  16   STA $1E9D         ; Set background X. Seed its paired copy at $1EBA and output at $00B9.
00:E586  16  16   STA $1EBA
00:E589  16  16   STA $00B9
00:E58C  16  16   LDA $A8F2,X
00:E58F  16  16   STA $1EA0         ; Set background Y. Seed its paired copy at $1EBC and output at $00BB.
00:E592  16  16   STA $1EBC
00:E595  16  16   STA $00BB
00:E598  16  16   LDA $A8F4,X
00:E59B  16  16   STA $1E66         ; Write the left limit to $1E66 and $1E6E.
00:E59E  16  16   STA $1E6E
00:E5A1  16  16   LDA $A8F6,X
00:E5A4  16  16   STA $1E68         ; Write the right limit to $1E68 and $1E70.
00:E5A7  16  16   STA $1E70
00:E5AA  16  16   LDA $A8FA,X       ; Read +$16 directly after +$12, skipping the stored top.
00:E5AD  16  16   STA $1E6C         ; Write the bottom limit to $1E6C and $1E7E.
00:E5B0  16  16   STA $1E7E
00:E5B3  16  16   LDA $A8FC,X
00:E5B6  16  16   STA $1EA2         ; Copy +$18 unmodified to the secondary camera block.
00:E5B9  16  16   LDA $A8FE,X
00:E5BC  16  16   STA $1EA4         ; Copy +$1A unmodified to the adjacent word.
00:E5BF  16  16   LDA $A900,X       ; The word includes +$1C and +$1D.
00:E5C2  16  16   AND #$00FF        ; Discard the high byte. +$1D is consumed separately by the player loader.
00:E5C5  16  16   TAY
00:E5C6  16  16   JSL $01827C       ; Apply an optional list of writes indexed by the low byte in Y.
00:E5CA  16  16   PLP               ; Restore the incoming processor flags.
```

### 00:E5CB

Return to the byte-mode stage loader.

```asm
; Source    M   X   Instruction       Interpretation
00:E5CB   8   8   RTS               ; RTS pairs with the same-bank call at $00:A282.
```

### 00:A104

Install the player direct page for a checkpoint reload after a word-wide camera update.

```asm
; Source    M   X   Instruction       Interpretation
00:A104  16   8   SEP #$20          ; End the 16-bit Y-coordinate operations.
00:A106   8   8   PHD               ; Preserve the previous direct page.
00:A107   8   8   PEA $09D8         ; Push the player base as a word.
00:A10A   8   8   PLD               ; Install D=$09D8 before any player fields are written.
00:A10B   8   8   JSL $00E5CC       ; Load the selected player record.
00:A10F   8   8   PLD               ; Restore the caller's direct page.
```

### 00:E5CC

Player reader shown for the $00:A10B caller. The routine explicitly sets M=8 and X=16 before lookup.

```asm
; Source    M   X   Instruction       Interpretation
00:E5CC   8   8   PHP
00:E5CD   8   8   SEP #$20
00:E5CF   8   8   REP #$10
00:E5D1   8  16   JSR $E601         ; Get a fresh 16-bit checkpoint offset.
00:E5D4   8  16   LDA $A901,X
00:E5D7   8  16   STA $64           ; Store +$1D at D+$64 ($0A3C when D=$09D8). This byte gates the player collision call at $04:B597.
00:E5D9   8  16   LDA $A902,X
00:E5DC   8  16   STA $69           ; Store +$1E at D+$69 ($0A41).
00:E5DE   8  16   REP #$20          ; Switch to 16-bit positions.
00:E5E0  16  16   LDA $A8E8,X
00:E5E3  16  16   STA $05           ; Set the player X word at D+$05 ($09DD).
00:E5E5  16  16   LDA $A8EA,X
00:E5E8  16  16   STA $08           ; Set the player Y word at D+$08 ($09E0).
00:E5EA  16  16   PLP               ; Restore the incoming M/X flags.
```

### 00:E5EB

Return to the long-call site.

```asm
; Source    M   X   Instruction       Interpretation
00:E5EB   8   8   RTL               ; RTL returns with the caller's flags restored.
```

### 00:E5EC

Deferred top reader. The flags on entry are saved before forcing the widths used for the lookup.

```asm
; Source    M   X   Instruction       Interpretation
00:E5EC   8   8   PHP
00:E5ED   8   8   SEP #$20
00:E5EF   8   8   REP #$10
00:E5F1   8  16   JSR $E601         ; Read current selectors again, without caching the original offset.
00:E5F4   8  16   REP #$20
00:E5F6  16  16   LDA $A8F8,X       ; Read the stored top at +$14 this time.
00:E5F9  16  16   STA $1E6A         ; Apply the stored value to the effective vertical minimum.
00:E5FC  16  16   STA $1E78         ; Apply the same value to the requested minimum.
00:E5FF  16  16   PLP               ; Restore player handler flags.
```

### 00:E600

Return to the later player phase.

```asm
; Source    M   X   Instruction       Interpretation
00:E600   8   8   RTL               ; Return to $04:9245.
```

### 00:A54F

Standard stage-load caller under the byte-width state handler.

```asm
; Source    M   X   Instruction       Interpretation
00:A54F   8   8   JSR $DD5E         ; Rebuild the event index before stage loading.
00:A552   8   8   JSR $A1C9         ; Enter the full prefix that writes $09FF.
00:A555   8   8   LDA #$04
00:A557   8   8   STA $1F23         ; Set the work byte to four on return.
```

### 00:9F8E

Alternate stage-load caller. SEP restores the accumulator after the preceding word transfer.

```asm
; Source    M   X   Instruction       Interpretation
00:9F8E  16   8   SEP #$20
00:9F90   8   8   JSR $DD5E         ; Rebuild the event index here too.
00:9F93   8   8   JSR $A1D0         ; Use the shared entry that skips the $09FF default.
00:9F96   8   8   LDA $7FBE00       ; Read a saved byte from long address $7F:BE00.
00:9F9A   8   8   STA $09FF         ; Restore it to $09FF after the common loader returns.
```

### 04:8180

A second player-loader caller uses word mode across the call.

```asm
; Source    M   X   Instruction       Interpretation
04:8180   8   8   REP #$20          ; Widen A for the position copies that follow.
04:8182  16   8   JSL $00E5CC       ; Here PLP in the callee restores M=16. $00:A10B instead calls with M=8.
04:8186  16   8   STZ $79           ; Clear a word at +$79.
04:8188  16   8   LDA $05
04:818A  16   8   STA $22           ; Mirror the loaded X at +$22.
04:818C  16   8   LDA $08
04:818E  16   8   STA $24           ; Mirror the loaded Y at +$24.
```

### 04:91E2

Player action $22, from the entry at $04:826D in the $824B action table. Even offsets select three substates.

```asm
; Source    M   X   Instruction       Interpretation
04:91E2   8   8   LDX $03           ; Use the one-byte substate as a byte displacement. Adjacent +$02 and +$03 are separate selectors.
04:91E4   8   8   JMP ($91E7,X)     ; Jump through the program-bank table with offsets $00, $02, $04.
```

### 04:91ED

Substate zero primes the motion and switches to the countdown phase.

```asm
; Source    M   X   Instruction       Interpretation
04:91ED   8   8   LDA #$02
04:91EF   8   8   STA $03           ; Select offset two for the next dispatch.
04:91F1   8   8   STZ $2B           ; Clear the first of the two work bytes.
04:91F3   8   8   STZ $2C           ; Clear the second work byte.
04:91F5   8   8   JSR $A63C         ; Invoke the player setup helper.
04:91F8   8   8   JSR $B645         ; Invoke the second helper before setting motion.
04:91FB   8   8   REP #$20          ; Use word stores for both motion fields.
04:91FD  16   8   STZ $1A           ; Set the X component to zero.
04:91FF  16   8   LDA #$F800
04:9202  16   8   STA $1C           ; Store raw Y component $F800.
04:9204  16   8   SEP #$20
04:9206   8   8   LDA $1FB3
04:9209   8   8   BNE $04:9211      ; Nonzero $1FB3 skips the optional long call.
04:920B   8   8   LDA #$10
04:920D   8   8   JSL $01802B       ; Call $01:802B with A=$10.
04:9211   8   8   LDA #$7D
04:9213   8   8   JMP $B8F4         ; Tail call the player helper with A=$7D.
```

### 04:9216

Substate two counts down +$64 independently of the transition test.

```asm
; Source    M   X   Instruction       Interpretation
04:9216   8   8   LDA $64
04:9218   8   8   BEQ $04:921C      ; Skip the decrement if already zero.
04:921A   8   8   DEC $64           ; Subtract one without wrapping zero.
04:921C   8   8   LDA $5E
04:921E   8   8   BIT #$04          ; Test bit 2 of +$5E.
04:9220   8   8   BEQ $04:922D      ; When clear, tail call $B871 without advancing the substate.
04:9222   8   8   LDA #$04
04:9224   8   8   STA $03           ; Select offset four on the next dispatch.
04:9226   8   8   STZ $64           ; Cancel any remaining delay on this branch.
04:9228   8   8   LDA #$7E
04:922A   8   8   JMP $B8F4         ; Tail call with A=$7E.
```

### 04:922D

No transition on this pass.

```asm
; Source    M   X   Instruction       Interpretation
04:922D   8   8   JMP $B871         ; Continue through the player helper at $B871.
```

### 04:9230

Substate four decides whether to replace the initial top limit.

```asm
; Source    M   X   Instruction       Interpretation
04:9230   8   8   LDA $0F
04:9232   8   8   BPL $04:9248      ; If +$0F bit 7 is clear, branch to $9248.
04:9234   8   8   LDA #$80
04:9236   8   8   TRB $C3           ; Test and clear +$C3 bit 7. Z indicates its original value was clear.
04:9238   8   8   BEQ $04:9241      ; Only that clear-bit case calls the deferred loader.
04:923A   8   8   LDA #$50
04:923C   8   8   JSR $B8F4         ; The set-bit case calls $B8F4 with A=$50.
04:923F   8   8   BRA $04:9245      ; Skip the checkpoint read and join at $9245.
```

### 04:9241

Apply the stored vertical minimum on the clear-bit route.

```asm
; Source    M   X   Instruction       Interpretation
04:9241   8   8   JSL $00E5EC       ; Re-read the current checkpoint's +$14 word into both top-limit slots.
04:9245   8   8   JMP $A81C         ; Both bit-7 outcomes in +$C3 converge on $A81C.
```

### 04:9248

Alternate exit while +$0F has its high bit clear.

```asm
; Source    M   X   Instruction       Interpretation
04:9248   8   8   JMP $B8FB         ; Transfer to $B8FB without consulting the record.
```

### 00:D9F7

Conditional frame-service call. The direct page is rebound by the callee.

```asm
; Source    M   X   Instruction       Interpretation
00:D9F7   8   8   LDA #$80
00:D9F9   8   8   STA $1F2E         ; Enable the player floor-contact context by setting $1F2E to $80.
00:D9FC   8   8   LDX $1F2B
00:D9FF   8   8   BNE $00:DA05      ; Skip this player check if $1F2B is nonzero.
00:DA01   8   8   JSL $04B58A       ; Enter the player delay gate with a long call.
00:DA05   8   8   STZ $1F2E         ; Clear $1F2E after the player call or its bypass, before camera work.
```

### 04:B58A

The loaded countdown gates a player helper and a comparison with the current top limit.

```asm
; Source    M   X   Instruction       Interpretation
04:B58A   8   8   PHD               ; Save the active direct page.
04:B58B   8   8   REP #$20
04:B58D  16   8   LDA #$09D8
04:B590  16   8   TCD               ; Bind the player at $09D8 using a 16-bit immediate.
04:B591  16   8   SEP #$20
04:B593   8   8   LDA $64           ; Read +$64 in byte mode.
04:B595   8   8   BNE $04:B5AB      ; While the delay is nonzero, skip both the long call and the Y check.
04:B597   8   8   JSL $04C0F7       ; Run the collision entry with D=$09D8 only once the guard is clear.
04:B59B   8   8   REP #$21          ; Widen A and clear carry before addition.
04:B59D  16   8   LDA $08
04:B59F  16   8   ADC #$0010        ; Form player Y + 16 in a word.
04:B5A2  16   8   CMP $1E6A         ; Compare this candidate with the effective top, which may still equal the initial camera Y.
04:B5A5  16   8   BPL $04:B5A9      ; Skip the store if N is clear after CMP. This uses the subtraction sign, without overflow correction.
04:B5A7  16   8   STA $08           ; Otherwise write the candidate back to player Y.
04:B5A9  16   8   SEP #$20
04:B5AB   8   8   PLD               ; Restore the caller's direct page on both paths.
04:B5AC   8   8   RTL
```

### 01:827C

Checkpoint call into the optional camera write-list reader.

```asm
; Source    M   X   Instruction       Interpretation
01:827C  16  16   JSR $8280         ; The caller passes the raw low byte as a table displacement in Y.
01:827F  16  16   RTL               ; The inner routine restores flags and D before this long return.
```

### 01:8280

Decode the list under D=0. Read groups until count zero. Only the immediate terminator is selected by the checked checkpoints.

```asm
; Source    M   X   Instruction       Interpretation
01:8280  16  16   PHD               ; Preserve the caller's direct page.
01:8281  16  16   PHP
01:8282  16  16   REP #$20
01:8284  16  16   LDA #$0000
01:8287  16  16   TCD               ; Bind direct page zero for scratch pointers.
01:8288  16  16   SEP #$30          ; Use byte-wide operands and stream indices.
01:828A   8   8   LDA $A842,Y       ; Read low pointer byte. Y is already a byte offset.
01:828D   8   8   STA $10           ; Write the low byte of the stream pointer.
01:828F   8   8   LDA $A843,Y       ; Read high pointer byte from the following address.
01:8292   8   8   STA $11           ; Complete the pointer in the current data bank.
01:8294   8   8   LDY #$00          ; Reset Y to a stream cursor.
01:8296   8   8   LDA ($10),Y       ; Read a group count.
01:8298   8   8   BEQ $01:82C4      ; Count zero terminates the list before reading a width or destination.
01:829A   8   8   INY
01:829B   8   8   STA $00           ; Save remaining destination count.
01:829D   8   8   LDA ($10),Y
01:829F   8   8   INY
01:82A0   8   8   STA $02           ; Save the common byte length for each destination.
01:82A2   8   8   LDA ($10),Y
01:82A4   8   8   INY
01:82A5   8   8   STA $14           ; Read destination low byte.
01:82A7   8   8   LDA ($10),Y
01:82A9   8   8   INY
01:82AA   8   8   STA $15           ; Read destination high byte.
01:82AC   8   8   LDX $02           ; Start this destination's byte countdown.
01:82AE   8   8   LDA ($10),Y       ; Read a payload byte.
01:82B0   8   8   INY
01:82B1   8   8   STA ($14)         ; Write one byte via the destination pointer.
01:82B3   8   8   DEX
01:82B4   8   8   BEQ $01:82BE      ; Stop incrementing the destination after its last byte.
01:82B6   8   8   REP #$20
01:82B8  16   8   INC $14           ; Advance the full destination word between writes.
01:82BA  16   8   SEP #$20
01:82BC   8   8   BRA $01:82AE      ; Continue with the next payload byte.
```

### 01:82BE

Finish one destination, then continue the group or read a new header.

```asm
; Source    M   X   Instruction       Interpretation
01:82BE   8   8   DEC $00           ; Count a completed destination.
01:82C0   8   8   BNE $01:82A2      ; If more remain, fetch the next 16-bit address at the current cursor.
01:82C2   8   8   BRA $01:8296      ; Otherwise read another group count.
```

### 01:82C4

List terminator.

```asm
; Source    M   X   Instruction       Interpretation
01:82C4   8   8   PLP               ; Restore flags. This checkpoint call entered the reader with M=X=16.
```

### 01:82C5

Return from the inner reader.

```asm
; Source    M   X   Instruction       Interpretation
01:82C5  16  16   PLD               ; Restore the caller's direct page.
01:82C6  16  16   RTS               ; Return to the long-call wrapper.
```

### 04:C0F7

Player collision path reached by the frame service with no remaining delay. A zero descriptor bypasses the checks.

```asm
; Source    M   X   Instruction       Interpretation
04:C0F7   8   8   PHP
04:C0F8   8   8   PHD
04:C0F9   8   8   REP #$30          ; Use word registers for the actor index and pointer tests.
04:C0FB  16  16   LDA $20           ; Read the collision descriptor from the current actor direct page.
04:C0FD  16  16   BEQ $04:C114      ; Skip both checks if the descriptor word is zero.
04:C0FF  16  16   TDC
04:C100  16  16   TAX               ; Keep the original direct page in X for indexed field access.
04:C101  16  16   LDA #$0000
04:C104  16  16   TCD               ; Change D to zero for the shared collision helpers.
04:C105  16  16   STZ $14           ; Select the ordinary path through the stationary-Y check.
04:C107  16  16   LDA $2B,X
04:C109  16  16   AND #$FF00
04:C10C  16  16   STA $2B,X         ; Clear +$2B and preserve +$2C via the masked word.
04:C10E  16  16   JSR $C1E5         ; Check horizontal displacement from the saved X.
04:C111  16  16   JSR $C126         ; Select the vertical check from displacement and motion.
04:C114  16  16   PLD               ; Restore the player direct page.
04:C115  16  16   PLP               ; Recover entry widths.
```

### 04:C116

Return to the delayed caller.

```asm
; Source    M   X   Instruction       Interpretation
04:C116   8   8   RTL               ; The caller next evaluates the separate player Y plus sixteen check.
```

### 04:C126

Vertical displacement dispatch after the horizontal check restores word widths.

```asm
; Source    M   X   Instruction       Interpretation
04:C126  16  16   LDA $08,X         ; Read actor Y relative to the original direct page saved in X.
04:C128  16  16   CMP $24,X         ; Compare against the Y copy initialized at $04:818E.
04:C12A  16  16   BEQ $04:C11E      ; For unchanged Y, use the motion word to choose the probe.
04:C12C  16  16   BPL $04:C17B      ; N clear takes the floor path at $C17B. N set continues into the upper probe at $C12E.
```

### 04:C11E

Resolve stationary integer Y from the signed motion word.

```asm
; Source    M   X   Instruction       Interpretation
04:C11E  16  16   LDA $1C,X
04:C120  16  16   BEQ $04:C117      ; Zero motion checks the separate selector at $C117.
04:C122  16  16   BPL $04:C12E      ; A nonzero positive word selects the upper probe.
04:C124  16  16   BRA $04:C17B      ; Negative motion selects the floor probe.
```

### 04:C117

Stationary motion fallback.

```asm
; Source    M   X   Instruction       Interpretation
04:C117  16  16   LDA $14           ; Read the scratch word cleared by $C105.
04:C119  16  16   BEQ $04:C17B      ; Zero selects the floor probe even without an integer Y delta.
04:C11B  16  16   SEP #$30          ; The alternate return narrows both registers.
04:C11D   8   8   RTS
```

## Sources

- `MegaEDXCore/MegaEDX/MMXCore.cs`
- `MegaEDXCore/Research/mmx3-neon-tiger.json`
- `docs/levels/x3-event-review.md`
- `docs/levels/native-stage-variants.md`
- `XSharp.LevelSandbox/Assets/Levels/X3/00.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X3/05.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X3/11.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X3/12.xlevel`

## Open questions

- Directory bounds and record spacing describe this revision's bytes. The resolver enforces neither these lengths nor reachability of every checkpoint through controller input.
- Static control flow identifies the gate for the second top write. It cannot establish when a particular stage reaches it, or whether another camera script has already changed the limits.
- The detailed meaning of +$03, subsequent use of player +$69, upper probe corrections and downstream terrain-dependent movement are outside this trace. No emulation or gameplay parity test was performed.
- This comparison covers the default checkpoint lists in 00.xlevel through 13.xlevel. Other sources such as the Neon Tiger rematch can address additional native entries. Stage $0E uses the shared 11.xlevel package. No conclusion about its runtime palette choice follows from comparing the raw rows.
