# X1 — Checkpoint directory, camera preload and player handoff

The X1 loader resolves the same two-level directory separately for resource selectors, camera setup and player placement. Both directory levels store displacements from $86:A780. Stage $05 checkpoint 1 reads list offset $003A at $86:A78A, adds $0002 and reads $025F at $86:A7BC to reach $86:A9DF. Its 29-byte record and the next record both select the $10 scroll program. The loader tests the live object selector before adding $0100 to background X on this stage. The entry path advances camera Y through equality and installs the player only on a later positive difference. XSharp should distinguish raw checkpoint coordinates, temporary preload writes and the eventual spawn. These are static observations for the pinned revision. All 41 nativeRecord values packaged across X1/00 through X1/12 match their ROM counterparts byte for byte. The directory also holds stage 00 points 2 and 3 and stage 05 point 2. Stage 00 event $0E selects point 2 at player X >= 7008. The explicit stage-zero setup selects point 3. Stage 05 actor $48 can select point 2 when its contact latch is nonzero. This explains why counting only ordinary checkpoint markers and fortress gates misses three physical entries.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low RAM | $1F7A | 1 | Unsigned stage index. The first directory has 13 words for indices $00 through $0C on this revision. | `80:E6B0`, `80:9E17`, `80:9C97`, `80:9C24`, `80:9952` |
| Low RAM | $1F81 | 1 | Unsigned checkpoint index within the selected stage. The adjacent load flag at $1F82 is masked out before indexing. | `80:E6A6`, `80:E6A9`, `80:995D`, `80:9967`, `80:9C60`, `81:FF1C`, `81:FF4E`, `82:FB4B`, `87:C0E3` |
| Low RAM | $0000 | 2 | Twice the checkpoint byte during the resolver. Absolute addressing keeps this scratch outside the player direct page. | `80:E6AD`, `80:E6BC` |
| ROM $86:A780 | +$00 | 26 | Thirteen little-endian stage-list offsets relative to $86:A780. The first is $001A. All advance by twice the count of entries in the corresponding list. | `80:E6B8`, `80:E6BC` |
| ROM $86:A780 | +$1A | 88 | Forty-four relative record offsets. Physical list lengths in stage order are 4, 3, 3, 3, 3, 3, 3, 3, 3, 5, 4, 6 and 1. The final list ends at the start of record zero. These lengths describe storage, not which indices an event selects. | `80:E6BC`, `80:E6C0`, `80:E6C3` |
| Checkpoint record at $86:A780 + X | +$00 | 1 | Object selector copied to $1F08. The stage $05 second pass reads this live byte. | `80:9DBC`, `80:9DBF`, `80:9E1E` |
| Checkpoint record at $86:A780 + X | +$01 | 1 | Tile selector copied to $1F09. | `80:9DC2`, `80:9DC5` |
| Checkpoint record at $86:A780 + X | +$02 | 1 | Palette selector copied to $1F0A. | `80:9DC8`, `80:9DCB` |
| Checkpoint record at $86:A780 + X | +$03 | 2 | Player world X in integer pixels, written to D+$05. | `80:E698`, `80:E69B` |
| Checkpoint record at $86:A780 + X | +$05 | 2 | Player world Y in integer pixels, written to D+$08. | `80:E69D`, `80:E6A0` |
| Checkpoint record at $86:A780 + X | +$07 | 2 | Initial camera X in pixels. Copies go to $1E4D, $1E6A and $00B4. | `80:E61C`, `80:E61F`, `80:E622`, `80:E625` |
| Checkpoint record at $86:A780 + X | +$09 | 2 | Initial camera Y in pixels. Copies go to $1E50, $1E6C and $00B6 before preload. | `80:E628`, `80:E62B`, `80:E62E`, `80:E631` |
| Checkpoint record at $86:A780 + X | +$0B | 2 | Initial background X copied to $1E8D, $1EAA and $00B8. | `80:E634`, `80:E637`, `80:E63A`, `80:E63D` |
| Checkpoint record at $86:A780 + X | +$0D | 2 | Initial background Y copied to $1E90, $1EAC and $00BA. | `80:E640`, `80:E643`, `80:E646`, `80:E649` |
| Checkpoint record at $86:A780 + X | +$0F | 2 | Minimum camera X copied to $1E56 and $1E5E. | `80:E64C`, `80:E64F`, `80:E652` |
| Checkpoint record at $86:A780 + X | +$11 | 2 | Maximum camera X copied to $1E58 and $1E60. MMXCore adds its viewport width when returning a world edge. | `80:E655`, `80:E658`, `80:E65B` |
| Checkpoint record at $86:A780 + X | +$13 | 2 | Minimum camera Y copied to $1E5A and $1E68. | `80:E65E`, `80:E661`, `80:E664` |
| Checkpoint record at $86:A780 + X | +$15 | 2 | Maximum camera Y copied to $1E5C and $1E6E. MMXCore adds its viewport height when returning a world edge. | `80:E667`, `80:E66A`, `80:E66D` |
| Checkpoint record at $86:A780 + X | +$17 | 2 | Importer forceX, copied verbatim to $1E92. Its later arithmetic is outside this routine. | `80:E670`, `80:E673` |
| Checkpoint record at $86:A780 + X | +$19 | 2 | Importer forceY, copied verbatim to $1E94. | `80:E676`, `80:E679` |
| Checkpoint record at $86:A780 + X | +$1B | 1 | Byte offset into the $86:A6DE program directory. All 44 records select $00, $0C, $0E or $10. Stage $05 checkpoints 1 and 2 both contain $10. | `80:E67C`, `80:E67F`, `81:80F1`, `81:80F6` |
| Checkpoint record at $86:A780 + X | +$1C | 1 | Teleport collision delay in countdown ticks. Stored at D+$64. The separate camera read masks off this byte. | `80:E67C`, `80:E67F`, `80:E691`, `80:E694` |
| Entry direct page | +$D3 | 1 | Even phase offset. The zero entry initializes the checkpoint. The spawn handoff selects $02. | `80:9976`, `80:9978`, `80:9A03`, `80:9589`, `80:9CA0`, `80:9971` |
| Entry direct page | +$D4 | 1 | Phase-local preload latch. Nonzero routes directly to the incremental visit. | `80:9989`, `80:998B`, `80:998D`, `80:9A05` |
| Entry direct page | +$D7 | 2 | Target camera Y in pixels. Subtract $0100 to start and advance $0020 on each visit. For an undisturbed target, equality occurs on visit eight. The ninth advance takes the clamp path. | `80:99C4`, `80:99CA`, `80:99DC`, `80:99E2`, `80:99ED` |
| Low RAM | $1E89 | 1 | Background mode. It starts at $02. The three nonempty programs used by physical checkpoint records replace it with $0E, $04 or $0C. | `80:E614`, `80:E683`, `81:8118` |
| Program direct page D=$0000 | +$10 | 2 | Indirect source address, with bank supplied by DBR. The byte cursor Y begins at zero after the table lookup. | `81:80F4`, `81:80F9`, `81:80FB`, `81:80FD` |
| Program direct page D=$0000 | +$14 | 2 | Little-endian indirect destination address. Only multi-byte writes advance this word. | `81:810C`, `81:8111`, `81:8118`, `81:811F` |
| Write group | +$00 | 1 | Destination record count, with zero terminating the entire program. | `81:80FD`, `81:80FF`, `81:8102`, `81:8125` |
| Write group | +$01 | 1 | Bytes copied per destination. Each record consists of two address bytes followed by this many data bytes. The interpreter reloads X from this field for each destination. | `81:8104`, `81:8107`, `81:8113`, `81:8115` |
| Low RAM | $1F7B | 1 | A comparison against four selects the stage-zero route in this branch. No broader gameplay label is assumed. | `80:9C13`, `80:9C16`, `80:9C18` |
| Low RAM | $1F7C | 1 | Bit 6 suppresses another stage $09 setup on the reviewed path after it has been set. | `80:9C1D`, `80:9C20`, `80:9C29` |
| Low RAM | $1F7F | 1 | Selecting the stage-zero route sets this byte to one. Setup selects point three when the byte is nonzero. | `80:9C94`, `80:9960`, `80:9963`, `80:9967` |
| Entry direct page | +$D2 | 1 | Even offset into $80:9544. Values $02 and $04 change which pointer table interprets +$D3. | `80:953F`, `80:9541`, `80:9C9C`, `80:996F` |
| Checkpoint event direct page | +$01 | 1 | Zero requires the initial point comparison. A nonzero value bypasses it on later visits. | `81:FF12`, `81:FF14`, `81:FF16` |
| Checkpoint event direct page | +$02 | 1 | Axis latch, zero for X and $40 for Y. | `81:FF2B`, `81:FF2F`, `81:FF31` |
| Checkpoint event direct page | +$05 | 2 | Marker world X, compared against player integer X at $0BAD. | `81:FF33`, `81:FF35` |
| Checkpoint event direct page | +$08 | 2 | Marker world Y, compared against player integer Y at $0BB0. | `81:FF3A`, `81:FF3C` |
| Checkpoint event direct page | +$0B | 1 | Bits 0 through 5 give the point, bit 6 selects Y and bit 7 selects the less-than-or-equal side. The stage $05 marker selects point one when player X exceeds 3424. | `81:FF18`, `81:FF1A`, `81:FF29`, `81:FF44`, `81:FF4E` |
| Stage 00 event $0E direct page | +$01 | 2 | An 8-bit load tests the primary state before the threshold. The successful path increments a 16-bit word here. | `82:FB2F`, `82:FB4E` |
| Actor $48 direct page | +$01 | 1 | Primary byte offset. Value two selects the contact update. | `87:C07A`, `87:C07C` |
| Actor $48 direct page | +$02 | 1 | Secondary byte offset. The zero handler tests the latch and advances to two on a qualifying visit. | `87:C0B4`, `87:C0B6`, `87:C0DC` |
| Actor $48 direct page | +$2C | 1 | Low contact byte. The controller clears it before collision and checks it before changing the checkpoint. | `87:C0AE`, `82:D82E`, `87:C0D6` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:997B` | `89 99` | `80` | `80:9989` | `80:9978` | Entry phase $00. The seven local handler words are selected by the phase byte in X. |
| `80:99B8` | `B4 9D` | `80` | `80:9DB4` | `80:99B7` | Common preload routine in the program bank. |
| `80:99FD` | `89 E6 80` | encoded | `80:E689` | `80:99FC` | Player initialization call after camera preload. |
| `80:9DBA` | `A4 E6` | `80` | `80:E6A4` | `80:9DB9` | Resource-selector lookup. |
| `80:9E0C` | `0D E6` | `80` | `80:E60D` | `80:9E0B` | Camera initialization call in the stage loader. |
| `80:E618` | `A4 E6` | `80` | `80:E6A4` | `80:E617` | Camera record lookup. |
| `80:E68F` | `A4 E6` | `80` | `80:E6A4` | `80:E68E` | Player record lookup. |
| `80:E684` | `E3 80 81` | encoded | `81:80E3` | `80:E683` | Long call selecting the scroll write program by Y. |
| `81:80E4` | `E7 80` | `81` | `81:80E7` | `81:80E3` | Short call from the long-call bridge to the interpreter. |
| `86:A6DE` | `F0 A6` | `86` | `86:A6F0` | `81:80F1` | Offset $00 selects only a terminator, preserving $1E89 = $02. The high byte is read at $81:80F6 for every entry. |
| `86:A6EA` | `6E A7` | `86` | `86:A76E` | `81:80F1` | Offset $0C selects one byte write of $0E to $1E89. |
| `86:A6EC` | `74 A7` | `86` | `86:A774` | `81:80F1` | Offset $0E selects one byte write of $04 to $1E89. |
| `86:A6EE` | `7A A7` | `86` | `86:A77A` | `81:80F1` | Offset $10 selects one byte write of $0C to $1E89. |
| `80:9C1B` | `8F 9C` | `80` | `80:9C8F` | `80:9C1A` | Stage-zero setup branch for the value four. |
| `80:9C6A` | `B4 9D` | `80` | `80:9DB4` | `80:9C69` | Alternate loader call with an explicit checkpoint index. |
| `80:9546` | `79 95` | `80` | `80:9579` | `80:9541` | Major phase offset $02 selects setup. |
| `80:9548` | `76 99` | `80` | `80:9976` | `80:9541` | Major phase offset $04 selects preload. |
| `80:95A4` | `1B 99` | `80` | `80:991B` | `80:958B` | Setup phase offset $16 selects stage preparation. |
| `80:F62E` | `12 FF 81` | encoded | `81:FF12` | `80:F62D` | Long call to the checkpoint marker controller. |
| `81:FF24` | `87 83 82` | encoded | `82:8387` | `81:FF23` | Release a rejected candidate. |
| `81:FF52` | `87 83 82` | encoded | `82:8387` | `81:FF51` | Release after selecting the checkpoint. |
| `81:FF56` | `6E 80 82` | encoded | `82:806E` | `81:FF55` | Test camera retention only while the side condition is false. |
| `81:FF5C` | `87 83 82` | encoded | `82:8387` | `81:FF5B` | Release an out-of-range marker. |
| `80:F5C6` | `2D F6` | `80` | `80:F62D` | `80:D3C1` | Type 2 event $0B. Entry offset $16 in the program-bank table. |
| `80:F5CC` | `3C F6` | `80` | `80:F63C` | `80:D3C1` | Type 2 event $0E. Entry offset $1C in the same table. |
| `80:F63D` | `2F FB 82` | encoded | `82:FB2F` | `80:F63C` | Stage zero threshold controller. |
| `80:F983` | `2F FB` | `80` | `80:FB2F` | `80:D55A` | Actor $48. Entry offset $90 from $80:F8F3. |
| `80:FB30` | `7A C0 87` | encoded | `87:C07A` | `80:FB2F` | Actor $48 controller. |
| `87:C081` | `AE C0` | `87` | `87:C0AE` | `87:C07C` | Primary phase $02. The contact latch is refreshed before secondary dispatch. |
| `87:C0B1` | `D0 D7 82` | encoded | `82:D7D0` | `87:C0B0` | Shared contact routine with a word write to the actor latch. |
| `87:C0D0` | `D6 C0` | `87` | `87:C0D6` | `87:C0B6` | Secondary phase zero. Contact enters the checkpoint write path. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:9976

Select the entry phase with an 8-bit even offset.

```asm
; Source    M   X   Instruction       Interpretation
80:9976   8   8   LDX $D3           ; Use the phase byte. Zero selects the first of seven local words before $80:9989.
80:9978   8   8   JMP ($997B,X)     ; Read the target from the program bank. The loader advances $D3 to $02 only after installing the spawn.
```

### 80:9989

Separate the first visit from later preload visits.

```asm
; Source    M   X   Instruction       Interpretation
80:9989   8   8   LDX $D4           ; Read the phase-local latch.
80:998B   8   8   BNE $80:99D7      ; A nonzero latch bypasses initialization and resumes the camera advance at $80:99D7.
80:998D   8   8   INC $D4           ; Mark the preload active before the intervening setup calls.
```

### 80:99AF

Retain the target Y and start the camera one 256-pixel row above it.

```asm
; Source    M   X   Instruction       Interpretation
80:99AF   8   8   LDA $1F82         ; Check the existing load flag after the setup calls.
80:99B2   8   8   BNE $80:99B7      ; Skip the preliminary call when the flag is already set.
80:99B4   8   8   JSR $DB70         ; Conditionally call $DB70 before the common loader.
80:99B7   8   8   JSR $9DB4         ; Load the selected checkpoint. The common path reaches the camera initializer at $80:9E0B.
80:99BA   8   8   LDA #$01
80:99BC   8   8   STA $1F82         ; Set the load flag to one.
80:99BF   8   8   REP #$20          ; Subsequent camera arithmetic is 16-bit. The immediate $0100 confirms the word width.
80:99C1  16   8   LDA $1E50
80:99C4  16   8   STA $D7           ; Keep the original camera Y as the preload target.
80:99C6  16   8   SEC
80:99C7  16   8   SBC #$0100
80:99CA  16   8   STA $1E50         ; Set camera Y to target minus $0100, wrapping as a word.
80:99CD  16   8   SEC
80:99CE  16   8   SBC #$0020
80:99D1  16   8   STA $1E6C         ; Initialize the companion word another $0020 above that starting value.
80:99D4  16   8   SEP #$20          ; Return to byte operations for the next update.
80:99D6   8   8   RTS
```

### 80:99D7

Advance camera Y and route exact equality through the refill path.

```asm
; Source    M   X   Instruction       Interpretation
80:99D7   8   8   REP #$21          ; Clear carry and widen A for a word addition.
80:99D9  16   8   LDA $1E50
80:99DC  16   8   ADC #$0020        ; Advance by 32 pixels on this visit.
80:99DF  16   8   STA $1E50         ; Store before testing the target.
80:99E2  16   8   CMP $D7
80:99E4  16   8   BEQ $80:99E8      ; Equality takes the tail jump as well. It does not yet place the player.
80:99E6  16   8   BPL $80:99ED      ; After excluding equality, branch on a clear negative flag in the 16-bit difference. This is not a carry test.
80:99E8  16   8   SEP #$20
80:99EA   8   8   JMP $DC4C         ; Continue at $80:DC4C with an 8-bit accumulator.
```

### 80:99ED

Clamp an overshoot, scope the player direct page and advance the entry phase.

```asm
; Source    M   X   Instruction       Interpretation
80:99ED  16   8   LDA $D7           ; The taken branch bypasses SEP at $80:99E8. A remains 16-bit here.
80:99EF  16   8   STA $1E50         ; Restore the exact target Y after overshoot.
80:99F2  16   8   STA $1E6C         ; Synchronize the second Y word.
80:99F5  16   8   SEP #$20
80:99F7   8   8   PHD               ; Save the outer direct page.
80:99F8   8   8   PEA $0BA8         ; Push the player base $0BA8.
80:99FB   8   8   PLD               ; Install that page for the record consumer.
80:99FC   8   8   JSL $80E689       ; Read the same stage and checkpoint indices again to seed the player.
80:9A00   8   8   PLD               ; Restore the outer direct page before touching the phase state.
80:9A01   8   8   LDA #$02
80:9A03   8   8   STA $D3           ; Select the next entry phase with byte offset $02.
80:9A05   8   8   STZ $D4           ; Clear its local latch.
```

### 80:9DB4

Read the three one-byte resource selectors before camera setup.

```asm
; Source    M   X   Instruction       Interpretation
80:9DB4   8   8   REP #$10          ; The caller supplies an 8-bit accumulator. Widen X and Y to index the full record area.
80:9DB6   8  16   STZ $0BA1         ; Clear $0BA1 before lookup.
80:9DB9   8  16   JSR $E6A4         ; Resolve the record offset in X. The resolver returns with M set.
80:9DBC   8  16   LDA $A780,X       ; Fetch the object selector at record +$00.
80:9DBF   8  16   STA $1F08         ; Store the selector also tested by the stage $05 special case.
80:9DC2   8  16   LDA $A781,X       ; Fetch the tile selector at +$01.
80:9DC5   8  16   STA $1F09         ; Store the tile selector separately.
80:9DC8   8  16   LDA $A782,X       ; Fetch the palette selector at +$02.
80:9DCB   8  16   STA $1F0A         ; Store the palette selector separately.
80:9DCE   8  16   SEP #$10          ; Restore 8-bit index operations.
```

### 80:9E0B

Install camera data and test for an extra stage $05 background update.

```asm
; Source    M   X   Instruction       Interpretation
80:9E0B   8   8   JSR $E60D         ; Initialize the camera, limits, background and scroll program from the record.
80:9E0E   8   8   JSR $B584         ; Call the first post-setup helper.
80:9E11   8   8   JSR $B58D         ; Call $B58D before testing for a second pass.
80:9E14   8   8   JSR $8100         ; Call $8100 before reading the current stage.
80:9E17   8   8   LDA $1F7A
80:9E1A   8   8   CMP #$05
80:9E1C   8   8   BNE $80:9E36      ; Skip the extra pass unless the stage is $05.
80:9E1E   8   8   LDA $1F08         ; Test the live object selector. The three directory entries start it at $00, $04 and $07.
80:9E21   8   8   BEQ $80:9E36      ; Skip when the selector is zero. There is no comparison against the checkpoint number here.
80:9E23   8   8   REP #$21          ; Clear carry and widen the accumulator.
80:9E25  16   8   LDA $1E8D
80:9E28  16   8   ADC #$0100        ; Add one 256-pixel row to the current horizontal background word.
80:9E2B  16   8   STA $1E8D         ; Only $1E8D changes in this instruction. Later helpers may update its copies.
80:9E2E  16   8   SEP #$20
80:9E30   8   8   JSR $B58D         ; Repeat $B58D with the adjusted word.
80:9E33   8   8   JSR $8100         ; Repeat $8100 before joining the common continuation.
```

### 80:E60D

Seed camera and background coordinates, bounds, control words and the follow program.

```asm
; Source    M   X   Instruction       Interpretation
80:E60D   8   8   PHP               ; Save caller flags. The following SEP and REP independently establish byte A and 16-bit indices.
80:E60E   8   8   SEP #$20
80:E610   8   8   REP #$10
80:E612   8  16   LDA #$02
80:E614   8  16   STA $1E89         ; Default the background state to $02 before any program writes.
80:E617   8  16   JSR $E6A4         ; Resolve the current record again in X.
80:E61A   8  16   REP #$20          ; Read little-endian words at the odd record offsets.
80:E61C  16  16   LDA $A787,X       ; Read camera X from +$07.
80:E61F  16  16   STA $1E4D         ; Seed camera X. The next two stores duplicate it into $1E6A and $00B4.
80:E622  16  16   STA $1E6A
80:E625  16  16   STA $00B4
80:E628  16  16   LDA $A789,X       ; Read camera Y from +$09.
80:E62B  16  16   STA $1E50         ; Seed camera Y and copy to $1E6C and $00B6.
80:E62E  16  16   STA $1E6C
80:E631  16  16   STA $00B6
80:E634  16  16   LDA $A78B,X       ; Read background X from +$0B.
80:E637  16  16   STA $1E8D         ; Seed background X and copy to $1EAA and $00B8.
80:E63A  16  16   STA $1EAA
80:E63D  16  16   STA $00B8
80:E640  16  16   LDA $A78D,X       ; Read background Y from +$0D.
80:E643  16  16   STA $1E90         ; Seed background Y and copy to $1EAC and $00BA.
80:E646  16  16   STA $1EAC
80:E649  16  16   STA $00BA
80:E64C  16  16   LDA $A78F,X       ; Read minimum X from +$0F.
80:E64F  16  16   STA $1E56         ; Write the minimum to $1E56 and $1E5E.
80:E652  16  16   STA $1E5E
80:E655  16  16   LDA $A791,X       ; Read maximum X from +$11.
80:E658  16  16   STA $1E58         ; Write to $1E58 and $1E60 without adding the viewport width.
80:E65B  16  16   STA $1E60
80:E65E  16  16   LDA $A793,X       ; Read minimum Y from +$13.
80:E661  16  16   STA $1E5A         ; Write the minimum to $1E5A and $1E68.
80:E664  16  16   STA $1E68
80:E667  16  16   LDA $A795,X       ; Read maximum Y from +$15.
80:E66A  16  16   STA $1E5C         ; Write to $1E5C and $1E6E without adding the viewport height.
80:E66D  16  16   STA $1E6E
80:E670  16  16   LDA $A797,X       ; Read the word named forceX by the importer.
80:E673  16  16   STA $1E92         ; Copy unchanged to $1E92.
80:E676  16  16   LDA $A799,X       ; Read the word named forceY by the importer.
80:E679  16  16   STA $1E94         ; Copy unchanged to $1E94.
80:E67C  16  16   LDA $A79B,X       ; Read both trailing bytes together. The high byte is the independent teleport delay.
80:E67F  16  16   AND #$00FF        ; Keep only the scroll byte from +$1B.
80:E682  16  16   TAY               ; Pass this byte as an already scaled table offset in Y.
80:E683  16  16   JSL $8180E3       ; Run the selected write program with the default state already installed.
80:E687  16  16   PLP               ; Restore saved flags before the short return.
```

### 80:E688

Return to the stage loader with caller widths restored.

```asm
; Source    M   X   Instruction       Interpretation
80:E688   8   8   RTS               ; The $80:9E0B path resumes with byte A and byte indices.
```

### 80:E689

Seed the player from the checkpoint using the direct page selected by the caller.

```asm
; Source    M   X   Instruction       Interpretation
80:E689   8   8   PHP               ; Preserve caller widths. The reviewed $80:99FC path enters with both registers narrow.
80:E68A   8   8   SEP #$20          ; Use byte A for the delay.
80:E68C   8   8   REP #$10          ; Use 16-bit indices for lookup.
80:E68E   8  16   JSR $E6A4         ; The resolver uses absolute scratch $0000, independent of the current direct page.
80:E691   8  16   LDA $A79C,X       ; Read the final byte at record +$1C.
80:E694   8  16   STA $64           ; Write the teleport collision countdown to $0C0C with D=$0BA8.
80:E696   8  16   REP #$20          ; Widen A for both position words.
80:E698  16  16   LDA $A783,X       ; Read world X from +$03.
80:E69B  16  16   STA $05           ; Set $0BAD without touching the preceding fractional byte.
80:E69D  16  16   LDA $A785,X       ; Read world Y from +$05.
80:E6A0  16  16   STA $08           ; Set $0BB0 without touching the preceding fractional byte.
80:E6A2  16  16   PLP               ; Restore the saved processor flags.
```

### 80:E6A3

Return to the direct-page owner.

```asm
; Source    M   X   Instruction       Interpretation
80:E6A3   8   8   RTL               ; The caller restores D at $80:9A00.
```

### 80:E6A4

Resolve two successive relative offsets under DBR $86.

```asm
; Source    M   X   Instruction       Interpretation
80:E6A4   8  16   REP #$20          ; All three callers explicitly clear the index-width flag. Widen A for table words.
80:E6A6  16  16   LDA $1F81         ; The word read overlaps $1F82. The mask isolates the checkpoint byte.
80:E6A9  16  16   AND #$00FF
80:E6AC  16  16   ASL A             ; Convert the checkpoint index to a byte offset into its stage list.
80:E6AD  16  16   STA $0000         ; Save that offset in absolute low RAM, even when D points at the player.
80:E6B0  16  16   LDA $1F7A         ; Read the stage and discard the adjacent byte with the following mask.
80:E6B3  16  16   AND #$00FF
80:E6B6  16  16   ASL A             ; Each stage directory entry occupies two bytes.
80:E6B7  16  16   TAX
80:E6B8  16  16   LDA $A780,X       ; Read a list offset relative to $86:A780. The game establishes DBR $86 with PHA and PLB at $80:801B-$80:801E.
80:E6BB  16  16   CLC
80:E6BC  16  16   ADC $0000         ; Add twice the checkpoint index. No bounds check appears in this helper.
80:E6BF  16  16   TAX
80:E6C0  16  16   LDA $A780,X       ; Read the record offset from the same base plus the computed list index.
80:E6C3  16  16   TAX               ; Return the relative displacement in X. Callers add the base and field offset through absolute indexed addressing.
80:E6C4  16  16   SEP #$20          ; Return with A narrowed and X still wide.
80:E6C6   8  16   RTS
```

### 81:80E3

Bridge the long camera call to a local program interpreter.

```asm
; Source    M   X   Instruction       Interpretation
81:80E3  16  16   JSR $80E7         ; The camera supplies zero-extended Y. The interpreter saves and restores P and D.
81:80E6  16  16   RTL               ; Return to the camera initialization path.
```

### 81:80E7

Read the selected program, then copy address and payload records in groups.

```asm
; Source    M   X   Instruction       Interpretation
81:80E7  16  16   PHD               ; Preserve the caller direct page.
81:80E8  16  16   PHP               ; Preserve the caller widths.
81:80E9  16  16   REP #$20
81:80EB  16  16   LDA #$0000
81:80EE  16  16   TCD               ; Set D to zero for scratch and indirect pointers.
81:80EF  16  16   SEP #$30          ; Read program bytes using 8-bit A, X and Y.
81:80F1   8   8   LDA $A6DE,Y       ; Fetch the low byte of the word at DBR:$A6DE + Y. No doubling occurs here.
81:80F4   8   8   STA $10           ; Install the low source address byte.
81:80F6   8   8   LDA $A6DF,Y       ; Fetch the high address byte from the adjacent slot.
81:80F9   8   8   STA $11           ; Complete the source pointer. Indirect reads use the same data bank.
81:80FB   8   8   LDY #$00          ; Reset Y to a byte cursor within the chosen program.
81:80FD   8   8   LDA ($10),Y       ; Read the group record count.
81:80FF   8   8   BEQ $81:812B      ; A zero count ends the program, including the default one-byte program.
81:8101   8   8   INY
81:8102   8   8   STA $00           ; Save the number of destination records in this group.
81:8104   8   8   LDA ($10),Y       ; Read the shared byte width of each write.
81:8106   8   8   INY
81:8107   8   8   STA $02           ; Save the width to reload for each record.
81:8109   8   8   LDA ($10),Y       ; Read the little-endian destination low byte.
81:810B   8   8   INY
81:810C   8   8   STA $14           ; Install the destination low byte.
81:810E   8   8   LDA ($10),Y       ; Read its high byte.
81:8110   8   8   INY
81:8111   8   8   STA $15           ; Complete the indirect destination in $14-$15.
81:8113   8   8   LDX $02           ; Reload the per-record byte count.
81:8115   8   8   LDA ($10),Y       ; Read the next payload byte and advance Y.
81:8117   8   8   INY
81:8118   8   8   STA ($14)         ; Write one byte through the current destination pointer. Checkpoint programs use the low-RAM mirror at $1E89.
81:811A   8   8   DEX
81:811B   8   8   BEQ $81:8125      ; After the final byte, advance to the next record or group.
81:811D   8   8   REP #$20
81:811F  16   8   INC $14           ; Increment both destination bytes as one word when more data remains.
81:8121  16   8   SEP #$20
81:8123   8   8   BRA $81:8115      ; Resume copying with byte A.
```

### 81:8125

Finish one write and choose the next program element.

```asm
; Source    M   X   Instruction       Interpretation
81:8125   8   8   DEC $00           ; Consume a record from the group.
81:8127   8   8   BNE $81:8109      ; If records remain, read another destination and reuse the existing width.
81:8129   8   8   BRA $81:80FD      ; Otherwise read a new group count or the zero terminator.
```

### 81:812B

Restore the interpreter caller flags.

```asm
; Source    M   X   Instruction       Interpretation
81:812B   8   8   PLP               ; Recover 16-bit A and indices for this checkpoint caller.
```

### 81:812C

Leave the interpreter with the previous direct page.

```asm
; Source    M   X   Instruction       Interpretation
81:812C  16  16   PLD               ; Restore D before returning to the long-call bridge.
81:812D  16  16   RTS
```

### 80:9C13

Choose one of two explicit checkpoint routes after the preceding gate.

```asm
; Source    M   X   Instruction       Interpretation
80:9C13   8   8   LDA $1F7B         ; Read the route byte once this branch of the larger sequence is active.
80:9C16   8   8   CMP #$04
80:9C18   8   8   BNE $80:9C1D      ; Values other than four continue at the secondary test.
80:9C1A   8   8   JMP $9C8F         ; The value four goes to the stage-zero setup, independently of the checkpoint markers.
```

### 80:9C1D

Permit a separate stage $09 setup once while bit 6 is clear.

```asm
; Source    M   X   Instruction       Interpretation
80:9C1D   8   8   BIT $1F7C         ; BIT copies memory bit 6 into V.
80:9C20   8   8   BVS $80:9C0E      ; When the bit was already set, take the alternate exit at $80:9C0E.
80:9C22   8   8   LDA #$09
80:9C24   8   8   STA $1F7A         ; Select stage $09 for this route.
80:9C27   8   8   LDA #$40
80:9C29   8   8   TSB $1F7C         ; Set the tested bit without clearing the other bits.
80:9C2C   8   8   STZ $1F08         ; Clear the current object selector before intervening setup calls.
```

### 80:9C5E

Use checkpoint 3 explicitly after the stage $09 setup.

```asm
; Source    M   X   Instruction       Interpretation
80:9C5E   8   8   LDA #$03
80:9C60   8   8   STA $1F81         ; Write checkpoint $03 directly. Stage $09 list slot $86:A7D8 holds $03F5, giving record $86:AB75.
80:9C63   8   8   JSR $8100         ; Call the same service used during stage preparation.
80:9C66   8   8   JSR $DB70         ; Build the event index.
80:9C69   8   8   JSR $9DB4         ; Run the same loader used by $80:99B7.
80:9C6C   8   8   LDA #$04          ; Prepare a new phase value of $04.
```

### 80:9C8F

Select the stage-zero route and set two nested dispatch offsets.

```asm
; Source    M   X   Instruction       Interpretation
80:9C8F   8   8   JSR $A03E         ; Call the preceding setup routine before changing the selectors.
80:9C92   8   8   LDA #$01
80:9C94   8   8   STA $1F7F         ; Set the nonzero flag tested at $80:9960.
80:9C97   8   8   STZ $1F7A         ; Select stage zero.
80:9C9A   8   8   LDA #$02
80:9C9C   8   8   STA $D2           ; Offset $02 at $80:9544 points to $80:9579.
80:9C9E   8   8   LDA #$16
80:9CA0   8   8   STA $D3           ; Offset $16 at $80:958E points to $80:991B.
80:9CA2   8   8   RTS
```

### 80:953F

Dispatch on the major phase byte.

```asm
; Source    M   X   Instruction       Interpretation
80:953F   8   8   LDX $D2           ; Read an even byte offset using the outer direct page.
80:9541   8   8   JMP ($9544,X)     ; Offsets $02 and $04 select the setup and preload dispatchers respectively.
```

### 80:9579

Mirror vertical coordinates before dispatching setup.

```asm
; Source    M   X   Instruction       Interpretation
80:9579   8   8   REP #$20          ; Read and write full words before loading a byte index.
80:957B  16   8   LDA $1E50
80:957E  16   8   STA $1E6C         ; Refresh the camera Y copy.
80:9581  16   8   LDA $1E90
80:9584  16   8   STA $1EAC         ; Refresh the background Y copy.
80:9587  16   8   SEP #$20
80:9589   8   8   LDX $D3           ; Read the setup offset from the same location used by the later preload dispatcher.
80:958B   8   8   JMP ($958E,X)     ; The last of twelve words points to the stage setup at $80:991B.
```

### 80:991B

Prepare the selected stage on the setup offset $16 path.

```asm
; Source    M   X   Instruction       Interpretation
80:991B   8   8   LDA #$09
80:991D   8   8   STA $2105         ; Initialize the display mode for setup.
80:9920   8   8   LDA #$01
80:9922   8   8   STA $7EFFC6       ; Set the long-addressed byte to one.
80:9926   8   8   LDX #$00
80:9928   8   8   JSR $8B90         ; First $8B90 call uses X zero.
80:992B   8   8   LDX #$01
80:992D   8   8   JSR $8B90         ; Second $8B90 call uses X one.
80:9930   8   8   JSR $891B         ; Call the first common initialization helper.
80:9933   8   8   JSR $DB55         ; Invoke the preliminary event setup before $DB70 in the later load phase.
80:9936   8   8   JSR $8BCB         ; Continue the common initialization sequence.
80:9939   8   8   JSR $8A45         ; Call the last helper before selecting resources.
80:993C   8   8   LDY #$12
80:993E   8   8   JSL $828011       ; Pass Y = $12 to the long service.
80:9942   8   8   JSR $8100         ; Perform the interposed service call.
80:9945   8   8   LDX #$01
80:9947   8   8   JSR $8B90         ; Revisit $8B90 with X one.
80:994A   8   8   LDY #$20
80:994C   8   8   JSR $B301         ; Pass Y = $20 to the local service.
80:994F   8   8   JSR $8100         ; Return from $8100 before reading the stage index.
80:9952   8   8   LDA $1F7A         ; Read the current stage byte.
80:9955   8   8   ASL A
80:9956   8   8   CLC
80:9957   8   8   ADC #$04          ; Build a byte index of twice the stage plus four.
80:9959   8   8   TAY
80:995A   8   8   JSR $B301         ; Call $B301 with that index and fall through to checkpoint selection.
```

### 80:995D

Set the checkpoint explicitly before entering the preload dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
80:995D   8   8   STZ $1F81         ; Default to point zero.
80:9960   8   8   LDA $1F7F         ; The stage-zero path at $80:9C94 set this byte to one.
80:9963   8   8   BEQ $80:996A      ; A zero flag retains point zero.
80:9965   8   8   LDA #$03
80:9967   8   8   STA $1F81         ; Otherwise select point three. For stage zero the list word $00C9 at $86:A7A0 resolves to $86:A849.
80:996A   8   8   JSR $9F0F         ; The helper scans words at $1F87 + X before returning in byte mode.
80:996D   8   8   LDA #$04
80:996F   8   8   STA $D2           ; Offset $04 selects $80:9976 in the outer dispatcher.
80:9971   8   8   STZ $D3           ; Initialize the new phase at offset zero.
80:9973   8   8   STZ $D4           ; Select the first preload visit.
80:9975   8   8   RTS
```

### 80:F62D

Handle type 2 event $0B through the local dispatch veneer.

```asm
; Source    M   X   Instruction       Interpretation
80:F62D   8   8   JSL $81FF12       ; The event loop at $80:D3C1 uses table $80:F5B0 + 2 * ID. Its $0B word at $80:F5C6 leads here in byte mode.
80:F631   8   8   RTS               ; The waiting path returns with byte indices. The release path can return with wide indices. RTS uses neither width.
```

### 81:FF12

Admit a marker only if its point exceeds the current index on the first visit.

```asm
; Source    M   X   Instruction       Interpretation
81:FF12   8   8   LDA $01           ; Read the initialization latch in this event record.
81:FF14   8   8   BNE $81:FF2D      ; A waiting marker skips the progression test on subsequent visits.
81:FF16   8   8   INC $01           ; Mark initialization complete before checking the candidate.
81:FF18   8   8   LDA $0B
81:FF1A   8   8   AND #$3F          ; The low six parameter bits form the point index. The stage $05 marker at $85:9350 uses $01.
81:FF1C   8   8   CMP $1F81
81:FF1F   8   8   BEQ $81:FF23      ; Equality takes the release path.
81:FF21   8   8   BCS $81:FF27      ; Only a strictly greater unsigned point reaches axis selection. Smaller values fall through to release.
81:FF23   8   8   JML $828387       ; Release the placement and event slot through the shared routine.
```

### 81:FF27

Latch the comparison axis and compare X for a horizontal marker.

```asm
; Source    M   X   Instruction       Interpretation
81:FF27   8   8   LDA $0B
81:FF29   8   8   AND #$40          ; Bit 6 selects the vertical test.
81:FF2B   8   8   STA $02           ; Store the axis mask for later visits.
81:FF2D   8   8   REP #$20          ; Widen A alone for integer coordinate comparisons.
81:FF2F  16   8   LDX $02
81:FF31  16   8   BNE $81:FF3A      ; A nonzero axis mask compares Y instead.
81:FF33  16   8   LDA $05
81:FF35  16   8   CMP $0BAD         ; Compare marker X against player X. Carry is set on equality or a greater marker coordinate.
81:FF38  16   8   BRA $81:FF3F      ; Carry survives the branch into the common direction test.
```

### 81:FF3A

Compare Y if selected, then evaluate the required side using carry.

```asm
; Source    M   X   Instruction       Interpretation
81:FF3A  16   8   LDA $08
81:FF3C  16   8   CMP $0BB0         ; Compare marker Y against player Y with the same operand order.
81:FF3F  16   8   SEP #$20          ; Narrow A while preserving coordinate carry.
81:FF41   8   8   LDA #$00
81:FF43   8   8   ROR A             ; Rotate the comparison carry into bit 7 of a zero byte.
81:FF44   8   8   EOR $0B           ; XOR with the parameter. Clear bit 7 admits player greater than marker, set bit 7 admits player less than or equal to marker.
81:FF46   8   8   AND #$80
81:FF48   8   8   BNE $81:FF55      ; A mismatch leaves the marker waiting, subject to camera retention.
81:FF4A   8   8   LDA $0B
81:FF4C   8   8   AND #$3F          ; Discard both control bits.
81:FF4E   8   8   STA $1F81         ; Commit the index without another progression check. No camera or spawn initialization occurs in this handler.
81:FF51   8   8   JML $828387       ; Rearm the placement and clear the slot after selection.
```

### 81:FF55

Check camera retention only after a failed side test.

```asm
; Source    M   X   Instruction       Interpretation
81:FF55   8   8   JSL $82806E       ; Test the marker against the camera-relative retention band.
81:FF59   8   8   BCC $81:FF5F      ; Carry clear retains the event.
81:FF5B   8   8   JML $828387       ; Otherwise release the placement for potential reactivation.
```

### 81:FF5F

Return with the marker waiting.

```asm
; Source    M   X   Instruction       Interpretation
81:FF5F   8   8   RTL               ; The next scheduled visit reuses the latched axis.
```

### 80:D3BD

Select a type 2 event by its ID after the active-slot test.

```asm
; Source    M   X   Instruction       Interpretation
80:D3BD   8   8   LDA $0A           ; SEP at $80:D3B7 selects byte A and X. The live event ID comes from +$0A.
80:D3BF   8   8   ASL A             ; Double the byte to index program-bank words.
80:D3C0   8   8   TAX
80:D3C1   8   8   JSR ($F5B0,X)     ; ID $0B and ID $0E reach different writers of the same checkpoint byte.
```

### 80:F63C

Call the stage 00 event $0E handler.

```asm
; Source    M   X   Instruction       Interpretation
80:F63C   8   8   JSL $82FB2F       ; Stage 00 includes the type 2 ID $0E record at $85:858B with X = 6848, Y = 384. Its handler uses a different fixed X threshold.
```

### 82:FB2F

Select physical stage 00 point 2 on an inclusive player threshold.

```asm
; Source    M   X   Instruction       Interpretation
82:FB2F   8   8   LDX $01           ; Read the primary event state as a byte.
82:FB31   8   8   BNE $82:FB51      ; Later visits branch past this checkpoint write.
82:FB33   8   8   REP #$20          ; Only A widens. STX below still writes a single byte.
82:FB35  16   8   LDA $0BAD
82:FB38  16   8   CMP #$1B60        ; Compare integer player X against $1B60 (7008).
82:FB3B  16   8   BCC $82:FB50      ; Below the threshold return without changing the index. Equality is accepted.
82:FB3D  16   8   LDA #$1B40
82:FB40  16   8   STA $1E5E         ; Write $1B40 to the lower horizontal target.
82:FB43  16   8   LDA #$1D00
82:FB46  16   8   STA $1E60         ; Write $1D00 to the upper horizontal target.
82:FB49  16   8   LDX #$02
82:FB4B  16   8   STX $1F81         ; Select index two. At stage zero $86:A79E contains $00AC, selecting $86:A82C.
82:FB4E  16   8   INC $01           ; A remains wide, so the increment covers the two bytes starting at +$01.
82:FB50  16   8   RTL               ; On this path return with A wide. Other paths share this width-independent return.
```

### 80:D550

Resolve actor $48 on the ordinary actor dispatch path.

```asm
; Source    M   X   Instruction       Interpretation
80:D550   8   8   SEP #$20          ; Use a byte accumulator. The surrounding actor loop establishes byte indices.
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E           ; Clear the mask bit before selection.
80:D556   8   8   LDA $0A           ; The stage 05 type 3 record at $85:948E has ID $48, parameter zero and coordinates (5632, 208).
80:D558   8   8   ASL A
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; Twice $48 selects the program word at $80:F983.
```

### 80:FB2F

Enter the controller for actor $48.

```asm
; Source    M   X   Instruction       Interpretation
80:FB2F   8   8   JSL $87C07A       ; The actor has its own state dispatch. Checkpoint selection occurs on a contact path.
```

### 87:C07A

Select the primary actor phase.

```asm
; Source    M   X   Instruction       Interpretation
87:C07A   8   8   LDX $01           ; Read the actor state as a byte offset.
87:C07C   8   8   JMP ($C07F,X)     ; Offset $02 reaches the phase that refreshes the contact latch.
```

### 87:C0AE

Recompute contact before dispatching the secondary phase.

```asm
; Source    M   X   Instruction       Interpretation
87:C0AE   8   8   STZ $2C           ; Clear the contact latch each visit.
87:C0B0   8   8   JSL $82D7D0       ; The helper restores status and can set bit 0 at +$2C through $82:D82E.
87:C0B4   8   8   LDX $02           ; Read the secondary byte offset after contact resolution.
87:C0B6   8   8   JSR ($C0D0,X)     ; Offset zero enters the checkpoint branch.
```

### 82:D823

Identify a contact helper write to the actor latch.

```asm
; Source    M   X   Instruction       Interpretation
82:D823  16  16   LDX #$0008        ; The helper enters this vertical path from the comparison at $82:D7F9 with 16-bit A and indices.
82:D826  16  16   LDY $0002         ; Inspect the sign of the word at absolute scratch $0002.
82:D829  16  16   BPL $82:D845      ; A nonnegative word bypasses the latch write.
82:D82B  16  16   LDA #$0001
82:D82E  16  16   TSB $2C           ; TSB with $0001 sets bit 0 of the actor word at +$2C. The actor reads its low byte.
```

### 87:C0D6

Select the physical stage 05 point 2 on the nonzero contact branch.

```asm
; Source    M   X   Instruction       Interpretation
87:C0D6   8   8   LDA $2C           ; Use the latch computed earlier on this visit.
87:C0D8   8   8   BEQ $87:C100      ; Zero skips both the state change and checkpoint selection.
87:C0DA   8   8   LDA #$02
87:C0DC   8   8   STA $02           ; Advance to secondary phase $02 before writing the point.
87:C0DE   8   8   STA $0C0C         ; Write $02 to the same player byte addressed as D+$64 by the spawn initializer. Its role in this actor sequence is not established here.
87:C0E1   8   8   LDA #$02
87:C0E3   8   8   STA $1F81         ; Write $02 to $1F81. At stage $05 the word at $86:A7BE is $027C, selecting physical record $86:A9FC.
```

## Sources

- `MegaEDXCore/MegaEDX/MMXCore.cs`
- `MegaEDXCore/Research/mmx1-checkpoint-spawn.json`
- `docs/levels/native-spatial-triggers.md`
- `XSharp.LevelSandbox/Assets/Levels/X1/00.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X1/05.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X1/09.xlevel`

## Open questions

- Physical directory lengths follow adjacent offsets. Stage 00 point 3 has a direct setup path under the observed dispatch conventions. The conditions reaching that sequence, all intervening helper effects, expanded ROM layouts and invalid indices were not tested in play.
- The entry path assumes the usual data bank $86 and the setup helpers preserve the caller convention. The intervening work of $80:DC4C, $80:B58D and $80:8100 was not traced. The visit count assumes no intervening writes to the target or camera. It is not a measured frame count.
- The extra stage $05 addition applies to the current $1E8D word. Its persistence after the helper calls and the exact displayed position need independent observation.
- The stage 05 event stream at $85:91A8 has only one type 2 ID $0B marker, at $85:9350 with parameter $01 and position (3424, 640). The packaged stage contains points 0 and 1. The separate actor $48 condition is a static path to point 2. Contact geometry, live scheduling, persistence through death and the actual respawn sequence for these additional points were not measured.
